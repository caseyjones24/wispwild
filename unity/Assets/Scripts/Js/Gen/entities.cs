// Written by unity/tools/translate from src/entities.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_entities {
static readonly Site[] S = new Site[3117];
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
static readonly Lit L14 = new Lit(N.color, N.emissive, N.roughness, N.metalness, N.flatShading);
static readonly Lit L15 = new Lit(N.map, N.transparent, N.depthWrite, N.fog);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up, N.gravity);
static readonly Lit L17 = new Lit(N.color, N.life, N.size, N.drag, N.gravity);
static readonly Lit L18 = new Lit(N.color, N.flatShading);
static readonly Lit L19 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.bounce, N.bounceT);
static readonly Lit L20 = new Lit(N.map, N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L21 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L22 = new Lit(N.color, N.emissive, N.vertexColors, N.rim);
static readonly Lit L23 = new Lit(N.color, N.emissive, N.rim);
static readonly Lit L24 = new Lit(N.color, N.emissive, N.side, N.vertexColors);
static readonly Lit L25 = new Lit(N.color, N.emissive);
static readonly Lit L26 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L27 = new Lit(N.mesh, N.r, N.hit);
static readonly Lit L28 = new Lit(N.mesh, N.pos, N.vel, N.life);
static readonly Lit L29 = new Lit(N.color, N.vertexColors);
static readonly Lit L30 = new Lit(N.color, N.emissive, N.roughness, N.metalness);
static readonly Lit L31 = new Lit(N.value);
static readonly Lit L32 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L33 = new Lit(N.body, N.extra);
static readonly Lit L34 = new Lit(N.transparent, N.side, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L35 = new Lit(N.c, N.d, N.hot, N.k, N.op, N.flash, N.t, N.wob);
static readonly Lit L36 = new Lit(N.color, N.transparent, N.fog);
static readonly Lit L37 = new Lit(N.color, N.transparent, N.opacity, N.fog, N.depthWrite);
static readonly Lit L38 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.roughness, N.transparent, N.opacity, N.flatShading);
static readonly Lit L39 = new Lit(N.lx, N.lz);
static readonly Lit L40 = new Lit(N.x, N.z, N.r, N.@base, N.top, N.bottom, N.solid, N.cover);
static readonly Lit L41 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L42 = new Lit(N.x, N.z, N.y, N.obj, N.blades, N.spin, N.vent);
static readonly Lit L43 = new Lit(N.mist, N.gale, N.dusk, N.hush, N.cspout, N.craft, N.chollow);
static readonly Lit L44 = new Lit(N.color, N.side);
static readonly Lit L45 = new Lit(N.to, N.pos, N.obj, N.lid, N.glow);
static readonly Lit L46 = new Lit(N.home, N.main, N.mist, N.gale, N.dusk, N.hush);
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
public static readonly Cls Chime_50 = new Cls("Chime");
public static readonly Cls Vent_51 = new Cls("Vent");
public static readonly Cls Lantern_52 = new Cls("Lantern");
public static Val sparkTex_54;
public static readonly Cls Sparkling_55 = new Cls("Sparkling");
public static readonly Cls Spring_56 = new Cls("Spring");
public static readonly Cls SeedPod_57 = new Cls("SeedPod");
public static readonly Cls Bramble_58 = new Cls("Bramble");
public static Val gloomGeo_62;
public static Val eyeGeo_63;
public static Val sulkL_64;
public static Val sulkR_65;
public static Val footGeo_66;
public static Val iceGeo_67;
public static Val ice0_68;
public static readonly Cls Gloomling_70 = new Cls("Gloomling");
public static Val hornGeo_71;
public static Val shellLip_72;
public static Val shellG_73;
public static readonly Cls Gloomshell_75 = new Cls("Gloomshell");
public static Val wingBody_76;
public static Val wingG_77;
public static readonly Cls Gloomwing_78 = new Cls("Gloomwing");
public static Val orbGeo_79;
public static Val ringGeo_80;
public static readonly Cls Hush_81 = new Cls("Hush");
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
static Arr kept49;
static Arr kept50;
static Arr kept51;
static Arr kept52;
static Arr kept53;
static Arr kept54;
static Arr kept55;
static Arr kept56;
static Arr kept57;
static Arr kept58;
static Arr kept59;
static Arr kept60;
static Arr kept61;
static Arr kept62;
static Arr kept63;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_31 = default(Val); v3b_32 = default(Val); WISP_COL_33 = default(Val); beaconGeo_34 = default(Val); wispGeo_36 = default(Val); WISP_SKIN_39 = default(Val); WISP_SKIN2_40 = default(Val); eyeG_41 = default(Val); lookV_45 = default(Val); MOTE_CAP_47 = default(double); sparkTex_54 = default(Val); gloomGeo_62 = default(Val); eyeGeo_63 = default(Val); sulkL_64 = default(Val); sulkR_65 = default(Val); footGeo_66 = default(Val); iceGeo_67 = default(Val); ice0_68 = default(Val); hornGeo_71 = default(Val); shellLip_72 = default(Val); shellG_73 = default(Val); wingBody_76 = default(Val); wingG_77 = default(Val); orbGeo_79 = default(Val); ringGeo_80 = default(Val); daisGeo_84 = default(Val); gemGeo_85 = default(Val); steleGeo_86 = default(Val); glyphGeo_87 = default(Val); kq1_90 = default(Val); kq2_91 = default(Val); kq3_92 = default(Val); ke_93 = default(Val); kv_94 = default(Val); }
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
Chime_50.Setup(default(Val));
Chime_50.ctor = (Fn)J.F3(Chime_50_ctor).o;
Chime_50.Method(N.ring, J.F2(Chime_50_ring));
Chime_50.Method(N.kindle, J.F2(Chime_50_kindle));
Chime_50.Method(N.update, J.F2(Chime_50_update));
Chime_50.Getter(N.radius, J.F0(Chime_50_get_radius));
Vent_51.Setup(default(Val));
Vent_51.ctor = (Fn)J.F5(Vent_51_ctor).o;
Vent_51.Method(N.update, J.F2(Vent_51_update));
Lantern_52.Setup(default(Val));
Lantern_52.ctor = (Fn)J.F3(Lantern_52_ctor).o;
Lantern_52.Method(N.light, J.F2(Lantern_52_light));
Lantern_52.Method(N.kindle, J.F2(Lantern_52_kindle));
Lantern_52.Method(N.snuff, J.F0(Lantern_52_snuff));
Lantern_52.Method(N.update, J.F1(Lantern_52_update));
Lantern_52.Getter(N.radius, J.F0(Lantern_52_get_radius));
sparkTex_54 = Val.Null;
Sparkling_55.Setup(default(Val));
Sparkling_55.ctor = (Fn)J.F4(Sparkling_55_ctor).o;
Sparkling_55.Method(N.take, J.F0(Sparkling_55_take));
Sparkling_55.Method(N.update, J.F2(Sparkling_55_update));
Spring_56.Setup(default(Val));
Spring_56.ctor = (Fn)J.F3(Spring_56_ctor).o;
Spring_56.Method(N.wake, J.F2(Spring_56_wake));
Spring_56.Method(N.kindle, J.F2(Spring_56_kindle));
Spring_56.Method(N.snuff, J.F0(Spring_56_snuff));
Spring_56.Method(N.update, J.F2(Spring_56_update));
Spring_56.Getter(N.radius, J.F0(Spring_56_get_radius));
SeedPod_57.Setup(default(Val));
SeedPod_57.ctor = (Fn)J.F4(SeedPod_57_ctor).o;
SeedPod_57.Method(N.grow, J.F1(SeedPod_57_grow));
SeedPod_57.Method(N.update, J.F2(SeedPod_57_update));
Bramble_58.Setup(default(Val));
Bramble_58.ctor = (Fn)J.F4(Bramble_58_ctor).o;
Bramble_58.Method(N.ignite, J.F0(Bramble_58_ignite));
Bramble_58.Method(N.douse, J.F0(Bramble_58_douse));
Bramble_58.Method(N.update, J.F2(Bramble_58_update));
gloomGeo_62 = sootGeo_60(0.8d, J.A(J.A(1.2d, 0.18d, 0.62d, 0.62d), J.A(3.6d, 0.62d, 0.42d, 0.5d), J.A(5.6d, 0.6d, 0.46d, 0.5d), J.A(2.4d, 0.95d, 0.26d, 0.42d)), 0.82d);
eyeGeo_63 = (Val)new Three.SphereGeometry(0.13d, 12d, 9d);
sulkL_64 = sulkEye_61(0.17d, (Val)((-1d)), 0.25d, 0.45d);
sulkR_65 = sulkEye_61(0.17d, (Val)(1d), 0.25d, 0.45d);
footGeo_66 = J.M((Val)new Three.SphereGeometry(0.2d, 14d, 9d), N.scale, ref S[1225], 1d, 0.6d, 1.35d);
iceGeo_67 = (Val)new Three.IcosahedronGeometry(1.25d, 0d);
ice0_68 = Val.Null;
Gloomling_70.Setup(default(Val));
Gloomling_70.ctor = (Fn)J.F3(Gloomling_70_ctor).o;
Gloomling_70.Method(N.build, J.F1(Gloomling_70_build));
Gloomling_70.Method(N.blocks, J.F0(Gloomling_70_blocks));
Gloomling_70.Method(N.damage, J.F5(Gloomling_70_damage));
Gloomling_70.Method(N.freeze, J.F1(Gloomling_70_freeze));
Gloomling_70.Method(N.shatter, J.F1(Gloomling_70_shatter));
Gloomling_70.Method(N.die, J.F2(Gloomling_70_die));
Gloomling_70.Method(N.timers, J.F1(Gloomling_70_timers));
Gloomling_70.Method(N.fall, J.F2(Gloomling_70_fall));
Gloomling_70.Method(N.landed, J.F0(Gloomling_70_landed));
Gloomling_70.Method(N.update, J.F2(Gloomling_70_update));
Gloomling_70.Method(N.pose, J.F0(Gloomling_70_pose));
hornGeo_71 = J.C(J.F0((_61) => { Val g_430 = (Val)new Three.CylinderGeometry(0.012d, 0.17d, 0.62d, 14d, 8d);
Val p_431 = J.Get(J.Get(g_430, N.attributes, ref S[1542]), N.position, ref S[1543]);
{ double i_432 = 0d;
for (; (i_432 < J.N(J.Get(p_431, N.count, ref S[1545]))); i_432++) { { double t_433 = ((J.N(J.M(p_431, N.getY, ref S[1546], i_432)) / 0.62d) + 0.5d);
_ = J.M(p_431, N.setXYZ, ref S[1547], i_432, (J.N(J.M(p_431, N.getX, ref S[1548], i_432)) + ((t_433 * t_433) * 0.16d)), (J.N(J.M(p_431, N.getY, ref S[1549], i_432)) + 0.27d), J.M(p_431, N.getZ, ref S[1550], i_432));
} } }
_ = J.M(g_430, N.computeVertexNormals, ref S[1551]);
return g_430;
}));
shellLip_72 = (Val)new Three.TorusGeometry(0.95d, 0.085d, 10d, 36d);
shellG_73 = default(Val);
Gloomshell_75.Setup((Val)Gloomling_70);
Gloomshell_75.ctor = (Fn)J.F3(Gloomshell_75_ctor).o;
Gloomshell_75.Method(N.build, J.F1(Gloomshell_75_build));
Gloomshell_75.Method(N.blocks, J.F1(Gloomshell_75_blocks));
Gloomshell_75.Method(N.landed, J.F0(Gloomshell_75_landed));
Gloomshell_75.Method(N.update, J.F2(Gloomshell_75_update));
wingBody_76 = sootGeo_60(0.55d, J.A(J.A(0.15d, 0.62d, 0.5d, 0.42d), J.A(2.99d, 0.62d, 0.5d, 0.42d), J.A(1.57d, 2.4d, 0.2d, 0.5d)), 1d);
wingG_77 = J.C(J.F0((_67) => { Val g_464 = (Val)new Three.PlaneGeometry(1d, 1d, 24d, 7d);
Val p_465 = J.Get(J.Get(g_464, N.attributes, ref S[1632]), N.position, ref S[1633]);
Val c_466 = J.A();
{ double i_467 = 0d;
for (; (i_467 < J.N(J.Get(p_465, N.count, ref S[1635]))); i_467++) { { double u_468 = (J.N(J.M(p_465, N.getX, ref S[1636], i_467)) + 0.5d);
double t_469 = (0.5d - J.N(J.M(p_465, N.getY, ref S[1637], i_467)));
double f_470 = (u_468 * 3d);
double sc_471 = Math.Abs(Lib.Sin((f_470 * Math.PI)));
double front_472 = ((0.34d + (0.34d * Lib.Sin((u_468 * 2.2d)))) - ((0.62d * u_468) * u_468));
double back_473 = ((((-0.52d) - (0.14d * Lib.Sin((u_468 * 3.1d)))) + ((0.2d * sc_471) * (1d - (u_468 * 0.4d)))) + (0.5d * Math.Pow(u_468, 5d)));
double z_474 = (front_472 + ((back_473 - front_472) * t_469));
double bone_475 = Lib.Max(0d, (1d - Lib.Min((Math.Abs((f_470 - Lib.Round(f_470))) * 9d), (t_469 * 9d))));
_ = J.M(p_465, N.setXYZ, ref S[1638], i_467, (u_468 * 1.95d), (((0.32d * Lib.Sin((u_468 * 2.4d))) - (((0.12d * sc_471) * t_469) * (1d - u_468))) + (bone_475 * 0.02d)), z_474);
double q_476 = (0.35d + (0.65d * bone_475));
_ = J.M(c_466, N.push, ref S[1639], ((0.16d * q_476) + (0.14d * t_469)), ((0.1d * q_476) + (0.07d * t_469)), ((0.26d * q_476) + (0.3d * t_469)));
} } }
_ = J.M(g_464, N.setAttribute, ref S[1640], "color", (Val)new Three.Float32BufferAttribute(c_466, 3d));
_ = J.M(g_464, N.computeVertexNormals, ref S[1641]);
return g_464;
}));
Gloomwing_78.Setup((Val)Gloomling_70);
Gloomwing_78.ctor = (Fn)J.F3(Gloomwing_78_ctor).o;
Gloomwing_78.Method(N.build, J.F1(Gloomwing_78_build));
Gloomwing_78.Method(N.update, J.F2(Gloomwing_78_update));
Gloomwing_78.Method(N.pose, J.F0(Gloomwing_78_pose));
Gloomwing_78.Method(N.landed, J.F0(Gloomwing_78_landed));
Gloomwing_78.Method(N.damage, J.F5(Gloomwing_78_damage));
orbGeo_79 = (Val)new Three.SphereGeometry(0.5d, 8d, 6d);
ringGeo_80 = (Val)new Three.TorusGeometry(1d, 0.035d, 5d, 48d);
Hush_81.Setup((Val)Gloomling_70);
Hush_81.ctor = (Fn)J.F2(Hush_81_ctor).o;
Hush_81.Method(N.build, J.F1(Hush_81_build));
Hush_81.Method(N.freeze, J.F0(Hush_81_freeze));
Hush_81.Method(N.die, J.F0(Hush_81_die));
Hush_81.Method(N.damage, J.F3(Hush_81_damage));
Hush_81.Method(N.reset, J.F1(Hush_81_reset));
Hush_81.Method(N.clear, J.F0(Hush_81_clear));
Hush_81.Method(N.ringOut, J.F0(Hush_81_ringOut));
Hush_81.Method(N.update, J.F2(Hush_81_update));
daisGeo_84 = once_83(J.F0((_88) => { Val g_566 = (Val)new Three.RingGeometry(0.001d, 1d, 120d, 44d);
Val p_567 = J.Get(J.Get(g_566, N.attributes, ref S[2223]), N.position, ref S[2224]);
Val c_568 = J.A();
{ double i_569 = 0d;
for (; (i_569 < J.N(J.Get(p_567, N.count, ref S[2226]))); i_569++) { { double q_570 = Lib.Hypot(J.N(J.M(p_567, N.getX, ref S[2227], i_569)), J.N(J.M(p_567, N.getY, ref S[2228], i_569)));
double a_571 = Lib.Atan2(J.N(J.M(p_567, N.getY, ref S[2229], i_569)), J.N(J.M(p_567, N.getX, ref S[2230], i_569)));
double r_572 = (q_570 * 6.05d);
double y_573 = ((r_572 < 4.95d) ? 0.45d : ((r_572 < 5.15d) ? (0.45d - ((r_572 - 4.95d) * 0.9d)) : ((r_572 < 5.6d) ? 0.26d : (0.26d - ((r_572 - 5.6d) * 1.9d)))));
double seam_574 = 0d;
{ Arr t162 = (kept55 ??= J.It(J.A(1.5d, 3.05d, 3.75d, 4.95d))); for (int it162 = 0; it162 < t162.n; it162++) { Val e_579 = t162.a[it162];
{ _ = (seam_574 = Lib.Max(seam_574, (1d - (Math.Abs((r_572 - J.N(e_579))) / 0.09d))));
} } }
double n_575 = ((r_572 < 1.5d) ? 0d : ((r_572 < 3.05d) ? 9d : ((r_572 < 3.75d) ? 0d : ((r_572 < 5d) ? 18d : 24d))));
if (J.T(n_575)) { double u_580 = ((((a_571 / 6.2832d) * n_575) + 100.31d) % 1d);
double d_581 = (((Lib.Min(u_580, (1d - u_580)) / n_575) * 6.2832d) * r_572);
_ = (seam_574 = Lib.Max(seam_574, (1d - (d_581 / 0.07d))));
}
_ = (seam_574 = Lib.Max(0d, seam_574));
double w_576 = (J.T(n_575) ? Math.Floor((((a_571 / 6.2832d) * n_575) + 100.31d)) : 0d);
double tone_577 = (0.88d + (0.16d * Math.Abs(Lib.Sin(((w_576 * 12.9d) + n_575)))));
_ = (y_573 = (y_573 - (seam_574 * 0.05d)));
_ = J.M(p_567, N.setXYZ, ref S[2231], i_569, (Lib.Cos(a_571) * r_572), y_573, ((-Lib.Sin(a_571)) * r_572));
double t_578 = (tone_577 * (1d - (seam_574 * 0.5d)));
_ = J.M(c_568, N.push, ref S[2232], t_578, t_578, t_578);
} } }
_ = J.M(g_566, N.setAttribute, ref S[2233], "color", (Val)new Three.Float32BufferAttribute(c_568, 3d));
_ = J.M(g_566, N.computeVertexNormals, ref S[2234]);
return g_566;
}));
gemGeo_85 = once_83(J.F0((_89) => { double N_583 = default(double);
Val pos_584 = default(Val);
Val R_582 = J.A(J.A(0.001d, (-3.3d)), J.A(0.72d, (-1.5d)), J.A(1.42d, (-0.1d)), J.A(1.42d, 0.25d), J.A(0.95d, 1.7d), J.A(0.34d, 2.75d), J.A(0.001d, 3.1d));
N_583 = 7d;
pos_584 = J.A();
Val idx_585 = J.A();
_ = J.M(R_582, N.forEach, ref S[2235], J.F2((_90, p90_0, k_595) => { Val r_593 = J.At(p90_0, 0d);
Val y_594 = J.At(p90_0, 1d);
{ double i_596 = 0d;
for (; (i_596 < N_583); i_596++) { { double a_597 = (((i_596 + ((J.N(k_595) % 2d) * 0.5d)) / N_583) * 6.2832d);
double j_598 = (1d + (0.09d * Lib.Sin(((i_596 * 4.1d) + (J.N(k_595) * 2.3d)))));
_ = J.M(pos_584, N.push, ref S[2236], ((Lib.Cos(a_597) * J.N(r_593)) * j_598), J.Add(y_594, (Val)((0.12d * Lib.Sin(J.N(J.Add((Val)((i_596 * 2.7d)), k_595)))))), ((Lib.Sin(a_597) * J.N(r_593)) * j_598));
} } }
return default(Val);
}));
{ double k_599 = 0d;
for (; (k_599 < (J.Len(R_582) - 1d)); k_599++) { { { double i_600 = 0d;
for (; (i_600 < N_583); i_600++) { { double j_601 = ((i_600 + 1d) % N_583);
double a_602 = ((k_599 * N_583) + i_600);
double b_603 = ((k_599 * N_583) + j_601);
double c_604 = (a_602 + N_583);
double d_605 = (b_603 + N_583);
if (J.T((k_599 % 2d))) { _ = J.M(idx_585, N.push, ref S[2237], a_602, d_605, b_603, a_602, c_604, d_605);
} else { _ = J.M(idx_585, N.push, ref S[2238], a_602, c_604, b_603, b_603, c_604, d_605);
}
} } }
} } }
Val g_586 = (Val)new Three.BufferGeometry();
_ = J.M(g_586, N.setAttribute, ref S[2239], "position", (Val)new Three.Float32BufferAttribute(pos_584, 3d));
_ = J.M(g_586, N.setIndex, ref S[2240], idx_585);
Val f_587 = J.M(g_586, N.toNonIndexed, ref S[2241]);
Val P_588 = J.Get(J.Get(f_587, N.attributes, ref S[2242]), N.position, ref S[2243]);
Val A_589 = (Val)new Three.Vector3();
Val B_590 = (Val)new Three.Vector3();
Val C_591 = (Val)new Three.Vector3();
Val N1_592 = (Val)new Three.Vector3();
{ double i_606 = 0d;
for (; (i_606 < J.N(J.Get(P_588, N.count, ref S[2245]))); _ = (i_606 += 3d)) { { _ = J.M(A_589, N.fromBufferAttribute, ref S[2246], P_588, i_606);
_ = J.M(B_590, N.fromBufferAttribute, ref S[2247], P_588, (i_606 + 1d));
_ = J.M(C_591, N.fromBufferAttribute, ref S[2248], P_588, (i_606 + 2d));
_ = J.M(J.M(J.M(N1_592, N.copy, ref S[2249], B_590), N.sub, ref S[2250], A_589), N.cross, ref S[2251], J.M(J.M(v3_31, N.copy, ref S[2252], C_591), N.sub, ref S[2253], A_589));
if ((J.N(J.M(N1_592, N.dot, ref S[2258], J.M(J.M(J.M(v3_31, N.copy, ref S[2259], A_589), N.add, ref S[2260], B_590), N.add, ref S[2261], C_591))) < 0d)) { _ = J.M(P_588, N.setXYZ, ref S[2262], (i_606 + 1d), J.X(C_591, ref S[2263]), J.Y(C_591, ref S[2264]), J.Z(C_591, ref S[2265]));
_ = J.M(P_588, N.setXYZ, ref S[2266], (i_606 + 2d), J.X(B_590, ref S[2267]), J.Y(B_590, ref S[2268]), J.Z(B_590, ref S[2269]));
}
} } }
_ = J.M(f_587, N.computeVertexNormals, ref S[2270]);
return f_587;
}));
steleGeo_86 = once_83(J.F0((_91) => { Val g_607 = (Val)new Three.BoxGeometry(0.62d, 2.5d, 1.15d, 6d, 16d, 10d);
Val p_608 = J.Get(J.Get(g_607, N.attributes, ref S[2271]), N.position, ref S[2272]);
{ double i_609 = 0d;
for (; (i_609 < J.N(J.Get(p_608, N.count, ref S[2274]))); i_609++) { { double x_610 = J.N(J.M(p_608, N.getX, ref S[2275], i_609));
double y_611 = (J.N(J.M(p_608, N.getY, ref S[2276], i_609)) + 1.25d);
double z_612 = J.N(J.M(p_608, N.getZ, ref S[2277], i_609));
double t_613 = (y_611 / 2.5d);
double u_614 = (z_612 / 0.575d);
double w_615 = (1.12d - (0.22d * t_613));
double top_616 = ((2.62d - ((0.5d * u_614) * u_614)) + (0.12d * u_614));
_ = (y_611 = (Lib.Min(y_611, 1.7d) + ((Lib.Max(0d, (y_611 - 1.7d)) / 0.8d) * (top_616 - 1.7d))));
double k_617 = (Math.Pow(Lib.Max((Math.Abs(x_610) / 0.31d), 0d), 6d) * Math.Pow(Math.Abs(u_614), 6d));
_ = (x_610 = (x_610 * (w_615 * (1d - (k_617 * 0.22d)))));
_ = (z_612 = (z_612 * ((w_615 * (1d - (k_617 * 0.1d))) + (0.03d * Lib.Sin(((y_611 * 5d) + (x_610 * 3d)))))));
_ = J.M(p_608, N.setXYZ, ref S[2278], i_609, (x_610 + (0.02d * Lib.Sin(((y_611 * 4d) + (z_612 * 5d))))), y_611, z_612);
} } }
_ = J.M(g_607, N.computeVertexNormals, ref S[2279]);
return g_607;
}));
glyphGeo_87 = once_83(J.F1((_92, k_618) => { Val L_619 = J.GetK(J.A(J.M((Val)J.A0().AddAll(Lib.Array(15d)), N.map, ref S[2280], J.F2((_93, __626, i_627) => { double a_628 = ((J.N(i_627) / 14d) * Math.PI);
return J.A((Lib.Cos(a_628) * 0.2d), (1.25d + (Lib.Sin(a_628) * 0.2d)));
})), J.M((Val)J.A0().AddAll(Lib.Array(30d)), N.map, ref S[2281], J.F2((_94, __629, i_630) => { double a_631 = ((J.N(i_630) / 29d) * 11d);
double r_632 = (0.03d + ((J.N(i_630) / 29d) * 0.25d));
return J.A((Lib.Cos(a_631) * r_632), (1.45d + (Lib.Sin(a_631) * r_632)));
})), J.A(J.A(0d, 0.95d), J.A(0.02d, 1.2d), J.A(0d, 1.45d), J.A((-0.12d), 1.62d), J.A((-0.27d), 1.68d))), k_618);
Val M_620 = J.GetK(J.A(J.A(J.A((-0.3d), 1.22d), J.A(0d, 1.22d), J.A(0.3d, 1.22d)), J.A(J.A((-0.2d), 1d), J.A(0d, 0.98d), J.A(0.2d, 1d)), J.A(J.A(0d, 1.38d), J.A(0.12d, 1.56d), J.A(0.27d, 1.6d))), k_618);
Val X_621 = J.GetK(J.A(J.A(J.A(0d, 1.6d), J.A(0d, 1.68d), J.A(0d, 1.76d)), Val.Null, Val.Null), k_618);
Val o_622 = J.A();
{ Arr t163 = J.It(J.A(L_619, M_620, X_621)); for (int it163 = 0; it163 < t163.n; it163++) { Val l_633 = t163.a[it163];
{ if (J.T(l_633)) { { Arr t164 = (kept56 ??= J.It(J.A((-1d), 1d))); for (int it164 = 0; it164 < t164.n; it164++) { Val s_634 = t164.a[it164];
{ _ = J.M(o_622, N.push, ref S[2282], (Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(J.M(l_633, N.map, ref S[2283], J.F1((_95, p95_0) => { Val z_635 = J.At(p95_0, 0d);
Val y_636 = J.At(p95_0, 1d);
return (Val)new Three.Vector3((J.N(s_634) * (0.345d - (J.N(y_636) * 0.02d))), y_636, z_635); }))), 30d, 0.036d, 6d));
} } }
}
} } }
Val pos_623 = J.A();
Val idx_624 = J.A();
{ Arr t165 = J.It(o_622); for (int it165 = 0; it165 < t165.n; it165++) { Val g_637 = t165.a[it165];
{ double b_638 = (J.Len(pos_623) / 3d);
_ = J.MN(pos_623, N.push, ref S[2287], J.A0().AddAll(J.Get(J.Get(J.Get(g_637, N.attributes, ref S[2284]), N.position, ref S[2285]), N.array, ref S[2286])));
{ Arr t166 = J.It(J.Get(J.Get(g_637, N.index, ref S[2288]), N.array, ref S[2289])); for (int it166 = 0; it166 < t166.n; it166++) { Val i_639 = t166.a[it166];
{ _ = J.M(idx_624, N.push, ref S[2290], J.Add((Val)(b_638), i_639));
} } }
} } }
Val g_625 = (Val)new Three.BufferGeometry();
_ = J.M(g_625, N.setAttribute, ref S[2291], "position", (Val)new Three.Float32BufferAttribute(pos_623, 3d));
_ = J.M(g_625, N.setIndex, ref S[2292], idx_624);
return g_625;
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
{ Arr t7 = (kept49 ??= J.It(J.A((-1d), 1d))); for (int it7 = 0; it7 < t7.n; it7++) { Val s_166 = t7.a[it7];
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
_ = J.SetK(J.Get(self, N.lv, ref S[309]), i_203, M_world.levelAt_123(J.Xn(p_201, ref S[307]), J.Zn(p_201, ref S[308]), 40d));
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
double gy_216 = (M_world.groundAt_132(J.Xn(b_209, ref S[332]), J.Zn(b_209, ref S[333]), (J.Yn(b_209, ref S[334]) + 2d)) + 0.9d);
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
_ = J.M(M_world.colliders_141, N.push, ref S[441], J.O(L11, J.X(pos_220, ref S[442]), J.Z(pos_220, ref S[443]), 1d, (J.Yn(pos_220, ref S[444]) + 2.4d)));
return default(Val);
}
public static Val Brazier_49_light(Val self, Val G_230, Val p14_1) { Val quiet_231 = J.Def(p14_1) ? p14_1 : (Val)(false);
if (J.T(J.Get(self, N.lit, ref S[445]))) { return default(Val);
}
_ = J.Set(self, N.lit, ref S[446], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.coal, ref S[447]), N.material, ref S[448]), N.color, ref S[449]), N.set, ref S[450], 16762730d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[451]), N.material, ref S[452]), N.color, ref S[453]), N.set, ref S[454], 16756816d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[457]), N.material, ref S[458]), N.opacity, ref S[459], 0.22d);
if (!J.T(quiet_231)) { _ = M_audio.sfx_20((Val)("brazier"), 1d);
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
public static Val Chime_50_ctor(Val self, Val id_237, Val pos_238, Val scene_239) { _ = J.Set(self, N.id, ref S[510], id_237);
_ = J.Set(self, N.pos, ref S[512], J.M(pos_238, N.clone, ref S[511]));
_ = J.Set(self, N.lit, ref S[513], false);
_ = J.Set(self, N.t, ref S[514], 0d);
_ = J.Set(self, N.grow, ref S[515], 0d);
Val g_240 = (Val)new Three.Group();
_ = J.M(J.Get(g_240, N.position, ref S[516]), N.copy, ref S[517], pos_238);
Val wood_241 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 9068348d)));
{ Arr t59 = (kept50 ??= J.It(J.A((-1.1d), 1.1d))); for (int it59 = 0; it59 < t59.n; it59++) { Val sx_245 = t59.a[it59];
{ Val post_246 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.16d, 0.2d, 4.4d, 6d), wood_241);
_ = J.M(J.Get(post_246, N.position, ref S[518]), N.set, ref S[519], sx_245, 2.2d, 0d);
_ = J.Set(post_246, N.castShadow, ref S[520], true);
_ = J.M(g_240, N.add, ref S[521], post_246);
} } }
Val beam_242 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(3d, 0.28d, 0.34d), wood_241);
_ = J.Set(J.Get(beam_242, N.position, ref S[523]), N.y, ref S[524], 4.3d);
_ = J.Set(beam_242, N.castShadow, ref S[525], true);
_ = J.M(g_240, N.add, ref S[526], beam_242);
_ = J.Set(self, N.bellMat, ref S[527], M_shaders.shiny_9(J.O(L14, 9402954d, 0d, 0.4d, 0.3d, true)));
_ = M_shaders.patchLit_16(J.Get(self, N.bellMat, ref S[528]));
_ = J.Set(self, N.bell, ref S[529], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.bell, ref S[532]), N.position, ref S[533]), N.y, ref S[534], 4.1d);
Val body_243 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.45d, 0.85d, 1.3d, 9d), J.Get(self, N.bellMat, ref S[535]));
_ = J.Set(J.Get(body_243, N.position, ref S[537]), N.y, ref S[538], (-1.1d));
_ = J.Set(body_243, N.castShadow, ref S[539], true);
_ = J.M(J.Get(self, N.bell, ref S[540]), N.add, ref S[541], body_243);
Val clap_244 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.2d, 6d, 5d), J.Get(self, N.bellMat, ref S[542]));
_ = J.Set(J.Get(clap_244, N.position, ref S[544]), N.y, ref S[545], (-1.85d));
_ = J.M(J.Get(self, N.bell, ref S[546]), N.add, ref S[547], clap_244);
_ = J.M(g_240, N.add, ref S[548], J.Get(self, N.bell, ref S[549]));
_ = J.Set(self, N.halo, ref S[550], M_fx.glowSprite_24((Val)(12580095d), 0.01d, 0.4d));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[553]), N.position, ref S[554]), N.y, ref S[555], 3d);
_ = J.M(g_240, N.add, ref S[556], J.Get(self, N.halo, ref S[557]));
_ = J.Set(self, N.beacon, ref S[558], beacon_35(12568806d));
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[561]), N.position, ref S[562]), N.y, ref S[563], 4.6d);
_ = J.M(g_240, N.add, ref S[564], J.Get(self, N.beacon, ref S[565]));
_ = J.M(scene_239, N.add, ref S[566], g_240);
_ = J.Set(self, N.obj, ref S[567], g_240);
_ = J.Set(self, N.top, ref S[571], J.M(J.M(pos_238, N.clone, ref S[568]), N.setY, ref S[569], (J.Yn(pos_238, ref S[570]) + 2.9d)));
return default(Val);
}
public static Val Chime_50_ring(Val self, Val G_247, Val p20_1) { Val quiet_248 = J.Def(p20_1) ? p20_1 : (Val)(false);
if (J.T(J.Get(self, N.lit, ref S[572]))) { return (Val)(false);
}
_ = J.Set(self, N.lit, ref S[573], true);
_ = J.M(J.Get(J.Get(self, N.bellMat, ref S[574]), N.color, ref S[575]), N.set, ref S[576], 16767370d);
_ = J.M(J.Get(J.Get(self, N.bellMat, ref S[577]), N.emissive, ref S[578]), N.set, ref S[579], 6965776d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[580]), N.material, ref S[581]), N.color, ref S[582]), N.set, ref S[583], 12580095d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[586]), N.material, ref S[587]), N.opacity, ref S[588], 0.22d);
if (!J.T(quiet_248)) { _ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[589]), J.O(L12, 50d, 14678783d, 8d, 1.2d, 0.45d, 2d));
_ = J.M(G_247, N.onLamp, ref S[590], self);
} else { _ = J.Set(self, N.grow, ref S[591], 1d);
}
return (Val)(true);
}
public static Val Chime_50_kindle(Val self, Val G_249, Val q_250) { return J.M(self, N.ring, ref S[592], G_249, q_250);
}
public static Val Chime_50_update(Val self, Val dt_251, Val G_252) { _ = J.Set(self, N.t, ref S[594], J.Add(J.Get(self, N.t, ref S[593]), dt_251));
_ = J.Set(J.Get(J.Get(self, N.bell, ref S[600]), N.rotation, ref S[601]), N.z, ref S[602], (J.T(J.Get(self, N.lit, ref S[597])) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[598])) * 3.2d)) * 0.32d) : (Lib.Sin((J.N(J.Get(self, N.t, ref S[599])) * 0.8d)) * 0.04d)));
if (!J.T(J.Get(self, N.lit, ref S[603]))) { return default(Val);
}
_ = J.Set(self, N.grow, ref S[605], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[604]), (Val)((J.N(dt_251) * 0.45d))))));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[606]), N.scale, ref S[607]), N.setScalar, ref S[608], (9d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[609])) * 3d)) * 0.8d)));
if ((Lib.Random() < (J.N(dt_251) * 5d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[610], (J.Xn(J.Get(self, N.top, ref S[611]), ref S[612]) + (Lib.Random() - 0.5d)), J.Y(J.Get(self, N.top, ref S[613]), ref S[614]), (J.Zn(J.Get(self, N.top, ref S[615]), ref S[616]) + (Lib.Random() - 0.5d))), J.O(L6, ((Lib.Random() - 0.5d) * 2d), 1.5d, ((Lib.Random() - 0.5d) * 2d)), J.O(L13, 14678783d, 1.4d, 0.3d, 0.4d));
}
return default(Val);
}
public static Val Chime_50_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[617])) ? (17d * (1d - Lib.Pow((1d - J.N(J.Get(self, N.grow, ref S[618]))), 3d))) : 0d));
}
public static Val Vent_51_ctor(Val self, Val pos_253, Val height_254, Val scene_255, Val p24_3, Val p24_4) { Val always_256 = J.Def(p24_3) ? p24_3 : (Val)(true);
Val hot_257 = J.Def(p24_4) ? p24_4 : (Val)(false);
_ = J.Set(self, N.pos, ref S[620], J.M(pos_253, N.clone, ref S[619]));
_ = J.Set(self, N.h, ref S[621], height_254);
_ = J.Set(self, N.always, ref S[622], always_256);
_ = J.Set(self, N.timer, ref S[623], 0d);
_ = J.Set(self, N.on, ref S[624], always_256);
_ = J.Set(self, N.hot, ref S[625], hot_257);
Val ring_258 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(2.3d, 0.35d, 6d, 14d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, (J.T(hot_257) ? 3814464d : 9209748d)))));
if (J.T(hot_257)) { Val core_259 = (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(2d, 14d), N.rotateX, ref S[626], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L10, (Val)new Three.Color(1.6d, 0.55d, 0.18d))));
_ = J.Set(J.Tmp(out Val t68, J.M(J.Get(core_259, N.position, ref S[627]), N.copy, ref S[628], pos_253)), N.y, ref S[630], (J.Yn(t68, ref S[629]) + 0.12d));
_ = J.M(scene_255, N.add, ref S[631], core_259);
}
_ = J.Set(J.Get(ring_258, N.rotation, ref S[633]), N.x, ref S[634], (Math.PI / 2d));
_ = J.Set(J.Tmp(out Val t70, J.M(J.Get(ring_258, N.position, ref S[635]), N.copy, ref S[636], pos_253)), N.y, ref S[638], (J.Yn(t70, ref S[637]) + 0.2d));
_ = J.Set(ring_258, N.receiveShadow, ref S[639], true);
_ = J.M(scene_255, N.add, ref S[640], ring_258);
return default(Val);
}
public static Val Vent_51_update(Val self, Val dt_260, Val G_261) { if (!J.T(J.Get(self, N.always, ref S[641]))) { _ = J.Set(self, N.timer, ref S[643], Lib.Max(0d, (J.Gn(self, N.timer, ref S[642]) - J.N(dt_260))));
_ = J.Set(self, N.on, ref S[646], (J.Gn(self, N.timer, ref S[645]) > 0d));
}
Val p_262 = J.Get(self, N.pos, ref S[647]);
Val pl_263 = J.Get(G_261, N.player, ref S[648]);
bool near_264 = (Lib.Hypot((J.Xn(J.Get(pl_263, N.pos, ref S[655]), ref S[656]) - J.Xn(p_262, ref S[657])), (J.Zn(J.Get(pl_263, N.pos, ref S[658]), ref S[659]) - J.Zn(p_262, ref S[660]))) < 70d);
if (!J.T(J.Get(self, N.on, ref S[661]))) { if ((near_264 && (Lib.Random() < (J.N(dt_260) * 3d)))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[662], (J.Xn(p_262, ref S[663]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_262, ref S[664]) + 0.3d), (J.Zn(p_262, ref S[665]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, 0.8d, 0d), J.O(L7, 10134712d, 0.8d, 0.2d));
}
return default(Val);
}
if (near_264) { { double k_265 = 0d;
for (; (k_265 < 2d); k_265++) { { double a_266 = (Lib.Random() * 6.283d);
double r_267 = (Lib.Random() * 2.2d);
_ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[666], (J.Xn(p_262, ref S[667]) + (Lib.Cos(a_266) * r_267)), (J.Yn(p_262, ref S[668]) + (Lib.Random() * J.N(J.Get(self, N.h, ref S[669])))), (J.Zn(p_262, ref S[670]) + (Lib.Sin(a_266) * r_267))), J.O(L6, ((-Lib.Sin(a_266)) * 1.5d), (9d + (Lib.Random() * 5d)), (Lib.Cos(a_266) * 1.5d)), J.O(L13, (J.T(J.Get(self, N.hot, ref S[671])) ? ((Lib.Random() < 0.5d) ? 16751178d : 16765066d) : 14678783d), 0.7d, 0.32d, 0.3d));
} } }
}
if ((((Lib.Hypot((J.Xn(J.Get(pl_263, N.pos, ref S[678]), ref S[679]) - J.Xn(p_262, ref S[680])), (J.Zn(J.Get(pl_263, N.pos, ref S[681]), ref S[682]) - J.Zn(p_262, ref S[683]))) < 2.9d) && (J.Yn(J.Get(pl_263, N.pos, ref S[687]), ref S[688]) > (J.Yn(p_262, ref S[689]) - 1d))) && (J.Yn(J.Get(pl_263, N.pos, ref S[694]), ref S[695]) < J.N(J.Add(J.Y(p_262, ref S[696]), J.Get(self, N.h, ref S[697])))))) { _ = J.Set(pl_263, N.lift, ref S[699], Lib.Max(J.N(J.Get(pl_263, N.lift, ref S[698])), 14d));
if (J.T(J.Get(pl_263, N.grounded, ref S[700]))) { _ = J.Set(J.Get(pl_263, N.vel, ref S[702]), N.y, ref S[703], 9d);
_ = J.Set(pl_263, N.grounded, ref S[704], false);
_ = J.Set(pl_263, N.standingOn, ref S[705], Val.Null);
}
_ = J.Set(pl_263, N.launched, ref S[706], true);
}
return default(Val);
}
public static Val Lantern_52_ctor(Val self, Val id_268, Val pos_269, Val scene_270) { _ = J.Set(self, N.id, ref S[707], id_268);
_ = J.Set(self, N.minor, ref S[708], true);
_ = J.Set(self, N.pos, ref S[710], J.M(pos_269, N.clone, ref S[709]));
_ = J.Set(self, N.lit, ref S[711], false);
_ = J.Set(self, N.life, ref S[712], 0d);
_ = J.Set(self, N.grow, ref S[713], 0d);
_ = J.Set(self, N.t, ref S[714], (Lib.Random() * 9d));
Val g_271 = (Val)new Three.Group();
_ = J.M(J.Get(g_271, N.position, ref S[715]), N.copy, ref S[716], pos_269);
Val iron_272 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 4867672d)));
Val post_273 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.12d, 0.18d, 2.6d, 6d), iron_272);
_ = J.Set(J.Get(post_273, N.position, ref S[718]), N.y, ref S[719], 1.3d);
_ = J.Set(post_273, N.castShadow, ref S[720], true);
_ = J.M(g_271, N.add, ref S[721], post_273);
_ = J.Set(self, N.glass, ref S[722], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.6d, 0.75d, 0.6d), (Val)new Three.MeshBasicMaterial(J.O(L10, 1907494d))));
_ = J.Set(J.Get(J.Get(self, N.glass, ref S[725]), N.position, ref S[726]), N.y, ref S[727], 2.9d);
_ = J.M(g_271, N.add, ref S[728], J.Get(self, N.glass, ref S[729]));
Val cap_274 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.55d, 0.4d, 4d), iron_272);
_ = J.Set(J.Get(cap_274, N.position, ref S[731]), N.y, ref S[732], 3.45d);
_ = J.Set(J.Get(cap_274, N.rotation, ref S[734]), N.y, ref S[735], (Math.PI / 4d));
_ = J.M(g_271, N.add, ref S[736], cap_274);
_ = J.Set(self, N.halo, ref S[737], M_fx.glowSprite_24((Val)(16756816d), 0.01d, 0.55d));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[740]), N.position, ref S[741]), N.y, ref S[742], 2.9d);
_ = J.M(g_271, N.add, ref S[743], J.Get(self, N.halo, ref S[744]));
_ = J.M(scene_270, N.add, ref S[745], g_271);
_ = J.Set(self, N.obj, ref S[746], g_271);
_ = J.Set(self, N.top, ref S[750], J.M(J.M(pos_269, N.clone, ref S[747]), N.setY, ref S[748], (J.Yn(pos_269, ref S[749]) + 2.9d)));
_ = J.M(M_world.colliders_141, N.push, ref S[751], J.O(L11, J.X(pos_269, ref S[752]), J.Z(pos_269, ref S[753]), 0.35d, (J.Yn(pos_269, ref S[754]) + 3.4d)));
return default(Val);
}
public static Val Lantern_52_light(Val self, Val G_275, Val p27_1) { Val quiet_276 = J.Def(p27_1) ? p27_1 : (Val)(false);
Val was_277 = J.Get(self, N.lit, ref S[755]);
_ = J.Set(self, N.lit, ref S[756], true);
_ = J.Set(self, N.life, ref S[757], 34d);
_ = J.M(J.Get(J.Get(J.Get(self, N.glass, ref S[758]), N.material, ref S[759]), N.color, ref S[760]), N.set, ref S[761], 16765562d);
if ((!J.T(was_277) && !J.T(quiet_276))) { _ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[762]), J.O(L9, 16d, 16756832d, 4d, 0.6d, 0.4d));
_ = J.M(G_275, N.hintOnce, ref S[763], "lantern", "Lanterns burn down after a while. Light the next one before the dark closes in.", 8d);
}
return default(Val);
}
public static Val Lantern_52_kindle(Val self, Val G_278, Val q_279) { _ = J.M(self, N.light, ref S[764], G_278, q_279);
return default(Val);
}
public static Val Lantern_52_snuff(Val self) { _ = J.Set(self, N.lit, ref S[765], false);
_ = J.Set(self, N.grow, ref S[766], 0d);
_ = J.M(J.Get(J.Get(J.Get(self, N.glass, ref S[767]), N.material, ref S[768]), N.color, ref S[769]), N.set, ref S[770], 1907494d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[771]), N.scale, ref S[772]), N.setScalar, ref S[773], 0.01d);
return default(Val);
}
public static Val Lantern_52_update(Val self, Val dt_280) { if ((J.T(J.Get(self, N.eternal, ref S[774])) && !J.T(J.Get(self, N.lit, ref S[775])))) { _ = J.M(self, N.light, ref S[776], Val.Null, true);
}
if (!J.T(J.Get(self, N.lit, ref S[777]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[779], J.Add(J.Get(self, N.t, ref S[778]), dt_280));
_ = J.Set(self, N.life, ref S[782], (J.Gn(self, N.life, ref S[780]) - J.N((J.T(J.Get(self, N.eternal, ref S[781])) ? (Val)(0d) : dt_280))));
_ = J.Set(self, N.grow, ref S[784], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[783]), (Val)((J.N(dt_280) * 1.2d))))));
bool low_281 = (J.Gn(self, N.life, ref S[786]) < 7d);
double f_282 = (low_281 ? (0.55d + (0.45d * Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[787])) * 9d))))) : 1d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[788]), N.scale, ref S[789]), N.setScalar, ref S[790], ((6d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[791])) * 4d)) * 0.4d)) * f_282));
_ = J.M(J.Get(J.Get(J.Get(self, N.glass, ref S[792]), N.material, ref S[793]), N.color, ref S[794]), N.setHex, ref S[795], ((low_281 && (f_282 < 0.75d)) ? 11565626d : 16765562d));
if ((J.Gn(self, N.life, ref S[797]) <= 0d)) { _ = J.M(self, N.snuff, ref S[798]);
}
return default(Val);
}
public static Val Lantern_52_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[799])) ? ((10.5d * J.N(J.Get(self, N.grow, ref S[800]))) * ((J.Gn(self, N.life, ref S[802]) < 4d) ? (0.5d + (J.Gn(self, N.life, ref S[803]) / 8d)) : 1d)) : 0d));
}
public static Val Sparkling_55_ctor(Val self, Val id_288, Val isle_289, Val pos_290, Val scene_291) { _ = J.Set(self, N.id, ref S[804], id_288);
_ = J.Set(self, N.isle, ref S[805], isle_289);
_ = J.Set(self, N.pos, ref S[807], J.M(pos_290, N.clone, ref S[806]));
_ = J.Set(self, N.taken, ref S[808], false);
_ = J.Set(self, N.t, ref S[809], (Lib.Random() * 9d));
_ = J.Set(self, N.tw, ref S[810], (Lib.Random() * 2d));
_ = J.Set(self, N.obj, ref S[811], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.obj, ref S[812]), N.position, ref S[813]), N.copy, ref S[814], pos_290);
_ = J.M(J.Get(self, N.obj, ref S[815]), N.add, ref S[816], M_fx.glowSprite_24((Val)(16759008d), 2.2d, 0.8d));
Val face_292 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L15, (J.T(out Val t77, sparkTex_54) ? t77 : (sparkTex_54 = sparkTexture_53())), true, false, false)));
_ = J.M(J.Get(face_292, N.scale, ref S[817]), N.setScalar, ref S[818], 0.5d);
_ = J.Set(face_292, N.renderOrder, ref S[819], 21d);
_ = J.M(J.Get(self, N.obj, ref S[820]), N.add, ref S[821], face_292);
_ = J.M(scene_291, N.add, ref S[822], J.Get(self, N.obj, ref S[823]));
return default(Val);
}
public static Val Sparkling_55_take(Val self) { _ = J.Set(self, N.taken, ref S[824], true);
_ = J.Set(J.Get(self, N.obj, ref S[826]), N.visible, ref S[827], false);
return default(Val);
}
public static Val Sparkling_55_update(Val self, Val dt_293, Val G_294) { if (J.T(J.Get(self, N.taken, ref S[828]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[830], J.Add(J.Get(self, N.t, ref S[829]), dt_293));
Val p_295 = J.Get(J.Get(self, N.obj, ref S[831]), N.position, ref S[832]);
_ = J.Set(p_295, N.y, ref S[836], (J.Yn(J.Get(self, N.pos, ref S[833]), ref S[834]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[835])) * 2.1d)) * 0.25d)));
_ = J.Set(p_295, N.x, ref S[840], (J.Xn(J.Get(self, N.pos, ref S[837]), ref S[838]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[839])) * 0.9d)) * 0.3d)));
Val pl_296 = J.Get(J.Get(G_294, N.player, ref S[841]), N.pos, ref S[842]);
double d_297 = Lib.Hypot((J.Xn(pl_296, ref S[843]) - J.Xn(p_295, ref S[844])), ((J.Yn(pl_296, ref S[845]) + 1d) - J.Yn(p_295, ref S[846])), (J.Zn(pl_296, ref S[847]) - J.Zn(p_295, ref S[848])));
if ((d_297 < 1.9d)) { _ = J.M(G_294, N.onSpark, ref S[849], self);
return default(Val);
}
if ((d_297 < 22d)) { if ((Lib.Random() < (J.N(dt_293) * 6d))) { _ = M_fx.spawn_19(p_295, J.O(L6, (Lib.Random() - 0.5d), 0.8d, (Lib.Random() - 0.5d)), J.O(L7, 16763110d, 0.8d, 0.2d));
}
if ((J.Set(self, N.tw, ref S[853], (J.Gn(self, N.tw, ref S[852]) - J.N(dt_293))) <= 0d)) { _ = J.Set(self, N.tw, ref S[854], (1.2d + (d_297 * 0.12d)));
_ = M_audio.sfx_20((Val)("twinkle"), (1d - (d_297 / 22d)));
}
}
return default(Val);
}
public static Val Spring_56_ctor(Val self, Val id_298, Val pos_299, Val scene_300) { _ = J.Set(self, N.id, ref S[855], id_298);
_ = J.Set(self, N.pos, ref S[857], J.M(pos_299, N.clone, ref S[856]));
_ = J.Set(self, N.lit, ref S[858], false);
_ = J.Set(self, N.t, ref S[859], 0d);
_ = J.Set(self, N.grow, ref S[860], 0d);
Val g_301 = (Val)new Three.Group();
_ = J.M(J.Get(g_301, N.position, ref S[861]), N.copy, ref S[862], pos_299);
Val stone_302 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 9209748d)));
Val rim_303 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.5d, 0.42d, 7d, 14d), stone_302);
_ = J.Set(J.Get(rim_303, N.rotation, ref S[864]), N.x, ref S[865], (Math.PI / 2d));
_ = J.Set(J.Get(rim_303, N.position, ref S[867]), N.y, ref S[868], 0.4d);
_ = J.Set(rim_303, N.castShadow, ref S[869], true);
_ = J.Set(rim_303, N.receiveShadow, ref S[870], true);
_ = J.M(g_301, N.add, ref S[871], rim_303);
_ = J.Set(self, N.pool, ref S[872], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.45d, 1.45d, 0.3d, 14d), (Val)new Three.MeshBasicMaterial(J.O(L10, 2302510d))));
_ = J.Set(J.Get(J.Get(self, N.pool, ref S[875]), N.position, ref S[876]), N.y, ref S[877], 0.3d);
_ = J.M(g_301, N.add, ref S[878], J.Get(self, N.pool, ref S[879]));
Val spout_304 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.28d, 0.42d, 1.5d, 7d), stone_302);
_ = J.Set(J.Get(spout_304, N.position, ref S[881]), N.y, ref S[882], 0.9d);
_ = J.Set(spout_304, N.castShadow, ref S[883], true);
_ = J.M(g_301, N.add, ref S[884], spout_304);
_ = J.Set(self, N.halo, ref S[885], M_fx.glowSprite_24((Val)(5938431d), 0.01d, 0.4d));
_ = J.Set(J.Get(J.Get(self, N.halo, ref S[888]), N.position, ref S[889]), N.y, ref S[890], 2d);
_ = J.M(g_301, N.add, ref S[891], J.Get(self, N.halo, ref S[892]));
_ = J.Set(self, N.beacon, ref S[893], beacon_35(12568806d));
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[896]), N.position, ref S[897]), N.y, ref S[898], 2d);
_ = J.M(g_301, N.add, ref S[899], J.Get(self, N.beacon, ref S[900]));
_ = J.M(scene_300, N.add, ref S[901], g_301);
_ = J.Set(self, N.obj, ref S[902], g_301);
_ = J.Set(self, N.top, ref S[906], J.M(J.M(pos_299, N.clone, ref S[903]), N.setY, ref S[904], (J.Yn(pos_299, ref S[905]) + 1.2d)));
_ = J.M(M_world.colliders_141, N.push, ref S[907], J.O(L11, J.X(pos_299, ref S[908]), J.Z(pos_299, ref S[909]), 1.7d, (J.Yn(pos_299, ref S[910]) + 0.9d)));
return default(Val);
}
public static Val Spring_56_wake(Val self, Val G_305, Val p36_1) { Val quiet_306 = J.Def(p36_1) ? p36_1 : (Val)(false);
if (J.T(J.Get(self, N.lit, ref S[911]))) { return (Val)(false);
}
if ((!J.T(quiet_306) && J.T(J.M(J.Get(G_305, N.brambles, ref S[912]), N.some, ref S[913], J.F1((_37, b_307) => (Val)((!J.Eq(J.Get(b_307, N.state, ref S[914]), (Val)(2d)) && (Lib.Hypot((J.Xn(J.Get(b_307, N.pos, ref S[923]), ref S[924]) - J.Xn(J.Get(self, N.pos, ref S[925]), ref S[926])), (J.Zn(J.Get(b_307, N.pos, ref S[927]), ref S[928]) - J.Zn(J.Get(self, N.pos, ref S[929]), ref S[930]))) < 3.4d)))))))) { _ = J.M(G_305, N.hintOnce, ref S[931], "choked", "Thorns are choking this spring. Burn them first, then bring water.");
_ = M_fx.burst_22(J.Get(self, N.top, ref S[932]), J.O(L9, 10d, 9419007d, 3d, 0.5d, 0.35d));
return (Val)(false);
}
_ = J.Set(self, N.lit, ref S[933], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.pool, ref S[934]), N.material, ref S[935]), N.color, ref S[936]), N.set, ref S[937], 8376575d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[938]), N.material, ref S[939]), N.color, ref S[940]), N.set, ref S[941], 6994175d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[944]), N.material, ref S[945]), N.opacity, ref S[946], 0.22d);
if (!J.T(quiet_306)) { _ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[947]), J.O(L16, 60d, 9425151d, 9d, 1.2d, 0.5d, 5d, 14d));
_ = J.M(G_305, N.onSpring, ref S[948], self);
} else { _ = J.Set(self, N.grow, ref S[949], 1d);
}
return (Val)(true);
}
public static Val Spring_56_kindle(Val self, Val G_308, Val q_309) { return J.M(self, N.wake, ref S[950], G_308, q_309);
}
public static Val Spring_56_snuff(Val self) { if (!J.T(J.Get(self, N.lit, ref S[951]))) { return default(Val);
}
_ = J.Set(self, N.lit, ref S[952], false);
_ = J.Set(self, N.grow, ref S[953], 0d);
_ = J.M(J.Get(J.Get(J.Get(self, N.pool, ref S[954]), N.material, ref S[955]), N.color, ref S[956]), N.set, ref S[957], 2302510d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[958]), N.scale, ref S[959]), N.setScalar, ref S[960], 0.01d);
_ = J.M(J.Get(J.Get(J.Get(self, N.beacon, ref S[961]), N.material, ref S[962]), N.color, ref S[963]), N.set, ref S[964], 12568806d);
_ = J.Set(J.Get(J.Get(self, N.beacon, ref S[967]), N.material, ref S[968]), N.opacity, ref S[969], 0.1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[970]), J.O(L12, 20d, 9079450d, 3d, 0.8d, 0.5d, 2d));
return default(Val);
}
public static Val Spring_56_update(Val self, Val dt_310, Val G_311) { if (!J.T(J.Get(self, N.lit, ref S[971]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[973], J.Add(J.Get(self, N.t, ref S[972]), dt_310));
_ = J.Set(self, N.grow, ref S[975], Lib.Min(1d, J.N(J.Add(J.Get(self, N.grow, ref S[974]), (Val)((J.N(dt_310) * 0.45d))))));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[976]), N.scale, ref S[977]), N.setScalar, ref S[978], (9d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[979])) * 3d)) * 0.8d)));
{ double k_312 = 0d;
for (; (k_312 < 2d); k_312++) { { if ((Lib.Random() < (J.N(dt_310) * 40d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[980], J.X(J.Get(self, N.top, ref S[981]), ref S[982]), (J.Yn(J.Get(self, N.top, ref S[983]), ref S[984]) + 0.4d), J.Z(J.Get(self, N.top, ref S[985]), ref S[986])), J.O(L6, ((Lib.Random() - 0.5d) * 2.6d), (6d + (Lib.Random() * 2.5d)), ((Lib.Random() - 0.5d) * 2.6d)), J.O(L17, ((Lib.Random() < 0.5d) ? 9425151d : 15268095d), 0.95d, 0.4d, 0.3d, 15d));
}
} } }
return default(Val);
}
public static Val Spring_56_get_radius(Val self) { return (Val)((J.T(J.Get(self, N.lit, ref S[987])) ? (17d * (1d - Lib.Pow((1d - J.N(J.Get(self, N.grow, ref S[988]))), 3d))) : 0d));
}
public static Val SeedPod_57_ctor(Val self, Val pos_313, Val height_314, Val scene_315, Val p42_3) { Val bounce_316 = J.Def(p42_3) ? p42_3 : (Val)(17d);
_ = J.Set(self, N.bounce, ref S[989], bounce_316);
_ = J.Set(self, N.big, ref S[990], (J.N(bounce_316) > 20d));
_ = J.Set(self, N.pos, ref S[992], J.M(pos_313, N.clone, ref S[991]));
_ = J.Set(self, N.h, ref S[993], height_314);
_ = J.Set(self, N.grown, ref S[994], false);
_ = J.Set(self, N.t, ref S[995], 0d);
_ = J.Set(self, N.scene, ref S[996], scene_315);
_ = J.Set(self, N.plat, ref S[997], Val.Null);
_ = J.Set(self, N.bulb, ref S[998], (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.55d, 8d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 8018490d, true)))));
_ = J.M(J.M(J.Get(J.Get(self, N.bulb, ref S[999]), N.scale, ref S[1000]), N.set, ref S[1001], 1d, 1.3d, 1d), N.multiplyScalar, ref S[1002], (J.T(J.Get(self, N.big, ref S[1003])) ? 1.5d : 1d));
_ = J.Set(J.Tmp(out Val t88, J.M(J.Get(J.Get(self, N.bulb, ref S[1004]), N.position, ref S[1005]), N.copy, ref S[1006], pos_313)), N.y, ref S[1008], (J.Yn(t88, ref S[1007]) + 0.5d));
_ = J.Set(J.Get(self, N.bulb, ref S[1010]), N.castShadow, ref S[1011], true);
_ = J.M(scene_315, N.add, ref S[1012], J.Get(self, N.bulb, ref S[1013]));
_ = J.Set(self, N.tip, ref S[1014], (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.22d, 0.6d, 5d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 7323482d)))));
_ = J.Set(J.Tmp(out Val t90, J.M(J.Get(J.Get(self, N.tip, ref S[1015]), N.position, ref S[1016]), N.copy, ref S[1017], pos_313)), N.y, ref S[1019], (J.Yn(t90, ref S[1018]) + 1.4d));
_ = J.M(scene_315, N.add, ref S[1020], J.Get(self, N.tip, ref S[1021]));
return default(Val);
}
public static Val SeedPod_57_grow(Val self, Val G_317) { if (J.T(J.Get(self, N.grown, ref S[1022]))) { return (Val)(false);
}
_ = J.Set(self, N.grown, ref S[1023], true);
_ = J.Set(J.Get(self, N.bulb, ref S[1025]), N.visible, ref S[1026], false);
_ = J.Set(J.Get(self, N.tip, ref S[1028]), N.visible, ref S[1029], false);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
Val stalkG_318 = (Val)new Three.CylinderGeometry(0.22d, 0.34d, 1d, 6d);
_ = J.M(stalkG_318, N.translate, ref S[1030], 0d, 0.5d, 0d);
_ = J.Set(self, N.stalk, ref S[1031], (Val)new Three.Mesh(stalkG_318, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 5216842d)))));
_ = J.M(J.Get(J.Get(self, N.stalk, ref S[1032]), N.position, ref S[1033]), N.copy, ref S[1034], J.Get(self, N.pos, ref S[1035]));
_ = J.Set(J.Get(self, N.stalk, ref S[1037]), N.castShadow, ref S[1038], true);
_ = J.M(J.Get(self, N.scene, ref S[1039]), N.add, ref S[1040], J.Get(self, N.stalk, ref S[1041]));
_ = J.Set(self, N.pad, ref S[1042], (Val)new Three.Group());
Val leaf_319 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.75d, 1.3d, 0.32d, 9d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 8313175d, true))));
_ = J.Set(J.Get(leaf_319, N.position, ref S[1044]), N.y, ref S[1045], (-0.16d));
_ = J.Set(leaf_319, N.castShadow, ref S[1046], true);
_ = J.Set(leaf_319, N.receiveShadow, ref S[1047], true);
_ = J.M(J.Get(self, N.pad, ref S[1048]), N.add, ref S[1049], leaf_319);
if (J.T(J.Get(self, N.big, ref S[1050]))) { _ = J.M(J.Get(J.Get(leaf_319, N.material, ref S[1051]), N.color, ref S[1052]), N.set, ref S[1053], 5757360d);
_ = J.M(J.Get(leaf_319, N.scale, ref S[1054]), N.set, ref S[1055], 1.25d, 1d, 1.25d);
}
Val dot_320 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 0.7d, 0.06d, 9d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 16752324d))));
_ = J.Set(J.Get(dot_320, N.position, ref S[1057]), N.y, ref S[1058], 0.02d);
_ = J.M(J.Get(self, N.pad, ref S[1059]), N.add, ref S[1060], dot_320);
_ = J.M(J.Get(self, N.scene, ref S[1061]), N.add, ref S[1062], J.Get(self, N.pad, ref S[1063]));
_ = J.Set(self, N.plat, ref S[1074], J.O(L19, J.X(J.Get(self, N.pos, ref S[1064]), ref S[1065]), J.Z(J.Get(self, N.pos, ref S[1066]), ref S[1067]), (J.T(J.Get(self, N.big, ref S[1068])) ? 2.2d : 1.75d), J.Y(J.Get(self, N.pos, ref S[1069]), ref S[1070]), (J.Yn(J.Get(self, N.pos, ref S[1071]), ref S[1072]) - 0.4d), true, J.Get(self, N.bounce, ref S[1073]), 0d));
_ = J.M(J.Get(G_317, N.platforms, ref S[1075]), N.push, ref S[1076], J.Get(self, N.plat, ref S[1077]));
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[1078]), J.O(L12, 24d, 10217594d, 5d, 0.7d, 0.4d, 3d));
return (Val)(true);
}
public static Val SeedPod_57_update(Val self, Val dt_321, Val G_322) { if (!J.T(J.Get(self, N.grown, ref S[1079]))) { _ = J.Set(self, N.t, ref S[1081], J.Add(J.Get(self, N.t, ref S[1080]), dt_321));
_ = J.Set(J.Get(J.Get(self, N.tip, ref S[1085]), N.rotation, ref S[1086]), N.z, ref S[1087], (Lib.Sin((J.N(J.Get(self, N.t, ref S[1084])) * 2d)) * 0.2d));
return default(Val);
}
_ = J.Set(self, N.t, ref S[1089], Lib.Min(1d, J.N(J.Add(J.Get(self, N.t, ref S[1088]), (Val)((J.N(dt_321) * 2.2d))))));
double e_323 = (1d - Lib.Pow((1d - Lib.Min(1d, J.N(J.Get(self, N.t, ref S[1090])))), 3d));
Val p_324 = J.Get(self, N.plat, ref S[1091]);
_ = J.Set(p_324, N.top, ref S[1095], (J.Yn(J.Get(self, N.pos, ref S[1092]), ref S[1093]) + (J.N(J.Get(self, N.h, ref S[1094])) * e_323)));
_ = J.Set(p_324, N.bottom, ref S[1097], (J.N(J.Get(p_324, N.top, ref S[1096])) - 0.4d));
_ = J.Set(p_324, N.bounceT, ref S[1099], Lib.Max(0d, (J.Gn(p_324, N.bounceT, ref S[1098]) - J.N(dt_321))));
_ = J.Set(J.Get(J.Get(self, N.stalk, ref S[1103]), N.scale, ref S[1104]), N.y, ref S[1105], Lib.Max(0.01d, ((J.N(J.Get(self, N.h, ref S[1102])) * e_323) - 0.2d)));
double sq_325 = (1d - (Lib.Sin(((J.Gn(p_324, N.bounceT, ref S[1106]) / 0.35d) * Math.PI)) * 0.35d));
_ = J.M(J.Get(J.Get(self, N.pad, ref S[1107]), N.position, ref S[1108]), N.set, ref S[1109], J.X(J.Get(self, N.pos, ref S[1110]), ref S[1111]), (J.N(J.Get(p_324, N.top, ref S[1112])) - ((1d - sq_325) * 0.5d)), J.Z(J.Get(self, N.pos, ref S[1113]), ref S[1114]));
_ = J.M(J.Get(J.Get(self, N.pad, ref S[1115]), N.scale, ref S[1116]), N.set, ref S[1117], (1d + ((1d - sq_325) * 0.4d)), sq_325, (1d + ((1d - sq_325) * 0.4d)));
return default(Val);
}
public static Val Bramble_58_ctor(Val self, Val pos_326, Val scene_327, Val rand_328, Val p45_3) { Val group_329 = J.Def(p45_3) ? p45_3 : (Val)(0d);
_ = J.Set(self, N.group, ref S[1118], group_329);
_ = J.Set(self, N.pos, ref S[1120], J.M(pos_326, N.clone, ref S[1119]));
_ = J.Set(self, N.state, ref S[1121], 0d);
_ = J.Set(self, N.t, ref S[1122], 0d);
_ = J.Set(self, N.col, ref S[1126], J.O(L11, J.X(pos_326, ref S[1123]), J.Z(pos_326, ref S[1124]), 1.35d, (J.Yn(pos_326, ref S[1125]) + 3.2d)));
_ = J.M(M_world.colliders_141, N.push, ref S[1127], J.Get(self, N.col, ref S[1128]));
Val g_330 = (Val)new Three.Group();
_ = J.M(J.Get(g_330, N.position, ref S[1129]), N.copy, ref S[1130], pos_326);
Val mat_331 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 4927311d, true)));
Val thorn_332 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 2891576d, true)));
{ double i_333 = 0d;
for (; (i_333 < 5d); i_333++) { { Val m_334 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((0.75d + (J.N(J.C(rand_328)) * 0.5d)), 0d), mat_331);
_ = J.M(J.Get(m_334, N.position, ref S[1131]), N.set, ref S[1132], ((J.N(J.C(rand_328)) - 0.5d) * 1.5d), (0.5d + (J.N(J.C(rand_328)) * 1.9d)), ((J.N(J.C(rand_328)) - 0.5d) * 1.5d));
_ = J.Set(J.Get(m_334, N.scale, ref S[1134]), N.y, ref S[1135], (0.8d + (J.N(J.C(rand_328)) * 0.6d)));
_ = J.Set(m_334, N.castShadow, ref S[1136], true);
_ = J.M(g_330, N.add, ref S[1137], m_334);
} } }
{ double i_335 = 0d;
for (; (i_335 < 9d); i_335++) { { Val m_336 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.16d, 1.2d, 4d), thorn_332);
_ = J.M(J.Get(m_336, N.position, ref S[1138]), N.set, ref S[1139], ((J.N(J.C(rand_328)) - 0.5d) * 2d), (0.6d + (J.N(J.C(rand_328)) * 2.2d)), ((J.N(J.C(rand_328)) - 0.5d) * 2d));
_ = J.M(J.Get(m_336, N.rotation, ref S[1140]), N.set, ref S[1141], (J.N(J.C(rand_328)) * 3d), (J.N(J.C(rand_328)) * 3d), (J.N(J.C(rand_328)) * 3d));
_ = J.M(g_330, N.add, ref S[1142], m_336);
} } }
_ = J.M(scene_327, N.add, ref S[1143], g_330);
_ = J.Set(self, N.obj, ref S[1144], g_330);
return default(Val);
}
public static Val Bramble_58_ignite(Val self) { if (J.Eq(J.Get(self, N.state, ref S[1145]), (Val)(0d))) { _ = J.Set(self, N.state, ref S[1146], 1d);
_ = J.Set(self, N.t, ref S[1147], 0d);
_ = M_audio.sfx_20((Val)("burn"), 1d);
}
return default(Val);
}
public static Val Bramble_58_douse(Val self) { if ((J.Eq(J.Get(self, N.state, ref S[1148]), (Val)(1d)) && (J.N(J.Get(self, N.t, ref S[1150])) < 1.2d))) { _ = J.Set(self, N.state, ref S[1151], 0d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1152]), N.scale, ref S[1153]), N.setScalar, ref S[1154], 1d);
return (Val)(true);
}
return (Val)(false);
}
public static Val Bramble_58_update(Val self, Val dt_337, Val G_338) { if (!J.Eq(J.Get(self, N.state, ref S[1155]), (Val)(1d))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[1157], J.Add(J.Get(self, N.t, ref S[1156]), dt_337));
{ double k_340 = 0d;
for (; (k_340 < 3d); k_340++) { { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1158], (J.Xn(J.Get(self, N.pos, ref S[1159]), ref S[1160]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(self, N.pos, ref S[1161]), ref S[1162]) + (Lib.Random() * 2.5d)), (J.Zn(J.Get(self, N.pos, ref S[1163]), ref S[1164]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L6, 0d, (3d + (Lib.Random() * 3d)), 0d), J.O(L13, ((Lib.Random() < 0.6d) ? 16742954d : 16765024d), 0.8d, 0.6d, 0.5d));
} } }
Val pl_339 = J.Get(G_338, N.player, ref S[1165]);
if ((((Lib.Hypot((J.Xn(J.Get(pl_339, N.pos, ref S[1174]), ref S[1175]) - J.Xn(J.Get(self, N.pos, ref S[1176]), ref S[1177])), (J.Zn(J.Get(pl_339, N.pos, ref S[1178]), ref S[1179]) - J.Zn(J.Get(self, N.pos, ref S[1180]), ref S[1181]))) < 2.2d) && (J.Yn(J.Get(pl_339, N.pos, ref S[1186]), ref S[1187]) > (J.Yn(J.Get(self, N.pos, ref S[1188]), ref S[1189]) + 1d))) && (J.Yn(J.Get(pl_339, N.pos, ref S[1194]), ref S[1195]) < (J.Yn(J.Get(self, N.pos, ref S[1196]), ref S[1197]) + 9d)))) { _ = J.Set(pl_339, N.lift, ref S[1199], Lib.Max(J.N(J.Get(pl_339, N.lift, ref S[1198])), 10d));
}
if ((J.N(J.Get(self, N.t, ref S[1201])) > 0.45d)) { { Arr t99 = J.It(J.Get(G_338, N.brambles, ref S[1202])); for (int it99 = 0; it99 < t99.n; it99++) { Val b_341 = t99.a[it99];
{ if ((J.Eq(J.Get(b_341, N.state, ref S[1203]), (Val)(0d)) && (J.N(J.M(J.Get(b_341, N.pos, ref S[1207]), N.distanceTo, ref S[1208], J.Get(self, N.pos, ref S[1209]))) < 3.6d))) { _ = J.M(b_341, N.ignite, ref S[1210]);
}
} } }
}
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1211]), N.scale, ref S[1212]), N.setScalar, ref S[1213], Lib.Max(0.01d, (1d - (Lib.Max(0d, (J.N(J.Get(self, N.t, ref S[1214])) - 0.6d)) / 1.1d))));
if ((J.N(J.Get(self, N.t, ref S[1216])) > 1.7d)) { _ = J.Set(self, N.state, ref S[1217], 2d);
_ = J.Set(J.Get(self, N.obj, ref S[1219]), N.visible, ref S[1220], false);
double i_342 = J.N(J.M(M_world.colliders_141, N.indexOf, ref S[1221], J.Get(self, N.col, ref S[1222])));
if ((i_342 >= 0d)) { _ = J.M(M_world.colliders_141, N.splice, ref S[1223], i_342, 1d);
}
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[1224]), J.O(L12, 20d, 9079434d, 3d, 0.8d, 0.5d, 2d));
}
return default(Val);
}
public static Val Gloomling_70_ctor(Val self, Val pos_379, Val scene_380, Val p49_2) { Val isle_381 = J.Def(p49_2) ? p49_2 : (Val)("main");
_ = J.Set(self, N.isle, ref S[1226], isle_381);
_ = J.Set(self, N.soak, ref S[1227], 0d);
_ = J.Set(self, N.stun, ref S[1228], 0d);
_ = J.Set(self, N.frozen, ref S[1229], 0d);
_ = J.Set(self, N.speed, ref S[1230], 4.6d);
_ = J.Set(self, N.home, ref S[1232], J.M(pos_379, N.clone, ref S[1231]));
_ = J.Set(self, N.pos, ref S[1234], J.M(pos_379, N.clone, ref S[1233]));
_ = J.Set(self, N.vel, ref S[1235], (Val)new Three.Vector3());
_ = J.Set(self, N.hp, ref S[1236], 2d);
_ = J.Set(self, N.dead, ref S[1237], false);
_ = J.Set(self, N.t, ref S[1238], (Lib.Random() * 9d));
_ = J.Set(self, N.air, ref S[1239], false);
_ = J.Set(self, N.hitT, ref S[1240], 0d);
_ = J.Set(self, N.wander, ref S[1241], (Lib.Random() * 6.28d));
Val g_382 = (Val)new Three.Group();
_ = J.Set(self, N.obj, ref S[1242], g_382);
_ = J.M(self, N.build, ref S[1243], g_382);
_ = J.Set(self, N.ice, ref S[1244], (Val)new Three.Mesh(iceGeo_67, iceMat_69()));
_ = J.Set(J.Get(J.Get(self, N.ice, ref S[1247]), N.position, ref S[1248]), N.y, ref S[1249], 0.8d);
_ = J.Set(J.Get(self, N.ice, ref S[1251]), N.visible, ref S[1252], false);
_ = J.M(g_382, N.add, ref S[1253], J.Get(self, N.ice, ref S[1254]));
_ = J.Set(J.Get(g_382, N.userData, ref S[1256]), N.level, ref S[1257], M_world.LEVEL_OF_120(isle_381));
_ = J.M(scene_380, N.add, ref S[1258], g_382);
_ = M_levels.placeNew_13(g_382);
return default(Val);
}
public static Val Gloomling_70_build(Val self, Val g_383) { _ = J.Set(self, N.body, ref S[1259], (Val)new Three.Mesh(gloomGeo_62, gloomMat_59(default(Val))));
_ = J.Set(J.Get(self, N.body, ref S[1261]), N.castShadow, ref S[1262], true);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[1265]), N.position, ref S[1266]), N.y, ref S[1267], 0.75d);
_ = J.M(g_383, N.add, ref S[1268], J.Get(self, N.body, ref S[1269]));
Val em_384 = (Val)new Three.MeshBasicMaterial(J.O(L10, 15788287d));
{ Arr t106 = (kept51 ??= J.It(J.A((-1d), 1d))); for (int it106 = 0; it106 < t106.n; it106++) { Val s_386 = t106.a[it106];
{ Val e_387 = (Val)new Three.Mesh(((J.N(s_386) < 0d) ? sulkL_64 : sulkR_65), em_384);
_ = J.M(J.Get(e_387, N.position, ref S[1270]), N.set, ref S[1271], (J.N(s_386) * 0.29d), 0.9d, 0.7d);
_ = J.Set(J.Get(e_387, N.rotation, ref S[1273]), N.y, ref S[1274], (J.N(s_386) * 0.38d));
_ = J.M(g_383, N.add, ref S[1275], e_387);
Val f_388 = (Val)new Three.Mesh(footGeo_66, J.Get(J.Get(self, N.body, ref S[1276]), N.material, ref S[1277]));
_ = J.M(J.Get(f_388, N.position, ref S[1278]), N.set, ref S[1279], (J.N(s_386) * 0.34d), 0.1d, 0.22d);
_ = J.M(g_383, N.add, ref S[1280], f_388);
} } }
Val aura_385 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L20, J.Get(M_fx.GLOW_15, N.tex, ref S[1281]), 0d, true, 0.55d, false)));
_ = J.M(J.Get(aura_385, N.scale, ref S[1282]), N.setScalar, ref S[1283], 4.2d);
_ = J.Set(J.Get(aura_385, N.position, ref S[1285]), N.y, ref S[1286], 0.7d);
_ = J.M(g_383, N.add, ref S[1287], aura_385);
return default(Val);
}
public static Val Gloomling_70_blocks(Val self) { return (Val)(false);
}
public static Val Gloomling_70_damage(Val self, Val n_389, Val from_390, Val G_391, Val p52_3, Val p52_4) { Val knock_392 = J.Def(p52_3) ? p52_3 : (Val)(9d);
Val heavy_393 = J.Def(p52_4) ? p52_4 : (Val)(false);
if (J.T(J.Get(self, N.dead, ref S[1288]))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.frozen, ref S[1290])) > 0d)) { _ = J.M(self, N.shatter, ref S[1291], G_391);
return (Val)(true);
}
if (J.T(J.M(self, N.blocks, ref S[1292], heavy_393))) { _ = J.Set(self, N.hitT, ref S[1293], 0.12d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1294], J.X(J.Get(self, N.pos, ref S[1295]), ref S[1296]), (J.Yn(J.Get(self, N.pos, ref S[1297]), ref S[1298]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[1299]), ref S[1300])), J.O(L9, 8d, 14673663d, 5d, 0.3d, 0.3d));
_ = J.M(G_391, N.hintOnce, ref S[1301], "shell", "Its shell turns your spells away. Throw it into the air to flip it: stone, wind or steam.", 9d);
return (Val)(false);
}
if ((J.Gn(self, N.soak, ref S[1303]) > 0d)) { _ = (n_389 = J.Add(n_389, (Val)(1d)));
}
_ = J.Set(self, N.hp, ref S[1305], (J.Gn(self, N.hp, ref S[1304]) - J.N(n_389)));
_ = J.Set(self, N.hitT, ref S[1306], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
double dx_394 = (J.Xn(J.Get(self, N.pos, ref S[1307]), ref S[1308]) - J.Xn(from_390, ref S[1309]));
double dz_395 = (J.Zn(J.Get(self, N.pos, ref S[1310]), ref S[1311]) - J.Zn(from_390, ref S[1312]));
double d_396 = (J.T(out double t109, Lib.Hypot(dx_394, dz_395)) ? t109 : 1d);
_ = J.M(J.Get(self, N.vel, ref S[1313]), N.set, ref S[1314], ((dx_394 / d_396) * J.N(knock_392)), 6d, ((dz_395 / d_396) * J.N(knock_392)));
_ = J.Set(self, N.air, ref S[1315], true);
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1316], J.X(J.Get(self, N.pos, ref S[1317]), ref S[1318]), (J.Yn(J.Get(self, N.pos, ref S[1319]), ref S[1320]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1321]), ref S[1322])), J.O(L9, 10d, 12165887d, 4d, 0.4d, 0.4d));
if ((J.Gn(self, N.hp, ref S[1324]) <= 0d)) { _ = J.M(self, N.die, ref S[1325], G_391, true);
}
return (Val)(true);
}
public static Val Gloomling_70_freeze(Val self, Val G_397) { if (J.T(J.Get(self, N.dead, ref S[1326]))) { return default(Val);
}
_ = J.Set(self, N.frozen, ref S[1327], 6d);
_ = J.Set(self, N.stun, ref S[1328], 6d);
_ = J.Set(self, N.soak, ref S[1329], 0d);
_ = J.Set(J.Get(self, N.ice, ref S[1331]), N.visible, ref S[1332], true);
_ = J.Set(self, N.air, ref S[1333], true);
_ = J.M(J.Get(self, N.vel, ref S[1334]), N.set, ref S[1335], 0d, 0d, 0d);
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1336], J.X(J.Get(self, N.pos, ref S[1337]), ref S[1338]), (J.Yn(J.Get(self, N.pos, ref S[1339]), ref S[1340]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1341]), ref S[1342])), J.O(L9, 20d, 14677759d, 4d, 0.6d, 0.4d));
_ = J.M(G_397, N.hintOnce, ref S[1343], "frozen", "Wind froze the soaked gloomling. One more hit of anything will shatter it.", 7d);
return default(Val);
}
public static Val Gloomling_70_shatter(Val self, Val G_398) { _ = M_fx.burst_22(J.M(v3_31, N.set, ref S[1344], J.X(J.Get(self, N.pos, ref S[1345]), ref S[1346]), (J.Yn(J.Get(self, N.pos, ref S[1347]), ref S[1348]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1349]), ref S[1350])), J.O(L9, 40d, 14677759d, 9d, 0.8d, 0.5d));
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = J.Set(self, N.frozen, ref S[1351], 0d);
_ = J.M(self, N.die, ref S[1352], G_398, true);
return default(Val);
}
public static Val Gloomling_70_die(Val self, Val G_399, Val drop_400) { if (J.T(J.Get(self, N.dead, ref S[1353]))) { return default(Val);
}
_ = J.Set(self, N.dead, ref S[1354], true);
_ = J.Set(J.Get(self, N.obj, ref S[1356]), N.visible, ref S[1357], false);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = J.M(v3_31, N.set, ref S[1358], J.X(J.Get(self, N.pos, ref S[1359]), ref S[1360]), (J.Yn(J.Get(self, N.pos, ref S[1361]), ref S[1362]) + 0.8d), J.Z(J.Get(self, N.pos, ref S[1363]), ref S[1364]));
_ = M_fx.burst_22(v3_31, J.O(L9, 26d, 6967216d, 6d, 0.7d, 0.6d));
_ = M_fx.burst_22(v3_31, J.O(L12, 12d, 16773288d, 3d, 0.9d, 0.35d, 2d));
double n_401 = (J.NN(out Val t112, J.Get(self, N.reward, ref S[1365])) ? J.N(t112) : 3d);
if (J.T(drop_400)) { { double i_402 = 0d;
for (; (i_402 < n_401); i_402++) { { _ = J.M(J.Get(G_399, N.motes, ref S[1366]), N.add, ref S[1367], J.M(v3b_32, N.set, ref S[1368], (J.Xn(J.Get(self, N.pos, ref S[1369]), ref S[1370]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(self, N.pos, ref S[1371]), ref S[1372]) + 1.2d), (J.Zn(J.Get(self, N.pos, ref S[1373]), ref S[1374]) + ((Lib.Random() - 0.5d) * 1.6d))), false);
} } }
} else { _ = J.M(G_399, N.addMotes, ref S[1375], n_401);
}
return default(Val);
}
public static Val Gloomling_70_timers(Val self, Val dt_403) { _ = J.Set(self, N.t, ref S[1377], J.Add(J.Get(self, N.t, ref S[1376]), dt_403));
_ = J.Set(self, N.hitT, ref S[1379], (J.Gn(self, N.hitT, ref S[1378]) - J.N(dt_403)));
_ = J.Set(self, N.soak, ref S[1381], Lib.Max(0d, (J.Gn(self, N.soak, ref S[1380]) - J.N(dt_403))));
_ = J.Set(self, N.stun, ref S[1383], Lib.Max(0d, (J.Gn(self, N.stun, ref S[1382]) - J.N(dt_403))));
if (((J.N(J.Get(self, N.frozen, ref S[1385])) > 0d) && (J.Set(self, N.frozen, ref S[1389], (J.N(J.Get(self, N.frozen, ref S[1388])) - J.N(dt_403))) <= 0d))) { _ = J.Set(J.Get(self, N.ice, ref S[1391]), N.visible, ref S[1392], false);
}
return default(Val);
}
public static Val Gloomling_70_fall(Val self, Val dt_404, Val G_405) { Val p_406 = J.Get(self, N.pos, ref S[1393]);
double gy_407 = M_world.groundAt_132(J.Xn(p_406, ref S[1394]), J.Zn(p_406, ref S[1395]), (J.Yn(p_406, ref S[1396]) + 1.5d));
if (J.T(J.Get(self, N.air, ref S[1397]))) { _ = J.Set(J.Tmp(out Val t114, J.Get(self, N.vel, ref S[1398])), N.y, ref S[1400], (J.Yn(t114, ref S[1399]) - (30d * J.N(dt_404))));
_ = J.M(p_406, N.addScaledVector, ref S[1401], J.Get(self, N.vel, ref S[1402]), dt_404);
if (((J.Yn(p_406, ref S[1404]) <= gy_407) && (J.Yn(J.Get(self, N.vel, ref S[1407]), ref S[1408]) < 0d))) { _ = J.Set(p_406, N.y, ref S[1409], gy_407);
_ = J.Set(self, N.air, ref S[1410], false);
_ = J.M(self, N.landed, ref S[1411]);
_ = J.M(J.Get(self, N.vel, ref S[1412]), N.set, ref S[1413], 0d, 0d, 0d);
}
if ((J.Yn(p_406, ref S[1415]) < (-25d))) { _ = J.M(self, N.die, ref S[1416], G_405, false);
}
return (Val)(true);
}
if ((gy_407 == (-double.PositiveInfinity))) { _ = J.Set(self, N.air, ref S[1417], true);
return (Val)(true);
}
return (Val)(false);
}
public static Val Gloomling_70_landed(Val self) { return default(Val);
}
public static Val Gloomling_70_update(Val self, Val dt_408, Val G_409) { if (J.T(J.Get(self, N.dead, ref S[1418]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[1419], dt_408);
Val p_410 = J.Get(self, N.pos, ref S[1420]);
Val pl_411 = J.Get(G_409, N.player, ref S[1421]);
if (!J.T(J.M(self, N.fall, ref S[1422], dt_408, G_409))) { Val dk_412 = (((J.T(J.Get(G_409, N.decoy, ref S[1423])) && (J.N(J.Get(J.Get(G_409, N.decoy, ref S[1426]), N.t, ref S[1427])) > 0d)) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_409, N.decoy, ref S[1436]), N.pos, ref S[1437]), ref S[1438]) - J.Xn(p_410, ref S[1439])), (J.Zn(J.Get(J.Get(G_409, N.decoy, ref S[1440]), N.pos, ref S[1441]), ref S[1442]) - J.Zn(p_410, ref S[1443]))) < 16d)) ? J.Get(J.Get(G_409, N.decoy, ref S[1444]), N.pos, ref S[1445]) : Val.Null);
Val tq_413 = (J.T(out Val t115, dk_412) ? t115 : J.Get(pl_411, N.pos, ref S[1446]));
double dx_414 = (J.Xn(tq_413, ref S[1447]) - J.Xn(p_410, ref S[1448]));
double dz_415 = (J.Zn(tq_413, ref S[1449]) - J.Zn(p_410, ref S[1450]));
double d_416 = Lib.Hypot(dx_414, dz_415);
double mx_417 = 0d;
double mz_418 = 0d;
double sp_419 = 0d;
Val lightPush_420 = (J.T(J.Get(self, N.fearless, ref S[1451])) ? Val.Null : J.M(G_409, N.lightPushAt, ref S[1452], J.X(p_410, ref S[1453]), J.Z(p_410, ref S[1454])));
if ((J.Gn(self, N.stun, ref S[1456]) > 0d)) { _ = (sp_419 = 0d);
} else if (J.T(lightPush_420)) { _ = (mx_417 = J.Xn(lightPush_420, ref S[1457]));
_ = (mz_418 = J.Zn(lightPush_420, ref S[1458]));
_ = (sp_419 = 5d);
} else if (((((!J.T(J.Get(G_409, N.peace, ref S[1459])) && (d_416 < 16d)) && (Math.Abs((J.Yn(tq_413, ref S[1462]) - J.Yn(p_410, ref S[1463]))) < 6d)) && (J.T(J.Get(self, N.fearless, ref S[1464])) || !J.T(J.M(G_409, N.inLight, ref S[1465], J.X(tq_413, ref S[1466]), J.Z(tq_413, ref S[1467]), 1.5d)))) && !(J.T(J.Get(G_409, N.masked, ref S[1468])) && !J.T(dk_412)))) { _ = (mx_417 = (dx_414 / d_416));
_ = (mz_418 = (dz_415 / d_416));
_ = (sp_419 = J.Gn(self, N.speed, ref S[1469]));
} else { _ = J.Set(self, N.wander, ref S[1471], (J.Gn(self, N.wander, ref S[1470]) + (((Lib.Random() - 0.5d) * J.N(dt_408)) * 3d)));
double hx_423 = (J.Xn(J.Get(self, N.home, ref S[1472]), ref S[1473]) - J.Xn(p_410, ref S[1474]));
double hz_424 = (J.Zn(J.Get(self, N.home, ref S[1475]), ref S[1476]) - J.Zn(p_410, ref S[1477]));
double hd_425 = Lib.Hypot(hx_423, hz_424);
if ((hd_425 > 6d)) { _ = (mx_417 = (hx_423 / hd_425));
_ = (mz_418 = (hz_424 / hd_425));
} else { _ = (mx_417 = Lib.Cos(J.Gn(self, N.wander, ref S[1478])));
_ = (mz_418 = Lib.Sin(J.Gn(self, N.wander, ref S[1479])));
}
_ = (sp_419 = 1.3d);
}


if ((J.Gn(self, N.soak, ref S[1481]) > 0d)) { _ = (sp_419 = (sp_419 * 0.4d));
if ((Lib.Random() < (J.N(dt_408) * 8d))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[1482], J.X(p_410, ref S[1483]), (J.Yn(p_410, ref S[1484]) + 1.2d), J.Z(p_410, ref S[1485])), J.O(L6, 0d, (-1d), 0d), J.O(L21, 9425151d, 0.5d, 0.25d, 8d));
}
}
double nx_421 = (J.Xn(p_410, ref S[1486]) + ((mx_417 * sp_419) * J.N(dt_408)));
double nz_422 = (J.Zn(p_410, ref S[1487]) + ((mz_418 * sp_419) * J.N(dt_408)));
if ((((M_world.groundAt_132(nx_421, nz_422, (J.Yn(p_410, ref S[1489]) + 1.5d)) > (-100000000d)) && !(((sp_419 < 5d) && !J.T(J.Get(self, N.fearless, ref S[1490]))) && J.T(J.M(G_409, N.inLight, ref S[1491], nx_421, nz_422, 0d)))) && !(J.T(J.Get(self, N.avoid, ref S[1492])) && J.T(J.M(self, N.avoid, ref S[1493], nx_421, nz_422))))) { _ = J.Set(p_410, N.x, ref S[1494], nx_421);
_ = J.Set(p_410, N.z, ref S[1495], nz_422);
}
_ = J.Set(p_410, N.y, ref S[1499], M_world.groundAt_132(J.Xn(p_410, ref S[1496]), J.Zn(p_410, ref S[1497]), (J.Yn(p_410, ref S[1498]) + 1.5d)));
if ((sp_419 > 0d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[1502]), N.rotation, ref S[1503]), N.y, ref S[1504], Lib.Atan2(mx_417, mz_418));
}
if (((((!J.T(J.Get(G_409, N.peace, ref S[1505])) && !J.T(dk_412)) && (J.Gn(self, N.stun, ref S[1507]) <= 0d)) && (d_416 < J.N((J.NN(out Val t118, J.Get(self, N.reach, ref S[1509])) ? t118 : (Val)(1.45d))))) && (Math.Abs((J.Yn(J.Get(pl_411, N.pos, ref S[1513]), ref S[1514]) - J.Yn(p_410, ref S[1515]))) < 1.7d))) { _ = J.M(pl_411, N.hurt, ref S[1516], p_410, G_409);
}
}
if (J.T(J.Get(self, N.dead, ref S[1517]))) { return default(Val);
}
_ = J.M(self, N.pose, ref S[1518], dt_408);
return default(Val);
}
public static Val Gloomling_70_pose(Val self) { Val p_426 = J.Get(self, N.pos, ref S[1519]);
Val still_427 = (J.T(out Val t119, J.Get(self, N.air, ref S[1520])) ? t119 : (Val)((J.Gn(self, N.stun, ref S[1522]) > 0d)));
double hop_428 = (J.T(still_427) ? 0d : (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[1523])) * 6d))) * 0.45d));
double sq_429 = (J.T(still_427) ? 1d : (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1524])) * 12d)) * 0.08d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1525]), N.position, ref S[1526]), N.set, ref S[1527], J.X(p_426, ref S[1528]), (J.Yn(p_426, ref S[1529]) + hop_428), J.Z(p_426, ref S[1530]));
_ = J.M(J.Get(J.Get(self, N.body, ref S[1531]), N.scale, ref S[1532]), N.set, ref S[1533], (1d / sq_429), (sq_429 * ((J.Gn(self, N.hitT, ref S[1535]) > 0d) ? 0.6d : 1d)), (1d / sq_429));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[1536]), N.material, ref S[1537]), N.emissive, ref S[1538]), N.setHex, ref S[1539], ((J.Gn(self, N.hitT, ref S[1541]) > 0d) ? 16777215d : 1576750d));
return default(Val);
}
public static Val Gloomshell_75_ctor(Val self, Val pos_448, Val scene_449, Val isle_450) { _ = Gloomling_70_ctor(self, pos_448, scene_449, isle_450);
_ = J.Set(self, N.hp, ref S[1552], 3d);
_ = J.Set(self, N.speed, ref S[1553], 3.1d);
_ = J.Set(self, N.reach, ref S[1554], 1.9d);
_ = J.Set(self, N.reward, ref S[1555], 6d);
_ = J.Set(self, N.flipped, ref S[1556], 0d);
_ = J.Set(self, N.thrown, ref S[1557], false);
return default(Val);
}
public static Val Gloomshell_75_build(Val self, Val g_451) { _ = Gloomling_70_build(self, g_451);
_ = J.Set(self, N.inner, ref S[1558], (Val)new Three.Group());
_ = J.M(g_451, N.add, ref S[1559], J.Get(self, N.inner, ref S[1560]));
_ = J.M(J.Get(g_451, N.scale, ref S[1561]), N.setScalar, ref S[1562], 1.35d);
Val shellM_452 = gloomMat_59(J.O(L22, 6972040d, 1840944d, true, 10129624d));
Val hornM_453 = gloomMat_59(J.O(L23, 12103376d, 2235444d, 14209279d));
_ = J.Set(self, N.shell, ref S[1563], (Val)new Three.Group());
Val dome_454 = (Val)new Three.Mesh(shellGeo_74(), shellM_452);
_ = J.Set(dome_454, N.castShadow, ref S[1564], true);
_ = J.M(J.Get(self, N.shell, ref S[1565]), N.add, ref S[1566], dome_454);
Val lip_455 = (Val)new Three.Mesh(shellLip_72, hornM_453);
_ = J.Set(J.Get(lip_455, N.rotation, ref S[1568]), N.x, ref S[1569], (Math.PI / 2d));
_ = J.Set(J.Get(lip_455, N.position, ref S[1571]), N.y, ref S[1572], (-0.13d));
_ = J.M(J.Get(self, N.shell, ref S[1573]), N.add, ref S[1574], lip_455);
{ double i_457 = 0d;
for (; (i_457 < 7d); i_457++) { { double a_458 = (((i_457 / 7d) * 6.283d) + 0.45d);
Val sp_459 = (Val)new Three.Mesh(hornGeo_71, hornM_453);
_ = J.M(J.Get(sp_459, N.position, ref S[1575]), N.set, ref S[1576], (Lib.Cos(a_458) * 0.72d), 0.5d, (Lib.Sin(a_458) * 0.72d));
_ = J.M(J.Get(sp_459, N.rotation, ref S[1577]), N.set, ref S[1578], 0d, (-a_458), (-0.85d), "YXZ");
_ = J.Set(sp_459, N.castShadow, ref S[1579], true);
_ = J.M(J.Get(self, N.shell, ref S[1580]), N.add, ref S[1581], sp_459);
} } }
Val top_456 = (Val)new Three.Mesh(hornGeo_71, hornM_453);
_ = J.Set(J.Get(top_456, N.position, ref S[1583]), N.y, ref S[1584], 0.84d);
_ = J.M(J.Get(top_456, N.scale, ref S[1585]), N.setScalar, ref S[1586], 1.35d);
_ = J.M(J.Get(self, N.shell, ref S[1587]), N.add, ref S[1588], top_456);
_ = J.Set(J.Get(J.Get(self, N.shell, ref S[1591]), N.position, ref S[1592]), N.y, ref S[1593], 0.72d);
_ = J.M(g_451, N.add, ref S[1594], J.Get(self, N.shell, ref S[1595]));
return default(Val);
}
public static Val Gloomshell_75_blocks(Val self, Val heavy_460) { return (Val)(((J.Gn(self, N.flipped, ref S[1597]) <= 0d) && !J.T(heavy_460)));
}
public static Val Gloomshell_75_landed(Val self) { if (J.T(J.Get(self, N.thrown, ref S[1598]))) { _ = J.Set(self, N.flipped, ref S[1599], 4.5d);
_ = J.Set(self, N.stun, ref S[1600], 4.5d);
_ = J.Set(self, N.thrown, ref S[1601], false);
_ = M_audio.sfx_20((Val)("land"), 1d);
}
return default(Val);
}
public static Val Gloomshell_75_update(Val self, Val dt_461, Val G_462) { if (J.T(J.Get(self, N.dead, ref S[1602]))) { return default(Val);
}
if ((J.T(J.Get(self, N.air, ref S[1603])) && (J.Yn(J.Get(self, N.vel, ref S[1606]), ref S[1607]) > 7d))) { _ = J.Set(self, N.thrown, ref S[1608], true);
}
_ = J.Set(self, N.flipped, ref S[1610], Lib.Max(0d, (J.Gn(self, N.flipped, ref S[1609]) - J.N(dt_461))));
_ = Gloomling_70_update(self, dt_461, G_462);
double want_463 = (((J.Gn(self, N.flipped, ref S[1612]) > 0d) || J.T(J.Get(self, N.thrown, ref S[1613]))) ? Math.PI : 0d);
_ = J.Set(J.Tmp(out Val t125, J.Get(J.Get(self, N.obj, ref S[1614]), N.rotation, ref S[1615])), N.z, ref S[1620], (J.Zn(t125, ref S[1616]) + ((want_463 - J.Zn(J.Get(J.Get(self, N.obj, ref S[1617]), N.rotation, ref S[1618]), ref S[1619])) * Lib.Min(1d, (J.N(dt_461) * 10d)))));
if ((J.Gn(self, N.flipped, ref S[1622]) > 0d)) { _ = J.Set(J.Tmp(out Val t126, J.Get(J.Get(self, N.obj, ref S[1623]), N.position, ref S[1624])), N.y, ref S[1626], (J.Yn(t126, ref S[1625]) + 2d));
_ = J.Set(J.Tmp(out Val t127, J.Get(J.Get(self, N.obj, ref S[1627]), N.rotation, ref S[1628])), N.y, ref S[1631], (J.Yn(t127, ref S[1629]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1630])) * 14d)) * 0.04d)));
}
return default(Val);
}
public static Val Gloomwing_78_ctor(Val self, Val pos_477, Val scene_478, Val isle_479) { _ = Gloomling_70_ctor(self, pos_477, scene_478, isle_479);
_ = J.Set(self, N.hp, ref S[1642], 2d);
_ = J.Set(self, N.reward, ref S[1643], 4d);
_ = J.Set(self, N.hover, ref S[1644], 4.4d);
_ = J.Set(self, N.mode, ref S[1645], "drift");
_ = J.Set(self, N.mt, ref S[1646], (Lib.Random() * 2d));
_ = J.Set(self, N.dive, ref S[1647], (Val)new Three.Vector3());
_ = J.Set(J.Tmp(out Val t128, J.Get(self, N.pos, ref S[1648])), N.y, ref S[1651], (J.Yn(t128, ref S[1649]) + J.Gn(self, N.hover, ref S[1650])));
_ = J.Set(self, N.ang, ref S[1652], (Lib.Random() * 6.28d));
return default(Val);
}
public static Val Gloomwing_78_build(Val self, Val g_480) { _ = J.Set(self, N.body, ref S[1653], (Val)new Three.Mesh(wingBody_76, gloomMat_59(default(Val))));
_ = J.Set(J.Get(self, N.body, ref S[1655]), N.castShadow, ref S[1656], true);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[1659]), N.position, ref S[1660]), N.y, ref S[1661], 0.75d);
_ = J.M(g_480, N.add, ref S[1662], J.Get(self, N.body, ref S[1663]));
Val em_481 = (Val)new Three.MeshBasicMaterial(J.O(L10, 16771488d));
{ Arr t131 = (kept52 ??= J.It(J.A((-1d), 1d))); for (int it131 = 0; it131 < t131.n; it131++) { Val s_483 = t131.a[it131];
{ Val e_484 = (Val)new Three.Mesh(((J.N(s_483) < 0d) ? sulkL_64 : sulkR_65), em_481);
_ = J.M(J.Get(e_484, N.scale, ref S[1664]), N.setScalar, ref S[1665], 0.85d);
_ = J.M(J.Get(e_484, N.position, ref S[1666]), N.set, ref S[1667], (J.N(s_483) * 0.22d), 0.84d, 0.49d);
_ = J.Set(J.Get(e_484, N.rotation, ref S[1669]), N.y, ref S[1670], (J.N(s_483) * 0.4d));
_ = J.M(g_480, N.add, ref S[1671], e_484);
} } }
Val wm_482 = gloomMat_59(J.O(L24, 16777215d, 1182754d, Three.DoubleSide, true));
_ = J.Set(self, N.wings, ref S[1672], J.A());
{ Arr t133 = (kept53 ??= J.It(J.A((-1d), 1d))); for (int it133 = 0; it133 < t133.n; it133++) { Val s_485 = t133.a[it133];
{ Val w_486 = (Val)new Three.Mesh(wingG_77, wm_482);
_ = J.Set(J.Get(w_486, N.scale, ref S[1674]), N.x, ref S[1675], s_485);
_ = J.M(J.Get(w_486, N.position, ref S[1676]), N.set, ref S[1677], (J.N(s_485) * 0.35d), 0.8d, 0d);
_ = J.Set(w_486, N.castShadow, ref S[1678], true);
_ = J.M(g_480, N.add, ref S[1679], w_486);
_ = J.M(J.Get(self, N.wings, ref S[1680]), N.push, ref S[1681], w_486);
} } }
return default(Val);
}
public static Val Gloomwing_78_update(Val self, Val dt_487, Val G_488) { double flap_491 = default(double);
if (J.T(J.Get(self, N.dead, ref S[1682]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[1683], dt_487);
Val p_489 = J.Get(self, N.pos, ref S[1684]);
Val pl_490 = J.Get(G_488, N.player, ref S[1685]);
_ = J.Set(self, N.mt, ref S[1687], (J.Gn(self, N.mt, ref S[1686]) - J.N(dt_487)));
flap_491 = ((J.Gn(self, N.stun, ref S[1689]) > 0d) ? 0.2d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[1690])) * (J.Eq(J.Get(self, N.mode, ref S[1691]), (Val)("dive")) ? 22d : 12d))) * 0.7d));
_ = J.M(J.Get(self, N.wings, ref S[1692]), N.forEach, ref S[1693], J.F2((_71, w_499, i_500) => { _ = J.Set(J.Get(w_499, N.rotation, ref S[1695]), N.z, ref S[1696], ((J.T(i_500) ? 1d : (-1d)) * flap_491));
return default(Val);
}));
if ((J.T(J.Get(self, N.air, ref S[1697])) || (J.Gn(self, N.stun, ref S[1699]) > 0d))) { if ((!J.T(J.M(self, N.fall, ref S[1700], dt_487, G_488)) && (J.Gn(self, N.stun, ref S[1702]) <= 0d))) { _ = J.Set(self, N.mode, ref S[1703], "rise");
}
if (!J.T(J.Get(self, N.dead, ref S[1704]))) { _ = J.M(self, N.pose, ref S[1705], dt_487);
}
return default(Val);
}
double gy_492 = M_world.groundAt_132(J.Xn(p_489, ref S[1706]), J.Zn(p_489, ref S[1707]), (J.Yn(p_489, ref S[1708]) + 3d));
double floor_493 = ((gy_492 > (-100000000d)) ? gy_492 : J.Yn(J.Get(self, N.home, ref S[1709]), ref S[1710]));
double dx_494 = (J.Xn(J.Get(pl_490, N.pos, ref S[1711]), ref S[1712]) - J.Xn(p_489, ref S[1713]));
double dz_495 = (J.Zn(J.Get(pl_490, N.pos, ref S[1714]), ref S[1715]) - J.Zn(p_489, ref S[1716]));
double d_496 = Lib.Hypot(dx_494, dz_495);
double sp_497 = ((J.Gn(self, N.soak, ref S[1718]) > 0d) ? 0.45d : 1d);
Val lit_498 = J.M(G_488, N.inLight, ref S[1719], J.X(p_489, ref S[1720]), J.Z(p_489, ref S[1721]), 0d);
if (J.Eq(J.Get(self, N.mode, ref S[1722]), (Val)("rise"))) { _ = J.Set(p_489, N.y, ref S[1724], (J.Yn(p_489, ref S[1723]) + (5d * J.N(dt_487))));
if ((J.Yn(p_489, ref S[1727]) >= (floor_493 + J.Gn(self, N.hover, ref S[1728])))) { _ = J.Set(self, N.mode, ref S[1729], "drift");
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1730]), (Val)("drift"))) { bool seen_501 = ((((!J.T(J.Get(G_488, N.peace, ref S[1731])) && (d_496 < 20d)) && !J.T(lit_498)) && !J.T(J.M(G_488, N.inLight, ref S[1732], J.X(J.Get(pl_490, N.pos, ref S[1733]), ref S[1734]), J.Z(J.Get(pl_490, N.pos, ref S[1735]), ref S[1736]), 1.5d))) && (Math.Abs((J.Yn(J.Get(pl_490, N.pos, ref S[1739]), ref S[1740]) - floor_493)) < 9d));
Val tx_502 = default(Val);
Val tz_503 = default(Val);
if (seen_501) { _ = (tx_502 = (Val)((J.Xn(J.Get(pl_490, N.pos, ref S[1741]), ref S[1742]) - ((dx_494 / (J.T(out double t136, d_496) ? t136 : 1d)) * 7d))));
_ = (tz_503 = (Val)((J.Zn(J.Get(pl_490, N.pos, ref S[1743]), ref S[1744]) - ((dz_495 / (J.T(out double t137, d_496) ? t137 : 1d)) * 7d))));
} else { _ = J.Set(self, N.ang, ref S[1746], (J.Gn(self, N.ang, ref S[1745]) + (J.N(dt_487) * 0.5d)));
_ = (tx_502 = (Val)((J.Xn(J.Get(self, N.home, ref S[1747]), ref S[1748]) + (Lib.Cos(J.Gn(self, N.ang, ref S[1749])) * 5d))));
_ = (tz_503 = (Val)((J.Zn(J.Get(self, N.home, ref S[1750]), ref S[1751]) + (Lib.Sin(J.Gn(self, N.ang, ref S[1752])) * 5d))));
}
double ex_504 = (J.N(tx_502) - J.Xn(p_489, ref S[1753]));
double ez_505 = (J.N(tz_503) - J.Zn(p_489, ref S[1754]));
double ed_506 = (J.T(out double t138, Lib.Hypot(ex_504, ez_505)) ? t138 : 1d);
double v_507 = (Lib.Min((ed_506 * 2d), 6d) * sp_497);
_ = J.Set(p_489, N.x, ref S[1756], (J.Xn(p_489, ref S[1755]) + (((ex_504 / ed_506) * v_507) * J.N(dt_487))));
_ = J.Set(p_489, N.z, ref S[1758], (J.Zn(p_489, ref S[1757]) + (((ez_505 / ed_506) * v_507) * J.N(dt_487))));
_ = J.Set(p_489, N.y, ref S[1763], (J.Yn(p_489, ref S[1759]) + ((((floor_493 + J.Gn(self, N.hover, ref S[1760])) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1761])) * 2d)) * 0.4d)) - J.Yn(p_489, ref S[1762])) * Lib.Min(1d, (J.N(dt_487) * 3d)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1766]), N.rotation, ref S[1767]), N.y, ref S[1768], Lib.Atan2((seen_501 ? dx_494 : ex_504), (seen_501 ? dz_495 : ez_505)));
if (((seen_501 && (d_496 < 10d)) && (J.Gn(self, N.mt, ref S[1770]) <= 0d))) { _ = J.Set(self, N.mode, ref S[1771], "aim");
_ = J.Set(self, N.mt, ref S[1772], 0.65d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1773]), (Val)("aim"))) { _ = J.Set(p_489, N.y, ref S[1775], (J.Yn(p_489, ref S[1774]) + (1.4d * J.N(dt_487))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[1778]), N.rotation, ref S[1779]), N.y, ref S[1780], Lib.Atan2(dx_494, dz_495));
_ = J.Set(self, N.hitT, ref S[1781], 0.05d);
if ((J.Gn(self, N.mt, ref S[1783]) <= 0d)) { _ = J.M(J.M(J.M(J.Get(self, N.dive, ref S[1784]), N.set, ref S[1785], (J.Xn(J.Get(pl_490, N.pos, ref S[1786]), ref S[1787]) - J.Xn(p_489, ref S[1788])), ((J.Yn(J.Get(pl_490, N.pos, ref S[1789]), ref S[1790]) + 1d) - J.Yn(p_489, ref S[1791])), (J.Zn(J.Get(pl_490, N.pos, ref S[1792]), ref S[1793]) - J.Zn(p_489, ref S[1794]))), N.normalize, ref S[1795]), N.multiplyScalar, ref S[1796], (17d * sp_497));
_ = J.Set(self, N.mode, ref S[1797], "dive");
_ = J.Set(self, N.mt, ref S[1798], 1d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1799]), (Val)("dive"))) { _ = J.M(p_489, N.addScaledVector, ref S[1800], J.Get(self, N.dive, ref S[1801]), dt_487);
if ((J.Yn(p_489, ref S[1803]) < (floor_493 + 0.6d))) { _ = J.Set(p_489, N.y, ref S[1804], (floor_493 + 0.6d));
_ = J.Set(self, N.mt, ref S[1805], 0d);
}
if (((!J.T(J.Get(G_488, N.peace, ref S[1806])) && (Lib.Hypot(dx_494, dz_495) < 1.4d)) && (Math.Abs(((J.Yn(J.Get(pl_490, N.pos, ref S[1810]), ref S[1811]) + 1d) - J.Yn(p_489, ref S[1812]))) < 1.6d))) { _ = J.M(pl_490, N.hurt, ref S[1813], p_489, G_488);
_ = J.Set(self, N.mt, ref S[1814], 0d);
}
if (((J.Gn(self, N.mt, ref S[1816]) <= 0d) || J.T(lit_498))) { _ = J.Set(self, N.mode, ref S[1817], "rise");
_ = J.Set(self, N.mt, ref S[1818], 2.2d);
}
}



_ = J.M(self, N.pose, ref S[1819], dt_487);
return default(Val);
}
public static Val Gloomwing_78_pose(Val self) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[1820]), N.position, ref S[1821]), N.copy, ref S[1822], J.Get(self, N.pos, ref S[1823]));
_ = J.Set(J.Tmp(out Val t141, J.Get(J.Get(self, N.obj, ref S[1824]), N.position, ref S[1825])), N.y, ref S[1827], (J.Yn(t141, ref S[1826]) - 0.75d));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[1828]), N.material, ref S[1829]), N.emissive, ref S[1830]), N.setHex, ref S[1831], ((J.Gn(self, N.hitT, ref S[1833]) > 0d) ? 16777215d : 1576750d));
return default(Val);
}
public static Val Gloomwing_78_landed(Val self) { _ = J.Set(self, N.stun, ref S[1835], Lib.Max(J.Gn(self, N.stun, ref S[1834]), 3d));
_ = M_audio.sfx_20((Val)("land"), 1d);
return default(Val);
}
public static Val Gloomwing_78_damage(Val self, Val n_508, Val from_509, Val G_510, Val knock_511, Val heavy_512) { Val r_513 = Gloomling_70_damage(self, n_508, from_509, G_510, knock_511, heavy_512);
if (!J.T(J.Get(self, N.dead, ref S[1836]))) { _ = J.Set(self, N.stun, ref S[1838], Lib.Max(J.Gn(self, N.stun, ref S[1837]), 1.2d));
}
return r_513;
}
public static Val Hush_81_ctor(Val self, Val pos_514, Val scene_515) { _ = Gloomling_70_ctor(self, pos_514, scene_515, "hush");
_ = J.Set(self, N.scene, ref S[1839], scene_515);
_ = J.Set(self, N.@base, ref S[1841], J.M(pos_514, N.clone, ref S[1840]));
_ = J.Set(self, N.maxHp, ref S[1843], J.Set(self, N.hp, ref S[1842], 12d));
_ = J.Set(self, N.state, ref S[1844], "sleep");
_ = J.Set(self, N.timer, ref S[1845], 0d);
_ = J.Set(self, N.cycle, ref S[1846], 0d);
_ = J.Set(self, N.took, ref S[1847], 0d);
_ = J.Set(self, N.orbT, ref S[1848], 2d);
_ = J.Set(self, N.ringT, ref S[1849], 5d);
_ = J.Set(self, N.orbs, ref S[1850], J.A());
_ = J.Set(self, N.rings, ref S[1851], J.A());
_ = J.Set(J.Get(self, N.pos, ref S[1854]), N.y, ref S[1855], (J.Yn(pos_514, ref S[1853]) + 6.5d));
_ = J.Set(self, N.boss, ref S[1856], true);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[1857]), N.position, ref S[1858]), N.copy, ref S[1859], J.Get(self, N.pos, ref S[1860]));
return default(Val);
}
public static Val Hush_81_build(Val self, Val g_516) { _ = J.Set(self, N.body, ref S[1861], (Val)new Three.Mesh(sootGeo_60(2.6d, J.A(J.A(1.4d, 0.1d, 2.3d, 0.5d), J.A(3.5d, 0.55d, 1.7d, 0.45d), J.A(5.8d, 0.55d, 1.7d, 0.45d), J.A(2.6d, 0.95d, 1.2d, 0.4d), J.A(0.5d, 0.95d, 1.2d, 0.4d), J.A(4.7d, 0.9d, 1.4d, 0.4d)), 0.9d), gloomMat_59(J.O(L25, 1840172d, 1379368d))));
_ = J.Set(J.Get(self, N.body, ref S[1863]), N.castShadow, ref S[1864], true);
_ = J.M(g_516, N.add, ref S[1865], J.Get(self, N.body, ref S[1866]));
_ = J.Set(self, N.core, ref S[1867], (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.5d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L10, 16765562d))));
_ = J.Set(J.Get(self, N.core, ref S[1869]), N.visible, ref S[1870], false);
_ = J.M(g_516, N.add, ref S[1871], J.Get(self, N.core, ref S[1872]));
Val em_517 = (Val)new Three.MeshBasicMaterial(J.O(L10, 15920383d));
_ = J.Set(self, N.eyes, ref S[1873], J.A());
{ Arr t145 = (kept54 ??= J.It(J.A((-1d), 1d))); for (int it145 = 0; it145 < t145.n; it145++) { Val s_519 = t145.a[it145];
{ Val e_520 = (Val)new Three.Mesh(sulkEye_61(0.44d, s_519, 0.2d, 0.5d), em_517);
_ = J.M(J.Get(e_520, N.position, ref S[1874]), N.set, ref S[1875], (J.N(s_519) * 0.95d), 0.55d, 2.3d);
_ = J.M(g_516, N.add, ref S[1876], e_520);
_ = J.M(J.Get(self, N.eyes, ref S[1877]), N.push, ref S[1878], e_520);
} } }
_ = J.Set(self, N.shroud, ref S[1880], (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L20, J.Get(M_fx.GLOW_15, N.tex, ref S[1879]), 0d, true, 0.8d, false))));
_ = J.M(J.Get(J.Get(self, N.shroud, ref S[1881]), N.scale, ref S[1882]), N.setScalar, ref S[1883], 15d);
_ = J.M(g_516, N.add, ref S[1884], J.Get(self, N.shroud, ref S[1885]));
_ = J.Set(self, N.shards, ref S[1886], J.A());
Val sm_518 = (Val)new Three.MeshLambertMaterial(J.O(L26, 2366008d, 1707824d, true));
{ double i_521 = 0d;
for (; (i_521 < 8d); i_521++) { { Val sh_522 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d, 0d), sm_518);
_ = J.Set(J.Get(sh_522, N.scale, ref S[1888]), N.y, ref S[1889], 2d);
_ = J.M(g_516, N.add, ref S[1890], sh_522);
_ = J.M(J.Get(self, N.shards, ref S[1891]), N.push, ref S[1892], sh_522);
} } }
return default(Val);
}
public static Val Hush_81_freeze(Val self) { return default(Val);
}
public static Val Hush_81_die(Val self) { return default(Val);
}
public static Val Hush_81_damage(Val self, Val n_523, Val from_524, Val G_525) { if (J.T(J.Get(self, N.dead, ref S[1893]))) { return (Val)(false);
}
if (!J.Eq(J.Get(self, N.state, ref S[1894]), (Val)("exposed"))) { _ = J.Set(self, N.hitT, ref S[1895], 0.1d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = M_fx.burst_22(J.M(v3_31, N.copy, ref S[1896], J.Get(self, N.pos, ref S[1897])), J.O(L9, 8d, 10127056d, 5d, 0.3d, 0.35d));
_ = J.M(G_525, N.hintOnce, ref S[1898], "hush", "The Hush hides in its own dark. Light all four lamps around it: fire for the braziers, water for the springs.", 10d);
return (Val)(false);
}
double d_526 = Lib.Min(J.N(n_523), 2d);
_ = J.Set(self, N.hp, ref S[1900], (J.Gn(self, N.hp, ref S[1899]) - d_526));
_ = J.Set(self, N.took, ref S[1902], (J.Gn(self, N.took, ref S[1901]) + d_526));
_ = J.Set(self, N.hitT, ref S[1903], 0.2d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = M_fx.burst_22(J.M(v3_31, N.copy, ref S[1904], J.Get(self, N.pos, ref S[1905])), J.O(L9, 18d, 16765562d, 7d, 0.6d, 0.5d));
_ = J.M(G_525, N.shake, ref S[1906], 0.25d);
if ((J.Gn(self, N.hp, ref S[1908]) <= 0d)) { _ = J.Set(self, N.dead, ref S[1909], true);
_ = J.M(G_525, N.onHushDefeated, ref S[1910], self);
} else if ((J.Gn(self, N.took, ref S[1912]) >= 4d)) { _ = J.Set(self, N.timer, ref S[1914], Lib.Min(J.Gn(self, N.timer, ref S[1913]), 0.4d));
}

return (Val)(true);
}
public static Val Hush_81_reset(Val self, Val G_527) { if (J.T(J.Get(self, N.dead, ref S[1915]))) { return default(Val);
}
_ = J.Set(self, N.state, ref S[1916], "sleep");
_ = J.Set(self, N.hp, ref S[1918], J.Get(self, N.maxHp, ref S[1917]));
_ = J.Set(self, N.cycle, ref S[1919], 0d);
_ = J.M(self, N.clear, ref S[1920]);
{ Arr t147 = J.It(J.Get(G_527, N.arenaLamps, ref S[1921])); for (int it147 = 0; it147 < t147.n; it147++) { Val l_528 = t147.a[it147];
{ _ = J.M(l_528, N.snuff, ref S[1922]);
} } }
return default(Val);
}
public static Val Hush_81_clear(Val self) { { Arr t148 = J.It(J.Get(self, N.orbs, ref S[1923])); for (int it148 = 0; it148 < t148.n; it148++) { Val o_529 = t148.a[it148];
{ _ = J.M(J.Get(self, N.scene, ref S[1924]), N.remove, ref S[1925], J.Get(o_529, N.mesh, ref S[1926]));
} } }
{ Arr t149 = J.It(J.Get(self, N.rings, ref S[1927])); for (int it149 = 0; it149 < t149.n; it149++) { Val r_530 = t149.a[it149];
{ _ = J.M(J.Get(self, N.scene, ref S[1928]), N.remove, ref S[1929], J.Get(r_530, N.mesh, ref S[1930]));
} } }
_ = J.Set(self, N.orbs, ref S[1931], J.A());
_ = J.Set(self, N.rings, ref S[1932], J.A());
return default(Val);
}
public static Val Hush_81_ringOut(Val self) { Val m_531 = (Val)new Three.Mesh(ringGeo_80, (Val)new Three.MeshBasicMaterial(J.O(L10, 9067760d)));
_ = J.Set(J.Get(m_531, N.rotation, ref S[1934]), N.x, ref S[1935], (Math.PI / 2d));
_ = J.M(J.Get(m_531, N.position, ref S[1936]), N.set, ref S[1937], J.X(J.Get(self, N.@base, ref S[1938]), ref S[1939]), (J.Yn(J.Get(self, N.@base, ref S[1940]), ref S[1941]) + 0.35d), J.Z(J.Get(self, N.@base, ref S[1942]), ref S[1943]));
_ = J.M(J.Get(self, N.scene, ref S[1944]), N.add, ref S[1945], m_531);
_ = J.M(J.Get(self, N.rings, ref S[1946]), N.push, ref S[1947], J.O(L27, m_531, 1.5d, false));
_ = M_audio.sfx_20((Val)("terra"), 1d);
return default(Val);
}
public static Val Hush_81_update(Val self, Val dt_532, Val G_533) { bool exposed_541 = default(bool);
if (J.T(J.Get(self, N.dead, ref S[1948]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[1950], J.Add(J.Get(self, N.t, ref S[1949]), dt_532));
_ = J.Set(self, N.hitT, ref S[1952], (J.Gn(self, N.hitT, ref S[1951]) - J.N(dt_532)));
Val pl_534 = J.Get(G_533, N.player, ref S[1953]);
Val p_535 = J.Get(self, N.pos, ref S[1954]);
Val b_536 = J.Get(self, N.@base, ref S[1955]);
_ = J.Set(p_535, N.x, ref S[1957], J.X(b_536, ref S[1956]));
_ = J.Set(p_535, N.z, ref S[1959], J.Z(b_536, ref S[1958]));
_ = J.M(J.Get(self, N.vel, ref S[1960]), N.set, ref S[1961], 0d, 0d, 0d);
_ = J.Set(self, N.air, ref S[1962], false);
_ = J.Set(self, N.soak, ref S[1963], 0d);
double dx_537 = (J.Xn(J.Get(pl_534, N.pos, ref S[1964]), ref S[1965]) - J.Xn(b_536, ref S[1966]));
double dz_538 = (J.Zn(J.Get(pl_534, N.pos, ref S[1967]), ref S[1968]) - J.Zn(b_536, ref S[1969]));
double pd_539 = Lib.Hypot(dx_537, dz_538);
bool onArena_540 = ((pd_539 < (M_world.ARENA_R_82 + 2d)) && (Math.Abs((J.Yn(J.Get(pl_534, N.pos, ref S[1973]), ref S[1974]) - J.Yn(b_536, ref S[1975]))) < 9d));
if (J.Eq(J.Get(self, N.state, ref S[1976]), (Val)("sleep"))) { _ = J.Set(p_535, N.y, ref S[1980], (J.Yn(p_535, ref S[1977]) + (((J.Yn(b_536, ref S[1978]) + 6.5d) - J.Yn(p_535, ref S[1979])) * Lib.Min(1d, (J.N(dt_532) * 2d)))));
if (((onArena_540 && !J.T(J.Get(G_533, N.peace, ref S[1981]))) && !J.Eq(J.Get(G_533, N.mode, ref S[1982]), (Val)("title")))) { _ = J.Set(self, N.state, ref S[1983], "shroud");
_ = J.Set(self, N.orbT, ref S[1984], 2.5d);
_ = J.Set(self, N.ringT, ref S[1985], 6d);
_ = J.M(G_533, N.onHushWakes, ref S[1986]);
}
} else if (J.Eq(J.Get(self, N.state, ref S[1987]), (Val)("shroud"))) { _ = J.Set(p_535, N.y, ref S[1992], (J.Yn(p_535, ref S[1988]) + ((((J.Yn(b_536, ref S[1989]) + 6.5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1990])) * 1.3d)) * 0.5d)) - J.Yn(p_535, ref S[1991])) * Lib.Min(1d, (J.N(dt_532) * 2d)))));
if (((J.Set(self, N.orbT, ref S[1996], (J.Gn(self, N.orbT, ref S[1995]) - J.N(dt_532))) <= 0d) && onArena_540)) { _ = J.Set(self, N.orbT, ref S[1998], Lib.Max(1.3d, (2.8d - (J.Gn(self, N.cycle, ref S[1997]) * 0.5d))));
Val m_542 = (Val)new Three.Mesh(orbGeo_79, (Val)new Three.MeshBasicMaterial(J.O(L10, 2758224d)));
_ = J.M(m_542, N.add, ref S[1999], M_fx.glowSprite_24((Val)(9067760d), 3d, 0.7d));
_ = J.M(J.Get(self, N.scene, ref S[2000]), N.add, ref S[2001], m_542);
Val from_543 = J.M(p_535, N.clone, ref S[2002]);
Val to_544 = (Val)new Three.Vector3((J.Xn(J.Get(pl_534, N.pos, ref S[2003]), ref S[2004]) + (J.Xn(J.Get(pl_534, N.vel, ref S[2005]), ref S[2006]) * 0.5d)), (J.Yn(J.Get(pl_534, N.pos, ref S[2007]), ref S[2008]) + 1d), (J.Zn(J.Get(pl_534, N.pos, ref S[2009]), ref S[2010]) + (J.Zn(J.Get(pl_534, N.vel, ref S[2011]), ref S[2012]) * 0.5d)));
_ = J.M(J.Get(self, N.orbs, ref S[2013]), N.push, ref S[2014], J.O(L28, m_542, from_543, J.M(J.M(J.M(to_544, N.sub, ref S[2015], from_543), N.normalize, ref S[2016]), N.multiplyScalar, ref S[2017], (11d + (J.Gn(self, N.cycle, ref S[2018]) * 2d))), 4d));
_ = M_audio.sfx_20((Val)("tide"), 1d);
}
if ((J.Set(self, N.ringT, ref S[2022], (J.N(J.Get(self, N.ringT, ref S[2021])) - J.N(dt_532))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[2024], Lib.Max(4d, (7d - J.Gn(self, N.cycle, ref S[2023]))));
_ = J.M(self, N.ringOut, ref S[2025]);
}
if (J.T(J.M(J.Get(G_533, N.arenaLamps, ref S[2026]), N.every, ref S[2027], J.F1((_84, l_545) => J.Get(l_545, N.lit, ref S[2028]))))) { _ = J.Set(self, N.state, ref S[2029], "exposed");
_ = J.Set(self, N.timer, ref S[2030], 7.5d);
_ = J.Set(self, N.took, ref S[2031], 0d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = J.M(G_533, N.shake, ref S[2032], 0.5d);
_ = ui_banner_82(G_533, "its dark is broken", "Now!", "Hit the Hush with everything");
}
} else if (J.Eq(J.Get(self, N.state, ref S[2033]), (Val)("exposed"))) { _ = J.Set(p_535, N.y, ref S[2037], (J.Yn(p_535, ref S[2034]) + (((J.Yn(b_536, ref S[2035]) + 2.2d) - J.Yn(p_535, ref S[2036])) * Lib.Min(1d, (J.N(dt_532) * 4d)))));
_ = J.Set(self, N.timer, ref S[2039], (J.Gn(self, N.timer, ref S[2038]) - J.N(dt_532)));
if ((J.Gn(self, N.timer, ref S[2041]) <= 0d)) { _ = J.Set(self, N.state, ref S[2042], "shroud");
_ = (J.N(J.Set(self, N.cycle, ref S[2044], J.Gn(self, N.cycle, ref S[2043]) + 1d)) - 1d);
_ = J.Set(self, N.orbT, ref S[2045], 1.5d);
_ = J.Set(self, N.ringT, ref S[2046], 3d);
{ Arr t151 = J.It(J.Get(G_533, N.arenaLamps, ref S[2047])); for (int it151 = 0; it151 < t151.n; it151++) { Val l_546 = t151.a[it151];
{ _ = J.M(l_546, N.snuff, ref S[2048]);
} } }
_ = J.M(self, N.ringOut, ref S[2049]);
_ = J.M(G_533, N.onHushRises, ref S[2050], self);
}
}


exposed_541 = J.Eq(J.Get(self, N.state, ref S[2051]), (Val)("exposed"));
_ = J.Set(J.Get(self, N.core, ref S[2053]), N.visible, ref S[2054], exposed_541);
_ = J.Set(J.Get(self, N.body, ref S[2058]), N.visible, ref S[2059], (!exposed_541 || (J.Gn(self, N.hitT, ref S[2057]) > 0d)));
_ = J.Set(J.Tmp(out Val t155, J.Get(J.Get(self, N.shroud, ref S[2060]), N.material, ref S[2061])), N.opacity, ref S[2066], J.Add(J.Get(t155, N.opacity, ref S[2062]), (Val)((((exposed_541 ? 0d : 0.8d) - J.N(J.Get(J.Get(J.Get(self, N.shroud, ref S[2063]), N.material, ref S[2064]), N.opacity, ref S[2065]))) * Lib.Min(1d, (J.N(dt_532) * 4d))))));
_ = J.Set(J.Tmp(out Val t156, J.Get(J.Get(self, N.core, ref S[2067]), N.rotation, ref S[2068])), N.y, ref S[2070], (J.Yn(t156, ref S[2069]) + (J.N(dt_532) * 2d)));
_ = J.M(J.Get(J.Get(self, N.core, ref S[2071]), N.scale, ref S[2072]), N.setScalar, ref S[2073], ((0.7d + ((0.5d * J.Gn(self, N.hp, ref S[2074])) / J.Gn(self, N.maxHp, ref S[2075]))) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2076])) * 9d)) * 0.05d)));
_ = J.M(J.Get(self, N.eyes, ref S[2077]), N.forEach, ref S[2078], J.F1((_85, e_547) => { _ = J.Set(e_547, N.visible, ref S[2079], !exposed_541);
return default(Val);
}));
_ = J.M(J.Get(self, N.shards, ref S[2080]), N.forEach, ref S[2081], J.F2((_86, s_548, i_549) => { double a_550 = ((J.N(J.Get(self, N.t, ref S[2082])) * (exposed_541 ? 0.3d : 1.1d)) + (J.N(i_549) * 0.785d));
double r_551 = (exposed_541 ? 5.5d : 3.6d);
_ = J.M(J.Get(s_548, N.position, ref S[2083]), N.set, ref S[2084], (Lib.Cos(a_550) * r_551), ((Lib.Sin(J.N(J.Add((Val)((a_550 * 1.6d)), i_549))) * 1.2d) - (exposed_541 ? 1.5d : 0d)), (Lib.Sin(a_550) * r_551));
_ = J.M(J.Get(s_548, N.rotation, ref S[2085]), N.set, ref S[2086], a_550, (a_550 * 1.3d), 0d);
return default(Val);
}));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[2087]), N.position, ref S[2088]), N.copy, ref S[2089], p_535);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[2092]), N.rotation, ref S[2093]), N.y, ref S[2094], Lib.Atan2(dx_537, dz_538));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[2095]), N.material, ref S[2096]), N.emissive, ref S[2097]), N.setHex, ref S[2098], ((J.Gn(self, N.hitT, ref S[2100]) > 0d) ? 9071312d : 1379368d));
{ double i_552 = (J.Len(J.Get(self, N.orbs, ref S[2101])) - 1d);
for (; (i_552 >= 0d); i_552--) { { Val o_553 = default(Val);
o_553 = J.At(J.Get(self, N.orbs, ref S[2102]), i_552);
_ = J.Set(o_553, N.life, ref S[2104], (J.Gn(o_553, N.life, ref S[2103]) - J.N(dt_532)));
_ = J.M(J.Get(o_553, N.pos, ref S[2105]), N.addScaledVector, ref S[2106], J.Get(o_553, N.vel, ref S[2107]), dt_532);
_ = J.M(J.Get(J.Get(o_553, N.mesh, ref S[2108]), N.position, ref S[2109]), N.copy, ref S[2110], J.Get(o_553, N.pos, ref S[2111]));
if ((Lib.Random() < (J.N(dt_532) * 30d))) { _ = M_fx.spawn_19(J.Get(o_553, N.pos, ref S[2112]), J.O(L6, 0d, 0.5d, 0d), J.O(L7, 9067760d, 0.4d, 0.4d));
}
bool hitP_554 = (!J.T(J.Get(G_533, N.peace, ref S[2113])) && (J.N(J.M(J.Get(o_553, N.pos, ref S[2123]), N.distanceTo, ref S[2124], J.M(v3_31, N.set, ref S[2125], J.X(J.Get(pl_534, N.pos, ref S[2126]), ref S[2127]), (J.Yn(J.Get(pl_534, N.pos, ref S[2128]), ref S[2129]) + 1d), J.Z(J.Get(pl_534, N.pos, ref S[2130]), ref S[2131])))) < 1.35d));
if (hitP_554) { _ = J.M(pl_534, N.hurt, ref S[2132], J.Get(o_553, N.pos, ref S[2133]), G_533);
}
Val blocked_555 = J.M(J.Get(G_533, N.platforms, ref S[2134]), N.some, ref S[2135], J.F1((_87, c_556) => (J.T(out Val t158, (J.T(out Val t159, (J.T(out Val t160, (J.T(out Val t161, J.Get(c_556, N.solid, ref S[2136])) ? (Val)(!J.Eq(J.Get(c_556, N.@base, ref S[2137]), default(Val))) : t161)) ? (Val)((J.Yn(J.Get(o_553, N.pos, ref S[2141]), ref S[2142]) < J.N(J.Add(J.Get(c_556, N.top, ref S[2143]), (Val)(0.3d))))) : t160)) ? (Val)((J.Yn(J.Get(o_553, N.pos, ref S[2147]), ref S[2148]) > (J.N(J.Get(c_556, N.@base, ref S[2149])) - 0.5d))) : t159)) ? (Val)(((Math.Pow((J.Xn(J.Get(o_553, N.pos, ref S[2157]), ref S[2158]) - J.Xn(c_556, ref S[2159])), 2d) + Math.Pow((J.Zn(J.Get(o_553, N.pos, ref S[2160]), ref S[2161]) - J.Zn(c_556, ref S[2162])), 2d)) < Math.Pow((J.Gn(c_556, N.r, ref S[2163]) + 0.3d), 2d))) : t158)));
if ((((hitP_554 || J.T(blocked_555)) || (J.Gn(o_553, N.life, ref S[2165]) <= 0d)) || (J.Yn(J.Get(o_553, N.pos, ref S[2174]), ref S[2175]) < (M_world.groundAt_132(J.Xn(J.Get(o_553, N.pos, ref S[2176]), ref S[2177]), J.Zn(J.Get(o_553, N.pos, ref S[2178]), ref S[2179]), (J.Yn(J.Get(o_553, N.pos, ref S[2180]), ref S[2181]) + 2d)) + 0.2d)))) { _ = M_fx.burst_22(J.Get(o_553, N.pos, ref S[2182]), J.O(L9, 14d, 9067760d, 5d, 0.5d, 0.45d));
_ = J.M(J.Get(self, N.scene, ref S[2183]), N.remove, ref S[2184], J.Get(o_553, N.mesh, ref S[2185]));
_ = J.M(J.Get(self, N.orbs, ref S[2186]), N.splice, ref S[2187], i_552, 1d);
}
} } }
{ double i_557 = (J.Len(J.Get(self, N.rings, ref S[2188])) - 1d);
for (; (i_557 >= 0d); i_557--) { { Val r_558 = J.At(J.Get(self, N.rings, ref S[2189]), i_557);
_ = J.Set(r_558, N.r, ref S[2192], (J.Gn(r_558, N.r, ref S[2190]) + ((8d + J.Gn(self, N.cycle, ref S[2191])) * J.N(dt_532))));
_ = J.M(J.Get(J.Get(r_558, N.mesh, ref S[2193]), N.scale, ref S[2194]), N.set, ref S[2195], J.Get(r_558, N.r, ref S[2196]), J.Get(r_558, N.r, ref S[2197]), 6d);
if (((((!J.T(J.Get(G_533, N.peace, ref S[2198])) && !J.T(J.Get(r_558, N.hit, ref S[2199]))) && (Math.Abs((pd_539 - J.Gn(r_558, N.r, ref S[2201]))) < 0.8d)) && (J.Yn(J.Get(pl_534, N.pos, ref S[2205]), ref S[2206]) < (J.Yn(b_536, ref S[2207]) + 1.1d))) && (Math.Abs((J.Yn(J.Get(pl_534, N.pos, ref S[2211]), ref S[2212]) - J.Yn(b_536, ref S[2213]))) < 3d))) { _ = J.Set(r_558, N.hit, ref S[2214], true);
_ = J.M(pl_534, N.hurt, ref S[2215], b_536, G_533);
}
if ((J.Gn(r_558, N.r, ref S[2217]) > (M_world.ARENA_R_82 + 1d))) { _ = J.M(J.Get(self, N.scene, ref S[2218]), N.remove, ref S[2219], J.Get(r_558, N.mesh, ref S[2220]));
_ = J.M(J.Get(self, N.rings, ref S[2221]), N.splice, ref S[2222], i_557, 1d);
}
} } }
return default(Val);
}
public static Val Heart_88_ctor(Val self, Val pos_640, Val scene_641, Val p96_2) { Val scale_642 = J.Def(p96_2) ? p96_2 : (Val)(1d);
Val rk_648 = default(Val);
_ = J.Set(self, N.pos, ref S[2294], J.M(pos_640, N.clone, ref S[2293]));
_ = J.Set(self, N.ready, ref S[2295], false);
_ = J.Set(self, N.awake, ref S[2296], false);
_ = J.Set(self, N.t, ref S[2297], 0d);
_ = J.Set(self, N.wave, ref S[2298], 0d);
Val g_643 = (Val)new Three.Group();
_ = J.M(J.Get(g_643, N.position, ref S[2299]), N.copy, ref S[2300], pos_640);
_ = J.M(J.Get(g_643, N.scale, ref S[2301]), N.setScalar, ref S[2302], scale_642);
Val stone_644 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, 10130598d)));
Val dais_645 = (Val)new Three.Mesh(J.C(daisGeo_84), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L29, 11577786d, true))));
_ = J.Set(dais_645, N.receiveShadow, ref S[2303], true);
_ = J.M(g_643, N.add, ref S[2304], dais_645);
Val rm_646 = (Val)new Three.MeshBasicMaterial(J.O(L10, 3816533d));
Val ring_647 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(3.4d, 0.075d, 8d, 72d), rm_646);
_ = J.Set(J.Get(ring_647, N.rotation, ref S[2306]), N.x, ref S[2307], (Math.PI / 2d));
_ = J.Set(J.Get(ring_647, N.position, ref S[2309]), N.y, ref S[2310], 0.47d);
_ = J.M(g_643, N.add, ref S[2311], ring_647);
_ = J.Set(self, N.ring, ref S[2312], ring_647);
{ double i_649 = 0d;
for (; (i_649 < 3d); i_649++) { { double a_650 = (((i_649 / 3d) * 6.283d) + 0.5d);
Val m_651 = (Val)new Three.Mesh((Val)new Three.CapsuleGeometry(0.05d, 2d, 4d, 8d), rm_646);
_ = J.M(J.Get(m_651, N.rotation, ref S[2313]), N.set, ref S[2314], 0d, (-a_650), (Math.PI / 2d), "YXZ");
_ = J.M(J.Get(m_651, N.position, ref S[2315]), N.set, ref S[2316], (Lib.Cos(a_650) * 2.3d), 0.46d, (Lib.Sin(a_650) * 2.3d));
_ = J.M(g_643, N.add, ref S[2317], m_651);
} } }
_ = J.Set(self, N.mat, ref S[2318], M_shaders.shiny_9(J.O(L30, 3882844d, 1053215d, 0.18d, 0.15d)));
rk_648 = J.Set(self, N.rimK, ref S[2319], J.O(L31, 0d));
_ = J.Set(J.Get(self, N.mat, ref S[2328]), N.onBeforeCompile, ref S[2329], J.F1((_97, sh_652) => { _ = J.Set(J.Get(sh_652, N.uniforms, ref S[2322]), N.rimK, ref S[2323], rk_648);
_ = J.Set(sh_652, N.fragmentShader, ref S[2327], J.M(J.M(J.Get(sh_652, N.fragmentShader, ref S[2324]), N.replace, ref S[2325], "#include <common>", "#include <common>\nuniform float rimK;"), N.replace, ref S[2326], "#include <opaque_fragment>", "float gf = clamp(dot(normal, normalize(vViewPosition)), 0.0, 1.0); outgoingLight += mix(vec3(0.30, 0.34, 0.62), vec3(1.0, 0.62, 0.28), rimK) * (pow(1.0 - gf, 2.0) * 0.55 + 0.10 * smoothstep(0.75, 1.0, gf));\n#include <opaque_fragment>"));
return default(Val);
}));
_ = J.Set(J.Get(self, N.mat, ref S[2331]), N.customProgramCacheKey, ref S[2332], J.F0((_98) => (Val)("heartgem")));
_ = J.Set(self, N.crystal, ref S[2334], (Val)new Three.Mesh(J.C(gemGeo_85), J.Get(self, N.mat, ref S[2333])));
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2337]), N.position, ref S[2338]), N.y, ref S[2339], 5d);
_ = J.Set(J.Get(self, N.crystal, ref S[2341]), N.castShadow, ref S[2342], true);
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2345]), N.userData, ref S[2346]), N.crisp, ref S[2347], true);
_ = J.M(g_643, N.add, ref S[2348], J.Get(self, N.crystal, ref S[2349]));
_ = J.Set(self, N.shards, ref S[2350], J.A());
{ double i_653 = 0d;
for (; (i_653 < 5d); i_653++) { { Val s_654 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.35d, 0d), J.Get(self, N.mat, ref S[2351]));
_ = J.M(g_643, N.add, ref S[2352], s_654);
_ = J.M(J.Get(self, N.shards, ref S[2353]), N.push, ref S[2354], s_654);
} } }
_ = J.Set(self, N.glow, ref S[2355], M_fx.glowSprite_24((Val)(16765562d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[2358]), N.position, ref S[2359]), N.y, ref S[2360], 5d);
_ = J.M(g_643, N.add, ref S[2361], J.Get(self, N.glow, ref S[2362]));
_ = J.Set(self, N.runes, ref S[2363], J.A());
{ double i_655 = 0d;
for (; (i_655 < 3d); i_655++) { { double a_656 = (((i_655 / 3d) * 6.283d) + 0.5d);
Val st_657 = (Val)new Three.Mesh(J.C(steleGeo_86), stone_644);
_ = J.M(J.Get(st_657, N.position, ref S[2364]), N.set, ref S[2365], (Lib.Cos(a_656) * 4.3d), 0.35d, (Lib.Sin(a_656) * 4.3d));
_ = J.Set(J.Get(st_657, N.rotation, ref S[2367]), N.y, ref S[2368], (-a_656));
_ = J.Set(st_657, N.castShadow, ref S[2370], J.Set(st_657, N.receiveShadow, ref S[2369], true));
_ = J.M(g_643, N.add, ref S[2371], st_657);
Val m_658 = (Val)new Three.Mesh(J.C(glyphGeo_87, i_655), (Val)new Three.MeshBasicMaterial(J.O(L10, 2895428d)));
_ = J.M(J.Get(m_658, N.position, ref S[2372]), N.copy, ref S[2373], J.Get(st_657, N.position, ref S[2374]));
_ = J.Set(J.Get(m_658, N.rotation, ref S[2376]), N.y, ref S[2377], (-a_656));
_ = J.M(g_643, N.add, ref S[2378], m_658);
_ = J.M(J.Get(self, N.runes, ref S[2379]), N.push, ref S[2380], m_658);
} } }
_ = J.M(scene_641, N.add, ref S[2381], g_643);
_ = J.Set(self, N.obj, ref S[2382], g_643);
_ = J.M(M_world.colliders_141, N.push, ref S[2383], J.O(L11, J.X(pos_640, ref S[2384]), J.Z(pos_640, ref S[2385]), (1.2d * J.N(scale_642)), (J.Yn(pos_640, ref S[2386]) + (1.2d * J.N(scale_642)))));
return default(Val);
}
public static Val Heart_88_setProgress(Val self, Val n_659) { _ = J.M(J.Get(self, N.runes, ref S[2387]), N.forEach, ref S[2388], J.F2((_100, r_660, i_661) => J.M(J.Get(J.Get(r_660, N.material, ref S[2389]), N.color, ref S[2390]), N.set, ref S[2391], (J.Lt(i_661, n_659) ? 16761962d : 2895428d))));
if (((J.N(n_659) >= 3d) && !J.T(J.Get(self, N.ready, ref S[2392])))) { _ = J.Set(self, N.ready, ref S[2393], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.ring, ref S[2394]), N.material, ref S[2395]), N.color, ref S[2396]), N.set, ref S[2397], 16765562d);
}
return default(Val);
}
public static Val Heart_88_update(Val self, Val dt_662, Val G_663) { double lvl_664 = default(double);
_ = J.Set(self, N.t, ref S[2399], J.Add(J.Get(self, N.t, ref S[2398]), dt_662));
lvl_664 = (J.T(J.Get(self, N.awake, ref S[2400])) ? 1d : (J.T(J.Get(self, N.ready, ref S[2401])) ? (0.45d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2402])) * 3d)) * 0.15d)) : 0.03d));
_ = J.Set(J.Tmp(out Val t178, J.Get(J.Get(self, N.crystal, ref S[2403]), N.rotation, ref S[2404])), N.y, ref S[2408], (J.Yn(t178, ref S[2405]) + (J.N(dt_662) * (J.T(J.Get(self, N.awake, ref S[2406])) ? 0.9d : (J.T(J.Get(self, N.ready, ref S[2407])) ? 0.5d : 0.12d)))));
_ = J.Set(J.Get(J.Get(self, N.crystal, ref S[2412]), N.position, ref S[2413]), N.y, ref S[2414], (5d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2411])) * 1.3d)) * 0.3d)));
_ = J.Set(J.Get(self, N.rimK, ref S[2416]), N.value, ref S[2417], Lib.Min(1d, (lvl_664 * 1.6d)));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2418]), N.emissive, ref S[2419]), N.setRGB, ref S[2420], ((1d * lvl_664) * 1.6d), ((0.62d * lvl_664) * 1.6d), ((0.3d * lvl_664) * 1.6d));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[2421]), N.color, ref S[2422]), N.setHex, ref S[2423], (J.T(J.Get(self, N.awake, ref S[2424])) ? 16767392d : (J.T(J.Get(self, N.ready, ref S[2425])) ? 9075340d : 3882844d)));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[2426]), N.scale, ref S[2427]), N.setScalar, ref S[2428], ((lvl_664 > 0.1d) ? ((7d + (lvl_664 * 12d)) + Lib.Sin((J.N(J.Get(self, N.t, ref S[2429])) * 2d))) : 0.01d));
_ = J.M(J.Get(self, N.shards, ref S[2430]), N.forEach, ref S[2431], J.F2((_102, s_665, i_666) => { double a_667 = ((J.N(J.Get(self, N.t, ref S[2432])) * (0.5d + lvl_664)) + (J.N(i_666) * 1.256d));
_ = J.M(J.Get(s_665, N.position, ref S[2433]), N.set, ref S[2434], (Lib.Cos(a_667) * 2.6d), (5d + (Lib.Sin(J.N(J.Add((Val)((a_667 * 1.7d)), i_666))) * 1.2d)), (Lib.Sin(a_667) * 2.6d));
_ = J.M(J.Get(s_665, N.rotation, ref S[2435]), N.set, ref S[2436], a_667, (a_667 * 1.3d), 0d);
return default(Val);
}));
if (((J.T(J.Get(self, N.ready, ref S[2437])) || J.T(J.Get(self, N.awake, ref S[2438]))) && (Lib.Random() < (J.N(dt_662) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_31, N.set, ref S[2439], (J.Xn(J.Get(self, N.pos, ref S[2440]), ref S[2441]) + ((Lib.Random() - 0.5d) * 6d)), (J.Yn(J.Get(self, N.pos, ref S[2442]), ref S[2443]) + 0.5d), (J.Zn(J.Get(self, N.pos, ref S[2444]), ref S[2445]) + ((Lib.Random() - 0.5d) * 6d))), J.O(L6, 0d, (1.5d + (Lib.Random() * 2d)), 0d), J.O(L13, 16765562d, 1.6d, 0.3d, 0.2d));
}
return default(Val);
}
public static Val Keeper_89_ctor(Val self, Val who_668, Val pos_669, Val scene_670) { Val L_671 = M_cast.looks_33(who_668);
Val p_672 = J.Set(self, N.person, ref S[2446], J.New((Val)M_cast.Person_23, L_671));
_ = J.Set(self, N.pos, ref S[2448], J.M(pos_669, N.clone, ref S[2447]));
_ = J.Set(self, N.model, ref S[2450], J.Get(p_672, N.scene, ref S[2449]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[2451]), N.scale, ref S[2452]), N.setScalar, ref S[2453], (J.T(out double t181, J.Gn(L_671, N.scale, ref S[2454])) ? t181 : 0.84d));
_ = J.M(J.Get(J.Get(self, N.model, ref S[2455]), N.position, ref S[2456]), N.copy, ref S[2457], pos_669);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[2460]), N.rotation, ref S[2461]), N.y, ref S[2462], 0.6d);
_ = J.Set(self, N.mixer, ref S[2464], (Val)new Three.AnimationMixer(J.Get(self, N.model, ref S[2463])));
Val act_673(string n_674) { Val c_675 = J.M(M_cast.animations_24(), N.find, ref S[2465], J.F1((_105, a_676) => (Val)(J.Eq(J.Get(a_676, N.name, ref S[2466]), (Val)(n_674)))));
return (J.T(out Val t183, c_675) ? J.M(J.Get(self, N.mixer, ref S[2467]), N.clipAction, ref S[2468], c_675) : t183);
}
_ = J.Set(self, N.idle, ref S[2469], act_673("Idle"));
_ = J.Set(self, N.cheer, ref S[2470], act_673("Cheer"));
if (J.NN(out Val t184, J.Get(self, N.idle, ref S[2471]))) { _ = J.M(t184, N.play, ref S[2472]); }
_ = J.M(J.Get(self, N.mixer, ref S[2473]), N.setTime, ref S[2474], (Lib.Random() * 2d));
_ = J.Set(self, N.cheerT, ref S[2475], 0d);
_ = J.Set(self, N.met, ref S[2476], false);
if (J.T(J.Get(L_671, N.staff, ref S[2477]))) { _ = J.Set(self, N.staff, ref S[2479], M_hero.makeStaff_18(J.Get(L_671, N.staff, ref S[2478])));
_ = J.M(J.Get(J.Get(p_672, N.b, ref S[2480]), N.handslotr, ref S[2481]), N.add, ref S[2482], J.Get(self, N.staff, ref S[2483]));
_ = J.Set(self, N.flame, ref S[2484], J.New((Val)M_hero.Flame_19, 16760928d));
_ = J.M(scene_670, N.add, ref S[2485], J.Get(J.Get(self, N.flame, ref S[2486]), N.g, ref S[2487]));
_ = J.Set(J.Get(J.Get(J.Get(self, N.flame, ref S[2491]), N.g, ref S[2492]), N.userData, ref S[2493]), N.global, ref S[2494], false);
_ = J.M(J.Get(J.Get(J.Get(self, N.flame, ref S[2495]), N.g, ref S[2496]), N.position, ref S[2497]), N.copy, ref S[2498], pos_669);
}
_ = J.M(scene_670, N.add, ref S[2499], J.Get(self, N.model, ref S[2500]));
_ = J.M(M_world.colliders_141, N.push, ref S[2501], J.O(L11, J.X(pos_669, ref S[2502]), J.Z(pos_669, ref S[2503]), 0.6d, (J.Yn(pos_669, ref S[2504]) + 2d)));
return default(Val);
}
public static Val Keeper_89_greet(Val self) { if ((!J.T(J.Get(self, N.cheer, ref S[2505])) || (J.Gn(self, N.cheerT, ref S[2507]) > 0d))) { return default(Val);
}
_ = J.Set(self, N.cheerT, ref S[2511], Lib.Min(1.6d, J.Gn(J.M(J.Get(self, N.cheer, ref S[2508]), N.getClip, ref S[2509]), N.duration, ref S[2510])));
_ = J.M(J.M(J.Get(self, N.cheer, ref S[2512]), N.reset, ref S[2513]), N.setLoop, ref S[2514], Three.LoopOnce, 1d);
_ = J.Set(J.Get(self, N.cheer, ref S[2516]), N.clampWhenFinished, ref S[2517], true);
_ = J.M(J.M(J.Get(self, N.cheer, ref S[2518]), N.crossFadeFrom, ref S[2519], J.Get(self, N.idle, ref S[2520]), 0.2d, false), N.play, ref S[2521]);
return default(Val);
}
public static Val Keeper_89_update(Val self, Val dt_677, Val G_678) { double dx_679 = (J.Xn(J.Get(J.Get(G_678, N.player, ref S[2522]), N.pos, ref S[2523]), ref S[2524]) - J.Xn(J.Get(self, N.pos, ref S[2525]), ref S[2526]));
double dz_680 = (J.Zn(J.Get(J.Get(G_678, N.player, ref S[2527]), N.pos, ref S[2528]), ref S[2529]) - J.Zn(J.Get(self, N.pos, ref S[2530]), ref S[2531]));
double d_681 = Lib.Hypot(dx_679, dz_680, (J.Yn(J.Get(J.Get(G_678, N.player, ref S[2532]), N.pos, ref S[2533]), ref S[2534]) - J.Yn(J.Get(self, N.pos, ref S[2535]), ref S[2536])));
if ((d_681 > 70d)) { _ = J.Set(self, N.met, ref S[2537], false);
return default(Val);
}
_ = J.M(J.Get(self, N.mixer, ref S[2538]), N.update, ref S[2539], dt_677);
if ((d_681 < 9d)) { double dd_683 = (Lib.Atan2(dx_679, dz_680) - J.Yn(J.Get(J.Get(self, N.model, ref S[2540]), N.rotation, ref S[2541]), ref S[2542]));
_ = (dd_683 = Lib.Atan2(Lib.Sin(dd_683), Lib.Cos(dd_683)));
_ = J.Set(J.Tmp(out Val t187, J.Get(J.Get(self, N.model, ref S[2543]), N.rotation, ref S[2544])), N.y, ref S[2546], (J.Yn(t187, ref S[2545]) + (dd_683 * Lib.Min(1d, (J.N(dt_677) * 4d)))));
}
if (((d_681 < 6d) && !J.T(J.Get(self, N.met, ref S[2547])))) { _ = J.Set(self, N.met, ref S[2548], true);
_ = J.M(self, N.greet, ref S[2549]);
}
if (((J.Gn(self, N.cheerT, ref S[2551]) > 0d) && (J.Set(self, N.cheerT, ref S[2555], (J.Gn(self, N.cheerT, ref S[2554]) - J.N(dt_677))) <= 0d))) { _ = J.M(J.M(J.Get(self, N.idle, ref S[2556]), N.reset, ref S[2557]), N.play, ref S[2558]);
_ = J.M(J.Get(self, N.idle, ref S[2559]), N.crossFadeFrom, ref S[2560], J.Get(self, N.cheer, ref S[2561]), 0.3d, false);
}
Val p_682 = J.Get(self, N.person, ref S[2562]);
_ = J.Set(p_682, N.joy, ref S[2565], (J.Gn(p_682, N.joy, ref S[2563]) + ((((d_681 < 5d) ? 0.6d : 0d) - J.Gn(p_682, N.joy, ref S[2564])) * Lib.Min(1d, (J.N(dt_677) * 3d)))));
_ = J.M(p_682, N.update, ref S[2566], dt_677);
if (J.T(J.Get(self, N.staff, ref S[2567]))) { Val S_684 = J.Get(self, N.staff, ref S[2568]);
Val sl_685 = J.Get(S_684, N.parent, ref S[2569]);
double k_686 = ((J.Gn(self, N.cheerT, ref S[2571]) > 0d) ? 0d : 1d);
_ = J.Set(self, N.sw, ref S[2574], J.Add((J.NN(out Val t188, J.Get(self, N.sw, ref S[2572])) ? t188 : (Val)(1d)), (Val)(((k_686 - J.N((J.NN(out Val t189, J.Get(self, N.sw, ref S[2573])) ? t189 : (Val)(1d)))) * Lib.Min(1d, (J.N(dt_677) * 8d))))));
_ = J.M(J.Get(self, N.model, ref S[2575]), N.updateWorldMatrix, ref S[2576], true, true);
_ = J.M(J.M(sl_685, N.getWorldQuaternion, ref S[2577], kq1_90), N.invert, ref S[2578]);
_ = J.M(J.Get(self, N.model, ref S[2579]), N.getWorldQuaternion, ref S[2580], kq2_91);
_ = J.M(J.M(kq1_90, N.multiply, ref S[2581], kq2_91), N.multiply, ref S[2582], J.M(kq2_91, N.setFromEuler, ref S[2583], J.M(ke_93, N.set, ref S[2584], 0.05d, 0.2d, 0.1d, "YXZ")));
_ = J.M(J.Get(S_684, N.quaternion, ref S[2585]), N.slerpQuaternions, ref S[2586], kq3_92, kq1_90, J.Get(self, N.sw, ref S[2587]));
double h_687 = J.Yn(J.M(J.Get(self, N.model, ref S[2588]), N.worldToLocal, ref S[2589], J.M(sl_685, N.getWorldPosition, ref S[2590], kv_94)), ref S[2591]);
_ = J.M(J.M(J.Get(S_684, N.position, ref S[2592]), N.set, ref S[2593], 0d, (J.N(J.Get(self, N.sw, ref S[2594])) * (0.87d - h_687)), 0d), N.applyQuaternion, ref S[2595], J.Get(S_684, N.quaternion, ref S[2596]));
_ = J.M(S_684, N.updateMatrixWorld, ref S[2597], true);
_ = J.M(S_684, N.localToWorld, ref S[2598], J.M(J.Get(J.Get(J.Get(self, N.flame, ref S[2599]), N.g, ref S[2600]), N.position, ref S[2601]), N.copy, ref S[2602], J.Get(J.Get(S_684, N.userData, ref S[2603]), N.top, ref S[2604])));
_ = J.M(J.Get(self, N.flame, ref S[2605]), N.update, ref S[2606], J.Get(G_678, N.time, ref S[2607]), 1.2d);
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[2612]), N.g, ref S[2613]), N.visible, ref S[2614], J.Get(J.Get(self, N.model, ref S[2610]), N.visible, ref S[2611]));
}
return default(Val);
}
public static Val beacon_35(double color_96) { Val m_97 = (Val)new Three.Mesh(beaconGeo_34, (Val)new Three.MeshBasicMaterial(J.O(L32, color_96, true, 0.1d, Three.AdditiveBlending, false, Three.DoubleSide, false)));
_ = J.Set(m_97, N.renderOrder, ref S[2615], 18d);
return m_97;
}
public static Val wispShape_37(Val kind_98) { if (J.T(J.GetK(wispGeo_36, kind_98))) { return J.GetK(wispGeo_36, kind_98);
}
Val lathe_99(Val pts_103, double n_104) => (Val)new Three.LatheGeometry(J.M(J.M((Val)new Three.SplineCurve(J.M(pts_103, N.map, ref S[2616], J.F1((_111, p111_0) => { Val x_105 = J.At(p111_0, 0d);
Val y_106 = J.At(p111_0, 1d);
return (Val)new Three.Vector2(x_105, y_106); }))), N.getPoints, ref S[2617], 26d), N.map, ref S[2618], J.F1((_112, v_107) => (Val)new Three.Vector2(Lib.Max(0.0005d, J.Xn(v_107, ref S[2619])), J.Y(v_107, ref S[2620])))), n_104);
Val bend_100(Val g_108, Val f_109) { Val p_110 = J.Get(J.Get(g_108, N.attributes, ref S[2621]), N.position, ref S[2622]);
{ double i_111 = 0d;
for (; (i_111 < J.N(J.Get(p_110, N.count, ref S[2624]))); i_111++) { { Val t191 = J.C(f_109, J.M(p_110, N.getX, ref S[2625], i_111), J.M(p_110, N.getY, ref S[2626], i_111), J.M(p_110, N.getZ, ref S[2627], i_111));
Val x_112 = J.At(t191, 0d);
Val y_113 = J.At(t191, 1d);
Val z_114 = J.At(t191, 2d);
_ = J.M(p_110, N.setXYZ, ref S[2628], i_111, x_112, y_113, z_114);
} } }
_ = J.M(g_108, N.computeVertexNormals, ref S[2629]);
return g_108;
}
Val body_101 = default(Val);
Val extra_102 = Val.Null;
if (J.Eq(kind_98, (Val)("ember"))) { _ = (body_101 = bend_100(lathe_99(J.A(J.A(0d, (-0.44d)), J.A(0.24d, (-0.4d)), J.A(0.4d, (-0.2d)), J.A(0.41d, 0.02d), J.A(0.3d, 0.26d), J.A(0.15d, 0.48d), J.A(0.05d, 0.66d), J.A(0d, 0.76d)), 28d), J.F3((_114, x_115, y_116, z_117) => { double a_118 = Lib.Atan2(J.N(z_117), J.N(x_115));
double t_119 = Lib.Max(0d, (J.N(y_116) - 0.05d));
double k_120 = (1d + ((0.12d * Lib.Cos((a_118 * 5d))) * Lib.Min(1d, (t_119 * 3d))));
return J.A(((J.N(x_115) * k_120) + ((t_119 * t_119) * 0.42d)), y_116, ((J.N(z_117) * k_120) - ((t_119 * t_119) * 0.12d)));
})));
} else if (J.Eq(kind_98, (Val)("gale"))) { _ = (body_101 = bend_100(lathe_99(J.A(J.A(0d, (-0.36d)), J.A(0.25d, (-0.33d)), J.A(0.4d, (-0.14d)), J.A(0.4d, 0.08d), J.A(0.27d, 0.28d), J.A(0.1d, 0.36d), J.A(0d, 0.37d)), 28d), J.F3((_115, x_122, y_123, z_124) => { double a_125 = Lib.Atan2(J.N(z_124), J.N(x_122));
double k_126 = (1d + (0.05d * Lib.Sin(((a_125 * 1d) + (J.N(y_123) * 16d)))));
return J.A((J.N(x_122) * k_126), y_123, (J.N(z_124) * k_126));
})));
Val pts_121 = J.A();
{ double i_127 = 0d;
for (; (i_127 <= 26d); i_127++) { { double t_128 = (i_127 / 26d);
double a_129 = (t_128 * 7.4d);
double r_130 = (0.34d * (1d - (t_128 * 0.78d)));
_ = J.M(pts_121, N.push, ref S[2630], (Val)new Three.Vector3((((Lib.Cos(a_129) * r_130) + 0.02d) - (0.24d * (1d - t_128))), ((0.36d + ((Lib.Sin(a_129) * r_130) * 0.75d)) + 0.1d), (-0.05d)));
} } }
_ = (extra_102 = (Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(pts_121), 48d, 0.055d, 8d));
} else if (J.Eq(kind_98, (Val)("terra"))) { _ = (body_101 = bend_100((Val)new Three.SphereGeometry(0.42d, 32d, 22d), J.F3((_116, x_133, y_134, z_135) => { double n_136 = (((Lib.Sin(((J.N(x_133) * 7d) + 1d)) * Lib.Sin((J.N(y_134) * 6d))) * Lib.Sin(((J.N(z_135) * 7d) + 2d))) * 0.05d);
double k_137 = (0.95d + n_136);
return J.A(((J.N(x_133) * k_137) * 1.06d), Lib.Max((-0.33d), ((J.N(y_134) * 0.92d) * k_137)), (J.N(z_135) * k_137));
})));
Val leaf_131(double rz_138, double l_139) { Val g_140 = (Val)new Three.SphereGeometry(1d, 12d, 8d);
_ = J.M(g_140, N.scale, ref S[2631], (0.1d * l_139), (0.25d * l_139), 0.03d);
_ = J.M(g_140, N.translate, ref S[2632], 0d, (0.25d * l_139), 0d);
_ = J.M(g_140, N.rotateZ, ref S[2633], rz_138);
_ = J.M(g_140, N.translate, ref S[2634], 0d, 0.46d, 0d);
return g_140;
}
Val st_132 = J.M((Val)new Three.CylinderGeometry(0.02d, 0.03d, 0.2d, 6d), N.translate, ref S[2635], 0d, 0.42d, 0d);
_ = (extra_102 = J.A(leaf_131(0.75d, 1d), leaf_131((-0.65d), 0.85d), st_132));
} else { _ = (body_101 = bend_100(lathe_99(J.A(J.A(0d, (-0.42d)), J.A(0.26d, (-0.38d)), J.A(0.42d, (-0.18d)), J.A(0.4d, 0.06d), J.A(0.24d, 0.32d), J.A(0.1d, 0.52d), J.A(0.02d, 0.68d), J.A(0d, 0.72d)), 28d), J.F3((_118, x_141, y_142, z_143) => { double t_144 = Lib.Max(0d, (J.N(y_142) - 0.2d));
return J.A((J.N(x_141) - ((t_144 * t_144) * 0.5d)), y_142, z_143);
})));
}


return J.SetK(wispGeo_36, kind_98, J.O(L33, body_101, (J.T(out Val t192, extra_102) ? (J.T(Lib.Array_isArray(extra_102)) ? extra_102 : J.A(extra_102)) : t192)));
}
public static Val wispMat_38(Val hex_145, Val p119_1) { Val o_146 = J.Def(p119_1) ? p119_1 : (Val)J.O0();
Val m_147 = (Val)new Three.ShaderMaterial(J.O(L34, true, Three.FrontSide, J.O(L35, J.O(L31, (Val)new Three.Color(hex_145)), J.O(L31, (Val)new Three.Color((J.NN(out Val t193, J.Get(o_146, N.dark, ref S[2636])) ? t193 : hex_145))), J.O(L31, (Val)new Three.Color((J.NN(out Val t194, J.Get(o_146, N.hot, ref S[2637])) ? t194 : (Val)(16777215d)))), J.O(L31, (J.NN(out Val t195, J.Get(o_146, N.k, ref S[2638])) ? t195 : (Val)(0.6d))), J.O(L31, 1d), J.O(L31, 0d), J.O(L31, 0d), J.O(L31, (J.NN(out Val t196, J.Get(o_146, N.wob, ref S[2639])) ? t196 : (Val)(0d)))), "uniform float t, wob; varying vec3 vN, vV; varying float vY; void main() { vec3 p = position; float h = max(0.0, p.y); p.x += sin(t * 7.0 + p.y * 7.0) * wob * h; p.z += cos(t * 5.6 + p.y * 6.0) * wob * h * 0.7; vY = position.y; vN = normalize(normalMatrix * normal); vec4 mv = modelViewMatrix * vec4(p, 1.0); vV = normalize(-mv.xyz); gl_Position = projectionMatrix * mv; }", J.M((Val)("uniform vec3 c, d, hot; uniform float k, op, flash; varying vec3 vN, vV; varying float vY; void main() { vec3 n = normalize(vN); float up = n.y * 0.5 + 0.5, f = max(0.0, dot(n, vV)); vec3 col = mix(d, c, smoothstep(0.05, 0.85, up * 0.7 + f * 0.35)); col = mix(col, hot, k * smoothstep(0.35, 1.0, f) * smoothstep(0.35, -0.3, vY)); col += hot * pow(1.0 - f, 2.5) * 0.35; col += vec3(0.85) * pow(max(0.0, dot(n, normalize(vec3(-0.35, 0.75, 0.55)))), 26.0) * 0.45; col = mix(col, vec3(1.0), flash * 0.45); gl_FragColor = vec4(col, op); #include <tonemapping_fragment>\n#include <colorspace_fragment>\n }"), N.replace, ref S[2640], " #include <tone", "\n#include <tone")));
return m_147;
}
public static Val eyeM_42() => (Val)new Three.MeshBasicMaterial(J.O(L36, 2760752d, true, false));
public static Val glintM_43() => (Val)new Three.MeshBasicMaterial(J.O(L36, 16777215d, true, false));
public static Val blushM_44(double c_148) => (Val)new Three.MeshBasicMaterial(J.O(L37, c_148, true, 0.5d, false, false));
public static Val sparkTexture_53() { Val c_283 = J.M(Lib.g_document, N.createElement, ref S[2641], "canvas");
_ = J.Set(c_283, N.width, ref S[2643], J.Set(c_283, N.height, ref S[2642], 64d));
Val x_284 = J.M(c_283, N.getContext, ref S[2644], "2d");
Val gr_285 = J.M(x_284, N.createRadialGradient, ref S[2645], 32d, 30d, 2d, 32d, 32d, 28d);
_ = J.M(gr_285, N.addColorStop, ref S[2646], 0d, "#fff");
_ = J.M(gr_285, N.addColorStop, ref S[2647], 0.5d, "#ffd0ea");
_ = J.M(gr_285, N.addColorStop, ref S[2648], 1d, "rgba(255,200,230,0)");
_ = J.Set(x_284, N.fillStyle, ref S[2649], gr_285);
_ = J.M(x_284, N.beginPath, ref S[2650]);
_ = J.M(x_284, N.arc, ref S[2651], 32d, 32d, 29d, 0d, 7d);
_ = J.M(x_284, N.fill, ref S[2652]);
_ = J.Set(x_284, N.fillStyle, ref S[2653], "#3a2a40");
{ Arr t197 = (kept57 ??= J.It(J.A(24d, 40d))); for (int it197 = 0; it197 < t197.n; it197++) { Val ex_287 = t197.a[it197];
{ _ = J.M(x_284, N.beginPath, ref S[2654]);
_ = J.M(x_284, N.arc, ref S[2655], ex_287, 31d, 3.4d, 0d, 7d);
_ = J.M(x_284, N.fill, ref S[2656]);
} } }
Val t_286 = (Val)new Three.CanvasTexture(c_283);
_ = J.Set(t_286, N.colorSpace, ref S[2657], Three.SRGBColorSpace);
return t_286;
}
public static Val gloomMat_59(Val p124_0) { Val o_343 = J.Def(p124_0) ? p124_0 : (Val)J.O0();
Val rim_345 = default(Val);
Val m_344 = (Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, 2366262d).Put(N.emissive, 1576750d).Spread(o_343));
rim_345 = (Val)new Three.Color((J.NN(out Val t198, J.Get(o_343, N.rim, ref S[2658])) ? J.N(t198) : 9399551d));
_ = J.Delete(m_344, "rim");
_ = J.Set(m_344, N.onBeforeCompile, ref S[2666], J.F1((_125, sh_346) => { _ = J.Set(J.Get(sh_346, N.uniforms, ref S[2660]), N.uRim, ref S[2661], J.O(L31, rim_345));
_ = J.Set(sh_346, N.fragmentShader, ref S[2665], J.M(J.M(J.Get(sh_346, N.fragmentShader, ref S[2662]), N.replace, ref S[2663], "#include <common>", "#include <common>\nuniform vec3 uRim;"), N.replace, ref S[2664], "#include <opaque_fragment>", "float rimF = 1.0 - clamp(dot(normalize(vNormal) * (gl_FrontFacing ? 1.0 : -1.0), normalize(vViewPosition)), 0.0, 1.0); outgoingLight += uRim * (pow(rimF, 2.6) * 0.75 + pow(rimF, 9.0) * 0.6);\n#include <opaque_fragment>"));
return default(Val);
}));
_ = J.Set(m_344, N.customProgramCacheKey, ref S[2667], J.F0((_126) => (Val)("gloom")));
return m_344;
}
public static Val sootGeo_60(double r_347, Val tufts_348, double flat_349) { Val g_350 = (Val)new Three.SphereGeometry(r_347, 40d, 28d);
Val p_351 = J.Get(J.Get(g_350, N.attributes, ref S[2668]), N.position, ref S[2669]);
Val v_352 = (Val)new Three.Vector3();
Val d_353 = (Val)new Three.Vector3();
Val o_354 = (Val)new Three.Vector3();
{ double i_356 = 0d;
for (; (i_356 < J.N(J.Get(p_351, N.count, ref S[2671]))); i_356++) { { _ = J.M(v_352, N.fromBufferAttribute, ref S[2672], p_351, i_356);
Val n_357 = J.M(J.M(o_354, N.copy, ref S[2673], v_352), N.divideScalar, ref S[2674], r_347);
double y0_358 = J.Yn(v_352, ref S[2675]);
if ((J.Yn(v_352, ref S[2677]) < 0d)) { _ = J.Set(v_352, N.y, ref S[2679], (J.Yn(v_352, ref S[2678]) * flat_349));
}
double bump_359 = (((Lib.Sin(((J.Xn(n_357, ref S[2680]) * 5d) + 1d)) * Lib.Sin(((J.Zn(n_357, ref S[2681]) * 5d) + 2d))) * 0.03d) * r_347);
_ = J.M(v_352, N.addScaledVector, ref S[2682], n_357, bump_359);
{ Arr t200 = J.It(tufts_348); for (int it200 = 0; it200 < t200.n; it200++) { Val a_360 = J.At(t200.a[it200], 0d);
Val out_361 = J.At(t200.a[it200], 1d);
Val len_362 = J.At(t200.a[it200], 2d);
Val w_363 = J.At(t200.a[it200], 3d);
{ _ = J.M(d_353, N.set, ref S[2683], (Lib.Cos(J.N(a_360)) * Lib.Sin(J.N(out_361))), Lib.Cos(J.N(out_361)), (Lib.Sin(J.N(a_360)) * Lib.Sin(J.N(out_361))));
double k_364 = Lib.Max(0d, (1d - (Math.Acos(Lib.Max((-1d), Lib.Min(1d, J.N(J.M(n_357, N.dot, ref S[2684], d_353))))) / J.N(w_363))));
double h_365 = ((((k_364 * k_364) * (3d - (2d * k_364))) * k_364) * J.N(len_362));
_ = J.M(v_352, N.addScaledVector, ref S[2685], d_353, h_365);
_ = J.Set(v_352, N.z, ref S[2687], (J.Zn(v_352, ref S[2686]) - (((h_365 * h_365) * 0.55d) / r_347)));
_ = J.Set(v_352, N.x, ref S[2689], (J.Xn(v_352, ref S[2688]) + ((((Lib.Sin(J.N(a_360)) * h_365) * h_365) * 0.25d) / r_347)));
} } }
_ = J.M(p_351, N.setXYZ, ref S[2690], i_356, J.X(v_352, ref S[2691]), J.Y(v_352, ref S[2692]), J.Z(v_352, ref S[2693]));
} } }
_ = J.M(g_350, N.computeVertexNormals, ref S[2694]);
Val n_355 = J.Get(J.Get(g_350, N.attributes, ref S[2695]), N.normal, ref S[2696]);
{ double y_366 = 0d;
for (; (y_366 <= 28d); y_366++) { { double a_367 = (y_366 * 41d);
double b_368 = (a_367 + 40d);
_ = J.M(J.M(J.M(v_352, N.fromBufferAttribute, ref S[2697], n_355, a_367), N.add, ref S[2698], J.M(d_353, N.fromBufferAttribute, ref S[2699], n_355, b_368)), N.normalize, ref S[2700]);
_ = J.M(n_355, N.setXYZ, ref S[2701], a_367, J.X(v_352, ref S[2702]), J.Y(v_352, ref S[2703]), J.Z(v_352, ref S[2704]));
_ = J.M(n_355, N.setXYZ, ref S[2705], b_368, J.X(v_352, ref S[2706]), J.Y(v_352, ref S[2707]), J.Z(v_352, ref S[2708]));
} } }
return g_350;
}
public static Val sulkEye_61(double r_369, Val s_370, double lid_371, double slant_372) { Val g_373 = (Val)new Three.SphereGeometry(r_369, 18d, 14d);
Val p_374 = J.Get(J.Get(g_373, N.attributes, ref S[2709]), N.position, ref S[2710]);
{ double i_375 = 0d;
for (; (i_375 < J.N(J.Get(p_374, N.count, ref S[2712]))); i_375++) { { double x_376 = J.N(J.M(p_374, N.getX, ref S[2713], i_375));
double top_377 = ((r_369 * lid_371) + ((x_376 * J.N(s_370)) * slant_372));
double y_378 = (J.N(J.M(p_374, N.getY, ref S[2714], i_375)) * 1.15d);
if ((y_378 > top_377)) { _ = (y_378 = top_377);
}
_ = J.M(p_374, N.setXYZ, ref S[2715], i_375, x_376, y_378, (J.N(J.M(p_374, N.getZ, ref S[2716], i_375)) * 0.45d));
} } }
_ = J.M(g_373, N.computeVertexNormals, ref S[2717]);
return g_373;
}
public static Val iceMat_69() => (J.NN(ice0_68) ? ice0_68 : (ice0_68 = M_shaders.shiny_9(J.O(L38, 13955583d, 4159664d, 0.6d, 0.15d, true, 0.6d, true))));
public static Val shellGeo_74() { if (J.T(shellG_73)) { return shellG_73;
}
Val g_434 = (Val)new Three.SphereGeometry(0.95d, 70d, 30d, 0d, (Math.PI * 2d), 0d, 1.72d);
Val p_435 = J.Get(J.Get(g_434, N.attributes, ref S[2718]), N.position, ref S[2719]);
Val c_436 = Lib.New_Float32Array((J.N(J.Get(p_435, N.count, ref S[2720])) * 3d));
Val v_437 = (Val)new Three.Vector3();
{ double i_438 = 0d;
for (; (i_438 < J.N(J.Get(p_435, N.count, ref S[2722]))); i_438++) { { _ = J.M(v_437, N.fromBufferAttribute, ref S[2723], p_435, i_438);
double th_439 = Math.Acos(Lib.Min(1d, (J.Yn(v_437, ref S[2724]) / 0.95d)));
double a_440 = Lib.Atan2(J.Zn(v_437, ref S[2725]), J.Xn(v_437, ref S[2726]));
double row_441 = (th_439 / 0.52d);
double k_442 = Math.Floor(row_441);
Val n_443 = J.At(J.A(1d, 6d, 10d, 12d), Lib.Min(3d, k_442));
double u_444 = (Math.Abs((((((((a_440 / 6.2832d) * J.N(n_443)) + (k_442 * 0.5d)) % 1d) + 1d) % 1d) - 0.5d)) * 2d);
double w_445 = (Math.Abs(((row_441 - k_442) - 0.5d)) * 2d);
double e_446 = (J.T(k_442) ? Lib.Max(Math.Pow(u_444, 6d), Math.Pow(w_445, 5d)) : (Math.Pow(w_445, 5d) * ((row_441 > 0.5d) ? 1d : 0d)));
double q_447 = (1d - (0.55d * e_446));
_ = J.M(v_437, N.multiplyScalar, ref S[2727], (1d + (0.05d * (1d - e_446))));
_ = J.M(p_435, N.setXYZ, ref S[2728], i_438, J.X(v_437, ref S[2729]), J.Y(v_437, ref S[2730]), J.Z(v_437, ref S[2731]));
_ = J.SetK(c_436, (i_438 * 3d), J.SetK(c_436, ((i_438 * 3d) + 1d), J.SetK(c_436, ((i_438 * 3d) + 2d), q_447)));
} } }
_ = J.M(g_434, N.setAttribute, ref S[2732], "color", (Val)new Three.BufferAttribute(c_436, 3d));
_ = J.M(g_434, N.computeVertexNormals, ref S[2733]);
return (shellG_73 = g_434);
}
public static Val ui_banner_82(Val G_559, string a_560, string b_561, string c_562) => J.M(G_559, N.banner, ref S[2734], a_560, b_561, c_562);
public static Val once_83(Val f_563) { Val m_564 = default(Val);
m_564 = (Val)J.O0();
return J.F1((_133, p133_0) => { Val k_565 = J.Def(p133_0) ? p133_0 : (Val)(0d);
return (J.NN(out Val t201, J.GetK(m_564, k_565)) ? t201 : (Val)J.SetK(m_564, k_565, J.C(f_563, k_565))); });
}
public static Val populate_95(Val G_688, Val assets_689, Val rand_690) { Val s_691 = default(Val);
Val m_696 = default(Val);
s_691 = J.Get(G_688, N.scene, ref S[2735]);
Val M_692(Val lx_702, Val lz_703, double up_704) => M_world.P_134((Val)("main"), J.N(lx_702), J.N(lz_703), up_704);
_ = J.Set(G_688, N.wisps, ref S[2736], J.O(L0, J.New((Val)Wisp_46, "ember", M_world.P_134((Val)("home"), 5.5d, (-2.5d), 1.5d), s_691), J.New((Val)Wisp_46, "gale", M_world.P_134((Val)("main"), (-26d), (-8d), 1.8d), s_691), J.New((Val)Wisp_46, "terra", M_world.P_134((Val)("main"), (-4d), (-40d), 1.6d), s_691), J.New((Val)Wisp_46, "tide", M_world.P_134((Val)("mist"), (-24d), 6d, 1.6d), s_691)));
_ = J.Set(G_688, N.braziers, ref S[2737], J.A(J.New((Val)Brazier_49, 0d, M_world.P_134((Val)("main"), 6d, 34d, 0d), s_691), J.New((Val)Brazier_49, 1d, M_world.P_134((Val)("main"), 22d, (-30d), 0d), s_691), J.New((Val)Brazier_49, 2d, M_world.P_134((Val)("perch"), 0d, 0d, 0d), s_691)));
_ = J.Set(G_688, N.brambles, ref S[2738], J.A());
{ double i_705 = 0d;
for (; (i_705 < 11d); i_705++) { { double a_706 = ((i_705 / 11d) * 6.283d);
_ = J.M(J.Get(G_688, N.brambles, ref S[2739]), N.push, ref S[2740], J.New((Val)Bramble_58, M_world.PA_136((Val)("main"), 22d, (-30d), (Lib.Cos(a_706) * 4.6d), (Lib.Sin(a_706) * 4.6d), 0d), s_691, rand_690));
} } }
_ = J.Set(G_688, N.heart, ref S[2741], J.New((Val)Heart_88, M_world.P_134((Val)("main"), 0d, 0d, 0d), s_691));
Val Q_693(Val lx_707, Val lz_708, double up_709) => M_world.P_134((Val)("mist"), J.N(lx_707), J.N(lz_708), up_709);
_ = J.Set(G_688, N.springs, ref S[2742], J.A(J.New((Val)Spring_56, 0d, M_world.P_134((Val)("mist"), 4d, 28d, 0d), s_691), J.New((Val)Spring_56, 1d, M_world.P_134((Val)("ledge"), 0d, 0d, 0d), s_691), J.New((Val)Spring_56, 2d, M_world.P_134((Val)("mist"), (-20d), 26d, 0d), s_691)));
{ double i_710 = 0d;
for (; (i_710 < 9d); i_710++) { { double a_711 = ((i_710 / 9d) * 6.283d);
_ = J.M(J.Get(G_688, N.brambles, ref S[2743]), N.push, ref S[2744], J.New((Val)Bramble_58, M_world.PA_136((Val)("mist"), (-20d), 26d, (Lib.Cos(a_711) * 4.3d), (Lib.Sin(a_711) * 4.3d), 0d), s_691, rand_690, 1d));
} } }
_ = J.M(J.Get(G_688, N.brambles, ref S[2745]), N.push, ref S[2746], J.New((Val)Bramble_58, M_world.PA_136((Val)("mist"), (-20d), 26d, (-0.6d), (-0.8d), 0.3d), s_691, rand_690, 1d));
_ = J.Set(G_688, N.seeds, ref S[2747], J.A(J.New((Val)SeedPod_57, M_world.PA_136((Val)("mist"), 14.6d, (-24.6d), (-3.1d), 0.6d, 0d), 0.6d, s_691), J.New((Val)SeedPod_57, M_world.PA_136((Val)("mist"), 14.6d, (-24.6d), 0d, 0d, 0d), 3.6d, s_691), J.New((Val)SeedPod_57, M_world.PA_136((Val)("mist"), 14.6d, (-24.6d), 3d, (-0.6d), 0d), 6.4d, s_691), J.New((Val)SeedPod_57, M_world.P_134((Val)("mist"), (-9d), 9d, 0d), 5.5d, s_691)));
_ = J.Set(G_688, N.heart2, ref S[2748], J.New((Val)Heart_88, M_world.P_134((Val)("mist"), 0d, 0d, 0d), s_691, 0.6d));
Val T_694 = M_world.HUSH_TIERS_81;
Val toward_695(Val a_712, Val b_713, double d_714) { double dx_715 = (J.Gn(b_713, N.lx, ref S[2749]) - J.Gn(a_712, N.lx, ref S[2750]));
double dz_716 = (J.Gn(b_713, N.lz, ref S[2751]) - J.Gn(a_712, N.lz, ref S[2752]));
double l_717 = Lib.Hypot(dx_715, dz_716);
return J.A(((dx_715 / l_717) * d_714), ((dz_716 / l_717) * d_714));
}
{ Val t202 = toward_695(J.At(T_694, 0d), J.O(L39, ((-9d) * J.N(M_world.islandScale_137("hush"))), (1d * J.N(M_world.islandScale_137("hush")))), 8.3d);
Val ox_718 = J.At(t202, 0d);
Val oz_719 = J.At(t202, 1d);
_ = J.M(J.Get(G_688, N.seeds, ref S[2753]), N.push, ref S[2754], J.New((Val)SeedPod_57, M_world.PW_135("hush", J.N(J.Add(J.Get(J.At(T_694, 0d), N.lx, ref S[2755]), ox_718)), J.N(J.Add(J.Get(J.At(T_694, 0d), N.lz, ref S[2756]), oz_719)), 0d), 0.5d, s_691, 24d));
}
{ double k_720 = 0d;
for (; (k_720 < 4d); k_720++) { { Val t203 = toward_695(J.At(T_694, k_720), ((k_720 < 3d) ? J.At(T_694, (k_720 + 1d)) : J.O(L39, 0d, 0d)), ((k_720 < 3d) ? 5.4d : 5d));
Val ox_721 = J.At(t203, 0d);
Val oz_722 = J.At(t203, 1d);
_ = J.M(J.Get(G_688, N.seeds, ref S[2757]), N.push, ref S[2758], J.New((Val)SeedPod_57, M_world.P_134(J.Get(J.At(T_694, k_720), N.id, ref S[2759]), J.N(ox_721), J.N(oz_722), 0d), 0.5d, s_691, 24d));
} } }
_ = J.Set(G_688, N.arenaLamps, ref S[2760], J.A(J.New((Val)Brazier_49, 10d, M_world.P_134((Val)("arena"), 0d, (-10.5d), 0d), s_691), J.New((Val)Spring_56, 11d, M_world.P_134((Val)("arena"), 10.5d, 0d, 0d), s_691), J.New((Val)Brazier_49, 12d, M_world.P_134((Val)("arena"), 0d, 10.5d, 0d), s_691), J.New((Val)Spring_56, 13d, M_world.P_134((Val)("arena"), (-10.5d), 0d, 0d), s_691)));
_ = J.M(J.Get(G_688, N.arenaLamps, ref S[2761]), N.forEach, ref S[2762], J.F1((_138, l_723) => { _ = J.Set(l_723, N.arena, ref S[2763], true);
return default(Val);
}));
{ Val stoneM_724 = default(Val);
Val capM_725 = default(Val);
stoneM_724 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 7235712d, true)));
capM_725 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 9076634d, true)));
_ = J.Set(G_688, N.arenaCover, ref S[2764], J.A());
Val col_726(Val q_727, double r_728, double h_729, double rot_730) { double gy_731 = J.Yn(q_727, ref S[2765]);
Val geo_732 = (Val)new Three.CylinderGeometry((r_728 * 0.85d), (r_728 * 1.1d), (h_729 + 1d), 8d, 4d);
_ = J.M(geo_732, N.translate, ref S[2766], 0d, (((h_729 + 1d) / 2d) - 1d), 0d);
{ Val pa_736 = J.Get(J.Get(geo_732, N.attributes, ref S[2767]), N.position, ref S[2768]);
{ double i_737 = 0d;
for (; (i_737 < J.N(J.Get(pa_736, N.count, ref S[2770]))); i_737++) { { double x_738 = J.N(J.M(pa_736, N.getX, ref S[2771], i_737));
double y_739 = J.N(J.M(pa_736, N.getY, ref S[2772], i_737));
double z_740 = J.N(J.M(pa_736, N.getZ, ref S[2773], i_737));
double k_741 = ((1d + (Lib.Sin((((x_738 * 7.1d) + (y_739 * 3.3d)) + (rot_730 * 5d))) * 0.06d)) + (Lib.Sin(((z_740 * 5.3d) - (y_739 * 4.1d))) * 0.05d));
_ = J.M(pa_736, N.setX, ref S[2774], i_737, (x_738 * k_741));
_ = J.M(pa_736, N.setZ, ref S[2775], i_737, (z_740 * k_741));
if ((y_739 > (h_729 - 0.2d))) { _ = J.M(pa_736, N.setY, ref S[2776], i_737, (y_739 + (Lib.Sin((((x_738 * 3d) + (z_740 * 2d)) + rot_730)) * 0.18d)));
}
} } }
_ = J.M(geo_732, N.computeVertexNormals, ref S[2777]);
}
Val m_733 = (Val)new Three.Mesh(geo_732, stoneM_724);
_ = J.M(J.Get(m_733, N.position, ref S[2778]), N.set, ref S[2779], J.X(q_727, ref S[2780]), gy_731, J.Z(q_727, ref S[2781]));
_ = J.Set(J.Get(m_733, N.rotation, ref S[2783]), N.y, ref S[2784], rot_730);
_ = J.Set(m_733, N.castShadow, ref S[2785], true);
_ = J.Set(m_733, N.receiveShadow, ref S[2786], true);
_ = J.M(s_691, N.add, ref S[2787], m_733);
Val band_734 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_728 * 1.08d), (r_728 * 1.08d), 0.28d, 8d), capM_725);
_ = J.Set(J.Get(band_734, N.position, ref S[2789]), N.y, ref S[2790], (h_729 * 0.42d));
_ = J.M(m_733, N.add, ref S[2791], band_734);
{ double j_742 = 0d;
for (; (j_742 < 3d); j_742++) { { double a_743 = ((rot_730 * 3d) + (j_742 * 2.1d));
double rr_744 = ((r_728 + 0.5d) + (j_742 * 0.25d));
double sz_745 = (0.28d + ((j_742 % 2d) * 0.16d));
Val ch_746 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(sz_745, 0d), stoneM_724);
_ = J.M(J.Get(ch_746, N.position, ref S[2792]), N.set, ref S[2793], (J.Xn(q_727, ref S[2794]) + (Lib.Cos(a_743) * rr_744)), (gy_731 + (sz_745 * 0.5d)), (J.Zn(q_727, ref S[2795]) + (Lib.Sin(a_743) * rr_744)));
_ = J.M(J.Get(ch_746, N.rotation, ref S[2796]), N.set, ref S[2797], a_743, (a_743 * 2d), 0d);
_ = J.Set(ch_746, N.castShadow, ref S[2798], true);
_ = J.M(s_691, N.add, ref S[2799], ch_746);
} } }
Val pf_735 = J.O(L40, J.X(q_727, ref S[2800]), J.Z(q_727, ref S[2801]), r_728, gy_731, (gy_731 + h_729), (gy_731 - 1d), true, true);
_ = J.M(J.Get(G_688, N.platforms, ref S[2802]), N.push, ref S[2803], pf_735);
_ = J.M(J.Get(G_688, N.arenaCover, ref S[2804]), N.push, ref S[2805], pf_735);
_ = J.M(M_world.colliders_141, N.push, ref S[2806], J.O(L41, J.X(q_727, ref S[2807]), J.Z(q_727, ref S[2808]), (r_728 * 0.8d), (gy_731 + h_729), true));
return default(Val);
}
{ double k_747 = 0d;
for (; (k_747 < 4d); k_747++) { { double a_748 = ((Math.PI / 4d) + ((k_747 * Math.PI) / 2d));
double ca_749 = Lib.Cos(a_748);
double sa_750 = Lib.Sin(a_748);
double t_751 = (-sa_750);
double u_752 = ca_749;
_ = col_726(M_world.P_134((Val)("arena"), (ca_749 * 10.8d), (sa_750 * 10.8d), 0d), 1.15d, 3.8d, (k_747 * 1.3d));
_ = col_726(M_world.PW_135("arena", ((((ca_749 * 10.8d) * J.N(M_world.islandScale_137("arena"))) + (t_751 * 2.4d)) + (ca_749 * 1.2d)), ((((sa_750 * 10.8d) * J.N(M_world.islandScale_137("arena"))) + (u_752 * 2.4d)) + (sa_750 * 1.2d)), 0d), 1d, 1.6d, ((k_747 * 0.7d) + 0.4d));
} } }
}
_ = J.Set(G_688, N.chimes, ref S[2811], J.M(M_world.CRESTS_80, N.map, ref S[2809], J.F2((_140, c_753, i_754) => J.New((Val)Chime_50, i_754, M_world.P_134(J.Get(c_753, N.id, ref S[2810]), 0d, 0d, 0d), s_691))));
_ = J.Set(G_688, N.vents, ref S[2812], J.A(J.New((Val)Vent_51, M_world.P_134((Val)("gale"), (-7d), (-9d), 0d), 14d, s_691), J.New((Val)Vent_51, M_world.P_134((Val)("gc1"), 2.5d, 0.5d, 0d), 17d, s_691), J.New((Val)Vent_51, M_world.P_134((Val)("gale"), 15d, 15d, 0d), 33d, s_691, false)));
{ Val blades_757 = default(Val);
Val mp_755 = M_world.P_134((Val)("gale"), 24d, 8d, 0d);
Val obj_756 = M_world.placeProp_155(s_691, J.Get(assets_689, N.building_windmill_blue, ref S[2813]), "gale", 24d, 8d, 6d, (-0.9d), 2.4d);
blades_757 = J.A();
_ = J.M(obj_756, N.traverse, ref S[2814], J.F1((_141, o_758) => { if (J.T(J.M(Lib.Regex("fan", "i"), N.test, ref S[2815], J.Get(o_758, N.name, ref S[2816])))) { _ = J.M(blades_757, N.push, ref S[2817], o_758);
}
return default(Val);
}));
_ = J.Set(G_688, N.mills, ref S[2822], J.A(J.O(L42, J.X(mp_755, ref S[2818]), J.Z(mp_755, ref S[2819]), J.Y(mp_755, ref S[2820]), obj_756, blades_757, 0d, J.At(J.Get(G_688, N.vents, ref S[2821]), 2d))));
}
_ = J.Set(G_688, N.heart4, ref S[2823], J.New((Val)Heart_88, M_world.P_134((Val)("gale"), 0d, 0d, 0d), s_691, 0.8d));
_ = J.Set(G_688, N.roadVents, ref S[2824], J.A());
_ = J.Set(G_688, N.caches, ref S[2825], J.A());
{ Val wood_759 = default(Val);
Val band_760 = default(Val);
Val FLAG_761 = default(Val);
wood_759 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 8016948d, true)));
band_760 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 13214538d, true)));
FLAG_761 = J.O(L43, 6990079d, 12580095d, 11902207d, 16752324d, 16747066d, 16765072d, 16734778d);
{ Arr t206 = J.It(M_world.ROADS_117); for (int it206 = 0; it206 < t206.n; it206++) { Val r_762 = t206.a[it206];
{ _ = J.M(J.Get(r_762, N.islets, ref S[2826]), N.forEach, ref S[2827], J.F2((_142, isl_763, k_764) => { Val nx_765 = (J.T(out Val t207, J.GetK(J.Get(r_762, N.islets, ref S[2828]), J.Add(k_764, (Val)(1d)))) ? t207 : J.At(J.Get(r_762, N.islets, ref S[2829]), (J.N(k_764) - 1d)));
double dx_766 = ((J.Gn(nx_765, N.cx, ref S[2830]) - J.Gn(isl_763, N.cx, ref S[2831])) * (J.T(J.GetK(J.Get(r_762, N.islets, ref S[2832]), J.Add(k_764, (Val)(1d)))) ? 1d : (-1d)));
double dz_767 = ((J.Gn(nx_765, N.cz, ref S[2833]) - J.Gn(isl_763, N.cz, ref S[2834])) * (J.T(J.GetK(J.Get(r_762, N.islets, ref S[2835]), J.Add(k_764, (Val)(1d)))) ? 1d : (-1d)));
double l_768 = Lib.Hypot(dx_766, dz_767);
double ux_769 = (dx_766 / l_768);
double uz_770 = (dz_767 / l_768);
double vx_771 = (J.Gn(isl_763, N.cx, ref S[2836]) + (ux_769 * 1.6d));
double vz_772 = (J.Gn(isl_763, N.cz, ref S[2837]) + (uz_770 * 1.6d));
Val v_773 = J.New((Val)Vent_51, (Val)new Three.Vector3(vx_771, M_world.groundAt_132(vx_771, vz_772, (J.Gn(isl_763, N.cy, ref S[2838]) + 5d)), vz_772), 16d, s_691, false, J.Eq(J.Get(r_762, N.from, ref S[2839]), (Val)("cinder")));
_ = J.Set(v_773, N.road, ref S[2840], r_762);
_ = J.M(J.Get(G_688, N.roadVents, ref S[2841]), N.push, ref S[2842], v_773);
_ = J.M(J.Get(G_688, N.vents, ref S[2843]), N.push, ref S[2844], v_773);
if ((J.Eq(k_764, (Val)(0d)) || J.Eq(k_764, (Val)((J.Len(J.Get(r_762, N.islets, ref S[2845])) - 1d))))) { _ = J.Set(v_773, N.beam, ref S[2847], M_fx.lightBeam_29(J.GetK(FLAG_761, J.Get(r_762, N.to, ref S[2846])), 20d, 1.4d));
_ = J.M(J.Get(J.Get(v_773, N.beam, ref S[2848]), N.position, ref S[2849]), N.copy, ref S[2850], J.Get(v_773, N.pos, ref S[2851]));
_ = J.Set(J.Get(v_773, N.beam, ref S[2853]), N.visible, ref S[2854], false);
_ = J.Set(J.Get(J.Get(J.Get(J.Get(v_773, N.beam, ref S[2859]), N.material, ref S[2860]), N.uniforms, ref S[2861]), N.uA, ref S[2862]), N.value, ref S[2863], 1.7d);
_ = J.M(s_691, N.add, ref S[2864], J.Get(v_773, N.beam, ref S[2865]));
}
double px_774 = (J.Gn(isl_763, N.cx, ref S[2866]) - (uz_770 * 3.4d));
double pz_775 = (J.Gn(isl_763, N.cz, ref S[2867]) + (ux_769 * 3.4d));
double py_776 = M_world.groundAt_132(px_774, pz_775, (J.Gn(isl_763, N.cy, ref S[2868]) + 5d));
Val pole_777 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.09d, 3.4d, 5d), wood_759);
_ = J.M(J.Get(pole_777, N.position, ref S[2869]), N.set, ref S[2870], px_774, (py_776 + 1.7d), pz_775);
_ = J.Set(pole_777, N.castShadow, ref S[2871], true);
_ = J.M(s_691, N.add, ref S[2872], pole_777);
Val flag_778 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(1.3d, 0.7d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L44, J.GetK(FLAG_761, J.Get(r_762, N.to, ref S[2873])), Three.DoubleSide))));
_ = J.M(J.Get(flag_778, N.position, ref S[2874]), N.set, ref S[2875], (px_774 + (ux_769 * 0.65d)), (py_776 + 3d), (pz_775 + (uz_770 * 0.65d)));
_ = J.Set(J.Get(flag_778, N.rotation, ref S[2877]), N.y, ref S[2878], Lib.Atan2((-uz_770), ux_769));
_ = J.M(s_691, N.add, ref S[2879], flag_778);
if (J.Eq(k_764, (Val)(Math.Floor((J.Len(J.Get(r_762, N.islets, ref S[2880])) / 2d))))) { double cx_779 = (J.Gn(isl_763, N.cx, ref S[2881]) - (ux_769 * 3d));
double cz_780 = (J.Gn(isl_763, N.cz, ref S[2882]) - (uz_770 * 3d));
double cy_781 = M_world.groundAt_132(cx_779, cz_780, (J.Gn(isl_763, N.cy, ref S[2883]) + 5d));
Val g_782 = (Val)new Three.Group();
_ = J.M(J.Get(g_782, N.position, ref S[2884]), N.set, ref S[2885], cx_779, cy_781, cz_780);
_ = J.Set(J.Get(g_782, N.rotation, ref S[2887]), N.y, ref S[2888], Lib.Atan2(ux_769, uz_770));
Val body_783 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.2d, 0.7d, 0.8d), wood_759);
_ = J.Set(J.Get(body_783, N.position, ref S[2890]), N.y, ref S[2891], 0.35d);
_ = J.Set(body_783, N.castShadow, ref S[2892], true);
_ = J.M(g_782, N.add, ref S[2893], body_783);
Val lid_784 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.4d, 0.4d, 1.2d, 8d, 1d, false, 0d, Math.PI), wood_759);
_ = J.Set(J.Get(lid_784, N.rotation, ref S[2895]), N.z, ref S[2896], (Math.PI / 2d));
_ = J.Set(J.Get(lid_784, N.position, ref S[2898]), N.y, ref S[2899], 0.7d);
_ = J.M(g_782, N.add, ref S[2900], lid_784);
{ Arr t215 = (kept58 ??= J.It(J.A((-0.42d), 0.42d))); for (int it215 = 0; it215 < t215.n; it215++) { Val bx_786 = t215.a[it215];
{ Val b_787 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.1d, 0.75d, 0.84d), band_760);
_ = J.M(J.Get(b_787, N.position, ref S[2901]), N.set, ref S[2902], bx_786, 0.38d, 0d);
_ = J.M(g_782, N.add, ref S[2903], b_787);
} } }
Val glow_785 = M_fx.glowSprite_24((Val)(16765562d), 2.4d, 0.6d);
_ = J.Set(J.Get(glow_785, N.position, ref S[2905]), N.y, ref S[2906], 1.2d);
_ = J.M(g_782, N.add, ref S[2907], glow_785);
_ = J.M(s_691, N.add, ref S[2908], g_782);
_ = J.M(M_world.colliders_141, N.push, ref S[2909], J.O(L11, cx_779, cz_780, 0.7d, (cy_781 + 1d)));
_ = J.M(J.Get(G_688, N.caches, ref S[2910]), N.push, ref S[2911], J.O(L45, J.Get(r_762, N.to, ref S[2912]), (Val)new Three.Vector3(cx_779, cy_781, cz_780), g_782, lid_784, glow_785));
}
return default(Val);
}));
} } }
}
_ = J.Set(G_688, N.pyres, ref S[2913], J.A(J.New((Val)Brazier_49, 0d, M_world.P_134((Val)("dusk"), (-26d), (-6d), 0d), s_691), J.New((Val)Brazier_49, 1d, M_world.P_134((Val)("dusk"), 26d, 2d, 0d), s_691), J.New((Val)Brazier_49, 2d, M_world.P_134((Val)("dusk"), 0d, 33d, 0d), s_691)));
{ double i_788 = 0d;
for (; (i_788 < 9d); i_788++) { { double a_789 = ((i_788 / 9d) * 6.283d);
_ = J.M(J.Get(G_688, N.brambles, ref S[2914]), N.push, ref S[2915], J.New((Val)Bramble_58, M_world.PA_136((Val)("dusk"), 26d, 2d, (Lib.Cos(a_789) * 4.4d), (Lib.Sin(a_789) * 4.4d), 0d), s_691, rand_690, 2d));
} } }
_ = J.Set(G_688, N.lanterns, ref S[2917], J.M(J.A(J.A(0d, (-31d)), J.A(0d, (-19d)), J.A((-10d), (-12d)), J.A((-18d), (-9d)), J.A(9d, (-10d)), J.A(17d, (-4d)), J.A(0d, (-6d)), J.A((-4d), 14d), J.A(2d, 24d), J.A((-30d), 14d), J.A(30d, (-16d)), J.A((-14d), 30d), J.A(18d, 24d)), N.map, ref S[2916], J.F2((_143, p143_0, i_792) => { Val x_790 = J.At(p143_0, 0d);
Val z_791 = J.At(p143_0, 1d);
return J.New((Val)Lantern_52, i_792, M_world.P_134((Val)("dusk"), J.N(x_790), J.N(z_791), 0d), s_691); })));
_ = J.Set(J.At(J.Get(G_688, N.lanterns, ref S[2919]), 0d), N.eternal, ref S[2920], true);
_ = J.Set(G_688, N.heart5, ref S[2921], J.New((Val)Heart_88, M_world.P_134((Val)("dusk"), 0d, 4d, 0d), s_691, 0.8d));
_ = J.M(J.Get(G_688, N.braziers, ref S[2922]), N.forEach, ref S[2923], J.F1((_144, l_793) => { _ = J.Set(l_793, N.isle, ref S[2924], "main");
return default(Val);
}));
_ = J.M(J.Get(G_688, N.springs, ref S[2925]), N.forEach, ref S[2926], J.F1((_145, l_794) => { _ = J.Set(l_794, N.isle, ref S[2927], "mist");
return default(Val);
}));
_ = J.M(J.Get(G_688, N.chimes, ref S[2928]), N.forEach, ref S[2929], J.F1((_146, l_795) => { _ = J.Set(l_795, N.isle, ref S[2930], "gale");
return default(Val);
}));
_ = J.M(J.Get(G_688, N.pyres, ref S[2931]), N.forEach, ref S[2932], J.F1((_147, l_796) => { _ = J.Set(l_796, N.isle, ref S[2933], "dusk");
return default(Val);
}));
_ = J.Set(G_688, N.fires, ref S[2941], J.M(J.Get(G_688, N.braziers, ref S[2934]), N.concat, ref S[2935], J.Get(G_688, N.pyres, ref S[2936]), J.Get(G_688, N.lanterns, ref S[2937]), J.M(J.Get(G_688, N.arenaLamps, ref S[2938]), N.filter, ref S[2939], J.F1((_148, l_797) => J.Get(l_797, N.light, ref S[2940])))));
_ = J.Set(G_688, N.wells, ref S[2947], J.M(J.Get(G_688, N.springs, ref S[2942]), N.concat, ref S[2943], J.M(J.Get(G_688, N.arenaLamps, ref S[2944]), N.filter, ref S[2945], J.F1((_149, l_798) => J.Get(l_798, N.wake, ref S[2946])))));
_ = J.Set(G_688, N.allLamps, ref S[2955], J.M(J.Get(G_688, N.braziers, ref S[2948]), N.concat, ref S[2949], J.Get(G_688, N.springs, ref S[2950]), J.Get(G_688, N.chimes, ref S[2951]), J.Get(G_688, N.pyres, ref S[2952]), J.Get(G_688, N.lanterns, ref S[2953]), J.Get(G_688, N.arenaLamps, ref S[2954])));
_ = J.Set(G_688, N.heart3, ref S[2956], J.New((Val)Heart_88, M_world.P_134((Val)("arena"), 0d, 0d, 0d), s_691, 0.7d));
_ = J.Set(G_688, N.hush, ref S[2957], J.New((Val)Hush_81, M_world.P_134((Val)("arena"), 0d, 0d, 0d), s_691));
_ = J.Set(G_688, N.keeper, ref S[2958], J.New((Val)Keeper_89, "sable", M_world.P_134((Val)("home"), (-1.5d), (-0.5d), 0d), s_691));
_ = J.Set(G_688, N.gloomlings, ref S[2972], J.M(J.M(J.M(J.M(J.M(J.M(J.M(J.A(J.A((-6d), 22d), J.A(10d, 12d), J.A((-12d), 6d), J.A(14d, (-8d)), J.A((-16d), (-22d)), J.A(6d, (-24d)), J.A((-6d), (-36d)), J.A((-1d), (-44d)), J.A((-9d), (-42d)), J.A(30d, (-18d)), J.A((-36d), 10d), J.A(28d, 30d)), N.map, ref S[2959], J.F1((_150, p150_0) => { Val x_799 = J.At(p150_0, 0d);
Val z_800 = J.At(p150_0, 1d);
return J.New((Val)Gloomling_70, M_world.P_134((Val)("main"), J.N(x_799), J.N(z_800), 0d), s_691); })), N.concat, ref S[2960], J.M(J.A(J.A((-12d), 25d), J.A((-30d), (-14d)), J.A((-6d), (-33d)), J.A(31d, 10d), J.A(0d, (-11d)), J.A(9d, 9d), J.A((-28d), 22d)), N.map, ref S[2961], J.F1((_151, p151_0) => { Val x_801 = J.At(p151_0, 0d);
Val z_802 = J.At(p151_0, 1d);
return J.New((Val)Gloomling_70, M_world.P_134((Val)("mist"), J.N(x_801), J.N(z_802), 0d), s_691, "mist"); }))), N.concat, ref S[2962], J.M(J.A(J.A(10d, 33d), J.A(26d, (-10d))), N.map, ref S[2963], J.F1((_152, p152_0) => { Val x_803 = J.At(p152_0, 0d);
Val z_804 = J.At(p152_0, 1d);
return J.New((Val)Gloomshell_75, M_world.P_134((Val)("mist"), J.N(x_803), J.N(z_804), 0d), s_691, "mist"); }))), N.concat, ref S[2964], J.M(J.A(J.A((-12d), (-6d)), J.A(6d, 12d), J.A(18d, (-30d))), N.map, ref S[2965], J.F1((_153, p153_0) => { Val x_805 = J.At(p153_0, 0d);
Val z_806 = J.At(p153_0, 1d);
return J.New((Val)Gloomwing_78, M_world.P_134((Val)("mist"), J.N(x_805), J.N(z_806), 0d), s_691, "mist"); }))), N.concat, ref S[2966], J.M(J.A(J.A((-22d), 16d), J.A(14d, (-22d)), J.A(20d, 14d), J.A((-8d), (-24d))), N.map, ref S[2967], J.F1((_154, p154_0) => { Val x_807 = J.At(p154_0, 0d);
Val z_808 = J.At(p154_0, 1d);
return J.New((Val)Gloomling_70, M_world.P_134((Val)("hush"), J.N(x_807), J.N(z_808), 0d), s_691, "hush"); }))), N.concat, ref S[2968], J.M(J.A(J.A((-12d), 10d), J.A(10d, 24d)), N.map, ref S[2969], J.F1((_155, p155_0) => { Val x_809 = J.At(p155_0, 0d);
Val z_810 = J.At(p155_0, 1d);
return J.New((Val)Gloomshell_75, M_world.P_134((Val)("hush"), J.N(x_809), J.N(z_810), 0d), s_691, "hush"); }))), N.concat, ref S[2970], J.M(J.A(M_world.P_134((Val)("h2"), 0d, 0d, 0d), M_world.P_134((Val)("h3"), 0d, 0d, 0d), M_world.P_134((Val)("hush"), 22d, (-8d), 0d)), N.map, ref S[2971], J.F1((_156, q_811) => J.New((Val)Gloomwing_78, q_811, s_691, "hush")))));
_ = J.Set(G_688, N.gloomlings, ref S[2983], J.M(J.M(J.M(J.M(J.Get(G_688, N.gloomlings, ref S[2973]), N.concat, ref S[2974], J.M(J.A(J.A(20d, (-8d)), J.A((-18d), 12d), J.A(4d, 26d)), N.map, ref S[2975], J.F1((_157, p157_0) => { Val x_812 = J.At(p157_0, 0d);
Val z_813 = J.At(p157_0, 1d);
return J.New((Val)Gloomling_70, M_world.P_134((Val)("gale"), J.N(x_812), J.N(z_813), 0d), s_691, "gale"); })), J.A(J.New((Val)Gloomshell_75, M_world.P_134((Val)("gale"), (-24d), 16d, 0d), s_691, "gale"))), N.concat, ref S[2976], J.M(J.A(M_world.P_134((Val)("gc1"), (-3d), 2d, 0d), M_world.P_134((Val)("gc2"), 0d, 3d, 0d), M_world.P_134((Val)("gale"), 2d, (-24d), 0d), M_world.P_134((Val)("gale"), 20d, 22d, 0d)), N.map, ref S[2977], J.F1((_158, q_814) => J.New((Val)Gloomwing_78, q_814, s_691, "gale")))), N.concat, ref S[2978], J.M(J.A(J.A((-8d), (-26d)), J.A(10d, (-24d)), J.A((-20d), 2d), J.A(22d, 12d), J.A((-10d), 20d), J.A(12d, 30d), J.A((-30d), (-16d)), J.A(32d, 14d), J.A(0d, 16d)), N.map, ref S[2979], J.F1((_159, p159_0) => { Val x_815 = J.At(p159_0, 0d);
Val z_816 = J.At(p159_0, 1d);
return J.New((Val)Gloomling_70, M_world.P_134((Val)("dusk"), J.N(x_815), J.N(z_816), 0d), s_691, "dusk"); }))), N.concat, ref S[2980], J.M(J.A(J.A((-22d), (-12d)), J.A(6d, 28d)), N.map, ref S[2981], J.F1((_160, p160_0) => { Val x_817 = J.At(p160_0, 0d);
Val z_818 = J.At(p160_0, 1d);
return J.New((Val)Gloomshell_75, M_world.P_134((Val)("dusk"), J.N(x_817), J.N(z_818), 0d), s_691, "dusk"); })), J.M(J.A(J.A((-16d), 18d), J.A(20d, (-20d))), N.map, ref S[2982], J.F1((_161, p161_0) => { Val x_819 = J.At(p161_0, 0d);
Val z_820 = J.At(p161_0, 1d);
return J.New((Val)Gloomwing_78, M_world.P_134((Val)("dusk"), J.N(x_819), J.N(z_820), 0d), s_691, "dusk"); }))));
_ = J.M(J.Get(G_688, N.gloomlings, ref S[2984]), N.push, ref S[2985], J.Get(G_688, N.hush, ref S[2986]));
m_696 = J.Get(G_688, N.motes, ref S[2987]);
Val line_697(Val a_821, Val b_822, double n_823) { { double i_824 = 0d;
for (; (i_824 < n_823); i_824++) { { _ = J.M(m_696, N.add, ref S[2988], J.M(J.M(a_821, N.clone, ref S[2989]), N.lerp, ref S[2990], b_822, ((n_823 == 1d) ? 0d : (i_824 / (n_823 - 1d)))));
} } }
return default(Val);
}
Val arc_698(Val a_825, Val b_826, double n_827, double h_828) { { double i_829 = 0d;
for (; (i_829 < n_827); i_829++) { { double t_830 = (i_829 / (n_827 - 1d));
Val p_831 = J.M(J.M(a_825, N.clone, ref S[2991]), N.lerp, ref S[2992], b_826, t_830);
_ = J.Set(p_831, N.y, ref S[2994], (J.Yn(p_831, ref S[2993]) + (Lib.Sin((t_830 * Math.PI)) * h_828)));
_ = J.M(m_696, N.add, ref S[2995], p_831);
} } }
return default(Val);
}
Val ring_699(Val c_832, double r_833, double n_834) { { double i_835 = 0d;
for (; (i_835 < n_834); i_835++) { { double a_836 = ((i_835 / n_834) * 6.283d);
_ = J.M(m_696, N.add, ref S[2996], J.M(v3_31, N.set, ref S[2997], (J.Xn(c_832, ref S[2998]) + (Lib.Cos(a_836) * r_833)), J.Y(c_832, ref S[2999]), (J.Zn(c_832, ref S[3000]) + (Lib.Sin(a_836) * r_833))));
} } }
return default(Val);
}
_ = line_697(M_world.P_134((Val)("home"), 1d, 4d, 1.1d), M_world.P_134((Val)("home"), 0d, (-12d), 1.1d), 5d);
_ = line_697(M_world.P_134((Val)("home"), 0d, (-19d), 1.2d), M_692((Val)(0d), (Val)(50d), 1.2d), 6d);
_ = line_697(M_692((Val)(2d), (Val)(44d), 1.1d), M_692((Val)(5d), (Val)(37d), 1.1d), 4d);
_ = line_697(M_692((Val)(2d), (Val)(26d), 1.1d), M_692((Val)(1d), (Val)(12d), 1.1d), 5d);
_ = line_697(M_692((Val)((-8d)), (Val)(10d), 1.1d), M_692((Val)((-20d)), (Val)((-1d)), 1.1d), 5d);
_ = ring_699(M_692((Val)((-26d)), (Val)((-8d)), 1.3d), 3.4d, 8d);
_ = arc_698(M_692((Val)((-31d)), (Val)((-9d)), 3.5d), M_world.P_134((Val)("perch"), 6d, 1d, 3.5d), 9d, 2d);
_ = ring_699(M_world.P_134((Val)("perch"), 0d, 0d, 1.2d), 4.5d, 6d);
_ = line_697(M_692((Val)(6d), (Val)((-10d)), 1.1d), M_692((Val)(15d), (Val)((-20d)), 1.1d), 4d);
_ = line_697(M_692((Val)(1d), (Val)((-14d)), 1.1d), M_692((Val)((-2d)), (Val)((-32d)), 1.1d), 5d);
_ = ring_699(J.M(M_692(J.Get(M_world.POND_84, N.lx, ref S[3001]), J.Get(M_world.POND_84, N.lz, ref S[3002]), 0d), N.setY, ref S[3003], J.Add(J.Add(J.Get(G_688, N.MAIN_Y, ref S[3004]), J.Get(M_world.POND_84, N.level, ref S[3005])), (Val)(1.3d))), 5d, 8d);
_ = ring_699(M_692((Val)(15d), (Val)(24d), 1.1d), 3d, 5d);
_ = line_697(M_692((Val)((-10d)), (Val)(34d), 1.1d), M_692((Val)((-10d)), (Val)(26d), 1.1d), 3d);
_ = arc_698(M_692((Val)(30d), (Val)(24d), 3d), M_world.P_134((Val)("step1"), 0d, 0d, 1.4d), 4d, 2d);
_ = J.M(m_696, N.add, ref S[3006], M_world.P_134((Val)("step2"), 0d, 0d, 1.4d));
_ = ring_699(M_world.P_134((Val)("crown"), 0d, 0d, 1.3d), 3.2d, 10d);
{ Arr t218 = (kept59 ??= J.It(J.A(J.A((-40d), 20d), J.A(38d, (-6d)), J.A((-20d), 40d), J.A(40d, 28d), J.A((-34d), (-30d)), J.A(12d, (-44d)), J.A((-44d), (-4d))))); for (int it218 = 0; it218 < t218.n; it218++) { Val x_837 = J.At(t218.a[it218], 0d);
Val z_838 = J.At(t218.a[it218], 1d);
{ _ = J.M(m_696, N.add, ref S[3007], M_692(x_837, z_838, 1.1d));
} } }
_ = line_697(Q_693((Val)((-40d)), (Val)(0d), 1.1d), Q_693((Val)((-28d)), (Val)(4d), 1.1d), 5d);
_ = line_697(Q_693((Val)((-20d)), (Val)(16d), 1.1d), Q_693((Val)((-2d)), (Val)(27d), 1.1d), 6d);
_ = line_697(Q_693((Val)((-22d)), (Val)((-8d)), 1.1d), Q_693((Val)((-2d)), (Val)((-29d)), 1.1d), 7d);
_ = ring_699(J.M(Q_693((Val)(0d), (Val)(0d), 0d), N.setY, ref S[3008], (J.Gn(G_688, N.MIST_Y, ref S[3009]) - 6.2d)), 9d, 12d);
_ = ring_699(M_world.P_134((Val)("mist"), 0d, 0d, 1.3d), 1.8d, 4d);
_ = arc_698(J.M(J.M(J.Get(J.At(J.Get(G_688, N.seeds, ref S[3010]), 0d), N.pos, ref S[3011]), N.clone, ref S[3012]), N.setY, ref S[3013], (J.Yn(J.Get(J.At(J.Get(G_688, N.seeds, ref S[3014]), 0d), N.pos, ref S[3015]), ref S[3016]) + 3d)), M_world.P_134((Val)("ledge"), (-4d), 0d, 2d), 7d, 3d);
_ = ring_699(M_world.P_134((Val)("ledge"), 0d, 0d, 1.3d), 3.6d, 8d);
_ = arc_698(Q_693((Val)((-9d)), (Val)(9d), 7d), M_world.P_134((Val)("mist"), 0d, 0d, 3d), 5d, 2d);
{ Arr t219 = (kept60 ??= J.It(J.A(J.A(30d, 24d), J.A(36d, (-4d)), J.A((-34d), (-22d)), J.A(10d, 38d), J.A((-14d), (-38d)), J.A(38d, 16d), J.A((-36d), 18d)))); for (int it219 = 0; it219 < t219.n; it219++) { Val x_839 = J.At(t219.a[it219], 0d);
Val z_840 = J.At(t219.a[it219], 1d);
{ _ = J.M(m_696, N.add, ref S[3017], Q_693(x_839, z_840, 1.1d));
} } }
_ = line_697(M_world.P_134((Val)("hush"), (-30d), 0d, 1.1d), M_world.P_134((Val)("hush"), (-16d), (-2d), 1.1d), 5d);
_ = arc_698(J.M(J.M(J.Get(J.At(J.Get(G_688, N.seeds, ref S[3018]), 4d), N.pos, ref S[3019]), N.clone, ref S[3020]), N.setY, ref S[3021], (J.Yn(J.Get(J.At(J.Get(G_688, N.seeds, ref S[3022]), 4d), N.pos, ref S[3023]), ref S[3024]) + 5d)), M_world.P_134((Val)("h1"), 0d, 0d, 2d), 4d, 2.5d);
{ double k_841 = 0d;
for (; (k_841 < 4d); k_841++) { { _ = arc_698(J.M(J.M(J.Get(J.At(J.Get(G_688, N.seeds, ref S[3025]), (5d + k_841)), N.pos, ref S[3026]), N.clone, ref S[3027]), N.setY, ref S[3028], (J.Yn(J.Get(J.At(J.Get(G_688, N.seeds, ref S[3029]), (5d + k_841)), N.pos, ref S[3030]), ref S[3031]) + 5d)), ((k_841 < 3d) ? M_world.P_134(J.Get(J.At(T_694, (k_841 + 1d)), N.id, ref S[3032]), 0d, 0d, 2d) : M_world.P_134((Val)("arena"), ((J.Gn(J.At(T_694, 3d), N.lx, ref S[3033]) * 0.55d) / J.N(M_world.islandScale_137("arena"))), ((J.Gn(J.At(T_694, 3d), N.lz, ref S[3034]) * 0.55d) / J.N(M_world.islandScale_137("arena"))), 2d)), 4d, 2.5d);
} } }
{ Arr t220 = (kept61 ??= J.It(J.A(J.A(24d, 6d), J.A((-6d), 26d), J.A(16d, (-20d)), J.A((-20d), (-22d)), J.A(28d, (-14d))))); for (int it220 = 0; it220 < t220.n; it220++) { Val x_842 = J.At(t220.a[it220], 0d);
Val z_843 = J.At(t220.a[it220], 1d);
{ _ = J.M(m_696, N.add, ref S[3035], M_world.P_134((Val)("hush"), J.N(x_842), J.N(z_843), 1.1d));
} } }
_ = line_697(M_world.P_134((Val)("gale"), 36d, 0d, 1.1d), M_world.P_134((Val)("gale"), 12d, 0d, 1.1d), 6d);
{ Arr t221 = J.It(J.A(J.A(J.At(J.Get(G_688, N.vents, ref S[3036]), 0d), 5d), J.A(J.At(J.Get(G_688, N.vents, ref S[3037]), 1d), 5d), J.A(J.At(J.Get(G_688, N.vents, ref S[3038]), 2d), 8d))); for (int it221 = 0; it221 < t221.n; it221++) { Val v_844 = J.At(t221.a[it221], 0d);
Val n_845 = J.At(t221.a[it221], 1d);
{ { double i_846 = 0d;
for (; (i_846 < J.N(n_845)); i_846++) { { _ = J.M(m_696, N.add, ref S[3039], J.M(v3_31, N.set, ref S[3040], J.X(J.Get(v_844, N.pos, ref S[3041]), ref S[3042]), ((J.Yn(J.Get(v_844, N.pos, ref S[3043]), ref S[3044]) + 3d) + ((i_846 * (J.N(J.Get(v_844, N.h, ref S[3045])) - 3d)) / J.N(n_845))), J.Z(J.Get(v_844, N.pos, ref S[3046]), ref S[3047])));
} } }
} } }
_ = arc_698(M_world.P_134((Val)("gc1"), 4d, 0d, 14d), M_world.P_134((Val)("gc2"), (-4d), 0d, 3d), 7d, 1d);
_ = J.M(M_world.CRESTS_80, N.forEach, ref S[3048], J.F1((_165, c_847) => ring_699(M_world.P_134(J.Get(c_847, N.id, ref S[3049]), 0d, 0d, 1.3d), 3.6d, 5d)));
{ Arr t222 = (kept62 ??= J.It(J.A(J.A((-28d), (-6d)), J.A((-22d), 24d), J.A(30d, (-18d)), J.A(26d, 24d), J.A((-6d), 30d), J.A((-32d), 10d)))); for (int it222 = 0; it222 < t222.n; it222++) { Val x_848 = J.At(t222.a[it222], 0d);
Val z_849 = J.At(t222.a[it222], 1d);
{ _ = J.M(m_696, N.add, ref S[3050], M_world.P_134((Val)("gale"), J.N(x_848), J.N(z_849), 1.1d));
} } }
_ = J.M(J.Get(G_688, N.lanterns, ref S[3051]), N.forEach, ref S[3052], J.F1((_166, l_850) => J.M(m_696, N.add, ref S[3053], J.M(J.M(J.Get(l_850, N.pos, ref S[3054]), N.clone, ref S[3055]), N.setY, ref S[3056], (J.Yn(J.Get(l_850, N.pos, ref S[3057]), ref S[3058]) + 1.2d)))));
_ = J.M(J.Get(G_688, N.pyres, ref S[3059]), N.forEach, ref S[3060], J.F1((_167, b_851) => ring_699(J.M(J.M(J.Get(b_851, N.pos, ref S[3061]), N.clone, ref S[3062]), N.setY, ref S[3063], (J.Yn(J.Get(b_851, N.pos, ref S[3064]), ref S[3065]) + 1.3d)), 3.4d, 5d)));
{ Arr t223 = (kept63 ??= J.It(J.A(J.A((-34d), (-4d)), J.A(36d, 4d), J.A((-20d), 28d), J.A(24d, 30d), J.A(8d, 38d), J.A((-36d), 20d), J.A(14d, (-34d))))); for (int it223 = 0; it223 < t223.n; it223++) { Val x_852 = J.At(t223.a[it223], 0d);
Val z_853 = J.At(t223.a[it223], 1d);
{ _ = J.M(m_696, N.add, ref S[3066], M_world.P_134((Val)("dusk"), J.N(x_852), J.N(z_853), 1.1d));
} } }
{ Arr t224 = J.It(M_world.ROADS_117); for (int it224 = 0; it224 < t224.n; it224++) { Val r_854 = t224.a[it224];
{ { double k_855_o = 0d;
for (; (k_855_o < (J.Len(J.Get(r_854, N.islets, ref S[3068])) - 1d)); k_855_o++) { double k_855 = k_855_o;
{ Val v_856 = J.M(J.Get(G_688, N.roadVents, ref S[3069]), N.find, ref S[3070], J.F1((_168, x_858) => (Val)((J.Eq(J.Get(x_858, N.road, ref S[3071]), r_854) && (Lib.Hypot((J.Xn(J.Get(x_858, N.pos, ref S[3080]), ref S[3081]) - J.Gn(J.At(J.Get(r_854, N.islets, ref S[3082]), k_855), N.cx, ref S[3083])), (J.Zn(J.Get(x_858, N.pos, ref S[3084]), ref S[3085]) - J.Gn(J.At(J.Get(r_854, N.islets, ref S[3086]), k_855), N.cz, ref S[3087]))) < 3d)))));
Val nx_857 = J.At(J.Get(r_854, N.islets, ref S[3088]), (k_855 + 1d));
_ = arc_698(J.M(J.M(J.Get(v_856, N.pos, ref S[3089]), N.clone, ref S[3090]), N.setY, ref S[3091], (J.Yn(J.Get(v_856, N.pos, ref S[3092]), ref S[3093]) + 13d)), (Val)new Three.Vector3(J.Get(nx_857, N.cx, ref S[3094]), (M_world.groundAt_132(J.Gn(nx_857, N.cx, ref S[3095]), J.Gn(nx_857, N.cz, ref S[3096]), (J.Gn(nx_857, N.cy, ref S[3097]) + 5d)) + 2.2d), J.Get(nx_857, N.cz, ref S[3098])), 5d, 3d);
} } }
} } }
Val off_700(string id_859, double dx_860, double dz_861, double up_862) { Val q_863 = M_world.P_134((Val)(id_859), 0d, 0d, 0d);
Val k_864 = M_world.islandScale_137(id_859);
return (Val)new Three.Vector3((J.Xn(q_863, ref S[3099]) + (dx_860 * J.N(k_864))), (J.Yn(q_863, ref S[3100]) + up_862), (J.Zn(q_863, ref S[3101]) + (dz_861 * J.N(k_864))));
}
Val SP_701 = J.O(L46, J.A(off_700("home", (-2.4d), (-3.4d), 15.6d), off_700("home", 0d, (-28d), (-2.6d)), off_700("home", 41d, 10d, 2.5d), M_world.P_134((Val)("home"), (-10.8d), (-6.2d), 1.2d), M_world.P_134((Val)("home"), 7d, (-5d), 6.7d), M_world.P_134((Val)("home"), 2d, 4d, 17d)), J.A(M_world.P_134((Val)("perch"), (-4d), 3d, 1.2d), M_world.P_134((Val)("main"), (-14d), 30d, 10.5d), M_world.P_134((Val)("main"), 2.5d, (-40d), 5d), M_world.P_134((Val)("main"), 24d, 12d, 8.5d), M_world.P_134((Val)("step2"), 0d, 0d, 1.3d), off_700("perch", (-15d), 1d, 2.5d), M_world.P_134((Val)("main"), (-26d), (-8d), 10d), M_world.P_134((Val)("main"), 18.5d, 31.5d, 1.2d)), J.A(M_world.P_134((Val)("ledge"), 3.4d, (-3d), 1.2d), M_world.P_134((Val)("mist"), 0d, 0d, 7.5d), off_700("mist", 10d, (-8d), 0.7d), M_world.P_134((Val)("mist"), 39d, 15d, 1.2d), J.M(J.M(J.Get(J.At(J.Get(G_688, N.seeds, ref S[3102]), 2d), N.pos, ref S[3103]), N.clone, ref S[3104]), N.setY, ref S[3105], (J.Yn(J.Get(J.At(J.Get(G_688, N.seeds, ref S[3106]), 2d), N.pos, ref S[3107]), ref S[3108]) + 15.5d)), off_700("mist", 2d, 51d, 2d), M_world.P_134((Val)("mist"), (-20d), 26d, 8.5d), M_world.P_134((Val)("mist"), 29d, (-27d), 1.2d)), J.A(M_world.P_134((Val)("gc2"), 3.5d, (-3d), 1.2d), off_700("gale", (-7d), (-9d), 17d), M_world.P_134((Val)("gale"), 24d, 8d, 9d), off_700("gale", 2d, (-19d), 21d), M_world.P_134((Val)("gc3"), (-3.4d), 2d, 1.2d), off_700("gale", (-49d), 4d, 2d), M_world.P_134((Val)("gale"), (-31d), 11d, 1.2d), M_world.P_134((Val)("gale"), 0d, 0d, 8.5d)), J.A(M_world.P_134((Val)("dusk"), (-35d), 12d, 1.2d), M_world.P_134((Val)("dusk"), 35d, (-13d), 1.2d), M_world.P_134((Val)("dusk"), (-13d), 33d, 1.2d), M_world.P_134((Val)("dusk"), 21d, 27d, 1.2d), M_world.P_134((Val)("dusk"), 0d, 33d, 9.5d), M_world.P_134((Val)("dusk"), 6d, (-36d), 7.5d), M_world.P_134((Val)("dusk"), (-36d), (-12d), 1.2d), off_700("dusk", 4d, 50d, 2d)), J.A(M_world.P_134((Val)("h2"), 3d, (-3.5d), 1.2d), M_world.P_134((Val)("h4"), (-3d), 3.5d, 1.2d), M_world.P_134((Val)("hush"), (-24d), (-9d), 1.2d), M_world.P_134((Val)("arena"), 0d, 0d, 11d), M_world.P_134((Val)("hush"), 30d, 2d, 1.2d), off_700("hush", 42d, (-6d), 2.5d), M_world.P_134((Val)("hush"), 14d, (-24d), 9d), M_world.P_134((Val)("arena"), 9d, 9d, 1.2d)));
_ = J.Set(J.At(J.Get(SP_701, N.mist, ref S[3111]), 2d), N.y, ref S[3112], ((J.Gn(G_688, N.MIST_Y, ref S[3110]) - 0.85d) + 1d));
_ = J.Set(G_688, N.sparks, ref S[3113], J.A());
{ Arr t227 = J.It(Lib.Object_keys(SP_701)); for (int it227 = 0; it227 < t227.n; it227++) { Val isle_865 = t227.a[it227];
{ _ = J.M(J.GetK(SP_701, isle_865), N.forEach, ref S[3114], J.F2((_170, q_866, i_867) => J.M(J.Get(G_688, N.sparks, ref S[3115]), N.push, ref S[3116], J.New((Val)Sparkling_55, J.Add(isle_865, i_867), isle_865, q_866, s_691))));
} } }
return default(Val);
}
}
}
