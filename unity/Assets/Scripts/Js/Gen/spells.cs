// Written by unity/tools/translate from src/spells.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_spells {
static readonly Site[] S = new Site[1598];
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
static Arr kept234;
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
_ = M_audio.sfx_20((Val)("gust"), 1d);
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
if (evo_90) { { Arr t31 = (kept234 ??= J.It(J.A((-0.16d), 0.16d))); for (int it31 = 0; it31 < t31.n; it31++) { Val a_98 = t31.a[it31];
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
_ = M_audio.sfx_20((Val)("ember"), 1d);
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
_ = M_audio.sfx_20((Val)("gust"), 1d);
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
_ = M_audio.sfx_20((Val)("hit"), 1d);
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
Val wm_106 = J.Get(M_world.world_168, N.windmill, ref S[311]);
if ((J.T(wm_106) && (Lib.Hypot((J.Xn(J.Get(wm_106, N.position, ref S[320]), ref S[321]) - J.Xn(J.Get(pl_89, N.pos, ref S[322]), ref S[323])), (J.Zn(J.Get(wm_106, N.position, ref S[324]), ref S[325]) - J.Zn(J.Get(pl_89, N.pos, ref S[326]), ref S[327]))) < 20d))) { _ = J.M(G_88, N.spinWindmill, ref S[328]);
}
{ Arr t42 = J.It(J.Get(G_88, N.mills, ref S[329])); for (int it42 = 0; it42 < t42.n; it42++) { Val m_120 = t42.a[it42];
{ if ((Lib.Hypot((J.Xn(m_120, ref S[336]) - J.Xn(J.Get(pl_89, N.pos, ref S[337]), ref S[338])), (J.Zn(m_120, ref S[339]) - J.Zn(J.Get(pl_89, N.pos, ref S[340]), ref S[341]))) < 18d)) { _ = J.Set(m_120, N.spin, ref S[342], 16d);
_ = J.Set(J.Get(m_120, N.vent, ref S[344]), N.timer, ref S[345], 14d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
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
t_122 = J.M(self, N.aim, ref S[372], (J.Eq(J.Get(G_88, N.level, ref S[373]), (Val)("tee")) ? 13d : 8d), false);
double x_123 = J.Xn(J.Get(pl_89, N.pos, ref S[374]), ref S[375]);
double z_124 = J.Zn(J.Get(pl_89, N.pos, ref S[376]), ref S[377]);
bool under_125 = true;
if (J.T(t_122)) { _ = J.M(self, N.faceTo, ref S[378], t_122);
_ = (x_123 = J.Xn(t_122, ref S[379]));
_ = (z_124 = J.Zn(t_122, ref S[380]));
_ = (under_125 = false);
}
if ((J.T(t_122) && J.T(J.M(J.Get(G_88, N.extras, ref S[381]), N.some, ref S[382], J.F1((_8, m_127) => (J.NN(out Val t52, J.Get(m_127, N.terraAt, ref S[383])) ? J.CS(t52, m_127, t_122) : default(Val))))))) { _ = J.M(pl_89, N.oneShot, ref S[384], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_91(1d);
return (Val)(true);
}
if ((!J.T(t_122) && J.T(J.M(J.Get(G_88, N.extras, ref S[385]), N.some, ref S[386], J.F1((_9, m_128) => (J.NN(out Val t53, J.Get(m_128, N.terraHere, ref S[387])) ? J.CS(t53, m_128, J.Get(pl_89, N.pos, ref S[388])) : default(Val))))))) { _ = J.M(pl_89, N.oneShot, ref S[389], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_91(0.4d);
return (Val)(true);
}
double gy_126 = M_world.groundAt_143(x_123, z_124, (J.Yn(J.Get(pl_89, N.pos, ref S[390]), ref S[391]) + 0.5d));
if (((gy_126 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_89, N.pos, ref S[394]), ref S[395]) - gy_126) > 14d))) { _ = J.Set(J.Get(self, N.cd, ref S[397]), N.terra, ref S[398], 0.3d);
_ = M_fx.burst_22(J.Get(pl_89, N.pos, ref S[399]), J.O(L2, 8d, 11985770d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.stone, ref S[400], x_123, gy_126, z_124);
_ = J.M(pl_89, N.oneShot, ref S[401], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_91((under_125 ? 0.4d : 1d));
if (!under_125) { { Arr t55 = J.It(J.Get(G_88, N.gloomlings, ref S[402])); for (int it55 = 0; it55 < t55.n; it55++) { Val g_129 = t55.a[it55];
{ if (((!J.T(J.Get(g_129, N.dead, ref S[403])) && (Lib.Hypot((J.Xn(J.Get(g_129, N.pos, ref S[408]), ref S[409]) - x_123), (J.Zn(J.Get(g_129, N.pos, ref S[410]), ref S[411]) - z_124)) < (evo_90 ? 3d : 2.4d))) && (Math.Abs((J.Yn(J.Get(g_129, N.pos, ref S[414]), ref S[415]) - gy_126)) < 3d))) { _ = J.M(g_129, N.damage, ref S[416], 2d, J.M(v3_13, N.set, ref S[417], x_123, 0d, z_124), G_88, 2d);
if (!J.T(J.Get(g_129, N.dead, ref S[418]))) { _ = J.M(J.Get(g_129, N.vel, ref S[419]), N.set, ref S[420], 0d, 15d, 0d);
_ = J.Set(g_129, N.air, ref S[421], true);
}
}
} } }
}
if (evo_90) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[422], x_123, (gy_126 + 0.3d), z_124), J.O(L8, 40d, 15007642d, 11d, 0.5d, 0.5d, true));
{ Arr t56 = J.It(J.Get(G_88, N.gloomlings, ref S[423])); for (int it56 = 0; it56 < t56.n; it56++) { Val g_130 = t56.a[it56];
{ if ((J.T(J.Get(g_130, N.dead, ref S[424])) || J.T(J.Get(g_130, N.boss, ref S[425])))) { continue;
}
double dx_131 = (J.Xn(J.Get(g_130, N.pos, ref S[426]), ref S[427]) - x_123);
double dz_132 = (J.Zn(J.Get(g_130, N.pos, ref S[428]), ref S[429]) - z_124);
double d_133 = Lib.Hypot(dx_131, dz_132);
if ((((d_133 >= (under_125 ? 0d : 3d)) && (d_133 < 6d)) && (Math.Abs((J.Yn(J.Get(g_130, N.pos, ref S[432]), ref S[433]) - gy_126)) < 3d))) { _ = J.M(g_130, N.damage, ref S[434], 1d, J.M(v3_13, N.set, ref S[435], x_123, 0d, z_124), G_88, 10d);
if (!J.T(J.Get(g_130, N.dead, ref S[436]))) { _ = J.Set(J.Get(g_130, N.vel, ref S[438]), N.y, ref S[439], 8d);
_ = J.Set(g_130, N.air, ref S[440], true);
_ = J.Set(g_130, N.stun, ref S[442], Lib.Max(J.Gn(g_130, N.stun, ref S[441]), 1d));
}
}
} } }
}
} else if (J.Eq(kind_87, (Val)("tide"))) { Val t_134 = J.M(self, N.aim, ref S[443], 26d, false, true);
_ = J.M(self, N.faceTo, ref S[444], t_134);
Val f_135 = J.M(pl_89, N.facing, ref S[445]);
Val from_136 = (Val)new Three.Vector3((J.Xn(J.Get(pl_89, N.pos, ref S[446]), ref S[447]) + (J.Xn(f_135, ref S[448]) * 0.8d)), (J.Yn(J.Get(pl_89, N.pos, ref S[449]), ref S[450]) + 1.5d), (J.Zn(J.Get(pl_89, N.pos, ref S[451]), ref S[452]) + (J.Zn(f_135, ref S[453]) * 0.8d)));
Val to_137 = (J.T(t_134) ? J.M(t_134, N.clone, ref S[454]) : (Val)new Three.Vector3((J.Xn(J.Get(pl_89, N.pos, ref S[455]), ref S[456]) + (J.Xn(f_135, ref S[457]) * 9d)), J.Y(J.Get(pl_89, N.pos, ref S[458]), ref S[459]), (J.Zn(J.Get(pl_89, N.pos, ref S[460]), ref S[461]) + (J.Zn(f_135, ref S[462]) * 9d))));
double dx_138 = (J.Xn(to_137, ref S[463]) - J.Xn(from_136, ref S[464]));
double dz_139 = (J.Zn(to_137, ref S[465]) - J.Zn(from_136, ref S[466]));
double T_140 = Lib.Max(0.4d, (Lib.Hypot(dx_138, dz_139) / 20d));
double gr_141 = 26d;
Val spr_142 = M_fx.spellOrb_26(6990079d, (evo_90 ? 2.2d : 1.6d));
_ = J.M(J.Get(G_88, N.scene, ref S[467]), N.add, ref S[468], spr_142);
if (J.T(t_134)) { _ = bond_91(1d);
}
_ = J.M(J.Get(self, N.splashes, ref S[469]), N.push, ref S[470], J.O(L9, from_136, (Val)new Three.Vector3((dx_138 / T_140), (((J.Yn(to_137, ref S[471]) - J.Yn(from_136, ref S[472])) + (((0.5d * gr_141) * T_140) * T_140)) / T_140), (dz_139 / T_140)), 3.5d, spr_142, (evo_90 ? 4d : 3d), (evo_90 ? 1d : 0d)));
_ = J.M(pl_89, N.oneShot, ref S[473], "Throw", 0.35d, 2d);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = M_input.rumble_8(0.2d, 0.3d, 60d);
}



return (Val)(true);
}
public static Val Spells_25_waterAt(Val self, Val pos_143, Val r_144) { Val G_145 = J.Get(self, N.G, ref S[474]);
bool hit_146 = false;
bool near_147(Val q_148, Val rr_149, double dy_150) => ((Lib.Hypot((J.Xn(q_148, ref S[479]) - J.Xn(pos_143, ref S[480])), (J.Zn(q_148, ref S[481]) - J.Zn(pos_143, ref S[482]))) < J.N(rr_149)) && (Math.Abs((J.Yn(q_148, ref S[485]) - J.Yn(pos_143, ref S[486]))) < dy_150));
{ Arr t58 = J.It(J.Get(G_145, N.wells, ref S[487])); for (int it58 = 0; it58 < t58.n; it58++) { Val sp_151 = t58.a[it58];
{ if ((!J.T(J.Get(sp_151, N.lit, ref S[488])) && near_147(J.Get(sp_151, N.pos, ref S[489]), r_144, 5d))) { _ = J.M(sp_151, N.wake, ref S[490], G_145);
_ = (hit_146 = true);
}
} } }
{ Arr t59 = J.It(J.Get(G_145, N.seeds, ref S[491])); for (int it59 = 0; it59 < t59.n; it59++) { Val sd_152 = t59.a[it59];
{ if ((!J.T(J.Get(sd_152, N.grown, ref S[492])) && near_147(J.Get(sd_152, N.pos, ref S[493]), r_144, 5d))) { _ = J.M(sd_152, N.grow, ref S[494], G_145);
_ = (hit_146 = true);
}
} } }
{ Arr t60 = J.It(J.Get(G_145, N.brambles, ref S[495])); for (int it60 = 0; it60 < t60.n; it60++) { Val b_153 = t60.a[it60];
{ if ((near_147(J.Get(b_153, N.pos, ref S[496]), J.Add(r_144, (Val)(1d)), 5d) && J.T(J.M(b_153, N.douse, ref S[497])))) { _ = (hit_146 = true);
}
} } }
{ Arr t61 = J.It(J.Get(G_145, N.gloomlings, ref S[498])); for (int it61 = 0; it61 < t61.n; it61++) { Val g_154 = t61.a[it61];
{ if ((!J.T(J.Get(g_154, N.dead, ref S[499])) && near_147(J.Get(g_154, N.pos, ref S[500]), J.Add(r_144, (Val)(0.6d)), 5d))) { _ = J.Set(g_154, N.soak, ref S[501], 5d);
_ = J.Set(g_154, N.hitT, ref S[502], 0.2d);
_ = (hit_146 = true);
if ((J.T((J.NN(out Val t62, J.Get(G_145, N.charms, ref S[503])) ? J.M(t62, N.on, ref S[504], "rime") : default(Val))) && !(J.N(J.Get(g_154, N.frozen, ref S[506])) > 0d))) { _ = J.M(g_154, N.freeze, ref S[507], G_145);
}
}
} } }
if (J.T(J.M(J.Get(G_145, N.quests, ref S[508]), N.waterAt, ref S[509], pos_143, r_144))) { _ = (hit_146 = true);
}
if (J.T(J.M(J.Get(G_145, N.wonders, ref S[510]), N.waterAt, ref S[511], pos_143, r_144))) { _ = (hit_146 = true);
}
if (J.T(J.M(J.Get(G_145, N.cinder, ref S[512]), N.waterAt, ref S[513], pos_143, r_144))) { _ = (hit_146 = true);
}
if (J.T(J.M(J.Get(G_145, N.cisles, ref S[514]), N.waterAt, ref S[515], pos_143, r_144))) { _ = (hit_146 = true);
}
{ Arr t63 = J.It(J.Get(G_145, N.extras, ref S[516])); for (int it63 = 0; it63 < t63.n; it63++) { Val m_155 = t63.a[it63];
{ if (J.T(J.M(m_155, N.waterAt, ref S[517], pos_143, r_144))) { _ = (hit_146 = true);
}
} } }
if (J.T(J.M(J.Get(G_145, N.home, ref S[518]), N.waterAt, ref S[519], pos_143, r_144))) { _ = (hit_146 = true);
}
{ Arr t64 = J.It(J.Get(self, N.whirls, ref S[520])); for (int it64 = 0; it64 < t64.n; it64++) { Val w_156 = t64.a[it64];
{ if (near_147(J.Get(w_156, N.pos, ref S[521]), J.Add(r_144, (Val)(2d)), 16d)) { _ = J.Set(w_156, N.life, ref S[523], Lib.Min(J.Gn(w_156, N.life, ref S[522]), 0.05d));
_ = M_fx.burst_22(J.M(J.M(J.Get(w_156, N.pos, ref S[524]), N.clone, ref S[525]), N.setY, ref S[526], (J.Yn(J.Get(w_156, N.pos, ref S[527]), ref S[528]) + 2d)), J.O(L3, 50d, 15267071d, 7d, 1.2d, 0.9d, 4d));
_ = (hit_146 = true);
}
} } }
return (Val)(hit_146);
}
public static Val Spells_25_stone(Val self, Val x_157, Val gy_158, Val z_159) { Val G_160 = J.Get(self, N.G, ref S[529]);
bool evo_161 = !!J.T((J.NN(out Val t65, J.Get(J.Get(G_160, N.state, ref S[530]), N.evo, ref S[531])) ? J.Get(t65, N.terra, ref S[532]) : default(Val)));
_ = J.MN(self, N.raisePillar, ref S[533], J.L(x_157, gy_158, z_159, 4.7d, (evo_161 ? 2.3d : 1.75d), ((evo_161 ? 16d : 11d) * (J.T((J.NN(out Val t66, J.Get(G_160, N.charms, ref S[534])) ? J.M(t66, N.on, ref S[535], "acorn") : default(Val))) ? 2d : 1d)), ((evo_161 ? 4d : 3d) + (J.T((J.NN(out Val t67, J.Get(G_160, N.charms, ref S[536])) ? J.M(t67, N.on, ref S[537], "mill") : default(Val))) ? 1d : 0d))));
return default(Val);
}
public static Val Spells_25_raisePillar(Val self, Val[] v13) { Val x_162 = J.Arg(v13, 0);
Val gy_163 = J.Arg(v13, 1);
Val z_164 = J.Arg(v13, 2);
Val h_165 = J.Arg(v13, 3);
Val r_166 = J.Arg(v13, 4);
Val life_167 = J.Arg(v13, 5);
Val max_168 = J.Def(J.Arg(v13, 6)) ? J.Arg(v13, 6) : (Val)(3d);
Val G_169 = J.Get(self, N.G, ref S[538]);
Val up_170 = J.M(J.Get(self, N.pillars, ref S[539]), N.filter, ref S[540], J.F1((_14, p_175) => (Val)((J.Gn(p_175, N.life, ref S[542]) > 0d))));
if ((J.Len(up_170) >= J.N(max_168))) { _ = J.Set(J.At(up_170, 0d), N.life, ref S[544], Lib.Min(J.Gn(J.At(up_170, 0d), N.life, ref S[543]), 0.01d));
}
Val geo_171 = columnGeo_23(r_166, h_165);
Val mesh_172 = (Val)new Three.Mesh(geo_171, rockMat_20());
_ = J.Set(mesh_172, N.castShadow, ref S[545], true);
_ = J.Set(mesh_172, N.receiveShadow, ref S[546], true);
_ = J.Set(J.Get(mesh_172, N.rotation, ref S[548]), N.y, ref S[549], (Lib.Random() * 6d));
_ = J.M(J.Get(mesh_172, N.position, ref S[550]), N.set, ref S[551], x_162, gy_163, z_164);
_ = J.M(J.Get(G_169, N.scene, ref S[552]), N.add, ref S[553], mesh_172);
Val cap_173 = (Val)new Three.Mesh(turfGeo_24, turfMat_21());
_ = J.M(J.Get(cap_173, N.scale, ref S[554]), N.set, ref S[555], r_166, 1d, r_166);
_ = J.M(mesh_172, N.add, ref S[556], cap_173);
Val p_174 = J.O(L10, x_162, z_164, r_166, gy_163, gy_163, J.Add(gy_163, h_165), (J.N(h_165) / 0.32d), true, (J.N(gy_163) - 1d), life_167, mesh_172, true);
_ = J.M(J.Get(G_169, N.platforms, ref S[557]), N.push, ref S[558], p_174);
_ = J.M(J.Get(self, N.pillars, ref S[559]), N.push, ref S[560], p_174);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_input.rumble_8(0.8d, 0.3d, 260d);
_ = J.M(G_169, N.shake, ref S[561], 0.3d);
_ = M_fx.burst_22(J.M(v3_13, N.set, ref S[562], x_162, J.Add(gy_163, (Val)(0.2d)), z_164), J.O(L11, 26d, 14272936d, 5d, 0.7d, 0.5d, true, 1d));
return p_174;
}
public static Val Spells_25_combo(Val self, Val a_176, Val b_177) { if ((J.N(J.Get(J.Get(self, N.cd, ref S[565]), N.combo, ref S[566])) > 0d)) { return (Val)(false);
}
Val G_178 = J.Get(self, N.G, ref S[567]);
Val pl_179 = J.Get(G_178, N.player, ref S[568]);
Val key_180 = comboKey_17(a_176, b_177);
Val f_181 = J.M(J.M(pl_179, N.facing, ref S[569]), N.clone, ref S[570]);
_ = J.Set(J.Get(self, N.cd, ref S[573]), N.combo, ref S[574], J.Get(COOLDOWN_15, N.combo, ref S[572]));
_ = J.Set(J.GetK(J.Get(G_178, N.wisps, ref S[576]), a_176), N.pulse, ref S[577], 1d);
_ = J.Set(J.GetK(J.Get(G_178, N.wisps, ref S[579]), b_177), N.pulse, ref S[580], 1d);
_ = M_audio.sfx_20((Val)("combo"), 1d);
_ = M_input.rumble_8(0.7d, 0.7d, 260d);
_ = J.M(pl_179, N.oneShot, ref S[581], "Spellcast_Long", 0.5d, 2.2d);
if (J.Eq(key_180, (Val)("ember+gale"))) { Val t_182 = J.M(self, N.aim, ref S[582], 16d, true);
_ = J.M(self, N.faceTo, ref S[583], t_182);
double x_183 = (J.T(t_182) ? J.Xn(t_182, ref S[584]) : (J.Xn(J.Get(pl_179, N.pos, ref S[585]), ref S[586]) + (J.Xn(f_181, ref S[587]) * 6d)));
double z_184 = (J.T(t_182) ? J.Zn(t_182, ref S[588]) : (J.Zn(J.Get(pl_179, N.pos, ref S[589]), ref S[590]) + (J.Zn(f_181, ref S[591]) * 6d)));
double gy_185 = M_world.groundAt_143(x_183, z_184, (J.Yn(J.Get(pl_179, N.pos, ref S[592]), ref S[593]) + 3d));
if ((gy_185 == (-double.PositiveInfinity))) { _ = (gy_185 = (J.Yn(J.Get(pl_179, N.pos, ref S[594]), ref S[595]) - 1d));
}
_ = J.M(J.Get(self, N.whirls, ref S[596]), N.push, ref S[597], J.O(L12, (Val)new Three.Vector3(x_183, gy_185, z_184), 7.5d, 0d, 0d, (Val)new Three.Vector3()));
} else if (J.Eq(key_180, (Val)("gale+terra"))) { { Arr t73 = J.It(J.Get(self, N.stones, ref S[598])); for (int it73 = 0; it73 < t73.n; it73++) { Val s_190 = t73.a[it73];
{ _ = J.Set(s_190, N.life, ref S[600], Lib.Min(J.Gn(s_190, N.life, ref S[599]), 0.01d));
} } }
Val geo_186 = (Val)new Three.CylinderGeometry(2.3d, 1.2d, 0.9d, 8d);
_ = J.M(geo_186, N.translate, ref S[601], 0d, (-0.45d), 0d);
Val mesh_187 = (Val)new Three.Mesh(geo_186, rockMat_20());
_ = J.Set(mesh_187, N.castShadow, ref S[602], true);
_ = J.M(J.Get(mesh_187, N.position, ref S[603]), N.set, ref S[604], J.X(J.Get(pl_179, N.pos, ref S[605]), ref S[606]), (J.Yn(J.Get(pl_179, N.pos, ref S[607]), ref S[608]) - 0.05d), J.Z(J.Get(pl_179, N.pos, ref S[609]), ref S[610]));
_ = J.M(J.Get(G_178, N.scene, ref S[611]), N.add, ref S[612], mesh_187);
Val glow_188 = M_fx.glowSprite_24((Val)(8382207d), 6d, 0.6d);
_ = J.Set(J.Get(glow_188, N.position, ref S[614]), N.y, ref S[615], (-1d));
_ = J.M(mesh_187, N.add, ref S[616], glow_188);
Val s_189 = J.O(L13, J.X(J.Get(pl_179, N.pos, ref S[617]), ref S[618]), J.Z(J.Get(pl_179, N.pos, ref S[619]), ref S[620]), 2.3d, (J.Yn(J.Get(pl_179, N.pos, ref S[621]), ref S[622]) - 0.05d), (J.Yn(J.Get(pl_179, N.pos, ref S[623]), ref S[624]) - 1.2d), (J.Xn(f_181, ref S[625]) * 8.5d), (J.Zn(f_181, ref S[626]) * 8.5d), 2.4d, true, 6.5d, mesh_187);
_ = J.M(J.Get(G_178, N.platforms, ref S[627]), N.push, ref S[628], s_189);
_ = J.M(J.Get(self, N.stones, ref S[629]), N.push, ref S[630], s_189);
_ = J.Set(J.Get(pl_179, N.vel, ref S[632]), N.y, ref S[633], 0d);
} else if (J.Eq(key_180, (Val)("ember+terra"))) { Val mesh_191 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.25d, 0d), M_shaders.shiny_9(J.O(L14, 3811878d, 16734746d, 1.3d, true, 0.8d)));
_ = J.Set(mesh_191, N.castShadow, ref S[634], true);
_ = J.M(J.Get(G_178, N.scene, ref S[635]), N.add, ref S[636], mesh_191);
Val glow_192 = M_fx.glowSprite_24((Val)(16742954d), 7d, 0.6d);
_ = J.M(mesh_191, N.add, ref S[637], glow_192);
_ = J.M(J.Get(self, N.meteors, ref S[638]), N.push, ref S[639], J.O(L15, (Val)new Three.Vector3((J.Xn(J.Get(pl_179, N.pos, ref S[640]), ref S[641]) + (J.Xn(f_181, ref S[642]) * 2d)), (J.Yn(J.Get(pl_179, N.pos, ref S[643]), ref S[644]) + 1.4d), (J.Zn(J.Get(pl_179, N.pos, ref S[645]), ref S[646]) + (J.Zn(f_181, ref S[647]) * 2d))), J.M(f_181, N.clone, ref S[648]), 15d, 3d, 3.4d, mesh_191, Lib.New_Set()));
} else if (J.Eq(key_180, (Val)("ember+tide"))) { Val base_193 = J.M(J.Get(pl_179, N.pos, ref S[649]), N.clone, ref S[650]);
_ = J.Set(J.Get(pl_179, N.vel, ref S[652]), N.y, ref S[653], 26d);
_ = J.Set(pl_179, N.grounded, ref S[654], false);
_ = J.Set(pl_179, N.standingOn, ref S[655], Val.Null);
_ = J.Set(pl_179, N.launched, ref S[656], true);
_ = J.Set(pl_179, N.airT, ref S[657], 0.2d);
_ = J.Set(pl_179, N.coyote, ref S[658], 0d);
_ = J.M(J.Get(self, N.geysers, ref S[659]), N.push, ref S[660], J.O(L16, base_193, 0d));
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(G_178, N.shake, ref S[661], 0.5d);
_ = J.M(self, N.waterAt, ref S[662], base_193, 4d);
{ Arr t77 = J.It(J.Get(G_178, N.gloomlings, ref S[663])); for (int it77 = 0; it77 < t77.n; it77++) { Val g_194 = t77.a[it77];
{ if ((!J.T(J.Get(g_194, N.dead, ref S[664])) && (J.N(J.M(J.Get(g_194, N.pos, ref S[667]), N.distanceTo, ref S[668], base_193)) < 6.5d))) { _ = J.M(g_194, N.damage, ref S[669], 1d, base_193, G_178, 7d);
if (!J.T(J.Get(g_194, N.dead, ref S[670]))) { _ = J.Set(J.Get(g_194, N.vel, ref S[672]), N.y, ref S[673], 14d);
_ = J.Set(g_194, N.air, ref S[674], true);
_ = J.Set(g_194, N.soak, ref S[675], 5d);
}
}
} } }
} else if (J.Eq(key_180, (Val)("gale+tide"))) { _ = J.Set(self, N.frost, ref S[678], J.O(L17, 6d, (J.Yn(J.Get(pl_179, N.pos, ref S[676]), ref S[677]) - 0.02d), 1000000000d, 1000000000d));
if (!J.T(J.Get(pl_179, N.grounded, ref S[679]))) { _ = J.Set(J.Get(pl_179, N.vel, ref S[683]), N.y, ref S[684], Lib.Max(J.Yn(J.Get(pl_179, N.vel, ref S[681]), ref S[682]), 0d));
}
_ = M_audio.sfx_20((Val)("ice"), 1d);
} else if (J.Eq(key_180, (Val)("terra+tide"))) { double bx_195 = (J.Xn(J.Get(pl_179, N.pos, ref S[685]), ref S[686]) + (J.Xn(f_181, ref S[687]) * 2.6d));
double bz_196 = (J.Zn(J.Get(pl_179, N.pos, ref S[688]), ref S[689]) + (J.Zn(f_181, ref S[690]) * 2.6d));
double gy_197 = M_world.groundAt_143(bx_195, bz_196, (J.Yn(J.Get(pl_179, N.pos, ref S[691]), ref S[692]) + 1.5d));
if (((gy_197 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_179, N.pos, ref S[695]), ref S[696]) - gy_197) > 12d))) { _ = J.Set(J.Get(self, N.cd, ref S[698]), N.combo, ref S[699], 0.4d);
_ = M_fx.burst_22(J.Get(pl_179, N.pos, ref S[700]), J.O(L2, 10d, 10217594d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.endBloom, ref S[701]);
Val grp_198 = (Val)new Three.Group();
_ = J.M(J.Get(grp_198, N.position, ref S[702]), N.set, ref S[703], bx_195, gy_197, bz_196);
double H_199 = 12.6d;
Val sg_200 = (Val)new Three.CylinderGeometry(0.3d, 0.55d, H_199, 7d);
_ = J.M(sg_200, N.translate, ref S[704], 0d, (H_199 / 2d), 0d);
Val stalk_201 = (Val)new Three.Mesh(sg_200, (Val)new Three.MeshLambertMaterial(J.O(L18, 5221962d)));
_ = J.Set(stalk_201, N.castShadow, ref S[705], true);
_ = J.M(grp_198, N.add, ref S[706], stalk_201);
Val top_202 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.9d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L19, 16752324d, 5579315d, true)));
_ = J.Set(J.Get(top_202, N.position, ref S[708]), N.y, ref S[709], (H_199 + 0.5d));
_ = J.M(grp_198, N.add, ref S[710], top_202);
Val leafGeo_203 = (Val)new Three.CylinderGeometry(1.6d, 1.1d, 0.3d, 8d);
Val leafMat_204 = (Val)new Three.MeshLambertMaterial(J.O(L20, 8313175d, true));
Val leaves_205 = J.A();
double a0_206 = Lib.Atan2((J.Zn(J.Get(pl_179, N.pos, ref S[711]), ref S[712]) - bz_196), (J.Xn(J.Get(pl_179, N.pos, ref S[713]), ref S[714]) - bx_195));
{ double i_207 = 0d;
for (; (i_207 < 5d); i_207++) { { double a_208 = (a0_206 + (i_207 * 1.75d));
double h_209 = (2.3d * (i_207 + 1d));
Val m_210 = (Val)new Three.Mesh(leafGeo_203, leafMat_204);
_ = J.Set(m_210, N.castShadow, ref S[715], true);
_ = J.Set(m_210, N.receiveShadow, ref S[716], true);
_ = J.M(J.Get(m_210, N.position, ref S[717]), N.set, ref S[718], (Lib.Cos(a_208) * 2.3d), (h_209 - 0.15d), (Lib.Sin(a_208) * 2.3d));
_ = J.M(grp_198, N.add, ref S[719], m_210);
Val pf_211 = J.O(L21, (bx_195 + (Lib.Cos(a_208) * 2.3d)), (bz_196 + (Lib.Sin(a_208) * 2.3d)), 1.6d, gy_197, (gy_197 - 0.4d), true, h_209);
_ = J.M(J.Get(G_178, N.platforms, ref S[720]), N.push, ref S[721], pf_211);
_ = J.M(leaves_205, N.push, ref S[722], pf_211);
} } }
_ = J.Set(J.Get(grp_198, N.scale, ref S[724]), N.y, ref S[725], 0.01d);
_ = J.M(J.Get(G_178, N.scene, ref S[726]), N.add, ref S[727], grp_198);
_ = J.Set(self, N.bloom, ref S[728], J.O(L22, grp_198, leaves_205, gy_197, 0d, 24d));
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
_ = J.M(self, N.waterAt, ref S[729], (Val)new Three.Vector3(bx_195, gy_197, bz_196), 3d);
}





return (Val)(true);
}
public static Val Spells_25_endBloom(Val self) { Val b_212 = J.Get(self, N.bloom, ref S[730]);
if (!J.T(b_212)) { return default(Val);
}
Val G_213 = J.Get(self, N.G, ref S[731]);
{ Arr t83 = J.It(J.Get(b_212, N.leaves, ref S[732])); for (int it83 = 0; it83 < t83.n; it83++) { Val l_214 = t83.a[it83];
{ double i_215 = J.N(J.M(J.Get(G_213, N.platforms, ref S[733]), N.indexOf, ref S[734], l_214));
if ((i_215 >= 0d)) { _ = J.M(J.Get(G_213, N.platforms, ref S[735]), N.splice, ref S[736], i_215, 1d);
}
} } }
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(b_212, N.grp, ref S[737]), N.position, ref S[738]), N.clone, ref S[739]), N.setY, ref S[740], J.Add(J.Get(b_212, N.gy, ref S[741]), (Val)(6d))), J.O(L2, 40d, 10217594d, 6d, 0.8d, 0.5d));
_ = J.M(J.Get(G_213, N.scene, ref S[742]), N.remove, ref S[743], J.Get(b_212, N.grp, ref S[744]));
_ = J.Set(self, N.bloom, ref S[745], Val.Null);
return default(Val);
}
public static Val Spells_25_fireAt(Val self, Val pos_216, Val r_217, Val dmg_218, Val p17_3) { Val heavy_219 = J.Def(p17_3) ? p17_3 : (Val)(false);
Val G_220 = J.Get(self, N.G, ref S[746]);
bool hit_221 = false;
{ Arr t84 = J.It(J.Get(G_220, N.fires, ref S[747])); for (int it84 = 0; it84 < t84.n; it84++) { Val b_222 = t84.a[it84];
{ if (((!J.T(J.Get(b_222, N.lit, ref S[748])) || J.T(J.Get(b_222, N.minor, ref S[749]))) && (J.N(J.M(J.Get(b_222, N.top, ref S[752]), N.distanceTo, ref S[753], pos_216)) < J.N(J.Add(r_217, (Val)(1.2d)))))) { _ = J.M(b_222, N.light, ref S[754], G_220);
_ = (hit_221 = true);
}
} } }
{ Arr t85 = J.It(J.Get(G_220, N.brambles, ref S[755])); for (int it85 = 0; it85 < t85.n; it85++) { Val b_223 = t85.a[it85];
{ if (((J.Eq(J.Get(b_223, N.state, ref S[756]), (Val)(0d)) && (Lib.Hypot((J.Xn(J.Get(b_223, N.pos, ref S[763]), ref S[764]) - J.Xn(pos_216, ref S[765])), (J.Zn(J.Get(b_223, N.pos, ref S[766]), ref S[767]) - J.Zn(pos_216, ref S[768]))) < J.N(J.Add(r_217, (Val)(1.3d))))) && (Math.Abs(((J.Yn(J.Get(b_223, N.pos, ref S[772]), ref S[773]) + 1.5d) - J.Yn(pos_216, ref S[774]))) < J.N(J.Add(r_217, (Val)(2.5d)))))) { _ = J.M(b_223, N.ignite, ref S[775]);
_ = (hit_221 = true);
}
} } }
if (J.T(J.M(J.Get(G_220, N.quests, ref S[776]), N.fireAt, ref S[777], pos_216, r_217, dmg_218))) { _ = (hit_221 = true);
}
if (J.T(J.M(J.Get(G_220, N.wonders, ref S[778]), N.fireAt, ref S[779], pos_216, r_217))) { _ = (hit_221 = true);
}
if (J.T(J.M(J.Get(G_220, N.cinder, ref S[780]), N.fireAt, ref S[781], pos_216, r_217))) { _ = (hit_221 = true);
}
if (J.T(J.M(J.Get(G_220, N.cisles, ref S[782]), N.fireAt, ref S[783], pos_216, r_217))) { _ = (hit_221 = true);
}
{ Arr t86 = J.It(J.Get(G_220, N.extras, ref S[784])); for (int it86 = 0; it86 < t86.n; it86++) { Val m_224 = t86.a[it86];
{ if (J.T(J.M(m_224, N.fireAt, ref S[785], pos_216, r_217))) { _ = (hit_221 = true);
}
} } }
if (J.T(J.M(J.Get(G_220, N.home, ref S[786]), N.fireAt, ref S[787], pos_216, r_217))) { _ = (hit_221 = true);
}
_ = J.Set(self, N.hitKind, ref S[788], "fire");
if (J.T(dmg_218)) { { Arr t87 = J.It(J.Get(G_220, N.gloomlings, ref S[789])); for (int it87 = 0; it87 < t87.n; it87++) { Val g_225 = t87.a[it87];
{ if (((!J.T(J.Get(g_225, N.dead, ref S[790])) && (Lib.Hypot((J.Xn(J.Get(g_225, N.pos, ref S[797]), ref S[798]) - J.Xn(pos_216, ref S[799])), (J.Zn(J.Get(g_225, N.pos, ref S[800]), ref S[801]) - J.Zn(pos_216, ref S[802]))) < J.N(J.Add(r_217, (Val)(0.9d))))) && (Math.Abs(((J.Yn(J.Get(g_225, N.pos, ref S[806]), ref S[807]) + 0.8d) - J.Yn(pos_216, ref S[808]))) < J.N(J.Add(r_217, (Val)(1.4d)))))) { _ = J.M(g_225, N.damage, ref S[809], dmg_218, pos_216, G_220, 9d, heavy_219);
_ = (hit_221 = true);
}
} } }
}
_ = J.Set(self, N.hitKind, ref S[810], Val.Null);
return (Val)(hit_221);
}
public static Val Spells_25_sideHit(Val self, Val b_226) { Val G_227 = J.Get(self, N.G, ref S[811]);
Val best_228 = Val.Null;
double bd_229 = 14d;
{ Arr t88 = J.It(J.Get(G_227, N.gloomlings, ref S[812])); for (int it88 = 0; it88 < t88.n; it88++) { Val g_230 = t88.a[it88];
{ if ((J.T(J.Get(g_230, N.dead, ref S[813])) || (J.T(J.Get(g_230, N.boss, ref S[814])) && !J.Eq(J.Get(g_230, N.state, ref S[815]), (Val)("exposed"))))) { continue;
}
double dx_231 = (J.Xn(J.Get(g_230, N.pos, ref S[816]), ref S[817]) - J.Xn(J.Get(b_226, N.pos, ref S[818]), ref S[819]));
double dz_232 = (J.Zn(J.Get(g_230, N.pos, ref S[820]), ref S[821]) - J.Zn(J.Get(b_226, N.pos, ref S[822]), ref S[823]));
double d_233 = Lib.Hypot(dx_231, dz_232);
if (((d_233 < bd_229) && (((dx_231 * J.Xn(J.Get(b_226, N.vel, ref S[828]), ref S[829])) + (dz_232 * J.Zn(J.Get(b_226, N.vel, ref S[830]), ref S[831]))) > 0d))) { _ = (bd_229 = d_233);
_ = (best_228 = g_230);
}
} } }
if (J.T(best_228)) { double sp_234 = J.N(J.M(J.Get(b_226, N.vel, ref S[832]), N.length, ref S[833]));
_ = J.M(J.M(J.M(v3_13, N.set, ref S[834], (J.Xn(J.Get(best_228, N.pos, ref S[835]), ref S[836]) - J.Xn(J.Get(b_226, N.pos, ref S[837]), ref S[838])), ((J.Yn(J.Get(best_228, N.pos, ref S[839]), ref S[840]) + 0.8d) - J.Yn(J.Get(b_226, N.pos, ref S[841]), ref S[842])), (J.Zn(J.Get(best_228, N.pos, ref S[843]), ref S[844]) - J.Zn(J.Get(b_226, N.pos, ref S[845]), ref S[846]))), N.normalize, ref S[847]), N.multiplyScalar, ref S[848], sp_234);
_ = J.M(J.M(J.Get(b_226, N.vel, ref S[849]), N.lerp, ref S[850], v3_13, 0.18d), N.setLength, ref S[851], sp_234);
}
{ Arr t89 = J.It(J.Get(G_227, N.gloomlings, ref S[852])); for (int it89 = 0; it89 < t89.n; it89++) { Val g_235 = t89.a[it89];
{ if (((!J.T(J.Get(g_235, N.dead, ref S[853])) && (Lib.Hypot((J.Xn(J.Get(g_235, N.pos, ref S[862]), ref S[863]) - J.Xn(J.Get(b_226, N.pos, ref S[864]), ref S[865])), (J.Zn(J.Get(g_235, N.pos, ref S[866]), ref S[867]) - J.Zn(J.Get(b_226, N.pos, ref S[868]), ref S[869]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_235, N.pos, ref S[874]), ref S[875]) + 0.8d) - J.Yn(J.Get(b_226, N.pos, ref S[876]), ref S[877]))) < 1.6d))) { _ = J.Set(self, N.hitKind, ref S[878], "fire");
_ = J.M(g_235, N.damage, ref S[879], 1d, J.Get(b_226, N.pos, ref S[880]), G_227, 7d);
_ = J.Set(self, N.hitKind, ref S[881], Val.Null);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Spells_25_update(Val self, Val dt_236) { Val G_237 = J.Get(self, N.G, ref S[882]);
Val pl_238 = J.Get(G_237, N.player, ref S[883]);
{ Arr t90 = J.Walk(J.Get(self, N.cd, ref S[884])); for (int it90 = 0; it90 < t90.n; it90++) { string k_239 = J.S(t90.a[it90]);
{ _ = J.SetK(J.Get(self, N.cd, ref S[890]), k_239, Lib.Max(0d, (J.N(J.GetK(J.Get(self, N.cd, ref S[886]), k_239)) - (((J.N(dt_236) * (J.NN(out Val t92, J.Get(G_237, N.cdRate, ref S[887])) ? J.N(t92) : 1d)) * ((k_239 == "combo") ? (J.NN(out Val t93, J.Get(G_237, N.comboRate, ref S[888])) ? J.N(t93) : 1d) : 1d)) * (((k_239 == "tide") && J.T(J.Get(G_237, N.gourd, ref S[889]))) ? 2d : 1d)))));
} } }
{ double i_240 = (J.Len(J.Get(self, N.splashes, ref S[891])) - 1d);
for (; (i_240 >= 0d); i_240--) { { Val b_241 = default(Val);
b_241 = J.At(J.Get(self, N.splashes, ref S[892]), i_240);
_ = J.Set(b_241, N.life, ref S[894], (J.Gn(b_241, N.life, ref S[893]) - J.N(dt_236)));
_ = J.Set(J.Tmp(out Val t94, J.Get(b_241, N.vel, ref S[895])), N.y, ref S[897], (J.Yn(t94, ref S[896]) - (26d * J.N(dt_236))));
_ = J.M(J.Get(b_241, N.pos, ref S[898]), N.addScaledVector, ref S[899], J.Get(b_241, N.vel, ref S[900]), dt_236);
_ = J.M(J.Get(J.Get(b_241, N.spr, ref S[901]), N.position, ref S[902]), N.copy, ref S[903], J.Get(b_241, N.pos, ref S[904]));
_ = M_fx.spawn_19(J.Get(b_241, N.pos, ref S[905]), J.O(L6, ((Lib.Random() - 0.5d) * 1.5d), Lib.Random(), ((Lib.Random() - 0.5d) * 1.5d)), J.O(L23, 9422079d, 0.4d, 0.4d, 6d));
bool floor_242 = (J.Yn(J.Get(b_241, N.pos, ref S[914]), ref S[915]) < (M_world.groundAt_143(J.Xn(J.Get(b_241, N.pos, ref S[916]), ref S[917]), J.Zn(J.Get(b_241, N.pos, ref S[918]), ref S[919]), (J.Yn(J.Get(b_241, N.pos, ref S[920]), ref S[921]) + 2.5d)) + 0.15d));
bool hit_243 = ((floor_242 || (J.Gn(b_241, N.life, ref S[923]) <= 0d)) || (J.Yn(J.Get(b_241, N.pos, ref S[926]), ref S[927]) < (-40d)));
if (!hit_243) { { Arr t95 = J.It(J.Get(G_237, N.wells, ref S[928])); for (int it95 = 0; it95 < t95.n; it95++) { Val sp_244 = t95.a[it95];
{ if ((J.N(J.M(J.Get(sp_244, N.top, ref S[932]), N.distanceTo, ref S[933], J.Get(b_241, N.pos, ref S[934]))) < 1.7d)) { _ = (hit_243 = true);
}
} } }
{ Arr t96 = J.It(J.Get(J.Get(G_237, N.quests, ref S[935]), N.charges, ref S[936])); for (int it96 = 0; it96 < t96.n; it96++) { Val c_245 = t96.a[it96];
{ if ((!J.Eq(J.Get(c_245, N.kind, ref S[937]), (Val)("wind")) && (J.N(J.M(J.Get(c_245, N.top, ref S[941]), N.distanceTo, ref S[942], J.Get(b_241, N.pos, ref S[943]))) < 1.7d))) { _ = (hit_243 = true);
}
} } }
if (((((J.T(J.M(J.Get(G_237, N.quests, ref S[944]), N.solidHit, ref S[945], J.Get(b_241, N.pos, ref S[946]))) || J.T(J.M(J.Get(G_237, N.wonders, ref S[947]), N.solidHit, ref S[948], J.Get(b_241, N.pos, ref S[949])))) || J.T(J.M(J.Get(G_237, N.cinder, ref S[950]), N.solidHit, ref S[951], J.Get(b_241, N.pos, ref S[952])))) || J.T(J.M(J.Get(G_237, N.cisles, ref S[953]), N.solidHit, ref S[954], J.Get(b_241, N.pos, ref S[955])))) || J.T(J.M(J.Get(G_237, N.extras, ref S[956]), N.some, ref S[957], J.F1((_20, m_246) => J.M(m_246, N.solidHit, ref S[958], J.Get(b_241, N.pos, ref S[959]))))))) { _ = (hit_243 = true);
}
{ Arr t97 = J.It(J.Get(J.Get(G_237, N.quests, ref S[960]), N.nests, ref S[961])); for (int it97 = 0; it97 < t97.n; it97++) { Val n_247 = t97.a[it97];
{ if ((!J.T(J.Get(n_247, N.dead, ref S[962])) && (J.N(J.M(J.Get(n_247, N.top, ref S[966]), N.distanceTo, ref S[967], J.Get(b_241, N.pos, ref S[968]))) < 2.2d))) { _ = (hit_243 = true);
}
} } }
{ Arr t98 = J.It(J.Get(G_237, N.seeds, ref S[969])); for (int it98 = 0; it98 < t98.n; it98++) { Val sd_248 = t98.a[it98];
{ if ((!J.T(J.Get(sd_248, N.grown, ref S[970])) && (J.N(J.M(J.Get(sd_248, N.pos, ref S[974]), N.distanceTo, ref S[975], J.Get(b_241, N.pos, ref S[976]))) < 1.6d))) { _ = (hit_243 = true);
}
} } }
{ Arr t99 = J.It(J.Get(G_237, N.gloomlings, ref S[977])); for (int it99 = 0; it99 < t99.n; it99++) { Val g_249 = t99.a[it99];
{ if (((!J.T(J.Get(g_249, N.dead, ref S[978])) && (Lib.Hypot((J.Xn(J.Get(g_249, N.pos, ref S[987]), ref S[988]) - J.Xn(J.Get(b_241, N.pos, ref S[989]), ref S[990])), (J.Zn(J.Get(g_249, N.pos, ref S[991]), ref S[992]) - J.Zn(J.Get(b_241, N.pos, ref S[993]), ref S[994]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_249, N.pos, ref S[999]), ref S[1000]) + 0.8d) - J.Yn(J.Get(b_241, N.pos, ref S[1001]), ref S[1002]))) < 1.4d))) { _ = (hit_243 = true);
}
} } }
}
if ((((hit_243 && floor_242) && (J.N(J.Get(b_241, N.bounce, ref S[1004])) > 0d)) && (J.Gn(b_241, N.life, ref S[1006]) > 0d))) { _ = (J.N(J.Set(b_241, N.bounce, ref S[1008], J.N(J.Get(b_241, N.bounce, ref S[1007])) - 1d)) + 1d);
_ = J.M(self, N.waterAt, ref S[1009], J.Get(b_241, N.pos, ref S[1010]), J.Get(b_241, N.r, ref S[1011]));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.Get(b_241, N.pos, ref S[1012]), J.O(L24, 20d, 9422079d, 5d, 0.5d, 0.4d, 3d, 16d));
_ = J.Set(J.Get(b_241, N.pos, ref S[1020]), N.y, ref S[1021], (M_world.groundAt_143(J.Xn(J.Get(b_241, N.pos, ref S[1014]), ref S[1015]), J.Zn(J.Get(b_241, N.pos, ref S[1016]), ref S[1017]), (J.Yn(J.Get(b_241, N.pos, ref S[1018]), ref S[1019]) + 2.5d)) + 0.2d));
_ = J.Set(J.Get(b_241, N.vel, ref S[1023]), N.y, ref S[1024], 9d);
_ = J.Set(J.Tmp(out Val t102, J.Get(b_241, N.vel, ref S[1025])), N.x, ref S[1027], (J.Xn(t102, ref S[1026]) * 0.6d));
_ = J.Set(J.Tmp(out Val t103, J.Get(b_241, N.vel, ref S[1028])), N.z, ref S[1030], (J.Zn(t103, ref S[1029]) * 0.6d));
continue;
}
if (hit_243) { _ = J.M(self, N.waterAt, ref S[1031], J.Get(b_241, N.pos, ref S[1032]), (J.T(out double t104, J.Gn(b_241, N.r, ref S[1033])) ? t104 : 3d));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.Get(b_241, N.pos, ref S[1034]), J.O(L24, 26d, 9422079d, 6d, 0.6d, 0.45d, 3d, 16d));
_ = J.M(J.Get(G_237, N.scene, ref S[1035]), N.remove, ref S[1036], J.Get(b_241, N.spr, ref S[1037]));
_ = J.M(J.Get(self, N.splashes, ref S[1038]), N.splice, ref S[1039], i_240, 1d);
}
} } }
{ double i_250 = (J.Len(J.Get(self, N.geysers, ref S[1040])) - 1d);
for (; (i_250 >= 0d); i_250--) { { Val g_251 = J.At(J.Get(self, N.geysers, ref S[1041]), i_250);
_ = J.Set(g_251, N.t, ref S[1043], J.Add(J.Get(g_251, N.t, ref S[1042]), dt_236));
{ double k_252 = 0d;
for (; (k_252 < 8d); k_252++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1044], (J.Xn(J.Get(g_251, N.pos, ref S[1045]), ref S[1046]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(g_251, N.pos, ref S[1047]), ref S[1048]) + (Lib.Random() * 2d)), (J.Zn(J.Get(g_251, N.pos, ref S[1049]), ref S[1050]) + ((Lib.Random() - 0.5d) * 1.6d))), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (14d + (Lib.Random() * 12d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L7, ((Lib.Random() < 0.7d) ? 15398655d : 10473727d), 0.9d, 0.9d, 1.2d));
} } }
if ((J.N(J.Get(g_251, N.t, ref S[1052])) > 0.9d)) { _ = J.M(J.Get(self, N.geysers, ref S[1053]), N.splice, ref S[1054], i_250, 1d);
}
} } }
if (J.T(J.Get(self, N.frost, ref S[1055]))) { Val fr_253 = J.Get(self, N.frost, ref S[1056]);
_ = J.Set(fr_253, N.t, ref S[1058], (J.N(J.Get(fr_253, N.t, ref S[1057])) - J.N(dt_236)));
if ((J.T(J.Get(pl_238, N.grounded, ref S[1059])) && !(J.T(J.Get(pl_238, N.standingOn, ref S[1060])) && J.T(J.Get(J.Get(pl_238, N.standingOn, ref S[1061]), N.ice, ref S[1062]))))) { _ = J.Set(fr_253, N.y, ref S[1065], (J.Yn(J.Get(pl_238, N.pos, ref S[1063]), ref S[1064]) - 0.02d));
}
if (((Lib.Hypot((J.Xn(J.Get(pl_238, N.pos, ref S[1072]), ref S[1073]) - J.Gn(fr_253, N.lx, ref S[1074])), (J.Zn(J.Get(pl_238, N.pos, ref S[1075]), ref S[1076]) - J.Gn(fr_253, N.lz, ref S[1077]))) > 1.15d) && (J.Yn(J.Get(pl_238, N.pos, ref S[1081]), ref S[1082]) > (J.Yn(fr_253, ref S[1083]) - 1.2d)))) { Val f_254 = J.M(pl_238, N.facing, ref S[1084]);
double x_255 = (J.Xn(J.Get(pl_238, N.pos, ref S[1085]), ref S[1086]) + (J.Xn(f_254, ref S[1087]) * 0.7d));
double z_256 = (J.Zn(J.Get(pl_238, N.pos, ref S[1088]), ref S[1089]) + (J.Zn(f_254, ref S[1090]) * 0.7d));
_ = J.Set(fr_253, N.lx, ref S[1093], J.X(J.Get(pl_238, N.pos, ref S[1091]), ref S[1092]));
_ = J.Set(fr_253, N.lz, ref S[1096], J.Z(J.Get(pl_238, N.pos, ref S[1094]), ref S[1095]));
Val mesh_257 = (Val)new Three.Mesh(J.Get(self, N.iceGeo, ref S[1097]), J.Get(self, N.iceMat, ref S[1098]));
_ = J.M(J.Get(mesh_257, N.position, ref S[1099]), N.set, ref S[1100], x_255, J.Y(fr_253, ref S[1101]), z_256);
_ = J.Set(J.Get(mesh_257, N.rotation, ref S[1103]), N.y, ref S[1104], (Lib.Random() * 6d));
_ = J.Set(mesh_257, N.receiveShadow, ref S[1105], true);
_ = J.M(J.Get(G_237, N.scene, ref S[1106]), N.add, ref S[1107], mesh_257);
Val pf_258 = J.O(L25, x_255, z_256, 1.95d, J.Y(fr_253, ref S[1108]), (J.Yn(fr_253, ref S[1109]) - 0.5d), true, true, 7d, mesh_257);
_ = J.M(J.Get(G_237, N.platforms, ref S[1110]), N.push, ref S[1111], pf_258);
_ = J.M(J.Get(self, N.ices, ref S[1112]), N.push, ref S[1113], pf_258);
{ double k_259 = 0d;
for (; (k_259 < 4d); k_259++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1114], (x_255 + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(fr_253, ref S[1115]) + 0.2d), (z_256 + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, 1.5d, 0d), J.O(L26, 14677759d, 0.6d, 0.25d));
} } }
}
if ((J.N(J.Get(fr_253, N.t, ref S[1117])) <= 0d)) { _ = J.Set(self, N.frost, ref S[1118], Val.Null);
}
}
{ double i_260 = (J.Len(J.Get(self, N.ices, ref S[1119])) - 1d);
for (; (i_260 >= 0d); i_260--) { { Val c_261 = J.At(J.Get(self, N.ices, ref S[1120]), i_260);
_ = J.Set(c_261, N.life, ref S[1122], (J.Gn(c_261, N.life, ref S[1121]) - J.N(dt_236)));
if ((J.Gn(c_261, N.life, ref S[1124]) < 0.6d)) { _ = J.M(J.Get(J.Get(c_261, N.mesh, ref S[1125]), N.scale, ref S[1126]), N.setScalar, ref S[1127], Lib.Max(0.01d, (J.Gn(c_261, N.life, ref S[1128]) / 0.6d)));
}
if ((J.Gn(c_261, N.life, ref S[1130]) <= 0d)) { _ = J.Set(c_261, N.solid, ref S[1131], false);
_ = J.M(J.Get(G_237, N.scene, ref S[1132]), N.remove, ref S[1133], J.Get(c_261, N.mesh, ref S[1134]));
_ = J.M(J.Get(G_237, N.platforms, ref S[1135]), N.splice, ref S[1136], J.M(J.Get(G_237, N.platforms, ref S[1137]), N.indexOf, ref S[1138], c_261), 1d);
_ = J.M(J.Get(self, N.ices, ref S[1139]), N.splice, ref S[1140], i_260, 1d);
}
} } }
if (J.T(J.Get(self, N.bloom, ref S[1141]))) { Val b_262 = J.Get(self, N.bloom, ref S[1142]);
_ = J.Set(b_262, N.t, ref S[1144], J.Add(J.Get(b_262, N.t, ref S[1143]), dt_236));
_ = J.Set(b_262, N.life, ref S[1146], (J.Gn(b_262, N.life, ref S[1145]) - J.N(dt_236)));
double e_263 = (1d - Lib.Pow((1d - Lib.Min(1d, (J.N(J.Get(b_262, N.t, ref S[1147])) / 0.7d))), 3d));
_ = J.Set(J.Get(J.Get(b_262, N.grp, ref S[1150]), N.scale, ref S[1151]), N.y, ref S[1152], Lib.Max(0.01d, e_263));
{ Arr t107 = J.It(J.Get(b_262, N.leaves, ref S[1153])); for (int it107 = 0; it107 < t107.n; it107++) { Val l_264 = t107.a[it107];
{ _ = J.Set(l_264, N.top, ref S[1156], J.Add(J.Get(b_262, N.gy, ref S[1154]), (Val)((J.N(J.Get(l_264, N.h, ref S[1155])) * e_263))));
_ = J.Set(l_264, N.bottom, ref S[1158], (J.N(J.Get(l_264, N.top, ref S[1157])) - 0.4d));
} } }
if ((J.Gn(b_262, N.life, ref S[1160]) < 1.5d)) { _ = J.Set(J.Get(J.Get(b_262, N.grp, ref S[1164]), N.rotation, ref S[1165]), N.z, ref S[1166], (Lib.Sin((J.Gn(b_262, N.life, ref S[1163]) * 30d)) * 0.01d));
}
if ((J.Gn(b_262, N.life, ref S[1168]) <= 0d)) { _ = J.M(self, N.endBloom, ref S[1169]);
}
}
{ double i_265 = (J.Len(J.Get(self, N.bolts, ref S[1170])) - 1d);
for (; (i_265 >= 0d); i_265--) { { Val b_266 = J.At(J.Get(self, N.bolts, ref S[1171]), i_265);
_ = J.Set(b_266, N.life, ref S[1173], (J.Gn(b_266, N.life, ref S[1172]) - J.N(dt_236)));
_ = J.M(J.Get(b_266, N.pos, ref S[1174]), N.addScaledVector, ref S[1175], J.Get(b_266, N.vel, ref S[1176]), dt_236);
_ = J.M(J.Get(J.Get(b_266, N.spr, ref S[1177]), N.position, ref S[1178]), N.copy, ref S[1179], J.Get(b_266, N.pos, ref S[1180]));
_ = J.M(J.Get(J.Get(b_266, N.spr, ref S[1181]), N.scale, ref S[1182]), N.setScalar, ref S[1183], (1.6d + (Lib.Random() * 0.5d)));
{ double k_269 = 0d;
for (; (k_269 < 2d); k_269++) { { _ = M_fx.spawn_19(J.Get(b_266, N.pos, ref S[1184]), J.O(L6, ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d)), J.O(L26, (J.T(k_269) ? 16765040d : 16742954d), 0.35d, 0.4d));
} } }
Val hit_267 = (J.T(J.Get(b_266, N.side, ref S[1185])) ? J.M(self, N.sideHit, ref S[1186], b_266) : J.M(self, N.fireAt, ref S[1187], J.Get(b_266, N.pos, ref S[1188]), 0.5d, 1d));
bool ground_268 = (J.Yn(J.Get(b_266, N.pos, ref S[1197]), ref S[1198]) < (M_world.groundAt_143(J.Xn(J.Get(b_266, N.pos, ref S[1199]), ref S[1200]), J.Zn(J.Get(b_266, N.pos, ref S[1201]), ref S[1202]), (J.Yn(J.Get(b_266, N.pos, ref S[1203]), ref S[1204]) + 3d)) + 0.1d));
if (((J.T(hit_267) || ground_268) || (J.Gn(b_266, N.life, ref S[1206]) <= 0d))) { _ = M_fx.burst_22(J.Get(b_266, N.pos, ref S[1207]), J.O(L2, 16d, 16752704d, 5d, 0.45d, 0.45d));
if (((!J.T(J.Get(b_266, N.side, ref S[1208])) && (J.T(hit_267) || ground_268)) && J.T((J.NN(out Val t109, J.Get(G_237, N.charms, ref S[1209])) ? J.M(t109, N.on, ref S[1210], "slag") : default(Val))))) { _ = J.M(self, N.fireAt, ref S[1211], J.Get(b_266, N.pos, ref S[1212]), 2.6d, 1d);
_ = M_fx.burst_22(J.Get(b_266, N.pos, ref S[1213]), J.O(L3, 40d, 16738848d, 9d, 0.6d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("ember"), 1d);
}
_ = J.M(J.Get(G_237, N.scene, ref S[1214]), N.remove, ref S[1215], J.Get(b_266, N.spr, ref S[1216]));
_ = J.M(J.Get(self, N.bolts, ref S[1217]), N.splice, ref S[1218], i_265, 1d);
}
} } }
{ double i_270 = (J.Len(J.Get(self, N.pillars, ref S[1219])) - 1d);
for (; (i_270 >= 0d); i_270--) { { Val p_271 = J.At(J.Get(self, N.pillars, ref S[1220]), i_270);
if (J.T(J.Get(p_271, N.rising, ref S[1221]))) { _ = J.Set(p_271, N.top, ref S[1225], Lib.Min(J.N(J.Get(p_271, N.target, ref S[1222])), J.N(J.Add(J.Get(p_271, N.top, ref S[1223]), (Val)((J.N(J.Get(p_271, N.vy, ref S[1224])) * J.N(dt_236)))))));
if (J.Ge(J.Get(p_271, N.top, ref S[1228]), J.Get(p_271, N.target, ref S[1229]))) { _ = J.Set(p_271, N.rising, ref S[1230], false);
_ = J.Set(p_271, N.vy, ref S[1231], 0d);
if (J.Eq(J.Get(pl_238, N.standingOn, ref S[1232]), p_271)) { _ = J.Set(J.Get(pl_238, N.vel, ref S[1234]), N.y, ref S[1235], 10.5d);
_ = J.Set(pl_238, N.grounded, ref S[1236], false);
_ = J.Set(pl_238, N.standingOn, ref S[1237], Val.Null);
_ = J.Set(pl_238, N.launched, ref S[1238], true);
_ = J.Set(pl_238, N.coyote, ref S[1239], 0.12d);
}
}
}
_ = J.Set(p_271, N.life, ref S[1241], (J.Gn(p_271, N.life, ref S[1240]) - J.N(dt_236)));
if ((J.Gn(p_271, N.life, ref S[1243]) < 1d)) { _ = J.Set(J.Get(J.Get(p_271, N.mesh, ref S[1247]), N.position, ref S[1248]), N.x, ref S[1249], (J.Xn(p_271, ref S[1246]) + ((Lib.Random() - 0.5d) * 0.08d)));
}
if ((J.Gn(p_271, N.life, ref S[1251]) <= 0d)) { _ = J.Set(p_271, N.solid, ref S[1252], false);
_ = J.Set(p_271, N.top, ref S[1254], (J.N(J.Get(p_271, N.top, ref S[1253])) - (14d * J.N(dt_236))));
if ((J.N(J.Get(p_271, N.top, ref S[1257])) < (J.N(J.Get(p_271, N.@base, ref S[1258])) - 1d))) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1259], J.X(p_271, ref S[1260]), J.Add(J.Get(p_271, N.@base, ref S[1261]), (Val)(0.3d)), J.Z(p_271, ref S[1262])), J.O(L8, 18d, 14272936d, 4d, 0.6d, 0.5d, true));
_ = J.M(J.Get(G_237, N.scene, ref S[1263]), N.remove, ref S[1264], J.Get(p_271, N.mesh, ref S[1265]));
_ = J.M(J.Get(G_237, N.platforms, ref S[1266]), N.splice, ref S[1267], J.M(J.Get(G_237, N.platforms, ref S[1268]), N.indexOf, ref S[1269], p_271), 1d);
_ = J.M(J.Get(self, N.pillars, ref S[1270]), N.splice, ref S[1271], i_270, 1d);
continue;
}
}
_ = J.Set(J.Get(J.Get(p_271, N.mesh, ref S[1275]), N.position, ref S[1276]), N.y, ref S[1277], J.Get(p_271, N.top, ref S[1274]));
} } }
{ double i_272 = (J.Len(J.Get(self, N.stones, ref S[1278])) - 1d);
for (; (i_272 >= 0d); i_272--) { { Val s_273 = J.At(J.Get(self, N.stones, ref S[1279]), i_272);
_ = J.Set(s_273, N.life, ref S[1281], (J.Gn(s_273, N.life, ref S[1280]) - J.N(dt_236)));
if (J.Eq(J.Get(pl_238, N.standingOn, ref S[1282]), s_273)) { Val f_274 = J.M(pl_238, N.facing, ref S[1283]);
_ = J.Set(s_273, N.vx, ref S[1287], (J.Gn(s_273, N.vx, ref S[1284]) + (((J.Xn(f_274, ref S[1285]) * 8.5d) - J.Gn(s_273, N.vx, ref S[1286])) * Lib.Min(1d, (J.N(dt_236) * 2.5d)))));
_ = J.Set(s_273, N.vz, ref S[1291], (J.Gn(s_273, N.vz, ref S[1288]) + (((J.Zn(f_274, ref S[1289]) * 8.5d) - J.Gn(s_273, N.vz, ref S[1290])) * Lib.Min(1d, (J.N(dt_236) * 2.5d)))));
}
_ = J.Set(s_273, N.x, ref S[1294], (J.Xn(s_273, ref S[1292]) + (J.Gn(s_273, N.vx, ref S[1293]) * J.N(dt_236))));
_ = J.Set(s_273, N.z, ref S[1297], (J.Zn(s_273, ref S[1295]) + (J.Gn(s_273, N.vz, ref S[1296]) * J.N(dt_236))));
_ = J.Set(s_273, N.top, ref S[1300], J.Add(J.Get(s_273, N.top, ref S[1298]), (Val)((J.N(J.Get(s_273, N.vy, ref S[1299])) * J.N(dt_236)))));
_ = J.Set(s_273, N.bottom, ref S[1302], (J.N(J.Get(s_273, N.top, ref S[1301])) - 1.2d));
_ = J.M(J.Get(J.Get(s_273, N.mesh, ref S[1303]), N.position, ref S[1304]), N.set, ref S[1305], J.X(s_273, ref S[1306]), J.Get(s_273, N.top, ref S[1307]), J.Z(s_273, ref S[1308]));
_ = J.Set(J.Tmp(out Val t113, J.Get(J.Get(s_273, N.mesh, ref S[1309]), N.rotation, ref S[1310])), N.y, ref S[1312], (J.Yn(t113, ref S[1311]) + (J.N(dt_236) * 0.8d)));
if ((Lib.Random() < (J.N(dt_236) * 30d))) { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1313], (J.Xn(s_273, ref S[1314]) + ((Lib.Random() - 0.5d) * 3d)), (J.N(J.Get(s_273, N.top, ref S[1315])) - 0.8d), (J.Zn(s_273, ref S[1316]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, (-2d), 0d), J.O(L26, 10481663d, 0.6d, 0.35d));
}
if ((J.Gn(s_273, N.life, ref S[1318]) < 1.2d)) { _ = J.Set(J.Tmp(out Val t114, J.Get(J.Get(s_273, N.mesh, ref S[1319]), N.position, ref S[1320])), N.x, ref S[1322], (J.Xn(t114, ref S[1321]) + ((Lib.Random() - 0.5d) * 0.1d)));
}
if ((J.Gn(s_273, N.life, ref S[1324]) <= 0d)) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1325], J.X(s_273, ref S[1326]), J.Get(s_273, N.top, ref S[1327]), J.Z(s_273, ref S[1328])), J.O(L2, 24d, 12572880d, 5d, 0.6d, 0.5d));
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = J.M(J.Get(G_237, N.scene, ref S[1329]), N.remove, ref S[1330], J.Get(s_273, N.mesh, ref S[1331]));
_ = J.M(J.Get(G_237, N.platforms, ref S[1332]), N.splice, ref S[1333], J.M(J.Get(G_237, N.platforms, ref S[1334]), N.indexOf, ref S[1335], s_273), 1d);
_ = J.M(J.Get(self, N.stones, ref S[1336]), N.splice, ref S[1337], i_272, 1d);
}
} } }
{ double i_275 = (J.Len(J.Get(self, N.whirls, ref S[1338])) - 1d);
for (; (i_275 >= 0d); i_275--) { { Val w_276 = J.At(J.Get(self, N.whirls, ref S[1339]), i_275);
_ = J.Set(w_276, N.life, ref S[1341], (J.Gn(w_276, N.life, ref S[1340]) - J.N(dt_236)));
_ = J.Set(w_276, N.t, ref S[1343], J.Add(J.Get(w_276, N.t, ref S[1342]), dt_236));
_ = J.Set(w_276, N.tick, ref S[1345], (J.N(J.Get(w_276, N.tick, ref S[1344])) - J.N(dt_236)));
_ = J.M(J.Get(w_276, N.pos, ref S[1346]), N.addScaledVector, ref S[1347], J.Get(w_276, N.drift, ref S[1348]), dt_236);
_ = J.M(J.Get(w_276, N.drift, ref S[1349]), N.multiplyScalar, ref S[1350], Lib.Max(0d, (1d - (J.N(dt_236) * 0.6d))));
double gy_277 = M_world.groundAt_143(J.Xn(J.Get(w_276, N.pos, ref S[1351]), ref S[1352]), J.Zn(J.Get(w_276, N.pos, ref S[1353]), ref S[1354]), (J.Yn(J.Get(w_276, N.pos, ref S[1355]), ref S[1356]) + 3d));
if ((gy_277 > (-100000000d))) { _ = J.Set(J.Get(w_276, N.pos, ref S[1358]), N.y, ref S[1359], gy_277);
}
double str_278 = Lib.Min(Lib.Min(1d, J.Gn(w_276, N.life, ref S[1360])), (J.N(J.Get(w_276, N.t, ref S[1361])) * 3d));
{ double k_282 = 0d;
for (; (k_282 < 7d); k_282++) { { double h_283 = (Lib.Random() * 15d);
double a_284 = (((J.N(J.Get(w_276, N.t, ref S[1362])) * 9d) + (h_283 * 0.9d)) + k_282);
double r_285 = ((0.8d + (h_283 * 0.16d)) * str_278);
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1363], (J.Xn(J.Get(w_276, N.pos, ref S[1364]), ref S[1365]) + (Lib.Cos(a_284) * r_285)), (J.Yn(J.Get(w_276, N.pos, ref S[1366]), ref S[1367]) + h_283), (J.Zn(J.Get(w_276, N.pos, ref S[1368]), ref S[1369]) + (Lib.Sin(a_284) * r_285))), J.O(L6, ((-Lib.Sin(a_284)) * 5d), (6d + (Lib.Random() * 4d)), (Lib.Cos(a_284) * 5d)), J.O(L7, ((h_283 < 5d) ? 16738842d : ((Lib.Random() < 0.5d) ? 16760928d : 11071231d)), 0.6d, (0.75d * str_278), 0.8d));
} } }
double dx_279 = (J.Xn(J.Get(pl_238, N.pos, ref S[1370]), ref S[1371]) - J.Xn(J.Get(w_276, N.pos, ref S[1372]), ref S[1373]));
double dz_280 = (J.Zn(J.Get(pl_238, N.pos, ref S[1374]), ref S[1375]) - J.Zn(J.Get(w_276, N.pos, ref S[1376]), ref S[1377]));
double d_281 = Lib.Hypot(dx_279, dz_280);
if ((((d_281 < 3.4d) && (J.Yn(J.Get(pl_238, N.pos, ref S[1382]), ref S[1383]) > (J.Yn(J.Get(w_276, N.pos, ref S[1384]), ref S[1385]) - 1d))) && (J.Yn(J.Get(pl_238, N.pos, ref S[1390]), ref S[1391]) < (J.Yn(J.Get(w_276, N.pos, ref S[1392]), ref S[1393]) + 15d)))) { _ = J.Set(pl_238, N.lift, ref S[1395], Lib.Max(J.N(J.Get(pl_238, N.lift, ref S[1394])), (14d * str_278)));
if (J.T(J.Get(pl_238, N.grounded, ref S[1396]))) { _ = J.Set(J.Get(pl_238, N.vel, ref S[1398]), N.y, ref S[1399], 9d);
_ = J.Set(pl_238, N.grounded, ref S[1400], false);
}
_ = J.Set(pl_238, N.launched, ref S[1401], true);
}
if ((J.N(J.Get(w_276, N.tick, ref S[1403])) <= 0d)) { _ = J.Set(w_276, N.tick, ref S[1404], 0.45d);
_ = J.M(self, N.fireAt, ref S[1405], J.M(v3_13, N.set, ref S[1406], J.X(J.Get(w_276, N.pos, ref S[1407]), ref S[1408]), (J.Yn(J.Get(w_276, N.pos, ref S[1409]), ref S[1410]) + 1.5d), J.Z(J.Get(w_276, N.pos, ref S[1411]), ref S[1412])), 3.2d, 1d);
{ Arr t117 = J.It(J.Get(G_237, N.gloomlings, ref S[1413])); for (int it117 = 0; it117 < t117.n; it117++) { Val g_286 = t117.a[it117];
{ if ((J.T(J.Get(g_286, N.dead, ref S[1414])) || J.T(J.Get(g_286, N.air, ref S[1415])))) { continue;
}
double gx_287 = (J.Xn(J.Get(w_276, N.pos, ref S[1416]), ref S[1417]) - J.Xn(J.Get(g_286, N.pos, ref S[1418]), ref S[1419]));
double gz_288 = (J.Zn(J.Get(w_276, N.pos, ref S[1420]), ref S[1421]) - J.Zn(J.Get(g_286, N.pos, ref S[1422]), ref S[1423]));
double gd_289 = Lib.Hypot(gx_287, gz_288);
if (((gd_289 < 9d) && (gd_289 > 0.5d))) { _ = J.Set(J.Tmp(out Val t118, J.Get(g_286, N.pos, ref S[1424])), N.x, ref S[1426], (J.Xn(t118, ref S[1425]) + ((gx_287 / gd_289) * 0.9d)));
_ = J.Set(J.Tmp(out Val t119, J.Get(g_286, N.pos, ref S[1427])), N.z, ref S[1429], (J.Zn(t119, ref S[1428]) + ((gz_288 / gd_289) * 0.9d)));
}
} } }
}
if ((J.Gn(w_276, N.life, ref S[1431]) <= 0d)) { _ = J.M(J.Get(self, N.whirls, ref S[1432]), N.splice, ref S[1433], i_275, 1d);
}
} } }
{ double i_290 = (J.Len(J.Get(self, N.meteors, ref S[1434])) - 1d);
for (; (i_290 >= 0d); i_290--) { { Val m_291 = J.At(J.Get(self, N.meteors, ref S[1435]), i_290);
_ = J.Set(m_291, N.life, ref S[1437], (J.Gn(m_291, N.life, ref S[1436]) - J.N(dt_236)));
{ Val best_294 = Val.Null;
double bd_295 = 12d;
{ Arr t120 = J.It(J.Get(G_237, N.gloomlings, ref S[1438])); for (int it120 = 0; it120 < t120.n; it120++) { Val g_296 = t120.a[it120];
{ if ((J.T(J.Get(g_296, N.dead, ref S[1439])) || J.T(J.M(J.Get(m_291, N.hit, ref S[1440]), N.has, ref S[1441], g_296)))) { continue;
}
double dx_297 = (J.Xn(J.Get(g_296, N.pos, ref S[1442]), ref S[1443]) - J.Xn(J.Get(m_291, N.pos, ref S[1444]), ref S[1445]));
double dz_298 = (J.Zn(J.Get(g_296, N.pos, ref S[1446]), ref S[1447]) - J.Zn(J.Get(m_291, N.pos, ref S[1448]), ref S[1449]));
double d_299 = Lib.Hypot(dx_297, dz_298);
if (((d_299 < bd_295) && (((dx_297 * J.Xn(J.Get(m_291, N.dir, ref S[1454]), ref S[1455])) + (dz_298 * J.Zn(J.Get(m_291, N.dir, ref S[1456]), ref S[1457]))) > 0d))) { _ = (bd_295 = d_299);
_ = (best_294 = g_296);
}
} } }
if (J.T(best_294)) { double dx_300 = (J.Xn(J.Get(best_294, N.pos, ref S[1458]), ref S[1459]) - J.Xn(J.Get(m_291, N.pos, ref S[1460]), ref S[1461]));
double dz_301 = (J.Zn(J.Get(best_294, N.pos, ref S[1462]), ref S[1463]) - J.Zn(J.Get(m_291, N.pos, ref S[1464]), ref S[1465]));
double d_302 = (J.T(out double t121, Lib.Hypot(dx_300, dz_301)) ? t121 : 1d);
_ = J.Set(J.Tmp(out Val t122, J.Get(m_291, N.dir, ref S[1466])), N.x, ref S[1470], (J.Xn(t122, ref S[1467]) + (((dx_300 / d_302) - J.Xn(J.Get(m_291, N.dir, ref S[1468]), ref S[1469])) * Lib.Min(1d, (J.N(dt_236) * 4d)))));
_ = J.Set(J.Tmp(out Val t123, J.Get(m_291, N.dir, ref S[1471])), N.z, ref S[1475], (J.Zn(t123, ref S[1472]) + (((dz_301 / d_302) - J.Zn(J.Get(m_291, N.dir, ref S[1473]), ref S[1474])) * Lib.Min(1d, (J.N(dt_236) * 4d)))));
double l_303 = (J.T(out double t124, Lib.Hypot(J.Xn(J.Get(m_291, N.dir, ref S[1476]), ref S[1477]), J.Zn(J.Get(m_291, N.dir, ref S[1478]), ref S[1479]))) ? t124 : 1d);
_ = J.Set(J.Tmp(out Val t125, J.Get(m_291, N.dir, ref S[1480])), N.x, ref S[1482], (J.Xn(t125, ref S[1481]) / l_303));
_ = J.Set(J.Tmp(out Val t126, J.Get(m_291, N.dir, ref S[1483])), N.z, ref S[1485], (J.Zn(t126, ref S[1484]) / l_303));
}
}
_ = J.Set(J.Tmp(out Val t127, J.Get(m_291, N.pos, ref S[1486])), N.x, ref S[1491], (J.Xn(t127, ref S[1487]) + ((J.Xn(J.Get(m_291, N.dir, ref S[1488]), ref S[1489]) * J.Gn(m_291, N.speed, ref S[1490])) * J.N(dt_236))));
_ = J.Set(J.Tmp(out Val t128, J.Get(m_291, N.pos, ref S[1492])), N.z, ref S[1497], (J.Zn(t128, ref S[1493]) + ((J.Zn(J.Get(m_291, N.dir, ref S[1494]), ref S[1495]) * J.Gn(m_291, N.speed, ref S[1496])) * J.N(dt_236))));
_ = J.Set(m_291, N.vy, ref S[1499], (J.N(J.Get(m_291, N.vy, ref S[1498])) - (30d * J.N(dt_236))));
_ = J.Set(J.Tmp(out Val t129, J.Get(m_291, N.pos, ref S[1500])), N.y, ref S[1503], (J.Yn(t129, ref S[1501]) + (J.N(J.Get(m_291, N.vy, ref S[1502])) * J.N(dt_236))));
double gy_292 = M_world.groundAt_143(J.Xn(J.Get(m_291, N.pos, ref S[1504]), ref S[1505]), J.Zn(J.Get(m_291, N.pos, ref S[1506]), ref S[1507]), (J.Yn(J.Get(m_291, N.pos, ref S[1508]), ref S[1509]) + 2d));
if (((gy_292 > (-100000000d)) && (J.Yn(J.Get(m_291, N.pos, ref S[1512]), ref S[1513]) < (gy_292 + 1.2d)))) { _ = J.Set(J.Get(m_291, N.pos, ref S[1515]), N.y, ref S[1516], (gy_292 + 1.2d));
if ((J.N(J.Get(m_291, N.vy, ref S[1518])) < (-6d))) { _ = J.Set(m_291, N.vy, ref S[1520], ((-J.N(J.Get(m_291, N.vy, ref S[1519]))) * 0.35d));
_ = J.M(G_237, N.shake, ref S[1521], 0.2d);
} else { _ = J.Set(m_291, N.vy, ref S[1522], 0d);
}
}
_ = J.M(J.Get(J.Get(m_291, N.mesh, ref S[1523]), N.position, ref S[1524]), N.copy, ref S[1525], J.Get(m_291, N.pos, ref S[1526]));
_ = J.M(J.Get(m_291, N.mesh, ref S[1527]), N.rotateOnWorldAxis, ref S[1528], J.M(v3_13, N.set, ref S[1529], J.Z(J.Get(m_291, N.dir, ref S[1530]), ref S[1531]), 0d, (-J.Xn(J.Get(m_291, N.dir, ref S[1532]), ref S[1533]))), ((J.Gn(m_291, N.speed, ref S[1534]) * J.N(dt_236)) / 1.25d));
{ double k_304 = 0d;
for (; (k_304 < 3d); k_304++) { { _ = M_fx.spawn_19(J.Get(m_291, N.pos, ref S[1535]), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (1d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L26, (J.T(k_304) ? 16742954d : 16765040d), 0.6d, 0.7d));
} } }
_ = J.M(self, N.fireAt, ref S[1536], J.Get(m_291, N.pos, ref S[1537]), 0.9d, 0d);
bool boom_293 = ((J.Gn(m_291, N.life, ref S[1539]) <= 0d) || (J.Yn(J.Get(m_291, N.pos, ref S[1542]), ref S[1543]) < (-30d)));
{ Arr t131 = J.It(J.Get(G_237, N.gloomlings, ref S[1544])); for (int it131 = 0; it131 < t131.n; it131++) { Val g_305 = t131.a[it131];
{ if ((((!J.T(J.Get(g_305, N.dead, ref S[1545])) && !J.T(J.M(J.Get(m_291, N.hit, ref S[1546]), N.has, ref S[1547], g_305))) && (Lib.Hypot((J.Xn(J.Get(g_305, N.pos, ref S[1556]), ref S[1557]) - J.Xn(J.Get(m_291, N.pos, ref S[1558]), ref S[1559])), (J.Zn(J.Get(g_305, N.pos, ref S[1560]), ref S[1561]) - J.Zn(J.Get(m_291, N.pos, ref S[1562]), ref S[1563]))) < 2.7d)) && (Math.Abs(((J.Yn(J.Get(g_305, N.pos, ref S[1568]), ref S[1569]) + 0.8d) - J.Yn(J.Get(m_291, N.pos, ref S[1570]), ref S[1571]))) < 4d))) { _ = J.M(J.Get(m_291, N.hit, ref S[1572]), N.add, ref S[1573], g_305);
_ = J.M(g_305, N.damage, ref S[1574], 3d, J.Get(m_291, N.pos, ref S[1575]), G_237, 14d, true);
}
} } }
if (boom_293) { _ = M_fx.burst_22(J.Get(m_291, N.pos, ref S[1576]), J.O(L2, 60d, 16747050d, 11d, 0.9d, 0.9d));
_ = M_fx.burst_22(J.Get(m_291, N.pos, ref S[1577]), J.O(L2, 30d, 16769162d, 6d, 0.6d, 0.6d));
_ = J.M(self, N.fireAt, ref S[1578], J.Get(m_291, N.pos, ref S[1579]), 5d, 3d, true);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(G_237, N.shake, ref S[1580], 0.6d);
_ = M_input.rumble_8(1d, 1d, 300d);
_ = J.M(J.Get(G_237, N.scene, ref S[1581]), N.remove, ref S[1582], J.Get(m_291, N.mesh, ref S[1583]));
_ = J.M(J.Get(self, N.meteors, ref S[1584]), N.splice, ref S[1585], i_290, 1d);
}
} } }
return default(Val);
}
public static Val comboKey_17(Val a_26, Val b_27) { Val k_28 = (J.NN(out Val t132, J.GetK(comboKeys_16, a_26)) ? t132 : (Val)J.SetK(comboKeys_16, a_26, (Val)J.O0()));
return (J.NN(out Val t133, J.GetK(k_28, b_27)) ? t133 : (Val)J.SetK(k_28, b_27, J.M(J.M(J.A(a_26, b_27), N.sort, ref S[1586]), N.join, ref S[1587], "+")));
}
public static Val rockMat_20() => (J.NN(rockM_18) ? rockM_18 : (rockM_18 = M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L18, 9273208d)), false, false)));
public static Val turfMat_21() => (J.NN(turfM_19) ? turfM_19 : (turfM_19 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L27, 16777215d, true)))));
public static Val columnGeo_23(Val r_29, Val h_30) { string key_31 = ((J.S(r_29) + "|") + J.S(h_30));
if (J.T(J.GetK(colGeos_22, key_31))) { return J.GetK(colGeos_22, key_31);
}
Val H_32 = J.Add(h_30, (Val)(2d));
double rows_33 = Math.Ceiling((J.N(H_32) / 0.16d));
Val g_34 = (Val)new Three.CylinderGeometry(1d, 1d, H_32, 40d, rows_33);
Val p_35 = J.Get(J.Get(g_34, N.attributes, ref S[1588]), N.position, ref S[1589]);
_ = J.M(g_34, N.translate, ref S[1590], 0d, ((-J.N(H_32)) / 2d), 0d);
{ double i_36 = 0d;
for (; (i_36 < J.N(J.Get(p_35, N.count, ref S[1592]))); i_36++) { { double x_37 = J.N(J.M(p_35, N.getX, ref S[1593], i_36));
double y_38 = J.N(J.M(p_35, N.getY, ref S[1594], i_36));
double z_39 = J.N(J.M(p_35, N.getZ, ref S[1595], i_36));
double q_40 = Lib.Hypot(x_37, z_39);
if ((q_40 < 0.01d)) { continue;
}
double a_41 = Lib.Atan2(z_39, x_37);
double t_42 = ((-y_38) / J.N(H_32));
double led_43 = Lib.Sin(((y_38 * 3.1d) + (Lib.Sin(((a_41 * 2d) + 1d)) * 0.7d)));
double k_44 = (J.N(r_29) * (((((0.96d + (0.14d * t_42)) + (0.045d * Lib.Sin(((a_41 * 5d) + (y_38 * 0.35d))))) + (0.03d * Lib.Sin(((a_41 * 9d) - (y_38 * 0.8d))))) + (0.05d * Lib.Max((-0.4d), led_43))) - (0.05d * Lib.Max(0d, (1d + (y_38 * 4d))))));
_ = J.M(p_35, N.setXYZ, ref S[1596], i_36, (((x_37 / q_40) * k_44) * Lib.Min(1d, q_40)), y_38, (((z_39 / q_40) * k_44) * Lib.Min(1d, q_40)));
} } }
_ = J.M(g_34, N.computeVertexNormals, ref S[1597]);
return J.SetK(colGeos_22, key_31, g_34);
}
}
}
