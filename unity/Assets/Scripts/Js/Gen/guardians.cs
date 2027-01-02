// Written by unity/tools/translate from src/guardians.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_guardians {
static readonly Site[] S = new Site[8823];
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
public static double CHIP_32;
public static Val orbGeo_33;
public static Val ringGeo_34;
public static readonly Cls Guardian_36 = new Cls("Guardian");
public static readonly Cls Sentinel_37 = new Cls("Sentinel");
public static readonly Cls Warden_38 = new Cls("Warden");
public static double SEGS_39;
public static double SEA_HIDE_40;
public static readonly Cls Leviathan_41 = new Cls("Leviathan");
public static readonly Cls Titan_43 = new Cls("Titan");
public static readonly Cls Thornmother_44 = new Cls("Thornmother");
public static readonly Cls Shade_45 = new Cls("Shade");
public static readonly Cls Sandwyrm_46 = new Cls("Sandwyrm");
public static readonly Cls Thunderhawk_47 = new Cls("Thunderhawk");
public static Val GKIND_COL_48;
public static readonly Cls Golem_49 = new Cls("Golem");
public static readonly Cls Choir_50 = new Cls("Choir");
public static readonly Cls Sporeking_51 = new Cls("Sporeking");
public static readonly Cls Maw_52 = new Cls("Maw");
public static readonly Cls Toad_53 = new Cls("Toad");
public static readonly Cls Rumbleback_54 = new Cls("Rumbleback");
public static readonly Cls Ringhorn_55 = new Cls("Ringhorn");
public static readonly Cls Frostbark_56 = new Cls("Frostbark");
public static readonly Cls Haywarden_57 = new Cls("Haywarden");
public static Val v3c_58;
public static double MILL_OPEN_59;
public static double HOUND_DAZ_60;
public static readonly Cls Gloamhound_61 = new Cls("Gloamhound");
public static readonly Cls Millwheel_62 = new Cls("Millwheel");
public static double HAUL_OFF_63;
public static readonly Cls Hauler_64 = new Cls("Hauler");
public static double RAM_PULL_65;
public static double PIN_T_66;
public static readonly Cls Ram_67 = new Cls("Ram");
public static double BAKE_T_68;
public static readonly Cls Daubgiant_69 = new Cls("Daubgiant");
public static double DOWN_T_70;
public static double EYE_T_71;
public static double LEAP_T_72;
public static double HOLD_73;
public static double BELOW_74;
public static readonly Cls CanopyKing_75 = new Cls("CanopyKing");
public static double RAM_V_76;
public static double HB_DOWN_77;
public static double HB_CLIMB_78;
public static readonly Cls Hornback_79 = new Cls("Hornback");
public static double MQ_R_80;
public static double MQ_V_81;
public static double MQ_OPEN_82;
public static double MQ_BOWL_83;
public static readonly Cls Masquer_84 = new Cls("Masquer");
public static double TK_V_85;
public static double TK_EYE_86;
public static double FOUND_T_87;
public static readonly Cls Tusker_88 = new Cls("Tusker");
public static readonly Cls Guardians_89 = new Cls("Guardians");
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
public static void Again() { begun = false; v3_30 = default(Val); v3b_31 = default(Val); CHIP_32 = default(double); orbGeo_33 = default(Val); ringGeo_34 = default(Val); SEGS_39 = default(double); SEA_HIDE_40 = default(double); GKIND_COL_48 = default(Val); v3c_58 = default(Val); MILL_OPEN_59 = default(double); HOUND_DAZ_60 = default(double); HAUL_OFF_63 = default(double); RAM_PULL_65 = default(double); PIN_T_66 = default(double); BAKE_T_68 = default(double); DOWN_T_70 = default(double); EYE_T_71 = default(double); LEAP_T_72 = default(double); HOLD_73 = default(double); BELOW_74 = default(double); RAM_V_76 = default(double); HB_DOWN_77 = default(double); HB_CLIMB_78 = default(double); MQ_R_80 = default(double); MQ_V_81 = default(double); MQ_OPEN_82 = default(double); MQ_BOWL_83 = default(double); TK_V_85 = default(double); TK_EYE_86 = default(double); FOUND_T_87 = default(double); }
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
CHIP_32 = 0.2d;
orbGeo_33 = (Val)new Three.SphereGeometry(0.5d, 10d, 8d);
ringGeo_34 = (Val)new Three.TorusGeometry(1d, 0.16d, 6d, 40d);
Guardian_36.Setup(default(Val));
Guardian_36.ctor = (Fn)J.F6(Guardian_36_ctor).o;
Guardian_36.Getter(N.dead, J.F0(Guardian_36_get_dead));
Guardian_36.Getter(N.awake, J.F0(Guardian_36_get_awake));
Guardian_36.Getter(N.frac, J.F0(Guardian_36_get_frac));
Guardian_36.Getter(N.anger, J.F0(Guardian_36_get_anger));
Guardian_36.Method(N.shouldWake, J.F0(Guardian_36_shouldWake));
Guardian_36.Method(N.near, J.F0(Guardian_36_near));
Guardian_36.Method(N.wake, J.F0(Guardian_36_wake));
Guardian_36.Method(N.reset, J.F0(Guardian_36_reset));
Guardian_36.Method(N.clear, J.F0(Guardian_36_clear));
Guardian_36.Method(N.hurt, J.F2(Guardian_36_hurt));
Guardian_36.Method(N.rouse, J.F1(Guardian_36_rouse));
Guardian_36.Method(N.clang, J.F2(Guardian_36_clang));
Guardian_36.Method(N.centre, J.F0(Guardian_36_centre));
Guardian_36.Getter(N.wide, J.F0(Guardian_36_get_wide));
Guardian_36.Method(N.struck, J.F2(Guardian_36_struck));
Guardian_36.Method(N.returned, J.F1(Guardian_36_returned));
Guardian_36.Method(N.defeat, J.F0(Guardian_36_defeat));
Guardian_36.Method(N.shoot, J.F5(Guardian_36_shoot));
Guardian_36.Method(N.orb, J.F5(Guardian_36_orb));
Guardian_36.Method(N.ringOut, J.F3(Guardian_36_ringOut));
Guardian_36.Method(N.updateShots, J.F1(Guardian_36_updateShots));
Guardian_36.Method(N.touch, J.F2(Guardian_36_touch));
Guardian_36.Method(N.tick, J.F1(Guardian_36_tick));
Guardian_36.Method(N.sleepPose, J.F0(Guardian_36_sleepPose));
Sentinel_37.Setup((Val)Guardian_36);
Sentinel_37.ctor = (Fn)J.F1(Sentinel_37_ctor).o;
Sentinel_37.Method(N.sleepPose, J.F0(Sentinel_37_sleepPose));
Sentinel_37.Getter(N.open, J.F0(Sentinel_37_get_open));
Sentinel_37.Method(N.close, J.F0(Sentinel_37_close));
Sentinel_37.Method(N.hitSphere, J.F0(Sentinel_37_hitSphere));
Sentinel_37.Method(N.update, J.F1(Sentinel_37_update));
Sentinel_37.Method(N.gust, J.F2(Sentinel_37_gust));
Sentinel_37.Method(N.fireAt, J.F1(Sentinel_37_fireAt));
Sentinel_37.Method(N.targets, J.F2(Sentinel_37_targets));
Warden_38.Setup((Val)Guardian_36);
Warden_38.ctor = (Fn)J.F1(Warden_38_ctor).o;
Warden_38.Method(N.sleepPose, J.F0(Warden_38_sleepPose));
Warden_38.Method(N.wake, J.F0(Warden_38_wake));
Warden_38.Method(N.defeat, J.F0(Warden_38_defeat));
Warden_38.Getter(N.open, J.F0(Warden_38_get_open));
Warden_38.Method(N.close, J.F0(Warden_38_close));
Warden_38.Method(N.hitSphere, J.F0(Warden_38_hitSphere));
Warden_38.Method(N.update, J.F1(Warden_38_update));
Warden_38.Method(N.fireAt, J.F1(Warden_38_fireAt));
Warden_38.Method(N.waterAt, J.F2(Warden_38_waterAt));
Warden_38.Method(N.solidHit, J.F1(Warden_38_solidHit));
Warden_38.Method(N.targets, J.F2(Warden_38_targets));
Warden_38.Getter(N.lamps, J.F0(Warden_38_get_lamps));
SEGS_39 = 9d;
SEA_HIDE_40 = 13165804d;
Leviathan_41.Setup((Val)Guardian_36);
Leviathan_41.ctor = (Fn)J.F1(Leviathan_41_ctor).o;
Leviathan_41.Getter(N.pos2, J.F0(Leviathan_41_get_pos2));
Leviathan_41.Method(N.sleepPose, J.F0(Leviathan_41_sleepPose));
Leviathan_41.Method(N.wake, J.F0(Leviathan_41_wake));
Leviathan_41.Method(N.defeat, J.F0(Leviathan_41_defeat));
Leviathan_41.Getter(N.open, J.F0(Leviathan_41_get_open));
Leviathan_41.Method(N.close, J.F0(Leviathan_41_close));
Leviathan_41.Method(N.hitSphere, J.F0(Leviathan_41_hitSphere));
Leviathan_41.Method(N.update, J.F1(Leviathan_41_update));
Leviathan_41.Method(N.gust, J.F2(Leviathan_41_gust));
Leviathan_41.Method(N.fireAt, J.F1(Leviathan_41_fireAt));
Leviathan_41.Method(N.targets, J.F2(Leviathan_41_targets));
Titan_43.Setup((Val)Guardian_36);
Titan_43.ctor = (Fn)J.F1(Titan_43_ctor).o;
Titan_43.Method(N.sleepPose, J.F0(Titan_43_sleepPose));
Titan_43.Method(N.paint, J.F0(Titan_43_paint));
Titan_43.Getter(N.open, J.F0(Titan_43_get_open));
Titan_43.Method(N.close, J.F0(Titan_43_close));
Titan_43.Method(N.hitSphere, J.F0(Titan_43_hitSphere));
Titan_43.Method(N.update, J.F1(Titan_43_update));
Titan_43.Method(N.waterAt, J.F2(Titan_43_waterAt));
Titan_43.Method(N.fireAt, J.F1(Titan_43_fireAt));
Titan_43.Method(N.solidHit, J.F1(Titan_43_solidHit));
Titan_43.Method(N.targets, J.F3(Titan_43_targets));
Thornmother_44.Setup((Val)Guardian_36);
Thornmother_44.ctor = (Fn)J.F1(Thornmother_44_ctor).o;
Thornmother_44.Method(N.sleepPose, J.F0(Thornmother_44_sleepPose));
Thornmother_44.Getter(N.open, J.F0(Thornmother_44_get_open));
Thornmother_44.Method(N.close, J.F0(Thornmother_44_close));
Thornmother_44.Method(N.hitSphere, J.F0(Thornmother_44_hitSphere));
Thornmother_44.Method(N.update, J.F1(Thornmother_44_update));
Thornmother_44.Method(N.waterAt, J.F2(Thornmother_44_waterAt));
Thornmother_44.Method(N.fireAt, J.F2(Thornmother_44_fireAt));
Thornmother_44.Method(N.pound, J.F1(Thornmother_44_pound));
Thornmother_44.Method(N.targets, J.F3(Thornmother_44_targets));
Shade_45.Setup((Val)Guardian_36);
Shade_45.ctor = (Fn)J.F1(Shade_45_ctor).o;
Shade_45.Method(N.sleepPose, J.F0(Shade_45_sleepPose));
Shade_45.Method(N.litLamp, J.F0(Shade_45_litLamp));
Shade_45.Getter(N.open, J.F0(Shade_45_get_open));
Shade_45.Method(N.close, J.F0(Shade_45_close));
Shade_45.Method(N.hitSphere, J.F0(Shade_45_hitSphere));
Shade_45.Method(N.update, J.F1(Shade_45_update));
Shade_45.Method(N.hitAny, J.F3(Shade_45_hitAny));
Shade_45.Method(N.fireAt, J.F2(Shade_45_fireAt));
Shade_45.Method(N.waterAt, J.F2(Shade_45_waterAt));
Shade_45.Method(N.gust, J.F2(Shade_45_gust));
Shade_45.Method(N.pound, J.F1(Shade_45_pound));
Shade_45.Method(N.targets, J.F2(Shade_45_targets));
Sandwyrm_46.Setup((Val)Guardian_36);
Sandwyrm_46.ctor = (Fn)J.F1(Sandwyrm_46_ctor).o;
Sandwyrm_46.Method(N.sleepPose, J.F0(Sandwyrm_46_sleepPose));
Sandwyrm_46.Getter(N.open, J.F0(Sandwyrm_46_get_open));
Sandwyrm_46.Method(N.close, J.F0(Sandwyrm_46_close));
Sandwyrm_46.Method(N.hitSphere, J.F0(Sandwyrm_46_hitSphere));
Sandwyrm_46.Method(N.update, J.F1(Sandwyrm_46_update));
Sandwyrm_46.Method(N.waterAt, J.F2(Sandwyrm_46_waterAt));
Sandwyrm_46.Method(N.fireAt, J.F2(Sandwyrm_46_fireAt));
Sandwyrm_46.Method(N.gust, J.F2(Sandwyrm_46_gust));
Sandwyrm_46.Method(N.pound, J.F1(Sandwyrm_46_pound));
Sandwyrm_46.Method(N.targets, J.F3(Sandwyrm_46_targets));
Thunderhawk_47.Setup((Val)Guardian_36);
Thunderhawk_47.ctor = (Fn)J.F1(Thunderhawk_47_ctor).o;
Thunderhawk_47.Method(N.sleepPose, J.F0(Thunderhawk_47_sleepPose));
Thunderhawk_47.Getter(N.open, J.F0(Thunderhawk_47_get_open));
Thunderhawk_47.Method(N.close, J.F0(Thunderhawk_47_close));
Thunderhawk_47.Method(N.hitSphere, J.F0(Thunderhawk_47_hitSphere));
Thunderhawk_47.Method(N.update, J.F1(Thunderhawk_47_update));
Thunderhawk_47.Method(N.fireAt, J.F2(Thunderhawk_47_fireAt));
Thunderhawk_47.Method(N.waterAt, J.F2(Thunderhawk_47_waterAt));
Thunderhawk_47.Method(N.gust, J.F2(Thunderhawk_47_gust));
Thunderhawk_47.Method(N.pound, J.F1(Thunderhawk_47_pound));
Thunderhawk_47.Method(N.targets, J.F1(Thunderhawk_47_targets));
GKIND_COL_48 = J.O(L14, 9077928d, 16742960d, 10152191d, 3836632d, 13150328d);
Golem_49.Setup((Val)Guardian_36);
Golem_49.ctor = (Fn)J.F1(Golem_49_ctor).o;
Golem_49.Method(N.sleepPose, J.F0(Golem_49_sleepPose));
Golem_49.Method(N.setKind, J.F1(Golem_49_setKind));
Golem_49.Method(N.hitSphere, J.F0(Golem_49_hitSphere));
Golem_49.Method(N.hitBy, J.F2(Golem_49_hitBy));
Golem_49.Method(N.update, J.F1(Golem_49_update));
Golem_49.Method(N.fireAt, J.F2(Golem_49_fireAt));
Golem_49.Method(N.waterAt, J.F2(Golem_49_waterAt));
Golem_49.Method(N.gust, J.F2(Golem_49_gust));
Golem_49.Method(N.solidHit, J.F1(Golem_49_solidHit));
Golem_49.Method(N.targets, J.F1(Golem_49_targets));
Choir_50.Setup((Val)Guardian_36);
Choir_50.ctor = (Fn)J.F1(Choir_50_ctor).o;
Choir_50.Method(N.sleepPose, J.F0(Choir_50_sleepPose));
Choir_50.Method(N.place, J.F1(Choir_50_place));
Choir_50.Method(N.hitSphere, J.F0(Choir_50_hitSphere));
Choir_50.Method(N.strike, J.F2(Choir_50_strike));
Choir_50.Method(N.update, J.F1(Choir_50_update));
Choir_50.Method(N.fireAt, J.F2(Choir_50_fireAt));
Choir_50.Method(N.waterAt, J.F2(Choir_50_waterAt));
Choir_50.Method(N.gust, J.F2(Choir_50_gust));
Choir_50.Method(N.solidHit, J.F1(Choir_50_solidHit));
Choir_50.Method(N.targets, J.F1(Choir_50_targets));
Sporeking_51.Setup((Val)Guardian_36);
Sporeking_51.ctor = (Fn)J.F1(Sporeking_51_ctor).o;
Sporeking_51.Method(N.sleepPose, J.F0(Sporeking_51_sleepPose));
Sporeking_51.Getter(N.open, J.F0(Sporeking_51_get_open));
Sporeking_51.Method(N.close, J.F0(Sporeking_51_close));
Sporeking_51.Method(N.hitSphere, J.F0(Sporeking_51_hitSphere));
Sporeking_51.Method(N.burn, J.F1(Sporeking_51_burn));
Sporeking_51.Method(N.update, J.F1(Sporeking_51_update));
Sporeking_51.Method(N.fireAt, J.F2(Sporeking_51_fireAt));
Sporeking_51.Method(N.waterAt, J.F2(Sporeking_51_waterAt));
Sporeking_51.Method(N.gust, J.F2(Sporeking_51_gust));
Sporeking_51.Method(N.pound, J.F1(Sporeking_51_pound));
Sporeking_51.Method(N.solidHit, J.F1(Sporeking_51_solidHit));
Sporeking_51.Method(N.targets, J.F2(Sporeking_51_targets));
Maw_52.Setup((Val)Guardian_36);
Maw_52.ctor = (Fn)J.F1(Maw_52_ctor).o;
Maw_52.Method(N.setup, J.F0(Maw_52_setup));
Maw_52.Method(N.sleepPose, J.F0(Maw_52_sleepPose));
Maw_52.Getter(N.open, J.F0(Maw_52_get_open));
Maw_52.Method(N.close, J.F0(Maw_52_close));
Maw_52.Method(N.mouth, J.F0(Maw_52_mouth));
Maw_52.Method(N.hitSphere, J.F0(Maw_52_hitSphere));
Maw_52.Method(N.update, J.F1(Maw_52_update));
Maw_52.Method(N.fireAt, J.F2(Maw_52_fireAt));
Maw_52.Method(N.waterAt, J.F2(Maw_52_waterAt));
Maw_52.Method(N.gust, J.F2(Maw_52_gust));
Maw_52.Method(N.pound, J.F1(Maw_52_pound));
Maw_52.Method(N.solidHit, J.F1(Maw_52_solidHit));
Maw_52.Method(N.targets, J.F3(Maw_52_targets));
Toad_53.Setup((Val)Guardian_36);
Toad_53.ctor = (Fn)J.F1(Toad_53_ctor).o;
Toad_53.Method(N.setup, J.F0(Toad_53_setup));
Toad_53.Method(N.panPos, J.F1(Toad_53_panPos));
Toad_53.Method(N.sleepPose, J.F0(Toad_53_sleepPose));
Toad_53.Getter(N.open, J.F0(Toad_53_get_open));
Toad_53.Method(N.close, J.F0(Toad_53_close));
Toad_53.Method(N.hitSphere, J.F0(Toad_53_hitSphere));
Toad_53.Method(N.defeat, J.F0(Toad_53_defeat));
Toad_53.Method(N.update, J.F1(Toad_53_update));
Toad_53.Method(N.fireAt, J.F2(Toad_53_fireAt));
Toad_53.Method(N.waterAt, J.F2(Toad_53_waterAt));
Toad_53.Method(N.gust, J.F2(Toad_53_gust));
Toad_53.Method(N.pound, J.F1(Toad_53_pound));
Toad_53.Method(N.solidHit, J.F1(Toad_53_solidHit));
Toad_53.Method(N.targets, J.F1(Toad_53_targets));
Rumbleback_54.Setup((Val)Guardian_36);
Rumbleback_54.ctor = (Fn)J.F1(Rumbleback_54_ctor).o;
Rumbleback_54.Method(N.sleepPose, J.F0(Rumbleback_54_sleepPose));
Rumbleback_54.Getter(N.open, J.F0(Rumbleback_54_get_open));
Rumbleback_54.Method(N.close, J.F0(Rumbleback_54_close));
Rumbleback_54.Method(N.hitSphere, J.F0(Rumbleback_54_hitSphere));
Rumbleback_54.Method(N.stopped, J.F1(Rumbleback_54_stopped));
Rumbleback_54.Method(N.update, J.F1(Rumbleback_54_update));
Rumbleback_54.Method(N.fireAt, J.F2(Rumbleback_54_fireAt));
Rumbleback_54.Method(N.waterAt, J.F2(Rumbleback_54_waterAt));
Rumbleback_54.Method(N.gust, J.F2(Rumbleback_54_gust));
Rumbleback_54.Method(N.pound, J.F1(Rumbleback_54_pound));
Rumbleback_54.Method(N.solidHit, J.F1(Rumbleback_54_solidHit));
Rumbleback_54.Method(N.targets, J.F1(Rumbleback_54_targets));
Ringhorn_55.Setup((Val)Guardian_36);
Ringhorn_55.ctor = (Fn)J.F1(Ringhorn_55_ctor).o;
Ringhorn_55.Method(N.sleepPose, J.F0(Ringhorn_55_sleepPose));
Ringhorn_55.Method(N.facing, J.F0(Ringhorn_55_facing));
Ringhorn_55.Method(N.hitSphere, J.F0(Ringhorn_55_hitSphere));
Ringhorn_55.Method(N.backPoint, J.F0(Ringhorn_55_backPoint));
Ringhorn_55.Method(N.behind, J.F1(Ringhorn_55_behind));
Ringhorn_55.Method(N.close, J.F0(Ringhorn_55_close));
Ringhorn_55.Method(N.blow, J.F2(Ringhorn_55_blow));
Ringhorn_55.Method(N.update, J.F1(Ringhorn_55_update));
Ringhorn_55.Method(N.fireAt, J.F2(Ringhorn_55_fireAt));
Ringhorn_55.Method(N.waterAt, J.F2(Ringhorn_55_waterAt));
Ringhorn_55.Method(N.gust, J.F2(Ringhorn_55_gust));
Ringhorn_55.Method(N.windHit, J.F1(Ringhorn_55_windHit));
Ringhorn_55.Method(N.pound, J.F1(Ringhorn_55_pound));
Ringhorn_55.Method(N.solidHit, J.F1(Ringhorn_55_solidHit));
Ringhorn_55.Method(N.targets, J.F1(Ringhorn_55_targets));
Frostbark_56.Setup((Val)Guardian_36);
Frostbark_56.ctor = (Fn)J.F1(Frostbark_56_ctor).o;
Frostbark_56.Getter(N.armored, J.F0(Frostbark_56_get_armored));
Frostbark_56.Method(N.sleepPose, J.F0(Frostbark_56_sleepPose));
Frostbark_56.Method(N.wake, J.F0(Frostbark_56_wake));
Frostbark_56.Method(N.roar, J.F0(Frostbark_56_roar));
Frostbark_56.Method(N.close, J.F0(Frostbark_56_close));
Frostbark_56.Method(N.hitSphere, J.F0(Frostbark_56_hitSphere));
Frostbark_56.Method(N.update, J.F1(Frostbark_56_update));
Frostbark_56.Method(N.blow, J.F2(Frostbark_56_blow));
Frostbark_56.Method(N.fireAt, J.F2(Frostbark_56_fireAt));
Frostbark_56.Method(N.waterAt, J.F2(Frostbark_56_waterAt));
Frostbark_56.Method(N.pound, J.F1(Frostbark_56_pound));
Frostbark_56.Method(N.solidHit, J.F1(Frostbark_56_solidHit));
Frostbark_56.Method(N.targets, J.F2(Frostbark_56_targets));
Haywarden_57.Setup((Val)Guardian_36);
Haywarden_57.ctor = (Fn)J.F1(Haywarden_57_ctor).o;
Haywarden_57.Method(N.sleepPose, J.F0(Haywarden_57_sleepPose));
Haywarden_57.Method(N.paint, J.F0(Haywarden_57_paint));
Haywarden_57.Method(N.hitSphere, J.F0(Haywarden_57_hitSphere));
Haywarden_57.Method(N.ignite, J.F0(Haywarden_57_ignite));
Haywarden_57.Method(N.douse, J.F1(Haywarden_57_douse));
Haywarden_57.Method(N.close, J.F0(Haywarden_57_close));
Haywarden_57.Method(N.update, J.F1(Haywarden_57_update));
Haywarden_57.Method(N.fireAt, J.F2(Haywarden_57_fireAt));
Haywarden_57.Method(N.waterAt, J.F2(Haywarden_57_waterAt));
Haywarden_57.Method(N.gust, J.F2(Haywarden_57_gust));
Haywarden_57.Method(N.pound, J.F1(Haywarden_57_pound));
Haywarden_57.Method(N.solidHit, J.F1(Haywarden_57_solidHit));
Haywarden_57.Method(N.targets, J.F3(Haywarden_57_targets));
v3c_58 = (Val)new Three.Color();
MILL_OPEN_59 = 6.5d;
HOUND_DAZ_60 = 5d;
Gloamhound_61.Setup((Val)Guardian_36);
Gloamhound_61.ctor = (Fn)J.F1(Gloamhound_61_ctor).o;
Gloamhound_61.Getter(N.dazzled, J.F0(Gloamhound_61_get_dazzled));
Gloamhound_61.Method(N.lumbsNear, J.F1(Gloamhound_61_lumbsNear));
Gloamhound_61.Method(N.scares, J.F1(Gloamhound_61_scares));
Gloamhound_61.Method(N.sleepPose, J.F0(Gloamhound_61_sleepPose));
Gloamhound_61.Method(N.hitSphere, J.F0(Gloamhound_61_hitSphere));
Gloamhound_61.Method(N.close, J.F0(Gloamhound_61_close));
Gloamhound_61.Method(N.howl, J.F0(Gloamhound_61_howl));
Gloamhound_61.Method(N.update, J.F1(Gloamhound_61_update));
Gloamhound_61.Method(N.fireAt, J.F2(Gloamhound_61_fireAt));
Gloamhound_61.Method(N.waterAt, J.F0(Gloamhound_61_waterAt));
Gloamhound_61.Method(N.pound, J.F1(Gloamhound_61_pound));
Gloamhound_61.Method(N.solidHit, J.F1(Gloamhound_61_solidHit));
Gloamhound_61.Method(N.targets, J.F3(Gloamhound_61_targets));
Millwheel_62.Setup((Val)Guardian_36);
Millwheel_62.ctor = (Fn)J.F1(Millwheel_62_ctor).o;
Millwheel_62.Method(N.dammed, J.F1(Millwheel_62_dammed));
Millwheel_62.Getter(N.open, J.F0(Millwheel_62_get_open));
Millwheel_62.Method(N.sleepPose, J.F0(Millwheel_62_sleepPose));
Millwheel_62.Method(N.hitSphere, J.F0(Millwheel_62_hitSphere));
Millwheel_62.Method(N.close, J.F0(Millwheel_62_close));
Millwheel_62.Method(N.heave, J.F0(Millwheel_62_heave));
Millwheel_62.Method(N.update, J.F1(Millwheel_62_update));
Millwheel_62.Method(N.fireAt, J.F2(Millwheel_62_fireAt));
Millwheel_62.Method(N.waterAt, J.F2(Millwheel_62_waterAt));
Millwheel_62.Method(N.pound, J.F1(Millwheel_62_pound));
Millwheel_62.Method(N.solidHit, J.F1(Millwheel_62_solidHit));
Millwheel_62.Method(N.targets, J.F2(Millwheel_62_targets));
HAUL_OFF_63 = 6d;
Hauler_64.Setup((Val)Guardian_36);
Hauler_64.ctor = (Fn)J.F1(Hauler_64_ctor).o;
Hauler_64.Getter(N.off, J.F0(Hauler_64_get_off));
Hauler_64.Method(N.at, J.F2(Hauler_64_at));
Hauler_64.Method(N.sleepPose, J.F0(Hauler_64_sleepPose));
Hauler_64.Method(N.pose, J.F0(Hauler_64_pose));
Hauler_64.Method(N.hitSphere, J.F0(Hauler_64_hitSphere));
Hauler_64.Method(N.close, J.F0(Hauler_64_close));
Hauler_64.Method(N.rerail, J.F0(Hauler_64_rerail));
Hauler_64.Method(N.derail, J.F1(Hauler_64_derail));
Hauler_64.Method(N.update, J.F1(Hauler_64_update));
Hauler_64.Method(N.fireAt, J.F2(Hauler_64_fireAt));
Hauler_64.Method(N.waterAt, J.F2(Hauler_64_waterAt));
Hauler_64.Method(N.pound, J.F1(Hauler_64_pound));
Hauler_64.Method(N.solidHit, J.F1(Hauler_64_solidHit));
Hauler_64.Method(N.railAhead, J.F0(Hauler_64_railAhead));
Hauler_64.Method(N.targets, J.F3(Hauler_64_targets));
RAM_PULL_65 = 8d;
PIN_T_66 = 5d;
Ram_67.Setup((Val)Guardian_36);
Ram_67.ctor = (Fn)J.F1(Ram_67_ctor).o;
Ram_67.Method(N.stones, J.F0(Ram_67_stones));
Ram_67.Method(N.sleepPose, J.F0(Ram_67_sleepPose));
Ram_67.Method(N.reset, J.F0(Ram_67_reset));
Ram_67.Getter(N.open, J.F0(Ram_67_get_open));
Ram_67.Method(N.hitSphere, J.F0(Ram_67_hitSphere));
Ram_67.Method(N.close, J.F0(Ram_67_close));
Ram_67.Method(N.puller, J.F0(Ram_67_puller));
Ram_67.Method(N.tearFree, J.F0(Ram_67_tearFree));
Ram_67.Method(N.update, J.F1(Ram_67_update));
Ram_67.Method(N.pose, J.F0(Ram_67_pose));
Ram_67.Method(N.fireAt, J.F2(Ram_67_fireAt));
Ram_67.Method(N.waterAt, J.F2(Ram_67_waterAt));
Ram_67.Method(N.gust, J.F2(Ram_67_gust));
Ram_67.Method(N.pound, J.F1(Ram_67_pound));
Ram_67.Method(N.solidHit, J.F1(Ram_67_solidHit));
Ram_67.Method(N.targets, J.F3(Ram_67_targets));
BAKE_T_68 = 6d;
Daubgiant_69.Setup((Val)Guardian_36);
Daubgiant_69.ctor = (Fn)J.F1(Daubgiant_69_ctor).o;
Daubgiant_69.Method(N.sleepPose, J.F0(Daubgiant_69_sleepPose));
Daubgiant_69.Getter(N.open, J.F0(Daubgiant_69_get_open));
Daubgiant_69.Method(N.hitSphere, J.F0(Daubgiant_69_hitSphere));
Daubgiant_69.Method(N.close, J.F0(Daubgiant_69_close));
Daubgiant_69.Method(N.look, J.F0(Daubgiant_69_look));
Daubgiant_69.Method(N.bake, J.F0(Daubgiant_69_bake));
Daubgiant_69.Method(N.soften, J.F1(Daubgiant_69_soften));
Daubgiant_69.Method(N.update, J.F1(Daubgiant_69_update));
Daubgiant_69.Method(N.pose, J.F0(Daubgiant_69_pose));
Daubgiant_69.Method(N.fireAt, J.F2(Daubgiant_69_fireAt));
Daubgiant_69.Method(N.waterAt, J.F2(Daubgiant_69_waterAt));
Daubgiant_69.Method(N.gust, J.F2(Daubgiant_69_gust));
Daubgiant_69.Method(N.pound, J.F1(Daubgiant_69_pound));
Daubgiant_69.Method(N.solidHit, J.F1(Daubgiant_69_solidHit));
Daubgiant_69.Method(N.targets, J.F3(Daubgiant_69_targets));
DOWN_T_70 = 6d;
EYE_T_71 = 1.5d;
LEAP_T_72 = 1d;
HOLD_73 = 6d;
BELOW_74 = 5.4d;
CanopyKing_75.Setup((Val)Guardian_36);
CanopyKing_75.ctor = (Fn)J.F1(CanopyKing_75_ctor).o;
CanopyKing_75.Method(N.vines, J.F0(CanopyKing_75_vines));
CanopyKing_75.Method(N.hold, J.F2(CanopyKing_75_hold));
CanopyKing_75.Method(N.whole, J.F1(CanopyKing_75_whole));
CanopyKing_75.Method(N.unmark, J.F0(CanopyKing_75_unmark));
CanopyKing_75.Method(N.sleepPose, J.F0(CanopyKing_75_sleepPose));
CanopyKing_75.Method(N.reset, J.F0(CanopyKing_75_reset));
CanopyKing_75.Getter(N.open, J.F0(CanopyKing_75_get_open));
CanopyKing_75.Method(N.hitSphere, J.F0(CanopyKing_75_hitSphere));
CanopyKing_75.Method(N.close, J.F0(CanopyKing_75_close));
CanopyKing_75.Method(N.wake, J.F0(CanopyKing_75_wake));
CanopyKing_75.Method(N.pick, J.F1(CanopyKing_75_pick));
CanopyKing_75.Method(N.climb, J.F0(CanopyKing_75_climb));
CanopyKing_75.Method(N.update, J.F1(CanopyKing_75_update));
CanopyKing_75.Method(N.pose, J.F0(CanopyKing_75_pose));
CanopyKing_75.Method(N.fireAt, J.F2(CanopyKing_75_fireAt));
CanopyKing_75.Method(N.waterAt, J.F2(CanopyKing_75_waterAt));
CanopyKing_75.Method(N.gust, J.F2(CanopyKing_75_gust));
CanopyKing_75.Method(N.pound, J.F1(CanopyKing_75_pound));
CanopyKing_75.Method(N.solidHit, J.F1(CanopyKing_75_solidHit));
CanopyKing_75.Method(N.targets, J.F3(CanopyKing_75_targets));
RAM_V_76 = 9d;
HB_DOWN_77 = 6d;
HB_CLIMB_78 = 1.2d;
Hornback_79.Setup((Val)Guardian_36);
Hornback_79.ctor = (Fn)J.F1(Hornback_79_ctor).o;
Hornback_79.Method(N.sleepPose, J.F0(Hornback_79_sleepPose));
Hornback_79.Method(N.reset, J.F0(Hornback_79_reset));
Hornback_79.Getter(N.open, J.F0(Hornback_79_get_open));
Hornback_79.Method(N.hitSphere, J.F0(Hornback_79_hitSphere));
Hornback_79.Method(N.close, J.F0(Hornback_79_close));
Hornback_79.Method(N.wake, J.F0(Hornback_79_wake));
Hornback_79.Method(N.rammed, J.F2(Hornback_79_rammed));
Hornback_79.Method(N.update, J.F1(Hornback_79_update));
Hornback_79.Method(N.pose, J.F0(Hornback_79_pose));
Hornback_79.Method(N.fireAt, J.F2(Hornback_79_fireAt));
Hornback_79.Method(N.waterAt, J.F2(Hornback_79_waterAt));
Hornback_79.Method(N.gust, J.F2(Hornback_79_gust));
Hornback_79.Method(N.pound, J.F1(Hornback_79_pound));
Hornback_79.Method(N.solidHit, J.F1(Hornback_79_solidHit));
Hornback_79.Method(N.targets, J.F3(Hornback_79_targets));
MQ_R_80 = 11d;
MQ_V_81 = 7.5d;
MQ_OPEN_82 = 5.5d;
MQ_BOWL_83 = 10.5d;
Masquer_84.Setup((Val)Guardian_36);
Masquer_84.ctor = (Fn)J.F1(Masquer_84_ctor).o;
Masquer_84.Method(N.sleepPose, J.F0(Masquer_84_sleepPose));
Masquer_84.Method(N.reset, J.F0(Masquer_84_reset));
Masquer_84.Getter(N.open, J.F0(Masquer_84_get_open));
Masquer_84.Method(N.hitSphere, J.F0(Masquer_84_hitSphere));
Masquer_84.Method(N.close, J.F0(Masquer_84_close));
Masquer_84.Method(N.wake, J.F0(Masquer_84_wake));
Masquer_84.Method(N.across, J.F0(Masquer_84_across));
Masquer_84.Method(N.update, J.F1(Masquer_84_update));
Masquer_84.Method(N.pose, J.F0(Masquer_84_pose));
Masquer_84.Method(N.fireAt, J.F2(Masquer_84_fireAt));
Masquer_84.Method(N.waterAt, J.F2(Masquer_84_waterAt));
Masquer_84.Method(N.gust, J.F2(Masquer_84_gust));
Masquer_84.Method(N.pound, J.F1(Masquer_84_pound));
Masquer_84.Method(N.solidHit, J.F1(Masquer_84_solidHit));
Masquer_84.Method(N.targets, J.F3(Masquer_84_targets));
TK_V_85 = 16d;
TK_EYE_86 = 1.5d;
FOUND_T_87 = 6d;
Tusker_88.Setup((Val)Guardian_36);
Tusker_88.ctor = (Fn)J.F1(Tusker_88_ctor).o;
Tusker_88.Method(N.rink, J.F0(Tusker_88_rink));
Tusker_88.Method(N.sleepPose, J.F0(Tusker_88_sleepPose));
Tusker_88.Getter(N.open, J.F0(Tusker_88_get_open));
Tusker_88.Method(N.hitSphere, J.F0(Tusker_88_hitSphere));
Tusker_88.Method(N.close, J.F0(Tusker_88_close));
Tusker_88.Method(N.wake, J.F0(Tusker_88_wake));
Tusker_88.Method(N.free, J.F2(Tusker_88_free));
Tusker_88.Method(N.update, J.F1(Tusker_88_update));
Tusker_88.Method(N.pose, J.F0(Tusker_88_pose));
Tusker_88.Method(N.fireAt, J.F2(Tusker_88_fireAt));
Tusker_88.Method(N.waterAt, J.F2(Tusker_88_waterAt));
Tusker_88.Method(N.gust, J.F2(Tusker_88_gust));
Tusker_88.Method(N.pound, J.F1(Tusker_88_pound));
Tusker_88.Method(N.solidHit, J.F1(Tusker_88_solidHit));
Tusker_88.Method(N.targets, J.F3(Tusker_88_targets));
Guardians_89.Setup(default(Val));
Guardians_89.ctor = (Fn)J.F1(Guardians_89_ctor).o;
Guardians_89.Method(N.left, J.F0(Guardians_89_left));
Guardians_89.Getter(N.active, J.F0(Guardians_89_get_active));
Guardians_89.Method(N.restore, J.F0(Guardians_89_restore));
Guardians_89.Method(N.update, J.F1(Guardians_89_update));
Guardians_89.Method(N.interact, J.F0(Guardians_89_interact));
Guardians_89.Method(N.rock, J.F3(Guardians_89_rock));
Guardians_89.Method(N.callOut, J.F0(Guardians_89_callOut));
Guardians_89.Method(N.pound, J.F2(Guardians_89_pound));
Guardians_89.Method(N.gust, J.F2(Guardians_89_gust));
Guardians_89.Method(N.fireAt, J.F2(Guardians_89_fireAt));
Guardians_89.Method(N.waterAt, J.F2(Guardians_89_waterAt));
Guardians_89.Method(N.solidHit, J.F1(Guardians_89_solidHit));
Guardians_89.Method(N.targets, J.F3(Guardians_89_targets));
return default(Val);
}
public static Val Guardian_36_ctor(Val self, Val G_92, Val id_93, Val name_94, Val isle_95, Val hp_96, Val cap_97) { _ = J.Set(self, N.G, ref S[0], G_92);
_ = J.Set(self, N.id, ref S[1], id_93);
_ = J.Set(self, N.name, ref S[2], name_94);
_ = J.Set(self, N.isle, ref S[3], isle_95);
_ = J.Set(self, N.maxHp, ref S[5], J.Set(self, N.hp, ref S[4], hp_96));
_ = J.Set(self, N.cap, ref S[6], cap_97);
_ = J.Set(self, N.state, ref S[7], "sleep");
_ = J.Set(self, N.t, ref S[8], 0d);
_ = J.Set(self, N.took, ref S[9], 0d);
_ = J.Set(self, N.hitT, ref S[10], 0d);
_ = J.Set(self, N.home, ref S[11], M_world.P_148(isle_95, 0d, 0d, 0d));
_ = J.Set(self, N.pos, ref S[14], J.M(J.Get(self, N.home, ref S[12]), N.clone, ref S[13]));
_ = J.Set(self, N.orbs, ref S[15], J.A());
_ = J.Set(self, N.rings, ref S[16], J.A());
_ = J.Set(self, N.obj, ref S[17], lvl_35((Val)new Three.Group(), isle_95));
_ = J.M(J.Get(G_92, N.scene, ref S[18]), N.add, ref S[19], J.Get(self, N.obj, ref S[20]));
return default(Val);
}
public static Val Guardian_36_get_dead(Val self) { return (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[21]), N.state, ref S[22]), N.guard, ref S[23]), J.Get(self, N.id, ref S[24]))));
}
public static Val Guardian_36_get_awake(Val self) { return (Val)((!J.Eq(J.Get(self, N.state, ref S[25]), (Val)("sleep")) && !J.T(J.Get(self, N.dead, ref S[26]))));
}
public static Val Guardian_36_get_frac(Val self) { return (Val)((J.Gn(self, N.hp, ref S[27]) / J.Gn(self, N.maxHp, ref S[28])));
}
public static Val Guardian_36_get_anger(Val self) { Val f_98 = J.Get(self, N.frac, ref S[29]);
return (Val)(((J.N(f_98) <= 0.51d) ? 2d : ((J.N(f_98) <= 0.7d) ? 1d : 0d)));
}
public static Val Guardian_36_shouldWake(Val self) { Val G_99 = J.Get(self, N.G, ref S[30]);
Val p_100 = J.Get(J.Get(G_99, N.player, ref S[31]), N.pos, ref S[32]);
if ((((((J.T(J.Get(self, N.dead, ref S[33])) || J.T(J.Get(G_99, N.cut, ref S[34]))) || !J.Eq(J.Get(G_99, N.level, ref S[35]), J.Get(self, N.isle, ref S[36]))) || !J.T(J.GetK(J.Get(G_99, N.state, ref S[37]), J.Get(self, N.heartKey, ref S[38])))) || J.T(J.Get(G_99, N.peace, ref S[39]))) || J.T(J.M(J.Get(G_99, N.ui, ref S[40]), N.dialogueActive, ref S[41])))) { return (Val)(false);
}
if (J.Eq(J.Get(self, N.since, ref S[42]), default(Val))) { _ = J.Set(self, N.since, ref S[44], J.Get(G_99, N.time, ref S[43]));
_ = J.M(G_99, N.hintOnce, ref S[45], ("guard-near-" + J.S(J.Get(self, N.id, ref S[46]))), "Something old sleeps near the heart of this isle. It will wake when you come close again.", 9d);
}
return (Val)((((J.N(J.Get(G_99, N.time, ref S[49])) - J.N(J.Get(self, N.since, ref S[50]))) > 20d) && (Lib.Hypot((J.Xn(p_100, ref S[57]) - J.Xn(J.Get(self, N.home, ref S[58]), ref S[59])), (J.Zn(p_100, ref S[60]) - J.Zn(J.Get(self, N.home, ref S[61]), ref S[62]))) < 13d)));
}
public static Val Guardian_36_near(Val self) { Val G_101 = J.Get(self, N.G, ref S[63]);
Val p_102 = J.Get(J.Get(G_101, N.player, ref S[64]), N.pos, ref S[65]);
return (Val)((((((((!J.T((J.NN(out Val t4, J.Get(G_101, N.cold, ref S[66])) ? J.M(t4, N.tells, ref S[67], J.Get(self, N.isle, ref S[68])) : default(Val))) && !J.T(J.Get(self, N.dead, ref S[69]))) && J.Eq(J.Get(self, N.state, ref S[70]), (Val)("sleep"))) && J.Eq(J.Get(G_101, N.level, ref S[71]), J.Get(self, N.isle, ref S[72]))) && !J.T(J.GetK(J.Get(G_101, N.state, ref S[73]), J.Get(self, N.heartKey, ref S[74])))) && !J.T((J.NN(out Val t5, J.GetK(J.Get(G_101, N.heartOf, ref S[75]), J.Get(self, N.isle, ref S[76]))) ? J.Get(t5, N.ready, ref S[77]) : default(Val)))) && (Lib.Hypot((J.Xn(p_102, ref S[84]) - J.Xn(J.Get(self, N.home, ref S[85]), ref S[86])), (J.Zn(p_102, ref S[87]) - J.Zn(J.Get(self, N.home, ref S[88]), ref S[89]))) < 9d)) && (Math.Abs((J.Yn(p_102, ref S[93]) - J.Yn(J.Get(self, N.home, ref S[94]), ref S[95]))) < 8d)));
}
public static Val Guardian_36_wake(Val self) { Val G_103 = J.Get(self, N.G, ref S[96]);
_ = J.Set(self, N.state, ref S[97], "fight");
_ = J.Set(self, N.hp, ref S[99], J.Get(self, N.maxHp, ref S[98]));
_ = J.Set(self, N.took, ref S[100], 0d);
_ = J.M(J.Get(G_103, N.ui, ref S[101]), N.banner, ref S[102], "a guardian stirs", J.Get(self, N.name, ref S[103]), J.Get(self, N.intro, ref S[104]));
_ = J.M(J.Get(G_103, N.ui, ref S[105]), N.objective, ref S[106], string.Concat("Defeat ", J.S(J.Get(self, N.name, ref S[107]))), 10d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_103, N.shake, ref S[108], 0.6d);
_ = M_input.rumble_8(1d, 0.8d, 500d);
return default(Val);
}
public static Val Guardian_36_reset(Val self) { _ = J.Set(self, N.state, ref S[109], "sleep");
_ = J.Set(self, N.hp, ref S[111], J.Get(self, N.maxHp, ref S[110]));
_ = J.M(self, N.clear, ref S[112]);
_ = J.M(self, N.sleepPose, ref S[113]);
return default(Val);
}
public static Val Guardian_36_clear(Val self) { { Arr t6 = J.It(J.Get(self, N.orbs, ref S[114])); for (int it6 = 0; it6 < t6.n; it6++) { Val o_104 = t6.a[it6];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[115]), N.scene, ref S[116]), N.remove, ref S[117], J.Get(o_104, N.mesh, ref S[118]));
} } }
{ Arr t7 = J.It(J.Get(self, N.rings, ref S[119])); for (int it7 = 0; it7 < t7.n; it7++) { Val r_105 = t7.a[it7];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[120]), N.scene, ref S[121]), N.remove, ref S[122], J.Get(r_105, N.mesh, ref S[123]));
} } }
_ = J.Set(self, N.orbs, ref S[124], J.A());
_ = J.Set(self, N.rings, ref S[125], J.A());
return default(Val);
}
public static Val Guardian_36_hurt(Val self, Val n_106, Val at_107) { Val G_108 = J.Get(self, N.G, ref S[126]);
if ((J.Gn(self, N.took, ref S[129]) >= J.N(J.Get(self, N.cap, ref S[130])))) { _ = J.M(self, N.clang, ref S[131], at_107, n_106);
return default(Val);
}
double d_109 = Lib.Min(J.N(n_106), (J.N(J.Get(self, N.cap, ref S[132])) - J.Gn(self, N.took, ref S[133])));
Val calm_110 = J.Get(self, N.anger, ref S[134]);
_ = J.Set(self, N.hp, ref S[136], (J.Gn(self, N.hp, ref S[135]) - d_109));
_ = J.Set(self, N.took, ref S[138], (J.Gn(self, N.took, ref S[137]) + d_109));
_ = J.Set(self, N.hitT, ref S[139], 0.2d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_108, N.shake, ref S[140], 0.25d);
_ = M_fx.burst_22(at_107, J.O(L0, 20d, 16765562d, 7d, 0.6d, 0.5d));
if ((J.Gn(self, N.hp, ref S[142]) <= 0d)) { _ = J.M(self, N.defeat, ref S[143]);
return default(Val);
}
if ((J.Gn(self, N.took, ref S[146]) >= J.N(J.Get(self, N.cap, ref S[147])))) { _ = J.M(self, N.close, ref S[148]);
}
_ = J.M(self, N.rouse, ref S[149], calm_110);
return default(Val);
}
public static Val Guardian_36_rouse(Val self, Val calm_111) { Val G_112 = J.Get(self, N.G, ref S[150]);
if (J.Gt(J.Get(self, N.anger, ref S[152]), calm_111)) { _ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(G_112, N.shake, ref S[153], 0.45d);
_ = M_input.rumble_8(0.7d, 0.5d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[154]), N.clone, ref S[155]), N.setY, ref S[156], (J.Yn(J.Get(self, N.pos, ref S[157]), ref S[158]) + 3d)), J.O(L0, 40d, 16738890d, 9d, 0.7d, 0.6d));
if (J.Eq(J.Get(self, N.anger, ref S[159]), (Val)(2d))) { _ = J.M(G_112, N.hintOnce, ref S[160], "guard-angry", "Now it is angry. It attacks faster, and its shots spread out. Slip between them.", 7d);
}
}
return default(Val);
}
public static Val Guardian_36_clang(Val self, Val at_113, Val p13_1) { Val n_114 = J.Def(p13_1) ? p13_1 : (Val)(1d);
Val G_115 = J.Get(self, N.G, ref S[161]);
Val calm_116 = J.Get(self, N.anger, ref S[162]);
_ = J.Set(self, N.hitT, ref S[163], 0.1d);
_ = M_audio.sfx_20((Val)("hit"), 0.7d);
_ = M_fx.burst_22(at_113, J.O(L0, 8d, 16769712d, 5d, 0.3d, 0.35d));
_ = J.Set(self, N.blows, ref S[165], ((J.T(out double t8, J.Gn(self, N.blows, ref S[164])) ? t8 : 0d) + 1d));
if ((J.Gn(self, N.blows, ref S[166]) == 8d)) { _ = J.M(G_115, N.hintOnce, ref S[167], ("guard-" + J.S(J.Get(self, N.id, ref S[168]))), J.Get(self, N.hint, ref S[169]), 9d);
}
if (J.T(J.Get(self, N.ironclad, ref S[170]))) { return default(Val);
}
_ = J.Set(self, N.hp, ref S[173], Lib.Max(J.N((J.T(out Val t9, J.Get(self, N.low, ref S[171])) ? t9 : (Val)(0d))), (J.Gn(self, N.hp, ref S[172]) - (CHIP_32 * J.N(n_114)))));
if ((J.Gn(self, N.hp, ref S[175]) <= 0d)) { _ = J.M(self, N.defeat, ref S[176]);
return default(Val);
}
_ = J.M(self, N.rouse, ref S[177], calm_116);
return default(Val);
}
public static Val Guardian_36_centre(Val self) { return J.M((J.T(J.Get(self, N.hitSphere, ref S[178])) ? J.M(self, N.hitSphere, ref S[179]) : J.Get(self, N.pos, ref S[180])), N.clone, ref S[181]);
}
public static Val Guardian_36_get_wide(Val self) { return (Val)((J.T(out double t10, J.Gn(self, N.girth, ref S[182])) ? t10 : 2.2d));
}
public static Val Guardian_36_struck(Val self, Val n_117, Val at_118) { if (!J.T(J.Get(self, N.awake, ref S[183]))) { return default(Val);
}
if (J.T(J.Get(self, N.blow, ref S[184]))) { _ = J.M(self, N.blow, ref S[185], at_118, n_117);
} else if (J.T(J.Get(self, N.strike, ref S[186]))) { _ = J.M(self, N.strike, ref S[187], at_118, n_117);
} else if (J.T(J.Get(self, N.hitBy, ref S[188]))) { _ = J.M(self, N.hitBy, ref S[189], (J.T(out Val t11, J.Get(J.Get(J.Get(self, N.G, ref S[190]), N.spells, ref S[191]), N.hitKind, ref S[192])) ? t11 : (Val)("stone")), at_118);
} else if (J.T(J.Get(self, N.open, ref S[193]))) { _ = J.M(self, N.hurt, ref S[194], n_117, at_118);
} else { _ = J.M(self, N.clang, ref S[195], at_118, n_117);
}



return default(Val);
}
public static Val Guardian_36_returned(Val self, Val at_119) { _ = J.Set(self, N.hitT, ref S[196], 0.3d);
_ = J.M(self, N.clang, ref S[197], at_119, 4d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[198]), N.hitStop, ref S[199], 0.08d);
_ = J.M(J.Get(self, N.G, ref S[200]), N.shake, ref S[201], 0.4d);
_ = J.Set(self, N.shotT, ref S[203], Lib.Max((J.T(out double t12, J.Gn(self, N.shotT, ref S[202])) ? t12 : 0d), 1.6d));
_ = M_fx.burst_22(at_119, J.O(L0, 40d, 16773320d, 10d, 0.6d, 0.55d));
return default(Val);
}
public static Val Guardian_36_defeat(Val self) { Val G_120 = J.Get(self, N.G, ref S[204]);
Val s_121 = J.Get(G_120, N.state, ref S[205]);
_ = J.SetK(J.Get(s_121, N.guard, ref S[208]), J.Get(self, N.id, ref S[207]), 1d);
_ = J.Set(self, N.state, ref S[209], "sleep");
_ = J.M(self, N.clear, ref S[210]);
_ = J.Set(J.Get(self, N.obj, ref S[212]), N.visible, ref S[213], false);
_ = J.Set(s_121, N.maxHp, ref S[215], (J.Gn(s_121, N.maxHp, ref S[214]) + 1d));
_ = J.Set(J.Get(G_120, N.player, ref S[218]), N.maxHp, ref S[219], J.Get(s_121, N.maxHp, ref S[217]));
_ = J.Set(J.Get(G_120, N.player, ref S[222]), N.hp, ref S[223], J.Get(s_121, N.maxHp, ref S[221]));
_ = J.M(G_120, N.addMotes, ref S[224], 60d);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(G_120, N.shake, ref S[225], 0.7d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[226]), N.clone, ref S[227]), N.setY, ref S[228], (J.Yn(J.Get(self, N.pos, ref S[229]), ref S[230]) + 3d)), J.O(L1, 160d, 16771232d, 12d, 1.8d, 0.7d, 5d));
_ = J.M(J.Get(G_120, N.ui, ref S[231]), N.banner, ref S[232], "guardian defeated", J.Get(self, N.name, ref S[233]), "One more heart, and 60 motes");
Val h_122 = J.GetK(J.Get(G_120, N.heartOf, ref S[234]), J.Get(self, N.isle, ref S[235]));
if ((J.T(h_122) && !J.T(J.GetK(s_121, J.Get(self, N.heartKey, ref S[236]))))) { _ = J.M(h_122, N.setProgress, ref S[237], 3d);
_ = J.M(J.Get(G_120, N.ui, ref S[238]), N.objective, ref S[239], "Its shadow is off the heartstone. Wake it", 14d);
} else { _ = J.M(J.Get(G_120, N.ui, ref S[240]), N.objective, ref S[241], string.Concat(J.S(J.Get(self, N.name, ref S[242])), " rests. ", J.S(J.M(J.Get(G_120, N.guardians, ref S[243]), N.left, ref S[244]))), 12d);
}
if (J.NN(out Val t17, J.Get(G_120, N.charms, ref S[245]))) { _ = J.M(t17, N.found, ref S[246], J.Get(self, N.id, ref S[247])); }
_ = J.M(G_120, N.save, ref S[248]);
return default(Val);
}
public static Val Guardian_36_shoot(Val self, Val from_123, Val to_124, Val speed_125, Val color_126, Val p19_4) { Val arc_127 = J.Def(p19_4) ? p19_4 : (Val)(0d);
double x_128 = (J.Xn(to_124, ref S[249]) - J.Xn(from_123, ref S[250]));
double z_129 = (J.Zn(to_124, ref S[251]) - J.Zn(from_123, ref S[252]));
double y_130 = J.Yn(to_124, ref S[253]);
_ = J.M(self, N.orb, ref S[254], from_123, to_124, speed_125, color_126, arc_127);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
if ((J.Eq(J.Get(self, N.anger, ref S[255]), (Val)(2d)) && !J.T(J.Get(self, N.fans, ref S[256])))) { { Arr t18 = (kept132 ??= J.It(J.A((-0.32d), 0.32d))); for (int it18 = 0; it18 < t18.n; it18++) { Val a_131 = t18.a[it18];
{ double c_132 = Lib.Cos(J.N(a_131));
double s_133 = Lib.Sin(J.N(a_131));
_ = J.M(self, N.orb, ref S[257], from_123, (Val)new Three.Vector3(((J.Xn(from_123, ref S[258]) + (x_128 * c_132)) - (z_129 * s_133)), y_130, ((J.Zn(from_123, ref S[259]) + (x_128 * s_133)) + (z_129 * c_132))), speed_125, color_126, arc_127);
} } }
}
return default(Val);
}
public static Val Guardian_36_orb(Val self, Val from_134, Val to_135, Val speed_136, Val color_137, Val arc_138) { Val G_139 = J.Get(self, N.G, ref S[260]);
Val m_140 = (Val)new Three.Mesh(orbGeo_33, (Val)new Three.MeshBasicMaterial(J.O(L2, color_137)));
_ = J.M(m_140, N.add, ref S[261], M_fx.glowSprite_24(color_137, 2.6d, 0.7d));
_ = J.M(J.Get(G_139, N.scene, ref S[262]), N.add, ref S[263], m_140);
Val vel_141 = J.M(J.M(to_135, N.clone, ref S[264]), N.sub, ref S[265], from_134);
double d_142 = J.N(J.M(vel_141, N.length, ref S[266]));
_ = J.M(J.M(vel_141, N.normalize, ref S[267]), N.multiplyScalar, ref S[268], speed_136);
if (J.T(arc_138)) { _ = J.Set(vel_141, N.y, ref S[270], (J.Yn(vel_141, ref S[269]) + ((J.N(arc_138) * d_142) / J.N(speed_136))));
}
_ = J.M(J.Get(self, N.orbs, ref S[271]), N.push, ref S[272], J.O(L3, m_140, J.M(from_134, N.clone, ref S[273]), vel_141, 4d, color_137, (J.T(arc_138) ? (2d * J.N(arc_138)) : 0d)));
return default(Val);
}
public static Val Guardian_36_ringOut(Val self, Val at_143, Val color_144, Val speed_145) { Val m_146 = (Val)new Three.Mesh(ringGeo_34, (Val)new Three.MeshBasicMaterial(J.O(L2, color_144)));
_ = J.Set(J.Get(m_146, N.rotation, ref S[275]), N.x, ref S[276], (Math.PI / 2d));
_ = J.M(J.Get(m_146, N.position, ref S[277]), N.set, ref S[278], J.X(at_143, ref S[279]), (J.Yn(at_143, ref S[280]) + 0.35d), J.Z(at_143, ref S[281]));
_ = J.M(J.Get(J.Get(self, N.G, ref S[282]), N.scene, ref S[283]), N.add, ref S[284], m_146);
_ = J.M(J.Get(self, N.rings, ref S[285]), N.push, ref S[286], J.O(L4, m_146, 1.5d, false, J.M(at_143, N.clone, ref S[287]), speed_145));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[288]), N.shake, ref S[289], 0.3d);
return default(Val);
}
public static Val Guardian_36_updateShots(Val self, Val dt_147) { Val G_148 = J.Get(self, N.G, ref S[290]);
Val pl_149 = J.Get(G_148, N.player, ref S[291]);
{ double i_150 = (J.Len(J.Get(self, N.orbs, ref S[292])) - 1d);
for (; (i_150 >= 0d); i_150--) { { Val o_151 = default(Val);
o_151 = J.At(J.Get(self, N.orbs, ref S[293]), i_150);
_ = J.Set(o_151, N.life, ref S[295], (J.Gn(o_151, N.life, ref S[294]) - J.N(dt_147)));
_ = J.Set(J.Tmp(out Val t20, J.Get(o_151, N.vel, ref S[296])), N.y, ref S[299], (J.Yn(t20, ref S[297]) - (J.N(J.Get(o_151, N.g, ref S[298])) * J.N(dt_147))));
_ = J.M(J.Get(o_151, N.pos, ref S[300]), N.addScaledVector, ref S[301], J.Get(o_151, N.vel, ref S[302]), dt_147);
_ = J.M(J.Get(J.Get(o_151, N.mesh, ref S[303]), N.position, ref S[304]), N.copy, ref S[305], J.Get(o_151, N.pos, ref S[306]));
if ((Lib.Random() < (J.N(dt_147) * 30d))) { _ = M_fx.spawn_19(J.Get(o_151, N.pos, ref S[307]), J.O(L5, 0d, 0.5d, 0d), J.O(L6, J.Get(o_151, N.color, ref S[308]), 0.4d, 0.4d));
}
if ((J.T(J.Get(o_151, N.back, ref S[309])) && (J.N(J.M(J.Get(o_151, N.pos, ref S[314]), N.distanceTo, ref S[315], J.M(self, N.centre, ref S[316]))) < J.N(J.Add(J.Get(self, N.wide, ref S[317]), (Val)(0.9d)))))) { _ = J.M(self, N.returned, ref S[318], J.M(J.Get(o_151, N.pos, ref S[319]), N.clone, ref S[320]));
_ = J.M(J.Get(G_148, N.scene, ref S[321]), N.remove, ref S[322], J.Get(o_151, N.mesh, ref S[323]));
_ = J.M(J.Get(self, N.orbs, ref S[324]), N.splice, ref S[325], i_150, 1d);
if (J.T(J.Get(self, N.dead, ref S[326]))) { return default(Val);
}
continue;
}
bool hitP_152 = (!J.T(J.Get(o_151, N.back, ref S[327])) && (J.N(J.M(J.Get(o_151, N.pos, ref S[337]), N.distanceTo, ref S[338], J.M(v3_30, N.set, ref S[339], J.X(J.Get(pl_149, N.pos, ref S[340]), ref S[341]), (J.Yn(J.Get(pl_149, N.pos, ref S[342]), ref S[343]) + 1d), J.Z(J.Get(pl_149, N.pos, ref S[344]), ref S[345])))) < 1.3d));
if (hitP_152) { _ = J.M(pl_149, N.hurt, ref S[346], J.Get(o_151, N.pos, ref S[347]), G_148);
}
Val blocked_153 = J.M(J.Get(G_148, N.platforms, ref S[348]), N.some, ref S[349], J.F1((_23, c_154) => (J.T(out Val t21, (J.T(out Val t22, (J.T(out Val t23, (J.T(out Val t24, J.Get(c_154, N.solid, ref S[350])) ? (Val)(!J.Eq(J.Get(c_154, N.@base, ref S[351]), default(Val))) : t24)) ? (Val)((J.Yn(J.Get(o_151, N.pos, ref S[355]), ref S[356]) < J.N(J.Add(J.Get(c_154, N.top, ref S[357]), (Val)(0.3d))))) : t23)) ? (Val)((J.Yn(J.Get(o_151, N.pos, ref S[361]), ref S[362]) > (J.N(J.Get(c_154, N.@base, ref S[363])) - 0.5d))) : t22)) ? (Val)(((Math.Pow((J.Xn(J.Get(o_151, N.pos, ref S[371]), ref S[372]) - J.Xn(c_154, ref S[373])), 2d) + Math.Pow((J.Zn(J.Get(o_151, N.pos, ref S[374]), ref S[375]) - J.Zn(c_154, ref S[376])), 2d)) < Math.Pow((J.Gn(c_154, N.r, ref S[377]) + 0.3d), 2d))) : t21)));
if ((((hitP_152 || J.T(blocked_153)) || (J.Gn(o_151, N.life, ref S[379]) <= 0d)) || (J.Yn(J.Get(o_151, N.pos, ref S[388]), ref S[389]) < (M_world.groundAt_145(J.Xn(J.Get(o_151, N.pos, ref S[390]), ref S[391]), J.Zn(J.Get(o_151, N.pos, ref S[392]), ref S[393]), (J.Yn(J.Get(o_151, N.pos, ref S[394]), ref S[395]) + 2d)) + 0.2d)))) { _ = M_fx.burst_22(J.Get(o_151, N.pos, ref S[396]), J.O(L0, 14d, J.Get(o_151, N.color, ref S[397]), 5d, 0.5d, 0.45d));
_ = J.M(J.Get(G_148, N.scene, ref S[398]), N.remove, ref S[399], J.Get(o_151, N.mesh, ref S[400]));
_ = J.M(J.Get(self, N.orbs, ref S[401]), N.splice, ref S[402], i_150, 1d);
}
} } }
{ double i_155 = (J.Len(J.Get(self, N.rings, ref S[403])) - 1d);
for (; (i_155 >= 0d); i_155--) { { Val r_156 = J.At(J.Get(self, N.rings, ref S[404]), i_155);
double pd_157 = Lib.Hypot((J.Xn(J.Get(pl_149, N.pos, ref S[405]), ref S[406]) - J.Xn(J.Get(r_156, N.at, ref S[407]), ref S[408])), (J.Zn(J.Get(pl_149, N.pos, ref S[409]), ref S[410]) - J.Zn(J.Get(r_156, N.at, ref S[411]), ref S[412])));
_ = J.Set(r_156, N.r, ref S[415], (J.Gn(r_156, N.r, ref S[413]) + (J.Gn(r_156, N.speed, ref S[414]) * J.N(dt_147))));
_ = J.M(J.Get(J.Get(r_156, N.mesh, ref S[416]), N.scale, ref S[417]), N.set, ref S[418], J.Get(r_156, N.r, ref S[419]), J.Get(r_156, N.r, ref S[420]), 6d);
if ((((!J.T(J.Get(r_156, N.hit, ref S[421])) && (Math.Abs((pd_157 - J.Gn(r_156, N.r, ref S[423]))) < 0.8d)) && (J.Yn(J.Get(pl_149, N.pos, ref S[428]), ref S[429]) < (J.Yn(J.Get(r_156, N.at, ref S[430]), ref S[431]) + 1.1d))) && (Math.Abs((J.Yn(J.Get(pl_149, N.pos, ref S[436]), ref S[437]) - J.Yn(J.Get(r_156, N.at, ref S[438]), ref S[439]))) < 3d))) { _ = J.Set(r_156, N.hit, ref S[440], true);
_ = J.M(pl_149, N.hurt, ref S[441], J.Get(r_156, N.at, ref S[442]), G_148);
}
if ((J.Gn(r_156, N.r, ref S[444]) > 22d)) { _ = J.M(J.Get(G_148, N.scene, ref S[445]), N.remove, ref S[446], J.Get(r_156, N.mesh, ref S[447]));
_ = J.M(J.Get(self, N.rings, ref S[448]), N.splice, ref S[449], i_155, 1d);
}
} } }
return default(Val);
}
public static Val Guardian_36_touch(Val self, Val R_158, Val top_159) { Val G_160 = J.Get(self, N.G, ref S[450]);
Val pl_161 = J.Get(G_160, N.player, ref S[451]);
double dx_162 = (J.Xn(J.Get(pl_161, N.pos, ref S[452]), ref S[453]) - J.Xn(J.Get(self, N.pos, ref S[454]), ref S[455]));
double dz_163 = (J.Zn(J.Get(pl_161, N.pos, ref S[456]), ref S[457]) - J.Zn(J.Get(self, N.pos, ref S[458]), ref S[459]));
double d_164 = (J.T(out double t25, Lib.Hypot(dx_162, dz_163)) ? t25 : 1d);
if ((((d_164 < J.N(R_158)) && (J.Yn(J.Get(pl_161, N.pos, ref S[464]), ref S[465]) < J.N(J.Add(J.Y(J.Get(self, N.pos, ref S[466]), ref S[467]), top_159)))) && (J.Yn(J.Get(pl_161, N.pos, ref S[472]), ref S[473]) > (J.Yn(J.Get(self, N.pos, ref S[474]), ref S[475]) - 1d)))) { _ = J.Set(J.Get(pl_161, N.pos, ref S[479]), N.x, ref S[480], (J.Xn(J.Get(self, N.pos, ref S[477]), ref S[478]) + ((dx_162 / d_164) * J.N(R_158))));
_ = J.Set(J.Get(pl_161, N.pos, ref S[484]), N.z, ref S[485], (J.Zn(J.Get(self, N.pos, ref S[482]), ref S[483]) + ((dz_163 / d_164) * J.N(R_158))));
_ = J.M(pl_161, N.hurt, ref S[486], J.Get(self, N.pos, ref S[487]), G_160);
}
return default(Val);
}
public static Val Guardian_36_tick(Val self, Val dt_165) { Val G_166 = J.Get(self, N.G, ref S[488]);
if (J.T(J.Get(self, N.dead, ref S[489]))) { _ = J.Set(J.Get(self, N.obj, ref S[491]), N.visible, ref S[492], false);
return (Val)(false);
}
_ = J.Set(self, N.t, ref S[494], J.Add(J.Get(self, N.t, ref S[493]), dt_165));
_ = J.Set(self, N.hitT, ref S[496], (J.Gn(self, N.hitT, ref S[495]) - J.N(dt_165)));
if (J.Eq(J.Get(self, N.state, ref S[497]), (Val)("sleep"))) { if (J.T(J.M(self, N.shouldWake, ref S[498]))) { _ = J.M(self, N.wake, ref S[499]);
} else { _ = J.M(self, N.sleepPose, ref S[500], dt_165);
return (Val)(false);
}
}
Val p_167 = J.Get(J.Get(G_166, N.player, ref S[501]), N.pos, ref S[502]);
if (((!J.Eq(J.Get(G_166, N.level, ref S[503]), J.Get(self, N.isle, ref S[504])) || (Lib.Hypot((J.Xn(p_167, ref S[511]) - J.Xn(J.Get(self, N.home, ref S[512]), ref S[513])), (J.Zn(p_167, ref S[514]) - J.Zn(J.Get(self, N.home, ref S[515]), ref S[516]))) > 48d)) || (J.Gn(J.Get(G_166, N.player, ref S[519]), N.hp, ref S[520]) <= 0d))) { _ = J.M(self, N.reset, ref S[521]);
return (Val)(false);
}
if ((J.Gn(self, N.shotT, ref S[523]) > 0.3d)) { _ = J.Set(self, N.shotT, ref S[526], (J.Gn(self, N.shotT, ref S[524]) - ((J.N(dt_165) * J.N(J.Get(self, N.anger, ref S[525]))) * 0.25d)));
}
_ = J.M(self, N.updateShots, ref S[527], dt_165);
return (Val)(true);
}
public static Val Guardian_36_sleepPose(Val self) { return default(Val);
}
public static Val Sentinel_37_ctor(Val self, Val G_168) { Val g_170 = default(Val);
_ = Guardian_36_ctor(self, G_168, "clock", "the Brass Sentinel", "clock", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[528], "heart11");
_ = J.Set(self, N.intro, ref S[529], "Its mainspring is on its back");
_ = J.Set(self, N.hint, ref S[530], "Its front is armoured. Get behind it and gust the big gear on its back.");
_ = J.Set(self, N.yaw, ref S[531], Math.PI);
_ = J.Set(self, N.stall, ref S[532], 0d);
_ = J.Set(self, N.wind, ref S[533], 0d);
_ = J.Set(self, N.shotT, ref S[534], 3d);
_ = J.Set(self, N.stompT, ref S[535], 2d);
_ = J.Set(self, N.walk, ref S[536], 0d);
_ = J.Set(self, N.home, ref S[537], M_world.P_148((Val)("clock"), 0d, 9d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[538]), N.copy, ref S[539], J.Get(self, N.home, ref S[540]));
Val brass_169 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 13146696d, 2759174d, true)));
g_170 = J.Get(self, N.obj, ref S[541]);
Val add_171(Val geo_173, Val mat_174, double x_175, double y_176, double z_177, Val p28_5) { Val par_178 = J.Def(p28_5) ? p28_5 : g_170;
Val m_179 = (Val)new Three.Mesh(geo_173, mat_174);
_ = J.M(J.Get(m_179, N.position, ref S[542]), N.set, ref S[543], x_175, y_176, z_177);
_ = J.Set(m_179, N.castShadow, ref S[544], true);
_ = J.M(par_178, N.add, ref S[545], m_179);
return m_179;
}
{ Val q_180 = J.M(M_beasts.BEASTS_24, N.sentinel, ref S[546], g_170);
_ = J.Set(self, N.legs, ref S[548], J.Get(q_180, N.legs, ref S[547]));
_ = J.Set(self, N.torso, ref S[550], J.Get(q_180, N.torso, ref S[549]));
_ = J.Set(self, N.eye, ref S[552], J.Get(q_180, N.eye, ref S[551]));
_ = J.Set(self, N.door, ref S[554], J.Get(q_180, N.door, ref S[553]));
}
_ = J.Set(self, N.core, ref S[555], add_171((Val)new Three.IcosahedronGeometry(0.6d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16765562d)), 0d, 4.4d, 0.95d, default(Val)));
_ = J.Set(J.Get(self, N.core, ref S[557]), N.visible, ref S[558], false);
_ = J.Set(self, N.gear, ref S[559], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.gear, ref S[560]), N.position, ref S[561]), N.set, ref S[562], 0d, 4.6d, (-1.35d));
_ = J.M(g_170, N.add, ref S[563], J.Get(self, N.gear, ref S[564]));
Val rim_172 = add_171((Val)new Three.CylinderGeometry(1.4d, 1.4d, 0.3d, 20d), brass_169, 0d, 0d, 0d, J.Get(self, N.gear, ref S[565]));
_ = J.Set(J.Get(rim_172, N.rotation, ref S[567]), N.x, ref S[568], (Math.PI / 2d));
{ double k_181 = 0d;
for (; (k_181 < 10d); k_181++) { { double a_182 = (((k_181 / 10d) * Math.PI) * 2d);
Val tth_183 = add_171((Val)new Three.BoxGeometry(0.4d, 0.4d, 0.3d), brass_169, (Lib.Cos(a_182) * 1.55d), (Lib.Sin(a_182) * 1.55d), 0d, J.Get(self, N.gear, ref S[569]));
_ = J.Set(J.Get(tth_183, N.rotation, ref S[571]), N.z, ref S[572], a_182);
} } }
_ = J.Set(self, N.gearGlow, ref S[573], M_fx.glowSprite_24((Val)(16767120d), 4d, 0.35d));
_ = J.M(J.Get(J.Get(self, N.gearGlow, ref S[574]), N.position, ref S[575]), N.copy, ref S[576], J.Get(J.Get(self, N.gear, ref S[577]), N.position, ref S[578]));
_ = J.M(g_170, N.add, ref S[579], J.Get(self, N.gearGlow, ref S[580]));
_ = J.M(self, N.sleepPose, ref S[581]);
return default(Val);
}
public static Val Sentinel_37_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[582]), N.copy, ref S[583], J.Get(self, N.home, ref S[584]));
_ = J.Set(self, N.yaw, ref S[585], Math.PI);
_ = J.Set(self, N.stall, ref S[586], 0d);
_ = J.Set(self, N.wind, ref S[587], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[588]), N.position, ref S[589]), N.copy, ref S[590], J.Get(self, N.pos, ref S[591]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[595]), N.rotation, ref S[596]), N.y, ref S[597], J.Get(self, N.yaw, ref S[594]));
_ = J.Set(J.Get(self, N.obj, ref S[600]), N.visible, ref S[601], !J.T(J.Get(self, N.dead, ref S[599])));
_ = J.Set(J.Get(self, N.core, ref S[603]), N.visible, ref S[604], false);
_ = J.Set(J.Get(self, N.door, ref S[606]), N.visible, ref S[607], true);
return default(Val);
}
public static Val Sentinel_37_get_open(Val self) { return (Val)(((J.N(J.Get(self, N.stall, ref S[609])) > 0d) && (J.N(J.Get(self, N.wind, ref S[611])) <= 0d)));
}
public static Val Sentinel_37_close(Val self) { _ = J.Set(self, N.stall, ref S[613], Lib.Min(J.N(J.Get(self, N.stall, ref S[612])), 0.3d));
return default(Val);
}
public static Val Sentinel_37_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[614], (J.Xn(J.Get(self, N.pos, ref S[615]), ref S[616]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[617])) * 0.6d)), (J.Yn(J.Get(self, N.pos, ref S[618]), ref S[619]) + 4.4d), (J.Zn(J.Get(self, N.pos, ref S[620]), ref S[621]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[622])) * 0.6d)));
}
public static Val Sentinel_37_update(Val self, Val dt_184) { if (!J.T(J.M(self, N.tick, ref S[623], dt_184))) { return default(Val);
}
Val G_185 = J.Get(self, N.G, ref S[624]);
Val pl_186 = J.Get(G_185, N.player, ref S[625]);
Val p_187 = J.Get(self, N.pos, ref S[626]);
double dx_188 = (J.Xn(J.Get(pl_186, N.pos, ref S[627]), ref S[628]) - J.Xn(p_187, ref S[629]));
double dz_189 = (J.Zn(J.Get(pl_186, N.pos, ref S[630]), ref S[631]) - J.Zn(p_187, ref S[632]));
double d_190 = Lib.Hypot(dx_188, dz_189);
if ((J.N(J.Get(self, N.wind, ref S[634])) > 0d)) { _ = J.Set(self, N.wind, ref S[636], (J.N(J.Get(self, N.wind, ref S[635])) - J.N(dt_184)));
_ = J.Set(J.Tmp(out Val t37, J.Get(J.Get(self, N.gear, ref S[637]), N.rotation, ref S[638])), N.z, ref S[640], (J.Zn(t37, ref S[639]) + (J.N(dt_184) * 30d)));
if ((J.N(J.Get(self, N.wind, ref S[642])) <= 0d)) { _ = J.Set(self, N.stall, ref S[643], 6d);
_ = J.Set(self, N.took, ref S[644], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(G_185, N.ui, ref S[645]), N.banner, ref S[646], "it stalls", "Now!", "Its chest is open");
}
} else if ((J.N(J.Get(self, N.stall, ref S[648])) > 0d)) { _ = J.Set(self, N.stall, ref S[650], (J.N(J.Get(self, N.stall, ref S[649])) - J.N(dt_184)));
if ((J.N(J.Get(self, N.stall, ref S[652])) <= 0d)) { _ = J.M(self, N.ringOut, ref S[653], p_187, 16760944d, 9d);
_ = J.Set(self, N.shotT, ref S[654], 1.5d);
}
} else { double want_191 = Lib.Atan2(dx_188, dz_189);
double da_192 = (want_191 - J.Gn(self, N.yaw, ref S[655]));
_ = (da_192 = Lib.Atan2(Lib.Sin(da_192), Lib.Cos(da_192)));
_ = J.Set(self, N.yaw, ref S[657], (J.Gn(self, N.yaw, ref S[656]) + (Lib.Sign(da_192) * Lib.Min(Math.Abs(da_192), (1.1d * J.N(dt_184))))));
if ((d_190 > 4.5d)) { double sp_194 = (2.2d * J.N(dt_184));
_ = J.Set(p_187, N.x, ref S[660], (J.Xn(p_187, ref S[658]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[659])) * sp_194)));
_ = J.Set(p_187, N.z, ref S[663], (J.Zn(p_187, ref S[661]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[662])) * sp_194)));
_ = J.Set(self, N.walk, ref S[665], J.Add(J.Get(self, N.walk, ref S[664]), (Val)((J.N(dt_184) * 4d))));
}
double hp_193 = Lib.Hypot((J.Xn(p_187, ref S[666]) - J.Xn(J.Get(self, N.home, ref S[667]), ref S[668])), (J.Zn(p_187, ref S[669]) - J.Zn(J.Get(self, N.home, ref S[670]), ref S[671])));
if ((hp_193 > 18d)) { _ = J.Set(p_187, N.x, ref S[677], (J.Xn(J.Get(self, N.home, ref S[672]), ref S[673]) + (((J.Xn(p_187, ref S[674]) - J.Xn(J.Get(self, N.home, ref S[675]), ref S[676])) * 18d) / hp_193)));
_ = J.Set(p_187, N.z, ref S[683], (J.Zn(J.Get(self, N.home, ref S[678]), ref S[679]) + (((J.Zn(p_187, ref S[680]) - J.Zn(J.Get(self, N.home, ref S[681]), ref S[682])) * 18d) / hp_193)));
}
_ = J.Set(p_187, N.y, ref S[687], M_world.groundAt_145(J.Xn(p_187, ref S[684]), J.Zn(p_187, ref S[685]), (J.Yn(p_187, ref S[686]) + 3d)));
if (((J.Set(self, N.stompT, ref S[691], (J.Gn(self, N.stompT, ref S[690]) - J.N(dt_184))) <= 0d) && (d_190 < 7d))) { _ = J.Set(self, N.stompT, ref S[692], 3.2d);
_ = J.M(self, N.ringOut, ref S[693], p_187, 16760944d, 9d);
}
if (((J.Set(self, N.shotT, ref S[697], (J.Gn(self, N.shotT, ref S[696]) - J.N(dt_184))) <= 0d) && (d_190 > 6d))) { _ = J.Set(self, N.shotT, ref S[698], 2.6d);
Val from_195 = J.M(J.M(J.M(self, N.hitSphere, ref S[699]), N.clone, ref S[700]), N.setY, ref S[701], (J.Yn(p_187, ref S[702]) + 6.4d));
_ = J.M(self, N.shoot, ref S[703], from_195, J.M(v3_30, N.set, ref S[704], (J.Xn(J.Get(pl_186, N.pos, ref S[705]), ref S[706]) + (J.Xn(J.Get(pl_186, N.vel, ref S[707]), ref S[708]) * 0.4d)), (J.Yn(J.Get(pl_186, N.pos, ref S[709]), ref S[710]) + 1d), (J.Zn(J.Get(pl_186, N.pos, ref S[711]), ref S[712]) + (J.Zn(J.Get(pl_186, N.vel, ref S[713]), ref S[714]) * 0.4d))), 13d, 16760944d);
}
}

_ = J.M(J.Get(self, N.legs, ref S[715]), N.forEach, ref S[716], J.F2((_34, l_196, i_197) => { _ = J.Set(J.Get(l_196, N.rotation, ref S[723]), N.x, ref S[724], ((Lib.Sin(J.N(J.Add(J.Get(self, N.walk, ref S[718]), (Val)((J.N(i_197) * Math.PI))))) * 0.4d) * (((J.N(J.Get(self, N.stall, ref S[720])) > 0d) || (J.N(J.Get(self, N.wind, ref S[722])) > 0d)) ? 0d : 1d)));
return default(Val);
}));
_ = J.Set(J.Get(self, N.core, ref S[727]), N.visible, ref S[728], J.Get(self, N.open, ref S[726]));
_ = J.Set(J.Get(self, N.door, ref S[731]), N.visible, ref S[732], !J.T(J.Get(self, N.open, ref S[730])));
_ = J.Set(J.Tmp(out Val t41, J.Get(J.Get(self, N.core, ref S[733]), N.rotation, ref S[734])), N.y, ref S[736], (J.Yn(t41, ref S[735]) + (J.N(dt_184) * 3d)));
_ = J.Set(J.Get(J.Get(self, N.gearGlow, ref S[741]), N.material, ref S[742]), N.opacity, ref S[743], (J.T(J.Get(self, N.open, ref S[739])) ? 0d : (0.25d + (0.15d * Lib.Sin((J.N(J.Get(self, N.t, ref S[740])) * 4d))))));
_ = J.M(J.Get(J.Get(J.Get(self, N.torso, ref S[744]), N.material, ref S[745]), N.emissive, ref S[746]), N.setHex, ref S[747], ((J.Gn(self, N.hitT, ref S[749]) > 0d) ? 9071136d : 2759174d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[750]), N.position, ref S[751]), N.copy, ref S[752], p_187);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[756]), N.rotation, ref S[757]), N.y, ref S[758], J.Get(self, N.yaw, ref S[755]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[764]), N.rotation, ref S[765]), N.z, ref S[766], ((J.N(J.Get(self, N.wind, ref S[762])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[763])) * 40d)) * 0.04d) : 0d));
_ = J.M(self, N.touch, ref S[767], 2d, 7d);
return default(Val);
}
public static Val Sentinel_37_gust(Val self, Val pl_198, Val f_199) { if (((!J.T(J.Get(self, N.awake, ref S[768])) || (J.N(J.Get(self, N.wind, ref S[770])) > 0d)) || (J.N(J.Get(self, N.stall, ref S[772])) > 0d))) { return default(Val);
}
Val p_200 = J.Get(self, N.pos, ref S[773]);
double dx_201 = (J.Xn(J.Get(pl_198, N.pos, ref S[774]), ref S[775]) - J.Xn(p_200, ref S[776]));
double dz_202 = (J.Zn(J.Get(pl_198, N.pos, ref S[777]), ref S[778]) - J.Zn(p_200, ref S[779]));
double d_203 = (J.T(out double t45, Lib.Hypot(dx_201, dz_202)) ? t45 : 1d);
if (((d_203 > 13d) || (((((-dx_201) * J.Xn(f_199, ref S[782])) - (dz_202 * J.Zn(f_199, ref S[783]))) / d_203) < 0.4d))) { return default(Val);
}
bool behind_204 = ((((dx_201 * Lib.Sin(J.Gn(self, N.yaw, ref S[786]))) + (dz_202 * Lib.Cos(J.Gn(self, N.yaw, ref S[787])))) / d_203) < (-0.25d));
if (behind_204) { _ = J.Set(self, N.wind, ref S[788], 1.6d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(self, N.gear, ref S[789]), N.getWorldPosition, ref S[790], v3_30), J.O(L0, 30d, 16767120d, 6d, 0.6d, 0.45d));
} else { _ = J.M(self, N.clang, ref S[791], J.M(self, N.hitSphere, ref S[792]));
}
return default(Val);
}
public static Val Sentinel_37_fireAt(Val self, Val pos_205) { if (!J.T(J.Get(self, N.awake, ref S[793]))) { return (Val)(false);
}
if ((J.N(J.M(pos_205, N.distanceTo, ref S[796], J.M(self, N.hitSphere, ref S[797]))) > 2.4d)) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[798]))) { _ = J.M(self, N.hurt, ref S[799], 1d, pos_205);
} else { _ = J.M(self, N.clang, ref S[800], pos_205);
}
return (Val)(true);
}
public static Val Sentinel_37_targets(Val self, Val consider_206, Val wantFire_207) { if (((J.T(J.Get(self, N.awake, ref S[801])) && J.T(J.Get(self, N.open, ref S[802]))) && J.T(wantFire_207))) { _ = J.C(consider_206, J.M(J.M(self, N.hitSphere, ref S[803]), N.clone, ref S[804]), 0.5d);
}
return default(Val);
}
public static Val Warden_38_ctor(Val self, Val G_208) { _ = Guardian_36_ctor(self, G_208, "rime", "the Rimewarden", "rime", 8d, 4d);
_ = J.Set(self, N.fans, ref S[805], true);
_ = J.Set(self, N.heartKey, ref S[806], "heart10");
_ = J.Set(self, N.intro, ref S[807], "Fire melts its armour");
_ = J.Set(self, N.hint, ref S[808], "Ice turns your fire away. Light a bowl and lure the warden close to it: the fire melts its armour.");
_ = J.Set(self, N.melt, ref S[809], 0d);
_ = J.Set(self, N.shotT, ref S[810], 3d);
_ = J.Set(self, N.walk, ref S[811], 0d);
_ = J.Set(self, N.home, ref S[812], M_world.P_148((Val)("rime"), 0d, 4d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[813]), N.copy, ref S[814], J.Get(self, N.home, ref S[815]));
_ = J.Set(self, N.iceMat, ref S[816], M_beasts.skin_7(J.O(L8, 3d, 1454154d, true, 0.92d)));
{ Val q_209 = J.M(M_beasts.BEASTS_24, N.warden, ref S[817], J.Get(self, N.obj, ref S[818]), J.Get(self, N.iceMat, ref S[819]));
_ = J.Set(self, N.inner, ref S[821], J.Get(q_209, N.inner, ref S[820]));
_ = J.Set(self, N.shell, ref S[823], J.Get(q_209, N.shell, ref S[822]));
_ = J.Set(self, N.eyes, ref S[825], J.Get(q_209, N.eyes, ref S[824]));
}
_ = J.Set(self, N.bowls, ref S[841], J.M(J.A(J.A(10d, 4d), J.A((-10d), 4d), J.A(0d, 14d), J.A(0d, (-8d))), N.map, ref S[826], J.F2((_39, p39_0, i_212) => { Val lx_210 = J.At(p39_0, 0d);
Val lz_211 = J.At(p39_0, 1d);
Val q_213 = M_world.P_148((Val)("rime"), J.N(lx_210), J.N(lz_211), 0d);
Val b_214 = J.New((Val)M_entities.Brazier_59, ("ward" + J.S(i_212)), q_213, J.Get(G_208, N.scene, ref S[827]));
_ = J.M(J.Get(J.Get(b_214, N.obj, ref S[828]), N.scale, ref S[829]), N.setScalar, ref S[830], 1.2d);
_ = J.Set(J.Get(b_214, N.top, ref S[833]), N.y, ref S[834], (J.Yn(q_213, ref S[832]) + 3.1d));
_ = lvl_35(J.Get(b_214, N.obj, ref S[835]), (Val)("rime"));
_ = J.Set(b_214, N.isle, ref S[836], "rime");
_ = J.Set(b_214, N.life, ref S[837], 0d);
_ = J.Set(J.Get(b_214, N.obj, ref S[839]), N.visible, ref S[840], false);
return b_214;
})));
_ = J.M(self, N.sleepPose, ref S[842]);
return default(Val);
}
public static Val Warden_38_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[843]), N.copy, ref S[844], J.Get(self, N.home, ref S[845]));
_ = J.Set(self, N.melt, ref S[846], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[847]), N.position, ref S[848]), N.copy, ref S[849], J.Get(self, N.pos, ref S[850]));
_ = J.Set(J.Get(self, N.obj, ref S[853]), N.visible, ref S[854], !J.T(J.Get(self, N.dead, ref S[852])));
_ = J.Set(J.Get(self, N.shell, ref S[856]), N.visible, ref S[857], true);
{ Arr t50 = J.It(J.Get(self, N.bowls, ref S[858])); for (int it50 = 0; it50 < t50.n; it50++) { Val b_215 = t50.a[it50];
{ _ = J.M(b_215, N.snuff, ref S[859]);
_ = J.Set(J.Get(b_215, N.obj, ref S[862]), N.visible, ref S[863], J.Get(self, N.awake, ref S[861]));
} } }
return default(Val);
}
public static Val Warden_38_wake(Val self) { _ = Guardian_36_wake(self);
{ Arr t52 = J.It(J.Get(self, N.bowls, ref S[864])); for (int it52 = 0; it52 < t52.n; it52++) { Val b_216 = t52.a[it52];
{ _ = J.Set(J.Get(b_216, N.obj, ref S[866]), N.visible, ref S[867], true);
} } }
return default(Val);
}
public static Val Warden_38_defeat(Val self) { _ = Guardian_36_defeat(self);
{ Arr t54 = J.It(J.Get(self, N.bowls, ref S[868])); for (int it54 = 0; it54 < t54.n; it54++) { Val b_217 = t54.a[it54];
{ _ = J.M(b_217, N.snuff, ref S[869]);
_ = J.Set(J.Get(b_217, N.obj, ref S[871]), N.visible, ref S[872], false);
} } }
return default(Val);
}
public static Val Warden_38_get_open(Val self) { return (Val)((J.N(J.Get(self, N.melt, ref S[874])) > 0d));
}
public static Val Warden_38_close(Val self) { _ = J.Set(self, N.melt, ref S[876], Lib.Min(J.N(J.Get(self, N.melt, ref S[875])), 0.3d));
return default(Val);
}
public static Val Warden_38_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[877], J.X(J.Get(self, N.pos, ref S[878]), ref S[879]), (J.Yn(J.Get(self, N.pos, ref S[880]), ref S[881]) + 3.4d), J.Z(J.Get(self, N.pos, ref S[882]), ref S[883]));
}
public static Val Warden_38_update(Val self, Val dt_218) { { Arr t56 = J.It(J.Get(self, N.bowls, ref S[884])); for (int it56 = 0; it56 < t56.n; it56++) { Val b_225 = t56.a[it56];
{ _ = J.M(b_225, N.update, ref S[885], dt_218, J.Get(self, N.G, ref S[886]));
if ((J.T(J.Get(b_225, N.lit, ref S[887])) && (J.Set(b_225, N.life, ref S[891], (J.Gn(b_225, N.life, ref S[890]) - J.N(dt_218))) <= 0d))) { _ = J.M(b_225, N.snuff, ref S[892]);
}
} } }
if (!J.T(J.M(self, N.tick, ref S[893], dt_218))) { return default(Val);
}
Val G_219 = J.Get(self, N.G, ref S[894]);
Val pl_220 = J.Get(G_219, N.player, ref S[895]);
Val p_221 = J.Get(self, N.pos, ref S[896]);
double dx_222 = (J.Xn(J.Get(pl_220, N.pos, ref S[897]), ref S[898]) - J.Xn(p_221, ref S[899]));
double dz_223 = (J.Zn(J.Get(pl_220, N.pos, ref S[900]), ref S[901]) - J.Zn(p_221, ref S[902]));
double d_224 = Lib.Hypot(dx_222, dz_223);
if ((J.N(J.Get(self, N.melt, ref S[904])) > 0d)) { _ = J.Set(self, N.melt, ref S[906], (J.N(J.Get(self, N.melt, ref S[905])) - J.N(dt_218)));
if ((J.N(J.Get(self, N.melt, ref S[908])) <= 0d)) { _ = J.Set(J.Get(self, N.shell, ref S[910]), N.visible, ref S[911], true);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[912]), J.O(L0, 30d, 14677759d, 6d, 0.6d, 0.5d));
_ = J.Set(self, N.shotT, ref S[913], 1.2d);
}
} else { if ((d_224 > 2.6d)) { double sp_227 = (2.4d * J.N(dt_218));
_ = J.Set(p_221, N.x, ref S[915], (J.Xn(p_221, ref S[914]) + ((dx_222 / d_224) * sp_227)));
_ = J.Set(p_221, N.z, ref S[917], (J.Zn(p_221, ref S[916]) + ((dz_223 / d_224) * sp_227)));
_ = J.Set(self, N.walk, ref S[919], J.Add(J.Get(self, N.walk, ref S[918]), (Val)((J.N(dt_218) * 4d))));
}
double hp_226 = Lib.Hypot((J.Xn(p_221, ref S[920]) - J.Xn(J.Get(self, N.home, ref S[921]), ref S[922])), (J.Zn(p_221, ref S[923]) - J.Zn(J.Get(self, N.home, ref S[924]), ref S[925])));
if ((hp_226 > 20d)) { _ = J.Set(p_221, N.x, ref S[931], (J.Xn(J.Get(self, N.home, ref S[926]), ref S[927]) + (((J.Xn(p_221, ref S[928]) - J.Xn(J.Get(self, N.home, ref S[929]), ref S[930])) * 20d) / hp_226)));
_ = J.Set(p_221, N.z, ref S[937], (J.Zn(J.Get(self, N.home, ref S[932]), ref S[933]) + (((J.Zn(p_221, ref S[934]) - J.Zn(J.Get(self, N.home, ref S[935]), ref S[936])) * 20d) / hp_226)));
}
{ Arr t58 = J.It(J.Get(self, N.bowls, ref S[938])); for (int it58 = 0; it58 < t58.n; it58++) { Val b_228 = t58.a[it58];
{ if ((J.T(J.Get(b_228, N.lit, ref S[939])) && (Lib.Hypot((J.Xn(J.Get(b_228, N.pos, ref S[946]), ref S[947]) - J.Xn(p_221, ref S[948])), (J.Zn(J.Get(b_228, N.pos, ref S[949]), ref S[950]) - J.Zn(p_221, ref S[951]))) < 4.2d))) { _ = J.Set(self, N.melt, ref S[952], 6d);
_ = J.Set(self, N.took, ref S[953], 0d);
_ = J.Set(J.Get(self, N.shell, ref S[955]), N.visible, ref S[956], false);
_ = J.M(b_228, N.snuff, ref S[957]);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[958]), J.O(L1, 50d, 13626111d, 8d, 1d, 0.6d, 3d));
_ = J.M(J.Get(G_219, N.ui, ref S[959]), N.banner, ref S[960], "the ice melts", "Now!", "Its armour is gone");
break;
}
} } }
if (((J.Set(self, N.shotT, ref S[964], (J.Gn(self, N.shotT, ref S[963]) - J.N(dt_218))) <= 0d) && (d_224 > 4d))) { _ = J.Set(self, N.shotT, ref S[965], 3.2d);
Val from_229 = J.M(J.M(v3_30, N.set, ref S[966], J.X(p_221, ref S[967]), (J.Yn(p_221, ref S[968]) + 5.5d), J.Z(p_221, ref S[969])), N.clone, ref S[970]);
{ Arr t60 = (kept133 ??= J.It(J.A((-1d), 0d, 1d))); for (int it60 = 0; it60 < t60.n; it60++) { Val k_230 = t60.a[it60];
{ Val side_231 = J.M((Val)new Three.Vector3(((-dz_223) / d_224), 0d, (dx_222 / d_224)), N.multiplyScalar, ref S[971], (J.N(k_230) * 2.2d));
_ = J.M(self, N.shoot, ref S[972], from_229, J.M(J.M(v3b_31, N.set, ref S[973], (J.Xn(J.Get(pl_220, N.pos, ref S[974]), ref S[975]) + J.Xn(side_231, ref S[976])), (J.Yn(J.Get(pl_220, N.pos, ref S[977]), ref S[978]) + 1d), (J.Zn(J.Get(pl_220, N.pos, ref S[979]), ref S[980]) + J.Zn(side_231, ref S[981]))), N.clone, ref S[982]), 11d, 12576511d);
} } }
}
}
_ = J.Set(p_221, N.y, ref S[986], M_world.groundAt_145(J.Xn(p_221, ref S[983]), J.Zn(p_221, ref S[984]), (J.Yn(p_221, ref S[985]) + 3d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[987]), N.position, ref S[988]), N.copy, ref S[989], p_221);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[992]), N.rotation, ref S[993]), N.y, ref S[994], Lib.Atan2(dx_222, dz_223));
_ = J.Set(J.Tmp(out Val t62, J.Get(J.Get(self, N.obj, ref S[995]), N.position, ref S[996])), N.y, ref S[999], (J.Yn(t62, ref S[997]) + (Math.Abs(Lib.Sin(J.N(J.Get(self, N.walk, ref S[998])))) * 0.15d)));
if (J.NN(out Val t63, J.Get(J.Get(J.Get(self, N.inner, ref S[1000]), N.material, ref S[1001]), N.emissive, ref S[1002]))) { _ = J.M(t63, N.setHex, ref S[1003], ((J.Gn(self, N.hitT, ref S[1005]) > 0d) ? 6965792d : (J.T(J.Get(self, N.open, ref S[1006])) ? 4200456d : 0d))); }
_ = J.M(self, N.touch, ref S[1007], 2d, 6d);
return default(Val);
}
public static Val Warden_38_fireAt(Val self, Val pos_232) { if (!J.T(J.Get(self, N.awake, ref S[1008]))) { return (Val)(false);
}
bool hit_233 = false;
{ Arr t64 = J.It(J.Get(self, N.bowls, ref S[1009])); for (int it64 = 0; it64 < t64.n; it64++) { Val b_234 = t64.a[it64];
{ if ((!J.T(J.Get(b_234, N.lit, ref S[1010])) && (J.N(J.M(J.Get(b_234, N.top, ref S[1013]), N.distanceTo, ref S[1014], pos_232)) < 1.7d))) { _ = J.M(b_234, N.light, ref S[1015], J.Get(self, N.G, ref S[1016]), true);
_ = J.Set(b_234, N.life, ref S[1017], 20d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(b_234, N.top, ref S[1018]), J.O(L1, 40d, 16756832d, 7d, 1d, 0.5d, 3d));
_ = (hit_233 = true);
}
} } }
if ((J.N(J.M(pos_232, N.distanceTo, ref S[1021], J.M(self, N.hitSphere, ref S[1022]))) < 2.4d)) { if (J.T(J.Get(self, N.open, ref S[1023]))) { _ = J.M(self, N.hurt, ref S[1024], 1d, pos_232);
} else { _ = J.M(self, N.clang, ref S[1025], pos_232);
}
_ = (hit_233 = true);
}
return (Val)(hit_233);
}
public static Val Warden_38_waterAt(Val self, Val pos_235, Val r_236) { if (!J.T(J.Get(self, N.awake, ref S[1026]))) { return (Val)(false);
}
bool hit_237 = false;
{ Arr t65 = J.It(J.Get(self, N.bowls, ref S[1027])); for (int it65 = 0; it65 < t65.n; it65++) { Val b_238 = t65.a[it65];
{ if ((J.T(J.Get(b_238, N.lit, ref S[1028])) && (J.N(J.M(J.Get(b_238, N.top, ref S[1031]), N.distanceTo, ref S[1032], pos_235)) < J.N(J.Add(r_236, (Val)(1d)))))) { _ = J.M(b_238, N.snuff, ref S[1033]);
_ = (hit_237 = true);
}
} } }
return (Val)(hit_237);
}
public static Val Warden_38_solidHit(Val self, Val pos_239) { return (J.T(out Val t66, J.Get(self, N.awake, ref S[1034])) ? (Val)((J.N(J.M(pos_239, N.distanceTo, ref S[1037], J.M(self, N.hitSphere, ref S[1038]))) < 2.4d)) : t66);
}
public static Val Warden_38_targets(Val self, Val consider_240, Val wantFire_241) { if ((!J.T(J.Get(self, N.awake, ref S[1039])) || !J.T(wantFire_241))) { return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[1040]))) { _ = J.C(consider_240, J.M(J.M(self, N.hitSphere, ref S[1041]), N.clone, ref S[1042]), 0.5d);
} else { { Arr t67 = J.It(J.Get(self, N.bowls, ref S[1043])); for (int it67 = 0; it67 < t67.n; it67++) { Val b_242 = t67.a[it67];
{ if (!J.T(J.Get(b_242, N.lit, ref S[1044]))) { _ = J.C(consider_240, J.Get(b_242, N.top, ref S[1045]), 0.2d);
}
} } }
}
return default(Val);
}
public static Val Warden_38_get_lamps(Val self) { return J.Get(self, N.bowls, ref S[1046]);
}
public static Val Leviathan_41_ctor(Val self, Val G_243) { Val I_244 = default(Val);
_ = Guardian_36_ctor(self, G_243, "tide", "the Leviathan", "tide", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1047], "heart12");
_ = J.Set(self, N.intro, ref S[1048], "Stranded at low tide");
_ = J.Set(self, N.hint, ref S[1049], "Its hide is too wet to burn. Gust it dry first, then fire.");
I_244 = J.M(M_world.ISLANDS_128, N.find, ref S[1050], J.F1((_53, i_246) => (Val)(J.Eq(J.Get(i_246, N.id, ref S[1051]), (Val)("tide")))));
_ = J.Set(self, N.c, ref S[1055], (Val)new Three.Vector3(J.Get(I_244, N.cx, ref S[1052]), J.Get(I_244, N.cy, ref S[1053]), J.Get(I_244, N.cz, ref S[1054])));
_ = J.Set(self, N.ang, ref S[1056], 0d);
_ = J.Set(self, N.dry, ref S[1057], 0d);
_ = J.Set(self, N.mode, ref S[1058], "swim");
_ = J.Set(self, N.shotT, ref S[1059], 2.5d);
_ = J.Set(self, N.beach, ref S[1060], Val.Null);
_ = J.Set(self, N.beaches, ref S[1064], J.M(J.A(0.5d, 2.7d, 4.3d), N.map, ref S[1061], J.F1((_54, a_247) => J.O(L9, a_247, (Val)new Three.Vector3((J.Gn(I_244, N.cx, ref S[1062]) + (Lib.Cos(J.N(a_247)) * 15.5d)), 0d, J.Add(J.Get(I_244, N.cz, ref S[1063]), (Val)((Lib.Sin(J.N(a_247)) * 15.5d))))))));
Val hide_245 = J.Set(self, N.hide, ref S[1065], M_beasts.skin_7(J.O(L10, SEA_HIDE_40, 532522d)));
_ = J.Set(self, N.segs, ref S[1066], J.A());
{ double k_248 = 0d;
for (; (k_248 < SEGS_39); k_248++) { { Val m_249 = lvl_35(J.M(M_beasts.BEASTS_24, N.leviathan, ref S[1067], hide_245, k_248, SEGS_39, ((k_248 == 0d) ? 1.5d : (1.35d - (k_248 * 0.1d)))), (Val)("tide"));
_ = J.M(J.Get(G_243, N.scene, ref S[1068]), N.add, ref S[1069], m_249);
_ = J.M(J.Get(self, N.segs, ref S[1070]), N.push, ref S[1071], m_249);
} } }
_ = J.Set(self, N.steam, ref S[1072], 0d);
_ = J.M(self, N.sleepPose, ref S[1073]);
return default(Val);
}
public static Val Leviathan_41_get_pos2(Val self) { return J.Get(J.At(J.Get(self, N.segs, ref S[1074]), 0d), N.position, ref S[1075]);
}
public static Val Leviathan_41_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[1076], "swim");
_ = J.Set(self, N.dry, ref S[1077], 0d);
_ = J.Set(self, N.beach, ref S[1078], Val.Null);
{ Arr t68 = J.It(J.Get(self, N.segs, ref S[1079])); for (int it68 = 0; it68 < t68.n; it68++) { Val m_250 = t68.a[it68];
{ _ = J.Set(m_250, N.visible, ref S[1082], (J.T(out Val t69, (Val)(!J.T(J.Get(self, N.dead, ref S[1080])))) ? J.Get(self, N.awake, ref S[1081]) : t69));
} } }
return default(Val);
}
public static Val Leviathan_41_wake(Val self) { _ = Guardian_36_wake(self);
{ Arr t70 = J.It(J.Get(self, N.segs, ref S[1083])); for (int it70 = 0; it70 < t70.n; it70++) { Val m_251 = t70.a[it70];
{ _ = J.Set(m_251, N.visible, ref S[1084], true);
} } }
_ = J.Set(self, N.mode, ref S[1088], (J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[1085]), N.tide, ref S[1086]), N.phase, ref S[1087]), (Val)("low")) ? "swim" : "swim"));
return default(Val);
}
public static Val Leviathan_41_defeat(Val self) { _ = Guardian_36_defeat(self);
{ Arr t71 = J.It(J.Get(self, N.segs, ref S[1089])); for (int it71 = 0; it71 < t71.n; it71++) { Val m_252 = t71.a[it71];
{ _ = J.Set(m_252, N.visible, ref S[1090], false);
} } }
return default(Val);
}
public static Val Leviathan_41_get_open(Val self) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[1091]), (Val)("stranded")) && (J.N(J.Get(self, N.dry, ref S[1093])) > 0d)));
}
public static Val Leviathan_41_close(Val self) { _ = J.Set(self, N.dry, ref S[1095], Lib.Min(J.N(J.Get(self, N.dry, ref S[1094])), 0.2d));
return default(Val);
}
public static Val Leviathan_41_hitSphere(Val self) { return J.Get(J.At(J.Get(self, N.segs, ref S[1096]), 0d), N.position, ref S[1097]);
}
public static Val Leviathan_41_update(Val self, Val dt_253) { if (!J.T(J.M(self, N.tick, ref S[1098], dt_253))) { if (J.T(J.Get(self, N.dead, ref S[1099]))) { { Arr t73 = J.It(J.Get(self, N.segs, ref S[1100])); for (int it73 = 0; it73 < t73.n; it73++) { Val m_259 = t73.a[it73];
{ _ = J.Set(m_259, N.visible, ref S[1101], false);
} } }
}
return default(Val);
}
Val G_254 = J.Get(self, N.G, ref S[1102]);
Val T_255 = J.Get(G_254, N.tide, ref S[1103]);
Val pl_256 = J.Get(G_254, N.player, ref S[1104]);
Val sy_257 = J.Get(T_255, N.seaY, ref S[1105]);
Val c_258 = J.Get(self, N.c, ref S[1106]);
if (J.Eq(J.Get(self, N.mode, ref S[1107]), (Val)("swim"))) { if (J.Eq(J.Get(T_255, N.phase, ref S[1108]), (Val)("low"))) { double pa_260 = default(double);
pa_260 = Lib.Atan2((J.Zn(J.Get(pl_256, N.pos, ref S[1109]), ref S[1110]) - J.Zn(c_258, ref S[1111])), (J.Xn(J.Get(pl_256, N.pos, ref S[1112]), ref S[1113]) - J.Xn(c_258, ref S[1114])));
_ = J.Set(self, N.beach, ref S[1125], J.M(J.Get(self, N.beaches, ref S[1115]), N.reduce, ref S[1116], J.F2((_63, a_261, b_262) => ((Math.Abs(Lib.Atan2(Lib.Sin((J.N(J.Get(b_262, N.a, ref S[1121])) - pa_260)), Lib.Cos((J.N(J.Get(b_262, N.a, ref S[1122])) - pa_260)))) < Math.Abs(Lib.Atan2(Lib.Sin((J.N(J.Get(a_261, N.a, ref S[1123])) - pa_260)), Lib.Cos((J.N(J.Get(a_261, N.a, ref S[1124])) - pa_260))))) ? b_262 : a_261))));
_ = J.Set(self, N.mode, ref S[1126], "stranded");
_ = J.Set(self, N.took, ref S[1127], 0d);
_ = J.Set(self, N.dry, ref S[1128], 0d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.M(J.Get(G_254, N.ui, ref S[1129]), N.banner, ref S[1130], "the tide goes out", "It is stranded", "Gust it dry, then fire");
} else { _ = J.Set(self, N.ang, ref S[1132], (J.Gn(self, N.ang, ref S[1131]) + (J.N(dt_253) * 0.32d)));
double rr_263 = 22.5d;
{ double k_265 = 0d;
for (; (k_265 < SEGS_39); k_265++) { { double a_266 = (J.Gn(self, N.ang, ref S[1133]) - (k_265 * 0.09d));
Val m_267 = J.At(J.Get(self, N.segs, ref S[1134]), k_265);
_ = J.M(J.Get(m_267, N.position, ref S[1135]), N.set, ref S[1136], (J.Xn(c_258, ref S[1137]) + (Lib.Cos(a_266) * rr_263)), ((J.N(sy_257) - 0.2d) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[1138])) * 2d) + (k_265 * 0.7d))) * 0.35d)), (J.Zn(c_258, ref S[1139]) + (Lib.Sin(a_266) * rr_263)));
_ = J.Set(J.Get(m_267, N.rotation, ref S[1141]), N.y, ref S[1142], (-a_266));
} } }
Val h_264 = J.At(J.Get(self, N.segs, ref S[1143]), 0d);
if ((J.Set(self, N.shotT, ref S[1147], (J.Gn(self, N.shotT, ref S[1146]) - J.N(dt_253))) < 0.8d)) { _ = J.Set(J.Tmp(out Val t75, J.Get(h_264, N.position, ref S[1148])), N.y, ref S[1151], (J.Yn(t75, ref S[1149]) + ((0.8d - Lib.Max(0d, J.Gn(self, N.shotT, ref S[1150]))) * 3d)));
}
if ((J.Gn(self, N.shotT, ref S[1153]) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1154], 3d);
_ = J.M(self, N.shoot, ref S[1155], J.M(J.Get(h_264, N.position, ref S[1156]), N.clone, ref S[1157]), J.M(v3_30, N.set, ref S[1158], J.X(J.Get(pl_256, N.pos, ref S[1159]), ref S[1160]), (J.Yn(J.Get(pl_256, N.pos, ref S[1161]), ref S[1162]) + 0.8d), J.Z(J.Get(pl_256, N.pos, ref S[1163]), ref S[1164])), 14d, 9427199d, 0.6d);
}
}
}
if (J.Eq(J.Get(self, N.mode, ref S[1165]), (Val)("stranded"))) { Val B_268 = J.Get(self, N.beach, ref S[1166]);
double ux_269 = Lib.Cos(J.N(J.Get(B_268, N.a, ref S[1167])));
double uz_270 = Lib.Sin(J.N(J.Get(B_268, N.a, ref S[1168])));
{ double k_272 = 0d;
for (; (k_272 < SEGS_39); k_272++) { { double r_273 = (15.5d + (k_272 * 2.1d));
double x_274 = ((J.Xn(c_258, ref S[1169]) + (ux_269 * r_273)) + ((Lib.Sin(((J.N(J.Get(self, N.t, ref S[1170])) * 3d) + k_272)) * 0.25d) * (J.T(k_272) ? 1d : 2d)));
double z_275 = (J.Zn(c_258, ref S[1171]) + (uz_270 * r_273));
Val m_276 = J.At(J.Get(self, N.segs, ref S[1172]), k_272);
_ = J.M(J.Get(m_276, N.position, ref S[1173]), N.set, ref S[1174], x_274, (Lib.Max(M_world.groundAt_145(x_274, z_275, (J.Yn(c_258, ref S[1175]) + 10d)), (J.N(sy_257) - 0.6d)) + 0.9d), z_275);
_ = J.Set(J.Get(m_276, N.rotation, ref S[1177]), N.y, ref S[1178], Lib.Atan2((-ux_269), (-uz_270)));
} } }
if ((J.N(J.Get(self, N.dry, ref S[1180])) > 0d)) { _ = J.Set(self, N.dry, ref S[1182], (J.N(J.Get(self, N.dry, ref S[1181])) - J.N(dt_253)));
if ((J.N(J.Get(self, N.dry, ref S[1184])) <= 0d)) { _ = J.M(J.Get(J.Get(self, N.hide, ref S[1185]), N.color, ref S[1186]), N.setHex, ref S[1187], SEA_HIDE_40);
}
}
if (J.Eq(J.Get(T_255, N.phase, ref S[1188]), (Val)("rising"))) { _ = J.Set(self, N.mode, ref S[1189], "swim");
_ = J.Set(self, N.dry, ref S[1190], 0d);
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1191]), N.color, ref S[1192]), N.setHex, ref S[1193], SEA_HIDE_40);
_ = J.Set(self, N.ang, ref S[1195], J.Get(B_268, N.a, ref S[1194]));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.Set(self, N.shotT, ref S[1196], 3d);
}
Val h_271 = J.Get(J.At(J.Get(self, N.segs, ref S[1197]), 0d), N.position, ref S[1198]);
if ((J.N(J.M(J.Get(pl_256, N.pos, ref S[1201]), N.distanceTo, ref S[1202], h_271)) < 2.3d)) { _ = J.M(pl_256, N.hurt, ref S[1203], h_271, G_254);
}
}
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1204]), N.emissive, ref S[1205]), N.setHex, ref S[1206], ((J.Gn(self, N.hitT, ref S[1208]) > 0d) ? 6965792d : (J.T(J.Get(self, N.open, ref S[1209])) ? 2758664d : 532522d)));
return default(Val);
}
public static Val Leviathan_41_gust(Val self, Val pl_277, Val f_278) { if (((!J.T(J.Get(self, N.awake, ref S[1210])) || !J.Eq(J.Get(self, N.mode, ref S[1211]), (Val)("stranded"))) || (J.N(J.Get(self, N.dry, ref S[1213])) > 0d))) { return default(Val);
}
Val h_279 = J.Get(J.At(J.Get(self, N.segs, ref S[1214]), 0d), N.position, ref S[1215]);
double dx_280 = (J.Xn(h_279, ref S[1216]) - J.Xn(J.Get(pl_277, N.pos, ref S[1217]), ref S[1218]));
double dz_281 = (J.Zn(h_279, ref S[1219]) - J.Zn(J.Get(pl_277, N.pos, ref S[1220]), ref S[1221]));
double d_282 = (J.T(out double t77, Lib.Hypot(dx_280, dz_281)) ? t77 : 1d);
if (((d_282 < 14d) && ((((dx_280 * J.Xn(f_278, ref S[1224])) + (dz_281 * J.Zn(f_278, ref S[1225]))) / d_282) > 0.4d))) { _ = J.Set(self, N.dry, ref S[1226], 7d);
_ = J.Set(self, N.took, ref S[1227], 0d);
_ = J.M(J.Get(J.Get(self, N.hide, ref S[1228]), N.color, ref S[1229]), N.setHex, ref S[1230], 14207136d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = M_fx.burst_22(h_279, J.O(L0, 40d, 15660799d, 7d, 0.8d, 0.5d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1231]), N.ui, ref S[1232]), N.banner, ref S[1233], "its hide dries", "Now!", "Burn it");
}
return default(Val);
}
public static Val Leviathan_41_fireAt(Val self, Val pos_283) { if (!J.T(J.Get(self, N.awake, ref S[1234]))) { return (Val)(false);
}
Val h_284 = J.Get(J.At(J.Get(self, N.segs, ref S[1235]), 0d), N.position, ref S[1236]);
if ((J.N(J.M(pos_283, N.distanceTo, ref S[1238], h_284)) > 2.2d)) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1239]))) { _ = J.M(self, N.hurt, ref S[1240], 1d, pos_283);
} else { _ = J.M(self, N.clang, ref S[1241], pos_283);
_ = M_fx.burst_22(h_284, J.O(L1, 14d, 15660799d, 3d, 0.6d, 0.5d, 2d));
}
return (Val)(true);
}
public static Val Leviathan_41_targets(Val self, Val consider_285, Val wantFire_286) { if (((J.T(J.Get(self, N.awake, ref S[1242])) && J.Eq(J.Get(self, N.mode, ref S[1243]), (Val)("stranded"))) && J.T(wantFire_286))) { _ = J.C(consider_285, J.M(J.Get(J.At(J.Get(self, N.segs, ref S[1244]), 0d), N.position, ref S[1245]), N.clone, ref S[1246]), 0.5d);
}
return default(Val);
}
public static Val Titan_43_ctor(Val self, Val G_289) { Val g_291 = default(Val);
_ = Guardian_36_ctor(self, G_289, "cinder", "the Slag Titan", "cinder", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1247], "heart6");
_ = J.Set(self, N.intro, ref S[1248], "Cool it, then break it");
_ = J.Set(self, N.hint, ref S[1249], "Fire only feeds it. Cool it with water until it turns to stone, then raise a Terra pillar under it.");
_ = J.Set(self, N.cool, ref S[1250], 0d);
_ = J.Set(self, N.wet, ref S[1251], 0d);
_ = J.Set(self, N.stone, ref S[1252], 0d);
_ = J.Set(self, N.shotT, ref S[1253], 2.5d);
_ = J.Set(self, N.ringT, ref S[1254], 4d);
_ = J.Set(self, N.walk, ref S[1255], 0d);
_ = J.Set(self, N.seen, ref S[1256], Lib.New_WeakSet());
_ = J.Set(self, N.home, ref S[1257], M_world.P_148((Val)("cinder"), 0d, 6d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1258]), N.copy, ref S[1259], J.Get(self, N.home, ref S[1260]));
_ = J.Set(self, N.hot, ref S[1261], crustMat_42());
Val rock_290 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 3814464d, true)));
g_291 = J.Get(self, N.obj, ref S[1262]);
Val add_292(Val geo_293, Val mat_294, double x_295, double y_296, double z_297) { Val m_298 = (Val)new Three.Mesh(geo_293, mat_294);
_ = J.M(J.Get(m_298, N.position, ref S[1263]), N.set, ref S[1264], x_295, y_296, z_297);
_ = J.Set(m_298, N.castShadow, ref S[1265], true);
_ = J.M(g_291, N.add, ref S[1266], m_298);
return m_298;
}
_ = J.Set(self, N.torso, ref S[1268], add_292((Val)new Three.DodecahedronGeometry(2d, 0d), J.Get(self, N.hot, ref S[1267]), 0d, 4d, 0d));
_ = add_292((Val)new Three.DodecahedronGeometry(1d, 0d), J.Get(self, N.hot, ref S[1269]), 0d, 6.4d, 0.3d);
_ = J.M(J.Get(add_292((Val)new Three.DodecahedronGeometry(0.62d, 0d), rock_290, 0d, 6.92d, 0.88d), N.scale, ref S[1270]), N.set, ref S[1271], 1.5d, 0.42d, 0.75d);
_ = J.M(J.Get(add_292((Val)new Three.DodecahedronGeometry(0.6d, 0d), rock_290, 0d, 5.75d, 0.75d), N.scale, ref S[1272]), N.set, ref S[1273], 1.4d, 0.6d, 1d);
{ Arr t78 = (kept134 ??= J.It(J.A((-1d), 1d))); for (int it78 = 0; it78 < t78.n; it78++) { Val sx_299 = t78.a[it78];
{ _ = add_292((Val)new Three.DodecahedronGeometry(1.1d, 0d), rock_290, (J.N(sx_299) * 2.6d), 4.6d, 0d);
_ = add_292((Val)new Three.CylinderGeometry(0.6d, 0.9d, 2.6d, 6d), rock_290, (J.N(sx_299) * 2.9d), 2.6d, 0.2d);
_ = add_292((Val)new Three.CylinderGeometry(0.7d, 0.9d, 2.2d, 6d), rock_290, (J.N(sx_299) * 1d), 1.1d, 0d);
} } }
{ double k_300 = 0d;
for (; (k_300 < 8d); k_300++) { { double a_301 = (((k_300 / 8d) * Math.PI) * 2d);
Val sp_302 = add_292((Val)new Three.ConeGeometry(0.35d, 1.4d, 4d), rock_290, (Lib.Cos(a_301) * 1.6d), (4.8d + ((k_300 % 2d) * 0.6d)), (Lib.Sin(a_301) * 1.6d));
_ = J.M(J.Get(sp_302, N.rotation, ref S[1274]), N.set, ref S[1275], (Lib.Sin(a_301) * 0.8d), 0d, ((-Lib.Cos(a_301)) * 0.8d));
} } }
_ = J.Set(self, N.eyes, ref S[1277], J.M(J.A((-1d), 1d), N.map, ref S[1276], J.F1((_69, sx_303) => add_292(M_entities.sulkEye_70(0.26d, sx_303, 0.25d, 0.45d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16771488d)), (J.N(sx_303) * 0.38d), 6.52d, 1.24d))));
_ = J.Set(self, N.glow, ref S[1278], M_fx.glowSprite_24((Val)(16738848d), 9d, 0.35d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[1281]), N.position, ref S[1282]), N.y, ref S[1283], 4d);
_ = J.M(g_291, N.add, ref S[1284], J.Get(self, N.glow, ref S[1285]));
_ = J.M(self, N.sleepPose, ref S[1286]);
return default(Val);
}
public static Val Titan_43_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1287]), N.copy, ref S[1288], J.Get(self, N.home, ref S[1289]));
_ = J.Set(self, N.cool, ref S[1290], 0d);
_ = J.Set(self, N.stone, ref S[1291], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1292]), N.position, ref S[1293]), N.copy, ref S[1294], J.Get(self, N.pos, ref S[1295]));
_ = J.Set(J.Get(self, N.obj, ref S[1298]), N.visible, ref S[1299], !J.T(J.Get(self, N.dead, ref S[1297])));
_ = J.M(self, N.paint, ref S[1300]);
return default(Val);
}
public static Val Titan_43_paint(Val self) { double k_304 = ((J.N(J.Get(self, N.stone, ref S[1302])) > 0d) ? 0d : (1d - J.Gn(self, N.cool, ref S[1303])));
_ = J.Set(J.Get(self, N.hot, ref S[1305]), N.emissiveIntensity, ref S[1306], (0.08d + (0.6d * k_304)));
_ = J.M(J.Get(J.Get(self, N.hot, ref S[1307]), N.color, ref S[1308]), N.setHex, ref S[1309], ((J.N(J.Get(self, N.stone, ref S[1311])) > 0d) ? 6972528d : 3811882d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[1314]), N.material, ref S[1315]), N.opacity, ref S[1316], (0.35d * k_304));
return default(Val);
}
public static Val Titan_43_get_open(Val self) { return (Val)((J.N(J.Get(self, N.stone, ref S[1318])) > 0d));
}
public static Val Titan_43_close(Val self) { _ = J.Set(self, N.stone, ref S[1320], Lib.Min(J.N(J.Get(self, N.stone, ref S[1319])), 0.3d));
return default(Val);
}
public static Val Titan_43_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1321], J.X(J.Get(self, N.pos, ref S[1322]), ref S[1323]), (J.Yn(J.Get(self, N.pos, ref S[1324]), ref S[1325]) + 4d), J.Z(J.Get(self, N.pos, ref S[1326]), ref S[1327]));
}
public static Val Titan_43_update(Val self, Val dt_305) { if (!J.T(J.M(self, N.tick, ref S[1328], dt_305))) { return default(Val);
}
Val G_306 = J.Get(self, N.G, ref S[1329]);
Val pl_307 = J.Get(G_306, N.player, ref S[1330]);
Val p_308 = J.Get(self, N.pos, ref S[1331]);
double dx_309 = (J.Xn(J.Get(pl_307, N.pos, ref S[1332]), ref S[1333]) - J.Xn(p_308, ref S[1334]));
double dz_310 = (J.Zn(J.Get(pl_307, N.pos, ref S[1335]), ref S[1336]) - J.Zn(p_308, ref S[1337]));
double d_311 = Lib.Hypot(dx_309, dz_310);
if ((J.N(J.Get(self, N.stone, ref S[1339])) > 0d)) { _ = J.Set(self, N.stone, ref S[1341], (J.N(J.Get(self, N.stone, ref S[1340])) - J.N(dt_305)));
if ((J.N(J.Get(self, N.stone, ref S[1343])) <= 0d)) { _ = J.Set(self, N.cool, ref S[1344], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1345]), J.O(L1, 50d, 16742954d, 8d, 0.8d, 0.6d, 3d));
_ = J.M(self, N.ringOut, ref S[1346], p_308, 16742954d, 9d);
_ = J.Set(self, N.shotT, ref S[1347], 1.5d);
}
{ Arr t83 = J.It(J.Get(J.Get(G_306, N.spells, ref S[1348]), N.pillars, ref S[1349])); for (int it83 = 0; it83 < t83.n; it83++) { Val q_312 = t83.a[it83];
{ if (!J.T(J.M(J.Get(self, N.seen, ref S[1350]), N.has, ref S[1351], q_312))) { _ = J.M(J.Get(self, N.seen, ref S[1352]), N.add, ref S[1353], q_312);
if (((Lib.Hypot((J.Xn(q_312, ref S[1358]) - J.Xn(p_308, ref S[1359])), (J.Zn(q_312, ref S[1360]) - J.Zn(p_308, ref S[1361]))) < 3d) && J.T(J.Get(q_312, N.rising, ref S[1362])))) { _ = J.M(self, N.hurt, ref S[1363], 2d, J.M(J.M(self, N.hitSphere, ref S[1364]), N.clone, ref S[1365]));
_ = J.M(G_306, N.shake, ref S[1366], 0.5d);
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1367]), J.O(L1, 40d, 9077904d, 9d, 0.8d, 0.6d, 4d));
}
}
} } }
} else { { Arr t84 = J.It(J.Get(J.Get(G_306, N.spells, ref S[1368]), N.pillars, ref S[1369])); for (int it84 = 0; it84 < t84.n; it84++) { Val q_314 = t84.a[it84];
{ _ = J.M(J.Get(self, N.seen, ref S[1370]), N.add, ref S[1371], q_314);
} } }
_ = J.Set(self, N.cool, ref S[1373], Lib.Max(0d, (J.Gn(self, N.cool, ref S[1372]) - (J.N(dt_305) * 0.12d))));
if ((d_311 > 3d)) { double sp_315 = ((2.3d * (1d - (J.Gn(self, N.cool, ref S[1374]) * 0.6d))) * J.N(dt_305));
_ = J.Set(p_308, N.x, ref S[1376], (J.Xn(p_308, ref S[1375]) + ((dx_309 / d_311) * sp_315)));
_ = J.Set(p_308, N.z, ref S[1378], (J.Zn(p_308, ref S[1377]) + ((dz_310 / d_311) * sp_315)));
_ = J.Set(self, N.walk, ref S[1380], J.Add(J.Get(self, N.walk, ref S[1379]), (Val)((J.N(dt_305) * 3.5d))));
}
double hp_313 = Lib.Hypot((J.Xn(p_308, ref S[1381]) - J.Xn(J.Get(self, N.home, ref S[1382]), ref S[1383])), (J.Zn(p_308, ref S[1384]) - J.Zn(J.Get(self, N.home, ref S[1385]), ref S[1386])));
if ((hp_313 > 18d)) { _ = J.Set(p_308, N.x, ref S[1392], (J.Xn(J.Get(self, N.home, ref S[1387]), ref S[1388]) + (((J.Xn(p_308, ref S[1389]) - J.Xn(J.Get(self, N.home, ref S[1390]), ref S[1391])) * 18d) / hp_313)));
_ = J.Set(p_308, N.z, ref S[1398], (J.Zn(J.Get(self, N.home, ref S[1393]), ref S[1394]) + (((J.Zn(p_308, ref S[1395]) - J.Zn(J.Get(self, N.home, ref S[1396]), ref S[1397])) * 18d) / hp_313)));
}
if (((J.Set(self, N.shotT, ref S[1402], (J.Gn(self, N.shotT, ref S[1401]) - J.N(dt_305))) <= 0d) && (d_311 > 5d))) { _ = J.Set(self, N.shotT, ref S[1403], 2.8d);
_ = J.M(self, N.shoot, ref S[1404], J.M(J.M(v3_30, N.set, ref S[1405], J.X(p_308, ref S[1406]), (J.Yn(p_308, ref S[1407]) + 6.5d), J.Z(p_308, ref S[1408])), N.clone, ref S[1409]), J.M(J.M(v3b_31, N.set, ref S[1410], (J.Xn(J.Get(pl_307, N.pos, ref S[1411]), ref S[1412]) + (J.Xn(J.Get(pl_307, N.vel, ref S[1413]), ref S[1414]) * 0.5d)), (J.Yn(J.Get(pl_307, N.pos, ref S[1415]), ref S[1416]) + 0.5d), (J.Zn(J.Get(pl_307, N.pos, ref S[1417]), ref S[1418]) + (J.Zn(J.Get(pl_307, N.vel, ref S[1419]), ref S[1420]) * 0.5d))), N.clone, ref S[1421]), 11d, 16742954d, 0.9d);
}
if (((J.Set(self, N.ringT, ref S[1425], (J.N(J.Get(self, N.ringT, ref S[1424])) - J.N(dt_305))) <= 0d) && (d_311 < 8d))) { _ = J.Set(self, N.ringT, ref S[1426], 4d);
_ = J.M(self, N.ringOut, ref S[1427], p_308, 16742954d, 9d);
}
}
_ = J.Set(p_308, N.y, ref S[1431], M_world.groundAt_145(J.Xn(p_308, ref S[1428]), J.Zn(p_308, ref S[1429]), (J.Yn(p_308, ref S[1430]) + 3d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1432]), N.position, ref S[1433]), N.copy, ref S[1434], p_308);
_ = J.Set(J.Tmp(out Val t85, J.Get(J.Get(self, N.obj, ref S[1435]), N.position, ref S[1436])), N.y, ref S[1439], (J.Yn(t85, ref S[1437]) + (Math.Abs(Lib.Sin(J.N(J.Get(self, N.walk, ref S[1438])))) * 0.2d)));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1442]), N.rotation, ref S[1443]), N.y, ref S[1444], Lib.Atan2(dx_309, dz_310));
if ((J.Gn(self, N.hitT, ref S[1446]) > 0d)) { _ = J.M(J.Get(J.Get(self, N.hot, ref S[1447]), N.color, ref S[1448]), N.setHex, ref S[1449], 11172442d);
}
_ = J.M(self, N.paint, ref S[1450]);
_ = J.M(self, N.touch, ref S[1451], 2.3d, 7d);
if (((J.N(J.Get(self, N.stone, ref S[1453])) <= 0d) && (Lib.Random() < (J.N(dt_305) * 20d)))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[1454], (J.Xn(p_308, ref S[1455]) + ((Lib.Random() - 0.5d) * 3d)), ((J.Yn(p_308, ref S[1456]) + 3d) + (Lib.Random() * 3d)), (J.Zn(p_308, ref S[1457]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 16747066d, 0.6d, 0.3d));
}
return default(Val);
}
public static Val Titan_43_waterAt(Val self, Val pos_316, Val r_317) { if (((!J.T(J.Get(self, N.awake, ref S[1458])) || (J.N(J.Get(self, N.stone, ref S[1460])) > 0d)) || (J.N(J.M(pos_316, N.distanceTo, ref S[1463], J.M(self, N.hitSphere, ref S[1464]))) > J.N(J.Add(r_317, (Val)(2.6d)))))) { return (Val)(false);
}
_ = J.Set(self, N.cool, ref S[1466], (J.Gn(self, N.cool, ref S[1465]) + 0.38d));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(self, N.hitSphere, ref S[1467]), J.O(L1, 30d, 15659252d, 5d, 0.9d, 0.6d, 3d));
if ((J.Gn(self, N.cool, ref S[1469]) >= 1d)) { _ = J.Set(self, N.stone, ref S[1470], 6d);
_ = J.Set(self, N.took, ref S[1471], 0d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1472]), N.ui, ref S[1473]), N.banner, ref S[1474], "its skin turns to stone", "Now!", "Raise a pillar under it");
}
return (Val)(true);
}
public static Val Titan_43_fireAt(Val self, Val pos_318) { if ((!J.T(J.Get(self, N.awake, ref S[1475])) || (J.N(J.M(pos_318, N.distanceTo, ref S[1478], J.M(self, N.hitSphere, ref S[1479]))) > 2.6d))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.stone, ref S[1481])) <= 0d)) { if (((J.Gn(self, N.hp, ref S[1484]) < J.Gn(self, N.maxHp, ref S[1485])) && (Lib.Random() < 0.5d))) { _ = J.Set(self, N.hp, ref S[1487], (J.Gn(self, N.hp, ref S[1486]) + 1d));
}
_ = J.Set(self, N.cool, ref S[1489], Lib.Max(0d, (J.Gn(self, N.cool, ref S[1488]) - 0.3d)));
_ = J.Set(self, N.hitT, ref S[1490], 0.1d);
_ = M_audio.sfx_20((Val)("burn"), 0.5d);
_ = M_fx.burst_22(pos_318, J.O(L1, 14d, 16747066d, 5d, 0.5d, 0.5d, 3d));
_ = J.M(J.Get(self, N.G, ref S[1491]), N.hintOnce, ref S[1492], "guard-cinder-fire", "It likes that! Fire only feeds it.", 6d);
} else { _ = J.M(self, N.clang, ref S[1493], pos_318);
}
return (Val)(true);
}
public static Val Titan_43_solidHit(Val self, Val pos_319) { return (J.T(out Val t87, J.Get(self, N.awake, ref S[1494])) ? (Val)((J.N(J.M(pos_319, N.distanceTo, ref S[1497], J.M(self, N.hitSphere, ref S[1498]))) < 2.6d)) : t87);
}
public static Val Titan_43_targets(Val self, Val consider_320, Val wantFire_321, Val wantWater_322) { if (!J.T(J.Get(self, N.awake, ref S[1499]))) { return default(Val);
}
if ((J.T(wantWater_322) && (J.N(J.Get(self, N.stone, ref S[1501])) <= 0d))) { _ = J.C(consider_320, J.M(J.M(self, N.hitSphere, ref S[1502]), N.clone, ref S[1503]), 0.5d);
}
if (((J.N(J.Get(self, N.stone, ref S[1505])) > 0d) && J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[1506]), N.spells, ref S[1507]), N.kind, ref S[1508]), (Val)("terra")))) { _ = J.C(consider_320, J.M(J.M(J.Get(self, N.pos, ref S[1509]), N.clone, ref S[1510]), N.setY, ref S[1511], (J.Yn(J.Get(self, N.pos, ref S[1512]), ref S[1513]) + 0.3d)), 0.8d);
}
return default(Val);
}
public static Val Thornmother_44_ctor(Val self, Val G_323) { Val g_324 = default(Val);
_ = Guardian_36_ctor(self, G_323, "bloom", "the Thornmother", "bloom", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1514], "heart13");
_ = J.Set(self, N.intro, ref S[1515], "Water makes it bloom");
_ = J.Set(self, N.hint, ref S[1516], "Thorns turn fire away. Water it: three splashes and it opens.");
_ = J.Set(self, N.home, ref S[1517], M_world.P_148((Val)("bloom"), 0d, 14d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1518]), N.copy, ref S[1519], J.Get(self, N.home, ref S[1520]));
_ = J.Set(self, N.wet, ref S[1521], 0d);
_ = J.Set(self, N.wetT, ref S[1522], 0d);
_ = J.Set(self, N.openT, ref S[1523], 0d);
_ = J.Set(self, N.shotT, ref S[1524], 3d);
_ = J.Set(self, N.ringT, ref S[1525], 5d);
g_324 = J.Get(self, N.obj, ref S[1526]);
Val add_325(Val geo_327, Val mat_328, double x_329, double y_330, double z_331, Val p81_5) { Val par_332 = J.Def(p81_5) ? p81_5 : g_324;
Val m_333 = (Val)new Three.Mesh(geo_327, mat_328);
_ = J.M(J.Get(m_333, N.position, ref S[1527]), N.set, ref S[1528], x_329, y_330, z_331);
_ = J.Set(m_333, N.castShadow, ref S[1529], true);
_ = J.M(par_332, N.add, ref S[1530], m_333);
return m_333;
}
Val q_326 = J.M(M_beasts.BEASTS_24, N.thornmother, ref S[1531], g_324, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.stem, ref S[1533], J.Get(q_326, N.stem, ref S[1532]));
_ = J.Set(self, N.head, ref S[1535], J.Get(q_326, N.head, ref S[1534]));
_ = J.Set(self, N.petals, ref S[1537], J.Get(q_326, N.petals, ref S[1536]));
_ = J.Set(self, N.core, ref S[1539], add_325((Val)new Three.IcosahedronGeometry(0.9d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16769136d)), 0d, 0d, 0d, J.Get(self, N.head, ref S[1538])));
_ = J.Set(self, N.coreGlow, ref S[1540], M_fx.glowSprite_24((Val)(16769136d), 0.01d, 0.8d));
_ = J.M(J.Get(self, N.head, ref S[1541]), N.add, ref S[1542], J.Get(self, N.coreGlow, ref S[1543]));
_ = J.M(self, N.sleepPose, ref S[1544]);
return default(Val);
}
public static Val Thornmother_44_sleepPose(Val self) { _ = J.Set(self, N.wet, ref S[1545], 0d);
_ = J.Set(self, N.openT, ref S[1546], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1547]), N.position, ref S[1548]), N.copy, ref S[1549], J.Get(self, N.home, ref S[1550]));
_ = J.Set(J.Get(self, N.obj, ref S[1553]), N.visible, ref S[1554], !J.T(J.Get(self, N.dead, ref S[1552])));
_ = J.M(J.Get(self, N.petals, ref S[1555]), N.forEach, ref S[1556], J.F1((_83, p_334) => (Val)(J.Set(J.Get(p_334, N.rotation, ref S[1558]), N.x, ref S[1559], (-0.1d)))));
return default(Val);
}
public static Val Thornmother_44_get_open(Val self) { return (Val)((J.Gn(self, N.openT, ref S[1561]) > 0d));
}
public static Val Thornmother_44_close(Val self) { _ = J.Set(self, N.openT, ref S[1563], Lib.Min(J.Gn(self, N.openT, ref S[1562]), 0.4d));
return default(Val);
}
public static Val Thornmother_44_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1564], J.X(J.Get(self, N.pos, ref S[1565]), ref S[1566]), (J.Yn(J.Get(self, N.pos, ref S[1567]), ref S[1568]) + 7d), J.Z(J.Get(self, N.pos, ref S[1569]), ref S[1570]));
}
public static Val Thornmother_44_update(Val self, Val dt_335) { double want_340 = default(double);
if (!J.T(J.M(self, N.tick, ref S[1571], dt_335))) { return default(Val);
}
Val G_336 = J.Get(self, N.G, ref S[1572]);
Val pl_337 = J.Get(G_336, N.player, ref S[1573]);
Val p_338 = J.Get(self, N.pos, ref S[1574]);
double d_339 = Lib.Hypot((J.Xn(J.Get(pl_337, N.pos, ref S[1575]), ref S[1576]) - J.Xn(p_338, ref S[1577])), (J.Zn(J.Get(pl_337, N.pos, ref S[1578]), ref S[1579]) - J.Zn(p_338, ref S[1580])));
if ((J.Gn(self, N.openT, ref S[1582]) > 0d)) { _ = J.Set(self, N.openT, ref S[1584], (J.Gn(self, N.openT, ref S[1583]) - J.N(dt_335)));
if ((J.Gn(self, N.openT, ref S[1586]) <= 0d)) { _ = J.Set(self, N.wet, ref S[1587], 0d);
_ = J.M(self, N.ringOut, ref S[1588], p_338, 12597866d, 8d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
}
} else { if ((J.Set(self, N.wetT, ref S[1592], (J.Gn(self, N.wetT, ref S[1591]) - J.N(dt_335))) <= 0d)) { _ = J.Set(self, N.wet, ref S[1593], 0d);
}
if ((J.Set(self, N.shotT, ref S[1597], (J.Gn(self, N.shotT, ref S[1596]) - J.N(dt_335))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1598], 2.2d);
Val from_341 = J.M(J.M(self, N.hitSphere, ref S[1599]), N.clone, ref S[1600]);
_ = J.M(self, N.shoot, ref S[1601], from_341, J.M(v3_30, N.set, ref S[1602], (J.Xn(J.Get(pl_337, N.pos, ref S[1603]), ref S[1604]) + (J.Xn(J.Get(pl_337, N.vel, ref S[1605]), ref S[1606]) * 0.5d)), (J.Yn(J.Get(pl_337, N.pos, ref S[1607]), ref S[1608]) + 0.5d), (J.Zn(J.Get(pl_337, N.pos, ref S[1609]), ref S[1610]) + (J.Zn(J.Get(pl_337, N.vel, ref S[1611]), ref S[1612]) * 0.5d))), 11d, 10145866d, 0.9d);
}
if ((J.Set(self, N.ringT, ref S[1616], (J.N(J.Get(self, N.ringT, ref S[1615])) - J.N(dt_335))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[1617], ((d_339 < 9d) ? 3.5d : 6d));
_ = J.M(self, N.ringOut, ref S[1618], p_338, 6961738d, 8d);
}
}
want_340 = ((J.Gn(self, N.openT, ref S[1620]) > 0d) ? 1.3d : ((-0.1d) + (J.N(J.Get(self, N.wet, ref S[1621])) * 0.25d)));
_ = J.M(J.Get(self, N.petals, ref S[1622]), N.forEach, ref S[1623], J.F1((_88, q_342) => (Val)(J.Set(J.Tmp(out Val t90, J.Get(q_342, N.rotation, ref S[1624])), N.x, ref S[1628], (J.Xn(t90, ref S[1625]) + ((want_340 - J.Xn(J.Get(q_342, N.rotation, ref S[1626]), ref S[1627])) * Lib.Min(1d, (J.N(dt_335) * 4d))))))));
_ = J.M(J.Get(J.Get(self, N.coreGlow, ref S[1629]), N.scale, ref S[1630]), N.setScalar, ref S[1631], ((J.Gn(self, N.openT, ref S[1633]) > 0d) ? 5d : 0.01d));
_ = J.Set(J.Tmp(out Val t91, J.Get(J.Get(self, N.head, ref S[1634]), N.rotation, ref S[1635])), N.y, ref S[1639], (J.Yn(t91, ref S[1636]) + (J.N(dt_335) * ((J.Gn(self, N.openT, ref S[1638]) > 0d) ? 0.2d : 0.6d))));
if (J.NN(out Val t92, J.Get(J.Get(J.Get(self, N.stem, ref S[1640]), N.material, ref S[1641]), N.emissive, ref S[1642]))) { _ = J.M(t92, N.setHex, ref S[1643], ((J.Gn(self, N.hitT, ref S[1645]) > 0d) ? 5913104d : 0d)); }
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1646]), N.position, ref S[1647]), N.copy, ref S[1648], p_338);
_ = J.M(self, N.touch, ref S[1649], 3.2d, 4d);
return default(Val);
}
public static Val Thornmother_44_waterAt(Val self, Val pos_343, Val r_344) { if (!J.T(J.Get(self, N.awake, ref S[1650]))) { return (Val)(false);
}
Val hs_345 = J.M(self, N.hitSphere, ref S[1651]);
if (((Lib.Hypot((J.Xn(pos_343, ref S[1656]) - J.Xn(hs_345, ref S[1657])), (J.Zn(pos_343, ref S[1658]) - J.Zn(hs_345, ref S[1659]))) > J.N(J.Add((Val)(3.6d), r_344))) || (J.Yn(pos_343, ref S[1662]) > (J.Yn(hs_345, ref S[1663]) + 3d)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1664]))) { _ = J.M(self, N.hurt, ref S[1665], 1d, pos_343);
return (Val)(true);
}
_ = (J.N(J.Set(self, N.wet, ref S[1667], J.N(J.Get(self, N.wet, ref S[1666])) + 1d)) - 1d);
_ = J.Set(self, N.wetT, ref S[1668], 6d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
if ((J.N(J.Get(self, N.wet, ref S[1670])) >= 3d)) { _ = J.Set(self, N.openT, ref S[1671], 6.5d);
_ = J.Set(self, N.took, ref S[1672], 0d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1673]), N.ui, ref S[1674]), N.banner, ref S[1675], "it blooms", "Now!", "Its heart is open");
_ = M_fx.burst_22(hs_345, J.O(L0, 50d, 16747200d, 6d, 0.8d, 0.5d));
} else { _ = J.M(J.Get(self, N.G, ref S[1676]), N.hintOnce, ref S[1677], "guard-bloom-w", "It drinks it in. Again!", 4d);
}
return (Val)(true);
}
public static Val Thornmother_44_fireAt(Val self, Val pos_346, Val r_347) { if (!J.T(J.Get(self, N.awake, ref S[1678]))) { return (Val)(false);
}
Val hs_348 = J.M(self, N.hitSphere, ref S[1679]);
if (((J.N(J.M(pos_346, N.distanceTo, ref S[1681], hs_348)) > J.N(J.Add((Val)(2.8d), r_347))) && (Lib.Hypot((J.Xn(pos_346, ref S[1686]) - J.Xn(hs_348, ref S[1687])), (J.Zn(pos_346, ref S[1688]) - J.Zn(hs_348, ref S[1689]))) > 3.4d))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1690]))) { _ = J.M(self, N.hurt, ref S[1691], 1d, pos_346);
} else { _ = J.M(self, N.clang, ref S[1692], pos_346);
}
return (Val)(true);
}
public static Val Thornmother_44_pound(Val self, Val p_349) { if (((J.T(J.Get(self, N.awake, ref S[1693])) && J.T(J.Get(self, N.open, ref S[1694]))) && (Lib.Hypot((J.Xn(p_349, ref S[1701]) - J.Xn(J.Get(self, N.pos, ref S[1702]), ref S[1703])), (J.Zn(p_349, ref S[1704]) - J.Zn(J.Get(self, N.pos, ref S[1705]), ref S[1706]))) < 5d))) { _ = J.M(self, N.hurt, ref S[1707], 2d, J.M(J.M(self, N.hitSphere, ref S[1708]), N.clone, ref S[1709]));
}
return default(Val);
}
public static Val Thornmother_44_targets(Val self, Val consider_350, Val wantFire_351, Val wantWater_352) { if (!J.T(J.Get(self, N.awake, ref S[1710]))) { return default(Val);
}
if ((J.T(J.Get(self, N.open, ref S[1711])) || J.T(wantWater_352))) { _ = J.C(consider_350, J.M(J.M(self, N.hitSphere, ref S[1712]), N.clone, ref S[1713]), 0.5d);
}
return default(Val);
}
public static Val Shade_45_ctor(Val self, Val G_353) { _ = Guardian_36_ctor(self, G_353, "moon", "the Pale Shade", "moon", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[1714], "heart14");
_ = J.Set(self, N.intro, ref S[1715], "Only light makes it solid");
_ = J.Set(self, N.hint, ref S[1716], "It is only a shadow in the dark. Light its lamps and draw it into the light.");
_ = J.Set(self, N.home, ref S[1717], M_world.P_148((Val)("moon"), 0d, 8d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[1718]), N.copy, ref S[1719], J.Get(self, N.home, ref S[1720]));
_ = J.Set(J.Tmp(out Val t93, J.Get(self, N.pos, ref S[1721])), N.y, ref S[1723], (J.Yn(t93, ref S[1722]) + 2d));
_ = J.Set(self, N.shotT, ref S[1724], 3d);
_ = J.Set(self, N.inLight, ref S[1725], 0d);
_ = J.Set(self, N.lingers, ref S[1726], 0d);
_ = J.Set(self, N.ang, ref S[1727], 0d);
{ Val m_354 = M_entities.gloomMat_68(J.O(L12, 1710640d, 789532d, true, true, 0.35d, Three.DoubleSide, 10135807d));
Val q_355 = J.M(M_beasts.BEASTS_24, N.shade, ref S[1728], J.Get(self, N.obj, ref S[1729]), m_354);
_ = J.Set(self, N.body, ref S[1731], J.Get(q_355, N.body, ref S[1730]));
_ = J.Set(self, N.headM, ref S[1733], J.Get(q_355, N.headM, ref S[1732]));
_ = J.Set(self, N.eyes, ref S[1735], J.Get(q_355, N.eyes, ref S[1734]));
}
_ = J.Set(self, N.lamps, ref S[1746], J.M(J.A((-1d), 1d), N.map, ref S[1736], J.F2((_94, s_356, i_357) => { Val q_358 = M_world.P_148((Val)("moon"), (J.N(s_356) * 11d), 4d, 0d);
Val b_359 = J.New((Val)M_entities.Brazier_59, ("shade" + J.S(i_357)), q_358, J.Get(G_353, N.scene, ref S[1737]));
_ = J.Set(J.Get(J.Get(b_359, N.obj, ref S[1740]), N.userData, ref S[1741]), N.level, ref S[1742], "moon");
_ = J.Set(b_359, N.isle, ref S[1743], "moon");
_ = J.M(J.Get(G_353, N.allLamps, ref S[1744]), N.push, ref S[1745], b_359);
return b_359;
})));
_ = J.M(self, N.sleepPose, ref S[1747]);
return default(Val);
}
public static Val Shade_45_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[1748]), N.copy, ref S[1749], J.Get(self, N.home, ref S[1750]));
_ = J.Set(J.Get(self, N.pos, ref S[1758]), N.y, ref S[1759], (M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[1752]), ref S[1753]), J.Zn(J.Get(self, N.home, ref S[1754]), ref S[1755]), (J.Yn(J.Get(self, N.home, ref S[1756]), ref S[1757]) + 5d)) + 0.5d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1760]), N.position, ref S[1761]), N.copy, ref S[1762], J.Get(self, N.pos, ref S[1763]));
_ = J.Set(J.Get(self, N.obj, ref S[1766]), N.visible, ref S[1767], !J.T(J.Get(self, N.dead, ref S[1765])));
_ = J.Set(self, N.inLight, ref S[1768], 0d);
_ = J.Set(self, N.lingers, ref S[1769], 0d);
return default(Val);
}
public static Val Shade_45_litLamp(Val self) { return (J.T(out Val t97, J.M(J.Get(self, N.lamps, ref S[1770]), N.find, ref S[1771], J.F1((_97, l_360) => (J.T(out Val t98, J.Get(l_360, N.lit, ref S[1772])) ? (Val)((Lib.Hypot((J.Xn(J.Get(l_360, N.pos, ref S[1781]), ref S[1782]) - J.Xn(J.Get(self, N.pos, ref S[1783]), ref S[1784])), (J.Zn(J.Get(l_360, N.pos, ref S[1785]), ref S[1786]) - J.Zn(J.Get(self, N.pos, ref S[1787]), ref S[1788]))) < 6.5d)) : t98)))) ? t97 : Val.Null);
}
public static Val Shade_45_get_open(Val self) { return (Val)((J.N(J.Get(self, N.inLight, ref S[1790])) > 0d));
}
public static Val Shade_45_close(Val self) { _ = J.Set(self, N.flee, ref S[1791], 3d);
_ = J.Set(self, N.inLight, ref S[1792], 0d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Shade_45_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[1793], J.X(J.Get(self, N.pos, ref S[1794]), ref S[1795]), (J.Yn(J.Get(self, N.pos, ref S[1796]), ref S[1797]) + 4d), J.Z(J.Get(self, N.pos, ref S[1798]), ref S[1799]));
}
public static Val Shade_45_update(Val self, Val dt_361) { { Arr t99 = J.It(J.Get(self, N.lamps, ref S[1800])); for (int it99 = 0; it99 < t99.n; it99++) { Val l_373 = t99.a[it99];
{ _ = J.M(l_373, N.update, ref S[1801], dt_361, J.Get(self, N.G, ref S[1802]));
} } }
if (!J.T(J.M(self, N.tick, ref S[1803], dt_361))) { return default(Val);
}
Val G_362 = J.Get(self, N.G, ref S[1804]);
Val pl_363 = J.Get(G_362, N.player, ref S[1805]);
Val p_364 = J.Get(self, N.pos, ref S[1806]);
double dx_365 = (J.Xn(J.Get(pl_363, N.pos, ref S[1807]), ref S[1808]) - J.Xn(p_364, ref S[1809]));
double dz_366 = (J.Zn(J.Get(pl_363, N.pos, ref S[1810]), ref S[1811]) - J.Zn(p_364, ref S[1812]));
double d_367 = (J.T(out double t100, Lib.Hypot(dx_365, dz_366)) ? t100 : 1d);
_ = J.Set(self, N.ang, ref S[1814], (J.Gn(self, N.ang, ref S[1813]) + (J.N(dt_361) * 0.6d)));
double sp_368 = ((J.Gn(self, N.flee, ref S[1816]) > 0d) ? (-5d) : ((d_367 > 6d) ? 3.6d : 1d));
_ = J.Set(self, N.flee, ref S[1818], ((J.T(out double t101, J.Gn(self, N.flee, ref S[1817])) ? t101 : 0d) - J.N(dt_361)));
_ = J.Set(p_364, N.x, ref S[1821], (J.Xn(p_364, ref S[1819]) + ((((dx_365 / d_367) * sp_368) + (Lib.Cos(J.Gn(self, N.ang, ref S[1820])) * 1.2d)) * J.N(dt_361))));
_ = J.Set(p_364, N.z, ref S[1824], (J.Zn(p_364, ref S[1822]) + ((((dz_366 / d_367) * sp_368) + (Lib.Sin(J.Gn(self, N.ang, ref S[1823])) * 1.2d)) * J.N(dt_361))));
double hp_369 = Lib.Hypot((J.Xn(p_364, ref S[1825]) - J.Xn(J.Get(self, N.home, ref S[1826]), ref S[1827])), (J.Zn(p_364, ref S[1828]) - J.Zn(J.Get(self, N.home, ref S[1829]), ref S[1830])));
if ((hp_369 > 20d)) { _ = J.Set(p_364, N.x, ref S[1836], (J.Xn(J.Get(self, N.home, ref S[1831]), ref S[1832]) + (((J.Xn(p_364, ref S[1833]) - J.Xn(J.Get(self, N.home, ref S[1834]), ref S[1835])) * 20d) / hp_369)));
_ = J.Set(p_364, N.z, ref S[1842], (J.Zn(J.Get(self, N.home, ref S[1837]), ref S[1838]) + (((J.Zn(p_364, ref S[1839]) - J.Zn(J.Get(self, N.home, ref S[1840]), ref S[1841])) * 20d) / hp_369)));
}
double gy_370 = M_world.groundAt_145(J.Xn(p_364, ref S[1843]), J.Zn(p_364, ref S[1844]), (J.Yn(p_364, ref S[1845]) + 5d));
_ = J.Set(p_364, N.y, ref S[1850], (J.Yn(p_364, ref S[1846]) + ((((gy_370 == (-double.PositiveInfinity)) ? J.Yn(p_364, ref S[1847]) : ((gy_370 + 0.5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1848])) * 2d)) * 0.3d))) - J.Yn(p_364, ref S[1849])) * Lib.Min(1d, (J.N(dt_361) * 3d)))));
Val L_371 = ((J.Gn(self, N.flee, ref S[1852]) > 0d) ? Val.Null : J.M(self, N.litLamp, ref S[1853]));
if (J.T(L_371)) { if ((J.N(J.Get(self, N.inLight, ref S[1855])) <= 0d)) { _ = J.Set(self, N.took, ref S[1856], 0d);
}
_ = J.Set(self, N.inLight, ref S[1857], 0.3d);
if ((J.N(J.Set(self, N.lingers, ref S[1861], J.Add(J.Get(self, N.lingers, ref S[1860]), dt_361))) > 5d)) { _ = J.M(L_371, N.snuff, ref S[1862]);
_ = J.Set(self, N.lingers, ref S[1863], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(G_362, N.hintOnce, ref S[1864], "guard-moon-snuff", "It smothered the lamp. Light it again.", 5d);
}
} else { _ = J.Set(self, N.inLight, ref S[1866], (J.N(J.Get(self, N.inLight, ref S[1865])) - J.N(dt_361)));
_ = J.Set(self, N.lingers, ref S[1868], Lib.Max(0d, (J.N(J.Get(self, N.lingers, ref S[1867])) - J.N(dt_361))));
}
if ((J.Set(self, N.shotT, ref S[1872], (J.Gn(self, N.shotT, ref S[1871]) - J.N(dt_361))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[1874], (J.T(J.Get(self, N.open, ref S[1873])) ? 3.4d : 2.4d));
_ = J.M(self, N.shoot, ref S[1875], J.M(J.M(self, N.hitSphere, ref S[1876]), N.clone, ref S[1877]), J.M(v3_30, N.set, ref S[1878], (J.Xn(J.Get(pl_363, N.pos, ref S[1879]), ref S[1880]) + (J.Xn(J.Get(pl_363, N.vel, ref S[1881]), ref S[1882]) * 0.4d)), (J.Yn(J.Get(pl_363, N.pos, ref S[1883]), ref S[1884]) + 1d), (J.Zn(J.Get(pl_363, N.pos, ref S[1885]), ref S[1886]) + (J.Zn(J.Get(pl_363, N.vel, ref S[1887]), ref S[1888]) * 0.4d))), 12d, 9075455d);
}
double op_372 = (J.T(J.Get(self, N.open, ref S[1889])) ? 0.95d : 0.35d);
_ = J.Set(J.Tmp(out Val t102, J.Get(J.Get(self, N.body, ref S[1890]), N.material, ref S[1891])), N.opacity, ref S[1896], J.Add(J.Get(t102, N.opacity, ref S[1892]), (Val)(((op_372 - J.N(J.Get(J.Get(J.Get(self, N.body, ref S[1893]), N.material, ref S[1894]), N.opacity, ref S[1895]))) * Lib.Min(1d, (J.N(dt_361) * 5d))))));
_ = J.Set(J.Get(J.Get(self, N.headM, ref S[1902]), N.material, ref S[1903]), N.opacity, ref S[1904], J.Get(J.Get(J.Get(self, N.body, ref S[1899]), N.material, ref S[1900]), N.opacity, ref S[1901]));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[1905]), N.material, ref S[1906]), N.color, ref S[1907]), N.setHex, ref S[1908], (J.T(J.Get(self, N.open, ref S[1909])) ? ((J.Gn(self, N.hitT, ref S[1911]) > 0d) ? 13158655d : 6974120d) : 1710640d));
_ = J.M(J.Get(J.Get(J.Get(self, N.headM, ref S[1912]), N.material, ref S[1913]), N.color, ref S[1914]), N.copy, ref S[1915], J.Get(J.Get(J.Get(self, N.body, ref S[1916]), N.material, ref S[1917]), N.color, ref S[1918]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1919]), N.position, ref S[1920]), N.copy, ref S[1921], p_364);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1924]), N.rotation, ref S[1925]), N.y, ref S[1926], Lib.Atan2(dx_365, dz_366));
if (J.T(J.Get(self, N.open, ref S[1927]))) { _ = J.M(self, N.touch, ref S[1928], 1.6d, 6d);
}
return default(Val);
}
public static Val Shade_45_hitAny(Val self, Val pos_374, Val r_375, Val n_376) { if (!J.T(J.Get(self, N.awake, ref S[1929]))) { return (Val)(false);
}
if ((J.N(J.M(pos_374, N.distanceTo, ref S[1932], J.M(self, N.hitSphere, ref S[1933]))) > J.N(J.Add((Val)(2.6d), r_375)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[1934]))) { _ = J.M(self, N.hurt, ref S[1935], n_376, pos_374);
return (Val)(true);
}
_ = J.M(J.Get(self, N.G, ref S[1936]), N.hintOnce, ref S[1937], ("guard-" + J.S(J.Get(self, N.id, ref S[1938]))), J.Get(self, N.hint, ref S[1939]), 8d);
return (Val)(false);
}
public static Val Shade_45_fireAt(Val self, Val pos_377, Val r_378) { bool hit_379 = false;
if (J.Eq(J.Get(J.Get(self, N.G, ref S[1940]), N.level, ref S[1941]), (Val)("moon"))) { { Arr t105 = J.It(J.Get(self, N.lamps, ref S[1942])); for (int it105 = 0; it105 < t105.n; it105++) { Val l_380 = t105.a[it105];
{ if ((!J.T(J.Get(l_380, N.lit, ref S[1943])) && (J.N(J.M(J.Get(l_380, N.top, ref S[1946]), N.distanceTo, ref S[1947], pos_377)) < J.N(J.Add(r_378, (Val)(1.6d)))))) { _ = J.M(l_380, N.light, ref S[1948], J.Get(self, N.G, ref S[1949]), true);
_ = J.Set(l_380, N.grow, ref S[1950], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = (hit_379 = true);
}
} } }
}
return (J.T(out Val t106, J.M(self, N.hitAny, ref S[1951], pos_377, r_378, 1d)) ? t106 : (Val)(hit_379));
}
public static Val Shade_45_waterAt(Val self, Val pos_381, Val r_382) { return J.M(self, N.hitAny, ref S[1952], pos_381, r_382, 1d);
}
public static Val Shade_45_gust(Val self, Val pl_383, Val f_384) { if (!J.T(J.Get(self, N.awake, ref S[1953]))) { return default(Val);
}
double dx_385 = (J.Xn(J.Get(self, N.pos, ref S[1954]), ref S[1955]) - J.Xn(J.Get(pl_383, N.pos, ref S[1956]), ref S[1957]));
double dz_386 = (J.Zn(J.Get(self, N.pos, ref S[1958]), ref S[1959]) - J.Zn(J.Get(pl_383, N.pos, ref S[1960]), ref S[1961]));
double d_387 = (J.T(out double t107, Lib.Hypot(dx_385, dz_386)) ? t107 : 1d);
if (((d_387 < 11d) && ((((dx_385 * J.Xn(f_384, ref S[1964])) + (dz_386 * J.Zn(f_384, ref S[1965]))) / d_387) > 0.6d))) { if (J.T(J.Get(self, N.open, ref S[1966]))) { _ = J.M(self, N.hurt, ref S[1967], 1d, J.M(J.M(self, N.hitSphere, ref S[1968]), N.clone, ref S[1969]));
} else { _ = J.Set(J.Tmp(out Val t108, J.Get(self, N.pos, ref S[1970])), N.x, ref S[1973], (J.Xn(t108, ref S[1971]) + (J.Xn(f_384, ref S[1972]) * 4d)));
_ = J.Set(J.Tmp(out Val t109, J.Get(self, N.pos, ref S[1974])), N.z, ref S[1977], (J.Zn(t109, ref S[1975]) + (J.Zn(f_384, ref S[1976]) * 4d)));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
}
return default(Val);
}
public static Val Shade_45_pound(Val self, Val p_388) { if (((J.T(J.Get(self, N.awake, ref S[1978])) && J.T(J.Get(self, N.open, ref S[1979]))) && (Lib.Hypot((J.Xn(p_388, ref S[1986]) - J.Xn(J.Get(self, N.pos, ref S[1987]), ref S[1988])), (J.Zn(p_388, ref S[1989]) - J.Zn(J.Get(self, N.pos, ref S[1990]), ref S[1991]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[1992], 2d, J.M(J.M(self, N.hitSphere, ref S[1993]), N.clone, ref S[1994]));
}
return default(Val);
}
public static Val Shade_45_targets(Val self, Val consider_389, Val wantFire_390) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1995]), N.level, ref S[1996]), (Val)("moon"))) { return default(Val);
}
if (J.T(wantFire_390)) { { Arr t110 = J.It(J.Get(self, N.lamps, ref S[1997])); for (int it110 = 0; it110 < t110.n; it110++) { Val l_391 = t110.a[it110];
{ if ((!J.T(J.Get(l_391, N.lit, ref S[1998])) && (J.T(J.Get(self, N.awake, ref S[1999])) || J.T(J.Get(J.Get(J.Get(self, N.G, ref S[2000]), N.state, ref S[2001]), N.heart14, ref S[2002]))))) { _ = J.C(consider_389, J.Get(l_391, N.top, ref S[2003]), 0.25d);
}
} } }
}
if ((J.T(J.Get(self, N.awake, ref S[2004])) && J.T(J.Get(self, N.open, ref S[2005])))) { _ = J.C(consider_389, J.M(J.M(self, N.hitSphere, ref S[2006]), N.clone, ref S[2007]), 0.5d);
}
return default(Val);
}
public static Val Sandwyrm_46_ctor(Val self, Val G_392) { _ = Guardian_36_ctor(self, G_392, "dune", "the Sandwyrm", "dune", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[2008], "heart15");
_ = J.Set(self, N.intro, ref S[2009], "Wet sand holds it");
_ = J.Set(self, N.hint, ref S[2010], "It is under the sand. Water its mound and the sand will hold it.");
_ = J.Set(self, N.home, ref S[2011], M_world.P_148((Val)("dune"), 0d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2012]), N.copy, ref S[2013], J.Get(self, N.home, ref S[2014]));
_ = J.Set(self, N.mode, ref S[2015], "swim");
_ = J.Set(self, N.modeT, ref S[2016], 3d);
_ = J.Set(self, N.stuck, ref S[2017], 0d);
_ = J.Set(self, N.shotT, ref S[2018], 2d);
Val hide_393 = M_beasts.skin_7(J.O(L13, 2101256d));
Val sand_394 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 14727288d, true)));
Val g_395 = J.Get(self, N.obj, ref S[2019]);
_ = J.Set(self, N.mound, ref S[2020], (Val)new Three.Mesh((Val)new Three.SphereGeometry(2.4d, 12d, 6d, 0d, 6.283d, 0d, 1.4d), sand_394));
_ = J.Set(J.Get(J.Get(self, N.mound, ref S[2023]), N.scale, ref S[2024]), N.y, ref S[2025], 0.5d);
_ = J.M(g_395, N.add, ref S[2026], J.Get(self, N.mound, ref S[2027]));
_ = J.Set(self, N.body, ref S[2028], (Val)new Three.Group());
_ = J.M(g_395, N.add, ref S[2029], J.Get(self, N.body, ref S[2030]));
_ = J.Set(self, N.hide, ref S[2031], hide_393);
Val t112 = J.M(M_beasts.BEASTS_24, N.wyrm, ref S[2032], J.Get(self, N.body, ref S[2033]), hide_393);
Val head_396 = J.Get(t112, N.head, ref S[2034]);
_ = J.Set(self, N.head, ref S[2035], head_396);
_ = J.Set(self, N.rise, ref S[2036], 0d);
_ = J.M(self, N.sleepPose, ref S[2037]);
return default(Val);
}
public static Val Sandwyrm_46_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2038]), N.copy, ref S[2039], J.Get(self, N.home, ref S[2040]));
_ = J.Set(J.Get(self, N.pos, ref S[2048]), N.y, ref S[2049], M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[2042]), ref S[2043]), J.Zn(J.Get(self, N.home, ref S[2044]), ref S[2045]), (J.Yn(J.Get(self, N.home, ref S[2046]), ref S[2047]) + 5d)));
_ = J.Set(self, N.mode, ref S[2050], "swim");
_ = J.Set(self, N.stuck, ref S[2051], 0d);
_ = J.Set(self, N.rise, ref S[2052], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2053]), N.position, ref S[2054]), N.copy, ref S[2055], J.Get(self, N.pos, ref S[2056]));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2059]), N.position, ref S[2060]), N.y, ref S[2061], (-7d));
_ = J.Set(J.Get(self, N.obj, ref S[2064]), N.visible, ref S[2065], !J.T(J.Get(self, N.dead, ref S[2063])));
return default(Val);
}
public static Val Sandwyrm_46_get_open(Val self) { return (Val)((J.N(J.Get(self, N.stuck, ref S[2067])) > 0d));
}
public static Val Sandwyrm_46_close(Val self) { _ = J.Set(self, N.stuck, ref S[2069], Lib.Min(J.N(J.Get(self, N.stuck, ref S[2068])), 0.4d));
return default(Val);
}
public static Val Sandwyrm_46_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2070], J.X(J.Get(self, N.pos, ref S[2071]), ref S[2072]), ((J.Yn(J.Get(self, N.pos, ref S[2073]), ref S[2074]) + (J.Gn(self, N.rise, ref S[2075]) * 4d)) + 1d), J.Z(J.Get(self, N.pos, ref S[2076]), ref S[2077]));
}
public static Val Sandwyrm_46_update(Val self, Val dt_397) { if (!J.T(J.M(self, N.tick, ref S[2078], dt_397))) { return default(Val);
}
Val G_398 = J.Get(self, N.G, ref S[2079]);
Val pl_399 = J.Get(G_398, N.player, ref S[2080]);
Val p_400 = J.Get(self, N.pos, ref S[2081]);
double dx_401 = (J.Xn(J.Get(pl_399, N.pos, ref S[2082]), ref S[2083]) - J.Xn(p_400, ref S[2084]));
double dz_402 = (J.Zn(J.Get(pl_399, N.pos, ref S[2085]), ref S[2086]) - J.Zn(p_400, ref S[2087]));
double d_403 = (J.T(out double t116, Lib.Hypot(dx_401, dz_402)) ? t116 : 1d);
double want_404 = 0d;
if ((J.N(J.Get(self, N.stuck, ref S[2089])) > 0d)) { _ = J.Set(self, N.stuck, ref S[2091], (J.N(J.Get(self, N.stuck, ref S[2090])) - J.N(dt_397)));
_ = (want_404 = 0.6d);
if ((J.N(J.Get(self, N.stuck, ref S[2093])) <= 0d)) { _ = J.Set(self, N.mode, ref S[2094], "swim");
_ = J.Set(self, N.modeT, ref S[2095], 2d);
_ = J.M(self, N.ringOut, ref S[2096], p_400, 14725232d, 8d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2097]), (Val)("swim"))) { _ = (want_404 = 0d);
double sp_406 = (6.5d * J.N(dt_397));
_ = J.Set(p_400, N.x, ref S[2099], (J.Xn(p_400, ref S[2098]) + ((dx_401 / d_403) * sp_406)));
_ = J.Set(p_400, N.z, ref S[2101], (J.Zn(p_400, ref S[2100]) + ((dz_402 / d_403) * sp_406)));
if ((Lib.Random() < (J.N(dt_397) * 30d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[2102], (J.Xn(p_400, ref S[2103]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(p_400, ref S[2104]) + 0.4d), (J.Zn(p_400, ref S[2105]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 14729344d, 0.6d, 0.4d));
}
if (((J.Set(self, N.modeT, ref S[2109], (J.Gn(self, N.modeT, ref S[2108]) - J.N(dt_397))) <= 0d) && (d_403 < 7d))) { _ = J.Set(self, N.mode, ref S[2110], "up");
_ = J.Set(self, N.modeT, ref S[2111], 2.6d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_398, N.shake, ref S[2112], 0.4d);
_ = J.M(self, N.ringOut, ref S[2113], p_400, 14725232d, 10d);
}
} else { _ = (want_404 = 1d);
if ((J.Set(self, N.shotT, ref S[2117], (J.Gn(self, N.shotT, ref S[2116]) - J.N(dt_397))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2118], 1.1d);
_ = J.M(self, N.shoot, ref S[2119], J.M(J.M(J.Get(self, N.head, ref S[2120]), N.getWorldPosition, ref S[2121], v3_30), N.clone, ref S[2122]), J.M(J.M(v3b_31, N.set, ref S[2123], J.X(J.Get(pl_399, N.pos, ref S[2124]), ref S[2125]), (J.Yn(J.Get(pl_399, N.pos, ref S[2126]), ref S[2127]) + 1d), J.Z(J.Get(pl_399, N.pos, ref S[2128]), ref S[2129])), N.clone, ref S[2130]), 12d, 14196816d, 0.6d);
}
if ((J.Set(self, N.modeT, ref S[2134], (J.Gn(self, N.modeT, ref S[2133]) - J.N(dt_397))) <= 0d)) { _ = J.Set(self, N.mode, ref S[2135], "swim");
_ = J.Set(self, N.modeT, ref S[2136], (3d + (Lib.Random() * 2d)));
}
}

double hp_405 = Lib.Hypot((J.Xn(p_400, ref S[2137]) - J.Xn(J.Get(self, N.home, ref S[2138]), ref S[2139])), (J.Zn(p_400, ref S[2140]) - J.Zn(J.Get(self, N.home, ref S[2141]), ref S[2142])));
if ((hp_405 > 24d)) { _ = J.Set(p_400, N.x, ref S[2148], (J.Xn(J.Get(self, N.home, ref S[2143]), ref S[2144]) + (((J.Xn(p_400, ref S[2145]) - J.Xn(J.Get(self, N.home, ref S[2146]), ref S[2147])) * 24d) / hp_405)));
_ = J.Set(p_400, N.z, ref S[2154], (J.Zn(J.Get(self, N.home, ref S[2149]), ref S[2150]) + (((J.Zn(p_400, ref S[2151]) - J.Zn(J.Get(self, N.home, ref S[2152]), ref S[2153])) * 24d) / hp_405)));
}
_ = J.Set(p_400, N.y, ref S[2158], M_world.groundAt_145(J.Xn(p_400, ref S[2155]), J.Zn(p_400, ref S[2156]), (J.Yn(p_400, ref S[2157]) + 5d)));
_ = J.Set(self, N.rise, ref S[2161], (J.Gn(self, N.rise, ref S[2159]) + ((want_404 - J.Gn(self, N.rise, ref S[2160])) * Lib.Min(1d, (J.N(dt_397) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2165]), N.position, ref S[2166]), N.y, ref S[2167], ((-7d) + (J.Gn(self, N.rise, ref S[2164]) * 7d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2170]), N.rotation, ref S[2171]), N.y, ref S[2172], Lib.Atan2(dx_401, dz_402));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2178]), N.rotation, ref S[2179]), N.z, ref S[2180], ((J.N(J.Get(self, N.stuck, ref S[2176])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[2177])) * 20d)) * 0.05d) : 0d));
_ = J.M(J.Get(J.Get(self, N.hide, ref S[2181]), N.emissive, ref S[2182]), N.setHex, ref S[2183], ((J.Gn(self, N.hitT, ref S[2185]) > 0d) ? 9062928d : ((J.N(J.Get(self, N.stuck, ref S[2187])) > 0d) ? 3811848d : 2101256d)));
_ = J.M(J.Get(J.Get(self, N.mound, ref S[2188]), N.scale, ref S[2189]), N.set, ref S[2190], 1d, (0.5d + (J.Gn(self, N.rise, ref S[2191]) * 0.2d)), 1d);
_ = J.M(J.Get(J.Get(J.Get(self, N.mound, ref S[2192]), N.material, ref S[2193]), N.color, ref S[2194]), N.setHex, ref S[2195], ((J.N(J.Get(self, N.stuck, ref S[2197])) > 0d) ? 8018488d : 14727288d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2198]), N.position, ref S[2199]), N.copy, ref S[2200], p_400);
if ((J.Gn(self, N.rise, ref S[2202]) > 0.4d)) { _ = J.M(self, N.touch, ref S[2203], 2.2d, 7d);
}
return default(Val);
}
public static Val Sandwyrm_46_waterAt(Val self, Val pos_407, Val r_408) { if (!J.T(J.Get(self, N.awake, ref S[2204]))) { return (Val)(false);
}
if (((Lib.Hypot((J.Xn(pos_407, ref S[2211]) - J.Xn(J.Get(self, N.pos, ref S[2212]), ref S[2213])), (J.Zn(pos_407, ref S[2214]) - J.Zn(J.Get(self, N.pos, ref S[2215]), ref S[2216]))) > J.N(J.Add((Val)(3d), r_408))) || (J.Yn(pos_407, ref S[2221]) > ((J.Yn(J.Get(self, N.pos, ref S[2222]), ref S[2223]) + 3d) + (J.Gn(self, N.rise, ref S[2224]) * 6d))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2225]))) { _ = J.M(self, N.hurt, ref S[2226], 1d, pos_407);
return (Val)(true);
}
_ = J.Set(self, N.stuck, ref S[2227], 6.5d);
_ = J.Set(self, N.took, ref S[2228], 0d);
_ = J.Set(self, N.mode, ref S[2229], "stuck");
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[2230]), N.ui, ref S[2231]), N.banner, ref S[2232], "the sand sets", "Now!", "It is stuck fast");
return (Val)(true);
}
public static Val Sandwyrm_46_fireAt(Val self, Val pos_409, Val r_410) { if (!J.T(J.Get(self, N.awake, ref S[2233]))) { return (Val)(false);
}
if ((J.N(J.M(pos_409, N.distanceTo, ref S[2236], J.M(self, N.hitSphere, ref S[2237]))) > J.N(J.Add((Val)(2.6d), r_410)))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2238]))) { _ = J.M(self, N.hurt, ref S[2239], 1d, pos_409);
} else { _ = J.M(self, N.clang, ref S[2240], pos_409);
}
return (Val)(true);
}
public static Val Sandwyrm_46_gust(Val self, Val pl_411, Val f_412) { if ((!J.T(J.Get(self, N.awake, ref S[2241])) || !J.T(J.Get(self, N.open, ref S[2242])))) { return default(Val);
}
double dx_413 = (J.Xn(J.Get(self, N.pos, ref S[2243]), ref S[2244]) - J.Xn(J.Get(pl_411, N.pos, ref S[2245]), ref S[2246]));
double dz_414 = (J.Zn(J.Get(self, N.pos, ref S[2247]), ref S[2248]) - J.Zn(J.Get(pl_411, N.pos, ref S[2249]), ref S[2250]));
double d_415 = (J.T(out double t120, Lib.Hypot(dx_413, dz_414)) ? t120 : 1d);
if (((d_415 < 11d) && ((((dx_413 * J.Xn(f_412, ref S[2253])) + (dz_414 * J.Zn(f_412, ref S[2254]))) / d_415) > 0.6d))) { _ = J.M(self, N.hurt, ref S[2255], 1d, J.M(J.M(self, N.hitSphere, ref S[2256]), N.clone, ref S[2257]));
}
return default(Val);
}
public static Val Sandwyrm_46_pound(Val self, Val p_416) { if (((J.T(J.Get(self, N.awake, ref S[2258])) && J.T(J.Get(self, N.open, ref S[2259]))) && (Lib.Hypot((J.Xn(p_416, ref S[2266]) - J.Xn(J.Get(self, N.pos, ref S[2267]), ref S[2268])), (J.Zn(p_416, ref S[2269]) - J.Zn(J.Get(self, N.pos, ref S[2270]), ref S[2271]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[2272], 2d, J.M(J.M(self, N.hitSphere, ref S[2273]), N.clone, ref S[2274]));
}
return default(Val);
}
public static Val Sandwyrm_46_targets(Val self, Val consider_417, Val wantFire_418, Val wantWater_419) { if (!J.T(J.Get(self, N.awake, ref S[2275]))) { return default(Val);
}
if ((J.T(J.Get(self, N.open, ref S[2276])) || J.T(wantWater_419))) { _ = J.C(consider_417, J.M(J.M(J.M(self, N.hitSphere, ref S[2277]), N.clone, ref S[2278]), N.setY, ref S[2279], ((J.Yn(J.Get(self, N.pos, ref S[2280]), ref S[2281]) + 0.6d) + (J.Gn(self, N.rise, ref S[2282]) * 3d))), 0.5d);
}
return default(Val);
}
public static Val Thunderhawk_47_ctor(Val self, Val G_420) { _ = Guardian_36_ctor(self, G_420, "storm", "the Thunderhawk", "storm", 8d, 4d);
_ = J.Set(self, N.heartKey, ref S[2283], "heart16");
_ = J.Set(self, N.intro, ref S[2284], "It hungers for lightning");
_ = J.Set(self, N.hint, ref S[2285], "Its feathers turn every hit. It drinks lightning: soak a cloud three times and see what it does.");
_ = J.Set(self, N.home, ref S[2286], M_world.P_148((Val)("storm"), 0d, (-8d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2287]), N.copy, ref S[2288], J.Get(self, N.home, ref S[2289]));
_ = J.Set(self, N.mode, ref S[2290], "fly");
_ = J.Set(self, N.down, ref S[2291], 0d);
_ = J.Set(self, N.shotT, ref S[2292], 2d);
_ = J.Set(self, N.ang, ref S[2293], 0d);
_ = J.Set(self, N.target, ref S[2294], Val.Null);
_ = J.Set(self, N.mat, ref S[2295], M_beasts.skin_7(J.O(L10, 15002367d, 659488d)));
Val g_421 = J.Set(self, N.bird, ref S[2296], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[2297]), N.add, ref S[2298], g_421);
_ = J.Set(self, N.wings, ref S[2302], J.Get(J.M(M_beasts.BEASTS_24, N.hawk, ref S[2299], g_421, J.Get(self, N.mat, ref S[2300])), N.wings, ref S[2301]));
_ = J.Set(self, N.spark, ref S[2303], M_fx.glowSprite_24((Val)(12572927d), 0.01d, 0.9d));
_ = J.M(g_421, N.add, ref S[2304], J.Get(self, N.spark, ref S[2305]));
_ = J.M(self, N.sleepPose, ref S[2306]);
return default(Val);
}
public static Val Thunderhawk_47_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2307]), N.copy, ref S[2308], J.Get(self, N.home, ref S[2309]));
_ = J.Set(J.Get(self, N.pos, ref S[2317]), N.y, ref S[2318], (M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[2311]), ref S[2312]), J.Zn(J.Get(self, N.home, ref S[2313]), ref S[2314]), (J.Yn(J.Get(self, N.home, ref S[2315]), ref S[2316]) + 5d)) + 0.9d));
_ = J.Set(self, N.mode, ref S[2319], "fly");
_ = J.Set(self, N.down, ref S[2320], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2321]), N.position, ref S[2322]), N.copy, ref S[2323], J.Get(self, N.pos, ref S[2324]));
_ = J.M(J.Get(J.Get(self, N.bird, ref S[2325]), N.rotation, ref S[2326]), N.set, ref S[2327], 0d, 0d, 0d);
_ = J.M(J.Get(self, N.wings, ref S[2328]), N.forEach, ref S[2329], J.F1((_121, w_422) => (Val)(J.Set(J.Get(w_422, N.rotation, ref S[2332]), N.z, ref S[2333], ((-J.N(J.Get(w_422, N.sd, ref S[2331]))) * 0.3d)))));
_ = J.Set(J.Get(self, N.obj, ref S[2336]), N.visible, ref S[2337], !J.T(J.Get(self, N.dead, ref S[2335])));
return default(Val);
}
public static Val Thunderhawk_47_get_open(Val self) { return (Val)((J.N(J.Get(self, N.down, ref S[2339])) > 0d));
}
public static Val Thunderhawk_47_close(Val self) { _ = J.Set(self, N.down, ref S[2341], Lib.Min(J.N(J.Get(self, N.down, ref S[2340])), 0.5d));
return default(Val);
}
public static Val Thunderhawk_47_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2342], J.X(J.Get(self, N.pos, ref S[2343]), ref S[2344]), (J.Yn(J.Get(self, N.pos, ref S[2345]), ref S[2346]) + 0.4d), J.Z(J.Get(self, N.pos, ref S[2347]), ref S[2348]));
}
public static Val Thunderhawk_47_update(Val self, Val dt_423) { Val p_426 = default(Val);
double flap_428 = default(double);
if (!J.T(J.M(self, N.tick, ref S[2349], dt_423))) { return default(Val);
}
Val G_424 = J.Get(self, N.G, ref S[2350]);
Val pl_425 = J.Get(G_424, N.player, ref S[2351]);
p_426 = J.Get(self, N.pos, ref S[2352]);
Val S_427 = J.Get(G_424, N.storm, ref S[2353]);
flap_428 = 6d;
if ((J.N(J.Get(self, N.down, ref S[2355])) > 0d)) { _ = J.Set(self, N.down, ref S[2357], (J.N(J.Get(self, N.down, ref S[2356])) - J.N(dt_423)));
_ = (flap_428 = 0d);
double gy_430 = M_world.groundAt_145(J.Xn(p_426, ref S[2358]), J.Zn(p_426, ref S[2359]), (J.Yn(p_426, ref S[2360]) + 2d));
_ = J.Set(p_426, N.y, ref S[2362], Lib.Max((gy_430 + 0.9d), (J.Yn(p_426, ref S[2361]) - (14d * J.N(dt_423)))));
_ = J.Set(J.Get(J.Get(self, N.bird, ref S[2365]), N.rotation, ref S[2366]), N.z, ref S[2367], 0.9d);
if ((J.N(J.Get(self, N.down, ref S[2369])) <= 0d)) { _ = J.Set(self, N.mode, ref S[2370], "fly");
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(self, N.ringOut, ref S[2371], p_426, 12572927d, 9d);
}
} else { _ = J.Set(J.Tmp(out Val t125, J.Get(J.Get(self, N.bird, ref S[2372]), N.rotation, ref S[2373])), N.z, ref S[2375], (J.Zn(t125, ref S[2374]) * 0.9d));
Val tc_431 = (J.NN(out Val t126, S_427) ? J.At(J.M(J.M(J.Get(t126, N.clouds, ref S[2376]), N.filter, ref S[2377], J.F1((_126, c_432) => (Val)(((J.Gn(c_432, N.thunder, ref S[2379]) > 0d) && (Lib.Hypot((J.Xn(J.Get(c_432, N.pos, ref S[2388]), ref S[2389]) - J.Xn(J.Get(self, N.home, ref S[2390]), ref S[2391])), (J.Zn(J.Get(c_432, N.pos, ref S[2392]), ref S[2393]) - J.Zn(J.Get(self, N.home, ref S[2394]), ref S[2395]))) < 40d))))), N.sort, ref S[2396], J.F2((_127, a_433, b_434) => (Val)((J.N(J.M(J.Get(a_433, N.pos, ref S[2397]), N.distanceTo, ref S[2398], p_426)) - J.N(J.M(J.Get(b_434, N.pos, ref S[2399]), N.distanceTo, ref S[2400], p_426)))))), 0d) : default(Val));
if (J.T(tc_431)) { if (!J.Eq(J.Get(self, N.mode, ref S[2401]), (Val)("seek"))) { _ = J.Set(self, N.mode, ref S[2402], "seek");
_ = J.M(J.Get(G_424, N.ui, ref S[2403]), N.hint, ref S[2404], "The Thunderhawk turns toward the thundercloud!", 4d);
}
_ = J.M(v3_30, N.subVectors, ref S[2405], J.Get(tc_431, N.pos, ref S[2406]), p_426);
double d_435 = J.N(J.M(v3_30, N.length, ref S[2407]));
_ = J.M(v3_30, N.setLength, ref S[2408], Lib.Min(d_435, (9d * J.N(dt_423))));
_ = J.M(p_426, N.add, ref S[2409], v3_30);
_ = (flap_428 = 12d);
if ((d_435 < 2.6d)) { _ = J.Set(tc_431, N.thunder, ref S[2410], 0d);
_ = J.Set(tc_431, N.wet, ref S[2411], 0d);
_ = J.M(S_427, N.zap, ref S[2412], J.Get(tc_431, N.pos, ref S[2413]), J.M(p_426, N.clone, ref S[2414]));
_ = J.Set(self, N.down, ref S[2415], 6.5d);
_ = J.Set(self, N.took, ref S[2416], 0d);
_ = J.Set(self, N.mode, ref S[2417], "down");
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_424, N.shake, ref S[2418], 0.5d);
_ = J.M(J.Get(G_424, N.ui, ref S[2419]), N.banner, ref S[2420], "struck by its own storm", "Now!", "It is down");
}
} else { _ = J.Set(self, N.mode, ref S[2421], "fly");
_ = J.Set(self, N.ang, ref S[2423], (J.Gn(self, N.ang, ref S[2422]) + (J.N(dt_423) * 0.6d)));
Val want_436 = J.M(v3_30, N.set, ref S[2424], (J.Xn(J.Get(pl_425, N.pos, ref S[2425]), ref S[2426]) + (Lib.Cos(J.Gn(self, N.ang, ref S[2427])) * 9d)), (J.Yn(J.Get(pl_425, N.pos, ref S[2428]), ref S[2429]) + 7d), (J.Zn(J.Get(pl_425, N.pos, ref S[2430]), ref S[2431]) + (Lib.Sin(J.Gn(self, N.ang, ref S[2432])) * 9d)));
double k_437 = Lib.Min(1d, (J.N(dt_423) * 1.2d));
_ = J.M(p_426, N.lerp, ref S[2433], want_436, k_437);
if ((J.Set(self, N.shotT, ref S[2437], (J.Gn(self, N.shotT, ref S[2436]) - J.N(dt_423))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2438], 2d);
_ = J.M(self, N.shoot, ref S[2439], J.M(p_426, N.clone, ref S[2440]), J.M(J.M(v3b_31, N.set, ref S[2441], J.X(J.Get(pl_425, N.pos, ref S[2442]), ref S[2443]), (J.Yn(J.Get(pl_425, N.pos, ref S[2444]), ref S[2445]) + 1d), J.Z(J.Get(pl_425, N.pos, ref S[2446]), ref S[2447])), N.clone, ref S[2448]), 13d, 12572927d);
}
}
}
double hp_429 = Lib.Hypot((J.Xn(p_426, ref S[2449]) - J.Xn(J.Get(self, N.home, ref S[2450]), ref S[2451])), (J.Zn(p_426, ref S[2452]) - J.Zn(J.Get(self, N.home, ref S[2453]), ref S[2454])));
if ((hp_429 > 34d)) { _ = J.Set(p_426, N.x, ref S[2460], (J.Xn(J.Get(self, N.home, ref S[2455]), ref S[2456]) + (((J.Xn(p_426, ref S[2457]) - J.Xn(J.Get(self, N.home, ref S[2458]), ref S[2459])) * 34d) / hp_429)));
_ = J.Set(p_426, N.z, ref S[2466], (J.Zn(J.Get(self, N.home, ref S[2461]), ref S[2462]) + (((J.Zn(p_426, ref S[2463]) - J.Zn(J.Get(self, N.home, ref S[2464]), ref S[2465])) * 34d) / hp_429)));
}
_ = J.M(J.Get(self, N.wings, ref S[2467]), N.forEach, ref S[2468], J.F1((_128, w_438) => (Val)(J.Set(J.Get(w_438, N.rotation, ref S[2472]), N.z, ref S[2473], ((-J.N(J.Get(w_438, N.sd, ref S[2470]))) * (J.T(flap_428) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[2471])) * flap_428)) * 0.6d) : 0.1d))))));
_ = J.Set(J.Get(J.Get(self, N.bird, ref S[2482]), N.rotation, ref S[2483]), N.y, ref S[2484], Lib.Atan2((J.Xn(J.Get(pl_425, N.pos, ref S[2476]), ref S[2477]) - J.Xn(p_426, ref S[2478])), (J.Zn(J.Get(pl_425, N.pos, ref S[2479]), ref S[2480]) - J.Zn(p_426, ref S[2481]))));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2485]), N.emissive, ref S[2486]), N.setHex, ref S[2487], ((J.Gn(self, N.hitT, ref S[2489]) > 0d) ? 6978218d : ((J.N(J.Get(self, N.down, ref S[2491])) > 0d) ? 2767466d : 659488d)));
_ = J.M(J.Get(J.Get(self, N.spark, ref S[2492]), N.scale, ref S[2493]), N.setScalar, ref S[2494], ((J.N(J.Get(self, N.down, ref S[2496])) > 0d) ? (3d + (Lib.Random() * 2d)) : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2497]), N.position, ref S[2498]), N.copy, ref S[2499], p_426);
if ((J.N(J.Get(self, N.down, ref S[2501])) > 0d)) { _ = J.M(self, N.touch, ref S[2502], 2d, 2d);
}
return default(Val);
}
public static Val Thunderhawk_47_fireAt(Val self, Val pos_439, Val r_440) { if ((!J.T(J.Get(self, N.awake, ref S[2503])) || (J.N(J.M(pos_439, N.distanceTo, ref S[2506], J.M(self, N.hitSphere, ref S[2507]))) > J.N(J.Add((Val)(2.4d), r_440))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[2508]))) { _ = J.M(self, N.hurt, ref S[2509], 1d, pos_439);
} else { _ = J.M(self, N.clang, ref S[2510], pos_439);
}
return (Val)(true);
}
public static Val Thunderhawk_47_waterAt(Val self, Val pos_441, Val r_442) { return J.M(self, N.fireAt, ref S[2511], pos_441, r_442);
}
public static Val Thunderhawk_47_gust(Val self, Val pl_443, Val f_444) { if ((!J.T(J.Get(self, N.awake, ref S[2512])) || !J.T(J.Get(self, N.open, ref S[2513])))) { return default(Val);
}
double dx_445 = (J.Xn(J.Get(self, N.pos, ref S[2514]), ref S[2515]) - J.Xn(J.Get(pl_443, N.pos, ref S[2516]), ref S[2517]));
double dz_446 = (J.Zn(J.Get(self, N.pos, ref S[2518]), ref S[2519]) - J.Zn(J.Get(pl_443, N.pos, ref S[2520]), ref S[2521]));
double d_447 = (J.T(out double t130, Lib.Hypot(dx_445, dz_446)) ? t130 : 1d);
if (((d_447 < 11d) && ((((dx_445 * J.Xn(f_444, ref S[2524])) + (dz_446 * J.Zn(f_444, ref S[2525]))) / d_447) > 0.6d))) { _ = J.M(self, N.hurt, ref S[2526], 1d, J.M(J.M(self, N.hitSphere, ref S[2527]), N.clone, ref S[2528]));
}
return default(Val);
}
public static Val Thunderhawk_47_pound(Val self, Val p_448) { if (((J.T(J.Get(self, N.awake, ref S[2529])) && J.T(J.Get(self, N.open, ref S[2530]))) && (Lib.Hypot((J.Xn(p_448, ref S[2537]) - J.Xn(J.Get(self, N.pos, ref S[2538]), ref S[2539])), (J.Zn(p_448, ref S[2540]) - J.Zn(J.Get(self, N.pos, ref S[2541]), ref S[2542]))) < 4.5d))) { _ = J.M(self, N.hurt, ref S[2543], 2d, J.M(J.M(self, N.hitSphere, ref S[2544]), N.clone, ref S[2545]));
}
return default(Val);
}
public static Val Thunderhawk_47_targets(Val self, Val consider_449) { if ((J.T(J.Get(self, N.awake, ref S[2546])) && J.T(J.Get(self, N.open, ref S[2547])))) { _ = J.C(consider_449, J.M(J.M(self, N.hitSphere, ref S[2548]), N.clone, ref S[2549]), 0.5d);
}
return default(Val);
}
public static Val Golem_49_ctor(Val self, Val G_450) { Val g_451 = default(Val);
_ = Guardian_36_ctor(self, G_450, "prism", "the Prism Golem", "prism", 8d, 8d);
_ = J.Set(self, N.fans, ref S[2550], true);
_ = J.Set(self, N.heartKey, ref S[2551], "heart17");
_ = J.Set(self, N.intro, ref S[2552], "It remembers every spell");
_ = J.Set(self, N.hint, ref S[2553], "It shrugs off the spell it remembers. Hit it with a different one each time.");
_ = J.Set(self, N.home, ref S[2554], M_world.P_148((Val)("prism"), 0d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2555]), N.copy, ref S[2556], J.Get(self, N.home, ref S[2557]));
_ = J.Set(self, N.kind, ref S[2558], "none");
_ = J.Set(self, N.shotT, ref S[2559], 2.5d);
_ = J.Set(self, N.walk, ref S[2560], 0d);
_ = J.Set(self, N.yaw, ref S[2561], 0d);
_ = J.Set(self, N.seen, ref S[2562], Lib.New_Set());
_ = J.Set(self, N.mat, ref S[2564], M_beasts.skin_7(J.O(L15, 3d, J.Get(GKIND_COL_48, N.none, ref S[2563]), 1050648d, true, 0.92d)));
g_451 = J.Get(self, N.obj, ref S[2565]);
Val add_452(Val geo_453, Val mat_454, double x_455, double y_456, double z_457, Val p135_5) { Val par_458 = J.Def(p135_5) ? p135_5 : g_451;
Val m_459 = (Val)new Three.Mesh(geo_453, mat_454);
_ = J.M(J.Get(m_459, N.position, ref S[2566]), N.set, ref S[2567], x_455, y_456, z_457);
_ = J.Set(m_459, N.castShadow, ref S[2568], true);
_ = J.M(par_458, N.add, ref S[2569], m_459);
return m_459;
}
{ Val q_460 = J.M(M_beasts.BEASTS_24, N.golem, ref S[2570], g_451, J.Get(self, N.mat, ref S[2571]));
_ = J.Set(self, N.legs, ref S[2573], J.Get(q_460, N.legs, ref S[2572]));
_ = J.Set(self, N.arms, ref S[2575], J.Get(q_460, N.arms, ref S[2574]));
_ = J.Set(self, N.body, ref S[2577], J.Get(q_460, N.body, ref S[2576]));
}
_ = J.Set(self, N.eye, ref S[2578], add_452((Val)new Three.SphereGeometry(0.22d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16777215d)), 0d, 6.85d, 0.8d, default(Val)));
_ = J.Set(self, N.glow, ref S[2579], M_fx.glowSprite_24((Val)(14731519d), 5d, 0.4d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[2582]), N.position, ref S[2583]), N.y, ref S[2584], 4.4d);
_ = J.M(g_451, N.add, ref S[2585], J.Get(self, N.glow, ref S[2586]));
_ = J.M(self, N.sleepPose, ref S[2587]);
return default(Val);
}
public static Val Golem_49_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2588]), N.copy, ref S[2589], J.Get(self, N.home, ref S[2590]));
_ = J.Set(J.Get(self, N.pos, ref S[2598]), N.y, ref S[2599], M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[2592]), ref S[2593]), J.Zn(J.Get(self, N.home, ref S[2594]), ref S[2595]), (J.Yn(J.Get(self, N.home, ref S[2596]), ref S[2597]) + 5d)));
_ = J.M(self, N.setKind, ref S[2600], "none");
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2601]), N.position, ref S[2602]), N.copy, ref S[2603], J.Get(self, N.pos, ref S[2604]));
_ = J.Set(J.Get(self, N.obj, ref S[2607]), N.visible, ref S[2608], !J.T(J.Get(self, N.dead, ref S[2606])));
return default(Val);
}
public static Val Golem_49_setKind(Val self, Val k_461) { _ = J.Set(self, N.kind, ref S[2609], k_461);
Val c_462 = J.GetK(GKIND_COL_48, k_461);
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2610]), N.color, ref S[2611]), N.setHex, ref S[2612], c_462);
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2613]), N.emissive, ref S[2614]), N.setHex, ref S[2615], (J.Eq(k_461, (Val)("none")) ? 1050648d : J.N(J.M(J.M((Val)new Three.Color(c_462), N.multiplyScalar, ref S[2616], 0.3d), N.getHex, ref S[2617]))));
_ = J.M(J.Get(J.Get(J.Get(self, N.glow, ref S[2618]), N.material, ref S[2619]), N.color, ref S[2620]), N.setHex, ref S[2621], c_462);
return default(Val);
}
public static Val Golem_49_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2622], J.X(J.Get(self, N.pos, ref S[2623]), ref S[2624]), (J.Yn(J.Get(self, N.pos, ref S[2625]), ref S[2626]) + 4.4d), J.Z(J.Get(self, N.pos, ref S[2627]), ref S[2628]));
}
public static Val Golem_49_hitBy(Val self, Val k_463, Val at_464) { if (!J.T(J.Get(self, N.awake, ref S[2629]))) { return default(Val);
}
if (J.Eq(k_463, J.Get(self, N.kind, ref S[2630]))) { _ = J.M(self, N.clang, ref S[2631], at_464);
return default(Val);
}
_ = J.M(self, N.setKind, ref S[2632], k_463);
_ = J.Set(self, N.took, ref S[2633], 0d);
_ = J.M(self, N.hurt, ref S[2634], 1d, at_464);
_ = J.M(J.Get(self, N.seen, ref S[2635]), N.add, ref S[2636], k_463);
if ((J.Gn(self, N.hp, ref S[2638]) > 0d)) { _ = M_fx.burst_22(at_464, J.O(L0, 30d, J.GetK(GKIND_COL_48, k_463), 7d, 0.6d, 0.5d));
if (J.Eq(J.Get(J.Get(self, N.seen, ref S[2639]), N.size, ref S[2640]), (Val)(1d))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[2641]), N.ui, ref S[2642]), N.hint, ref S[2643], "It cracked! Now it remembers that spell. Use a different one.", 5d);
}
}
return default(Val);
}
public static Val Golem_49_update(Val self, Val dt_465) { if (!J.T(J.M(self, N.tick, ref S[2644], dt_465))) { return default(Val);
}
Val G_466 = J.Get(self, N.G, ref S[2645]);
Val pl_467 = J.Get(G_466, N.player, ref S[2646]);
Val p_468 = J.Get(self, N.pos, ref S[2647]);
double dx_469 = (J.Xn(J.Get(pl_467, N.pos, ref S[2648]), ref S[2649]) - J.Xn(p_468, ref S[2650]));
double dz_470 = (J.Zn(J.Get(pl_467, N.pos, ref S[2651]), ref S[2652]) - J.Zn(p_468, ref S[2653]));
double d_471 = Lib.Hypot(dx_469, dz_470);
{ Arr t134 = J.It(J.Get(J.Get(G_466, N.spells, ref S[2654]), N.pillars, ref S[2655])); for (int it134 = 0; it134 < t134.n; it134++) { Val q_473 = t134.a[it134];
{ if (((J.Gn(q_473, N.life, ref S[2657]) > 0d) && !J.T(J.Get(q_473, N.golemSeen, ref S[2658])))) { _ = J.Set(q_473, N.golemSeen, ref S[2659], true);
if ((Lib.Hypot((J.Xn(q_473, ref S[2665]) - J.Xn(p_468, ref S[2666])), (J.Zn(q_473, ref S[2667]) - J.Zn(p_468, ref S[2668]))) < (J.Gn(q_473, N.r, ref S[2669]) + 2.2d))) { _ = J.M(self, N.hitBy, ref S[2670], "stone", J.M(J.M(self, N.hitSphere, ref S[2671]), N.clone, ref S[2672]));
_ = J.Set(p_468, N.y, ref S[2674], (J.Yn(p_468, ref S[2673]) + 1d));
}
}
} } }
_ = J.Set(self, N.yaw, ref S[2675], Lib.Atan2(dx_469, dz_470));
if ((d_471 > 5d)) { double sp_474 = (1.8d * J.N(dt_465));
_ = J.Set(p_468, N.x, ref S[2677], (J.Xn(p_468, ref S[2676]) + ((dx_469 / d_471) * sp_474)));
_ = J.Set(p_468, N.z, ref S[2679], (J.Zn(p_468, ref S[2678]) + ((dz_470 / d_471) * sp_474)));
_ = J.Set(self, N.walk, ref S[2681], J.Add(J.Get(self, N.walk, ref S[2680]), (Val)((J.N(dt_465) * 4d))));
}
double hp_472 = Lib.Hypot((J.Xn(p_468, ref S[2682]) - J.Xn(J.Get(self, N.home, ref S[2683]), ref S[2684])), (J.Zn(p_468, ref S[2685]) - J.Zn(J.Get(self, N.home, ref S[2686]), ref S[2687])));
if ((hp_472 > 20d)) { _ = J.Set(p_468, N.x, ref S[2693], (J.Xn(J.Get(self, N.home, ref S[2688]), ref S[2689]) + (((J.Xn(p_468, ref S[2690]) - J.Xn(J.Get(self, N.home, ref S[2691]), ref S[2692])) * 20d) / hp_472)));
_ = J.Set(p_468, N.z, ref S[2699], (J.Zn(J.Get(self, N.home, ref S[2694]), ref S[2695]) + (((J.Zn(p_468, ref S[2696]) - J.Zn(J.Get(self, N.home, ref S[2697]), ref S[2698])) * 20d) / hp_472)));
}
_ = J.Set(p_468, N.y, ref S[2703], M_world.groundAt_145(J.Xn(p_468, ref S[2700]), J.Zn(p_468, ref S[2701]), (J.Yn(p_468, ref S[2702]) + 3d)));
if ((J.Set(self, N.shotT, ref S[2707], (J.Gn(self, N.shotT, ref S[2706]) - J.N(dt_465))) <= 0d)) { Val k_475 = J.Get(self, N.kind, ref S[2708]);
Val from_476 = J.M(J.M(J.M(self, N.hitSphere, ref S[2709]), N.clone, ref S[2710]), N.setY, ref S[2711], (J.Yn(p_468, ref S[2712]) + 7d));
Val to_477 = J.M(v3_30, N.set, ref S[2713], (J.Xn(J.Get(pl_467, N.pos, ref S[2714]), ref S[2715]) + (J.Xn(J.Get(pl_467, N.vel, ref S[2716]), ref S[2717]) * 0.3d)), (J.Yn(J.Get(pl_467, N.pos, ref S[2718]), ref S[2719]) + 1d), (J.Zn(J.Get(pl_467, N.pos, ref S[2720]), ref S[2721]) + (J.Zn(J.Get(pl_467, N.vel, ref S[2722]), ref S[2723]) * 0.3d)));
if (J.Eq(k_475, (Val)("stone"))) { _ = J.Set(self, N.shotT, ref S[2724], 3d);
_ = J.M(self, N.ringOut, ref S[2725], p_468, J.Get(GKIND_COL_48, N.stone, ref S[2726]), 8d);
} else if (J.Eq(k_475, (Val)("wind"))) { _ = J.Set(self, N.shotT, ref S[2727], 2.6d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
if ((d_471 < 14d)) { _ = J.Set(J.Tmp(out Val t135, J.Get(pl_467, N.vel, ref S[2728])), N.x, ref S[2730], (J.Xn(t135, ref S[2729]) + ((dx_469 / (J.T(out double t136, d_471) ? t136 : 1d)) * 16d)));
_ = J.Set(J.Tmp(out Val t137, J.Get(pl_467, N.vel, ref S[2731])), N.z, ref S[2733], (J.Zn(t137, ref S[2732]) + ((dz_470 / (J.T(out double t138, d_471) ? t138 : 1d)) * 16d)));
_ = J.Set(J.Get(pl_467, N.vel, ref S[2737]), N.y, ref S[2738], Lib.Max(J.Yn(J.Get(pl_467, N.vel, ref S[2735]), ref S[2736]), 6d));
_ = M_fx.burst_22(J.Get(pl_467, N.pos, ref S[2739]), J.O(L0, 24d, J.Get(GKIND_COL_48, N.wind, ref S[2740]), 6d, 0.5d, 0.4d));
}
} else if (J.Eq(k_475, (Val)("water"))) { _ = J.Set(self, N.shotT, ref S[2741], 2.2d);
{ Arr t140 = (kept135 ??= J.It(J.A((-0.25d), 0d, 0.25d))); for (int it140 = 0; it140 < t140.n; it140++) { Val o_478 = t140.a[it140];
{ _ = J.M(self, N.shoot, ref S[2742], from_476, J.M(J.M(to_477, N.clone, ref S[2743]), N.add, ref S[2744], J.M(v3b_31, N.set, ref S[2745], ((Lib.Cos(J.Gn(self, N.yaw, ref S[2746])) * J.N(o_478)) * d_471), 0d, (((-Lib.Sin(J.Gn(self, N.yaw, ref S[2747]))) * J.N(o_478)) * d_471))), 12d, J.Get(GKIND_COL_48, N.water, ref S[2748]), 0.5d);
} } }
} else { _ = J.Set(self, N.shotT, ref S[2749], (J.Eq(k_475, (Val)("fire")) ? 1.6d : 2.4d));
_ = J.M(self, N.shoot, ref S[2750], from_476, to_477, 14d, J.GetK(GKIND_COL_48, k_475));
}


}
_ = J.M(J.Get(self, N.legs, ref S[2751]), N.forEach, ref S[2752], J.F2((_141, l_479, i_480) => { _ = J.Set(J.Get(l_479, N.rotation, ref S[2755]), N.x, ref S[2756], (Lib.Sin(J.N(J.Add(J.Get(self, N.walk, ref S[2754]), (Val)((J.N(i_480) * Math.PI))))) * 0.4d));
return default(Val);
}));
_ = J.M(J.Get(self, N.arms, ref S[2757]), N.forEach, ref S[2758], J.F2((_142, a_481, i_482) => { _ = J.Set(J.Get(a_481, N.rotation, ref S[2761]), N.x, ref S[2762], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2760])) * 2d)), i_482))) * 0.3d));
return default(Val);
}));
_ = J.Set(J.Tmp(out Val t143, J.Get(J.Get(self, N.body, ref S[2763]), N.rotation, ref S[2764])), N.y, ref S[2766], (J.Yn(t143, ref S[2765]) + (J.N(dt_465) * 0.6d)));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2767]), N.emissive, ref S[2768]), N.setHex, ref S[2769], ((J.Gn(self, N.hitT, ref S[2771]) > 0d) ? 16777215d : (J.Eq(J.Get(self, N.kind, ref S[2772]), (Val)("none")) ? 1050648d : J.N(J.M(J.M((Val)new Three.Color(J.GetK(GKIND_COL_48, J.Get(self, N.kind, ref S[2773]))), N.multiplyScalar, ref S[2774], 0.3d), N.getHex, ref S[2775])))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2776]), N.position, ref S[2777]), N.copy, ref S[2778], p_468);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2782]), N.rotation, ref S[2783]), N.y, ref S[2784], J.Get(self, N.yaw, ref S[2781]));
_ = J.M(self, N.touch, ref S[2785], 2.2d, 8d);
return default(Val);
}
public static Val Golem_49_fireAt(Val self, Val pos_483, Val r_484) { if ((!J.T(J.Get(self, N.awake, ref S[2786])) || (J.N(J.M(pos_483, N.distanceTo, ref S[2789], J.M(self, N.hitSphere, ref S[2790]))) > J.N(J.Add((Val)(2.6d), r_484))))) { return (Val)(false);
}
_ = J.M(self, N.hitBy, ref S[2791], "fire", pos_483);
return (Val)(true);
}
public static Val Golem_49_waterAt(Val self, Val pos_485, Val r_486) { if ((!J.T(J.Get(self, N.awake, ref S[2792])) || (J.N(J.M(pos_485, N.distanceTo, ref S[2795], J.M(self, N.hitSphere, ref S[2796]))) > J.N(J.Add((Val)(2.6d), r_486))))) { return (Val)(false);
}
_ = J.M(self, N.hitBy, ref S[2797], "water", pos_485);
return (Val)(true);
}
public static Val Golem_49_gust(Val self, Val pl_487, Val f_488) { if (!J.T(J.Get(self, N.awake, ref S[2798]))) { return default(Val);
}
double dx_489 = (J.Xn(J.Get(self, N.pos, ref S[2799]), ref S[2800]) - J.Xn(J.Get(pl_487, N.pos, ref S[2801]), ref S[2802]));
double dz_490 = (J.Zn(J.Get(self, N.pos, ref S[2803]), ref S[2804]) - J.Zn(J.Get(pl_487, N.pos, ref S[2805]), ref S[2806]));
double d_491 = (J.T(out double t145, Lib.Hypot(dx_489, dz_490)) ? t145 : 1d);
if (((d_491 < 12d) && ((((dx_489 * J.Xn(f_488, ref S[2809])) + (dz_490 * J.Zn(f_488, ref S[2810]))) / d_491) > 0.6d))) { _ = J.M(self, N.hitBy, ref S[2811], "wind", J.M(J.M(self, N.hitSphere, ref S[2812]), N.clone, ref S[2813]));
}
return default(Val);
}
public static Val Golem_49_solidHit(Val self, Val pos_492) { return (J.T(out Val t146, J.Get(self, N.awake, ref S[2814])) ? (Val)((J.N(J.M(pos_492, N.distanceTo, ref S[2817], J.M(self, N.hitSphere, ref S[2818]))) < 2.2d)) : t146);
}
public static Val Golem_49_targets(Val self, Val consider_493) { if (J.T(J.Get(self, N.awake, ref S[2819]))) { _ = J.C(consider_493, J.M(J.M(self, N.hitSphere, ref S[2820]), N.clone, ref S[2821]), 0.5d);
}
return default(Val);
}
public static Val Choir_50_ctor(Val self, Val G_494) { _ = Guardian_36_ctor(self, G_494, "echo", "the Hollow Choir", "echo", 6d, 6d);
_ = J.Set(self, N.heartKey, ref S[2822], "heart18");
_ = J.Set(self, N.intro, ref S[2823], "It sings away every blow");
_ = J.Set(self, N.hint, ref S[2824], "It sings away a single hit. Strike it twice at the same moment: cast from an echo stone, then again as the echo fires.");
_ = J.Set(self, N.home, ref S[2825], M_world.P_148((Val)("echo"), 0d, (-10d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[2826]), N.copy, ref S[2827], J.Get(self, N.home, ref S[2828]));
_ = J.Set(self, N.lastHit, ref S[2829], (-9d));
_ = J.Set(self, N.shotT, ref S[2830], 2.5d);
_ = J.Set(self, N.ringT, ref S[2831], 5d);
_ = J.Set(self, N.ang, ref S[2832], 0d);
_ = J.Set(self, N.maskM, ref S[2833], M_beasts.skin_7(J.O(L16, 3d, 1714726d)));
_ = J.Set(self, N.masks, ref S[2841], J.M(J.A(0d, 1d, 2d), N.map, ref S[2834], J.F1((_149, k_495) => { Val g_496 = J.M(M_beasts.BEASTS_24, N.choir, ref S[2835], J.Get(self, N.obj, ref S[2836]), J.Get(self, N.maskM, ref S[2837]), k_495);
_ = J.Set(J.Get(g_496, N.userData, ref S[2839]), N.k, ref S[2840], k_495);
return g_496;
})));
_ = J.Set(self, N.core, ref S[2842], (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.7d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10154200d))));
_ = J.M(J.Get(self, N.obj, ref S[2843]), N.add, ref S[2844], J.Get(self, N.core, ref S[2845]));
_ = J.Set(self, N.halo, ref S[2846], M_fx.glowSprite_24((Val)(10154200d), 5d, 0.5d));
_ = J.M(J.Get(self, N.obj, ref S[2847]), N.add, ref S[2848], J.Get(self, N.halo, ref S[2849]));
_ = J.M(self, N.sleepPose, ref S[2850]);
return default(Val);
}
public static Val Choir_50_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[2851]), N.copy, ref S[2852], J.Get(self, N.home, ref S[2853]));
_ = J.Set(J.Get(self, N.pos, ref S[2861]), N.y, ref S[2862], (M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[2855]), ref S[2856]), J.Zn(J.Get(self, N.home, ref S[2857]), ref S[2858]), (J.Yn(J.Get(self, N.home, ref S[2859]), ref S[2860]) + 5d)) + 2.2d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2863]), N.position, ref S[2864]), N.copy, ref S[2865], J.Get(self, N.pos, ref S[2866]));
_ = J.Set(J.Get(self, N.obj, ref S[2869]), N.visible, ref S[2870], !J.T(J.Get(self, N.dead, ref S[2868])));
_ = J.M(self, N.place, ref S[2871], 0d);
return default(Val);
}
public static Val Choir_50_place(Val self, Val spread_497) { _ = J.M(J.Get(self, N.masks, ref S[2872]), N.forEach, ref S[2873], J.F2((_152, g_498, k_499) => { double a_500 = (J.Gn(self, N.ang, ref S[2874]) + (J.N(k_499) * 2.094d));
_ = J.M(J.Get(g_498, N.position, ref S[2875]), N.set, ref S[2876], (Lib.Cos(a_500) * J.N(J.Add((Val)(1.6d), spread_497))), (1.6d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2877])) * 2d)), k_499))) * 0.3d)), (Lib.Sin(a_500) * J.N(J.Add((Val)(1.6d), spread_497))));
_ = J.Set(J.Get(g_498, N.rotation, ref S[2879]), N.y, ref S[2880], Lib.Atan2(Lib.Cos(a_500), Lib.Sin(a_500)));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.core, ref S[2883]), N.position, ref S[2884]), N.y, ref S[2885], 1.6d);
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[2888]), N.position, ref S[2889]), N.y, ref S[2890], 1.6d);
return default(Val);
}
public static Val Choir_50_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[2891], J.X(J.Get(self, N.pos, ref S[2892]), ref S[2893]), (J.Yn(J.Get(self, N.pos, ref S[2894]), ref S[2895]) + 1.6d), J.Z(J.Get(self, N.pos, ref S[2896]), ref S[2897]));
}
public static Val Choir_50_strike(Val self, Val at_501, Val p154_1) { Val n_502 = J.Def(p154_1) ? p154_1 : (Val)(1d);
if (!J.T(J.Get(self, N.awake, ref S[2898]))) { return default(Val);
}
Val t_503 = J.Get(J.Get(self, N.G, ref S[2899]), N.time, ref S[2900]);
double d_504 = (J.N(t_503) - J.N(J.Get(self, N.lastHit, ref S[2901])));
_ = J.Set(self, N.lastHit, ref S[2902], t_503);
if ((d_504 < 0.3d)) { _ = J.Set(self, N.took, ref S[2903], 0d);
_ = J.M(self, N.hurt, ref S[2904], 1d, at_501);
_ = J.Set(self, N.lastHit, ref S[2905], (-9d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[2906]), N.ui, ref S[2907]), N.hint, ref S[2908], "Two at once: it cracks!", 3d);
} else { _ = J.M(self, N.clang, ref S[2909], at_501, n_502);
_ = M_fx.burst_22(at_501, J.O(L0, 16d, 10154200d, 5d, 0.5d, 0.4d));
}
return default(Val);
}
public static Val Choir_50_update(Val self, Val dt_505) { if (!J.T(J.M(self, N.tick, ref S[2910], dt_505))) { _ = J.Set(self, N.ang, ref S[2912], (J.Gn(self, N.ang, ref S[2911]) + (J.N(dt_505) * 0.4d)));
if (!J.T(J.Get(self, N.dead, ref S[2913]))) { _ = J.M(self, N.place, ref S[2914], 0d);
}
return default(Val);
}
Val G_506 = J.Get(self, N.G, ref S[2915]);
Val pl_507 = J.Get(G_506, N.player, ref S[2916]);
Val p_508 = J.Get(self, N.pos, ref S[2917]);
_ = J.Set(self, N.ang, ref S[2919], (J.Gn(self, N.ang, ref S[2918]) + (J.N(dt_505) * 1.2d)));
double dx_509 = (J.Xn(J.Get(pl_507, N.pos, ref S[2920]), ref S[2921]) - J.Xn(p_508, ref S[2922]));
double dz_510 = (J.Zn(J.Get(pl_507, N.pos, ref S[2923]), ref S[2924]) - J.Zn(p_508, ref S[2925]));
double d_511 = Lib.Hypot(dx_509, dz_510);
if ((d_511 > 6d)) { _ = J.Set(p_508, N.x, ref S[2927], (J.Xn(p_508, ref S[2926]) + (((dx_509 / d_511) * 1.4d) * J.N(dt_505))));
_ = J.Set(p_508, N.z, ref S[2929], (J.Zn(p_508, ref S[2928]) + (((dz_510 / d_511) * 1.4d) * J.N(dt_505))));
}
double hp_512 = Lib.Hypot((J.Xn(p_508, ref S[2930]) - J.Xn(J.Get(self, N.home, ref S[2931]), ref S[2932])), (J.Zn(p_508, ref S[2933]) - J.Zn(J.Get(self, N.home, ref S[2934]), ref S[2935])));
if ((hp_512 > 14d)) { _ = J.Set(p_508, N.x, ref S[2941], (J.Xn(J.Get(self, N.home, ref S[2936]), ref S[2937]) + (((J.Xn(p_508, ref S[2938]) - J.Xn(J.Get(self, N.home, ref S[2939]), ref S[2940])) * 14d) / hp_512)));
_ = J.Set(p_508, N.z, ref S[2947], (J.Zn(J.Get(self, N.home, ref S[2942]), ref S[2943]) + (((J.Zn(p_508, ref S[2944]) - J.Zn(J.Get(self, N.home, ref S[2945]), ref S[2946])) * 14d) / hp_512)));
}
_ = J.Set(p_508, N.y, ref S[2953], (J.Yn(p_508, ref S[2948]) + (((M_world.groundAt_145(J.Xn(p_508, ref S[2949]), J.Zn(p_508, ref S[2950]), (J.Yn(p_508, ref S[2951]) + 3d)) + 2.2d) - J.Yn(p_508, ref S[2952])) * Lib.Min(1d, (J.N(dt_505) * 3d)))));
if ((J.Set(self, N.shotT, ref S[2957], (J.Gn(self, N.shotT, ref S[2956]) - J.N(dt_505))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[2958], 2.4d);
Val from_513 = J.M(J.M(self, N.hitSphere, ref S[2959]), N.clone, ref S[2960]);
_ = J.M(self, N.shoot, ref S[2961], from_513, J.M(v3_30, N.set, ref S[2962], (J.Xn(J.Get(pl_507, N.pos, ref S[2963]), ref S[2964]) + (J.Xn(J.Get(pl_507, N.vel, ref S[2965]), ref S[2966]) * 0.4d)), (J.Yn(J.Get(pl_507, N.pos, ref S[2967]), ref S[2968]) + 1d), (J.Zn(J.Get(pl_507, N.pos, ref S[2969]), ref S[2970]) + (J.Zn(J.Get(pl_507, N.vel, ref S[2971]), ref S[2972]) * 0.4d))), 12d, 10154200d);
}
if ((J.Set(self, N.ringT, ref S[2976], (J.N(J.Get(self, N.ringT, ref S[2975])) - J.N(dt_505))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[2977], 6d);
_ = J.M(self, N.ringOut, ref S[2978], J.M(J.M(p_508, N.clone, ref S[2979]), N.setY, ref S[2980], M_world.groundAt_145(J.Xn(p_508, ref S[2981]), J.Zn(p_508, ref S[2982]), J.Yn(p_508, ref S[2983]))), 10154200d, 8d);
}
_ = J.M(self, N.place, ref S[2984], ((J.Gn(self, N.hitT, ref S[2986]) > 0d) ? 0.8d : 0d));
_ = J.M(J.Get(J.Get(self, N.maskM, ref S[2987]), N.emissive, ref S[2988]), N.setHex, ref S[2989], ((J.Gn(self, N.hitT, ref S[2991]) > 0d) ? 6982272d : 1714726d));
_ = J.Set(J.Tmp(out Val t153, J.Get(J.Get(self, N.core, ref S[2992]), N.rotation, ref S[2993])), N.y, ref S[2995], (J.Yn(t153, ref S[2994]) + (J.N(dt_505) * 2d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2996]), N.position, ref S[2997]), N.copy, ref S[2998], p_508);
_ = J.M(self, N.touch, ref S[2999], 1.6d, 3.4d);
return default(Val);
}
public static Val Choir_50_fireAt(Val self, Val pos_514, Val r_515) { if ((!J.T(J.Get(self, N.awake, ref S[3000])) || (J.N(J.M(pos_514, N.distanceTo, ref S[3003], J.M(self, N.hitSphere, ref S[3004]))) > J.N(J.Add((Val)(2.6d), r_515))))) { return (Val)(false);
}
_ = J.M(self, N.strike, ref S[3005], J.M(pos_514, N.clone, ref S[3006]));
return (Val)(true);
}
public static Val Choir_50_waterAt(Val self, Val pos_516, Val r_517) { return J.M(self, N.fireAt, ref S[3007], pos_516, r_517);
}
public static Val Choir_50_gust(Val self, Val pl_518, Val f_519) { if (!J.T(J.Get(self, N.awake, ref S[3008]))) { return default(Val);
}
double dx_520 = (J.Xn(J.Get(self, N.pos, ref S[3009]), ref S[3010]) - J.Xn(J.Get(pl_518, N.pos, ref S[3011]), ref S[3012]));
double dz_521 = (J.Zn(J.Get(self, N.pos, ref S[3013]), ref S[3014]) - J.Zn(J.Get(pl_518, N.pos, ref S[3015]), ref S[3016]));
double d_522 = (J.T(out double t154, Lib.Hypot(dx_520, dz_521)) ? t154 : 1d);
if (((d_522 < 12d) && ((((dx_520 * J.Xn(f_519, ref S[3019])) + (dz_521 * J.Zn(f_519, ref S[3020]))) / d_522) > 0.6d))) { _ = J.M(self, N.strike, ref S[3021], J.M(J.M(self, N.hitSphere, ref S[3022]), N.clone, ref S[3023]));
}
return default(Val);
}
public static Val Choir_50_solidHit(Val self, Val pos_523) { return (J.T(out Val t155, J.Get(self, N.awake, ref S[3024])) ? (Val)((J.N(J.M(pos_523, N.distanceTo, ref S[3027], J.M(self, N.hitSphere, ref S[3028]))) < 2d)) : t155);
}
public static Val Choir_50_targets(Val self, Val consider_524) { if (J.T(J.Get(self, N.awake, ref S[3029]))) { _ = J.C(consider_524, J.M(J.M(self, N.hitSphere, ref S[3030]), N.clone, ref S[3031]), 0.5d);
}
return default(Val);
}
public static Val Sporeking_51_ctor(Val self, Val G_525) { _ = Guardian_36_ctor(self, G_525, "cap", "the Sporeking", "cap", 8d, 3d);
_ = J.Set(self, N.fans, ref S[3032], true);
_ = J.Set(self, N.heartKey, ref S[3033], "heart19");
_ = J.Set(self, N.intro, ref S[3034], "Its cap is its crown");
_ = J.Set(self, N.hint, ref S[3035], "Its cap turns every blow. Burn it down with ember, then strike its bare head.");
_ = J.Set(self, N.home, ref S[3036], M_world.P_148((Val)("cap"), 0d, (-10d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[3037]), N.copy, ref S[3038], J.Get(self, N.home, ref S[3039]));
_ = J.Set(self, N.size, ref S[3040], 3d);
_ = J.Set(self, N.bare, ref S[3041], 0d);
_ = J.Set(self, N.burnT, ref S[3042], 0d);
_ = J.Set(self, N.hopT, ref S[3043], 2d);
_ = J.Set(self, N.vy, ref S[3044], 0d);
_ = J.Set(self, N.air, ref S[3045], false);
_ = J.Set(self, N.shotT, ref S[3046], 3d);
_ = J.Set(self, N.k, ref S[3047], 3d);
_ = J.Set(self, N.capM, ref S[3048], M_beasts.skin_7(J.O(L16, 2d, 1704968d)));
{ Val q_526 = J.M(M_beasts.BEASTS_24, N.sporeking, ref S[3049], J.Get(self, N.obj, ref S[3050]), M_beasts.skin_7(J.O(L17, 2d)), J.Get(self, N.capM, ref S[3051]));
_ = J.Set(self, N.stalk, ref S[3054], J.Set(self, N.head, ref S[3053], J.Get(q_526, N.stalk, ref S[3052])));
_ = J.Set(self, N.capMesh, ref S[3056], J.Get(q_526, N.capMesh, ref S[3055]));
}
_ = J.Set(self, N.plat, ref S[3057], J.O(L18, 0d, 0d, 2d, (-999d), (-1000d), true, 20d));
_ = J.M(J.Get(G_525, N.platforms, ref S[3058]), N.push, ref S[3059], J.Get(self, N.plat, ref S[3060]));
_ = J.M(self, N.sleepPose, ref S[3061]);
return default(Val);
}
public static Val Sporeking_51_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[3062]), N.copy, ref S[3063], J.Get(self, N.home, ref S[3064]));
_ = J.Set(J.Get(self, N.pos, ref S[3072]), N.y, ref S[3073], M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[3066]), ref S[3067]), J.Zn(J.Get(self, N.home, ref S[3068]), ref S[3069]), (J.Yn(J.Get(self, N.home, ref S[3070]), ref S[3071]) + 5d)));
_ = J.Set(self, N.size, ref S[3074], 3d);
_ = J.Set(self, N.bare, ref S[3075], 0d);
_ = J.Set(self, N.k, ref S[3076], 3d);
_ = J.Set(self, N.air, ref S[3077], false);
_ = J.Set(self, N.vy, ref S[3078], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3079]), N.position, ref S[3080]), N.copy, ref S[3081], J.Get(self, N.pos, ref S[3082]));
_ = J.Set(J.Get(self, N.obj, ref S[3085]), N.visible, ref S[3086], !J.T(J.Get(self, N.dead, ref S[3084])));
_ = J.Set(J.Get(self, N.plat, ref S[3088]), N.solid, ref S[3089], false);
_ = J.Set(J.Get(self, N.plat, ref S[3091]), N.top, ref S[3092], (-999d));
return default(Val);
}
public static Val Sporeking_51_get_open(Val self) { return (Val)((J.N(J.Get(self, N.bare, ref S[3094])) > 0d));
}
public static Val Sporeking_51_close(Val self) { _ = J.Set(self, N.bare, ref S[3096], Lib.Min(J.N(J.Get(self, N.bare, ref S[3095])), 0.3d));
return default(Val);
}
public static Val Sporeking_51_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3097], J.X(J.Get(self, N.pos, ref S[3098]), ref S[3099]), (J.Yn(J.Get(self, N.pos, ref S[3100]), ref S[3101]) + 3d), J.Z(J.Get(self, N.pos, ref S[3102]), ref S[3103]));
}
public static Val Sporeking_51_burn(Val self, Val at_527) { if (((J.Gn(self, N.burnT, ref S[3105]) > 0d) || J.Eq(J.Get(self, N.size, ref S[3106]), (Val)(0d)))) { return default(Val);
}
_ = J.Set(self, N.burnT, ref S[3107], 0.5d);
_ = (J.N(J.Set(self, N.size, ref S[3109], J.N(J.Get(self, N.size, ref S[3108])) - 1d)) + 1d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(at_527, J.O(L1, 30d, 16742960d, 6d, 0.6d, 0.5d, 2d));
if (J.Eq(J.Get(self, N.size, ref S[3110]), (Val)(0d))) { _ = J.Set(self, N.bare, ref S[3111], 5d);
_ = J.Set(self, N.took, ref S[3112], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[3113]), N.ui, ref S[3114]), N.banner, ref S[3115], "its cap is gone", "Now!", "Strike its bare head");
}
return default(Val);
}
public static Val Sporeking_51_update(Val self, Val dt_528) { if (!J.T(J.M(self, N.tick, ref S[3116], dt_528))) { if (!J.T(J.Get(self, N.dead, ref S[3117]))) { _ = J.Set(J.Get(self, N.plat, ref S[3119]), N.solid, ref S[3120], false);
_ = J.Set(J.Get(self, N.plat, ref S[3122]), N.top, ref S[3123], (-999d));
}
return default(Val);
}
Val G_529 = J.Get(self, N.G, ref S[3124]);
Val pl_530 = J.Get(G_529, N.player, ref S[3125]);
Val p_531 = J.Get(self, N.pos, ref S[3126]);
_ = J.Set(self, N.burnT, ref S[3128], (J.Gn(self, N.burnT, ref S[3127]) - J.N(dt_528)));
if ((J.N(J.Get(self, N.bare, ref S[3130])) > 0d)) { _ = J.Set(self, N.bare, ref S[3132], (J.N(J.Get(self, N.bare, ref S[3131])) - J.N(dt_528)));
if ((J.N(J.Get(self, N.bare, ref S[3134])) <= 0d)) { _ = J.Set(self, N.size, ref S[3135], 3d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = J.M(self, N.ringOut, ref S[3136], p_531, 14196991d, 9d);
}
} else { double gy_534 = M_world.groundAt_145(J.Xn(p_531, ref S[3137]), J.Zn(p_531, ref S[3138]), (J.Yn(p_531, ref S[3139]) + 3d));
if ((!J.T(J.Get(self, N.air, ref S[3140])) && (J.Set(self, N.hopT, ref S[3144], (J.Gn(self, N.hopT, ref S[3143]) - J.N(dt_528))) <= 0d))) { _ = J.Set(self, N.hopT, ref S[3145], 2.6d);
_ = J.Set(self, N.air, ref S[3146], true);
_ = J.Set(self, N.vy, ref S[3147], 13d);
double dx_535 = (J.Xn(J.Get(pl_530, N.pos, ref S[3148]), ref S[3149]) - J.Xn(p_531, ref S[3150]));
double dz_536 = (J.Zn(J.Get(pl_530, N.pos, ref S[3151]), ref S[3152]) - J.Zn(p_531, ref S[3153]));
double d_537 = (J.T(out double t162, Lib.Hypot(dx_535, dz_536)) ? t162 : 1d);
_ = J.Set(self, N.hv, ref S[3154], J.O(L19, ((dx_535 / d_537) * Lib.Min(7d, (d_537 / 1.6d))), ((dz_536 / d_537) * Lib.Min(7d, (d_537 / 1.6d)))));
}
if (J.T(J.Get(self, N.air, ref S[3155]))) { _ = J.Set(self, N.vy, ref S[3157], (J.N(J.Get(self, N.vy, ref S[3156])) - (22d * J.N(dt_528))));
_ = J.Set(p_531, N.x, ref S[3161], (J.Xn(p_531, ref S[3158]) + (J.Xn(J.Get(self, N.hv, ref S[3159]), ref S[3160]) * J.N(dt_528))));
_ = J.Set(p_531, N.z, ref S[3165], (J.Zn(p_531, ref S[3162]) + (J.Zn(J.Get(self, N.hv, ref S[3163]), ref S[3164]) * J.N(dt_528))));
_ = J.Set(p_531, N.y, ref S[3168], (J.Yn(p_531, ref S[3166]) + (J.N(J.Get(self, N.vy, ref S[3167])) * J.N(dt_528))));
double g2_538 = M_world.groundAt_145(J.Xn(p_531, ref S[3169]), J.Zn(p_531, ref S[3170]), (J.Yn(p_531, ref S[3171]) + 3d));
if (((J.Yn(p_531, ref S[3173]) <= g2_538) && (J.N(J.Get(self, N.vy, ref S[3175])) < 0d))) { _ = J.Set(p_531, N.y, ref S[3176], g2_538);
_ = J.Set(self, N.air, ref S[3177], false);
_ = J.M(self, N.ringOut, ref S[3178], p_531, 14196991d, 8d);
_ = J.M(G_529, N.shake, ref S[3179], 0.3d);
}
} else { _ = J.Set(p_531, N.y, ref S[3180], gy_534);
}
if ((J.Set(self, N.shotT, ref S[3184], (J.Gn(self, N.shotT, ref S[3183]) - J.N(dt_528))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[3185], 3d);
{ Arr t163 = (kept136 ??= J.It(J.A((-0.3d), 0d, 0.3d))); for (int it163 = 0; it163 < t163.n; it163++) { Val a_539 = t163.a[it163];
{ double dx_540 = (J.Xn(J.Get(pl_530, N.pos, ref S[3186]), ref S[3187]) - J.Xn(p_531, ref S[3188]));
double dz_541 = (J.Zn(J.Get(pl_530, N.pos, ref S[3189]), ref S[3190]) - J.Zn(p_531, ref S[3191]));
double c_542 = Lib.Cos(J.N(a_539));
double sn_543 = Lib.Sin(J.N(a_539));
_ = J.M(self, N.shoot, ref S[3192], J.M(J.M(J.M(self, N.hitSphere, ref S[3193]), N.clone, ref S[3194]), N.setY, ref S[3195], (J.Yn(p_531, ref S[3196]) + 4d)), J.M(v3_30, N.set, ref S[3197], (J.Xn(p_531, ref S[3198]) + ((dx_540 * c_542) - (dz_541 * sn_543))), (J.Yn(J.Get(pl_530, N.pos, ref S[3199]), ref S[3200]) + 1d), (J.Zn(p_531, ref S[3201]) + ((dx_540 * sn_543) + (dz_541 * c_542)))), 10d, 14196991d, 0.6d);
} } }
}
}
double hp_532 = Lib.Hypot((J.Xn(p_531, ref S[3202]) - J.Xn(J.Get(self, N.home, ref S[3203]), ref S[3204])), (J.Zn(p_531, ref S[3205]) - J.Zn(J.Get(self, N.home, ref S[3206]), ref S[3207])));
if ((hp_532 > 18d)) { _ = J.Set(p_531, N.x, ref S[3213], (J.Xn(J.Get(self, N.home, ref S[3208]), ref S[3209]) + (((J.Xn(p_531, ref S[3210]) - J.Xn(J.Get(self, N.home, ref S[3211]), ref S[3212])) * 18d) / hp_532)));
_ = J.Set(p_531, N.z, ref S[3219], (J.Zn(J.Get(self, N.home, ref S[3214]), ref S[3215]) + (((J.Zn(p_531, ref S[3216]) - J.Zn(J.Get(self, N.home, ref S[3217]), ref S[3218])) * 18d) / hp_532)));
}
_ = J.Set(self, N.k, ref S[3223], J.Add(J.Get(self, N.k, ref S[3220]), (Val)(((J.N(J.Get(self, N.size, ref S[3221])) - J.N(J.Get(self, N.k, ref S[3222]))) * Lib.Min(1d, (J.N(dt_528) * 6d))))));
double cr_533 = (0.6d + (J.N(J.Get(self, N.k, ref S[3224])) * 0.75d));
_ = J.M(J.Get(J.Get(self, N.capMesh, ref S[3225]), N.scale, ref S[3226]), N.set, ref S[3227], cr_533, (cr_533 * 0.6d), cr_533);
_ = J.Set(J.Get(self, N.capMesh, ref S[3231]), N.visible, ref S[3232], (J.N(J.Get(self, N.k, ref S[3230])) > 0.08d));
_ = Lib.Object_assign(J.Get(self, N.plat, ref S[3233]), J.O(L20, J.X(p_531, ref S[3234]), J.Z(p_531, ref S[3235]), (cr_533 * 0.95d), ((J.Yn(p_531, ref S[3236]) + 3.2d) + (cr_533 * 0.6d)), (J.N(J.Get(self, N.size, ref S[3238])) > 0d), (14d + (J.N(J.Get(self, N.size, ref S[3239])) * 4d))));
_ = J.Set(J.Get(self, N.plat, ref S[3243]), N.bottom, ref S[3244], (J.N(J.Get(J.Get(self, N.plat, ref S[3241]), N.top, ref S[3242])) - 0.4d));
_ = J.M(J.Get(J.Get(self, N.capM, ref S[3245]), N.emissive, ref S[3246]), N.setHex, ref S[3247], ((J.Gn(self, N.hitT, ref S[3249]) > 0d) ? 9054778d : ((J.N(J.Get(self, N.bare, ref S[3251])) > 0d) ? 0d : 1704968d)));
if (J.NN(out Val t166, J.Get(J.Get(J.Get(self, N.head, ref S[3252]), N.material, ref S[3253]), N.emissive, ref S[3254])) && J.NN(out Val t167, J.Get(t166, N.setHex, ref S[3255]))) { _ = J.CS(t167, t166, (((J.N(J.Get(self, N.bare, ref S[3257])) > 0d) && (J.Gn(self, N.hitT, ref S[3259]) > 0d)) ? 6965818d : 0d)); }
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3260]), N.position, ref S[3261]), N.copy, ref S[3262], p_531);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3271]), N.rotation, ref S[3272]), N.y, ref S[3273], Lib.Atan2((J.Xn(J.Get(pl_530, N.pos, ref S[3265]), ref S[3266]) - J.Xn(p_531, ref S[3267])), (J.Zn(J.Get(pl_530, N.pos, ref S[3268]), ref S[3269]) - J.Zn(p_531, ref S[3270]))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3279]), N.rotation, ref S[3280]), N.z, ref S[3281], ((J.N(J.Get(self, N.bare, ref S[3277])) > 0d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[3278])) * 6d)) * 0.15d) : 0d));
_ = J.M(self, N.touch, ref S[3282], 1.4d, 3d);
return default(Val);
}
public static Val Sporeking_51_fireAt(Val self, Val pos_544, Val r_545) { if ((!J.T(J.Get(self, N.awake, ref S[3283])) || (J.N(J.M(pos_544, N.distanceTo, ref S[3286], J.M(self, N.hitSphere, ref S[3287]))) > J.N(J.Add((Val)(2.8d), r_545))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3288]))) { _ = J.M(self, N.hurt, ref S[3289], 1d, pos_544);
} else { _ = J.M(self, N.burn, ref S[3290], pos_544);
}
return (Val)(true);
}
public static Val Sporeking_51_waterAt(Val self, Val pos_546, Val r_547) { if ((!J.T(J.Get(self, N.awake, ref S[3291])) || (J.N(J.M(pos_546, N.distanceTo, ref S[3294], J.M(self, N.hitSphere, ref S[3295]))) > J.N(J.Add((Val)(2.8d), r_547))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3296]))) { _ = J.M(self, N.hurt, ref S[3297], 1d, pos_546);
} else if ((J.N(J.Get(self, N.size, ref S[3299])) < 3d)) { _ = (J.N(J.Set(self, N.size, ref S[3301], J.N(J.Get(self, N.size, ref S[3300])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[3302]), N.hintOnce, ref S[3303], "king-grow", "Water only makes its cap grow back.", 5d);
} else { _ = J.M(self, N.clang, ref S[3304], pos_546);
}

return (Val)(true);
}
public static Val Sporeking_51_gust(Val self, Val pl_548, Val f_549) { if ((!J.T(J.Get(self, N.awake, ref S[3305])) || !J.T(J.Get(self, N.open, ref S[3306])))) { return default(Val);
}
double dx_550 = (J.Xn(J.Get(self, N.pos, ref S[3307]), ref S[3308]) - J.Xn(J.Get(pl_548, N.pos, ref S[3309]), ref S[3310]));
double dz_551 = (J.Zn(J.Get(self, N.pos, ref S[3311]), ref S[3312]) - J.Zn(J.Get(pl_548, N.pos, ref S[3313]), ref S[3314]));
double d_552 = (J.T(out double t170, Lib.Hypot(dx_550, dz_551)) ? t170 : 1d);
if (((d_552 < 11d) && ((((dx_550 * J.Xn(f_549, ref S[3317])) + (dz_551 * J.Zn(f_549, ref S[3318]))) / d_552) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3319], 1d, J.M(J.M(self, N.hitSphere, ref S[3320]), N.clone, ref S[3321]));
}
return default(Val);
}
public static Val Sporeking_51_pound(Val self, Val p_553) { if (((J.T(J.Get(self, N.awake, ref S[3322])) && J.T(J.Get(self, N.open, ref S[3323]))) && (Lib.Hypot((J.Xn(p_553, ref S[3330]) - J.Xn(J.Get(self, N.pos, ref S[3331]), ref S[3332])), (J.Zn(p_553, ref S[3333]) - J.Zn(J.Get(self, N.pos, ref S[3334]), ref S[3335]))) < 3d))) { _ = J.M(self, N.hurt, ref S[3336], 2d, J.M(J.M(self, N.hitSphere, ref S[3337]), N.clone, ref S[3338]));
}
return default(Val);
}
public static Val Sporeking_51_solidHit(Val self, Val pos_554) { return (J.T(out Val t171, J.Get(self, N.awake, ref S[3339])) ? (Val)((J.N(J.M(pos_554, N.distanceTo, ref S[3342], J.M(self, N.hitSphere, ref S[3343]))) < 2d)) : t171);
}
public static Val Sporeking_51_targets(Val self, Val consider_555, Val wantFire_556) { if ((J.T(J.Get(self, N.awake, ref S[3344])) && (J.T(wantFire_556) || J.T(J.Get(self, N.open, ref S[3345]))))) { _ = J.C(consider_555, J.M(J.M(self, N.hitSphere, ref S[3346]), N.clone, ref S[3347]), 0.5d);
}
return default(Val);
}
public static Val Maw_52_ctor(Val self, Val G_557) { _ = Guardian_36_ctor(self, G_557, "bub", "the Brine Maw", "bub", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3348], "heart20");
_ = J.Set(self, N.intro, ref S[3349], "It breathes in the sea");
_ = J.Set(self, N.hint, ref S[3350], "Its shell turns every blow. Feed it a bubble when it gapes.");
_ = J.Set(self, N.home, ref S[3351], M_world.P_148((Val)("bub"), 16d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[3352]), N.copy, ref S[3353], J.Get(self, N.home, ref S[3354]));
_ = J.Set(self, N.phase, ref S[3355], "shut");
_ = J.Set(self, N.phT, ref S[3356], 4d);
_ = J.Set(self, N.shotT, ref S[3357], 1.5d);
_ = J.Set(self, N.choke, ref S[3358], 0d);
_ = J.Set(self, N.gape, ref S[3359], 0d);
_ = J.Set(self, N.wells, ref S[3360], Val.Null);
Val g_558 = J.Get(self, N.obj, ref S[3361]);
{ Val q_559 = J.M(M_beasts.BEASTS_24, N.maw, ref S[3362], g_558, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.lower, ref S[3364], J.Get(q_559, N.lower, ref S[3363]));
_ = J.Set(self, N.lid, ref S[3366], J.Get(q_559, N.lid, ref S[3365]));
}
_ = J.Set(self, N.pearlM, ref S[3367], (Val)new Three.MeshLambertMaterial(J.O(L10, 16051960d, 4864602d)));
_ = J.Set(self, N.pearl, ref S[3369], (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.9d, 16d, 12d), J.Get(self, N.pearlM, ref S[3368])));
_ = J.M(J.Get(J.Get(self, N.pearl, ref S[3370]), N.position, ref S[3371]), N.set, ref S[3372], 0d, 1.6d, 0.2d);
_ = J.M(g_558, N.add, ref S[3373], J.Get(self, N.pearl, ref S[3374]));
_ = J.Set(self, N.glow, ref S[3375], M_fx.glowSprite_24((Val)(10152191d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3376]), N.position, ref S[3377]), N.set, ref S[3378], 0d, 2d, 1.5d);
_ = J.M(g_558, N.add, ref S[3379], J.Get(self, N.glow, ref S[3380]));
_ = J.M(self, N.sleepPose, ref S[3381]);
return default(Val);
}
public static Val Maw_52_setup(Val self) { Val B_560 = default(Val);
Val h_561 = default(Val);
if ((J.T(J.Get(self, N.wells, ref S[3382])) || !J.T(J.Get(J.Get(self, N.G, ref S[3383]), N.bub, ref S[3384])))) { return default(Val);
}
B_560 = J.Get(J.Get(self, N.G, ref S[3385]), N.bub, ref S[3386]);
h_561 = J.Get(self, N.home, ref S[3387]);
_ = J.Set(self, N.wells, ref S[3396], J.M(J.A(J.A((-7d), 7d), J.A(7d, 7d)), N.map, ref S[3388], J.F1((_176, p176_0) => { Val dx_562 = J.At(p176_0, 0d);
Val dz_563 = J.At(p176_0, 1d);
Val p_564 = J.M(J.M(h_561, N.clone, ref S[3389]), N.add, ref S[3390], (Val)new Three.Vector3(dx_562, 0d, dz_563));
_ = J.Set(p_564, N.y, ref S[3394], M_world.groundAt_145(J.Xn(p_564, ref S[3391]), J.Zn(p_564, ref S[3392]), (J.Yn(p_564, ref S[3393]) + 6d)));
return J.M(B_560, N.addWell, ref S[3395], p_564, 2.6d);
})));
return default(Val);
}
public static Val Maw_52_sleepPose(Val self) { _ = J.M(self, N.setup, ref S[3397]);
_ = J.M(J.Get(self, N.pos, ref S[3398]), N.copy, ref S[3399], J.Get(self, N.home, ref S[3400]));
_ = J.Set(J.Get(self, N.pos, ref S[3408]), N.y, ref S[3409], M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[3402]), ref S[3403]), J.Zn(J.Get(self, N.home, ref S[3404]), ref S[3405]), (J.Yn(J.Get(self, N.home, ref S[3406]), ref S[3407]) + 5d)));
_ = J.Set(self, N.phase, ref S[3410], "shut");
_ = J.Set(self, N.phT, ref S[3411], 4d);
_ = J.Set(self, N.choke, ref S[3412], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3413]), N.position, ref S[3414]), N.copy, ref S[3415], J.Get(self, N.pos, ref S[3416]));
_ = J.Set(J.Get(self, N.obj, ref S[3419]), N.visible, ref S[3420], !J.T(J.Get(self, N.dead, ref S[3418])));
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[3423]), N.rotation, ref S[3424]), N.x, ref S[3425], 0d);
return default(Val);
}
public static Val Maw_52_get_open(Val self) { return (Val)((J.N(J.Get(self, N.choke, ref S[3427])) > 0d));
}
public static Val Maw_52_close(Val self) { _ = J.Set(self, N.choke, ref S[3429], Lib.Min(J.N(J.Get(self, N.choke, ref S[3428])), 0.4d));
return default(Val);
}
public static Val Maw_52_mouth(Val self) { return J.M(v3b_31, N.set, ref S[3430], (J.Xn(J.Get(self, N.pos, ref S[3431]), ref S[3432]) + (Lib.Sin(J.Yn(J.Get(J.Get(self, N.obj, ref S[3433]), N.rotation, ref S[3434]), ref S[3435])) * 2.4d)), (J.Yn(J.Get(self, N.pos, ref S[3436]), ref S[3437]) + 1.8d), (J.Zn(J.Get(self, N.pos, ref S[3438]), ref S[3439]) + (Lib.Cos(J.Yn(J.Get(J.Get(self, N.obj, ref S[3440]), N.rotation, ref S[3441]), ref S[3442])) * 2.4d)));
}
public static Val Maw_52_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3443], J.X(J.Get(self, N.pos, ref S[3444]), ref S[3445]), (J.Yn(J.Get(self, N.pos, ref S[3446]), ref S[3447]) + 1.8d), J.Z(J.Get(self, N.pos, ref S[3448]), ref S[3449]));
}
public static Val Maw_52_update(Val self, Val dt_565) { if (!J.T(J.M(self, N.tick, ref S[3450], dt_565))) { return default(Val);
}
Val G_566 = J.Get(self, N.G, ref S[3451]);
Val pl_567 = J.Get(G_566, N.player, ref S[3452]);
Val p_568 = J.Get(self, N.pos, ref S[3453]);
Val B_569 = J.Get(G_566, N.bub, ref S[3454]);
if ((J.N(J.Get(self, N.choke, ref S[3456])) > 0d)) { _ = J.Set(self, N.choke, ref S[3458], (J.N(J.Get(self, N.choke, ref S[3457])) - J.N(dt_565)));
if ((J.N(J.Get(self, N.choke, ref S[3460])) <= 0d)) { _ = J.Set(self, N.phase, ref S[3461], "shut");
_ = J.Set(self, N.phT, ref S[3462], 4.5d);
_ = J.Set(self, N.took, ref S[3463], 0d);
_ = J.M(self, N.ringOut, ref S[3464], p_568, 10152191d, 9d);
}
} else if ((J.Set(self, N.phT, ref S[3468], (J.Gn(self, N.phT, ref S[3467]) - J.N(dt_565))) <= 0d)) { if (J.Eq(J.Get(self, N.phase, ref S[3469]), (Val)("shut"))) { _ = J.Set(self, N.phase, ref S[3470], "gape");
_ = J.Set(self, N.phT, ref S[3471], 4d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(G_566, N.hintOnce, ref S[3472], "maw-gape", "It gapes and breathes in. Feed it a bubble!", 6d);
} else { _ = J.Set(self, N.phase, ref S[3473], "shut");
_ = J.Set(self, N.phT, ref S[3474], 5d);
}
}

if ((J.N(J.Get(self, N.choke, ref S[3476])) <= 0d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[3485]), N.rotation, ref S[3486]), N.y, ref S[3487], Lib.Atan2((J.Xn(J.Get(pl_567, N.pos, ref S[3479]), ref S[3480]) - J.Xn(p_568, ref S[3481])), (J.Zn(J.Get(pl_567, N.pos, ref S[3482]), ref S[3483]) - J.Zn(p_568, ref S[3484]))));
}
if (((J.Eq(J.Get(self, N.phase, ref S[3488]), (Val)("shut")) && (J.N(J.Get(self, N.choke, ref S[3490])) <= 0d)) && (J.Set(self, N.shotT, ref S[3494], (J.Gn(self, N.shotT, ref S[3493]) - J.N(dt_565))) <= 0d))) { _ = J.Set(self, N.shotT, ref S[3495], 1.7d);
_ = J.M(self, N.shoot, ref S[3496], J.M(J.M(self, N.mouth, ref S[3497]), N.clone, ref S[3498]), J.M(v3_30, N.set, ref S[3499], J.X(J.Get(pl_567, N.pos, ref S[3500]), ref S[3501]), (J.Yn(J.Get(pl_567, N.pos, ref S[3502]), ref S[3503]) + 1d), J.Z(J.Get(pl_567, N.pos, ref S[3504]), ref S[3505])), 9d, 10152191d);
}
if ((J.Eq(J.Get(self, N.phase, ref S[3506]), (Val)("gape")) && (J.N(J.Get(self, N.choke, ref S[3508])) <= 0d))) { Val m_570 = J.M(self, N.mouth, ref S[3509]);
{ Arr t176 = J.It((J.T(out Val t177, (J.NN(out Val t178, B_569) ? J.Get(t178, N.bubbles, ref S[3510]) : default(Val))) ? t177 : J.A())); for (int it176 = 0; it176 < t176.n; it176++) { Val b_574 = t176.a[it176];
{ double dx_575 = (J.Xn(m_570, ref S[3511]) - J.Xn(J.Get(b_574, N.pos, ref S[3512]), ref S[3513]));
double dz_576 = (J.Zn(m_570, ref S[3514]) - J.Zn(J.Get(b_574, N.pos, ref S[3515]), ref S[3516]));
double d_577 = Lib.Hypot(dx_575, dz_576);
if ((d_577 < 16d)) { _ = J.Set(J.Tmp(out Val t179, J.Get(b_574, N.vel, ref S[3517])), N.x, ref S[3519], (J.Xn(t179, ref S[3518]) + (((dx_575 / Lib.Max(d_577, 0.1d)) * 9d) * J.N(dt_565))));
_ = J.Set(J.Tmp(out Val t180, J.Get(b_574, N.vel, ref S[3520])), N.z, ref S[3522], (J.Zn(t180, ref S[3521]) + (((dz_576 / Lib.Max(d_577, 0.1d)) * 9d) * J.N(dt_565))));
}
if (((d_577 < 2.6d) && (Math.Abs((J.Yn(J.Get(b_574, N.pos, ref S[3526]), ref S[3527]) - J.Yn(m_570, ref S[3528]))) < 4d))) { _ = J.M(B_569, N.pop, ref S[3529], b_574, true);
_ = J.Set(self, N.choke, ref S[3530], 6d);
_ = J.Set(self, N.took, ref S[3531], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_566, N.shake, ref S[3532], 0.4d);
_ = M_fx.burst_22(m_570, J.O(L0, 40d, 13169919d, 6d, 0.6d, 0.5d));
_ = J.M(J.Get(G_566, N.ui, ref S[3533]), N.banner, ref S[3534], "it chokes", "Now!", "Strike the pearl");
break;
}
} } }
double dx_571 = (J.Xn(m_570, ref S[3535]) - J.Xn(J.Get(pl_567, N.pos, ref S[3536]), ref S[3537]));
double dz_572 = (J.Zn(m_570, ref S[3538]) - J.Zn(J.Get(pl_567, N.pos, ref S[3539]), ref S[3540]));
double d_573 = Lib.Hypot(dx_571, dz_572);
if ((((d_573 < 11d) && (d_573 > 1d)) && J.T(J.Get(pl_567, N.grounded, ref S[3541])))) { _ = J.Set(J.Tmp(out Val t181, J.Get(pl_567, N.pos, ref S[3542])), N.x, ref S[3544], (J.Xn(t181, ref S[3543]) + (((dx_571 / d_573) * 2.2d) * J.N(dt_565))));
_ = J.Set(J.Tmp(out Val t182, J.Get(pl_567, N.pos, ref S[3545])), N.z, ref S[3547], (J.Zn(t182, ref S[3546]) + (((dz_572 / d_573) * 2.2d) * J.N(dt_565))));
}
if ((Lib.Random() < (J.N(dt_565) * 30d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[3548], (J.Xn(m_570, ref S[3549]) + ((Lib.Random() - 0.5d) * 12d)), (J.Yn(m_570, ref S[3550]) + (Lib.Random() * 3d)), (J.Zn(m_570, ref S[3551]) + ((Lib.Random() - 0.5d) * 12d))), J.O(L5, ((J.Xn(m_570, ref S[3552]) - J.Xn(v3_30, ref S[3553])) * 0.6d), 0d, ((J.Zn(m_570, ref S[3554]) - J.Zn(v3_30, ref S[3555])) * 0.6d)), J.O(L6, 13169919d, 0.5d, 0.25d));
}
}
_ = J.Set(self, N.gape, ref S[3561], (J.Gn(self, N.gape, ref S[3556]) + ((((J.N(J.Get(self, N.choke, ref S[3558])) > 0d) ? 1.1d : (J.Eq(J.Get(self, N.phase, ref S[3559]), (Val)("gape")) ? 0.55d : 0d)) - J.Gn(self, N.gape, ref S[3560])) * Lib.Min(1d, (J.N(dt_565) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[3565]), N.rotation, ref S[3566]), N.x, ref S[3567], (-J.Gn(self, N.gape, ref S[3564])));
_ = J.M(J.Get(J.Get(self, N.pearlM, ref S[3568]), N.emissive, ref S[3569]), N.setHex, ref S[3570], ((J.Gn(self, N.hitT, ref S[3572]) > 0d) ? 16765562d : ((J.N(J.Get(self, N.choke, ref S[3574])) > 0d) ? 9075354d : 2763322d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3575]), N.scale, ref S[3576]), N.setScalar, ref S[3577], ((J.N(J.Get(self, N.choke, ref S[3579])) > 0d) ? 5d : 0.01d));
_ = J.M(self, N.touch, ref S[3580], 3d, 3d);
return default(Val);
}
public static Val Maw_52_fireAt(Val self, Val pos_578, Val r_579) { if ((!J.T(J.Get(self, N.awake, ref S[3581])) || (J.N(J.M(pos_578, N.distanceTo, ref S[3584], J.M(self, N.hitSphere, ref S[3585]))) > J.N(J.Add((Val)(3.4d), r_579))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3586]))) { _ = J.M(self, N.hurt, ref S[3587], 1d, pos_578);
} else { _ = J.M(self, N.clang, ref S[3588], pos_578);
}
return (Val)(true);
}
public static Val Maw_52_waterAt(Val self, Val pos_580, Val r_581) { if ((!J.T(J.Get(self, N.awake, ref S[3589])) || (J.N(J.M(pos_580, N.distanceTo, ref S[3592], J.M(self, N.hitSphere, ref S[3593]))) > J.N(J.Add((Val)(3.4d), r_581))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3594]))) { _ = J.M(self, N.hurt, ref S[3595], 1d, pos_580);
} else { _ = J.M(self, N.clang, ref S[3596], pos_580);
}
return (Val)(true);
}
public static Val Maw_52_gust(Val self, Val pl_582, Val f_583) { if ((!J.T(J.Get(self, N.awake, ref S[3597])) || !J.T(J.Get(self, N.open, ref S[3598])))) { return default(Val);
}
double dx_584 = (J.Xn(J.Get(self, N.pos, ref S[3599]), ref S[3600]) - J.Xn(J.Get(pl_582, N.pos, ref S[3601]), ref S[3602]));
double dz_585 = (J.Zn(J.Get(self, N.pos, ref S[3603]), ref S[3604]) - J.Zn(J.Get(pl_582, N.pos, ref S[3605]), ref S[3606]));
double d_586 = (J.T(out double t184, Lib.Hypot(dx_584, dz_585)) ? t184 : 1d);
if (((d_586 < 11d) && ((((dx_584 * J.Xn(f_583, ref S[3609])) + (dz_585 * J.Zn(f_583, ref S[3610]))) / d_586) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3611], 1d, J.M(J.M(self, N.hitSphere, ref S[3612]), N.clone, ref S[3613]));
}
return default(Val);
}
public static Val Maw_52_pound(Val self, Val p_587) { if (((J.T(J.Get(self, N.awake, ref S[3614])) && J.T(J.Get(self, N.open, ref S[3615]))) && (Lib.Hypot((J.Xn(p_587, ref S[3622]) - J.Xn(J.Get(self, N.pos, ref S[3623]), ref S[3624])), (J.Zn(p_587, ref S[3625]) - J.Zn(J.Get(self, N.pos, ref S[3626]), ref S[3627]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[3628], 2d, J.M(J.M(self, N.hitSphere, ref S[3629]), N.clone, ref S[3630]));
}
return default(Val);
}
public static Val Maw_52_solidHit(Val self, Val pos_588) { return (J.T(out Val t185, J.Get(self, N.awake, ref S[3631])) ? (Val)((J.N(J.M(pos_588, N.distanceTo, ref S[3634], J.M(self, N.hitSphere, ref S[3635]))) < 2.6d)) : t185);
}
public static Val Maw_52_targets(Val self, Val consider_589, Val wantFire_590, Val wantWater_591) { if ((J.T(J.Get(self, N.awake, ref S[3636])) && J.T(J.Get(self, N.open, ref S[3637])))) { _ = J.C(consider_589, J.M(J.M(self, N.hitSphere, ref S[3638]), N.clone, ref S[3639]), 0.5d);
}
return default(Val);
}
public static Val Toad_53_ctor(Val self, Val G_592) { _ = Guardian_36_ctor(self, G_592, "tee", "the Anvil Toad", "tee", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3640], "heart21");
_ = J.Set(self, N.intro, ref S[3641], "It weighs as much as two stones");
_ = J.Set(self, N.hint, ref S[3642], "Its hide turns every blow. Weigh down the pan it sits on: when it leaps, the scale cannot tip, and it falls.");
_ = J.Set(self, N.home, ref S[3643], M_world.P_148((Val)("tee"), 16d, (-12d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[3644]), N.copy, ref S[3645], J.Get(self, N.home, ref S[3646]));
_ = J.Set(self, N.sc, ref S[3647], Val.Null);
_ = J.Set(self, N.k, ref S[3648], 0d);
_ = J.Set(self, N.phase, ref S[3649], "sit");
_ = J.Set(self, N.phT, ref S[3650], 3.5d);
_ = J.Set(self, N.shotT, ref S[3651], 1.8d);
_ = J.Set(self, N.lie, ref S[3652], 0d);
_ = J.Set(self, N.flip, ref S[3653], 0d);
_ = J.Set(self, N.bellyM, ref S[3654], (Val)new Three.MeshLambertMaterial(J.O(L10, 14207120d, 0d)));
Val g_593 = J.Set(self, N.body, ref S[3655], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[3656]), N.add, ref S[3657], g_593);
_ = J.M(M_beasts.BEASTS_24, N.toad, ref S[3658], g_593, J.Get(self, N.bellyM, ref S[3659]));
_ = J.Set(self, N.glow, ref S[3660], M_fx.glowSprite_24((Val)(15253600d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3661]), N.position, ref S[3662]), N.set, ref S[3663], 0d, 0.6d, 0d);
_ = J.M(J.Get(self, N.obj, ref S[3664]), N.add, ref S[3665], J.Get(self, N.glow, ref S[3666]));
_ = J.M(self, N.sleepPose, ref S[3667]);
return default(Val);
}
public static Val Toad_53_setup(Val self) { if ((J.T(J.Get(self, N.sc, ref S[3668])) || !J.T(J.Get(J.Get(self, N.G, ref S[3669]), N.tee, ref S[3670])))) { return default(Val);
}
Val T_594 = J.Get(J.Get(self, N.G, ref S[3671]), N.tee, ref S[3672]);
_ = J.Set(self, N.sc, ref S[3676], J.M(T_594, N.addScale, ref S[3673], J.M(T_594, N.pivotOver, ref S[3674], J.Get(self, N.home, ref S[3675])), (Val)new Three.Vector3(1d, 0d, 0d), (Val)J.O0()));
return default(Val);
}
public static Val Toad_53_panPos(Val self, Val k_595) { return J.Get(J.Get(J.GetK(J.Get(J.Get(self, N.sc, ref S[3677]), N.pans, ref S[3678]), k_595), N.g, ref S[3679]), N.position, ref S[3680]);
}
public static Val Toad_53_sleepPose(Val self) { _ = J.M(self, N.setup, ref S[3681]);
if (!J.T(J.Get(self, N.sc, ref S[3682]))) { return default(Val);
}
Val sc_596 = J.Get(self, N.sc, ref S[3683]);
_ = J.Set(self, N.k, ref S[3684], 0d);
_ = J.Set(self, N.phase, ref S[3685], "sit");
_ = J.Set(self, N.phT, ref S[3686], 3.5d);
_ = J.Set(self, N.lie, ref S[3687], 0d);
_ = J.Set(self, N.flip, ref S[3688], 0d);
_ = J.SetK(J.Get(sc_596, N.extra, ref S[3691]), 0d, (J.T(J.Get(self, N.dead, ref S[3690])) ? 0d : 4d));
_ = J.SetK(J.Get(sc_596, N.extra, ref S[3693]), 1d, 0d);
_ = J.M(J.Get(self, N.pos, ref S[3694]), N.copy, ref S[3695], J.M(J.Get(J.Get(self, N.G, ref S[3696]), N.tee, ref S[3697]), N.panPosAt, ref S[3698], sc_596, 0d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3699]), N.position, ref S[3700]), N.copy, ref S[3701], J.Get(self, N.pos, ref S[3702]));
_ = J.Set(J.Get(self, N.obj, ref S[3705]), N.visible, ref S[3706], !J.T(J.Get(self, N.dead, ref S[3704])));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[3709]), N.rotation, ref S[3710]), N.z, ref S[3711], 0d);
return default(Val);
}
public static Val Toad_53_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[3712]), (Val)("lie")));
}
public static Val Toad_53_close(Val self) { _ = J.Set(self, N.lie, ref S[3714], Lib.Min(J.Gn(self, N.lie, ref S[3713]), 0.4d));
return default(Val);
}
public static Val Toad_53_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[3715], J.X(J.Get(self, N.pos, ref S[3716]), ref S[3717]), (J.Yn(J.Get(self, N.pos, ref S[3718]), ref S[3719]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[3720]), ref S[3721]));
}
public static Val Toad_53_defeat(Val self) { if (J.T(J.Get(self, N.sc, ref S[3722]))) { _ = J.Set(J.Get(self, N.sc, ref S[3724]), N.extra, ref S[3725], J.A(0d, 0d));
}
_ = Guardian_36_defeat(self);
return default(Val);
}
public static Val Toad_53_update(Val self, Val dt_597) { _ = J.M(self, N.setup, ref S[3726]);
if ((!J.T(J.M(self, N.tick, ref S[3727], dt_597)) || !J.T(J.Get(self, N.sc, ref S[3728])))) { return default(Val);
}
Val G_598 = J.Get(self, N.G, ref S[3729]);
Val pl_599 = J.Get(G_598, N.player, ref S[3730]);
Val sc_600 = J.Get(self, N.sc, ref S[3731]);
Val T_601 = J.Get(G_598, N.tee, ref S[3732]);
Val p_602 = J.Get(self, N.pos, ref S[3733]);
if (J.Eq(J.Get(self, N.phase, ref S[3734]), (Val)("sit"))) { _ = J.M(p_602, N.copy, ref S[3735], J.M(self, N.panPos, ref S[3736], J.Get(self, N.k, ref S[3737])));
_ = J.SetK(J.Get(sc_600, N.extra, ref S[3740]), J.Get(self, N.k, ref S[3739]), 4d);
_ = J.SetK(J.Get(sc_600, N.extra, ref S[3743]), (1d - J.N(J.Get(self, N.k, ref S[3742]))), 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[3752]), N.rotation, ref S[3753]), N.y, ref S[3754], Lib.Atan2((J.Xn(J.Get(pl_599, N.pos, ref S[3746]), ref S[3747]) - J.Xn(p_602, ref S[3748])), (J.Zn(J.Get(pl_599, N.pos, ref S[3749]), ref S[3750]) - J.Zn(p_602, ref S[3751]))));
if ((J.Set(self, N.shotT, ref S[3758], (J.Gn(self, N.shotT, ref S[3757]) - J.N(dt_597))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[3759], 1.8d);
_ = J.M(self, N.shoot, ref S[3760], J.M(v3_30, N.set, ref S[3761], J.X(p_602, ref S[3762]), (J.Yn(p_602, ref S[3763]) + 1.8d), J.Z(p_602, ref S[3764])), J.M(J.M(v3b_31, N.set, ref S[3765], J.X(J.Get(pl_599, N.pos, ref S[3766]), ref S[3767]), (J.Yn(J.Get(pl_599, N.pos, ref S[3768]), ref S[3769]) + 1d), J.Z(J.Get(pl_599, N.pos, ref S[3770]), ref S[3771])), N.clone, ref S[3772]), 11d, 15253600d, 0.35d);
}
if ((J.Set(self, N.phT, ref S[3776], (J.Gn(self, N.phT, ref S[3775]) - J.N(dt_597))) <= 0d)) { _ = J.Set(self, N.phase, ref S[3777], "leap");
_ = J.Set(self, N.phT, ref S[3778], 0d);
_ = J.Set(self, N.from, ref S[3780], J.M(p_602, N.clone, ref S[3779]));
_ = J.SetK(J.Get(sc_600, N.extra, ref S[3783]), J.Get(self, N.k, ref S[3782]), 0d);
_ = J.Set(self, N.k, ref S[3785], (1d - J.N(J.Get(self, N.k, ref S[3784]))));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3786]), (Val)("leap"))) { double u_603 = Lib.Min(1d, J.Set(self, N.phT, ref S[3788], (J.Gn(self, N.phT, ref S[3787]) + (J.N(dt_597) / 0.9d))));
Val to_604 = J.M(self, N.panPos, ref S[3789], J.Get(self, N.k, ref S[3790]));
_ = J.M(p_602, N.lerpVectors, ref S[3791], J.Get(self, N.from, ref S[3792]), to_604, u_603);
_ = J.Set(p_602, N.y, ref S[3794], (J.Yn(p_602, ref S[3793]) + (Lib.Sin((u_603 * Math.PI)) * 6d)));
if ((u_603 >= 1d)) { Val other_605 = J.M(T_601, N.weight, ref S[3795], sc_600, (1d - J.N(J.Get(self, N.k, ref S[3796]))));
Val here_606 = J.Add(J.M(T_601, N.weight, ref S[3797], sc_600, J.Get(self, N.k, ref S[3798])), (Val)(4d));
if (((J.N(other_605) - J.N(here_606)) >= 0.5d)) { _ = J.Set(self, N.phase, ref S[3799], "fall");
_ = J.Set(self, N.phT, ref S[3800], 0d);
_ = J.Set(self, N.from, ref S[3802], J.M(p_602, N.clone, ref S[3801]));
Val f_607 = J.M(J.M(J.Get(sc_600, N.pivot, ref S[3803]), N.clone, ref S[3804]), N.addScaledVector, ref S[3805], J.Get(sc_600, N.side, ref S[3806]), 4.5d);
_ = J.Set(f_607, N.y, ref S[3810], M_world.groundAt_145(J.Xn(f_607, ref S[3807]), J.Zn(f_607, ref S[3808]), J.Yn(f_607, ref S[3809])));
_ = J.Set(self, N.fallTo, ref S[3811], f_607);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_598, N.shake, ref S[3812], 0.3d);
_ = J.M(J.Get(G_598, N.ui, ref S[3813]), N.banner, ref S[3814], "the scale holds", "It bounces off!", "Strike while it is on its back");
} else { _ = J.SetK(J.Get(sc_600, N.extra, ref S[3817]), J.Get(self, N.k, ref S[3816]), 4d);
_ = J.Set(sc_600, N.snapT, ref S[3818], 0.4d);
_ = J.Set(self, N.phase, ref S[3819], "sit");
_ = J.Set(self, N.phT, ref S[3820], 3.5d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_598, N.shake, ref S[3821], 0.4d);
_ = M_input.rumble_8(0.5d, 0.5d, 200d);
_ = J.M(self, N.ringOut, ref S[3822], J.M(J.M(v3_30, N.set, ref S[3823], J.X(J.Get(sc_600, N.pivot, ref S[3824]), ref S[3825]), M_world.groundAt_145(J.Xn(J.Get(sc_600, N.pivot, ref S[3826]), ref S[3827]), J.Zn(J.Get(sc_600, N.pivot, ref S[3828]), ref S[3829]), J.Yn(J.Get(sc_600, N.pivot, ref S[3830]), ref S[3831])), J.Z(J.Get(sc_600, N.pivot, ref S[3832]), ref S[3833])), N.clone, ref S[3834]), 15253600d, 9d);
if (J.Eq(J.Get(pl_599, N.standingOn, ref S[3835]), J.Get(J.At(J.Get(sc_600, N.pans, ref S[3836]), (1d - J.N(J.Get(self, N.k, ref S[3837])))), N.plat, ref S[3838]))) { _ = J.M(T_601, N.fling, ref S[3839], sc_600, 1d);
}
_ = J.M(G_598, N.hintOnce, ref S[3840], "toad-slam", "Its leap sinks the pan it lands on. Weigh down the pan it sits on first.", 8d);
}
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3841]), (Val)("fall"))) { double u_608 = Lib.Min(1d, J.Set(self, N.phT, ref S[3843], (J.Gn(self, N.phT, ref S[3842]) + (J.N(dt_597) / 0.7d))));
_ = J.M(p_602, N.lerpVectors, ref S[3844], J.Get(self, N.from, ref S[3845]), J.Get(self, N.fallTo, ref S[3846]), u_608);
_ = J.Set(p_602, N.y, ref S[3848], (J.Yn(p_602, ref S[3847]) + (Lib.Sin((u_608 * Math.PI)) * 3d)));
_ = J.Set(self, N.flip, ref S[3849], u_608);
if ((u_608 >= 1d)) { _ = J.Set(self, N.phase, ref S[3850], "lie");
_ = J.Set(self, N.lie, ref S[3851], 5d);
_ = J.Set(self, N.took, ref S[3852], 0d);
_ = J.M(G_598, N.shake, ref S[3853], 0.5d);
_ = J.M(self, N.ringOut, ref S[3854], J.M(p_602, N.clone, ref S[3855]), 15253600d, 8d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[3856]), (Val)("lie"))) { _ = J.Set(self, N.flip, ref S[3857], 1d);
if ((J.Set(self, N.lie, ref S[3861], (J.Gn(self, N.lie, ref S[3860]) - J.N(dt_597))) <= 0d)) { _ = J.Set(sc_600, N.water, ref S[3862], J.A(0d, 0d));
_ = J.Set(sc_600, N.stone, ref S[3863], J.A(0d, 0d));
{ Arr t196 = J.It(J.Get(sc_600, N.pans, ref S[3864])); for (int it196 = 0; it196 < t196.n; it196++) { Val pn_609 = t196.a[it196];
{ _ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(pn_609, N.g, ref S[3865]), N.position, ref S[3866]), N.clone, ref S[3867]), N.setY, ref S[3868], (J.Yn(J.Get(J.Get(pn_609, N.g, ref S[3869]), N.position, ref S[3870]), ref S[3871]) + 0.6d)), J.O(L0, 24d, 13154448d, 5d, 0.5d, 0.4d));
} } }
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.Set(self, N.phase, ref S[3872], "leap");
_ = J.Set(self, N.phT, ref S[3873], 0d);
_ = J.Set(self, N.from, ref S[3875], J.M(p_602, N.clone, ref S[3874]));
_ = J.Set(self, N.k, ref S[3878], ((J.N(J.Get(sc_600, N.s, ref S[3877])) > 0d) ? 0d : 1d));
_ = J.Set(self, N.flip, ref S[3879], 0d);
}
}



{ double flat_610 = ((J.Gn(self, N.flip, ref S[3881]) > 0.5d) ? 1d : 0d);
_ = J.Set(self, N.squash, ref S[3884], J.Add((J.T(out Val t197, J.Get(self, N.squash, ref S[3882])) ? t197 : (Val)(0d)), (Val)(((flat_610 - J.N((J.T(out Val t198, J.Get(self, N.squash, ref S[3883])) ? t198 : (Val)(0d)))) * Lib.Min(1d, (J.N(dt_597) * 8d))))));
Val q_611 = J.Get(self, N.squash, ref S[3885]);
_ = J.M(J.Get(J.Get(self, N.body, ref S[3886]), N.scale, ref S[3887]), N.set, ref S[3888], (1d + (0.3d * J.N(q_611))), (1d - (0.5d * J.N(q_611))), (1d + (0.3d * J.N(q_611))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[3892]), N.rotation, ref S[3893]), N.z, ref S[3894], ((J.N(q_611) * Lib.Sin((J.N(J.Get(self, N.t, ref S[3891])) * 5d))) * 0.09d));
}
_ = J.M(J.Get(J.Get(self, N.bellyM, ref S[3895]), N.emissive, ref S[3896]), N.setHex, ref S[3897], ((J.Gn(self, N.hitT, ref S[3899]) > 0d) ? 16765562d : (J.T(J.Get(self, N.open, ref S[3900])) ? 5917216d : 0d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3901]), N.scale, ref S[3902]), N.setScalar, ref S[3903], (J.T(J.Get(self, N.open, ref S[3904])) ? 5d : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[3905]), N.position, ref S[3906]), N.copy, ref S[3907], p_602);
if ((J.Eq(J.Get(self, N.phase, ref S[3908]), (Val)("lie")) || J.Eq(J.Get(self, N.phase, ref S[3909]), (Val)("sit")))) { _ = J.M(self, N.touch, ref S[3910], 2.2d, 2.6d);
}
return default(Val);
}
public static Val Toad_53_fireAt(Val self, Val pos_612, Val r_613) { if ((!J.T(J.Get(self, N.awake, ref S[3911])) || (J.N(J.M(pos_612, N.distanceTo, ref S[3914], J.M(self, N.hitSphere, ref S[3915]))) > J.N(J.Add((Val)(2.8d), r_613))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3916]))) { _ = J.M(self, N.hurt, ref S[3917], 1d, pos_612);
} else { _ = J.M(self, N.clang, ref S[3918], pos_612);
}
return (Val)(true);
}
public static Val Toad_53_waterAt(Val self, Val pos_614, Val r_615) { if ((!J.T(J.Get(self, N.awake, ref S[3919])) || (J.N(J.M(pos_614, N.distanceTo, ref S[3922], J.M(self, N.hitSphere, ref S[3923]))) > J.N(J.Add((Val)(2.8d), r_615))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[3924]))) { _ = J.M(self, N.hurt, ref S[3925], 1d, pos_614);
} else { _ = J.M(self, N.clang, ref S[3926], pos_614);
}
return (Val)(true);
}
public static Val Toad_53_gust(Val self, Val pl_616, Val f_617) { if ((!J.T(J.Get(self, N.awake, ref S[3927])) || !J.T(J.Get(self, N.open, ref S[3928])))) { return default(Val);
}
double dx_618 = (J.Xn(J.Get(self, N.pos, ref S[3929]), ref S[3930]) - J.Xn(J.Get(pl_616, N.pos, ref S[3931]), ref S[3932]));
double dz_619 = (J.Zn(J.Get(self, N.pos, ref S[3933]), ref S[3934]) - J.Zn(J.Get(pl_616, N.pos, ref S[3935]), ref S[3936]));
double d_620 = (J.T(out double t200, Lib.Hypot(dx_618, dz_619)) ? t200 : 1d);
if (((d_620 < 11d) && ((((dx_618 * J.Xn(f_617, ref S[3939])) + (dz_619 * J.Zn(f_617, ref S[3940]))) / d_620) > 0.6d))) { _ = J.M(self, N.hurt, ref S[3941], 1d, J.M(J.M(self, N.hitSphere, ref S[3942]), N.clone, ref S[3943]));
}
return default(Val);
}
public static Val Toad_53_pound(Val self, Val p_621) { if (((J.T(J.Get(self, N.awake, ref S[3944])) && J.T(J.Get(self, N.open, ref S[3945]))) && (Lib.Hypot((J.Xn(p_621, ref S[3952]) - J.Xn(J.Get(self, N.pos, ref S[3953]), ref S[3954])), (J.Zn(p_621, ref S[3955]) - J.Zn(J.Get(self, N.pos, ref S[3956]), ref S[3957]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[3958], 2d, J.M(J.M(self, N.hitSphere, ref S[3959]), N.clone, ref S[3960]));
}
return default(Val);
}
public static Val Toad_53_solidHit(Val self, Val pos_622) { return (J.T(out Val t201, J.Get(self, N.awake, ref S[3961])) ? (Val)((J.N(J.M(pos_622, N.distanceTo, ref S[3964], J.M(self, N.hitSphere, ref S[3965]))) < 2d)) : t201);
}
public static Val Toad_53_targets(Val self, Val consider_623) { if ((J.T(J.Get(self, N.awake, ref S[3966])) && J.T(J.Get(self, N.open, ref S[3967])))) { _ = J.C(consider_623, J.M(J.M(self, N.hitSphere, ref S[3968]), N.clone, ref S[3969]), 0.5d);
}
return default(Val);
}
public static Val Rumbleback_54_ctor(Val self, Val G_624) { _ = Guardian_36_ctor(self, G_624, "roll", "the Rumbleback", "roll", 6d, 3d);
_ = J.Set(self, N.heartKey, ref S[3970], "heart22");
_ = J.Set(self, N.intro, ref S[3971], "It rolls like the boulders do");
_ = J.Set(self, N.hint, ref S[3972], "Its shell turns every blow. Stop it as it rolls: mud or a Terra pillar in its way, and it tumbles onto its back.");
_ = J.Set(self, N.home, ref S[3973], M_world.P_148((Val)("roll"), (-22d), 22d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[3974]), N.copy, ref S[3975], J.Get(self, N.home, ref S[3976]));
_ = J.Set(self, N.phase, ref S[3977], "watch");
_ = J.Set(self, N.phT, ref S[3978], 2.5d);
_ = J.Set(self, N.shotT, ref S[3979], 1.6d);
_ = J.Set(self, N.vel, ref S[3980], (Val)new Three.Vector3());
_ = J.Set(self, N.flip, ref S[3981], 0d);
_ = J.Set(self, N.daze, ref S[3982], 0d);
_ = J.Set(self, N.bellyM, ref S[3983], (Val)new Three.MeshLambertMaterial(J.O(L10, 14203024d, 0d)));
Val w_625 = J.Set(self, N.walk, ref S[3984], (Val)new Three.Group());
Val b_626 = J.Set(self, N.ball, ref S[3985], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[3986]), N.add, ref S[3987], w_625, b_626);
_ = J.Set(b_626, N.visible, ref S[3988], false);
_ = J.Set(J.Get(b_626, N.position, ref S[3990]), N.y, ref S[3991], 1.9d);
_ = J.M(M_beasts.BEASTS_24, N.rumbleback, ref S[3992], w_625, b_626, J.Get(self, N.bellyM, ref S[3993]));
_ = J.Set(self, N.glow, ref S[3994], M_fx.glowSprite_24((Val)(14196848d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[3995]), N.position, ref S[3996]), N.set, ref S[3997], 0d, 1d, 0d);
_ = J.M(J.Get(self, N.obj, ref S[3998]), N.add, ref S[3999], J.Get(self, N.glow, ref S[4000]));
_ = J.M(self, N.sleepPose, ref S[4001]);
return default(Val);
}
public static Val Rumbleback_54_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4002]), N.copy, ref S[4003], J.Get(self, N.home, ref S[4004]));
_ = J.Set(self, N.phase, ref S[4005], "watch");
_ = J.Set(self, N.phT, ref S[4006], 2.5d);
_ = J.Set(self, N.flip, ref S[4007], 0d);
_ = J.Set(self, N.daze, ref S[4008], 0d);
_ = J.M(J.Get(self, N.vel, ref S[4009]), N.set, ref S[4010], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.walk, ref S[4012]), N.visible, ref S[4013], true);
_ = J.Set(J.Get(self, N.ball, ref S[4015]), N.visible, ref S[4016], false);
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[4019]), N.rotation, ref S[4020]), N.z, ref S[4021], 0d);
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[4024]), N.position, ref S[4025]), N.y, ref S[4026], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4027]), N.position, ref S[4028]), N.copy, ref S[4029], J.Get(self, N.pos, ref S[4030]));
_ = J.Set(J.Get(self, N.obj, ref S[4033]), N.visible, ref S[4034], !J.T(J.Get(self, N.dead, ref S[4032])));
return default(Val);
}
public static Val Rumbleback_54_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[4035]), (Val)("dazed")));
}
public static Val Rumbleback_54_close(Val self) { _ = J.Set(self, N.daze, ref S[4037], Lib.Min(J.Gn(self, N.daze, ref S[4036]), 0.4d));
return default(Val);
}
public static Val Rumbleback_54_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4038], J.X(J.Get(self, N.pos, ref S[4039]), ref S[4040]), (J.Yn(J.Get(self, N.pos, ref S[4041]), ref S[4042]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[4043]), ref S[4044]));
}
public static Val Rumbleback_54_stopped(Val self, Val why_627) { Val G_628 = J.Get(self, N.G, ref S[4045]);
_ = J.Set(self, N.phase, ref S[4046], "dazed");
_ = J.Set(self, N.daze, ref S[4047], 5d);
_ = J.Set(self, N.took, ref S[4048], 0d);
_ = J.M(J.Get(self, N.vel, ref S[4049]), N.set, ref S[4050], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.ball, ref S[4052]), N.visible, ref S[4053], false);
_ = J.Set(J.Get(self, N.walk, ref S[4055]), N.visible, ref S[4056], true);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_628, N.shake, ref S[4057], 0.5d);
_ = M_input.rumble_8(0.7d, 0.6d, 250d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[4058]), N.clone, ref S[4059]), N.setY, ref S[4060], (J.Yn(J.Get(self, N.pos, ref S[4061]), ref S[4062]) + 1d)), J.O(L1, 40d, (J.Eq(why_627, (Val)("mud")) ? 6965808d : 11985770d), 7d, 0.7d, 0.5d, 3d));
_ = J.M(J.Get(G_628, N.ui, ref S[4063]), N.banner, ref S[4064], (J.Eq(why_627, (Val)("mud")) ? "stuck in the mud" : "it hits the pillar"), "It tumbles over!", "Strike while it is on its back");
return default(Val);
}
public static Val Rumbleback_54_update(Val self, Val dt_629) { if (!J.T(J.M(self, N.tick, ref S[4065], dt_629))) { return default(Val);
}
Val G_630 = J.Get(self, N.G, ref S[4066]);
Val pl_631 = J.Get(G_630, N.player, ref S[4067]);
Val p_632 = J.Get(self, N.pos, ref S[4068]);
Val R_633 = J.Get(G_630, N.roll, ref S[4069]);
Val toP_634 = J.M(v3_30, N.set, ref S[4070], (J.Xn(J.Get(pl_631, N.pos, ref S[4071]), ref S[4072]) - J.Xn(p_632, ref S[4073])), 0d, (J.Zn(J.Get(pl_631, N.pos, ref S[4074]), ref S[4075]) - J.Zn(p_632, ref S[4076])));
double dP_635 = (J.T(out double t210, J.N(J.M(toP_634, N.length, ref S[4077]))) ? t210 : 1d);
if (J.Eq(J.Get(self, N.phase, ref S[4078]), (Val)("watch"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[4083]), N.rotation, ref S[4084]), N.y, ref S[4085], Lib.Atan2(J.Xn(toP_634, ref S[4081]), J.Zn(toP_634, ref S[4082])));
if ((dP_635 > 6d)) { double nx_636 = (J.Xn(p_632, ref S[4086]) + (((J.Xn(toP_634, ref S[4087]) / dP_635) * 2.2d) * J.N(dt_629)));
double nz_637 = (J.Zn(p_632, ref S[4088]) + (((J.Zn(toP_634, ref S[4089]) / dP_635) * 2.2d) * J.N(dt_629)));
double gy_638 = M_world.groundAt_145(nx_636, nz_637, (J.Yn(p_632, ref S[4090]) + 2d));
if ((gy_638 > (J.Yn(p_632, ref S[4092]) - 2d))) { _ = J.Set(p_632, N.x, ref S[4093], nx_636);
_ = J.Set(p_632, N.z, ref S[4094], nz_637);
_ = J.Set(p_632, N.y, ref S[4095], gy_638);
}
}
if ((J.Set(self, N.shotT, ref S[4099], (J.Gn(self, N.shotT, ref S[4098]) - J.N(dt_629))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4100], 1.6d);
_ = J.M(self, N.shoot, ref S[4101], J.M(J.M(v3b_31, N.set, ref S[4102], J.X(p_632, ref S[4103]), (J.Yn(p_632, ref S[4104]) + 1.6d), J.Z(p_632, ref S[4105])), N.clone, ref S[4106]), (Val)new Three.Vector3(J.X(J.Get(pl_631, N.pos, ref S[4107]), ref S[4108]), (J.Yn(J.Get(pl_631, N.pos, ref S[4109]), ref S[4110]) + 1d), J.Z(J.Get(pl_631, N.pos, ref S[4111]), ref S[4112])), 10d, 12101768d, 0.4d);
}
if ((J.Set(self, N.phT, ref S[4116], (J.Gn(self, N.phT, ref S[4115]) - J.N(dt_629))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4117], "curl");
_ = J.Set(self, N.phT, ref S[4118], 0.7d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4119]), (Val)("curl"))) { _ = J.M(J.Get(J.Get(self, N.walk, ref S[4120]), N.scale, ref S[4121]), N.setScalar, ref S[4122], Lib.Max(0.6d, (J.Xn(J.Get(J.Get(self, N.walk, ref S[4123]), N.scale, ref S[4124]), ref S[4125]) - J.N(dt_629))));
if ((Lib.Random() < (J.N(dt_629) * 30d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4126], (J.Xn(p_632, ref S[4127]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_632, ref S[4128]) + 0.3d), (J.Zn(p_632, ref S[4129]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 12101768d, 0.5d, 0.4d));
}
if ((J.Set(self, N.phT, ref S[4133], (J.Gn(self, N.phT, ref S[4132]) - J.N(dt_629))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4134], "roll");
_ = J.Set(self, N.phT, ref S[4135], 3.2d);
_ = J.Set(J.Get(self, N.walk, ref S[4137]), N.visible, ref S[4138], false);
_ = J.M(J.Get(J.Get(self, N.walk, ref S[4139]), N.scale, ref S[4140]), N.setScalar, ref S[4141], 1d);
_ = J.Set(J.Get(self, N.ball, ref S[4143]), N.visible, ref S[4144], true);
_ = J.M(J.Get(self, N.vel, ref S[4145]), N.set, ref S[4146], ((J.Xn(toP_634, ref S[4147]) / dP_635) * 11d), 0d, ((J.Zn(toP_634, ref S[4148]) / dP_635) * 11d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_630, N.hintOnce, ref S[4149], "roll-guard", "It rolls at you like a boulder. What stops a boulder?", 8d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4150]), (Val)("roll"))) { double want_639 = Lib.Atan2(J.Xn(toP_634, ref S[4151]), J.Zn(toP_634, ref S[4152]));
double cur_640 = Lib.Atan2(J.Xn(J.Get(self, N.vel, ref S[4153]), ref S[4154]), J.Zn(J.Get(self, N.vel, ref S[4155]), ref S[4156]));
double dA_641 = (want_639 - cur_640);
_ = (dA_641 = Lib.Atan2(Lib.Sin(dA_641), Lib.Cos(dA_641)));
double a_642 = (cur_640 + Lib.Max(((-0.8d) * J.N(dt_629)), Lib.Min((0.8d * J.N(dt_629)), dA_641)));
_ = J.M(J.Get(self, N.vel, ref S[4157]), N.set, ref S[4158], (Lib.Sin(a_642) * 11d), 0d, (Lib.Cos(a_642) * 11d));
double nx_643 = (J.Xn(p_632, ref S[4159]) + (J.Xn(J.Get(self, N.vel, ref S[4160]), ref S[4161]) * J.N(dt_629)));
double nz_644 = (J.Zn(p_632, ref S[4162]) + (J.Zn(J.Get(self, N.vel, ref S[4163]), ref S[4164]) * J.N(dt_629)));
double gy_645 = M_world.groundAt_145(nx_643, nz_644, (J.Yn(p_632, ref S[4165]) + 2d));
if ((gy_645 < (J.Yn(p_632, ref S[4167]) - 3d))) { _ = J.M(J.Get(self, N.vel, ref S[4168]), N.multiplyScalar, ref S[4169], (-1d));
} else { _ = J.Set(p_632, N.x, ref S[4170], nx_643);
_ = J.Set(p_632, N.z, ref S[4171], nz_644);
_ = J.Set(p_632, N.y, ref S[4172], gy_645);
}
Val AX_646 = J.M(J.M(v3b_31, N.set, ref S[4173], J.Z(J.Get(self, N.vel, ref S[4174]), ref S[4175]), 0d, (-J.Xn(J.Get(self, N.vel, ref S[4176]), ref S[4177]))), N.normalize, ref S[4178]);
_ = J.M(J.Get(self, N.ball, ref S[4179]), N.rotateOnWorldAxis, ref S[4180], AX_646, ((11d * J.N(dt_629)) / 1.9d));
if (J.T((J.NN(out Val t214, R_633) ? J.M(t214, N.inMud, ref S[4181], p_632) : default(Val)))) { _ = J.M(self, N.stopped, ref S[4182], "mud");
return default(Val);
}
{ Arr t215 = J.It(J.Get(J.Get(G_630, N.spells, ref S[4183]), N.pillars, ref S[4184])); for (int it215 = 0; it215 < t215.n; it215++) { Val q_647 = t215.a[it215];
{ if ((((J.Gn(q_647, N.life, ref S[4186]) > 0d) && (J.N(J.Get(q_647, N.top, ref S[4189])) > (J.Yn(p_632, ref S[4190]) + 0.5d))) && (Lib.Hypot((J.Xn(q_647, ref S[4196]) - J.Xn(p_632, ref S[4197])), (J.Zn(q_647, ref S[4198]) - J.Zn(p_632, ref S[4199]))) < (J.Gn(q_647, N.r, ref S[4200]) + 1.9d)))) { _ = J.M(self, N.stopped, ref S[4201], "pillar");
return default(Val);
}
} } }
if ((Lib.Random() < (J.N(dt_629) * 20d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4202], J.X(p_632, ref S[4203]), (J.Yn(p_632, ref S[4204]) + 0.2d), J.Z(p_632, ref S[4205])), J.O(L5, ((-J.Xn(J.Get(self, N.vel, ref S[4206]), ref S[4207])) * 0.1d), 1.5d, ((-J.Zn(J.Get(self, N.vel, ref S[4208]), ref S[4209])) * 0.1d)), J.O(L6, 11049080d, 0.5d, 0.35d));
}
if ((J.Set(self, N.phT, ref S[4213], (J.Gn(self, N.phT, ref S[4212]) - J.N(dt_629))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4214], "watch");
_ = J.Set(self, N.phT, ref S[4215], 2.2d);
_ = J.Set(J.Get(self, N.ball, ref S[4217]), N.visible, ref S[4218], false);
_ = J.Set(J.Get(self, N.walk, ref S[4220]), N.visible, ref S[4221], true);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4222]), (Val)("dazed"))) { if ((J.Set(self, N.daze, ref S[4226], (J.Gn(self, N.daze, ref S[4225]) - J.N(dt_629))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4227], "watch");
_ = J.Set(self, N.phT, ref S[4228], 2.5d);
_ = J.M(self, N.ringOut, ref S[4229], J.M(p_632, N.clone, ref S[4230]), 14196848d, 9d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
}
}



_ = J.Set(self, N.flip, ref S[4234], (J.Gn(self, N.flip, ref S[4231]) + (((J.Eq(J.Get(self, N.phase, ref S[4232]), (Val)("dazed")) ? 1d : 0d) - J.Gn(self, N.flip, ref S[4233])) * Lib.Min(1d, (J.N(dt_629) * 8d)))));
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[4238]), N.rotation, ref S[4239]), N.z, ref S[4240], (J.Gn(self, N.flip, ref S[4237]) * Math.PI));
_ = J.Set(J.Get(J.Get(self, N.walk, ref S[4244]), N.position, ref S[4245]), N.y, ref S[4246], (J.Gn(self, N.flip, ref S[4243]) * 1.9d));
_ = J.M(J.Get(J.Get(self, N.bellyM, ref S[4247]), N.emissive, ref S[4248]), N.setHex, ref S[4249], ((J.Gn(self, N.hitT, ref S[4251]) > 0d) ? 16765562d : (J.T(J.Get(self, N.open, ref S[4252])) ? 5917216d : 0d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4253]), N.scale, ref S[4254]), N.setScalar, ref S[4255], (J.T(J.Get(self, N.open, ref S[4256])) ? 5d : 0.01d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4257]), N.position, ref S[4258]), N.copy, ref S[4259], p_632);
if (J.Eq(J.Get(self, N.phase, ref S[4260]), (Val)("roll"))) { _ = J.M(self, N.touch, ref S[4261], 2.3d, 3.6d);
} else if (!J.Eq(J.Get(self, N.phase, ref S[4262]), (Val)("dazed"))) { _ = J.M(self, N.touch, ref S[4263], 2d, 2.4d);
}

return default(Val);
}
public static Val Rumbleback_54_fireAt(Val self, Val pos_648, Val r_649) { if ((!J.T(J.Get(self, N.awake, ref S[4264])) || (J.N(J.M(pos_648, N.distanceTo, ref S[4267], J.M(self, N.hitSphere, ref S[4268]))) > J.N(J.Add((Val)(2.8d), r_649))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[4269]))) { _ = J.M(self, N.hurt, ref S[4270], 1d, pos_648);
} else { _ = J.M(self, N.clang, ref S[4271], pos_648);
}
return (Val)(true);
}
public static Val Rumbleback_54_waterAt(Val self, Val pos_650, Val r_651) { if ((!J.T(J.Get(self, N.awake, ref S[4272])) || (J.N(J.M(pos_650, N.distanceTo, ref S[4275], J.M(self, N.hitSphere, ref S[4276]))) > J.N(J.Add((Val)(2.8d), r_651))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[4277]))) { _ = J.M(self, N.hurt, ref S[4278], 1d, pos_650);
} else { _ = J.M(self, N.clang, ref S[4279], pos_650);
if (J.NN(out Val t220, J.Get(J.Get(self, N.G, ref S[4280]), N.roll, ref S[4281]))) { _ = J.M(t220, N.mud, ref S[4282], (J.Xn(J.Get(self, N.pos, ref S[4283]), ref S[4284]) + (J.Xn(J.Get(self, N.vel, ref S[4285]), ref S[4286]) * 0.15d)), (J.Zn(J.Get(self, N.pos, ref S[4287]), ref S[4288]) + (J.Zn(J.Get(self, N.vel, ref S[4289]), ref S[4290]) * 0.15d))); }
}
return (Val)(true);
}
public static Val Rumbleback_54_gust(Val self, Val pl_652, Val f_653) { if ((!J.T(J.Get(self, N.awake, ref S[4291])) || !J.T(J.Get(self, N.open, ref S[4292])))) { return default(Val);
}
double dx_654 = (J.Xn(J.Get(self, N.pos, ref S[4293]), ref S[4294]) - J.Xn(J.Get(pl_652, N.pos, ref S[4295]), ref S[4296]));
double dz_655 = (J.Zn(J.Get(self, N.pos, ref S[4297]), ref S[4298]) - J.Zn(J.Get(pl_652, N.pos, ref S[4299]), ref S[4300]));
double d_656 = (J.T(out double t221, Lib.Hypot(dx_654, dz_655)) ? t221 : 1d);
if (((d_656 < 11d) && ((((dx_654 * J.Xn(f_653, ref S[4303])) + (dz_655 * J.Zn(f_653, ref S[4304]))) / d_656) > 0.6d))) { _ = J.M(self, N.hurt, ref S[4305], 1d, J.M(J.M(self, N.hitSphere, ref S[4306]), N.clone, ref S[4307]));
}
return default(Val);
}
public static Val Rumbleback_54_pound(Val self, Val p_657) { if (((J.T(J.Get(self, N.awake, ref S[4308])) && J.T(J.Get(self, N.open, ref S[4309]))) && (Lib.Hypot((J.Xn(p_657, ref S[4316]) - J.Xn(J.Get(self, N.pos, ref S[4317]), ref S[4318])), (J.Zn(p_657, ref S[4319]) - J.Zn(J.Get(self, N.pos, ref S[4320]), ref S[4321]))) < 3.6d))) { _ = J.M(self, N.hurt, ref S[4322], 2d, J.M(J.M(self, N.hitSphere, ref S[4323]), N.clone, ref S[4324]));
}
return default(Val);
}
public static Val Rumbleback_54_solidHit(Val self, Val pos_658) { return (J.T(out Val t222, J.Get(self, N.awake, ref S[4325])) ? (Val)((J.N(J.M(pos_658, N.distanceTo, ref S[4328], J.M(self, N.hitSphere, ref S[4329]))) < 2.2d)) : t222);
}
public static Val Rumbleback_54_targets(Val self, Val consider_659) { if (!J.T(J.Get(self, N.awake, ref S[4330]))) { return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[4331]))) { _ = J.C(consider_659, J.M(J.M(self, N.hitSphere, ref S[4332]), N.clone, ref S[4333]), 0.5d);
} else if ((J.Eq(J.Get(self, N.phase, ref S[4334]), (Val)("roll")) && J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[4335]), N.spells, ref S[4336]), N.kind, ref S[4337]), (Val)("terra")))) { _ = J.C(consider_659, J.M(J.M(J.Get(self, N.pos, ref S[4338]), N.clone, ref S[4339]), N.addScaledVector, ref S[4340], J.Get(self, N.vel, ref S[4341]), 0.45d), 0.5d);
} else if (J.Eq(J.Get(self, N.phase, ref S[4342]), (Val)("roll"))) { _ = J.C(consider_659, J.M(J.M(self, N.hitSphere, ref S[4343]), N.clone, ref S[4344]), 0.3d);
}


return default(Val);
}
public static Val Ringhorn_55_ctor(Val self, Val G_660) { _ = Guardian_36_ctor(self, G_660, "ring", "the Ringhorn", "ring", 6d, 2d);
_ = J.Set(self, N.heartKey, ref S[4345], "heart23");
_ = J.Set(self, N.intro, ref S[4346], "Its antlers turn every blow from the front");
_ = J.Set(self, N.hint, ref S[4347], "Blows from the front glance off its antlers. Send a spell in at one of the eye rings round its home: it comes out of the twin, behind the Ringhorn. Or get behind it while it rests after a charge.");
_ = J.Set(self, N.home, ref S[4348], M_world.P_148((Val)("ring"), (-20d), (-18d), 0d));
_ = J.M(J.Get(self, N.pos, ref S[4349]), N.copy, ref S[4350], J.Get(self, N.home, ref S[4351]));
_ = J.Set(self, N.yaw, ref S[4352], 0d);
_ = J.Set(self, N.phase, ref S[4353], "watch");
_ = J.Set(self, N.phT, ref S[4354], 3d);
_ = J.Set(self, N.shotT, ref S[4355], 1.5d);
_ = J.Set(self, N.vel, ref S[4356], (Val)new Three.Vector3());
_ = J.Set(self, N.head, ref S[4357], 0d);
Val add_661(Val par_664, Val geo_665, Val mat_666, double x_667, double y_668, double z_669) { Val m_670 = (Val)new Three.Mesh(geo_665, mat_666);
_ = J.M(J.Get(m_670, N.position, ref S[4358]), N.set, ref S[4359], x_667, y_668, z_669);
_ = J.Set(m_670, N.castShadow, ref S[4360], true);
_ = J.M(par_664, N.add, ref S[4361], m_670);
return m_670;
}
Val g_662 = J.Get(self, N.obj, ref S[4362]);
Val nk_663 = J.Set(self, N.neck, ref S[4363], (Val)new Three.Group());
_ = J.M(J.Get(nk_663, N.position, ref S[4364]), N.set, ref S[4365], 0d, 2.8d, 1.5d);
_ = J.M(g_662, N.add, ref S[4366], nk_663);
_ = J.M(M_beasts.BEASTS_24, N.ringhorn, ref S[4367], g_662, nk_663);
_ = J.Set(self, N.film, ref S[4368], (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.35d, 24d), (Val)new Three.MeshBasicMaterial(J.O(L21, 12101887d, true, 0.35d, false, Three.DoubleSide))));
_ = J.M(J.Get(J.Get(self, N.film, ref S[4369]), N.position, ref S[4370]), N.set, ref S[4371], 0d, 3d, 0.5d);
_ = J.M(nk_663, N.add, ref S[4372], J.Get(self, N.film, ref S[4373]));
_ = J.Set(self, N.backM, ref S[4374], (Val)new Three.MeshBasicMaterial(J.O(L2, 3814480d)));
_ = J.Set(J.Get(add_661(g_662, (Val)new Three.CircleGeometry(0.55d, 12d), J.Get(self, N.backM, ref S[4377]), 0d, 3.4d, (-0.9d)), N.rotation, ref S[4378]), N.x, ref S[4379], (((-Math.PI) / 2d) - 0.06d));
_ = J.Set(self, N.glow, ref S[4380], M_fx.glowSprite_24((Val)(12101887d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4381]), N.position, ref S[4382]), N.set, ref S[4383], 0d, 3.2d, (-0.9d));
_ = J.M(g_662, N.add, ref S[4384], J.Get(self, N.glow, ref S[4385]));
_ = J.M(self, N.sleepPose, ref S[4386]);
return default(Val);
}
public static Val Ringhorn_55_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4387]), N.copy, ref S[4388], J.Get(self, N.home, ref S[4389]));
_ = J.Set(self, N.yaw, ref S[4390], 0d);
_ = J.Set(self, N.phase, ref S[4391], "watch");
_ = J.Set(self, N.phT, ref S[4392], 3d);
_ = J.M(J.Get(self, N.vel, ref S[4393]), N.set, ref S[4394], 0d, 0d, 0d);
_ = J.Set(self, N.head, ref S[4395], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4396]), N.position, ref S[4397]), N.copy, ref S[4398], J.Get(self, N.pos, ref S[4399]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4402]), N.rotation, ref S[4403]), N.y, ref S[4404], 0d);
_ = J.Set(J.Get(J.Get(self, N.neck, ref S[4407]), N.rotation, ref S[4408]), N.x, ref S[4409], 0.35d);
_ = J.Set(J.Get(self, N.obj, ref S[4412]), N.visible, ref S[4413], !J.T(J.Get(self, N.dead, ref S[4411])));
return default(Val);
}
public static Val Ringhorn_55_facing(Val self) { return J.M(v3b_31, N.set, ref S[4414], Lib.Sin(J.Gn(self, N.yaw, ref S[4415])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[4416])));
}
public static Val Ringhorn_55_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4417], J.X(J.Get(self, N.pos, ref S[4418]), ref S[4419]), (J.Yn(J.Get(self, N.pos, ref S[4420]), ref S[4421]) + 2.4d), J.Z(J.Get(self, N.pos, ref S[4422]), ref S[4423]));
}
public static Val Ringhorn_55_backPoint(Val self) { Val f_671 = J.M(self, N.facing, ref S[4424]);
return (Val)new Three.Vector3((J.Xn(J.Get(self, N.pos, ref S[4425]), ref S[4426]) - (J.Xn(f_671, ref S[4427]) * 1.7d)), (J.Yn(J.Get(self, N.pos, ref S[4428]), ref S[4429]) + 2.4d), (J.Zn(J.Get(self, N.pos, ref S[4430]), ref S[4431]) - (J.Zn(f_671, ref S[4432]) * 1.7d)));
}
public static Val Ringhorn_55_behind(Val self, Val p_672) { double dx_673 = (J.Xn(p_672, ref S[4433]) - J.Xn(J.Get(self, N.pos, ref S[4434]), ref S[4435]));
double dz_674 = (J.Zn(p_672, ref S[4436]) - J.Zn(J.Get(self, N.pos, ref S[4437]), ref S[4438]));
double d_675 = (J.T(out double t227, Lib.Hypot(dx_673, dz_674)) ? t227 : 1d);
return (Val)(((((dx_673 * Lib.Sin(J.Gn(self, N.yaw, ref S[4441]))) + (dz_674 * Lib.Cos(J.Gn(self, N.yaw, ref S[4442])))) / d_675) < (-0.25d)));
}
public static Val Ringhorn_55_close(Val self) { if (J.Eq(J.Get(self, N.phase, ref S[4443]), (Val)("recover"))) { _ = J.Set(self, N.phT, ref S[4445], Lib.Min(J.Gn(self, N.phT, ref S[4444]), 0.5d));
}
return default(Val);
}
public static Val Ringhorn_55_blow(Val self, Val p_676, Val p225_1) { Val n_677 = J.Def(p225_1) ? p225_1 : (Val)(1d);
if (J.T(J.M(self, N.behind, ref S[4446], p_676))) { _ = J.M(self, N.hurt, ref S[4447], n_677, J.M(p_676, N.clone, ref S[4448]));
} else { _ = J.M(self, N.clang, ref S[4449], J.M(p_676, N.clone, ref S[4450]), n_677);
_ = J.Set(J.Get(J.Get(self, N.film, ref S[4453]), N.material, ref S[4454]), N.opacity, ref S[4455], 0.95d);
}
return default(Val);
}
public static Val Ringhorn_55_update(Val self, Val dt_678) { Val p_681 = default(Val);
double want_684 = default(double);
if (!J.T(J.M(self, N.tick, ref S[4456], dt_678))) { return default(Val);
}
Val G_679 = J.Get(self, N.G, ref S[4457]);
Val pl_680 = J.Get(G_679, N.player, ref S[4458]);
p_681 = J.Get(self, N.pos, ref S[4459]);
Val toP_682 = J.M(v3_30, N.set, ref S[4460], (J.Xn(J.Get(pl_680, N.pos, ref S[4461]), ref S[4462]) - J.Xn(p_681, ref S[4463])), 0d, (J.Zn(J.Get(pl_680, N.pos, ref S[4464]), ref S[4465]) - J.Zn(p_681, ref S[4466])));
double dP_683 = (J.T(out double t229, J.N(J.M(toP_682, N.length, ref S[4467]))) ? t229 : 1d);
want_684 = Lib.Atan2(J.Xn(toP_682, ref S[4468]), J.Zn(toP_682, ref S[4469]));
Val turn_685(double rate_688) { double d_689 = (want_684 - J.Gn(self, N.yaw, ref S[4470]));
_ = (d_689 = Lib.Atan2(Lib.Sin(d_689), Lib.Cos(d_689)));
_ = J.Set(self, N.yaw, ref S[4472], (J.Gn(self, N.yaw, ref S[4471]) + Lib.Max(((-rate_688) * J.N(dt_678)), Lib.Min((rate_688 * J.N(dt_678)), d_689))));
return default(Val);
}
Val walk_686(Val to_690, double sp_691) { double dx_692 = (J.Xn(to_690, ref S[4473]) - J.Xn(p_681, ref S[4474]));
double dz_693 = (J.Zn(to_690, ref S[4475]) - J.Zn(p_681, ref S[4476]));
double d_694 = Lib.Hypot(dx_692, dz_693);
if ((d_694 < 0.5d)) { return default(Val);
}
double nx_695 = (J.Xn(p_681, ref S[4477]) + (((dx_692 / d_694) * sp_691) * J.N(dt_678)));
double nz_696 = (J.Zn(p_681, ref S[4478]) + (((dz_693 / d_694) * sp_691) * J.N(dt_678)));
double gy_697 = M_world.groundAt_145(nx_695, nz_696, (J.Yn(p_681, ref S[4479]) + 2d));
if ((gy_697 > (J.Yn(p_681, ref S[4481]) - 2d))) { _ = J.Set(p_681, N.x, ref S[4482], nx_695);
_ = J.Set(p_681, N.z, ref S[4483], nz_696);
_ = J.Set(p_681, N.y, ref S[4484], gy_697);
}
return default(Val);
}
double away_687 = Lib.Hypot((J.Xn(p_681, ref S[4485]) - J.Xn(J.Get(self, N.home, ref S[4486]), ref S[4487])), (J.Zn(p_681, ref S[4488]) - J.Zn(J.Get(self, N.home, ref S[4489]), ref S[4490])));
if (J.Eq(J.Get(self, N.phase, ref S[4491]), (Val)("watch"))) { if ((away_687 > 2d)) { _ = walk_686(J.Get(self, N.home, ref S[4492]), 4.5d);
_ = J.Set(self, N.yaw, ref S[4508], (J.Gn(self, N.yaw, ref S[4493]) + (Lib.Atan2(Lib.Sin((Lib.Atan2((J.Xn(J.Get(self, N.home, ref S[4494]), ref S[4495]) - J.Xn(p_681, ref S[4496])), (J.Zn(J.Get(self, N.home, ref S[4497]), ref S[4498]) - J.Zn(p_681, ref S[4499]))) - J.Gn(self, N.yaw, ref S[4500]))), Lib.Cos((Lib.Atan2((J.Xn(J.Get(self, N.home, ref S[4501]), ref S[4502]) - J.Xn(p_681, ref S[4503])), (J.Zn(J.Get(self, N.home, ref S[4504]), ref S[4505]) - J.Zn(p_681, ref S[4506]))) - J.Gn(self, N.yaw, ref S[4507])))) * Lib.Min(1d, (J.N(dt_678) * 5d)))));
} else { _ = turn_685(2.4d);
}
_ = J.Set(self, N.head, ref S[4511], J.Add(J.Get(self, N.head, ref S[4509]), (Val)(((0d - J.N(J.Get(self, N.head, ref S[4510]))) * Lib.Min(1d, (J.N(dt_678) * 4d))))));
if ((J.Set(self, N.shotT, ref S[4515], (J.Gn(self, N.shotT, ref S[4514]) - J.N(dt_678))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4516], 1.7d);
Val f_698 = J.M(self, N.facing, ref S[4517]);
_ = J.M(self, N.shoot, ref S[4518], (Val)new Three.Vector3((J.Xn(p_681, ref S[4519]) + (J.Xn(f_698, ref S[4520]) * 2.2d)), (J.Yn(p_681, ref S[4521]) + 5.8d), (J.Zn(p_681, ref S[4522]) + (J.Zn(f_698, ref S[4523]) * 2.2d))), (Val)new Three.Vector3(J.X(J.Get(pl_680, N.pos, ref S[4524]), ref S[4525]), (J.Yn(J.Get(pl_680, N.pos, ref S[4526]), ref S[4527]) + 1d), J.Z(J.Get(pl_680, N.pos, ref S[4528]), ref S[4529])), 12d, 12101887d, 0.25d);
}
if (((J.Set(self, N.phT, ref S[4533], (J.Gn(self, N.phT, ref S[4532]) - J.N(dt_678))) <= 0d) && (away_687 < 2.5d))) { _ = J.Set(self, N.phase, ref S[4534], "lower");
_ = J.Set(self, N.phT, ref S[4535], 0.7d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4536]), (Val)("lower"))) { _ = turn_685(3d);
_ = J.Set(self, N.head, ref S[4538], Lib.Min(1d, J.N(J.Add(J.Get(self, N.head, ref S[4537]), (Val)((J.N(dt_678) * 2d))))));
if ((J.Set(self, N.phT, ref S[4542], (J.Gn(self, N.phT, ref S[4541]) - J.N(dt_678))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4543], "charge");
_ = J.Set(self, N.phT, ref S[4544], 1.1d);
_ = J.M(J.Get(self, N.vel, ref S[4545]), N.set, ref S[4546], ((J.Xn(toP_682, ref S[4547]) / dP_683) * 15d), 0d, ((J.Zn(toP_682, ref S[4548]) / dP_683) * 15d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_679, N.shake, ref S[4549], 0.3d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4550]), (Val)("charge"))) { double nx_699 = (J.Xn(p_681, ref S[4551]) + (J.Xn(J.Get(self, N.vel, ref S[4552]), ref S[4553]) * J.N(dt_678)));
double nz_700 = (J.Zn(p_681, ref S[4554]) + (J.Zn(J.Get(self, N.vel, ref S[4555]), ref S[4556]) * J.N(dt_678)));
double gy_701 = M_world.groundAt_145(nx_699, nz_700, (J.Yn(p_681, ref S[4557]) + 2d));
if (((gy_701 < (J.Yn(p_681, ref S[4559]) - 2.5d)) || (Lib.Hypot((nx_699 - J.Xn(J.Get(self, N.home, ref S[4564]), ref S[4565])), (nz_700 - J.Zn(J.Get(self, N.home, ref S[4566]), ref S[4567]))) > 12d))) { _ = J.Set(self, N.phT, ref S[4568], 0d);
} else { _ = J.Set(p_681, N.x, ref S[4569], nx_699);
_ = J.Set(p_681, N.z, ref S[4570], nz_700);
_ = J.Set(p_681, N.y, ref S[4571], gy_701);
}
if ((Lib.Random() < (J.N(dt_678) * 25d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[4572], J.X(p_681, ref S[4573]), (J.Yn(p_681, ref S[4574]) + 0.2d), J.Z(p_681, ref S[4575])), J.O(L5, ((-J.Xn(J.Get(self, N.vel, ref S[4576]), ref S[4577])) * 0.1d), 1.5d, ((-J.Zn(J.Get(self, N.vel, ref S[4578]), ref S[4579])) * 0.1d)), J.O(L6, 11050176d, 0.5d, 0.4d));
}
if ((J.Set(self, N.phT, ref S[4583], (J.Gn(self, N.phT, ref S[4582]) - J.N(dt_678))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4584], "recover");
_ = J.Set(self, N.phT, ref S[4585], 2.8d);
_ = J.Set(self, N.took, ref S[4586], 0d);
_ = J.M(self, N.ringOut, ref S[4587], J.M(p_681, N.clone, ref S[4588]), 12101887d, 9d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_679, N.hintOnce, ref S[4589], "ring-guard-back", "It is out of breath. Quick, get behind it!", 6d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[4590]), (Val)("recover"))) { _ = turn_685(0.45d);
_ = walk_686(J.Get(self, N.home, ref S[4591]), 1.5d);
_ = J.Set(self, N.head, ref S[4594], J.Add(J.Get(self, N.head, ref S[4592]), (Val)(((0.2d - J.N(J.Get(self, N.head, ref S[4593]))) * Lib.Min(1d, (J.N(dt_678) * 3d))))));
if ((J.Set(self, N.phT, ref S[4598], (J.Gn(self, N.phT, ref S[4597]) - J.N(dt_678))) <= 0d)) { _ = J.Set(self, N.phase, ref S[4599], "watch");
_ = J.Set(self, N.phT, ref S[4600], 3.2d);
_ = J.Set(self, N.took, ref S[4601], 0d);
}
}



_ = J.Set(J.Get(J.Get(self, N.neck, ref S[4605]), N.rotation, ref S[4606]), N.x, ref S[4607], (0.1d + (J.N(J.Get(self, N.head, ref S[4604])) * 0.75d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4608]), N.position, ref S[4609]), N.copy, ref S[4610], p_681);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4614]), N.rotation, ref S[4615]), N.y, ref S[4616], J.Get(self, N.yaw, ref S[4613]));
_ = J.M(J.Get(J.Get(self, N.backM, ref S[4617]), N.color, ref S[4618]), N.setHex, ref S[4619], ((J.Gn(self, N.hitT, ref S[4621]) > 0d) ? 16765562d : ((J.Gn(self, N.took, ref S[4624]) < J.N(J.Get(self, N.cap, ref S[4625]))) ? 9074888d : 3814480d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[4626]), N.scale, ref S[4627]), N.setScalar, ref S[4628], ((J.Gn(self, N.took, ref S[4631]) < J.N(J.Get(self, N.cap, ref S[4632]))) ? (2.4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[4633])) * 5d)) * 0.4d)) : 0.01d));
_ = J.Set(J.Tmp(out Val t232, J.Get(J.Get(self, N.film, ref S[4634]), N.material, ref S[4635])), N.opacity, ref S[4640], J.Add(J.Get(t232, N.opacity, ref S[4636]), (Val)(((0.35d - J.N(J.Get(J.Get(J.Get(self, N.film, ref S[4637]), N.material, ref S[4638]), N.opacity, ref S[4639]))) * Lib.Min(1d, (J.N(dt_678) * 4d))))));
_ = J.M(self, N.touch, ref S[4641], (J.Eq(J.Get(self, N.phase, ref S[4642]), (Val)("charge")) ? 2.5d : 2.1d), 4.5d);
return default(Val);
}
public static Val Ringhorn_55_fireAt(Val self, Val pos_702, Val r_703) { if ((!J.T(J.Get(self, N.awake, ref S[4643])) || (J.N(J.M(pos_702, N.distanceTo, ref S[4646], J.M(self, N.hitSphere, ref S[4647]))) > J.N(J.Add((Val)(2.6d), r_703))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4648], pos_702);
return (Val)(true);
}
public static Val Ringhorn_55_waterAt(Val self, Val pos_704, Val r_705) { if ((!J.T(J.Get(self, N.awake, ref S[4649])) || (J.N(J.M(pos_704, N.distanceTo, ref S[4652], J.M(self, N.hitSphere, ref S[4653]))) > J.N(J.Add((Val)(2.6d), r_705))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4654], pos_704);
return (Val)(true);
}
public static Val Ringhorn_55_gust(Val self, Val pl_706, Val f_707) { if (!J.T(J.Get(self, N.awake, ref S[4655]))) { return default(Val);
}
double dx_708 = (J.Xn(J.Get(self, N.pos, ref S[4656]), ref S[4657]) - J.Xn(J.Get(pl_706, N.pos, ref S[4658]), ref S[4659]));
double dz_709 = (J.Zn(J.Get(self, N.pos, ref S[4660]), ref S[4661]) - J.Zn(J.Get(pl_706, N.pos, ref S[4662]), ref S[4663]));
double d_710 = (J.T(out double t233, Lib.Hypot(dx_708, dz_709)) ? t233 : 1d);
if (((d_710 < 11d) && ((((dx_708 * J.Xn(f_707, ref S[4666])) + (dz_709 * J.Zn(f_707, ref S[4667]))) / d_710) > 0.6d))) { _ = J.M(self, N.blow, ref S[4668], J.Get(pl_706, N.pos, ref S[4669]));
}
return default(Val);
}
public static Val Ringhorn_55_windHit(Val self, Val B_711) { _ = J.M(self, N.blow, ref S[4670], J.Get(B_711, N.c, ref S[4671]));
return default(Val);
}
public static Val Ringhorn_55_pound(Val self, Val p_712) { if ((J.T(J.Get(self, N.awake, ref S[4672])) && (Lib.Hypot((J.Xn(p_712, ref S[4679]) - J.Xn(J.Get(self, N.pos, ref S[4680]), ref S[4681])), (J.Zn(p_712, ref S[4682]) - J.Zn(J.Get(self, N.pos, ref S[4683]), ref S[4684]))) < 3.8d))) { _ = J.M(self, N.blow, ref S[4685], p_712, 2d);
}
return default(Val);
}
public static Val Ringhorn_55_solidHit(Val self, Val pos_713) { return (J.T(out Val t234, J.Get(self, N.awake, ref S[4686])) ? (Val)((J.N(J.M(pos_713, N.distanceTo, ref S[4689], J.M(self, N.hitSphere, ref S[4690]))) < 2d)) : t234);
}
public static Val Ringhorn_55_targets(Val self, Val consider_714) { if (!J.T(J.Get(self, N.awake, ref S[4691]))) { return default(Val);
}
if (J.T(J.M(self, N.behind, ref S[4692], J.Get(J.Get(J.Get(self, N.G, ref S[4693]), N.player, ref S[4694]), N.pos, ref S[4695])))) { _ = J.C(consider_714, J.M(self, N.backPoint, ref S[4696]), 0.5d);
}
return default(Val);
}
public static Val Frostbark_56_ctor(Val self, Val G_715) { Val bark_716 = default(Val);
Val b_718 = default(Val);
_ = Guardian_36_ctor(self, G_715, "year", "the Frostbark", "year", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[4697], "heart24");
_ = J.Set(self, N.intro, ref S[4698], "It keeps the wood in winter");
_ = J.Set(self, N.hint, ref S[4699], "Frost bark turns every blow. Bring summer: ember at the season stone in its glade, then burn it before it roars the winter back.");
_ = J.Set(self, N.home, ref S[4700], M_world.P_148((Val)("year"), 18d, 16d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[4701]), N.copy, ref S[4702], J.Get(self, N.home, ref S[4703]));
_ = J.Set(self, N.yaw, ref S[4704], 0d);
_ = J.Set(self, N.shotT, ref S[4705], 2d);
_ = J.Set(self, N.ringT, ref S[4706], 5d);
_ = J.Set(self, N.sumT, ref S[4707], 0d);
_ = J.Set(self, N.healT, ref S[4708], 0d);
bark_716 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 5914672d, true)));
_ = J.Set(self, N.leafM, ref S[4709], M_flora.leafMat_17(J.O(L2, 15266040d)));
Val add_717(Val par_719, Val geo_720, Val mat_721, double x_722, double y_723, double z_724) { Val m_725 = (Val)new Three.Mesh(geo_720, mat_721);
_ = J.M(J.Get(m_725, N.position, ref S[4710]), N.set, ref S[4711], x_722, y_723, z_724);
_ = J.Set(m_725, N.castShadow, ref S[4712], true);
_ = J.M(par_719, N.add, ref S[4713], m_725);
return m_725;
}
b_718 = J.Set(self, N.body, ref S[4714], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[4715]), N.add, ref S[4716], b_718);
_ = add_717(b_718, (Val)new Three.CylinderGeometry(1d, 1.5d, 5.2d, 8d), bark_716, 0d, 2.6d, 0d);
{ Arr t235 = (kept137 ??= J.It(J.A((-1d), 1d))); for (int it235 = 0; it235 < t235.n; it235++) { Val e_726 = t235.a[it235];
{ _ = J.Set(J.Get(add_717(b_718, (Val)new Three.CylinderGeometry(0.4d, 0.6d, 1.6d, 6d), bark_716, (J.N(e_726) * 0.9d), 0.5d, 0d), N.rotation, ref S[4718]), N.z, ref S[4719], (J.N(e_726) * 0.4d));
} } }
_ = J.Set(self, N.arms, ref S[4730], J.M(J.A((-1d), 1d), N.map, ref S[4720], J.F1((_238, e_727) => { Val piv_728 = (Val)new Three.Group();
_ = J.M(J.Get(piv_728, N.position, ref S[4721]), N.set, ref S[4722], (J.N(e_727) * 1.1d), 4d, 0d);
_ = J.M(b_718, N.add, ref S[4723], piv_728);
_ = J.Set(J.Get(add_717(piv_728, (Val)new Three.CylinderGeometry(0.22d, 0.38d, 3d, 6d), bark_716, (J.N(e_727) * 1.2d), 0.6d, 0d), N.rotation, ref S[4725]), N.z, ref S[4726], ((-J.N(e_727)) * 1d));
{ double k_729 = 0d;
for (; (k_729 < 2d); k_729++) { { _ = J.Set(J.Get(add_717(piv_728, (Val)new Three.CylinderGeometry(0.08d, 0.14d, 1d, 5d), bark_716, (J.N(e_727) * (2.2d + (k_729 * 0.3d))), (1.4d + (k_729 * 0.4d)), ((k_729 - 0.5d) * 0.6d)), N.rotation, ref S[4728]), N.z, ref S[4729], ((-J.N(e_727)) * 0.4d));
} } }
return piv_728;
})));
_ = J.Set(self, N.crown, ref S[4731], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.crown, ref S[4734]), N.position, ref S[4735]), N.y, ref S[4736], 6.2d);
_ = J.M(b_718, N.add, ref S[4737], J.Get(self, N.crown, ref S[4738]));
{ double k_730 = 0d;
for (; (k_730 < 6d); k_730++) { { double a_731 = ((k_730 / 6d) * 6.283d);
_ = J.M(J.Get(add_717(J.Get(self, N.crown, ref S[4739]), M_flora.clump_31(240d, 0.17d), J.Get(self, N.leafM, ref S[4740]), (Lib.Cos(a_731) * 1.6d), ((k_730 % 3d) * 0.4d), (Lib.Sin(a_731) * 1.6d)), N.scale, ref S[4741]), N.setScalar, ref S[4742], (1.7d + ((k_730 % 2d) * 0.4d)));
} } }
_ = J.M(J.Get(add_717(J.Get(self, N.crown, ref S[4743]), M_flora.clump_31(240d, 0.17d), J.Get(self, N.leafM, ref S[4744]), 0d, 0.9d, 0d), N.scale, ref S[4745]), N.setScalar, ref S[4746], 2.1d);
{ Arr t240 = (kept138 ??= J.It(J.A((-1d), 1d))); for (int it240 = 0; it240 < t240.n; it240++) { Val e_732 = t240.a[it240];
{ _ = add_717(b_718, (Val)new Three.SphereGeometry(0.16d, 6d, 5d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10150143d)), (J.N(e_732) * 0.42d), 4.3d, 1.15d);
} } }
_ = J.Set(self, N.eyeG, ref S[4747], M_fx.glowSprite_24((Val)(10150143d), 0.01d, 0.6d));
_ = J.M(J.Get(J.Get(self, N.eyeG, ref S[4748]), N.position, ref S[4749]), N.set, ref S[4750], 0d, 4.3d, 1.3d);
_ = J.M(b_718, N.add, ref S[4751], J.Get(self, N.eyeG, ref S[4752]));
_ = J.Set(self, N.frost, ref S[4753], add_717(b_718, (Val)new Three.CylinderGeometry(1.35d, 1.8d, 5.6d, 8d), (Val)new Three.MeshLambertMaterial(J.O(L22, 13627135d, true, 0.45d, false)), 0d, 2.8d, 0d));
_ = J.M(self, N.sleepPose, ref S[4754]);
return default(Val);
}
public static Val Frostbark_56_get_armored(Val self) { return (Val)(!J.Eq((J.NN(out Val t241, J.Get(J.Get(J.Get(self, N.G, ref S[4755]), N.state, ref S[4756]), N.year, ref S[4757])) ? J.Get(t241, N.season, ref S[4758]) : default(Val)), (Val)("summer")));
}
public static Val Frostbark_56_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[4759]), N.copy, ref S[4760], J.Get(self, N.home, ref S[4761]));
_ = J.Set(self, N.yaw, ref S[4762], 0d);
_ = J.Set(self, N.sumT, ref S[4763], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4764]), N.position, ref S[4765]), N.copy, ref S[4766], J.Get(self, N.pos, ref S[4767]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4770]), N.rotation, ref S[4771]), N.y, ref S[4772], 0d);
_ = J.Set(J.Get(self, N.obj, ref S[4775]), N.visible, ref S[4776], !J.T(J.Get(self, N.dead, ref S[4774])));
return default(Val);
}
public static Val Frostbark_56_wake(Val self) { _ = Guardian_36_wake(self);
if (J.NN(out Val t244, J.Get(J.Get(self, N.G, ref S[4777]), N.year, ref S[4778]))) { _ = J.M(t244, N.setSeason, ref S[4779], "winter", J.O(L23, J.M(J.Get(self, N.pos, ref S[4780]), N.clone, ref S[4781]))); }
return default(Val);
}
public static Val Frostbark_56_roar(Val self) { Val G_733 = J.Get(self, N.G, ref S[4782]);
_ = J.Set(self, N.sumT, ref S[4783], 0d);
_ = J.Set(self, N.took, ref S[4784], 0d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(G_733, N.shake, ref S[4785], 0.5d);
_ = J.M(self, N.ringOut, ref S[4786], J.M(J.Get(self, N.pos, ref S[4787]), N.clone, ref S[4788]), 12575999d, 9d);
if (J.NN(out Val t245, J.Get(G_733, N.year, ref S[4789]))) { _ = J.M(t245, N.setSeason, ref S[4790], "winter", J.O(L23, J.M(J.Get(self, N.pos, ref S[4791]), N.clone, ref S[4792]))); }
_ = J.M(J.Get(G_733, N.ui, ref S[4793]), N.hint, ref S[4794], "It roars the winter back.", 3d);
return default(Val);
}
public static Val Frostbark_56_close(Val self) { _ = J.Set(self, N.sumT, ref S[4796], Lib.Max(J.N(J.Get(self, N.sumT, ref S[4795])), 8.2d));
return default(Val);
}
public static Val Frostbark_56_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[4797], J.X(J.Get(self, N.pos, ref S[4798]), ref S[4799]), (J.Yn(J.Get(self, N.pos, ref S[4800]), ref S[4801]) + 3.2d), J.Z(J.Get(self, N.pos, ref S[4802]), ref S[4803]));
}
public static Val Frostbark_56_update(Val self, Val dt_734) { if (!J.T(J.M(self, N.tick, ref S[4804], dt_734))) { return default(Val);
}
Val G_735 = J.Get(self, N.G, ref S[4805]);
Val pl_736 = J.Get(G_735, N.player, ref S[4806]);
Val p_737 = J.Get(self, N.pos, ref S[4807]);
Val sea_738 = (J.NN(out Val t246, J.Get(J.Get(G_735, N.state, ref S[4808]), N.year, ref S[4809])) ? J.Get(t246, N.season, ref S[4810]) : default(Val));
Val toP_739 = J.M(v3_30, N.set, ref S[4811], (J.Xn(J.Get(pl_736, N.pos, ref S[4812]), ref S[4813]) - J.Xn(p_737, ref S[4814])), 0d, (J.Zn(J.Get(pl_736, N.pos, ref S[4815]), ref S[4816]) - J.Zn(p_737, ref S[4817])));
double dP_740 = (J.T(out double t247, J.N(J.M(toP_739, N.length, ref S[4818]))) ? t247 : 1d);
double d_741 = (Lib.Atan2(J.Xn(toP_739, ref S[4819]), J.Zn(toP_739, ref S[4820])) - J.Gn(self, N.yaw, ref S[4821]));
_ = (d_741 = Lib.Atan2(Lib.Sin(d_741), Lib.Cos(d_741)));
_ = J.Set(self, N.yaw, ref S[4823], (J.Gn(self, N.yaw, ref S[4822]) + Lib.Max(((-2d) * J.N(dt_734)), Lib.Min((2d * J.N(dt_734)), d_741))));
double sp_742 = (J.Eq(sea_738, (Val)("summer")) ? 0.8d : 1.8d);
if ((dP_740 > 4d)) { double nx_743 = (J.Xn(p_737, ref S[4824]) + (((J.Xn(toP_739, ref S[4825]) / dP_740) * sp_742) * J.N(dt_734)));
double nz_744 = (J.Zn(p_737, ref S[4826]) + (((J.Zn(toP_739, ref S[4827]) / dP_740) * sp_742) * J.N(dt_734)));
double gy_745 = M_world.groundAt_145(nx_743, nz_744, (J.Yn(p_737, ref S[4828]) + 2d));
if (((gy_745 > (J.Yn(p_737, ref S[4830]) - 2d)) && (Lib.Hypot((nx_743 - J.Xn(J.Get(self, N.home, ref S[4835]), ref S[4836])), (nz_744 - J.Zn(J.Get(self, N.home, ref S[4837]), ref S[4838]))) < 10d))) { _ = J.Set(p_737, N.x, ref S[4839], nx_743);
_ = J.Set(p_737, N.z, ref S[4840], nz_744);
_ = J.Set(p_737, N.y, ref S[4841], gy_745);
}
}
if (J.Eq(sea_738, (Val)("summer"))) { _ = J.Set(self, N.sumT, ref S[4843], J.Add(J.Get(self, N.sumT, ref S[4842]), dt_734));
if ((J.N(J.Get(self, N.sumT, ref S[4845])) > 9d)) { _ = J.M(self, N.roar, ref S[4846]);
} else { _ = J.M(G_735, N.hintOnce, ref S[4847], "year-guard-thaw", "Its bark is thawing. Burn it!", 5d);
}
} else { _ = J.Set(self, N.sumT, ref S[4848], 0d);
if ((J.Set(self, N.shotT, ref S[4852], (J.Gn(self, N.shotT, ref S[4851]) - J.N(dt_734))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[4853], 2.2d);
Val f_746 = J.M(v3b_31, N.set, ref S[4854], Lib.Sin(J.Gn(self, N.yaw, ref S[4855])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[4856])));
_ = J.M(self, N.shoot, ref S[4857], (Val)new Three.Vector3((J.Xn(p_737, ref S[4858]) + (J.Xn(f_746, ref S[4859]) * 1.6d)), (J.Yn(p_737, ref S[4860]) + 5d), (J.Zn(p_737, ref S[4861]) + (J.Zn(f_746, ref S[4862]) * 1.6d))), (Val)new Three.Vector3((J.Xn(J.Get(pl_736, N.pos, ref S[4863]), ref S[4864]) + (J.Xn(J.Get(pl_736, N.vel, ref S[4865]), ref S[4866]) * 0.4d)), (J.Yn(J.Get(pl_736, N.pos, ref S[4867]), ref S[4868]) + 0.8d), (J.Zn(J.Get(pl_736, N.pos, ref S[4869]), ref S[4870]) + (J.Zn(J.Get(pl_736, N.vel, ref S[4871]), ref S[4872]) * 0.4d))), 13d, 12575999d, 0.5d);
}
if ((J.Set(self, N.ringT, ref S[4876], (J.N(J.Get(self, N.ringT, ref S[4875])) - J.N(dt_734))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[4877], ((dP_740 < 9d) ? 4d : 6.5d));
_ = J.M(self, N.ringOut, ref S[4878], J.M(p_737, N.clone, ref S[4879]), 9093344d, 8d);
}
if (((J.Eq(sea_738, (Val)("spring")) && (J.Gn(self, N.hp, ref S[4882]) < J.Gn(self, N.maxHp, ref S[4883]))) && (J.Set(self, N.healT, ref S[4887], (J.Gn(self, N.healT, ref S[4886]) - J.N(dt_734))) <= 0d))) { _ = J.Set(self, N.healT, ref S[4888], 2.5d);
_ = J.Set(self, N.hp, ref S[4890], (J.Gn(self, N.hp, ref S[4889]) + 1d));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[4891]), N.clone, ref S[4892]), J.O(L1, 16d, 9101424d, 4d, 0.6d, 0.4d, 2d));
_ = J.M(G_735, N.hintOnce, ref S[4893], "year-guard-heal", "Spring rain heals it. Not spring!", 5d);
}
}
_ = J.Set(J.Get(self, N.frost, ref S[4896]), N.visible, ref S[4897], J.Get(self, N.armored, ref S[4895]));
_ = J.M(J.Get(J.Get(self, N.leafM, ref S[4898]), N.color, ref S[4899]), N.setHex, ref S[4900], (J.T(out Val t249, J.GetK(J.O(L24, 10150000d, 4889146d, 14711338d, 15266040d), sea_738)) ? t249 : (Val)(15266040d)));
_ = J.M(J.Get(self, N.arms, ref S[4901]), N.forEach, ref S[4902], J.F2((_246, a_747, i_748) => (Val)(J.Set(J.Get(a_747, N.rotation, ref S[4905]), N.x, ref S[4906], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[4904])) * 2d) + (J.N(i_748) * 3d))) * 0.3d)))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[4910]), N.rotation, ref S[4911]), N.z, ref S[4912], (Lib.Sin((J.N(J.Get(self, N.t, ref S[4909])) * 1.3d)) * 0.05d));
_ = J.M(J.Get(J.Get(self, N.eyeG, ref S[4913]), N.scale, ref S[4914]), N.setScalar, ref S[4915], ((J.Gn(self, N.hitT, ref S[4917]) > 0d) ? 3d : 1.5d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[4918]), N.position, ref S[4919]), N.copy, ref S[4920], p_737);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[4924]), N.rotation, ref S[4925]), N.y, ref S[4926], J.Get(self, N.yaw, ref S[4923]));
_ = J.M(self, N.touch, ref S[4927], 1.9d, 6d);
return default(Val);
}
public static Val Frostbark_56_blow(Val self, Val pos_749, Val n_750) { if (J.T(J.Get(self, N.armored, ref S[4928]))) { _ = J.M(self, N.clang, ref S[4929], J.M(pos_749, N.clone, ref S[4930]), n_750);
} else { _ = J.M(self, N.hurt, ref S[4931], n_750, J.M(pos_749, N.clone, ref S[4932]));
}
return default(Val);
}
public static Val Frostbark_56_fireAt(Val self, Val pos_751, Val r_752) { if ((!J.T(J.Get(self, N.awake, ref S[4933])) || (J.N(J.M(pos_751, N.distanceTo, ref S[4936], J.M(self, N.hitSphere, ref S[4937]))) > J.N(J.Add((Val)(2.6d), r_752))))) { return (Val)(false);
}
_ = J.M(self, N.blow, ref S[4938], pos_751, 2d);
return (Val)(true);
}
public static Val Frostbark_56_waterAt(Val self, Val pos_753, Val r_754) { if ((!J.T(J.Get(self, N.awake, ref S[4939])) || (J.N(J.M(pos_753, N.distanceTo, ref S[4942], J.M(self, N.hitSphere, ref S[4943]))) > J.N(J.Add((Val)(2.6d), r_754))))) { return (Val)(false);
}
_ = J.M(self, N.clang, ref S[4944], J.M(pos_753, N.clone, ref S[4945]));
return (Val)(true);
}
public static Val Frostbark_56_pound(Val self, Val p_755) { if ((J.T(J.Get(self, N.awake, ref S[4946])) && (Lib.Hypot((J.Xn(p_755, ref S[4953]) - J.Xn(J.Get(self, N.pos, ref S[4954]), ref S[4955])), (J.Zn(p_755, ref S[4956]) - J.Zn(J.Get(self, N.pos, ref S[4957]), ref S[4958]))) < 3.8d))) { _ = J.M(self, N.blow, ref S[4959], p_755, 1d);
}
return default(Val);
}
public static Val Frostbark_56_solidHit(Val self, Val pos_756) { return (J.T(out Val t253, J.Get(self, N.awake, ref S[4960])) ? (Val)((J.N(J.M(pos_756, N.distanceTo, ref S[4963], J.M(self, N.hitSphere, ref S[4964]))) < 2d)) : t253);
}
public static Val Frostbark_56_targets(Val self, Val consider_757, Val wantFire_758) { if (!J.T(J.Get(self, N.awake, ref S[4965]))) { return default(Val);
}
if ((!J.T(J.Get(self, N.armored, ref S[4966])) && (J.T(wantFire_758) || J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[4967]), N.spells, ref S[4968]), N.kind, ref S[4969]), (Val)("ember"))))) { _ = J.C(consider_757, J.M(J.M(self, N.hitSphere, ref S[4970]), N.clone, ref S[4971]), 0.5d);
}
return default(Val);
}
public static Val Haywarden_57_ctor(Val self, Val G_759) { _ = Guardian_36_ctor(self, G_759, "tind", "the Haywarden", "tind", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[4972], "heart25");
_ = J.Set(self, N.intro, ref S[4973], "It keeps the heath from burning");
_ = J.Set(self, N.hint, ref S[4974], "Soaked straw will not burn. Dry it first: gust it, or drive a grass fire into it. Then set it alight.");
_ = J.Set(self, N.home, ref S[4975], M_world.P_148((Val)("tind"), (-20d), 22d, 0d));
_ = J.M(J.Get(self, N.pos, ref S[4976]), N.copy, ref S[4977], J.Get(self, N.home, ref S[4978]));
_ = J.Set(self, N.yaw, ref S[4979], 0d);
_ = J.Set(self, N.shotT, ref S[4980], 2.5d);
_ = J.Set(self, N.ringT, ref S[4981], 6d);
_ = J.Set(self, N.wetK, ref S[4982], 1d);
_ = J.Set(self, N.burnT, ref S[4983], 0d);
_ = J.Set(self, N.tickT, ref S[4984], 0d);
_ = J.Set(self, N.dryT, ref S[4985], 0d);
_ = J.Set(self, N.trough, ref S[4986], M_world.P_148((Val)("tind"), (-26d), 27d, 0d));
_ = J.Set(J.Get(self, N.trough, ref S[4994]), N.y, ref S[4995], M_world.groundAt_145(J.Xn(J.Get(self, N.trough, ref S[4988]), ref S[4989]), J.Zn(J.Get(self, N.trough, ref S[4990]), ref S[4991]), (J.Yn(J.Get(self, N.trough, ref S[4992]), ref S[4993]) + 6d)));
Val L_760(double c_766) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_766, true)));
_ = J.Set(self, N.strawM, ref S[4996], M_beasts.skin_7(J.O(L2, 9075788d)));
_ = J.Set(self, N.sackM, ref S[4997], M_beasts.skin_7(default(Val)));
Val wood_761 = L_760(6965808d);
Val add_762(Val par_767, Val geo_768, Val mat_769, double x_770, double y_771, double z_772) { Val m_773 = (Val)new Three.Mesh(geo_768, mat_769);
_ = J.M(J.Get(m_773, N.position, ref S[4998]), N.set, ref S[4999], x_770, y_771, z_772);
_ = J.Set(m_773, N.castShadow, ref S[5000], true);
_ = J.M(par_767, N.add, ref S[5001], m_773);
return m_773;
}
Val b_763 = J.Set(self, N.body, ref S[5002], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[5003]), N.add, ref S[5004], b_763);
_ = J.M(M_beasts.BEASTS_24, N.haywarden, ref S[5005], b_763, J.Get(self, N.strawM, ref S[5006]), J.Get(self, N.sackM, ref S[5007]));
_ = J.Set(self, N.glow, ref S[5008], M_fx.glowSprite_24((Val)(16742944d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[5011]), N.position, ref S[5012]), N.y, ref S[5013], 4d);
_ = J.M(b_763, N.add, ref S[5014], J.Get(self, N.glow, ref S[5015]));
Val tr_764 = J.Set(self, N.troughM, ref S[5016], lvl_35((Val)new Three.Group(), (Val)("tind")));
_ = J.M(J.Get(tr_764, N.position, ref S[5017]), N.copy, ref S[5018], J.Get(self, N.trough, ref S[5019]));
_ = J.M(J.Get(G_759, N.scene, ref S[5020]), N.add, ref S[5021], tr_764);
_ = add_762(tr_764, (Val)new Three.BoxGeometry(3.4d, 0.9d, 1.6d), wood_761, 0d, 0.45d, 0d);
Val wm_765 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(3d, 1.2d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 4885176d))));
_ = J.Set(J.Get(wm_765, N.rotation, ref S[5023]), N.x, ref S[5024], ((-Math.PI) / 2d));
_ = J.Set(J.Get(wm_765, N.position, ref S[5026]), N.y, ref S[5027], 0.82d);
_ = J.M(tr_764, N.add, ref S[5028], wm_765);
_ = J.M(self, N.sleepPose, ref S[5029]);
return default(Val);
}
public static Val Haywarden_57_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[5030]), N.copy, ref S[5031], J.Get(self, N.home, ref S[5032]));
_ = J.Set(self, N.yaw, ref S[5033], 0d);
_ = J.Set(self, N.wetK, ref S[5034], 1d);
_ = J.Set(self, N.burnT, ref S[5035], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5036]), N.position, ref S[5037]), N.copy, ref S[5038], J.Get(self, N.pos, ref S[5039]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[5042]), N.rotation, ref S[5043]), N.y, ref S[5044], 0d);
_ = J.Set(J.Get(self, N.obj, ref S[5047]), N.visible, ref S[5048], !J.T(J.Get(self, N.dead, ref S[5046])));
_ = J.M(self, N.paint, ref S[5049]);
return default(Val);
}
public static Val Haywarden_57_paint(Val self) { double k_774 = ((J.Gn(self, N.burnT, ref S[5051]) > 0d) ? 0d : J.Gn(self, N.wetK, ref S[5052]));
_ = J.M(J.M(J.Get(J.Get(self, N.strawM, ref S[5053]), N.color, ref S[5054]), N.setHex, ref S[5055], 14729312d), N.lerp, ref S[5056], J.M(v3c_58, N.setHex, ref S[5057], 9075788d), k_774);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[5058]), N.scale, ref S[5059]), N.setScalar, ref S[5060], ((J.Gn(self, N.burnT, ref S[5062]) > 0d) ? 7d : 0.01d));
return default(Val);
}
public static Val Haywarden_57_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[5063], J.X(J.Get(self, N.pos, ref S[5064]), ref S[5065]), (J.Yn(J.Get(self, N.pos, ref S[5066]), ref S[5067]) + 3.8d), J.Z(J.Get(self, N.pos, ref S[5068]), ref S[5069]));
}
public static Val Haywarden_57_ignite(Val self) { Val G_775 = J.Get(self, N.G, ref S[5070]);
if ((J.Gn(self, N.burnT, ref S[5072]) > 0d)) { return default(Val);
}
_ = J.Set(self, N.wetK, ref S[5073], 0d);
_ = J.Set(self, N.burnT, ref S[5074], 7d);
_ = J.Set(self, N.tickT, ref S[5075], 0.4d);
_ = J.Set(self, N.took, ref S[5076], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5077]), N.clone, ref S[5078]), J.O(L1, 50d, 16747056d, 8d, 0.8d, 0.6d, 3d));
_ = J.M(J.Get(G_775, N.ui, ref S[5079]), N.hint, ref S[5080], "It is alight! Anything hurts it now.", 3d);
return default(Val);
}
public static Val Haywarden_57_douse(Val self, Val by_776) { Val G_777 = J.Get(self, N.G, ref S[5081]);
_ = J.Set(self, N.burnT, ref S[5082], 0d);
_ = J.Set(self, N.wetK, ref S[5083], 1d);
_ = J.Set(self, N.took, ref S[5084], 0d);
_ = J.Set(self, N.soakT, ref S[5085], 3d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5086]), N.clone, ref S[5087]), J.O(L1, 40d, 13162728d, 6d, 0.8d, 0.6d, 3d));
if (J.Eq(by_776, (Val)("trough"))) { _ = J.M(J.Get(G_777, N.ui, ref S[5088]), N.hint, ref S[5089], "It soaks itself in its trough. Dry it again.", 3d);
}
return default(Val);
}
public static Val Haywarden_57_close(Val self) { _ = J.Set(self, N.burnT, ref S[5091], Lib.Min(J.Gn(self, N.burnT, ref S[5090]), 0.05d));
return default(Val);
}
public static Val Haywarden_57_update(Val self, Val dt_778) { if (!J.T(J.M(self, N.tick, ref S[5092], dt_778))) { return default(Val);
}
Val G_779 = J.Get(self, N.G, ref S[5093]);
Val pl_780 = J.Get(G_779, N.player, ref S[5094]);
Val p_781 = J.Get(self, N.pos, ref S[5095]);
Val T_782 = J.Get(G_779, N.tind, ref S[5096]);
Val toP_783 = J.M(v3_30, N.set, ref S[5097], (J.Xn(J.Get(pl_780, N.pos, ref S[5098]), ref S[5099]) - J.Xn(p_781, ref S[5100])), 0d, (J.Zn(J.Get(pl_780, N.pos, ref S[5101]), ref S[5102]) - J.Zn(p_781, ref S[5103])));
double dP_784 = (J.T(out double t260, J.N(J.M(toP_783, N.length, ref S[5104]))) ? t260 : 1d);
if ((J.Gn(self, N.burnT, ref S[5106]) > 0d)) { _ = J.Set(self, N.burnT, ref S[5108], (J.Gn(self, N.burnT, ref S[5107]) - J.N(dt_778)));
Val tt_785 = J.M(v3b_31, N.set, ref S[5109], (J.Xn(J.Get(self, N.trough, ref S[5110]), ref S[5111]) - J.Xn(p_781, ref S[5112])), 0d, (J.Zn(J.Get(self, N.trough, ref S[5113]), ref S[5114]) - J.Zn(p_781, ref S[5115])));
double dT_786 = (J.T(out double t261, J.N(J.M(tt_785, N.length, ref S[5116]))) ? t261 : 1d);
_ = J.Set(self, N.yaw, ref S[5124], (J.Gn(self, N.yaw, ref S[5117]) + (Lib.Atan2(Lib.Sin((Lib.Atan2(J.Xn(tt_785, ref S[5118]), J.Zn(tt_785, ref S[5119])) - J.Gn(self, N.yaw, ref S[5120]))), Lib.Cos((Lib.Atan2(J.Xn(tt_785, ref S[5121]), J.Zn(tt_785, ref S[5122])) - J.Gn(self, N.yaw, ref S[5123])))) * Lib.Min(1d, (J.N(dt_778) * 4d)))));
if ((dT_786 > 1.8d)) { _ = J.Set(p_781, N.x, ref S[5127], (J.Xn(p_781, ref S[5125]) + (((J.Xn(tt_785, ref S[5126]) / dT_786) * 3.2d) * J.N(dt_778))));
_ = J.Set(p_781, N.z, ref S[5130], (J.Zn(p_781, ref S[5128]) + (((J.Zn(tt_785, ref S[5129]) / dT_786) * 3.2d) * J.N(dt_778))));
_ = J.Set(p_781, N.y, ref S[5134], M_world.groundAt_145(J.Xn(p_781, ref S[5131]), J.Zn(p_781, ref S[5132]), (J.Yn(p_781, ref S[5133]) + 2d)));
}
if ((J.Set(self, N.tickT, ref S[5138], (J.Gn(self, N.tickT, ref S[5137]) - J.N(dt_778))) <= 0d)) { _ = J.Set(self, N.tickT, ref S[5139], 1.4d);
_ = J.M(self, N.hurt, ref S[5140], 1d, J.M(J.M(self, N.hitSphere, ref S[5141]), N.clone, ref S[5142]));
}
if (J.NN(out Val t262, T_782)) { _ = J.M(t262, N.igniteAt, ref S[5143], p_781, 2.4d); }
if ((Lib.Random() < (J.N(dt_778) * 40d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5144], (J.Xn(p_781, ref S[5145]) + ((Lib.Random() - 0.5d) * 2d)), ((J.Yn(p_781, ref S[5146]) + 2d) + (Lib.Random() * 4d)), (J.Zn(p_781, ref S[5147]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 4d, 0d), J.O(L6, ((Lib.Random() < 0.5d) ? 16756800d : 16736288d), 0.6d, 0.6d));
}
if ((!J.T(J.Get(self, N.dead, ref S[5148])) && ((dT_786 < 1.9d) || (J.Gn(self, N.burnT, ref S[5150]) <= 0d)))) { _ = J.M(self, N.douse, ref S[5151], "trough");
}
} else { double d_787 = (Lib.Atan2(J.Xn(toP_783, ref S[5152]), J.Zn(toP_783, ref S[5153])) - J.Gn(self, N.yaw, ref S[5154]));
_ = (d_787 = Lib.Atan2(Lib.Sin(d_787), Lib.Cos(d_787)));
_ = J.Set(self, N.yaw, ref S[5156], (J.Gn(self, N.yaw, ref S[5155]) + Lib.Max(((-2d) * J.N(dt_778)), Lib.Min((2d * J.N(dt_778)), d_787))));
if ((dP_784 > 4.5d)) { double nx_788 = (J.Xn(p_781, ref S[5157]) + (((J.Xn(toP_783, ref S[5158]) / dP_784) * 1.6d) * J.N(dt_778)));
double nz_789 = (J.Zn(p_781, ref S[5159]) + (((J.Zn(toP_783, ref S[5160]) / dP_784) * 1.6d) * J.N(dt_778)));
double gy_790 = M_world.groundAt_145(nx_788, nz_789, (J.Yn(p_781, ref S[5161]) + 2d));
if (((gy_790 > (J.Yn(p_781, ref S[5163]) - 2d)) && (Lib.Hypot((nx_788 - J.Xn(J.Get(self, N.home, ref S[5168]), ref S[5169])), (nz_789 - J.Zn(J.Get(self, N.home, ref S[5170]), ref S[5171]))) < 12d))) { _ = J.Set(p_781, N.x, ref S[5172], nx_788);
_ = J.Set(p_781, N.z, ref S[5173], nz_789);
_ = J.Set(p_781, N.y, ref S[5174], gy_790);
}
}
if (((J.Set(self, N.soakT, ref S[5178], ((J.T(out double t264, J.Gn(self, N.soakT, ref S[5177])) ? t264 : 0d) - J.N(dt_778))) <= 0d) && J.T((J.NN(out Val t265, T_782) ? J.M(t265, N.burningAt, ref S[5179], p_781, 2.2d) : default(Val))))) { _ = J.M(G_779, N.hintOnce, ref S[5180], "tind-guard-fire", "The grass fire dries it and lights it at once!", 4d);
_ = J.M(self, N.ignite, ref S[5181]);
} else { if ((J.Set(self, N.shotT, ref S[5185], (J.Gn(self, N.shotT, ref S[5184]) - J.N(dt_778))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[5186], 2.4d);
Val f_791 = J.M(v3b_31, N.set, ref S[5187], Lib.Sin(J.Gn(self, N.yaw, ref S[5188])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[5189])));
_ = J.M(self, N.shoot, ref S[5190], (Val)new Three.Vector3((J.Xn(p_781, ref S[5191]) + (J.Xn(f_791, ref S[5192]) * 2d)), (J.Yn(p_781, ref S[5193]) + 5d), (J.Zn(p_781, ref S[5194]) + (J.Zn(f_791, ref S[5195]) * 2d))), (Val)new Three.Vector3((J.Xn(J.Get(pl_780, N.pos, ref S[5196]), ref S[5197]) + (J.Xn(J.Get(pl_780, N.vel, ref S[5198]), ref S[5199]) * 0.4d)), (J.Yn(J.Get(pl_780, N.pos, ref S[5200]), ref S[5201]) + 0.8d), (J.Zn(J.Get(pl_780, N.pos, ref S[5202]), ref S[5203]) + (J.Zn(J.Get(pl_780, N.vel, ref S[5204]), ref S[5205]) * 0.4d))), 15d, 6967344d, 0.35d);
}
if ((J.Set(self, N.ringT, ref S[5209], (J.N(J.Get(self, N.ringT, ref S[5208])) - J.N(dt_778))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[5210], ((dP_784 < 9d) ? 4.5d : 7d));
_ = J.M(self, N.ringOut, ref S[5211], J.M(p_781, N.clone, ref S[5212]), 9072704d, 8d);
}
if ((((J.Gn(self, N.wetK, ref S[5214]) < 1d) && (J.Set(self, N.dryT, ref S[5218], (J.Gn(self, N.dryT, ref S[5217]) - J.N(dt_778))) <= 0d)) && (J.Gn(self, N.wetK, ref S[5220]) > 0d))) { _ = J.Set(self, N.wetK, ref S[5222], Lib.Min(1d, (J.Gn(self, N.wetK, ref S[5221]) + (J.N(dt_778) * 0.04d))));
}
}
if ((Lib.Random() < ((J.N(dt_778) * 8d) * J.Gn(self, N.wetK, ref S[5224])))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5225], (J.Xn(p_781, ref S[5226]) + ((Lib.Random() - 0.5d) * 2.4d)), ((J.Yn(p_781, ref S[5227]) + 3d) + (Lib.Random() * 2d)), (J.Zn(p_781, ref S[5228]) + ((Lib.Random() - 0.5d) * 2.4d))), J.O(L5, 0d, (-3d), 0d), J.O(L6, 10141920d, 0.5d, 0.25d));
}
}
_ = J.M(self, N.paint, ref S[5229]);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5237]), N.rotation, ref S[5238]), N.z, ref S[5239], (Lib.Sin((J.N(J.Get(self, N.t, ref S[5232])) * ((J.Gn(self, N.burnT, ref S[5234]) > 0d) ? 9d : 1.5d))) * ((J.Gn(self, N.burnT, ref S[5236]) > 0d) ? 0.12d : 0.05d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5240]), N.position, ref S[5241]), N.copy, ref S[5242], p_781);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[5246]), N.rotation, ref S[5247]), N.y, ref S[5248], J.Get(self, N.yaw, ref S[5245]));
_ = J.M(self, N.touch, ref S[5249], 1.9d, 7d);
return default(Val);
}
public static Val Haywarden_57_fireAt(Val self, Val pos_792, Val r_793) { if ((!J.T(J.Get(self, N.awake, ref S[5250])) || (J.N(J.M(pos_792, N.distanceTo, ref S[5253], J.M(self, N.hitSphere, ref S[5254]))) > J.N(J.Add((Val)(2.8d), r_793))))) { return (Val)(false);
}
if ((J.Gn(self, N.burnT, ref S[5256]) > 0d)) { _ = J.M(self, N.hurt, ref S[5257], 2d, J.M(pos_792, N.clone, ref S[5258]));
} else if ((J.Gn(self, N.wetK, ref S[5260]) > 0.05d)) { _ = J.M(self, N.clang, ref S[5261], J.M(pos_792, N.clone, ref S[5262]));
_ = M_fx.burst_22(J.M(pos_792, N.clone, ref S[5263]), J.O(L1, 12d, 14213352d, 3d, 0.7d, 0.6d, 2d));
_ = J.M(J.Get(self, N.G, ref S[5264]), N.hintOnce, ref S[5265], "tind-guard-wet", "It hisses: the straw is soaked through. Dry it first.", 5d);
} else { _ = J.M(self, N.ignite, ref S[5266]);
_ = J.M(self, N.hurt, ref S[5267], 1d, J.M(pos_792, N.clone, ref S[5268]));
}

return (Val)(true);
}
public static Val Haywarden_57_waterAt(Val self, Val pos_794, Val r_795) { if ((!J.T(J.Get(self, N.awake, ref S[5269])) || (J.N(J.M(pos_794, N.distanceTo, ref S[5272], J.M(self, N.hitSphere, ref S[5273]))) > J.N(J.Add((Val)(2.8d), r_795))))) { return (Val)(false);
}
if ((J.Gn(self, N.burnT, ref S[5275]) > 0d)) { _ = J.M(self, N.douse, ref S[5276]);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5277]), N.ui, ref S[5278]), N.hint, ref S[5279], "You put it out, and soaked it again.", 3d);
} else { _ = J.Set(self, N.wetK, ref S[5280], 1d);
_ = J.M(self, N.clang, ref S[5281], J.M(pos_794, N.clone, ref S[5282]));
}
return (Val)(true);
}
public static Val Haywarden_57_gust(Val self, Val pl_796, Val f_797) { if ((!J.T(J.Get(self, N.awake, ref S[5283])) || (J.Gn(self, N.burnT, ref S[5285]) > 0d))) { return default(Val);
}
double dx_798 = (J.Xn(J.Get(self, N.pos, ref S[5286]), ref S[5287]) - J.Xn(J.Get(pl_796, N.pos, ref S[5288]), ref S[5289]));
double dz_799 = (J.Zn(J.Get(self, N.pos, ref S[5290]), ref S[5291]) - J.Zn(J.Get(pl_796, N.pos, ref S[5292]), ref S[5293]));
double d_800 = Lib.Hypot(dx_798, dz_799);
double reach_801 = (J.T((J.NN(out Val t268, J.Get(J.Get(J.Get(self, N.G, ref S[5294]), N.state, ref S[5295]), N.evo, ref S[5296])) ? J.Get(t268, N.gale, ref S[5297]) : default(Val))) ? 16d : 12d);
if (((d_800 > reach_801) || ((d_800 > 3d) && ((((dx_798 * J.Xn(f_797, ref S[5300])) + (dz_799 * J.Zn(f_797, ref S[5301]))) / d_800) < 0.5d)))) { return default(Val);
}
_ = J.Set(self, N.wetK, ref S[5303], Lib.Max(0d, (J.Gn(self, N.wetK, ref S[5302]) - 0.34d)));
_ = J.Set(self, N.dryT, ref S[5304], 4d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5305]), N.clone, ref S[5306]), J.O(L0, 24d, 13162728d, 6d, 0.6d, 0.5d));
if ((J.Gn(self, N.wetK, ref S[5308]) <= 0.01d)) { _ = J.Set(self, N.wetK, ref S[5309], 0d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[5310]), N.ui, ref S[5311]), N.hint, ref S[5312], "Dry as tinder. Now fire!", 3d);
} else { _ = J.M(J.Get(J.Get(self, N.G, ref S[5313]), N.ui, ref S[5314]), N.hint, ref S[5315], "The wind dries its straw a little.", 2d);
}
return default(Val);
}
public static Val Haywarden_57_pound(Val self, Val p_802) { if (((J.T(J.Get(self, N.awake, ref S[5316])) && (J.Gn(self, N.burnT, ref S[5318]) > 0d)) && (Lib.Hypot((J.Xn(p_802, ref S[5325]) - J.Xn(J.Get(self, N.pos, ref S[5326]), ref S[5327])), (J.Zn(p_802, ref S[5328]) - J.Zn(J.Get(self, N.pos, ref S[5329]), ref S[5330]))) < 3.8d))) { _ = J.M(self, N.hurt, ref S[5331], 1d, p_802);
}
return default(Val);
}
public static Val Haywarden_57_solidHit(Val self, Val pos_803) { return (J.T(out Val t269, J.Get(self, N.awake, ref S[5332])) ? (Val)((J.N(J.M(pos_803, N.distanceTo, ref S[5335], J.M(self, N.hitSphere, ref S[5336]))) < 2d)) : t269);
}
public static Val Haywarden_57_targets(Val self, Val consider_804, Val wantFire_805, Val wantWater_806) { if (!J.T(J.Get(self, N.awake, ref S[5337]))) { return default(Val);
}
Val k_807 = J.Get(J.Get(J.Get(self, N.G, ref S[5338]), N.spells, ref S[5339]), N.kind, ref S[5340]);
if (((J.T(wantFire_805) || J.Eq(k_807, (Val)("ember"))) && ((J.Gn(self, N.wetK, ref S[5342]) <= 0.05d) || (J.Gn(self, N.burnT, ref S[5344]) > 0d)))) { _ = J.C(consider_804, J.M(J.M(self, N.hitSphere, ref S[5345]), N.clone, ref S[5346]), 0.5d);
} else if ((((!J.T(wantFire_805) && !J.T(wantWater_806)) && J.Eq(k_807, (Val)("gale"))) && (J.Gn(self, N.wetK, ref S[5348]) > 0.05d))) { _ = J.C(consider_804, J.M(J.M(self, N.hitSphere, ref S[5349]), N.clone, ref S[5350]), 0.5d);
}

return default(Val);
}
public static Val Gloamhound_61_ctor(Val self, Val G_808) { Val head_815 = default(Val);
_ = Guardian_36_ctor(self, G_808, "wool", "the Gloamhound", "wool", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[5351], "heart27");
_ = J.Set(self, N.intro, ref S[5352], "It hunts the flock in the dark");
_ = J.Set(self, N.hint, ref S[5353], "Its gloom turns every blow. It fears the lumbs' light: bring three of them close round it (water at its feet draws them).");
_ = J.Set(self, N.home, ref S[5358], M_world.P_148((Val)("wool"), J.Xn(J.Get(M_world.WO_93, N.guard, ref S[5354]), ref S[5355]), J.Zn(J.Get(M_world.WO_93, N.guard, ref S[5356]), ref S[5357]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[5359]), N.copy, ref S[5360], J.Get(self, N.home, ref S[5361]));
_ = J.Set(self, N.dazT, ref S[5362], 0d);
_ = J.Set(self, N.coolT, ref S[5363], 0d);
_ = J.Set(self, N.howlT, ref S[5364], 0d);
_ = J.Set(self, N.shotT, ref S[5365], 2.6d);
_ = J.Set(self, N.yaw, ref S[5366], 0d);
_ = J.Set(self, N.step, ref S[5367], 0d);
Val L_809(double c_816) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_816, true)));
Val fur_810 = M_entities.gloomMat_68(J.O(L10, 2761024d, 1314340d));
Val dark_811 = L_809(1709602d);
Val add_812(Val par_817, Val geo_818, Val mat_819, double x_820, double y_821, double z_822) { Val m_823 = (Val)new Three.Mesh(geo_818, mat_819);
_ = J.M(J.Get(m_823, N.position, ref S[5368]), N.set, ref S[5369], x_820, y_821, z_822);
_ = J.Set(m_823, N.castShadow, ref S[5370], true);
_ = J.M(par_817, N.add, ref S[5371], m_823);
return m_823;
}
Val o_813 = J.Get(self, N.obj, ref S[5372]);
Val b_814 = J.Set(self, N.body, ref S[5373], (Val)new Three.Group());
_ = J.M(o_813, N.add, ref S[5374], b_814);
_ = J.M(J.Get(add_812(b_814, M_entities.sootGeo_69(1.6d, J.A(J.A(1.57d, 0.55d, 0.9d, 0.42d), J.A(1.57d, 0d, 1.1d, 0.42d), J.A(4.71d, 0.6d, 0.9d, 0.42d), J.A(0.5d, 0.85d, 0.5d, 0.4d), J.A(2.6d, 0.85d, 0.5d, 0.4d)), 0.95d), fur_810, 0d, 2.4d, 0d), N.scale, ref S[5375]), N.set, ref S[5376], 1d, 0.8d, 1.7d);
head_815 = J.Set(self, N.head, ref S[5377], (Val)new Three.Group());
_ = J.M(J.Get(head_815, N.position, ref S[5378]), N.set, ref S[5379], 0d, 3.2d, 2.6d);
_ = J.M(b_814, N.add, ref S[5380], head_815);
_ = J.M(J.Get(add_812(head_815, (Val)new Three.IcosahedronGeometry(0.95d, 1d), fur_810, 0d, 0d, 0d), N.scale, ref S[5381]), N.set, ref S[5382], 1d, 0.9d, 1.1d);
_ = add_812(head_815, (Val)new Three.BoxGeometry(0.7d, 0.55d, 1.2d), fur_810, 0d, (-0.25d), 0.9d);
{ Arr t270 = (kept139 ??= J.It(J.A((-1d), 1d))); for (int it270 = 0; it270 < t270.n; it270++) { Val e_824 = t270.a[it270];
{ _ = J.Set(J.Get(add_812(head_815, (Val)new Three.ConeGeometry(0.28d, 0.8d, 4d), fur_810, (J.N(e_824) * 0.5d), 0.85d, (-0.1d)), N.rotation, ref S[5384]), N.z, ref S[5385], ((-J.N(e_824)) * 0.25d));
} } }
_ = J.Set(self, N.eyes, ref S[5387], J.M(J.A((-1d), 1d), N.map, ref S[5386], J.F1((_272, e_825) => add_812(head_815, M_entities.sulkEye_70(0.22d, e_825, 0.25d, 0.45d), (Val)new Three.MeshBasicMaterial(J.O(L2, 11569919d)), (J.N(e_825) * 0.38d), 0.2d, 0.86d))));
_ = J.Set(self, N.legs, ref S[5388], J.A());
{ Arr t272 = (kept140 ??= J.It(J.A(J.A((-0.8d), 1.4d), J.A(0.8d, 1.4d), J.A((-0.8d), (-1.4d)), J.A(0.8d, (-1.4d))))); for (int it272 = 0; it272 < t272.n; it272++) { Val x_826 = J.At(t272.a[it272], 0d);
Val z_827 = J.At(t272.a[it272], 1d);
{ Val g_828 = (Val)new Three.Group();
_ = J.M(J.Get(g_828, N.position, ref S[5389]), N.set, ref S[5390], x_826, 2d, z_827);
_ = J.M(b_814, N.add, ref S[5391], g_828);
_ = add_812(g_828, (Val)new Three.CylinderGeometry(0.22d, 0.16d, 2d, 5d), dark_811, 0d, (-1d), 0d);
_ = J.M(J.Get(self, N.legs, ref S[5392]), N.push, ref S[5393], g_828);
} } }
_ = J.Set(self, N.tail, ref S[5394], add_812(b_814, (Val)new Three.ConeGeometry(0.35d, 2.2d, 5d), fur_810, 0d, 2.6d, (-2.8d)));
_ = J.Set(J.Get(J.Get(self, N.tail, ref S[5397]), N.rotation, ref S[5398]), N.x, ref S[5399], (-2.2d));
_ = J.Set(self, N.shroud, ref S[5400], M_fx.glowSprite_24((Val)(3811930d), 9d, 0.55d));
_ = J.Set(J.Get(J.Get(self, N.shroud, ref S[5403]), N.position, ref S[5404]), N.y, ref S[5405], 2.6d);
_ = J.Set(J.Get(J.Get(self, N.shroud, ref S[5408]), N.material, ref S[5409]), N.blending, ref S[5410], Three.NormalBlending);
_ = J.M(o_813, N.add, ref S[5411], J.Get(self, N.shroud, ref S[5412]));
_ = J.M(self, N.sleepPose, ref S[5413]);
return default(Val);
}
public static Val Gloamhound_61_get_dazzled(Val self) { return (J.T(out Val t276, J.Get(self, N.awake, ref S[5414])) ? (Val)((J.Gn(self, N.dazT, ref S[5416]) > 0d)) : t276);
}
public static Val Gloamhound_61_lumbsNear(Val self, Val r_829) { Val W_830 = J.Get(J.Get(self, N.G, ref S[5417]), N.wool, ref S[5418]);
if (!J.T(W_830)) { return (Val)(0d);
}
double n_831 = 0d;
{ Arr t277 = J.It(J.Get(W_830, N.lumbs, ref S[5419])); for (int it277 = 0; it277 < t277.n; it277++) { Val l_832 = t277.a[it277];
{ if (((!J.T(J.Get(l_832, N.@float, ref S[5420])) && (Lib.Hypot((J.Xn(J.Get(l_832, N.pos, ref S[5429]), ref S[5430]) - J.Xn(J.Get(self, N.pos, ref S[5431]), ref S[5432])), (J.Zn(J.Get(l_832, N.pos, ref S[5433]), ref S[5434]) - J.Zn(J.Get(self, N.pos, ref S[5435]), ref S[5436]))) < J.N(r_829))) && (Math.Abs((J.Yn(J.Get(l_832, N.pos, ref S[5441]), ref S[5442]) - J.Yn(J.Get(self, N.pos, ref S[5443]), ref S[5444]))) < 3d))) { n_831++;
}
} } }
return (Val)(n_831);
}
public static Val Gloamhound_61_scares(Val self, Val p_833) { return (J.T(out Val t278, (J.T(out Val t279, J.Get(self, N.awake, ref S[5445])) ? (Val)((J.Gn(self, N.howlT, ref S[5447]) > 0d)) : t279)) ? (Val)((Lib.Hypot((J.Xn(p_833, ref S[5454]) - J.Xn(J.Get(self, N.pos, ref S[5455]), ref S[5456])), (J.Zn(p_833, ref S[5457]) - J.Zn(J.Get(self, N.pos, ref S[5458]), ref S[5459]))) < 12d)) : t278);
}
public static Val Gloamhound_61_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[5460]), N.copy, ref S[5461], J.Get(self, N.home, ref S[5462]));
_ = J.Set(self, N.dazT, ref S[5463], 0d);
_ = J.Set(self, N.coolT, ref S[5464], 0d);
_ = J.Set(self, N.howlT, ref S[5465], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5466]), N.position, ref S[5467]), N.copy, ref S[5468], J.Get(self, N.pos, ref S[5469]));
_ = J.Set(J.Get(self, N.obj, ref S[5472]), N.visible, ref S[5473], !J.T(J.Get(self, N.dead, ref S[5471])));
if (J.T(J.Get(self, N.body, ref S[5474]))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[5477]), N.rotation, ref S[5478]), N.x, ref S[5479], 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5482]), N.position, ref S[5483]), N.y, ref S[5484], (-1d));
_ = J.Set(J.Get(self, N.shroud, ref S[5486]), N.visible, ref S[5487], true);
}
return default(Val);
}
public static Val Gloamhound_61_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[5488], J.X(J.Get(self, N.pos, ref S[5489]), ref S[5490]), (J.Yn(J.Get(self, N.pos, ref S[5491]), ref S[5492]) + 2.6d), J.Z(J.Get(self, N.pos, ref S[5493]), ref S[5494]));
}
public static Val Gloamhound_61_close(Val self) { _ = J.M(self, N.howl, ref S[5495]);
return default(Val);
}
public static Val Gloamhound_61_howl(Val self) { Val G_834 = J.Get(self, N.G, ref S[5496]);
_ = J.Set(self, N.dazT, ref S[5497], 0d);
_ = J.Set(self, N.took, ref S[5498], 0d);
_ = J.Set(self, N.coolT, ref S[5499], 3d);
_ = J.Set(self, N.howlT, ref S[5500], 0.8d);
if (J.NN(out Val t284, J.Get(G_834, N.wool, ref S[5501]))) { _ = J.M(t284, N.scare, ref S[5502], J.Get(self, N.pos, ref S[5503]), 12d, 1.2d); }
_ = J.M(self, N.ringOut, ref S[5504], J.M(J.Get(self, N.pos, ref S[5505]), N.clone, ref S[5506]), 9071359d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_834, N.shake, ref S[5507], 0.5d);
_ = M_input.rumble_8(0.8d, 0.5d, 400d);
_ = J.M(J.Get(G_834, N.ui, ref S[5508]), N.hint, ref S[5509], "It howls, and the flock scatters. Bring them back.", 3d);
return default(Val);
}
public static Val Gloamhound_61_update(Val self, Val dt_835) { if (J.T(J.Get(self, N.dead, ref S[5510]))) { _ = J.Set(J.Get(self, N.obj, ref S[5512]), N.visible, ref S[5513], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[5514], dt_835))) { if (J.T(J.Get(self, N.body, ref S[5515]))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[5518]), N.position, ref S[5519]), N.y, ref S[5520], (-1d));
}
return default(Val);
}
Val G_836 = J.Get(self, N.G, ref S[5521]);
Val pl_837 = J.Get(G_836, N.player, ref S[5522]);
Val p_838 = J.Get(self, N.pos, ref S[5523]);
_ = J.Set(self, N.coolT, ref S[5525], (J.Gn(self, N.coolT, ref S[5524]) - J.N(dt_835)));
_ = J.Set(self, N.howlT, ref S[5527], (J.Gn(self, N.howlT, ref S[5526]) - J.N(dt_835)));
_ = J.Set(J.Tmp(out Val t287, J.Get(J.Get(self, N.body, ref S[5528]), N.position, ref S[5529])), N.y, ref S[5534], (J.Yn(t287, ref S[5530]) + ((0d - J.Yn(J.Get(J.Get(self, N.body, ref S[5531]), N.position, ref S[5532]), ref S[5533])) * Lib.Min(1d, (J.N(dt_835) * 4d)))));
double near_839 = J.N(J.M(self, N.lumbsNear, ref S[5535], 5d));
bool fear_840 = (J.N(J.M(self, N.lumbsNear, ref S[5537], 10d)) > 0d);
if ((((J.Gn(self, N.dazT, ref S[5539]) <= 0d) && (J.Gn(self, N.coolT, ref S[5541]) <= 0d)) && (near_839 >= 3d))) { _ = J.Set(self, N.dazT, ref S[5542], HOUND_DAZ_60);
_ = J.Set(self, N.took, ref S[5543], 0d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[5544]), N.clone, ref S[5545]), J.O(L0, 50d, 16773312d, 8d, 0.9d, 0.6d));
_ = J.M(G_836, N.hintOnce, ref S[5546], "wool-guard-open", "The lumbs' light burns its gloom away! Hit it now.", 5d);
}
if ((J.Gn(self, N.dazT, ref S[5548]) > 0d)) { _ = J.Set(self, N.dazT, ref S[5550], (J.Gn(self, N.dazT, ref S[5549]) - J.N(dt_835)));
if ((J.Gn(self, N.dazT, ref S[5552]) <= 0d)) { _ = J.M(self, N.howl, ref S[5553]);
}
}
_ = J.Set(J.Get(self, N.shroud, ref S[5557]), N.visible, ref S[5558], (J.Gn(self, N.dazT, ref S[5556]) <= 0d));
{ Arr t289 = J.It(J.Get(self, N.eyes, ref S[5559])); for (int it289 = 0; it289 < t289.n; it289++) { Val m_851 = t289.a[it289];
{ _ = J.M(J.Get(J.Get(m_851, N.material, ref S[5560]), N.color, ref S[5561]), N.setHex, ref S[5562], ((J.Gn(self, N.dazT, ref S[5564]) > 0d) ? 16769162d : 11569919d));
} } }
double dx_841 = (J.Xn(J.Get(pl_837, N.pos, ref S[5565]), ref S[5566]) - J.Xn(p_838, ref S[5567]));
double dz_842 = (J.Zn(J.Get(pl_837, N.pos, ref S[5568]), ref S[5569]) - J.Zn(p_838, ref S[5570]));
double d_843 = (J.T(out double t290, Lib.Hypot(dx_841, dz_842)) ? t290 : 1d);
double hx_844 = (J.Xn(J.Get(self, N.home, ref S[5571]), ref S[5572]) - J.Xn(p_838, ref S[5573]));
double hz_845 = (J.Zn(J.Get(self, N.home, ref S[5574]), ref S[5575]) - J.Zn(p_838, ref S[5576]));
double hd_846 = Lib.Hypot(hx_844, hz_845);
double vx_847 = 0d;
double vz_848 = 0d;
if (((J.Gn(self, N.dazT, ref S[5578]) <= 0d) && !fear_840)) { if (((d_843 < 18d) && (hd_846 < 14d))) { _ = (vx_847 = ((dx_841 / d_843) * 4.6d));
_ = (vz_848 = ((dz_842 / d_843) * 4.6d));
} else if ((hd_846 > 1d)) { _ = (vx_847 = ((hx_844 / hd_846) * 3d));
_ = (vz_848 = ((hz_845 / hd_846) * 3d));
}

}
if ((d_843 < 3.2d)) { _ = (vx_847 = (vz_848 = 0d));
}
_ = J.Set(p_838, N.x, ref S[5580], (J.Xn(p_838, ref S[5579]) + (vx_847 * J.N(dt_835))));
_ = J.Set(p_838, N.z, ref S[5582], (J.Zn(p_838, ref S[5581]) + (vz_848 * J.N(dt_835))));
double gy_849 = M_world.groundAt_145(J.Xn(p_838, ref S[5583]), J.Zn(p_838, ref S[5584]), (J.Yn(p_838, ref S[5585]) + 3d));
if ((gy_849 > (-double.PositiveInfinity))) { _ = J.Set(p_838, N.y, ref S[5586], gy_849);
}
double want_850 = Lib.Atan2((J.T(out double t291, vx_847) ? t291 : dx_841), (J.T(out double t292, vz_848) ? t292 : dz_842));
_ = J.Set(self, N.yaw, ref S[5590], (J.Gn(self, N.yaw, ref S[5587]) + (Lib.Atan2(Lib.Sin((want_850 - J.Gn(self, N.yaw, ref S[5588]))), Lib.Cos((want_850 - J.Gn(self, N.yaw, ref S[5589])))) * Lib.Min(1d, (J.N(dt_835) * 5d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[5594]), N.rotation, ref S[5595]), N.y, ref S[5596], J.Get(self, N.yaw, ref S[5593]));
_ = J.Set(self, N.step, ref S[5598], J.Add(J.Get(self, N.step, ref S[5597]), (Val)(((J.N(dt_835) * Lib.Hypot(vx_847, vz_848)) * 1.6d))));
_ = J.M(J.Get(self, N.legs, ref S[5599]), N.forEach, ref S[5600], J.F2((_281, g_852, i_853) => { _ = J.Set(J.Get(g_852, N.rotation, ref S[5603]), N.x, ref S[5604], (Lib.Sin(J.N(J.Add(J.Get(self, N.step, ref S[5602]), (Val)(((J.N(i_853) % 2d) * Math.PI))))) * 0.5d));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[5609]), N.rotation, ref S[5610]), N.x, ref S[5611], (((J.Gn(self, N.dazT, ref S[5608]) > 0d) || fear_840) ? (-0.18d) : 0d));
_ = J.Set(J.Get(J.Get(self, N.head, ref S[5616]), N.position, ref S[5617]), N.y, ref S[5618], (((J.Gn(self, N.dazT, ref S[5615]) > 0d) || fear_840) ? 2.6d : 3.2d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5619]), N.position, ref S[5620]), N.copy, ref S[5621], p_838);
if (((((J.Gn(self, N.dazT, ref S[5623]) <= 0d) && !fear_840) && (d_843 > 6d)) && (J.Set(self, N.shotT, ref S[5627], (J.Gn(self, N.shotT, ref S[5626]) - J.N(dt_835))) <= 0d))) { _ = J.Set(self, N.shotT, ref S[5628], 2.8d);
_ = J.M(self, N.shoot, ref S[5629], (Val)new Three.Vector3(J.X(p_838, ref S[5630]), (J.Yn(p_838, ref S[5631]) + 3.4d), J.Z(p_838, ref S[5632])), (Val)new Three.Vector3((J.Xn(J.Get(pl_837, N.pos, ref S[5633]), ref S[5634]) + (J.Xn(J.Get(pl_837, N.vel, ref S[5635]), ref S[5636]) * 0.4d)), (J.Yn(J.Get(pl_837, N.pos, ref S[5637]), ref S[5638]) + 0.8d), (J.Zn(J.Get(pl_837, N.pos, ref S[5639]), ref S[5640]) + (J.Zn(J.Get(pl_837, N.vel, ref S[5641]), ref S[5642]) * 0.4d))), 15d, 9071359d, 0.3d);
}
if ((J.Gn(self, N.dazT, ref S[5644]) <= 0d)) { _ = J.M(self, N.touch, ref S[5645], 2.8d, 4d);
}
if (((Lib.Random() < (J.N(dt_835) * 8d)) && (J.Gn(self, N.dazT, ref S[5647]) <= 0d))) { _ = M_fx.spawn_19(J.M(v3_30, N.set, ref S[5648], (J.Xn(p_838, ref S[5649]) + ((Lib.Random() - 0.5d) * 3d)), ((J.Yn(p_838, ref S[5650]) + 1d) + (Lib.Random() * 3d)), (J.Zn(p_838, ref S[5651]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 1d, 0d), J.O(L6, 4864618d, 0.8d, 0.7d));
}
return default(Val);
}
public static Val Gloamhound_61_fireAt(Val self, Val pos_854, Val r_855) { if ((!J.T(J.Get(self, N.awake, ref S[5652])) || (J.N(J.M(pos_854, N.distanceTo, ref S[5655], J.M(self, N.hitSphere, ref S[5656]))) > J.N(J.Add((Val)(2.8d), r_855))))) { return (Val)(false);
}
if ((J.Gn(self, N.dazT, ref S[5658]) > 0d)) { _ = J.M(self, N.hurt, ref S[5659], 1d, J.M(pos_854, N.clone, ref S[5660]));
} else { _ = J.M(self, N.clang, ref S[5661], J.M(pos_854, N.clone, ref S[5662]));
}
return (Val)(true);
}
public static Val Gloamhound_61_waterAt(Val self) { return (Val)(false);
}
public static Val Gloamhound_61_pound(Val self, Val q_856) { if (((J.Gn(self, N.dazT, ref S[5664]) > 0d) && (Lib.Hypot((J.Xn(q_856, ref S[5671]) - J.Xn(J.Get(self, N.pos, ref S[5672]), ref S[5673])), (J.Zn(q_856, ref S[5674]) - J.Zn(J.Get(self, N.pos, ref S[5675]), ref S[5676]))) < 5d))) { _ = J.M(self, N.hurt, ref S[5677], 2d, J.M(q_856, N.clone, ref S[5678]));
}
return default(Val);
}
public static Val Gloamhound_61_solidHit(Val self, Val pos_857) { return (J.T(out Val t297, J.Get(self, N.awake, ref S[5679])) ? (Val)((J.N(J.M(pos_857, N.distanceTo, ref S[5682], J.M(self, N.hitSphere, ref S[5683]))) < 2.4d)) : t297);
}
public static Val Gloamhound_61_targets(Val self, Val consider_858, Val wantFire_859, Val wantWater_860) { if (!J.T(J.Get(self, N.awake, ref S[5684]))) { return default(Val);
}
Val k_861 = J.Get(J.Get(J.Get(self, N.G, ref S[5685]), N.spells, ref S[5686]), N.kind, ref S[5687]);
if (((J.T(wantFire_859) || J.Eq(k_861, (Val)("ember"))) && (J.Gn(self, N.dazT, ref S[5689]) > 0d))) { _ = J.C(consider_858, J.M(J.M(self, N.hitSphere, ref S[5690]), N.clone, ref S[5691]), 0.5d);
}
if (((J.T(wantWater_860) || J.Eq(k_861, (Val)("tide"))) && (J.Gn(self, N.dazT, ref S[5693]) <= 0d))) { Val pl_862 = J.Get(J.Get(J.Get(self, N.G, ref S[5694]), N.player, ref S[5695]), N.pos, ref S[5696]);
Val f_863 = J.M(v3b_31, N.set, ref S[5697], J.X(J.Get(self, N.pos, ref S[5698]), ref S[5699]), (J.Yn(J.Get(self, N.pos, ref S[5700]), ref S[5701]) + 0.3d), J.Z(J.Get(self, N.pos, ref S[5702]), ref S[5703]));
if ((Lib.Hypot((J.Xn(f_863, ref S[5708]) - J.Xn(pl_862, ref S[5709])), (J.Zn(f_863, ref S[5710]) - J.Zn(pl_862, ref S[5711]))) < 14d)) { _ = J.C(consider_858, J.M(J.M(f_863, N.clone, ref S[5712]), N.add, ref S[5713], J.M(J.M(J.M(v3_30, N.set, ref S[5714], (J.Xn(pl_862, ref S[5715]) - J.Xn(f_863, ref S[5716])), 0d, (J.Zn(pl_862, ref S[5717]) - J.Zn(f_863, ref S[5718]))), N.normalize, ref S[5719]), N.multiplyScalar, ref S[5720], 2.4d)), 0.4d);
}
}
return default(Val);
}
public static Val Millwheel_62_ctor(Val self, Val G_864) { Val stone_867 = default(Val);
Val water_869 = default(Val);
_ = Guardian_36_ctor(self, G_864, "weir", "the Millwheel", "weir", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[5721], "heart26");
_ = J.Set(self, N.intro, ref S[5722], "It turns the water of the whole hill");
_ = J.Set(self, N.hint, ref S[5723], "Its paddles throw off every blow while the water turns it. Dam both of its channels with Terra.");
_ = J.Set(self, N.home, ref S[5728], M_world.P_148((Val)("weir"), J.Xn(J.Get(M_world.WF_92, N.guard, ref S[5724]), ref S[5725]), J.Zn(J.Get(M_world.WF_92, N.guard, ref S[5726]), ref S[5727]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[5729]), N.copy, ref S[5730], J.Get(self, N.home, ref S[5731]));
_ = J.Set(self, N.spin, ref S[5732], 1d);
_ = J.Set(self, N.openT, ref S[5733], 0d);
_ = J.Set(self, N.kick, ref S[5734], 0d);
_ = J.Set(self, N.shotT, ref S[5735], 2.4d);
_ = J.Set(self, N.ringT, ref S[5736], 6d);
_ = J.Set(self, N.ang, ref S[5737], 0d);
Val L_865(double c_872) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_872, true)));
Val wood_866 = L_865(6965802d);
stone_867 = L_865(9080456d);
Val moss_868 = L_865(4880954d);
water_869 = (Val)new Three.MeshLambertMaterial(J.O(L25, 5941480d, 1194586d, true, 0.85d, Three.DoubleSide));
Val add_870(Val par_873, Val geo_874, Val mat_875, double x_876, double y_877, Val z_878) { Val m_879 = (Val)new Three.Mesh(geo_874, mat_875);
_ = J.M(J.Get(m_879, N.position, ref S[5738]), N.set, ref S[5739], x_876, y_877, z_878);
_ = J.Set(m_879, N.castShadow, ref S[5740], true);
_ = J.M(par_873, N.add, ref S[5741], m_879);
return m_879;
}
Val o_871 = J.Get(self, N.obj, ref S[5742]);
_ = J.Set(self, N.wheel, ref S[5743], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.wheel, ref S[5746]), N.position, ref S[5747]), N.y, ref S[5748], 4.6d);
_ = J.M(o_871, N.add, ref S[5749], J.Get(self, N.wheel, ref S[5750]));
{ Arr t299 = (kept141 ??= J.It(J.A((-0.9d), 0.9d))); for (int it299 = 0; it299 < t299.n; it299++) { Val zz_880 = t299.a[it299];
{ _ = add_870(J.Get(self, N.wheel, ref S[5751]), (Val)new Three.TorusGeometry(3.4d, 0.22d, 6d, 24d), wood_866, 0d, 0d, zz_880);
} } }
{ double k_881 = 0d;
for (; (k_881 < 12d); k_881++) { { double a_882 = (((k_881 / 12d) * Math.PI) * 2d);
Val pad_883 = add_870(J.Get(self, N.wheel, ref S[5752]), (Val)new Three.BoxGeometry(1.3d, 0.16d, 2d), wood_866, (Lib.Cos(a_882) * 3.5d), (Lib.Sin(a_882) * 3.5d), (Val)(0d));
_ = J.Set(J.Get(pad_883, N.rotation, ref S[5754]), N.z, ref S[5755], a_882);
if (((k_881 % 2d) == 0d)) { Val sp_884 = add_870(J.Get(self, N.wheel, ref S[5756]), (Val)new Three.BoxGeometry(3.4d, 0.18d, 0.18d), wood_866, (Lib.Cos(a_882) * 1.7d), (Lib.Sin(a_882) * 1.7d), (Val)(0d));
_ = J.Set(J.Get(sp_884, N.rotation, ref S[5758]), N.z, ref S[5759], a_882);
}
} } }
_ = J.Set(J.Get(add_870(J.Get(self, N.wheel, ref S[5762]), (Val)new Three.CylinderGeometry(0.9d, 0.9d, 2.2d, 10d), moss_868, 0d, 0d, (Val)(0d)), N.rotation, ref S[5763]), N.x, ref S[5764], (Math.PI / 2d));
_ = J.Set(self, N.eyes, ref S[5765], J.A());
{ Arr t303 = (kept142 ??= J.It(J.A((-1.12d), 1.12d))); for (int it303 = 0; it303 < t303.n; it303++) { Val zz_885 = t303.a[it303];
{ { Arr t304 = (kept143 ??= J.It(J.A((-1d), 1d))); for (int it304 = 0; it304 < t304.n; it304++) { Val e_886 = t304.a[it304];
{ Val m_887 = add_870(o_871, (Val)new Three.SphereGeometry(0.2d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L2, 10152191d)), (J.N(e_886) * 0.38d), 4.85d, zz_885);
_ = J.M(J.Get(self, N.eyes, ref S[5766]), N.push, ref S[5767], m_887);
} } }
} } }
{ Arr t305 = (kept144 ??= J.It(J.A((-1.5d), 1.5d))); for (int it305 = 0; it305 < t305.n; it305++) { Val zz_888 = t305.a[it305];
{ _ = add_870(o_871, (Val)new Three.BoxGeometry(0.5d, 4.8d, 0.5d), stone_867, 0d, 2.4d, zz_888);
_ = add_870(o_871, (Val)new Three.BoxGeometry(2.6d, 0.5d, 0.6d), stone_867, 0d, 0.25d, zz_888);
} } }
_ = J.Set(self, N.chans, ref S[5830], J.M(J.A((-1d), 1d), N.map, ref S[5768], J.F1((_290, e_889) => { Val loc_890(double x_904, double y_905) => J.M(J.M(J.M(J.Get(self, N.home, ref S[5769]), N.clone, ref S[5770]), N.add, ref S[5771], J.M(v3_30, N.set, ref S[5772], (x_904 * J.N(e_889)), 0d, 0d)), N.setY, ref S[5773], (M_world.groundAt_145((J.Xn(J.Get(self, N.home, ref S[5774]), ref S[5775]) + (x_904 * J.N(e_889))), J.Zn(J.Get(self, N.home, ref S[5776]), ref S[5777]), (J.Yn(J.Get(self, N.home, ref S[5778]), ref S[5779]) + 6d)) + y_905));
Val basin_891 = loc_890(11.5d, 0d);
Val dam_892 = loc_890(8.6d, 0d);
Val tower_893 = loc_890(4.2d, 0d);
Val g_894 = lvl_35((Val)new Three.Group(), (Val)("weir"));
_ = J.M(J.Get(G_864, N.scene, ref S[5780]), N.add, ref S[5781], g_894);
Val b_895 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 1.7d, 0.8d, 12d), stone_867);
_ = J.M(J.M(J.Get(b_895, N.position, ref S[5782]), N.copy, ref S[5783], basin_891), N.setY, ref S[5784], (J.Yn(basin_891, ref S[5785]) + 0.4d));
_ = J.M(g_894, N.add, ref S[5786], b_895);
Val bw_896 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.3d, 12d), water_869);
_ = J.Set(J.Get(bw_896, N.rotation, ref S[5788]), N.x, ref S[5789], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(bw_896, N.position, ref S[5790]), N.copy, ref S[5791], basin_891), N.setY, ref S[5792], (J.Yn(basin_891, ref S[5793]) + 0.75d));
_ = J.M(g_894, N.add, ref S[5794], bw_896);
double len_897 = J.N(J.M(basin_891, N.distanceTo, ref S[5795], tower_893));
Val mid_898 = J.M(J.M(basin_891, N.clone, ref S[5796]), N.lerp, ref S[5797], tower_893, 0.5d);
Val tr_899 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(len_897, 0.5d, 1.9d), stone_867);
_ = J.M(J.M(J.Get(tr_899, N.position, ref S[5798]), N.copy, ref S[5799], mid_898), N.setY, ref S[5800], (J.Yn(mid_898, ref S[5801]) + 0.05d));
_ = J.M(g_894, N.add, ref S[5802], tr_899);
Val wm_900 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(len_897, 0.14d, 1.3d), water_869);
_ = J.M(J.M(J.Get(wm_900, N.position, ref S[5803]), N.copy, ref S[5804], mid_898), N.setY, ref S[5805], (J.Yn(mid_898, ref S[5806]) + 0.34d));
_ = J.M(g_894, N.add, ref S[5807], wm_900);
Val tw_901 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 9d, 1.6d), stone_867);
_ = J.M(J.M(J.Get(tw_901, N.position, ref S[5808]), N.copy, ref S[5809], tower_893), N.setY, ref S[5810], (J.Yn(tower_893, ref S[5811]) + 4.5d));
_ = J.M(g_894, N.add, ref S[5812], tw_901);
_ = J.M(M_world.colliders_155, N.push, ref S[5813], J.O(L26, J.X(tower_893, ref S[5814]), J.Z(tower_893, ref S[5815]), 1.1d, (J.Yn(tower_893, ref S[5816]) + 9d)));
Val spout_902 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.6d, 0.35d, 1.1d), stone_867);
_ = J.M(J.M(J.Get(spout_902, N.position, ref S[5817]), N.copy, ref S[5818], tower_893), N.add, ref S[5819], J.M(v3_30, N.set, ref S[5820], ((-J.N(e_889)) * 1.6d), 8.7d, 0d));
_ = J.M(g_894, N.add, ref S[5821], spout_902);
Val fall_903 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1d, 1.2d), water_869);
_ = J.M(J.M(J.Get(fall_903, N.position, ref S[5822]), N.copy, ref S[5823], tower_893), N.add, ref S[5824], J.M(v3_30, N.set, ref S[5825], ((-J.N(e_889)) * 2.8d), 8d, 0d));
_ = J.Set(J.Get(fall_903, N.rotation, ref S[5827]), N.y, ref S[5828], (Math.PI / 2d));
_ = J.M(g_894, N.add, ref S[5829], fall_903);
return J.O(L27, e_889, basin_891, dam_892, tower_893, wm_900, fall_903, 1d);
})));
{ Arr t308 = (kept145 ??= J.It(J.A((-1.5d), 1.5d))); for (int it308 = 0; it308 < t308.n; it308++) { Val z_906 = t308.a[it308];
{ _ = J.M(M_world.colliders_155, N.push, ref S[5831], J.O(L26, J.X(J.Get(self, N.home, ref S[5832]), ref S[5833]), J.Add(J.Z(J.Get(self, N.home, ref S[5834]), ref S[5835]), z_906), 0.5d, (J.Yn(J.Get(self, N.home, ref S[5836]), ref S[5837]) + 4.8d)));
} } }
_ = J.M(self, N.sleepPose, ref S[5838]);
return default(Val);
}
public static Val Millwheel_62_dammed(Val self, Val c_907) { Val ps_908 = (J.T(out Val t309, (J.NN(out Val t310, J.Get(J.Get(self, N.G, ref S[5839]), N.spells, ref S[5840])) ? J.Get(t310, N.pillars, ref S[5841]) : default(Val))) ? t309 : J.A());
return (J.T(out Val t311, J.M(ps_908, N.find, ref S[5842], J.F1((_293, p_909) => (Val)((((J.Gn(p_909, N.life, ref S[5844]) > 0d) && (Lib.Hypot((J.Xn(p_909, ref S[5852]) - J.Xn(J.Get(c_907, N.dam, ref S[5853]), ref S[5854])), (J.Zn(p_909, ref S[5855]) - J.Zn(J.Get(c_907, N.dam, ref S[5856]), ref S[5857]))) < (J.Gn(p_909, N.r, ref S[5858]) + 0.5d))) && (Math.Abs((J.N(J.Get(p_909, N.@base, ref S[5862])) - J.Yn(J.Get(c_907, N.dam, ref S[5863]), ref S[5864]))) < 3d)))))) ? t311 : Val.Null);
}
public static Val Millwheel_62_get_open(Val self) { return (J.T(out Val t313, J.Get(self, N.awake, ref S[5865])) ? (Val)((J.N(J.Get(self, N.spin, ref S[5867])) < 0.15d)) : t313);
}
public static Val Millwheel_62_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[5868]), N.copy, ref S[5869], J.Get(self, N.home, ref S[5870]));
_ = J.Set(self, N.spin, ref S[5871], 1d);
_ = J.Set(self, N.openT, ref S[5872], 0d);
_ = J.Set(self, N.kick, ref S[5873], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[5874]), N.position, ref S[5875]), N.copy, ref S[5876], J.Get(self, N.pos, ref S[5877]));
_ = J.Set(J.Get(self, N.obj, ref S[5880]), N.visible, ref S[5881], !J.T(J.Get(self, N.dead, ref S[5879])));
{ Arr t315 = J.It((J.T(out Val t316, J.Get(self, N.chans, ref S[5882])) ? t316 : J.A())); for (int it315 = 0; it315 < t315.n; it315++) { Val c_910 = t315.a[it315];
{ _ = J.Set(J.Get(c_910, N.water, ref S[5888]), N.visible, ref S[5889], J.Set(J.Get(c_910, N.fall, ref S[5886]), N.visible, ref S[5887], !J.T(J.Get(self, N.dead, ref S[5885]))));
} } }
return default(Val);
}
public static Val Millwheel_62_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[5890], J.X(J.Get(self, N.pos, ref S[5891]), ref S[5892]), (J.Yn(J.Get(self, N.pos, ref S[5893]), ref S[5894]) + 4.6d), J.Z(J.Get(self, N.pos, ref S[5895]), ref S[5896]));
}
public static Val Millwheel_62_close(Val self) { _ = J.M(self, N.heave, ref S[5897]);
return default(Val);
}
public static Val Millwheel_62_heave(Val self) { Val G_911 = J.Get(self, N.G, ref S[5898]);
{ Arr t319 = J.It(J.Get(self, N.chans, ref S[5899])); for (int it319 = 0; it319 < t319.n; it319++) { Val c_912 = t319.a[it319];
{ Val p_913 = J.M(self, N.dammed, ref S[5900], c_912);
if (J.T(p_913)) { _ = J.Set(p_913, N.life, ref S[5901], 0.05d);
}
} } }
_ = J.Set(self, N.openT, ref S[5902], 0d);
_ = J.Set(self, N.took, ref S[5903], 0d);
_ = J.Set(self, N.kick, ref S[5904], 1.2d);
_ = J.M(self, N.ringOut, ref S[5905], J.M(J.Get(self, N.pos, ref S[5906]), N.clone, ref S[5907]), 6994152d, 9d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_911, N.shake, ref S[5908], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_911, N.ui, ref S[5909]), N.hint, ref S[5910], "It heaves, and the dams crumble. The water turns it again.", 3d);
return default(Val);
}
public static Val Millwheel_62_update(Val self, Val dt_914) { if (J.T(J.Get(self, N.dead, ref S[5911]))) { _ = J.Set(J.Get(self, N.obj, ref S[5913]), N.visible, ref S[5914], false);
{ Arr t321 = J.It(J.Get(self, N.chans, ref S[5915])); for (int it321 = 0; it321 < t321.n; it321++) { Val c_921 = t321.a[it321];
{ _ = J.Set(J.Get(c_921, N.water, ref S[5920]), N.visible, ref S[5921], J.Set(J.Get(c_921, N.fall, ref S[5918]), N.visible, ref S[5919], false));
} } }
}
Val G_915 = J.Get(self, N.G, ref S[5922]);
bool here_916 = J.Eq(J.Get(G_915, N.level, ref S[5923]), (Val)("weir"));
if ((here_916 && J.T(J.Get(self, N.chans, ref S[5924])))) { Val n_922 = (Val)(0d);
{ Arr t324 = J.It(J.Get(self, N.chans, ref S[5925])); for (int it324 = 0; it324 < t324.n; it324++) { Val c_924 = t324.a[it324];
{ _ = J.Set(c_924, N.flow, ref S[5927], (J.T(J.M(self, N.dammed, ref S[5926], c_924)) ? 0d : 1d));
_ = (n_922 = J.Add(n_922, J.Get(c_924, N.flow, ref S[5928])));
_ = J.Set(J.Get(c_924, N.water, ref S[5933]), N.visible, ref S[5934], ((J.N(J.Get(c_924, N.flow, ref S[5931])) > 0d) && !J.T(J.Get(self, N.dead, ref S[5932]))));
_ = J.Set(J.Get(c_924, N.fall, ref S[5938]), N.visible, ref S[5939], J.Get(J.Get(c_924, N.water, ref S[5936]), N.visible, ref S[5937]));
_ = J.Set(J.Get(J.Get(c_924, N.fall, ref S[5944]), N.scale, ref S[5945]), N.y, ref S[5946], (1d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_915, N.time, ref S[5942])) * 13d)), J.Get(c_924, N.e, ref S[5943])))) * 0.05d)));
} } }
_ = J.Set(self, N.kick, ref S[5948], Lib.Max(0d, (J.N(J.Get(self, N.kick, ref S[5947])) - J.N(dt_914))));
double want_923 = Lib.Max((J.N(n_922) / 2d), ((J.N(J.Get(self, N.kick, ref S[5950])) > 0d) ? 1d : 0d));
_ = J.Set(self, N.spin, ref S[5953], J.Add(J.Get(self, N.spin, ref S[5951]), (Val)(Lib.Max(((-J.N(dt_914)) * 1.2d), Lib.Min((J.N(dt_914) * 2d), (want_923 - J.N(J.Get(self, N.spin, ref S[5952]))))))));
_ = J.Set(self, N.ang, ref S[5956], (J.Gn(self, N.ang, ref S[5954]) + ((J.N(J.Get(self, N.spin, ref S[5955])) * J.N(dt_914)) * 2.2d)));
_ = J.Set(J.Get(J.Get(self, N.wheel, ref S[5960]), N.rotation, ref S[5961]), N.z, ref S[5962], J.Get(self, N.ang, ref S[5959]));
}
if (!J.T(J.M(self, N.tick, ref S[5963], dt_914))) { return default(Val);
}
Val pl_917 = J.Get(G_915, N.player, ref S[5964]);
Val p_918 = J.Get(self, N.pos, ref S[5965]);
double d_919 = Lib.Hypot((J.Xn(J.Get(pl_917, N.pos, ref S[5966]), ref S[5967]) - J.Xn(p_918, ref S[5968])), (J.Zn(J.Get(pl_917, N.pos, ref S[5969]), ref S[5970]) - J.Zn(p_918, ref S[5971])));
bool open_920 = (J.N(J.Get(self, N.spin, ref S[5973])) < 0.15d);
{ Arr t330 = J.It(J.Get(self, N.eyes, ref S[5974])); for (int it330 = 0; it330 < t330.n; it330++) { Val m_925 = t330.a[it330];
{ _ = J.M(J.Get(J.Get(m_925, N.material, ref S[5975]), N.color, ref S[5976]), N.setHex, ref S[5977], (open_920 ? 16765562d : 10152191d));
} } }
if (open_920) { _ = J.Set(self, N.openT, ref S[5979], J.Add(J.Get(self, N.openT, ref S[5978]), dt_914));
_ = J.M(G_915, N.hintOnce, ref S[5980], "weir-guard-open", "It has stopped! Ember now, or a ground pound beside it.", 5d);
if ((J.Gn(self, N.openT, ref S[5982]) > MILL_OPEN_59)) { _ = J.M(self, N.heave, ref S[5983]);
}
} else { _ = J.Set(self, N.openT, ref S[5984], 0d);
if ((J.Set(self, N.shotT, ref S[5988], (J.Gn(self, N.shotT, ref S[5987]) - J.N(dt_914))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[5989], 2.3d);
_ = J.M(self, N.shoot, ref S[5990], (Val)new Three.Vector3(J.X(p_918, ref S[5991]), (J.Yn(p_918, ref S[5992]) + 8.2d), J.Z(p_918, ref S[5993])), (Val)new Three.Vector3((J.Xn(J.Get(pl_917, N.pos, ref S[5994]), ref S[5995]) + (J.Xn(J.Get(pl_917, N.vel, ref S[5996]), ref S[5997]) * 0.4d)), (J.Yn(J.Get(pl_917, N.pos, ref S[5998]), ref S[5999]) + 0.8d), (J.Zn(J.Get(pl_917, N.pos, ref S[6000]), ref S[6001]) + (J.Zn(J.Get(pl_917, N.vel, ref S[6002]), ref S[6003]) * 0.4d))), 15d, 5943536d, 0.4d);
}
if ((J.Set(self, N.ringT, ref S[6007], (J.N(J.Get(self, N.ringT, ref S[6006])) - J.N(dt_914))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[6008], ((d_919 < 10d) ? 4.5d : 7d));
_ = J.M(self, N.ringOut, ref S[6009], J.M(p_918, N.clone, ref S[6010]), 6994152d, 8d);
}
{ Arr t331 = J.It(J.Get(self, N.chans, ref S[6011])); for (int it331 = 0; it331 < t331.n; it331++) { Val c_926 = t331.a[it331];
{ if ((J.T(J.Get(c_926, N.flow, ref S[6012])) && (Lib.Random() < (J.N(dt_914) * 14d)))) { _ = M_fx.spawn_19(J.M(J.M(v3_30, N.copy, ref S[6013], p_918), N.add, ref S[6014], J.M(v3b_31, N.set, ref S[6015], ((-J.N(J.Get(c_926, N.e, ref S[6016]))) * 1.4d), 7.6d, ((Lib.Random() - 0.5d) * 1.4d))), J.O(L5, (((-J.N(J.Get(c_926, N.e, ref S[6017]))) * 2d) + ((Lib.Random() - 0.5d) * 3d)), (1d + (Lib.Random() * 2d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L6, 14216959d, 0.6d, 0.35d));
}
} } }
}
_ = J.M(self, N.touch, ref S[6018], 3d, 8.4d);
return default(Val);
}
public static Val Millwheel_62_fireAt(Val self, Val pos_927, Val r_928) { if ((!J.T(J.Get(self, N.awake, ref S[6019])) || (J.N(J.M(pos_927, N.distanceTo, ref S[6022], J.M(self, N.hitSphere, ref S[6023]))) > J.N(J.Add((Val)(3.6d), r_928))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6024]))) { _ = J.M(self, N.hurt, ref S[6025], 1d, J.M(pos_927, N.clone, ref S[6026]));
} else { _ = J.M(self, N.clang, ref S[6027], J.M(pos_927, N.clone, ref S[6028]));
}
return (Val)(true);
}
public static Val Millwheel_62_waterAt(Val self, Val pos_929, Val r_930) { if ((!J.T(J.Get(self, N.awake, ref S[6029])) || (J.N(J.M(pos_929, N.distanceTo, ref S[6032], J.M(self, N.hitSphere, ref S[6033]))) > J.N(J.Add((Val)(3.6d), r_930))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6034]))) { _ = J.Set(self, N.kick, ref S[6035], 2.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[6036]), N.ui, ref S[6037]), N.hint, ref S[6038], "Water turns it again! Not water.", 3d);
}
return (Val)(true);
}
public static Val Millwheel_62_pound(Val self, Val p_931) { if ((J.T(J.Get(self, N.open, ref S[6039])) && (Lib.Hypot((J.Xn(p_931, ref S[6046]) - J.Xn(J.Get(self, N.pos, ref S[6047]), ref S[6048])), (J.Zn(p_931, ref S[6049]) - J.Zn(J.Get(self, N.pos, ref S[6050]), ref S[6051]))) < 5.2d))) { _ = J.M(self, N.hurt, ref S[6052], 2d, J.M(p_931, N.clone, ref S[6053]));
}
return default(Val);
}
public static Val Millwheel_62_solidHit(Val self, Val pos_932) { return (J.T(out Val t332, J.Get(self, N.awake, ref S[6054])) ? (Val)((J.N(J.M(pos_932, N.distanceTo, ref S[6057], J.M(self, N.hitSphere, ref S[6058]))) < 3.2d)) : t332);
}
public static Val Millwheel_62_targets(Val self, Val consider_933, Val wantFire_934) { if (!J.T(J.Get(self, N.awake, ref S[6059]))) { return default(Val);
}
Val k_935 = J.Get(J.Get(J.Get(self, N.G, ref S[6060]), N.spells, ref S[6061]), N.kind, ref S[6062]);
Val pl_936 = J.Get(J.Get(J.Get(self, N.G, ref S[6063]), N.player, ref S[6064]), N.pos, ref S[6065]);
if (((J.T(wantFire_934) || J.Eq(k_935, (Val)("ember"))) && J.T(J.Get(self, N.open, ref S[6066])))) { _ = J.C(consider_933, J.M(J.M(self, N.hitSphere, ref S[6067]), N.clone, ref S[6068]), 0.5d);
}
if (J.Eq(k_935, (Val)("terra"))) { { Arr t333 = J.It(J.Get(self, N.chans, ref S[6069])); for (int it333 = 0; it333 < t333.n; it333++) { Val c_937 = t333.a[it333];
{ double dd_938 = Lib.Hypot((J.Xn(J.Get(c_937, N.dam, ref S[6070]), ref S[6071]) - J.Xn(pl_936, ref S[6072])), (J.Zn(J.Get(c_937, N.dam, ref S[6073]), ref S[6074]) - J.Zn(pl_936, ref S[6075])));
if (((!J.T(J.M(self, N.dammed, ref S[6076], c_937)) && (dd_938 > 1.2d)) && (dd_938 < 8d))) { _ = J.C(consider_933, J.M(J.Get(c_937, N.dam, ref S[6077]), N.clone, ref S[6078]), 0.35d);
}
} } }
}
return default(Val);
}
public static Val Hauler_64_ctor(Val self, Val G_939) { _ = Guardian_36_ctor(self, G_939, "trun", "the Old Hauler", "trun", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6079], "heart28");
_ = J.Set(self, N.intro, ref S[6080], "It runs its loop and will not stop");
_ = J.Set(self, N.hint, ref S[6081], "Its iron plate turns every blow, and nothing stops it head on. Raise a Terra pillar on its rails.");
_ = J.Set(self, N.home, ref S[6086], M_world.P_148((Val)("trun"), J.Xn(J.Get(M_world.TR_95, N.guard, ref S[6082]), ref S[6083]), J.Zn(J.Get(M_world.TR_95, N.guard, ref S[6084]), ref S[6085]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[6087]), N.copy, ref S[6088], J.Get(self, N.home, ref S[6089]));
_ = J.Set(self, N.R, ref S[6091], (J.Gn(M_world.TR_95, N.loopR, ref S[6090]) * 1.6d));
_ = J.Set(self, N.a, ref S[6092], 0d);
_ = J.Set(self, N.spd, ref S[6093], 0d);
_ = J.Set(self, N.offT, ref S[6094], 0d);
_ = J.Set(self, N.shotT, ref S[6095], 2.5d);
_ = J.Set(self, N.ringT, ref S[6096], 5d);
_ = J.Set(self, N.tip, ref S[6097], 0d);
Val L_940(double c_948) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, c_948, true)));
Val iron_941 = L_940(3816004d);
Val rust_942 = L_940(9062960d);
Val brass_943 = L_940(13148240d);
Val dark_944 = L_940(1973282d);
Val add_945(Val par_949, Val geo_950, Val mat_951, Val x_952, Val y_953, Val z_954) { Val m_955 = (Val)new Three.Mesh(geo_950, mat_951);
_ = J.M(J.Get(m_955, N.position, ref S[6098]), N.set, ref S[6099], x_952, y_953, z_954);
_ = J.Set(m_955, N.castShadow, ref S[6100], true);
_ = J.M(par_949, N.add, ref S[6101], m_955);
return m_955;
}
Val o_946 = J.Get(self, N.obj, ref S[6102]);
Val b_947 = J.Set(self, N.body, ref S[6103], (Val)new Three.Group());
_ = J.M(o_946, N.add, ref S[6104], b_947);
{ Val q_956 = J.M(M_beasts.BEASTS_24, N.hauler, ref S[6105], b_947);
_ = J.Set(self, N.chim, ref S[6107], J.Get(q_956, N.chim, ref S[6106]));
_ = J.Set(self, N.wheels, ref S[6109], J.Get(q_956, N.wheels, ref S[6108]));
_ = J.Set(self, N.eyes, ref S[6111], J.Get(q_956, N.eyes, ref S[6110]));
}
_ = J.Set(self, N.fire, ref S[6112], M_fx.glowSprite_24((Val)(16747056d), 3d, 0.9d));
_ = J.M(J.Get(J.Get(self, N.fire, ref S[6113]), N.position, ref S[6114]), N.set, ref S[6115], 0d, 1.6d, (-2.7d));
_ = J.M(b_947, N.add, ref S[6116], J.Get(self, N.fire, ref S[6117]));
{ Val g_957 = lvl_35((Val)new Three.Group(), (Val)("trun"));
_ = J.M(J.Get(G_939, N.scene, ref S[6118]), N.add, ref S[6119], g_957);
double n_958 = 44d;
Val sg_959 = (Val)new Three.BoxGeometry(2d, 0.16d, 0.5d);
Val rg_960 = (Val)new Three.BoxGeometry(0.13d, 0.14d, 1d);
{ double k_961 = 0d;
for (; (k_961 < n_958); k_961++) { { double a_962 = (((k_961 / n_958) * Math.PI) * 2d);
double x_963 = (J.Xn(J.Get(self, N.home, ref S[6120]), ref S[6121]) + (Lib.Cos(a_962) * J.N(J.Get(self, N.R, ref S[6122]))));
double z_964 = (J.Zn(J.Get(self, N.home, ref S[6123]), ref S[6124]) + (Lib.Sin(a_962) * J.N(J.Get(self, N.R, ref S[6125]))));
double y_965 = (M_world.groundAt_145(x_963, z_964, (J.Yn(J.Get(self, N.home, ref S[6126]), ref S[6127]) + 4d)) + 0.23d);
Val sl_966 = (Val)new Three.Mesh(sg_959, L_940(6965810d));
_ = J.M(J.Get(sl_966, N.position, ref S[6128]), N.set, ref S[6129], x_963, y_965, z_964);
_ = J.Set(J.Get(sl_966, N.rotation, ref S[6131]), N.y, ref S[6132], (-a_962));
_ = J.M(g_957, N.add, ref S[6133], sl_966);
{ Arr t335 = (kept146 ??= J.It(J.A((-0.62d), 0.62d))); for (int it335 = 0; it335 < t335.n; it335++) { Val e_967 = t335.a[it335];
{ Val rr_968 = J.Add(J.Get(self, N.R, ref S[6134]), e_967);
double len_969 = ((((J.N(rr_968) * Math.PI) * 2d) / n_958) + 0.05d);
Val r_970 = (Val)new Three.Mesh(rg_960, L_940(10132132d));
_ = J.M(J.Get(r_970, N.position, ref S[6135]), N.set, ref S[6136], (J.Xn(J.Get(self, N.home, ref S[6137]), ref S[6138]) + (Lib.Cos((a_962 + (Math.PI / n_958))) * J.N(rr_968))), (y_965 + 0.19d), (J.Zn(J.Get(self, N.home, ref S[6139]), ref S[6140]) + (Lib.Sin((a_962 + (Math.PI / n_958))) * J.N(rr_968))));
_ = J.Set(J.Get(r_970, N.rotation, ref S[6142]), N.y, ref S[6143], (-(a_962 + (Math.PI / n_958))));
_ = J.Set(J.Get(r_970, N.scale, ref S[6145]), N.z, ref S[6146], len_969);
_ = J.M(g_957, N.add, ref S[6147], r_970);
} } }
} } }
}
_ = J.M(self, N.sleepPose, ref S[6148]);
return default(Val);
}
public static Val Hauler_64_get_off(Val self) { return (J.T(out Val t338, J.Get(self, N.awake, ref S[6149])) ? (Val)((J.Gn(self, N.offT, ref S[6151]) > 0d)) : t338);
}
public static Val Hauler_64_at(Val self, Val a_971, Val out_972) { double x_973 = (J.Xn(J.Get(self, N.home, ref S[6152]), ref S[6153]) + (Lib.Cos(J.N(a_971)) * J.N(J.Get(self, N.R, ref S[6154]))));
double z_974 = (J.Zn(J.Get(self, N.home, ref S[6155]), ref S[6156]) + (Lib.Sin(J.N(a_971)) * J.N(J.Get(self, N.R, ref S[6157]))));
return J.M(out_972, N.set, ref S[6158], x_973, M_world.groundAt_145(x_973, z_974, (J.Yn(J.Get(self, N.home, ref S[6159]), ref S[6160]) + 4d)), z_974);
}
public static Val Hauler_64_sleepPose(Val self) { _ = J.Set(self, N.a, ref S[6161], (Math.PI * 0.5d));
_ = J.Set(self, N.spd, ref S[6162], 0d);
_ = J.Set(self, N.offT, ref S[6163], 0d);
_ = J.Set(self, N.tip, ref S[6164], 0d);
_ = J.M(self, N.at, ref S[6165], J.Get(self, N.a, ref S[6166]), J.Get(self, N.pos, ref S[6167]));
_ = J.M(self, N.pose, ref S[6168]);
_ = J.Set(J.Get(self, N.obj, ref S[6171]), N.visible, ref S[6172], !J.T(J.Get(self, N.dead, ref S[6170])));
return default(Val);
}
public static Val Hauler_64_pose(Val self) { Val o_975 = J.Get(self, N.obj, ref S[6173]);
_ = J.M(J.Get(o_975, N.position, ref S[6174]), N.copy, ref S[6175], J.Get(self, N.pos, ref S[6176]));
_ = J.M(J.Get(o_975, N.rotation, ref S[6177]), N.set, ref S[6178], 0d, 0d, 0d);
_ = J.Set(J.Get(o_975, N.rotation, ref S[6180]), N.order, ref S[6181], "YXZ");
_ = J.Set(J.Get(o_975, N.rotation, ref S[6184]), N.y, ref S[6185], (-J.N(J.Get(self, N.a, ref S[6183]))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6189]), N.rotation, ref S[6190]), N.z, ref S[6191], (J.N(J.Get(self, N.tip, ref S[6188])) * 1.35d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6195]), N.position, ref S[6196]), N.x, ref S[6197], (J.N(J.Get(self, N.tip, ref S[6194])) * 1.6d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6201]), N.position, ref S[6202]), N.y, ref S[6203], ((-J.N(J.Get(self, N.tip, ref S[6200]))) * 0.2d));
return default(Val);
}
public static Val Hauler_64_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6204], J.X(J.Get(self, N.pos, ref S[6205]), ref S[6206]), (J.Yn(J.Get(self, N.pos, ref S[6207]), ref S[6208]) + 2d), J.Z(J.Get(self, N.pos, ref S[6209]), ref S[6210]));
}
public static Val Hauler_64_close(Val self) { _ = J.M(self, N.rerail, ref S[6211]);
return default(Val);
}
public static Val Hauler_64_rerail(Val self) { Val G_976 = J.Get(self, N.G, ref S[6212]);
_ = J.Set(self, N.offT, ref S[6213], 0d);
_ = J.Set(self, N.took, ref S[6214], 0d);
_ = J.Set(self, N.spd, ref S[6215], 2d);
_ = J.M(self, N.ringOut, ref S[6216], J.M(J.Get(self, N.pos, ref S[6217]), N.clone, ref S[6218]), 16752704d, 9d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_976, N.shake, ref S[6219], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_976, N.ui, ref S[6220]), N.hint, ref S[6221], "It heaves itself back onto the rails.", 3d);
return default(Val);
}
public static Val Hauler_64_derail(Val self, Val p_977) { Val G_978 = J.Get(self, N.G, ref S[6222]);
_ = J.Set(self, N.offT, ref S[6223], HAUL_OFF_63);
_ = J.Set(self, N.took, ref S[6224], 0d);
_ = J.Set(self, N.spd, ref S[6225], 0d);
_ = J.Set(p_977, N.life, ref S[6227], Lib.Min(J.Gn(p_977, N.life, ref S[6226]), 0.05d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_978, N.shake, ref S[6228], 0.8d);
_ = M_input.rumble_8(1d, 0.8d, 500d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6229]), N.clone, ref S[6230]), J.O(L0, 60d, 14205088d, 9d, 1d, 0.6d));
_ = J.M(G_978, N.hintOnce, ref S[6231], "trun-guard-open", "Off the rails! Hit it now, or pound the ground beside it.", 5d);
return default(Val);
}
public static Val Hauler_64_update(Val self, Val dt_979) { if (J.T(J.Get(self, N.dead, ref S[6232]))) { _ = J.Set(J.Get(self, N.obj, ref S[6234]), N.visible, ref S[6235], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6236], dt_979))) { _ = J.Set(self, N.tip, ref S[6239], J.Add(J.Get(self, N.tip, ref S[6237]), (Val)(((0d - J.N(J.Get(self, N.tip, ref S[6238]))) * Lib.Min(1d, (J.N(dt_979) * 4d))))));
_ = J.M(self, N.pose, ref S[6240]);
return default(Val);
}
Val G_980 = J.Get(self, N.G, ref S[6241]);
Val pl_981 = J.Get(G_980, N.player, ref S[6242]);
if ((J.Gn(self, N.offT, ref S[6244]) > 0d)) { _ = J.Set(self, N.offT, ref S[6246], (J.Gn(self, N.offT, ref S[6245]) - J.N(dt_979)));
_ = J.Set(self, N.tip, ref S[6249], J.Add(J.Get(self, N.tip, ref S[6247]), (Val)(((1d - J.N(J.Get(self, N.tip, ref S[6248]))) * Lib.Min(1d, (J.N(dt_979) * 6d))))));
if ((J.Gn(self, N.offT, ref S[6251]) <= 0d)) { _ = J.M(self, N.rerail, ref S[6252]);
}
} else { _ = J.Set(self, N.tip, ref S[6255], J.Add(J.Get(self, N.tip, ref S[6253]), (Val)(((0d - J.N(J.Get(self, N.tip, ref S[6254]))) * Lib.Min(1d, (J.N(dt_979) * 5d))))));
_ = J.Set(self, N.spd, ref S[6257], Lib.Min(11d, (J.Gn(self, N.spd, ref S[6256]) + (J.N(dt_979) * 2.2d))));
double da_982 = ((J.Gn(self, N.spd, ref S[6258]) * J.N(dt_979)) / J.N(J.Get(self, N.R, ref S[6259])));
_ = J.Set(self, N.a, ref S[6261], J.Add(J.Get(self, N.a, ref S[6260]), (Val)(da_982)));
_ = J.M(self, N.at, ref S[6262], J.Get(self, N.a, ref S[6263]), J.Get(self, N.pos, ref S[6264]));
{ Arr t346 = J.It(J.Get(self, N.wheels, ref S[6265])); for (int it346 = 0; it346 < t346.n; it346++) { Val w_985 = t346.a[it346];
{ _ = J.Set(J.Tmp(out Val t347, J.Get(w_985, N.rotation, ref S[6266])), N.x, ref S[6269], (J.Xn(t347, ref S[6267]) + ((J.Gn(self, N.spd, ref S[6268]) * J.N(dt_979)) / 0.7d)));
} } }
double fx_983 = (-Lib.Sin(J.N(J.Get(self, N.a, ref S[6270]))));
double fz_984 = Lib.Cos(J.N(J.Get(self, N.a, ref S[6271])));
{ Arr t348 = J.It((J.T(out Val t349, (J.NN(out Val t350, J.Get(G_980, N.spells, ref S[6272])) ? J.Get(t350, N.pillars, ref S[6273]) : default(Val))) ? t349 : J.A())); for (int it348 = 0; it348 < t348.n; it348++) { Val p_986 = t348.a[it348];
{ if (!(J.Gn(p_986, N.life, ref S[6275]) > 0d)) { continue;
}
double dx_987 = (J.Xn(p_986, ref S[6276]) - J.Xn(J.Get(self, N.pos, ref S[6277]), ref S[6278]));
double dz_988 = (J.Zn(p_986, ref S[6279]) - J.Zn(J.Get(self, N.pos, ref S[6280]), ref S[6281]));
double along_989 = ((dx_987 * fx_983) + (dz_988 * fz_984));
double rr_990 = Lib.Hypot((J.Xn(p_986, ref S[6282]) - J.Xn(J.Get(self, N.home, ref S[6283]), ref S[6284])), (J.Zn(p_986, ref S[6285]) - J.Zn(J.Get(self, N.home, ref S[6286]), ref S[6287])));
if (((((Math.Abs((rr_990 - J.N(J.Get(self, N.R, ref S[6290])))) < (J.Gn(p_986, N.r, ref S[6291]) + 0.7d)) && (along_989 > 0d)) && (along_989 < 3.4d)) && (Math.Abs(((dx_987 * fz_984) - (dz_988 * fx_983))) < (J.Gn(p_986, N.r, ref S[6293]) + 1.4d)))) { _ = J.M(self, N.derail, ref S[6294], p_986);
break;
}
} } }
if ((J.Set(self, N.shotT, ref S[6298], (J.Gn(self, N.shotT, ref S[6297]) - J.N(dt_979))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[6299], 2.6d);
_ = J.M(self, N.shoot, ref S[6300], J.M(J.M(J.Get(self, N.pos, ref S[6301]), N.clone, ref S[6302]), N.setY, ref S[6303], (J.Yn(J.Get(self, N.pos, ref S[6304]), ref S[6305]) + 4.8d)), (Val)new Three.Vector3((J.Xn(J.Get(pl_981, N.pos, ref S[6306]), ref S[6307]) + (J.Xn(J.Get(pl_981, N.vel, ref S[6308]), ref S[6309]) * 0.5d)), (J.Yn(J.Get(pl_981, N.pos, ref S[6310]), ref S[6311]) + 0.6d), (J.Zn(J.Get(pl_981, N.pos, ref S[6312]), ref S[6313]) + (J.Zn(J.Get(pl_981, N.vel, ref S[6314]), ref S[6315]) * 0.5d))), 13d, 16742960d, 0.5d);
}
if ((J.Set(self, N.ringT, ref S[6319], (J.N(J.Get(self, N.ringT, ref S[6318])) - J.N(dt_979))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[6320], 7d);
_ = J.M(self, N.ringOut, ref S[6321], J.M(J.Get(self, N.pos, ref S[6322]), N.clone, ref S[6323]), 16752704d, 8d);
}
if ((Lib.Random() < (J.N(dt_979) * 14d))) { _ = M_fx.spawn_19(J.M(J.M(v3_30, N.copy, ref S[6324], J.Get(self, N.pos, ref S[6325])), N.add, ref S[6326], J.M(v3b_31, N.set, ref S[6327], ((-Lib.Sin(J.N(J.Get(self, N.a, ref S[6328])))) * 1.6d), 5d, (Lib.Cos(J.N(J.Get(self, N.a, ref S[6329]))) * 1.6d))), J.O(L5, (Lib.Random() - 0.5d), (3d + (Lib.Random() * 2d)), (Lib.Random() - 0.5d)), J.O(L6, 6972512d, 1.2d, 0.9d));
}
_ = J.M(self, N.touch, ref S[6330], 2.6d, 4.4d);
}
_ = J.M(self, N.pose, ref S[6331]);
{ Arr t351 = J.It(J.Get(self, N.eyes, ref S[6332])); for (int it351 = 0; it351 < t351.n; it351++) { Val m_991 = t351.a[it351];
{ _ = J.M(J.Get(J.Get(m_991, N.material, ref S[6333]), N.color, ref S[6334]), N.setHex, ref S[6335], ((J.Gn(self, N.offT, ref S[6337]) > 0d) ? 16742992d : 16765562d));
} } }
return default(Val);
}
public static Val Hauler_64_fireAt(Val self, Val pos_992, Val r_993) { if ((!J.T(J.Get(self, N.awake, ref S[6338])) || (J.N(J.M(pos_992, N.distanceTo, ref S[6341], J.M(self, N.hitSphere, ref S[6342]))) > J.N(J.Add((Val)(3d), r_993))))) { return (Val)(false);
}
if ((J.Gn(self, N.offT, ref S[6344]) > 0d)) { _ = J.M(self, N.hurt, ref S[6345], 1d, J.M(pos_992, N.clone, ref S[6346]));
} else { _ = J.M(self, N.clang, ref S[6347], J.M(pos_992, N.clone, ref S[6348]));
}
return (Val)(true);
}
public static Val Hauler_64_waterAt(Val self, Val pos_994, Val r_995) { if ((!J.T(J.Get(self, N.awake, ref S[6349])) || (J.N(J.M(pos_994, N.distanceTo, ref S[6352], J.M(self, N.hitSphere, ref S[6353]))) > J.N(J.Add((Val)(3d), r_995))))) { return (Val)(false);
}
if ((J.Gn(self, N.offT, ref S[6355]) > 0d)) { _ = J.M(self, N.hurt, ref S[6356], 1d, J.M(pos_994, N.clone, ref S[6357]));
} else { _ = J.M(self, N.clang, ref S[6358], J.M(pos_994, N.clone, ref S[6359]));
}
return (Val)(true);
}
public static Val Hauler_64_pound(Val self, Val q_996) { if (((J.Gn(self, N.offT, ref S[6361]) > 0d) && (Lib.Hypot((J.Xn(q_996, ref S[6368]) - J.Xn(J.Get(self, N.pos, ref S[6369]), ref S[6370])), (J.Zn(q_996, ref S[6371]) - J.Zn(J.Get(self, N.pos, ref S[6372]), ref S[6373]))) < 5d))) { _ = J.M(self, N.hurt, ref S[6374], 2d, J.M(q_996, N.clone, ref S[6375]));
}
return default(Val);
}
public static Val Hauler_64_solidHit(Val self, Val pos_997) { return (J.T(out Val t352, J.Get(self, N.awake, ref S[6376])) ? (Val)((J.N(J.M(pos_997, N.distanceTo, ref S[6379], J.M(self, N.hitSphere, ref S[6380]))) < 2.6d)) : t352);
}
public static Val Hauler_64_railAhead(Val self) { Val pl_998 = J.Get(J.Get(J.Get(self, N.G, ref S[6381]), N.player, ref S[6382]), N.pos, ref S[6383]);
Val best_999 = Val.Null;
double bd_1000 = 1000000000d;
{ double k_1001 = 3d;
for (; (k_1001 <= 26d); k_1001++) { { Val q_1002 = J.M(self, N.at, ref S[6384], J.Add(J.Get(self, N.a, ref S[6385]), (Val)((k_1001 / J.N(J.Get(self, N.R, ref S[6386]))))), (Val)new Three.Vector3());
double d_1003 = Lib.Hypot((J.Xn(q_1002, ref S[6387]) - J.Xn(pl_998, ref S[6388])), (J.Zn(q_1002, ref S[6389]) - J.Zn(pl_998, ref S[6390])));
if (((d_1003 > 1.6d) && (d_1003 < bd_1000))) { _ = (bd_1000 = d_1003);
_ = (best_999 = q_1002);
}
} } }
return ((bd_1000 < 8d) ? best_999 : Val.Null);
}
public static Val Hauler_64_targets(Val self, Val consider_1004, Val wantFire_1005, Val wantWater_1006) { if (!J.T(J.Get(self, N.awake, ref S[6391]))) { return default(Val);
}
Val k_1007 = J.Get(J.Get(J.Get(self, N.G, ref S[6392]), N.spells, ref S[6393]), N.kind, ref S[6394]);
if (((((J.T(wantFire_1005) || J.T(wantWater_1006)) || J.Eq(k_1007, (Val)("ember"))) || J.Eq(k_1007, (Val)("tide"))) && (J.Gn(self, N.offT, ref S[6396]) > 0d))) { _ = J.C(consider_1004, J.M(J.M(self, N.hitSphere, ref S[6397]), N.clone, ref S[6398]), 0.5d);
}
if ((J.Eq(k_1007, (Val)("terra")) && (J.Gn(self, N.offT, ref S[6400]) <= 0d))) { Val q_1008 = J.M(self, N.railAhead, ref S[6401]);
if (J.T(q_1008)) { _ = J.C(consider_1004, q_1008, 0.6d);
}
}
return default(Val);
}
public static Val Ram_67_ctor(Val self, Val G_1009) { _ = Guardian_36_ctor(self, G_1009, "lode", "the Iron Ram", "lode", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6402], "heart29");
_ = J.Set(self, N.intro, ref S[6403], "Iron horns, iron hide");
_ = J.Set(self, N.hint, ref S[6404], "Every blow rings off its iron. But it is iron: cool one of the stones round its field with Tide, and lure it near.");
_ = J.Set(self, N.home, ref S[6409], M_world.P_148((Val)("lode"), J.Xn(J.Get(M_world.LD_96, N.guard, ref S[6405]), ref S[6406]), J.Zn(J.Get(M_world.LD_96, N.guard, ref S[6407]), ref S[6408]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[6410]), N.copy, ref S[6411], J.Get(self, N.home, ref S[6412]));
_ = J.Set(self, N.phase, ref S[6413], "stalk");
_ = J.Set(self, N.phT, ref S[6414], 2d);
_ = J.Set(self, N.dir, ref S[6415], (Val)new Three.Vector3(0d, 0d, 1d));
_ = J.Set(self, N.pin, ref S[6416], Val.Null);
_ = J.Set(self, N.pinT, ref S[6417], 0d);
_ = J.Set(self, N.yaw, ref S[6418], 0d);
Val b_1010 = J.Set(self, N.body, ref S[6419], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[6420]), N.add, ref S[6421], b_1010);
{ Val q_1011 = J.M(M_beasts.BEASTS_24, N.ram, ref S[6422], b_1010, M_beasts.skin_7(J.O(L17, 4d)));
_ = J.Set(self, N.head, ref S[6424], J.Get(q_1011, N.head, ref S[6423]));
_ = J.Set(self, N.legs, ref S[6426], J.Get(q_1011, N.legs, ref S[6425]));
_ = J.Set(self, N.eyes, ref S[6428], J.Get(q_1011, N.eyes, ref S[6427]));
}
_ = J.Set(self, N.glow, ref S[6429], M_fx.glowSprite_24((Val)(10143999d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[6432]), N.position, ref S[6433]), N.y, ref S[6434], 2d);
_ = J.M(J.Get(self, N.obj, ref S[6435]), N.add, ref S[6436], J.Get(self, N.glow, ref S[6437]));
_ = J.M(self, N.sleepPose, ref S[6438]);
return default(Val);
}
public static Val Ram_67_stones(Val self) { return (J.T(J.Get(J.Get(self, N.G, ref S[6439]), N.lode, ref S[6440])) ? J.M(J.Get(J.Get(J.Get(self, N.G, ref S[6441]), N.lode, ref S[6442]), N.mags, ref S[6443]), N.filter, ref S[6444], J.F1((_325, m_1012) => J.Get(m_1012, N.ram, ref S[6445]))) : J.A());
}
public static Val Ram_67_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[6446]), N.copy, ref S[6447], J.Get(self, N.home, ref S[6448]));
_ = J.Set(J.Get(self, N.pos, ref S[6456]), N.y, ref S[6457], M_world.groundAt_145(J.Xn(J.Get(self, N.pos, ref S[6450]), ref S[6451]), J.Zn(J.Get(self, N.pos, ref S[6452]), ref S[6453]), (J.Yn(J.Get(self, N.pos, ref S[6454]), ref S[6455]) + 4d)));
_ = J.Set(self, N.phase, ref S[6458], "stalk");
_ = J.Set(self, N.phT, ref S[6459], 2d);
_ = J.Set(self, N.pin, ref S[6460], Val.Null);
_ = J.Set(self, N.pinT, ref S[6461], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6462]), N.position, ref S[6463]), N.copy, ref S[6464], J.Get(self, N.pos, ref S[6465]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6466]), N.rotation, ref S[6467]), N.set, ref S[6468], 0d, Math.PI, 0d);
_ = J.M(J.Get(J.Get(self, N.body, ref S[6469]), N.rotation, ref S[6470]), N.set, ref S[6471], 0d, 0d, 0d);
_ = J.Set(J.Get(self, N.obj, ref S[6474]), N.visible, ref S[6475], !J.T(J.Get(self, N.dead, ref S[6473])));
return default(Val);
}
public static Val Ram_67_reset(Val self) { _ = Guardian_36_reset(self);
{ Arr t356 = J.It(J.M(self, N.stones, ref S[6476])); for (int it356 = 0; it356 < t356.n; it356++) { Val m_1013 = t356.a[it356];
{ _ = J.Set(m_1013, N.hot, ref S[6477], true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[6478]), N.lode, ref S[6479]), N.look, ref S[6480], m_1013);
} } }
return default(Val);
}
public static Val Ram_67_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.phase, ref S[6481]), (Val)("pinned")));
}
public static Val Ram_67_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6482], J.X(J.Get(self, N.pos, ref S[6483]), ref S[6484]), (J.Yn(J.Get(self, N.pos, ref S[6485]), ref S[6486]) + 2d), J.Z(J.Get(self, N.pos, ref S[6487]), ref S[6488]));
}
public static Val Ram_67_close(Val self) { _ = J.Set(self, N.pinT, ref S[6490], Lib.Min(J.Gn(self, N.pinT, ref S[6489]), 0.4d));
return default(Val);
}
public static Val Ram_67_puller(Val self) { Val Lo_1014 = J.Get(J.Get(self, N.G, ref S[6491]), N.lode, ref S[6492]);
if (!J.T(Lo_1014)) { return Val.Null;
}
Val best_1015 = Val.Null;
double bd_1016 = RAM_PULL_65;
{ Arr t357 = J.It(J.M(Lo_1014, N.actives, ref S[6493])); for (int it357 = 0; it357 < t357.n; it357++) { Val m_1017 = t357.a[it357];
{ if ((J.T(J.Get(m_1017, N.dock, ref S[6494])) && !J.T(J.Get(m_1017, N.ram, ref S[6495])))) { continue;
}
double d_1018 = Lib.Hypot((J.Xn(J.Get(m_1017, N.pos, ref S[6496]), ref S[6497]) - J.Xn(J.Get(self, N.pos, ref S[6498]), ref S[6499])), (J.Zn(J.Get(m_1017, N.pos, ref S[6500]), ref S[6501]) - J.Zn(J.Get(self, N.pos, ref S[6502]), ref S[6503])));
if ((d_1018 < bd_1016)) { _ = (bd_1016 = d_1018);
_ = (best_1015 = m_1017);
}
} } }
return best_1015;
}
public static Val Ram_67_tearFree(Val self) { Val G_1019 = J.Get(self, N.G, ref S[6504]);
Val m_1020 = J.Get(self, N.pin, ref S[6505]);
_ = J.Set(self, N.pin, ref S[6506], Val.Null);
_ = J.Set(self, N.phase, ref S[6507], "stalk");
_ = J.Set(self, N.phT, ref S[6508], 1.4d);
_ = J.Set(self, N.took, ref S[6509], 0d);
if (J.T((J.NN(out Val t358, m_1020) ? J.Get(t358, N.pillar, ref S[6510]) : default(Val)))) { _ = J.Set(J.Get(m_1020, N.pillar, ref S[6514]), N.life, ref S[6515], Lib.Min(J.Gn(J.Get(m_1020, N.pillar, ref S[6512]), N.life, ref S[6513]), 0.05d));
} else if (J.T(m_1020)) { _ = J.M(J.Get(G_1019, N.lode, ref S[6516]), N.heat, ref S[6517], m_1020);
}

_ = J.M(self, N.ringOut, ref S[6518], J.M(J.Get(self, N.pos, ref S[6519]), N.clone, ref S[6520]), 10143999d, 9d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_1019, N.shake, ref S[6521], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 400d);
_ = J.M(J.Get(G_1019, N.ui, ref S[6522]), N.hint, ref S[6523], "It tears free, and the stone glows hot from the struggle.", 4d);
return default(Val);
}
public static Val Ram_67_update(Val self, Val dt_1021) { Val p_1024 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[6524]))) { _ = J.Set(J.Get(self, N.obj, ref S[6526]), N.visible, ref S[6527], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6528], dt_1021))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[6529]), N.position, ref S[6530]), N.copy, ref S[6531], J.Get(self, N.pos, ref S[6532]));
return default(Val);
}
Val G_1022 = J.Get(self, N.G, ref S[6533]);
Val pl_1023 = J.Get(G_1022, N.player, ref S[6534]);
p_1024 = J.Get(self, N.pos, ref S[6535]);
Val toP_1025 = J.M(v3_30, N.set, ref S[6536], (J.Xn(J.Get(pl_1023, N.pos, ref S[6537]), ref S[6538]) - J.Xn(p_1024, ref S[6539])), 0d, (J.Zn(J.Get(pl_1023, N.pos, ref S[6540]), ref S[6541]) - J.Zn(p_1024, ref S[6542])));
double dP_1026 = (J.T(out double t361, J.N(J.M(toP_1025, N.length, ref S[6543]))) ? t361 : 1d);
bool move_1027(double vx_1029, double vz_1030) { double nx_1031 = (J.Xn(p_1024, ref S[6544]) + (vx_1029 * J.N(dt_1021)));
double nz_1032 = (J.Zn(p_1024, ref S[6545]) + (vz_1030 * J.N(dt_1021)));
double gy_1033 = M_world.groundAt_145(nx_1031, nz_1032, (J.Yn(p_1024, ref S[6546]) + 2d));
if ((((gy_1033 == (-double.PositiveInfinity)) || (gy_1033 < (J.Yn(p_1024, ref S[6548]) - 2.5d))) || (Lib.Hypot((nx_1031 - J.Xn(J.Get(self, N.home, ref S[6553]), ref S[6554])), (nz_1032 - J.Zn(J.Get(self, N.home, ref S[6555]), ref S[6556]))) > 20d))) { return false;
}
_ = J.Set(p_1024, N.x, ref S[6557], nx_1031);
_ = J.Set(p_1024, N.z, ref S[6558], nz_1032);
_ = J.Set(p_1024, N.y, ref S[6559], gy_1033);
return true;
}
Val face_1028(double x_1034, double z_1035, double k_1036) { double want_1037 = Lib.Atan2(x_1034, z_1035);
double d_1038 = (want_1037 - J.Gn(self, N.yaw, ref S[6560]));
_ = (d_1038 = Lib.Atan2(Lib.Sin(d_1038), Lib.Cos(d_1038)));
_ = J.Set(self, N.yaw, ref S[6562], (J.Gn(self, N.yaw, ref S[6561]) + Lib.Max(((-k_1036) * J.N(dt_1021)), Lib.Min((k_1036 * J.N(dt_1021)), d_1038))));
return default(Val);
}
if (!J.Eq(J.Get(self, N.phase, ref S[6563]), (Val)("pinned"))) { Val m_1039 = J.M(self, N.puller, ref S[6564]);
if (J.T(m_1039)) { double dx_1040 = (J.Xn(J.Get(m_1039, N.pos, ref S[6565]), ref S[6566]) - J.Xn(p_1024, ref S[6567]));
double dz_1041 = (J.Zn(J.Get(m_1039, N.pos, ref S[6568]), ref S[6569]) - J.Zn(p_1024, ref S[6570]));
double d_1042 = Lib.Hypot(dx_1040, dz_1041);
double rr_1043 = (J.Gn(m_1039, N.r, ref S[6571]) + 1.9d);
if ((d_1042 > rr_1043)) { _ = move_1027(((dx_1040 / d_1042) * 12d), ((dz_1041 / d_1042) * 12d));
_ = face_1028((-dx_1040), (-dz_1041), 8d);
if ((Lib.Random() < (J.N(dt_1021) * 30d))) { _ = M_fx.spawn_19(J.M(J.M(J.M(v3b_31, N.copy, ref S[6572], p_1024), N.lerp, ref S[6573], J.Get(m_1039, N.pos, ref S[6574]), Lib.Random()), N.setY, ref S[6575], (J.Yn(p_1024, ref S[6576]) + 1.5d)), J.O(L5, 0d, 0.6d, 0d), J.O(L6, 10143999d, 0.35d, 0.4d));
}
} else { _ = J.Set(self, N.phase, ref S[6577], "pinned");
_ = J.Set(self, N.pin, ref S[6578], m_1039);
_ = J.Set(self, N.pinT, ref S[6579], PIN_T_66);
_ = J.Set(self, N.took, ref S[6580], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_1022, N.shake, ref S[6581], 0.5d);
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6582]), N.clone, ref S[6583]), J.O(L0, 50d, 10143999d, 8d, 0.8d, 0.5d));
_ = J.M(J.Get(G_1022, N.ui, ref S[6584]), N.banner, ref S[6585], "the stone has it", "Held fast!", "Strike while it struggles");
_ = J.M(G_1022, N.hintOnce, ref S[6586], "lode-guard-open", "Held! Hit it now, or pound the ground beside it.", 5d);
}
_ = J.M(J.Get(self, N.legs, ref S[6587]), N.forEach, ref S[6588], J.F2((_336, g_1044, i_1045) => (Val)(J.Set(J.Get(g_1044, N.rotation, ref S[6591]), N.x, ref S[6592], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[6590])) * 14d)), i_1045))) * 0.5d)))));
_ = J.M(self, N.pose, ref S[6593]);
return default(Val);
}
}
if (J.Eq(J.Get(self, N.phase, ref S[6594]), (Val)("pinned"))) { _ = J.Set(self, N.pinT, ref S[6596], (J.Gn(self, N.pinT, ref S[6595]) - J.N(dt_1021)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6600]), N.rotation, ref S[6601]), N.z, ref S[6602], (Lib.Sin((J.N(J.Get(self, N.t, ref S[6599])) * 22d)) * 0.06d));
_ = J.M(J.Get(self, N.legs, ref S[6603]), N.forEach, ref S[6604], J.F2((_337, g_1046, i_1047) => (Val)(J.Set(J.Get(g_1046, N.rotation, ref S[6607]), N.x, ref S[6608], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6606])) * 18d) + (J.N(i_1047) * 1.7d))) * 0.6d)))));
if ((J.Gn(self, N.pinT, ref S[6610]) <= 0d)) { _ = J.M(self, N.tearFree, ref S[6611]);
}
_ = J.M(self, N.pose, ref S[6612]);
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[6615]), N.rotation, ref S[6616]), N.z, ref S[6617], 0d);
if (J.Eq(J.Get(self, N.phase, ref S[6618]), (Val)("stalk"))) { _ = face_1028(J.Xn(toP_1025, ref S[6619]), J.Zn(toP_1025, ref S[6620]), 3d);
if ((dP_1026 > 5d)) { _ = move_1027((Lib.Sin(J.Gn(self, N.yaw, ref S[6621])) * 3.2d), (Lib.Cos(J.Gn(self, N.yaw, ref S[6622])) * 3.2d));
}
_ = J.M(J.Get(self, N.legs, ref S[6623]), N.forEach, ref S[6624], J.F2((_338, g_1048, i_1049) => (Val)(J.Set(J.Get(g_1048, N.rotation, ref S[6627]), N.x, ref S[6628], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6626])) * 7d) + ((J.N(i_1049) % 2d) * Math.PI))) * 0.4d)))));
if ((J.Set(self, N.phT, ref S[6632], (J.Gn(self, N.phT, ref S[6631]) - J.N(dt_1021))) <= 0d)) { _ = J.Set(self, N.phase, ref S[6633], "paw");
_ = J.Set(self, N.phT, ref S[6634], 0.9d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
} else if (J.Eq(J.Get(self, N.phase, ref S[6635]), (Val)("paw"))) { _ = face_1028(J.Xn(toP_1025, ref S[6636]), J.Zn(toP_1025, ref S[6637]), 6d);
_ = J.Set(J.Get(J.At(J.Get(self, N.legs, ref S[6641]), 2d), N.rotation, ref S[6642]), N.x, ref S[6643], (Lib.Sin((J.N(J.Get(self, N.t, ref S[6640])) * 16d)) * 0.8d));
if ((Lib.Random() < (J.N(dt_1021) * 20d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[6644], (J.Xn(p_1024, ref S[6645]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[6646])) * 1.5d)), (J.Yn(p_1024, ref S[6647]) + 0.2d), (J.Zn(p_1024, ref S[6648]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[6649])) * 1.5d))), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 1.5d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 10129536d, 0.6d, 0.6d));
}
if ((J.Set(self, N.phT, ref S[6653], (J.Gn(self, N.phT, ref S[6652]) - J.N(dt_1021))) <= 0d)) { _ = J.Set(self, N.phase, ref S[6654], "charge");
_ = J.Set(self, N.phT, ref S[6655], 1.5d);
_ = J.M(J.Get(self, N.dir, ref S[6656]), N.set, ref S[6657], Lib.Sin(J.Gn(self, N.yaw, ref S[6658])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[6659])));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_1022, N.hintOnce, ref S[6660], "lode-guard-charge", "It charges! Jump aside, or lead it past a cool stone.", 6d);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[6661]), (Val)("charge"))) { bool ok_1050 = move_1027((J.Xn(J.Get(self, N.dir, ref S[6662]), ref S[6663]) * (14d + (J.N(J.Get(self, N.anger, ref S[6664])) * 1.5d))), (J.Zn(J.Get(self, N.dir, ref S[6665]), ref S[6666]) * (14d + (J.N(J.Get(self, N.anger, ref S[6667])) * 1.5d))));
_ = J.M(J.Get(self, N.legs, ref S[6668]), N.forEach, ref S[6669], J.F2((_339, g_1051, i_1052) => (Val)(J.Set(J.Get(g_1051, N.rotation, ref S[6672]), N.x, ref S[6673], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6671])) * 20d) + ((J.N(i_1052) % 2d) * Math.PI))) * 0.7d)))));
if ((!ok_1050 || (J.Set(self, N.phT, ref S[6677], (J.Gn(self, N.phT, ref S[6676]) - J.N(dt_1021))) <= 0d))) { _ = J.M(self, N.ringOut, ref S[6678], J.M(p_1024, N.clone, ref S[6679]), 13154464d, 8d);
_ = J.Set(self, N.runs, ref S[6681], J.Add((J.T(out Val t369, J.Get(self, N.runs, ref S[6680])) ? t369 : (Val)(0d)), (Val)(1d)));
if (J.Le(J.Get(self, N.runs, ref S[6684]), J.Get(self, N.anger, ref S[6685]))) { _ = J.Set(self, N.phase, ref S[6686], "paw");
_ = J.Set(self, N.phT, ref S[6687], 0.55d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
} else { _ = J.Set(self, N.runs, ref S[6688], 0d);
_ = J.Set(self, N.phase, ref S[6689], "stalk");
_ = J.Set(self, N.phT, ref S[6690], 2.2d);
}
}
}


_ = J.M(self, N.touch, ref S[6691], 2.2d, 3.2d);
_ = J.M(self, N.pose, ref S[6692]);
return default(Val);
}
public static Val Ram_67_pose(Val self) { Val o_1053 = J.Get(self, N.obj, ref S[6693]);
_ = J.M(J.Get(o_1053, N.position, ref S[6694]), N.copy, ref S[6695], J.Get(self, N.pos, ref S[6696]));
_ = J.M(J.Get(o_1053, N.rotation, ref S[6697]), N.set, ref S[6698], 0d, J.Get(self, N.yaw, ref S[6699]), 0d);
{ Arr t370 = J.It(J.Get(self, N.eyes, ref S[6700])); for (int it370 = 0; it370 < t370.n; it370++) { Val m_1054 = t370.a[it370];
{ _ = J.M(J.Get(J.Get(m_1054, N.material, ref S[6701]), N.color, ref S[6702]), N.setHex, ref S[6703], (J.Eq(J.Get(self, N.phase, ref S[6704]), (Val)("pinned")) ? 10143999d : 16756816d));
} } }
_ = J.M(J.Get(J.Get(self, N.glow, ref S[6705]), N.scale, ref S[6706]), N.setScalar, ref S[6707], (J.Eq(J.Get(self, N.phase, ref S[6708]), (Val)("pinned")) ? 5d : 0.01d));
return default(Val);
}
public static Val Ram_67_fireAt(Val self, Val pos_1055, Val r_1056) { if ((!J.T(J.Get(self, N.awake, ref S[6709])) || (J.N(J.M(pos_1055, N.distanceTo, ref S[6712], J.M(self, N.hitSphere, ref S[6713]))) > J.N(J.Add((Val)(2.6d), r_1056))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6714]))) { _ = J.M(self, N.hurt, ref S[6715], 1d, J.M(pos_1055, N.clone, ref S[6716]));
} else { _ = J.M(self, N.clang, ref S[6717], J.M(pos_1055, N.clone, ref S[6718]));
}
return (Val)(true);
}
public static Val Ram_67_waterAt(Val self, Val pos_1057, Val r_1058) { if ((!J.T(J.Get(self, N.awake, ref S[6719])) || (J.N(J.M(pos_1057, N.distanceTo, ref S[6722], J.M(self, N.hitSphere, ref S[6723]))) > J.N(J.Add((Val)(2.6d), r_1058))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[6724]))) { _ = J.M(self, N.hurt, ref S[6725], 1d, J.M(pos_1057, N.clone, ref S[6726]));
} else { _ = J.M(self, N.clang, ref S[6727], J.M(pos_1057, N.clone, ref S[6728]));
}
return (Val)(true);
}
public static Val Ram_67_gust(Val self, Val pl_1059, Val f_1060) { if ((!J.T(J.Get(self, N.awake, ref S[6729])) || !J.T(J.Get(self, N.open, ref S[6730])))) { return default(Val);
}
double dx_1061 = (J.Xn(J.Get(self, N.pos, ref S[6731]), ref S[6732]) - J.Xn(J.Get(pl_1059, N.pos, ref S[6733]), ref S[6734]));
double dz_1062 = (J.Zn(J.Get(self, N.pos, ref S[6735]), ref S[6736]) - J.Zn(J.Get(pl_1059, N.pos, ref S[6737]), ref S[6738]));
double d_1063 = Lib.Hypot(dx_1061, dz_1062);
if (((d_1063 < 9d) && ((((dx_1061 * J.Xn(f_1060, ref S[6741])) + (dz_1062 * J.Zn(f_1060, ref S[6742]))) / (J.T(out double t372, d_1063) ? t372 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[6743], 1d, J.M(J.M(self, N.hitSphere, ref S[6744]), N.clone, ref S[6745]));
}
return default(Val);
}
public static Val Ram_67_pound(Val self, Val q_1064) { if ((J.T(J.Get(self, N.open, ref S[6746])) && (Lib.Hypot((J.Xn(q_1064, ref S[6753]) - J.Xn(J.Get(self, N.pos, ref S[6754]), ref S[6755])), (J.Zn(q_1064, ref S[6756]) - J.Zn(J.Get(self, N.pos, ref S[6757]), ref S[6758]))) < 5d))) { _ = J.M(self, N.hurt, ref S[6759], 2d, J.M(q_1064, N.clone, ref S[6760]));
}
return default(Val);
}
public static Val Ram_67_solidHit(Val self, Val pos_1065) { return (J.T(out Val t373, J.Get(self, N.awake, ref S[6761])) ? (Val)((J.N(J.M(pos_1065, N.distanceTo, ref S[6764], J.M(self, N.hitSphere, ref S[6765]))) < 2.2d)) : t373);
}
public static Val Ram_67_targets(Val self, Val consider_1066, Val wantFire_1067, Val wantWater_1068) { if (!J.T(J.Get(self, N.awake, ref S[6766]))) { return default(Val);
}
Val k_1069 = J.Get(J.Get(J.Get(self, N.G, ref S[6767]), N.spells, ref S[6768]), N.kind, ref S[6769]);
Val p_1070 = J.Get(J.Get(J.Get(self, N.G, ref S[6770]), N.player, ref S[6771]), N.pos, ref S[6772]);
if ((J.T(J.Get(self, N.open, ref S[6773])) && ((J.T(wantFire_1067) || J.Eq(k_1069, (Val)("ember"))) || J.Eq(k_1069, (Val)("gale"))))) { _ = J.C(consider_1066, J.M(J.M(self, N.hitSphere, ref S[6774]), N.clone, ref S[6775]), 0.5d);
}
if (((J.T(wantWater_1068) || J.Eq(k_1069, (Val)("tide"))) && !J.T(J.Get(self, N.open, ref S[6776])))) { { Arr t374 = J.It(J.M(self, N.stones, ref S[6777])); for (int it374 = 0; it374 < t374.n; it374++) { Val m_1071 = t374.a[it374];
{ if ((J.T(J.Get(m_1071, N.hot, ref S[6778])) && (Lib.Hypot((J.Xn(J.Get(m_1071, N.pos, ref S[6785]), ref S[6786]) - J.Xn(p_1070, ref S[6787])), (J.Zn(J.Get(m_1071, N.pos, ref S[6788]), ref S[6789]) - J.Zn(p_1070, ref S[6790]))) < 22d))) { _ = J.C(consider_1066, J.M(J.Get(J.Get(self, N.G, ref S[6791]), N.lode, ref S[6792]), N.aimPt, ref S[6793], m_1071), 0.45d);
}
} } }
}
return default(Val);
}
public static Val Daubgiant_69_ctor(Val self, Val G_1072) { _ = Guardian_36_ctor(self, G_1072, "slip", "the Daubgiant", "slip", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[6794], "heart30");
_ = J.Set(self, N.intro, ref S[6795], "Soft as river clay");
_ = J.Set(self, N.hint, ref S[6796], "Every blow sinks into soft clay. Bake it hard first: then it cracks.");
_ = J.Set(self, N.home, ref S[6801], M_world.P_148((Val)("slip"), J.Xn(J.Get(M_world.SD_98, N.guard, ref S[6797]), ref S[6798]), J.Zn(J.Get(M_world.SD_98, N.guard, ref S[6799]), ref S[6800]), 0d));
_ = J.Set(self, N.pool, ref S[6806], M_world.P_148((Val)("slip"), J.Xn(J.Get(M_world.SD_98, N.pool, ref S[6802]), ref S[6803]), J.Zn(J.Get(M_world.SD_98, N.pool, ref S[6804]), ref S[6805]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[6807]), N.copy, ref S[6808], J.Get(self, N.home, ref S[6809]));
_ = J.Set(self, N.yaw, ref S[6810], 0d);
_ = J.Set(self, N.bakeT, ref S[6811], 0d);
_ = J.Set(self, N.shotT, ref S[6812], 2d);
_ = J.Set(self, N.stompT, ref S[6813], 5d);
_ = J.Set(self, N.mat, ref S[6814], M_beasts.skin_7(J.O(L28, 1d, 12893360d)));
Val add_1073(Val par_1075, Val geo_1076, Val mat_1077, Val x_1078, Val y_1079, Val z_1080) { Val m_1081 = (Val)new Three.Mesh(geo_1076, mat_1077);
_ = J.M(J.Get(m_1081, N.position, ref S[6815]), N.set, ref S[6816], x_1078, y_1079, z_1080);
_ = J.Set(m_1081, N.castShadow, ref S[6817], true);
_ = J.M(par_1075, N.add, ref S[6818], m_1081);
return m_1081;
}
Val b_1074 = J.Set(self, N.body, ref S[6819], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[6820]), N.add, ref S[6821], b_1074);
{ Val q_1082 = J.M(M_beasts.BEASTS_24, N.daub, ref S[6822], b_1074, J.Get(self, N.mat, ref S[6823]));
_ = J.Set(self, N.arms, ref S[6825], J.Get(q_1082, N.arms, ref S[6824]));
_ = J.Set(self, N.legs, ref S[6827], J.Get(q_1082, N.legs, ref S[6826]));
_ = J.Set(self, N.eyes, ref S[6829], J.Get(q_1082, N.eyes, ref S[6828]));
}
{ Val pm_1083 = lvl_35((Val)new Three.Mesh((Val)new Three.CircleGeometry((J.Gn(J.Get(M_world.SD_98, N.pool, ref S[6830]), N.r, ref S[6831]) * 1.6d), 20d), (Val)new Three.MeshLambertMaterial(J.O(L2, 6974056d))), (Val)("slip"));
_ = J.Set(J.Get(pm_1083, N.rotation, ref S[6833]), N.x, ref S[6834], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(pm_1083, N.position, ref S[6835]), N.copy, ref S[6836], J.Get(self, N.pool, ref S[6837])), N.setY, ref S[6838], (J.Yn(J.Get(self, N.pool, ref S[6839]), ref S[6840]) + 0.06d));
_ = J.M(J.Get(G_1072, N.scene, ref S[6841]), N.add, ref S[6842], pm_1083);
}
_ = J.Set(self, N.glow, ref S[6843], M_fx.glowSprite_24((Val)(16751184d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[6846]), N.position, ref S[6847]), N.y, ref S[6848], 3d);
_ = J.M(J.Get(self, N.obj, ref S[6849]), N.add, ref S[6850], J.Get(self, N.glow, ref S[6851]));
_ = J.M(self, N.sleepPose, ref S[6852]);
return default(Val);
}
public static Val Daubgiant_69_sleepPose(Val self) { _ = J.M(J.Get(self, N.pos, ref S[6853]), N.copy, ref S[6854], J.Get(self, N.home, ref S[6855]));
_ = J.Set(J.Get(self, N.pos, ref S[6863]), N.y, ref S[6864], M_world.groundAt_145(J.Xn(J.Get(self, N.pos, ref S[6857]), ref S[6858]), J.Zn(J.Get(self, N.pos, ref S[6859]), ref S[6860]), (J.Yn(J.Get(self, N.pos, ref S[6861]), ref S[6862]) + 4d)));
_ = J.Set(self, N.bakeT, ref S[6865], 0d);
_ = J.M(self, N.look, ref S[6866]);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6867]), N.position, ref S[6868]), N.copy, ref S[6869], J.Get(self, N.pos, ref S[6870]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[6871]), N.rotation, ref S[6872]), N.set, ref S[6873], 0d, 0d, 0d);
_ = J.M(J.Get(J.Get(self, N.body, ref S[6874]), N.scale, ref S[6875]), N.set, ref S[6876], 1d, 0.92d, 1d);
_ = J.Set(J.Get(self, N.obj, ref S[6879]), N.visible, ref S[6880], !J.T(J.Get(self, N.dead, ref S[6878])));
return default(Val);
}
public static Val Daubgiant_69_get_open(Val self) { return (Val)((J.Gn(self, N.bakeT, ref S[6882]) > 0d));
}
public static Val Daubgiant_69_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[6883], J.X(J.Get(self, N.pos, ref S[6884]), ref S[6885]), (J.Yn(J.Get(self, N.pos, ref S[6886]), ref S[6887]) + 3d), J.Z(J.Get(self, N.pos, ref S[6888]), ref S[6889]));
}
public static Val Daubgiant_69_close(Val self) { _ = J.Set(self, N.bakeT, ref S[6891], Lib.Min(J.Gn(self, N.bakeT, ref S[6890]), 0.4d));
return default(Val);
}
public static Val Daubgiant_69_look(Val self) { _ = J.M(J.Get(J.Get(self, N.mat, ref S[6892]), N.color, ref S[6893]), N.setHex, ref S[6894], ((J.Gn(self, N.bakeT, ref S[6896]) > 0d) ? 14710856d : 12893360d));
return default(Val);
}
public static Val Daubgiant_69_bake(Val self) { Val G_1084 = J.Get(self, N.G, ref S[6897]);
_ = J.Set(self, N.bakeT, ref S[6898], BAKE_T_68);
_ = J.Set(self, N.took, ref S[6899], 0d);
_ = J.M(self, N.look, ref S[6900]);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6901]), N.clone, ref S[6902]), J.O(L1, 50d, 16751184d, 7d, 0.8d, 0.55d, 2d));
_ = J.M(J.Get(G_1084, N.ui, ref S[6903]), N.banner, ref S[6904], "baked hard", "Brittle!", "Crack it before it softens");
_ = J.M(G_1084, N.hintOnce, ref S[6905], "slip-guard-open", "Baked hard and brittle: hit it now, or pound the ground beside it. It will make for its pool.", 6d);
return default(Val);
}
public static Val Daubgiant_69_soften(Val self, Val quiet_1085) { _ = J.Set(self, N.bakeT, ref S[6906], 0d);
_ = J.M(self, N.look, ref S[6907]);
if (!J.T(quiet_1085)) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(self, N.hitSphere, ref S[6908]), N.clone, ref S[6909]), J.O(L0, 30d, 14215408d, 5d, 0.7d, 0.5d));
}
return default(Val);
}
public static Val Daubgiant_69_update(Val self, Val dt_1086) { Val p_1089 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[6910]))) { _ = J.Set(J.Get(self, N.obj, ref S[6912]), N.visible, ref S[6913], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[6914], dt_1086))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[6915]), N.position, ref S[6916]), N.copy, ref S[6917], J.Get(self, N.pos, ref S[6918]));
return default(Val);
}
Val G_1087 = J.Get(self, N.G, ref S[6919]);
Val pl_1088 = J.Get(G_1087, N.player, ref S[6920]);
p_1089 = J.Get(self, N.pos, ref S[6921]);
Val toP_1090 = J.M(v3_30, N.set, ref S[6922], (J.Xn(J.Get(pl_1088, N.pos, ref S[6923]), ref S[6924]) - J.Xn(p_1089, ref S[6925])), 0d, (J.Zn(J.Get(pl_1088, N.pos, ref S[6926]), ref S[6927]) - J.Zn(p_1089, ref S[6928])));
double dP_1091 = (J.T(out double t380, J.N(J.M(toP_1090, N.length, ref S[6929]))) ? t380 : 1d);
bool move_1092(double vx_1095, double vz_1096) { double nx_1097 = (J.Xn(p_1089, ref S[6930]) + (vx_1095 * J.N(dt_1086)));
double nz_1098 = (J.Zn(p_1089, ref S[6931]) + (vz_1096 * J.N(dt_1086)));
double gy_1099 = M_world.groundAt_145(nx_1097, nz_1098, (J.Yn(p_1089, ref S[6932]) + 2d));
if ((((gy_1099 == (-double.PositiveInfinity)) || (gy_1099 < (J.Yn(p_1089, ref S[6934]) - 2.5d))) || (Lib.Hypot((nx_1097 - J.Xn(J.Get(self, N.home, ref S[6939]), ref S[6940])), (nz_1098 - J.Zn(J.Get(self, N.home, ref S[6941]), ref S[6942]))) > 22d))) { return false;
}
_ = J.Set(p_1089, N.x, ref S[6943], nx_1097);
_ = J.Set(p_1089, N.z, ref S[6944], nz_1098);
_ = J.Set(p_1089, N.y, ref S[6945], gy_1099);
return true;
}
Val face_1093(double x_1100, double z_1101, double k_1102) { double want_1103 = Lib.Atan2(x_1100, z_1101);
double d_1104 = (want_1103 - J.Gn(self, N.yaw, ref S[6946]));
_ = (d_1104 = Lib.Atan2(Lib.Sin(d_1104), Lib.Cos(d_1104)));
_ = J.Set(self, N.yaw, ref S[6948], (J.Gn(self, N.yaw, ref S[6947]) + Lib.Max(((-k_1102) * J.N(dt_1086)), Lib.Min((k_1102 * J.N(dt_1086)), d_1104))));
return default(Val);
}
Val walk_1094(double k_1105) { _ = J.M(J.Get(self, N.legs, ref S[6949]), N.forEach, ref S[6950], J.F2((_360, g_1106, i_1107) => (Val)(J.Set(J.Get(g_1106, N.rotation, ref S[6953]), N.x, ref S[6954], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[6952])) * k_1105) + (J.N(i_1107) * Math.PI))) * 0.5d)))));
_ = J.M(J.Get(self, N.arms, ref S[6955]), N.forEach, ref S[6956], J.F2((_361, g_1108, i_1109) => (Val)(J.Set(J.Get(g_1108, N.rotation, ref S[6959]), N.x, ref S[6960], ((-Lib.Sin(((J.N(J.Get(self, N.t, ref S[6958])) * k_1105) + (J.N(i_1109) * Math.PI)))) * 0.4d)))));
return default(Val);
}
if (J.T(J.Get(self, N.open, ref S[6961]))) { _ = J.Set(self, N.bakeT, ref S[6963], (J.Gn(self, N.bakeT, ref S[6962]) - J.N(dt_1086)));
double tx_1110 = (J.Xn(J.Get(self, N.pool, ref S[6964]), ref S[6965]) - J.Xn(p_1089, ref S[6966]));
double tz_1111 = (J.Zn(J.Get(self, N.pool, ref S[6967]), ref S[6968]) - J.Zn(p_1089, ref S[6969]));
double d_1112 = Lib.Hypot(tx_1110, tz_1111);
_ = face_1093(tx_1110, tz_1111, 2d);
if ((d_1112 > 1.5d)) { _ = move_1092(((tx_1110 / d_1112) * 1.6d), ((tz_1111 / d_1112) * 1.6d));
}
_ = walk_1094(4d);
if ((Lib.Random() < (J.N(dt_1086) * 6d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[6970], (J.Xn(p_1089, ref S[6971]) + ((Lib.Random() - 0.5d) * 2d)), ((J.Yn(p_1089, ref S[6972]) + 3d) + (Lib.Random() * 2d)), (J.Zn(p_1089, ref S[6973]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L5, 0d, 1.2d, 0d), J.O(L6, 16751184d, 0.6d, 0.4d));
}
if (((d_1112 < 1.8d) && (J.Gn(self, N.bakeT, ref S[6975]) > 0.6d))) { _ = J.Set(self, N.bakeT, ref S[6976], 0.6d);
_ = J.M(G_1087, N.hintOnce, ref S[6977], "slip-guard-pool", "Back in its pool, the clay goes soft again.", 5d);
}
if ((J.Gn(self, N.bakeT, ref S[6979]) <= 0d)) { _ = J.M(self, N.soften, ref S[6980]);
_ = J.Set(self, N.shotT, ref S[6981], 1.5d);
}
} else { _ = face_1093(J.Xn(toP_1090, ref S[6982]), J.Zn(toP_1090, ref S[6983]), 2.5d);
if ((dP_1091 > 6d)) { _ = move_1092((Lib.Sin(J.Gn(self, N.yaw, ref S[6984])) * 2.6d), (Lib.Cos(J.Gn(self, N.yaw, ref S[6985])) * 2.6d));
}
_ = walk_1094(5d);
if ((J.Set(self, N.shotT, ref S[6989], (J.Gn(self, N.shotT, ref S[6988]) - J.N(dt_1086))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[6990], 2.4d);
Val from_1113 = J.M(J.M(v3b_31, N.set, ref S[6991], J.X(p_1089, ref S[6992]), (J.Yn(p_1089, ref S[6993]) + 4.4d), J.Z(p_1089, ref S[6994])), N.clone, ref S[6995]);
_ = J.M(self, N.shoot, ref S[6996], from_1113, J.M(J.M(J.Get(pl_1088, N.pos, ref S[6997]), N.clone, ref S[6998]), N.setY, ref S[6999], (J.Yn(J.Get(pl_1088, N.pos, ref S[7000]), ref S[7001]) + 0.8d)), 13d, 9075304d, 0.25d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7004]), 1d), N.rotation, ref S[7005]), N.x, ref S[7006], (-2d));
}
if ((J.Set(self, N.stompT, ref S[7010], (J.Gn(self, N.stompT, ref S[7009]) - J.N(dt_1086))) <= 0d)) { _ = J.Set(self, N.stompT, ref S[7011], 6.5d);
_ = J.M(self, N.ringOut, ref S[7012], J.M(p_1089, N.clone, ref S[7013]), 11573886d, 8d);
_ = J.M(G_1087, N.shake, ref S[7014], 0.4d);
}
}
_ = J.M(self, N.touch, ref S[7015], 2d, 5d);
_ = J.M(self, N.pose, ref S[7016]);
return default(Val);
}
public static Val Daubgiant_69_pose(Val self) { Val o_1114 = J.Get(self, N.obj, ref S[7017]);
_ = J.M(J.Get(o_1114, N.position, ref S[7018]), N.copy, ref S[7019], J.Get(self, N.pos, ref S[7020]));
_ = J.M(J.Get(o_1114, N.rotation, ref S[7021]), N.set, ref S[7022], 0d, J.Get(self, N.yaw, ref S[7023]), 0d);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[7024]), N.scale, ref S[7025]), N.setScalar, ref S[7026], (J.T(J.Get(self, N.open, ref S[7027])) ? 4d : 0.01d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7032]), N.position, ref S[7033]), N.y, ref S[7034], (J.T(J.Get(self, N.open, ref S[7030])) ? 0d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[7031])) * 3d)) * 0.06d)));
return default(Val);
}
public static Val Daubgiant_69_fireAt(Val self, Val pos_1115, Val r_1116) { if ((!J.T(J.Get(self, N.awake, ref S[7035])) || (J.N(J.M(pos_1115, N.distanceTo, ref S[7038], J.M(self, N.hitSphere, ref S[7039]))) > J.N(J.Add((Val)(2.8d), r_1116))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[7040]))) { _ = J.M(self, N.hurt, ref S[7041], 1d, J.M(pos_1115, N.clone, ref S[7042]));
} else { _ = J.M(self, N.bake, ref S[7043]);
}
return (Val)(true);
}
public static Val Daubgiant_69_waterAt(Val self, Val pos_1117, Val r_1118) { if ((!J.T(J.Get(self, N.awake, ref S[7044])) || (J.N(J.M(pos_1117, N.distanceTo, ref S[7047], J.M(self, N.hitSphere, ref S[7048]))) > J.N(J.Add((Val)(2.8d), r_1118))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[7049]))) { _ = J.M(self, N.soften, ref S[7050]);
_ = J.M(J.Get(self, N.G, ref S[7051]), N.hintOnce, ref S[7052], "slip-guard-wet", "Water softens it again. Not that!", 5d);
}
return (Val)(true);
}
public static Val Daubgiant_69_gust(Val self, Val pl_1119, Val f_1120) { if (!J.T(J.Get(self, N.awake, ref S[7053]))) { return default(Val);
}
double dx_1121 = (J.Xn(J.Get(self, N.pos, ref S[7054]), ref S[7055]) - J.Xn(J.Get(pl_1119, N.pos, ref S[7056]), ref S[7057]));
double dz_1122 = (J.Zn(J.Get(self, N.pos, ref S[7058]), ref S[7059]) - J.Zn(J.Get(pl_1119, N.pos, ref S[7060]), ref S[7061]));
double d_1123 = Lib.Hypot(dx_1121, dz_1122);
if (((d_1123 < 9d) && ((((dx_1121 * J.Xn(f_1120, ref S[7064])) + (dz_1122 * J.Zn(f_1120, ref S[7065]))) / (J.T(out double t386, d_1123) ? t386 : 1d)) > 0.4d))) { if (J.T(J.Get(self, N.open, ref S[7066]))) { _ = J.M(self, N.hurt, ref S[7067], 1d, J.M(J.M(self, N.hitSphere, ref S[7068]), N.clone, ref S[7069]));
} else { _ = J.M(self, N.clang, ref S[7070], J.M(J.M(self, N.hitSphere, ref S[7071]), N.clone, ref S[7072]));
}
}
return default(Val);
}
public static Val Daubgiant_69_pound(Val self, Val q_1124) { if ((J.T(J.Get(self, N.open, ref S[7073])) && (Lib.Hypot((J.Xn(q_1124, ref S[7080]) - J.Xn(J.Get(self, N.pos, ref S[7081]), ref S[7082])), (J.Zn(q_1124, ref S[7083]) - J.Zn(J.Get(self, N.pos, ref S[7084]), ref S[7085]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[7086], 2d, J.M(q_1124, N.clone, ref S[7087]));
}
return default(Val);
}
public static Val Daubgiant_69_solidHit(Val self, Val pos_1125) { return (J.T(out Val t387, J.Get(self, N.awake, ref S[7088])) ? (Val)((J.N(J.M(pos_1125, N.distanceTo, ref S[7091], J.M(self, N.hitSphere, ref S[7092]))) < 2.4d)) : t387);
}
public static Val Daubgiant_69_targets(Val self, Val consider_1126, Val wantFire_1127, Val wantWater_1128) { if (!J.T(J.Get(self, N.awake, ref S[7093]))) { return default(Val);
}
Val k_1129 = J.Get(J.Get(J.Get(self, N.G, ref S[7094]), N.spells, ref S[7095]), N.kind, ref S[7096]);
if (((J.T(wantFire_1127) || J.Eq(k_1129, (Val)("ember"))) || (J.T(J.Get(self, N.open, ref S[7097])) && J.Eq(k_1129, (Val)("gale"))))) { _ = J.C(consider_1126, J.M(J.M(self, N.hitSphere, ref S[7098]), N.clone, ref S[7099]), 0.5d);
}
return default(Val);
}
public static Val CanopyKing_75_ctor(Val self, Val G_1130) { _ = Guardian_36_ctor(self, G_1130, "sway", "the Canopy King", "sway", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[7100], "heart31");
_ = J.Set(self, N.intro, ref S[7101], "Lord of the high boughs");
_ = J.Set(self, N.hint, ref S[7102], "Up in the vines it is out of reach. Watch which vine it eyes, and burn that vine before it lands.");
_ = J.Set(self, N.home, ref S[7107], M_world.P_148((Val)("sway"), J.Xn(J.Get(M_world.SW_112, N.guard, ref S[7103]), ref S[7104]), J.Zn(J.Get(M_world.SW_112, N.guard, ref S[7105]), ref S[7106]), 0d));
_ = J.M(J.Get(self, N.pos, ref S[7108]), N.copy, ref S[7109], J.Get(self, N.home, ref S[7110]));
_ = J.Set(self, N.yaw, ref S[7111], 0d);
_ = J.Set(self, N.mode, ref S[7112], "sleep");
_ = J.Set(self, N.vine, ref S[7113], (-1d));
_ = J.Set(self, N.next, ref S[7114], (-1d));
_ = J.Set(self, N.modeT, ref S[7115], 0d);
_ = J.Set(self, N.shotT, ref S[7116], 2d);
_ = J.Set(self, N.vy, ref S[7117], 0d);
_ = J.Set(self, N.H, ref S[7118], (Val)new Three.Vector3());
_ = J.Set(self, N.Hs, ref S[7119], (Val)new Three.Vector3());
Val b_1131 = J.Set(self, N.body, ref S[7120], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7121]), N.add, ref S[7122], b_1131);
{ Val q_1132 = J.M(M_beasts.BEASTS_24, N.king, ref S[7123], b_1131, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.arms, ref S[7125], J.Get(q_1132, N.arms, ref S[7124]));
_ = J.Set(self, N.legs, ref S[7127], J.Get(q_1132, N.legs, ref S[7126]));
_ = J.Set(self, N.eyes, ref S[7129], J.Get(q_1132, N.eyes, ref S[7128]));
}
_ = J.Set(self, N.glow, ref S[7130], M_fx.glowSprite_24((Val)(11071626d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7133]), N.position, ref S[7134]), N.y, ref S[7135], 2.3d);
_ = J.M(J.Get(self, N.obj, ref S[7136]), N.add, ref S[7137], J.Get(self, N.glow, ref S[7138]));
_ = J.M(self, N.sleepPose, ref S[7139]);
return default(Val);
}
public static Val CanopyKing_75_vines(Val self) { return (J.T(out Val t389, (J.NN(out Val t390, J.Get(J.Get(self, N.G, ref S[7140]), N.sway, ref S[7141])) ? J.Get(t390, N.kingVines, ref S[7142]) : default(Val))) ? t389 : J.A());
}
public static Val CanopyKing_75_hold(Val self, Val i_1133, Val out_1134) { Val l_1135 = J.GetK(J.M(self, N.vines, ref S[7143]), i_1133);
if (!J.T(l_1135)) { return J.M(out_1134, N.copy, ref S[7144], J.Get(self, N.home, ref S[7145]));
}
Val u_1136 = J.M(J.M(v3_30, N.subVectors, ref S[7146], J.Get(l_1135, N.T, ref S[7147]), J.Get(l_1135, N.A, ref S[7148])), N.normalize, ref S[7149]);
return J.M(J.M(out_1134, N.copy, ref S[7150], J.Get(l_1135, N.A, ref S[7151])), N.addScaledVector, ref S[7152], u_1136, Lib.Min(HOLD_73, (J.Gn(l_1135, N.Lc, ref S[7153]) - 0.5d)));
}
public static Val CanopyKing_75_whole(Val self, Val l_1137) { return (Val)((J.N(J.Get(l_1137, N.L, ref S[7156])) >= (J.N(J.Get(l_1137, N.L0, ref S[7157])) - 0.5d)));
}
public static Val CanopyKing_75_unmark(Val self) { { Arr t391 = J.It(J.M(self, N.vines, ref S[7158])); for (int it391 = 0; it391 < t391.n; it391++) { Val l_1138 = t391.a[it391];
{ _ = J.Set(l_1138, N.mark, ref S[7159], false);
} } }
return default(Val);
}
public static Val CanopyKing_75_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7160], "sleep");
_ = J.M(self, N.unmark, ref S[7161]);
_ = J.M(J.M(J.Get(self, N.pos, ref S[7162]), N.copy, ref S[7163], J.Get(self, N.home, ref S[7164])), N.add, ref S[7165], J.M(v3_30, N.set, ref S[7166], 0d, 0d, 4.2d));
_ = J.Set(J.Get(self, N.pos, ref S[7174]), N.y, ref S[7175], M_world.groundAt_145(J.Xn(J.Get(self, N.pos, ref S[7168]), ref S[7169]), J.Zn(J.Get(self, N.pos, ref S[7170]), ref S[7171]), (J.Yn(J.Get(self, N.pos, ref S[7172]), ref S[7173]) + 4d)));
_ = J.Set(self, N.yaw, ref S[7176], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7177]), N.position, ref S[7178]), N.copy, ref S[7179], J.Get(self, N.pos, ref S[7180]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7181]), N.rotation, ref S[7182]), N.set, ref S[7183], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7186]), N.position, ref S[7187]), N.y, ref S[7188], (-0.6d));
_ = J.M(J.Get(self, N.arms, ref S[7189]), N.forEach, ref S[7190], J.F1((_375, a_1139) => J.M(J.Get(a_1139, N.rotation, ref S[7191]), N.set, ref S[7192], 0d, 0d, 0d)));
_ = J.Set(J.Get(self, N.obj, ref S[7195]), N.visible, ref S[7196], !J.T(J.Get(self, N.dead, ref S[7194])));
return default(Val);
}
public static Val CanopyKing_75_reset(Val self) { _ = Guardian_36_reset(self);
_ = J.Set(self, N.vine, ref S[7197], (-1d));
return default(Val);
}
public static Val CanopyKing_75_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7198]), (Val)("down")));
}
public static Val CanopyKing_75_hitSphere(Val self) { return (J.Eq(J.Get(self, N.mode, ref S[7199]), (Val)("down")) ? J.M(v3b_31, N.set, ref S[7200], J.X(J.Get(self, N.pos, ref S[7201]), ref S[7202]), (J.Yn(J.Get(self, N.pos, ref S[7203]), ref S[7204]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[7205]), ref S[7206])) : J.M(v3b_31, N.set, ref S[7207], J.X(J.Get(self, N.pos, ref S[7208]), ref S[7209]), (J.Yn(J.Get(self, N.pos, ref S[7210]), ref S[7211]) + 2.6d), J.Z(J.Get(self, N.pos, ref S[7212]), ref S[7213])));
}
public static Val CanopyKing_75_close(Val self) { if (J.Eq(J.Get(self, N.mode, ref S[7214]), (Val)("down"))) { _ = J.Set(self, N.modeT, ref S[7216], Lib.Min(J.Gn(self, N.modeT, ref S[7215]), 0.4d));
}
return default(Val);
}
public static Val CanopyKing_75_wake(Val self) { _ = Guardian_36_wake(self);
_ = J.M(self, N.climb, ref S[7217]);
return default(Val);
}
public static Val CanopyKing_75_pick(Val self, Val toPlayer_1140) { Val q_1143 = default(Val);
Val best_1144 = default(Val);
double bd_1145 = default(double);
Val G_1141 = J.Get(self, N.G, ref S[7218]);
Val vs_1142 = J.M(self, N.vines, ref S[7219]);
q_1143 = (J.T(toPlayer_1140) ? J.Get(J.Get(G_1141, N.player, ref S[7220]), N.pos, ref S[7221]) : J.Get(self, N.pos, ref S[7222]));
best_1144 = (Val)((-1d));
bd_1145 = 1000000000d;
_ = J.M(vs_1142, N.forEach, ref S[7223], J.F2((_382, l_1146, i_1147) => { if ((J.Eq(i_1147, J.Get(self, N.vine, ref S[7224])) || !J.T(J.M(self, N.whole, ref S[7225], l_1146)))) { return default(Val);
}
double d_1148 = Lib.Hypot((J.Xn(J.Get(l_1146, N.T, ref S[7226]), ref S[7227]) - J.Xn(q_1143, ref S[7228])), (J.Zn(J.Get(l_1146, N.T, ref S[7229]), ref S[7230]) - J.Zn(q_1143, ref S[7231])));
if ((d_1148 < bd_1145)) { _ = (bd_1145 = d_1148);
_ = (best_1144 = i_1147);
}
return default(Val);
}));
return best_1144;
}
public static Val CanopyKing_75_climb(Val self) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[7234]), N.rotation, ref S[7235]), N.z, ref S[7236], 0d);
Val j_1149 = J.M(self, N.pick, ref S[7237], false);
if ((J.N(j_1149) < 0d)) { _ = J.Set(self, N.mode, ref S[7238], "wait");
return default(Val);
}
_ = J.Set(self, N.vine, ref S[7239], (-1d));
_ = J.Set(self, N.next, ref S[7240], j_1149);
_ = J.Set(self, N.mode, ref S[7241], "leap");
_ = J.Set(self, N.modeT, ref S[7242], 0d);
_ = J.M(J.Get(self, N.Hs, ref S[7243]), N.set, ref S[7244], J.X(J.Get(self, N.pos, ref S[7245]), ref S[7246]), (J.Yn(J.Get(self, N.pos, ref S[7247]), ref S[7248]) + BELOW_74), J.Z(J.Get(self, N.pos, ref S[7249]), ref S[7250]));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
return default(Val);
}
public static Val CanopyKing_75_update(Val self, Val dt_1150) { Val p_1153 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[7251]))) { _ = J.Set(J.Get(self, N.obj, ref S[7253]), N.visible, ref S[7254], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7255], dt_1150))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[7256]), N.position, ref S[7257]), N.copy, ref S[7258], J.Get(self, N.pos, ref S[7259]));
return default(Val);
}
Val G_1151 = J.Get(self, N.G, ref S[7260]);
Val pl_1152 = J.Get(G_1151, N.player, ref S[7261]);
p_1153 = J.Get(self, N.pos, ref S[7262]);
Val vs_1154 = J.M(self, N.vines, ref S[7263]);
_ = J.Set(self, N.modeT, ref S[7265], J.Add(J.Get(self, N.modeT, ref S[7264]), dt_1150));
Val face_1155(double x_1156, double z_1157, double k_1158) { double want_1159 = Lib.Atan2((x_1156 - J.Xn(p_1153, ref S[7266])), (z_1157 - J.Zn(p_1153, ref S[7267])));
double d_1160 = (want_1159 - J.Gn(self, N.yaw, ref S[7268]));
_ = (d_1160 = Lib.Atan2(Lib.Sin(d_1160), Lib.Cos(d_1160)));
_ = J.Set(self, N.yaw, ref S[7270], (J.Gn(self, N.yaw, ref S[7269]) + Lib.Max(((-k_1158) * J.N(dt_1150)), Lib.Min((k_1158 * J.N(dt_1150)), d_1160))));
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7273]), N.position, ref S[7274]), N.y, ref S[7275], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7278]), N.rotation, ref S[7279]), N.x, ref S[7280], 0d);
if ((J.Eq(J.Get(self, N.mode, ref S[7281]), (Val)("hang")) || J.Eq(J.Get(self, N.mode, ref S[7282]), (Val)("eye")))) { Val l_1161 = J.GetK(vs_1154, J.Get(self, N.vine, ref S[7283]));
_ = J.M(self, N.hold, ref S[7284], J.Get(self, N.vine, ref S[7285]), J.Get(self, N.H, ref S[7286]));
_ = J.M(p_1153, N.set, ref S[7287], J.X(J.Get(self, N.H, ref S[7288]), ref S[7289]), (J.Yn(J.Get(self, N.H, ref S[7290]), ref S[7291]) - BELOW_74), J.Z(J.Get(self, N.H, ref S[7292]), ref S[7293]));
if (J.T(l_1161)) { double tx_1162 = (J.Xn(J.Get(pl_1152, N.pos, ref S[7294]), ref S[7295]) - J.Xn(J.Get(l_1161, N.T, ref S[7296]), ref S[7297]));
double tz_1163 = (J.Zn(J.Get(pl_1152, N.pos, ref S[7298]), ref S[7299]) - J.Zn(J.Get(l_1161, N.T, ref S[7300]), ref S[7301]));
double d_1164 = (J.T(out double t399, Lib.Hypot(tx_1162, tz_1163)) ? t399 : 1d);
_ = J.Set(J.Tmp(out Val t400, J.Get(l_1161, N.V, ref S[7302])), N.x, ref S[7305], (J.Xn(t400, ref S[7303]) + ((((Lib.Sin((J.N(J.Get(self, N.t, ref S[7304])) * 1.6d)) * tx_1162) / d_1164) * 6d) * J.N(dt_1150))));
_ = J.Set(J.Tmp(out Val t401, J.Get(l_1161, N.V, ref S[7306])), N.z, ref S[7309], (J.Zn(t401, ref S[7307]) + ((((Lib.Sin((J.N(J.Get(self, N.t, ref S[7308])) * 1.6d)) * tz_1163) / d_1164) * 6d) * J.N(dt_1150))));
}
_ = face_1155(J.Xn(J.Get(pl_1152, N.pos, ref S[7310]), ref S[7311]), J.Zn(J.Get(pl_1152, N.pos, ref S[7312]), ref S[7313]), 3d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7316]), 1d), N.rotation, ref S[7317]), N.x, ref S[7318], (-Math.PI));
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7322]), 0d), N.rotation, ref S[7323]), N.x, ref S[7324], (Lib.Sin((J.N(J.Get(self, N.t, ref S[7321])) * 3d)) * 0.3d));
_ = J.M(J.Get(self, N.legs, ref S[7325]), N.forEach, ref S[7326], J.F2((_386, g_1165, i_1166) => (Val)(J.Set(J.Get(g_1165, N.rotation, ref S[7329]), N.x, ref S[7330], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7328])) * 2d)), i_1166))) * 0.3d)))));
if ((J.Set(self, N.shotT, ref S[7334], (J.Gn(self, N.shotT, ref S[7333]) - J.N(dt_1150))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[7335], 2.4d);
_ = J.M(self, N.shoot, ref S[7336], J.M(J.M(v3b_31, N.set, ref S[7337], J.X(p_1153, ref S[7338]), (J.Yn(p_1153, ref S[7339]) + 3d), J.Z(p_1153, ref S[7340])), N.clone, ref S[7341]), J.M(J.M(J.Get(pl_1152, N.pos, ref S[7342]), N.clone, ref S[7343]), N.setY, ref S[7344], (J.Yn(J.Get(pl_1152, N.pos, ref S[7345]), ref S[7346]) + 0.8d)), 14d, 9071162d, 0.25d);
_ = J.Set(J.Get(J.At(J.Get(self, N.arms, ref S[7349]), 0d), N.rotation, ref S[7350]), N.x, ref S[7351], (-2d));
}
if ((J.Eq(J.Get(self, N.mode, ref S[7352]), (Val)("hang")) && (J.Gn(self, N.modeT, ref S[7354]) > 3.2d))) { Val j_1167 = J.M(self, N.pick, ref S[7355], true);
if ((J.N(j_1167) >= 0d)) { _ = J.Set(self, N.next, ref S[7356], j_1167);
_ = J.Set(self, N.mode, ref S[7357], "eye");
_ = J.Set(self, N.modeT, ref S[7358], 0d);
_ = J.Set(J.GetK(vs_1154, j_1167), N.mark, ref S[7359], true);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_1151, N.hintOnce, ref S[7360], "sway-guard-eye", "It eyes another vine, the one that flashes. Burn it before it lands!", 7d);
} else { _ = J.Set(self, N.modeT, ref S[7361], 0d);
}
}
if (J.Eq(J.Get(self, N.mode, ref S[7362]), (Val)("eye"))) { Val l2_1168 = J.GetK(vs_1154, J.Get(self, N.next, ref S[7363]));
if (J.T(l2_1168)) { _ = face_1155(J.Xn(J.Get(l2_1168, N.T, ref S[7364]), ref S[7365]), J.Zn(J.Get(l2_1168, N.T, ref S[7366]), ref S[7367]), 5d);
}
if ((J.Gn(self, N.modeT, ref S[7369]) > EYE_T_71)) { _ = J.Set(self, N.mode, ref S[7370], "leap");
_ = J.Set(self, N.modeT, ref S[7371], 0d);
_ = J.M(J.Get(self, N.Hs, ref S[7372]), N.copy, ref S[7373], J.Get(self, N.H, ref S[7374]));
_ = J.Set(self, N.vine, ref S[7375], (-1d));
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7376]), (Val)("leap"))) { double s_1169 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7377]) / LEAP_T_72));
Val l_1170 = J.GetK(vs_1154, J.Get(self, N.next, ref S[7378]));
_ = J.M(self, N.hold, ref S[7379], J.Get(self, N.next, ref S[7380]), J.Get(self, N.H, ref S[7381]));
Val at_1171 = J.M(v3_30, N.lerpVectors, ref S[7382], J.Get(self, N.Hs, ref S[7383]), J.Get(self, N.H, ref S[7384]), s_1169);
_ = J.Set(at_1171, N.y, ref S[7386], (J.Yn(at_1171, ref S[7385]) + (4d * Lib.Sin((Math.PI * s_1169)))));
_ = J.M(p_1153, N.set, ref S[7387], J.X(at_1171, ref S[7388]), (J.Yn(at_1171, ref S[7389]) - BELOW_74), J.Z(at_1171, ref S[7390]));
if (J.T(l_1170)) { _ = face_1155(J.Xn(J.Get(l_1170, N.T, ref S[7391]), ref S[7392]), J.Zn(J.Get(l_1170, N.T, ref S[7393]), ref S[7394]), 6d);
}
_ = J.M(J.Get(self, N.arms, ref S[7395]), N.forEach, ref S[7396], J.F1((_387, a_1172) => (Val)(J.Set(J.Get(a_1172, N.rotation, ref S[7398]), N.x, ref S[7399], (-2.6d)))));
_ = J.M(J.Get(self, N.legs, ref S[7400]), N.forEach, ref S[7401], J.F1((_388, g_1173) => (Val)(J.Set(J.Get(g_1173, N.rotation, ref S[7403]), N.x, ref S[7404], 0.6d))));
if ((s_1169 >= 1d)) { if (J.T(l_1170)) { _ = J.Set(l_1170, N.mark, ref S[7405], false);
}
if ((J.T(l_1170) && J.T(J.M(self, N.whole, ref S[7406], l_1170)))) { _ = J.Set(self, N.vine, ref S[7408], J.Get(self, N.next, ref S[7407]));
_ = J.Set(self, N.mode, ref S[7409], "hang");
_ = J.Set(self, N.modeT, ref S[7410], 0d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
} else { _ = J.Set(self, N.mode, ref S[7411], "fall");
_ = J.Set(self, N.vy, ref S[7412], 0d);
_ = M_audio.sfx_20((Val)("hurt"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(self, N.H, ref S[7413]), N.clone, ref S[7414]), J.O(L0, 30d, 16747066d, 5d, 0.6d, 0.45d));
_ = J.M(J.Get(G_1151, N.ui, ref S[7415]), N.banner, ref S[7416], "it grabbed a burning vine", "It falls!", "Hit it while it is down");
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7417]), (Val)("fall"))) { _ = J.Set(self, N.vy, ref S[7419], (J.N(J.Get(self, N.vy, ref S[7418])) - (30d * J.N(dt_1150))));
_ = J.Set(p_1153, N.y, ref S[7422], (J.Yn(p_1153, ref S[7420]) + (J.N(J.Get(self, N.vy, ref S[7421])) * J.N(dt_1150))));
double gy_1174 = M_world.groundAt_145(J.Xn(p_1153, ref S[7423]), J.Zn(p_1153, ref S[7424]), (J.Yn(p_1153, ref S[7425]) + 3d));
_ = J.M(J.Get(self, N.arms, ref S[7426]), N.forEach, ref S[7427], J.F1((_389, a_1175) => (Val)(J.Set(J.Get(a_1175, N.rotation, ref S[7429]), N.x, ref S[7430], (-2d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7434]), N.rotation, ref S[7435]), N.x, ref S[7436], Lib.Min(0.5d, J.Gn(self, N.modeT, ref S[7433])));
if ((J.Yn(p_1153, ref S[7438]) <= gy_1174)) { _ = J.Set(p_1153, N.y, ref S[7439], gy_1174);
_ = J.Set(self, N.mode, ref S[7440], "down");
_ = J.Set(self, N.modeT, ref S[7441], 0d);
_ = J.Set(self, N.took, ref S[7442], 0d);
_ = J.M(G_1151, N.shake, ref S[7443], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 200d);
_ = M_fx.burst_22(J.M(J.M(p_1153, N.clone, ref S[7444]), N.setY, ref S[7445], (J.Yn(p_1153, ref S[7446]) + 0.3d)), J.O(L29, 30d, 9075290d, 5d, 0.6d, 0.6d, true));
_ = J.M(G_1151, N.hintOnce, ref S[7447], "sway-guard-down", "It's winded! Hit it with everything you have, before it climbs back up.", 7d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7448]), (Val)("down"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[7452]), N.rotation, ref S[7453]), N.x, ref S[7454], (0.35d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[7451])) * 4d)) * 0.08d)));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7458]), N.rotation, ref S[7459]), N.z, ref S[7460], (Lib.Sin((J.N(J.Get(self, N.t, ref S[7457])) * 2.6d)) * 0.14d));
_ = J.M(J.Get(self, N.arms, ref S[7461]), N.forEach, ref S[7462], J.F2((_390, a_1176, i_1177) => (Val)(J.Set(J.Get(a_1176, N.rotation, ref S[7465]), N.x, ref S[7466], ((-0.4d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7464])) * 3d)), i_1177))) * 0.2d))))));
_ = J.M(self, N.touch, ref S[7467], 2.4d, 2.5d);
if ((J.Gn(self, N.modeT, ref S[7469]) > DOWN_T_70)) { _ = J.M(self, N.ringOut, ref S[7470], J.M(p_1153, N.clone, ref S[7471]), 10145914d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(self, N.climb, ref S[7472]);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7473]), (Val)("wait"))) { _ = J.M(self, N.touch, ref S[7474], 2.2d, 4.5d);
_ = face_1155(J.Xn(J.Get(pl_1152, N.pos, ref S[7475]), ref S[7476]), J.Zn(J.Get(pl_1152, N.pos, ref S[7477]), ref S[7478]), 2d);
if ((J.Gn(self, N.modeT, ref S[7480]) > 0.5d)) { _ = J.Set(self, N.modeT, ref S[7481], 0d);
_ = J.M(self, N.climb, ref S[7482]);
}
}




_ = J.M(self, N.pose, ref S[7483]);
return default(Val);
}
public static Val CanopyKing_75_pose(Val self) { Val o_1178 = J.Get(self, N.obj, ref S[7484]);
_ = J.M(J.Get(o_1178, N.position, ref S[7485]), N.copy, ref S[7486], J.Get(self, N.pos, ref S[7487]));
_ = J.Set(J.Get(o_1178, N.rotation, ref S[7490]), N.y, ref S[7491], J.Get(self, N.yaw, ref S[7489]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[7492]), N.scale, ref S[7493]), N.setScalar, ref S[7494], (J.T(J.Get(self, N.open, ref S[7495])) ? 4d : 0.01d));
return default(Val);
}
public static Val CanopyKing_75_fireAt(Val self, Val pos_1179, Val r_1180) { if (((!J.T(J.Get(self, N.awake, ref S[7496])) || J.Eq(J.Get(self, N.mode, ref S[7497]), (Val)("sleep"))) || (J.N(J.M(pos_1179, N.distanceTo, ref S[7500], J.M(self, N.hitSphere, ref S[7501]))) > J.N(J.Add((Val)(2.4d), r_1180))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[7502]))) { _ = J.M(self, N.hurt, ref S[7503], 1d, J.M(pos_1179, N.clone, ref S[7504]));
} else { _ = J.M(self, N.clang, ref S[7505], J.M(pos_1179, N.clone, ref S[7506]));
}
return (Val)(true);
}
public static Val CanopyKing_75_waterAt(Val self, Val pos_1181, Val r_1182) { return (J.T(out Val t415, (J.T(out Val t416, J.Get(self, N.awake, ref S[7507])) ? J.Get(self, N.open, ref S[7508]) : t416)) ? (Val)((J.N(J.M(pos_1181, N.distanceTo, ref S[7511], J.M(self, N.hitSphere, ref S[7512]))) < J.N(J.Add((Val)(2.4d), r_1182)))) : t415);
}
public static Val CanopyKing_75_gust(Val self, Val pl_1183, Val f_1184) { if ((!J.T(J.Get(self, N.awake, ref S[7513])) || !J.T(J.Get(self, N.open, ref S[7514])))) { return default(Val);
}
double dx_1185 = (J.Xn(J.Get(self, N.pos, ref S[7515]), ref S[7516]) - J.Xn(J.Get(pl_1183, N.pos, ref S[7517]), ref S[7518]));
double dz_1186 = (J.Zn(J.Get(self, N.pos, ref S[7519]), ref S[7520]) - J.Zn(J.Get(pl_1183, N.pos, ref S[7521]), ref S[7522]));
double d_1187 = Lib.Hypot(dx_1185, dz_1186);
if (((d_1187 < 9d) && ((((dx_1185 * J.Xn(f_1184, ref S[7525])) + (dz_1186 * J.Zn(f_1184, ref S[7526]))) / (J.T(out double t418, d_1187) ? t418 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[7527], 1d, J.M(J.M(self, N.hitSphere, ref S[7528]), N.clone, ref S[7529]));
}
return default(Val);
}
public static Val CanopyKing_75_pound(Val self, Val q_1188) { if ((J.T(J.Get(self, N.open, ref S[7530])) && (Lib.Hypot((J.Xn(q_1188, ref S[7537]) - J.Xn(J.Get(self, N.pos, ref S[7538]), ref S[7539])), (J.Zn(q_1188, ref S[7540]) - J.Zn(J.Get(self, N.pos, ref S[7541]), ref S[7542]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[7543], 2d, J.M(q_1188, N.clone, ref S[7544]));
}
return default(Val);
}
public static Val CanopyKing_75_solidHit(Val self, Val pos_1189) { return (J.T(out Val t419, (J.T(out Val t420, J.Get(self, N.awake, ref S[7545])) ? J.Get(self, N.open, ref S[7546]) : t420)) ? (Val)((J.N(J.M(pos_1189, N.distanceTo, ref S[7549], J.M(self, N.hitSphere, ref S[7550]))) < 2.2d)) : t419);
}
public static Val CanopyKing_75_targets(Val self, Val consider_1190, Val wantFire_1191, Val wantWater_1192) { if (((!J.T(J.Get(self, N.awake, ref S[7551])) || !J.T(J.Get(self, N.open, ref S[7552]))) || J.T(wantWater_1192))) { return default(Val);
}
Val k_1193 = J.Get(J.Get(J.Get(self, N.G, ref S[7553]), N.spells, ref S[7554]), N.kind, ref S[7555]);
if (((J.T(wantFire_1191) || J.Eq(k_1193, (Val)("ember"))) || J.Eq(k_1193, (Val)("gale")))) { _ = J.C(consider_1190, J.M(J.M(self, N.hitSphere, ref S[7556]), N.clone, ref S[7557]), 0.5d);
}
return default(Val);
}
public static Val Hornback_79_ctor(Val self, Val G_1194) { _ = Guardian_36_ctor(self, G_1194, "span", "the Hornback", "span", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[7558], "heart32");
_ = J.Set(self, N.intro, ref S[7559], "Keeper of the high crag");
_ = J.Set(self, N.hint, ref S[7560], "Blows glance off its horns. Raise a tower until its line runs down to the crag, and ride in fast.");
Val c_1195 = M_world.P_148((Val)("span"), J.Xn(J.Get(M_world.SP_110, N.crag, ref S[7561]), ref S[7562]), J.Zn(J.Get(M_world.SP_110, N.crag, ref S[7563]), ref S[7564]), 0d);
_ = J.Set(c_1195, N.y, ref S[7568], M_world.groundAt_145(J.Xn(c_1195, ref S[7565]), J.Zn(c_1195, ref S[7566]), (J.Yn(c_1195, ref S[7567]) + 30d)));
_ = J.Set(self, N.home, ref S[7569], c_1195);
_ = J.M(J.Get(self, N.pos, ref S[7570]), N.copy, ref S[7571], c_1195);
_ = J.Set(self, N.yaw, ref S[7572], 0d);
_ = J.Set(self, N.mode, ref S[7573], "sleep");
_ = J.Set(self, N.modeT, ref S[7574], 0d);
_ = J.Set(self, N.shotT, ref S[7575], 2d);
_ = J.Set(self, N.from, ref S[7576], (Val)new Three.Vector3());
_ = J.Set(self, N.to, ref S[7577], (Val)new Three.Vector3());
Val b_1196 = J.Set(self, N.body, ref S[7578], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7579]), N.add, ref S[7580], b_1196);
{ Val q_1197 = J.M(M_beasts.BEASTS_24, N.hornback, ref S[7581], b_1196, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.horns, ref S[7583], J.Get(q_1197, N.horns, ref S[7582]));
_ = J.Set(self, N.legs, ref S[7585], J.Get(q_1197, N.legs, ref S[7584]));
_ = J.Set(self, N.eyes, ref S[7587], J.Get(q_1197, N.eyes, ref S[7586]));
}
_ = J.Set(self, N.glow, ref S[7588], M_fx.glowSprite_24((Val)(16765066d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7591]), N.position, ref S[7592]), N.y, ref S[7593], 2.4d);
_ = J.M(J.Get(self, N.obj, ref S[7594]), N.add, ref S[7595], J.Get(self, N.glow, ref S[7596]));
_ = J.M(self, N.sleepPose, ref S[7597]);
return default(Val);
}
public static Val Hornback_79_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[7598], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[7599]), N.copy, ref S[7600], J.Get(self, N.home, ref S[7601]));
_ = J.Set(self, N.yaw, ref S[7602], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7603]), N.position, ref S[7604]), N.copy, ref S[7605], J.Get(self, N.pos, ref S[7606]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7607]), N.rotation, ref S[7608]), N.set, ref S[7609], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7612]), N.position, ref S[7613]), N.y, ref S[7614], (-0.9d));
_ = J.M(J.Get(self, N.legs, ref S[7615]), N.forEach, ref S[7616], J.F1((_400, g_1198) => (Val)(J.Set(J.Get(g_1198, N.rotation, ref S[7618]), N.x, ref S[7619], 1.4d))));
_ = J.Set(J.Get(self, N.obj, ref S[7622]), N.visible, ref S[7623], !J.T(J.Get(self, N.dead, ref S[7621])));
return default(Val);
}
public static Val Hornback_79_reset(Val self) { _ = Guardian_36_reset(self);
if (J.NN(out Val t425, J.Get(J.Get(self, N.G, ref S[7624]), N.span, ref S[7625]))) { _ = J.M(t425, N.sink, ref S[7626], J.Get(J.Get(J.Get(self, N.G, ref S[7627]), N.span, ref S[7628]), N.kingTowers, ref S[7629])); }
return default(Val);
}
public static Val Hornback_79_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[7630]), (Val)("down")));
}
public static Val Hornback_79_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[7631], J.X(J.Get(self, N.pos, ref S[7632]), ref S[7633]), (J.Yn(J.Get(self, N.pos, ref S[7634]), ref S[7635]) + (J.Eq(J.Get(self, N.mode, ref S[7636]), (Val)("down")) ? 1.4d : 2.6d)), J.Z(J.Get(self, N.pos, ref S[7637]), ref S[7638]));
}
public static Val Hornback_79_close(Val self) { if (J.Eq(J.Get(self, N.mode, ref S[7639]), (Val)("down"))) { _ = J.Set(self, N.modeT, ref S[7641], Lib.Min(J.Gn(self, N.modeT, ref S[7640]), (HB_DOWN_77 - 0.4d)));
}
return default(Val);
}
public static Val Hornback_79_wake(Val self) { _ = Guardian_36_wake(self);
_ = J.Set(self, N.mode, ref S[7642], "stand");
_ = J.Set(self, N.modeT, ref S[7643], 0d);
_ = J.Set(self, N.shotT, ref S[7644], 1.5d);
return default(Val);
}
public static Val Hornback_79_rammed(Val self, Val v_1199, Val l_1200) { if ((!J.T(J.Get(self, N.awake, ref S[7645])) || !J.Eq(J.Get(self, N.mode, ref S[7646]), (Val)("stand")))) { return (Val)(false);
}
Val G_1201 = J.Get(self, N.G, ref S[7647]);
Val e_1202 = J.Get(l_1200, N.B, ref S[7648]);
double d_1203 = Lib.Hypot((J.Xn(e_1202, ref S[7649]) - J.Xn(J.Get(self, N.pos, ref S[7650]), ref S[7651])), (J.Zn(e_1202, ref S[7652]) - J.Zn(J.Get(self, N.pos, ref S[7653]), ref S[7654])));
if ((d_1203 > 5d)) { return (Val)(false);
}
if ((J.N(v_1199) < RAM_V_76)) { _ = J.M(G_1201, N.hintOnce, ref S[7655], "span-guard-slow", "Too slow to shift it. Raise the tower higher so the line runs down faster.", 8d);
return (Val)(false);
}
double ax_1204 = (J.Xn(J.Get(self, N.pos, ref S[7656]), ref S[7657]) - J.Xn(J.Get(l_1200, N.A, ref S[7658]), ref S[7659]));
double az_1205 = (J.Zn(J.Get(self, N.pos, ref S[7660]), ref S[7661]) - J.Zn(J.Get(l_1200, N.A, ref S[7662]), ref S[7663]));
double al_1206 = (J.T(out double t426, Lib.Hypot(ax_1204, az_1205)) ? t426 : 1d);
_ = J.M(J.Get(self, N.from, ref S[7664]), N.copy, ref S[7665], J.Get(self, N.pos, ref S[7666]));
_ = J.M(J.Get(self, N.to, ref S[7667]), N.set, ref S[7668], (J.Xn(J.Get(self, N.pos, ref S[7669]), ref S[7670]) + ((ax_1204 / al_1206) * ((J.Gn(J.Get(M_world.SP_110, N.crag, ref S[7671]), N.r, ref S[7672]) * 1.6d) + 4.5d))), 0d, (J.Zn(J.Get(self, N.pos, ref S[7673]), ref S[7674]) + ((az_1205 / al_1206) * ((J.Gn(J.Get(M_world.SP_110, N.crag, ref S[7675]), N.r, ref S[7676]) * 1.6d) + 4.5d))));
_ = J.Set(J.Get(self, N.to, ref S[7684]), N.y, ref S[7685], M_world.groundAt_145(J.Xn(J.Get(self, N.to, ref S[7678]), ref S[7679]), J.Zn(J.Get(self, N.to, ref S[7680]), ref S[7681]), (J.Yn(J.Get(self, N.home, ref S[7682]), ref S[7683]) - 2d)));
_ = J.Set(self, N.mode, ref S[7686], "fall");
_ = J.Set(self, N.modeT, ref S[7687], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_1201, N.shake, ref S[7688], 0.6d);
_ = M_input.rumble_8(1d, 0.7d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[7689]), N.clone, ref S[7690]), N.setY, ref S[7691], (J.Yn(J.Get(self, N.pos, ref S[7692]), ref S[7693]) + 2.4d)), J.O(L0, 40d, 16769184d, 7d, 0.6d, 0.5d));
_ = J.M(J.Get(G_1201, N.ui, ref S[7694]), N.banner, ref S[7695], "rammed off its crag", "It falls!", "Hit it while it is down");
return (Val)(true);
}
public static Val Hornback_79_update(Val self, Val dt_1207) { Val p_1210 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[7696]))) { _ = J.Set(J.Get(self, N.obj, ref S[7698]), N.visible, ref S[7699], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[7700], dt_1207))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[7701]), N.position, ref S[7702]), N.copy, ref S[7703], J.Get(self, N.pos, ref S[7704]));
return default(Val);
}
Val G_1208 = J.Get(self, N.G, ref S[7705]);
Val pl_1209 = J.Get(G_1208, N.player, ref S[7706]);
p_1210 = J.Get(self, N.pos, ref S[7707]);
_ = J.Set(self, N.modeT, ref S[7709], J.Add(J.Get(self, N.modeT, ref S[7708]), dt_1207));
Val face_1211(double x_1212, double z_1213, double k_1214) { double want_1215 = Lib.Atan2((x_1212 - J.Xn(p_1210, ref S[7710])), (z_1213 - J.Zn(p_1210, ref S[7711])));
double d_1216 = (want_1215 - J.Gn(self, N.yaw, ref S[7712]));
_ = (d_1216 = Lib.Atan2(Lib.Sin(d_1216), Lib.Cos(d_1216)));
_ = J.Set(self, N.yaw, ref S[7714], (J.Gn(self, N.yaw, ref S[7713]) + Lib.Max(((-k_1214) * J.N(dt_1207)), Lib.Min((k_1214 * J.N(dt_1207)), d_1216))));
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7717]), N.position, ref S[7718]), N.y, ref S[7719], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7722]), N.rotation, ref S[7723]), N.x, ref S[7724], 0d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7727]), N.rotation, ref S[7728]), N.z, ref S[7729], 0d);
if (J.Eq(J.Get(self, N.mode, ref S[7730]), (Val)("stand"))) { _ = J.M(p_1210, N.copy, ref S[7731], J.Get(self, N.home, ref S[7732]));
_ = face_1211(J.Xn(J.Get(pl_1209, N.pos, ref S[7733]), ref S[7734]), J.Zn(J.Get(pl_1209, N.pos, ref S[7735]), ref S[7736]), 3d);
_ = J.M(J.Get(self, N.legs, ref S[7737]), N.forEach, ref S[7738], J.F2((_409, g_1217, i_1218) => (Val)(J.Set(J.Get(g_1217, N.rotation, ref S[7741]), N.x, ref S[7742], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7740])) * 2d)), i_1218))) * 0.1d)))));
if ((J.Set(self, N.shotT, ref S[7746], (J.Gn(self, N.shotT, ref S[7745]) - J.N(dt_1207))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[7747], 2.6d);
_ = J.M(self, N.shoot, ref S[7748], J.M(J.M(v3b_31, N.set, ref S[7749], J.X(p_1210, ref S[7750]), (J.Yn(p_1210, ref S[7751]) + 3.2d), J.Z(p_1210, ref S[7752])), N.clone, ref S[7753]), J.M(J.M(J.Get(pl_1209, N.pos, ref S[7754]), N.clone, ref S[7755]), N.setY, ref S[7756], (J.Yn(J.Get(pl_1209, N.pos, ref S[7757]), ref S[7758]) + 0.8d)), 15d, 10127984d, 0.25d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[7761]), N.rotation, ref S[7762]), N.x, ref S[7763], (-0.3d));
} else { _ = J.Set(J.Tmp(out Val t434, J.Get(J.Get(self, N.body, ref S[7764]), N.rotation, ref S[7765])), N.x, ref S[7767], (J.Xn(t434, ref S[7766]) * 0.9d));
}
if ((Math.Abs((J.Yn(J.Get(pl_1209, N.pos, ref S[7771]), ref S[7772]) - J.Yn(p_1210, ref S[7773]))) < 2.5d)) { _ = J.M(self, N.touch, ref S[7774], 2.6d, 3.5d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7775]), (Val)("fall"))) { double s_1219 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7776]) / 0.9d));
Val at_1220 = J.M(v3_30, N.lerpVectors, ref S[7777], J.Get(self, N.from, ref S[7778]), J.Get(self, N.to, ref S[7779]), s_1219);
_ = J.Set(at_1220, N.y, ref S[7781], (J.Yn(at_1220, ref S[7780]) + (3d * Lib.Sin((Math.PI * s_1219)))));
_ = J.M(p_1210, N.copy, ref S[7782], at_1220);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7785]), N.rotation, ref S[7786]), N.z, ref S[7787], (s_1219 * 1.1d));
_ = J.M(J.Get(self, N.legs, ref S[7788]), N.forEach, ref S[7789], J.F1((_410, g_1221) => (Val)(J.Set(J.Get(g_1221, N.rotation, ref S[7791]), N.x, ref S[7792], 0.8d))));
if ((s_1219 >= 1d)) { _ = J.Set(self, N.mode, ref S[7793], "down");
_ = J.Set(self, N.modeT, ref S[7794], 0d);
_ = J.Set(self, N.took, ref S[7795], 0d);
_ = J.M(G_1208, N.shake, ref S[7796], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 200d);
_ = M_fx.burst_22(J.M(J.M(p_1210, N.clone, ref S[7797]), N.setY, ref S[7798], (J.Yn(p_1210, ref S[7799]) + 0.3d)), J.O(L29, 30d, 9076848d, 5d, 0.6d, 0.6d, true));
_ = J.M(G_1208, N.hintOnce, ref S[7800], "span-guard-down", "It's winded! Hit it with everything you have, before it climbs back up.", 7d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7801]), (Val)("down"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[7805]), N.rotation, ref S[7806]), N.z, ref S[7807], (1.1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[7804])) * 5d)) * 0.06d)));
_ = J.M(J.Get(self, N.legs, ref S[7808]), N.forEach, ref S[7809], J.F2((_411, g_1222, i_1223) => (Val)(J.Set(J.Get(g_1222, N.rotation, ref S[7812]), N.x, ref S[7813], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[7811])) * 7d)), i_1223))) * 0.6d)))));
_ = J.M(self, N.touch, ref S[7814], 2.4d, 2.5d);
if ((J.Gn(self, N.modeT, ref S[7816]) > HB_DOWN_77)) { _ = J.Set(self, N.mode, ref S[7817], "climb");
_ = J.Set(self, N.modeT, ref S[7818], 0d);
_ = J.M(J.Get(self, N.from, ref S[7819]), N.copy, ref S[7820], p_1210);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
} else if (J.Eq(J.Get(self, N.mode, ref S[7821]), (Val)("climb"))) { double s_1224 = Lib.Min(1d, (J.Gn(self, N.modeT, ref S[7822]) / HB_CLIMB_78));
Val at_1225 = J.M(v3_30, N.lerpVectors, ref S[7823], J.Get(self, N.from, ref S[7824]), J.Get(self, N.home, ref S[7825]), s_1224);
_ = J.Set(at_1225, N.y, ref S[7827], (J.Yn(at_1225, ref S[7826]) + (5d * Lib.Sin((Math.PI * s_1224)))));
_ = J.M(p_1210, N.copy, ref S[7828], at_1225);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[7831]), N.rotation, ref S[7832]), N.z, ref S[7833], ((1d - s_1224) * 1.1d));
_ = J.M(J.Get(self, N.legs, ref S[7834]), N.forEach, ref S[7835], J.F1((_412, g_1226) => (Val)(J.Set(J.Get(g_1226, N.rotation, ref S[7837]), N.x, ref S[7838], (-0.6d)))));
if ((s_1224 >= 1d)) { _ = J.Set(self, N.mode, ref S[7839], "stand");
_ = J.Set(self, N.modeT, ref S[7840], 0d);
_ = J.Set(self, N.shotT, ref S[7841], 2d);
if (J.NN(out Val t441, J.Get(G_1208, N.span, ref S[7842]))) { _ = J.M(t441, N.sink, ref S[7843], J.Get(J.Get(G_1208, N.span, ref S[7844]), N.kingTowers, ref S[7845])); }
_ = J.M(self, N.ringOut, ref S[7846], J.M(J.Get(self, N.home, ref S[7847]), N.clone, ref S[7848]), 14207136d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_1208, N.shake, ref S[7849], 0.5d);
_ = J.M(G_1208, N.hintOnce, ref S[7850], "span-guard-stamp", "It stamps, and every tower round the field sinks back down.", 7d);
}
}



_ = J.M(self, N.pose, ref S[7851]);
return default(Val);
}
public static Val Hornback_79_pose(Val self) { Val o_1227 = J.Get(self, N.obj, ref S[7852]);
_ = J.M(J.Get(o_1227, N.position, ref S[7853]), N.copy, ref S[7854], J.Get(self, N.pos, ref S[7855]));
_ = J.Set(J.Get(o_1227, N.rotation, ref S[7858]), N.y, ref S[7859], J.Get(self, N.yaw, ref S[7857]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[7860]), N.scale, ref S[7861]), N.setScalar, ref S[7862], (J.T(J.Get(self, N.open, ref S[7863])) ? 4d : 0.01d));
return default(Val);
}
public static Val Hornback_79_fireAt(Val self, Val pos_1228, Val r_1229) { if (((!J.T(J.Get(self, N.awake, ref S[7864])) || J.Eq(J.Get(self, N.mode, ref S[7865]), (Val)("sleep"))) || (J.N(J.M(pos_1228, N.distanceTo, ref S[7868], J.M(self, N.hitSphere, ref S[7869]))) > J.N(J.Add((Val)(2.6d), r_1229))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[7870]))) { _ = J.M(self, N.hurt, ref S[7871], 1d, J.M(pos_1228, N.clone, ref S[7872]));
} else { _ = J.M(self, N.clang, ref S[7873], J.M(pos_1228, N.clone, ref S[7874]));
}
return (Val)(true);
}
public static Val Hornback_79_waterAt(Val self, Val pos_1230, Val r_1231) { return (J.T(out Val t443, (J.T(out Val t444, J.Get(self, N.awake, ref S[7875])) ? J.Get(self, N.open, ref S[7876]) : t444)) ? (Val)((J.N(J.M(pos_1230, N.distanceTo, ref S[7879], J.M(self, N.hitSphere, ref S[7880]))) < J.N(J.Add((Val)(2.6d), r_1231)))) : t443);
}
public static Val Hornback_79_gust(Val self, Val pl_1232, Val f_1233) { if ((!J.T(J.Get(self, N.awake, ref S[7881])) || !J.T(J.Get(self, N.open, ref S[7882])))) { return default(Val);
}
double dx_1234 = (J.Xn(J.Get(self, N.pos, ref S[7883]), ref S[7884]) - J.Xn(J.Get(pl_1232, N.pos, ref S[7885]), ref S[7886]));
double dz_1235 = (J.Zn(J.Get(self, N.pos, ref S[7887]), ref S[7888]) - J.Zn(J.Get(pl_1232, N.pos, ref S[7889]), ref S[7890]));
double d_1236 = Lib.Hypot(dx_1234, dz_1235);
if (((d_1236 < 9d) && ((((dx_1234 * J.Xn(f_1233, ref S[7893])) + (dz_1235 * J.Zn(f_1233, ref S[7894]))) / (J.T(out double t446, d_1236) ? t446 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[7895], 1d, J.M(J.M(self, N.hitSphere, ref S[7896]), N.clone, ref S[7897]));
}
return default(Val);
}
public static Val Hornback_79_pound(Val self, Val q_1237) { if ((J.T(J.Get(self, N.open, ref S[7898])) && (Lib.Hypot((J.Xn(q_1237, ref S[7905]) - J.Xn(J.Get(self, N.pos, ref S[7906]), ref S[7907])), (J.Zn(q_1237, ref S[7908]) - J.Zn(J.Get(self, N.pos, ref S[7909]), ref S[7910]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[7911], 2d, J.M(q_1237, N.clone, ref S[7912]));
}
return default(Val);
}
public static Val Hornback_79_solidHit(Val self, Val pos_1238) { return (J.T(out Val t447, (J.T(out Val t448, J.Get(self, N.awake, ref S[7913])) ? J.Get(self, N.open, ref S[7914]) : t448)) ? (Val)((J.N(J.M(pos_1238, N.distanceTo, ref S[7917], J.M(self, N.hitSphere, ref S[7918]))) < 2.4d)) : t447);
}
public static Val Hornback_79_targets(Val self, Val consider_1239, Val wantFire_1240, Val wantWater_1241) { if (((!J.T(J.Get(self, N.awake, ref S[7919])) || !J.T(J.Get(self, N.open, ref S[7920]))) || J.T(wantWater_1241))) { return default(Val);
}
Val k_1242 = J.Get(J.Get(J.Get(self, N.G, ref S[7921]), N.spells, ref S[7922]), N.kind, ref S[7923]);
if (((J.T(wantFire_1240) || J.Eq(k_1242, (Val)("ember"))) || J.Eq(k_1242, (Val)("gale")))) { _ = J.C(consider_1239, J.M(J.M(self, N.hitSphere, ref S[7924]), N.clone, ref S[7925]), 0.5d);
}
return default(Val);
}
public static Val Masquer_84_ctor(Val self, Val G_1243) { Val c_1244 = default(Val);
Val dark_1246 = default(Val);
Val b_1248 = default(Val);
_ = Guardian_36_ctor(self, G_1243, "mum", "the Masquer", "mum", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[7926], "heart33");
_ = J.Set(self, N.intro, ref S[7927], "Leader of the bronze troupe");
_ = J.Set(self, N.hint, ref S[7928], "Blows glance off its mask. It always stands across its ring from you. Light a bowl, and stand where it must step into the fire.");
c_1244 = M_world.P_148((Val)("mum"), J.Xn(J.Get(M_world.MF_100, N.guard, ref S[7929]), ref S[7930]), J.Zn(J.Get(M_world.MF_100, N.guard, ref S[7931]), ref S[7932]), 0d);
_ = J.Set(c_1244, N.y, ref S[7936], M_world.groundAt_145(J.Xn(c_1244, ref S[7933]), J.Zn(c_1244, ref S[7934]), (J.Yn(c_1244, ref S[7935]) + 20d)));
_ = J.Set(self, N.home, ref S[7937], c_1244);
_ = J.M(J.Get(self, N.pos, ref S[7938]), N.copy, ref S[7939], c_1244);
_ = J.Set(self, N.yaw, ref S[7940], 0d);
_ = J.Set(self, N.mode, ref S[7941], "sleep");
_ = J.Set(self, N.modeT, ref S[7942], 0d);
_ = J.Set(self, N.shotT, ref S[7943], 2d);
Val L_1245(double col_1250) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, col_1250, true)));
dark_1246 = L_1245(2760728d);
Val add_1247(Val par_1251, Val geo_1252, Val mat_1253, double x_1254, double y_1255, double z_1256) { Val m_1257 = (Val)new Three.Mesh(geo_1252, mat_1253);
_ = J.M(J.Get(m_1257, N.position, ref S[7944]), N.set, ref S[7945], x_1254, y_1255, z_1256);
_ = J.Set(m_1257, N.castShadow, ref S[7946], true);
_ = J.M(par_1251, N.add, ref S[7947], m_1257);
return m_1257;
}
b_1248 = J.Set(self, N.body, ref S[7948], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[7949]), N.add, ref S[7950], b_1248);
{ Val q_1258 = J.M(M_beasts.BEASTS_24, N.masquer, ref S[7951], b_1248, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.arms, ref S[7953], J.Get(q_1258, N.arms, ref S[7952]));
_ = J.Set(self, N.mask, ref S[7955], J.Get(q_1258, N.mask, ref S[7954]));
_ = J.Set(self, N.eyes, ref S[7957], J.Get(q_1258, N.eyes, ref S[7956]));
}
_ = J.Set(self, N.cracks, ref S[7963], J.M(J.A(0.4d, (-0.5d), 1.2d), N.map, ref S[7958], J.F1((_423, a_1259) => { Val k_1260 = add_1247(b_1248, (Val)new Three.BoxGeometry(0.06d, 0.9d, 0.06d), dark_1246, (Lib.Sin(J.N(a_1259)) * 0.3d), 4.72d, 1.2d);
_ = J.Set(J.Get(k_1260, N.rotation, ref S[7960]), N.z, ref S[7961], a_1259);
_ = J.Set(k_1260, N.visible, ref S[7962], false);
return k_1260;
})));
_ = J.Set(self, N.glow, ref S[7964], M_fx.glowSprite_24((Val)(16765040d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[7967]), N.position, ref S[7968]), N.y, ref S[7969], 4.4d);
_ = J.M(J.Get(self, N.obj, ref S[7970]), N.add, ref S[7971], J.Get(self, N.glow, ref S[7972]));
_ = J.Set(self, N.bowls, ref S[7989], J.M(J.A(0d, 1d, 2d, 3d), N.map, ref S[7973], J.F1((_424, k_1261) => { double a_1262 = ((J.N(k_1261) * Math.PI) / 2d);
Val q_1263 = (Val)new Three.Vector3((J.Xn(c_1244, ref S[7974]) + (Lib.Cos(a_1262) * MQ_BOWL_83)), 0d, (J.Zn(c_1244, ref S[7975]) + (Lib.Sin(a_1262) * MQ_BOWL_83)));
_ = J.Set(q_1263, N.y, ref S[7979], M_world.groundAt_145(J.Xn(q_1263, ref S[7976]), J.Zn(q_1263, ref S[7977]), (J.Yn(c_1244, ref S[7978]) + 4d)));
Val bw_1264 = J.New((Val)M_entities.Brazier_59, ("masq" + J.S(k_1261)), q_1263, J.Get(G_1243, N.scene, ref S[7980]));
_ = J.Set(J.Get(J.Get(bw_1264, N.obj, ref S[7983]), N.userData, ref S[7984]), N.level, ref S[7985], "mum");
_ = J.Set(bw_1264, N.isle, ref S[7986], "mum");
_ = J.M(J.Get(G_1243, N.allLamps, ref S[7987]), N.push, ref S[7988], bw_1264);
return bw_1264;
})));
Val stM_1249 = L_1245(10128504d);
{ double k_1265 = 0d;
for (; (k_1265 < 28d); k_1265++) { { double a_1266 = ((k_1265 / 28d) * 6.283d);
Val st_1267 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(0.45d, 0d), stM_1249);
_ = J.M(J.Get(st_1267, N.position, ref S[7990]), N.set, ref S[7991], (J.Xn(c_1244, ref S[7992]) + (Lib.Cos(a_1266) * 14.5d)), (M_world.groundAt_145((J.Xn(c_1244, ref S[7993]) + (Lib.Cos(a_1266) * 14.5d)), (J.Zn(c_1244, ref S[7994]) + (Lib.Sin(a_1266) * 14.5d)), (J.Yn(c_1244, ref S[7995]) + 4d)) + 0.2d), (J.Zn(c_1244, ref S[7996]) + (Lib.Sin(a_1266) * 14.5d)));
_ = J.Set(J.Get(st_1267, N.scale, ref S[7998]), N.y, ref S[7999], 0.6d);
_ = lvl_35(st_1267, (Val)("mum"));
_ = J.M(J.Get(G_1243, N.scene, ref S[8000]), N.add, ref S[8001], st_1267);
} } }
_ = J.M(self, N.sleepPose, ref S[8002]);
return default(Val);
}
public static Val Masquer_84_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[8003], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[8004]), N.copy, ref S[8005], J.Get(self, N.home, ref S[8006]));
_ = J.Set(self, N.yaw, ref S[8007], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[8008]), N.position, ref S[8009]), N.copy, ref S[8010], J.Get(self, N.pos, ref S[8011]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[8012]), N.rotation, ref S[8013]), N.set, ref S[8014], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8017]), N.position, ref S[8018]), N.y, ref S[8019], 0d);
_ = J.M(J.Get(self, N.cracks, ref S[8020]), N.forEach, ref S[8021], J.F1((_426, k_1268) => J.Set(k_1268, N.visible, ref S[8022], false)));
_ = J.M(J.Get(self, N.eyes, ref S[8023]), N.forEach, ref S[8024], J.F1((_427, e_1269) => J.Set(e_1269, N.visible, ref S[8025], false)));
_ = J.Set(J.Get(self, N.obj, ref S[8028]), N.visible, ref S[8029], !J.T(J.Get(self, N.dead, ref S[8027])));
return default(Val);
}
public static Val Masquer_84_reset(Val self) { _ = Guardian_36_reset(self);
{ Arr t455 = J.It(J.Get(self, N.bowls, ref S[8030])); for (int it455 = 0; it455 < t455.n; it455++) { Val b_1270 = t455.a[it455];
{ _ = J.M(b_1270, N.snuff, ref S[8031]);
} } }
return default(Val);
}
public static Val Masquer_84_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[8032]), (Val)("open")));
}
public static Val Masquer_84_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[8033], J.X(J.Get(self, N.pos, ref S[8034]), ref S[8035]), (J.Yn(J.Get(self, N.pos, ref S[8036]), ref S[8037]) + 3.2d), J.Z(J.Get(self, N.pos, ref S[8038]), ref S[8039]));
}
public static Val Masquer_84_close(Val self) { if (J.T(J.Get(self, N.open, ref S[8040]))) { _ = J.Set(self, N.modeT, ref S[8042], Lib.Max(J.Gn(self, N.modeT, ref S[8041]), (MQ_OPEN_82 - 0.4d)));
}
return default(Val);
}
public static Val Masquer_84_wake(Val self) { _ = Guardian_36_wake(self);
_ = J.Set(self, N.mode, ref S[8043], "walk");
_ = J.Set(self, N.modeT, ref S[8044], 0d);
_ = J.Set(self, N.shotT, ref S[8045], 1.5d);
_ = J.M(J.Get(self, N.eyes, ref S[8046]), N.forEach, ref S[8047], J.F1((_433, e_1271) => J.Set(e_1271, N.visible, ref S[8048], true)));
return default(Val);
}
public static Val Masquer_84_across(Val self) { Val p_1272 = J.Get(J.Get(J.Get(self, N.G, ref S[8049]), N.player, ref S[8050]), N.pos, ref S[8051]);
Val c_1273 = J.Get(self, N.home, ref S[8052]);
double x_1274 = (J.Xn(c_1273, ref S[8053]) - (J.Xn(p_1272, ref S[8054]) - J.Xn(c_1273, ref S[8055])));
double z_1275 = (J.Zn(c_1273, ref S[8056]) - (J.Zn(p_1272, ref S[8057]) - J.Zn(c_1273, ref S[8058])));
double d_1276 = Lib.Hypot((x_1274 - J.Xn(c_1273, ref S[8059])), (z_1275 - J.Zn(c_1273, ref S[8060])));
if ((d_1276 > MQ_R_80)) { _ = (x_1274 = (J.Xn(c_1273, ref S[8061]) + (((x_1274 - J.Xn(c_1273, ref S[8062])) / d_1276) * MQ_R_80)));
_ = (z_1275 = (J.Zn(c_1273, ref S[8063]) + (((z_1275 - J.Zn(c_1273, ref S[8064])) / d_1276) * MQ_R_80)));
}
return J.A(x_1274, z_1275);
}
public static Val Masquer_84_update(Val self, Val dt_1277) { { Arr t456 = J.It(J.Get(self, N.bowls, ref S[8065])); for (int it456 = 0; it456 < t456.n; it456++) { Val b_1283 = t456.a[it456];
{ if (J.NN(out Val t457, J.Get(b_1283, N.update, ref S[8066]))) { _ = J.CS(t457, b_1283, dt_1277, J.Get(self, N.G, ref S[8067])); }
} } }
if (J.T(J.Get(self, N.dead, ref S[8068]))) { _ = J.Set(J.Get(self, N.obj, ref S[8070]), N.visible, ref S[8071], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[8072], dt_1277))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[8073]), N.position, ref S[8074]), N.copy, ref S[8075], J.Get(self, N.pos, ref S[8076]));
return default(Val);
}
Val G_1278 = J.Get(self, N.G, ref S[8077]);
Val pl_1279 = J.Get(G_1278, N.player, ref S[8078]);
Val p_1280 = J.Get(self, N.pos, ref S[8079]);
_ = J.Set(self, N.modeT, ref S[8081], J.Add(J.Get(self, N.modeT, ref S[8080]), dt_1277));
double want_1281 = Lib.Atan2((J.Xn(J.Get(pl_1279, N.pos, ref S[8082]), ref S[8083]) - J.Xn(p_1280, ref S[8084])), (J.Zn(J.Get(pl_1279, N.pos, ref S[8085]), ref S[8086]) - J.Zn(p_1280, ref S[8087])));
double d_1282 = (want_1281 - J.Gn(self, N.yaw, ref S[8088]));
_ = (d_1282 = Lib.Atan2(Lib.Sin(d_1282), Lib.Cos(d_1282)));
_ = J.Set(self, N.yaw, ref S[8090], (J.Gn(self, N.yaw, ref S[8089]) + Lib.Max(((-4d) * J.N(dt_1277)), Lib.Min((4d * J.N(dt_1277)), d_1282))));
if (J.Eq(J.Get(self, N.mode, ref S[8091]), (Val)("walk"))) { double st_1289 = default(double);
Val t459 = J.M(self, N.across, ref S[8092]);
Val x_1284 = J.At(t459, 0d);
Val z_1285 = J.At(t459, 1d);
double dx_1286 = (J.N(x_1284) - J.Xn(p_1280, ref S[8093]));
double dz_1287 = (J.N(z_1285) - J.Zn(p_1280, ref S[8094]));
double dl_1288 = Lib.Hypot(dx_1286, dz_1287);
st_1289 = Lib.Min(dl_1288, (MQ_V_81 * J.N(dt_1277)));
if ((dl_1288 > 0.001d)) { _ = J.Set(p_1280, N.x, ref S[8096], (J.Xn(p_1280, ref S[8095]) + ((dx_1286 / dl_1288) * st_1289)));
_ = J.Set(p_1280, N.z, ref S[8098], (J.Zn(p_1280, ref S[8097]) + ((dz_1287 / dl_1288) * st_1289)));
}
_ = J.Set(p_1280, N.y, ref S[8102], M_world.groundAt_145(J.Xn(p_1280, ref S[8099]), J.Zn(p_1280, ref S[8100]), (J.Yn(p_1280, ref S[8101]) + 2d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8106]), N.position, ref S[8107]), N.y, ref S[8108], ((st_1289 > 0.01d) ? (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[8105])) * 7d))) * 0.2d) : 0d));
_ = J.M(J.Get(self, N.arms, ref S[8109]), N.forEach, ref S[8110], J.F2((_436, a_1290, i_1291) => (Val)(J.Set(J.Get(a_1290, N.rotation, ref S[8113]), N.x, ref S[8114], ((Lib.Sin(((J.N(J.Get(self, N.t, ref S[8112])) * 7d) + (J.N(i_1291) * Math.PI))) * 0.4d) * Lib.Min(1d, (st_1289 / ((MQ_V_81 * J.N(dt_1277)) + 0.000001d))))))));
if ((J.Set(self, N.shotT, ref S[8118], (J.Gn(self, N.shotT, ref S[8117]) - J.N(dt_1277))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[8119], 2.8d);
_ = J.M(self, N.shoot, ref S[8120], J.M(J.M(v3b_31, N.set, ref S[8121], J.X(p_1280, ref S[8122]), (J.Yn(p_1280, ref S[8123]) + 4.6d), J.Z(p_1280, ref S[8124])), N.clone, ref S[8125]), J.M(J.M(J.Get(pl_1279, N.pos, ref S[8126]), N.clone, ref S[8127]), N.setY, ref S[8128], (J.Yn(J.Get(pl_1279, N.pos, ref S[8129]), ref S[8130]) + 0.8d)), 14d, 15253600d, 0.2d);
}
_ = J.M(self, N.touch, ref S[8131], 2.4d, 6d);
{ Arr t462 = J.It(J.Get(self, N.bowls, ref S[8132])); for (int it462 = 0; it462 < t462.n; it462++) { Val b_1292 = t462.a[it462];
{ if ((J.T(J.Get(b_1292, N.lit, ref S[8133])) && (Lib.Hypot((J.Xn(J.Get(b_1292, N.pos, ref S[8140]), ref S[8141]) - J.Xn(p_1280, ref S[8142])), (J.Zn(J.Get(b_1292, N.pos, ref S[8143]), ref S[8144]) - J.Zn(p_1280, ref S[8145]))) < 2d))) { _ = J.M(b_1292, N.snuff, ref S[8146]);
_ = J.Set(self, N.mode, ref S[8147], "open");
_ = J.Set(self, N.modeT, ref S[8148], 0d);
_ = J.Set(self, N.took, ref S[8149], 0d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = J.M(G_1278, N.shake, ref S[8150], 0.5d);
_ = M_input.rumble_8(0.9d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(p_1280, N.clone, ref S[8151]), N.setY, ref S[8152], (J.Yn(p_1280, ref S[8153]) + 3d)), J.O(L1, 50d, 16751168d, 8d, 0.9d, 0.6d, 3d));
_ = J.M(J.Get(G_1278, N.ui, ref S[8154]), N.banner, ref S[8155], "it stepped in the fire", "Its mask cracks!", "Hit it now");
_ = J.M(G_1278, N.hintOnce, ref S[8156], "mum-guard-open", "Its mask is cracked: anything hurts it now, a ground pound beside it twice.", 7d);
break;
}
} } }
} else if (J.Eq(J.Get(self, N.mode, ref S[8157]), (Val)("open"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8160]), N.position, ref S[8161]), N.y, ref S[8162], 0d);
_ = J.M(J.Get(self, N.arms, ref S[8163]), N.forEach, ref S[8164], J.F2((_437, a_1293, i_1294) => (Val)(J.Set(J.Get(a_1293, N.rotation, ref S[8167]), N.x, ref S[8168], ((-1.2d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[8166])) * 9d)), i_1294))) * 0.2d))))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8172]), N.rotation, ref S[8173]), N.z, ref S[8174], (Lib.Sin((J.N(J.Get(self, N.t, ref S[8171])) * 3d)) * 0.08d));
if ((Lib.Random() < (J.N(dt_1277) * 10d))) { _ = M_fx.spawn_19(J.M(J.M(p_1280, N.clone, ref S[8175]), N.setY, ref S[8176], (J.Yn(p_1280, ref S[8177]) + 1d)), J.O(L5, ((Lib.Random() - 0.5d) * 2d), 3d, ((Lib.Random() - 0.5d) * 2d)), J.O(L6, 16747072d, 0.7d, 0.5d));
}
if ((J.Gn(self, N.modeT, ref S[8179]) > MQ_OPEN_82)) { _ = J.Set(self, N.mode, ref S[8180], "walk");
_ = J.Set(self, N.modeT, ref S[8181], 0d);
_ = J.Set(self, N.shotT, ref S[8182], 1.2d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8185]), N.rotation, ref S[8186]), N.z, ref S[8187], 0d);
_ = J.M(self, N.ringOut, ref S[8188], J.M(p_1280, N.clone, ref S[8189]), 15253600d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
}
}

_ = J.M(self, N.pose, ref S[8190]);
return default(Val);
}
public static Val Masquer_84_pose(Val self) { Val o_1295 = J.Get(self, N.obj, ref S[8191]);
_ = J.M(J.Get(o_1295, N.position, ref S[8192]), N.copy, ref S[8193], J.Get(self, N.pos, ref S[8194]));
_ = J.Set(J.Get(o_1295, N.rotation, ref S[8197]), N.y, ref S[8198], J.Get(self, N.yaw, ref S[8196]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[8199]), N.scale, ref S[8200]), N.setScalar, ref S[8201], (J.T(J.Get(self, N.open, ref S[8202])) ? 5d : 0.01d));
_ = J.M(J.Get(self, N.cracks, ref S[8203]), N.forEach, ref S[8204], J.F1((_439, k_1296) => J.Set(k_1296, N.visible, ref S[8206], J.Get(self, N.open, ref S[8205]))));
return default(Val);
}
public static Val Masquer_84_fireAt(Val self, Val pos_1297, Val r_1298) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[8207]), N.level, ref S[8208]), (Val)("mum")) || J.T(J.Get(self, N.dead, ref S[8209])))) { return (Val)(false);
}
{ Arr t468 = J.It(J.Get(self, N.bowls, ref S[8210])); for (int it468 = 0; it468 < t468.n; it468++) { Val b_1299 = t468.a[it468];
{ if ((!J.T(J.Get(b_1299, N.lit, ref S[8211])) && (J.N(J.M(pos_1297, N.distanceTo, ref S[8214], J.Get(b_1299, N.top, ref S[8215]))) < J.N(J.Add((Val)(1.6d), r_1298))))) { _ = J.M(b_1299, N.light, ref S[8216], J.Get(self, N.G, ref S[8217]), true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.M(J.Get(b_1299, N.top, ref S[8218]), N.clone, ref S[8219]), J.O(L1, 30d, 16752720d, 6d, 0.8d, 0.5d, 2d));
if (!J.T(J.Get(self, N.awake, ref S[8220]))) { return (Val)(true);
}
_ = J.M(J.Get(self, N.G, ref S[8221]), N.hintOnce, ref S[8222], "mum-guard-bowl", "A lit bowl. It always stands across the ring from you: go to the bowl opposite this one.", 8d);
return (Val)(true);
}
} } }
if ((!J.T(J.Get(self, N.awake, ref S[8223])) || (J.N(J.M(pos_1297, N.distanceTo, ref S[8226], J.M(self, N.hitSphere, ref S[8227]))) > J.N(J.Add((Val)(2.8d), r_1298))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[8228]))) { _ = J.M(self, N.hurt, ref S[8229], 1d, J.M(pos_1297, N.clone, ref S[8230]));
} else { _ = J.M(self, N.clang, ref S[8231], J.M(pos_1297, N.clone, ref S[8232]));
}
return (Val)(true);
}
public static Val Masquer_84_waterAt(Val self, Val pos_1300, Val r_1301) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[8233]), N.level, ref S[8234]), (Val)("mum")) || J.T(J.Get(self, N.dead, ref S[8235])))) { return (Val)(false);
}
{ Arr t469 = J.It(J.Get(self, N.bowls, ref S[8236])); for (int it469 = 0; it469 < t469.n; it469++) { Val b_1302 = t469.a[it469];
{ if ((J.T(J.Get(b_1302, N.lit, ref S[8237])) && (J.N(J.M(pos_1300, N.distanceTo, ref S[8240], J.Get(b_1302, N.top, ref S[8241]))) < J.N(J.Add((Val)(1.8d), r_1301))))) { _ = J.M(b_1302, N.snuff, ref S[8242]);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
return (Val)(true);
}
} } }
return (J.T(out Val t470, (J.T(out Val t471, J.Get(self, N.awake, ref S[8243])) ? J.Get(self, N.open, ref S[8244]) : t471)) ? (Val)((J.N(J.M(pos_1300, N.distanceTo, ref S[8247], J.M(self, N.hitSphere, ref S[8248]))) < J.N(J.Add((Val)(2.8d), r_1301)))) : t470);
}
public static Val Masquer_84_gust(Val self, Val pl_1303, Val f_1304) { if ((!J.T(J.Get(self, N.awake, ref S[8249])) || !J.T(J.Get(self, N.open, ref S[8250])))) { return default(Val);
}
double dx_1305 = (J.Xn(J.Get(self, N.pos, ref S[8251]), ref S[8252]) - J.Xn(J.Get(pl_1303, N.pos, ref S[8253]), ref S[8254]));
double dz_1306 = (J.Zn(J.Get(self, N.pos, ref S[8255]), ref S[8256]) - J.Zn(J.Get(pl_1303, N.pos, ref S[8257]), ref S[8258]));
double d_1307 = Lib.Hypot(dx_1305, dz_1306);
if (((d_1307 < 9d) && ((((dx_1305 * J.Xn(f_1304, ref S[8261])) + (dz_1306 * J.Zn(f_1304, ref S[8262]))) / (J.T(out double t473, d_1307) ? t473 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[8263], 1d, J.M(J.M(self, N.hitSphere, ref S[8264]), N.clone, ref S[8265]));
}
return default(Val);
}
public static Val Masquer_84_pound(Val self, Val q_1308) { if ((J.T(J.Get(self, N.open, ref S[8266])) && (Lib.Hypot((J.Xn(q_1308, ref S[8273]) - J.Xn(J.Get(self, N.pos, ref S[8274]), ref S[8275])), (J.Zn(q_1308, ref S[8276]) - J.Zn(J.Get(self, N.pos, ref S[8277]), ref S[8278]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[8279], 2d, J.M(q_1308, N.clone, ref S[8280]));
}
return default(Val);
}
public static Val Masquer_84_solidHit(Val self, Val pos_1309) { return (J.T(out Val t474, J.Get(self, N.awake, ref S[8281])) ? (Val)((J.N(J.M(pos_1309, N.distanceTo, ref S[8284], J.M(self, N.hitSphere, ref S[8285]))) < 2.6d)) : t474);
}
public static Val Masquer_84_targets(Val self, Val consider_1310, Val wantFire_1311, Val wantWater_1312) { if ((!J.T(J.Get(self, N.awake, ref S[8286])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[8287]), N.level, ref S[8288]), (Val)("mum")))) { return default(Val);
}
Val k_1313 = J.Get(J.Get(J.Get(self, N.G, ref S[8289]), N.spells, ref S[8290]), N.kind, ref S[8291]);
Val p_1314 = J.Get(J.Get(J.Get(self, N.G, ref S[8292]), N.player, ref S[8293]), N.pos, ref S[8294]);
if ((J.T(wantFire_1311) || J.Eq(k_1313, (Val)("ember")))) { { Arr t475 = J.It(J.Get(self, N.bowls, ref S[8295])); for (int it475 = 0; it475 < t475.n; it475++) { Val b_1315 = t475.a[it475];
{ if ((!J.T(J.Get(b_1315, N.lit, ref S[8296])) && (Lib.Hypot((J.Xn(J.Get(b_1315, N.top, ref S[8303]), ref S[8304]) - J.Xn(p_1314, ref S[8305])), (J.Zn(J.Get(b_1315, N.top, ref S[8306]), ref S[8307]) - J.Zn(p_1314, ref S[8308]))) < 24d))) { _ = J.C(consider_1310, J.M(J.Get(b_1315, N.top, ref S[8309]), N.clone, ref S[8310]), 0.45d);
}
} } }
}
if (((J.T(J.Get(self, N.open, ref S[8311])) && !J.T(wantWater_1312)) && ((J.T(wantFire_1311) || J.Eq(k_1313, (Val)("ember"))) || J.Eq(k_1313, (Val)("gale"))))) { _ = J.C(consider_1310, J.M(J.M(self, N.hitSphere, ref S[8312]), N.clone, ref S[8313]), 0.6d);
}
return default(Val);
}
public static Val Tusker_88_ctor(Val self, Val G_1316) { _ = Guardian_36_ctor(self, G_1316, "gliss", "the Floe Tusker", "gliss", 9d, 3d);
_ = J.Set(self, N.heartKey, ref S[8314], "heart34");
_ = J.Set(self, N.intro, ref S[8315], "Old bull of the frozen mere");
_ = J.Set(self, N.hint, ref S[8316], "Blows glance off its hide. Ember melts the cracked ice into holes: stand where its charge must cross one.");
Val c_1317 = (Val)new Three.Vector3((J.Xn(M_world.GLISS_54, ref S[8317]) + J.Xn(J.Get(M_world.GL_104, N.guard, ref S[8318]), ref S[8319])), 0d, (J.Zn(M_world.GLISS_54, ref S[8320]) + J.Zn(J.Get(M_world.GL_104, N.guard, ref S[8321]), ref S[8322])));
_ = J.Set(c_1317, N.y, ref S[8326], M_world.groundAt_145(J.Xn(c_1317, ref S[8323]), J.Zn(c_1317, ref S[8324]), (J.Yn(M_world.GLISS_54, ref S[8325]) + 10d)));
_ = J.Set(self, N.home, ref S[8327], c_1317);
_ = J.M(J.Get(self, N.pos, ref S[8328]), N.copy, ref S[8329], c_1317);
_ = J.Set(self, N.yaw, ref S[8330], 0d);
_ = J.Set(self, N.mode, ref S[8331], "sleep");
_ = J.Set(self, N.modeT, ref S[8332], 0d);
_ = J.Set(self, N.shotT, ref S[8333], 2d);
_ = J.Set(self, N.dir, ref S[8334], (Val)new Three.Vector3());
Val b_1318 = J.Set(self, N.body, ref S[8335], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[8336]), N.add, ref S[8337], b_1318);
{ Val q_1319 = J.M(M_beasts.BEASTS_24, N.tusker, ref S[8338], b_1318, M_beasts.skin_7(default(Val)));
_ = J.Set(self, N.tusks, ref S[8340], J.Get(q_1319, N.tusks, ref S[8339]));
_ = J.Set(self, N.eyes, ref S[8342], J.Get(q_1319, N.eyes, ref S[8341]));
}
_ = J.Set(self, N.glow, ref S[8343], M_fx.glowSprite_24((Val)(12577023d), 0.01d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[8346]), N.position, ref S[8347]), N.y, ref S[8348], 2.2d);
_ = J.M(J.Get(self, N.obj, ref S[8349]), N.add, ref S[8350], J.Get(self, N.glow, ref S[8351]));
_ = J.M(self, N.sleepPose, ref S[8352]);
return default(Val);
}
public static Val Tusker_88_rink(Val self) { return (J.NN(out Val t477, J.Get(J.Get(self, N.G, ref S[8353]), N.gliss, ref S[8354])) ? J.Get(J.Get(t477, N.rinks, ref S[8355]), N.arena, ref S[8356]) : default(Val));
}
public static Val Tusker_88_sleepPose(Val self) { _ = J.Set(self, N.mode, ref S[8357], "sleep");
_ = J.M(J.Get(self, N.pos, ref S[8358]), N.copy, ref S[8359], J.Get(self, N.home, ref S[8360]));
_ = J.Set(self, N.yaw, ref S[8361], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[8362]), N.position, ref S[8363]), N.copy, ref S[8364], J.Get(self, N.pos, ref S[8365]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[8366]), N.rotation, ref S[8367]), N.set, ref S[8368], 0d, 0d, 0d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8371]), N.position, ref S[8372]), N.y, ref S[8373], 0d);
_ = J.M(J.Get(self, N.eyes, ref S[8374]), N.forEach, ref S[8375], J.F1((_449, e_1320) => J.Set(e_1320, N.visible, ref S[8376], false)));
_ = J.Set(J.Get(self, N.obj, ref S[8379]), N.visible, ref S[8380], !J.T(J.Get(self, N.dead, ref S[8378])));
return default(Val);
}
public static Val Tusker_88_get_open(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[8381]), (Val)("founder")));
}
public static Val Tusker_88_hitSphere(Val self) { return J.M(v3b_31, N.set, ref S[8382], J.X(J.Get(self, N.pos, ref S[8383]), ref S[8384]), (J.Yn(J.Get(self, N.pos, ref S[8385]), ref S[8386]) + (J.T(J.Get(self, N.open, ref S[8387])) ? 0.9d : 2d)), J.Z(J.Get(self, N.pos, ref S[8388]), ref S[8389]));
}
public static Val Tusker_88_close(Val self) { if (J.T(J.Get(self, N.open, ref S[8390]))) { _ = J.Set(self, N.modeT, ref S[8392], Lib.Max(J.Gn(self, N.modeT, ref S[8391]), (FOUND_T_87 - 0.4d)));
}
return default(Val);
}
public static Val Tusker_88_wake(Val self) { _ = Guardian_36_wake(self);
_ = J.Set(self, N.mode, ref S[8393], "eye");
_ = J.Set(self, N.modeT, ref S[8394], 0d);
_ = J.Set(self, N.shotT, ref S[8395], 1.8d);
_ = J.M(J.Get(self, N.eyes, ref S[8396]), N.forEach, ref S[8397], J.F1((_454, e_1321) => J.Set(e_1321, N.visible, ref S[8398], true)));
return default(Val);
}
public static Val Tusker_88_free(Val self, Val x_1322, Val z_1323) { Val R_1324 = J.M(self, N.rink, ref S[8399]);
double m_1325 = 2d;
if (((((!J.T(R_1324) || (J.N(x_1322) < (J.Gn(R_1324, N.x0, ref S[8401]) + m_1325))) || (J.N(z_1323) < (J.Gn(R_1324, N.z0, ref S[8403]) + m_1325))) || (J.N(x_1322) > ((J.Gn(R_1324, N.x0, ref S[8406]) + (J.N(J.Get(R_1324, N.cols, ref S[8407])) * 3d)) - m_1325))) || (J.N(z_1323) > ((J.Gn(R_1324, N.z0, ref S[8410]) + (J.Gn(R_1324, N.nr, ref S[8411]) * 3d)) - m_1325)))) { return (Val)(false);
}
Val Gl_1326 = J.Get(J.Get(self, N.G, ref S[8412]), N.gliss, ref S[8413]);
double i_1327 = Math.Floor(((J.N(x_1322) - J.Gn(R_1324, N.x0, ref S[8414])) / 3d));
double j_1328 = Math.Floor(((J.N(z_1323) - J.Gn(R_1324, N.z0, ref S[8415])) / 3d));
{ double b_1329 = (-1d);
for (; (b_1329 <= 1d); b_1329++) { { { double a_1330 = (-1d);
for (; (a_1330 <= 1d); a_1330++) { { if (!J.Eq(J.M(Gl_1326, N.kind, ref S[8416], R_1324, (i_1327 + a_1330), (j_1328 + b_1329)), (Val)("#"))) { continue;
}
Val q_1331 = J.M(Gl_1326, N.cellPos, ref S[8417], R_1324, (i_1327 + a_1330), (j_1328 + b_1329));
if ((Lib.Hypot((J.Xn(q_1331, ref S[8420]) - J.N(x_1322)), (J.Zn(q_1331, ref S[8421]) - J.N(z_1323))) < 3.2d)) { return (Val)(false);
}
} } }
} } }
{ Arr t480 = J.It(J.Get(Gl_1326, N.studs, ref S[8422])); for (int it480 = 0; it480 < t480.n; it480++) { Val u_1332 = t480.a[it480];
{ if (((J.N(J.Get(u_1332, N.h, ref S[8424])) > 0.3d) && (Lib.Hypot((J.Xn(u_1332, ref S[8427]) - J.N(x_1322)), (J.Zn(u_1332, ref S[8428]) - J.N(z_1323))) < 3d))) { return (Val)(false);
}
} } }
{ Arr t481 = J.It(J.Get(J.Get(J.Get(self, N.G, ref S[8429]), N.spells, ref S[8430]), N.pillars, ref S[8431])); for (int it481 = 0; it481 < t481.n; it481++) { Val q_1333 = t481.a[it481];
{ if (((J.Gn(q_1333, N.life, ref S[8433]) > 0d) && (Lib.Hypot((J.Xn(q_1333, ref S[8437]) - J.N(x_1322)), (J.Zn(q_1333, ref S[8438]) - J.N(z_1323))) < (J.Gn(q_1333, N.r, ref S[8439]) + 1.8d)))) { return (Val)(false);
}
} } }
return (Val)(true);
}
public static Val Tusker_88_update(Val self, Val dt_1334) { if (J.T(J.Get(self, N.dead, ref S[8440]))) { _ = J.Set(J.Get(self, N.obj, ref S[8442]), N.visible, ref S[8443], false);
return default(Val);
}
if (!J.T(J.M(self, N.tick, ref S[8444], dt_1334))) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[8445]), N.position, ref S[8446]), N.copy, ref S[8447], J.Get(self, N.pos, ref S[8448]));
return default(Val);
}
Val G_1335 = J.Get(self, N.G, ref S[8449]);
Val pl_1336 = J.Get(G_1335, N.player, ref S[8450]);
Val p_1337 = J.Get(self, N.pos, ref S[8451]);
Val R_1338 = J.M(self, N.rink, ref S[8452]);
Val Gl_1339 = J.Get(G_1335, N.gliss, ref S[8453]);
_ = J.Set(self, N.modeT, ref S[8455], J.Add(J.Get(self, N.modeT, ref S[8454]), dt_1334));
double want_1340 = Lib.Atan2((J.Xn(J.Get(pl_1336, N.pos, ref S[8456]), ref S[8457]) - J.Xn(p_1337, ref S[8458])), (J.Zn(J.Get(pl_1336, N.pos, ref S[8459]), ref S[8460]) - J.Zn(p_1337, ref S[8461])));
if (J.Eq(J.Get(self, N.mode, ref S[8462]), (Val)("eye"))) { double d_1341 = (want_1340 - J.Gn(self, N.yaw, ref S[8463]));
_ = (d_1341 = Lib.Atan2(Lib.Sin(d_1341), Lib.Cos(d_1341)));
_ = J.Set(self, N.yaw, ref S[8465], (J.Gn(self, N.yaw, ref S[8464]) + Lib.Max(((-3d) * J.N(dt_1334)), Lib.Min((3d * J.N(dt_1334)), d_1341))));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8469]), N.position, ref S[8470]), N.y, ref S[8471], (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[8468])) * 6d))) * 0.1d));
if ((J.Set(self, N.shotT, ref S[8475], (J.Gn(self, N.shotT, ref S[8474]) - J.N(dt_1334))) <= 0d)) { _ = J.Set(self, N.shotT, ref S[8476], 2.6d);
_ = J.M(self, N.shoot, ref S[8477], J.M(J.M(v3b_31, N.set, ref S[8478], J.X(p_1337, ref S[8479]), (J.Yn(p_1337, ref S[8480]) + 2.2d), J.Z(p_1337, ref S[8481])), N.clone, ref S[8482]), J.M(J.M(J.Get(pl_1336, N.pos, ref S[8483]), N.clone, ref S[8484]), N.setY, ref S[8485], (J.Yn(J.Get(pl_1336, N.pos, ref S[8486]), ref S[8487]) + 0.8d)), 15d, 13627391d, 0.15d);
}
_ = J.M(self, N.touch, ref S[8488], 2.8d, 3.2d);
if (((J.Gn(self, N.modeT, ref S[8490]) > TK_EYE_86) && (Math.Abs(d_1341) < 0.2d))) { _ = J.Set(self, N.mode, ref S[8491], "charge");
_ = J.Set(self, N.modeT, ref S[8492], 0d);
_ = J.M(J.Get(self, N.dir, ref S[8493]), N.set, ref S[8494], Lib.Sin(J.Gn(self, N.yaw, ref S[8495])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[8496])));
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(G_1335, N.shake, ref S[8497], 0.3d);
_ = M_input.rumble_8(0.5d, 0.4d, 200d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8498]), (Val)("charge"))) { double nx_1342 = (J.Xn(p_1337, ref S[8499]) + ((J.Xn(J.Get(self, N.dir, ref S[8500]), ref S[8501]) * TK_V_85) * J.N(dt_1334)));
double nz_1343 = (J.Zn(p_1337, ref S[8502]) + ((J.Zn(J.Get(self, N.dir, ref S[8503]), ref S[8504]) * TK_V_85) * J.N(dt_1334)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8508]), N.position, ref S[8509]), N.y, ref S[8510], (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[8507])) * 14d))) * 0.15d));
if ((!J.T(J.M(self, N.free, ref S[8511], nx_1342, nz_1343)) || (J.Gn(self, N.modeT, ref S[8513]) > 4d))) { _ = J.Set(self, N.mode, ref S[8514], "skid");
_ = J.Set(self, N.modeT, ref S[8515], 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_1335, N.shake, ref S[8516], 0.35d);
_ = M_fx.burst_22(J.M(J.M(v3b_31, N.set, ref S[8517], J.X(p_1337, ref S[8518]), (J.Yn(p_1337, ref S[8519]) + 0.4d), J.Z(p_1337, ref S[8520])), N.clone, ref S[8521]), J.O(L29, 30d, 15268095d, 6d, 0.6d, 0.5d, true));
} else { _ = J.Set(p_1337, N.x, ref S[8522], nx_1342);
_ = J.Set(p_1337, N.z, ref S[8523], nz_1343);
if ((Lib.Random() < (J.N(dt_1334) * 30d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[8524], J.X(p_1337, ref S[8525]), (J.Yn(p_1337, ref S[8526]) + 0.2d), J.Z(p_1337, ref S[8527])), J.O(L5, ((-J.Xn(J.Get(self, N.dir, ref S[8528]), ref S[8529])) * 3d), 1.5d, ((-J.Zn(J.Get(self, N.dir, ref S[8530]), ref S[8531])) * 3d)), J.O(L6, 15268095d, 0.5d, 0.45d));
}
}
Val c_1344 = (J.NN(out Val t485, Gl_1339) ? J.M(t485, N.cellAt, ref S[8532], J.X(p_1337, ref S[8533]), J.Z(p_1337, ref S[8534]), J.Y(p_1337, ref S[8535])) : default(Val));
if ((J.T(c_1344) && J.Eq(J.M(Gl_1339, N.kind, ref S[8536], J.Get(c_1344, N.R, ref S[8537]), J.Get(c_1344, N.i, ref S[8538]), J.Get(c_1344, N.j, ref S[8539])), (Val)("~")))) { Val q_1345 = J.M(Gl_1339, N.cellPos, ref S[8540], J.Get(c_1344, N.R, ref S[8541]), J.Get(c_1344, N.i, ref S[8542]), J.Get(c_1344, N.j, ref S[8543]));
_ = J.Set(p_1337, N.x, ref S[8545], J.X(q_1345, ref S[8544]));
_ = J.Set(p_1337, N.z, ref S[8547], J.Z(q_1345, ref S[8546]));
_ = J.Set(self, N.cell, ref S[8548], c_1344);
_ = J.Set(self, N.mode, ref S[8549], "founder");
_ = J.Set(self, N.modeT, ref S[8550], 0d);
_ = J.Set(self, N.took, ref S[8551], 0d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_1335, N.shake, ref S[8552], 0.6d);
_ = M_input.rumble_8(0.9d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(q_1345, N.setY, ref S[8553], (J.Yn(p_1337, ref S[8554]) + 0.5d)), J.O(L1, 60d, 13627391d, 8d, 1d, 0.6d, 4d));
_ = J.M(J.Get(G_1335, N.ui, ref S[8555]), N.banner, ref S[8556], "it went through the ice", "It founders!", "Hit it now");
_ = J.M(G_1335, N.hintOnce, ref S[8557], "gliss-guard-open", "Stuck in the hole: anything hurts it now, a ground pound beside it twice.", 7d);
} else { _ = J.M(self, N.touch, ref S[8558], 2.8d, 3.2d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8559]), (Val)("skid"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8562]), N.position, ref S[8563]), N.y, ref S[8564], 0d);
if ((J.Gn(self, N.modeT, ref S[8566]) > 0.9d)) { _ = J.Set(self, N.mode, ref S[8567], "eye");
_ = J.Set(self, N.modeT, ref S[8568], 0d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[8569]), (Val)("founder"))) { _ = J.Set(J.Get(J.Get(self, N.body, ref S[8573]), N.position, ref S[8574]), N.y, ref S[8575], ((-1.3d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[8572])) * 3d)) * 0.12d)));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8579]), N.rotation, ref S[8580]), N.z, ref S[8581], (Lib.Sin((J.N(J.Get(self, N.t, ref S[8578])) * 4d)) * 0.08d));
if ((Lib.Random() < (J.N(dt_1334) * 8d))) { _ = M_fx.spawn_19(J.M(v3b_31, N.set, ref S[8582], (J.Xn(p_1337, ref S[8583]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_1337, ref S[8584]) + 0.2d), (J.Zn(p_1337, ref S[8585]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L5, 0d, 2d, 0d), J.O(L6, 13627391d, 0.6d, 0.4d));
}
if ((J.Gn(self, N.modeT, ref S[8587]) > FOUND_T_87)) { _ = J.Set(self, N.mode, ref S[8588], "eye");
_ = J.Set(self, N.modeT, ref S[8589], 0d);
_ = J.Set(self, N.shotT, ref S[8590], 1.2d);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[8593]), N.rotation, ref S[8594]), N.z, ref S[8595], 0d);
Val c_1346 = J.Get(self, N.cell, ref S[8596]);
if (J.T(c_1346)) { Val n_1347 = J.M(Gl_1339, N.idx, ref S[8597], J.Get(c_1346, N.R, ref S[8598]), J.Get(c_1346, N.i, ref S[8599]), J.Get(c_1346, N.j, ref S[8600]));
if ((J.N(J.GetK(J.Get(J.Get(c_1346, N.R, ref S[8603]), N.t, ref S[8604]), n_1347)) > 0d)) { _ = J.SetK(J.Get(J.Get(c_1346, N.R, ref S[8607]), N.t, ref S[8608]), n_1347, 0.001d);
}
}
_ = J.M(self, N.ringOut, ref S[8609], J.M(p_1337, N.clone, ref S[8610]), 12577023d, 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
}
}



_ = J.M(self, N.pose, ref S[8611]);
return default(Val);
}
public static Val Tusker_88_pose(Val self) { Val o_1348 = J.Get(self, N.obj, ref S[8612]);
_ = J.M(J.Get(o_1348, N.position, ref S[8613]), N.copy, ref S[8614], J.Get(self, N.pos, ref S[8615]));
_ = J.Set(J.Get(o_1348, N.rotation, ref S[8618]), N.y, ref S[8619], J.Get(self, N.yaw, ref S[8617]));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[8620]), N.scale, ref S[8621]), N.setScalar, ref S[8622], (J.T(J.Get(self, N.open, ref S[8623])) ? 5d : 0.01d));
return default(Val);
}
public static Val Tusker_88_fireAt(Val self, Val pos_1349, Val r_1350) { if (((!J.Eq(J.Get(J.Get(self, N.G, ref S[8624]), N.level, ref S[8625]), (Val)("gliss")) || !J.T(J.Get(self, N.awake, ref S[8626]))) || (J.N(J.M(pos_1349, N.distanceTo, ref S[8629], J.M(self, N.hitSphere, ref S[8630]))) > J.N(J.Add((Val)(2.6d), r_1350))))) { return (Val)(false);
}
if (J.T(J.Get(self, N.open, ref S[8631]))) { _ = J.M(self, N.hurt, ref S[8632], 1d, J.M(pos_1349, N.clone, ref S[8633]));
} else { _ = J.M(self, N.clang, ref S[8634], J.M(pos_1349, N.clone, ref S[8635]));
}
return (Val)(true);
}
public static Val Tusker_88_waterAt(Val self, Val pos_1351, Val r_1352) { return (J.T(out Val t492, (J.T(out Val t493, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[8636]), N.level, ref S[8637]), (Val)("gliss")))) ? J.Get(self, N.awake, ref S[8638]) : t493)) ? (Val)((J.N(J.M(pos_1351, N.distanceTo, ref S[8641], J.M(self, N.hitSphere, ref S[8642]))) < J.N(J.Add((Val)(2.6d), r_1352)))) : t492);
}
public static Val Tusker_88_gust(Val self, Val pl_1353, Val f_1354) { if ((!J.T(J.Get(self, N.awake, ref S[8643])) || !J.T(J.Get(self, N.open, ref S[8644])))) { return default(Val);
}
double dx_1355 = (J.Xn(J.Get(self, N.pos, ref S[8645]), ref S[8646]) - J.Xn(J.Get(pl_1353, N.pos, ref S[8647]), ref S[8648]));
double dz_1356 = (J.Zn(J.Get(self, N.pos, ref S[8649]), ref S[8650]) - J.Zn(J.Get(pl_1353, N.pos, ref S[8651]), ref S[8652]));
double d_1357 = Lib.Hypot(dx_1355, dz_1356);
if (((d_1357 < 9d) && ((((dx_1355 * J.Xn(f_1354, ref S[8655])) + (dz_1356 * J.Zn(f_1354, ref S[8656]))) / (J.T(out double t495, d_1357) ? t495 : 1d)) > 0.4d))) { _ = J.M(self, N.hurt, ref S[8657], 1d, J.M(J.M(self, N.hitSphere, ref S[8658]), N.clone, ref S[8659]));
}
return default(Val);
}
public static Val Tusker_88_pound(Val self, Val q_1358) { if ((J.T(J.Get(self, N.open, ref S[8660])) && (Lib.Hypot((J.Xn(q_1358, ref S[8667]) - J.Xn(J.Get(self, N.pos, ref S[8668]), ref S[8669])), (J.Zn(q_1358, ref S[8670]) - J.Zn(J.Get(self, N.pos, ref S[8671]), ref S[8672]))) < 5.5d))) { _ = J.M(self, N.hurt, ref S[8673], 2d, J.M(q_1358, N.clone, ref S[8674]));
}
return default(Val);
}
public static Val Tusker_88_solidHit(Val self, Val pos_1359) { return (J.T(out Val t496, J.Get(self, N.awake, ref S[8675])) ? (Val)((J.N(J.M(pos_1359, N.distanceTo, ref S[8678], J.M(self, N.hitSphere, ref S[8679]))) < 2.4d)) : t496);
}
public static Val Tusker_88_targets(Val self, Val consider_1360, Val wantFire_1361, Val wantWater_1362) { if ((!J.T(J.Get(self, N.awake, ref S[8680])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[8681]), N.level, ref S[8682]), (Val)("gliss")))) { return default(Val);
}
Val k_1363 = J.Get(J.Get(J.Get(self, N.G, ref S[8683]), N.spells, ref S[8684]), N.kind, ref S[8685]);
if (((J.T(J.Get(self, N.open, ref S[8686])) && !J.T(wantWater_1362)) && ((J.T(wantFire_1361) || J.Eq(k_1363, (Val)("ember"))) || J.Eq(k_1363, (Val)("gale"))))) { _ = J.C(consider_1360, J.M(J.M(self, N.hitSphere, ref S[8687]), N.clone, ref S[8688]), 0.6d);
}
return default(Val);
}
public static Val Guardians_89_ctor(Val self, Val G_1364) { _ = J.Set(self, N.G, ref S[8689], G_1364);
_ = J.Set(J.Get(G_1364, N.state, ref S[8693]), N.guard, ref S[8694], (J.T(out Val t498, J.Get(J.Get(G_1364, N.state, ref S[8691]), N.guard, ref S[8692])) ? t498 : (Val)J.O0()));
_ = J.Set(self, N.all, ref S[8695], J.A(J.New((Val)Titan_43, G_1364), J.New((Val)Sentinel_37, G_1364), J.New((Val)Warden_38, G_1364), J.New((Val)Leviathan_41, G_1364), J.New((Val)Thornmother_44, G_1364), J.New((Val)Shade_45, G_1364), J.New((Val)Sandwyrm_46, G_1364), J.New((Val)Thunderhawk_47, G_1364), J.New((Val)Golem_49, G_1364), J.New((Val)Choir_50, G_1364), J.New((Val)Sporeking_51, G_1364), J.New((Val)Maw_52, G_1364), J.New((Val)Toad_53, G_1364), J.New((Val)Rumbleback_54, G_1364), J.New((Val)Ringhorn_55, G_1364), J.New((Val)Frostbark_56, G_1364), J.New((Val)Haywarden_57, G_1364), J.New((Val)Millwheel_62, G_1364), J.New((Val)Gloamhound_61, G_1364), J.New((Val)Ram_67, G_1364), J.New((Val)Hauler_64, G_1364), J.New((Val)Daubgiant_69, G_1364), J.New((Val)CanopyKing_75, G_1364), J.New((Val)Hornback_79, G_1364), J.New((Val)Masquer_84, G_1364), J.New((Val)Tusker_88, G_1364)));
_ = J.Set(self, N.by, ref S[8699], Lib.Object_fromEntries(J.M(J.Get(self, N.all, ref S[8696]), N.map, ref S[8697], J.F1((_465, g_1365) => J.A(J.Get(g_1365, N.id, ref S[8698]), g_1365)))));
return default(Val);
}
public static Val Guardians_89_left(Val self) { Val l_1366 = J.M(J.Get(self, N.all, ref S[8700]), N.filter, ref S[8701], J.F1((_467, g_1367) => (Val)(!J.T(J.Get(g_1367, N.dead, ref S[8702])))));
return (Val)((J.T(J.Len(l_1366)) ? string.Concat("Still to find: ", J.S(J.M(J.M(l_1366, N.map, ref S[8703], J.F1((_468, g_1368) => J.M(J.Get(g_1368, N.name, ref S[8704]), N.replace, ref S[8705], Lib.Regex("^the ", ""), "the "))), N.join, ref S[8706], ", "))) : "Every guardian rests"));
}
public static Val Guardians_89_get_active(Val self) { Val all_1369 = J.Get(self, N.all, ref S[8707]);
{ double i_1370 = 0d;
for (; (i_1370 < J.Len(all_1369)); i_1370++) { { if (J.T(J.Get(J.At(all_1369, i_1370), N.awake, ref S[8708]))) { return J.At(all_1369, i_1370);
}
} } }
return Val.Null;
}
public static Val Guardians_89_restore(Val self) { { Arr t499 = J.It(J.Get(self, N.all, ref S[8709])); for (int it499 = 0; it499 < t499.n; it499++) { Val g_1371 = t499.a[it499];
{ _ = J.M(g_1371, N.sleepPose, ref S[8710]);
if ((J.T(J.Get(g_1371, N.dead, ref S[8711])) && !J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[8712]), N.state, ref S[8713]), J.Get(g_1371, N.heartKey, ref S[8714]))))) { if (J.NN(out Val t500, J.GetK(J.Get(J.Get(self, N.G, ref S[8715]), N.heartOf, ref S[8716]), J.Get(g_1371, N.isle, ref S[8717])))) { _ = J.M(t500, N.setProgress, ref S[8718], 3d); }
}
} } }
return default(Val);
}
public static Val Guardians_89_update(Val self, Val dt_1372) { double t_1373 = J.Set(self, N.turn, ref S[8720], (double)(J.I(J.N(J.Add((J.T(out Val t501, J.Get(self, N.turn, ref S[8719])) ? t501 : (Val)(0d)), (Val)(1d)))) & J.I(7d)));
Val lv_1374 = J.Get(J.Get(self, N.G, ref S[8721]), N.level, ref S[8722]);
{ double i_1375 = 0d;
for (; (i_1375 < J.Len(J.Get(self, N.all, ref S[8724]))); i_1375++) { { Val g_1376 = J.At(J.Get(self, N.all, ref S[8725]), i_1375);
if ((J.Eq(J.Get(g_1376, N.isle, ref S[8726]), lv_1374) || !J.Eq(J.Get(g_1376, N.state, ref S[8727]), (Val)("sleep")))) { _ = J.M(g_1376, N.update, ref S[8728], dt_1372);
} else if (((double)(J.I(i_1375) & J.I(7d)) == t_1373)) { _ = J.M(g_1376, N.update, ref S[8729], (J.N(dt_1372) * 8d));
}

} } }
return default(Val);
}
public static Val Guardians_89_interact(Val self) { return Val.Null;
}
public static Val Guardians_89_rock(Val self, Val x_1377, Val y_1378, Val z_1379) { Val g_1380 = J.Get(self, N.active, ref S[8730]);
if ((((J.T(g_1380) && !J.T(J.Get(g_1380, N.open, ref S[8731]))) && (Lib.Hypot((J.Xn(J.Get(g_1380, N.pos, ref S[8737]), ref S[8738]) - J.N(x_1377)), (J.Zn(J.Get(g_1380, N.pos, ref S[8739]), ref S[8740]) - J.N(z_1379))) < J.N(J.Add(J.Get(g_1380, N.wide, ref S[8741]), (Val)(1.8d))))) && (Math.Abs((J.Yn(J.Get(g_1380, N.pos, ref S[8744]), ref S[8745]) - J.N(y_1378))) < 6d))) { _ = J.M(g_1380, N.clang, ref S[8746], J.M(g_1380, N.centre, ref S[8747]), 3d);
}
return default(Val);
}
public static Val Guardians_89_callOut(Val self) { Val g_1381 = default(Val);
g_1381 = (J.T(out Val t502, (Val)(!J.T(J.Get(J.Get(self, N.G, ref S[8748]), N.peace, ref S[8749])))) ? J.M(J.Get(self, N.all, ref S[8750]), N.find, ref S[8751], J.F1((_475, q_1382) => J.M(q_1382, N.near, ref S[8752]))) : t502);
return (J.T(g_1381) ? J.O(L30, string.Concat("<span class=\"btn x\">X</span> Call out ", J.S(J.Get(g_1381, N.name, ref S[8753]))), J.F0((_476) => J.M(g_1381, N.wake, ref S[8754]))) : Val.Null);
}
public static Val Guardians_89_pound(Val self, Val p_1383, Val r_1384) { { Arr t503 = J.It(J.Get(self, N.all, ref S[8755])); for (int it503 = 0; it503 < t503.n; it503++) { Val g_1385 = t503.a[it503];
{ if (J.NN(out Val t504, J.Get(g_1385, N.pound, ref S[8756]))) { _ = J.CS(t504, g_1385, p_1383, r_1384); }
} } }
return default(Val);
}
public static Val Guardians_89_gust(Val self, Val pl_1386, Val f_1387) { { Arr t505 = J.It(J.Get(self, N.all, ref S[8757])); for (int it505 = 0; it505 < t505.n; it505++) { Val g_1389 = t505.a[it505];
{ if (J.NN(out Val t506, J.Get(g_1389, N.gust, ref S[8758]))) { _ = J.CS(t506, g_1389, pl_1386, f_1387); }
} } }
Val g_1388 = J.Get(self, N.active, ref S[8759]);
if ((J.T(g_1388) && !J.T(J.Get(g_1388, N.open, ref S[8760])))) { Val c_1390 = J.M(g_1388, N.centre, ref S[8761]);
double dx_1391 = (J.Xn(c_1390, ref S[8762]) - J.Xn(J.Get(pl_1386, N.pos, ref S[8763]), ref S[8764]));
double dz_1392 = (J.Zn(c_1390, ref S[8765]) - J.Zn(J.Get(pl_1386, N.pos, ref S[8766]), ref S[8767]));
double d_1393 = (J.T(out double t507, Lib.Hypot(dx_1391, dz_1392)) ? t507 : 1d);
if ((((d_1393 < J.N(J.Add((Val)(11d), J.Get(g_1388, N.wide, ref S[8769])))) && ((((dx_1391 * J.Xn(f_1387, ref S[8772])) + (dz_1392 * J.Zn(f_1387, ref S[8773]))) / d_1393) > 0.45d)) && (Math.Abs((J.Yn(c_1390, ref S[8777]) - J.Yn(J.Get(pl_1386, N.pos, ref S[8778]), ref S[8779]))) < 9d))) { _ = J.M(g_1388, N.clang, ref S[8780], c_1390, 1d);
}
}
return default(Val);
}
public static Val Guardians_89_fireAt(Val self, Val pos_1394, Val r_1395) { bool hit_1396 = false;
{ Arr t508 = J.It(J.Get(self, N.all, ref S[8781])); for (int it508 = 0; it508 < t508.n; it508++) { Val g_1397 = t508.a[it508];
{ if (J.T(J.M(g_1397, N.fireAt, ref S[8782], pos_1394, r_1395))) { _ = (hit_1396 = true);
}
} } }
return (Val)(hit_1396);
}
public static Val Guardians_89_waterAt(Val self, Val pos_1398, Val r_1399) { bool hit_1400 = false;
{ Arr t509 = J.It(J.Get(self, N.all, ref S[8783])); for (int it509 = 0; it509 < t509.n; it509++) { Val g_1402 = t509.a[it509];
{ if (J.T((J.NN(out Val t510, J.Get(g_1402, N.waterAt, ref S[8784])) ? J.CS(t510, g_1402, pos_1398, r_1399) : default(Val)))) { _ = (hit_1400 = true);
}
} } }
Val g_1401 = J.Get(self, N.active, ref S[8785]);
if ((J.T(g_1401) && !J.T(J.Get(g_1401, N.waterAt, ref S[8786])))) { Val c_1403 = J.M(g_1401, N.centre, ref S[8787]);
if (((Lib.Hypot((J.Xn(c_1403, ref S[8793]) - J.Xn(pos_1398, ref S[8794])), (J.Zn(c_1403, ref S[8795]) - J.Zn(pos_1398, ref S[8796]))) < J.N(J.Add(J.Get(g_1401, N.wide, ref S[8797]), r_1399))) && (Math.Abs((J.Yn(c_1403, ref S[8800]) - J.Yn(pos_1398, ref S[8801]))) < 6d))) { if (J.T(J.Get(g_1401, N.open, ref S[8802]))) { _ = J.M(g_1401, N.hurt, ref S[8803], 1d, c_1403);
} else { _ = J.M(g_1401, N.clang, ref S[8804], c_1403, 1d);
}
_ = (hit_1400 = true);
}
}
return (Val)(hit_1400);
}
public static Val Guardians_89_solidHit(Val self, Val pos_1404) { return J.M(J.Get(self, N.all, ref S[8805]), N.some, ref S[8806], J.F1((_482, g_1405) => (J.NN(out Val t511, J.Get(g_1405, N.solidHit, ref S[8807])) ? J.CS(t511, g_1405, pos_1404) : default(Val))));
}
public static Val Guardians_89_targets(Val self, Val consider_1406, Val wantFire_1407, Val wantWater_1408) { { Arr t512 = J.It(J.Get(self, N.all, ref S[8808])); for (int it512 = 0; it512 < t512.n; it512++) { Val g_1409 = t512.a[it512];
{ _ = J.M(g_1409, N.targets, ref S[8809], consider_1406, wantFire_1407, wantWater_1408);
} } }
return default(Val);
}
public static Val lvl_35(Val o_90, Val l_91) { _ = J.Set(J.Get(o_90, N.userData, ref S[8811]), N.level, ref S[8812], l_91);
return o_90;
}
public static Val crustMat_42() { Val m_287 = (Val)new Three.MeshLambertMaterial(J.O(L31, 3811882d, 16734736d, 0.6d));
_ = J.Set(m_287, N.onBeforeCompile, ref S[8821], J.F1((_486, sh_288) => { _ = J.Set(sh_288, N.vertexShader, ref S[8816], J.M(J.M(J.Get(sh_288, N.vertexShader, ref S[8813]), N.replace, ref S[8814], "#include <common>", "#include <common>\nvarying vec3 vCr;"), N.replace, ref S[8815], "#include <begin_vertex>", "#include <begin_vertex>\nvCr = position;"));
_ = J.Set(sh_288, N.fragmentShader, ref S[8820], J.M(J.M(J.Get(sh_288, N.fragmentShader, ref S[8817]), N.replace, ref S[8818], "#include <common>", "#include <common>\nvarying vec3 vCr; vec3 h3(vec3 p) { p = vec3(dot(p, vec3(127.1, 311.7, 74.7)), dot(p, vec3(269.5, 183.3, 246.1)), dot(p, vec3(113.5, 271.9, 124.6))); return fract(sin(p) * 43758.5453); }\nfloat seam(vec3 x) { vec3 n = floor(x), f = fract(x); float a = 8.0, b = 8.0; for (int k = -1; k <= 1; k++) for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { vec3 g = vec3(float(i), float(j), float(k)), r = g + h3(n + g) - f; float d = dot(r, r); if (d < a) { b = a; a = d; } else if (d < b) b = d; } return sqrt(b) - sqrt(a); }"), N.replace, ref S[8819], "#include <emissivemap_fragment>", "float se = seam(vCr * 1.15); totalEmissiveRadiance *= 0.12 + 2.6 * smoothstep(0.17, 0.02, se) + 0.5 * smoothstep(0.4, 0.1, se); diffuseColor.rgb *= 0.55 + 0.9 * smoothstep(0.05, 0.3, se);"));
return default(Val);
}));
_ = J.Set(m_287, N.customProgramCacheKey, ref S[8822], J.F0((_487) => (Val)("crust")));
return m_287;
}
}
}
