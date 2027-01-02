// Written by unity/tools/translate from src/entities.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_entities {
static readonly Site[] S = new Site[3350];
static readonly Lit L0 = new Lit(N.ember, N.gale, N.terra, N.tide);
static readonly Lit L1 = new Lit(N.dark, N.hot, N.k, N.wob);
static readonly Lit L2 = new Lit(N.dark, N.hot, N.k);
static readonly Lit L3 = new Lit(N.terra);
static readonly Lit L4 = new Lit(N.at, N.t, N.yaw);
static readonly Lit L5 = new Lit(N.dark, N.wob);
static readonly Lit L6 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.fog);
static readonly Lit L7 = new Lit(N.x, N.y, N.z);
static readonly Lit L8 = new Lit(N.color, N.life, N.size);
static readonly Lit L9 = new Lit(N.map, N.color, N.size, N.transparent, N.blending, N.depthWrite, N.fog, N.sizeAttenuation);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L11 = new Lit(N.color);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L13 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L14 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L15 = new Lit(N.map, N.transparent, N.depthWrite, N.fog);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up, N.gravity);
static readonly Lit L17 = new Lit(N.color, N.life, N.size, N.drag, N.gravity);
static readonly Lit L18 = new Lit(N.color, N.flatShading);
static readonly Lit L19 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.bounce, N.bounceT);
static readonly Lit L20 = new Lit(N.map, N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L21 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L22 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L23 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.gravity);
static readonly Lit L24 = new Lit(N.color, N.vertexColors);
static readonly Lit L25 = new Lit(N.color, N.emissive, N.roughness, N.metalness);
static readonly Lit L26 = new Lit(N.value);
static readonly Lit L27 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L28 = new Lit(N.body, N.extra);
static readonly Lit L29 = new Lit(N.transparent, N.side, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L30 = new Lit(N.c, N.d, N.hot, N.k, N.op, N.flash, N.t, N.wob);
static readonly Lit L31 = new Lit(N.color, N.transparent, N.fog);
static readonly Lit L32 = new Lit(N.color, N.transparent, N.opacity, N.fog, N.depthWrite);
static readonly Lit L33 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.roughness, N.transparent, N.opacity, N.flatShading);
static readonly Lit L34 = new Lit(N.lx, N.lz);
static readonly Lit L35 = new Lit(N.x, N.z, N.r, N.@base, N.top, N.bottom, N.solid, N.cover);
static readonly Lit L36 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L37 = new Lit(N.x, N.z, N.y, N.obj, N.blades, N.spin, N.vent);
static readonly Lit L38 = new Lit(N.mist, N.gale, N.dusk, N.hush, N.cspout, N.craft, N.chollow, N.wick);
static readonly Lit L39 = new Lit(N.color, N.side);
static readonly Lit L40 = new Lit(N.to, N.pos, N.obj, N.lid, N.glow);
static readonly Lit L41 = new Lit(N.home, N.main, N.mist, N.gale, N.dusk, N.hush);
public static Val v3_37;
public static Val v3b_38;
public static Val WISP_COL_39;
public static Val beaconGeo_40;
public static Val wispGeo_42;
public static Val WISP_SKIN_45;
public static Val WISP_SKIN2_46;
public static Val eyeG_47;
public static Val lookV_51;
public static Val tipV_52;
public static double CAST_T_53;
public static Val rest_54;
public static readonly Cls Wisp_56 = new Cls("Wisp");
public static double MOTE_CAP_57;
public static readonly Cls Motes_58 = new Cls("Motes");
public static readonly Cls Brazier_59 = new Cls("Brazier");
public static readonly Cls Vent_60 = new Cls("Vent");
public static readonly Cls Lantern_61 = new Cls("Lantern");
public static Val sparkTex_63;
public static readonly Cls Sparkling_64 = new Cls("Sparkling");
public static readonly Cls Spring_65 = new Cls("Spring");
public static readonly Cls SeedPod_66 = new Cls("SeedPod");
public static readonly Cls Bramble_67 = new Cls("Bramble");
public static Val gloomGeo_71;
public static Val eyeGeo_72;
public static Val sulkL_73;
public static Val sulkR_74;
public static Val footGeo_75;
public static Val iceGeo_76;
public static Val ice0_77;
public static readonly Cls Gloomling_79 = new Cls("Gloomling");
public static Val WARM_80;
public static Val COOL_81;
public static Val EYE_82;
public static Val EYEHOT_83;
public static readonly Cls Gloomshell_84 = new Cls("Gloomshell");
public static readonly Cls Gloomwing_85 = new Cls("Gloomwing");
public static Val daisGeo_88;
public static Val gemGeo_89;
public static Val steleGeo_90;
public static Val glyphGeo_91;
public static readonly Cls Heart_92 = new Cls("Heart");
public static readonly Cls Keeper_93 = new Cls("Keeper");
public static Val kq1_94;
public static Val kq2_95;
public static Val kq3_96;
public static Val ke_97;
public static Val kv_98;
static Arr kept81;
static Arr kept82;
static Arr kept83;
static Arr kept84;
static Arr kept85;
static Arr kept86;
static Arr kept87;
static Arr kept88;
static Arr kept89;
static Arr kept90;
static Arr kept91;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_37 = default(Val); v3b_38 = default(Val); WISP_COL_39 = default(Val); beaconGeo_40 = default(Val); wispGeo_42 = default(Val); WISP_SKIN_45 = default(Val); WISP_SKIN2_46 = default(Val); eyeG_47 = default(Val); lookV_51 = default(Val); tipV_52 = default(Val); CAST_T_53 = default(double); rest_54 = default(Val); MOTE_CAP_57 = default(double); sparkTex_63 = default(Val); gloomGeo_71 = default(Val); eyeGeo_72 = default(Val); sulkL_73 = default(Val); sulkR_74 = default(Val); footGeo_75 = default(Val); iceGeo_76 = default(Val); ice0_77 = default(Val); WARM_80 = default(Val); COOL_81 = default(Val); EYE_82 = default(Val); EYEHOT_83 = default(Val); daisGeo_88 = default(Val); gemGeo_89 = default(Val); steleGeo_90 = default(Val); glyphGeo_91 = default(Val); kq1_94 = default(Val); kq2_95 = default(Val); kq3_96 = default(Val); ke_97 = default(Val); kv_98 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_cast.Init();
M_hero.Init();
M_world.Init();
M_levels.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_shapes.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_37 = (Val)new Three.Vector3();
v3b_38 = (Val)new Three.Vector3();
WISP_COL_39 = J.O(L0, 16747068d, 8382207d, 11985770d, 5938431d);
beaconGeo_40 = (Val)new Three.CylinderGeometry(0.3d, 0.5d, 70d, 8d, 1d, true);
_ = J.M(beaconGeo_40, N.translate, ref S[0], 0d, 35d, 0d);
wispGeo_42 = (Val)J.O0();
WISP_SKIN_45 = J.O(L0, J.O(L1, 14696474d, 16769658d, 0.85d, 0.13d), J.O(L1, 4169424d, 15400191d, 0.55d, 0.03d), J.O(L2, 5925448d, 14215344d, 0.3d), J.O(L1, 2314432d, 12576511d, 0.6d, 0.05d));
WISP_SKIN2_46 = J.O(L3, 10135686d);
eyeG_47 = (Val)new Three.SphereGeometry(1d, 14d, 10d);
lookV_51 = (Val)new Three.Vector3();
tipV_52 = (Val)new Three.Vector3();
CAST_T_53 = 0.45d;
rest_54 = J.O(L4, (-1d), 0d, 0d);
Wisp_56.Setup(default(Val));
Wisp_56.ctor = (Fn)J.F3(Wisp_56_ctor).o;
Wisp_56.Method(N.build, J.F1(Wisp_56_build));
Wisp_56.Method(N.pose, J.F4(Wisp_56_pose));
Wisp_56.Method(N.fly, J.F0(Wisp_56_fly));
Wisp_56.Method(N.setEvolved, J.F1(Wisp_56_setEvolved));
Wisp_56.Method(N.update, J.F2(Wisp_56_update));
MOTE_CAP_57 = 640d;
Motes_58.Setup(default(Val));
Motes_58.ctor = (Fn)J.F1(Motes_58_ctor).o;
Motes_58.Method(N.add, J.F2(Motes_58_add));
Motes_58.Method(N.update, J.F2(Motes_58_update));
Motes_58.Method(N.kill, J.F1(Motes_58_kill));
Brazier_59.Setup(default(Val));
Brazier_59.ctor = (Fn)J.F3(Brazier_59_ctor).o;
Brazier_59.Method(N.light, J.F2(Brazier_59_light));
Brazier_59.Method(N.kindle, J.F2(Brazier_59_kindle));
Brazier_59.Method(N.snuff, J.F0(Brazier_59_snuff));
Brazier_59.Method(N.update, J.F2(Brazier_59_update));
Brazier_59.Getter(N.radius, J.F0(Brazier_59_get_radius));
Vent_60.Setup(default(Val));
Vent_60.ctor = (Fn)J.F5(Vent_60_ctor).o;
Vent_60.Method(N.update, J.F2(Vent_60_update));
Lantern_61.Setup(default(Val));
Lantern_61.ctor = (Fn)J.F3(Lantern_61_ctor).o;
Lantern_61.Method(N.light, J.F2(Lantern_61_light));
Lantern_61.Method(N.kindle, J.F2(Lantern_61_kindle));
Lantern_61.Method(N.snuff, J.F0(Lantern_61_snuff));
Lantern_61.Method(N.update, J.F1(Lantern_61_update));
Lantern_61.Getter(N.radius, J.F0(Lantern_61_get_radius));
sparkTex_63 = Val.Null;
Sparkling_64.Setup(default(Val));
Sparkling_64.ctor = (Fn)J.F4(Sparkling_64_ctor).o;
Sparkling_64.Method(N.take, J.F0(Sparkling_64_take));
Sparkling_64.Method(N.update, J.F2(Sparkling_64_update));
Spring_65.Setup(default(Val));
Spring_65.ctor = (Fn)J.F3(Spring_65_ctor).o;
Spring_65.Method(N.wake, J.F2(Spring_65_wake));
Spring_65.Method(N.kindle, J.F2(Spring_65_kindle));
Spring_65.Method(N.snuff, J.F0(Spring_65_snuff));
Spring_65.Method(N.update, J.F2(Spring_65_update));
Spring_65.Getter(N.radius, J.F0(Spring_65_get_radius));
SeedPod_66.Setup(default(Val));
SeedPod_66.ctor = (Fn)J.F4(SeedPod_66_ctor).o;
SeedPod_66.Method(N.grow, J.F1(SeedPod_66_grow));
SeedPod_66.Method(N.update, J.F2(SeedPod_66_update));
Bramble_67.Setup(default(Val));
Bramble_67.ctor = (Fn)J.F4(Bramble_67_ctor).o;
Bramble_67.Method(N.ignite, J.F0(Bramble_67_ignite));
Bramble_67.Method(N.douse, J.F0(Bramble_67_douse));
Bramble_67.Method(N.update, J.F2(Bramble_67_update));
gloomGeo_71 = sootGeo_69(0.8d, J.A(J.A(1.2d, 0.18d, 0.62d, 0.62d), J.A(3.6d, 0.62d, 0.42d, 0.5d), J.A(5.6d, 0.6d, 0.46d, 0.5d), J.A(2.4d, 0.95d, 0.26d, 0.42d)), 0.82d);
eyeGeo_72 = (Val)new Three.SphereGeometry(0.13d, 12d, 9d);
sulkL_73 = sulkEye_70(0.17d, (Val)((-1d)), 0.25d, 0.45d);
sulkR_74 = sulkEye_70(0.17d, (Val)(1d), 0.25d, 0.45d);
footGeo_75 = J.M((Val)new Three.SphereGeometry(0.2d, 14d, 9d), N.scale, ref S[1200], 1d, 0.6d, 1.35d);
iceGeo_76 = (Val)new Three.IcosahedronGeometry(1.25d, 0d);
ice0_77 = Val.Null;
Gloomling_79.Setup(default(Val));
Gloomling_79.ctor = (Fn)J.F3(Gloomling_79_ctor).o;
Gloomling_79.Method(N.build, J.F1(Gloomling_79_build));
Gloomling_79.Method(N.soot, J.F1(Gloomling_79_soot));
Gloomling_79.Method(N.blob, J.F1(Gloomling_79_blob));
Gloomling_79.Method(N.blocks, J.F0(Gloomling_79_blocks));
Gloomling_79.Method(N.damage, J.F5(Gloomling_79_damage));
Gloomling_79.Method(N.ignite, J.F1(Gloomling_79_ignite));
Gloomling_79.Method(N.blaze, J.F1(Gloomling_79_blaze));
Gloomling_79.Method(N.sear, J.F2(Gloomling_79_sear));
Gloomling_79.Method(N.blown, J.F5(Gloomling_79_blown));
Gloomling_79.Method(N.slam, J.F2(Gloomling_79_slam));
Gloomling_79.Method(N.flying, J.F1(Gloomling_79_flying));
Gloomling_79.Method(N.freeze, J.F1(Gloomling_79_freeze));
Gloomling_79.Method(N.shatter, J.F1(Gloomling_79_shatter));
Gloomling_79.Method(N.die, J.F2(Gloomling_79_die));
Gloomling_79.Method(N.timers, J.F1(Gloomling_79_timers));
Gloomling_79.Method(N.fall, J.F2(Gloomling_79_fall));
Gloomling_79.Method(N.landed, J.F0(Gloomling_79_landed));
Gloomling_79.Method(N.letGo, J.F1(Gloomling_79_letGo));
Gloomling_79.Method(N.notice, J.F1(Gloomling_79_notice));
Gloomling_79.Method(N.tumble, J.F2(Gloomling_79_tumble));
Gloomling_79.Method(N.step, J.F5(Gloomling_79_step));
Gloomling_79.Method(N.bonk, J.F1(Gloomling_79_bonk));
Gloomling_79.Method(N.fight, J.F2(Gloomling_79_fight));
Gloomling_79.Method(N.update, J.F2(Gloomling_79_update));
Gloomling_79.Method(N.pose, J.F1(Gloomling_79_pose));
WARM_80 = (Val)new Three.Color(16738842d);
COOL_81 = (Val)new Three.Color(1576750d);
EYE_82 = (Val)new Three.Color(15788287d);
EYEHOT_83 = (Val)new Three.Color(16760896d);
_ = J.Set(J.Get((Val)Gloomling_79, N.prototype, ref S[2224]), N.fightPose, ref S[2225], J.F1((self71, dt_511) => { Val p_512 = J.Get(self71, N.pos, ref S[2157]);
Val m_513 = J.Get(self71, N.mode, ref S[2158]);
Val o_514 = J.Get(self71, N.obj, ref S[2159]);
Val still_515 = (J.T(out Val t176, J.Get(self71, N.air, ref S[2160])) ? t176 : (Val)((J.Gn(self71, N.stun, ref S[2162]) > 0d)));
_ = J.Set(self71, N.hopT, ref S[2164], Lib.Max(0d, ((J.T(out double t177, J.Gn(self71, N.hopT, ref S[2163])) ? t177 : 0d) - J.N(dt_511))));
double heat_516 = (J.Eq(m_513, (Val)("tell")) ? (1d - (Lib.Max(0d, J.N(J.Get(self71, N.mt, ref S[2165]))) / (J.T(out double t178, J.Gn(self71, N.tellT, ref S[2166])) ? t178 : 0.62d))) : (J.Eq(m_513, (Val)("lunge")) ? 1d : 0d));
_ = J.Set(self71, N.heat, ref S[2167], heat_516);
double y_517 = 0d;
double sy_518 = 1d;
double sxz_519 = 1d;
double shake_520 = 0d;
if (J.T(still_515)) { } else if (J.Eq(m_513, (Val)("tell"))) { _ = (sy_518 = (1d - (0.45d * Lib.Min(1d, (heat_516 * 2.2d)))));
_ = (sxz_519 = (1d + (0.22d * Lib.Min(1d, (heat_516 * 2.2d)))));
_ = (shake_520 = (0.07d * heat_516));
} else if (J.Eq(m_513, (Val)("lunge"))) { _ = (sy_518 = 0.92d);
_ = (y_517 = (Lib.Sin((Lib.Max(0d, Lib.Min(1d, (1d - (J.N(J.Get(self71, N.mt, ref S[2168])) / (J.T(out double t179, J.Gn(self71, N.lungeT, ref S[2169])) ? t179 : 0.5d))))) * Math.PI)) * 0.8d));
} else if (J.Eq(m_513, (Val)("rest"))) { _ = (sy_518 = (0.85d + (Lib.Sin((J.N(J.Get(self71, N.t, ref S[2170])) * 16d)) * 0.05d)));
} else if (!J.Eq(m_513, (Val)("down"))) { _ = (y_517 = (Math.Abs(Lib.Sin((J.N(J.Get(self71, N.t, ref S[2171])) * 6d))) * 0.45d));
_ = (sy_518 = (1d + (Lib.Sin((J.N(J.Get(self71, N.t, ref S[2172])) * 12d)) * 0.08d)));
_ = (sxz_519 = (1d / sy_518));
}




if ((J.Gn(self71, N.hopT, ref S[2174]) > 0d)) { _ = (y_517 += (Lib.Sin(((J.Gn(self71, N.hopT, ref S[2175]) / 0.35d) * Math.PI)) * 0.9d));
}
bool down_521 = J.Eq(m_513, (Val)("down"));
double over_522 = 0d;
double want_523 = (down_521 ? (Lib.Sin((J.N(J.Get(self71, N.t, ref S[2176])) * 5.5d)) * 0.3d) : 0d);
_ = J.Set(J.Tmp(out Val t180, J.Get(o_514, N.rotation, ref S[2177])), N.z, ref S[2181], (J.Zn(t180, ref S[2178]) + ((want_523 - J.Zn(J.Get(o_514, N.rotation, ref S[2179]), ref S[2180])) * Lib.Min(1d, (J.N(dt_511) * 14d)))));
if (down_521) { _ = (sy_518 = (0.86d + (Lib.Sin((J.N(J.Get(self71, N.t, ref S[2182])) * 11d)) * 0.05d)));
_ = (sxz_519 = 1.08d);
_ = J.Set(J.Tmp(out Val t181, J.Get(o_514, N.rotation, ref S[2183])), N.y, ref S[2186], (J.Yn(t181, ref S[2184]) + (Lib.Sin((J.N(J.Get(self71, N.t, ref S[2185])) * 3.5d)) * 0.03d)));
if ((Lib.Random() < (J.N(dt_511) * 11d))) { double a_524 = (J.N(J.Get(self71, N.t, ref S[2187])) * 5d);
double q_525 = J.Yn(J.Get(o_514, N.scale, ref S[2188]), ref S[2189]);
_ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[2190], (J.Xn(p_512, ref S[2191]) + ((Lib.Cos(a_524) * 0.9d) * q_525)), (J.Yn(p_512, ref S[2192]) + (1.8d * q_525)), (J.Zn(p_512, ref S[2193]) + ((Lib.Sin(a_524) * 0.9d) * q_525))), J.O(L7, 0d, 0.4d, 0d), J.O(L8, 16769146d, 0.5d, 0.35d));
}
}
_ = J.M(J.Get(o_514, N.position, ref S[2194]), N.set, ref S[2195], (J.Xn(p_512, ref S[2196]) + ((Lib.Random() - 0.5d) * shake_520)), ((J.Yn(p_512, ref S[2197]) + y_517) + (over_522 * 1.5d)), (J.Zn(p_512, ref S[2198]) + ((Lib.Random() - 0.5d) * shake_520)));
_ = J.M(J.Get(J.Get(self71, N.body, ref S[2199]), N.scale, ref S[2200]), N.set, ref S[2201], sxz_519, (sy_518 * ((J.Gn(self71, N.hitT, ref S[2203]) > 0d) ? 0.6d : 1d)), (J.Eq(m_513, (Val)("lunge")) ? 1.35d : sxz_519));
_ = J.Set(J.Get(J.Get(self71, N.body, ref S[2206]), N.position, ref S[2207]), N.y, ref S[2208], (0.75d * (J.Eq(m_513, (Val)("tell")) ? (0.35d + (0.65d * sy_518)) : 1d)));
if ((J.Gn(self71, N.hitT, ref S[2210]) > 0d)) { _ = J.M(J.Get(J.Get(J.Get(self71, N.body, ref S[2211]), N.material, ref S[2212]), N.emissive, ref S[2213]), N.setHex, ref S[2214], 16777215d);
} else { _ = J.M(J.M(J.Get(J.Get(J.Get(self71, N.body, ref S[2215]), N.material, ref S[2216]), N.emissive, ref S[2217]), N.copy, ref S[2218], COOL_81), N.lerp, ref S[2219], WARM_80, (heat_516 * 0.85d));
}
_ = J.M(J.M(J.Get(J.Get(self71, N.eyeM, ref S[2220]), N.color, ref S[2221]), N.copy, ref S[2222], EYE_82), N.lerp, ref S[2223], EYEHOT_83, heat_516);
return default(Val);
}));
Gloomshell_84.Setup((Val)Gloomling_79);
Gloomshell_84.ctor = (Fn)J.F3(Gloomshell_84_ctor).o;
Gloomshell_84.Method(N.build, J.F1(Gloomshell_84_build));
Gloomshell_84.Method(N.damage, J.F5(Gloomshell_84_damage));
Gloomshell_84.Method(N.crack, J.F1(Gloomshell_84_crack));
Gloomshell_84.Method(N.ignite, J.F1(Gloomshell_84_ignite));
Gloomshell_84.Method(N.pose, J.F1(Gloomshell_84_pose));
Gloomwing_85.Setup((Val)Gloomling_79);
Gloomwing_85.ctor = (Fn)J.F3(Gloomwing_85_ctor).o;
Gloomwing_85.Method(N.build, J.F1(Gloomwing_85_build));
Gloomwing_85.Method(N.update, J.F2(Gloomwing_85_update));
Gloomwing_85.Method(N.pose, J.F1(Gloomwing_85_pose));
Gloomwing_85.Method(N.landed, J.F0(Gloomwing_85_landed));
Gloomwing_85.Method(N.damage, J.F5(Gloomwing_85_damage));
daisGeo_88 = once_87(J.F0((_84) => { Val g_574 = (Val)new Three.RingGeometry(0.001d, 1d, 120d, 44d);
Val p_575 = J.Get(J.Get(g_574, N.attributes, ref S[2448]), N.position, ref S[2449]);
Val c_576 = J.A();
{ double i_577 = 0d;
for (; (i_577 < J.N(J.Get(p_575, N.count, ref S[2451]))); i_577++) { { double q_578 = Lib.Hypot(J.N(J.M(p_575, N.getX, ref S[2452], i_577)), J.N(J.M(p_575, N.getY, ref S[2453], i_577)));
double a_579 = Lib.Atan2(J.N(J.M(p_575, N.getY, ref S[2454], i_577)), J.N(J.M(p_575, N.getX, ref S[2455], i_577)));
double r_580 = (q_578 * 6.05d);
double y_581 = ((r_580 < 4.95d) ? 0.45d : ((r_580 < 5.15d) ? (0.45d - ((r_580 - 4.95d) * 0.9d)) : ((r_580 < 5.6d) ? 0.26d : (0.26d - ((r_580 - 5.6d) * 1.9d)))));
double seam_582 = 0d;
{ Arr t190 = (kept83 ??= J.It(J.A(1.5d, 3.05d, 3.75d, 4.95d))); for (int it190 = 0; it190 < t190.n; it190++) { Val e_587 = t190.a[it190];
{ _ = (seam_582 = Lib.Max(seam_582, (1d - (Math.Abs((r_580 - J.N(e_587))) / 0.09d))));
} } }
double n_583 = ((r_580 < 1.5d) ? 0d : ((r_580 < 3.05d) ? 9d : ((r_580 < 3.75d) ? 0d : ((r_580 < 5d) ? 18d : 24d))));
if (J.T(n_583)) { double u_588 = ((((a_579 / 6.2832d) * n_583) + 100.31d) % 1d);
double d_589 = (((Lib.Min(u_588, (1d - u_588)) / n_583) * 6.2832d) * r_580);
_ = (seam_582 = Lib.Max(seam_582, (1d - (d_589 / 0.07d))));
}
_ = (seam_582 = Lib.Max(0d, seam_582));
double w_584 = (J.T(n_583) ? Math.Floor((((a_579 / 6.2832d) * n_583) + 100.31d)) : 0d);
double tone_585 = (0.88d + (0.16d * Math.Abs(Lib.Sin(((w_584 * 12.9d) + n_583)))));
_ = (y_581 = (y_581 - (seam_582 * 0.05d)));
_ = J.M(p_575, N.setXYZ, ref S[2456], i_577, (Lib.Cos(a_579) * r_580), y_581, ((-Lib.Sin(a_579)) * r_580));
double t_586 = (tone_585 * (1d - (seam_582 * 0.5d)));
_ = J.M(c_576, N.push, ref S[2457], t_586, t_586, t_586);
} } }
_ = J.M(g_574, N.setAttribute, ref S[2458], "color", (Val)new Three.Float32BufferAttribute(c_576, 3d));
_ = J.M(g_574, N.computeVertexNormals, ref S[2459]);
return g_574;
}));
gemGeo_89 = once_87(J.F0((_85) => { double N_591 = default(double);
Val pos_592 = default(Val);
Val R_590 = J.A(J.A(0.001d, (-3.3d)), J.A(0.72d, (-1.5d)), J.A(1.42d, (-0.1d)), J.A(1.42d, 0.25d), J.A(0.95d, 1.7d), J.A(0.34d, 2.75d), J.A(0.001d, 3.1d));
N_591 = 7d;
pos_592 = J.A();
Val idx_593 = J.A();
_ = J.M(R_590, N.forEach, ref S[2460], J.F2((_86, p86_0, k_603) => { Val r_601 = J.At(p86_0, 0d);
Val y_602 = J.At(p86_0, 1d);
{ double i_604 = 0d;
for (; (i_604 < N_591); i_604++) { { double a_605 = (((i_604 + ((J.N(k_603) % 2d) * 0.5d)) / N_591) * 6.2832d);
double j_606 = (1d + (0.09d * Lib.Sin(((i_604 * 4.1d) + (J.N(k_603) * 2.3d)))));
_ = J.M(pos_592, N.push, ref S[2461], ((Lib.Cos(a_605) * J.N(r_601)) * j_606), J.Add(y_602, (Val)((0.12d * Lib.Sin(J.N(J.Add((Val)((i_604 * 2.7d)), k_603)))))), ((Lib.Sin(a_605) * J.N(r_601)) * j_606));
} } }
return default(Val);
}));
{ double k_607 = 0d;
for (; (k_607 < (J.Len(R_590) - 1d)); k_607++) { { { double i_608 = 0d;
for (; (i_608 < N_591); i_608++) { { double j_609 = ((i_608 + 1d) % N_591);
double a_610 = ((k_607 * N_591) + i_608);
double b_611 = ((k_607 * N_591) + j_609);
double c_612 = (a_610 + N_591);
double d_613 = (b_611 + N_591);
if (J.T((k_607 % 2d))) { _ = J.M(idx_593, N.push, ref S[2462], a_610, d_613, b_611, a_610, c_612, d_613);
} else { _ = J.M(idx_593, N.push, ref S[2463], a_610, c_612, b_611, b_611, c_612, d_613);
}
} } }
} } }
Val g_594 = (Val)new Three.BufferGeometry();
_ = J.M(g_594, N.setAttribute, ref S[2464], "position", (Val)new Three.Float32BufferAttribute(pos_592, 3d));
_ = J.M(g_594, N.setIndex, ref S[2465], idx_593);
Val f_595 = J.M(g_594, N.toNonIndexed, ref S[2466]);
Val P_596 = J.Get(J.Get(f_595, N.attributes, ref S[2467]), N.position, ref S[2468]);
Val A_597 = (Val)new Three.Vector3();
Val B_598 = (Val)new Three.Vector3();
Val C_599 = (Val)new Three.Vector3();
Val N1_600 = (Val)new Three.Vector3();
{ double i_614 = 0d;
for (; (i_614 < J.N(J.Get(P_596, N.count, ref S[2470]))); _ = (i_614 += 3d)) { { _ = J.M(A_597, N.fromBufferAttribute, ref S[2471], P_596, i_614);
_ = J.M(B_598, N.fromBufferAttribute, ref S[2472], P_596, (i_614 + 1d));
_ = J.M(C_599, N.fromBufferAttribute, ref S[2473], P_596, (i_614 + 2d));
_ = J.M(J.M(J.M(N1_600, N.copy, ref S[2474], B_598), N.sub, ref S[2475], A_597), N.cross, ref S[2476], J.M(J.M(v3_37, N.copy, ref S[2477], C_599), N.sub, ref S[2478], A_597));
if ((J.N(J.M(N1_600, N.dot, ref S[2483], J.M(J.M(J.M(v3_37, N.copy, ref S[2484], A_597), N.add, ref S[2485], B_598), N.add, ref S[2486], C_599))) < 0d)) { _ = J.M(P_596, N.setXYZ, ref S[2487], (i_614 + 1d), J.X(C_599, ref S[2488]), J.Y(C_599, ref S[2489]), J.Z(C_599, ref S[2490]));
_ = J.M(P_596, N.setXYZ, ref S[2491], (i_614 + 2d), J.X(B_598, ref S[2492]), J.Y(B_598, ref S[2493]), J.Z(B_598, ref S[2494]));
}
} } }
_ = J.M(f_595, N.computeVertexNormals, ref S[2495]);
return f_595;
}));
steleGeo_90 = once_87(J.F0((_87) => { Val g_615 = (Val)new Three.BoxGeometry(0.62d, 2.5d, 1.15d, 6d, 16d, 10d);
Val p_616 = J.Get(J.Get(g_615, N.attributes, ref S[2496]), N.position, ref S[2497]);
{ double i_617 = 0d;
for (; (i_617 < J.N(J.Get(p_616, N.count, ref S[2499]))); i_617++) { { double x_618 = J.N(J.M(p_616, N.getX, ref S[2500], i_617));
double y_619 = (J.N(J.M(p_616, N.getY, ref S[2501], i_617)) + 1.25d);
double z_620 = J.N(J.M(p_616, N.getZ, ref S[2502], i_617));
double t_621 = (y_619 / 2.5d);
double u_622 = (z_620 / 0.575d);
double w_623 = (1.12d - (0.22d * t_621));
double top_624 = ((2.62d - ((0.5d * u_622) * u_622)) + (0.12d * u_622));
_ = (y_619 = (Lib.Min(y_619, 1.7d) + ((Lib.Max(0d, (y_619 - 1.7d)) / 0.8d) * (top_624 - 1.7d))));
double k_625 = (Math.Pow(Lib.Max((Math.Abs(x_618) / 0.31d), 0d), 6d) * Math.Pow(Math.Abs(u_622), 6d));
_ = (x_618 = (x_618 * (w_623 * (1d - (k_625 * 0.22d)))));
_ = (z_620 = (z_620 * ((w_623 * (1d - (k_625 * 0.1d))) + (0.03d * Lib.Sin(((y_619 * 5d) + (x_618 * 3d)))))));
_ = J.M(p_616, N.setXYZ, ref S[2503], i_617, (x_618 + (0.02d * Lib.Sin(((y_619 * 4d) + (z_620 * 5d))))), y_619, z_620);
} } }
_ = J.M(g_615, N.computeVertexNormals, ref S[2504]);
return g_615;
}));
glyphGeo_91 = once_87(J.F1((_88, k_626) => { Val L_627 = J.GetK(J.A(J.M((Val)J.A0().AddAll(Lib.Array(15d)), N.map, ref S[2505], J.F2((_89, __634, i_635) => { double a_636 = ((J.N(i_635) / 14d) * Math.PI);
return J.A((Lib.Cos(a_636) * 0.2d), (1.25d + (Lib.Sin(a_636) * 0.2d)));
})), J.M((Val)J.A0().AddAll(Lib.Array(30d)), N.map, ref S[2506], J.F2((_90, __637, i_638) => { double a_639 = ((J.N(i_638) / 29d) * 11d);
double r_640 = (0.03d + ((J.N(i_638) / 29d) * 0.25d));
return J.A((Lib.Cos(a_639) * r_640), (1.45d + (Lib.Sin(a_639) * r_640)));
})), J.A(J.A(0d, 0.95d), J.A(0.02d, 1.2d), J.A(0d, 1.45d), J.A((-0.12d), 1.62d), J.A((-0.27d), 1.68d))), k_626);
Val M_628 = J.GetK(J.A(J.A(J.A((-0.3d), 1.22d), J.A(0d, 1.22d), J.A(0.3d, 1.22d)), J.A(J.A((-0.2d), 1d), J.A(0d, 0.98d), J.A(0.2d, 1d)), J.A(J.A(0d, 1.38d), J.A(0.12d, 1.56d), J.A(0.27d, 1.6d))), k_626);
Val X_629 = J.GetK(J.A(J.A(J.A(0d, 1.6d), J.A(0d, 1.68d), J.A(0d, 1.76d)), Val.Null, Val.Null), k_626);
Val o_630 = J.A();
{ Arr t191 = J.It(J.A(L_627, M_628, X_629)); for (int it191 = 0; it191 < t191.n; it191++) { Val l_641 = t191.a[it191];
{ if (J.T(l_641)) { { Arr t192 = (kept84 ??= J.It(J.A((-1d), 1d))); for (int it192 = 0; it192 < t192.n; it192++) { Val s_642 = t192.a[it192];
{ _ = J.M(o_630, N.push, ref S[2507], (Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(J.M(l_641, N.map, ref S[2508], J.F1((_91, p91_0) => { Val z_643 = J.At(p91_0, 0d);
Val y_644 = J.At(p91_0, 1d);
return (Val)new Three.Vector3((J.N(s_642) * (0.345d - (J.N(y_644) * 0.02d))), y_644, z_643); }))), 30d, 0.036d, 6d));
} } }
}
} } }
Val pos_631 = J.A();
Val idx_632 = J.A();
{ Arr t193 = J.It(o_630); for (int it193 = 0; it193 < t193.n; it193++) { Val g_645 = t193.a[it193];
{ double b_646 = (J.Len(pos_631) / 3d);
_ = J.MN(pos_631, N.push, ref S[2512], J.A0().AddAll(J.Get(J.Get(J.Get(g_645, N.attributes, ref S[2509]), N.position, ref S[2510]), N.array, ref S[2511])));
{ Arr t194 = J.It(J.Get(J.Get(g_645, N.index, ref S[2513]), N.array, ref S[2514])); for (int it194 = 0; it194 < t194.n; it194++) { Val i_647 = t194.a[it194];
{ _ = J.M(idx_632, N.push, ref S[2515], J.Add((Val)(b_646), i_647));
} } }
} } }
Val g_633 = (Val)new Three.BufferGeometry();
_ = J.M(g_633, N.setAttribute, ref S[2516], "position", (Val)new Three.Float32BufferAttribute(pos_631, 3d));
_ = J.M(g_633, N.setIndex, ref S[2517], idx_632);
return g_633;
}));
Heart_92.Setup(default(Val));
Heart_92.ctor = (Fn)J.F3(Heart_92_ctor).o;
Heart_92.Method(N.setProgress, J.F1(Heart_92_setProgress));
Heart_92.Method(N.update, J.F2(Heart_92_update));
Keeper_93.Setup(default(Val));
Keeper_93.ctor = (Fn)J.F3(Keeper_93_ctor).o;
Keeper_93.Method(N.greet, J.F0(Keeper_93_greet));
Keeper_93.Method(N.update, J.F2(Keeper_93_update));
kq1_94 = (Val)new Three.Quaternion();
kq2_95 = (Val)new Three.Quaternion();
kq3_96 = (Val)new Three.Quaternion();
ke_97 = (Val)new Three.Euler();
kv_98 = (Val)new Three.Vector3();
return default(Val);
}
public static Val Wisp_56_ctor(Val self, Val kind_161, Val pos_162, Val scene_163) { _ = J.Set(self, N.kind, ref S[1], kind_161);
_ = J.Set(self, N.color, ref S[2], J.GetK(WISP_COL_39, kind_161));
_ = J.Set(self, N.friend, ref S[3], false);
_ = J.Set(self, N.home, ref S[5], J.M(pos_162, N.clone, ref S[4]));
_ = J.Set(self, N.t, ref S[6], (Lib.Random() * 10d));
_ = J.Set(self, N.slot, ref S[7], 0d);
_ = J.Set(self, N.pulse, ref S[8], 0d);
_ = J.Set(self, N.@out, ref S[9], 0d);
_ = J.Set(self, N.castT, ref S[10], 0d);
_ = J.Set(self, N.from, ref S[11], (Val)new Three.Vector3());
_ = J.Set(self, N.way, ref S[12], (Val)new Three.Vector3());
_ = J.Set(self, N.obj, ref S[13], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.obj, ref S[14]), N.position, ref S[15]), N.copy, ref S[16], pos_162);
_ = J.Set(self, N.glow, ref S[18], M_fx.glowSprite_24(J.Get(self, N.color, ref S[17]), 3.2d, 0.75d));
_ = J.M(J.Get(self, N.obj, ref S[19]), N.add, ref S[20], J.Get(self, N.glow, ref S[21]));
_ = J.M(self, N.build, ref S[22], kind_161);
_ = J.Set(J.Get(self, N.glow, ref S[24]), N.renderOrder, ref S[25], 17d);
_ = J.Set(self, N.beam, ref S[27], M_fx.lightBeam_29(J.Get(self, N.color, ref S[26]), 14d, 0.8d));
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[30]), N.position, ref S[31]), N.y, ref S[32], (-1.6d));
_ = J.M(J.Get(self, N.obj, ref S[33]), N.add, ref S[34], J.Get(self, N.beam, ref S[35]));
_ = J.M(scene_163, N.add, ref S[36], J.Get(self, N.obj, ref S[37]));
_ = J.Set(self, N.evo, ref S[38], false);
return default(Val);
}
public static Val Wisp_56_build(Val self, Val kind_164) { Val f_167 = default(Val);
Val S_165 = wispShape_43(kind_164);
Val sk_166 = J.GetK(WISP_SKIN_45, kind_164);
f_167 = J.Set(self, N.face, ref S[39], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[40]), N.add, ref S[41], f_167);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[44]), N.userData, ref S[45]), N.crisp, ref S[46], true);
_ = J.Set(self, N.fades, ref S[47], J.A());
Val add_168(Val g_173, Val m_174, double o_175) { Val x_176 = (Val)new Three.Mesh(g_173, m_174);
_ = J.M(f_167, N.add, ref S[48], x_176);
_ = J.Set(x_176, N.renderOrder, ref S[49], 21d);
_ = J.Set(J.Get(x_176, N.userData, ref S[51]), N.crisp, ref S[52], true);
_ = J.M(J.Get(self, N.fades, ref S[53]), N.push, ref S[54], J.A(m_174, o_175));
return x_176;
}
_ = J.Set(self, N.skin, ref S[56], wispMat_44((J.NN(out Val t5, J.GetK(WISP_SKIN2_46, kind_164)) ? t5 : J.Get(self, N.color, ref S[55])), sk_166));
_ = add_168(J.Get(S_165, N.body, ref S[57]), J.Get(self, N.skin, ref S[58]), 1d);
if (J.T(J.Get(S_165, N.extra, ref S[59]))) { _ = J.Set(self, N.trim, ref S[60], wispMat_44((Val)((J.Eq(kind_164, (Val)("terra")) ? 10147914d : 13170431d)), (J.Eq(kind_164, (Val)("terra")) ? J.O(L1, 4885034d, 14221210d, 0.2d, 0.03d) : J.O(L5, 6998250d, 0.05d))));
{ Arr t6 = J.It(J.Get(S_165, N.extra, ref S[61])); for (int it6 = 0; it6 < t6.n; it6++) { Val g_177 = t6.a[it6];
{ _ = add_168(g_177, J.Get(self, N.trim, ref S[62]), 1d);
} } }
}
Val em_169 = eyeM_48();
Val gm_170 = glintM_49();
Val bm_171 = blushM_50((J.Eq(kind_164, (Val)("tide")) ? 10128127d : (J.Eq(kind_164, (Val)("terra")) ? 14195322d : 16743018d)));
_ = J.Set(self, N.eyes, ref S[63], J.A());
{ Arr t7 = (kept81 ??= J.It(J.A((-1d), 1d))); for (int it7 = 0; it7 < t7.n; it7++) { Val s_178 = t7.a[it7];
{ Val e_179 = add_168(eyeG_47, em_169, 1d);
_ = J.M(J.Get(e_179, N.position, ref S[64]), N.set, ref S[65], (J.N(s_178) * 0.145d), (-0.06d), 0.365d);
_ = J.M(J.Get(e_179, N.scale, ref S[66]), N.set, ref S[67], 0.055d, 0.082d, 0.03d);
_ = J.Set(J.Get(e_179, N.rotation, ref S[69]), N.y, ref S[70], (J.N(s_178) * 0.35d));
_ = J.M(J.Get(self, N.eyes, ref S[71]), N.push, ref S[72], e_179);
Val g_180 = add_168(eyeG_47, gm_170, 1d);
_ = J.M(J.Get(g_180, N.position, ref S[73]), N.set, ref S[74], ((J.N(s_178) * 0.145d) - 0.018d), (-0.03d), 0.393d);
_ = J.M(J.Get(g_180, N.scale, ref S[75]), N.set, ref S[76], 0.02d, 0.024d, 0.01d);
_ = J.Set(g_180, N.renderOrder, ref S[77], 22d);
Val b_181 = add_168(eyeG_47, bm_171, 0.5d);
_ = J.M(J.Get(b_181, N.position, ref S[78]), N.set, ref S[79], (J.N(s_178) * 0.245d), (-0.155d), 0.318d);
_ = J.M(J.Get(b_181, N.scale, ref S[80]), N.set, ref S[81], 0.055d, 0.032d, 0.012d);
_ = J.Set(J.Get(b_181, N.rotation, ref S[83]), N.y, ref S[84], (J.N(s_178) * 0.65d));
} } }
Val mo_172 = add_168((Val)new Three.TorusGeometry(0.045d, 0.012d, 6d, 12d, Math.PI), em_169, 1d);
_ = J.M(J.Get(mo_172, N.position, ref S[85]), N.set, ref S[86], 0d, (-0.135d), 0.392d);
_ = J.Set(J.Get(mo_172, N.rotation, ref S[88]), N.z, ref S[89], Math.PI);
return default(Val);
}
public static Val Wisp_56_pose(Val self, Val dt_182, Val size_183, Val op_184, Val at_185) { Val f_186 = J.Get(self, N.face, ref S[90]);
Val p_187 = J.Get(J.Get(self, N.obj, ref S[91]), N.position, ref S[92]);
double yaw_188 = Lib.Atan2((J.Xn(at_185, ref S[93]) - J.Xn(p_187, ref S[94])), (J.Zn(at_185, ref S[95]) - J.Zn(p_187, ref S[96])));
double d_189 = (yaw_188 - J.N((J.NN(out Val t11, J.Get(self, N.yaw, ref S[97])) ? t11 : (Val)J.Set(self, N.yaw, ref S[98], yaw_188))));
_ = (d_189 = Lib.Atan2(Lib.Sin(d_189), Lib.Cos(d_189)));
_ = J.Set(self, N.yaw, ref S[100], (J.Gn(self, N.yaw, ref S[99]) + (d_189 * Lib.Min(1d, (J.N(dt_182) * 6d)))));
_ = J.M(J.Get(f_186, N.rotation, ref S[101]), N.set, ref S[102], (Lib.Sin((J.N(J.Get(self, N.t, ref S[103])) * 1.7d)) * 0.06d), J.Get(self, N.yaw, ref S[104]), (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[105])) * 2.1d)), J.Get(self, N.slot, ref S[106])))) * 0.1d));
double sq_190 = ((1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[107])) * 3.1d)) * 0.035d)) + (J.Gn(self, N.pulse, ref S[108]) * 0.12d));
_ = J.M(J.Get(f_186, N.scale, ref S[109]), N.set, ref S[110], (J.N(size_183) / Math.Sqrt(sq_190)), (J.N(size_183) * sq_190), (J.N(size_183) / Math.Sqrt(sq_190)));
_ = J.Set(f_186, N.visible, ref S[111], (J.N(op_184) > 0.02d));
double bl_191 = (((J.N(J.Get(self, N.t, ref S[113])) % 3.7d) < 0.12d) ? 0.12d : 0.88d);
{ Arr t12 = J.It(J.Get(self, N.eyes, ref S[114])); for (int it12 = 0; it12 < t12.n; it12++) { Val e_192 = t12.a[it12];
{ _ = J.Set(J.Get(e_192, N.scale, ref S[116]), N.y, ref S[117], (0.082d * bl_191));
} } }
{ Arr t14 = J.It(J.Get(self, N.fades, ref S[118])); for (int it14 = 0; it14 < t14.n; it14++) { Val m_193 = J.At(t14.a[it14], 0d);
Val o_194 = J.At(t14.a[it14], 1d);
{ if (J.T(J.Get(m_193, N.uniforms, ref S[119]))) { _ = J.Set(J.Get(J.Get(m_193, N.uniforms, ref S[122]), N.op, ref S[123]), N.value, ref S[124], (J.N(op_184) * J.N(o_194)));
_ = J.Set(J.Get(J.Get(m_193, N.uniforms, ref S[129]), N.t, ref S[130]), N.value, ref S[131], J.Add(J.Get(self, N.t, ref S[127]), (Val)((J.N(J.Get(self, N.slot, ref S[128])) * 3d))));
_ = J.Set(J.Get(J.Get(m_193, N.uniforms, ref S[135]), N.flash, ref S[136]), N.value, ref S[137], Lib.Min(1d, J.Gn(self, N.pulse, ref S[134])));
} else { _ = J.Set(m_193, N.opacity, ref S[138], (J.N(op_184) * J.N(o_194)));
}
} } }
return default(Val);
}
public static Val Wisp_56_fly(Val self) { _ = J.Set(self, N.pulse, ref S[139], 1d);
_ = J.Set(self, N.castT, ref S[140], CAST_T_53);
_ = J.Set(self, N.flying, ref S[141], false);
_ = J.Set(rest_54, N.t, ref S[142], 0d);
return default(Val);
}
public static Val Wisp_56_setEvolved(Val self, Val e_195) { if (J.Eq(e_195, J.Get(self, N.evo, ref S[143]))) { return default(Val);
}
_ = J.Set(self, N.evo, ref S[144], e_195);
if ((J.T(e_195) && !J.T(J.Get(self, N.ring, ref S[145])))) { Val mat_196 = (Val)new Three.MeshBasicMaterial(J.O(L6, J.Get(self, N.color, ref S[146]), true, 0.85d, Three.AdditiveBlending, false, false));
_ = J.Set(self, N.ring, ref S[147], (Val)new Three.Group());
_ = J.Set(J.Get(self, N.ring, ref S[149]), N.renderOrder, ref S[150], 22d);
Val a_197 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.62d, 0.05d, 6d, 28d), mat_196);
Val b_198 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.5d, 0.035d, 6d, 24d), mat_196);
_ = J.Set(J.Get(b_198, N.rotation, ref S[152]), N.x, ref S[153], 1.2d);
_ = J.M(J.Get(self, N.ring, ref S[154]), N.add, ref S[155], a_197, b_198);
_ = J.M(J.Get(self, N.obj, ref S[156]), N.add, ref S[157], J.Get(self, N.ring, ref S[158]));
_ = J.Set(self, N.halo, ref S[159], M_fx.glowSprite_24((Val)(16777215d), 1.6d, 0.35d));
_ = J.M(J.Get(self, N.obj, ref S[160]), N.add, ref S[161], J.Get(self, N.halo, ref S[162]));
}
if (J.T(J.Get(self, N.ring, ref S[163]))) { _ = J.Set(J.Get(self, N.ring, ref S[165]), N.visible, ref S[166], e_195);
_ = J.Set(J.Get(self, N.halo, ref S[168]), N.visible, ref S[169], e_195);
}
return default(Val);
}
public static Val Wisp_56_update(Val self, Val dt_199, Val G_200) { _ = J.Set(self, N.t, ref S[171], J.Add(J.Get(self, N.t, ref S[170]), dt_199));
_ = J.Set(self, N.pulse, ref S[173], Lib.Max(0d, (J.Gn(self, N.pulse, ref S[172]) - (J.N(dt_199) * 2d))));
if ((J.T(J.Get(self, N.ring, ref S[174])) && J.T(J.Get(self, N.evo, ref S[175])))) { _ = J.Set(J.Tmp(out Val t22, J.Get(J.Get(self, N.ring, ref S[176]), N.rotation, ref S[177])), N.y, ref S[179], (J.Yn(t22, ref S[178]) + (J.N(dt_199) * 2.2d)));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[183]), N.rotation, ref S[184]), N.z, ref S[185], (Lib.Sin(J.N(J.Get(self, N.t, ref S[182]))) * 0.4d));
}
Val p_201 = J.Get(J.Get(self, N.obj, ref S[186]), N.position, ref S[187]);
if (J.T(J.Get(self, N.friend, ref S[188]))) { _ = J.Set(J.Get(self, N.beam, ref S[190]), N.visible, ref S[191], false);
if (!J.T(J.Get(J.Get(J.Get(self, N.obj, ref S[192]), N.userData, ref S[193]), N.global, ref S[194]))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[197]), N.userData, ref S[198]), N.global, ref S[199], true);
_ = J.M(J.Get(self, N.obj, ref S[200]), N.traverse, ref S[201], J.F1((_8, x_215) => J.M(J.Get(x_215, N.layers, ref S[202]), N.set, ref S[203], 0d)));
}
Val pl_202 = J.Get(G_200, N.player, ref S[204]);
Val was_203 = (J.NN(out Val t26, J.Get(self, N.last, ref S[205])) ? t26 : (Val)J.Set(self, N.last, ref S[207], J.M(p_201, N.clone, ref S[206])));
Val F_204 = J.Get(J.Get(J.Get(pl_202, N.look, ref S[208]), N.flame, ref S[209]), N.g, ref S[210]);
Val tip_205 = J.M(tipV_52, N.copy, ref S[211], J.Get(F_204, N.position, ref S[212]));
if ((!J.T(J.Get(F_204, N.visible, ref S[213])) || (J.N(J.M(tip_205, N.distanceTo, ref S[216], J.Get(pl_202, N.pos, ref S[217]))) > 6d))) { _ = J.M(J.M(tip_205, N.copy, ref S[218], J.Get(pl_202, N.pos, ref S[219])), N.setY, ref S[220], (J.Yn(J.Get(pl_202, N.pos, ref S[221]), ref S[222]) + 1.6d));
}
if ((J.N(J.M(p_201, N.distanceTo, ref S[224], was_203)) > 0.02d)) { _ = J.Set(self, N.put, ref S[225], 0.3d);
} else { _ = J.Set(self, N.put, ref S[227], Lib.Max(0d, (J.N((J.T(out Val t27, J.Get(self, N.put, ref S[226])) ? t27 : (Val)(0d))) - J.N(dt_199))));
}
if ((J.Gn(self, N.pulse, ref S[229]) > 1.3d)) { _ = J.Set(self, N.showT, ref S[230], 3d);
} else { _ = J.Set(self, N.showT, ref S[232], Lib.Max(0d, (J.N((J.T(out Val t28, J.Get(self, N.showT, ref S[231])) ? t28 : (Val)(0d))) - J.N(dt_199))));
}
Val talk_206 = (J.T(out Val t29, (J.T(out Val t30, J.M(J.Get(G_200, N.ui, ref S[233]), N.dialogueActive, ref S[234])) ? t30 : (Val)(!!J.T(J.Get(G_200, N.camView, ref S[235]))))) ? t29 : (Val)(!!J.T(J.Get(G_200, N.cut, ref S[236]))));
Val want_207 = (J.T(out Val t31, (J.T(out Val t32, (J.T(out Val t33, (Val)(((J.N(J.Get(self, N.put, ref S[238])) > 0d) || (J.N(J.Get(self, N.showT, ref S[240])) > 0d)))) ? t33 : talk_206)) ? t32 : (Val)(J.Eq(J.Get(G_200, N.mode, ref S[241]), (Val)("title"))))) ? t31 : (Val)((J.N(calm_55(G_200, dt_199)) > 3.5d)));
Val n_208 = J.Get(self, N.slot, ref S[242]);
double near_209 = ((J.N(n_208) < 2d) ? 1.15d : 1.75d);
_ = J.Set(self, N.@out, ref S[245], (J.T(want_207) ? Lib.Min(1d, J.N(J.Add((J.T(out Val t35, J.Get(self, N.@out, ref S[243])) ? t35 : (Val)(0d)), (Val)((J.N(dt_199) * 1.6d))))) : Lib.Max(0d, (J.N((J.T(out Val t36, J.Get(self, N.@out, ref S[244])) ? t36 : (Val)(0d))) - (J.N(dt_199) * 4d)))));
Val see_210 = J.Get(self, N.@out, ref S[246]);
if ((J.Gn(self, N.castT, ref S[248]) > 0d)) { if (!J.T(J.Get(self, N.flying, ref S[249]))) { _ = J.Set(self, N.flying, ref S[250], true);
_ = J.M(J.Get(self, N.from, ref S[251]), N.copy, ref S[252], tip_205);
_ = J.M(J.M(J.Get(self, N.way, ref S[253]), N.copy, ref S[254], J.M(pl_202, N.facing, ref S[255])), N.setY, ref S[256], 0.05d);
}
_ = J.Set(self, N.castT, ref S[258], Lib.Max(0d, (J.Gn(self, N.castT, ref S[257]) - J.N(dt_199))));
double k_216 = (1d - (J.Gn(self, N.castT, ref S[259]) / CAST_T_53));
_ = J.M(J.M(p_201, N.copy, ref S[260], J.Get(self, N.from, ref S[261])), N.addScaledVector, ref S[262], J.Get(self, N.way, ref S[263]), (7d * (1d - ((1d - k_216) * (1d - k_216)))));
_ = (see_210 = (Val)(((1d - k_216) * (1d - (k_216 * 0.3d)))));
if ((J.Gn(self, N.castT, ref S[265]) <= 0d)) { _ = J.Set(self, N.flying, ref S[266], false);
}
} else if ((J.T(want_207) || (J.N(J.Get(self, N.@out, ref S[268])) > 0.02d))) { double cx_217 = (J.Xn(J.Get(pl_202, N.pos, ref S[269]), ref S[270]) - J.Xn((J.NN(out Val t37, J.Get(G_200, N.camPos, ref S[271])) ? t37 : J.Get(pl_202, N.pos, ref S[272])), ref S[273]));
double cz_218 = (J.Zn(J.Get(pl_202, N.pos, ref S[274]), ref S[275]) - J.Zn((J.NN(out Val t38, J.Get(G_200, N.camPos, ref S[276])) ? t38 : J.Get(pl_202, N.pos, ref S[277])), ref S[278]));
double d_219 = (J.T(out double t39, Lib.Hypot(cx_217, cz_218)) ? t39 : 1d);
double s_220 = ((J.T((J.N(n_208) % 2d)) ? (-1d) : 1d) * near_209);
_ = J.M(v3_37, N.copy, ref S[279], tip_205);
if (J.T(want_207)) { _ = J.M(v3_37, N.set, ref S[280], (J.Xn(J.Get(pl_202, N.pos, ref S[281]), ref S[282]) - ((cz_218 / d_219) * s_220)), ((J.Yn(J.Get(pl_202, N.pos, ref S[283]), ref S[284]) + ((J.N(n_208) < 2d) ? 1.25d : 0.7d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[285])) * 2.3d)) * 0.1d)), (J.Zn(J.Get(pl_202, N.pos, ref S[286]), ref S[287]) + ((cx_217 / d_219) * s_220)));
}
_ = J.M(p_201, N.lerp, ref S[288], v3_37, Lib.Min(1d, (J.N(dt_199) * (J.T(want_207) ? 5d : 14d))));
} else { _ = J.M(p_201, N.copy, ref S[289], tip_205);
}

_ = J.M(was_203, N.copy, ref S[290], p_201);
double fade_211 = (Lib.Min(1d, Lib.Max(0d, (((J.NN(out Val t40, J.Get(G_200, N.camDist, ref S[291])) ? J.N(t40) : 9d) - 3d) / 3d))) * J.N(see_210));
double fs_212 = ((0.42d * (1d + (J.Gn(self, N.pulse, ref S[292]) * 0.5d))) * (0.3d + (0.7d * J.N(see_210))));
bool back_213 = ((J.N(J.Add(J.Get(self, N.t, ref S[295]), (Val)((J.N(J.Get(self, N.slot, ref S[296])) * 2.3d)))) % 9d) < 1.8d);
double fy_214 = J.Gn(pl_202, N.yaw, ref S[297]);
if (back_213) { _ = J.M(lookV_51, N.copy, ref S[298], (J.NN(out Val t41, J.Get(G_200, N.camPos, ref S[299])) ? t41 : J.Get(pl_202, N.pos, ref S[300])));
} else { _ = J.M(lookV_51, N.set, ref S[301], (J.Xn(p_201, ref S[302]) + (Lib.Sin(fy_214) * 4d)), J.Y(p_201, ref S[303]), (J.Zn(p_201, ref S[304]) + (Lib.Cos(fy_214) * 4d)));
}
_ = J.M(self, N.pose, ref S[305], dt_199, (fs_212 * 1.12d), fade_211, lookV_51);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[306]), N.scale, ref S[307]), N.setScalar, ref S[308], ((J.T(J.Get(self, N.evo, ref S[309])) ? 1.7d : 1.3d) + (J.Gn(self, N.pulse, ref S[310]) * 2.2d)));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[314]), N.material, ref S[315]), N.opacity, ref S[316], ((0.28d + (J.Gn(self, N.pulse, ref S[313]) * 0.45d)) * fade_211));
if ((J.T(J.Get(self, N.ring, ref S[317])) && J.T(J.Get(self, N.evo, ref S[318])))) { _ = J.M(J.Get(J.Get(self, N.ring, ref S[319]), N.scale, ref S[320]), N.setScalar, ref S[321], (0.42d * (1d + (J.Gn(self, N.pulse, ref S[322]) * 0.4d))));
_ = J.Set(J.Get(J.At(J.Get(J.Get(self, N.ring, ref S[327]), N.children, ref S[328]), 0d), N.material, ref S[329]), N.opacity, ref S[330], ((0.45d + (J.Gn(self, N.pulse, ref S[326]) * 0.3d)) * fade_211));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[331]), N.scale, ref S[332]), N.setScalar, ref S[333], 0.9d);
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[336]), N.material, ref S[337]), N.opacity, ref S[338], (0.12d * fade_211));
}
if (((J.N(see_210) > 0.3d) && (Lib.Random() < (J.N(dt_199) * (J.T(J.Get(self, N.flying, ref S[340])) ? 40d : 2.5d))))) { _ = M_fx.spawn_19(p_201, J.O(L7, ((Lib.Random() - 0.5d) * 0.3d), 0.3d, ((Lib.Random() - 0.5d) * 0.3d)), J.O(L8, J.Get(self, N.color, ref S[341]), 0.5d, 0.12d));
}
return default(Val);
}
_ = J.M(self, N.pose, ref S[342], dt_199, (1.15d * (1d + (J.Gn(self, N.pulse, ref S[343]) * 0.4d))), 1d, (J.T(J.Get(G_200, N.player, ref S[344])) ? J.Get(J.Get(G_200, N.player, ref S[345]), N.pos, ref S[346]) : p_201));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[347]), N.scale, ref S[348]), N.setScalar, ref S[349], ((3.2d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[350])) * 3d)) * 0.3d)) + (J.Gn(self, N.pulse, ref S[351]) * 3d)));
_ = J.Set(p_201, N.y, ref S[355], (J.Yn(J.Get(self, N.home, ref S[352]), ref S[353]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[354])) * 1.6d)) * 0.3d)));
if ((Lib.Random() < (J.N(dt_199) * 9d))) { _ = M_fx.spawn_19(p_201, J.O(L7, ((Lib.Random() - 0.5d) * 0.6d), (0.5d + (Lib.Random() * 0.5d)), ((Lib.Random() - 0.5d) * 0.6d)), J.O(L8, J.Get(self, N.color, ref S[356]), 0.7d, 0.2d));
}
return default(Val);
}
public static Val Motes_58_ctor(Val self, Val scene_221) { _ = J.Set(self, N.pos, ref S[358], J.M(Lib.New_Float32Array((MOTE_CAP_57 * 3d)), N.fill, ref S[357], (-9999d)));
_ = J.Set(self, N.@base, ref S[359], J.A());
_ = J.Set(self, N.alive, ref S[360], Lib.New_Uint8Array(MOTE_CAP_57));
_ = J.Set(self, N.count, ref S[361], 0d);
_ = J.Set(self, N.vy, ref S[362], Lib.New_Float32Array(MOTE_CAP_57));
_ = J.Set(self, N.fixedCount, ref S[363], 0d);
_ = J.Set(self, N.lv, ref S[364], J.A());
Val geo_222 = (Val)new Three.BufferGeometry();
_ = J.M(geo_222, N.setAttribute, ref S[365], "position", (Val)new Three.BufferAttribute(J.Get(self, N.pos, ref S[366]), 3d));
_ = J.Set(self, N.points, ref S[368], (Val)new Three.Points(geo_222, (Val)new Three.PointsMaterial(J.O(L9, J.Get(M_fx.GLOW_15, N.tex, ref S[367]), 16773288d, 1.15d, true, Three.AdditiveBlending, false, false, true))));
_ = J.Set(J.Get(self, N.points, ref S[370]), N.frustumCulled, ref S[371], false);
_ = J.Set(J.Get(J.Get(self, N.points, ref S[374]), N.userData, ref S[375]), N.global, ref S[376], true);
_ = J.Set(J.Get(self, N.points, ref S[378]), N.renderOrder, ref S[379], 19d);
_ = J.M(scene_221, N.add, ref S[380], J.Get(self, N.points, ref S[381]));
return default(Val);
}
public static Val Motes_58_add(Val self, Val p_223, Val p10_1) { Val fixed_224 = J.Def(p10_1) ? p10_1 : (Val)(true);
Val i_225 = J.Get(self, N.count, ref S[382]);
if ((J.N(i_225) >= MOTE_CAP_57)) { _ = (i_225 = J.Add(J.Get(self, N.fixedCount, ref S[383]), (Val)(Math.Floor((Lib.Random() * (MOTE_CAP_57 - J.N(J.Get(self, N.fixedCount, ref S[384]))))))));
} else { _ = (J.N(J.Set(self, N.count, ref S[386], J.N(J.Get(self, N.count, ref S[385])) + 1d)) - 1d);
}
_ = J.SetK(J.Get(self, N.@base, ref S[389]), i_225, J.M(p_223, N.clone, ref S[388]));
_ = J.SetK(J.Get(self, N.lv, ref S[393]), i_225, M_world.levelAt_136(J.Xn(p_223, ref S[391]), J.Zn(p_223, ref S[392]), 40d));
_ = J.SetK(J.Get(self, N.alive, ref S[395]), i_225, 1d);
_ = J.SetK(J.Get(self, N.vy, ref S[397]), i_225, (J.T(fixed_224) ? 0d : 6d));
_ = J.M(J.Get(self, N.pos, ref S[398]), N.set, ref S[399], J.A(J.X(p_223, ref S[400]), J.Y(p_223, ref S[401]), J.Z(p_223, ref S[402])), (J.N(i_225) * 3d));
if (J.T(fixed_224)) { _ = J.Set(self, N.fixedCount, ref S[404], J.Get(self, N.count, ref S[403]));
}
return i_225;
}
public static Val Motes_58_update(Val self, Val dt_226, Val G_227) { Val pl_228 = J.Get(J.Get(G_227, N.player, ref S[405]), N.pos, ref S[406]);
double got_229 = 0d;
{ double i_230 = 0d;
for (; (i_230 < J.N(J.Get(self, N.count, ref S[408]))); i_230++) { { if (!J.T(J.At(J.Get(self, N.alive, ref S[409]), i_230))) { continue;
}
Val b_231 = J.At(J.Get(self, N.@base, ref S[410]), i_230);
if (!J.Eq(J.At(J.Get(self, N.vy, ref S[411]), i_230), (Val)(0d))) { _ = J.SetK(J.Tmp(out Val t52, J.Get(self, N.vy, ref S[412])), i_230, (J.N(J.GetK(t52, i_230)) - (20d * J.N(dt_226))));
_ = J.Set(b_231, N.y, ref S[415], (J.Yn(b_231, ref S[413]) + (J.N(J.At(J.Get(self, N.vy, ref S[414]), i_230)) * J.N(dt_226))));
double gy_238 = (M_world.groundAt_145(J.Xn(b_231, ref S[416]), J.Zn(b_231, ref S[417]), (J.Yn(b_231, ref S[418]) + 2d)) + 0.9d);
if ((J.Yn(b_231, ref S[420]) < gy_238)) { _ = J.Set(b_231, N.y, ref S[421], gy_238);
_ = J.SetK(J.Get(self, N.vy, ref S[423]), i_230, 0d);
}
}
double dx_232 = (J.Xn(pl_228, ref S[424]) - J.Xn(b_231, ref S[425]));
double dy_233 = ((J.Yn(pl_228, ref S[426]) + 1d) - J.Yn(b_231, ref S[427]));
double dz_234 = (J.Zn(pl_228, ref S[428]) - J.Zn(b_231, ref S[429]));
double d_235 = Math.Sqrt((((dx_232 * dx_232) + (dy_233 * dy_233)) + (dz_234 * dz_234)));
if ((d_235 < 1.5d)) { _ = J.SetK(J.Get(self, N.alive, ref S[431]), i_230, 0d);
_ = J.SetK(J.Get(self, N.pos, ref S[433]), ((i_230 * 3d) + 1d), (-9999d));
got_229++;
_ = M_fx.burst_22(b_231, J.O(L10, 6d, 16773288d, 2.5d, 0.4d, 0.3d));
if ((i_230 < J.N(J.Get(self, N.fixedCount, ref S[435])))) { _ = J.SetK(J.Get(J.Get(G_227, N.state, ref S[438]), N.motesTaken, ref S[439]), i_230, 1d);
}
continue;
}
double mr_236 = (J.NN(out Val t57, J.Get(G_227, N.magnet, ref S[440])) ? J.N(t57) : 4.6d);
if ((d_235 < mr_236)) { double s_239 = ((((1d - (d_235 / mr_236)) * 22d) * J.N(dt_226)) / d_235);
_ = J.Set(b_231, N.x, ref S[442], (J.Xn(b_231, ref S[441]) + (dx_232 * s_239)));
_ = J.Set(b_231, N.y, ref S[444], (J.Yn(b_231, ref S[443]) + (dy_233 * s_239)));
_ = J.Set(b_231, N.z, ref S[446], (J.Zn(b_231, ref S[445]) + (dz_234 * s_239)));
}
Val lv_237 = J.At(J.Get(self, N.lv, ref S[447]), i_230);
if (((J.T(lv_237) && J.T(J.Get(G_227, N.seen, ref S[448]))) && !J.T(J.M(J.Get(G_227, N.seen, ref S[449]), N.has, ref S[450], lv_237)))) { _ = J.SetK(J.Get(self, N.pos, ref S[452]), ((i_230 * 3d) + 1d), (-9999d));
continue;
}
_ = J.SetK(J.Get(self, N.pos, ref S[455]), (i_230 * 3d), J.X(b_231, ref S[454]));
_ = J.SetK(J.Get(self, N.pos, ref S[459]), ((i_230 * 3d) + 1d), (J.Yn(b_231, ref S[457]) + (Lib.Sin(((J.N(J.Get(G_227, N.time, ref S[458])) * 2.4d) + i_230)) * 0.18d)));
_ = J.SetK(J.Get(self, N.pos, ref S[462]), ((i_230 * 3d) + 2d), J.Z(b_231, ref S[461]));
} } }
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.points, ref S[467]), N.geometry, ref S[468]), N.attributes, ref S[469]), N.position, ref S[470]), N.needsUpdate, ref S[471], true);
if (J.T(got_229)) { _ = J.M(G_227, N.addMotes, ref S[472], got_229);
}
return default(Val);
}
public static Val Motes_58_kill(Val self, Val i_240) { _ = J.SetK(J.Get(self, N.alive, ref S[474]), i_240, 0d);
_ = J.SetK(J.Get(self, N.pos, ref S[476]), ((J.N(i_240) * 3d) + 1d), (-9999d));
return default(Val);
}
public static Val Brazier_59_ctor(Val self, Val id_241, Val pos_242, Val scene_243) { Val g_244 = default(Val);
_ = J.Set(self, N.id, ref S[477], id_241);
_ = J.Set(self, N.pos, ref S[479], J.M(pos_242, N.clone, ref S[478]));
_ = J.Set(self, N.lit, ref S[480], false);
_ = J.Set(self, N.t, ref S[481], 0d);
_ = J.Set(self, N.grow, ref S[482], 0d);
g_244 = (Val)new Three.Group();
_ = J.M(J.Get(g_244, N.position, ref S[483]), N.copy, ref S[484], pos_242);
Val stone_245 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 9209748d)));
Val dark_246 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 4867672d)));
Val add_247(Val geo_248, Val mat_249, double y_250) { Val m_251 = (Val)new Three.Mesh(geo_248, mat_249);
_ = J.Set(J.Get(m_251, N.position, ref S[486]), N.y, ref S[487], y_250);
_ = J.Set(m_251, N.castShadow, ref S[488], true);
_ = J.Set(m_251, N.receiveShadow, ref S[489], true);
_ = J.M(g_244, N.add, ref S[490], m_251);
return m_251;
}
_ = add_247((Val)new Three.CylinderGeometry(1.1d, 1.35d, 0.5d, 8d), stone_245, 0.25d);
_ = add_247((Val)new Three.CylinderGeometry(0.42d, 0.62d, 1.5d, 8d), stone_245, 1.2d);
_ = add_247((Val)new Three.CylinderGeometry(1.05d, 0.5d, 0.6d, 10d), dark_246, 2.2d);
_ = J.Set(self, N.coal, ref S[491], add_247((Val)new Three.CylinderGeometry(0.9d, 0.9d, 0.12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L11, 1907494d)), 2.5d));
_ = J.Set(J.Get(self, N.coal, ref S[493]), N.castShadow, ref S[494], false);
_ = J.Set(self, N.flame, ref S[495], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[498]), N.position, ref S[499]), N.y, ref S[500], 3.2d);
_ = J.M(g_244, N.add, ref S[501], J.Get(self, N.flame, ref S[502]));
_ = J.Set(self, N.halo, ref S[503], M_fx.glowSprite_24((Val)(16742954d), 0.01d, 0.35d));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[506]), N.position, ref S[507]), N.y, ref S[508], 3d);
_ = J.M(g_244, N.add, ref S[509], J.Get(self, N.halo, ref S[510]));
_ = J.Set(self, N.beacon, ref S[511], beacon_41(12568806d));
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[514]), N.position, ref S[515]), N.y, ref S[516], 3d);
_ = J.M(g_244, N.add, ref S[517], J.Get(self, N.beacon, ref S[518]));
_ = J.M(scene_243, N.add, ref S[519], g_244);
_ = J.Set(self, N.obj, ref S[520], g_244);
_ = J.Set(self, N.top, ref S[524], J.M(J.M(pos_242, N.clone, ref S[521]), N.setY, ref S[522], (J.Yn(pos_242, ref S[523]) + 2.6d)));
_ = J.M(M_world.colliders_155, N.push, ref S[525], J.O(L12, J.X(pos_242, ref S[526]), J.Z(pos_242, ref S[527]), 1d, (J.Yn(pos_242, ref S[528]) + 2.4d)));
return default(Val);
}
public static Val Brazier_59_light(Val self, Val G_252, Val p15_1) { Val quiet_253 = J.Def(p15_1) ? p15_1 : (Val)(false);
if (J.T(J.Get(self, N.lit, ref S[529]))) { return default(Val);
}
_ = J.Set(self, N.lit, ref S[530], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.coal, ref S[531]), N.material, ref S[532]), N.color, ref S[533]), N.set, ref S[534], 16762730d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[535]), N.material, ref S[536]), N.color, ref S[537]), N.set, ref S[538], 16756816d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[541]), N.material, ref S[542]), N.opacity, ref S[543], 0.22d);
if (!J.T(quiet_253)) { _ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[544]), J.O(L13, 50d, 16756832d, 8d, 1.2d, 0.5d, 3d));
_ = J.M(G_252, N.onBrazier, ref S[545], self);
} else { _ = J.Set(self, N.grow, ref S[546], 1d);
}
return default(Val);
}
public static Val Brazier_59_kindle(Val self, Val G_254, Val q_255) { _ = J.M(self, N.light, ref S[547], G_254, q_255);
return default(Val);
}
public static Val Brazier_59_snuff(Val self) { if (!J.T(J.Get(self, N.lit, ref S[548]))) { return default(Val);
}
_ = J.Set(self, N.lit, ref S[549], false);
_ = J.Set(self, N.grow, ref S[550], 0d);
_ = J.M(J.Get(J.Get(J.Get(self, N.coal, ref S[551]), N.material, ref S[552]), N.color, ref S[553]), N.set, ref S[554], 1907494d);
_ = J.M(J.Get(J.Get(self, N.flame, ref S[555]), N.scale, ref S[556]), N.setScalar, ref S[557], 0.01d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[558]), N.scale, ref S[559]), N.setScalar, ref S[560], 0.01d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[561]), N.material, ref S[562]), N.color, ref S[563]), N.set, ref S[564], 12568806d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[567]), N.material, ref S[568]), N.opacity, ref S[569], 0.1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[570]), J.O(L13, 20d, 9079450d, 3d, 0.8d, 0.5d, 2d));
return default(Val);
}
public static Val Brazier_59_update(Val self, Val dt_256, Val G_257) { if (!J.T(J.Get(self, N.lit, ref S[571]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[573], J.Add(J.Get(self, N.t, ref S[572]), dt_256));
_ = J.Set(self, N.grow, ref S[575], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[574]), (Val)((J.N(dt_256) * 0.45d))))));
double f_258 = ((1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[576])) * 13d)) * 0.12d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[577])) * 7.3d)) * 0.1d));
_ = J.M(J.Get(J.Get(self, N.flame, ref S[578]), N.scale, ref S[579]), N.set, ref S[580], (2.6d * f_258), (3.6d * f_258), 1d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[581]), N.scale, ref S[582]), N.setScalar, ref S[583], (11d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[584])) * 3d)) * 0.8d)));
if ((Lib.Random() < (J.N(dt_256) * 26d))) { _ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[585], (J.Xn(J.Get(self, N.top, ref S[586]), ref S[587]) + ((Lib.Random() - 0.5d) * 0.9d)), J.Y(J.Get(self, N.top, ref S[588]), ref S[589]), (J.Zn(J.Get(self, N.top, ref S[590]), ref S[591]) + ((Lib.Random() - 0.5d) * 0.9d))), J.O(L7, ((Lib.Random() - 0.5d) * 0.5d), (2.2d + (Lib.Random() * 2d)), ((Lib.Random() - 0.5d) * 0.5d)), J.O(L14, ((Lib.Random() < 0.5d) ? 16753212d : 16769162d), 0.9d, 0.45d, 0.6d));
}
return default(Val);
}
public static Val Brazier_59_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[592])) ? (17d * (1d - Lib.Pow((1d - J.N(J.Get(self, N.grow, ref S[593]))), 3d))) : 0d));
}
public static Val Vent_60_ctor(Val self, Val pos_259, Val height_260, Val scene_261, Val p20_3, Val p20_4) { Val always_262 = J.Def(p20_3) ? p20_3 : (Val)(true);
Val hot_263 = J.Def(p20_4) ? p20_4 : (Val)(false);
_ = J.Set(self, N.pos, ref S[595], J.M(pos_259, N.clone, ref S[594]));
_ = J.Set(self, N.h, ref S[596], height_260);
_ = J.Set(self, N.always, ref S[597], always_262);
_ = J.Set(self, N.timer, ref S[598], 0d);
_ = J.Set(self, N.on, ref S[599], always_262);
_ = J.Set(self, N.hot, ref S[600], hot_263);
Val ring_264 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(2.3d, 0.35d, 6d, 14d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, (J.T(hot_263) ? 3814464d : 9209748d)))));
if (J.T(hot_263)) { Val core_265 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(2d, 14d), N.rotateX, ref S[601], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L11, (Val)new Three.Color(1.6d, 0.55d, 0.18d))));
_ = J.Set(J.Tmp(out Val t72, J.M(J.Get(core_265, N.position, ref S[602]), N.copy, ref S[603], pos_259)), N.y, ref S[605], (J.Yn(t72, ref S[604]) + 0.12d));
_ = J.M(scene_261, N.add, ref S[606], core_265);
}
_ = J.Set(J.Get(ring_264, N.rotation, ref S[608]), N.x, ref S[609], (Math.PI / 2d));
_ = J.Set(J.Tmp(out Val t74, J.M(J.Get(ring_264, N.position, ref S[610]), N.copy, ref S[611], pos_259)), N.y, ref S[613], (J.Yn(t74, ref S[612]) + 0.2d));
_ = J.Set(ring_264, N.receiveShadow, ref S[614], true);
_ = J.M(scene_261, N.add, ref S[615], ring_264);
return default(Val);
}
public static Val Vent_60_update(Val self, Val dt_266, Val G_267) { if (!J.T(J.Get(self, N.always, ref S[616]))) { _ = J.Set(self, N.timer, ref S[618], Lib.Max(0d, (J.Gn(self, N.timer, ref S[617]) - J.N(dt_266))));
_ = J.Set(self, N.on, ref S[621], (J.Gn(self, N.timer, ref S[620]) > 0d));
}
Val p_268 = J.Get(self, N.pos, ref S[622]);
Val pl_269 = J.Get(G_267, N.player, ref S[623]);
bool near_270 = (Lib.Hypot((J.Xn(J.Get(pl_269, N.pos, ref S[630]), ref S[631]) - J.Xn(p_268, ref S[632])), (J.Zn(J.Get(pl_269, N.pos, ref S[633]), ref S[634]) - J.Zn(p_268, ref S[635]))) < 70d);
if (!J.T(J.Get(self, N.on, ref S[636]))) { if ((near_270 && (Lib.Random() < (J.N(dt_266) * 3d)))) { _ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[637], (J.Xn(p_268, ref S[638]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_268, ref S[639]) + 0.3d), (J.Zn(p_268, ref S[640]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L7, 0d, 0.8d, 0d), J.O(L8, 10134712d, 0.8d, 0.2d));
}
return default(Val);
}
if (near_270) { { double k_271 = 0d;
for (; (k_271 < 2d); k_271++) { { double a_272 = (Lib.Random() * 6.283d);
double r_273 = (Lib.Random() * 2.2d);
_ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[641], (J.Xn(p_268, ref S[642]) + (Lib.Cos(a_272) * r_273)), (J.Yn(p_268, ref S[643]) + (Lib.Random() * J.N(J.Get(self, N.h, ref S[644])))), (J.Zn(p_268, ref S[645]) + (Lib.Sin(a_272) * r_273))), J.O(L7, ((-Lib.Sin(a_272)) * 1.5d), (9d + (Lib.Random() * 5d)), (Lib.Cos(a_272) * 1.5d)), J.O(L14, (J.T(J.Get(self, N.hot, ref S[646])) ? ((Lib.Random() < 0.5d) ? 16751178d : 16765066d) : 14678783d), 0.7d, 0.32d, 0.3d));
} } }
}
if ((((Lib.Hypot((J.Xn(J.Get(pl_269, N.pos, ref S[653]), ref S[654]) - J.Xn(p_268, ref S[655])), (J.Zn(J.Get(pl_269, N.pos, ref S[656]), ref S[657]) - J.Zn(p_268, ref S[658]))) < 2.9d) && (J.Yn(J.Get(pl_269, N.pos, ref S[662]), ref S[663]) > (J.Yn(p_268, ref S[664]) - 1d))) && (J.Yn(J.Get(pl_269, N.pos, ref S[669]), ref S[670]) < J.N(J.Add(J.Y(p_268, ref S[671]), J.Get(self, N.h, ref S[672])))))) { _ = J.Set(pl_269, N.lift, ref S[674], Lib.Max(J.N(J.Get(pl_269, N.lift, ref S[673])), 14d));
if (J.T(J.Get(pl_269, N.grounded, ref S[675]))) { _ = J.Set(J.Get(pl_269, N.vel, ref S[677]), N.y, ref S[678], 9d);
_ = J.Set(pl_269, N.grounded, ref S[679], false);
_ = J.Set(pl_269, N.standingOn, ref S[680], Val.Null);
}
_ = J.Set(pl_269, N.launched, ref S[681], true);
}
return default(Val);
}
public static Val Lantern_61_ctor(Val self, Val id_274, Val pos_275, Val scene_276) { _ = J.Set(self, N.id, ref S[682], id_274);
_ = J.Set(self, N.minor, ref S[683], true);
_ = J.Set(self, N.pos, ref S[685], J.M(pos_275, N.clone, ref S[684]));
_ = J.Set(self, N.lit, ref S[686], false);
_ = J.Set(self, N.life, ref S[687], 0d);
_ = J.Set(self, N.grow, ref S[688], 0d);
_ = J.Set(self, N.t, ref S[689], (Lib.Random() * 9d));
Val g_277 = (Val)new Three.Group();
_ = J.M(J.Get(g_277, N.position, ref S[690]), N.copy, ref S[691], pos_275);
Val iron_278 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 4867672d)));
Val post_279 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.12d, 0.18d, 2.6d, 6d), iron_278);
_ = J.Set(J.Get(post_279, N.position, ref S[693]), N.y, ref S[694], 1.3d);
_ = J.Set(post_279, N.castShadow, ref S[695], true);
_ = J.M(g_277, N.add, ref S[696], post_279);
_ = J.Set(self, N.glass, ref S[697], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.6d, 0.75d, 0.6d), (Val)new Three.MeshBasicMaterial(J.O(L11, 1907494d))));
_ = J.Set(J.Get(J.Get(self, N.glass, ref S[700]), N.position, ref S[701]), N.y, ref S[702], 2.9d);
_ = J.M(g_277, N.add, ref S[703], J.Get(self, N.glass, ref S[704]));
Val cap_280 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.55d, 0.4d, 4d), iron_278);
_ = J.Set(J.Get(cap_280, N.position, ref S[706]), N.y, ref S[707], 3.45d);
_ = J.Set(J.Get(cap_280, N.rotation, ref S[709]), N.y, ref S[710], (Math.PI / 4d));
_ = J.M(g_277, N.add, ref S[711], cap_280);
_ = J.Set(self, N.halo, ref S[712], M_fx.glowSprite_24((Val)(16756816d), 0.01d, 0.55d));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[715]), N.position, ref S[716]), N.y, ref S[717], 2.9d);
_ = J.M(g_277, N.add, ref S[718], J.Get(self, N.halo, ref S[719]));
_ = J.M(scene_276, N.add, ref S[720], g_277);
_ = J.Set(self, N.obj, ref S[721], g_277);
_ = J.Set(self, N.top, ref S[725], J.M(J.M(pos_275, N.clone, ref S[722]), N.setY, ref S[723], (J.Yn(pos_275, ref S[724]) + 2.9d)));
_ = J.M(M_world.colliders_155, N.push, ref S[726], J.O(L12, J.X(pos_275, ref S[727]), J.Z(pos_275, ref S[728]), 0.35d, (J.Yn(pos_275, ref S[729]) + 3.4d)));
return default(Val);
}
public static Val Lantern_61_light(Val self, Val G_281, Val p23_1) { Val quiet_282 = J.Def(p23_1) ? p23_1 : (Val)(false);
Val was_283 = J.Get(self, N.lit, ref S[730]);
_ = J.Set(self, N.lit, ref S[731], true);
_ = J.Set(self, N.life, ref S[732], 34d);
_ = J.M(J.Get(J.Get(J.Get(self, N.glass, ref S[733]), N.material, ref S[734]), N.color, ref S[735]), N.set, ref S[736], 16765562d);
if ((!J.T(was_283) && !J.T(quiet_282))) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[737]), J.O(L10, 16d, 16756832d, 4d, 0.6d, 0.4d));
_ = J.M(G_281, N.hintOnce, ref S[738], "lantern", "Lanterns burn down after a while. Light the next one before the dark closes in.", 8d);
}
return default(Val);
}
public static Val Lantern_61_kindle(Val self, Val G_284, Val q_285) { _ = J.M(self, N.light, ref S[739], G_284, q_285);
return default(Val);
}
public static Val Lantern_61_snuff(Val self) { _ = J.Set(self, N.lit, ref S[740], false);
_ = J.Set(self, N.grow, ref S[741], 0d);
_ = J.M(J.Get(J.Get(J.Get(self, N.glass, ref S[742]), N.material, ref S[743]), N.color, ref S[744]), N.set, ref S[745], 1907494d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[746]), N.scale, ref S[747]), N.setScalar, ref S[748], 0.01d);
return default(Val);
}
public static Val Lantern_61_update(Val self, Val dt_286) { if ((J.T(J.Get(self, N.eternal, ref S[749])) && !J.T(J.Get(self, N.lit, ref S[750])))) { _ = J.M(self, N.light, ref S[751], Val.Null, true);
}
if (!J.T(J.Get(self, N.lit, ref S[752]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[754], J.Add(J.Get(self, N.t, ref S[753]), dt_286));
_ = J.Set(self, N.life, ref S[757], (J.Gn(self, N.life, ref S[755]) - J.N((J.T(J.Get(self, N.eternal, ref S[756])) ? (Val)(0d) : dt_286))));
_ = J.Set(self, N.grow, ref S[759], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[758]), (Val)((J.N(dt_286) * 1.2d))))));
bool low_287 = (J.Gn(self, N.life, ref S[761]) < 7d);
double f_288 = (low_287 ? (0.55d + (0.45d * Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[762])) * 9d))))) : 1d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[763]), N.scale, ref S[764]), N.setScalar, ref S[765], ((6d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[766])) * 4d)) * 0.4d)) * f_288));
_ = J.M(J.Get(J.Get(J.Get(self, N.glass, ref S[767]), N.material, ref S[768]), N.color, ref S[769]), N.setHex, ref S[770], ((low_287 && (f_288 < 0.75d)) ? 11565626d : 16765562d));
if ((J.Gn(self, N.life, ref S[772]) <= 0d)) { _ = J.M(self, N.snuff, ref S[773]);
}
return default(Val);
}
public static Val Lantern_61_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[774])) ? ((10.5d * J.N(J.Get(self, N.grow, ref S[775]))) * ((J.Gn(self, N.life, ref S[777]) < 4d) ? (0.5d + (J.Gn(self, N.life, ref S[778]) / 8d)) : 1d)) : 0d));
}
public static Val Sparkling_64_ctor(Val self, Val id_294, Val isle_295, Val pos_296, Val scene_297) { _ = J.Set(self, N.id, ref S[779], id_294);
_ = J.Set(self, N.isle, ref S[780], isle_295);
_ = J.Set(self, N.pos, ref S[782], J.M(pos_296, N.clone, ref S[781]));
_ = J.Set(self, N.taken, ref S[783], false);
_ = J.Set(self, N.t, ref S[784], (Lib.Random() * 9d));
_ = J.Set(self, N.tw, ref S[785], (Lib.Random() * 2d));
_ = J.Set(self, N.obj, ref S[786], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.obj, ref S[787]), N.position, ref S[788]), N.copy, ref S[789], pos_296);
_ = J.M(J.Get(self, N.obj, ref S[790]), N.add, ref S[791], M_fx.glowSprite_24((Val)(16759008d), 2.2d, 0.8d));
Val face_298 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L15, (J.T(out Val t81, sparkTex_63) ? t81 : (sparkTex_63 = sparkTexture_62())), true, false, false)));
_ = J.M(J.Get(face_298, N.scale, ref S[792]), N.setScalar, ref S[793], 0.5d);
_ = J.Set(face_298, N.renderOrder, ref S[794], 21d);
_ = J.M(J.Get(self, N.obj, ref S[795]), N.add, ref S[796], face_298);
_ = J.M(scene_297, N.add, ref S[797], J.Get(self, N.obj, ref S[798]));
return default(Val);
}
public static Val Sparkling_64_take(Val self) { _ = J.Set(self, N.taken, ref S[799], true);
_ = J.Set(J.Get(self, N.obj, ref S[801]), N.visible, ref S[802], false);
return default(Val);
}
public static Val Sparkling_64_update(Val self, Val dt_299, Val G_300) { if (J.T(J.Get(self, N.taken, ref S[803]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[805], J.Add(J.Get(self, N.t, ref S[804]), dt_299));
Val p_301 = J.Get(J.Get(self, N.obj, ref S[806]), N.position, ref S[807]);
_ = J.Set(p_301, N.y, ref S[811], (J.Yn(J.Get(self, N.pos, ref S[808]), ref S[809]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[810])) * 2.1d)) * 0.25d)));
_ = J.Set(p_301, N.x, ref S[815], (J.Xn(J.Get(self, N.pos, ref S[812]), ref S[813]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[814])) * 0.9d)) * 0.3d)));
Val pl_302 = J.Get(J.Get(G_300, N.player, ref S[816]), N.pos, ref S[817]);
double d_303 = Lib.Hypot((J.Xn(pl_302, ref S[818]) - J.Xn(p_301, ref S[819])), ((J.Yn(pl_302, ref S[820]) + 1d) - J.Yn(p_301, ref S[821])), (J.Zn(pl_302, ref S[822]) - J.Zn(p_301, ref S[823])));
if ((d_303 < 1.9d)) { _ = J.M(G_300, N.onSpark, ref S[824], self);
return default(Val);
}
if ((d_303 < 22d)) { if ((Lib.Random() < (J.N(dt_299) * 6d))) { _ = M_fx.spawn_19(p_301, J.O(L7, (Lib.Random() - 0.5d), 0.8d, (Lib.Random() - 0.5d)), J.O(L8, 16763110d, 0.8d, 0.2d));
}
if ((J.Set(self, N.tw, ref S[828], (J.Gn(self, N.tw, ref S[827]) - J.N(dt_299))) <= 0d)) { _ = J.Set(self, N.tw, ref S[829], (1.2d + (d_303 * 0.12d)));
_ = M_audio.sfx_20((Val)("twinkle"), (1d - (d_303 / 22d)));
}
}
return default(Val);
}
public static Val Spring_65_ctor(Val self, Val id_304, Val pos_305, Val scene_306) { _ = J.Set(self, N.id, ref S[830], id_304);
_ = J.Set(self, N.pos, ref S[832], J.M(pos_305, N.clone, ref S[831]));
_ = J.Set(self, N.lit, ref S[833], false);
_ = J.Set(self, N.t, ref S[834], 0d);
_ = J.Set(self, N.grow, ref S[835], 0d);
Val g_307 = (Val)new Three.Group();
_ = J.M(J.Get(g_307, N.position, ref S[836]), N.copy, ref S[837], pos_305);
Val stone_308 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 9209748d)));
Val rim_309 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.5d, 0.42d, 7d, 14d), stone_308);
_ = J.Set(J.Get(rim_309, N.rotation, ref S[839]), N.x, ref S[840], (Math.PI / 2d));
_ = J.Set(J.Get(rim_309, N.position, ref S[842]), N.y, ref S[843], 0.4d);
_ = J.Set(rim_309, N.castShadow, ref S[844], true);
_ = J.Set(rim_309, N.receiveShadow, ref S[845], true);
_ = J.M(g_307, N.add, ref S[846], rim_309);
_ = J.Set(self, N.pool, ref S[847], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.45d, 1.45d, 0.3d, 14d), (Val)new Three.MeshBasicMaterial(J.O(L11, 2302510d))));
_ = J.Set(J.Get(J.Get(self, N.pool, ref S[850]), N.position, ref S[851]), N.y, ref S[852], 0.3d);
_ = J.M(g_307, N.add, ref S[853], J.Get(self, N.pool, ref S[854]));
Val spout_310 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.28d, 0.42d, 1.5d, 7d), stone_308);
_ = J.Set(J.Get(spout_310, N.position, ref S[856]), N.y, ref S[857], 0.9d);
_ = J.Set(spout_310, N.castShadow, ref S[858], true);
_ = J.M(g_307, N.add, ref S[859], spout_310);
_ = J.Set(self, N.halo, ref S[860], M_fx.glowSprite_24((Val)(5938431d), 0.01d, 0.4d));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[863]), N.position, ref S[864]), N.y, ref S[865], 2d);
_ = J.M(g_307, N.add, ref S[866], J.Get(self, N.halo, ref S[867]));
_ = J.Set(self, N.beacon, ref S[868], beacon_41(12568806d));
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[871]), N.position, ref S[872]), N.y, ref S[873], 2d);
_ = J.M(g_307, N.add, ref S[874], J.Get(self, N.beacon, ref S[875]));
_ = J.M(scene_306, N.add, ref S[876], g_307);
_ = J.Set(self, N.obj, ref S[877], g_307);
_ = J.Set(self, N.top, ref S[881], J.M(J.M(pos_305, N.clone, ref S[878]), N.setY, ref S[879], (J.Yn(pos_305, ref S[880]) + 1.2d)));
_ = J.M(M_world.colliders_155, N.push, ref S[882], J.O(L12, J.X(pos_305, ref S[883]), J.Z(pos_305, ref S[884]), 1.7d, (J.Yn(pos_305, ref S[885]) + 0.9d)));
return default(Val);
}
public static Val Spring_65_wake(Val self, Val G_311, Val p32_1) { Val quiet_312 = J.Def(p32_1) ? p32_1 : (Val)(false);
if (J.T(J.Get(self, N.lit, ref S[886]))) { return (Val)(false);
}
if ((!J.T(quiet_312) && J.T(J.M(J.Get(G_311, N.brambles, ref S[887]), N.some, ref S[888], J.F1((_33, b_313) => (Val)((!J.Eq(J.Get(b_313, N.state, ref S[889]), (Val)(2d)) && (Lib.Hypot((J.Xn(J.Get(b_313, N.pos, ref S[898]), ref S[899]) - J.Xn(J.Get(self, N.pos, ref S[900]), ref S[901])), (J.Zn(J.Get(b_313, N.pos, ref S[902]), ref S[903]) - J.Zn(J.Get(self, N.pos, ref S[904]), ref S[905]))) < 3.4d)))))))) { _ = J.M(G_311, N.hintOnce, ref S[906], "choked", "Thorns are choking this spring. Burn them first, then bring water.");
_ = M_fx.burst_22(J.Get(self, N.top, ref S[907]), J.O(L10, 10d, 9419007d, 3d, 0.5d, 0.35d));
return (Val)(false);
}
_ = J.Set(self, N.lit, ref S[908], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.pool, ref S[909]), N.material, ref S[910]), N.color, ref S[911]), N.set, ref S[912], 8376575d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[913]), N.material, ref S[914]), N.color, ref S[915]), N.set, ref S[916], 6994175d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[919]), N.material, ref S[920]), N.opacity, ref S[921], 0.22d);
if (!J.T(quiet_312)) { _ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[922]), J.O(L16, 60d, 9425151d, 9d, 1.2d, 0.5d, 5d, 14d));
_ = J.M(G_311, N.onSpring, ref S[923], self);
} else { _ = J.Set(self, N.grow, ref S[924], 1d);
}
return (Val)(true);
}
public static Val Spring_65_kindle(Val self, Val G_314, Val q_315) { return J.M(self, N.wake, ref S[925], G_314, q_315);
}
public static Val Spring_65_snuff(Val self) { if (!J.T(J.Get(self, N.lit, ref S[926]))) { return default(Val);
}
_ = J.Set(self, N.lit, ref S[927], false);
_ = J.Set(self, N.grow, ref S[928], 0d);
_ = J.M(J.Get(J.Get(J.Get(self, N.pool, ref S[929]), N.material, ref S[930]), N.color, ref S[931]), N.set, ref S[932], 2302510d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[933]), N.scale, ref S[934]), N.setScalar, ref S[935], 0.01d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[936]), N.material, ref S[937]), N.color, ref S[938]), N.set, ref S[939], 12568806d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[942]), N.material, ref S[943]), N.opacity, ref S[944], 0.1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[945]), J.O(L13, 20d, 9079450d, 3d, 0.8d, 0.5d, 2d));
return default(Val);
}
public static Val Spring_65_update(Val self, Val dt_316, Val G_317) { if (!J.T(J.Get(self, N.lit, ref S[946]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[948], J.Add(J.Get(self, N.t, ref S[947]), dt_316));
_ = J.Set(self, N.grow, ref S[950], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[949]), (Val)((J.N(dt_316) * 0.45d))))));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[951]), N.scale, ref S[952]), N.setScalar, ref S[953], (9d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[954])) * 3d)) * 0.8d)));
{ double k_318 = 0d;
for (; (k_318 < 2d); k_318++) { { if ((Lib.Random() < (J.N(dt_316) * 40d))) { _ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[955], J.X(J.Get(self, N.top, ref S[956]), ref S[957]), (J.Yn(J.Get(self, N.top, ref S[958]), ref S[959]) + 0.4d), J.Z(J.Get(self, N.top, ref S[960]), ref S[961])), J.O(L7, ((Lib.Random() - 0.5d) * 2.6d), (6d + (Lib.Random() * 2.5d)), ((Lib.Random() - 0.5d) * 2.6d)), J.O(L17, ((Lib.Random() < 0.5d) ? 9425151d : 15268095d), 0.95d, 0.4d, 0.3d, 15d));
}
} } }
return default(Val);
}
public static Val Spring_65_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[962])) ? (17d * (1d - Lib.Pow((1d - J.N(J.Get(self, N.grow, ref S[963]))), 3d))) : 0d));
}
public static Val SeedPod_66_ctor(Val self, Val pos_319, Val height_320, Val scene_321, Val p38_3) { Val bounce_322 = J.Def(p38_3) ? p38_3 : (Val)(17d);
_ = J.Set(self, N.bounce, ref S[964], bounce_322);
_ = J.Set(self, N.big, ref S[965], (J.N(bounce_322) > 20d));
_ = J.Set(self, N.pos, ref S[967], J.M(pos_319, N.clone, ref S[966]));
_ = J.Set(self, N.h, ref S[968], height_320);
_ = J.Set(self, N.grown, ref S[969], false);
_ = J.Set(self, N.t, ref S[970], 0d);
_ = J.Set(self, N.scene, ref S[971], scene_321);
_ = J.Set(self, N.plat, ref S[972], Val.Null);
_ = J.Set(self, N.bulb, ref S[973], (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.55d, 8d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 8018490d, true)))));
_ = J.M(J.M(J.Get(J.Get(self, N.bulb, ref S[974]), N.scale, ref S[975]), N.set, ref S[976], 1d, 1.3d, 1d), N.multiplyScalar, ref S[977], (J.T(J.Get(self, N.big, ref S[978])) ? 1.5d : 1d));
_ = J.Set(J.Tmp(out Val t92, J.M(J.Get(J.Get(self, N.bulb, ref S[979]), N.position, ref S[980]), N.copy, ref S[981], pos_319)), N.y, ref S[983], (J.Yn(t92, ref S[982]) + 0.5d));
_ = J.Set(J.Get(self, N.bulb, ref S[985]), N.castShadow, ref S[986], true);
_ = J.M(scene_321, N.add, ref S[987], J.Get(self, N.bulb, ref S[988]));
_ = J.Set(self, N.tip, ref S[989], (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.22d, 0.6d, 5d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 7323482d)))));
_ = J.Set(J.Tmp(out Val t94, J.M(J.Get(J.Get(self, N.tip, ref S[990]), N.position, ref S[991]), N.copy, ref S[992], pos_319)), N.y, ref S[994], (J.Yn(t94, ref S[993]) + 1.4d));
_ = J.M(scene_321, N.add, ref S[995], J.Get(self, N.tip, ref S[996]));
return default(Val);
}
public static Val SeedPod_66_grow(Val self, Val G_323) { if (J.T(J.Get(self, N.grown, ref S[997]))) { return (Val)(false);
}
_ = J.Set(self, N.grown, ref S[998], true);
_ = J.Set(J.Get(self, N.bulb, ref S[1000]), N.visible, ref S[1001], false);
_ = J.Set(J.Get(self, N.tip, ref S[1003]), N.visible, ref S[1004], false);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
Val stalkG_324 = (Val)new Three.CylinderGeometry(0.22d, 0.34d, 1d, 6d);
_ = J.M(stalkG_324, N.translate, ref S[1005], 0d, 0.5d, 0d);
_ = J.Set(self, N.stalk, ref S[1006], (Val)new Three.Mesh(stalkG_324, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 5216842d)))));
_ = J.M(J.Get(J.Get(self, N.stalk, ref S[1007]), N.position, ref S[1008]), N.copy, ref S[1009], J.Get(self, N.pos, ref S[1010]));
_ = J.Set(J.Get(self, N.stalk, ref S[1012]), N.castShadow, ref S[1013], true);
_ = J.M(J.Get(self, N.scene, ref S[1014]), N.add, ref S[1015], J.Get(self, N.stalk, ref S[1016]));
_ = J.Set(self, N.pad, ref S[1017], (Val)new Three.Group());
Val leaf_325 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.75d, 1.3d, 0.32d, 9d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 8313175d, true))));
_ = J.Set(J.Get(leaf_325, N.position, ref S[1019]), N.y, ref S[1020], (-0.16d));
_ = J.Set(leaf_325, N.castShadow, ref S[1021], true);
_ = J.Set(leaf_325, N.receiveShadow, ref S[1022], true);
_ = J.M(J.Get(self, N.pad, ref S[1023]), N.add, ref S[1024], leaf_325);
if (J.T(J.Get(self, N.big, ref S[1025]))) { _ = J.M(J.Get(J.Get(leaf_325, N.material, ref S[1026]), N.color, ref S[1027]), N.set, ref S[1028], 5757360d);
_ = J.M(J.Get(leaf_325, N.scale, ref S[1029]), N.set, ref S[1030], 1.25d, 1d, 1.25d);
}
Val dot_326 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 0.7d, 0.06d, 9d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 16752324d))));
_ = J.Set(J.Get(dot_326, N.position, ref S[1032]), N.y, ref S[1033], 0.02d);
_ = J.M(J.Get(self, N.pad, ref S[1034]), N.add, ref S[1035], dot_326);
_ = J.M(J.Get(self, N.scene, ref S[1036]), N.add, ref S[1037], J.Get(self, N.pad, ref S[1038]));
_ = J.Set(self, N.plat, ref S[1049], J.O(L19, J.X(J.Get(self, N.pos, ref S[1039]), ref S[1040]), J.Z(J.Get(self, N.pos, ref S[1041]), ref S[1042]), (J.T(J.Get(self, N.big, ref S[1043])) ? 2.2d : 1.75d), J.Y(J.Get(self, N.pos, ref S[1044]), ref S[1045]), (J.Yn(J.Get(self, N.pos, ref S[1046]), ref S[1047]) - 0.4d), true, J.Get(self, N.bounce, ref S[1048]), 0d));
_ = J.M(J.Get(G_323, N.platforms, ref S[1050]), N.push, ref S[1051], J.Get(self, N.plat, ref S[1052]));
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[1053]), J.O(L13, 24d, 10217594d, 5d, 0.7d, 0.4d, 3d));
return (Val)(true);
}
public static Val SeedPod_66_update(Val self, Val dt_327, Val G_328) { if (!J.T(J.Get(self, N.grown, ref S[1054]))) { _ = J.Set(self, N.t, ref S[1056], J.Add(J.Get(self, N.t, ref S[1055]), dt_327));
_ = J.Set(J.Get(J.Get(self, N.tip, ref S[1060]), N.rotation, ref S[1061]), N.z, ref S[1062], (Lib.Sin((J.N(J.Get(self, N.t, ref S[1059])) * 2d)) * 0.2d));
return default(Val);
}
_ = J.Set(self, N.t, ref S[1064], Lib.Min(1d, J.N(J.Add(J.Get(self, N.t, ref S[1063]), (Val)((J.N(dt_327) * 2.2d))))));
double e_329 = (1d - Lib.Pow((1d - Lib.Min(1d, J.N(J.Get(self, N.t, ref S[1065])))), 3d));
Val p_330 = J.Get(self, N.plat, ref S[1066]);
_ = J.Set(p_330, N.top, ref S[1070], (J.Yn(J.Get(self, N.pos, ref S[1067]), ref S[1068]) + (J.N(J.Get(self, N.h, ref S[1069])) * e_329)));
_ = J.Set(p_330, N.bottom, ref S[1072], (J.N(J.Get(p_330, N.top, ref S[1071])) - 0.4d));
_ = J.Set(p_330, N.bounceT, ref S[1074], Lib.Max(0d, (J.Gn(p_330, N.bounceT, ref S[1073]) - J.N(dt_327))));
_ = J.Set(J.Get(J.Get(self, N.stalk, ref S[1078]), N.scale, ref S[1079]), N.y, ref S[1080], Lib.Max(0.01d, ((J.N(J.Get(self, N.h, ref S[1077])) * e_329) - 0.2d)));
double sq_331 = (1d - (Lib.Sin(((J.Gn(p_330, N.bounceT, ref S[1081]) / 0.35d) * Math.PI)) * 0.35d));
_ = J.M(J.Get(J.Get(self, N.pad, ref S[1082]), N.position, ref S[1083]), N.set, ref S[1084], J.X(J.Get(self, N.pos, ref S[1085]), ref S[1086]), (J.N(J.Get(p_330, N.top, ref S[1087])) - ((1d - sq_331) * 0.5d)), J.Z(J.Get(self, N.pos, ref S[1088]), ref S[1089]));
_ = J.M(J.Get(J.Get(self, N.pad, ref S[1090]), N.scale, ref S[1091]), N.set, ref S[1092], (1d + ((1d - sq_331) * 0.4d)), sq_331, (1d + ((1d - sq_331) * 0.4d)));
return default(Val);
}
public static Val Bramble_67_ctor(Val self, Val pos_332, Val scene_333, Val rand_334, Val p41_3) { Val group_335 = J.Def(p41_3) ? p41_3 : (Val)(0d);
_ = J.Set(self, N.group, ref S[1093], group_335);
_ = J.Set(self, N.pos, ref S[1095], J.M(pos_332, N.clone, ref S[1094]));
_ = J.Set(self, N.state, ref S[1096], 0d);
_ = J.Set(self, N.t, ref S[1097], 0d);
_ = J.Set(self, N.col, ref S[1101], J.O(L12, J.X(pos_332, ref S[1098]), J.Z(pos_332, ref S[1099]), 1.35d, (J.Yn(pos_332, ref S[1100]) + 3.2d)));
_ = J.M(M_world.colliders_155, N.push, ref S[1102], J.Get(self, N.col, ref S[1103]));
Val g_336 = (Val)new Three.Group();
_ = J.M(J.Get(g_336, N.position, ref S[1104]), N.copy, ref S[1105], pos_332);
Val mat_337 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 4927311d, true)));
Val thorn_338 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 2891576d, true)));
{ double i_339 = 0d;
for (; (i_339 < 5d); i_339++) { { Val m_340 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((0.75d + (J.N(J.C(rand_334)) * 0.5d)), 0d), mat_337);
_ = J.M(J.Get(m_340, N.position, ref S[1106]), N.set, ref S[1107], ((J.N(J.C(rand_334)) - 0.5d) * 1.5d), (0.5d + (J.N(J.C(rand_334)) * 1.9d)), ((J.N(J.C(rand_334)) - 0.5d) * 1.5d));
_ = J.Set(J.Get(m_340, N.scale, ref S[1109]), N.y, ref S[1110], (0.8d + (J.N(J.C(rand_334)) * 0.6d)));
_ = J.Set(m_340, N.castShadow, ref S[1111], true);
_ = J.M(g_336, N.add, ref S[1112], m_340);
} } }
{ double i_341 = 0d;
for (; (i_341 < 9d); i_341++) { { Val m_342 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.16d, 1.2d, 4d), thorn_338);
_ = J.M(J.Get(m_342, N.position, ref S[1113]), N.set, ref S[1114], ((J.N(J.C(rand_334)) - 0.5d) * 2d), (0.6d + (J.N(J.C(rand_334)) * 2.2d)), ((J.N(J.C(rand_334)) - 0.5d) * 2d));
_ = J.M(J.Get(m_342, N.rotation, ref S[1115]), N.set, ref S[1116], (J.N(J.C(rand_334)) * 3d), (J.N(J.C(rand_334)) * 3d), (J.N(J.C(rand_334)) * 3d));
_ = J.M(g_336, N.add, ref S[1117], m_342);
} } }
_ = J.M(scene_333, N.add, ref S[1118], g_336);
_ = J.Set(self, N.obj, ref S[1119], g_336);
return default(Val);
}
public static Val Bramble_67_ignite(Val self) { if (J.Eq(J.Get(self, N.state, ref S[1120]), (Val)(0d))) { _ = J.Set(self, N.state, ref S[1121], 1d);
_ = J.Set(self, N.t, ref S[1122], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
}
return default(Val);
}
public static Val Bramble_67_douse(Val self) { if ((J.Eq(J.Get(self, N.state, ref S[1123]), (Val)(1d)) && (J.N(J.Get(self, N.t, ref S[1125])) < 1.2d))) { _ = J.Set(self, N.state, ref S[1126], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1127]), N.scale, ref S[1128]), N.setScalar, ref S[1129], 1d);
return (Val)(true);
}
return (Val)(false);
}
public static Val Bramble_67_update(Val self, Val dt_343, Val G_344) { if (!J.Eq(J.Get(self, N.state, ref S[1130]), (Val)(1d))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[1132], J.Add(J.Get(self, N.t, ref S[1131]), dt_343));
{ double k_346 = 0d;
for (; (k_346 < 3d); k_346++) { { _ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[1133], (J.Xn(J.Get(self, N.pos, ref S[1134]), ref S[1135]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(self, N.pos, ref S[1136]), ref S[1137]) + (Lib.Random() * 2.5d)), (J.Zn(J.Get(self, N.pos, ref S[1138]), ref S[1139]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L7, 0d, (3d + (Lib.Random() * 3d)), 0d), J.O(L14, ((Lib.Random() < 0.6d) ? 16742954d : 16765024d), 0.8d, 0.6d, 0.5d));
} } }
Val pl_345 = J.Get(G_344, N.player, ref S[1140]);
if ((((Lib.Hypot((J.Xn(J.Get(pl_345, N.pos, ref S[1149]), ref S[1150]) - J.Xn(J.Get(self, N.pos, ref S[1151]), ref S[1152])), (J.Zn(J.Get(pl_345, N.pos, ref S[1153]), ref S[1154]) - J.Zn(J.Get(self, N.pos, ref S[1155]), ref S[1156]))) < 2.2d) && (J.Yn(J.Get(pl_345, N.pos, ref S[1161]), ref S[1162]) > (J.Yn(J.Get(self, N.pos, ref S[1163]), ref S[1164]) + 1d))) && (J.Yn(J.Get(pl_345, N.pos, ref S[1169]), ref S[1170]) < (J.Yn(J.Get(self, N.pos, ref S[1171]), ref S[1172]) + 9d)))) { _ = J.Set(pl_345, N.lift, ref S[1174], Lib.Max(J.N(J.Get(pl_345, N.lift, ref S[1173])), 10d));
}
if ((J.N(J.Get(self, N.t, ref S[1176])) > 0.45d)) { { Arr t103 = J.It(J.Get(G_344, N.brambles, ref S[1177])); for (int it103 = 0; it103 < t103.n; it103++) { Val b_347 = t103.a[it103];
{ if ((J.Eq(J.Get(b_347, N.state, ref S[1178]), (Val)(0d)) && (J.N(J.M(J.Get(b_347, N.pos, ref S[1182]), N.distanceTo, ref S[1183], J.Get(self, N.pos, ref S[1184]))) < 3.6d))) { _ = J.M(b_347, N.ignite, ref S[1185]);
}
} } }
}
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1186]), N.scale, ref S[1187]), N.setScalar, ref S[1188], Lib.Max(0.01d, (1d - (Lib.Max(0d, (J.N(J.Get(self, N.t, ref S[1189])) - 0.6d)) / 1.1d))));
if ((J.N(J.Get(self, N.t, ref S[1191])) > 1.7d)) { _ = J.Set(self, N.state, ref S[1192], 2d);
_ = J.Set(J.Get(self, N.obj, ref S[1194]), N.visible, ref S[1195], false);
double i_348 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[1196], J.Get(self, N.col, ref S[1197])));
if ((i_348 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[1198], i_348, 1d);
}
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[1199]), J.O(L13, 20d, 9079434d, 3d, 0.8d, 0.5d, 2d));
}
return default(Val);
}
public static Val Gloomling_79_ctor(Val self, Val pos_385, Val scene_386, Val p45_2) { Val isle_387 = J.Def(p45_2) ? p45_2 : (Val)("main");
_ = J.Set(self, N.isle, ref S[1201], isle_387);
_ = J.Set(self, N.soak, ref S[1202], 0d);
_ = J.Set(self, N.stun, ref S[1203], 0d);
_ = J.Set(self, N.frozen, ref S[1204], 0d);
_ = J.Set(self, N.speed, ref S[1205], 4.6d);
_ = J.Set(self, N.home, ref S[1207], J.M(pos_385, N.clone, ref S[1206]));
_ = J.Set(self, N.pos, ref S[1209], J.M(pos_385, N.clone, ref S[1208]));
_ = J.Set(self, N.vel, ref S[1210], (Val)new Three.Vector3());
_ = J.Set(self, N.hp, ref S[1211], 3d);
_ = J.Set(self, N.burn, ref S[1212], 0d);
_ = J.Set(self, N.dead, ref S[1213], false);
_ = J.Set(self, N.t, ref S[1214], (Lib.Random() * 9d));
_ = J.Set(self, N.air, ref S[1215], false);
_ = J.Set(self, N.hitT, ref S[1216], 0d);
_ = J.Set(self, N.wander, ref S[1217], (Lib.Random() * 6.28d));
_ = J.Set(self, N.tellT, ref S[1218], 0.62d);
_ = J.Set(self, N.fighter, ref S[1219], J.Eq(J.GetK(self, "constructor"), (Val)Gloomling_79));
_ = J.Set(self, N.mode, ref S[1220], "roam");
_ = J.Set(self, N.mt, ref S[1221], 0d);
_ = J.Set(self, N.atkCd, ref S[1222], 0d);
_ = J.Set(self, N.open, ref S[1223], 0d);
_ = J.Set(self, N.side, ref S[1224], ((Lib.Random() < 0.5d) ? (-1d) : 1d));
_ = J.Set(self, N.lunge, ref S[1225], (Val)new Three.Vector3());
Val g_388 = (Val)new Three.Group();
_ = J.Set(self, N.obj, ref S[1226], g_388);
_ = J.M(self, N.build, ref S[1227], g_388);
_ = J.Set(self, N.ice, ref S[1228], (Val)new Three.Mesh(iceGeo_76, iceMat_78()));
_ = J.Set(J.Get(J.Get(self, N.ice, ref S[1231]), N.position, ref S[1232]), N.y, ref S[1233], 0.8d);
_ = J.Set(J.Get(self, N.ice, ref S[1235]), N.visible, ref S[1236], false);
_ = J.M(g_388, N.add, ref S[1237], J.Get(self, N.ice, ref S[1238]));
_ = J.Set(J.Get(g_388, N.userData, ref S[1240]), N.level, ref S[1241], M_world.LEVEL_OF_133(isle_387));
_ = J.M(scene_386, N.add, ref S[1242], g_388);
_ = M_levels.placeNew_13(g_388);
return default(Val);
}
public static Val Gloomling_79_build(Val self, Val g_389) { if (J.T(J.Get(self, N.fighter, ref S[1243]))) { _ = J.M(self, N.soot, ref S[1244], g_389);
} else { _ = J.M(self, N.blob, ref S[1245], g_389);
}
return default(Val);
}
public static Val Gloomling_79_soot(Val self, Val g_390) { _ = J.Set(self, N.rig, ref S[1246], M_shapes.sootling_30());
_ = J.M(g_390, N.add, ref S[1247], J.Get(J.Get(self, N.rig, ref S[1248]), N.g, ref S[1249]));
_ = J.M(J.Get(g_390, N.scale, ref S[1250]), N.setScalar, ref S[1251], 0.95d);
return default(Val);
}
public static Val Gloomling_79_blob(Val self, Val g_391) { _ = J.Set(self, N.body, ref S[1252], (Val)new Three.Mesh(gloomGeo_71, gloomMat_68(default(Val))));
_ = J.Set(J.Get(self, N.body, ref S[1254]), N.castShadow, ref S[1255], true);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[1258]), N.position, ref S[1259]), N.y, ref S[1260], 0.75d);
_ = J.M(g_391, N.add, ref S[1261], J.Get(self, N.body, ref S[1262]));
Val em_392 = J.Set(self, N.eyeM, ref S[1263], (Val)new Three.MeshBasicMaterial(J.O(L11, 15788287d)));
{ Arr t110 = (kept82 ??= J.It(J.A((-1d), 1d))); for (int it110 = 0; it110 < t110.n; it110++) { Val s_394 = t110.a[it110];
{ Val e_395 = (Val)new Three.Mesh(((J.N(s_394) < 0d) ? sulkL_73 : sulkR_74), em_392);
_ = J.M(J.Get(e_395, N.position, ref S[1264]), N.set, ref S[1265], (J.N(s_394) * 0.29d), 0.9d, 0.7d);
_ = J.Set(J.Get(e_395, N.rotation, ref S[1267]), N.y, ref S[1268], (J.N(s_394) * 0.38d));
_ = J.M(g_391, N.add, ref S[1269], e_395);
Val f_396 = (Val)new Three.Mesh(footGeo_75, J.Get(J.Get(self, N.body, ref S[1270]), N.material, ref S[1271]));
_ = J.M(J.Get(f_396, N.position, ref S[1272]), N.set, ref S[1273], (J.N(s_394) * 0.34d), 0.1d, 0.22d);
_ = J.M(g_391, N.add, ref S[1274], f_396);
} } }
Val aura_393 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L20, J.Get(M_fx.GLOW_15, N.tex, ref S[1275]), 0d, true, 0.55d, false)));
_ = J.M(J.Get(aura_393, N.scale, ref S[1276]), N.setScalar, ref S[1277], 4.2d);
_ = J.Set(J.Get(aura_393, N.position, ref S[1279]), N.y, ref S[1280], 0.7d);
_ = J.M(g_391, N.add, ref S[1281], aura_393);
return default(Val);
}
public static Val Gloomling_79_blocks(Val self) { return (Val)(false);
}
public static Val Gloomling_79_damage(Val self, Val n_397, Val from_398, Val G_399, Val p50_3, Val p50_4) { Val knock_400 = J.Def(p50_3) ? p50_3 : (Val)(9d);
Val heavy_401 = J.Def(p50_4) ? p50_4 : (Val)(false);
if (J.T(J.Get(self, N.dead, ref S[1282]))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.frozen, ref S[1284])) > 0d)) { _ = J.M(self, N.shatter, ref S[1285], G_399);
return (Val)(true);
}
if (J.T(J.M(self, N.blocks, ref S[1286], heavy_401))) { _ = J.Set(self, N.hitT, ref S[1287], 0.12d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.M(v3_37, N.set, ref S[1288], J.X(J.Get(self, N.pos, ref S[1289]), ref S[1290]), (J.Yn(J.Get(self, N.pos, ref S[1291]), ref S[1292]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[1293]), ref S[1294])), J.O(L10, 8d, 14673663d, 5d, 0.3d, 0.3d));
return (Val)(false);
}
if ((J.Gn(self, N.soak, ref S[1296]) > 0d)) { _ = (n_397 = J.Add(n_397, (Val)(1d)));
}
Val caught_402 = (J.T(out Val t113, J.Get(self, N.fighter, ref S[1297])) ? (Val)((J.N(J.Get(self, N.open, ref S[1299])) > 0d)) : t113);
if (J.T(caught_402)) { _ = (n_397 = J.Add(n_397, (Val)(1d)));
_ = J.Set(self, N.reward, ref S[1301], Lib.Max(5d, J.N((J.NN(out Val t114, J.Get(self, N.reward, ref S[1300])) ? t114 : (Val)(3d)))));
}
if (J.T(J.Get(self, N.fighter, ref S[1302]))) { _ = J.M(G_399, N.hitStop, ref S[1303], (((J.Gn(self, N.hp, ref S[1305]) - J.N(n_397)) <= 0d) ? 0.09d : 0.05d));
_ = J.M(G_399, N.shake, ref S[1306], (J.T(caught_402) ? 0.22d : 0.1d));
if (!J.T(J.Get(self, N.poise, ref S[1307]))) { if (!J.Eq(J.Get(self, N.mode, ref S[1308]), (Val)("down"))) { _ = J.Set(self, N.mode, ref S[1309], "stalk");
_ = J.Set(self, N.atkCd, ref S[1311], Lib.Max(J.Gn(self, N.atkCd, ref S[1310]), 0.7d));
}
_ = J.M(self, N.letGo, ref S[1312], G_399);
}
}
_ = J.Set(self, N.hp, ref S[1314], (J.Gn(self, N.hp, ref S[1313]) - J.N(n_397)));
_ = J.Set(self, N.hitT, ref S[1315], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
double dx_403 = (J.Xn(J.Get(self, N.pos, ref S[1316]), ref S[1317]) - J.Xn(from_398, ref S[1318]));
double dz_404 = (J.Zn(J.Get(self, N.pos, ref S[1319]), ref S[1320]) - J.Zn(from_398, ref S[1321]));
double d_405 = (J.T(out double t115, Lib.Hypot(dx_403, dz_404)) ? t115 : 1d);
if ((!J.T(J.Get(self, N.poise, ref S[1322])) || J.T(heavy_401))) { _ = J.M(J.Get(self, N.vel, ref S[1323]), N.set, ref S[1324], ((dx_403 / d_405) * J.N(knock_400)), ((J.N(knock_400) > 6d) ? 6d : 3.4d), ((dz_404 / d_405) * J.N(knock_400)));
_ = J.Set(self, N.air, ref S[1325], true);
}
_ = M_fx.burst_22(J.M(v3_37, N.set, ref S[1326], J.X(J.Get(self, N.pos, ref S[1327]), ref S[1328]), (J.Yn(J.Get(self, N.pos, ref S[1329]), ref S[1330]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1331]), ref S[1332])), J.O(L10, 10d, 12165887d, 4d, 0.4d, 0.4d));
if ((J.Gn(self, N.hp, ref S[1334]) <= 0d)) { _ = J.M(self, N.die, ref S[1335], G_399, true);
}
return (Val)(true);
}
public static Val Gloomling_79_ignite(Val self, Val G_406) { if (((((J.T(J.Get(self, N.dead, ref S[1336])) || J.T(J.Get(self, N.fireproof, ref S[1337]))) || (J.Gn(self, N.soak, ref S[1339]) > 0d)) || (J.N(J.Get(self, N.frozen, ref S[1341])) > 0d)) || (J.N(J.Get(self, N.burn, ref S[1343])) > 0d))) { return default(Val);
}
_ = J.Set(self, N.burn, ref S[1344], 1.25d);
_ = J.Set(self, N.G0, ref S[1345], G_406);
if (!J.T(J.Get(self, N.poise, ref S[1346]))) { _ = J.M(self, N.letGo, ref S[1347], G_406);
}
return default(Val);
}
public static Val Gloomling_79_blaze(Val self, Val dt_407) { Val G_408 = J.Get(self, N.G0, ref S[1348]);
Val p_409 = J.Get(self, N.pos, ref S[1349]);
_ = J.Set(self, N.burn, ref S[1351], (J.N(J.Get(self, N.burn, ref S[1350])) - J.N(dt_407)));
if ((J.Gn(self, N.soak, ref S[1353]) > 0d)) { _ = J.Set(self, N.burn, ref S[1354], 0d);
_ = M_audio.sfx_20((Val)("burn"), 0.4d);
_ = M_fx.burst_22(J.M(v3_37, N.set, ref S[1355], J.X(p_409, ref S[1356]), (J.Yn(p_409, ref S[1357]) + 1d), J.Z(p_409, ref S[1358])), J.O(L13, 16d, 15000812d, 3d, 0.8d, 0.6d, 3d));
return default(Val);
}
if ((Lib.Random() < (J.N(dt_407) * 34d))) { _ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[1359], (J.Xn(p_409, ref S[1360]) + ((Lib.Random() - 0.5d) * 0.9d)), ((J.Yn(p_409, ref S[1361]) + 0.7d) + (Lib.Random() * 0.8d)), (J.Zn(p_409, ref S[1362]) + ((Lib.Random() - 0.5d) * 0.9d))), J.O(L7, 0d, 3d, 0d), J.O(L8, ((Lib.Random() < 0.5d) ? 16742954d : 16760906d), 0.45d, 0.5d));
}
if ((!J.T(J.Get(self, N.lit, ref S[1363])) && (J.N(J.Get(self, N.burn, ref S[1365])) < 0.9d))) { _ = J.Set(self, N.lit, ref S[1366], true);
{ Arr t116 = J.It(J.Get(G_408, N.gloomlings, ref S[1367])); for (int it116 = 0; it116 < t116.n; it116++) { Val g_410 = t116.a[it116];
{ if (((((!J.Eq(g_410, self) && !J.T(J.Get(g_410, N.dead, ref S[1368]))) && !J.T(J.Get(g_410, N.boss, ref S[1369]))) && (Lib.Hypot((J.Xn(J.Get(g_410, N.pos, ref S[1376]), ref S[1377]) - J.Xn(p_409, ref S[1378])), (J.Zn(J.Get(g_410, N.pos, ref S[1379]), ref S[1380]) - J.Zn(p_409, ref S[1381]))) < 2.3d)) && (Math.Abs((J.Yn(J.Get(g_410, N.pos, ref S[1385]), ref S[1386]) - J.Yn(p_409, ref S[1387]))) < 2d))) { _ = J.M(g_410, N.ignite, ref S[1388], G_408);
}
} } }
}
if ((J.N(J.Get(self, N.burn, ref S[1390])) <= 0d)) { _ = J.Set(self, N.lit, ref S[1391], false);
_ = J.M(self, N.sear, ref S[1392], G_408, 1d);
}
return default(Val);
}
public static Val Gloomling_79_sear(Val self, Val G_411, Val n_412) { if (J.T(J.Get(self, N.dead, ref S[1393]))) { return default(Val);
}
_ = J.Set(self, N.hp, ref S[1395], (J.Gn(self, N.hp, ref S[1394]) - J.N(n_412)));
_ = J.Set(self, N.hitT, ref S[1396], 0.2d);
_ = M_audio.sfx_20((Val)("burn"), 0.5d);
_ = M_fx.burst_22(J.M(v3_37, N.set, ref S[1397], J.X(J.Get(self, N.pos, ref S[1398]), ref S[1399]), (J.Yn(J.Get(self, N.pos, ref S[1400]), ref S[1401]) + 0.9d), J.Z(J.Get(self, N.pos, ref S[1402]), ref S[1403])), J.O(L10, 12d, 16751178d, 4d, 0.4d, 0.45d));
if ((J.Gn(self, N.hp, ref S[1405]) <= 0d)) { _ = J.M(self, N.die, ref S[1406], G_411, true);
}
return default(Val);
}
public static Val Gloomling_79_blown(Val self, Val G_413, Val fx_414, Val fz_415, Val p54_3, Val p54_4) { Val sp_416 = J.Def(p54_3) ? p54_3 : (Val)(19d);
Val up_417 = J.Def(p54_4) ? p54_4 : (Val)(8d);
if (J.T(J.Get(self, N.dead, ref S[1407]))) { return default(Val);
}
if (((J.Gn(self, N.soak, ref S[1409]) > 0d) && (J.N(J.Get(self, N.frozen, ref S[1411])) <= 0d))) { _ = J.M(self, N.freeze, ref S[1412], G_413);
return default(Val);
}
if (J.T(J.Get(self, N.boss, ref S[1413]))) { return default(Val);
}
if ((J.N(J.Get(self, N.frozen, ref S[1415])) > 0d)) { return default(Val);
}
_ = J.M(self, N.damage, ref S[1416], 1d, J.M(v3b_38, N.set, ref S[1417], (J.Xn(J.Get(self, N.pos, ref S[1418]), ref S[1419]) - J.N(fx_414)), J.Y(J.Get(self, N.pos, ref S[1420]), ref S[1421]), (J.Zn(J.Get(self, N.pos, ref S[1422]), ref S[1423]) - J.N(fz_415))), G_413, 1d);
if (J.T(J.Get(self, N.dead, ref S[1424]))) { return default(Val);
}
if (J.T(J.Get(self, N.poise, ref S[1425]))) { _ = J.Set(self, N.hitT, ref S[1426], 0.2d);
return default(Val);
}
_ = J.M(self, N.letGo, ref S[1427], G_413);
_ = J.M(J.Get(self, N.vel, ref S[1428]), N.set, ref S[1429], (J.N(fx_414) * J.N(sp_416)), up_417, (J.N(fz_415) * J.N(sp_416)));
_ = J.Set(self, N.air, ref S[1430], true);
_ = J.Set(self, N.stun, ref S[1432], Lib.Max(J.Gn(self, N.stun, ref S[1431]), 0.9d));
_ = J.Set(self, N.thrownBy, ref S[1433], 1d);
return default(Val);
}
public static Val Gloomling_79_slam(Val self, Val G_418, Val n_419) { _ = J.Set(self, N.thrownBy, ref S[1434], 0d);
_ = J.Set(J.Tmp(out Val t117, J.Get(self, N.vel, ref S[1435])), N.x, ref S[1437], (J.Xn(t117, ref S[1436]) * (-0.25d)));
_ = J.Set(J.Tmp(out Val t118, J.Get(self, N.vel, ref S[1438])), N.z, ref S[1440], (J.Zn(t118, ref S[1439]) * (-0.25d)));
_ = J.M(G_418, N.hitStop, ref S[1441], 0.06d);
_ = J.M(G_418, N.shake, ref S[1442], 0.22d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.M(v3_37, N.set, ref S[1443], J.X(J.Get(self, N.pos, ref S[1444]), ref S[1445]), (J.Yn(J.Get(self, N.pos, ref S[1446]), ref S[1447]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1448]), ref S[1449])), J.O(L10, 20d, 13627647d, 7d, 0.4d, 0.45d));
Val v_420 = J.M(J.Get(self, N.vel, ref S[1450]), N.clone, ref S[1451]);
Val a_421 = J.Get(self, N.air, ref S[1452]);
_ = J.M(self, N.damage, ref S[1453], n_419, J.M(J.Get(self, N.pos, ref S[1454]), N.clone, ref S[1455]), G_418, 0.5d);
if (!J.T(J.Get(self, N.dead, ref S[1456]))) { _ = J.M(J.Get(self, N.vel, ref S[1457]), N.copy, ref S[1458], v_420);
_ = J.Set(self, N.air, ref S[1459], a_421);
_ = J.Set(self, N.stun, ref S[1461], Lib.Max(J.Gn(self, N.stun, ref S[1460]), 1.1d));
}
return default(Val);
}
public static Val Gloomling_79_flying(Val self, Val G_422) { if (J.T(J.M(self, N.bonk, ref S[1462], G_422))) { _ = J.M(self, N.slam, ref S[1463], G_422, 2d);
return default(Val);
}
Val p_423 = J.Get(self, N.pos, ref S[1464]);
{ Arr t119 = J.It(J.Get(G_422, N.gloomlings, ref S[1465])); for (int it119 = 0; it119 < t119.n; it119++) { Val g_424 = t119.a[it119];
{ if (((((!J.Eq(g_424, self) && !J.T(J.Get(g_424, N.dead, ref S[1466]))) && !J.T(J.Get(g_424, N.boss, ref S[1467]))) && (Math.Abs((J.Yn(J.Get(g_424, N.pos, ref S[1471]), ref S[1472]) - J.Yn(p_423, ref S[1473]))) < 1.8d)) && (Lib.Hypot((J.Xn(J.Get(g_424, N.pos, ref S[1481]), ref S[1482]) - J.Xn(p_423, ref S[1483])), (J.Zn(J.Get(g_424, N.pos, ref S[1484]), ref S[1485]) - J.Zn(p_423, ref S[1486]))) < (1.5d + (J.T(out double t121, J.Gn(g_424, N.girth, ref S[1487])) ? t121 : 0.3d))))) { double fx_425 = J.Xn(J.Get(self, N.vel, ref S[1488]), ref S[1489]);
double fz_426 = J.Zn(J.Get(self, N.vel, ref S[1490]), ref S[1491]);
double l_427 = (J.T(out double t122, Lib.Hypot(fx_425, fz_426)) ? t122 : 1d);
_ = J.M(g_424, N.damage, ref S[1492], 2d, J.M(p_423, N.clone, ref S[1493]), G_422, 8d);
if (!J.T(J.Get(g_424, N.dead, ref S[1494]))) { _ = J.Set(g_424, N.stun, ref S[1496], Lib.Max(J.Gn(g_424, N.stun, ref S[1495]), 0.8d));
}
_ = J.M(self, N.slam, ref S[1497], G_422, 1d);
return default(Val);
}
} } }
return default(Val);
}
public static Val Gloomling_79_freeze(Val self, Val G_428) { if (J.T(J.Get(self, N.dead, ref S[1498]))) { return default(Val);
}
_ = J.Set(self, N.frozen, ref S[1499], 6d);
_ = J.Set(self, N.stun, ref S[1500], 6d);
_ = J.Set(self, N.soak, ref S[1501], 0d);
_ = J.Set(J.Get(self, N.ice, ref S[1503]), N.visible, ref S[1504], true);
_ = J.Set(self, N.air, ref S[1505], true);
_ = J.M(J.Get(self, N.vel, ref S[1506]), N.set, ref S[1507], 0d, 0d, 0d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.M(v3_37, N.set, ref S[1508], J.X(J.Get(self, N.pos, ref S[1509]), ref S[1510]), (J.Yn(J.Get(self, N.pos, ref S[1511]), ref S[1512]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1513]), ref S[1514])), J.O(L10, 20d, 14677759d, 4d, 0.6d, 0.4d));
_ = J.M(G_428, N.hintOnce, ref S[1515], "frozen", "Water, then wind, and it froze solid. Hit it with anything and it'll shatter.", 7d);
return default(Val);
}
public static Val Gloomling_79_shatter(Val self, Val G_429) { _ = M_fx.burst_22(J.M(v3_37, N.set, ref S[1516], J.X(J.Get(self, N.pos, ref S[1517]), ref S[1518]), (J.Yn(J.Get(self, N.pos, ref S[1519]), ref S[1520]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1521]), ref S[1522])), J.O(L10, 40d, 14677759d, 9d, 0.8d, 0.5d));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.Set(self, N.frozen, ref S[1523], 0d);
_ = J.M(self, N.die, ref S[1524], G_429, true);
return default(Val);
}
public static Val Gloomling_79_die(Val self, Val G_430, Val drop_431) { if (J.T(J.Get(self, N.dead, ref S[1525]))) { return default(Val);
}
_ = J.Set(self, N.dead, ref S[1526], true);
_ = J.Set(J.Get(self, N.obj, ref S[1528]), N.visible, ref S[1529], false);
_ = J.M(self, N.letGo, ref S[1530], G_430);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(v3_37, N.set, ref S[1531], J.X(J.Get(self, N.pos, ref S[1532]), ref S[1533]), (J.Yn(J.Get(self, N.pos, ref S[1534]), ref S[1535]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1536]), ref S[1537]));
_ = M_fx.burst_22(v3_37, J.O(L10, 26d, 6967216d, 6d, 0.7d, 0.6d));
_ = M_fx.burst_22(v3_37, J.O(L13, 12d, 16773288d, 3d, 0.9d, 0.35d, 2d));
Val n_432 = (J.NN(out Val t125, J.Get(self, N.reward, ref S[1538])) ? t125 : (Val)(3d));
if (J.T(drop_431)) { { double i_433 = 0d;
for (; (i_433 < J.N(n_432)); i_433++) { { _ = J.M(J.Get(G_430, N.motes, ref S[1539]), N.add, ref S[1540], J.M(v3b_38, N.set, ref S[1541], (J.Xn(J.Get(self, N.pos, ref S[1542]), ref S[1543]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(self, N.pos, ref S[1544]), ref S[1545]) + 1.2d), (J.Zn(J.Get(self, N.pos, ref S[1546]), ref S[1547]) + ((Lib.Random() - 0.5d) * 1.6d))), false);
} } }
} else { _ = J.M(G_430, N.addMotes, ref S[1548], n_432);
}
return default(Val);
}
public static Val Gloomling_79_timers(Val self, Val dt_434) { if ((J.N(J.Get(self, N.burn, ref S[1550])) > 0d)) { _ = J.M(self, N.blaze, ref S[1551], dt_434);
}
_ = J.Set(self, N.t, ref S[1553], J.Add(J.Get(self, N.t, ref S[1552]), dt_434));
_ = J.Set(self, N.hitT, ref S[1555], (J.Gn(self, N.hitT, ref S[1554]) - J.N(dt_434)));
_ = J.Set(self, N.soak, ref S[1557], Lib.Max(0d, (J.Gn(self, N.soak, ref S[1556]) - J.N(dt_434))));
_ = J.Set(self, N.stun, ref S[1559], Lib.Max(0d, (J.Gn(self, N.stun, ref S[1558]) - J.N(dt_434))));
if (((J.N(J.Get(self, N.frozen, ref S[1561])) > 0d) && (J.Set(self, N.frozen, ref S[1565], (J.N(J.Get(self, N.frozen, ref S[1564])) - J.N(dt_434))) <= 0d))) { _ = J.Set(J.Get(self, N.ice, ref S[1567]), N.visible, ref S[1568], false);
}
return default(Val);
}
public static Val Gloomling_79_fall(Val self, Val dt_435, Val G_436) { Val p_437 = J.Get(self, N.pos, ref S[1569]);
double gy_438 = M_world.groundAt_145(J.Xn(p_437, ref S[1570]), J.Zn(p_437, ref S[1571]), (J.Yn(p_437, ref S[1572]) + 1.5d));
if (J.T(J.Get(self, N.air, ref S[1573]))) { _ = J.Set(J.Tmp(out Val t127, J.Get(self, N.vel, ref S[1574])), N.y, ref S[1576], (J.Yn(t127, ref S[1575]) - (30d * J.N(dt_435))));
_ = J.M(p_437, N.addScaledVector, ref S[1577], J.Get(self, N.vel, ref S[1578]), dt_435);
if (J.T(J.Get(self, N.thrownBy, ref S[1579]))) { _ = J.M(self, N.flying, ref S[1580], G_436);
if (J.T(J.Get(self, N.dead, ref S[1581]))) { return (Val)(true);
}
}
if (((J.Yn(p_437, ref S[1583]) <= gy_438) && (J.Yn(J.Get(self, N.vel, ref S[1586]), ref S[1587]) < 0d))) { _ = J.Set(p_437, N.y, ref S[1588], gy_438);
_ = J.Set(self, N.air, ref S[1589], false);
_ = J.Set(self, N.thrownBy, ref S[1590], 0d);
_ = J.M(self, N.landed, ref S[1591]);
_ = J.M(J.Get(self, N.vel, ref S[1592]), N.set, ref S[1593], 0d, 0d, 0d);
}
if ((J.Yn(p_437, ref S[1595]) < (-25d))) { _ = J.M(self, N.die, ref S[1596], G_436, false);
}
return (Val)(true);
}
if ((gy_438 == (-double.PositiveInfinity))) { _ = J.Set(self, N.air, ref S[1597], true);
return (Val)(true);
}
return (Val)(false);
}
public static Val Gloomling_79_landed(Val self) { return default(Val);
}
public static Val Gloomling_79_letGo(Val self, Val G_439) { if (J.Eq(J.Get(G_439, N.gloomTurn, ref S[1598]), self)) { _ = J.Set(G_439, N.gloomTurn, ref S[1599], Val.Null);
_ = J.Set(G_439, N.gloomRest, ref S[1600], 0.55d);
}
return default(Val);
}
public static Val Gloomling_79_notice(Val self, Val G_440) { _ = J.Set(self, N.mode, ref S[1601], "stalk");
_ = J.Set(self, N.atkCd, ref S[1602], (0.5d + (Lib.Random() * 0.6d)));
_ = J.Set(self, N.hopT, ref S[1603], 0.35d);
_ = M_audio.sfx_20((Val)("growl"), 0.5d);
_ = J.M(G_440, N.hintOnce, ref S[1604], "swing", "<span class=\"btn\">RB</span> swings your staff. Three in a row, and the third one hits hardest. You can jump on their heads, too.", 10d);
{ Arr t128 = J.It(J.Get(G_440, N.gloomlings, ref S[1605])); for (int it128 = 0; it128 < t128.n; it128++) { Val g_441 = t128.a[it128];
{ if (((((!J.Eq(g_441, self) && J.T(J.Get(g_441, N.fighter, ref S[1606]))) && !J.T(J.Get(g_441, N.dead, ref S[1607]))) && J.Eq(J.Get(g_441, N.mode, ref S[1608]), (Val)("roam"))) && (Lib.Hypot((J.Xn(J.Get(g_441, N.pos, ref S[1617]), ref S[1618]) - J.Xn(J.Get(self, N.pos, ref S[1619]), ref S[1620])), (J.Zn(J.Get(g_441, N.pos, ref S[1621]), ref S[1622]) - J.Zn(J.Get(self, N.pos, ref S[1623]), ref S[1624]))) < 13d))) { _ = J.Set(g_441, N.mode, ref S[1625], "stalk");
_ = J.Set(g_441, N.atkCd, ref S[1626], (1d + Lib.Random()));
_ = J.Set(g_441, N.hopT, ref S[1627], 0.35d);
}
} } }
return default(Val);
}
public static Val Gloomling_79_tumble(Val self, Val G_442, Val perfect_443) { _ = J.M(self, N.letGo, ref S[1628], G_442);
_ = J.Set(self, N.mode, ref S[1629], "down");
_ = J.Set(self, N.open, ref S[1630], (J.T(perfect_443) ? 2.6d : 2d));
_ = J.M(J.Get(self, N.lunge, ref S[1631]), N.multiplyScalar, ref S[1632], 0.35d);
_ = M_audio.sfx_20((Val)((J.T(perfect_443) ? "slip" : "thud")), default(Val));
_ = J.M(G_442, N.shake, ref S[1633], 0.15d);
_ = M_fx.burst_22(J.M(v3_37, N.set, ref S[1634], J.X(J.Get(self, N.pos, ref S[1635]), ref S[1636]), (J.Yn(J.Get(self, N.pos, ref S[1637]), ref S[1638]) + 0.6d), J.Z(J.Get(self, N.pos, ref S[1639]), ref S[1640])), J.O(L21, 16d, 16767370d, 5d, 0.45d, 0.35d, true));
if (J.T(perfect_443)) { _ = J.M(G_442, N.slowMo, ref S[1641], 0.3d);
if (J.NN(out Val t129, J.Get(G_442, N.onNearDodge, ref S[1642]))) { _ = J.CS(t129, G_442); }
}
return default(Val);
}
public static Val Gloomling_79_step(Val self, Val dx_444, Val dz_445, Val dt_446, Val G_447, Val sp_448) { Val p_449 = J.Get(self, N.pos, ref S[1643]);
double nx_450 = (J.Xn(p_449, ref S[1644]) + ((J.N(dx_444) * J.N(sp_448)) * J.N(dt_446)));
double nz_451 = (J.Zn(p_449, ref S[1645]) + ((J.N(dz_445) * J.N(sp_448)) * J.N(dt_446)));
if ((((M_world.groundAt_145(nx_450, nz_451, (J.Yn(p_449, ref S[1647]) + 1.5d)) > (-100000000d)) && (J.T(J.Get(self, N.fearless, ref S[1648])) || !J.T(J.M(G_447, N.inLight, ref S[1649], nx_450, nz_451, 0d)))) && !(J.T(J.Get(self, N.avoid, ref S[1650])) && J.T(J.M(self, N.avoid, ref S[1651], nx_450, nz_451))))) { _ = J.Set(p_449, N.x, ref S[1652], nx_450);
_ = J.Set(p_449, N.z, ref S[1653], nz_451);
_ = J.Set(p_449, N.y, ref S[1655], M_world.groundAt_145(nx_450, nz_451, (J.Yn(p_449, ref S[1654]) + 1.5d)));
return (Val)(true);
}
return (Val)(false);
}
public static Val Gloomling_79_bonk(Val self, Val G_452) { Val p_453 = J.Get(self, N.pos, ref S[1656]);
{ Arr t130 = J.It(M_world.colliders_155); for (int it130 = 0; it130 < t130.n; it130++) { Val c_454 = t130.a[it130];
{ if ((((!J.T(J.Get(c_454, N.camOnly, ref S[1657])) && ((J.Yn(p_453, ref S[1660]) + 0.4d) < J.N(J.Get(c_454, N.top, ref S[1661])))) && ((J.Yn(p_453, ref S[1664]) + 1.4d) > J.N((J.NN(out Val t132, J.Get(c_454, N.bottom, ref S[1665])) ? t132 : (Val)((-1000000000d)))))) && ((Math.Pow((J.Xn(p_453, ref S[1672]) - J.Xn(c_454, ref S[1673])), 2d) + Math.Pow((J.Zn(p_453, ref S[1674]) - J.Zn(c_454, ref S[1675])), 2d)) < Math.Pow((J.Gn(c_454, N.r, ref S[1676]) + (J.T(out double t134, J.Gn(self, N.girth, ref S[1677])) ? t134 : 0.55d)), 2d)))) { return (Val)(true);
}
} } }
{ Arr t135 = J.It(J.Get(G_452, N.platforms, ref S[1678])); for (int it135 = 0; it135 < t135.n; it135++) { Val c_455 = t135.a[it135];
{ if ((((!J.Eq(J.Get(c_455, N.@base, ref S[1679]), default(Val)) && ((J.Yn(p_453, ref S[1682]) + 0.4d) < J.N(J.Get(c_455, N.top, ref S[1683])))) && ((J.Yn(p_453, ref S[1686]) + 1d) > J.N(J.Get(c_455, N.@base, ref S[1687])))) && ((Math.Pow((J.Xn(p_453, ref S[1694]) - J.Xn(c_455, ref S[1695])), 2d) + Math.Pow((J.Zn(p_453, ref S[1696]) - J.Zn(c_455, ref S[1697])), 2d)) < Math.Pow((J.Gn(c_455, N.r, ref S[1698]) + (J.T(out double t137, J.Gn(self, N.girth, ref S[1699])) ? t137 : 0.55d)), 2d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Gloomling_79_fight(Val self, Val dt_456, Val G_457) { if (((((J.T(J.Get(self, N.errand, ref S[1700])) && (J.Gn(self, N.stun, ref S[1702]) <= 0d)) && !J.Eq(J.Get(self, N.mode, ref S[1703]), (Val)("lunge"))) && !J.Eq(J.Get(self, N.mode, ref S[1704]), (Val)("down"))) && !J.Eq(J.Get(self, N.mode, ref S[1705]), (Val)("tell")))) { Val q_477 = J.Get(self, N.errand, ref S[1706]);
double ex_478 = (J.Xn(J.Get(q_477, N.pos, ref S[1707]), ref S[1708]) - J.Xn(J.Get(self, N.pos, ref S[1709]), ref S[1710]));
double ez_479 = (J.Zn(J.Get(q_477, N.pos, ref S[1711]), ref S[1712]) - J.Zn(J.Get(self, N.pos, ref S[1713]), ref S[1714]));
double e_480 = (J.T(out double t138, Lib.Hypot(ex_478, ez_479)) ? t138 : 1d);
_ = J.Set(self, N.atkCd, ref S[1716], Lib.Max(J.Gn(self, N.atkCd, ref S[1715]), 0.5d));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1719]), N.rotation, ref S[1720]), N.y, ref S[1721], Lib.Atan2(ex_478, ez_479));
if ((e_480 > (J.Gn(q_477, N.r, ref S[1723]) + 1.1d))) { _ = J.M(self, N.step, ref S[1724], (ex_478 / e_480), (ez_479 / e_480), dt_456, G_457, 6.5d);
}
return (Val)(true);
}
Val p_458 = J.Get(self, N.pos, ref S[1725]);
Val pl_459 = J.Get(G_457, N.player, ref S[1726]);
Val dk_460 = (((J.T(J.Get(G_457, N.decoy, ref S[1727])) && (J.N(J.Get(J.Get(G_457, N.decoy, ref S[1730]), N.t, ref S[1731])) > 0d)) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_457, N.decoy, ref S[1740]), N.pos, ref S[1741]), ref S[1742]) - J.Xn(p_458, ref S[1743])), (J.Zn(J.Get(J.Get(G_457, N.decoy, ref S[1744]), N.pos, ref S[1745]), ref S[1746]) - J.Zn(p_458, ref S[1747]))) < 16d)) ? J.Get(J.Get(G_457, N.decoy, ref S[1748]), N.pos, ref S[1749]) : Val.Null);
Val tq_461 = (J.T(out Val t140, dk_460) ? t140 : J.Get(pl_459, N.pos, ref S[1750]));
double dx_462 = (J.Xn(tq_461, ref S[1751]) - J.Xn(p_458, ref S[1752]));
double dz_463 = (J.Zn(tq_461, ref S[1753]) - J.Zn(p_458, ref S[1754]));
double d_464 = (J.T(out double t141, Lib.Hypot(dx_462, dz_463)) ? t141 : 0.001d);
double slow_465 = ((J.Gn(self, N.soak, ref S[1756]) > 0d) ? 0.45d : 1d);
_ = J.Set(self, N.atkCd, ref S[1758], (J.Gn(self, N.atkCd, ref S[1757]) - J.N(dt_456)));
_ = J.Set(self, N.mt, ref S[1760], (J.N(J.Get(self, N.mt, ref S[1759])) - J.N(dt_456)));
if (J.Eq(J.Get(self, N.mode, ref S[1761]), (Val)("down"))) { _ = J.Set(self, N.open, ref S[1763], (J.N(J.Get(self, N.open, ref S[1762])) - J.N(dt_456)));
if ((J.Gn(self, N.stun, ref S[1765]) <= 0d)) { _ = J.M(self, N.step, ref S[1766], J.X(J.Get(self, N.lunge, ref S[1767]), ref S[1768]), J.Z(J.Get(self, N.lunge, ref S[1769]), ref S[1770]), dt_456, G_457, 1d);
}
_ = J.M(J.Get(self, N.lunge, ref S[1771]), N.multiplyScalar, ref S[1772], Lib.Max(0d, (1d - (5d * J.N(dt_456)))));
if ((J.N(J.Get(self, N.open, ref S[1774])) <= 0d)) { _ = J.Set(self, N.open, ref S[1775], 0d);
_ = J.Set(self, N.mode, ref S[1776], "stalk");
_ = J.Set(self, N.atkCd, ref S[1777], 0.8d);
_ = J.Set(self, N.hopT, ref S[1778], 0.35d);
}
return (Val)(true);
}
if ((J.Gn(self, N.stun, ref S[1780]) > 0d)) { _ = J.M(self, N.letGo, ref S[1781], G_457);
if (!J.Eq(J.Get(self, N.mode, ref S[1782]), (Val)("roam"))) { _ = J.Set(self, N.mode, ref S[1783], "stalk");
}
return (Val)(true);
}
if (((J.N(J.Get(self, N.burn, ref S[1785])) > 0d) && !J.T(J.Get(self, N.poise, ref S[1786])))) { _ = J.M(self, N.letGo, ref S[1787], G_457);
_ = J.Set(self, N.mode, ref S[1788], "stalk");
_ = J.Set(self, N.atkCd, ref S[1790], Lib.Max(J.Gn(self, N.atkCd, ref S[1789]), 0.8d));
_ = J.Set(self, N.runA, ref S[1793], ((J.NN(out Val t142, J.Get(self, N.runA, ref S[1791])) ? J.N(t142) : (Lib.Random() * 6.28d)) + ((Lib.Sin((J.N(J.Get(self, N.t, ref S[1792])) * 9d)) * 9d) * J.N(dt_456))));
double a_481 = J.Gn(self, N.runA, ref S[1794]);
if (!J.T(J.M(self, N.step, ref S[1795], Lib.Sin(a_481), Lib.Cos(a_481), dt_456, G_457, 8d))) { _ = J.Set(self, N.runA, ref S[1797], (J.Gn(self, N.runA, ref S[1796]) + 2.2d));
}
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1800]), N.rotation, ref S[1801]), N.y, ref S[1802], a_481);
return (Val)(true);
}
if (J.T((J.NN(out Val t144, J.Get(G_457, N.glim, ref S[1803])) ? J.M(t144, N.fears, ref S[1804], self) : default(Val)))) { _ = J.M(self, N.letGo, ref S[1805], G_457);
_ = J.Set(self, N.mode, ref S[1806], "roam");
return (Val)(false);
}
if (J.Eq(J.Get(self, N.mode, ref S[1807]), (Val)("lunge"))) { _ = J.Set(p_458, N.x, ref S[1811], (J.Xn(p_458, ref S[1808]) + (J.Xn(J.Get(self, N.lunge, ref S[1809]), ref S[1810]) * J.N(dt_456))));
_ = J.Set(p_458, N.z, ref S[1815], (J.Zn(p_458, ref S[1812]) + (J.Zn(J.Get(self, N.lunge, ref S[1813]), ref S[1814]) * J.N(dt_456))));
double gy_482 = M_world.groundAt_145(J.Xn(p_458, ref S[1816]), J.Zn(p_458, ref S[1817]), (J.Yn(p_458, ref S[1818]) + 1.5d));
if (((gy_482 < (-100000000d)) || (gy_482 < (J.Yn(p_458, ref S[1820]) - 2.5d)))) { _ = J.M(self, N.letGo, ref S[1821], G_457);
_ = J.Set(self, N.mode, ref S[1822], "roam");
_ = J.Set(self, N.air, ref S[1823], true);
_ = J.M(J.Get(self, N.vel, ref S[1824]), N.set, ref S[1825], J.X(J.Get(self, N.lunge, ref S[1826]), ref S[1827]), 3d, J.Z(J.Get(self, N.lunge, ref S[1828]), ref S[1829]));
return (Val)(true);
}
_ = J.Set(p_458, N.y, ref S[1830], gy_482);
if (J.T(J.M(self, N.bonk, ref S[1831], G_457))) { _ = J.Set(p_458, N.x, ref S[1835], (J.Xn(p_458, ref S[1832]) - (J.Xn(J.Get(self, N.lunge, ref S[1833]), ref S[1834]) * J.N(dt_456))));
_ = J.Set(p_458, N.z, ref S[1839], (J.Zn(p_458, ref S[1836]) - (J.Zn(J.Get(self, N.lunge, ref S[1837]), ref S[1838]) * J.N(dt_456))));
_ = J.M(self, N.tumble, ref S[1840], G_457, false);
return (Val)(true);
}
if ((Lib.Random() < (J.N(dt_456) * 40d))) { _ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[1841], J.X(p_458, ref S[1842]), (J.Yn(p_458, ref S[1843]) + 0.5d), J.Z(p_458, ref S[1844])), J.O(L7, 0d, 1d, 0d), J.O(L8, 16751178d, 0.35d, 0.4d));
}
if ((!J.T(J.Get(G_457, N.peace, ref S[1845])) && (Math.Abs((J.Yn(J.Get(pl_459, N.pos, ref S[1849]), ref S[1850]) - J.Yn(p_458, ref S[1851]))) < 1.7d))) { double e_483 = Lib.Hypot((J.Xn(J.Get(pl_459, N.pos, ref S[1852]), ref S[1853]) - J.Xn(p_458, ref S[1854])), (J.Zn(J.Get(pl_459, N.pos, ref S[1855]), ref S[1856]) - J.Zn(p_458, ref S[1857])));
if (((J.Gn(pl_459, N.dodgeT, ref S[1859]) > 0d) && (e_483 < J.N(J.Add((Val)(3.9d), (J.T(out Val t146, J.Get(self, N.reach, ref S[1861])) ? t146 : (Val)(0d))))))) { _ = J.Set(self, N.beaten, ref S[1862], true);
}
if ((J.T(J.Get(self, N.beaten, ref S[1863])) && (e_483 > (J.NN(out Val t148, J.Get(self, N.lastE, ref S[1865])) ? J.N(t148) : 99d)))) { _ = J.M(self, N.tumble, ref S[1866], G_457, true);
return (Val)(true);
}
_ = J.Set(self, N.lastE, ref S[1867], e_483);
if ((((!J.T(dk_460) && !J.T(J.Get(self, N.beaten, ref S[1868]))) && (e_483 < J.N((J.T(out Val t150, J.Get(self, N.reach, ref S[1870])) ? t150 : (Val)(1.45d))))) && (J.Gn(pl_459, N.iframes, ref S[1872]) <= 0d))) { _ = J.M(pl_459, N.hurt, ref S[1873], p_458, G_457);
_ = J.Set(self, N.mt, ref S[1874], 0d);
}
}
if ((J.N(J.Get(self, N.mt, ref S[1876])) <= 0d)) { if (J.T(J.Get(self, N.beaten, ref S[1877]))) { _ = J.M(self, N.tumble, ref S[1878], G_457, true);
return (Val)(true);
}
_ = J.M(self, N.letGo, ref S[1879], G_457);
_ = J.Set(self, N.mode, ref S[1880], "rest");
_ = J.Set(self, N.mt, ref S[1881], 0.7d);
}
return (Val)(true);
}
Val sees_466 = (J.T(out Val t151, (J.T(out Val t152, (Val)(((!J.T(J.Get(G_457, N.peace, ref S[1882])) && !J.T(J.Get(pl_459, N.frozen, ref S[1883]))) && (Math.Abs((J.Yn(tq_461, ref S[1886]) - J.Yn(p_458, ref S[1887]))) < 6d)))) ? (J.T(out Val t154, J.Get(self, N.fearless, ref S[1888])) ? t154 : (Val)(!J.T(J.M(G_457, N.inLight, ref S[1889], J.X(tq_461, ref S[1890]), J.Z(tq_461, ref S[1891]), 1.5d)))) : t152)) ? (Val)(!(J.T(J.Get(G_457, N.masked, ref S[1892])) && !J.T(dk_460))) : t151);
Val light_467 = (J.T(J.Get(self, N.fearless, ref S[1893])) ? Val.Null : J.M(G_457, N.lightPushAt, ref S[1894], J.X(p_458, ref S[1895]), J.Z(p_458, ref S[1896])));
if (((J.T(light_467) || !J.T(sees_466)) || (d_464 > 20d))) { _ = J.M(self, N.letGo, ref S[1897], G_457);
_ = J.Set(self, N.mode, ref S[1898], "roam");
return (Val)(false);
}
if (J.Eq(J.Get(self, N.mode, ref S[1899]), (Val)("roam"))) { if ((d_464 > 16d)) { return (Val)(false);
}
_ = J.M(self, N.notice, ref S[1900], G_457);
}
double ux_468 = (dx_462 / d_464);
double uz_469 = (dz_463 / d_464);
double face_470 = Lib.Atan2(ux_468, uz_469);
if (J.Eq(J.Get(self, N.mode, ref S[1901]), (Val)("tell"))) { if ((J.N(J.Get(self, N.mt, ref S[1903])) > 0.14d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[1906]), N.rotation, ref S[1907]), N.y, ref S[1908], face_470);
_ = J.M(J.Get(self, N.lunge, ref S[1909]), N.set, ref S[1910], ux_468, 0d, uz_469);
}
if ((Lib.Random() < (J.N(dt_456) * 26d))) { _ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[1911], (J.Xn(p_458, ref S[1912]) + ((Lib.Random() - 0.5d) * 1.4d)), (J.Yn(p_458, ref S[1913]) + 0.2d), (J.Zn(p_458, ref S[1914]) + ((Lib.Random() - 0.5d) * 1.4d))), J.O(L7, 0d, 2.4d, 0d), J.O(L8, 16752714d, 0.4d, 0.3d));
}
if (((J.N(J.Get(self, N.mt, ref S[1916])) <= 0d) && J.T(J.Get(self, N.whack, ref S[1917])))) { _ = J.Set(self, N.mode, ref S[1918], "whack");
_ = J.Set(self, N.mt, ref S[1919], 0.24d);
_ = M_audio.sfx_20((Val)("dodge"), 0.6d);
_ = M_fx.burst_22(J.M(v3_37, N.set, ref S[1920], (J.Xn(p_458, ref S[1921]) + (J.Xn(J.Get(self, N.lunge, ref S[1922]), ref S[1923]) * 1.6d)), (J.Yn(p_458, ref S[1924]) + 0.3d), (J.Zn(p_458, ref S[1925]) + (J.Zn(J.Get(self, N.lunge, ref S[1926]), ref S[1927]) * 1.6d))), J.O(L21, 10d, 12101784d, 4d, 0.4d, 0.35d, true));
if ((((!J.T(J.Get(G_457, N.peace, ref S[1928])) && !J.T(dk_460)) && (d_464 < 2.7d)) && (Math.Abs((J.Yn(J.Get(pl_459, N.pos, ref S[1932]), ref S[1933]) - J.Yn(p_458, ref S[1934]))) < 1.6d))) { if ((J.Gn(pl_459, N.dodgeT, ref S[1936]) > 0d)) { _ = J.M(self, N.tumble, ref S[1937], G_457, true);
} else if (((((ux_468 * J.Xn(J.Get(self, N.lunge, ref S[1942]), ref S[1943])) + (uz_469 * J.Zn(J.Get(self, N.lunge, ref S[1944]), ref S[1945]))) > 0.25d) && (J.Gn(pl_459, N.iframes, ref S[1947]) <= 0d))) { _ = J.M(pl_459, N.hurt, ref S[1948], p_458, G_457);
}

}
return (Val)(true);
}
if ((J.N(J.Get(self, N.mt, ref S[1950])) <= 0d)) { _ = J.Set(self, N.mode, ref S[1951], "lunge");
_ = J.Set(self, N.mt, ref S[1953], (J.T(out double t156, J.Gn(self, N.lungeT, ref S[1952])) ? t156 : 0.5d));
_ = J.Set(self, N.beaten, ref S[1954], false);
_ = J.Set(self, N.lastE, ref S[1955], 99d);
_ = J.M(J.Get(self, N.lunge, ref S[1956]), N.setLength, ref S[1957], ((J.T(out double t157, J.Gn(self, N.rush, ref S[1958])) ? t157 : 16.5d) * slow_465));
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
return (Val)(true);
}
if (J.Eq(J.Get(self, N.mode, ref S[1959]), (Val)("whack"))) { if ((J.N(J.Get(self, N.mt, ref S[1961])) <= 0d)) { _ = J.M(self, N.letGo, ref S[1962], G_457);
_ = J.Set(self, N.mode, ref S[1963], "rest");
_ = J.Set(self, N.mt, ref S[1964], 0.75d);
}
return (Val)(true);
}
if (J.Eq(J.Get(self, N.mode, ref S[1965]), (Val)("rest"))) { if ((J.N(J.Get(self, N.mt, ref S[1967])) <= 0d)) { _ = J.Set(self, N.mode, ref S[1968], "stalk");
_ = J.Set(self, N.atkCd, ref S[1969], (1.1d + (Lib.Random() * 0.8d)));
}
return (Val)(true);
}
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1972]), N.rotation, ref S[1973]), N.y, ref S[1974], face_470);
Val want_471 = (J.T(out Val t159, J.Get(self, N.want, ref S[1975])) ? t159 : (Val)(4.8d));
double near_472 = ((d_464 < (J.N(want_471) - 0.8d)) ? (-1d) : ((d_464 > J.N(J.Add(want_471, (Val)(1.2d)))) ? 1d : 0d));
double round_473 = (((near_472 > 0d) && (d_464 > J.N(J.Add(want_471, (Val)(3.2d))))) ? 0.25d : 0.8d);
double mx_474 = ((ux_468 * near_472) - ((uz_469 * J.N(J.Get(self, N.side, ref S[1976]))) * round_473));
double mz_475 = ((uz_469 * near_472) + ((ux_468 * J.N(J.Get(self, N.side, ref S[1977]))) * round_473));
{ Arr t160 = J.It(J.Get(G_457, N.gloomlings, ref S[1978])); for (int it160 = 0; it160 < t160.n; it160++) { Val g_484 = t160.a[it160];
{ if (((!J.Eq(g_484, self) && !J.T(J.Get(g_484, N.dead, ref S[1979]))) && J.T(J.Get(g_484, N.fighter, ref S[1980])))) { double ex_485 = (J.Xn(p_458, ref S[1981]) - J.Xn(J.Get(g_484, N.pos, ref S[1982]), ref S[1983]));
double ez_486 = (J.Zn(p_458, ref S[1984]) - J.Zn(J.Get(g_484, N.pos, ref S[1985]), ref S[1986]));
double e_487 = Lib.Hypot(ex_485, ez_486);
if (((e_487 < 2.6d) && (e_487 > 0.01d))) { _ = (mx_474 += ((ex_485 / e_487) * 0.9d));
_ = (mz_475 += ((ez_486 / e_487) * 0.9d));
}
}
} } }
double ml_476 = (J.T(out double t161, Lib.Hypot(mx_474, mz_475)) ? t161 : 1d);
if (!J.T(J.M(self, N.step, ref S[1987], (mx_474 / ml_476), (mz_475 / ml_476), dt_456, G_457, (((d_464 > 8d) ? 6d : 3.6d) * slow_465)))) { _ = J.Set(self, N.side, ref S[1989], (J.N(J.Get(self, N.side, ref S[1988])) * (-1d)));
}
if ((((((J.Gn(self, N.atkCd, ref S[1991]) <= 0d) && (d_464 < J.N((J.T(out Val t163, J.Get(self, N.far, ref S[1993])) ? t163 : (Val)(6.8d))))) && !J.T(J.Get(G_457, N.gloomTurn, ref S[1994]))) && !(J.Gn(G_457, N.gloomRest, ref S[1996]) > 0d)) && (Math.Abs((J.Yn(tq_461, ref S[1999]) - J.Yn(p_458, ref S[2000]))) < 1.7d))) { _ = J.Set(G_457, N.gloomTurn, ref S[2001], self);
_ = J.Set(self, N.mode, ref S[2002], "tell");
_ = J.Set(self, N.whack, ref S[2005], (J.T(out Val t164, (J.T(out Val t165, (J.T(out Val t166, J.Get(self, N.rig, ref S[2003])) ? (Val)(!J.T(J.Get(self, N.shell, ref S[2004]))) : t166)) ? (Val)((d_464 < 3.6d)) : t165)) ? (Val)((Lib.Random() < 0.7d)) : t164));
_ = J.Set(self, N.mt, ref S[2007], J.Get(self, N.tellT, ref S[2006]));
_ = J.M(J.Get(self, N.lunge, ref S[2008]), N.set, ref S[2009], ux_468, 0d, uz_469);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
}
return (Val)(true);
}
public static Val Gloomling_79_update(Val self, Val dt_488, Val G_489) { if (J.T(J.Get(self, N.dead, ref S[2010]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[2011], dt_488);
Val p_490 = J.Get(self, N.pos, ref S[2012]);
Val pl_491 = J.Get(G_489, N.player, ref S[2013]);
if ((J.T(J.Get(self, N.fighter, ref S[2014])) && J.T(J.Get(self, N.air, ref S[2015])))) { _ = J.M(self, N.letGo, ref S[2016], G_489);
if ((J.Eq(J.Get(self, N.mode, ref S[2017]), (Val)("tell")) || J.Eq(J.Get(self, N.mode, ref S[2018]), (Val)("lunge")))) { _ = J.Set(self, N.mode, ref S[2019], "stalk");
}
}
if ((((J.T(J.Get(self, N.fighter, ref S[2020])) && !J.T(J.Get(self, N.air, ref S[2021]))) && (M_world.groundAt_145(J.Xn(p_490, ref S[2025]), J.Zn(p_490, ref S[2026]), (J.Yn(p_490, ref S[2027]) + 1.5d)) > (-100000000d))) && J.T(J.M(self, N.fight, ref S[2028], dt_488, G_489)))) { _ = J.M(self, N.pose, ref S[2029], dt_488);
return default(Val);
}
if (!J.T(J.M(self, N.fall, ref S[2030], dt_488, G_489))) { Val dk_492 = (((J.T(J.Get(G_489, N.decoy, ref S[2031])) && (J.N(J.Get(J.Get(G_489, N.decoy, ref S[2034]), N.t, ref S[2035])) > 0d)) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_489, N.decoy, ref S[2044]), N.pos, ref S[2045]), ref S[2046]) - J.Xn(p_490, ref S[2047])), (J.Zn(J.Get(J.Get(G_489, N.decoy, ref S[2048]), N.pos, ref S[2049]), ref S[2050]) - J.Zn(p_490, ref S[2051]))) < 16d)) ? J.Get(J.Get(G_489, N.decoy, ref S[2052]), N.pos, ref S[2053]) : Val.Null);
Val tq_493 = (J.T(out Val t167, dk_492) ? t167 : J.Get(pl_491, N.pos, ref S[2054]));
double dx_494 = (J.Xn(tq_493, ref S[2055]) - J.Xn(p_490, ref S[2056]));
double dz_495 = (J.Zn(tq_493, ref S[2057]) - J.Zn(p_490, ref S[2058]));
double d_496 = Lib.Hypot(dx_494, dz_495);
double mx_497 = 0d;
double mz_498 = 0d;
double sp_499 = 0d;
Val lightPush_500 = (J.T(J.Get(self, N.fearless, ref S[2059])) ? Val.Null : J.M(G_489, N.lightPushAt, ref S[2060], J.X(p_490, ref S[2061]), J.Z(p_490, ref S[2062])));
if ((J.Gn(self, N.stun, ref S[2064]) > 0d)) { _ = (sp_499 = 0d);
} else if (J.T(lightPush_500)) { _ = (mx_497 = J.Xn(lightPush_500, ref S[2065]));
_ = (mz_498 = J.Zn(lightPush_500, ref S[2066]));
_ = (sp_499 = 5d);
} else if (((d_496 < 13d) && J.T((J.NN(out Val t168, J.Get(G_489, N.glim, ref S[2067])) ? J.M(t168, N.fears, ref S[2068], self) : default(Val))))) { _ = (mx_497 = ((-dx_494) / (J.T(out double t169, d_496) ? t169 : 1d)));
_ = (mz_498 = ((-dz_495) / (J.T(out double t170, d_496) ? t170 : 1d)));
_ = (sp_499 = 4.9d);
} else if (((((!J.T(J.Get(G_489, N.peace, ref S[2069])) && (d_496 < 16d)) && (Math.Abs((J.Yn(tq_493, ref S[2072]) - J.Yn(p_490, ref S[2073]))) < 6d)) && (J.T(J.Get(self, N.fearless, ref S[2074])) || !J.T(J.M(G_489, N.inLight, ref S[2075], J.X(tq_493, ref S[2076]), J.Z(tq_493, ref S[2077]), 1.5d)))) && !(J.T(J.Get(G_489, N.masked, ref S[2078])) && !J.T(dk_492)))) { _ = (mx_497 = (dx_494 / d_496));
_ = (mz_498 = (dz_495 / d_496));
_ = (sp_499 = J.Gn(self, N.speed, ref S[2079]));
} else { _ = J.Set(self, N.wander, ref S[2081], J.Add(J.Get(self, N.wander, ref S[2080]), (Val)((((Lib.Random() - 0.5d) * J.N(dt_488)) * 3d))));
double hx_503 = (J.Xn(J.Get(self, N.home, ref S[2082]), ref S[2083]) - J.Xn(p_490, ref S[2084]));
double hz_504 = (J.Zn(J.Get(self, N.home, ref S[2085]), ref S[2086]) - J.Zn(p_490, ref S[2087]));
double hd_505 = Lib.Hypot(hx_503, hz_504);
if ((hd_505 > 6d)) { _ = (mx_497 = (hx_503 / hd_505));
_ = (mz_498 = (hz_504 / hd_505));
} else { _ = (mx_497 = Lib.Cos(J.N(J.Get(self, N.wander, ref S[2088]))));
_ = (mz_498 = Lib.Sin(J.N(J.Get(self, N.wander, ref S[2089]))));
}
_ = (sp_499 = 1.3d);
}



if ((J.Gn(self, N.soak, ref S[2091]) > 0d)) { _ = (sp_499 = (sp_499 * 0.4d));
if ((Lib.Random() < (J.N(dt_488) * 8d))) { _ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[2092], J.X(p_490, ref S[2093]), (J.Yn(p_490, ref S[2094]) + 1.2d), J.Z(p_490, ref S[2095])), J.O(L7, 0d, (-1d), 0d), J.O(L22, 9425151d, 0.5d, 0.25d, 8d));
}
}
double nx_501 = (J.Xn(p_490, ref S[2096]) + ((mx_497 * sp_499) * J.N(dt_488)));
double nz_502 = (J.Zn(p_490, ref S[2097]) + ((mz_498 * sp_499) * J.N(dt_488)));
if ((((M_world.groundAt_145(nx_501, nz_502, (J.Yn(p_490, ref S[2099]) + 1.5d)) > (-100000000d)) && !(((sp_499 < 5d) && !J.T(J.Get(self, N.fearless, ref S[2100]))) && J.T(J.M(G_489, N.inLight, ref S[2101], nx_501, nz_502, 0d)))) && !(J.T(J.Get(self, N.avoid, ref S[2102])) && J.T(J.M(self, N.avoid, ref S[2103], nx_501, nz_502))))) { _ = J.Set(p_490, N.x, ref S[2104], nx_501);
_ = J.Set(p_490, N.z, ref S[2105], nz_502);
}
_ = J.Set(p_490, N.y, ref S[2109], M_world.groundAt_145(J.Xn(p_490, ref S[2106]), J.Zn(p_490, ref S[2107]), (J.Yn(p_490, ref S[2108]) + 1.5d)));
if ((sp_499 > 0d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[2112]), N.rotation, ref S[2113]), N.y, ref S[2114], Lib.Atan2(mx_497, mz_498));
}
if ((((((!J.T(J.Get(self, N.fighter, ref S[2115])) && !J.T(J.Get(G_489, N.peace, ref S[2116]))) && !J.T(dk_492)) && (J.Gn(self, N.stun, ref S[2118]) <= 0d)) && (d_496 < J.N((J.NN(out Val t173, J.Get(self, N.reach, ref S[2120])) ? t173 : (Val)(1.45d))))) && (Math.Abs((J.Yn(J.Get(pl_491, N.pos, ref S[2124]), ref S[2125]) - J.Yn(p_490, ref S[2126]))) < 1.7d))) { _ = J.M(pl_491, N.hurt, ref S[2127], p_490, G_489);
}
}
if (J.T(J.Get(self, N.dead, ref S[2128]))) { return default(Val);
}
_ = J.M(self, N.pose, ref S[2129], dt_488);
return default(Val);
}
public static Val Gloomling_79_pose(Val self, Val dt_506) { if (J.T(J.Get(self, N.rig, ref S[2130]))) { _ = M_shapes.poseSootling_31(self, dt_506);
return default(Val);
}
if (J.T(J.Get(self, N.fighter, ref S[2131]))) { _ = J.M(self, N.fightPose, ref S[2132], dt_506);
return default(Val);
}
Val p_507 = J.Get(self, N.pos, ref S[2133]);
Val still_508 = (J.T(out Val t174, J.Get(self, N.air, ref S[2134])) ? t174 : (Val)((J.Gn(self, N.stun, ref S[2136]) > 0d)));
double hop_509 = (J.T(still_508) ? 0d : (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[2137])) * 6d))) * 0.45d));
double sq_510 = (J.T(still_508) ? 1d : (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2138])) * 12d)) * 0.08d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2139]), N.position, ref S[2140]), N.set, ref S[2141], J.X(p_507, ref S[2142]), (J.Yn(p_507, ref S[2143]) + hop_509), J.Z(p_507, ref S[2144]));
_ = J.M(J.Get(J.Get(self, N.body, ref S[2145]), N.scale, ref S[2146]), N.set, ref S[2147], (1d / sq_510), (sq_510 * ((J.Gn(self, N.hitT, ref S[2149]) > 0d) ? 0.6d : 1d)), (1d / sq_510));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[2150]), N.material, ref S[2151]), N.emissive, ref S[2152]), N.setHex, ref S[2153], ((J.Gn(self, N.hitT, ref S[2155]) > 0d) ? 16777215d : 1576750d));
return default(Val);
}
public static Val Gloomshell_84_ctor(Val self, Val pos_526, Val scene_527, Val isle_528) { _ = Gloomling_79_ctor(self, pos_526, scene_527, isle_528);
_ = J.Set(self, N.hp, ref S[2226], 2d);
_ = J.Set(self, N.speed, ref S[2227], 3.1d);
_ = J.Set(self, N.reach, ref S[2228], 1.9d);
_ = J.Set(self, N.rush, ref S[2229], 14d);
_ = J.Set(self, N.girth, ref S[2230], 0.9d);
_ = J.Set(self, N.tall, ref S[2231], 2.1d);
_ = J.Set(self, N.reward, ref S[2232], 6d);
_ = J.Set(self, N.shellHp, ref S[2233], 4d);
_ = J.Set(self, N.fighter, ref S[2234], true);
return default(Val);
}
public static Val Gloomshell_84_build(Val self, Val g_529) { _ = J.Set(self, N.rig, ref S[2235], M_shapes.potCrab_34());
_ = J.M(g_529, N.add, ref S[2236], J.Get(J.Get(self, N.rig, ref S[2237]), N.g, ref S[2238]));
_ = J.M(J.Get(g_529, N.scale, ref S[2239]), N.setScalar, ref S[2240], 0.92d);
_ = J.Set(self, N.shell, ref S[2244], J.Get(J.Get(J.Get(self, N.rig, ref S[2241]), N.p, ref S[2242]), N.pot, ref S[2243]));
return default(Val);
}
public static Val Gloomshell_84_damage(Val self, Val n_530, Val from_531, Val G_532, Val p74_3, Val p74_4) { Val knock_533 = J.Def(p74_3) ? p74_3 : (Val)(9d);
Val heavy_534 = J.Def(p74_4) ? p74_4 : (Val)(false);
if (((J.T(J.Get(self, N.dead, ref S[2245])) || (J.Gn(self, N.shellHp, ref S[2247]) <= 0d)) || (J.N(J.Get(self, N.frozen, ref S[2249])) > 0d))) { return Gloomling_79_damage(self, n_530, from_531, G_532, ((J.Gn(self, N.shellHp, ref S[2251]) > 0d) ? (Val)((J.N(knock_533) * 0.5d)) : knock_533), heavy_534);
}
_ = J.Set(self, N.shellHp, ref S[2254], (J.Gn(self, N.shellHp, ref S[2252]) - J.N((J.T(heavy_534) ? (Val)(4d) : J.Add(n_530, (Val)((J.Eq(J.Get(self, N.mode, ref S[2253]), (Val)("down")) ? 1d : 0d)))))));
_ = J.Set(self, N.hitT, ref S[2255], 0.16d);
_ = J.Set(self, N.jolt, ref S[2256], 0.25d);
_ = J.M(G_532, N.hitStop, ref S[2257], 0.05d);
_ = J.M(G_532, N.shake, ref S[2258], 0.14d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.M(v3_37, N.set, ref S[2259], J.X(J.Get(self, N.pos, ref S[2260]), ref S[2261]), (J.Yn(J.Get(self, N.pos, ref S[2262]), ref S[2263]) + 1.4d), J.Z(J.Get(self, N.pos, ref S[2264]), ref S[2265])), J.O(L10, 10d, 13616368d, 6d, 0.35d, 0.35d));
if ((J.Gn(self, N.shellHp, ref S[2267]) <= 0d)) { _ = J.M(self, N.crack, ref S[2268], G_532);
} else { _ = J.M(G_532, N.hintOnce, ref S[2269], "shell", "That's somebody's cooking pot! Keep hitting it. Terra or a ground pound knocks it off in one go.", 7d);
}
return (Val)(true);
}
public static Val Gloomshell_84_crack(Val self, Val G_535) { _ = J.M(self, N.letGo, ref S[2270], G_535);
_ = J.M(J.Get(G_535, N.fight, ref S[2271]), N.toss, ref S[2272], J.Get(self, N.shell, ref S[2273]), 7d);
_ = J.Set(self, N.mode, ref S[2274], "stalk");
_ = J.Set(self, N.atkCd, ref S[2275], 1d);
_ = J.Set(self, N.stun, ref S[2276], 0.9d);
_ = J.Set(self, N.hopT, ref S[2277], 0.35d);
_ = J.Set(self, N.rush, ref S[2278], 19d);
_ = J.Set(self, N.reach, ref S[2279], 1.6d);
_ = J.Set(self, N.girth, ref S[2280], 0.7d);
_ = J.Set(self, N.tall, ref S[2281], 1.8d);
_ = J.Set(self, N.air, ref S[2282], true);
_ = J.M(J.Get(self, N.vel, ref S[2283]), N.set, ref S[2284], 0d, 7d, 0d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.M(G_535, N.shake, ref S[2285], 0.3d);
_ = M_fx.burst_22(J.M(v3_37, N.set, ref S[2286], J.X(J.Get(self, N.pos, ref S[2287]), ref S[2288]), (J.Yn(J.Get(self, N.pos, ref S[2289]), ref S[2290]) + 1.3d), J.Z(J.Get(self, N.pos, ref S[2291]), ref S[2292])), J.O(L23, 40d, 9076920d, 9d, 0.8d, 0.55d, 12d));
return default(Val);
}
public static Val Gloomshell_84_ignite(Val self, Val G_536) { if ((J.Gn(self, N.shellHp, ref S[2294]) <= 0d)) { _ = Gloomling_79_ignite(self, G_536);
}
return default(Val);
}
public static Val Gloomshell_84_pose(Val self, Val dt_537) { _ = M_shapes.posePot_35(self, dt_537);
return default(Val);
}
public static Val Gloomwing_85_ctor(Val self, Val pos_538, Val scene_539, Val isle_540) { _ = Gloomling_79_ctor(self, pos_538, scene_539, isle_540);
_ = J.Set(self, N.hp, ref S[2295], 2d);
_ = J.Set(self, N.reward, ref S[2296], 4d);
_ = J.Set(self, N.hover, ref S[2297], 4.4d);
_ = J.Set(self, N.mode, ref S[2298], "drift");
_ = J.Set(self, N.mt, ref S[2299], (Lib.Random() * 2d));
_ = J.Set(self, N.dive, ref S[2300], (Val)new Three.Vector3());
_ = J.Set(J.Tmp(out Val t183, J.Get(self, N.pos, ref S[2301])), N.y, ref S[2304], (J.Yn(t183, ref S[2302]) + J.Gn(self, N.hover, ref S[2303])));
_ = J.Set(self, N.ang, ref S[2305], (Lib.Random() * 6.28d));
return default(Val);
}
public static Val Gloomwing_85_build(Val self, Val g_541) { _ = J.Set(self, N.rig, ref S[2306], M_shapes.lampMoth_37());
_ = J.M(g_541, N.add, ref S[2307], J.Get(J.Get(self, N.rig, ref S[2308]), N.g, ref S[2309]));
_ = J.M(J.Get(g_541, N.scale, ref S[2310]), N.setScalar, ref S[2311], 0.85d);
return default(Val);
}
public static Val Gloomwing_85_update(Val self, Val dt_542, Val G_543) { if (J.T(J.Get(self, N.dead, ref S[2312]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[2313], dt_542);
Val p_544 = J.Get(self, N.pos, ref S[2314]);
Val pl_545 = J.Get(G_543, N.player, ref S[2315]);
_ = J.Set(self, N.mt, ref S[2317], (J.N(J.Get(self, N.mt, ref S[2316])) - J.N(dt_542)));
if ((J.T(J.Get(self, N.air, ref S[2318])) || (J.Gn(self, N.stun, ref S[2320]) > 0d))) { if ((!J.T(J.M(self, N.fall, ref S[2321], dt_542, G_543)) && (J.Gn(self, N.stun, ref S[2323]) <= 0d))) { _ = J.Set(self, N.mode, ref S[2324], "rise");
}
if (!J.T(J.Get(self, N.dead, ref S[2325]))) { _ = J.M(self, N.pose, ref S[2326], dt_542);
}
return default(Val);
}
double gy_546 = M_world.groundAt_145(J.Xn(p_544, ref S[2327]), J.Zn(p_544, ref S[2328]), (J.Yn(p_544, ref S[2329]) + 3d));
double floor_547 = ((gy_546 > (-100000000d)) ? gy_546 : J.Yn(J.Get(self, N.home, ref S[2330]), ref S[2331]));
double dx_548 = (J.Xn(J.Get(pl_545, N.pos, ref S[2332]), ref S[2333]) - J.Xn(p_544, ref S[2334]));
double dz_549 = (J.Zn(J.Get(pl_545, N.pos, ref S[2335]), ref S[2336]) - J.Zn(p_544, ref S[2337]));
double d_550 = Lib.Hypot(dx_548, dz_549);
double sp_551 = ((J.Gn(self, N.soak, ref S[2339]) > 0d) ? 0.45d : 1d);
Val lit_552 = J.M(G_543, N.inLight, ref S[2340], J.X(p_544, ref S[2341]), J.Z(p_544, ref S[2342]), 0d);
if (J.Eq(J.Get(self, N.mode, ref S[2343]), (Val)("rise"))) { _ = J.Set(p_544, N.y, ref S[2345], (J.Yn(p_544, ref S[2344]) + (5d * J.N(dt_542))));
if ((J.Yn(p_544, ref S[2348]) >= (floor_547 + J.Gn(self, N.hover, ref S[2349])))) { _ = J.Set(self, N.mode, ref S[2350], "drift");
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2351]), (Val)("drift"))) { bool seen_553 = (((((!J.T(J.Get(G_543, N.peace, ref S[2352])) && (d_550 < 20d)) && !J.T((J.NN(out Val t184, J.Get(G_543, N.glim, ref S[2353])) ? J.M(t184, N.fears, ref S[2354], self) : default(Val)))) && !J.T(lit_552)) && !J.T(J.M(G_543, N.inLight, ref S[2355], J.X(J.Get(pl_545, N.pos, ref S[2356]), ref S[2357]), J.Z(J.Get(pl_545, N.pos, ref S[2358]), ref S[2359]), 1.5d))) && (Math.Abs((J.Yn(J.Get(pl_545, N.pos, ref S[2362]), ref S[2363]) - floor_547)) < 9d));
Val tx_554 = default(Val);
Val tz_555 = default(Val);
if (seen_553) { _ = (tx_554 = (Val)((J.Xn(J.Get(pl_545, N.pos, ref S[2364]), ref S[2365]) - ((dx_548 / (J.T(out double t185, d_550) ? t185 : 1d)) * 7d))));
_ = (tz_555 = (Val)((J.Zn(J.Get(pl_545, N.pos, ref S[2366]), ref S[2367]) - ((dz_549 / (J.T(out double t186, d_550) ? t186 : 1d)) * 7d))));
} else { _ = J.Set(self, N.ang, ref S[2369], (J.Gn(self, N.ang, ref S[2368]) + (J.N(dt_542) * 0.5d)));
_ = (tx_554 = (Val)((J.Xn(J.Get(self, N.home, ref S[2370]), ref S[2371]) + (Lib.Cos(J.Gn(self, N.ang, ref S[2372])) * 5d))));
_ = (tz_555 = (Val)((J.Zn(J.Get(self, N.home, ref S[2373]), ref S[2374]) + (Lib.Sin(J.Gn(self, N.ang, ref S[2375])) * 5d))));
}
double ex_556 = (J.N(tx_554) - J.Xn(p_544, ref S[2376]));
double ez_557 = (J.N(tz_555) - J.Zn(p_544, ref S[2377]));
double ed_558 = (J.T(out double t187, Lib.Hypot(ex_556, ez_557)) ? t187 : 1d);
double v_559 = (Lib.Min((ed_558 * 2d), 6d) * sp_551);
_ = J.Set(p_544, N.x, ref S[2379], (J.Xn(p_544, ref S[2378]) + (((ex_556 / ed_558) * v_559) * J.N(dt_542))));
_ = J.Set(p_544, N.z, ref S[2381], (J.Zn(p_544, ref S[2380]) + (((ez_557 / ed_558) * v_559) * J.N(dt_542))));
_ = J.Set(p_544, N.y, ref S[2386], (J.Yn(p_544, ref S[2382]) + ((((floor_547 + J.Gn(self, N.hover, ref S[2383])) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2384])) * 2d)) * 0.4d)) - J.Yn(p_544, ref S[2385])) * Lib.Min(1d, (J.N(dt_542) * 3d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2389]), N.rotation, ref S[2390]), N.y, ref S[2391], Lib.Atan2((seen_553 ? dx_548 : ex_556), (seen_553 ? dz_549 : ez_557)));
if (((seen_553 && (d_550 < 10d)) && (J.N(J.Get(self, N.mt, ref S[2393])) <= 0d))) { _ = J.Set(self, N.mode, ref S[2394], "aim");
_ = J.Set(self, N.mt, ref S[2395], 0.65d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2396]), (Val)("aim"))) { _ = J.Set(p_544, N.y, ref S[2398], (J.Yn(p_544, ref S[2397]) + (1.4d * J.N(dt_542))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2401]), N.rotation, ref S[2402]), N.y, ref S[2403], Lib.Atan2(dx_548, dz_549));
_ = J.Set(self, N.hitT, ref S[2404], 0.05d);
if ((J.N(J.Get(self, N.mt, ref S[2406])) <= 0d)) { _ = J.M(J.M(J.M(J.Get(self, N.dive, ref S[2407]), N.set, ref S[2408], (J.Xn(J.Get(pl_545, N.pos, ref S[2409]), ref S[2410]) - J.Xn(p_544, ref S[2411])), ((J.Yn(J.Get(pl_545, N.pos, ref S[2412]), ref S[2413]) + 1d) - J.Yn(p_544, ref S[2414])), (J.Zn(J.Get(pl_545, N.pos, ref S[2415]), ref S[2416]) - J.Zn(p_544, ref S[2417]))), N.normalize, ref S[2418]), N.multiplyScalar, ref S[2419], (17d * sp_551));
_ = J.Set(self, N.mode, ref S[2420], "dive");
_ = J.Set(self, N.mt, ref S[2421], 1d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2422]), (Val)("dive"))) { _ = J.M(p_544, N.addScaledVector, ref S[2423], J.Get(self, N.dive, ref S[2424]), dt_542);
if ((J.Yn(p_544, ref S[2426]) < (floor_547 + 0.6d))) { _ = J.Set(p_544, N.y, ref S[2427], (floor_547 + 0.6d));
_ = J.Set(self, N.mt, ref S[2428], 0d);
}
if (((!J.T(J.Get(G_543, N.peace, ref S[2429])) && (Lib.Hypot(dx_548, dz_549) < 1.4d)) && (Math.Abs(((J.Yn(J.Get(pl_545, N.pos, ref S[2433]), ref S[2434]) + 1d) - J.Yn(p_544, ref S[2435]))) < 1.6d))) { _ = J.M(pl_545, N.hurt, ref S[2436], p_544, G_543);
_ = J.Set(self, N.mt, ref S[2437], 0d);
}
if (((J.N(J.Get(self, N.mt, ref S[2439])) <= 0d) || J.T(lit_552))) { _ = J.Set(self, N.mode, ref S[2440], "rise");
_ = J.Set(self, N.mt, ref S[2441], 2.2d);
}
}



_ = J.M(self, N.pose, ref S[2442], dt_542);
return default(Val);
}
public static Val Gloomwing_85_pose(Val self, Val dt_560) { _ = M_shapes.poseMoth_38(self, dt_560);
return default(Val);
}
public static Val Gloomwing_85_landed(Val self) { _ = J.Set(self, N.stun, ref S[2444], Lib.Max(J.Gn(self, N.stun, ref S[2443]), 3d));
_ = M_audio.sfx_20((Val)("land"), default(Val));
return default(Val);
}
public static Val Gloomwing_85_damage(Val self, Val n_561, Val from_562, Val G_563, Val knock_564, Val heavy_565) { Val r_566 = Gloomling_79_damage(self, n_561, from_562, G_563, knock_564, heavy_565);
if (!J.T(J.Get(self, N.dead, ref S[2445]))) { _ = J.Set(self, N.stun, ref S[2447], Lib.Max(J.Gn(self, N.stun, ref S[2446]), 1.2d));
}
return r_566;
}
public static Val Heart_92_ctor(Val self, Val pos_648, Val scene_649, Val p92_2) { Val scale_650 = J.Def(p92_2) ? p92_2 : (Val)(1d);
Val rk_656 = default(Val);
_ = J.Set(self, N.pos, ref S[2519], J.M(pos_648, N.clone, ref S[2518]));
_ = J.Set(self, N.ready, ref S[2520], false);
_ = J.Set(self, N.awake, ref S[2521], false);
_ = J.Set(self, N.t, ref S[2522], 0d);
_ = J.Set(self, N.wave, ref S[2523], 0d);
Val g_651 = (Val)new Three.Group();
_ = J.M(J.Get(g_651, N.position, ref S[2524]), N.copy, ref S[2525], pos_648);
_ = J.M(J.Get(g_651, N.scale, ref S[2526]), N.setScalar, ref S[2527], scale_650);
Val stone_652 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 10130598d)));
Val dais_653 = (Val)new Three.Mesh(J.C(daisGeo_88), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L24, 11577786d, true))));
_ = J.Set(dais_653, N.receiveShadow, ref S[2528], true);
_ = J.M(g_651, N.add, ref S[2529], dais_653);
Val rm_654 = (Val)new Three.MeshBasicMaterial(J.O(L11, 3816533d));
Val ring_655 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(3.4d, 0.075d, 8d, 72d), rm_654);
_ = J.Set(J.Get(ring_655, N.rotation, ref S[2531]), N.x, ref S[2532], (Math.PI / 2d));
_ = J.Set(J.Get(ring_655, N.position, ref S[2534]), N.y, ref S[2535], 0.47d);
_ = J.M(g_651, N.add, ref S[2536], ring_655);
_ = J.Set(self, N.ring, ref S[2537], ring_655);
{ double i_657 = 0d;
for (; (i_657 < 3d); i_657++) { { double a_658 = (((i_657 / 3d) * 6.283d) + 0.5d);
Val m_659 = (Val)new Three.Mesh((Val)new Three.CapsuleGeometry(0.05d, 2d, 4d, 8d), rm_654);
_ = J.M(J.Get(m_659, N.rotation, ref S[2538]), N.set, ref S[2539], 0d, (-a_658), (Math.PI / 2d), "YXZ");
_ = J.M(J.Get(m_659, N.position, ref S[2540]), N.set, ref S[2541], (Lib.Cos(a_658) * 2.3d), 0.46d, (Lib.Sin(a_658) * 2.3d));
_ = J.M(g_651, N.add, ref S[2542], m_659);
} } }
_ = J.Set(self, N.mat, ref S[2543], M_shaders.shiny_9(J.O(L25, 3882844d, 1053215d, 0.18d, 0.15d)));
rk_656 = J.Set(self, N.rimK, ref S[2544], J.O(L26, 0d));
_ = J.Set(J.Get(self, N.mat, ref S[2553]), N.onBeforeCompile, ref S[2554], J.F1((_93, sh_660) => { _ = J.Set(J.Get(sh_660, N.uniforms, ref S[2547]), N.rimK, ref S[2548], rk_656);
_ = J.Set(sh_660, N.fragmentShader, ref S[2552], J.M(J.M(J.Get(sh_660, N.fragmentShader, ref S[2549]), N.replace, ref S[2550], "#include <common>", "#include <common>\nuniform float rimK;"), N.replace, ref S[2551], "#include <opaque_fragment>", "float gf = clamp(dot(normal, normalize(vViewPosition)), 0.0, 1.0); outgoingLight += mix(vec3(0.30, 0.34, 0.62), vec3(1.0, 0.62, 0.28), rimK) * (pow(1.0 - gf, 2.0) * 0.55 + 0.10 * smoothstep(0.75, 1.0, gf));\n#include <opaque_fragment>"));
return default(Val);
}));
_ = J.Set(J.Get(self, N.mat, ref S[2556]), N.customProgramCacheKey, ref S[2557], J.F0((_94) => (Val)("heartgem")));
_ = J.Set(self, N.crystal, ref S[2559], (Val)new Three.Mesh(J.C(gemGeo_89), J.Get(self, N.mat, ref S[2558])));
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2562]), N.position, ref S[2563]), N.y, ref S[2564], 5d);
_ = J.Set(J.Get(self, N.crystal, ref S[2566]), N.castShadow, ref S[2567], true);
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2570]), N.userData, ref S[2571]), N.crisp, ref S[2572], true);
_ = J.M(g_651, N.add, ref S[2573], J.Get(self, N.crystal, ref S[2574]));
_ = J.Set(self, N.shards, ref S[2575], J.A());
{ double i_661 = 0d;
for (; (i_661 < 5d); i_661++) { { Val s_662 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.35d, 0d), J.Get(self, N.mat, ref S[2576]));
_ = J.M(g_651, N.add, ref S[2577], s_662);
_ = J.M(J.Get(self, N.shards, ref S[2578]), N.push, ref S[2579], s_662);
} } }
_ = J.Set(self, N.glow, ref S[2580], M_fx.glowSprite_24((Val)(16765562d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[2583]), N.position, ref S[2584]), N.y, ref S[2585], 5d);
_ = J.M(g_651, N.add, ref S[2586], J.Get(self, N.glow, ref S[2587]));
_ = J.Set(self, N.runes, ref S[2588], J.A());
{ double i_663 = 0d;
for (; (i_663 < 3d); i_663++) { { double a_664 = (((i_663 / 3d) * 6.283d) + 0.5d);
Val st_665 = (Val)new Three.Mesh(J.C(steleGeo_90), stone_652);
_ = J.M(J.Get(st_665, N.position, ref S[2589]), N.set, ref S[2590], (Lib.Cos(a_664) * 4.3d), 0.35d, (Lib.Sin(a_664) * 4.3d));
_ = J.Set(J.Get(st_665, N.rotation, ref S[2592]), N.y, ref S[2593], (-a_664));
_ = J.Set(st_665, N.castShadow, ref S[2595], J.Set(st_665, N.receiveShadow, ref S[2594], true));
_ = J.M(g_651, N.add, ref S[2596], st_665);
Val m_666 = (Val)new Three.Mesh(J.C(glyphGeo_91, i_663), (Val)new Three.MeshBasicMaterial(J.O(L11, 2895428d)));
_ = J.M(J.Get(m_666, N.position, ref S[2597]), N.copy, ref S[2598], J.Get(st_665, N.position, ref S[2599]));
_ = J.Set(J.Get(m_666, N.rotation, ref S[2601]), N.y, ref S[2602], (-a_664));
_ = J.M(g_651, N.add, ref S[2603], m_666);
_ = J.M(J.Get(self, N.runes, ref S[2604]), N.push, ref S[2605], m_666);
} } }
_ = J.M(scene_649, N.add, ref S[2606], g_651);
_ = J.Set(self, N.obj, ref S[2607], g_651);
_ = J.M(M_world.colliders_155, N.push, ref S[2608], J.O(L12, J.X(pos_648, ref S[2609]), J.Z(pos_648, ref S[2610]), (1.2d * J.N(scale_650)), (J.Yn(pos_648, ref S[2611]) + (1.2d * J.N(scale_650)))));
return default(Val);
}
public static Val Heart_92_setProgress(Val self, Val n_667) { _ = J.M(J.Get(self, N.runes, ref S[2612]), N.forEach, ref S[2613], J.F2((_96, r_668, i_669) => J.M(J.Get(J.Get(r_668, N.material, ref S[2614]), N.color, ref S[2615]), N.set, ref S[2616], (J.Lt(i_669, n_667) ? 16761962d : 2895428d))));
if (((J.N(n_667) >= 3d) && !J.T(J.Get(self, N.ready, ref S[2617])))) { _ = J.Set(self, N.ready, ref S[2618], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.ring, ref S[2619]), N.material, ref S[2620]), N.color, ref S[2621]), N.set, ref S[2622], 16765562d);
}
return default(Val);
}
public static Val Heart_92_update(Val self, Val dt_670, Val G_671) { double lvl_672 = default(double);
_ = J.Set(self, N.t, ref S[2624], J.Add(J.Get(self, N.t, ref S[2623]), dt_670));
lvl_672 = (J.T(J.Get(self, N.awake, ref S[2625])) ? 1d : (J.T(J.Get(self, N.ready, ref S[2626])) ? (0.45d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2627])) * 3d)) * 0.15d)) : 0.03d));
_ = J.Set(J.Tmp(out Val t206, J.Get(J.Get(self, N.crystal, ref S[2628]), N.rotation, ref S[2629])), N.y, ref S[2633], (J.Yn(t206, ref S[2630]) + (J.N(dt_670) * (J.T(J.Get(self, N.awake, ref S[2631])) ? 0.9d : (J.T(J.Get(self, N.ready, ref S[2632])) ? 0.5d : 0.12d)))));
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2637]), N.position, ref S[2638]), N.y, ref S[2639], (5d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2636])) * 1.3d)) * 0.3d)));
_ = J.Set(J.Get(self, N.rimK, ref S[2641]), N.value, ref S[2642], Lib.Min(1d, (lvl_672 * 1.6d)));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2643]), N.emissive, ref S[2644]), N.setRGB, ref S[2645], ((1d * lvl_672) * 1.6d), ((0.62d * lvl_672) * 1.6d), ((0.3d * lvl_672) * 1.6d));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2646]), N.color, ref S[2647]), N.setHex, ref S[2648], (J.T(J.Get(self, N.awake, ref S[2649])) ? 16767392d : (J.T(J.Get(self, N.ready, ref S[2650])) ? 9075340d : 3882844d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[2651]), N.scale, ref S[2652]), N.setScalar, ref S[2653], ((lvl_672 > 0.1d) ? ((7d + (lvl_672 * 12d)) + Lib.Sin((J.N(J.Get(self, N.t, ref S[2654])) * 2d))) : 0.01d));
_ = J.M(J.Get(self, N.shards, ref S[2655]), N.forEach, ref S[2656], J.F2((_98, s_673, i_674) => { double a_675 = ((J.N(J.Get(self, N.t, ref S[2657])) * (0.5d + lvl_672)) + (J.N(i_674) * 1.256d));
_ = J.M(J.Get(s_673, N.position, ref S[2658]), N.set, ref S[2659], (Lib.Cos(a_675) * 2.6d), (5d + (Lib.Sin(J.N(J.Add((Val)((a_675 * 1.7d)), i_674))) * 1.2d)), (Lib.Sin(a_675) * 2.6d));
_ = J.M(J.Get(s_673, N.rotation, ref S[2660]), N.set, ref S[2661], a_675, (a_675 * 1.3d), 0d);
return default(Val);
}));
if (((J.T(J.Get(self, N.ready, ref S[2662])) || J.T(J.Get(self, N.awake, ref S[2663]))) && (Lib.Random() < (J.N(dt_670) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_37, N.set, ref S[2664], (J.Xn(J.Get(self, N.pos, ref S[2665]), ref S[2666]) + ((Lib.Random() - 0.5d) * 6d)), (J.Yn(J.Get(self, N.pos, ref S[2667]), ref S[2668]) + 0.5d), (J.Zn(J.Get(self, N.pos, ref S[2669]), ref S[2670]) + ((Lib.Random() - 0.5d) * 6d))), J.O(L7, 0d, (1.5d + (Lib.Random() * 2d)), 0d), J.O(L14, 16765562d, 1.6d, 0.3d, 0.2d));
}
return default(Val);
}
public static Val Keeper_93_ctor(Val self, Val who_676, Val pos_677, Val scene_678) { Val L_679 = M_cast.looks_33(who_676);
Val p_680 = J.Set(self, N.person, ref S[2671], J.New((Val)M_cast.Person_23, L_679));
_ = J.Set(self, N.pos, ref S[2673], J.M(pos_677, N.clone, ref S[2672]));
_ = J.Set(self, N.model, ref S[2675], J.Get(p_680, N.scene, ref S[2674]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[2676]), N.scale, ref S[2677]), N.setScalar, ref S[2678], (J.T(out double t209, J.Gn(L_679, N.scale, ref S[2679])) ? t209 : 0.84d));
_ = J.M(J.Get(J.Get(self, N.model, ref S[2680]), N.position, ref S[2681]), N.copy, ref S[2682], pos_677);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[2685]), N.rotation, ref S[2686]), N.y, ref S[2687], 0.6d);
_ = J.Set(self, N.mixer, ref S[2689], (Val)new Three.AnimationMixer(J.Get(self, N.model, ref S[2688])));
Val act_681(string n_682) { Val c_683 = J.M(M_cast.animations_24(), N.find, ref S[2690], J.F1((_101, a_684) => (Val)(J.Eq(J.Get(a_684, N.name, ref S[2691]), (Val)(n_682)))));
return (J.T(out Val t211, c_683) ? J.M(J.Get(self, N.mixer, ref S[2692]), N.clipAction, ref S[2693], c_683) : t211);
}
_ = J.Set(self, N.idle, ref S[2694], act_681("Idle"));
_ = J.Set(self, N.cheer, ref S[2695], act_681("Cheer"));
if (J.NN(out Val t212, J.Get(self, N.idle, ref S[2696]))) { _ = J.M(t212, N.play, ref S[2697]); }
_ = J.M(J.Get(self, N.mixer, ref S[2698]), N.setTime, ref S[2699], (Lib.Random() * 2d));
_ = J.Set(self, N.cheerT, ref S[2700], 0d);
_ = J.Set(self, N.met, ref S[2701], false);
if (J.T(J.Get(L_679, N.staff, ref S[2702]))) { _ = J.Set(self, N.staff, ref S[2704], M_hero.makeStaff_19(J.Get(L_679, N.staff, ref S[2703])));
_ = J.M(J.Get(J.Get(p_680, N.b, ref S[2705]), N.handslotr, ref S[2706]), N.add, ref S[2707], J.Get(self, N.staff, ref S[2708]));
_ = J.Set(self, N.flame, ref S[2709], J.New((Val)M_hero.Flame_20, 16760928d));
_ = J.M(scene_678, N.add, ref S[2710], J.Get(J.Get(self, N.flame, ref S[2711]), N.g, ref S[2712]));
_ = J.Set(J.Get(J.Get(J.Get(self, N.flame, ref S[2716]), N.g, ref S[2717]), N.userData, ref S[2718]), N.global, ref S[2719], false);
_ = J.M(J.Get(J.Get(J.Get(self, N.flame, ref S[2720]), N.g, ref S[2721]), N.position, ref S[2722]), N.copy, ref S[2723], pos_677);
}
_ = J.M(scene_678, N.add, ref S[2724], J.Get(self, N.model, ref S[2725]));
_ = J.M(M_world.colliders_155, N.push, ref S[2726], J.O(L12, J.X(pos_677, ref S[2727]), J.Z(pos_677, ref S[2728]), 0.6d, (J.Yn(pos_677, ref S[2729]) + 2d)));
return default(Val);
}
public static Val Keeper_93_greet(Val self) { if ((!J.T(J.Get(self, N.cheer, ref S[2730])) || (J.Gn(self, N.cheerT, ref S[2732]) > 0d))) { return default(Val);
}
_ = J.Set(self, N.cheerT, ref S[2736], Lib.Min(1.6d, J.Gn(J.M(J.Get(self, N.cheer, ref S[2733]), N.getClip, ref S[2734]), N.duration, ref S[2735])));
_ = J.M(J.M(J.Get(self, N.cheer, ref S[2737]), N.reset, ref S[2738]), N.setLoop, ref S[2739], Three.LoopOnce, 1d);
_ = J.Set(J.Get(self, N.cheer, ref S[2741]), N.clampWhenFinished, ref S[2742], true);
_ = J.M(J.M(J.Get(self, N.cheer, ref S[2743]), N.crossFadeFrom, ref S[2744], J.Get(self, N.idle, ref S[2745]), 0.2d, false), N.play, ref S[2746]);
return default(Val);
}
public static Val Keeper_93_update(Val self, Val dt_685, Val G_686) { double dx_687 = (J.Xn(J.Get(J.Get(G_686, N.player, ref S[2747]), N.pos, ref S[2748]), ref S[2749]) - J.Xn(J.Get(self, N.pos, ref S[2750]), ref S[2751]));
double dz_688 = (J.Zn(J.Get(J.Get(G_686, N.player, ref S[2752]), N.pos, ref S[2753]), ref S[2754]) - J.Zn(J.Get(self, N.pos, ref S[2755]), ref S[2756]));
double d_689 = Lib.Hypot(dx_687, dz_688, (J.Yn(J.Get(J.Get(G_686, N.player, ref S[2757]), N.pos, ref S[2758]), ref S[2759]) - J.Yn(J.Get(self, N.pos, ref S[2760]), ref S[2761])));
if ((d_689 > 70d)) { _ = J.Set(self, N.met, ref S[2762], false);
return default(Val);
}
_ = J.M(J.Get(self, N.mixer, ref S[2763]), N.update, ref S[2764], dt_685);
if ((d_689 < 9d)) { double dd_691 = (Lib.Atan2(dx_687, dz_688) - J.Yn(J.Get(J.Get(self, N.model, ref S[2765]), N.rotation, ref S[2766]), ref S[2767]));
_ = (dd_691 = Lib.Atan2(Lib.Sin(dd_691), Lib.Cos(dd_691)));
_ = J.Set(J.Tmp(out Val t215, J.Get(J.Get(self, N.model, ref S[2768]), N.rotation, ref S[2769])), N.y, ref S[2771], (J.Yn(t215, ref S[2770]) + (dd_691 * Lib.Min(1d, (J.N(dt_685) * 4d)))));
}
if (((d_689 < 6d) && !J.T(J.Get(self, N.met, ref S[2772])))) { _ = J.Set(self, N.met, ref S[2773], true);
_ = J.M(self, N.greet, ref S[2774]);
}
if (((J.Gn(self, N.cheerT, ref S[2776]) > 0d) && (J.Set(self, N.cheerT, ref S[2780], (J.Gn(self, N.cheerT, ref S[2779]) - J.N(dt_685))) <= 0d))) { _ = J.M(J.M(J.Get(self, N.idle, ref S[2781]), N.reset, ref S[2782]), N.play, ref S[2783]);
_ = J.M(J.Get(self, N.idle, ref S[2784]), N.crossFadeFrom, ref S[2785], J.Get(self, N.cheer, ref S[2786]), 0.3d, false);
}
Val p_690 = J.Get(self, N.person, ref S[2787]);
_ = J.Set(p_690, N.joy, ref S[2790], (J.Gn(p_690, N.joy, ref S[2788]) + ((((d_689 < 5d) ? 0.6d : 0d) - J.Gn(p_690, N.joy, ref S[2789])) * Lib.Min(1d, (J.N(dt_685) * 3d)))));
_ = J.M(p_690, N.update, ref S[2791], dt_685);
if (J.T(J.Get(self, N.staff, ref S[2792]))) { Val S_692 = J.Get(self, N.staff, ref S[2793]);
Val sl_693 = J.Get(S_692, N.parent, ref S[2794]);
double k_694 = ((J.Gn(self, N.cheerT, ref S[2796]) > 0d) ? 0d : 1d);
_ = J.Set(self, N.sw, ref S[2799], J.Add((J.NN(out Val t216, J.Get(self, N.sw, ref S[2797])) ? t216 : (Val)(1d)), (Val)(((k_694 - J.N((J.NN(out Val t217, J.Get(self, N.sw, ref S[2798])) ? t217 : (Val)(1d)))) * Lib.Min(1d, (J.N(dt_685) * 8d))))));
_ = J.M(J.Get(self, N.model, ref S[2800]), N.updateWorldMatrix, ref S[2801], true, true);
_ = J.M(J.M(sl_693, N.getWorldQuaternion, ref S[2802], kq1_94), N.invert, ref S[2803]);
_ = J.M(J.Get(self, N.model, ref S[2804]), N.getWorldQuaternion, ref S[2805], kq2_95);
_ = J.M(J.M(kq1_94, N.multiply, ref S[2806], kq2_95), N.multiply, ref S[2807], J.M(kq2_95, N.setFromEuler, ref S[2808], J.M(ke_97, N.set, ref S[2809], 0.05d, 0.2d, 0.1d, "YXZ")));
_ = J.M(J.Get(S_692, N.quaternion, ref S[2810]), N.slerpQuaternions, ref S[2811], kq3_96, kq1_94, J.Get(self, N.sw, ref S[2812]));
double h_695 = J.Yn(J.M(J.Get(self, N.model, ref S[2813]), N.worldToLocal, ref S[2814], J.M(sl_693, N.getWorldPosition, ref S[2815], kv_98)), ref S[2816]);
_ = J.M(J.M(J.Get(S_692, N.position, ref S[2817]), N.set, ref S[2818], 0d, (J.N(J.Get(self, N.sw, ref S[2819])) * (0.87d - h_695)), 0d), N.applyQuaternion, ref S[2820], J.Get(S_692, N.quaternion, ref S[2821]));
_ = J.M(S_692, N.updateMatrixWorld, ref S[2822], true);
_ = J.M(S_692, N.localToWorld, ref S[2823], J.M(J.Get(J.Get(J.Get(self, N.flame, ref S[2824]), N.g, ref S[2825]), N.position, ref S[2826]), N.copy, ref S[2827], J.Get(J.Get(S_692, N.userData, ref S[2828]), N.top, ref S[2829])));
_ = J.M(J.Get(self, N.flame, ref S[2830]), N.update, ref S[2831], J.Get(G_686, N.time, ref S[2832]), 1.2d);
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[2837]), N.g, ref S[2838]), N.visible, ref S[2839], J.Get(J.Get(self, N.model, ref S[2835]), N.visible, ref S[2836]));
}
return default(Val);
}
public static Val beacon_41(double color_100) { Val m_101 = (Val)new Three.Mesh(beaconGeo_40, (Val)new Three.MeshBasicMaterial(J.O(L27, color_100, true, 0.1d, Three.AdditiveBlending, false, Three.DoubleSide, false)));
_ = J.Set(m_101, N.renderOrder, ref S[2840], 18d);
return m_101;
}
public static Val wispShape_43(Val kind_102) { if (J.T(J.GetK(wispGeo_42, kind_102))) { return J.GetK(wispGeo_42, kind_102);
}
Val lathe_103(Val pts_107, double n_108) => (Val)new Three.LatheGeometry(J.M(J.M((Val)new Three.SplineCurve(J.M(pts_107, N.map, ref S[2841], J.F1((_107, p107_0) => { Val x_109 = J.At(p107_0, 0d);
Val y_110 = J.At(p107_0, 1d);
return (Val)new Three.Vector2(x_109, y_110); }))), N.getPoints, ref S[2842], 26d), N.map, ref S[2843], J.F1((_108, v_111) => (Val)new Three.Vector2(Lib.Max(0.0005d, J.Xn(v_111, ref S[2844])), J.Y(v_111, ref S[2845])))), n_108);
Val bend_104(Val g_112, Val f_113) { Val p_114 = J.Get(J.Get(g_112, N.attributes, ref S[2846]), N.position, ref S[2847]);
{ double i_115 = 0d;
for (; (i_115 < J.N(J.Get(p_114, N.count, ref S[2849]))); i_115++) { { Val t219 = J.C(f_113, J.M(p_114, N.getX, ref S[2850], i_115), J.M(p_114, N.getY, ref S[2851], i_115), J.M(p_114, N.getZ, ref S[2852], i_115));
Val x_116 = J.At(t219, 0d);
Val y_117 = J.At(t219, 1d);
Val z_118 = J.At(t219, 2d);
_ = J.M(p_114, N.setXYZ, ref S[2853], i_115, x_116, y_117, z_118);
} } }
_ = J.M(g_112, N.computeVertexNormals, ref S[2854]);
return g_112;
}
Val body_105 = default(Val);
Val extra_106 = Val.Null;
if (J.Eq(kind_102, (Val)("ember"))) { _ = (body_105 = bend_104(lathe_103(J.A(J.A(0d, (-0.44d)), J.A(0.24d, (-0.4d)), J.A(0.4d, (-0.2d)), J.A(0.41d, 0.02d), J.A(0.3d, 0.26d), J.A(0.15d, 0.48d), J.A(0.05d, 0.66d), J.A(0d, 0.76d)), 28d), J.F3((_110, x_119, y_120, z_121) => { double a_122 = Lib.Atan2(J.N(z_121), J.N(x_119));
double t_123 = Lib.Max(0d, (J.N(y_120) - 0.05d));
double k_124 = (1d + ((0.12d * Lib.Cos((a_122 * 5d))) * Lib.Min(1d, (t_123 * 3d))));
return J.A(((J.N(x_119) * k_124) + ((t_123 * t_123) * 0.42d)), y_120, ((J.N(z_121) * k_124) - ((t_123 * t_123) * 0.12d)));
})));
} else if (J.Eq(kind_102, (Val)("gale"))) { _ = (body_105 = bend_104(lathe_103(J.A(J.A(0d, (-0.36d)), J.A(0.25d, (-0.33d)), J.A(0.4d, (-0.14d)), J.A(0.4d, 0.08d), J.A(0.27d, 0.28d), J.A(0.1d, 0.36d), J.A(0d, 0.37d)), 28d), J.F3((_111, x_126, y_127, z_128) => { double a_129 = Lib.Atan2(J.N(z_128), J.N(x_126));
double k_130 = (1d + (0.05d * Lib.Sin(((a_129 * 1d) + (J.N(y_127) * 16d)))));
return J.A((J.N(x_126) * k_130), y_127, (J.N(z_128) * k_130));
})));
Val pts_125 = J.A();
{ double i_131 = 0d;
for (; (i_131 <= 26d); i_131++) { { double t_132 = (i_131 / 26d);
double a_133 = (t_132 * 7.4d);
double r_134 = (0.34d * (1d - (t_132 * 0.78d)));
_ = J.M(pts_125, N.push, ref S[2855], (Val)new Three.Vector3((((Lib.Cos(a_133) * r_134) + 0.02d) - (0.24d * (1d - t_132))), ((0.36d + ((Lib.Sin(a_133) * r_134) * 0.75d)) + 0.1d), (-0.05d)));
} } }
_ = (extra_106 = (Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(pts_125), 48d, 0.055d, 8d));
} else if (J.Eq(kind_102, (Val)("terra"))) { _ = (body_105 = bend_104((Val)new Three.SphereGeometry(0.42d, 32d, 22d), J.F3((_112, x_137, y_138, z_139) => { double n_140 = (((Lib.Sin(((J.N(x_137) * 7d) + 1d)) * Lib.Sin((J.N(y_138) * 6d))) * Lib.Sin(((J.N(z_139) * 7d) + 2d))) * 0.05d);
double k_141 = (0.95d + n_140);
return J.A(((J.N(x_137) * k_141) * 1.06d), Lib.Max((-0.33d), ((J.N(y_138) * 0.92d) * k_141)), (J.N(z_139) * k_141));
})));
Val leaf_135(double rz_142, double l_143) { Val g_144 = (Val)new Three.SphereGeometry(1d, 12d, 8d);
_ = J.M(g_144, N.scale, ref S[2856], (0.1d * l_143), (0.25d * l_143), 0.03d);
_ = J.M(g_144, N.translate, ref S[2857], 0d, (0.25d * l_143), 0d);
_ = J.M(g_144, N.rotateZ, ref S[2858], rz_142);
_ = J.M(g_144, N.translate, ref S[2859], 0d, 0.46d, 0d);
return g_144;
}
Val st_136 = J.M((Val)new Three.CylinderGeometry(0.02d, 0.03d, 0.2d, 6d), N.translate, ref S[2860], 0d, 0.42d, 0d);
_ = (extra_106 = J.A(leaf_135(0.75d, 1d), leaf_135((-0.65d), 0.85d), st_136));
} else { _ = (body_105 = bend_104(lathe_103(J.A(J.A(0d, (-0.42d)), J.A(0.26d, (-0.38d)), J.A(0.42d, (-0.18d)), J.A(0.4d, 0.06d), J.A(0.24d, 0.32d), J.A(0.1d, 0.52d), J.A(0.02d, 0.68d), J.A(0d, 0.72d)), 28d), J.F3((_114, x_145, y_146, z_147) => { double t_148 = Lib.Max(0d, (J.N(y_146) - 0.2d));
return J.A((J.N(x_145) - ((t_148 * t_148) * 0.5d)), y_146, z_147);
})));
}


return J.SetK(wispGeo_42, kind_102, J.O(L28, body_105, (J.T(out Val t220, extra_106) ? (J.T(Lib.Array_isArray(extra_106)) ? extra_106 : J.A(extra_106)) : t220)));
}
public static Val wispMat_44(Val hex_149, Val p115_1) { Val o_150 = J.Def(p115_1) ? p115_1 : (Val)J.O0();
Val m_151 = (Val)new Three.ShaderMaterial(J.O(L29, true, Three.FrontSide, J.O(L30, J.O(L26, (Val)new Three.Color(hex_149)), J.O(L26, (Val)new Three.Color((J.NN(out Val t221, J.Get(o_150, N.dark, ref S[2861])) ? t221 : hex_149))), J.O(L26, (Val)new Three.Color((J.NN(out Val t222, J.Get(o_150, N.hot, ref S[2862])) ? t222 : (Val)(16777215d)))), J.O(L26, (J.NN(out Val t223, J.Get(o_150, N.k, ref S[2863])) ? t223 : (Val)(0.6d))), J.O(L26, 1d), J.O(L26, 0d), J.O(L26, 0d), J.O(L26, (J.NN(out Val t224, J.Get(o_150, N.wob, ref S[2864])) ? t224 : (Val)(0d)))), "uniform float t, wob; varying vec3 vN, vV; varying float vY; void main() { vec3 p = position; float h = max(0.0, p.y); p.x += sin(t * 7.0 + p.y * 7.0) * wob * h; p.z += cos(t * 5.6 + p.y * 6.0) * wob * h * 0.7; vY = position.y; vN = normalize(normalMatrix * normal); vec4 mv = modelViewMatrix * vec4(p, 1.0); vV = normalize(-mv.xyz); gl_Position = projectionMatrix * mv; }", J.M((Val)("uniform vec3 c, d, hot; uniform float k, op, flash; varying vec3 vN, vV; varying float vY; void main() { vec3 n = normalize(vN); float up = n.y * 0.5 + 0.5, f = max(0.0, dot(n, vV)); vec3 col = mix(d, c, smoothstep(0.05, 0.85, up * 0.7 + f * 0.35)); col = mix(col, hot, k * smoothstep(0.35, 1.0, f) * smoothstep(0.35, -0.3, vY)); col += hot * pow(1.0 - f, 2.5) * 0.35; col += vec3(0.85) * pow(max(0.0, dot(n, normalize(vec3(-0.35, 0.75, 0.55)))), 26.0) * 0.45; col = mix(col, vec3(1.0), flash * 0.45); gl_FragColor = vec4(col, op); #include <tonemapping_fragment>\n#include <colorspace_fragment>\n }"), N.replace, ref S[2865], " #include <tone", "\n#include <tone")));
return m_151;
}
public static Val eyeM_48() => (Val)new Three.MeshBasicMaterial(J.O(L31, 2760752d, true, false));
public static Val glintM_49() => (Val)new Three.MeshBasicMaterial(J.O(L31, 16777215d, true, false));
public static Val blushM_50(double c_152) => (Val)new Three.MeshBasicMaterial(J.O(L32, c_152, true, 0.5d, false, false));
public static Val calm_55(Val G_153, Val dt_154) { Val pl_155 = default(Val);
if (J.Eq(J.Get(rest_54, N.at, ref S[2866]), J.Get(G_153, N.time, ref S[2867]))) { return J.Get(rest_54, N.t, ref S[2868]);
}
_ = J.Set(rest_54, N.at, ref S[2870], J.Get(G_153, N.time, ref S[2869]));
pl_155 = J.Get(G_153, N.player, ref S[2871]);
Val c_156 = (J.NN(out Val t225, J.Get(G_153, N.camPos, ref S[2872])) ? t225 : J.Get(pl_155, N.pos, ref S[2873]));
double yaw_157 = Lib.Atan2((J.Xn(c_156, ref S[2874]) - J.Xn(J.Get(pl_155, N.pos, ref S[2875]), ref S[2876])), (J.Zn(c_156, ref S[2877]) - J.Zn(J.Get(pl_155, N.pos, ref S[2878]), ref S[2879])));
double turn_158 = Math.Abs(Lib.Atan2(Lib.Sin((yaw_157 - J.Gn(rest_54, N.yaw, ref S[2880]))), Lib.Cos((yaw_157 - J.Gn(rest_54, N.yaw, ref S[2881])))));
_ = J.Set(rest_54, N.yaw, ref S[2882], yaw_157);
Val quiet_159 = (J.T(out Val t226, (J.T(out Val t227, (J.T(out Val t228, (J.T(out Val t229, (J.T(out Val t230, J.Get(pl_155, N.grounded, ref S[2883])) ? (Val)((Lib.Hypot(J.Xn(J.Get(pl_155, N.vel, ref S[2888]), ref S[2889]), J.Zn(J.Get(pl_155, N.vel, ref S[2890]), ref S[2891])) < 0.4d)) : t230)) ? (Val)((turn_158 < (J.N(dt_154) * 0.35d))) : t229)) ? (Val)(!J.T(J.Get(G_153, N.hang, ref S[2892]))) : t228)) ? (Val)(!J.T((J.NN(out Val t231, J.Get(G_153, N.ray, ref S[2893])) ? J.Get(t231, N.riding, ref S[2894]) : default(Val)))) : t227)) ? (Val)(!J.T(J.M(J.Get(G_153, N.gloomlings, ref S[2895]), N.some, ref S[2896], J.F1((_120, g_160) => (Val)((!J.T(J.Get(g_160, N.dead, ref S[2897])) && (J.N(J.M(J.Get(g_160, N.pos, ref S[2901]), N.distanceTo, ref S[2902], J.Get(pl_155, N.pos, ref S[2903]))) < 14d))))))) : t226);
_ = J.Set(rest_54, N.t, ref S[2905], (J.T(quiet_159) ? J.Add(J.Get(rest_54, N.t, ref S[2904]), dt_154) : (Val)(0d)));
return J.Get(rest_54, N.t, ref S[2906]);
}
public static Val sparkTexture_62() { Val c_289 = J.M(Lib.g_document, N.createElement, ref S[2907], "canvas");
_ = J.Set(c_289, N.width, ref S[2909], J.Set(c_289, N.height, ref S[2908], 64d));
Val x_290 = J.M(c_289, N.getContext, ref S[2910], "2d");
Val gr_291 = J.M(x_290, N.createRadialGradient, ref S[2911], 32d, 30d, 2d, 32d, 32d, 28d);
_ = J.M(gr_291, N.addColorStop, ref S[2912], 0d, "#fff");
_ = J.M(gr_291, N.addColorStop, ref S[2913], 0.5d, "#ffd0ea");
_ = J.M(gr_291, N.addColorStop, ref S[2914], 1d, "rgba(255,200,230,0)");
_ = J.Set(x_290, N.fillStyle, ref S[2915], gr_291);
_ = J.M(x_290, N.beginPath, ref S[2916]);
_ = J.M(x_290, N.arc, ref S[2917], 32d, 32d, 29d, 0d, 7d);
_ = J.M(x_290, N.fill, ref S[2918]);
_ = J.Set(x_290, N.fillStyle, ref S[2919], "#3a2a40");
{ Arr t233 = (kept85 ??= J.It(J.A(24d, 40d))); for (int it233 = 0; it233 < t233.n; it233++) { Val ex_293 = t233.a[it233];
{ _ = J.M(x_290, N.beginPath, ref S[2920]);
_ = J.M(x_290, N.arc, ref S[2921], ex_293, 31d, 3.4d, 0d, 7d);
_ = J.M(x_290, N.fill, ref S[2922]);
} } }
Val t_292 = (Val)new Three.CanvasTexture(c_289);
_ = J.Set(t_292, N.colorSpace, ref S[2923], Three.SRGBColorSpace);
return t_292;
}
public static Val gloomMat_68(Val p122_0) { Val o_349 = J.Def(p122_0) ? p122_0 : (Val)J.O0();
Val rim_351 = default(Val);
Val m_350 = (Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, 2366262d).Put(N.emissive, 1576750d).Spread(o_349));
rim_351 = (Val)new Three.Color((J.NN(out Val t234, J.Get(o_349, N.rim, ref S[2924])) ? t234 : (Val)(9399551d)));
_ = J.Delete(m_350, "rim");
_ = J.Set(m_350, N.onBeforeCompile, ref S[2932], J.F1((_123, sh_352) => { _ = J.Set(J.Get(sh_352, N.uniforms, ref S[2926]), N.uRim, ref S[2927], J.O(L26, rim_351));
_ = J.Set(sh_352, N.fragmentShader, ref S[2931], J.M(J.M(J.Get(sh_352, N.fragmentShader, ref S[2928]), N.replace, ref S[2929], "#include <common>", "#include <common>\nuniform vec3 uRim;"), N.replace, ref S[2930], "#include <opaque_fragment>", "float rimF = 1.0 - clamp(dot(normalize(vNormal) * (gl_FrontFacing ? 1.0 : -1.0), normalize(vViewPosition)), 0.0, 1.0); outgoingLight += uRim * (pow(rimF, 2.6) * 0.75 + pow(rimF, 9.0) * 0.6);\n#include <opaque_fragment>"));
return default(Val);
}));
_ = J.Set(m_350, N.customProgramCacheKey, ref S[2933], J.F0((_124) => (Val)("gloom")));
return m_350;
}
public static Val sootGeo_69(double r_353, Val tufts_354, double flat_355) { Val g_356 = (Val)new Three.SphereGeometry(r_353, 40d, 28d);
Val p_357 = J.Get(J.Get(g_356, N.attributes, ref S[2934]), N.position, ref S[2935]);
Val v_358 = (Val)new Three.Vector3();
Val d_359 = (Val)new Three.Vector3();
Val o_360 = (Val)new Three.Vector3();
{ double i_362 = 0d;
for (; (i_362 < J.N(J.Get(p_357, N.count, ref S[2937]))); i_362++) { { _ = J.M(v_358, N.fromBufferAttribute, ref S[2938], p_357, i_362);
Val n_363 = J.M(J.M(o_360, N.copy, ref S[2939], v_358), N.divideScalar, ref S[2940], r_353);
double y0_364 = J.Yn(v_358, ref S[2941]);
if ((J.Yn(v_358, ref S[2943]) < 0d)) { _ = J.Set(v_358, N.y, ref S[2945], (J.Yn(v_358, ref S[2944]) * flat_355));
}
double bump_365 = (((Lib.Sin(((J.Xn(n_363, ref S[2946]) * 5d) + 1d)) * Lib.Sin(((J.Zn(n_363, ref S[2947]) * 5d) + 2d))) * 0.03d) * r_353);
_ = J.M(v_358, N.addScaledVector, ref S[2948], n_363, bump_365);
{ Arr t236 = J.It(tufts_354); for (int it236 = 0; it236 < t236.n; it236++) { Val a_366 = J.At(t236.a[it236], 0d);
Val out_367 = J.At(t236.a[it236], 1d);
Val len_368 = J.At(t236.a[it236], 2d);
Val w_369 = J.At(t236.a[it236], 3d);
{ _ = J.M(d_359, N.set, ref S[2949], (Lib.Cos(J.N(a_366)) * Lib.Sin(J.N(out_367))), Lib.Cos(J.N(out_367)), (Lib.Sin(J.N(a_366)) * Lib.Sin(J.N(out_367))));
double k_370 = Lib.Max(0d, (1d - (Math.Acos(Lib.Max((-1d), Lib.Min(1d, J.N(J.M(n_363, N.dot, ref S[2950], d_359))))) / J.N(w_369))));
double h_371 = ((((k_370 * k_370) * (3d - (2d * k_370))) * k_370) * J.N(len_368));
_ = J.M(v_358, N.addScaledVector, ref S[2951], d_359, h_371);
_ = J.Set(v_358, N.z, ref S[2953], (J.Zn(v_358, ref S[2952]) - (((h_371 * h_371) * 0.55d) / r_353)));
_ = J.Set(v_358, N.x, ref S[2955], (J.Xn(v_358, ref S[2954]) + ((((Lib.Sin(J.N(a_366)) * h_371) * h_371) * 0.25d) / r_353)));
} } }
_ = J.M(p_357, N.setXYZ, ref S[2956], i_362, J.X(v_358, ref S[2957]), J.Y(v_358, ref S[2958]), J.Z(v_358, ref S[2959]));
} } }
_ = J.M(g_356, N.computeVertexNormals, ref S[2960]);
Val n_361 = J.Get(J.Get(g_356, N.attributes, ref S[2961]), N.normal, ref S[2962]);
{ double y_372 = 0d;
for (; (y_372 <= 28d); y_372++) { { double a_373 = (y_372 * 41d);
double b_374 = (a_373 + 40d);
_ = J.M(J.M(J.M(v_358, N.fromBufferAttribute, ref S[2963], n_361, a_373), N.add, ref S[2964], J.M(d_359, N.fromBufferAttribute, ref S[2965], n_361, b_374)), N.normalize, ref S[2966]);
_ = J.M(n_361, N.setXYZ, ref S[2967], a_373, J.X(v_358, ref S[2968]), J.Y(v_358, ref S[2969]), J.Z(v_358, ref S[2970]));
_ = J.M(n_361, N.setXYZ, ref S[2971], b_374, J.X(v_358, ref S[2972]), J.Y(v_358, ref S[2973]), J.Z(v_358, ref S[2974]));
} } }
return g_356;
}
public static Val sulkEye_70(double r_375, Val s_376, double lid_377, double slant_378) { Val g_379 = (Val)new Three.SphereGeometry(r_375, 18d, 14d);
Val p_380 = J.Get(J.Get(g_379, N.attributes, ref S[2975]), N.position, ref S[2976]);
{ double i_381 = 0d;
for (; (i_381 < J.N(J.Get(p_380, N.count, ref S[2978]))); i_381++) { { double x_382 = J.N(J.M(p_380, N.getX, ref S[2979], i_381));
double top_383 = ((r_375 * lid_377) + ((x_382 * J.N(s_376)) * slant_378));
double y_384 = (J.N(J.M(p_380, N.getY, ref S[2980], i_381)) * 1.15d);
if ((y_384 > top_383)) { _ = (y_384 = top_383);
}
_ = J.M(p_380, N.setXYZ, ref S[2981], i_381, x_382, y_384, (J.N(J.M(p_380, N.getZ, ref S[2982], i_381)) * 0.45d));
} } }
_ = J.M(g_379, N.computeVertexNormals, ref S[2983]);
return g_379;
}
public static Val iceMat_78() => (J.NN(ice0_77) ? ice0_77 : (ice0_77 = M_shaders.shiny_9(J.O(L33, 13955583d, 4159664d, 0.6d, 0.15d, true, 0.6d, true))));
public static Val ui_banner_86(Val G_567, Val a_568, Val b_569, Val c_570) => J.M(G_567, N.banner, ref S[2984], a_568, b_569, c_570);
public static Val once_87(Val f_571) { Val m_572 = default(Val);
m_572 = (Val)J.O0();
return J.F1((_130, p130_0) => { Val k_573 = J.Def(p130_0) ? p130_0 : (Val)(0d);
return (J.NN(out Val t237, J.GetK(m_572, k_573)) ? t237 : (Val)J.SetK(m_572, k_573, J.C(f_571, k_573))); });
}
public static Val populate_99(Val G_696, Val assets_697, Val rand_698) { Val s_699 = default(Val);
Val m_704 = default(Val);
s_699 = J.Get(G_696, N.scene, ref S[2985]);
Val M_700(Val lx_710, Val lz_711, double up_712) => M_world.P_148((Val)("main"), J.N(lx_710), J.N(lz_711), up_712);
_ = J.Set(G_696, N.wisps, ref S[2986], J.O(L0, J.New((Val)Wisp_56, "ember", M_world.P_148((Val)("home"), 5.5d, (-2.5d), 1.5d), s_699), J.New((Val)Wisp_56, "gale", M_world.P_148((Val)("main"), (-26d), (-8d), 1.8d), s_699), J.New((Val)Wisp_56, "terra", M_world.PW_149("gale", (-30d), 24d, 1.6d), s_699), J.New((Val)Wisp_56, "tide", M_world.P_148((Val)("mist"), (-24d), 6d, 1.6d), s_699)));
_ = J.Set(G_696, N.braziers, ref S[2987], J.A());
_ = J.Set(G_696, N.brambles, ref S[2988], J.A());
{ double i_713 = 0d;
for (; (i_713 < 11d); i_713++) { { double a_714 = ((i_713 / 11d) * 6.283d);
_ = J.M(J.Get(G_696, N.brambles, ref S[2989]), N.push, ref S[2990], J.New((Val)Bramble_67, M_world.PA_150("main", 22d, (-30d), (Lib.Cos(a_714) * 4.6d), (Lib.Sin(a_714) * 4.6d), 0d), s_699, rand_698));
} } }
_ = J.Set(G_696, N.heart, ref S[2991], J.New((Val)Heart_92, M_world.P_148((Val)("main"), 0d, 0d, 0d), s_699));
Val Q_701(Val lx_715, Val lz_716, double up_717) => M_world.P_148((Val)("mist"), J.N(lx_715), J.N(lz_716), up_717);
_ = J.Set(G_696, N.springs, ref S[2992], J.A());
_ = J.Set(G_696, N.seeds, ref S[2993], J.A(J.New((Val)SeedPod_66, M_world.PA_150("mist", 14.6d, (-24.6d), (-3.1d), 0.6d, 0d), 0.6d, s_699), J.New((Val)SeedPod_66, M_world.PA_150("mist", 14.6d, (-24.6d), 0d, 0d, 0d), 3.6d, s_699), J.New((Val)SeedPod_66, M_world.PA_150("mist", 14.6d, (-24.6d), 3d, (-0.6d), 0d), 6.4d, s_699), J.New((Val)SeedPod_66, M_world.P_148((Val)("mist"), (-9d), 9d, 0d), 5.5d, s_699)));
_ = J.Set(G_696, N.heart2, ref S[2994], J.New((Val)Heart_92, M_world.P_148((Val)("mist"), 0d, 0d, 0d), s_699, 0.6d));
Val T_702 = M_world.HUSH_TIERS_82;
Val toward_703(Val a_718, Val b_719, double d_720) { double dx_721 = (J.Gn(b_719, N.lx, ref S[2995]) - J.Gn(a_718, N.lx, ref S[2996]));
double dz_722 = (J.N(J.Get(b_719, N.lz, ref S[2997])) - J.N(J.Get(a_718, N.lz, ref S[2998])));
double l_723 = Lib.Hypot(dx_721, dz_722);
return J.A(((dx_721 / l_723) * d_720), ((dz_722 / l_723) * d_720));
}
{ Val t238 = toward_703(J.At(T_702, 0d), J.O(L34, ((-9d) * J.N(M_world.islandScale_151("hush"))), (1d * J.N(M_world.islandScale_151("hush")))), 8.3d);
Val ox_724 = J.At(t238, 0d);
Val oz_725 = J.At(t238, 1d);
_ = J.M(J.Get(G_696, N.seeds, ref S[2999]), N.push, ref S[3000], J.New((Val)SeedPod_66, M_world.PW_149("hush", J.N(J.Add(J.Get(J.At(T_702, 0d), N.lx, ref S[3001]), ox_724)), J.N(J.Add(J.Get(J.At(T_702, 0d), N.lz, ref S[3002]), oz_725)), 0d), 0.5d, s_699, 24d));
}
{ double k_726 = 0d;
for (; (k_726 < 4d); k_726++) { { Val t239 = toward_703(J.At(T_702, k_726), ((k_726 < 3d) ? J.At(T_702, (k_726 + 1d)) : J.O(L34, 0d, 0d)), ((k_726 < 3d) ? 5.4d : 5d));
Val ox_727 = J.At(t239, 0d);
Val oz_728 = J.At(t239, 1d);
_ = J.M(J.Get(G_696, N.seeds, ref S[3003]), N.push, ref S[3004], J.New((Val)SeedPod_66, M_world.P_148(J.Get(J.At(T_702, k_726), N.id, ref S[3005]), J.N(ox_727), J.N(oz_728), 0d), 0.5d, s_699, 24d));
} } }
{ Val stoneM_729 = default(Val);
Val capM_730 = default(Val);
stoneM_729 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 7235712d, true)));
capM_730 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 9076634d, true)));
_ = J.Set(G_696, N.arenaCover, ref S[3006], J.A());
Val col_731(Val q_732, double r_733, double h_734, double rot_735) { double gy_736 = J.Yn(q_732, ref S[3007]);
Val geo_737 = (Val)new Three.CylinderGeometry((r_733 * 0.85d), (r_733 * 1.1d), (h_734 + 1d), 8d, 4d);
_ = J.M(geo_737, N.translate, ref S[3008], 0d, (((h_734 + 1d) / 2d) - 1d), 0d);
{ Val pa_741 = J.Get(J.Get(geo_737, N.attributes, ref S[3009]), N.position, ref S[3010]);
{ double i_742 = 0d;
for (; (i_742 < J.N(J.Get(pa_741, N.count, ref S[3012]))); i_742++) { { double x_743 = J.N(J.M(pa_741, N.getX, ref S[3013], i_742));
double y_744 = J.N(J.M(pa_741, N.getY, ref S[3014], i_742));
double z_745 = J.N(J.M(pa_741, N.getZ, ref S[3015], i_742));
double k_746 = ((1d + (Lib.Sin((((x_743 * 7.1d) + (y_744 * 3.3d)) + (rot_735 * 5d))) * 0.06d)) + (Lib.Sin(((z_745 * 5.3d) - (y_744 * 4.1d))) * 0.05d));
_ = J.M(pa_741, N.setX, ref S[3016], i_742, (x_743 * k_746));
_ = J.M(pa_741, N.setZ, ref S[3017], i_742, (z_745 * k_746));
if ((y_744 > (h_734 - 0.2d))) { _ = J.M(pa_741, N.setY, ref S[3018], i_742, (y_744 + (Lib.Sin((((x_743 * 3d) + (z_745 * 2d)) + rot_735)) * 0.18d)));
}
} } }
_ = J.M(geo_737, N.computeVertexNormals, ref S[3019]);
}
Val m_738 = (Val)new Three.Mesh(geo_737, stoneM_729);
_ = J.M(J.Get(m_738, N.position, ref S[3020]), N.set, ref S[3021], J.X(q_732, ref S[3022]), gy_736, J.Z(q_732, ref S[3023]));
_ = J.Set(J.Get(m_738, N.rotation, ref S[3025]), N.y, ref S[3026], rot_735);
_ = J.Set(m_738, N.castShadow, ref S[3027], true);
_ = J.Set(m_738, N.receiveShadow, ref S[3028], true);
_ = J.M(s_699, N.add, ref S[3029], m_738);
Val band_739 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_733 * 1.08d), (r_733 * 1.08d), 0.28d, 8d), capM_730);
_ = J.Set(J.Get(band_739, N.position, ref S[3031]), N.y, ref S[3032], (h_734 * 0.42d));
_ = J.M(m_738, N.add, ref S[3033], band_739);
{ double j_747 = 0d;
for (; (j_747 < 3d); j_747++) { { double a_748 = ((rot_735 * 3d) + (j_747 * 2.1d));
double rr_749 = ((r_733 + 0.5d) + (j_747 * 0.25d));
double sz_750 = (0.28d + ((j_747 % 2d) * 0.16d));
Val ch_751 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(sz_750, 0d), stoneM_729);
_ = J.M(J.Get(ch_751, N.position, ref S[3034]), N.set, ref S[3035], (J.Xn(q_732, ref S[3036]) + (Lib.Cos(a_748) * rr_749)), (gy_736 + (sz_750 * 0.5d)), (J.Zn(q_732, ref S[3037]) + (Lib.Sin(a_748) * rr_749)));
_ = J.M(J.Get(ch_751, N.rotation, ref S[3038]), N.set, ref S[3039], a_748, (a_748 * 2d), 0d);
_ = J.Set(ch_751, N.castShadow, ref S[3040], true);
_ = J.M(s_699, N.add, ref S[3041], ch_751);
} } }
Val pf_740 = J.O(L35, J.X(q_732, ref S[3042]), J.Z(q_732, ref S[3043]), r_733, gy_736, (gy_736 + h_734), (gy_736 - 1d), true, true);
_ = J.M(J.Get(G_696, N.platforms, ref S[3044]), N.push, ref S[3045], pf_740);
_ = J.M(J.Get(G_696, N.arenaCover, ref S[3046]), N.push, ref S[3047], pf_740);
_ = J.M(M_world.colliders_155, N.push, ref S[3048], J.O(L36, J.X(q_732, ref S[3049]), J.Z(q_732, ref S[3050]), (r_733 * 0.8d), (gy_736 + h_734), true));
return default(Val);
}
{ double k_752 = 0d;
for (; (k_752 < 4d); k_752++) { { double a_753 = ((Math.PI / 4d) + ((k_752 * Math.PI) / 2d));
double ca_754 = Lib.Cos(a_753);
double sa_755 = Lib.Sin(a_753);
double t_756 = (-sa_755);
double u_757 = ca_754;
_ = col_731(M_world.P_148((Val)("arena"), (ca_754 * 10.8d), (sa_755 * 10.8d), 0d), 1.15d, 3.8d, (k_752 * 1.3d));
_ = col_731(M_world.PW_149("arena", ((((ca_754 * 10.8d) * J.N(M_world.islandScale_151("arena"))) + (t_756 * 2.4d)) + (ca_754 * 1.2d)), ((((sa_755 * 10.8d) * J.N(M_world.islandScale_151("arena"))) + (u_757 * 2.4d)) + (sa_755 * 1.2d)), 0d), 1d, 1.6d, ((k_752 * 0.7d) + 0.4d));
} } }
}
_ = J.Set(G_696, N.chimes, ref S[3051], J.A());
_ = J.Set(G_696, N.vents, ref S[3052], J.A(J.New((Val)Vent_60, M_world.P_148((Val)("gale"), (-7d), (-9d), 0d), 14d, s_699), J.New((Val)Vent_60, M_world.P_148((Val)("gc1"), 2.5d, 0.5d, 0d), 17d, s_699), J.New((Val)Vent_60, M_world.P_148((Val)("gale"), 15d, 15d, 0d), 33d, s_699, false)));
{ Val blades_760 = default(Val);
Val mp_758 = M_world.P_148((Val)("gale"), 24d, 8d, 0d);
Val obj_759 = M_world.placeProp_169(s_699, J.Get(assets_697, N.building_windmill_blue, ref S[3053]), "gale", 24d, 8d, 6d, (-0.9d), 2.4d);
blades_760 = J.A();
_ = J.M(obj_759, N.traverse, ref S[3054], J.F1((_136, o_761) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[3055], J.Get(o_761, N.name, ref S[3056])))) { _ = J.M(blades_760, N.push, ref S[3057], o_761);
}
return default(Val);
}));
_ = J.Set(G_696, N.mills, ref S[3062], J.A(J.O(L37, J.X(mp_758, ref S[3058]), J.Z(mp_758, ref S[3059]), J.Y(mp_758, ref S[3060]), obj_759, blades_760, 0d, J.At(J.Get(G_696, N.vents, ref S[3061]), 2d))));
}
_ = J.Set(G_696, N.heart4, ref S[3063], J.New((Val)Heart_92, M_world.P_148((Val)("gale"), 0d, 0d, 0d), s_699, 0.8d));
_ = J.Set(G_696, N.roadVents, ref S[3064], J.A());
_ = J.Set(G_696, N.caches, ref S[3065], J.A());
{ Val wood_762 = default(Val);
Val band_763 = default(Val);
Val FLAG_764 = default(Val);
wood_762 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 8016948d, true)));
band_763 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 13214538d, true)));
FLAG_764 = J.O(L38, 6990079d, 12580095d, 11902207d, 16752324d, 16747066d, 16765072d, 16734778d, 16758858d);
{ Arr t242 = J.It(M_world.ROADS_129); for (int it242 = 0; it242 < t242.n; it242++) { Val r_765 = t242.a[it242];
{ _ = J.M(J.Get(r_765, N.islets, ref S[3066]), N.forEach, ref S[3067], J.F2((_137, isl_766, k_767) => { Val nx_768 = (J.T(out Val t243, J.GetK(J.Get(r_765, N.islets, ref S[3068]), J.Add(k_767, (Val)(1d)))) ? t243 : J.At(J.Get(r_765, N.islets, ref S[3069]), (J.N(k_767) - 1d)));
double dx_769 = ((J.Gn(nx_768, N.cx, ref S[3070]) - J.Gn(isl_766, N.cx, ref S[3071])) * (J.T(J.GetK(J.Get(r_765, N.islets, ref S[3072]), J.Add(k_767, (Val)(1d)))) ? 1d : (-1d)));
double dz_770 = ((J.N(J.Get(nx_768, N.cz, ref S[3073])) - J.N(J.Get(isl_766, N.cz, ref S[3074]))) * (J.T(J.GetK(J.Get(r_765, N.islets, ref S[3075]), J.Add(k_767, (Val)(1d)))) ? 1d : (-1d)));
double l_771 = Lib.Hypot(dx_769, dz_770);
double ux_772 = (dx_769 / l_771);
double uz_773 = (dz_770 / l_771);
double vx_774 = (J.Gn(isl_766, N.cx, ref S[3076]) + (ux_772 * 1.6d));
Val vz_775 = J.Add(J.Get(isl_766, N.cz, ref S[3077]), (Val)((uz_773 * 1.6d)));
Val v_776 = J.New((Val)Vent_60, (Val)new Three.Vector3(vx_774, M_world.groundAt_145(vx_774, J.N(vz_775), (J.Gn(isl_766, N.cy, ref S[3078]) + 5d)), vz_775), 16d, s_699, false, J.Eq(J.Get(r_765, N.from, ref S[3079]), (Val)("cinder")));
_ = J.Set(v_776, N.road, ref S[3080], r_765);
_ = J.M(J.Get(G_696, N.roadVents, ref S[3081]), N.push, ref S[3082], v_776);
_ = J.M(J.Get(G_696, N.vents, ref S[3083]), N.push, ref S[3084], v_776);
if ((J.Eq(k_767, (Val)(0d)) || J.Eq(k_767, (Val)((J.Len(J.Get(r_765, N.islets, ref S[3085])) - 1d))))) { _ = J.Set(v_776, N.beam, ref S[3087], M_fx.lightBeam_29(J.GetK(FLAG_764, J.Get(r_765, N.to, ref S[3086])), 20d, 1.4d));
_ = J.M(J.Get(J.Get(v_776, N.beam, ref S[3088]), N.position, ref S[3089]), N.copy, ref S[3090], J.Get(v_776, N.pos, ref S[3091]));
_ = J.Set(J.Get(v_776, N.beam, ref S[3093]), N.visible, ref S[3094], false);
_ = J.Set(J.Get(J.Get(J.Get(J.Get(v_776, N.beam, ref S[3099]), N.material, ref S[3100]), N.uniforms, ref S[3101]), N.uA, ref S[3102]), N.value, ref S[3103], 1.7d);
_ = J.M(s_699, N.add, ref S[3104], J.Get(v_776, N.beam, ref S[3105]));
}
double px_777 = (J.Gn(isl_766, N.cx, ref S[3106]) - (uz_773 * 3.4d));
Val pz_778 = J.Add(J.Get(isl_766, N.cz, ref S[3107]), (Val)((ux_772 * 3.4d)));
double py_779 = M_world.groundAt_145(px_777, J.N(pz_778), (J.Gn(isl_766, N.cy, ref S[3108]) + 5d));
Val pole_780 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.09d, 3.4d, 5d), wood_762);
_ = J.M(J.Get(pole_780, N.position, ref S[3109]), N.set, ref S[3110], px_777, (py_779 + 1.7d), pz_778);
_ = J.Set(pole_780, N.castShadow, ref S[3111], true);
_ = J.M(s_699, N.add, ref S[3112], pole_780);
Val flag_781 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1.3d, 0.7d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L39, J.GetK(FLAG_764, J.Get(r_765, N.to, ref S[3113])), Three.DoubleSide))));
_ = J.M(J.Get(flag_781, N.position, ref S[3114]), N.set, ref S[3115], (px_777 + (ux_772 * 0.65d)), (py_779 + 3d), J.Add(pz_778, (Val)((uz_773 * 0.65d))));
_ = J.Set(J.Get(flag_781, N.rotation, ref S[3117]), N.y, ref S[3118], Lib.Atan2((-uz_773), ux_772));
_ = J.M(s_699, N.add, ref S[3119], flag_781);
if (J.Eq(k_767, (Val)(Math.Floor((J.Len(J.Get(r_765, N.islets, ref S[3120])) / 2d))))) { double cx_782 = (J.Gn(isl_766, N.cx, ref S[3121]) - (ux_772 * 3d));
double cz_783 = (J.N(J.Get(isl_766, N.cz, ref S[3122])) - (uz_773 * 3d));
double cy_784 = M_world.groundAt_145(cx_782, cz_783, (J.Gn(isl_766, N.cy, ref S[3123]) + 5d));
Val g_785 = (Val)new Three.Group();
_ = J.M(J.Get(g_785, N.position, ref S[3124]), N.set, ref S[3125], cx_782, cy_784, cz_783);
_ = J.Set(J.Get(g_785, N.rotation, ref S[3127]), N.y, ref S[3128], Lib.Atan2(ux_772, uz_773));
Val body_786 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.7d, 0.8d), wood_762);
_ = J.Set(J.Get(body_786, N.position, ref S[3130]), N.y, ref S[3131], 0.35d);
_ = J.Set(body_786, N.castShadow, ref S[3132], true);
_ = J.M(g_785, N.add, ref S[3133], body_786);
Val lid_787 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.4d, 0.4d, 1.2d, 8d, 1d, false, 0d, Math.PI), wood_762);
_ = J.Set(J.Get(lid_787, N.rotation, ref S[3135]), N.z, ref S[3136], (Math.PI / 2d));
_ = J.Set(J.Get(lid_787, N.position, ref S[3138]), N.y, ref S[3139], 0.7d);
_ = J.M(g_785, N.add, ref S[3140], lid_787);
{ Arr t251 = (kept86 ??= J.It(J.A((-0.42d), 0.42d))); for (int it251 = 0; it251 < t251.n; it251++) { Val bx_789 = t251.a[it251];
{ Val b_790 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.1d, 0.75d, 0.84d), band_763);
_ = J.M(J.Get(b_790, N.position, ref S[3141]), N.set, ref S[3142], bx_789, 0.38d, 0d);
_ = J.M(g_785, N.add, ref S[3143], b_790);
} } }
Val glow_788 = M_fx.glowSprite_24((Val)(16765562d), 2.4d, 0.6d);
_ = J.Set(J.Get(glow_788, N.position, ref S[3145]), N.y, ref S[3146], 1.2d);
_ = J.M(g_785, N.add, ref S[3147], glow_788);
_ = J.M(s_699, N.add, ref S[3148], g_785);
_ = J.M(M_world.colliders_155, N.push, ref S[3149], J.O(L12, cx_782, cz_783, 0.7d, (cy_784 + 1d)));
_ = J.M(J.Get(G_696, N.caches, ref S[3150]), N.push, ref S[3151], J.O(L40, J.Get(r_765, N.to, ref S[3152]), (Val)new Three.Vector3(cx_782, cy_784, cz_783), g_785, lid_787, glow_788));
}
return default(Val);
}));
} } }
}
_ = J.Set(G_696, N.pyres, ref S[3153], J.A());
{ double i_791 = 0d;
for (; (i_791 < 9d); i_791++) { { double a_792 = ((i_791 / 9d) * 6.283d);
_ = J.M(J.Get(G_696, N.brambles, ref S[3154]), N.push, ref S[3155], J.New((Val)Bramble_67, M_world.PA_150("dusk", 26d, 2d, (Lib.Cos(a_792) * 4.4d), (Lib.Sin(a_792) * 4.4d), 0d), s_699, rand_698, 2d));
} } }
_ = J.Set(G_696, N.lanterns, ref S[3157], J.M(J.A(J.A(0d, (-31d)), J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A((-30d), 14d), J.A(30d, (-16d)), J.A((-14d), 30d), J.A(18d, 24d)), N.map, ref S[3156], J.F2((_138, p138_0, i_795) => { Val x_793 = J.At(p138_0, 0d);
Val z_794 = J.At(p138_0, 1d);
return J.New((Val)Lantern_61, i_795, M_world.P_148((Val)("dusk"), J.N(x_793), J.N(z_794), 0d), s_699); })));
_ = J.Set(J.At(J.Get(G_696, N.lanterns, ref S[3159]), 0d), N.eternal, ref S[3160], true);
_ = J.Set(G_696, N.heart5, ref S[3161], J.New((Val)Heart_92, M_world.P_148((Val)("dusk"), 0d, 4d, 0d), s_699, 0.8d));
_ = J.M(J.Get(G_696, N.braziers, ref S[3162]), N.forEach, ref S[3163], J.F1((_139, l_796) => { _ = J.Set(l_796, N.isle, ref S[3164], "main");
return default(Val);
}));
_ = J.M(J.Get(G_696, N.springs, ref S[3165]), N.forEach, ref S[3166], J.F1((_140, l_797) => { _ = J.Set(l_797, N.isle, ref S[3167], "mist");
return default(Val);
}));
_ = J.M(J.Get(G_696, N.chimes, ref S[3168]), N.forEach, ref S[3169], J.F1((_141, l_798) => { _ = J.Set(l_798, N.isle, ref S[3170], "gale");
return default(Val);
}));
_ = J.M(J.Get(G_696, N.pyres, ref S[3171]), N.forEach, ref S[3172], J.F1((_142, l_799) => { _ = J.Set(l_799, N.isle, ref S[3173], "dusk");
return default(Val);
}));
_ = J.Set(G_696, N.fires, ref S[3178], J.M(J.Get(G_696, N.braziers, ref S[3174]), N.concat, ref S[3175], J.Get(G_696, N.pyres, ref S[3176]), J.Get(G_696, N.lanterns, ref S[3177])));
_ = J.Set(G_696, N.wells, ref S[3181], J.M(J.Get(G_696, N.springs, ref S[3179]), N.slice, ref S[3180]));
_ = J.Set(G_696, N.allLamps, ref S[3188], J.M(J.Get(G_696, N.braziers, ref S[3182]), N.concat, ref S[3183], J.Get(G_696, N.springs, ref S[3184]), J.Get(G_696, N.chimes, ref S[3185]), J.Get(G_696, N.pyres, ref S[3186]), J.Get(G_696, N.lanterns, ref S[3187])));
_ = J.Set(G_696, N.heart3, ref S[3189], J.New((Val)Heart_92, M_world.P_148((Val)("arena"), 0d, 0d, 0d), s_699, 0.7d));
_ = J.Set(G_696, N.keeper, ref S[3190], J.New((Val)Keeper_93, "sable", M_world.P_148((Val)("home"), (-1.5d), (-0.5d), 0d), s_699));
_ = J.Set(G_696, N.gloomlings, ref S[3204], J.M(J.M(J.M(J.M(J.M(J.M(J.M(J.A(J.A((-6d), 22d), J.A(10d, 12d), J.A((-12d), 6d), J.A(14d, (-8d)), J.A((-16d), (-22d)), J.A(6d, (-24d)), J.A((-6d), (-36d)), J.A((-1d), (-44d)), J.A((-9d), (-42d)), J.A(30d, (-18d)), J.A((-36d), 10d), J.A(28d, 30d)), N.map, ref S[3191], J.F1((_143, p143_0) => { Val x_800 = J.At(p143_0, 0d);
Val z_801 = J.At(p143_0, 1d);
return J.New((Val)Gloomling_79, M_world.P_148((Val)("main"), J.N(x_800), J.N(z_801), 0d), s_699); })), N.concat, ref S[3192], J.M(J.A(J.A((-12d), 25d), J.A((-30d), (-14d)), J.A((-6d), (-33d)), J.A(31d, 10d), J.A(0d, (-11d)), J.A(9d, 9d), J.A((-28d), 22d)), N.map, ref S[3193], J.F1((_144, p144_0) => { Val x_802 = J.At(p144_0, 0d);
Val z_803 = J.At(p144_0, 1d);
return J.New((Val)Gloomling_79, M_world.P_148((Val)("mist"), J.N(x_802), J.N(z_803), 0d), s_699, "mist"); }))), N.concat, ref S[3194], J.M(J.A(J.A(10d, 33d), J.A(26d, (-10d))), N.map, ref S[3195], J.F1((_145, p145_0) => { Val x_804 = J.At(p145_0, 0d);
Val z_805 = J.At(p145_0, 1d);
return J.New((Val)Gloomshell_84, M_world.P_148((Val)("mist"), J.N(x_804), J.N(z_805), 0d), s_699, "mist"); }))), N.concat, ref S[3196], J.M(J.A(J.A((-12d), (-6d)), J.A(6d, 12d), J.A(18d, (-30d))), N.map, ref S[3197], J.F1((_146, p146_0) => { Val x_806 = J.At(p146_0, 0d);
Val z_807 = J.At(p146_0, 1d);
return J.New((Val)Gloomwing_85, M_world.P_148((Val)("mist"), J.N(x_806), J.N(z_807), 0d), s_699, "mist"); }))), N.concat, ref S[3198], J.M(J.A(J.A((-22d), 16d), J.A(14d, (-22d)), J.A(20d, 14d), J.A((-8d), (-24d))), N.map, ref S[3199], J.F1((_147, p147_0) => { Val x_808 = J.At(p147_0, 0d);
Val z_809 = J.At(p147_0, 1d);
return J.New((Val)Gloomling_79, M_world.P_148((Val)("hush"), J.N(x_808), J.N(z_809), 0d), s_699, "hush"); }))), N.concat, ref S[3200], J.M(J.A(J.A((-12d), 10d), J.A(10d, 24d)), N.map, ref S[3201], J.F1((_148, p148_0) => { Val x_810 = J.At(p148_0, 0d);
Val z_811 = J.At(p148_0, 1d);
return J.New((Val)Gloomshell_84, M_world.P_148((Val)("hush"), J.N(x_810), J.N(z_811), 0d), s_699, "hush"); }))), N.concat, ref S[3202], J.M(J.A(M_world.P_148((Val)("h2"), 0d, 0d, 0d), M_world.P_148((Val)("h3"), 0d, 0d, 0d), M_world.P_148((Val)("hush"), 22d, (-8d), 0d)), N.map, ref S[3203], J.F1((_149, q_812) => J.New((Val)Gloomwing_85, q_812, s_699, "hush")))));
_ = J.Set(G_696, N.gloomlings, ref S[3215], J.M(J.M(J.M(J.M(J.Get(G_696, N.gloomlings, ref S[3205]), N.concat, ref S[3206], J.M(J.A(J.A(20d, (-8d)), J.A((-18d), 12d), J.A(4d, 26d)), N.map, ref S[3207], J.F1((_150, p150_0) => { Val x_813 = J.At(p150_0, 0d);
Val z_814 = J.At(p150_0, 1d);
return J.New((Val)Gloomling_79, M_world.P_148((Val)("gale"), J.N(x_813), J.N(z_814), 0d), s_699, "gale"); })), J.A(J.New((Val)Gloomshell_84, M_world.P_148((Val)("gale"), (-24d), 16d, 0d), s_699, "gale"))), N.concat, ref S[3208], J.M(J.A(M_world.P_148((Val)("gc1"), (-3d), 2d, 0d), M_world.P_148((Val)("gc2"), 0d, 3d, 0d), M_world.P_148((Val)("gale"), 2d, (-24d), 0d), M_world.P_148((Val)("gale"), 20d, 22d, 0d)), N.map, ref S[3209], J.F1((_151, q_815) => J.New((Val)Gloomwing_85, q_815, s_699, "gale")))), N.concat, ref S[3210], J.M(J.A(J.A((-8d), (-26d)), J.A(10d, (-24d)), J.A((-20d), 2d), J.A(22d, 12d), J.A((-10d), 20d), J.A(12d, 30d), J.A((-30d), (-16d)), J.A(32d, 14d), J.A(0d, 16d)), N.map, ref S[3211], J.F1((_152, p152_0) => { Val x_816 = J.At(p152_0, 0d);
Val z_817 = J.At(p152_0, 1d);
return J.New((Val)Gloomling_79, M_world.P_148((Val)("dusk"), J.N(x_816), J.N(z_817), 0d), s_699, "dusk"); }))), N.concat, ref S[3212], J.M(J.A(J.A((-22d), (-12d)), J.A(6d, 28d)), N.map, ref S[3213], J.F1((_153, p153_0) => { Val x_818 = J.At(p153_0, 0d);
Val z_819 = J.At(p153_0, 1d);
return J.New((Val)Gloomshell_84, M_world.P_148((Val)("dusk"), J.N(x_818), J.N(z_819), 0d), s_699, "dusk"); })), J.M(J.A(J.A((-16d), 18d), J.A(20d, (-20d))), N.map, ref S[3214], J.F1((_154, p154_0) => { Val x_820 = J.At(p154_0, 0d);
Val z_821 = J.At(p154_0, 1d);
return J.New((Val)Gloomwing_85, M_world.P_148((Val)("dusk"), J.N(x_820), J.N(z_821), 0d), s_699, "dusk"); }))));
m_704 = J.Get(G_696, N.motes, ref S[3216]);
Val line_705(Val a_822, Val b_823, double n_824) { { double i_825 = 0d;
for (; (i_825 < n_824); i_825++) { { _ = J.M(m_704, N.add, ref S[3217], J.M(J.M(a_822, N.clone, ref S[3218]), N.lerp, ref S[3219], b_823, ((n_824 == 1d) ? 0d : (i_825 / (n_824 - 1d)))));
} } }
return default(Val);
}
Val arc_706(Val a_826, Val b_827, double n_828, double h_829) { { double i_830 = 0d;
for (; (i_830 < n_828); i_830++) { { double t_831 = (i_830 / (n_828 - 1d));
Val p_832 = J.M(J.M(a_826, N.clone, ref S[3220]), N.lerp, ref S[3221], b_827, t_831);
_ = J.Set(p_832, N.y, ref S[3223], (J.Yn(p_832, ref S[3222]) + (Lib.Sin((t_831 * Math.PI)) * h_829)));
_ = J.M(m_704, N.add, ref S[3224], p_832);
} } }
return default(Val);
}
Val ring_707(Val c_833, double r_834, double n_835) { { double i_836 = 0d;
for (; (i_836 < n_835); i_836++) { { double a_837 = ((i_836 / n_835) * 6.283d);
_ = J.M(m_704, N.add, ref S[3225], J.M(v3_37, N.set, ref S[3226], (J.Xn(c_833, ref S[3227]) + (Lib.Cos(a_837) * r_834)), J.Y(c_833, ref S[3228]), (J.Zn(c_833, ref S[3229]) + (Lib.Sin(a_837) * r_834))));
} } }
return default(Val);
}
_ = line_705(M_world.P_148((Val)("home"), 1d, 4d, 1.1d), M_world.P_148((Val)("home"), 0d, (-12d), 1.1d), 5d);
_ = line_705(M_world.P_148((Val)("home"), 0d, (-19d), 1.2d), M_700((Val)(0d), (Val)(50d), 1.2d), 6d);
_ = line_705(M_700((Val)(2d), (Val)(44d), 1.1d), M_700((Val)(5d), (Val)(37d), 1.1d), 4d);
_ = line_705(M_700((Val)(2d), (Val)(26d), 1.1d), M_700((Val)(1d), (Val)(12d), 1.1d), 5d);
_ = line_705(M_700((Val)((-8d)), (Val)(10d), 1.1d), M_700((Val)((-20d)), (Val)((-1d)), 1.1d), 5d);
_ = ring_707(M_700((Val)((-26d)), (Val)((-8d)), 1.3d), 3.4d, 8d);
_ = arc_706(M_700((Val)((-31d)), (Val)((-9d)), 3.5d), M_world.P_148((Val)("perch"), 6d, 1d, 3.5d), 9d, 2d);
_ = ring_707(M_world.P_148((Val)("perch"), 0d, 0d, 1.2d), 4.5d, 6d);
_ = line_705(M_700((Val)(6d), (Val)((-10d)), 1.1d), M_700((Val)(15d), (Val)((-20d)), 1.1d), 4d);
_ = line_705(M_700((Val)(1d), (Val)((-14d)), 1.1d), M_700((Val)((-2d)), (Val)((-32d)), 1.1d), 5d);
_ = ring_707(J.M(M_700(J.Get(M_world.POND_85, N.lx, ref S[3230]), J.Get(M_world.POND_85, N.lz, ref S[3231]), 0d), N.setY, ref S[3232], J.Add(J.Add(J.Get(G_696, N.MAIN_Y, ref S[3233]), J.Get(M_world.POND_85, N.level, ref S[3234])), (Val)(1.3d))), 5d, 8d);
_ = ring_707(M_700((Val)(15d), (Val)(24d), 1.1d), 3d, 5d);
_ = line_705(M_700((Val)((-10d)), (Val)(34d), 1.1d), M_700((Val)((-10d)), (Val)(26d), 1.1d), 3d);
_ = arc_706(M_700((Val)(30d), (Val)(24d), 3d), M_world.P_148((Val)("step1"), 0d, 0d, 1.4d), 4d, 2d);
_ = J.M(m_704, N.add, ref S[3235], M_world.P_148((Val)("step2"), 0d, 0d, 1.4d));
_ = ring_707(M_world.P_148((Val)("crown"), 0d, 0d, 1.3d), 3.2d, 10d);
{ Arr t254 = (kept87 ??= J.It(J.A(J.A((-40d), 20d), J.A(38d, (-6d)), J.A((-20d), 40d), J.A(40d, 28d), J.A((-34d), (-30d)), J.A(12d, (-44d)), J.A((-44d), (-4d))))); for (int it254 = 0; it254 < t254.n; it254++) { Val x_838 = J.At(t254.a[it254], 0d);
Val z_839 = J.At(t254.a[it254], 1d);
{ _ = J.M(m_704, N.add, ref S[3236], M_700(x_838, z_839, 1.1d));
} } }
_ = line_705(Q_701((Val)((-40d)), (Val)(0d), 1.1d), Q_701((Val)((-28d)), (Val)(4d), 1.1d), 5d);
_ = line_705(Q_701((Val)((-20d)), (Val)(16d), 1.1d), Q_701((Val)((-2d)), (Val)(27d), 1.1d), 6d);
_ = line_705(Q_701((Val)((-22d)), (Val)((-8d)), 1.1d), Q_701((Val)((-2d)), (Val)((-29d)), 1.1d), 7d);
_ = ring_707(J.M(Q_701((Val)(0d), (Val)(0d), 0d), N.setY, ref S[3237], (J.Gn(G_696, N.MIST_Y, ref S[3238]) - 6.2d)), 9d, 12d);
_ = ring_707(M_world.P_148((Val)("mist"), 0d, 0d, 1.3d), 1.8d, 4d);
_ = arc_706(J.M(J.M(J.Get(J.At(J.Get(G_696, N.seeds, ref S[3239]), 0d), N.pos, ref S[3240]), N.clone, ref S[3241]), N.setY, ref S[3242], (J.Yn(J.Get(J.At(J.Get(G_696, N.seeds, ref S[3243]), 0d), N.pos, ref S[3244]), ref S[3245]) + 3d)), M_world.P_148((Val)("ledge"), (-4d), 0d, 2d), 7d, 3d);
_ = ring_707(M_world.P_148((Val)("ledge"), 0d, 0d, 1.3d), 3.6d, 8d);
_ = arc_706(Q_701((Val)((-9d)), (Val)(9d), 7d), M_world.P_148((Val)("mist"), 0d, 0d, 3d), 5d, 2d);
{ Arr t255 = (kept88 ??= J.It(J.A(J.A(30d, 24d), J.A(36d, (-4d)), J.A((-34d), (-22d)), J.A(10d, 38d), J.A((-14d), (-38d)), J.A(38d, 16d), J.A((-36d), 18d)))); for (int it255 = 0; it255 < t255.n; it255++) { Val x_840 = J.At(t255.a[it255], 0d);
Val z_841 = J.At(t255.a[it255], 1d);
{ _ = J.M(m_704, N.add, ref S[3246], Q_701(x_840, z_841, 1.1d));
} } }
_ = line_705(M_world.P_148((Val)("hush"), (-30d), 0d, 1.1d), M_world.P_148((Val)("hush"), (-16d), (-2d), 1.1d), 5d);
_ = arc_706(J.M(J.M(J.Get(J.At(J.Get(G_696, N.seeds, ref S[3247]), 4d), N.pos, ref S[3248]), N.clone, ref S[3249]), N.setY, ref S[3250], (J.Yn(J.Get(J.At(J.Get(G_696, N.seeds, ref S[3251]), 4d), N.pos, ref S[3252]), ref S[3253]) + 5d)), M_world.P_148((Val)("h1"), 0d, 0d, 2d), 4d, 2.5d);
{ double k_842 = 0d;
for (; (k_842 < 4d); k_842++) { { _ = arc_706(J.M(J.M(J.Get(J.At(J.Get(G_696, N.seeds, ref S[3254]), (5d + k_842)), N.pos, ref S[3255]), N.clone, ref S[3256]), N.setY, ref S[3257], (J.Yn(J.Get(J.At(J.Get(G_696, N.seeds, ref S[3258]), (5d + k_842)), N.pos, ref S[3259]), ref S[3260]) + 5d)), ((k_842 < 3d) ? M_world.P_148(J.Get(J.At(T_702, (k_842 + 1d)), N.id, ref S[3261]), 0d, 0d, 2d) : M_world.P_148((Val)("arena"), ((J.Gn(J.At(T_702, 3d), N.lx, ref S[3262]) * 0.55d) / J.N(M_world.islandScale_151("arena"))), ((J.N(J.Get(J.At(T_702, 3d), N.lz, ref S[3263])) * 0.55d) / J.N(M_world.islandScale_151("arena"))), 2d)), 4d, 2.5d);
} } }
{ Arr t256 = (kept89 ??= J.It(J.A(J.A(24d, 6d), J.A((-6d), 26d), J.A(16d, (-20d)), J.A((-20d), (-22d)), J.A(28d, (-14d))))); for (int it256 = 0; it256 < t256.n; it256++) { Val x_843 = J.At(t256.a[it256], 0d);
Val z_844 = J.At(t256.a[it256], 1d);
{ _ = J.M(m_704, N.add, ref S[3264], M_world.P_148((Val)("hush"), J.N(x_843), J.N(z_844), 1.1d));
} } }
_ = line_705(M_world.P_148((Val)("gale"), 36d, 0d, 1.1d), M_world.P_148((Val)("gale"), 12d, 0d, 1.1d), 6d);
{ Arr t257 = J.It(J.A(J.A(J.At(J.Get(G_696, N.vents, ref S[3265]), 0d), 5d), J.A(J.At(J.Get(G_696, N.vents, ref S[3266]), 1d), 5d), J.A(J.At(J.Get(G_696, N.vents, ref S[3267]), 2d), 8d))); for (int it257 = 0; it257 < t257.n; it257++) { Val v_845 = J.At(t257.a[it257], 0d);
Val n_846 = J.At(t257.a[it257], 1d);
{ { double i_847 = 0d;
for (; (i_847 < J.N(n_846)); i_847++) { { _ = J.M(m_704, N.add, ref S[3268], J.M(v3_37, N.set, ref S[3269], J.X(J.Get(v_845, N.pos, ref S[3270]), ref S[3271]), ((J.Yn(J.Get(v_845, N.pos, ref S[3272]), ref S[3273]) + 3d) + ((i_847 * (J.N(J.Get(v_845, N.h, ref S[3274])) - 3d)) / J.N(n_846))), J.Z(J.Get(v_845, N.pos, ref S[3275]), ref S[3276])));
} } }
} } }
_ = arc_706(M_world.P_148((Val)("gc1"), 4d, 0d, 14d), M_world.P_148((Val)("gc2"), (-4d), 0d, 3d), 7d, 1d);
_ = J.M(M_world.CRESTS_81, N.forEach, ref S[3277], J.F1((_158, c_848) => ring_707(M_world.P_148(J.Get(c_848, N.id, ref S[3278]), 0d, 0d, 1.3d), 3.6d, 5d)));
{ Arr t258 = (kept90 ??= J.It(J.A(J.A((-28d), (-6d)), J.A((-22d), 24d), J.A(30d, (-18d)), J.A(26d, 24d), J.A((-6d), 30d), J.A((-32d), 10d)))); for (int it258 = 0; it258 < t258.n; it258++) { Val x_849 = J.At(t258.a[it258], 0d);
Val z_850 = J.At(t258.a[it258], 1d);
{ _ = J.M(m_704, N.add, ref S[3279], M_world.P_148((Val)("gale"), J.N(x_849), J.N(z_850), 1.1d));
} } }
_ = J.M(J.Get(G_696, N.lanterns, ref S[3280]), N.forEach, ref S[3281], J.F1((_159, l_851) => J.M(m_704, N.add, ref S[3282], J.M(J.M(J.Get(l_851, N.pos, ref S[3283]), N.clone, ref S[3284]), N.setY, ref S[3285], (J.Yn(J.Get(l_851, N.pos, ref S[3286]), ref S[3287]) + 1.2d)))));
_ = J.M(J.Get(G_696, N.pyres, ref S[3288]), N.forEach, ref S[3289], J.F1((_160, b_852) => ring_707(J.M(J.M(J.Get(b_852, N.pos, ref S[3290]), N.clone, ref S[3291]), N.setY, ref S[3292], (J.Yn(J.Get(b_852, N.pos, ref S[3293]), ref S[3294]) + 1.3d)), 3.4d, 5d)));
{ Arr t259 = (kept91 ??= J.It(J.A(J.A((-34d), (-4d)), J.A(36d, 4d), J.A((-20d), 28d), J.A(24d, 30d), J.A(8d, 38d), J.A((-36d), 20d), J.A(14d, (-34d))))); for (int it259 = 0; it259 < t259.n; it259++) { Val x_853 = J.At(t259.a[it259], 0d);
Val z_854 = J.At(t259.a[it259], 1d);
{ _ = J.M(m_704, N.add, ref S[3295], M_world.P_148((Val)("dusk"), J.N(x_853), J.N(z_854), 1.1d));
} } }
_ = J.Set(G_696, N.roadMotes, ref S[3328], J.F1((_161, r_855) => { { double k_856_o = 0d;
for (; (k_856_o < (J.Len(J.Get(r_855, N.islets, ref S[3297])) - 1d)); k_856_o++) { double k_856 = k_856_o;
{ Val v_857 = J.M(J.Get(G_696, N.roadVents, ref S[3298]), N.find, ref S[3299], J.F1((_162, x_859) => (Val)((J.Eq(J.Get(x_859, N.road, ref S[3300]), r_855) && (Lib.Hypot((J.Xn(J.Get(x_859, N.pos, ref S[3309]), ref S[3310]) - J.Gn(J.At(J.Get(r_855, N.islets, ref S[3311]), k_856), N.cx, ref S[3312])), (J.Zn(J.Get(x_859, N.pos, ref S[3313]), ref S[3314]) - J.N(J.Get(J.At(J.Get(r_855, N.islets, ref S[3315]), k_856), N.cz, ref S[3316])))) < 3d)))));
Val nx_858 = J.At(J.Get(r_855, N.islets, ref S[3317]), (k_856 + 1d));
_ = arc_706(J.M(J.M(J.Get(v_857, N.pos, ref S[3318]), N.clone, ref S[3319]), N.setY, ref S[3320], (J.Yn(J.Get(v_857, N.pos, ref S[3321]), ref S[3322]) + 13d)), (Val)new Three.Vector3(J.Get(nx_858, N.cx, ref S[3323]), (M_world.groundAt_145(J.Gn(nx_858, N.cx, ref S[3324]), J.N(J.Get(nx_858, N.cz, ref S[3325])), (J.Gn(nx_858, N.cy, ref S[3326]) + 5d)) + 2.2d), J.Get(nx_858, N.cz, ref S[3327])), 5d, 3d);
} } }
return default(Val);
}));
{ Arr t261 = J.It(M_world.ROADS_129); for (int it261 = 0; it261 < t261.n; it261++) { Val r_860 = t261.a[it261];
{ if (!J.T(J.M(J.A("wick", "reed", "down", "holl", "fair"), N.includes, ref S[3329], J.Get(r_860, N.to, ref S[3330])))) { _ = J.M(G_696, N.roadMotes, ref S[3331], r_860);
}
} } }
Val off_708(string id_861, double dx_862, double dz_863, double up_864) { Val q_865 = M_world.P_148((Val)(id_861), 0d, 0d, 0d);
Val k_866 = M_world.islandScale_151(id_861);
return (Val)new Three.Vector3((J.Xn(q_865, ref S[3332]) + (dx_862 * J.N(k_866))), (J.Yn(q_865, ref S[3333]) + up_864), (J.Zn(q_865, ref S[3334]) + (dz_863 * J.N(k_866))));
}
Val SP_709 = J.O(L41, J.A(off_708("home", (-2.4d), (-3.4d), 15.6d), off_708("home", 0d, (-28d), (-2.6d)), off_708("home", 41d, 10d, 2.5d), M_world.P_148((Val)("home"), (-10.8d), (-6.2d), 1.2d), M_world.P_148((Val)("home"), 8.2d, (-7.6d), 7.1d), M_world.P_148((Val)("home"), 2d, 4d, 17d)), J.A(M_world.P_148((Val)("perch"), (-4d), 3d, 1.2d), M_world.P_148((Val)("main"), (-14d), 30d, 10.5d), M_world.P_148((Val)("main"), 2.5d, (-40d), 5d), M_world.P_148((Val)("main"), 24d, 12d, 8.5d), M_world.P_148((Val)("step2"), 0d, 0d, 1.3d), off_708("perch", (-15d), 1d, 2.5d), M_world.P_148((Val)("main"), (-26d), (-8d), 10d), M_world.P_148((Val)("main"), 18.5d, 31.5d, 1.2d)), J.A(M_world.P_148((Val)("ledge"), 3.4d, (-3d), 1.2d), M_world.P_148((Val)("mist"), 0d, 0d, 7.5d), off_708("mist", 10d, (-8d), 0.7d), M_world.P_148((Val)("mist"), 39d, 15d, 1.2d), J.M(J.M(J.Get(J.At(J.Get(G_696, N.seeds, ref S[3335]), 2d), N.pos, ref S[3336]), N.clone, ref S[3337]), N.setY, ref S[3338], (J.Yn(J.Get(J.At(J.Get(G_696, N.seeds, ref S[3339]), 2d), N.pos, ref S[3340]), ref S[3341]) + 15.5d)), off_708("mist", 2d, 51d, 2d), M_world.P_148((Val)("mist"), (-20d), 26d, 8.5d), M_world.P_148((Val)("mist"), 29d, (-27d), 1.2d)), J.A(M_world.P_148((Val)("gc2"), 3.5d, (-3d), 1.2d), off_708("gale", (-7d), (-9d), 17d), M_world.P_148((Val)("gale"), 24d, 8d, 9d), off_708("gale", 2d, (-19d), 21d), M_world.P_148((Val)("gc3"), (-3.4d), 2d, 1.2d), off_708("gale", (-49d), 4d, 2d), M_world.P_148((Val)("gale"), (-31d), 11d, 1.2d), M_world.P_148((Val)("gale"), 0d, 0d, 8.5d)), J.A(M_world.P_148((Val)("dusk"), (-35d), 12d, 1.2d), M_world.P_148((Val)("dusk"), 35d, (-13d), 1.2d), M_world.P_148((Val)("dusk"), (-13d), 33d, 1.2d), M_world.P_148((Val)("dusk"), 21d, 27d, 1.2d), M_world.P_148((Val)("dusk"), 0d, 33d, 9.5d), M_world.P_148((Val)("dusk"), 6d, (-36d), 7.5d), M_world.P_148((Val)("dusk"), (-36d), (-12d), 1.2d), off_708("dusk", 4d, 50d, 2d)), J.A(M_world.P_148((Val)("h2"), 3d, (-3.5d), 1.2d), M_world.P_148((Val)("h4"), (-3d), 3.5d, 1.2d), M_world.P_148((Val)("hush"), (-24d), (-9d), 1.2d), M_world.P_148((Val)("arena"), 0d, 0d, 11d), M_world.P_148((Val)("hush"), 30d, 2d, 1.2d), off_708("hush", 42d, (-6d), 2.5d), M_world.P_148((Val)("hush"), 14d, (-24d), 9d), M_world.P_148((Val)("arena"), 9d, 9d, 1.2d)));
_ = J.Set(J.At(J.Get(SP_709, N.mist, ref S[3344]), 2d), N.y, ref S[3345], ((J.Gn(G_696, N.MIST_Y, ref S[3343]) - 0.85d) + 1d));
_ = J.Set(G_696, N.sparks, ref S[3346], J.A());
{ Arr t263 = J.It(Lib.Object_keys(SP_709)); for (int it263 = 0; it263 < t263.n; it263++) { Val isle_867 = t263.a[it263];
{ _ = J.M(J.GetK(SP_709, isle_867), N.forEach, ref S[3347], J.F2((_164, q_868, i_869) => J.M(J.Get(G_696, N.sparks, ref S[3348]), N.push, ref S[3349], J.New((Val)Sparkling_64, J.Add(isle_867, i_869), isle_867, q_868, s_699))));
} } }
return default(Val);
}
}
}
