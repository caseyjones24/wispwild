// Written by unity/tools/translate from src/spells.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_spells {
static readonly Site[] S = new Site[1601];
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
static Arr kept249;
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
{ if ((!J.T(J.Get(g_78, N.dead, ref S[46])) && !(J.T(J.Get(g_78, N.boss, ref S[47])) && !J.Eq(J.Get(g_78, N.state, ref S[48]), (Val)("exposed"))))) { _ = J.C(consider_68, J.M(J.M(v3b_14, N.set, ref S[49], J.X(J.Get(g_78, N.pos, ref S[50]), ref S[51]), (J.Yn(J.Get(g_78, N.pos, ref S[52]), ref S[53]) + 0.8d), J.Z(J.Get(g_78, N.pos, ref S[54]), ref S[55])), N.clone, ref S[56]), 0.1d);
}
} } }
}
if (J.T(wantFire_59)) { { Arr t4 = J.It(J.Get(G_61, N.fires, ref S[57])); for (int it4 = 0; it4 < t4.n; it4++) { Val b_79 = t4.a[it4];
{ if (!J.T(J.Get(b_79, N.lit, ref S[58]))) { _ = J.C(consider_68, J.Get(b_79, N.top, ref S[59]), 0.05d);
}
} } }
{ Arr t5 = J.It(J.Get(G_61, N.brambles, ref S[60])); for (int it5 = 0; it5 < t5.n; it5++) { Val b_80 = t5.a[it5];
{ if (J.Eq(J.Get(b_80, N.state, ref S[61]), (Val)(0d))) { _ = J.C(consider_68, J.M(J.M(J.Get(b_80, N.pos, ref S[62]), N.clone, ref S[63]), N.setY, ref S[64], (J.Yn(J.Get(b_80, N.pos, ref S[65]), ref S[66]) + 1.4d)));
}
} } }
}
if (J.T(wantWater_60)) { { Arr t6 = J.It(J.Get(G_61, N.wells, ref S[67])); for (int it6 = 0; it6 < t6.n; it6++) { Val sp_81 = t6.a[it6];
{ if (!J.T(J.Get(sp_81, N.lit, ref S[68]))) { _ = J.C(consider_68, J.Get(sp_81, N.top, ref S[69]), 0.4d);
}
} } }
{ Arr t7 = J.It(J.Get(G_61, N.seeds, ref S[70])); for (int it7 = 0; it7 < t7.n; it7++) { Val sd_82 = t7.a[it7];
{ if (!J.T(J.Get(sd_82, N.grown, ref S[71]))) { _ = J.C(consider_68, J.M(J.M(J.Get(sd_82, N.pos, ref S[72]), N.clone, ref S[73]), N.setY, ref S[74], (J.Yn(J.Get(sd_82, N.pos, ref S[75]), ref S[76]) + 0.6d)), 0.35d);
}
} } }
{ Arr t8 = J.It(J.Get(G_61, N.brambles, ref S[77])); for (int it8 = 0; it8 < t8.n; it8++) { Val b_83 = t8.a[it8];
{ if (J.Eq(J.Get(b_83, N.state, ref S[78]), (Val)(1d))) { _ = J.C(consider_68, J.M(J.M(J.Get(b_83, N.pos, ref S[79]), N.clone, ref S[80]), N.setY, ref S[81], (J.Yn(J.Get(b_83, N.pos, ref S[82]), ref S[83]) + 1.4d)));
}
} } }
}
_ = J.M(J.Get(G_61, N.quests, ref S[84]), N.targets, ref S[85], consider_68, wantFire_59, wantWater_60);
_ = J.M(J.Get(G_61, N.wonders, ref S[86]), N.targets, ref S[87], consider_68, wantFire_59, wantWater_60);
_ = J.M(J.Get(G_61, N.cinder, ref S[88]), N.targets, ref S[89], consider_68, wantFire_59, wantWater_60);
_ = J.M(J.Get(G_61, N.cisles, ref S[90]), N.targets, ref S[91], consider_68, wantFire_59, wantWater_60);
{ Arr t9 = J.It(J.Get(G_61, N.extras, ref S[92])); for (int it9 = 0; it9 < t9.n; it9++) { Val m_84 = t9.a[it9];
{ _ = J.M(m_84, N.targets, ref S[93], consider_68, wantFire_59, wantWater_60);
} } }
_ = J.M(J.Get(G_61, N.home, ref S[94]), N.targets, ref S[95], consider_68, wantFire_59, wantWater_60);
_ = J.Set(self, N.lastAim, ref S[97], (J.T(best_66) ? J.M(best_66, N.clone, ref S[96]) : Val.Null));
return best_66;
}
public static Val Spells_25_faceTo(Val self, Val t_85) { Val pl_86 = J.Get(J.Get(self, N.G, ref S[98]), N.player, ref S[99]);
if (J.T(t_85)) { _ = J.Set(pl_86, N.yaw, ref S[106], Lib.Atan2((J.Xn(t_85, ref S[100]) - J.Xn(J.Get(pl_86, N.pos, ref S[101]), ref S[102])), (J.Zn(t_85, ref S[103]) - J.Zn(J.Get(pl_86, N.pos, ref S[104]), ref S[105]))));
}
return default(Val);
}
public static Val Spells_25_cast(Val self, Val kind_87) { Val G_88 = default(Val);
Val pl_89 = default(Val);
if ((J.N(J.GetK(J.Get(self, N.cd, ref S[108]), kind_87)) > 0d)) { return (Val)(false);
}
G_88 = J.Get(self, N.G, ref S[109]);
pl_89 = J.Get(G_88, N.player, ref S[110]);
_ = J.SetK(J.Get(self, N.cd, ref S[118]), kind_87, ((J.N(J.GetK(COOLDOWN_15, kind_87)) * ((J.Eq(kind_87, (Val)("gale")) && J.T((J.NN(out Val t11, J.Get(G_88, N.charms, ref S[112])) ? J.M(t11, N.on, ref S[113], "brass") : default(Val)))) ? 0.5d : 1d)) * (((J.T((J.NN(out Val t12, J.Get(G_88, N.charms, ref S[114])) ? J.M(t12, N.on, ref S[115], "prismc") : default(Val))) && J.T(J.Get(self, N.kind, ref S[116]))) && !J.Eq(J.Get(self, N.kind, ref S[117]), kind_87)) ? 0.7d : 1d)));
_ = J.Set(J.GetK(J.Get(G_88, N.wisps, ref S[120]), kind_87), N.pulse, ref S[121], 1d);
_ = J.Set(self, N.kind, ref S[122], kind_87);
if (((J.T((J.NN(out Val t14, J.Get(G_88, N.balloon, ref S[123])) ? J.M(t14, N.cast, ref S[124], kind_87) : default(Val))) || J.T((J.NN(out Val t15, J.Get(G_88, N.boat, ref S[125])) ? J.M(t15, N.cast, ref S[126], kind_87) : default(Val)))) || J.T((J.NN(out Val t16, J.Get(G_88, N.lands, ref S[127])) ? J.M(t16, N.cast, ref S[128], kind_87) : default(Val))))) { if (J.NN(out Val t17, J.Get(G_88, N.bond, ref S[129]))) { _ = J.M(t17, N.gain, ref S[130], kind_87, 0.2d); }
return (Val)(true);
}
if (J.NN(out Val t18, J.Get(G_88, N.echo, ref S[131]))) { _ = J.M(t18, N.cast, ref S[132], kind_87); }
if (J.NN(out Val t19, J.Get(G_88, N.surf, ref S[133]))) { _ = J.M(t19, N.cast, ref S[134], kind_87); }
if ((((((J.Eq(kind_87, (Val)("tide")) && !J.T(J.Get(self, N.echoing, ref S[135]))) && J.T((J.NN(out Val t20, J.Get(G_88, N.charms, ref S[136])) ? J.M(t20, N.on, ref S[137], "maw") : default(Val)))) && !J.T(J.Get(pl_89, N.grounded, ref S[138]))) && !J.T(J.Get(pl_89, N.bubbleHop, ref S[139]))) && !J.T((J.NN(out Val t21, J.Get(G_88, N.ray, ref S[140])) ? J.Get(t21, N.riding, ref S[141]) : default(Val))))) { _ = J.Set(pl_89, N.bubbleHop, ref S[142], true);
_ = J.Set(J.Get(pl_89, N.vel, ref S[146]), N.y, ref S[147], Lib.Max(J.Yn(J.Get(pl_89, N.vel, ref S[144]), ref S[145]), 9.5d));
_ = J.Set(pl_89, N.gliding, ref S[148], false);
_ = M_fx.burst_22(J.Get(pl_89, N.pos, ref S[149]), J.O(L2, 18d, 13169919d, 3d, 0.5d, 0.4d));
}
if (((!J.T(J.Get(self, N.echoing, ref S[150])) && J.T((J.NN(out Val t23, J.Get(G_88, N.charms, ref S[151])) ? J.M(t23, N.on, ref S[152], "kettle") : default(Val)))) && !J.T((J.NN(out Val t24, J.Get(G_88, N.ray, ref S[153])) ? J.Get(t24, N.riding, ref S[154]) : default(Val))))) { if (J.T(J.Get(pl_89, N.grounded, ref S[155]))) { _ = J.Set(pl_89, N.steamHop, ref S[156], false);
}
if (J.Eq(kind_87, (Val)("tide"))) { _ = J.Set(self, N.tideAt, ref S[158], J.Get(G_88, N.time, ref S[157]));
} else if (((J.Eq(kind_87, (Val)("ember")) && ((J.N(J.Get(G_88, N.time, ref S[161])) - J.N((J.NN(out Val t26, J.Get(self, N.tideAt, ref S[162])) ? t26 : (Val)((-9d))))) < 1.5d)) && !J.T(J.Get(pl_89, N.steamHop, ref S[163])))) { _ = J.Set(self, N.tideAt, ref S[164], (-9d));
_ = J.Set(pl_89, N.steamHop, ref S[166], !J.T(J.Get(pl_89, N.grounded, ref S[165])));
_ = J.Set(J.Get(pl_89, N.vel, ref S[170]), N.y, ref S[171], Lib.Max(J.Yn(J.Get(pl_89, N.vel, ref S[168]), ref S[169]), 15d));
_ = J.Set(pl_89, N.grounded, ref S[172], false);
_ = J.Set(pl_89, N.standingOn, ref S[173], Val.Null);
_ = J.Set(pl_89, N.gliding, ref S[174], false);
_ = M_fx.burst_22(J.Get(pl_89, N.pos, ref S[175]), J.O(L3, 26d, 15790320d, 4d, 0.7d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}

}
bool evo_90 = !!J.T((J.NN(out Val t28, J.Get(J.Get(G_88, N.state, ref S[176]), N.evo, ref S[177])) ? J.GetK(t28, kind_87) : default(Val)));
Val bond_91(double n_92) => (J.T(out Val t29, (Val)(!J.T(J.Get(self, N.echoing, ref S[178])))) ? (J.NN(out Val t30, J.Get(G_88, N.bond, ref S[179])) ? J.M(t30, N.gain, ref S[180], kind_87, n_92) : default(Val)) : t29);
if (J.Eq(kind_87, (Val)("ember"))) { Val t_93 = J.M(self, N.aim, ref S[181], 34d, true);
_ = J.M(self, N.faceTo, ref S[182], t_93);
Val f_94 = J.M(pl_89, N.facing, ref S[183]);
Val from_95 = (Val)new Three.Vector3((J.Xn(J.Get(pl_89, N.pos, ref S[184]), ref S[185]) + (J.Xn(f_94, ref S[186]) * 0.9d)), (J.Yn(J.Get(pl_89, N.pos, ref S[187]), ref S[188]) + 1.35d), (J.Zn(J.Get(pl_89, N.pos, ref S[189]), ref S[190]) + (J.Zn(f_94, ref S[191]) * 0.9d)));
Val dir_96 = (J.T(t_93) ? J.M(J.M(J.M(t_93, N.clone, ref S[192]), N.sub, ref S[193], from_95), N.normalize, ref S[194]) : J.M((Val)new Three.Vector3(J.X(f_94, ref S[195]), 0.02d, J.Z(f_94, ref S[196])), N.normalize, ref S[197]));
Val spr_97 = M_fx.spellOrb_26((evo_90 ? 16765024d : 16752704d), (evo_90 ? 2.4d : 1.8d));
_ = J.M(J.Get(G_88, N.scene, ref S[198]), N.add, ref S[199], spr_97);
_ = J.M(J.Get(self, N.bolts, ref S[200]), N.push, ref S[201], J.O(L4, from_95, J.M(J.M(dir_96, N.clone, ref S[202]), N.multiplyScalar, ref S[203], 34d), 1.4d, spr_97));
if (evo_90) { { Arr t31 = (kept249 ??= J.It(J.A((-0.16d), 0.16d))); for (int it31 = 0; it31 < t31.n; it31++) { Val a_98 = t31.a[it31];
{ double c_99 = Lib.Cos(J.N(a_98));
double sn_100 = Lib.Sin(J.N(a_98));
Val d_101 = J.M((Val)new Three.Vector3(((J.Xn(dir_96, ref S[204]) * c_99) - (J.Zn(dir_96, ref S[205]) * sn_100)), J.Y(dir_96, ref S[206]), ((J.Xn(dir_96, ref S[207]) * sn_100) + (J.Zn(dir_96, ref S[208]) * c_99))), N.normalize, ref S[209]);
Val sp_102 = M_fx.spellOrb_26(16742954d, 1.3d);
_ = J.M(J.Get(G_88, N.scene, ref S[210]), N.add, ref S[211], sp_102);
_ = J.M(J.Get(self, N.bolts, ref S[212]), N.push, ref S[213], J.O(L5, J.M(from_95, N.clone, ref S[214]), J.M(d_101, N.multiplyScalar, ref S[215], 30d), 1.1d, sp_102, true));
} } }
}
if (J.T(t_93)) { _ = bond_91(1d);
}
_ = J.M(pl_89, N.oneShot, ref S[216], "Spellcast_Shoot", 0.3d, 2.2d);
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_input.rumble_8(0.2d, 0.4d, 60d);
} else if (J.Eq(kind_87, (Val)("gale"))) { if ((!J.T(J.Get(self, N.echoing, ref S[217])) && J.T((J.NN(out Val t32, J.Get(G_88, N.peal, ref S[218])) ? J.M(t32, N.fling, ref S[219]) : default(Val))))) { _ = J.M(pl_89, N.oneShot, ref S[220], "Spellcast_Shoot", 0.2d, 2d);
_ = bond_91(0.4d);
return (Val)(true);
}
double reach_103 = (evo_90 ? 15d : 11d);
Val t_104 = J.M(self, N.aim, ref S[221], reach_103, false);
_ = J.M(self, N.faceTo, ref S[222], t_104);
Val f_105 = J.M(J.M(pl_89, N.facing, ref S[223]), N.clone, ref S[224]);
_ = bond_91((J.T(t_104) ? 1d : 0.4d));
_ = J.M(pl_89, N.oneShot, ref S[225], "Spellcast_Shoot", 0.35d, 1.8d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.4d, 0.2d, 120d);
if (J.T((J.NN(out Val t33, J.Get(G_88, N.ray, ref S[226])) ? J.Get(t33, N.riding, ref S[227]) : default(Val)))) { _ = J.Set(J.Get(G_88, N.ray, ref S[229]), N.boost, ref S[230], (evo_90 ? 18d : 13d));
}
{ double i_107 = 0d;
for (; (i_107 < 46d); i_107++) { { double sp_108 = 0.5d;
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[231], (J.Xn(J.Get(pl_89, N.pos, ref S[232]), ref S[233]) + J.Xn(f_105, ref S[234])), ((J.Yn(J.Get(pl_89, N.pos, ref S[235]), ref S[236]) + 0.6d) + (Lib.Random() * 1.6d)), (J.Zn(J.Get(pl_89, N.pos, ref S[237]), ref S[238]) + J.Zn(f_105, ref S[239]))), J.O(L6, ((J.Xn(f_105, ref S[240]) + ((Lib.Random() - 0.5d) * sp_108)) * (14d + (Lib.Random() * 14d))), ((Lib.Random() - 0.3d) * 4d), ((J.Zn(f_105, ref S[241]) + ((Lib.Random() - 0.5d) * sp_108)) * (14d + (Lib.Random() * 14d)))), J.O(L7, (J.T((i_107 % 3d)) ? 9429247d : 15268863d), 0.55d, 0.45d, 2.5d));
} } }
{ Arr t35 = J.It(J.Get(G_88, N.gloomlings, ref S[242])); for (int it35 = 0; it35 < t35.n; it35++) { Val g_109 = t35.a[it35];
{ if (J.T(J.Get(g_109, N.dead, ref S[243]))) { continue;
}
double dx_110 = (J.Xn(J.Get(g_109, N.pos, ref S[244]), ref S[245]) - J.Xn(J.Get(pl_89, N.pos, ref S[246]), ref S[247]));
double dz_111 = (J.Zn(J.Get(g_109, N.pos, ref S[248]), ref S[249]) - J.Zn(J.Get(pl_89, N.pos, ref S[250]), ref S[251]));
double d_112 = Lib.Hypot(dx_110, dz_111);
if ((((d_112 < reach_103) && ((((dx_110 * J.Xn(f_105, ref S[254])) + (dz_111 * J.Zn(f_105, ref S[255]))) / (J.T(out double t37, d_112) ? t37 : 1d)) > 0.45d)) && (Math.Abs((J.Yn(J.Get(g_109, N.pos, ref S[260]), ref S[261]) - J.Yn(J.Get(pl_89, N.pos, ref S[262]), ref S[263]))) < 8d))) { if (((J.Gn(g_109, N.soak, ref S[265]) > 0d) && (J.N(J.Get(g_109, N.frozen, ref S[267])) <= 0d))) { _ = J.M(g_109, N.freeze, ref S[268], G_88);
} else if ((J.N(J.Get(g_109, N.frozen, ref S[270])) <= 0d)) { _ = J.M(J.Get(g_109, N.vel, ref S[271]), N.set, ref S[272], (J.Xn(f_105, ref S[273]) * 19d), 9d, (J.Zn(f_105, ref S[274]) * 19d));
_ = J.Set(g_109, N.air, ref S[275], true);
_ = J.Set(g_109, N.stun, ref S[277], Lib.Max(J.Gn(g_109, N.stun, ref S[276]), 1.5d));
_ = J.Set(g_109, N.hitT, ref S[278], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
}

}
} } }
{ Arr t38 = J.It(J.Get(self, N.whirls, ref S[279])); for (int it38 = 0; it38 < t38.n; it38++) { Val w_113 = t38.a[it38];
{ double dx_114 = (J.Xn(J.Get(w_113, N.pos, ref S[280]), ref S[281]) - J.Xn(J.Get(pl_89, N.pos, ref S[282]), ref S[283]));
double dz_115 = (J.Zn(J.Get(w_113, N.pos, ref S[284]), ref S[285]) - J.Zn(J.Get(pl_89, N.pos, ref S[286]), ref S[287]));
double d_116 = Lib.Hypot(dx_114, dz_115);
if (((d_116 < 12d) && ((((dx_114 * J.Xn(f_105, ref S[290])) + (dz_115 * J.Zn(f_105, ref S[291]))) / (J.T(out double t40, d_116) ? t40 : 1d)) > 0.4d))) { _ = J.M(J.Get(w_113, N.drift, ref S[292]), N.set, ref S[293], (J.Xn(f_105, ref S[294]) * 6d), 0d, (J.Zn(f_105, ref S[295]) * 6d));
}
} } }
{ Arr t41 = J.It(J.Get(self, N.meteors, ref S[296])); for (int it41 = 0; it41 < t41.n; it41++) { Val m_117 = t41.a[it41];
{ double dx_118 = (J.Xn(J.Get(m_117, N.pos, ref S[297]), ref S[298]) - J.Xn(J.Get(pl_89, N.pos, ref S[299]), ref S[300]));
double dz_119 = (J.Zn(J.Get(m_117, N.pos, ref S[301]), ref S[302]) - J.Zn(J.Get(pl_89, N.pos, ref S[303]), ref S[304]));
if ((Lib.Hypot(dx_118, dz_119) < 10d)) { _ = J.M(J.Get(m_117, N.dir, ref S[305]), N.set, ref S[306], J.X(f_105, ref S[307]), 0d, J.Z(f_105, ref S[308]));
_ = J.Set(m_117, N.speed, ref S[310], (J.Gn(m_117, N.speed, ref S[309]) + 6d));
}
} } }
Val wm_106 = J.Get(M_world.world_169, N.windmill, ref S[311]);
if ((J.T(wm_106) && (Lib.Hypot((J.Xn(J.Get(wm_106, N.position, ref S[320]), ref S[321]) - J.Xn(J.Get(pl_89, N.pos, ref S[322]), ref S[323])), (J.Zn(J.Get(wm_106, N.position, ref S[324]), ref S[325]) - J.Zn(J.Get(pl_89, N.pos, ref S[326]), ref S[327]))) < 20d))) { _ = J.M(G_88, N.spinWindmill, ref S[328]);
}
{ Arr t42 = J.It(J.Get(G_88, N.mills, ref S[329])); for (int it42 = 0; it42 < t42.n; it42++) { Val m_120 = t42.a[it42];
{ if ((Lib.Hypot((J.Xn(m_120, ref S[336]) - J.Xn(J.Get(pl_89, N.pos, ref S[337]), ref S[338])), (J.Zn(m_120, ref S[339]) - J.Zn(J.Get(pl_89, N.pos, ref S[340]), ref S[341]))) < 18d)) { _ = J.Set(m_120, N.spin, ref S[342], 16d);
_ = J.Set(J.Get(m_120, N.vent, ref S[344]), N.timer, ref S[345], 14d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = J.M(G_88, N.hintOnce, ref S[346], "mill", "The windmill drives the vent beside it, but only while it spins. Hurry.", 7d);
}
} } }
_ = J.M(J.Get(G_88, N.quests, ref S[347]), N.gust, ref S[348], pl_89, f_105);
_ = J.M(J.Get(G_88, N.wonders, ref S[349]), N.gust, ref S[350], pl_89, f_105);
_ = J.M(J.Get(G_88, N.cisles, ref S[351]), N.gust, ref S[352], pl_89, f_105);
{ Arr t44 = J.It(J.Get(G_88, N.extras, ref S[353])); for (int it44 = 0; it44 < t44.n; it44++) { Val m_121 = t44.a[it44];
{ if (J.NN(out Val t45, J.Get(m_121, N.gust, ref S[354]))) { _ = J.CS(t45, m_121, pl_89, f_105); }
} } }
_ = J.M(J.Get(G_88, N.home, ref S[355]), N.gust, ref S[356], pl_89, f_105);
if (J.NN(out Val t46, J.Get(G_88, N.missions, ref S[357]))) { _ = J.M(t46, N.gust, ref S[358], pl_89, f_105); }
if ((!J.T(J.Get(pl_89, N.grounded, ref S[359])) && ((J.T(out double t48, J.N(J.Get(pl_89, N.gustJumped, ref S[361]))) ? t48 : 0d) < (evo_90 ? 2d : 1d)))) { _ = J.Set(pl_89, N.gustJumped, ref S[363], ((J.T(out double t49, J.N(J.Get(pl_89, N.gustJumped, ref S[362]))) ? t49 : 0d) + 1d));
_ = J.Set(J.Get(pl_89, N.vel, ref S[368]), N.y, ref S[369], Lib.Max(J.Yn(J.Get(pl_89, N.vel, ref S[365]), ref S[366]), (J.T(out double t51, J.Gn(G_88, N.hopV, ref S[367])) ? t51 : 10.5d)));
_ = J.Set(pl_89, N.launched, ref S[370], true);
_ = M_fx.burst_22(J.Get(pl_89, N.pos, ref S[371]), J.O(L8, 14d, 13629183d, 5d, 0.4d, 0.4d, true));
}
} else if (J.Eq(kind_87, (Val)("terra"))) { Val t_122 = default(Val);
t_122 = J.M(self, N.aim, ref S[372], ((J.Eq(J.Get(G_88, N.level, ref S[373]), (Val)("tee")) || (J.Eq(J.Get(G_88, N.level, ref S[374]), (Val)("clock")) && J.T((J.NN(out Val t52, J.Get(G_88, N.toll, ref S[375])) ? J.Get(t52, N.caged, ref S[376]) : default(Val))))) ? 13d : 8d), false);
double x_123 = J.Xn(J.Get(pl_89, N.pos, ref S[377]), ref S[378]);
double z_124 = J.Zn(J.Get(pl_89, N.pos, ref S[379]), ref S[380]);
bool under_125 = true;
if (J.T(t_122)) { _ = J.M(self, N.faceTo, ref S[381], t_122);
_ = (x_123 = J.Xn(t_122, ref S[382]));
_ = (z_124 = J.Zn(t_122, ref S[383]));
_ = (under_125 = false);
}
if ((J.T(t_122) && J.T(J.M(J.Get(G_88, N.extras, ref S[384]), N.some, ref S[385], J.F1((_8, m_127) => (J.NN(out Val t53, J.Get(m_127, N.terraAt, ref S[386])) ? J.CS(t53, m_127, t_122) : default(Val))))))) { _ = J.M(pl_89, N.oneShot, ref S[387], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_91(1d);
return (Val)(true);
}
if ((!J.T(t_122) && J.T(J.M(J.Get(G_88, N.extras, ref S[388]), N.some, ref S[389], J.F1((_9, m_128) => (J.NN(out Val t54, J.Get(m_128, N.terraHere, ref S[390])) ? J.CS(t54, m_128, J.Get(pl_89, N.pos, ref S[391])) : default(Val))))))) { _ = J.M(pl_89, N.oneShot, ref S[392], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_91(0.4d);
return (Val)(true);
}
double gy_126 = M_world.groundAt_144(x_123, z_124, (J.Yn(J.Get(pl_89, N.pos, ref S[393]), ref S[394]) + 0.5d));
if (((gy_126 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_89, N.pos, ref S[397]), ref S[398]) - gy_126) > 14d))) { _ = J.Set(J.Get(self, N.cd, ref S[400]), N.terra, ref S[401], 0.3d);
_ = M_fx.burst_22(J.Get(pl_89, N.pos, ref S[402]), J.O(L2, 8d, 11985770d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.stone, ref S[403], x_123, gy_126, z_124);
_ = J.M(pl_89, N.oneShot, ref S[404], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_91((under_125 ? 0.4d : 1d));
if (!under_125) { { Arr t56 = J.It(J.Get(G_88, N.gloomlings, ref S[405])); for (int it56 = 0; it56 < t56.n; it56++) { Val g_129 = t56.a[it56];
{ if (((!J.T(J.Get(g_129, N.dead, ref S[406])) && (Lib.Hypot((J.Xn(J.Get(g_129, N.pos, ref S[411]), ref S[412]) - x_123), (J.Zn(J.Get(g_129, N.pos, ref S[413]), ref S[414]) - z_124)) < (evo_90 ? 3d : 2.4d))) && (Math.Abs((J.Yn(J.Get(g_129, N.pos, ref S[417]), ref S[418]) - gy_126)) < 3d))) { _ = J.M(g_129, N.damage, ref S[419], 2d, J.M(v3_13, N.set, ref S[420], x_123, 0d, z_124), G_88, 2d);
if (!J.T(J.Get(g_129, N.dead, ref S[421]))) { _ = J.M(J.Get(g_129, N.vel, ref S[422]), N.set, ref S[423], 0d, 15d, 0d);
_ = J.Set(g_129, N.air, ref S[424], true);
}
}
} } }
}
if (evo_90) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[425], x_123, (gy_126 + 0.3d), z_124), J.O(L8, 40d, 15007642d, 11d, 0.5d, 0.5d, true));
{ Arr t57 = J.It(J.Get(G_88, N.gloomlings, ref S[426])); for (int it57 = 0; it57 < t57.n; it57++) { Val g_130 = t57.a[it57];
{ if ((J.T(J.Get(g_130, N.dead, ref S[427])) || J.T(J.Get(g_130, N.boss, ref S[428])))) { continue;
}
double dx_131 = (J.Xn(J.Get(g_130, N.pos, ref S[429]), ref S[430]) - x_123);
double dz_132 = (J.Zn(J.Get(g_130, N.pos, ref S[431]), ref S[432]) - z_124);
double d_133 = Lib.Hypot(dx_131, dz_132);
if ((((d_133 >= (under_125 ? 0d : 3d)) && (d_133 < 6d)) && (Math.Abs((J.Yn(J.Get(g_130, N.pos, ref S[435]), ref S[436]) - gy_126)) < 3d))) { _ = J.M(g_130, N.damage, ref S[437], 1d, J.M(v3_13, N.set, ref S[438], x_123, 0d, z_124), G_88, 10d);
if (!J.T(J.Get(g_130, N.dead, ref S[439]))) { _ = J.Set(J.Get(g_130, N.vel, ref S[441]), N.y, ref S[442], 8d);
_ = J.Set(g_130, N.air, ref S[443], true);
_ = J.Set(g_130, N.stun, ref S[445], Lib.Max(J.Gn(g_130, N.stun, ref S[444]), 1d));
}
}
} } }
}
} else if (J.Eq(kind_87, (Val)("tide"))) { Val t_134 = J.M(self, N.aim, ref S[446], 26d, false, true);
_ = J.M(self, N.faceTo, ref S[447], t_134);
Val f_135 = J.M(pl_89, N.facing, ref S[448]);
Val from_136 = (Val)new Three.Vector3((J.Xn(J.Get(pl_89, N.pos, ref S[449]), ref S[450]) + (J.Xn(f_135, ref S[451]) * 0.8d)), (J.Yn(J.Get(pl_89, N.pos, ref S[452]), ref S[453]) + 1.5d), (J.Zn(J.Get(pl_89, N.pos, ref S[454]), ref S[455]) + (J.Zn(f_135, ref S[456]) * 0.8d)));
Val to_137 = (J.T(t_134) ? J.M(t_134, N.clone, ref S[457]) : (Val)new Three.Vector3((J.Xn(J.Get(pl_89, N.pos, ref S[458]), ref S[459]) + (J.Xn(f_135, ref S[460]) * 9d)), J.Y(J.Get(pl_89, N.pos, ref S[461]), ref S[462]), (J.Zn(J.Get(pl_89, N.pos, ref S[463]), ref S[464]) + (J.Zn(f_135, ref S[465]) * 9d))));
double dx_138 = (J.Xn(to_137, ref S[466]) - J.Xn(from_136, ref S[467]));
double dz_139 = (J.Zn(to_137, ref S[468]) - J.Zn(from_136, ref S[469]));
double T_140 = Lib.Max(0.4d, (Lib.Hypot(dx_138, dz_139) / 20d));
double gr_141 = 26d;
Val spr_142 = M_fx.spellOrb_26(6990079d, (evo_90 ? 2.2d : 1.6d));
_ = J.M(J.Get(G_88, N.scene, ref S[470]), N.add, ref S[471], spr_142);
if (J.T(t_134)) { _ = bond_91(1d);
}
_ = J.M(J.Get(self, N.splashes, ref S[472]), N.push, ref S[473], J.O(L9, from_136, (Val)new Three.Vector3((dx_138 / T_140), (((J.Yn(to_137, ref S[474]) - J.Yn(from_136, ref S[475])) + (((0.5d * gr_141) * T_140) * T_140)) / T_140), (dz_139 / T_140)), 3.5d, spr_142, (evo_90 ? 4d : 3d), (evo_90 ? 1d : 0d)));
_ = J.M(pl_89, N.oneShot, ref S[476], "Throw", 0.35d, 2d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_input.rumble_8(0.2d, 0.3d, 60d);
}



return (Val)(true);
}
public static Val Spells_25_waterAt(Val self, Val pos_143, Val r_144) { Val G_145 = J.Get(self, N.G, ref S[477]);
bool hit_146 = false;
bool near_147(Val q_148, Val rr_149, double dy_150) => ((Lib.Hypot((J.Xn(q_148, ref S[482]) - J.Xn(pos_143, ref S[483])), (J.Zn(q_148, ref S[484]) - J.Zn(pos_143, ref S[485]))) < J.N(rr_149)) && (Math.Abs((J.Yn(q_148, ref S[488]) - J.Yn(pos_143, ref S[489]))) < dy_150));
{ Arr t59 = J.It(J.Get(G_145, N.wells, ref S[490])); for (int it59 = 0; it59 < t59.n; it59++) { Val sp_151 = t59.a[it59];
{ if ((!J.T(J.Get(sp_151, N.lit, ref S[491])) && near_147(J.Get(sp_151, N.pos, ref S[492]), r_144, 5d))) { _ = J.M(sp_151, N.wake, ref S[493], G_145);
_ = (hit_146 = true);
}
} } }
{ Arr t60 = J.It(J.Get(G_145, N.seeds, ref S[494])); for (int it60 = 0; it60 < t60.n; it60++) { Val sd_152 = t60.a[it60];
{ if ((!J.T(J.Get(sd_152, N.grown, ref S[495])) && near_147(J.Get(sd_152, N.pos, ref S[496]), r_144, 5d))) { _ = J.M(sd_152, N.grow, ref S[497], G_145);
_ = (hit_146 = true);
}
} } }
{ Arr t61 = J.It(J.Get(G_145, N.brambles, ref S[498])); for (int it61 = 0; it61 < t61.n; it61++) { Val b_153 = t61.a[it61];
{ if ((near_147(J.Get(b_153, N.pos, ref S[499]), J.Add(r_144, (Val)(1d)), 5d) && J.T(J.M(b_153, N.douse, ref S[500])))) { _ = (hit_146 = true);
}
} } }
{ Arr t62 = J.It(J.Get(G_145, N.gloomlings, ref S[501])); for (int it62 = 0; it62 < t62.n; it62++) { Val g_154 = t62.a[it62];
{ if ((!J.T(J.Get(g_154, N.dead, ref S[502])) && near_147(J.Get(g_154, N.pos, ref S[503]), J.Add(r_144, (Val)(0.6d)), 5d))) { _ = J.Set(g_154, N.soak, ref S[504], 5d);
_ = J.Set(g_154, N.hitT, ref S[505], 0.2d);
_ = (hit_146 = true);
if ((J.T((J.NN(out Val t63, J.Get(G_145, N.charms, ref S[506])) ? J.M(t63, N.on, ref S[507], "rime") : default(Val))) && !(J.N(J.Get(g_154, N.frozen, ref S[509])) > 0d))) { _ = J.M(g_154, N.freeze, ref S[510], G_145);
}
}
} } }
if (J.T(J.M(J.Get(G_145, N.quests, ref S[511]), N.waterAt, ref S[512], pos_143, r_144))) { _ = (hit_146 = true);
}
if (J.T(J.M(J.Get(G_145, N.wonders, ref S[513]), N.waterAt, ref S[514], pos_143, r_144))) { _ = (hit_146 = true);
}
if (J.T(J.M(J.Get(G_145, N.cinder, ref S[515]), N.waterAt, ref S[516], pos_143, r_144))) { _ = (hit_146 = true);
}
if (J.T(J.M(J.Get(G_145, N.cisles, ref S[517]), N.waterAt, ref S[518], pos_143, r_144))) { _ = (hit_146 = true);
}
{ Arr t64 = J.It(J.Get(G_145, N.extras, ref S[519])); for (int it64 = 0; it64 < t64.n; it64++) { Val m_155 = t64.a[it64];
{ if (J.T(J.M(m_155, N.waterAt, ref S[520], pos_143, r_144))) { _ = (hit_146 = true);
}
} } }
if (J.T(J.M(J.Get(G_145, N.home, ref S[521]), N.waterAt, ref S[522], pos_143, r_144))) { _ = (hit_146 = true);
}
{ Arr t65 = J.It(J.Get(self, N.whirls, ref S[523])); for (int it65 = 0; it65 < t65.n; it65++) { Val w_156 = t65.a[it65];
{ if (near_147(J.Get(w_156, N.pos, ref S[524]), J.Add(r_144, (Val)(2d)), 16d)) { _ = J.Set(w_156, N.life, ref S[526], Lib.Min(J.Gn(w_156, N.life, ref S[525]), 0.05d));
_ = M_fx.burst_22(J.M(J.M(J.Get(w_156, N.pos, ref S[527]), N.clone, ref S[528]), N.setY, ref S[529], (J.Yn(J.Get(w_156, N.pos, ref S[530]), ref S[531]) + 2d)), J.O(L3, 50d, 15267071d, 7d, 1.2d, 0.9d, 4d));
_ = (hit_146 = true);
}
} } }
return (Val)(hit_146);
}
public static Val Spells_25_stone(Val self, Val x_157, Val gy_158, Val z_159) { Val G_160 = J.Get(self, N.G, ref S[532]);
bool evo_161 = !!J.T((J.NN(out Val t66, J.Get(J.Get(G_160, N.state, ref S[533]), N.evo, ref S[534])) ? J.Get(t66, N.terra, ref S[535]) : default(Val)));
_ = J.MN(self, N.raisePillar, ref S[536], J.L(x_157, gy_158, z_159, 4.7d, (evo_161 ? 2.3d : 1.75d), ((evo_161 ? 16d : 11d) * (J.T((J.NN(out Val t67, J.Get(G_160, N.charms, ref S[537])) ? J.M(t67, N.on, ref S[538], "acorn") : default(Val))) ? 2d : 1d)), ((evo_161 ? 4d : 3d) + (J.T((J.NN(out Val t68, J.Get(G_160, N.charms, ref S[539])) ? J.M(t68, N.on, ref S[540], "mill") : default(Val))) ? 1d : 0d))));
return default(Val);
}
public static Val Spells_25_raisePillar(Val self, Val[] v13) { Val x_162 = J.Arg(v13, 0);
Val gy_163 = J.Arg(v13, 1);
Val z_164 = J.Arg(v13, 2);
Val h_165 = J.Arg(v13, 3);
Val r_166 = J.Arg(v13, 4);
Val life_167 = J.Arg(v13, 5);
Val max_168 = J.Def(J.Arg(v13, 6)) ? J.Arg(v13, 6) : (Val)(3d);
Val G_169 = J.Get(self, N.G, ref S[541]);
Val up_170 = J.M(J.Get(self, N.pillars, ref S[542]), N.filter, ref S[543], J.F1((_14, p_175) => (Val)((J.Gn(p_175, N.life, ref S[545]) > 0d))));
if ((J.Len(up_170) >= J.N(max_168))) { _ = J.Set(J.At(up_170, 0d), N.life, ref S[547], Lib.Min(J.Gn(J.At(up_170, 0d), N.life, ref S[546]), 0.01d));
}
Val geo_171 = columnGeo_23(r_166, h_165);
Val mesh_172 = (Val)new Three.Mesh(geo_171, rockMat_20());
_ = J.Set(mesh_172, N.castShadow, ref S[548], true);
_ = J.Set(mesh_172, N.receiveShadow, ref S[549], true);
_ = J.Set(J.Get(mesh_172, N.rotation, ref S[551]), N.y, ref S[552], (Lib.Random() * 6d));
_ = J.M(J.Get(mesh_172, N.position, ref S[553]), N.set, ref S[554], x_162, gy_163, z_164);
_ = J.M(J.Get(G_169, N.scene, ref S[555]), N.add, ref S[556], mesh_172);
Val cap_173 = (Val)new Three.Mesh(turfGeo_24, turfMat_21());
_ = J.M(J.Get(cap_173, N.scale, ref S[557]), N.set, ref S[558], r_166, 1d, r_166);
_ = J.M(mesh_172, N.add, ref S[559], cap_173);
Val p_174 = J.O(L10, x_162, z_164, r_166, gy_163, gy_163, J.Add(gy_163, h_165), (J.N(h_165) / 0.32d), true, (J.N(gy_163) - 1d), life_167, mesh_172, true);
_ = J.M(J.Get(G_169, N.platforms, ref S[560]), N.push, ref S[561], p_174);
_ = J.M(J.Get(self, N.pillars, ref S[562]), N.push, ref S[563], p_174);
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = M_input.rumble_8(0.8d, 0.3d, 260d);
_ = J.M(G_169, N.shake, ref S[564], 0.3d);
_ = M_fx.burst_22(J.M(v3_13, N.set, ref S[565], x_162, J.Add(gy_163, (Val)(0.2d)), z_164), J.O(L11, 26d, 14272936d, 5d, 0.7d, 0.5d, true, 1d));
return p_174;
}
public static Val Spells_25_combo(Val self, Val a_176, Val b_177) { if ((J.N(J.Get(J.Get(self, N.cd, ref S[568]), N.combo, ref S[569])) > 0d)) { return (Val)(false);
}
Val G_178 = J.Get(self, N.G, ref S[570]);
Val pl_179 = J.Get(G_178, N.player, ref S[571]);
Val key_180 = comboKey_17(a_176, b_177);
Val f_181 = J.M(J.M(pl_179, N.facing, ref S[572]), N.clone, ref S[573]);
_ = J.Set(J.Get(self, N.cd, ref S[576]), N.combo, ref S[577], J.Get(COOLDOWN_15, N.combo, ref S[575]));
_ = J.Set(J.GetK(J.Get(G_178, N.wisps, ref S[579]), a_176), N.pulse, ref S[580], 1d);
_ = J.Set(J.GetK(J.Get(G_178, N.wisps, ref S[582]), b_177), N.pulse, ref S[583], 1d);
_ = M_audio.sfx_20((Val)("combo"), default(Val));
_ = M_input.rumble_8(0.7d, 0.7d, 260d);
_ = J.M(pl_179, N.oneShot, ref S[584], "Spellcast_Long", 0.5d, 2.2d);
if (J.Eq(key_180, (Val)("ember+gale"))) { Val t_182 = J.M(self, N.aim, ref S[585], 16d, true);
_ = J.M(self, N.faceTo, ref S[586], t_182);
double x_183 = (J.T(t_182) ? J.Xn(t_182, ref S[587]) : (J.Xn(J.Get(pl_179, N.pos, ref S[588]), ref S[589]) + (J.Xn(f_181, ref S[590]) * 6d)));
double z_184 = (J.T(t_182) ? J.Zn(t_182, ref S[591]) : (J.Zn(J.Get(pl_179, N.pos, ref S[592]), ref S[593]) + (J.Zn(f_181, ref S[594]) * 6d)));
double gy_185 = M_world.groundAt_144(x_183, z_184, (J.Yn(J.Get(pl_179, N.pos, ref S[595]), ref S[596]) + 3d));
if ((gy_185 == (-double.PositiveInfinity))) { _ = (gy_185 = (J.Yn(J.Get(pl_179, N.pos, ref S[597]), ref S[598]) - 1d));
}
_ = J.M(J.Get(self, N.whirls, ref S[599]), N.push, ref S[600], J.O(L12, (Val)new Three.Vector3(x_183, gy_185, z_184), 7.5d, 0d, 0d, (Val)new Three.Vector3()));
} else if (J.Eq(key_180, (Val)("gale+terra"))) { { Arr t74 = J.It(J.Get(self, N.stones, ref S[601])); for (int it74 = 0; it74 < t74.n; it74++) { Val s_190 = t74.a[it74];
{ _ = J.Set(s_190, N.life, ref S[603], Lib.Min(J.Gn(s_190, N.life, ref S[602]), 0.01d));
} } }
Val geo_186 = (Val)new Three.CylinderGeometry(2.3d, 1.2d, 0.9d, 8d);
_ = J.M(geo_186, N.translate, ref S[604], 0d, (-0.45d), 0d);
Val mesh_187 = (Val)new Three.Mesh(geo_186, rockMat_20());
_ = J.Set(mesh_187, N.castShadow, ref S[605], true);
_ = J.M(J.Get(mesh_187, N.position, ref S[606]), N.set, ref S[607], J.X(J.Get(pl_179, N.pos, ref S[608]), ref S[609]), (J.Yn(J.Get(pl_179, N.pos, ref S[610]), ref S[611]) - 0.05d), J.Z(J.Get(pl_179, N.pos, ref S[612]), ref S[613]));
_ = J.M(J.Get(G_178, N.scene, ref S[614]), N.add, ref S[615], mesh_187);
Val glow_188 = M_fx.glowSprite_24((Val)(8382207d), 6d, 0.6d);
_ = J.Set(J.Get(glow_188, N.position, ref S[617]), N.y, ref S[618], (-1d));
_ = J.M(mesh_187, N.add, ref S[619], glow_188);
Val s_189 = J.O(L13, J.X(J.Get(pl_179, N.pos, ref S[620]), ref S[621]), J.Z(J.Get(pl_179, N.pos, ref S[622]), ref S[623]), 2.3d, (J.Yn(J.Get(pl_179, N.pos, ref S[624]), ref S[625]) - 0.05d), (J.Yn(J.Get(pl_179, N.pos, ref S[626]), ref S[627]) - 1.2d), (J.Xn(f_181, ref S[628]) * 8.5d), (J.Zn(f_181, ref S[629]) * 8.5d), 2.4d, true, 6.5d, mesh_187);
_ = J.M(J.Get(G_178, N.platforms, ref S[630]), N.push, ref S[631], s_189);
_ = J.M(J.Get(self, N.stones, ref S[632]), N.push, ref S[633], s_189);
_ = J.Set(J.Get(pl_179, N.vel, ref S[635]), N.y, ref S[636], 0d);
} else if (J.Eq(key_180, (Val)("ember+terra"))) { Val mesh_191 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.25d, 0d), M_shaders.shiny_9(J.O(L14, 3811878d, 16734746d, 1.3d, true, 0.8d)));
_ = J.Set(mesh_191, N.castShadow, ref S[637], true);
_ = J.M(J.Get(G_178, N.scene, ref S[638]), N.add, ref S[639], mesh_191);
Val glow_192 = M_fx.glowSprite_24((Val)(16742954d), 7d, 0.6d);
_ = J.M(mesh_191, N.add, ref S[640], glow_192);
_ = J.M(J.Get(self, N.meteors, ref S[641]), N.push, ref S[642], J.O(L15, (Val)new Three.Vector3((J.Xn(J.Get(pl_179, N.pos, ref S[643]), ref S[644]) + (J.Xn(f_181, ref S[645]) * 2d)), (J.Yn(J.Get(pl_179, N.pos, ref S[646]), ref S[647]) + 1.4d), (J.Zn(J.Get(pl_179, N.pos, ref S[648]), ref S[649]) + (J.Zn(f_181, ref S[650]) * 2d))), J.M(f_181, N.clone, ref S[651]), 15d, 3d, 3.4d, mesh_191, Lib.New_Set()));
} else if (J.Eq(key_180, (Val)("ember+tide"))) { Val base_193 = J.M(J.Get(pl_179, N.pos, ref S[652]), N.clone, ref S[653]);
_ = J.Set(J.Get(pl_179, N.vel, ref S[655]), N.y, ref S[656], 26d);
_ = J.Set(pl_179, N.grounded, ref S[657], false);
_ = J.Set(pl_179, N.standingOn, ref S[658], Val.Null);
_ = J.Set(pl_179, N.launched, ref S[659], true);
_ = J.Set(pl_179, N.airT, ref S[660], 0.2d);
_ = J.Set(pl_179, N.coyote, ref S[661], 0d);
_ = J.M(J.Get(self, N.geysers, ref S[662]), N.push, ref S[663], J.O(L16, base_193, 0d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_178, N.shake, ref S[664], 0.5d);
_ = J.M(self, N.waterAt, ref S[665], base_193, 4d);
{ Arr t78 = J.It(J.Get(G_178, N.gloomlings, ref S[666])); for (int it78 = 0; it78 < t78.n; it78++) { Val g_194 = t78.a[it78];
{ if ((!J.T(J.Get(g_194, N.dead, ref S[667])) && (J.N(J.M(J.Get(g_194, N.pos, ref S[670]), N.distanceTo, ref S[671], base_193)) < 6.5d))) { _ = J.M(g_194, N.damage, ref S[672], 1d, base_193, G_178, 7d);
if (!J.T(J.Get(g_194, N.dead, ref S[673]))) { _ = J.Set(J.Get(g_194, N.vel, ref S[675]), N.y, ref S[676], 14d);
_ = J.Set(g_194, N.air, ref S[677], true);
_ = J.Set(g_194, N.soak, ref S[678], 5d);
}
}
} } }
} else if (J.Eq(key_180, (Val)("gale+tide"))) { _ = J.Set(self, N.frost, ref S[681], J.O(L17, 6d, (J.Yn(J.Get(pl_179, N.pos, ref S[679]), ref S[680]) - 0.02d), 1000000000d, 1000000000d));
if (!J.T(J.Get(pl_179, N.grounded, ref S[682]))) { _ = J.Set(J.Get(pl_179, N.vel, ref S[686]), N.y, ref S[687], Lib.Max(J.Yn(J.Get(pl_179, N.vel, ref S[684]), ref S[685]), 0d));
}
_ = M_audio.sfx_20((Val)("ice"), default(Val));
} else if (J.Eq(key_180, (Val)("terra+tide"))) { double bx_195 = (J.Xn(J.Get(pl_179, N.pos, ref S[688]), ref S[689]) + (J.Xn(f_181, ref S[690]) * 2.6d));
double bz_196 = (J.Zn(J.Get(pl_179, N.pos, ref S[691]), ref S[692]) + (J.Zn(f_181, ref S[693]) * 2.6d));
double gy_197 = M_world.groundAt_144(bx_195, bz_196, (J.Yn(J.Get(pl_179, N.pos, ref S[694]), ref S[695]) + 1.5d));
if (((gy_197 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_179, N.pos, ref S[698]), ref S[699]) - gy_197) > 12d))) { _ = J.Set(J.Get(self, N.cd, ref S[701]), N.combo, ref S[702], 0.4d);
_ = M_fx.burst_22(J.Get(pl_179, N.pos, ref S[703]), J.O(L2, 10d, 10217594d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.endBloom, ref S[704]);
Val grp_198 = (Val)new Three.Group();
_ = J.M(J.Get(grp_198, N.position, ref S[705]), N.set, ref S[706], bx_195, gy_197, bz_196);
double H_199 = 12.6d;
Val sg_200 = (Val)new Three.CylinderGeometry(0.3d, 0.55d, H_199, 7d);
_ = J.M(sg_200, N.translate, ref S[707], 0d, (H_199 / 2d), 0d);
Val stalk_201 = (Val)new Three.Mesh(sg_200, (Val)new Three.MeshLambertMaterial(J.O(L18, 5221962d)));
_ = J.Set(stalk_201, N.castShadow, ref S[708], true);
_ = J.M(grp_198, N.add, ref S[709], stalk_201);
Val top_202 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.9d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L19, 16752324d, 5579315d, true)));
_ = J.Set(J.Get(top_202, N.position, ref S[711]), N.y, ref S[712], (H_199 + 0.5d));
_ = J.M(grp_198, N.add, ref S[713], top_202);
Val leafGeo_203 = (Val)new Three.CylinderGeometry(1.6d, 1.1d, 0.3d, 8d);
Val leafMat_204 = (Val)new Three.MeshLambertMaterial(J.O(L20, 8313175d, true));
Val leaves_205 = J.A();
double a0_206 = Lib.Atan2((J.Zn(J.Get(pl_179, N.pos, ref S[714]), ref S[715]) - bz_196), (J.Xn(J.Get(pl_179, N.pos, ref S[716]), ref S[717]) - bx_195));
{ double i_207 = 0d;
for (; (i_207 < 5d); i_207++) { { double a_208 = (a0_206 + (i_207 * 1.75d));
double h_209 = (2.3d * (i_207 + 1d));
Val m_210 = (Val)new Three.Mesh(leafGeo_203, leafMat_204);
_ = J.Set(m_210, N.castShadow, ref S[718], true);
_ = J.Set(m_210, N.receiveShadow, ref S[719], true);
_ = J.M(J.Get(m_210, N.position, ref S[720]), N.set, ref S[721], (Lib.Cos(a_208) * 2.3d), (h_209 - 0.15d), (Lib.Sin(a_208) * 2.3d));
_ = J.M(grp_198, N.add, ref S[722], m_210);
Val pf_211 = J.O(L21, (bx_195 + (Lib.Cos(a_208) * 2.3d)), (bz_196 + (Lib.Sin(a_208) * 2.3d)), 1.6d, gy_197, (gy_197 - 0.4d), true, h_209);
_ = J.M(J.Get(G_178, N.platforms, ref S[723]), N.push, ref S[724], pf_211);
_ = J.M(leaves_205, N.push, ref S[725], pf_211);
} } }
_ = J.Set(J.Get(grp_198, N.scale, ref S[727]), N.y, ref S[728], 0.01d);
_ = J.M(J.Get(G_178, N.scene, ref S[729]), N.add, ref S[730], grp_198);
_ = J.Set(self, N.bloom, ref S[731], J.O(L22, grp_198, leaves_205, gy_197, 0d, 24d));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = J.M(self, N.waterAt, ref S[732], (Val)new Three.Vector3(bx_195, gy_197, bz_196), 3d);
}





return (Val)(true);
}
public static Val Spells_25_endBloom(Val self) { Val b_212 = J.Get(self, N.bloom, ref S[733]);
if (!J.T(b_212)) { return default(Val);
}
Val G_213 = J.Get(self, N.G, ref S[734]);
{ Arr t84 = J.It(J.Get(b_212, N.leaves, ref S[735])); for (int it84 = 0; it84 < t84.n; it84++) { Val l_214 = t84.a[it84];
{ double i_215 = J.N(J.M(J.Get(G_213, N.platforms, ref S[736]), N.indexOf, ref S[737], l_214));
if ((i_215 >= 0d)) { _ = J.M(J.Get(G_213, N.platforms, ref S[738]), N.splice, ref S[739], i_215, 1d);
}
} } }
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(b_212, N.grp, ref S[740]), N.position, ref S[741]), N.clone, ref S[742]), N.setY, ref S[743], J.Add(J.Get(b_212, N.gy, ref S[744]), (Val)(6d))), J.O(L2, 40d, 10217594d, 6d, 0.8d, 0.5d));
_ = J.M(J.Get(G_213, N.scene, ref S[745]), N.remove, ref S[746], J.Get(b_212, N.grp, ref S[747]));
_ = J.Set(self, N.bloom, ref S[748], Val.Null);
return default(Val);
}
public static Val Spells_25_fireAt(Val self, Val pos_216, Val r_217, Val dmg_218, Val p17_3) { Val heavy_219 = J.Def(p17_3) ? p17_3 : (Val)(false);
Val G_220 = J.Get(self, N.G, ref S[749]);
bool hit_221 = false;
{ Arr t85 = J.It(J.Get(G_220, N.fires, ref S[750])); for (int it85 = 0; it85 < t85.n; it85++) { Val b_222 = t85.a[it85];
{ if (((!J.T(J.Get(b_222, N.lit, ref S[751])) || J.T(J.Get(b_222, N.minor, ref S[752]))) && (J.N(J.M(J.Get(b_222, N.top, ref S[755]), N.distanceTo, ref S[756], pos_216)) < J.N(J.Add(r_217, (Val)(1.2d)))))) { _ = J.M(b_222, N.light, ref S[757], G_220);
_ = (hit_221 = true);
}
} } }
{ Arr t86 = J.It(J.Get(G_220, N.brambles, ref S[758])); for (int it86 = 0; it86 < t86.n; it86++) { Val b_223 = t86.a[it86];
{ if (((J.Eq(J.Get(b_223, N.state, ref S[759]), (Val)(0d)) && (Lib.Hypot((J.Xn(J.Get(b_223, N.pos, ref S[766]), ref S[767]) - J.Xn(pos_216, ref S[768])), (J.Zn(J.Get(b_223, N.pos, ref S[769]), ref S[770]) - J.Zn(pos_216, ref S[771]))) < J.N(J.Add(r_217, (Val)(1.3d))))) && (Math.Abs(((J.Yn(J.Get(b_223, N.pos, ref S[775]), ref S[776]) + 1.5d) - J.Yn(pos_216, ref S[777]))) < J.N(J.Add(r_217, (Val)(2.5d)))))) { _ = J.M(b_223, N.ignite, ref S[778]);
_ = (hit_221 = true);
}
} } }
if (J.T(J.M(J.Get(G_220, N.quests, ref S[779]), N.fireAt, ref S[780], pos_216, r_217, dmg_218))) { _ = (hit_221 = true);
}
if (J.T(J.M(J.Get(G_220, N.wonders, ref S[781]), N.fireAt, ref S[782], pos_216, r_217))) { _ = (hit_221 = true);
}
if (J.T(J.M(J.Get(G_220, N.cinder, ref S[783]), N.fireAt, ref S[784], pos_216, r_217))) { _ = (hit_221 = true);
}
if (J.T(J.M(J.Get(G_220, N.cisles, ref S[785]), N.fireAt, ref S[786], pos_216, r_217))) { _ = (hit_221 = true);
}
{ Arr t87 = J.It(J.Get(G_220, N.extras, ref S[787])); for (int it87 = 0; it87 < t87.n; it87++) { Val m_224 = t87.a[it87];
{ if (J.T(J.M(m_224, N.fireAt, ref S[788], pos_216, r_217))) { _ = (hit_221 = true);
}
} } }
if (J.T(J.M(J.Get(G_220, N.home, ref S[789]), N.fireAt, ref S[790], pos_216, r_217))) { _ = (hit_221 = true);
}
_ = J.Set(self, N.hitKind, ref S[791], "fire");
if (J.T(dmg_218)) { { Arr t88 = J.It(J.Get(G_220, N.gloomlings, ref S[792])); for (int it88 = 0; it88 < t88.n; it88++) { Val g_225 = t88.a[it88];
{ if (((!J.T(J.Get(g_225, N.dead, ref S[793])) && (Lib.Hypot((J.Xn(J.Get(g_225, N.pos, ref S[800]), ref S[801]) - J.Xn(pos_216, ref S[802])), (J.Zn(J.Get(g_225, N.pos, ref S[803]), ref S[804]) - J.Zn(pos_216, ref S[805]))) < J.N(J.Add(r_217, (Val)(0.9d))))) && (Math.Abs(((J.Yn(J.Get(g_225, N.pos, ref S[809]), ref S[810]) + 0.8d) - J.Yn(pos_216, ref S[811]))) < J.N(J.Add(r_217, (Val)(1.4d)))))) { _ = J.M(g_225, N.damage, ref S[812], dmg_218, pos_216, G_220, 9d, heavy_219);
_ = (hit_221 = true);
}
} } }
}
_ = J.Set(self, N.hitKind, ref S[813], Val.Null);
return (Val)(hit_221);
}
public static Val Spells_25_sideHit(Val self, Val b_226) { Val G_227 = J.Get(self, N.G, ref S[814]);
Val best_228 = Val.Null;
double bd_229 = 14d;
{ Arr t89 = J.It(J.Get(G_227, N.gloomlings, ref S[815])); for (int it89 = 0; it89 < t89.n; it89++) { Val g_230 = t89.a[it89];
{ if ((J.T(J.Get(g_230, N.dead, ref S[816])) || (J.T(J.Get(g_230, N.boss, ref S[817])) && !J.Eq(J.Get(g_230, N.state, ref S[818]), (Val)("exposed"))))) { continue;
}
double dx_231 = (J.Xn(J.Get(g_230, N.pos, ref S[819]), ref S[820]) - J.Xn(J.Get(b_226, N.pos, ref S[821]), ref S[822]));
double dz_232 = (J.Zn(J.Get(g_230, N.pos, ref S[823]), ref S[824]) - J.Zn(J.Get(b_226, N.pos, ref S[825]), ref S[826]));
double d_233 = Lib.Hypot(dx_231, dz_232);
if (((d_233 < bd_229) && (((dx_231 * J.Xn(J.Get(b_226, N.vel, ref S[831]), ref S[832])) + (dz_232 * J.Zn(J.Get(b_226, N.vel, ref S[833]), ref S[834]))) > 0d))) { _ = (bd_229 = d_233);
_ = (best_228 = g_230);
}
} } }
if (J.T(best_228)) { double sp_234 = J.N(J.M(J.Get(b_226, N.vel, ref S[835]), N.length, ref S[836]));
_ = J.M(J.M(J.M(v3_13, N.set, ref S[837], (J.Xn(J.Get(best_228, N.pos, ref S[838]), ref S[839]) - J.Xn(J.Get(b_226, N.pos, ref S[840]), ref S[841])), ((J.Yn(J.Get(best_228, N.pos, ref S[842]), ref S[843]) + 0.8d) - J.Yn(J.Get(b_226, N.pos, ref S[844]), ref S[845])), (J.Zn(J.Get(best_228, N.pos, ref S[846]), ref S[847]) - J.Zn(J.Get(b_226, N.pos, ref S[848]), ref S[849]))), N.normalize, ref S[850]), N.multiplyScalar, ref S[851], sp_234);
_ = J.M(J.M(J.Get(b_226, N.vel, ref S[852]), N.lerp, ref S[853], v3_13, 0.18d), N.setLength, ref S[854], sp_234);
}
{ Arr t90 = J.It(J.Get(G_227, N.gloomlings, ref S[855])); for (int it90 = 0; it90 < t90.n; it90++) { Val g_235 = t90.a[it90];
{ if (((!J.T(J.Get(g_235, N.dead, ref S[856])) && (Lib.Hypot((J.Xn(J.Get(g_235, N.pos, ref S[865]), ref S[866]) - J.Xn(J.Get(b_226, N.pos, ref S[867]), ref S[868])), (J.Zn(J.Get(g_235, N.pos, ref S[869]), ref S[870]) - J.Zn(J.Get(b_226, N.pos, ref S[871]), ref S[872]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_235, N.pos, ref S[877]), ref S[878]) + 0.8d) - J.Yn(J.Get(b_226, N.pos, ref S[879]), ref S[880]))) < 1.6d))) { _ = J.Set(self, N.hitKind, ref S[881], "fire");
_ = J.M(g_235, N.damage, ref S[882], 1d, J.Get(b_226, N.pos, ref S[883]), G_227, 7d);
_ = J.Set(self, N.hitKind, ref S[884], Val.Null);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Spells_25_update(Val self, Val dt_236) { Val G_237 = J.Get(self, N.G, ref S[885]);
Val pl_238 = J.Get(G_237, N.player, ref S[886]);
{ Arr t91 = J.Walk(J.Get(self, N.cd, ref S[887])); for (int it91 = 0; it91 < t91.n; it91++) { string k_239 = J.S(t91.a[it91]);
{ _ = J.SetK(J.Get(self, N.cd, ref S[893]), k_239, Lib.Max(0d, (J.N(J.GetK(J.Get(self, N.cd, ref S[889]), k_239)) - (((J.N(dt_236) * (J.NN(out Val t93, J.Get(G_237, N.cdRate, ref S[890])) ? J.N(t93) : 1d)) * ((k_239 == "combo") ? (J.NN(out Val t94, J.Get(G_237, N.comboRate, ref S[891])) ? J.N(t94) : 1d) : 1d)) * (((k_239 == "tide") && J.T(J.Get(G_237, N.gourd, ref S[892]))) ? 2d : 1d)))));
} } }
{ double i_240 = (J.Len(J.Get(self, N.splashes, ref S[894])) - 1d);
for (; (i_240 >= 0d); i_240--) { { Val b_241 = default(Val);
b_241 = J.At(J.Get(self, N.splashes, ref S[895]), i_240);
_ = J.Set(b_241, N.life, ref S[897], (J.Gn(b_241, N.life, ref S[896]) - J.N(dt_236)));
_ = J.Set(J.Tmp(out Val t95, J.Get(b_241, N.vel, ref S[898])), N.y, ref S[900], (J.Yn(t95, ref S[899]) - (26d * J.N(dt_236))));
_ = J.M(J.Get(b_241, N.pos, ref S[901]), N.addScaledVector, ref S[902], J.Get(b_241, N.vel, ref S[903]), dt_236);
_ = J.M(J.Get(J.Get(b_241, N.spr, ref S[904]), N.position, ref S[905]), N.copy, ref S[906], J.Get(b_241, N.pos, ref S[907]));
_ = M_fx.spawn_19(J.Get(b_241, N.pos, ref S[908]), J.O(L6, ((Lib.Random() - 0.5d) * 1.5d), Lib.Random(), ((Lib.Random() - 0.5d) * 1.5d)), J.O(L23, 9422079d, 0.4d, 0.4d, 6d));
bool floor_242 = (J.Yn(J.Get(b_241, N.pos, ref S[917]), ref S[918]) < (M_world.groundAt_144(J.Xn(J.Get(b_241, N.pos, ref S[919]), ref S[920]), J.Zn(J.Get(b_241, N.pos, ref S[921]), ref S[922]), (J.Yn(J.Get(b_241, N.pos, ref S[923]), ref S[924]) + 2.5d)) + 0.15d));
bool hit_243 = ((floor_242 || (J.Gn(b_241, N.life, ref S[926]) <= 0d)) || (J.Yn(J.Get(b_241, N.pos, ref S[929]), ref S[930]) < (-40d)));
if (!hit_243) { { Arr t96 = J.It(J.Get(G_237, N.wells, ref S[931])); for (int it96 = 0; it96 < t96.n; it96++) { Val sp_244 = t96.a[it96];
{ if ((J.N(J.M(J.Get(sp_244, N.top, ref S[935]), N.distanceTo, ref S[936], J.Get(b_241, N.pos, ref S[937]))) < 1.7d)) { _ = (hit_243 = true);
}
} } }
{ Arr t97 = J.It(J.Get(J.Get(G_237, N.quests, ref S[938]), N.charges, ref S[939])); for (int it97 = 0; it97 < t97.n; it97++) { Val c_245 = t97.a[it97];
{ if ((!J.Eq(J.Get(c_245, N.kind, ref S[940]), (Val)("wind")) && (J.N(J.M(J.Get(c_245, N.top, ref S[944]), N.distanceTo, ref S[945], J.Get(b_241, N.pos, ref S[946]))) < 1.7d))) { _ = (hit_243 = true);
}
} } }
if (((((J.T(J.M(J.Get(G_237, N.quests, ref S[947]), N.solidHit, ref S[948], J.Get(b_241, N.pos, ref S[949]))) || J.T(J.M(J.Get(G_237, N.wonders, ref S[950]), N.solidHit, ref S[951], J.Get(b_241, N.pos, ref S[952])))) || J.T(J.M(J.Get(G_237, N.cinder, ref S[953]), N.solidHit, ref S[954], J.Get(b_241, N.pos, ref S[955])))) || J.T(J.M(J.Get(G_237, N.cisles, ref S[956]), N.solidHit, ref S[957], J.Get(b_241, N.pos, ref S[958])))) || J.T(J.M(J.Get(G_237, N.extras, ref S[959]), N.some, ref S[960], J.F1((_20, m_246) => J.M(m_246, N.solidHit, ref S[961], J.Get(b_241, N.pos, ref S[962]))))))) { _ = (hit_243 = true);
}
{ Arr t98 = J.It(J.Get(J.Get(G_237, N.quests, ref S[963]), N.nests, ref S[964])); for (int it98 = 0; it98 < t98.n; it98++) { Val n_247 = t98.a[it98];
{ if ((!J.T(J.Get(n_247, N.dead, ref S[965])) && (J.N(J.M(J.Get(n_247, N.top, ref S[969]), N.distanceTo, ref S[970], J.Get(b_241, N.pos, ref S[971]))) < 2.2d))) { _ = (hit_243 = true);
}
} } }
{ Arr t99 = J.It(J.Get(G_237, N.seeds, ref S[972])); for (int it99 = 0; it99 < t99.n; it99++) { Val sd_248 = t99.a[it99];
{ if ((!J.T(J.Get(sd_248, N.grown, ref S[973])) && (J.N(J.M(J.Get(sd_248, N.pos, ref S[977]), N.distanceTo, ref S[978], J.Get(b_241, N.pos, ref S[979]))) < 1.6d))) { _ = (hit_243 = true);
}
} } }
{ Arr t100 = J.It(J.Get(G_237, N.gloomlings, ref S[980])); for (int it100 = 0; it100 < t100.n; it100++) { Val g_249 = t100.a[it100];
{ if (((!J.T(J.Get(g_249, N.dead, ref S[981])) && (Lib.Hypot((J.Xn(J.Get(g_249, N.pos, ref S[990]), ref S[991]) - J.Xn(J.Get(b_241, N.pos, ref S[992]), ref S[993])), (J.Zn(J.Get(g_249, N.pos, ref S[994]), ref S[995]) - J.Zn(J.Get(b_241, N.pos, ref S[996]), ref S[997]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_249, N.pos, ref S[1002]), ref S[1003]) + 0.8d) - J.Yn(J.Get(b_241, N.pos, ref S[1004]), ref S[1005]))) < 1.4d))) { _ = (hit_243 = true);
}
} } }
}
if ((((hit_243 && floor_242) && (J.N(J.Get(b_241, N.bounce, ref S[1007])) > 0d)) && (J.Gn(b_241, N.life, ref S[1009]) > 0d))) { _ = (J.N(J.Set(b_241, N.bounce, ref S[1011], J.N(J.Get(b_241, N.bounce, ref S[1010])) - 1d)) + 1d);
_ = J.M(self, N.waterAt, ref S[1012], J.Get(b_241, N.pos, ref S[1013]), J.Get(b_241, N.r, ref S[1014]));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.Get(b_241, N.pos, ref S[1015]), J.O(L24, 20d, 9422079d, 5d, 0.5d, 0.4d, 3d, 16d));
_ = J.Set(J.Get(b_241, N.pos, ref S[1023]), N.y, ref S[1024], (M_world.groundAt_144(J.Xn(J.Get(b_241, N.pos, ref S[1017]), ref S[1018]), J.Zn(J.Get(b_241, N.pos, ref S[1019]), ref S[1020]), (J.Yn(J.Get(b_241, N.pos, ref S[1021]), ref S[1022]) + 2.5d)) + 0.2d));
_ = J.Set(J.Get(b_241, N.vel, ref S[1026]), N.y, ref S[1027], 9d);
_ = J.Set(J.Tmp(out Val t103, J.Get(b_241, N.vel, ref S[1028])), N.x, ref S[1030], (J.Xn(t103, ref S[1029]) * 0.6d));
_ = J.Set(J.Tmp(out Val t104, J.Get(b_241, N.vel, ref S[1031])), N.z, ref S[1033], (J.Zn(t104, ref S[1032]) * 0.6d));
continue;
}
if (hit_243) { _ = J.M(self, N.waterAt, ref S[1034], J.Get(b_241, N.pos, ref S[1035]), (J.T(out double t105, J.Gn(b_241, N.r, ref S[1036])) ? t105 : 3d));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.Get(b_241, N.pos, ref S[1037]), J.O(L24, 26d, 9422079d, 6d, 0.6d, 0.45d, 3d, 16d));
_ = J.M(J.Get(G_237, N.scene, ref S[1038]), N.remove, ref S[1039], J.Get(b_241, N.spr, ref S[1040]));
_ = J.M(J.Get(self, N.splashes, ref S[1041]), N.splice, ref S[1042], i_240, 1d);
}
} } }
{ double i_250 = (J.Len(J.Get(self, N.geysers, ref S[1043])) - 1d);
for (; (i_250 >= 0d); i_250--) { { Val g_251 = J.At(J.Get(self, N.geysers, ref S[1044]), i_250);
_ = J.Set(g_251, N.t, ref S[1046], J.Add(J.Get(g_251, N.t, ref S[1045]), dt_236));
{ double k_252 = 0d;
for (; (k_252 < 8d); k_252++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1047], (J.Xn(J.Get(g_251, N.pos, ref S[1048]), ref S[1049]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(g_251, N.pos, ref S[1050]), ref S[1051]) + (Lib.Random() * 2d)), (J.Zn(J.Get(g_251, N.pos, ref S[1052]), ref S[1053]) + ((Lib.Random() - 0.5d) * 1.6d))), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (14d + (Lib.Random() * 12d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L7, ((Lib.Random() < 0.7d) ? 15398655d : 10473727d), 0.9d, 0.9d, 1.2d));
} } }
if ((J.N(J.Get(g_251, N.t, ref S[1055])) > 0.9d)) { _ = J.M(J.Get(self, N.geysers, ref S[1056]), N.splice, ref S[1057], i_250, 1d);
}
} } }
if (J.T(J.Get(self, N.frost, ref S[1058]))) { Val fr_253 = J.Get(self, N.frost, ref S[1059]);
_ = J.Set(fr_253, N.t, ref S[1061], (J.N(J.Get(fr_253, N.t, ref S[1060])) - J.N(dt_236)));
if ((J.T(J.Get(pl_238, N.grounded, ref S[1062])) && !(J.T(J.Get(pl_238, N.standingOn, ref S[1063])) && J.T(J.Get(J.Get(pl_238, N.standingOn, ref S[1064]), N.ice, ref S[1065]))))) { _ = J.Set(fr_253, N.y, ref S[1068], (J.Yn(J.Get(pl_238, N.pos, ref S[1066]), ref S[1067]) - 0.02d));
}
if (((Lib.Hypot((J.Xn(J.Get(pl_238, N.pos, ref S[1075]), ref S[1076]) - J.Gn(fr_253, N.lx, ref S[1077])), (J.Zn(J.Get(pl_238, N.pos, ref S[1078]), ref S[1079]) - J.Gn(fr_253, N.lz, ref S[1080]))) > 1.15d) && (J.Yn(J.Get(pl_238, N.pos, ref S[1084]), ref S[1085]) > (J.Yn(fr_253, ref S[1086]) - 1.2d)))) { Val f_254 = J.M(pl_238, N.facing, ref S[1087]);
double x_255 = (J.Xn(J.Get(pl_238, N.pos, ref S[1088]), ref S[1089]) + (J.Xn(f_254, ref S[1090]) * 0.7d));
double z_256 = (J.Zn(J.Get(pl_238, N.pos, ref S[1091]), ref S[1092]) + (J.Zn(f_254, ref S[1093]) * 0.7d));
_ = J.Set(fr_253, N.lx, ref S[1096], J.X(J.Get(pl_238, N.pos, ref S[1094]), ref S[1095]));
_ = J.Set(fr_253, N.lz, ref S[1099], J.Z(J.Get(pl_238, N.pos, ref S[1097]), ref S[1098]));
Val mesh_257 = (Val)new Three.Mesh(J.Get(self, N.iceGeo, ref S[1100]), J.Get(self, N.iceMat, ref S[1101]));
_ = J.M(J.Get(mesh_257, N.position, ref S[1102]), N.set, ref S[1103], x_255, J.Y(fr_253, ref S[1104]), z_256);
_ = J.Set(J.Get(mesh_257, N.rotation, ref S[1106]), N.y, ref S[1107], (Lib.Random() * 6d));
_ = J.Set(mesh_257, N.receiveShadow, ref S[1108], true);
_ = J.M(J.Get(G_237, N.scene, ref S[1109]), N.add, ref S[1110], mesh_257);
Val pf_258 = J.O(L25, x_255, z_256, 1.95d, J.Y(fr_253, ref S[1111]), (J.Yn(fr_253, ref S[1112]) - 0.5d), true, true, 7d, mesh_257);
_ = J.M(J.Get(G_237, N.platforms, ref S[1113]), N.push, ref S[1114], pf_258);
_ = J.M(J.Get(self, N.ices, ref S[1115]), N.push, ref S[1116], pf_258);
{ double k_259 = 0d;
for (; (k_259 < 4d); k_259++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1117], (x_255 + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(fr_253, ref S[1118]) + 0.2d), (z_256 + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, 1.5d, 0d), J.O(L26, 14677759d, 0.6d, 0.25d));
} } }
}
if ((J.N(J.Get(fr_253, N.t, ref S[1120])) <= 0d)) { _ = J.Set(self, N.frost, ref S[1121], Val.Null);
}
}
{ double i_260 = (J.Len(J.Get(self, N.ices, ref S[1122])) - 1d);
for (; (i_260 >= 0d); i_260--) { { Val c_261 = J.At(J.Get(self, N.ices, ref S[1123]), i_260);
_ = J.Set(c_261, N.life, ref S[1125], (J.Gn(c_261, N.life, ref S[1124]) - J.N(dt_236)));
if ((J.Gn(c_261, N.life, ref S[1127]) < 0.6d)) { _ = J.M(J.Get(J.Get(c_261, N.mesh, ref S[1128]), N.scale, ref S[1129]), N.setScalar, ref S[1130], Lib.Max(0.01d, (J.Gn(c_261, N.life, ref S[1131]) / 0.6d)));
}
if ((J.Gn(c_261, N.life, ref S[1133]) <= 0d)) { _ = J.Set(c_261, N.solid, ref S[1134], false);
_ = J.M(J.Get(G_237, N.scene, ref S[1135]), N.remove, ref S[1136], J.Get(c_261, N.mesh, ref S[1137]));
_ = J.M(J.Get(G_237, N.platforms, ref S[1138]), N.splice, ref S[1139], J.M(J.Get(G_237, N.platforms, ref S[1140]), N.indexOf, ref S[1141], c_261), 1d);
_ = J.M(J.Get(self, N.ices, ref S[1142]), N.splice, ref S[1143], i_260, 1d);
}
} } }
if (J.T(J.Get(self, N.bloom, ref S[1144]))) { Val b_262 = J.Get(self, N.bloom, ref S[1145]);
_ = J.Set(b_262, N.t, ref S[1147], J.Add(J.Get(b_262, N.t, ref S[1146]), dt_236));
_ = J.Set(b_262, N.life, ref S[1149], (J.Gn(b_262, N.life, ref S[1148]) - J.N(dt_236)));
double e_263 = (1d - Lib.Pow((1d - Lib.Min(1d, (J.N(J.Get(b_262, N.t, ref S[1150])) / 0.7d))), 3d));
_ = J.Set(J.Get(J.Get(b_262, N.grp, ref S[1153]), N.scale, ref S[1154]), N.y, ref S[1155], Lib.Max(0.01d, e_263));
{ Arr t108 = J.It(J.Get(b_262, N.leaves, ref S[1156])); for (int it108 = 0; it108 < t108.n; it108++) { Val l_264 = t108.a[it108];
{ _ = J.Set(l_264, N.top, ref S[1159], J.Add(J.Get(b_262, N.gy, ref S[1157]), (Val)((J.N(J.Get(l_264, N.h, ref S[1158])) * e_263))));
_ = J.Set(l_264, N.bottom, ref S[1161], (J.N(J.Get(l_264, N.top, ref S[1160])) - 0.4d));
} } }
if ((J.Gn(b_262, N.life, ref S[1163]) < 1.5d)) { _ = J.Set(J.Get(J.Get(b_262, N.grp, ref S[1167]), N.rotation, ref S[1168]), N.z, ref S[1169], (Lib.Sin((J.Gn(b_262, N.life, ref S[1166]) * 30d)) * 0.01d));
}
if ((J.Gn(b_262, N.life, ref S[1171]) <= 0d)) { _ = J.M(self, N.endBloom, ref S[1172]);
}
}
{ double i_265 = (J.Len(J.Get(self, N.bolts, ref S[1173])) - 1d);
for (; (i_265 >= 0d); i_265--) { { Val b_266 = J.At(J.Get(self, N.bolts, ref S[1174]), i_265);
_ = J.Set(b_266, N.life, ref S[1176], (J.Gn(b_266, N.life, ref S[1175]) - J.N(dt_236)));
_ = J.M(J.Get(b_266, N.pos, ref S[1177]), N.addScaledVector, ref S[1178], J.Get(b_266, N.vel, ref S[1179]), dt_236);
_ = J.M(J.Get(J.Get(b_266, N.spr, ref S[1180]), N.position, ref S[1181]), N.copy, ref S[1182], J.Get(b_266, N.pos, ref S[1183]));
_ = J.M(J.Get(J.Get(b_266, N.spr, ref S[1184]), N.scale, ref S[1185]), N.setScalar, ref S[1186], (1.6d + (Lib.Random() * 0.5d)));
{ double k_269 = 0d;
for (; (k_269 < 2d); k_269++) { { _ = M_fx.spawn_19(J.Get(b_266, N.pos, ref S[1187]), J.O(L6, ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d)), J.O(L26, (J.T(k_269) ? 16765040d : 16742954d), 0.35d, 0.4d));
} } }
Val hit_267 = (J.T(J.Get(b_266, N.side, ref S[1188])) ? J.M(self, N.sideHit, ref S[1189], b_266) : J.M(self, N.fireAt, ref S[1190], J.Get(b_266, N.pos, ref S[1191]), 0.5d, 1d));
bool ground_268 = (J.Yn(J.Get(b_266, N.pos, ref S[1200]), ref S[1201]) < (M_world.groundAt_144(J.Xn(J.Get(b_266, N.pos, ref S[1202]), ref S[1203]), J.Zn(J.Get(b_266, N.pos, ref S[1204]), ref S[1205]), (J.Yn(J.Get(b_266, N.pos, ref S[1206]), ref S[1207]) + 3d)) + 0.1d));
if (((J.T(hit_267) || ground_268) || (J.Gn(b_266, N.life, ref S[1209]) <= 0d))) { _ = M_fx.burst_22(J.Get(b_266, N.pos, ref S[1210]), J.O(L2, 16d, 16752704d, 5d, 0.45d, 0.45d));
if (((!J.T(J.Get(b_266, N.side, ref S[1211])) && (J.T(hit_267) || ground_268)) && J.T((J.NN(out Val t110, J.Get(G_237, N.charms, ref S[1212])) ? J.M(t110, N.on, ref S[1213], "slag") : default(Val))))) { _ = J.M(self, N.fireAt, ref S[1214], J.Get(b_266, N.pos, ref S[1215]), 2.6d, 1d);
_ = M_fx.burst_22(J.Get(b_266, N.pos, ref S[1216]), J.O(L3, 40d, 16738848d, 9d, 0.6d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
}
_ = J.M(J.Get(G_237, N.scene, ref S[1217]), N.remove, ref S[1218], J.Get(b_266, N.spr, ref S[1219]));
_ = J.M(J.Get(self, N.bolts, ref S[1220]), N.splice, ref S[1221], i_265, 1d);
}
} } }
{ double i_270 = (J.Len(J.Get(self, N.pillars, ref S[1222])) - 1d);
for (; (i_270 >= 0d); i_270--) { { Val p_271 = J.At(J.Get(self, N.pillars, ref S[1223]), i_270);
if (J.T(J.Get(p_271, N.rising, ref S[1224]))) { _ = J.Set(p_271, N.top, ref S[1228], Lib.Min(J.N(J.Get(p_271, N.target, ref S[1225])), J.N(J.Add(J.Get(p_271, N.top, ref S[1226]), (Val)((J.N(J.Get(p_271, N.vy, ref S[1227])) * J.N(dt_236)))))));
if (J.Ge(J.Get(p_271, N.top, ref S[1231]), J.Get(p_271, N.target, ref S[1232]))) { _ = J.Set(p_271, N.rising, ref S[1233], false);
_ = J.Set(p_271, N.vy, ref S[1234], 0d);
if (J.Eq(J.Get(pl_238, N.standingOn, ref S[1235]), p_271)) { _ = J.Set(J.Get(pl_238, N.vel, ref S[1237]), N.y, ref S[1238], 10.5d);
_ = J.Set(pl_238, N.grounded, ref S[1239], false);
_ = J.Set(pl_238, N.standingOn, ref S[1240], Val.Null);
_ = J.Set(pl_238, N.launched, ref S[1241], true);
_ = J.Set(pl_238, N.coyote, ref S[1242], 0.12d);
}
}
}
_ = J.Set(p_271, N.life, ref S[1244], (J.Gn(p_271, N.life, ref S[1243]) - J.N(dt_236)));
if ((J.Gn(p_271, N.life, ref S[1246]) < 1d)) { _ = J.Set(J.Get(J.Get(p_271, N.mesh, ref S[1250]), N.position, ref S[1251]), N.x, ref S[1252], (J.Xn(p_271, ref S[1249]) + ((Lib.Random() - 0.5d) * 0.08d)));
}
if ((J.Gn(p_271, N.life, ref S[1254]) <= 0d)) { _ = J.Set(p_271, N.solid, ref S[1255], false);
_ = J.Set(p_271, N.top, ref S[1257], (J.N(J.Get(p_271, N.top, ref S[1256])) - (14d * J.N(dt_236))));
if ((J.N(J.Get(p_271, N.top, ref S[1260])) < (J.N(J.Get(p_271, N.@base, ref S[1261])) - 1d))) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1262], J.X(p_271, ref S[1263]), J.Add(J.Get(p_271, N.@base, ref S[1264]), (Val)(0.3d)), J.Z(p_271, ref S[1265])), J.O(L8, 18d, 14272936d, 4d, 0.6d, 0.5d, true));
_ = J.M(J.Get(G_237, N.scene, ref S[1266]), N.remove, ref S[1267], J.Get(p_271, N.mesh, ref S[1268]));
_ = J.M(J.Get(G_237, N.platforms, ref S[1269]), N.splice, ref S[1270], J.M(J.Get(G_237, N.platforms, ref S[1271]), N.indexOf, ref S[1272], p_271), 1d);
_ = J.M(J.Get(self, N.pillars, ref S[1273]), N.splice, ref S[1274], i_270, 1d);
continue;
}
}
_ = J.Set(J.Get(J.Get(p_271, N.mesh, ref S[1278]), N.position, ref S[1279]), N.y, ref S[1280], J.Get(p_271, N.top, ref S[1277]));
} } }
{ double i_272 = (J.Len(J.Get(self, N.stones, ref S[1281])) - 1d);
for (; (i_272 >= 0d); i_272--) { { Val s_273 = J.At(J.Get(self, N.stones, ref S[1282]), i_272);
_ = J.Set(s_273, N.life, ref S[1284], (J.Gn(s_273, N.life, ref S[1283]) - J.N(dt_236)));
if (J.Eq(J.Get(pl_238, N.standingOn, ref S[1285]), s_273)) { Val f_274 = J.M(pl_238, N.facing, ref S[1286]);
_ = J.Set(s_273, N.vx, ref S[1290], (J.Gn(s_273, N.vx, ref S[1287]) + (((J.Xn(f_274, ref S[1288]) * 8.5d) - J.Gn(s_273, N.vx, ref S[1289])) * Lib.Min(1d, (J.N(dt_236) * 2.5d)))));
_ = J.Set(s_273, N.vz, ref S[1294], (J.Gn(s_273, N.vz, ref S[1291]) + (((J.Zn(f_274, ref S[1292]) * 8.5d) - J.Gn(s_273, N.vz, ref S[1293])) * Lib.Min(1d, (J.N(dt_236) * 2.5d)))));
}
_ = J.Set(s_273, N.x, ref S[1297], (J.Xn(s_273, ref S[1295]) + (J.Gn(s_273, N.vx, ref S[1296]) * J.N(dt_236))));
_ = J.Set(s_273, N.z, ref S[1300], (J.Zn(s_273, ref S[1298]) + (J.Gn(s_273, N.vz, ref S[1299]) * J.N(dt_236))));
_ = J.Set(s_273, N.top, ref S[1303], J.Add(J.Get(s_273, N.top, ref S[1301]), (Val)((J.N(J.Get(s_273, N.vy, ref S[1302])) * J.N(dt_236)))));
_ = J.Set(s_273, N.bottom, ref S[1305], (J.N(J.Get(s_273, N.top, ref S[1304])) - 1.2d));
_ = J.M(J.Get(J.Get(s_273, N.mesh, ref S[1306]), N.position, ref S[1307]), N.set, ref S[1308], J.X(s_273, ref S[1309]), J.Get(s_273, N.top, ref S[1310]), J.Z(s_273, ref S[1311]));
_ = J.Set(J.Tmp(out Val t114, J.Get(J.Get(s_273, N.mesh, ref S[1312]), N.rotation, ref S[1313])), N.y, ref S[1315], (J.Yn(t114, ref S[1314]) + (J.N(dt_236) * 0.8d)));
if ((Lib.Random() < (J.N(dt_236) * 30d))) { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1316], (J.Xn(s_273, ref S[1317]) + ((Lib.Random() - 0.5d) * 3d)), (J.N(J.Get(s_273, N.top, ref S[1318])) - 0.8d), (J.Zn(s_273, ref S[1319]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, (-2d), 0d), J.O(L26, 10481663d, 0.6d, 0.35d));
}
if ((J.Gn(s_273, N.life, ref S[1321]) < 1.2d)) { _ = J.Set(J.Tmp(out Val t115, J.Get(J.Get(s_273, N.mesh, ref S[1322]), N.position, ref S[1323])), N.x, ref S[1325], (J.Xn(t115, ref S[1324]) + ((Lib.Random() - 0.5d) * 0.1d)));
}
if ((J.Gn(s_273, N.life, ref S[1327]) <= 0d)) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1328], J.X(s_273, ref S[1329]), J.Get(s_273, N.top, ref S[1330]), J.Z(s_273, ref S[1331])), J.O(L2, 24d, 12572880d, 5d, 0.6d, 0.5d));
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = J.M(J.Get(G_237, N.scene, ref S[1332]), N.remove, ref S[1333], J.Get(s_273, N.mesh, ref S[1334]));
_ = J.M(J.Get(G_237, N.platforms, ref S[1335]), N.splice, ref S[1336], J.M(J.Get(G_237, N.platforms, ref S[1337]), N.indexOf, ref S[1338], s_273), 1d);
_ = J.M(J.Get(self, N.stones, ref S[1339]), N.splice, ref S[1340], i_272, 1d);
}
} } }
{ double i_275 = (J.Len(J.Get(self, N.whirls, ref S[1341])) - 1d);
for (; (i_275 >= 0d); i_275--) { { Val w_276 = J.At(J.Get(self, N.whirls, ref S[1342]), i_275);
_ = J.Set(w_276, N.life, ref S[1344], (J.Gn(w_276, N.life, ref S[1343]) - J.N(dt_236)));
_ = J.Set(w_276, N.t, ref S[1346], J.Add(J.Get(w_276, N.t, ref S[1345]), dt_236));
_ = J.Set(w_276, N.tick, ref S[1348], (J.N(J.Get(w_276, N.tick, ref S[1347])) - J.N(dt_236)));
_ = J.M(J.Get(w_276, N.pos, ref S[1349]), N.addScaledVector, ref S[1350], J.Get(w_276, N.drift, ref S[1351]), dt_236);
_ = J.M(J.Get(w_276, N.drift, ref S[1352]), N.multiplyScalar, ref S[1353], Lib.Max(0d, (1d - (J.N(dt_236) * 0.6d))));
double gy_277 = M_world.groundAt_144(J.Xn(J.Get(w_276, N.pos, ref S[1354]), ref S[1355]), J.Zn(J.Get(w_276, N.pos, ref S[1356]), ref S[1357]), (J.Yn(J.Get(w_276, N.pos, ref S[1358]), ref S[1359]) + 3d));
if ((gy_277 > (-100000000d))) { _ = J.Set(J.Get(w_276, N.pos, ref S[1361]), N.y, ref S[1362], gy_277);
}
double str_278 = Lib.Min(Lib.Min(1d, J.Gn(w_276, N.life, ref S[1363])), (J.N(J.Get(w_276, N.t, ref S[1364])) * 3d));
{ double k_282 = 0d;
for (; (k_282 < 7d); k_282++) { { double h_283 = (Lib.Random() * 15d);
double a_284 = (((J.N(J.Get(w_276, N.t, ref S[1365])) * 9d) + (h_283 * 0.9d)) + k_282);
double r_285 = ((0.8d + (h_283 * 0.16d)) * str_278);
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1366], (J.Xn(J.Get(w_276, N.pos, ref S[1367]), ref S[1368]) + (Lib.Cos(a_284) * r_285)), (J.Yn(J.Get(w_276, N.pos, ref S[1369]), ref S[1370]) + h_283), (J.Zn(J.Get(w_276, N.pos, ref S[1371]), ref S[1372]) + (Lib.Sin(a_284) * r_285))), J.O(L6, ((-Lib.Sin(a_284)) * 5d), (6d + (Lib.Random() * 4d)), (Lib.Cos(a_284) * 5d)), J.O(L7, ((h_283 < 5d) ? 16738842d : ((Lib.Random() < 0.5d) ? 16760928d : 11071231d)), 0.6d, (0.75d * str_278), 0.8d));
} } }
double dx_279 = (J.Xn(J.Get(pl_238, N.pos, ref S[1373]), ref S[1374]) - J.Xn(J.Get(w_276, N.pos, ref S[1375]), ref S[1376]));
double dz_280 = (J.Zn(J.Get(pl_238, N.pos, ref S[1377]), ref S[1378]) - J.Zn(J.Get(w_276, N.pos, ref S[1379]), ref S[1380]));
double d_281 = Lib.Hypot(dx_279, dz_280);
if ((((d_281 < 3.4d) && (J.Yn(J.Get(pl_238, N.pos, ref S[1385]), ref S[1386]) > (J.Yn(J.Get(w_276, N.pos, ref S[1387]), ref S[1388]) - 1d))) && (J.Yn(J.Get(pl_238, N.pos, ref S[1393]), ref S[1394]) < (J.Yn(J.Get(w_276, N.pos, ref S[1395]), ref S[1396]) + 15d)))) { _ = J.Set(pl_238, N.lift, ref S[1398], Lib.Max(J.N(J.Get(pl_238, N.lift, ref S[1397])), (14d * str_278)));
if (J.T(J.Get(pl_238, N.grounded, ref S[1399]))) { _ = J.Set(J.Get(pl_238, N.vel, ref S[1401]), N.y, ref S[1402], 9d);
_ = J.Set(pl_238, N.grounded, ref S[1403], false);
}
_ = J.Set(pl_238, N.launched, ref S[1404], true);
}
if ((J.N(J.Get(w_276, N.tick, ref S[1406])) <= 0d)) { _ = J.Set(w_276, N.tick, ref S[1407], 0.45d);
_ = J.M(self, N.fireAt, ref S[1408], J.M(v3_13, N.set, ref S[1409], J.X(J.Get(w_276, N.pos, ref S[1410]), ref S[1411]), (J.Yn(J.Get(w_276, N.pos, ref S[1412]), ref S[1413]) + 1.5d), J.Z(J.Get(w_276, N.pos, ref S[1414]), ref S[1415])), 3.2d, 1d);
{ Arr t118 = J.It(J.Get(G_237, N.gloomlings, ref S[1416])); for (int it118 = 0; it118 < t118.n; it118++) { Val g_286 = t118.a[it118];
{ if ((J.T(J.Get(g_286, N.dead, ref S[1417])) || J.T(J.Get(g_286, N.air, ref S[1418])))) { continue;
}
double gx_287 = (J.Xn(J.Get(w_276, N.pos, ref S[1419]), ref S[1420]) - J.Xn(J.Get(g_286, N.pos, ref S[1421]), ref S[1422]));
double gz_288 = (J.Zn(J.Get(w_276, N.pos, ref S[1423]), ref S[1424]) - J.Zn(J.Get(g_286, N.pos, ref S[1425]), ref S[1426]));
double gd_289 = Lib.Hypot(gx_287, gz_288);
if (((gd_289 < 9d) && (gd_289 > 0.5d))) { _ = J.Set(J.Tmp(out Val t119, J.Get(g_286, N.pos, ref S[1427])), N.x, ref S[1429], (J.Xn(t119, ref S[1428]) + ((gx_287 / gd_289) * 0.9d)));
_ = J.Set(J.Tmp(out Val t120, J.Get(g_286, N.pos, ref S[1430])), N.z, ref S[1432], (J.Zn(t120, ref S[1431]) + ((gz_288 / gd_289) * 0.9d)));
}
} } }
}
if ((J.Gn(w_276, N.life, ref S[1434]) <= 0d)) { _ = J.M(J.Get(self, N.whirls, ref S[1435]), N.splice, ref S[1436], i_275, 1d);
}
} } }
{ double i_290 = (J.Len(J.Get(self, N.meteors, ref S[1437])) - 1d);
for (; (i_290 >= 0d); i_290--) { { Val m_291 = J.At(J.Get(self, N.meteors, ref S[1438]), i_290);
_ = J.Set(m_291, N.life, ref S[1440], (J.Gn(m_291, N.life, ref S[1439]) - J.N(dt_236)));
{ Val best_294 = Val.Null;
double bd_295 = 12d;
{ Arr t121 = J.It(J.Get(G_237, N.gloomlings, ref S[1441])); for (int it121 = 0; it121 < t121.n; it121++) { Val g_296 = t121.a[it121];
{ if ((J.T(J.Get(g_296, N.dead, ref S[1442])) || J.T(J.M(J.Get(m_291, N.hit, ref S[1443]), N.has, ref S[1444], g_296)))) { continue;
}
double dx_297 = (J.Xn(J.Get(g_296, N.pos, ref S[1445]), ref S[1446]) - J.Xn(J.Get(m_291, N.pos, ref S[1447]), ref S[1448]));
double dz_298 = (J.Zn(J.Get(g_296, N.pos, ref S[1449]), ref S[1450]) - J.Zn(J.Get(m_291, N.pos, ref S[1451]), ref S[1452]));
double d_299 = Lib.Hypot(dx_297, dz_298);
if (((d_299 < bd_295) && (((dx_297 * J.Xn(J.Get(m_291, N.dir, ref S[1457]), ref S[1458])) + (dz_298 * J.Zn(J.Get(m_291, N.dir, ref S[1459]), ref S[1460]))) > 0d))) { _ = (bd_295 = d_299);
_ = (best_294 = g_296);
}
} } }
if (J.T(best_294)) { double dx_300 = (J.Xn(J.Get(best_294, N.pos, ref S[1461]), ref S[1462]) - J.Xn(J.Get(m_291, N.pos, ref S[1463]), ref S[1464]));
double dz_301 = (J.Zn(J.Get(best_294, N.pos, ref S[1465]), ref S[1466]) - J.Zn(J.Get(m_291, N.pos, ref S[1467]), ref S[1468]));
double d_302 = (J.T(out double t122, Lib.Hypot(dx_300, dz_301)) ? t122 : 1d);
_ = J.Set(J.Tmp(out Val t123, J.Get(m_291, N.dir, ref S[1469])), N.x, ref S[1473], (J.Xn(t123, ref S[1470]) + (((dx_300 / d_302) - J.Xn(J.Get(m_291, N.dir, ref S[1471]), ref S[1472])) * Lib.Min(1d, (J.N(dt_236) * 4d)))));
_ = J.Set(J.Tmp(out Val t124, J.Get(m_291, N.dir, ref S[1474])), N.z, ref S[1478], (J.Zn(t124, ref S[1475]) + (((dz_301 / d_302) - J.Zn(J.Get(m_291, N.dir, ref S[1476]), ref S[1477])) * Lib.Min(1d, (J.N(dt_236) * 4d)))));
double l_303 = (J.T(out double t125, Lib.Hypot(J.Xn(J.Get(m_291, N.dir, ref S[1479]), ref S[1480]), J.Zn(J.Get(m_291, N.dir, ref S[1481]), ref S[1482]))) ? t125 : 1d);
_ = J.Set(J.Tmp(out Val t126, J.Get(m_291, N.dir, ref S[1483])), N.x, ref S[1485], (J.Xn(t126, ref S[1484]) / l_303));
_ = J.Set(J.Tmp(out Val t127, J.Get(m_291, N.dir, ref S[1486])), N.z, ref S[1488], (J.Zn(t127, ref S[1487]) / l_303));
}
}
_ = J.Set(J.Tmp(out Val t128, J.Get(m_291, N.pos, ref S[1489])), N.x, ref S[1494], (J.Xn(t128, ref S[1490]) + ((J.Xn(J.Get(m_291, N.dir, ref S[1491]), ref S[1492]) * J.Gn(m_291, N.speed, ref S[1493])) * J.N(dt_236))));
_ = J.Set(J.Tmp(out Val t129, J.Get(m_291, N.pos, ref S[1495])), N.z, ref S[1500], (J.Zn(t129, ref S[1496]) + ((J.Zn(J.Get(m_291, N.dir, ref S[1497]), ref S[1498]) * J.Gn(m_291, N.speed, ref S[1499])) * J.N(dt_236))));
_ = J.Set(m_291, N.vy, ref S[1502], (J.N(J.Get(m_291, N.vy, ref S[1501])) - (30d * J.N(dt_236))));
_ = J.Set(J.Tmp(out Val t130, J.Get(m_291, N.pos, ref S[1503])), N.y, ref S[1506], (J.Yn(t130, ref S[1504]) + (J.N(J.Get(m_291, N.vy, ref S[1505])) * J.N(dt_236))));
double gy_292 = M_world.groundAt_144(J.Xn(J.Get(m_291, N.pos, ref S[1507]), ref S[1508]), J.Zn(J.Get(m_291, N.pos, ref S[1509]), ref S[1510]), (J.Yn(J.Get(m_291, N.pos, ref S[1511]), ref S[1512]) + 2d));
if (((gy_292 > (-100000000d)) && (J.Yn(J.Get(m_291, N.pos, ref S[1515]), ref S[1516]) < (gy_292 + 1.2d)))) { _ = J.Set(J.Get(m_291, N.pos, ref S[1518]), N.y, ref S[1519], (gy_292 + 1.2d));
if ((J.N(J.Get(m_291, N.vy, ref S[1521])) < (-6d))) { _ = J.Set(m_291, N.vy, ref S[1523], ((-J.N(J.Get(m_291, N.vy, ref S[1522]))) * 0.35d));
_ = J.M(G_237, N.shake, ref S[1524], 0.2d);
} else { _ = J.Set(m_291, N.vy, ref S[1525], 0d);
}
}
_ = J.M(J.Get(J.Get(m_291, N.mesh, ref S[1526]), N.position, ref S[1527]), N.copy, ref S[1528], J.Get(m_291, N.pos, ref S[1529]));
_ = J.M(J.Get(m_291, N.mesh, ref S[1530]), N.rotateOnWorldAxis, ref S[1531], J.M(v3_13, N.set, ref S[1532], J.Z(J.Get(m_291, N.dir, ref S[1533]), ref S[1534]), 0d, (-J.Xn(J.Get(m_291, N.dir, ref S[1535]), ref S[1536]))), ((J.Gn(m_291, N.speed, ref S[1537]) * J.N(dt_236)) / 1.25d));
{ double k_304 = 0d;
for (; (k_304 < 3d); k_304++) { { _ = M_fx.spawn_19(J.Get(m_291, N.pos, ref S[1538]), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (1d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L26, (J.T(k_304) ? 16742954d : 16765040d), 0.6d, 0.7d));
} } }
_ = J.M(self, N.fireAt, ref S[1539], J.Get(m_291, N.pos, ref S[1540]), 0.9d, 0d);
bool boom_293 = ((J.Gn(m_291, N.life, ref S[1542]) <= 0d) || (J.Yn(J.Get(m_291, N.pos, ref S[1545]), ref S[1546]) < (-30d)));
{ Arr t132 = J.It(J.Get(G_237, N.gloomlings, ref S[1547])); for (int it132 = 0; it132 < t132.n; it132++) { Val g_305 = t132.a[it132];
{ if ((((!J.T(J.Get(g_305, N.dead, ref S[1548])) && !J.T(J.M(J.Get(m_291, N.hit, ref S[1549]), N.has, ref S[1550], g_305))) && (Lib.Hypot((J.Xn(J.Get(g_305, N.pos, ref S[1559]), ref S[1560]) - J.Xn(J.Get(m_291, N.pos, ref S[1561]), ref S[1562])), (J.Zn(J.Get(g_305, N.pos, ref S[1563]), ref S[1564]) - J.Zn(J.Get(m_291, N.pos, ref S[1565]), ref S[1566]))) < 2.7d)) && (Math.Abs(((J.Yn(J.Get(g_305, N.pos, ref S[1571]), ref S[1572]) + 0.8d) - J.Yn(J.Get(m_291, N.pos, ref S[1573]), ref S[1574]))) < 4d))) { _ = J.M(J.Get(m_291, N.hit, ref S[1575]), N.add, ref S[1576], g_305);
_ = J.M(g_305, N.damage, ref S[1577], 3d, J.Get(m_291, N.pos, ref S[1578]), G_237, 14d, true);
}
} } }
if (boom_293) { _ = M_fx.burst_22(J.Get(m_291, N.pos, ref S[1579]), J.O(L2, 60d, 16747050d, 11d, 0.9d, 0.9d));
_ = M_fx.burst_22(J.Get(m_291, N.pos, ref S[1580]), J.O(L2, 30d, 16769162d, 6d, 0.6d, 0.6d));
_ = J.M(self, N.fireAt, ref S[1581], J.Get(m_291, N.pos, ref S[1582]), 5d, 3d, true);
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_237, N.shake, ref S[1583], 0.6d);
_ = M_input.rumble_8(1d, 1d, 300d);
_ = J.M(J.Get(G_237, N.scene, ref S[1584]), N.remove, ref S[1585], J.Get(m_291, N.mesh, ref S[1586]));
_ = J.M(J.Get(self, N.meteors, ref S[1587]), N.splice, ref S[1588], i_290, 1d);
}
} } }
return default(Val);
}
public static Val comboKey_17(Val a_26, Val b_27) { Val k_28 = (J.NN(out Val t133, J.GetK(comboKeys_16, a_26)) ? t133 : (Val)J.SetK(comboKeys_16, a_26, (Val)J.O0()));
return (J.NN(out Val t134, J.GetK(k_28, b_27)) ? t134 : (Val)J.SetK(k_28, b_27, J.M(J.M(J.A(a_26, b_27), N.sort, ref S[1589]), N.join, ref S[1590], "+")));
}
public static Val rockMat_20() => (J.NN(rockM_18) ? rockM_18 : (rockM_18 = M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L18, 9273208d)), false, false)));
public static Val turfMat_21() => (J.NN(turfM_19) ? turfM_19 : (turfM_19 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L27, 16777215d, true)))));
public static Val columnGeo_23(Val r_29, Val h_30) { string key_31 = ((J.S(r_29) + "|") + J.S(h_30));
if (J.T(J.GetK(colGeos_22, key_31))) { return J.GetK(colGeos_22, key_31);
}
Val H_32 = J.Add(h_30, (Val)(2d));
double rows_33 = Math.Ceiling((J.N(H_32) / 0.16d));
Val g_34 = (Val)new Three.CylinderGeometry(1d, 1d, H_32, 40d, rows_33);
Val p_35 = J.Get(J.Get(g_34, N.attributes, ref S[1591]), N.position, ref S[1592]);
_ = J.M(g_34, N.translate, ref S[1593], 0d, ((-J.N(H_32)) / 2d), 0d);
{ double i_36 = 0d;
for (; (i_36 < J.N(J.Get(p_35, N.count, ref S[1595]))); i_36++) { { double x_37 = J.N(J.M(p_35, N.getX, ref S[1596], i_36));
double y_38 = J.N(J.M(p_35, N.getY, ref S[1597], i_36));
double z_39 = J.N(J.M(p_35, N.getZ, ref S[1598], i_36));
double q_40 = Lib.Hypot(x_37, z_39);
if ((q_40 < 0.01d)) { continue;
}
double a_41 = Lib.Atan2(z_39, x_37);
double t_42 = ((-y_38) / J.N(H_32));
double led_43 = Lib.Sin(((y_38 * 3.1d) + (Lib.Sin(((a_41 * 2d) + 1d)) * 0.7d)));
double k_44 = (J.N(r_29) * (((((0.96d + (0.14d * t_42)) + (0.045d * Lib.Sin(((a_41 * 5d) + (y_38 * 0.35d))))) + (0.03d * Lib.Sin(((a_41 * 9d) - (y_38 * 0.8d))))) + (0.05d * Lib.Max((-0.4d), led_43))) - (0.05d * Lib.Max(0d, (1d + (y_38 * 4d))))));
_ = J.M(p_35, N.setXYZ, ref S[1599], i_36, (((x_37 / q_40) * k_44) * Lib.Min(1d, q_40)), y_38, (((z_39 / q_40) * k_44) * Lib.Min(1d, q_40)));
} } }
_ = J.M(g_34, N.computeVertexNormals, ref S[1600]);
return J.SetK(colGeos_22, key_31, g_34);
}
}
}
