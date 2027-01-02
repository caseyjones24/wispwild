// Written by unity/tools/translate from src/entities.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_entities {
static readonly Site[] S = new Site[3186];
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
static readonly Lit L23 = new Lit(N.color, N.emissive, N.vertexColors, N.rim);
static readonly Lit L24 = new Lit(N.color, N.emissive, N.rim);
static readonly Lit L25 = new Lit(N.color, N.emissive, N.side, N.vertexColors);
static readonly Lit L26 = new Lit(N.color, N.vertexColors);
static readonly Lit L27 = new Lit(N.color, N.emissive, N.roughness, N.metalness);
static readonly Lit L28 = new Lit(N.value);
static readonly Lit L29 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L30 = new Lit(N.body, N.extra);
static readonly Lit L31 = new Lit(N.transparent, N.side, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L32 = new Lit(N.c, N.d, N.hot, N.k, N.op, N.flash, N.t, N.wob);
static readonly Lit L33 = new Lit(N.color, N.transparent, N.fog);
static readonly Lit L34 = new Lit(N.color, N.transparent, N.opacity, N.fog, N.depthWrite);
static readonly Lit L35 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.roughness, N.transparent, N.opacity, N.flatShading);
static readonly Lit L36 = new Lit(N.lx, N.lz);
static readonly Lit L37 = new Lit(N.x, N.z, N.r, N.@base, N.top, N.bottom, N.solid, N.cover);
static readonly Lit L38 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L39 = new Lit(N.x, N.z, N.y, N.obj, N.blades, N.spin, N.vent);
static readonly Lit L40 = new Lit(N.mist, N.gale, N.dusk, N.hush, N.cspout, N.craft, N.chollow, N.wick);
static readonly Lit L41 = new Lit(N.color, N.side);
static readonly Lit L42 = new Lit(N.to, N.pos, N.obj, N.lid, N.glow);
static readonly Lit L43 = new Lit(N.home, N.main, N.mist, N.gale, N.dusk, N.hush);
public static Val v3_31;
public static Val v3b_32;
public static Val WISP_COL_33;
public static Val beaconGeo_34;
public static Val wispGeo_36;
public static Val WISP_SKIN_39;
public static Val WISP_SKIN2_40;
public static Val eyeG_41;
public static Val lookV_45;
public static Val tipV_46;
public static double CAST_T_47;
public static Val rest_48;
public static readonly Cls Wisp_50 = new Cls("Wisp");
public static double MOTE_CAP_51;
public static readonly Cls Motes_52 = new Cls("Motes");
public static readonly Cls Brazier_53 = new Cls("Brazier");
public static readonly Cls Vent_54 = new Cls("Vent");
public static readonly Cls Lantern_55 = new Cls("Lantern");
public static Val sparkTex_57;
public static readonly Cls Sparkling_58 = new Cls("Sparkling");
public static readonly Cls Spring_59 = new Cls("Spring");
public static readonly Cls SeedPod_60 = new Cls("SeedPod");
public static readonly Cls Bramble_61 = new Cls("Bramble");
public static Val gloomGeo_65;
public static Val eyeGeo_66;
public static Val sulkL_67;
public static Val sulkR_68;
public static Val footGeo_69;
public static Val iceGeo_70;
public static Val ice0_71;
public static readonly Cls Gloomling_73 = new Cls("Gloomling");
public static Val WARM_74;
public static Val COOL_75;
public static Val EYE_76;
public static Val EYEHOT_77;
public static Val hornGeo_78;
public static Val shellLip_79;
public static Val shellG_80;
public static readonly Cls Gloomshell_82 = new Cls("Gloomshell");
public static Val wingBody_83;
public static Val wingG_84;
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
static Arr kept92;
static Arr kept93;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_31 = default(Val); v3b_32 = default(Val); WISP_COL_33 = default(Val); beaconGeo_34 = default(Val); wispGeo_36 = default(Val); WISP_SKIN_39 = default(Val); WISP_SKIN2_40 = default(Val); eyeG_41 = default(Val); lookV_45 = default(Val); tipV_46 = default(Val); CAST_T_47 = default(double); rest_48 = default(Val); MOTE_CAP_51 = default(double); sparkTex_57 = default(Val); gloomGeo_65 = default(Val); eyeGeo_66 = default(Val); sulkL_67 = default(Val); sulkR_68 = default(Val); footGeo_69 = default(Val); iceGeo_70 = default(Val); ice0_71 = default(Val); WARM_74 = default(Val); COOL_75 = default(Val); EYE_76 = default(Val); EYEHOT_77 = default(Val); hornGeo_78 = default(Val); shellLip_79 = default(Val); shellG_80 = default(Val); wingBody_83 = default(Val); wingG_84 = default(Val); daisGeo_88 = default(Val); gemGeo_89 = default(Val); steleGeo_90 = default(Val); glyphGeo_91 = default(Val); kq1_94 = default(Val); kq2_95 = default(Val); kq3_96 = default(Val); ke_97 = default(Val); kv_98 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_cast.Init();
M_hero.Init();
M_world.Init();
M_levels.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_31 = (Val)new Three.Vector3();
v3b_32 = (Val)new Three.Vector3();
WISP_COL_33 = J.O(L0, 16747068d, 8382207d, 11985770d, 5938431d);
beaconGeo_34 = (Val)new Three.CylinderGeometry(0.3d, 0.5d, 70d, 8d, 1d, true);
_ = J.M(beaconGeo_34, N.translate, ref S[0], 0d, 35d, 0d);
wispGeo_36 = (Val)J.O0();
WISP_SKIN_39 = J.O(L0, J.O(L1, 14696474d, 16769658d, 0.85d, 0.13d), J.O(L1, 4169424d, 15400191d, 0.55d, 0.03d), J.O(L2, 5925448d, 14215344d, 0.3d), J.O(L1, 2314432d, 12576511d, 0.6d, 0.05d));
WISP_SKIN2_40 = J.O(L3, 10135686d);
eyeG_41 = (Val)new Three.SphereGeometry(1d, 14d, 10d);
lookV_45 = (Val)new Three.Vector3();
tipV_46 = (Val)new Three.Vector3();
CAST_T_47 = 0.45d;
rest_48 = J.O(L4, (-1d), 0d, 0d);
Wisp_50.Setup(default(Val));
Wisp_50.ctor = (Fn)J.F3(Wisp_50_ctor).o;
Wisp_50.Method(N.build, J.F1(Wisp_50_build));
Wisp_50.Method(N.pose, J.F4(Wisp_50_pose));
Wisp_50.Method(N.fly, J.F0(Wisp_50_fly));
Wisp_50.Method(N.setEvolved, J.F1(Wisp_50_setEvolved));
Wisp_50.Method(N.update, J.F2(Wisp_50_update));
MOTE_CAP_51 = 640d;
Motes_52.Setup(default(Val));
Motes_52.ctor = (Fn)J.F1(Motes_52_ctor).o;
Motes_52.Method(N.add, J.F2(Motes_52_add));
Motes_52.Method(N.update, J.F2(Motes_52_update));
Motes_52.Method(N.kill, J.F1(Motes_52_kill));
Brazier_53.Setup(default(Val));
Brazier_53.ctor = (Fn)J.F3(Brazier_53_ctor).o;
Brazier_53.Method(N.light, J.F2(Brazier_53_light));
Brazier_53.Method(N.kindle, J.F2(Brazier_53_kindle));
Brazier_53.Method(N.snuff, J.F0(Brazier_53_snuff));
Brazier_53.Method(N.update, J.F2(Brazier_53_update));
Brazier_53.Getter(N.radius, J.F0(Brazier_53_get_radius));
Vent_54.Setup(default(Val));
Vent_54.ctor = (Fn)J.F5(Vent_54_ctor).o;
Vent_54.Method(N.update, J.F2(Vent_54_update));
Lantern_55.Setup(default(Val));
Lantern_55.ctor = (Fn)J.F3(Lantern_55_ctor).o;
Lantern_55.Method(N.light, J.F2(Lantern_55_light));
Lantern_55.Method(N.kindle, J.F2(Lantern_55_kindle));
Lantern_55.Method(N.snuff, J.F0(Lantern_55_snuff));
Lantern_55.Method(N.update, J.F1(Lantern_55_update));
Lantern_55.Getter(N.radius, J.F0(Lantern_55_get_radius));
sparkTex_57 = Val.Null;
Sparkling_58.Setup(default(Val));
Sparkling_58.ctor = (Fn)J.F4(Sparkling_58_ctor).o;
Sparkling_58.Method(N.take, J.F0(Sparkling_58_take));
Sparkling_58.Method(N.update, J.F2(Sparkling_58_update));
Spring_59.Setup(default(Val));
Spring_59.ctor = (Fn)J.F3(Spring_59_ctor).o;
Spring_59.Method(N.wake, J.F2(Spring_59_wake));
Spring_59.Method(N.kindle, J.F2(Spring_59_kindle));
Spring_59.Method(N.snuff, J.F0(Spring_59_snuff));
Spring_59.Method(N.update, J.F2(Spring_59_update));
Spring_59.Getter(N.radius, J.F0(Spring_59_get_radius));
SeedPod_60.Setup(default(Val));
SeedPod_60.ctor = (Fn)J.F4(SeedPod_60_ctor).o;
SeedPod_60.Method(N.grow, J.F1(SeedPod_60_grow));
SeedPod_60.Method(N.update, J.F2(SeedPod_60_update));
Bramble_61.Setup(default(Val));
Bramble_61.ctor = (Fn)J.F4(Bramble_61_ctor).o;
Bramble_61.Method(N.ignite, J.F0(Bramble_61_ignite));
Bramble_61.Method(N.douse, J.F0(Bramble_61_douse));
Bramble_61.Method(N.update, J.F2(Bramble_61_update));
gloomGeo_65 = sootGeo_63(0.8d, J.A(J.A(1.2d, 0.18d, 0.62d, 0.62d), J.A(3.6d, 0.62d, 0.42d, 0.5d), J.A(5.6d, 0.6d, 0.46d, 0.5d), J.A(2.4d, 0.95d, 0.26d, 0.42d)), 0.82d);
eyeGeo_66 = (Val)new Three.SphereGeometry(0.13d, 12d, 9d);
sulkL_67 = sulkEye_64(0.17d, (Val)((-1d)), 0.25d, 0.45d);
sulkR_68 = sulkEye_64(0.17d, (Val)(1d), 0.25d, 0.45d);
footGeo_69 = J.M((Val)new Three.SphereGeometry(0.2d, 14d, 9d), N.scale, ref S[1200], 1d, 0.6d, 1.35d);
iceGeo_70 = (Val)new Three.IcosahedronGeometry(1.25d, 0d);
ice0_71 = Val.Null;
Gloomling_73.Setup(default(Val));
Gloomling_73.ctor = (Fn)J.F3(Gloomling_73_ctor).o;
Gloomling_73.Method(N.build, J.F1(Gloomling_73_build));
Gloomling_73.Method(N.blocks, J.F0(Gloomling_73_blocks));
Gloomling_73.Method(N.damage, J.F5(Gloomling_73_damage));
Gloomling_73.Method(N.freeze, J.F1(Gloomling_73_freeze));
Gloomling_73.Method(N.shatter, J.F1(Gloomling_73_shatter));
Gloomling_73.Method(N.die, J.F2(Gloomling_73_die));
Gloomling_73.Method(N.timers, J.F1(Gloomling_73_timers));
Gloomling_73.Method(N.fall, J.F2(Gloomling_73_fall));
Gloomling_73.Method(N.landed, J.F0(Gloomling_73_landed));
Gloomling_73.Method(N.letGo, J.F1(Gloomling_73_letGo));
Gloomling_73.Method(N.notice, J.F1(Gloomling_73_notice));
Gloomling_73.Method(N.tumble, J.F2(Gloomling_73_tumble));
Gloomling_73.Method(N.step, J.F5(Gloomling_73_step));
Gloomling_73.Method(N.bonk, J.F1(Gloomling_73_bonk));
Gloomling_73.Method(N.fight, J.F2(Gloomling_73_fight));
Gloomling_73.Method(N.update, J.F2(Gloomling_73_update));
Gloomling_73.Method(N.pose, J.F1(Gloomling_73_pose));
WARM_74 = (Val)new Three.Color(16738842d);
COOL_75 = (Val)new Three.Color(1576750d);
EYE_76 = (Val)new Three.Color(15788287d);
EYEHOT_77 = (Val)new Three.Color(16760896d);
_ = J.Set(J.Get((Val)Gloomling_73, N.prototype, ref S[1967]), N.fightPose, ref S[1968], J.F1((self63, dt_486) => { Val p_487 = J.Get(self63, N.pos, ref S[1902]);
Val m_488 = J.Get(self63, N.mode, ref S[1903]);
Val o_489 = J.Get(self63, N.obj, ref S[1904]);
Val still_490 = (J.T(out Val t159, J.Get(self63, N.air, ref S[1905])) ? t159 : (Val)((J.Gn(self63, N.stun, ref S[1907]) > 0d)));
_ = J.Set(self63, N.hopT, ref S[1909], Lib.Max(0d, ((J.T(out double t160, J.Gn(self63, N.hopT, ref S[1908])) ? t160 : 0d) - J.N(dt_486))));
double heat_491 = (J.Eq(m_488, (Val)("tell")) ? (1d - (Lib.Max(0d, J.Gn(self63, N.mt, ref S[1910])) / 0.62d)) : (J.Eq(m_488, (Val)("lunge")) ? 1d : 0d));
_ = J.Set(self63, N.heat, ref S[1911], heat_491);
double y_492 = 0d;
double sy_493 = 1d;
double sxz_494 = 1d;
double shake_495 = 0d;
if (J.T(still_490)) { } else if (J.Eq(m_488, (Val)("tell"))) { _ = (sy_493 = (1d - (0.45d * Lib.Min(1d, (heat_491 * 2.2d)))));
_ = (sxz_494 = (1d + (0.22d * Lib.Min(1d, (heat_491 * 2.2d)))));
_ = (shake_495 = (0.07d * heat_491));
} else if (J.Eq(m_488, (Val)("lunge"))) { _ = (sy_493 = 0.92d);
_ = (y_492 = (Lib.Sin((Lib.Max(0d, Lib.Min(1d, (1d - (J.Gn(self63, N.mt, ref S[1912]) / 0.5d)))) * Math.PI)) * 0.8d));
} else if (J.Eq(m_488, (Val)("rest"))) { _ = (sy_493 = (0.85d + (Lib.Sin((J.N(J.Get(self63, N.t, ref S[1913])) * 16d)) * 0.05d)));
} else if (!J.Eq(m_488, (Val)("down"))) { _ = (y_492 = (Math.Abs(Lib.Sin((J.N(J.Get(self63, N.t, ref S[1914])) * 6d))) * 0.45d));
_ = (sy_493 = (1d + (Lib.Sin((J.N(J.Get(self63, N.t, ref S[1915])) * 12d)) * 0.08d)));
_ = (sxz_494 = (1d / sy_493));
}




if ((J.Gn(self63, N.hopT, ref S[1917]) > 0d)) { _ = (y_492 += (Lib.Sin(((J.Gn(self63, N.hopT, ref S[1918]) / 0.35d) * Math.PI)) * 0.9d));
}
bool down_496 = J.Eq(m_488, (Val)("down"));
double want_497 = (down_496 ? Math.PI : 0d);
_ = J.Set(J.Tmp(out Val t161, J.Get(o_489, N.rotation, ref S[1919])), N.z, ref S[1923], (J.Zn(t161, ref S[1920]) + ((want_497 - J.Zn(J.Get(o_489, N.rotation, ref S[1921]), ref S[1922])) * Lib.Min(1d, (J.N(dt_486) * 14d)))));
double over_498 = (Lib.Sin((J.Zn(J.Get(o_489, N.rotation, ref S[1924]), ref S[1925]) / 2d)) * J.Yn(J.Get(o_489, N.scale, ref S[1926]), ref S[1927]));
if (down_496) { _ = J.Set(J.Tmp(out Val t162, J.Get(o_489, N.rotation, ref S[1928])), N.y, ref S[1931], (J.Yn(t162, ref S[1929]) + (Lib.Sin((J.N(J.Get(self63, N.t, ref S[1930])) * 14d)) * 0.05d)));
if ((Lib.Random() < (J.N(dt_486) * 9d))) { double a_499 = (J.N(J.Get(self63, N.t, ref S[1932])) * 5d);
_ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1933], (J.Xn(p_487, ref S[1934]) + (Lib.Cos(a_499) * 0.9d)), (J.Yn(p_487, ref S[1935]) + 1.9d), (J.Zn(p_487, ref S[1936]) + (Lib.Sin(a_499) * 0.9d))), J.O(L7, 0d, 0.4d, 0d), J.O(L8, 16769146d, 0.5d, 0.35d));
}
}
_ = J.M(J.Get(o_489, N.position, ref S[1937]), N.set, ref S[1938], (J.Xn(p_487, ref S[1939]) + ((Lib.Random() - 0.5d) * shake_495)), ((J.Yn(p_487, ref S[1940]) + y_492) + (over_498 * 1.5d)), (J.Zn(p_487, ref S[1941]) + ((Lib.Random() - 0.5d) * shake_495)));
_ = J.M(J.Get(J.Get(self63, N.body, ref S[1942]), N.scale, ref S[1943]), N.set, ref S[1944], sxz_494, (sy_493 * ((J.Gn(self63, N.hitT, ref S[1946]) > 0d) ? 0.6d : 1d)), (J.Eq(m_488, (Val)("lunge")) ? 1.35d : sxz_494));
_ = J.Set(J.Get(J.Get(self63, N.body, ref S[1949]), N.position, ref S[1950]), N.y, ref S[1951], (0.75d * (J.Eq(m_488, (Val)("tell")) ? (0.35d + (0.65d * sy_493)) : 1d)));
if ((J.Gn(self63, N.hitT, ref S[1953]) > 0d)) { _ = J.M(J.Get(J.Get(J.Get(self63, N.body, ref S[1954]), N.material, ref S[1955]), N.emissive, ref S[1956]), N.setHex, ref S[1957], 16777215d);
} else { _ = J.M(J.M(J.Get(J.Get(J.Get(self63, N.body, ref S[1958]), N.material, ref S[1959]), N.emissive, ref S[1960]), N.copy, ref S[1961], COOL_75), N.lerp, ref S[1962], WARM_74, (heat_491 * 0.85d));
}
_ = J.M(J.M(J.Get(J.Get(self63, N.eyeM, ref S[1963]), N.color, ref S[1964]), N.copy, ref S[1965], EYE_76), N.lerp, ref S[1966], EYEHOT_77, heat_491);
return default(Val);
}));
hornGeo_78 = J.C(J.F0((_64) => { Val g_500 = (Val)new Three.CylinderGeometry(0.012d, 0.17d, 0.62d, 14d, 8d);
Val p_501 = J.Get(J.Get(g_500, N.attributes, ref S[1969]), N.position, ref S[1970]);
{ double i_502 = 0d;
for (; (i_502 < J.N(J.Get(p_501, N.count, ref S[1972]))); i_502++) { { double t_503 = ((J.N(J.M(p_501, N.getY, ref S[1973], i_502)) / 0.62d) + 0.5d);
_ = J.M(p_501, N.setXYZ, ref S[1974], i_502, (J.N(J.M(p_501, N.getX, ref S[1975], i_502)) + ((t_503 * t_503) * 0.16d)), (J.N(J.M(p_501, N.getY, ref S[1976], i_502)) + 0.27d), J.M(p_501, N.getZ, ref S[1977], i_502));
} } }
_ = J.M(g_500, N.computeVertexNormals, ref S[1978]);
return g_500;
}));
shellLip_79 = (Val)new Three.TorusGeometry(0.95d, 0.085d, 10d, 36d);
shellG_80 = default(Val);
Gloomshell_82.Setup((Val)Gloomling_73);
Gloomshell_82.ctor = (Fn)J.F3(Gloomshell_82_ctor).o;
Gloomshell_82.Method(N.build, J.F1(Gloomshell_82_build));
Gloomshell_82.Method(N.blocks, J.F1(Gloomshell_82_blocks));
Gloomshell_82.Method(N.landed, J.F0(Gloomshell_82_landed));
Gloomshell_82.Method(N.update, J.F2(Gloomshell_82_update));
wingBody_83 = sootGeo_63(0.55d, J.A(J.A(0.15d, 0.62d, 0.5d, 0.42d), J.A(2.99d, 0.62d, 0.5d, 0.42d), J.A(1.57d, 2.4d, 0.2d, 0.5d)), 1d);
wingG_84 = J.C(J.F0((_70) => { Val g_534 = (Val)new Three.PlaneGeometry(1d, 1d, 24d, 7d);
Val p_535 = J.Get(J.Get(g_534, N.attributes, ref S[2059]), N.position, ref S[2060]);
Val c_536 = J.A();
{ double i_537 = 0d;
for (; (i_537 < J.N(J.Get(p_535, N.count, ref S[2062]))); i_537++) { { double u_538 = (J.N(J.M(p_535, N.getX, ref S[2063], i_537)) + 0.5d);
double t_539 = (0.5d - J.N(J.M(p_535, N.getY, ref S[2064], i_537)));
double f_540 = (u_538 * 3d);
double sc_541 = Math.Abs(Lib.Sin((f_540 * Math.PI)));
double front_542 = ((0.34d + (0.34d * Lib.Sin((u_538 * 2.2d)))) - ((0.62d * u_538) * u_538));
double back_543 = ((((-0.52d) - (0.14d * Lib.Sin((u_538 * 3.1d)))) + ((0.2d * sc_541) * (1d - (u_538 * 0.4d)))) + (0.5d * Math.Pow(u_538, 5d)));
double z_544 = (front_542 + ((back_543 - front_542) * t_539));
double bone_545 = Lib.Max(0d, (1d - Lib.Min((Math.Abs((f_540 - Lib.Round(f_540))) * 9d), (t_539 * 9d))));
_ = J.M(p_535, N.setXYZ, ref S[2065], i_537, (u_538 * 1.95d), (((0.32d * Lib.Sin((u_538 * 2.4d))) - (((0.12d * sc_541) * t_539) * (1d - u_538))) + (bone_545 * 0.02d)), z_544);
double q_546 = (0.35d + (0.65d * bone_545));
_ = J.M(c_536, N.push, ref S[2066], ((0.16d * q_546) + (0.14d * t_539)), ((0.1d * q_546) + (0.07d * t_539)), ((0.26d * q_546) + (0.3d * t_539)));
} } }
_ = J.M(g_534, N.setAttribute, ref S[2067], "color", (Val)new Three.Float32BufferAttribute(c_536, 3d));
_ = J.M(g_534, N.computeVertexNormals, ref S[2068]);
return g_534;
}));
Gloomwing_85.Setup((Val)Gloomling_73);
Gloomwing_85.ctor = (Fn)J.F3(Gloomwing_85_ctor).o;
Gloomwing_85.Method(N.build, J.F1(Gloomwing_85_build));
Gloomwing_85.Method(N.update, J.F2(Gloomwing_85_update));
Gloomwing_85.Method(N.pose, J.F0(Gloomwing_85_pose));
Gloomwing_85.Method(N.landed, J.F0(Gloomwing_85_landed));
Gloomwing_85.Method(N.damage, J.F5(Gloomwing_85_damage));
daisGeo_88 = once_87(J.F0((_78) => { Val g_591 = (Val)new Three.RingGeometry(0.001d, 1d, 120d, 44d);
Val p_592 = J.Get(J.Get(g_591, N.attributes, ref S[2268]), N.position, ref S[2269]);
Val c_593 = J.A();
{ double i_594 = 0d;
for (; (i_594 < J.N(J.Get(p_592, N.count, ref S[2271]))); i_594++) { { double q_595 = Lib.Hypot(J.N(J.M(p_592, N.getX, ref S[2272], i_594)), J.N(J.M(p_592, N.getY, ref S[2273], i_594)));
double a_596 = Lib.Atan2(J.N(J.M(p_592, N.getY, ref S[2274], i_594)), J.N(J.M(p_592, N.getX, ref S[2275], i_594)));
double r_597 = (q_595 * 6.05d);
double y_598 = ((r_597 < 4.95d) ? 0.45d : ((r_597 < 5.15d) ? (0.45d - ((r_597 - 4.95d) * 0.9d)) : ((r_597 < 5.6d) ? 0.26d : (0.26d - ((r_597 - 5.6d) * 1.9d)))));
double seam_599 = 0d;
{ Arr t187 = (kept85 ??= J.It(J.A(1.5d, 3.05d, 3.75d, 4.95d))); for (int it187 = 0; it187 < t187.n; it187++) { Val e_604 = t187.a[it187];
{ _ = (seam_599 = Lib.Max(seam_599, (1d - (Math.Abs((r_597 - J.N(e_604))) / 0.09d))));
} } }
double n_600 = ((r_597 < 1.5d) ? 0d : ((r_597 < 3.05d) ? 9d : ((r_597 < 3.75d) ? 0d : ((r_597 < 5d) ? 18d : 24d))));
if (J.T(n_600)) { double u_605 = ((((a_596 / 6.2832d) * n_600) + 100.31d) % 1d);
double d_606 = (((Lib.Min(u_605, (1d - u_605)) / n_600) * 6.2832d) * r_597);
_ = (seam_599 = Lib.Max(seam_599, (1d - (d_606 / 0.07d))));
}
_ = (seam_599 = Lib.Max(0d, seam_599));
double w_601 = (J.T(n_600) ? Math.Floor((((a_596 / 6.2832d) * n_600) + 100.31d)) : 0d);
double tone_602 = (0.88d + (0.16d * Math.Abs(Lib.Sin(((w_601 * 12.9d) + n_600)))));
_ = (y_598 = (y_598 - (seam_599 * 0.05d)));
_ = J.M(p_592, N.setXYZ, ref S[2276], i_594, (Lib.Cos(a_596) * r_597), y_598, ((-Lib.Sin(a_596)) * r_597));
double t_603 = (tone_602 * (1d - (seam_599 * 0.5d)));
_ = J.M(c_593, N.push, ref S[2277], t_603, t_603, t_603);
} } }
_ = J.M(g_591, N.setAttribute, ref S[2278], "color", (Val)new Three.Float32BufferAttribute(c_593, 3d));
_ = J.M(g_591, N.computeVertexNormals, ref S[2279]);
return g_591;
}));
gemGeo_89 = once_87(J.F0((_79) => { double N_608 = default(double);
Val pos_609 = default(Val);
Val R_607 = J.A(J.A(0.001d, (-3.3d)), J.A(0.72d, (-1.5d)), J.A(1.42d, (-0.1d)), J.A(1.42d, 0.25d), J.A(0.95d, 1.7d), J.A(0.34d, 2.75d), J.A(0.001d, 3.1d));
N_608 = 7d;
pos_609 = J.A();
Val idx_610 = J.A();
_ = J.M(R_607, N.forEach, ref S[2280], J.F2((_80, p80_0, k_620) => { Val r_618 = J.At(p80_0, 0d);
Val y_619 = J.At(p80_0, 1d);
{ double i_621 = 0d;
for (; (i_621 < N_608); i_621++) { { double a_622 = (((i_621 + ((J.N(k_620) % 2d) * 0.5d)) / N_608) * 6.2832d);
double j_623 = (1d + (0.09d * Lib.Sin(((i_621 * 4.1d) + (J.N(k_620) * 2.3d)))));
_ = J.M(pos_609, N.push, ref S[2281], ((Lib.Cos(a_622) * J.N(r_618)) * j_623), J.Add(y_619, (Val)((0.12d * Lib.Sin(J.N(J.Add((Val)((i_621 * 2.7d)), k_620)))))), ((Lib.Sin(a_622) * J.N(r_618)) * j_623));
} } }
return default(Val);
}));
{ double k_624 = 0d;
for (; (k_624 < (J.Len(R_607) - 1d)); k_624++) { { { double i_625 = 0d;
for (; (i_625 < N_608); i_625++) { { double j_626 = ((i_625 + 1d) % N_608);
double a_627 = ((k_624 * N_608) + i_625);
double b_628 = ((k_624 * N_608) + j_626);
double c_629 = (a_627 + N_608);
double d_630 = (b_628 + N_608);
if (J.T((k_624 % 2d))) { _ = J.M(idx_610, N.push, ref S[2282], a_627, d_630, b_628, a_627, c_629, d_630);
} else { _ = J.M(idx_610, N.push, ref S[2283], a_627, c_629, b_628, b_628, c_629, d_630);
}
} } }
} } }
Val g_611 = (Val)new Three.BufferGeometry();
_ = J.M(g_611, N.setAttribute, ref S[2284], "position", (Val)new Three.Float32BufferAttribute(pos_609, 3d));
_ = J.M(g_611, N.setIndex, ref S[2285], idx_610);
Val f_612 = J.M(g_611, N.toNonIndexed, ref S[2286]);
Val P_613 = J.Get(J.Get(f_612, N.attributes, ref S[2287]), N.position, ref S[2288]);
Val A_614 = (Val)new Three.Vector3();
Val B_615 = (Val)new Three.Vector3();
Val C_616 = (Val)new Three.Vector3();
Val N1_617 = (Val)new Three.Vector3();
{ double i_631 = 0d;
for (; (i_631 < J.N(J.Get(P_613, N.count, ref S[2290]))); _ = (i_631 += 3d)) { { _ = J.M(A_614, N.fromBufferAttribute, ref S[2291], P_613, i_631);
_ = J.M(B_615, N.fromBufferAttribute, ref S[2292], P_613, (i_631 + 1d));
_ = J.M(C_616, N.fromBufferAttribute, ref S[2293], P_613, (i_631 + 2d));
_ = J.M(J.M(J.M(N1_617, N.copy, ref S[2294], B_615), N.sub, ref S[2295], A_614), N.cross, ref S[2296], J.M(J.M(v3_31, N.copy, ref S[2297], C_616), N.sub, ref S[2298], A_614));
if ((J.N(J.M(N1_617, N.dot, ref S[2303], J.M(J.M(J.M(v3_31, N.copy, ref S[2304], A_614), N.add, ref S[2305], B_615), N.add, ref S[2306], C_616))) < 0d)) { _ = J.M(P_613, N.setXYZ, ref S[2307], (i_631 + 1d), J.X(C_616, ref S[2308]), J.Y(C_616, ref S[2309]), J.Z(C_616, ref S[2310]));
_ = J.M(P_613, N.setXYZ, ref S[2311], (i_631 + 2d), J.X(B_615, ref S[2312]), J.Y(B_615, ref S[2313]), J.Z(B_615, ref S[2314]));
}
} } }
_ = J.M(f_612, N.computeVertexNormals, ref S[2315]);
return f_612;
}));
steleGeo_90 = once_87(J.F0((_81) => { Val g_632 = (Val)new Three.BoxGeometry(0.62d, 2.5d, 1.15d, 6d, 16d, 10d);
Val p_633 = J.Get(J.Get(g_632, N.attributes, ref S[2316]), N.position, ref S[2317]);
{ double i_634 = 0d;
for (; (i_634 < J.N(J.Get(p_633, N.count, ref S[2319]))); i_634++) { { double x_635 = J.N(J.M(p_633, N.getX, ref S[2320], i_634));
double y_636 = (J.N(J.M(p_633, N.getY, ref S[2321], i_634)) + 1.25d);
double z_637 = J.N(J.M(p_633, N.getZ, ref S[2322], i_634));
double t_638 = (y_636 / 2.5d);
double u_639 = (z_637 / 0.575d);
double w_640 = (1.12d - (0.22d * t_638));
double top_641 = ((2.62d - ((0.5d * u_639) * u_639)) + (0.12d * u_639));
_ = (y_636 = (Lib.Min(y_636, 1.7d) + ((Lib.Max(0d, (y_636 - 1.7d)) / 0.8d) * (top_641 - 1.7d))));
double k_642 = (Math.Pow(Lib.Max((Math.Abs(x_635) / 0.31d), 0d), 6d) * Math.Pow(Math.Abs(u_639), 6d));
_ = (x_635 = (x_635 * (w_640 * (1d - (k_642 * 0.22d)))));
_ = (z_637 = (z_637 * ((w_640 * (1d - (k_642 * 0.1d))) + (0.03d * Lib.Sin(((y_636 * 5d) + (x_635 * 3d)))))));
_ = J.M(p_633, N.setXYZ, ref S[2323], i_634, (x_635 + (0.02d * Lib.Sin(((y_636 * 4d) + (z_637 * 5d))))), y_636, z_637);
} } }
_ = J.M(g_632, N.computeVertexNormals, ref S[2324]);
return g_632;
}));
glyphGeo_91 = once_87(J.F1((_82, k_643) => { Val L_644 = J.GetK(J.A(J.M((Val)J.A0().AddAll(Lib.Array(15d)), N.map, ref S[2325], J.F2((_83, __651, i_652) => { double a_653 = ((J.N(i_652) / 14d) * Math.PI);
return J.A((Lib.Cos(a_653) * 0.2d), (1.25d + (Lib.Sin(a_653) * 0.2d)));
})), J.M((Val)J.A0().AddAll(Lib.Array(30d)), N.map, ref S[2326], J.F2((_84, __654, i_655) => { double a_656 = ((J.N(i_655) / 29d) * 11d);
double r_657 = (0.03d + ((J.N(i_655) / 29d) * 0.25d));
return J.A((Lib.Cos(a_656) * r_657), (1.45d + (Lib.Sin(a_656) * r_657)));
})), J.A(J.A(0d, 0.95d), J.A(0.02d, 1.2d), J.A(0d, 1.45d), J.A((-0.12d), 1.62d), J.A((-0.27d), 1.68d))), k_643);
Val M_645 = J.GetK(J.A(J.A(J.A((-0.3d), 1.22d), J.A(0d, 1.22d), J.A(0.3d, 1.22d)), J.A(J.A((-0.2d), 1d), J.A(0d, 0.98d), J.A(0.2d, 1d)), J.A(J.A(0d, 1.38d), J.A(0.12d, 1.56d), J.A(0.27d, 1.6d))), k_643);
Val X_646 = J.GetK(J.A(J.A(J.A(0d, 1.6d), J.A(0d, 1.68d), J.A(0d, 1.76d)), Val.Null, Val.Null), k_643);
Val o_647 = J.A();
{ Arr t188 = J.It(J.A(L_644, M_645, X_646)); for (int it188 = 0; it188 < t188.n; it188++) { Val l_658 = t188.a[it188];
{ if (J.T(l_658)) { { Arr t189 = (kept86 ??= J.It(J.A((-1d), 1d))); for (int it189 = 0; it189 < t189.n; it189++) { Val s_659 = t189.a[it189];
{ _ = J.M(o_647, N.push, ref S[2327], (Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(J.M(l_658, N.map, ref S[2328], J.F1((_85, p85_0) => { Val z_660 = J.At(p85_0, 0d);
Val y_661 = J.At(p85_0, 1d);
return (Val)new Three.Vector3((J.N(s_659) * (0.345d - (J.N(y_661) * 0.02d))), y_661, z_660); }))), 30d, 0.036d, 6d));
} } }
}
} } }
Val pos_648 = J.A();
Val idx_649 = J.A();
{ Arr t190 = J.It(o_647); for (int it190 = 0; it190 < t190.n; it190++) { Val g_662 = t190.a[it190];
{ double b_663 = (J.Len(pos_648) / 3d);
_ = J.MN(pos_648, N.push, ref S[2332], J.A0().AddAll(J.Get(J.Get(J.Get(g_662, N.attributes, ref S[2329]), N.position, ref S[2330]), N.array, ref S[2331])));
{ Arr t191 = J.It(J.Get(J.Get(g_662, N.index, ref S[2333]), N.array, ref S[2334])); for (int it191 = 0; it191 < t191.n; it191++) { Val i_664 = t191.a[it191];
{ _ = J.M(idx_649, N.push, ref S[2335], J.Add((Val)(b_663), i_664));
} } }
} } }
Val g_650 = (Val)new Three.BufferGeometry();
_ = J.M(g_650, N.setAttribute, ref S[2336], "position", (Val)new Three.Float32BufferAttribute(pos_648, 3d));
_ = J.M(g_650, N.setIndex, ref S[2337], idx_649);
return g_650;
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
public static Val Wisp_50_ctor(Val self, Val kind_161, Val pos_162, Val scene_163) { _ = J.Set(self, N.kind, ref S[1], kind_161);
_ = J.Set(self, N.color, ref S[2], J.GetK(WISP_COL_33, kind_161));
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
public static Val Wisp_50_build(Val self, Val kind_164) { Val f_167 = default(Val);
Val S_165 = wispShape_37(kind_164);
Val sk_166 = J.GetK(WISP_SKIN_39, kind_164);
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
_ = J.Set(self, N.skin, ref S[56], wispMat_38((J.NN(out Val t5, J.GetK(WISP_SKIN2_40, kind_164)) ? t5 : J.Get(self, N.color, ref S[55])), sk_166));
_ = add_168(J.Get(S_165, N.body, ref S[57]), J.Get(self, N.skin, ref S[58]), 1d);
if (J.T(J.Get(S_165, N.extra, ref S[59]))) { _ = J.Set(self, N.trim, ref S[60], wispMat_38((Val)((J.Eq(kind_164, (Val)("terra")) ? 10147914d : 13170431d)), (J.Eq(kind_164, (Val)("terra")) ? J.O(L1, 4885034d, 14221210d, 0.2d, 0.03d) : J.O(L5, 6998250d, 0.05d))));
{ Arr t6 = J.It(J.Get(S_165, N.extra, ref S[61])); for (int it6 = 0; it6 < t6.n; it6++) { Val g_177 = t6.a[it6];
{ _ = add_168(g_177, J.Get(self, N.trim, ref S[62]), 1d);
} } }
}
Val em_169 = eyeM_42();
Val gm_170 = glintM_43();
Val bm_171 = blushM_44((J.Eq(kind_164, (Val)("tide")) ? 10128127d : (J.Eq(kind_164, (Val)("terra")) ? 14195322d : 16743018d)));
_ = J.Set(self, N.eyes, ref S[63], J.A());
{ Arr t7 = (kept81 ??= J.It(J.A((-1d), 1d))); for (int it7 = 0; it7 < t7.n; it7++) { Val s_178 = t7.a[it7];
{ Val e_179 = add_168(eyeG_41, em_169, 1d);
_ = J.M(J.Get(e_179, N.position, ref S[64]), N.set, ref S[65], (J.N(s_178) * 0.145d), (-0.06d), 0.365d);
_ = J.M(J.Get(e_179, N.scale, ref S[66]), N.set, ref S[67], 0.055d, 0.082d, 0.03d);
_ = J.Set(J.Get(e_179, N.rotation, ref S[69]), N.y, ref S[70], (J.N(s_178) * 0.35d));
_ = J.M(J.Get(self, N.eyes, ref S[71]), N.push, ref S[72], e_179);
Val g_180 = add_168(eyeG_41, gm_170, 1d);
_ = J.M(J.Get(g_180, N.position, ref S[73]), N.set, ref S[74], ((J.N(s_178) * 0.145d) - 0.018d), (-0.03d), 0.393d);
_ = J.M(J.Get(g_180, N.scale, ref S[75]), N.set, ref S[76], 0.02d, 0.024d, 0.01d);
_ = J.Set(g_180, N.renderOrder, ref S[77], 22d);
Val b_181 = add_168(eyeG_41, bm_171, 0.5d);
_ = J.M(J.Get(b_181, N.position, ref S[78]), N.set, ref S[79], (J.N(s_178) * 0.245d), (-0.155d), 0.318d);
_ = J.M(J.Get(b_181, N.scale, ref S[80]), N.set, ref S[81], 0.055d, 0.032d, 0.012d);
_ = J.Set(J.Get(b_181, N.rotation, ref S[83]), N.y, ref S[84], (J.N(s_178) * 0.65d));
} } }
Val mo_172 = add_168((Val)new Three.TorusGeometry(0.045d, 0.012d, 6d, 12d, Math.PI), em_169, 1d);
_ = J.M(J.Get(mo_172, N.position, ref S[85]), N.set, ref S[86], 0d, (-0.135d), 0.392d);
_ = J.Set(J.Get(mo_172, N.rotation, ref S[88]), N.z, ref S[89], Math.PI);
return default(Val);
}
public static Val Wisp_50_pose(Val self, Val dt_182, Val size_183, Val op_184, Val at_185) { Val f_186 = J.Get(self, N.face, ref S[90]);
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
public static Val Wisp_50_fly(Val self) { _ = J.Set(self, N.pulse, ref S[139], 1d);
_ = J.Set(self, N.castT, ref S[140], CAST_T_47);
_ = J.Set(self, N.flying, ref S[141], false);
_ = J.Set(rest_48, N.t, ref S[142], 0d);
return default(Val);
}
public static Val Wisp_50_setEvolved(Val self, Val e_195) { if (J.Eq(e_195, J.Get(self, N.evo, ref S[143]))) { return default(Val);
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
public static Val Wisp_50_update(Val self, Val dt_199, Val G_200) { _ = J.Set(self, N.t, ref S[171], J.Add(J.Get(self, N.t, ref S[170]), dt_199));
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
Val tip_205 = J.M(tipV_46, N.copy, ref S[211], J.Get(F_204, N.position, ref S[212]));
if ((!J.T(J.Get(F_204, N.visible, ref S[213])) || (J.N(J.M(tip_205, N.distanceTo, ref S[216], J.Get(pl_202, N.pos, ref S[217]))) > 6d))) { _ = J.M(J.M(tip_205, N.copy, ref S[218], J.Get(pl_202, N.pos, ref S[219])), N.setY, ref S[220], (J.Yn(J.Get(pl_202, N.pos, ref S[221]), ref S[222]) + 1.6d));
}
if ((J.N(J.M(p_201, N.distanceTo, ref S[224], was_203)) > 0.02d)) { _ = J.Set(self, N.put, ref S[225], 0.3d);
} else { _ = J.Set(self, N.put, ref S[227], Lib.Max(0d, (J.N((J.T(out Val t27, J.Get(self, N.put, ref S[226])) ? t27 : (Val)(0d))) - J.N(dt_199))));
}
if ((J.Gn(self, N.pulse, ref S[229]) > 1.3d)) { _ = J.Set(self, N.showT, ref S[230], 3d);
} else { _ = J.Set(self, N.showT, ref S[232], Lib.Max(0d, (J.N((J.T(out Val t28, J.Get(self, N.showT, ref S[231])) ? t28 : (Val)(0d))) - J.N(dt_199))));
}
Val talk_206 = (J.T(out Val t29, (J.T(out Val t30, J.M(J.Get(G_200, N.ui, ref S[233]), N.dialogueActive, ref S[234])) ? t30 : (Val)(!!J.T(J.Get(G_200, N.camView, ref S[235]))))) ? t29 : (Val)(!!J.T(J.Get(G_200, N.cut, ref S[236]))));
Val want_207 = (J.T(out Val t31, (J.T(out Val t32, (J.T(out Val t33, (Val)(((J.N(J.Get(self, N.put, ref S[238])) > 0d) || (J.N(J.Get(self, N.showT, ref S[240])) > 0d)))) ? t33 : talk_206)) ? t32 : (Val)(J.Eq(J.Get(G_200, N.mode, ref S[241]), (Val)("title"))))) ? t31 : (Val)((J.N(calm_49(G_200, dt_199)) > 3.5d)));
Val n_208 = J.Get(self, N.slot, ref S[242]);
double near_209 = ((J.N(n_208) < 2d) ? 1.15d : 1.75d);
_ = J.Set(self, N.@out, ref S[245], (J.T(want_207) ? Lib.Min(1d, J.N(J.Add((J.T(out Val t35, J.Get(self, N.@out, ref S[243])) ? t35 : (Val)(0d)), (Val)((J.N(dt_199) * 1.6d))))) : Lib.Max(0d, (J.N((J.T(out Val t36, J.Get(self, N.@out, ref S[244])) ? t36 : (Val)(0d))) - (J.N(dt_199) * 4d)))));
Val see_210 = J.Get(self, N.@out, ref S[246]);
if ((J.Gn(self, N.castT, ref S[248]) > 0d)) { if (!J.T(J.Get(self, N.flying, ref S[249]))) { _ = J.Set(self, N.flying, ref S[250], true);
_ = J.M(J.Get(self, N.from, ref S[251]), N.copy, ref S[252], tip_205);
_ = J.M(J.M(J.Get(self, N.way, ref S[253]), N.copy, ref S[254], J.M(pl_202, N.facing, ref S[255])), N.setY, ref S[256], 0.05d);
}
_ = J.Set(self, N.castT, ref S[258], Lib.Max(0d, (J.Gn(self, N.castT, ref S[257]) - J.N(dt_199))));
double k_216 = (1d - (J.Gn(self, N.castT, ref S[259]) / CAST_T_47));
_ = J.M(J.M(p_201, N.copy, ref S[260], J.Get(self, N.from, ref S[261])), N.addScaledVector, ref S[262], J.Get(self, N.way, ref S[263]), (7d * (1d - ((1d - k_216) * (1d - k_216)))));
_ = (see_210 = (Val)(((1d - k_216) * (1d - (k_216 * 0.3d)))));
if ((J.Gn(self, N.castT, ref S[265]) <= 0d)) { _ = J.Set(self, N.flying, ref S[266], false);
}
} else if ((J.T(want_207) || (J.N(J.Get(self, N.@out, ref S[268])) > 0.02d))) { double cx_217 = (J.Xn(J.Get(pl_202, N.pos, ref S[269]), ref S[270]) - J.Xn((J.NN(out Val t37, J.Get(G_200, N.camPos, ref S[271])) ? t37 : J.Get(pl_202, N.pos, ref S[272])), ref S[273]));
double cz_218 = (J.Zn(J.Get(pl_202, N.pos, ref S[274]), ref S[275]) - J.Zn((J.NN(out Val t38, J.Get(G_200, N.camPos, ref S[276])) ? t38 : J.Get(pl_202, N.pos, ref S[277])), ref S[278]));
double d_219 = (J.T(out double t39, Lib.Hypot(cx_217, cz_218)) ? t39 : 1d);
double s_220 = ((J.T((J.N(n_208) % 2d)) ? (-1d) : 1d) * near_209);
_ = J.M(v3_31, N.copy, ref S[279], tip_205);
if (J.T(want_207)) { _ = J.M(v3_31, N.set, ref S[280], (J.Xn(J.Get(pl_202, N.pos, ref S[281]), ref S[282]) - ((cz_218 / d_219) * s_220)), ((J.Yn(J.Get(pl_202, N.pos, ref S[283]), ref S[284]) + ((J.N(n_208) < 2d) ? 1.25d : 0.7d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[285])) * 2.3d)) * 0.1d)), (J.Zn(J.Get(pl_202, N.pos, ref S[286]), ref S[287]) + ((cx_217 / d_219) * s_220)));
}
_ = J.M(p_201, N.lerp, ref S[288], v3_31, Lib.Min(1d, (J.N(dt_199) * (J.T(want_207) ? 5d : 14d))));
} else { _ = J.M(p_201, N.copy, ref S[289], tip_205);
}

_ = J.M(was_203, N.copy, ref S[290], p_201);
double fade_211 = (Lib.Min(1d, Lib.Max(0d, (((J.NN(out Val t40, J.Get(G_200, N.camDist, ref S[291])) ? J.N(t40) : 9d) - 3d) / 3d))) * J.N(see_210));
double fs_212 = ((0.42d * (1d + (J.Gn(self, N.pulse, ref S[292]) * 0.5d))) * (0.3d + (0.7d * J.N(see_210))));
bool back_213 = ((J.N(J.Add(J.Get(self, N.t, ref S[295]), (Val)((J.N(J.Get(self, N.slot, ref S[296])) * 2.3d)))) % 9d) < 1.8d);
double fy_214 = J.Gn(pl_202, N.yaw, ref S[297]);
if (back_213) { _ = J.M(lookV_45, N.copy, ref S[298], (J.NN(out Val t41, J.Get(G_200, N.camPos, ref S[299])) ? t41 : J.Get(pl_202, N.pos, ref S[300])));
} else { _ = J.M(lookV_45, N.set, ref S[301], (J.Xn(p_201, ref S[302]) + (Lib.Sin(fy_214) * 4d)), J.Y(p_201, ref S[303]), (J.Zn(p_201, ref S[304]) + (Lib.Cos(fy_214) * 4d)));
}
_ = J.M(self, N.pose, ref S[305], dt_199, (fs_212 * 1.12d), fade_211, lookV_45);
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
public static Val Motes_52_ctor(Val self, Val scene_221) { _ = J.Set(self, N.pos, ref S[358], J.M(Lib.New_Float32Array((MOTE_CAP_51 * 3d)), N.fill, ref S[357], (-9999d)));
_ = J.Set(self, N.@base, ref S[359], J.A());
_ = J.Set(self, N.alive, ref S[360], Lib.New_Uint8Array(MOTE_CAP_51));
_ = J.Set(self, N.count, ref S[361], 0d);
_ = J.Set(self, N.vy, ref S[362], Lib.New_Float32Array(MOTE_CAP_51));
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
public static Val Motes_52_add(Val self, Val p_223, Val p10_1) { Val fixed_224 = J.Def(p10_1) ? p10_1 : (Val)(true);
Val i_225 = J.Get(self, N.count, ref S[382]);
if ((J.N(i_225) >= MOTE_CAP_51)) { _ = (i_225 = J.Add(J.Get(self, N.fixedCount, ref S[383]), (Val)(Math.Floor((Lib.Random() * (MOTE_CAP_51 - J.N(J.Get(self, N.fixedCount, ref S[384]))))))));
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
public static Val Motes_52_update(Val self, Val dt_226, Val G_227) { Val pl_228 = J.Get(J.Get(G_227, N.player, ref S[405]), N.pos, ref S[406]);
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
public static Val Motes_52_kill(Val self, Val i_240) { _ = J.SetK(J.Get(self, N.alive, ref S[474]), i_240, 0d);
_ = J.SetK(J.Get(self, N.pos, ref S[476]), ((J.N(i_240) * 3d) + 1d), (-9999d));
return default(Val);
}
public static Val Brazier_53_ctor(Val self, Val id_241, Val pos_242, Val scene_243) { Val g_244 = default(Val);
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
_ = J.Set(self, N.beacon, ref S[511], beacon_35(12568806d));
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[514]), N.position, ref S[515]), N.y, ref S[516], 3d);
_ = J.M(g_244, N.add, ref S[517], J.Get(self, N.beacon, ref S[518]));
_ = J.M(scene_243, N.add, ref S[519], g_244);
_ = J.Set(self, N.obj, ref S[520], g_244);
_ = J.Set(self, N.top, ref S[524], J.M(J.M(pos_242, N.clone, ref S[521]), N.setY, ref S[522], (J.Yn(pos_242, ref S[523]) + 2.6d)));
_ = J.M(M_world.colliders_155, N.push, ref S[525], J.O(L12, J.X(pos_242, ref S[526]), J.Z(pos_242, ref S[527]), 1d, (J.Yn(pos_242, ref S[528]) + 2.4d)));
return default(Val);
}
public static Val Brazier_53_light(Val self, Val G_252, Val p15_1) { Val quiet_253 = J.Def(p15_1) ? p15_1 : (Val)(false);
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
public static Val Brazier_53_kindle(Val self, Val G_254, Val q_255) { _ = J.M(self, N.light, ref S[547], G_254, q_255);
return default(Val);
}
public static Val Brazier_53_snuff(Val self) { if (!J.T(J.Get(self, N.lit, ref S[548]))) { return default(Val);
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
public static Val Brazier_53_update(Val self, Val dt_256, Val G_257) { if (!J.T(J.Get(self, N.lit, ref S[571]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[573], J.Add(J.Get(self, N.t, ref S[572]), dt_256));
_ = J.Set(self, N.grow, ref S[575], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[574]), (Val)((J.N(dt_256) * 0.45d))))));
double f_258 = ((1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[576])) * 13d)) * 0.12d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[577])) * 7.3d)) * 0.1d));
_ = J.M(J.Get(J.Get(self, N.flame, ref S[578]), N.scale, ref S[579]), N.set, ref S[580], (2.6d * f_258), (3.6d * f_258), 1d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[581]), N.scale, ref S[582]), N.setScalar, ref S[583], (11d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[584])) * 3d)) * 0.8d)));
if ((Lib.Random() < (J.N(dt_256) * 26d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[585], (J.Xn(J.Get(self, N.top, ref S[586]), ref S[587]) + ((Lib.Random() - 0.5d) * 0.9d)), J.Y(J.Get(self, N.top, ref S[588]), ref S[589]), (J.Zn(J.Get(self, N.top, ref S[590]), ref S[591]) + ((Lib.Random() - 0.5d) * 0.9d))), J.O(L7, ((Lib.Random() - 0.5d) * 0.5d), (2.2d + (Lib.Random() * 2d)), ((Lib.Random() - 0.5d) * 0.5d)), J.O(L14, ((Lib.Random() < 0.5d) ? 16753212d : 16769162d), 0.9d, 0.45d, 0.6d));
}
return default(Val);
}
public static Val Brazier_53_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[592])) ? (17d * (1d - Lib.Pow((1d - J.N(J.Get(self, N.grow, ref S[593]))), 3d))) : 0d));
}
public static Val Vent_54_ctor(Val self, Val pos_259, Val height_260, Val scene_261, Val p20_3, Val p20_4) { Val always_262 = J.Def(p20_3) ? p20_3 : (Val)(true);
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
public static Val Vent_54_update(Val self, Val dt_266, Val G_267) { if (!J.T(J.Get(self, N.always, ref S[616]))) { _ = J.Set(self, N.timer, ref S[618], Lib.Max(0d, (J.Gn(self, N.timer, ref S[617]) - J.N(dt_266))));
_ = J.Set(self, N.on, ref S[621], (J.Gn(self, N.timer, ref S[620]) > 0d));
}
Val p_268 = J.Get(self, N.pos, ref S[622]);
Val pl_269 = J.Get(G_267, N.player, ref S[623]);
bool near_270 = (Lib.Hypot((J.Xn(J.Get(pl_269, N.pos, ref S[630]), ref S[631]) - J.Xn(p_268, ref S[632])), (J.Zn(J.Get(pl_269, N.pos, ref S[633]), ref S[634]) - J.Zn(p_268, ref S[635]))) < 70d);
if (!J.T(J.Get(self, N.on, ref S[636]))) { if ((near_270 && (Lib.Random() < (J.N(dt_266) * 3d)))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[637], (J.Xn(p_268, ref S[638]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_268, ref S[639]) + 0.3d), (J.Zn(p_268, ref S[640]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L7, 0d, 0.8d, 0d), J.O(L8, 10134712d, 0.8d, 0.2d));
}
return default(Val);
}
if (near_270) { { double k_271 = 0d;
for (; (k_271 < 2d); k_271++) { { double a_272 = (Lib.Random() * 6.283d);
double r_273 = (Lib.Random() * 2.2d);
_ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[641], (J.Xn(p_268, ref S[642]) + (Lib.Cos(a_272) * r_273)), (J.Yn(p_268, ref S[643]) + (Lib.Random() * J.N(J.Get(self, N.h, ref S[644])))), (J.Zn(p_268, ref S[645]) + (Lib.Sin(a_272) * r_273))), J.O(L7, ((-Lib.Sin(a_272)) * 1.5d), (9d + (Lib.Random() * 5d)), (Lib.Cos(a_272) * 1.5d)), J.O(L14, (J.T(J.Get(self, N.hot, ref S[646])) ? ((Lib.Random() < 0.5d) ? 16751178d : 16765066d) : 14678783d), 0.7d, 0.32d, 0.3d));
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
public static Val Lantern_55_ctor(Val self, Val id_274, Val pos_275, Val scene_276) { _ = J.Set(self, N.id, ref S[682], id_274);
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
public static Val Lantern_55_light(Val self, Val G_281, Val p23_1) { Val quiet_282 = J.Def(p23_1) ? p23_1 : (Val)(false);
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
public static Val Lantern_55_kindle(Val self, Val G_284, Val q_285) { _ = J.M(self, N.light, ref S[739], G_284, q_285);
return default(Val);
}
public static Val Lantern_55_snuff(Val self) { _ = J.Set(self, N.lit, ref S[740], false);
_ = J.Set(self, N.grow, ref S[741], 0d);
_ = J.M(J.Get(J.Get(J.Get(self, N.glass, ref S[742]), N.material, ref S[743]), N.color, ref S[744]), N.set, ref S[745], 1907494d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[746]), N.scale, ref S[747]), N.setScalar, ref S[748], 0.01d);
return default(Val);
}
public static Val Lantern_55_update(Val self, Val dt_286) { if ((J.T(J.Get(self, N.eternal, ref S[749])) && !J.T(J.Get(self, N.lit, ref S[750])))) { _ = J.M(self, N.light, ref S[751], Val.Null, true);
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
public static Val Lantern_55_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[774])) ? ((10.5d * J.N(J.Get(self, N.grow, ref S[775]))) * ((J.Gn(self, N.life, ref S[777]) < 4d) ? (0.5d + (J.Gn(self, N.life, ref S[778]) / 8d)) : 1d)) : 0d));
}
public static Val Sparkling_58_ctor(Val self, Val id_294, Val isle_295, Val pos_296, Val scene_297) { _ = J.Set(self, N.id, ref S[779], id_294);
_ = J.Set(self, N.isle, ref S[780], isle_295);
_ = J.Set(self, N.pos, ref S[782], J.M(pos_296, N.clone, ref S[781]));
_ = J.Set(self, N.taken, ref S[783], false);
_ = J.Set(self, N.t, ref S[784], (Lib.Random() * 9d));
_ = J.Set(self, N.tw, ref S[785], (Lib.Random() * 2d));
_ = J.Set(self, N.obj, ref S[786], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.obj, ref S[787]), N.position, ref S[788]), N.copy, ref S[789], pos_296);
_ = J.M(J.Get(self, N.obj, ref S[790]), N.add, ref S[791], M_fx.glowSprite_24((Val)(16759008d), 2.2d, 0.8d));
Val face_298 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L15, (J.T(out Val t81, sparkTex_57) ? t81 : (sparkTex_57 = sparkTexture_56())), true, false, false)));
_ = J.M(J.Get(face_298, N.scale, ref S[792]), N.setScalar, ref S[793], 0.5d);
_ = J.Set(face_298, N.renderOrder, ref S[794], 21d);
_ = J.M(J.Get(self, N.obj, ref S[795]), N.add, ref S[796], face_298);
_ = J.M(scene_297, N.add, ref S[797], J.Get(self, N.obj, ref S[798]));
return default(Val);
}
public static Val Sparkling_58_take(Val self) { _ = J.Set(self, N.taken, ref S[799], true);
_ = J.Set(J.Get(self, N.obj, ref S[801]), N.visible, ref S[802], false);
return default(Val);
}
public static Val Sparkling_58_update(Val self, Val dt_299, Val G_300) { if (J.T(J.Get(self, N.taken, ref S[803]))) { return default(Val);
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
public static Val Spring_59_ctor(Val self, Val id_304, Val pos_305, Val scene_306) { _ = J.Set(self, N.id, ref S[830], id_304);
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
_ = J.Set(self, N.beacon, ref S[868], beacon_35(12568806d));
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[871]), N.position, ref S[872]), N.y, ref S[873], 2d);
_ = J.M(g_307, N.add, ref S[874], J.Get(self, N.beacon, ref S[875]));
_ = J.M(scene_306, N.add, ref S[876], g_307);
_ = J.Set(self, N.obj, ref S[877], g_307);
_ = J.Set(self, N.top, ref S[881], J.M(J.M(pos_305, N.clone, ref S[878]), N.setY, ref S[879], (J.Yn(pos_305, ref S[880]) + 1.2d)));
_ = J.M(M_world.colliders_155, N.push, ref S[882], J.O(L12, J.X(pos_305, ref S[883]), J.Z(pos_305, ref S[884]), 1.7d, (J.Yn(pos_305, ref S[885]) + 0.9d)));
return default(Val);
}
public static Val Spring_59_wake(Val self, Val G_311, Val p32_1) { Val quiet_312 = J.Def(p32_1) ? p32_1 : (Val)(false);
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
public static Val Spring_59_kindle(Val self, Val G_314, Val q_315) { return J.M(self, N.wake, ref S[925], G_314, q_315);
}
public static Val Spring_59_snuff(Val self) { if (!J.T(J.Get(self, N.lit, ref S[926]))) { return default(Val);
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
public static Val Spring_59_update(Val self, Val dt_316, Val G_317) { if (!J.T(J.Get(self, N.lit, ref S[946]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[948], J.Add(J.Get(self, N.t, ref S[947]), dt_316));
_ = J.Set(self, N.grow, ref S[950], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[949]), (Val)((J.N(dt_316) * 0.45d))))));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[951]), N.scale, ref S[952]), N.setScalar, ref S[953], (9d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[954])) * 3d)) * 0.8d)));
{ double k_318 = 0d;
for (; (k_318 < 2d); k_318++) { { if ((Lib.Random() < (J.N(dt_316) * 40d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[955], J.X(J.Get(self, N.top, ref S[956]), ref S[957]), (J.Yn(J.Get(self, N.top, ref S[958]), ref S[959]) + 0.4d), J.Z(J.Get(self, N.top, ref S[960]), ref S[961])), J.O(L7, ((Lib.Random() - 0.5d) * 2.6d), (6d + (Lib.Random() * 2.5d)), ((Lib.Random() - 0.5d) * 2.6d)), J.O(L17, ((Lib.Random() < 0.5d) ? 9425151d : 15268095d), 0.95d, 0.4d, 0.3d, 15d));
}
} } }
return default(Val);
}
public static Val Spring_59_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[962])) ? (17d * (1d - Lib.Pow((1d - J.N(J.Get(self, N.grow, ref S[963]))), 3d))) : 0d));
}
public static Val SeedPod_60_ctor(Val self, Val pos_319, Val height_320, Val scene_321, Val p38_3) { Val bounce_322 = J.Def(p38_3) ? p38_3 : (Val)(17d);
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
public static Val SeedPod_60_grow(Val self, Val G_323) { if (J.T(J.Get(self, N.grown, ref S[997]))) { return (Val)(false);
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
public static Val SeedPod_60_update(Val self, Val dt_327, Val G_328) { if (!J.T(J.Get(self, N.grown, ref S[1054]))) { _ = J.Set(self, N.t, ref S[1056], J.Add(J.Get(self, N.t, ref S[1055]), dt_327));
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
public static Val Bramble_61_ctor(Val self, Val pos_332, Val scene_333, Val rand_334, Val p41_3) { Val group_335 = J.Def(p41_3) ? p41_3 : (Val)(0d);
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
public static Val Bramble_61_ignite(Val self) { if (J.Eq(J.Get(self, N.state, ref S[1120]), (Val)(0d))) { _ = J.Set(self, N.state, ref S[1121], 1d);
_ = J.Set(self, N.t, ref S[1122], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
}
return default(Val);
}
public static Val Bramble_61_douse(Val self) { if ((J.Eq(J.Get(self, N.state, ref S[1123]), (Val)(1d)) && (J.N(J.Get(self, N.t, ref S[1125])) < 1.2d))) { _ = J.Set(self, N.state, ref S[1126], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1127]), N.scale, ref S[1128]), N.setScalar, ref S[1129], 1d);
return (Val)(true);
}
return (Val)(false);
}
public static Val Bramble_61_update(Val self, Val dt_343, Val G_344) { if (!J.Eq(J.Get(self, N.state, ref S[1130]), (Val)(1d))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[1132], J.Add(J.Get(self, N.t, ref S[1131]), dt_343));
{ double k_346 = 0d;
for (; (k_346 < 3d); k_346++) { { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1133], (J.Xn(J.Get(self, N.pos, ref S[1134]), ref S[1135]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(self, N.pos, ref S[1136]), ref S[1137]) + (Lib.Random() * 2.5d)), (J.Zn(J.Get(self, N.pos, ref S[1138]), ref S[1139]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L7, 0d, (3d + (Lib.Random() * 3d)), 0d), J.O(L14, ((Lib.Random() < 0.6d) ? 16742954d : 16765024d), 0.8d, 0.6d, 0.5d));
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
public static Val Gloomling_73_ctor(Val self, Val pos_385, Val scene_386, Val p45_2) { Val isle_387 = J.Def(p45_2) ? p45_2 : (Val)("main");
_ = J.Set(self, N.isle, ref S[1201], isle_387);
_ = J.Set(self, N.soak, ref S[1202], 0d);
_ = J.Set(self, N.stun, ref S[1203], 0d);
_ = J.Set(self, N.frozen, ref S[1204], 0d);
_ = J.Set(self, N.speed, ref S[1205], 4.6d);
_ = J.Set(self, N.home, ref S[1207], J.M(pos_385, N.clone, ref S[1206]));
_ = J.Set(self, N.pos, ref S[1209], J.M(pos_385, N.clone, ref S[1208]));
_ = J.Set(self, N.vel, ref S[1210], (Val)new Three.Vector3());
_ = J.Set(self, N.hp, ref S[1211], 2d);
_ = J.Set(self, N.dead, ref S[1212], false);
_ = J.Set(self, N.t, ref S[1213], (Lib.Random() * 9d));
_ = J.Set(self, N.air, ref S[1214], false);
_ = J.Set(self, N.hitT, ref S[1215], 0d);
_ = J.Set(self, N.wander, ref S[1216], (Lib.Random() * 6.28d));
_ = J.Set(self, N.fighter, ref S[1217], ((J.Eq(isle_387, (Val)("main")) || J.Eq(isle_387, (Val)("wick"))) && J.Eq(J.GetK(self, "constructor"), (Val)Gloomling_73)));
_ = J.Set(self, N.mode, ref S[1218], "roam");
_ = J.Set(self, N.mt, ref S[1219], 0d);
_ = J.Set(self, N.atkCd, ref S[1220], 0d);
_ = J.Set(self, N.open, ref S[1221], 0d);
_ = J.Set(self, N.side, ref S[1222], ((Lib.Random() < 0.5d) ? (-1d) : 1d));
_ = J.Set(self, N.lunge, ref S[1223], (Val)new Three.Vector3());
Val g_388 = (Val)new Three.Group();
_ = J.Set(self, N.obj, ref S[1224], g_388);
_ = J.M(self, N.build, ref S[1225], g_388);
_ = J.Set(self, N.ice, ref S[1226], (Val)new Three.Mesh(iceGeo_70, iceMat_72()));
_ = J.Set(J.Get(J.Get(self, N.ice, ref S[1229]), N.position, ref S[1230]), N.y, ref S[1231], 0.8d);
_ = J.Set(J.Get(self, N.ice, ref S[1233]), N.visible, ref S[1234], false);
_ = J.M(g_388, N.add, ref S[1235], J.Get(self, N.ice, ref S[1236]));
_ = J.Set(J.Get(g_388, N.userData, ref S[1238]), N.level, ref S[1239], M_world.LEVEL_OF_133(isle_387));
_ = J.M(scene_386, N.add, ref S[1240], g_388);
_ = M_levels.placeNew_13(g_388);
return default(Val);
}
public static Val Gloomling_73_build(Val self, Val g_389) { _ = J.Set(self, N.body, ref S[1241], (Val)new Three.Mesh(gloomGeo_65, gloomMat_62(default(Val))));
_ = J.Set(J.Get(self, N.body, ref S[1243]), N.castShadow, ref S[1244], true);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[1247]), N.position, ref S[1248]), N.y, ref S[1249], 0.75d);
_ = J.M(g_389, N.add, ref S[1250], J.Get(self, N.body, ref S[1251]));
Val em_390 = J.Set(self, N.eyeM, ref S[1252], (Val)new Three.MeshBasicMaterial(J.O(L11, 15788287d)));
{ Arr t111 = (kept82 ??= J.It(J.A((-1d), 1d))); for (int it111 = 0; it111 < t111.n; it111++) { Val s_392 = t111.a[it111];
{ Val e_393 = (Val)new Three.Mesh(((J.N(s_392) < 0d) ? sulkL_67 : sulkR_68), em_390);
_ = J.M(J.Get(e_393, N.position, ref S[1253]), N.set, ref S[1254], (J.N(s_392) * 0.29d), 0.9d, 0.7d);
_ = J.Set(J.Get(e_393, N.rotation, ref S[1256]), N.y, ref S[1257], (J.N(s_392) * 0.38d));
_ = J.M(g_389, N.add, ref S[1258], e_393);
Val f_394 = (Val)new Three.Mesh(footGeo_69, J.Get(J.Get(self, N.body, ref S[1259]), N.material, ref S[1260]));
_ = J.M(J.Get(f_394, N.position, ref S[1261]), N.set, ref S[1262], (J.N(s_392) * 0.34d), 0.1d, 0.22d);
_ = J.M(g_389, N.add, ref S[1263], f_394);
} } }
Val aura_391 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L20, J.Get(M_fx.GLOW_15, N.tex, ref S[1264]), 0d, true, 0.55d, false)));
_ = J.M(J.Get(aura_391, N.scale, ref S[1265]), N.setScalar, ref S[1266], 4.2d);
_ = J.Set(J.Get(aura_391, N.position, ref S[1268]), N.y, ref S[1269], 0.7d);
_ = J.M(g_389, N.add, ref S[1270], aura_391);
return default(Val);
}
public static Val Gloomling_73_blocks(Val self) { return (Val)(false);
}
public static Val Gloomling_73_damage(Val self, Val n_395, Val from_396, Val G_397, Val p48_3, Val p48_4) { Val knock_398 = J.Def(p48_3) ? p48_3 : (Val)(9d);
Val heavy_399 = J.Def(p48_4) ? p48_4 : (Val)(false);
if (J.T(J.Get(self, N.dead, ref S[1271]))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.frozen, ref S[1273])) > 0d)) { _ = J.M(self, N.shatter, ref S[1274], G_397);
return (Val)(true);
}
if (J.T(J.M(self, N.blocks, ref S[1275], heavy_399))) { _ = J.Set(self, N.hitT, ref S[1276], 0.12d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1277], J.X(J.Get(self, N.pos, ref S[1278]), ref S[1279]), (J.Yn(J.Get(self, N.pos, ref S[1280]), ref S[1281]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[1282]), ref S[1283])), J.O(L10, 8d, 14673663d, 5d, 0.3d, 0.3d));
_ = J.M(G_397, N.hintOnce, ref S[1284], "shell", "Its shell turns your spells away. Throw it into the air to flip it: stone, wind or steam.", 9d);
return (Val)(false);
}
if ((J.Gn(self, N.soak, ref S[1286]) > 0d)) { _ = (n_395 = J.Add(n_395, (Val)(1d)));
}
Val caught_400 = (J.T(out Val t114, J.Get(self, N.fighter, ref S[1287])) ? (Val)((J.N(J.Get(self, N.open, ref S[1289])) > 0d)) : t114);
if (J.T(caught_400)) { _ = (n_395 = J.Add(n_395, (Val)(1d)));
_ = J.Set(self, N.reward, ref S[1290], 5d);
}
if (J.T(J.Get(self, N.fighter, ref S[1291]))) { _ = J.M(G_397, N.hitStop, ref S[1292], (((J.Gn(self, N.hp, ref S[1294]) - J.N(n_395)) <= 0d) ? 0.09d : 0.05d));
_ = J.M(G_397, N.shake, ref S[1295], (J.T(caught_400) ? 0.22d : 0.1d));
if (!J.Eq(J.Get(self, N.mode, ref S[1296]), (Val)("down"))) { _ = J.Set(self, N.mode, ref S[1297], "stalk");
_ = J.Set(self, N.atkCd, ref S[1299], Lib.Max(J.Gn(self, N.atkCd, ref S[1298]), 0.7d));
}
_ = J.M(self, N.letGo, ref S[1300], G_397);
}
_ = J.Set(self, N.hp, ref S[1302], (J.Gn(self, N.hp, ref S[1301]) - J.N(n_395)));
_ = J.Set(self, N.hitT, ref S[1303], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
double dx_401 = (J.Xn(J.Get(self, N.pos, ref S[1304]), ref S[1305]) - J.Xn(from_396, ref S[1306]));
double dz_402 = (J.Zn(J.Get(self, N.pos, ref S[1307]), ref S[1308]) - J.Zn(from_396, ref S[1309]));
double d_403 = (J.T(out double t115, Lib.Hypot(dx_401, dz_402)) ? t115 : 1d);
_ = J.M(J.Get(self, N.vel, ref S[1310]), N.set, ref S[1311], ((dx_401 / d_403) * J.N(knock_398)), 6d, ((dz_402 / d_403) * J.N(knock_398)));
_ = J.Set(self, N.air, ref S[1312], true);
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1313], J.X(J.Get(self, N.pos, ref S[1314]), ref S[1315]), (J.Yn(J.Get(self, N.pos, ref S[1316]), ref S[1317]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1318]), ref S[1319])), J.O(L10, 10d, 12165887d, 4d, 0.4d, 0.4d));
if ((J.Gn(self, N.hp, ref S[1321]) <= 0d)) { _ = J.M(self, N.die, ref S[1322], G_397, true);
}
return (Val)(true);
}
public static Val Gloomling_73_freeze(Val self, Val G_404) { if (J.T(J.Get(self, N.dead, ref S[1323]))) { return default(Val);
}
_ = J.Set(self, N.frozen, ref S[1324], 6d);
_ = J.Set(self, N.stun, ref S[1325], 6d);
_ = J.Set(self, N.soak, ref S[1326], 0d);
_ = J.Set(J.Get(self, N.ice, ref S[1328]), N.visible, ref S[1329], true);
_ = J.Set(self, N.air, ref S[1330], true);
_ = J.M(J.Get(self, N.vel, ref S[1331]), N.set, ref S[1332], 0d, 0d, 0d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1333], J.X(J.Get(self, N.pos, ref S[1334]), ref S[1335]), (J.Yn(J.Get(self, N.pos, ref S[1336]), ref S[1337]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1338]), ref S[1339])), J.O(L10, 20d, 14677759d, 4d, 0.6d, 0.4d));
_ = J.M(G_404, N.hintOnce, ref S[1340], "frozen", "Wind froze the soaked gloomling. One more hit of anything will shatter it.", 7d);
return default(Val);
}
public static Val Gloomling_73_shatter(Val self, Val G_405) { _ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1341], J.X(J.Get(self, N.pos, ref S[1342]), ref S[1343]), (J.Yn(J.Get(self, N.pos, ref S[1344]), ref S[1345]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1346]), ref S[1347])), J.O(L10, 40d, 14677759d, 9d, 0.8d, 0.5d));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.Set(self, N.frozen, ref S[1348], 0d);
_ = J.M(self, N.die, ref S[1349], G_405, true);
return default(Val);
}
public static Val Gloomling_73_die(Val self, Val G_406, Val drop_407) { if (J.T(J.Get(self, N.dead, ref S[1350]))) { return default(Val);
}
_ = J.Set(self, N.dead, ref S[1351], true);
_ = J.Set(J.Get(self, N.obj, ref S[1353]), N.visible, ref S[1354], false);
_ = J.M(self, N.letGo, ref S[1355], G_406);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(v3_31, N.set, ref S[1356], J.X(J.Get(self, N.pos, ref S[1357]), ref S[1358]), (J.Yn(J.Get(self, N.pos, ref S[1359]), ref S[1360]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1361]), ref S[1362]));
_ = M_fx.burst_22(v3_31, J.O(L10, 26d, 6967216d, 6d, 0.7d, 0.6d));
_ = M_fx.burst_22(v3_31, J.O(L13, 12d, 16773288d, 3d, 0.9d, 0.35d, 2d));
double n_408 = (J.NN(out Val t118, J.Get(self, N.reward, ref S[1363])) ? J.N(t118) : 3d);
if (J.T(drop_407)) { { double i_409 = 0d;
for (; (i_409 < n_408); i_409++) { { _ = J.M(J.Get(G_406, N.motes, ref S[1364]), N.add, ref S[1365], J.M(v3b_32, N.set, ref S[1366], (J.Xn(J.Get(self, N.pos, ref S[1367]), ref S[1368]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(self, N.pos, ref S[1369]), ref S[1370]) + 1.2d), (J.Zn(J.Get(self, N.pos, ref S[1371]), ref S[1372]) + ((Lib.Random() - 0.5d) * 1.6d))), false);
} } }
} else { _ = J.M(G_406, N.addMotes, ref S[1373], n_408);
}
return default(Val);
}
public static Val Gloomling_73_timers(Val self, Val dt_410) { _ = J.Set(self, N.t, ref S[1375], J.Add(J.Get(self, N.t, ref S[1374]), dt_410));
_ = J.Set(self, N.hitT, ref S[1377], (J.Gn(self, N.hitT, ref S[1376]) - J.N(dt_410)));
_ = J.Set(self, N.soak, ref S[1379], Lib.Max(0d, (J.Gn(self, N.soak, ref S[1378]) - J.N(dt_410))));
_ = J.Set(self, N.stun, ref S[1381], Lib.Max(0d, (J.Gn(self, N.stun, ref S[1380]) - J.N(dt_410))));
if (((J.N(J.Get(self, N.frozen, ref S[1383])) > 0d) && (J.Set(self, N.frozen, ref S[1387], (J.N(J.Get(self, N.frozen, ref S[1386])) - J.N(dt_410))) <= 0d))) { _ = J.Set(J.Get(self, N.ice, ref S[1389]), N.visible, ref S[1390], false);
}
return default(Val);
}
public static Val Gloomling_73_fall(Val self, Val dt_411, Val G_412) { Val p_413 = J.Get(self, N.pos, ref S[1391]);
double gy_414 = M_world.groundAt_145(J.Xn(p_413, ref S[1392]), J.Zn(p_413, ref S[1393]), (J.Yn(p_413, ref S[1394]) + 1.5d));
if (J.T(J.Get(self, N.air, ref S[1395]))) { _ = J.Set(J.Tmp(out Val t120, J.Get(self, N.vel, ref S[1396])), N.y, ref S[1398], (J.Yn(t120, ref S[1397]) - (30d * J.N(dt_411))));
_ = J.M(p_413, N.addScaledVector, ref S[1399], J.Get(self, N.vel, ref S[1400]), dt_411);
if (((J.Yn(p_413, ref S[1402]) <= gy_414) && (J.Yn(J.Get(self, N.vel, ref S[1405]), ref S[1406]) < 0d))) { _ = J.Set(p_413, N.y, ref S[1407], gy_414);
_ = J.Set(self, N.air, ref S[1408], false);
_ = J.M(self, N.landed, ref S[1409]);
_ = J.M(J.Get(self, N.vel, ref S[1410]), N.set, ref S[1411], 0d, 0d, 0d);
}
if ((J.Yn(p_413, ref S[1413]) < (-25d))) { _ = J.M(self, N.die, ref S[1414], G_412, false);
}
return (Val)(true);
}
if ((gy_414 == (-double.PositiveInfinity))) { _ = J.Set(self, N.air, ref S[1415], true);
return (Val)(true);
}
return (Val)(false);
}
public static Val Gloomling_73_landed(Val self) { return default(Val);
}
public static Val Gloomling_73_letGo(Val self, Val G_415) { if (J.Eq(J.Get(G_415, N.gloomTurn, ref S[1416]), self)) { _ = J.Set(G_415, N.gloomTurn, ref S[1417], Val.Null);
_ = J.Set(G_415, N.gloomRest, ref S[1418], 0.9d);
}
return default(Val);
}
public static Val Gloomling_73_notice(Val self, Val G_416) { _ = J.Set(self, N.mode, ref S[1419], "stalk");
_ = J.Set(self, N.atkCd, ref S[1420], (0.5d + (Lib.Random() * 0.6d)));
_ = J.Set(self, N.hopT, ref S[1421], 0.35d);
_ = M_audio.sfx_20((Val)("growl"), 0.5d);
{ Arr t121 = J.It(J.Get(G_416, N.gloomlings, ref S[1422])); for (int it121 = 0; it121 < t121.n; it121++) { Val g_417 = t121.a[it121];
{ if (((((!J.Eq(g_417, self) && J.T(J.Get(g_417, N.fighter, ref S[1423]))) && !J.T(J.Get(g_417, N.dead, ref S[1424]))) && J.Eq(J.Get(g_417, N.mode, ref S[1425]), (Val)("roam"))) && (Lib.Hypot((J.Xn(J.Get(g_417, N.pos, ref S[1434]), ref S[1435]) - J.Xn(J.Get(self, N.pos, ref S[1436]), ref S[1437])), (J.Zn(J.Get(g_417, N.pos, ref S[1438]), ref S[1439]) - J.Zn(J.Get(self, N.pos, ref S[1440]), ref S[1441]))) < 13d))) { _ = J.Set(g_417, N.mode, ref S[1442], "stalk");
_ = J.Set(g_417, N.atkCd, ref S[1443], (1d + Lib.Random()));
_ = J.Set(g_417, N.hopT, ref S[1444], 0.35d);
}
} } }
return default(Val);
}
public static Val Gloomling_73_tumble(Val self, Val G_418, Val perfect_419) { _ = J.M(self, N.letGo, ref S[1445], G_418);
_ = J.Set(self, N.mode, ref S[1446], "down");
_ = J.Set(self, N.open, ref S[1447], (J.T(perfect_419) ? 2.6d : 2d));
_ = J.M(J.Get(self, N.lunge, ref S[1448]), N.multiplyScalar, ref S[1449], 0.35d);
_ = M_audio.sfx_20((Val)((J.T(perfect_419) ? "slip" : "thud")), default(Val));
_ = J.M(G_418, N.shake, ref S[1450], 0.15d);
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1451], J.X(J.Get(self, N.pos, ref S[1452]), ref S[1453]), (J.Yn(J.Get(self, N.pos, ref S[1454]), ref S[1455]) + 0.6d), J.Z(J.Get(self, N.pos, ref S[1456]), ref S[1457])), J.O(L21, 16d, 16767370d, 5d, 0.45d, 0.35d, true));
if (J.T(perfect_419)) { _ = J.M(G_418, N.slowMo, ref S[1458], 0.3d);
if (J.NN(out Val t122, J.Get(G_418, N.onNearDodge, ref S[1459]))) { _ = J.CS(t122, G_418); }
}
return default(Val);
}
public static Val Gloomling_73_step(Val self, Val dx_420, Val dz_421, Val dt_422, Val G_423, Val sp_424) { Val p_425 = J.Get(self, N.pos, ref S[1460]);
double nx_426 = (J.Xn(p_425, ref S[1461]) + ((J.N(dx_420) * J.N(sp_424)) * J.N(dt_422)));
double nz_427 = (J.Zn(p_425, ref S[1462]) + ((J.N(dz_421) * J.N(sp_424)) * J.N(dt_422)));
if ((((M_world.groundAt_145(nx_426, nz_427, (J.Yn(p_425, ref S[1464]) + 1.5d)) > (-100000000d)) && (J.T(J.Get(self, N.fearless, ref S[1465])) || !J.T(J.M(G_423, N.inLight, ref S[1466], nx_426, nz_427, 0d)))) && !(J.T(J.Get(self, N.avoid, ref S[1467])) && J.T(J.M(self, N.avoid, ref S[1468], nx_426, nz_427))))) { _ = J.Set(p_425, N.x, ref S[1469], nx_426);
_ = J.Set(p_425, N.z, ref S[1470], nz_427);
_ = J.Set(p_425, N.y, ref S[1472], M_world.groundAt_145(nx_426, nz_427, (J.Yn(p_425, ref S[1471]) + 1.5d)));
return (Val)(true);
}
return (Val)(false);
}
public static Val Gloomling_73_bonk(Val self, Val G_428) { Val p_429 = J.Get(self, N.pos, ref S[1473]);
{ Arr t123 = J.It(M_world.colliders_155); for (int it123 = 0; it123 < t123.n; it123++) { Val c_430 = t123.a[it123];
{ if ((((!J.T(J.Get(c_430, N.camOnly, ref S[1474])) && ((J.Yn(p_429, ref S[1477]) + 0.4d) < J.N(J.Get(c_430, N.top, ref S[1478])))) && ((J.Yn(p_429, ref S[1481]) + 1.4d) > J.N((J.NN(out Val t125, J.Get(c_430, N.bottom, ref S[1482])) ? t125 : (Val)((-1000000000d)))))) && ((Math.Pow((J.Xn(p_429, ref S[1489]) - J.Xn(c_430, ref S[1490])), 2d) + Math.Pow((J.Zn(p_429, ref S[1491]) - J.Zn(c_430, ref S[1492])), 2d)) < Math.Pow((J.Gn(c_430, N.r, ref S[1493]) + (J.T(out double t127, J.Gn(self, N.girth, ref S[1494])) ? t127 : 0.55d)), 2d)))) { return (Val)(true);
}
} } }
{ Arr t128 = J.It(J.Get(G_428, N.platforms, ref S[1495])); for (int it128 = 0; it128 < t128.n; it128++) { Val c_431 = t128.a[it128];
{ if ((((!J.Eq(J.Get(c_431, N.@base, ref S[1496]), default(Val)) && ((J.Yn(p_429, ref S[1499]) + 0.4d) < J.N(J.Get(c_431, N.top, ref S[1500])))) && ((J.Yn(p_429, ref S[1503]) + 1d) > J.N(J.Get(c_431, N.@base, ref S[1504])))) && ((Math.Pow((J.Xn(p_429, ref S[1511]) - J.Xn(c_431, ref S[1512])), 2d) + Math.Pow((J.Zn(p_429, ref S[1513]) - J.Zn(c_431, ref S[1514])), 2d)) < Math.Pow((J.Gn(c_431, N.r, ref S[1515]) + (J.T(out double t130, J.Gn(self, N.girth, ref S[1516])) ? t130 : 0.55d)), 2d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Gloomling_73_fight(Val self, Val dt_432, Val G_433) { if (((((J.T(J.Get(self, N.errand, ref S[1517])) && (J.Gn(self, N.stun, ref S[1519]) <= 0d)) && !J.Eq(J.Get(self, N.mode, ref S[1520]), (Val)("lunge"))) && !J.Eq(J.Get(self, N.mode, ref S[1521]), (Val)("down"))) && !J.Eq(J.Get(self, N.mode, ref S[1522]), (Val)("tell")))) { Val q_453 = J.Get(self, N.errand, ref S[1523]);
double ex_454 = (J.Xn(J.Get(q_453, N.pos, ref S[1524]), ref S[1525]) - J.Xn(J.Get(self, N.pos, ref S[1526]), ref S[1527]));
double ez_455 = (J.Zn(J.Get(q_453, N.pos, ref S[1528]), ref S[1529]) - J.Zn(J.Get(self, N.pos, ref S[1530]), ref S[1531]));
double e_456 = (J.T(out double t131, Lib.Hypot(ex_454, ez_455)) ? t131 : 1d);
_ = J.Set(self, N.atkCd, ref S[1533], Lib.Max(J.Gn(self, N.atkCd, ref S[1532]), 0.5d));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1536]), N.rotation, ref S[1537]), N.y, ref S[1538], Lib.Atan2(ex_454, ez_455));
if ((e_456 > (J.Gn(q_453, N.r, ref S[1540]) + 1.1d))) { _ = J.M(self, N.step, ref S[1541], (ex_454 / e_456), (ez_455 / e_456), dt_432, G_433, 6.5d);
}
return (Val)(true);
}
Val p_434 = J.Get(self, N.pos, ref S[1542]);
Val pl_435 = J.Get(G_433, N.player, ref S[1543]);
Val dk_436 = (((J.T(J.Get(G_433, N.decoy, ref S[1544])) && (J.N(J.Get(J.Get(G_433, N.decoy, ref S[1547]), N.t, ref S[1548])) > 0d)) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_433, N.decoy, ref S[1557]), N.pos, ref S[1558]), ref S[1559]) - J.Xn(p_434, ref S[1560])), (J.Zn(J.Get(J.Get(G_433, N.decoy, ref S[1561]), N.pos, ref S[1562]), ref S[1563]) - J.Zn(p_434, ref S[1564]))) < 16d)) ? J.Get(J.Get(G_433, N.decoy, ref S[1565]), N.pos, ref S[1566]) : Val.Null);
Val tq_437 = (J.T(out Val t133, dk_436) ? t133 : J.Get(pl_435, N.pos, ref S[1567]));
double dx_438 = (J.Xn(tq_437, ref S[1568]) - J.Xn(p_434, ref S[1569]));
double dz_439 = (J.Zn(tq_437, ref S[1570]) - J.Zn(p_434, ref S[1571]));
double d_440 = (J.T(out double t134, Lib.Hypot(dx_438, dz_439)) ? t134 : 0.001d);
double slow_441 = ((J.Gn(self, N.soak, ref S[1573]) > 0d) ? 0.45d : 1d);
_ = J.Set(self, N.atkCd, ref S[1575], (J.Gn(self, N.atkCd, ref S[1574]) - J.N(dt_432)));
_ = J.Set(self, N.mt, ref S[1577], (J.Gn(self, N.mt, ref S[1576]) - J.N(dt_432)));
if (J.Eq(J.Get(self, N.mode, ref S[1578]), (Val)("down"))) { _ = J.Set(self, N.open, ref S[1580], (J.N(J.Get(self, N.open, ref S[1579])) - J.N(dt_432)));
if ((J.Gn(self, N.stun, ref S[1582]) <= 0d)) { _ = J.M(self, N.step, ref S[1583], J.X(J.Get(self, N.lunge, ref S[1584]), ref S[1585]), J.Z(J.Get(self, N.lunge, ref S[1586]), ref S[1587]), dt_432, G_433, 1d);
}
_ = J.M(J.Get(self, N.lunge, ref S[1588]), N.multiplyScalar, ref S[1589], Lib.Max(0d, (1d - (5d * J.N(dt_432)))));
if ((J.N(J.Get(self, N.open, ref S[1591])) <= 0d)) { _ = J.Set(self, N.open, ref S[1592], 0d);
_ = J.Set(self, N.mode, ref S[1593], "stalk");
_ = J.Set(self, N.atkCd, ref S[1594], 0.8d);
_ = J.Set(self, N.hopT, ref S[1595], 0.35d);
}
return (Val)(true);
}
if ((J.Gn(self, N.stun, ref S[1597]) > 0d)) { _ = J.M(self, N.letGo, ref S[1598], G_433);
if (!J.Eq(J.Get(self, N.mode, ref S[1599]), (Val)("roam"))) { _ = J.Set(self, N.mode, ref S[1600], "stalk");
}
return (Val)(true);
}
if (J.Eq(J.Get(self, N.mode, ref S[1601]), (Val)("lunge"))) { _ = J.Set(p_434, N.x, ref S[1605], (J.Xn(p_434, ref S[1602]) + (J.Xn(J.Get(self, N.lunge, ref S[1603]), ref S[1604]) * J.N(dt_432))));
_ = J.Set(p_434, N.z, ref S[1609], (J.Zn(p_434, ref S[1606]) + (J.Zn(J.Get(self, N.lunge, ref S[1607]), ref S[1608]) * J.N(dt_432))));
double gy_457 = M_world.groundAt_145(J.Xn(p_434, ref S[1610]), J.Zn(p_434, ref S[1611]), (J.Yn(p_434, ref S[1612]) + 1.5d));
if (((gy_457 < (-100000000d)) || (gy_457 < (J.Yn(p_434, ref S[1614]) - 2.5d)))) { _ = J.M(self, N.letGo, ref S[1615], G_433);
_ = J.Set(self, N.mode, ref S[1616], "roam");
_ = J.Set(self, N.air, ref S[1617], true);
_ = J.M(J.Get(self, N.vel, ref S[1618]), N.set, ref S[1619], J.X(J.Get(self, N.lunge, ref S[1620]), ref S[1621]), 3d, J.Z(J.Get(self, N.lunge, ref S[1622]), ref S[1623]));
return (Val)(true);
}
_ = J.Set(p_434, N.y, ref S[1624], gy_457);
if (J.T(J.M(self, N.bonk, ref S[1625], G_433))) { _ = J.Set(p_434, N.x, ref S[1629], (J.Xn(p_434, ref S[1626]) - (J.Xn(J.Get(self, N.lunge, ref S[1627]), ref S[1628]) * J.N(dt_432))));
_ = J.Set(p_434, N.z, ref S[1633], (J.Zn(p_434, ref S[1630]) - (J.Zn(J.Get(self, N.lunge, ref S[1631]), ref S[1632]) * J.N(dt_432))));
_ = J.M(self, N.tumble, ref S[1634], G_433, false);
return (Val)(true);
}
if ((Lib.Random() < (J.N(dt_432) * 40d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1635], J.X(p_434, ref S[1636]), (J.Yn(p_434, ref S[1637]) + 0.5d), J.Z(p_434, ref S[1638])), J.O(L7, 0d, 1d, 0d), J.O(L8, 16751178d, 0.35d, 0.4d));
}
if ((!J.T(J.Get(G_433, N.peace, ref S[1639])) && (Math.Abs((J.Yn(J.Get(pl_435, N.pos, ref S[1643]), ref S[1644]) - J.Yn(p_434, ref S[1645]))) < 1.7d))) { double e_458 = Lib.Hypot((J.Xn(J.Get(pl_435, N.pos, ref S[1646]), ref S[1647]) - J.Xn(p_434, ref S[1648])), (J.Zn(J.Get(pl_435, N.pos, ref S[1649]), ref S[1650]) - J.Zn(p_434, ref S[1651])));
if (((J.Gn(pl_435, N.dodgeT, ref S[1653]) > 0d) && (e_458 < J.N(J.Add((Val)(3.9d), (J.T(out Val t136, J.Get(self, N.reach, ref S[1655])) ? t136 : (Val)(0d))))))) { _ = J.Set(self, N.beaten, ref S[1656], true);
}
if ((J.T(J.Get(self, N.beaten, ref S[1657])) && (e_458 > (J.NN(out Val t138, J.Get(self, N.lastE, ref S[1659])) ? J.N(t138) : 99d)))) { _ = J.M(self, N.tumble, ref S[1660], G_433, true);
return (Val)(true);
}
_ = J.Set(self, N.lastE, ref S[1661], e_458);
if ((((!J.T(dk_436) && !J.T(J.Get(self, N.beaten, ref S[1662]))) && (e_458 < J.N((J.T(out Val t140, J.Get(self, N.reach, ref S[1664])) ? t140 : (Val)(1.45d))))) && (J.Gn(pl_435, N.iframes, ref S[1666]) <= 0d))) { _ = J.M(pl_435, N.hurt, ref S[1667], p_434, G_433);
_ = J.Set(self, N.mt, ref S[1668], 0d);
}
}
if ((J.Gn(self, N.mt, ref S[1670]) <= 0d)) { if (J.T(J.Get(self, N.beaten, ref S[1671]))) { _ = J.M(self, N.tumble, ref S[1672], G_433, true);
return (Val)(true);
}
_ = J.M(self, N.letGo, ref S[1673], G_433);
_ = J.Set(self, N.mode, ref S[1674], "rest");
_ = J.Set(self, N.mt, ref S[1675], 0.7d);
}
return (Val)(true);
}
Val sees_442 = (J.T(out Val t141, (J.T(out Val t142, (Val)(((!J.T(J.Get(G_433, N.peace, ref S[1676])) && !J.T(J.Get(pl_435, N.frozen, ref S[1677]))) && (Math.Abs((J.Yn(tq_437, ref S[1680]) - J.Yn(p_434, ref S[1681]))) < 6d)))) ? (J.T(out Val t144, J.Get(self, N.fearless, ref S[1682])) ? t144 : (Val)(!J.T(J.M(G_433, N.inLight, ref S[1683], J.X(tq_437, ref S[1684]), J.Z(tq_437, ref S[1685]), 1.5d)))) : t142)) ? (Val)(!(J.T(J.Get(G_433, N.masked, ref S[1686])) && !J.T(dk_436))) : t141);
Val light_443 = (J.T(J.Get(self, N.fearless, ref S[1687])) ? Val.Null : J.M(G_433, N.lightPushAt, ref S[1688], J.X(p_434, ref S[1689]), J.Z(p_434, ref S[1690])));
if (((J.T(light_443) || !J.T(sees_442)) || (d_440 > 20d))) { _ = J.M(self, N.letGo, ref S[1691], G_433);
_ = J.Set(self, N.mode, ref S[1692], "roam");
return (Val)(false);
}
if (J.Eq(J.Get(self, N.mode, ref S[1693]), (Val)("roam"))) { if ((d_440 > 16d)) { return (Val)(false);
}
_ = J.M(self, N.notice, ref S[1694], G_433);
}
double ux_444 = (dx_438 / d_440);
double uz_445 = (dz_439 / d_440);
double face_446 = Lib.Atan2(ux_444, uz_445);
if (J.Eq(J.Get(self, N.mode, ref S[1695]), (Val)("tell"))) { if ((J.Gn(self, N.mt, ref S[1697]) > 0.14d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[1700]), N.rotation, ref S[1701]), N.y, ref S[1702], face_446);
_ = J.M(J.Get(self, N.lunge, ref S[1703]), N.set, ref S[1704], ux_444, 0d, uz_445);
}
if ((Lib.Random() < (J.N(dt_432) * 26d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1705], (J.Xn(p_434, ref S[1706]) + ((Lib.Random() - 0.5d) * 1.4d)), (J.Yn(p_434, ref S[1707]) + 0.2d), (J.Zn(p_434, ref S[1708]) + ((Lib.Random() - 0.5d) * 1.4d))), J.O(L7, 0d, 2.4d, 0d), J.O(L8, 16752714d, 0.4d, 0.3d));
}
if ((J.Gn(self, N.mt, ref S[1710]) <= 0d)) { _ = J.Set(self, N.mode, ref S[1711], "lunge");
_ = J.Set(self, N.mt, ref S[1712], 0.5d);
_ = J.Set(self, N.beaten, ref S[1713], false);
_ = J.Set(self, N.lastE, ref S[1714], 99d);
_ = J.M(J.Get(self, N.lunge, ref S[1715]), N.setLength, ref S[1716], ((J.T(out double t146, J.Gn(self, N.rush, ref S[1717])) ? t146 : 16.5d) * slow_441));
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
return (Val)(true);
}
if (J.Eq(J.Get(self, N.mode, ref S[1718]), (Val)("rest"))) { if ((J.Gn(self, N.mt, ref S[1720]) <= 0d)) { _ = J.Set(self, N.mode, ref S[1721], "stalk");
_ = J.Set(self, N.atkCd, ref S[1722], (1.1d + (Lib.Random() * 0.8d)));
}
return (Val)(true);
}
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1725]), N.rotation, ref S[1726]), N.y, ref S[1727], face_446);
double want_447 = 4.8d;
double near_448 = ((d_440 < (want_447 - 0.8d)) ? (-1d) : ((d_440 > (want_447 + 1.2d)) ? 1d : 0d));
double round_449 = (((near_448 > 0d) && (d_440 > 8d)) ? 0.25d : 0.8d);
double mx_450 = ((ux_444 * near_448) - ((uz_445 * J.N(J.Get(self, N.side, ref S[1728]))) * round_449));
double mz_451 = ((uz_445 * near_448) + ((ux_444 * J.N(J.Get(self, N.side, ref S[1729]))) * round_449));
{ Arr t148 = J.It(J.Get(G_433, N.gloomlings, ref S[1730])); for (int it148 = 0; it148 < t148.n; it148++) { Val g_459 = t148.a[it148];
{ if (((!J.Eq(g_459, self) && !J.T(J.Get(g_459, N.dead, ref S[1731]))) && J.T(J.Get(g_459, N.fighter, ref S[1732])))) { double ex_460 = (J.Xn(p_434, ref S[1733]) - J.Xn(J.Get(g_459, N.pos, ref S[1734]), ref S[1735]));
double ez_461 = (J.Zn(p_434, ref S[1736]) - J.Zn(J.Get(g_459, N.pos, ref S[1737]), ref S[1738]));
double e_462 = Lib.Hypot(ex_460, ez_461);
if (((e_462 < 2.6d) && (e_462 > 0.01d))) { _ = (mx_450 += ((ex_460 / e_462) * 0.9d));
_ = (mz_451 += ((ez_461 / e_462) * 0.9d));
}
}
} } }
double ml_452 = (J.T(out double t149, Lib.Hypot(mx_450, mz_451)) ? t149 : 1d);
if (!J.T(J.M(self, N.step, ref S[1739], (mx_450 / ml_452), (mz_451 / ml_452), dt_432, G_433, (((d_440 > 8d) ? 6d : 3.6d) * slow_441)))) { _ = J.Set(self, N.side, ref S[1741], (J.N(J.Get(self, N.side, ref S[1740])) * (-1d)));
}
if ((((((J.Gn(self, N.atkCd, ref S[1743]) <= 0d) && (d_440 < 6.8d)) && !J.T(J.Get(G_433, N.gloomTurn, ref S[1744]))) && !(J.Gn(G_433, N.gloomRest, ref S[1746]) > 0d)) && (Math.Abs((J.Yn(tq_437, ref S[1749]) - J.Yn(p_434, ref S[1750]))) < 1.7d))) { _ = J.Set(G_433, N.gloomTurn, ref S[1751], self);
_ = J.Set(self, N.mode, ref S[1752], "tell");
_ = J.Set(self, N.mt, ref S[1753], 0.62d);
_ = J.M(J.Get(self, N.lunge, ref S[1754]), N.set, ref S[1755], ux_444, 0d, uz_445);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
}
return (Val)(true);
}
public static Val Gloomling_73_update(Val self, Val dt_463, Val G_464) { if (J.T(J.Get(self, N.dead, ref S[1756]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[1757], dt_463);
Val p_465 = J.Get(self, N.pos, ref S[1758]);
Val pl_466 = J.Get(G_464, N.player, ref S[1759]);
if ((J.T(J.Get(self, N.fighter, ref S[1760])) && J.T(J.Get(self, N.air, ref S[1761])))) { _ = J.M(self, N.letGo, ref S[1762], G_464);
if ((J.Eq(J.Get(self, N.mode, ref S[1763]), (Val)("tell")) || J.Eq(J.Get(self, N.mode, ref S[1764]), (Val)("lunge")))) { _ = J.Set(self, N.mode, ref S[1765], "stalk");
}
}
if ((((J.T(J.Get(self, N.fighter, ref S[1766])) && !J.T(J.Get(self, N.air, ref S[1767]))) && (M_world.groundAt_145(J.Xn(p_465, ref S[1771]), J.Zn(p_465, ref S[1772]), (J.Yn(p_465, ref S[1773]) + 1.5d)) > (-100000000d))) && J.T(J.M(self, N.fight, ref S[1774], dt_463, G_464)))) { _ = J.M(self, N.pose, ref S[1775], dt_463);
return default(Val);
}
if (!J.T(J.M(self, N.fall, ref S[1776], dt_463, G_464))) { Val dk_467 = (((J.T(J.Get(G_464, N.decoy, ref S[1777])) && (J.N(J.Get(J.Get(G_464, N.decoy, ref S[1780]), N.t, ref S[1781])) > 0d)) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_464, N.decoy, ref S[1790]), N.pos, ref S[1791]), ref S[1792]) - J.Xn(p_465, ref S[1793])), (J.Zn(J.Get(J.Get(G_464, N.decoy, ref S[1794]), N.pos, ref S[1795]), ref S[1796]) - J.Zn(p_465, ref S[1797]))) < 16d)) ? J.Get(J.Get(G_464, N.decoy, ref S[1798]), N.pos, ref S[1799]) : Val.Null);
Val tq_468 = (J.T(out Val t150, dk_467) ? t150 : J.Get(pl_466, N.pos, ref S[1800]));
double dx_469 = (J.Xn(tq_468, ref S[1801]) - J.Xn(p_465, ref S[1802]));
double dz_470 = (J.Zn(tq_468, ref S[1803]) - J.Zn(p_465, ref S[1804]));
double d_471 = Lib.Hypot(dx_469, dz_470);
double mx_472 = 0d;
double mz_473 = 0d;
double sp_474 = 0d;
Val lightPush_475 = (J.T(J.Get(self, N.fearless, ref S[1805])) ? Val.Null : J.M(G_464, N.lightPushAt, ref S[1806], J.X(p_465, ref S[1807]), J.Z(p_465, ref S[1808])));
if ((J.Gn(self, N.stun, ref S[1810]) > 0d)) { _ = (sp_474 = 0d);
} else if (J.T(lightPush_475)) { _ = (mx_472 = J.Xn(lightPush_475, ref S[1811]));
_ = (mz_473 = J.Zn(lightPush_475, ref S[1812]));
_ = (sp_474 = 5d);
} else if (((d_471 < 13d) && J.T((J.NN(out Val t151, J.Get(G_464, N.glim, ref S[1813])) ? J.M(t151, N.fears, ref S[1814], self) : default(Val))))) { _ = (mx_472 = ((-dx_469) / (J.T(out double t152, d_471) ? t152 : 1d)));
_ = (mz_473 = ((-dz_470) / (J.T(out double t153, d_471) ? t153 : 1d)));
_ = (sp_474 = 4.9d);
} else if (((((!J.T(J.Get(G_464, N.peace, ref S[1815])) && (d_471 < 16d)) && (Math.Abs((J.Yn(tq_468, ref S[1818]) - J.Yn(p_465, ref S[1819]))) < 6d)) && (J.T(J.Get(self, N.fearless, ref S[1820])) || !J.T(J.M(G_464, N.inLight, ref S[1821], J.X(tq_468, ref S[1822]), J.Z(tq_468, ref S[1823]), 1.5d)))) && !(J.T(J.Get(G_464, N.masked, ref S[1824])) && !J.T(dk_467)))) { _ = (mx_472 = (dx_469 / d_471));
_ = (mz_473 = (dz_470 / d_471));
_ = (sp_474 = J.Gn(self, N.speed, ref S[1825]));
} else { _ = J.Set(self, N.wander, ref S[1827], J.Add(J.Get(self, N.wander, ref S[1826]), (Val)((((Lib.Random() - 0.5d) * J.N(dt_463)) * 3d))));
double hx_478 = (J.Xn(J.Get(self, N.home, ref S[1828]), ref S[1829]) - J.Xn(p_465, ref S[1830]));
double hz_479 = (J.Zn(J.Get(self, N.home, ref S[1831]), ref S[1832]) - J.Zn(p_465, ref S[1833]));
double hd_480 = Lib.Hypot(hx_478, hz_479);
if ((hd_480 > 6d)) { _ = (mx_472 = (hx_478 / hd_480));
_ = (mz_473 = (hz_479 / hd_480));
} else { _ = (mx_472 = Lib.Cos(J.N(J.Get(self, N.wander, ref S[1834]))));
_ = (mz_473 = Lib.Sin(J.N(J.Get(self, N.wander, ref S[1835]))));
}
_ = (sp_474 = 1.3d);
}



if ((J.Gn(self, N.soak, ref S[1837]) > 0d)) { _ = (sp_474 = (sp_474 * 0.4d));
if ((Lib.Random() < (J.N(dt_463) * 8d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1838], J.X(p_465, ref S[1839]), (J.Yn(p_465, ref S[1840]) + 1.2d), J.Z(p_465, ref S[1841])), J.O(L7, 0d, (-1d), 0d), J.O(L22, 9425151d, 0.5d, 0.25d, 8d));
}
}
double nx_476 = (J.Xn(p_465, ref S[1842]) + ((mx_472 * sp_474) * J.N(dt_463)));
double nz_477 = (J.Zn(p_465, ref S[1843]) + ((mz_473 * sp_474) * J.N(dt_463)));
if ((((M_world.groundAt_145(nx_476, nz_477, (J.Yn(p_465, ref S[1845]) + 1.5d)) > (-100000000d)) && !(((sp_474 < 5d) && !J.T(J.Get(self, N.fearless, ref S[1846]))) && J.T(J.M(G_464, N.inLight, ref S[1847], nx_476, nz_477, 0d)))) && !(J.T(J.Get(self, N.avoid, ref S[1848])) && J.T(J.M(self, N.avoid, ref S[1849], nx_476, nz_477))))) { _ = J.Set(p_465, N.x, ref S[1850], nx_476);
_ = J.Set(p_465, N.z, ref S[1851], nz_477);
}
_ = J.Set(p_465, N.y, ref S[1855], M_world.groundAt_145(J.Xn(p_465, ref S[1852]), J.Zn(p_465, ref S[1853]), (J.Yn(p_465, ref S[1854]) + 1.5d)));
if ((sp_474 > 0d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[1858]), N.rotation, ref S[1859]), N.y, ref S[1860], Lib.Atan2(mx_472, mz_473));
}
if ((((((!J.T(J.Get(self, N.fighter, ref S[1861])) && !J.T(J.Get(G_464, N.peace, ref S[1862]))) && !J.T(dk_467)) && (J.Gn(self, N.stun, ref S[1864]) <= 0d)) && (d_471 < J.N((J.NN(out Val t156, J.Get(self, N.reach, ref S[1866])) ? t156 : (Val)(1.45d))))) && (Math.Abs((J.Yn(J.Get(pl_466, N.pos, ref S[1870]), ref S[1871]) - J.Yn(p_465, ref S[1872]))) < 1.7d))) { _ = J.M(pl_466, N.hurt, ref S[1873], p_465, G_464);
}
}
if (J.T(J.Get(self, N.dead, ref S[1874]))) { return default(Val);
}
_ = J.M(self, N.pose, ref S[1875], dt_463);
return default(Val);
}
public static Val Gloomling_73_pose(Val self, Val dt_481) { if (J.T(J.Get(self, N.fighter, ref S[1876]))) { return J.M(self, N.fightPose, ref S[1877], dt_481);
}
Val p_482 = J.Get(self, N.pos, ref S[1878]);
Val still_483 = (J.T(out Val t157, J.Get(self, N.air, ref S[1879])) ? t157 : (Val)((J.Gn(self, N.stun, ref S[1881]) > 0d)));
double hop_484 = (J.T(still_483) ? 0d : (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[1882])) * 6d))) * 0.45d));
double sq_485 = (J.T(still_483) ? 1d : (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1883])) * 12d)) * 0.08d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1884]), N.position, ref S[1885]), N.set, ref S[1886], J.X(p_482, ref S[1887]), (J.Yn(p_482, ref S[1888]) + hop_484), J.Z(p_482, ref S[1889]));
_ = J.M(J.Get(J.Get(self, N.body, ref S[1890]), N.scale, ref S[1891]), N.set, ref S[1892], (1d / sq_485), (sq_485 * ((J.Gn(self, N.hitT, ref S[1894]) > 0d) ? 0.6d : 1d)), (1d / sq_485));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[1895]), N.material, ref S[1896]), N.emissive, ref S[1897]), N.setHex, ref S[1898], ((J.Gn(self, N.hitT, ref S[1900]) > 0d) ? 16777215d : 1576750d));
return default(Val);
}
public static Val Gloomshell_82_ctor(Val self, Val pos_518, Val scene_519, Val isle_520) { _ = Gloomling_73_ctor(self, pos_518, scene_519, isle_520);
_ = J.Set(self, N.hp, ref S[1979], 3d);
_ = J.Set(self, N.speed, ref S[1980], 3.1d);
_ = J.Set(self, N.reach, ref S[1981], 1.9d);
_ = J.Set(self, N.reward, ref S[1982], 6d);
_ = J.Set(self, N.flipped, ref S[1983], 0d);
_ = J.Set(self, N.thrown, ref S[1984], false);
return default(Val);
}
public static Val Gloomshell_82_build(Val self, Val g_521) { _ = Gloomling_73_build(self, g_521);
_ = J.Set(self, N.inner, ref S[1985], (Val)new Three.Group());
_ = J.M(g_521, N.add, ref S[1986], J.Get(self, N.inner, ref S[1987]));
_ = J.M(J.Get(g_521, N.scale, ref S[1988]), N.setScalar, ref S[1989], 1.35d);
Val shellM_522 = gloomMat_62(J.O(L23, 6972040d, 1840944d, true, 10129624d));
Val hornM_523 = gloomMat_62(J.O(L24, 12103376d, 2235444d, 14209279d));
_ = J.Set(self, N.shell, ref S[1990], (Val)new Three.Group());
Val dome_524 = (Val)new Three.Mesh(shellGeo_81(), shellM_522);
_ = J.Set(dome_524, N.castShadow, ref S[1991], true);
_ = J.M(J.Get(self, N.shell, ref S[1992]), N.add, ref S[1993], dome_524);
Val lip_525 = (Val)new Three.Mesh(shellLip_79, hornM_523);
_ = J.Set(J.Get(lip_525, N.rotation, ref S[1995]), N.x, ref S[1996], (Math.PI / 2d));
_ = J.Set(J.Get(lip_525, N.position, ref S[1998]), N.y, ref S[1999], (-0.13d));
_ = J.M(J.Get(self, N.shell, ref S[2000]), N.add, ref S[2001], lip_525);
{ double i_527 = 0d;
for (; (i_527 < 7d); i_527++) { { double a_528 = (((i_527 / 7d) * 6.283d) + 0.45d);
Val sp_529 = (Val)new Three.Mesh(hornGeo_78, hornM_523);
_ = J.M(J.Get(sp_529, N.position, ref S[2002]), N.set, ref S[2003], (Lib.Cos(a_528) * 0.72d), 0.5d, (Lib.Sin(a_528) * 0.72d));
_ = J.M(J.Get(sp_529, N.rotation, ref S[2004]), N.set, ref S[2005], 0d, (-a_528), (-0.85d), "YXZ");
_ = J.Set(sp_529, N.castShadow, ref S[2006], true);
_ = J.M(J.Get(self, N.shell, ref S[2007]), N.add, ref S[2008], sp_529);
} } }
Val top_526 = (Val)new Three.Mesh(hornGeo_78, hornM_523);
_ = J.Set(J.Get(top_526, N.position, ref S[2010]), N.y, ref S[2011], 0.84d);
_ = J.M(J.Get(top_526, N.scale, ref S[2012]), N.setScalar, ref S[2013], 1.35d);
_ = J.M(J.Get(self, N.shell, ref S[2014]), N.add, ref S[2015], top_526);
_ = J.Set(J.Get(J.Get(self, N.shell, ref S[2018]), N.position, ref S[2019]), N.y, ref S[2020], 0.72d);
_ = J.M(g_521, N.add, ref S[2021], J.Get(self, N.shell, ref S[2022]));
return default(Val);
}
public static Val Gloomshell_82_blocks(Val self, Val heavy_530) { return (Val)(((J.Gn(self, N.flipped, ref S[2024]) <= 0d) && !J.T(heavy_530)));
}
public static Val Gloomshell_82_landed(Val self) { if (J.T(J.Get(self, N.thrown, ref S[2025]))) { _ = J.Set(self, N.flipped, ref S[2026], 4.5d);
_ = J.Set(self, N.stun, ref S[2027], 4.5d);
_ = J.Set(self, N.thrown, ref S[2028], false);
_ = M_audio.sfx_20((Val)("land"), default(Val));
}
return default(Val);
}
public static Val Gloomshell_82_update(Val self, Val dt_531, Val G_532) { if (J.T(J.Get(self, N.dead, ref S[2029]))) { return default(Val);
}
if ((J.T(J.Get(self, N.air, ref S[2030])) && (J.Yn(J.Get(self, N.vel, ref S[2033]), ref S[2034]) > 7d))) { _ = J.Set(self, N.thrown, ref S[2035], true);
}
_ = J.Set(self, N.flipped, ref S[2037], Lib.Max(0d, (J.Gn(self, N.flipped, ref S[2036]) - J.N(dt_531))));
_ = Gloomling_73_update(self, dt_531, G_532);
double want_533 = (((J.Gn(self, N.flipped, ref S[2039]) > 0d) || J.T(J.Get(self, N.thrown, ref S[2040]))) ? Math.PI : 0d);
_ = J.Set(J.Tmp(out Val t169, J.Get(J.Get(self, N.obj, ref S[2041]), N.rotation, ref S[2042])), N.z, ref S[2047], (J.Zn(t169, ref S[2043]) + ((want_533 - J.Zn(J.Get(J.Get(self, N.obj, ref S[2044]), N.rotation, ref S[2045]), ref S[2046])) * Lib.Min(1d, (J.N(dt_531) * 10d)))));
if ((J.Gn(self, N.flipped, ref S[2049]) > 0d)) { _ = J.Set(J.Tmp(out Val t170, J.Get(J.Get(self, N.obj, ref S[2050]), N.position, ref S[2051])), N.y, ref S[2053], (J.Yn(t170, ref S[2052]) + 2d));
_ = J.Set(J.Tmp(out Val t171, J.Get(J.Get(self, N.obj, ref S[2054]), N.rotation, ref S[2055])), N.y, ref S[2058], (J.Yn(t171, ref S[2056]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2057])) * 14d)) * 0.04d)));
}
return default(Val);
}
public static Val Gloomwing_85_ctor(Val self, Val pos_547, Val scene_548, Val isle_549) { _ = Gloomling_73_ctor(self, pos_547, scene_548, isle_549);
_ = J.Set(self, N.hp, ref S[2069], 2d);
_ = J.Set(self, N.reward, ref S[2070], 4d);
_ = J.Set(self, N.hover, ref S[2071], 4.4d);
_ = J.Set(self, N.mode, ref S[2072], "drift");
_ = J.Set(self, N.mt, ref S[2073], (Lib.Random() * 2d));
_ = J.Set(self, N.dive, ref S[2074], (Val)new Three.Vector3());
_ = J.Set(J.Tmp(out Val t172, J.Get(self, N.pos, ref S[2075])), N.y, ref S[2078], (J.Yn(t172, ref S[2076]) + J.Gn(self, N.hover, ref S[2077])));
_ = J.Set(self, N.ang, ref S[2079], (Lib.Random() * 6.28d));
return default(Val);
}
public static Val Gloomwing_85_build(Val self, Val g_550) { _ = J.Set(self, N.body, ref S[2080], (Val)new Three.Mesh(wingBody_83, gloomMat_62(default(Val))));
_ = J.Set(J.Get(self, N.body, ref S[2082]), N.castShadow, ref S[2083], true);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2086]), N.position, ref S[2087]), N.y, ref S[2088], 0.75d);
_ = J.M(g_550, N.add, ref S[2089], J.Get(self, N.body, ref S[2090]));
Val em_551 = (Val)new Three.MeshBasicMaterial(J.O(L11, 16771488d));
{ Arr t175 = (kept83 ??= J.It(J.A((-1d), 1d))); for (int it175 = 0; it175 < t175.n; it175++) { Val s_553 = t175.a[it175];
{ Val e_554 = (Val)new Three.Mesh(((J.N(s_553) < 0d) ? sulkL_67 : sulkR_68), em_551);
_ = J.M(J.Get(e_554, N.scale, ref S[2091]), N.setScalar, ref S[2092], 0.85d);
_ = J.M(J.Get(e_554, N.position, ref S[2093]), N.set, ref S[2094], (J.N(s_553) * 0.22d), 0.84d, 0.49d);
_ = J.Set(J.Get(e_554, N.rotation, ref S[2096]), N.y, ref S[2097], (J.N(s_553) * 0.4d));
_ = J.M(g_550, N.add, ref S[2098], e_554);
} } }
Val wm_552 = gloomMat_62(J.O(L25, 16777215d, 1182754d, Three.DoubleSide, true));
_ = J.Set(self, N.wings, ref S[2099], J.A());
{ Arr t177 = (kept84 ??= J.It(J.A((-1d), 1d))); for (int it177 = 0; it177 < t177.n; it177++) { Val s_555 = t177.a[it177];
{ Val w_556 = (Val)new Three.Mesh(wingG_84, wm_552);
_ = J.Set(J.Get(w_556, N.scale, ref S[2101]), N.x, ref S[2102], s_555);
_ = J.M(J.Get(w_556, N.position, ref S[2103]), N.set, ref S[2104], (J.N(s_555) * 0.35d), 0.8d, 0d);
_ = J.Set(w_556, N.castShadow, ref S[2105], true);
_ = J.M(g_550, N.add, ref S[2106], w_556);
_ = J.M(J.Get(self, N.wings, ref S[2107]), N.push, ref S[2108], w_556);
} } }
return default(Val);
}
public static Val Gloomwing_85_update(Val self, Val dt_557, Val G_558) { double flap_561 = default(double);
if (J.T(J.Get(self, N.dead, ref S[2109]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[2110], dt_557);
Val p_559 = J.Get(self, N.pos, ref S[2111]);
Val pl_560 = J.Get(G_558, N.player, ref S[2112]);
_ = J.Set(self, N.mt, ref S[2114], (J.Gn(self, N.mt, ref S[2113]) - J.N(dt_557)));
flap_561 = ((J.Gn(self, N.stun, ref S[2116]) > 0d) ? 0.2d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[2117])) * (J.Eq(J.Get(self, N.mode, ref S[2118]), (Val)("dive")) ? 22d : 12d))) * 0.7d));
_ = J.M(J.Get(self, N.wings, ref S[2119]), N.forEach, ref S[2120], J.F2((_74, w_569, i_570) => { _ = J.Set(J.Get(w_569, N.rotation, ref S[2122]), N.z, ref S[2123], ((J.T(i_570) ? 1d : (-1d)) * flap_561));
return default(Val);
}));
if ((J.T(J.Get(self, N.air, ref S[2124])) || (J.Gn(self, N.stun, ref S[2126]) > 0d))) { if ((!J.T(J.M(self, N.fall, ref S[2127], dt_557, G_558)) && (J.Gn(self, N.stun, ref S[2129]) <= 0d))) { _ = J.Set(self, N.mode, ref S[2130], "rise");
}
if (!J.T(J.Get(self, N.dead, ref S[2131]))) { _ = J.M(self, N.pose, ref S[2132], dt_557);
}
return default(Val);
}
double gy_562 = M_world.groundAt_145(J.Xn(p_559, ref S[2133]), J.Zn(p_559, ref S[2134]), (J.Yn(p_559, ref S[2135]) + 3d));
double floor_563 = ((gy_562 > (-100000000d)) ? gy_562 : J.Yn(J.Get(self, N.home, ref S[2136]), ref S[2137]));
double dx_564 = (J.Xn(J.Get(pl_560, N.pos, ref S[2138]), ref S[2139]) - J.Xn(p_559, ref S[2140]));
double dz_565 = (J.Zn(J.Get(pl_560, N.pos, ref S[2141]), ref S[2142]) - J.Zn(p_559, ref S[2143]));
double d_566 = Lib.Hypot(dx_564, dz_565);
double sp_567 = ((J.Gn(self, N.soak, ref S[2145]) > 0d) ? 0.45d : 1d);
Val lit_568 = J.M(G_558, N.inLight, ref S[2146], J.X(p_559, ref S[2147]), J.Z(p_559, ref S[2148]), 0d);
if (J.Eq(J.Get(self, N.mode, ref S[2149]), (Val)("rise"))) { _ = J.Set(p_559, N.y, ref S[2151], (J.Yn(p_559, ref S[2150]) + (5d * J.N(dt_557))));
if ((J.Yn(p_559, ref S[2154]) >= (floor_563 + J.Gn(self, N.hover, ref S[2155])))) { _ = J.Set(self, N.mode, ref S[2156], "drift");
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2157]), (Val)("drift"))) { bool seen_571 = (((((!J.T(J.Get(G_558, N.peace, ref S[2158])) && (d_566 < 20d)) && !J.T((J.NN(out Val t180, J.Get(G_558, N.glim, ref S[2159])) ? J.M(t180, N.fears, ref S[2160], self) : default(Val)))) && !J.T(lit_568)) && !J.T(J.M(G_558, N.inLight, ref S[2161], J.X(J.Get(pl_560, N.pos, ref S[2162]), ref S[2163]), J.Z(J.Get(pl_560, N.pos, ref S[2164]), ref S[2165]), 1.5d))) && (Math.Abs((J.Yn(J.Get(pl_560, N.pos, ref S[2168]), ref S[2169]) - floor_563)) < 9d));
Val tx_572 = default(Val);
Val tz_573 = default(Val);
if (seen_571) { _ = (tx_572 = (Val)((J.Xn(J.Get(pl_560, N.pos, ref S[2170]), ref S[2171]) - ((dx_564 / (J.T(out double t181, d_566) ? t181 : 1d)) * 7d))));
_ = (tz_573 = (Val)((J.Zn(J.Get(pl_560, N.pos, ref S[2172]), ref S[2173]) - ((dz_565 / (J.T(out double t182, d_566) ? t182 : 1d)) * 7d))));
} else { _ = J.Set(self, N.ang, ref S[2175], (J.Gn(self, N.ang, ref S[2174]) + (J.N(dt_557) * 0.5d)));
_ = (tx_572 = (Val)((J.Xn(J.Get(self, N.home, ref S[2176]), ref S[2177]) + (Lib.Cos(J.Gn(self, N.ang, ref S[2178])) * 5d))));
_ = (tz_573 = (Val)((J.Zn(J.Get(self, N.home, ref S[2179]), ref S[2180]) + (Lib.Sin(J.Gn(self, N.ang, ref S[2181])) * 5d))));
}
double ex_574 = (J.N(tx_572) - J.Xn(p_559, ref S[2182]));
double ez_575 = (J.N(tz_573) - J.Zn(p_559, ref S[2183]));
double ed_576 = (J.T(out double t183, Lib.Hypot(ex_574, ez_575)) ? t183 : 1d);
double v_577 = (Lib.Min((ed_576 * 2d), 6d) * sp_567);
_ = J.Set(p_559, N.x, ref S[2185], (J.Xn(p_559, ref S[2184]) + (((ex_574 / ed_576) * v_577) * J.N(dt_557))));
_ = J.Set(p_559, N.z, ref S[2187], (J.Zn(p_559, ref S[2186]) + (((ez_575 / ed_576) * v_577) * J.N(dt_557))));
_ = J.Set(p_559, N.y, ref S[2192], (J.Yn(p_559, ref S[2188]) + ((((floor_563 + J.Gn(self, N.hover, ref S[2189])) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2190])) * 2d)) * 0.4d)) - J.Yn(p_559, ref S[2191])) * Lib.Min(1d, (J.N(dt_557) * 3d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2195]), N.rotation, ref S[2196]), N.y, ref S[2197], Lib.Atan2((seen_571 ? dx_564 : ex_574), (seen_571 ? dz_565 : ez_575)));
if (((seen_571 && (d_566 < 10d)) && (J.Gn(self, N.mt, ref S[2199]) <= 0d))) { _ = J.Set(self, N.mode, ref S[2200], "aim");
_ = J.Set(self, N.mt, ref S[2201], 0.65d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2202]), (Val)("aim"))) { _ = J.Set(p_559, N.y, ref S[2204], (J.Yn(p_559, ref S[2203]) + (1.4d * J.N(dt_557))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2207]), N.rotation, ref S[2208]), N.y, ref S[2209], Lib.Atan2(dx_564, dz_565));
_ = J.Set(self, N.hitT, ref S[2210], 0.05d);
if ((J.Gn(self, N.mt, ref S[2212]) <= 0d)) { _ = J.M(J.M(J.M(J.Get(self, N.dive, ref S[2213]), N.set, ref S[2214], (J.Xn(J.Get(pl_560, N.pos, ref S[2215]), ref S[2216]) - J.Xn(p_559, ref S[2217])), ((J.Yn(J.Get(pl_560, N.pos, ref S[2218]), ref S[2219]) + 1d) - J.Yn(p_559, ref S[2220])), (J.Zn(J.Get(pl_560, N.pos, ref S[2221]), ref S[2222]) - J.Zn(p_559, ref S[2223]))), N.normalize, ref S[2224]), N.multiplyScalar, ref S[2225], (17d * sp_567));
_ = J.Set(self, N.mode, ref S[2226], "dive");
_ = J.Set(self, N.mt, ref S[2227], 1d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2228]), (Val)("dive"))) { _ = J.M(p_559, N.addScaledVector, ref S[2229], J.Get(self, N.dive, ref S[2230]), dt_557);
if ((J.Yn(p_559, ref S[2232]) < (floor_563 + 0.6d))) { _ = J.Set(p_559, N.y, ref S[2233], (floor_563 + 0.6d));
_ = J.Set(self, N.mt, ref S[2234], 0d);
}
if (((!J.T(J.Get(G_558, N.peace, ref S[2235])) && (Lib.Hypot(dx_564, dz_565) < 1.4d)) && (Math.Abs(((J.Yn(J.Get(pl_560, N.pos, ref S[2239]), ref S[2240]) + 1d) - J.Yn(p_559, ref S[2241]))) < 1.6d))) { _ = J.M(pl_560, N.hurt, ref S[2242], p_559, G_558);
_ = J.Set(self, N.mt, ref S[2243], 0d);
}
if (((J.Gn(self, N.mt, ref S[2245]) <= 0d) || J.T(lit_568))) { _ = J.Set(self, N.mode, ref S[2246], "rise");
_ = J.Set(self, N.mt, ref S[2247], 2.2d);
}
}



_ = J.M(self, N.pose, ref S[2248], dt_557);
return default(Val);
}
public static Val Gloomwing_85_pose(Val self) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[2249]), N.position, ref S[2250]), N.copy, ref S[2251], J.Get(self, N.pos, ref S[2252]));
_ = J.Set(J.Tmp(out Val t186, J.Get(J.Get(self, N.obj, ref S[2253]), N.position, ref S[2254])), N.y, ref S[2256], (J.Yn(t186, ref S[2255]) - 0.75d));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[2257]), N.material, ref S[2258]), N.emissive, ref S[2259]), N.setHex, ref S[2260], ((J.Gn(self, N.hitT, ref S[2262]) > 0d) ? 16777215d : 1576750d));
return default(Val);
}
public static Val Gloomwing_85_landed(Val self) { _ = J.Set(self, N.stun, ref S[2264], Lib.Max(J.Gn(self, N.stun, ref S[2263]), 3d));
_ = M_audio.sfx_20((Val)("land"), default(Val));
return default(Val);
}
public static Val Gloomwing_85_damage(Val self, Val n_578, Val from_579, Val G_580, Val knock_581, Val heavy_582) { Val r_583 = Gloomling_73_damage(self, n_578, from_579, G_580, knock_581, heavy_582);
if (!J.T(J.Get(self, N.dead, ref S[2265]))) { _ = J.Set(self, N.stun, ref S[2267], Lib.Max(J.Gn(self, N.stun, ref S[2266]), 1.2d));
}
return r_583;
}
public static Val Heart_92_ctor(Val self, Val pos_665, Val scene_666, Val p86_2) { Val scale_667 = J.Def(p86_2) ? p86_2 : (Val)(1d);
Val rk_673 = default(Val);
_ = J.Set(self, N.pos, ref S[2339], J.M(pos_665, N.clone, ref S[2338]));
_ = J.Set(self, N.ready, ref S[2340], false);
_ = J.Set(self, N.awake, ref S[2341], false);
_ = J.Set(self, N.t, ref S[2342], 0d);
_ = J.Set(self, N.wave, ref S[2343], 0d);
Val g_668 = (Val)new Three.Group();
_ = J.M(J.Get(g_668, N.position, ref S[2344]), N.copy, ref S[2345], pos_665);
_ = J.M(J.Get(g_668, N.scale, ref S[2346]), N.setScalar, ref S[2347], scale_667);
Val stone_669 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, 10130598d)));
Val dais_670 = (Val)new Three.Mesh(J.C(daisGeo_88), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L26, 11577786d, true))));
_ = J.Set(dais_670, N.receiveShadow, ref S[2348], true);
_ = J.M(g_668, N.add, ref S[2349], dais_670);
Val rm_671 = (Val)new Three.MeshBasicMaterial(J.O(L11, 3816533d));
Val ring_672 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(3.4d, 0.075d, 8d, 72d), rm_671);
_ = J.Set(J.Get(ring_672, N.rotation, ref S[2351]), N.x, ref S[2352], (Math.PI / 2d));
_ = J.Set(J.Get(ring_672, N.position, ref S[2354]), N.y, ref S[2355], 0.47d);
_ = J.M(g_668, N.add, ref S[2356], ring_672);
_ = J.Set(self, N.ring, ref S[2357], ring_672);
{ double i_674 = 0d;
for (; (i_674 < 3d); i_674++) { { double a_675 = (((i_674 / 3d) * 6.283d) + 0.5d);
Val m_676 = (Val)new Three.Mesh((Val)new Three.CapsuleGeometry(0.05d, 2d, 4d, 8d), rm_671);
_ = J.M(J.Get(m_676, N.rotation, ref S[2358]), N.set, ref S[2359], 0d, (-a_675), (Math.PI / 2d), "YXZ");
_ = J.M(J.Get(m_676, N.position, ref S[2360]), N.set, ref S[2361], (Lib.Cos(a_675) * 2.3d), 0.46d, (Lib.Sin(a_675) * 2.3d));
_ = J.M(g_668, N.add, ref S[2362], m_676);
} } }
_ = J.Set(self, N.mat, ref S[2363], M_shaders.shiny_9(J.O(L27, 3882844d, 1053215d, 0.18d, 0.15d)));
rk_673 = J.Set(self, N.rimK, ref S[2364], J.O(L28, 0d));
_ = J.Set(J.Get(self, N.mat, ref S[2373]), N.onBeforeCompile, ref S[2374], J.F1((_87, sh_677) => { _ = J.Set(J.Get(sh_677, N.uniforms, ref S[2367]), N.rimK, ref S[2368], rk_673);
_ = J.Set(sh_677, N.fragmentShader, ref S[2372], J.M(J.M(J.Get(sh_677, N.fragmentShader, ref S[2369]), N.replace, ref S[2370], "#include <common>", "#include <common>\nuniform float rimK;"), N.replace, ref S[2371], "#include <opaque_fragment>", "float gf = clamp(dot(normal, normalize(vViewPosition)), 0.0, 1.0); outgoingLight += mix(vec3(0.30, 0.34, 0.62), vec3(1.0, 0.62, 0.28), rimK) * (pow(1.0 - gf, 2.0) * 0.55 + 0.10 * smoothstep(0.75, 1.0, gf));\n#include <opaque_fragment>"));
return default(Val);
}));
_ = J.Set(J.Get(self, N.mat, ref S[2376]), N.customProgramCacheKey, ref S[2377], J.F0((_88) => (Val)("heartgem")));
_ = J.Set(self, N.crystal, ref S[2379], (Val)new Three.Mesh(J.C(gemGeo_89), J.Get(self, N.mat, ref S[2378])));
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2382]), N.position, ref S[2383]), N.y, ref S[2384], 5d);
_ = J.Set(J.Get(self, N.crystal, ref S[2386]), N.castShadow, ref S[2387], true);
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2390]), N.userData, ref S[2391]), N.crisp, ref S[2392], true);
_ = J.M(g_668, N.add, ref S[2393], J.Get(self, N.crystal, ref S[2394]));
_ = J.Set(self, N.shards, ref S[2395], J.A());
{ double i_678 = 0d;
for (; (i_678 < 5d); i_678++) { { Val s_679 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.35d, 0d), J.Get(self, N.mat, ref S[2396]));
_ = J.M(g_668, N.add, ref S[2397], s_679);
_ = J.M(J.Get(self, N.shards, ref S[2398]), N.push, ref S[2399], s_679);
} } }
_ = J.Set(self, N.glow, ref S[2400], M_fx.glowSprite_24((Val)(16765562d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[2403]), N.position, ref S[2404]), N.y, ref S[2405], 5d);
_ = J.M(g_668, N.add, ref S[2406], J.Get(self, N.glow, ref S[2407]));
_ = J.Set(self, N.runes, ref S[2408], J.A());
{ double i_680 = 0d;
for (; (i_680 < 3d); i_680++) { { double a_681 = (((i_680 / 3d) * 6.283d) + 0.5d);
Val st_682 = (Val)new Three.Mesh(J.C(steleGeo_90), stone_669);
_ = J.M(J.Get(st_682, N.position, ref S[2409]), N.set, ref S[2410], (Lib.Cos(a_681) * 4.3d), 0.35d, (Lib.Sin(a_681) * 4.3d));
_ = J.Set(J.Get(st_682, N.rotation, ref S[2412]), N.y, ref S[2413], (-a_681));
_ = J.Set(st_682, N.castShadow, ref S[2415], J.Set(st_682, N.receiveShadow, ref S[2414], true));
_ = J.M(g_668, N.add, ref S[2416], st_682);
Val m_683 = (Val)new Three.Mesh(J.C(glyphGeo_91, i_680), (Val)new Three.MeshBasicMaterial(J.O(L11, 2895428d)));
_ = J.M(J.Get(m_683, N.position, ref S[2417]), N.copy, ref S[2418], J.Get(st_682, N.position, ref S[2419]));
_ = J.Set(J.Get(m_683, N.rotation, ref S[2421]), N.y, ref S[2422], (-a_681));
_ = J.M(g_668, N.add, ref S[2423], m_683);
_ = J.M(J.Get(self, N.runes, ref S[2424]), N.push, ref S[2425], m_683);
} } }
_ = J.M(scene_666, N.add, ref S[2426], g_668);
_ = J.Set(self, N.obj, ref S[2427], g_668);
_ = J.M(M_world.colliders_155, N.push, ref S[2428], J.O(L12, J.X(pos_665, ref S[2429]), J.Z(pos_665, ref S[2430]), (1.2d * J.N(scale_667)), (J.Yn(pos_665, ref S[2431]) + (1.2d * J.N(scale_667)))));
return default(Val);
}
public static Val Heart_92_setProgress(Val self, Val n_684) { _ = J.M(J.Get(self, N.runes, ref S[2432]), N.forEach, ref S[2433], J.F2((_90, r_685, i_686) => J.M(J.Get(J.Get(r_685, N.material, ref S[2434]), N.color, ref S[2435]), N.set, ref S[2436], (J.Lt(i_686, n_684) ? 16761962d : 2895428d))));
if (((J.N(n_684) >= 3d) && !J.T(J.Get(self, N.ready, ref S[2437])))) { _ = J.Set(self, N.ready, ref S[2438], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.ring, ref S[2439]), N.material, ref S[2440]), N.color, ref S[2441]), N.set, ref S[2442], 16765562d);
}
return default(Val);
}
public static Val Heart_92_update(Val self, Val dt_687, Val G_688) { double lvl_689 = default(double);
_ = J.Set(self, N.t, ref S[2444], J.Add(J.Get(self, N.t, ref S[2443]), dt_687));
lvl_689 = (J.T(J.Get(self, N.awake, ref S[2445])) ? 1d : (J.T(J.Get(self, N.ready, ref S[2446])) ? (0.45d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2447])) * 3d)) * 0.15d)) : 0.03d));
_ = J.Set(J.Tmp(out Val t203, J.Get(J.Get(self, N.crystal, ref S[2448]), N.rotation, ref S[2449])), N.y, ref S[2453], (J.Yn(t203, ref S[2450]) + (J.N(dt_687) * (J.T(J.Get(self, N.awake, ref S[2451])) ? 0.9d : (J.T(J.Get(self, N.ready, ref S[2452])) ? 0.5d : 0.12d)))));
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2457]), N.position, ref S[2458]), N.y, ref S[2459], (5d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2456])) * 1.3d)) * 0.3d)));
_ = J.Set(J.Get(self, N.rimK, ref S[2461]), N.value, ref S[2462], Lib.Min(1d, (lvl_689 * 1.6d)));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2463]), N.emissive, ref S[2464]), N.setRGB, ref S[2465], ((1d * lvl_689) * 1.6d), ((0.62d * lvl_689) * 1.6d), ((0.3d * lvl_689) * 1.6d));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2466]), N.color, ref S[2467]), N.setHex, ref S[2468], (J.T(J.Get(self, N.awake, ref S[2469])) ? 16767392d : (J.T(J.Get(self, N.ready, ref S[2470])) ? 9075340d : 3882844d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[2471]), N.scale, ref S[2472]), N.setScalar, ref S[2473], ((lvl_689 > 0.1d) ? ((7d + (lvl_689 * 12d)) + Lib.Sin((J.N(J.Get(self, N.t, ref S[2474])) * 2d))) : 0.01d));
_ = J.M(J.Get(self, N.shards, ref S[2475]), N.forEach, ref S[2476], J.F2((_92, s_690, i_691) => { double a_692 = ((J.N(J.Get(self, N.t, ref S[2477])) * (0.5d + lvl_689)) + (J.N(i_691) * 1.256d));
_ = J.M(J.Get(s_690, N.position, ref S[2478]), N.set, ref S[2479], (Lib.Cos(a_692) * 2.6d), (5d + (Lib.Sin(J.N(J.Add((Val)((a_692 * 1.7d)), i_691))) * 1.2d)), (Lib.Sin(a_692) * 2.6d));
_ = J.M(J.Get(s_690, N.rotation, ref S[2480]), N.set, ref S[2481], a_692, (a_692 * 1.3d), 0d);
return default(Val);
}));
if (((J.T(J.Get(self, N.ready, ref S[2482])) || J.T(J.Get(self, N.awake, ref S[2483]))) && (Lib.Random() < (J.N(dt_687) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[2484], (J.Xn(J.Get(self, N.pos, ref S[2485]), ref S[2486]) + ((Lib.Random() - 0.5d) * 6d)), (J.Yn(J.Get(self, N.pos, ref S[2487]), ref S[2488]) + 0.5d), (J.Zn(J.Get(self, N.pos, ref S[2489]), ref S[2490]) + ((Lib.Random() - 0.5d) * 6d))), J.O(L7, 0d, (1.5d + (Lib.Random() * 2d)), 0d), J.O(L14, 16765562d, 1.6d, 0.3d, 0.2d));
}
return default(Val);
}
public static Val Keeper_93_ctor(Val self, Val who_693, Val pos_694, Val scene_695) { Val L_696 = M_cast.looks_33(who_693);
Val p_697 = J.Set(self, N.person, ref S[2491], J.New((Val)M_cast.Person_23, L_696));
_ = J.Set(self, N.pos, ref S[2493], J.M(pos_694, N.clone, ref S[2492]));
_ = J.Set(self, N.model, ref S[2495], J.Get(p_697, N.scene, ref S[2494]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[2496]), N.scale, ref S[2497]), N.setScalar, ref S[2498], (J.T(out double t206, J.Gn(L_696, N.scale, ref S[2499])) ? t206 : 0.84d));
_ = J.M(J.Get(J.Get(self, N.model, ref S[2500]), N.position, ref S[2501]), N.copy, ref S[2502], pos_694);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[2505]), N.rotation, ref S[2506]), N.y, ref S[2507], 0.6d);
_ = J.Set(self, N.mixer, ref S[2509], (Val)new Three.AnimationMixer(J.Get(self, N.model, ref S[2508])));
Val act_698(string n_699) { Val c_700 = J.M(M_cast.animations_24(), N.find, ref S[2510], J.F1((_95, a_701) => (Val)(J.Eq(J.Get(a_701, N.name, ref S[2511]), (Val)(n_699)))));
return (J.T(out Val t208, c_700) ? J.M(J.Get(self, N.mixer, ref S[2512]), N.clipAction, ref S[2513], c_700) : t208);
}
_ = J.Set(self, N.idle, ref S[2514], act_698("Idle"));
_ = J.Set(self, N.cheer, ref S[2515], act_698("Cheer"));
if (J.NN(out Val t209, J.Get(self, N.idle, ref S[2516]))) { _ = J.M(t209, N.play, ref S[2517]); }
_ = J.M(J.Get(self, N.mixer, ref S[2518]), N.setTime, ref S[2519], (Lib.Random() * 2d));
_ = J.Set(self, N.cheerT, ref S[2520], 0d);
_ = J.Set(self, N.met, ref S[2521], false);
if (J.T(J.Get(L_696, N.staff, ref S[2522]))) { _ = J.Set(self, N.staff, ref S[2524], M_hero.makeStaff_19(J.Get(L_696, N.staff, ref S[2523])));
_ = J.M(J.Get(J.Get(p_697, N.b, ref S[2525]), N.handslotr, ref S[2526]), N.add, ref S[2527], J.Get(self, N.staff, ref S[2528]));
_ = J.Set(self, N.flame, ref S[2529], J.New((Val)M_hero.Flame_20, 16760928d));
_ = J.M(scene_695, N.add, ref S[2530], J.Get(J.Get(self, N.flame, ref S[2531]), N.g, ref S[2532]));
_ = J.Set(J.Get(J.Get(J.Get(self, N.flame, ref S[2536]), N.g, ref S[2537]), N.userData, ref S[2538]), N.global, ref S[2539], false);
_ = J.M(J.Get(J.Get(J.Get(self, N.flame, ref S[2540]), N.g, ref S[2541]), N.position, ref S[2542]), N.copy, ref S[2543], pos_694);
}
_ = J.M(scene_695, N.add, ref S[2544], J.Get(self, N.model, ref S[2545]));
_ = J.M(M_world.colliders_155, N.push, ref S[2546], J.O(L12, J.X(pos_694, ref S[2547]), J.Z(pos_694, ref S[2548]), 0.6d, (J.Yn(pos_694, ref S[2549]) + 2d)));
return default(Val);
}
public static Val Keeper_93_greet(Val self) { if ((!J.T(J.Get(self, N.cheer, ref S[2550])) || (J.Gn(self, N.cheerT, ref S[2552]) > 0d))) { return default(Val);
}
_ = J.Set(self, N.cheerT, ref S[2556], Lib.Min(1.6d, J.Gn(J.M(J.Get(self, N.cheer, ref S[2553]), N.getClip, ref S[2554]), N.duration, ref S[2555])));
_ = J.M(J.M(J.Get(self, N.cheer, ref S[2557]), N.reset, ref S[2558]), N.setLoop, ref S[2559], Three.LoopOnce, 1d);
_ = J.Set(J.Get(self, N.cheer, ref S[2561]), N.clampWhenFinished, ref S[2562], true);
_ = J.M(J.M(J.Get(self, N.cheer, ref S[2563]), N.crossFadeFrom, ref S[2564], J.Get(self, N.idle, ref S[2565]), 0.2d, false), N.play, ref S[2566]);
return default(Val);
}
public static Val Keeper_93_update(Val self, Val dt_702, Val G_703) { double dx_704 = (J.Xn(J.Get(J.Get(G_703, N.player, ref S[2567]), N.pos, ref S[2568]), ref S[2569]) - J.Xn(J.Get(self, N.pos, ref S[2570]), ref S[2571]));
double dz_705 = (J.Zn(J.Get(J.Get(G_703, N.player, ref S[2572]), N.pos, ref S[2573]), ref S[2574]) - J.Zn(J.Get(self, N.pos, ref S[2575]), ref S[2576]));
double d_706 = Lib.Hypot(dx_704, dz_705, (J.Yn(J.Get(J.Get(G_703, N.player, ref S[2577]), N.pos, ref S[2578]), ref S[2579]) - J.Yn(J.Get(self, N.pos, ref S[2580]), ref S[2581])));
if ((d_706 > 70d)) { _ = J.Set(self, N.met, ref S[2582], false);
return default(Val);
}
_ = J.M(J.Get(self, N.mixer, ref S[2583]), N.update, ref S[2584], dt_702);
if ((d_706 < 9d)) { double dd_708 = (Lib.Atan2(dx_704, dz_705) - J.Yn(J.Get(J.Get(self, N.model, ref S[2585]), N.rotation, ref S[2586]), ref S[2587]));
_ = (dd_708 = Lib.Atan2(Lib.Sin(dd_708), Lib.Cos(dd_708)));
_ = J.Set(J.Tmp(out Val t212, J.Get(J.Get(self, N.model, ref S[2588]), N.rotation, ref S[2589])), N.y, ref S[2591], (J.Yn(t212, ref S[2590]) + (dd_708 * Lib.Min(1d, (J.N(dt_702) * 4d)))));
}
if (((d_706 < 6d) && !J.T(J.Get(self, N.met, ref S[2592])))) { _ = J.Set(self, N.met, ref S[2593], true);
_ = J.M(self, N.greet, ref S[2594]);
}
if (((J.Gn(self, N.cheerT, ref S[2596]) > 0d) && (J.Set(self, N.cheerT, ref S[2600], (J.Gn(self, N.cheerT, ref S[2599]) - J.N(dt_702))) <= 0d))) { _ = J.M(J.M(J.Get(self, N.idle, ref S[2601]), N.reset, ref S[2602]), N.play, ref S[2603]);
_ = J.M(J.Get(self, N.idle, ref S[2604]), N.crossFadeFrom, ref S[2605], J.Get(self, N.cheer, ref S[2606]), 0.3d, false);
}
Val p_707 = J.Get(self, N.person, ref S[2607]);
_ = J.Set(p_707, N.joy, ref S[2610], (J.Gn(p_707, N.joy, ref S[2608]) + ((((d_706 < 5d) ? 0.6d : 0d) - J.Gn(p_707, N.joy, ref S[2609])) * Lib.Min(1d, (J.N(dt_702) * 3d)))));
_ = J.M(p_707, N.update, ref S[2611], dt_702);
if (J.T(J.Get(self, N.staff, ref S[2612]))) { Val S_709 = J.Get(self, N.staff, ref S[2613]);
Val sl_710 = J.Get(S_709, N.parent, ref S[2614]);
double k_711 = ((J.Gn(self, N.cheerT, ref S[2616]) > 0d) ? 0d : 1d);
_ = J.Set(self, N.sw, ref S[2619], J.Add((J.NN(out Val t213, J.Get(self, N.sw, ref S[2617])) ? t213 : (Val)(1d)), (Val)(((k_711 - J.N((J.NN(out Val t214, J.Get(self, N.sw, ref S[2618])) ? t214 : (Val)(1d)))) * Lib.Min(1d, (J.N(dt_702) * 8d))))));
_ = J.M(J.Get(self, N.model, ref S[2620]), N.updateWorldMatrix, ref S[2621], true, true);
_ = J.M(J.M(sl_710, N.getWorldQuaternion, ref S[2622], kq1_94), N.invert, ref S[2623]);
_ = J.M(J.Get(self, N.model, ref S[2624]), N.getWorldQuaternion, ref S[2625], kq2_95);
_ = J.M(J.M(kq1_94, N.multiply, ref S[2626], kq2_95), N.multiply, ref S[2627], J.M(kq2_95, N.setFromEuler, ref S[2628], J.M(ke_97, N.set, ref S[2629], 0.05d, 0.2d, 0.1d, "YXZ")));
_ = J.M(J.Get(S_709, N.quaternion, ref S[2630]), N.slerpQuaternions, ref S[2631], kq3_96, kq1_94, J.Get(self, N.sw, ref S[2632]));
double h_712 = J.Yn(J.M(J.Get(self, N.model, ref S[2633]), N.worldToLocal, ref S[2634], J.M(sl_710, N.getWorldPosition, ref S[2635], kv_98)), ref S[2636]);
_ = J.M(J.M(J.Get(S_709, N.position, ref S[2637]), N.set, ref S[2638], 0d, (J.N(J.Get(self, N.sw, ref S[2639])) * (0.87d - h_712)), 0d), N.applyQuaternion, ref S[2640], J.Get(S_709, N.quaternion, ref S[2641]));
_ = J.M(S_709, N.updateMatrixWorld, ref S[2642], true);
_ = J.M(S_709, N.localToWorld, ref S[2643], J.M(J.Get(J.Get(J.Get(self, N.flame, ref S[2644]), N.g, ref S[2645]), N.position, ref S[2646]), N.copy, ref S[2647], J.Get(J.Get(S_709, N.userData, ref S[2648]), N.top, ref S[2649])));
_ = J.M(J.Get(self, N.flame, ref S[2650]), N.update, ref S[2651], J.Get(G_703, N.time, ref S[2652]), 1.2d);
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[2657]), N.g, ref S[2658]), N.visible, ref S[2659], J.Get(J.Get(self, N.model, ref S[2655]), N.visible, ref S[2656]));
}
return default(Val);
}
public static Val beacon_35(double color_100) { Val m_101 = (Val)new Three.Mesh(beaconGeo_34, (Val)new Three.MeshBasicMaterial(J.O(L29, color_100, true, 0.1d, Three.AdditiveBlending, false, Three.DoubleSide, false)));
_ = J.Set(m_101, N.renderOrder, ref S[2660], 18d);
return m_101;
}
public static Val wispShape_37(Val kind_102) { if (J.T(J.GetK(wispGeo_36, kind_102))) { return J.GetK(wispGeo_36, kind_102);
}
Val lathe_103(Val pts_107, double n_108) => (Val)new Three.LatheGeometry(J.M(J.M((Val)new Three.SplineCurve(J.M(pts_107, N.map, ref S[2661], J.F1((_101, p101_0) => { Val x_109 = J.At(p101_0, 0d);
Val y_110 = J.At(p101_0, 1d);
return (Val)new Three.Vector2(x_109, y_110); }))), N.getPoints, ref S[2662], 26d), N.map, ref S[2663], J.F1((_102, v_111) => (Val)new Three.Vector2(Lib.Max(0.0005d, J.Xn(v_111, ref S[2664])), J.Y(v_111, ref S[2665])))), n_108);
Val bend_104(Val g_112, Val f_113) { Val p_114 = J.Get(J.Get(g_112, N.attributes, ref S[2666]), N.position, ref S[2667]);
{ double i_115 = 0d;
for (; (i_115 < J.N(J.Get(p_114, N.count, ref S[2669]))); i_115++) { { Val t216 = J.C(f_113, J.M(p_114, N.getX, ref S[2670], i_115), J.M(p_114, N.getY, ref S[2671], i_115), J.M(p_114, N.getZ, ref S[2672], i_115));
Val x_116 = J.At(t216, 0d);
Val y_117 = J.At(t216, 1d);
Val z_118 = J.At(t216, 2d);
_ = J.M(p_114, N.setXYZ, ref S[2673], i_115, x_116, y_117, z_118);
} } }
_ = J.M(g_112, N.computeVertexNormals, ref S[2674]);
return g_112;
}
Val body_105 = default(Val);
Val extra_106 = Val.Null;
if (J.Eq(kind_102, (Val)("ember"))) { _ = (body_105 = bend_104(lathe_103(J.A(J.A(0d, (-0.44d)), J.A(0.24d, (-0.4d)), J.A(0.4d, (-0.2d)), J.A(0.41d, 0.02d), J.A(0.3d, 0.26d), J.A(0.15d, 0.48d), J.A(0.05d, 0.66d), J.A(0d, 0.76d)), 28d), J.F3((_104, x_119, y_120, z_121) => { double a_122 = Lib.Atan2(J.N(z_121), J.N(x_119));
double t_123 = Lib.Max(0d, (J.N(y_120) - 0.05d));
double k_124 = (1d + ((0.12d * Lib.Cos((a_122 * 5d))) * Lib.Min(1d, (t_123 * 3d))));
return J.A(((J.N(x_119) * k_124) + ((t_123 * t_123) * 0.42d)), y_120, ((J.N(z_121) * k_124) - ((t_123 * t_123) * 0.12d)));
})));
} else if (J.Eq(kind_102, (Val)("gale"))) { _ = (body_105 = bend_104(lathe_103(J.A(J.A(0d, (-0.36d)), J.A(0.25d, (-0.33d)), J.A(0.4d, (-0.14d)), J.A(0.4d, 0.08d), J.A(0.27d, 0.28d), J.A(0.1d, 0.36d), J.A(0d, 0.37d)), 28d), J.F3((_105, x_126, y_127, z_128) => { double a_129 = Lib.Atan2(J.N(z_128), J.N(x_126));
double k_130 = (1d + (0.05d * Lib.Sin(((a_129 * 1d) + (J.N(y_127) * 16d)))));
return J.A((J.N(x_126) * k_130), y_127, (J.N(z_128) * k_130));
})));
Val pts_125 = J.A();
{ double i_131 = 0d;
for (; (i_131 <= 26d); i_131++) { { double t_132 = (i_131 / 26d);
double a_133 = (t_132 * 7.4d);
double r_134 = (0.34d * (1d - (t_132 * 0.78d)));
_ = J.M(pts_125, N.push, ref S[2675], (Val)new Three.Vector3((((Lib.Cos(a_133) * r_134) + 0.02d) - (0.24d * (1d - t_132))), ((0.36d + ((Lib.Sin(a_133) * r_134) * 0.75d)) + 0.1d), (-0.05d)));
} } }
_ = (extra_106 = (Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(pts_125), 48d, 0.055d, 8d));
} else if (J.Eq(kind_102, (Val)("terra"))) { _ = (body_105 = bend_104((Val)new Three.SphereGeometry(0.42d, 32d, 22d), J.F3((_106, x_137, y_138, z_139) => { double n_140 = (((Lib.Sin(((J.N(x_137) * 7d) + 1d)) * Lib.Sin((J.N(y_138) * 6d))) * Lib.Sin(((J.N(z_139) * 7d) + 2d))) * 0.05d);
double k_141 = (0.95d + n_140);
return J.A(((J.N(x_137) * k_141) * 1.06d), Lib.Max((-0.33d), ((J.N(y_138) * 0.92d) * k_141)), (J.N(z_139) * k_141));
})));
Val leaf_135(double rz_142, double l_143) { Val g_144 = (Val)new Three.SphereGeometry(1d, 12d, 8d);
_ = J.M(g_144, N.scale, ref S[2676], (0.1d * l_143), (0.25d * l_143), 0.03d);
_ = J.M(g_144, N.translate, ref S[2677], 0d, (0.25d * l_143), 0d);
_ = J.M(g_144, N.rotateZ, ref S[2678], rz_142);
_ = J.M(g_144, N.translate, ref S[2679], 0d, 0.46d, 0d);
return g_144;
}
Val st_136 = J.M((Val)new Three.CylinderGeometry(0.02d, 0.03d, 0.2d, 6d), N.translate, ref S[2680], 0d, 0.42d, 0d);
_ = (extra_106 = J.A(leaf_135(0.75d, 1d), leaf_135((-0.65d), 0.85d), st_136));
} else { _ = (body_105 = bend_104(lathe_103(J.A(J.A(0d, (-0.42d)), J.A(0.26d, (-0.38d)), J.A(0.42d, (-0.18d)), J.A(0.4d, 0.06d), J.A(0.24d, 0.32d), J.A(0.1d, 0.52d), J.A(0.02d, 0.68d), J.A(0d, 0.72d)), 28d), J.F3((_108, x_145, y_146, z_147) => { double t_148 = Lib.Max(0d, (J.N(y_146) - 0.2d));
return J.A((J.N(x_145) - ((t_148 * t_148) * 0.5d)), y_146, z_147);
})));
}


return J.SetK(wispGeo_36, kind_102, J.O(L30, body_105, (J.T(out Val t217, extra_106) ? (J.T(Lib.Array_isArray(extra_106)) ? extra_106 : J.A(extra_106)) : t217)));
}
public static Val wispMat_38(Val hex_149, Val p109_1) { Val o_150 = J.Def(p109_1) ? p109_1 : (Val)J.O0();
Val m_151 = (Val)new Three.ShaderMaterial(J.O(L31, true, Three.FrontSide, J.O(L32, J.O(L28, (Val)new Three.Color(hex_149)), J.O(L28, (Val)new Three.Color((J.NN(out Val t218, J.Get(o_150, N.dark, ref S[2681])) ? t218 : hex_149))), J.O(L28, (Val)new Three.Color((J.NN(out Val t219, J.Get(o_150, N.hot, ref S[2682])) ? t219 : (Val)(16777215d)))), J.O(L28, (J.NN(out Val t220, J.Get(o_150, N.k, ref S[2683])) ? t220 : (Val)(0.6d))), J.O(L28, 1d), J.O(L28, 0d), J.O(L28, 0d), J.O(L28, (J.NN(out Val t221, J.Get(o_150, N.wob, ref S[2684])) ? t221 : (Val)(0d)))), "uniform float t, wob; varying vec3 vN, vV; varying float vY; void main() { vec3 p = position; float h = max(0.0, p.y); p.x += sin(t * 7.0 + p.y * 7.0) * wob * h; p.z += cos(t * 5.6 + p.y * 6.0) * wob * h * 0.7; vY = position.y; vN = normalize(normalMatrix * normal); vec4 mv = modelViewMatrix * vec4(p, 1.0); vV = normalize(-mv.xyz); gl_Position = projectionMatrix * mv; }", J.M((Val)("uniform vec3 c, d, hot; uniform float k, op, flash; varying vec3 vN, vV; varying float vY; void main() { vec3 n = normalize(vN); float up = n.y * 0.5 + 0.5, f = max(0.0, dot(n, vV)); vec3 col = mix(d, c, smoothstep(0.05, 0.85, up * 0.7 + f * 0.35)); col = mix(col, hot, k * smoothstep(0.35, 1.0, f) * smoothstep(0.35, -0.3, vY)); col += hot * pow(1.0 - f, 2.5) * 0.35; col += vec3(0.85) * pow(max(0.0, dot(n, normalize(vec3(-0.35, 0.75, 0.55)))), 26.0) * 0.45; col = mix(col, vec3(1.0), flash * 0.45); gl_FragColor = vec4(col, op); #include <tonemapping_fragment>\n#include <colorspace_fragment>\n }"), N.replace, ref S[2685], " #include <tone", "\n#include <tone")));
return m_151;
}
public static Val eyeM_42() => (Val)new Three.MeshBasicMaterial(J.O(L33, 2760752d, true, false));
public static Val glintM_43() => (Val)new Three.MeshBasicMaterial(J.O(L33, 16777215d, true, false));
public static Val blushM_44(double c_152) => (Val)new Three.MeshBasicMaterial(J.O(L34, c_152, true, 0.5d, false, false));
public static Val calm_49(Val G_153, Val dt_154) { Val pl_155 = default(Val);
if (J.Eq(J.Get(rest_48, N.at, ref S[2686]), J.Get(G_153, N.time, ref S[2687]))) { return J.Get(rest_48, N.t, ref S[2688]);
}
_ = J.Set(rest_48, N.at, ref S[2690], J.Get(G_153, N.time, ref S[2689]));
pl_155 = J.Get(G_153, N.player, ref S[2691]);
Val c_156 = (J.NN(out Val t222, J.Get(G_153, N.camPos, ref S[2692])) ? t222 : J.Get(pl_155, N.pos, ref S[2693]));
double yaw_157 = Lib.Atan2((J.Xn(c_156, ref S[2694]) - J.Xn(J.Get(pl_155, N.pos, ref S[2695]), ref S[2696])), (J.Zn(c_156, ref S[2697]) - J.Zn(J.Get(pl_155, N.pos, ref S[2698]), ref S[2699])));
double turn_158 = Math.Abs(Lib.Atan2(Lib.Sin((yaw_157 - J.Gn(rest_48, N.yaw, ref S[2700]))), Lib.Cos((yaw_157 - J.Gn(rest_48, N.yaw, ref S[2701])))));
_ = J.Set(rest_48, N.yaw, ref S[2702], yaw_157);
Val quiet_159 = (J.T(out Val t223, (J.T(out Val t224, (J.T(out Val t225, (J.T(out Val t226, (J.T(out Val t227, J.Get(pl_155, N.grounded, ref S[2703])) ? (Val)((Lib.Hypot(J.Xn(J.Get(pl_155, N.vel, ref S[2708]), ref S[2709]), J.Zn(J.Get(pl_155, N.vel, ref S[2710]), ref S[2711])) < 0.4d)) : t227)) ? (Val)((turn_158 < (J.N(dt_154) * 0.35d))) : t226)) ? (Val)(!J.T(J.Get(G_153, N.hang, ref S[2712]))) : t225)) ? (Val)(!J.T((J.NN(out Val t228, J.Get(G_153, N.ray, ref S[2713])) ? J.Get(t228, N.riding, ref S[2714]) : default(Val)))) : t224)) ? (Val)(!J.T(J.M(J.Get(G_153, N.gloomlings, ref S[2715]), N.some, ref S[2716], J.F1((_114, g_160) => (Val)((!J.T(J.Get(g_160, N.dead, ref S[2717])) && (J.N(J.M(J.Get(g_160, N.pos, ref S[2721]), N.distanceTo, ref S[2722], J.Get(pl_155, N.pos, ref S[2723]))) < 14d))))))) : t223);
_ = J.Set(rest_48, N.t, ref S[2725], (J.T(quiet_159) ? J.Add(J.Get(rest_48, N.t, ref S[2724]), dt_154) : (Val)(0d)));
return J.Get(rest_48, N.t, ref S[2726]);
}
public static Val sparkTexture_56() { Val c_289 = J.M(Lib.g_document, N.createElement, ref S[2727], "canvas");
_ = J.Set(c_289, N.width, ref S[2729], J.Set(c_289, N.height, ref S[2728], 64d));
Val x_290 = J.M(c_289, N.getContext, ref S[2730], "2d");
Val gr_291 = J.M(x_290, N.createRadialGradient, ref S[2731], 32d, 30d, 2d, 32d, 32d, 28d);
_ = J.M(gr_291, N.addColorStop, ref S[2732], 0d, "#fff");
_ = J.M(gr_291, N.addColorStop, ref S[2733], 0.5d, "#ffd0ea");
_ = J.M(gr_291, N.addColorStop, ref S[2734], 1d, "rgba(255,200,230,0)");
_ = J.Set(x_290, N.fillStyle, ref S[2735], gr_291);
_ = J.M(x_290, N.beginPath, ref S[2736]);
_ = J.M(x_290, N.arc, ref S[2737], 32d, 32d, 29d, 0d, 7d);
_ = J.M(x_290, N.fill, ref S[2738]);
_ = J.Set(x_290, N.fillStyle, ref S[2739], "#3a2a40");
{ Arr t230 = (kept87 ??= J.It(J.A(24d, 40d))); for (int it230 = 0; it230 < t230.n; it230++) { Val ex_293 = t230.a[it230];
{ _ = J.M(x_290, N.beginPath, ref S[2740]);
_ = J.M(x_290, N.arc, ref S[2741], ex_293, 31d, 3.4d, 0d, 7d);
_ = J.M(x_290, N.fill, ref S[2742]);
} } }
Val t_292 = (Val)new Three.CanvasTexture(c_289);
_ = J.Set(t_292, N.colorSpace, ref S[2743], Three.SRGBColorSpace);
return t_292;
}
public static Val gloomMat_62(Val p116_0) { Val o_349 = J.Def(p116_0) ? p116_0 : (Val)J.O0();
Val rim_351 = default(Val);
Val m_350 = (Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, 2366262d).Put(N.emissive, 1576750d).Spread(o_349));
rim_351 = (Val)new Three.Color((J.NN(out Val t231, J.Get(o_349, N.rim, ref S[2744])) ? J.N(t231) : 9399551d));
_ = J.Delete(m_350, "rim");
_ = J.Set(m_350, N.onBeforeCompile, ref S[2752], J.F1((_117, sh_352) => { _ = J.Set(J.Get(sh_352, N.uniforms, ref S[2746]), N.uRim, ref S[2747], J.O(L28, rim_351));
_ = J.Set(sh_352, N.fragmentShader, ref S[2751], J.M(J.M(J.Get(sh_352, N.fragmentShader, ref S[2748]), N.replace, ref S[2749], "#include <common>", "#include <common>\nuniform vec3 uRim;"), N.replace, ref S[2750], "#include <opaque_fragment>", "float rimF = 1.0 - clamp(dot(normalize(vNormal) * (gl_FrontFacing ? 1.0 : -1.0), normalize(vViewPosition)), 0.0, 1.0); outgoingLight += uRim * (pow(rimF, 2.6) * 0.75 + pow(rimF, 9.0) * 0.6);\n#include <opaque_fragment>"));
return default(Val);
}));
_ = J.Set(m_350, N.customProgramCacheKey, ref S[2753], J.F0((_118) => (Val)("gloom")));
return m_350;
}
public static Val sootGeo_63(double r_353, Val tufts_354, double flat_355) { Val g_356 = (Val)new Three.SphereGeometry(r_353, 40d, 28d);
Val p_357 = J.Get(J.Get(g_356, N.attributes, ref S[2754]), N.position, ref S[2755]);
Val v_358 = (Val)new Three.Vector3();
Val d_359 = (Val)new Three.Vector3();
Val o_360 = (Val)new Three.Vector3();
{ double i_362 = 0d;
for (; (i_362 < J.N(J.Get(p_357, N.count, ref S[2757]))); i_362++) { { _ = J.M(v_358, N.fromBufferAttribute, ref S[2758], p_357, i_362);
Val n_363 = J.M(J.M(o_360, N.copy, ref S[2759], v_358), N.divideScalar, ref S[2760], r_353);
double y0_364 = J.Yn(v_358, ref S[2761]);
if ((J.Yn(v_358, ref S[2763]) < 0d)) { _ = J.Set(v_358, N.y, ref S[2765], (J.Yn(v_358, ref S[2764]) * flat_355));
}
double bump_365 = (((Lib.Sin(((J.Xn(n_363, ref S[2766]) * 5d) + 1d)) * Lib.Sin(((J.Zn(n_363, ref S[2767]) * 5d) + 2d))) * 0.03d) * r_353);
_ = J.M(v_358, N.addScaledVector, ref S[2768], n_363, bump_365);
{ Arr t233 = J.It(tufts_354); for (int it233 = 0; it233 < t233.n; it233++) { Val a_366 = J.At(t233.a[it233], 0d);
Val out_367 = J.At(t233.a[it233], 1d);
Val len_368 = J.At(t233.a[it233], 2d);
Val w_369 = J.At(t233.a[it233], 3d);
{ _ = J.M(d_359, N.set, ref S[2769], (Lib.Cos(J.N(a_366)) * Lib.Sin(J.N(out_367))), Lib.Cos(J.N(out_367)), (Lib.Sin(J.N(a_366)) * Lib.Sin(J.N(out_367))));
double k_370 = Lib.Max(0d, (1d - (Math.Acos(Lib.Max((-1d), Lib.Min(1d, J.N(J.M(n_363, N.dot, ref S[2770], d_359))))) / J.N(w_369))));
double h_371 = ((((k_370 * k_370) * (3d - (2d * k_370))) * k_370) * J.N(len_368));
_ = J.M(v_358, N.addScaledVector, ref S[2771], d_359, h_371);
_ = J.Set(v_358, N.z, ref S[2773], (J.Zn(v_358, ref S[2772]) - (((h_371 * h_371) * 0.55d) / r_353)));
_ = J.Set(v_358, N.x, ref S[2775], (J.Xn(v_358, ref S[2774]) + ((((Lib.Sin(J.N(a_366)) * h_371) * h_371) * 0.25d) / r_353)));
} } }
_ = J.M(p_357, N.setXYZ, ref S[2776], i_362, J.X(v_358, ref S[2777]), J.Y(v_358, ref S[2778]), J.Z(v_358, ref S[2779]));
} } }
_ = J.M(g_356, N.computeVertexNormals, ref S[2780]);
Val n_361 = J.Get(J.Get(g_356, N.attributes, ref S[2781]), N.normal, ref S[2782]);
{ double y_372 = 0d;
for (; (y_372 <= 28d); y_372++) { { double a_373 = (y_372 * 41d);
double b_374 = (a_373 + 40d);
_ = J.M(J.M(J.M(v_358, N.fromBufferAttribute, ref S[2783], n_361, a_373), N.add, ref S[2784], J.M(d_359, N.fromBufferAttribute, ref S[2785], n_361, b_374)), N.normalize, ref S[2786]);
_ = J.M(n_361, N.setXYZ, ref S[2787], a_373, J.X(v_358, ref S[2788]), J.Y(v_358, ref S[2789]), J.Z(v_358, ref S[2790]));
_ = J.M(n_361, N.setXYZ, ref S[2791], b_374, J.X(v_358, ref S[2792]), J.Y(v_358, ref S[2793]), J.Z(v_358, ref S[2794]));
} } }
return g_356;
}
public static Val sulkEye_64(double r_375, Val s_376, double lid_377, double slant_378) { Val g_379 = (Val)new Three.SphereGeometry(r_375, 18d, 14d);
Val p_380 = J.Get(J.Get(g_379, N.attributes, ref S[2795]), N.position, ref S[2796]);
{ double i_381 = 0d;
for (; (i_381 < J.N(J.Get(p_380, N.count, ref S[2798]))); i_381++) { { double x_382 = J.N(J.M(p_380, N.getX, ref S[2799], i_381));
double top_383 = ((r_375 * lid_377) + ((x_382 * J.N(s_376)) * slant_378));
double y_384 = (J.N(J.M(p_380, N.getY, ref S[2800], i_381)) * 1.15d);
if ((y_384 > top_383)) { _ = (y_384 = top_383);
}
_ = J.M(p_380, N.setXYZ, ref S[2801], i_381, x_382, y_384, (J.N(J.M(p_380, N.getZ, ref S[2802], i_381)) * 0.45d));
} } }
_ = J.M(g_379, N.computeVertexNormals, ref S[2803]);
return g_379;
}
public static Val iceMat_72() => (J.NN(ice0_71) ? ice0_71 : (ice0_71 = M_shaders.shiny_9(J.O(L35, 13955583d, 4159664d, 0.6d, 0.15d, true, 0.6d, true))));
public static Val shellGeo_81() { if (J.T(shellG_80)) { return shellG_80;
}
Val g_504 = (Val)new Three.SphereGeometry(0.95d, 70d, 30d, 0d, (Math.PI * 2d), 0d, 1.72d);
Val p_505 = J.Get(J.Get(g_504, N.attributes, ref S[2804]), N.position, ref S[2805]);
Val c_506 = Lib.New_Float32Array((J.N(J.Get(p_505, N.count, ref S[2806])) * 3d));
Val v_507 = (Val)new Three.Vector3();
{ double i_508 = 0d;
for (; (i_508 < J.N(J.Get(p_505, N.count, ref S[2808]))); i_508++) { { _ = J.M(v_507, N.fromBufferAttribute, ref S[2809], p_505, i_508);
double th_509 = Math.Acos(Lib.Min(1d, (J.Yn(v_507, ref S[2810]) / 0.95d)));
double a_510 = Lib.Atan2(J.Zn(v_507, ref S[2811]), J.Xn(v_507, ref S[2812]));
double row_511 = (th_509 / 0.52d);
double k_512 = Math.Floor(row_511);
Val n_513 = J.At(J.A(1d, 6d, 10d, 12d), Lib.Min(3d, k_512));
double u_514 = (Math.Abs((((((((a_510 / 6.2832d) * J.N(n_513)) + (k_512 * 0.5d)) % 1d) + 1d) % 1d) - 0.5d)) * 2d);
double w_515 = (Math.Abs(((row_511 - k_512) - 0.5d)) * 2d);
double e_516 = (J.T(k_512) ? Lib.Max(Math.Pow(u_514, 6d), Math.Pow(w_515, 5d)) : (Math.Pow(w_515, 5d) * ((row_511 > 0.5d) ? 1d : 0d)));
double q_517 = (1d - (0.55d * e_516));
_ = J.M(v_507, N.multiplyScalar, ref S[2813], (1d + (0.05d * (1d - e_516))));
_ = J.M(p_505, N.setXYZ, ref S[2814], i_508, J.X(v_507, ref S[2815]), J.Y(v_507, ref S[2816]), J.Z(v_507, ref S[2817]));
_ = J.SetK(c_506, (i_508 * 3d), J.SetK(c_506, ((i_508 * 3d) + 1d), J.SetK(c_506, ((i_508 * 3d) + 2d), q_517)));
} } }
_ = J.M(g_504, N.setAttribute, ref S[2818], "color", (Val)new Three.BufferAttribute(c_506, 3d));
_ = J.M(g_504, N.computeVertexNormals, ref S[2819]);
return (shellG_80 = g_504);
}
public static Val ui_banner_86(Val G_584, Val a_585, Val b_586, Val c_587) => J.M(G_584, N.banner, ref S[2820], a_585, b_586, c_587);
public static Val once_87(Val f_588) { Val m_589 = default(Val);
m_589 = (Val)J.O0();
return J.F1((_125, p125_0) => { Val k_590 = J.Def(p125_0) ? p125_0 : (Val)(0d);
return (J.NN(out Val t234, J.GetK(m_589, k_590)) ? t234 : (Val)J.SetK(m_589, k_590, J.C(f_588, k_590))); });
}
public static Val populate_99(Val G_713, Val assets_714, Val rand_715) { Val s_716 = default(Val);
Val m_721 = default(Val);
s_716 = J.Get(G_713, N.scene, ref S[2821]);
Val M_717(Val lx_727, Val lz_728, double up_729) => M_world.P_148((Val)("main"), J.N(lx_727), J.N(lz_728), up_729);
_ = J.Set(G_713, N.wisps, ref S[2822], J.O(L0, J.New((Val)Wisp_50, "ember", M_world.P_148((Val)("home"), 5.5d, (-2.5d), 1.5d), s_716), J.New((Val)Wisp_50, "gale", M_world.P_148((Val)("main"), (-26d), (-8d), 1.8d), s_716), J.New((Val)Wisp_50, "terra", M_world.PW_149("gale", (-30d), 24d, 1.6d), s_716), J.New((Val)Wisp_50, "tide", M_world.P_148((Val)("mist"), (-24d), 6d, 1.6d), s_716)));
_ = J.Set(G_713, N.braziers, ref S[2823], J.A());
_ = J.Set(G_713, N.brambles, ref S[2824], J.A());
{ double i_730 = 0d;
for (; (i_730 < 11d); i_730++) { { double a_731 = ((i_730 / 11d) * 6.283d);
_ = J.M(J.Get(G_713, N.brambles, ref S[2825]), N.push, ref S[2826], J.New((Val)Bramble_61, M_world.PA_150("main", 22d, (-30d), (Lib.Cos(a_731) * 4.6d), (Lib.Sin(a_731) * 4.6d), 0d), s_716, rand_715));
} } }
_ = J.Set(G_713, N.heart, ref S[2827], J.New((Val)Heart_92, M_world.P_148((Val)("main"), 0d, 0d, 0d), s_716));
Val Q_718(Val lx_732, Val lz_733, double up_734) => M_world.P_148((Val)("mist"), J.N(lx_732), J.N(lz_733), up_734);
_ = J.Set(G_713, N.springs, ref S[2828], J.A());
_ = J.Set(G_713, N.seeds, ref S[2829], J.A(J.New((Val)SeedPod_60, M_world.PA_150("mist", 14.6d, (-24.6d), (-3.1d), 0.6d, 0d), 0.6d, s_716), J.New((Val)SeedPod_60, M_world.PA_150("mist", 14.6d, (-24.6d), 0d, 0d, 0d), 3.6d, s_716), J.New((Val)SeedPod_60, M_world.PA_150("mist", 14.6d, (-24.6d), 3d, (-0.6d), 0d), 6.4d, s_716), J.New((Val)SeedPod_60, M_world.P_148((Val)("mist"), (-9d), 9d, 0d), 5.5d, s_716)));
_ = J.Set(G_713, N.heart2, ref S[2830], J.New((Val)Heart_92, M_world.P_148((Val)("mist"), 0d, 0d, 0d), s_716, 0.6d));
Val T_719 = M_world.HUSH_TIERS_82;
Val toward_720(Val a_735, Val b_736, double d_737) { double dx_738 = (J.Gn(b_736, N.lx, ref S[2831]) - J.Gn(a_735, N.lx, ref S[2832]));
double dz_739 = (J.N(J.Get(b_736, N.lz, ref S[2833])) - J.N(J.Get(a_735, N.lz, ref S[2834])));
double l_740 = Lib.Hypot(dx_738, dz_739);
return J.A(((dx_738 / l_740) * d_737), ((dz_739 / l_740) * d_737));
}
{ Val t235 = toward_720(J.At(T_719, 0d), J.O(L36, ((-9d) * J.N(M_world.islandScale_151("hush"))), (1d * J.N(M_world.islandScale_151("hush")))), 8.3d);
Val ox_741 = J.At(t235, 0d);
Val oz_742 = J.At(t235, 1d);
_ = J.M(J.Get(G_713, N.seeds, ref S[2835]), N.push, ref S[2836], J.New((Val)SeedPod_60, M_world.PW_149("hush", J.N(J.Add(J.Get(J.At(T_719, 0d), N.lx, ref S[2837]), ox_741)), J.N(J.Add(J.Get(J.At(T_719, 0d), N.lz, ref S[2838]), oz_742)), 0d), 0.5d, s_716, 24d));
}
{ double k_743 = 0d;
for (; (k_743 < 4d); k_743++) { { Val t236 = toward_720(J.At(T_719, k_743), ((k_743 < 3d) ? J.At(T_719, (k_743 + 1d)) : J.O(L36, 0d, 0d)), ((k_743 < 3d) ? 5.4d : 5d));
Val ox_744 = J.At(t236, 0d);
Val oz_745 = J.At(t236, 1d);
_ = J.M(J.Get(G_713, N.seeds, ref S[2839]), N.push, ref S[2840], J.New((Val)SeedPod_60, M_world.P_148(J.Get(J.At(T_719, k_743), N.id, ref S[2841]), J.N(ox_744), J.N(oz_745), 0d), 0.5d, s_716, 24d));
} } }
{ Val stoneM_746 = default(Val);
Val capM_747 = default(Val);
stoneM_746 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 7235712d, true)));
capM_747 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 9076634d, true)));
_ = J.Set(G_713, N.arenaCover, ref S[2842], J.A());
Val col_748(Val q_749, double r_750, double h_751, double rot_752) { double gy_753 = J.Yn(q_749, ref S[2843]);
Val geo_754 = (Val)new Three.CylinderGeometry((r_750 * 0.85d), (r_750 * 1.1d), (h_751 + 1d), 8d, 4d);
_ = J.M(geo_754, N.translate, ref S[2844], 0d, (((h_751 + 1d) / 2d) - 1d), 0d);
{ Val pa_758 = J.Get(J.Get(geo_754, N.attributes, ref S[2845]), N.position, ref S[2846]);
{ double i_759 = 0d;
for (; (i_759 < J.N(J.Get(pa_758, N.count, ref S[2848]))); i_759++) { { double x_760 = J.N(J.M(pa_758, N.getX, ref S[2849], i_759));
double y_761 = J.N(J.M(pa_758, N.getY, ref S[2850], i_759));
double z_762 = J.N(J.M(pa_758, N.getZ, ref S[2851], i_759));
double k_763 = ((1d + (Lib.Sin((((x_760 * 7.1d) + (y_761 * 3.3d)) + (rot_752 * 5d))) * 0.06d)) + (Lib.Sin(((z_762 * 5.3d) - (y_761 * 4.1d))) * 0.05d));
_ = J.M(pa_758, N.setX, ref S[2852], i_759, (x_760 * k_763));
_ = J.M(pa_758, N.setZ, ref S[2853], i_759, (z_762 * k_763));
if ((y_761 > (h_751 - 0.2d))) { _ = J.M(pa_758, N.setY, ref S[2854], i_759, (y_761 + (Lib.Sin((((x_760 * 3d) + (z_762 * 2d)) + rot_752)) * 0.18d)));
}
} } }
_ = J.M(geo_754, N.computeVertexNormals, ref S[2855]);
}
Val m_755 = (Val)new Three.Mesh(geo_754, stoneM_746);
_ = J.M(J.Get(m_755, N.position, ref S[2856]), N.set, ref S[2857], J.X(q_749, ref S[2858]), gy_753, J.Z(q_749, ref S[2859]));
_ = J.Set(J.Get(m_755, N.rotation, ref S[2861]), N.y, ref S[2862], rot_752);
_ = J.Set(m_755, N.castShadow, ref S[2863], true);
_ = J.Set(m_755, N.receiveShadow, ref S[2864], true);
_ = J.M(s_716, N.add, ref S[2865], m_755);
Val band_756 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_750 * 1.08d), (r_750 * 1.08d), 0.28d, 8d), capM_747);
_ = J.Set(J.Get(band_756, N.position, ref S[2867]), N.y, ref S[2868], (h_751 * 0.42d));
_ = J.M(m_755, N.add, ref S[2869], band_756);
{ double j_764 = 0d;
for (; (j_764 < 3d); j_764++) { { double a_765 = ((rot_752 * 3d) + (j_764 * 2.1d));
double rr_766 = ((r_750 + 0.5d) + (j_764 * 0.25d));
double sz_767 = (0.28d + ((j_764 % 2d) * 0.16d));
Val ch_768 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(sz_767, 0d), stoneM_746);
_ = J.M(J.Get(ch_768, N.position, ref S[2870]), N.set, ref S[2871], (J.Xn(q_749, ref S[2872]) + (Lib.Cos(a_765) * rr_766)), (gy_753 + (sz_767 * 0.5d)), (J.Zn(q_749, ref S[2873]) + (Lib.Sin(a_765) * rr_766)));
_ = J.M(J.Get(ch_768, N.rotation, ref S[2874]), N.set, ref S[2875], a_765, (a_765 * 2d), 0d);
_ = J.Set(ch_768, N.castShadow, ref S[2876], true);
_ = J.M(s_716, N.add, ref S[2877], ch_768);
} } }
Val pf_757 = J.O(L37, J.X(q_749, ref S[2878]), J.Z(q_749, ref S[2879]), r_750, gy_753, (gy_753 + h_751), (gy_753 - 1d), true, true);
_ = J.M(J.Get(G_713, N.platforms, ref S[2880]), N.push, ref S[2881], pf_757);
_ = J.M(J.Get(G_713, N.arenaCover, ref S[2882]), N.push, ref S[2883], pf_757);
_ = J.M(M_world.colliders_155, N.push, ref S[2884], J.O(L38, J.X(q_749, ref S[2885]), J.Z(q_749, ref S[2886]), (r_750 * 0.8d), (gy_753 + h_751), true));
return default(Val);
}
{ double k_769 = 0d;
for (; (k_769 < 4d); k_769++) { { double a_770 = ((Math.PI / 4d) + ((k_769 * Math.PI) / 2d));
double ca_771 = Lib.Cos(a_770);
double sa_772 = Lib.Sin(a_770);
double t_773 = (-sa_772);
double u_774 = ca_771;
_ = col_748(M_world.P_148((Val)("arena"), (ca_771 * 10.8d), (sa_772 * 10.8d), 0d), 1.15d, 3.8d, (k_769 * 1.3d));
_ = col_748(M_world.PW_149("arena", ((((ca_771 * 10.8d) * J.N(M_world.islandScale_151("arena"))) + (t_773 * 2.4d)) + (ca_771 * 1.2d)), ((((sa_772 * 10.8d) * J.N(M_world.islandScale_151("arena"))) + (u_774 * 2.4d)) + (sa_772 * 1.2d)), 0d), 1d, 1.6d, ((k_769 * 0.7d) + 0.4d));
} } }
}
_ = J.Set(G_713, N.chimes, ref S[2887], J.A());
_ = J.Set(G_713, N.vents, ref S[2888], J.A(J.New((Val)Vent_54, M_world.P_148((Val)("gale"), (-7d), (-9d), 0d), 14d, s_716), J.New((Val)Vent_54, M_world.P_148((Val)("gc1"), 2.5d, 0.5d, 0d), 17d, s_716), J.New((Val)Vent_54, M_world.P_148((Val)("gale"), 15d, 15d, 0d), 33d, s_716, false)));
{ Val blades_777 = default(Val);
Val mp_775 = M_world.P_148((Val)("gale"), 24d, 8d, 0d);
Val obj_776 = M_world.placeProp_169(s_716, J.Get(assets_714, N.building_windmill_blue, ref S[2889]), "gale", 24d, 8d, 6d, (-0.9d), 2.4d);
blades_777 = J.A();
_ = J.M(obj_776, N.traverse, ref S[2890], J.F1((_131, o_778) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[2891], J.Get(o_778, N.name, ref S[2892])))) { _ = J.M(blades_777, N.push, ref S[2893], o_778);
}
return default(Val);
}));
_ = J.Set(G_713, N.mills, ref S[2898], J.A(J.O(L39, J.X(mp_775, ref S[2894]), J.Z(mp_775, ref S[2895]), J.Y(mp_775, ref S[2896]), obj_776, blades_777, 0d, J.At(J.Get(G_713, N.vents, ref S[2897]), 2d))));
}
_ = J.Set(G_713, N.heart4, ref S[2899], J.New((Val)Heart_92, M_world.P_148((Val)("gale"), 0d, 0d, 0d), s_716, 0.8d));
_ = J.Set(G_713, N.roadVents, ref S[2900], J.A());
_ = J.Set(G_713, N.caches, ref S[2901], J.A());
{ Val wood_779 = default(Val);
Val band_780 = default(Val);
Val FLAG_781 = default(Val);
wood_779 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 8016948d, true)));
band_780 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 13214538d, true)));
FLAG_781 = J.O(L40, 6990079d, 12580095d, 11902207d, 16752324d, 16747066d, 16765072d, 16734778d, 16758858d);
{ Arr t239 = J.It(M_world.ROADS_129); for (int it239 = 0; it239 < t239.n; it239++) { Val r_782 = t239.a[it239];
{ _ = J.M(J.Get(r_782, N.islets, ref S[2902]), N.forEach, ref S[2903], J.F2((_132, isl_783, k_784) => { Val nx_785 = (J.T(out Val t240, J.GetK(J.Get(r_782, N.islets, ref S[2904]), J.Add(k_784, (Val)(1d)))) ? t240 : J.At(J.Get(r_782, N.islets, ref S[2905]), (J.N(k_784) - 1d)));
double dx_786 = ((J.Gn(nx_785, N.cx, ref S[2906]) - J.Gn(isl_783, N.cx, ref S[2907])) * (J.T(J.GetK(J.Get(r_782, N.islets, ref S[2908]), J.Add(k_784, (Val)(1d)))) ? 1d : (-1d)));
double dz_787 = ((J.N(J.Get(nx_785, N.cz, ref S[2909])) - J.N(J.Get(isl_783, N.cz, ref S[2910]))) * (J.T(J.GetK(J.Get(r_782, N.islets, ref S[2911]), J.Add(k_784, (Val)(1d)))) ? 1d : (-1d)));
double l_788 = Lib.Hypot(dx_786, dz_787);
double ux_789 = (dx_786 / l_788);
double uz_790 = (dz_787 / l_788);
double vx_791 = (J.Gn(isl_783, N.cx, ref S[2912]) + (ux_789 * 1.6d));
Val vz_792 = J.Add(J.Get(isl_783, N.cz, ref S[2913]), (Val)((uz_790 * 1.6d)));
Val v_793 = J.New((Val)Vent_54, (Val)new Three.Vector3(vx_791, M_world.groundAt_145(vx_791, J.N(vz_792), (J.Gn(isl_783, N.cy, ref S[2914]) + 5d)), vz_792), 16d, s_716, false, J.Eq(J.Get(r_782, N.from, ref S[2915]), (Val)("cinder")));
_ = J.Set(v_793, N.road, ref S[2916], r_782);
_ = J.M(J.Get(G_713, N.roadVents, ref S[2917]), N.push, ref S[2918], v_793);
_ = J.M(J.Get(G_713, N.vents, ref S[2919]), N.push, ref S[2920], v_793);
if ((J.Eq(k_784, (Val)(0d)) || J.Eq(k_784, (Val)((J.Len(J.Get(r_782, N.islets, ref S[2921])) - 1d))))) { _ = J.Set(v_793, N.beam, ref S[2923], M_fx.lightBeam_29(J.GetK(FLAG_781, J.Get(r_782, N.to, ref S[2922])), 20d, 1.4d));
_ = J.M(J.Get(J.Get(v_793, N.beam, ref S[2924]), N.position, ref S[2925]), N.copy, ref S[2926], J.Get(v_793, N.pos, ref S[2927]));
_ = J.Set(J.Get(v_793, N.beam, ref S[2929]), N.visible, ref S[2930], false);
_ = J.Set(J.Get(J.Get(J.Get(J.Get(v_793, N.beam, ref S[2935]), N.material, ref S[2936]), N.uniforms, ref S[2937]), N.uA, ref S[2938]), N.value, ref S[2939], 1.7d);
_ = J.M(s_716, N.add, ref S[2940], J.Get(v_793, N.beam, ref S[2941]));
}
double px_794 = (J.Gn(isl_783, N.cx, ref S[2942]) - (uz_790 * 3.4d));
Val pz_795 = J.Add(J.Get(isl_783, N.cz, ref S[2943]), (Val)((ux_789 * 3.4d)));
double py_796 = M_world.groundAt_145(px_794, J.N(pz_795), (J.Gn(isl_783, N.cy, ref S[2944]) + 5d));
Val pole_797 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.09d, 3.4d, 5d), wood_779);
_ = J.M(J.Get(pole_797, N.position, ref S[2945]), N.set, ref S[2946], px_794, (py_796 + 1.7d), pz_795);
_ = J.Set(pole_797, N.castShadow, ref S[2947], true);
_ = J.M(s_716, N.add, ref S[2948], pole_797);
Val flag_798 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1.3d, 0.7d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L41, J.GetK(FLAG_781, J.Get(r_782, N.to, ref S[2949])), Three.DoubleSide))));
_ = J.M(J.Get(flag_798, N.position, ref S[2950]), N.set, ref S[2951], (px_794 + (ux_789 * 0.65d)), (py_796 + 3d), J.Add(pz_795, (Val)((uz_790 * 0.65d))));
_ = J.Set(J.Get(flag_798, N.rotation, ref S[2953]), N.y, ref S[2954], Lib.Atan2((-uz_790), ux_789));
_ = J.M(s_716, N.add, ref S[2955], flag_798);
if (J.Eq(k_784, (Val)(Math.Floor((J.Len(J.Get(r_782, N.islets, ref S[2956])) / 2d))))) { double cx_799 = (J.Gn(isl_783, N.cx, ref S[2957]) - (ux_789 * 3d));
double cz_800 = (J.N(J.Get(isl_783, N.cz, ref S[2958])) - (uz_790 * 3d));
double cy_801 = M_world.groundAt_145(cx_799, cz_800, (J.Gn(isl_783, N.cy, ref S[2959]) + 5d));
Val g_802 = (Val)new Three.Group();
_ = J.M(J.Get(g_802, N.position, ref S[2960]), N.set, ref S[2961], cx_799, cy_801, cz_800);
_ = J.Set(J.Get(g_802, N.rotation, ref S[2963]), N.y, ref S[2964], Lib.Atan2(ux_789, uz_790));
Val body_803 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.7d, 0.8d), wood_779);
_ = J.Set(J.Get(body_803, N.position, ref S[2966]), N.y, ref S[2967], 0.35d);
_ = J.Set(body_803, N.castShadow, ref S[2968], true);
_ = J.M(g_802, N.add, ref S[2969], body_803);
Val lid_804 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.4d, 0.4d, 1.2d, 8d, 1d, false, 0d, Math.PI), wood_779);
_ = J.Set(J.Get(lid_804, N.rotation, ref S[2971]), N.z, ref S[2972], (Math.PI / 2d));
_ = J.Set(J.Get(lid_804, N.position, ref S[2974]), N.y, ref S[2975], 0.7d);
_ = J.M(g_802, N.add, ref S[2976], lid_804);
{ Arr t248 = (kept88 ??= J.It(J.A((-0.42d), 0.42d))); for (int it248 = 0; it248 < t248.n; it248++) { Val bx_806 = t248.a[it248];
{ Val b_807 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.1d, 0.75d, 0.84d), band_780);
_ = J.M(J.Get(b_807, N.position, ref S[2977]), N.set, ref S[2978], bx_806, 0.38d, 0d);
_ = J.M(g_802, N.add, ref S[2979], b_807);
} } }
Val glow_805 = M_fx.glowSprite_24((Val)(16765562d), 2.4d, 0.6d);
_ = J.Set(J.Get(glow_805, N.position, ref S[2981]), N.y, ref S[2982], 1.2d);
_ = J.M(g_802, N.add, ref S[2983], glow_805);
_ = J.M(s_716, N.add, ref S[2984], g_802);
_ = J.M(M_world.colliders_155, N.push, ref S[2985], J.O(L12, cx_799, cz_800, 0.7d, (cy_801 + 1d)));
_ = J.M(J.Get(G_713, N.caches, ref S[2986]), N.push, ref S[2987], J.O(L42, J.Get(r_782, N.to, ref S[2988]), (Val)new Three.Vector3(cx_799, cy_801, cz_800), g_802, lid_804, glow_805));
}
return default(Val);
}));
} } }
}
_ = J.Set(G_713, N.pyres, ref S[2989], J.A());
{ double i_808 = 0d;
for (; (i_808 < 9d); i_808++) { { double a_809 = ((i_808 / 9d) * 6.283d);
_ = J.M(J.Get(G_713, N.brambles, ref S[2990]), N.push, ref S[2991], J.New((Val)Bramble_61, M_world.PA_150("dusk", 26d, 2d, (Lib.Cos(a_809) * 4.4d), (Lib.Sin(a_809) * 4.4d), 0d), s_716, rand_715, 2d));
} } }
_ = J.Set(G_713, N.lanterns, ref S[2993], J.M(J.A(J.A(0d, (-31d)), J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A((-30d), 14d), J.A(30d, (-16d)), J.A((-14d), 30d), J.A(18d, 24d)), N.map, ref S[2992], J.F2((_133, p133_0, i_812) => { Val x_810 = J.At(p133_0, 0d);
Val z_811 = J.At(p133_0, 1d);
return J.New((Val)Lantern_55, i_812, M_world.P_148((Val)("dusk"), J.N(x_810), J.N(z_811), 0d), s_716); })));
_ = J.Set(J.At(J.Get(G_713, N.lanterns, ref S[2995]), 0d), N.eternal, ref S[2996], true);
_ = J.Set(G_713, N.heart5, ref S[2997], J.New((Val)Heart_92, M_world.P_148((Val)("dusk"), 0d, 4d, 0d), s_716, 0.8d));
_ = J.M(J.Get(G_713, N.braziers, ref S[2998]), N.forEach, ref S[2999], J.F1((_134, l_813) => { _ = J.Set(l_813, N.isle, ref S[3000], "main");
return default(Val);
}));
_ = J.M(J.Get(G_713, N.springs, ref S[3001]), N.forEach, ref S[3002], J.F1((_135, l_814) => { _ = J.Set(l_814, N.isle, ref S[3003], "mist");
return default(Val);
}));
_ = J.M(J.Get(G_713, N.chimes, ref S[3004]), N.forEach, ref S[3005], J.F1((_136, l_815) => { _ = J.Set(l_815, N.isle, ref S[3006], "gale");
return default(Val);
}));
_ = J.M(J.Get(G_713, N.pyres, ref S[3007]), N.forEach, ref S[3008], J.F1((_137, l_816) => { _ = J.Set(l_816, N.isle, ref S[3009], "dusk");
return default(Val);
}));
_ = J.Set(G_713, N.fires, ref S[3014], J.M(J.Get(G_713, N.braziers, ref S[3010]), N.concat, ref S[3011], J.Get(G_713, N.pyres, ref S[3012]), J.Get(G_713, N.lanterns, ref S[3013])));
_ = J.Set(G_713, N.wells, ref S[3017], J.M(J.Get(G_713, N.springs, ref S[3015]), N.slice, ref S[3016]));
_ = J.Set(G_713, N.allLamps, ref S[3024], J.M(J.Get(G_713, N.braziers, ref S[3018]), N.concat, ref S[3019], J.Get(G_713, N.springs, ref S[3020]), J.Get(G_713, N.chimes, ref S[3021]), J.Get(G_713, N.pyres, ref S[3022]), J.Get(G_713, N.lanterns, ref S[3023])));
_ = J.Set(G_713, N.heart3, ref S[3025], J.New((Val)Heart_92, M_world.P_148((Val)("arena"), 0d, 0d, 0d), s_716, 0.7d));
_ = J.Set(G_713, N.keeper, ref S[3026], J.New((Val)Keeper_93, "sable", M_world.P_148((Val)("home"), (-1.5d), (-0.5d), 0d), s_716));
_ = J.Set(G_713, N.gloomlings, ref S[3040], J.M(J.M(J.M(J.M(J.M(J.M(J.M(J.A(J.A((-6d), 22d), J.A(10d, 12d), J.A((-12d), 6d), J.A(14d, (-8d)), J.A((-16d), (-22d)), J.A(6d, (-24d)), J.A((-6d), (-36d)), J.A((-1d), (-44d)), J.A((-9d), (-42d)), J.A(30d, (-18d)), J.A((-36d), 10d), J.A(28d, 30d)), N.map, ref S[3027], J.F1((_138, p138_0) => { Val x_817 = J.At(p138_0, 0d);
Val z_818 = J.At(p138_0, 1d);
return J.New((Val)Gloomling_73, M_world.P_148((Val)("main"), J.N(x_817), J.N(z_818), 0d), s_716); })), N.concat, ref S[3028], J.M(J.A(J.A((-12d), 25d), J.A((-30d), (-14d)), J.A((-6d), (-33d)), J.A(31d, 10d), J.A(0d, (-11d)), J.A(9d, 9d), J.A((-28d), 22d)), N.map, ref S[3029], J.F1((_139, p139_0) => { Val x_819 = J.At(p139_0, 0d);
Val z_820 = J.At(p139_0, 1d);
return J.New((Val)Gloomling_73, M_world.P_148((Val)("mist"), J.N(x_819), J.N(z_820), 0d), s_716, "mist"); }))), N.concat, ref S[3030], J.M(J.A(J.A(10d, 33d), J.A(26d, (-10d))), N.map, ref S[3031], J.F1((_140, p140_0) => { Val x_821 = J.At(p140_0, 0d);
Val z_822 = J.At(p140_0, 1d);
return J.New((Val)Gloomshell_82, M_world.P_148((Val)("mist"), J.N(x_821), J.N(z_822), 0d), s_716, "mist"); }))), N.concat, ref S[3032], J.M(J.A(J.A((-12d), (-6d)), J.A(6d, 12d), J.A(18d, (-30d))), N.map, ref S[3033], J.F1((_141, p141_0) => { Val x_823 = J.At(p141_0, 0d);
Val z_824 = J.At(p141_0, 1d);
return J.New((Val)Gloomwing_85, M_world.P_148((Val)("mist"), J.N(x_823), J.N(z_824), 0d), s_716, "mist"); }))), N.concat, ref S[3034], J.M(J.A(J.A((-22d), 16d), J.A(14d, (-22d)), J.A(20d, 14d), J.A((-8d), (-24d))), N.map, ref S[3035], J.F1((_142, p142_0) => { Val x_825 = J.At(p142_0, 0d);
Val z_826 = J.At(p142_0, 1d);
return J.New((Val)Gloomling_73, M_world.P_148((Val)("hush"), J.N(x_825), J.N(z_826), 0d), s_716, "hush"); }))), N.concat, ref S[3036], J.M(J.A(J.A((-12d), 10d), J.A(10d, 24d)), N.map, ref S[3037], J.F1((_143, p143_0) => { Val x_827 = J.At(p143_0, 0d);
Val z_828 = J.At(p143_0, 1d);
return J.New((Val)Gloomshell_82, M_world.P_148((Val)("hush"), J.N(x_827), J.N(z_828), 0d), s_716, "hush"); }))), N.concat, ref S[3038], J.M(J.A(M_world.P_148((Val)("h2"), 0d, 0d, 0d), M_world.P_148((Val)("h3"), 0d, 0d, 0d), M_world.P_148((Val)("hush"), 22d, (-8d), 0d)), N.map, ref S[3039], J.F1((_144, q_829) => J.New((Val)Gloomwing_85, q_829, s_716, "hush")))));
_ = J.Set(G_713, N.gloomlings, ref S[3051], J.M(J.M(J.M(J.M(J.Get(G_713, N.gloomlings, ref S[3041]), N.concat, ref S[3042], J.M(J.A(J.A(20d, (-8d)), J.A((-18d), 12d), J.A(4d, 26d)), N.map, ref S[3043], J.F1((_145, p145_0) => { Val x_830 = J.At(p145_0, 0d);
Val z_831 = J.At(p145_0, 1d);
return J.New((Val)Gloomling_73, M_world.P_148((Val)("gale"), J.N(x_830), J.N(z_831), 0d), s_716, "gale"); })), J.A(J.New((Val)Gloomshell_82, M_world.P_148((Val)("gale"), (-24d), 16d, 0d), s_716, "gale"))), N.concat, ref S[3044], J.M(J.A(M_world.P_148((Val)("gc1"), (-3d), 2d, 0d), M_world.P_148((Val)("gc2"), 0d, 3d, 0d), M_world.P_148((Val)("gale"), 2d, (-24d), 0d), M_world.P_148((Val)("gale"), 20d, 22d, 0d)), N.map, ref S[3045], J.F1((_146, q_832) => J.New((Val)Gloomwing_85, q_832, s_716, "gale")))), N.concat, ref S[3046], J.M(J.A(J.A((-8d), (-26d)), J.A(10d, (-24d)), J.A((-20d), 2d), J.A(22d, 12d), J.A((-10d), 20d), J.A(12d, 30d), J.A((-30d), (-16d)), J.A(32d, 14d), J.A(0d, 16d)), N.map, ref S[3047], J.F1((_147, p147_0) => { Val x_833 = J.At(p147_0, 0d);
Val z_834 = J.At(p147_0, 1d);
return J.New((Val)Gloomling_73, M_world.P_148((Val)("dusk"), J.N(x_833), J.N(z_834), 0d), s_716, "dusk"); }))), N.concat, ref S[3048], J.M(J.A(J.A((-22d), (-12d)), J.A(6d, 28d)), N.map, ref S[3049], J.F1((_148, p148_0) => { Val x_835 = J.At(p148_0, 0d);
Val z_836 = J.At(p148_0, 1d);
return J.New((Val)Gloomshell_82, M_world.P_148((Val)("dusk"), J.N(x_835), J.N(z_836), 0d), s_716, "dusk"); })), J.M(J.A(J.A((-16d), 18d), J.A(20d, (-20d))), N.map, ref S[3050], J.F1((_149, p149_0) => { Val x_837 = J.At(p149_0, 0d);
Val z_838 = J.At(p149_0, 1d);
return J.New((Val)Gloomwing_85, M_world.P_148((Val)("dusk"), J.N(x_837), J.N(z_838), 0d), s_716, "dusk"); }))));
m_721 = J.Get(G_713, N.motes, ref S[3052]);
Val line_722(Val a_839, Val b_840, double n_841) { { double i_842 = 0d;
for (; (i_842 < n_841); i_842++) { { _ = J.M(m_721, N.add, ref S[3053], J.M(J.M(a_839, N.clone, ref S[3054]), N.lerp, ref S[3055], b_840, ((n_841 == 1d) ? 0d : (i_842 / (n_841 - 1d)))));
} } }
return default(Val);
}
Val arc_723(Val a_843, Val b_844, double n_845, double h_846) { { double i_847 = 0d;
for (; (i_847 < n_845); i_847++) { { double t_848 = (i_847 / (n_845 - 1d));
Val p_849 = J.M(J.M(a_843, N.clone, ref S[3056]), N.lerp, ref S[3057], b_844, t_848);
_ = J.Set(p_849, N.y, ref S[3059], (J.Yn(p_849, ref S[3058]) + (Lib.Sin((t_848 * Math.PI)) * h_846)));
_ = J.M(m_721, N.add, ref S[3060], p_849);
} } }
return default(Val);
}
Val ring_724(Val c_850, double r_851, double n_852) { { double i_853 = 0d;
for (; (i_853 < n_852); i_853++) { { double a_854 = ((i_853 / n_852) * 6.283d);
_ = J.M(m_721, N.add, ref S[3061], J.M(v3_31, N.set, ref S[3062], (J.Xn(c_850, ref S[3063]) + (Lib.Cos(a_854) * r_851)), J.Y(c_850, ref S[3064]), (J.Zn(c_850, ref S[3065]) + (Lib.Sin(a_854) * r_851))));
} } }
return default(Val);
}
_ = line_722(M_world.P_148((Val)("home"), 1d, 4d, 1.1d), M_world.P_148((Val)("home"), 0d, (-12d), 1.1d), 5d);
_ = line_722(M_world.P_148((Val)("home"), 0d, (-19d), 1.2d), M_717((Val)(0d), (Val)(50d), 1.2d), 6d);
_ = line_722(M_717((Val)(2d), (Val)(44d), 1.1d), M_717((Val)(5d), (Val)(37d), 1.1d), 4d);
_ = line_722(M_717((Val)(2d), (Val)(26d), 1.1d), M_717((Val)(1d), (Val)(12d), 1.1d), 5d);
_ = line_722(M_717((Val)((-8d)), (Val)(10d), 1.1d), M_717((Val)((-20d)), (Val)((-1d)), 1.1d), 5d);
_ = ring_724(M_717((Val)((-26d)), (Val)((-8d)), 1.3d), 3.4d, 8d);
_ = arc_723(M_717((Val)((-31d)), (Val)((-9d)), 3.5d), M_world.P_148((Val)("perch"), 6d, 1d, 3.5d), 9d, 2d);
_ = ring_724(M_world.P_148((Val)("perch"), 0d, 0d, 1.2d), 4.5d, 6d);
_ = line_722(M_717((Val)(6d), (Val)((-10d)), 1.1d), M_717((Val)(15d), (Val)((-20d)), 1.1d), 4d);
_ = line_722(M_717((Val)(1d), (Val)((-14d)), 1.1d), M_717((Val)((-2d)), (Val)((-32d)), 1.1d), 5d);
_ = ring_724(J.M(M_717(J.Get(M_world.POND_85, N.lx, ref S[3066]), J.Get(M_world.POND_85, N.lz, ref S[3067]), 0d), N.setY, ref S[3068], J.Add(J.Add(J.Get(G_713, N.MAIN_Y, ref S[3069]), J.Get(M_world.POND_85, N.level, ref S[3070])), (Val)(1.3d))), 5d, 8d);
_ = ring_724(M_717((Val)(15d), (Val)(24d), 1.1d), 3d, 5d);
_ = line_722(M_717((Val)((-10d)), (Val)(34d), 1.1d), M_717((Val)((-10d)), (Val)(26d), 1.1d), 3d);
_ = arc_723(M_717((Val)(30d), (Val)(24d), 3d), M_world.P_148((Val)("step1"), 0d, 0d, 1.4d), 4d, 2d);
_ = J.M(m_721, N.add, ref S[3071], M_world.P_148((Val)("step2"), 0d, 0d, 1.4d));
_ = ring_724(M_world.P_148((Val)("crown"), 0d, 0d, 1.3d), 3.2d, 10d);
{ Arr t251 = (kept89 ??= J.It(J.A(J.A((-40d), 20d), J.A(38d, (-6d)), J.A((-20d), 40d), J.A(40d, 28d), J.A((-34d), (-30d)), J.A(12d, (-44d)), J.A((-44d), (-4d))))); for (int it251 = 0; it251 < t251.n; it251++) { Val x_855 = J.At(t251.a[it251], 0d);
Val z_856 = J.At(t251.a[it251], 1d);
{ _ = J.M(m_721, N.add, ref S[3072], M_717(x_855, z_856, 1.1d));
} } }
_ = line_722(Q_718((Val)((-40d)), (Val)(0d), 1.1d), Q_718((Val)((-28d)), (Val)(4d), 1.1d), 5d);
_ = line_722(Q_718((Val)((-20d)), (Val)(16d), 1.1d), Q_718((Val)((-2d)), (Val)(27d), 1.1d), 6d);
_ = line_722(Q_718((Val)((-22d)), (Val)((-8d)), 1.1d), Q_718((Val)((-2d)), (Val)((-29d)), 1.1d), 7d);
_ = ring_724(J.M(Q_718((Val)(0d), (Val)(0d), 0d), N.setY, ref S[3073], (J.Gn(G_713, N.MIST_Y, ref S[3074]) - 6.2d)), 9d, 12d);
_ = ring_724(M_world.P_148((Val)("mist"), 0d, 0d, 1.3d), 1.8d, 4d);
_ = arc_723(J.M(J.M(J.Get(J.At(J.Get(G_713, N.seeds, ref S[3075]), 0d), N.pos, ref S[3076]), N.clone, ref S[3077]), N.setY, ref S[3078], (J.Yn(J.Get(J.At(J.Get(G_713, N.seeds, ref S[3079]), 0d), N.pos, ref S[3080]), ref S[3081]) + 3d)), M_world.P_148((Val)("ledge"), (-4d), 0d, 2d), 7d, 3d);
_ = ring_724(M_world.P_148((Val)("ledge"), 0d, 0d, 1.3d), 3.6d, 8d);
_ = arc_723(Q_718((Val)((-9d)), (Val)(9d), 7d), M_world.P_148((Val)("mist"), 0d, 0d, 3d), 5d, 2d);
{ Arr t252 = (kept90 ??= J.It(J.A(J.A(30d, 24d), J.A(36d, (-4d)), J.A((-34d), (-22d)), J.A(10d, 38d), J.A((-14d), (-38d)), J.A(38d, 16d), J.A((-36d), 18d)))); for (int it252 = 0; it252 < t252.n; it252++) { Val x_857 = J.At(t252.a[it252], 0d);
Val z_858 = J.At(t252.a[it252], 1d);
{ _ = J.M(m_721, N.add, ref S[3082], Q_718(x_857, z_858, 1.1d));
} } }
_ = line_722(M_world.P_148((Val)("hush"), (-30d), 0d, 1.1d), M_world.P_148((Val)("hush"), (-16d), (-2d), 1.1d), 5d);
_ = arc_723(J.M(J.M(J.Get(J.At(J.Get(G_713, N.seeds, ref S[3083]), 4d), N.pos, ref S[3084]), N.clone, ref S[3085]), N.setY, ref S[3086], (J.Yn(J.Get(J.At(J.Get(G_713, N.seeds, ref S[3087]), 4d), N.pos, ref S[3088]), ref S[3089]) + 5d)), M_world.P_148((Val)("h1"), 0d, 0d, 2d), 4d, 2.5d);
{ double k_859 = 0d;
for (; (k_859 < 4d); k_859++) { { _ = arc_723(J.M(J.M(J.Get(J.At(J.Get(G_713, N.seeds, ref S[3090]), (5d + k_859)), N.pos, ref S[3091]), N.clone, ref S[3092]), N.setY, ref S[3093], (J.Yn(J.Get(J.At(J.Get(G_713, N.seeds, ref S[3094]), (5d + k_859)), N.pos, ref S[3095]), ref S[3096]) + 5d)), ((k_859 < 3d) ? M_world.P_148(J.Get(J.At(T_719, (k_859 + 1d)), N.id, ref S[3097]), 0d, 0d, 2d) : M_world.P_148((Val)("arena"), ((J.Gn(J.At(T_719, 3d), N.lx, ref S[3098]) * 0.55d) / J.N(M_world.islandScale_151("arena"))), ((J.N(J.Get(J.At(T_719, 3d), N.lz, ref S[3099])) * 0.55d) / J.N(M_world.islandScale_151("arena"))), 2d)), 4d, 2.5d);
} } }
{ Arr t253 = (kept91 ??= J.It(J.A(J.A(24d, 6d), J.A((-6d), 26d), J.A(16d, (-20d)), J.A((-20d), (-22d)), J.A(28d, (-14d))))); for (int it253 = 0; it253 < t253.n; it253++) { Val x_860 = J.At(t253.a[it253], 0d);
Val z_861 = J.At(t253.a[it253], 1d);
{ _ = J.M(m_721, N.add, ref S[3100], M_world.P_148((Val)("hush"), J.N(x_860), J.N(z_861), 1.1d));
} } }
_ = line_722(M_world.P_148((Val)("gale"), 36d, 0d, 1.1d), M_world.P_148((Val)("gale"), 12d, 0d, 1.1d), 6d);
{ Arr t254 = J.It(J.A(J.A(J.At(J.Get(G_713, N.vents, ref S[3101]), 0d), 5d), J.A(J.At(J.Get(G_713, N.vents, ref S[3102]), 1d), 5d), J.A(J.At(J.Get(G_713, N.vents, ref S[3103]), 2d), 8d))); for (int it254 = 0; it254 < t254.n; it254++) { Val v_862 = J.At(t254.a[it254], 0d);
Val n_863 = J.At(t254.a[it254], 1d);
{ { double i_864 = 0d;
for (; (i_864 < J.N(n_863)); i_864++) { { _ = J.M(m_721, N.add, ref S[3104], J.M(v3_31, N.set, ref S[3105], J.X(J.Get(v_862, N.pos, ref S[3106]), ref S[3107]), ((J.Yn(J.Get(v_862, N.pos, ref S[3108]), ref S[3109]) + 3d) + ((i_864 * (J.N(J.Get(v_862, N.h, ref S[3110])) - 3d)) / J.N(n_863))), J.Z(J.Get(v_862, N.pos, ref S[3111]), ref S[3112])));
} } }
} } }
_ = arc_723(M_world.P_148((Val)("gc1"), 4d, 0d, 14d), M_world.P_148((Val)("gc2"), (-4d), 0d, 3d), 7d, 1d);
_ = J.M(M_world.CRESTS_81, N.forEach, ref S[3113], J.F1((_153, c_865) => ring_724(M_world.P_148(J.Get(c_865, N.id, ref S[3114]), 0d, 0d, 1.3d), 3.6d, 5d)));
{ Arr t255 = (kept92 ??= J.It(J.A(J.A((-28d), (-6d)), J.A((-22d), 24d), J.A(30d, (-18d)), J.A(26d, 24d), J.A((-6d), 30d), J.A((-32d), 10d)))); for (int it255 = 0; it255 < t255.n; it255++) { Val x_866 = J.At(t255.a[it255], 0d);
Val z_867 = J.At(t255.a[it255], 1d);
{ _ = J.M(m_721, N.add, ref S[3115], M_world.P_148((Val)("gale"), J.N(x_866), J.N(z_867), 1.1d));
} } }
_ = J.M(J.Get(G_713, N.lanterns, ref S[3116]), N.forEach, ref S[3117], J.F1((_154, l_868) => J.M(m_721, N.add, ref S[3118], J.M(J.M(J.Get(l_868, N.pos, ref S[3119]), N.clone, ref S[3120]), N.setY, ref S[3121], (J.Yn(J.Get(l_868, N.pos, ref S[3122]), ref S[3123]) + 1.2d)))));
_ = J.M(J.Get(G_713, N.pyres, ref S[3124]), N.forEach, ref S[3125], J.F1((_155, b_869) => ring_724(J.M(J.M(J.Get(b_869, N.pos, ref S[3126]), N.clone, ref S[3127]), N.setY, ref S[3128], (J.Yn(J.Get(b_869, N.pos, ref S[3129]), ref S[3130]) + 1.3d)), 3.4d, 5d)));
{ Arr t256 = (kept93 ??= J.It(J.A(J.A((-34d), (-4d)), J.A(36d, 4d), J.A((-20d), 28d), J.A(24d, 30d), J.A(8d, 38d), J.A((-36d), 20d), J.A(14d, (-34d))))); for (int it256 = 0; it256 < t256.n; it256++) { Val x_870 = J.At(t256.a[it256], 0d);
Val z_871 = J.At(t256.a[it256], 1d);
{ _ = J.M(m_721, N.add, ref S[3131], M_world.P_148((Val)("dusk"), J.N(x_870), J.N(z_871), 1.1d));
} } }
_ = J.Set(G_713, N.roadMotes, ref S[3164], J.F1((_156, r_872) => { { double k_873_o = 0d;
for (; (k_873_o < (J.Len(J.Get(r_872, N.islets, ref S[3133])) - 1d)); k_873_o++) { double k_873 = k_873_o;
{ Val v_874 = J.M(J.Get(G_713, N.roadVents, ref S[3134]), N.find, ref S[3135], J.F1((_157, x_876) => (Val)((J.Eq(J.Get(x_876, N.road, ref S[3136]), r_872) && (Lib.Hypot((J.Xn(J.Get(x_876, N.pos, ref S[3145]), ref S[3146]) - J.Gn(J.At(J.Get(r_872, N.islets, ref S[3147]), k_873), N.cx, ref S[3148])), (J.Zn(J.Get(x_876, N.pos, ref S[3149]), ref S[3150]) - J.N(J.Get(J.At(J.Get(r_872, N.islets, ref S[3151]), k_873), N.cz, ref S[3152])))) < 3d)))));
Val nx_875 = J.At(J.Get(r_872, N.islets, ref S[3153]), (k_873 + 1d));
_ = arc_723(J.M(J.M(J.Get(v_874, N.pos, ref S[3154]), N.clone, ref S[3155]), N.setY, ref S[3156], (J.Yn(J.Get(v_874, N.pos, ref S[3157]), ref S[3158]) + 13d)), (Val)new Three.Vector3(J.Get(nx_875, N.cx, ref S[3159]), (M_world.groundAt_145(J.Gn(nx_875, N.cx, ref S[3160]), J.N(J.Get(nx_875, N.cz, ref S[3161])), (J.Gn(nx_875, N.cy, ref S[3162]) + 5d)) + 2.2d), J.Get(nx_875, N.cz, ref S[3163])), 5d, 3d);
} } }
return default(Val);
}));
{ Arr t258 = J.It(M_world.ROADS_129); for (int it258 = 0; it258 < t258.n; it258++) { Val r_877 = t258.a[it258];
{ if (!J.T(J.M(J.A("wick", "reed", "down", "holl", "fair"), N.includes, ref S[3165], J.Get(r_877, N.to, ref S[3166])))) { _ = J.M(G_713, N.roadMotes, ref S[3167], r_877);
}
} } }
Val off_725(string id_878, double dx_879, double dz_880, double up_881) { Val q_882 = M_world.P_148((Val)(id_878), 0d, 0d, 0d);
Val k_883 = M_world.islandScale_151(id_878);
return (Val)new Three.Vector3((J.Xn(q_882, ref S[3168]) + (dx_879 * J.N(k_883))), (J.Yn(q_882, ref S[3169]) + up_881), (J.Zn(q_882, ref S[3170]) + (dz_880 * J.N(k_883))));
}
Val SP_726 = J.O(L43, J.A(off_725("home", (-2.4d), (-3.4d), 15.6d), off_725("home", 0d, (-28d), (-2.6d)), off_725("home", 41d, 10d, 2.5d), M_world.P_148((Val)("home"), (-10.8d), (-6.2d), 1.2d), M_world.P_148((Val)("home"), 8.2d, (-7.6d), 7.1d), M_world.P_148((Val)("home"), 2d, 4d, 17d)), J.A(M_world.P_148((Val)("perch"), (-4d), 3d, 1.2d), M_world.P_148((Val)("main"), (-14d), 30d, 10.5d), M_world.P_148((Val)("main"), 2.5d, (-40d), 5d), M_world.P_148((Val)("main"), 24d, 12d, 8.5d), M_world.P_148((Val)("step2"), 0d, 0d, 1.3d), off_725("perch", (-15d), 1d, 2.5d), M_world.P_148((Val)("main"), (-26d), (-8d), 10d), M_world.P_148((Val)("main"), 18.5d, 31.5d, 1.2d)), J.A(M_world.P_148((Val)("ledge"), 3.4d, (-3d), 1.2d), M_world.P_148((Val)("mist"), 0d, 0d, 7.5d), off_725("mist", 10d, (-8d), 0.7d), M_world.P_148((Val)("mist"), 39d, 15d, 1.2d), J.M(J.M(J.Get(J.At(J.Get(G_713, N.seeds, ref S[3171]), 2d), N.pos, ref S[3172]), N.clone, ref S[3173]), N.setY, ref S[3174], (J.Yn(J.Get(J.At(J.Get(G_713, N.seeds, ref S[3175]), 2d), N.pos, ref S[3176]), ref S[3177]) + 15.5d)), off_725("mist", 2d, 51d, 2d), M_world.P_148((Val)("mist"), (-20d), 26d, 8.5d), M_world.P_148((Val)("mist"), 29d, (-27d), 1.2d)), J.A(M_world.P_148((Val)("gc2"), 3.5d, (-3d), 1.2d), off_725("gale", (-7d), (-9d), 17d), M_world.P_148((Val)("gale"), 24d, 8d, 9d), off_725("gale", 2d, (-19d), 21d), M_world.P_148((Val)("gc3"), (-3.4d), 2d, 1.2d), off_725("gale", (-49d), 4d, 2d), M_world.P_148((Val)("gale"), (-31d), 11d, 1.2d), M_world.P_148((Val)("gale"), 0d, 0d, 8.5d)), J.A(M_world.P_148((Val)("dusk"), (-35d), 12d, 1.2d), M_world.P_148((Val)("dusk"), 35d, (-13d), 1.2d), M_world.P_148((Val)("dusk"), (-13d), 33d, 1.2d), M_world.P_148((Val)("dusk"), 21d, 27d, 1.2d), M_world.P_148((Val)("dusk"), 0d, 33d, 9.5d), M_world.P_148((Val)("dusk"), 6d, (-36d), 7.5d), M_world.P_148((Val)("dusk"), (-36d), (-12d), 1.2d), off_725("dusk", 4d, 50d, 2d)), J.A(M_world.P_148((Val)("h2"), 3d, (-3.5d), 1.2d), M_world.P_148((Val)("h4"), (-3d), 3.5d, 1.2d), M_world.P_148((Val)("hush"), (-24d), (-9d), 1.2d), M_world.P_148((Val)("arena"), 0d, 0d, 11d), M_world.P_148((Val)("hush"), 30d, 2d, 1.2d), off_725("hush", 42d, (-6d), 2.5d), M_world.P_148((Val)("hush"), 14d, (-24d), 9d), M_world.P_148((Val)("arena"), 9d, 9d, 1.2d)));
_ = J.Set(J.At(J.Get(SP_726, N.mist, ref S[3180]), 2d), N.y, ref S[3181], ((J.Gn(G_713, N.MIST_Y, ref S[3179]) - 0.85d) + 1d));
_ = J.Set(G_713, N.sparks, ref S[3182], J.A());
{ Arr t260 = J.It(Lib.Object_keys(SP_726)); for (int it260 = 0; it260 < t260.n; it260++) { Val isle_884 = t260.a[it260];
{ _ = J.M(J.GetK(SP_726, isle_884), N.forEach, ref S[3183], J.F2((_159, q_885, i_886) => J.M(J.Get(G_713, N.sparks, ref S[3184]), N.push, ref S[3185], J.New((Val)Sparkling_58, J.Add(isle_884, i_886), isle_884, q_885, s_716))));
} } }
return default(Val);
}
}
}
