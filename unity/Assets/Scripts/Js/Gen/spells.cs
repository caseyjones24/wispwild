// Written by unity/tools/translate from src/spells.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_spells {
static readonly Site[] S = new Site[1659];
static readonly Lit L0 = new Lit(N.ember, N.gale, N.terra, N.tide, N.combo);
static readonly Lit L1 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.roughness, N.transparent, N.opacity, N.flatShading);
static readonly Lit L2 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L3 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L4 = new Lit(N.pos, N.vel, N.life, N.spr);
static readonly Lit L5 = new Lit(N.pos, N.vel, N.life, N.spr, N.side);
static readonly Lit L6 = new Lit(N.x, N.y, N.z);
static readonly Lit L7 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L9 = new Lit(N.pos, N.vel, N.life, N.spr, N.r, N.bounce);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.@base, N.top, N.target, N.vy, N.solid, N.bottom, N.life, N.mesh, N.rising);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat, N.up);
static readonly Lit L12 = new Lit(N.pos, N.life, N.t, N.tick, N.drift);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.vx, N.vz, N.vy, N.solid, N.life, N.mesh);
static readonly Lit L14 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.flatShading, N.roughness);
static readonly Lit L15 = new Lit(N.pos, N.dir, N.speed, N.vy, N.life, N.mesh, N.hit);
static readonly Lit L16 = new Lit(N.pos, N.t);
static readonly Lit L17 = new Lit(N.t, N.y, N.lx, N.lz);
static readonly Lit L18 = new Lit(N.color);
static readonly Lit L19 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L20 = new Lit(N.color, N.flatShading);
static readonly Lit L21 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.h);
static readonly Lit L22 = new Lit(N.grp, N.leaves, N.gy, N.t, N.life);
static readonly Lit L23 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L24 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up, N.gravity);
static readonly Lit L25 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.ice, N.life, N.mesh);
static readonly Lit L26 = new Lit(N.color, N.life, N.size);
static readonly Lit L27 = new Lit(N.color, N.vertexColors);
public static Val v3_13;
public static Val v3b_14;
public static Val COOLDOWN_15;
public static Val comboKeys_16;
public static Val rockM_18;
public static Val turfM_19;
public static Val colGeos_22;
public static Val turfGeo_24;
public static readonly Cls Spells_25 = new Cls("Spells");
static Arr kept271;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_13 = default(Val); v3b_14 = default(Val); COOLDOWN_15 = default(Val); comboKeys_16 = default(Val); rockM_18 = default(Val); turfM_19 = default(Val); colGeos_22 = default(Val); turfGeo_24 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_13 = (Val)new Three.Vector3();
v3b_14 = (Val)new Three.Vector3();
COOLDOWN_15 = J.O(L0, 0.32d, 0.75d, 1.1d, 0.55d, 3.2d);
comboKeys_16 = (Val)J.O0();
rockM_18 = default(Val);
turfM_19 = default(Val);
colGeos_22 = (Val)J.O0();
turfGeo_24 = J.C(J.F0((_1) => { Val g_45 = (Val)new Three.CylinderGeometry(1d, 1d, 1d, 48d, 3d);
Val p_46 = J.Get(J.Get(g_45, N.attributes, ref S[0]), N.position, ref S[1]);
Val c_47 = J.A();
{ double i_48 = 0d;
for (; (i_48 < J.N(J.Get(p_46, N.count, ref S[3]))); i_48++) { { double x_49 = J.N(J.M(p_46, N.getX, ref S[4], i_48));
double z_50 = J.N(J.M(p_46, N.getZ, ref S[5], i_48));
double q_51 = Lib.Hypot(x_49, z_50);
double a_52 = Lib.Atan2(z_50, x_49);
double low_53 = (0.5d - J.N(J.M(p_46, N.getY, ref S[6], i_48)));
double drip_54 = (0.1d + ((0.13d * (0.5d + (0.5d * Lib.Sin(((a_52 * 6d) + 1d))))) * (0.6d + (0.4d * Lib.Sin((a_52 * 11d))))));
double R_55 = ((q_51 < 0.01d) ? 0d : ((low_53 < 0.1d) ? 0.93d : ((low_53 < 0.5d) ? 1.02d : 1.01d)));
_ = J.M(p_46, N.setXYZ, ref S[7], i_48, (J.T(q_51) ? ((x_49 / q_51) * R_55) : 0d), ((q_51 < 0.01d) ? ((low_53 > 0.5d) ? (-0.05d) : 0.05d) : ((low_53 < 0.1d) ? 0.045d : ((-drip_54) * low_53))), (J.T(q_51) ? ((z_50 / q_51) * R_55) : 0d));
double m_56 = (1d - (low_53 * 0.45d));
_ = J.M(c_47, N.push, ref S[8], (0.24d * m_56), (0.52d * m_56), (0.1d * m_56));
} } }
_ = J.M(g_45, N.setAttribute, ref S[9], "color", (Val)new Three.Float32BufferAttribute(c_47, 3d));
_ = J.M(g_45, N.computeVertexNormals, ref S[10]);
return g_45;
}));
Spells_25.Setup(default(Val));
Spells_25.ctor = (Fn)J.F1(Spells_25_ctor).o;
Spells_25.Method(N.aim, J.F3(Spells_25_aim));
Spells_25.Method(N.faceTo, J.F1(Spells_25_faceTo));
Spells_25.Method(N.hushed, J.F0(Spells_25_hushed));
Spells_25.Method(N.cast, J.F1(Spells_25_cast));
Spells_25.Method(N.waterAt, J.F2(Spells_25_waterAt));
Spells_25.Method(N.stone, J.F3(Spells_25_stone));
Spells_25.Method(N.raisePillar, J.FN(Spells_25_raisePillar));
Spells_25.Method(N.combo, J.F2(Spells_25_combo));
Spells_25.Method(N.endBloom, J.F0(Spells_25_endBloom));
Spells_25.Method(N.fireAt, J.F4(Spells_25_fireAt));
Spells_25.Method(N.sideHit, J.F1(Spells_25_sideHit));
Spells_25.Method(N.update, J.F1(Spells_25_update));
return default(Val);
}
public static Val Spells_25_ctor(Val self, Val G_57) { _ = J.Set(self, N.G, ref S[11], G_57);
_ = J.Set(self, N.bolts, ref S[12], J.A());
_ = J.Set(self, N.pillars, ref S[13], J.A());
_ = J.Set(self, N.whirls, ref S[14], J.A());
_ = J.Set(self, N.stones, ref S[15], J.A());
_ = J.Set(self, N.meteors, ref S[16], J.A());
_ = J.Set(self, N.splashes, ref S[17], J.A());
_ = J.Set(self, N.ices, ref S[18], J.A());
_ = J.Set(self, N.geysers, ref S[19], J.A());
_ = J.Set(self, N.bloom, ref S[20], Val.Null);
_ = J.Set(self, N.frost, ref S[21], Val.Null);
_ = J.Set(self, N.cd, ref S[22], J.O(L0, 0d, 0d, 0d, 0d, 0d));
_ = J.Set(self, N.iceGeo, ref S[23], (Val)new Three.CylinderGeometry(1.95d, 1.6d, 0.36d, 8d));
_ = J.M(J.Get(self, N.iceGeo, ref S[24]), N.translate, ref S[25], 0d, (-0.18d), 0d);
_ = J.Set(self, N.iceMat, ref S[26], M_shaders.shiny_9(J.O(L1, 13955583d, 4159664d, 0.7d, 0.2d, true, 0.9d, true)));
return default(Val);
}
public static Val Spells_25_aim(Val self, Val range_58, Val wantFire_59, Val p3_2) { Val wantWater_60 = J.Def(p3_2) ? p3_2 : (Val)(false);
Val pl_62 = default(Val);
double fx_64 = default(double);
double fz_65 = default(double);
Val best_66 = default(Val);
double bestScore_67 = default(double);
Val G_61 = J.Get(self, N.G, ref S[27]);
pl_62 = J.Get(G_61, N.player, ref S[28]);
Val f_63 = J.M(pl_62, N.facing, ref S[29]);
fx_64 = J.Xn(f_63, ref S[30]);
fz_65 = J.Zn(f_63, ref S[31]);
best_66 = Val.Null;
bestScore_67 = 0.55d;
_ = (range_58 = (J.N(range_58) * ((J.T(out double t1, J.Gn(G_61, N.reachMul, ref S[32])) ? t1 : 1d) * (J.T((J.NN(out Val t2, J.Get(G_61, N.boat, ref S[33])) ? J.Get(t2, N.on, ref S[34]) : default(Val))) ? 1.7d : 1d))));
Val consider_68 = J.F2((_4, pos_69, p4_1) => { Val bonus_70 = J.Def(p4_1) ? p4_1 : (Val)(0d);
double dx_71 = (J.Xn(pos_69, ref S[35]) - J.Xn(J.Get(pl_62, N.pos, ref S[36]), ref S[37]));
double dz_72 = (J.Zn(pos_69, ref S[38]) - J.Zn(J.Get(pl_62, N.pos, ref S[39]), ref S[40]));
double d_73 = Lib.Hypot(dx_71, dz_72);
if (((d_73 > J.N(range_58)) || (d_73 < 0.01d))) { return default(Val);
}
double dot_74 = (((dx_71 * fx_64) + (dz_72 * fz_65)) / d_73);
double dy_75 = (J.Yn(pos_69, ref S[41]) - (J.Yn(J.Get(pl_62, N.pos, ref S[42]), ref S[43]) + 1d));
double steep_76 = Lib.Max(0d, (Lib.Atan2(Math.Abs(dy_75), d_73) - 0.45d));
if ((steep_76 > 0.75d)) { return default(Val);
}
double sc_77 = (((J.N(J.Add((Val)(dot_74), bonus_70)) - ((d_73 / J.N(range_58)) * 0.25d)) + (((d_73 < 7d) && (Math.Abs(dy_75) < 3d)) ? 0.35d : 0d)) - (steep_76 * 1.4d));
if ((sc_77 > bestScore_67)) { _ = (bestScore_67 = sc_77);
_ = (best_66 = pos_69);
}
return default(Val);
});
if (!J.T(J.Get(G_61, N.peace, ref S[44]))) { { Arr t3 = J.It(J.Get(G_61, N.gloomlings, ref S[45])); for (int it3 = 0; it3 < t3.n; it3++) { Val g_78 = t3.a[it3];
{ if ((!J.T(J.Get(g_78, N.dead, ref S[46])) && !(J.T(J.Get(g_78, N.boss, ref S[47])) && !J.Eq(J.Get(g_78, N.state, ref S[48]), (Val)("exposed"))))) { _ = J.C(consider_68, J.M(J.M(v3b_14, N.set, ref S[49], J.X(J.Get(g_78, N.pos, ref S[50]), ref S[51]), J.Add(J.Y(J.Get(g_78, N.pos, ref S[52]), ref S[53]), (J.T(out Val t4, J.Get(g_78, N.mid, ref S[54])) ? t4 : (Val)(0.8d))), J.Z(J.Get(g_78, N.pos, ref S[55]), ref S[56])), N.clone, ref S[57]), 0.1d);
}
} } }
}
if (J.T(wantFire_59)) { { Arr t5 = J.It(J.Get(G_61, N.fires, ref S[58])); for (int it5 = 0; it5 < t5.n; it5++) { Val b_79 = t5.a[it5];
{ if (!J.T(J.Get(b_79, N.lit, ref S[59]))) { _ = J.C(consider_68, J.Get(b_79, N.top, ref S[60]), 0.05d);
}
} } }
{ Arr t6 = J.It(J.Get(G_61, N.brambles, ref S[61])); for (int it6 = 0; it6 < t6.n; it6++) { Val b_80 = t6.a[it6];
{ if (J.Eq(J.Get(b_80, N.state, ref S[62]), (Val)(0d))) { _ = J.C(consider_68, J.M(J.M(J.Get(b_80, N.pos, ref S[63]), N.clone, ref S[64]), N.setY, ref S[65], (J.Yn(J.Get(b_80, N.pos, ref S[66]), ref S[67]) + 1.4d)));
}
} } }
}
if (J.T(wantWater_60)) { { Arr t7 = J.It(J.Get(G_61, N.wells, ref S[68])); for (int it7 = 0; it7 < t7.n; it7++) { Val sp_81 = t7.a[it7];
{ if (!J.T(J.Get(sp_81, N.lit, ref S[69]))) { _ = J.C(consider_68, J.Get(sp_81, N.top, ref S[70]), 0.4d);
}
} } }
{ Arr t8 = J.It(J.Get(G_61, N.seeds, ref S[71])); for (int it8 = 0; it8 < t8.n; it8++) { Val sd_82 = t8.a[it8];
{ if (!J.T(J.Get(sd_82, N.grown, ref S[72]))) { _ = J.C(consider_68, J.M(J.M(J.Get(sd_82, N.pos, ref S[73]), N.clone, ref S[74]), N.setY, ref S[75], (J.Yn(J.Get(sd_82, N.pos, ref S[76]), ref S[77]) + 0.6d)), 0.35d);
}
} } }
{ Arr t9 = J.It(J.Get(G_61, N.brambles, ref S[78])); for (int it9 = 0; it9 < t9.n; it9++) { Val b_83 = t9.a[it9];
{ if (J.Eq(J.Get(b_83, N.state, ref S[79]), (Val)(1d))) { _ = J.C(consider_68, J.M(J.M(J.Get(b_83, N.pos, ref S[80]), N.clone, ref S[81]), N.setY, ref S[82], (J.Yn(J.Get(b_83, N.pos, ref S[83]), ref S[84]) + 1.4d)));
}
} } }
}
_ = J.M(J.Get(G_61, N.quests, ref S[85]), N.targets, ref S[86], consider_68, wantFire_59, wantWater_60);
_ = J.M(J.Get(G_61, N.wonders, ref S[87]), N.targets, ref S[88], consider_68, wantFire_59, wantWater_60);
_ = J.M(J.Get(G_61, N.cinder, ref S[89]), N.targets, ref S[90], consider_68, wantFire_59, wantWater_60);
_ = J.M(J.Get(G_61, N.cisles, ref S[91]), N.targets, ref S[92], consider_68, wantFire_59, wantWater_60);
{ Arr t10 = J.It(J.Get(G_61, N.extras, ref S[93])); for (int it10 = 0; it10 < t10.n; it10++) { Val m_84 = t10.a[it10];
{ _ = J.M(m_84, N.targets, ref S[94], consider_68, wantFire_59, wantWater_60);
} } }
_ = J.M(J.Get(G_61, N.home, ref S[95]), N.targets, ref S[96], consider_68, wantFire_59, wantWater_60);
_ = J.Set(self, N.lastAim, ref S[98], (J.T(best_66) ? J.M(best_66, N.clone, ref S[97]) : Val.Null));
return best_66;
}
public static Val Spells_25_faceTo(Val self, Val t_85) { Val pl_86 = J.Get(J.Get(self, N.G, ref S[99]), N.player, ref S[100]);
if (J.T(t_85)) { _ = J.Set(pl_86, N.yaw, ref S[107], Lib.Atan2((J.Xn(t_85, ref S[101]) - J.Xn(J.Get(pl_86, N.pos, ref S[102]), ref S[103])), (J.Zn(t_85, ref S[104]) - J.Zn(J.Get(pl_86, N.pos, ref S[105]), ref S[106]))));
}
return default(Val);
}
public static Val Spells_25_hushed(Val self) { Val G_87 = J.Get(self, N.G, ref S[108]);
Val g_88 = (J.NN(out Val t11, J.Get(G_87, N.fight, ref S[109])) ? J.M(t11, N.muted, ref S[110], J.Get(J.Get(G_87, N.player, ref S[111]), N.pos, ref S[112])) : default(Val));
if (!J.T(g_88)) { return (Val)(false);
}
Val p_89 = J.Get(J.Get(G_87, N.player, ref S[113]), N.pos, ref S[114]);
_ = J.Set(g_88, N.heard, ref S[115], 0.5d);
_ = M_audio.sfx_20((Val)("slip"), 0.4d);
_ = M_fx.burst_22(J.M(v3_13, N.set, ref S[116], J.X(p_89, ref S[117]), (J.Yn(p_89, ref S[118]) + 1.6d), J.Z(p_89, ref S[119])), J.O(L2, 10d, 11117760d, 2d, 0.5d, 0.35d));
_ = J.M(G_87, N.hintOnce, ref S[120], "hushling", "Shh. That pale one is keeping your wisps quiet. Your staff still works just fine.", 8d);
return (Val)(true);
}
public static Val Spells_25_cast(Val self, Val kind_90) { Val G_91 = default(Val);
Val pl_92 = default(Val);
if ((J.N(J.GetK(J.Get(self, N.cd, ref S[122]), kind_90)) > 0d)) { return (Val)(false);
}
G_91 = J.Get(self, N.G, ref S[123]);
pl_92 = J.Get(G_91, N.player, ref S[124]);
if ((!J.T(J.Get(self, N.echoing, ref S[125])) && J.T(J.M(self, N.hushed, ref S[126])))) { _ = J.SetK(J.Get(self, N.cd, ref S[128]), kind_90, 0.35d);
return (Val)(false);
}
_ = J.SetK(J.Get(self, N.cd, ref S[136]), kind_90, ((J.N(J.GetK(COOLDOWN_15, kind_90)) * ((J.Eq(kind_90, (Val)("gale")) && J.T((J.NN(out Val t14, J.Get(G_91, N.charms, ref S[130])) ? J.M(t14, N.on, ref S[131], "brass") : default(Val)))) ? 0.5d : 1d)) * (((J.T((J.NN(out Val t15, J.Get(G_91, N.charms, ref S[132])) ? J.M(t15, N.on, ref S[133], "prismc") : default(Val))) && J.T(J.Get(self, N.kind, ref S[134]))) && !J.Eq(J.Get(self, N.kind, ref S[135]), kind_90)) ? 0.7d : 1d)));
if (!J.T(J.Get(self, N.echoing, ref S[137]))) { _ = J.M(J.GetK(J.Get(G_91, N.wisps, ref S[138]), kind_90), N.fly, ref S[139]);
}
_ = J.Set(self, N.kind, ref S[140], kind_90);
if ((((J.T((J.NN(out Val t16, J.Get(G_91, N.dawn, ref S[141])) ? J.M(t16, N.cast, ref S[142], kind_90) : default(Val))) || J.T((J.NN(out Val t17, J.Get(G_91, N.balloon, ref S[143])) ? J.M(t17, N.cast, ref S[144], kind_90) : default(Val)))) || J.T((J.NN(out Val t18, J.Get(G_91, N.boat, ref S[145])) ? J.M(t18, N.cast, ref S[146], kind_90) : default(Val)))) || J.T((J.NN(out Val t19, J.Get(G_91, N.lands, ref S[147])) ? J.M(t19, N.cast, ref S[148], kind_90) : default(Val))))) { if (J.NN(out Val t20, J.Get(G_91, N.bond, ref S[149]))) { _ = J.M(t20, N.gain, ref S[150], kind_90, 0.2d); }
return (Val)(true);
}
if (J.NN(out Val t21, J.Get(G_91, N.echo, ref S[151]))) { _ = J.M(t21, N.cast, ref S[152], kind_90); }
if (J.NN(out Val t22, J.Get(G_91, N.surf, ref S[153]))) { _ = J.M(t22, N.cast, ref S[154], kind_90); }
if ((((((J.Eq(kind_90, (Val)("tide")) && !J.T(J.Get(self, N.echoing, ref S[155]))) && J.T((J.NN(out Val t23, J.Get(G_91, N.charms, ref S[156])) ? J.M(t23, N.on, ref S[157], "maw") : default(Val)))) && !J.T(J.Get(pl_92, N.grounded, ref S[158]))) && !J.T(J.Get(pl_92, N.bubbleHop, ref S[159]))) && !J.T((J.NN(out Val t24, J.Get(G_91, N.ray, ref S[160])) ? J.Get(t24, N.riding, ref S[161]) : default(Val))))) { _ = J.Set(pl_92, N.bubbleHop, ref S[162], true);
_ = J.Set(J.Get(pl_92, N.vel, ref S[166]), N.y, ref S[167], Lib.Max(J.Yn(J.Get(pl_92, N.vel, ref S[164]), ref S[165]), 9.5d));
_ = J.Set(pl_92, N.gliding, ref S[168], false);
_ = M_fx.burst_22(J.Get(pl_92, N.pos, ref S[169]), J.O(L2, 18d, 13169919d, 3d, 0.5d, 0.4d));
}
if (((!J.T(J.Get(self, N.echoing, ref S[170])) && J.T((J.NN(out Val t26, J.Get(G_91, N.charms, ref S[171])) ? J.M(t26, N.on, ref S[172], "kettle") : default(Val)))) && !J.T((J.NN(out Val t27, J.Get(G_91, N.ray, ref S[173])) ? J.Get(t27, N.riding, ref S[174]) : default(Val))))) { if (J.T(J.Get(pl_92, N.grounded, ref S[175]))) { _ = J.Set(pl_92, N.steamHop, ref S[176], false);
}
if (J.Eq(kind_90, (Val)("tide"))) { _ = J.Set(self, N.tideAt, ref S[178], J.Get(G_91, N.time, ref S[177]));
} else if (((J.Eq(kind_90, (Val)("ember")) && ((J.N(J.Get(G_91, N.time, ref S[181])) - J.N((J.NN(out Val t29, J.Get(self, N.tideAt, ref S[182])) ? t29 : (Val)((-9d))))) < 1.5d)) && !J.T(J.Get(pl_92, N.steamHop, ref S[183])))) { _ = J.Set(self, N.tideAt, ref S[184], (-9d));
_ = J.Set(pl_92, N.steamHop, ref S[186], !J.T(J.Get(pl_92, N.grounded, ref S[185])));
_ = J.Set(J.Get(pl_92, N.vel, ref S[190]), N.y, ref S[191], Lib.Max(J.Yn(J.Get(pl_92, N.vel, ref S[188]), ref S[189]), 15d));
_ = J.Set(pl_92, N.grounded, ref S[192], false);
_ = J.Set(pl_92, N.standingOn, ref S[193], Val.Null);
_ = J.Set(pl_92, N.gliding, ref S[194], false);
_ = M_fx.burst_22(J.Get(pl_92, N.pos, ref S[195]), J.O(L3, 26d, 15790320d, 4d, 0.7d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}

}
bool evo_93 = !!J.T((J.NN(out Val t31, J.Get(J.Get(G_91, N.state, ref S[196]), N.evo, ref S[197])) ? J.GetK(t31, kind_90) : default(Val)));
Val bond_94(double n_95) => (J.T(out Val t32, (Val)(!J.T(J.Get(self, N.echoing, ref S[198])))) ? (J.NN(out Val t33, J.Get(G_91, N.bond, ref S[199])) ? J.M(t33, N.gain, ref S[200], kind_90, n_95) : default(Val)) : t32);
if (J.Eq(kind_90, (Val)("ember"))) { Val t_96 = J.M(self, N.aim, ref S[201], 34d, true);
_ = J.M(self, N.faceTo, ref S[202], t_96);
Val f_97 = J.M(pl_92, N.facing, ref S[203]);
Val from_98 = (Val)new Three.Vector3((J.Xn(J.Get(pl_92, N.pos, ref S[204]), ref S[205]) + (J.Xn(f_97, ref S[206]) * 0.9d)), (J.Yn(J.Get(pl_92, N.pos, ref S[207]), ref S[208]) + 1.35d), (J.Zn(J.Get(pl_92, N.pos, ref S[209]), ref S[210]) + (J.Zn(f_97, ref S[211]) * 0.9d)));
Val dir_99 = (J.T(t_96) ? J.M(J.M(J.M(t_96, N.clone, ref S[212]), N.sub, ref S[213], from_98), N.normalize, ref S[214]) : J.M((Val)new Three.Vector3(J.X(f_97, ref S[215]), 0.02d, J.Z(f_97, ref S[216])), N.normalize, ref S[217]));
Val spr_100 = M_fx.spellOrb_26((evo_93 ? 16765024d : 16752704d), (evo_93 ? 2.4d : 1.8d));
_ = J.M(J.Get(G_91, N.scene, ref S[218]), N.add, ref S[219], spr_100);
_ = J.M(J.Get(self, N.bolts, ref S[220]), N.push, ref S[221], J.O(L4, from_98, J.M(J.M(dir_99, N.clone, ref S[222]), N.multiplyScalar, ref S[223], 34d), 1.4d, spr_100));
if (evo_93) { { Arr t34 = (kept271 ??= J.It(J.A((-0.16d), 0.16d))); for (int it34 = 0; it34 < t34.n; it34++) { Val a_101 = t34.a[it34];
{ double c_102 = Lib.Cos(J.N(a_101));
double sn_103 = Lib.Sin(J.N(a_101));
Val d_104 = J.M((Val)new Three.Vector3(((J.Xn(dir_99, ref S[224]) * c_102) - (J.Zn(dir_99, ref S[225]) * sn_103)), J.Y(dir_99, ref S[226]), ((J.Xn(dir_99, ref S[227]) * sn_103) + (J.Zn(dir_99, ref S[228]) * c_102))), N.normalize, ref S[229]);
Val sp_105 = M_fx.spellOrb_26(16742954d, 1.3d);
_ = J.M(J.Get(G_91, N.scene, ref S[230]), N.add, ref S[231], sp_105);
_ = J.M(J.Get(self, N.bolts, ref S[232]), N.push, ref S[233], J.O(L5, J.M(from_98, N.clone, ref S[234]), J.M(d_104, N.multiplyScalar, ref S[235], 30d), 1.1d, sp_105, true));
} } }
}
if (J.T(t_96)) { _ = bond_94(1d);
}
_ = J.M(pl_92, N.oneShot, ref S[236], "Spellcast_Shoot", 0.3d, 2.2d);
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_input.rumble_8(0.2d, 0.4d, 60d);
} else if (J.Eq(kind_90, (Val)("gale"))) { if ((!J.T(J.Get(self, N.echoing, ref S[237])) && J.T((J.NN(out Val t35, J.Get(G_91, N.peal, ref S[238])) ? J.M(t35, N.fling, ref S[239]) : default(Val))))) { _ = J.M(pl_92, N.oneShot, ref S[240], "Spellcast_Shoot", 0.2d, 2d);
_ = bond_94(0.4d);
return (Val)(true);
}
double reach_106 = (evo_93 ? 15d : 11d);
Val t_107 = J.M(self, N.aim, ref S[241], reach_106, false);
_ = J.M(self, N.faceTo, ref S[242], t_107);
Val f_108 = J.M(J.M(pl_92, N.facing, ref S[243]), N.clone, ref S[244]);
_ = bond_94((J.T(t_107) ? 1d : 0.4d));
_ = J.M(pl_92, N.oneShot, ref S[245], "Spellcast_Shoot", 0.35d, 1.8d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.4d, 0.2d, 120d);
if (J.T((J.NN(out Val t36, J.Get(G_91, N.ray, ref S[246])) ? J.Get(t36, N.riding, ref S[247]) : default(Val)))) { _ = J.Set(J.Get(G_91, N.ray, ref S[249]), N.boost, ref S[250], (evo_93 ? 18d : 13d));
}
{ double i_110 = 0d;
for (; (i_110 < 46d); i_110++) { { double sp_111 = 0.5d;
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[251], (J.Xn(J.Get(pl_92, N.pos, ref S[252]), ref S[253]) + J.Xn(f_108, ref S[254])), ((J.Yn(J.Get(pl_92, N.pos, ref S[255]), ref S[256]) + 0.6d) + (Lib.Random() * 1.6d)), (J.Zn(J.Get(pl_92, N.pos, ref S[257]), ref S[258]) + J.Zn(f_108, ref S[259]))), J.O(L6, ((J.Xn(f_108, ref S[260]) + ((Lib.Random() - 0.5d) * sp_111)) * (14d + (Lib.Random() * 14d))), ((Lib.Random() - 0.3d) * 4d), ((J.Zn(f_108, ref S[261]) + ((Lib.Random() - 0.5d) * sp_111)) * (14d + (Lib.Random() * 14d)))), J.O(L7, (J.T((i_110 % 3d)) ? 9429247d : 15268863d), 0.55d, 0.45d, 2.5d));
} } }
{ Arr t38 = J.It(J.Get(G_91, N.gloomlings, ref S[262])); for (int it38 = 0; it38 < t38.n; it38++) { Val g_112 = t38.a[it38];
{ if (J.T(J.Get(g_112, N.dead, ref S[263]))) { continue;
}
double dx_113 = (J.Xn(J.Get(g_112, N.pos, ref S[264]), ref S[265]) - J.Xn(J.Get(pl_92, N.pos, ref S[266]), ref S[267]));
double dz_114 = (J.Zn(J.Get(g_112, N.pos, ref S[268]), ref S[269]) - J.Zn(J.Get(pl_92, N.pos, ref S[270]), ref S[271]));
double d_115 = Lib.Hypot(dx_113, dz_114);
if ((((d_115 < reach_106) && ((((dx_113 * J.Xn(f_108, ref S[274])) + (dz_114 * J.Zn(f_108, ref S[275]))) / (J.T(out double t40, d_115) ? t40 : 1d)) > 0.45d)) && (Math.Abs((J.Yn(J.Get(g_112, N.pos, ref S[280]), ref S[281]) - J.Yn(J.Get(pl_92, N.pos, ref S[282]), ref S[283]))) < 8d))) { _ = J.M(g_112, N.blown, ref S[284], G_91, J.X(f_108, ref S[285]), J.Z(f_108, ref S[286]));
}
} } }
{ Arr t41 = J.It(J.Get(self, N.whirls, ref S[287])); for (int it41 = 0; it41 < t41.n; it41++) { Val w_116 = t41.a[it41];
{ double dx_117 = (J.Xn(J.Get(w_116, N.pos, ref S[288]), ref S[289]) - J.Xn(J.Get(pl_92, N.pos, ref S[290]), ref S[291]));
double dz_118 = (J.Zn(J.Get(w_116, N.pos, ref S[292]), ref S[293]) - J.Zn(J.Get(pl_92, N.pos, ref S[294]), ref S[295]));
double d_119 = Lib.Hypot(dx_117, dz_118);
if (((d_119 < 12d) && ((((dx_117 * J.Xn(f_108, ref S[298])) + (dz_118 * J.Zn(f_108, ref S[299]))) / (J.T(out double t43, d_119) ? t43 : 1d)) > 0.4d))) { _ = J.M(J.Get(w_116, N.drift, ref S[300]), N.set, ref S[301], (J.Xn(f_108, ref S[302]) * 6d), 0d, (J.Zn(f_108, ref S[303]) * 6d));
}
} } }
{ Arr t44 = J.It(J.Get(self, N.meteors, ref S[304])); for (int it44 = 0; it44 < t44.n; it44++) { Val m_120 = t44.a[it44];
{ double dx_121 = (J.Xn(J.Get(m_120, N.pos, ref S[305]), ref S[306]) - J.Xn(J.Get(pl_92, N.pos, ref S[307]), ref S[308]));
double dz_122 = (J.Zn(J.Get(m_120, N.pos, ref S[309]), ref S[310]) - J.Zn(J.Get(pl_92, N.pos, ref S[311]), ref S[312]));
if ((Lib.Hypot(dx_121, dz_122) < 10d)) { _ = J.M(J.Get(m_120, N.dir, ref S[313]), N.set, ref S[314], J.X(f_108, ref S[315]), 0d, J.Z(f_108, ref S[316]));
_ = J.Set(m_120, N.speed, ref S[318], (J.Gn(m_120, N.speed, ref S[317]) + 6d));
}
} } }
Val wm_109 = J.Get(M_world.world_170, N.windmill, ref S[319]);
if ((J.T(wm_109) && (Lib.Hypot((J.Xn(J.Get(wm_109, N.position, ref S[328]), ref S[329]) - J.Xn(J.Get(pl_92, N.pos, ref S[330]), ref S[331])), (J.Zn(J.Get(wm_109, N.position, ref S[332]), ref S[333]) - J.Zn(J.Get(pl_92, N.pos, ref S[334]), ref S[335]))) < 20d))) { _ = J.M(G_91, N.spinWindmill, ref S[336]);
}
{ Arr t45 = J.It(J.Get(G_91, N.mills, ref S[337])); for (int it45 = 0; it45 < t45.n; it45++) { Val m_123 = t45.a[it45];
{ if ((Lib.Hypot((J.Xn(m_123, ref S[344]) - J.Xn(J.Get(pl_92, N.pos, ref S[345]), ref S[346])), (J.Zn(m_123, ref S[347]) - J.Zn(J.Get(pl_92, N.pos, ref S[348]), ref S[349]))) < 18d)) { _ = J.Set(m_123, N.spin, ref S[350], 16d);
_ = J.Set(J.Get(m_123, N.vent, ref S[352]), N.timer, ref S[353], 14d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = J.M(G_91, N.hintOnce, ref S[354], "mill", "The windmill drives the vent beside it, but only while it spins. Hurry.", 7d);
}
} } }
_ = J.M(J.Get(G_91, N.quests, ref S[355]), N.gust, ref S[356], pl_92, f_108);
_ = J.M(J.Get(G_91, N.wonders, ref S[357]), N.gust, ref S[358], pl_92, f_108);
_ = J.M(J.Get(G_91, N.cisles, ref S[359]), N.gust, ref S[360], pl_92, f_108);
{ Arr t47 = J.It(J.Get(G_91, N.extras, ref S[361])); for (int it47 = 0; it47 < t47.n; it47++) { Val m_124 = t47.a[it47];
{ if (J.NN(out Val t48, J.Get(m_124, N.gust, ref S[362]))) { _ = J.CS(t48, m_124, pl_92, f_108); }
} } }
_ = J.M(J.Get(G_91, N.home, ref S[363]), N.gust, ref S[364], pl_92, f_108);
if (J.NN(out Val t49, J.Get(G_91, N.missions, ref S[365]))) { _ = J.M(t49, N.gust, ref S[366], pl_92, f_108); }
if ((!J.T(J.Get(pl_92, N.grounded, ref S[367])) && ((J.T(out double t51, J.N(J.Get(pl_92, N.gustJumped, ref S[369]))) ? t51 : 0d) < (evo_93 ? 2d : 1d)))) { _ = J.Set(pl_92, N.gustJumped, ref S[371], ((J.T(out double t52, J.N(J.Get(pl_92, N.gustJumped, ref S[370]))) ? t52 : 0d) + 1d));
_ = J.Set(J.Get(pl_92, N.vel, ref S[376]), N.y, ref S[377], Lib.Max(J.Yn(J.Get(pl_92, N.vel, ref S[373]), ref S[374]), (J.T(out double t54, J.Gn(G_91, N.hopV, ref S[375])) ? t54 : 10.5d)));
_ = J.Set(pl_92, N.launched, ref S[378], true);
_ = M_fx.burst_22(J.Get(pl_92, N.pos, ref S[379]), J.O(L8, 14d, 13629183d, 5d, 0.4d, 0.4d, true));
}
} else if (J.Eq(kind_90, (Val)("terra"))) { Val t_125 = default(Val);
t_125 = J.M(self, N.aim, ref S[380], ((J.Eq(J.Get(G_91, N.level, ref S[381]), (Val)("tee")) || (J.Eq(J.Get(G_91, N.level, ref S[382]), (Val)("clock")) && J.T((J.NN(out Val t55, J.Get(G_91, N.toll, ref S[383])) ? J.Get(t55, N.caged, ref S[384]) : default(Val))))) ? 13d : 8d), false);
double x_126 = J.Xn(J.Get(pl_92, N.pos, ref S[385]), ref S[386]);
double z_127 = J.Zn(J.Get(pl_92, N.pos, ref S[387]), ref S[388]);
bool under_128 = true;
if (J.T(t_125)) { _ = J.M(self, N.faceTo, ref S[389], t_125);
_ = (x_126 = J.Xn(t_125, ref S[390]));
_ = (z_127 = J.Zn(t_125, ref S[391]));
_ = (under_128 = false);
}
if ((J.T(t_125) && J.T(J.M(J.Get(G_91, N.extras, ref S[392]), N.some, ref S[393], J.F1((_9, m_130) => (J.NN(out Val t56, J.Get(m_130, N.terraAt, ref S[394])) ? J.CS(t56, m_130, t_125) : default(Val))))))) { _ = J.M(pl_92, N.oneShot, ref S[395], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_94(1d);
return (Val)(true);
}
if ((!J.T(t_125) && J.T(J.M(J.Get(G_91, N.extras, ref S[396]), N.some, ref S[397], J.F1((_10, m_131) => (J.NN(out Val t57, J.Get(m_131, N.terraHere, ref S[398])) ? J.CS(t57, m_131, J.Get(pl_92, N.pos, ref S[399])) : default(Val))))))) { _ = J.M(pl_92, N.oneShot, ref S[400], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_94(0.4d);
return (Val)(true);
}
double gy_129 = M_world.groundAt_145(x_126, z_127, (J.Yn(J.Get(pl_92, N.pos, ref S[401]), ref S[402]) + 0.5d));
if (((gy_129 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_92, N.pos, ref S[405]), ref S[406]) - gy_129) > 14d))) { _ = J.Set(J.Get(self, N.cd, ref S[408]), N.terra, ref S[409], 0.3d);
_ = M_fx.burst_22(J.Get(pl_92, N.pos, ref S[410]), J.O(L2, 8d, 11985770d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.stone, ref S[411], x_126, gy_129, z_127);
_ = J.M(pl_92, N.oneShot, ref S[412], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_94((under_128 ? 0.4d : 1d));
if (!under_128) { { Arr t59 = J.It(J.Get(G_91, N.gloomlings, ref S[413])); for (int it59 = 0; it59 < t59.n; it59++) { Val g_132 = t59.a[it59];
{ if (((!J.T(J.Get(g_132, N.dead, ref S[414])) && (Lib.Hypot((J.Xn(J.Get(g_132, N.pos, ref S[419]), ref S[420]) - x_126), (J.Zn(J.Get(g_132, N.pos, ref S[421]), ref S[422]) - z_127)) < (evo_93 ? 3d : 2.4d))) && (Math.Abs((J.Yn(J.Get(g_132, N.pos, ref S[425]), ref S[426]) - gy_129)) < 3d))) { _ = J.M(g_132, N.damage, ref S[427], 3d, J.M(v3_13, N.set, ref S[428], x_126, 0d, z_127), G_91, 2d, true);
if ((!J.T(J.Get(g_132, N.dead, ref S[429])) && !J.T(J.Get(g_132, N.poise, ref S[430])))) { _ = J.M(J.Get(g_132, N.vel, ref S[431]), N.set, ref S[432], 0d, 15d, 0d);
_ = J.Set(g_132, N.air, ref S[433], true);
}
}
} } }
}
if (!under_128) { if (J.NN(out Val t60, J.Get(G_91, N.guardians, ref S[434]))) { _ = J.M(t60, N.rock, ref S[435], x_126, gy_129, z_127); }
}
if (evo_93) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[436], x_126, (gy_129 + 0.3d), z_127), J.O(L8, 40d, 15007642d, 11d, 0.5d, 0.5d, true));
{ Arr t61 = J.It(J.Get(G_91, N.gloomlings, ref S[437])); for (int it61 = 0; it61 < t61.n; it61++) { Val g_133 = t61.a[it61];
{ if ((J.T(J.Get(g_133, N.dead, ref S[438])) || J.T(J.Get(g_133, N.boss, ref S[439])))) { continue;
}
double dx_134 = (J.Xn(J.Get(g_133, N.pos, ref S[440]), ref S[441]) - x_126);
double dz_135 = (J.Zn(J.Get(g_133, N.pos, ref S[442]), ref S[443]) - z_127);
double d_136 = Lib.Hypot(dx_134, dz_135);
if ((((d_136 >= (under_128 ? 0d : 3d)) && (d_136 < 6d)) && (Math.Abs((J.Yn(J.Get(g_133, N.pos, ref S[446]), ref S[447]) - gy_129)) < 3d))) { _ = J.M(g_133, N.damage, ref S[448], 1d, J.M(v3_13, N.set, ref S[449], x_126, 0d, z_127), G_91, 10d);
if (!J.T(J.Get(g_133, N.dead, ref S[450]))) { _ = J.Set(J.Get(g_133, N.vel, ref S[452]), N.y, ref S[453], 8d);
_ = J.Set(g_133, N.air, ref S[454], true);
_ = J.Set(g_133, N.stun, ref S[456], Lib.Max(J.Gn(g_133, N.stun, ref S[455]), 1d));
}
}
} } }
}
} else if (J.Eq(kind_90, (Val)("tide"))) { Val t_137 = J.M(self, N.aim, ref S[457], 26d, false, true);
_ = J.M(self, N.faceTo, ref S[458], t_137);
Val f_138 = J.M(pl_92, N.facing, ref S[459]);
Val from_139 = (Val)new Three.Vector3((J.Xn(J.Get(pl_92, N.pos, ref S[460]), ref S[461]) + (J.Xn(f_138, ref S[462]) * 0.8d)), (J.Yn(J.Get(pl_92, N.pos, ref S[463]), ref S[464]) + 1.5d), (J.Zn(J.Get(pl_92, N.pos, ref S[465]), ref S[466]) + (J.Zn(f_138, ref S[467]) * 0.8d)));
Val to_140 = (J.T(t_137) ? J.M(t_137, N.clone, ref S[468]) : (Val)new Three.Vector3((J.Xn(J.Get(pl_92, N.pos, ref S[469]), ref S[470]) + (J.Xn(f_138, ref S[471]) * 9d)), J.Y(J.Get(pl_92, N.pos, ref S[472]), ref S[473]), (J.Zn(J.Get(pl_92, N.pos, ref S[474]), ref S[475]) + (J.Zn(f_138, ref S[476]) * 9d))));
double dx_141 = (J.Xn(to_140, ref S[477]) - J.Xn(from_139, ref S[478]));
double dz_142 = (J.Zn(to_140, ref S[479]) - J.Zn(from_139, ref S[480]));
double T_143 = Lib.Max(0.4d, (Lib.Hypot(dx_141, dz_142) / 20d));
double gr_144 = 26d;
Val spr_145 = M_fx.spellOrb_26(6990079d, (evo_93 ? 2.2d : 1.6d));
_ = J.M(J.Get(G_91, N.scene, ref S[481]), N.add, ref S[482], spr_145);
if (J.T(t_137)) { _ = bond_94(1d);
}
_ = J.M(J.Get(self, N.splashes, ref S[483]), N.push, ref S[484], J.O(L9, from_139, (Val)new Three.Vector3((dx_141 / T_143), (((J.Yn(to_140, ref S[485]) - J.Yn(from_139, ref S[486])) + (((0.5d * gr_144) * T_143) * T_143)) / T_143), (dz_142 / T_143)), 3.5d, spr_145, (evo_93 ? 4d : 3d), (evo_93 ? 1d : 0d)));
_ = J.M(pl_92, N.oneShot, ref S[487], "Throw", 0.35d, 2d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_input.rumble_8(0.2d, 0.3d, 60d);
}



return (Val)(true);
}
public static Val Spells_25_waterAt(Val self, Val pos_146, Val r_147) { Val G_148 = J.Get(self, N.G, ref S[488]);
bool hit_149 = false;
bool near_150(Val q_151, Val rr_152, double dy_153) => ((Lib.Hypot((J.Xn(q_151, ref S[493]) - J.Xn(pos_146, ref S[494])), (J.Zn(q_151, ref S[495]) - J.Zn(pos_146, ref S[496]))) < J.N(rr_152)) && (Math.Abs((J.Yn(q_151, ref S[499]) - J.Yn(pos_146, ref S[500]))) < dy_153));
{ Arr t63 = J.It(J.Get(G_148, N.wells, ref S[501])); for (int it63 = 0; it63 < t63.n; it63++) { Val sp_154 = t63.a[it63];
{ if ((!J.T(J.Get(sp_154, N.lit, ref S[502])) && near_150(J.Get(sp_154, N.pos, ref S[503]), r_147, 5d))) { _ = J.M(sp_154, N.wake, ref S[504], G_148);
_ = (hit_149 = true);
}
} } }
{ Arr t64 = J.It(J.Get(G_148, N.seeds, ref S[505])); for (int it64 = 0; it64 < t64.n; it64++) { Val sd_155 = t64.a[it64];
{ if ((!J.T(J.Get(sd_155, N.grown, ref S[506])) && near_150(J.Get(sd_155, N.pos, ref S[507]), r_147, 5d))) { _ = J.M(sd_155, N.grow, ref S[508], G_148);
_ = (hit_149 = true);
}
} } }
{ Arr t65 = J.It(J.Get(G_148, N.brambles, ref S[509])); for (int it65 = 0; it65 < t65.n; it65++) { Val b_156 = t65.a[it65];
{ if ((near_150(J.Get(b_156, N.pos, ref S[510]), J.Add(r_147, (Val)(1d)), 5d) && J.T(J.M(b_156, N.douse, ref S[511])))) { _ = (hit_149 = true);
}
} } }
{ Arr t66 = J.It(J.Get(G_148, N.gloomlings, ref S[512])); for (int it66 = 0; it66 < t66.n; it66++) { Val g_157 = t66.a[it66];
{ if ((!J.T(J.Get(g_157, N.dead, ref S[513])) && near_150(J.Get(g_157, N.pos, ref S[514]), J.Add(r_147, (Val)((J.T(out double t67, J.Gn(g_157, N.girth, ref S[515])) ? t67 : 0.6d))), 5d))) { if (((!J.T(J.Get(g_157, N.wetHurts, ref S[516])) && !J.T(J.Get(g_157, N.boss, ref S[517]))) && !(J.N(J.Get(g_157, N.frozen, ref S[519])) > 0d))) { _ = J.M(g_157, N.damage, ref S[520], 1d, pos_146, G_148, 3d);
}
_ = (hit_149 = true);
if (J.T(J.Get(g_157, N.dead, ref S[521]))) { continue;
}
_ = J.Set(g_157, N.soak, ref S[522], 5d);
_ = J.Set(g_157, N.hitT, ref S[523], 0.2d);
if (J.NN(out Val t68, J.Get(g_157, N.drink, ref S[524]))) { _ = J.CS(t68, g_157, G_148); }
if ((J.T((J.NN(out Val t69, J.Get(G_148, N.charms, ref S[525])) ? J.M(t69, N.on, ref S[526], "rime") : default(Val))) && !(J.N(J.Get(g_157, N.frozen, ref S[528])) > 0d))) { _ = J.M(g_157, N.freeze, ref S[529], G_148);
}
}
} } }
if (J.T(J.M(J.Get(G_148, N.quests, ref S[530]), N.waterAt, ref S[531], pos_146, r_147))) { _ = (hit_149 = true);
}
if (J.T(J.M(J.Get(G_148, N.wonders, ref S[532]), N.waterAt, ref S[533], pos_146, r_147))) { _ = (hit_149 = true);
}
if (J.T(J.M(J.Get(G_148, N.cinder, ref S[534]), N.waterAt, ref S[535], pos_146, r_147))) { _ = (hit_149 = true);
}
if (J.T(J.M(J.Get(G_148, N.cisles, ref S[536]), N.waterAt, ref S[537], pos_146, r_147))) { _ = (hit_149 = true);
}
{ Arr t70 = J.It(J.Get(G_148, N.extras, ref S[538])); for (int it70 = 0; it70 < t70.n; it70++) { Val m_158 = t70.a[it70];
{ if (J.T(J.M(m_158, N.waterAt, ref S[539], pos_146, r_147))) { _ = (hit_149 = true);
}
} } }
if (J.T(J.M(J.Get(G_148, N.home, ref S[540]), N.waterAt, ref S[541], pos_146, r_147))) { _ = (hit_149 = true);
}
{ Arr t71 = J.It(J.Get(self, N.whirls, ref S[542])); for (int it71 = 0; it71 < t71.n; it71++) { Val w_159 = t71.a[it71];
{ if (near_150(J.Get(w_159, N.pos, ref S[543]), J.Add(r_147, (Val)(2d)), 16d)) { _ = J.Set(w_159, N.life, ref S[545], Lib.Min(J.Gn(w_159, N.life, ref S[544]), 0.05d));
_ = M_fx.burst_22(J.M(J.M(J.Get(w_159, N.pos, ref S[546]), N.clone, ref S[547]), N.setY, ref S[548], (J.Yn(J.Get(w_159, N.pos, ref S[549]), ref S[550]) + 2d)), J.O(L3, 50d, 15267071d, 7d, 1.2d, 0.9d, 4d));
_ = (hit_149 = true);
}
} } }
return (Val)(hit_149);
}
public static Val Spells_25_stone(Val self, Val x_160, Val gy_161, Val z_162) { Val G_163 = J.Get(self, N.G, ref S[551]);
bool evo_164 = !!J.T((J.NN(out Val t72, J.Get(J.Get(G_163, N.state, ref S[552]), N.evo, ref S[553])) ? J.Get(t72, N.terra, ref S[554]) : default(Val)));
_ = J.MN(self, N.raisePillar, ref S[555], J.L(x_160, gy_161, z_162, 4.7d, (evo_164 ? 2.3d : 1.75d), ((evo_164 ? 16d : 11d) * (J.T((J.NN(out Val t73, J.Get(G_163, N.charms, ref S[556])) ? J.M(t73, N.on, ref S[557], "acorn") : default(Val))) ? 2d : 1d)), ((evo_164 ? 4d : 3d) + (J.T((J.NN(out Val t74, J.Get(G_163, N.charms, ref S[558])) ? J.M(t74, N.on, ref S[559], "mill") : default(Val))) ? 1d : 0d))));
return default(Val);
}
public static Val Spells_25_raisePillar(Val self, Val[] v14) { Val x_165 = J.Arg(v14, 0);
Val gy_166 = J.Arg(v14, 1);
Val z_167 = J.Arg(v14, 2);
Val h_168 = J.Arg(v14, 3);
Val r_169 = J.Arg(v14, 4);
Val life_170 = J.Arg(v14, 5);
Val max_171 = J.Def(J.Arg(v14, 6)) ? J.Arg(v14, 6) : (Val)(3d);
Val G_172 = J.Get(self, N.G, ref S[560]);
Val up_173 = J.M(J.Get(self, N.pillars, ref S[561]), N.filter, ref S[562], J.F1((_15, p_178) => (Val)((J.Gn(p_178, N.life, ref S[564]) > 0d))));
if ((J.Len(up_173) >= J.N(max_171))) { _ = J.Set(J.At(up_173, 0d), N.life, ref S[566], Lib.Min(J.Gn(J.At(up_173, 0d), N.life, ref S[565]), 0.01d));
}
Val geo_174 = columnGeo_23(r_169, h_168);
Val mesh_175 = (Val)new Three.Mesh(geo_174, rockMat_20());
_ = J.Set(mesh_175, N.castShadow, ref S[567], true);
_ = J.Set(mesh_175, N.receiveShadow, ref S[568], true);
_ = J.Set(J.Get(mesh_175, N.rotation, ref S[570]), N.y, ref S[571], (Lib.Random() * 6d));
_ = J.M(J.Get(mesh_175, N.position, ref S[572]), N.set, ref S[573], x_165, gy_166, z_167);
_ = J.M(J.Get(G_172, N.scene, ref S[574]), N.add, ref S[575], mesh_175);
Val cap_176 = (Val)new Three.Mesh(turfGeo_24, turfMat_21());
_ = J.M(J.Get(cap_176, N.scale, ref S[576]), N.set, ref S[577], r_169, 1d, r_169);
_ = J.M(mesh_175, N.add, ref S[578], cap_176);
Val p_177 = J.O(L10, x_165, z_167, r_169, gy_166, gy_166, J.Add(gy_166, h_168), (J.N(h_168) / 0.32d), true, (J.N(gy_166) - 1d), life_170, mesh_175, true);
_ = J.M(J.Get(G_172, N.platforms, ref S[579]), N.push, ref S[580], p_177);
_ = J.M(J.Get(self, N.pillars, ref S[581]), N.push, ref S[582], p_177);
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = M_input.rumble_8(0.8d, 0.3d, 260d);
_ = J.M(G_172, N.shake, ref S[583], 0.3d);
_ = M_fx.burst_22(J.M(v3_13, N.set, ref S[584], x_165, J.Add(gy_166, (Val)(0.2d)), z_167), J.O(L11, 26d, 14272936d, 5d, 0.7d, 0.5d, true, 1d));
return p_177;
}
public static Val Spells_25_combo(Val self, Val a_179, Val b_180) { if ((J.N(J.Get(J.Get(self, N.cd, ref S[587]), N.combo, ref S[588])) > 0d)) { return (Val)(false);
}
if (J.T(J.M(self, N.hushed, ref S[589]))) { _ = J.Set(J.Get(self, N.cd, ref S[591]), N.combo, ref S[592], 0.35d);
return (Val)(false);
}
Val G_181 = J.Get(self, N.G, ref S[593]);
Val pl_182 = J.Get(G_181, N.player, ref S[594]);
Val key_183 = comboKey_17(a_179, b_180);
Val f_184 = J.M(J.M(pl_182, N.facing, ref S[595]), N.clone, ref S[596]);
_ = J.Set(J.Get(self, N.cd, ref S[599]), N.combo, ref S[600], J.Get(COOLDOWN_15, N.combo, ref S[598]));
_ = J.M(J.GetK(J.Get(G_181, N.wisps, ref S[601]), a_179), N.fly, ref S[602]);
_ = J.M(J.GetK(J.Get(G_181, N.wisps, ref S[603]), b_180), N.fly, ref S[604]);
_ = M_audio.sfx_20((Val)("combo"), default(Val));
_ = M_input.rumble_8(0.7d, 0.7d, 260d);
_ = J.M(pl_182, N.oneShot, ref S[605], "Spellcast_Long", 0.5d, 2.2d);
if (J.Eq(key_183, (Val)("ember+gale"))) { Val t_185 = J.M(self, N.aim, ref S[606], 16d, true);
_ = J.M(self, N.faceTo, ref S[607], t_185);
double x_186 = (J.T(t_185) ? J.Xn(t_185, ref S[608]) : (J.Xn(J.Get(pl_182, N.pos, ref S[609]), ref S[610]) + (J.Xn(f_184, ref S[611]) * 6d)));
double z_187 = (J.T(t_185) ? J.Zn(t_185, ref S[612]) : (J.Zn(J.Get(pl_182, N.pos, ref S[613]), ref S[614]) + (J.Zn(f_184, ref S[615]) * 6d)));
double gy_188 = M_world.groundAt_145(x_186, z_187, (J.Yn(J.Get(pl_182, N.pos, ref S[616]), ref S[617]) + 3d));
if ((gy_188 == (-double.PositiveInfinity))) { _ = (gy_188 = (J.Yn(J.Get(pl_182, N.pos, ref S[618]), ref S[619]) - 1d));
}
_ = J.M(J.Get(self, N.whirls, ref S[620]), N.push, ref S[621], J.O(L12, (Val)new Three.Vector3(x_186, gy_188, z_187), 7.5d, 0d, 0d, (Val)new Three.Vector3()));
} else if (J.Eq(key_183, (Val)("gale+terra"))) { { Arr t79 = J.It(J.Get(self, N.stones, ref S[622])); for (int it79 = 0; it79 < t79.n; it79++) { Val s_193 = t79.a[it79];
{ _ = J.Set(s_193, N.life, ref S[624], Lib.Min(J.Gn(s_193, N.life, ref S[623]), 0.01d));
} } }
Val geo_189 = (Val)new Three.CylinderGeometry(2.3d, 1.2d, 0.9d, 8d);
_ = J.M(geo_189, N.translate, ref S[625], 0d, (-0.45d), 0d);
Val mesh_190 = (Val)new Three.Mesh(geo_189, rockMat_20());
_ = J.Set(mesh_190, N.castShadow, ref S[626], true);
_ = J.M(J.Get(mesh_190, N.position, ref S[627]), N.set, ref S[628], J.X(J.Get(pl_182, N.pos, ref S[629]), ref S[630]), (J.Yn(J.Get(pl_182, N.pos, ref S[631]), ref S[632]) - 0.05d), J.Z(J.Get(pl_182, N.pos, ref S[633]), ref S[634]));
_ = J.M(J.Get(G_181, N.scene, ref S[635]), N.add, ref S[636], mesh_190);
Val glow_191 = M_fx.glowSprite_24((Val)(8382207d), 6d, 0.6d);
_ = J.Set(J.Get(glow_191, N.position, ref S[638]), N.y, ref S[639], (-1d));
_ = J.M(mesh_190, N.add, ref S[640], glow_191);
Val s_192 = J.O(L13, J.X(J.Get(pl_182, N.pos, ref S[641]), ref S[642]), J.Z(J.Get(pl_182, N.pos, ref S[643]), ref S[644]), 2.3d, (J.Yn(J.Get(pl_182, N.pos, ref S[645]), ref S[646]) - 0.05d), (J.Yn(J.Get(pl_182, N.pos, ref S[647]), ref S[648]) - 1.2d), (J.Xn(f_184, ref S[649]) * 8.5d), (J.Zn(f_184, ref S[650]) * 8.5d), 2.4d, true, 6.5d, mesh_190);
_ = J.M(J.Get(G_181, N.platforms, ref S[651]), N.push, ref S[652], s_192);
_ = J.M(J.Get(self, N.stones, ref S[653]), N.push, ref S[654], s_192);
_ = J.Set(J.Get(pl_182, N.vel, ref S[656]), N.y, ref S[657], 0d);
} else if (J.Eq(key_183, (Val)("ember+terra"))) { Val mesh_194 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.25d, 0d), M_shaders.shiny_9(J.O(L14, 3811878d, 16734746d, 1.3d, true, 0.8d)));
_ = J.Set(mesh_194, N.castShadow, ref S[658], true);
_ = J.M(J.Get(G_181, N.scene, ref S[659]), N.add, ref S[660], mesh_194);
Val glow_195 = M_fx.glowSprite_24((Val)(16742954d), 7d, 0.6d);
_ = J.M(mesh_194, N.add, ref S[661], glow_195);
_ = J.M(J.Get(self, N.meteors, ref S[662]), N.push, ref S[663], J.O(L15, (Val)new Three.Vector3((J.Xn(J.Get(pl_182, N.pos, ref S[664]), ref S[665]) + (J.Xn(f_184, ref S[666]) * 2d)), (J.Yn(J.Get(pl_182, N.pos, ref S[667]), ref S[668]) + 1.4d), (J.Zn(J.Get(pl_182, N.pos, ref S[669]), ref S[670]) + (J.Zn(f_184, ref S[671]) * 2d))), J.M(f_184, N.clone, ref S[672]), 15d, 3d, 3.4d, mesh_194, Lib.New_Set()));
} else if (J.Eq(key_183, (Val)("ember+tide"))) { Val base_196 = J.M(J.Get(pl_182, N.pos, ref S[673]), N.clone, ref S[674]);
_ = J.Set(J.Get(pl_182, N.vel, ref S[676]), N.y, ref S[677], 26d);
_ = J.Set(pl_182, N.grounded, ref S[678], false);
_ = J.Set(pl_182, N.standingOn, ref S[679], Val.Null);
_ = J.Set(pl_182, N.launched, ref S[680], true);
_ = J.Set(pl_182, N.airT, ref S[681], 0.2d);
_ = J.Set(pl_182, N.coyote, ref S[682], 0d);
_ = J.M(J.Get(self, N.geysers, ref S[683]), N.push, ref S[684], J.O(L16, base_196, 0d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_181, N.shake, ref S[685], 0.5d);
_ = J.M(self, N.waterAt, ref S[686], base_196, 4d);
{ Arr t83 = J.It(J.Get(G_181, N.gloomlings, ref S[687])); for (int it83 = 0; it83 < t83.n; it83++) { Val g_197 = t83.a[it83];
{ if ((!J.T(J.Get(g_197, N.dead, ref S[688])) && (J.N(J.M(J.Get(g_197, N.pos, ref S[691]), N.distanceTo, ref S[692], base_196)) < 6.5d))) { _ = J.M(g_197, N.damage, ref S[693], 1d, base_196, G_181, 7d);
if (!J.T(J.Get(g_197, N.dead, ref S[694]))) { _ = J.Set(J.Get(g_197, N.vel, ref S[696]), N.y, ref S[697], 14d);
_ = J.Set(g_197, N.air, ref S[698], true);
_ = J.Set(g_197, N.soak, ref S[699], 5d);
}
}
} } }
} else if (J.Eq(key_183, (Val)("gale+tide"))) { _ = J.Set(self, N.frost, ref S[702], J.O(L17, 6d, (J.Yn(J.Get(pl_182, N.pos, ref S[700]), ref S[701]) - 0.02d), 1000000000d, 1000000000d));
if (!J.T(J.Get(pl_182, N.grounded, ref S[703]))) { _ = J.Set(J.Get(pl_182, N.vel, ref S[707]), N.y, ref S[708], Lib.Max(J.Yn(J.Get(pl_182, N.vel, ref S[705]), ref S[706]), 0d));
}
_ = M_audio.sfx_20((Val)("ice"), default(Val));
} else if (J.Eq(key_183, (Val)("terra+tide"))) { double bx_198 = (J.Xn(J.Get(pl_182, N.pos, ref S[709]), ref S[710]) + (J.Xn(f_184, ref S[711]) * 2.6d));
double bz_199 = (J.Zn(J.Get(pl_182, N.pos, ref S[712]), ref S[713]) + (J.Zn(f_184, ref S[714]) * 2.6d));
double gy_200 = M_world.groundAt_145(bx_198, bz_199, (J.Yn(J.Get(pl_182, N.pos, ref S[715]), ref S[716]) + 1.5d));
if (((gy_200 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_182, N.pos, ref S[719]), ref S[720]) - gy_200) > 12d))) { _ = J.Set(J.Get(self, N.cd, ref S[722]), N.combo, ref S[723], 0.4d);
_ = M_fx.burst_22(J.Get(pl_182, N.pos, ref S[724]), J.O(L2, 10d, 10217594d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.endBloom, ref S[725]);
Val grp_201 = (Val)new Three.Group();
_ = J.M(J.Get(grp_201, N.position, ref S[726]), N.set, ref S[727], bx_198, gy_200, bz_199);
double H_202 = 12.6d;
Val sg_203 = (Val)new Three.CylinderGeometry(0.3d, 0.55d, H_202, 7d);
_ = J.M(sg_203, N.translate, ref S[728], 0d, (H_202 / 2d), 0d);
Val stalk_204 = (Val)new Three.Mesh(sg_203, (Val)new Three.MeshLambertMaterial(J.O(L18, 5221962d)));
_ = J.Set(stalk_204, N.castShadow, ref S[729], true);
_ = J.M(grp_201, N.add, ref S[730], stalk_204);
Val top_205 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.9d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L19, 16752324d, 5579315d, true)));
_ = J.Set(J.Get(top_205, N.position, ref S[732]), N.y, ref S[733], (H_202 + 0.5d));
_ = J.M(grp_201, N.add, ref S[734], top_205);
Val leafGeo_206 = (Val)new Three.CylinderGeometry(1.6d, 1.1d, 0.3d, 8d);
Val leafMat_207 = (Val)new Three.MeshLambertMaterial(J.O(L20, 8313175d, true));
Val leaves_208 = J.A();
double a0_209 = Lib.Atan2((J.Zn(J.Get(pl_182, N.pos, ref S[735]), ref S[736]) - bz_199), (J.Xn(J.Get(pl_182, N.pos, ref S[737]), ref S[738]) - bx_198));
{ double i_210 = 0d;
for (; (i_210 < 5d); i_210++) { { double a_211 = (a0_209 + (i_210 * 1.75d));
double h_212 = (2.3d * (i_210 + 1d));
Val m_213 = (Val)new Three.Mesh(leafGeo_206, leafMat_207);
_ = J.Set(m_213, N.castShadow, ref S[739], true);
_ = J.Set(m_213, N.receiveShadow, ref S[740], true);
_ = J.M(J.Get(m_213, N.position, ref S[741]), N.set, ref S[742], (Lib.Cos(a_211) * 2.3d), (h_212 - 0.15d), (Lib.Sin(a_211) * 2.3d));
_ = J.M(grp_201, N.add, ref S[743], m_213);
Val pf_214 = J.O(L21, (bx_198 + (Lib.Cos(a_211) * 2.3d)), (bz_199 + (Lib.Sin(a_211) * 2.3d)), 1.6d, gy_200, (gy_200 - 0.4d), true, h_212);
_ = J.M(J.Get(G_181, N.platforms, ref S[744]), N.push, ref S[745], pf_214);
_ = J.M(leaves_208, N.push, ref S[746], pf_214);
} } }
_ = J.Set(J.Get(grp_201, N.scale, ref S[748]), N.y, ref S[749], 0.01d);
_ = J.M(J.Get(G_181, N.scene, ref S[750]), N.add, ref S[751], grp_201);
_ = J.Set(self, N.bloom, ref S[752], J.O(L22, grp_201, leaves_208, gy_200, 0d, 24d));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = J.M(self, N.waterAt, ref S[753], (Val)new Three.Vector3(bx_198, gy_200, bz_199), 3d);
}





return (Val)(true);
}
public static Val Spells_25_endBloom(Val self) { Val b_215 = J.Get(self, N.bloom, ref S[754]);
if (!J.T(b_215)) { return default(Val);
}
Val G_216 = J.Get(self, N.G, ref S[755]);
{ Arr t89 = J.It(J.Get(b_215, N.leaves, ref S[756])); for (int it89 = 0; it89 < t89.n; it89++) { Val l_217 = t89.a[it89];
{ double i_218 = J.N(J.M(J.Get(G_216, N.platforms, ref S[757]), N.indexOf, ref S[758], l_217));
if ((i_218 >= 0d)) { _ = J.M(J.Get(G_216, N.platforms, ref S[759]), N.splice, ref S[760], i_218, 1d);
}
} } }
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(b_215, N.grp, ref S[761]), N.position, ref S[762]), N.clone, ref S[763]), N.setY, ref S[764], J.Add(J.Get(b_215, N.gy, ref S[765]), (Val)(6d))), J.O(L2, 40d, 10217594d, 6d, 0.8d, 0.5d));
_ = J.M(J.Get(G_216, N.scene, ref S[766]), N.remove, ref S[767], J.Get(b_215, N.grp, ref S[768]));
_ = J.Set(self, N.bloom, ref S[769], Val.Null);
return default(Val);
}
public static Val Spells_25_fireAt(Val self, Val pos_219, Val r_220, Val dmg_221, Val p18_3) { Val heavy_222 = J.Def(p18_3) ? p18_3 : (Val)(false);
Val G_223 = J.Get(self, N.G, ref S[770]);
bool hit_224 = false;
{ Arr t90 = J.It(J.Get(G_223, N.fires, ref S[771])); for (int it90 = 0; it90 < t90.n; it90++) { Val b_225 = t90.a[it90];
{ if (((!J.T(J.Get(b_225, N.lit, ref S[772])) || J.T(J.Get(b_225, N.minor, ref S[773]))) && (J.N(J.M(J.Get(b_225, N.top, ref S[776]), N.distanceTo, ref S[777], pos_219)) < J.N(J.Add(r_220, (Val)(1.2d)))))) { _ = J.M(b_225, N.light, ref S[778], G_223);
_ = (hit_224 = true);
}
} } }
{ Arr t91 = J.It(J.Get(G_223, N.brambles, ref S[779])); for (int it91 = 0; it91 < t91.n; it91++) { Val b_226 = t91.a[it91];
{ if (((J.Eq(J.Get(b_226, N.state, ref S[780]), (Val)(0d)) && (Lib.Hypot((J.Xn(J.Get(b_226, N.pos, ref S[787]), ref S[788]) - J.Xn(pos_219, ref S[789])), (J.Zn(J.Get(b_226, N.pos, ref S[790]), ref S[791]) - J.Zn(pos_219, ref S[792]))) < J.N(J.Add(r_220, (Val)(1.3d))))) && (Math.Abs(((J.Yn(J.Get(b_226, N.pos, ref S[796]), ref S[797]) + 1.5d) - J.Yn(pos_219, ref S[798]))) < J.N(J.Add(r_220, (Val)(2.5d)))))) { _ = J.M(b_226, N.ignite, ref S[799]);
_ = (hit_224 = true);
}
} } }
if (J.T(J.M(J.Get(G_223, N.quests, ref S[800]), N.fireAt, ref S[801], pos_219, r_220, dmg_221))) { _ = (hit_224 = true);
}
if (J.T(J.M(J.Get(G_223, N.wonders, ref S[802]), N.fireAt, ref S[803], pos_219, r_220))) { _ = (hit_224 = true);
}
if (J.T(J.M(J.Get(G_223, N.cinder, ref S[804]), N.fireAt, ref S[805], pos_219, r_220))) { _ = (hit_224 = true);
}
if (J.T(J.M(J.Get(G_223, N.cisles, ref S[806]), N.fireAt, ref S[807], pos_219, r_220))) { _ = (hit_224 = true);
}
{ Arr t92 = J.It(J.Get(G_223, N.extras, ref S[808])); for (int it92 = 0; it92 < t92.n; it92++) { Val m_227 = t92.a[it92];
{ if (J.T(J.M(m_227, N.fireAt, ref S[809], pos_219, r_220))) { _ = (hit_224 = true);
}
} } }
if (J.T(J.M(J.Get(G_223, N.home, ref S[810]), N.fireAt, ref S[811], pos_219, r_220))) { _ = (hit_224 = true);
}
_ = J.Set(self, N.hitKind, ref S[812], "fire");
if (J.T(dmg_221)) { { Arr t93 = J.It(J.Get(G_223, N.gloomlings, ref S[813])); for (int it93 = 0; it93 < t93.n; it93++) { Val g_228 = t93.a[it93];
{ if (((!J.T(J.Get(g_228, N.dead, ref S[814])) && (Lib.Hypot((J.Xn(J.Get(g_228, N.pos, ref S[822]), ref S[823]) - J.Xn(pos_219, ref S[824])), (J.Zn(J.Get(g_228, N.pos, ref S[825]), ref S[826]) - J.Zn(pos_219, ref S[827]))) < J.N(J.Add(J.Add(r_220, (Val)(0.3d)), (Val)((J.T(out double t95, J.Gn(g_228, N.girth, ref S[828])) ? t95 : 0.6d)))))) && (Math.Abs((J.N(J.Add(J.Y(J.Get(g_228, N.pos, ref S[834]), ref S[835]), (J.T(out Val t98, J.Get(g_228, N.mid, ref S[836])) ? t98 : (Val)(0.8d)))) - J.Yn(pos_219, ref S[837]))) < J.N(J.Add(J.Add(r_220, (Val)(0.6d)), (J.T(out Val t99, J.Get(g_228, N.mid, ref S[838])) ? t99 : (Val)(0.8d))))))) { if (J.T(J.M(g_228, N.damage, ref S[839], dmg_221, pos_219, G_223, (J.T(heavy_222) ? 9d : 5d), heavy_222))) { _ = J.M(g_228, N.ignite, ref S[840], G_223);
}
_ = (hit_224 = true);
}
} } }
}
_ = J.Set(self, N.hitKind, ref S[841], Val.Null);
return (Val)(hit_224);
}
public static Val Spells_25_sideHit(Val self, Val b_229) { Val G_230 = J.Get(self, N.G, ref S[842]);
Val best_231 = Val.Null;
double bd_232 = 14d;
{ Arr t100 = J.It(J.Get(G_230, N.gloomlings, ref S[843])); for (int it100 = 0; it100 < t100.n; it100++) { Val g_233 = t100.a[it100];
{ if ((J.T(J.Get(g_233, N.dead, ref S[844])) || (J.T(J.Get(g_233, N.boss, ref S[845])) && !J.Eq(J.Get(g_233, N.state, ref S[846]), (Val)("exposed"))))) { continue;
}
double dx_234 = (J.Xn(J.Get(g_233, N.pos, ref S[847]), ref S[848]) - J.Xn(J.Get(b_229, N.pos, ref S[849]), ref S[850]));
double dz_235 = (J.Zn(J.Get(g_233, N.pos, ref S[851]), ref S[852]) - J.Zn(J.Get(b_229, N.pos, ref S[853]), ref S[854]));
double d_236 = Lib.Hypot(dx_234, dz_235);
if (((d_236 < bd_232) && (((dx_234 * J.Xn(J.Get(b_229, N.vel, ref S[859]), ref S[860])) + (dz_235 * J.Zn(J.Get(b_229, N.vel, ref S[861]), ref S[862]))) > 0d))) { _ = (bd_232 = d_236);
_ = (best_231 = g_233);
}
} } }
if (J.T(best_231)) { double sp_237 = J.N(J.M(J.Get(b_229, N.vel, ref S[863]), N.length, ref S[864]));
_ = J.M(J.M(J.M(v3_13, N.set, ref S[865], (J.Xn(J.Get(best_231, N.pos, ref S[866]), ref S[867]) - J.Xn(J.Get(b_229, N.pos, ref S[868]), ref S[869])), ((J.Yn(J.Get(best_231, N.pos, ref S[870]), ref S[871]) + 0.8d) - J.Yn(J.Get(b_229, N.pos, ref S[872]), ref S[873])), (J.Zn(J.Get(best_231, N.pos, ref S[874]), ref S[875]) - J.Zn(J.Get(b_229, N.pos, ref S[876]), ref S[877]))), N.normalize, ref S[878]), N.multiplyScalar, ref S[879], sp_237);
_ = J.M(J.M(J.Get(b_229, N.vel, ref S[880]), N.lerp, ref S[881], v3_13, 0.18d), N.setLength, ref S[882], sp_237);
}
{ Arr t101 = J.It(J.Get(G_230, N.gloomlings, ref S[883])); for (int it101 = 0; it101 < t101.n; it101++) { Val g_238 = t101.a[it101];
{ if (((!J.T(J.Get(g_238, N.dead, ref S[884])) && (Lib.Hypot((J.Xn(J.Get(g_238, N.pos, ref S[894]), ref S[895]) - J.Xn(J.Get(b_229, N.pos, ref S[896]), ref S[897])), (J.Zn(J.Get(g_238, N.pos, ref S[898]), ref S[899]) - J.Zn(J.Get(b_229, N.pos, ref S[900]), ref S[901]))) < (0.7d + (J.T(out double t103, J.Gn(g_238, N.girth, ref S[902])) ? t103 : 0.6d)))) && (Math.Abs((J.N(J.Add(J.Y(J.Get(g_238, N.pos, ref S[909]), ref S[910]), (J.T(out Val t106, J.Get(g_238, N.mid, ref S[911])) ? t106 : (Val)(0.8d)))) - J.Yn(J.Get(b_229, N.pos, ref S[912]), ref S[913]))) < J.N(J.Add((Val)(0.8d), (J.T(out Val t107, J.Get(g_238, N.mid, ref S[914])) ? t107 : (Val)(0.8d))))))) { _ = J.Set(self, N.hitKind, ref S[915], "fire");
if (J.T(J.M(g_238, N.damage, ref S[916], 1d, J.Get(b_229, N.pos, ref S[917]), G_230, 5d))) { _ = J.M(g_238, N.ignite, ref S[918], G_230);
}
_ = J.Set(self, N.hitKind, ref S[919], Val.Null);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Spells_25_update(Val self, Val dt_239) { Val G_240 = J.Get(self, N.G, ref S[920]);
Val pl_241 = J.Get(G_240, N.player, ref S[921]);
{ Arr t108 = J.Walk(J.Get(self, N.cd, ref S[922])); for (int it108 = 0; it108 < t108.n; it108++) { string k_242 = J.S(t108.a[it108]);
{ _ = J.SetK(J.Get(self, N.cd, ref S[928]), k_242, Lib.Max(0d, (J.N(J.GetK(J.Get(self, N.cd, ref S[924]), k_242)) - (((J.N(dt_239) * (J.NN(out Val t110, J.Get(G_240, N.cdRate, ref S[925])) ? J.N(t110) : 1d)) * ((k_242 == "combo") ? (J.NN(out Val t111, J.Get(G_240, N.comboRate, ref S[926])) ? J.N(t111) : 1d) : 1d)) * (((k_242 == "tide") && J.T(J.Get(G_240, N.gourd, ref S[927]))) ? 2d : 1d)))));
} } }
{ double i_243 = (J.Len(J.Get(self, N.splashes, ref S[929])) - 1d);
for (; (i_243 >= 0d); i_243--) { { Val b_244 = default(Val);
b_244 = J.At(J.Get(self, N.splashes, ref S[930]), i_243);
_ = J.Set(b_244, N.life, ref S[932], (J.Gn(b_244, N.life, ref S[931]) - J.N(dt_239)));
_ = J.Set(J.Tmp(out Val t112, J.Get(b_244, N.vel, ref S[933])), N.y, ref S[935], (J.Yn(t112, ref S[934]) - (26d * J.N(dt_239))));
_ = J.M(J.Get(b_244, N.pos, ref S[936]), N.addScaledVector, ref S[937], J.Get(b_244, N.vel, ref S[938]), dt_239);
_ = J.M(J.Get(J.Get(b_244, N.spr, ref S[939]), N.position, ref S[940]), N.copy, ref S[941], J.Get(b_244, N.pos, ref S[942]));
_ = M_fx.spawn_19(J.Get(b_244, N.pos, ref S[943]), J.O(L6, ((Lib.Random() - 0.5d) * 1.5d), Lib.Random(), ((Lib.Random() - 0.5d) * 1.5d)), J.O(L23, 9422079d, 0.4d, 0.4d, 6d));
Val fy_245 = (Val)(M_world.groundAt_145(J.Xn(J.Get(b_244, N.pos, ref S[944]), ref S[945]), J.Zn(J.Get(b_244, N.pos, ref S[946]), ref S[947]), (J.Yn(J.Get(b_244, N.pos, ref S[948]), ref S[949]) + 2.5d)));
if ((J.Yn(J.Get(b_244, N.vel, ref S[952]), ref S[953]) < 0d)) { { Arr t113 = J.It(J.Get(G_240, N.platforms, ref S[954])); for (int it113 = 0; it113 < t113.n; it113++) { Val p_248 = t113.a[it113];
{ if (((((J.T(J.Get(p_248, N.solid, ref S[955])) && (J.Gn(p_248, N.r, ref S[957]) >= 3.5d)) && J.Gt(J.Get(p_248, N.top, ref S[959]), fy_245)) && (J.N(J.Get(p_248, N.top, ref S[965])) <= ((J.Yn(J.Get(b_244, N.pos, ref S[966]), ref S[967]) - (J.Yn(J.Get(b_244, N.vel, ref S[968]), ref S[969]) * J.N(dt_239))) + 0.2d))) && (Lib.Hypot((J.Xn(J.Get(b_244, N.pos, ref S[977]), ref S[978]) - J.Xn(p_248, ref S[979])), (J.Zn(J.Get(b_244, N.pos, ref S[980]), ref S[981]) - J.Zn(p_248, ref S[982]))) < J.Gn(p_248, N.r, ref S[983])))) { _ = (fy_245 = J.Get(p_248, N.top, ref S[984]));
}
} } }
}
bool floor_246 = (J.Yn(J.Get(b_244, N.pos, ref S[987]), ref S[988]) < J.N(J.Add(fy_245, (Val)(0.15d))));
bool hit_247 = ((floor_246 || (J.Gn(b_244, N.life, ref S[990]) <= 0d)) || (J.Yn(J.Get(b_244, N.pos, ref S[993]), ref S[994]) < (-40d)));
if (!hit_247) { { Arr t114 = J.It(J.Get(G_240, N.wells, ref S[995])); for (int it114 = 0; it114 < t114.n; it114++) { Val sp_249 = t114.a[it114];
{ if ((J.N(J.M(J.Get(sp_249, N.top, ref S[999]), N.distanceTo, ref S[1000], J.Get(b_244, N.pos, ref S[1001]))) < 1.7d)) { _ = (hit_247 = true);
}
} } }
{ Arr t115 = J.It(J.Get(J.Get(G_240, N.quests, ref S[1002]), N.charges, ref S[1003])); for (int it115 = 0; it115 < t115.n; it115++) { Val c_250 = t115.a[it115];
{ if ((!J.Eq(J.Get(c_250, N.kind, ref S[1004]), (Val)("wind")) && (J.N(J.M(J.Get(c_250, N.top, ref S[1008]), N.distanceTo, ref S[1009], J.Get(b_244, N.pos, ref S[1010]))) < 1.7d))) { _ = (hit_247 = true);
}
} } }
if (((((J.T(J.M(J.Get(G_240, N.quests, ref S[1011]), N.solidHit, ref S[1012], J.Get(b_244, N.pos, ref S[1013]))) || J.T(J.M(J.Get(G_240, N.wonders, ref S[1014]), N.solidHit, ref S[1015], J.Get(b_244, N.pos, ref S[1016])))) || J.T(J.M(J.Get(G_240, N.cinder, ref S[1017]), N.solidHit, ref S[1018], J.Get(b_244, N.pos, ref S[1019])))) || J.T(J.M(J.Get(G_240, N.cisles, ref S[1020]), N.solidHit, ref S[1021], J.Get(b_244, N.pos, ref S[1022])))) || J.T(J.M(J.Get(G_240, N.extras, ref S[1023]), N.some, ref S[1024], J.F1((_21, m_251) => J.M(m_251, N.solidHit, ref S[1025], J.Get(b_244, N.pos, ref S[1026]))))))) { _ = (hit_247 = true);
}
{ Arr t116 = J.It(J.Get(J.Get(G_240, N.quests, ref S[1027]), N.nests, ref S[1028])); for (int it116 = 0; it116 < t116.n; it116++) { Val n_252 = t116.a[it116];
{ if ((!J.T(J.Get(n_252, N.dead, ref S[1029])) && (J.N(J.M(J.Get(n_252, N.top, ref S[1033]), N.distanceTo, ref S[1034], J.Get(b_244, N.pos, ref S[1035]))) < 2.2d))) { _ = (hit_247 = true);
}
} } }
{ Arr t117 = J.It(J.Get(G_240, N.seeds, ref S[1036])); for (int it117 = 0; it117 < t117.n; it117++) { Val sd_253 = t117.a[it117];
{ if ((!J.T(J.Get(sd_253, N.grown, ref S[1037])) && (J.N(J.M(J.Get(sd_253, N.pos, ref S[1041]), N.distanceTo, ref S[1042], J.Get(b_244, N.pos, ref S[1043]))) < 1.6d))) { _ = (hit_247 = true);
}
} } }
{ Arr t118 = J.It(J.Get(G_240, N.gloomlings, ref S[1044])); for (int it118 = 0; it118 < t118.n; it118++) { Val g_254 = t118.a[it118];
{ if (((!J.T(J.Get(g_254, N.dead, ref S[1045])) && (Lib.Hypot((J.Xn(J.Get(g_254, N.pos, ref S[1054]), ref S[1055]) - J.Xn(J.Get(b_244, N.pos, ref S[1056]), ref S[1057])), (J.Zn(J.Get(g_254, N.pos, ref S[1058]), ref S[1059]) - J.Zn(J.Get(b_244, N.pos, ref S[1060]), ref S[1061]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_254, N.pos, ref S[1066]), ref S[1067]) + 0.8d) - J.Yn(J.Get(b_244, N.pos, ref S[1068]), ref S[1069]))) < 1.4d))) { _ = (hit_247 = true);
}
} } }
}
if ((((hit_247 && floor_246) && (J.N(J.Get(b_244, N.bounce, ref S[1071])) > 0d)) && (J.Gn(b_244, N.life, ref S[1073]) > 0d))) { _ = (J.N(J.Set(b_244, N.bounce, ref S[1075], J.N(J.Get(b_244, N.bounce, ref S[1074])) - 1d)) + 1d);
_ = J.M(self, N.waterAt, ref S[1076], J.Get(b_244, N.pos, ref S[1077]), J.Get(b_244, N.r, ref S[1078]));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.Get(b_244, N.pos, ref S[1079]), J.O(L24, 20d, 9422079d, 5d, 0.5d, 0.4d, 3d, 16d));
_ = J.Set(J.Get(b_244, N.pos, ref S[1081]), N.y, ref S[1082], J.Add(fy_245, (Val)(0.2d)));
_ = J.Set(J.Get(b_244, N.vel, ref S[1084]), N.y, ref S[1085], 9d);
_ = J.Set(J.Tmp(out Val t121, J.Get(b_244, N.vel, ref S[1086])), N.x, ref S[1088], (J.Xn(t121, ref S[1087]) * 0.6d));
_ = J.Set(J.Tmp(out Val t122, J.Get(b_244, N.vel, ref S[1089])), N.z, ref S[1091], (J.Zn(t122, ref S[1090]) * 0.6d));
continue;
}
if (hit_247) { _ = J.M(self, N.waterAt, ref S[1092], J.Get(b_244, N.pos, ref S[1093]), (J.T(out double t123, J.Gn(b_244, N.r, ref S[1094])) ? t123 : 3d));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.Get(b_244, N.pos, ref S[1095]), J.O(L24, 26d, 9422079d, 6d, 0.6d, 0.45d, 3d, 16d));
_ = J.M(J.Get(G_240, N.scene, ref S[1096]), N.remove, ref S[1097], J.Get(b_244, N.spr, ref S[1098]));
_ = J.M(J.Get(self, N.splashes, ref S[1099]), N.splice, ref S[1100], i_243, 1d);
}
} } }
{ double i_255 = (J.Len(J.Get(self, N.geysers, ref S[1101])) - 1d);
for (; (i_255 >= 0d); i_255--) { { Val g_256 = J.At(J.Get(self, N.geysers, ref S[1102]), i_255);
_ = J.Set(g_256, N.t, ref S[1104], J.Add(J.Get(g_256, N.t, ref S[1103]), dt_239));
{ double k_257 = 0d;
for (; (k_257 < 8d); k_257++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1105], (J.Xn(J.Get(g_256, N.pos, ref S[1106]), ref S[1107]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(g_256, N.pos, ref S[1108]), ref S[1109]) + (Lib.Random() * 2d)), (J.Zn(J.Get(g_256, N.pos, ref S[1110]), ref S[1111]) + ((Lib.Random() - 0.5d) * 1.6d))), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (14d + (Lib.Random() * 12d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L7, ((Lib.Random() < 0.7d) ? 15398655d : 10473727d), 0.9d, 0.9d, 1.2d));
} } }
if ((J.N(J.Get(g_256, N.t, ref S[1113])) > 0.9d)) { _ = J.M(J.Get(self, N.geysers, ref S[1114]), N.splice, ref S[1115], i_255, 1d);
}
} } }
if (J.T(J.Get(self, N.frost, ref S[1116]))) { Val fr_258 = J.Get(self, N.frost, ref S[1117]);
_ = J.Set(fr_258, N.t, ref S[1119], (J.N(J.Get(fr_258, N.t, ref S[1118])) - J.N(dt_239)));
if ((J.T(J.Get(pl_241, N.grounded, ref S[1120])) && !(J.T(J.Get(pl_241, N.standingOn, ref S[1121])) && J.T(J.Get(J.Get(pl_241, N.standingOn, ref S[1122]), N.ice, ref S[1123]))))) { _ = J.Set(fr_258, N.y, ref S[1126], (J.Yn(J.Get(pl_241, N.pos, ref S[1124]), ref S[1125]) - 0.02d));
}
if (((Lib.Hypot((J.Xn(J.Get(pl_241, N.pos, ref S[1133]), ref S[1134]) - J.Gn(fr_258, N.lx, ref S[1135])), (J.Zn(J.Get(pl_241, N.pos, ref S[1136]), ref S[1137]) - J.N(J.Get(fr_258, N.lz, ref S[1138])))) > 1.15d) && (J.Yn(J.Get(pl_241, N.pos, ref S[1142]), ref S[1143]) > (J.Yn(fr_258, ref S[1144]) - 1.2d)))) { Val f_259 = J.M(pl_241, N.facing, ref S[1145]);
double x_260 = (J.Xn(J.Get(pl_241, N.pos, ref S[1146]), ref S[1147]) + (J.Xn(f_259, ref S[1148]) * 0.7d));
double z_261 = (J.Zn(J.Get(pl_241, N.pos, ref S[1149]), ref S[1150]) + (J.Zn(f_259, ref S[1151]) * 0.7d));
_ = J.Set(fr_258, N.lx, ref S[1154], J.X(J.Get(pl_241, N.pos, ref S[1152]), ref S[1153]));
_ = J.Set(fr_258, N.lz, ref S[1157], J.Z(J.Get(pl_241, N.pos, ref S[1155]), ref S[1156]));
Val mesh_262 = (Val)new Three.Mesh(J.Get(self, N.iceGeo, ref S[1158]), J.Get(self, N.iceMat, ref S[1159]));
_ = J.M(J.Get(mesh_262, N.position, ref S[1160]), N.set, ref S[1161], x_260, J.Y(fr_258, ref S[1162]), z_261);
_ = J.Set(J.Get(mesh_262, N.rotation, ref S[1164]), N.y, ref S[1165], (Lib.Random() * 6d));
_ = J.Set(mesh_262, N.receiveShadow, ref S[1166], true);
_ = J.M(J.Get(G_240, N.scene, ref S[1167]), N.add, ref S[1168], mesh_262);
Val pf_263 = J.O(L25, x_260, z_261, 1.95d, J.Y(fr_258, ref S[1169]), (J.Yn(fr_258, ref S[1170]) - 0.5d), true, true, 7d, mesh_262);
_ = J.M(J.Get(G_240, N.platforms, ref S[1171]), N.push, ref S[1172], pf_263);
_ = J.M(J.Get(self, N.ices, ref S[1173]), N.push, ref S[1174], pf_263);
{ double k_264 = 0d;
for (; (k_264 < 4d); k_264++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1175], (x_260 + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(fr_258, ref S[1176]) + 0.2d), (z_261 + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, 1.5d, 0d), J.O(L26, 14677759d, 0.6d, 0.25d));
} } }
}
if ((J.N(J.Get(fr_258, N.t, ref S[1178])) <= 0d)) { _ = J.Set(self, N.frost, ref S[1179], Val.Null);
}
}
{ double i_265 = (J.Len(J.Get(self, N.ices, ref S[1180])) - 1d);
for (; (i_265 >= 0d); i_265--) { { Val c_266 = J.At(J.Get(self, N.ices, ref S[1181]), i_265);
_ = J.Set(c_266, N.life, ref S[1183], (J.Gn(c_266, N.life, ref S[1182]) - J.N(dt_239)));
if ((J.Gn(c_266, N.life, ref S[1185]) < 0.6d)) { _ = J.M(J.Get(J.Get(c_266, N.mesh, ref S[1186]), N.scale, ref S[1187]), N.setScalar, ref S[1188], Lib.Max(0.01d, (J.Gn(c_266, N.life, ref S[1189]) / 0.6d)));
}
if ((J.Gn(c_266, N.life, ref S[1191]) <= 0d)) { _ = J.Set(c_266, N.solid, ref S[1192], false);
_ = J.M(J.Get(G_240, N.scene, ref S[1193]), N.remove, ref S[1194], J.Get(c_266, N.mesh, ref S[1195]));
_ = J.M(J.Get(G_240, N.platforms, ref S[1196]), N.splice, ref S[1197], J.M(J.Get(G_240, N.platforms, ref S[1198]), N.indexOf, ref S[1199], c_266), 1d);
_ = J.M(J.Get(self, N.ices, ref S[1200]), N.splice, ref S[1201], i_265, 1d);
}
} } }
if (J.T(J.Get(self, N.bloom, ref S[1202]))) { Val b_267 = J.Get(self, N.bloom, ref S[1203]);
_ = J.Set(b_267, N.t, ref S[1205], J.Add(J.Get(b_267, N.t, ref S[1204]), dt_239));
_ = J.Set(b_267, N.life, ref S[1207], (J.Gn(b_267, N.life, ref S[1206]) - J.N(dt_239)));
double e_268 = (1d - Lib.Pow((1d - Lib.Min(1d, (J.N(J.Get(b_267, N.t, ref S[1208])) / 0.7d))), 3d));
_ = J.Set(J.Get(J.Get(b_267, N.grp, ref S[1211]), N.scale, ref S[1212]), N.y, ref S[1213], Lib.Max(0.01d, e_268));
{ Arr t126 = J.It(J.Get(b_267, N.leaves, ref S[1214])); for (int it126 = 0; it126 < t126.n; it126++) { Val l_269 = t126.a[it126];
{ _ = J.Set(l_269, N.top, ref S[1217], J.Add(J.Get(b_267, N.gy, ref S[1215]), (Val)((J.N(J.Get(l_269, N.h, ref S[1216])) * e_268))));
_ = J.Set(l_269, N.bottom, ref S[1219], (J.N(J.Get(l_269, N.top, ref S[1218])) - 0.4d));
} } }
if ((J.Gn(b_267, N.life, ref S[1221]) < 1.5d)) { _ = J.Set(J.Get(J.Get(b_267, N.grp, ref S[1225]), N.rotation, ref S[1226]), N.z, ref S[1227], (Lib.Sin((J.Gn(b_267, N.life, ref S[1224]) * 30d)) * 0.01d));
}
if ((J.Gn(b_267, N.life, ref S[1229]) <= 0d)) { _ = J.M(self, N.endBloom, ref S[1230]);
}
}
{ double i_270 = (J.Len(J.Get(self, N.bolts, ref S[1231])) - 1d);
for (; (i_270 >= 0d); i_270--) { { Val b_271 = J.At(J.Get(self, N.bolts, ref S[1232]), i_270);
_ = J.Set(b_271, N.life, ref S[1234], (J.Gn(b_271, N.life, ref S[1233]) - J.N(dt_239)));
_ = J.M(J.Get(b_271, N.pos, ref S[1235]), N.addScaledVector, ref S[1236], J.Get(b_271, N.vel, ref S[1237]), dt_239);
_ = J.M(J.Get(J.Get(b_271, N.spr, ref S[1238]), N.position, ref S[1239]), N.copy, ref S[1240], J.Get(b_271, N.pos, ref S[1241]));
_ = J.M(J.Get(J.Get(b_271, N.spr, ref S[1242]), N.scale, ref S[1243]), N.setScalar, ref S[1244], (1.6d + (Lib.Random() * 0.5d)));
{ double k_274 = 0d;
for (; (k_274 < 2d); k_274++) { { _ = M_fx.spawn_19(J.Get(b_271, N.pos, ref S[1245]), J.O(L6, ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d)), J.O(L26, (J.T(k_274) ? 16765040d : 16742954d), 0.35d, 0.4d));
} } }
Val hit_272 = (J.T(J.Get(b_271, N.side, ref S[1246])) ? J.M(self, N.sideHit, ref S[1247], b_271) : J.M(self, N.fireAt, ref S[1248], J.Get(b_271, N.pos, ref S[1249]), 0.5d, 1d));
bool ground_273 = (J.Yn(J.Get(b_271, N.pos, ref S[1258]), ref S[1259]) < (M_world.groundAt_145(J.Xn(J.Get(b_271, N.pos, ref S[1260]), ref S[1261]), J.Zn(J.Get(b_271, N.pos, ref S[1262]), ref S[1263]), (J.Yn(J.Get(b_271, N.pos, ref S[1264]), ref S[1265]) + 3d)) + 0.1d));
if (((J.T(hit_272) || ground_273) || (J.Gn(b_271, N.life, ref S[1267]) <= 0d))) { _ = M_fx.burst_22(J.Get(b_271, N.pos, ref S[1268]), J.O(L2, 16d, 16752704d, 5d, 0.45d, 0.45d));
if (((!J.T(J.Get(b_271, N.side, ref S[1269])) && (J.T(hit_272) || ground_273)) && J.T((J.NN(out Val t128, J.Get(G_240, N.charms, ref S[1270])) ? J.M(t128, N.on, ref S[1271], "slag") : default(Val))))) { _ = J.M(self, N.fireAt, ref S[1272], J.Get(b_271, N.pos, ref S[1273]), 2.6d, 1d);
_ = M_fx.burst_22(J.Get(b_271, N.pos, ref S[1274]), J.O(L3, 40d, 16738848d, 9d, 0.6d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
}
_ = J.M(J.Get(G_240, N.scene, ref S[1275]), N.remove, ref S[1276], J.Get(b_271, N.spr, ref S[1277]));
_ = J.M(J.Get(self, N.bolts, ref S[1278]), N.splice, ref S[1279], i_270, 1d);
}
} } }
{ double i_275 = (J.Len(J.Get(self, N.pillars, ref S[1280])) - 1d);
for (; (i_275 >= 0d); i_275--) { { Val p_276 = J.At(J.Get(self, N.pillars, ref S[1281]), i_275);
if (J.T(J.Get(p_276, N.rising, ref S[1282]))) { _ = J.Set(p_276, N.top, ref S[1286], Lib.Min(J.N(J.Get(p_276, N.target, ref S[1283])), J.N(J.Add(J.Get(p_276, N.top, ref S[1284]), (Val)((J.N(J.Get(p_276, N.vy, ref S[1285])) * J.N(dt_239)))))));
if (J.Ge(J.Get(p_276, N.top, ref S[1289]), J.Get(p_276, N.target, ref S[1290]))) { _ = J.Set(p_276, N.rising, ref S[1291], false);
_ = J.Set(p_276, N.vy, ref S[1292], 0d);
if (J.Eq(J.Get(pl_241, N.standingOn, ref S[1293]), p_276)) { _ = J.Set(J.Get(pl_241, N.vel, ref S[1295]), N.y, ref S[1296], 10.5d);
_ = J.Set(pl_241, N.grounded, ref S[1297], false);
_ = J.Set(pl_241, N.standingOn, ref S[1298], Val.Null);
_ = J.Set(pl_241, N.launched, ref S[1299], true);
_ = J.Set(pl_241, N.coyote, ref S[1300], 0.12d);
}
}
}
_ = J.Set(p_276, N.life, ref S[1302], (J.Gn(p_276, N.life, ref S[1301]) - J.N(dt_239)));
if ((J.Gn(p_276, N.life, ref S[1304]) < 1d)) { _ = J.Set(J.Get(J.Get(p_276, N.mesh, ref S[1308]), N.position, ref S[1309]), N.x, ref S[1310], (J.Xn(p_276, ref S[1307]) + ((Lib.Random() - 0.5d) * 0.08d)));
}
if ((J.Gn(p_276, N.life, ref S[1312]) <= 0d)) { _ = J.Set(p_276, N.solid, ref S[1313], false);
_ = J.Set(p_276, N.top, ref S[1315], (J.N(J.Get(p_276, N.top, ref S[1314])) - (14d * J.N(dt_239))));
if ((J.N(J.Get(p_276, N.top, ref S[1318])) < (J.N(J.Get(p_276, N.@base, ref S[1319])) - 1d))) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1320], J.X(p_276, ref S[1321]), J.Add(J.Get(p_276, N.@base, ref S[1322]), (Val)(0.3d)), J.Z(p_276, ref S[1323])), J.O(L8, 18d, 14272936d, 4d, 0.6d, 0.5d, true));
_ = J.M(J.Get(G_240, N.scene, ref S[1324]), N.remove, ref S[1325], J.Get(p_276, N.mesh, ref S[1326]));
_ = J.M(J.Get(G_240, N.platforms, ref S[1327]), N.splice, ref S[1328], J.M(J.Get(G_240, N.platforms, ref S[1329]), N.indexOf, ref S[1330], p_276), 1d);
_ = J.M(J.Get(self, N.pillars, ref S[1331]), N.splice, ref S[1332], i_275, 1d);
continue;
}
}
_ = J.Set(J.Get(J.Get(p_276, N.mesh, ref S[1336]), N.position, ref S[1337]), N.y, ref S[1338], J.Get(p_276, N.top, ref S[1335]));
} } }
{ double i_277 = (J.Len(J.Get(self, N.stones, ref S[1339])) - 1d);
for (; (i_277 >= 0d); i_277--) { { Val s_278 = J.At(J.Get(self, N.stones, ref S[1340]), i_277);
_ = J.Set(s_278, N.life, ref S[1342], (J.Gn(s_278, N.life, ref S[1341]) - J.N(dt_239)));
if (J.Eq(J.Get(pl_241, N.standingOn, ref S[1343]), s_278)) { Val f_279 = J.M(pl_241, N.facing, ref S[1344]);
_ = J.Set(s_278, N.vx, ref S[1348], J.Add(J.Get(s_278, N.vx, ref S[1345]), (Val)((((J.Xn(f_279, ref S[1346]) * 8.5d) - J.N(J.Get(s_278, N.vx, ref S[1347]))) * Lib.Min(1d, (J.N(dt_239) * 2.5d))))));
_ = J.Set(s_278, N.vz, ref S[1352], (J.Gn(s_278, N.vz, ref S[1349]) + (((J.Zn(f_279, ref S[1350]) * 8.5d) - J.Gn(s_278, N.vz, ref S[1351])) * Lib.Min(1d, (J.N(dt_239) * 2.5d)))));
}
_ = J.Set(s_278, N.x, ref S[1355], (J.Xn(s_278, ref S[1353]) + (J.N(J.Get(s_278, N.vx, ref S[1354])) * J.N(dt_239))));
_ = J.Set(s_278, N.z, ref S[1358], (J.Zn(s_278, ref S[1356]) + (J.Gn(s_278, N.vz, ref S[1357]) * J.N(dt_239))));
_ = J.Set(s_278, N.top, ref S[1361], J.Add(J.Get(s_278, N.top, ref S[1359]), (Val)((J.N(J.Get(s_278, N.vy, ref S[1360])) * J.N(dt_239)))));
_ = J.Set(s_278, N.bottom, ref S[1363], (J.N(J.Get(s_278, N.top, ref S[1362])) - 1.2d));
_ = J.M(J.Get(J.Get(s_278, N.mesh, ref S[1364]), N.position, ref S[1365]), N.set, ref S[1366], J.X(s_278, ref S[1367]), J.Get(s_278, N.top, ref S[1368]), J.Z(s_278, ref S[1369]));
_ = J.Set(J.Tmp(out Val t132, J.Get(J.Get(s_278, N.mesh, ref S[1370]), N.rotation, ref S[1371])), N.y, ref S[1373], (J.Yn(t132, ref S[1372]) + (J.N(dt_239) * 0.8d)));
if ((Lib.Random() < (J.N(dt_239) * 30d))) { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1374], (J.Xn(s_278, ref S[1375]) + ((Lib.Random() - 0.5d) * 3d)), (J.N(J.Get(s_278, N.top, ref S[1376])) - 0.8d), (J.Zn(s_278, ref S[1377]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, (-2d), 0d), J.O(L26, 10481663d, 0.6d, 0.35d));
}
if ((J.Gn(s_278, N.life, ref S[1379]) < 1.2d)) { _ = J.Set(J.Tmp(out Val t133, J.Get(J.Get(s_278, N.mesh, ref S[1380]), N.position, ref S[1381])), N.x, ref S[1383], (J.Xn(t133, ref S[1382]) + ((Lib.Random() - 0.5d) * 0.1d)));
}
if ((J.Gn(s_278, N.life, ref S[1385]) <= 0d)) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1386], J.X(s_278, ref S[1387]), J.Get(s_278, N.top, ref S[1388]), J.Z(s_278, ref S[1389])), J.O(L2, 24d, 12572880d, 5d, 0.6d, 0.5d));
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = J.M(J.Get(G_240, N.scene, ref S[1390]), N.remove, ref S[1391], J.Get(s_278, N.mesh, ref S[1392]));
_ = J.M(J.Get(G_240, N.platforms, ref S[1393]), N.splice, ref S[1394], J.M(J.Get(G_240, N.platforms, ref S[1395]), N.indexOf, ref S[1396], s_278), 1d);
_ = J.M(J.Get(self, N.stones, ref S[1397]), N.splice, ref S[1398], i_277, 1d);
}
} } }
{ double i_280 = (J.Len(J.Get(self, N.whirls, ref S[1399])) - 1d);
for (; (i_280 >= 0d); i_280--) { { Val w_281 = J.At(J.Get(self, N.whirls, ref S[1400]), i_280);
_ = J.Set(w_281, N.life, ref S[1402], (J.Gn(w_281, N.life, ref S[1401]) - J.N(dt_239)));
_ = J.Set(w_281, N.t, ref S[1404], J.Add(J.Get(w_281, N.t, ref S[1403]), dt_239));
_ = J.Set(w_281, N.tick, ref S[1406], (J.N(J.Get(w_281, N.tick, ref S[1405])) - J.N(dt_239)));
_ = J.M(J.Get(w_281, N.pos, ref S[1407]), N.addScaledVector, ref S[1408], J.Get(w_281, N.drift, ref S[1409]), dt_239);
_ = J.M(J.Get(w_281, N.drift, ref S[1410]), N.multiplyScalar, ref S[1411], Lib.Max(0d, (1d - (J.N(dt_239) * 0.6d))));
double gy_282 = M_world.groundAt_145(J.Xn(J.Get(w_281, N.pos, ref S[1412]), ref S[1413]), J.Zn(J.Get(w_281, N.pos, ref S[1414]), ref S[1415]), (J.Yn(J.Get(w_281, N.pos, ref S[1416]), ref S[1417]) + 3d));
if ((gy_282 > (-100000000d))) { _ = J.Set(J.Get(w_281, N.pos, ref S[1419]), N.y, ref S[1420], gy_282);
}
double str_283 = Lib.Min(Lib.Min(1d, J.Gn(w_281, N.life, ref S[1421])), (J.N(J.Get(w_281, N.t, ref S[1422])) * 3d));
{ double k_287 = 0d;
for (; (k_287 < 7d); k_287++) { { double h_288 = (Lib.Random() * 15d);
double a_289 = (((J.N(J.Get(w_281, N.t, ref S[1423])) * 9d) + (h_288 * 0.9d)) + k_287);
double r_290 = ((0.8d + (h_288 * 0.16d)) * str_283);
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1424], (J.Xn(J.Get(w_281, N.pos, ref S[1425]), ref S[1426]) + (Lib.Cos(a_289) * r_290)), (J.Yn(J.Get(w_281, N.pos, ref S[1427]), ref S[1428]) + h_288), (J.Zn(J.Get(w_281, N.pos, ref S[1429]), ref S[1430]) + (Lib.Sin(a_289) * r_290))), J.O(L6, ((-Lib.Sin(a_289)) * 5d), (6d + (Lib.Random() * 4d)), (Lib.Cos(a_289) * 5d)), J.O(L7, ((h_288 < 5d) ? 16738842d : ((Lib.Random() < 0.5d) ? 16760928d : 11071231d)), 0.6d, (0.75d * str_283), 0.8d));
} } }
double dx_284 = (J.Xn(J.Get(pl_241, N.pos, ref S[1431]), ref S[1432]) - J.Xn(J.Get(w_281, N.pos, ref S[1433]), ref S[1434]));
double dz_285 = (J.Zn(J.Get(pl_241, N.pos, ref S[1435]), ref S[1436]) - J.Zn(J.Get(w_281, N.pos, ref S[1437]), ref S[1438]));
double d_286 = Lib.Hypot(dx_284, dz_285);
if ((((d_286 < 3.4d) && (J.Yn(J.Get(pl_241, N.pos, ref S[1443]), ref S[1444]) > (J.Yn(J.Get(w_281, N.pos, ref S[1445]), ref S[1446]) - 1d))) && (J.Yn(J.Get(pl_241, N.pos, ref S[1451]), ref S[1452]) < (J.Yn(J.Get(w_281, N.pos, ref S[1453]), ref S[1454]) + 15d)))) { _ = J.Set(pl_241, N.lift, ref S[1456], Lib.Max(J.N(J.Get(pl_241, N.lift, ref S[1455])), (14d * str_283)));
if (J.T(J.Get(pl_241, N.grounded, ref S[1457]))) { _ = J.Set(J.Get(pl_241, N.vel, ref S[1459]), N.y, ref S[1460], 9d);
_ = J.Set(pl_241, N.grounded, ref S[1461], false);
}
_ = J.Set(pl_241, N.launched, ref S[1462], true);
}
if ((J.N(J.Get(w_281, N.tick, ref S[1464])) <= 0d)) { _ = J.Set(w_281, N.tick, ref S[1465], 0.45d);
_ = J.M(self, N.fireAt, ref S[1466], J.M(v3_13, N.set, ref S[1467], J.X(J.Get(w_281, N.pos, ref S[1468]), ref S[1469]), (J.Yn(J.Get(w_281, N.pos, ref S[1470]), ref S[1471]) + 1.5d), J.Z(J.Get(w_281, N.pos, ref S[1472]), ref S[1473])), 3.2d, 1d);
{ Arr t136 = J.It(J.Get(G_240, N.gloomlings, ref S[1474])); for (int it136 = 0; it136 < t136.n; it136++) { Val g_291 = t136.a[it136];
{ if ((J.T(J.Get(g_291, N.dead, ref S[1475])) || J.T(J.Get(g_291, N.air, ref S[1476])))) { continue;
}
double gx_292 = (J.Xn(J.Get(w_281, N.pos, ref S[1477]), ref S[1478]) - J.Xn(J.Get(g_291, N.pos, ref S[1479]), ref S[1480]));
double gz_293 = (J.Zn(J.Get(w_281, N.pos, ref S[1481]), ref S[1482]) - J.Zn(J.Get(g_291, N.pos, ref S[1483]), ref S[1484]));
double gd_294 = Lib.Hypot(gx_292, gz_293);
if (((gd_294 < 9d) && (gd_294 > 0.5d))) { _ = J.Set(J.Tmp(out Val t137, J.Get(g_291, N.pos, ref S[1485])), N.x, ref S[1487], (J.Xn(t137, ref S[1486]) + ((gx_292 / gd_294) * 0.9d)));
_ = J.Set(J.Tmp(out Val t138, J.Get(g_291, N.pos, ref S[1488])), N.z, ref S[1490], (J.Zn(t138, ref S[1489]) + ((gz_293 / gd_294) * 0.9d)));
}
} } }
}
if ((J.Gn(w_281, N.life, ref S[1492]) <= 0d)) { _ = J.M(J.Get(self, N.whirls, ref S[1493]), N.splice, ref S[1494], i_280, 1d);
}
} } }
{ double i_295 = (J.Len(J.Get(self, N.meteors, ref S[1495])) - 1d);
for (; (i_295 >= 0d); i_295--) { { Val m_296 = J.At(J.Get(self, N.meteors, ref S[1496]), i_295);
_ = J.Set(m_296, N.life, ref S[1498], (J.Gn(m_296, N.life, ref S[1497]) - J.N(dt_239)));
{ Val best_299 = Val.Null;
double bd_300 = 12d;
{ Arr t139 = J.It(J.Get(G_240, N.gloomlings, ref S[1499])); for (int it139 = 0; it139 < t139.n; it139++) { Val g_301 = t139.a[it139];
{ if ((J.T(J.Get(g_301, N.dead, ref S[1500])) || J.T(J.M(J.Get(m_296, N.hit, ref S[1501]), N.has, ref S[1502], g_301)))) { continue;
}
double dx_302 = (J.Xn(J.Get(g_301, N.pos, ref S[1503]), ref S[1504]) - J.Xn(J.Get(m_296, N.pos, ref S[1505]), ref S[1506]));
double dz_303 = (J.Zn(J.Get(g_301, N.pos, ref S[1507]), ref S[1508]) - J.Zn(J.Get(m_296, N.pos, ref S[1509]), ref S[1510]));
double d_304 = Lib.Hypot(dx_302, dz_303);
if (((d_304 < bd_300) && (((dx_302 * J.Xn(J.Get(m_296, N.dir, ref S[1515]), ref S[1516])) + (dz_303 * J.Zn(J.Get(m_296, N.dir, ref S[1517]), ref S[1518]))) > 0d))) { _ = (bd_300 = d_304);
_ = (best_299 = g_301);
}
} } }
if (J.T(best_299)) { double dx_305 = (J.Xn(J.Get(best_299, N.pos, ref S[1519]), ref S[1520]) - J.Xn(J.Get(m_296, N.pos, ref S[1521]), ref S[1522]));
double dz_306 = (J.Zn(J.Get(best_299, N.pos, ref S[1523]), ref S[1524]) - J.Zn(J.Get(m_296, N.pos, ref S[1525]), ref S[1526]));
double d_307 = (J.T(out double t140, Lib.Hypot(dx_305, dz_306)) ? t140 : 1d);
_ = J.Set(J.Tmp(out Val t141, J.Get(m_296, N.dir, ref S[1527])), N.x, ref S[1531], (J.Xn(t141, ref S[1528]) + (((dx_305 / d_307) - J.Xn(J.Get(m_296, N.dir, ref S[1529]), ref S[1530])) * Lib.Min(1d, (J.N(dt_239) * 4d)))));
_ = J.Set(J.Tmp(out Val t142, J.Get(m_296, N.dir, ref S[1532])), N.z, ref S[1536], (J.Zn(t142, ref S[1533]) + (((dz_306 / d_307) - J.Zn(J.Get(m_296, N.dir, ref S[1534]), ref S[1535])) * Lib.Min(1d, (J.N(dt_239) * 4d)))));
double l_308 = (J.T(out double t143, Lib.Hypot(J.Xn(J.Get(m_296, N.dir, ref S[1537]), ref S[1538]), J.Zn(J.Get(m_296, N.dir, ref S[1539]), ref S[1540]))) ? t143 : 1d);
_ = J.Set(J.Tmp(out Val t144, J.Get(m_296, N.dir, ref S[1541])), N.x, ref S[1543], (J.Xn(t144, ref S[1542]) / l_308));
_ = J.Set(J.Tmp(out Val t145, J.Get(m_296, N.dir, ref S[1544])), N.z, ref S[1546], (J.Zn(t145, ref S[1545]) / l_308));
}
}
_ = J.Set(J.Tmp(out Val t146, J.Get(m_296, N.pos, ref S[1547])), N.x, ref S[1552], (J.Xn(t146, ref S[1548]) + ((J.Xn(J.Get(m_296, N.dir, ref S[1549]), ref S[1550]) * J.Gn(m_296, N.speed, ref S[1551])) * J.N(dt_239))));
_ = J.Set(J.Tmp(out Val t147, J.Get(m_296, N.pos, ref S[1553])), N.z, ref S[1558], (J.Zn(t147, ref S[1554]) + ((J.Zn(J.Get(m_296, N.dir, ref S[1555]), ref S[1556]) * J.Gn(m_296, N.speed, ref S[1557])) * J.N(dt_239))));
_ = J.Set(m_296, N.vy, ref S[1560], (J.N(J.Get(m_296, N.vy, ref S[1559])) - (30d * J.N(dt_239))));
_ = J.Set(J.Tmp(out Val t148, J.Get(m_296, N.pos, ref S[1561])), N.y, ref S[1564], (J.Yn(t148, ref S[1562]) + (J.N(J.Get(m_296, N.vy, ref S[1563])) * J.N(dt_239))));
double gy_297 = M_world.groundAt_145(J.Xn(J.Get(m_296, N.pos, ref S[1565]), ref S[1566]), J.Zn(J.Get(m_296, N.pos, ref S[1567]), ref S[1568]), (J.Yn(J.Get(m_296, N.pos, ref S[1569]), ref S[1570]) + 2d));
if (((gy_297 > (-100000000d)) && (J.Yn(J.Get(m_296, N.pos, ref S[1573]), ref S[1574]) < (gy_297 + 1.2d)))) { _ = J.Set(J.Get(m_296, N.pos, ref S[1576]), N.y, ref S[1577], (gy_297 + 1.2d));
if ((J.N(J.Get(m_296, N.vy, ref S[1579])) < (-6d))) { _ = J.Set(m_296, N.vy, ref S[1581], ((-J.N(J.Get(m_296, N.vy, ref S[1580]))) * 0.35d));
_ = J.M(G_240, N.shake, ref S[1582], 0.2d);
} else { _ = J.Set(m_296, N.vy, ref S[1583], 0d);
}
}
_ = J.M(J.Get(J.Get(m_296, N.mesh, ref S[1584]), N.position, ref S[1585]), N.copy, ref S[1586], J.Get(m_296, N.pos, ref S[1587]));
_ = J.M(J.Get(m_296, N.mesh, ref S[1588]), N.rotateOnWorldAxis, ref S[1589], J.M(v3_13, N.set, ref S[1590], J.Z(J.Get(m_296, N.dir, ref S[1591]), ref S[1592]), 0d, (-J.Xn(J.Get(m_296, N.dir, ref S[1593]), ref S[1594]))), ((J.Gn(m_296, N.speed, ref S[1595]) * J.N(dt_239)) / 1.25d));
{ double k_309 = 0d;
for (; (k_309 < 3d); k_309++) { { _ = M_fx.spawn_19(J.Get(m_296, N.pos, ref S[1596]), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (1d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L26, (J.T(k_309) ? 16742954d : 16765040d), 0.6d, 0.7d));
} } }
_ = J.M(self, N.fireAt, ref S[1597], J.Get(m_296, N.pos, ref S[1598]), 0.9d, 0d);
bool boom_298 = ((J.Gn(m_296, N.life, ref S[1600]) <= 0d) || (J.Yn(J.Get(m_296, N.pos, ref S[1603]), ref S[1604]) < (-30d)));
{ Arr t150 = J.It(J.Get(G_240, N.gloomlings, ref S[1605])); for (int it150 = 0; it150 < t150.n; it150++) { Val g_310 = t150.a[it150];
{ if ((((!J.T(J.Get(g_310, N.dead, ref S[1606])) && !J.T(J.M(J.Get(m_296, N.hit, ref S[1607]), N.has, ref S[1608], g_310))) && (Lib.Hypot((J.Xn(J.Get(g_310, N.pos, ref S[1617]), ref S[1618]) - J.Xn(J.Get(m_296, N.pos, ref S[1619]), ref S[1620])), (J.Zn(J.Get(g_310, N.pos, ref S[1621]), ref S[1622]) - J.Zn(J.Get(m_296, N.pos, ref S[1623]), ref S[1624]))) < 2.7d)) && (Math.Abs(((J.Yn(J.Get(g_310, N.pos, ref S[1629]), ref S[1630]) + 0.8d) - J.Yn(J.Get(m_296, N.pos, ref S[1631]), ref S[1632]))) < 4d))) { _ = J.M(J.Get(m_296, N.hit, ref S[1633]), N.add, ref S[1634], g_310);
_ = J.M(g_310, N.damage, ref S[1635], 3d, J.Get(m_296, N.pos, ref S[1636]), G_240, 14d, true);
}
} } }
if (boom_298) { _ = M_fx.burst_22(J.Get(m_296, N.pos, ref S[1637]), J.O(L2, 60d, 16747050d, 11d, 0.9d, 0.9d));
_ = M_fx.burst_22(J.Get(m_296, N.pos, ref S[1638]), J.O(L2, 30d, 16769162d, 6d, 0.6d, 0.6d));
_ = J.M(self, N.fireAt, ref S[1639], J.Get(m_296, N.pos, ref S[1640]), 5d, 3d, true);
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_240, N.shake, ref S[1641], 0.6d);
_ = M_input.rumble_8(1d, 1d, 300d);
_ = J.M(J.Get(G_240, N.scene, ref S[1642]), N.remove, ref S[1643], J.Get(m_296, N.mesh, ref S[1644]));
_ = J.M(J.Get(self, N.meteors, ref S[1645]), N.splice, ref S[1646], i_295, 1d);
}
} } }
return default(Val);
}
public static Val comboKey_17(Val a_26, Val b_27) { Val k_28 = (J.NN(out Val t151, J.GetK(comboKeys_16, a_26)) ? t151 : (Val)J.SetK(comboKeys_16, a_26, (Val)J.O0()));
return (J.NN(out Val t152, J.GetK(k_28, b_27)) ? t152 : (Val)J.SetK(k_28, b_27, J.M(J.M(J.A(a_26, b_27), N.sort, ref S[1647]), N.join, ref S[1648], "+")));
}
public static Val rockMat_20() => (J.NN(rockM_18) ? rockM_18 : (rockM_18 = M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L18, 9273208d)), false, false)));
public static Val turfMat_21() => (J.NN(turfM_19) ? turfM_19 : (turfM_19 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L27, 16777215d, true)))));
public static Val columnGeo_23(Val r_29, Val h_30) { string key_31 = ((J.S(r_29) + "|") + J.S(h_30));
if (J.T(J.GetK(colGeos_22, key_31))) { return J.GetK(colGeos_22, key_31);
}
Val H_32 = J.Add(h_30, (Val)(2d));
double rows_33 = Math.Ceiling((J.N(H_32) / 0.16d));
Val g_34 = (Val)new Three.CylinderGeometry(1d, 1d, H_32, 40d, rows_33);
Val p_35 = J.Get(J.Get(g_34, N.attributes, ref S[1649]), N.position, ref S[1650]);
_ = J.M(g_34, N.translate, ref S[1651], 0d, ((-J.N(H_32)) / 2d), 0d);
{ double i_36 = 0d;
for (; (i_36 < J.N(J.Get(p_35, N.count, ref S[1653]))); i_36++) { { double x_37 = J.N(J.M(p_35, N.getX, ref S[1654], i_36));
double y_38 = J.N(J.M(p_35, N.getY, ref S[1655], i_36));
double z_39 = J.N(J.M(p_35, N.getZ, ref S[1656], i_36));
double q_40 = Lib.Hypot(x_37, z_39);
if ((q_40 < 0.01d)) { continue;
}
double a_41 = Lib.Atan2(z_39, x_37);
double t_42 = ((-y_38) / J.N(H_32));
double led_43 = Lib.Sin(((y_38 * 3.1d) + (Lib.Sin(((a_41 * 2d) + 1d)) * 0.7d)));
double k_44 = (J.N(r_29) * (((((0.96d + (0.14d * t_42)) + (0.045d * Lib.Sin(((a_41 * 5d) + (y_38 * 0.35d))))) + (0.03d * Lib.Sin(((a_41 * 9d) - (y_38 * 0.8d))))) + (0.05d * Lib.Max((-0.4d), led_43))) - (0.05d * Lib.Max(0d, (1d + (y_38 * 4d))))));
_ = J.M(p_35, N.setXYZ, ref S[1657], i_36, (((x_37 / q_40) * k_44) * Lib.Min(1d, q_40)), y_38, (((z_39 / q_40) * k_44) * Lib.Min(1d, q_40)));
} } }
_ = J.M(g_34, N.computeVertexNormals, ref S[1658]);
return J.SetK(colGeos_22, key_31, g_34);
}
}
}
