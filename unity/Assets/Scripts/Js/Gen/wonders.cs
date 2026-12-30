// Written by unity/tools/translate from src/wonders.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_wonders {
static readonly Site[] S = new Site[1235];
static readonly Lit L0 = new Lit(N.s2312_, N.s2313_, N.s2314_, N.s2315_);
static readonly Lit L1 = new Lit(N.emissive);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.mesh);
static readonly Lit L3 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L4 = new Lit(N.x, N.z, N.top, N.bottom, N.vx, N.vz, N.vy);
static readonly Lit L5 = new Lit(N.x, N.y, N.z);
static readonly Lit L6 = new Lit(N.color, N.life, N.size);
static readonly Lit L7 = new Lit(N.name, N.desc, N.clue, N.w, N.col, N.s);
static readonly Lit L8 = new Lit(N.x, N.y, N.z, N.rx, N.ry, N.c);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L11 = new Lit(N.color);
static readonly Lit L12 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L13 = new Lit(N.pos, N.state, N.round, N.song, N.at, N.t);
static readonly Lit L14 = new Lit(N.n, N.pos, N.tube, N.glow, N.ring, N.swing);
static readonly Lit L15 = new Lit(N.map, N.color, N.transparent, N.blending, N.depthWrite, N.fog);
static readonly Lit L16 = new Lit(N.color, N.transparent, N.opacity, N.fog, N.blending);
static readonly Lit L17 = new Lit(N.map, N.fog);
static readonly Lit L18 = new Lit(N.color, N.transparent, N.opacity, N.side, N.fog, N.blending, N.depthWrite);
static readonly Lit L19 = new Lit(N.color, N.fog);
static readonly Lit L20 = new Lit(N.pos, N.at);
static readonly Lit L21 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L22 = new Lit(N.stirred);
static readonly Lit L23 = new Lit(N.color, N.emissive);
static readonly Lit L24 = new Lit(N.kind, N.o, N.stirred, N.t, N.dur, N.h, N.from, N.to, N.at, N.caught);
static readonly Lit L25 = new Lit(N.html, N.act);
static readonly Lit L26 = new Lit(N.color, N.life, N.size, N.drag);
public static Val v3_22;
public static Val WONDER_NAMES_26;
public static readonly Cls SkyLantern_27 = new Cls("SkyLantern");
public static Val FISH_28;
public static readonly Cls Wonders_29 = new Cls("Wonders");
static Arr kept330;
static Arr kept331;
static Arr kept332;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_22 = default(Val); WONDER_NAMES_26 = default(Val); FISH_28 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_flora.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_quests.Init();
M_entities.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_22 = (Val)new Three.Vector3();
WONDER_NAMES_26 = J.O(L0, "Emberfall: the Great Ember Tree", "Mistmere: every fish in the lake", "Galecrest: the wind harp", "Duskmoor: the star stones");
SkyLantern_27.Setup(default(Val));
SkyLantern_27.ctor = (Fn)J.F4(SkyLantern_27_ctor).o;
SkyLantern_27.Getter(N.lit, J.F0(SkyLantern_27_get_lit));
SkyLantern_27.Getter(N.radius, J.F0(SkyLantern_27_get_radius));
SkyLantern_27.Method(N.ignite, J.F1(SkyLantern_27_ignite));
SkyLantern_27.Method(N.douse, J.F0(SkyLantern_27_douse));
SkyLantern_27.Method(N.push, J.F2(SkyLantern_27_push));
SkyLantern_27.Method(N.place, J.F0(SkyLantern_27_place));
SkyLantern_27.Method(N.update, J.F2(SkyLantern_27_update));
FISH_28 = J.A(J.O(L7, "Mistminnow", "A little gray fish that loves the shallows.", "a little gray one, in the shallows.", J.F0((_9) => (Val)(5d)), 10134704d, 0.8d), J.O(L7, "Glimmerfin", "Its fins catch what little light there is.", "something with bright fins.", J.F0((_10) => (Val)(3d)), 14217471d, 0.9d), J.O(L7, "Rainbelly", "Rises to feed while the rain falls.", "a blue one that likes gray, rainy days.", J.F1((_11, G_64) => (Val)(((J.N(J.Get(G_64, N.warm, ref S[187])) < 0.5d) ? 3d : 0.8d))), 6982344d, 1d), J.O(L7, "Lantern Carp", "Glows like a lamp, but only in waking water.", "one that glows, now the water is awake.", J.F1((_12, G_65) => (Val)(((J.N(J.Get(G_65, N.warm, ref S[189])) > 0.5d) ? 3d : 0d))), 16756800d, 1.2d), J.O(L7, "Moonwhisker", "Only leaps when the water is stirred.", "a pale one that sleeps on the bottom until water is thrown at the lake.", J.F2((_13, G_66, f_67) => (Val)((J.T(J.Get(f_67, N.stirred, ref S[190])) ? 6d : 0d))), 15261951d, 1.1d), J.O(L7, "Old Stormscale", "An ancient eel. Few have ever seen it.", "the old eel. Nobody hurries him.", J.F0((_14) => (Val)(0.7d)), 3824202d, 1.9d));
Wonders_29.Setup(default(Val));
Wonders_29.ctor = (Fn)J.F1(Wonders_29_ctor).o;
Wonders_29.Method(N.restore, J.F0(Wonders_29_restore));
Wonders_29.Method(N.lights, J.F0(Wonders_29_lights));
Wonders_29.Method(N.fireAt, J.F2(Wonders_29_fireAt));
Wonders_29.Method(N.waterAt, J.F2(Wonders_29_waterAt));
Wonders_29.Method(N.gust, J.F2(Wonders_29_gust));
Wonders_29.Method(N.targets, J.F2(Wonders_29_targets));
Wonders_29.Method(N.solidHit, J.F1(Wonders_29_solidHit));
Wonders_29.Method(N.lightStone, J.F2(Wonders_29_lightStone));
Wonders_29.Method(N.telescope, J.F0(Wonders_29_telescope));
Wonders_29.Method(N.strike, J.F2(Wonders_29_strike));
Wonders_29.Method(N.playSong, J.F0(Wonders_29_playSong));
Wonders_29.Method(N.lakeFull, J.F0(Wonders_29_lakeFull));
Wonders_29.Method(N.lakeY, J.F0(Wonders_29_lakeY));
Wonders_29.Method(N.lakeC, J.F0(Wonders_29_lakeC));
Wonders_29.Method(N.inLake, J.F2(Wonders_29_inLake));
Wonders_29.Method(N.pick, J.F1(Wonders_29_pick));
Wonders_29.Method(N.fishMesh, J.F1(Wonders_29_fishMesh));
Wonders_29.Method(N.leap, J.F3(Wonders_29_leap));
Wonders_29.Method(N.catchLeap, J.F1(Wonders_29_catchLeap));
Wonders_29.Method(N.landFish, J.F1(Wonders_29_landFish));
Wonders_29.Method(N.updateFish, J.F1(Wonders_29_updateFish));
Wonders_29.Method(N.interact, J.F1(Wonders_29_interact));
Wonders_29.Method(N.update, J.F1(Wonders_29_update));
return default(Val);
}
public static Val SkyLantern_27_ctor(Val self, Val home_42, Val rise_43, Val scene_44, Val G_45) { _ = J.Set(self, N.home, ref S[1], J.M(home_42, N.clone, ref S[0]));
_ = J.Set(self, N.floor, ref S[3], (J.Yn(home_42, ref S[2]) + 1.45d));
_ = J.Set(self, N.ceil, ref S[5], J.Add(J.Y(home_42, ref S[4]), rise_43));
_ = J.Set(self, N.pos, ref S[9], J.M(J.M(home_42, N.clone, ref S[6]), N.setY, ref S[7], J.Get(self, N.floor, ref S[8])));
_ = J.Set(self, N.vel, ref S[10], (Val)new Three.Vector3());
_ = J.Set(self, N.burn, ref S[11], 0d);
_ = J.Set(self, N.t, ref S[12], (Lib.Random() * 6d));
_ = J.Set(self, N.vy, ref S[13], 0d);
_ = mesh_24((Val)new Three.CylinderGeometry(0.1d, 0.14d, 1.45d, 6d), lit_23(7031346d, default(Val)), scene_44, J.X(home_42, ref S[14]), (J.Yn(home_42, ref S[15]) + 0.72d), J.Z(home_42, ref S[16]));
Val g_46 = (Val)new Three.Group();
_ = J.Set(self, N.paper, ref S[17], lit_23(14860430d, J.O(L1, 0d)));
_ = mesh_24((Val)new Three.CylinderGeometry(0.8d, 0.62d, 1.15d, 10d), J.Get(self, N.paper, ref S[18]), g_46, 0d, 0.62d, 0d);
_ = mesh_24((Val)new Three.CylinderGeometry(0.86d, 0.86d, 0.1d, 10d), lit_23(8014380d, default(Val)), g_46, 0d, 1.22d, 0d);
_ = J.Set(J.Get(mesh_24((Val)new Three.TorusGeometry(0.62d, 0.06d, 4d, 10d), lit_23(8014380d, default(Val)), g_46, 0d, 0.05d, 0d), N.rotation, ref S[20]), N.x, ref S[21], (Math.PI / 2d));
_ = J.Set(self, N.glow, ref S[22], M_fx.glowSprite_24((Val)(16752720d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[25]), N.position, ref S[26]), N.y, ref S[27], 0.6d);
_ = J.M(g_46, N.add, ref S[28], J.Get(self, N.glow, ref S[29]));
_ = J.M(scene_44, N.add, ref S[30], g_46);
_ = J.Set(self, N.obj, ref S[31], g_46);
_ = J.Set(self, N.top, ref S[34], J.M(J.Get(self, N.pos, ref S[32]), N.clone, ref S[33]));
_ = J.Set(self, N.plat, ref S[41], J.O(L2, J.X(J.Get(self, N.pos, ref S[35]), ref S[36]), J.Z(J.Get(self, N.pos, ref S[37]), ref S[38]), 1.05d, J.Add(J.Get(self, N.floor, ref S[39]), (Val)(1.27d)), J.Get(self, N.floor, ref S[40]), true, g_46));
_ = J.M(J.Get(G_45, N.platforms, ref S[42]), N.push, ref S[43], J.Get(self, N.plat, ref S[44]));
_ = J.M(self, N.place, ref S[45]);
return default(Val);
}
public static Val SkyLantern_27_get_lit(Val self) { return (Val)((J.N(J.Get(self, N.burn, ref S[47])) > 0d));
}
public static Val SkyLantern_27_get_radius(Val self) { return (Val)(((J.N(J.Get(self, N.burn, ref S[49])) > 0d) ? 7d : 0d));
}
public static Val SkyLantern_27_ignite(Val self, Val G_47) { bool was_48 = (J.N(J.Get(self, N.burn, ref S[51])) > 0d);
_ = J.Set(self, N.burn, ref S[53], Lib.Max(J.N(J.Get(self, N.burn, ref S[52])), 18d));
if (!was_48) { _ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[54]), J.O(L3, 24d, 16752704d, 4d, 0.7d, 0.45d, 2d));
_ = J.M(G_47, N.hintOnce, ref S[55], "lantern", "Fire fills a sky lantern with hot air. Stand on it and ride it up. Gust it to steer.", 9d);
}
return (Val)(!was_48);
}
public static Val SkyLantern_27_douse(Val self) { if ((J.N(J.Get(self, N.burn, ref S[57])) <= 0d)) { return (Val)(false);
}
_ = J.Set(self, N.burn, ref S[58], 0d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[59]), J.O(L3, 14d, 9079450d, 3d, 0.7d, 0.45d, 2d));
return (Val)(true);
}
public static Val SkyLantern_27_push(Val self, Val fx_49, Val fz_50) { _ = J.Set(J.Tmp(out Val t3, J.Get(self, N.vel, ref S[60])), N.x, ref S[62], (J.Xn(t3, ref S[61]) + (J.N(fx_49) * 4.5d)));
_ = J.Set(J.Tmp(out Val t4, J.Get(self, N.vel, ref S[63])), N.z, ref S[65], (J.Zn(t4, ref S[64]) + (J.N(fz_50) * 4.5d)));
return default(Val);
}
public static Val SkyLantern_27_place(Val self) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[66]), N.position, ref S[67]), N.copy, ref S[68], J.Get(self, N.pos, ref S[69]));
_ = J.M(J.Get(self, N.top, ref S[70]), N.set, ref S[71], J.X(J.Get(self, N.pos, ref S[72]), ref S[73]), (J.Yn(J.Get(self, N.pos, ref S[74]), ref S[75]) + 0.7d), J.Z(J.Get(self, N.pos, ref S[76]), ref S[77]));
_ = Lib.Object_assign(J.Get(self, N.plat, ref S[78]), J.O(L4, J.X(J.Get(self, N.pos, ref S[79]), ref S[80]), J.Z(J.Get(self, N.pos, ref S[81]), ref S[82]), (J.Yn(J.Get(self, N.pos, ref S[83]), ref S[84]) + 1.27d), J.Y(J.Get(self, N.pos, ref S[85]), ref S[86]), J.X(J.Get(self, N.vel, ref S[87]), ref S[88]), J.Z(J.Get(self, N.vel, ref S[89]), ref S[90]), J.Get(self, N.vy, ref S[91])));
return default(Val);
}
public static Val SkyLantern_27_update(Val self, Val dt_51, Val G_52) { _ = J.Set(self, N.t, ref S[93], J.Add(J.Get(self, N.t, ref S[92]), dt_51));
_ = J.Set(self, N.burn, ref S[95], Lib.Max(0d, (J.N(J.Get(self, N.burn, ref S[94])) - J.N(dt_51))));
Val p_53 = J.Get(self, N.pos, ref S[96]);
double want_54 = 0d;
if ((J.N(J.Get(self, N.burn, ref S[98])) > 3d)) { _ = (want_54 = Lib.Min(2.4d, ((J.N(J.Get(self, N.ceil, ref S[99])) - J.Yn(p_53, ref S[100])) * 1.2d)));
} else if ((J.Yn(p_53, ref S[103]) > J.N(J.Add(J.Get(self, N.floor, ref S[104]), (Val)(0.01d))))) { _ = (want_54 = ((J.N(J.Get(self, N.burn, ref S[106])) > 0d) ? (-0.8d) : (-1.6d)));
}

_ = J.Set(self, N.vy, ref S[109], J.Add(J.Get(self, N.vy, ref S[107]), (Val)(((want_54 - J.N(J.Get(self, N.vy, ref S[108]))) * Lib.Min(1d, (J.N(dt_51) * 3d))))));
_ = J.Set(p_53, N.y, ref S[113], Lib.Max(J.N(J.Get(self, N.floor, ref S[110])), (J.Yn(p_53, ref S[111]) + (J.N(J.Get(self, N.vy, ref S[112])) * J.N(dt_51)))));
if (((J.Yn(p_53, ref S[116]) <= J.N(J.Get(self, N.floor, ref S[117]))) && (J.N(J.Get(self, N.vy, ref S[119])) < 0d))) { _ = J.Set(self, N.vy, ref S[120], 0d);
}
if ((J.N(J.Get(self, N.burn, ref S[122])) <= 0d)) { double dx_60 = (J.Xn(J.Get(self, N.home, ref S[123]), ref S[124]) - J.Xn(p_53, ref S[125]));
double dz_61 = (J.Zn(J.Get(self, N.home, ref S[126]), ref S[127]) - J.Zn(p_53, ref S[128]));
double d_62 = Lib.Hypot(dx_60, dz_61);
if ((d_62 > 0.05d)) { double s_63 = (Lib.Min(d_62, (2.2d * J.N(dt_51))) / d_62);
_ = J.M(J.Get(self, N.vel, ref S[129]), N.set, ref S[130], ((dx_60 * s_63) / J.N(dt_51)), 0d, ((dz_61 * s_63) / J.N(dt_51)));
} else { _ = J.M(J.Get(self, N.vel, ref S[131]), N.set, ref S[132], 0d, 0d, 0d);
}
} else { _ = J.M(J.Get(self, N.vel, ref S[133]), N.multiplyScalar, ref S[134], Lib.Max(0d, (1d - (J.N(dt_51) * 0.35d))));
}
_ = J.Set(p_53, N.x, ref S[138], (J.Xn(p_53, ref S[135]) + (J.Xn(J.Get(self, N.vel, ref S[136]), ref S[137]) * J.N(dt_51))));
_ = J.Set(p_53, N.z, ref S[142], (J.Zn(p_53, ref S[139]) + (J.Zn(J.Get(self, N.vel, ref S[140]), ref S[141]) * J.N(dt_51))));
double dx_55 = (J.Xn(p_53, ref S[143]) - J.Xn(J.Get(self, N.home, ref S[144]), ref S[145]));
double dz_56 = (J.Zn(p_53, ref S[146]) - J.Zn(J.Get(self, N.home, ref S[147]), ref S[148]));
double d_57 = Lib.Hypot(dx_55, dz_56);
if ((d_57 > 16d)) { _ = J.Set(p_53, N.x, ref S[151], (J.Xn(J.Get(self, N.home, ref S[149]), ref S[150]) + ((dx_55 / d_57) * 16d)));
_ = J.Set(p_53, N.z, ref S[154], (J.Zn(J.Get(self, N.home, ref S[152]), ref S[153]) + ((dz_56 / d_57) * 16d)));
_ = J.M(J.Get(self, N.vel, ref S[155]), N.multiplyScalar, ref S[156], 0.3d);
}
_ = J.M(self, N.place, ref S[157]);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[165]), N.rotation, ref S[166]), N.z, ref S[167], ((Lib.Sin((J.N(J.Get(self, N.t, ref S[160])) * 1.3d)) * 0.05d) * ((J.Yn(p_53, ref S[163]) > J.N(J.Add(J.Get(self, N.floor, ref S[164]), (Val)(0.5d)))) ? 1d : 0d)));
double k_58 = Lib.Min(1d, (J.N(J.Get(self, N.burn, ref S[168])) / 2d));
double f_59 = (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[169])) * 12d)) * 0.08d));
_ = J.M(J.Get(J.Get(self, N.glow, ref S[170]), N.scale, ref S[171]), N.setScalar, ref S[172], ((J.N(J.Get(self, N.burn, ref S[174])) > 0d) ? ((3.2d * k_58) * f_59) : 0.01d));
_ = J.M(J.Get(J.Get(self, N.paper, ref S[175]), N.emissive, ref S[176]), N.setHex, ref S[177], ((J.N(J.Get(self, N.burn, ref S[179])) > 0d) ? 9059344d : 0d));
if (((J.N(J.Get(self, N.burn, ref S[181])) > 0d) && (Lib.Random() < (J.N(dt_51) * 10d)))) { _ = M_fx.spawn_19(J.M(v3_22, N.set, ref S[182], (J.Xn(p_53, ref S[183]) + ((Lib.Random() - 0.5d) * 0.6d)), (J.Yn(p_53, ref S[184]) - 0.1d), (J.Zn(p_53, ref S[185]) + ((Lib.Random() - 0.5d) * 0.6d))), J.O(L5, 0d, (-0.6d), 0d), J.O(L6, 16756816d, 0.6d, 0.25d));
}
return default(Val);
}
public static Val Wonders_29_ctor(Val self, Val G_68) { Val s_69 = default(Val);
Val Q_70 = default(Val);
_ = J.Set(self, N.G, ref S[191], G_68);
s_69 = J.Get(G_68, N.scene, ref S[192]);
Q_70 = J.Get(G_68, N.quests, ref S[193]);
Val st_71 = J.Get(G_68, N.state, ref S[194]);
_ = J.Set(st_71, N.wonders, ref S[196], (J.T(out Val t6, J.Get(st_71, N.wonders, ref S[195])) ? t6 : (Val)J.O0()));
Val W_72 = J.Get(st_71, N.wonders, ref S[197]);
_ = J.Set(W_72, N.fish, ref S[199], (J.T(out Val t7, J.Get(W_72, N.fish, ref S[198])) ? t7 : (Val)J.O0()));
_ = J.Set(W_72, N.stars, ref S[201], (J.T(out Val t8, J.Get(W_72, N.stars, ref S[200])) ? t8 : J.A(0d, 0d, 0d, 0d, 0d)));
Val blossom_73(string id_74, string isle_75, Val pos_76) { _ = J.SetK(J.Get(Q_70, N.blossoms, ref S[203]), id_74, J.New((Val)M_quests.Blossom_17, id_74, isle_75, pos_76, s_69));
return default(Val);
}
_ = J.Set(self, N.lanterns, ref S[204], J.A());
_ = J.Set(self, N.chimes, ref S[205], J.A());
_ = J.Set(self, N.stones, ref S[206], J.A());
{ Val T_77 = default(Val);
double H_78 = default(double);
double by_79 = default(double);
double a0_85 = default(double);
T_77 = M_world.P_147((Val)("main"), 16d, (-14d), 0d);
H_78 = 14d;
by_79 = J.Yn(T_77, ref S[207]);
_ = J.Set(self, N.tree, ref S[208], T_77);
Val bark_80 = lit_23(8215108d, default(Val));
Val geo_81 = (Val)new Three.CylinderGeometry(2d, 3.1d, (H_78 + 2d), 10d, 6d);
_ = J.M(geo_81, N.translate, ref S[209], 0d, (((H_78 + 2d) / 2d) - 2d), 0d);
{ Val pa_86 = J.Get(J.Get(geo_81, N.attributes, ref S[210]), N.position, ref S[211]);
{ double i_87 = 0d;
for (; (i_87 < J.N(J.Get(pa_86, N.count, ref S[213]))); i_87++) { { double x_88 = J.N(J.M(pa_86, N.getX, ref S[214], i_87));
double y_89 = J.N(J.M(pa_86, N.getY, ref S[215], i_87));
double z_90 = J.N(J.M(pa_86, N.getZ, ref S[216], i_87));
double k_91 = ((1d + (Lib.Sin(((x_88 * 2.1d) + (y_89 * 0.9d))) * 0.07d)) + (Lib.Sin(((z_90 * 1.7d) - (y_89 * 1.3d))) * 0.07d));
_ = J.M(pa_86, N.setX, ref S[217], i_87, (x_88 * k_91));
_ = J.M(pa_86, N.setZ, ref S[218], i_87, (z_90 * k_91));
} } }
_ = J.M(geo_81, N.computeVertexNormals, ref S[219]);
}
Val trunk_82 = mesh_24(geo_81, bark_80, s_69, J.X(T_77, ref S[220]), by_79, J.Z(T_77, ref S[221]));
{ double i_92 = 0d;
for (; (i_92 < 5d); i_92++) { { double a_93 = (i_92 * 1.26d);
Val r_94 = mesh_24((Val)new Three.CylinderGeometry(0.35d, 0.9d, 5d, 6d), bark_80, s_69, (J.Xn(T_77, ref S[222]) + (Lib.Cos(a_93) * 3.2d)), (by_79 + 0.4d), (J.Zn(T_77, ref S[223]) + (Lib.Sin(a_93) * 3.2d)));
_ = J.M(J.Get(r_94, N.rotation, ref S[224]), N.set, ref S[225], (Lib.Sin(a_93) * 1.1d), 0d, ((-Lib.Cos(a_93)) * 1.1d));
} } }
Val nest_83 = mesh_24((Val)new Three.CylinderGeometry(4.8d, 3.2d, 1.4d, 12d), lit_23(6964784d, default(Val)), s_69, J.X(T_77, ref S[226]), ((by_79 + H_78) - 0.7d), J.Z(T_77, ref S[227]));
{ double i_95 = 0d;
for (; (i_95 < 6d); i_95++) { { double a_96 = ((i_95 * 1.047d) + 0.3d);
Val b_97 = mesh_24((Val)new Three.CylinderGeometry(0.3d, 0.6d, 7d, 6d), bark_80, s_69, (J.Xn(T_77, ref S[228]) + (Lib.Cos(a_96) * 4d)), ((by_79 + H_78) + 1.2d), (J.Zn(T_77, ref S[229]) + (Lib.Sin(a_96) * 4d)));
_ = J.M(J.Get(b_97, N.rotation, ref S[230]), N.set, ref S[231], (Lib.Sin(a_96) * 0.9d), 0d, ((-Lib.Cos(a_96)) * 0.9d));
} } }
{ Val puffs_98 = J.A();
Val R_99 = M_world.rng_19(77d);
{ double i_101 = 0d;
for (; (i_101 < 16d); i_101++) { { double a_102 = (i_101 * 2.4d);
double r_103 = ((i_101 < 4d) ? 1.5d : (3d + ((i_101 % 3d) * 1.3d)));
double w_104 = (2.7d + ((i_101 % 4d) * 0.5d));
_ = J.M(puffs_98, N.push, ref S[232], J.O(L8, (J.Xn(T_77, ref S[233]) + (Lib.Cos(a_102) * r_103)), ((((by_79 + H_78) + 5.4d) + ((i_101 % 4d) * 0.8d)) + ((i_101 < 4d) ? 1.6d : 0d)), (J.Zn(T_77, ref S[234]) + (Lib.Sin(a_102) * r_103)), w_104, (w_104 * 0.62d), J.At(J.A(14711330d, 13123626d, 15771950d), (i_101 % 3d))));
} } }
Val n_100 = J.At(J.A(320d, 640d, 1000d), (J.NN(out Val t10, J.Get(G_68, N.quality, ref S[235])) ? J.N(t10) : 1d));
_ = M_flora.crown_29(s_69, puffs_98, n_100, (0.3d * Math.Sqrt((1000d / J.N(n_100)))), R_99);
}
_ = J.M(J.Get(G_68, N.platforms, ref S[236]), N.push, ref S[237], J.O(L2, J.X(T_77, ref S[238]), J.Z(T_77, ref S[239]), 4.7d, (by_79 + H_78), ((by_79 + H_78) - 1.4d), true, nest_83));
_ = J.M(M_world.colliders_154, N.push, ref S[240], J.O(L9, J.X(T_77, ref S[241]), J.Z(T_77, ref S[242]), 2.9d, ((by_79 + H_78) - 1.5d)));
_ = J.Set(self, N.leafAt, ref S[245], (Val)new Three.Vector3(J.X(T_77, ref S[243]), ((by_79 + H_78) + 6d), J.Z(T_77, ref S[244])));
Val C0_84 = M_world.P_147((Val)("main"), 0d, 0d, 0d);
a0_85 = Lib.Atan2((J.Zn(C0_84, ref S[246]) - J.Zn(T_77, ref S[247])), (J.Xn(C0_84, ref S[248]) - J.Xn(T_77, ref S[249])));
_ = J.M(J.A((-0.75d), 0d, 0.75d), N.forEach, ref S[250], J.F1((_17, da_105) => { Val a_106 = J.Add((Val)(a0_85), da_105);
Val hp_107 = (Val)new Three.Vector3((J.Xn(T_77, ref S[251]) + (Lib.Cos(J.N(a_106)) * 11d)), 0d, (J.Zn(T_77, ref S[252]) + (Lib.Sin(J.N(a_106)) * 11d)));
_ = J.Set(hp_107, N.y, ref S[255], M_world.groundAt_144(J.Xn(hp_107, ref S[253]), J.Zn(hp_107, ref S[254]), (by_79 + 4d)));
_ = J.M(J.Get(self, N.lanterns, ref S[256]), N.push, ref S[257], J.New((Val)SkyLantern_27, hp_107, (((by_79 + H_78) + 3.5d) - J.Yn(hp_107, ref S[258])), s_69, G_68));
return default(Val);
}));
_ = blossom_73("main-lantern", "main", (Val)new Three.Vector3(J.X(T_77, ref S[259]), ((by_79 + H_78) + 1.3d), J.Z(T_77, ref S[260])));
_ = J.M(J.Get(Q_70, N.summits, ref S[261]), N.push, ref S[262], J.New((Val)M_quests.Summit_26, "main-lantern", (Val)new Three.Vector3(J.X(T_77, ref S[263]), (by_79 + H_78), J.Z(T_77, ref S[264])), 4.4d));
}
{ Val mist_108 = J.M(M_world.ISLANDS_128, N.find, ref S[265], J.F1((_18, i_120) => (Val)(J.Eq(J.Get(i_120, N.id, ref S[266]), (Val)("mist")))));
Val C_109 = M_world.P_147((Val)("mist"), 0d, 0d, 0d);
Val dir_110 = J.M((Val)new Three.Vector3(17d, 0d, 13d), N.normalize, ref S[267]);
_ = J.Set(self, N.mistY, ref S[269], J.Get(mist_108, N.cy, ref S[268]));
Val a_111 = J.M(J.M(C_109, N.clone, ref S[270]), N.addScaledVector, ref S[271], dir_110, 34d);
Val b_112 = J.M(J.M(C_109, N.clone, ref S[272]), N.addScaledVector, ref S[273], dir_110, 17d);
_ = J.Set(a_111, N.y, ref S[277], M_world.groundAt_144(J.Xn(a_111, ref S[274]), J.Zn(a_111, ref S[275]), (J.Gn(mist_108, N.cy, ref S[276]) + 10d)));
double deck_113 = Lib.Max(J.N(J.Add(J.Add(J.Get(mist_108, N.cy, ref S[278]), J.Get(M_world.LAKE_86, N.full, ref S[279])), (Val)(0.8d))), (J.Yn(a_111, ref S[280]) - 0.1d));
double len_114 = J.N(J.M(a_111, N.distanceTo, ref S[281], (Val)new Three.Vector3(J.X(b_112, ref S[282]), J.Y(a_111, ref S[283]), J.Z(b_112, ref S[284]))));
Val wood_115 = lit_23(9069636d, default(Val));
Val dark_116 = lit_23(5914672d, default(Val));
Val g_117 = (Val)new Three.Group();
_ = J.M(J.Get(g_117, N.position, ref S[285]), N.set, ref S[286], ((J.Xn(a_111, ref S[287]) + J.Xn(b_112, ref S[288])) / 2d), deck_113, ((J.Zn(a_111, ref S[289]) + J.Zn(b_112, ref S[290])) / 2d));
_ = J.Set(J.Get(g_117, N.rotation, ref S[294]), N.y, ref S[295], Lib.Atan2((-J.Zn(dir_110, ref S[292])), J.Xn(dir_110, ref S[293])));
_ = J.M(s_69, N.add, ref S[296], g_117);
{ double i_121 = 0d;
for (; (i_121 < Math.Floor((len_114 / 0.62d))); i_121++) { { _ = mesh_24((Val)new Three.BoxGeometry(0.52d, 0.16d, 2.6d), (J.T((i_121 % 2d)) ? wood_115 : lit_23(8280636d, default(Val))), g_117, ((((-len_114) / 2d) + 0.31d) + (i_121 * 0.62d)), (-0.08d), 0d);
} } }
{ double i_122 = 0d;
for (; (i_122 <= 4d); i_122++) { { { Arr t12 = (kept330 ??= J.It(J.A((-1d), 1d))); for (int it12 = 0; it12 < t12.n; it12++) { Val sd_123 = t12.a[it12];
{ _ = mesh_24((Val)new Three.CylinderGeometry(0.14d, 0.17d, 9d, 6d), dark_116, g_117, (((-len_114) / 2d) + ((i_122 * len_114) / 4d)), (-4.4d), (J.N(sd_123) * 1.25d));
} } }
} } }
{ Arr t13 = (kept331 ??= J.It(J.A((-1d), 1d))); for (int it13 = 0; it13 < t13.n; it13++) { Val sd_124 = t13.a[it13];
{ _ = mesh_24((Val)new Three.BoxGeometry(len_114, 0.1d, 0.1d), dark_116, g_117, 0d, 0.9d, (J.N(sd_124) * 1.25d));
} } }
Val lampPost_118 = mesh_24((Val)new Three.CylinderGeometry(0.1d, 0.12d, 2.4d, 6d), dark_116, g_117, (((-len_114) / 2d) + 0.3d), 1.2d, 1.25d);
_ = J.Set(lampPost_118, N.castShadow, ref S[297], false);
_ = J.Set(self, N.pierLamp, ref S[298], M_fx.glowSprite_24((Val)(16767120d), 2.2d, 0.8d));
_ = J.M(J.Get(J.Get(self, N.pierLamp, ref S[299]), N.position, ref S[300]), N.set, ref S[301], (((-len_114) / 2d) + 0.3d), 2.5d, 1.25d);
_ = J.M(g_117, N.add, ref S[302], J.Get(self, N.pierLamp, ref S[303]));
{ double i_125 = 0d;
for (; (i_125 <= Math.Ceiling((len_114 / 1.1d))); i_125++) { { Val q_126 = J.M(J.M(a_111, N.clone, ref S[304]), N.lerp, ref S[305], b_112, Lib.Min(1d, ((i_125 * 1.1d) / len_114)));
_ = J.M(J.Get(G_68, N.platforms, ref S[306]), N.push, ref S[307], J.O(L10, J.X(q_126, ref S[308]), J.Z(q_126, ref S[309]), 1.35d, deck_113, (deck_113 - 0.6d), true));
} } }
_ = J.Set(self, N.tip, ref S[312], J.M(J.M(b_112, N.clone, ref S[310]), N.setY, ref S[311], deck_113));
_ = J.Set(self, N.dir, ref S[313], dir_110);
_ = J.Set(self, N.leaps, ref S[314], J.A());
_ = J.Set(self, N.scare, ref S[315], 0d);
Val bob_119 = (Val)new Three.Group();
_ = mesh_24((Val)new Three.SphereGeometry(0.2d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L11, 16734794d)), bob_119, default(Val), default(Val), default(Val));
_ = mesh_24((Val)new Three.SphereGeometry(0.2d, 8d, 6d, 0d, 6.3d, 0d, 1.4d), (Val)new Three.MeshBasicMaterial(J.O(L11, 16777215d)), bob_119, 0d, 0.05d, 0d);
_ = J.M(bob_119, N.add, ref S[316], M_fx.glowSprite_24((Val)(16760992d), 1.2d, 0.5d));
_ = J.Set(bob_119, N.visible, ref S[317], false);
_ = J.Set(J.Get(bob_119, N.userData, ref S[319]), N.level, ref S[320], "mist");
_ = J.M(s_69, N.add, ref S[321], bob_119);
_ = J.Set(self, N.bob, ref S[322], bob_119);
_ = J.Set(self, N.line, ref S[324], (Val)new Three.Line(J.M((Val)new Three.BufferGeometry(), N.setFromPoints, ref S[323], J.A((Val)new Three.Vector3(), (Val)new Three.Vector3())), (Val)new Three.LineBasicMaterial(J.O(L12, 15263984d, true, 0.6d))));
_ = J.Set(J.Get(self, N.line, ref S[326]), N.visible, ref S[327], false);
_ = J.Set(J.Get(self, N.line, ref S[329]), N.frustumCulled, ref S[330], false);
_ = J.Set(J.Get(J.Get(self, N.line, ref S[333]), N.userData, ref S[334]), N.level, ref S[335], "mist");
_ = J.M(s_69, N.add, ref S[336], J.Get(self, N.line, ref S[337]));
_ = blossom_73("mist-fish", "mist", J.M(J.M(J.M(J.Get(self, N.tip, ref S[338]), N.clone, ref S[339]), N.setY, ref S[340], (deck_113 + 1.4d)), N.addScaledVector, ref S[341], dir_110, 2d));
}
{ Val H_127 = default(Val);
double out_129 = default(double);
Val frame_132 = default(Val);
H_127 = M_world.P_147((Val)("gale"), (-6d), 26d, 0d);
Val C0_128 = M_world.P_147((Val)("gale"), 0d, 0d, 0d);
out_129 = Lib.Atan2((J.Zn(H_127, ref S[342]) - J.Zn(C0_128, ref S[343])), (J.Xn(H_127, ref S[344]) - J.Xn(C0_128, ref S[345])));
_ = J.Set(self, N.harp, ref S[346], J.O(L13, H_127, "idle", 0d, J.A(), 0d, 0d));
_ = mesh_24((Val)new Three.CylinderGeometry(1.5d, 1.8d, 0.5d, 9d), lit_23(10135232d, default(Val)), s_69, J.X(H_127, ref S[347]), (J.Yn(H_127, ref S[348]) + 0.1d), J.Z(H_127, ref S[349]));
_ = J.M(J.Get(G_68, N.platforms, ref S[350]), N.push, ref S[351], J.O(L10, J.X(H_127, ref S[352]), J.Z(H_127, ref S[353]), 1.6d, (J.Yn(H_127, ref S[354]) + 0.35d), (J.Yn(H_127, ref S[355]) - 0.5d), true));
_ = J.Set(self, N.stoneGlow, ref S[356], M_fx.glowSprite_24((Val)(12580095d), 0.01d, 0.8d));
_ = J.M(J.Get(J.Get(self, N.stoneGlow, ref S[357]), N.position, ref S[358]), N.set, ref S[359], J.X(H_127, ref S[360]), (J.Yn(H_127, ref S[361]) + 1.2d), J.Z(H_127, ref S[362]));
_ = J.M(s_69, N.add, ref S[363], J.Get(self, N.stoneGlow, ref S[364]));
Val NOTES_130 = J.A(0d, 2d, 4d, 7d, 9d);
Val brass_131() => lit_23(13148240d, default(Val));
frame_132 = lit_23(7035464d, default(Val));
_ = J.M(NOTES_130, N.forEach, ref S[365], J.F2((_20, n_133, i_134) => { double a_135 = (out_129 + ((J.N(i_134) - 2d) * 0.5d));
double x_136 = (J.Xn(H_127, ref S[366]) + (Lib.Cos(a_135) * 6.5d));
double z_137 = (J.Zn(H_127, ref S[367]) + (Lib.Sin(a_135) * 6.5d));
double gy_138 = M_world.groundAt_144(x_136, z_137, (J.Yn(H_127, ref S[368]) + 6d));
double len_139 = (4.2d - (J.N(i_134) * 0.45d));
Val g_140 = (Val)new Three.Group();
_ = J.M(J.Get(g_140, N.position, ref S[369]), N.set, ref S[370], x_136, gy_138, z_137);
_ = J.Set(J.Get(g_140, N.rotation, ref S[372]), N.y, ref S[373], (-a_135));
_ = J.M(s_69, N.add, ref S[374], g_140);
{ Arr t19 = (kept332 ??= J.It(J.A((-0.7d), 0.7d))); for (int it19 = 0; it19 < t19.n; it19++) { Val sd_143 = t19.a[it19];
{ _ = mesh_24((Val)new Three.CylinderGeometry(0.12d, 0.15d, 5.6d, 6d), frame_132, g_140, 0d, 2.8d, sd_143);
} } }
_ = mesh_24((Val)new Three.BoxGeometry(0.25d, 0.25d, 1.8d), frame_132, g_140, 0d, 5.6d, 0d);
Val tube_141 = mesh_24((Val)new Three.CylinderGeometry(0.2d, 0.2d, len_139, 8d), brass_131(), g_140, 0d, (5.4d - (len_139 / 2d)), 0d);
_ = J.M(J.Get(tube_141, N.geometry, ref S[375]), N.translate, ref S[376], 0d, ((-len_139) / 2d), 0d);
_ = J.Set(J.Get(tube_141, N.position, ref S[378]), N.y, ref S[379], 5.4d);
Val glow_142 = M_fx.glowSprite_24((Val)(12580095d), 0.01d, 0.9d);
_ = J.Set(J.Get(glow_142, N.position, ref S[381]), N.y, ref S[382], (5.2d - (len_139 / 2d)));
_ = J.M(g_140, N.add, ref S[383], glow_142);
_ = J.M(M_world.colliders_154, N.push, ref S[384], J.O(L9, x_136, z_137, 0.9d, (gy_138 + 5.6d)));
_ = J.M(J.Get(self, N.chimes, ref S[385]), N.push, ref S[386], J.O(L14, J.Add(n_133, (Val)(12d)), (Val)new Three.Vector3(x_136, (gy_138 + 3d), z_137), tube_141, glow_142, 0d, 0d));
return default(Val);
}));
_ = blossom_73("gale-harp", "gale", J.M(J.M(H_127, N.clone, ref S[387]), N.setY, ref S[388], (J.Yn(H_127, ref S[389]) + 1.8d)));
}
{ Val rune_152 = default(Val);
Val pts_153 = default(Val);
Val O_144 = M_world.P_147((Val)("dusk"), (-20d), (-26d), 0d);
Val C0_145 = M_world.P_147((Val)("dusk"), 0d, 0d, 0d);
Val stone_146 = lit_23(7236224d, default(Val));
double face_147 = Lib.Atan2((J.Zn(C0_145, ref S[390]) - J.Zn(O_144, ref S[391])), (J.Xn(C0_145, ref S[392]) - J.Xn(O_144, ref S[393])));
_ = J.Set(self, N.obs, ref S[394], O_144);
_ = mesh_24((Val)new Three.CylinderGeometry(3.6d, 3.9d, 4d, 12d), stone_146, s_69, J.X(O_144, ref S[395]), (J.Yn(O_144, ref S[396]) + 1.6d), J.Z(O_144, ref S[397]));
Val dome_148 = mesh_24((Val)new Three.SphereGeometry(3.7d, 14d, 8d, 0d, (Math.PI * 2d), 0d, (Math.PI / 2d)), lit_23(4872842d, default(Val)), s_69, J.X(O_144, ref S[398]), (J.Yn(O_144, ref S[399]) + 3.6d), J.Z(O_144, ref S[400]));
Val scope_149 = mesh_24((Val)new Three.CylinderGeometry(0.45d, 0.7d, 6d, 10d), lit_23(11569744d, default(Val)), s_69, 0d, 0d, 0d);
_ = J.M(J.Get(scope_149, N.position, ref S[401]), N.set, ref S[402], (J.Xn(O_144, ref S[403]) - (Lib.Cos(face_147) * 1.6d)), (J.Yn(O_144, ref S[404]) + 6.3d), (J.Zn(O_144, ref S[405]) - (Lib.Sin(face_147) * 1.6d)));
_ = J.M(J.Get(scope_149, N.rotation, ref S[406]), N.set, ref S[407], 0d, 0d, 0d);
_ = J.M(scope_149, N.lookAt, ref S[408], (J.Xn(O_144, ref S[409]) - (Lib.Cos(face_147) * 9d)), (J.Yn(O_144, ref S[410]) + 13d), (J.Zn(O_144, ref S[411]) - (Lib.Sin(face_147) * 9d)));
_ = J.M(scope_149, N.rotateX, ref S[412], (Math.PI / 2d));
_ = J.Set(self, N.scopeDir, ref S[414], J.M((Val)new Three.Vector3((-Lib.Cos(face_147)), 0.32d, (-Lib.Sin(face_147))), N.normalize, ref S[413]));
Val door_150 = mesh_24((Val)new Three.BoxGeometry(0.2d, 2.4d, 1.6d), lit_23(3811872d, default(Val)), s_69, (J.Xn(O_144, ref S[415]) + (Lib.Cos(face_147) * 3.75d)), (J.Yn(O_144, ref S[416]) + 1.2d), (J.Zn(O_144, ref S[417]) + (Lib.Sin(face_147) * 3.75d)));
_ = J.Set(J.Get(door_150, N.rotation, ref S[419]), N.y, ref S[420], (-face_147));
_ = J.M(M_world.colliders_154, N.push, ref S[421], J.O(L9, J.X(O_144, ref S[422]), J.Z(O_144, ref S[423]), 4d, (J.Yn(O_144, ref S[424]) + 7.3d)));
_ = J.M(J.Get(G_68, N.platforms, ref S[425]), N.push, ref S[426], J.O(L2, J.X(O_144, ref S[427]), J.Z(O_144, ref S[428]), 3.9d, (J.Yn(O_144, ref S[429]) + 7.3d), (J.Yn(O_144, ref S[430]) + 3d), true, dome_148));
_ = J.Set(self, N.door, ref S[434], (Val)new Three.Vector3((J.Xn(O_144, ref S[431]) + (Lib.Cos(face_147) * 5.2d)), J.Y(O_144, ref S[432]), (J.Zn(O_144, ref S[433]) + (Lib.Sin(face_147) * 5.2d))));
_ = J.Set(self, N.doorLamp, ref S[435], M_fx.glowSprite_24((Val)(12101887d), 2.4d, 0.7d));
_ = J.M(J.Get(J.Get(self, N.doorLamp, ref S[436]), N.position, ref S[437]), N.set, ref S[438], J.X(J.Get(self, N.door, ref S[439]), ref S[440]), (J.Yn(O_144, ref S[441]) + 2.8d), J.Z(J.Get(self, N.door, ref S[442]), ref S[443]));
_ = J.M(s_69, N.add, ref S[444], J.Get(self, N.doorLamp, ref S[445]));
Val SPOTS_151 = J.A(J.A(26d, 18d), J.A(20d, (-16d)), J.A((-8d), (-26d)), J.A((-30d), (-16d)), J.A((-14d), 4d));
rune_152 = (Val)new Three.MeshBasicMaterial(J.O(L11, 9075416d));
_ = J.M(SPOTS_151, N.forEach, ref S[446], J.F2((_21, p21_0, i_166) => { Val lx_164 = J.At(p21_0, 0d);
Val lz_165 = J.At(p21_0, 1d);
Val p_167 = M_world.P_147((Val)("dusk"), J.N(lx_164), J.N(lz_165), 0d);
Val g_168 = (Val)new Three.Group();
_ = J.M(J.Get(g_168, N.position, ref S[447]), N.copy, ref S[448], p_167);
_ = J.M(s_69, N.add, ref S[449], g_168);
Val geo_169 = (Val)new Three.CylinderGeometry(0.5d, 0.85d, 3d, 5d);
_ = J.M(geo_169, N.translate, ref S[450], 0d, 1.5d, 0d);
_ = mesh_24(geo_169, lit_23(5920368d, default(Val)), g_168, default(Val), default(Val), default(Val));
Val r_170 = mesh_24((Val)new Three.OctahedronGeometry(0.32d), rune_152, g_168, 0d, 3.4d, 0d);
Val flame_171 = M_fx.glowSprite_24((Val)(13682943d), 0.01d, 1d);
_ = J.Set(J.Get(flame_171, N.position, ref S[452]), N.y, ref S[453], 3.4d);
_ = J.M(g_168, N.add, ref S[454], flame_171);
Val hint_172 = M_fx.glowSprite_24((Val)(8022744d), 2d, 0.45d);
_ = J.Set(J.Get(hint_172, N.position, ref S[456]), N.y, ref S[457], 3.4d);
_ = J.M(g_168, N.add, ref S[458], hint_172);
Val beam_173 = M_entities.beacon_35(13156607d);
_ = J.Set(J.Get(beam_173, N.material, ref S[460]), N.opacity, ref S[461], 0.12d);
_ = J.Set(beam_173, N.visible, ref S[462], false);
_ = J.M(g_168, N.add, ref S[463], beam_173);
_ = J.M(M_world.colliders_154, N.push, ref S[464], J.O(L9, J.X(p_167, ref S[465]), J.Z(p_167, ref S[466]), 0.8d, (J.Yn(p_167, ref S[467]) + 3d)));
Val star_174 = (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L15, J.Get(J.Get(M_fx.glowSprite_24((Val)(16777215d), 1d, 1d), N.material, ref S[468]), N.map, ref S[469]), 15659263d, true, Three.AdditiveBlending, false, false)));
_ = J.M(J.Get(star_174, N.scale, ref S[470]), N.setScalar, ref S[471], 9d);
_ = J.M(J.Get(star_174, N.position, ref S[472]), N.set, ref S[473], J.X(p_167, ref S[474]), (J.Yn(p_167, ref S[475]) + 95d), J.Z(p_167, ref S[476]));
_ = J.Set(star_174, N.visible, ref S[477], false);
_ = J.Set(J.Get(star_174, N.userData, ref S[479]), N.level, ref S[480], "dusk");
_ = J.M(s_69, N.add, ref S[481], star_174);
_ = J.M(J.Get(self, N.stones, ref S[482]), N.push, ref S[483], (Val)J.O0().Put(N.i, i_166).Put(N.pos, p_167).Put(N.top, J.M(J.M(p_167, N.clone, ref S[484]), N.setY, ref S[485], (J.Yn(p_167, ref S[486]) + 3.4d))).Put(N.flame, flame_171).Put(N.hint, hint_172).Put(N.beam, beam_173).Put(N.star, star_174).Put(N.rune, r_170).Put(N.lit, false).Getter(N.radius, J.F0((self22) => { return (Val)((J.T(J.Get(self22, N.lit, ref S[487])) ? 9d : 0d));
})));
return default(Val);
}));
pts_153 = J.M(J.Get(self, N.stones, ref S[488]), N.map, ref S[489], J.F1((_23, t_175) => J.Get(J.Get(t_175, N.star, ref S[490]), N.position, ref S[491])));
Val order_154 = J.A(0d, 1d, 2d, 3d, 4d, 0d);
_ = J.Set(self, N.lines, ref S[494], (Val)new Three.Line(J.M((Val)new Three.BufferGeometry(), N.setFromPoints, ref S[492], J.M(order_154, N.map, ref S[493], J.F1((_24, k_176) => J.GetK(pts_153, k_176)))), (Val)new Three.LineBasicMaterial(J.O(L16, 12103935d, true, 0.5d, false, Three.AdditiveBlending))));
_ = J.Set(J.Get(self, N.lines, ref S[496]), N.visible, ref S[497], false);
_ = J.Set(J.Get(J.Get(self, N.lines, ref S[500]), N.userData, ref S[501]), N.level, ref S[502], "dusk");
_ = J.M(s_69, N.add, ref S[503], J.Get(self, N.lines, ref S[504]));
Val cv_155 = J.M(Lib.g_document, N.createElement, ref S[505], "canvas");
_ = J.Set(cv_155, N.width, ref S[506], 512d);
_ = J.Set(cv_155, N.height, ref S[507], 256d);
Val c_156 = J.M(cv_155, N.getContext, ref S[508], "2d");
Val gr_157 = J.M(c_156, N.createLinearGradient, ref S[509], 0d, 0d, 0d, 256d);
_ = J.M(gr_157, N.addColorStop, ref S[510], 0d, "#3a2c4a");
_ = J.M(gr_157, N.addColorStop, ref S[511], 0.5d, "#1c1426");
_ = J.M(gr_157, N.addColorStop, ref S[512], 1d, "#2a1c30");
_ = J.Set(c_156, N.fillStyle, ref S[513], gr_157);
_ = J.M(c_156, N.fillRect, ref S[514], 0d, 0d, 512d, 256d);
{ double k_177 = 0d;
for (; (k_177 < 40d); k_177++) { { _ = J.Set(c_156, N.fillStyle, ref S[515], string.Concat(new string[] { "rgba(", J.S((120d + (Lib.Random() * 80d))), ",", J.S((90d + (Lib.Random() * 60d))), ",", J.S((160d + (Lib.Random() * 60d))), ",0.25)" }));
_ = J.M(c_156, N.beginPath, ref S[516]);
_ = J.MN(c_156, N.ellipse, ref S[517], J.L((Lib.Random() * 512d), (Lib.Random() * 256d), (10d + (Lib.Random() * 40d)), (4d + (Lib.Random() * 12d)), 0d, 0d, 6.3d));
_ = J.M(c_156, N.fill, ref S[518]);
} } }
_ = J.Set(c_156, N.shadowColor, ref S[519], "#ffb040");
_ = J.Set(c_156, N.shadowBlur, ref S[520], 10d);
_ = J.Set(c_156, N.lineCap, ref S[521], "round");
{ double k_178 = 0d;
for (; (k_178 < 34d); k_178++) { { _ = J.Set(c_156, N.strokeStyle, ref S[522], ((Lib.Random() < 0.3d) ? "#ffd27a" : "#ff6a20"));
_ = J.Set(c_156, N.lineWidth, ref S[523], (1.5d + (Lib.Random() * 3d)));
_ = J.M(c_156, N.beginPath, ref S[524]);
double x_179 = (Lib.Random() * 512d);
double y_180 = (30d + (Lib.Random() * 196d));
_ = J.M(c_156, N.moveTo, ref S[525], x_179, y_180);
{ double j_181 = 0d;
for (; (j_181 < 6d); j_181++) { { _ = (x_179 += ((Lib.Random() - 0.3d) * 40d));
_ = (y_180 += ((Lib.Random() - 0.5d) * 22d));
_ = J.M(c_156, N.lineTo, ref S[526], x_179, y_180);
} } }
_ = J.M(c_156, N.stroke, ref S[527]);
} } }
Val tex_158 = (Val)new Three.CanvasTexture(cv_155);
_ = J.Set(tex_158, N.colorSpace, ref S[528], Three.SRGBColorSpace);
Val planet_159 = (Val)new Three.Group();
Val ball_160 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(62d, 32d, 20d), (Val)new Three.MeshBasicMaterial(J.O(L17, tex_158, false)));
_ = J.Set(J.Get(ball_160, N.rotation, ref S[530]), N.z, ref S[531], 0.3d);
_ = J.M(planet_159, N.add, ref S[532], ball_160);
_ = J.Set(self, N.ball, ref S[533], ball_160);
Val ring_161 = (Val)new Three.Mesh((Val)new Three.RingGeometry(84d, 118d, 64d), (Val)new Three.MeshBasicMaterial(J.O(L18, 16754784d, true, 0.35d, Three.DoubleSide, false, Three.AdditiveBlending, false)));
_ = J.M(J.Get(ring_161, N.rotation, ref S[534]), N.set, ref S[535], 1.25d, 0.2d, 0.3d);
_ = J.M(planet_159, N.add, ref S[536], ring_161);
Val moon_162 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(9d, 16d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L19, 13154528d, false)));
_ = J.M(J.Get(moon_162, N.position, ref S[537]), N.set, ref S[538], 150d, 40d, (-20d));
_ = J.M(planet_159, N.add, ref S[539], moon_162);
Val halo_163 = M_fx.glowSprite_24((Val)(16742960d), 260d, 0.45d);
_ = J.Set(J.Get(halo_163, N.material, ref S[541]), N.fog, ref S[542], false);
_ = J.M(planet_159, N.add, ref S[543], halo_163);
_ = J.Set(planet_159, N.visible, ref S[544], false);
_ = J.Set(J.Get(planet_159, N.userData, ref S[546]), N.global, ref S[547], true);
_ = J.M(s_69, N.add, ref S[548], planet_159);
_ = J.Set(self, N.planet, ref S[549], planet_159);
_ = blossom_73("dusk-stars", "dusk", J.M(J.M(J.Get(self, N.door, ref S[550]), N.clone, ref S[551]), N.setY, ref S[552], (J.Yn(O_144, ref S[553]) + 1.6d)));
}
_ = J.Set(Q_70, N.all, ref S[555], Lib.Object_values(J.Get(Q_70, N.blossoms, ref S[554])));
return default(Val);
}
public static Val Wonders_29_restore(Val self) { Val W_182 = default(Val);
W_182 = J.Get(J.Get(J.Get(self, N.G, ref S[556]), N.state, ref S[557]), N.wonders, ref S[558]);
_ = J.M(J.Get(self, N.stones, ref S[559]), N.forEach, ref S[560], J.F2((_26, t_183, i_184) => { if (J.T(J.GetK(J.Get(W_182, N.stars, ref S[561]), i_184))) { _ = J.M(self, N.lightStone, ref S[562], t_183, true);
}
return default(Val);
}));
if (J.T(J.Get(W_182, N.cinder, ref S[563]))) { _ = J.Set(J.Get(self, N.planet, ref S[565]), N.visible, ref S[566], true);
}
if (J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[567]), N.state, ref S[568]), N.solved, ref S[569]), "gale-harp"))) { _ = J.Set(J.Get(self, N.harp, ref S[571]), N.state, ref S[572], "done");
}
return default(Val);
}
public static Val Wonders_29_lights(Val self) { return J.M(J.Get(self, N.lanterns, ref S[573]), N.concat, ref S[574], J.Get(self, N.stones, ref S[575]));
}
public static Val Wonders_29_fireAt(Val self, Val pos_185, Val r_186) { bool hit_187 = false;
Val G_188 = J.Get(self, N.G, ref S[576]);
{ Arr t34 = J.It(J.Get(self, N.lanterns, ref S[577])); for (int it34 = 0; it34 < t34.n; it34++) { Val l_189 = t34.a[it34];
{ if (((J.N(J.M(J.Get(l_189, N.top, ref S[580]), N.distanceTo, ref S[581], pos_185)) < J.N(J.Add(r_186, (Val)(1.5d)))) && J.T(J.M(l_189, N.ignite, ref S[582], G_188)))) { _ = (hit_187 = true);
}
} } }
{ Arr t35 = J.It(J.Get(self, N.stones, ref S[583])); for (int it35 = 0; it35 < t35.n; it35++) { Val t_190 = t35.a[it35];
{ if ((!J.T(J.Get(t_190, N.lit, ref S[584])) && (J.N(J.M(J.Get(t_190, N.top, ref S[587]), N.distanceTo, ref S[588], pos_185)) < J.N(J.Add(r_186, (Val)(1.6d)))))) { _ = J.M(self, N.lightStone, ref S[589], t_190, false);
_ = (hit_187 = true);
}
} } }
if ((J.T(J.M(self, N.inLake, ref S[590], pos_185, J.Add(r_186, (Val)(2d)))) && (J.Yn(pos_185, ref S[593]) < J.N(J.Add(J.M(self, N.lakeY, ref S[594]), (Val)(1.2d)))))) { _ = J.Set(self, N.scare, ref S[595], 5d);
}
return (Val)(hit_187);
}
public static Val Wonders_29_waterAt(Val self, Val pos_191, Val r_192) { bool hit_193 = false;
{ Arr t36 = J.It(J.Get(self, N.lanterns, ref S[596])); for (int it36 = 0; it36 < t36.n; it36++) { Val l_194 = t36.a[it36];
{ if (((near_25(J.Get(l_194, N.pos, ref S[597]), pos_191, J.Add(r_192, (Val)(1.4d))) && (Math.Abs((J.Yn(J.Get(l_194, N.pos, ref S[601]), ref S[602]) - J.Yn(pos_191, ref S[603]))) < 4d)) && J.T(J.M(l_194, N.douse, ref S[604])))) { _ = (hit_193 = true);
}
} } }
if (((J.T(J.M(self, N.inLake, ref S[605], pos_191, J.Add(r_192, (Val)(9d)))) && (J.N(J.Get(self, N.scare, ref S[607])) <= 0d)) && (J.Len(J.M(J.Get(self, N.leaps, ref S[611]), N.filter, ref S[612], J.F1((_31, l_195) => J.Get(l_195, N.stirred, ref S[613])))) < 3d))) { { double k_196 = 0d;
for (; (k_196 < 3d); k_196++) { { _ = J.M(self, N.leap, ref S[614], true, pos_191, (k_196 * 0.25d));
} } }
}
return (Val)(hit_193);
}
public static Val Wonders_29_gust(Val self, Val pl_197, Val f_198) { { Arr t37 = J.It(J.Get(self, N.leaps, ref S[615])); for (int it37 = 0; it37 < t37.n; it37++) { Val l_201 = t37.a[it37];
{ if (J.T(J.Get(l_201, N.caught, ref S[616]))) { continue;
}
double dx_202 = (J.Xn(J.Get(l_201, N.at, ref S[617]), ref S[618]) - J.Xn(J.Get(pl_197, N.pos, ref S[619]), ref S[620]));
double dz_203 = (J.Zn(J.Get(l_201, N.at, ref S[621]), ref S[622]) - J.Zn(J.Get(pl_197, N.pos, ref S[623]), ref S[624]));
double d_204 = Lib.Hypot(dx_202, dz_203);
if ((((d_204 < 16d) && (J.Yn(J.Get(l_201, N.at, ref S[628]), ref S[629]) > J.N(J.Add(J.M(self, N.lakeY, ref S[630]), (Val)(0.6d))))) && ((((dx_202 * J.Xn(f_198, ref S[633])) + (dz_203 * J.Zn(f_198, ref S[634]))) / d_204) > 0.55d))) { _ = J.M(self, N.catchLeap, ref S[635], l_201);
}
} } }
{ Arr t38 = J.It(J.Get(self, N.lanterns, ref S[636])); for (int it38 = 0; it38 < t38.n; it38++) { Val l_205 = t38.a[it38];
{ double dx_206 = (J.Xn(J.Get(l_205, N.pos, ref S[637]), ref S[638]) - J.Xn(J.Get(pl_197, N.pos, ref S[639]), ref S[640]));
double dz_207 = (J.Zn(J.Get(l_205, N.pos, ref S[641]), ref S[642]) - J.Zn(J.Get(pl_197, N.pos, ref S[643]), ref S[644]));
double d_208 = Lib.Hypot(dx_206, dz_207);
if (((((d_208 > 0.5d) && (d_208 < 12d)) && (Math.Abs((J.Yn(J.Get(l_205, N.pos, ref S[649]), ref S[650]) - J.Yn(J.Get(pl_197, N.pos, ref S[651]), ref S[652]))) < 5d)) && ((d_208 < 2d) || ((((dx_206 * J.Xn(f_198, ref S[655])) + (dz_207 * J.Zn(f_198, ref S[656]))) / d_208) > 0.5d)))) { _ = J.M(l_205, N.push, ref S[657], (dx_206 / d_208), (dz_207 / d_208));
}
} } }
Val best_199 = Val.Null;
double bd_200 = 0.8d;
{ Arr t39 = J.It(J.Get(self, N.chimes, ref S[658])); for (int it39 = 0; it39 < t39.n; it39++) { Val c_209 = t39.a[it39];
{ double dx_210 = (J.Xn(J.Get(c_209, N.pos, ref S[659]), ref S[660]) - J.Xn(J.Get(pl_197, N.pos, ref S[661]), ref S[662]));
double dz_211 = (J.Zn(J.Get(c_209, N.pos, ref S[663]), ref S[664]) - J.Zn(J.Get(pl_197, N.pos, ref S[665]), ref S[666]));
double d_212 = Lib.Hypot(dx_210, dz_211);
if (((d_212 > 14d) || (Math.Abs((J.Yn(J.Get(c_209, N.pos, ref S[671]), ref S[672]) - J.Yn(J.Get(pl_197, N.pos, ref S[673]), ref S[674]))) > 7d))) { continue;
}
double dot_213 = (((dx_210 * J.Xn(f_198, ref S[675])) + (dz_211 * J.Zn(f_198, ref S[676]))) / d_212);
if ((dot_213 > bd_200)) { _ = (bd_200 = dot_213);
_ = (best_199 = c_209);
}
} } }
if (J.T(best_199)) { _ = J.M(self, N.strike, ref S[677], best_199, true);
}
return default(Val);
}
public static Val Wonders_29_targets(Val self, Val consider_214, Val wantFire_215) { if (!J.T(wantFire_215)) { return default(Val);
}
{ Arr t40 = J.It(J.Get(self, N.lanterns, ref S[678])); for (int it40 = 0; it40 < t40.n; it40++) { Val l_216 = t40.a[it40];
{ if (!J.T(J.Get(l_216, N.lit, ref S[679]))) { _ = J.C(consider_214, J.Get(l_216, N.top, ref S[680]), 0.05d);
}
} } }
{ Arr t41 = J.It(J.Get(self, N.stones, ref S[681])); for (int it41 = 0; it41 < t41.n; it41++) { Val t_217 = t41.a[it41];
{ if (!J.T(J.Get(t_217, N.lit, ref S[682]))) { _ = J.C(consider_214, J.Get(t_217, N.top, ref S[683]), (-0.1d));
}
} } }
return default(Val);
}
public static Val Wonders_29_solidHit(Val self, Val p_218) { return (J.T(out Val t42, J.M(J.Get(self, N.lanterns, ref S[684]), N.some, ref S[685], J.F1((_35, l_219) => (Val)((J.N(J.M(J.Get(l_219, N.top, ref S[688]), N.distanceTo, ref S[689], p_218)) < 1.3d))))) ? t42 : J.M(J.Get(self, N.stones, ref S[690]), N.some, ref S[691], J.F1((_36, t_220) => (Val)((J.N(J.M(J.Get(t_220, N.top, ref S[694]), N.distanceTo, ref S[695], p_218)) < 1.2d)))));
}
public static Val Wonders_29_lightStone(Val self, Val t_221, Val quiet_222) { Val G_223 = J.Get(self, N.G, ref S[696]);
_ = J.Set(t_221, N.lit, ref S[697], true);
_ = J.Set(J.Get(t_221, N.beam, ref S[699]), N.visible, ref S[700], true);
_ = J.Set(J.Get(t_221, N.star, ref S[702]), N.visible, ref S[703], true);
_ = J.Set(J.Get(t_221, N.hint, ref S[705]), N.visible, ref S[706], false);
_ = J.Set(J.Get(t_221, N.rune, ref S[708]), N.material, ref S[709], (Val)new Three.MeshBasicMaterial(J.O(L11, 15789311d)));
_ = J.SetK(J.Get(J.Get(J.Get(G_223, N.state, ref S[714]), N.wonders, ref S[715]), N.stars, ref S[716]), J.Get(t_221, N.i, ref S[713]), 1d);
double n_224 = J.Len(J.M(J.Get(self, N.stones, ref S[717]), N.filter, ref S[718], J.F1((_38, x_225) => J.Get(x_225, N.lit, ref S[719]))));
if ((n_224 == 5d)) { _ = J.Set(J.Get(self, N.lines, ref S[721]), N.visible, ref S[722], true);
}
if (J.T(quiet_222)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.bell_26((Val)((19d + (J.N(J.Get(t_221, N.i, ref S[723])) * 2d))), 1d);
_ = M_fx.burst_22(J.Get(t_221, N.top, ref S[724]), J.O(L3, 40d, 13682943d, 6d, 1d, 0.5d, 3d));
_ = M_input.rumble_8(0.4d, 0.3d, 200d);
_ = J.M(G_223, N.save, ref S[725]);
if ((n_224 == 5d)) { _ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_223, N.ui, ref S[726]), N.banner, ref S[727], "the stars answer", "The Lantern-Bearer", "Five stars over Duskmoor. The old telescope can see far tonight.");
} else { _ = J.M(J.Get(G_223, N.ui, ref S[728]), N.hint, ref S[729], string.Concat("A star stone burns. A new star hangs over Duskmoor &nbsp; ", J.S(n_224), " / 5"), 6d);
}
return default(Val);
}
public static Val Wonders_29_telescope(Val self) { Val G_226 = J.Get(self, N.G, ref S[730]);
Val W_227 = J.Get(J.Get(G_226, N.state, ref S[731]), N.wonders, ref S[732]);
Val O_228 = J.Get(self, N.obs, ref S[733]);
Val d_229 = J.Get(self, N.scopeDir, ref S[734]);
_ = J.Set(J.Get(self, N.planet, ref S[736]), N.visible, ref S[737], true);
_ = J.Set(self, N.view, ref S[738], 6d);
_ = J.Set(J.Get(G_226, N.player, ref S[740]), N.frozen, ref S[741], true);
_ = J.M(J.Get(G_226, N.ui, ref S[742]), N.fadeTo, ref S[743], 1d, 0.3d);
_ = J.Set(self, N.fadeIn, ref S[744], 0.4d);
Val eye_230 = (Val)new Three.Vector3(J.X(O_228, ref S[745]), (J.Yn(O_228, ref S[746]) + 9d), J.Z(O_228, ref S[747]));
_ = J.Set(self, N.pendingView, ref S[750], J.O(L20, eye_230, J.M(J.M(eye_230, N.clone, ref S[748]), N.addScaledVector, ref S[749], d_229, 100d)));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
if (!J.T(J.Get(W_227, N.cinder, ref S[751]))) { _ = J.Set(W_227, N.cinder, ref S[752], 1d);
_ = J.M(J.Get(G_226, N.quests, ref S[753]), N.solve, ref S[754], "dusk-stars", false);
_ = J.M(J.Get(G_226, N.ui, ref S[755]), N.banner, ref S[756], "far across the dark", "Cinderglass", "There's a whole other world out there!");
_ = J.M(G_226, N.save, ref S[757]);
} else { _ = J.M(J.Get(G_226, N.ui, ref S[758]), N.hint, ref S[759], "You can see Cinderglass, burning far away in the dark.", 5d);
}
return default(Val);
}
public static Val Wonders_29_strike(Val self, Val c_231, Val byPlayer_232) { _ = J.Set(c_231, N.ring, ref S[760], 1d);
_ = J.Set(c_231, N.swing, ref S[761], 1d);
_ = M_audio.bell_26(J.Get(c_231, N.n, ref S[762]), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_231, N.pos, ref S[763]), N.clone, ref S[764]), N.setY, ref S[765], (J.Yn(J.Get(c_231, N.pos, ref S[766]), ref S[767]) + 1.5d)), J.O(L21, 12d, 12580095d, 3d, 0.6d, 0.35d));
Val h_233 = J.Get(self, N.harp, ref S[768]);
if ((!J.T(byPlayer_232) || !J.Eq(J.Get(h_233, N.state, ref S[769]), (Val)("listen")))) { return default(Val);
}
Val G_234 = J.Get(self, N.G, ref S[770]);
double i_235 = J.N(J.M(J.Get(self, N.chimes, ref S[771]), N.indexOf, ref S[772], c_231));
if (!J.Eq((Val)(i_235), J.GetK(J.Get(h_233, N.song, ref S[773]), J.Get(h_233, N.at, ref S[774])))) { _ = J.Set(h_233, N.state, ref S[775], "idle");
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(G_234, N.ui, ref S[776]), N.hint, ref S[777], "The harp falls silent. Stand on the song stone and listen again.", 5d);
return default(Val);
}
if ((J.N(J.Set(h_233, N.at, ref S[782], J.N(J.Get(h_233, N.at, ref S[781])) + 1d)) < J.Len(J.Get(h_233, N.song, ref S[783])))) { return default(Val);
}
_ = (J.N(J.Set(h_233, N.round, ref S[785], J.N(J.Get(h_233, N.round, ref S[784])) + 1d)) - 1d);
if ((J.N(J.Get(h_233, N.round, ref S[787])) >= 3d)) { _ = J.Set(h_233, N.state, ref S[788], "done");
_ = M_audio.sfx_20((Val)("combo"), default(Val));
_ = J.M(J.Get(G_234, N.quests, ref S[789]), N.solve, ref S[790], "gale-harp", false);
_ = J.M(J.Get(G_234, N.ui, ref S[791]), N.banner, ref S[792], "the wind harp sings", "Galecrest", "A heart blossom opens on the song stone");
_ = J.M(G_234, N.save, ref S[793]);
} else { _ = J.Set(h_233, N.state, ref S[794], "wait");
_ = J.Set(h_233, N.t, ref S[795], 1.4d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_234, N.ui, ref S[796]), N.hint, ref S[797], string.Concat("Right! &nbsp;Round ", J.S(J.Add(J.Get(h_233, N.round, ref S[798]), (Val)(1d))), " of 3"), 3d);
}
return default(Val);
}
public static Val Wonders_29_playSong(Val self) { Val h_236 = J.Get(self, N.harp, ref S[799]);
Val len_237 = J.Add((Val)(3d), J.Get(h_236, N.round, ref S[800]));
Val song_238 = J.A();
{ double k_239 = 0d;
for (; (k_239 < J.N(len_237)); k_239++) { { Val n_240 = default(Val);
do { _ = (n_240 = (Val)(Math.Floor((Lib.Random() * 5d))));
} while ((J.T(k_239) && J.Eq(n_240, J.At(song_238, (k_239 - 1d)))));
_ = J.M(song_238, N.push, ref S[801], n_240);
} } }
_ = J.Set(h_236, N.song, ref S[802], song_238);
_ = J.Set(h_236, N.state, ref S[803], "demo");
_ = J.Set(h_236, N.at, ref S[804], 0d);
_ = J.Set(h_236, N.t, ref S[805], 0.6d);
return default(Val);
}
public static Val Wonders_29_lakeFull(Val self) { return (Val)((J.N(J.Get(M_world.LAKE_86, N.level, ref S[808])) >= (J.N(J.Get(M_world.LAKE_86, N.full, ref S[809])) - 0.05d)));
}
public static Val Wonders_29_lakeY(Val self) { return J.Add(J.Get(self, N.mistY, ref S[810]), J.Get(M_world.LAKE_86, N.level, ref S[811]));
}
public static Val Wonders_29_lakeC(Val self) { return (J.T(out Val t51, J.Get(self, N._lc, ref S[812])) ? t51 : J.Set(self, N._lc, ref S[815], M_world.P_147((Val)("mist"), J.Gn(M_world.LAKE_86, N.lx, ref S[813]), J.N(J.Get(M_world.LAKE_86, N.lz, ref S[814])), 0d)));
}
public static Val Wonders_29_inLake(Val self, Val pos_241, Val p45_1) { Val pad_242 = J.Def(p45_1) ? p45_1 : (Val)(0d);
if (!J.T(J.M(self, N.lakeFull, ref S[816]))) { return (Val)(false);
}
Val c_243 = J.M(self, N.lakeC, ref S[817]);
return (Val)(((Lib.Hypot((J.Xn(pos_241, ref S[823]) - J.Xn(c_243, ref S[824])), (J.Zn(pos_241, ref S[825]) - J.Zn(c_243, ref S[826]))) < J.N(J.Add((Val)((J.Gn(M_world.LAKE_86, N.r, ref S[827]) * M_world.SC_28)), pad_242))) && (Math.Abs((J.Yn(pos_241, ref S[830]) - J.N(J.M(self, N.lakeY, ref S[831])))) < 4d)));
}
public static Val Wonders_29_pick(Val self, Val stirred_244) { Val G_245 = default(Val);
Val W_246 = default(Val);
G_245 = J.Get(self, N.G, ref S[832]);
W_246 = J.Get(J.Get(G_245, N.state, ref S[833]), N.wonders, ref S[834]);
Val opts_247 = J.M(J.M(FISH_28, N.map, ref S[835], J.F1((_47, x_250) => J.A(x_250, (J.N(J.M(x_250, N.w, ref S[836], G_245, J.O(L22, stirred_244))) * (J.T(J.GetK(J.Get(W_246, N.fish, ref S[837]), J.Get(x_250, N.name, ref S[838]))) ? 1d : (1.6d + (J.N((J.T(out Val t53, J.Get(W_246, N.dry, ref S[839])) ? t53 : (Val)(0d))) * 0.15d))))))), N.filter, ref S[840], J.F1((_48, o_251) => (Val)((J.N(J.At(o_251, 1d)) > 0d))));
Val tot_248 = J.M(opts_247, N.reduce, ref S[841], J.F2((_49, a_252, o_253) => J.Add(a_252, J.At(o_253, 1d))), 0d);
double r_249 = (Lib.Random() * J.N(tot_248));
{ Arr t54 = J.It(opts_247); for (int it54 = 0; it54 < t54.n; it54++) { Val x_254 = J.At(t54.a[it54], 0d);
Val w_255 = J.At(t54.a[it54], 1d);
{ if (((r_249 = (r_249 - J.N(w_255))) <= 0d)) { return x_254;
}
} } }
return J.At(J.At(opts_247, 0d), 0d);
}
public static Val Wonders_29_fishMesh(Val self, Val k_256) { Val g_257 = (Val)new Three.Group();
Val m_258 = (Val)new Three.MeshLambertMaterial(J.O(L23, J.Get(k_256, N.col, ref S[842]), (J.Eq(J.Get(k_256, N.name, ref S[843]), (Val)("Lantern Carp")) ? 8010240d : 0d)));
Val body_259 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.5d, 10d, 7d), m_258);
_ = J.M(J.Get(body_259, N.scale, ref S[844]), N.set, ref S[845], 0.42d, 0.55d, 1.1d);
_ = J.M(g_257, N.add, ref S[846], body_259);
Val tail_260 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.32d, 0.5d, 4d), m_258);
_ = J.Set(J.Get(tail_260, N.rotation, ref S[848]), N.x, ref S[849], ((-Math.PI) / 2d));
_ = J.M(J.Get(tail_260, N.scale, ref S[850]), N.set, ref S[851], 0.3d, 1d, 1d);
_ = J.Set(J.Get(tail_260, N.position, ref S[853]), N.z, ref S[854], (-0.72d));
_ = J.M(g_257, N.add, ref S[855], tail_260);
Val eye_261 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.06d, 6d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L11, 1052688d)));
_ = J.M(J.Get(eye_261, N.position, ref S[856]), N.set, ref S[857], 0.17d, 0.1d, 0.36d);
_ = J.M(g_257, N.add, ref S[858], eye_261);
Val e2_262 = J.M(eye_261, N.clone, ref S[859]);
_ = J.Set(J.Get(e2_262, N.position, ref S[861]), N.x, ref S[862], (-0.17d));
_ = J.M(g_257, N.add, ref S[863], e2_262);
_ = J.M(J.Get(g_257, N.scale, ref S[864]), N.setScalar, ref S[865], J.Get(k_256, N.s, ref S[866]));
_ = J.Set(J.Get(g_257, N.userData, ref S[868]), N.global, ref S[869], true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[870]), N.scene, ref S[871]), N.add, ref S[872], g_257);
return g_257;
}
public static Val Wonders_29_leap(Val self, Val stirred_263, Val near_264, Val p51_2) { Val delay_265 = J.Def(p51_2) ? p51_2 : (Val)(0d);
Val c_266 = J.M(self, N.lakeC, ref S[873]);
Val pl_267 = J.Get(J.Get(J.Get(self, N.G, ref S[874]), N.player, ref S[875]), N.pos, ref S[876]);
double R_268 = ((J.Gn(M_world.LAKE_86, N.r, ref S[877]) * M_world.SC_28) * 0.85d);
Val x_269 = default(Val);
Val z_270 = default(Val);
{ double k_275 = 0d;
for (; (k_275 < 12d); k_275++) { { Val base_276 = (J.T(out Val t59, near_264) ? t59 : pl_267);
double a_277 = (Lib.Random() * 6.283d);
double d_278 = (Lib.Random() * 9d);
_ = (x_269 = (Val)((J.Xn(base_276, ref S[878]) + (Lib.Cos(a_277) * d_278))));
_ = (z_270 = (Val)((J.Zn(base_276, ref S[879]) + (Lib.Sin(a_277) * d_278))));
if ((Lib.Hypot((J.N(x_269) - J.Xn(c_266, ref S[882])), (J.N(z_270) - J.Zn(c_266, ref S[883]))) < R_268)) { break;
}
double t_279 = Lib.Random();
_ = (x_269 = (Val)((J.Xn(c_266, ref S[884]) + (((J.Xn(pl_267, ref S[885]) - J.Xn(c_266, ref S[886])) * 0.6d) * t_279))));
_ = (z_270 = (Val)((J.Zn(c_266, ref S[887]) + (((J.Zn(pl_267, ref S[888]) - J.Zn(c_266, ref S[889])) * 0.6d) * t_279))));
} } }
Val kind_271 = J.M(self, N.pick, ref S[890], stirred_263);
double a_272 = (Lib.Random() * 6.283d);
Val o_273 = J.M(self, N.fishMesh, ref S[891], kind_271);
Val y_274 = J.M(self, N.lakeY, ref S[892]);
_ = J.M(J.Get(self, N.leaps, ref S[893]), N.push, ref S[894], J.O(L24, kind_271, o_273, stirred_263, (-J.N(delay_265)), (1.15d + (Lib.Random() * 0.3d)), (2.6d + (Lib.Random() * 1.6d)), (Val)new Three.Vector3(x_269, y_274, z_270), (Val)new Three.Vector3(J.Add(x_269, (Val)((Lib.Cos(a_272) * 4.5d))), y_274, J.Add(z_270, (Val)((Lib.Sin(a_272) * 4.5d)))), (Val)new Three.Vector3(x_269, (J.N(y_274) - 1d), z_270), false));
return default(Val);
}
public static Val Wonders_29_catchLeap(Val self, Val l_280) { _ = J.Set(l_280, N.caught, ref S[895], true);
_ = J.Set(l_280, N.ct, ref S[896], 0d);
_ = J.Set(l_280, N.cfrom, ref S[899], J.M(J.Get(l_280, N.at, ref S[897]), N.clone, ref S[898]));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(J.Get(l_280, N.at, ref S[900]), J.O(L21, 16d, 13628671d, 4d, 0.4d, 0.35d));
return default(Val);
}
public static Val Wonders_29_landFish(Val self, Val fish_281) { Val W_283 = default(Val);
Val G_282 = J.Get(self, N.G, ref S[901]);
W_283 = J.Get(J.Get(G_282, N.state, ref S[902]), N.wonders, ref S[903]);
bool fresh_284 = !J.T(J.GetK(J.Get(W_283, N.fish, ref S[904]), J.Get(fish_281, N.name, ref S[905])));
_ = J.SetK(J.Get(W_283, N.fish, ref S[910]), J.Get(fish_281, N.name, ref S[907]), J.Add((J.T(out Val t61, J.GetK(J.Get(W_283, N.fish, ref S[908]), J.Get(fish_281, N.name, ref S[909]))) ? t61 : (Val)(0d)), (Val)(1d)));
double kinds_285 = J.KeyN(J.Get(W_283, N.fish, ref S[911]));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = M_input.rumble_8(0.4d, 0.3d, 150d);
if (((kinds_285 == J.Len(FISH_28)) && fresh_284)) { _ = J.M(J.Get(G_282, N.quests, ref S[912]), N.solve, ref S[913], "mist-fish", false);
}
_ = J.Set(W_283, N.dry, ref S[915], (fresh_284 ? (Val)(0d) : J.Add((J.T(out Val t62, J.Get(W_283, N.dry, ref S[914])) ? t62 : (Val)(0d)), (Val)(1d))));
if ((!fresh_284 && ((J.N(J.Get(W_283, N.dry, ref S[916])) % 10d) == 0d))) { Val m_286 = J.M(FISH_28, N.find, ref S[917], J.F1((_54, x_287) => (Val)(!J.T(J.GetK(J.Get(W_283, N.fish, ref S[918]), J.Get(x_287, N.name, ref S[919]))))));
if (J.T(m_286)) { _ = J.M(J.Get(G_282, N.ui, ref S[920]), N.hint, ref S[921], string.Concat("Still out there: <i>", J.S(J.Get(m_286, N.clue, ref S[922])), "</i>"), 7d);
_ = J.M(G_282, N.addMotes, ref S[923], 2d);
_ = J.M(G_282, N.save, ref S[924]);
return default(Val);
}
}
if (fresh_284) { _ = J.M(J.Get(G_282, N.ui, ref S[925]), N.banner, ref S[926], string.Concat("a new fish &nbsp;", J.S(kinds_285), " / ", J.S(J.Len(FISH_28))), J.Get(fish_281, N.name, ref S[927]), J.Get(fish_281, N.desc, ref S[928]));
_ = J.M(G_282, N.addMotes, ref S[929], 8d);
} else { _ = J.M(J.Get(G_282, N.ui, ref S[930]), N.hint, ref S[931], string.Concat(new string[] { J.S(J.Get(fish_281, N.name, ref S[932])), " &nbsp;&middot;&nbsp; ", J.S(kinds_285), " / ", J.S(J.Len(FISH_28)), " kinds" }), 3d);
_ = J.M(G_282, N.addMotes, ref S[933], 2d);
}
_ = J.M(G_282, N.save, ref S[934]);
return default(Val);
}
public static Val Wonders_29_updateFish(Val self, Val dt_288) { Val G_289 = J.Get(self, N.G, ref S[935]);
Val pl_290 = J.Get(J.Get(G_289, N.player, ref S[936]), N.pos, ref S[937]);
Val y_291 = J.M(self, N.lakeY, ref S[938]);
_ = J.Set(self, N.scare, ref S[940], Lib.Max(0d, (J.N((J.T(out Val t63, J.Get(self, N.scare, ref S[939])) ? t63 : (Val)(0d))) - J.N(dt_288))));
Val nearLake_292 = (J.T(out Val t64, (J.T(out Val t65, (Val)(J.Eq(J.Get(G_289, N.level, ref S[941]), (Val)("mist")))) ? J.M(self, N.lakeFull, ref S[942]) : t65)) ? (Val)((Lib.Hypot((J.Xn(pl_290, ref S[950]) - J.Xn(J.M(self, N.lakeC, ref S[951]), ref S[952])), (J.Zn(pl_290, ref S[953]) - J.Zn(J.M(self, N.lakeC, ref S[954]), ref S[955]))) < ((J.Gn(M_world.LAKE_86, N.r, ref S[956]) * M_world.SC_28) + 22d))) : t64);
if ((((J.T(nearLake_292) && (J.N(J.Get(self, N.scare, ref S[958])) <= 0d)) && (J.Set(self, N.leapT, ref S[962], ((J.NN(out Val t67, J.Get(self, N.leapT, ref S[961])) ? J.N(t67) : 2d) - J.N(dt_288))) <= 0d)) && (J.Len(J.Get(self, N.leaps, ref S[964])) < 3d))) { _ = J.Set(self, N.leapT, ref S[965], (1.5d + (Lib.Random() * 2d)));
_ = J.M(self, N.leap, ref S[966], false);
}
{ Arr t68 = J.It(J.Get(self, N.leaps, ref S[967])); for (int it68 = 0; it68 < t68.n; it68++) { Val l_293 = t68.a[it68];
{ _ = J.Set(l_293, N.t, ref S[969], J.Add(J.Get(l_293, N.t, ref S[968]), dt_288));
if ((J.N(J.Get(l_293, N.t, ref S[971])) < 0d)) { _ = J.Set(J.Get(l_293, N.o, ref S[973]), N.visible, ref S[974], false);
continue;
}
_ = J.Set(J.Get(l_293, N.o, ref S[976]), N.visible, ref S[977], true);
if (J.T(J.Get(l_293, N.caught, ref S[978]))) { _ = J.Set(l_293, N.ct, ref S[980], J.Add(J.Get(l_293, N.ct, ref S[979]), dt_288));
double u_295 = Lib.Min(1d, (J.N(J.Get(l_293, N.ct, ref S[981])) / 0.7d));
_ = J.M(J.Get(l_293, N.at, ref S[982]), N.lerpVectors, ref S[983], J.Get(l_293, N.cfrom, ref S[984]), pl_290, u_295);
_ = J.Set(J.Tmp(out Val t71, J.Get(l_293, N.at, ref S[985])), N.y, ref S[990], (J.Yn(t71, ref S[986]) + ((Lib.Sin((u_295 * Math.PI)) * 4d) + (((J.Yn(pl_290, ref S[987]) + 0.8d) - J.Yn(J.Get(l_293, N.cfrom, ref S[988]), ref S[989])) * 0d))));
_ = J.M(J.Get(J.Get(l_293, N.o, ref S[991]), N.position, ref S[992]), N.copy, ref S[993], J.Get(l_293, N.at, ref S[994]));
_ = J.Set(J.Tmp(out Val t72, J.Get(J.Get(l_293, N.o, ref S[995]), N.rotation, ref S[996])), N.x, ref S[998], (J.Xn(t72, ref S[997]) + (J.N(dt_288) * 16d)));
if ((u_295 >= 1d)) { _ = J.Set(l_293, N.done, ref S[999], true);
_ = J.M(self, N.landFish, ref S[1000], J.Get(l_293, N.kind, ref S[1001]));
_ = M_fx.burst_22(J.Get(l_293, N.at, ref S[1002]), J.O(L3, 24d, 10475775d, 4d, 0.6d, 0.35d, 2d));
}
continue;
}
double u_294 = (J.N(J.Get(l_293, N.t, ref S[1003])) / J.Gn(l_293, N.dur, ref S[1004]));
if (((u_294 == 0d) || ((u_294 > 0d) && !J.T(J.Get(l_293, N.splashed, ref S[1005]))))) { _ = J.Set(l_293, N.splashed, ref S[1006], true);
_ = M_audio.sfx_20((Val)("splash"), 0.6d);
_ = M_fx.burst_22(J.Get(l_293, N.from, ref S[1007]), J.O(L3, 12d, 13626111d, 3d, 0.5d, 0.3d, 2d));
}
if ((u_294 >= 1d)) { _ = J.Set(l_293, N.done, ref S[1008], true);
_ = M_fx.burst_22(J.Get(l_293, N.to, ref S[1009]), J.O(L3, 10d, 13626111d, 2.5d, 0.4d, 0.3d, 1.5d));
continue;
}
_ = J.M(J.Get(l_293, N.at, ref S[1010]), N.lerpVectors, ref S[1011], J.Get(l_293, N.from, ref S[1012]), J.Get(l_293, N.to, ref S[1013]), u_294);
_ = J.Set(J.Get(l_293, N.at, ref S[1016]), N.y, ref S[1017], (J.N(J.Add(y_291, (Val)((Lib.Sin((u_294 * Math.PI)) * J.N(J.Get(l_293, N.h, ref S[1015])))))) - 0.2d));
_ = J.M(J.Get(J.Get(l_293, N.o, ref S[1018]), N.position, ref S[1019]), N.copy, ref S[1020], J.Get(l_293, N.at, ref S[1021]));
_ = J.M(J.Get(l_293, N.o, ref S[1022]), N.lookAt, ref S[1023], J.X(J.Get(l_293, N.to, ref S[1024]), ref S[1025]), J.Add(y_291, (Val)((Lib.Cos((u_294 * Math.PI)) * J.N(J.Get(l_293, N.h, ref S[1026]))))), J.Z(J.Get(l_293, N.to, ref S[1027]), ref S[1028]));
_ = J.M(J.Get(l_293, N.o, ref S[1029]), N.rotateY, ref S[1030], Math.PI);
_ = J.Set(J.Get(J.Get(l_293, N.o, ref S[1034]), N.rotation, ref S[1035]), N.z, ref S[1036], (Lib.Sin((J.N(J.Get(l_293, N.t, ref S[1033])) * 20d)) * 0.3d));
} } }
{ Arr t75 = J.It(J.Get(self, N.leaps, ref S[1037])); for (int it75 = 0; it75 < t75.n; it75++) { Val l_296 = t75.a[it75];
{ if (J.T(J.Get(l_296, N.done, ref S[1038]))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[1039]), N.scene, ref S[1040]), N.remove, ref S[1041], J.Get(l_296, N.o, ref S[1042]));
_ = J.M(J.Get(l_296, N.o, ref S[1043]), N.traverse, ref S[1044], J.F1((_56, m_297) => (J.NN(out Val t76, J.Get(m_297, N.geometry, ref S[1045])) ? J.M(t76, N.dispose, ref S[1046]) : default(Val))));
}
} } }
_ = J.Set(self, N.leaps, ref S[1050], J.M(J.Get(self, N.leaps, ref S[1047]), N.filter, ref S[1048], J.F1((_57, l_298) => (Val)(!J.T(J.Get(l_298, N.done, ref S[1049]))))));
return default(Val);
}
public static Val Wonders_29_interact(Val self, Val pl_299) { Val G_300 = default(Val);
Val h_301 = default(Val);
G_300 = J.Get(self, N.G, ref S[1051]);
if ((near_25(pl_299, J.Get(self, N.tip, ref S[1052]), (Val)(3d)) && (Math.Abs((J.Yn(pl_299, ref S[1056]) - J.Yn(J.Get(self, N.tip, ref S[1057]), ref S[1058]))) < 1.5d))) { double kinds_302 = default(double);
if (!J.T(J.M(self, N.lakeFull, ref S[1059]))) { return J.O(L25, "<span class=\"btn x\">X</span> Look at the lake", J.F0((_59) => J.M(J.Get(G_300, N.ui, ref S[1060]), N.hint, ref S[1061], "There's nothing here but dry mud and a very old boot.", 5d)));
}
kinds_302 = J.KeyN(J.Get(J.Get(J.Get(G_300, N.state, ref S[1062]), N.wonders, ref S[1063]), N.fish, ref S[1064]));
return J.O(L25, string.Concat(new string[] { "<span class=\"btn x\">X</span> Read the fisher's board &nbsp;(", J.S(kinds_302), " / ", J.S(J.Len(FISH_28)), " kinds)" }), J.F0((_60) => J.M(J.Get(G_300, N.ui, ref S[1065]), N.hint, ref S[1066], ("Chalked on the board: <i>They jump when the water is stirred. Blow one out of the air and it is yours.</i>" + J.S(J.C(J.F0((_61) => { Val m_303 = J.M(FISH_28, N.find, ref S[1067], J.F1((_62, x_304) => (Val)(!J.T(J.GetK(J.Get(J.Get(J.Get(G_300, N.state, ref S[1068]), N.wonders, ref S[1069]), N.fish, ref S[1070]), J.Get(x_304, N.name, ref S[1071]))))));
return (Val)((((kinds_302 > 1d) && J.T(m_303)) ? string.Concat("<br>Below, in newer chalk: <i>", J.S(J.Get(m_303, N.clue, ref S[1072])), "</i>") : ""));
})))), 9d)));
}
h_301 = J.Get(self, N.harp, ref S[1073]);
if ((((near_25(pl_299, J.Get(h_301, N.pos, ref S[1074]), (Val)(1.8d)) && !J.Eq(J.Get(h_301, N.state, ref S[1075]), (Val)("demo"))) && !J.Eq(J.Get(h_301, N.state, ref S[1076]), (Val)("wait"))) && !J.Eq(J.Get(h_301, N.state, ref S[1077]), (Val)("listen")))) { return J.O(L25, (J.Eq(J.Get(h_301, N.state, ref S[1078]), (Val)("done")) ? "<span class=\"btn x\">X</span> Hear the song stone" : "<span class=\"btn x\">X</span> Listen to the song stone"), J.F0((_63) => { if (J.Eq(J.Get(h_301, N.state, ref S[1079]), (Val)("done"))) { _ = J.Set(h_301, N.round, ref S[1080], 2d);
_ = J.M(self, N.playSong, ref S[1081]);
_ = J.Set(h_301, N.free, ref S[1082], true);
} else { _ = J.M(self, N.playSong, ref S[1083]);
}
_ = J.M(G_300, N.hintOnce, ref S[1084], "harp", "Remember the tune, then gust the chimes in the same order. Face a chime to ring it.", 8d);
return default(Val);
}));
}
if (near_25(pl_299, J.Get(self, N.door, ref S[1085]), (Val)(2.6d))) { double n_305 = default(double);
n_305 = J.Len(J.M(J.Get(self, N.stones, ref S[1086]), N.filter, ref S[1087], J.F1((_64, t_306) => J.Get(t_306, N.lit, ref S[1088]))));
return ((n_305 < 5d) ? J.O(L25, "<span class=\"btn x\">X</span> Look through the telescope", J.F0((_65) => J.M(J.Get(G_300, N.ui, ref S[1089]), N.hint, ref S[1090], string.Concat("Only darkness. The star stones are cold &nbsp; ", J.S(n_305), " / 5"), 5d))) : J.O(L25, "<span class=\"btn x\">X</span> Look through the telescope", J.F0((_66) => J.M(self, N.telescope, ref S[1091]))));
}
return Val.Null;
}
public static Val Wonders_29_update(Val self, Val dt_307) { Val G_308 = J.Get(self, N.G, ref S[1092]);
Val pl_309 = J.Get(G_308, N.player, ref S[1093]);
{ Arr t77 = J.It(J.Get(self, N.lanterns, ref S[1094])); for (int it77 = 0; it77 < t77.n; it77++) { Val l_311 = t77.a[it77];
{ _ = J.M(l_311, N.update, ref S[1095], dt_307, G_308);
} } }
if ((Lib.Random() < (J.N(dt_307) * 3d))) { _ = M_fx.spawn_19(J.M(v3_22, N.set, ref S[1096], (J.Xn(J.Get(self, N.leafAt, ref S[1097]), ref S[1098]) + ((Lib.Random() - 0.5d) * 12d)), J.Y(J.Get(self, N.leafAt, ref S[1099]), ref S[1100]), (J.Zn(J.Get(self, N.leafAt, ref S[1101]), ref S[1102]) + ((Lib.Random() - 0.5d) * 12d))), J.O(L5, 0.6d, (-1.2d), 0.2d), J.O(L26, ((Lib.Random() < 0.5d) ? 14708780d : 15773760d), 4d, 0.4d, 0.1d));
}
_ = J.M(self, N.updateFish, ref S[1103], dt_307);
Val h_310 = J.Get(self, N.harp, ref S[1104]);
{ Arr t78 = J.It(J.Get(self, N.chimes, ref S[1105])); for (int it78 = 0; it78 < t78.n; it78++) { Val c_312 = t78.a[it78];
{ _ = J.Set(c_312, N.ring, ref S[1107], Lib.Max(0d, (J.N(J.Get(c_312, N.ring, ref S[1106])) - (J.N(dt_307) * 1.2d))));
_ = J.Set(c_312, N.swing, ref S[1109], (J.N(J.Get(c_312, N.swing, ref S[1108])) * Lib.Max(0d, (1d - (J.N(dt_307) * 2d)))));
_ = J.Set(J.Get(J.Get(c_312, N.tube, ref S[1114]), N.rotation, ref S[1115]), N.x, ref S[1116], ((Lib.Sin((J.N(J.Get(G_308, N.time, ref S[1112])) * 9d)) * 0.25d) * J.N(J.Get(c_312, N.swing, ref S[1113]))));
_ = J.M(J.Get(J.Get(c_312, N.glow, ref S[1117]), N.scale, ref S[1118]), N.setScalar, ref S[1119], ((J.N(J.Get(c_312, N.ring, ref S[1121])) > 0d) ? ((3.5d * J.N(J.Get(c_312, N.ring, ref S[1122]))) + 0.01d) : 0.01d));
} } }
_ = J.M(J.Get(J.Get(self, N.stoneGlow, ref S[1123]), N.scale, ref S[1124]), N.setScalar, ref S[1125], ((J.Eq(J.Get(h_310, N.state, ref S[1126]), (Val)("demo")) || J.Eq(J.Get(h_310, N.state, ref S[1127]), (Val)("listen"))) ? (2.6d + (Lib.Sin((J.N(J.Get(G_308, N.time, ref S[1128])) * 4d)) * 0.4d)) : (J.Eq(J.Get(h_310, N.state, ref S[1129]), (Val)("done")) ? 1.6d : 0.01d)));
if ((J.Eq(J.Get(h_310, N.state, ref S[1130]), (Val)("demo")) && (J.Set(h_310, N.t, ref S[1134], (J.N(J.Get(h_310, N.t, ref S[1133])) - J.N(dt_307))) <= 0d))) { if ((J.N(J.Get(h_310, N.at, ref S[1137])) < J.Len(J.Get(h_310, N.song, ref S[1138])))) { _ = J.M(self, N.strike, ref S[1139], J.GetK(J.Get(self, N.chimes, ref S[1140]), J.At(J.Get(h_310, N.song, ref S[1141]), (J.N(J.Set(h_310, N.at, ref S[1143], J.N(J.Get(h_310, N.at, ref S[1142])) + 1d)) - 1d))), false);
_ = J.Set(h_310, N.t, ref S[1144], 0.75d);
} else if (J.T(J.Get(h_310, N.free, ref S[1145]))) { _ = J.Set(h_310, N.state, ref S[1146], "done");
_ = J.Set(h_310, N.free, ref S[1147], false);
} else { _ = J.Set(h_310, N.state, ref S[1148], "listen");
_ = J.Set(h_310, N.at, ref S[1149], 0d);
_ = J.M(J.Get(G_308, N.ui, ref S[1150]), N.hint, ref S[1151], string.Concat("Your turn &nbsp;&middot;&nbsp; ", J.S(J.Len(J.Get(h_310, N.song, ref S[1152]))), " notes"), 4d);
}

}
if ((J.Eq(J.Get(h_310, N.state, ref S[1153]), (Val)("wait")) && (J.Set(h_310, N.t, ref S[1157], (J.N(J.Get(h_310, N.t, ref S[1156])) - J.N(dt_307))) <= 0d))) { _ = J.M(self, N.playSong, ref S[1158]);
}
if ((J.Eq(J.Get(h_310, N.state, ref S[1159]), (Val)("listen")) && !near_25(J.Get(pl_309, N.pos, ref S[1160]), J.Get(h_310, N.pos, ref S[1161]), (Val)(16d)))) { _ = J.Set(h_310, N.state, ref S[1162], "idle");
}
{ Arr t80 = J.It(J.Get(self, N.stones, ref S[1163])); for (int it80 = 0; it80 < t80.n; it80++) { Val t_313 = t80.a[it80];
{ double k_314 = (J.T(J.Get(t_313, N.lit, ref S[1164])) ? (1d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_308, N.time, ref S[1165])) * 5d)), J.Get(t_313, N.i, ref S[1166])))) * 0.08d)) : 0d);
_ = J.M(J.Get(J.Get(t_313, N.flame, ref S[1167]), N.scale, ref S[1168]), N.set, ref S[1169], ((1.8d * k_314) + 0.01d), ((2.4d * k_314) + 0.01d), 1d);
_ = J.Set(J.Tmp(out Val t81, J.Get(J.Get(t_313, N.rune, ref S[1170]), N.rotation, ref S[1171])), N.y, ref S[1174], (J.Yn(t81, ref S[1172]) + (J.N(dt_307) * (J.T(J.Get(t_313, N.lit, ref S[1173])) ? 1.5d : 0.4d))));
} } }
if (((J.Gn(self, N.fadeIn, ref S[1176]) > 0d) && (J.Set(self, N.fadeIn, ref S[1180], (J.Gn(self, N.fadeIn, ref S[1179]) - J.N(dt_307))) <= 0d))) { _ = J.Set(G_308, N.camView, ref S[1182], J.Get(self, N.pendingView, ref S[1181]));
_ = J.M(J.Get(G_308, N.ui, ref S[1183]), N.fadeTo, ref S[1184], 0d, 0.8d);
}
if (((J.N(J.Get(self, N.view, ref S[1186])) > 0d) && (J.Set(self, N.view, ref S[1190], (J.N(J.Get(self, N.view, ref S[1189])) - J.N(dt_307))) <= 0d))) { _ = J.Set(J.Get(G_308, N.player, ref S[1192]), N.frozen, ref S[1193], false);
_ = J.Set(G_308, N.camView, ref S[1194], Val.Null);
}
_ = J.Set(J.Get(self, N.planet, ref S[1207]), N.visible, ref S[1208], ((((!!J.T(J.Get(J.Get(J.Get(G_308, N.state, ref S[1196]), N.wonders, ref S[1197]), N.cinder, ref S[1198])) || (J.N(J.Get(self, N.view, ref S[1200])) > 0d)) || (J.Gn(self, N.fadeIn, ref S[1202]) > 0d)) && !J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[1203], J.Get(G_308, N.level, ref S[1204])))) && !J.T(J.M(J.A("rime", "clock", "clockisle", "tide"), N.includes, ref S[1205], J.Get(G_308, N.level, ref S[1206])))));
if (J.T(J.Get(J.Get(self, N.planet, ref S[1209]), N.visible, ref S[1210]))) { _ = J.M(J.M(J.Get(J.Get(self, N.planet, ref S[1211]), N.position, ref S[1212]), N.copy, ref S[1213], J.Get(J.Get(G_308, N.camera, ref S[1214]), N.position, ref S[1215])), N.addScaledVector, ref S[1216], J.Get(self, N.scopeDir, ref S[1217]), 800d);
_ = J.Set(J.Tmp(out Val t85, J.Get(J.Get(self, N.ball, ref S[1218]), N.rotation, ref S[1219])), N.y, ref S[1221], (J.Yn(t85, ref S[1220]) + (J.N(dt_307) * 0.02d)));
}
return default(Val);
}
public static Val lit_23(double c_30, Val p68_1) { Val o_31 = J.Def(p68_1) ? p68_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_30).Put(N.flatShading, true).Spread(o_31))); }
public static Val mesh_24(Val geo_32, Val mat_33, Val parent_34, Val p69_3, Val p69_4, Val p69_5) { Val x_35 = J.Def(p69_3) ? p69_3 : (Val)(0d);
Val y_36 = J.Def(p69_4) ? p69_4 : (Val)(0d);
Val z_37 = J.Def(p69_5) ? p69_5 : (Val)(0d);
Val m_38 = (Val)new Three.Mesh(geo_32, mat_33);
_ = J.M(J.Get(m_38, N.position, ref S[1222]), N.set, ref S[1223], x_35, y_36, z_37);
_ = J.Set(m_38, N.castShadow, ref S[1224], true);
_ = J.Set(m_38, N.receiveShadow, ref S[1225], true);
_ = J.M(parent_34, N.add, ref S[1226], m_38);
return m_38;
}
public static bool near_25(Val a_39, Val b_40, Val r_41) => (Lib.Hypot((J.Xn(a_39, ref S[1231]) - J.Xn(b_40, ref S[1232])), (J.Zn(a_39, ref S[1233]) - J.Zn(b_40, ref S[1234]))) < J.N(r_41));
}
}
