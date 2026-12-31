// Written by unity/tools/translate from src/entities.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_entities {
static readonly Site[] S = new Site[3061];
static readonly Lit L0 = new Lit(N.ember, N.gale, N.terra, N.tide);
static readonly Lit L1 = new Lit(N.dark, N.hot, N.k, N.wob);
static readonly Lit L2 = new Lit(N.dark, N.hot, N.k);
static readonly Lit L3 = new Lit(N.terra);
static readonly Lit L4 = new Lit(N.dark, N.wob);
static readonly Lit L5 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.fog);
static readonly Lit L6 = new Lit(N.x, N.y, N.z);
static readonly Lit L7 = new Lit(N.color, N.life, N.size);
static readonly Lit L8 = new Lit(N.map, N.color, N.size, N.transparent, N.blending, N.depthWrite, N.fog, N.sizeAttenuation);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L10 = new Lit(N.color);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L12 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L13 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L14 = new Lit(N.map, N.transparent, N.depthWrite, N.fog);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up, N.gravity);
static readonly Lit L16 = new Lit(N.color, N.life, N.size, N.drag, N.gravity);
static readonly Lit L17 = new Lit(N.color, N.flatShading);
static readonly Lit L18 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.bounce, N.bounceT);
static readonly Lit L19 = new Lit(N.map, N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L20 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L21 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L22 = new Lit(N.color, N.emissive, N.vertexColors, N.rim);
static readonly Lit L23 = new Lit(N.color, N.emissive, N.rim);
static readonly Lit L24 = new Lit(N.color, N.emissive, N.side, N.vertexColors);
static readonly Lit L25 = new Lit(N.color, N.vertexColors);
static readonly Lit L26 = new Lit(N.color, N.emissive, N.roughness, N.metalness);
static readonly Lit L27 = new Lit(N.value);
static readonly Lit L28 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L29 = new Lit(N.body, N.extra);
static readonly Lit L30 = new Lit(N.transparent, N.side, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L31 = new Lit(N.c, N.d, N.hot, N.k, N.op, N.flash, N.t, N.wob);
static readonly Lit L32 = new Lit(N.color, N.transparent, N.fog);
static readonly Lit L33 = new Lit(N.color, N.transparent, N.opacity, N.fog, N.depthWrite);
static readonly Lit L34 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.roughness, N.transparent, N.opacity, N.flatShading);
static readonly Lit L35 = new Lit(N.lx, N.lz);
static readonly Lit L36 = new Lit(N.x, N.z, N.r, N.@base, N.top, N.bottom, N.solid, N.cover);
static readonly Lit L37 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L38 = new Lit(N.x, N.z, N.y, N.obj, N.blades, N.spin, N.vent);
static readonly Lit L39 = new Lit(N.mist, N.gale, N.dusk, N.hush, N.cspout, N.craft, N.chollow, N.wick);
static readonly Lit L40 = new Lit(N.color, N.side);
static readonly Lit L41 = new Lit(N.to, N.pos, N.obj, N.lid, N.glow);
static readonly Lit L42 = new Lit(N.home, N.main, N.mist, N.gale, N.dusk, N.hush);
public static Val v3_31;
public static Val v3b_32;
public static Val WISP_COL_33;
public static Val beaconGeo_34;
public static Val wispGeo_36;
public static Val WISP_SKIN_39;
public static Val WISP_SKIN2_40;
public static Val eyeG_41;
public static Val lookV_45;
public static readonly Cls Wisp_46 = new Cls("Wisp");
public static double MOTE_CAP_47;
public static readonly Cls Motes_48 = new Cls("Motes");
public static readonly Cls Brazier_49 = new Cls("Brazier");
public static readonly Cls Vent_50 = new Cls("Vent");
public static readonly Cls Lantern_51 = new Cls("Lantern");
public static Val sparkTex_53;
public static readonly Cls Sparkling_54 = new Cls("Sparkling");
public static readonly Cls Spring_55 = new Cls("Spring");
public static readonly Cls SeedPod_56 = new Cls("SeedPod");
public static readonly Cls Bramble_57 = new Cls("Bramble");
public static Val gloomGeo_61;
public static Val eyeGeo_62;
public static Val sulkL_63;
public static Val sulkR_64;
public static Val footGeo_65;
public static Val iceGeo_66;
public static Val ice0_67;
public static readonly Cls Gloomling_69 = new Cls("Gloomling");
public static Val WARM_70;
public static Val COOL_71;
public static Val EYE_72;
public static Val EYEHOT_73;
public static Val hornGeo_74;
public static Val shellLip_75;
public static Val shellG_76;
public static readonly Cls Gloomshell_78 = new Cls("Gloomshell");
public static Val wingBody_79;
public static Val wingG_80;
public static readonly Cls Gloomwing_81 = new Cls("Gloomwing");
public static Val daisGeo_84;
public static Val gemGeo_85;
public static Val steleGeo_86;
public static Val glyphGeo_87;
public static readonly Cls Heart_88 = new Cls("Heart");
public static readonly Cls Keeper_89 = new Cls("Keeper");
public static Val kq1_90;
public static Val kq2_91;
public static Val kq3_92;
public static Val ke_93;
public static Val kv_94;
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
public static void Again() { begun = false; v3_31 = default(Val); v3b_32 = default(Val); WISP_COL_33 = default(Val); beaconGeo_34 = default(Val); wispGeo_36 = default(Val); WISP_SKIN_39 = default(Val); WISP_SKIN2_40 = default(Val); eyeG_41 = default(Val); lookV_45 = default(Val); MOTE_CAP_47 = default(double); sparkTex_53 = default(Val); gloomGeo_61 = default(Val); eyeGeo_62 = default(Val); sulkL_63 = default(Val); sulkR_64 = default(Val); footGeo_65 = default(Val); iceGeo_66 = default(Val); ice0_67 = default(Val); WARM_70 = default(Val); COOL_71 = default(Val); EYE_72 = default(Val); EYEHOT_73 = default(Val); hornGeo_74 = default(Val); shellLip_75 = default(Val); shellG_76 = default(Val); wingBody_79 = default(Val); wingG_80 = default(Val); daisGeo_84 = default(Val); gemGeo_85 = default(Val); steleGeo_86 = default(Val); glyphGeo_87 = default(Val); kq1_90 = default(Val); kq2_91 = default(Val); kq3_92 = default(Val); ke_93 = default(Val); kv_94 = default(Val); }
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
Wisp_46.Setup(default(Val));
Wisp_46.ctor = (Fn)J.F3(Wisp_46_ctor).o;
Wisp_46.Method(N.build, J.F1(Wisp_46_build));
Wisp_46.Method(N.pose, J.F4(Wisp_46_pose));
Wisp_46.Method(N.setEvolved, J.F1(Wisp_46_setEvolved));
Wisp_46.Method(N.update, J.F2(Wisp_46_update));
MOTE_CAP_47 = 640d;
Motes_48.Setup(default(Val));
Motes_48.ctor = (Fn)J.F1(Motes_48_ctor).o;
Motes_48.Method(N.add, J.F2(Motes_48_add));
Motes_48.Method(N.update, J.F2(Motes_48_update));
Motes_48.Method(N.kill, J.F1(Motes_48_kill));
Brazier_49.Setup(default(Val));
Brazier_49.ctor = (Fn)J.F3(Brazier_49_ctor).o;
Brazier_49.Method(N.light, J.F2(Brazier_49_light));
Brazier_49.Method(N.kindle, J.F2(Brazier_49_kindle));
Brazier_49.Method(N.snuff, J.F0(Brazier_49_snuff));
Brazier_49.Method(N.update, J.F2(Brazier_49_update));
Brazier_49.Getter(N.radius, J.F0(Brazier_49_get_radius));
Vent_50.Setup(default(Val));
Vent_50.ctor = (Fn)J.F5(Vent_50_ctor).o;
Vent_50.Method(N.update, J.F2(Vent_50_update));
Lantern_51.Setup(default(Val));
Lantern_51.ctor = (Fn)J.F3(Lantern_51_ctor).o;
Lantern_51.Method(N.light, J.F2(Lantern_51_light));
Lantern_51.Method(N.kindle, J.F2(Lantern_51_kindle));
Lantern_51.Method(N.snuff, J.F0(Lantern_51_snuff));
Lantern_51.Method(N.update, J.F1(Lantern_51_update));
Lantern_51.Getter(N.radius, J.F0(Lantern_51_get_radius));
sparkTex_53 = Val.Null;
Sparkling_54.Setup(default(Val));
Sparkling_54.ctor = (Fn)J.F4(Sparkling_54_ctor).o;
Sparkling_54.Method(N.take, J.F0(Sparkling_54_take));
Sparkling_54.Method(N.update, J.F2(Sparkling_54_update));
Spring_55.Setup(default(Val));
Spring_55.ctor = (Fn)J.F3(Spring_55_ctor).o;
Spring_55.Method(N.wake, J.F2(Spring_55_wake));
Spring_55.Method(N.kindle, J.F2(Spring_55_kindle));
Spring_55.Method(N.snuff, J.F0(Spring_55_snuff));
Spring_55.Method(N.update, J.F2(Spring_55_update));
Spring_55.Getter(N.radius, J.F0(Spring_55_get_radius));
SeedPod_56.Setup(default(Val));
SeedPod_56.ctor = (Fn)J.F4(SeedPod_56_ctor).o;
SeedPod_56.Method(N.grow, J.F1(SeedPod_56_grow));
SeedPod_56.Method(N.update, J.F2(SeedPod_56_update));
Bramble_57.Setup(default(Val));
Bramble_57.ctor = (Fn)J.F4(Bramble_57_ctor).o;
Bramble_57.Method(N.ignite, J.F0(Bramble_57_ignite));
Bramble_57.Method(N.douse, J.F0(Bramble_57_douse));
Bramble_57.Method(N.update, J.F2(Bramble_57_update));
gloomGeo_61 = sootGeo_59(0.8d, J.A(J.A(1.2d, 0.18d, 0.62d, 0.62d), J.A(3.6d, 0.62d, 0.42d, 0.5d), J.A(5.6d, 0.6d, 0.46d, 0.5d), J.A(2.4d, 0.95d, 0.26d, 0.42d)), 0.82d);
eyeGeo_62 = (Val)new Three.SphereGeometry(0.13d, 12d, 9d);
sulkL_63 = sulkEye_60(0.17d, (Val)((-1d)), 0.25d, 0.45d);
sulkR_64 = sulkEye_60(0.17d, (Val)(1d), 0.25d, 0.45d);
footGeo_65 = J.M((Val)new Three.SphereGeometry(0.2d, 14d, 9d), N.scale, ref S[1116], 1d, 0.6d, 1.35d);
iceGeo_66 = (Val)new Three.IcosahedronGeometry(1.25d, 0d);
ice0_67 = Val.Null;
Gloomling_69.Setup(default(Val));
Gloomling_69.ctor = (Fn)J.F3(Gloomling_69_ctor).o;
Gloomling_69.Method(N.build, J.F1(Gloomling_69_build));
Gloomling_69.Method(N.blocks, J.F0(Gloomling_69_blocks));
Gloomling_69.Method(N.damage, J.F5(Gloomling_69_damage));
Gloomling_69.Method(N.freeze, J.F1(Gloomling_69_freeze));
Gloomling_69.Method(N.shatter, J.F1(Gloomling_69_shatter));
Gloomling_69.Method(N.die, J.F2(Gloomling_69_die));
Gloomling_69.Method(N.timers, J.F1(Gloomling_69_timers));
Gloomling_69.Method(N.fall, J.F2(Gloomling_69_fall));
Gloomling_69.Method(N.landed, J.F0(Gloomling_69_landed));
Gloomling_69.Method(N.letGo, J.F1(Gloomling_69_letGo));
Gloomling_69.Method(N.notice, J.F1(Gloomling_69_notice));
Gloomling_69.Method(N.tumble, J.F2(Gloomling_69_tumble));
Gloomling_69.Method(N.step, J.F5(Gloomling_69_step));
Gloomling_69.Method(N.bonk, J.F1(Gloomling_69_bonk));
Gloomling_69.Method(N.fight, J.F2(Gloomling_69_fight));
Gloomling_69.Method(N.update, J.F2(Gloomling_69_update));
Gloomling_69.Method(N.pose, J.F1(Gloomling_69_pose));
WARM_70 = (Val)new Three.Color(16738842d);
COOL_71 = (Val)new Three.Color(1576750d);
EYE_72 = (Val)new Three.Color(15788287d);
EYEHOT_73 = (Val)new Three.Color(16760896d);
_ = J.Set(J.Get((Val)Gloomling_69, N.prototype, ref S[1883]), N.fightPose, ref S[1884], J.F1((self62, dt_464) => { Val p_465 = J.Get(self62, N.pos, ref S[1818]);
Val m_466 = J.Get(self62, N.mode, ref S[1819]);
Val o_467 = J.Get(self62, N.obj, ref S[1820]);
Val still_468 = (J.T(out Val t146, J.Get(self62, N.air, ref S[1821])) ? t146 : (Val)((J.Gn(self62, N.stun, ref S[1823]) > 0d)));
_ = J.Set(self62, N.hopT, ref S[1825], Lib.Max(0d, ((J.T(out double t147, J.Gn(self62, N.hopT, ref S[1824])) ? t147 : 0d) - J.N(dt_464))));
double heat_469 = (J.Eq(m_466, (Val)("tell")) ? (1d - (Lib.Max(0d, J.Gn(self62, N.mt, ref S[1826])) / 0.62d)) : (J.Eq(m_466, (Val)("lunge")) ? 1d : 0d));
_ = J.Set(self62, N.heat, ref S[1827], heat_469);
double y_470 = 0d;
double sy_471 = 1d;
double sxz_472 = 1d;
double shake_473 = 0d;
if (J.T(still_468)) { } else if (J.Eq(m_466, (Val)("tell"))) { _ = (sy_471 = (1d - (0.45d * Lib.Min(1d, (heat_469 * 2.2d)))));
_ = (sxz_472 = (1d + (0.22d * Lib.Min(1d, (heat_469 * 2.2d)))));
_ = (shake_473 = (0.07d * heat_469));
} else if (J.Eq(m_466, (Val)("lunge"))) { _ = (sy_471 = 0.92d);
_ = (y_470 = (Lib.Sin((Lib.Max(0d, Lib.Min(1d, (1d - (J.Gn(self62, N.mt, ref S[1828]) / 0.5d)))) * Math.PI)) * 0.8d));
} else if (J.Eq(m_466, (Val)("rest"))) { _ = (sy_471 = (0.85d + (Lib.Sin((J.N(J.Get(self62, N.t, ref S[1829])) * 16d)) * 0.05d)));
} else if (!J.Eq(m_466, (Val)("down"))) { _ = (y_470 = (Math.Abs(Lib.Sin((J.N(J.Get(self62, N.t, ref S[1830])) * 6d))) * 0.45d));
_ = (sy_471 = (1d + (Lib.Sin((J.N(J.Get(self62, N.t, ref S[1831])) * 12d)) * 0.08d)));
_ = (sxz_472 = (1d / sy_471));
}




if ((J.Gn(self62, N.hopT, ref S[1833]) > 0d)) { _ = (y_470 += (Lib.Sin(((J.Gn(self62, N.hopT, ref S[1834]) / 0.35d) * Math.PI)) * 0.9d));
}
bool down_474 = J.Eq(m_466, (Val)("down"));
double want_475 = (down_474 ? Math.PI : 0d);
_ = J.Set(J.Tmp(out Val t148, J.Get(o_467, N.rotation, ref S[1835])), N.z, ref S[1839], (J.Zn(t148, ref S[1836]) + ((want_475 - J.Zn(J.Get(o_467, N.rotation, ref S[1837]), ref S[1838])) * Lib.Min(1d, (J.N(dt_464) * 14d)))));
double over_476 = (Lib.Sin((J.Zn(J.Get(o_467, N.rotation, ref S[1840]), ref S[1841]) / 2d)) * J.Yn(J.Get(o_467, N.scale, ref S[1842]), ref S[1843]));
if (down_474) { _ = J.Set(J.Tmp(out Val t149, J.Get(o_467, N.rotation, ref S[1844])), N.y, ref S[1847], (J.Yn(t149, ref S[1845]) + (Lib.Sin((J.N(J.Get(self62, N.t, ref S[1846])) * 14d)) * 0.05d)));
if ((Lib.Random() < (J.N(dt_464) * 9d))) { double a_477 = (J.N(J.Get(self62, N.t, ref S[1848])) * 5d);
_ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1849], (J.Xn(p_465, ref S[1850]) + (Lib.Cos(a_477) * 0.9d)), (J.Yn(p_465, ref S[1851]) + 1.9d), (J.Zn(p_465, ref S[1852]) + (Lib.Sin(a_477) * 0.9d))), J.O(L6, 0d, 0.4d, 0d), J.O(L7, 16769146d, 0.5d, 0.35d));
}
}
_ = J.M(J.Get(o_467, N.position, ref S[1853]), N.set, ref S[1854], (J.Xn(p_465, ref S[1855]) + ((Lib.Random() - 0.5d) * shake_473)), ((J.Yn(p_465, ref S[1856]) + y_470) + (over_476 * 1.5d)), (J.Zn(p_465, ref S[1857]) + ((Lib.Random() - 0.5d) * shake_473)));
_ = J.M(J.Get(J.Get(self62, N.body, ref S[1858]), N.scale, ref S[1859]), N.set, ref S[1860], sxz_472, (sy_471 * ((J.Gn(self62, N.hitT, ref S[1862]) > 0d) ? 0.6d : 1d)), (J.Eq(m_466, (Val)("lunge")) ? 1.35d : sxz_472));
_ = J.Set(J.Get(J.Get(self62, N.body, ref S[1865]), N.position, ref S[1866]), N.y, ref S[1867], (0.75d * (J.Eq(m_466, (Val)("tell")) ? (0.35d + (0.65d * sy_471)) : 1d)));
if ((J.Gn(self62, N.hitT, ref S[1869]) > 0d)) { _ = J.M(J.Get(J.Get(J.Get(self62, N.body, ref S[1870]), N.material, ref S[1871]), N.emissive, ref S[1872]), N.setHex, ref S[1873], 16777215d);
} else { _ = J.M(J.M(J.Get(J.Get(J.Get(self62, N.body, ref S[1874]), N.material, ref S[1875]), N.emissive, ref S[1876]), N.copy, ref S[1877], COOL_71), N.lerp, ref S[1878], WARM_70, (heat_469 * 0.85d));
}
_ = J.M(J.M(J.Get(J.Get(self62, N.eyeM, ref S[1879]), N.color, ref S[1880]), N.copy, ref S[1881], EYE_72), N.lerp, ref S[1882], EYEHOT_73, heat_469);
return default(Val);
}));
hornGeo_74 = J.C(J.F0((_63) => { Val g_478 = (Val)new Three.CylinderGeometry(0.012d, 0.17d, 0.62d, 14d, 8d);
Val p_479 = J.Get(J.Get(g_478, N.attributes, ref S[1885]), N.position, ref S[1886]);
{ double i_480 = 0d;
for (; (i_480 < J.N(J.Get(p_479, N.count, ref S[1888]))); i_480++) { { double t_481 = ((J.N(J.M(p_479, N.getY, ref S[1889], i_480)) / 0.62d) + 0.5d);
_ = J.M(p_479, N.setXYZ, ref S[1890], i_480, (J.N(J.M(p_479, N.getX, ref S[1891], i_480)) + ((t_481 * t_481) * 0.16d)), (J.N(J.M(p_479, N.getY, ref S[1892], i_480)) + 0.27d), J.M(p_479, N.getZ, ref S[1893], i_480));
} } }
_ = J.M(g_478, N.computeVertexNormals, ref S[1894]);
return g_478;
}));
shellLip_75 = (Val)new Three.TorusGeometry(0.95d, 0.085d, 10d, 36d);
shellG_76 = default(Val);
Gloomshell_78.Setup((Val)Gloomling_69);
Gloomshell_78.ctor = (Fn)J.F3(Gloomshell_78_ctor).o;
Gloomshell_78.Method(N.build, J.F1(Gloomshell_78_build));
Gloomshell_78.Method(N.blocks, J.F1(Gloomshell_78_blocks));
Gloomshell_78.Method(N.landed, J.F0(Gloomshell_78_landed));
Gloomshell_78.Method(N.update, J.F2(Gloomshell_78_update));
wingBody_79 = sootGeo_59(0.55d, J.A(J.A(0.15d, 0.62d, 0.5d, 0.42d), J.A(2.99d, 0.62d, 0.5d, 0.42d), J.A(1.57d, 2.4d, 0.2d, 0.5d)), 1d);
wingG_80 = J.C(J.F0((_69) => { Val g_512 = (Val)new Three.PlaneGeometry(1d, 1d, 24d, 7d);
Val p_513 = J.Get(J.Get(g_512, N.attributes, ref S[1975]), N.position, ref S[1976]);
Val c_514 = J.A();
{ double i_515 = 0d;
for (; (i_515 < J.N(J.Get(p_513, N.count, ref S[1978]))); i_515++) { { double u_516 = (J.N(J.M(p_513, N.getX, ref S[1979], i_515)) + 0.5d);
double t_517 = (0.5d - J.N(J.M(p_513, N.getY, ref S[1980], i_515)));
double f_518 = (u_516 * 3d);
double sc_519 = Math.Abs(Lib.Sin((f_518 * Math.PI)));
double front_520 = ((0.34d + (0.34d * Lib.Sin((u_516 * 2.2d)))) - ((0.62d * u_516) * u_516));
double back_521 = ((((-0.52d) - (0.14d * Lib.Sin((u_516 * 3.1d)))) + ((0.2d * sc_519) * (1d - (u_516 * 0.4d)))) + (0.5d * Math.Pow(u_516, 5d)));
double z_522 = (front_520 + ((back_521 - front_520) * t_517));
double bone_523 = Lib.Max(0d, (1d - Lib.Min((Math.Abs((f_518 - Lib.Round(f_518))) * 9d), (t_517 * 9d))));
_ = J.M(p_513, N.setXYZ, ref S[1981], i_515, (u_516 * 1.95d), (((0.32d * Lib.Sin((u_516 * 2.4d))) - (((0.12d * sc_519) * t_517) * (1d - u_516))) + (bone_523 * 0.02d)), z_522);
double q_524 = (0.35d + (0.65d * bone_523));
_ = J.M(c_514, N.push, ref S[1982], ((0.16d * q_524) + (0.14d * t_517)), ((0.1d * q_524) + (0.07d * t_517)), ((0.26d * q_524) + (0.3d * t_517)));
} } }
_ = J.M(g_512, N.setAttribute, ref S[1983], "color", (Val)new Three.Float32BufferAttribute(c_514, 3d));
_ = J.M(g_512, N.computeVertexNormals, ref S[1984]);
return g_512;
}));
Gloomwing_81.Setup((Val)Gloomling_69);
Gloomwing_81.ctor = (Fn)J.F3(Gloomwing_81_ctor).o;
Gloomwing_81.Method(N.build, J.F1(Gloomwing_81_build));
Gloomwing_81.Method(N.update, J.F2(Gloomwing_81_update));
Gloomwing_81.Method(N.pose, J.F0(Gloomwing_81_pose));
Gloomwing_81.Method(N.landed, J.F0(Gloomwing_81_landed));
Gloomwing_81.Method(N.damage, J.F5(Gloomwing_81_damage));
daisGeo_84 = once_83(J.F0((_77) => { Val g_569 = (Val)new Three.RingGeometry(0.001d, 1d, 120d, 44d);
Val p_570 = J.Get(J.Get(g_569, N.attributes, ref S[2184]), N.position, ref S[2185]);
Val c_571 = J.A();
{ double i_572 = 0d;
for (; (i_572 < J.N(J.Get(p_570, N.count, ref S[2187]))); i_572++) { { double q_573 = Lib.Hypot(J.N(J.M(p_570, N.getX, ref S[2188], i_572)), J.N(J.M(p_570, N.getY, ref S[2189], i_572)));
double a_574 = Lib.Atan2(J.N(J.M(p_570, N.getY, ref S[2190], i_572)), J.N(J.M(p_570, N.getX, ref S[2191], i_572)));
double r_575 = (q_573 * 6.05d);
double y_576 = ((r_575 < 4.95d) ? 0.45d : ((r_575 < 5.15d) ? (0.45d - ((r_575 - 4.95d) * 0.9d)) : ((r_575 < 5.6d) ? 0.26d : (0.26d - ((r_575 - 5.6d) * 1.9d)))));
double seam_577 = 0d;
{ Arr t174 = (kept85 ??= J.It(J.A(1.5d, 3.05d, 3.75d, 4.95d))); for (int it174 = 0; it174 < t174.n; it174++) { Val e_582 = t174.a[it174];
{ _ = (seam_577 = Lib.Max(seam_577, (1d - (Math.Abs((r_575 - J.N(e_582))) / 0.09d))));
} } }
double n_578 = ((r_575 < 1.5d) ? 0d : ((r_575 < 3.05d) ? 9d : ((r_575 < 3.75d) ? 0d : ((r_575 < 5d) ? 18d : 24d))));
if (J.T(n_578)) { double u_583 = ((((a_574 / 6.2832d) * n_578) + 100.31d) % 1d);
double d_584 = (((Lib.Min(u_583, (1d - u_583)) / n_578) * 6.2832d) * r_575);
_ = (seam_577 = Lib.Max(seam_577, (1d - (d_584 / 0.07d))));
}
_ = (seam_577 = Lib.Max(0d, seam_577));
double w_579 = (J.T(n_578) ? Math.Floor((((a_574 / 6.2832d) * n_578) + 100.31d)) : 0d);
double tone_580 = (0.88d + (0.16d * Math.Abs(Lib.Sin(((w_579 * 12.9d) + n_578)))));
_ = (y_576 = (y_576 - (seam_577 * 0.05d)));
_ = J.M(p_570, N.setXYZ, ref S[2192], i_572, (Lib.Cos(a_574) * r_575), y_576, ((-Lib.Sin(a_574)) * r_575));
double t_581 = (tone_580 * (1d - (seam_577 * 0.5d)));
_ = J.M(c_571, N.push, ref S[2193], t_581, t_581, t_581);
} } }
_ = J.M(g_569, N.setAttribute, ref S[2194], "color", (Val)new Three.Float32BufferAttribute(c_571, 3d));
_ = J.M(g_569, N.computeVertexNormals, ref S[2195]);
return g_569;
}));
gemGeo_85 = once_83(J.F0((_78) => { double N_586 = default(double);
Val pos_587 = default(Val);
Val R_585 = J.A(J.A(0.001d, (-3.3d)), J.A(0.72d, (-1.5d)), J.A(1.42d, (-0.1d)), J.A(1.42d, 0.25d), J.A(0.95d, 1.7d), J.A(0.34d, 2.75d), J.A(0.001d, 3.1d));
N_586 = 7d;
pos_587 = J.A();
Val idx_588 = J.A();
_ = J.M(R_585, N.forEach, ref S[2196], J.F2((_79, p79_0, k_598) => { Val r_596 = J.At(p79_0, 0d);
Val y_597 = J.At(p79_0, 1d);
{ double i_599 = 0d;
for (; (i_599 < N_586); i_599++) { { double a_600 = (((i_599 + ((J.N(k_598) % 2d) * 0.5d)) / N_586) * 6.2832d);
double j_601 = (1d + (0.09d * Lib.Sin(((i_599 * 4.1d) + (J.N(k_598) * 2.3d)))));
_ = J.M(pos_587, N.push, ref S[2197], ((Lib.Cos(a_600) * J.N(r_596)) * j_601), J.Add(y_597, (Val)((0.12d * Lib.Sin(J.N(J.Add((Val)((i_599 * 2.7d)), k_598)))))), ((Lib.Sin(a_600) * J.N(r_596)) * j_601));
} } }
return default(Val);
}));
{ double k_602 = 0d;
for (; (k_602 < (J.Len(R_585) - 1d)); k_602++) { { { double i_603 = 0d;
for (; (i_603 < N_586); i_603++) { { double j_604 = ((i_603 + 1d) % N_586);
double a_605 = ((k_602 * N_586) + i_603);
double b_606 = ((k_602 * N_586) + j_604);
double c_607 = (a_605 + N_586);
double d_608 = (b_606 + N_586);
if (J.T((k_602 % 2d))) { _ = J.M(idx_588, N.push, ref S[2198], a_605, d_608, b_606, a_605, c_607, d_608);
} else { _ = J.M(idx_588, N.push, ref S[2199], a_605, c_607, b_606, b_606, c_607, d_608);
}
} } }
} } }
Val g_589 = (Val)new Three.BufferGeometry();
_ = J.M(g_589, N.setAttribute, ref S[2200], "position", (Val)new Three.Float32BufferAttribute(pos_587, 3d));
_ = J.M(g_589, N.setIndex, ref S[2201], idx_588);
Val f_590 = J.M(g_589, N.toNonIndexed, ref S[2202]);
Val P_591 = J.Get(J.Get(f_590, N.attributes, ref S[2203]), N.position, ref S[2204]);
Val A_592 = (Val)new Three.Vector3();
Val B_593 = (Val)new Three.Vector3();
Val C_594 = (Val)new Three.Vector3();
Val N1_595 = (Val)new Three.Vector3();
{ double i_609 = 0d;
for (; (i_609 < J.N(J.Get(P_591, N.count, ref S[2206]))); _ = (i_609 += 3d)) { { _ = J.M(A_592, N.fromBufferAttribute, ref S[2207], P_591, i_609);
_ = J.M(B_593, N.fromBufferAttribute, ref S[2208], P_591, (i_609 + 1d));
_ = J.M(C_594, N.fromBufferAttribute, ref S[2209], P_591, (i_609 + 2d));
_ = J.M(J.M(J.M(N1_595, N.copy, ref S[2210], B_593), N.sub, ref S[2211], A_592), N.cross, ref S[2212], J.M(J.M(v3_31, N.copy, ref S[2213], C_594), N.sub, ref S[2214], A_592));
if ((J.N(J.M(N1_595, N.dot, ref S[2219], J.M(J.M(J.M(v3_31, N.copy, ref S[2220], A_592), N.add, ref S[2221], B_593), N.add, ref S[2222], C_594))) < 0d)) { _ = J.M(P_591, N.setXYZ, ref S[2223], (i_609 + 1d), J.X(C_594, ref S[2224]), J.Y(C_594, ref S[2225]), J.Z(C_594, ref S[2226]));
_ = J.M(P_591, N.setXYZ, ref S[2227], (i_609 + 2d), J.X(B_593, ref S[2228]), J.Y(B_593, ref S[2229]), J.Z(B_593, ref S[2230]));
}
} } }
_ = J.M(f_590, N.computeVertexNormals, ref S[2231]);
return f_590;
}));
steleGeo_86 = once_83(J.F0((_80) => { Val g_610 = (Val)new Three.BoxGeometry(0.62d, 2.5d, 1.15d, 6d, 16d, 10d);
Val p_611 = J.Get(J.Get(g_610, N.attributes, ref S[2232]), N.position, ref S[2233]);
{ double i_612 = 0d;
for (; (i_612 < J.N(J.Get(p_611, N.count, ref S[2235]))); i_612++) { { double x_613 = J.N(J.M(p_611, N.getX, ref S[2236], i_612));
double y_614 = (J.N(J.M(p_611, N.getY, ref S[2237], i_612)) + 1.25d);
double z_615 = J.N(J.M(p_611, N.getZ, ref S[2238], i_612));
double t_616 = (y_614 / 2.5d);
double u_617 = (z_615 / 0.575d);
double w_618 = (1.12d - (0.22d * t_616));
double top_619 = ((2.62d - ((0.5d * u_617) * u_617)) + (0.12d * u_617));
_ = (y_614 = (Lib.Min(y_614, 1.7d) + ((Lib.Max(0d, (y_614 - 1.7d)) / 0.8d) * (top_619 - 1.7d))));
double k_620 = (Math.Pow(Lib.Max((Math.Abs(x_613) / 0.31d), 0d), 6d) * Math.Pow(Math.Abs(u_617), 6d));
_ = (x_613 = (x_613 * (w_618 * (1d - (k_620 * 0.22d)))));
_ = (z_615 = (z_615 * ((w_618 * (1d - (k_620 * 0.1d))) + (0.03d * Lib.Sin(((y_614 * 5d) + (x_613 * 3d)))))));
_ = J.M(p_611, N.setXYZ, ref S[2239], i_612, (x_613 + (0.02d * Lib.Sin(((y_614 * 4d) + (z_615 * 5d))))), y_614, z_615);
} } }
_ = J.M(g_610, N.computeVertexNormals, ref S[2240]);
return g_610;
}));
glyphGeo_87 = once_83(J.F1((_81, k_621) => { Val L_622 = J.GetK(J.A(J.M((Val)J.A0().AddAll(Lib.Array(15d)), N.map, ref S[2241], J.F2((_82, __629, i_630) => { double a_631 = ((J.N(i_630) / 14d) * Math.PI);
return J.A((Lib.Cos(a_631) * 0.2d), (1.25d + (Lib.Sin(a_631) * 0.2d)));
})), J.M((Val)J.A0().AddAll(Lib.Array(30d)), N.map, ref S[2242], J.F2((_83, __632, i_633) => { double a_634 = ((J.N(i_633) / 29d) * 11d);
double r_635 = (0.03d + ((J.N(i_633) / 29d) * 0.25d));
return J.A((Lib.Cos(a_634) * r_635), (1.45d + (Lib.Sin(a_634) * r_635)));
})), J.A(J.A(0d, 0.95d), J.A(0.02d, 1.2d), J.A(0d, 1.45d), J.A((-0.12d), 1.62d), J.A((-0.27d), 1.68d))), k_621);
Val M_623 = J.GetK(J.A(J.A(J.A((-0.3d), 1.22d), J.A(0d, 1.22d), J.A(0.3d, 1.22d)), J.A(J.A((-0.2d), 1d), J.A(0d, 0.98d), J.A(0.2d, 1d)), J.A(J.A(0d, 1.38d), J.A(0.12d, 1.56d), J.A(0.27d, 1.6d))), k_621);
Val X_624 = J.GetK(J.A(J.A(J.A(0d, 1.6d), J.A(0d, 1.68d), J.A(0d, 1.76d)), Val.Null, Val.Null), k_621);
Val o_625 = J.A();
{ Arr t175 = J.It(J.A(L_622, M_623, X_624)); for (int it175 = 0; it175 < t175.n; it175++) { Val l_636 = t175.a[it175];
{ if (J.T(l_636)) { { Arr t176 = (kept86 ??= J.It(J.A((-1d), 1d))); for (int it176 = 0; it176 < t176.n; it176++) { Val s_637 = t176.a[it176];
{ _ = J.M(o_625, N.push, ref S[2243], (Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(J.M(l_636, N.map, ref S[2244], J.F1((_84, p84_0) => { Val z_638 = J.At(p84_0, 0d);
Val y_639 = J.At(p84_0, 1d);
return (Val)new Three.Vector3((J.N(s_637) * (0.345d - (J.N(y_639) * 0.02d))), y_639, z_638); }))), 30d, 0.036d, 6d));
} } }
}
} } }
Val pos_626 = J.A();
Val idx_627 = J.A();
{ Arr t177 = J.It(o_625); for (int it177 = 0; it177 < t177.n; it177++) { Val g_640 = t177.a[it177];
{ double b_641 = (J.Len(pos_626) / 3d);
_ = J.MN(pos_626, N.push, ref S[2248], J.A0().AddAll(J.Get(J.Get(J.Get(g_640, N.attributes, ref S[2245]), N.position, ref S[2246]), N.array, ref S[2247])));
{ Arr t178 = J.It(J.Get(J.Get(g_640, N.index, ref S[2249]), N.array, ref S[2250])); for (int it178 = 0; it178 < t178.n; it178++) { Val i_642 = t178.a[it178];
{ _ = J.M(idx_627, N.push, ref S[2251], J.Add((Val)(b_641), i_642));
} } }
} } }
Val g_628 = (Val)new Three.BufferGeometry();
_ = J.M(g_628, N.setAttribute, ref S[2252], "position", (Val)new Three.Float32BufferAttribute(pos_626, 3d));
_ = J.M(g_628, N.setIndex, ref S[2253], idx_627);
return g_628;
}));
Heart_88.Setup(default(Val));
Heart_88.ctor = (Fn)J.F3(Heart_88_ctor).o;
Heart_88.Method(N.setProgress, J.F1(Heart_88_setProgress));
Heart_88.Method(N.update, J.F2(Heart_88_update));
Keeper_89.Setup(default(Val));
Keeper_89.ctor = (Fn)J.F3(Keeper_89_ctor).o;
Keeper_89.Method(N.greet, J.F0(Keeper_89_greet));
Keeper_89.Method(N.update, J.F2(Keeper_89_update));
kq1_90 = (Val)new Three.Quaternion();
kq2_91 = (Val)new Three.Quaternion();
kq3_92 = (Val)new Three.Quaternion();
ke_93 = (Val)new Three.Euler();
kv_94 = (Val)new Three.Vector3();
return default(Val);
}
public static Val Wisp_46_ctor(Val self, Val kind_149, Val pos_150, Val scene_151) { _ = J.Set(self, N.kind, ref S[1], kind_149);
_ = J.Set(self, N.color, ref S[2], J.GetK(WISP_COL_33, kind_149));
_ = J.Set(self, N.friend, ref S[3], false);
_ = J.Set(self, N.home, ref S[5], J.M(pos_150, N.clone, ref S[4]));
_ = J.Set(self, N.t, ref S[6], (Lib.Random() * 10d));
_ = J.Set(self, N.slot, ref S[7], 0d);
_ = J.Set(self, N.pulse, ref S[8], 0d);
_ = J.Set(self, N.obj, ref S[9], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.obj, ref S[10]), N.position, ref S[11]), N.copy, ref S[12], pos_150);
_ = J.Set(self, N.glow, ref S[14], M_fx.glowSprite_24(J.Get(self, N.color, ref S[13]), 3.2d, 0.75d));
_ = J.M(J.Get(self, N.obj, ref S[15]), N.add, ref S[16], J.Get(self, N.glow, ref S[17]));
_ = J.M(self, N.build, ref S[18], kind_149);
_ = J.Set(J.Get(self, N.glow, ref S[20]), N.renderOrder, ref S[21], 17d);
_ = J.Set(self, N.beam, ref S[23], M_fx.lightBeam_29(J.Get(self, N.color, ref S[22]), 14d, 0.8d));
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[26]), N.position, ref S[27]), N.y, ref S[28], (-1.6d));
_ = J.M(J.Get(self, N.obj, ref S[29]), N.add, ref S[30], J.Get(self, N.beam, ref S[31]));
_ = J.M(scene_151, N.add, ref S[32], J.Get(self, N.obj, ref S[33]));
_ = J.Set(self, N.evo, ref S[34], false);
return default(Val);
}
public static Val Wisp_46_build(Val self, Val kind_152) { Val f_155 = default(Val);
Val S_153 = wispShape_37(kind_152);
Val sk_154 = J.GetK(WISP_SKIN_39, kind_152);
f_155 = J.Set(self, N.face, ref S[35], (Val)new Three.Group());
_ = J.M(J.Get(self, N.obj, ref S[36]), N.add, ref S[37], f_155);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[40]), N.userData, ref S[41]), N.crisp, ref S[42], true);
_ = J.Set(self, N.fades, ref S[43], J.A());
Val add_156(Val g_161, Val m_162, double o_163) { Val x_164 = (Val)new Three.Mesh(g_161, m_162);
_ = J.M(f_155, N.add, ref S[44], x_164);
_ = J.Set(x_164, N.renderOrder, ref S[45], 21d);
_ = J.Set(J.Get(x_164, N.userData, ref S[47]), N.crisp, ref S[48], true);
_ = J.M(J.Get(self, N.fades, ref S[49]), N.push, ref S[50], J.A(m_162, o_163));
return x_164;
}
_ = J.Set(self, N.skin, ref S[52], wispMat_38((J.NN(out Val t5, J.GetK(WISP_SKIN2_40, kind_152)) ? t5 : J.Get(self, N.color, ref S[51])), sk_154));
_ = add_156(J.Get(S_153, N.body, ref S[53]), J.Get(self, N.skin, ref S[54]), 1d);
if (J.T(J.Get(S_153, N.extra, ref S[55]))) { _ = J.Set(self, N.trim, ref S[56], wispMat_38((Val)((J.Eq(kind_152, (Val)("terra")) ? 10147914d : 13170431d)), (J.Eq(kind_152, (Val)("terra")) ? J.O(L1, 4885034d, 14221210d, 0.2d, 0.03d) : J.O(L4, 6998250d, 0.05d))));
{ Arr t6 = J.It(J.Get(S_153, N.extra, ref S[57])); for (int it6 = 0; it6 < t6.n; it6++) { Val g_165 = t6.a[it6];
{ _ = add_156(g_165, J.Get(self, N.trim, ref S[58]), 1d);
} } }
}
Val em_157 = eyeM_42();
Val gm_158 = glintM_43();
Val bm_159 = blushM_44((J.Eq(kind_152, (Val)("tide")) ? 10128127d : (J.Eq(kind_152, (Val)("terra")) ? 14195322d : 16743018d)));
_ = J.Set(self, N.eyes, ref S[59], J.A());
{ Arr t7 = (kept81 ??= J.It(J.A((-1d), 1d))); for (int it7 = 0; it7 < t7.n; it7++) { Val s_166 = t7.a[it7];
{ Val e_167 = add_156(eyeG_41, em_157, 1d);
_ = J.M(J.Get(e_167, N.position, ref S[60]), N.set, ref S[61], (J.N(s_166) * 0.145d), (-0.06d), 0.365d);
_ = J.M(J.Get(e_167, N.scale, ref S[62]), N.set, ref S[63], 0.055d, 0.082d, 0.03d);
_ = J.Set(J.Get(e_167, N.rotation, ref S[65]), N.y, ref S[66], (J.N(s_166) * 0.35d));
_ = J.M(J.Get(self, N.eyes, ref S[67]), N.push, ref S[68], e_167);
Val g_168 = add_156(eyeG_41, gm_158, 1d);
_ = J.M(J.Get(g_168, N.position, ref S[69]), N.set, ref S[70], ((J.N(s_166) * 0.145d) - 0.018d), (-0.03d), 0.393d);
_ = J.M(J.Get(g_168, N.scale, ref S[71]), N.set, ref S[72], 0.02d, 0.024d, 0.01d);
_ = J.Set(g_168, N.renderOrder, ref S[73], 22d);
Val b_169 = add_156(eyeG_41, bm_159, 0.5d);
_ = J.M(J.Get(b_169, N.position, ref S[74]), N.set, ref S[75], (J.N(s_166) * 0.245d), (-0.155d), 0.318d);
_ = J.M(J.Get(b_169, N.scale, ref S[76]), N.set, ref S[77], 0.055d, 0.032d, 0.012d);
_ = J.Set(J.Get(b_169, N.rotation, ref S[79]), N.y, ref S[80], (J.N(s_166) * 0.65d));
} } }
Val mo_160 = add_156((Val)new Three.TorusGeometry(0.045d, 0.012d, 6d, 12d, Math.PI), em_157, 1d);
_ = J.M(J.Get(mo_160, N.position, ref S[81]), N.set, ref S[82], 0d, (-0.135d), 0.392d);
_ = J.Set(J.Get(mo_160, N.rotation, ref S[84]), N.z, ref S[85], Math.PI);
return default(Val);
}
public static Val Wisp_46_pose(Val self, Val dt_170, Val size_171, Val op_172, Val at_173) { Val f_174 = J.Get(self, N.face, ref S[86]);
Val p_175 = J.Get(J.Get(self, N.obj, ref S[87]), N.position, ref S[88]);
double yaw_176 = Lib.Atan2((J.Xn(at_173, ref S[89]) - J.Xn(p_175, ref S[90])), (J.Zn(at_173, ref S[91]) - J.Zn(p_175, ref S[92])));
double d_177 = (yaw_176 - J.N((J.NN(out Val t11, J.Get(self, N.yaw, ref S[93])) ? t11 : (Val)J.Set(self, N.yaw, ref S[94], yaw_176))));
_ = (d_177 = Lib.Atan2(Lib.Sin(d_177), Lib.Cos(d_177)));
_ = J.Set(self, N.yaw, ref S[96], (J.Gn(self, N.yaw, ref S[95]) + (d_177 * Lib.Min(1d, (J.N(dt_170) * 6d)))));
_ = J.M(J.Get(f_174, N.rotation, ref S[97]), N.set, ref S[98], (Lib.Sin((J.N(J.Get(self, N.t, ref S[99])) * 1.7d)) * 0.06d), J.Get(self, N.yaw, ref S[100]), (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[101])) * 2.1d)), J.Get(self, N.slot, ref S[102])))) * 0.1d));
double sq_178 = ((1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[103])) * 3.1d)) * 0.035d)) + (J.Gn(self, N.pulse, ref S[104]) * 0.12d));
_ = J.M(J.Get(f_174, N.scale, ref S[105]), N.set, ref S[106], (J.N(size_171) / Math.Sqrt(sq_178)), (J.N(size_171) * sq_178), (J.N(size_171) / Math.Sqrt(sq_178)));
_ = J.Set(f_174, N.visible, ref S[107], (J.N(op_172) > 0.02d));
double bl_179 = (((J.N(J.Get(self, N.t, ref S[109])) % 3.7d) < 0.12d) ? 0.12d : 0.88d);
{ Arr t12 = J.It(J.Get(self, N.eyes, ref S[110])); for (int it12 = 0; it12 < t12.n; it12++) { Val e_180 = t12.a[it12];
{ _ = J.Set(J.Get(e_180, N.scale, ref S[112]), N.y, ref S[113], (0.082d * bl_179));
} } }
{ Arr t14 = J.It(J.Get(self, N.fades, ref S[114])); for (int it14 = 0; it14 < t14.n; it14++) { Val m_181 = J.At(t14.a[it14], 0d);
Val o_182 = J.At(t14.a[it14], 1d);
{ if (J.T(J.Get(m_181, N.uniforms, ref S[115]))) { _ = J.Set(J.Get(J.Get(m_181, N.uniforms, ref S[118]), N.op, ref S[119]), N.value, ref S[120], (J.N(op_172) * J.N(o_182)));
_ = J.Set(J.Get(J.Get(m_181, N.uniforms, ref S[125]), N.t, ref S[126]), N.value, ref S[127], J.Add(J.Get(self, N.t, ref S[123]), (Val)((J.N(J.Get(self, N.slot, ref S[124])) * 3d))));
_ = J.Set(J.Get(J.Get(m_181, N.uniforms, ref S[131]), N.flash, ref S[132]), N.value, ref S[133], Lib.Min(1d, J.Gn(self, N.pulse, ref S[130])));
} else { _ = J.Set(m_181, N.opacity, ref S[134], (J.N(op_172) * J.N(o_182)));
}
} } }
return default(Val);
}
public static Val Wisp_46_setEvolved(Val self, Val e_183) { if (J.Eq(e_183, J.Get(self, N.evo, ref S[135]))) { return default(Val);
}
_ = J.Set(self, N.evo, ref S[136], e_183);
if ((J.T(e_183) && !J.T(J.Get(self, N.ring, ref S[137])))) { Val mat_184 = (Val)new Three.MeshBasicMaterial(J.O(L5, J.Get(self, N.color, ref S[138]), true, 0.85d, Three.AdditiveBlending, false, false));
_ = J.Set(self, N.ring, ref S[139], (Val)new Three.Group());
_ = J.Set(J.Get(self, N.ring, ref S[141]), N.renderOrder, ref S[142], 22d);
Val a_185 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.62d, 0.05d, 6d, 28d), mat_184);
Val b_186 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.5d, 0.035d, 6d, 24d), mat_184);
_ = J.Set(J.Get(b_186, N.rotation, ref S[144]), N.x, ref S[145], 1.2d);
_ = J.M(J.Get(self, N.ring, ref S[146]), N.add, ref S[147], a_185, b_186);
_ = J.M(J.Get(self, N.obj, ref S[148]), N.add, ref S[149], J.Get(self, N.ring, ref S[150]));
_ = J.Set(self, N.halo, ref S[151], M_fx.glowSprite_24((Val)(16777215d), 1.6d, 0.35d));
_ = J.M(J.Get(self, N.obj, ref S[152]), N.add, ref S[153], J.Get(self, N.halo, ref S[154]));
}
if (J.T(J.Get(self, N.ring, ref S[155]))) { _ = J.Set(J.Get(self, N.ring, ref S[157]), N.visible, ref S[158], e_183);
_ = J.Set(J.Get(self, N.halo, ref S[160]), N.visible, ref S[161], e_183);
}
return default(Val);
}
public static Val Wisp_46_update(Val self, Val dt_187, Val G_188) { _ = J.Set(self, N.t, ref S[163], J.Add(J.Get(self, N.t, ref S[162]), dt_187));
_ = J.Set(self, N.pulse, ref S[165], Lib.Max(0d, (J.Gn(self, N.pulse, ref S[164]) - (J.N(dt_187) * 2d))));
if ((J.T(J.Get(self, N.ring, ref S[166])) && J.T(J.Get(self, N.evo, ref S[167])))) { _ = J.Set(J.Tmp(out Val t22, J.Get(J.Get(self, N.ring, ref S[168]), N.rotation, ref S[169])), N.y, ref S[171], (J.Yn(t22, ref S[170]) + (J.N(dt_187) * 2.2d)));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[175]), N.rotation, ref S[176]), N.z, ref S[177], (Lib.Sin(J.N(J.Get(self, N.t, ref S[174]))) * 0.4d));
}
Val p_189 = J.Get(J.Get(self, N.obj, ref S[178]), N.position, ref S[179]);
if (J.T(J.Get(self, N.friend, ref S[180]))) { _ = J.Set(J.Get(self, N.beam, ref S[182]), N.visible, ref S[183], false);
if (!J.T(J.Get(J.Get(J.Get(self, N.obj, ref S[184]), N.userData, ref S[185]), N.global, ref S[186]))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[189]), N.userData, ref S[190]), N.global, ref S[191], true);
_ = J.M(J.Get(self, N.obj, ref S[192]), N.traverse, ref S[193], J.F1((_7, x_198) => J.M(J.Get(x_198, N.layers, ref S[194]), N.set, ref S[195], 0d)));
}
Val pl_190 = J.Get(G_188, N.player, ref S[196]);
double n_191 = Lib.Max(1d, (J.NN(out Val t26, J.Get(G_188, N.friendCount, ref S[197])) ? J.N(t26) : 1d));
double a_192 = ((J.N(J.Get(G_188, N.time, ref S[198])) * 0.8d) + (J.N(J.Get(self, N.slot, ref S[199])) * (6.283d / n_191)));
double r_193 = 0.75d;
_ = J.M(v3_31, N.set, ref S[200], (J.Xn(J.Get(pl_190, N.pos, ref S[201]), ref S[202]) + (Lib.Cos(a_192) * r_193)), ((J.Yn(J.Get(pl_190, N.pos, ref S[203]), ref S[204]) + 2.75d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[205])) * 2.3d)) * 0.1d)), (J.Zn(J.Get(pl_190, N.pos, ref S[206]), ref S[207]) + (Lib.Sin(a_192) * r_193)));
_ = J.M(p_189, N.lerp, ref S[208], v3_31, Lib.Min(1d, (J.N(dt_187) * 9d)));
double fade_194 = Lib.Min(1d, Lib.Max(0d, (((J.NN(out Val t27, J.Get(G_188, N.camDist, ref S[209])) ? J.N(t27) : 9d) - 3d) / 3d)));
double fs_195 = (0.42d * (1d + (J.Gn(self, N.pulse, ref S[210]) * 0.5d)));
bool back_196 = ((J.N(J.Add(J.Get(self, N.t, ref S[213]), (Val)((J.N(J.Get(self, N.slot, ref S[214])) * 2.3d)))) % 9d) < 1.8d);
double fy_197 = J.Gn(pl_190, N.yaw, ref S[215]);
if (back_196) { _ = J.M(lookV_45, N.copy, ref S[216], (J.NN(out Val t28, J.Get(G_188, N.camPos, ref S[217])) ? t28 : J.Get(pl_190, N.pos, ref S[218])));
} else { _ = J.M(lookV_45, N.set, ref S[219], (J.Xn(p_189, ref S[220]) + (Lib.Sin(fy_197) * 4d)), J.Y(p_189, ref S[221]), (J.Zn(p_189, ref S[222]) + (Lib.Cos(fy_197) * 4d)));
}
_ = J.M(self, N.pose, ref S[223], dt_187, (fs_195 * 1.12d), fade_194, lookV_45);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[224]), N.scale, ref S[225]), N.setScalar, ref S[226], ((J.T(J.Get(self, N.evo, ref S[227])) ? 1.7d : 1.3d) + (J.Gn(self, N.pulse, ref S[228]) * 2.2d)));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[232]), N.material, ref S[233]), N.opacity, ref S[234], ((0.28d + (J.Gn(self, N.pulse, ref S[231]) * 0.45d)) * fade_194));
if ((J.T(J.Get(self, N.ring, ref S[235])) && J.T(J.Get(self, N.evo, ref S[236])))) { _ = J.M(J.Get(J.Get(self, N.ring, ref S[237]), N.scale, ref S[238]), N.setScalar, ref S[239], (0.42d * (1d + (J.Gn(self, N.pulse, ref S[240]) * 0.4d))));
_ = J.Set(J.Get(J.At(J.Get(J.Get(self, N.ring, ref S[245]), N.children, ref S[246]), 0d), N.material, ref S[247]), N.opacity, ref S[248], ((0.45d + (J.Gn(self, N.pulse, ref S[244]) * 0.3d)) * fade_194));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[249]), N.scale, ref S[250]), N.setScalar, ref S[251], 0.9d);
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[254]), N.material, ref S[255]), N.opacity, ref S[256], (0.12d * fade_194));
}
if ((Lib.Random() < (J.N(dt_187) * 2.5d))) { _ = M_fx.spawn_19(p_189, J.O(L6, ((Lib.Random() - 0.5d) * 0.3d), 0.3d, ((Lib.Random() - 0.5d) * 0.3d)), J.O(L7, J.Get(self, N.color, ref S[257]), 0.5d, 0.12d));
}
return default(Val);
}
_ = J.M(self, N.pose, ref S[258], dt_187, (1.15d * (1d + (J.Gn(self, N.pulse, ref S[259]) * 0.4d))), 1d, (J.T(J.Get(G_188, N.player, ref S[260])) ? J.Get(J.Get(G_188, N.player, ref S[261]), N.pos, ref S[262]) : p_189));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[263]), N.scale, ref S[264]), N.setScalar, ref S[265], ((3.2d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[266])) * 3d)) * 0.3d)) + (J.Gn(self, N.pulse, ref S[267]) * 3d)));
_ = J.Set(p_189, N.y, ref S[271], (J.Yn(J.Get(self, N.home, ref S[268]), ref S[269]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[270])) * 1.6d)) * 0.3d)));
if ((Lib.Random() < (J.N(dt_187) * 9d))) { _ = M_fx.spawn_19(p_189, J.O(L6, ((Lib.Random() - 0.5d) * 0.6d), (0.5d + (Lib.Random() * 0.5d)), ((Lib.Random() - 0.5d) * 0.6d)), J.O(L7, J.Get(self, N.color, ref S[272]), 0.7d, 0.2d));
}
return default(Val);
}
public static Val Motes_48_ctor(Val self, Val scene_199) { _ = J.Set(self, N.pos, ref S[274], J.M(Lib.New_Float32Array((MOTE_CAP_47 * 3d)), N.fill, ref S[273], (-9999d)));
_ = J.Set(self, N.@base, ref S[275], J.A());
_ = J.Set(self, N.alive, ref S[276], Lib.New_Uint8Array(MOTE_CAP_47));
_ = J.Set(self, N.count, ref S[277], 0d);
_ = J.Set(self, N.vy, ref S[278], Lib.New_Float32Array(MOTE_CAP_47));
_ = J.Set(self, N.fixedCount, ref S[279], 0d);
_ = J.Set(self, N.lv, ref S[280], J.A());
Val geo_200 = (Val)new Three.BufferGeometry();
_ = J.M(geo_200, N.setAttribute, ref S[281], "position", (Val)new Three.BufferAttribute(J.Get(self, N.pos, ref S[282]), 3d));
_ = J.Set(self, N.points, ref S[284], (Val)new Three.Points(geo_200, (Val)new Three.PointsMaterial(J.O(L8, J.Get(M_fx.GLOW_15, N.tex, ref S[283]), 16773288d, 1.15d, true, Three.AdditiveBlending, false, false, true))));
_ = J.Set(J.Get(self, N.points, ref S[286]), N.frustumCulled, ref S[287], false);
_ = J.Set(J.Get(J.Get(self, N.points, ref S[290]), N.userData, ref S[291]), N.global, ref S[292], true);
_ = J.Set(J.Get(self, N.points, ref S[294]), N.renderOrder, ref S[295], 19d);
_ = J.M(scene_199, N.add, ref S[296], J.Get(self, N.points, ref S[297]));
return default(Val);
}
public static Val Motes_48_add(Val self, Val p_201, Val p9_1) { Val fixed_202 = J.Def(p9_1) ? p9_1 : (Val)(true);
Val i_203 = J.Get(self, N.count, ref S[298]);
if ((J.N(i_203) >= MOTE_CAP_47)) { _ = (i_203 = J.Add(J.Get(self, N.fixedCount, ref S[299]), (Val)(Math.Floor((Lib.Random() * (MOTE_CAP_47 - J.N(J.Get(self, N.fixedCount, ref S[300]))))))));
} else { _ = (J.N(J.Set(self, N.count, ref S[302], J.N(J.Get(self, N.count, ref S[301])) + 1d)) - 1d);
}
_ = J.SetK(J.Get(self, N.@base, ref S[305]), i_203, J.M(p_201, N.clone, ref S[304]));
_ = J.SetK(J.Get(self, N.lv, ref S[309]), i_203, M_world.levelAt_136(J.Xn(p_201, ref S[307]), J.Zn(p_201, ref S[308]), 40d));
_ = J.SetK(J.Get(self, N.alive, ref S[311]), i_203, 1d);
_ = J.SetK(J.Get(self, N.vy, ref S[313]), i_203, (J.T(fixed_202) ? 0d : 6d));
_ = J.M(J.Get(self, N.pos, ref S[314]), N.set, ref S[315], J.A(J.X(p_201, ref S[316]), J.Y(p_201, ref S[317]), J.Z(p_201, ref S[318])), (J.N(i_203) * 3d));
if (J.T(fixed_202)) { _ = J.Set(self, N.fixedCount, ref S[320], J.Get(self, N.count, ref S[319]));
}
return i_203;
}
public static Val Motes_48_update(Val self, Val dt_204, Val G_205) { Val pl_206 = J.Get(J.Get(G_205, N.player, ref S[321]), N.pos, ref S[322]);
double got_207 = 0d;
{ double i_208 = 0d;
for (; (i_208 < J.N(J.Get(self, N.count, ref S[324]))); i_208++) { { if (!J.T(J.At(J.Get(self, N.alive, ref S[325]), i_208))) { continue;
}
Val b_209 = J.At(J.Get(self, N.@base, ref S[326]), i_208);
if (!J.Eq(J.At(J.Get(self, N.vy, ref S[327]), i_208), (Val)(0d))) { _ = J.SetK(J.Tmp(out Val t39, J.Get(self, N.vy, ref S[328])), i_208, (J.N(J.GetK(t39, i_208)) - (20d * J.N(dt_204))));
_ = J.Set(b_209, N.y, ref S[331], (J.Yn(b_209, ref S[329]) + (J.N(J.At(J.Get(self, N.vy, ref S[330]), i_208)) * J.N(dt_204))));
double gy_216 = (M_world.groundAt_145(J.Xn(b_209, ref S[332]), J.Zn(b_209, ref S[333]), (J.Yn(b_209, ref S[334]) + 2d)) + 0.9d);
if ((J.Yn(b_209, ref S[336]) < gy_216)) { _ = J.Set(b_209, N.y, ref S[337], gy_216);
_ = J.SetK(J.Get(self, N.vy, ref S[339]), i_208, 0d);
}
}
double dx_210 = (J.Xn(pl_206, ref S[340]) - J.Xn(b_209, ref S[341]));
double dy_211 = ((J.Yn(pl_206, ref S[342]) + 1d) - J.Yn(b_209, ref S[343]));
double dz_212 = (J.Zn(pl_206, ref S[344]) - J.Zn(b_209, ref S[345]));
double d_213 = Math.Sqrt((((dx_210 * dx_210) + (dy_211 * dy_211)) + (dz_212 * dz_212)));
if ((d_213 < 1.5d)) { _ = J.SetK(J.Get(self, N.alive, ref S[347]), i_208, 0d);
_ = J.SetK(J.Get(self, N.pos, ref S[349]), ((i_208 * 3d) + 1d), (-9999d));
got_207++;
_ = M_fx.burst_22(b_209, J.O(L9, 6d, 16773288d, 2.5d, 0.4d, 0.3d));
if ((i_208 < J.N(J.Get(self, N.fixedCount, ref S[351])))) { _ = J.SetK(J.Get(J.Get(G_205, N.state, ref S[354]), N.motesTaken, ref S[355]), i_208, 1d);
}
continue;
}
double mr_214 = (J.NN(out Val t44, J.Get(G_205, N.magnet, ref S[356])) ? J.N(t44) : 4.6d);
if ((d_213 < mr_214)) { double s_217 = ((((1d - (d_213 / mr_214)) * 22d) * J.N(dt_204)) / d_213);
_ = J.Set(b_209, N.x, ref S[358], (J.Xn(b_209, ref S[357]) + (dx_210 * s_217)));
_ = J.Set(b_209, N.y, ref S[360], (J.Yn(b_209, ref S[359]) + (dy_211 * s_217)));
_ = J.Set(b_209, N.z, ref S[362], (J.Zn(b_209, ref S[361]) + (dz_212 * s_217)));
}
Val lv_215 = J.At(J.Get(self, N.lv, ref S[363]), i_208);
if (((J.T(lv_215) && J.T(J.Get(G_205, N.seen, ref S[364]))) && !J.T(J.M(J.Get(G_205, N.seen, ref S[365]), N.has, ref S[366], lv_215)))) { _ = J.SetK(J.Get(self, N.pos, ref S[368]), ((i_208 * 3d) + 1d), (-9999d));
continue;
}
_ = J.SetK(J.Get(self, N.pos, ref S[371]), (i_208 * 3d), J.X(b_209, ref S[370]));
_ = J.SetK(J.Get(self, N.pos, ref S[375]), ((i_208 * 3d) + 1d), (J.Yn(b_209, ref S[373]) + (Lib.Sin(((J.N(J.Get(G_205, N.time, ref S[374])) * 2.4d) + i_208)) * 0.18d)));
_ = J.SetK(J.Get(self, N.pos, ref S[378]), ((i_208 * 3d) + 2d), J.Z(b_209, ref S[377]));
} } }
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.points, ref S[383]), N.geometry, ref S[384]), N.attributes, ref S[385]), N.position, ref S[386]), N.needsUpdate, ref S[387], true);
if (J.T(got_207)) { _ = J.M(G_205, N.addMotes, ref S[388], got_207);
}
return default(Val);
}
public static Val Motes_48_kill(Val self, Val i_218) { _ = J.SetK(J.Get(self, N.alive, ref S[390]), i_218, 0d);
_ = J.SetK(J.Get(self, N.pos, ref S[392]), ((J.N(i_218) * 3d) + 1d), (-9999d));
return default(Val);
}
public static Val Brazier_49_ctor(Val self, Val id_219, Val pos_220, Val scene_221) { Val g_222 = default(Val);
_ = J.Set(self, N.id, ref S[393], id_219);
_ = J.Set(self, N.pos, ref S[395], J.M(pos_220, N.clone, ref S[394]));
_ = J.Set(self, N.lit, ref S[396], false);
_ = J.Set(self, N.t, ref S[397], 0d);
_ = J.Set(self, N.grow, ref S[398], 0d);
g_222 = (Val)new Three.Group();
_ = J.M(J.Get(g_222, N.position, ref S[399]), N.copy, ref S[400], pos_220);
Val stone_223 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 9209748d)));
Val dark_224 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 4867672d)));
Val add_225(Val geo_226, Val mat_227, double y_228) { Val m_229 = (Val)new Three.Mesh(geo_226, mat_227);
_ = J.Set(J.Get(m_229, N.position, ref S[402]), N.y, ref S[403], y_228);
_ = J.Set(m_229, N.castShadow, ref S[404], true);
_ = J.Set(m_229, N.receiveShadow, ref S[405], true);
_ = J.M(g_222, N.add, ref S[406], m_229);
return m_229;
}
_ = add_225((Val)new Three.CylinderGeometry(1.1d, 1.35d, 0.5d, 8d), stone_223, 0.25d);
_ = add_225((Val)new Three.CylinderGeometry(0.42d, 0.62d, 1.5d, 8d), stone_223, 1.2d);
_ = add_225((Val)new Three.CylinderGeometry(1.05d, 0.5d, 0.6d, 10d), dark_224, 2.2d);
_ = J.Set(self, N.coal, ref S[407], add_225((Val)new Three.CylinderGeometry(0.9d, 0.9d, 0.12d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L10, 1907494d)), 2.5d));
_ = J.Set(J.Get(self, N.coal, ref S[409]), N.castShadow, ref S[410], false);
_ = J.Set(self, N.flame, ref S[411], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[414]), N.position, ref S[415]), N.y, ref S[416], 3.2d);
_ = J.M(g_222, N.add, ref S[417], J.Get(self, N.flame, ref S[418]));
_ = J.Set(self, N.halo, ref S[419], M_fx.glowSprite_24((Val)(16742954d), 0.01d, 0.35d));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[422]), N.position, ref S[423]), N.y, ref S[424], 3d);
_ = J.M(g_222, N.add, ref S[425], J.Get(self, N.halo, ref S[426]));
_ = J.Set(self, N.beacon, ref S[427], beacon_35(12568806d));
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[430]), N.position, ref S[431]), N.y, ref S[432], 3d);
_ = J.M(g_222, N.add, ref S[433], J.Get(self, N.beacon, ref S[434]));
_ = J.M(scene_221, N.add, ref S[435], g_222);
_ = J.Set(self, N.obj, ref S[436], g_222);
_ = J.Set(self, N.top, ref S[440], J.M(J.M(pos_220, N.clone, ref S[437]), N.setY, ref S[438], (J.Yn(pos_220, ref S[439]) + 2.6d)));
_ = J.M(M_world.colliders_155, N.push, ref S[441], J.O(L11, J.X(pos_220, ref S[442]), J.Z(pos_220, ref S[443]), 1d, (J.Yn(pos_220, ref S[444]) + 2.4d)));
return default(Val);
}
public static Val Brazier_49_light(Val self, Val G_230, Val p14_1) { Val quiet_231 = J.Def(p14_1) ? p14_1 : (Val)(false);
if (J.T(J.Get(self, N.lit, ref S[445]))) { return default(Val);
}
_ = J.Set(self, N.lit, ref S[446], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.coal, ref S[447]), N.material, ref S[448]), N.color, ref S[449]), N.set, ref S[450], 16762730d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[451]), N.material, ref S[452]), N.color, ref S[453]), N.set, ref S[454], 16756816d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[457]), N.material, ref S[458]), N.opacity, ref S[459], 0.22d);
if (!J.T(quiet_231)) { _ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[460]), J.O(L12, 50d, 16756832d, 8d, 1.2d, 0.5d, 3d));
_ = J.M(G_230, N.onBrazier, ref S[461], self);
} else { _ = J.Set(self, N.grow, ref S[462], 1d);
}
return default(Val);
}
public static Val Brazier_49_kindle(Val self, Val G_232, Val q_233) { _ = J.M(self, N.light, ref S[463], G_232, q_233);
return default(Val);
}
public static Val Brazier_49_snuff(Val self) { if (!J.T(J.Get(self, N.lit, ref S[464]))) { return default(Val);
}
_ = J.Set(self, N.lit, ref S[465], false);
_ = J.Set(self, N.grow, ref S[466], 0d);
_ = J.M(J.Get(J.Get(J.Get(self, N.coal, ref S[467]), N.material, ref S[468]), N.color, ref S[469]), N.set, ref S[470], 1907494d);
_ = J.M(J.Get(J.Get(self, N.flame, ref S[471]), N.scale, ref S[472]), N.setScalar, ref S[473], 0.01d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[474]), N.scale, ref S[475]), N.setScalar, ref S[476], 0.01d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[477]), N.material, ref S[478]), N.color, ref S[479]), N.set, ref S[480], 12568806d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[483]), N.material, ref S[484]), N.opacity, ref S[485], 0.1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[486]), J.O(L12, 20d, 9079450d, 3d, 0.8d, 0.5d, 2d));
return default(Val);
}
public static Val Brazier_49_update(Val self, Val dt_234, Val G_235) { if (!J.T(J.Get(self, N.lit, ref S[487]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[489], J.Add(J.Get(self, N.t, ref S[488]), dt_234));
_ = J.Set(self, N.grow, ref S[491], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[490]), (Val)((J.N(dt_234) * 0.45d))))));
double f_236 = ((1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[492])) * 13d)) * 0.12d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[493])) * 7.3d)) * 0.1d));
_ = J.M(J.Get(J.Get(self, N.flame, ref S[494]), N.scale, ref S[495]), N.set, ref S[496], (2.6d * f_236), (3.6d * f_236), 1d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[497]), N.scale, ref S[498]), N.setScalar, ref S[499], (11d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[500])) * 3d)) * 0.8d)));
if ((Lib.Random() < (J.N(dt_234) * 26d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[501], (J.Xn(J.Get(self, N.top, ref S[502]), ref S[503]) + ((Lib.Random() - 0.5d) * 0.9d)), J.Y(J.Get(self, N.top, ref S[504]), ref S[505]), (J.Zn(J.Get(self, N.top, ref S[506]), ref S[507]) + ((Lib.Random() - 0.5d) * 0.9d))), J.O(L6, ((Lib.Random() - 0.5d) * 0.5d), (2.2d + (Lib.Random() * 2d)), ((Lib.Random() - 0.5d) * 0.5d)), J.O(L13, ((Lib.Random() < 0.5d) ? 16753212d : 16769162d), 0.9d, 0.45d, 0.6d));
}
return default(Val);
}
public static Val Brazier_49_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[508])) ? (17d * (1d - Lib.Pow((1d - J.N(J.Get(self, N.grow, ref S[509]))), 3d))) : 0d));
}
public static Val Vent_50_ctor(Val self, Val pos_237, Val height_238, Val scene_239, Val p19_3, Val p19_4) { Val always_240 = J.Def(p19_3) ? p19_3 : (Val)(true);
Val hot_241 = J.Def(p19_4) ? p19_4 : (Val)(false);
_ = J.Set(self, N.pos, ref S[511], J.M(pos_237, N.clone, ref S[510]));
_ = J.Set(self, N.h, ref S[512], height_238);
_ = J.Set(self, N.always, ref S[513], always_240);
_ = J.Set(self, N.timer, ref S[514], 0d);
_ = J.Set(self, N.on, ref S[515], always_240);
_ = J.Set(self, N.hot, ref S[516], hot_241);
Val ring_242 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(2.3d, 0.35d, 6d, 14d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, (J.T(hot_241) ? 3814464d : 9209748d)))));
if (J.T(hot_241)) { Val core_243 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(2d, 14d), N.rotateX, ref S[517], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L10, (Val)new Three.Color(1.6d, 0.55d, 0.18d))));
_ = J.Set(J.Tmp(out Val t59, J.M(J.Get(core_243, N.position, ref S[518]), N.copy, ref S[519], pos_237)), N.y, ref S[521], (J.Yn(t59, ref S[520]) + 0.12d));
_ = J.M(scene_239, N.add, ref S[522], core_243);
}
_ = J.Set(J.Get(ring_242, N.rotation, ref S[524]), N.x, ref S[525], (Math.PI / 2d));
_ = J.Set(J.Tmp(out Val t61, J.M(J.Get(ring_242, N.position, ref S[526]), N.copy, ref S[527], pos_237)), N.y, ref S[529], (J.Yn(t61, ref S[528]) + 0.2d));
_ = J.Set(ring_242, N.receiveShadow, ref S[530], true);
_ = J.M(scene_239, N.add, ref S[531], ring_242);
return default(Val);
}
public static Val Vent_50_update(Val self, Val dt_244, Val G_245) { if (!J.T(J.Get(self, N.always, ref S[532]))) { _ = J.Set(self, N.timer, ref S[534], Lib.Max(0d, (J.Gn(self, N.timer, ref S[533]) - J.N(dt_244))));
_ = J.Set(self, N.on, ref S[537], (J.Gn(self, N.timer, ref S[536]) > 0d));
}
Val p_246 = J.Get(self, N.pos, ref S[538]);
Val pl_247 = J.Get(G_245, N.player, ref S[539]);
bool near_248 = (Lib.Hypot((J.Xn(J.Get(pl_247, N.pos, ref S[546]), ref S[547]) - J.Xn(p_246, ref S[548])), (J.Zn(J.Get(pl_247, N.pos, ref S[549]), ref S[550]) - J.Zn(p_246, ref S[551]))) < 70d);
if (!J.T(J.Get(self, N.on, ref S[552]))) { if ((near_248 && (Lib.Random() < (J.N(dt_244) * 3d)))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[553], (J.Xn(p_246, ref S[554]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_246, ref S[555]) + 0.3d), (J.Zn(p_246, ref S[556]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, 0.8d, 0d), J.O(L7, 10134712d, 0.8d, 0.2d));
}
return default(Val);
}
if (near_248) { { double k_249 = 0d;
for (; (k_249 < 2d); k_249++) { { double a_250 = (Lib.Random() * 6.283d);
double r_251 = (Lib.Random() * 2.2d);
_ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[557], (J.Xn(p_246, ref S[558]) + (Lib.Cos(a_250) * r_251)), (J.Yn(p_246, ref S[559]) + (Lib.Random() * J.N(J.Get(self, N.h, ref S[560])))), (J.Zn(p_246, ref S[561]) + (Lib.Sin(a_250) * r_251))), J.O(L6, ((-Lib.Sin(a_250)) * 1.5d), (9d + (Lib.Random() * 5d)), (Lib.Cos(a_250) * 1.5d)), J.O(L13, (J.T(J.Get(self, N.hot, ref S[562])) ? ((Lib.Random() < 0.5d) ? 16751178d : 16765066d) : 14678783d), 0.7d, 0.32d, 0.3d));
} } }
}
if ((((Lib.Hypot((J.Xn(J.Get(pl_247, N.pos, ref S[569]), ref S[570]) - J.Xn(p_246, ref S[571])), (J.Zn(J.Get(pl_247, N.pos, ref S[572]), ref S[573]) - J.Zn(p_246, ref S[574]))) < 2.9d) && (J.Yn(J.Get(pl_247, N.pos, ref S[578]), ref S[579]) > (J.Yn(p_246, ref S[580]) - 1d))) && (J.Yn(J.Get(pl_247, N.pos, ref S[585]), ref S[586]) < J.N(J.Add(J.Y(p_246, ref S[587]), J.Get(self, N.h, ref S[588])))))) { _ = J.Set(pl_247, N.lift, ref S[590], Lib.Max(J.N(J.Get(pl_247, N.lift, ref S[589])), 14d));
if (J.T(J.Get(pl_247, N.grounded, ref S[591]))) { _ = J.Set(J.Get(pl_247, N.vel, ref S[593]), N.y, ref S[594], 9d);
_ = J.Set(pl_247, N.grounded, ref S[595], false);
_ = J.Set(pl_247, N.standingOn, ref S[596], Val.Null);
}
_ = J.Set(pl_247, N.launched, ref S[597], true);
}
return default(Val);
}
public static Val Lantern_51_ctor(Val self, Val id_252, Val pos_253, Val scene_254) { _ = J.Set(self, N.id, ref S[598], id_252);
_ = J.Set(self, N.minor, ref S[599], true);
_ = J.Set(self, N.pos, ref S[601], J.M(pos_253, N.clone, ref S[600]));
_ = J.Set(self, N.lit, ref S[602], false);
_ = J.Set(self, N.life, ref S[603], 0d);
_ = J.Set(self, N.grow, ref S[604], 0d);
_ = J.Set(self, N.t, ref S[605], (Lib.Random() * 9d));
Val g_255 = (Val)new Three.Group();
_ = J.M(J.Get(g_255, N.position, ref S[606]), N.copy, ref S[607], pos_253);
Val iron_256 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 4867672d)));
Val post_257 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.12d, 0.18d, 2.6d, 6d), iron_256);
_ = J.Set(J.Get(post_257, N.position, ref S[609]), N.y, ref S[610], 1.3d);
_ = J.Set(post_257, N.castShadow, ref S[611], true);
_ = J.M(g_255, N.add, ref S[612], post_257);
_ = J.Set(self, N.glass, ref S[613], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.6d, 0.75d, 0.6d), (Val)new Three.MeshBasicMaterial(J.O(L10, 1907494d))));
_ = J.Set(J.Get(J.Get(self, N.glass, ref S[616]), N.position, ref S[617]), N.y, ref S[618], 2.9d);
_ = J.M(g_255, N.add, ref S[619], J.Get(self, N.glass, ref S[620]));
Val cap_258 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.55d, 0.4d, 4d), iron_256);
_ = J.Set(J.Get(cap_258, N.position, ref S[622]), N.y, ref S[623], 3.45d);
_ = J.Set(J.Get(cap_258, N.rotation, ref S[625]), N.y, ref S[626], (Math.PI / 4d));
_ = J.M(g_255, N.add, ref S[627], cap_258);
_ = J.Set(self, N.halo, ref S[628], M_fx.glowSprite_24((Val)(16756816d), 0.01d, 0.55d));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[631]), N.position, ref S[632]), N.y, ref S[633], 2.9d);
_ = J.M(g_255, N.add, ref S[634], J.Get(self, N.halo, ref S[635]));
_ = J.M(scene_254, N.add, ref S[636], g_255);
_ = J.Set(self, N.obj, ref S[637], g_255);
_ = J.Set(self, N.top, ref S[641], J.M(J.M(pos_253, N.clone, ref S[638]), N.setY, ref S[639], (J.Yn(pos_253, ref S[640]) + 2.9d)));
_ = J.M(M_world.colliders_155, N.push, ref S[642], J.O(L11, J.X(pos_253, ref S[643]), J.Z(pos_253, ref S[644]), 0.35d, (J.Yn(pos_253, ref S[645]) + 3.4d)));
return default(Val);
}
public static Val Lantern_51_light(Val self, Val G_259, Val p22_1) { Val quiet_260 = J.Def(p22_1) ? p22_1 : (Val)(false);
Val was_261 = J.Get(self, N.lit, ref S[646]);
_ = J.Set(self, N.lit, ref S[647], true);
_ = J.Set(self, N.life, ref S[648], 34d);
_ = J.M(J.Get(J.Get(J.Get(self, N.glass, ref S[649]), N.material, ref S[650]), N.color, ref S[651]), N.set, ref S[652], 16765562d);
if ((!J.T(was_261) && !J.T(quiet_260))) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[653]), J.O(L9, 16d, 16756832d, 4d, 0.6d, 0.4d));
_ = J.M(G_259, N.hintOnce, ref S[654], "lantern", "Lanterns burn down after a while. Light the next one before the dark closes in.", 8d);
}
return default(Val);
}
public static Val Lantern_51_kindle(Val self, Val G_262, Val q_263) { _ = J.M(self, N.light, ref S[655], G_262, q_263);
return default(Val);
}
public static Val Lantern_51_snuff(Val self) { _ = J.Set(self, N.lit, ref S[656], false);
_ = J.Set(self, N.grow, ref S[657], 0d);
_ = J.M(J.Get(J.Get(J.Get(self, N.glass, ref S[658]), N.material, ref S[659]), N.color, ref S[660]), N.set, ref S[661], 1907494d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[662]), N.scale, ref S[663]), N.setScalar, ref S[664], 0.01d);
return default(Val);
}
public static Val Lantern_51_update(Val self, Val dt_264) { if ((J.T(J.Get(self, N.eternal, ref S[665])) && !J.T(J.Get(self, N.lit, ref S[666])))) { _ = J.M(self, N.light, ref S[667], Val.Null, true);
}
if (!J.T(J.Get(self, N.lit, ref S[668]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[670], J.Add(J.Get(self, N.t, ref S[669]), dt_264));
_ = J.Set(self, N.life, ref S[673], (J.Gn(self, N.life, ref S[671]) - J.N((J.T(J.Get(self, N.eternal, ref S[672])) ? (Val)(0d) : dt_264))));
_ = J.Set(self, N.grow, ref S[675], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[674]), (Val)((J.N(dt_264) * 1.2d))))));
bool low_265 = (J.Gn(self, N.life, ref S[677]) < 7d);
double f_266 = (low_265 ? (0.55d + (0.45d * Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[678])) * 9d))))) : 1d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[679]), N.scale, ref S[680]), N.setScalar, ref S[681], ((6d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[682])) * 4d)) * 0.4d)) * f_266));
_ = J.M(J.Get(J.Get(J.Get(self, N.glass, ref S[683]), N.material, ref S[684]), N.color, ref S[685]), N.setHex, ref S[686], ((low_265 && (f_266 < 0.75d)) ? 11565626d : 16765562d));
if ((J.Gn(self, N.life, ref S[688]) <= 0d)) { _ = J.M(self, N.snuff, ref S[689]);
}
return default(Val);
}
public static Val Lantern_51_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[690])) ? ((10.5d * J.N(J.Get(self, N.grow, ref S[691]))) * ((J.Gn(self, N.life, ref S[693]) < 4d) ? (0.5d + (J.Gn(self, N.life, ref S[694]) / 8d)) : 1d)) : 0d));
}
public static Val Sparkling_54_ctor(Val self, Val id_272, Val isle_273, Val pos_274, Val scene_275) { _ = J.Set(self, N.id, ref S[695], id_272);
_ = J.Set(self, N.isle, ref S[696], isle_273);
_ = J.Set(self, N.pos, ref S[698], J.M(pos_274, N.clone, ref S[697]));
_ = J.Set(self, N.taken, ref S[699], false);
_ = J.Set(self, N.t, ref S[700], (Lib.Random() * 9d));
_ = J.Set(self, N.tw, ref S[701], (Lib.Random() * 2d));
_ = J.Set(self, N.obj, ref S[702], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.obj, ref S[703]), N.position, ref S[704]), N.copy, ref S[705], pos_274);
_ = J.M(J.Get(self, N.obj, ref S[706]), N.add, ref S[707], M_fx.glowSprite_24((Val)(16759008d), 2.2d, 0.8d));
Val face_276 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L14, (J.T(out Val t68, sparkTex_53) ? t68 : (sparkTex_53 = sparkTexture_52())), true, false, false)));
_ = J.M(J.Get(face_276, N.scale, ref S[708]), N.setScalar, ref S[709], 0.5d);
_ = J.Set(face_276, N.renderOrder, ref S[710], 21d);
_ = J.M(J.Get(self, N.obj, ref S[711]), N.add, ref S[712], face_276);
_ = J.M(scene_275, N.add, ref S[713], J.Get(self, N.obj, ref S[714]));
return default(Val);
}
public static Val Sparkling_54_take(Val self) { _ = J.Set(self, N.taken, ref S[715], true);
_ = J.Set(J.Get(self, N.obj, ref S[717]), N.visible, ref S[718], false);
return default(Val);
}
public static Val Sparkling_54_update(Val self, Val dt_277, Val G_278) { if (J.T(J.Get(self, N.taken, ref S[719]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[721], J.Add(J.Get(self, N.t, ref S[720]), dt_277));
Val p_279 = J.Get(J.Get(self, N.obj, ref S[722]), N.position, ref S[723]);
_ = J.Set(p_279, N.y, ref S[727], (J.Yn(J.Get(self, N.pos, ref S[724]), ref S[725]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[726])) * 2.1d)) * 0.25d)));
_ = J.Set(p_279, N.x, ref S[731], (J.Xn(J.Get(self, N.pos, ref S[728]), ref S[729]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[730])) * 0.9d)) * 0.3d)));
Val pl_280 = J.Get(J.Get(G_278, N.player, ref S[732]), N.pos, ref S[733]);
double d_281 = Lib.Hypot((J.Xn(pl_280, ref S[734]) - J.Xn(p_279, ref S[735])), ((J.Yn(pl_280, ref S[736]) + 1d) - J.Yn(p_279, ref S[737])), (J.Zn(pl_280, ref S[738]) - J.Zn(p_279, ref S[739])));
if ((d_281 < 1.9d)) { _ = J.M(G_278, N.onSpark, ref S[740], self);
return default(Val);
}
if ((d_281 < 22d)) { if ((Lib.Random() < (J.N(dt_277) * 6d))) { _ = M_fx.spawn_19(p_279, J.O(L6, (Lib.Random() - 0.5d), 0.8d, (Lib.Random() - 0.5d)), J.O(L7, 16763110d, 0.8d, 0.2d));
}
if ((J.Set(self, N.tw, ref S[744], (J.Gn(self, N.tw, ref S[743]) - J.N(dt_277))) <= 0d)) { _ = J.Set(self, N.tw, ref S[745], (1.2d + (d_281 * 0.12d)));
_ = M_audio.sfx_20((Val)("twinkle"), (1d - (d_281 / 22d)));
}
}
return default(Val);
}
public static Val Spring_55_ctor(Val self, Val id_282, Val pos_283, Val scene_284) { _ = J.Set(self, N.id, ref S[746], id_282);
_ = J.Set(self, N.pos, ref S[748], J.M(pos_283, N.clone, ref S[747]));
_ = J.Set(self, N.lit, ref S[749], false);
_ = J.Set(self, N.t, ref S[750], 0d);
_ = J.Set(self, N.grow, ref S[751], 0d);
Val g_285 = (Val)new Three.Group();
_ = J.M(J.Get(g_285, N.position, ref S[752]), N.copy, ref S[753], pos_283);
Val stone_286 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 9209748d)));
Val rim_287 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.5d, 0.42d, 7d, 14d), stone_286);
_ = J.Set(J.Get(rim_287, N.rotation, ref S[755]), N.x, ref S[756], (Math.PI / 2d));
_ = J.Set(J.Get(rim_287, N.position, ref S[758]), N.y, ref S[759], 0.4d);
_ = J.Set(rim_287, N.castShadow, ref S[760], true);
_ = J.Set(rim_287, N.receiveShadow, ref S[761], true);
_ = J.M(g_285, N.add, ref S[762], rim_287);
_ = J.Set(self, N.pool, ref S[763], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.45d, 1.45d, 0.3d, 14d), (Val)new Three.MeshBasicMaterial(J.O(L10, 2302510d))));
_ = J.Set(J.Get(J.Get(self, N.pool, ref S[766]), N.position, ref S[767]), N.y, ref S[768], 0.3d);
_ = J.M(g_285, N.add, ref S[769], J.Get(self, N.pool, ref S[770]));
Val spout_288 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.28d, 0.42d, 1.5d, 7d), stone_286);
_ = J.Set(J.Get(spout_288, N.position, ref S[772]), N.y, ref S[773], 0.9d);
_ = J.Set(spout_288, N.castShadow, ref S[774], true);
_ = J.M(g_285, N.add, ref S[775], spout_288);
_ = J.Set(self, N.halo, ref S[776], M_fx.glowSprite_24((Val)(5938431d), 0.01d, 0.4d));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[779]), N.position, ref S[780]), N.y, ref S[781], 2d);
_ = J.M(g_285, N.add, ref S[782], J.Get(self, N.halo, ref S[783]));
_ = J.Set(self, N.beacon, ref S[784], beacon_35(12568806d));
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[787]), N.position, ref S[788]), N.y, ref S[789], 2d);
_ = J.M(g_285, N.add, ref S[790], J.Get(self, N.beacon, ref S[791]));
_ = J.M(scene_284, N.add, ref S[792], g_285);
_ = J.Set(self, N.obj, ref S[793], g_285);
_ = J.Set(self, N.top, ref S[797], J.M(J.M(pos_283, N.clone, ref S[794]), N.setY, ref S[795], (J.Yn(pos_283, ref S[796]) + 1.2d)));
_ = J.M(M_world.colliders_155, N.push, ref S[798], J.O(L11, J.X(pos_283, ref S[799]), J.Z(pos_283, ref S[800]), 1.7d, (J.Yn(pos_283, ref S[801]) + 0.9d)));
return default(Val);
}
public static Val Spring_55_wake(Val self, Val G_289, Val p31_1) { Val quiet_290 = J.Def(p31_1) ? p31_1 : (Val)(false);
if (J.T(J.Get(self, N.lit, ref S[802]))) { return (Val)(false);
}
if ((!J.T(quiet_290) && J.T(J.M(J.Get(G_289, N.brambles, ref S[803]), N.some, ref S[804], J.F1((_32, b_291) => (Val)((!J.Eq(J.Get(b_291, N.state, ref S[805]), (Val)(2d)) && (Lib.Hypot((J.Xn(J.Get(b_291, N.pos, ref S[814]), ref S[815]) - J.Xn(J.Get(self, N.pos, ref S[816]), ref S[817])), (J.Zn(J.Get(b_291, N.pos, ref S[818]), ref S[819]) - J.Zn(J.Get(self, N.pos, ref S[820]), ref S[821]))) < 3.4d)))))))) { _ = J.M(G_289, N.hintOnce, ref S[822], "choked", "Thorns are choking this spring. Burn them first, then bring water.");
_ = M_fx.burst_22(J.Get(self, N.top, ref S[823]), J.O(L9, 10d, 9419007d, 3d, 0.5d, 0.35d));
return (Val)(false);
}
_ = J.Set(self, N.lit, ref S[824], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.pool, ref S[825]), N.material, ref S[826]), N.color, ref S[827]), N.set, ref S[828], 8376575d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[829]), N.material, ref S[830]), N.color, ref S[831]), N.set, ref S[832], 6994175d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[835]), N.material, ref S[836]), N.opacity, ref S[837], 0.22d);
if (!J.T(quiet_290)) { _ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[838]), J.O(L15, 60d, 9425151d, 9d, 1.2d, 0.5d, 5d, 14d));
_ = J.M(G_289, N.onSpring, ref S[839], self);
} else { _ = J.Set(self, N.grow, ref S[840], 1d);
}
return (Val)(true);
}
public static Val Spring_55_kindle(Val self, Val G_292, Val q_293) { return J.M(self, N.wake, ref S[841], G_292, q_293);
}
public static Val Spring_55_snuff(Val self) { if (!J.T(J.Get(self, N.lit, ref S[842]))) { return default(Val);
}
_ = J.Set(self, N.lit, ref S[843], false);
_ = J.Set(self, N.grow, ref S[844], 0d);
_ = J.M(J.Get(J.Get(J.Get(self, N.pool, ref S[845]), N.material, ref S[846]), N.color, ref S[847]), N.set, ref S[848], 2302510d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[849]), N.scale, ref S[850]), N.setScalar, ref S[851], 0.01d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[852]), N.material, ref S[853]), N.color, ref S[854]), N.set, ref S[855], 12568806d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[858]), N.material, ref S[859]), N.opacity, ref S[860], 0.1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[861]), J.O(L12, 20d, 9079450d, 3d, 0.8d, 0.5d, 2d));
return default(Val);
}
public static Val Spring_55_update(Val self, Val dt_294, Val G_295) { if (!J.T(J.Get(self, N.lit, ref S[862]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[864], J.Add(J.Get(self, N.t, ref S[863]), dt_294));
_ = J.Set(self, N.grow, ref S[866], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[865]), (Val)((J.N(dt_294) * 0.45d))))));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[867]), N.scale, ref S[868]), N.setScalar, ref S[869], (9d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[870])) * 3d)) * 0.8d)));
{ double k_296 = 0d;
for (; (k_296 < 2d); k_296++) { { if ((Lib.Random() < (J.N(dt_294) * 40d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[871], J.X(J.Get(self, N.top, ref S[872]), ref S[873]), (J.Yn(J.Get(self, N.top, ref S[874]), ref S[875]) + 0.4d), J.Z(J.Get(self, N.top, ref S[876]), ref S[877])), J.O(L6, ((Lib.Random() - 0.5d) * 2.6d), (6d + (Lib.Random() * 2.5d)), ((Lib.Random() - 0.5d) * 2.6d)), J.O(L16, ((Lib.Random() < 0.5d) ? 9425151d : 15268095d), 0.95d, 0.4d, 0.3d, 15d));
}
} } }
return default(Val);
}
public static Val Spring_55_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[878])) ? (17d * (1d - Lib.Pow((1d - J.N(J.Get(self, N.grow, ref S[879]))), 3d))) : 0d));
}
public static Val SeedPod_56_ctor(Val self, Val pos_297, Val height_298, Val scene_299, Val p37_3) { Val bounce_300 = J.Def(p37_3) ? p37_3 : (Val)(17d);
_ = J.Set(self, N.bounce, ref S[880], bounce_300);
_ = J.Set(self, N.big, ref S[881], (J.N(bounce_300) > 20d));
_ = J.Set(self, N.pos, ref S[883], J.M(pos_297, N.clone, ref S[882]));
_ = J.Set(self, N.h, ref S[884], height_298);
_ = J.Set(self, N.grown, ref S[885], false);
_ = J.Set(self, N.t, ref S[886], 0d);
_ = J.Set(self, N.scene, ref S[887], scene_299);
_ = J.Set(self, N.plat, ref S[888], Val.Null);
_ = J.Set(self, N.bulb, ref S[889], (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.55d, 8d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L17, 8018490d, true)))));
_ = J.M(J.M(J.Get(J.Get(self, N.bulb, ref S[890]), N.scale, ref S[891]), N.set, ref S[892], 1d, 1.3d, 1d), N.multiplyScalar, ref S[893], (J.T(J.Get(self, N.big, ref S[894])) ? 1.5d : 1d));
_ = J.Set(J.Tmp(out Val t79, J.M(J.Get(J.Get(self, N.bulb, ref S[895]), N.position, ref S[896]), N.copy, ref S[897], pos_297)), N.y, ref S[899], (J.Yn(t79, ref S[898]) + 0.5d));
_ = J.Set(J.Get(self, N.bulb, ref S[901]), N.castShadow, ref S[902], true);
_ = J.M(scene_299, N.add, ref S[903], J.Get(self, N.bulb, ref S[904]));
_ = J.Set(self, N.tip, ref S[905], (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.22d, 0.6d, 5d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 7323482d)))));
_ = J.Set(J.Tmp(out Val t81, J.M(J.Get(J.Get(self, N.tip, ref S[906]), N.position, ref S[907]), N.copy, ref S[908], pos_297)), N.y, ref S[910], (J.Yn(t81, ref S[909]) + 1.4d));
_ = J.M(scene_299, N.add, ref S[911], J.Get(self, N.tip, ref S[912]));
return default(Val);
}
public static Val SeedPod_56_grow(Val self, Val G_301) { if (J.T(J.Get(self, N.grown, ref S[913]))) { return (Val)(false);
}
_ = J.Set(self, N.grown, ref S[914], true);
_ = J.Set(J.Get(self, N.bulb, ref S[916]), N.visible, ref S[917], false);
_ = J.Set(J.Get(self, N.tip, ref S[919]), N.visible, ref S[920], false);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
Val stalkG_302 = (Val)new Three.CylinderGeometry(0.22d, 0.34d, 1d, 6d);
_ = J.M(stalkG_302, N.translate, ref S[921], 0d, 0.5d, 0d);
_ = J.Set(self, N.stalk, ref S[922], (Val)new Three.Mesh(stalkG_302, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 5216842d)))));
_ = J.M(J.Get(J.Get(self, N.stalk, ref S[923]), N.position, ref S[924]), N.copy, ref S[925], J.Get(self, N.pos, ref S[926]));
_ = J.Set(J.Get(self, N.stalk, ref S[928]), N.castShadow, ref S[929], true);
_ = J.M(J.Get(self, N.scene, ref S[930]), N.add, ref S[931], J.Get(self, N.stalk, ref S[932]));
_ = J.Set(self, N.pad, ref S[933], (Val)new Three.Group());
Val leaf_303 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.75d, 1.3d, 0.32d, 9d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L17, 8313175d, true))));
_ = J.Set(J.Get(leaf_303, N.position, ref S[935]), N.y, ref S[936], (-0.16d));
_ = J.Set(leaf_303, N.castShadow, ref S[937], true);
_ = J.Set(leaf_303, N.receiveShadow, ref S[938], true);
_ = J.M(J.Get(self, N.pad, ref S[939]), N.add, ref S[940], leaf_303);
if (J.T(J.Get(self, N.big, ref S[941]))) { _ = J.M(J.Get(J.Get(leaf_303, N.material, ref S[942]), N.color, ref S[943]), N.set, ref S[944], 5757360d);
_ = J.M(J.Get(leaf_303, N.scale, ref S[945]), N.set, ref S[946], 1.25d, 1d, 1.25d);
}
Val dot_304 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 0.7d, 0.06d, 9d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 16752324d))));
_ = J.Set(J.Get(dot_304, N.position, ref S[948]), N.y, ref S[949], 0.02d);
_ = J.M(J.Get(self, N.pad, ref S[950]), N.add, ref S[951], dot_304);
_ = J.M(J.Get(self, N.scene, ref S[952]), N.add, ref S[953], J.Get(self, N.pad, ref S[954]));
_ = J.Set(self, N.plat, ref S[965], J.O(L18, J.X(J.Get(self, N.pos, ref S[955]), ref S[956]), J.Z(J.Get(self, N.pos, ref S[957]), ref S[958]), (J.T(J.Get(self, N.big, ref S[959])) ? 2.2d : 1.75d), J.Y(J.Get(self, N.pos, ref S[960]), ref S[961]), (J.Yn(J.Get(self, N.pos, ref S[962]), ref S[963]) - 0.4d), true, J.Get(self, N.bounce, ref S[964]), 0d));
_ = J.M(J.Get(G_301, N.platforms, ref S[966]), N.push, ref S[967], J.Get(self, N.plat, ref S[968]));
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[969]), J.O(L12, 24d, 10217594d, 5d, 0.7d, 0.4d, 3d));
return (Val)(true);
}
public static Val SeedPod_56_update(Val self, Val dt_305, Val G_306) { if (!J.T(J.Get(self, N.grown, ref S[970]))) { _ = J.Set(self, N.t, ref S[972], J.Add(J.Get(self, N.t, ref S[971]), dt_305));
_ = J.Set(J.Get(J.Get(self, N.tip, ref S[976]), N.rotation, ref S[977]), N.z, ref S[978], (Lib.Sin((J.N(J.Get(self, N.t, ref S[975])) * 2d)) * 0.2d));
return default(Val);
}
_ = J.Set(self, N.t, ref S[980], Lib.Min(1d, J.N(J.Add(J.Get(self, N.t, ref S[979]), (Val)((J.N(dt_305) * 2.2d))))));
double e_307 = (1d - Lib.Pow((1d - Lib.Min(1d, J.N(J.Get(self, N.t, ref S[981])))), 3d));
Val p_308 = J.Get(self, N.plat, ref S[982]);
_ = J.Set(p_308, N.top, ref S[986], (J.Yn(J.Get(self, N.pos, ref S[983]), ref S[984]) + (J.N(J.Get(self, N.h, ref S[985])) * e_307)));
_ = J.Set(p_308, N.bottom, ref S[988], (J.N(J.Get(p_308, N.top, ref S[987])) - 0.4d));
_ = J.Set(p_308, N.bounceT, ref S[990], Lib.Max(0d, (J.Gn(p_308, N.bounceT, ref S[989]) - J.N(dt_305))));
_ = J.Set(J.Get(J.Get(self, N.stalk, ref S[994]), N.scale, ref S[995]), N.y, ref S[996], Lib.Max(0.01d, ((J.N(J.Get(self, N.h, ref S[993])) * e_307) - 0.2d)));
double sq_309 = (1d - (Lib.Sin(((J.Gn(p_308, N.bounceT, ref S[997]) / 0.35d) * Math.PI)) * 0.35d));
_ = J.M(J.Get(J.Get(self, N.pad, ref S[998]), N.position, ref S[999]), N.set, ref S[1000], J.X(J.Get(self, N.pos, ref S[1001]), ref S[1002]), (J.N(J.Get(p_308, N.top, ref S[1003])) - ((1d - sq_309) * 0.5d)), J.Z(J.Get(self, N.pos, ref S[1004]), ref S[1005]));
_ = J.M(J.Get(J.Get(self, N.pad, ref S[1006]), N.scale, ref S[1007]), N.set, ref S[1008], (1d + ((1d - sq_309) * 0.4d)), sq_309, (1d + ((1d - sq_309) * 0.4d)));
return default(Val);
}
public static Val Bramble_57_ctor(Val self, Val pos_310, Val scene_311, Val rand_312, Val p40_3) { Val group_313 = J.Def(p40_3) ? p40_3 : (Val)(0d);
_ = J.Set(self, N.group, ref S[1009], group_313);
_ = J.Set(self, N.pos, ref S[1011], J.M(pos_310, N.clone, ref S[1010]));
_ = J.Set(self, N.state, ref S[1012], 0d);
_ = J.Set(self, N.t, ref S[1013], 0d);
_ = J.Set(self, N.col, ref S[1017], J.O(L11, J.X(pos_310, ref S[1014]), J.Z(pos_310, ref S[1015]), 1.35d, (J.Yn(pos_310, ref S[1016]) + 3.2d)));
_ = J.M(M_world.colliders_155, N.push, ref S[1018], J.Get(self, N.col, ref S[1019]));
Val g_314 = (Val)new Three.Group();
_ = J.M(J.Get(g_314, N.position, ref S[1020]), N.copy, ref S[1021], pos_310);
Val mat_315 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L17, 4927311d, true)));
Val thorn_316 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L17, 2891576d, true)));
{ double i_317 = 0d;
for (; (i_317 < 5d); i_317++) { { Val m_318 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((0.75d + (J.N(J.C(rand_312)) * 0.5d)), 0d), mat_315);
_ = J.M(J.Get(m_318, N.position, ref S[1022]), N.set, ref S[1023], ((J.N(J.C(rand_312)) - 0.5d) * 1.5d), (0.5d + (J.N(J.C(rand_312)) * 1.9d)), ((J.N(J.C(rand_312)) - 0.5d) * 1.5d));
_ = J.Set(J.Get(m_318, N.scale, ref S[1025]), N.y, ref S[1026], (0.8d + (J.N(J.C(rand_312)) * 0.6d)));
_ = J.Set(m_318, N.castShadow, ref S[1027], true);
_ = J.M(g_314, N.add, ref S[1028], m_318);
} } }
{ double i_319 = 0d;
for (; (i_319 < 9d); i_319++) { { Val m_320 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.16d, 1.2d, 4d), thorn_316);
_ = J.M(J.Get(m_320, N.position, ref S[1029]), N.set, ref S[1030], ((J.N(J.C(rand_312)) - 0.5d) * 2d), (0.6d + (J.N(J.C(rand_312)) * 2.2d)), ((J.N(J.C(rand_312)) - 0.5d) * 2d));
_ = J.M(J.Get(m_320, N.rotation, ref S[1031]), N.set, ref S[1032], (J.N(J.C(rand_312)) * 3d), (J.N(J.C(rand_312)) * 3d), (J.N(J.C(rand_312)) * 3d));
_ = J.M(g_314, N.add, ref S[1033], m_320);
} } }
_ = J.M(scene_311, N.add, ref S[1034], g_314);
_ = J.Set(self, N.obj, ref S[1035], g_314);
return default(Val);
}
public static Val Bramble_57_ignite(Val self) { if (J.Eq(J.Get(self, N.state, ref S[1036]), (Val)(0d))) { _ = J.Set(self, N.state, ref S[1037], 1d);
_ = J.Set(self, N.t, ref S[1038], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
}
return default(Val);
}
public static Val Bramble_57_douse(Val self) { if ((J.Eq(J.Get(self, N.state, ref S[1039]), (Val)(1d)) && (J.N(J.Get(self, N.t, ref S[1041])) < 1.2d))) { _ = J.Set(self, N.state, ref S[1042], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1043]), N.scale, ref S[1044]), N.setScalar, ref S[1045], 1d);
return (Val)(true);
}
return (Val)(false);
}
public static Val Bramble_57_update(Val self, Val dt_321, Val G_322) { if (!J.Eq(J.Get(self, N.state, ref S[1046]), (Val)(1d))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[1048], J.Add(J.Get(self, N.t, ref S[1047]), dt_321));
{ double k_324 = 0d;
for (; (k_324 < 3d); k_324++) { { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1049], (J.Xn(J.Get(self, N.pos, ref S[1050]), ref S[1051]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(self, N.pos, ref S[1052]), ref S[1053]) + (Lib.Random() * 2.5d)), (J.Zn(J.Get(self, N.pos, ref S[1054]), ref S[1055]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L6, 0d, (3d + (Lib.Random() * 3d)), 0d), J.O(L13, ((Lib.Random() < 0.6d) ? 16742954d : 16765024d), 0.8d, 0.6d, 0.5d));
} } }
Val pl_323 = J.Get(G_322, N.player, ref S[1056]);
if ((((Lib.Hypot((J.Xn(J.Get(pl_323, N.pos, ref S[1065]), ref S[1066]) - J.Xn(J.Get(self, N.pos, ref S[1067]), ref S[1068])), (J.Zn(J.Get(pl_323, N.pos, ref S[1069]), ref S[1070]) - J.Zn(J.Get(self, N.pos, ref S[1071]), ref S[1072]))) < 2.2d) && (J.Yn(J.Get(pl_323, N.pos, ref S[1077]), ref S[1078]) > (J.Yn(J.Get(self, N.pos, ref S[1079]), ref S[1080]) + 1d))) && (J.Yn(J.Get(pl_323, N.pos, ref S[1085]), ref S[1086]) < (J.Yn(J.Get(self, N.pos, ref S[1087]), ref S[1088]) + 9d)))) { _ = J.Set(pl_323, N.lift, ref S[1090], Lib.Max(J.N(J.Get(pl_323, N.lift, ref S[1089])), 10d));
}
if ((J.N(J.Get(self, N.t, ref S[1092])) > 0.45d)) { { Arr t90 = J.It(J.Get(G_322, N.brambles, ref S[1093])); for (int it90 = 0; it90 < t90.n; it90++) { Val b_325 = t90.a[it90];
{ if ((J.Eq(J.Get(b_325, N.state, ref S[1094]), (Val)(0d)) && (J.N(J.M(J.Get(b_325, N.pos, ref S[1098]), N.distanceTo, ref S[1099], J.Get(self, N.pos, ref S[1100]))) < 3.6d))) { _ = J.M(b_325, N.ignite, ref S[1101]);
}
} } }
}
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1102]), N.scale, ref S[1103]), N.setScalar, ref S[1104], Lib.Max(0.01d, (1d - (Lib.Max(0d, (J.N(J.Get(self, N.t, ref S[1105])) - 0.6d)) / 1.1d))));
if ((J.N(J.Get(self, N.t, ref S[1107])) > 1.7d)) { _ = J.Set(self, N.state, ref S[1108], 2d);
_ = J.Set(J.Get(self, N.obj, ref S[1110]), N.visible, ref S[1111], false);
double i_326 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[1112], J.Get(self, N.col, ref S[1113])));
if ((i_326 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[1114], i_326, 1d);
}
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[1115]), J.O(L12, 20d, 9079434d, 3d, 0.8d, 0.5d, 2d));
}
return default(Val);
}
public static Val Gloomling_69_ctor(Val self, Val pos_363, Val scene_364, Val p44_2) { Val isle_365 = J.Def(p44_2) ? p44_2 : (Val)("main");
_ = J.Set(self, N.isle, ref S[1117], isle_365);
_ = J.Set(self, N.soak, ref S[1118], 0d);
_ = J.Set(self, N.stun, ref S[1119], 0d);
_ = J.Set(self, N.frozen, ref S[1120], 0d);
_ = J.Set(self, N.speed, ref S[1121], 4.6d);
_ = J.Set(self, N.home, ref S[1123], J.M(pos_363, N.clone, ref S[1122]));
_ = J.Set(self, N.pos, ref S[1125], J.M(pos_363, N.clone, ref S[1124]));
_ = J.Set(self, N.vel, ref S[1126], (Val)new Three.Vector3());
_ = J.Set(self, N.hp, ref S[1127], 2d);
_ = J.Set(self, N.dead, ref S[1128], false);
_ = J.Set(self, N.t, ref S[1129], (Lib.Random() * 9d));
_ = J.Set(self, N.air, ref S[1130], false);
_ = J.Set(self, N.hitT, ref S[1131], 0d);
_ = J.Set(self, N.wander, ref S[1132], (Lib.Random() * 6.28d));
_ = J.Set(self, N.fighter, ref S[1133], ((J.Eq(isle_365, (Val)("main")) || J.Eq(isle_365, (Val)("wick"))) && J.Eq(J.GetK(self, "constructor"), (Val)Gloomling_69)));
_ = J.Set(self, N.mode, ref S[1134], "roam");
_ = J.Set(self, N.mt, ref S[1135], 0d);
_ = J.Set(self, N.atkCd, ref S[1136], 0d);
_ = J.Set(self, N.open, ref S[1137], 0d);
_ = J.Set(self, N.side, ref S[1138], ((Lib.Random() < 0.5d) ? (-1d) : 1d));
_ = J.Set(self, N.lunge, ref S[1139], (Val)new Three.Vector3());
Val g_366 = (Val)new Three.Group();
_ = J.Set(self, N.obj, ref S[1140], g_366);
_ = J.M(self, N.build, ref S[1141], g_366);
_ = J.Set(self, N.ice, ref S[1142], (Val)new Three.Mesh(iceGeo_66, iceMat_68()));
_ = J.Set(J.Get(J.Get(self, N.ice, ref S[1145]), N.position, ref S[1146]), N.y, ref S[1147], 0.8d);
_ = J.Set(J.Get(self, N.ice, ref S[1149]), N.visible, ref S[1150], false);
_ = J.M(g_366, N.add, ref S[1151], J.Get(self, N.ice, ref S[1152]));
_ = J.Set(J.Get(g_366, N.userData, ref S[1154]), N.level, ref S[1155], M_world.LEVEL_OF_133(isle_365));
_ = J.M(scene_364, N.add, ref S[1156], g_366);
_ = M_levels.placeNew_13(g_366);
return default(Val);
}
public static Val Gloomling_69_build(Val self, Val g_367) { _ = J.Set(self, N.body, ref S[1157], (Val)new Three.Mesh(gloomGeo_61, gloomMat_58(default(Val))));
_ = J.Set(J.Get(self, N.body, ref S[1159]), N.castShadow, ref S[1160], true);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[1163]), N.position, ref S[1164]), N.y, ref S[1165], 0.75d);
_ = J.M(g_367, N.add, ref S[1166], J.Get(self, N.body, ref S[1167]));
Val em_368 = J.Set(self, N.eyeM, ref S[1168], (Val)new Three.MeshBasicMaterial(J.O(L10, 15788287d)));
{ Arr t98 = (kept82 ??= J.It(J.A((-1d), 1d))); for (int it98 = 0; it98 < t98.n; it98++) { Val s_370 = t98.a[it98];
{ Val e_371 = (Val)new Three.Mesh(((J.N(s_370) < 0d) ? sulkL_63 : sulkR_64), em_368);
_ = J.M(J.Get(e_371, N.position, ref S[1169]), N.set, ref S[1170], (J.N(s_370) * 0.29d), 0.9d, 0.7d);
_ = J.Set(J.Get(e_371, N.rotation, ref S[1172]), N.y, ref S[1173], (J.N(s_370) * 0.38d));
_ = J.M(g_367, N.add, ref S[1174], e_371);
Val f_372 = (Val)new Three.Mesh(footGeo_65, J.Get(J.Get(self, N.body, ref S[1175]), N.material, ref S[1176]));
_ = J.M(J.Get(f_372, N.position, ref S[1177]), N.set, ref S[1178], (J.N(s_370) * 0.34d), 0.1d, 0.22d);
_ = J.M(g_367, N.add, ref S[1179], f_372);
} } }
Val aura_369 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L19, J.Get(M_fx.GLOW_15, N.tex, ref S[1180]), 0d, true, 0.55d, false)));
_ = J.M(J.Get(aura_369, N.scale, ref S[1181]), N.setScalar, ref S[1182], 4.2d);
_ = J.Set(J.Get(aura_369, N.position, ref S[1184]), N.y, ref S[1185], 0.7d);
_ = J.M(g_367, N.add, ref S[1186], aura_369);
return default(Val);
}
public static Val Gloomling_69_blocks(Val self) { return (Val)(false);
}
public static Val Gloomling_69_damage(Val self, Val n_373, Val from_374, Val G_375, Val p47_3, Val p47_4) { Val knock_376 = J.Def(p47_3) ? p47_3 : (Val)(9d);
Val heavy_377 = J.Def(p47_4) ? p47_4 : (Val)(false);
if (J.T(J.Get(self, N.dead, ref S[1187]))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.frozen, ref S[1189])) > 0d)) { _ = J.M(self, N.shatter, ref S[1190], G_375);
return (Val)(true);
}
if (J.T(J.M(self, N.blocks, ref S[1191], heavy_377))) { _ = J.Set(self, N.hitT, ref S[1192], 0.12d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1193], J.X(J.Get(self, N.pos, ref S[1194]), ref S[1195]), (J.Yn(J.Get(self, N.pos, ref S[1196]), ref S[1197]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[1198]), ref S[1199])), J.O(L9, 8d, 14673663d, 5d, 0.3d, 0.3d));
_ = J.M(G_375, N.hintOnce, ref S[1200], "shell", "Its shell turns your spells away. Throw it into the air to flip it: stone, wind or steam.", 9d);
return (Val)(false);
}
if ((J.Gn(self, N.soak, ref S[1202]) > 0d)) { _ = (n_373 = J.Add(n_373, (Val)(1d)));
}
Val caught_378 = (J.T(out Val t101, J.Get(self, N.fighter, ref S[1203])) ? (Val)((J.N(J.Get(self, N.open, ref S[1205])) > 0d)) : t101);
if (J.T(caught_378)) { _ = (n_373 = J.Add(n_373, (Val)(1d)));
_ = J.Set(self, N.reward, ref S[1206], 5d);
}
if (J.T(J.Get(self, N.fighter, ref S[1207]))) { _ = J.M(G_375, N.hitStop, ref S[1208], (((J.Gn(self, N.hp, ref S[1210]) - J.N(n_373)) <= 0d) ? 0.09d : 0.05d));
_ = J.M(G_375, N.shake, ref S[1211], (J.T(caught_378) ? 0.22d : 0.1d));
if (!J.Eq(J.Get(self, N.mode, ref S[1212]), (Val)("down"))) { _ = J.Set(self, N.mode, ref S[1213], "stalk");
_ = J.Set(self, N.atkCd, ref S[1215], Lib.Max(J.Gn(self, N.atkCd, ref S[1214]), 0.7d));
}
_ = J.M(self, N.letGo, ref S[1216], G_375);
}
_ = J.Set(self, N.hp, ref S[1218], (J.Gn(self, N.hp, ref S[1217]) - J.N(n_373)));
_ = J.Set(self, N.hitT, ref S[1219], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
double dx_379 = (J.Xn(J.Get(self, N.pos, ref S[1220]), ref S[1221]) - J.Xn(from_374, ref S[1222]));
double dz_380 = (J.Zn(J.Get(self, N.pos, ref S[1223]), ref S[1224]) - J.Zn(from_374, ref S[1225]));
double d_381 = (J.T(out double t102, Lib.Hypot(dx_379, dz_380)) ? t102 : 1d);
_ = J.M(J.Get(self, N.vel, ref S[1226]), N.set, ref S[1227], ((dx_379 / d_381) * J.N(knock_376)), 6d, ((dz_380 / d_381) * J.N(knock_376)));
_ = J.Set(self, N.air, ref S[1228], true);
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1229], J.X(J.Get(self, N.pos, ref S[1230]), ref S[1231]), (J.Yn(J.Get(self, N.pos, ref S[1232]), ref S[1233]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1234]), ref S[1235])), J.O(L9, 10d, 12165887d, 4d, 0.4d, 0.4d));
if ((J.Gn(self, N.hp, ref S[1237]) <= 0d)) { _ = J.M(self, N.die, ref S[1238], G_375, true);
}
return (Val)(true);
}
public static Val Gloomling_69_freeze(Val self, Val G_382) { if (J.T(J.Get(self, N.dead, ref S[1239]))) { return default(Val);
}
_ = J.Set(self, N.frozen, ref S[1240], 6d);
_ = J.Set(self, N.stun, ref S[1241], 6d);
_ = J.Set(self, N.soak, ref S[1242], 0d);
_ = J.Set(J.Get(self, N.ice, ref S[1244]), N.visible, ref S[1245], true);
_ = J.Set(self, N.air, ref S[1246], true);
_ = J.M(J.Get(self, N.vel, ref S[1247]), N.set, ref S[1248], 0d, 0d, 0d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1249], J.X(J.Get(self, N.pos, ref S[1250]), ref S[1251]), (J.Yn(J.Get(self, N.pos, ref S[1252]), ref S[1253]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1254]), ref S[1255])), J.O(L9, 20d, 14677759d, 4d, 0.6d, 0.4d));
_ = J.M(G_382, N.hintOnce, ref S[1256], "frozen", "Wind froze the soaked gloomling. One more hit of anything will shatter it.", 7d);
return default(Val);
}
public static Val Gloomling_69_shatter(Val self, Val G_383) { _ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1257], J.X(J.Get(self, N.pos, ref S[1258]), ref S[1259]), (J.Yn(J.Get(self, N.pos, ref S[1260]), ref S[1261]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1262]), ref S[1263])), J.O(L9, 40d, 14677759d, 9d, 0.8d, 0.5d));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = J.Set(self, N.frozen, ref S[1264], 0d);
_ = J.M(self, N.die, ref S[1265], G_383, true);
return default(Val);
}
public static Val Gloomling_69_die(Val self, Val G_384, Val drop_385) { if (J.T(J.Get(self, N.dead, ref S[1266]))) { return default(Val);
}
_ = J.Set(self, N.dead, ref S[1267], true);
_ = J.Set(J.Get(self, N.obj, ref S[1269]), N.visible, ref S[1270], false);
_ = J.M(self, N.letGo, ref S[1271], G_384);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(v3_31, N.set, ref S[1272], J.X(J.Get(self, N.pos, ref S[1273]), ref S[1274]), (J.Yn(J.Get(self, N.pos, ref S[1275]), ref S[1276]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1277]), ref S[1278]));
_ = M_fx.burst_22(v3_31, J.O(L9, 26d, 6967216d, 6d, 0.7d, 0.6d));
_ = M_fx.burst_22(v3_31, J.O(L12, 12d, 16773288d, 3d, 0.9d, 0.35d, 2d));
double n_386 = (J.NN(out Val t105, J.Get(self, N.reward, ref S[1279])) ? J.N(t105) : 3d);
if (J.T(drop_385)) { { double i_387 = 0d;
for (; (i_387 < n_386); i_387++) { { _ = J.M(J.Get(G_384, N.motes, ref S[1280]), N.add, ref S[1281], J.M(v3b_32, N.set, ref S[1282], (J.Xn(J.Get(self, N.pos, ref S[1283]), ref S[1284]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(self, N.pos, ref S[1285]), ref S[1286]) + 1.2d), (J.Zn(J.Get(self, N.pos, ref S[1287]), ref S[1288]) + ((Lib.Random() - 0.5d) * 1.6d))), false);
} } }
} else { _ = J.M(G_384, N.addMotes, ref S[1289], n_386);
}
return default(Val);
}
public static Val Gloomling_69_timers(Val self, Val dt_388) { _ = J.Set(self, N.t, ref S[1291], J.Add(J.Get(self, N.t, ref S[1290]), dt_388));
_ = J.Set(self, N.hitT, ref S[1293], (J.Gn(self, N.hitT, ref S[1292]) - J.N(dt_388)));
_ = J.Set(self, N.soak, ref S[1295], Lib.Max(0d, (J.Gn(self, N.soak, ref S[1294]) - J.N(dt_388))));
_ = J.Set(self, N.stun, ref S[1297], Lib.Max(0d, (J.Gn(self, N.stun, ref S[1296]) - J.N(dt_388))));
if (((J.N(J.Get(self, N.frozen, ref S[1299])) > 0d) && (J.Set(self, N.frozen, ref S[1303], (J.N(J.Get(self, N.frozen, ref S[1302])) - J.N(dt_388))) <= 0d))) { _ = J.Set(J.Get(self, N.ice, ref S[1305]), N.visible, ref S[1306], false);
}
return default(Val);
}
public static Val Gloomling_69_fall(Val self, Val dt_389, Val G_390) { Val p_391 = J.Get(self, N.pos, ref S[1307]);
double gy_392 = M_world.groundAt_145(J.Xn(p_391, ref S[1308]), J.Zn(p_391, ref S[1309]), (J.Yn(p_391, ref S[1310]) + 1.5d));
if (J.T(J.Get(self, N.air, ref S[1311]))) { _ = J.Set(J.Tmp(out Val t107, J.Get(self, N.vel, ref S[1312])), N.y, ref S[1314], (J.Yn(t107, ref S[1313]) - (30d * J.N(dt_389))));
_ = J.M(p_391, N.addScaledVector, ref S[1315], J.Get(self, N.vel, ref S[1316]), dt_389);
if (((J.Yn(p_391, ref S[1318]) <= gy_392) && (J.Yn(J.Get(self, N.vel, ref S[1321]), ref S[1322]) < 0d))) { _ = J.Set(p_391, N.y, ref S[1323], gy_392);
_ = J.Set(self, N.air, ref S[1324], false);
_ = J.M(self, N.landed, ref S[1325]);
_ = J.M(J.Get(self, N.vel, ref S[1326]), N.set, ref S[1327], 0d, 0d, 0d);
}
if ((J.Yn(p_391, ref S[1329]) < (-25d))) { _ = J.M(self, N.die, ref S[1330], G_390, false);
}
return (Val)(true);
}
if ((gy_392 == (-double.PositiveInfinity))) { _ = J.Set(self, N.air, ref S[1331], true);
return (Val)(true);
}
return (Val)(false);
}
public static Val Gloomling_69_landed(Val self) { return default(Val);
}
public static Val Gloomling_69_letGo(Val self, Val G_393) { if (J.Eq(J.Get(G_393, N.gloomTurn, ref S[1332]), self)) { _ = J.Set(G_393, N.gloomTurn, ref S[1333], Val.Null);
_ = J.Set(G_393, N.gloomRest, ref S[1334], 0.9d);
}
return default(Val);
}
public static Val Gloomling_69_notice(Val self, Val G_394) { _ = J.Set(self, N.mode, ref S[1335], "stalk");
_ = J.Set(self, N.atkCd, ref S[1336], (0.5d + (Lib.Random() * 0.6d)));
_ = J.Set(self, N.hopT, ref S[1337], 0.35d);
_ = M_audio.sfx_20((Val)("growl"), 0.5d);
{ Arr t108 = J.It(J.Get(G_394, N.gloomlings, ref S[1338])); for (int it108 = 0; it108 < t108.n; it108++) { Val g_395 = t108.a[it108];
{ if (((((!J.Eq(g_395, self) && J.T(J.Get(g_395, N.fighter, ref S[1339]))) && !J.T(J.Get(g_395, N.dead, ref S[1340]))) && J.Eq(J.Get(g_395, N.mode, ref S[1341]), (Val)("roam"))) && (Lib.Hypot((J.Xn(J.Get(g_395, N.pos, ref S[1350]), ref S[1351]) - J.Xn(J.Get(self, N.pos, ref S[1352]), ref S[1353])), (J.Zn(J.Get(g_395, N.pos, ref S[1354]), ref S[1355]) - J.Zn(J.Get(self, N.pos, ref S[1356]), ref S[1357]))) < 13d))) { _ = J.Set(g_395, N.mode, ref S[1358], "stalk");
_ = J.Set(g_395, N.atkCd, ref S[1359], (1d + Lib.Random()));
_ = J.Set(g_395, N.hopT, ref S[1360], 0.35d);
}
} } }
return default(Val);
}
public static Val Gloomling_69_tumble(Val self, Val G_396, Val perfect_397) { _ = J.M(self, N.letGo, ref S[1361], G_396);
_ = J.Set(self, N.mode, ref S[1362], "down");
_ = J.Set(self, N.open, ref S[1363], (J.T(perfect_397) ? 2.6d : 2d));
_ = J.M(J.Get(self, N.lunge, ref S[1364]), N.multiplyScalar, ref S[1365], 0.35d);
_ = M_audio.sfx_20((Val)((J.T(perfect_397) ? "slip" : "thud")), default(Val));
_ = J.M(G_396, N.shake, ref S[1366], 0.15d);
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1367], J.X(J.Get(self, N.pos, ref S[1368]), ref S[1369]), (J.Yn(J.Get(self, N.pos, ref S[1370]), ref S[1371]) + 0.6d), J.Z(J.Get(self, N.pos, ref S[1372]), ref S[1373])), J.O(L20, 16d, 16767370d, 5d, 0.45d, 0.35d, true));
if (J.T(perfect_397)) { _ = J.M(G_396, N.slowMo, ref S[1374], 0.3d);
if (J.NN(out Val t109, J.Get(G_396, N.onNearDodge, ref S[1375]))) { _ = J.CS(t109, G_396); }
}
return default(Val);
}
public static Val Gloomling_69_step(Val self, Val dx_398, Val dz_399, Val dt_400, Val G_401, Val sp_402) { Val p_403 = J.Get(self, N.pos, ref S[1376]);
double nx_404 = (J.Xn(p_403, ref S[1377]) + ((J.N(dx_398) * J.N(sp_402)) * J.N(dt_400)));
double nz_405 = (J.Zn(p_403, ref S[1378]) + ((J.N(dz_399) * J.N(sp_402)) * J.N(dt_400)));
if ((((M_world.groundAt_145(nx_404, nz_405, (J.Yn(p_403, ref S[1380]) + 1.5d)) > (-100000000d)) && (J.T(J.Get(self, N.fearless, ref S[1381])) || !J.T(J.M(G_401, N.inLight, ref S[1382], nx_404, nz_405, 0d)))) && !(J.T(J.Get(self, N.avoid, ref S[1383])) && J.T(J.M(self, N.avoid, ref S[1384], nx_404, nz_405))))) { _ = J.Set(p_403, N.x, ref S[1385], nx_404);
_ = J.Set(p_403, N.z, ref S[1386], nz_405);
_ = J.Set(p_403, N.y, ref S[1388], M_world.groundAt_145(nx_404, nz_405, (J.Yn(p_403, ref S[1387]) + 1.5d)));
return (Val)(true);
}
return (Val)(false);
}
public static Val Gloomling_69_bonk(Val self, Val G_406) { Val p_407 = J.Get(self, N.pos, ref S[1389]);
{ Arr t110 = J.It(M_world.colliders_155); for (int it110 = 0; it110 < t110.n; it110++) { Val c_408 = t110.a[it110];
{ if ((((!J.T(J.Get(c_408, N.camOnly, ref S[1390])) && ((J.Yn(p_407, ref S[1393]) + 0.4d) < J.N(J.Get(c_408, N.top, ref S[1394])))) && ((J.Yn(p_407, ref S[1397]) + 1.4d) > J.N((J.NN(out Val t112, J.Get(c_408, N.bottom, ref S[1398])) ? t112 : (Val)((-1000000000d)))))) && ((Math.Pow((J.Xn(p_407, ref S[1405]) - J.Xn(c_408, ref S[1406])), 2d) + Math.Pow((J.Zn(p_407, ref S[1407]) - J.Zn(c_408, ref S[1408])), 2d)) < Math.Pow((J.Gn(c_408, N.r, ref S[1409]) + (J.T(out double t114, J.Gn(self, N.girth, ref S[1410])) ? t114 : 0.55d)), 2d)))) { return (Val)(true);
}
} } }
{ Arr t115 = J.It(J.Get(G_406, N.platforms, ref S[1411])); for (int it115 = 0; it115 < t115.n; it115++) { Val c_409 = t115.a[it115];
{ if ((((!J.Eq(J.Get(c_409, N.@base, ref S[1412]), default(Val)) && ((J.Yn(p_407, ref S[1415]) + 0.4d) < J.N(J.Get(c_409, N.top, ref S[1416])))) && ((J.Yn(p_407, ref S[1419]) + 1d) > J.N(J.Get(c_409, N.@base, ref S[1420])))) && ((Math.Pow((J.Xn(p_407, ref S[1427]) - J.Xn(c_409, ref S[1428])), 2d) + Math.Pow((J.Zn(p_407, ref S[1429]) - J.Zn(c_409, ref S[1430])), 2d)) < Math.Pow((J.Gn(c_409, N.r, ref S[1431]) + (J.T(out double t117, J.Gn(self, N.girth, ref S[1432])) ? t117 : 0.55d)), 2d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Gloomling_69_fight(Val self, Val dt_410, Val G_411) { if (((((J.T(J.Get(self, N.errand, ref S[1433])) && (J.Gn(self, N.stun, ref S[1435]) <= 0d)) && !J.Eq(J.Get(self, N.mode, ref S[1436]), (Val)("lunge"))) && !J.Eq(J.Get(self, N.mode, ref S[1437]), (Val)("down"))) && !J.Eq(J.Get(self, N.mode, ref S[1438]), (Val)("tell")))) { Val q_431 = J.Get(self, N.errand, ref S[1439]);
double ex_432 = (J.Xn(J.Get(q_431, N.pos, ref S[1440]), ref S[1441]) - J.Xn(J.Get(self, N.pos, ref S[1442]), ref S[1443]));
double ez_433 = (J.Zn(J.Get(q_431, N.pos, ref S[1444]), ref S[1445]) - J.Zn(J.Get(self, N.pos, ref S[1446]), ref S[1447]));
double e_434 = (J.T(out double t118, Lib.Hypot(ex_432, ez_433)) ? t118 : 1d);
_ = J.Set(self, N.atkCd, ref S[1449], Lib.Max(J.Gn(self, N.atkCd, ref S[1448]), 0.5d));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1452]), N.rotation, ref S[1453]), N.y, ref S[1454], Lib.Atan2(ex_432, ez_433));
if ((e_434 > (J.Gn(q_431, N.r, ref S[1456]) + 1.1d))) { _ = J.M(self, N.step, ref S[1457], (ex_432 / e_434), (ez_433 / e_434), dt_410, G_411, 6.5d);
}
return (Val)(true);
}
Val p_412 = J.Get(self, N.pos, ref S[1458]);
Val pl_413 = J.Get(G_411, N.player, ref S[1459]);
Val dk_414 = (((J.T(J.Get(G_411, N.decoy, ref S[1460])) && (J.N(J.Get(J.Get(G_411, N.decoy, ref S[1463]), N.t, ref S[1464])) > 0d)) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_411, N.decoy, ref S[1473]), N.pos, ref S[1474]), ref S[1475]) - J.Xn(p_412, ref S[1476])), (J.Zn(J.Get(J.Get(G_411, N.decoy, ref S[1477]), N.pos, ref S[1478]), ref S[1479]) - J.Zn(p_412, ref S[1480]))) < 16d)) ? J.Get(J.Get(G_411, N.decoy, ref S[1481]), N.pos, ref S[1482]) : Val.Null);
Val tq_415 = (J.T(out Val t120, dk_414) ? t120 : J.Get(pl_413, N.pos, ref S[1483]));
double dx_416 = (J.Xn(tq_415, ref S[1484]) - J.Xn(p_412, ref S[1485]));
double dz_417 = (J.Zn(tq_415, ref S[1486]) - J.Zn(p_412, ref S[1487]));
double d_418 = (J.T(out double t121, Lib.Hypot(dx_416, dz_417)) ? t121 : 0.001d);
double slow_419 = ((J.Gn(self, N.soak, ref S[1489]) > 0d) ? 0.45d : 1d);
_ = J.Set(self, N.atkCd, ref S[1491], (J.Gn(self, N.atkCd, ref S[1490]) - J.N(dt_410)));
_ = J.Set(self, N.mt, ref S[1493], (J.Gn(self, N.mt, ref S[1492]) - J.N(dt_410)));
if (J.Eq(J.Get(self, N.mode, ref S[1494]), (Val)("down"))) { _ = J.Set(self, N.open, ref S[1496], (J.N(J.Get(self, N.open, ref S[1495])) - J.N(dt_410)));
if ((J.Gn(self, N.stun, ref S[1498]) <= 0d)) { _ = J.M(self, N.step, ref S[1499], J.X(J.Get(self, N.lunge, ref S[1500]), ref S[1501]), J.Z(J.Get(self, N.lunge, ref S[1502]), ref S[1503]), dt_410, G_411, 1d);
}
_ = J.M(J.Get(self, N.lunge, ref S[1504]), N.multiplyScalar, ref S[1505], Lib.Max(0d, (1d - (5d * J.N(dt_410)))));
if ((J.N(J.Get(self, N.open, ref S[1507])) <= 0d)) { _ = J.Set(self, N.open, ref S[1508], 0d);
_ = J.Set(self, N.mode, ref S[1509], "stalk");
_ = J.Set(self, N.atkCd, ref S[1510], 0.8d);
_ = J.Set(self, N.hopT, ref S[1511], 0.35d);
}
return (Val)(true);
}
if ((J.Gn(self, N.stun, ref S[1513]) > 0d)) { _ = J.M(self, N.letGo, ref S[1514], G_411);
if (!J.Eq(J.Get(self, N.mode, ref S[1515]), (Val)("roam"))) { _ = J.Set(self, N.mode, ref S[1516], "stalk");
}
return (Val)(true);
}
if (J.Eq(J.Get(self, N.mode, ref S[1517]), (Val)("lunge"))) { _ = J.Set(p_412, N.x, ref S[1521], (J.Xn(p_412, ref S[1518]) + (J.Xn(J.Get(self, N.lunge, ref S[1519]), ref S[1520]) * J.N(dt_410))));
_ = J.Set(p_412, N.z, ref S[1525], (J.Zn(p_412, ref S[1522]) + (J.Zn(J.Get(self, N.lunge, ref S[1523]), ref S[1524]) * J.N(dt_410))));
double gy_435 = M_world.groundAt_145(J.Xn(p_412, ref S[1526]), J.Zn(p_412, ref S[1527]), (J.Yn(p_412, ref S[1528]) + 1.5d));
if (((gy_435 < (-100000000d)) || (gy_435 < (J.Yn(p_412, ref S[1530]) - 2.5d)))) { _ = J.M(self, N.letGo, ref S[1531], G_411);
_ = J.Set(self, N.mode, ref S[1532], "roam");
_ = J.Set(self, N.air, ref S[1533], true);
_ = J.M(J.Get(self, N.vel, ref S[1534]), N.set, ref S[1535], J.X(J.Get(self, N.lunge, ref S[1536]), ref S[1537]), 3d, J.Z(J.Get(self, N.lunge, ref S[1538]), ref S[1539]));
return (Val)(true);
}
_ = J.Set(p_412, N.y, ref S[1540], gy_435);
if (J.T(J.M(self, N.bonk, ref S[1541], G_411))) { _ = J.Set(p_412, N.x, ref S[1545], (J.Xn(p_412, ref S[1542]) - (J.Xn(J.Get(self, N.lunge, ref S[1543]), ref S[1544]) * J.N(dt_410))));
_ = J.Set(p_412, N.z, ref S[1549], (J.Zn(p_412, ref S[1546]) - (J.Zn(J.Get(self, N.lunge, ref S[1547]), ref S[1548]) * J.N(dt_410))));
_ = J.M(self, N.tumble, ref S[1550], G_411, false);
return (Val)(true);
}
if ((Lib.Random() < (J.N(dt_410) * 40d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1551], J.X(p_412, ref S[1552]), (J.Yn(p_412, ref S[1553]) + 0.5d), J.Z(p_412, ref S[1554])), J.O(L6, 0d, 1d, 0d), J.O(L7, 16751178d, 0.35d, 0.4d));
}
if ((!J.T(J.Get(G_411, N.peace, ref S[1555])) && (Math.Abs((J.Yn(J.Get(pl_413, N.pos, ref S[1559]), ref S[1560]) - J.Yn(p_412, ref S[1561]))) < 1.7d))) { double e_436 = Lib.Hypot((J.Xn(J.Get(pl_413, N.pos, ref S[1562]), ref S[1563]) - J.Xn(p_412, ref S[1564])), (J.Zn(J.Get(pl_413, N.pos, ref S[1565]), ref S[1566]) - J.Zn(p_412, ref S[1567])));
if (((J.Gn(pl_413, N.dodgeT, ref S[1569]) > 0d) && (e_436 < J.N(J.Add((Val)(3.9d), (J.T(out Val t123, J.Get(self, N.reach, ref S[1571])) ? t123 : (Val)(0d))))))) { _ = J.Set(self, N.beaten, ref S[1572], true);
}
if ((J.T(J.Get(self, N.beaten, ref S[1573])) && (e_436 > (J.NN(out Val t125, J.Get(self, N.lastE, ref S[1575])) ? J.N(t125) : 99d)))) { _ = J.M(self, N.tumble, ref S[1576], G_411, true);
return (Val)(true);
}
_ = J.Set(self, N.lastE, ref S[1577], e_436);
if ((((!J.T(dk_414) && !J.T(J.Get(self, N.beaten, ref S[1578]))) && (e_436 < J.N((J.T(out Val t127, J.Get(self, N.reach, ref S[1580])) ? t127 : (Val)(1.45d))))) && (J.Gn(pl_413, N.iframes, ref S[1582]) <= 0d))) { _ = J.M(pl_413, N.hurt, ref S[1583], p_412, G_411);
_ = J.Set(self, N.mt, ref S[1584], 0d);
}
}
if ((J.Gn(self, N.mt, ref S[1586]) <= 0d)) { if (J.T(J.Get(self, N.beaten, ref S[1587]))) { _ = J.M(self, N.tumble, ref S[1588], G_411, true);
return (Val)(true);
}
_ = J.M(self, N.letGo, ref S[1589], G_411);
_ = J.Set(self, N.mode, ref S[1590], "rest");
_ = J.Set(self, N.mt, ref S[1591], 0.7d);
}
return (Val)(true);
}
Val sees_420 = (J.T(out Val t128, (J.T(out Val t129, (Val)(((!J.T(J.Get(G_411, N.peace, ref S[1592])) && !J.T(J.Get(pl_413, N.frozen, ref S[1593]))) && (Math.Abs((J.Yn(tq_415, ref S[1596]) - J.Yn(p_412, ref S[1597]))) < 6d)))) ? (J.T(out Val t131, J.Get(self, N.fearless, ref S[1598])) ? t131 : (Val)(!J.T(J.M(G_411, N.inLight, ref S[1599], J.X(tq_415, ref S[1600]), J.Z(tq_415, ref S[1601]), 1.5d)))) : t129)) ? (Val)(!(J.T(J.Get(G_411, N.masked, ref S[1602])) && !J.T(dk_414))) : t128);
Val light_421 = (J.T(J.Get(self, N.fearless, ref S[1603])) ? Val.Null : J.M(G_411, N.lightPushAt, ref S[1604], J.X(p_412, ref S[1605]), J.Z(p_412, ref S[1606])));
if (((J.T(light_421) || !J.T(sees_420)) || (d_418 > 20d))) { _ = J.M(self, N.letGo, ref S[1607], G_411);
_ = J.Set(self, N.mode, ref S[1608], "roam");
return (Val)(false);
}
if (J.Eq(J.Get(self, N.mode, ref S[1609]), (Val)("roam"))) { if ((d_418 > 16d)) { return (Val)(false);
}
_ = J.M(self, N.notice, ref S[1610], G_411);
}
double ux_422 = (dx_416 / d_418);
double uz_423 = (dz_417 / d_418);
double face_424 = Lib.Atan2(ux_422, uz_423);
if (J.Eq(J.Get(self, N.mode, ref S[1611]), (Val)("tell"))) { if ((J.Gn(self, N.mt, ref S[1613]) > 0.14d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[1616]), N.rotation, ref S[1617]), N.y, ref S[1618], face_424);
_ = J.M(J.Get(self, N.lunge, ref S[1619]), N.set, ref S[1620], ux_422, 0d, uz_423);
}
if ((Lib.Random() < (J.N(dt_410) * 26d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1621], (J.Xn(p_412, ref S[1622]) + ((Lib.Random() - 0.5d) * 1.4d)), (J.Yn(p_412, ref S[1623]) + 0.2d), (J.Zn(p_412, ref S[1624]) + ((Lib.Random() - 0.5d) * 1.4d))), J.O(L6, 0d, 2.4d, 0d), J.O(L7, 16752714d, 0.4d, 0.3d));
}
if ((J.Gn(self, N.mt, ref S[1626]) <= 0d)) { _ = J.Set(self, N.mode, ref S[1627], "lunge");
_ = J.Set(self, N.mt, ref S[1628], 0.5d);
_ = J.Set(self, N.beaten, ref S[1629], false);
_ = J.Set(self, N.lastE, ref S[1630], 99d);
_ = J.M(J.Get(self, N.lunge, ref S[1631]), N.setLength, ref S[1632], ((J.T(out double t133, J.Gn(self, N.rush, ref S[1633])) ? t133 : 16.5d) * slow_419));
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
return (Val)(true);
}
if (J.Eq(J.Get(self, N.mode, ref S[1634]), (Val)("rest"))) { if ((J.Gn(self, N.mt, ref S[1636]) <= 0d)) { _ = J.Set(self, N.mode, ref S[1637], "stalk");
_ = J.Set(self, N.atkCd, ref S[1638], (1.1d + (Lib.Random() * 0.8d)));
}
return (Val)(true);
}
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1641]), N.rotation, ref S[1642]), N.y, ref S[1643], face_424);
double want_425 = 4.8d;
double near_426 = ((d_418 < (want_425 - 0.8d)) ? (-1d) : ((d_418 > (want_425 + 1.2d)) ? 1d : 0d));
double round_427 = (((near_426 > 0d) && (d_418 > 8d)) ? 0.25d : 0.8d);
double mx_428 = ((ux_422 * near_426) - ((uz_423 * J.N(J.Get(self, N.side, ref S[1644]))) * round_427));
double mz_429 = ((uz_423 * near_426) + ((ux_422 * J.N(J.Get(self, N.side, ref S[1645]))) * round_427));
{ Arr t135 = J.It(J.Get(G_411, N.gloomlings, ref S[1646])); for (int it135 = 0; it135 < t135.n; it135++) { Val g_437 = t135.a[it135];
{ if (((!J.Eq(g_437, self) && !J.T(J.Get(g_437, N.dead, ref S[1647]))) && J.T(J.Get(g_437, N.fighter, ref S[1648])))) { double ex_438 = (J.Xn(p_412, ref S[1649]) - J.Xn(J.Get(g_437, N.pos, ref S[1650]), ref S[1651]));
double ez_439 = (J.Zn(p_412, ref S[1652]) - J.Zn(J.Get(g_437, N.pos, ref S[1653]), ref S[1654]));
double e_440 = Lib.Hypot(ex_438, ez_439);
if (((e_440 < 2.6d) && (e_440 > 0.01d))) { _ = (mx_428 += ((ex_438 / e_440) * 0.9d));
_ = (mz_429 += ((ez_439 / e_440) * 0.9d));
}
}
} } }
double ml_430 = (J.T(out double t136, Lib.Hypot(mx_428, mz_429)) ? t136 : 1d);
if (!J.T(J.M(self, N.step, ref S[1655], (mx_428 / ml_430), (mz_429 / ml_430), dt_410, G_411, (((d_418 > 8d) ? 6d : 3.6d) * slow_419)))) { _ = J.Set(self, N.side, ref S[1657], (J.N(J.Get(self, N.side, ref S[1656])) * (-1d)));
}
if ((((((J.Gn(self, N.atkCd, ref S[1659]) <= 0d) && (d_418 < 6.8d)) && !J.T(J.Get(G_411, N.gloomTurn, ref S[1660]))) && !(J.Gn(G_411, N.gloomRest, ref S[1662]) > 0d)) && (Math.Abs((J.Yn(tq_415, ref S[1665]) - J.Yn(p_412, ref S[1666]))) < 1.7d))) { _ = J.Set(G_411, N.gloomTurn, ref S[1667], self);
_ = J.Set(self, N.mode, ref S[1668], "tell");
_ = J.Set(self, N.mt, ref S[1669], 0.62d);
_ = J.M(J.Get(self, N.lunge, ref S[1670]), N.set, ref S[1671], ux_422, 0d, uz_423);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
}
return (Val)(true);
}
public static Val Gloomling_69_update(Val self, Val dt_441, Val G_442) { if (J.T(J.Get(self, N.dead, ref S[1672]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[1673], dt_441);
Val p_443 = J.Get(self, N.pos, ref S[1674]);
Val pl_444 = J.Get(G_442, N.player, ref S[1675]);
if ((J.T(J.Get(self, N.fighter, ref S[1676])) && J.T(J.Get(self, N.air, ref S[1677])))) { _ = J.M(self, N.letGo, ref S[1678], G_442);
if ((J.Eq(J.Get(self, N.mode, ref S[1679]), (Val)("tell")) || J.Eq(J.Get(self, N.mode, ref S[1680]), (Val)("lunge")))) { _ = J.Set(self, N.mode, ref S[1681], "stalk");
}
}
if ((((J.T(J.Get(self, N.fighter, ref S[1682])) && !J.T(J.Get(self, N.air, ref S[1683]))) && (M_world.groundAt_145(J.Xn(p_443, ref S[1687]), J.Zn(p_443, ref S[1688]), (J.Yn(p_443, ref S[1689]) + 1.5d)) > (-100000000d))) && J.T(J.M(self, N.fight, ref S[1690], dt_441, G_442)))) { _ = J.M(self, N.pose, ref S[1691], dt_441);
return default(Val);
}
if (!J.T(J.M(self, N.fall, ref S[1692], dt_441, G_442))) { Val dk_445 = (((J.T(J.Get(G_442, N.decoy, ref S[1693])) && (J.N(J.Get(J.Get(G_442, N.decoy, ref S[1696]), N.t, ref S[1697])) > 0d)) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_442, N.decoy, ref S[1706]), N.pos, ref S[1707]), ref S[1708]) - J.Xn(p_443, ref S[1709])), (J.Zn(J.Get(J.Get(G_442, N.decoy, ref S[1710]), N.pos, ref S[1711]), ref S[1712]) - J.Zn(p_443, ref S[1713]))) < 16d)) ? J.Get(J.Get(G_442, N.decoy, ref S[1714]), N.pos, ref S[1715]) : Val.Null);
Val tq_446 = (J.T(out Val t137, dk_445) ? t137 : J.Get(pl_444, N.pos, ref S[1716]));
double dx_447 = (J.Xn(tq_446, ref S[1717]) - J.Xn(p_443, ref S[1718]));
double dz_448 = (J.Zn(tq_446, ref S[1719]) - J.Zn(p_443, ref S[1720]));
double d_449 = Lib.Hypot(dx_447, dz_448);
double mx_450 = 0d;
double mz_451 = 0d;
double sp_452 = 0d;
Val lightPush_453 = (J.T(J.Get(self, N.fearless, ref S[1721])) ? Val.Null : J.M(G_442, N.lightPushAt, ref S[1722], J.X(p_443, ref S[1723]), J.Z(p_443, ref S[1724])));
if ((J.Gn(self, N.stun, ref S[1726]) > 0d)) { _ = (sp_452 = 0d);
} else if (J.T(lightPush_453)) { _ = (mx_450 = J.Xn(lightPush_453, ref S[1727]));
_ = (mz_451 = J.Zn(lightPush_453, ref S[1728]));
_ = (sp_452 = 5d);
} else if (((d_449 < 13d) && J.T((J.NN(out Val t138, J.Get(G_442, N.glim, ref S[1729])) ? J.M(t138, N.fears, ref S[1730], self) : default(Val))))) { _ = (mx_450 = ((-dx_447) / (J.T(out double t139, d_449) ? t139 : 1d)));
_ = (mz_451 = ((-dz_448) / (J.T(out double t140, d_449) ? t140 : 1d)));
_ = (sp_452 = 4.9d);
} else if (((((!J.T(J.Get(G_442, N.peace, ref S[1731])) && (d_449 < 16d)) && (Math.Abs((J.Yn(tq_446, ref S[1734]) - J.Yn(p_443, ref S[1735]))) < 6d)) && (J.T(J.Get(self, N.fearless, ref S[1736])) || !J.T(J.M(G_442, N.inLight, ref S[1737], J.X(tq_446, ref S[1738]), J.Z(tq_446, ref S[1739]), 1.5d)))) && !(J.T(J.Get(G_442, N.masked, ref S[1740])) && !J.T(dk_445)))) { _ = (mx_450 = (dx_447 / d_449));
_ = (mz_451 = (dz_448 / d_449));
_ = (sp_452 = J.Gn(self, N.speed, ref S[1741]));
} else { _ = J.Set(self, N.wander, ref S[1743], J.Add(J.Get(self, N.wander, ref S[1742]), (Val)((((Lib.Random() - 0.5d) * J.N(dt_441)) * 3d))));
double hx_456 = (J.Xn(J.Get(self, N.home, ref S[1744]), ref S[1745]) - J.Xn(p_443, ref S[1746]));
double hz_457 = (J.Zn(J.Get(self, N.home, ref S[1747]), ref S[1748]) - J.Zn(p_443, ref S[1749]));
double hd_458 = Lib.Hypot(hx_456, hz_457);
if ((hd_458 > 6d)) { _ = (mx_450 = (hx_456 / hd_458));
_ = (mz_451 = (hz_457 / hd_458));
} else { _ = (mx_450 = Lib.Cos(J.N(J.Get(self, N.wander, ref S[1750]))));
_ = (mz_451 = Lib.Sin(J.N(J.Get(self, N.wander, ref S[1751]))));
}
_ = (sp_452 = 1.3d);
}



if ((J.Gn(self, N.soak, ref S[1753]) > 0d)) { _ = (sp_452 = (sp_452 * 0.4d));
if ((Lib.Random() < (J.N(dt_441) * 8d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1754], J.X(p_443, ref S[1755]), (J.Yn(p_443, ref S[1756]) + 1.2d), J.Z(p_443, ref S[1757])), J.O(L6, 0d, (-1d), 0d), J.O(L21, 9425151d, 0.5d, 0.25d, 8d));
}
}
double nx_454 = (J.Xn(p_443, ref S[1758]) + ((mx_450 * sp_452) * J.N(dt_441)));
double nz_455 = (J.Zn(p_443, ref S[1759]) + ((mz_451 * sp_452) * J.N(dt_441)));
if ((((M_world.groundAt_145(nx_454, nz_455, (J.Yn(p_443, ref S[1761]) + 1.5d)) > (-100000000d)) && !(((sp_452 < 5d) && !J.T(J.Get(self, N.fearless, ref S[1762]))) && J.T(J.M(G_442, N.inLight, ref S[1763], nx_454, nz_455, 0d)))) && !(J.T(J.Get(self, N.avoid, ref S[1764])) && J.T(J.M(self, N.avoid, ref S[1765], nx_454, nz_455))))) { _ = J.Set(p_443, N.x, ref S[1766], nx_454);
_ = J.Set(p_443, N.z, ref S[1767], nz_455);
}
_ = J.Set(p_443, N.y, ref S[1771], M_world.groundAt_145(J.Xn(p_443, ref S[1768]), J.Zn(p_443, ref S[1769]), (J.Yn(p_443, ref S[1770]) + 1.5d)));
if ((sp_452 > 0d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[1774]), N.rotation, ref S[1775]), N.y, ref S[1776], Lib.Atan2(mx_450, mz_451));
}
if ((((((!J.T(J.Get(self, N.fighter, ref S[1777])) && !J.T(J.Get(G_442, N.peace, ref S[1778]))) && !J.T(dk_445)) && (J.Gn(self, N.stun, ref S[1780]) <= 0d)) && (d_449 < J.N((J.NN(out Val t143, J.Get(self, N.reach, ref S[1782])) ? t143 : (Val)(1.45d))))) && (Math.Abs((J.Yn(J.Get(pl_444, N.pos, ref S[1786]), ref S[1787]) - J.Yn(p_443, ref S[1788]))) < 1.7d))) { _ = J.M(pl_444, N.hurt, ref S[1789], p_443, G_442);
}
}
if (J.T(J.Get(self, N.dead, ref S[1790]))) { return default(Val);
}
_ = J.M(self, N.pose, ref S[1791], dt_441);
return default(Val);
}
public static Val Gloomling_69_pose(Val self, Val dt_459) { if (J.T(J.Get(self, N.fighter, ref S[1792]))) { return J.M(self, N.fightPose, ref S[1793], dt_459);
}
Val p_460 = J.Get(self, N.pos, ref S[1794]);
Val still_461 = (J.T(out Val t144, J.Get(self, N.air, ref S[1795])) ? t144 : (Val)((J.Gn(self, N.stun, ref S[1797]) > 0d)));
double hop_462 = (J.T(still_461) ? 0d : (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[1798])) * 6d))) * 0.45d));
double sq_463 = (J.T(still_461) ? 1d : (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1799])) * 12d)) * 0.08d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1800]), N.position, ref S[1801]), N.set, ref S[1802], J.X(p_460, ref S[1803]), (J.Yn(p_460, ref S[1804]) + hop_462), J.Z(p_460, ref S[1805]));
_ = J.M(J.Get(J.Get(self, N.body, ref S[1806]), N.scale, ref S[1807]), N.set, ref S[1808], (1d / sq_463), (sq_463 * ((J.Gn(self, N.hitT, ref S[1810]) > 0d) ? 0.6d : 1d)), (1d / sq_463));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[1811]), N.material, ref S[1812]), N.emissive, ref S[1813]), N.setHex, ref S[1814], ((J.Gn(self, N.hitT, ref S[1816]) > 0d) ? 16777215d : 1576750d));
return default(Val);
}
public static Val Gloomshell_78_ctor(Val self, Val pos_496, Val scene_497, Val isle_498) { _ = Gloomling_69_ctor(self, pos_496, scene_497, isle_498);
_ = J.Set(self, N.hp, ref S[1895], 3d);
_ = J.Set(self, N.speed, ref S[1896], 3.1d);
_ = J.Set(self, N.reach, ref S[1897], 1.9d);
_ = J.Set(self, N.reward, ref S[1898], 6d);
_ = J.Set(self, N.flipped, ref S[1899], 0d);
_ = J.Set(self, N.thrown, ref S[1900], false);
return default(Val);
}
public static Val Gloomshell_78_build(Val self, Val g_499) { _ = Gloomling_69_build(self, g_499);
_ = J.Set(self, N.inner, ref S[1901], (Val)new Three.Group());
_ = J.M(g_499, N.add, ref S[1902], J.Get(self, N.inner, ref S[1903]));
_ = J.M(J.Get(g_499, N.scale, ref S[1904]), N.setScalar, ref S[1905], 1.35d);
Val shellM_500 = gloomMat_58(J.O(L22, 6972040d, 1840944d, true, 10129624d));
Val hornM_501 = gloomMat_58(J.O(L23, 12103376d, 2235444d, 14209279d));
_ = J.Set(self, N.shell, ref S[1906], (Val)new Three.Group());
Val dome_502 = (Val)new Three.Mesh(shellGeo_77(), shellM_500);
_ = J.Set(dome_502, N.castShadow, ref S[1907], true);
_ = J.M(J.Get(self, N.shell, ref S[1908]), N.add, ref S[1909], dome_502);
Val lip_503 = (Val)new Three.Mesh(shellLip_75, hornM_501);
_ = J.Set(J.Get(lip_503, N.rotation, ref S[1911]), N.x, ref S[1912], (Math.PI / 2d));
_ = J.Set(J.Get(lip_503, N.position, ref S[1914]), N.y, ref S[1915], (-0.13d));
_ = J.M(J.Get(self, N.shell, ref S[1916]), N.add, ref S[1917], lip_503);
{ double i_505 = 0d;
for (; (i_505 < 7d); i_505++) { { double a_506 = (((i_505 / 7d) * 6.283d) + 0.45d);
Val sp_507 = (Val)new Three.Mesh(hornGeo_74, hornM_501);
_ = J.M(J.Get(sp_507, N.position, ref S[1918]), N.set, ref S[1919], (Lib.Cos(a_506) * 0.72d), 0.5d, (Lib.Sin(a_506) * 0.72d));
_ = J.M(J.Get(sp_507, N.rotation, ref S[1920]), N.set, ref S[1921], 0d, (-a_506), (-0.85d), "YXZ");
_ = J.Set(sp_507, N.castShadow, ref S[1922], true);
_ = J.M(J.Get(self, N.shell, ref S[1923]), N.add, ref S[1924], sp_507);
} } }
Val top_504 = (Val)new Three.Mesh(hornGeo_74, hornM_501);
_ = J.Set(J.Get(top_504, N.position, ref S[1926]), N.y, ref S[1927], 0.84d);
_ = J.M(J.Get(top_504, N.scale, ref S[1928]), N.setScalar, ref S[1929], 1.35d);
_ = J.M(J.Get(self, N.shell, ref S[1930]), N.add, ref S[1931], top_504);
_ = J.Set(J.Get(J.Get(self, N.shell, ref S[1934]), N.position, ref S[1935]), N.y, ref S[1936], 0.72d);
_ = J.M(g_499, N.add, ref S[1937], J.Get(self, N.shell, ref S[1938]));
return default(Val);
}
public static Val Gloomshell_78_blocks(Val self, Val heavy_508) { return (Val)(((J.Gn(self, N.flipped, ref S[1940]) <= 0d) && !J.T(heavy_508)));
}
public static Val Gloomshell_78_landed(Val self) { if (J.T(J.Get(self, N.thrown, ref S[1941]))) { _ = J.Set(self, N.flipped, ref S[1942], 4.5d);
_ = J.Set(self, N.stun, ref S[1943], 4.5d);
_ = J.Set(self, N.thrown, ref S[1944], false);
_ = M_audio.sfx_20((Val)("land"), default(Val));
}
return default(Val);
}
public static Val Gloomshell_78_update(Val self, Val dt_509, Val G_510) { if (J.T(J.Get(self, N.dead, ref S[1945]))) { return default(Val);
}
if ((J.T(J.Get(self, N.air, ref S[1946])) && (J.Yn(J.Get(self, N.vel, ref S[1949]), ref S[1950]) > 7d))) { _ = J.Set(self, N.thrown, ref S[1951], true);
}
_ = J.Set(self, N.flipped, ref S[1953], Lib.Max(0d, (J.Gn(self, N.flipped, ref S[1952]) - J.N(dt_509))));
_ = Gloomling_69_update(self, dt_509, G_510);
double want_511 = (((J.Gn(self, N.flipped, ref S[1955]) > 0d) || J.T(J.Get(self, N.thrown, ref S[1956]))) ? Math.PI : 0d);
_ = J.Set(J.Tmp(out Val t156, J.Get(J.Get(self, N.obj, ref S[1957]), N.rotation, ref S[1958])), N.z, ref S[1963], (J.Zn(t156, ref S[1959]) + ((want_511 - J.Zn(J.Get(J.Get(self, N.obj, ref S[1960]), N.rotation, ref S[1961]), ref S[1962])) * Lib.Min(1d, (J.N(dt_509) * 10d)))));
if ((J.Gn(self, N.flipped, ref S[1965]) > 0d)) { _ = J.Set(J.Tmp(out Val t157, J.Get(J.Get(self, N.obj, ref S[1966]), N.position, ref S[1967])), N.y, ref S[1969], (J.Yn(t157, ref S[1968]) + 2d));
_ = J.Set(J.Tmp(out Val t158, J.Get(J.Get(self, N.obj, ref S[1970]), N.rotation, ref S[1971])), N.y, ref S[1974], (J.Yn(t158, ref S[1972]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1973])) * 14d)) * 0.04d)));
}
return default(Val);
}
public static Val Gloomwing_81_ctor(Val self, Val pos_525, Val scene_526, Val isle_527) { _ = Gloomling_69_ctor(self, pos_525, scene_526, isle_527);
_ = J.Set(self, N.hp, ref S[1985], 2d);
_ = J.Set(self, N.reward, ref S[1986], 4d);
_ = J.Set(self, N.hover, ref S[1987], 4.4d);
_ = J.Set(self, N.mode, ref S[1988], "drift");
_ = J.Set(self, N.mt, ref S[1989], (Lib.Random() * 2d));
_ = J.Set(self, N.dive, ref S[1990], (Val)new Three.Vector3());
_ = J.Set(J.Tmp(out Val t159, J.Get(self, N.pos, ref S[1991])), N.y, ref S[1994], (J.Yn(t159, ref S[1992]) + J.Gn(self, N.hover, ref S[1993])));
_ = J.Set(self, N.ang, ref S[1995], (Lib.Random() * 6.28d));
return default(Val);
}
public static Val Gloomwing_81_build(Val self, Val g_528) { _ = J.Set(self, N.body, ref S[1996], (Val)new Three.Mesh(wingBody_79, gloomMat_58(default(Val))));
_ = J.Set(J.Get(self, N.body, ref S[1998]), N.castShadow, ref S[1999], true);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[2002]), N.position, ref S[2003]), N.y, ref S[2004], 0.75d);
_ = J.M(g_528, N.add, ref S[2005], J.Get(self, N.body, ref S[2006]));
Val em_529 = (Val)new Three.MeshBasicMaterial(J.O(L10, 16771488d));
{ Arr t162 = (kept83 ??= J.It(J.A((-1d), 1d))); for (int it162 = 0; it162 < t162.n; it162++) { Val s_531 = t162.a[it162];
{ Val e_532 = (Val)new Three.Mesh(((J.N(s_531) < 0d) ? sulkL_63 : sulkR_64), em_529);
_ = J.M(J.Get(e_532, N.scale, ref S[2007]), N.setScalar, ref S[2008], 0.85d);
_ = J.M(J.Get(e_532, N.position, ref S[2009]), N.set, ref S[2010], (J.N(s_531) * 0.22d), 0.84d, 0.49d);
_ = J.Set(J.Get(e_532, N.rotation, ref S[2012]), N.y, ref S[2013], (J.N(s_531) * 0.4d));
_ = J.M(g_528, N.add, ref S[2014], e_532);
} } }
Val wm_530 = gloomMat_58(J.O(L24, 16777215d, 1182754d, Three.DoubleSide, true));
_ = J.Set(self, N.wings, ref S[2015], J.A());
{ Arr t164 = (kept84 ??= J.It(J.A((-1d), 1d))); for (int it164 = 0; it164 < t164.n; it164++) { Val s_533 = t164.a[it164];
{ Val w_534 = (Val)new Three.Mesh(wingG_80, wm_530);
_ = J.Set(J.Get(w_534, N.scale, ref S[2017]), N.x, ref S[2018], s_533);
_ = J.M(J.Get(w_534, N.position, ref S[2019]), N.set, ref S[2020], (J.N(s_533) * 0.35d), 0.8d, 0d);
_ = J.Set(w_534, N.castShadow, ref S[2021], true);
_ = J.M(g_528, N.add, ref S[2022], w_534);
_ = J.M(J.Get(self, N.wings, ref S[2023]), N.push, ref S[2024], w_534);
} } }
return default(Val);
}
public static Val Gloomwing_81_update(Val self, Val dt_535, Val G_536) { double flap_539 = default(double);
if (J.T(J.Get(self, N.dead, ref S[2025]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[2026], dt_535);
Val p_537 = J.Get(self, N.pos, ref S[2027]);
Val pl_538 = J.Get(G_536, N.player, ref S[2028]);
_ = J.Set(self, N.mt, ref S[2030], (J.Gn(self, N.mt, ref S[2029]) - J.N(dt_535)));
flap_539 = ((J.Gn(self, N.stun, ref S[2032]) > 0d) ? 0.2d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[2033])) * (J.Eq(J.Get(self, N.mode, ref S[2034]), (Val)("dive")) ? 22d : 12d))) * 0.7d));
_ = J.M(J.Get(self, N.wings, ref S[2035]), N.forEach, ref S[2036], J.F2((_73, w_547, i_548) => { _ = J.Set(J.Get(w_547, N.rotation, ref S[2038]), N.z, ref S[2039], ((J.T(i_548) ? 1d : (-1d)) * flap_539));
return default(Val);
}));
if ((J.T(J.Get(self, N.air, ref S[2040])) || (J.Gn(self, N.stun, ref S[2042]) > 0d))) { if ((!J.T(J.M(self, N.fall, ref S[2043], dt_535, G_536)) && (J.Gn(self, N.stun, ref S[2045]) <= 0d))) { _ = J.Set(self, N.mode, ref S[2046], "rise");
}
if (!J.T(J.Get(self, N.dead, ref S[2047]))) { _ = J.M(self, N.pose, ref S[2048], dt_535);
}
return default(Val);
}
double gy_540 = M_world.groundAt_145(J.Xn(p_537, ref S[2049]), J.Zn(p_537, ref S[2050]), (J.Yn(p_537, ref S[2051]) + 3d));
double floor_541 = ((gy_540 > (-100000000d)) ? gy_540 : J.Yn(J.Get(self, N.home, ref S[2052]), ref S[2053]));
double dx_542 = (J.Xn(J.Get(pl_538, N.pos, ref S[2054]), ref S[2055]) - J.Xn(p_537, ref S[2056]));
double dz_543 = (J.Zn(J.Get(pl_538, N.pos, ref S[2057]), ref S[2058]) - J.Zn(p_537, ref S[2059]));
double d_544 = Lib.Hypot(dx_542, dz_543);
double sp_545 = ((J.Gn(self, N.soak, ref S[2061]) > 0d) ? 0.45d : 1d);
Val lit_546 = J.M(G_536, N.inLight, ref S[2062], J.X(p_537, ref S[2063]), J.Z(p_537, ref S[2064]), 0d);
if (J.Eq(J.Get(self, N.mode, ref S[2065]), (Val)("rise"))) { _ = J.Set(p_537, N.y, ref S[2067], (J.Yn(p_537, ref S[2066]) + (5d * J.N(dt_535))));
if ((J.Yn(p_537, ref S[2070]) >= (floor_541 + J.Gn(self, N.hover, ref S[2071])))) { _ = J.Set(self, N.mode, ref S[2072], "drift");
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2073]), (Val)("drift"))) { bool seen_549 = (((((!J.T(J.Get(G_536, N.peace, ref S[2074])) && (d_544 < 20d)) && !J.T((J.NN(out Val t167, J.Get(G_536, N.glim, ref S[2075])) ? J.M(t167, N.fears, ref S[2076], self) : default(Val)))) && !J.T(lit_546)) && !J.T(J.M(G_536, N.inLight, ref S[2077], J.X(J.Get(pl_538, N.pos, ref S[2078]), ref S[2079]), J.Z(J.Get(pl_538, N.pos, ref S[2080]), ref S[2081]), 1.5d))) && (Math.Abs((J.Yn(J.Get(pl_538, N.pos, ref S[2084]), ref S[2085]) - floor_541)) < 9d));
Val tx_550 = default(Val);
Val tz_551 = default(Val);
if (seen_549) { _ = (tx_550 = (Val)((J.Xn(J.Get(pl_538, N.pos, ref S[2086]), ref S[2087]) - ((dx_542 / (J.T(out double t168, d_544) ? t168 : 1d)) * 7d))));
_ = (tz_551 = (Val)((J.Zn(J.Get(pl_538, N.pos, ref S[2088]), ref S[2089]) - ((dz_543 / (J.T(out double t169, d_544) ? t169 : 1d)) * 7d))));
} else { _ = J.Set(self, N.ang, ref S[2091], (J.Gn(self, N.ang, ref S[2090]) + (J.N(dt_535) * 0.5d)));
_ = (tx_550 = (Val)((J.Xn(J.Get(self, N.home, ref S[2092]), ref S[2093]) + (Lib.Cos(J.Gn(self, N.ang, ref S[2094])) * 5d))));
_ = (tz_551 = (Val)((J.Zn(J.Get(self, N.home, ref S[2095]), ref S[2096]) + (Lib.Sin(J.Gn(self, N.ang, ref S[2097])) * 5d))));
}
double ex_552 = (J.N(tx_550) - J.Xn(p_537, ref S[2098]));
double ez_553 = (J.N(tz_551) - J.Zn(p_537, ref S[2099]));
double ed_554 = (J.T(out double t170, Lib.Hypot(ex_552, ez_553)) ? t170 : 1d);
double v_555 = (Lib.Min((ed_554 * 2d), 6d) * sp_545);
_ = J.Set(p_537, N.x, ref S[2101], (J.Xn(p_537, ref S[2100]) + (((ex_552 / ed_554) * v_555) * J.N(dt_535))));
_ = J.Set(p_537, N.z, ref S[2103], (J.Zn(p_537, ref S[2102]) + (((ez_553 / ed_554) * v_555) * J.N(dt_535))));
_ = J.Set(p_537, N.y, ref S[2108], (J.Yn(p_537, ref S[2104]) + ((((floor_541 + J.Gn(self, N.hover, ref S[2105])) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2106])) * 2d)) * 0.4d)) - J.Yn(p_537, ref S[2107])) * Lib.Min(1d, (J.N(dt_535) * 3d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2111]), N.rotation, ref S[2112]), N.y, ref S[2113], Lib.Atan2((seen_549 ? dx_542 : ex_552), (seen_549 ? dz_543 : ez_553)));
if (((seen_549 && (d_544 < 10d)) && (J.Gn(self, N.mt, ref S[2115]) <= 0d))) { _ = J.Set(self, N.mode, ref S[2116], "aim");
_ = J.Set(self, N.mt, ref S[2117], 0.65d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2118]), (Val)("aim"))) { _ = J.Set(p_537, N.y, ref S[2120], (J.Yn(p_537, ref S[2119]) + (1.4d * J.N(dt_535))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2123]), N.rotation, ref S[2124]), N.y, ref S[2125], Lib.Atan2(dx_542, dz_543));
_ = J.Set(self, N.hitT, ref S[2126], 0.05d);
if ((J.Gn(self, N.mt, ref S[2128]) <= 0d)) { _ = J.M(J.M(J.M(J.Get(self, N.dive, ref S[2129]), N.set, ref S[2130], (J.Xn(J.Get(pl_538, N.pos, ref S[2131]), ref S[2132]) - J.Xn(p_537, ref S[2133])), ((J.Yn(J.Get(pl_538, N.pos, ref S[2134]), ref S[2135]) + 1d) - J.Yn(p_537, ref S[2136])), (J.Zn(J.Get(pl_538, N.pos, ref S[2137]), ref S[2138]) - J.Zn(p_537, ref S[2139]))), N.normalize, ref S[2140]), N.multiplyScalar, ref S[2141], (17d * sp_545));
_ = J.Set(self, N.mode, ref S[2142], "dive");
_ = J.Set(self, N.mt, ref S[2143], 1d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[2144]), (Val)("dive"))) { _ = J.M(p_537, N.addScaledVector, ref S[2145], J.Get(self, N.dive, ref S[2146]), dt_535);
if ((J.Yn(p_537, ref S[2148]) < (floor_541 + 0.6d))) { _ = J.Set(p_537, N.y, ref S[2149], (floor_541 + 0.6d));
_ = J.Set(self, N.mt, ref S[2150], 0d);
}
if (((!J.T(J.Get(G_536, N.peace, ref S[2151])) && (Lib.Hypot(dx_542, dz_543) < 1.4d)) && (Math.Abs(((J.Yn(J.Get(pl_538, N.pos, ref S[2155]), ref S[2156]) + 1d) - J.Yn(p_537, ref S[2157]))) < 1.6d))) { _ = J.M(pl_538, N.hurt, ref S[2158], p_537, G_536);
_ = J.Set(self, N.mt, ref S[2159], 0d);
}
if (((J.Gn(self, N.mt, ref S[2161]) <= 0d) || J.T(lit_546))) { _ = J.Set(self, N.mode, ref S[2162], "rise");
_ = J.Set(self, N.mt, ref S[2163], 2.2d);
}
}



_ = J.M(self, N.pose, ref S[2164], dt_535);
return default(Val);
}
public static Val Gloomwing_81_pose(Val self) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[2165]), N.position, ref S[2166]), N.copy, ref S[2167], J.Get(self, N.pos, ref S[2168]));
_ = J.Set(J.Tmp(out Val t173, J.Get(J.Get(self, N.obj, ref S[2169]), N.position, ref S[2170])), N.y, ref S[2172], (J.Yn(t173, ref S[2171]) - 0.75d));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[2173]), N.material, ref S[2174]), N.emissive, ref S[2175]), N.setHex, ref S[2176], ((J.Gn(self, N.hitT, ref S[2178]) > 0d) ? 16777215d : 1576750d));
return default(Val);
}
public static Val Gloomwing_81_landed(Val self) { _ = J.Set(self, N.stun, ref S[2180], Lib.Max(J.Gn(self, N.stun, ref S[2179]), 3d));
_ = M_audio.sfx_20((Val)("land"), default(Val));
return default(Val);
}
public static Val Gloomwing_81_damage(Val self, Val n_556, Val from_557, Val G_558, Val knock_559, Val heavy_560) { Val r_561 = Gloomling_69_damage(self, n_556, from_557, G_558, knock_559, heavy_560);
if (!J.T(J.Get(self, N.dead, ref S[2181]))) { _ = J.Set(self, N.stun, ref S[2183], Lib.Max(J.Gn(self, N.stun, ref S[2182]), 1.2d));
}
return r_561;
}
public static Val Heart_88_ctor(Val self, Val pos_643, Val scene_644, Val p85_2) { Val scale_645 = J.Def(p85_2) ? p85_2 : (Val)(1d);
Val rk_651 = default(Val);
_ = J.Set(self, N.pos, ref S[2255], J.M(pos_643, N.clone, ref S[2254]));
_ = J.Set(self, N.ready, ref S[2256], false);
_ = J.Set(self, N.awake, ref S[2257], false);
_ = J.Set(self, N.t, ref S[2258], 0d);
_ = J.Set(self, N.wave, ref S[2259], 0d);
Val g_646 = (Val)new Three.Group();
_ = J.M(J.Get(g_646, N.position, ref S[2260]), N.copy, ref S[2261], pos_643);
_ = J.M(J.Get(g_646, N.scale, ref S[2262]), N.setScalar, ref S[2263], scale_645);
Val stone_647 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 10130598d)));
Val dais_648 = (Val)new Three.Mesh(J.C(daisGeo_84), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L25, 11577786d, true))));
_ = J.Set(dais_648, N.receiveShadow, ref S[2264], true);
_ = J.M(g_646, N.add, ref S[2265], dais_648);
Val rm_649 = (Val)new Three.MeshBasicMaterial(J.O(L10, 3816533d));
Val ring_650 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(3.4d, 0.075d, 8d, 72d), rm_649);
_ = J.Set(J.Get(ring_650, N.rotation, ref S[2267]), N.x, ref S[2268], (Math.PI / 2d));
_ = J.Set(J.Get(ring_650, N.position, ref S[2270]), N.y, ref S[2271], 0.47d);
_ = J.M(g_646, N.add, ref S[2272], ring_650);
_ = J.Set(self, N.ring, ref S[2273], ring_650);
{ double i_652 = 0d;
for (; (i_652 < 3d); i_652++) { { double a_653 = (((i_652 / 3d) * 6.283d) + 0.5d);
Val m_654 = (Val)new Three.Mesh((Val)new Three.CapsuleGeometry(0.05d, 2d, 4d, 8d), rm_649);
_ = J.M(J.Get(m_654, N.rotation, ref S[2274]), N.set, ref S[2275], 0d, (-a_653), (Math.PI / 2d), "YXZ");
_ = J.M(J.Get(m_654, N.position, ref S[2276]), N.set, ref S[2277], (Lib.Cos(a_653) * 2.3d), 0.46d, (Lib.Sin(a_653) * 2.3d));
_ = J.M(g_646, N.add, ref S[2278], m_654);
} } }
_ = J.Set(self, N.mat, ref S[2279], M_shaders.shiny_9(J.O(L26, 3882844d, 1053215d, 0.18d, 0.15d)));
rk_651 = J.Set(self, N.rimK, ref S[2280], J.O(L27, 0d));
_ = J.Set(J.Get(self, N.mat, ref S[2289]), N.onBeforeCompile, ref S[2290], J.F1((_86, sh_655) => { _ = J.Set(J.Get(sh_655, N.uniforms, ref S[2283]), N.rimK, ref S[2284], rk_651);
_ = J.Set(sh_655, N.fragmentShader, ref S[2288], J.M(J.M(J.Get(sh_655, N.fragmentShader, ref S[2285]), N.replace, ref S[2286], "#include <common>", "#include <common>\nuniform float rimK;"), N.replace, ref S[2287], "#include <opaque_fragment>", "float gf = clamp(dot(normal, normalize(vViewPosition)), 0.0, 1.0); outgoingLight += mix(vec3(0.30, 0.34, 0.62), vec3(1.0, 0.62, 0.28), rimK) * (pow(1.0 - gf, 2.0) * 0.55 + 0.10 * smoothstep(0.75, 1.0, gf));\n#include <opaque_fragment>"));
return default(Val);
}));
_ = J.Set(J.Get(self, N.mat, ref S[2292]), N.customProgramCacheKey, ref S[2293], J.F0((_87) => (Val)("heartgem")));
_ = J.Set(self, N.crystal, ref S[2295], (Val)new Three.Mesh(J.C(gemGeo_85), J.Get(self, N.mat, ref S[2294])));
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2298]), N.position, ref S[2299]), N.y, ref S[2300], 5d);
_ = J.Set(J.Get(self, N.crystal, ref S[2302]), N.castShadow, ref S[2303], true);
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2306]), N.userData, ref S[2307]), N.crisp, ref S[2308], true);
_ = J.M(g_646, N.add, ref S[2309], J.Get(self, N.crystal, ref S[2310]));
_ = J.Set(self, N.shards, ref S[2311], J.A());
{ double i_656 = 0d;
for (; (i_656 < 5d); i_656++) { { Val s_657 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.35d, 0d), J.Get(self, N.mat, ref S[2312]));
_ = J.M(g_646, N.add, ref S[2313], s_657);
_ = J.M(J.Get(self, N.shards, ref S[2314]), N.push, ref S[2315], s_657);
} } }
_ = J.Set(self, N.glow, ref S[2316], M_fx.glowSprite_24((Val)(16765562d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[2319]), N.position, ref S[2320]), N.y, ref S[2321], 5d);
_ = J.M(g_646, N.add, ref S[2322], J.Get(self, N.glow, ref S[2323]));
_ = J.Set(self, N.runes, ref S[2324], J.A());
{ double i_658 = 0d;
for (; (i_658 < 3d); i_658++) { { double a_659 = (((i_658 / 3d) * 6.283d) + 0.5d);
Val st_660 = (Val)new Three.Mesh(J.C(steleGeo_86), stone_647);
_ = J.M(J.Get(st_660, N.position, ref S[2325]), N.set, ref S[2326], (Lib.Cos(a_659) * 4.3d), 0.35d, (Lib.Sin(a_659) * 4.3d));
_ = J.Set(J.Get(st_660, N.rotation, ref S[2328]), N.y, ref S[2329], (-a_659));
_ = J.Set(st_660, N.castShadow, ref S[2331], J.Set(st_660, N.receiveShadow, ref S[2330], true));
_ = J.M(g_646, N.add, ref S[2332], st_660);
Val m_661 = (Val)new Three.Mesh(J.C(glyphGeo_87, i_658), (Val)new Three.MeshBasicMaterial(J.O(L10, 2895428d)));
_ = J.M(J.Get(m_661, N.position, ref S[2333]), N.copy, ref S[2334], J.Get(st_660, N.position, ref S[2335]));
_ = J.Set(J.Get(m_661, N.rotation, ref S[2337]), N.y, ref S[2338], (-a_659));
_ = J.M(g_646, N.add, ref S[2339], m_661);
_ = J.M(J.Get(self, N.runes, ref S[2340]), N.push, ref S[2341], m_661);
} } }
_ = J.M(scene_644, N.add, ref S[2342], g_646);
_ = J.Set(self, N.obj, ref S[2343], g_646);
_ = J.M(M_world.colliders_155, N.push, ref S[2344], J.O(L11, J.X(pos_643, ref S[2345]), J.Z(pos_643, ref S[2346]), (1.2d * J.N(scale_645)), (J.Yn(pos_643, ref S[2347]) + (1.2d * J.N(scale_645)))));
return default(Val);
}
public static Val Heart_88_setProgress(Val self, Val n_662) { _ = J.M(J.Get(self, N.runes, ref S[2348]), N.forEach, ref S[2349], J.F2((_89, r_663, i_664) => J.M(J.Get(J.Get(r_663, N.material, ref S[2350]), N.color, ref S[2351]), N.set, ref S[2352], (J.Lt(i_664, n_662) ? 16761962d : 2895428d))));
if (((J.N(n_662) >= 3d) && !J.T(J.Get(self, N.ready, ref S[2353])))) { _ = J.Set(self, N.ready, ref S[2354], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.ring, ref S[2355]), N.material, ref S[2356]), N.color, ref S[2357]), N.set, ref S[2358], 16765562d);
}
return default(Val);
}
public static Val Heart_88_update(Val self, Val dt_665, Val G_666) { double lvl_667 = default(double);
_ = J.Set(self, N.t, ref S[2360], J.Add(J.Get(self, N.t, ref S[2359]), dt_665));
lvl_667 = (J.T(J.Get(self, N.awake, ref S[2361])) ? 1d : (J.T(J.Get(self, N.ready, ref S[2362])) ? (0.45d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2363])) * 3d)) * 0.15d)) : 0.03d));
_ = J.Set(J.Tmp(out Val t190, J.Get(J.Get(self, N.crystal, ref S[2364]), N.rotation, ref S[2365])), N.y, ref S[2369], (J.Yn(t190, ref S[2366]) + (J.N(dt_665) * (J.T(J.Get(self, N.awake, ref S[2367])) ? 0.9d : (J.T(J.Get(self, N.ready, ref S[2368])) ? 0.5d : 0.12d)))));
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2373]), N.position, ref S[2374]), N.y, ref S[2375], (5d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2372])) * 1.3d)) * 0.3d)));
_ = J.Set(J.Get(self, N.rimK, ref S[2377]), N.value, ref S[2378], Lib.Min(1d, (lvl_667 * 1.6d)));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2379]), N.emissive, ref S[2380]), N.setRGB, ref S[2381], ((1d * lvl_667) * 1.6d), ((0.62d * lvl_667) * 1.6d), ((0.3d * lvl_667) * 1.6d));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2382]), N.color, ref S[2383]), N.setHex, ref S[2384], (J.T(J.Get(self, N.awake, ref S[2385])) ? 16767392d : (J.T(J.Get(self, N.ready, ref S[2386])) ? 9075340d : 3882844d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[2387]), N.scale, ref S[2388]), N.setScalar, ref S[2389], ((lvl_667 > 0.1d) ? ((7d + (lvl_667 * 12d)) + Lib.Sin((J.N(J.Get(self, N.t, ref S[2390])) * 2d))) : 0.01d));
_ = J.M(J.Get(self, N.shards, ref S[2391]), N.forEach, ref S[2392], J.F2((_91, s_668, i_669) => { double a_670 = ((J.N(J.Get(self, N.t, ref S[2393])) * (0.5d + lvl_667)) + (J.N(i_669) * 1.256d));
_ = J.M(J.Get(s_668, N.position, ref S[2394]), N.set, ref S[2395], (Lib.Cos(a_670) * 2.6d), (5d + (Lib.Sin(J.N(J.Add((Val)((a_670 * 1.7d)), i_669))) * 1.2d)), (Lib.Sin(a_670) * 2.6d));
_ = J.M(J.Get(s_668, N.rotation, ref S[2396]), N.set, ref S[2397], a_670, (a_670 * 1.3d), 0d);
return default(Val);
}));
if (((J.T(J.Get(self, N.ready, ref S[2398])) || J.T(J.Get(self, N.awake, ref S[2399]))) && (Lib.Random() < (J.N(dt_665) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[2400], (J.Xn(J.Get(self, N.pos, ref S[2401]), ref S[2402]) + ((Lib.Random() - 0.5d) * 6d)), (J.Yn(J.Get(self, N.pos, ref S[2403]), ref S[2404]) + 0.5d), (J.Zn(J.Get(self, N.pos, ref S[2405]), ref S[2406]) + ((Lib.Random() - 0.5d) * 6d))), J.O(L6, 0d, (1.5d + (Lib.Random() * 2d)), 0d), J.O(L13, 16765562d, 1.6d, 0.3d, 0.2d));
}
return default(Val);
}
public static Val Keeper_89_ctor(Val self, Val who_671, Val pos_672, Val scene_673) { Val L_674 = M_cast.looks_33(who_671);
Val p_675 = J.Set(self, N.person, ref S[2407], J.New((Val)M_cast.Person_23, L_674));
_ = J.Set(self, N.pos, ref S[2409], J.M(pos_672, N.clone, ref S[2408]));
_ = J.Set(self, N.model, ref S[2411], J.Get(p_675, N.scene, ref S[2410]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[2412]), N.scale, ref S[2413]), N.setScalar, ref S[2414], (J.T(out double t193, J.Gn(L_674, N.scale, ref S[2415])) ? t193 : 0.84d));
_ = J.M(J.Get(J.Get(self, N.model, ref S[2416]), N.position, ref S[2417]), N.copy, ref S[2418], pos_672);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[2421]), N.rotation, ref S[2422]), N.y, ref S[2423], 0.6d);
_ = J.Set(self, N.mixer, ref S[2425], (Val)new Three.AnimationMixer(J.Get(self, N.model, ref S[2424])));
Val act_676(string n_677) { Val c_678 = J.M(M_cast.animations_24(), N.find, ref S[2426], J.F1((_94, a_679) => (Val)(J.Eq(J.Get(a_679, N.name, ref S[2427]), (Val)(n_677)))));
return (J.T(out Val t195, c_678) ? J.M(J.Get(self, N.mixer, ref S[2428]), N.clipAction, ref S[2429], c_678) : t195);
}
_ = J.Set(self, N.idle, ref S[2430], act_676("Idle"));
_ = J.Set(self, N.cheer, ref S[2431], act_676("Cheer"));
if (J.NN(out Val t196, J.Get(self, N.idle, ref S[2432]))) { _ = J.M(t196, N.play, ref S[2433]); }
_ = J.M(J.Get(self, N.mixer, ref S[2434]), N.setTime, ref S[2435], (Lib.Random() * 2d));
_ = J.Set(self, N.cheerT, ref S[2436], 0d);
_ = J.Set(self, N.met, ref S[2437], false);
if (J.T(J.Get(L_674, N.staff, ref S[2438]))) { _ = J.Set(self, N.staff, ref S[2440], M_hero.makeStaff_19(J.Get(L_674, N.staff, ref S[2439])));
_ = J.M(J.Get(J.Get(p_675, N.b, ref S[2441]), N.handslotr, ref S[2442]), N.add, ref S[2443], J.Get(self, N.staff, ref S[2444]));
_ = J.Set(self, N.flame, ref S[2445], J.New((Val)M_hero.Flame_20, 16760928d));
_ = J.M(scene_673, N.add, ref S[2446], J.Get(J.Get(self, N.flame, ref S[2447]), N.g, ref S[2448]));
_ = J.Set(J.Get(J.Get(J.Get(self, N.flame, ref S[2452]), N.g, ref S[2453]), N.userData, ref S[2454]), N.global, ref S[2455], false);
_ = J.M(J.Get(J.Get(J.Get(self, N.flame, ref S[2456]), N.g, ref S[2457]), N.position, ref S[2458]), N.copy, ref S[2459], pos_672);
}
_ = J.M(scene_673, N.add, ref S[2460], J.Get(self, N.model, ref S[2461]));
_ = J.M(M_world.colliders_155, N.push, ref S[2462], J.O(L11, J.X(pos_672, ref S[2463]), J.Z(pos_672, ref S[2464]), 0.6d, (J.Yn(pos_672, ref S[2465]) + 2d)));
return default(Val);
}
public static Val Keeper_89_greet(Val self) { if ((!J.T(J.Get(self, N.cheer, ref S[2466])) || (J.Gn(self, N.cheerT, ref S[2468]) > 0d))) { return default(Val);
}
_ = J.Set(self, N.cheerT, ref S[2472], Lib.Min(1.6d, J.Gn(J.M(J.Get(self, N.cheer, ref S[2469]), N.getClip, ref S[2470]), N.duration, ref S[2471])));
_ = J.M(J.M(J.Get(self, N.cheer, ref S[2473]), N.reset, ref S[2474]), N.setLoop, ref S[2475], Three.LoopOnce, 1d);
_ = J.Set(J.Get(self, N.cheer, ref S[2477]), N.clampWhenFinished, ref S[2478], true);
_ = J.M(J.M(J.Get(self, N.cheer, ref S[2479]), N.crossFadeFrom, ref S[2480], J.Get(self, N.idle, ref S[2481]), 0.2d, false), N.play, ref S[2482]);
return default(Val);
}
public static Val Keeper_89_update(Val self, Val dt_680, Val G_681) { double dx_682 = (J.Xn(J.Get(J.Get(G_681, N.player, ref S[2483]), N.pos, ref S[2484]), ref S[2485]) - J.Xn(J.Get(self, N.pos, ref S[2486]), ref S[2487]));
double dz_683 = (J.Zn(J.Get(J.Get(G_681, N.player, ref S[2488]), N.pos, ref S[2489]), ref S[2490]) - J.Zn(J.Get(self, N.pos, ref S[2491]), ref S[2492]));
double d_684 = Lib.Hypot(dx_682, dz_683, (J.Yn(J.Get(J.Get(G_681, N.player, ref S[2493]), N.pos, ref S[2494]), ref S[2495]) - J.Yn(J.Get(self, N.pos, ref S[2496]), ref S[2497])));
if ((d_684 > 70d)) { _ = J.Set(self, N.met, ref S[2498], false);
return default(Val);
}
_ = J.M(J.Get(self, N.mixer, ref S[2499]), N.update, ref S[2500], dt_680);
if ((d_684 < 9d)) { double dd_686 = (Lib.Atan2(dx_682, dz_683) - J.Yn(J.Get(J.Get(self, N.model, ref S[2501]), N.rotation, ref S[2502]), ref S[2503]));
_ = (dd_686 = Lib.Atan2(Lib.Sin(dd_686), Lib.Cos(dd_686)));
_ = J.Set(J.Tmp(out Val t199, J.Get(J.Get(self, N.model, ref S[2504]), N.rotation, ref S[2505])), N.y, ref S[2507], (J.Yn(t199, ref S[2506]) + (dd_686 * Lib.Min(1d, (J.N(dt_680) * 4d)))));
}
if (((d_684 < 6d) && !J.T(J.Get(self, N.met, ref S[2508])))) { _ = J.Set(self, N.met, ref S[2509], true);
_ = J.M(self, N.greet, ref S[2510]);
}
if (((J.Gn(self, N.cheerT, ref S[2512]) > 0d) && (J.Set(self, N.cheerT, ref S[2516], (J.Gn(self, N.cheerT, ref S[2515]) - J.N(dt_680))) <= 0d))) { _ = J.M(J.M(J.Get(self, N.idle, ref S[2517]), N.reset, ref S[2518]), N.play, ref S[2519]);
_ = J.M(J.Get(self, N.idle, ref S[2520]), N.crossFadeFrom, ref S[2521], J.Get(self, N.cheer, ref S[2522]), 0.3d, false);
}
Val p_685 = J.Get(self, N.person, ref S[2523]);
_ = J.Set(p_685, N.joy, ref S[2526], (J.Gn(p_685, N.joy, ref S[2524]) + ((((d_684 < 5d) ? 0.6d : 0d) - J.Gn(p_685, N.joy, ref S[2525])) * Lib.Min(1d, (J.N(dt_680) * 3d)))));
_ = J.M(p_685, N.update, ref S[2527], dt_680);
if (J.T(J.Get(self, N.staff, ref S[2528]))) { Val S_687 = J.Get(self, N.staff, ref S[2529]);
Val sl_688 = J.Get(S_687, N.parent, ref S[2530]);
double k_689 = ((J.Gn(self, N.cheerT, ref S[2532]) > 0d) ? 0d : 1d);
_ = J.Set(self, N.sw, ref S[2535], J.Add((J.NN(out Val t200, J.Get(self, N.sw, ref S[2533])) ? t200 : (Val)(1d)), (Val)(((k_689 - J.N((J.NN(out Val t201, J.Get(self, N.sw, ref S[2534])) ? t201 : (Val)(1d)))) * Lib.Min(1d, (J.N(dt_680) * 8d))))));
_ = J.M(J.Get(self, N.model, ref S[2536]), N.updateWorldMatrix, ref S[2537], true, true);
_ = J.M(J.M(sl_688, N.getWorldQuaternion, ref S[2538], kq1_90), N.invert, ref S[2539]);
_ = J.M(J.Get(self, N.model, ref S[2540]), N.getWorldQuaternion, ref S[2541], kq2_91);
_ = J.M(J.M(kq1_90, N.multiply, ref S[2542], kq2_91), N.multiply, ref S[2543], J.M(kq2_91, N.setFromEuler, ref S[2544], J.M(ke_93, N.set, ref S[2545], 0.05d, 0.2d, 0.1d, "YXZ")));
_ = J.M(J.Get(S_687, N.quaternion, ref S[2546]), N.slerpQuaternions, ref S[2547], kq3_92, kq1_90, J.Get(self, N.sw, ref S[2548]));
double h_690 = J.Yn(J.M(J.Get(self, N.model, ref S[2549]), N.worldToLocal, ref S[2550], J.M(sl_688, N.getWorldPosition, ref S[2551], kv_94)), ref S[2552]);
_ = J.M(J.M(J.Get(S_687, N.position, ref S[2553]), N.set, ref S[2554], 0d, (J.N(J.Get(self, N.sw, ref S[2555])) * (0.87d - h_690)), 0d), N.applyQuaternion, ref S[2556], J.Get(S_687, N.quaternion, ref S[2557]));
_ = J.M(S_687, N.updateMatrixWorld, ref S[2558], true);
_ = J.M(S_687, N.localToWorld, ref S[2559], J.M(J.Get(J.Get(J.Get(self, N.flame, ref S[2560]), N.g, ref S[2561]), N.position, ref S[2562]), N.copy, ref S[2563], J.Get(J.Get(S_687, N.userData, ref S[2564]), N.top, ref S[2565])));
_ = J.M(J.Get(self, N.flame, ref S[2566]), N.update, ref S[2567], J.Get(G_681, N.time, ref S[2568]), 1.2d);
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[2573]), N.g, ref S[2574]), N.visible, ref S[2575], J.Get(J.Get(self, N.model, ref S[2571]), N.visible, ref S[2572]));
}
return default(Val);
}
public static Val beacon_35(double color_96) { Val m_97 = (Val)new Three.Mesh(beaconGeo_34, (Val)new Three.MeshBasicMaterial(J.O(L28, color_96, true, 0.1d, Three.AdditiveBlending, false, Three.DoubleSide, false)));
_ = J.Set(m_97, N.renderOrder, ref S[2576], 18d);
return m_97;
}
public static Val wispShape_37(Val kind_98) { if (J.T(J.GetK(wispGeo_36, kind_98))) { return J.GetK(wispGeo_36, kind_98);
}
Val lathe_99(Val pts_103, double n_104) => (Val)new Three.LatheGeometry(J.M(J.M((Val)new Three.SplineCurve(J.M(pts_103, N.map, ref S[2577], J.F1((_100, p100_0) => { Val x_105 = J.At(p100_0, 0d);
Val y_106 = J.At(p100_0, 1d);
return (Val)new Three.Vector2(x_105, y_106); }))), N.getPoints, ref S[2578], 26d), N.map, ref S[2579], J.F1((_101, v_107) => (Val)new Three.Vector2(Lib.Max(0.0005d, J.Xn(v_107, ref S[2580])), J.Y(v_107, ref S[2581])))), n_104);
Val bend_100(Val g_108, Val f_109) { Val p_110 = J.Get(J.Get(g_108, N.attributes, ref S[2582]), N.position, ref S[2583]);
{ double i_111 = 0d;
for (; (i_111 < J.N(J.Get(p_110, N.count, ref S[2585]))); i_111++) { { Val t203 = J.C(f_109, J.M(p_110, N.getX, ref S[2586], i_111), J.M(p_110, N.getY, ref S[2587], i_111), J.M(p_110, N.getZ, ref S[2588], i_111));
Val x_112 = J.At(t203, 0d);
Val y_113 = J.At(t203, 1d);
Val z_114 = J.At(t203, 2d);
_ = J.M(p_110, N.setXYZ, ref S[2589], i_111, x_112, y_113, z_114);
} } }
_ = J.M(g_108, N.computeVertexNormals, ref S[2590]);
return g_108;
}
Val body_101 = default(Val);
Val extra_102 = Val.Null;
if (J.Eq(kind_98, (Val)("ember"))) { _ = (body_101 = bend_100(lathe_99(J.A(J.A(0d, (-0.44d)), J.A(0.24d, (-0.4d)), J.A(0.4d, (-0.2d)), J.A(0.41d, 0.02d), J.A(0.3d, 0.26d), J.A(0.15d, 0.48d), J.A(0.05d, 0.66d), J.A(0d, 0.76d)), 28d), J.F3((_103, x_115, y_116, z_117) => { double a_118 = Lib.Atan2(J.N(z_117), J.N(x_115));
double t_119 = Lib.Max(0d, (J.N(y_116) - 0.05d));
double k_120 = (1d + ((0.12d * Lib.Cos((a_118 * 5d))) * Lib.Min(1d, (t_119 * 3d))));
return J.A(((J.N(x_115) * k_120) + ((t_119 * t_119) * 0.42d)), y_116, ((J.N(z_117) * k_120) - ((t_119 * t_119) * 0.12d)));
})));
} else if (J.Eq(kind_98, (Val)("gale"))) { _ = (body_101 = bend_100(lathe_99(J.A(J.A(0d, (-0.36d)), J.A(0.25d, (-0.33d)), J.A(0.4d, (-0.14d)), J.A(0.4d, 0.08d), J.A(0.27d, 0.28d), J.A(0.1d, 0.36d), J.A(0d, 0.37d)), 28d), J.F3((_104, x_122, y_123, z_124) => { double a_125 = Lib.Atan2(J.N(z_124), J.N(x_122));
double k_126 = (1d + (0.05d * Lib.Sin(((a_125 * 1d) + (J.N(y_123) * 16d)))));
return J.A((J.N(x_122) * k_126), y_123, (J.N(z_124) * k_126));
})));
Val pts_121 = J.A();
{ double i_127 = 0d;
for (; (i_127 <= 26d); i_127++) { { double t_128 = (i_127 / 26d);
double a_129 = (t_128 * 7.4d);
double r_130 = (0.34d * (1d - (t_128 * 0.78d)));
_ = J.M(pts_121, N.push, ref S[2591], (Val)new Three.Vector3((((Lib.Cos(a_129) * r_130) + 0.02d) - (0.24d * (1d - t_128))), ((0.36d + ((Lib.Sin(a_129) * r_130) * 0.75d)) + 0.1d), (-0.05d)));
} } }
_ = (extra_102 = (Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(pts_121), 48d, 0.055d, 8d));
} else if (J.Eq(kind_98, (Val)("terra"))) { _ = (body_101 = bend_100((Val)new Three.SphereGeometry(0.42d, 32d, 22d), J.F3((_105, x_133, y_134, z_135) => { double n_136 = (((Lib.Sin(((J.N(x_133) * 7d) + 1d)) * Lib.Sin((J.N(y_134) * 6d))) * Lib.Sin(((J.N(z_135) * 7d) + 2d))) * 0.05d);
double k_137 = (0.95d + n_136);
return J.A(((J.N(x_133) * k_137) * 1.06d), Lib.Max((-0.33d), ((J.N(y_134) * 0.92d) * k_137)), (J.N(z_135) * k_137));
})));
Val leaf_131(double rz_138, double l_139) { Val g_140 = (Val)new Three.SphereGeometry(1d, 12d, 8d);
_ = J.M(g_140, N.scale, ref S[2592], (0.1d * l_139), (0.25d * l_139), 0.03d);
_ = J.M(g_140, N.translate, ref S[2593], 0d, (0.25d * l_139), 0d);
_ = J.M(g_140, N.rotateZ, ref S[2594], rz_138);
_ = J.M(g_140, N.translate, ref S[2595], 0d, 0.46d, 0d);
return g_140;
}
Val st_132 = J.M((Val)new Three.CylinderGeometry(0.02d, 0.03d, 0.2d, 6d), N.translate, ref S[2596], 0d, 0.42d, 0d);
_ = (extra_102 = J.A(leaf_131(0.75d, 1d), leaf_131((-0.65d), 0.85d), st_132));
} else { _ = (body_101 = bend_100(lathe_99(J.A(J.A(0d, (-0.42d)), J.A(0.26d, (-0.38d)), J.A(0.42d, (-0.18d)), J.A(0.4d, 0.06d), J.A(0.24d, 0.32d), J.A(0.1d, 0.52d), J.A(0.02d, 0.68d), J.A(0d, 0.72d)), 28d), J.F3((_107, x_141, y_142, z_143) => { double t_144 = Lib.Max(0d, (J.N(y_142) - 0.2d));
return J.A((J.N(x_141) - ((t_144 * t_144) * 0.5d)), y_142, z_143);
})));
}


return J.SetK(wispGeo_36, kind_98, J.O(L29, body_101, (J.T(out Val t204, extra_102) ? (J.T(Lib.Array_isArray(extra_102)) ? extra_102 : J.A(extra_102)) : t204)));
}
public static Val wispMat_38(Val hex_145, Val p108_1) { Val o_146 = J.Def(p108_1) ? p108_1 : (Val)J.O0();
Val m_147 = (Val)new Three.ShaderMaterial(J.O(L30, true, Three.FrontSide, J.O(L31, J.O(L27, (Val)new Three.Color(hex_145)), J.O(L27, (Val)new Three.Color((J.NN(out Val t205, J.Get(o_146, N.dark, ref S[2597])) ? t205 : hex_145))), J.O(L27, (Val)new Three.Color((J.NN(out Val t206, J.Get(o_146, N.hot, ref S[2598])) ? t206 : (Val)(16777215d)))), J.O(L27, (J.NN(out Val t207, J.Get(o_146, N.k, ref S[2599])) ? t207 : (Val)(0.6d))), J.O(L27, 1d), J.O(L27, 0d), J.O(L27, 0d), J.O(L27, (J.NN(out Val t208, J.Get(o_146, N.wob, ref S[2600])) ? t208 : (Val)(0d)))), "uniform float t, wob; varying vec3 vN, vV; varying float vY; void main() { vec3 p = position; float h = max(0.0, p.y); p.x += sin(t * 7.0 + p.y * 7.0) * wob * h; p.z += cos(t * 5.6 + p.y * 6.0) * wob * h * 0.7; vY = position.y; vN = normalize(normalMatrix * normal); vec4 mv = modelViewMatrix * vec4(p, 1.0); vV = normalize(-mv.xyz); gl_Position = projectionMatrix * mv; }", J.M((Val)("uniform vec3 c, d, hot; uniform float k, op, flash; varying vec3 vN, vV; varying float vY; void main() { vec3 n = normalize(vN); float up = n.y * 0.5 + 0.5, f = max(0.0, dot(n, vV)); vec3 col = mix(d, c, smoothstep(0.05, 0.85, up * 0.7 + f * 0.35)); col = mix(col, hot, k * smoothstep(0.35, 1.0, f) * smoothstep(0.35, -0.3, vY)); col += hot * pow(1.0 - f, 2.5) * 0.35; col += vec3(0.85) * pow(max(0.0, dot(n, normalize(vec3(-0.35, 0.75, 0.55)))), 26.0) * 0.45; col = mix(col, vec3(1.0), flash * 0.45); gl_FragColor = vec4(col, op); #include <tonemapping_fragment>\n#include <colorspace_fragment>\n }"), N.replace, ref S[2601], " #include <tone", "\n#include <tone")));
return m_147;
}
public static Val eyeM_42() => (Val)new Three.MeshBasicMaterial(J.O(L32, 2760752d, true, false));
public static Val glintM_43() => (Val)new Three.MeshBasicMaterial(J.O(L32, 16777215d, true, false));
public static Val blushM_44(double c_148) => (Val)new Three.MeshBasicMaterial(J.O(L33, c_148, true, 0.5d, false, false));
public static Val sparkTexture_52() { Val c_267 = J.M(Lib.g_document, N.createElement, ref S[2602], "canvas");
_ = J.Set(c_267, N.width, ref S[2604], J.Set(c_267, N.height, ref S[2603], 64d));
Val x_268 = J.M(c_267, N.getContext, ref S[2605], "2d");
Val gr_269 = J.M(x_268, N.createRadialGradient, ref S[2606], 32d, 30d, 2d, 32d, 32d, 28d);
_ = J.M(gr_269, N.addColorStop, ref S[2607], 0d, "#fff");
_ = J.M(gr_269, N.addColorStop, ref S[2608], 0.5d, "#ffd0ea");
_ = J.M(gr_269, N.addColorStop, ref S[2609], 1d, "rgba(255,200,230,0)");
_ = J.Set(x_268, N.fillStyle, ref S[2610], gr_269);
_ = J.M(x_268, N.beginPath, ref S[2611]);
_ = J.M(x_268, N.arc, ref S[2612], 32d, 32d, 29d, 0d, 7d);
_ = J.M(x_268, N.fill, ref S[2613]);
_ = J.Set(x_268, N.fillStyle, ref S[2614], "#3a2a40");
{ Arr t209 = (kept87 ??= J.It(J.A(24d, 40d))); for (int it209 = 0; it209 < t209.n; it209++) { Val ex_271 = t209.a[it209];
{ _ = J.M(x_268, N.beginPath, ref S[2615]);
_ = J.M(x_268, N.arc, ref S[2616], ex_271, 31d, 3.4d, 0d, 7d);
_ = J.M(x_268, N.fill, ref S[2617]);
} } }
Val t_270 = (Val)new Three.CanvasTexture(c_267);
_ = J.Set(t_270, N.colorSpace, ref S[2618], Three.SRGBColorSpace);
return t_270;
}
public static Val gloomMat_58(Val p113_0) { Val o_327 = J.Def(p113_0) ? p113_0 : (Val)J.O0();
Val rim_329 = default(Val);
Val m_328 = (Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, 2366262d).Put(N.emissive, 1576750d).Spread(o_327));
rim_329 = (Val)new Three.Color((J.NN(out Val t210, J.Get(o_327, N.rim, ref S[2619])) ? J.N(t210) : 9399551d));
_ = J.Delete(m_328, "rim");
_ = J.Set(m_328, N.onBeforeCompile, ref S[2627], J.F1((_114, sh_330) => { _ = J.Set(J.Get(sh_330, N.uniforms, ref S[2621]), N.uRim, ref S[2622], J.O(L27, rim_329));
_ = J.Set(sh_330, N.fragmentShader, ref S[2626], J.M(J.M(J.Get(sh_330, N.fragmentShader, ref S[2623]), N.replace, ref S[2624], "#include <common>", "#include <common>\nuniform vec3 uRim;"), N.replace, ref S[2625], "#include <opaque_fragment>", "float rimF = 1.0 - clamp(dot(normalize(vNormal) * (gl_FrontFacing ? 1.0 : -1.0), normalize(vViewPosition)), 0.0, 1.0); outgoingLight += uRim * (pow(rimF, 2.6) * 0.75 + pow(rimF, 9.0) * 0.6);\n#include <opaque_fragment>"));
return default(Val);
}));
_ = J.Set(m_328, N.customProgramCacheKey, ref S[2628], J.F0((_115) => (Val)("gloom")));
return m_328;
}
public static Val sootGeo_59(double r_331, Val tufts_332, double flat_333) { Val g_334 = (Val)new Three.SphereGeometry(r_331, 40d, 28d);
Val p_335 = J.Get(J.Get(g_334, N.attributes, ref S[2629]), N.position, ref S[2630]);
Val v_336 = (Val)new Three.Vector3();
Val d_337 = (Val)new Three.Vector3();
Val o_338 = (Val)new Three.Vector3();
{ double i_340 = 0d;
for (; (i_340 < J.N(J.Get(p_335, N.count, ref S[2632]))); i_340++) { { _ = J.M(v_336, N.fromBufferAttribute, ref S[2633], p_335, i_340);
Val n_341 = J.M(J.M(o_338, N.copy, ref S[2634], v_336), N.divideScalar, ref S[2635], r_331);
double y0_342 = J.Yn(v_336, ref S[2636]);
if ((J.Yn(v_336, ref S[2638]) < 0d)) { _ = J.Set(v_336, N.y, ref S[2640], (J.Yn(v_336, ref S[2639]) * flat_333));
}
double bump_343 = (((Lib.Sin(((J.Xn(n_341, ref S[2641]) * 5d) + 1d)) * Lib.Sin(((J.Zn(n_341, ref S[2642]) * 5d) + 2d))) * 0.03d) * r_331);
_ = J.M(v_336, N.addScaledVector, ref S[2643], n_341, bump_343);
{ Arr t212 = J.It(tufts_332); for (int it212 = 0; it212 < t212.n; it212++) { Val a_344 = J.At(t212.a[it212], 0d);
Val out_345 = J.At(t212.a[it212], 1d);
Val len_346 = J.At(t212.a[it212], 2d);
Val w_347 = J.At(t212.a[it212], 3d);
{ _ = J.M(d_337, N.set, ref S[2644], (Lib.Cos(J.N(a_344)) * Lib.Sin(J.N(out_345))), Lib.Cos(J.N(out_345)), (Lib.Sin(J.N(a_344)) * Lib.Sin(J.N(out_345))));
double k_348 = Lib.Max(0d, (1d - (Math.Acos(Lib.Max((-1d), Lib.Min(1d, J.N(J.M(n_341, N.dot, ref S[2645], d_337))))) / J.N(w_347))));
double h_349 = ((((k_348 * k_348) * (3d - (2d * k_348))) * k_348) * J.N(len_346));
_ = J.M(v_336, N.addScaledVector, ref S[2646], d_337, h_349);
_ = J.Set(v_336, N.z, ref S[2648], (J.Zn(v_336, ref S[2647]) - (((h_349 * h_349) * 0.55d) / r_331)));
_ = J.Set(v_336, N.x, ref S[2650], (J.Xn(v_336, ref S[2649]) + ((((Lib.Sin(J.N(a_344)) * h_349) * h_349) * 0.25d) / r_331)));
} } }
_ = J.M(p_335, N.setXYZ, ref S[2651], i_340, J.X(v_336, ref S[2652]), J.Y(v_336, ref S[2653]), J.Z(v_336, ref S[2654]));
} } }
_ = J.M(g_334, N.computeVertexNormals, ref S[2655]);
Val n_339 = J.Get(J.Get(g_334, N.attributes, ref S[2656]), N.normal, ref S[2657]);
{ double y_350 = 0d;
for (; (y_350 <= 28d); y_350++) { { double a_351 = (y_350 * 41d);
double b_352 = (a_351 + 40d);
_ = J.M(J.M(J.M(v_336, N.fromBufferAttribute, ref S[2658], n_339, a_351), N.add, ref S[2659], J.M(d_337, N.fromBufferAttribute, ref S[2660], n_339, b_352)), N.normalize, ref S[2661]);
_ = J.M(n_339, N.setXYZ, ref S[2662], a_351, J.X(v_336, ref S[2663]), J.Y(v_336, ref S[2664]), J.Z(v_336, ref S[2665]));
_ = J.M(n_339, N.setXYZ, ref S[2666], b_352, J.X(v_336, ref S[2667]), J.Y(v_336, ref S[2668]), J.Z(v_336, ref S[2669]));
} } }
return g_334;
}
public static Val sulkEye_60(double r_353, Val s_354, double lid_355, double slant_356) { Val g_357 = (Val)new Three.SphereGeometry(r_353, 18d, 14d);
Val p_358 = J.Get(J.Get(g_357, N.attributes, ref S[2670]), N.position, ref S[2671]);
{ double i_359 = 0d;
for (; (i_359 < J.N(J.Get(p_358, N.count, ref S[2673]))); i_359++) { { double x_360 = J.N(J.M(p_358, N.getX, ref S[2674], i_359));
double top_361 = ((r_353 * lid_355) + ((x_360 * J.N(s_354)) * slant_356));
double y_362 = (J.N(J.M(p_358, N.getY, ref S[2675], i_359)) * 1.15d);
if ((y_362 > top_361)) { _ = (y_362 = top_361);
}
_ = J.M(p_358, N.setXYZ, ref S[2676], i_359, x_360, y_362, (J.N(J.M(p_358, N.getZ, ref S[2677], i_359)) * 0.45d));
} } }
_ = J.M(g_357, N.computeVertexNormals, ref S[2678]);
return g_357;
}
public static Val iceMat_68() => (J.NN(ice0_67) ? ice0_67 : (ice0_67 = M_shaders.shiny_9(J.O(L34, 13955583d, 4159664d, 0.6d, 0.15d, true, 0.6d, true))));
public static Val shellGeo_77() { if (J.T(shellG_76)) { return shellG_76;
}
Val g_482 = (Val)new Three.SphereGeometry(0.95d, 70d, 30d, 0d, (Math.PI * 2d), 0d, 1.72d);
Val p_483 = J.Get(J.Get(g_482, N.attributes, ref S[2679]), N.position, ref S[2680]);
Val c_484 = Lib.New_Float32Array((J.N(J.Get(p_483, N.count, ref S[2681])) * 3d));
Val v_485 = (Val)new Three.Vector3();
{ double i_486 = 0d;
for (; (i_486 < J.N(J.Get(p_483, N.count, ref S[2683]))); i_486++) { { _ = J.M(v_485, N.fromBufferAttribute, ref S[2684], p_483, i_486);
double th_487 = Math.Acos(Lib.Min(1d, (J.Yn(v_485, ref S[2685]) / 0.95d)));
double a_488 = Lib.Atan2(J.Zn(v_485, ref S[2686]), J.Xn(v_485, ref S[2687]));
double row_489 = (th_487 / 0.52d);
double k_490 = Math.Floor(row_489);
Val n_491 = J.At(J.A(1d, 6d, 10d, 12d), Lib.Min(3d, k_490));
double u_492 = (Math.Abs((((((((a_488 / 6.2832d) * J.N(n_491)) + (k_490 * 0.5d)) % 1d) + 1d) % 1d) - 0.5d)) * 2d);
double w_493 = (Math.Abs(((row_489 - k_490) - 0.5d)) * 2d);
double e_494 = (J.T(k_490) ? Lib.Max(Math.Pow(u_492, 6d), Math.Pow(w_493, 5d)) : (Math.Pow(w_493, 5d) * ((row_489 > 0.5d) ? 1d : 0d)));
double q_495 = (1d - (0.55d * e_494));
_ = J.M(v_485, N.multiplyScalar, ref S[2688], (1d + (0.05d * (1d - e_494))));
_ = J.M(p_483, N.setXYZ, ref S[2689], i_486, J.X(v_485, ref S[2690]), J.Y(v_485, ref S[2691]), J.Z(v_485, ref S[2692]));
_ = J.SetK(c_484, (i_486 * 3d), J.SetK(c_484, ((i_486 * 3d) + 1d), J.SetK(c_484, ((i_486 * 3d) + 2d), q_495)));
} } }
_ = J.M(g_482, N.setAttribute, ref S[2693], "color", (Val)new Three.BufferAttribute(c_484, 3d));
_ = J.M(g_482, N.computeVertexNormals, ref S[2694]);
return (shellG_76 = g_482);
}
public static Val ui_banner_82(Val G_562, Val a_563, Val b_564, Val c_565) => J.M(G_562, N.banner, ref S[2695], a_563, b_564, c_565);
public static Val once_83(Val f_566) { Val m_567 = default(Val);
m_567 = (Val)J.O0();
return J.F1((_122, p122_0) => { Val k_568 = J.Def(p122_0) ? p122_0 : (Val)(0d);
return (J.NN(out Val t213, J.GetK(m_567, k_568)) ? t213 : (Val)J.SetK(m_567, k_568, J.C(f_566, k_568))); });
}
public static Val populate_95(Val G_691, Val assets_692, Val rand_693) { Val s_694 = default(Val);
Val m_699 = default(Val);
s_694 = J.Get(G_691, N.scene, ref S[2696]);
Val M_695(Val lx_705, Val lz_706, double up_707) => M_world.P_148((Val)("main"), J.N(lx_705), J.N(lz_706), up_707);
_ = J.Set(G_691, N.wisps, ref S[2697], J.O(L0, J.New((Val)Wisp_46, "ember", M_world.P_148((Val)("home"), 5.5d, (-2.5d), 1.5d), s_694), J.New((Val)Wisp_46, "gale", M_world.P_148((Val)("main"), (-26d), (-8d), 1.8d), s_694), J.New((Val)Wisp_46, "terra", M_world.PW_149("gale", (-30d), 24d, 1.6d), s_694), J.New((Val)Wisp_46, "tide", M_world.P_148((Val)("mist"), (-24d), 6d, 1.6d), s_694)));
_ = J.Set(G_691, N.braziers, ref S[2698], J.A());
_ = J.Set(G_691, N.brambles, ref S[2699], J.A());
{ double i_708 = 0d;
for (; (i_708 < 11d); i_708++) { { double a_709 = ((i_708 / 11d) * 6.283d);
_ = J.M(J.Get(G_691, N.brambles, ref S[2700]), N.push, ref S[2701], J.New((Val)Bramble_57, M_world.PA_150("main", 22d, (-30d), (Lib.Cos(a_709) * 4.6d), (Lib.Sin(a_709) * 4.6d), 0d), s_694, rand_693));
} } }
_ = J.Set(G_691, N.heart, ref S[2702], J.New((Val)Heart_88, M_world.P_148((Val)("main"), 0d, 0d, 0d), s_694));
Val Q_696(Val lx_710, Val lz_711, double up_712) => M_world.P_148((Val)("mist"), J.N(lx_710), J.N(lz_711), up_712);
_ = J.Set(G_691, N.springs, ref S[2703], J.A());
_ = J.Set(G_691, N.seeds, ref S[2704], J.A(J.New((Val)SeedPod_56, M_world.PA_150("mist", 14.6d, (-24.6d), (-3.1d), 0.6d, 0d), 0.6d, s_694), J.New((Val)SeedPod_56, M_world.PA_150("mist", 14.6d, (-24.6d), 0d, 0d, 0d), 3.6d, s_694), J.New((Val)SeedPod_56, M_world.PA_150("mist", 14.6d, (-24.6d), 3d, (-0.6d), 0d), 6.4d, s_694), J.New((Val)SeedPod_56, M_world.P_148((Val)("mist"), (-9d), 9d, 0d), 5.5d, s_694)));
_ = J.Set(G_691, N.heart2, ref S[2705], J.New((Val)Heart_88, M_world.P_148((Val)("mist"), 0d, 0d, 0d), s_694, 0.6d));
Val T_697 = M_world.HUSH_TIERS_82;
Val toward_698(Val a_713, Val b_714, double d_715) { double dx_716 = (J.Gn(b_714, N.lx, ref S[2706]) - J.Gn(a_713, N.lx, ref S[2707]));
double dz_717 = (J.N(J.Get(b_714, N.lz, ref S[2708])) - J.N(J.Get(a_713, N.lz, ref S[2709])));
double l_718 = Lib.Hypot(dx_716, dz_717);
return J.A(((dx_716 / l_718) * d_715), ((dz_717 / l_718) * d_715));
}
{ Val t214 = toward_698(J.At(T_697, 0d), J.O(L35, ((-9d) * J.N(M_world.islandScale_151("hush"))), (1d * J.N(M_world.islandScale_151("hush")))), 8.3d);
Val ox_719 = J.At(t214, 0d);
Val oz_720 = J.At(t214, 1d);
_ = J.M(J.Get(G_691, N.seeds, ref S[2710]), N.push, ref S[2711], J.New((Val)SeedPod_56, M_world.PW_149("hush", J.N(J.Add(J.Get(J.At(T_697, 0d), N.lx, ref S[2712]), ox_719)), J.N(J.Add(J.Get(J.At(T_697, 0d), N.lz, ref S[2713]), oz_720)), 0d), 0.5d, s_694, 24d));
}
{ double k_721 = 0d;
for (; (k_721 < 4d); k_721++) { { Val t215 = toward_698(J.At(T_697, k_721), ((k_721 < 3d) ? J.At(T_697, (k_721 + 1d)) : J.O(L35, 0d, 0d)), ((k_721 < 3d) ? 5.4d : 5d));
Val ox_722 = J.At(t215, 0d);
Val oz_723 = J.At(t215, 1d);
_ = J.M(J.Get(G_691, N.seeds, ref S[2714]), N.push, ref S[2715], J.New((Val)SeedPod_56, M_world.P_148(J.Get(J.At(T_697, k_721), N.id, ref S[2716]), J.N(ox_722), J.N(oz_723), 0d), 0.5d, s_694, 24d));
} } }
{ Val stoneM_724 = default(Val);
Val capM_725 = default(Val);
stoneM_724 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L17, 7235712d, true)));
capM_725 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L17, 9076634d, true)));
_ = J.Set(G_691, N.arenaCover, ref S[2717], J.A());
Val col_726(Val q_727, double r_728, double h_729, double rot_730) { double gy_731 = J.Yn(q_727, ref S[2718]);
Val geo_732 = (Val)new Three.CylinderGeometry((r_728 * 0.85d), (r_728 * 1.1d), (h_729 + 1d), 8d, 4d);
_ = J.M(geo_732, N.translate, ref S[2719], 0d, (((h_729 + 1d) / 2d) - 1d), 0d);
{ Val pa_736 = J.Get(J.Get(geo_732, N.attributes, ref S[2720]), N.position, ref S[2721]);
{ double i_737 = 0d;
for (; (i_737 < J.N(J.Get(pa_736, N.count, ref S[2723]))); i_737++) { { double x_738 = J.N(J.M(pa_736, N.getX, ref S[2724], i_737));
double y_739 = J.N(J.M(pa_736, N.getY, ref S[2725], i_737));
double z_740 = J.N(J.M(pa_736, N.getZ, ref S[2726], i_737));
double k_741 = ((1d + (Lib.Sin((((x_738 * 7.1d) + (y_739 * 3.3d)) + (rot_730 * 5d))) * 0.06d)) + (Lib.Sin(((z_740 * 5.3d) - (y_739 * 4.1d))) * 0.05d));
_ = J.M(pa_736, N.setX, ref S[2727], i_737, (x_738 * k_741));
_ = J.M(pa_736, N.setZ, ref S[2728], i_737, (z_740 * k_741));
if ((y_739 > (h_729 - 0.2d))) { _ = J.M(pa_736, N.setY, ref S[2729], i_737, (y_739 + (Lib.Sin((((x_738 * 3d) + (z_740 * 2d)) + rot_730)) * 0.18d)));
}
} } }
_ = J.M(geo_732, N.computeVertexNormals, ref S[2730]);
}
Val m_733 = (Val)new Three.Mesh(geo_732, stoneM_724);
_ = J.M(J.Get(m_733, N.position, ref S[2731]), N.set, ref S[2732], J.X(q_727, ref S[2733]), gy_731, J.Z(q_727, ref S[2734]));
_ = J.Set(J.Get(m_733, N.rotation, ref S[2736]), N.y, ref S[2737], rot_730);
_ = J.Set(m_733, N.castShadow, ref S[2738], true);
_ = J.Set(m_733, N.receiveShadow, ref S[2739], true);
_ = J.M(s_694, N.add, ref S[2740], m_733);
Val band_734 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_728 * 1.08d), (r_728 * 1.08d), 0.28d, 8d), capM_725);
_ = J.Set(J.Get(band_734, N.position, ref S[2742]), N.y, ref S[2743], (h_729 * 0.42d));
_ = J.M(m_733, N.add, ref S[2744], band_734);
{ double j_742 = 0d;
for (; (j_742 < 3d); j_742++) { { double a_743 = ((rot_730 * 3d) + (j_742 * 2.1d));
double rr_744 = ((r_728 + 0.5d) + (j_742 * 0.25d));
double sz_745 = (0.28d + ((j_742 % 2d) * 0.16d));
Val ch_746 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(sz_745, 0d), stoneM_724);
_ = J.M(J.Get(ch_746, N.position, ref S[2745]), N.set, ref S[2746], (J.Xn(q_727, ref S[2747]) + (Lib.Cos(a_743) * rr_744)), (gy_731 + (sz_745 * 0.5d)), (J.Zn(q_727, ref S[2748]) + (Lib.Sin(a_743) * rr_744)));
_ = J.M(J.Get(ch_746, N.rotation, ref S[2749]), N.set, ref S[2750], a_743, (a_743 * 2d), 0d);
_ = J.Set(ch_746, N.castShadow, ref S[2751], true);
_ = J.M(s_694, N.add, ref S[2752], ch_746);
} } }
Val pf_735 = J.O(L36, J.X(q_727, ref S[2753]), J.Z(q_727, ref S[2754]), r_728, gy_731, (gy_731 + h_729), (gy_731 - 1d), true, true);
_ = J.M(J.Get(G_691, N.platforms, ref S[2755]), N.push, ref S[2756], pf_735);
_ = J.M(J.Get(G_691, N.arenaCover, ref S[2757]), N.push, ref S[2758], pf_735);
_ = J.M(M_world.colliders_155, N.push, ref S[2759], J.O(L37, J.X(q_727, ref S[2760]), J.Z(q_727, ref S[2761]), (r_728 * 0.8d), (gy_731 + h_729), true));
return default(Val);
}
{ double k_747 = 0d;
for (; (k_747 < 4d); k_747++) { { double a_748 = ((Math.PI / 4d) + ((k_747 * Math.PI) / 2d));
double ca_749 = Lib.Cos(a_748);
double sa_750 = Lib.Sin(a_748);
double t_751 = (-sa_750);
double u_752 = ca_749;
_ = col_726(M_world.P_148((Val)("arena"), (ca_749 * 10.8d), (sa_750 * 10.8d), 0d), 1.15d, 3.8d, (k_747 * 1.3d));
_ = col_726(M_world.PW_149("arena", ((((ca_749 * 10.8d) * J.N(M_world.islandScale_151("arena"))) + (t_751 * 2.4d)) + (ca_749 * 1.2d)), ((((sa_750 * 10.8d) * J.N(M_world.islandScale_151("arena"))) + (u_752 * 2.4d)) + (sa_750 * 1.2d)), 0d), 1d, 1.6d, ((k_747 * 0.7d) + 0.4d));
} } }
}
_ = J.Set(G_691, N.chimes, ref S[2762], J.A());
_ = J.Set(G_691, N.vents, ref S[2763], J.A(J.New((Val)Vent_50, M_world.P_148((Val)("gale"), (-7d), (-9d), 0d), 14d, s_694), J.New((Val)Vent_50, M_world.P_148((Val)("gc1"), 2.5d, 0.5d, 0d), 17d, s_694), J.New((Val)Vent_50, M_world.P_148((Val)("gale"), 15d, 15d, 0d), 33d, s_694, false)));
{ Val blades_755 = default(Val);
Val mp_753 = M_world.P_148((Val)("gale"), 24d, 8d, 0d);
Val obj_754 = M_world.placeProp_169(s_694, J.Get(assets_692, N.building_windmill_blue, ref S[2764]), "gale", 24d, 8d, 6d, (-0.9d), 2.4d);
blades_755 = J.A();
_ = J.M(obj_754, N.traverse, ref S[2765], J.F1((_128, o_756) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[2766], J.Get(o_756, N.name, ref S[2767])))) { _ = J.M(blades_755, N.push, ref S[2768], o_756);
}
return default(Val);
}));
_ = J.Set(G_691, N.mills, ref S[2773], J.A(J.O(L38, J.X(mp_753, ref S[2769]), J.Z(mp_753, ref S[2770]), J.Y(mp_753, ref S[2771]), obj_754, blades_755, 0d, J.At(J.Get(G_691, N.vents, ref S[2772]), 2d))));
}
_ = J.Set(G_691, N.heart4, ref S[2774], J.New((Val)Heart_88, M_world.P_148((Val)("gale"), 0d, 0d, 0d), s_694, 0.8d));
_ = J.Set(G_691, N.roadVents, ref S[2775], J.A());
_ = J.Set(G_691, N.caches, ref S[2776], J.A());
{ Val wood_757 = default(Val);
Val band_758 = default(Val);
Val FLAG_759 = default(Val);
wood_757 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L17, 8016948d, true)));
band_758 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L17, 13214538d, true)));
FLAG_759 = J.O(L39, 6990079d, 12580095d, 11902207d, 16752324d, 16747066d, 16765072d, 16734778d, 16758858d);
{ Arr t218 = J.It(M_world.ROADS_129); for (int it218 = 0; it218 < t218.n; it218++) { Val r_760 = t218.a[it218];
{ _ = J.M(J.Get(r_760, N.islets, ref S[2777]), N.forEach, ref S[2778], J.F2((_129, isl_761, k_762) => { Val nx_763 = (J.T(out Val t219, J.GetK(J.Get(r_760, N.islets, ref S[2779]), J.Add(k_762, (Val)(1d)))) ? t219 : J.At(J.Get(r_760, N.islets, ref S[2780]), (J.N(k_762) - 1d)));
double dx_764 = ((J.Gn(nx_763, N.cx, ref S[2781]) - J.Gn(isl_761, N.cx, ref S[2782])) * (J.T(J.GetK(J.Get(r_760, N.islets, ref S[2783]), J.Add(k_762, (Val)(1d)))) ? 1d : (-1d)));
double dz_765 = ((J.N(J.Get(nx_763, N.cz, ref S[2784])) - J.N(J.Get(isl_761, N.cz, ref S[2785]))) * (J.T(J.GetK(J.Get(r_760, N.islets, ref S[2786]), J.Add(k_762, (Val)(1d)))) ? 1d : (-1d)));
double l_766 = Lib.Hypot(dx_764, dz_765);
double ux_767 = (dx_764 / l_766);
double uz_768 = (dz_765 / l_766);
double vx_769 = (J.Gn(isl_761, N.cx, ref S[2787]) + (ux_767 * 1.6d));
Val vz_770 = J.Add(J.Get(isl_761, N.cz, ref S[2788]), (Val)((uz_768 * 1.6d)));
Val v_771 = J.New((Val)Vent_50, (Val)new Three.Vector3(vx_769, M_world.groundAt_145(vx_769, J.N(vz_770), (J.Gn(isl_761, N.cy, ref S[2789]) + 5d)), vz_770), 16d, s_694, false, J.Eq(J.Get(r_760, N.from, ref S[2790]), (Val)("cinder")));
_ = J.Set(v_771, N.road, ref S[2791], r_760);
_ = J.M(J.Get(G_691, N.roadVents, ref S[2792]), N.push, ref S[2793], v_771);
_ = J.M(J.Get(G_691, N.vents, ref S[2794]), N.push, ref S[2795], v_771);
if ((J.Eq(k_762, (Val)(0d)) || J.Eq(k_762, (Val)((J.Len(J.Get(r_760, N.islets, ref S[2796])) - 1d))))) { _ = J.Set(v_771, N.beam, ref S[2798], M_fx.lightBeam_29(J.GetK(FLAG_759, J.Get(r_760, N.to, ref S[2797])), 20d, 1.4d));
_ = J.M(J.Get(J.Get(v_771, N.beam, ref S[2799]), N.position, ref S[2800]), N.copy, ref S[2801], J.Get(v_771, N.pos, ref S[2802]));
_ = J.Set(J.Get(v_771, N.beam, ref S[2804]), N.visible, ref S[2805], false);
_ = J.Set(J.Get(J.Get(J.Get(J.Get(v_771, N.beam, ref S[2810]), N.material, ref S[2811]), N.uniforms, ref S[2812]), N.uA, ref S[2813]), N.value, ref S[2814], 1.7d);
_ = J.M(s_694, N.add, ref S[2815], J.Get(v_771, N.beam, ref S[2816]));
}
double px_772 = (J.Gn(isl_761, N.cx, ref S[2817]) - (uz_768 * 3.4d));
Val pz_773 = J.Add(J.Get(isl_761, N.cz, ref S[2818]), (Val)((ux_767 * 3.4d)));
double py_774 = M_world.groundAt_145(px_772, J.N(pz_773), (J.Gn(isl_761, N.cy, ref S[2819]) + 5d));
Val pole_775 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.09d, 3.4d, 5d), wood_757);
_ = J.M(J.Get(pole_775, N.position, ref S[2820]), N.set, ref S[2821], px_772, (py_774 + 1.7d), pz_773);
_ = J.Set(pole_775, N.castShadow, ref S[2822], true);
_ = J.M(s_694, N.add, ref S[2823], pole_775);
Val flag_776 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1.3d, 0.7d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L40, J.GetK(FLAG_759, J.Get(r_760, N.to, ref S[2824])), Three.DoubleSide))));
_ = J.M(J.Get(flag_776, N.position, ref S[2825]), N.set, ref S[2826], (px_772 + (ux_767 * 0.65d)), (py_774 + 3d), J.Add(pz_773, (Val)((uz_768 * 0.65d))));
_ = J.Set(J.Get(flag_776, N.rotation, ref S[2828]), N.y, ref S[2829], Lib.Atan2((-uz_768), ux_767));
_ = J.M(s_694, N.add, ref S[2830], flag_776);
if (J.Eq(k_762, (Val)(Math.Floor((J.Len(J.Get(r_760, N.islets, ref S[2831])) / 2d))))) { double cx_777 = (J.Gn(isl_761, N.cx, ref S[2832]) - (ux_767 * 3d));
double cz_778 = (J.N(J.Get(isl_761, N.cz, ref S[2833])) - (uz_768 * 3d));
double cy_779 = M_world.groundAt_145(cx_777, cz_778, (J.Gn(isl_761, N.cy, ref S[2834]) + 5d));
Val g_780 = (Val)new Three.Group();
_ = J.M(J.Get(g_780, N.position, ref S[2835]), N.set, ref S[2836], cx_777, cy_779, cz_778);
_ = J.Set(J.Get(g_780, N.rotation, ref S[2838]), N.y, ref S[2839], Lib.Atan2(ux_767, uz_768));
Val body_781 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.7d, 0.8d), wood_757);
_ = J.Set(J.Get(body_781, N.position, ref S[2841]), N.y, ref S[2842], 0.35d);
_ = J.Set(body_781, N.castShadow, ref S[2843], true);
_ = J.M(g_780, N.add, ref S[2844], body_781);
Val lid_782 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.4d, 0.4d, 1.2d, 8d, 1d, false, 0d, Math.PI), wood_757);
_ = J.Set(J.Get(lid_782, N.rotation, ref S[2846]), N.z, ref S[2847], (Math.PI / 2d));
_ = J.Set(J.Get(lid_782, N.position, ref S[2849]), N.y, ref S[2850], 0.7d);
_ = J.M(g_780, N.add, ref S[2851], lid_782);
{ Arr t227 = (kept88 ??= J.It(J.A((-0.42d), 0.42d))); for (int it227 = 0; it227 < t227.n; it227++) { Val bx_784 = t227.a[it227];
{ Val b_785 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.1d, 0.75d, 0.84d), band_758);
_ = J.M(J.Get(b_785, N.position, ref S[2852]), N.set, ref S[2853], bx_784, 0.38d, 0d);
_ = J.M(g_780, N.add, ref S[2854], b_785);
} } }
Val glow_783 = M_fx.glowSprite_24((Val)(16765562d), 2.4d, 0.6d);
_ = J.Set(J.Get(glow_783, N.position, ref S[2856]), N.y, ref S[2857], 1.2d);
_ = J.M(g_780, N.add, ref S[2858], glow_783);
_ = J.M(s_694, N.add, ref S[2859], g_780);
_ = J.M(M_world.colliders_155, N.push, ref S[2860], J.O(L11, cx_777, cz_778, 0.7d, (cy_779 + 1d)));
_ = J.M(J.Get(G_691, N.caches, ref S[2861]), N.push, ref S[2862], J.O(L41, J.Get(r_760, N.to, ref S[2863]), (Val)new Three.Vector3(cx_777, cy_779, cz_778), g_780, lid_782, glow_783));
}
return default(Val);
}));
} } }
}
_ = J.Set(G_691, N.pyres, ref S[2864], J.A());
{ double i_786 = 0d;
for (; (i_786 < 9d); i_786++) { { double a_787 = ((i_786 / 9d) * 6.283d);
_ = J.M(J.Get(G_691, N.brambles, ref S[2865]), N.push, ref S[2866], J.New((Val)Bramble_57, M_world.PA_150("dusk", 26d, 2d, (Lib.Cos(a_787) * 4.4d), (Lib.Sin(a_787) * 4.4d), 0d), s_694, rand_693, 2d));
} } }
_ = J.Set(G_691, N.lanterns, ref S[2868], J.M(J.A(J.A(0d, (-31d)), J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A((-30d), 14d), J.A(30d, (-16d)), J.A((-14d), 30d), J.A(18d, 24d)), N.map, ref S[2867], J.F2((_130, p130_0, i_790) => { Val x_788 = J.At(p130_0, 0d);
Val z_789 = J.At(p130_0, 1d);
return J.New((Val)Lantern_51, i_790, M_world.P_148((Val)("dusk"), J.N(x_788), J.N(z_789), 0d), s_694); })));
_ = J.Set(J.At(J.Get(G_691, N.lanterns, ref S[2870]), 0d), N.eternal, ref S[2871], true);
_ = J.Set(G_691, N.heart5, ref S[2872], J.New((Val)Heart_88, M_world.P_148((Val)("dusk"), 0d, 4d, 0d), s_694, 0.8d));
_ = J.M(J.Get(G_691, N.braziers, ref S[2873]), N.forEach, ref S[2874], J.F1((_131, l_791) => { _ = J.Set(l_791, N.isle, ref S[2875], "main");
return default(Val);
}));
_ = J.M(J.Get(G_691, N.springs, ref S[2876]), N.forEach, ref S[2877], J.F1((_132, l_792) => { _ = J.Set(l_792, N.isle, ref S[2878], "mist");
return default(Val);
}));
_ = J.M(J.Get(G_691, N.chimes, ref S[2879]), N.forEach, ref S[2880], J.F1((_133, l_793) => { _ = J.Set(l_793, N.isle, ref S[2881], "gale");
return default(Val);
}));
_ = J.M(J.Get(G_691, N.pyres, ref S[2882]), N.forEach, ref S[2883], J.F1((_134, l_794) => { _ = J.Set(l_794, N.isle, ref S[2884], "dusk");
return default(Val);
}));
_ = J.Set(G_691, N.fires, ref S[2889], J.M(J.Get(G_691, N.braziers, ref S[2885]), N.concat, ref S[2886], J.Get(G_691, N.pyres, ref S[2887]), J.Get(G_691, N.lanterns, ref S[2888])));
_ = J.Set(G_691, N.wells, ref S[2892], J.M(J.Get(G_691, N.springs, ref S[2890]), N.slice, ref S[2891]));
_ = J.Set(G_691, N.allLamps, ref S[2899], J.M(J.Get(G_691, N.braziers, ref S[2893]), N.concat, ref S[2894], J.Get(G_691, N.springs, ref S[2895]), J.Get(G_691, N.chimes, ref S[2896]), J.Get(G_691, N.pyres, ref S[2897]), J.Get(G_691, N.lanterns, ref S[2898])));
_ = J.Set(G_691, N.heart3, ref S[2900], J.New((Val)Heart_88, M_world.P_148((Val)("arena"), 0d, 0d, 0d), s_694, 0.7d));
_ = J.Set(G_691, N.keeper, ref S[2901], J.New((Val)Keeper_89, "sable", M_world.P_148((Val)("home"), (-1.5d), (-0.5d), 0d), s_694));
_ = J.Set(G_691, N.gloomlings, ref S[2915], J.M(J.M(J.M(J.M(J.M(J.M(J.M(J.A(J.A((-6d), 22d), J.A(10d, 12d), J.A((-12d), 6d), J.A(14d, (-8d)), J.A((-16d), (-22d)), J.A(6d, (-24d)), J.A((-6d), (-36d)), J.A((-1d), (-44d)), J.A((-9d), (-42d)), J.A(30d, (-18d)), J.A((-36d), 10d), J.A(28d, 30d)), N.map, ref S[2902], J.F1((_135, p135_0) => { Val x_795 = J.At(p135_0, 0d);
Val z_796 = J.At(p135_0, 1d);
return J.New((Val)Gloomling_69, M_world.P_148((Val)("main"), J.N(x_795), J.N(z_796), 0d), s_694); })), N.concat, ref S[2903], J.M(J.A(J.A((-12d), 25d), J.A((-30d), (-14d)), J.A((-6d), (-33d)), J.A(31d, 10d), J.A(0d, (-11d)), J.A(9d, 9d), J.A((-28d), 22d)), N.map, ref S[2904], J.F1((_136, p136_0) => { Val x_797 = J.At(p136_0, 0d);
Val z_798 = J.At(p136_0, 1d);
return J.New((Val)Gloomling_69, M_world.P_148((Val)("mist"), J.N(x_797), J.N(z_798), 0d), s_694, "mist"); }))), N.concat, ref S[2905], J.M(J.A(J.A(10d, 33d), J.A(26d, (-10d))), N.map, ref S[2906], J.F1((_137, p137_0) => { Val x_799 = J.At(p137_0, 0d);
Val z_800 = J.At(p137_0, 1d);
return J.New((Val)Gloomshell_78, M_world.P_148((Val)("mist"), J.N(x_799), J.N(z_800), 0d), s_694, "mist"); }))), N.concat, ref S[2907], J.M(J.A(J.A((-12d), (-6d)), J.A(6d, 12d), J.A(18d, (-30d))), N.map, ref S[2908], J.F1((_138, p138_0) => { Val x_801 = J.At(p138_0, 0d);
Val z_802 = J.At(p138_0, 1d);
return J.New((Val)Gloomwing_81, M_world.P_148((Val)("mist"), J.N(x_801), J.N(z_802), 0d), s_694, "mist"); }))), N.concat, ref S[2909], J.M(J.A(J.A((-22d), 16d), J.A(14d, (-22d)), J.A(20d, 14d), J.A((-8d), (-24d))), N.map, ref S[2910], J.F1((_139, p139_0) => { Val x_803 = J.At(p139_0, 0d);
Val z_804 = J.At(p139_0, 1d);
return J.New((Val)Gloomling_69, M_world.P_148((Val)("hush"), J.N(x_803), J.N(z_804), 0d), s_694, "hush"); }))), N.concat, ref S[2911], J.M(J.A(J.A((-12d), 10d), J.A(10d, 24d)), N.map, ref S[2912], J.F1((_140, p140_0) => { Val x_805 = J.At(p140_0, 0d);
Val z_806 = J.At(p140_0, 1d);
return J.New((Val)Gloomshell_78, M_world.P_148((Val)("hush"), J.N(x_805), J.N(z_806), 0d), s_694, "hush"); }))), N.concat, ref S[2913], J.M(J.A(M_world.P_148((Val)("h2"), 0d, 0d, 0d), M_world.P_148((Val)("h3"), 0d, 0d, 0d), M_world.P_148((Val)("hush"), 22d, (-8d), 0d)), N.map, ref S[2914], J.F1((_141, q_807) => J.New((Val)Gloomwing_81, q_807, s_694, "hush")))));
_ = J.Set(G_691, N.gloomlings, ref S[2926], J.M(J.M(J.M(J.M(J.Get(G_691, N.gloomlings, ref S[2916]), N.concat, ref S[2917], J.M(J.A(J.A(20d, (-8d)), J.A((-18d), 12d), J.A(4d, 26d)), N.map, ref S[2918], J.F1((_142, p142_0) => { Val x_808 = J.At(p142_0, 0d);
Val z_809 = J.At(p142_0, 1d);
return J.New((Val)Gloomling_69, M_world.P_148((Val)("gale"), J.N(x_808), J.N(z_809), 0d), s_694, "gale"); })), J.A(J.New((Val)Gloomshell_78, M_world.P_148((Val)("gale"), (-24d), 16d, 0d), s_694, "gale"))), N.concat, ref S[2919], J.M(J.A(M_world.P_148((Val)("gc1"), (-3d), 2d, 0d), M_world.P_148((Val)("gc2"), 0d, 3d, 0d), M_world.P_148((Val)("gale"), 2d, (-24d), 0d), M_world.P_148((Val)("gale"), 20d, 22d, 0d)), N.map, ref S[2920], J.F1((_143, q_810) => J.New((Val)Gloomwing_81, q_810, s_694, "gale")))), N.concat, ref S[2921], J.M(J.A(J.A((-8d), (-26d)), J.A(10d, (-24d)), J.A((-20d), 2d), J.A(22d, 12d), J.A((-10d), 20d), J.A(12d, 30d), J.A((-30d), (-16d)), J.A(32d, 14d), J.A(0d, 16d)), N.map, ref S[2922], J.F1((_144, p144_0) => { Val x_811 = J.At(p144_0, 0d);
Val z_812 = J.At(p144_0, 1d);
return J.New((Val)Gloomling_69, M_world.P_148((Val)("dusk"), J.N(x_811), J.N(z_812), 0d), s_694, "dusk"); }))), N.concat, ref S[2923], J.M(J.A(J.A((-22d), (-12d)), J.A(6d, 28d)), N.map, ref S[2924], J.F1((_145, p145_0) => { Val x_813 = J.At(p145_0, 0d);
Val z_814 = J.At(p145_0, 1d);
return J.New((Val)Gloomshell_78, M_world.P_148((Val)("dusk"), J.N(x_813), J.N(z_814), 0d), s_694, "dusk"); })), J.M(J.A(J.A((-16d), 18d), J.A(20d, (-20d))), N.map, ref S[2925], J.F1((_146, p146_0) => { Val x_815 = J.At(p146_0, 0d);
Val z_816 = J.At(p146_0, 1d);
return J.New((Val)Gloomwing_81, M_world.P_148((Val)("dusk"), J.N(x_815), J.N(z_816), 0d), s_694, "dusk"); }))));
m_699 = J.Get(G_691, N.motes, ref S[2927]);
Val line_700(Val a_817, Val b_818, double n_819) { { double i_820 = 0d;
for (; (i_820 < n_819); i_820++) { { _ = J.M(m_699, N.add, ref S[2928], J.M(J.M(a_817, N.clone, ref S[2929]), N.lerp, ref S[2930], b_818, ((n_819 == 1d) ? 0d : (i_820 / (n_819 - 1d)))));
} } }
return default(Val);
}
Val arc_701(Val a_821, Val b_822, double n_823, double h_824) { { double i_825 = 0d;
for (; (i_825 < n_823); i_825++) { { double t_826 = (i_825 / (n_823 - 1d));
Val p_827 = J.M(J.M(a_821, N.clone, ref S[2931]), N.lerp, ref S[2932], b_822, t_826);
_ = J.Set(p_827, N.y, ref S[2934], (J.Yn(p_827, ref S[2933]) + (Lib.Sin((t_826 * Math.PI)) * h_824)));
_ = J.M(m_699, N.add, ref S[2935], p_827);
} } }
return default(Val);
}
Val ring_702(Val c_828, double r_829, double n_830) { { double i_831 = 0d;
for (; (i_831 < n_830); i_831++) { { double a_832 = ((i_831 / n_830) * 6.283d);
_ = J.M(m_699, N.add, ref S[2936], J.M(v3_31, N.set, ref S[2937], (J.Xn(c_828, ref S[2938]) + (Lib.Cos(a_832) * r_829)), J.Y(c_828, ref S[2939]), (J.Zn(c_828, ref S[2940]) + (Lib.Sin(a_832) * r_829))));
} } }
return default(Val);
}
_ = line_700(M_world.P_148((Val)("home"), 1d, 4d, 1.1d), M_world.P_148((Val)("home"), 0d, (-12d), 1.1d), 5d);
_ = line_700(M_world.P_148((Val)("home"), 0d, (-19d), 1.2d), M_695((Val)(0d), (Val)(50d), 1.2d), 6d);
_ = line_700(M_695((Val)(2d), (Val)(44d), 1.1d), M_695((Val)(5d), (Val)(37d), 1.1d), 4d);
_ = line_700(M_695((Val)(2d), (Val)(26d), 1.1d), M_695((Val)(1d), (Val)(12d), 1.1d), 5d);
_ = line_700(M_695((Val)((-8d)), (Val)(10d), 1.1d), M_695((Val)((-20d)), (Val)((-1d)), 1.1d), 5d);
_ = ring_702(M_695((Val)((-26d)), (Val)((-8d)), 1.3d), 3.4d, 8d);
_ = arc_701(M_695((Val)((-31d)), (Val)((-9d)), 3.5d), M_world.P_148((Val)("perch"), 6d, 1d, 3.5d), 9d, 2d);
_ = ring_702(M_world.P_148((Val)("perch"), 0d, 0d, 1.2d), 4.5d, 6d);
_ = line_700(M_695((Val)(6d), (Val)((-10d)), 1.1d), M_695((Val)(15d), (Val)((-20d)), 1.1d), 4d);
_ = line_700(M_695((Val)(1d), (Val)((-14d)), 1.1d), M_695((Val)((-2d)), (Val)((-32d)), 1.1d), 5d);
_ = ring_702(J.M(M_695(J.Get(M_world.POND_85, N.lx, ref S[2941]), J.Get(M_world.POND_85, N.lz, ref S[2942]), 0d), N.setY, ref S[2943], J.Add(J.Add(J.Get(G_691, N.MAIN_Y, ref S[2944]), J.Get(M_world.POND_85, N.level, ref S[2945])), (Val)(1.3d))), 5d, 8d);
_ = ring_702(M_695((Val)(15d), (Val)(24d), 1.1d), 3d, 5d);
_ = line_700(M_695((Val)((-10d)), (Val)(34d), 1.1d), M_695((Val)((-10d)), (Val)(26d), 1.1d), 3d);
_ = arc_701(M_695((Val)(30d), (Val)(24d), 3d), M_world.P_148((Val)("step1"), 0d, 0d, 1.4d), 4d, 2d);
_ = J.M(m_699, N.add, ref S[2946], M_world.P_148((Val)("step2"), 0d, 0d, 1.4d));
_ = ring_702(M_world.P_148((Val)("crown"), 0d, 0d, 1.3d), 3.2d, 10d);
{ Arr t230 = (kept89 ??= J.It(J.A(J.A((-40d), 20d), J.A(38d, (-6d)), J.A((-20d), 40d), J.A(40d, 28d), J.A((-34d), (-30d)), J.A(12d, (-44d)), J.A((-44d), (-4d))))); for (int it230 = 0; it230 < t230.n; it230++) { Val x_833 = J.At(t230.a[it230], 0d);
Val z_834 = J.At(t230.a[it230], 1d);
{ _ = J.M(m_699, N.add, ref S[2947], M_695(x_833, z_834, 1.1d));
} } }
_ = line_700(Q_696((Val)((-40d)), (Val)(0d), 1.1d), Q_696((Val)((-28d)), (Val)(4d), 1.1d), 5d);
_ = line_700(Q_696((Val)((-20d)), (Val)(16d), 1.1d), Q_696((Val)((-2d)), (Val)(27d), 1.1d), 6d);
_ = line_700(Q_696((Val)((-22d)), (Val)((-8d)), 1.1d), Q_696((Val)((-2d)), (Val)((-29d)), 1.1d), 7d);
_ = ring_702(J.M(Q_696((Val)(0d), (Val)(0d), 0d), N.setY, ref S[2948], (J.Gn(G_691, N.MIST_Y, ref S[2949]) - 6.2d)), 9d, 12d);
_ = ring_702(M_world.P_148((Val)("mist"), 0d, 0d, 1.3d), 1.8d, 4d);
_ = arc_701(J.M(J.M(J.Get(J.At(J.Get(G_691, N.seeds, ref S[2950]), 0d), N.pos, ref S[2951]), N.clone, ref S[2952]), N.setY, ref S[2953], (J.Yn(J.Get(J.At(J.Get(G_691, N.seeds, ref S[2954]), 0d), N.pos, ref S[2955]), ref S[2956]) + 3d)), M_world.P_148((Val)("ledge"), (-4d), 0d, 2d), 7d, 3d);
_ = ring_702(M_world.P_148((Val)("ledge"), 0d, 0d, 1.3d), 3.6d, 8d);
_ = arc_701(Q_696((Val)((-9d)), (Val)(9d), 7d), M_world.P_148((Val)("mist"), 0d, 0d, 3d), 5d, 2d);
{ Arr t231 = (kept90 ??= J.It(J.A(J.A(30d, 24d), J.A(36d, (-4d)), J.A((-34d), (-22d)), J.A(10d, 38d), J.A((-14d), (-38d)), J.A(38d, 16d), J.A((-36d), 18d)))); for (int it231 = 0; it231 < t231.n; it231++) { Val x_835 = J.At(t231.a[it231], 0d);
Val z_836 = J.At(t231.a[it231], 1d);
{ _ = J.M(m_699, N.add, ref S[2957], Q_696(x_835, z_836, 1.1d));
} } }
_ = line_700(M_world.P_148((Val)("hush"), (-30d), 0d, 1.1d), M_world.P_148((Val)("hush"), (-16d), (-2d), 1.1d), 5d);
_ = arc_701(J.M(J.M(J.Get(J.At(J.Get(G_691, N.seeds, ref S[2958]), 4d), N.pos, ref S[2959]), N.clone, ref S[2960]), N.setY, ref S[2961], (J.Yn(J.Get(J.At(J.Get(G_691, N.seeds, ref S[2962]), 4d), N.pos, ref S[2963]), ref S[2964]) + 5d)), M_world.P_148((Val)("h1"), 0d, 0d, 2d), 4d, 2.5d);
{ double k_837 = 0d;
for (; (k_837 < 4d); k_837++) { { _ = arc_701(J.M(J.M(J.Get(J.At(J.Get(G_691, N.seeds, ref S[2965]), (5d + k_837)), N.pos, ref S[2966]), N.clone, ref S[2967]), N.setY, ref S[2968], (J.Yn(J.Get(J.At(J.Get(G_691, N.seeds, ref S[2969]), (5d + k_837)), N.pos, ref S[2970]), ref S[2971]) + 5d)), ((k_837 < 3d) ? M_world.P_148(J.Get(J.At(T_697, (k_837 + 1d)), N.id, ref S[2972]), 0d, 0d, 2d) : M_world.P_148((Val)("arena"), ((J.Gn(J.At(T_697, 3d), N.lx, ref S[2973]) * 0.55d) / J.N(M_world.islandScale_151("arena"))), ((J.N(J.Get(J.At(T_697, 3d), N.lz, ref S[2974])) * 0.55d) / J.N(M_world.islandScale_151("arena"))), 2d)), 4d, 2.5d);
} } }
{ Arr t232 = (kept91 ??= J.It(J.A(J.A(24d, 6d), J.A((-6d), 26d), J.A(16d, (-20d)), J.A((-20d), (-22d)), J.A(28d, (-14d))))); for (int it232 = 0; it232 < t232.n; it232++) { Val x_838 = J.At(t232.a[it232], 0d);
Val z_839 = J.At(t232.a[it232], 1d);
{ _ = J.M(m_699, N.add, ref S[2975], M_world.P_148((Val)("hush"), J.N(x_838), J.N(z_839), 1.1d));
} } }
_ = line_700(M_world.P_148((Val)("gale"), 36d, 0d, 1.1d), M_world.P_148((Val)("gale"), 12d, 0d, 1.1d), 6d);
{ Arr t233 = J.It(J.A(J.A(J.At(J.Get(G_691, N.vents, ref S[2976]), 0d), 5d), J.A(J.At(J.Get(G_691, N.vents, ref S[2977]), 1d), 5d), J.A(J.At(J.Get(G_691, N.vents, ref S[2978]), 2d), 8d))); for (int it233 = 0; it233 < t233.n; it233++) { Val v_840 = J.At(t233.a[it233], 0d);
Val n_841 = J.At(t233.a[it233], 1d);
{ { double i_842 = 0d;
for (; (i_842 < J.N(n_841)); i_842++) { { _ = J.M(m_699, N.add, ref S[2979], J.M(v3_31, N.set, ref S[2980], J.X(J.Get(v_840, N.pos, ref S[2981]), ref S[2982]), ((J.Yn(J.Get(v_840, N.pos, ref S[2983]), ref S[2984]) + 3d) + ((i_842 * (J.N(J.Get(v_840, N.h, ref S[2985])) - 3d)) / J.N(n_841))), J.Z(J.Get(v_840, N.pos, ref S[2986]), ref S[2987])));
} } }
} } }
_ = arc_701(M_world.P_148((Val)("gc1"), 4d, 0d, 14d), M_world.P_148((Val)("gc2"), (-4d), 0d, 3d), 7d, 1d);
_ = J.M(M_world.CRESTS_81, N.forEach, ref S[2988], J.F1((_150, c_843) => ring_702(M_world.P_148(J.Get(c_843, N.id, ref S[2989]), 0d, 0d, 1.3d), 3.6d, 5d)));
{ Arr t234 = (kept92 ??= J.It(J.A(J.A((-28d), (-6d)), J.A((-22d), 24d), J.A(30d, (-18d)), J.A(26d, 24d), J.A((-6d), 30d), J.A((-32d), 10d)))); for (int it234 = 0; it234 < t234.n; it234++) { Val x_844 = J.At(t234.a[it234], 0d);
Val z_845 = J.At(t234.a[it234], 1d);
{ _ = J.M(m_699, N.add, ref S[2990], M_world.P_148((Val)("gale"), J.N(x_844), J.N(z_845), 1.1d));
} } }
_ = J.M(J.Get(G_691, N.lanterns, ref S[2991]), N.forEach, ref S[2992], J.F1((_151, l_846) => J.M(m_699, N.add, ref S[2993], J.M(J.M(J.Get(l_846, N.pos, ref S[2994]), N.clone, ref S[2995]), N.setY, ref S[2996], (J.Yn(J.Get(l_846, N.pos, ref S[2997]), ref S[2998]) + 1.2d)))));
_ = J.M(J.Get(G_691, N.pyres, ref S[2999]), N.forEach, ref S[3000], J.F1((_152, b_847) => ring_702(J.M(J.M(J.Get(b_847, N.pos, ref S[3001]), N.clone, ref S[3002]), N.setY, ref S[3003], (J.Yn(J.Get(b_847, N.pos, ref S[3004]), ref S[3005]) + 1.3d)), 3.4d, 5d)));
{ Arr t235 = (kept93 ??= J.It(J.A(J.A((-34d), (-4d)), J.A(36d, 4d), J.A((-20d), 28d), J.A(24d, 30d), J.A(8d, 38d), J.A((-36d), 20d), J.A(14d, (-34d))))); for (int it235 = 0; it235 < t235.n; it235++) { Val x_848 = J.At(t235.a[it235], 0d);
Val z_849 = J.At(t235.a[it235], 1d);
{ _ = J.M(m_699, N.add, ref S[3006], M_world.P_148((Val)("dusk"), J.N(x_848), J.N(z_849), 1.1d));
} } }
_ = J.Set(G_691, N.roadMotes, ref S[3039], J.F1((_153, r_850) => { { double k_851_o = 0d;
for (; (k_851_o < (J.Len(J.Get(r_850, N.islets, ref S[3008])) - 1d)); k_851_o++) { double k_851 = k_851_o;
{ Val v_852 = J.M(J.Get(G_691, N.roadVents, ref S[3009]), N.find, ref S[3010], J.F1((_154, x_854) => (Val)((J.Eq(J.Get(x_854, N.road, ref S[3011]), r_850) && (Lib.Hypot((J.Xn(J.Get(x_854, N.pos, ref S[3020]), ref S[3021]) - J.Gn(J.At(J.Get(r_850, N.islets, ref S[3022]), k_851), N.cx, ref S[3023])), (J.Zn(J.Get(x_854, N.pos, ref S[3024]), ref S[3025]) - J.N(J.Get(J.At(J.Get(r_850, N.islets, ref S[3026]), k_851), N.cz, ref S[3027])))) < 3d)))));
Val nx_853 = J.At(J.Get(r_850, N.islets, ref S[3028]), (k_851 + 1d));
_ = arc_701(J.M(J.M(J.Get(v_852, N.pos, ref S[3029]), N.clone, ref S[3030]), N.setY, ref S[3031], (J.Yn(J.Get(v_852, N.pos, ref S[3032]), ref S[3033]) + 13d)), (Val)new Three.Vector3(J.Get(nx_853, N.cx, ref S[3034]), (M_world.groundAt_145(J.Gn(nx_853, N.cx, ref S[3035]), J.N(J.Get(nx_853, N.cz, ref S[3036])), (J.Gn(nx_853, N.cy, ref S[3037]) + 5d)) + 2.2d), J.Get(nx_853, N.cz, ref S[3038])), 5d, 3d);
} } }
return default(Val);
}));
{ Arr t237 = J.It(M_world.ROADS_129); for (int it237 = 0; it237 < t237.n; it237++) { Val r_855 = t237.a[it237];
{ if (!J.T(J.M(J.A("wick", "reed", "down", "holl", "fair"), N.includes, ref S[3040], J.Get(r_855, N.to, ref S[3041])))) { _ = J.M(G_691, N.roadMotes, ref S[3042], r_855);
}
} } }
Val off_703(string id_856, double dx_857, double dz_858, double up_859) { Val q_860 = M_world.P_148((Val)(id_856), 0d, 0d, 0d);
Val k_861 = M_world.islandScale_151(id_856);
return (Val)new Three.Vector3((J.Xn(q_860, ref S[3043]) + (dx_857 * J.N(k_861))), (J.Yn(q_860, ref S[3044]) + up_859), (J.Zn(q_860, ref S[3045]) + (dz_858 * J.N(k_861))));
}
Val SP_704 = J.O(L42, J.A(off_703("home", (-2.4d), (-3.4d), 15.6d), off_703("home", 0d, (-28d), (-2.6d)), off_703("home", 41d, 10d, 2.5d), M_world.P_148((Val)("home"), (-10.8d), (-6.2d), 1.2d), M_world.P_148((Val)("home"), 8.2d, (-7.6d), 7.1d), M_world.P_148((Val)("home"), 2d, 4d, 17d)), J.A(M_world.P_148((Val)("perch"), (-4d), 3d, 1.2d), M_world.P_148((Val)("main"), (-14d), 30d, 10.5d), M_world.P_148((Val)("main"), 2.5d, (-40d), 5d), M_world.P_148((Val)("main"), 24d, 12d, 8.5d), M_world.P_148((Val)("step2"), 0d, 0d, 1.3d), off_703("perch", (-15d), 1d, 2.5d), M_world.P_148((Val)("main"), (-26d), (-8d), 10d), M_world.P_148((Val)("main"), 18.5d, 31.5d, 1.2d)), J.A(M_world.P_148((Val)("ledge"), 3.4d, (-3d), 1.2d), M_world.P_148((Val)("mist"), 0d, 0d, 7.5d), off_703("mist", 10d, (-8d), 0.7d), M_world.P_148((Val)("mist"), 39d, 15d, 1.2d), J.M(J.M(J.Get(J.At(J.Get(G_691, N.seeds, ref S[3046]), 2d), N.pos, ref S[3047]), N.clone, ref S[3048]), N.setY, ref S[3049], (J.Yn(J.Get(J.At(J.Get(G_691, N.seeds, ref S[3050]), 2d), N.pos, ref S[3051]), ref S[3052]) + 15.5d)), off_703("mist", 2d, 51d, 2d), M_world.P_148((Val)("mist"), (-20d), 26d, 8.5d), M_world.P_148((Val)("mist"), 29d, (-27d), 1.2d)), J.A(M_world.P_148((Val)("gc2"), 3.5d, (-3d), 1.2d), off_703("gale", (-7d), (-9d), 17d), M_world.P_148((Val)("gale"), 24d, 8d, 9d), off_703("gale", 2d, (-19d), 21d), M_world.P_148((Val)("gc3"), (-3.4d), 2d, 1.2d), off_703("gale", (-49d), 4d, 2d), M_world.P_148((Val)("gale"), (-31d), 11d, 1.2d), M_world.P_148((Val)("gale"), 0d, 0d, 8.5d)), J.A(M_world.P_148((Val)("dusk"), (-35d), 12d, 1.2d), M_world.P_148((Val)("dusk"), 35d, (-13d), 1.2d), M_world.P_148((Val)("dusk"), (-13d), 33d, 1.2d), M_world.P_148((Val)("dusk"), 21d, 27d, 1.2d), M_world.P_148((Val)("dusk"), 0d, 33d, 9.5d), M_world.P_148((Val)("dusk"), 6d, (-36d), 7.5d), M_world.P_148((Val)("dusk"), (-36d), (-12d), 1.2d), off_703("dusk", 4d, 50d, 2d)), J.A(M_world.P_148((Val)("h2"), 3d, (-3.5d), 1.2d), M_world.P_148((Val)("h4"), (-3d), 3.5d, 1.2d), M_world.P_148((Val)("hush"), (-24d), (-9d), 1.2d), M_world.P_148((Val)("arena"), 0d, 0d, 11d), M_world.P_148((Val)("hush"), 30d, 2d, 1.2d), off_703("hush", 42d, (-6d), 2.5d), M_world.P_148((Val)("hush"), 14d, (-24d), 9d), M_world.P_148((Val)("arena"), 9d, 9d, 1.2d)));
_ = J.Set(J.At(J.Get(SP_704, N.mist, ref S[3055]), 2d), N.y, ref S[3056], ((J.Gn(G_691, N.MIST_Y, ref S[3054]) - 0.85d) + 1d));
_ = J.Set(G_691, N.sparks, ref S[3057], J.A());
{ Arr t239 = J.It(Lib.Object_keys(SP_704)); for (int it239 = 0; it239 < t239.n; it239++) { Val isle_862 = t239.a[it239];
{ _ = J.M(J.GetK(SP_704, isle_862), N.forEach, ref S[3058], J.F2((_156, q_863, i_864) => J.M(J.Get(G_691, N.sparks, ref S[3059]), N.push, ref S[3060], J.New((Val)Sparkling_54, J.Add(isle_862, i_864), isle_862, q_863, s_694))));
} } }
return default(Val);
}
}
}
