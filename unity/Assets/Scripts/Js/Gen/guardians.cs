// Written by unity/tools/translate from src/guardians.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_guardians {
static readonly Site[] S = new Site[8645];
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
static Arr kept118;
static Arr kept119;
static Arr kept120;
static Arr kept121;
static Arr kept122;
static Arr kept123;
static Arr kept124;
static Arr kept125;
static Arr kept126;
static Arr kept127;
static Arr kept128;
static Arr kept129;
static Arr kept130;
static Arr kept131;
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
return (Val)(((((((!J.T(J.Get(self, N.dead, ref S[65])) && J.Eq(J.Get(self, N.state, ref S[66]), (Val)("sleep"))) && J.Eq(J.Get(G_99, N.level, ref S[67]), J.Get(self, N.isle, ref S[68]))) && !J.T(J.GetK(J.Get(G_99, N.state, ref S[69]), J.Get(self, N.heartKey, ref S[70])))) && !J.T((J.NN(out Val t4, J.GetK(J.Get(G_99, N.heartOf, ref S[71]), J.Get(self, N.isle, ref S[72]))) ? J.Get(t4, N.ready, ref S[73]) : default(Val)))) && (Lib.Hypot((J.Xn(p_100, ref S[80]) - J.Xn(J.Get(self, N.home, ref S[81]), ref S[82])), (J.Zn(p_100, ref S[83]) - J.Zn(J.Get(self, N.home, ref S[84]), ref S[85]))) < 9d)) && (Math.Abs((J.Yn(p_100, ref S[89]) - J.Yn(J.Get(self, N.home, ref S[90]), ref S[91]))) < 8d)));
}
public static Val Guardian_35_wake(Val self) { Val G_101 = J.Get(self, N.G, ref S[92]);
_ = J.Set(self, N.state, ref S[93], "fight");
_ = J.Set(self, N.hp, ref S[95], J.Get(self, N.maxHp, ref S[94]));
_ = J.Set(self, N.took, ref S[96], 0d);
_ = J.M(J.Get(G_101, N.ui, ref S[97]), N.banner, ref S[98], "a guardian stirs", J.Get(self, N.name, ref S[99]), J.Get(self, N.intro, ref S[100]));
_ = J.M(J.Get(G_101, N.ui, ref S[101]), N.objective, ref S[102], string.Concat("Defeat ", J.S(J.Get(self, N.name, ref S[103]))), 10d);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_101, N.shake, ref S[104], 0.6d);
_ = M_input.rumble_8(1d, 0.8d, 500d);
return default(Val);
}
public static Val Guardian_35_reset(Val self) { _ = J.Set(self, N.state, ref S[105], "sleep");
_ = J.Set(self, N.hp, ref S[107], J.Get(self, N.maxHp, ref S[106]));
_ = J.M(self, N.clear, ref S[108]);
_ = J.M(self, N.sleepPose, ref S[109]);
return default(Val);
}
public static Val Guardian_35_clear(Val self) { { Arr t5 = J.It(J.Get(self, N.orbs, ref S[110])); for (int it5 = 0; it5 < t5.n; it5++) { Val o_102 = t5.a[it5];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[111]), N.scene, ref S[112]), N.remove, ref S[113], J.Get(o_102, N.mesh, ref S[114]));
} } }
{ Arr t6 = J.It(J.Get(self, N.rings, ref S[115])); for (int it6 = 0; it6 < t6.n; it6++) { Val r_103 = t6.a[it6];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[116]), N.scene, ref S[117]), N.remove, ref S[118], J.Get(r_103, N.mesh, ref S[119]));
} } }
_ = J.Set(self, N.orbs, ref S[120], J.A());
_ = J.Set(self, N.rings, ref S[121], J.A());
return default(Val);
}
public static Val Guardian_35_hurt(Val self, Val n_104, Val at_105) { Val G_106 = J.Get(self, N.G, ref S[122]);
if (J.Ge(J.Get(self, N.took, ref S[125]), J.Get(self, N.cap, ref S[126]))) { _ = J.M(self, N.clang, ref S[127], at_105);
return default(Val);
}
double d_107 = Lib.Min(J.N(n_104), (J.N(J.Get(self, N.cap, ref S[128])) - J.N(J.Get(self, N.took, ref S[129]))));
_ = J.Set(self, N.hp, ref S[131], (J.Gn(self, N.hp, ref S[130]) - d_107));
_ = J.Set(self, N.took, ref S[133], J.Add(J.Get(self, N.took, ref S[132]), (Val)(d_107)));
_ = J.Set(self, N.hitT, ref S[134], 0.2d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = J.M(G_106, N.shake, ref S[135], 0.25d);
_ = M_fx.burst_22(at_105, J.O(L0, 20d, 16765562d, 7d, 0.6d, 0.5d));
if ((J.Gn(self, N.hp, ref S[137]) <= 0d)) { _ = J.M(self, N.defeat, ref S[138]);
} else if (J.Ge(J.Get(self, N.took, ref S[141]), J.Get(self, N.cap, ref S[142]))) { _ = J.M(self, N.close, ref S[143]);
}

return default(Val);
}
public static Val Guardian_35_clang(Val self, Val at_108) { _ = J.Set(self, N.hitT, ref S[144], 0.1d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = M_fx.burst_22(at_108, J.O(L0, 8d, 14673663d, 5d, 0.3d, 0.35d));
_ = J.M(J.Get(self, N.G, ref S[145]), N.hintOnce, ref S[146], ("guard-" + J.S(J.Get(self, N.id, ref S[147]))), J.Get(self, N.hint, ref S[148]), 9d);
return default(Val);
}
public static Val Guardian_35_defeat(Val self) { Val G_109 = J.Get(self, N.G, ref S[149]);
Val s_110 = J.Get(G_109, N.state, ref S[150]);
_ = J.SetK(J.Get(s_110, N.guard, ref S[153]), J.Get(self, N.id, ref S[152]), 1d);
_ = J.Set(self, N.state, ref S[154], "sleep");
_ = J.M(self, N.clear, ref S[155]);
_ = J.Set(J.Get(self, N.obj, ref S[157]), N.visible, ref S[158], false);
_ = J.Set(s_110, N.maxHp, ref S[160], (J.Gn(s_110, N.maxHp, ref S[159]) + 1d));
_ = J.Set(J.Get(G_109, N.player, ref S[163]), N.maxHp, ref S[164], J.Get(s_110, N.maxHp, ref S[162]));
_ = J.Set(J.Get(G_109, N.player, ref S[167]), N.hp, ref S[168], J.Get(s_110, N.maxHp, ref S[166]));
_ = J.M(G_109, N.addMotes, ref S[169], 60d);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(G_109, N.shake, ref S[170], 0.7d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[171]), N.clone, ref S[172]), N.setY, ref S[173], (J.Yn(J.Get(self, N.pos, ref S[174]), ref S[175]) + 3d)), J.O(L1, 160d, 16771232d, 12d, 1.8d, 0.7d, 5d));
_ = J.M(J.Get(G_109, N.ui, ref S[176]), N.banner, ref S[177], "guardian defeated", J.Get(self, N.name, ref S[178]), "One more heart, and 60 motes");
Val h_111 = J.GetK(J.Get(G_109, N.heartOf, ref S[179]), J.Get(self, N.isle, ref S[180]));
if ((J.T(h_111) && !J.T(J.GetK(s_110, J.Get(self, N.heartKey, ref S[181]))))) { _ = J.M(h_111, N.setProgress, ref S[182], 3d);
_ = J.M(J.Get(G_109, N.ui, ref S[183]), N.objective, ref S[184], "Its shadow is off the heartstone. Wake it", 14d);
} else { _ = J.M(J.Get(G_109, N.ui, ref S[185]), N.objective, ref S[186], string.Concat(J.S(J.Get(self, N.name, ref S[187])), " rests. ", J.S(J.M(J.Get(G_109, N.guardians, ref S[188]), N.left, ref S[189]))), 12d);
}
if (J.NN(out Val t11, J.Get(G_109, N.charms, ref S[190]))) { _ = J.M(t11, N.found, ref S[191], J.Get(self, N.id, ref S[192])); }
_ = J.M(G_109, N.save, ref S[193]);
return default(Val);
}
public static Val Guardian_35_shoot(Val self, Val from_112, Val to_113, Val speed_114, Val color_115, Val p13_4) { Val arc_116 = J.Def(p13_4) ? p13_4 : (Val)(0d);
Val G_117 = J.Get(self, N.G, ref S[194]);
Val m_118 = (Val)new Three.Mesh(orbGeo_32, (Val)new Three.MeshBasicMaterial(J.O(L2, color_115)));
_ = J.M(m_118, N.add, ref S[195], M_fx.glowSprite_24(color_115, 2.6d, 0.7d));
_ = J.M(J.Get(G_117, N.scene, ref S[196]), N.add, ref S[197], m_118);
Val vel_119 = J.M(J.M(to_113, N.clone, ref S[198]), N.sub, ref S[199], from_112);
double d_120 = J.N(J.M(vel_119, N.length, ref S[200]));
_ = J.M(J.M(vel_119, N.normalize, ref S[201]), N.multiplyScalar, ref S[202], speed_114);
if (J.T(arc_116)) { _ = J.Set(vel_119, N.y, ref S[204], (J.Yn(vel_119, ref S[203]) + ((J.N(arc_116) * d_120) / J.N(speed_114))));
}
_ = J.M(J.Get(self, N.orbs, ref S[205]), N.push, ref S[206], J.O(L3, m_118, J.M(from_112, N.clone, ref S[207]), vel_119, 4d, color_115, (J.T(arc_116) ? (2d * J.N(arc_116)) : 0d)));
_ = M_audio.sfx_20((Val)("tide"), 1d);
return default(Val);
}
public static Val Guardian_35_ringOut(Val self, Val at_121, Val color_122, Val speed_123) { Val m_124 = (Val)new Three.Mesh(ringGeo_33, (Val)new Three.MeshBasicMaterial(J.O(L2, color_122)));
_ = J.Set(J.Get(m_124, N.rotation, ref S[209]), N.x, ref S[210], (Math.PI / 2d));
_ = J.M(J.Get(m_124, N.position, ref S[211]), N.set, ref S[212], J.X(at_121, ref S[213]), (J.Yn(at_121, ref S[214]) + 0.35d), J.Z(at_121, ref S[215]));
_ = J.M(J.Get(J.Get(self, N.G, ref S[216]), N.scene, ref S[217]), N.add, ref S[218], m_124);
_ = J.M(J.Get(self, N.rings, ref S[219]), N.push, ref S[220], J.O(L4, m_124, 1.5d, false, J.M(at_121, N.clone, ref S[221]), speed_123));
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(J.Get(self, N.G, ref S[222]), N.shake, ref S[223], 0.3d);
return default(Val);
}
public static Val Guardian_35_updateShots(Val self, Val dt_125) { Val G_126 = J.Get(self, N.G, ref S[224]);
Val pl_127 = J.Get(G_126, N.player, ref S[225]);
{ double i_128 = (J.Len(J.Get(self, N.orbs, ref S[226])) - 1d);
for (; (i_128 >= 0d); i_128--) { { Val o_129 = default(Val);
o_129 = J.At(J.Get(self, N.orbs, ref S[227]), i_128);
_ = J.Set(o_129, N.life, ref S[229], (J.Gn(o_129, N.life, ref S[228]) - J.N(dt_125)));
_ = J.Set(J.Tmp(out Val t13, J.Get(o_129, N.vel, ref S[230])), N.y, ref S[233], (J.Yn(t13, ref S[231]) - (J.N(J.Get(o_129, N.g, ref S[232])) * J.N(dt_125))));
_ = J.M(J.Get(o_129, N.pos, ref S[234]), N.addScaledVector, ref S[235], J.Get(o_129, N.vel, ref S[236]), dt_125);
_ = J.M(J.Get(J.Get(o_129, N.mesh, ref S[237]), N.position, ref S[238]), N.copy, ref S[239], J.Get(o_129, N.pos, ref S[240]));
if ((Lib.Random() < (J.N(dt_125) * 30d))) { _ = M_fx.spawn_19(J.Get(o_129, N.pos, ref S[241]), J.O(L5, 0d, 0.5d, 0d), J.O(L6, J.Get(o_129, N.color, ref S[242]), 0.4d, 0.4d));
}
bool hitP_130 = (J.N(J.M(J.Get(o_129, N.pos, ref S[252]), N.distanceTo, ref S[253], J.M(v3_30, N.set, ref S[254], J.X(J.Get(pl_127, N.pos, ref S[255]), ref S[256]), (J.Yn(J.Get(pl_127, N.pos, ref S[257]), ref S[258]) + 1d), J.Z(J.Get(pl_127, N.pos, ref S[259]), ref S[260])))) < 1.3d);
if (hitP_130) { _ = J.M(pl_127, N.hurt, ref S[261], J.Get(o_129, N.pos, ref S[262]), G_126);
}
Val blocked_131 = J.M(J.Get(G_126, N.platforms, ref S[263]), N.some, ref S[264], J.F1((_16, c_132) => (J.T(out Val t14, (J.T(out Val t15, (J.T(out Val t16, (J.T(out Val t17, J.Get(c_132, N.solid, ref S[265])) ? (Val)(!J.Eq(J.Get(c_132, N.@base, ref S[266]), default(Val))) : t17)) ? (Val)((J.Yn(J.Get(o_129, N.pos, ref S[270]), ref S[271]) < J.N(J.Add(J.Get(c_132, N.top, ref S[272]), (Val)(0.3d))))) : t16)) ? (Val)((J.Yn(J.Get(o_129, N.pos, ref S[276]), ref S[277]) > (J.N(J.Get(c_132, N.@base, ref S[278])) - 0.5d))) : t15)) ? (Val)(((Math.Pow((J.Xn(J.Get(o_129, N.pos, ref S[286]), ref S[287]) - J.Xn(c_132, ref S[288])), 2d) + Math.Pow((J.Zn(J.Get(o_129, N.pos, ref S[289]), ref S[290]) - J.Zn(c_132, ref S[291])), 2d)) < Math.Pow((J.Gn(c_132, N.r, ref S[292]) + 0.3d), 2d))) : t14)));
if ((((hitP_130 || J.T(blocked_131)) || (J.Gn(o_129, N.life, ref S[294]) <= 0d)) || (J.Yn(J.Get(o_129, N.pos, ref S[303]), ref S[304]) < (M_world.groundAt_144(J.Xn(J.Get(o_129, N.pos, ref S[305]), ref S[306]), J.Zn(J.Get(o_129, N.pos, ref S[307]), ref S[308]), (J.Yn(J.Get(o_129, N.pos, ref S[309]), ref S[310]) + 2d)) + 0.2d)))) { _ = M_fx.burst_22(J.Get(o_129, N.pos, ref S[311]), J.O(L0, 14d, J.Get(o_129, N.color, ref S[312]), 5d, 0.5d, 0.45d));
_ = J.M(J.Get(G_126, N.scene, ref S[313]), N.remove, ref S[314], J.Get(o_129, N.mesh, ref S[315]));
_ = J.M(J.Get(self, N.orbs, ref S[316]), N.splice, ref S[317], i_128, 1d);
}
} } }
{ double i_133 = (J.Len(J.Get(self, N.rings, ref S[318])) - 1d);
for (; (i_133 >= 0d); i_133--) { { Val r_134 = J.At(J.Get(self, N.rings, ref S[319]), i_133);
double pd_135 = Lib.Hypot((J.Xn(J.Get(pl_127, N.pos, ref S[320]), ref S[321]) - J.Xn(J.Get(r_134, N.at, ref S[322]), ref S[323])), (J.Zn(J.Get(pl_127, N.pos, ref S[324]), ref S[325]) - J.Zn(J.Get(r_134, N.at, ref S[326]), ref S[327])));
_ = J.Set(r_134, N.r, ref S[330], (J.Gn(r_134, N.r, ref S[328]) + (J.Gn(r_134, N.speed, ref S[329]) * J.N(dt_125))));
_ = J.M(J.Get(J.Get(r_134, N.mesh, ref S[331]), N.scale, ref S[332]), N.set, ref S[333], J.Get(r_134, N.r, ref S[334]), J.Get(r_134, N.r, ref S[335]), 6d);
if ((((!J.T(J.Get(r_134, N.hit, ref S[336])) && (Math.Abs((pd_135 - J.Gn(r_134, N.r, ref S[338]))) < 0.8d)) && (J.Yn(J.Get(pl_127, N.pos, ref S[343]), ref S[344]) < (J.Yn(J.Get(r_134, N.at, ref S[345]), ref S[346]) + 1.1d))) && (Math.Abs((J.Yn(J.Get(pl_127, N.pos, ref S[351]), ref S[352]) - J.Yn(J.Get(r_134, N.at, ref S[353]), ref S[354]))) < 3d))) { _ = J.Set(r_134, N.hit, ref S[355], true);
_ = J.M(pl_127, N.hurt, ref S[356], J.Get(r_134, N.at, ref S[357]), G_126);
}
if ((J.Gn(r_134, N.r, ref S[359]) > 22d)) { _ = J.M(J.Get(G_126, N.scene, ref S[360]), N.remove, ref S[361], J.Get(r_134, N.mesh, ref S[362]));
_ = J.M(J.Get(self, N.rings, ref S[363]), N.splice, ref S[364], i_133, 1d);
}
} } }
return default(Val);
}
public static Val Guardian_35_touch(Val self, Val R_136, Val top_137) { Val G_138 = J.Get(self, N.G, ref S[365]);
Val pl_139 = J.Get(G_138, N.player, ref S[366]);
double dx_140 = (J.Xn(J.Get(pl_139, N.pos, ref S[367]), ref S[368]) - J.Xn(J.Get(self, N.pos, ref S[369]), ref S[370]));
double dz_141 = (J.Zn(J.Get(pl_139, N.pos, ref S[371]), ref S[372]) - J.Zn(J.Get(self, N.pos, ref S[373]), ref S[374]));
double d_142 = (J.T(out double t18, Lib.Hypot(dx_140, dz_141)) ? t18 : 1d);
if ((((d_142 < J.N(R_136)) && (J.Yn(J.Get(pl_139, N.pos, ref S[379]), ref S[380]) < J.N(J.Add(J.Y(J.Get(self, N.pos, ref S[381]), ref S[382]), top_137)))) && (J.Yn(J.Get(pl_139, N.pos, ref S[387]), ref S[388]) > (J.Yn(J.Get(self, N.pos, ref S[389]), ref S[390]) - 1d)))) { _ = J.Set(J.Get(pl_139, N.pos, ref S[394]), N.x, ref S[395], (J.Xn(J.Get(self, N.pos, ref S[392]), ref S[393]) + ((dx_140 / d_142) * J.N(R_136))));
_ = J.Set(J.Get(pl_139, N.pos, ref S[399]), N.z, ref S[400], (J.Zn(J.Get(self, N.pos, ref S[397]), ref S[398]) + ((dz_141 / d_142) * J.N(R_136))));
_ = J.M(pl_139, N.hurt, ref S[401], J.Get(self, N.pos, ref S[402]), G_138);
}
return default(Val);
}
public static Val Guardian_35_tick(Val self, Val dt_143) { Val G_144 = J.Get(self, N.G, ref S[403]);
if (J.T(J.Get(self, N.dead, ref S[404]))) { _ = J.Set(J.Get(self, N.obj, ref S[406]), N.visible, ref S[407], false);
return (Val)(false);
}
_ = J.Set(self, N.t, ref S[409], J.Add(J.Get(self, N.t, ref S[408]), dt_143));
_ = J.Set(self, N.hitT, ref S[411], (J.Gn(self, N.hitT, ref S[410]) - J.N(dt_143)));
if (J.Eq(J.Get(self, N.state, ref S[412]), (Val)("sleep"))) { if (J.T(J.M(self, N.shouldWake, ref S[413]))) { _ = J.M(self, N.wake, ref S[414]);
} else { _ = J.M(self, N.sleepPose, ref S[415], dt_143);
return (Val)(false);
}
}
Val p_145 = J.Get(J.Get(G_144, N.player, ref S[416]), N.pos, ref S[417]);
if (((!J.Eq(J.Get(G_144, N.level, ref S[418]), J.Get(self, N.isle, ref S[419])) || (Lib.Hypot((J.Xn(p_145, ref S[426]) - J.Xn(J.Get(self, N.home, ref S[427]), ref S[428])), (J.Zn(p_145, ref S[429]) - J.Zn(J.Get(self, N.home, ref S[430]), ref S[431]))) > 48d)) || (J.Gn(J.Get(G_144, N.player, ref S[434]), N.hp, ref S[435]) <= 0d))) { _ = J.M(self, N.reset, ref S[436]);
return (Val)(false);
}
_ = J.M(self, N.updateShots, ref S[437], dt_143);
return (Val)(true);
}
public static Val Guardian_35_sleepPose(Val self) { return default(Val);
}
public static Val Sentinel_36_ctor(Val self, Val G_146) { Val g_148 = default(Val);
_ = Guardian_35_ctor(self, G_146, "clock", "the Brass Sentinel", "clock", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[438], "heart11");
_ = J.Set(self, N.intro, ref S[439], "Its mainspring is on its back");
_ = J.Set(self, N.hint, ref S[440], "Its front is armoured. Get behind it and gust the big gear on its back.");
_ = J.Set(self, N.yaw, ref S[441], Math.PI);
_ = J.Set(self, N.stall, ref S[442], 0d);
_ = J.Set(self, N.wind, ref S[443], 0d);
_ = J.Set(self, N.shotT, ref S[444], 3d);
_ = J.Set(self, N.stompT, ref S[445], 2d);
_ = J.Set(self, N.walk, ref S[446], 0d);
_ = J.Set(self, N.home, ref S[447], M_world.P_147((Val)("clock"), 0d, 9d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[448]), N.copy, ref S[449], J.Get(self, N.home, ref S[450]));
Val brass_147 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 13146696d, 2759174d, true)));
g_148 = J.Get(self, N.obj, ref S[451]);
Val add_149(Val geo_151, Val mat_152, double x_153, double y_154, double z_155, Val p21_5) { Val par_156 = J.Def(p21_5) ? p21_5 : g_148;
Val m_157 = (Val)new Three.Mesh(geo_151, mat_152);
_ = J.M(J.Get(m_157, N.position, ref S[452]), N.set, ref S[453], x_153, y_154, z_155);
_ = J.Set(m_157, N.castShadow, ref S[454], true);
_ = J.M(par_156, N.add, ref S[455], m_157);
return m_157;
}
{ Val q_158 = J.M(M_beasts.BEASTS_24, N.sentinel, ref S[456], g_148);
_ = J.Set(self, N.legs, ref S[458], J.Get(q_158, N.legs, ref S[457]));
_ = J.Set(self, N.torso, ref S[460], J.Get(q_158, N.torso, ref S[459]));
_ = J.Set(self, N.eye, ref S[462], J.Get(q_158, N.eye, ref S[461]));
_ = J.Set(self, N.door, ref S[464], J.Get(q_158, N.door, ref S[463]));
}
_ = J.Set(self, N.core, ref S[465], add_149((Val)new Three.IcosahedronGeometry(0.6d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16765562d)), 0d, 4.4d, 0.95d, default(Val)));
_ = J.Set(J.Get(self, N.core, ref S[467]), N.visible, ref S[468], false);
_ = J.Set(self, N.gear, ref S[469], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.gear, ref S[470]), N.position, ref S[471]), N.set, ref S[472], 0d, 4.6d, (-1.35d));
_ = J.M(g_148, N.add, ref S[473], J.Get(self, N.gear, ref S[474]));
Val rim_150 = add_149((Val)new Three.CylinderGeometry(1.4d, 1.4d, 0.3d, 20d), brass_147, 0d, 0d, 0d, J.Get(self, N.gear, ref S[475]));
_ = J.Set(J.Get(rim_150, N.rotation, ref S[477]), N.x, ref S[478], (Math.PI / 2d));
{ double k_159 = 0d;
for (; (k_159 < 10d); k_159++) { { double a_160 = (((k_159 / 10d) * Math.PI) * 2d);
Val tth_161 = add_149((Val)new Three.BoxGeometry(0.4d, 0.4d, 0.3d), brass_147, (Lib.Cos(a_160) * 1.55d), (Lib.Sin(a_160) * 1.55d), 0d, J.Get(self, N.gear, ref S[479]));
_ = J.Set(J.Get(tth_161, N.rotation, ref S[481]), N.z, ref S[482], a_160);
} } }
_ = J.Set(self, N.gearGlow, ref S[483], M_fx.glowSprite_24((Val)(16767120d), 4d, 0.35d));
_ = J.M(J.Get(J.Get(self, N.gearGlow, ref S[484]), N.position, ref S[485]), N.copy, ref S[486], J.Get(J.Get(self, N.gear, ref S[487]), N.position, ref S[488]));
_ = J.M(g_148, N.add, ref S[489], J.Get(self, N.gearGlow, ref S[490]));
_ = J.M(self, N.sleepPose, ref S[491]);
return default(Val);
}
public static Val Sentinel_36_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[492]), N.copy, ref S[493], J.Get(self, N.home, ref S[494]));
_ = J.Set(self, N.yaw, ref S[495], Math.PI);
_ = J.Set(self, N.stall, ref S[496], 0d);
_ = J.Set(self, N.wind, ref S[497], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[498]), N.position, ref S[499]), N.copy, ref S[500], J.Get(self, N.pos, ref S[501]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[505]), N.rotation, ref S[506]), N.y, ref S[507], J.Get(self, N.yaw, ref S[504]));
_ = J.Set(J.Get(self, N.obj, ref S[510]), N.visible, ref S[511], !J.T(J.Get(self, N.dead, ref S[509])));
_ = J.Set(J.Get(self, N.core, ref S[513]), N.visible, ref S[514], false);
_ = J.Set(J.Get(self, N.door, ref S[516]), N.visible, ref S[517], true);
return default(Val);
}
public static Val Sentinel_36_get_open(Val self) { return (Val)(((J.N(J.Get(self, N.stall, ref S[519])) > 0d) && (J.N(J.Get(self, N.wind, ref S[521])) <= 0d)));
}
public static Val Sentinel_36_close(Val self) { _ = J.Set(self, N.stall, ref S[523], Lib.Min(J.N(J.Get(self, N.stall, ref S[522])), 0.3d));
return default(Val);
}
public static Val Sentinel_36_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[524], (J.Xn(J.Get(self, N.pos, ref S[525]), ref S[526]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[527])) * 0.6d)), (J.Yn(J.Get(self, N.pos, ref S[528]), ref S[529]) + 4.4d), (J.Zn(J.Get(self, N.pos, ref S[530]), ref S[531]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[532])) * 0.6d)));
}
public static Val Sentinel_36_update(Val self, Val dt_162) { if (!J.T(J.M(self, N.tick, ref S[533], dt_162))) { return default(Val);
}
Val G_163 = J.Get(self, N.G, ref S[534]);
Val pl_164 = J.Get(G_163, N.player, ref S[535]);
Val p_165 = J.Get(self, N.pos, ref S[536]);
double dx_166 = (J.Xn(J.Get(pl_164, N.pos, ref S[537]), ref S[538]) - J.Xn(p_165, ref S[539]));
double dz_167 = (J.Zn(J.Get(pl_164, N.pos, ref S[540]), ref S[541]) - J.Zn(p_165, ref S[542]));
double d_168 = Lib.Hypot(dx_166, dz_167);
if ((J.N(J.Get(self, N.wind, ref S[544])) > 0d)) { _ = J.Set(self, N.wind, ref S[546], (J.N(J.Get(self, N.wind, ref S[545])) - J.N(dt_162)));
_ = J.Set(J.Tmp(out Val t30, J.Get(J.Get(self, N.gear, ref S[547]), N.rotation, ref S[548])), N.z, ref S[550], (J.Zn(t30, ref S[549]) + (J.N(dt_162) * 30d)));
if ((J.N(J.Get(self, N.wind, ref S[552])) <= 0d)) { _ = J.Set(self, N.stall, ref S[553], 6d);
_ = J.Set(self, N.took, ref S[554], 0d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(J.Get(G_163, N.ui, ref S[555]), N.banner, ref S[556], "it stalls", "Now!", "Its chest is open");
}
} else if ((J.N(J.Get(self, N.stall, ref S[558])) > 0d)) { _ = J.Set(self, N.stall, ref S[560], (J.N(J.Get(self, N.stall, ref S[559])) - J.N(dt_162)));
if ((J.N(J.Get(self, N.stall, ref S[562])) <= 0d)) { _ = J.M(self, N.ringOut, ref S[563], p_165, 16760944d, 9d);
_ = J.Set(self, N.shotT, ref S[564], 1.5d);
}
} else { double want_169 = Lib.Atan2(dx_166, dz_167);
double da_170 = (want_169 - J.Gn(self, N.yaw, ref S[565]));
_ = (da_170 = Lib.Atan2(Lib.Sin(da_170), Lib.Cos(da_170)));
_ = J.Set(self, N.yaw, ref S[567], (J.Gn(self, N.yaw, ref S[566]) + (Lib.Sign(da_170) * Lib.Min(Math.Abs(da_170), (1.1d * J.N(dt_162))))));
if ((d_168 > 4.5d)) { double sp_172 = (2.2d * J.N(dt_162));
_ = J.Set(p_165, N.x, ref S[570], (J.Xn(p_165, ref S[568]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[569])) * sp_172)));
_ = J.Set(p_165, N.z, ref S[573], (J.Zn(p_165, ref S[571]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[572])) * sp_172)));
_ = J.Set(self, N.walk, ref S[575], J.Add(J.Get(self, N.walk, ref S[574]), (Val)((J.N(dt_162) * 4d))));
}
double hp_171 = Lib.Hypot((J.Xn(p_165, ref S[576]) - J.Xn(J.Get(self, N.home, ref S[577]), ref S[578])), (J.Zn(p_165, ref S[579]) - J.Zn(J.Get(self, N.home, ref S[580]), ref S[581])));
if ((hp_171 > 18d)) { _ = J.Set(p_165, N.x, ref S[587], (J.Xn(J.Get(self, N.home, ref S[582]), ref S[583]) + (((J.Xn(p_165, ref S[584]) - J.Xn(J.Get(self, N.home, ref S[585]), ref S[586])) * 18d) / hp_171)));
_ = J.Set(p_165, N.z, ref S[593], (J.Zn(J.Get(self, N.home, ref S[588]), ref S[589]) + (((J.Zn(p_165, ref S[590]) - J.Zn(J.Get(self, N.home, ref S[591]), ref S[592])) * 18d) / hp_171)));
}
_ = J.Set(p_165, N.y, ref S[597], M_world.groundAt_144(J.Xn(p_165, ref S[594]), J.Zn(p_165, ref S[595]), (J.Yn(p_165, ref S[596]) + 3d)));
if (((J.Set(self, N.stompT, ref S[601], (J.Gn(self, N.stompT, ref S[600]) - J.N(dt_162))) <= 0d) && (d_168 < 7d))) { _ = J.Set(self, N.stompT, ref S[602], 3.2d);
_ = J.M(self, N.ringOut, ref S[603], p_165, 16760944d, 9d);
}
if (((J.Set(self, N.shotT, ref S[607], (J.Gn(self, N.shotT, ref S[606]) - J.N(dt_162))) <= 0d) && (d_168 > 6d))) { _ = J.Set(self, N.shotT, ref S[608], 2.6d);
Val from_173 = J.M(J.M(J.M(self, N.hitSphere, ref S[609]), N.clone, ref S[610]), N.setY, ref S[611], (J.Yn(p_165, ref S[612]) + 6.4d));
_ = J.M(self, N.shoot, ref S[613], from_173, J.M(v3_30, N.set, ref S[614], (J.Xn(J.Get(pl_164, N.pos, ref S[615]), ref S[616]) + (J.Xn(J.Get(pl_164, N.vel, ref S[617]), ref S[618]) * 0.4d)), (J.Yn(J.Get(pl_164, N.pos, ref S[619]), ref S[620]) + 1d), (J.Zn(J.Get(pl_164, N.pos, ref S[621]), ref S[622]) + (J.Zn(J.Get(pl_164, N.vel, ref S[623]), ref S[624]) * 0.4d))), 13d, 16760944d);
}
}

_ = J.M(J.Get(self, N.legs, ref S[625]), N.forEach, ref S[626], J.F2((_27, l_174, i_175) => { _ = J.Set(J.Get(l_174, N.rotation, ref S[633]), N.x, ref S[634], ((Lib.Sin(J.N(J.Add(J.Get(self, N.walk, ref S[628]), (Val)((J.N(i_175) * Math.PI))))) * 0.4d) * (((J.N(J.Get(self, N.stall, ref S[630])) > 0d) || (J.N(J.Get(self, N.wind, ref S[632])) > 0d)) ? 0d : 1d)));
return default(Val);
}));
_ = J.Set(J.Get(self, N.core, ref S[637]), N.visible, ref S[638], J.Get(self, N.open, ref S[636]));
_ = J.Set(J.Get(self, N.door, ref S[641]), N.visible, ref S[642], !J.T(J.Get(self, N.open, ref S[640])));
_ = J.Set(J.Tmp(out Val t34, J.Get(J.Get(self, N.core, ref S[643]), N.rotation, ref S[644])), N.y, ref S[646], (J.Yn(t34, ref S[645]) + (J.N(dt_162) * 3d)));
_ = J.Set(J.Get(J.Get(self, N.gearGlow, ref S[651]), N.material, ref S[652]), N.opacity, ref S[653], (J.T(J.Get(self, N.open, ref S[649])) ? 0d : (0.25d + (0.15d * Lib.Sin((J.N(J.Get(self, N.t, ref S[650])) * 4d))))));
_ = J.M(J.Get(J.Get(J.Get(self, N.torso, ref S[654]), N.material, ref S[655]), N.emissive, ref S[656]), N.setHex, ref S[657], ((J.Gn(self, N.hitT, ref S[659]) > 0d) ? 9071136d : 2759174d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[660]), N.position, ref S[661]), N.copy, ref S[662], p_165);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[666]), N.rotation, ref S[667]), N.y, ref S[668], J.Get(self, N.yaw, ref S[665]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[674]), N.rotation, ref S[675]), N.z, ref S[676], ((J.N(J.Get(self, N.wind, ref S[672])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[673])) * 40d)) * 0.04d) : 0d));
_ = J.M(self, N.touch, ref S[677], 2d, 7d);
return default(Val);
}
public static Val Sentinel_36_gust(Val self, Val pl_176, Val f_177) { if (((!J.T(J.Get(self, N.awake, ref S[678])) || (J.N(J.Get(self, N.wind, ref S[680])) > 0d)) || (J.N(J.Get(self, N.stall, ref S[682])) > 0d))) { return default(Val);
}
Val p_178 = J.Get(self, N.pos, ref S[683]);
double dx_179 = (J.Xn(J.Get(pl_176, N.pos, ref S[684]), ref S[685]) - J.Xn(p_178, ref S[686]));
double dz_180 = (J.Zn(J.Get(pl_176, N.pos, ref S[687]), ref S[688]) - J.Zn(p_178, ref S[689]));
double d_181 = (J.T(out double t38, Lib.Hypot(dx_179, dz_180)) ? t38 : 1d);
if (((d_181 > 13d) || (((((-dx_179) * J.Xn(f_177, ref S[692])) - (dz_180 * J.Zn(f_177, ref S[693]))) / d_181) < 0.4d))) { return default(Val);
}
bool behind_182 = ((((dx_179 * Lib.Sin(J.Gn(self, N.yaw, ref S[696]))) + (dz_180 * Lib.Cos(J.Gn(self, N.yaw, ref S[697])))) / d_181) < (-0.25d));
if (behind_182) { _ = J.Set(self, N.wind, ref S[698], 1.6d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
_ = M_fx.burst_22(J.M(J.Get(self, N.gear, ref S[699]), N.getWorldPosition, ref S[700], v3_30), J.O(L0, 30d, 16767120d, 6d, 0.6d, 0.45d));
} else { _ = J.M(self, N.clang, ref S[701], J.M(self, N.hitSphere, ref S[702]));
}
return default(Val);
}
public static Val Sentinel_36_fireAt(Val self, Val pos_183) { if (!J.T(J.Get(self, N.awake, ref S[703]))) { return (Val)(false);
}
if ((J.N(J.M(pos_183, N.distanceTo, ref S[706], J.M(self, N.hitSphere, ref S[707]))) > 2.4d)) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[708]))) { _ = J.M(self, N.hurt, ref S[709], 1d, pos_183);
} else { _ = J.M(self, N.clang, ref S[710], pos_183);
}
return (Val)(true);
}
public static Val Sentinel_36_targets(Val self, Val consider_184, Val wantFire_185) { if (((J.T(J.Get(self, N.awake, ref S[711])) && J.T(J.Get(self, N.open, ref S[712]))) && J.T(wantFire_185))) { _ = J.C(consider_184, J.M(J.M(self, N.hitSphere, ref S[713]), N.clone, ref S[714]), 0.5d);
}
return default(Val);
}
public static Val Warden_37_ctor(Val self, Val G_186) { _ = Guardian_35_ctor(self, G_186, "rime", "the Rimewarden", "rime", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[715], "heart10");
_ = J.Set(self, N.intro, ref S[716], "Fire melts its armour");
_ = J.Set(self, N.hint, ref S[717], "Ice turns your fire away. Light a bowl and lure the warden close to it: the fire melts its armour.");
_ = J.Set(self, N.melt, ref S[718], 0d);
_ = J.Set(self, N.shotT, ref S[719], 3d);
_ = J.Set(self, N.walk, ref S[720], 0d);
_ = J.Set(self, N.home, ref S[721], M_world.P_147((Val)("rime"), 0d, 4d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[722]), N.copy, ref S[723], J.Get(self, N.home, ref S[724]));
_ = J.Set(self, N.iceMat, ref S[725], M_beasts.skin_7(J.O(L8, 3d, 1454154d, true, 0.92d)));
{ Val q_187 = J.M(M_beasts.BEASTS_24, N.warden, ref S[726], J.Get(self, N.obj, ref S[727]), J.Get(self, N.iceMat, ref S[728]));
_ = J.Set(self, N.inner, ref S[730], J.Get(q_187, N.inner, ref S[729]));
_ = J.Set(self, N.shell, ref S[732], J.Get(q_187, N.shell, ref S[731]));
_ = J.Set(self, N.eyes, ref S[734], J.Get(q_187, N.eyes, ref S[733]));
}
_ = J.Set(self, N.bowls, ref S[750], J.M(J.A(J.A(10d, 4d), J.A((-10d), 4d), J.A(0d, 14d), J.A(0d, (-8d))), N.map, ref S[735], J.F2((_32, p32_0, i_190) => { Val lx_188 = J.At(p32_0, 0d);
Val lz_189 = J.At(p32_0, 1d);
Val q_191 = M_world.P_147((Val)("rime"), J.N(lx_188), J.N(lz_189), 0d);
Val b_192 = J.New((Val)M_entities.Brazier_49, ("ward" + J.S(i_190)), q_191, J.Get(G_186, N.scene, ref S[736]));
_ = J.M(J.Get(J.Get(b_192, N.obj, ref S[737]), N.scale, ref S[738]), N.setScalar, ref S[739], 1.2d);
_ = J.Set(J.Get(b_192, N.top, ref S[742]), N.y, ref S[743], (J.Yn(q_191, ref S[741]) + 3.1d));
_ = lvl_34(J.Get(b_192, N.obj, ref S[744]), (Val)("rime"));
_ = J.Set(b_192, N.isle, ref S[745], "rime");
_ = J.Set(b_192, N.life, ref S[746], 0d);
_ = J.Set(J.Get(b_192, N.obj, ref S[748]), N.visible, ref S[749], false);
return b_192;
})));
_ = J.M(self, N.sleepPose, ref S[751]);
return default(Val);
}
public static Val Warden_37_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[752]), N.copy, ref S[753], J.Get(self, N.home, ref S[754]));
_ = J.Set(self, N.melt, ref S[755], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[756]), N.position, ref S[757]), N.copy, ref S[758], J.Get(self, N.pos, ref S[759]));
_ = J.Set(J.Get(self, N.obj, ref S[762]), N.visible, ref S[763], !J.T(J.Get(self, N.dead, ref S[761])));
_ = J.Set(J.Get(self, N.shell, ref S[765]), N.visible, ref S[766], true);
{ Arr t43 = J.It(J.Get(self, N.bowls, ref S[767])); for (int it43 = 0; it43 < t43.n; it43++) { Val b_193 = t43.a[it43];
{ _ = J.M(b_193, N.snuff, ref S[768]);
_ = J.Set(J.Get(b_193, N.obj, ref S[771]), N.visible, ref S[772], J.Get(self, N.awake, ref S[770]));
} } }
return default(Val);
}
public static Val Warden_37_wake(Val self) { _ = Guardian_35_wake(self);
{ Arr t45 = J.It(J.Get(self, N.bowls, ref S[773])); for (int it45 = 0; it45 < t45.n; it45++) { Val b_194 = t45.a[it45];
{ _ = J.Set(J.Get(b_194, N.obj, ref S[775]), N.visible, ref S[776], true);
} } }
return default(Val);
}
public static Val Warden_37_defeat(Val self) { _ = Guardian_35_defeat(self);
{ Arr t47 = J.It(J.Get(self, N.bowls, ref S[777])); for (int it47 = 0; it47 < t47.n; it47++) { Val b_195 = t47.a[it47];
{ _ = J.M(b_195, N.snuff, ref S[778]);
_ = J.Set(J.Get(b_195, N.obj, ref S[780]), N.visible, ref S[781], false);
} } }
return default(Val);
}
public static Val Warden_37_get_open(Val self) { return (Val)((J.N(J.Get(self, N.melt, ref S[783])) > 0d));
}
public static Val Warden_37_close(Val self) { _ = J.Set(self, N.melt, ref S[785], Lib.Min(J.N(J.Get(self, N.melt, ref S[784])), 0.3d));
return default(Val);
}
public static Val Warden_37_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[786], J.X(J.Get(self, N.pos, ref S[787]), ref S[788]), (J.Yn(J.Get(self, N.pos, ref S[789]), ref S[790]) + 3.4d), J.Z(J.Get(self, N.pos, ref S[791]), ref S[792]));
}
public static Val Warden_37_update(Val self, Val dt_196) { { Arr t49 = J.It(J.Get(self, N.bowls, ref S[793])); for (int it49 = 0; it49 < t49.n; it49++) { Val b_203 = t49.a[it49];
{ _ = J.M(b_203, N.update, ref S[794], dt_196, J.Get(self, N.G, ref S[795]));
if ((J.T(J.Get(b_203, N.lit, ref S[796])) && (J.Set(b_203, N.life, ref S[800], (J.Gn(b_203, N.life, ref S[799]) - J.N(dt_196))) <= 0d))) { _ = J.M(b_203, N.snuff, ref S[801]);
}
} } }
if (!J.T(J.M(self, N.tick, ref S[802], dt_196))) { return default(Val);
}
Val G_197 = J.Get(self, N.G, ref S[803]);
Val pl_198 = J.Get(G_197, N.player, ref S[804]);
Val p_199 = J.Get(self, N.pos, ref S[805]);
double dx_200 = (J.Xn(J.Get(pl_198, N.pos, ref S[806]), ref S[807]) - J.Xn(p_199, ref S[808]));
double dz_201 = (J.Zn(J.Get(pl_198, N.pos, ref S[809]), ref S[810]) - J.Zn(p_199, ref S[811]));
double d_202 = Lib.Hypot(dx_200, dz_201);
if ((J.N(J.Get(self, N.melt, ref S[813])) > 0d)) { _ = J.Set(self, N.melt, ref S[815], (J.N(J.Get(self, N.melt, ref S[814])) - J.N(dt_196)));
if ((J.N(J.Get(self, N.melt, ref S[817])) <= 0d)) { _ = J.Set(J.Get(self, N.shell, ref S[819]), N.visible, ref S[820], true);
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[821]), J.O(L0, 30d, 14677759d, 6d, 0.6d, 0.5d));
_ = J.Set(self, N.shotT, ref S[822], 1.2d);
}
} else { if ((d_202 > 2.6d)) { double sp_205 = (2.4d * J.N(dt_196));
_ = J.Set(p_199, N.x, ref S[824], (J.Xn(p_199, ref S[823]) + ((dx_200 / d_202) * sp_205)));
_ = J.Set(p_199, N.z, ref S[826], (J.Zn(p_199, ref S[825]) + ((dz_201 / d_202) * sp_205)));
_ = J.Set(self, N.walk, ref S[828], J.Add(J.Get(self, N.walk, ref S[827]), (Val)((J.N(dt_196) * 4d))));
}
double hp_204 = Lib.Hypot((J.Xn(p_199, ref S[829]) - J.Xn(J.Get(self, N.home, ref S[830]), ref S[831])), (J.Zn(p_199, ref S[832]) - J.Zn(J.Get(self, N.home, ref S[833]), ref S[834])));
if ((hp_204 > 20d)) { _ = J.Set(p_199, N.x, ref S[840], (J.Xn(J.Get(self, N.home, ref S[835]), ref S[836]) + (((J.Xn(p_199, ref S[837]) - J.Xn(J.Get(self, N.home, ref S[838]), ref S[839])) * 20d) / hp_204)));
_ = J.Set(p_199, N.z, ref S[846], (J.Zn(J.Get(self, N.home, ref S[841]), ref S[842]) + (((J.Zn(p_199, ref S[843]) - J.Zn(J.Get(self, N.home, ref S[844]), ref S[845])) * 20d) / hp_204)));
}
{ Arr t51 = J.It(J.Get(self, N.bowls, ref S[847])); for (int it51 = 0; it51 < t51.n; it51++) { Val b_206 = t51.a[it51];
{ if ((J.T(J.Get(b_206, N.lit, ref S[848])) && (Lib.Hypot((J.Xn(J.Get(b_206, N.pos, ref S[855]), ref S[856]) - J.Xn(p_199, ref S[857])), (J.Zn(J.Get(b_206, N.pos, ref S[858]), ref S[859]) - J.Zn(p_199, ref S[860]))) < 4.2d))) { _ = J.Set(self, N.melt, ref S[861], 6d);
_ = J.Set(self, N.took, ref S[862], 0d);
_ = J.Set(J.Get(self, N.shell, ref S[864]), N.visible, ref S[865], false);
_ = J.M(b_206, N.snuff, ref S[866]);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[867]), J.O(L1, 50d, 13626111d, 8d, 1d, 0.6d, 3d));
_ = J.M(J.Get(G_197, N.ui, ref S[868]), N.banner, ref S[869], "the ice melts", "Now!", "Its armour is gone");
break;
}
} } }
if (((J.Set(self, N.shotT, ref S[873], (J.Gn(self, N.shotT, ref S[872]) - J.N(dt_196))) <= 0d) && (d_202 > 4d))) { _ = J.Set(self, N.shotT, ref S[874], 3.2d);
Val from_207 = J.M(J.M(v3_30, N.set, ref S[875], J.X(p_199, ref S[876]), (J.Yn(p_199, ref S[877]) + 5.5d), J.Z(p_199, ref S[878])), N.clone, ref S[879]);
{ Arr t53 = (kept118 ??= J.It(J.A((-1d), 0d, 1d))); for (int it53 = 0; it53 < t53.n; it53++) { Val k_208 = t53.a[it53];
{ Val side_209 = J.M((Val)new Three.Vector3(((-dz_201) / d_202), 0d, (dx_200 / d_202)), N.multiplyScalar, ref S[880], (J.N(k_208) * 2.2d));
_ = J.M(self, N.shoot, ref S[881], from_207, J.M(J.M(v3b_31, N.set, ref S[882], (J.Xn(J.Get(pl_198, N.pos, ref S[883]), ref S[884]) + J.Xn(side_209, ref S[885])), (J.Yn(J.Get(pl_198, N.pos, ref S[886]), ref S[887]) + 1d), (J.Zn(J.Get(pl_198, N.pos, ref S[888]), ref S[889]) + J.Zn(side_209, ref S[890]))), N.clone, ref S[891]), 11d, 12576511d);
} } }
}
}
_ = J.Set(p_199, N.y, ref S[895], M_world.groundAt_144(J.Xn(p_199, ref S[892]), J.Zn(p_199, ref S[893]), (J.Yn(p_199, ref S[894]) + 3d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[896]), N.position, ref S[897]), N.copy, ref S[898], p_199);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[901]), N.rotation, ref S[902]), N.y, ref S[903], Lib.Atan2(dx_200, dz_201));
_ = J.Set(J.Tmp(out Val t55, J.Get(J.Get(self, N.obj, ref S[904]), N.position, ref S[905])), N.y, ref S[908], (J.Yn(t55, ref S[906]) + (Math.Abs(Lib.Sin(J.N(J.Get(self, N.walk, ref S[907])))) * 0.15d)));
if (J.NN(out Val t56, J.Get(J.Get(J.Get(self, N.inner, ref S[909]), N.material, ref S[910]), N.emissive, ref S[911]))) { _ = J.M(t56, N.setHex, ref S[912], ((J.Gn(self, N.hitT, ref S[914]) > 0d) ? 6965792d : (J.T(J.Get(self, N.open, ref S[915])) ? 4200456d : 0d))); }
_ = J.M(self, N.touch, ref S[916], 2d, 6d);
return default(Val);
}
public static Val Warden_37_fireAt(Val self, Val pos_210) { if (!J.T(J.Get(self, N.awake, ref S[917]))) { return (Val)(false);
}
bool hit_211 = false;
{ Arr t57 = J.It(J.Get(self, N.bowls, ref S[918])); for (int it57 = 0; it57 < t57.n; it57++) { Val b_212 = t57.a[it57];
{ if ((!J.T(J.Get(b_212, N.lit, ref S[919])) && (J.N(J.M(J.Get(b_212, N.top, ref S[922]), N.distanceTo, ref S[923], pos_210)) < 1.7d))) { _ = J.M(b_212, N.light, ref S[924], J.Get(self, N.G, ref S[925]), true);
_ = J.Set(b_212, N.life, ref S[926], 20d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(b_212, N.top, ref S[927]), J.O(L1, 40d, 16756832d, 7d, 1d, 0.5d, 3d));
_ = (hit_211 = true);
}
} } }
if ((J.N(J.M(pos_210, N.distanceTo, ref S[930], J.M(self, N.hitSphere, ref S[931]))) < 2.4d)) { if (J.T(J.Get(self, N.open, ref S[932]))) { _ = J.M(self, N.hurt, ref S[933], 1d, pos_210);
} else { _ = J.M(self, N.clang, ref S[934], pos_210);
}
_ = (hit_211 = true);
}
return (Val)(hit_211);
}
public static Val Warden_37_waterAt(Val self, Val pos_213, Val r_214) { if (!J.T(J.Get(self, N.awake, ref S[935]))) { return (Val)(false);
}
bool hit_215 = false;
{ Arr t58 = J.It(J.Get(self, N.bowls, ref S[936])); for (int it58 = 0; it58 < t58.n; it58++) { Val b_216 = t58.a[it58];
{ if ((J.T(J.Get(b_216, N.lit, ref S[937])) && (J.N(J.M(J.Get(b_216, N.top, ref S[940]), N.distanceTo, ref S[941], pos_213)) < J.N(J.Add(r_214, (Val)(1d)))))) { _ = J.M(b_216, N.snuff, ref S[942]);
_ = (hit_215 = true);
}
} } }
return (Val)(hit_215);
}
public static Val Warden_37_solidHit(Val self, Val pos_217) { return (J.T(out Val t59, J.Get(self, N.awake, ref S[943])) ? (Val)((J.N(J.M(pos_217, N.distanceTo, ref S[946], J.M(self, N.hitSphere, ref S[947]))) < 2.4d)) : t59);
}
public static Val Warden_37_targets(Val self, Val consider_218, Val wantFire_219) { if ((!J.T(J.Get(self, N.awake, ref S[948])) || !J.T(wantFire_219))) { return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[949]))) { _ = J.C(consider_218, J.M(J.M(self, N.hitSphere, ref S[950]), N.clone, ref S[951]), 0.5d);
} else { { Arr t60 = J.It(J.Get(self, N.bowls, ref S[952])); for (int it60 = 0; it60 < t60.n; it60++) { Val b_220 = t60.a[it60];
{ if (!J.T(J.Get(b_220, N.lit, ref S[953]))) { _ = J.C(consider_218, J.Get(b_220, N.top, ref S[954]), 0.2d);
}
} } }
}
return default(Val);
}
public static Val Warden_37_get_lamps(Val self) { return J.Get(self, N.bowls, ref S[955]);
}
public static Val Leviathan_40_ctor(Val self, Val G_221) { Val I_222 = default(Val);
_ = Guardian_35_ctor(self, G_221, "tide", "the Leviathan", "tide", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[956], "heart12");
_ = J.Set(self, N.intro, ref S[957], "Stranded at low tide");
_ = J.Set(self, N.hint, ref S[958], "Its hide is too wet to burn. Gust it dry first, then fire.");
I_222 = J.M(M_world.ISLANDS_128, N.find, ref S[959], J.F1((_46, i_224) => (Val)(J.Eq(J.Get(i_224, N.id, ref S[960]), (Val)("tide")))));
_ = J.Set(self, N.c, ref S[964], (Val)new Three.Vector3(J.Get(I_222, N.cx, ref S[961]), J.Get(I_222, N.cy, ref S[962]), J.Get(I_222, N.cz, ref S[963])));
_ = J.Set(self, N.ang, ref S[965], 0d);
_ = J.Set(self, N.dry, ref S[966], 0d);
_ = J.Set(self, N.mode, ref S[967], "swim");
_ = J.Set(self, N.shotT, ref S[968], 2.5d);
_ = J.Set(self, N.beach, ref S[969], Val.Null);
_ = J.Set(self, N.beaches, ref S[973], J.M(J.A(0.5d, 2.7d, 4.3d), N.map, ref S[970], J.F1((_47, a_225) => J.O(L9, a_225, (Val)new Three.Vector3((J.Gn(I_222, N.cx, ref S[971]) + (Lib.Cos(J.N(a_225)) * 15.5d)), 0d, (J.Gn(I_222, N.cz, ref S[972]) + (Lib.Sin(J.N(a_225)) * 15.5d)))))));
Val hide_223 = J.Set(self, N.hide, ref S[974], M_beasts.skin_7(J.O(L10, SEA_HIDE_39, 532522d)));
_ = J.Set(self, N.segs, ref S[975], J.A());
{ double k_226 = 0d;
for (; (k_226 < SEGS_38); k_226++) { { Val m_227 = lvl_34(J.M(M_beasts.BEASTS_24, N.leviathan, ref S[976], hide_223, k_226, SEGS_38, ((k_226 == 0d) ? 1.5d : (1.35d - (k_226 * 0.1d)))), (Val)("tide"));
_ = J.M(J.Get(G_221, N.scene, ref S[977]), N.add, ref S[978], m_227);
_ = J.M(J.Get(self, N.segs, ref S[979]), N.push, ref S[980], m_227);
} } }
_ = J.Set(self, N.steam, ref S[981], 0d);
_ = J.M(self, N.sleepPose, ref S[982]);
return default(Val);
}
public static Val Leviathan_40_get_pos2(Val self) { return J.Get(J.At(J.Get(self, N.segs, ref S[983]), 0d), N.position, ref S[984]);
}
public static Val Leviathan_40_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[985], "swim");
_ = J.Set(self, N.dry, ref S[986], 0d);
_ = J.Set(self, N.beach, ref S[987], Val.Null);
{ Arr t61 = J.It(J.Get(self, N.segs, ref S[988])); for (int it61 = 0; it61 < t61.n; it61++) { Val m_228 = t61.a[it61];
{ _ = J.Set(m_228, N.visible, ref S[991], (J.T(out Val t62, (Val)(!J.T(J.Get(self, N.dead, ref S[989])))) ? J.Get(self, N.awake, ref S[990]) : t62));
} } }
return default(Val);
}
public static Val Leviathan_40_wake(Val self) { _ = Guardian_35_wake(self);
{ Arr t63 = J.It(J.Get(self, N.segs, ref S[992])); for (int it63 = 0; it63 < t63.n; it63++) { Val m_229 = t63.a[it63];
{ _ = J.Set(m_229, N.visible, ref S[993], true);
} } }
_ = J.Set(self, N.mode, ref S[997], (J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[994]), N.tide, ref S[995]), N.phase, ref S[996]), (Val)("low")) ? "swim" : "swim"));
return default(Val);
}
public static Val Leviathan_40_defeat(Val self) { _ = Guardian_35_defeat(self);
{ Arr t64 = J.It(J.Get(self, N.segs, ref S[998])); for (int it64 = 0; it64 < t64.n; it64++) { Val m_230 = t64.a[it64];
{ _ = J.Set(m_230, N.visible, ref S[999], false);
} } }
return default(Val);
}
public static Val Leviathan_40_get_open(Val self) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[1000]), (Val)("stranded")) && (J.N(J.Get(self, N.dry, ref S[1002])) > 0d)));
}
public static Val Leviathan_40_close(Val self) { _ = J.Set(self, N.dry, ref S[1004], Lib.Min(J.N(J.Get(self, N.dry, ref S[1003])), 0.2d));
return default(Val);
}
public static Val Leviathan_40_hitSphere(Val self) { return J.Get(J.At(J.Get(self, N.segs, ref S[1005]), 0d), N.position, ref S[1006]);
}
public static Val Leviathan_40_update(Val self, Val dt_231) { if (!J.T(J.M(self, N.tick, ref S[1007], dt_231))) { if (J.T(J.Get(self, N.dead, ref S[1008]))) { { Arr t66 = J.It(J.Get(self, N.segs, ref S[1009])); for (int it66 = 0; it66 < t66.n; it66++) { Val m_237 = t66.a[it66];
{ _ = J.Set(m_237, N.visible, ref S[1010], false);
} } }
}
return default(Val);
}
Val G_232 = J.Get(self, N.G, ref S[1011]);
Val T_233 = J.Get(G_232, N.tide, ref S[1012]);
Val pl_234 = J.Get(G_232, N.player, ref S[1013]);
Val sy_235 = J.Get(T_233, N.seaY, ref S[1014]);
Val c_236 = J.Get(self, N.c, ref S[1015]);
if (J.Eq(J.Get(self, N.mode, ref S[1016]), (Val)("swim"))) { if (J.Eq(J.Get(T_233, N.phase, ref S[1017]), (Val)("low"))) { double pa_238 = default(double);
pa_238 = Lib.Atan2((J.Zn(J.Get(pl_234, N.pos, ref S[1018]), ref S[1019]) - J.Zn(c_236, ref S[1020])), (J.Xn(J.Get(pl_234, N.pos, ref S[1021]), ref S[1022]) - J.Xn(c_236, ref S[1023])));
_ = J.Set(self, N.beach, ref S[1034], J.M(J.Get(self, N.beaches, ref S[1024]), N.reduce, ref S[1025], J.F2((_56, a_239, b_240) => ((Math.Abs(Lib.Atan2(Lib.Sin((J.N(J.Get(b_240, N.a, ref S[1030])) - pa_238)), Lib.Cos((J.N(J.Get(b_240, N.a, ref S[1031])) - pa_238)))) < Math.Abs(Lib.Atan2(Lib.Sin((J.N(J.Get(a_239, N.a, ref S[1032])) - pa_238)), Lib.Cos((J.N(J.Get(a_239, N.a, ref S[1033])) - pa_238))))) ? b_240 : a_239))));
_ = J.Set(self, N.mode, ref S[1035], "stranded");
_ = J.Set(self, N.took, ref S[1036], 0d);
_ = J.Set(self, N.dry, ref S[1037], 0d);
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = J.M(J.Get(G_232, N.ui, ref S[1038]), N.banner, ref S[1039], "the tide goes out", "It is stranded", "Gust it dry, then fire");
} else { _ = J.Set(self, N.ang, ref S[1041], (J.Gn(self, N.ang, ref S[1040]) + (J.N(dt_231) * 0.32d)));
double rr_241 = 22.5d;
{ double k_243 = 0d;
for (; (k_243 < SEGS_38); k_243++) { { double a_244 = (J.Gn(self, N.ang, ref S[1042]) - (k_243 * 0.09d));
Val m_245 = J.At(J.Get(self, N.segs, ref S[1043]), k_243);
_ = J.M(J.Get(m_245, N.position, ref S[1044]), N.set, ref S[1045], (J.Xn(c_236, ref S[1046]) + (Lib.Cos(a_244) * rr_241)), ((J.N(sy_235) - 0.2d) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[1047])) * 2d) + (k_243 * 0.7d))) * 0.35d)), (J.Zn(c_236, ref S[1048]) + (Lib.Sin(a_244) * rr_241)));
_ = J.Set(J.Get(m_245, N.rotation, ref S[1050]), N.y, ref S[1051], (-a_244));
} } }
Val h_242 = J.At(J.Get(self, N.segs, ref S[1052]), 0d);
if ((J.Set(self, N.shotT, ref S[1056], (J.Gn(self, N.shotT, ref S[1055]) - J.N(dt_231))) < 0.8d)) { _ = J.Set(J.Tmp(out Val t68, J.Get(h_242, N.position, ref S[1057])), N.y, ref S[1060], (J.Yn(t68, ref S[1058]) + ((0.8d - Lib.Max(0d, J.Gn(self, N.shotT, ref S[1059]))) * 3d)));
}
if ((J.Gn(self, N.shotT, ref S[1062]) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1063], 3d);
_ = J.M(self, N.shoot, ref S[1064], J.M(J.Get(h_242, N.position, ref S[1065]), N.clone, ref S[1066]), J.M(v3_30, N.set, ref S[1067], J.X(J.Get(pl_234, N.pos, ref S[1068]), ref S[1069]), (J.Yn(J.Get(pl_234, N.pos, ref S[1070]), ref S[1071]) + 0.8d), J.Z(J.Get(pl_234, N.pos, ref S[1072]), ref S[1073])), 14d, 9427199d, 0.6d);
}
}
}
if (J.Eq(J.Get(self, N.mode, ref S[1074]), (Val)("stranded"))) { Val B_246 = J.Get(self, N.beach, ref S[1075]);
double ux_247 = Lib.Cos(J.N(J.Get(B_246, N.a, ref S[1076])));
double uz_248 = Lib.Sin(J.N(J.Get(B_246, N.a, ref S[1077])));
{ double k_250 = 0d;
for (; (k_250 < SEGS_38); k_250++) { { double r_251 = (15.5d + (k_250 * 2.1d));
double x_252 = ((J.Xn(c_236, ref S[1078]) + (ux_247 * r_251)) + ((Lib.Sin(((J.N(J.Get(self, N.t, ref S[1079])) * 3d) + k_250)) * 0.25d) * (J.T(k_250) ? 1d : 2d)));
double z_253 = (J.Zn(c_236, ref S[1080]) + (uz_248 * r_251));
Val m_254 = J.At(J.Get(self, N.segs, ref S[1081]), k_250);
_ = J.M(J.Get(m_254, N.position, ref S[1082]), N.set, ref S[1083], x_252, (Lib.Max(M_world.groundAt_144(x_252, z_253, (J.Yn(c_236, ref S[1084]) + 10d)), (J.N(sy_235) - 0.6d)) + 0.9d), z_253);
_ = J.Set(J.Get(m_254, N.rotation, ref S[1086]), N.y, ref S[1087], Lib.Atan2((-ux_247), (-uz_248)));
} } }
if ((J.N(J.Get(self, N.dry, ref S[1089])) > 0d)) { _ = J.Set(self, N.dry, ref S[1091], (J.N(J.Get(self, N.dry, ref S[1090])) - J.N(dt_231)));
if ((J.N(J.Get(self, N.dry, ref S[1093])) <= 0d)) { _ = J.M(J.Get(J.Get(self, N.hide, ref S[1094]), N.color, ref S[1095]), N.setHex, ref S[1096], SEA_HIDE_39);
}
}
if (J.Eq(J.Get(T_233, N.phase, ref S[1097]), (Val)("rising"))) { _ = J.Set(self, N.mode, ref S[1098], "swim");
_ = J.Set(self, N.dry, ref S[1099], 0d);
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1100]), N.color, ref S[1101]), N.setHex, ref S[1102], SEA_HIDE_39);
_ = J.Set(self, N.ang, ref S[1104], J.Get(B_246, N.a, ref S[1103]));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = J.Set(self, N.shotT, ref S[1105], 3d);
}
Val h_249 = J.Get(J.At(J.Get(self, N.segs, ref S[1106]), 0d), N.position, ref S[1107]);
if ((J.N(J.M(J.Get(pl_234, N.pos, ref S[1110]), N.distanceTo, ref S[1111], h_249)) < 2.3d)) { _ = J.M(pl_234, N.hurt, ref S[1112], h_249, G_232);
}
}
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1113]), N.emissive, ref S[1114]), N.setHex, ref S[1115], ((J.Gn(self, N.hitT, ref S[1117]) > 0d) ? 6965792d : (J.T(J.Get(self, N.open, ref S[1118])) ? 2758664d : 532522d)));
return default(Val);
}
public static Val Leviathan_40_gust(Val self, Val pl_255, Val f_256) { if (((!J.T(J.Get(self, N.awake, ref S[1119])) || !J.Eq(J.Get(self, N.mode, ref S[1120]), (Val)("stranded"))) || (J.N(J.Get(self, N.dry, ref S[1122])) > 0d))) { return default(Val);
}
Val h_257 = J.Get(J.At(J.Get(self, N.segs, ref S[1123]), 0d), N.position, ref S[1124]);
double dx_258 = (J.Xn(h_257, ref S[1125]) - J.Xn(J.Get(pl_255, N.pos, ref S[1126]), ref S[1127]));
double dz_259 = (J.Zn(h_257, ref S[1128]) - J.Zn(J.Get(pl_255, N.pos, ref S[1129]), ref S[1130]));
double d_260 = (J.T(out double t70, Lib.Hypot(dx_258, dz_259)) ? t70 : 1d);
if (((d_260 < 14d) && ((((dx_258 * J.Xn(f_256, ref S[1133])) + (dz_259 * J.Zn(f_256, ref S[1134]))) / d_260) > 0.4d))) { _ = J.Set(self, N.dry, ref S[1135], 7d);
_ = J.Set(self, N.took, ref S[1136], 0d);
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1137]), N.color, ref S[1138]), N.setHex, ref S[1139], 14207136d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
_ = M_fx.burst_22(h_257, J.O(L0, 40d, 15660799d, 7d, 0.8d, 0.5d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1140]), N.ui, ref S[1141]), N.banner, ref S[1142], "its hide dries", "Now!", "Burn it");
}
return default(Val);
}
public static Val Leviathan_40_fireAt(Val self, Val pos_261) { if (!J.T(J.Get(self, N.awake, ref S[1143]))) { return (Val)(false);
}
Val h_262 = J.Get(J.At(J.Get(self, N.segs, ref S[1144]), 0d), N.position, ref S[1145]);
if ((J.N(J.M(pos_261, N.distanceTo, ref S[1147], h_262)) > 2.2d)) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1148]))) { _ = J.M(self, N.hurt, ref S[1149], 1d, pos_261);
} else { _ = J.M(self, N.clang, ref S[1150], pos_261);
_ = M_fx.burst_22(h_262, J.O(L1, 14d, 15660799d, 3d, 0.6d, 0.5d, 2d));
}
return (Val)(true);
}
public static Val Leviathan_40_targets(Val self, Val consider_263, Val wantFire_264) { if (((J.T(J.Get(self, N.awake, ref S[1151])) && J.Eq(J.Get(self, N.mode, ref S[1152]), (Val)("stranded"))) && J.T(wantFire_264))) { _ = J.C(consider_263, J.M(J.Get(J.At(J.Get(self, N.segs, ref S[1153]), 0d), N.position, ref S[1154]), N.clone, ref S[1155]), 0.5d);
}
return default(Val);
}
public static Val Titan_42_ctor(Val self, Val G_267) { Val g_269 = default(Val);
_ = Guardian_35_ctor(self, G_267, "cinder", "the Slag Titan", "cinder", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1156], "heart6");
_ = J.Set(self, N.intro, ref S[1157], "Cool it, then break it");
_ = J.Set(self, N.hint, ref S[1158], "Fire only feeds it. Cool it with water until it turns to stone, then raise a Terra pillar under it.");
_ = J.Set(self, N.cool, ref S[1159], 0d);
_ = J.Set(self, N.wet, ref S[1160], 0d);
_ = J.Set(self, N.stone, ref S[1161], 0d);
_ = J.Set(self, N.shotT, ref S[1162], 2.5d);
_ = J.Set(self, N.ringT, ref S[1163], 4d);
_ = J.Set(self, N.walk, ref S[1164], 0d);
_ = J.Set(self, N.seen, ref S[1165], Lib.New_WeakSet());
_ = J.Set(self, N.home, ref S[1166], M_world.P_147((Val)("cinder"), 0d, 6d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1167]), N.copy, ref S[1168], J.Get(self, N.home, ref S[1169]));
_ = J.Set(self, N.hot, ref S[1170], crustMat_41());
Val rock_268 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 3814464d, true)));
g_269 = J.Get(self, N.obj, ref S[1171]);
Val add_270(Val geo_271, Val mat_272, double x_273, double y_274, double z_275) { Val m_276 = (Val)new Three.Mesh(geo_271, mat_272);
_ = J.M(J.Get(m_276, N.position, ref S[1172]), N.set, ref S[1173], x_273, y_274, z_275);
_ = J.Set(m_276, N.castShadow, ref S[1174], true);
_ = J.M(g_269, N.add, ref S[1175], m_276);
return m_276;
}
_ = J.Set(self, N.torso, ref S[1177], add_270((Val)new Three.DodecahedronGeometry(2d, 0d), J.Get(self, N.hot, ref S[1176]), 0d, 4d, 0d));
_ = add_270((Val)new Three.DodecahedronGeometry(1d, 0d), J.Get(self, N.hot, ref S[1178]), 0d, 6.4d, 0.3d);
_ = J.M(J.Get(add_270((Val)new Three.DodecahedronGeometry(0.62d, 0d), rock_268, 0d, 6.92d, 0.88d), N.scale, ref S[1179]), N.set, ref S[1180], 1.5d, 0.42d, 0.75d);
_ = J.M(J.Get(add_270((Val)new Three.DodecahedronGeometry(0.6d, 0d), rock_268, 0d, 5.75d, 0.75d), N.scale, ref S[1181]), N.set, ref S[1182], 1.4d, 0.6d, 1d);
{ Arr t71 = (kept119 ??= J.It(J.A((-1d), 1d))); for (int it71 = 0; it71 < t71.n; it71++) { Val sx_277 = t71.a[it71];
{ _ = add_270((Val)new Three.DodecahedronGeometry(1.1d, 0d), rock_268, (J.N(sx_277) * 2.6d), 4.6d, 0d);
_ = add_270((Val)new Three.CylinderGeometry(0.6d, 0.9d, 2.6d, 6d), rock_268, (J.N(sx_277) * 2.9d), 2.6d, 0.2d);
_ = add_270((Val)new Three.CylinderGeometry(0.7d, 0.9d, 2.2d, 6d), rock_268, (J.N(sx_277) * 1d), 1.1d, 0d);
} } }
{ double k_278 = 0d;
for (; (k_278 < 8d); k_278++) { { double a_279 = (((k_278 / 8d) * Math.PI) * 2d);
Val sp_280 = add_270((Val)new Three.ConeGeometry(0.35d, 1.4d, 4d), rock_268, (Lib.Cos(a_279) * 1.6d), (4.8d + ((k_278 % 2d) * 0.6d)), (Lib.Sin(a_279) * 1.6d));
_ = J.M(J.Get(sp_280, N.rotation, ref S[1183]), N.set, ref S[1184], (Lib.Sin(a_279) * 0.8d), 0d, ((-Lib.Cos(a_279)) * 0.8d));
} } }
_ = J.Set(self, N.eyes, ref S[1186], J.M(J.A((-1d), 1d), N.map, ref S[1185], J.F1((_62, sx_281) => add_270(M_entities.sulkEye_60(0.26d, sx_281, 0.25d, 0.45d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16771488d)), (J.N(sx_281) * 0.38d), 6.52d, 1.24d))));
_ = J.Set(self, N.glow, ref S[1187], M_fx.glowSprite_24((Val)(16738848d), 9d, 0.35d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[1190]), N.position, ref S[1191]), N.y, ref S[1192], 4d);
_ = J.M(g_269, N.add, ref S[1193], J.Get(self, N.glow, ref S[1194]));
_ = J.M(self, N.sleepPose, ref S[1195]);
return default(Val);
}
public static Val Titan_42_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1196]), N.copy, ref S[1197], J.Get(self, N.home, ref S[1198]));
_ = J.Set(self, N.cool, ref S[1199], 0d);
_ = J.Set(self, N.stone, ref S[1200], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1201]), N.position, ref S[1202]), N.copy, ref S[1203], J.Get(self, N.pos, ref S[1204]));
_ = J.Set(J.Get(self, N.obj, ref S[1207]), N.visible, ref S[1208], !J.T(J.Get(self, N.dead, ref S[1206])));
_ = J.M(self, N.paint, ref S[1209]);
return default(Val);
}
public static Val Titan_42_paint(Val self) { double k_282 = ((J.N(J.Get(self, N.stone, ref S[1211])) > 0d) ? 0d : (1d - J.Gn(self, N.cool, ref S[1212])));
_ = J.Set(J.Get(self, N.hot, ref S[1214]), N.emissiveIntensity, ref S[1215], (0.08d + (0.6d * k_282)));
_ = J.M(J.Get(J.Get(self, N.hot, ref S[1216]), N.color, ref S[1217]), N.setHex, ref S[1218], ((J.N(J.Get(self, N.stone, ref S[1220])) > 0d) ? 6972528d : 3811882d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[1223]), N.material, ref S[1224]), N.opacity, ref S[1225], (0.35d * k_282));
return default(Val);
}
public static Val Titan_42_get_open(Val self) { return (Val)((J.N(J.Get(self, N.stone, ref S[1227])) > 0d));
}
public static Val Titan_42_close(Val self) { _ = J.Set(self, N.stone, ref S[1229], Lib.Min(J.N(J.Get(self, N.stone, ref S[1228])), 0.3d));
return default(Val);
}
public static Val Titan_42_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1230], J.X(J.Get(self, N.pos, ref S[1231]), ref S[1232]), (J.Yn(J.Get(self, N.pos, ref S[1233]), ref S[1234]) + 4d), J.Z(J.Get(self, N.pos, ref S[1235]), ref S[1236]));
}
public static Val Titan_42_update(Val self, Val dt_283) { if (!J.T(J.M(self, N.tick, ref S[1237], dt_283))) { return default(Val);
}
Val G_284 = J.Get(self, N.G, ref S[1238]);
Val pl_285 = J.Get(G_284, N.player, ref S[1239]);
Val p_286 = J.Get(self, N.pos, ref S[1240]);
double dx_287 = (J.Xn(J.Get(pl_285, N.pos, ref S[1241]), ref S[1242]) - J.Xn(p_286, ref S[1243]));
double dz_288 = (J.Zn(J.Get(pl_285, N.pos, ref S[1244]), ref S[1245]) - J.Zn(p_286, ref S[1246]));
double d_289 = Lib.Hypot(dx_287, dz_288);
if ((J.N(J.Get(self, N.stone, ref S[1248])) > 0d)) { _ = J.Set(self, N.stone, ref S[1250], (J.N(J.Get(self, N.stone, ref S[1249])) - J.N(dt_283)));
if ((J.N(J.Get(self, N.stone, ref S[1252])) <= 0d)) { _ = J.Set(self, N.cool, ref S[1253], 0d);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1254]), J.O(L1, 50d, 16742954d, 8d, 0.8d, 0.6d, 3d));
_ = J.M(self, N.ringOut, ref S[1255], p_286, 16742954d, 9d);
_ = J.Set(self, N.shotT, ref S[1256], 1.5d);
}
{ Arr t76 = J.It(J.Get(J.Get(G_284, N.spells, ref S[1257]), N.pillars, ref S[1258])); for (int it76 = 0; it76 < t76.n; it76++) { Val q_290 = t76.a[it76];
{ if (!J.T(J.M(J.Get(self, N.seen, ref S[1259]), N.has, ref S[1260], q_290))) { _ = J.M(J.Get(self, N.seen, ref S[1261]), N.add, ref S[1262], q_290);
if (((Lib.Hypot((J.Xn(q_290, ref S[1267]) - J.Xn(p_286, ref S[1268])), (J.Zn(q_290, ref S[1269]) - J.Zn(p_286, ref S[1270]))) < 3d) && J.T(J.Get(q_290, N.rising, ref S[1271])))) { _ = J.M(self, N.hurt, ref S[1272], 2d, J.M(J.M(self, N.hitSphere, ref S[1273]), N.clone, ref S[1274]));
_ = J.M(G_284, N.shake, ref S[1275], 0.5d);
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1276]), J.O(L1, 40d, 9077904d, 9d, 0.8d, 0.6d, 4d));
}
}
} } }
} else { { Arr t77 = J.It(J.Get(J.Get(G_284, N.spells, ref S[1277]), N.pillars, ref S[1278])); for (int it77 = 0; it77 < t77.n; it77++) { Val q_292 = t77.a[it77];
{ _ = J.M(J.Get(self, N.seen, ref S[1279]), N.add, ref S[1280], q_292);
} } }
_ = J.Set(self, N.cool, ref S[1282], Lib.Max(0d, (J.Gn(self, N.cool, ref S[1281]) - (J.N(dt_283) * 0.12d))));
if ((d_289 > 3d)) { double sp_293 = ((2.3d * (1d - (J.Gn(self, N.cool, ref S[1283]) * 0.6d))) * J.N(dt_283));
_ = J.Set(p_286, N.x, ref S[1285], (J.Xn(p_286, ref S[1284]) + ((dx_287 / d_289) * sp_293)));
_ = J.Set(p_286, N.z, ref S[1287], (J.Zn(p_286, ref S[1286]) + ((dz_288 / d_289) * sp_293)));
_ = J.Set(self, N.walk, ref S[1289], J.Add(J.Get(self, N.walk, ref S[1288]), (Val)((J.N(dt_283) * 3.5d))));
}
double hp_291 = Lib.Hypot((J.Xn(p_286, ref S[1290]) - J.Xn(J.Get(self, N.home, ref S[1291]), ref S[1292])), (J.Zn(p_286, ref S[1293]) - J.Zn(J.Get(self, N.home, ref S[1294]), ref S[1295])));
if ((hp_291 > 18d)) { _ = J.Set(p_286, N.x, ref S[1301], (J.Xn(J.Get(self, N.home, ref S[1296]), ref S[1297]) + (((J.Xn(p_286, ref S[1298]) - J.Xn(J.Get(self, N.home, ref S[1299]), ref S[1300])) * 18d) / hp_291)));
_ = J.Set(p_286, N.z, ref S[1307], (J.Zn(J.Get(self, N.home, ref S[1302]), ref S[1303]) + (((J.Zn(p_286, ref S[1304]) - J.Zn(J.Get(self, N.home, ref S[1305]), ref S[1306])) * 18d) / hp_291)));
}
if (((J.Set(self, N.shotT, ref S[1311], (J.Gn(self, N.shotT, ref S[1310]) - J.N(dt_283))) <= 0d) && (d_289 > 5d))) { _ = J.Set(self, N.shotT, ref S[1312], 2.8d);
_ = J.M(self, N.shoot, ref S[1313], J.M(J.M(v3_30, N.set, ref S[1314], J.X(p_286, ref S[1315]), (J.Yn(p_286, ref S[1316]) + 6.5d), J.Z(p_286, ref S[1317])), N.clone, ref S[1318]), J.M(J.M(v3b_31, N.set, ref S[1319], (J.Xn(J.Get(pl_285, N.pos, ref S[1320]), ref S[1321]) + (J.Xn(J.Get(pl_285, N.vel, ref S[1322]), ref S[1323]) * 0.5d)), (J.Yn(J.Get(pl_285, N.pos, ref S[1324]), ref S[1325]) + 0.5d), (J.Zn(J.Get(pl_285, N.pos, ref S[1326]), ref S[1327]) + (J.Zn(J.Get(pl_285, N.vel, ref S[1328]), ref S[1329]) * 0.5d))), N.clone, ref S[1330]), 11d, 16742954d, 0.9d);
}
if (((J.Set(self, N.ringT, ref S[1334], (J.N(J.Get(self, N.ringT, ref S[1333])) - J.N(dt_283))) <= 0d) && (d_289 < 8d))) { _ = J.Set(self, N.ringT, ref S[1335], 4d);
_ = J.M(self, N.ringOut, ref S[1336], p_286, 16742954d, 9d);
}
}
_ = J.Set(p_286, N.y, ref S[1340], M_world.groundAt_144(J.Xn(p_286, ref S[1337]), J.Zn(p_286, ref S[1338]), (J.Yn(p_286, ref S[1339]) + 3d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1341]), N.position, ref S[1342]), N.copy, ref S[1343], p_286);
_ = J.Set(J.Tmp(out Val t78, J.Get(J.Get(self, N.obj, ref S[1344]), N.position, ref S[1345])), N.y, ref S[1348], (J.Yn(t78, ref S[1346]) + (Math.Abs(Lib.Sin(J.N(J.Get(self, N.walk, ref S[1347])))) * 0.2d)));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1351]), N.rotation, ref S[1352]), N.y, ref S[1353], Lib.Atan2(dx_287, dz_288));
if ((J.Gn(self, N.hitT, ref S[1355]) > 0d)) { _ = J.M(J.Get(J.Get(self, N.hot, ref S[1356]), N.color, ref S[1357]), N.setHex, ref S[1358], 11172442d);
}
_ = J.M(self, N.paint, ref S[1359]);
_ = J.M(self, N.touch, ref S[1360], 2.3d, 7d);
if (((J.N(J.Get(self, N.stone, ref S[1362])) <= 0d) && (Lib.Random() < (J.N(dt_283) * 20d)))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[1363], (J.Xn(p_286, ref S[1364]) + ((Lib.Random() - 0.5d) * 3d)), ((J.Yn(p_286, ref S[1365]) + 3d) + (Lib.Random() * 3d)), (J.Zn(p_286, ref S[1366]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 16747066d, 0.6d, 0.3d));
}
return default(Val);
}
public static Val Titan_42_waterAt(Val self, Val pos_294, Val r_295) { if (((!J.T(J.Get(self, N.awake, ref S[1367])) || (J.N(J.Get(self, N.stone, ref S[1369])) > 0d)) || (J.N(J.M(pos_294, N.distanceTo, ref S[1372], J.M(self, N.hitSphere, ref S[1373]))) > J.N(J.Add(r_295, (Val)(2.6d)))))) { return (Val)(false);
}
_ = J.Set(self, N.cool, ref S[1375], (J.Gn(self, N.cool, ref S[1374]) + 0.38d));
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1376]), J.O(L1, 30d, 15659252d, 5d, 0.9d, 0.6d, 3d));
if ((J.Gn(self, N.cool, ref S[1378]) >= 1d)) { _ = J.Set(self, N.stone, ref S[1379], 6d);
_ = J.Set(self, N.took, ref S[1380], 0d);
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[1381]), N.ui, ref S[1382]), N.banner, ref S[1383], "its skin turns to stone", "Now!", "Raise a pillar under it");
}
return (Val)(true);
}
public static Val Titan_42_fireAt(Val self, Val pos_296) { if ((!J.T(J.Get(self, N.awake, ref S[1384])) || (J.N(J.M(pos_296, N.distanceTo, ref S[1387], J.M(self, N.hitSphere, ref S[1388]))) > 2.6d))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.stone, ref S[1390])) <= 0d)) { if (((J.Gn(self, N.hp, ref S[1393]) < J.Gn(self, N.maxHp, ref S[1394])) && (Lib.Random() < 0.5d))) { _ = J.Set(self, N.hp, ref S[1396], (J.Gn(self, N.hp, ref S[1395]) + 1d));
}
_ = J.Set(self, N.cool, ref S[1398], Lib.Max(0d, (J.Gn(self, N.cool, ref S[1397]) - 0.3d)));
_ = J.M(self, N.clang, ref S[1399], pos_296);
} else { _ = J.M(self, N.clang, ref S[1400], pos_296);
}
return (Val)(true);
}
public static Val Titan_42_solidHit(Val self, Val pos_297) { return (J.T(out Val t80, J.Get(self, N.awake, ref S[1401])) ? (Val)((J.N(J.M(pos_297, N.distanceTo, ref S[1404], J.M(self, N.hitSphere, ref S[1405]))) < 2.6d)) : t80);
}
public static Val Titan_42_targets(Val self, Val consider_298, Val wantFire_299, Val wantWater_300) { if (!J.T(J.Get(self, N.awake, ref S[1406]))) { return default(Val);
}
if ((J.T(wantWater_300) && (J.N(J.Get(self, N.stone, ref S[1408])) <= 0d))) { _ = J.C(consider_298, J.M(J.M(self, N.hitSphere, ref S[1409]), N.clone, ref S[1410]), 0.5d);
}
if (((J.N(J.Get(self, N.stone, ref S[1412])) > 0d) && J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[1413]), N.spells, ref S[1414]), N.kind, ref S[1415]), (Val)("terra")))) { _ = J.C(consider_298, J.M(J.M(J.Get(self, N.pos, ref S[1416]), N.clone, ref S[1417]), N.setY, ref S[1418], (J.Yn(J.Get(self, N.pos, ref S[1419]), ref S[1420]) + 0.3d)), 0.8d);
}
return default(Val);
}
public static Val Thornmother_43_ctor(Val self, Val G_301) { Val g_302 = default(Val);
_ = Guardian_35_ctor(self, G_301, "bloom", "the Thornmother", "bloom", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1421], "heart13");
_ = J.Set(self, N.intro, ref S[1422], "Water makes it bloom");
_ = J.Set(self, N.hint, ref S[1423], "Thorns turn fire away. Water it: three splashes and it opens.");
_ = J.Set(self, N.home, ref S[1424], M_world.P_147((Val)("bloom"), 0d, 14d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1425]), N.copy, ref S[1426], J.Get(self, N.home, ref S[1427]));
_ = J.Set(self, N.wet, ref S[1428], 0d);
_ = J.Set(self, N.wetT, ref S[1429], 0d);
_ = J.Set(self, N.openT, ref S[1430], 0d);
_ = J.Set(self, N.shotT, ref S[1431], 3d);
_ = J.Set(self, N.ringT, ref S[1432], 5d);
g_302 = J.Get(self, N.obj, ref S[1433]);
Val add_303(Val geo_305, Val mat_306, double x_307, double y_308, double z_309, Val p74_5) { Val par_310 = J.Def(p74_5) ? p74_5 : g_302;
Val m_311 = (Val)new Three.Mesh(geo_305, mat_306);
_ = J.M(J.Get(m_311, N.position, ref S[1434]), N.set, ref S[1435], x_307, y_308, z_309);
_ = J.Set(m_311, N.castShadow, ref S[1436], true);
_ = J.M(par_310, N.add, ref S[1437], m_311);
return m_311;
}
Val q_304 = J.M(M_beasts.BEASTS_24, N.thornmother, ref S[1438], g_302, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.stem, ref S[1440], J.Get(q_304, N.stem, ref S[1439]));
_ = J.Set(self, N.head, ref S[1442], J.Get(q_304, N.head, ref S[1441]));
_ = J.Set(self, N.petals, ref S[1444], J.Get(q_304, N.petals, ref S[1443]));
_ = J.Set(self, N.core, ref S[1446], add_303((Val)new Three.IcosahedronGeometry(0.9d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16769136d)), 0d, 0d, 0d, J.Get(self, N.head, ref S[1445])));
_ = J.Set(self, N.coreGlow, ref S[1447], M_fx.glowSprite_24((Val)(16769136d), 0.01d, 0.8d));
_ = J.M(J.Get(self, N.head, ref S[1448]), N.add, ref S[1449], J.Get(self, N.coreGlow, ref S[1450]));
_ = J.M(self, N.sleepPose, ref S[1451]);
return default(Val);
}
public static Val Thornmother_43_sleepPose(Val self) { _ = J.Set(self, N.wet, ref S[1452], 0d);
_ = J.Set(self, N.openT, ref S[1453], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1454]), N.position, ref S[1455]), N.copy, ref S[1456], J.Get(self, N.home, ref S[1457]));
_ = J.Set(J.Get(self, N.obj, ref S[1460]), N.visible, ref S[1461], !J.T(J.Get(self, N.dead, ref S[1459])));
_ = J.M(J.Get(self, N.petals, ref S[1462]), N.forEach, ref S[1463], J.F1((_76, p_312) => (Val)(J.Set(J.Get(p_312, N.rotation, ref S[1465]), N.x, ref S[1466], (-0.1d)))));
return default(Val);
}
public static Val Thornmother_43_get_open(Val self) { return (Val)((J.Gn(self, N.openT, ref S[1468]) > 0d));
}
public static Val Thornmother_43_close(Val self) { _ = J.Set(self, N.openT, ref S[1470], Lib.Min(J.Gn(self, N.openT, ref S[1469]), 0.4d));
return default(Val);
}
public static Val Thornmother_43_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1471], J.X(J.Get(self, N.pos, ref S[1472]), ref S[1473]), (J.Yn(J.Get(self, N.pos, ref S[1474]), ref S[1475]) + 7d), J.Z(J.Get(self, N.pos, ref S[1476]), ref S[1477]));
}
public static Val Thornmother_43_update(Val self, Val dt_313) { double want_318 = default(double);
if (!J.T(J.M(self, N.tick, ref S[1478], dt_313))) { return default(Val);
}
Val G_314 = J.Get(self, N.G, ref S[1479]);
Val pl_315 = J.Get(G_314, N.player, ref S[1480]);
Val p_316 = J.Get(self, N.pos, ref S[1481]);
double d_317 = Lib.Hypot((J.Xn(J.Get(pl_315, N.pos, ref S[1482]), ref S[1483]) - J.Xn(p_316, ref S[1484])), (J.Zn(J.Get(pl_315, N.pos, ref S[1485]), ref S[1486]) - J.Zn(p_316, ref S[1487])));
if ((J.Gn(self, N.openT, ref S[1489]) > 0d)) { _ = J.Set(self, N.openT, ref S[1491], (J.Gn(self, N.openT, ref S[1490]) - J.N(dt_313)));
if ((J.Gn(self, N.openT, ref S[1493]) <= 0d)) { _ = J.Set(self, N.wet, ref S[1494], 0d);
_ = J.M(self, N.ringOut, ref S[1495], p_316, 12597866d, 8d);
_ = M_audio.sfx_20((Val)("burn"), 1d);
}
} else { if ((J.Set(self, N.wetT, ref S[1499], (J.Gn(self, N.wetT, ref S[1498]) - J.N(dt_313))) <= 0d)) { _ = J.Set(self, N.wet, ref S[1500], 0d);
}
if ((J.Set(self, N.shotT, ref S[1504], (J.Gn(self, N.shotT, ref S[1503]) - J.N(dt_313))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1505], 2.2d);
Val from_319 = J.M(J.M(self, N.hitSphere, ref S[1506]), N.clone, ref S[1507]);
_ = J.M(self, N.shoot, ref S[1508], from_319, J.M(v3_30, N.set, ref S[1509], (J.Xn(J.Get(pl_315, N.pos, ref S[1510]), ref S[1511]) + (J.Xn(J.Get(pl_315, N.vel, ref S[1512]), ref S[1513]) * 0.5d)), (J.Yn(J.Get(pl_315, N.pos, ref S[1514]), ref S[1515]) + 0.5d), (J.Zn(J.Get(pl_315, N.pos, ref S[1516]), ref S[1517]) + (J.Zn(J.Get(pl_315, N.vel, ref S[1518]), ref S[1519]) * 0.5d))), 11d, 10145866d, 0.9d);
}
if ((J.Set(self, N.ringT, ref S[1523], (J.N(J.Get(self, N.ringT, ref S[1522])) - J.N(dt_313))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[1524], ((d_317 < 9d) ? 3.5d : 6d));
_ = J.M(self, N.ringOut, ref S[1525], p_316, 6961738d, 8d);
}
}
want_318 = ((J.Gn(self, N.openT, ref S[1527]) > 0d) ? 1.3d : ((-0.1d) + (J.N(J.Get(self, N.wet, ref S[1528])) * 0.25d)));
_ = J.M(J.Get(self, N.petals, ref S[1529]), N.forEach, ref S[1530], J.F1((_81, q_320) => (Val)(J.Set(J.Tmp(out Val t83, J.Get(q_320, N.rotation, ref S[1531])), N.x, ref S[1535], (J.Xn(t83, ref S[1532]) + ((want_318 - J.Xn(J.Get(q_320, N.rotation, ref S[1533]), ref S[1534])) * Lib.Min(1d, (J.N(dt_313) * 4d))))))));
_ = J.M(J.Get(J.Get(self, N.coreGlow, ref S[1536]), N.scale, ref S[1537]), N.setScalar, ref S[1538], ((J.Gn(self, N.openT, ref S[1540]) > 0d) ? 5d : 0.01d));
_ = J.Set(J.Tmp(out Val t84, J.Get(J.Get(self, N.head, ref S[1541]), N.rotation, ref S[1542])), N.y, ref S[1546], (J.Yn(t84, ref S[1543]) + (J.N(dt_313) * ((J.Gn(self, N.openT, ref S[1545]) > 0d) ? 0.2d : 0.6d))));
if (J.NN(out Val t85, J.Get(J.Get(J.Get(self, N.stem, ref S[1547]), N.material, ref S[1548]), N.emissive, ref S[1549]))) { _ = J.M(t85, N.setHex, ref S[1550], ((J.Gn(self, N.hitT, ref S[1552]) > 0d) ? 5913104d : 0d)); }
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1553]), N.position, ref S[1554]), N.copy, ref S[1555], p_316);
_ = J.M(self, N.touch, ref S[1556], 3.2d, 4d);
return default(Val);
}
public static Val Thornmother_43_waterAt(Val self, Val pos_321, Val r_322) { if (!J.T(J.Get(self, N.awake, ref S[1557]))) { return (Val)(false);
}
Val hs_323 = J.M(self, N.hitSphere, ref S[1558]);
if (((Lib.Hypot((J.Xn(pos_321, ref S[1563]) - J.Xn(hs_323, ref S[1564])), (J.Zn(pos_321, ref S[1565]) - J.Zn(hs_323, ref S[1566]))) > J.N(J.Add((Val)(3.6d), r_322))) || (J.Yn(pos_321, ref S[1569]) > (J.Yn(hs_323, ref S[1570]) + 3d)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1571]))) { _ = J.M(self, N.hurt, ref S[1572], 1d, pos_321);
return (Val)(true);
}
_ = (J.N(J.Set(self, N.wet, ref S[1574], J.N(J.Get(self, N.wet, ref S[1573])) + 1d)) - 1d);
_ = J.Set(self, N.wetT, ref S[1575], 6d);
_ = M_audio.sfx_20((Val)("splash"), 1d);
if ((J.N(J.Get(self, N.wet, ref S[1577])) >= 3d)) { _ = J.Set(self, N.openT, ref S[1578], 6.5d);
_ = J.Set(self, N.took, ref S[1579], 0d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[1580]), N.ui, ref S[1581]), N.banner, ref S[1582], "it blooms", "Now!", "Its heart is open");
_ = M_fx.burst_22(hs_323, J.O(L0, 50d, 16747200d, 6d, 0.8d, 0.5d));
} else { _ = J.M(J.Get(self, N.G, ref S[1583]), N.hintOnce, ref S[1584], "guard-bloom-w", "It drinks it in. Again!", 4d);
}
return (Val)(true);
}
public static Val Thornmother_43_fireAt(Val self, Val pos_324, Val r_325) { if (!J.T(J.Get(self, N.awake, ref S[1585]))) { return (Val)(false);
}
Val hs_326 = J.M(self, N.hitSphere, ref S[1586]);
if (((J.N(J.M(pos_324, N.distanceTo, ref S[1588], hs_326)) > J.N(J.Add((Val)(2.8d), r_325))) && (Lib.Hypot((J.Xn(pos_324, ref S[1593]) - J.Xn(hs_326, ref S[1594])), (J.Zn(pos_324, ref S[1595]) - J.Zn(hs_326, ref S[1596]))) > 3.4d))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1597]))) { _ = J.M(self, N.hurt, ref S[1598], 1d, pos_324);
} else { _ = J.M(self, N.clang, ref S[1599], pos_324);
}
return (Val)(true);
}
public static Val Thornmother_43_pound(Val self, Val p_327) { if (((J.T(J.Get(self, N.awake, ref S[1600])) && J.T(J.Get(self, N.open, ref S[1601]))) && (Lib.Hypot((J.Xn(p_327, ref S[1608]) - J.Xn(J.Get(self, N.pos, ref S[1609]), ref S[1610])), (J.Zn(p_327, ref S[1611]) - J.Zn(J.Get(self, N.pos, ref S[1612]), ref S[1613]))) < 5d))) { _ = J.M(self, N.hurt, ref S[1614], 2d, J.M(J.M(self, N.hitSphere, ref S[1615]), N.clone, ref S[1616]));
}
return default(Val);
}
public static Val Thornmother_43_targets(Val self, Val consider_328, Val wantFire_329, Val wantWater_330) { if (!J.T(J.Get(self, N.awake, ref S[1617]))) { return default(Val);
}
if ((J.T(J.Get(self, N.open, ref S[1618])) || J.T(wantWater_330))) { _ = J.C(consider_328, J.M(J.M(self, N.hitSphere, ref S[1619]), N.clone, ref S[1620]), 0.5d);
}
return default(Val);
}
public static Val Shade_44_ctor(Val self, Val G_331) { _ = Guardian_35_ctor(self, G_331, "moon", "the Pale Shade", "moon", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1621], "heart14");
_ = J.Set(self, N.intro, ref S[1622], "Only light makes it solid");
_ = J.Set(self, N.hint, ref S[1623], "It is only a shadow in the dark. Light its lamps and draw it into the light.");
_ = J.Set(self, N.home, ref S[1624], M_world.P_147((Val)("moon"), 0d, 8d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1625]), N.copy, ref S[1626], J.Get(self, N.home, ref S[1627]));
_ = J.Set(J.Tmp(out Val t86, J.Get(self, N.pos, ref S[1628])), N.y, ref S[1630], (J.Yn(t86, ref S[1629]) + 2d));
_ = J.Set(self, N.shotT, ref S[1631], 3d);
_ = J.Set(self, N.inLight, ref S[1632], 0d);
_ = J.Set(self, N.lingers, ref S[1633], 0d);
_ = J.Set(self, N.ang, ref S[1634], 0d);
{ Val m_332 = M_entities.gloomMat_58(J.O(L12, 1710640d, 789532d, true, true, 0.35d, Three.DoubleSide, 10135807d));
Val q_333 = J.M(M_beasts.BEASTS_24, N.shade, ref S[1635], J.Get(self, N.obj, ref S[1636]), m_332);
_ = J.Set(self, N.body, ref S[1638], J.Get(q_333, N.body, ref S[1637]));
_ = J.Set(self, N.headM, ref S[1640], J.Get(q_333, N.headM, ref S[1639]));
_ = J.Set(self, N.eyes, ref S[1642], J.Get(q_333, N.eyes, ref S[1641]));
}
_ = J.Set(self, N.lamps, ref S[1653], J.M(J.A((-1d), 1d), N.map, ref S[1643], J.F2((_87, s_334, i_335) => { Val q_336 = M_world.P_147((Val)("moon"), (J.N(s_334) * 11d), 4d, 0d);
Val b_337 = J.New((Val)M_entities.Brazier_49, ("shade" + J.S(i_335)), q_336, J.Get(G_331, N.scene, ref S[1644]));
_ = J.Set(J.Get(J.Get(b_337, N.obj, ref S[1647]), N.userData, ref S[1648]), N.level, ref S[1649], "moon");
_ = J.Set(b_337, N.isle, ref S[1650], "moon");
_ = J.M(J.Get(G_331, N.allLamps, ref S[1651]), N.push, ref S[1652], b_337);
return b_337;
})));
_ = J.M(self, N.sleepPose, ref S[1654]);
return default(Val);
}
public static Val Shade_44_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1655]), N.copy, ref S[1656], J.Get(self, N.home, ref S[1657]));
_ = J.Set(J.Get(self, N.pos, ref S[1665]), N.y, ref S[1666], (M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[1659]), ref S[1660]), J.Zn(J.Get(self, N.home, ref S[1661]), ref S[1662]), (J.Yn(J.Get(self, N.home, ref S[1663]), ref S[1664]) + 5d)) + 0.5d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1667]), N.position, ref S[1668]), N.copy, ref S[1669], J.Get(self, N.pos, ref S[1670]));
_ = J.Set(J.Get(self, N.obj, ref S[1673]), N.visible, ref S[1674], !J.T(J.Get(self, N.dead, ref S[1672])));
_ = J.Set(self, N.inLight, ref S[1675], 0d);
_ = J.Set(self, N.lingers, ref S[1676], 0d);
return default(Val);
}
public static Val Shade_44_litLamp(Val self) { return (J.T(out Val t90, J.M(J.Get(self, N.lamps, ref S[1677]), N.find, ref S[1678], J.F1((_90, l_338) => (J.T(out Val t91, J.Get(l_338, N.lit, ref S[1679])) ? (Val)((Lib.Hypot((J.Xn(J.Get(l_338, N.pos, ref S[1688]), ref S[1689]) - J.Xn(J.Get(self, N.pos, ref S[1690]), ref S[1691])), (J.Zn(J.Get(l_338, N.pos, ref S[1692]), ref S[1693]) - J.Zn(J.Get(self, N.pos, ref S[1694]), ref S[1695]))) < 6.5d)) : t91)))) ? t90 : Val.Null);
}
public static Val Shade_44_get_open(Val self) { return (Val)((J.N(J.Get(self, N.inLight, ref S[1697])) > 0d));
}
public static Val Shade_44_close(Val self) { _ = J.Set(self, N.flee, ref S[1698], 3d);
_ = J.Set(self, N.inLight, ref S[1699], 0d);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
return default(Val);
}
public static Val Shade_44_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1700], J.X(J.Get(self, N.pos, ref S[1701]), ref S[1702]), (J.Yn(J.Get(self, N.pos, ref S[1703]), ref S[1704]) + 4d), J.Z(J.Get(self, N.pos, ref S[1705]), ref S[1706]));
}
public static Val Shade_44_update(Val self, Val dt_339) { { Arr t92 = J.It(J.Get(self, N.lamps, ref S[1707])); for (int it92 = 0; it92 < t92.n; it92++) { Val l_351 = t92.a[it92];
{ _ = J.M(l_351, N.update, ref S[1708], dt_339, J.Get(self, N.G, ref S[1709]));
} } }
if (!J.T(J.M(self, N.tick, ref S[1710], dt_339))) { return default(Val);
}
Val G_340 = J.Get(self, N.G, ref S[1711]);
Val pl_341 = J.Get(G_340, N.player, ref S[1712]);
Val p_342 = J.Get(self, N.pos, ref S[1713]);
double dx_343 = (J.Xn(J.Get(pl_341, N.pos, ref S[1714]), ref S[1715]) - J.Xn(p_342, ref S[1716]));
double dz_344 = (J.Zn(J.Get(pl_341, N.pos, ref S[1717]), ref S[1718]) - J.Zn(p_342, ref S[1719]));
double d_345 = (J.T(out double t93, Lib.Hypot(dx_343, dz_344)) ? t93 : 1d);
_ = J.Set(self, N.ang, ref S[1721], (J.Gn(self, N.ang, ref S[1720]) + (J.N(dt_339) * 0.6d)));
double sp_346 = ((J.Gn(self, N.flee, ref S[1723]) > 0d) ? (-5d) : ((d_345 > 6d) ? 3.6d : 1d));
_ = J.Set(self, N.flee, ref S[1725], ((J.T(out double t94, J.Gn(self, N.flee, ref S[1724])) ? t94 : 0d) - J.N(dt_339)));
_ = J.Set(p_342, N.x, ref S[1728], (J.Xn(p_342, ref S[1726]) + ((((dx_343 / d_345) * sp_346) + (Lib.Cos(J.Gn(self, N.ang, ref S[1727])) * 1.2d)) * J.N(dt_339))));
_ = J.Set(p_342, N.z, ref S[1731], (J.Zn(p_342, ref S[1729]) + ((((dz_344 / d_345) * sp_346) + (Lib.Sin(J.Gn(self, N.ang, ref S[1730])) * 1.2d)) * J.N(dt_339))));
double hp_347 = Lib.Hypot((J.Xn(p_342, ref S[1732]) - J.Xn(J.Get(self, N.home, ref S[1733]), ref S[1734])), (J.Zn(p_342, ref S[1735]) - J.Zn(J.Get(self, N.home, ref S[1736]), ref S[1737])));
if ((hp_347 > 20d)) { _ = J.Set(p_342, N.x, ref S[1743], (J.Xn(J.Get(self, N.home, ref S[1738]), ref S[1739]) + (((J.Xn(p_342, ref S[1740]) - J.Xn(J.Get(self, N.home, ref S[1741]), ref S[1742])) * 20d) / hp_347)));
_ = J.Set(p_342, N.z, ref S[1749], (J.Zn(J.Get(self, N.home, ref S[1744]), ref S[1745]) + (((J.Zn(p_342, ref S[1746]) - J.Zn(J.Get(self, N.home, ref S[1747]), ref S[1748])) * 20d) / hp_347)));
}
double gy_348 = M_world.groundAt_144(J.Xn(p_342, ref S[1750]), J.Zn(p_342, ref S[1751]), (J.Yn(p_342, ref S[1752]) + 5d));
_ = J.Set(p_342, N.y, ref S[1757], (J.Yn(p_342, ref S[1753]) + ((((gy_348 == (-double.PositiveInfinity)) ? J.Yn(p_342, ref S[1754]) : ((gy_348 + 0.5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1755])) * 2d)) * 0.3d))) - J.Yn(p_342, ref S[1756])) * Lib.Min(1d, (J.N(dt_339) * 3d)))));
Val L_349 = ((J.Gn(self, N.flee, ref S[1759]) > 0d) ? Val.Null : J.M(self, N.litLamp, ref S[1760]));
if (J.T(L_349)) { if ((J.N(J.Get(self, N.inLight, ref S[1762])) <= 0d)) { _ = J.Set(self, N.took, ref S[1763], 0d);
}
_ = J.Set(self, N.inLight, ref S[1764], 0.3d);
if ((J.N(J.Set(self, N.lingers, ref S[1768], J.Add(J.Get(self, N.lingers, ref S[1767]), dt_339))) > 5d)) { _ = J.M(L_349, N.snuff, ref S[1769]);
_ = J.Set(self, N.lingers, ref S[1770], 0d);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = J.M(G_340, N.hintOnce, ref S[1771], "guard-moon-snuff", "It smothered the lamp. Light it again.", 5d);
}
} else { _ = J.Set(self, N.inLight, ref S[1773], (J.N(J.Get(self, N.inLight, ref S[1772])) - J.N(dt_339)));
_ = J.Set(self, N.lingers, ref S[1775], Lib.Max(0d, (J.N(J.Get(self, N.lingers, ref S[1774])) - J.N(dt_339))));
}
if ((J.Set(self, N.shotT, ref S[1779], (J.Gn(self, N.shotT, ref S[1778]) - J.N(dt_339))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1781], (J.T(J.Get(self, N.open, ref S[1780])) ? 3.4d : 2.4d));
_ = J.M(self, N.shoot, ref S[1782], J.M(J.M(self, N.hitSphere, ref S[1783]), N.clone, ref S[1784]), J.M(v3_30, N.set, ref S[1785], (J.Xn(J.Get(pl_341, N.pos, ref S[1786]), ref S[1787]) + (J.Xn(J.Get(pl_341, N.vel, ref S[1788]), ref S[1789]) * 0.4d)), (J.Yn(J.Get(pl_341, N.pos, ref S[1790]), ref S[1791]) + 1d), (J.Zn(J.Get(pl_341, N.pos, ref S[1792]), ref S[1793]) + (J.Zn(J.Get(pl_341, N.vel, ref S[1794]), ref S[1795]) * 0.4d))), 12d, 9075455d);
}
double op_350 = (J.T(J.Get(self, N.open, ref S[1796])) ? 0.95d : 0.35d);
_ = J.Set(J.Tmp(out Val t95, J.Get(J.Get(self, N.body, ref S[1797]), N.material, ref S[1798])), N.opacity, ref S[1803], J.Add(J.Get(t95, N.opacity, ref S[1799]), (Val)(((op_350 - J.N(J.Get(J.Get(J.Get(self, N.body, ref S[1800]), N.material, ref S[1801]), N.opacity, ref S[1802]))) * Lib.Min(1d, (J.N(dt_339) * 5d))))));
_ = J.Set(J.Get(J.Get(self, N.headM, ref S[1809]), N.material, ref S[1810]), N.opacity, ref S[1811], J.Get(J.Get(J.Get(self, N.body, ref S[1806]), N.material, ref S[1807]), N.opacity, ref S[1808]));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[1812]), N.material, ref S[1813]), N.color, ref S[1814]), N.setHex, ref S[1815], (J.T(J.Get(self, N.open, ref S[1816])) ? ((J.Gn(self, N.hitT, ref S[1818]) > 0d) ? 13158655d : 6974120d) : 1710640d));
_ = J.M(J.Get(J.Get(J.Get(self, N.headM, ref S[1819]), N.material, ref S[1820]), N.color, ref S[1821]), N.copy, ref S[1822], J.Get(J.Get(J.Get(self, N.body, ref S[1823]), N.material, ref S[1824]), N.color, ref S[1825]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1826]), N.position, ref S[1827]), N.copy, ref S[1828], p_342);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1831]), N.rotation, ref S[1832]), N.y, ref S[1833], Lib.Atan2(dx_343, dz_344));
if (J.T(J.Get(self, N.open, ref S[1834]))) { _ = J.M(self, N.touch, ref S[1835], 1.6d, 6d);
}
return default(Val);
}
public static Val Shade_44_hitAny(Val self, Val pos_352, Val r_353, Val n_354) { if (!J.T(J.Get(self, N.awake, ref S[1836]))) { return (Val)(false);
}
if ((J.N(J.M(pos_352, N.distanceTo, ref S[1839], J.M(self, N.hitSphere, ref S[1840]))) > J.N(J.Add((Val)(2.6d), r_353)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1841]))) { _ = J.M(self, N.hurt, ref S[1842], n_354, pos_352);
return (Val)(true);
}
_ = J.M(J.Get(self, N.G, ref S[1843]), N.hintOnce, ref S[1844], ("guard-" + J.S(J.Get(self, N.id, ref S[1845]))), J.Get(self, N.hint, ref S[1846]), 8d);
return (Val)(false);
}
public static Val Shade_44_fireAt(Val self, Val pos_355, Val r_356) { bool hit_357 = false;
if (J.Eq(J.Get(J.Get(self, N.G, ref S[1847]), N.level, ref S[1848]), (Val)("moon"))) { { Arr t98 = J.It(J.Get(self, N.lamps, ref S[1849])); for (int it98 = 0; it98 < t98.n; it98++) { Val l_358 = t98.a[it98];
{ if ((!J.T(J.Get(l_358, N.lit, ref S[1850])) && (J.N(J.M(J.Get(l_358, N.top, ref S[1853]), N.distanceTo, ref S[1854], pos_355)) < J.N(J.Add(r_356, (Val)(1.6d)))))) { _ = J.M(l_358, N.light, ref S[1855], J.Get(self, N.G, ref S[1856]), true);
_ = J.Set(l_358, N.grow, ref S[1857], 0d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = (hit_357 = true);
}
} } }
}
return (J.T(out Val t99, J.M(self, N.hitAny, ref S[1858], pos_355, r_356, 1d)) ? t99 : (Val)(hit_357));
}
public static Val Shade_44_waterAt(Val self, Val pos_359, Val r_360) { return J.M(self, N.hitAny, ref S[1859], pos_359, r_360, 1d);
}
public static Val Shade_44_gust(Val self, Val pl_361, Val f_362) { if (!J.T(J.Get(self, N.awake, ref S[1860]))) { return default(Val);
}
double dx_363 = (J.Xn(J.Get(self, N.pos, ref S[1861]), ref S[1862]) - J.Xn(J.Get(pl_361, N.pos, ref S[1863]), ref S[1864]));
double dz_364 = (J.Zn(J.Get(self, N.pos, ref S[1865]), ref S[1866]) - J.Zn(J.Get(pl_361, N.pos, ref S[1867]), ref S[1868]));
double d_365 = (J.T(out double t100, Lib.Hypot(dx_363, dz_364)) ? t100 : 1d);
if (((d_365 < 11d) && ((((dx_363 * J.Xn(f_362, ref S[1871])) + (dz_364 * J.Zn(f_362, ref S[1872]))) / d_365) > 0.6d))) { if (J.T(J.Get(self, N.open, ref S[1873]))) { _ = J.M(self, N.hurt, ref S[1874], 1d, J.M(J.M(self, N.hitSphere, ref S[1875]), N.clone, ref S[1876]));
} else { _ = J.Set(J.Tmp(out Val t101, J.Get(self, N.pos, ref S[1877])), N.x, ref S[1880], (J.Xn(t101, ref S[1878]) + (J.Xn(f_362, ref S[1879]) * 4d)));
_ = J.Set(J.Tmp(out Val t102, J.Get(self, N.pos, ref S[1881])), N.z, ref S[1884], (J.Zn(t102, ref S[1882]) + (J.Zn(f_362, ref S[1883]) * 4d)));
_ = M_audio.sfx_20((Val)("gust"), 1d);
}
}
return default(Val);
}
public static Val Shade_44_pound(Val self, Val p_366) { if (((J.T(J.Get(self, N.awake, ref S[1885])) && J.T(J.Get(self, N.open, ref S[1886]))) && (Lib.Hypot((J.Xn(p_366, ref S[1893]) - J.Xn(J.Get(self, N.pos, ref S[1894]), ref S[1895])), (J.Zn(p_366, ref S[1896]) - J.Zn(J.Get(self, N.pos, ref S[1897]), ref S[1898]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[1899], 2d, J.M(J.M(self, N.hitSphere, ref S[1900]), N.clone, ref S[1901]));
}
return default(Val);
}
public static Val Shade_44_targets(Val self, Val consider_367, Val wantFire_368) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1902]), N.level, ref S[1903]), (Val)("moon"))) { return default(Val);
}
if (J.T(wantFire_368)) { { Arr t103 = J.It(J.Get(self, N.lamps, ref S[1904])); for (int it103 = 0; it103 < t103.n; it103++) { Val l_369 = t103.a[it103];
{ if ((!J.T(J.Get(l_369, N.lit, ref S[1905])) && (J.T(J.Get(self, N.awake, ref S[1906])) || J.T(J.Get(J.Get(J.Get(self, N.G, ref S[1907]), N.state, ref S[1908]), N.heart14, ref S[1909]))))) { _ = J.C(consider_367, J.Get(l_369, N.top, ref S[1910]), 0.25d);
}
} } }
}
if ((J.T(J.Get(self, N.awake, ref S[1911])) && J.T(J.Get(self, N.open, ref S[1912])))) { _ = J.C(consider_367, J.M(J.M(self, N.hitSphere, ref S[1913]), N.clone, ref S[1914]), 0.5d);
}
return default(Val);
}
public static Val Sandwyrm_45_ctor(Val self, Val G_370) { _ = Guardian_35_ctor(self, G_370, "dune", "the Sandwyrm", "dune", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1915], "heart15");
_ = J.Set(self, N.intro, ref S[1916], "Wet sand holds it");
_ = J.Set(self, N.hint, ref S[1917], "It is under the sand. Water its mound and the sand will hold it.");
_ = J.Set(self, N.home, ref S[1918], M_world.P_147((Val)("dune"), 0d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[1919]), N.copy, ref S[1920], J.Get(self, N.home, ref S[1921]));
_ = J.Set(self, N.mode, ref S[1922], "swim");
_ = J.Set(self, N.modeT, ref S[1923], 3d);
_ = J.Set(self, N.stuck, ref S[1924], 0d);
_ = J.Set(self, N.shotT, ref S[1925], 2d);
Val hide_371 = M_beasts.skin_7(J.O(L13, 2101256d));
Val sand_372 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 14727288d, true)));
Val g_373 = J.Get(self, N.obj, ref S[1926]);
_ = J.Set(self, N.mound, ref S[1927], (Val)new Three.Mesh((Val)new Three.SphereGeometry(2.4d, 12d, 6d, 0d, 6.283d, 0d, 1.4d), sand_372));
_ = J.Set(J.Get(J.Get(self, N.mound, ref S[1930]), N.scale, ref S[1931]), N.y, ref S[1932], 0.5d);
_ = J.M(g_373, N.add, ref S[1933], J.Get(self, N.mound, ref S[1934]));
_ = J.Set(self, N.body, ref S[1935], (Val)new Three.Group());
_ = J.M(g_373, N.add, ref S[1936], J.Get(self, N.body, ref S[1937]));
_ = J.Set(self, N.hide, ref S[1938], hide_371);
Val t105 = J.M(M_beasts.BEASTS_24, N.wyrm, ref S[1939], J.Get(self, N.body, ref S[1940]), hide_371);
Val head_374 = J.Get(t105, N.head, ref S[1941]);
_ = J.Set(self, N.head, ref S[1942], head_374);
_ = J.Set(self, N.rise, ref S[1943], 0d);
_ = J.M(self, N.sleepPose, ref S[1944]);
return default(Val);
}
public static Val Sandwyrm_45_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1945]), N.copy, ref S[1946], J.Get(self, N.home, ref S[1947]));
_ = J.Set(J.Get(self, N.pos, ref S[1955]), N.y, ref S[1956], M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[1949]), ref S[1950]), J.Zn(J.Get(self, N.home, ref S[1951]), ref S[1952]), (J.Yn(J.Get(self, N.home, ref S[1953]), ref S[1954]) + 5d)));
_ = J.Set(self, N.mode, ref S[1957], "swim");
_ = J.Set(self, N.stuck, ref S[1958], 0d);
_ = J.Set(self, N.rise, ref S[1959], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1960]), N.position, ref S[1961]), N.copy, ref S[1962], J.Get(self, N.pos, ref S[1963]));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[1966]), N.position, ref S[1967]), N.y, ref S[1968], (-7d));
_ = J.Set(J.Get(self, N.obj, ref S[1971]), N.visible, ref S[1972], !J.T(J.Get(self, N.dead, ref S[1970])));
return default(Val);
}
public static Val Sandwyrm_45_get_open(Val self) { return (Val)((J.N(J.Get(self, N.stuck, ref S[1974])) > 0d));
}
public static Val Sandwyrm_45_close(Val self) { _ = J.Set(self, N.stuck, ref S[1976], Lib.Min(J.N(J.Get(self, N.stuck, ref S[1975])), 0.4d));
return default(Val);
}
public static Val Sandwyrm_45_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1977], J.X(J.Get(self, N.pos, ref S[1978]), ref S[1979]), ((J.Yn(J.Get(self, N.pos, ref S[1980]), ref S[1981]) + (J.Gn(self, N.rise, ref S[1982]) * 4d)) + 1d), J.Z(J.Get(self, N.pos, ref S[1983]), ref S[1984]));
}
public static Val Sandwyrm_45_update(Val self, Val dt_375) { if (!J.T(J.M(self, N.tick, ref S[1985], dt_375))) { return default(Val);
}
Val G_376 = J.Get(self, N.G, ref S[1986]);
Val pl_377 = J.Get(G_376, N.player, ref S[1987]);
Val p_378 = J.Get(self, N.pos, ref S[1988]);
double dx_379 = (J.Xn(J.Get(pl_377, N.pos, ref S[1989]), ref S[1990]) - J.Xn(p_378, ref S[1991]));
double dz_380 = (J.Zn(J.Get(pl_377, N.pos, ref S[1992]), ref S[1993]) - J.Zn(p_378, ref S[1994]));
double d_381 = (J.T(out double t109, Lib.Hypot(dx_379, dz_380)) ? t109 : 1d);
double want_382 = 0d;
if ((J.N(J.Get(self, N.stuck, ref S[1996])) > 0d)) { _ = J.Set(self, N.stuck, ref S[1998], (J.N(J.Get(self, N.stuck, ref S[1997])) - J.N(dt_375)));
_ = (want_382 = 0.6d);
if ((J.N(J.Get(self, N.stuck, ref S[2000])) <= 0d)) { _ = J.Set(self, N.mode, ref S[2001], "swim");
_ = J.Set(self, N.modeT, ref S[2002], 2d);
_ = J.M(self, N.ringOut, ref S[2003], p_378, 14725232d, 8d);
_ = M_audio.sfx_20((Val)("burn"), 1d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2004]), (Val)("swim"))) { _ = (want_382 = 0d);
double sp_384 = (6.5d * J.N(dt_375));
_ = J.Set(p_378, N.x, ref S[2006], (J.Xn(p_378, ref S[2005]) + ((dx_379 / d_381) * sp_384)));
_ = J.Set(p_378, N.z, ref S[2008], (J.Zn(p_378, ref S[2007]) + ((dz_380 / d_381) * sp_384)));
if ((Lib.Random() < (J.N(dt_375) * 30d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[2009], (J.Xn(p_378, ref S[2010]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(p_378, ref S[2011]) + 0.4d), (J.Zn(p_378, ref S[2012]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 14729344d, 0.6d, 0.4d));
}
if (((J.Set(self, N.modeT, ref S[2016], (J.Gn(self, N.modeT, ref S[2015]) - J.N(dt_375))) <= 0d) && (d_381 < 7d))) { _ = J.Set(self, N.mode, ref S[2017], "up");
_ = J.Set(self, N.modeT, ref S[2018], 2.6d);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_376, N.shake, ref S[2019], 0.4d);
_ = J.M(self, N.ringOut, ref S[2020], p_378, 14725232d, 10d);
}
} else { _ = (want_382 = 1d);
if ((J.Set(self, N.shotT, ref S[2024], (J.Gn(self, N.shotT, ref S[2023]) - J.N(dt_375))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2025], 1.1d);
_ = J.M(self, N.shoot, ref S[2026], J.M(J.M(J.Get(self, N.head, ref S[2027]), N.getWorldPosition, ref S[2028], v3_30), N.clone, ref S[2029]), J.M(J.M(v3b_31, N.set, ref S[2030], J.X(J.Get(pl_377, N.pos, ref S[2031]), ref S[2032]), (J.Yn(J.Get(pl_377, N.pos, ref S[2033]), ref S[2034]) + 1d), J.Z(J.Get(pl_377, N.pos, ref S[2035]), ref S[2036])), N.clone, ref S[2037]), 12d, 14196816d, 0.6d);
}
if ((J.Set(self, N.modeT, ref S[2041], (J.Gn(self, N.modeT, ref S[2040]) - J.N(dt_375))) <= 0d)) { _ = J.Set(self, N.mode, ref S[2042], "swim");
_ = J.Set(self, N.modeT, ref S[2043], (3d + (Lib.Random() * 2d)));
}
}

double hp_383 = Lib.Hypot((J.Xn(p_378, ref S[2044]) - J.Xn(J.Get(self, N.home, ref S[2045]), ref S[2046])), (J.Zn(p_378, ref S[2047]) - J.Zn(J.Get(self, N.home, ref S[2048]), ref S[2049])));
if ((hp_383 > 24d)) { _ = J.Set(p_378, N.x, ref S[2055], (J.Xn(J.Get(self, N.home, ref S[2050]), ref S[2051]) + (((J.Xn(p_378, ref S[2052]) - J.Xn(J.Get(self, N.home, ref S[2053]), ref S[2054])) * 24d) / hp_383)));
_ = J.Set(p_378, N.z, ref S[2061], (J.Zn(J.Get(self, N.home, ref S[2056]), ref S[2057]) + (((J.Zn(p_378, ref S[2058]) - J.Zn(J.Get(self, N.home, ref S[2059]), ref S[2060])) * 24d) / hp_383)));
}
_ = J.Set(p_378, N.y, ref S[2065], M_world.groundAt_144(J.Xn(p_378, ref S[2062]), J.Zn(p_378, ref S[2063]), (J.Yn(p_378, ref S[2064]) + 5d)));
_ = J.Set(self, N.rise, ref S[2068], (J.Gn(self, N.rise, ref S[2066]) + ((want_382 - J.Gn(self, N.rise, ref S[2067])) * Lib.Min(1d, (J.N(dt_375) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2072]), N.position, ref S[2073]), N.y, ref S[2074], ((-7d) + (J.Gn(self, N.rise, ref S[2071]) * 7d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2077]), N.rotation, ref S[2078]), N.y, ref S[2079], Lib.Atan2(dx_379, dz_380));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2085]), N.rotation, ref S[2086]), N.z, ref S[2087], ((J.N(J.Get(self, N.stuck, ref S[2083])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[2084])) * 20d)) * 0.05d) : 0d));
_ = J.M(J.Get(J.Get(self, N.hide, ref S[2088]), N.emissive, ref S[2089]), N.setHex, ref S[2090], ((J.Gn(self, N.hitT, ref S[2092]) > 0d) ? 9062928d : ((J.N(J.Get(self, N.stuck, ref S[2094])) > 0d) ? 3811848d : 2101256d)));
_ = J.M(J.Get(J.Get(self, N.mound, ref S[2095]), N.scale, ref S[2096]), N.set, ref S[2097], 1d, (0.5d + (J.Gn(self, N.rise, ref S[2098]) * 0.2d)), 1d);
_ = J.M(J.Get(J.Get(J.Get(self, N.mound, ref S[2099]), N.material, ref S[2100]), N.color, ref S[2101]), N.setHex, ref S[2102], ((J.N(J.Get(self, N.stuck, ref S[2104])) > 0d) ? 8018488d : 14727288d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2105]), N.position, ref S[2106]), N.copy, ref S[2107], p_378);
if ((J.Gn(self, N.rise, ref S[2109]) > 0.4d)) { _ = J.M(self, N.touch, ref S[2110], 2.2d, 7d);
}
return default(Val);
}
public static Val Sandwyrm_45_waterAt(Val self, Val pos_385, Val r_386) { if (!J.T(J.Get(self, N.awake, ref S[2111]))) { return (Val)(false);
}
if (((Lib.Hypot((J.Xn(pos_385, ref S[2118]) - J.Xn(J.Get(self, N.pos, ref S[2119]), ref S[2120])), (J.Zn(pos_385, ref S[2121]) - J.Zn(J.Get(self, N.pos, ref S[2122]), ref S[2123]))) > J.N(J.Add((Val)(3d), r_386))) || (J.Yn(pos_385, ref S[2128]) > ((J.Yn(J.Get(self, N.pos, ref S[2129]), ref S[2130]) + 3d) + (J.Gn(self, N.rise, ref S[2131]) * 6d))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2132]))) { _ = J.M(self, N.hurt, ref S[2133], 1d, pos_385);
return (Val)(true);
}
_ = J.Set(self, N.stuck, ref S[2134], 6.5d);
_ = J.Set(self, N.took, ref S[2135], 0d);
_ = J.Set(self, N.mode, ref S[2136], "stuck");
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[2137]), N.ui, ref S[2138]), N.banner, ref S[2139], "the sand sets", "Now!", "It is stuck fast");
return (Val)(true);
}
public static Val Sandwyrm_45_fireAt(Val self, Val pos_387, Val r_388) { if (!J.T(J.Get(self, N.awake, ref S[2140]))) { return (Val)(false);
}
if ((J.N(J.M(pos_387, N.distanceTo, ref S[2143], J.M(self, N.hitSphere, ref S[2144]))) > J.N(J.Add((Val)(2.6d), r_388)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2145]))) { _ = J.M(self, N.hurt, ref S[2146], 1d, pos_387);
} else { _ = J.M(self, N.clang, ref S[2147], pos_387);
}
return (Val)(true);
}
public static Val Sandwyrm_45_gust(Val self, Val pl_389, Val f_390) { if ((!J.T(J.Get(self, N.awake, ref S[2148])) || !J.T(J.Get(self, N.open, ref S[2149])))) { return default(Val);
}
double dx_391 = (J.Xn(J.Get(self, N.pos, ref S[2150]), ref S[2151]) - J.Xn(J.Get(pl_389, N.pos, ref S[2152]), ref S[2153]));
double dz_392 = (J.Zn(J.Get(self, N.pos, ref S[2154]), ref S[2155]) - J.Zn(J.Get(pl_389, N.pos, ref S[2156]), ref S[2157]));
double d_393 = (J.T(out double t113, Lib.Hypot(dx_391, dz_392)) ? t113 : 1d);
if (((d_393 < 11d) && ((((dx_391 * J.Xn(f_390, ref S[2160])) + (dz_392 * J.Zn(f_390, ref S[2161]))) / d_393) > 0.6d))) { _ = J.M(self, N.hurt, ref S[2162], 1d, J.M(J.M(self, N.hitSphere, ref S[2163]), N.clone, ref S[2164]));
}
return default(Val);
}
public static Val Sandwyrm_45_pound(Val self, Val p_394) { if (((J.T(J.Get(self, N.awake, ref S[2165])) && J.T(J.Get(self, N.open, ref S[2166]))) && (Lib.Hypot((J.Xn(p_394, ref S[2173]) - J.Xn(J.Get(self, N.pos, ref S[2174]), ref S[2175])), (J.Zn(p_394, ref S[2176]) - J.Zn(J.Get(self, N.pos, ref S[2177]), ref S[2178]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[2179], 2d, J.M(J.M(self, N.hitSphere, ref S[2180]), N.clone, ref S[2181]));
}
return default(Val);
}
public static Val Sandwyrm_45_targets(Val self, Val consider_395, Val wantFire_396, Val wantWater_397) { if (!J.T(J.Get(self, N.awake, ref S[2182]))) { return default(Val);
}
if ((J.T(J.Get(self, N.open, ref S[2183])) || J.T(wantWater_397))) { _ = J.C(consider_395, J.M(J.M(J.M(self, N.hitSphere, ref S[2184]), N.clone, ref S[2185]), N.setY, ref S[2186], ((J.Yn(J.Get(self, N.pos, ref S[2187]), ref S[2188]) + 0.6d) + (J.Gn(self, N.rise, ref S[2189]) * 3d))), 0.5d);
}
return default(Val);
}
public static Val Thunderhawk_46_ctor(Val self, Val G_398) { _ = Guardian_35_ctor(self, G_398, "storm", "the Thunderhawk", "storm", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[2190], "heart16");
_ = J.Set(self, N.intro, ref S[2191], "It hungers for lightning");
_ = J.Set(self, N.hint, ref S[2192], "Its feathers turn every hit. It drinks lightning: soak a cloud three times and see what it does.");
_ = J.Set(self, N.home, ref S[2193], M_world.P_147((Val)("storm"), 0d, (-8d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2194]), N.copy, ref S[2195], J.Get(self, N.home, ref S[2196]));
_ = J.Set(self, N.mode, ref S[2197], "fly");
_ = J.Set(self, N.down, ref S[2198], 0d);
_ = J.Set(self, N.shotT, ref S[2199], 2d);
_ = J.Set(self, N.ang, ref S[2200], 0d);
_ = J.Set(self, N.target, ref S[2201], Val.Null);
_ = J.Set(self, N.mat, ref S[2202], M_beasts.skin_7(J.O(L10, 15002367d, 659488d)));
Val g_399 = J.Set(self, N.bird, ref S[2203], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[2204]), N.add, ref S[2205], g_399);
_ = J.Set(self, N.wings, ref S[2209], J.Get(J.M(M_beasts.BEASTS_24, N.hawk, ref S[2206], g_399, J.Get(self, N.mat, ref S[2207])), N.wings, ref S[2208]));
_ = J.Set(self, N.spark, ref S[2210], M_fx.glowSprite_24((Val)(12572927d), 0.01d, 0.9d));
_ = J.M(g_399, N.add, ref S[2211], J.Get(self, N.spark, ref S[2212]));
_ = J.M(self, N.sleepPose, ref S[2213]);
return default(Val);
}
public static Val Thunderhawk_46_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2214]), N.copy, ref S[2215], J.Get(self, N.home, ref S[2216]));
_ = J.Set(J.Get(self, N.pos, ref S[2224]), N.y, ref S[2225], (M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[2218]), ref S[2219]), J.Zn(J.Get(self, N.home, ref S[2220]), ref S[2221]), (J.Yn(J.Get(self, N.home, ref S[2222]), ref S[2223]) + 5d)) + 0.9d));
_ = J.Set(self, N.mode, ref S[2226], "fly");
_ = J.Set(self, N.down, ref S[2227], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2228]), N.position, ref S[2229]), N.copy, ref S[2230], J.Get(self, N.pos, ref S[2231]));
_ = J.M(J.Get(J.Get(self, N.bird, ref S[2232]), N.rotation, ref S[2233]), N.set, ref S[2234], 0d, 0d, 0d);
_ = J.M(J.Get(self, N.wings, ref S[2235]), N.forEach, ref S[2236], J.F1((_114, w_400) => (Val)(J.Set(J.Get(w_400, N.rotation, ref S[2239]), N.z, ref S[2240], ((-J.N(J.Get(w_400, N.sd, ref S[2238]))) * 0.3d)))));
_ = J.Set(J.Get(self, N.obj, ref S[2243]), N.visible, ref S[2244], !J.T(J.Get(self, N.dead, ref S[2242])));
return default(Val);
}
public static Val Thunderhawk_46_get_open(Val self) { return (Val)((J.N(J.Get(self, N.down, ref S[2246])) > 0d));
}
public static Val Thunderhawk_46_close(Val self) { _ = J.Set(self, N.down, ref S[2248], Lib.Min(J.N(J.Get(self, N.down, ref S[2247])), 0.5d));
return default(Val);
}
public static Val Thunderhawk_46_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2249], J.X(J.Get(self, N.pos, ref S[2250]), ref S[2251]), (J.Yn(J.Get(self, N.pos, ref S[2252]), ref S[2253]) + 0.4d), J.Z(J.Get(self, N.pos, ref S[2254]), ref S[2255]));
}
public static Val Thunderhawk_46_update(Val self, Val dt_401) { Val p_404 = default(Val);
double flap_406 = default(double);
if (!J.T(J.M(self, N.tick, ref S[2256], dt_401))) { return default(Val);
}
Val G_402 = J.Get(self, N.G, ref S[2257]);
Val pl_403 = J.Get(G_402, N.player, ref S[2258]);
p_404 = J.Get(self, N.pos, ref S[2259]);
Val S_405 = J.Get(G_402, N.storm, ref S[2260]);
flap_406 = 6d;
if ((J.N(J.Get(self, N.down, ref S[2262])) > 0d)) { _ = J.Set(self, N.down, ref S[2264], (J.N(J.Get(self, N.down, ref S[2263])) - J.N(dt_401)));
_ = (flap_406 = 0d);
double gy_408 = M_world.groundAt_144(J.Xn(p_404, ref S[2265]), J.Zn(p_404, ref S[2266]), (J.Yn(p_404, ref S[2267]) + 2d));
_ = J.Set(p_404, N.y, ref S[2269], Lib.Max((gy_408 + 0.9d), (J.Yn(p_404, ref S[2268]) - (14d * J.N(dt_401)))));
_ = J.Set(J.Get(J.Get(self, N.bird, ref S[2272]), N.rotation, ref S[2273]), N.z, ref S[2274], 0.9d);
if ((J.N(J.Get(self, N.down, ref S[2276])) <= 0d)) { _ = J.Set(self, N.mode, ref S[2277], "fly");
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = J.M(self, N.ringOut, ref S[2278], p_404, 12572927d, 9d);
}
} else { _ = J.Set(J.Tmp(out Val t118, J.Get(J.Get(self, N.bird, ref S[2279]), N.rotation, ref S[2280])), N.z, ref S[2282], (J.Zn(t118, ref S[2281]) * 0.9d));
Val tc_409 = (J.NN(out Val t119, S_405) ? J.At(J.M(J.M(J.Get(t119, N.clouds, ref S[2283]), N.filter, ref S[2284], J.F1((_119, c_410) => (Val)(((J.Gn(c_410, N.thunder, ref S[2286]) > 0d) && (Lib.Hypot((J.Xn(J.Get(c_410, N.pos, ref S[2295]), ref S[2296]) - J.Xn(J.Get(self, N.home, ref S[2297]), ref S[2298])), (J.Zn(J.Get(c_410, N.pos, ref S[2299]), ref S[2300]) - J.Zn(J.Get(self, N.home, ref S[2301]), ref S[2302]))) < 40d))))), N.sort, ref S[2303], J.F2((_120, a_411, b_412) => (Val)((J.N(J.M(J.Get(a_411, N.pos, ref S[2304]), N.distanceTo, ref S[2305], p_404)) - J.N(J.M(J.Get(b_412, N.pos, ref S[2306]), N.distanceTo, ref S[2307], p_404)))))), 0d) : default(Val));
if (J.T(tc_409)) { if (!J.Eq(J.Get(self, N.mode, ref S[2308]), (Val)("seek"))) { _ = J.Set(self, N.mode, ref S[2309], "seek");
_ = J.M(J.Get(G_402, N.ui, ref S[2310]), N.hint, ref S[2311], "The Thunderhawk turns toward the thundercloud!", 4d);
}
_ = J.M(v3_30, N.subVectors, ref S[2312], J.Get(tc_409, N.pos, ref S[2313]), p_404);
double d_413 = J.N(J.M(v3_30, N.length, ref S[2314]));
_ = J.M(v3_30, N.setLength, ref S[2315], Lib.Min(d_413, (9d * J.N(dt_401))));
_ = J.M(p_404, N.add, ref S[2316], v3_30);
_ = (flap_406 = 12d);
if ((d_413 < 2.6d)) { _ = J.Set(tc_409, N.thunder, ref S[2317], 0d);
_ = J.Set(tc_409, N.wet, ref S[2318], 0d);
_ = J.M(S_405, N.zap, ref S[2319], J.Get(tc_409, N.pos, ref S[2320]), J.M(p_404, N.clone, ref S[2321]));
_ = J.Set(self, N.down, ref S[2322], 6.5d);
_ = J.Set(self, N.took, ref S[2323], 0d);
_ = J.Set(self, N.mode, ref S[2324], "down");
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(G_402, N.shake, ref S[2325], 0.5d);
_ = J.M(J.Get(G_402, N.ui, ref S[2326]), N.banner, ref S[2327], "struck by its own storm", "Now!", "It is down");
}
} else { _ = J.Set(self, N.mode, ref S[2328], "fly");
_ = J.Set(self, N.ang, ref S[2330], (J.Gn(self, N.ang, ref S[2329]) + (J.N(dt_401) * 0.6d)));
Val want_414 = J.M(v3_30, N.set, ref S[2331], (J.Xn(J.Get(pl_403, N.pos, ref S[2332]), ref S[2333]) + (Lib.Cos(J.Gn(self, N.ang, ref S[2334])) * 9d)), (J.Yn(J.Get(pl_403, N.pos, ref S[2335]), ref S[2336]) + 7d), (J.Zn(J.Get(pl_403, N.pos, ref S[2337]), ref S[2338]) + (Lib.Sin(J.Gn(self, N.ang, ref S[2339])) * 9d)));
double k_415 = Lib.Min(1d, (J.N(dt_401) * 1.2d));
_ = J.M(p_404, N.lerp, ref S[2340], want_414, k_415);
if ((J.Set(self, N.shotT, ref S[2344], (J.Gn(self, N.shotT, ref S[2343]) - J.N(dt_401))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2345], 2d);
_ = J.M(self, N.shoot, ref S[2346], J.M(p_404, N.clone, ref S[2347]), J.M(J.M(v3b_31, N.set, ref S[2348], J.X(J.Get(pl_403, N.pos, ref S[2349]), ref S[2350]), (J.Yn(J.Get(pl_403, N.pos, ref S[2351]), ref S[2352]) + 1d), J.Z(J.Get(pl_403, N.pos, ref S[2353]), ref S[2354])), N.clone, ref S[2355]), 13d, 12572927d);
}
}
}
double hp_407 = Lib.Hypot((J.Xn(p_404, ref S[2356]) - J.Xn(J.Get(self, N.home, ref S[2357]), ref S[2358])), (J.Zn(p_404, ref S[2359]) - J.Zn(J.Get(self, N.home, ref S[2360]), ref S[2361])));
if ((hp_407 > 34d)) { _ = J.Set(p_404, N.x, ref S[2367], (J.Xn(J.Get(self, N.home, ref S[2362]), ref S[2363]) + (((J.Xn(p_404, ref S[2364]) - J.Xn(J.Get(self, N.home, ref S[2365]), ref S[2366])) * 34d) / hp_407)));
_ = J.Set(p_404, N.z, ref S[2373], (J.Zn(J.Get(self, N.home, ref S[2368]), ref S[2369]) + (((J.Zn(p_404, ref S[2370]) - J.Zn(J.Get(self, N.home, ref S[2371]), ref S[2372])) * 34d) / hp_407)));
}
_ = J.M(J.Get(self, N.wings, ref S[2374]), N.forEach, ref S[2375], J.F1((_121, w_416) => (Val)(J.Set(J.Get(w_416, N.rotation, ref S[2379]), N.z, ref S[2380], ((-J.N(J.Get(w_416, N.sd, ref S[2377]))) * (J.T(flap_406) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[2378])) * flap_406)) * 0.6d) : 0.1d))))));
_ = J.Set(J.Get(J.Get(self, N.bird, ref S[2389]), N.rotation, ref S[2390]), N.y, ref S[2391], Lib.Atan2((J.Xn(J.Get(pl_403, N.pos, ref S[2383]), ref S[2384]) - J.Xn(p_404, ref S[2385])), (J.Zn(J.Get(pl_403, N.pos, ref S[2386]), ref S[2387]) - J.Zn(p_404, ref S[2388]))));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2392]), N.emissive, ref S[2393]), N.setHex, ref S[2394], ((J.Gn(self, N.hitT, ref S[2396]) > 0d) ? 6978218d : ((J.N(J.Get(self, N.down, ref S[2398])) > 0d) ? 2767466d : 659488d)));
_ = J.M(J.Get(J.Get(self, N.spark, ref S[2399]), N.scale, ref S[2400]), N.setScalar, ref S[2401], ((J.N(J.Get(self, N.down, ref S[2403])) > 0d) ? (3d + (Lib.Random() * 2d)) : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2404]), N.position, ref S[2405]), N.copy, ref S[2406], p_404);
if ((J.N(J.Get(self, N.down, ref S[2408])) > 0d)) { _ = J.M(self, N.touch, ref S[2409], 2d, 2d);
}
return default(Val);
}
public static Val Thunderhawk_46_fireAt(Val self, Val pos_417, Val r_418) { if ((!J.T(J.Get(self, N.awake, ref S[2410])) || (J.N(J.M(pos_417, N.distanceTo, ref S[2413], J.M(self, N.hitSphere, ref S[2414]))) > J.N(J.Add((Val)(2.4d), r_418))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2415]))) { _ = J.M(self, N.hurt, ref S[2416], 1d, pos_417);
} else { _ = J.M(self, N.clang, ref S[2417], pos_417);
}
return (Val)(true);
}
public static Val Thunderhawk_46_waterAt(Val self, Val pos_419, Val r_420) { return J.M(self, N.fireAt, ref S[2418], pos_419, r_420);
}
public static Val Thunderhawk_46_gust(Val self, Val pl_421, Val f_422) { if ((!J.T(J.Get(self, N.awake, ref S[2419])) || !J.T(J.Get(self, N.open, ref S[2420])))) { return default(Val);
}
double dx_423 = (J.Xn(J.Get(self, N.pos, ref S[2421]), ref S[2422]) - J.Xn(J.Get(pl_421, N.pos, ref S[2423]), ref S[2424]));
double dz_424 = (J.Zn(J.Get(self, N.pos, ref S[2425]), ref S[2426]) - J.Zn(J.Get(pl_421, N.pos, ref S[2427]), ref S[2428]));
double d_425 = (J.T(out double t123, Lib.Hypot(dx_423, dz_424)) ? t123 : 1d);
if (((d_425 < 11d) && ((((dx_423 * J.Xn(f_422, ref S[2431])) + (dz_424 * J.Zn(f_422, ref S[2432]))) / d_425) > 0.6d))) { _ = J.M(self, N.hurt, ref S[2433], 1d, J.M(J.M(self, N.hitSphere, ref S[2434]), N.clone, ref S[2435]));
}
return default(Val);
}
public static Val Thunderhawk_46_pound(Val self, Val p_426) { if (((J.T(J.Get(self, N.awake, ref S[2436])) && J.T(J.Get(self, N.open, ref S[2437]))) && (Lib.Hypot((J.Xn(p_426, ref S[2444]) - J.Xn(J.Get(self, N.pos, ref S[2445]), ref S[2446])), (J.Zn(p_426, ref S[2447]) - J.Zn(J.Get(self, N.pos, ref S[2448]), ref S[2449]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[2450], 2d, J.M(J.M(self, N.hitSphere, ref S[2451]), N.clone, ref S[2452]));
}
return default(Val);
}
public static Val Thunderhawk_46_targets(Val self, Val consider_427) { if ((J.T(J.Get(self, N.awake, ref S[2453])) && J.T(J.Get(self, N.open, ref S[2454])))) { _ = J.C(consider_427, J.M(J.M(self, N.hitSphere, ref S[2455]), N.clone, ref S[2456]), 0.5d);
}
return default(Val);
}
public static Val Golem_48_ctor(Val self, Val G_428) { Val g_429 = default(Val);
_ = Guardian_35_ctor(self, G_428, "prism", "the Prism Golem", "prism", 8d, 8d);
_ = J.Set(self, N.heartKey, ref S[2457], "heart17");
_ = J.Set(self, N.intro, ref S[2458], "It remembers every spell");
_ = J.Set(self, N.hint, ref S[2459], "It shrugs off the spell it remembers. Hit it with a different one each time.");
_ = J.Set(self, N.home, ref S[2460], M_world.P_147((Val)("prism"), 0d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2461]), N.copy, ref S[2462], J.Get(self, N.home, ref S[2463]));
_ = J.Set(self, N.kind, ref S[2464], "none");
_ = J.Set(self, N.shotT, ref S[2465], 2.5d);
_ = J.Set(self, N.walk, ref S[2466], 0d);
_ = J.Set(self, N.yaw, ref S[2467], 0d);
_ = J.Set(self, N.seen, ref S[2468], Lib.New_Set());
_ = J.Set(self, N.mat, ref S[2470], M_beasts.skin_7(J.O(L15, 3d, J.Get(GKIND_COL_47, N.none, ref S[2469]), 1050648d, true, 0.92d)));
g_429 = J.Get(self, N.obj, ref S[2471]);
Val add_430(Val geo_431, Val mat_432, double x_433, double y_434, double z_435, Val p128_5) { Val par_436 = J.Def(p128_5) ? p128_5 : g_429;
Val m_437 = (Val)new Three.Mesh(geo_431, mat_432);
_ = J.M(J.Get(m_437, N.position, ref S[2472]), N.set, ref S[2473], x_433, y_434, z_435);
_ = J.Set(m_437, N.castShadow, ref S[2474], true);
_ = J.M(par_436, N.add, ref S[2475], m_437);
return m_437;
}
{ Val q_438 = J.M(M_beasts.BEASTS_24, N.golem, ref S[2476], g_429, J.Get(self, N.mat, ref S[2477]));
_ = J.Set(self, N.legs, ref S[2479], J.Get(q_438, N.legs, ref S[2478]));
_ = J.Set(self, N.arms, ref S[2481], J.Get(q_438, N.arms, ref S[2480]));
_ = J.Set(self, N.body, ref S[2483], J.Get(q_438, N.body, ref S[2482]));
}
_ = J.Set(self, N.eye, ref S[2484], add_430((Val)new Three.SphereGeometry(0.22d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16777215d)), 0d, 6.85d, 0.8d, default(Val)));
_ = J.Set(self, N.glow, ref S[2485], M_fx.glowSprite_24((Val)(14731519d), 5d, 0.4d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[2488]), N.position, ref S[2489]), N.y, ref S[2490], 4.4d);
_ = J.M(g_429, N.add, ref S[2491], J.Get(self, N.glow, ref S[2492]));
_ = J.M(self, N.sleepPose, ref S[2493]);
return default(Val);
}
public static Val Golem_48_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2494]), N.copy, ref S[2495], J.Get(self, N.home, ref S[2496]));
_ = J.Set(J.Get(self, N.pos, ref S[2504]), N.y, ref S[2505], M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[2498]), ref S[2499]), J.Zn(J.Get(self, N.home, ref S[2500]), ref S[2501]), (J.Yn(J.Get(self, N.home, ref S[2502]), ref S[2503]) + 5d)));
_ = J.M(self, N.setKind, ref S[2506], "none");
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2507]), N.position, ref S[2508]), N.copy, ref S[2509], J.Get(self, N.pos, ref S[2510]));
_ = J.Set(J.Get(self, N.obj, ref S[2513]), N.visible, ref S[2514], !J.T(J.Get(self, N.dead, ref S[2512])));
return default(Val);
}
public static Val Golem_48_setKind(Val self, Val k_439) { _ = J.Set(self, N.kind, ref S[2515], k_439);
Val c_440 = J.GetK(GKIND_COL_47, k_439);
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2516]), N.color, ref S[2517]), N.setHex, ref S[2518], c_440);
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2519]), N.emissive, ref S[2520]), N.setHex, ref S[2521], (J.Eq(k_439, (Val)("none")) ? 1050648d : J.N(J.M(J.M((Val)new Three.Color(c_440), N.multiplyScalar, ref S[2522], 0.3d), N.getHex, ref S[2523]))));
_ = J.M(J.Get(J.Get(J.Get(self, N.glow, ref S[2524]), N.material, ref S[2525]), N.color, ref S[2526]), N.setHex, ref S[2527], c_440);
return default(Val);
}
public static Val Golem_48_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2528], J.X(J.Get(self, N.pos, ref S[2529]), ref S[2530]), (J.Yn(J.Get(self, N.pos, ref S[2531]), ref S[2532]) + 4.4d), J.Z(J.Get(self, N.pos, ref S[2533]), ref S[2534]));
}
public static Val Golem_48_hitBy(Val self, Val k_441, Val at_442) { if (!J.T(J.Get(self, N.awake, ref S[2535]))) { return default(Val);
}
if (J.Eq(k_441, J.Get(self, N.kind, ref S[2536]))) { _ = J.M(self, N.clang, ref S[2537], at_442);
return default(Val);
}
_ = J.M(self, N.setKind, ref S[2538], k_441);
_ = J.Set(self, N.took, ref S[2539], 0d);
_ = J.M(self, N.hurt, ref S[2540], 1d, at_442);
_ = J.M(J.Get(self, N.seen, ref S[2541]), N.add, ref S[2542], k_441);
if ((J.Gn(self, N.hp, ref S[2544]) > 0d)) { _ = M_fx.burst_22(at_442, J.O(L0, 30d, J.GetK(GKIND_COL_47, k_441), 7d, 0.6d, 0.5d));
if (J.Eq(J.Get(J.Get(self, N.seen, ref S[2545]), N.size, ref S[2546]), (Val)(1d))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[2547]), N.ui, ref S[2548]), N.hint, ref S[2549], "It cracked! Now it remembers that spell. Use a different one.", 5d);
}
}
return default(Val);
}
public static Val Golem_48_update(Val self, Val dt_443) { if (!J.T(J.M(self, N.tick, ref S[2550], dt_443))) { return default(Val);
}
Val G_444 = J.Get(self, N.G, ref S[2551]);
Val pl_445 = J.Get(G_444, N.player, ref S[2552]);
Val p_446 = J.Get(self, N.pos, ref S[2553]);
double dx_447 = (J.Xn(J.Get(pl_445, N.pos, ref S[2554]), ref S[2555]) - J.Xn(p_446, ref S[2556]));
double dz_448 = (J.Zn(J.Get(pl_445, N.pos, ref S[2557]), ref S[2558]) - J.Zn(p_446, ref S[2559]));
double d_449 = Lib.Hypot(dx_447, dz_448);
{ Arr t127 = J.It(J.Get(J.Get(G_444, N.spells, ref S[2560]), N.pillars, ref S[2561])); for (int it127 = 0; it127 < t127.n; it127++) { Val q_451 = t127.a[it127];
{ if (((J.Gn(q_451, N.life, ref S[2563]) > 0d) && !J.T(J.Get(q_451, N.golemSeen, ref S[2564])))) { _ = J.Set(q_451, N.golemSeen, ref S[2565], true);
if ((Lib.Hypot((J.Xn(q_451, ref S[2571]) - J.Xn(p_446, ref S[2572])), (J.Zn(q_451, ref S[2573]) - J.Zn(p_446, ref S[2574]))) < (J.Gn(q_451, N.r, ref S[2575]) + 2.2d))) { _ = J.M(self, N.hitBy, ref S[2576], "stone", J.M(J.M(self, N.hitSphere, ref S[2577]), N.clone, ref S[2578]));
_ = J.Set(p_446, N.y, ref S[2580], (J.Yn(p_446, ref S[2579]) + 1d));
}
}
} } }
_ = J.Set(self, N.yaw, ref S[2581], Lib.Atan2(dx_447, dz_448));
if ((d_449 > 5d)) { double sp_452 = (1.8d * J.N(dt_443));
_ = J.Set(p_446, N.x, ref S[2583], (J.Xn(p_446, ref S[2582]) + ((dx_447 / d_449) * sp_452)));
_ = J.Set(p_446, N.z, ref S[2585], (J.Zn(p_446, ref S[2584]) + ((dz_448 / d_449) * sp_452)));
_ = J.Set(self, N.walk, ref S[2587], J.Add(J.Get(self, N.walk, ref S[2586]), (Val)((J.N(dt_443) * 4d))));
}
double hp_450 = Lib.Hypot((J.Xn(p_446, ref S[2588]) - J.Xn(J.Get(self, N.home, ref S[2589]), ref S[2590])), (J.Zn(p_446, ref S[2591]) - J.Zn(J.Get(self, N.home, ref S[2592]), ref S[2593])));
if ((hp_450 > 20d)) { _ = J.Set(p_446, N.x, ref S[2599], (J.Xn(J.Get(self, N.home, ref S[2594]), ref S[2595]) + (((J.Xn(p_446, ref S[2596]) - J.Xn(J.Get(self, N.home, ref S[2597]), ref S[2598])) * 20d) / hp_450)));
_ = J.Set(p_446, N.z, ref S[2605], (J.Zn(J.Get(self, N.home, ref S[2600]), ref S[2601]) + (((J.Zn(p_446, ref S[2602]) - J.Zn(J.Get(self, N.home, ref S[2603]), ref S[2604])) * 20d) / hp_450)));
}
_ = J.Set(p_446, N.y, ref S[2609], M_world.groundAt_144(J.Xn(p_446, ref S[2606]), J.Zn(p_446, ref S[2607]), (J.Yn(p_446, ref S[2608]) + 3d)));
if ((J.Set(self, N.shotT, ref S[2613], (J.Gn(self, N.shotT, ref S[2612]) - J.N(dt_443))) <= 0d)) { Val k_453 = J.Get(self, N.kind, ref S[2614]);
Val from_454 = J.M(J.M(J.M(self, N.hitSphere, ref S[2615]), N.clone, ref S[2616]), N.setY, ref S[2617], (J.Yn(p_446, ref S[2618]) + 7d));
Val to_455 = J.M(v3_30, N.set, ref S[2619], (J.Xn(J.Get(pl_445, N.pos, ref S[2620]), ref S[2621]) + (J.Xn(J.Get(pl_445, N.vel, ref S[2622]), ref S[2623]) * 0.3d)), (J.Yn(J.Get(pl_445, N.pos, ref S[2624]), ref S[2625]) + 1d), (J.Zn(J.Get(pl_445, N.pos, ref S[2626]), ref S[2627]) + (J.Zn(J.Get(pl_445, N.vel, ref S[2628]), ref S[2629]) * 0.3d)));
if (J.Eq(k_453, (Val)("stone"))) { _ = J.Set(self, N.shotT, ref S[2630], 3d);
_ = J.M(self, N.ringOut, ref S[2631], p_446, J.Get(GKIND_COL_47, N.stone, ref S[2632]), 8d);
} else if (J.Eq(k_453, (Val)("wind"))) { _ = J.Set(self, N.shotT, ref S[2633], 2.6d);
_ = M_audio.sfx_20((Val)("gust"), 1d);
if ((d_449 < 14d)) { _ = J.Set(J.Tmp(out Val t128, J.Get(pl_445, N.vel, ref S[2634])), N.x, ref S[2636], (J.Xn(t128, ref S[2635]) + ((dx_447 / (J.T(out double t129, d_449) ? t129 : 1d)) * 16d)));
_ = J.Set(J.Tmp(out Val t130, J.Get(pl_445, N.vel, ref S[2637])), N.z, ref S[2639], (J.Zn(t130, ref S[2638]) + ((dz_448 / (J.T(out double t131, d_449) ? t131 : 1d)) * 16d)));
_ = J.Set(J.Get(pl_445, N.vel, ref S[2643]), N.y, ref S[2644], Lib.Max(J.Yn(J.Get(pl_445, N.vel, ref S[2641]), ref S[2642]), 6d));
_ = M_fx.burst_22(J.Get(pl_445, N.pos, ref S[2645]), J.O(L0, 24d, J.Get(GKIND_COL_47, N.wind, ref S[2646]), 6d, 0.5d, 0.4d));
}
} else if (J.Eq(k_453, (Val)("water"))) { _ = J.Set(self, N.shotT, ref S[2647], 2.2d);
{ Arr t133 = (kept120 ??= J.It(J.A((-0.25d), 0d, 0.25d))); for (int it133 = 0; it133 < t133.n; it133++) { Val o_456 = t133.a[it133];
{ _ = J.M(self, N.shoot, ref S[2648], from_454, J.M(J.M(to_455, N.clone, ref S[2649]), N.add, ref S[2650], J.M(v3b_31, N.set, ref S[2651], ((Lib.Cos(J.Gn(self, N.yaw, ref S[2652])) * J.N(o_456)) * d_449), 0d, (((-Lib.Sin(J.Gn(self, N.yaw, ref S[2653]))) * J.N(o_456)) * d_449))), 12d, J.Get(GKIND_COL_47, N.water, ref S[2654]), 0.5d);
} } }
} else { _ = J.Set(self, N.shotT, ref S[2655], (J.Eq(k_453, (Val)("fire")) ? 1.6d : 2.4d));
_ = J.M(self, N.shoot, ref S[2656], from_454, to_455, 14d, J.GetK(GKIND_COL_47, k_453));
}


}
_ = J.M(J.Get(self, N.legs, ref S[2657]), N.forEach, ref S[2658], J.F2((_134, l_457, i_458) => { _ = J.Set(J.Get(l_457, N.rotation, ref S[2661]), N.x, ref S[2662], (Lib.Sin(J.N(J.Add(J.Get(self, N.walk, ref S[2660]), (Val)((J.N(i_458) * Math.PI))))) * 0.4d));
return default(Val);
}));
_ = J.M(J.Get(self, N.arms, ref S[2663]), N.forEach, ref S[2664], J.F2((_135, a_459, i_460) => { _ = J.Set(J.Get(a_459, N.rotation, ref S[2667]), N.x, ref S[2668], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2666])) * 2d)), i_460))) * 0.3d));
return default(Val);
}));
_ = J.Set(J.Tmp(out Val t136, J.Get(J.Get(self, N.body, ref S[2669]), N.rotation, ref S[2670])), N.y, ref S[2672], (J.Yn(t136, ref S[2671]) + (J.N(dt_443) * 0.6d)));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2673]), N.emissive, ref S[2674]), N.setHex, ref S[2675], ((J.Gn(self, N.hitT, ref S[2677]) > 0d) ? 16777215d : (J.Eq(J.Get(self, N.kind, ref S[2678]), (Val)("none")) ? 1050648d : J.N(J.M(J.M((Val)new Three.Color(J.GetK(GKIND_COL_47, J.Get(self, N.kind, ref S[2679]))), N.multiplyScalar, ref S[2680], 0.3d), N.getHex, ref S[2681])))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2682]), N.position, ref S[2683]), N.copy, ref S[2684], p_446);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2688]), N.rotation, ref S[2689]), N.y, ref S[2690], J.Get(self, N.yaw, ref S[2687]));
_ = J.M(self, N.touch, ref S[2691], 2.2d, 8d);
return default(Val);
}
public static Val Golem_48_fireAt(Val self, Val pos_461, Val r_462) { if ((!J.T(J.Get(self, N.awake, ref S[2692])) || (J.N(J.M(pos_461, N.distanceTo, ref S[2695], J.M(self, N.hitSphere, ref S[2696]))) > J.N(J.Add((Val)(2.6d), r_462))))) { return (Val)(false);
}
_ = J.M(self, N.hitBy, ref S[2697], "fire", pos_461);
return (Val)(true);
}
public static Val Golem_48_waterAt(Val self, Val pos_463, Val r_464) { if ((!J.T(J.Get(self, N.awake, ref S[2698])) || (J.N(J.M(pos_463, N.distanceTo, ref S[2701], J.M(self, N.hitSphere, ref S[2702]))) > J.N(J.Add((Val)(2.6d), r_464))))) { return (Val)(false);
}
_ = J.M(self, N.hitBy, ref S[2703], "water", pos_463);
return (Val)(true);
}
public static Val Golem_48_gust(Val self, Val pl_465, Val f_466) { if (!J.T(J.Get(self, N.awake, ref S[2704]))) { return default(Val);
}
double dx_467 = (J.Xn(J.Get(self, N.pos, ref S[2705]), ref S[2706]) - J.Xn(J.Get(pl_465, N.pos, ref S[2707]), ref S[2708]));
double dz_468 = (J.Zn(J.Get(self, N.pos, ref S[2709]), ref S[2710]) - J.Zn(J.Get(pl_465, N.pos, ref S[2711]), ref S[2712]));
double d_469 = (J.T(out double t138, Lib.Hypot(dx_467, dz_468)) ? t138 : 1d);
if (((d_469 < 12d) && ((((dx_467 * J.Xn(f_466, ref S[2715])) + (dz_468 * J.Zn(f_466, ref S[2716]))) / d_469) > 0.6d))) { _ = J.M(self, N.hitBy, ref S[2717], "wind", J.M(J.M(self, N.hitSphere, ref S[2718]), N.clone, ref S[2719]));
}
return default(Val);
}
public static Val Golem_48_solidHit(Val self, Val pos_470) { return (J.T(out Val t139, J.Get(self, N.awake, ref S[2720])) ? (Val)((J.N(J.M(pos_470, N.distanceTo, ref S[2723], J.M(self, N.hitSphere, ref S[2724]))) < 2.2d)) : t139);
}
public static Val Golem_48_targets(Val self, Val consider_471) { if (J.T(J.Get(self, N.awake, ref S[2725]))) { _ = J.C(consider_471, J.M(J.M(self, N.hitSphere, ref S[2726]), N.clone, ref S[2727]), 0.5d);
}
return default(Val);
}
public static Val Choir_49_ctor(Val self, Val G_472) { _ = Guardian_35_ctor(self, G_472, "echo", "the Hollow Choir", "echo", 6d, 6d);
_ = J.Set(self, N.heartKey, ref S[2728], "heart18");
_ = J.Set(self, N.intro, ref S[2729], "It sings away every blow");
_ = J.Set(self, N.hint, ref S[2730], "It sings away a single hit. Strike it twice at the same moment: cast from an echo stone, then again as the echo fires.");
_ = J.Set(self, N.home, ref S[2731], M_world.P_147((Val)("echo"), 0d, (-10d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2732]), N.copy, ref S[2733], J.Get(self, N.home, ref S[2734]));
_ = J.Set(self, N.lastHit, ref S[2735], (-9d));
_ = J.Set(self, N.shotT, ref S[2736], 2.5d);
_ = J.Set(self, N.ringT, ref S[2737], 5d);
_ = J.Set(self, N.ang, ref S[2738], 0d);
_ = J.Set(self, N.maskM, ref S[2739], M_beasts.skin_7(J.O(L16, 3d, 1714726d)));
_ = J.Set(self, N.masks, ref S[2747], J.M(J.A(0d, 1d, 2d), N.map, ref S[2740], J.F1((_142, k_473) => { Val g_474 = J.M(M_beasts.BEASTS_24, N.choir, ref S[2741], J.Get(self, N.obj, ref S[2742]), J.Get(self, N.maskM, ref S[2743]), k_473);
_ = J.Set(J.Get(g_474, N.userData, ref S[2745]), N.k, ref S[2746], k_473);
return g_474;
})));
_ = J.Set(self, N.core, ref S[2748], (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.7d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10154200d))));
_ = J.M(J.Get(self, N.obj, ref S[2749]), N.add, ref S[2750], J.Get(self, N.core, ref S[2751]));
_ = J.Set(self, N.halo, ref S[2752], M_fx.glowSprite_24((Val)(10154200d), 5d, 0.5d));
_ = J.M(J.Get(self, N.obj, ref S[2753]), N.add, ref S[2754], J.Get(self, N.halo, ref S[2755]));
_ = J.M(self, N.sleepPose, ref S[2756]);
return default(Val);
}
public static Val Choir_49_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2757]), N.copy, ref S[2758], J.Get(self, N.home, ref S[2759]));
_ = J.Set(J.Get(self, N.pos, ref S[2767]), N.y, ref S[2768], (M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[2761]), ref S[2762]), J.Zn(J.Get(self, N.home, ref S[2763]), ref S[2764]), (J.Yn(J.Get(self, N.home, ref S[2765]), ref S[2766]) + 5d)) + 2.2d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2769]), N.position, ref S[2770]), N.copy, ref S[2771], J.Get(self, N.pos, ref S[2772]));
_ = J.Set(J.Get(self, N.obj, ref S[2775]), N.visible, ref S[2776], !J.T(J.Get(self, N.dead, ref S[2774])));
_ = J.M(self, N.place, ref S[2777], 0d);
return default(Val);
}
public static Val Choir_49_place(Val self, Val spread_475) { _ = J.M(J.Get(self, N.masks, ref S[2778]), N.forEach, ref S[2779], J.F2((_145, g_476, k_477) => { double a_478 = (J.Gn(self, N.ang, ref S[2780]) + (J.N(k_477) * 2.094d));
_ = J.M(J.Get(g_476, N.position, ref S[2781]), N.set, ref S[2782], (Lib.Cos(a_478) * J.N(J.Add((Val)(1.6d), spread_475))), (1.6d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2783])) * 2d)), k_477))) * 0.3d)), (Lib.Sin(a_478) * J.N(J.Add((Val)(1.6d), spread_475))));
_ = J.Set(J.Get(g_476, N.rotation, ref S[2785]), N.y, ref S[2786], Lib.Atan2(Lib.Cos(a_478), Lib.Sin(a_478)));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.core, ref S[2789]), N.position, ref S[2790]), N.y, ref S[2791], 1.6d);
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[2794]), N.position, ref S[2795]), N.y, ref S[2796], 1.6d);
return default(Val);
}
public static Val Choir_49_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2797], J.X(J.Get(self, N.pos, ref S[2798]), ref S[2799]), (J.Yn(J.Get(self, N.pos, ref S[2800]), ref S[2801]) + 1.6d), J.Z(J.Get(self, N.pos, ref S[2802]), ref S[2803]));
}
public static Val Choir_49_strike(Val self, Val at_479) { if (!J.T(J.Get(self, N.awake, ref S[2804]))) { return default(Val);
}
Val t_480 = J.Get(J.Get(self, N.G, ref S[2805]), N.time, ref S[2806]);
double d_481 = (J.N(t_480) - J.N(J.Get(self, N.lastHit, ref S[2807])));
_ = J.Set(self, N.lastHit, ref S[2808], t_480);
if ((d_481 < 0.3d)) { _ = J.Set(self, N.took, ref S[2809], 0d);
_ = J.M(self, N.hurt, ref S[2810], 1d, at_479);
_ = J.Set(self, N.lastHit, ref S[2811], (-9d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[2812]), N.ui, ref S[2813]), N.hint, ref S[2814], "Two at once: it cracks!", 3d);
} else { _ = J.M(self, N.clang, ref S[2815], at_479);
_ = M_fx.burst_22(at_479, J.O(L0, 16d, 10154200d, 5d, 0.5d, 0.4d));
}
return default(Val);
}
public static Val Choir_49_update(Val self, Val dt_482) { if (!J.T(J.M(self, N.tick, ref S[2816], dt_482))) { _ = J.Set(self, N.ang, ref S[2818], (J.Gn(self, N.ang, ref S[2817]) + (J.N(dt_482) * 0.4d)));
if (!J.T(J.Get(self, N.dead, ref S[2819]))) { _ = J.M(self, N.place, ref S[2820], 0d);
}
return default(Val);
}
Val G_483 = J.Get(self, N.G, ref S[2821]);
Val pl_484 = J.Get(G_483, N.player, ref S[2822]);
Val p_485 = J.Get(self, N.pos, ref S[2823]);
_ = J.Set(self, N.ang, ref S[2825], (J.Gn(self, N.ang, ref S[2824]) + (J.N(dt_482) * 1.2d)));
double dx_486 = (J.Xn(J.Get(pl_484, N.pos, ref S[2826]), ref S[2827]) - J.Xn(p_485, ref S[2828]));
double dz_487 = (J.Zn(J.Get(pl_484, N.pos, ref S[2829]), ref S[2830]) - J.Zn(p_485, ref S[2831]));
double d_488 = Lib.Hypot(dx_486, dz_487);
if ((d_488 > 6d)) { _ = J.Set(p_485, N.x, ref S[2833], (J.Xn(p_485, ref S[2832]) + (((dx_486 / d_488) * 1.4d) * J.N(dt_482))));
_ = J.Set(p_485, N.z, ref S[2835], (J.Zn(p_485, ref S[2834]) + (((dz_487 / d_488) * 1.4d) * J.N(dt_482))));
}
double hp_489 = Lib.Hypot((J.Xn(p_485, ref S[2836]) - J.Xn(J.Get(self, N.home, ref S[2837]), ref S[2838])), (J.Zn(p_485, ref S[2839]) - J.Zn(J.Get(self, N.home, ref S[2840]), ref S[2841])));
if ((hp_489 > 14d)) { _ = J.Set(p_485, N.x, ref S[2847], (J.Xn(J.Get(self, N.home, ref S[2842]), ref S[2843]) + (((J.Xn(p_485, ref S[2844]) - J.Xn(J.Get(self, N.home, ref S[2845]), ref S[2846])) * 14d) / hp_489)));
_ = J.Set(p_485, N.z, ref S[2853], (J.Zn(J.Get(self, N.home, ref S[2848]), ref S[2849]) + (((J.Zn(p_485, ref S[2850]) - J.Zn(J.Get(self, N.home, ref S[2851]), ref S[2852])) * 14d) / hp_489)));
}
_ = J.Set(p_485, N.y, ref S[2859], (J.Yn(p_485, ref S[2854]) + (((M_world.groundAt_144(J.Xn(p_485, ref S[2855]), J.Zn(p_485, ref S[2856]), (J.Yn(p_485, ref S[2857]) + 3d)) + 2.2d) - J.Yn(p_485, ref S[2858])) * Lib.Min(1d, (J.N(dt_482) * 3d)))));
if ((J.Set(self, N.shotT, ref S[2863], (J.Gn(self, N.shotT, ref S[2862]) - J.N(dt_482))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2864], 2.4d);
Val from_490 = J.M(J.M(self, N.hitSphere, ref S[2865]), N.clone, ref S[2866]);
_ = J.M(self, N.shoot, ref S[2867], from_490, J.M(v3_30, N.set, ref S[2868], (J.Xn(J.Get(pl_484, N.pos, ref S[2869]), ref S[2870]) + (J.Xn(J.Get(pl_484, N.vel, ref S[2871]), ref S[2872]) * 0.4d)), (J.Yn(J.Get(pl_484, N.pos, ref S[2873]), ref S[2874]) + 1d), (J.Zn(J.Get(pl_484, N.pos, ref S[2875]), ref S[2876]) + (J.Zn(J.Get(pl_484, N.vel, ref S[2877]), ref S[2878]) * 0.4d))), 12d, 10154200d);
}
if ((J.Set(self, N.ringT, ref S[2882], (J.N(J.Get(self, N.ringT, ref S[2881])) - J.N(dt_482))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[2883], 6d);
_ = J.M(self, N.ringOut, ref S[2884], J.M(J.M(p_485, N.clone, ref S[2885]), N.setY, ref S[2886], M_world.groundAt_144(J.Xn(p_485, ref S[2887]), J.Zn(p_485, ref S[2888]), J.Yn(p_485, ref S[2889]))), 10154200d, 8d);
}
_ = J.M(self, N.place, ref S[2890], ((J.Gn(self, N.hitT, ref S[2892]) > 0d) ? 0.8d : 0d));
_ = J.M(J.Get(J.Get(self, N.maskM, ref S[2893]), N.emissive, ref S[2894]), N.setHex, ref S[2895], ((J.Gn(self, N.hitT, ref S[2897]) > 0d) ? 6982272d : 1714726d));
_ = J.Set(J.Tmp(out Val t146, J.Get(J.Get(self, N.core, ref S[2898]), N.rotation, ref S[2899])), N.y, ref S[2901], (J.Yn(t146, ref S[2900]) + (J.N(dt_482) * 2d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2902]), N.position, ref S[2903]), N.copy, ref S[2904], p_485);
_ = J.M(self, N.touch, ref S[2905], 1.6d, 3.4d);
return default(Val);
}
public static Val Choir_49_fireAt(Val self, Val pos_491, Val r_492) { if ((!J.T(J.Get(self, N.awake, ref S[2906])) || (J.N(J.M(pos_491, N.distanceTo, ref S[2909], J.M(self, N.hitSphere, ref S[2910]))) > J.N(J.Add((Val)(2.6d), r_492))))) { return (Val)(false);
}
_ = J.M(self, N.strike, ref S[2911], J.M(pos_491, N.clone, ref S[2912]));
return (Val)(true);
}
public static Val Choir_49_waterAt(Val self, Val pos_493, Val r_494) { return J.M(self, N.fireAt, ref S[2913], pos_493, r_494);
}
public static Val Choir_49_gust(Val self, Val pl_495, Val f_496) { if (!J.T(J.Get(self, N.awake, ref S[2914]))) { return default(Val);
}
double dx_497 = (J.Xn(J.Get(self, N.pos, ref S[2915]), ref S[2916]) - J.Xn(J.Get(pl_495, N.pos, ref S[2917]), ref S[2918]));
double dz_498 = (J.Zn(J.Get(self, N.pos, ref S[2919]), ref S[2920]) - J.Zn(J.Get(pl_495, N.pos, ref S[2921]), ref S[2922]));
double d_499 = (J.T(out double t147, Lib.Hypot(dx_497, dz_498)) ? t147 : 1d);
if (((d_499 < 12d) && ((((dx_497 * J.Xn(f_496, ref S[2925])) + (dz_498 * J.Zn(f_496, ref S[2926]))) / d_499) > 0.6d))) { _ = J.M(self, N.strike, ref S[2927], J.M(J.M(self, N.hitSphere, ref S[2928]), N.clone, ref S[2929]));
}
return default(Val);
}
public static Val Choir_49_solidHit(Val self, Val pos_500) { return (J.T(out Val t148, J.Get(self, N.awake, ref S[2930])) ? (Val)((J.N(J.M(pos_500, N.distanceTo, ref S[2933], J.M(self, N.hitSphere, ref S[2934]))) < 2d)) : t148);
}
public static Val Choir_49_targets(Val self, Val consider_501) { if (J.T(J.Get(self, N.awake, ref S[2935]))) { _ = J.C(consider_501, J.M(J.M(self, N.hitSphere, ref S[2936]), N.clone, ref S[2937]), 0.5d);
}
return default(Val);
}
public static Val Sporeking_50_ctor(Val self, Val G_502) { _ = Guardian_35_ctor(self, G_502, "cap", "the Sporeking", "cap", 8d, 3d);
_ = J.Set(self, N.heartKey, ref S[2938], "heart19");
_ = J.Set(self, N.intro, ref S[2939], "Its cap is its crown");
_ = J.Set(self, N.hint, ref S[2940], "Its cap turns every blow. Burn it down with ember, then strike its bare head.");
_ = J.Set(self, N.home, ref S[2941], M_world.P_147((Val)("cap"), 0d, (-10d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2942]), N.copy, ref S[2943], J.Get(self, N.home, ref S[2944]));
_ = J.Set(self, N.size, ref S[2945], 3d);
_ = J.Set(self, N.bare, ref S[2946], 0d);
_ = J.Set(self, N.burnT, ref S[2947], 0d);
_ = J.Set(self, N.hopT, ref S[2948], 2d);
_ = J.Set(self, N.vy, ref S[2949], 0d);
_ = J.Set(self, N.air, ref S[2950], false);
_ = J.Set(self, N.shotT, ref S[2951], 3d);
_ = J.Set(self, N.k, ref S[2952], 3d);
_ = J.Set(self, N.capM, ref S[2953], M_beasts.skin_7(J.O(L16, 2d, 1704968d)));
{ Val q_503 = J.M(M_beasts.BEASTS_24, N.sporeking, ref S[2954], J.Get(self, N.obj, ref S[2955]), M_beasts.skin_7(J.O(L17, 2d)), J.Get(self, N.capM, ref S[2956]));
_ = J.Set(self, N.stalk, ref S[2959], J.Set(self, N.head, ref S[2958], J.Get(q_503, N.stalk, ref S[2957])));
_ = J.Set(self, N.capMesh, ref S[2961], J.Get(q_503, N.capMesh, ref S[2960]));
}
_ = J.Set(self, N.plat, ref S[2962], J.O(L18, 0d, 0d, 2d, (-999d), (-1000d), true, 20d));
_ = J.M(J.Get(G_502, N.platforms, ref S[2963]), N.push, ref S[2964], J.Get(self, N.plat, ref S[2965]));
_ = J.M(self, N.sleepPose, ref S[2966]);
return default(Val);
}
public static Val Sporeking_50_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2967]), N.copy, ref S[2968], J.Get(self, N.home, ref S[2969]));
_ = J.Set(J.Get(self, N.pos, ref S[2977]), N.y, ref S[2978], M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[2971]), ref S[2972]), J.Zn(J.Get(self, N.home, ref S[2973]), ref S[2974]), (J.Yn(J.Get(self, N.home, ref S[2975]), ref S[2976]) + 5d)));
_ = J.Set(self, N.size, ref S[2979], 3d);
_ = J.Set(self, N.bare, ref S[2980], 0d);
_ = J.Set(self, N.k, ref S[2981], 3d);
_ = J.Set(self, N.air, ref S[2982], false);
_ = J.Set(self, N.vy, ref S[2983], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2984]), N.position, ref S[2985]), N.copy, ref S[2986], J.Get(self, N.pos, ref S[2987]));
_ = J.Set(J.Get(self, N.obj, ref S[2990]), N.visible, ref S[2991], !J.T(J.Get(self, N.dead, ref S[2989])));
_ = J.Set(J.Get(self, N.plat, ref S[2993]), N.solid, ref S[2994], false);
_ = J.Set(J.Get(self, N.plat, ref S[2996]), N.top, ref S[2997], (-999d));
return default(Val);
}
public static Val Sporeking_50_get_open(Val self) { return (Val)((J.N(J.Get(self, N.bare, ref S[2999])) > 0d));
}
public static Val Sporeking_50_close(Val self) { _ = J.Set(self, N.bare, ref S[3001], Lib.Min(J.N(J.Get(self, N.bare, ref S[3000])), 0.3d));
return default(Val);
}
public static Val Sporeking_50_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3002], J.X(J.Get(self, N.pos, ref S[3003]), ref S[3004]), (J.Yn(J.Get(self, N.pos, ref S[3005]), ref S[3006]) + 3d), J.Z(J.Get(self, N.pos, ref S[3007]), ref S[3008]));
}
public static Val Sporeking_50_burn(Val self, Val at_504) { if (((J.Gn(self, N.burnT, ref S[3010]) > 0d) || J.Eq(J.Get(self, N.size, ref S[3011]), (Val)(0d)))) { return default(Val);
}
_ = J.Set(self, N.burnT, ref S[3012], 0.5d);
_ = (J.N(J.Set(self, N.size, ref S[3014], J.N(J.Get(self, N.size, ref S[3013])) - 1d)) + 1d);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_fx.burst_22(at_504, J.O(L1, 30d, 16742960d, 6d, 0.6d, 0.5d, 2d));
if (J.Eq(J.Get(self, N.size, ref S[3015]), (Val)(0d))) { _ = J.Set(self, N.bare, ref S[3016], 5d);
_ = J.Set(self, N.took, ref S[3017], 0d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[3018]), N.ui, ref S[3019]), N.banner, ref S[3020], "its cap is gone", "Now!", "Strike its bare head");
}
return default(Val);
}
public static Val Sporeking_50_update(Val self, Val dt_505) { if (!J.T(J.M(self, N.tick, ref S[3021], dt_505))) { if (!J.T(J.Get(self, N.dead, ref S[3022]))) { _ = J.Set(J.Get(self, N.plat, ref S[3024]), N.solid, ref S[3025], false);
_ = J.Set(J.Get(self, N.plat, ref S[3027]), N.top, ref S[3028], (-999d));
}
return default(Val);
}
Val G_506 = J.Get(self, N.G, ref S[3029]);
Val pl_507 = J.Get(G_506, N.player, ref S[3030]);
Val p_508 = J.Get(self, N.pos, ref S[3031]);
_ = J.Set(self, N.burnT, ref S[3033], (J.Gn(self, N.burnT, ref S[3032]) - J.N(dt_505)));
if ((J.N(J.Get(self, N.bare, ref S[3035])) > 0d)) { _ = J.Set(self, N.bare, ref S[3037], (J.N(J.Get(self, N.bare, ref S[3036])) - J.N(dt_505)));
if ((J.N(J.Get(self, N.bare, ref S[3039])) <= 0d)) { _ = J.Set(self, N.size, ref S[3040], 3d);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = J.M(self, N.ringOut, ref S[3041], p_508, 14196991d, 9d);
}
} else { double gy_511 = M_world.groundAt_144(J.Xn(p_508, ref S[3042]), J.Zn(p_508, ref S[3043]), (J.Yn(p_508, ref S[3044]) + 3d));
if ((!J.T(J.Get(self, N.air, ref S[3045])) && (J.Set(self, N.hopT, ref S[3049], (J.Gn(self, N.hopT, ref S[3048]) - J.N(dt_505))) <= 0d))) { _ = J.Set(self, N.hopT, ref S[3050], 2.6d);
_ = J.Set(self, N.air, ref S[3051], true);
_ = J.Set(self, N.vy, ref S[3052], 13d);
double dx_512 = (J.Xn(J.Get(pl_507, N.pos, ref S[3053]), ref S[3054]) - J.Xn(p_508, ref S[3055]));
double dz_513 = (J.Zn(J.Get(pl_507, N.pos, ref S[3056]), ref S[3057]) - J.Zn(p_508, ref S[3058]));
double d_514 = (J.T(out double t155, Lib.Hypot(dx_512, dz_513)) ? t155 : 1d);
_ = J.Set(self, N.hv, ref S[3059], J.O(L19, ((dx_512 / d_514) * Lib.Min(7d, (d_514 / 1.6d))), ((dz_513 / d_514) * Lib.Min(7d, (d_514 / 1.6d)))));
}
if (J.T(J.Get(self, N.air, ref S[3060]))) { _ = J.Set(self, N.vy, ref S[3062], (J.N(J.Get(self, N.vy, ref S[3061])) - (22d * J.N(dt_505))));
_ = J.Set(p_508, N.x, ref S[3066], (J.Xn(p_508, ref S[3063]) + (J.Xn(J.Get(self, N.hv, ref S[3064]), ref S[3065]) * J.N(dt_505))));
_ = J.Set(p_508, N.z, ref S[3070], (J.Zn(p_508, ref S[3067]) + (J.Zn(J.Get(self, N.hv, ref S[3068]), ref S[3069]) * J.N(dt_505))));
_ = J.Set(p_508, N.y, ref S[3073], (J.Yn(p_508, ref S[3071]) + (J.N(J.Get(self, N.vy, ref S[3072])) * J.N(dt_505))));
double g2_515 = M_world.groundAt_144(J.Xn(p_508, ref S[3074]), J.Zn(p_508, ref S[3075]), (J.Yn(p_508, ref S[3076]) + 3d));
if (((J.Yn(p_508, ref S[3078]) <= g2_515) && (J.N(J.Get(self, N.vy, ref S[3080])) < 0d))) { _ = J.Set(p_508, N.y, ref S[3081], g2_515);
_ = J.Set(self, N.air, ref S[3082], false);
_ = J.M(self, N.ringOut, ref S[3083], p_508, 14196991d, 8d);
_ = J.M(G_506, N.shake, ref S[3084], 0.3d);
}
} else { _ = J.Set(p_508, N.y, ref S[3085], gy_511);
}
if ((J.Set(self, N.shotT, ref S[3089], (J.Gn(self, N.shotT, ref S[3088]) - J.N(dt_505))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[3090], 3d);
{ Arr t156 = (kept121 ??= J.It(J.A((-0.3d), 0d, 0.3d))); for (int it156 = 0; it156 < t156.n; it156++) { Val a_516 = t156.a[it156];
{ double dx_517 = (J.Xn(J.Get(pl_507, N.pos, ref S[3091]), ref S[3092]) - J.Xn(p_508, ref S[3093]));
double dz_518 = (J.Zn(J.Get(pl_507, N.pos, ref S[3094]), ref S[3095]) - J.Zn(p_508, ref S[3096]));
double c_519 = Lib.Cos(J.N(a_516));
double sn_520 = Lib.Sin(J.N(a_516));
_ = J.M(self, N.shoot, ref S[3097], J.M(J.M(J.M(self, N.hitSphere, ref S[3098]), N.clone, ref S[3099]), N.setY, ref S[3100], (J.Yn(p_508, ref S[3101]) + 4d)), J.M(v3_30, N.set, ref S[3102], (J.Xn(p_508, ref S[3103]) + ((dx_517 * c_519) - (dz_518 * sn_520))), (J.Yn(J.Get(pl_507, N.pos, ref S[3104]), ref S[3105]) + 1d), (J.Zn(p_508, ref S[3106]) + ((dx_517 * sn_520) + (dz_518 * c_519)))), 10d, 14196991d, 0.6d);
} } }
}
}
double hp_509 = Lib.Hypot((J.Xn(p_508, ref S[3107]) - J.Xn(J.Get(self, N.home, ref S[3108]), ref S[3109])), (J.Zn(p_508, ref S[3110]) - J.Zn(J.Get(self, N.home, ref S[3111]), ref S[3112])));
if ((hp_509 > 18d)) { _ = J.Set(p_508, N.x, ref S[3118], (J.Xn(J.Get(self, N.home, ref S[3113]), ref S[3114]) + (((J.Xn(p_508, ref S[3115]) - J.Xn(J.Get(self, N.home, ref S[3116]), ref S[3117])) * 18d) / hp_509)));
_ = J.Set(p_508, N.z, ref S[3124], (J.Zn(J.Get(self, N.home, ref S[3119]), ref S[3120]) + (((J.Zn(p_508, ref S[3121]) - J.Zn(J.Get(self, N.home, ref S[3122]), ref S[3123])) * 18d) / hp_509)));
}
_ = J.Set(self, N.k, ref S[3128], J.Add(J.Get(self, N.k, ref S[3125]), (Val)(((J.N(J.Get(self, N.size, ref S[3126])) - J.N(J.Get(self, N.k, ref S[3127]))) * Lib.Min(1d, (J.N(dt_505) * 6d))))));
double cr_510 = (0.6d + (J.N(J.Get(self, N.k, ref S[3129])) * 0.75d));
_ = J.M(J.Get(J.Get(self, N.capMesh, ref S[3130]), N.scale, ref S[3131]), N.set, ref S[3132], cr_510, (cr_510 * 0.6d), cr_510);
_ = J.Set(J.Get(self, N.capMesh, ref S[3136]), N.visible, ref S[3137], (J.N(J.Get(self, N.k, ref S[3135])) > 0.08d));
_ = Lib.Object_assign(J.Get(self, N.plat, ref S[3138]), J.O(L20, J.X(p_508, ref S[3139]), J.Z(p_508, ref S[3140]), (cr_510 * 0.95d), ((J.Yn(p_508, ref S[3141]) + 3.2d) + (cr_510 * 0.6d)), (J.N(J.Get(self, N.size, ref S[3143])) > 0d), (14d + (J.N(J.Get(self, N.size, ref S[3144])) * 4d))));
_ = J.Set(J.Get(self, N.plat, ref S[3148]), N.bottom, ref S[3149], (J.N(J.Get(J.Get(self, N.plat, ref S[3146]), N.top, ref S[3147])) - 0.4d));
_ = J.M(J.Get(J.Get(self, N.capM, ref S[3150]), N.emissive, ref S[3151]), N.setHex, ref S[3152], ((J.Gn(self, N.hitT, ref S[3154]) > 0d) ? 9054778d : ((J.N(J.Get(self, N.bare, ref S[3156])) > 0d) ? 0d : 1704968d)));
if (J.NN(out Val t159, J.Get(J.Get(J.Get(self, N.head, ref S[3157]), N.material, ref S[3158]), N.emissive, ref S[3159])) && J.NN(out Val t160, J.Get(t159, N.setHex, ref S[3160]))) { _ = J.CS(t160, t159, (((J.N(J.Get(self, N.bare, ref S[3162])) > 0d) && (J.Gn(self, N.hitT, ref S[3164]) > 0d)) ? 6965818d : 0d)); }
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3165]), N.position, ref S[3166]), N.copy, ref S[3167], p_508);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3176]), N.rotation, ref S[3177]), N.y, ref S[3178], Lib.Atan2((J.Xn(J.Get(pl_507, N.pos, ref S[3170]), ref S[3171]) - J.Xn(p_508, ref S[3172])), (J.Zn(J.Get(pl_507, N.pos, ref S[3173]), ref S[3174]) - J.Zn(p_508, ref S[3175]))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3184]), N.rotation, ref S[3185]), N.z, ref S[3186], ((J.N(J.Get(self, N.bare, ref S[3182])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[3183])) * 6d)) * 0.15d) : 0d));
_ = J.M(self, N.touch, ref S[3187], 1.4d, 3d);
return default(Val);
}
public static Val Sporeking_50_fireAt(Val self, Val pos_521, Val r_522) { if ((!J.T(J.Get(self, N.awake, ref S[3188])) || (J.N(J.M(pos_521, N.distanceTo, ref S[3191], J.M(self, N.hitSphere, ref S[3192]))) > J.N(J.Add((Val)(2.8d), r_522))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3193]))) { _ = J.M(self, N.hurt, ref S[3194], 1d, pos_521);
} else { _ = J.M(self, N.burn, ref S[3195], pos_521);
}
return (Val)(true);
}
public static Val Sporeking_50_waterAt(Val self, Val pos_523, Val r_524) { if ((!J.T(J.Get(self, N.awake, ref S[3196])) || (J.N(J.M(pos_523, N.distanceTo, ref S[3199], J.M(self, N.hitSphere, ref S[3200]))) > J.N(J.Add((Val)(2.8d), r_524))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3201]))) { _ = J.M(self, N.hurt, ref S[3202], 1d, pos_523);
} else if ((J.N(J.Get(self, N.size, ref S[3204])) < 3d)) { _ = (J.N(J.Set(self, N.size, ref S[3206], J.N(J.Get(self, N.size, ref S[3205])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = J.M(J.Get(self, N.G, ref S[3207]), N.hintOnce, ref S[3208], "king-grow", "Water only makes its cap grow back.", 5d);
} else { _ = J.M(self, N.clang, ref S[3209], pos_523);
}

return (Val)(true);
}
public static Val Sporeking_50_gust(Val self, Val pl_525, Val f_526) { if ((!J.T(J.Get(self, N.awake, ref S[3210])) || !J.T(J.Get(self, N.open, ref S[3211])))) { return default(Val);
}
double dx_527 = (J.Xn(J.Get(self, N.pos, ref S[3212]), ref S[3213]) - J.Xn(J.Get(pl_525, N.pos, ref S[3214]), ref S[3215]));
double dz_528 = (J.Zn(J.Get(self, N.pos, ref S[3216]), ref S[3217]) - J.Zn(J.Get(pl_525, N.pos, ref S[3218]), ref S[3219]));
double d_529 = (J.T(out double t163, Lib.Hypot(dx_527, dz_528)) ? t163 : 1d);
if (((d_529 < 11d) && ((((dx_527 * J.Xn(f_526, ref S[3222])) + (dz_528 * J.Zn(f_526, ref S[3223]))) / d_529) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3224], 1d, J.M(J.M(self, N.hitSphere, ref S[3225]), N.clone, ref S[3226]));
}
return default(Val);
}
public static Val Sporeking_50_pound(Val self, Val p_530) { if (((J.T(J.Get(self, N.awake, ref S[3227])) && J.T(J.Get(self, N.open, ref S[3228]))) && (Lib.Hypot((J.Xn(p_530, ref S[3235]) - J.Xn(J.Get(self, N.pos, ref S[3236]), ref S[3237])), (J.Zn(p_530, ref S[3238]) - J.Zn(J.Get(self, N.pos, ref S[3239]), ref S[3240]))) < 3d))) { _ = J.M(self, N.hurt, ref S[3241], 2d, J.M(J.M(self, N.hitSphere, ref S[3242]), N.clone, ref S[3243]));
}
return default(Val);
}
public static Val Sporeking_50_solidHit(Val self, Val pos_531) { return (J.T(out Val t164, J.Get(self, N.awake, ref S[3244])) ? (Val)((J.N(J.M(pos_531, N.distanceTo, ref S[3247], J.M(self, N.hitSphere, ref S[3248]))) < 2d)) : t164);
}
public static Val Sporeking_50_targets(Val self, Val consider_532, Val wantFire_533) { if ((J.T(J.Get(self, N.awake, ref S[3249])) && (J.T(wantFire_533) || J.T(J.Get(self, N.open, ref S[3250]))))) { _ = J.C(consider_532, J.M(J.M(self, N.hitSphere, ref S[3251]), N.clone, ref S[3252]), 0.5d);
}
return default(Val);
}
public static Val Maw_51_ctor(Val self, Val G_534) { _ = Guardian_35_ctor(self, G_534, "bub", "the Brine Maw", "bub", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3253], "heart20");
_ = J.Set(self, N.intro, ref S[3254], "It breathes in the sea");
_ = J.Set(self, N.hint, ref S[3255], "Its shell turns every blow. Feed it a bubble when it gapes.");
_ = J.Set(self, N.home, ref S[3256], M_world.P_147((Val)("bub"), 16d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[3257]), N.copy, ref S[3258], J.Get(self, N.home, ref S[3259]));
_ = J.Set(self, N.phase, ref S[3260], "shut");
_ = J.Set(self, N.phT, ref S[3261], 4d);
_ = J.Set(self, N.shotT, ref S[3262], 1.5d);
_ = J.Set(self, N.choke, ref S[3263], 0d);
_ = J.Set(self, N.gape, ref S[3264], 0d);
_ = J.Set(self, N.wells, ref S[3265], Val.Null);
Val g_535 = J.Get(self, N.obj, ref S[3266]);
{ Val q_536 = J.M(M_beasts.BEASTS_24, N.maw, ref S[3267], g_535, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.lower, ref S[3269], J.Get(q_536, N.lower, ref S[3268]));
_ = J.Set(self, N.lid, ref S[3271], J.Get(q_536, N.lid, ref S[3270]));
}
_ = J.Set(self, N.pearlM, ref S[3272], (Val)new Three.MeshLambertMaterial(J.O(L10, 16051960d, 4864602d)));
_ = J.Set(self, N.pearl, ref S[3274], (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.9d, 16d, 12d), J.Get(self, N.pearlM, ref S[3273])));
_ = J.M(J.Get(J.Get(self, N.pearl, ref S[3275]), N.position, ref S[3276]), N.set, ref S[3277], 0d, 1.6d, 0.2d);
_ = J.M(g_535, N.add, ref S[3278], J.Get(self, N.pearl, ref S[3279]));
_ = J.Set(self, N.glow, ref S[3280], M_fx.glowSprite_24((Val)(10152191d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3281]), N.position, ref S[3282]), N.set, ref S[3283], 0d, 2d, 1.5d);
_ = J.M(g_535, N.add, ref S[3284], J.Get(self, N.glow, ref S[3285]));
_ = J.M(self, N.sleepPose, ref S[3286]);
return default(Val);
}
public static Val Maw_51_setup(Val self) { Val B_537 = default(Val);
Val h_538 = default(Val);
if ((J.T(J.Get(self, N.wells, ref S[3287])) || !J.T(J.Get(J.Get(self, N.G, ref S[3288]), N.bub, ref S[3289])))) { return default(Val);
}
B_537 = J.Get(J.Get(self, N.G, ref S[3290]), N.bub, ref S[3291]);
h_538 = J.Get(self, N.home, ref S[3292]);
_ = J.Set(self, N.wells, ref S[3301], J.M(J.A(J.A((-7d), 7d), J.A(7d, 7d)), N.map, ref S[3293], J.F1((_169, p169_0) => { Val dx_539 = J.At(p169_0, 0d);
Val dz_540 = J.At(p169_0, 1d);
Val p_541 = J.M(J.M(h_538, N.clone, ref S[3294]), N.add, ref S[3295], (Val)new Three.Vector3(dx_539, 0d, dz_540));
_ = J.Set(p_541, N.y, ref S[3299], M_world.groundAt_144(J.Xn(p_541, ref S[3296]), J.Zn(p_541, ref S[3297]), (J.Yn(p_541, ref S[3298]) + 6d)));
return J.M(B_537, N.addWell, ref S[3300], p_541, 2.6d);
})));
return default(Val);
}
public static Val Maw_51_sleepPose(Val self) { _ = J.M(self, N.setup, ref S[3302]);
_ = J.M(J.Get(self, N.pos, ref S[3303]), N.copy, ref S[3304], J.Get(self, N.home, ref S[3305]));
_ = J.Set(J.Get(self, N.pos, ref S[3313]), N.y, ref S[3314], M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[3307]), ref S[3308]), J.Zn(J.Get(self, N.home, ref S[3309]), ref S[3310]), (J.Yn(J.Get(self, N.home, ref S[3311]), ref S[3312]) + 5d)));
_ = J.Set(self, N.phase, ref S[3315], "shut");
_ = J.Set(self, N.phT, ref S[3316], 4d);
_ = J.Set(self, N.choke, ref S[3317], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3318]), N.position, ref S[3319]), N.copy, ref S[3320], J.Get(self, N.pos, ref S[3321]));
_ = J.Set(J.Get(self, N.obj, ref S[3324]), N.visible, ref S[3325], !J.T(J.Get(self, N.dead, ref S[3323])));
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[3328]), N.rotation, ref S[3329]), N.x, ref S[3330], 0d);
return default(Val);
}
public static Val Maw_51_get_open(Val self) { return (Val)((J.Gn(self, N.choke, ref S[3332]) > 0d));
}
public static Val Maw_51_close(Val self) { _ = J.Set(self, N.choke, ref S[3334], Lib.Min(J.Gn(self, N.choke, ref S[3333]), 0.4d));
return default(Val);
}
public static Val Maw_51_mouth(Val self) { return J.M(v3b_31, N.set, ref S[3335], (J.Xn(J.Get(self, N.pos, ref S[3336]), ref S[3337]) + (Lib.Sin(J.Yn(J.Get(J.Get(self, N.obj, ref S[3338]), N.rotation, ref S[3339]), ref S[3340])) * 2.4d)), (J.Yn(J.Get(self, N.pos, ref S[3341]), ref S[3342]) + 1.8d), (J.Zn(J.Get(self, N.pos, ref S[3343]), ref S[3344]) + (Lib.Cos(J.Yn(J.Get(J.Get(self, N.obj, ref S[3345]), N.rotation, ref S[3346]), ref S[3347])) * 2.4d)));
}
public static Val Maw_51_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3348], J.X(J.Get(self, N.pos, ref S[3349]), ref S[3350]), (J.Yn(J.Get(self, N.pos, ref S[3351]), ref S[3352]) + 1.8d), J.Z(J.Get(self, N.pos, ref S[3353]), ref S[3354]));
}
public static Val Maw_51_update(Val self, Val dt_542) { if (!J.T(J.M(self, N.tick, ref S[3355], dt_542))) { return default(Val);
}
Val G_543 = J.Get(self, N.G, ref S[3356]);
Val pl_544 = J.Get(G_543, N.player, ref S[3357]);
Val p_545 = J.Get(self, N.pos, ref S[3358]);
Val B_546 = J.Get(G_543, N.bub, ref S[3359]);
if ((J.Gn(self, N.choke, ref S[3361]) > 0d)) { _ = J.Set(self, N.choke, ref S[3363], (J.Gn(self, N.choke, ref S[3362]) - J.N(dt_542)));
if ((J.Gn(self, N.choke, ref S[3365]) <= 0d)) { _ = J.Set(self, N.phase, ref S[3366], "shut");
_ = J.Set(self, N.phT, ref S[3367], 4.5d);
_ = J.Set(self, N.took, ref S[3368], 0d);
_ = J.M(self, N.ringOut, ref S[3369], p_545, 10152191d, 9d);
}
} else if ((J.Set(self, N.phT, ref S[3373], (J.Gn(self, N.phT, ref S[3372]) - J.N(dt_542))) <= 0d)) { if (J.Eq(J.Get(self, N.phase, ref S[3374]), (Val)("shut"))) { _ = J.Set(self, N.phase, ref S[3375], "gape");
_ = J.Set(self, N.phT, ref S[3376], 4d);
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = J.M(G_543, N.hintOnce, ref S[3377], "maw-gape", "It gapes and breathes in. Feed it a bubble!", 6d);
} else { _ = J.Set(self, N.phase, ref S[3378], "shut");
_ = J.Set(self, N.phT, ref S[3379], 5d);
}
}

if ((J.Gn(self, N.choke, ref S[3381]) <= 0d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[3390]), N.rotation, ref S[3391]), N.y, ref S[3392], Lib.Atan2((J.Xn(J.Get(pl_544, N.pos, ref S[3384]), ref S[3385]) - J.Xn(p_545, ref S[3386])), (J.Zn(J.Get(pl_544, N.pos, ref S[3387]), ref S[3388]) - J.Zn(p_545, ref S[3389]))));
}
if (((J.Eq(J.Get(self, N.phase, ref S[3393]), (Val)("shut")) && (J.Gn(self, N.choke, ref S[3395]) <= 0d)) && (J.Set(self, N.shotT, ref S[3399], (J.Gn(self, N.shotT, ref S[3398]) - J.N(dt_542))) <= 0d))) { _ = J.Set(self, N.shotT, ref S[3400], 1.7d);
_ = J.M(self, N.shoot, ref S[3401], J.M(J.M(self, N.mouth, ref S[3402]), N.clone, ref S[3403]), J.M(v3_30, N.set, ref S[3404], J.X(J.Get(pl_544, N.pos, ref S[3405]), ref S[3406]), (J.Yn(J.Get(pl_544, N.pos, ref S[3407]), ref S[3408]) + 1d), J.Z(J.Get(pl_544, N.pos, ref S[3409]), ref S[3410])), 9d, 10152191d);
}
if ((J.Eq(J.Get(self, N.phase, ref S[3411]), (Val)("gape")) && (J.Gn(self, N.choke, ref S[3413]) <= 0d))) { Val m_547 = J.M(self, N.mouth, ref S[3414]);
{ Arr t169 = J.It((J.T(out Val t170, (J.NN(out Val t171, B_546) ? J.Get(t171, N.bubbles, ref S[3415]) : default(Val))) ? t170 : J.A())); for (int it169 = 0; it169 < t169.n; it169++) { Val b_551 = t169.a[it169];
{ double dx_552 = (J.Xn(m_547, ref S[3416]) - J.Xn(J.Get(b_551, N.pos, ref S[3417]), ref S[3418]));
double dz_553 = (J.Zn(m_547, ref S[3419]) - J.Zn(J.Get(b_551, N.pos, ref S[3420]), ref S[3421]));
double d_554 = Lib.Hypot(dx_552, dz_553);
if ((d_554 < 16d)) { _ = J.Set(J.Tmp(out Val t172, J.Get(b_551, N.vel, ref S[3422])), N.x, ref S[3424], (J.Xn(t172, ref S[3423]) + (((dx_552 / Lib.Max(d_554, 0.1d)) * 9d) * J.N(dt_542))));
_ = J.Set(J.Tmp(out Val t173, J.Get(b_551, N.vel, ref S[3425])), N.z, ref S[3427], (J.Zn(t173, ref S[3426]) + (((dz_553 / Lib.Max(d_554, 0.1d)) * 9d) * J.N(dt_542))));
}
if (((d_554 < 2.6d) && (Math.Abs((J.Yn(J.Get(b_551, N.pos, ref S[3431]), ref S[3432]) - J.Yn(m_547, ref S[3433]))) < 4d))) { _ = J.M(B_546, N.pop, ref S[3434], b_551, true);
_ = J.Set(self, N.choke, ref S[3435], 6d);
_ = J.Set(self, N.took, ref S[3436], 0d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(G_543, N.shake, ref S[3437], 0.4d);
_ = M_fx.burst_22(m_547, J.O(L0, 40d, 13169919d, 6d, 0.6d, 0.5d));
_ = J.M(J.Get(G_543, N.ui, ref S[3438]), N.banner, ref S[3439], "it chokes", "Now!", "Strike the pearl");
break;
}
} } }
double dx_548 = (J.Xn(m_547, ref S[3440]) - J.Xn(J.Get(pl_544, N.pos, ref S[3441]), ref S[3442]));
double dz_549 = (J.Zn(m_547, ref S[3443]) - J.Zn(J.Get(pl_544, N.pos, ref S[3444]), ref S[3445]));
double d_550 = Lib.Hypot(dx_548, dz_549);
if ((((d_550 < 11d) && (d_550 > 1d)) && J.T(J.Get(pl_544, N.grounded, ref S[3446])))) { _ = J.Set(J.Tmp(out Val t174, J.Get(pl_544, N.pos, ref S[3447])), N.x, ref S[3449], (J.Xn(t174, ref S[3448]) + (((dx_548 / d_550) * 2.2d) * J.N(dt_542))));
_ = J.Set(J.Tmp(out Val t175, J.Get(pl_544, N.pos, ref S[3450])), N.z, ref S[3452], (J.Zn(t175, ref S[3451]) + (((dz_549 / d_550) * 2.2d) * J.N(dt_542))));
}
if ((Lib.Random() < (J.N(dt_542) * 30d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[3453], (J.Xn(m_547, ref S[3454]) + ((Lib.Random() - 0.5d) * 12d)), (J.Yn(m_547, ref S[3455]) + (Lib.Random() * 3d)), (J.Zn(m_547, ref S[3456]) + ((Lib.Random() - 0.5d) * 12d))), J.O(L5, ((J.Xn(m_547, ref S[3457]) - J.Xn(v3_30, ref S[3458])) * 0.6d), 0d, ((J.Zn(m_547, ref S[3459]) - J.Zn(v3_30, ref S[3460])) * 0.6d)), J.O(L6, 13169919d, 0.5d, 0.25d));
}
}
_ = J.Set(self, N.gape, ref S[3466], (J.Gn(self, N.gape, ref S[3461]) + ((((J.Gn(self, N.choke, ref S[3463]) > 0d) ? 1.1d : (J.Eq(J.Get(self, N.phase, ref S[3464]), (Val)("gape")) ? 0.55d : 0d)) - J.Gn(self, N.gape, ref S[3465])) * Lib.Min(1d, (J.N(dt_542) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[3470]), N.rotation, ref S[3471]), N.x, ref S[3472], (-J.Gn(self, N.gape, ref S[3469])));
_ = J.M(J.Get(J.Get(self, N.pearlM, ref S[3473]), N.emissive, ref S[3474]), N.setHex, ref S[3475], ((J.Gn(self, N.hitT, ref S[3477]) > 0d) ? 16765562d : ((J.Gn(self, N.choke, ref S[3479]) > 0d) ? 9075354d : 2763322d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3480]), N.scale, ref S[3481]), N.setScalar, ref S[3482], ((J.Gn(self, N.choke, ref S[3484]) > 0d) ? 5d : 0.01d));
_ = J.M(self, N.touch, ref S[3485], 3d, 3d);
return default(Val);
}
public static Val Maw_51_fireAt(Val self, Val pos_555, Val r_556) { if ((!J.T(J.Get(self, N.awake, ref S[3486])) || (J.N(J.M(pos_555, N.distanceTo, ref S[3489], J.M(self, N.hitSphere, ref S[3490]))) > J.N(J.Add((Val)(3.4d), r_556))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3491]))) { _ = J.M(self, N.hurt, ref S[3492], 1d, pos_555);
} else { _ = J.M(self, N.clang, ref S[3493], pos_555);
}
return (Val)(true);
}
public static Val Maw_51_waterAt(Val self, Val pos_557, Val r_558) { if ((!J.T(J.Get(self, N.awake, ref S[3494])) || (J.N(J.M(pos_557, N.distanceTo, ref S[3497], J.M(self, N.hitSphere, ref S[3498]))) > J.N(J.Add((Val)(3.4d), r_558))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3499]))) { _ = J.M(self, N.hurt, ref S[3500], 1d, pos_557);
} else { _ = J.M(self, N.clang, ref S[3501], pos_557);
}
return (Val)(true);
}
public static Val Maw_51_gust(Val self, Val pl_559, Val f_560) { if ((!J.T(J.Get(self, N.awake, ref S[3502])) || !J.T(J.Get(self, N.open, ref S[3503])))) { return default(Val);
}
double dx_561 = (J.Xn(J.Get(self, N.pos, ref S[3504]), ref S[3505]) - J.Xn(J.Get(pl_559, N.pos, ref S[3506]), ref S[3507]));
double dz_562 = (J.Zn(J.Get(self, N.pos, ref S[3508]), ref S[3509]) - J.Zn(J.Get(pl_559, N.pos, ref S[3510]), ref S[3511]));
double d_563 = (J.T(out double t177, Lib.Hypot(dx_561, dz_562)) ? t177 : 1d);
if (((d_563 < 11d) && ((((dx_561 * J.Xn(f_560, ref S[3514])) + (dz_562 * J.Zn(f_560, ref S[3515]))) / d_563) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3516], 1d, J.M(J.M(self, N.hitSphere, ref S[3517]), N.clone, ref S[3518]));
}
return default(Val);
}
public static Val Maw_51_pound(Val self, Val p_564) { if (((J.T(J.Get(self, N.awake, ref S[3519])) && J.T(J.Get(self, N.open, ref S[3520]))) && (Lib.Hypot((J.Xn(p_564, ref S[3527]) - J.Xn(J.Get(self, N.pos, ref S[3528]), ref S[3529])), (J.Zn(p_564, ref S[3530]) - J.Zn(J.Get(self, N.pos, ref S[3531]), ref S[3532]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[3533], 2d, J.M(J.M(self, N.hitSphere, ref S[3534]), N.clone, ref S[3535]));
}
return default(Val);
}
public static Val Maw_51_solidHit(Val self, Val pos_565) { return (J.T(out Val t178, J.Get(self, N.awake, ref S[3536])) ? (Val)((J.N(J.M(pos_565, N.distanceTo, ref S[3539], J.M(self, N.hitSphere, ref S[3540]))) < 2.6d)) : t178);
}
public static Val Maw_51_targets(Val self, Val consider_566, Val wantFire_567, Val wantWater_568) { if ((J.T(J.Get(self, N.awake, ref S[3541])) && J.T(J.Get(self, N.open, ref S[3542])))) { _ = J.C(consider_566, J.M(J.M(self, N.hitSphere, ref S[3543]), N.clone, ref S[3544]), 0.5d);
}
return default(Val);
}
public static Val Toad_52_ctor(Val self, Val G_569) { _ = Guardian_35_ctor(self, G_569, "tee", "the Anvil Toad", "tee", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3545], "heart21");
_ = J.Set(self, N.intro, ref S[3546], "It weighs as much as two stones");
_ = J.Set(self, N.hint, ref S[3547], "Its hide turns every blow. Weigh down the pan it sits on: when it leaps, the scale cannot tip, and it falls.");
_ = J.Set(self, N.home, ref S[3548], M_world.P_147((Val)("tee"), 16d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[3549]), N.copy, ref S[3550], J.Get(self, N.home, ref S[3551]));
_ = J.Set(self, N.sc, ref S[3552], Val.Null);
_ = J.Set(self, N.k, ref S[3553], 0d);
_ = J.Set(self, N.phase, ref S[3554], "sit");
_ = J.Set(self, N.phT, ref S[3555], 3.5d);
_ = J.Set(self, N.shotT, ref S[3556], 1.8d);
_ = J.Set(self, N.lie, ref S[3557], 0d);
_ = J.Set(self, N.flip, ref S[3558], 0d);
_ = J.Set(self, N.bellyM, ref S[3559], (Val)new Three.MeshLambertMaterial(J.O(L10, 14207120d, 0d)));
Val g_570 = J.Set(self, N.body, ref S[3560], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[3561]), N.add, ref S[3562], g_570);
_ = J.M(M_beasts.BEASTS_24, N.toad, ref S[3563], g_570, J.Get(self, N.bellyM, ref S[3564]));
_ = J.Set(self, N.glow, ref S[3565], M_fx.glowSprite_24((Val)(15253600d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3566]), N.position, ref S[3567]), N.set, ref S[3568], 0d, 0.6d, 0d);
_ = J.M(J.Get(self, N.obj, ref S[3569]), N.add, ref S[3570], J.Get(self, N.glow, ref S[3571]));
_ = J.M(self, N.sleepPose, ref S[3572]);
return default(Val);
}
public static Val Toad_52_setup(Val self) { if ((J.T(J.Get(self, N.sc, ref S[3573])) || !J.T(J.Get(J.Get(self, N.G, ref S[3574]), N.tee, ref S[3575])))) { return default(Val);
}
Val T_571 = J.Get(J.Get(self, N.G, ref S[3576]), N.tee, ref S[3577]);
_ = J.Set(self, N.sc, ref S[3581], J.M(T_571, N.addScale, ref S[3578], J.M(T_571, N.pivotOver, ref S[3579], J.Get(self, N.home, ref S[3580])), (Val)new Three.Vector3(1d, 0d, 0d), (Val)J.O0()));
return default(Val);
}
public static Val Toad_52_panPos(Val self, Val k_572) { return J.Get(J.Get(J.GetK(J.Get(J.Get(self, N.sc, ref S[3582]), N.pans, ref S[3583]), k_572), N.g, ref S[3584]), N.position, ref S[3585]);
}
public static Val Toad_52_sleepPose(Val self) { _ = J.M(self, N.setup, ref S[3586]);
if (!J.T(J.Get(self, N.sc, ref S[3587]))) { return default(Val);
}
Val sc_573 = J.Get(self, N.sc, ref S[3588]);
_ = J.Set(self, N.k, ref S[3589], 0d);
_ = J.Set(self, N.phase, ref S[3590], "sit");
_ = J.Set(self, N.phT, ref S[3591], 3.5d);
_ = J.Set(self, N.lie, ref S[3592], 0d);
_ = J.Set(self, N.flip, ref S[3593], 0d);
_ = J.SetK(J.Get(sc_573, N.extra, ref S[3596]), 0d, (J.T(J.Get(self, N.dead, ref S[3595])) ? 0d : 4d));
_ = J.SetK(J.Get(sc_573, N.extra, ref S[3598]), 1d, 0d);
_ = J.M(J.Get(self, N.pos, ref S[3599]), N.copy, ref S[3600], J.M(J.Get(J.Get(self, N.G, ref S[3601]), N.tee, ref S[3602]), N.panPosAt, ref S[3603], sc_573, 0d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3604]), N.position, ref S[3605]), N.copy, ref S[3606], J.Get(self, N.pos, ref S[3607]));
_ = J.Set(J.Get(self, N.obj, ref S[3610]), N.visible, ref S[3611], !J.T(J.Get(self, N.dead, ref S[3609])));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[3614]), N.rotation, ref S[3615]), N.z, ref S[3616], 0d);
return default(Val);
}
public static Val Toad_52_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[3617]), (Val)("lie")));
}
public static Val Toad_52_close(Val self) { _ = J.Set(self, N.lie, ref S[3619], Lib.Min(J.Gn(self, N.lie, ref S[3618]), 0.4d));
return default(Val);
}
public static Val Toad_52_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3620], J.X(J.Get(self, N.pos, ref S[3621]), ref S[3622]), (J.Yn(J.Get(self, N.pos, ref S[3623]), ref S[3624]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[3625]), ref S[3626]));
}
public static Val Toad_52_defeat(Val self) { if (J.T(J.Get(self, N.sc, ref S[3627]))) { _ = J.Set(J.Get(self, N.sc, ref S[3629]), N.extra, ref S[3630], J.A(0d, 0d));
}
_ = Guardian_35_defeat(self);
return default(Val);
}
public static Val Toad_52_update(Val self, Val dt_574) { _ = J.M(self, N.setup, ref S[3631]);
if ((!J.T(J.M(self, N.tick, ref S[3632], dt_574)) || !J.T(J.Get(self, N.sc, ref S[3633])))) { return default(Val);
}
Val G_575 = J.Get(self, N.G, ref S[3634]);
Val pl_576 = J.Get(G_575, N.player, ref S[3635]);
Val sc_577 = J.Get(self, N.sc, ref S[3636]);
Val T_578 = J.Get(G_575, N.tee, ref S[3637]);
Val p_579 = J.Get(self, N.pos, ref S[3638]);
if (J.Eq(J.Get(self, N.phase, ref S[3639]), (Val)("sit"))) { _ = J.M(p_579, N.copy, ref S[3640], J.M(self, N.panPos, ref S[3641], J.Get(self, N.k, ref S[3642])));
_ = J.SetK(J.Get(sc_577, N.extra, ref S[3645]), J.Get(self, N.k, ref S[3644]), 4d);
_ = J.SetK(J.Get(sc_577, N.extra, ref S[3648]), (1d - J.N(J.Get(self, N.k, ref S[3647]))), 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3657]), N.rotation, ref S[3658]), N.y, ref S[3659], Lib.Atan2((J.Xn(J.Get(pl_576, N.pos, ref S[3651]), ref S[3652]) - J.Xn(p_579, ref S[3653])), (J.Zn(J.Get(pl_576, N.pos, ref S[3654]), ref S[3655]) - J.Zn(p_579, ref S[3656]))));
if ((J.Set(self, N.shotT, ref S[3663], (J.Gn(self, N.shotT, ref S[3662]) - J.N(dt_574))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[3664], 1.8d);
_ = J.M(self, N.shoot, ref S[3665], J.M(v3_30, N.set, ref S[3666], J.X(p_579, ref S[3667]), (J.Yn(p_579, ref S[3668]) + 1.8d), J.Z(p_579, ref S[3669])), J.M(J.M(v3b_31, N.set, ref S[3670], J.X(J.Get(pl_576, N.pos, ref S[3671]), ref S[3672]), (J.Yn(J.Get(pl_576, N.pos, ref S[3673]), ref S[3674]) + 1d), J.Z(J.Get(pl_576, N.pos, ref S[3675]), ref S[3676])), N.clone, ref S[3677]), 11d, 15253600d, 0.35d);
}
if ((J.Set(self, N.phT, ref S[3681], (J.Gn(self, N.phT, ref S[3680]) - J.N(dt_574))) <= 0d)) { _ = J.Set(self, N.phase, ref S[3682], "leap");
_ = J.Set(self, N.phT, ref S[3683], 0d);
_ = J.Set(self, N.from, ref S[3685], J.M(p_579, N.clone, ref S[3684]));
_ = J.SetK(J.Get(sc_577, N.extra, ref S[3688]), J.Get(self, N.k, ref S[3687]), 0d);
_ = J.Set(self, N.k, ref S[3690], (1d - J.N(J.Get(self, N.k, ref S[3689]))));
_ = M_audio.sfx_20((Val)("jump"), 1d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3691]), (Val)("leap"))) { double u_580 = Lib.Min(1d, J.Set(self, N.phT, ref S[3693], (J.Gn(self, N.phT, ref S[3692]) + (J.N(dt_574) / 0.9d))));
Val to_581 = J.M(self, N.panPos, ref S[3694], J.Get(self, N.k, ref S[3695]));
_ = J.M(p_579, N.lerpVectors, ref S[3696], J.Get(self, N.from, ref S[3697]), to_581, u_580);
_ = J.Set(p_579, N.y, ref S[3699], (J.Yn(p_579, ref S[3698]) + (Lib.Sin((u_580 * Math.PI)) * 6d)));
if ((u_580 >= 1d)) { Val other_582 = J.M(T_578, N.weight, ref S[3700], sc_577, (1d - J.N(J.Get(self, N.k, ref S[3701]))));
Val here_583 = J.Add(J.M(T_578, N.weight, ref S[3702], sc_577, J.Get(self, N.k, ref S[3703])), (Val)(4d));
if (((J.N(other_582) - J.N(here_583)) >= 0.5d)) { _ = J.Set(self, N.phase, ref S[3704], "fall");
_ = J.Set(self, N.phT, ref S[3705], 0d);
_ = J.Set(self, N.from, ref S[3707], J.M(p_579, N.clone, ref S[3706]));
Val f_584 = J.M(J.M(J.Get(sc_577, N.pivot, ref S[3708]), N.clone, ref S[3709]), N.addScaledVector, ref S[3710], J.Get(sc_577, N.side, ref S[3711]), 4.5d);
_ = J.Set(f_584, N.y, ref S[3715], M_world.groundAt_144(J.Xn(f_584, ref S[3712]), J.Zn(f_584, ref S[3713]), J.Yn(f_584, ref S[3714])));
_ = J.Set(self, N.fallTo, ref S[3716], f_584);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(G_575, N.shake, ref S[3717], 0.3d);
_ = J.M(J.Get(G_575, N.ui, ref S[3718]), N.banner, ref S[3719], "the scale holds", "It bounces off!", "Strike while it is on its back");
} else { _ = J.SetK(J.Get(sc_577, N.extra, ref S[3722]), J.Get(self, N.k, ref S[3721]), 4d);
_ = J.Set(sc_577, N.snapT, ref S[3723], 0.4d);
_ = J.Set(self, N.phase, ref S[3724], "sit");
_ = J.Set(self, N.phT, ref S[3725], 3.5d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(G_575, N.shake, ref S[3726], 0.4d);
_ = M_input.rumble_8(0.5d, 0.5d, 200d);
_ = J.M(self, N.ringOut, ref S[3727], J.M(J.M(v3_30, N.set, ref S[3728], J.X(J.Get(sc_577, N.pivot, ref S[3729]), ref S[3730]), M_world.groundAt_144(J.Xn(J.Get(sc_577, N.pivot, ref S[3731]), ref S[3732]), J.Zn(J.Get(sc_577, N.pivot, ref S[3733]), ref S[3734]), J.Yn(J.Get(sc_577, N.pivot, ref S[3735]), ref S[3736])), J.Z(J.Get(sc_577, N.pivot, ref S[3737]), ref S[3738])), N.clone, ref S[3739]), 15253600d, 9d);
if (J.Eq(J.Get(pl_576, N.standingOn, ref S[3740]), J.Get(J.At(J.Get(sc_577, N.pans, ref S[3741]), (1d - J.N(J.Get(self, N.k, ref S[3742])))), N.plat, ref S[3743]))) { _ = J.M(T_578, N.fling, ref S[3744], sc_577, 1d);
}
_ = J.M(G_575, N.hintOnce, ref S[3745], "toad-slam", "Its leap sinks the pan it lands on. Weigh down the pan it sits on first.", 8d);
}
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3746]), (Val)("fall"))) { double u_585 = Lib.Min(1d, J.Set(self, N.phT, ref S[3748], (J.Gn(self, N.phT, ref S[3747]) + (J.N(dt_574) / 0.7d))));
_ = J.M(p_579, N.lerpVectors, ref S[3749], J.Get(self, N.from, ref S[3750]), J.Get(self, N.fallTo, ref S[3751]), u_585);
_ = J.Set(p_579, N.y, ref S[3753], (J.Yn(p_579, ref S[3752]) + (Lib.Sin((u_585 * Math.PI)) * 3d)));
_ = J.Set(self, N.flip, ref S[3754], u_585);
if ((u_585 >= 1d)) { _ = J.Set(self, N.phase, ref S[3755], "lie");
_ = J.Set(self, N.lie, ref S[3756], 5d);
_ = J.Set(self, N.took, ref S[3757], 0d);
_ = J.M(G_575, N.shake, ref S[3758], 0.5d);
_ = J.M(self, N.ringOut, ref S[3759], J.M(p_579, N.clone, ref S[3760]), 15253600d, 8d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3761]), (Val)("lie"))) { _ = J.Set(self, N.flip, ref S[3762], 1d);
if ((J.Set(self, N.lie, ref S[3766], (J.Gn(self, N.lie, ref S[3765]) - J.N(dt_574))) <= 0d)) { _ = J.Set(sc_577, N.water, ref S[3767], J.A(0d, 0d));
_ = J.Set(sc_577, N.stone, ref S[3768], J.A(0d, 0d));
{ Arr t189 = J.It(J.Get(sc_577, N.pans, ref S[3769])); for (int it189 = 0; it189 < t189.n; it189++) { Val pn_586 = t189.a[it189];
{ _ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(pn_586, N.g, ref S[3770]), N.position, ref S[3771]), N.clone, ref S[3772]), N.setY, ref S[3773], (J.Yn(J.Get(J.Get(pn_586, N.g, ref S[3774]), N.position, ref S[3775]), ref S[3776]) + 0.6d)), J.O(L0, 24d, 13154448d, 5d, 0.5d, 0.4d));
} } }
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.Set(self, N.phase, ref S[3777], "leap");
_ = J.Set(self, N.phT, ref S[3778], 0d);
_ = J.Set(self, N.from, ref S[3780], J.M(p_579, N.clone, ref S[3779]));
_ = J.Set(self, N.k, ref S[3783], ((J.N(J.Get(sc_577, N.s, ref S[3782])) > 0d) ? 0d : 1d));
_ = J.Set(self, N.flip, ref S[3784], 0d);
}
}



_ = J.Set(J.Tmp(out Val t190, J.Get(J.Get(self, N.body, ref S[3785]), N.rotation, ref S[3786])), N.z, ref S[3793], (J.Zn(t190, ref S[3787]) + ((((J.Gn(self, N.flip, ref S[3789]) > 0.5d) ? Math.PI : 0d) - J.Zn(J.Get(J.Get(self, N.body, ref S[3790]), N.rotation, ref S[3791]), ref S[3792])) * Lib.Min(1d, (J.N(dt_574) * 8d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[3798]), N.position, ref S[3799]), N.y, ref S[3800], ((J.Gn(self, N.flip, ref S[3797]) > 0.5d) ? 2.4d : 0d));
_ = J.M(J.Get(J.Get(self, N.bellyM, ref S[3801]), N.emissive, ref S[3802]), N.setHex, ref S[3803], ((J.Gn(self, N.hitT, ref S[3805]) > 0d) ? 16765562d : (J.T(J.Get(self, N.open, ref S[3806])) ? 5917216d : 0d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3807]), N.scale, ref S[3808]), N.setScalar, ref S[3809], (J.T(J.Get(self, N.open, ref S[3810])) ? 5d : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3811]), N.position, ref S[3812]), N.copy, ref S[3813], p_579);
if ((J.Eq(J.Get(self, N.phase, ref S[3814]), (Val)("lie")) || J.Eq(J.Get(self, N.phase, ref S[3815]), (Val)("sit")))) { _ = J.M(self, N.touch, ref S[3816], 2.2d, 2.6d);
}
return default(Val);
}
public static Val Toad_52_fireAt(Val self, Val pos_587, Val r_588) { if ((!J.T(J.Get(self, N.awake, ref S[3817])) || (J.N(J.M(pos_587, N.distanceTo, ref S[3820], J.M(self, N.hitSphere, ref S[3821]))) > J.N(J.Add((Val)(2.8d), r_588))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3822]))) { _ = J.M(self, N.hurt, ref S[3823], 1d, pos_587);
} else { _ = J.M(self, N.clang, ref S[3824], pos_587);
}
return (Val)(true);
}
public static Val Toad_52_waterAt(Val self, Val pos_589, Val r_590) { if ((!J.T(J.Get(self, N.awake, ref S[3825])) || (J.N(J.M(pos_589, N.distanceTo, ref S[3828], J.M(self, N.hitSphere, ref S[3829]))) > J.N(J.Add((Val)(2.8d), r_590))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3830]))) { _ = J.M(self, N.hurt, ref S[3831], 1d, pos_589);
} else { _ = J.M(self, N.clang, ref S[3832], pos_589);
}
return (Val)(true);
}
public static Val Toad_52_gust(Val self, Val pl_591, Val f_592) { if ((!J.T(J.Get(self, N.awake, ref S[3833])) || !J.T(J.Get(self, N.open, ref S[3834])))) { return default(Val);
}
double dx_593 = (J.Xn(J.Get(self, N.pos, ref S[3835]), ref S[3836]) - J.Xn(J.Get(pl_591, N.pos, ref S[3837]), ref S[3838]));
double dz_594 = (J.Zn(J.Get(self, N.pos, ref S[3839]), ref S[3840]) - J.Zn(J.Get(pl_591, N.pos, ref S[3841]), ref S[3842]));
double d_595 = (J.T(out double t192, Lib.Hypot(dx_593, dz_594)) ? t192 : 1d);
if (((d_595 < 11d) && ((((dx_593 * J.Xn(f_592, ref S[3845])) + (dz_594 * J.Zn(f_592, ref S[3846]))) / d_595) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3847], 1d, J.M(J.M(self, N.hitSphere, ref S[3848]), N.clone, ref S[3849]));
}
return default(Val);
}
public static Val Toad_52_pound(Val self, Val p_596) { if (((J.T(J.Get(self, N.awake, ref S[3850])) && J.T(J.Get(self, N.open, ref S[3851]))) && (Lib.Hypot((J.Xn(p_596, ref S[3858]) - J.Xn(J.Get(self, N.pos, ref S[3859]), ref S[3860])), (J.Zn(p_596, ref S[3861]) - J.Zn(J.Get(self, N.pos, ref S[3862]), ref S[3863]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[3864], 2d, J.M(J.M(self, N.hitSphere, ref S[3865]), N.clone, ref S[3866]));
}
return default(Val);
}
public static Val Toad_52_solidHit(Val self, Val pos_597) { return (J.T(out Val t193, J.Get(self, N.awake, ref S[3867])) ? (Val)((J.N(J.M(pos_597, N.distanceTo, ref S[3870], J.M(self, N.hitSphere, ref S[3871]))) < 2d)) : t193);
}
public static Val Toad_52_targets(Val self, Val consider_598) { if ((J.T(J.Get(self, N.awake, ref S[3872])) && J.T(J.Get(self, N.open, ref S[3873])))) { _ = J.C(consider_598, J.M(J.M(self, N.hitSphere, ref S[3874]), N.clone, ref S[3875]), 0.5d);
}
return default(Val);
}
public static Val Rumbleback_53_ctor(Val self, Val G_599) { _ = Guardian_35_ctor(self, G_599, "roll", "the Rumbleback", "roll", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3876], "heart22");
_ = J.Set(self, N.intro, ref S[3877], "It rolls like the boulders do");
_ = J.Set(self, N.hint, ref S[3878], "Its shell turns every blow. Stop it as it rolls: mud or a Terra pillar in its way, and it tumbles onto its back.");
_ = J.Set(self, N.home, ref S[3879], M_world.P_147((Val)("roll"), (-22d), 22d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[3880]), N.copy, ref S[3881], J.Get(self, N.home, ref S[3882]));
_ = J.Set(self, N.phase, ref S[3883], "watch");
_ = J.Set(self, N.phT, ref S[3884], 2.5d);
_ = J.Set(self, N.shotT, ref S[3885], 1.6d);
_ = J.Set(self, N.vel, ref S[3886], (Val)new Three.Vector3());
_ = J.Set(self, N.flip, ref S[3887], 0d);
_ = J.Set(self, N.daze, ref S[3888], 0d);
_ = J.Set(self, N.bellyM, ref S[3889], (Val)new Three.MeshLambertMaterial(J.O(L10, 14203024d, 0d)));
Val w_600 = J.Set(self, N.walk, ref S[3890], (Val)new Three.Group());
Val b_601 = J.Set(self, N.ball, ref S[3891], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[3892]), N.add, ref S[3893], w_600, b_601);
_ = J.Set(b_601, N.visible, ref S[3894], false);
_ = J.Set(J.Get(b_601, N.position, ref S[3896]), N.y, ref S[3897], 1.9d);
_ = J.M(M_beasts.BEASTS_24, N.rumbleback, ref S[3898], w_600, b_601, J.Get(self, N.bellyM, ref S[3899]));
_ = J.Set(self, N.glow, ref S[3900], M_fx.glowSprite_24((Val)(14196848d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3901]), N.position, ref S[3902]), N.set, ref S[3903], 0d, 1d, 0d);
_ = J.M(J.Get(self, N.obj, ref S[3904]), N.add, ref S[3905], J.Get(self, N.glow, ref S[3906]));
_ = J.M(self, N.sleepPose, ref S[3907]);
return default(Val);
}
public static Val Rumbleback_53_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[3908]), N.copy, ref S[3909], J.Get(self, N.home, ref S[3910]));
_ = J.Set(self, N.phase, ref S[3911], "watch");
_ = J.Set(self, N.phT, ref S[3912], 2.5d);
_ = J.Set(self, N.flip, ref S[3913], 0d);
_ = J.Set(self, N.daze, ref S[3914], 0d);
_ = J.M(J.Get(self, N.vel, ref S[3915]), N.set, ref S[3916], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.walk, ref S[3918]), N.visible, ref S[3919], true);
_ = J.Set(J.Get(self, N.ball, ref S[3921]), N.visible, ref S[3922], false);
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[3925]), N.rotation, ref S[3926]), N.z, ref S[3927], 0d);
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[3930]), N.position, ref S[3931]), N.y, ref S[3932], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3933]), N.position, ref S[3934]), N.copy, ref S[3935], J.Get(self, N.pos, ref S[3936]));
_ = J.Set(J.Get(self, N.obj, ref S[3939]), N.visible, ref S[3940], !J.T(J.Get(self, N.dead, ref S[3938])));
return default(Val);
}
public static Val Rumbleback_53_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[3941]), (Val)("dazed")));
}
public static Val Rumbleback_53_close(Val self) { _ = J.Set(self, N.daze, ref S[3943], Lib.Min(J.Gn(self, N.daze, ref S[3942]), 0.4d));
return default(Val);
}
public static Val Rumbleback_53_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3944], J.X(J.Get(self, N.pos, ref S[3945]), ref S[3946]), (J.Yn(J.Get(self, N.pos, ref S[3947]), ref S[3948]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[3949]), ref S[3950]));
}
public static Val Rumbleback_53_stopped(Val self, Val why_602) { Val G_603 = J.Get(self, N.G, ref S[3951]);
_ = J.Set(self, N.phase, ref S[3952], "dazed");
_ = J.Set(self, N.daze, ref S[3953], 5d);
_ = J.Set(self, N.took, ref S[3954], 0d);
_ = J.M(J.Get(self, N.vel, ref S[3955]), N.set, ref S[3956], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.ball, ref S[3958]), N.visible, ref S[3959], false);
_ = J.Set(J.Get(self, N.walk, ref S[3961]), N.visible, ref S[3962], true);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(G_603, N.shake, ref S[3963], 0.5d);
_ = M_input.rumble_8(0.7d, 0.6d, 250d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[3964]), N.clone, ref S[3965]), N.setY, ref S[3966], (J.Yn(J.Get(self, N.pos, ref S[3967]), ref S[3968]) + 1d)), J.O(L1, 40d, (J.Eq(why_602, (Val)("mud")) ? 6965808d : 11985770d), 7d, 0.7d, 0.5d, 3d));
_ = J.M(J.Get(G_603, N.ui, ref S[3969]), N.banner, ref S[3970], (J.Eq(why_602, (Val)("mud")) ? "stuck in the mud" : "it hits the pillar"), "It tumbles over!", "Strike while it is on its back");
return default(Val);
}
public static Val Rumbleback_53_update(Val self, Val dt_604) { if (!J.T(J.M(self, N.tick, ref S[3971], dt_604))) { return default(Val);
}
Val G_605 = J.Get(self, N.G, ref S[3972]);
Val pl_606 = J.Get(G_605, N.player, ref S[3973]);
Val p_607 = J.Get(self, N.pos, ref S[3974]);
Val R_608 = J.Get(G_605, N.roll, ref S[3975]);
Val toP_609 = J.M(v3_30, N.set, ref S[3976], (J.Xn(J.Get(pl_606, N.pos, ref S[3977]), ref S[3978]) - J.Xn(p_607, ref S[3979])), 0d, (J.Zn(J.Get(pl_606, N.pos, ref S[3980]), ref S[3981]) - J.Zn(p_607, ref S[3982])));
double dP_610 = (J.T(out double t202, J.N(J.M(toP_609, N.length, ref S[3983]))) ? t202 : 1d);
if (J.Eq(J.Get(self, N.phase, ref S[3984]), (Val)("watch"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[3989]), N.rotation, ref S[3990]), N.y, ref S[3991], Lib.Atan2(J.Xn(toP_609, ref S[3987]), J.Zn(toP_609, ref S[3988])));
if ((dP_610 > 6d)) { double nx_611 = (J.Xn(p_607, ref S[3992]) + (((J.Xn(toP_609, ref S[3993]) / dP_610) * 2.2d) * J.N(dt_604)));
double nz_612 = (J.Zn(p_607, ref S[3994]) + (((J.Zn(toP_609, ref S[3995]) / dP_610) * 2.2d) * J.N(dt_604)));
double gy_613 = M_world.groundAt_144(nx_611, nz_612, (J.Yn(p_607, ref S[3996]) + 2d));
if ((gy_613 > (J.Yn(p_607, ref S[3998]) - 2d))) { _ = J.Set(p_607, N.x, ref S[3999], nx_611);
_ = J.Set(p_607, N.z, ref S[4000], nz_612);
_ = J.Set(p_607, N.y, ref S[4001], gy_613);
}
}
if ((J.Set(self, N.shotT, ref S[4005], (J.Gn(self, N.shotT, ref S[4004]) - J.N(dt_604))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4006], 1.6d);
_ = J.M(self, N.shoot, ref S[4007], J.M(J.M(v3b_31, N.set, ref S[4008], J.X(p_607, ref S[4009]), (J.Yn(p_607, ref S[4010]) + 1.6d), J.Z(p_607, ref S[4011])), N.clone, ref S[4012]), (Val)new Three.Vector3(J.X(J.Get(pl_606, N.pos, ref S[4013]), ref S[4014]), (J.Yn(J.Get(pl_606, N.pos, ref S[4015]), ref S[4016]) + 1d), J.Z(J.Get(pl_606, N.pos, ref S[4017]), ref S[4018])), 10d, 12101768d, 0.4d);
}
if ((J.Set(self, N.phT, ref S[4022], (J.Gn(self, N.phT, ref S[4021]) - J.N(dt_604))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4023], "curl");
_ = J.Set(self, N.phT, ref S[4024], 0.7d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4025]), (Val)("curl"))) { _ = J.M(J.Get(J.Get(self, N.walk, ref S[4026]), N.scale, ref S[4027]), N.setScalar, ref S[4028], Lib.Max(0.6d, (J.Xn(J.Get(J.Get(self, N.walk, ref S[4029]), N.scale, ref S[4030]), ref S[4031]) - J.N(dt_604))));
if ((Lib.Random() < (J.N(dt_604) * 30d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4032], (J.Xn(p_607, ref S[4033]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_607, ref S[4034]) + 0.3d), (J.Zn(p_607, ref S[4035]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 12101768d, 0.5d, 0.4d));
}
if ((J.Set(self, N.phT, ref S[4039], (J.Gn(self, N.phT, ref S[4038]) - J.N(dt_604))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4040], "roll");
_ = J.Set(self, N.phT, ref S[4041], 3.2d);
_ = J.Set(J.Get(self, N.walk, ref S[4043]), N.visible, ref S[4044], false);
_ = J.M(J.Get(J.Get(self, N.walk, ref S[4045]), N.scale, ref S[4046]), N.setScalar, ref S[4047], 1d);
_ = J.Set(J.Get(self, N.ball, ref S[4049]), N.visible, ref S[4050], true);
_ = J.M(J.Get(self, N.vel, ref S[4051]), N.set, ref S[4052], ((J.Xn(toP_609, ref S[4053]) / dP_610) * 11d), 0d, ((J.Zn(toP_609, ref S[4054]) / dP_610) * 11d));
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_605, N.hintOnce, ref S[4055], "roll-guard", "It rolls at you like a boulder. What stops a boulder?", 8d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4056]), (Val)("roll"))) { double want_614 = Lib.Atan2(J.Xn(toP_609, ref S[4057]), J.Zn(toP_609, ref S[4058]));
double cur_615 = Lib.Atan2(J.Xn(J.Get(self, N.vel, ref S[4059]), ref S[4060]), J.Zn(J.Get(self, N.vel, ref S[4061]), ref S[4062]));
double dA_616 = (want_614 - cur_615);
_ = (dA_616 = Lib.Atan2(Lib.Sin(dA_616), Lib.Cos(dA_616)));
double a_617 = (cur_615 + Lib.Max(((-0.8d) * J.N(dt_604)), Lib.Min((0.8d * J.N(dt_604)), dA_616)));
_ = J.M(J.Get(self, N.vel, ref S[4063]), N.set, ref S[4064], (Lib.Sin(a_617) * 11d), 0d, (Lib.Cos(a_617) * 11d));
double nx_618 = (J.Xn(p_607, ref S[4065]) + (J.Xn(J.Get(self, N.vel, ref S[4066]), ref S[4067]) * J.N(dt_604)));
double nz_619 = (J.Zn(p_607, ref S[4068]) + (J.Zn(J.Get(self, N.vel, ref S[4069]), ref S[4070]) * J.N(dt_604)));
double gy_620 = M_world.groundAt_144(nx_618, nz_619, (J.Yn(p_607, ref S[4071]) + 2d));
if ((gy_620 < (J.Yn(p_607, ref S[4073]) - 3d))) { _ = J.M(J.Get(self, N.vel, ref S[4074]), N.multiplyScalar, ref S[4075], (-1d));
} else { _ = J.Set(p_607, N.x, ref S[4076], nx_618);
_ = J.Set(p_607, N.z, ref S[4077], nz_619);
_ = J.Set(p_607, N.y, ref S[4078], gy_620);
}
Val AX_621 = J.M(J.M(v3b_31, N.set, ref S[4079], J.Z(J.Get(self, N.vel, ref S[4080]), ref S[4081]), 0d, (-J.Xn(J.Get(self, N.vel, ref S[4082]), ref S[4083]))), N.normalize, ref S[4084]);
_ = J.M(J.Get(self, N.ball, ref S[4085]), N.rotateOnWorldAxis, ref S[4086], AX_621, ((11d * J.N(dt_604)) / 1.9d));
if (J.T((J.NN(out Val t206, R_608) ? J.M(t206, N.inMud, ref S[4087], p_607) : default(Val)))) { _ = J.M(self, N.stopped, ref S[4088], "mud");
return default(Val);
}
{ Arr t207 = J.It(J.Get(J.Get(G_605, N.spells, ref S[4089]), N.pillars, ref S[4090])); for (int it207 = 0; it207 < t207.n; it207++) { Val q_622 = t207.a[it207];
{ if ((((J.Gn(q_622, N.life, ref S[4092]) > 0d) && (J.N(J.Get(q_622, N.top, ref S[4095])) > (J.Yn(p_607, ref S[4096]) + 0.5d))) && (Lib.Hypot((J.Xn(q_622, ref S[4102]) - J.Xn(p_607, ref S[4103])), (J.Zn(q_622, ref S[4104]) - J.Zn(p_607, ref S[4105]))) < (J.Gn(q_622, N.r, ref S[4106]) + 1.9d)))) { _ = J.M(self, N.stopped, ref S[4107], "pillar");
return default(Val);
}
} } }
if ((Lib.Random() < (J.N(dt_604) * 20d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4108], J.X(p_607, ref S[4109]), (J.Yn(p_607, ref S[4110]) + 0.2d), J.Z(p_607, ref S[4111])), J.O(L5, ((-J.Xn(J.Get(self, N.vel, ref S[4112]), ref S[4113])) * 0.1d), 1.5d, ((-J.Zn(J.Get(self, N.vel, ref S[4114]), ref S[4115])) * 0.1d)), J.O(L6, 11049080d, 0.5d, 0.35d));
}
if ((J.Set(self, N.phT, ref S[4119], (J.Gn(self, N.phT, ref S[4118]) - J.N(dt_604))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4120], "watch");
_ = J.Set(self, N.phT, ref S[4121], 2.2d);
_ = J.Set(J.Get(self, N.ball, ref S[4123]), N.visible, ref S[4124], false);
_ = J.Set(J.Get(self, N.walk, ref S[4126]), N.visible, ref S[4127], true);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4128]), (Val)("dazed"))) { if ((J.Set(self, N.daze, ref S[4132], (J.Gn(self, N.daze, ref S[4131]) - J.N(dt_604))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4133], "watch");
_ = J.Set(self, N.phT, ref S[4134], 2.5d);
_ = J.M(self, N.ringOut, ref S[4135], J.M(p_607, N.clone, ref S[4136]), 14196848d, 9d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
}
}



_ = J.Set(self, N.flip, ref S[4140], (J.Gn(self, N.flip, ref S[4137]) + (((J.Eq(J.Get(self, N.phase, ref S[4138]), (Val)("dazed")) ? 1d : 0d) - J.Gn(self, N.flip, ref S[4139])) * Lib.Min(1d, (J.N(dt_604) * 8d)))));
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[4144]), N.rotation, ref S[4145]), N.z, ref S[4146], (J.Gn(self, N.flip, ref S[4143]) * Math.PI));
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[4150]), N.position, ref S[4151]), N.y, ref S[4152], (J.Gn(self, N.flip, ref S[4149]) * 1.9d));
_ = J.M(J.Get(J.Get(self, N.bellyM, ref S[4153]), N.emissive, ref S[4154]), N.setHex, ref S[4155], ((J.Gn(self, N.hitT, ref S[4157]) > 0d) ? 16765562d : (J.T(J.Get(self, N.open, ref S[4158])) ? 5917216d : 0d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4159]), N.scale, ref S[4160]), N.setScalar, ref S[4161], (J.T(J.Get(self, N.open, ref S[4162])) ? 5d : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4163]), N.position, ref S[4164]), N.copy, ref S[4165], p_607);
if (J.Eq(J.Get(self, N.phase, ref S[4166]), (Val)("roll"))) { _ = J.M(self, N.touch, ref S[4167], 2.3d, 3.6d);
} else if (!J.Eq(J.Get(self, N.phase, ref S[4168]), (Val)("dazed"))) { _ = J.M(self, N.touch, ref S[4169], 2d, 2.4d);
}

return default(Val);
}
public static Val Rumbleback_53_fireAt(Val self, Val pos_623, Val r_624) { if ((!J.T(J.Get(self, N.awake, ref S[4170])) || (J.N(J.M(pos_623, N.distanceTo, ref S[4173], J.M(self, N.hitSphere, ref S[4174]))) > J.N(J.Add((Val)(2.8d), r_624))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[4175]))) { _ = J.M(self, N.hurt, ref S[4176], 1d, pos_623);
} else { _ = J.M(self, N.clang, ref S[4177], pos_623);
}
return (Val)(true);
}
public static Val Rumbleback_53_waterAt(Val self, Val pos_625, Val r_626) { if ((!J.T(J.Get(self, N.awake, ref S[4178])) || (J.N(J.M(pos_625, N.distanceTo, ref S[4181], J.M(self, N.hitSphere, ref S[4182]))) > J.N(J.Add((Val)(2.8d), r_626))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[4183]))) { _ = J.M(self, N.hurt, ref S[4184], 1d, pos_625);
} else { _ = J.M(self, N.clang, ref S[4185], pos_625);
if (J.NN(out Val t212, J.Get(J.Get(self, N.G, ref S[4186]), N.roll, ref S[4187]))) { _ = J.M(t212, N.mud, ref S[4188], (J.Xn(J.Get(self, N.pos, ref S[4189]), ref S[4190]) + (J.Xn(J.Get(self, N.vel, ref S[4191]), ref S[4192]) * 0.15d)), (J.Zn(J.Get(self, N.pos, ref S[4193]), ref S[4194]) + (J.Zn(J.Get(self, N.vel, ref S[4195]), ref S[4196]) * 0.15d))); }
}
return (Val)(true);
}
public static Val Rumbleback_53_gust(Val self, Val pl_627, Val f_628) { if ((!J.T(J.Get(self, N.awake, ref S[4197])) || !J.T(J.Get(self, N.open, ref S[4198])))) { return default(Val);
}
double dx_629 = (J.Xn(J.Get(self, N.pos, ref S[4199]), ref S[4200]) - J.Xn(J.Get(pl_627, N.pos, ref S[4201]), ref S[4202]));
double dz_630 = (J.Zn(J.Get(self, N.pos, ref S[4203]), ref S[4204]) - J.Zn(J.Get(pl_627, N.pos, ref S[4205]), ref S[4206]));
double d_631 = (J.T(out double t213, Lib.Hypot(dx_629, dz_630)) ? t213 : 1d);
if (((d_631 < 11d) && ((((dx_629 * J.Xn(f_628, ref S[4209])) + (dz_630 * J.Zn(f_628, ref S[4210]))) / d_631) > 0.6d))) { _ = J.M(self, N.hurt, ref S[4211], 1d, J.M(J.M(self, N.hitSphere, ref S[4212]), N.clone, ref S[4213]));
}
return default(Val);
}
public static Val Rumbleback_53_pound(Val self, Val p_632) { if (((J.T(J.Get(self, N.awake, ref S[4214])) && J.T(J.Get(self, N.open, ref S[4215]))) && (Lib.Hypot((J.Xn(p_632, ref S[4222]) - J.Xn(J.Get(self, N.pos, ref S[4223]), ref S[4224])), (J.Zn(p_632, ref S[4225]) - J.Zn(J.Get(self, N.pos, ref S[4226]), ref S[4227]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[4228], 2d, J.M(J.M(self, N.hitSphere, ref S[4229]), N.clone, ref S[4230]));
}
return default(Val);
}
public static Val Rumbleback_53_solidHit(Val self, Val pos_633) { return (J.T(out Val t214, J.Get(self, N.awake, ref S[4231])) ? (Val)((J.N(J.M(pos_633, N.distanceTo, ref S[4234], J.M(self, N.hitSphere, ref S[4235]))) < 2.2d)) : t214);
}
public static Val Rumbleback_53_targets(Val self, Val consider_634) { if (!J.T(J.Get(self, N.awake, ref S[4236]))) { return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[4237]))) { _ = J.C(consider_634, J.M(J.M(self, N.hitSphere, ref S[4238]), N.clone, ref S[4239]), 0.5d);
} else if ((J.Eq(J.Get(self, N.phase, ref S[4240]), (Val)("roll")) && J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[4241]), N.spells, ref S[4242]), N.kind, ref S[4243]), (Val)("terra")))) { _ = J.C(consider_634, J.M(J.M(J.Get(self, N.pos, ref S[4244]), N.clone, ref S[4245]), N.addScaledVector, ref S[4246], J.Get(self, N.vel, ref S[4247]), 0.45d), 0.5d);
} else if (J.Eq(J.Get(self, N.phase, ref S[4248]), (Val)("roll"))) { _ = J.C(consider_634, J.M(J.M(self, N.hitSphere, ref S[4249]), N.clone, ref S[4250]), 0.3d);
}


return default(Val);
}
public static Val Ringhorn_54_ctor(Val self, Val G_635) { _ = Guardian_35_ctor(self, G_635, "ring", "the Ringhorn", "ring", 6d, 2d);
_ = J.Set(self, N.heartKey, ref S[4251], "heart23");
_ = J.Set(self, N.intro, ref S[4252], "Its antlers turn every blow from the front");
_ = J.Set(self, N.hint, ref S[4253], "Blows from the front glance off its antlers. Send a spell in at one of the eye rings round its home: it comes out of the twin, behind the Ringhorn. Or get behind it while it rests after a charge.");
_ = J.Set(self, N.home, ref S[4254], M_world.P_147((Val)("ring"), (-20d), (-18d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[4255]), N.copy, ref S[4256], J.Get(self, N.home, ref S[4257]));
_ = J.Set(self, N.yaw, ref S[4258], 0d);
_ = J.Set(self, N.phase, ref S[4259], "watch");
_ = J.Set(self, N.phT, ref S[4260], 3d);
_ = J.Set(self, N.shotT, ref S[4261], 1.5d);
_ = J.Set(self, N.vel, ref S[4262], (Val)new Three.Vector3());
_ = J.Set(self, N.head, ref S[4263], 0d);
Val add_636(Val par_639, Val geo_640, Val mat_641, double x_642, double y_643, double z_644) { Val m_645 = (Val)new Three.Mesh(geo_640, mat_641);
_ = J.M(J.Get(m_645, N.position, ref S[4264]), N.set, ref S[4265], x_642, y_643, z_644);
_ = J.Set(m_645, N.castShadow, ref S[4266], true);
_ = J.M(par_639, N.add, ref S[4267], m_645);
return m_645;
}
Val g_637 = J.Get(self, N.obj, ref S[4268]);
Val nk_638 = J.Set(self, N.neck, ref S[4269], (Val)new Three.Group());
_ = J.M(J.Get(nk_638, N.position, ref S[4270]), N.set, ref S[4271], 0d, 2.8d, 1.5d);
_ = J.M(g_637, N.add, ref S[4272], nk_638);
_ = J.M(M_beasts.BEASTS_24, N.ringhorn, ref S[4273], g_637, nk_638);
_ = J.Set(self, N.film, ref S[4274], (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.35d, 24d), (Val)new Three.MeshBasicMaterial(J.O(L21, 12101887d, true, 0.35d, false, Three.DoubleSide))));
_ = J.M(J.Get(J.Get(self, N.film, ref S[4275]), N.position, ref S[4276]), N.set, ref S[4277], 0d, 3d, 0.5d);
_ = J.M(nk_638, N.add, ref S[4278], J.Get(self, N.film, ref S[4279]));
_ = J.Set(self, N.backM, ref S[4280], (Val)new Three.MeshBasicMaterial(J.O(L2, 3814480d)));
_ = J.Set(J.Get(add_636(g_637, (Val)new Three.CircleGeometry(0.55d, 12d), J.Get(self, N.backM, ref S[4283]), 0d, 3.4d, (-0.9d)), N.rotation, ref S[4284]), N.x, ref S[4285], (((-Math.PI) / 2d) - 0.06d));
_ = J.Set(self, N.glow, ref S[4286], M_fx.glowSprite_24((Val)(12101887d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4287]), N.position, ref S[4288]), N.set, ref S[4289], 0d, 3.2d, (-0.9d));
_ = J.M(g_637, N.add, ref S[4290], J.Get(self, N.glow, ref S[4291]));
_ = J.M(self, N.sleepPose, ref S[4292]);
return default(Val);
}
public static Val Ringhorn_54_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4293]), N.copy, ref S[4294], J.Get(self, N.home, ref S[4295]));
_ = J.Set(self, N.yaw, ref S[4296], 0d);
_ = J.Set(self, N.phase, ref S[4297], "watch");
_ = J.Set(self, N.phT, ref S[4298], 3d);
_ = J.M(J.Get(self, N.vel, ref S[4299]), N.set, ref S[4300], 0d, 0d, 0d);
_ = J.Set(self, N.head, ref S[4301], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4302]), N.position, ref S[4303]), N.copy, ref S[4304], J.Get(self, N.pos, ref S[4305]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4308]), N.rotation, ref S[4309]), N.y, ref S[4310], 0d);
_ = J.Set(J.Get(J.Get(self, N.neck, ref S[4313]), N.rotation, ref S[4314]), N.x, ref S[4315], 0.35d);
_ = J.Set(J.Get(self, N.obj, ref S[4318]), N.visible, ref S[4319], !J.T(J.Get(self, N.dead, ref S[4317])));
return default(Val);
}
public static Val Ringhorn_54_facing(Val self) { return J.M(v3b_31, N.set, ref S[4320], Lib.Sin(J.Gn(self, N.yaw, ref S[4321])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[4322])));
}
public static Val Ringhorn_54_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4323], J.X(J.Get(self, N.pos, ref S[4324]), ref S[4325]), (J.Yn(J.Get(self, N.pos, ref S[4326]), ref S[4327]) + 2.4d), J.Z(J.Get(self, N.pos, ref S[4328]), ref S[4329]));
}
public static Val Ringhorn_54_backPoint(Val self) { Val f_646 = J.M(self, N.facing, ref S[4330]);
return (Val)new Three.Vector3((J.Xn(J.Get(self, N.pos, ref S[4331]), ref S[4332]) - (J.Xn(f_646, ref S[4333]) * 1.7d)), (J.Yn(J.Get(self, N.pos, ref S[4334]), ref S[4335]) + 2.4d), (J.Zn(J.Get(self, N.pos, ref S[4336]), ref S[4337]) - (J.Zn(f_646, ref S[4338]) * 1.7d)));
}
public static Val Ringhorn_54_behind(Val self, Val p_647) { double dx_648 = (J.Xn(p_647, ref S[4339]) - J.Xn(J.Get(self, N.pos, ref S[4340]), ref S[4341]));
double dz_649 = (J.Zn(p_647, ref S[4342]) - J.Zn(J.Get(self, N.pos, ref S[4343]), ref S[4344]));
double d_650 = (J.T(out double t219, Lib.Hypot(dx_648, dz_649)) ? t219 : 1d);
return (Val)(((((dx_648 * Lib.Sin(J.Gn(self, N.yaw, ref S[4347]))) + (dz_649 * Lib.Cos(J.Gn(self, N.yaw, ref S[4348])))) / d_650) < (-0.25d)));
}
public static Val Ringhorn_54_close(Val self) { if (J.Eq(J.Get(self, N.phase, ref S[4349]), (Val)("recover"))) { _ = J.Set(self, N.phT, ref S[4351], Lib.Min(J.Gn(self, N.phT, ref S[4350]), 0.5d));
}
return default(Val);
}
public static Val Ringhorn_54_blow(Val self, Val p_651, Val p218_1) { Val n_652 = J.Def(p218_1) ? p218_1 : (Val)(1d);
if (J.T(J.M(self, N.behind, ref S[4352], p_651))) { _ = J.M(self, N.hurt, ref S[4353], n_652, J.M(p_651, N.clone, ref S[4354]));
} else { _ = J.M(self, N.clang, ref S[4355], J.M(p_651, N.clone, ref S[4356]));
_ = J.Set(J.Get(J.Get(self, N.film, ref S[4359]), N.material, ref S[4360]), N.opacity, ref S[4361], 0.95d);
}
return default(Val);
}
public static Val Ringhorn_54_update(Val self, Val dt_653) { Val p_656 = default(Val);
double want_659 = default(double);
if (!J.T(J.M(self, N.tick, ref S[4362], dt_653))) { return default(Val);
}
Val G_654 = J.Get(self, N.G, ref S[4363]);
Val pl_655 = J.Get(G_654, N.player, ref S[4364]);
p_656 = J.Get(self, N.pos, ref S[4365]);
Val toP_657 = J.M(v3_30, N.set, ref S[4366], (J.Xn(J.Get(pl_655, N.pos, ref S[4367]), ref S[4368]) - J.Xn(p_656, ref S[4369])), 0d, (J.Zn(J.Get(pl_655, N.pos, ref S[4370]), ref S[4371]) - J.Zn(p_656, ref S[4372])));
double dP_658 = (J.T(out double t221, J.N(J.M(toP_657, N.length, ref S[4373]))) ? t221 : 1d);
want_659 = Lib.Atan2(J.Xn(toP_657, ref S[4374]), J.Zn(toP_657, ref S[4375]));
Val turn_660(double rate_663) { double d_664 = (want_659 - J.Gn(self, N.yaw, ref S[4376]));
_ = (d_664 = Lib.Atan2(Lib.Sin(d_664), Lib.Cos(d_664)));
_ = J.Set(self, N.yaw, ref S[4378], (J.Gn(self, N.yaw, ref S[4377]) + Lib.Max(((-rate_663) * J.N(dt_653)), Lib.Min((rate_663 * J.N(dt_653)), d_664))));
return default(Val);
}
Val walk_661(Val to_665, double sp_666) { double dx_667 = (J.Xn(to_665, ref S[4379]) - J.Xn(p_656, ref S[4380]));
double dz_668 = (J.Zn(to_665, ref S[4381]) - J.Zn(p_656, ref S[4382]));
double d_669 = Lib.Hypot(dx_667, dz_668);
if ((d_669 < 0.5d)) { return default(Val);
}
double nx_670 = (J.Xn(p_656, ref S[4383]) + (((dx_667 / d_669) * sp_666) * J.N(dt_653)));
double nz_671 = (J.Zn(p_656, ref S[4384]) + (((dz_668 / d_669) * sp_666) * J.N(dt_653)));
double gy_672 = M_world.groundAt_144(nx_670, nz_671, (J.Yn(p_656, ref S[4385]) + 2d));
if ((gy_672 > (J.Yn(p_656, ref S[4387]) - 2d))) { _ = J.Set(p_656, N.x, ref S[4388], nx_670);
_ = J.Set(p_656, N.z, ref S[4389], nz_671);
_ = J.Set(p_656, N.y, ref S[4390], gy_672);
}
return default(Val);
}
double away_662 = Lib.Hypot((J.Xn(p_656, ref S[4391]) - J.Xn(J.Get(self, N.home, ref S[4392]), ref S[4393])), (J.Zn(p_656, ref S[4394]) - J.Zn(J.Get(self, N.home, ref S[4395]), ref S[4396])));
if (J.Eq(J.Get(self, N.phase, ref S[4397]), (Val)("watch"))) { if ((away_662 > 2d)) { _ = walk_661(J.Get(self, N.home, ref S[4398]), 4.5d);
_ = J.Set(self, N.yaw, ref S[4414], (J.Gn(self, N.yaw, ref S[4399]) + (Lib.Atan2(Lib.Sin((Lib.Atan2((J.Xn(J.Get(self, N.home, ref S[4400]), ref S[4401]) - J.Xn(p_656, ref S[4402])), (J.Zn(J.Get(self, N.home, ref S[4403]), ref S[4404]) - J.Zn(p_656, ref S[4405]))) - J.Gn(self, N.yaw, ref S[4406]))), Lib.Cos((Lib.Atan2((J.Xn(J.Get(self, N.home, ref S[4407]), ref S[4408]) - J.Xn(p_656, ref S[4409])), (J.Zn(J.Get(self, N.home, ref S[4410]), ref S[4411]) - J.Zn(p_656, ref S[4412]))) - J.Gn(self, N.yaw, ref S[4413])))) * Lib.Min(1d, (J.N(dt_653) * 5d)))));
} else { _ = turn_660(2.4d);
}
_ = J.Set(self, N.head, ref S[4417], J.Add(J.Get(self, N.head, ref S[4415]), (Val)(((0d - J.N(J.Get(self, N.head, ref S[4416]))) * Lib.Min(1d, (J.N(dt_653) * 4d))))));
if ((J.Set(self, N.shotT, ref S[4421], (J.Gn(self, N.shotT, ref S[4420]) - J.N(dt_653))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4422], 1.7d);
Val f_673 = J.M(self, N.facing, ref S[4423]);
_ = J.M(self, N.shoot, ref S[4424], (Val)new Three.Vector3((J.Xn(p_656, ref S[4425]) + (J.Xn(f_673, ref S[4426]) * 2.2d)), (J.Yn(p_656, ref S[4427]) + 5.8d), (J.Zn(p_656, ref S[4428]) + (J.Zn(f_673, ref S[4429]) * 2.2d))), (Val)new Three.Vector3(J.X(J.Get(pl_655, N.pos, ref S[4430]), ref S[4431]), (J.Yn(J.Get(pl_655, N.pos, ref S[4432]), ref S[4433]) + 1d), J.Z(J.Get(pl_655, N.pos, ref S[4434]), ref S[4435])), 12d, 12101887d, 0.25d);
}
if (((J.Set(self, N.phT, ref S[4439], (J.Gn(self, N.phT, ref S[4438]) - J.N(dt_653))) <= 0d) && (away_662 < 2.5d))) { _ = J.Set(self, N.phase, ref S[4440], "lower");
_ = J.Set(self, N.phT, ref S[4441], 0.7d);
_ = M_audio.sfx_20((Val)("horn"), 1d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4442]), (Val)("lower"))) { _ = turn_660(3d);
_ = J.Set(self, N.head, ref S[4444], Lib.Min(1d, J.N(J.Add(J.Get(self, N.head, ref S[4443]), (Val)((J.N(dt_653) * 2d))))));
if ((J.Set(self, N.phT, ref S[4448], (J.Gn(self, N.phT, ref S[4447]) - J.N(dt_653))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4449], "charge");
_ = J.Set(self, N.phT, ref S[4450], 1.1d);
_ = J.M(J.Get(self, N.vel, ref S[4451]), N.set, ref S[4452], ((J.Xn(toP_657, ref S[4453]) / dP_658) * 15d), 0d, ((J.Zn(toP_657, ref S[4454]) / dP_658) * 15d));
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_654, N.shake, ref S[4455], 0.3d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4456]), (Val)("charge"))) { double nx_674 = (J.Xn(p_656, ref S[4457]) + (J.Xn(J.Get(self, N.vel, ref S[4458]), ref S[4459]) * J.N(dt_653)));
double nz_675 = (J.Zn(p_656, ref S[4460]) + (J.Zn(J.Get(self, N.vel, ref S[4461]), ref S[4462]) * J.N(dt_653)));
double gy_676 = M_world.groundAt_144(nx_674, nz_675, (J.Yn(p_656, ref S[4463]) + 2d));
if (((gy_676 < (J.Yn(p_656, ref S[4465]) - 2.5d)) || (Lib.Hypot((nx_674 - J.Xn(J.Get(self, N.home, ref S[4470]), ref S[4471])), (nz_675 - J.Zn(J.Get(self, N.home, ref S[4472]), ref S[4473]))) > 12d))) { _ = J.Set(self, N.phT, ref S[4474], 0d);
} else { _ = J.Set(p_656, N.x, ref S[4475], nx_674);
_ = J.Set(p_656, N.z, ref S[4476], nz_675);
_ = J.Set(p_656, N.y, ref S[4477], gy_676);
}
if ((Lib.Random() < (J.N(dt_653) * 25d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4478], J.X(p_656, ref S[4479]), (J.Yn(p_656, ref S[4480]) + 0.2d), J.Z(p_656, ref S[4481])), J.O(L5, ((-J.Xn(J.Get(self, N.vel, ref S[4482]), ref S[4483])) * 0.1d), 1.5d, ((-J.Zn(J.Get(self, N.vel, ref S[4484]), ref S[4485])) * 0.1d)), J.O(L6, 11050176d, 0.5d, 0.4d));
}
if ((J.Set(self, N.phT, ref S[4489], (J.Gn(self, N.phT, ref S[4488]) - J.N(dt_653))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4490], "recover");
_ = J.Set(self, N.phT, ref S[4491], 2.8d);
_ = J.Set(self, N.took, ref S[4492], 0d);
_ = J.M(self, N.ringOut, ref S[4493], J.M(p_656, N.clone, ref S[4494]), 12101887d, 9d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(G_654, N.hintOnce, ref S[4495], "ring-guard-back", "It is out of breath. Quick, get behind it!", 6d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4496]), (Val)("recover"))) { _ = turn_660(0.45d);
_ = walk_661(J.Get(self, N.home, ref S[4497]), 1.5d);
_ = J.Set(self, N.head, ref S[4500], J.Add(J.Get(self, N.head, ref S[4498]), (Val)(((0.2d - J.N(J.Get(self, N.head, ref S[4499]))) * Lib.Min(1d, (J.N(dt_653) * 3d))))));
if ((J.Set(self, N.phT, ref S[4504], (J.Gn(self, N.phT, ref S[4503]) - J.N(dt_653))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4505], "watch");
_ = J.Set(self, N.phT, ref S[4506], 3.2d);
_ = J.Set(self, N.took, ref S[4507], 0d);
}
}



_ = J.Set(J.Get(J.Get(self, N.neck, ref S[4511]), N.rotation, ref S[4512]), N.x, ref S[4513], (0.1d + (J.N(J.Get(self, N.head, ref S[4510])) * 0.75d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4514]), N.position, ref S[4515]), N.copy, ref S[4516], p_656);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4520]), N.rotation, ref S[4521]), N.y, ref S[4522], J.Get(self, N.yaw, ref S[4519]));
_ = J.M(J.Get(J.Get(self, N.backM, ref S[4523]), N.color, ref S[4524]), N.setHex, ref S[4525], ((J.Gn(self, N.hitT, ref S[4527]) > 0d) ? 16765562d : (J.Lt(J.Get(self, N.took, ref S[4530]), J.Get(self, N.cap, ref S[4531])) ? 9074888d : 3814480d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4532]), N.scale, ref S[4533]), N.setScalar, ref S[4534], (J.Lt(J.Get(self, N.took, ref S[4537]), J.Get(self, N.cap, ref S[4538])) ? (2.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[4539])) * 5d)) * 0.4d)) : 0.01d));
_ = J.Set(J.Tmp(out Val t224, J.Get(J.Get(self, N.film, ref S[4540]), N.material, ref S[4541])), N.opacity, ref S[4546], J.Add(J.Get(t224, N.opacity, ref S[4542]), (Val)(((0.35d - J.N(J.Get(J.Get(J.Get(self, N.film, ref S[4543]), N.material, ref S[4544]), N.opacity, ref S[4545]))) * Lib.Min(1d, (J.N(dt_653) * 4d))))));
_ = J.M(self, N.touch, ref S[4547], (J.Eq(J.Get(self, N.phase, ref S[4548]), (Val)("charge")) ? 2.5d : 2.1d), 4.5d);
return default(Val);
}
public static Val Ringhorn_54_fireAt(Val self, Val pos_677, Val r_678) { if ((!J.T(J.Get(self, N.awake, ref S[4549])) || (J.N(J.M(pos_677, N.distanceTo, ref S[4552], J.M(self, N.hitSphere, ref S[4553]))) > J.N(J.Add((Val)(2.6d), r_678))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4554], pos_677);
return (Val)(true);
}
public static Val Ringhorn_54_waterAt(Val self, Val pos_679, Val r_680) { if ((!J.T(J.Get(self, N.awake, ref S[4555])) || (J.N(J.M(pos_679, N.distanceTo, ref S[4558], J.M(self, N.hitSphere, ref S[4559]))) > J.N(J.Add((Val)(2.6d), r_680))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4560], pos_679);
return (Val)(true);
}
public static Val Ringhorn_54_gust(Val self, Val pl_681, Val f_682) { if (!J.T(J.Get(self, N.awake, ref S[4561]))) { return default(Val);
}
double dx_683 = (J.Xn(J.Get(self, N.pos, ref S[4562]), ref S[4563]) - J.Xn(J.Get(pl_681, N.pos, ref S[4564]), ref S[4565]));
double dz_684 = (J.Zn(J.Get(self, N.pos, ref S[4566]), ref S[4567]) - J.Zn(J.Get(pl_681, N.pos, ref S[4568]), ref S[4569]));
double d_685 = (J.T(out double t225, Lib.Hypot(dx_683, dz_684)) ? t225 : 1d);
if (((d_685 < 11d) && ((((dx_683 * J.Xn(f_682, ref S[4572])) + (dz_684 * J.Zn(f_682, ref S[4573]))) / d_685) > 0.6d))) { _ = J.M(self, N.blow, ref S[4574], J.Get(pl_681, N.pos, ref S[4575]));
}
return default(Val);
}
public static Val Ringhorn_54_windHit(Val self, Val B_686) { _ = J.M(self, N.blow, ref S[4576], J.Get(B_686, N.c, ref S[4577]));
return default(Val);
}
public static Val Ringhorn_54_pound(Val self, Val p_687) { if ((J.T(J.Get(self, N.awake, ref S[4578])) && (Lib.Hypot((J.Xn(p_687, ref S[4585]) - J.Xn(J.Get(self, N.pos, ref S[4586]), ref S[4587])), (J.Zn(p_687, ref S[4588]) - J.Zn(J.Get(self, N.pos, ref S[4589]), ref S[4590]))) < 3.8d))) { _ = J.M(self, N.blow, ref S[4591], p_687, 2d);
}
return default(Val);
}
public static Val Ringhorn_54_solidHit(Val self, Val pos_688) { return (J.T(out Val t226, J.Get(self, N.awake, ref S[4592])) ? (Val)((J.N(J.M(pos_688, N.distanceTo, ref S[4595], J.M(self, N.hitSphere, ref S[4596]))) < 2d)) : t226);
}
public static Val Ringhorn_54_targets(Val self, Val consider_689) { if (!J.T(J.Get(self, N.awake, ref S[4597]))) { return default(Val);
}
if (J.T(J.M(self, N.behind, ref S[4598], J.Get(J.Get(J.Get(self, N.G, ref S[4599]), N.player, ref S[4600]), N.pos, ref S[4601])))) { _ = J.C(consider_689, J.M(self, N.backPoint, ref S[4602]), 0.5d);
}
return default(Val);
}
public static Val Frostbark_55_ctor(Val self, Val G_690) { Val bark_691 = default(Val);
Val b_693 = default(Val);
_ = Guardian_35_ctor(self, G_690, "year", "the Frostbark", "year", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[4603], "heart24");
_ = J.Set(self, N.intro, ref S[4604], "It keeps the wood in winter");
_ = J.Set(self, N.hint, ref S[4605], "Frost bark turns every blow. Bring summer: ember at the season stone in its glade, then burn it before it roars the winter back.");
_ = J.Set(self, N.home, ref S[4606], M_world.P_147((Val)("year"), 18d, 16d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[4607]), N.copy, ref S[4608], J.Get(self, N.home, ref S[4609]));
_ = J.Set(self, N.yaw, ref S[4610], 0d);
_ = J.Set(self, N.shotT, ref S[4611], 2d);
_ = J.Set(self, N.ringT, ref S[4612], 5d);
_ = J.Set(self, N.sumT, ref S[4613], 0d);
_ = J.Set(self, N.healT, ref S[4614], 0d);
bark_691 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 5914672d, true)));
_ = J.Set(self, N.leafM, ref S[4615], M_flora.leafMat_17(J.O(L2, 15266040d)));
Val add_692(Val par_694, Val geo_695, Val mat_696, double x_697, double y_698, double z_699) { Val m_700 = (Val)new Three.Mesh(geo_695, mat_696);
_ = J.M(J.Get(m_700, N.position, ref S[4616]), N.set, ref S[4617], x_697, y_698, z_699);
_ = J.Set(m_700, N.castShadow, ref S[4618], true);
_ = J.M(par_694, N.add, ref S[4619], m_700);
return m_700;
}
b_693 = J.Set(self, N.body, ref S[4620], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[4621]), N.add, ref S[4622], b_693);
_ = add_692(b_693, (Val)new Three.CylinderGeometry(1d, 1.5d, 5.2d, 8d), bark_691, 0d, 2.6d, 0d);
{ Arr t227 = (kept122 ??= J.It(J.A((-1d), 1d))); for (int it227 = 0; it227 < t227.n; it227++) { Val e_701 = t227.a[it227];
{ _ = J.Set(J.Get(add_692(b_693, (Val)new Three.CylinderGeometry(0.4d, 0.6d, 1.6d, 6d), bark_691, (J.N(e_701) * 0.9d), 0.5d, 0d), N.rotation, ref S[4624]), N.z, ref S[4625], (J.N(e_701) * 0.4d));
} } }
_ = J.Set(self, N.arms, ref S[4636], J.M(J.A((-1d), 1d), N.map, ref S[4626], J.F1((_231, e_702) => { Val piv_703 = (Val)new Three.Group();
_ = J.M(J.Get(piv_703, N.position, ref S[4627]), N.set, ref S[4628], (J.N(e_702) * 1.1d), 4d, 0d);
_ = J.M(b_693, N.add, ref S[4629], piv_703);
_ = J.Set(J.Get(add_692(piv_703, (Val)new Three.CylinderGeometry(0.22d, 0.38d, 3d, 6d), bark_691, (J.N(e_702) * 1.2d), 0.6d, 0d), N.rotation, ref S[4631]), N.z, ref S[4632], ((-J.N(e_702)) * 1d));
{ double k_704 = 0d;
for (; (k_704 < 2d); k_704++) { { _ = J.Set(J.Get(add_692(piv_703, (Val)new Three.CylinderGeometry(0.08d, 0.14d, 1d, 5d), bark_691, (J.N(e_702) * (2.2d + (k_704 * 0.3d))), (1.4d + (k_704 * 0.4d)), ((k_704 - 0.5d) * 0.6d)), N.rotation, ref S[4634]), N.z, ref S[4635], ((-J.N(e_702)) * 0.4d));
} } }
return piv_703;
})));
_ = J.Set(self, N.crown, ref S[4637], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.crown, ref S[4640]), N.position, ref S[4641]), N.y, ref S[4642], 6.2d);
_ = J.M(b_693, N.add, ref S[4643], J.Get(self, N.crown, ref S[4644]));
{ double k_705 = 0d;
for (; (k_705 < 6d); k_705++) { { double a_706 = ((k_705 / 6d) * 6.283d);
_ = J.M(J.Get(add_692(J.Get(self, N.crown, ref S[4645]), M_flora.clump_31(240d, 0.17d), J.Get(self, N.leafM, ref S[4646]), (Lib.Cos(a_706) * 1.6d), ((k_705 % 3d) * 0.4d), (Lib.Sin(a_706) * 1.6d)), N.scale, ref S[4647]), N.setScalar, ref S[4648], (1.7d + ((k_705 % 2d) * 0.4d)));
} } }
_ = J.M(J.Get(add_692(J.Get(self, N.crown, ref S[4649]), M_flora.clump_31(240d, 0.17d), J.Get(self, N.leafM, ref S[4650]), 0d, 0.9d, 0d), N.scale, ref S[4651]), N.setScalar, ref S[4652], 2.1d);
{ Arr t232 = (kept123 ??= J.It(J.A((-1d), 1d))); for (int it232 = 0; it232 < t232.n; it232++) { Val e_707 = t232.a[it232];
{ _ = add_692(b_693, (Val)new Three.SphereGeometry(0.16d, 6d, 5d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10150143d)), (J.N(e_707) * 0.42d), 4.3d, 1.15d);
} } }
_ = J.Set(self, N.eyeG, ref S[4653], M_fx.glowSprite_24((Val)(10150143d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.eyeG, ref S[4654]), N.position, ref S[4655]), N.set, ref S[4656], 0d, 4.3d, 1.3d);
_ = J.M(b_693, N.add, ref S[4657], J.Get(self, N.eyeG, ref S[4658]));
_ = J.Set(self, N.frost, ref S[4659], add_692(b_693, (Val)new Three.CylinderGeometry(1.35d, 1.8d, 5.6d, 8d), (Val)new Three.MeshLambertMaterial(J.O(L22, 13627135d, true, 0.45d, false)), 0d, 2.8d, 0d));
_ = J.M(self, N.sleepPose, ref S[4660]);
return default(Val);
}
public static Val Frostbark_55_get_armored(Val self) { return (Val)(!J.Eq((J.NN(out Val t233, J.Get(J.Get(J.Get(self, N.G, ref S[4661]), N.state, ref S[4662]), N.year, ref S[4663])) ? J.Get(t233, N.season, ref S[4664]) : default(Val)), (Val)("summer")));
}
public static Val Frostbark_55_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4665]), N.copy, ref S[4666], J.Get(self, N.home, ref S[4667]));
_ = J.Set(self, N.yaw, ref S[4668], 0d);
_ = J.Set(self, N.sumT, ref S[4669], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4670]), N.position, ref S[4671]), N.copy, ref S[4672], J.Get(self, N.pos, ref S[4673]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4676]), N.rotation, ref S[4677]), N.y, ref S[4678], 0d);
_ = J.Set(J.Get(self, N.obj, ref S[4681]), N.visible, ref S[4682], !J.T(J.Get(self, N.dead, ref S[4680])));
return default(Val);
}
public static Val Frostbark_55_wake(Val self) { _ = Guardian_35_wake(self);
if (J.NN(out Val t236, J.Get(J.Get(self, N.G, ref S[4683]), N.year, ref S[4684]))) { _ = J.M(t236, N.setSeason, ref S[4685], "winter", J.O(L23, J.M(J.Get(self, N.pos, ref S[4686]), N.clone, ref S[4687]))); }
return default(Val);
}
public static Val Frostbark_55_roar(Val self) { Val G_708 = J.Get(self, N.G, ref S[4688]);
_ = J.Set(self, N.sumT, ref S[4689], 0d);
_ = J.Set(self, N.took, ref S[4690], 0d);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(G_708, N.shake, ref S[4691], 0.5d);
_ = J.M(self, N.ringOut, ref S[4692], J.M(J.Get(self, N.pos, ref S[4693]), N.clone, ref S[4694]), 12575999d, 9d);
if (J.NN(out Val t237, J.Get(G_708, N.year, ref S[4695]))) { _ = J.M(t237, N.setSeason, ref S[4696], "winter", J.O(L23, J.M(J.Get(self, N.pos, ref S[4697]), N.clone, ref S[4698]))); }
_ = J.M(J.Get(G_708, N.ui, ref S[4699]), N.hint, ref S[4700], "It roars the winter back.", 3d);
return default(Val);
}
public static Val Frostbark_55_close(Val self) { _ = J.Set(self, N.sumT, ref S[4702], Lib.Max(J.N(J.Get(self, N.sumT, ref S[4701])), 8.2d));
return default(Val);
}
public static Val Frostbark_55_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4703], J.X(J.Get(self, N.pos, ref S[4704]), ref S[4705]), (J.Yn(J.Get(self, N.pos, ref S[4706]), ref S[4707]) + 3.2d), J.Z(J.Get(self, N.pos, ref S[4708]), ref S[4709]));
}
public static Val Frostbark_55_update(Val self, Val dt_709) { if (!J.T(J.M(self, N.tick, ref S[4710], dt_709))) { return default(Val);
}
Val G_710 = J.Get(self, N.G, ref S[4711]);
Val pl_711 = J.Get(G_710, N.player, ref S[4712]);
Val p_712 = J.Get(self, N.pos, ref S[4713]);
Val sea_713 = (J.NN(out Val t238, J.Get(J.Get(G_710, N.state, ref S[4714]), N.year, ref S[4715])) ? J.Get(t238, N.season, ref S[4716]) : default(Val));
Val toP_714 = J.M(v3_30, N.set, ref S[4717], (J.Xn(J.Get(pl_711, N.pos, ref S[4718]), ref S[4719]) - J.Xn(p_712, ref S[4720])), 0d, (J.Zn(J.Get(pl_711, N.pos, ref S[4721]), ref S[4722]) - J.Zn(p_712, ref S[4723])));
double dP_715 = (J.T(out double t239, J.N(J.M(toP_714, N.length, ref S[4724]))) ? t239 : 1d);
double d_716 = (Lib.Atan2(J.Xn(toP_714, ref S[4725]), J.Zn(toP_714, ref S[4726])) - J.Gn(self, N.yaw, ref S[4727]));
_ = (d_716 = Lib.Atan2(Lib.Sin(d_716), Lib.Cos(d_716)));
_ = J.Set(self, N.yaw, ref S[4729], (J.Gn(self, N.yaw, ref S[4728]) + Lib.Max(((-2d) * J.N(dt_709)), Lib.Min((2d * J.N(dt_709)), d_716))));
double sp_717 = (J.Eq(sea_713, (Val)("summer")) ? 0.8d : 1.8d);
if ((dP_715 > 4d)) { double nx_718 = (J.Xn(p_712, ref S[4730]) + (((J.Xn(toP_714, ref S[4731]) / dP_715) * sp_717) * J.N(dt_709)));
double nz_719 = (J.Zn(p_712, ref S[4732]) + (((J.Zn(toP_714, ref S[4733]) / dP_715) * sp_717) * J.N(dt_709)));
double gy_720 = M_world.groundAt_144(nx_718, nz_719, (J.Yn(p_712, ref S[4734]) + 2d));
if (((gy_720 > (J.Yn(p_712, ref S[4736]) - 2d)) && (Lib.Hypot((nx_718 - J.Xn(J.Get(self, N.home, ref S[4741]), ref S[4742])), (nz_719 - J.Zn(J.Get(self, N.home, ref S[4743]), ref S[4744]))) < 10d))) { _ = J.Set(p_712, N.x, ref S[4745], nx_718);
_ = J.Set(p_712, N.z, ref S[4746], nz_719);
_ = J.Set(p_712, N.y, ref S[4747], gy_720);
}
}
if (J.Eq(sea_713, (Val)("summer"))) { _ = J.Set(self, N.sumT, ref S[4749], J.Add(J.Get(self, N.sumT, ref S[4748]), dt_709));
if ((J.N(J.Get(self, N.sumT, ref S[4751])) > 9d)) { _ = J.M(self, N.roar, ref S[4752]);
} else { _ = J.M(G_710, N.hintOnce, ref S[4753], "year-guard-thaw", "Its bark is thawing. Burn it!", 5d);
}
} else { _ = J.Set(self, N.sumT, ref S[4754], 0d);
if ((J.Set(self, N.shotT, ref S[4758], (J.Gn(self, N.shotT, ref S[4757]) - J.N(dt_709))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4759], 2.2d);
Val f_721 = J.M(v3b_31, N.set, ref S[4760], Lib.Sin(J.Gn(self, N.yaw, ref S[4761])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[4762])));
_ = J.M(self, N.shoot, ref S[4763], (Val)new Three.Vector3((J.Xn(p_712, ref S[4764]) + (J.Xn(f_721, ref S[4765]) * 1.6d)), (J.Yn(p_712, ref S[4766]) + 5d), (J.Zn(p_712, ref S[4767]) + (J.Zn(f_721, ref S[4768]) * 1.6d))), (Val)new Three.Vector3((J.Xn(J.Get(pl_711, N.pos, ref S[4769]), ref S[4770]) + (J.Xn(J.Get(pl_711, N.vel, ref S[4771]), ref S[4772]) * 0.4d)), (J.Yn(J.Get(pl_711, N.pos, ref S[4773]), ref S[4774]) + 0.8d), (J.Zn(J.Get(pl_711, N.pos, ref S[4775]), ref S[4776]) + (J.Zn(J.Get(pl_711, N.vel, ref S[4777]), ref S[4778]) * 0.4d))), 13d, 12575999d, 0.5d);
}
if ((J.Set(self, N.ringT, ref S[4782], (J.N(J.Get(self, N.ringT, ref S[4781])) - J.N(dt_709))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[4783], ((dP_715 < 9d) ? 4d : 6.5d));
_ = J.M(self, N.ringOut, ref S[4784], J.M(p_712, N.clone, ref S[4785]), 9093344d, 8d);
}
if (((J.Eq(sea_713, (Val)("spring")) && (J.Gn(self, N.hp, ref S[4788]) < J.Gn(self, N.maxHp, ref S[4789]))) && (J.Set(self, N.healT, ref S[4793], (J.Gn(self, N.healT, ref S[4792]) - J.N(dt_709))) <= 0d))) { _ = J.Set(self, N.healT, ref S[4794], 2.5d);
_ = J.Set(self, N.hp, ref S[4796], (J.Gn(self, N.hp, ref S[4795]) + 1d));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[4797]), N.clone, ref S[4798]), J.O(L1, 16d, 9101424d, 4d, 0.6d, 0.4d, 2d));
_ = J.M(G_710, N.hintOnce, ref S[4799], "year-guard-heal", "Spring rain heals it. Not spring!", 5d);
}
}
_ = J.Set(J.Get(self, N.frost, ref S[4802]), N.visible, ref S[4803], J.Get(self, N.armored, ref S[4801]));
_ = J.M(J.Get(J.Get(self, N.leafM, ref S[4804]), N.color, ref S[4805]), N.setHex, ref S[4806], (J.T(out Val t241, J.GetK(J.O(L24, 10150000d, 4889146d, 14711338d, 15266040d), sea_713)) ? t241 : (Val)(15266040d)));
_ = J.M(J.Get(self, N.arms, ref S[4807]), N.forEach, ref S[4808], J.F2((_239, a_722, i_723) => (Val)(J.Set(J.Get(a_722, N.rotation, ref S[4811]), N.x, ref S[4812], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[4810])) * 2d) + (J.N(i_723) * 3d))) * 0.3d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[4816]), N.rotation, ref S[4817]), N.z, ref S[4818], (Lib.Sin((J.N(J.Get(self, N.t, ref S[4815])) * 1.3d)) * 0.05d));
_ = J.M(J.Get(J.Get(self, N.eyeG, ref S[4819]), N.scale, ref S[4820]), N.setScalar, ref S[4821], ((J.Gn(self, N.hitT, ref S[4823]) > 0d) ? 3d : 1.5d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4824]), N.position, ref S[4825]), N.copy, ref S[4826], p_712);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4830]), N.rotation, ref S[4831]), N.y, ref S[4832], J.Get(self, N.yaw, ref S[4829]));
_ = J.M(self, N.touch, ref S[4833], 1.9d, 6d);
return default(Val);
}
public static Val Frostbark_55_blow(Val self, Val pos_724, Val n_725) { if (J.T(J.Get(self, N.armored, ref S[4834]))) { _ = J.M(self, N.clang, ref S[4835], J.M(pos_724, N.clone, ref S[4836]));
} else { _ = J.M(self, N.hurt, ref S[4837], n_725, J.M(pos_724, N.clone, ref S[4838]));
}
return default(Val);
}
public static Val Frostbark_55_fireAt(Val self, Val pos_726, Val r_727) { if ((!J.T(J.Get(self, N.awake, ref S[4839])) || (J.N(J.M(pos_726, N.distanceTo, ref S[4842], J.M(self, N.hitSphere, ref S[4843]))) > J.N(J.Add((Val)(2.6d), r_727))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4844], pos_726, 2d);
return (Val)(true);
}
public static Val Frostbark_55_waterAt(Val self, Val pos_728, Val r_729) { if ((!J.T(J.Get(self, N.awake, ref S[4845])) || (J.N(J.M(pos_728, N.distanceTo, ref S[4848], J.M(self, N.hitSphere, ref S[4849]))) > J.N(J.Add((Val)(2.6d), r_729))))) { return (Val)(false);
}
_ = J.M(self, N.clang, ref S[4850], J.M(pos_728, N.clone, ref S[4851]));
return (Val)(true);
}
public static Val Frostbark_55_pound(Val self, Val p_730) { if ((J.T(J.Get(self, N.awake, ref S[4852])) && (Lib.Hypot((J.Xn(p_730, ref S[4859]) - J.Xn(J.Get(self, N.pos, ref S[4860]), ref S[4861])), (J.Zn(p_730, ref S[4862]) - J.Zn(J.Get(self, N.pos, ref S[4863]), ref S[4864]))) < 3.8d))) { _ = J.M(self, N.blow, ref S[4865], p_730, 1d);
}
return default(Val);
}
public static Val Frostbark_55_solidHit(Val self, Val pos_731) { return (J.T(out Val t245, J.Get(self, N.awake, ref S[4866])) ? (Val)((J.N(J.M(pos_731, N.distanceTo, ref S[4869], J.M(self, N.hitSphere, ref S[4870]))) < 2d)) : t245);
}
public static Val Frostbark_55_targets(Val self, Val consider_732, Val wantFire_733) { if (!J.T(J.Get(self, N.awake, ref S[4871]))) { return default(Val);
}
if ((!J.T(J.Get(self, N.armored, ref S[4872])) && (J.T(wantFire_733) || J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[4873]), N.spells, ref S[4874]), N.kind, ref S[4875]), (Val)("ember"))))) { _ = J.C(consider_732, J.M(J.M(self, N.hitSphere, ref S[4876]), N.clone, ref S[4877]), 0.5d);
}
return default(Val);
}
public static Val Haywarden_56_ctor(Val self, Val G_734) { _ = Guardian_35_ctor(self, G_734, "tind", "the Haywarden", "tind", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[4878], "heart25");
_ = J.Set(self, N.intro, ref S[4879], "It keeps the heath from burning");
_ = J.Set(self, N.hint, ref S[4880], "Soaked straw will not burn. Dry it first: gust it, or drive a grass fire into it. Then set it alight.");
_ = J.Set(self, N.home, ref S[4881], M_world.P_147((Val)("tind"), (-20d), 22d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[4882]), N.copy, ref S[4883], J.Get(self, N.home, ref S[4884]));
_ = J.Set(self, N.yaw, ref S[4885], 0d);
_ = J.Set(self, N.shotT, ref S[4886], 2.5d);
_ = J.Set(self, N.ringT, ref S[4887], 6d);
_ = J.Set(self, N.wetK, ref S[4888], 1d);
_ = J.Set(self, N.burnT, ref S[4889], 0d);
_ = J.Set(self, N.tickT, ref S[4890], 0d);
_ = J.Set(self, N.dryT, ref S[4891], 0d);
_ = J.Set(self, N.trough, ref S[4892], M_world.P_147((Val)("tind"), (-26d), 27d, 0d));
_ = J.Set(J.Get(self, N.trough, ref S[4900]), N.y, ref S[4901], M_world.groundAt_144(J.Xn(J.Get(self, N.trough, ref S[4894]), ref S[4895]), J.Zn(J.Get(self, N.trough, ref S[4896]), ref S[4897]), (J.Yn(J.Get(self, N.trough, ref S[4898]), ref S[4899]) + 6d)));
Val L_735(double c_741) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_741, true)));
_ = J.Set(self, N.strawM, ref S[4902], M_beasts.skin_7(J.O(L2, 9075788d)));
_ = J.Set(self, N.sackM, ref S[4903], M_beasts.skin_7(default(Val)));
Val wood_736 = L_735(6965808d);
Val add_737(Val par_742, Val geo_743, Val mat_744, double x_745, double y_746, double z_747) { Val m_748 = (Val)new Three.Mesh(geo_743, mat_744);
_ = J.M(J.Get(m_748, N.position, ref S[4904]), N.set, ref S[4905], x_745, y_746, z_747);
_ = J.Set(m_748, N.castShadow, ref S[4906], true);
_ = J.M(par_742, N.add, ref S[4907], m_748);
return m_748;
}
Val b_738 = J.Set(self, N.body, ref S[4908], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[4909]), N.add, ref S[4910], b_738);
_ = J.M(M_beasts.BEASTS_24, N.haywarden, ref S[4911], b_738, J.Get(self, N.strawM, ref S[4912]), J.Get(self, N.sackM, ref S[4913]));
_ = J.Set(self, N.glow, ref S[4914], M_fx.glowSprite_24((Val)(16742944d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[4917]), N.position, ref S[4918]), N.y, ref S[4919], 4d);
_ = J.M(b_738, N.add, ref S[4920], J.Get(self, N.glow, ref S[4921]));
Val tr_739 = J.Set(self, N.troughM, ref S[4922], lvl_34((Val)new Three.Group(), (Val)("tind")));
_ = J.M(J.Get(tr_739, N.position, ref S[4923]), N.copy, ref S[4924], J.Get(self, N.trough, ref S[4925]));
_ = J.M(J.Get(G_734, N.scene, ref S[4926]), N.add, ref S[4927], tr_739);
_ = add_737(tr_739, (Val)new Three.BoxGeometry(3.4d, 0.9d, 1.6d), wood_736, 0d, 0.45d, 0d);
Val wm_740 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(3d, 1.2d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 4885176d))));
_ = J.Set(J.Get(wm_740, N.rotation, ref S[4929]), N.x, ref S[4930], ((-Math.PI) / 2d));
_ = J.Set(J.Get(wm_740, N.position, ref S[4932]), N.y, ref S[4933], 0.82d);
_ = J.M(tr_739, N.add, ref S[4934], wm_740);
_ = J.M(self, N.sleepPose, ref S[4935]);
return default(Val);
}
public static Val Haywarden_56_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4936]), N.copy, ref S[4937], J.Get(self, N.home, ref S[4938]));
_ = J.Set(self, N.yaw, ref S[4939], 0d);
_ = J.Set(self, N.wetK, ref S[4940], 1d);
_ = J.Set(self, N.burnT, ref S[4941], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4942]), N.position, ref S[4943]), N.copy, ref S[4944], J.Get(self, N.pos, ref S[4945]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4948]), N.rotation, ref S[4949]), N.y, ref S[4950], 0d);
_ = J.Set(J.Get(self, N.obj, ref S[4953]), N.visible, ref S[4954], !J.T(J.Get(self, N.dead, ref S[4952])));
_ = J.M(self, N.paint, ref S[4955]);
return default(Val);
}
public static Val Haywarden_56_paint(Val self) { double k_749 = ((J.Gn(self, N.burnT, ref S[4957]) > 0d) ? 0d : J.Gn(self, N.wetK, ref S[4958]));
_ = J.M(J.M(J.Get(J.Get(self, N.strawM, ref S[4959]), N.color, ref S[4960]), N.setHex, ref S[4961], 14729312d), N.lerp, ref S[4962], J.M(v3c_57, N.setHex, ref S[4963], 9075788d), k_749);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4964]), N.scale, ref S[4965]), N.setScalar, ref S[4966], ((J.Gn(self, N.burnT, ref S[4968]) > 0d) ? 7d : 0.01d));
return default(Val);
}
public static Val Haywarden_56_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4969], J.X(J.Get(self, N.pos, ref S[4970]), ref S[4971]), (J.Yn(J.Get(self, N.pos, ref S[4972]), ref S[4973]) + 3.8d), J.Z(J.Get(self, N.pos, ref S[4974]), ref S[4975]));
}
public static Val Haywarden_56_ignite(Val self) { Val G_750 = J.Get(self, N.G, ref S[4976]);
if ((J.Gn(self, N.burnT, ref S[4978]) > 0d)) { return default(Val);
}
_ = J.Set(self, N.wetK, ref S[4979], 0d);
_ = J.Set(self, N.burnT, ref S[4980], 7d);
_ = J.Set(self, N.tickT, ref S[4981], 0.4d);
_ = J.Set(self, N.took, ref S[4982], 0d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[4983]), N.clone, ref S[4984]), J.O(L1, 50d, 16747056d, 8d, 0.8d, 0.6d, 3d));
_ = J.M(J.Get(G_750, N.ui, ref S[4985]), N.hint, ref S[4986], "It is alight! Anything hurts it now.", 3d);
return default(Val);
}
public static Val Haywarden_56_douse(Val self, Val by_751) { Val G_752 = J.Get(self, N.G, ref S[4987]);
_ = J.Set(self, N.burnT, ref S[4988], 0d);
_ = J.Set(self, N.wetK, ref S[4989], 1d);
_ = J.Set(self, N.took, ref S[4990], 0d);
_ = J.Set(self, N.soakT, ref S[4991], 3d);
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[4992]), N.clone, ref S[4993]), J.O(L1, 40d, 13162728d, 6d, 0.8d, 0.6d, 3d));
if (J.Eq(by_751, (Val)("trough"))) { _ = J.M(J.Get(G_752, N.ui, ref S[4994]), N.hint, ref S[4995], "It soaks itself in its trough. Dry it again.", 3d);
}
return default(Val);
}
public static Val Haywarden_56_close(Val self) { _ = J.Set(self, N.burnT, ref S[4997], Lib.Min(J.Gn(self, N.burnT, ref S[4996]), 0.05d));
return default(Val);
}
public static Val Haywarden_56_update(Val self, Val dt_753) { if (!J.T(J.M(self, N.tick, ref S[4998], dt_753))) { return default(Val);
}
Val G_754 = J.Get(self, N.G, ref S[4999]);
Val pl_755 = J.Get(G_754, N.player, ref S[5000]);
Val p_756 = J.Get(self, N.pos, ref S[5001]);
Val T_757 = J.Get(G_754, N.tind, ref S[5002]);
Val toP_758 = J.M(v3_30, N.set, ref S[5003], (J.Xn(J.Get(pl_755, N.pos, ref S[5004]), ref S[5005]) - J.Xn(p_756, ref S[5006])), 0d, (J.Zn(J.Get(pl_755, N.pos, ref S[5007]), ref S[5008]) - J.Zn(p_756, ref S[5009])));
double dP_759 = (J.T(out double t252, J.N(J.M(toP_758, N.length, ref S[5010]))) ? t252 : 1d);
if ((J.Gn(self, N.burnT, ref S[5012]) > 0d)) { _ = J.Set(self, N.burnT, ref S[5014], (J.Gn(self, N.burnT, ref S[5013]) - J.N(dt_753)));
Val tt_760 = J.M(v3b_31, N.set, ref S[5015], (J.Xn(J.Get(self, N.trough, ref S[5016]), ref S[5017]) - J.Xn(p_756, ref S[5018])), 0d, (J.Zn(J.Get(self, N.trough, ref S[5019]), ref S[5020]) - J.Zn(p_756, ref S[5021])));
double dT_761 = (J.T(out double t253, J.N(J.M(tt_760, N.length, ref S[5022]))) ? t253 : 1d);
_ = J.Set(self, N.yaw, ref S[5030], (J.Gn(self, N.yaw, ref S[5023]) + (Lib.Atan2(Lib.Sin((Lib.Atan2(J.Xn(tt_760, ref S[5024]), J.Zn(tt_760, ref S[5025])) - J.Gn(self, N.yaw, ref S[5026]))), Lib.Cos((Lib.Atan2(J.Xn(tt_760, ref S[5027]), J.Zn(tt_760, ref S[5028])) - J.Gn(self, N.yaw, ref S[5029])))) * Lib.Min(1d, (J.N(dt_753) * 4d)))));
if ((dT_761 > 1.8d)) { _ = J.Set(p_756, N.x, ref S[5033], (J.Xn(p_756, ref S[5031]) + (((J.Xn(tt_760, ref S[5032]) / dT_761) * 3.2d) * J.N(dt_753))));
_ = J.Set(p_756, N.z, ref S[5036], (J.Zn(p_756, ref S[5034]) + (((J.Zn(tt_760, ref S[5035]) / dT_761) * 3.2d) * J.N(dt_753))));
_ = J.Set(p_756, N.y, ref S[5040], M_world.groundAt_144(J.Xn(p_756, ref S[5037]), J.Zn(p_756, ref S[5038]), (J.Yn(p_756, ref S[5039]) + 2d)));
}
if ((J.Set(self, N.tickT, ref S[5044], (J.Gn(self, N.tickT, ref S[5043]) - J.N(dt_753))) <= 0d)) { _ = J.Set(self, N.tickT, ref S[5045], 1.4d);
_ = J.M(self, N.hurt, ref S[5046], 1d, J.M(J.M(self, N.hitSphere, ref S[5047]), N.clone, ref S[5048]));
}
if (J.NN(out Val t254, T_757)) { _ = J.M(t254, N.igniteAt, ref S[5049], p_756, 2.4d); }
if ((Lib.Random() < (J.N(dt_753) * 40d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5050], (J.Xn(p_756, ref S[5051]) + ((Lib.Random() - 0.5d) * 2d)), ((J.Yn(p_756, ref S[5052]) + 2d) + (Lib.Random() * 4d)), (J.Zn(p_756, ref S[5053]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 4d, 0d), J.O(L6, ((Lib.Random() < 0.5d) ? 16756800d : 16736288d), 0.6d, 0.6d));
}
if ((!J.T(J.Get(self, N.dead, ref S[5054])) && ((dT_761 < 1.9d) || (J.Gn(self, N.burnT, ref S[5056]) <= 0d)))) { _ = J.M(self, N.douse, ref S[5057], "trough");
}
} else { double d_762 = (Lib.Atan2(J.Xn(toP_758, ref S[5058]), J.Zn(toP_758, ref S[5059])) - J.Gn(self, N.yaw, ref S[5060]));
_ = (d_762 = Lib.Atan2(Lib.Sin(d_762), Lib.Cos(d_762)));
_ = J.Set(self, N.yaw, ref S[5062], (J.Gn(self, N.yaw, ref S[5061]) + Lib.Max(((-2d) * J.N(dt_753)), Lib.Min((2d * J.N(dt_753)), d_762))));
if ((dP_759 > 4.5d)) { double nx_763 = (J.Xn(p_756, ref S[5063]) + (((J.Xn(toP_758, ref S[5064]) / dP_759) * 1.6d) * J.N(dt_753)));
double nz_764 = (J.Zn(p_756, ref S[5065]) + (((J.Zn(toP_758, ref S[5066]) / dP_759) * 1.6d) * J.N(dt_753)));
double gy_765 = M_world.groundAt_144(nx_763, nz_764, (J.Yn(p_756, ref S[5067]) + 2d));
if (((gy_765 > (J.Yn(p_756, ref S[5069]) - 2d)) && (Lib.Hypot((nx_763 - J.Xn(J.Get(self, N.home, ref S[5074]), ref S[5075])), (nz_764 - J.Zn(J.Get(self, N.home, ref S[5076]), ref S[5077]))) < 12d))) { _ = J.Set(p_756, N.x, ref S[5078], nx_763);
_ = J.Set(p_756, N.z, ref S[5079], nz_764);
_ = J.Set(p_756, N.y, ref S[5080], gy_765);
}
}
if (((J.Set(self, N.soakT, ref S[5084], ((J.T(out double t256, J.Gn(self, N.soakT, ref S[5083])) ? t256 : 0d) - J.N(dt_753))) <= 0d) && J.T((J.NN(out Val t257, T_757) ? J.M(t257, N.burningAt, ref S[5085], p_756, 2.2d) : default(Val))))) { _ = J.M(G_754, N.hintOnce, ref S[5086], "tind-guard-fire", "The grass fire dries it and lights it at once!", 4d);
_ = J.M(self, N.ignite, ref S[5087]);
} else { if ((J.Set(self, N.shotT, ref S[5091], (J.Gn(self, N.shotT, ref S[5090]) - J.N(dt_753))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[5092], 2.4d);
Val f_766 = J.M(v3b_31, N.set, ref S[5093], Lib.Sin(J.Gn(self, N.yaw, ref S[5094])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[5095])));
_ = J.M(self, N.shoot, ref S[5096], (Val)new Three.Vector3((J.Xn(p_756, ref S[5097]) + (J.Xn(f_766, ref S[5098]) * 2d)), (J.Yn(p_756, ref S[5099]) + 5d), (J.Zn(p_756, ref S[5100]) + (J.Zn(f_766, ref S[5101]) * 2d))), (Val)new Three.Vector3((J.Xn(J.Get(pl_755, N.pos, ref S[5102]), ref S[5103]) + (J.Xn(J.Get(pl_755, N.vel, ref S[5104]), ref S[5105]) * 0.4d)), (J.Yn(J.Get(pl_755, N.pos, ref S[5106]), ref S[5107]) + 0.8d), (J.Zn(J.Get(pl_755, N.pos, ref S[5108]), ref S[5109]) + (J.Zn(J.Get(pl_755, N.vel, ref S[5110]), ref S[5111]) * 0.4d))), 15d, 6967344d, 0.35d);
}
if ((J.Set(self, N.ringT, ref S[5115], (J.N(J.Get(self, N.ringT, ref S[5114])) - J.N(dt_753))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[5116], ((dP_759 < 9d) ? 4.5d : 7d));
_ = J.M(self, N.ringOut, ref S[5117], J.M(p_756, N.clone, ref S[5118]), 9072704d, 8d);
}
if ((((J.Gn(self, N.wetK, ref S[5120]) < 1d) && (J.Set(self, N.dryT, ref S[5124], (J.Gn(self, N.dryT, ref S[5123]) - J.N(dt_753))) <= 0d)) && (J.Gn(self, N.wetK, ref S[5126]) > 0d))) { _ = J.Set(self, N.wetK, ref S[5128], Lib.Min(1d, (J.Gn(self, N.wetK, ref S[5127]) + (J.N(dt_753) * 0.04d))));
}
}
if ((Lib.Random() < ((J.N(dt_753) * 8d) * J.Gn(self, N.wetK, ref S[5130])))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5131], (J.Xn(p_756, ref S[5132]) + ((Lib.Random() - 0.5d) * 2.4d)), ((J.Yn(p_756, ref S[5133]) + 3d) + (Lib.Random() * 2d)), (J.Zn(p_756, ref S[5134]) + ((Lib.Random() - 0.5d) * 2.4d))), J.O(L5, 0d, (-3d), 0d), J.O(L6, 10141920d, 0.5d, 0.25d));
}
}
_ = J.M(self, N.paint, ref S[5135]);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5143]), N.rotation, ref S[5144]), N.z, ref S[5145], (Lib.Sin((J.N(J.Get(self, N.t, ref S[5138])) * ((J.Gn(self, N.burnT, ref S[5140]) > 0d) ? 9d : 1.5d))) * ((J.Gn(self, N.burnT, ref S[5142]) > 0d) ? 0.12d : 0.05d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5146]), N.position, ref S[5147]), N.copy, ref S[5148], p_756);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[5152]), N.rotation, ref S[5153]), N.y, ref S[5154], J.Get(self, N.yaw, ref S[5151]));
_ = J.M(self, N.touch, ref S[5155], 1.9d, 7d);
return default(Val);
}
public static Val Haywarden_56_fireAt(Val self, Val pos_767, Val r_768) { if ((!J.T(J.Get(self, N.awake, ref S[5156])) || (J.N(J.M(pos_767, N.distanceTo, ref S[5159], J.M(self, N.hitSphere, ref S[5160]))) > J.N(J.Add((Val)(2.8d), r_768))))) { return (Val)(false);
}
if ((J.Gn(self, N.burnT, ref S[5162]) > 0d)) { _ = J.M(self, N.hurt, ref S[5163], 2d, J.M(pos_767, N.clone, ref S[5164]));
} else if ((J.Gn(self, N.wetK, ref S[5166]) > 0.05d)) { _ = J.M(self, N.clang, ref S[5167], J.M(pos_767, N.clone, ref S[5168]));
_ = M_fx.burst_22(J.M(pos_767, N.clone, ref S[5169]), J.O(L1, 12d, 14213352d, 3d, 0.7d, 0.6d, 2d));
_ = J.M(J.Get(self, N.G, ref S[5170]), N.hintOnce, ref S[5171], "tind-guard-wet", "It hisses: the straw is soaked through. Dry it first.", 5d);
} else { _ = J.M(self, N.ignite, ref S[5172]);
_ = J.M(self, N.hurt, ref S[5173], 1d, J.M(pos_767, N.clone, ref S[5174]));
}

return (Val)(true);
}
public static Val Haywarden_56_waterAt(Val self, Val pos_769, Val r_770) { if ((!J.T(J.Get(self, N.awake, ref S[5175])) || (J.N(J.M(pos_769, N.distanceTo, ref S[5178], J.M(self, N.hitSphere, ref S[5179]))) > J.N(J.Add((Val)(2.8d), r_770))))) { return (Val)(false);
}
if ((J.Gn(self, N.burnT, ref S[5181]) > 0d)) { _ = J.M(self, N.douse, ref S[5182]);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5183]), N.ui, ref S[5184]), N.hint, ref S[5185], "You put it out, and soaked it again.", 3d);
} else { _ = J.Set(self, N.wetK, ref S[5186], 1d);
_ = J.M(self, N.clang, ref S[5187], J.M(pos_769, N.clone, ref S[5188]));
}
return (Val)(true);
}
public static Val Haywarden_56_gust(Val self, Val pl_771, Val f_772) { if ((!J.T(J.Get(self, N.awake, ref S[5189])) || (J.Gn(self, N.burnT, ref S[5191]) > 0d))) { return default(Val);
}
double dx_773 = (J.Xn(J.Get(self, N.pos, ref S[5192]), ref S[5193]) - J.Xn(J.Get(pl_771, N.pos, ref S[5194]), ref S[5195]));
double dz_774 = (J.Zn(J.Get(self, N.pos, ref S[5196]), ref S[5197]) - J.Zn(J.Get(pl_771, N.pos, ref S[5198]), ref S[5199]));
double d_775 = Lib.Hypot(dx_773, dz_774);
double reach_776 = (J.T((J.NN(out Val t260, J.Get(J.Get(J.Get(self, N.G, ref S[5200]), N.state, ref S[5201]), N.evo, ref S[5202])) ? J.Get(t260, N.gale, ref S[5203]) : default(Val))) ? 16d : 12d);
if (((d_775 > reach_776) || ((d_775 > 3d) && ((((dx_773 * J.Xn(f_772, ref S[5206])) + (dz_774 * J.Zn(f_772, ref S[5207]))) / d_775) < 0.5d)))) { return default(Val);
}
_ = J.Set(self, N.wetK, ref S[5209], Lib.Max(0d, (J.Gn(self, N.wetK, ref S[5208]) - 0.34d)));
_ = J.Set(self, N.dryT, ref S[5210], 4d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5211]), N.clone, ref S[5212]), J.O(L0, 24d, 13162728d, 6d, 0.6d, 0.5d));
if ((J.Gn(self, N.wetK, ref S[5214]) <= 0.01d)) { _ = J.Set(self, N.wetK, ref S[5215], 0d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5216]), N.ui, ref S[5217]), N.hint, ref S[5218], "Dry as tinder. Now fire!", 3d);
} else { _ = J.M(J.Get(J.Get(self, N.G, ref S[5219]), N.ui, ref S[5220]), N.hint, ref S[5221], "The wind dries its straw a little.", 2d);
}
return default(Val);
}
public static Val Haywarden_56_pound(Val self, Val p_777) { if (((J.T(J.Get(self, N.awake, ref S[5222])) && (J.Gn(self, N.burnT, ref S[5224]) > 0d)) && (Lib.Hypot((J.Xn(p_777, ref S[5231]) - J.Xn(J.Get(self, N.pos, ref S[5232]), ref S[5233])), (J.Zn(p_777, ref S[5234]) - J.Zn(J.Get(self, N.pos, ref S[5235]), ref S[5236]))) < 3.8d))) { _ = J.M(self, N.hurt, ref S[5237], 1d, p_777);
}
return default(Val);
}
public static Val Haywarden_56_solidHit(Val self, Val pos_778) { return (J.T(out Val t261, J.Get(self, N.awake, ref S[5238])) ? (Val)((J.N(J.M(pos_778, N.distanceTo, ref S[5241], J.M(self, N.hitSphere, ref S[5242]))) < 2d)) : t261);
}
public static Val Haywarden_56_targets(Val self, Val consider_779, Val wantFire_780, Val wantWater_781) { if (!J.T(J.Get(self, N.awake, ref S[5243]))) { return default(Val);
}
Val k_782 = J.Get(J.Get(J.Get(self, N.G, ref S[5244]), N.spells, ref S[5245]), N.kind, ref S[5246]);
if (((J.T(wantFire_780) || J.Eq(k_782, (Val)("ember"))) && ((J.Gn(self, N.wetK, ref S[5248]) <= 0.05d) || (J.Gn(self, N.burnT, ref S[5250]) > 0d)))) { _ = J.C(consider_779, J.M(J.M(self, N.hitSphere, ref S[5251]), N.clone, ref S[5252]), 0.5d);
} else if ((((!J.T(wantFire_780) && !J.T(wantWater_781)) && J.Eq(k_782, (Val)("gale"))) && (J.Gn(self, N.wetK, ref S[5254]) > 0.05d))) { _ = J.C(consider_779, J.M(J.M(self, N.hitSphere, ref S[5255]), N.clone, ref S[5256]), 0.5d);
}

return default(Val);
}
public static Val Gloamhound_60_ctor(Val self, Val G_783) { Val head_790 = default(Val);
_ = Guardian_35_ctor(self, G_783, "wool", "the Gloamhound", "wool", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[5257], "heart27");
_ = J.Set(self, N.intro, ref S[5258], "It hunts the flock in the dark");
_ = J.Set(self, N.hint, ref S[5259], "Its gloom turns every blow. It fears the lumbs' light: bring three of them close round it (water at its feet draws them).");
_ = J.Set(self, N.home, ref S[5264], M_world.P_147((Val)("wool"), J.Xn(J.Get(M_world.WO_93, N.guard, ref S[5260]), ref S[5261]), J.Zn(J.Get(M_world.WO_93, N.guard, ref S[5262]), ref S[5263]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[5265]), N.copy, ref S[5266], J.Get(self, N.home, ref S[5267]));
_ = J.Set(self, N.dazT, ref S[5268], 0d);
_ = J.Set(self, N.coolT, ref S[5269], 0d);
_ = J.Set(self, N.howlT, ref S[5270], 0d);
_ = J.Set(self, N.shotT, ref S[5271], 2.6d);
_ = J.Set(self, N.yaw, ref S[5272], 0d);
_ = J.Set(self, N.step, ref S[5273], 0d);
Val L_784(double c_791) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_791, true)));
Val fur_785 = M_entities.gloomMat_58(J.O(L10, 2761024d, 1314340d));
Val dark_786 = L_784(1709602d);
Val add_787(Val par_792, Val geo_793, Val mat_794, double x_795, double y_796, double z_797) { Val m_798 = (Val)new Three.Mesh(geo_793, mat_794);
_ = J.M(J.Get(m_798, N.position, ref S[5274]), N.set, ref S[5275], x_795, y_796, z_797);
_ = J.Set(m_798, N.castShadow, ref S[5276], true);
_ = J.M(par_792, N.add, ref S[5277], m_798);
return m_798;
}
Val o_788 = J.Get(self, N.obj, ref S[5278]);
Val b_789 = J.Set(self, N.body, ref S[5279], (Val)new Three.Group());
_ = J.M(o_788, N.add, ref S[5280], b_789);
_ = J.M(J.Get(add_787(b_789, M_entities.sootGeo_59(1.6d, J.A(J.A(1.57d, 0.55d, 0.9d, 0.42d), J.A(1.57d, 0d, 1.1d, 0.42d), J.A(4.71d, 0.6d, 0.9d, 0.42d), J.A(0.5d, 0.85d, 0.5d, 0.4d), J.A(2.6d, 0.85d, 0.5d, 0.4d)), 0.95d), fur_785, 0d, 2.4d, 0d), N.scale, ref S[5281]), N.set, ref S[5282], 1d, 0.8d, 1.7d);
head_790 = J.Set(self, N.head, ref S[5283], (Val)new Three.Group());
_ = J.M(J.Get(head_790, N.position, ref S[5284]), N.set, ref S[5285], 0d, 3.2d, 2.6d);
_ = J.M(b_789, N.add, ref S[5286], head_790);
_ = J.M(J.Get(add_787(head_790, (Val)new Three.IcosahedronGeometry(0.95d, 1d), fur_785, 0d, 0d, 0d), N.scale, ref S[5287]), N.set, ref S[5288], 1d, 0.9d, 1.1d);
_ = add_787(head_790, (Val)new Three.BoxGeometry(0.7d, 0.55d, 1.2d), fur_785, 0d, (-0.25d), 0.9d);
{ Arr t262 = (kept124 ??= J.It(J.A((-1d), 1d))); for (int it262 = 0; it262 < t262.n; it262++) { Val e_799 = t262.a[it262];
{ _ = J.Set(J.Get(add_787(head_790, (Val)new Three.ConeGeometry(0.28d, 0.8d, 4d), fur_785, (J.N(e_799) * 0.5d), 0.85d, (-0.1d)), N.rotation, ref S[5290]), N.z, ref S[5291], ((-J.N(e_799)) * 0.25d));
} } }
_ = J.Set(self, N.eyes, ref S[5293], J.M(J.A((-1d), 1d), N.map, ref S[5292], J.F1((_265, e_800) => add_787(head_790, M_entities.sulkEye_60(0.22d, e_800, 0.25d, 0.45d), (Val)new Three.MeshBasicMaterial(J.O(L2, 11569919d)), (J.N(e_800) * 0.38d), 0.2d, 0.86d))));
_ = J.Set(self, N.legs, ref S[5294], J.A());
{ Arr t264 = (kept125 ??= J.It(J.A(J.A((-0.8d), 1.4d), J.A(0.8d, 1.4d), J.A((-0.8d), (-1.4d)), J.A(0.8d, (-1.4d))))); for (int it264 = 0; it264 < t264.n; it264++) { Val x_801 = J.At(t264.a[it264], 0d);
Val z_802 = J.At(t264.a[it264], 1d);
{ Val g_803 = (Val)new Three.Group();
_ = J.M(J.Get(g_803, N.position, ref S[5295]), N.set, ref S[5296], x_801, 2d, z_802);
_ = J.M(b_789, N.add, ref S[5297], g_803);
_ = add_787(g_803, (Val)new Three.CylinderGeometry(0.22d, 0.16d, 2d, 5d), dark_786, 0d, (-1d), 0d);
_ = J.M(J.Get(self, N.legs, ref S[5298]), N.push, ref S[5299], g_803);
} } }
_ = J.Set(self, N.tail, ref S[5300], add_787(b_789, (Val)new Three.ConeGeometry(0.35d, 2.2d, 5d), fur_785, 0d, 2.6d, (-2.8d)));
_ = J.Set(J.Get(J.Get(self, N.tail, ref S[5303]), N.rotation, ref S[5304]), N.x, ref S[5305], (-2.2d));
_ = J.Set(self, N.shroud, ref S[5306], M_fx.glowSprite_24((Val)(3811930d), 9d, 0.55d));
_ = J.Set(J.Get(J.Get(self, N.shroud, ref S[5309]), N.position, ref S[5310]), N.y, ref S[5311], 2.6d);
_ = J.Set(J.Get(J.Get(self, N.shroud, ref S[5314]), N.material, ref S[5315]), N.blending, ref S[5316], Three.NormalBlending);
_ = J.M(o_788, N.add, ref S[5317], J.Get(self, N.shroud, ref S[5318]));
_ = J.M(self, N.sleepPose, ref S[5319]);
return default(Val);
}
public static Val Gloamhound_60_get_dazzled(Val self) { return (J.T(out Val t268, J.Get(self, N.awake, ref S[5320])) ? (Val)((J.Gn(self, N.dazT, ref S[5322]) > 0d)) : t268);
}
public static Val Gloamhound_60_lumbsNear(Val self, Val r_804) { Val W_805 = J.Get(J.Get(self, N.G, ref S[5323]), N.wool, ref S[5324]);
if (!J.T(W_805)) { return (Val)(0d);
}
double n_806 = 0d;
{ Arr t269 = J.It(J.Get(W_805, N.lumbs, ref S[5325])); for (int it269 = 0; it269 < t269.n; it269++) { Val l_807 = t269.a[it269];
{ if (((!J.T(J.Get(l_807, N.@float, ref S[5326])) && (Lib.Hypot((J.Xn(J.Get(l_807, N.pos, ref S[5335]), ref S[5336]) - J.Xn(J.Get(self, N.pos, ref S[5337]), ref S[5338])), (J.Zn(J.Get(l_807, N.pos, ref S[5339]), ref S[5340]) - J.Zn(J.Get(self, N.pos, ref S[5341]), ref S[5342]))) < J.N(r_804))) && (Math.Abs((J.Yn(J.Get(l_807, N.pos, ref S[5347]), ref S[5348]) - J.Yn(J.Get(self, N.pos, ref S[5349]), ref S[5350]))) < 3d))) { n_806++;
}
} } }
return (Val)(n_806);
}
public static Val Gloamhound_60_scares(Val self, Val p_808) { return (J.T(out Val t270, (J.T(out Val t271, J.Get(self, N.awake, ref S[5351])) ? (Val)((J.Gn(self, N.howlT, ref S[5353]) > 0d)) : t271)) ? (Val)((Lib.Hypot((J.Xn(p_808, ref S[5360]) - J.Xn(J.Get(self, N.pos, ref S[5361]), ref S[5362])), (J.Zn(p_808, ref S[5363]) - J.Zn(J.Get(self, N.pos, ref S[5364]), ref S[5365]))) < 12d)) : t270);
}
public static Val Gloamhound_60_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[5366]), N.copy, ref S[5367], J.Get(self, N.home, ref S[5368]));
_ = J.Set(self, N.dazT, ref S[5369], 0d);
_ = J.Set(self, N.coolT, ref S[5370], 0d);
_ = J.Set(self, N.howlT, ref S[5371], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5372]), N.position, ref S[5373]), N.copy, ref S[5374], J.Get(self, N.pos, ref S[5375]));
_ = J.Set(J.Get(self, N.obj, ref S[5378]), N.visible, ref S[5379], !J.T(J.Get(self, N.dead, ref S[5377])));
if (J.T(J.Get(self, N.body, ref S[5380]))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[5383]), N.rotation, ref S[5384]), N.x, ref S[5385], 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5388]), N.position, ref S[5389]), N.y, ref S[5390], (-1d));
_ = J.Set(J.Get(self, N.shroud, ref S[5392]), N.visible, ref S[5393], true);
}
return default(Val);
}
public static Val Gloamhound_60_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[5394], J.X(J.Get(self, N.pos, ref S[5395]), ref S[5396]), (J.Yn(J.Get(self, N.pos, ref S[5397]), ref S[5398]) + 2.6d), J.Z(J.Get(self, N.pos, ref S[5399]), ref S[5400]));
}
public static Val Gloamhound_60_close(Val self) { _ = J.M(self, N.howl, ref S[5401]);
return default(Val);
}
public static Val Gloamhound_60_howl(Val self) { Val G_809 = J.Get(self, N.G, ref S[5402]);
_ = J.Set(self, N.dazT, ref S[5403], 0d);
_ = J.Set(self, N.took, ref S[5404], 0d);
_ = J.Set(self, N.coolT, ref S[5405], 3d);
_ = J.Set(self, N.howlT, ref S[5406], 0.8d);
if (J.NN(out Val t276, J.Get(G_809, N.wool, ref S[5407]))) { _ = J.M(t276, N.scare, ref S[5408], J.Get(self, N.pos, ref S[5409]), 12d, 1.2d); }
_ = J.M(self, N.ringOut, ref S[5410], J.M(J.Get(self, N.pos, ref S[5411]), N.clone, ref S[5412]), 9071359d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_809, N.shake, ref S[5413], 0.5d);
_ = M_input.rumble_8(0.8d, 0.5d, 400d);
_ = J.M(J.Get(G_809, N.ui, ref S[5414]), N.hint, ref S[5415], "It howls, and the flock scatters. Bring them back.", 3d);
return default(Val);
}
public static Val Gloamhound_60_update(Val self, Val dt_810) { if (J.T(J.Get(self, N.dead, ref S[5416]))) { _ = J.Set(J.Get(self, N.obj, ref S[5418]), N.visible, ref S[5419], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[5420], dt_810))) { if (J.T(J.Get(self, N.body, ref S[5421]))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[5424]), N.position, ref S[5425]), N.y, ref S[5426], (-1d));
}
return default(Val);
}
Val G_811 = J.Get(self, N.G, ref S[5427]);
Val pl_812 = J.Get(G_811, N.player, ref S[5428]);
Val p_813 = J.Get(self, N.pos, ref S[5429]);
_ = J.Set(self, N.coolT, ref S[5431], (J.Gn(self, N.coolT, ref S[5430]) - J.N(dt_810)));
_ = J.Set(self, N.howlT, ref S[5433], (J.Gn(self, N.howlT, ref S[5432]) - J.N(dt_810)));
_ = J.Set(J.Tmp(out Val t279, J.Get(J.Get(self, N.body, ref S[5434]), N.position, ref S[5435])), N.y, ref S[5440], (J.Yn(t279, ref S[5436]) + ((0d - J.Yn(J.Get(J.Get(self, N.body, ref S[5437]), N.position, ref S[5438]), ref S[5439])) * Lib.Min(1d, (J.N(dt_810) * 4d)))));
double near_814 = J.N(J.M(self, N.lumbsNear, ref S[5441], 5d));
bool fear_815 = (J.N(J.M(self, N.lumbsNear, ref S[5443], 10d)) > 0d);
if ((((J.Gn(self, N.dazT, ref S[5445]) <= 0d) && (J.Gn(self, N.coolT, ref S[5447]) <= 0d)) && (near_814 >= 3d))) { _ = J.Set(self, N.dazT, ref S[5448], HOUND_DAZ_59);
_ = J.Set(self, N.took, ref S[5449], 0d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5450]), N.clone, ref S[5451]), J.O(L0, 50d, 16773312d, 8d, 0.9d, 0.6d));
_ = J.M(G_811, N.hintOnce, ref S[5452], "wool-guard-open", "The lumbs' light burns its gloom away! Hit it now.", 5d);
}
if ((J.Gn(self, N.dazT, ref S[5454]) > 0d)) { _ = J.Set(self, N.dazT, ref S[5456], (J.Gn(self, N.dazT, ref S[5455]) - J.N(dt_810)));
if ((J.Gn(self, N.dazT, ref S[5458]) <= 0d)) { _ = J.M(self, N.howl, ref S[5459]);
}
}
_ = J.Set(J.Get(self, N.shroud, ref S[5463]), N.visible, ref S[5464], (J.Gn(self, N.dazT, ref S[5462]) <= 0d));
{ Arr t281 = J.It(J.Get(self, N.eyes, ref S[5465])); for (int it281 = 0; it281 < t281.n; it281++) { Val m_826 = t281.a[it281];
{ _ = J.M(J.Get(J.Get(m_826, N.material, ref S[5466]), N.color, ref S[5467]), N.setHex, ref S[5468], ((J.Gn(self, N.dazT, ref S[5470]) > 0d) ? 16769162d : 11569919d));
} } }
double dx_816 = (J.Xn(J.Get(pl_812, N.pos, ref S[5471]), ref S[5472]) - J.Xn(p_813, ref S[5473]));
double dz_817 = (J.Zn(J.Get(pl_812, N.pos, ref S[5474]), ref S[5475]) - J.Zn(p_813, ref S[5476]));
double d_818 = (J.T(out double t282, Lib.Hypot(dx_816, dz_817)) ? t282 : 1d);
double hx_819 = (J.Xn(J.Get(self, N.home, ref S[5477]), ref S[5478]) - J.Xn(p_813, ref S[5479]));
double hz_820 = (J.Zn(J.Get(self, N.home, ref S[5480]), ref S[5481]) - J.Zn(p_813, ref S[5482]));
double hd_821 = Lib.Hypot(hx_819, hz_820);
double vx_822 = 0d;
double vz_823 = 0d;
if (((J.Gn(self, N.dazT, ref S[5484]) <= 0d) && !fear_815)) { if (((d_818 < 18d) && (hd_821 < 14d))) { _ = (vx_822 = ((dx_816 / d_818) * 4.6d));
_ = (vz_823 = ((dz_817 / d_818) * 4.6d));
} else if ((hd_821 > 1d)) { _ = (vx_822 = ((hx_819 / hd_821) * 3d));
_ = (vz_823 = ((hz_820 / hd_821) * 3d));
}

}
if ((d_818 < 3.2d)) { _ = (vx_822 = (vz_823 = 0d));
}
_ = J.Set(p_813, N.x, ref S[5486], (J.Xn(p_813, ref S[5485]) + (vx_822 * J.N(dt_810))));
_ = J.Set(p_813, N.z, ref S[5488], (J.Zn(p_813, ref S[5487]) + (vz_823 * J.N(dt_810))));
double gy_824 = M_world.groundAt_144(J.Xn(p_813, ref S[5489]), J.Zn(p_813, ref S[5490]), (J.Yn(p_813, ref S[5491]) + 3d));
if ((gy_824 > (-double.PositiveInfinity))) { _ = J.Set(p_813, N.y, ref S[5492], gy_824);
}
double want_825 = Lib.Atan2((J.T(out double t283, vx_822) ? t283 : dx_816), (J.T(out double t284, vz_823) ? t284 : dz_817));
_ = J.Set(self, N.yaw, ref S[5496], (J.Gn(self, N.yaw, ref S[5493]) + (Lib.Atan2(Lib.Sin((want_825 - J.Gn(self, N.yaw, ref S[5494]))), Lib.Cos((want_825 - J.Gn(self, N.yaw, ref S[5495])))) * Lib.Min(1d, (J.N(dt_810) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[5500]), N.rotation, ref S[5501]), N.y, ref S[5502], J.Get(self, N.yaw, ref S[5499]));
_ = J.Set(self, N.step, ref S[5504], J.Add(J.Get(self, N.step, ref S[5503]), (Val)(((J.N(dt_810) * Lib.Hypot(vx_822, vz_823)) * 1.6d))));
_ = J.M(J.Get(self, N.legs, ref S[5505]), N.forEach, ref S[5506], J.F2((_274, g_827, i_828) => { _ = J.Set(J.Get(g_827, N.rotation, ref S[5509]), N.x, ref S[5510], (Lib.Sin(J.N(J.Add(J.Get(self, N.step, ref S[5508]), (Val)(((J.N(i_828) % 2d) * Math.PI))))) * 0.5d));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5515]), N.rotation, ref S[5516]), N.x, ref S[5517], (((J.Gn(self, N.dazT, ref S[5514]) > 0d) || fear_815) ? (-0.18d) : 0d));
_ = J.Set(J.Get(J.Get(self, N.head, ref S[5522]), N.position, ref S[5523]), N.y, ref S[5524], (((J.Gn(self, N.dazT, ref S[5521]) > 0d) || fear_815) ? 2.6d : 3.2d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5525]), N.position, ref S[5526]), N.copy, ref S[5527], p_813);
if (((((J.Gn(self, N.dazT, ref S[5529]) <= 0d) && !fear_815) && (d_818 > 6d)) && (J.Set(self, N.shotT, ref S[5533], (J.Gn(self, N.shotT, ref S[5532]) - J.N(dt_810))) <= 0d))) { _ = J.Set(self, N.shotT, ref S[5534], 2.8d);
_ = J.M(self, N.shoot, ref S[5535], (Val)new Three.Vector3(J.X(p_813, ref S[5536]), (J.Yn(p_813, ref S[5537]) + 3.4d), J.Z(p_813, ref S[5538])), (Val)new Three.Vector3((J.Xn(J.Get(pl_812, N.pos, ref S[5539]), ref S[5540]) + (J.Xn(J.Get(pl_812, N.vel, ref S[5541]), ref S[5542]) * 0.4d)), (J.Yn(J.Get(pl_812, N.pos, ref S[5543]), ref S[5544]) + 0.8d), (J.Zn(J.Get(pl_812, N.pos, ref S[5545]), ref S[5546]) + (J.Zn(J.Get(pl_812, N.vel, ref S[5547]), ref S[5548]) * 0.4d))), 15d, 9071359d, 0.3d);
}
if ((J.Gn(self, N.dazT, ref S[5550]) <= 0d)) { _ = J.M(self, N.touch, ref S[5551], 2.8d, 4d);
}
if (((Lib.Random() < (J.N(dt_810) * 8d)) && (J.Gn(self, N.dazT, ref S[5553]) <= 0d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5554], (J.Xn(p_813, ref S[5555]) + ((Lib.Random() - 0.5d) * 3d)), ((J.Yn(p_813, ref S[5556]) + 1d) + (Lib.Random() * 3d)), (J.Zn(p_813, ref S[5557]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 1d, 0d), J.O(L6, 4864618d, 0.8d, 0.7d));
}
return default(Val);
}
public static Val Gloamhound_60_fireAt(Val self, Val pos_829, Val r_830) { if ((!J.T(J.Get(self, N.awake, ref S[5558])) || (J.N(J.M(pos_829, N.distanceTo, ref S[5561], J.M(self, N.hitSphere, ref S[5562]))) > J.N(J.Add((Val)(2.8d), r_830))))) { return (Val)(false);
}
if ((J.Gn(self, N.dazT, ref S[5564]) > 0d)) { _ = J.M(self, N.hurt, ref S[5565], 1d, J.M(pos_829, N.clone, ref S[5566]));
} else { _ = J.M(self, N.clang, ref S[5567], J.M(pos_829, N.clone, ref S[5568]));
}
return (Val)(true);
}
public static Val Gloamhound_60_waterAt(Val self) { return (Val)(false);
}
public static Val Gloamhound_60_pound(Val self, Val q_831) { if (((J.Gn(self, N.dazT, ref S[5570]) > 0d) && (Lib.Hypot((J.Xn(q_831, ref S[5577]) - J.Xn(J.Get(self, N.pos, ref S[5578]), ref S[5579])), (J.Zn(q_831, ref S[5580]) - J.Zn(J.Get(self, N.pos, ref S[5581]), ref S[5582]))) < 5d))) { _ = J.M(self, N.hurt, ref S[5583], 2d, J.M(q_831, N.clone, ref S[5584]));
}
return default(Val);
}
public static Val Gloamhound_60_solidHit(Val self, Val pos_832) { return (J.T(out Val t289, J.Get(self, N.awake, ref S[5585])) ? (Val)((J.N(J.M(pos_832, N.distanceTo, ref S[5588], J.M(self, N.hitSphere, ref S[5589]))) < 2.4d)) : t289);
}
public static Val Gloamhound_60_targets(Val self, Val consider_833, Val wantFire_834, Val wantWater_835) { if (!J.T(J.Get(self, N.awake, ref S[5590]))) { return default(Val);
}
Val k_836 = J.Get(J.Get(J.Get(self, N.G, ref S[5591]), N.spells, ref S[5592]), N.kind, ref S[5593]);
if (((J.T(wantFire_834) || J.Eq(k_836, (Val)("ember"))) && (J.Gn(self, N.dazT, ref S[5595]) > 0d))) { _ = J.C(consider_833, J.M(J.M(self, N.hitSphere, ref S[5596]), N.clone, ref S[5597]), 0.5d);
}
if (((J.T(wantWater_835) || J.Eq(k_836, (Val)("tide"))) && (J.Gn(self, N.dazT, ref S[5599]) <= 0d))) { Val pl_837 = J.Get(J.Get(J.Get(self, N.G, ref S[5600]), N.player, ref S[5601]), N.pos, ref S[5602]);
Val f_838 = J.M(v3b_31, N.set, ref S[5603], J.X(J.Get(self, N.pos, ref S[5604]), ref S[5605]), (J.Yn(J.Get(self, N.pos, ref S[5606]), ref S[5607]) + 0.3d), J.Z(J.Get(self, N.pos, ref S[5608]), ref S[5609]));
if ((Lib.Hypot((J.Xn(f_838, ref S[5614]) - J.Xn(pl_837, ref S[5615])), (J.Zn(f_838, ref S[5616]) - J.Zn(pl_837, ref S[5617]))) < 14d)) { _ = J.C(consider_833, J.M(J.M(f_838, N.clone, ref S[5618]), N.add, ref S[5619], J.M(J.M(J.M(v3_30, N.set, ref S[5620], (J.Xn(pl_837, ref S[5621]) - J.Xn(f_838, ref S[5622])), 0d, (J.Zn(pl_837, ref S[5623]) - J.Zn(f_838, ref S[5624]))), N.normalize, ref S[5625]), N.multiplyScalar, ref S[5626], 2.4d)), 0.4d);
}
}
return default(Val);
}
public static Val Millwheel_61_ctor(Val self, Val G_839) { Val stone_842 = default(Val);
Val water_844 = default(Val);
_ = Guardian_35_ctor(self, G_839, "weir", "the Millwheel", "weir", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[5627], "heart26");
_ = J.Set(self, N.intro, ref S[5628], "It turns the water of the whole hill");
_ = J.Set(self, N.hint, ref S[5629], "Its paddles throw off every blow while the water turns it. Dam both of its channels with Terra.");
_ = J.Set(self, N.home, ref S[5634], M_world.P_147((Val)("weir"), J.Xn(J.Get(M_world.WF_92, N.guard, ref S[5630]), ref S[5631]), J.Zn(J.Get(M_world.WF_92, N.guard, ref S[5632]), ref S[5633]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[5635]), N.copy, ref S[5636], J.Get(self, N.home, ref S[5637]));
_ = J.Set(self, N.spin, ref S[5638], 1d);
_ = J.Set(self, N.openT, ref S[5639], 0d);
_ = J.Set(self, N.kick, ref S[5640], 0d);
_ = J.Set(self, N.shotT, ref S[5641], 2.4d);
_ = J.Set(self, N.ringT, ref S[5642], 6d);
_ = J.Set(self, N.ang, ref S[5643], 0d);
Val L_840(double c_847) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_847, true)));
Val wood_841 = L_840(6965802d);
stone_842 = L_840(9080456d);
Val moss_843 = L_840(4880954d);
water_844 = (Val)new Three.MeshLambertMaterial(J.O(L25, 5941480d, 1194586d, true, 0.85d, Three.DoubleSide));
Val add_845(Val par_848, Val geo_849, Val mat_850, double x_851, double y_852, Val z_853) { Val m_854 = (Val)new Three.Mesh(geo_849, mat_850);
_ = J.M(J.Get(m_854, N.position, ref S[5644]), N.set, ref S[5645], x_851, y_852, z_853);
_ = J.Set(m_854, N.castShadow, ref S[5646], true);
_ = J.M(par_848, N.add, ref S[5647], m_854);
return m_854;
}
Val o_846 = J.Get(self, N.obj, ref S[5648]);
_ = J.Set(self, N.wheel, ref S[5649], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.wheel, ref S[5652]), N.position, ref S[5653]), N.y, ref S[5654], 4.6d);
_ = J.M(o_846, N.add, ref S[5655], J.Get(self, N.wheel, ref S[5656]));
{ Arr t291 = (kept126 ??= J.It(J.A((-0.9d), 0.9d))); for (int it291 = 0; it291 < t291.n; it291++) { Val zz_855 = t291.a[it291];
{ _ = add_845(J.Get(self, N.wheel, ref S[5657]), (Val)new Three.TorusGeometry(3.4d, 0.22d, 6d, 24d), wood_841, 0d, 0d, zz_855);
} } }
{ double k_856 = 0d;
for (; (k_856 < 12d); k_856++) { { double a_857 = (((k_856 / 12d) * Math.PI) * 2d);
Val pad_858 = add_845(J.Get(self, N.wheel, ref S[5658]), (Val)new Three.BoxGeometry(1.3d, 0.16d, 2d), wood_841, (Lib.Cos(a_857) * 3.5d), (Lib.Sin(a_857) * 3.5d), (Val)(0d));
_ = J.Set(J.Get(pad_858, N.rotation, ref S[5660]), N.z, ref S[5661], a_857);
if (((k_856 % 2d) == 0d)) { Val sp_859 = add_845(J.Get(self, N.wheel, ref S[5662]), (Val)new Three.BoxGeometry(3.4d, 0.18d, 0.18d), wood_841, (Lib.Cos(a_857) * 1.7d), (Lib.Sin(a_857) * 1.7d), (Val)(0d));
_ = J.Set(J.Get(sp_859, N.rotation, ref S[5664]), N.z, ref S[5665], a_857);
}
} } }
_ = J.Set(J.Get(add_845(J.Get(self, N.wheel, ref S[5668]), (Val)new Three.CylinderGeometry(0.9d, 0.9d, 2.2d, 10d), moss_843, 0d, 0d, (Val)(0d)), N.rotation, ref S[5669]), N.x, ref S[5670], (Math.PI / 2d));
_ = J.Set(self, N.eyes, ref S[5671], J.A());
{ Arr t295 = (kept127 ??= J.It(J.A((-1.12d), 1.12d))); for (int it295 = 0; it295 < t295.n; it295++) { Val zz_860 = t295.a[it295];
{ { Arr t296 = (kept128 ??= J.It(J.A((-1d), 1d))); for (int it296 = 0; it296 < t296.n; it296++) { Val e_861 = t296.a[it296];
{ Val m_862 = add_845(o_846, (Val)new Three.SphereGeometry(0.2d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10152191d)), (J.N(e_861) * 0.38d), 4.85d, zz_860);
_ = J.M(J.Get(self, N.eyes, ref S[5672]), N.push, ref S[5673], m_862);
} } }
} } }
{ Arr t297 = (kept129 ??= J.It(J.A((-1.5d), 1.5d))); for (int it297 = 0; it297 < t297.n; it297++) { Val zz_863 = t297.a[it297];
{ _ = add_845(o_846, (Val)new Three.BoxGeometry(0.5d, 4.8d, 0.5d), stone_842, 0d, 2.4d, zz_863);
_ = add_845(o_846, (Val)new Three.BoxGeometry(2.6d, 0.5d, 0.6d), stone_842, 0d, 0.25d, zz_863);
} } }
_ = J.Set(self, N.chans, ref S[5736], J.M(J.A((-1d), 1d), N.map, ref S[5674], J.F1((_283, e_864) => { Val loc_865(double x_879, double y_880) => J.M(J.M(J.M(J.Get(self, N.home, ref S[5675]), N.clone, ref S[5676]), N.add, ref S[5677], J.M(v3_30, N.set, ref S[5678], (x_879 * J.N(e_864)), 0d, 0d)), N.setY, ref S[5679], (M_world.groundAt_144((J.Xn(J.Get(self, N.home, ref S[5680]), ref S[5681]) + (x_879 * J.N(e_864))), J.Zn(J.Get(self, N.home, ref S[5682]), ref S[5683]), (J.Yn(J.Get(self, N.home, ref S[5684]), ref S[5685]) + 6d)) + y_880));
Val basin_866 = loc_865(11.5d, 0d);
Val dam_867 = loc_865(8.6d, 0d);
Val tower_868 = loc_865(4.2d, 0d);
Val g_869 = lvl_34((Val)new Three.Group(), (Val)("weir"));
_ = J.M(J.Get(G_839, N.scene, ref S[5686]), N.add, ref S[5687], g_869);
Val b_870 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 1.7d, 0.8d, 12d), stone_842);
_ = J.M(J.M(J.Get(b_870, N.position, ref S[5688]), N.copy, ref S[5689], basin_866), N.setY, ref S[5690], (J.Yn(basin_866, ref S[5691]) + 0.4d));
_ = J.M(g_869, N.add, ref S[5692], b_870);
Val bw_871 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.3d, 12d), water_844);
_ = J.Set(J.Get(bw_871, N.rotation, ref S[5694]), N.x, ref S[5695], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(bw_871, N.position, ref S[5696]), N.copy, ref S[5697], basin_866), N.setY, ref S[5698], (J.Yn(basin_866, ref S[5699]) + 0.75d));
_ = J.M(g_869, N.add, ref S[5700], bw_871);
double len_872 = J.N(J.M(basin_866, N.distanceTo, ref S[5701], tower_868));
Val mid_873 = J.M(J.M(basin_866, N.clone, ref S[5702]), N.lerp, ref S[5703], tower_868, 0.5d);
Val tr_874 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(len_872, 0.5d, 1.9d), stone_842);
_ = J.M(J.M(J.Get(tr_874, N.position, ref S[5704]), N.copy, ref S[5705], mid_873), N.setY, ref S[5706], (J.Yn(mid_873, ref S[5707]) + 0.05d));
_ = J.M(g_869, N.add, ref S[5708], tr_874);
Val wm_875 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(len_872, 0.14d, 1.3d), water_844);
_ = J.M(J.M(J.Get(wm_875, N.position, ref S[5709]), N.copy, ref S[5710], mid_873), N.setY, ref S[5711], (J.Yn(mid_873, ref S[5712]) + 0.34d));
_ = J.M(g_869, N.add, ref S[5713], wm_875);
Val tw_876 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 9d, 1.6d), stone_842);
_ = J.M(J.M(J.Get(tw_876, N.position, ref S[5714]), N.copy, ref S[5715], tower_868), N.setY, ref S[5716], (J.Yn(tower_868, ref S[5717]) + 4.5d));
_ = J.M(g_869, N.add, ref S[5718], tw_876);
_ = J.M(M_world.colliders_154, N.push, ref S[5719], J.O(L26, J.X(tower_868, ref S[5720]), J.Z(tower_868, ref S[5721]), 1.1d, (J.Yn(tower_868, ref S[5722]) + 9d)));
Val spout_877 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.6d, 0.35d, 1.1d), stone_842);
_ = J.M(J.M(J.Get(spout_877, N.position, ref S[5723]), N.copy, ref S[5724], tower_868), N.add, ref S[5725], J.M(v3_30, N.set, ref S[5726], ((-J.N(e_864)) * 1.6d), 8.7d, 0d));
_ = J.M(g_869, N.add, ref S[5727], spout_877);
Val fall_878 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1.2d), water_844);
_ = J.M(J.M(J.Get(fall_878, N.position, ref S[5728]), N.copy, ref S[5729], tower_868), N.add, ref S[5730], J.M(v3_30, N.set, ref S[5731], ((-J.N(e_864)) * 2.8d), 8d, 0d));
_ = J.Set(J.Get(fall_878, N.rotation, ref S[5733]), N.y, ref S[5734], (Math.PI / 2d));
_ = J.M(g_869, N.add, ref S[5735], fall_878);
return J.O(L27, e_864, basin_866, dam_867, tower_868, wm_875, fall_878, 1d);
})));
{ Arr t300 = (kept130 ??= J.It(J.A((-1.5d), 1.5d))); for (int it300 = 0; it300 < t300.n; it300++) { Val z_881 = t300.a[it300];
{ _ = J.M(M_world.colliders_154, N.push, ref S[5737], J.O(L26, J.X(J.Get(self, N.home, ref S[5738]), ref S[5739]), J.Add(J.Z(J.Get(self, N.home, ref S[5740]), ref S[5741]), z_881), 0.5d, (J.Yn(J.Get(self, N.home, ref S[5742]), ref S[5743]) + 4.8d)));
} } }
_ = J.M(self, N.sleepPose, ref S[5744]);
return default(Val);
}
public static Val Millwheel_61_dammed(Val self, Val c_882) { Val ps_883 = (J.T(out Val t301, (J.NN(out Val t302, J.Get(J.Get(self, N.G, ref S[5745]), N.spells, ref S[5746])) ? J.Get(t302, N.pillars, ref S[5747]) : default(Val))) ? t301 : J.A());
return (J.T(out Val t303, J.M(ps_883, N.find, ref S[5748], J.F1((_286, p_884) => (Val)((((J.Gn(p_884, N.life, ref S[5750]) > 0d) && (Lib.Hypot((J.Xn(p_884, ref S[5758]) - J.Xn(J.Get(c_882, N.dam, ref S[5759]), ref S[5760])), (J.Zn(p_884, ref S[5761]) - J.Zn(J.Get(c_882, N.dam, ref S[5762]), ref S[5763]))) < (J.Gn(p_884, N.r, ref S[5764]) + 0.5d))) && (Math.Abs((J.N(J.Get(p_884, N.@base, ref S[5768])) - J.Yn(J.Get(c_882, N.dam, ref S[5769]), ref S[5770]))) < 3d)))))) ? t303 : Val.Null);
}
public static Val Millwheel_61_get_open(Val self) { return (J.T(out Val t305, J.Get(self, N.awake, ref S[5771])) ? (Val)((J.N(J.Get(self, N.spin, ref S[5773])) < 0.15d)) : t305);
}
public static Val Millwheel_61_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[5774]), N.copy, ref S[5775], J.Get(self, N.home, ref S[5776]));
_ = J.Set(self, N.spin, ref S[5777], 1d);
_ = J.Set(self, N.openT, ref S[5778], 0d);
_ = J.Set(self, N.kick, ref S[5779], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5780]), N.position, ref S[5781]), N.copy, ref S[5782], J.Get(self, N.pos, ref S[5783]));
_ = J.Set(J.Get(self, N.obj, ref S[5786]), N.visible, ref S[5787], !J.T(J.Get(self, N.dead, ref S[5785])));
{ Arr t307 = J.It((J.T(out Val t308, J.Get(self, N.chans, ref S[5788])) ? t308 : J.A())); for (int it307 = 0; it307 < t307.n; it307++) { Val c_885 = t307.a[it307];
{ _ = J.Set(J.Get(c_885, N.water, ref S[5794]), N.visible, ref S[5795], J.Set(J.Get(c_885, N.fall, ref S[5792]), N.visible, ref S[5793], !J.T(J.Get(self, N.dead, ref S[5791]))));
} } }
return default(Val);
}
public static Val Millwheel_61_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[5796], J.X(J.Get(self, N.pos, ref S[5797]), ref S[5798]), (J.Yn(J.Get(self, N.pos, ref S[5799]), ref S[5800]) + 4.6d), J.Z(J.Get(self, N.pos, ref S[5801]), ref S[5802]));
}
public static Val Millwheel_61_close(Val self) { _ = J.M(self, N.heave, ref S[5803]);
return default(Val);
}
public static Val Millwheel_61_heave(Val self) { Val G_886 = J.Get(self, N.G, ref S[5804]);
{ Arr t311 = J.It(J.Get(self, N.chans, ref S[5805])); for (int it311 = 0; it311 < t311.n; it311++) { Val c_887 = t311.a[it311];
{ Val p_888 = J.M(self, N.dammed, ref S[5806], c_887);
if (J.T(p_888)) { _ = J.Set(p_888, N.life, ref S[5807], 0.05d);
}
} } }
_ = J.Set(self, N.openT, ref S[5808], 0d);
_ = J.Set(self, N.took, ref S[5809], 0d);
_ = J.Set(self, N.kick, ref S[5810], 1.2d);
_ = J.M(self, N.ringOut, ref S[5811], J.M(J.Get(self, N.pos, ref S[5812]), N.clone, ref S[5813]), 6994152d, 9d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_886, N.shake, ref S[5814], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_886, N.ui, ref S[5815]), N.hint, ref S[5816], "It heaves, and the dams crumble. The water turns it again.", 3d);
return default(Val);
}
public static Val Millwheel_61_update(Val self, Val dt_889) { if (J.T(J.Get(self, N.dead, ref S[5817]))) { _ = J.Set(J.Get(self, N.obj, ref S[5819]), N.visible, ref S[5820], false);
{ Arr t313 = J.It(J.Get(self, N.chans, ref S[5821])); for (int it313 = 0; it313 < t313.n; it313++) { Val c_896 = t313.a[it313];
{ _ = J.Set(J.Get(c_896, N.water, ref S[5826]), N.visible, ref S[5827], J.Set(J.Get(c_896, N.fall, ref S[5824]), N.visible, ref S[5825], false));
} } }
}
Val G_890 = J.Get(self, N.G, ref S[5828]);
bool here_891 = J.Eq(J.Get(G_890, N.level, ref S[5829]), (Val)("weir"));
if ((here_891 && J.T(J.Get(self, N.chans, ref S[5830])))) { Val n_897 = (Val)(0d);
{ Arr t316 = J.It(J.Get(self, N.chans, ref S[5831])); for (int it316 = 0; it316 < t316.n; it316++) { Val c_899 = t316.a[it316];
{ _ = J.Set(c_899, N.flow, ref S[5833], (J.T(J.M(self, N.dammed, ref S[5832], c_899)) ? 0d : 1d));
_ = (n_897 = J.Add(n_897, J.Get(c_899, N.flow, ref S[5834])));
_ = J.Set(J.Get(c_899, N.water, ref S[5839]), N.visible, ref S[5840], ((J.N(J.Get(c_899, N.flow, ref S[5837])) > 0d) && !J.T(J.Get(self, N.dead, ref S[5838]))));
_ = J.Set(J.Get(c_899, N.fall, ref S[5844]), N.visible, ref S[5845], J.Get(J.Get(c_899, N.water, ref S[5842]), N.visible, ref S[5843]));
_ = J.Set(J.Get(J.Get(c_899, N.fall, ref S[5850]), N.scale, ref S[5851]), N.y, ref S[5852], (1d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_890, N.time, ref S[5848])) * 13d)), J.Get(c_899, N.e, ref S[5849])))) * 0.05d)));
} } }
_ = J.Set(self, N.kick, ref S[5854], Lib.Max(0d, (J.N(J.Get(self, N.kick, ref S[5853])) - J.N(dt_889))));
double want_898 = Lib.Max((J.N(n_897) / 2d), ((J.N(J.Get(self, N.kick, ref S[5856])) > 0d) ? 1d : 0d));
_ = J.Set(self, N.spin, ref S[5859], J.Add(J.Get(self, N.spin, ref S[5857]), (Val)(Lib.Max(((-J.N(dt_889)) * 1.2d), Lib.Min((J.N(dt_889) * 2d), (want_898 - J.N(J.Get(self, N.spin, ref S[5858]))))))));
_ = J.Set(self, N.ang, ref S[5862], (J.Gn(self, N.ang, ref S[5860]) + ((J.N(J.Get(self, N.spin, ref S[5861])) * J.N(dt_889)) * 2.2d)));
_ = J.Set(J.Get(J.Get(self, N.wheel, ref S[5866]), N.rotation, ref S[5867]), N.z, ref S[5868], J.Get(self, N.ang, ref S[5865]));
}
if (!J.T(J.M(self, N.tick, ref S[5869], dt_889))) { return default(Val);
}
Val pl_892 = J.Get(G_890, N.player, ref S[5870]);
Val p_893 = J.Get(self, N.pos, ref S[5871]);
double d_894 = Lib.Hypot((J.Xn(J.Get(pl_892, N.pos, ref S[5872]), ref S[5873]) - J.Xn(p_893, ref S[5874])), (J.Zn(J.Get(pl_892, N.pos, ref S[5875]), ref S[5876]) - J.Zn(p_893, ref S[5877])));
bool open_895 = (J.N(J.Get(self, N.spin, ref S[5879])) < 0.15d);
{ Arr t322 = J.It(J.Get(self, N.eyes, ref S[5880])); for (int it322 = 0; it322 < t322.n; it322++) { Val m_900 = t322.a[it322];
{ _ = J.M(J.Get(J.Get(m_900, N.material, ref S[5881]), N.color, ref S[5882]), N.setHex, ref S[5883], (open_895 ? 16765562d : 10152191d));
} } }
if (open_895) { _ = J.Set(self, N.openT, ref S[5885], J.Add(J.Get(self, N.openT, ref S[5884]), dt_889));
_ = J.M(G_890, N.hintOnce, ref S[5886], "weir-guard-open", "It has stopped! Ember now, or a ground pound beside it.", 5d);
if ((J.Gn(self, N.openT, ref S[5888]) > MILL_OPEN_58)) { _ = J.M(self, N.heave, ref S[5889]);
}
} else { _ = J.Set(self, N.openT, ref S[5890], 0d);
if ((J.Set(self, N.shotT, ref S[5894], (J.Gn(self, N.shotT, ref S[5893]) - J.N(dt_889))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[5895], 2.3d);
_ = J.M(self, N.shoot, ref S[5896], (Val)new Three.Vector3(J.X(p_893, ref S[5897]), (J.Yn(p_893, ref S[5898]) + 8.2d), J.Z(p_893, ref S[5899])), (Val)new Three.Vector3((J.Xn(J.Get(pl_892, N.pos, ref S[5900]), ref S[5901]) + (J.Xn(J.Get(pl_892, N.vel, ref S[5902]), ref S[5903]) * 0.4d)), (J.Yn(J.Get(pl_892, N.pos, ref S[5904]), ref S[5905]) + 0.8d), (J.Zn(J.Get(pl_892, N.pos, ref S[5906]), ref S[5907]) + (J.Zn(J.Get(pl_892, N.vel, ref S[5908]), ref S[5909]) * 0.4d))), 15d, 5943536d, 0.4d);
}
if ((J.Set(self, N.ringT, ref S[5913], (J.N(J.Get(self, N.ringT, ref S[5912])) - J.N(dt_889))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[5914], ((d_894 < 10d) ? 4.5d : 7d));
_ = J.M(self, N.ringOut, ref S[5915], J.M(p_893, N.clone, ref S[5916]), 6994152d, 8d);
}
{ Arr t323 = J.It(J.Get(self, N.chans, ref S[5917])); for (int it323 = 0; it323 < t323.n; it323++) { Val c_901 = t323.a[it323];
{ if ((J.T(J.Get(c_901, N.flow, ref S[5918])) && (Lib.Random() < (J.N(dt_889) * 14d)))) { _ = M_fx.spawn_19(J.M(J.M(v3_30, N.copy, ref S[5919], p_893), N.add, ref S[5920], J.M(v3b_31, N.set, ref S[5921], ((-J.N(J.Get(c_901, N.e, ref S[5922]))) * 1.4d), 7.6d, ((Lib.Random() - 0.5d) * 1.4d))), J.O(L5, (((-J.N(J.Get(c_901, N.e, ref S[5923]))) * 2d) + ((Lib.Random() - 0.5d) * 3d)), (1d + (Lib.Random() * 2d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L6, 14216959d, 0.6d, 0.35d));
}
} } }
}
_ = J.M(self, N.touch, ref S[5924], 3d, 8.4d);
return default(Val);
}
public static Val Millwheel_61_fireAt(Val self, Val pos_902, Val r_903) { if ((!J.T(J.Get(self, N.awake, ref S[5925])) || (J.N(J.M(pos_902, N.distanceTo, ref S[5928], J.M(self, N.hitSphere, ref S[5929]))) > J.N(J.Add((Val)(3.6d), r_903))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[5930]))) { _ = J.M(self, N.hurt, ref S[5931], 1d, J.M(pos_902, N.clone, ref S[5932]));
} else { _ = J.M(self, N.clang, ref S[5933], J.M(pos_902, N.clone, ref S[5934]));
}
return (Val)(true);
}
public static Val Millwheel_61_waterAt(Val self, Val pos_904, Val r_905) { if ((!J.T(J.Get(self, N.awake, ref S[5935])) || (J.N(J.M(pos_904, N.distanceTo, ref S[5938], J.M(self, N.hitSphere, ref S[5939]))) > J.N(J.Add((Val)(3.6d), r_905))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[5940]))) { _ = J.Set(self, N.kick, ref S[5941], 2.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5942]), N.ui, ref S[5943]), N.hint, ref S[5944], "Water turns it again! Not water.", 3d);
}
return (Val)(true);
}
public static Val Millwheel_61_pound(Val self, Val p_906) { if ((J.T(J.Get(self, N.open, ref S[5945])) && (Lib.Hypot((J.Xn(p_906, ref S[5952]) - J.Xn(J.Get(self, N.pos, ref S[5953]), ref S[5954])), (J.Zn(p_906, ref S[5955]) - J.Zn(J.Get(self, N.pos, ref S[5956]), ref S[5957]))) < 5.2d))) { _ = J.M(self, N.hurt, ref S[5958], 2d, J.M(p_906, N.clone, ref S[5959]));
}
return default(Val);
}
public static Val Millwheel_61_solidHit(Val self, Val pos_907) { return (J.T(out Val t324, J.Get(self, N.awake, ref S[5960])) ? (Val)((J.N(J.M(pos_907, N.distanceTo, ref S[5963], J.M(self, N.hitSphere, ref S[5964]))) < 3.2d)) : t324);
}
public static Val Millwheel_61_targets(Val self, Val consider_908, Val wantFire_909) { if (!J.T(J.Get(self, N.awake, ref S[5965]))) { return default(Val);
}
Val k_910 = J.Get(J.Get(J.Get(self, N.G, ref S[5966]), N.spells, ref S[5967]), N.kind, ref S[5968]);
Val pl_911 = J.Get(J.Get(J.Get(self, N.G, ref S[5969]), N.player, ref S[5970]), N.pos, ref S[5971]);
if (((J.T(wantFire_909) || J.Eq(k_910, (Val)("ember"))) && J.T(J.Get(self, N.open, ref S[5972])))) { _ = J.C(consider_908, J.M(J.M(self, N.hitSphere, ref S[5973]), N.clone, ref S[5974]), 0.5d);
}
if (J.Eq(k_910, (Val)("terra"))) { { Arr t325 = J.It(J.Get(self, N.chans, ref S[5975])); for (int it325 = 0; it325 < t325.n; it325++) { Val c_912 = t325.a[it325];
{ double dd_913 = Lib.Hypot((J.Xn(J.Get(c_912, N.dam, ref S[5976]), ref S[5977]) - J.Xn(pl_911, ref S[5978])), (J.Zn(J.Get(c_912, N.dam, ref S[5979]), ref S[5980]) - J.Zn(pl_911, ref S[5981])));
if (((!J.T(J.M(self, N.dammed, ref S[5982], c_912)) && (dd_913 > 1.2d)) && (dd_913 < 8d))) { _ = J.C(consider_908, J.M(J.Get(c_912, N.dam, ref S[5983]), N.clone, ref S[5984]), 0.35d);
}
} } }
}
return default(Val);
}
public static Val Hauler_63_ctor(Val self, Val G_914) { _ = Guardian_35_ctor(self, G_914, "trun", "the Old Hauler", "trun", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[5985], "heart28");
_ = J.Set(self, N.intro, ref S[5986], "It runs its loop and will not stop");
_ = J.Set(self, N.hint, ref S[5987], "Its iron plate turns every blow, and nothing stops it head on. Raise a Terra pillar on its rails.");
_ = J.Set(self, N.home, ref S[5992], M_world.P_147((Val)("trun"), J.Xn(J.Get(M_world.TR_95, N.guard, ref S[5988]), ref S[5989]), J.Zn(J.Get(M_world.TR_95, N.guard, ref S[5990]), ref S[5991]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[5993]), N.copy, ref S[5994], J.Get(self, N.home, ref S[5995]));
_ = J.Set(self, N.R, ref S[5997], (J.Gn(M_world.TR_95, N.loopR, ref S[5996]) * 1.6d));
_ = J.Set(self, N.a, ref S[5998], 0d);
_ = J.Set(self, N.spd, ref S[5999], 0d);
_ = J.Set(self, N.offT, ref S[6000], 0d);
_ = J.Set(self, N.shotT, ref S[6001], 2.5d);
_ = J.Set(self, N.ringT, ref S[6002], 5d);
_ = J.Set(self, N.tip, ref S[6003], 0d);
Val L_915(double c_923) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_923, true)));
Val iron_916 = L_915(3816004d);
Val rust_917 = L_915(9062960d);
Val brass_918 = L_915(13148240d);
Val dark_919 = L_915(1973282d);
Val add_920(Val par_924, Val geo_925, Val mat_926, Val x_927, Val y_928, Val z_929) { Val m_930 = (Val)new Three.Mesh(geo_925, mat_926);
_ = J.M(J.Get(m_930, N.position, ref S[6004]), N.set, ref S[6005], x_927, y_928, z_929);
_ = J.Set(m_930, N.castShadow, ref S[6006], true);
_ = J.M(par_924, N.add, ref S[6007], m_930);
return m_930;
}
Val o_921 = J.Get(self, N.obj, ref S[6008]);
Val b_922 = J.Set(self, N.body, ref S[6009], (Val)new Three.Group());
_ = J.M(o_921, N.add, ref S[6010], b_922);
{ Val q_931 = J.M(M_beasts.BEASTS_24, N.hauler, ref S[6011], b_922);
_ = J.Set(self, N.chim, ref S[6013], J.Get(q_931, N.chim, ref S[6012]));
_ = J.Set(self, N.wheels, ref S[6015], J.Get(q_931, N.wheels, ref S[6014]));
_ = J.Set(self, N.eyes, ref S[6017], J.Get(q_931, N.eyes, ref S[6016]));
}
_ = J.Set(self, N.fire, ref S[6018], M_fx.glowSprite_24((Val)(16747056d), 3d, 0.9d));
_ = J.M(J.Get(J.Get(self, N.fire, ref S[6019]), N.position, ref S[6020]), N.set, ref S[6021], 0d, 1.6d, (-2.7d));
_ = J.M(b_922, N.add, ref S[6022], J.Get(self, N.fire, ref S[6023]));
{ Val g_932 = lvl_34((Val)new Three.Group(), (Val)("trun"));
_ = J.M(J.Get(G_914, N.scene, ref S[6024]), N.add, ref S[6025], g_932);
double n_933 = 44d;
Val sg_934 = (Val)new Three.BoxGeometry(2d, 0.16d, 0.5d);
Val rg_935 = (Val)new Three.BoxGeometry(0.13d, 0.14d, 1d);
{ double k_936 = 0d;
for (; (k_936 < n_933); k_936++) { { double a_937 = (((k_936 / n_933) * Math.PI) * 2d);
double x_938 = (J.Xn(J.Get(self, N.home, ref S[6026]), ref S[6027]) + (Lib.Cos(a_937) * J.N(J.Get(self, N.R, ref S[6028]))));
double z_939 = (J.Zn(J.Get(self, N.home, ref S[6029]), ref S[6030]) + (Lib.Sin(a_937) * J.N(J.Get(self, N.R, ref S[6031]))));
double y_940 = (M_world.groundAt_144(x_938, z_939, (J.Yn(J.Get(self, N.home, ref S[6032]), ref S[6033]) + 4d)) + 0.23d);
Val sl_941 = (Val)new Three.Mesh(sg_934, L_915(6965810d));
_ = J.M(J.Get(sl_941, N.position, ref S[6034]), N.set, ref S[6035], x_938, y_940, z_939);
_ = J.Set(J.Get(sl_941, N.rotation, ref S[6037]), N.y, ref S[6038], (-a_937));
_ = J.M(g_932, N.add, ref S[6039], sl_941);
{ Arr t327 = (kept131 ??= J.It(J.A((-0.62d), 0.62d))); for (int it327 = 0; it327 < t327.n; it327++) { Val e_942 = t327.a[it327];
{ Val rr_943 = J.Add(J.Get(self, N.R, ref S[6040]), e_942);
double len_944 = ((((J.N(rr_943) * Math.PI) * 2d) / n_933) + 0.05d);
Val r_945 = (Val)new Three.Mesh(rg_935, L_915(10132132d));
_ = J.M(J.Get(r_945, N.position, ref S[6041]), N.set, ref S[6042], (J.Xn(J.Get(self, N.home, ref S[6043]), ref S[6044]) + (Lib.Cos((a_937 + (Math.PI / n_933))) * J.N(rr_943))), (y_940 + 0.19d), (J.Zn(J.Get(self, N.home, ref S[6045]), ref S[6046]) + (Lib.Sin((a_937 + (Math.PI / n_933))) * J.N(rr_943))));
_ = J.Set(J.Get(r_945, N.rotation, ref S[6048]), N.y, ref S[6049], (-(a_937 + (Math.PI / n_933))));
_ = J.Set(J.Get(r_945, N.scale, ref S[6051]), N.z, ref S[6052], len_944);
_ = J.M(g_932, N.add, ref S[6053], r_945);
} } }
} } }
}
_ = J.M(self, N.sleepPose, ref S[6054]);
return default(Val);
}
public static Val Hauler_63_get_off(Val self) { return (J.T(out Val t330, J.Get(self, N.awake, ref S[6055])) ? (Val)((J.Gn(self, N.offT, ref S[6057]) > 0d)) : t330);
}
public static Val Hauler_63_at(Val self, Val a_946, Val out_947) { double x_948 = (J.Xn(J.Get(self, N.home, ref S[6058]), ref S[6059]) + (Lib.Cos(J.N(a_946)) * J.N(J.Get(self, N.R, ref S[6060]))));
double z_949 = (J.Zn(J.Get(self, N.home, ref S[6061]), ref S[6062]) + (Lib.Sin(J.N(a_946)) * J.N(J.Get(self, N.R, ref S[6063]))));
return J.M(out_947, N.set, ref S[6064], x_948, M_world.groundAt_144(x_948, z_949, (J.Yn(J.Get(self, N.home, ref S[6065]), ref S[6066]) + 4d)), z_949);
}
public static Val Hauler_63_sleepPose(Val self) { _ = J.Set(self, N.a, ref S[6067], (Math.PI * 0.5d));
_ = J.Set(self, N.spd, ref S[6068], 0d);
_ = J.Set(self, N.offT, ref S[6069], 0d);
_ = J.Set(self, N.tip, ref S[6070], 0d);
_ = J.M(self, N.at, ref S[6071], J.Get(self, N.a, ref S[6072]), J.Get(self, N.pos, ref S[6073]));
_ = J.M(self, N.pose, ref S[6074]);
_ = J.Set(J.Get(self, N.obj, ref S[6077]), N.visible, ref S[6078], !J.T(J.Get(self, N.dead, ref S[6076])));
return default(Val);
}
public static Val Hauler_63_pose(Val self) { Val o_950 = J.Get(self, N.obj, ref S[6079]);
_ = J.M(J.Get(o_950, N.position, ref S[6080]), N.copy, ref S[6081], J.Get(self, N.pos, ref S[6082]));
_ = J.M(J.Get(o_950, N.rotation, ref S[6083]), N.set, ref S[6084], 0d, 0d, 0d);
_ = J.Set(J.Get(o_950, N.rotation, ref S[6086]), N.order, ref S[6087], "YXZ");
_ = J.Set(J.Get(o_950, N.rotation, ref S[6090]), N.y, ref S[6091], (-J.N(J.Get(self, N.a, ref S[6089]))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6095]), N.rotation, ref S[6096]), N.z, ref S[6097], (J.N(J.Get(self, N.tip, ref S[6094])) * 1.35d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6101]), N.position, ref S[6102]), N.x, ref S[6103], (J.N(J.Get(self, N.tip, ref S[6100])) * 1.6d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6107]), N.position, ref S[6108]), N.y, ref S[6109], ((-J.N(J.Get(self, N.tip, ref S[6106]))) * 0.2d));
return default(Val);
}
public static Val Hauler_63_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6110], J.X(J.Get(self, N.pos, ref S[6111]), ref S[6112]), (J.Yn(J.Get(self, N.pos, ref S[6113]), ref S[6114]) + 2d), J.Z(J.Get(self, N.pos, ref S[6115]), ref S[6116]));
}
public static Val Hauler_63_close(Val self) { _ = J.M(self, N.rerail, ref S[6117]);
return default(Val);
}
public static Val Hauler_63_rerail(Val self) { Val G_951 = J.Get(self, N.G, ref S[6118]);
_ = J.Set(self, N.offT, ref S[6119], 0d);
_ = J.Set(self, N.took, ref S[6120], 0d);
_ = J.Set(self, N.spd, ref S[6121], 2d);
_ = J.M(self, N.ringOut, ref S[6122], J.M(J.Get(self, N.pos, ref S[6123]), N.clone, ref S[6124]), 16752704d, 9d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_951, N.shake, ref S[6125], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_951, N.ui, ref S[6126]), N.hint, ref S[6127], "It heaves itself back onto the rails.", 3d);
return default(Val);
}
public static Val Hauler_63_derail(Val self, Val p_952) { Val G_953 = J.Get(self, N.G, ref S[6128]);
_ = J.Set(self, N.offT, ref S[6129], HAUL_OFF_62);
_ = J.Set(self, N.took, ref S[6130], 0d);
_ = J.Set(self, N.spd, ref S[6131], 0d);
_ = J.Set(p_952, N.life, ref S[6133], Lib.Min(J.Gn(p_952, N.life, ref S[6132]), 0.05d));
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(G_953, N.shake, ref S[6134], 0.8d);
_ = M_input.rumble_8(1d, 0.8d, 500d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6135]), N.clone, ref S[6136]), J.O(L0, 60d, 14205088d, 9d, 1d, 0.6d));
_ = J.M(G_953, N.hintOnce, ref S[6137], "trun-guard-open", "Off the rails! Hit it now, or pound the ground beside it.", 5d);
return default(Val);
}
public static Val Hauler_63_update(Val self, Val dt_954) { if (J.T(J.Get(self, N.dead, ref S[6138]))) { _ = J.Set(J.Get(self, N.obj, ref S[6140]), N.visible, ref S[6141], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6142], dt_954))) { _ = J.Set(self, N.tip, ref S[6145], J.Add(J.Get(self, N.tip, ref S[6143]), (Val)(((0d - J.N(J.Get(self, N.tip, ref S[6144]))) * Lib.Min(1d, (J.N(dt_954) * 4d))))));
_ = J.M(self, N.pose, ref S[6146]);
return default(Val);
}
Val G_955 = J.Get(self, N.G, ref S[6147]);
Val pl_956 = J.Get(G_955, N.player, ref S[6148]);
if ((J.Gn(self, N.offT, ref S[6150]) > 0d)) { _ = J.Set(self, N.offT, ref S[6152], (J.Gn(self, N.offT, ref S[6151]) - J.N(dt_954)));
_ = J.Set(self, N.tip, ref S[6155], J.Add(J.Get(self, N.tip, ref S[6153]), (Val)(((1d - J.N(J.Get(self, N.tip, ref S[6154]))) * Lib.Min(1d, (J.N(dt_954) * 6d))))));
if ((J.Gn(self, N.offT, ref S[6157]) <= 0d)) { _ = J.M(self, N.rerail, ref S[6158]);
}
} else { _ = J.Set(self, N.tip, ref S[6161], J.Add(J.Get(self, N.tip, ref S[6159]), (Val)(((0d - J.N(J.Get(self, N.tip, ref S[6160]))) * Lib.Min(1d, (J.N(dt_954) * 5d))))));
_ = J.Set(self, N.spd, ref S[6163], Lib.Min(11d, (J.Gn(self, N.spd, ref S[6162]) + (J.N(dt_954) * 2.2d))));
double da_957 = ((J.Gn(self, N.spd, ref S[6164]) * J.N(dt_954)) / J.N(J.Get(self, N.R, ref S[6165])));
_ = J.Set(self, N.a, ref S[6167], J.Add(J.Get(self, N.a, ref S[6166]), (Val)(da_957)));
_ = J.M(self, N.at, ref S[6168], J.Get(self, N.a, ref S[6169]), J.Get(self, N.pos, ref S[6170]));
{ Arr t338 = J.It(J.Get(self, N.wheels, ref S[6171])); for (int it338 = 0; it338 < t338.n; it338++) { Val w_960 = t338.a[it338];
{ _ = J.Set(J.Tmp(out Val t339, J.Get(w_960, N.rotation, ref S[6172])), N.x, ref S[6175], (J.Xn(t339, ref S[6173]) + ((J.Gn(self, N.spd, ref S[6174]) * J.N(dt_954)) / 0.7d)));
} } }
double fx_958 = (-Lib.Sin(J.N(J.Get(self, N.a, ref S[6176]))));
double fz_959 = Lib.Cos(J.N(J.Get(self, N.a, ref S[6177])));
{ Arr t340 = J.It((J.T(out Val t341, (J.NN(out Val t342, J.Get(G_955, N.spells, ref S[6178])) ? J.Get(t342, N.pillars, ref S[6179]) : default(Val))) ? t341 : J.A())); for (int it340 = 0; it340 < t340.n; it340++) { Val p_961 = t340.a[it340];
{ if (!(J.Gn(p_961, N.life, ref S[6181]) > 0d)) { continue;
}
double dx_962 = (J.Xn(p_961, ref S[6182]) - J.Xn(J.Get(self, N.pos, ref S[6183]), ref S[6184]));
double dz_963 = (J.Zn(p_961, ref S[6185]) - J.Zn(J.Get(self, N.pos, ref S[6186]), ref S[6187]));
double along_964 = ((dx_962 * fx_958) + (dz_963 * fz_959));
double rr_965 = Lib.Hypot((J.Xn(p_961, ref S[6188]) - J.Xn(J.Get(self, N.home, ref S[6189]), ref S[6190])), (J.Zn(p_961, ref S[6191]) - J.Zn(J.Get(self, N.home, ref S[6192]), ref S[6193])));
if (((((Math.Abs((rr_965 - J.N(J.Get(self, N.R, ref S[6196])))) < (J.Gn(p_961, N.r, ref S[6197]) + 0.7d)) && (along_964 > 0d)) && (along_964 < 3.4d)) && (Math.Abs(((dx_962 * fz_959) - (dz_963 * fx_958))) < (J.Gn(p_961, N.r, ref S[6199]) + 1.4d)))) { _ = J.M(self, N.derail, ref S[6200], p_961);
break;
}
} } }
if ((J.Set(self, N.shotT, ref S[6204], (J.Gn(self, N.shotT, ref S[6203]) - J.N(dt_954))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[6205], 2.6d);
_ = J.M(self, N.shoot, ref S[6206], J.M(J.M(J.Get(self, N.pos, ref S[6207]), N.clone, ref S[6208]), N.setY, ref S[6209], (J.Yn(J.Get(self, N.pos, ref S[6210]), ref S[6211]) + 4.8d)), (Val)new Three.Vector3((J.Xn(J.Get(pl_956, N.pos, ref S[6212]), ref S[6213]) + (J.Xn(J.Get(pl_956, N.vel, ref S[6214]), ref S[6215]) * 0.5d)), (J.Yn(J.Get(pl_956, N.pos, ref S[6216]), ref S[6217]) + 0.6d), (J.Zn(J.Get(pl_956, N.pos, ref S[6218]), ref S[6219]) + (J.Zn(J.Get(pl_956, N.vel, ref S[6220]), ref S[6221]) * 0.5d))), 13d, 16742960d, 0.5d);
}
if ((J.Set(self, N.ringT, ref S[6225], (J.N(J.Get(self, N.ringT, ref S[6224])) - J.N(dt_954))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[6226], 7d);
_ = J.M(self, N.ringOut, ref S[6227], J.M(J.Get(self, N.pos, ref S[6228]), N.clone, ref S[6229]), 16752704d, 8d);
}
if ((Lib.Random() < (J.N(dt_954) * 14d))) { _ = M_fx.spawn_19(J.M(J.M(v3_30, N.copy, ref S[6230], J.Get(self, N.pos, ref S[6231])), N.add, ref S[6232], J.M(v3b_31, N.set, ref S[6233], ((-Lib.Sin(J.N(J.Get(self, N.a, ref S[6234])))) * 1.6d), 5d, (Lib.Cos(J.N(J.Get(self, N.a, ref S[6235]))) * 1.6d))), J.O(L5, (Lib.Random() - 0.5d), (3d + (Lib.Random() * 2d)), (Lib.Random() - 0.5d)), J.O(L6, 6972512d, 1.2d, 0.9d));
}
_ = J.M(self, N.touch, ref S[6236], 2.6d, 4.4d);
}
_ = J.M(self, N.pose, ref S[6237]);
{ Arr t343 = J.It(J.Get(self, N.eyes, ref S[6238])); for (int it343 = 0; it343 < t343.n; it343++) { Val m_966 = t343.a[it343];
{ _ = J.M(J.Get(J.Get(m_966, N.material, ref S[6239]), N.color, ref S[6240]), N.setHex, ref S[6241], ((J.Gn(self, N.offT, ref S[6243]) > 0d) ? 16742992d : 16765562d));
} } }
return default(Val);
}
public static Val Hauler_63_fireAt(Val self, Val pos_967, Val r_968) { if ((!J.T(J.Get(self, N.awake, ref S[6244])) || (J.N(J.M(pos_967, N.distanceTo, ref S[6247], J.M(self, N.hitSphere, ref S[6248]))) > J.N(J.Add((Val)(3d), r_968))))) { return (Val)(false);
}
if ((J.Gn(self, N.offT, ref S[6250]) > 0d)) { _ = J.M(self, N.hurt, ref S[6251], 1d, J.M(pos_967, N.clone, ref S[6252]));
} else { _ = J.M(self, N.clang, ref S[6253], J.M(pos_967, N.clone, ref S[6254]));
}
return (Val)(true);
}
public static Val Hauler_63_waterAt(Val self, Val pos_969, Val r_970) { if ((!J.T(J.Get(self, N.awake, ref S[6255])) || (J.N(J.M(pos_969, N.distanceTo, ref S[6258], J.M(self, N.hitSphere, ref S[6259]))) > J.N(J.Add((Val)(3d), r_970))))) { return (Val)(false);
}
if ((J.Gn(self, N.offT, ref S[6261]) > 0d)) { _ = J.M(self, N.hurt, ref S[6262], 1d, J.M(pos_969, N.clone, ref S[6263]));
} else { _ = J.M(self, N.clang, ref S[6264], J.M(pos_969, N.clone, ref S[6265]));
}
return (Val)(true);
}
public static Val Hauler_63_pound(Val self, Val q_971) { if (((J.Gn(self, N.offT, ref S[6267]) > 0d) && (Lib.Hypot((J.Xn(q_971, ref S[6274]) - J.Xn(J.Get(self, N.pos, ref S[6275]), ref S[6276])), (J.Zn(q_971, ref S[6277]) - J.Zn(J.Get(self, N.pos, ref S[6278]), ref S[6279]))) < 5d))) { _ = J.M(self, N.hurt, ref S[6280], 2d, J.M(q_971, N.clone, ref S[6281]));
}
return default(Val);
}
public static Val Hauler_63_solidHit(Val self, Val pos_972) { return (J.T(out Val t344, J.Get(self, N.awake, ref S[6282])) ? (Val)((J.N(J.M(pos_972, N.distanceTo, ref S[6285], J.M(self, N.hitSphere, ref S[6286]))) < 2.6d)) : t344);
}
public static Val Hauler_63_railAhead(Val self) { Val pl_973 = J.Get(J.Get(J.Get(self, N.G, ref S[6287]), N.player, ref S[6288]), N.pos, ref S[6289]);
Val best_974 = Val.Null;
double bd_975 = 1000000000d;
{ double k_976 = 3d;
for (; (k_976 <= 26d); k_976++) { { Val q_977 = J.M(self, N.at, ref S[6290], J.Add(J.Get(self, N.a, ref S[6291]), (Val)((k_976 / J.N(J.Get(self, N.R, ref S[6292]))))), (Val)new Three.Vector3());
double d_978 = Lib.Hypot((J.Xn(q_977, ref S[6293]) - J.Xn(pl_973, ref S[6294])), (J.Zn(q_977, ref S[6295]) - J.Zn(pl_973, ref S[6296])));
if (((d_978 > 1.6d) && (d_978 < bd_975))) { _ = (bd_975 = d_978);
_ = (best_974 = q_977);
}
} } }
return ((bd_975 < 8d) ? best_974 : Val.Null);
}
public static Val Hauler_63_targets(Val self, Val consider_979, Val wantFire_980, Val wantWater_981) { if (!J.T(J.Get(self, N.awake, ref S[6297]))) { return default(Val);
}
Val k_982 = J.Get(J.Get(J.Get(self, N.G, ref S[6298]), N.spells, ref S[6299]), N.kind, ref S[6300]);
if (((((J.T(wantFire_980) || J.T(wantWater_981)) || J.Eq(k_982, (Val)("ember"))) || J.Eq(k_982, (Val)("tide"))) && (J.Gn(self, N.offT, ref S[6302]) > 0d))) { _ = J.C(consider_979, J.M(J.M(self, N.hitSphere, ref S[6303]), N.clone, ref S[6304]), 0.5d);
}
if ((J.Eq(k_982, (Val)("terra")) && (J.Gn(self, N.offT, ref S[6306]) <= 0d))) { Val q_983 = J.M(self, N.railAhead, ref S[6307]);
if (J.T(q_983)) { _ = J.C(consider_979, q_983, 0.6d);
}
}
return default(Val);
}
public static Val Ram_66_ctor(Val self, Val G_984) { _ = Guardian_35_ctor(self, G_984, "lode", "the Iron Ram", "lode", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6308], "heart29");
_ = J.Set(self, N.intro, ref S[6309], "Iron horns, iron hide");
_ = J.Set(self, N.hint, ref S[6310], "Every blow rings off its iron. But it is iron: cool one of the stones round its field with Tide, and lure it near.");
_ = J.Set(self, N.home, ref S[6315], M_world.P_147((Val)("lode"), J.Xn(J.Get(M_world.LD_96, N.guard, ref S[6311]), ref S[6312]), J.Zn(J.Get(M_world.LD_96, N.guard, ref S[6313]), ref S[6314]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[6316]), N.copy, ref S[6317], J.Get(self, N.home, ref S[6318]));
_ = J.Set(self, N.phase, ref S[6319], "stalk");
_ = J.Set(self, N.phT, ref S[6320], 2d);
_ = J.Set(self, N.dir, ref S[6321], (Val)new Three.Vector3(0d, 0d, 1d));
_ = J.Set(self, N.pin, ref S[6322], Val.Null);
_ = J.Set(self, N.pinT, ref S[6323], 0d);
_ = J.Set(self, N.yaw, ref S[6324], 0d);
Val b_985 = J.Set(self, N.body, ref S[6325], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[6326]), N.add, ref S[6327], b_985);
{ Val q_986 = J.M(M_beasts.BEASTS_24, N.ram, ref S[6328], b_985, M_beasts.skin_7(J.O(L17, 4d)));
_ = J.Set(self, N.head, ref S[6330], J.Get(q_986, N.head, ref S[6329]));
_ = J.Set(self, N.legs, ref S[6332], J.Get(q_986, N.legs, ref S[6331]));
_ = J.Set(self, N.eyes, ref S[6334], J.Get(q_986, N.eyes, ref S[6333]));
}
_ = J.Set(self, N.glow, ref S[6335], M_fx.glowSprite_24((Val)(10143999d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[6338]), N.position, ref S[6339]), N.y, ref S[6340], 2d);
_ = J.M(J.Get(self, N.obj, ref S[6341]), N.add, ref S[6342], J.Get(self, N.glow, ref S[6343]));
_ = J.M(self, N.sleepPose, ref S[6344]);
return default(Val);
}
public static Val Ram_66_stones(Val self) { return (J.T(J.Get(J.Get(self, N.G, ref S[6345]), N.lode, ref S[6346])) ? J.M(J.Get(J.Get(J.Get(self, N.G, ref S[6347]), N.lode, ref S[6348]), N.mags, ref S[6349]), N.filter, ref S[6350], J.F1((_318, m_987) => J.Get(m_987, N.ram, ref S[6351]))) : J.A());
}
public static Val Ram_66_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[6352]), N.copy, ref S[6353], J.Get(self, N.home, ref S[6354]));
_ = J.Set(J.Get(self, N.pos, ref S[6362]), N.y, ref S[6363], M_world.groundAt_144(J.Xn(J.Get(self, N.pos, ref S[6356]), ref S[6357]), J.Zn(J.Get(self, N.pos, ref S[6358]), ref S[6359]), (J.Yn(J.Get(self, N.pos, ref S[6360]), ref S[6361]) + 4d)));
_ = J.Set(self, N.phase, ref S[6364], "stalk");
_ = J.Set(self, N.phT, ref S[6365], 2d);
_ = J.Set(self, N.pin, ref S[6366], Val.Null);
_ = J.Set(self, N.pinT, ref S[6367], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6368]), N.position, ref S[6369]), N.copy, ref S[6370], J.Get(self, N.pos, ref S[6371]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6372]), N.rotation, ref S[6373]), N.set, ref S[6374], 0d, Math.PI, 0d);
_ = J.M(J.Get(J.Get(self, N.body, ref S[6375]), N.rotation, ref S[6376]), N.set, ref S[6377], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.obj, ref S[6380]), N.visible, ref S[6381], !J.T(J.Get(self, N.dead, ref S[6379])));
return default(Val);
}
public static Val Ram_66_reset(Val self) { _ = Guardian_35_reset(self);
{ Arr t348 = J.It(J.M(self, N.stones, ref S[6382])); for (int it348 = 0; it348 < t348.n; it348++) { Val m_988 = t348.a[it348];
{ _ = J.Set(m_988, N.hot, ref S[6383], true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[6384]), N.lode, ref S[6385]), N.look, ref S[6386], m_988);
} } }
return default(Val);
}
public static Val Ram_66_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[6387]), (Val)("pinned")));
}
public static Val Ram_66_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6388], J.X(J.Get(self, N.pos, ref S[6389]), ref S[6390]), (J.Yn(J.Get(self, N.pos, ref S[6391]), ref S[6392]) + 2d), J.Z(J.Get(self, N.pos, ref S[6393]), ref S[6394]));
}
public static Val Ram_66_close(Val self) { _ = J.Set(self, N.pinT, ref S[6396], Lib.Min(J.Gn(self, N.pinT, ref S[6395]), 0.4d));
return default(Val);
}
public static Val Ram_66_puller(Val self) { Val Lo_989 = J.Get(J.Get(self, N.G, ref S[6397]), N.lode, ref S[6398]);
if (!J.T(Lo_989)) { return Val.Null;
}
Val best_990 = Val.Null;
double bd_991 = RAM_PULL_64;
{ Arr t349 = J.It(J.M(Lo_989, N.actives, ref S[6399])); for (int it349 = 0; it349 < t349.n; it349++) { Val m_992 = t349.a[it349];
{ if ((J.T(J.Get(m_992, N.dock, ref S[6400])) && !J.T(J.Get(m_992, N.ram, ref S[6401])))) { continue;
}
double d_993 = Lib.Hypot((J.Xn(J.Get(m_992, N.pos, ref S[6402]), ref S[6403]) - J.Xn(J.Get(self, N.pos, ref S[6404]), ref S[6405])), (J.Zn(J.Get(m_992, N.pos, ref S[6406]), ref S[6407]) - J.Zn(J.Get(self, N.pos, ref S[6408]), ref S[6409])));
if ((d_993 < bd_991)) { _ = (bd_991 = d_993);
_ = (best_990 = m_992);
}
} } }
return best_990;
}
public static Val Ram_66_tearFree(Val self) { Val G_994 = J.Get(self, N.G, ref S[6410]);
Val m_995 = J.Get(self, N.pin, ref S[6411]);
_ = J.Set(self, N.pin, ref S[6412], Val.Null);
_ = J.Set(self, N.phase, ref S[6413], "stalk");
_ = J.Set(self, N.phT, ref S[6414], 1.4d);
_ = J.Set(self, N.took, ref S[6415], 0d);
if (J.T((J.NN(out Val t350, m_995) ? J.Get(t350, N.pillar, ref S[6416]) : default(Val)))) { _ = J.Set(J.Get(m_995, N.pillar, ref S[6420]), N.life, ref S[6421], Lib.Min(J.Gn(J.Get(m_995, N.pillar, ref S[6418]), N.life, ref S[6419]), 0.05d));
} else if (J.T(m_995)) { _ = J.M(J.Get(G_994, N.lode, ref S[6422]), N.heat, ref S[6423], m_995);
}

_ = J.M(self, N.ringOut, ref S[6424], J.M(J.Get(self, N.pos, ref S[6425]), N.clone, ref S[6426]), 10143999d, 9d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_994, N.shake, ref S[6427], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_994, N.ui, ref S[6428]), N.hint, ref S[6429], "It tears free, and the stone glows hot from the struggle.", 4d);
return default(Val);
}
public static Val Ram_66_update(Val self, Val dt_996) { Val p_999 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[6430]))) { _ = J.Set(J.Get(self, N.obj, ref S[6432]), N.visible, ref S[6433], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6434], dt_996))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[6435]), N.position, ref S[6436]), N.copy, ref S[6437], J.Get(self, N.pos, ref S[6438]));
return default(Val);
}
Val G_997 = J.Get(self, N.G, ref S[6439]);
Val pl_998 = J.Get(G_997, N.player, ref S[6440]);
p_999 = J.Get(self, N.pos, ref S[6441]);
Val toP_1000 = J.M(v3_30, N.set, ref S[6442], (J.Xn(J.Get(pl_998, N.pos, ref S[6443]), ref S[6444]) - J.Xn(p_999, ref S[6445])), 0d, (J.Zn(J.Get(pl_998, N.pos, ref S[6446]), ref S[6447]) - J.Zn(p_999, ref S[6448])));
double dP_1001 = (J.T(out double t353, J.N(J.M(toP_1000, N.length, ref S[6449]))) ? t353 : 1d);
bool move_1002(double vx_1004, double vz_1005) { double nx_1006 = (J.Xn(p_999, ref S[6450]) + (vx_1004 * J.N(dt_996)));
double nz_1007 = (J.Zn(p_999, ref S[6451]) + (vz_1005 * J.N(dt_996)));
double gy_1008 = M_world.groundAt_144(nx_1006, nz_1007, (J.Yn(p_999, ref S[6452]) + 2d));
if ((((gy_1008 == (-double.PositiveInfinity)) || (gy_1008 < (J.Yn(p_999, ref S[6454]) - 2.5d))) || (Lib.Hypot((nx_1006 - J.Xn(J.Get(self, N.home, ref S[6459]), ref S[6460])), (nz_1007 - J.Zn(J.Get(self, N.home, ref S[6461]), ref S[6462]))) > 20d))) { return false;
}
_ = J.Set(p_999, N.x, ref S[6463], nx_1006);
_ = J.Set(p_999, N.z, ref S[6464], nz_1007);
_ = J.Set(p_999, N.y, ref S[6465], gy_1008);
return true;
}
Val face_1003(double x_1009, double z_1010, double k_1011) { double want_1012 = Lib.Atan2(x_1009, z_1010);
double d_1013 = (want_1012 - J.Gn(self, N.yaw, ref S[6466]));
_ = (d_1013 = Lib.Atan2(Lib.Sin(d_1013), Lib.Cos(d_1013)));
_ = J.Set(self, N.yaw, ref S[6468], (J.Gn(self, N.yaw, ref S[6467]) + Lib.Max(((-k_1011) * J.N(dt_996)), Lib.Min((k_1011 * J.N(dt_996)), d_1013))));
return default(Val);
}
if (!J.Eq(J.Get(self, N.phase, ref S[6469]), (Val)("pinned"))) { Val m_1014 = J.M(self, N.puller, ref S[6470]);
if (J.T(m_1014)) { double dx_1015 = (J.Xn(J.Get(m_1014, N.pos, ref S[6471]), ref S[6472]) - J.Xn(p_999, ref S[6473]));
double dz_1016 = (J.Zn(J.Get(m_1014, N.pos, ref S[6474]), ref S[6475]) - J.Zn(p_999, ref S[6476]));
double d_1017 = Lib.Hypot(dx_1015, dz_1016);
double rr_1018 = (J.Gn(m_1014, N.r, ref S[6477]) + 1.9d);
if ((d_1017 > rr_1018)) { _ = move_1002(((dx_1015 / d_1017) * 12d), ((dz_1016 / d_1017) * 12d));
_ = face_1003((-dx_1015), (-dz_1016), 8d);
if ((Lib.Random() < (J.N(dt_996) * 30d))) { _ = M_fx.spawn_19(J.M(J.M(J.M(v3b_31, N.copy, ref S[6478], p_999), N.lerp, ref S[6479], J.Get(m_1014, N.pos, ref S[6480]), Lib.Random()), N.setY, ref S[6481], (J.Yn(p_999, ref S[6482]) + 1.5d)), J.O(L5, 0d, 0.6d, 0d), J.O(L6, 10143999d, 0.35d, 0.4d));
}
} else { _ = J.Set(self, N.phase, ref S[6483], "pinned");
_ = J.Set(self, N.pin, ref S[6484], m_1014);
_ = J.Set(self, N.pinT, ref S[6485], PIN_T_65);
_ = J.Set(self, N.took, ref S[6486], 0d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_997, N.shake, ref S[6487], 0.5d);
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6488]), N.clone, ref S[6489]), J.O(L0, 50d, 10143999d, 8d, 0.8d, 0.5d));
_ = J.M(J.Get(G_997, N.ui, ref S[6490]), N.banner, ref S[6491], "the stone has it", "Held fast!", "Strike while it struggles");
_ = J.M(G_997, N.hintOnce, ref S[6492], "lode-guard-open", "Held! Hit it now, or pound the ground beside it.", 5d);
}
_ = J.M(J.Get(self, N.legs, ref S[6493]), N.forEach, ref S[6494], J.F2((_329, g_1019, i_1020) => (Val)(J.Set(J.Get(g_1019, N.rotation, ref S[6497]), N.x, ref S[6498], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[6496])) * 14d)), i_1020))) * 0.5d)))));
_ = J.M(self, N.pose, ref S[6499]);
return default(Val);
}
}
if (J.Eq(J.Get(self, N.phase, ref S[6500]), (Val)("pinned"))) { _ = J.Set(self, N.pinT, ref S[6502], (J.Gn(self, N.pinT, ref S[6501]) - J.N(dt_996)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6506]), N.rotation, ref S[6507]), N.z, ref S[6508], (Lib.Sin((J.N(J.Get(self, N.t, ref S[6505])) * 22d)) * 0.06d));
_ = J.M(J.Get(self, N.legs, ref S[6509]), N.forEach, ref S[6510], J.F2((_330, g_1021, i_1022) => (Val)(J.Set(J.Get(g_1021, N.rotation, ref S[6513]), N.x, ref S[6514], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6512])) * 18d) + (J.N(i_1022) * 1.7d))) * 0.6d)))));
if ((J.Gn(self, N.pinT, ref S[6516]) <= 0d)) { _ = J.M(self, N.tearFree, ref S[6517]);
}
_ = J.M(self, N.pose, ref S[6518]);
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6521]), N.rotation, ref S[6522]), N.z, ref S[6523], 0d);
if (J.Eq(J.Get(self, N.phase, ref S[6524]), (Val)("stalk"))) { _ = face_1003(J.Xn(toP_1000, ref S[6525]), J.Zn(toP_1000, ref S[6526]), 3d);
if ((dP_1001 > 5d)) { _ = move_1002((Lib.Sin(J.Gn(self, N.yaw, ref S[6527])) * 3.2d), (Lib.Cos(J.Gn(self, N.yaw, ref S[6528])) * 3.2d));
}
_ = J.M(J.Get(self, N.legs, ref S[6529]), N.forEach, ref S[6530], J.F2((_331, g_1023, i_1024) => (Val)(J.Set(J.Get(g_1023, N.rotation, ref S[6533]), N.x, ref S[6534], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6532])) * 7d) + ((J.N(i_1024) % 2d) * Math.PI))) * 0.4d)))));
if ((J.Set(self, N.phT, ref S[6538], (J.Gn(self, N.phT, ref S[6537]) - J.N(dt_996))) <= 0d)) { _ = J.Set(self, N.phase, ref S[6539], "paw");
_ = J.Set(self, N.phT, ref S[6540], 0.9d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[6541]), (Val)("paw"))) { _ = face_1003(J.Xn(toP_1000, ref S[6542]), J.Zn(toP_1000, ref S[6543]), 6d);
_ = J.Set(J.Get(J.At(J.Get(self, N.legs, ref S[6547]), 2d), N.rotation, ref S[6548]), N.x, ref S[6549], (Lib.Sin((J.N(J.Get(self, N.t, ref S[6546])) * 16d)) * 0.8d));
if ((Lib.Random() < (J.N(dt_996) * 20d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[6550], (J.Xn(p_999, ref S[6551]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[6552])) * 1.5d)), (J.Yn(p_999, ref S[6553]) + 0.2d), (J.Zn(p_999, ref S[6554]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[6555])) * 1.5d))), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 1.5d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 10129536d, 0.6d, 0.6d));
}
if ((J.Set(self, N.phT, ref S[6559], (J.Gn(self, N.phT, ref S[6558]) - J.N(dt_996))) <= 0d)) { _ = J.Set(self, N.phase, ref S[6560], "charge");
_ = J.Set(self, N.phT, ref S[6561], 1.5d);
_ = J.M(J.Get(self, N.dir, ref S[6562]), N.set, ref S[6563], Lib.Sin(J.Gn(self, N.yaw, ref S[6564])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[6565])));
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_997, N.hintOnce, ref S[6566], "lode-guard-charge", "It charges! Jump aside, or lead it past a cool stone.", 6d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[6567]), (Val)("charge"))) { bool ok_1025 = move_1002((J.Xn(J.Get(self, N.dir, ref S[6568]), ref S[6569]) * 14d), (J.Zn(J.Get(self, N.dir, ref S[6570]), ref S[6571]) * 14d));
_ = J.M(J.Get(self, N.legs, ref S[6572]), N.forEach, ref S[6573], J.F2((_332, g_1026, i_1027) => (Val)(J.Set(J.Get(g_1026, N.rotation, ref S[6576]), N.x, ref S[6577], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6575])) * 20d) + ((J.N(i_1027) % 2d) * Math.PI))) * 0.7d)))));
if ((!ok_1025 || (J.Set(self, N.phT, ref S[6581], (J.Gn(self, N.phT, ref S[6580]) - J.N(dt_996))) <= 0d))) { _ = J.Set(self, N.phase, ref S[6582], "stalk");
_ = J.Set(self, N.phT, ref S[6583], 2.2d);
_ = J.M(self, N.ringOut, ref S[6584], J.M(p_999, N.clone, ref S[6585]), 13154464d, 8d);
}
}


_ = J.M(self, N.touch, ref S[6586], 2.2d, 3.2d);
_ = J.M(self, N.pose, ref S[6587]);
return default(Val);
}
public static Val Ram_66_pose(Val self) { Val o_1028 = J.Get(self, N.obj, ref S[6588]);
_ = J.M(J.Get(o_1028, N.position, ref S[6589]), N.copy, ref S[6590], J.Get(self, N.pos, ref S[6591]));
_ = J.M(J.Get(o_1028, N.rotation, ref S[6592]), N.set, ref S[6593], 0d, J.Get(self, N.yaw, ref S[6594]), 0d);
{ Arr t361 = J.It(J.Get(self, N.eyes, ref S[6595])); for (int it361 = 0; it361 < t361.n; it361++) { Val m_1029 = t361.a[it361];
{ _ = J.M(J.Get(J.Get(m_1029, N.material, ref S[6596]), N.color, ref S[6597]), N.setHex, ref S[6598], (J.Eq(J.Get(self, N.phase, ref S[6599]), (Val)("pinned")) ? 10143999d : 16756816d));
} } }
_ = J.M(J.Get(J.Get(self, N.glow, ref S[6600]), N.scale, ref S[6601]), N.setScalar, ref S[6602], (J.Eq(J.Get(self, N.phase, ref S[6603]), (Val)("pinned")) ? 5d : 0.01d));
return default(Val);
}
public static Val Ram_66_fireAt(Val self, Val pos_1030, Val r_1031) { if ((!J.T(J.Get(self, N.awake, ref S[6604])) || (J.N(J.M(pos_1030, N.distanceTo, ref S[6607], J.M(self, N.hitSphere, ref S[6608]))) > J.N(J.Add((Val)(2.6d), r_1031))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6609]))) { _ = J.M(self, N.hurt, ref S[6610], 1d, J.M(pos_1030, N.clone, ref S[6611]));
} else { _ = J.M(self, N.clang, ref S[6612], J.M(pos_1030, N.clone, ref S[6613]));
}
return (Val)(true);
}
public static Val Ram_66_waterAt(Val self, Val pos_1032, Val r_1033) { if ((!J.T(J.Get(self, N.awake, ref S[6614])) || (J.N(J.M(pos_1032, N.distanceTo, ref S[6617], J.M(self, N.hitSphere, ref S[6618]))) > J.N(J.Add((Val)(2.6d), r_1033))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6619]))) { _ = J.M(self, N.hurt, ref S[6620], 1d, J.M(pos_1032, N.clone, ref S[6621]));
} else { _ = J.M(self, N.clang, ref S[6622], J.M(pos_1032, N.clone, ref S[6623]));
}
return (Val)(true);
}
public static Val Ram_66_gust(Val self, Val pl_1034, Val f_1035) { if ((!J.T(J.Get(self, N.awake, ref S[6624])) || !J.T(J.Get(self, N.open, ref S[6625])))) { return default(Val);
}
double dx_1036 = (J.Xn(J.Get(self, N.pos, ref S[6626]), ref S[6627]) - J.Xn(J.Get(pl_1034, N.pos, ref S[6628]), ref S[6629]));
double dz_1037 = (J.Zn(J.Get(self, N.pos, ref S[6630]), ref S[6631]) - J.Zn(J.Get(pl_1034, N.pos, ref S[6632]), ref S[6633]));
double d_1038 = Lib.Hypot(dx_1036, dz_1037);
if (((d_1038 < 9d) && ((((dx_1036 * J.Xn(f_1035, ref S[6636])) + (dz_1037 * J.Zn(f_1035, ref S[6637]))) / (J.T(out double t363, d_1038) ? t363 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[6638], 1d, J.M(J.M(self, N.hitSphere, ref S[6639]), N.clone, ref S[6640]));
}
return default(Val);
}
public static Val Ram_66_pound(Val self, Val q_1039) { if ((J.T(J.Get(self, N.open, ref S[6641])) && (Lib.Hypot((J.Xn(q_1039, ref S[6648]) - J.Xn(J.Get(self, N.pos, ref S[6649]), ref S[6650])), (J.Zn(q_1039, ref S[6651]) - J.Zn(J.Get(self, N.pos, ref S[6652]), ref S[6653]))) < 5d))) { _ = J.M(self, N.hurt, ref S[6654], 2d, J.M(q_1039, N.clone, ref S[6655]));
}
return default(Val);
}
public static Val Ram_66_solidHit(Val self, Val pos_1040) { return (J.T(out Val t364, J.Get(self, N.awake, ref S[6656])) ? (Val)((J.N(J.M(pos_1040, N.distanceTo, ref S[6659], J.M(self, N.hitSphere, ref S[6660]))) < 2.2d)) : t364);
}
public static Val Ram_66_targets(Val self, Val consider_1041, Val wantFire_1042, Val wantWater_1043) { if (!J.T(J.Get(self, N.awake, ref S[6661]))) { return default(Val);
}
Val k_1044 = J.Get(J.Get(J.Get(self, N.G, ref S[6662]), N.spells, ref S[6663]), N.kind, ref S[6664]);
Val p_1045 = J.Get(J.Get(J.Get(self, N.G, ref S[6665]), N.player, ref S[6666]), N.pos, ref S[6667]);
if ((J.T(J.Get(self, N.open, ref S[6668])) && ((J.T(wantFire_1042) || J.Eq(k_1044, (Val)("ember"))) || J.Eq(k_1044, (Val)("gale"))))) { _ = J.C(consider_1041, J.M(J.M(self, N.hitSphere, ref S[6669]), N.clone, ref S[6670]), 0.5d);
}
if (((J.T(wantWater_1043) || J.Eq(k_1044, (Val)("tide"))) && !J.T(J.Get(self, N.open, ref S[6671])))) { { Arr t365 = J.It(J.M(self, N.stones, ref S[6672])); for (int it365 = 0; it365 < t365.n; it365++) { Val m_1046 = t365.a[it365];
{ if ((J.T(J.Get(m_1046, N.hot, ref S[6673])) && (Lib.Hypot((J.Xn(J.Get(m_1046, N.pos, ref S[6680]), ref S[6681]) - J.Xn(p_1045, ref S[6682])), (J.Zn(J.Get(m_1046, N.pos, ref S[6683]), ref S[6684]) - J.Zn(p_1045, ref S[6685]))) < 22d))) { _ = J.C(consider_1041, J.M(J.Get(J.Get(self, N.G, ref S[6686]), N.lode, ref S[6687]), N.aimPt, ref S[6688], m_1046), 0.45d);
}
} } }
}
return default(Val);
}
public static Val Daubgiant_68_ctor(Val self, Val G_1047) { _ = Guardian_35_ctor(self, G_1047, "slip", "the Daubgiant", "slip", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6689], "heart30");
_ = J.Set(self, N.intro, ref S[6690], "Soft as river clay");
_ = J.Set(self, N.hint, ref S[6691], "Every blow sinks into soft clay. Bake it hard first: then it cracks.");
_ = J.Set(self, N.home, ref S[6696], M_world.P_147((Val)("slip"), J.Xn(J.Get(M_world.SD_98, N.guard, ref S[6692]), ref S[6693]), J.Zn(J.Get(M_world.SD_98, N.guard, ref S[6694]), ref S[6695]), 0d));
_ = J.Set(self, N.pool, ref S[6701], M_world.P_147((Val)("slip"), J.Xn(J.Get(M_world.SD_98, N.pool, ref S[6697]), ref S[6698]), J.Zn(J.Get(M_world.SD_98, N.pool, ref S[6699]), ref S[6700]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[6702]), N.copy, ref S[6703], J.Get(self, N.home, ref S[6704]));
_ = J.Set(self, N.yaw, ref S[6705], 0d);
_ = J.Set(self, N.bakeT, ref S[6706], 0d);
_ = J.Set(self, N.shotT, ref S[6707], 2d);
_ = J.Set(self, N.stompT, ref S[6708], 5d);
_ = J.Set(self, N.mat, ref S[6709], M_beasts.skin_7(J.O(L28, 1d, 12893360d)));
Val add_1048(Val par_1050, Val geo_1051, Val mat_1052, Val x_1053, Val y_1054, Val z_1055) { Val m_1056 = (Val)new Three.Mesh(geo_1051, mat_1052);
_ = J.M(J.Get(m_1056, N.position, ref S[6710]), N.set, ref S[6711], x_1053, y_1054, z_1055);
_ = J.Set(m_1056, N.castShadow, ref S[6712], true);
_ = J.M(par_1050, N.add, ref S[6713], m_1056);
return m_1056;
}
Val b_1049 = J.Set(self, N.body, ref S[6714], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[6715]), N.add, ref S[6716], b_1049);
{ Val q_1057 = J.M(M_beasts.BEASTS_24, N.daub, ref S[6717], b_1049, J.Get(self, N.mat, ref S[6718]));
_ = J.Set(self, N.arms, ref S[6720], J.Get(q_1057, N.arms, ref S[6719]));
_ = J.Set(self, N.legs, ref S[6722], J.Get(q_1057, N.legs, ref S[6721]));
_ = J.Set(self, N.eyes, ref S[6724], J.Get(q_1057, N.eyes, ref S[6723]));
}
{ Val pm_1058 = lvl_34((Val)new Three.Mesh((Val)new Three.CircleGeometry((J.Gn(J.Get(M_world.SD_98, N.pool, ref S[6725]), N.r, ref S[6726]) * 1.6d), 20d), (Val)new Three.MeshLambertMaterial(J.O(L2, 6974056d))), (Val)("slip"));
_ = J.Set(J.Get(pm_1058, N.rotation, ref S[6728]), N.x, ref S[6729], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(pm_1058, N.position, ref S[6730]), N.copy, ref S[6731], J.Get(self, N.pool, ref S[6732])), N.setY, ref S[6733], (J.Yn(J.Get(self, N.pool, ref S[6734]), ref S[6735]) + 0.06d));
_ = J.M(J.Get(G_1047, N.scene, ref S[6736]), N.add, ref S[6737], pm_1058);
}
_ = J.Set(self, N.glow, ref S[6738], M_fx.glowSprite_24((Val)(16751184d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[6741]), N.position, ref S[6742]), N.y, ref S[6743], 3d);
_ = J.M(J.Get(self, N.obj, ref S[6744]), N.add, ref S[6745], J.Get(self, N.glow, ref S[6746]));
_ = J.M(self, N.sleepPose, ref S[6747]);
return default(Val);
}
public static Val Daubgiant_68_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[6748]), N.copy, ref S[6749], J.Get(self, N.home, ref S[6750]));
_ = J.Set(J.Get(self, N.pos, ref S[6758]), N.y, ref S[6759], M_world.groundAt_144(J.Xn(J.Get(self, N.pos, ref S[6752]), ref S[6753]), J.Zn(J.Get(self, N.pos, ref S[6754]), ref S[6755]), (J.Yn(J.Get(self, N.pos, ref S[6756]), ref S[6757]) + 4d)));
_ = J.Set(self, N.bakeT, ref S[6760], 0d);
_ = J.M(self, N.look, ref S[6761]);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6762]), N.position, ref S[6763]), N.copy, ref S[6764], J.Get(self, N.pos, ref S[6765]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6766]), N.rotation, ref S[6767]), N.set, ref S[6768], 0d, 0d, 0d);
_ = J.M(J.Get(J.Get(self, N.body, ref S[6769]), N.scale, ref S[6770]), N.set, ref S[6771], 1d, 0.92d, 1d);
_ = J.Set(J.Get(self, N.obj, ref S[6774]), N.visible, ref S[6775], !J.T(J.Get(self, N.dead, ref S[6773])));
return default(Val);
}
public static Val Daubgiant_68_get_open(Val self) { return (Val)((J.Gn(self, N.bakeT, ref S[6777]) > 0d));
}
public static Val Daubgiant_68_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6778], J.X(J.Get(self, N.pos, ref S[6779]), ref S[6780]), (J.Yn(J.Get(self, N.pos, ref S[6781]), ref S[6782]) + 3d), J.Z(J.Get(self, N.pos, ref S[6783]), ref S[6784]));
}
public static Val Daubgiant_68_close(Val self) { _ = J.Set(self, N.bakeT, ref S[6786], Lib.Min(J.Gn(self, N.bakeT, ref S[6785]), 0.4d));
return default(Val);
}
public static Val Daubgiant_68_look(Val self) { _ = J.M(J.Get(J.Get(self, N.mat, ref S[6787]), N.color, ref S[6788]), N.setHex, ref S[6789], ((J.Gn(self, N.bakeT, ref S[6791]) > 0d) ? 14710856d : 12893360d));
return default(Val);
}
public static Val Daubgiant_68_bake(Val self) { Val G_1059 = J.Get(self, N.G, ref S[6792]);
_ = J.Set(self, N.bakeT, ref S[6793], BAKE_T_67);
_ = J.Set(self, N.took, ref S[6794], 0d);
_ = J.M(self, N.look, ref S[6795]);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6796]), N.clone, ref S[6797]), J.O(L1, 50d, 16751184d, 7d, 0.8d, 0.55d, 2d));
_ = J.M(J.Get(G_1059, N.ui, ref S[6798]), N.banner, ref S[6799], "baked hard", "Brittle!", "Crack it before it softens");
_ = J.M(G_1059, N.hintOnce, ref S[6800], "slip-guard-open", "Baked hard and brittle: hit it now, or pound the ground beside it. It will make for its pool.", 6d);
return default(Val);
}
public static Val Daubgiant_68_soften(Val self, Val quiet_1060) { _ = J.Set(self, N.bakeT, ref S[6801], 0d);
_ = J.M(self, N.look, ref S[6802]);
if (!J.T(quiet_1060)) { _ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6803]), N.clone, ref S[6804]), J.O(L0, 30d, 14215408d, 5d, 0.7d, 0.5d));
}
return default(Val);
}
public static Val Daubgiant_68_update(Val self, Val dt_1061) { Val p_1064 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[6805]))) { _ = J.Set(J.Get(self, N.obj, ref S[6807]), N.visible, ref S[6808], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6809], dt_1061))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[6810]), N.position, ref S[6811]), N.copy, ref S[6812], J.Get(self, N.pos, ref S[6813]));
return default(Val);
}
Val G_1062 = J.Get(self, N.G, ref S[6814]);
Val pl_1063 = J.Get(G_1062, N.player, ref S[6815]);
p_1064 = J.Get(self, N.pos, ref S[6816]);
Val toP_1065 = J.M(v3_30, N.set, ref S[6817], (J.Xn(J.Get(pl_1063, N.pos, ref S[6818]), ref S[6819]) - J.Xn(p_1064, ref S[6820])), 0d, (J.Zn(J.Get(pl_1063, N.pos, ref S[6821]), ref S[6822]) - J.Zn(p_1064, ref S[6823])));
double dP_1066 = (J.T(out double t371, J.N(J.M(toP_1065, N.length, ref S[6824]))) ? t371 : 1d);
bool move_1067(double vx_1070, double vz_1071) { double nx_1072 = (J.Xn(p_1064, ref S[6825]) + (vx_1070 * J.N(dt_1061)));
double nz_1073 = (J.Zn(p_1064, ref S[6826]) + (vz_1071 * J.N(dt_1061)));
double gy_1074 = M_world.groundAt_144(nx_1072, nz_1073, (J.Yn(p_1064, ref S[6827]) + 2d));
if ((((gy_1074 == (-double.PositiveInfinity)) || (gy_1074 < (J.Yn(p_1064, ref S[6829]) - 2.5d))) || (Lib.Hypot((nx_1072 - J.Xn(J.Get(self, N.home, ref S[6834]), ref S[6835])), (nz_1073 - J.Zn(J.Get(self, N.home, ref S[6836]), ref S[6837]))) > 22d))) { return false;
}
_ = J.Set(p_1064, N.x, ref S[6838], nx_1072);
_ = J.Set(p_1064, N.z, ref S[6839], nz_1073);
_ = J.Set(p_1064, N.y, ref S[6840], gy_1074);
return true;
}
Val face_1068(double x_1075, double z_1076, double k_1077) { double want_1078 = Lib.Atan2(x_1075, z_1076);
double d_1079 = (want_1078 - J.Gn(self, N.yaw, ref S[6841]));
_ = (d_1079 = Lib.Atan2(Lib.Sin(d_1079), Lib.Cos(d_1079)));
_ = J.Set(self, N.yaw, ref S[6843], (J.Gn(self, N.yaw, ref S[6842]) + Lib.Max(((-k_1077) * J.N(dt_1061)), Lib.Min((k_1077 * J.N(dt_1061)), d_1079))));
return default(Val);
}
Val walk_1069(double k_1080) { _ = J.M(J.Get(self, N.legs, ref S[6844]), N.forEach, ref S[6845], J.F2((_353, g_1081, i_1082) => (Val)(J.Set(J.Get(g_1081, N.rotation, ref S[6848]), N.x, ref S[6849], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6847])) * k_1080) + (J.N(i_1082) * Math.PI))) * 0.5d)))));
_ = J.M(J.Get(self, N.arms, ref S[6850]), N.forEach, ref S[6851], J.F2((_354, g_1083, i_1084) => (Val)(J.Set(J.Get(g_1083, N.rotation, ref S[6854]), N.x, ref S[6855], ((-Lib.Sin(((J.N(J.Get(self, N.t, ref S[6853])) * k_1080) + (J.N(i_1084) * Math.PI)))) * 0.4d)))));
return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[6856]))) { _ = J.Set(self, N.bakeT, ref S[6858], (J.Gn(self, N.bakeT, ref S[6857]) - J.N(dt_1061)));
double tx_1085 = (J.Xn(J.Get(self, N.pool, ref S[6859]), ref S[6860]) - J.Xn(p_1064, ref S[6861]));
double tz_1086 = (J.Zn(J.Get(self, N.pool, ref S[6862]), ref S[6863]) - J.Zn(p_1064, ref S[6864]));
double d_1087 = Lib.Hypot(tx_1085, tz_1086);
_ = face_1068(tx_1085, tz_1086, 2d);
if ((d_1087 > 1.5d)) { _ = move_1067(((tx_1085 / d_1087) * 1.6d), ((tz_1086 / d_1087) * 1.6d));
}
_ = walk_1069(4d);
if ((Lib.Random() < (J.N(dt_1061) * 6d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[6865], (J.Xn(p_1064, ref S[6866]) + ((Lib.Random() - 0.5d) * 2d)), ((J.Yn(p_1064, ref S[6867]) + 3d) + (Lib.Random() * 2d)), (J.Zn(p_1064, ref S[6868]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 1.2d, 0d), J.O(L6, 16751184d, 0.6d, 0.4d));
}
if (((d_1087 < 1.8d) && (J.Gn(self, N.bakeT, ref S[6870]) > 0.6d))) { _ = J.Set(self, N.bakeT, ref S[6871], 0.6d);
_ = J.M(G_1062, N.hintOnce, ref S[6872], "slip-guard-pool", "Back in its pool, the clay goes soft again.", 5d);
}
if ((J.Gn(self, N.bakeT, ref S[6874]) <= 0d)) { _ = J.M(self, N.soften, ref S[6875]);
_ = J.Set(self, N.shotT, ref S[6876], 1.5d);
}
} else { _ = face_1068(J.Xn(toP_1065, ref S[6877]), J.Zn(toP_1065, ref S[6878]), 2.5d);
if ((dP_1066 > 6d)) { _ = move_1067((Lib.Sin(J.Gn(self, N.yaw, ref S[6879])) * 2.6d), (Lib.Cos(J.Gn(self, N.yaw, ref S[6880])) * 2.6d));
}
_ = walk_1069(5d);
if ((J.Set(self, N.shotT, ref S[6884], (J.Gn(self, N.shotT, ref S[6883]) - J.N(dt_1061))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[6885], 2.4d);
Val from_1088 = J.M(J.M(v3b_31, N.set, ref S[6886], J.X(p_1064, ref S[6887]), (J.Yn(p_1064, ref S[6888]) + 4.4d), J.Z(p_1064, ref S[6889])), N.clone, ref S[6890]);
_ = J.M(self, N.shoot, ref S[6891], from_1088, J.M(J.M(J.Get(pl_1063, N.pos, ref S[6892]), N.clone, ref S[6893]), N.setY, ref S[6894], (J.Yn(J.Get(pl_1063, N.pos, ref S[6895]), ref S[6896]) + 0.8d)), 13d, 9075304d, 0.25d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[6899]), 1d), N.rotation, ref S[6900]), N.x, ref S[6901], (-2d));
}
if ((J.Set(self, N.stompT, ref S[6905], (J.Gn(self, N.stompT, ref S[6904]) - J.N(dt_1061))) <= 0d)) { _ = J.Set(self, N.stompT, ref S[6906], 6.5d);
_ = J.M(self, N.ringOut, ref S[6907], J.M(p_1064, N.clone, ref S[6908]), 11573886d, 8d);
_ = J.M(G_1062, N.shake, ref S[6909], 0.4d);
}
}
_ = J.M(self, N.touch, ref S[6910], 2d, 5d);
_ = J.M(self, N.pose, ref S[6911]);
return default(Val);
}
public static Val Daubgiant_68_pose(Val self) { Val o_1089 = J.Get(self, N.obj, ref S[6912]);
_ = J.M(J.Get(o_1089, N.position, ref S[6913]), N.copy, ref S[6914], J.Get(self, N.pos, ref S[6915]));
_ = J.M(J.Get(o_1089, N.rotation, ref S[6916]), N.set, ref S[6917], 0d, J.Get(self, N.yaw, ref S[6918]), 0d);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[6919]), N.scale, ref S[6920]), N.setScalar, ref S[6921], (J.T(J.Get(self, N.open, ref S[6922])) ? 4d : 0.01d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6927]), N.position, ref S[6928]), N.y, ref S[6929], (J.T(J.Get(self, N.open, ref S[6925])) ? 0d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[6926])) * 3d)) * 0.06d)));
return default(Val);
}
public static Val Daubgiant_68_fireAt(Val self, Val pos_1090, Val r_1091) { if ((!J.T(J.Get(self, N.awake, ref S[6930])) || (J.N(J.M(pos_1090, N.distanceTo, ref S[6933], J.M(self, N.hitSphere, ref S[6934]))) > J.N(J.Add((Val)(2.8d), r_1091))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6935]))) { _ = J.M(self, N.hurt, ref S[6936], 1d, J.M(pos_1090, N.clone, ref S[6937]));
} else { _ = J.M(self, N.bake, ref S[6938]);
}
return (Val)(true);
}
public static Val Daubgiant_68_waterAt(Val self, Val pos_1092, Val r_1093) { if ((!J.T(J.Get(self, N.awake, ref S[6939])) || (J.N(J.M(pos_1092, N.distanceTo, ref S[6942], J.M(self, N.hitSphere, ref S[6943]))) > J.N(J.Add((Val)(2.8d), r_1093))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6944]))) { _ = J.M(self, N.soften, ref S[6945]);
_ = J.M(J.Get(self, N.G, ref S[6946]), N.hintOnce, ref S[6947], "slip-guard-wet", "Water softens it again. Not that!", 5d);
}
return (Val)(true);
}
public static Val Daubgiant_68_gust(Val self, Val pl_1094, Val f_1095) { if (!J.T(J.Get(self, N.awake, ref S[6948]))) { return default(Val);
}
double dx_1096 = (J.Xn(J.Get(self, N.pos, ref S[6949]), ref S[6950]) - J.Xn(J.Get(pl_1094, N.pos, ref S[6951]), ref S[6952]));
double dz_1097 = (J.Zn(J.Get(self, N.pos, ref S[6953]), ref S[6954]) - J.Zn(J.Get(pl_1094, N.pos, ref S[6955]), ref S[6956]));
double d_1098 = Lib.Hypot(dx_1096, dz_1097);
if (((d_1098 < 9d) && ((((dx_1096 * J.Xn(f_1095, ref S[6959])) + (dz_1097 * J.Zn(f_1095, ref S[6960]))) / (J.T(out double t377, d_1098) ? t377 : 1d)) > 0.4d))) { if (J.T(J.Get(self, N.open, ref S[6961]))) { _ = J.M(self, N.hurt, ref S[6962], 1d, J.M(J.M(self, N.hitSphere, ref S[6963]), N.clone, ref S[6964]));
} else { _ = J.M(self, N.clang, ref S[6965], J.M(J.M(self, N.hitSphere, ref S[6966]), N.clone, ref S[6967]));
}
}
return default(Val);
}
public static Val Daubgiant_68_pound(Val self, Val q_1099) { if ((J.T(J.Get(self, N.open, ref S[6968])) && (Lib.Hypot((J.Xn(q_1099, ref S[6975]) - J.Xn(J.Get(self, N.pos, ref S[6976]), ref S[6977])), (J.Zn(q_1099, ref S[6978]) - J.Zn(J.Get(self, N.pos, ref S[6979]), ref S[6980]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[6981], 2d, J.M(q_1099, N.clone, ref S[6982]));
}
return default(Val);
}
public static Val Daubgiant_68_solidHit(Val self, Val pos_1100) { return (J.T(out Val t378, J.Get(self, N.awake, ref S[6983])) ? (Val)((J.N(J.M(pos_1100, N.distanceTo, ref S[6986], J.M(self, N.hitSphere, ref S[6987]))) < 2.4d)) : t378);
}
public static Val Daubgiant_68_targets(Val self, Val consider_1101, Val wantFire_1102, Val wantWater_1103) { if (!J.T(J.Get(self, N.awake, ref S[6988]))) { return default(Val);
}
Val k_1104 = J.Get(J.Get(J.Get(self, N.G, ref S[6989]), N.spells, ref S[6990]), N.kind, ref S[6991]);
if (((J.T(wantFire_1102) || J.Eq(k_1104, (Val)("ember"))) || (J.T(J.Get(self, N.open, ref S[6992])) && J.Eq(k_1104, (Val)("gale"))))) { _ = J.C(consider_1101, J.M(J.M(self, N.hitSphere, ref S[6993]), N.clone, ref S[6994]), 0.5d);
}
return default(Val);
}
public static Val CanopyKing_74_ctor(Val self, Val G_1105) { _ = Guardian_35_ctor(self, G_1105, "sway", "the Canopy King", "sway", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6995], "heart31");
_ = J.Set(self, N.intro, ref S[6996], "Lord of the high boughs");
_ = J.Set(self, N.hint, ref S[6997], "Up in the vines it is out of reach. Watch which vine it eyes, and burn that vine before it lands.");
_ = J.Set(self, N.home, ref S[7002], M_world.P_147((Val)("sway"), J.Xn(J.Get(M_world.SW_112, N.guard, ref S[6998]), ref S[6999]), J.Zn(J.Get(M_world.SW_112, N.guard, ref S[7000]), ref S[7001]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[7003]), N.copy, ref S[7004], J.Get(self, N.home, ref S[7005]));
_ = J.Set(self, N.yaw, ref S[7006], 0d);
_ = J.Set(self, N.mode, ref S[7007], "sleep");
_ = J.Set(self, N.vine, ref S[7008], (-1d));
_ = J.Set(self, N.next, ref S[7009], (-1d));
_ = J.Set(self, N.modeT, ref S[7010], 0d);
_ = J.Set(self, N.shotT, ref S[7011], 2d);
_ = J.Set(self, N.vy, ref S[7012], 0d);
_ = J.Set(self, N.H, ref S[7013], (Val)new Three.Vector3());
_ = J.Set(self, N.Hs, ref S[7014], (Val)new Three.Vector3());
Val b_1106 = J.Set(self, N.body, ref S[7015], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7016]), N.add, ref S[7017], b_1106);
{ Val q_1107 = J.M(M_beasts.BEASTS_24, N.king, ref S[7018], b_1106, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.arms, ref S[7020], J.Get(q_1107, N.arms, ref S[7019]));
_ = J.Set(self, N.legs, ref S[7022], J.Get(q_1107, N.legs, ref S[7021]));
_ = J.Set(self, N.eyes, ref S[7024], J.Get(q_1107, N.eyes, ref S[7023]));
}
_ = J.Set(self, N.glow, ref S[7025], M_fx.glowSprite_24((Val)(11071626d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7028]), N.position, ref S[7029]), N.y, ref S[7030], 2.3d);
_ = J.M(J.Get(self, N.obj, ref S[7031]), N.add, ref S[7032], J.Get(self, N.glow, ref S[7033]));
_ = J.M(self, N.sleepPose, ref S[7034]);
return default(Val);
}
public static Val CanopyKing_74_vines(Val self) { return (J.T(out Val t380, (J.NN(out Val t381, J.Get(J.Get(self, N.G, ref S[7035]), N.sway, ref S[7036])) ? J.Get(t381, N.kingVines, ref S[7037]) : default(Val))) ? t380 : J.A());
}
public static Val CanopyKing_74_hold(Val self, Val i_1108, Val out_1109) { Val l_1110 = J.GetK(J.M(self, N.vines, ref S[7038]), i_1108);
if (!J.T(l_1110)) { return J.M(out_1109, N.copy, ref S[7039], J.Get(self, N.home, ref S[7040]));
}
Val u_1111 = J.M(J.M(v3_30, N.subVectors, ref S[7041], J.Get(l_1110, N.T, ref S[7042]), J.Get(l_1110, N.A, ref S[7043])), N.normalize, ref S[7044]);
return J.M(J.M(out_1109, N.copy, ref S[7045], J.Get(l_1110, N.A, ref S[7046])), N.addScaledVector, ref S[7047], u_1111, Lib.Min(HOLD_72, (J.Gn(l_1110, N.Lc, ref S[7048]) - 0.5d)));
}
public static Val CanopyKing_74_whole(Val self, Val l_1112) { return (Val)((J.N(J.Get(l_1112, N.L, ref S[7051])) >= (J.N(J.Get(l_1112, N.L0, ref S[7052])) - 0.5d)));
}
public static Val CanopyKing_74_unmark(Val self) { { Arr t382 = J.It(J.M(self, N.vines, ref S[7053])); for (int it382 = 0; it382 < t382.n; it382++) { Val l_1113 = t382.a[it382];
{ _ = J.Set(l_1113, N.mark, ref S[7054], false);
} } }
return default(Val);
}
public static Val CanopyKing_74_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7055], "sleep");
_ = J.M(self, N.unmark, ref S[7056]);
_ = J.M(J.M(J.Get(self, N.pos, ref S[7057]), N.copy, ref S[7058], J.Get(self, N.home, ref S[7059])), N.add, ref S[7060], J.M(v3_30, N.set, ref S[7061], 0d, 0d, 4.2d));
_ = J.Set(J.Get(self, N.pos, ref S[7069]), N.y, ref S[7070], M_world.groundAt_144(J.Xn(J.Get(self, N.pos, ref S[7063]), ref S[7064]), J.Zn(J.Get(self, N.pos, ref S[7065]), ref S[7066]), (J.Yn(J.Get(self, N.pos, ref S[7067]), ref S[7068]) + 4d)));
_ = J.Set(self, N.yaw, ref S[7071], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7072]), N.position, ref S[7073]), N.copy, ref S[7074], J.Get(self, N.pos, ref S[7075]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7076]), N.rotation, ref S[7077]), N.set, ref S[7078], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7081]), N.position, ref S[7082]), N.y, ref S[7083], (-0.6d));
_ = J.M(J.Get(self, N.arms, ref S[7084]), N.forEach, ref S[7085], J.F1((_368, a_1114) => J.M(J.Get(a_1114, N.rotation, ref S[7086]), N.set, ref S[7087], 0d, 0d, 0d)));
_ = J.Set(J.Get(self, N.obj, ref S[7090]), N.visible, ref S[7091], !J.T(J.Get(self, N.dead, ref S[7089])));
return default(Val);
}
public static Val CanopyKing_74_reset(Val self) { _ = Guardian_35_reset(self);
_ = J.Set(self, N.vine, ref S[7092], (-1d));
return default(Val);
}
public static Val CanopyKing_74_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7093]), (Val)("down")));
}
public static Val CanopyKing_74_hitSphere(Val self) { return (J.Eq(J.Get(self, N.mode, ref S[7094]), (Val)("down")) ? J.M(v3b_31, N.set, ref S[7095], J.X(J.Get(self, N.pos, ref S[7096]), ref S[7097]), (J.Yn(J.Get(self, N.pos, ref S[7098]), ref S[7099]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[7100]), ref S[7101])) : J.M(v3b_31, N.set, ref S[7102], J.X(J.Get(self, N.pos, ref S[7103]), ref S[7104]), (J.Yn(J.Get(self, N.pos, ref S[7105]), ref S[7106]) + 2.6d), J.Z(J.Get(self, N.pos, ref S[7107]), ref S[7108])));
}
public static Val CanopyKing_74_close(Val self) { if (J.Eq(J.Get(self, N.mode, ref S[7109]), (Val)("down"))) { _ = J.Set(self, N.modeT, ref S[7111], Lib.Min(J.Gn(self, N.modeT, ref S[7110]), 0.4d));
}
return default(Val);
}
public static Val CanopyKing_74_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.M(self, N.climb, ref S[7112]);
return default(Val);
}
public static Val CanopyKing_74_pick(Val self, Val toPlayer_1115) { Val q_1118 = default(Val);
Val best_1119 = default(Val);
double bd_1120 = default(double);
Val G_1116 = J.Get(self, N.G, ref S[7113]);
Val vs_1117 = J.M(self, N.vines, ref S[7114]);
q_1118 = (J.T(toPlayer_1115) ? J.Get(J.Get(G_1116, N.player, ref S[7115]), N.pos, ref S[7116]) : J.Get(self, N.pos, ref S[7117]));
best_1119 = (Val)((-1d));
bd_1120 = 1000000000d;
_ = J.M(vs_1117, N.forEach, ref S[7118], J.F2((_375, l_1121, i_1122) => { if ((J.Eq(i_1122, J.Get(self, N.vine, ref S[7119])) || !J.T(J.M(self, N.whole, ref S[7120], l_1121)))) { return default(Val);
}
double d_1123 = Lib.Hypot((J.Xn(J.Get(l_1121, N.T, ref S[7121]), ref S[7122]) - J.Xn(q_1118, ref S[7123])), (J.Zn(J.Get(l_1121, N.T, ref S[7124]), ref S[7125]) - J.Zn(q_1118, ref S[7126])));
if ((d_1123 < bd_1120)) { _ = (bd_1120 = d_1123);
_ = (best_1119 = i_1122);
}
return default(Val);
}));
return best_1119;
}
public static Val CanopyKing_74_climb(Val self) { Val j_1124 = J.M(self, N.pick, ref S[7127], false);
if ((J.N(j_1124) < 0d)) { _ = J.Set(self, N.mode, ref S[7128], "wait");
return default(Val);
}
_ = J.Set(self, N.vine, ref S[7129], (-1d));
_ = J.Set(self, N.next, ref S[7130], j_1124);
_ = J.Set(self, N.mode, ref S[7131], "leap");
_ = J.Set(self, N.modeT, ref S[7132], 0d);
_ = J.M(J.Get(self, N.Hs, ref S[7133]), N.set, ref S[7134], J.X(J.Get(self, N.pos, ref S[7135]), ref S[7136]), (J.Yn(J.Get(self, N.pos, ref S[7137]), ref S[7138]) + BELOW_73), J.Z(J.Get(self, N.pos, ref S[7139]), ref S[7140]));
_ = M_audio.sfx_20((Val)("jump"), 1d);
return default(Val);
}
public static Val CanopyKing_74_update(Val self, Val dt_1125) { Val p_1128 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[7141]))) { _ = J.Set(J.Get(self, N.obj, ref S[7143]), N.visible, ref S[7144], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7145], dt_1125))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[7146]), N.position, ref S[7147]), N.copy, ref S[7148], J.Get(self, N.pos, ref S[7149]));
return default(Val);
}
Val G_1126 = J.Get(self, N.G, ref S[7150]);
Val pl_1127 = J.Get(G_1126, N.player, ref S[7151]);
p_1128 = J.Get(self, N.pos, ref S[7152]);
Val vs_1129 = J.M(self, N.vines, ref S[7153]);
_ = J.Set(self, N.modeT, ref S[7155], J.Add(J.Get(self, N.modeT, ref S[7154]), dt_1125));
Val face_1130(double x_1131, double z_1132, double k_1133) { double want_1134 = Lib.Atan2((x_1131 - J.Xn(p_1128, ref S[7156])), (z_1132 - J.Zn(p_1128, ref S[7157])));
double d_1135 = (want_1134 - J.Gn(self, N.yaw, ref S[7158]));
_ = (d_1135 = Lib.Atan2(Lib.Sin(d_1135), Lib.Cos(d_1135)));
_ = J.Set(self, N.yaw, ref S[7160], (J.Gn(self, N.yaw, ref S[7159]) + Lib.Max(((-k_1133) * J.N(dt_1125)), Lib.Min((k_1133 * J.N(dt_1125)), d_1135))));
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7163]), N.position, ref S[7164]), N.y, ref S[7165], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7168]), N.rotation, ref S[7169]), N.x, ref S[7170], 0d);
if ((J.Eq(J.Get(self, N.mode, ref S[7171]), (Val)("hang")) || J.Eq(J.Get(self, N.mode, ref S[7172]), (Val)("eye")))) { Val l_1136 = J.GetK(vs_1129, J.Get(self, N.vine, ref S[7173]));
_ = J.M(self, N.hold, ref S[7174], J.Get(self, N.vine, ref S[7175]), J.Get(self, N.H, ref S[7176]));
_ = J.M(p_1128, N.set, ref S[7177], J.X(J.Get(self, N.H, ref S[7178]), ref S[7179]), (J.Yn(J.Get(self, N.H, ref S[7180]), ref S[7181]) - BELOW_73), J.Z(J.Get(self, N.H, ref S[7182]), ref S[7183]));
if (J.T(l_1136)) { double tx_1137 = (J.Xn(J.Get(pl_1127, N.pos, ref S[7184]), ref S[7185]) - J.Xn(J.Get(l_1136, N.T, ref S[7186]), ref S[7187]));
double tz_1138 = (J.Zn(J.Get(pl_1127, N.pos, ref S[7188]), ref S[7189]) - J.Zn(J.Get(l_1136, N.T, ref S[7190]), ref S[7191]));
double d_1139 = (J.T(out double t389, Lib.Hypot(tx_1137, tz_1138)) ? t389 : 1d);
_ = J.Set(J.Tmp(out Val t390, J.Get(l_1136, N.V, ref S[7192])), N.x, ref S[7195], (J.Xn(t390, ref S[7193]) + ((((Lib.Sin((J.N(J.Get(self, N.t, ref S[7194])) * 1.6d)) * tx_1137) / d_1139) * 6d) * J.N(dt_1125))));
_ = J.Set(J.Tmp(out Val t391, J.Get(l_1136, N.V, ref S[7196])), N.z, ref S[7199], (J.Zn(t391, ref S[7197]) + ((((Lib.Sin((J.N(J.Get(self, N.t, ref S[7198])) * 1.6d)) * tz_1138) / d_1139) * 6d) * J.N(dt_1125))));
}
_ = face_1130(J.Xn(J.Get(pl_1127, N.pos, ref S[7200]), ref S[7201]), J.Zn(J.Get(pl_1127, N.pos, ref S[7202]), ref S[7203]), 3d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7206]), 1d), N.rotation, ref S[7207]), N.x, ref S[7208], (-Math.PI));
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7212]), 0d), N.rotation, ref S[7213]), N.x, ref S[7214], (Lib.Sin((J.N(J.Get(self, N.t, ref S[7211])) * 3d)) * 0.3d));
_ = J.M(J.Get(self, N.legs, ref S[7215]), N.forEach, ref S[7216], J.F2((_379, g_1140, i_1141) => (Val)(J.Set(J.Get(g_1140, N.rotation, ref S[7219]), N.x, ref S[7220], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7218])) * 2d)), i_1141))) * 0.3d)))));
if ((J.Set(self, N.shotT, ref S[7224], (J.Gn(self, N.shotT, ref S[7223]) - J.N(dt_1125))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[7225], 2.4d);
_ = J.M(self, N.shoot, ref S[7226], J.M(J.M(v3b_31, N.set, ref S[7227], J.X(p_1128, ref S[7228]), (J.Yn(p_1128, ref S[7229]) + 3d), J.Z(p_1128, ref S[7230])), N.clone, ref S[7231]), J.M(J.M(J.Get(pl_1127, N.pos, ref S[7232]), N.clone, ref S[7233]), N.setY, ref S[7234], (J.Yn(J.Get(pl_1127, N.pos, ref S[7235]), ref S[7236]) + 0.8d)), 14d, 9071162d, 0.25d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7239]), 0d), N.rotation, ref S[7240]), N.x, ref S[7241], (-2d));
}
if ((J.Eq(J.Get(self, N.mode, ref S[7242]), (Val)("hang")) && (J.Gn(self, N.modeT, ref S[7244]) > 3.2d))) { Val j_1142 = J.M(self, N.pick, ref S[7245], true);
if ((J.N(j_1142) >= 0d)) { _ = J.Set(self, N.next, ref S[7246], j_1142);
_ = J.Set(self, N.mode, ref S[7247], "eye");
_ = J.Set(self, N.modeT, ref S[7248], 0d);
_ = J.Set(J.GetK(vs_1129, j_1142), N.mark, ref S[7249], true);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_1126, N.hintOnce, ref S[7250], "sway-guard-eye", "It eyes another vine, the one that flashes. Burn it before it lands!", 7d);
} else { _ = J.Set(self, N.modeT, ref S[7251], 0d);
}
}
if (J.Eq(J.Get(self, N.mode, ref S[7252]), (Val)("eye"))) { Val l2_1143 = J.GetK(vs_1129, J.Get(self, N.next, ref S[7253]));
if (J.T(l2_1143)) { _ = face_1130(J.Xn(J.Get(l2_1143, N.T, ref S[7254]), ref S[7255]), J.Zn(J.Get(l2_1143, N.T, ref S[7256]), ref S[7257]), 5d);
}
if ((J.Gn(self, N.modeT, ref S[7259]) > EYE_T_70)) { _ = J.Set(self, N.mode, ref S[7260], "leap");
_ = J.Set(self, N.modeT, ref S[7261], 0d);
_ = J.M(J.Get(self, N.Hs, ref S[7262]), N.copy, ref S[7263], J.Get(self, N.H, ref S[7264]));
_ = J.Set(self, N.vine, ref S[7265], (-1d));
_ = M_audio.sfx_20((Val)("jump"), 1d);
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7266]), (Val)("leap"))) { double s_1144 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7267]) / LEAP_T_71));
Val l_1145 = J.GetK(vs_1129, J.Get(self, N.next, ref S[7268]));
_ = J.M(self, N.hold, ref S[7269], J.Get(self, N.next, ref S[7270]), J.Get(self, N.H, ref S[7271]));
Val at_1146 = J.M(v3_30, N.lerpVectors, ref S[7272], J.Get(self, N.Hs, ref S[7273]), J.Get(self, N.H, ref S[7274]), s_1144);
_ = J.Set(at_1146, N.y, ref S[7276], (J.Yn(at_1146, ref S[7275]) + (4d * Lib.Sin((Math.PI * s_1144)))));
_ = J.M(p_1128, N.set, ref S[7277], J.X(at_1146, ref S[7278]), (J.Yn(at_1146, ref S[7279]) - BELOW_73), J.Z(at_1146, ref S[7280]));
if (J.T(l_1145)) { _ = face_1130(J.Xn(J.Get(l_1145, N.T, ref S[7281]), ref S[7282]), J.Zn(J.Get(l_1145, N.T, ref S[7283]), ref S[7284]), 6d);
}
_ = J.M(J.Get(self, N.arms, ref S[7285]), N.forEach, ref S[7286], J.F1((_380, a_1147) => (Val)(J.Set(J.Get(a_1147, N.rotation, ref S[7288]), N.x, ref S[7289], (-2.6d)))));
_ = J.M(J.Get(self, N.legs, ref S[7290]), N.forEach, ref S[7291], J.F1((_381, g_1148) => (Val)(J.Set(J.Get(g_1148, N.rotation, ref S[7293]), N.x, ref S[7294], 0.6d))));
if ((s_1144 >= 1d)) { if (J.T(l_1145)) { _ = J.Set(l_1145, N.mark, ref S[7295], false);
}
if ((J.T(l_1145) && J.T(J.M(self, N.whole, ref S[7296], l_1145)))) { _ = J.Set(self, N.vine, ref S[7298], J.Get(self, N.next, ref S[7297]));
_ = J.Set(self, N.mode, ref S[7299], "hang");
_ = J.Set(self, N.modeT, ref S[7300], 0d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
} else { _ = J.Set(self, N.mode, ref S[7301], "fall");
_ = J.Set(self, N.vy, ref S[7302], 0d);
_ = M_audio.sfx_20((Val)("hurt"), 1d);
_ = M_fx.burst_22(J.M(J.Get(self, N.H, ref S[7303]), N.clone, ref S[7304]), J.O(L0, 30d, 16747066d, 5d, 0.6d, 0.45d));
_ = J.M(J.Get(G_1126, N.ui, ref S[7305]), N.banner, ref S[7306], "it grabbed a burning vine", "It falls!", "Hit it while it is down");
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7307]), (Val)("fall"))) { _ = J.Set(self, N.vy, ref S[7309], (J.N(J.Get(self, N.vy, ref S[7308])) - (30d * J.N(dt_1125))));
_ = J.Set(p_1128, N.y, ref S[7312], (J.Yn(p_1128, ref S[7310]) + (J.N(J.Get(self, N.vy, ref S[7311])) * J.N(dt_1125))));
double gy_1149 = M_world.groundAt_144(J.Xn(p_1128, ref S[7313]), J.Zn(p_1128, ref S[7314]), (J.Yn(p_1128, ref S[7315]) + 3d));
_ = J.M(J.Get(self, N.arms, ref S[7316]), N.forEach, ref S[7317], J.F1((_382, a_1150) => (Val)(J.Set(J.Get(a_1150, N.rotation, ref S[7319]), N.x, ref S[7320], (-2d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7324]), N.rotation, ref S[7325]), N.x, ref S[7326], (-Lib.Min(1.4d, (J.Gn(self, N.modeT, ref S[7323]) * 3d))));
if ((J.Yn(p_1128, ref S[7328]) <= gy_1149)) { _ = J.Set(p_1128, N.y, ref S[7329], gy_1149);
_ = J.Set(self, N.mode, ref S[7330], "down");
_ = J.Set(self, N.modeT, ref S[7331], 0d);
_ = J.Set(self, N.took, ref S[7332], 0d);
_ = J.M(G_1126, N.shake, ref S[7333], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_input.rumble_8(0.6d, 0.5d, 200d);
_ = M_fx.burst_22(J.M(J.M(p_1128, N.clone, ref S[7334]), N.setY, ref S[7335], (J.Yn(p_1128, ref S[7336]) + 0.3d)), J.O(L29, 30d, 9075290d, 5d, 0.6d, 0.6d, true));
_ = J.M(G_1126, N.hintOnce, ref S[7337], "sway-guard-down", "On its back! Anything hurts it now; a ground pound beside it hurts twice.", 7d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7338]), (Val)("down"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[7341]), N.rotation, ref S[7342]), N.x, ref S[7343], (-1.4d));
_ = J.M(J.Get(self, N.arms, ref S[7344]), N.forEach, ref S[7345], J.F2((_383, a_1151, i_1152) => (Val)(J.Set(J.Get(a_1151, N.rotation, ref S[7348]), N.x, ref S[7349], ((-1d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7347])) * 6d)), i_1152))) * 0.4d))))));
_ = J.M(self, N.touch, ref S[7350], 2.4d, 2.5d);
if ((J.Gn(self, N.modeT, ref S[7352]) > DOWN_T_69)) { _ = J.M(self, N.ringOut, ref S[7353], J.M(p_1128, N.clone, ref S[7354]), 10145914d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(self, N.climb, ref S[7355]);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7356]), (Val)("wait"))) { _ = J.M(self, N.touch, ref S[7357], 2.2d, 4.5d);
_ = face_1130(J.Xn(J.Get(pl_1127, N.pos, ref S[7358]), ref S[7359]), J.Zn(J.Get(pl_1127, N.pos, ref S[7360]), ref S[7361]), 2d);
if ((J.Gn(self, N.modeT, ref S[7363]) > 0.5d)) { _ = J.Set(self, N.modeT, ref S[7364], 0d);
_ = J.M(self, N.climb, ref S[7365]);
}
}




_ = J.M(self, N.pose, ref S[7366]);
return default(Val);
}
public static Val CanopyKing_74_pose(Val self) { Val o_1153 = J.Get(self, N.obj, ref S[7367]);
_ = J.M(J.Get(o_1153, N.position, ref S[7368]), N.copy, ref S[7369], J.Get(self, N.pos, ref S[7370]));
_ = J.Set(J.Get(o_1153, N.rotation, ref S[7373]), N.y, ref S[7374], J.Get(self, N.yaw, ref S[7372]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[7375]), N.scale, ref S[7376]), N.setScalar, ref S[7377], (J.T(J.Get(self, N.open, ref S[7378])) ? 4d : 0.01d));
return default(Val);
}
public static Val CanopyKing_74_fireAt(Val self, Val pos_1154, Val r_1155) { if (((!J.T(J.Get(self, N.awake, ref S[7379])) || J.Eq(J.Get(self, N.mode, ref S[7380]), (Val)("sleep"))) || (J.N(J.M(pos_1154, N.distanceTo, ref S[7383], J.M(self, N.hitSphere, ref S[7384]))) > J.N(J.Add((Val)(2.4d), r_1155))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[7385]))) { _ = J.M(self, N.hurt, ref S[7386], 1d, J.M(pos_1154, N.clone, ref S[7387]));
} else { _ = J.M(self, N.clang, ref S[7388], J.M(pos_1154, N.clone, ref S[7389]));
}
return (Val)(true);
}
public static Val CanopyKing_74_waterAt(Val self, Val pos_1156, Val r_1157) { return (J.T(out Val t404, (J.T(out Val t405, J.Get(self, N.awake, ref S[7390])) ? J.Get(self, N.open, ref S[7391]) : t405)) ? (Val)((J.N(J.M(pos_1156, N.distanceTo, ref S[7394], J.M(self, N.hitSphere, ref S[7395]))) < J.N(J.Add((Val)(2.4d), r_1157)))) : t404);
}
public static Val CanopyKing_74_gust(Val self, Val pl_1158, Val f_1159) { if ((!J.T(J.Get(self, N.awake, ref S[7396])) || !J.T(J.Get(self, N.open, ref S[7397])))) { return default(Val);
}
double dx_1160 = (J.Xn(J.Get(self, N.pos, ref S[7398]), ref S[7399]) - J.Xn(J.Get(pl_1158, N.pos, ref S[7400]), ref S[7401]));
double dz_1161 = (J.Zn(J.Get(self, N.pos, ref S[7402]), ref S[7403]) - J.Zn(J.Get(pl_1158, N.pos, ref S[7404]), ref S[7405]));
double d_1162 = Lib.Hypot(dx_1160, dz_1161);
if (((d_1162 < 9d) && ((((dx_1160 * J.Xn(f_1159, ref S[7408])) + (dz_1161 * J.Zn(f_1159, ref S[7409]))) / (J.T(out double t407, d_1162) ? t407 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[7410], 1d, J.M(J.M(self, N.hitSphere, ref S[7411]), N.clone, ref S[7412]));
}
return default(Val);
}
public static Val CanopyKing_74_pound(Val self, Val q_1163) { if ((J.T(J.Get(self, N.open, ref S[7413])) && (Lib.Hypot((J.Xn(q_1163, ref S[7420]) - J.Xn(J.Get(self, N.pos, ref S[7421]), ref S[7422])), (J.Zn(q_1163, ref S[7423]) - J.Zn(J.Get(self, N.pos, ref S[7424]), ref S[7425]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[7426], 2d, J.M(q_1163, N.clone, ref S[7427]));
}
return default(Val);
}
public static Val CanopyKing_74_solidHit(Val self, Val pos_1164) { return (J.T(out Val t408, (J.T(out Val t409, J.Get(self, N.awake, ref S[7428])) ? J.Get(self, N.open, ref S[7429]) : t409)) ? (Val)((J.N(J.M(pos_1164, N.distanceTo, ref S[7432], J.M(self, N.hitSphere, ref S[7433]))) < 2.2d)) : t408);
}
public static Val CanopyKing_74_targets(Val self, Val consider_1165, Val wantFire_1166, Val wantWater_1167) { if (((!J.T(J.Get(self, N.awake, ref S[7434])) || !J.T(J.Get(self, N.open, ref S[7435]))) || J.T(wantWater_1167))) { return default(Val);
}
Val k_1168 = J.Get(J.Get(J.Get(self, N.G, ref S[7436]), N.spells, ref S[7437]), N.kind, ref S[7438]);
if (((J.T(wantFire_1166) || J.Eq(k_1168, (Val)("ember"))) || J.Eq(k_1168, (Val)("gale")))) { _ = J.C(consider_1165, J.M(J.M(self, N.hitSphere, ref S[7439]), N.clone, ref S[7440]), 0.5d);
}
return default(Val);
}
public static Val Hornback_78_ctor(Val self, Val G_1169) { _ = Guardian_35_ctor(self, G_1169, "span", "the Hornback", "span", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[7441], "heart32");
_ = J.Set(self, N.intro, ref S[7442], "Keeper of the high crag");
_ = J.Set(self, N.hint, ref S[7443], "Blows glance off its horns. Raise a tower until its line runs down to the crag, and ride in fast.");
Val c_1170 = M_world.P_147((Val)("span"), J.Xn(J.Get(M_world.SP_110, N.crag, ref S[7444]), ref S[7445]), J.Zn(J.Get(M_world.SP_110, N.crag, ref S[7446]), ref S[7447]), 0d);
_ = J.Set(c_1170, N.y, ref S[7451], M_world.groundAt_144(J.Xn(c_1170, ref S[7448]), J.Zn(c_1170, ref S[7449]), (J.Yn(c_1170, ref S[7450]) + 30d)));
_ = J.Set(self, N.home, ref S[7452], c_1170);
_ = J.M(J.Get(self, N.pos, ref S[7453]), N.copy, ref S[7454], c_1170);
_ = J.Set(self, N.yaw, ref S[7455], 0d);
_ = J.Set(self, N.mode, ref S[7456], "sleep");
_ = J.Set(self, N.modeT, ref S[7457], 0d);
_ = J.Set(self, N.shotT, ref S[7458], 2d);
_ = J.Set(self, N.from, ref S[7459], (Val)new Three.Vector3());
_ = J.Set(self, N.to, ref S[7460], (Val)new Three.Vector3());
Val b_1171 = J.Set(self, N.body, ref S[7461], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7462]), N.add, ref S[7463], b_1171);
{ Val q_1172 = J.M(M_beasts.BEASTS_24, N.hornback, ref S[7464], b_1171, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.horns, ref S[7466], J.Get(q_1172, N.horns, ref S[7465]));
_ = J.Set(self, N.legs, ref S[7468], J.Get(q_1172, N.legs, ref S[7467]));
_ = J.Set(self, N.eyes, ref S[7470], J.Get(q_1172, N.eyes, ref S[7469]));
}
_ = J.Set(self, N.glow, ref S[7471], M_fx.glowSprite_24((Val)(16765066d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7474]), N.position, ref S[7475]), N.y, ref S[7476], 2.4d);
_ = J.M(J.Get(self, N.obj, ref S[7477]), N.add, ref S[7478], J.Get(self, N.glow, ref S[7479]));
_ = J.M(self, N.sleepPose, ref S[7480]);
return default(Val);
}
public static Val Hornback_78_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7481], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[7482]), N.copy, ref S[7483], J.Get(self, N.home, ref S[7484]));
_ = J.Set(self, N.yaw, ref S[7485], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7486]), N.position, ref S[7487]), N.copy, ref S[7488], J.Get(self, N.pos, ref S[7489]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7490]), N.rotation, ref S[7491]), N.set, ref S[7492], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7495]), N.position, ref S[7496]), N.y, ref S[7497], (-0.9d));
_ = J.M(J.Get(self, N.legs, ref S[7498]), N.forEach, ref S[7499], J.F1((_393, g_1173) => (Val)(J.Set(J.Get(g_1173, N.rotation, ref S[7501]), N.x, ref S[7502], 1.4d))));
_ = J.Set(J.Get(self, N.obj, ref S[7505]), N.visible, ref S[7506], !J.T(J.Get(self, N.dead, ref S[7504])));
return default(Val);
}
public static Val Hornback_78_reset(Val self) { _ = Guardian_35_reset(self);
if (J.NN(out Val t414, J.Get(J.Get(self, N.G, ref S[7507]), N.span, ref S[7508]))) { _ = J.M(t414, N.sink, ref S[7509], J.Get(J.Get(J.Get(self, N.G, ref S[7510]), N.span, ref S[7511]), N.kingTowers, ref S[7512])); }
return default(Val);
}
public static Val Hornback_78_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7513]), (Val)("down")));
}
public static Val Hornback_78_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[7514], J.X(J.Get(self, N.pos, ref S[7515]), ref S[7516]), (J.Yn(J.Get(self, N.pos, ref S[7517]), ref S[7518]) + (J.Eq(J.Get(self, N.mode, ref S[7519]), (Val)("down")) ? 1.4d : 2.6d)), J.Z(J.Get(self, N.pos, ref S[7520]), ref S[7521]));
}
public static Val Hornback_78_close(Val self) { if (J.Eq(J.Get(self, N.mode, ref S[7522]), (Val)("down"))) { _ = J.Set(self, N.modeT, ref S[7524], Lib.Min(J.Gn(self, N.modeT, ref S[7523]), (HB_DOWN_76 - 0.4d)));
}
return default(Val);
}
public static Val Hornback_78_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.Set(self, N.mode, ref S[7525], "stand");
_ = J.Set(self, N.modeT, ref S[7526], 0d);
_ = J.Set(self, N.shotT, ref S[7527], 1.5d);
return default(Val);
}
public static Val Hornback_78_rammed(Val self, Val v_1174, Val l_1175) { if ((!J.T(J.Get(self, N.awake, ref S[7528])) || !J.Eq(J.Get(self, N.mode, ref S[7529]), (Val)("stand")))) { return (Val)(false);
}
Val G_1176 = J.Get(self, N.G, ref S[7530]);
Val e_1177 = J.Get(l_1175, N.B, ref S[7531]);
double d_1178 = Lib.Hypot((J.Xn(e_1177, ref S[7532]) - J.Xn(J.Get(self, N.pos, ref S[7533]), ref S[7534])), (J.Zn(e_1177, ref S[7535]) - J.Zn(J.Get(self, N.pos, ref S[7536]), ref S[7537])));
if ((d_1178 > 5d)) { return (Val)(false);
}
if ((J.N(v_1174) < RAM_V_75)) { _ = J.M(G_1176, N.hintOnce, ref S[7538], "span-guard-slow", "Too slow to shift it. Raise the tower higher so the line runs down faster.", 8d);
return (Val)(false);
}
double ax_1179 = (J.Xn(J.Get(self, N.pos, ref S[7539]), ref S[7540]) - J.Xn(J.Get(l_1175, N.A, ref S[7541]), ref S[7542]));
double az_1180 = (J.Zn(J.Get(self, N.pos, ref S[7543]), ref S[7544]) - J.Zn(J.Get(l_1175, N.A, ref S[7545]), ref S[7546]));
double al_1181 = (J.T(out double t415, Lib.Hypot(ax_1179, az_1180)) ? t415 : 1d);
_ = J.M(J.Get(self, N.from, ref S[7547]), N.copy, ref S[7548], J.Get(self, N.pos, ref S[7549]));
_ = J.M(J.Get(self, N.to, ref S[7550]), N.set, ref S[7551], (J.Xn(J.Get(self, N.pos, ref S[7552]), ref S[7553]) + ((ax_1179 / al_1181) * ((J.Gn(J.Get(M_world.SP_110, N.crag, ref S[7554]), N.r, ref S[7555]) * 1.6d) + 4.5d))), 0d, (J.Zn(J.Get(self, N.pos, ref S[7556]), ref S[7557]) + ((az_1180 / al_1181) * ((J.Gn(J.Get(M_world.SP_110, N.crag, ref S[7558]), N.r, ref S[7559]) * 1.6d) + 4.5d))));
_ = J.Set(J.Get(self, N.to, ref S[7567]), N.y, ref S[7568], M_world.groundAt_144(J.Xn(J.Get(self, N.to, ref S[7561]), ref S[7562]), J.Zn(J.Get(self, N.to, ref S[7563]), ref S[7564]), (J.Yn(J.Get(self, N.home, ref S[7565]), ref S[7566]) - 2d)));
_ = J.Set(self, N.mode, ref S[7569], "fall");
_ = J.Set(self, N.modeT, ref S[7570], 0d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = J.M(G_1176, N.shake, ref S[7571], 0.6d);
_ = M_input.rumble_8(1d, 0.7d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[7572]), N.clone, ref S[7573]), N.setY, ref S[7574], (J.Yn(J.Get(self, N.pos, ref S[7575]), ref S[7576]) + 2.4d)), J.O(L0, 40d, 16769184d, 7d, 0.6d, 0.5d));
_ = J.M(J.Get(G_1176, N.ui, ref S[7577]), N.banner, ref S[7578], "rammed off its crag", "It falls!", "Hit it while it is down");
return (Val)(true);
}
public static Val Hornback_78_update(Val self, Val dt_1182) { Val p_1185 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[7579]))) { _ = J.Set(J.Get(self, N.obj, ref S[7581]), N.visible, ref S[7582], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7583], dt_1182))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[7584]), N.position, ref S[7585]), N.copy, ref S[7586], J.Get(self, N.pos, ref S[7587]));
return default(Val);
}
Val G_1183 = J.Get(self, N.G, ref S[7588]);
Val pl_1184 = J.Get(G_1183, N.player, ref S[7589]);
p_1185 = J.Get(self, N.pos, ref S[7590]);
_ = J.Set(self, N.modeT, ref S[7592], J.Add(J.Get(self, N.modeT, ref S[7591]), dt_1182));
Val face_1186(double x_1187, double z_1188, double k_1189) { double want_1190 = Lib.Atan2((x_1187 - J.Xn(p_1185, ref S[7593])), (z_1188 - J.Zn(p_1185, ref S[7594])));
double d_1191 = (want_1190 - J.Gn(self, N.yaw, ref S[7595]));
_ = (d_1191 = Lib.Atan2(Lib.Sin(d_1191), Lib.Cos(d_1191)));
_ = J.Set(self, N.yaw, ref S[7597], (J.Gn(self, N.yaw, ref S[7596]) + Lib.Max(((-k_1189) * J.N(dt_1182)), Lib.Min((k_1189 * J.N(dt_1182)), d_1191))));
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7600]), N.position, ref S[7601]), N.y, ref S[7602], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7605]), N.rotation, ref S[7606]), N.x, ref S[7607], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7610]), N.rotation, ref S[7611]), N.z, ref S[7612], 0d);
if (J.Eq(J.Get(self, N.mode, ref S[7613]), (Val)("stand"))) { _ = J.M(p_1185, N.copy, ref S[7614], J.Get(self, N.home, ref S[7615]));
_ = face_1186(J.Xn(J.Get(pl_1184, N.pos, ref S[7616]), ref S[7617]), J.Zn(J.Get(pl_1184, N.pos, ref S[7618]), ref S[7619]), 3d);
_ = J.M(J.Get(self, N.legs, ref S[7620]), N.forEach, ref S[7621], J.F2((_402, g_1192, i_1193) => (Val)(J.Set(J.Get(g_1192, N.rotation, ref S[7624]), N.x, ref S[7625], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7623])) * 2d)), i_1193))) * 0.1d)))));
if ((J.Set(self, N.shotT, ref S[7629], (J.Gn(self, N.shotT, ref S[7628]) - J.N(dt_1182))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[7630], 2.6d);
_ = J.M(self, N.shoot, ref S[7631], J.M(J.M(v3b_31, N.set, ref S[7632], J.X(p_1185, ref S[7633]), (J.Yn(p_1185, ref S[7634]) + 3.2d), J.Z(p_1185, ref S[7635])), N.clone, ref S[7636]), J.M(J.M(J.Get(pl_1184, N.pos, ref S[7637]), N.clone, ref S[7638]), N.setY, ref S[7639], (J.Yn(J.Get(pl_1184, N.pos, ref S[7640]), ref S[7641]) + 0.8d)), 15d, 10127984d, 0.25d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7644]), N.rotation, ref S[7645]), N.x, ref S[7646], (-0.3d));
} else { _ = J.Set(J.Tmp(out Val t423, J.Get(J.Get(self, N.body, ref S[7647]), N.rotation, ref S[7648])), N.x, ref S[7650], (J.Xn(t423, ref S[7649]) * 0.9d));
}
if ((Math.Abs((J.Yn(J.Get(pl_1184, N.pos, ref S[7654]), ref S[7655]) - J.Yn(p_1185, ref S[7656]))) < 2.5d)) { _ = J.M(self, N.touch, ref S[7657], 2.6d, 3.5d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7658]), (Val)("fall"))) { double s_1194 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7659]) / 0.9d));
Val at_1195 = J.M(v3_30, N.lerpVectors, ref S[7660], J.Get(self, N.from, ref S[7661]), J.Get(self, N.to, ref S[7662]), s_1194);
_ = J.Set(at_1195, N.y, ref S[7664], (J.Yn(at_1195, ref S[7663]) + (3d * Lib.Sin((Math.PI * s_1194)))));
_ = J.M(p_1185, N.copy, ref S[7665], at_1195);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7668]), N.rotation, ref S[7669]), N.z, ref S[7670], (s_1194 * 2.6d));
_ = J.M(J.Get(self, N.legs, ref S[7671]), N.forEach, ref S[7672], J.F1((_403, g_1196) => (Val)(J.Set(J.Get(g_1196, N.rotation, ref S[7674]), N.x, ref S[7675], 0.8d))));
if ((s_1194 >= 1d)) { _ = J.Set(self, N.mode, ref S[7676], "down");
_ = J.Set(self, N.modeT, ref S[7677], 0d);
_ = J.Set(self, N.took, ref S[7678], 0d);
_ = J.M(G_1183, N.shake, ref S[7679], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_input.rumble_8(0.6d, 0.5d, 200d);
_ = M_fx.burst_22(J.M(J.M(p_1185, N.clone, ref S[7680]), N.setY, ref S[7681], (J.Yn(p_1185, ref S[7682]) + 0.3d)), J.O(L29, 30d, 9076848d, 5d, 0.6d, 0.6d, true));
_ = J.M(G_1183, N.hintOnce, ref S[7683], "span-guard-down", "On its back! Anything hurts it now; a ground pound beside it hurts twice.", 7d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7684]), (Val)("down"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[7687]), N.rotation, ref S[7688]), N.z, ref S[7689], 2.6d);
_ = J.M(J.Get(self, N.legs, ref S[7690]), N.forEach, ref S[7691], J.F2((_404, g_1197, i_1198) => (Val)(J.Set(J.Get(g_1197, N.rotation, ref S[7694]), N.x, ref S[7695], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7693])) * 7d)), i_1198))) * 0.6d)))));
_ = J.M(self, N.touch, ref S[7696], 2.4d, 2.5d);
if ((J.Gn(self, N.modeT, ref S[7698]) > HB_DOWN_76)) { _ = J.Set(self, N.mode, ref S[7699], "climb");
_ = J.Set(self, N.modeT, ref S[7700], 0d);
_ = J.M(J.Get(self, N.from, ref S[7701]), N.copy, ref S[7702], p_1185);
_ = M_audio.sfx_20((Val)("jump"), 1d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7703]), (Val)("climb"))) { double s_1199 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7704]) / HB_CLIMB_77));
Val at_1200 = J.M(v3_30, N.lerpVectors, ref S[7705], J.Get(self, N.from, ref S[7706]), J.Get(self, N.home, ref S[7707]), s_1199);
_ = J.Set(at_1200, N.y, ref S[7709], (J.Yn(at_1200, ref S[7708]) + (5d * Lib.Sin((Math.PI * s_1199)))));
_ = J.M(p_1185, N.copy, ref S[7710], at_1200);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7713]), N.rotation, ref S[7714]), N.z, ref S[7715], ((1d - s_1199) * 2.6d));
_ = J.M(J.Get(self, N.legs, ref S[7716]), N.forEach, ref S[7717], J.F1((_405, g_1201) => (Val)(J.Set(J.Get(g_1201, N.rotation, ref S[7719]), N.x, ref S[7720], (-0.6d)))));
if ((s_1199 >= 1d)) { _ = J.Set(self, N.mode, ref S[7721], "stand");
_ = J.Set(self, N.modeT, ref S[7722], 0d);
_ = J.Set(self, N.shotT, ref S[7723], 2d);
if (J.NN(out Val t430, J.Get(G_1183, N.span, ref S[7724]))) { _ = J.M(t430, N.sink, ref S[7725], J.Get(J.Get(G_1183, N.span, ref S[7726]), N.kingTowers, ref S[7727])); }
_ = J.M(self, N.ringOut, ref S[7728], J.M(J.Get(self, N.home, ref S[7729]), N.clone, ref S[7730]), 14207136d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_1183, N.shake, ref S[7731], 0.5d);
_ = J.M(G_1183, N.hintOnce, ref S[7732], "span-guard-stamp", "It stamps, and every tower round the field sinks back down.", 7d);
}
}



_ = J.M(self, N.pose, ref S[7733]);
return default(Val);
}
public static Val Hornback_78_pose(Val self) { Val o_1202 = J.Get(self, N.obj, ref S[7734]);
_ = J.M(J.Get(o_1202, N.position, ref S[7735]), N.copy, ref S[7736], J.Get(self, N.pos, ref S[7737]));
_ = J.Set(J.Get(o_1202, N.rotation, ref S[7740]), N.y, ref S[7741], J.Get(self, N.yaw, ref S[7739]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[7742]), N.scale, ref S[7743]), N.setScalar, ref S[7744], (J.T(J.Get(self, N.open, ref S[7745])) ? 4d : 0.01d));
return default(Val);
}
public static Val Hornback_78_fireAt(Val self, Val pos_1203, Val r_1204) { if (((!J.T(J.Get(self, N.awake, ref S[7746])) || J.Eq(J.Get(self, N.mode, ref S[7747]), (Val)("sleep"))) || (J.N(J.M(pos_1203, N.distanceTo, ref S[7750], J.M(self, N.hitSphere, ref S[7751]))) > J.N(J.Add((Val)(2.6d), r_1204))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[7752]))) { _ = J.M(self, N.hurt, ref S[7753], 1d, J.M(pos_1203, N.clone, ref S[7754]));
} else { _ = J.M(self, N.clang, ref S[7755], J.M(pos_1203, N.clone, ref S[7756]));
}
return (Val)(true);
}
public static Val Hornback_78_waterAt(Val self, Val pos_1205, Val r_1206) { return (J.T(out Val t432, (J.T(out Val t433, J.Get(self, N.awake, ref S[7757])) ? J.Get(self, N.open, ref S[7758]) : t433)) ? (Val)((J.N(J.M(pos_1205, N.distanceTo, ref S[7761], J.M(self, N.hitSphere, ref S[7762]))) < J.N(J.Add((Val)(2.6d), r_1206)))) : t432);
}
public static Val Hornback_78_gust(Val self, Val pl_1207, Val f_1208) { if ((!J.T(J.Get(self, N.awake, ref S[7763])) || !J.T(J.Get(self, N.open, ref S[7764])))) { return default(Val);
}
double dx_1209 = (J.Xn(J.Get(self, N.pos, ref S[7765]), ref S[7766]) - J.Xn(J.Get(pl_1207, N.pos, ref S[7767]), ref S[7768]));
double dz_1210 = (J.Zn(J.Get(self, N.pos, ref S[7769]), ref S[7770]) - J.Zn(J.Get(pl_1207, N.pos, ref S[7771]), ref S[7772]));
double d_1211 = Lib.Hypot(dx_1209, dz_1210);
if (((d_1211 < 9d) && ((((dx_1209 * J.Xn(f_1208, ref S[7775])) + (dz_1210 * J.Zn(f_1208, ref S[7776]))) / (J.T(out double t435, d_1211) ? t435 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[7777], 1d, J.M(J.M(self, N.hitSphere, ref S[7778]), N.clone, ref S[7779]));
}
return default(Val);
}
public static Val Hornback_78_pound(Val self, Val q_1212) { if ((J.T(J.Get(self, N.open, ref S[7780])) && (Lib.Hypot((J.Xn(q_1212, ref S[7787]) - J.Xn(J.Get(self, N.pos, ref S[7788]), ref S[7789])), (J.Zn(q_1212, ref S[7790]) - J.Zn(J.Get(self, N.pos, ref S[7791]), ref S[7792]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[7793], 2d, J.M(q_1212, N.clone, ref S[7794]));
}
return default(Val);
}
public static Val Hornback_78_solidHit(Val self, Val pos_1213) { return (J.T(out Val t436, (J.T(out Val t437, J.Get(self, N.awake, ref S[7795])) ? J.Get(self, N.open, ref S[7796]) : t437)) ? (Val)((J.N(J.M(pos_1213, N.distanceTo, ref S[7799], J.M(self, N.hitSphere, ref S[7800]))) < 2.4d)) : t436);
}
public static Val Hornback_78_targets(Val self, Val consider_1214, Val wantFire_1215, Val wantWater_1216) { if (((!J.T(J.Get(self, N.awake, ref S[7801])) || !J.T(J.Get(self, N.open, ref S[7802]))) || J.T(wantWater_1216))) { return default(Val);
}
Val k_1217 = J.Get(J.Get(J.Get(self, N.G, ref S[7803]), N.spells, ref S[7804]), N.kind, ref S[7805]);
if (((J.T(wantFire_1215) || J.Eq(k_1217, (Val)("ember"))) || J.Eq(k_1217, (Val)("gale")))) { _ = J.C(consider_1214, J.M(J.M(self, N.hitSphere, ref S[7806]), N.clone, ref S[7807]), 0.5d);
}
return default(Val);
}
public static Val Masquer_83_ctor(Val self, Val G_1218) { Val c_1219 = default(Val);
Val dark_1221 = default(Val);
Val b_1223 = default(Val);
_ = Guardian_35_ctor(self, G_1218, "mum", "the Masquer", "mum", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[7808], "heart33");
_ = J.Set(self, N.intro, ref S[7809], "Leader of the bronze troupe");
_ = J.Set(self, N.hint, ref S[7810], "Blows glance off its mask. It always stands across its ring from you. Light a bowl, and stand where it must step into the fire.");
c_1219 = M_world.P_147((Val)("mum"), J.Xn(J.Get(M_world.MF_100, N.guard, ref S[7811]), ref S[7812]), J.Zn(J.Get(M_world.MF_100, N.guard, ref S[7813]), ref S[7814]), 0d);
_ = J.Set(c_1219, N.y, ref S[7818], M_world.groundAt_144(J.Xn(c_1219, ref S[7815]), J.Zn(c_1219, ref S[7816]), (J.Yn(c_1219, ref S[7817]) + 20d)));
_ = J.Set(self, N.home, ref S[7819], c_1219);
_ = J.M(J.Get(self, N.pos, ref S[7820]), N.copy, ref S[7821], c_1219);
_ = J.Set(self, N.yaw, ref S[7822], 0d);
_ = J.Set(self, N.mode, ref S[7823], "sleep");
_ = J.Set(self, N.modeT, ref S[7824], 0d);
_ = J.Set(self, N.shotT, ref S[7825], 2d);
Val L_1220(double col_1225) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, col_1225, true)));
dark_1221 = L_1220(2760728d);
Val add_1222(Val par_1226, Val geo_1227, Val mat_1228, double x_1229, double y_1230, double z_1231) { Val m_1232 = (Val)new Three.Mesh(geo_1227, mat_1228);
_ = J.M(J.Get(m_1232, N.position, ref S[7826]), N.set, ref S[7827], x_1229, y_1230, z_1231);
_ = J.Set(m_1232, N.castShadow, ref S[7828], true);
_ = J.M(par_1226, N.add, ref S[7829], m_1232);
return m_1232;
}
b_1223 = J.Set(self, N.body, ref S[7830], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7831]), N.add, ref S[7832], b_1223);
{ Val q_1233 = J.M(M_beasts.BEASTS_24, N.masquer, ref S[7833], b_1223, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.arms, ref S[7835], J.Get(q_1233, N.arms, ref S[7834]));
_ = J.Set(self, N.mask, ref S[7837], J.Get(q_1233, N.mask, ref S[7836]));
_ = J.Set(self, N.eyes, ref S[7839], J.Get(q_1233, N.eyes, ref S[7838]));
}
_ = J.Set(self, N.cracks, ref S[7845], J.M(J.A(0.4d, (-0.5d), 1.2d), N.map, ref S[7840], J.F1((_416, a_1234) => { Val k_1235 = add_1222(b_1223, (Val)new Three.BoxGeometry(0.06d, 0.9d, 0.06d), dark_1221, (Lib.Sin(J.N(a_1234)) * 0.3d), 4.72d, 1.2d);
_ = J.Set(J.Get(k_1235, N.rotation, ref S[7842]), N.z, ref S[7843], a_1234);
_ = J.Set(k_1235, N.visible, ref S[7844], false);
return k_1235;
})));
_ = J.Set(self, N.glow, ref S[7846], M_fx.glowSprite_24((Val)(16765040d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7849]), N.position, ref S[7850]), N.y, ref S[7851], 4.4d);
_ = J.M(J.Get(self, N.obj, ref S[7852]), N.add, ref S[7853], J.Get(self, N.glow, ref S[7854]));
_ = J.Set(self, N.bowls, ref S[7871], J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[7855], J.F1((_417, k_1236) => { double a_1237 = ((J.N(k_1236) * Math.PI) / 2d);
Val q_1238 = (Val)new Three.Vector3((J.Xn(c_1219, ref S[7856]) + (Lib.Cos(a_1237) * MQ_BOWL_82)), 0d, (J.Zn(c_1219, ref S[7857]) + (Lib.Sin(a_1237) * MQ_BOWL_82)));
_ = J.Set(q_1238, N.y, ref S[7861], M_world.groundAt_144(J.Xn(q_1238, ref S[7858]), J.Zn(q_1238, ref S[7859]), (J.Yn(c_1219, ref S[7860]) + 4d)));
Val bw_1239 = J.New((Val)M_entities.Brazier_49, ("masq" + J.S(k_1236)), q_1238, J.Get(G_1218, N.scene, ref S[7862]));
_ = J.Set(J.Get(J.Get(bw_1239, N.obj, ref S[7865]), N.userData, ref S[7866]), N.level, ref S[7867], "mum");
_ = J.Set(bw_1239, N.isle, ref S[7868], "mum");
_ = J.M(J.Get(G_1218, N.allLamps, ref S[7869]), N.push, ref S[7870], bw_1239);
return bw_1239;
})));
Val stM_1224 = L_1220(10128504d);
{ double k_1240 = 0d;
for (; (k_1240 < 28d); k_1240++) { { double a_1241 = ((k_1240 / 28d) * 6.283d);
Val st_1242 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(0.45d, 0d), stM_1224);
_ = J.M(J.Get(st_1242, N.position, ref S[7872]), N.set, ref S[7873], (J.Xn(c_1219, ref S[7874]) + (Lib.Cos(a_1241) * 14.5d)), (M_world.groundAt_144((J.Xn(c_1219, ref S[7875]) + (Lib.Cos(a_1241) * 14.5d)), (J.Zn(c_1219, ref S[7876]) + (Lib.Sin(a_1241) * 14.5d)), (J.Yn(c_1219, ref S[7877]) + 4d)) + 0.2d), (J.Zn(c_1219, ref S[7878]) + (Lib.Sin(a_1241) * 14.5d)));
_ = J.Set(J.Get(st_1242, N.scale, ref S[7880]), N.y, ref S[7881], 0.6d);
_ = lvl_34(st_1242, (Val)("mum"));
_ = J.M(J.Get(G_1218, N.scene, ref S[7882]), N.add, ref S[7883], st_1242);
} } }
_ = J.M(self, N.sleepPose, ref S[7884]);
return default(Val);
}
public static Val Masquer_83_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7885], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[7886]), N.copy, ref S[7887], J.Get(self, N.home, ref S[7888]));
_ = J.Set(self, N.yaw, ref S[7889], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7890]), N.position, ref S[7891]), N.copy, ref S[7892], J.Get(self, N.pos, ref S[7893]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7894]), N.rotation, ref S[7895]), N.set, ref S[7896], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7899]), N.position, ref S[7900]), N.y, ref S[7901], 0d);
_ = J.M(J.Get(self, N.cracks, ref S[7902]), N.forEach, ref S[7903], J.F1((_419, k_1243) => J.Set(k_1243, N.visible, ref S[7904], false)));
_ = J.M(J.Get(self, N.eyes, ref S[7905]), N.forEach, ref S[7906], J.F1((_420, e_1244) => J.Set(e_1244, N.visible, ref S[7907], false)));
_ = J.Set(J.Get(self, N.obj, ref S[7910]), N.visible, ref S[7911], !J.T(J.Get(self, N.dead, ref S[7909])));
return default(Val);
}
public static Val Masquer_83_reset(Val self) { _ = Guardian_35_reset(self);
{ Arr t444 = J.It(J.Get(self, N.bowls, ref S[7912])); for (int it444 = 0; it444 < t444.n; it444++) { Val b_1245 = t444.a[it444];
{ _ = J.M(b_1245, N.snuff, ref S[7913]);
} } }
return default(Val);
}
public static Val Masquer_83_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7914]), (Val)("open")));
}
public static Val Masquer_83_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[7915], J.X(J.Get(self, N.pos, ref S[7916]), ref S[7917]), (J.Yn(J.Get(self, N.pos, ref S[7918]), ref S[7919]) + 3.2d), J.Z(J.Get(self, N.pos, ref S[7920]), ref S[7921]));
}
public static Val Masquer_83_close(Val self) { if (J.T(J.Get(self, N.open, ref S[7922]))) { _ = J.Set(self, N.modeT, ref S[7924], Lib.Max(J.Gn(self, N.modeT, ref S[7923]), (MQ_OPEN_81 - 0.4d)));
}
return default(Val);
}
public static Val Masquer_83_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.Set(self, N.mode, ref S[7925], "walk");
_ = J.Set(self, N.modeT, ref S[7926], 0d);
_ = J.Set(self, N.shotT, ref S[7927], 1.5d);
_ = J.M(J.Get(self, N.eyes, ref S[7928]), N.forEach, ref S[7929], J.F1((_426, e_1246) => J.Set(e_1246, N.visible, ref S[7930], true)));
return default(Val);
}
public static Val Masquer_83_across(Val self) { Val p_1247 = J.Get(J.Get(J.Get(self, N.G, ref S[7931]), N.player, ref S[7932]), N.pos, ref S[7933]);
Val c_1248 = J.Get(self, N.home, ref S[7934]);
double x_1249 = (J.Xn(c_1248, ref S[7935]) - (J.Xn(p_1247, ref S[7936]) - J.Xn(c_1248, ref S[7937])));
double z_1250 = (J.Zn(c_1248, ref S[7938]) - (J.Zn(p_1247, ref S[7939]) - J.Zn(c_1248, ref S[7940])));
double d_1251 = Lib.Hypot((x_1249 - J.Xn(c_1248, ref S[7941])), (z_1250 - J.Zn(c_1248, ref S[7942])));
if ((d_1251 > MQ_R_79)) { _ = (x_1249 = (J.Xn(c_1248, ref S[7943]) + (((x_1249 - J.Xn(c_1248, ref S[7944])) / d_1251) * MQ_R_79)));
_ = (z_1250 = (J.Zn(c_1248, ref S[7945]) + (((z_1250 - J.Zn(c_1248, ref S[7946])) / d_1251) * MQ_R_79)));
}
return J.A(x_1249, z_1250);
}
public static Val Masquer_83_update(Val self, Val dt_1252) { { Arr t445 = J.It(J.Get(self, N.bowls, ref S[7947])); for (int it445 = 0; it445 < t445.n; it445++) { Val b_1258 = t445.a[it445];
{ if (J.NN(out Val t446, J.Get(b_1258, N.update, ref S[7948]))) { _ = J.CS(t446, b_1258, dt_1252, J.Get(self, N.G, ref S[7949])); }
} } }
if (J.T(J.Get(self, N.dead, ref S[7950]))) { _ = J.Set(J.Get(self, N.obj, ref S[7952]), N.visible, ref S[7953], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7954], dt_1252))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[7955]), N.position, ref S[7956]), N.copy, ref S[7957], J.Get(self, N.pos, ref S[7958]));
return default(Val);
}
Val G_1253 = J.Get(self, N.G, ref S[7959]);
Val pl_1254 = J.Get(G_1253, N.player, ref S[7960]);
Val p_1255 = J.Get(self, N.pos, ref S[7961]);
_ = J.Set(self, N.modeT, ref S[7963], J.Add(J.Get(self, N.modeT, ref S[7962]), dt_1252));
double want_1256 = Lib.Atan2((J.Xn(J.Get(pl_1254, N.pos, ref S[7964]), ref S[7965]) - J.Xn(p_1255, ref S[7966])), (J.Zn(J.Get(pl_1254, N.pos, ref S[7967]), ref S[7968]) - J.Zn(p_1255, ref S[7969])));
double d_1257 = (want_1256 - J.Gn(self, N.yaw, ref S[7970]));
_ = (d_1257 = Lib.Atan2(Lib.Sin(d_1257), Lib.Cos(d_1257)));
_ = J.Set(self, N.yaw, ref S[7972], (J.Gn(self, N.yaw, ref S[7971]) + Lib.Max(((-4d) * J.N(dt_1252)), Lib.Min((4d * J.N(dt_1252)), d_1257))));
if (J.Eq(J.Get(self, N.mode, ref S[7973]), (Val)("walk"))) { double st_1264 = default(double);
Val t448 = J.M(self, N.across, ref S[7974]);
Val x_1259 = J.At(t448, 0d);
Val z_1260 = J.At(t448, 1d);
double dx_1261 = (J.N(x_1259) - J.Xn(p_1255, ref S[7975]));
double dz_1262 = (J.N(z_1260) - J.Zn(p_1255, ref S[7976]));
double dl_1263 = Lib.Hypot(dx_1261, dz_1262);
st_1264 = Lib.Min(dl_1263, (MQ_V_80 * J.N(dt_1252)));
if ((dl_1263 > 0.001d)) { _ = J.Set(p_1255, N.x, ref S[7978], (J.Xn(p_1255, ref S[7977]) + ((dx_1261 / dl_1263) * st_1264)));
_ = J.Set(p_1255, N.z, ref S[7980], (J.Zn(p_1255, ref S[7979]) + ((dz_1262 / dl_1263) * st_1264)));
}
_ = J.Set(p_1255, N.y, ref S[7984], M_world.groundAt_144(J.Xn(p_1255, ref S[7981]), J.Zn(p_1255, ref S[7982]), (J.Yn(p_1255, ref S[7983]) + 2d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7988]), N.position, ref S[7989]), N.y, ref S[7990], ((st_1264 > 0.01d) ? (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[7987])) * 7d))) * 0.2d) : 0d));
_ = J.M(J.Get(self, N.arms, ref S[7991]), N.forEach, ref S[7992], J.F2((_429, a_1265, i_1266) => (Val)(J.Set(J.Get(a_1265, N.rotation, ref S[7995]), N.x, ref S[7996], ((Lib.Sin(((J.N(J.Get(self, N.t, ref S[7994])) * 7d) + (J.N(i_1266) * Math.PI))) * 0.4d) * Lib.Min(1d, (st_1264 / ((MQ_V_80 * J.N(dt_1252)) + 0.000001d))))))));
if ((J.Set(self, N.shotT, ref S[8000], (J.Gn(self, N.shotT, ref S[7999]) - J.N(dt_1252))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[8001], 2.8d);
_ = J.M(self, N.shoot, ref S[8002], J.M(J.M(v3b_31, N.set, ref S[8003], J.X(p_1255, ref S[8004]), (J.Yn(p_1255, ref S[8005]) + 4.6d), J.Z(p_1255, ref S[8006])), N.clone, ref S[8007]), J.M(J.M(J.Get(pl_1254, N.pos, ref S[8008]), N.clone, ref S[8009]), N.setY, ref S[8010], (J.Yn(J.Get(pl_1254, N.pos, ref S[8011]), ref S[8012]) + 0.8d)), 14d, 15253600d, 0.2d);
}
_ = J.M(self, N.touch, ref S[8013], 2.4d, 6d);
{ Arr t451 = J.It(J.Get(self, N.bowls, ref S[8014])); for (int it451 = 0; it451 < t451.n; it451++) { Val b_1267 = t451.a[it451];
{ if ((J.T(J.Get(b_1267, N.lit, ref S[8015])) && (Lib.Hypot((J.Xn(J.Get(b_1267, N.pos, ref S[8022]), ref S[8023]) - J.Xn(p_1255, ref S[8024])), (J.Zn(J.Get(b_1267, N.pos, ref S[8025]), ref S[8026]) - J.Zn(p_1255, ref S[8027]))) < 2d))) { _ = J.M(b_1267, N.snuff, ref S[8028]);
_ = J.Set(self, N.mode, ref S[8029], "open");
_ = J.Set(self, N.modeT, ref S[8030], 0d);
_ = J.Set(self, N.took, ref S[8031], 0d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = J.M(G_1253, N.shake, ref S[8032], 0.5d);
_ = M_input.rumble_8(0.9d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(p_1255, N.clone, ref S[8033]), N.setY, ref S[8034], (J.Yn(p_1255, ref S[8035]) + 3d)), J.O(L1, 50d, 16751168d, 8d, 0.9d, 0.6d, 3d));
_ = J.M(J.Get(G_1253, N.ui, ref S[8036]), N.banner, ref S[8037], "it stepped in the fire", "Its mask cracks!", "Hit it now");
_ = J.M(G_1253, N.hintOnce, ref S[8038], "mum-guard-open", "Its mask is cracked: anything hurts it now, a ground pound beside it twice.", 7d);
break;
}
} } }
} else if (J.Eq(J.Get(self, N.mode, ref S[8039]), (Val)("open"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8042]), N.position, ref S[8043]), N.y, ref S[8044], 0d);
_ = J.M(J.Get(self, N.arms, ref S[8045]), N.forEach, ref S[8046], J.F2((_430, a_1268, i_1269) => (Val)(J.Set(J.Get(a_1268, N.rotation, ref S[8049]), N.x, ref S[8050], ((-1.2d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[8048])) * 9d)), i_1269))) * 0.2d))))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8054]), N.rotation, ref S[8055]), N.z, ref S[8056], (Lib.Sin((J.N(J.Get(self, N.t, ref S[8053])) * 3d)) * 0.08d));
if ((Lib.Random() < (J.N(dt_1252) * 10d))) { _ = M_fx.spawn_19(J.M(J.M(p_1255, N.clone, ref S[8057]), N.setY, ref S[8058], (J.Yn(p_1255, ref S[8059]) + 1d)), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 3d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 16747072d, 0.7d, 0.5d));
}
if ((J.Gn(self, N.modeT, ref S[8061]) > MQ_OPEN_81)) { _ = J.Set(self, N.mode, ref S[8062], "walk");
_ = J.Set(self, N.modeT, ref S[8063], 0d);
_ = J.Set(self, N.shotT, ref S[8064], 1.2d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8067]), N.rotation, ref S[8068]), N.z, ref S[8069], 0d);
_ = J.M(self, N.ringOut, ref S[8070], J.M(p_1255, N.clone, ref S[8071]), 15253600d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
}
}

_ = J.M(self, N.pose, ref S[8072]);
return default(Val);
}
public static Val Masquer_83_pose(Val self) { Val o_1270 = J.Get(self, N.obj, ref S[8073]);
_ = J.M(J.Get(o_1270, N.position, ref S[8074]), N.copy, ref S[8075], J.Get(self, N.pos, ref S[8076]));
_ = J.Set(J.Get(o_1270, N.rotation, ref S[8079]), N.y, ref S[8080], J.Get(self, N.yaw, ref S[8078]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[8081]), N.scale, ref S[8082]), N.setScalar, ref S[8083], (J.T(J.Get(self, N.open, ref S[8084])) ? 5d : 0.01d));
_ = J.M(J.Get(self, N.cracks, ref S[8085]), N.forEach, ref S[8086], J.F1((_432, k_1271) => J.Set(k_1271, N.visible, ref S[8088], J.Get(self, N.open, ref S[8087]))));
return default(Val);
}
public static Val Masquer_83_fireAt(Val self, Val pos_1272, Val r_1273) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[8089]), N.level, ref S[8090]), (Val)("mum")) || J.T(J.Get(self, N.dead, ref S[8091])))) { return (Val)(false);
}
{ Arr t457 = J.It(J.Get(self, N.bowls, ref S[8092])); for (int it457 = 0; it457 < t457.n; it457++) { Val b_1274 = t457.a[it457];
{ if ((!J.T(J.Get(b_1274, N.lit, ref S[8093])) && (J.N(J.M(pos_1272, N.distanceTo, ref S[8096], J.Get(b_1274, N.top, ref S[8097]))) < J.N(J.Add((Val)(1.6d), r_1273))))) { _ = J.M(b_1274, N.light, ref S[8098], J.Get(self, N.G, ref S[8099]), true);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.M(J.Get(b_1274, N.top, ref S[8100]), N.clone, ref S[8101]), J.O(L1, 30d, 16752720d, 6d, 0.8d, 0.5d, 2d));
if (!J.T(J.Get(self, N.awake, ref S[8102]))) { return (Val)(true);
}
_ = J.M(J.Get(self, N.G, ref S[8103]), N.hintOnce, ref S[8104], "mum-guard-bowl", "A lit bowl. It always stands across the ring from you: go to the bowl opposite this one.", 8d);
return (Val)(true);
}
} } }
if ((!J.T(J.Get(self, N.awake, ref S[8105])) || (J.N(J.M(pos_1272, N.distanceTo, ref S[8108], J.M(self, N.hitSphere, ref S[8109]))) > J.N(J.Add((Val)(2.8d), r_1273))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[8110]))) { _ = J.M(self, N.hurt, ref S[8111], 1d, J.M(pos_1272, N.clone, ref S[8112]));
} else { _ = J.M(self, N.clang, ref S[8113], J.M(pos_1272, N.clone, ref S[8114]));
}
return (Val)(true);
}
public static Val Masquer_83_waterAt(Val self, Val pos_1275, Val r_1276) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[8115]), N.level, ref S[8116]), (Val)("mum")) || J.T(J.Get(self, N.dead, ref S[8117])))) { return (Val)(false);
}
{ Arr t458 = J.It(J.Get(self, N.bowls, ref S[8118])); for (int it458 = 0; it458 < t458.n; it458++) { Val b_1277 = t458.a[it458];
{ if ((J.T(J.Get(b_1277, N.lit, ref S[8119])) && (J.N(J.M(pos_1275, N.distanceTo, ref S[8122], J.Get(b_1277, N.top, ref S[8123]))) < J.N(J.Add((Val)(1.8d), r_1276))))) { _ = J.M(b_1277, N.snuff, ref S[8124]);
_ = M_audio.sfx_20((Val)("splash"), 1d);
return (Val)(true);
}
} } }
return (J.T(out Val t459, (J.T(out Val t460, J.Get(self, N.awake, ref S[8125])) ? J.Get(self, N.open, ref S[8126]) : t460)) ? (Val)((J.N(J.M(pos_1275, N.distanceTo, ref S[8129], J.M(self, N.hitSphere, ref S[8130]))) < J.N(J.Add((Val)(2.8d), r_1276)))) : t459);
}
public static Val Masquer_83_gust(Val self, Val pl_1278, Val f_1279) { if ((!J.T(J.Get(self, N.awake, ref S[8131])) || !J.T(J.Get(self, N.open, ref S[8132])))) { return default(Val);
}
double dx_1280 = (J.Xn(J.Get(self, N.pos, ref S[8133]), ref S[8134]) - J.Xn(J.Get(pl_1278, N.pos, ref S[8135]), ref S[8136]));
double dz_1281 = (J.Zn(J.Get(self, N.pos, ref S[8137]), ref S[8138]) - J.Zn(J.Get(pl_1278, N.pos, ref S[8139]), ref S[8140]));
double d_1282 = Lib.Hypot(dx_1280, dz_1281);
if (((d_1282 < 9d) && ((((dx_1280 * J.Xn(f_1279, ref S[8143])) + (dz_1281 * J.Zn(f_1279, ref S[8144]))) / (J.T(out double t462, d_1282) ? t462 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[8145], 1d, J.M(J.M(self, N.hitSphere, ref S[8146]), N.clone, ref S[8147]));
}
return default(Val);
}
public static Val Masquer_83_pound(Val self, Val q_1283) { if ((J.T(J.Get(self, N.open, ref S[8148])) && (Lib.Hypot((J.Xn(q_1283, ref S[8155]) - J.Xn(J.Get(self, N.pos, ref S[8156]), ref S[8157])), (J.Zn(q_1283, ref S[8158]) - J.Zn(J.Get(self, N.pos, ref S[8159]), ref S[8160]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[8161], 2d, J.M(q_1283, N.clone, ref S[8162]));
}
return default(Val);
}
public static Val Masquer_83_solidHit(Val self, Val pos_1284) { return (J.T(out Val t463, J.Get(self, N.awake, ref S[8163])) ? (Val)((J.N(J.M(pos_1284, N.distanceTo, ref S[8166], J.M(self, N.hitSphere, ref S[8167]))) < 2.6d)) : t463);
}
public static Val Masquer_83_targets(Val self, Val consider_1285, Val wantFire_1286, Val wantWater_1287) { if ((!J.T(J.Get(self, N.awake, ref S[8168])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[8169]), N.level, ref S[8170]), (Val)("mum")))) { return default(Val);
}
Val k_1288 = J.Get(J.Get(J.Get(self, N.G, ref S[8171]), N.spells, ref S[8172]), N.kind, ref S[8173]);
Val p_1289 = J.Get(J.Get(J.Get(self, N.G, ref S[8174]), N.player, ref S[8175]), N.pos, ref S[8176]);
if ((J.T(wantFire_1286) || J.Eq(k_1288, (Val)("ember")))) { { Arr t464 = J.It(J.Get(self, N.bowls, ref S[8177])); for (int it464 = 0; it464 < t464.n; it464++) { Val b_1290 = t464.a[it464];
{ if ((!J.T(J.Get(b_1290, N.lit, ref S[8178])) && (Lib.Hypot((J.Xn(J.Get(b_1290, N.top, ref S[8185]), ref S[8186]) - J.Xn(p_1289, ref S[8187])), (J.Zn(J.Get(b_1290, N.top, ref S[8188]), ref S[8189]) - J.Zn(p_1289, ref S[8190]))) < 24d))) { _ = J.C(consider_1285, J.M(J.Get(b_1290, N.top, ref S[8191]), N.clone, ref S[8192]), 0.45d);
}
} } }
}
if (((J.T(J.Get(self, N.open, ref S[8193])) && !J.T(wantWater_1287)) && ((J.T(wantFire_1286) || J.Eq(k_1288, (Val)("ember"))) || J.Eq(k_1288, (Val)("gale"))))) { _ = J.C(consider_1285, J.M(J.M(self, N.hitSphere, ref S[8194]), N.clone, ref S[8195]), 0.6d);
}
return default(Val);
}
public static Val Tusker_87_ctor(Val self, Val G_1291) { _ = Guardian_35_ctor(self, G_1291, "gliss", "the Floe Tusker", "gliss", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[8196], "heart34");
_ = J.Set(self, N.intro, ref S[8197], "Old bull of the frozen mere");
_ = J.Set(self, N.hint, ref S[8198], "Blows glance off its hide. Ember melts the cracked ice into holes: stand where its charge must cross one.");
Val c_1292 = (Val)new Three.Vector3((J.Xn(M_world.GLISS_54, ref S[8199]) + J.Xn(J.Get(M_world.GL_104, N.guard, ref S[8200]), ref S[8201])), 0d, (J.Zn(M_world.GLISS_54, ref S[8202]) + J.Zn(J.Get(M_world.GL_104, N.guard, ref S[8203]), ref S[8204])));
_ = J.Set(c_1292, N.y, ref S[8208], M_world.groundAt_144(J.Xn(c_1292, ref S[8205]), J.Zn(c_1292, ref S[8206]), (J.Yn(M_world.GLISS_54, ref S[8207]) + 10d)));
_ = J.Set(self, N.home, ref S[8209], c_1292);
_ = J.M(J.Get(self, N.pos, ref S[8210]), N.copy, ref S[8211], c_1292);
_ = J.Set(self, N.yaw, ref S[8212], 0d);
_ = J.Set(self, N.mode, ref S[8213], "sleep");
_ = J.Set(self, N.modeT, ref S[8214], 0d);
_ = J.Set(self, N.shotT, ref S[8215], 2d);
_ = J.Set(self, N.dir, ref S[8216], (Val)new Three.Vector3());
Val b_1293 = J.Set(self, N.body, ref S[8217], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[8218]), N.add, ref S[8219], b_1293);
{ Val q_1294 = J.M(M_beasts.BEASTS_24, N.tusker, ref S[8220], b_1293, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.tusks, ref S[8222], J.Get(q_1294, N.tusks, ref S[8221]));
_ = J.Set(self, N.eyes, ref S[8224], J.Get(q_1294, N.eyes, ref S[8223]));
}
_ = J.Set(self, N.glow, ref S[8225], M_fx.glowSprite_24((Val)(12577023d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[8228]), N.position, ref S[8229]), N.y, ref S[8230], 2.2d);
_ = J.M(J.Get(self, N.obj, ref S[8231]), N.add, ref S[8232], J.Get(self, N.glow, ref S[8233]));
_ = J.M(self, N.sleepPose, ref S[8234]);
return default(Val);
}
public static Val Tusker_87_rink(Val self) { return (J.NN(out Val t466, J.Get(J.Get(self, N.G, ref S[8235]), N.gliss, ref S[8236])) ? J.Get(J.Get(t466, N.rinks, ref S[8237]), N.arena, ref S[8238]) : default(Val));
}
public static Val Tusker_87_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[8239], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[8240]), N.copy, ref S[8241], J.Get(self, N.home, ref S[8242]));
_ = J.Set(self, N.yaw, ref S[8243], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[8244]), N.position, ref S[8245]), N.copy, ref S[8246], J.Get(self, N.pos, ref S[8247]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[8248]), N.rotation, ref S[8249]), N.set, ref S[8250], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8253]), N.position, ref S[8254]), N.y, ref S[8255], 0d);
_ = J.M(J.Get(self, N.eyes, ref S[8256]), N.forEach, ref S[8257], J.F1((_442, e_1295) => J.Set(e_1295, N.visible, ref S[8258], false)));
_ = J.Set(J.Get(self, N.obj, ref S[8261]), N.visible, ref S[8262], !J.T(J.Get(self, N.dead, ref S[8260])));
return default(Val);
}
public static Val Tusker_87_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[8263]), (Val)("founder")));
}
public static Val Tusker_87_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[8264], J.X(J.Get(self, N.pos, ref S[8265]), ref S[8266]), (J.Yn(J.Get(self, N.pos, ref S[8267]), ref S[8268]) + (J.T(J.Get(self, N.open, ref S[8269])) ? 0.9d : 2d)), J.Z(J.Get(self, N.pos, ref S[8270]), ref S[8271]));
}
public static Val Tusker_87_close(Val self) { if (J.T(J.Get(self, N.open, ref S[8272]))) { _ = J.Set(self, N.modeT, ref S[8274], Lib.Max(J.Gn(self, N.modeT, ref S[8273]), (FOUND_T_86 - 0.4d)));
}
return default(Val);
}
public static Val Tusker_87_wake(Val self) { _ = Guardian_35_wake(self);
_ = J.Set(self, N.mode, ref S[8275], "eye");
_ = J.Set(self, N.modeT, ref S[8276], 0d);
_ = J.Set(self, N.shotT, ref S[8277], 1.8d);
_ = J.M(J.Get(self, N.eyes, ref S[8278]), N.forEach, ref S[8279], J.F1((_447, e_1296) => J.Set(e_1296, N.visible, ref S[8280], true)));
return default(Val);
}
public static Val Tusker_87_free(Val self, Val x_1297, Val z_1298) { Val R_1299 = J.M(self, N.rink, ref S[8281]);
double m_1300 = 2d;
if (((((!J.T(R_1299) || (J.N(x_1297) < (J.Gn(R_1299, N.x0, ref S[8283]) + m_1300))) || (J.N(z_1298) < (J.Gn(R_1299, N.z0, ref S[8285]) + m_1300))) || (J.N(x_1297) > ((J.Gn(R_1299, N.x0, ref S[8288]) + (J.N(J.Get(R_1299, N.cols, ref S[8289])) * 3d)) - m_1300))) || (J.N(z_1298) > ((J.Gn(R_1299, N.z0, ref S[8292]) + (J.Gn(R_1299, N.nr, ref S[8293]) * 3d)) - m_1300)))) { return (Val)(false);
}
Val Gl_1301 = J.Get(J.Get(self, N.G, ref S[8294]), N.gliss, ref S[8295]);
double i_1302 = Math.Floor(((J.N(x_1297) - J.Gn(R_1299, N.x0, ref S[8296])) / 3d));
double j_1303 = Math.Floor(((J.N(z_1298) - J.Gn(R_1299, N.z0, ref S[8297])) / 3d));
{ double b_1304 = (-1d);
for (; (b_1304 <= 1d); b_1304++) { { { double a_1305 = (-1d);
for (; (a_1305 <= 1d); a_1305++) { { if (!J.Eq(J.M(Gl_1301, N.kind, ref S[8298], R_1299, (i_1302 + a_1305), (j_1303 + b_1304)), (Val)("#"))) { continue;
}
Val q_1306 = J.M(Gl_1301, N.cellPos, ref S[8299], R_1299, (i_1302 + a_1305), (j_1303 + b_1304));
if ((Lib.Hypot((J.Xn(q_1306, ref S[8302]) - J.N(x_1297)), (J.Zn(q_1306, ref S[8303]) - J.N(z_1298))) < 3.2d)) { return (Val)(false);
}
} } }
} } }
{ Arr t469 = J.It(J.Get(Gl_1301, N.studs, ref S[8304])); for (int it469 = 0; it469 < t469.n; it469++) { Val u_1307 = t469.a[it469];
{ if (((J.N(J.Get(u_1307, N.h, ref S[8306])) > 0.3d) && (Lib.Hypot((J.Xn(u_1307, ref S[8309]) - J.N(x_1297)), (J.Zn(u_1307, ref S[8310]) - J.N(z_1298))) < 3d))) { return (Val)(false);
}
} } }
{ Arr t470 = J.It(J.Get(J.Get(J.Get(self, N.G, ref S[8311]), N.spells, ref S[8312]), N.pillars, ref S[8313])); for (int it470 = 0; it470 < t470.n; it470++) { Val q_1308 = t470.a[it470];
{ if (((J.Gn(q_1308, N.life, ref S[8315]) > 0d) && (Lib.Hypot((J.Xn(q_1308, ref S[8319]) - J.N(x_1297)), (J.Zn(q_1308, ref S[8320]) - J.N(z_1298))) < (J.Gn(q_1308, N.r, ref S[8321]) + 1.8d)))) { return (Val)(false);
}
} } }
return (Val)(true);
}
public static Val Tusker_87_update(Val self, Val dt_1309) { if (J.T(J.Get(self, N.dead, ref S[8322]))) { _ = J.Set(J.Get(self, N.obj, ref S[8324]), N.visible, ref S[8325], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[8326], dt_1309))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[8327]), N.position, ref S[8328]), N.copy, ref S[8329], J.Get(self, N.pos, ref S[8330]));
return default(Val);
}
Val G_1310 = J.Get(self, N.G, ref S[8331]);
Val pl_1311 = J.Get(G_1310, N.player, ref S[8332]);
Val p_1312 = J.Get(self, N.pos, ref S[8333]);
Val R_1313 = J.M(self, N.rink, ref S[8334]);
Val Gl_1314 = J.Get(G_1310, N.gliss, ref S[8335]);
_ = J.Set(self, N.modeT, ref S[8337], J.Add(J.Get(self, N.modeT, ref S[8336]), dt_1309));
double want_1315 = Lib.Atan2((J.Xn(J.Get(pl_1311, N.pos, ref S[8338]), ref S[8339]) - J.Xn(p_1312, ref S[8340])), (J.Zn(J.Get(pl_1311, N.pos, ref S[8341]), ref S[8342]) - J.Zn(p_1312, ref S[8343])));
if (J.Eq(J.Get(self, N.mode, ref S[8344]), (Val)("eye"))) { double d_1316 = (want_1315 - J.Gn(self, N.yaw, ref S[8345]));
_ = (d_1316 = Lib.Atan2(Lib.Sin(d_1316), Lib.Cos(d_1316)));
_ = J.Set(self, N.yaw, ref S[8347], (J.Gn(self, N.yaw, ref S[8346]) + Lib.Max(((-3d) * J.N(dt_1309)), Lib.Min((3d * J.N(dt_1309)), d_1316))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8351]), N.position, ref S[8352]), N.y, ref S[8353], (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[8350])) * 6d))) * 0.1d));
if ((J.Set(self, N.shotT, ref S[8357], (J.Gn(self, N.shotT, ref S[8356]) - J.N(dt_1309))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[8358], 2.6d);
_ = J.M(self, N.shoot, ref S[8359], J.M(J.M(v3b_31, N.set, ref S[8360], J.X(p_1312, ref S[8361]), (J.Yn(p_1312, ref S[8362]) + 2.2d), J.Z(p_1312, ref S[8363])), N.clone, ref S[8364]), J.M(J.M(J.Get(pl_1311, N.pos, ref S[8365]), N.clone, ref S[8366]), N.setY, ref S[8367], (J.Yn(J.Get(pl_1311, N.pos, ref S[8368]), ref S[8369]) + 0.8d)), 15d, 13627391d, 0.15d);
}
_ = J.M(self, N.touch, ref S[8370], 2.8d, 3.2d);
if (((J.Gn(self, N.modeT, ref S[8372]) > TK_EYE_85) && (Math.Abs(d_1316) < 0.2d))) { _ = J.Set(self, N.mode, ref S[8373], "charge");
_ = J.Set(self, N.modeT, ref S[8374], 0d);
_ = J.M(J.Get(self, N.dir, ref S[8375]), N.set, ref S[8376], Lib.Sin(J.Gn(self, N.yaw, ref S[8377])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[8378])));
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(G_1310, N.shake, ref S[8379], 0.3d);
_ = M_input.rumble_8(0.5d, 0.4d, 200d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8380]), (Val)("charge"))) { double nx_1317 = (J.Xn(p_1312, ref S[8381]) + ((J.Xn(J.Get(self, N.dir, ref S[8382]), ref S[8383]) * TK_V_84) * J.N(dt_1309)));
double nz_1318 = (J.Zn(p_1312, ref S[8384]) + ((J.Zn(J.Get(self, N.dir, ref S[8385]), ref S[8386]) * TK_V_84) * J.N(dt_1309)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8390]), N.position, ref S[8391]), N.y, ref S[8392], (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[8389])) * 14d))) * 0.15d));
if ((!J.T(J.M(self, N.free, ref S[8393], nx_1317, nz_1318)) || (J.Gn(self, N.modeT, ref S[8395]) > 4d))) { _ = J.Set(self, N.mode, ref S[8396], "skid");
_ = J.Set(self, N.modeT, ref S[8397], 0d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_1310, N.shake, ref S[8398], 0.35d);
_ = M_fx.burst_22(J.M(J.M(v3b_31, N.set, ref S[8399], J.X(p_1312, ref S[8400]), (J.Yn(p_1312, ref S[8401]) + 0.4d), J.Z(p_1312, ref S[8402])), N.clone, ref S[8403]), J.O(L29, 30d, 15268095d, 6d, 0.6d, 0.5d, true));
} else { _ = J.Set(p_1312, N.x, ref S[8404], nx_1317);
_ = J.Set(p_1312, N.z, ref S[8405], nz_1318);
if ((Lib.Random() < (J.N(dt_1309) * 30d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[8406], J.X(p_1312, ref S[8407]), (J.Yn(p_1312, ref S[8408]) + 0.2d), J.Z(p_1312, ref S[8409])), J.O(L5, ((-J.Xn(J.Get(self, N.dir, ref S[8410]), ref S[8411])) * 3d), 1.5d, ((-J.Zn(J.Get(self, N.dir, ref S[8412]), ref S[8413])) * 3d)), J.O(L6, 15268095d, 0.5d, 0.45d));
}
}
Val c_1319 = (J.NN(out Val t474, Gl_1314) ? J.M(t474, N.cellAt, ref S[8414], J.X(p_1312, ref S[8415]), J.Z(p_1312, ref S[8416]), J.Y(p_1312, ref S[8417])) : default(Val));
if ((J.T(c_1319) && J.Eq(J.M(Gl_1314, N.kind, ref S[8418], J.Get(c_1319, N.R, ref S[8419]), J.Get(c_1319, N.i, ref S[8420]), J.Get(c_1319, N.j, ref S[8421])), (Val)("~")))) { Val q_1320 = J.M(Gl_1314, N.cellPos, ref S[8422], J.Get(c_1319, N.R, ref S[8423]), J.Get(c_1319, N.i, ref S[8424]), J.Get(c_1319, N.j, ref S[8425]));
_ = J.Set(p_1312, N.x, ref S[8427], J.X(q_1320, ref S[8426]));
_ = J.Set(p_1312, N.z, ref S[8429], J.Z(q_1320, ref S[8428]));
_ = J.Set(self, N.cell, ref S[8430], c_1319);
_ = J.Set(self, N.mode, ref S[8431], "founder");
_ = J.Set(self, N.modeT, ref S[8432], 0d);
_ = J.Set(self, N.took, ref S[8433], 0d);
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = J.M(G_1310, N.shake, ref S[8434], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(q_1320, N.setY, ref S[8435], (J.Yn(p_1312, ref S[8436]) + 0.5d)), J.O(L1, 60d, 13627391d, 8d, 1d, 0.6d, 4d));
_ = J.M(J.Get(G_1310, N.ui, ref S[8437]), N.banner, ref S[8438], "it went through the ice", "It founders!", "Hit it now");
_ = J.M(G_1310, N.hintOnce, ref S[8439], "gliss-guard-open", "Stuck in the hole: anything hurts it now, a ground pound beside it twice.", 7d);
} else { _ = J.M(self, N.touch, ref S[8440], 2.8d, 3.2d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8441]), (Val)("skid"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8444]), N.position, ref S[8445]), N.y, ref S[8446], 0d);
if ((J.Gn(self, N.modeT, ref S[8448]) > 0.9d)) { _ = J.Set(self, N.mode, ref S[8449], "eye");
_ = J.Set(self, N.modeT, ref S[8450], 0d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8451]), (Val)("founder"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8455]), N.position, ref S[8456]), N.y, ref S[8457], ((-1.3d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[8454])) * 3d)) * 0.12d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8461]), N.rotation, ref S[8462]), N.z, ref S[8463], (Lib.Sin((J.N(J.Get(self, N.t, ref S[8460])) * 4d)) * 0.08d));
if ((Lib.Random() < (J.N(dt_1309) * 8d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[8464], (J.Xn(p_1312, ref S[8465]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_1312, ref S[8466]) + 0.2d), (J.Zn(p_1312, ref S[8467]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 13627391d, 0.6d, 0.4d));
}
if ((J.Gn(self, N.modeT, ref S[8469]) > FOUND_T_86)) { _ = J.Set(self, N.mode, ref S[8470], "eye");
_ = J.Set(self, N.modeT, ref S[8471], 0d);
_ = J.Set(self, N.shotT, ref S[8472], 1.2d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8475]), N.rotation, ref S[8476]), N.z, ref S[8477], 0d);
Val c_1321 = J.Get(self, N.cell, ref S[8478]);
if (J.T(c_1321)) { Val n_1322 = J.M(Gl_1314, N.idx, ref S[8479], J.Get(c_1321, N.R, ref S[8480]), J.Get(c_1321, N.i, ref S[8481]), J.Get(c_1321, N.j, ref S[8482]));
if ((J.N(J.GetK(J.Get(J.Get(c_1321, N.R, ref S[8485]), N.t, ref S[8486]), n_1322)) > 0d)) { _ = J.SetK(J.Get(J.Get(c_1321, N.R, ref S[8489]), N.t, ref S[8490]), n_1322, 0.001d);
}
}
_ = J.M(self, N.ringOut, ref S[8491], J.M(p_1312, N.clone, ref S[8492]), 12577023d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
}
}



_ = J.M(self, N.pose, ref S[8493]);
return default(Val);
}
public static Val Tusker_87_pose(Val self) { Val o_1323 = J.Get(self, N.obj, ref S[8494]);
_ = J.M(J.Get(o_1323, N.position, ref S[8495]), N.copy, ref S[8496], J.Get(self, N.pos, ref S[8497]));
_ = J.Set(J.Get(o_1323, N.rotation, ref S[8500]), N.y, ref S[8501], J.Get(self, N.yaw, ref S[8499]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[8502]), N.scale, ref S[8503]), N.setScalar, ref S[8504], (J.T(J.Get(self, N.open, ref S[8505])) ? 5d : 0.01d));
return default(Val);
}
public static Val Tusker_87_fireAt(Val self, Val pos_1324, Val r_1325) { if (((!J.Eq(J.Get(J.Get(self, N.G, ref S[8506]), N.level, ref S[8507]), (Val)("gliss")) || !J.T(J.Get(self, N.awake, ref S[8508]))) || (J.N(J.M(pos_1324, N.distanceTo, ref S[8511], J.M(self, N.hitSphere, ref S[8512]))) > J.N(J.Add((Val)(2.6d), r_1325))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[8513]))) { _ = J.M(self, N.hurt, ref S[8514], 1d, J.M(pos_1324, N.clone, ref S[8515]));
} else { _ = J.M(self, N.clang, ref S[8516], J.M(pos_1324, N.clone, ref S[8517]));
}
return (Val)(true);
}
public static Val Tusker_87_waterAt(Val self, Val pos_1326, Val r_1327) { return (J.T(out Val t481, (J.T(out Val t482, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[8518]), N.level, ref S[8519]), (Val)("gliss")))) ? J.Get(self, N.awake, ref S[8520]) : t482)) ? (Val)((J.N(J.M(pos_1326, N.distanceTo, ref S[8523], J.M(self, N.hitSphere, ref S[8524]))) < J.N(J.Add((Val)(2.6d), r_1327)))) : t481);
}
public static Val Tusker_87_gust(Val self, Val pl_1328, Val f_1329) { if ((!J.T(J.Get(self, N.awake, ref S[8525])) || !J.T(J.Get(self, N.open, ref S[8526])))) { return default(Val);
}
double dx_1330 = (J.Xn(J.Get(self, N.pos, ref S[8527]), ref S[8528]) - J.Xn(J.Get(pl_1328, N.pos, ref S[8529]), ref S[8530]));
double dz_1331 = (J.Zn(J.Get(self, N.pos, ref S[8531]), ref S[8532]) - J.Zn(J.Get(pl_1328, N.pos, ref S[8533]), ref S[8534]));
double d_1332 = Lib.Hypot(dx_1330, dz_1331);
if (((d_1332 < 9d) && ((((dx_1330 * J.Xn(f_1329, ref S[8537])) + (dz_1331 * J.Zn(f_1329, ref S[8538]))) / (J.T(out double t484, d_1332) ? t484 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[8539], 1d, J.M(J.M(self, N.hitSphere, ref S[8540]), N.clone, ref S[8541]));
}
return default(Val);
}
public static Val Tusker_87_pound(Val self, Val q_1333) { if ((J.T(J.Get(self, N.open, ref S[8542])) && (Lib.Hypot((J.Xn(q_1333, ref S[8549]) - J.Xn(J.Get(self, N.pos, ref S[8550]), ref S[8551])), (J.Zn(q_1333, ref S[8552]) - J.Zn(J.Get(self, N.pos, ref S[8553]), ref S[8554]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[8555], 2d, J.M(q_1333, N.clone, ref S[8556]));
}
return default(Val);
}
public static Val Tusker_87_solidHit(Val self, Val pos_1334) { return (J.T(out Val t485, J.Get(self, N.awake, ref S[8557])) ? (Val)((J.N(J.M(pos_1334, N.distanceTo, ref S[8560], J.M(self, N.hitSphere, ref S[8561]))) < 2.4d)) : t485);
}
public static Val Tusker_87_targets(Val self, Val consider_1335, Val wantFire_1336, Val wantWater_1337) { if ((!J.T(J.Get(self, N.awake, ref S[8562])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[8563]), N.level, ref S[8564]), (Val)("gliss")))) { return default(Val);
}
Val k_1338 = J.Get(J.Get(J.Get(self, N.G, ref S[8565]), N.spells, ref S[8566]), N.kind, ref S[8567]);
if (((J.T(J.Get(self, N.open, ref S[8568])) && !J.T(wantWater_1337)) && ((J.T(wantFire_1336) || J.Eq(k_1338, (Val)("ember"))) || J.Eq(k_1338, (Val)("gale"))))) { _ = J.C(consider_1335, J.M(J.M(self, N.hitSphere, ref S[8569]), N.clone, ref S[8570]), 0.6d);
}
return default(Val);
}
public static Val Guardians_88_ctor(Val self, Val G_1339) { _ = J.Set(self, N.G, ref S[8571], G_1339);
_ = J.Set(J.Get(G_1339, N.state, ref S[8575]), N.guard, ref S[8576], (J.T(out Val t487, J.Get(J.Get(G_1339, N.state, ref S[8573]), N.guard, ref S[8574])) ? t487 : (Val)J.O0()));
_ = J.Set(self, N.all, ref S[8577], J.A(J.New((Val)Titan_42, G_1339), J.New((Val)Sentinel_36, G_1339), J.New((Val)Warden_37, G_1339), J.New((Val)Leviathan_40, G_1339), J.New((Val)Thornmother_43, G_1339), J.New((Val)Shade_44, G_1339), J.New((Val)Sandwyrm_45, G_1339), J.New((Val)Thunderhawk_46, G_1339), J.New((Val)Golem_48, G_1339), J.New((Val)Choir_49, G_1339), J.New((Val)Sporeking_50, G_1339), J.New((Val)Maw_51, G_1339), J.New((Val)Toad_52, G_1339), J.New((Val)Rumbleback_53, G_1339), J.New((Val)Ringhorn_54, G_1339), J.New((Val)Frostbark_55, G_1339), J.New((Val)Haywarden_56, G_1339), J.New((Val)Millwheel_61, G_1339), J.New((Val)Gloamhound_60, G_1339), J.New((Val)Ram_66, G_1339), J.New((Val)Hauler_63, G_1339), J.New((Val)Daubgiant_68, G_1339), J.New((Val)CanopyKing_74, G_1339), J.New((Val)Hornback_78, G_1339), J.New((Val)Masquer_83, G_1339), J.New((Val)Tusker_87, G_1339)));
_ = J.Set(self, N.by, ref S[8581], Lib.Object_fromEntries(J.M(J.Get(self, N.all, ref S[8578]), N.map, ref S[8579], J.F1((_458, g_1340) => J.A(J.Get(g_1340, N.id, ref S[8580]), g_1340)))));
return default(Val);
}
public static Val Guardians_88_left(Val self) { Val l_1341 = J.M(J.Get(self, N.all, ref S[8582]), N.filter, ref S[8583], J.F1((_460, g_1342) => (Val)(!J.T(J.Get(g_1342, N.dead, ref S[8584])))));
return (Val)((J.T(J.Len(l_1341)) ? string.Concat("Still to find: ", J.S(J.M(J.M(l_1341, N.map, ref S[8585], J.F1((_461, g_1343) => J.M(J.Get(g_1343, N.name, ref S[8586]), N.replace, ref S[8587], Lib.Regex("^the ", ""), "the "))), N.join, ref S[8588], ", "))) : "Every guardian rests"));
}
public static Val Guardians_88_get_active(Val self) { Val all_1344 = J.Get(self, N.all, ref S[8589]);
{ double i_1345 = 0d;
for (; (i_1345 < J.Len(all_1344)); i_1345++) { { if (J.T(J.Get(J.At(all_1344, i_1345), N.awake, ref S[8590]))) { return J.At(all_1344, i_1345);
}
} } }
return Val.Null;
}
public static Val Guardians_88_restore(Val self) { { Arr t488 = J.It(J.Get(self, N.all, ref S[8591])); for (int it488 = 0; it488 < t488.n; it488++) { Val g_1346 = t488.a[it488];
{ _ = J.M(g_1346, N.sleepPose, ref S[8592]);
if ((J.T(J.Get(g_1346, N.dead, ref S[8593])) && !J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[8594]), N.state, ref S[8595]), J.Get(g_1346, N.heartKey, ref S[8596]))))) { if (J.NN(out Val t489, J.GetK(J.Get(J.Get(self, N.G, ref S[8597]), N.heartOf, ref S[8598]), J.Get(g_1346, N.isle, ref S[8599])))) { _ = J.M(t489, N.setProgress, ref S[8600], 3d); }
}
} } }
return default(Val);
}
public static Val Guardians_88_update(Val self, Val dt_1347) { double t_1348 = J.Set(self, N.turn, ref S[8602], (double)(J.I(J.N(J.Add((J.T(out Val t490, J.Get(self, N.turn, ref S[8601])) ? t490 : (Val)(0d)), (Val)(1d)))) & J.I(7d)));
Val lv_1349 = J.Get(J.Get(self, N.G, ref S[8603]), N.level, ref S[8604]);
{ double i_1350 = 0d;
for (; (i_1350 < J.Len(J.Get(self, N.all, ref S[8606]))); i_1350++) { { Val g_1351 = J.At(J.Get(self, N.all, ref S[8607]), i_1350);
if ((J.Eq(J.Get(g_1351, N.isle, ref S[8608]), lv_1349) || !J.Eq(J.Get(g_1351, N.state, ref S[8609]), (Val)("sleep")))) { _ = J.M(g_1351, N.update, ref S[8610], dt_1347);
} else if (((double)(J.I(i_1350) & J.I(7d)) == t_1348)) { _ = J.M(g_1351, N.update, ref S[8611], (J.N(dt_1347) * 8d));
}

} } }
return default(Val);
}
public static Val Guardians_88_interact(Val self) { return Val.Null;
}
public static Val Guardians_88_callOut(Val self) { Val g_1352 = default(Val);
g_1352 = (J.T(out Val t491, (Val)(!J.T(J.Get(J.Get(self, N.G, ref S[8612]), N.peace, ref S[8613])))) ? J.M(J.Get(self, N.all, ref S[8614]), N.find, ref S[8615], J.F1((_467, q_1353) => J.M(q_1353, N.near, ref S[8616]))) : t491);
return (J.T(g_1352) ? J.O(L30, string.Concat("<span class=\"btn x\">X</span> Call out ", J.S(J.Get(g_1352, N.name, ref S[8617]))), J.F0((_468) => J.M(g_1352, N.wake, ref S[8618]))) : Val.Null);
}
public static Val Guardians_88_pound(Val self, Val p_1354, Val r_1355) { { Arr t492 = J.It(J.Get(self, N.all, ref S[8619])); for (int it492 = 0; it492 < t492.n; it492++) { Val g_1356 = t492.a[it492];
{ if (J.NN(out Val t493, J.Get(g_1356, N.pound, ref S[8620]))) { _ = J.CS(t493, g_1356, p_1354, r_1355); }
} } }
return default(Val);
}
public static Val Guardians_88_gust(Val self, Val pl_1357, Val f_1358) { { Arr t494 = J.It(J.Get(self, N.all, ref S[8621])); for (int it494 = 0; it494 < t494.n; it494++) { Val g_1359 = t494.a[it494];
{ if (J.NN(out Val t495, J.Get(g_1359, N.gust, ref S[8622]))) { _ = J.CS(t495, g_1359, pl_1357, f_1358); }
} } }
return default(Val);
}
public static Val Guardians_88_fireAt(Val self, Val pos_1360, Val r_1361) { bool hit_1362 = false;
{ Arr t496 = J.It(J.Get(self, N.all, ref S[8623])); for (int it496 = 0; it496 < t496.n; it496++) { Val g_1363 = t496.a[it496];
{ if (J.T(J.M(g_1363, N.fireAt, ref S[8624], pos_1360, r_1361))) { _ = (hit_1362 = true);
}
} } }
return (Val)(hit_1362);
}
public static Val Guardians_88_waterAt(Val self, Val pos_1364, Val r_1365) { bool hit_1366 = false;
{ Arr t497 = J.It(J.Get(self, N.all, ref S[8625])); for (int it497 = 0; it497 < t497.n; it497++) { Val g_1367 = t497.a[it497];
{ if (J.T((J.NN(out Val t498, J.Get(g_1367, N.waterAt, ref S[8626])) ? J.CS(t498, g_1367, pos_1364, r_1365) : default(Val)))) { _ = (hit_1366 = true);
}
} } }
return (Val)(hit_1366);
}
public static Val Guardians_88_solidHit(Val self, Val pos_1368) { return J.M(J.Get(self, N.all, ref S[8627]), N.some, ref S[8628], J.F1((_474, g_1369) => (J.NN(out Val t499, J.Get(g_1369, N.solidHit, ref S[8629])) ? J.CS(t499, g_1369, pos_1368) : default(Val))));
}
public static Val Guardians_88_targets(Val self, Val consider_1370, Val wantFire_1371, Val wantWater_1372) { { Arr t500 = J.It(J.Get(self, N.all, ref S[8630])); for (int it500 = 0; it500 < t500.n; it500++) { Val g_1373 = t500.a[it500];
{ _ = J.M(g_1373, N.targets, ref S[8631], consider_1370, wantFire_1371, wantWater_1372);
} } }
return default(Val);
}
public static Val lvl_34(Val o_89, Val l_90) { _ = J.Set(J.Get(o_89, N.userData, ref S[8633]), N.level, ref S[8634], l_90);
return o_89;
}
public static Val crustMat_41() { Val m_265 = (Val)new Three.MeshLambertMaterial(J.O(L31, 3811882d, 16734736d, 0.6d));
_ = J.Set(m_265, N.onBeforeCompile, ref S[8643], J.F1((_478, sh_266) => { _ = J.Set(sh_266, N.vertexShader, ref S[8638], J.M(J.M(J.Get(sh_266, N.vertexShader, ref S[8635]), N.replace, ref S[8636], "#include <common>", "#include <common>\nvarying vec3 vCr;"), N.replace, ref S[8637], "#include <begin_vertex>", "#include <begin_vertex>\nvCr = position;"));
_ = J.Set(sh_266, N.fragmentShader, ref S[8642], J.M(J.M(J.Get(sh_266, N.fragmentShader, ref S[8639]), N.replace, ref S[8640], "#include <common>", "#include <common>\nvarying vec3 vCr; vec3 h3(vec3 p) { p = vec3(dot(p, vec3(127.1, 311.7, 74.7)), dot(p, vec3(269.5, 183.3, 246.1)), dot(p, vec3(113.5, 271.9, 124.6))); return fract(sin(p) * 43758.5453); }\nfloat seam(vec3 x) { vec3 n = floor(x), f = fract(x); float a = 8.0, b = 8.0; for (int k = -1; k <= 1; k++) for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { vec3 g = vec3(float(i), float(j), float(k)), r = g + h3(n + g) - f; float d = dot(r, r); if (d < a) { b = a; a = d; } else if (d < b) b = d; } return sqrt(b) - sqrt(a); }"), N.replace, ref S[8641], "#include <emissivemap_fragment>", "float se = seam(vCr * 1.15); totalEmissiveRadiance *= 0.12 + 2.6 * smoothstep(0.17, 0.02, se) + 0.5 * smoothstep(0.4, 0.1, se); diffuseColor.rgb *= 0.55 + 0.9 * smoothstep(0.05, 0.3, se);"));
return default(Val);
}));
_ = J.Set(m_265, N.customProgramCacheKey, ref S[8644], J.F0((_479) => (Val)("crust")));
return m_265;
}
}
}
