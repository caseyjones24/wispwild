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
public static Val rockM_17;
public static Val turfM_18;
public static Val colGeos_21;
public static Val turfGeo_23;
public static readonly Cls Spells_24 = new Cls("Spells");
static Arr kept232;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_13 = default(Val); v3b_14 = default(Val); COOLDOWN_15 = default(Val); rockM_17 = default(Val); turfM_18 = default(Val); colGeos_21 = default(Val); turfGeo_23 = default(Val); }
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
rockM_17 = default(Val);
turfM_18 = default(Val);
colGeos_21 = (Val)J.O0();
turfGeo_23 = J.C(J.F0((_1) => { Val g_43 = (Val)new Three.CylinderGeometry(1d, 1d, 1d, 48d, 3d);
Val p_44 = J.Get(J.Get(g_43, N.attributes, ref S[0]), N.position, ref S[1]);
Val c_45 = J.A();
{ double i_46 = 0d;
for (; (i_46 < J.N(J.Get(p_44, N.count, ref S[3]))); i_46++) { { double x_47 = J.N(J.M(p_44, N.getX, ref S[4], i_46));
double z_48 = J.N(J.M(p_44, N.getZ, ref S[5], i_46));
double q_49 = Lib.Hypot(x_47, z_48);
double a_50 = Lib.Atan2(z_48, x_47);
double low_51 = (0.5d - J.N(J.M(p_44, N.getY, ref S[6], i_46)));
double drip_52 = (0.1d + ((0.13d * (0.5d + (0.5d * Lib.Sin(((a_50 * 6d) + 1d))))) * (0.6d + (0.4d * Lib.Sin((a_50 * 11d))))));
double R_53 = ((q_49 < 0.01d) ? 0d : ((low_51 < 0.1d) ? 0.93d : ((low_51 < 0.5d) ? 1.02d : 1.01d)));
_ = J.M(p_44, N.setXYZ, ref S[7], i_46, (J.T(q_49) ? ((x_47 / q_49) * R_53) : 0d), ((q_49 < 0.01d) ? ((low_51 > 0.5d) ? (-0.05d) : 0.05d) : ((low_51 < 0.1d) ? 0.045d : ((-drip_52) * low_51))), (J.T(q_49) ? ((z_48 / q_49) * R_53) : 0d));
double m_54 = (1d - (low_51 * 0.45d));
_ = J.M(c_45, N.push, ref S[8], (0.24d * m_54), (0.52d * m_54), (0.1d * m_54));
} } }
_ = J.M(g_43, N.setAttribute, ref S[9], "color", (Val)new Three.Float32BufferAttribute(c_45, 3d));
_ = J.M(g_43, N.computeVertexNormals, ref S[10]);
return g_43;
}));
Spells_24.Setup(default(Val));
Spells_24.ctor = (Fn)J.F1(Spells_24_ctor).o;
Spells_24.Method(N.aim, J.F3(Spells_24_aim));
Spells_24.Method(N.faceTo, J.F1(Spells_24_faceTo));
Spells_24.Method(N.cast, J.F1(Spells_24_cast));
Spells_24.Method(N.waterAt, J.F2(Spells_24_waterAt));
Spells_24.Method(N.stone, J.F3(Spells_24_stone));
Spells_24.Method(N.raisePillar, J.FN(Spells_24_raisePillar));
Spells_24.Method(N.combo, J.F2(Spells_24_combo));
Spells_24.Method(N.endBloom, J.F0(Spells_24_endBloom));
Spells_24.Method(N.fireAt, J.F4(Spells_24_fireAt));
Spells_24.Method(N.sideHit, J.F1(Spells_24_sideHit));
Spells_24.Method(N.update, J.F1(Spells_24_update));
return default(Val);
}
public static Val Spells_24_ctor(Val self, Val G_55) { _ = J.Set(self, N.G, ref S[11], G_55);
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
public static Val Spells_24_aim(Val self, Val range_56, Val wantFire_57, Val p3_2) { Val wantWater_58 = J.Def(p3_2) ? p3_2 : (Val)(false);
Val pl_60 = default(Val);
double fx_62 = default(double);
double fz_63 = default(double);
Val best_64 = default(Val);
double bestScore_65 = default(double);
Val G_59 = J.Get(self, N.G, ref S[27]);
pl_60 = J.Get(G_59, N.player, ref S[28]);
Val f_61 = J.M(pl_60, N.facing, ref S[29]);
fx_62 = J.Xn(f_61, ref S[30]);
fz_63 = J.Zn(f_61, ref S[31]);
best_64 = Val.Null;
bestScore_65 = 0.55d;
_ = (range_56 = (J.N(range_56) * ((J.T(out double t1, J.Gn(G_59, N.reachMul, ref S[32])) ? t1 : 1d) * (J.T((J.NN(out Val t2, J.Get(G_59, N.boat, ref S[33])) ? J.Get(t2, N.on, ref S[34]) : default(Val))) ? 1.7d : 1d))));
Val consider_66 = J.F2((_4, pos_67, p4_1) => { Val bonus_68 = J.Def(p4_1) ? p4_1 : (Val)(0d);
double dx_69 = (J.Xn(pos_67, ref S[35]) - J.Xn(J.Get(pl_60, N.pos, ref S[36]), ref S[37]));
double dz_70 = (J.Zn(pos_67, ref S[38]) - J.Zn(J.Get(pl_60, N.pos, ref S[39]), ref S[40]));
double d_71 = Lib.Hypot(dx_69, dz_70);
if (((d_71 > J.N(range_56)) || (d_71 < 0.01d))) { return default(Val);
}
double dot_72 = (((dx_69 * fx_62) + (dz_70 * fz_63)) / d_71);
double dy_73 = (J.Yn(pos_67, ref S[41]) - (J.Yn(J.Get(pl_60, N.pos, ref S[42]), ref S[43]) + 1d));
double steep_74 = Lib.Max(0d, (Lib.Atan2(Math.Abs(dy_73), d_71) - 0.45d));
if ((steep_74 > 0.75d)) { return default(Val);
}
double sc_75 = (((J.N(J.Add((Val)(dot_72), bonus_68)) - ((d_71 / J.N(range_56)) * 0.25d)) + (((d_71 < 7d) && (Math.Abs(dy_73) < 3d)) ? 0.35d : 0d)) - (steep_74 * 1.4d));
if ((sc_75 > bestScore_65)) { _ = (bestScore_65 = sc_75);
_ = (best_64 = pos_67);
}
return default(Val);
});
if (!J.T(J.Get(G_59, N.peace, ref S[44]))) { { Arr t3 = J.It(J.Get(G_59, N.gloomlings, ref S[45])); for (int it3 = 0; it3 < t3.n; it3++) { Val g_76 = t3.a[it3];
{ if ((!J.T(J.Get(g_76, N.dead, ref S[46])) && !(J.T(J.Get(g_76, N.boss, ref S[47])) && !J.Eq(J.Get(g_76, N.state, ref S[48]), (Val)("exposed"))))) { _ = J.C(consider_66, J.M(J.M(v3b_14, N.set, ref S[49], J.X(J.Get(g_76, N.pos, ref S[50]), ref S[51]), (J.Yn(J.Get(g_76, N.pos, ref S[52]), ref S[53]) + 0.8d), J.Z(J.Get(g_76, N.pos, ref S[54]), ref S[55])), N.clone, ref S[56]), 0.1d);
}
} } }
}
if (J.T(wantFire_57)) { { Arr t4 = J.It(J.Get(G_59, N.fires, ref S[57])); for (int it4 = 0; it4 < t4.n; it4++) { Val b_77 = t4.a[it4];
{ if (!J.T(J.Get(b_77, N.lit, ref S[58]))) { _ = J.C(consider_66, J.Get(b_77, N.top, ref S[59]), 0.05d);
}
} } }
{ Arr t5 = J.It(J.Get(G_59, N.brambles, ref S[60])); for (int it5 = 0; it5 < t5.n; it5++) { Val b_78 = t5.a[it5];
{ if (J.Eq(J.Get(b_78, N.state, ref S[61]), (Val)(0d))) { _ = J.C(consider_66, J.M(J.M(J.Get(b_78, N.pos, ref S[62]), N.clone, ref S[63]), N.setY, ref S[64], (J.Yn(J.Get(b_78, N.pos, ref S[65]), ref S[66]) + 1.4d)));
}
} } }
}
if (J.T(wantWater_58)) { { Arr t6 = J.It(J.Get(G_59, N.wells, ref S[67])); for (int it6 = 0; it6 < t6.n; it6++) { Val sp_79 = t6.a[it6];
{ if (!J.T(J.Get(sp_79, N.lit, ref S[68]))) { _ = J.C(consider_66, J.Get(sp_79, N.top, ref S[69]), 0.4d);
}
} } }
{ Arr t7 = J.It(J.Get(G_59, N.seeds, ref S[70])); for (int it7 = 0; it7 < t7.n; it7++) { Val sd_80 = t7.a[it7];
{ if (!J.T(J.Get(sd_80, N.grown, ref S[71]))) { _ = J.C(consider_66, J.M(J.M(J.Get(sd_80, N.pos, ref S[72]), N.clone, ref S[73]), N.setY, ref S[74], (J.Yn(J.Get(sd_80, N.pos, ref S[75]), ref S[76]) + 0.6d)), 0.35d);
}
} } }
{ Arr t8 = J.It(J.Get(G_59, N.brambles, ref S[77])); for (int it8 = 0; it8 < t8.n; it8++) { Val b_81 = t8.a[it8];
{ if (J.Eq(J.Get(b_81, N.state, ref S[78]), (Val)(1d))) { _ = J.C(consider_66, J.M(J.M(J.Get(b_81, N.pos, ref S[79]), N.clone, ref S[80]), N.setY, ref S[81], (J.Yn(J.Get(b_81, N.pos, ref S[82]), ref S[83]) + 1.4d)));
}
} } }
}
_ = J.M(J.Get(G_59, N.quests, ref S[84]), N.targets, ref S[85], consider_66, wantFire_57, wantWater_58);
_ = J.M(J.Get(G_59, N.wonders, ref S[86]), N.targets, ref S[87], consider_66, wantFire_57, wantWater_58);
_ = J.M(J.Get(G_59, N.cinder, ref S[88]), N.targets, ref S[89], consider_66, wantFire_57, wantWater_58);
_ = J.M(J.Get(G_59, N.cisles, ref S[90]), N.targets, ref S[91], consider_66, wantFire_57, wantWater_58);
{ Arr t9 = J.It(J.Get(G_59, N.extras, ref S[92])); for (int it9 = 0; it9 < t9.n; it9++) { Val m_82 = t9.a[it9];
{ _ = J.M(m_82, N.targets, ref S[93], consider_66, wantFire_57, wantWater_58);
} } }
_ = J.M(J.Get(G_59, N.home, ref S[94]), N.targets, ref S[95], consider_66, wantFire_57, wantWater_58);
_ = J.Set(self, N.lastAim, ref S[97], (J.T(best_64) ? J.M(best_64, N.clone, ref S[96]) : Val.Null));
return best_64;
}
public static Val Spells_24_faceTo(Val self, Val t_83) { Val pl_84 = J.Get(J.Get(self, N.G, ref S[98]), N.player, ref S[99]);
if (J.T(t_83)) { _ = J.Set(pl_84, N.yaw, ref S[106], Lib.Atan2((J.Xn(t_83, ref S[100]) - J.Xn(J.Get(pl_84, N.pos, ref S[101]), ref S[102])), (J.Zn(t_83, ref S[103]) - J.Zn(J.Get(pl_84, N.pos, ref S[104]), ref S[105]))));
}
return default(Val);
}
public static Val Spells_24_cast(Val self, Val kind_85) { Val G_86 = default(Val);
Val pl_87 = default(Val);
if ((J.N(J.GetK(J.Get(self, N.cd, ref S[108]), kind_85)) > 0d)) { return (Val)(false);
}
G_86 = J.Get(self, N.G, ref S[109]);
pl_87 = J.Get(G_86, N.player, ref S[110]);
_ = J.SetK(J.Get(self, N.cd, ref S[118]), kind_85, ((J.N(J.GetK(COOLDOWN_15, kind_85)) * ((J.Eq(kind_85, (Val)("gale")) && J.T((J.NN(out Val t11, J.Get(G_86, N.charms, ref S[112])) ? J.M(t11, N.on, ref S[113], "brass") : default(Val)))) ? 0.5d : 1d)) * (((J.T((J.NN(out Val t12, J.Get(G_86, N.charms, ref S[114])) ? J.M(t12, N.on, ref S[115], "prismc") : default(Val))) && J.T(J.Get(self, N.kind, ref S[116]))) && !J.Eq(J.Get(self, N.kind, ref S[117]), kind_85)) ? 0.7d : 1d)));
_ = J.Set(J.GetK(J.Get(G_86, N.wisps, ref S[120]), kind_85), N.pulse, ref S[121], 1d);
_ = J.Set(self, N.kind, ref S[122], kind_85);
if (((J.T((J.NN(out Val t14, J.Get(G_86, N.balloon, ref S[123])) ? J.M(t14, N.cast, ref S[124], kind_85) : default(Val))) || J.T((J.NN(out Val t15, J.Get(G_86, N.boat, ref S[125])) ? J.M(t15, N.cast, ref S[126], kind_85) : default(Val)))) || J.T((J.NN(out Val t16, J.Get(G_86, N.lands, ref S[127])) ? J.M(t16, N.cast, ref S[128], kind_85) : default(Val))))) { if (J.NN(out Val t17, J.Get(G_86, N.bond, ref S[129]))) { _ = J.M(t17, N.gain, ref S[130], kind_85, 0.2d); }
return (Val)(true);
}
if (J.NN(out Val t18, J.Get(G_86, N.echo, ref S[131]))) { _ = J.M(t18, N.cast, ref S[132], kind_85); }
if (J.NN(out Val t19, J.Get(G_86, N.surf, ref S[133]))) { _ = J.M(t19, N.cast, ref S[134], kind_85); }
if ((((((J.Eq(kind_85, (Val)("tide")) && !J.T(J.Get(self, N.echoing, ref S[135]))) && J.T((J.NN(out Val t20, J.Get(G_86, N.charms, ref S[136])) ? J.M(t20, N.on, ref S[137], "maw") : default(Val)))) && !J.T(J.Get(pl_87, N.grounded, ref S[138]))) && !J.T(J.Get(pl_87, N.bubbleHop, ref S[139]))) && !J.T((J.NN(out Val t21, J.Get(G_86, N.ray, ref S[140])) ? J.Get(t21, N.riding, ref S[141]) : default(Val))))) { _ = J.Set(pl_87, N.bubbleHop, ref S[142], true);
_ = J.Set(J.Get(pl_87, N.vel, ref S[146]), N.y, ref S[147], Lib.Max(J.Yn(J.Get(pl_87, N.vel, ref S[144]), ref S[145]), 9.5d));
_ = J.Set(pl_87, N.gliding, ref S[148], false);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[149]), J.O(L2, 18d, 13169919d, 3d, 0.5d, 0.4d));
}
if (((!J.T(J.Get(self, N.echoing, ref S[150])) && J.T((J.NN(out Val t23, J.Get(G_86, N.charms, ref S[151])) ? J.M(t23, N.on, ref S[152], "kettle") : default(Val)))) && !J.T((J.NN(out Val t24, J.Get(G_86, N.ray, ref S[153])) ? J.Get(t24, N.riding, ref S[154]) : default(Val))))) { if (J.T(J.Get(pl_87, N.grounded, ref S[155]))) { _ = J.Set(pl_87, N.steamHop, ref S[156], false);
}
if (J.Eq(kind_85, (Val)("tide"))) { _ = J.Set(self, N.tideAt, ref S[158], J.Get(G_86, N.time, ref S[157]));
} else if (((J.Eq(kind_85, (Val)("ember")) && ((J.N(J.Get(G_86, N.time, ref S[161])) - J.N((J.NN(out Val t26, J.Get(self, N.tideAt, ref S[162])) ? t26 : (Val)((-9d))))) < 1.5d)) && !J.T(J.Get(pl_87, N.steamHop, ref S[163])))) { _ = J.Set(self, N.tideAt, ref S[164], (-9d));
_ = J.Set(pl_87, N.steamHop, ref S[166], !J.T(J.Get(pl_87, N.grounded, ref S[165])));
_ = J.Set(J.Get(pl_87, N.vel, ref S[170]), N.y, ref S[171], Lib.Max(J.Yn(J.Get(pl_87, N.vel, ref S[168]), ref S[169]), 15d));
_ = J.Set(pl_87, N.grounded, ref S[172], false);
_ = J.Set(pl_87, N.standingOn, ref S[173], Val.Null);
_ = J.Set(pl_87, N.gliding, ref S[174], false);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[175]), J.O(L3, 26d, 15790320d, 4d, 0.7d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("gust"), 1d);
}

}
bool evo_88 = !!J.T((J.NN(out Val t28, J.Get(J.Get(G_86, N.state, ref S[176]), N.evo, ref S[177])) ? J.GetK(t28, kind_85) : default(Val)));
Val bond_89(double n_90) => (J.T(out Val t29, (Val)(!J.T(J.Get(self, N.echoing, ref S[178])))) ? (J.NN(out Val t30, J.Get(G_86, N.bond, ref S[179])) ? J.M(t30, N.gain, ref S[180], kind_85, n_90) : default(Val)) : t29);
if (J.Eq(kind_85, (Val)("ember"))) { Val t_91 = J.M(self, N.aim, ref S[181], 34d, true);
_ = J.M(self, N.faceTo, ref S[182], t_91);
Val f_92 = J.M(pl_87, N.facing, ref S[183]);
Val from_93 = (Val)new Three.Vector3((J.Xn(J.Get(pl_87, N.pos, ref S[184]), ref S[185]) + (J.Xn(f_92, ref S[186]) * 0.9d)), (J.Yn(J.Get(pl_87, N.pos, ref S[187]), ref S[188]) + 1.35d), (J.Zn(J.Get(pl_87, N.pos, ref S[189]), ref S[190]) + (J.Zn(f_92, ref S[191]) * 0.9d)));
Val dir_94 = (J.T(t_91) ? J.M(J.M(J.M(t_91, N.clone, ref S[192]), N.sub, ref S[193], from_93), N.normalize, ref S[194]) : J.M((Val)new Three.Vector3(J.X(f_92, ref S[195]), 0.02d, J.Z(f_92, ref S[196])), N.normalize, ref S[197]));
Val spr_95 = M_fx.spellOrb_26((evo_88 ? 16765024d : 16752704d), (evo_88 ? 2.4d : 1.8d));
_ = J.M(J.Get(G_86, N.scene, ref S[198]), N.add, ref S[199], spr_95);
_ = J.M(J.Get(self, N.bolts, ref S[200]), N.push, ref S[201], J.O(L4, from_93, J.M(J.M(dir_94, N.clone, ref S[202]), N.multiplyScalar, ref S[203], 34d), 1.4d, spr_95));
if (evo_88) { { Arr t31 = (kept232 ??= J.It(J.A((-0.16d), 0.16d))); for (int it31 = 0; it31 < t31.n; it31++) { Val a_96 = t31.a[it31];
{ double c_97 = Lib.Cos(J.N(a_96));
double sn_98 = Lib.Sin(J.N(a_96));
Val d_99 = J.M((Val)new Three.Vector3(((J.Xn(dir_94, ref S[204]) * c_97) - (J.Zn(dir_94, ref S[205]) * sn_98)), J.Y(dir_94, ref S[206]), ((J.Xn(dir_94, ref S[207]) * sn_98) + (J.Zn(dir_94, ref S[208]) * c_97))), N.normalize, ref S[209]);
Val sp_100 = M_fx.spellOrb_26(16742954d, 1.3d);
_ = J.M(J.Get(G_86, N.scene, ref S[210]), N.add, ref S[211], sp_100);
_ = J.M(J.Get(self, N.bolts, ref S[212]), N.push, ref S[213], J.O(L5, J.M(from_93, N.clone, ref S[214]), J.M(d_99, N.multiplyScalar, ref S[215], 30d), 1.1d, sp_100, true));
} } }
}
if (J.T(t_91)) { _ = bond_89(1d);
}
_ = J.M(pl_87, N.oneShot, ref S[216], "Spellcast_Shoot", 0.3d, 2.2d);
_ = M_audio.sfx_20((Val)("ember"), 1d);
_ = M_input.rumble_8(0.2d, 0.4d, 60d);
} else if (J.Eq(kind_85, (Val)("gale"))) { if ((!J.T(J.Get(self, N.echoing, ref S[217])) && J.T((J.NN(out Val t32, J.Get(G_86, N.peal, ref S[218])) ? J.M(t32, N.fling, ref S[219]) : default(Val))))) { _ = J.M(pl_87, N.oneShot, ref S[220], "Spellcast_Shoot", 0.2d, 2d);
_ = bond_89(0.4d);
return (Val)(true);
}
double reach_101 = (evo_88 ? 15d : 11d);
Val t_102 = J.M(self, N.aim, ref S[221], reach_101, false);
_ = J.M(self, N.faceTo, ref S[222], t_102);
Val f_103 = J.M(J.M(pl_87, N.facing, ref S[223]), N.clone, ref S[224]);
_ = bond_89((J.T(t_102) ? 1d : 0.4d));
_ = J.M(pl_87, N.oneShot, ref S[225], "Spellcast_Shoot", 0.35d, 1.8d);
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_input.rumble_8(0.4d, 0.2d, 120d);
if (J.T((J.NN(out Val t33, J.Get(G_86, N.ray, ref S[226])) ? J.Get(t33, N.riding, ref S[227]) : default(Val)))) { _ = J.Set(J.Get(G_86, N.ray, ref S[229]), N.boost, ref S[230], (evo_88 ? 18d : 13d));
}
{ double i_105 = 0d;
for (; (i_105 < 46d); i_105++) { { double sp_106 = 0.5d;
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[231], (J.Xn(J.Get(pl_87, N.pos, ref S[232]), ref S[233]) + J.Xn(f_103, ref S[234])), ((J.Yn(J.Get(pl_87, N.pos, ref S[235]), ref S[236]) + 0.6d) + (Lib.Random() * 1.6d)), (J.Zn(J.Get(pl_87, N.pos, ref S[237]), ref S[238]) + J.Zn(f_103, ref S[239]))), J.O(L6, ((J.Xn(f_103, ref S[240]) + ((Lib.Random() - 0.5d) * sp_106)) * (14d + (Lib.Random() * 14d))), ((Lib.Random() - 0.3d) * 4d), ((J.Zn(f_103, ref S[241]) + ((Lib.Random() - 0.5d) * sp_106)) * (14d + (Lib.Random() * 14d)))), J.O(L7, (J.T((i_105 % 3d)) ? 9429247d : 15268863d), 0.55d, 0.45d, 2.5d));
} } }
{ Arr t35 = J.It(J.Get(G_86, N.gloomlings, ref S[242])); for (int it35 = 0; it35 < t35.n; it35++) { Val g_107 = t35.a[it35];
{ if (J.T(J.Get(g_107, N.dead, ref S[243]))) { continue;
}
double dx_108 = (J.Xn(J.Get(g_107, N.pos, ref S[244]), ref S[245]) - J.Xn(J.Get(pl_87, N.pos, ref S[246]), ref S[247]));
double dz_109 = (J.Zn(J.Get(g_107, N.pos, ref S[248]), ref S[249]) - J.Zn(J.Get(pl_87, N.pos, ref S[250]), ref S[251]));
double d_110 = Lib.Hypot(dx_108, dz_109);
if ((((d_110 < reach_101) && ((((dx_108 * J.Xn(f_103, ref S[254])) + (dz_109 * J.Zn(f_103, ref S[255]))) / (J.T(out double t37, d_110) ? t37 : 1d)) > 0.45d)) && (Math.Abs((J.Yn(J.Get(g_107, N.pos, ref S[260]), ref S[261]) - J.Yn(J.Get(pl_87, N.pos, ref S[262]), ref S[263]))) < 8d))) { if (((J.Gn(g_107, N.soak, ref S[265]) > 0d) && (J.N(J.Get(g_107, N.frozen, ref S[267])) <= 0d))) { _ = J.M(g_107, N.freeze, ref S[268], G_86);
} else if ((J.N(J.Get(g_107, N.frozen, ref S[270])) <= 0d)) { _ = J.M(J.Get(g_107, N.vel, ref S[271]), N.set, ref S[272], (J.Xn(f_103, ref S[273]) * 19d), 9d, (J.Zn(f_103, ref S[274]) * 19d));
_ = J.Set(g_107, N.air, ref S[275], true);
_ = J.Set(g_107, N.stun, ref S[277], Lib.Max(J.Gn(g_107, N.stun, ref S[276]), 1.5d));
_ = J.Set(g_107, N.hitT, ref S[278], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
}

}
} } }
{ Arr t38 = J.It(J.Get(self, N.whirls, ref S[279])); for (int it38 = 0; it38 < t38.n; it38++) { Val w_111 = t38.a[it38];
{ double dx_112 = (J.Xn(J.Get(w_111, N.pos, ref S[280]), ref S[281]) - J.Xn(J.Get(pl_87, N.pos, ref S[282]), ref S[283]));
double dz_113 = (J.Zn(J.Get(w_111, N.pos, ref S[284]), ref S[285]) - J.Zn(J.Get(pl_87, N.pos, ref S[286]), ref S[287]));
double d_114 = Lib.Hypot(dx_112, dz_113);
if (((d_114 < 12d) && ((((dx_112 * J.Xn(f_103, ref S[290])) + (dz_113 * J.Zn(f_103, ref S[291]))) / (J.T(out double t40, d_114) ? t40 : 1d)) > 0.4d))) { _ = J.M(J.Get(w_111, N.drift, ref S[292]), N.set, ref S[293], (J.Xn(f_103, ref S[294]) * 6d), 0d, (J.Zn(f_103, ref S[295]) * 6d));
}
} } }
{ Arr t41 = J.It(J.Get(self, N.meteors, ref S[296])); for (int it41 = 0; it41 < t41.n; it41++) { Val m_115 = t41.a[it41];
{ double dx_116 = (J.Xn(J.Get(m_115, N.pos, ref S[297]), ref S[298]) - J.Xn(J.Get(pl_87, N.pos, ref S[299]), ref S[300]));
double dz_117 = (J.Zn(J.Get(m_115, N.pos, ref S[301]), ref S[302]) - J.Zn(J.Get(pl_87, N.pos, ref S[303]), ref S[304]));
if ((Lib.Hypot(dx_116, dz_117) < 10d)) { _ = J.M(J.Get(m_115, N.dir, ref S[305]), N.set, ref S[306], J.X(f_103, ref S[307]), 0d, J.Z(f_103, ref S[308]));
_ = J.Set(m_115, N.speed, ref S[310], (J.Gn(m_115, N.speed, ref S[309]) + 6d));
}
} } }
Val wm_104 = J.Get(M_world.world_167, N.windmill, ref S[311]);
if ((J.T(wm_104) && (Lib.Hypot((J.Xn(J.Get(wm_104, N.position, ref S[320]), ref S[321]) - J.Xn(J.Get(pl_87, N.pos, ref S[322]), ref S[323])), (J.Zn(J.Get(wm_104, N.position, ref S[324]), ref S[325]) - J.Zn(J.Get(pl_87, N.pos, ref S[326]), ref S[327]))) < 20d))) { _ = J.M(G_86, N.spinWindmill, ref S[328]);
}
{ Arr t42 = J.It(J.Get(G_86, N.mills, ref S[329])); for (int it42 = 0; it42 < t42.n; it42++) { Val m_118 = t42.a[it42];
{ if ((Lib.Hypot((J.Xn(m_118, ref S[336]) - J.Xn(J.Get(pl_87, N.pos, ref S[337]), ref S[338])), (J.Zn(m_118, ref S[339]) - J.Zn(J.Get(pl_87, N.pos, ref S[340]), ref S[341]))) < 18d)) { _ = J.Set(m_118, N.spin, ref S[342], 16d);
_ = J.Set(J.Get(m_118, N.vent, ref S[344]), N.timer, ref S[345], 14d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
_ = J.M(G_86, N.hintOnce, ref S[346], "mill", "The windmill drives the vent beside it, but only while it spins. Hurry.", 7d);
}
} } }
_ = J.M(J.Get(G_86, N.quests, ref S[347]), N.gust, ref S[348], pl_87, f_103);
_ = J.M(J.Get(G_86, N.wonders, ref S[349]), N.gust, ref S[350], pl_87, f_103);
_ = J.M(J.Get(G_86, N.cisles, ref S[351]), N.gust, ref S[352], pl_87, f_103);
{ Arr t44 = J.It(J.Get(G_86, N.extras, ref S[353])); for (int it44 = 0; it44 < t44.n; it44++) { Val m_119 = t44.a[it44];
{ if (J.NN(out Val t45, J.Get(m_119, N.gust, ref S[354]))) { _ = J.CS(t45, m_119, pl_87, f_103); }
} } }
_ = J.M(J.Get(G_86, N.home, ref S[355]), N.gust, ref S[356], pl_87, f_103);
if (J.NN(out Val t46, J.Get(G_86, N.missions, ref S[357]))) { _ = J.M(t46, N.gust, ref S[358], pl_87, f_103); }
if ((!J.T(J.Get(pl_87, N.grounded, ref S[359])) && ((J.T(out double t48, J.N(J.Get(pl_87, N.gustJumped, ref S[361]))) ? t48 : 0d) < (evo_88 ? 2d : 1d)))) { _ = J.Set(pl_87, N.gustJumped, ref S[363], ((J.T(out double t49, J.N(J.Get(pl_87, N.gustJumped, ref S[362]))) ? t49 : 0d) + 1d));
_ = J.Set(J.Get(pl_87, N.vel, ref S[368]), N.y, ref S[369], Lib.Max(J.Yn(J.Get(pl_87, N.vel, ref S[365]), ref S[366]), (J.T(out double t51, J.Gn(G_86, N.hopV, ref S[367])) ? t51 : 10.5d)));
_ = J.Set(pl_87, N.launched, ref S[370], true);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[371]), J.O(L8, 14d, 13629183d, 5d, 0.4d, 0.4d, true));
}
} else if (J.Eq(kind_85, (Val)("terra"))) { Val t_120 = default(Val);
t_120 = J.M(self, N.aim, ref S[372], (J.Eq(J.Get(G_86, N.level, ref S[373]), (Val)("tee")) ? 13d : 8d), false);
double x_121 = J.Xn(J.Get(pl_87, N.pos, ref S[374]), ref S[375]);
double z_122 = J.Zn(J.Get(pl_87, N.pos, ref S[376]), ref S[377]);
bool under_123 = true;
if (J.T(t_120)) { _ = J.M(self, N.faceTo, ref S[378], t_120);
_ = (x_121 = J.Xn(t_120, ref S[379]));
_ = (z_122 = J.Zn(t_120, ref S[380]));
_ = (under_123 = false);
}
if ((J.T(t_120) && J.T(J.M(J.Get(G_86, N.extras, ref S[381]), N.some, ref S[382], J.F1((_8, m_125) => (J.NN(out Val t52, J.Get(m_125, N.terraAt, ref S[383])) ? J.CS(t52, m_125, t_120) : default(Val))))))) { _ = J.M(pl_87, N.oneShot, ref S[384], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_89(1d);
return (Val)(true);
}
if ((!J.T(t_120) && J.T(J.M(J.Get(G_86, N.extras, ref S[385]), N.some, ref S[386], J.F1((_9, m_126) => (J.NN(out Val t53, J.Get(m_126, N.terraHere, ref S[387])) ? J.CS(t53, m_126, J.Get(pl_87, N.pos, ref S[388])) : default(Val))))))) { _ = J.M(pl_87, N.oneShot, ref S[389], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_89(0.4d);
return (Val)(true);
}
double gy_124 = M_world.groundAt_143(x_121, z_122, (J.Yn(J.Get(pl_87, N.pos, ref S[390]), ref S[391]) + 0.5d));
if (((gy_124 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_87, N.pos, ref S[394]), ref S[395]) - gy_124) > 14d))) { _ = J.Set(J.Get(self, N.cd, ref S[397]), N.terra, ref S[398], 0.3d);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[399]), J.O(L2, 8d, 11985770d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.stone, ref S[400], x_121, gy_124, z_122);
_ = J.M(pl_87, N.oneShot, ref S[401], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_89((under_123 ? 0.4d : 1d));
if (!under_123) { { Arr t55 = J.It(J.Get(G_86, N.gloomlings, ref S[402])); for (int it55 = 0; it55 < t55.n; it55++) { Val g_127 = t55.a[it55];
{ if (((!J.T(J.Get(g_127, N.dead, ref S[403])) && (Lib.Hypot((J.Xn(J.Get(g_127, N.pos, ref S[408]), ref S[409]) - x_121), (J.Zn(J.Get(g_127, N.pos, ref S[410]), ref S[411]) - z_122)) < (evo_88 ? 3d : 2.4d))) && (Math.Abs((J.Yn(J.Get(g_127, N.pos, ref S[414]), ref S[415]) - gy_124)) < 3d))) { _ = J.M(g_127, N.damage, ref S[416], 2d, J.M(v3_13, N.set, ref S[417], x_121, 0d, z_122), G_86, 2d);
if (!J.T(J.Get(g_127, N.dead, ref S[418]))) { _ = J.M(J.Get(g_127, N.vel, ref S[419]), N.set, ref S[420], 0d, 15d, 0d);
_ = J.Set(g_127, N.air, ref S[421], true);
}
}
} } }
}
if (evo_88) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[422], x_121, (gy_124 + 0.3d), z_122), J.O(L8, 40d, 15007642d, 11d, 0.5d, 0.5d, true));
{ Arr t56 = J.It(J.Get(G_86, N.gloomlings, ref S[423])); for (int it56 = 0; it56 < t56.n; it56++) { Val g_128 = t56.a[it56];
{ if ((J.T(J.Get(g_128, N.dead, ref S[424])) || J.T(J.Get(g_128, N.boss, ref S[425])))) { continue;
}
double dx_129 = (J.Xn(J.Get(g_128, N.pos, ref S[426]), ref S[427]) - x_121);
double dz_130 = (J.Zn(J.Get(g_128, N.pos, ref S[428]), ref S[429]) - z_122);
double d_131 = Lib.Hypot(dx_129, dz_130);
if ((((d_131 >= (under_123 ? 0d : 3d)) && (d_131 < 6d)) && (Math.Abs((J.Yn(J.Get(g_128, N.pos, ref S[432]), ref S[433]) - gy_124)) < 3d))) { _ = J.M(g_128, N.damage, ref S[434], 1d, J.M(v3_13, N.set, ref S[435], x_121, 0d, z_122), G_86, 10d);
if (!J.T(J.Get(g_128, N.dead, ref S[436]))) { _ = J.Set(J.Get(g_128, N.vel, ref S[438]), N.y, ref S[439], 8d);
_ = J.Set(g_128, N.air, ref S[440], true);
_ = J.Set(g_128, N.stun, ref S[442], Lib.Max(J.Gn(g_128, N.stun, ref S[441]), 1d));
}
}
} } }
}
} else if (J.Eq(kind_85, (Val)("tide"))) { Val t_132 = J.M(self, N.aim, ref S[443], 26d, false, true);
_ = J.M(self, N.faceTo, ref S[444], t_132);
Val f_133 = J.M(pl_87, N.facing, ref S[445]);
Val from_134 = (Val)new Three.Vector3((J.Xn(J.Get(pl_87, N.pos, ref S[446]), ref S[447]) + (J.Xn(f_133, ref S[448]) * 0.8d)), (J.Yn(J.Get(pl_87, N.pos, ref S[449]), ref S[450]) + 1.5d), (J.Zn(J.Get(pl_87, N.pos, ref S[451]), ref S[452]) + (J.Zn(f_133, ref S[453]) * 0.8d)));
Val to_135 = (J.T(t_132) ? J.M(t_132, N.clone, ref S[454]) : (Val)new Three.Vector3((J.Xn(J.Get(pl_87, N.pos, ref S[455]), ref S[456]) + (J.Xn(f_133, ref S[457]) * 9d)), J.Y(J.Get(pl_87, N.pos, ref S[458]), ref S[459]), (J.Zn(J.Get(pl_87, N.pos, ref S[460]), ref S[461]) + (J.Zn(f_133, ref S[462]) * 9d))));
double dx_136 = (J.Xn(to_135, ref S[463]) - J.Xn(from_134, ref S[464]));
double dz_137 = (J.Zn(to_135, ref S[465]) - J.Zn(from_134, ref S[466]));
double T_138 = Lib.Max(0.4d, (Lib.Hypot(dx_136, dz_137) / 20d));
double gr_139 = 26d;
Val spr_140 = M_fx.spellOrb_26(6990079d, (evo_88 ? 2.2d : 1.6d));
_ = J.M(J.Get(G_86, N.scene, ref S[467]), N.add, ref S[468], spr_140);
if (J.T(t_132)) { _ = bond_89(1d);
}
_ = J.M(J.Get(self, N.splashes, ref S[469]), N.push, ref S[470], J.O(L9, from_134, (Val)new Three.Vector3((dx_136 / T_138), (((J.Yn(to_135, ref S[471]) - J.Yn(from_134, ref S[472])) + (((0.5d * gr_139) * T_138) * T_138)) / T_138), (dz_137 / T_138)), 3.5d, spr_140, (evo_88 ? 4d : 3d), (evo_88 ? 1d : 0d)));
_ = J.M(pl_87, N.oneShot, ref S[473], "Throw", 0.35d, 2d);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = M_input.rumble_8(0.2d, 0.3d, 60d);
}



return (Val)(true);
}
public static Val Spells_24_waterAt(Val self, Val pos_141, Val r_142) { Val G_143 = J.Get(self, N.G, ref S[474]);
bool hit_144 = false;
bool near_145(Val q_146, Val rr_147, double dy_148) => ((Lib.Hypot((J.Xn(q_146, ref S[479]) - J.Xn(pos_141, ref S[480])), (J.Zn(q_146, ref S[481]) - J.Zn(pos_141, ref S[482]))) < J.N(rr_147)) && (Math.Abs((J.Yn(q_146, ref S[485]) - J.Yn(pos_141, ref S[486]))) < dy_148));
{ Arr t58 = J.It(J.Get(G_143, N.wells, ref S[487])); for (int it58 = 0; it58 < t58.n; it58++) { Val sp_149 = t58.a[it58];
{ if ((!J.T(J.Get(sp_149, N.lit, ref S[488])) && near_145(J.Get(sp_149, N.pos, ref S[489]), r_142, 5d))) { _ = J.M(sp_149, N.wake, ref S[490], G_143);
_ = (hit_144 = true);
}
} } }
{ Arr t59 = J.It(J.Get(G_143, N.seeds, ref S[491])); for (int it59 = 0; it59 < t59.n; it59++) { Val sd_150 = t59.a[it59];
{ if ((!J.T(J.Get(sd_150, N.grown, ref S[492])) && near_145(J.Get(sd_150, N.pos, ref S[493]), r_142, 5d))) { _ = J.M(sd_150, N.grow, ref S[494], G_143);
_ = (hit_144 = true);
}
} } }
{ Arr t60 = J.It(J.Get(G_143, N.brambles, ref S[495])); for (int it60 = 0; it60 < t60.n; it60++) { Val b_151 = t60.a[it60];
{ if ((near_145(J.Get(b_151, N.pos, ref S[496]), J.Add(r_142, (Val)(1d)), 5d) && J.T(J.M(b_151, N.douse, ref S[497])))) { _ = (hit_144 = true);
}
} } }
{ Arr t61 = J.It(J.Get(G_143, N.gloomlings, ref S[498])); for (int it61 = 0; it61 < t61.n; it61++) { Val g_152 = t61.a[it61];
{ if ((!J.T(J.Get(g_152, N.dead, ref S[499])) && near_145(J.Get(g_152, N.pos, ref S[500]), J.Add(r_142, (Val)(0.6d)), 5d))) { _ = J.Set(g_152, N.soak, ref S[501], 5d);
_ = J.Set(g_152, N.hitT, ref S[502], 0.2d);
_ = (hit_144 = true);
if ((J.T((J.NN(out Val t62, J.Get(G_143, N.charms, ref S[503])) ? J.M(t62, N.on, ref S[504], "rime") : default(Val))) && !(J.N(J.Get(g_152, N.frozen, ref S[506])) > 0d))) { _ = J.M(g_152, N.freeze, ref S[507], G_143);
}
}
} } }
if (J.T(J.M(J.Get(G_143, N.quests, ref S[508]), N.waterAt, ref S[509], pos_141, r_142))) { _ = (hit_144 = true);
}
if (J.T(J.M(J.Get(G_143, N.wonders, ref S[510]), N.waterAt, ref S[511], pos_141, r_142))) { _ = (hit_144 = true);
}
if (J.T(J.M(J.Get(G_143, N.cinder, ref S[512]), N.waterAt, ref S[513], pos_141, r_142))) { _ = (hit_144 = true);
}
if (J.T(J.M(J.Get(G_143, N.cisles, ref S[514]), N.waterAt, ref S[515], pos_141, r_142))) { _ = (hit_144 = true);
}
{ Arr t63 = J.It(J.Get(G_143, N.extras, ref S[516])); for (int it63 = 0; it63 < t63.n; it63++) { Val m_153 = t63.a[it63];
{ if (J.T(J.M(m_153, N.waterAt, ref S[517], pos_141, r_142))) { _ = (hit_144 = true);
}
} } }
if (J.T(J.M(J.Get(G_143, N.home, ref S[518]), N.waterAt, ref S[519], pos_141, r_142))) { _ = (hit_144 = true);
}
{ Arr t64 = J.It(J.Get(self, N.whirls, ref S[520])); for (int it64 = 0; it64 < t64.n; it64++) { Val w_154 = t64.a[it64];
{ if (near_145(J.Get(w_154, N.pos, ref S[521]), J.Add(r_142, (Val)(2d)), 16d)) { _ = J.Set(w_154, N.life, ref S[523], Lib.Min(J.Gn(w_154, N.life, ref S[522]), 0.05d));
_ = M_fx.burst_22(J.M(J.M(J.Get(w_154, N.pos, ref S[524]), N.clone, ref S[525]), N.setY, ref S[526], (J.Yn(J.Get(w_154, N.pos, ref S[527]), ref S[528]) + 2d)), J.O(L3, 50d, 15267071d, 7d, 1.2d, 0.9d, 4d));
_ = (hit_144 = true);
}
} } }
return (Val)(hit_144);
}
public static Val Spells_24_stone(Val self, Val x_155, Val gy_156, Val z_157) { Val G_158 = J.Get(self, N.G, ref S[529]);
bool evo_159 = !!J.T((J.NN(out Val t65, J.Get(J.Get(G_158, N.state, ref S[530]), N.evo, ref S[531])) ? J.Get(t65, N.terra, ref S[532]) : default(Val)));
_ = J.MN(self, N.raisePillar, ref S[533], J.L(x_155, gy_156, z_157, 4.7d, (evo_159 ? 2.3d : 1.75d), ((evo_159 ? 16d : 11d) * (J.T((J.NN(out Val t66, J.Get(G_158, N.charms, ref S[534])) ? J.M(t66, N.on, ref S[535], "acorn") : default(Val))) ? 2d : 1d)), ((evo_159 ? 4d : 3d) + (J.T((J.NN(out Val t67, J.Get(G_158, N.charms, ref S[536])) ? J.M(t67, N.on, ref S[537], "mill") : default(Val))) ? 1d : 0d))));
return default(Val);
}
public static Val Spells_24_raisePillar(Val self, Val[] v13) { Val x_160 = J.Arg(v13, 0);
Val gy_161 = J.Arg(v13, 1);
Val z_162 = J.Arg(v13, 2);
Val h_163 = J.Arg(v13, 3);
Val r_164 = J.Arg(v13, 4);
Val life_165 = J.Arg(v13, 5);
Val max_166 = J.Def(J.Arg(v13, 6)) ? J.Arg(v13, 6) : (Val)(3d);
Val G_167 = J.Get(self, N.G, ref S[538]);
Val up_168 = J.M(J.Get(self, N.pillars, ref S[539]), N.filter, ref S[540], J.F1((_14, p_173) => (Val)((J.Gn(p_173, N.life, ref S[542]) > 0d))));
if ((J.Len(up_168) >= J.N(max_166))) { _ = J.Set(J.At(up_168, 0d), N.life, ref S[544], Lib.Min(J.Gn(J.At(up_168, 0d), N.life, ref S[543]), 0.01d));
}
Val geo_169 = columnGeo_22(r_164, h_163);
Val mesh_170 = (Val)new Three.Mesh(geo_169, rockMat_19());
_ = J.Set(mesh_170, N.castShadow, ref S[545], true);
_ = J.Set(mesh_170, N.receiveShadow, ref S[546], true);
_ = J.Set(J.Get(mesh_170, N.rotation, ref S[548]), N.y, ref S[549], (Lib.Random() * 6d));
_ = J.M(J.Get(mesh_170, N.position, ref S[550]), N.set, ref S[551], x_160, gy_161, z_162);
_ = J.M(J.Get(G_167, N.scene, ref S[552]), N.add, ref S[553], mesh_170);
Val cap_171 = (Val)new Three.Mesh(turfGeo_23, turfMat_20());
_ = J.M(J.Get(cap_171, N.scale, ref S[554]), N.set, ref S[555], r_164, 1d, r_164);
_ = J.M(mesh_170, N.add, ref S[556], cap_171);
Val p_172 = J.O(L10, x_160, z_162, r_164, gy_161, gy_161, J.Add(gy_161, h_163), (J.N(h_163) / 0.32d), true, (J.N(gy_161) - 1d), life_165, mesh_170, true);
_ = J.M(J.Get(G_167, N.platforms, ref S[557]), N.push, ref S[558], p_172);
_ = J.M(J.Get(self, N.pillars, ref S[559]), N.push, ref S[560], p_172);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_input.rumble_8(0.8d, 0.3d, 260d);
_ = J.M(G_167, N.shake, ref S[561], 0.3d);
_ = M_fx.burst_22(J.M(v3_13, N.set, ref S[562], x_160, J.Add(gy_161, (Val)(0.2d)), z_162), J.O(L11, 26d, 14272936d, 5d, 0.7d, 0.5d, true, 1d));
return p_172;
}
public static Val Spells_24_combo(Val self, Val a_174, Val b_175) { if ((J.N(J.Get(J.Get(self, N.cd, ref S[565]), N.combo, ref S[566])) > 0d)) { return (Val)(false);
}
Val G_176 = J.Get(self, N.G, ref S[567]);
Val pl_177 = J.Get(G_176, N.player, ref S[568]);
Val key_178 = comboKey_16(a_174, b_175);
Val f_179 = J.M(J.M(pl_177, N.facing, ref S[569]), N.clone, ref S[570]);
_ = J.Set(J.Get(self, N.cd, ref S[573]), N.combo, ref S[574], J.Get(COOLDOWN_15, N.combo, ref S[572]));
_ = J.Set(J.GetK(J.Get(G_176, N.wisps, ref S[576]), a_174), N.pulse, ref S[577], 1d);
_ = J.Set(J.GetK(J.Get(G_176, N.wisps, ref S[579]), b_175), N.pulse, ref S[580], 1d);
_ = M_audio.sfx_20((Val)("combo"), 1d);
_ = M_input.rumble_8(0.7d, 0.7d, 260d);
_ = J.M(pl_177, N.oneShot, ref S[581], "Spellcast_Long", 0.5d, 2.2d);
if (J.Eq(key_178, (Val)("ember+gale"))) { Val t_180 = J.M(self, N.aim, ref S[582], 16d, true);
_ = J.M(self, N.faceTo, ref S[583], t_180);
double x_181 = (J.T(t_180) ? J.Xn(t_180, ref S[584]) : (J.Xn(J.Get(pl_177, N.pos, ref S[585]), ref S[586]) + (J.Xn(f_179, ref S[587]) * 6d)));
double z_182 = (J.T(t_180) ? J.Zn(t_180, ref S[588]) : (J.Zn(J.Get(pl_177, N.pos, ref S[589]), ref S[590]) + (J.Zn(f_179, ref S[591]) * 6d)));
double gy_183 = M_world.groundAt_143(x_181, z_182, (J.Yn(J.Get(pl_177, N.pos, ref S[592]), ref S[593]) + 3d));
if ((gy_183 == (-double.PositiveInfinity))) { _ = (gy_183 = (J.Yn(J.Get(pl_177, N.pos, ref S[594]), ref S[595]) - 1d));
}
_ = J.M(J.Get(self, N.whirls, ref S[596]), N.push, ref S[597], J.O(L12, (Val)new Three.Vector3(x_181, gy_183, z_182), 7.5d, 0d, 0d, (Val)new Three.Vector3()));
} else if (J.Eq(key_178, (Val)("gale+terra"))) { { Arr t73 = J.It(J.Get(self, N.stones, ref S[598])); for (int it73 = 0; it73 < t73.n; it73++) { Val s_188 = t73.a[it73];
{ _ = J.Set(s_188, N.life, ref S[600], Lib.Min(J.Gn(s_188, N.life, ref S[599]), 0.01d));
} } }
Val geo_184 = (Val)new Three.CylinderGeometry(2.3d, 1.2d, 0.9d, 8d);
_ = J.M(geo_184, N.translate, ref S[601], 0d, (-0.45d), 0d);
Val mesh_185 = (Val)new Three.Mesh(geo_184, rockMat_19());
_ = J.Set(mesh_185, N.castShadow, ref S[602], true);
_ = J.M(J.Get(mesh_185, N.position, ref S[603]), N.set, ref S[604], J.X(J.Get(pl_177, N.pos, ref S[605]), ref S[606]), (J.Yn(J.Get(pl_177, N.pos, ref S[607]), ref S[608]) - 0.05d), J.Z(J.Get(pl_177, N.pos, ref S[609]), ref S[610]));
_ = J.M(J.Get(G_176, N.scene, ref S[611]), N.add, ref S[612], mesh_185);
Val glow_186 = M_fx.glowSprite_24((Val)(8382207d), 6d, 0.6d);
_ = J.Set(J.Get(glow_186, N.position, ref S[614]), N.y, ref S[615], (-1d));
_ = J.M(mesh_185, N.add, ref S[616], glow_186);
Val s_187 = J.O(L13, J.X(J.Get(pl_177, N.pos, ref S[617]), ref S[618]), J.Z(J.Get(pl_177, N.pos, ref S[619]), ref S[620]), 2.3d, (J.Yn(J.Get(pl_177, N.pos, ref S[621]), ref S[622]) - 0.05d), (J.Yn(J.Get(pl_177, N.pos, ref S[623]), ref S[624]) - 1.2d), (J.Xn(f_179, ref S[625]) * 8.5d), (J.Zn(f_179, ref S[626]) * 8.5d), 2.4d, true, 6.5d, mesh_185);
_ = J.M(J.Get(G_176, N.platforms, ref S[627]), N.push, ref S[628], s_187);
_ = J.M(J.Get(self, N.stones, ref S[629]), N.push, ref S[630], s_187);
_ = J.Set(J.Get(pl_177, N.vel, ref S[632]), N.y, ref S[633], 0d);
} else if (J.Eq(key_178, (Val)("ember+terra"))) { Val mesh_189 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.25d, 0d), M_shaders.shiny_9(J.O(L14, 3811878d, 16734746d, 1.3d, true, 0.8d)));
_ = J.Set(mesh_189, N.castShadow, ref S[634], true);
_ = J.M(J.Get(G_176, N.scene, ref S[635]), N.add, ref S[636], mesh_189);
Val glow_190 = M_fx.glowSprite_24((Val)(16742954d), 7d, 0.6d);
_ = J.M(mesh_189, N.add, ref S[637], glow_190);
_ = J.M(J.Get(self, N.meteors, ref S[638]), N.push, ref S[639], J.O(L15, (Val)new Three.Vector3((J.Xn(J.Get(pl_177, N.pos, ref S[640]), ref S[641]) + (J.Xn(f_179, ref S[642]) * 2d)), (J.Yn(J.Get(pl_177, N.pos, ref S[643]), ref S[644]) + 1.4d), (J.Zn(J.Get(pl_177, N.pos, ref S[645]), ref S[646]) + (J.Zn(f_179, ref S[647]) * 2d))), J.M(f_179, N.clone, ref S[648]), 15d, 3d, 3.4d, mesh_189, Lib.New_Set()));
} else if (J.Eq(key_178, (Val)("ember+tide"))) { Val base_191 = J.M(J.Get(pl_177, N.pos, ref S[649]), N.clone, ref S[650]);
_ = J.Set(J.Get(pl_177, N.vel, ref S[652]), N.y, ref S[653], 26d);
_ = J.Set(pl_177, N.grounded, ref S[654], false);
_ = J.Set(pl_177, N.standingOn, ref S[655], Val.Null);
_ = J.Set(pl_177, N.launched, ref S[656], true);
_ = J.Set(pl_177, N.airT, ref S[657], 0.2d);
_ = J.Set(pl_177, N.coyote, ref S[658], 0d);
_ = J.M(J.Get(self, N.geysers, ref S[659]), N.push, ref S[660], J.O(L16, base_191, 0d));
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(G_176, N.shake, ref S[661], 0.5d);
_ = J.M(self, N.waterAt, ref S[662], base_191, 4d);
{ Arr t77 = J.It(J.Get(G_176, N.gloomlings, ref S[663])); for (int it77 = 0; it77 < t77.n; it77++) { Val g_192 = t77.a[it77];
{ if ((!J.T(J.Get(g_192, N.dead, ref S[664])) && (J.N(J.M(J.Get(g_192, N.pos, ref S[667]), N.distanceTo, ref S[668], base_191)) < 6.5d))) { _ = J.M(g_192, N.damage, ref S[669], 1d, base_191, G_176, 7d);
if (!J.T(J.Get(g_192, N.dead, ref S[670]))) { _ = J.Set(J.Get(g_192, N.vel, ref S[672]), N.y, ref S[673], 14d);
_ = J.Set(g_192, N.air, ref S[674], true);
_ = J.Set(g_192, N.soak, ref S[675], 5d);
}
}
} } }
} else if (J.Eq(key_178, (Val)("gale+tide"))) { _ = J.Set(self, N.frost, ref S[678], J.O(L17, 6d, (J.Yn(J.Get(pl_177, N.pos, ref S[676]), ref S[677]) - 0.02d), 1000000000d, 1000000000d));
if (!J.T(J.Get(pl_177, N.grounded, ref S[679]))) { _ = J.Set(J.Get(pl_177, N.vel, ref S[683]), N.y, ref S[684], Lib.Max(J.Yn(J.Get(pl_177, N.vel, ref S[681]), ref S[682]), 0d));
}
_ = M_audio.sfx_20((Val)("ice"), 1d);
} else if (J.Eq(key_178, (Val)("terra+tide"))) { double bx_193 = (J.Xn(J.Get(pl_177, N.pos, ref S[685]), ref S[686]) + (J.Xn(f_179, ref S[687]) * 2.6d));
double bz_194 = (J.Zn(J.Get(pl_177, N.pos, ref S[688]), ref S[689]) + (J.Zn(f_179, ref S[690]) * 2.6d));
double gy_195 = M_world.groundAt_143(bx_193, bz_194, (J.Yn(J.Get(pl_177, N.pos, ref S[691]), ref S[692]) + 1.5d));
if (((gy_195 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_177, N.pos, ref S[695]), ref S[696]) - gy_195) > 12d))) { _ = J.Set(J.Get(self, N.cd, ref S[698]), N.combo, ref S[699], 0.4d);
_ = M_fx.burst_22(J.Get(pl_177, N.pos, ref S[700]), J.O(L2, 10d, 10217594d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.endBloom, ref S[701]);
Val grp_196 = (Val)new Three.Group();
_ = J.M(J.Get(grp_196, N.position, ref S[702]), N.set, ref S[703], bx_193, gy_195, bz_194);
double H_197 = 12.6d;
Val sg_198 = (Val)new Three.CylinderGeometry(0.3d, 0.55d, H_197, 7d);
_ = J.M(sg_198, N.translate, ref S[704], 0d, (H_197 / 2d), 0d);
Val stalk_199 = (Val)new Three.Mesh(sg_198, (Val)new Three.MeshLambertMaterial(J.O(L18, 5221962d)));
_ = J.Set(stalk_199, N.castShadow, ref S[705], true);
_ = J.M(grp_196, N.add, ref S[706], stalk_199);
Val top_200 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.9d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L19, 16752324d, 5579315d, true)));
_ = J.Set(J.Get(top_200, N.position, ref S[708]), N.y, ref S[709], (H_197 + 0.5d));
_ = J.M(grp_196, N.add, ref S[710], top_200);
Val leafGeo_201 = (Val)new Three.CylinderGeometry(1.6d, 1.1d, 0.3d, 8d);
Val leafMat_202 = (Val)new Three.MeshLambertMaterial(J.O(L20, 8313175d, true));
Val leaves_203 = J.A();
double a0_204 = Lib.Atan2((J.Zn(J.Get(pl_177, N.pos, ref S[711]), ref S[712]) - bz_194), (J.Xn(J.Get(pl_177, N.pos, ref S[713]), ref S[714]) - bx_193));
{ double i_205 = 0d;
for (; (i_205 < 5d); i_205++) { { double a_206 = (a0_204 + (i_205 * 1.75d));
double h_207 = (2.3d * (i_205 + 1d));
Val m_208 = (Val)new Three.Mesh(leafGeo_201, leafMat_202);
_ = J.Set(m_208, N.castShadow, ref S[715], true);
_ = J.Set(m_208, N.receiveShadow, ref S[716], true);
_ = J.M(J.Get(m_208, N.position, ref S[717]), N.set, ref S[718], (Lib.Cos(a_206) * 2.3d), (h_207 - 0.15d), (Lib.Sin(a_206) * 2.3d));
_ = J.M(grp_196, N.add, ref S[719], m_208);
Val pf_209 = J.O(L21, (bx_193 + (Lib.Cos(a_206) * 2.3d)), (bz_194 + (Lib.Sin(a_206) * 2.3d)), 1.6d, gy_195, (gy_195 - 0.4d), true, h_207);
_ = J.M(J.Get(G_176, N.platforms, ref S[720]), N.push, ref S[721], pf_209);
_ = J.M(leaves_203, N.push, ref S[722], pf_209);
} } }
_ = J.Set(J.Get(grp_196, N.scale, ref S[724]), N.y, ref S[725], 0.01d);
_ = J.M(J.Get(G_176, N.scene, ref S[726]), N.add, ref S[727], grp_196);
_ = J.Set(self, N.bloom, ref S[728], J.O(L22, grp_196, leaves_203, gy_195, 0d, 24d));
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
_ = J.M(self, N.waterAt, ref S[729], (Val)new Three.Vector3(bx_193, gy_195, bz_194), 3d);
}





return (Val)(true);
}
public static Val Spells_24_endBloom(Val self) { Val b_210 = J.Get(self, N.bloom, ref S[730]);
if (!J.T(b_210)) { return default(Val);
}
Val G_211 = J.Get(self, N.G, ref S[731]);
{ Arr t83 = J.It(J.Get(b_210, N.leaves, ref S[732])); for (int it83 = 0; it83 < t83.n; it83++) { Val l_212 = t83.a[it83];
{ double i_213 = J.N(J.M(J.Get(G_211, N.platforms, ref S[733]), N.indexOf, ref S[734], l_212));
if ((i_213 >= 0d)) { _ = J.M(J.Get(G_211, N.platforms, ref S[735]), N.splice, ref S[736], i_213, 1d);
}
} } }
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(b_210, N.grp, ref S[737]), N.position, ref S[738]), N.clone, ref S[739]), N.setY, ref S[740], J.Add(J.Get(b_210, N.gy, ref S[741]), (Val)(6d))), J.O(L2, 40d, 10217594d, 6d, 0.8d, 0.5d));
_ = J.M(J.Get(G_211, N.scene, ref S[742]), N.remove, ref S[743], J.Get(b_210, N.grp, ref S[744]));
_ = J.Set(self, N.bloom, ref S[745], Val.Null);
return default(Val);
}
public static Val Spells_24_fireAt(Val self, Val pos_214, Val r_215, Val dmg_216, Val p17_3) { Val heavy_217 = J.Def(p17_3) ? p17_3 : (Val)(false);
Val G_218 = J.Get(self, N.G, ref S[746]);
bool hit_219 = false;
{ Arr t84 = J.It(J.Get(G_218, N.fires, ref S[747])); for (int it84 = 0; it84 < t84.n; it84++) { Val b_220 = t84.a[it84];
{ if (((!J.T(J.Get(b_220, N.lit, ref S[748])) || J.T(J.Get(b_220, N.minor, ref S[749]))) && (J.N(J.M(J.Get(b_220, N.top, ref S[752]), N.distanceTo, ref S[753], pos_214)) < J.N(J.Add(r_215, (Val)(1.2d)))))) { _ = J.M(b_220, N.light, ref S[754], G_218);
_ = (hit_219 = true);
}
} } }
{ Arr t85 = J.It(J.Get(G_218, N.brambles, ref S[755])); for (int it85 = 0; it85 < t85.n; it85++) { Val b_221 = t85.a[it85];
{ if (((J.Eq(J.Get(b_221, N.state, ref S[756]), (Val)(0d)) && (Lib.Hypot((J.Xn(J.Get(b_221, N.pos, ref S[763]), ref S[764]) - J.Xn(pos_214, ref S[765])), (J.Zn(J.Get(b_221, N.pos, ref S[766]), ref S[767]) - J.Zn(pos_214, ref S[768]))) < J.N(J.Add(r_215, (Val)(1.3d))))) && (Math.Abs(((J.Yn(J.Get(b_221, N.pos, ref S[772]), ref S[773]) + 1.5d) - J.Yn(pos_214, ref S[774]))) < J.N(J.Add(r_215, (Val)(2.5d)))))) { _ = J.M(b_221, N.ignite, ref S[775]);
_ = (hit_219 = true);
}
} } }
if (J.T(J.M(J.Get(G_218, N.quests, ref S[776]), N.fireAt, ref S[777], pos_214, r_215, dmg_216))) { _ = (hit_219 = true);
}
if (J.T(J.M(J.Get(G_218, N.wonders, ref S[778]), N.fireAt, ref S[779], pos_214, r_215))) { _ = (hit_219 = true);
}
if (J.T(J.M(J.Get(G_218, N.cinder, ref S[780]), N.fireAt, ref S[781], pos_214, r_215))) { _ = (hit_219 = true);
}
if (J.T(J.M(J.Get(G_218, N.cisles, ref S[782]), N.fireAt, ref S[783], pos_214, r_215))) { _ = (hit_219 = true);
}
{ Arr t86 = J.It(J.Get(G_218, N.extras, ref S[784])); for (int it86 = 0; it86 < t86.n; it86++) { Val m_222 = t86.a[it86];
{ if (J.T(J.M(m_222, N.fireAt, ref S[785], pos_214, r_215))) { _ = (hit_219 = true);
}
} } }
if (J.T(J.M(J.Get(G_218, N.home, ref S[786]), N.fireAt, ref S[787], pos_214, r_215))) { _ = (hit_219 = true);
}
_ = J.Set(self, N.hitKind, ref S[788], "fire");
if (J.T(dmg_216)) { { Arr t87 = J.It(J.Get(G_218, N.gloomlings, ref S[789])); for (int it87 = 0; it87 < t87.n; it87++) { Val g_223 = t87.a[it87];
{ if (((!J.T(J.Get(g_223, N.dead, ref S[790])) && (Lib.Hypot((J.Xn(J.Get(g_223, N.pos, ref S[797]), ref S[798]) - J.Xn(pos_214, ref S[799])), (J.Zn(J.Get(g_223, N.pos, ref S[800]), ref S[801]) - J.Zn(pos_214, ref S[802]))) < J.N(J.Add(r_215, (Val)(0.9d))))) && (Math.Abs(((J.Yn(J.Get(g_223, N.pos, ref S[806]), ref S[807]) + 0.8d) - J.Yn(pos_214, ref S[808]))) < J.N(J.Add(r_215, (Val)(1.4d)))))) { _ = J.M(g_223, N.damage, ref S[809], dmg_216, pos_214, G_218, 9d, heavy_217);
_ = (hit_219 = true);
}
} } }
}
_ = J.Set(self, N.hitKind, ref S[810], Val.Null);
return (Val)(hit_219);
}
public static Val Spells_24_sideHit(Val self, Val b_224) { Val G_225 = J.Get(self, N.G, ref S[811]);
Val best_226 = Val.Null;
double bd_227 = 14d;
{ Arr t88 = J.It(J.Get(G_225, N.gloomlings, ref S[812])); for (int it88 = 0; it88 < t88.n; it88++) { Val g_228 = t88.a[it88];
{ if ((J.T(J.Get(g_228, N.dead, ref S[813])) || (J.T(J.Get(g_228, N.boss, ref S[814])) && !J.Eq(J.Get(g_228, N.state, ref S[815]), (Val)("exposed"))))) { continue;
}
double dx_229 = (J.Xn(J.Get(g_228, N.pos, ref S[816]), ref S[817]) - J.Xn(J.Get(b_224, N.pos, ref S[818]), ref S[819]));
double dz_230 = (J.Zn(J.Get(g_228, N.pos, ref S[820]), ref S[821]) - J.Zn(J.Get(b_224, N.pos, ref S[822]), ref S[823]));
double d_231 = Lib.Hypot(dx_229, dz_230);
if (((d_231 < bd_227) && (((dx_229 * J.Xn(J.Get(b_224, N.vel, ref S[828]), ref S[829])) + (dz_230 * J.Zn(J.Get(b_224, N.vel, ref S[830]), ref S[831]))) > 0d))) { _ = (bd_227 = d_231);
_ = (best_226 = g_228);
}
} } }
if (J.T(best_226)) { double sp_232 = J.N(J.M(J.Get(b_224, N.vel, ref S[832]), N.length, ref S[833]));
_ = J.M(J.M(J.M(v3_13, N.set, ref S[834], (J.Xn(J.Get(best_226, N.pos, ref S[835]), ref S[836]) - J.Xn(J.Get(b_224, N.pos, ref S[837]), ref S[838])), ((J.Yn(J.Get(best_226, N.pos, ref S[839]), ref S[840]) + 0.8d) - J.Yn(J.Get(b_224, N.pos, ref S[841]), ref S[842])), (J.Zn(J.Get(best_226, N.pos, ref S[843]), ref S[844]) - J.Zn(J.Get(b_224, N.pos, ref S[845]), ref S[846]))), N.normalize, ref S[847]), N.multiplyScalar, ref S[848], sp_232);
_ = J.M(J.M(J.Get(b_224, N.vel, ref S[849]), N.lerp, ref S[850], v3_13, 0.18d), N.setLength, ref S[851], sp_232);
}
{ Arr t89 = J.It(J.Get(G_225, N.gloomlings, ref S[852])); for (int it89 = 0; it89 < t89.n; it89++) { Val g_233 = t89.a[it89];
{ if (((!J.T(J.Get(g_233, N.dead, ref S[853])) && (Lib.Hypot((J.Xn(J.Get(g_233, N.pos, ref S[862]), ref S[863]) - J.Xn(J.Get(b_224, N.pos, ref S[864]), ref S[865])), (J.Zn(J.Get(g_233, N.pos, ref S[866]), ref S[867]) - J.Zn(J.Get(b_224, N.pos, ref S[868]), ref S[869]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_233, N.pos, ref S[874]), ref S[875]) + 0.8d) - J.Yn(J.Get(b_224, N.pos, ref S[876]), ref S[877]))) < 1.6d))) { _ = J.Set(self, N.hitKind, ref S[878], "fire");
_ = J.M(g_233, N.damage, ref S[879], 1d, J.Get(b_224, N.pos, ref S[880]), G_225, 7d);
_ = J.Set(self, N.hitKind, ref S[881], Val.Null);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Spells_24_update(Val self, Val dt_234) { Val G_235 = J.Get(self, N.G, ref S[882]);
Val pl_236 = J.Get(G_235, N.player, ref S[883]);
{ Arr t90 = J.Walk(J.Get(self, N.cd, ref S[884])); for (int it90 = 0; it90 < t90.n; it90++) { string k_237 = J.S(t90.a[it90]);
{ _ = J.SetK(J.Get(self, N.cd, ref S[890]), k_237, Lib.Max(0d, (J.N(J.GetK(J.Get(self, N.cd, ref S[886]), k_237)) - (((J.N(dt_234) * (J.NN(out Val t92, J.Get(G_235, N.cdRate, ref S[887])) ? J.N(t92) : 1d)) * ((k_237 == "combo") ? (J.NN(out Val t93, J.Get(G_235, N.comboRate, ref S[888])) ? J.N(t93) : 1d) : 1d)) * (((k_237 == "tide") && J.T(J.Get(G_235, N.gourd, ref S[889]))) ? 2d : 1d)))));
} } }
{ double i_238 = (J.Len(J.Get(self, N.splashes, ref S[891])) - 1d);
for (; (i_238 >= 0d); i_238--) { { Val b_239 = default(Val);
b_239 = J.At(J.Get(self, N.splashes, ref S[892]), i_238);
_ = J.Set(b_239, N.life, ref S[894], (J.Gn(b_239, N.life, ref S[893]) - J.N(dt_234)));
_ = J.Set(J.Tmp(out Val t94, J.Get(b_239, N.vel, ref S[895])), N.y, ref S[897], (J.Yn(t94, ref S[896]) - (26d * J.N(dt_234))));
_ = J.M(J.Get(b_239, N.pos, ref S[898]), N.addScaledVector, ref S[899], J.Get(b_239, N.vel, ref S[900]), dt_234);
_ = J.M(J.Get(J.Get(b_239, N.spr, ref S[901]), N.position, ref S[902]), N.copy, ref S[903], J.Get(b_239, N.pos, ref S[904]));
_ = M_fx.spawn_19(J.Get(b_239, N.pos, ref S[905]), J.O(L6, ((Lib.Random() - 0.5d) * 1.5d), Lib.Random(), ((Lib.Random() - 0.5d) * 1.5d)), J.O(L23, 9422079d, 0.4d, 0.4d, 6d));
bool floor_240 = (J.Yn(J.Get(b_239, N.pos, ref S[914]), ref S[915]) < (M_world.groundAt_143(J.Xn(J.Get(b_239, N.pos, ref S[916]), ref S[917]), J.Zn(J.Get(b_239, N.pos, ref S[918]), ref S[919]), (J.Yn(J.Get(b_239, N.pos, ref S[920]), ref S[921]) + 2.5d)) + 0.15d));
bool hit_241 = ((floor_240 || (J.Gn(b_239, N.life, ref S[923]) <= 0d)) || (J.Yn(J.Get(b_239, N.pos, ref S[926]), ref S[927]) < (-40d)));
if (!hit_241) { { Arr t95 = J.It(J.Get(G_235, N.wells, ref S[928])); for (int it95 = 0; it95 < t95.n; it95++) { Val sp_242 = t95.a[it95];
{ if ((J.N(J.M(J.Get(sp_242, N.top, ref S[932]), N.distanceTo, ref S[933], J.Get(b_239, N.pos, ref S[934]))) < 1.7d)) { _ = (hit_241 = true);
}
} } }
{ Arr t96 = J.It(J.Get(J.Get(G_235, N.quests, ref S[935]), N.charges, ref S[936])); for (int it96 = 0; it96 < t96.n; it96++) { Val c_243 = t96.a[it96];
{ if ((!J.Eq(J.Get(c_243, N.kind, ref S[937]), (Val)("wind")) && (J.N(J.M(J.Get(c_243, N.top, ref S[941]), N.distanceTo, ref S[942], J.Get(b_239, N.pos, ref S[943]))) < 1.7d))) { _ = (hit_241 = true);
}
} } }
if (((((J.T(J.M(J.Get(G_235, N.quests, ref S[944]), N.solidHit, ref S[945], J.Get(b_239, N.pos, ref S[946]))) || J.T(J.M(J.Get(G_235, N.wonders, ref S[947]), N.solidHit, ref S[948], J.Get(b_239, N.pos, ref S[949])))) || J.T(J.M(J.Get(G_235, N.cinder, ref S[950]), N.solidHit, ref S[951], J.Get(b_239, N.pos, ref S[952])))) || J.T(J.M(J.Get(G_235, N.cisles, ref S[953]), N.solidHit, ref S[954], J.Get(b_239, N.pos, ref S[955])))) || J.T(J.M(J.Get(G_235, N.extras, ref S[956]), N.some, ref S[957], J.F1((_20, m_244) => J.M(m_244, N.solidHit, ref S[958], J.Get(b_239, N.pos, ref S[959]))))))) { _ = (hit_241 = true);
}
{ Arr t97 = J.It(J.Get(J.Get(G_235, N.quests, ref S[960]), N.nests, ref S[961])); for (int it97 = 0; it97 < t97.n; it97++) { Val n_245 = t97.a[it97];
{ if ((!J.T(J.Get(n_245, N.dead, ref S[962])) && (J.N(J.M(J.Get(n_245, N.top, ref S[966]), N.distanceTo, ref S[967], J.Get(b_239, N.pos, ref S[968]))) < 2.2d))) { _ = (hit_241 = true);
}
} } }
{ Arr t98 = J.It(J.Get(G_235, N.seeds, ref S[969])); for (int it98 = 0; it98 < t98.n; it98++) { Val sd_246 = t98.a[it98];
{ if ((!J.T(J.Get(sd_246, N.grown, ref S[970])) && (J.N(J.M(J.Get(sd_246, N.pos, ref S[974]), N.distanceTo, ref S[975], J.Get(b_239, N.pos, ref S[976]))) < 1.6d))) { _ = (hit_241 = true);
}
} } }
{ Arr t99 = J.It(J.Get(G_235, N.gloomlings, ref S[977])); for (int it99 = 0; it99 < t99.n; it99++) { Val g_247 = t99.a[it99];
{ if (((!J.T(J.Get(g_247, N.dead, ref S[978])) && (Lib.Hypot((J.Xn(J.Get(g_247, N.pos, ref S[987]), ref S[988]) - J.Xn(J.Get(b_239, N.pos, ref S[989]), ref S[990])), (J.Zn(J.Get(g_247, N.pos, ref S[991]), ref S[992]) - J.Zn(J.Get(b_239, N.pos, ref S[993]), ref S[994]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_247, N.pos, ref S[999]), ref S[1000]) + 0.8d) - J.Yn(J.Get(b_239, N.pos, ref S[1001]), ref S[1002]))) < 1.4d))) { _ = (hit_241 = true);
}
} } }
}
if ((((hit_241 && floor_240) && (J.N(J.Get(b_239, N.bounce, ref S[1004])) > 0d)) && (J.Gn(b_239, N.life, ref S[1006]) > 0d))) { _ = (J.N(J.Set(b_239, N.bounce, ref S[1008], J.N(J.Get(b_239, N.bounce, ref S[1007])) - 1d)) + 1d);
_ = J.M(self, N.waterAt, ref S[1009], J.Get(b_239, N.pos, ref S[1010]), J.Get(b_239, N.r, ref S[1011]));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.Get(b_239, N.pos, ref S[1012]), J.O(L24, 20d, 9422079d, 5d, 0.5d, 0.4d, 3d, 16d));
_ = J.Set(J.Get(b_239, N.pos, ref S[1020]), N.y, ref S[1021], (M_world.groundAt_143(J.Xn(J.Get(b_239, N.pos, ref S[1014]), ref S[1015]), J.Zn(J.Get(b_239, N.pos, ref S[1016]), ref S[1017]), (J.Yn(J.Get(b_239, N.pos, ref S[1018]), ref S[1019]) + 2.5d)) + 0.2d));
_ = J.Set(J.Get(b_239, N.vel, ref S[1023]), N.y, ref S[1024], 9d);
_ = J.Set(J.Tmp(out Val t102, J.Get(b_239, N.vel, ref S[1025])), N.x, ref S[1027], (J.Xn(t102, ref S[1026]) * 0.6d));
_ = J.Set(J.Tmp(out Val t103, J.Get(b_239, N.vel, ref S[1028])), N.z, ref S[1030], (J.Zn(t103, ref S[1029]) * 0.6d));
continue;
}
if (hit_241) { _ = J.M(self, N.waterAt, ref S[1031], J.Get(b_239, N.pos, ref S[1032]), (J.T(out double t104, J.Gn(b_239, N.r, ref S[1033])) ? t104 : 3d));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.Get(b_239, N.pos, ref S[1034]), J.O(L24, 26d, 9422079d, 6d, 0.6d, 0.45d, 3d, 16d));
_ = J.M(J.Get(G_235, N.scene, ref S[1035]), N.remove, ref S[1036], J.Get(b_239, N.spr, ref S[1037]));
_ = J.M(J.Get(self, N.splashes, ref S[1038]), N.splice, ref S[1039], i_238, 1d);
}
} } }
{ double i_248 = (J.Len(J.Get(self, N.geysers, ref S[1040])) - 1d);
for (; (i_248 >= 0d); i_248--) { { Val g_249 = J.At(J.Get(self, N.geysers, ref S[1041]), i_248);
_ = J.Set(g_249, N.t, ref S[1043], J.Add(J.Get(g_249, N.t, ref S[1042]), dt_234));
{ double k_250 = 0d;
for (; (k_250 < 8d); k_250++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1044], (J.Xn(J.Get(g_249, N.pos, ref S[1045]), ref S[1046]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(g_249, N.pos, ref S[1047]), ref S[1048]) + (Lib.Random() * 2d)), (J.Zn(J.Get(g_249, N.pos, ref S[1049]), ref S[1050]) + ((Lib.Random() - 0.5d) * 1.6d))), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (14d + (Lib.Random() * 12d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L7, ((Lib.Random() < 0.7d) ? 15398655d : 10473727d), 0.9d, 0.9d, 1.2d));
} } }
if ((J.N(J.Get(g_249, N.t, ref S[1052])) > 0.9d)) { _ = J.M(J.Get(self, N.geysers, ref S[1053]), N.splice, ref S[1054], i_248, 1d);
}
} } }
if (J.T(J.Get(self, N.frost, ref S[1055]))) { Val fr_251 = J.Get(self, N.frost, ref S[1056]);
_ = J.Set(fr_251, N.t, ref S[1058], (J.N(J.Get(fr_251, N.t, ref S[1057])) - J.N(dt_234)));
if ((J.T(J.Get(pl_236, N.grounded, ref S[1059])) && !(J.T(J.Get(pl_236, N.standingOn, ref S[1060])) && J.T(J.Get(J.Get(pl_236, N.standingOn, ref S[1061]), N.ice, ref S[1062]))))) { _ = J.Set(fr_251, N.y, ref S[1065], (J.Yn(J.Get(pl_236, N.pos, ref S[1063]), ref S[1064]) - 0.02d));
}
if (((Lib.Hypot((J.Xn(J.Get(pl_236, N.pos, ref S[1072]), ref S[1073]) - J.Gn(fr_251, N.lx, ref S[1074])), (J.Zn(J.Get(pl_236, N.pos, ref S[1075]), ref S[1076]) - J.Gn(fr_251, N.lz, ref S[1077]))) > 1.15d) && (J.Yn(J.Get(pl_236, N.pos, ref S[1081]), ref S[1082]) > (J.Yn(fr_251, ref S[1083]) - 1.2d)))) { Val f_252 = J.M(pl_236, N.facing, ref S[1084]);
double x_253 = (J.Xn(J.Get(pl_236, N.pos, ref S[1085]), ref S[1086]) + (J.Xn(f_252, ref S[1087]) * 0.7d));
double z_254 = (J.Zn(J.Get(pl_236, N.pos, ref S[1088]), ref S[1089]) + (J.Zn(f_252, ref S[1090]) * 0.7d));
_ = J.Set(fr_251, N.lx, ref S[1093], J.X(J.Get(pl_236, N.pos, ref S[1091]), ref S[1092]));
_ = J.Set(fr_251, N.lz, ref S[1096], J.Z(J.Get(pl_236, N.pos, ref S[1094]), ref S[1095]));
Val mesh_255 = (Val)new Three.Mesh(J.Get(self, N.iceGeo, ref S[1097]), J.Get(self, N.iceMat, ref S[1098]));
_ = J.M(J.Get(mesh_255, N.position, ref S[1099]), N.set, ref S[1100], x_253, J.Y(fr_251, ref S[1101]), z_254);
_ = J.Set(J.Get(mesh_255, N.rotation, ref S[1103]), N.y, ref S[1104], (Lib.Random() * 6d));
_ = J.Set(mesh_255, N.receiveShadow, ref S[1105], true);
_ = J.M(J.Get(G_235, N.scene, ref S[1106]), N.add, ref S[1107], mesh_255);
Val pf_256 = J.O(L25, x_253, z_254, 1.95d, J.Y(fr_251, ref S[1108]), (J.Yn(fr_251, ref S[1109]) - 0.5d), true, true, 7d, mesh_255);
_ = J.M(J.Get(G_235, N.platforms, ref S[1110]), N.push, ref S[1111], pf_256);
_ = J.M(J.Get(self, N.ices, ref S[1112]), N.push, ref S[1113], pf_256);
{ double k_257 = 0d;
for (; (k_257 < 4d); k_257++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1114], (x_253 + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(fr_251, ref S[1115]) + 0.2d), (z_254 + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, 1.5d, 0d), J.O(L26, 14677759d, 0.6d, 0.25d));
} } }
}
if ((J.N(J.Get(fr_251, N.t, ref S[1117])) <= 0d)) { _ = J.Set(self, N.frost, ref S[1118], Val.Null);
}
}
{ double i_258 = (J.Len(J.Get(self, N.ices, ref S[1119])) - 1d);
for (; (i_258 >= 0d); i_258--) { { Val c_259 = J.At(J.Get(self, N.ices, ref S[1120]), i_258);
_ = J.Set(c_259, N.life, ref S[1122], (J.Gn(c_259, N.life, ref S[1121]) - J.N(dt_234)));
if ((J.Gn(c_259, N.life, ref S[1124]) < 0.6d)) { _ = J.M(J.Get(J.Get(c_259, N.mesh, ref S[1125]), N.scale, ref S[1126]), N.setScalar, ref S[1127], Lib.Max(0.01d, (J.Gn(c_259, N.life, ref S[1128]) / 0.6d)));
}
if ((J.Gn(c_259, N.life, ref S[1130]) <= 0d)) { _ = J.Set(c_259, N.solid, ref S[1131], false);
_ = J.M(J.Get(G_235, N.scene, ref S[1132]), N.remove, ref S[1133], J.Get(c_259, N.mesh, ref S[1134]));
_ = J.M(J.Get(G_235, N.platforms, ref S[1135]), N.splice, ref S[1136], J.M(J.Get(G_235, N.platforms, ref S[1137]), N.indexOf, ref S[1138], c_259), 1d);
_ = J.M(J.Get(self, N.ices, ref S[1139]), N.splice, ref S[1140], i_258, 1d);
}
} } }
if (J.T(J.Get(self, N.bloom, ref S[1141]))) { Val b_260 = J.Get(self, N.bloom, ref S[1142]);
_ = J.Set(b_260, N.t, ref S[1144], J.Add(J.Get(b_260, N.t, ref S[1143]), dt_234));
_ = J.Set(b_260, N.life, ref S[1146], (J.Gn(b_260, N.life, ref S[1145]) - J.N(dt_234)));
double e_261 = (1d - Lib.Pow((1d - Lib.Min(1d, (J.N(J.Get(b_260, N.t, ref S[1147])) / 0.7d))), 3d));
_ = J.Set(J.Get(J.Get(b_260, N.grp, ref S[1150]), N.scale, ref S[1151]), N.y, ref S[1152], Lib.Max(0.01d, e_261));
{ Arr t107 = J.It(J.Get(b_260, N.leaves, ref S[1153])); for (int it107 = 0; it107 < t107.n; it107++) { Val l_262 = t107.a[it107];
{ _ = J.Set(l_262, N.top, ref S[1156], J.Add(J.Get(b_260, N.gy, ref S[1154]), (Val)((J.N(J.Get(l_262, N.h, ref S[1155])) * e_261))));
_ = J.Set(l_262, N.bottom, ref S[1158], (J.N(J.Get(l_262, N.top, ref S[1157])) - 0.4d));
} } }
if ((J.Gn(b_260, N.life, ref S[1160]) < 1.5d)) { _ = J.Set(J.Get(J.Get(b_260, N.grp, ref S[1164]), N.rotation, ref S[1165]), N.z, ref S[1166], (Lib.Sin((J.Gn(b_260, N.life, ref S[1163]) * 30d)) * 0.01d));
}
if ((J.Gn(b_260, N.life, ref S[1168]) <= 0d)) { _ = J.M(self, N.endBloom, ref S[1169]);
}
}
{ double i_263 = (J.Len(J.Get(self, N.bolts, ref S[1170])) - 1d);
for (; (i_263 >= 0d); i_263--) { { Val b_264 = J.At(J.Get(self, N.bolts, ref S[1171]), i_263);
_ = J.Set(b_264, N.life, ref S[1173], (J.Gn(b_264, N.life, ref S[1172]) - J.N(dt_234)));
_ = J.M(J.Get(b_264, N.pos, ref S[1174]), N.addScaledVector, ref S[1175], J.Get(b_264, N.vel, ref S[1176]), dt_234);
_ = J.M(J.Get(J.Get(b_264, N.spr, ref S[1177]), N.position, ref S[1178]), N.copy, ref S[1179], J.Get(b_264, N.pos, ref S[1180]));
_ = J.M(J.Get(J.Get(b_264, N.spr, ref S[1181]), N.scale, ref S[1182]), N.setScalar, ref S[1183], (1.6d + (Lib.Random() * 0.5d)));
{ double k_267 = 0d;
for (; (k_267 < 2d); k_267++) { { _ = M_fx.spawn_19(J.Get(b_264, N.pos, ref S[1184]), J.O(L6, ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d)), J.O(L26, (J.T(k_267) ? 16765040d : 16742954d), 0.35d, 0.4d));
} } }
Val hit_265 = (J.T(J.Get(b_264, N.side, ref S[1185])) ? J.M(self, N.sideHit, ref S[1186], b_264) : J.M(self, N.fireAt, ref S[1187], J.Get(b_264, N.pos, ref S[1188]), 0.5d, 1d));
bool ground_266 = (J.Yn(J.Get(b_264, N.pos, ref S[1197]), ref S[1198]) < (M_world.groundAt_143(J.Xn(J.Get(b_264, N.pos, ref S[1199]), ref S[1200]), J.Zn(J.Get(b_264, N.pos, ref S[1201]), ref S[1202]), (J.Yn(J.Get(b_264, N.pos, ref S[1203]), ref S[1204]) + 3d)) + 0.1d));
if (((J.T(hit_265) || ground_266) || (J.Gn(b_264, N.life, ref S[1206]) <= 0d))) { _ = M_fx.burst_22(J.Get(b_264, N.pos, ref S[1207]), J.O(L2, 16d, 16752704d, 5d, 0.45d, 0.45d));
if (((!J.T(J.Get(b_264, N.side, ref S[1208])) && (J.T(hit_265) || ground_266)) && J.T((J.NN(out Val t109, J.Get(G_235, N.charms, ref S[1209])) ? J.M(t109, N.on, ref S[1210], "slag") : default(Val))))) { _ = J.M(self, N.fireAt, ref S[1211], J.Get(b_264, N.pos, ref S[1212]), 2.6d, 1d);
_ = M_fx.burst_22(J.Get(b_264, N.pos, ref S[1213]), J.O(L3, 40d, 16738848d, 9d, 0.6d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("ember"), 1d);
}
_ = J.M(J.Get(G_235, N.scene, ref S[1214]), N.remove, ref S[1215], J.Get(b_264, N.spr, ref S[1216]));
_ = J.M(J.Get(self, N.bolts, ref S[1217]), N.splice, ref S[1218], i_263, 1d);
}
} } }
{ double i_268 = (J.Len(J.Get(self, N.pillars, ref S[1219])) - 1d);
for (; (i_268 >= 0d); i_268--) { { Val p_269 = J.At(J.Get(self, N.pillars, ref S[1220]), i_268);
if (J.T(J.Get(p_269, N.rising, ref S[1221]))) { _ = J.Set(p_269, N.top, ref S[1225], Lib.Min(J.N(J.Get(p_269, N.target, ref S[1222])), J.N(J.Add(J.Get(p_269, N.top, ref S[1223]), (Val)((J.N(J.Get(p_269, N.vy, ref S[1224])) * J.N(dt_234)))))));
if (J.Ge(J.Get(p_269, N.top, ref S[1228]), J.Get(p_269, N.target, ref S[1229]))) { _ = J.Set(p_269, N.rising, ref S[1230], false);
_ = J.Set(p_269, N.vy, ref S[1231], 0d);
if (J.Eq(J.Get(pl_236, N.standingOn, ref S[1232]), p_269)) { _ = J.Set(J.Get(pl_236, N.vel, ref S[1234]), N.y, ref S[1235], 10.5d);
_ = J.Set(pl_236, N.grounded, ref S[1236], false);
_ = J.Set(pl_236, N.standingOn, ref S[1237], Val.Null);
_ = J.Set(pl_236, N.launched, ref S[1238], true);
_ = J.Set(pl_236, N.coyote, ref S[1239], 0.12d);
}
}
}
_ = J.Set(p_269, N.life, ref S[1241], (J.Gn(p_269, N.life, ref S[1240]) - J.N(dt_234)));
if ((J.Gn(p_269, N.life, ref S[1243]) < 1d)) { _ = J.Set(J.Get(J.Get(p_269, N.mesh, ref S[1247]), N.position, ref S[1248]), N.x, ref S[1249], (J.Xn(p_269, ref S[1246]) + ((Lib.Random() - 0.5d) * 0.08d)));
}
if ((J.Gn(p_269, N.life, ref S[1251]) <= 0d)) { _ = J.Set(p_269, N.solid, ref S[1252], false);
_ = J.Set(p_269, N.top, ref S[1254], (J.N(J.Get(p_269, N.top, ref S[1253])) - (14d * J.N(dt_234))));
if ((J.N(J.Get(p_269, N.top, ref S[1257])) < (J.N(J.Get(p_269, N.@base, ref S[1258])) - 1d))) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1259], J.X(p_269, ref S[1260]), J.Add(J.Get(p_269, N.@base, ref S[1261]), (Val)(0.3d)), J.Z(p_269, ref S[1262])), J.O(L8, 18d, 14272936d, 4d, 0.6d, 0.5d, true));
_ = J.M(J.Get(G_235, N.scene, ref S[1263]), N.remove, ref S[1264], J.Get(p_269, N.mesh, ref S[1265]));
_ = J.M(J.Get(G_235, N.platforms, ref S[1266]), N.splice, ref S[1267], J.M(J.Get(G_235, N.platforms, ref S[1268]), N.indexOf, ref S[1269], p_269), 1d);
_ = J.M(J.Get(self, N.pillars, ref S[1270]), N.splice, ref S[1271], i_268, 1d);
continue;
}
}
_ = J.Set(J.Get(J.Get(p_269, N.mesh, ref S[1275]), N.position, ref S[1276]), N.y, ref S[1277], J.Get(p_269, N.top, ref S[1274]));
} } }
{ double i_270 = (J.Len(J.Get(self, N.stones, ref S[1278])) - 1d);
for (; (i_270 >= 0d); i_270--) { { Val s_271 = J.At(J.Get(self, N.stones, ref S[1279]), i_270);
_ = J.Set(s_271, N.life, ref S[1281], (J.Gn(s_271, N.life, ref S[1280]) - J.N(dt_234)));
if (J.Eq(J.Get(pl_236, N.standingOn, ref S[1282]), s_271)) { Val f_272 = J.M(pl_236, N.facing, ref S[1283]);
_ = J.Set(s_271, N.vx, ref S[1287], (J.Gn(s_271, N.vx, ref S[1284]) + (((J.Xn(f_272, ref S[1285]) * 8.5d) - J.Gn(s_271, N.vx, ref S[1286])) * Lib.Min(1d, (J.N(dt_234) * 2.5d)))));
_ = J.Set(s_271, N.vz, ref S[1291], (J.Gn(s_271, N.vz, ref S[1288]) + (((J.Zn(f_272, ref S[1289]) * 8.5d) - J.Gn(s_271, N.vz, ref S[1290])) * Lib.Min(1d, (J.N(dt_234) * 2.5d)))));
}
_ = J.Set(s_271, N.x, ref S[1294], (J.Xn(s_271, ref S[1292]) + (J.Gn(s_271, N.vx, ref S[1293]) * J.N(dt_234))));
_ = J.Set(s_271, N.z, ref S[1297], (J.Zn(s_271, ref S[1295]) + (J.Gn(s_271, N.vz, ref S[1296]) * J.N(dt_234))));
_ = J.Set(s_271, N.top, ref S[1300], J.Add(J.Get(s_271, N.top, ref S[1298]), (Val)((J.N(J.Get(s_271, N.vy, ref S[1299])) * J.N(dt_234)))));
_ = J.Set(s_271, N.bottom, ref S[1302], (J.N(J.Get(s_271, N.top, ref S[1301])) - 1.2d));
_ = J.M(J.Get(J.Get(s_271, N.mesh, ref S[1303]), N.position, ref S[1304]), N.set, ref S[1305], J.X(s_271, ref S[1306]), J.Get(s_271, N.top, ref S[1307]), J.Z(s_271, ref S[1308]));
_ = J.Set(J.Tmp(out Val t113, J.Get(J.Get(s_271, N.mesh, ref S[1309]), N.rotation, ref S[1310])), N.y, ref S[1312], (J.Yn(t113, ref S[1311]) + (J.N(dt_234) * 0.8d)));
if ((Lib.Random() < (J.N(dt_234) * 30d))) { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1313], (J.Xn(s_271, ref S[1314]) + ((Lib.Random() - 0.5d) * 3d)), (J.N(J.Get(s_271, N.top, ref S[1315])) - 0.8d), (J.Zn(s_271, ref S[1316]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, (-2d), 0d), J.O(L26, 10481663d, 0.6d, 0.35d));
}
if ((J.Gn(s_271, N.life, ref S[1318]) < 1.2d)) { _ = J.Set(J.Tmp(out Val t114, J.Get(J.Get(s_271, N.mesh, ref S[1319]), N.position, ref S[1320])), N.x, ref S[1322], (J.Xn(t114, ref S[1321]) + ((Lib.Random() - 0.5d) * 0.1d)));
}
if ((J.Gn(s_271, N.life, ref S[1324]) <= 0d)) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1325], J.X(s_271, ref S[1326]), J.Get(s_271, N.top, ref S[1327]), J.Z(s_271, ref S[1328])), J.O(L2, 24d, 12572880d, 5d, 0.6d, 0.5d));
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = J.M(J.Get(G_235, N.scene, ref S[1329]), N.remove, ref S[1330], J.Get(s_271, N.mesh, ref S[1331]));
_ = J.M(J.Get(G_235, N.platforms, ref S[1332]), N.splice, ref S[1333], J.M(J.Get(G_235, N.platforms, ref S[1334]), N.indexOf, ref S[1335], s_271), 1d);
_ = J.M(J.Get(self, N.stones, ref S[1336]), N.splice, ref S[1337], i_270, 1d);
}
} } }
{ double i_273 = (J.Len(J.Get(self, N.whirls, ref S[1338])) - 1d);
for (; (i_273 >= 0d); i_273--) { { Val w_274 = J.At(J.Get(self, N.whirls, ref S[1339]), i_273);
_ = J.Set(w_274, N.life, ref S[1341], (J.Gn(w_274, N.life, ref S[1340]) - J.N(dt_234)));
_ = J.Set(w_274, N.t, ref S[1343], J.Add(J.Get(w_274, N.t, ref S[1342]), dt_234));
_ = J.Set(w_274, N.tick, ref S[1345], (J.N(J.Get(w_274, N.tick, ref S[1344])) - J.N(dt_234)));
_ = J.M(J.Get(w_274, N.pos, ref S[1346]), N.addScaledVector, ref S[1347], J.Get(w_274, N.drift, ref S[1348]), dt_234);
_ = J.M(J.Get(w_274, N.drift, ref S[1349]), N.multiplyScalar, ref S[1350], Lib.Max(0d, (1d - (J.N(dt_234) * 0.6d))));
double gy_275 = M_world.groundAt_143(J.Xn(J.Get(w_274, N.pos, ref S[1351]), ref S[1352]), J.Zn(J.Get(w_274, N.pos, ref S[1353]), ref S[1354]), (J.Yn(J.Get(w_274, N.pos, ref S[1355]), ref S[1356]) + 3d));
if ((gy_275 > (-100000000d))) { _ = J.Set(J.Get(w_274, N.pos, ref S[1358]), N.y, ref S[1359], gy_275);
}
double str_276 = Lib.Min(Lib.Min(1d, J.Gn(w_274, N.life, ref S[1360])), (J.N(J.Get(w_274, N.t, ref S[1361])) * 3d));
{ double k_280 = 0d;
for (; (k_280 < 7d); k_280++) { { double h_281 = (Lib.Random() * 15d);
double a_282 = (((J.N(J.Get(w_274, N.t, ref S[1362])) * 9d) + (h_281 * 0.9d)) + k_280);
double r_283 = ((0.8d + (h_281 * 0.16d)) * str_276);
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1363], (J.Xn(J.Get(w_274, N.pos, ref S[1364]), ref S[1365]) + (Lib.Cos(a_282) * r_283)), (J.Yn(J.Get(w_274, N.pos, ref S[1366]), ref S[1367]) + h_281), (J.Zn(J.Get(w_274, N.pos, ref S[1368]), ref S[1369]) + (Lib.Sin(a_282) * r_283))), J.O(L6, ((-Lib.Sin(a_282)) * 5d), (6d + (Lib.Random() * 4d)), (Lib.Cos(a_282) * 5d)), J.O(L7, ((h_281 < 5d) ? 16738842d : ((Lib.Random() < 0.5d) ? 16760928d : 11071231d)), 0.6d, (0.75d * str_276), 0.8d));
} } }
double dx_277 = (J.Xn(J.Get(pl_236, N.pos, ref S[1370]), ref S[1371]) - J.Xn(J.Get(w_274, N.pos, ref S[1372]), ref S[1373]));
double dz_278 = (J.Zn(J.Get(pl_236, N.pos, ref S[1374]), ref S[1375]) - J.Zn(J.Get(w_274, N.pos, ref S[1376]), ref S[1377]));
double d_279 = Lib.Hypot(dx_277, dz_278);
if ((((d_279 < 3.4d) && (J.Yn(J.Get(pl_236, N.pos, ref S[1382]), ref S[1383]) > (J.Yn(J.Get(w_274, N.pos, ref S[1384]), ref S[1385]) - 1d))) && (J.Yn(J.Get(pl_236, N.pos, ref S[1390]), ref S[1391]) < (J.Yn(J.Get(w_274, N.pos, ref S[1392]), ref S[1393]) + 15d)))) { _ = J.Set(pl_236, N.lift, ref S[1395], Lib.Max(J.N(J.Get(pl_236, N.lift, ref S[1394])), (14d * str_276)));
if (J.T(J.Get(pl_236, N.grounded, ref S[1396]))) { _ = J.Set(J.Get(pl_236, N.vel, ref S[1398]), N.y, ref S[1399], 9d);
_ = J.Set(pl_236, N.grounded, ref S[1400], false);
}
_ = J.Set(pl_236, N.launched, ref S[1401], true);
}
if ((J.N(J.Get(w_274, N.tick, ref S[1403])) <= 0d)) { _ = J.Set(w_274, N.tick, ref S[1404], 0.45d);
_ = J.M(self, N.fireAt, ref S[1405], J.M(v3_13, N.set, ref S[1406], J.X(J.Get(w_274, N.pos, ref S[1407]), ref S[1408]), (J.Yn(J.Get(w_274, N.pos, ref S[1409]), ref S[1410]) + 1.5d), J.Z(J.Get(w_274, N.pos, ref S[1411]), ref S[1412])), 3.2d, 1d);
{ Arr t117 = J.It(J.Get(G_235, N.gloomlings, ref S[1413])); for (int it117 = 0; it117 < t117.n; it117++) { Val g_284 = t117.a[it117];
{ if ((J.T(J.Get(g_284, N.dead, ref S[1414])) || J.T(J.Get(g_284, N.air, ref S[1415])))) { continue;
}
double gx_285 = (J.Xn(J.Get(w_274, N.pos, ref S[1416]), ref S[1417]) - J.Xn(J.Get(g_284, N.pos, ref S[1418]), ref S[1419]));
double gz_286 = (J.Zn(J.Get(w_274, N.pos, ref S[1420]), ref S[1421]) - J.Zn(J.Get(g_284, N.pos, ref S[1422]), ref S[1423]));
double gd_287 = Lib.Hypot(gx_285, gz_286);
if (((gd_287 < 9d) && (gd_287 > 0.5d))) { _ = J.Set(J.Tmp(out Val t118, J.Get(g_284, N.pos, ref S[1424])), N.x, ref S[1426], (J.Xn(t118, ref S[1425]) + ((gx_285 / gd_287) * 0.9d)));
_ = J.Set(J.Tmp(out Val t119, J.Get(g_284, N.pos, ref S[1427])), N.z, ref S[1429], (J.Zn(t119, ref S[1428]) + ((gz_286 / gd_287) * 0.9d)));
}
} } }
}
if ((J.Gn(w_274, N.life, ref S[1431]) <= 0d)) { _ = J.M(J.Get(self, N.whirls, ref S[1432]), N.splice, ref S[1433], i_273, 1d);
}
} } }
{ double i_288 = (J.Len(J.Get(self, N.meteors, ref S[1434])) - 1d);
for (; (i_288 >= 0d); i_288--) { { Val m_289 = J.At(J.Get(self, N.meteors, ref S[1435]), i_288);
_ = J.Set(m_289, N.life, ref S[1437], (J.Gn(m_289, N.life, ref S[1436]) - J.N(dt_234)));
{ Val best_292 = Val.Null;
double bd_293 = 12d;
{ Arr t120 = J.It(J.Get(G_235, N.gloomlings, ref S[1438])); for (int it120 = 0; it120 < t120.n; it120++) { Val g_294 = t120.a[it120];
{ if ((J.T(J.Get(g_294, N.dead, ref S[1439])) || J.T(J.M(J.Get(m_289, N.hit, ref S[1440]), N.has, ref S[1441], g_294)))) { continue;
}
double dx_295 = (J.Xn(J.Get(g_294, N.pos, ref S[1442]), ref S[1443]) - J.Xn(J.Get(m_289, N.pos, ref S[1444]), ref S[1445]));
double dz_296 = (J.Zn(J.Get(g_294, N.pos, ref S[1446]), ref S[1447]) - J.Zn(J.Get(m_289, N.pos, ref S[1448]), ref S[1449]));
double d_297 = Lib.Hypot(dx_295, dz_296);
if (((d_297 < bd_293) && (((dx_295 * J.Xn(J.Get(m_289, N.dir, ref S[1454]), ref S[1455])) + (dz_296 * J.Zn(J.Get(m_289, N.dir, ref S[1456]), ref S[1457]))) > 0d))) { _ = (bd_293 = d_297);
_ = (best_292 = g_294);
}
} } }
if (J.T(best_292)) { double dx_298 = (J.Xn(J.Get(best_292, N.pos, ref S[1458]), ref S[1459]) - J.Xn(J.Get(m_289, N.pos, ref S[1460]), ref S[1461]));
double dz_299 = (J.Zn(J.Get(best_292, N.pos, ref S[1462]), ref S[1463]) - J.Zn(J.Get(m_289, N.pos, ref S[1464]), ref S[1465]));
double d_300 = (J.T(out double t121, Lib.Hypot(dx_298, dz_299)) ? t121 : 1d);
_ = J.Set(J.Tmp(out Val t122, J.Get(m_289, N.dir, ref S[1466])), N.x, ref S[1470], (J.Xn(t122, ref S[1467]) + (((dx_298 / d_300) - J.Xn(J.Get(m_289, N.dir, ref S[1468]), ref S[1469])) * Lib.Min(1d, (J.N(dt_234) * 4d)))));
_ = J.Set(J.Tmp(out Val t123, J.Get(m_289, N.dir, ref S[1471])), N.z, ref S[1475], (J.Zn(t123, ref S[1472]) + (((dz_299 / d_300) - J.Zn(J.Get(m_289, N.dir, ref S[1473]), ref S[1474])) * Lib.Min(1d, (J.N(dt_234) * 4d)))));
double l_301 = (J.T(out double t124, Lib.Hypot(J.Xn(J.Get(m_289, N.dir, ref S[1476]), ref S[1477]), J.Zn(J.Get(m_289, N.dir, ref S[1478]), ref S[1479]))) ? t124 : 1d);
_ = J.Set(J.Tmp(out Val t125, J.Get(m_289, N.dir, ref S[1480])), N.x, ref S[1482], (J.Xn(t125, ref S[1481]) / l_301));
_ = J.Set(J.Tmp(out Val t126, J.Get(m_289, N.dir, ref S[1483])), N.z, ref S[1485], (J.Zn(t126, ref S[1484]) / l_301));
}
}
_ = J.Set(J.Tmp(out Val t127, J.Get(m_289, N.pos, ref S[1486])), N.x, ref S[1491], (J.Xn(t127, ref S[1487]) + ((J.Xn(J.Get(m_289, N.dir, ref S[1488]), ref S[1489]) * J.Gn(m_289, N.speed, ref S[1490])) * J.N(dt_234))));
_ = J.Set(J.Tmp(out Val t128, J.Get(m_289, N.pos, ref S[1492])), N.z, ref S[1497], (J.Zn(t128, ref S[1493]) + ((J.Zn(J.Get(m_289, N.dir, ref S[1494]), ref S[1495]) * J.Gn(m_289, N.speed, ref S[1496])) * J.N(dt_234))));
_ = J.Set(m_289, N.vy, ref S[1499], (J.N(J.Get(m_289, N.vy, ref S[1498])) - (30d * J.N(dt_234))));
_ = J.Set(J.Tmp(out Val t129, J.Get(m_289, N.pos, ref S[1500])), N.y, ref S[1503], (J.Yn(t129, ref S[1501]) + (J.N(J.Get(m_289, N.vy, ref S[1502])) * J.N(dt_234))));
double gy_290 = M_world.groundAt_143(J.Xn(J.Get(m_289, N.pos, ref S[1504]), ref S[1505]), J.Zn(J.Get(m_289, N.pos, ref S[1506]), ref S[1507]), (J.Yn(J.Get(m_289, N.pos, ref S[1508]), ref S[1509]) + 2d));
if (((gy_290 > (-100000000d)) && (J.Yn(J.Get(m_289, N.pos, ref S[1512]), ref S[1513]) < (gy_290 + 1.2d)))) { _ = J.Set(J.Get(m_289, N.pos, ref S[1515]), N.y, ref S[1516], (gy_290 + 1.2d));
if ((J.N(J.Get(m_289, N.vy, ref S[1518])) < (-6d))) { _ = J.Set(m_289, N.vy, ref S[1520], ((-J.N(J.Get(m_289, N.vy, ref S[1519]))) * 0.35d));
_ = J.M(G_235, N.shake, ref S[1521], 0.2d);
} else { _ = J.Set(m_289, N.vy, ref S[1522], 0d);
}
}
_ = J.M(J.Get(J.Get(m_289, N.mesh, ref S[1523]), N.position, ref S[1524]), N.copy, ref S[1525], J.Get(m_289, N.pos, ref S[1526]));
_ = J.M(J.Get(m_289, N.mesh, ref S[1527]), N.rotateOnWorldAxis, ref S[1528], J.M(v3_13, N.set, ref S[1529], J.Z(J.Get(m_289, N.dir, ref S[1530]), ref S[1531]), 0d, (-J.Xn(J.Get(m_289, N.dir, ref S[1532]), ref S[1533]))), ((J.Gn(m_289, N.speed, ref S[1534]) * J.N(dt_234)) / 1.25d));
{ double k_302 = 0d;
for (; (k_302 < 3d); k_302++) { { _ = M_fx.spawn_19(J.Get(m_289, N.pos, ref S[1535]), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (1d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L26, (J.T(k_302) ? 16742954d : 16765040d), 0.6d, 0.7d));
} } }
_ = J.M(self, N.fireAt, ref S[1536], J.Get(m_289, N.pos, ref S[1537]), 0.9d, 0d);
bool boom_291 = ((J.Gn(m_289, N.life, ref S[1539]) <= 0d) || (J.Yn(J.Get(m_289, N.pos, ref S[1542]), ref S[1543]) < (-30d)));
{ Arr t131 = J.It(J.Get(G_235, N.gloomlings, ref S[1544])); for (int it131 = 0; it131 < t131.n; it131++) { Val g_303 = t131.a[it131];
{ if ((((!J.T(J.Get(g_303, N.dead, ref S[1545])) && !J.T(J.M(J.Get(m_289, N.hit, ref S[1546]), N.has, ref S[1547], g_303))) && (Lib.Hypot((J.Xn(J.Get(g_303, N.pos, ref S[1556]), ref S[1557]) - J.Xn(J.Get(m_289, N.pos, ref S[1558]), ref S[1559])), (J.Zn(J.Get(g_303, N.pos, ref S[1560]), ref S[1561]) - J.Zn(J.Get(m_289, N.pos, ref S[1562]), ref S[1563]))) < 2.7d)) && (Math.Abs(((J.Yn(J.Get(g_303, N.pos, ref S[1568]), ref S[1569]) + 0.8d) - J.Yn(J.Get(m_289, N.pos, ref S[1570]), ref S[1571]))) < 4d))) { _ = J.M(J.Get(m_289, N.hit, ref S[1572]), N.add, ref S[1573], g_303);
_ = J.M(g_303, N.damage, ref S[1574], 3d, J.Get(m_289, N.pos, ref S[1575]), G_235, 14d, true);
}
} } }
if (boom_291) { _ = M_fx.burst_22(J.Get(m_289, N.pos, ref S[1576]), J.O(L2, 60d, 16747050d, 11d, 0.9d, 0.9d));
_ = M_fx.burst_22(J.Get(m_289, N.pos, ref S[1577]), J.O(L2, 30d, 16769162d, 6d, 0.6d, 0.6d));
_ = J.M(self, N.fireAt, ref S[1578], J.Get(m_289, N.pos, ref S[1579]), 5d, 3d, true);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(G_235, N.shake, ref S[1580], 0.6d);
_ = M_input.rumble_8(1d, 1d, 300d);
_ = J.M(J.Get(G_235, N.scene, ref S[1581]), N.remove, ref S[1582], J.Get(m_289, N.mesh, ref S[1583]));
_ = J.M(J.Get(self, N.meteors, ref S[1584]), N.splice, ref S[1585], i_288, 1d);
}
} } }
return default(Val);
}
public static Val comboKey_16(Val a_25, Val b_26) => J.M(J.M(J.A(a_25, b_26), N.sort, ref S[1586]), N.join, ref S[1587], "+");
public static Val rockMat_19() => (J.NN(rockM_17) ? rockM_17 : (rockM_17 = M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L18, 9273208d)), false, false)));
public static Val turfMat_20() => (J.NN(turfM_18) ? turfM_18 : (turfM_18 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L27, 16777215d, true)))));
public static Val columnGeo_22(Val r_27, Val h_28) { string key_29 = ((J.S(r_27) + "|") + J.S(h_28));
if (J.T(J.GetK(colGeos_21, key_29))) { return J.GetK(colGeos_21, key_29);
}
Val H_30 = J.Add(h_28, (Val)(2d));
double rows_31 = Math.Ceiling((J.N(H_30) / 0.16d));
Val g_32 = (Val)new Three.CylinderGeometry(1d, 1d, H_30, 40d, rows_31);
Val p_33 = J.Get(J.Get(g_32, N.attributes, ref S[1588]), N.position, ref S[1589]);
_ = J.M(g_32, N.translate, ref S[1590], 0d, ((-J.N(H_30)) / 2d), 0d);
{ double i_34 = 0d;
for (; (i_34 < J.N(J.Get(p_33, N.count, ref S[1592]))); i_34++) { { double x_35 = J.N(J.M(p_33, N.getX, ref S[1593], i_34));
double y_36 = J.N(J.M(p_33, N.getY, ref S[1594], i_34));
double z_37 = J.N(J.M(p_33, N.getZ, ref S[1595], i_34));
double q_38 = Lib.Hypot(x_35, z_37);
if ((q_38 < 0.01d)) { continue;
}
double a_39 = Lib.Atan2(z_37, x_35);
double t_40 = ((-y_36) / J.N(H_30));
double led_41 = Lib.Sin(((y_36 * 3.1d) + (Lib.Sin(((a_39 * 2d) + 1d)) * 0.7d)));
double k_42 = (J.N(r_27) * (((((0.96d + (0.14d * t_40)) + (0.045d * Lib.Sin(((a_39 * 5d) + (y_36 * 0.35d))))) + (0.03d * Lib.Sin(((a_39 * 9d) - (y_36 * 0.8d))))) + (0.05d * Lib.Max((-0.4d), led_41))) - (0.05d * Lib.Max(0d, (1d + (y_36 * 4d))))));
_ = J.M(p_33, N.setXYZ, ref S[1596], i_34, (((x_35 / q_38) * k_42) * Lib.Min(1d, q_38)), y_36, (((z_37 / q_38) * k_42) * Lib.Min(1d, q_38)));
} } }
_ = J.M(g_32, N.computeVertexNormals, ref S[1597]);
return J.SetK(colGeos_21, key_29, g_32);
}
}
}
