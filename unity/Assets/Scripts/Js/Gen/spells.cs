// Written by unity/tools/translate from src/spells.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_spells {
static readonly Site[] S = new Site[1603];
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
static Arr kept262;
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
if ((((J.T((J.NN(out Val t14, J.Get(G_88, N.dawn, ref S[123])) ? J.M(t14, N.cast, ref S[124], kind_87) : default(Val))) || J.T((J.NN(out Val t15, J.Get(G_88, N.balloon, ref S[125])) ? J.M(t15, N.cast, ref S[126], kind_87) : default(Val)))) || J.T((J.NN(out Val t16, J.Get(G_88, N.boat, ref S[127])) ? J.M(t16, N.cast, ref S[128], kind_87) : default(Val)))) || J.T((J.NN(out Val t17, J.Get(G_88, N.lands, ref S[129])) ? J.M(t17, N.cast, ref S[130], kind_87) : default(Val))))) { if (J.NN(out Val t18, J.Get(G_88, N.bond, ref S[131]))) { _ = J.M(t18, N.gain, ref S[132], kind_87, 0.2d); }
return (Val)(true);
}
if (J.NN(out Val t19, J.Get(G_88, N.echo, ref S[133]))) { _ = J.M(t19, N.cast, ref S[134], kind_87); }
if (J.NN(out Val t20, J.Get(G_88, N.surf, ref S[135]))) { _ = J.M(t20, N.cast, ref S[136], kind_87); }
if ((((((J.Eq(kind_87, (Val)("tide")) && !J.T(J.Get(self, N.echoing, ref S[137]))) && J.T((J.NN(out Val t21, J.Get(G_88, N.charms, ref S[138])) ? J.M(t21, N.on, ref S[139], "maw") : default(Val)))) && !J.T(J.Get(pl_89, N.grounded, ref S[140]))) && !J.T(J.Get(pl_89, N.bubbleHop, ref S[141]))) && !J.T((J.NN(out Val t22, J.Get(G_88, N.ray, ref S[142])) ? J.Get(t22, N.riding, ref S[143]) : default(Val))))) { _ = J.Set(pl_89, N.bubbleHop, ref S[144], true);
_ = J.Set(J.Get(pl_89, N.vel, ref S[148]), N.y, ref S[149], Lib.Max(J.Yn(J.Get(pl_89, N.vel, ref S[146]), ref S[147]), 9.5d));
_ = J.Set(pl_89, N.gliding, ref S[150], false);
_ = M_fx.burst_22(J.Get(pl_89, N.pos, ref S[151]), J.O(L2, 18d, 13169919d, 3d, 0.5d, 0.4d));
}
if (((!J.T(J.Get(self, N.echoing, ref S[152])) && J.T((J.NN(out Val t24, J.Get(G_88, N.charms, ref S[153])) ? J.M(t24, N.on, ref S[154], "kettle") : default(Val)))) && !J.T((J.NN(out Val t25, J.Get(G_88, N.ray, ref S[155])) ? J.Get(t25, N.riding, ref S[156]) : default(Val))))) { if (J.T(J.Get(pl_89, N.grounded, ref S[157]))) { _ = J.Set(pl_89, N.steamHop, ref S[158], false);
}
if (J.Eq(kind_87, (Val)("tide"))) { _ = J.Set(self, N.tideAt, ref S[160], J.Get(G_88, N.time, ref S[159]));
} else if (((J.Eq(kind_87, (Val)("ember")) && ((J.N(J.Get(G_88, N.time, ref S[163])) - J.N((J.NN(out Val t27, J.Get(self, N.tideAt, ref S[164])) ? t27 : (Val)((-9d))))) < 1.5d)) && !J.T(J.Get(pl_89, N.steamHop, ref S[165])))) { _ = J.Set(self, N.tideAt, ref S[166], (-9d));
_ = J.Set(pl_89, N.steamHop, ref S[168], !J.T(J.Get(pl_89, N.grounded, ref S[167])));
_ = J.Set(J.Get(pl_89, N.vel, ref S[172]), N.y, ref S[173], Lib.Max(J.Yn(J.Get(pl_89, N.vel, ref S[170]), ref S[171]), 15d));
_ = J.Set(pl_89, N.grounded, ref S[174], false);
_ = J.Set(pl_89, N.standingOn, ref S[175], Val.Null);
_ = J.Set(pl_89, N.gliding, ref S[176], false);
_ = M_fx.burst_22(J.Get(pl_89, N.pos, ref S[177]), J.O(L3, 26d, 15790320d, 4d, 0.7d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}

}
bool evo_90 = !!J.T((J.NN(out Val t29, J.Get(J.Get(G_88, N.state, ref S[178]), N.evo, ref S[179])) ? J.GetK(t29, kind_87) : default(Val)));
Val bond_91(double n_92) => (J.T(out Val t30, (Val)(!J.T(J.Get(self, N.echoing, ref S[180])))) ? (J.NN(out Val t31, J.Get(G_88, N.bond, ref S[181])) ? J.M(t31, N.gain, ref S[182], kind_87, n_92) : default(Val)) : t30);
if (J.Eq(kind_87, (Val)("ember"))) { Val t_93 = J.M(self, N.aim, ref S[183], 34d, true);
_ = J.M(self, N.faceTo, ref S[184], t_93);
Val f_94 = J.M(pl_89, N.facing, ref S[185]);
Val from_95 = (Val)new Three.Vector3((J.Xn(J.Get(pl_89, N.pos, ref S[186]), ref S[187]) + (J.Xn(f_94, ref S[188]) * 0.9d)), (J.Yn(J.Get(pl_89, N.pos, ref S[189]), ref S[190]) + 1.35d), (J.Zn(J.Get(pl_89, N.pos, ref S[191]), ref S[192]) + (J.Zn(f_94, ref S[193]) * 0.9d)));
Val dir_96 = (J.T(t_93) ? J.M(J.M(J.M(t_93, N.clone, ref S[194]), N.sub, ref S[195], from_95), N.normalize, ref S[196]) : J.M((Val)new Three.Vector3(J.X(f_94, ref S[197]), 0.02d, J.Z(f_94, ref S[198])), N.normalize, ref S[199]));
Val spr_97 = M_fx.spellOrb_26((evo_90 ? 16765024d : 16752704d), (evo_90 ? 2.4d : 1.8d));
_ = J.M(J.Get(G_88, N.scene, ref S[200]), N.add, ref S[201], spr_97);
_ = J.M(J.Get(self, N.bolts, ref S[202]), N.push, ref S[203], J.O(L4, from_95, J.M(J.M(dir_96, N.clone, ref S[204]), N.multiplyScalar, ref S[205], 34d), 1.4d, spr_97));
if (evo_90) { { Arr t32 = (kept262 ??= J.It(J.A((-0.16d), 0.16d))); for (int it32 = 0; it32 < t32.n; it32++) { Val a_98 = t32.a[it32];
{ double c_99 = Lib.Cos(J.N(a_98));
double sn_100 = Lib.Sin(J.N(a_98));
Val d_101 = J.M((Val)new Three.Vector3(((J.Xn(dir_96, ref S[206]) * c_99) - (J.Zn(dir_96, ref S[207]) * sn_100)), J.Y(dir_96, ref S[208]), ((J.Xn(dir_96, ref S[209]) * sn_100) + (J.Zn(dir_96, ref S[210]) * c_99))), N.normalize, ref S[211]);
Val sp_102 = M_fx.spellOrb_26(16742954d, 1.3d);
_ = J.M(J.Get(G_88, N.scene, ref S[212]), N.add, ref S[213], sp_102);
_ = J.M(J.Get(self, N.bolts, ref S[214]), N.push, ref S[215], J.O(L5, J.M(from_95, N.clone, ref S[216]), J.M(d_101, N.multiplyScalar, ref S[217], 30d), 1.1d, sp_102, true));
} } }
}
if (J.T(t_93)) { _ = bond_91(1d);
}
_ = J.M(pl_89, N.oneShot, ref S[218], "Spellcast_Shoot", 0.3d, 2.2d);
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_input.rumble_8(0.2d, 0.4d, 60d);
} else if (J.Eq(kind_87, (Val)("gale"))) { if ((!J.T(J.Get(self, N.echoing, ref S[219])) && J.T((J.NN(out Val t33, J.Get(G_88, N.peal, ref S[220])) ? J.M(t33, N.fling, ref S[221]) : default(Val))))) { _ = J.M(pl_89, N.oneShot, ref S[222], "Spellcast_Shoot", 0.2d, 2d);
_ = bond_91(0.4d);
return (Val)(true);
}
double reach_103 = (evo_90 ? 15d : 11d);
Val t_104 = J.M(self, N.aim, ref S[223], reach_103, false);
_ = J.M(self, N.faceTo, ref S[224], t_104);
Val f_105 = J.M(J.M(pl_89, N.facing, ref S[225]), N.clone, ref S[226]);
_ = bond_91((J.T(t_104) ? 1d : 0.4d));
_ = J.M(pl_89, N.oneShot, ref S[227], "Spellcast_Shoot", 0.35d, 1.8d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.4d, 0.2d, 120d);
if (J.T((J.NN(out Val t34, J.Get(G_88, N.ray, ref S[228])) ? J.Get(t34, N.riding, ref S[229]) : default(Val)))) { _ = J.Set(J.Get(G_88, N.ray, ref S[231]), N.boost, ref S[232], (evo_90 ? 18d : 13d));
}
{ double i_107 = 0d;
for (; (i_107 < 46d); i_107++) { { double sp_108 = 0.5d;
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[233], (J.Xn(J.Get(pl_89, N.pos, ref S[234]), ref S[235]) + J.Xn(f_105, ref S[236])), ((J.Yn(J.Get(pl_89, N.pos, ref S[237]), ref S[238]) + 0.6d) + (Lib.Random() * 1.6d)), (J.Zn(J.Get(pl_89, N.pos, ref S[239]), ref S[240]) + J.Zn(f_105, ref S[241]))), J.O(L6, ((J.Xn(f_105, ref S[242]) + ((Lib.Random() - 0.5d) * sp_108)) * (14d + (Lib.Random() * 14d))), ((Lib.Random() - 0.3d) * 4d), ((J.Zn(f_105, ref S[243]) + ((Lib.Random() - 0.5d) * sp_108)) * (14d + (Lib.Random() * 14d)))), J.O(L7, (J.T((i_107 % 3d)) ? 9429247d : 15268863d), 0.55d, 0.45d, 2.5d));
} } }
{ Arr t36 = J.It(J.Get(G_88, N.gloomlings, ref S[244])); for (int it36 = 0; it36 < t36.n; it36++) { Val g_109 = t36.a[it36];
{ if (J.T(J.Get(g_109, N.dead, ref S[245]))) { continue;
}
double dx_110 = (J.Xn(J.Get(g_109, N.pos, ref S[246]), ref S[247]) - J.Xn(J.Get(pl_89, N.pos, ref S[248]), ref S[249]));
double dz_111 = (J.Zn(J.Get(g_109, N.pos, ref S[250]), ref S[251]) - J.Zn(J.Get(pl_89, N.pos, ref S[252]), ref S[253]));
double d_112 = Lib.Hypot(dx_110, dz_111);
if ((((d_112 < reach_103) && ((((dx_110 * J.Xn(f_105, ref S[256])) + (dz_111 * J.Zn(f_105, ref S[257]))) / (J.T(out double t38, d_112) ? t38 : 1d)) > 0.45d)) && (Math.Abs((J.Yn(J.Get(g_109, N.pos, ref S[262]), ref S[263]) - J.Yn(J.Get(pl_89, N.pos, ref S[264]), ref S[265]))) < 8d))) { if (((J.Gn(g_109, N.soak, ref S[267]) > 0d) && (J.N(J.Get(g_109, N.frozen, ref S[269])) <= 0d))) { _ = J.M(g_109, N.freeze, ref S[270], G_88);
} else if ((J.N(J.Get(g_109, N.frozen, ref S[272])) <= 0d)) { _ = J.M(J.Get(g_109, N.vel, ref S[273]), N.set, ref S[274], (J.Xn(f_105, ref S[275]) * 19d), 9d, (J.Zn(f_105, ref S[276]) * 19d));
_ = J.Set(g_109, N.air, ref S[277], true);
_ = J.Set(g_109, N.stun, ref S[279], Lib.Max(J.Gn(g_109, N.stun, ref S[278]), 1.5d));
_ = J.Set(g_109, N.hitT, ref S[280], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
}

}
} } }
{ Arr t39 = J.It(J.Get(self, N.whirls, ref S[281])); for (int it39 = 0; it39 < t39.n; it39++) { Val w_113 = t39.a[it39];
{ double dx_114 = (J.Xn(J.Get(w_113, N.pos, ref S[282]), ref S[283]) - J.Xn(J.Get(pl_89, N.pos, ref S[284]), ref S[285]));
double dz_115 = (J.Zn(J.Get(w_113, N.pos, ref S[286]), ref S[287]) - J.Zn(J.Get(pl_89, N.pos, ref S[288]), ref S[289]));
double d_116 = Lib.Hypot(dx_114, dz_115);
if (((d_116 < 12d) && ((((dx_114 * J.Xn(f_105, ref S[292])) + (dz_115 * J.Zn(f_105, ref S[293]))) / (J.T(out double t41, d_116) ? t41 : 1d)) > 0.4d))) { _ = J.M(J.Get(w_113, N.drift, ref S[294]), N.set, ref S[295], (J.Xn(f_105, ref S[296]) * 6d), 0d, (J.Zn(f_105, ref S[297]) * 6d));
}
} } }
{ Arr t42 = J.It(J.Get(self, N.meteors, ref S[298])); for (int it42 = 0; it42 < t42.n; it42++) { Val m_117 = t42.a[it42];
{ double dx_118 = (J.Xn(J.Get(m_117, N.pos, ref S[299]), ref S[300]) - J.Xn(J.Get(pl_89, N.pos, ref S[301]), ref S[302]));
double dz_119 = (J.Zn(J.Get(m_117, N.pos, ref S[303]), ref S[304]) - J.Zn(J.Get(pl_89, N.pos, ref S[305]), ref S[306]));
if ((Lib.Hypot(dx_118, dz_119) < 10d)) { _ = J.M(J.Get(m_117, N.dir, ref S[307]), N.set, ref S[308], J.X(f_105, ref S[309]), 0d, J.Z(f_105, ref S[310]));
_ = J.Set(m_117, N.speed, ref S[312], (J.Gn(m_117, N.speed, ref S[311]) + 6d));
}
} } }
Val wm_106 = J.Get(M_world.world_169, N.windmill, ref S[313]);
if ((J.T(wm_106) && (Lib.Hypot((J.Xn(J.Get(wm_106, N.position, ref S[322]), ref S[323]) - J.Xn(J.Get(pl_89, N.pos, ref S[324]), ref S[325])), (J.Zn(J.Get(wm_106, N.position, ref S[326]), ref S[327]) - J.Zn(J.Get(pl_89, N.pos, ref S[328]), ref S[329]))) < 20d))) { _ = J.M(G_88, N.spinWindmill, ref S[330]);
}
{ Arr t43 = J.It(J.Get(G_88, N.mills, ref S[331])); for (int it43 = 0; it43 < t43.n; it43++) { Val m_120 = t43.a[it43];
{ if ((Lib.Hypot((J.Xn(m_120, ref S[338]) - J.Xn(J.Get(pl_89, N.pos, ref S[339]), ref S[340])), (J.Zn(m_120, ref S[341]) - J.Zn(J.Get(pl_89, N.pos, ref S[342]), ref S[343]))) < 18d)) { _ = J.Set(m_120, N.spin, ref S[344], 16d);
_ = J.Set(J.Get(m_120, N.vent, ref S[346]), N.timer, ref S[347], 14d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = J.M(G_88, N.hintOnce, ref S[348], "mill", "The windmill drives the vent beside it, but only while it spins. Hurry.", 7d);
}
} } }
_ = J.M(J.Get(G_88, N.quests, ref S[349]), N.gust, ref S[350], pl_89, f_105);
_ = J.M(J.Get(G_88, N.wonders, ref S[351]), N.gust, ref S[352], pl_89, f_105);
_ = J.M(J.Get(G_88, N.cisles, ref S[353]), N.gust, ref S[354], pl_89, f_105);
{ Arr t45 = J.It(J.Get(G_88, N.extras, ref S[355])); for (int it45 = 0; it45 < t45.n; it45++) { Val m_121 = t45.a[it45];
{ if (J.NN(out Val t46, J.Get(m_121, N.gust, ref S[356]))) { _ = J.CS(t46, m_121, pl_89, f_105); }
} } }
_ = J.M(J.Get(G_88, N.home, ref S[357]), N.gust, ref S[358], pl_89, f_105);
if (J.NN(out Val t47, J.Get(G_88, N.missions, ref S[359]))) { _ = J.M(t47, N.gust, ref S[360], pl_89, f_105); }
if ((!J.T(J.Get(pl_89, N.grounded, ref S[361])) && ((J.T(out double t49, J.N(J.Get(pl_89, N.gustJumped, ref S[363]))) ? t49 : 0d) < (evo_90 ? 2d : 1d)))) { _ = J.Set(pl_89, N.gustJumped, ref S[365], ((J.T(out double t50, J.N(J.Get(pl_89, N.gustJumped, ref S[364]))) ? t50 : 0d) + 1d));
_ = J.Set(J.Get(pl_89, N.vel, ref S[370]), N.y, ref S[371], Lib.Max(J.Yn(J.Get(pl_89, N.vel, ref S[367]), ref S[368]), (J.T(out double t52, J.Gn(G_88, N.hopV, ref S[369])) ? t52 : 10.5d)));
_ = J.Set(pl_89, N.launched, ref S[372], true);
_ = M_fx.burst_22(J.Get(pl_89, N.pos, ref S[373]), J.O(L8, 14d, 13629183d, 5d, 0.4d, 0.4d, true));
}
} else if (J.Eq(kind_87, (Val)("terra"))) { Val t_122 = default(Val);
t_122 = J.M(self, N.aim, ref S[374], ((J.Eq(J.Get(G_88, N.level, ref S[375]), (Val)("tee")) || (J.Eq(J.Get(G_88, N.level, ref S[376]), (Val)("clock")) && J.T((J.NN(out Val t53, J.Get(G_88, N.toll, ref S[377])) ? J.Get(t53, N.caged, ref S[378]) : default(Val))))) ? 13d : 8d), false);
double x_123 = J.Xn(J.Get(pl_89, N.pos, ref S[379]), ref S[380]);
double z_124 = J.Zn(J.Get(pl_89, N.pos, ref S[381]), ref S[382]);
bool under_125 = true;
if (J.T(t_122)) { _ = J.M(self, N.faceTo, ref S[383], t_122);
_ = (x_123 = J.Xn(t_122, ref S[384]));
_ = (z_124 = J.Zn(t_122, ref S[385]));
_ = (under_125 = false);
}
if ((J.T(t_122) && J.T(J.M(J.Get(G_88, N.extras, ref S[386]), N.some, ref S[387], J.F1((_8, m_127) => (J.NN(out Val t54, J.Get(m_127, N.terraAt, ref S[388])) ? J.CS(t54, m_127, t_122) : default(Val))))))) { _ = J.M(pl_89, N.oneShot, ref S[389], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_91(1d);
return (Val)(true);
}
if ((!J.T(t_122) && J.T(J.M(J.Get(G_88, N.extras, ref S[390]), N.some, ref S[391], J.F1((_9, m_128) => (J.NN(out Val t55, J.Get(m_128, N.terraHere, ref S[392])) ? J.CS(t55, m_128, J.Get(pl_89, N.pos, ref S[393])) : default(Val))))))) { _ = J.M(pl_89, N.oneShot, ref S[394], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_91(0.4d);
return (Val)(true);
}
double gy_126 = M_world.groundAt_144(x_123, z_124, (J.Yn(J.Get(pl_89, N.pos, ref S[395]), ref S[396]) + 0.5d));
if (((gy_126 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_89, N.pos, ref S[399]), ref S[400]) - gy_126) > 14d))) { _ = J.Set(J.Get(self, N.cd, ref S[402]), N.terra, ref S[403], 0.3d);
_ = M_fx.burst_22(J.Get(pl_89, N.pos, ref S[404]), J.O(L2, 8d, 11985770d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.stone, ref S[405], x_123, gy_126, z_124);
_ = J.M(pl_89, N.oneShot, ref S[406], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_91((under_125 ? 0.4d : 1d));
if (!under_125) { { Arr t57 = J.It(J.Get(G_88, N.gloomlings, ref S[407])); for (int it57 = 0; it57 < t57.n; it57++) { Val g_129 = t57.a[it57];
{ if (((!J.T(J.Get(g_129, N.dead, ref S[408])) && (Lib.Hypot((J.Xn(J.Get(g_129, N.pos, ref S[413]), ref S[414]) - x_123), (J.Zn(J.Get(g_129, N.pos, ref S[415]), ref S[416]) - z_124)) < (evo_90 ? 3d : 2.4d))) && (Math.Abs((J.Yn(J.Get(g_129, N.pos, ref S[419]), ref S[420]) - gy_126)) < 3d))) { _ = J.M(g_129, N.damage, ref S[421], 2d, J.M(v3_13, N.set, ref S[422], x_123, 0d, z_124), G_88, 2d);
if (!J.T(J.Get(g_129, N.dead, ref S[423]))) { _ = J.M(J.Get(g_129, N.vel, ref S[424]), N.set, ref S[425], 0d, 15d, 0d);
_ = J.Set(g_129, N.air, ref S[426], true);
}
}
} } }
}
if (evo_90) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[427], x_123, (gy_126 + 0.3d), z_124), J.O(L8, 40d, 15007642d, 11d, 0.5d, 0.5d, true));
{ Arr t58 = J.It(J.Get(G_88, N.gloomlings, ref S[428])); for (int it58 = 0; it58 < t58.n; it58++) { Val g_130 = t58.a[it58];
{ if ((J.T(J.Get(g_130, N.dead, ref S[429])) || J.T(J.Get(g_130, N.boss, ref S[430])))) { continue;
}
double dx_131 = (J.Xn(J.Get(g_130, N.pos, ref S[431]), ref S[432]) - x_123);
double dz_132 = (J.Zn(J.Get(g_130, N.pos, ref S[433]), ref S[434]) - z_124);
double d_133 = Lib.Hypot(dx_131, dz_132);
if ((((d_133 >= (under_125 ? 0d : 3d)) && (d_133 < 6d)) && (Math.Abs((J.Yn(J.Get(g_130, N.pos, ref S[437]), ref S[438]) - gy_126)) < 3d))) { _ = J.M(g_130, N.damage, ref S[439], 1d, J.M(v3_13, N.set, ref S[440], x_123, 0d, z_124), G_88, 10d);
if (!J.T(J.Get(g_130, N.dead, ref S[441]))) { _ = J.Set(J.Get(g_130, N.vel, ref S[443]), N.y, ref S[444], 8d);
_ = J.Set(g_130, N.air, ref S[445], true);
_ = J.Set(g_130, N.stun, ref S[447], Lib.Max(J.Gn(g_130, N.stun, ref S[446]), 1d));
}
}
} } }
}
} else if (J.Eq(kind_87, (Val)("tide"))) { Val t_134 = J.M(self, N.aim, ref S[448], 26d, false, true);
_ = J.M(self, N.faceTo, ref S[449], t_134);
Val f_135 = J.M(pl_89, N.facing, ref S[450]);
Val from_136 = (Val)new Three.Vector3((J.Xn(J.Get(pl_89, N.pos, ref S[451]), ref S[452]) + (J.Xn(f_135, ref S[453]) * 0.8d)), (J.Yn(J.Get(pl_89, N.pos, ref S[454]), ref S[455]) + 1.5d), (J.Zn(J.Get(pl_89, N.pos, ref S[456]), ref S[457]) + (J.Zn(f_135, ref S[458]) * 0.8d)));
Val to_137 = (J.T(t_134) ? J.M(t_134, N.clone, ref S[459]) : (Val)new Three.Vector3((J.Xn(J.Get(pl_89, N.pos, ref S[460]), ref S[461]) + (J.Xn(f_135, ref S[462]) * 9d)), J.Y(J.Get(pl_89, N.pos, ref S[463]), ref S[464]), (J.Zn(J.Get(pl_89, N.pos, ref S[465]), ref S[466]) + (J.Zn(f_135, ref S[467]) * 9d))));
double dx_138 = (J.Xn(to_137, ref S[468]) - J.Xn(from_136, ref S[469]));
double dz_139 = (J.Zn(to_137, ref S[470]) - J.Zn(from_136, ref S[471]));
double T_140 = Lib.Max(0.4d, (Lib.Hypot(dx_138, dz_139) / 20d));
double gr_141 = 26d;
Val spr_142 = M_fx.spellOrb_26(6990079d, (evo_90 ? 2.2d : 1.6d));
_ = J.M(J.Get(G_88, N.scene, ref S[472]), N.add, ref S[473], spr_142);
if (J.T(t_134)) { _ = bond_91(1d);
}
_ = J.M(J.Get(self, N.splashes, ref S[474]), N.push, ref S[475], J.O(L9, from_136, (Val)new Three.Vector3((dx_138 / T_140), (((J.Yn(to_137, ref S[476]) - J.Yn(from_136, ref S[477])) + (((0.5d * gr_141) * T_140) * T_140)) / T_140), (dz_139 / T_140)), 3.5d, spr_142, (evo_90 ? 4d : 3d), (evo_90 ? 1d : 0d)));
_ = J.M(pl_89, N.oneShot, ref S[478], "Throw", 0.35d, 2d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_input.rumble_8(0.2d, 0.3d, 60d);
}



return (Val)(true);
}
public static Val Spells_25_waterAt(Val self, Val pos_143, Val r_144) { Val G_145 = J.Get(self, N.G, ref S[479]);
bool hit_146 = false;
bool near_147(Val q_148, Val rr_149, double dy_150) => ((Lib.Hypot((J.Xn(q_148, ref S[484]) - J.Xn(pos_143, ref S[485])), (J.Zn(q_148, ref S[486]) - J.Zn(pos_143, ref S[487]))) < J.N(rr_149)) && (Math.Abs((J.Yn(q_148, ref S[490]) - J.Yn(pos_143, ref S[491]))) < dy_150));
{ Arr t60 = J.It(J.Get(G_145, N.wells, ref S[492])); for (int it60 = 0; it60 < t60.n; it60++) { Val sp_151 = t60.a[it60];
{ if ((!J.T(J.Get(sp_151, N.lit, ref S[493])) && near_147(J.Get(sp_151, N.pos, ref S[494]), r_144, 5d))) { _ = J.M(sp_151, N.wake, ref S[495], G_145);
_ = (hit_146 = true);
}
} } }
{ Arr t61 = J.It(J.Get(G_145, N.seeds, ref S[496])); for (int it61 = 0; it61 < t61.n; it61++) { Val sd_152 = t61.a[it61];
{ if ((!J.T(J.Get(sd_152, N.grown, ref S[497])) && near_147(J.Get(sd_152, N.pos, ref S[498]), r_144, 5d))) { _ = J.M(sd_152, N.grow, ref S[499], G_145);
_ = (hit_146 = true);
}
} } }
{ Arr t62 = J.It(J.Get(G_145, N.brambles, ref S[500])); for (int it62 = 0; it62 < t62.n; it62++) { Val b_153 = t62.a[it62];
{ if ((near_147(J.Get(b_153, N.pos, ref S[501]), J.Add(r_144, (Val)(1d)), 5d) && J.T(J.M(b_153, N.douse, ref S[502])))) { _ = (hit_146 = true);
}
} } }
{ Arr t63 = J.It(J.Get(G_145, N.gloomlings, ref S[503])); for (int it63 = 0; it63 < t63.n; it63++) { Val g_154 = t63.a[it63];
{ if ((!J.T(J.Get(g_154, N.dead, ref S[504])) && near_147(J.Get(g_154, N.pos, ref S[505]), J.Add(r_144, (Val)(0.6d)), 5d))) { _ = J.Set(g_154, N.soak, ref S[506], 5d);
_ = J.Set(g_154, N.hitT, ref S[507], 0.2d);
_ = (hit_146 = true);
if ((J.T((J.NN(out Val t64, J.Get(G_145, N.charms, ref S[508])) ? J.M(t64, N.on, ref S[509], "rime") : default(Val))) && !(J.N(J.Get(g_154, N.frozen, ref S[511])) > 0d))) { _ = J.M(g_154, N.freeze, ref S[512], G_145);
}
}
} } }
if (J.T(J.M(J.Get(G_145, N.quests, ref S[513]), N.waterAt, ref S[514], pos_143, r_144))) { _ = (hit_146 = true);
}
if (J.T(J.M(J.Get(G_145, N.wonders, ref S[515]), N.waterAt, ref S[516], pos_143, r_144))) { _ = (hit_146 = true);
}
if (J.T(J.M(J.Get(G_145, N.cinder, ref S[517]), N.waterAt, ref S[518], pos_143, r_144))) { _ = (hit_146 = true);
}
if (J.T(J.M(J.Get(G_145, N.cisles, ref S[519]), N.waterAt, ref S[520], pos_143, r_144))) { _ = (hit_146 = true);
}
{ Arr t65 = J.It(J.Get(G_145, N.extras, ref S[521])); for (int it65 = 0; it65 < t65.n; it65++) { Val m_155 = t65.a[it65];
{ if (J.T(J.M(m_155, N.waterAt, ref S[522], pos_143, r_144))) { _ = (hit_146 = true);
}
} } }
if (J.T(J.M(J.Get(G_145, N.home, ref S[523]), N.waterAt, ref S[524], pos_143, r_144))) { _ = (hit_146 = true);
}
{ Arr t66 = J.It(J.Get(self, N.whirls, ref S[525])); for (int it66 = 0; it66 < t66.n; it66++) { Val w_156 = t66.a[it66];
{ if (near_147(J.Get(w_156, N.pos, ref S[526]), J.Add(r_144, (Val)(2d)), 16d)) { _ = J.Set(w_156, N.life, ref S[528], Lib.Min(J.Gn(w_156, N.life, ref S[527]), 0.05d));
_ = M_fx.burst_22(J.M(J.M(J.Get(w_156, N.pos, ref S[529]), N.clone, ref S[530]), N.setY, ref S[531], (J.Yn(J.Get(w_156, N.pos, ref S[532]), ref S[533]) + 2d)), J.O(L3, 50d, 15267071d, 7d, 1.2d, 0.9d, 4d));
_ = (hit_146 = true);
}
} } }
return (Val)(hit_146);
}
public static Val Spells_25_stone(Val self, Val x_157, Val gy_158, Val z_159) { Val G_160 = J.Get(self, N.G, ref S[534]);
bool evo_161 = !!J.T((J.NN(out Val t67, J.Get(J.Get(G_160, N.state, ref S[535]), N.evo, ref S[536])) ? J.Get(t67, N.terra, ref S[537]) : default(Val)));
_ = J.MN(self, N.raisePillar, ref S[538], J.L(x_157, gy_158, z_159, 4.7d, (evo_161 ? 2.3d : 1.75d), ((evo_161 ? 16d : 11d) * (J.T((J.NN(out Val t68, J.Get(G_160, N.charms, ref S[539])) ? J.M(t68, N.on, ref S[540], "acorn") : default(Val))) ? 2d : 1d)), ((evo_161 ? 4d : 3d) + (J.T((J.NN(out Val t69, J.Get(G_160, N.charms, ref S[541])) ? J.M(t69, N.on, ref S[542], "mill") : default(Val))) ? 1d : 0d))));
return default(Val);
}
public static Val Spells_25_raisePillar(Val self, Val[] v13) { Val x_162 = J.Arg(v13, 0);
Val gy_163 = J.Arg(v13, 1);
Val z_164 = J.Arg(v13, 2);
Val h_165 = J.Arg(v13, 3);
Val r_166 = J.Arg(v13, 4);
Val life_167 = J.Arg(v13, 5);
Val max_168 = J.Def(J.Arg(v13, 6)) ? J.Arg(v13, 6) : (Val)(3d);
Val G_169 = J.Get(self, N.G, ref S[543]);
Val up_170 = J.M(J.Get(self, N.pillars, ref S[544]), N.filter, ref S[545], J.F1((_14, p_175) => (Val)((J.Gn(p_175, N.life, ref S[547]) > 0d))));
if ((J.Len(up_170) >= J.N(max_168))) { _ = J.Set(J.At(up_170, 0d), N.life, ref S[549], Lib.Min(J.Gn(J.At(up_170, 0d), N.life, ref S[548]), 0.01d));
}
Val geo_171 = columnGeo_23(r_166, h_165);
Val mesh_172 = (Val)new Three.Mesh(geo_171, rockMat_20());
_ = J.Set(mesh_172, N.castShadow, ref S[550], true);
_ = J.Set(mesh_172, N.receiveShadow, ref S[551], true);
_ = J.Set(J.Get(mesh_172, N.rotation, ref S[553]), N.y, ref S[554], (Lib.Random() * 6d));
_ = J.M(J.Get(mesh_172, N.position, ref S[555]), N.set, ref S[556], x_162, gy_163, z_164);
_ = J.M(J.Get(G_169, N.scene, ref S[557]), N.add, ref S[558], mesh_172);
Val cap_173 = (Val)new Three.Mesh(turfGeo_24, turfMat_21());
_ = J.M(J.Get(cap_173, N.scale, ref S[559]), N.set, ref S[560], r_166, 1d, r_166);
_ = J.M(mesh_172, N.add, ref S[561], cap_173);
Val p_174 = J.O(L10, x_162, z_164, r_166, gy_163, gy_163, J.Add(gy_163, h_165), (J.N(h_165) / 0.32d), true, (J.N(gy_163) - 1d), life_167, mesh_172, true);
_ = J.M(J.Get(G_169, N.platforms, ref S[562]), N.push, ref S[563], p_174);
_ = J.M(J.Get(self, N.pillars, ref S[564]), N.push, ref S[565], p_174);
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = M_input.rumble_8(0.8d, 0.3d, 260d);
_ = J.M(G_169, N.shake, ref S[566], 0.3d);
_ = M_fx.burst_22(J.M(v3_13, N.set, ref S[567], x_162, J.Add(gy_163, (Val)(0.2d)), z_164), J.O(L11, 26d, 14272936d, 5d, 0.7d, 0.5d, true, 1d));
return p_174;
}
public static Val Spells_25_combo(Val self, Val a_176, Val b_177) { if ((J.N(J.Get(J.Get(self, N.cd, ref S[570]), N.combo, ref S[571])) > 0d)) { return (Val)(false);
}
Val G_178 = J.Get(self, N.G, ref S[572]);
Val pl_179 = J.Get(G_178, N.player, ref S[573]);
Val key_180 = comboKey_17(a_176, b_177);
Val f_181 = J.M(J.M(pl_179, N.facing, ref S[574]), N.clone, ref S[575]);
_ = J.Set(J.Get(self, N.cd, ref S[578]), N.combo, ref S[579], J.Get(COOLDOWN_15, N.combo, ref S[577]));
_ = J.Set(J.GetK(J.Get(G_178, N.wisps, ref S[581]), a_176), N.pulse, ref S[582], 1d);
_ = J.Set(J.GetK(J.Get(G_178, N.wisps, ref S[584]), b_177), N.pulse, ref S[585], 1d);
_ = M_audio.sfx_20((Val)("combo"), default(Val));
_ = M_input.rumble_8(0.7d, 0.7d, 260d);
_ = J.M(pl_179, N.oneShot, ref S[586], "Spellcast_Long", 0.5d, 2.2d);
if (J.Eq(key_180, (Val)("ember+gale"))) { Val t_182 = J.M(self, N.aim, ref S[587], 16d, true);
_ = J.M(self, N.faceTo, ref S[588], t_182);
double x_183 = (J.T(t_182) ? J.Xn(t_182, ref S[589]) : (J.Xn(J.Get(pl_179, N.pos, ref S[590]), ref S[591]) + (J.Xn(f_181, ref S[592]) * 6d)));
double z_184 = (J.T(t_182) ? J.Zn(t_182, ref S[593]) : (J.Zn(J.Get(pl_179, N.pos, ref S[594]), ref S[595]) + (J.Zn(f_181, ref S[596]) * 6d)));
double gy_185 = M_world.groundAt_144(x_183, z_184, (J.Yn(J.Get(pl_179, N.pos, ref S[597]), ref S[598]) + 3d));
if ((gy_185 == (-double.PositiveInfinity))) { _ = (gy_185 = (J.Yn(J.Get(pl_179, N.pos, ref S[599]), ref S[600]) - 1d));
}
_ = J.M(J.Get(self, N.whirls, ref S[601]), N.push, ref S[602], J.O(L12, (Val)new Three.Vector3(x_183, gy_185, z_184), 7.5d, 0d, 0d, (Val)new Three.Vector3()));
} else if (J.Eq(key_180, (Val)("gale+terra"))) { { Arr t75 = J.It(J.Get(self, N.stones, ref S[603])); for (int it75 = 0; it75 < t75.n; it75++) { Val s_190 = t75.a[it75];
{ _ = J.Set(s_190, N.life, ref S[605], Lib.Min(J.Gn(s_190, N.life, ref S[604]), 0.01d));
} } }
Val geo_186 = (Val)new Three.CylinderGeometry(2.3d, 1.2d, 0.9d, 8d);
_ = J.M(geo_186, N.translate, ref S[606], 0d, (-0.45d), 0d);
Val mesh_187 = (Val)new Three.Mesh(geo_186, rockMat_20());
_ = J.Set(mesh_187, N.castShadow, ref S[607], true);
_ = J.M(J.Get(mesh_187, N.position, ref S[608]), N.set, ref S[609], J.X(J.Get(pl_179, N.pos, ref S[610]), ref S[611]), (J.Yn(J.Get(pl_179, N.pos, ref S[612]), ref S[613]) - 0.05d), J.Z(J.Get(pl_179, N.pos, ref S[614]), ref S[615]));
_ = J.M(J.Get(G_178, N.scene, ref S[616]), N.add, ref S[617], mesh_187);
Val glow_188 = M_fx.glowSprite_24((Val)(8382207d), 6d, 0.6d);
_ = J.Set(J.Get(glow_188, N.position, ref S[619]), N.y, ref S[620], (-1d));
_ = J.M(mesh_187, N.add, ref S[621], glow_188);
Val s_189 = J.O(L13, J.X(J.Get(pl_179, N.pos, ref S[622]), ref S[623]), J.Z(J.Get(pl_179, N.pos, ref S[624]), ref S[625]), 2.3d, (J.Yn(J.Get(pl_179, N.pos, ref S[626]), ref S[627]) - 0.05d), (J.Yn(J.Get(pl_179, N.pos, ref S[628]), ref S[629]) - 1.2d), (J.Xn(f_181, ref S[630]) * 8.5d), (J.Zn(f_181, ref S[631]) * 8.5d), 2.4d, true, 6.5d, mesh_187);
_ = J.M(J.Get(G_178, N.platforms, ref S[632]), N.push, ref S[633], s_189);
_ = J.M(J.Get(self, N.stones, ref S[634]), N.push, ref S[635], s_189);
_ = J.Set(J.Get(pl_179, N.vel, ref S[637]), N.y, ref S[638], 0d);
} else if (J.Eq(key_180, (Val)("ember+terra"))) { Val mesh_191 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.25d, 0d), M_shaders.shiny_9(J.O(L14, 3811878d, 16734746d, 1.3d, true, 0.8d)));
_ = J.Set(mesh_191, N.castShadow, ref S[639], true);
_ = J.M(J.Get(G_178, N.scene, ref S[640]), N.add, ref S[641], mesh_191);
Val glow_192 = M_fx.glowSprite_24((Val)(16742954d), 7d, 0.6d);
_ = J.M(mesh_191, N.add, ref S[642], glow_192);
_ = J.M(J.Get(self, N.meteors, ref S[643]), N.push, ref S[644], J.O(L15, (Val)new Three.Vector3((J.Xn(J.Get(pl_179, N.pos, ref S[645]), ref S[646]) + (J.Xn(f_181, ref S[647]) * 2d)), (J.Yn(J.Get(pl_179, N.pos, ref S[648]), ref S[649]) + 1.4d), (J.Zn(J.Get(pl_179, N.pos, ref S[650]), ref S[651]) + (J.Zn(f_181, ref S[652]) * 2d))), J.M(f_181, N.clone, ref S[653]), 15d, 3d, 3.4d, mesh_191, Lib.New_Set()));
} else if (J.Eq(key_180, (Val)("ember+tide"))) { Val base_193 = J.M(J.Get(pl_179, N.pos, ref S[654]), N.clone, ref S[655]);
_ = J.Set(J.Get(pl_179, N.vel, ref S[657]), N.y, ref S[658], 26d);
_ = J.Set(pl_179, N.grounded, ref S[659], false);
_ = J.Set(pl_179, N.standingOn, ref S[660], Val.Null);
_ = J.Set(pl_179, N.launched, ref S[661], true);
_ = J.Set(pl_179, N.airT, ref S[662], 0.2d);
_ = J.Set(pl_179, N.coyote, ref S[663], 0d);
_ = J.M(J.Get(self, N.geysers, ref S[664]), N.push, ref S[665], J.O(L16, base_193, 0d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_178, N.shake, ref S[666], 0.5d);
_ = J.M(self, N.waterAt, ref S[667], base_193, 4d);
{ Arr t79 = J.It(J.Get(G_178, N.gloomlings, ref S[668])); for (int it79 = 0; it79 < t79.n; it79++) { Val g_194 = t79.a[it79];
{ if ((!J.T(J.Get(g_194, N.dead, ref S[669])) && (J.N(J.M(J.Get(g_194, N.pos, ref S[672]), N.distanceTo, ref S[673], base_193)) < 6.5d))) { _ = J.M(g_194, N.damage, ref S[674], 1d, base_193, G_178, 7d);
if (!J.T(J.Get(g_194, N.dead, ref S[675]))) { _ = J.Set(J.Get(g_194, N.vel, ref S[677]), N.y, ref S[678], 14d);
_ = J.Set(g_194, N.air, ref S[679], true);
_ = J.Set(g_194, N.soak, ref S[680], 5d);
}
}
} } }
} else if (J.Eq(key_180, (Val)("gale+tide"))) { _ = J.Set(self, N.frost, ref S[683], J.O(L17, 6d, (J.Yn(J.Get(pl_179, N.pos, ref S[681]), ref S[682]) - 0.02d), 1000000000d, 1000000000d));
if (!J.T(J.Get(pl_179, N.grounded, ref S[684]))) { _ = J.Set(J.Get(pl_179, N.vel, ref S[688]), N.y, ref S[689], Lib.Max(J.Yn(J.Get(pl_179, N.vel, ref S[686]), ref S[687]), 0d));
}
_ = M_audio.sfx_20((Val)("ice"), default(Val));
} else if (J.Eq(key_180, (Val)("terra+tide"))) { double bx_195 = (J.Xn(J.Get(pl_179, N.pos, ref S[690]), ref S[691]) + (J.Xn(f_181, ref S[692]) * 2.6d));
double bz_196 = (J.Zn(J.Get(pl_179, N.pos, ref S[693]), ref S[694]) + (J.Zn(f_181, ref S[695]) * 2.6d));
double gy_197 = M_world.groundAt_144(bx_195, bz_196, (J.Yn(J.Get(pl_179, N.pos, ref S[696]), ref S[697]) + 1.5d));
if (((gy_197 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_179, N.pos, ref S[700]), ref S[701]) - gy_197) > 12d))) { _ = J.Set(J.Get(self, N.cd, ref S[703]), N.combo, ref S[704], 0.4d);
_ = M_fx.burst_22(J.Get(pl_179, N.pos, ref S[705]), J.O(L2, 10d, 10217594d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.endBloom, ref S[706]);
Val grp_198 = (Val)new Three.Group();
_ = J.M(J.Get(grp_198, N.position, ref S[707]), N.set, ref S[708], bx_195, gy_197, bz_196);
double H_199 = 12.6d;
Val sg_200 = (Val)new Three.CylinderGeometry(0.3d, 0.55d, H_199, 7d);
_ = J.M(sg_200, N.translate, ref S[709], 0d, (H_199 / 2d), 0d);
Val stalk_201 = (Val)new Three.Mesh(sg_200, (Val)new Three.MeshLambertMaterial(J.O(L18, 5221962d)));
_ = J.Set(stalk_201, N.castShadow, ref S[710], true);
_ = J.M(grp_198, N.add, ref S[711], stalk_201);
Val top_202 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.9d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L19, 16752324d, 5579315d, true)));
_ = J.Set(J.Get(top_202, N.position, ref S[713]), N.y, ref S[714], (H_199 + 0.5d));
_ = J.M(grp_198, N.add, ref S[715], top_202);
Val leafGeo_203 = (Val)new Three.CylinderGeometry(1.6d, 1.1d, 0.3d, 8d);
Val leafMat_204 = (Val)new Three.MeshLambertMaterial(J.O(L20, 8313175d, true));
Val leaves_205 = J.A();
double a0_206 = Lib.Atan2((J.Zn(J.Get(pl_179, N.pos, ref S[716]), ref S[717]) - bz_196), (J.Xn(J.Get(pl_179, N.pos, ref S[718]), ref S[719]) - bx_195));
{ double i_207 = 0d;
for (; (i_207 < 5d); i_207++) { { double a_208 = (a0_206 + (i_207 * 1.75d));
double h_209 = (2.3d * (i_207 + 1d));
Val m_210 = (Val)new Three.Mesh(leafGeo_203, leafMat_204);
_ = J.Set(m_210, N.castShadow, ref S[720], true);
_ = J.Set(m_210, N.receiveShadow, ref S[721], true);
_ = J.M(J.Get(m_210, N.position, ref S[722]), N.set, ref S[723], (Lib.Cos(a_208) * 2.3d), (h_209 - 0.15d), (Lib.Sin(a_208) * 2.3d));
_ = J.M(grp_198, N.add, ref S[724], m_210);
Val pf_211 = J.O(L21, (bx_195 + (Lib.Cos(a_208) * 2.3d)), (bz_196 + (Lib.Sin(a_208) * 2.3d)), 1.6d, gy_197, (gy_197 - 0.4d), true, h_209);
_ = J.M(J.Get(G_178, N.platforms, ref S[725]), N.push, ref S[726], pf_211);
_ = J.M(leaves_205, N.push, ref S[727], pf_211);
} } }
_ = J.Set(J.Get(grp_198, N.scale, ref S[729]), N.y, ref S[730], 0.01d);
_ = J.M(J.Get(G_178, N.scene, ref S[731]), N.add, ref S[732], grp_198);
_ = J.Set(self, N.bloom, ref S[733], J.O(L22, grp_198, leaves_205, gy_197, 0d, 24d));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = J.M(self, N.waterAt, ref S[734], (Val)new Three.Vector3(bx_195, gy_197, bz_196), 3d);
}





return (Val)(true);
}
public static Val Spells_25_endBloom(Val self) { Val b_212 = J.Get(self, N.bloom, ref S[735]);
if (!J.T(b_212)) { return default(Val);
}
Val G_213 = J.Get(self, N.G, ref S[736]);
{ Arr t85 = J.It(J.Get(b_212, N.leaves, ref S[737])); for (int it85 = 0; it85 < t85.n; it85++) { Val l_214 = t85.a[it85];
{ double i_215 = J.N(J.M(J.Get(G_213, N.platforms, ref S[738]), N.indexOf, ref S[739], l_214));
if ((i_215 >= 0d)) { _ = J.M(J.Get(G_213, N.platforms, ref S[740]), N.splice, ref S[741], i_215, 1d);
}
} } }
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(b_212, N.grp, ref S[742]), N.position, ref S[743]), N.clone, ref S[744]), N.setY, ref S[745], J.Add(J.Get(b_212, N.gy, ref S[746]), (Val)(6d))), J.O(L2, 40d, 10217594d, 6d, 0.8d, 0.5d));
_ = J.M(J.Get(G_213, N.scene, ref S[747]), N.remove, ref S[748], J.Get(b_212, N.grp, ref S[749]));
_ = J.Set(self, N.bloom, ref S[750], Val.Null);
return default(Val);
}
public static Val Spells_25_fireAt(Val self, Val pos_216, Val r_217, Val dmg_218, Val p17_3) { Val heavy_219 = J.Def(p17_3) ? p17_3 : (Val)(false);
Val G_220 = J.Get(self, N.G, ref S[751]);
bool hit_221 = false;
{ Arr t86 = J.It(J.Get(G_220, N.fires, ref S[752])); for (int it86 = 0; it86 < t86.n; it86++) { Val b_222 = t86.a[it86];
{ if (((!J.T(J.Get(b_222, N.lit, ref S[753])) || J.T(J.Get(b_222, N.minor, ref S[754]))) && (J.N(J.M(J.Get(b_222, N.top, ref S[757]), N.distanceTo, ref S[758], pos_216)) < J.N(J.Add(r_217, (Val)(1.2d)))))) { _ = J.M(b_222, N.light, ref S[759], G_220);
_ = (hit_221 = true);
}
} } }
{ Arr t87 = J.It(J.Get(G_220, N.brambles, ref S[760])); for (int it87 = 0; it87 < t87.n; it87++) { Val b_223 = t87.a[it87];
{ if (((J.Eq(J.Get(b_223, N.state, ref S[761]), (Val)(0d)) && (Lib.Hypot((J.Xn(J.Get(b_223, N.pos, ref S[768]), ref S[769]) - J.Xn(pos_216, ref S[770])), (J.Zn(J.Get(b_223, N.pos, ref S[771]), ref S[772]) - J.Zn(pos_216, ref S[773]))) < J.N(J.Add(r_217, (Val)(1.3d))))) && (Math.Abs(((J.Yn(J.Get(b_223, N.pos, ref S[777]), ref S[778]) + 1.5d) - J.Yn(pos_216, ref S[779]))) < J.N(J.Add(r_217, (Val)(2.5d)))))) { _ = J.M(b_223, N.ignite, ref S[780]);
_ = (hit_221 = true);
}
} } }
if (J.T(J.M(J.Get(G_220, N.quests, ref S[781]), N.fireAt, ref S[782], pos_216, r_217, dmg_218))) { _ = (hit_221 = true);
}
if (J.T(J.M(J.Get(G_220, N.wonders, ref S[783]), N.fireAt, ref S[784], pos_216, r_217))) { _ = (hit_221 = true);
}
if (J.T(J.M(J.Get(G_220, N.cinder, ref S[785]), N.fireAt, ref S[786], pos_216, r_217))) { _ = (hit_221 = true);
}
if (J.T(J.M(J.Get(G_220, N.cisles, ref S[787]), N.fireAt, ref S[788], pos_216, r_217))) { _ = (hit_221 = true);
}
{ Arr t88 = J.It(J.Get(G_220, N.extras, ref S[789])); for (int it88 = 0; it88 < t88.n; it88++) { Val m_224 = t88.a[it88];
{ if (J.T(J.M(m_224, N.fireAt, ref S[790], pos_216, r_217))) { _ = (hit_221 = true);
}
} } }
if (J.T(J.M(J.Get(G_220, N.home, ref S[791]), N.fireAt, ref S[792], pos_216, r_217))) { _ = (hit_221 = true);
}
_ = J.Set(self, N.hitKind, ref S[793], "fire");
if (J.T(dmg_218)) { { Arr t89 = J.It(J.Get(G_220, N.gloomlings, ref S[794])); for (int it89 = 0; it89 < t89.n; it89++) { Val g_225 = t89.a[it89];
{ if (((!J.T(J.Get(g_225, N.dead, ref S[795])) && (Lib.Hypot((J.Xn(J.Get(g_225, N.pos, ref S[802]), ref S[803]) - J.Xn(pos_216, ref S[804])), (J.Zn(J.Get(g_225, N.pos, ref S[805]), ref S[806]) - J.Zn(pos_216, ref S[807]))) < J.N(J.Add(r_217, (Val)(0.9d))))) && (Math.Abs(((J.Yn(J.Get(g_225, N.pos, ref S[811]), ref S[812]) + 0.8d) - J.Yn(pos_216, ref S[813]))) < J.N(J.Add(r_217, (Val)(1.4d)))))) { _ = J.M(g_225, N.damage, ref S[814], dmg_218, pos_216, G_220, 9d, heavy_219);
_ = (hit_221 = true);
}
} } }
}
_ = J.Set(self, N.hitKind, ref S[815], Val.Null);
return (Val)(hit_221);
}
public static Val Spells_25_sideHit(Val self, Val b_226) { Val G_227 = J.Get(self, N.G, ref S[816]);
Val best_228 = Val.Null;
double bd_229 = 14d;
{ Arr t90 = J.It(J.Get(G_227, N.gloomlings, ref S[817])); for (int it90 = 0; it90 < t90.n; it90++) { Val g_230 = t90.a[it90];
{ if ((J.T(J.Get(g_230, N.dead, ref S[818])) || (J.T(J.Get(g_230, N.boss, ref S[819])) && !J.Eq(J.Get(g_230, N.state, ref S[820]), (Val)("exposed"))))) { continue;
}
double dx_231 = (J.Xn(J.Get(g_230, N.pos, ref S[821]), ref S[822]) - J.Xn(J.Get(b_226, N.pos, ref S[823]), ref S[824]));
double dz_232 = (J.Zn(J.Get(g_230, N.pos, ref S[825]), ref S[826]) - J.Zn(J.Get(b_226, N.pos, ref S[827]), ref S[828]));
double d_233 = Lib.Hypot(dx_231, dz_232);
if (((d_233 < bd_229) && (((dx_231 * J.Xn(J.Get(b_226, N.vel, ref S[833]), ref S[834])) + (dz_232 * J.Zn(J.Get(b_226, N.vel, ref S[835]), ref S[836]))) > 0d))) { _ = (bd_229 = d_233);
_ = (best_228 = g_230);
}
} } }
if (J.T(best_228)) { double sp_234 = J.N(J.M(J.Get(b_226, N.vel, ref S[837]), N.length, ref S[838]));
_ = J.M(J.M(J.M(v3_13, N.set, ref S[839], (J.Xn(J.Get(best_228, N.pos, ref S[840]), ref S[841]) - J.Xn(J.Get(b_226, N.pos, ref S[842]), ref S[843])), ((J.Yn(J.Get(best_228, N.pos, ref S[844]), ref S[845]) + 0.8d) - J.Yn(J.Get(b_226, N.pos, ref S[846]), ref S[847])), (J.Zn(J.Get(best_228, N.pos, ref S[848]), ref S[849]) - J.Zn(J.Get(b_226, N.pos, ref S[850]), ref S[851]))), N.normalize, ref S[852]), N.multiplyScalar, ref S[853], sp_234);
_ = J.M(J.M(J.Get(b_226, N.vel, ref S[854]), N.lerp, ref S[855], v3_13, 0.18d), N.setLength, ref S[856], sp_234);
}
{ Arr t91 = J.It(J.Get(G_227, N.gloomlings, ref S[857])); for (int it91 = 0; it91 < t91.n; it91++) { Val g_235 = t91.a[it91];
{ if (((!J.T(J.Get(g_235, N.dead, ref S[858])) && (Lib.Hypot((J.Xn(J.Get(g_235, N.pos, ref S[867]), ref S[868]) - J.Xn(J.Get(b_226, N.pos, ref S[869]), ref S[870])), (J.Zn(J.Get(g_235, N.pos, ref S[871]), ref S[872]) - J.Zn(J.Get(b_226, N.pos, ref S[873]), ref S[874]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_235, N.pos, ref S[879]), ref S[880]) + 0.8d) - J.Yn(J.Get(b_226, N.pos, ref S[881]), ref S[882]))) < 1.6d))) { _ = J.Set(self, N.hitKind, ref S[883], "fire");
_ = J.M(g_235, N.damage, ref S[884], 1d, J.Get(b_226, N.pos, ref S[885]), G_227, 7d);
_ = J.Set(self, N.hitKind, ref S[886], Val.Null);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Spells_25_update(Val self, Val dt_236) { Val G_237 = J.Get(self, N.G, ref S[887]);
Val pl_238 = J.Get(G_237, N.player, ref S[888]);
{ Arr t92 = J.Walk(J.Get(self, N.cd, ref S[889])); for (int it92 = 0; it92 < t92.n; it92++) { string k_239 = J.S(t92.a[it92]);
{ _ = J.SetK(J.Get(self, N.cd, ref S[895]), k_239, Lib.Max(0d, (J.N(J.GetK(J.Get(self, N.cd, ref S[891]), k_239)) - (((J.N(dt_236) * (J.NN(out Val t94, J.Get(G_237, N.cdRate, ref S[892])) ? J.N(t94) : 1d)) * ((k_239 == "combo") ? (J.NN(out Val t95, J.Get(G_237, N.comboRate, ref S[893])) ? J.N(t95) : 1d) : 1d)) * (((k_239 == "tide") && J.T(J.Get(G_237, N.gourd, ref S[894]))) ? 2d : 1d)))));
} } }
{ double i_240 = (J.Len(J.Get(self, N.splashes, ref S[896])) - 1d);
for (; (i_240 >= 0d); i_240--) { { Val b_241 = default(Val);
b_241 = J.At(J.Get(self, N.splashes, ref S[897]), i_240);
_ = J.Set(b_241, N.life, ref S[899], (J.Gn(b_241, N.life, ref S[898]) - J.N(dt_236)));
_ = J.Set(J.Tmp(out Val t96, J.Get(b_241, N.vel, ref S[900])), N.y, ref S[902], (J.Yn(t96, ref S[901]) - (26d * J.N(dt_236))));
_ = J.M(J.Get(b_241, N.pos, ref S[903]), N.addScaledVector, ref S[904], J.Get(b_241, N.vel, ref S[905]), dt_236);
_ = J.M(J.Get(J.Get(b_241, N.spr, ref S[906]), N.position, ref S[907]), N.copy, ref S[908], J.Get(b_241, N.pos, ref S[909]));
_ = M_fx.spawn_19(J.Get(b_241, N.pos, ref S[910]), J.O(L6, ((Lib.Random() - 0.5d) * 1.5d), Lib.Random(), ((Lib.Random() - 0.5d) * 1.5d)), J.O(L23, 9422079d, 0.4d, 0.4d, 6d));
bool floor_242 = (J.Yn(J.Get(b_241, N.pos, ref S[919]), ref S[920]) < (M_world.groundAt_144(J.Xn(J.Get(b_241, N.pos, ref S[921]), ref S[922]), J.Zn(J.Get(b_241, N.pos, ref S[923]), ref S[924]), (J.Yn(J.Get(b_241, N.pos, ref S[925]), ref S[926]) + 2.5d)) + 0.15d));
bool hit_243 = ((floor_242 || (J.Gn(b_241, N.life, ref S[928]) <= 0d)) || (J.Yn(J.Get(b_241, N.pos, ref S[931]), ref S[932]) < (-40d)));
if (!hit_243) { { Arr t97 = J.It(J.Get(G_237, N.wells, ref S[933])); for (int it97 = 0; it97 < t97.n; it97++) { Val sp_244 = t97.a[it97];
{ if ((J.N(J.M(J.Get(sp_244, N.top, ref S[937]), N.distanceTo, ref S[938], J.Get(b_241, N.pos, ref S[939]))) < 1.7d)) { _ = (hit_243 = true);
}
} } }
{ Arr t98 = J.It(J.Get(J.Get(G_237, N.quests, ref S[940]), N.charges, ref S[941])); for (int it98 = 0; it98 < t98.n; it98++) { Val c_245 = t98.a[it98];
{ if ((!J.Eq(J.Get(c_245, N.kind, ref S[942]), (Val)("wind")) && (J.N(J.M(J.Get(c_245, N.top, ref S[946]), N.distanceTo, ref S[947], J.Get(b_241, N.pos, ref S[948]))) < 1.7d))) { _ = (hit_243 = true);
}
} } }
if (((((J.T(J.M(J.Get(G_237, N.quests, ref S[949]), N.solidHit, ref S[950], J.Get(b_241, N.pos, ref S[951]))) || J.T(J.M(J.Get(G_237, N.wonders, ref S[952]), N.solidHit, ref S[953], J.Get(b_241, N.pos, ref S[954])))) || J.T(J.M(J.Get(G_237, N.cinder, ref S[955]), N.solidHit, ref S[956], J.Get(b_241, N.pos, ref S[957])))) || J.T(J.M(J.Get(G_237, N.cisles, ref S[958]), N.solidHit, ref S[959], J.Get(b_241, N.pos, ref S[960])))) || J.T(J.M(J.Get(G_237, N.extras, ref S[961]), N.some, ref S[962], J.F1((_20, m_246) => J.M(m_246, N.solidHit, ref S[963], J.Get(b_241, N.pos, ref S[964]))))))) { _ = (hit_243 = true);
}
{ Arr t99 = J.It(J.Get(J.Get(G_237, N.quests, ref S[965]), N.nests, ref S[966])); for (int it99 = 0; it99 < t99.n; it99++) { Val n_247 = t99.a[it99];
{ if ((!J.T(J.Get(n_247, N.dead, ref S[967])) && (J.N(J.M(J.Get(n_247, N.top, ref S[971]), N.distanceTo, ref S[972], J.Get(b_241, N.pos, ref S[973]))) < 2.2d))) { _ = (hit_243 = true);
}
} } }
{ Arr t100 = J.It(J.Get(G_237, N.seeds, ref S[974])); for (int it100 = 0; it100 < t100.n; it100++) { Val sd_248 = t100.a[it100];
{ if ((!J.T(J.Get(sd_248, N.grown, ref S[975])) && (J.N(J.M(J.Get(sd_248, N.pos, ref S[979]), N.distanceTo, ref S[980], J.Get(b_241, N.pos, ref S[981]))) < 1.6d))) { _ = (hit_243 = true);
}
} } }
{ Arr t101 = J.It(J.Get(G_237, N.gloomlings, ref S[982])); for (int it101 = 0; it101 < t101.n; it101++) { Val g_249 = t101.a[it101];
{ if (((!J.T(J.Get(g_249, N.dead, ref S[983])) && (Lib.Hypot((J.Xn(J.Get(g_249, N.pos, ref S[992]), ref S[993]) - J.Xn(J.Get(b_241, N.pos, ref S[994]), ref S[995])), (J.Zn(J.Get(g_249, N.pos, ref S[996]), ref S[997]) - J.Zn(J.Get(b_241, N.pos, ref S[998]), ref S[999]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_249, N.pos, ref S[1004]), ref S[1005]) + 0.8d) - J.Yn(J.Get(b_241, N.pos, ref S[1006]), ref S[1007]))) < 1.4d))) { _ = (hit_243 = true);
}
} } }
}
if ((((hit_243 && floor_242) && (J.N(J.Get(b_241, N.bounce, ref S[1009])) > 0d)) && (J.Gn(b_241, N.life, ref S[1011]) > 0d))) { _ = (J.N(J.Set(b_241, N.bounce, ref S[1013], J.N(J.Get(b_241, N.bounce, ref S[1012])) - 1d)) + 1d);
_ = J.M(self, N.waterAt, ref S[1014], J.Get(b_241, N.pos, ref S[1015]), J.Get(b_241, N.r, ref S[1016]));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.Get(b_241, N.pos, ref S[1017]), J.O(L24, 20d, 9422079d, 5d, 0.5d, 0.4d, 3d, 16d));
_ = J.Set(J.Get(b_241, N.pos, ref S[1025]), N.y, ref S[1026], (M_world.groundAt_144(J.Xn(J.Get(b_241, N.pos, ref S[1019]), ref S[1020]), J.Zn(J.Get(b_241, N.pos, ref S[1021]), ref S[1022]), (J.Yn(J.Get(b_241, N.pos, ref S[1023]), ref S[1024]) + 2.5d)) + 0.2d));
_ = J.Set(J.Get(b_241, N.vel, ref S[1028]), N.y, ref S[1029], 9d);
_ = J.Set(J.Tmp(out Val t104, J.Get(b_241, N.vel, ref S[1030])), N.x, ref S[1032], (J.Xn(t104, ref S[1031]) * 0.6d));
_ = J.Set(J.Tmp(out Val t105, J.Get(b_241, N.vel, ref S[1033])), N.z, ref S[1035], (J.Zn(t105, ref S[1034]) * 0.6d));
continue;
}
if (hit_243) { _ = J.M(self, N.waterAt, ref S[1036], J.Get(b_241, N.pos, ref S[1037]), (J.T(out double t106, J.Gn(b_241, N.r, ref S[1038])) ? t106 : 3d));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.Get(b_241, N.pos, ref S[1039]), J.O(L24, 26d, 9422079d, 6d, 0.6d, 0.45d, 3d, 16d));
_ = J.M(J.Get(G_237, N.scene, ref S[1040]), N.remove, ref S[1041], J.Get(b_241, N.spr, ref S[1042]));
_ = J.M(J.Get(self, N.splashes, ref S[1043]), N.splice, ref S[1044], i_240, 1d);
}
} } }
{ double i_250 = (J.Len(J.Get(self, N.geysers, ref S[1045])) - 1d);
for (; (i_250 >= 0d); i_250--) { { Val g_251 = J.At(J.Get(self, N.geysers, ref S[1046]), i_250);
_ = J.Set(g_251, N.t, ref S[1048], J.Add(J.Get(g_251, N.t, ref S[1047]), dt_236));
{ double k_252 = 0d;
for (; (k_252 < 8d); k_252++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1049], (J.Xn(J.Get(g_251, N.pos, ref S[1050]), ref S[1051]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(g_251, N.pos, ref S[1052]), ref S[1053]) + (Lib.Random() * 2d)), (J.Zn(J.Get(g_251, N.pos, ref S[1054]), ref S[1055]) + ((Lib.Random() - 0.5d) * 1.6d))), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (14d + (Lib.Random() * 12d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L7, ((Lib.Random() < 0.7d) ? 15398655d : 10473727d), 0.9d, 0.9d, 1.2d));
} } }
if ((J.N(J.Get(g_251, N.t, ref S[1057])) > 0.9d)) { _ = J.M(J.Get(self, N.geysers, ref S[1058]), N.splice, ref S[1059], i_250, 1d);
}
} } }
if (J.T(J.Get(self, N.frost, ref S[1060]))) { Val fr_253 = J.Get(self, N.frost, ref S[1061]);
_ = J.Set(fr_253, N.t, ref S[1063], (J.N(J.Get(fr_253, N.t, ref S[1062])) - J.N(dt_236)));
if ((J.T(J.Get(pl_238, N.grounded, ref S[1064])) && !(J.T(J.Get(pl_238, N.standingOn, ref S[1065])) && J.T(J.Get(J.Get(pl_238, N.standingOn, ref S[1066]), N.ice, ref S[1067]))))) { _ = J.Set(fr_253, N.y, ref S[1070], (J.Yn(J.Get(pl_238, N.pos, ref S[1068]), ref S[1069]) - 0.02d));
}
if (((Lib.Hypot((J.Xn(J.Get(pl_238, N.pos, ref S[1077]), ref S[1078]) - J.Gn(fr_253, N.lx, ref S[1079])), (J.Zn(J.Get(pl_238, N.pos, ref S[1080]), ref S[1081]) - J.N(J.Get(fr_253, N.lz, ref S[1082])))) > 1.15d) && (J.Yn(J.Get(pl_238, N.pos, ref S[1086]), ref S[1087]) > (J.Yn(fr_253, ref S[1088]) - 1.2d)))) { Val f_254 = J.M(pl_238, N.facing, ref S[1089]);
double x_255 = (J.Xn(J.Get(pl_238, N.pos, ref S[1090]), ref S[1091]) + (J.Xn(f_254, ref S[1092]) * 0.7d));
double z_256 = (J.Zn(J.Get(pl_238, N.pos, ref S[1093]), ref S[1094]) + (J.Zn(f_254, ref S[1095]) * 0.7d));
_ = J.Set(fr_253, N.lx, ref S[1098], J.X(J.Get(pl_238, N.pos, ref S[1096]), ref S[1097]));
_ = J.Set(fr_253, N.lz, ref S[1101], J.Z(J.Get(pl_238, N.pos, ref S[1099]), ref S[1100]));
Val mesh_257 = (Val)new Three.Mesh(J.Get(self, N.iceGeo, ref S[1102]), J.Get(self, N.iceMat, ref S[1103]));
_ = J.M(J.Get(mesh_257, N.position, ref S[1104]), N.set, ref S[1105], x_255, J.Y(fr_253, ref S[1106]), z_256);
_ = J.Set(J.Get(mesh_257, N.rotation, ref S[1108]), N.y, ref S[1109], (Lib.Random() * 6d));
_ = J.Set(mesh_257, N.receiveShadow, ref S[1110], true);
_ = J.M(J.Get(G_237, N.scene, ref S[1111]), N.add, ref S[1112], mesh_257);
Val pf_258 = J.O(L25, x_255, z_256, 1.95d, J.Y(fr_253, ref S[1113]), (J.Yn(fr_253, ref S[1114]) - 0.5d), true, true, 7d, mesh_257);
_ = J.M(J.Get(G_237, N.platforms, ref S[1115]), N.push, ref S[1116], pf_258);
_ = J.M(J.Get(self, N.ices, ref S[1117]), N.push, ref S[1118], pf_258);
{ double k_259 = 0d;
for (; (k_259 < 4d); k_259++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1119], (x_255 + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(fr_253, ref S[1120]) + 0.2d), (z_256 + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, 1.5d, 0d), J.O(L26, 14677759d, 0.6d, 0.25d));
} } }
}
if ((J.N(J.Get(fr_253, N.t, ref S[1122])) <= 0d)) { _ = J.Set(self, N.frost, ref S[1123], Val.Null);
}
}
{ double i_260 = (J.Len(J.Get(self, N.ices, ref S[1124])) - 1d);
for (; (i_260 >= 0d); i_260--) { { Val c_261 = J.At(J.Get(self, N.ices, ref S[1125]), i_260);
_ = J.Set(c_261, N.life, ref S[1127], (J.Gn(c_261, N.life, ref S[1126]) - J.N(dt_236)));
if ((J.Gn(c_261, N.life, ref S[1129]) < 0.6d)) { _ = J.M(J.Get(J.Get(c_261, N.mesh, ref S[1130]), N.scale, ref S[1131]), N.setScalar, ref S[1132], Lib.Max(0.01d, (J.Gn(c_261, N.life, ref S[1133]) / 0.6d)));
}
if ((J.Gn(c_261, N.life, ref S[1135]) <= 0d)) { _ = J.Set(c_261, N.solid, ref S[1136], false);
_ = J.M(J.Get(G_237, N.scene, ref S[1137]), N.remove, ref S[1138], J.Get(c_261, N.mesh, ref S[1139]));
_ = J.M(J.Get(G_237, N.platforms, ref S[1140]), N.splice, ref S[1141], J.M(J.Get(G_237, N.platforms, ref S[1142]), N.indexOf, ref S[1143], c_261), 1d);
_ = J.M(J.Get(self, N.ices, ref S[1144]), N.splice, ref S[1145], i_260, 1d);
}
} } }
if (J.T(J.Get(self, N.bloom, ref S[1146]))) { Val b_262 = J.Get(self, N.bloom, ref S[1147]);
_ = J.Set(b_262, N.t, ref S[1149], J.Add(J.Get(b_262, N.t, ref S[1148]), dt_236));
_ = J.Set(b_262, N.life, ref S[1151], (J.Gn(b_262, N.life, ref S[1150]) - J.N(dt_236)));
double e_263 = (1d - Lib.Pow((1d - Lib.Min(1d, (J.N(J.Get(b_262, N.t, ref S[1152])) / 0.7d))), 3d));
_ = J.Set(J.Get(J.Get(b_262, N.grp, ref S[1155]), N.scale, ref S[1156]), N.y, ref S[1157], Lib.Max(0.01d, e_263));
{ Arr t109 = J.It(J.Get(b_262, N.leaves, ref S[1158])); for (int it109 = 0; it109 < t109.n; it109++) { Val l_264 = t109.a[it109];
{ _ = J.Set(l_264, N.top, ref S[1161], J.Add(J.Get(b_262, N.gy, ref S[1159]), (Val)((J.N(J.Get(l_264, N.h, ref S[1160])) * e_263))));
_ = J.Set(l_264, N.bottom, ref S[1163], (J.N(J.Get(l_264, N.top, ref S[1162])) - 0.4d));
} } }
if ((J.Gn(b_262, N.life, ref S[1165]) < 1.5d)) { _ = J.Set(J.Get(J.Get(b_262, N.grp, ref S[1169]), N.rotation, ref S[1170]), N.z, ref S[1171], (Lib.Sin((J.Gn(b_262, N.life, ref S[1168]) * 30d)) * 0.01d));
}
if ((J.Gn(b_262, N.life, ref S[1173]) <= 0d)) { _ = J.M(self, N.endBloom, ref S[1174]);
}
}
{ double i_265 = (J.Len(J.Get(self, N.bolts, ref S[1175])) - 1d);
for (; (i_265 >= 0d); i_265--) { { Val b_266 = J.At(J.Get(self, N.bolts, ref S[1176]), i_265);
_ = J.Set(b_266, N.life, ref S[1178], (J.Gn(b_266, N.life, ref S[1177]) - J.N(dt_236)));
_ = J.M(J.Get(b_266, N.pos, ref S[1179]), N.addScaledVector, ref S[1180], J.Get(b_266, N.vel, ref S[1181]), dt_236);
_ = J.M(J.Get(J.Get(b_266, N.spr, ref S[1182]), N.position, ref S[1183]), N.copy, ref S[1184], J.Get(b_266, N.pos, ref S[1185]));
_ = J.M(J.Get(J.Get(b_266, N.spr, ref S[1186]), N.scale, ref S[1187]), N.setScalar, ref S[1188], (1.6d + (Lib.Random() * 0.5d)));
{ double k_269 = 0d;
for (; (k_269 < 2d); k_269++) { { _ = M_fx.spawn_19(J.Get(b_266, N.pos, ref S[1189]), J.O(L6, ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d)), J.O(L26, (J.T(k_269) ? 16765040d : 16742954d), 0.35d, 0.4d));
} } }
Val hit_267 = (J.T(J.Get(b_266, N.side, ref S[1190])) ? J.M(self, N.sideHit, ref S[1191], b_266) : J.M(self, N.fireAt, ref S[1192], J.Get(b_266, N.pos, ref S[1193]), 0.5d, 1d));
bool ground_268 = (J.Yn(J.Get(b_266, N.pos, ref S[1202]), ref S[1203]) < (M_world.groundAt_144(J.Xn(J.Get(b_266, N.pos, ref S[1204]), ref S[1205]), J.Zn(J.Get(b_266, N.pos, ref S[1206]), ref S[1207]), (J.Yn(J.Get(b_266, N.pos, ref S[1208]), ref S[1209]) + 3d)) + 0.1d));
if (((J.T(hit_267) || ground_268) || (J.Gn(b_266, N.life, ref S[1211]) <= 0d))) { _ = M_fx.burst_22(J.Get(b_266, N.pos, ref S[1212]), J.O(L2, 16d, 16752704d, 5d, 0.45d, 0.45d));
if (((!J.T(J.Get(b_266, N.side, ref S[1213])) && (J.T(hit_267) || ground_268)) && J.T((J.NN(out Val t111, J.Get(G_237, N.charms, ref S[1214])) ? J.M(t111, N.on, ref S[1215], "slag") : default(Val))))) { _ = J.M(self, N.fireAt, ref S[1216], J.Get(b_266, N.pos, ref S[1217]), 2.6d, 1d);
_ = M_fx.burst_22(J.Get(b_266, N.pos, ref S[1218]), J.O(L3, 40d, 16738848d, 9d, 0.6d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
}
_ = J.M(J.Get(G_237, N.scene, ref S[1219]), N.remove, ref S[1220], J.Get(b_266, N.spr, ref S[1221]));
_ = J.M(J.Get(self, N.bolts, ref S[1222]), N.splice, ref S[1223], i_265, 1d);
}
} } }
{ double i_270 = (J.Len(J.Get(self, N.pillars, ref S[1224])) - 1d);
for (; (i_270 >= 0d); i_270--) { { Val p_271 = J.At(J.Get(self, N.pillars, ref S[1225]), i_270);
if (J.T(J.Get(p_271, N.rising, ref S[1226]))) { _ = J.Set(p_271, N.top, ref S[1230], Lib.Min(J.N(J.Get(p_271, N.target, ref S[1227])), J.N(J.Add(J.Get(p_271, N.top, ref S[1228]), (Val)((J.N(J.Get(p_271, N.vy, ref S[1229])) * J.N(dt_236)))))));
if (J.Ge(J.Get(p_271, N.top, ref S[1233]), J.Get(p_271, N.target, ref S[1234]))) { _ = J.Set(p_271, N.rising, ref S[1235], false);
_ = J.Set(p_271, N.vy, ref S[1236], 0d);
if (J.Eq(J.Get(pl_238, N.standingOn, ref S[1237]), p_271)) { _ = J.Set(J.Get(pl_238, N.vel, ref S[1239]), N.y, ref S[1240], 10.5d);
_ = J.Set(pl_238, N.grounded, ref S[1241], false);
_ = J.Set(pl_238, N.standingOn, ref S[1242], Val.Null);
_ = J.Set(pl_238, N.launched, ref S[1243], true);
_ = J.Set(pl_238, N.coyote, ref S[1244], 0.12d);
}
}
}
_ = J.Set(p_271, N.life, ref S[1246], (J.Gn(p_271, N.life, ref S[1245]) - J.N(dt_236)));
if ((J.Gn(p_271, N.life, ref S[1248]) < 1d)) { _ = J.Set(J.Get(J.Get(p_271, N.mesh, ref S[1252]), N.position, ref S[1253]), N.x, ref S[1254], (J.Xn(p_271, ref S[1251]) + ((Lib.Random() - 0.5d) * 0.08d)));
}
if ((J.Gn(p_271, N.life, ref S[1256]) <= 0d)) { _ = J.Set(p_271, N.solid, ref S[1257], false);
_ = J.Set(p_271, N.top, ref S[1259], (J.N(J.Get(p_271, N.top, ref S[1258])) - (14d * J.N(dt_236))));
if ((J.N(J.Get(p_271, N.top, ref S[1262])) < (J.N(J.Get(p_271, N.@base, ref S[1263])) - 1d))) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1264], J.X(p_271, ref S[1265]), J.Add(J.Get(p_271, N.@base, ref S[1266]), (Val)(0.3d)), J.Z(p_271, ref S[1267])), J.O(L8, 18d, 14272936d, 4d, 0.6d, 0.5d, true));
_ = J.M(J.Get(G_237, N.scene, ref S[1268]), N.remove, ref S[1269], J.Get(p_271, N.mesh, ref S[1270]));
_ = J.M(J.Get(G_237, N.platforms, ref S[1271]), N.splice, ref S[1272], J.M(J.Get(G_237, N.platforms, ref S[1273]), N.indexOf, ref S[1274], p_271), 1d);
_ = J.M(J.Get(self, N.pillars, ref S[1275]), N.splice, ref S[1276], i_270, 1d);
continue;
}
}
_ = J.Set(J.Get(J.Get(p_271, N.mesh, ref S[1280]), N.position, ref S[1281]), N.y, ref S[1282], J.Get(p_271, N.top, ref S[1279]));
} } }
{ double i_272 = (J.Len(J.Get(self, N.stones, ref S[1283])) - 1d);
for (; (i_272 >= 0d); i_272--) { { Val s_273 = J.At(J.Get(self, N.stones, ref S[1284]), i_272);
_ = J.Set(s_273, N.life, ref S[1286], (J.Gn(s_273, N.life, ref S[1285]) - J.N(dt_236)));
if (J.Eq(J.Get(pl_238, N.standingOn, ref S[1287]), s_273)) { Val f_274 = J.M(pl_238, N.facing, ref S[1288]);
_ = J.Set(s_273, N.vx, ref S[1292], (J.Gn(s_273, N.vx, ref S[1289]) + (((J.Xn(f_274, ref S[1290]) * 8.5d) - J.Gn(s_273, N.vx, ref S[1291])) * Lib.Min(1d, (J.N(dt_236) * 2.5d)))));
_ = J.Set(s_273, N.vz, ref S[1296], (J.Gn(s_273, N.vz, ref S[1293]) + (((J.Zn(f_274, ref S[1294]) * 8.5d) - J.Gn(s_273, N.vz, ref S[1295])) * Lib.Min(1d, (J.N(dt_236) * 2.5d)))));
}
_ = J.Set(s_273, N.x, ref S[1299], (J.Xn(s_273, ref S[1297]) + (J.Gn(s_273, N.vx, ref S[1298]) * J.N(dt_236))));
_ = J.Set(s_273, N.z, ref S[1302], (J.Zn(s_273, ref S[1300]) + (J.Gn(s_273, N.vz, ref S[1301]) * J.N(dt_236))));
_ = J.Set(s_273, N.top, ref S[1305], J.Add(J.Get(s_273, N.top, ref S[1303]), (Val)((J.N(J.Get(s_273, N.vy, ref S[1304])) * J.N(dt_236)))));
_ = J.Set(s_273, N.bottom, ref S[1307], (J.N(J.Get(s_273, N.top, ref S[1306])) - 1.2d));
_ = J.M(J.Get(J.Get(s_273, N.mesh, ref S[1308]), N.position, ref S[1309]), N.set, ref S[1310], J.X(s_273, ref S[1311]), J.Get(s_273, N.top, ref S[1312]), J.Z(s_273, ref S[1313]));
_ = J.Set(J.Tmp(out Val t115, J.Get(J.Get(s_273, N.mesh, ref S[1314]), N.rotation, ref S[1315])), N.y, ref S[1317], (J.Yn(t115, ref S[1316]) + (J.N(dt_236) * 0.8d)));
if ((Lib.Random() < (J.N(dt_236) * 30d))) { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1318], (J.Xn(s_273, ref S[1319]) + ((Lib.Random() - 0.5d) * 3d)), (J.N(J.Get(s_273, N.top, ref S[1320])) - 0.8d), (J.Zn(s_273, ref S[1321]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, (-2d), 0d), J.O(L26, 10481663d, 0.6d, 0.35d));
}
if ((J.Gn(s_273, N.life, ref S[1323]) < 1.2d)) { _ = J.Set(J.Tmp(out Val t116, J.Get(J.Get(s_273, N.mesh, ref S[1324]), N.position, ref S[1325])), N.x, ref S[1327], (J.Xn(t116, ref S[1326]) + ((Lib.Random() - 0.5d) * 0.1d)));
}
if ((J.Gn(s_273, N.life, ref S[1329]) <= 0d)) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1330], J.X(s_273, ref S[1331]), J.Get(s_273, N.top, ref S[1332]), J.Z(s_273, ref S[1333])), J.O(L2, 24d, 12572880d, 5d, 0.6d, 0.5d));
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = J.M(J.Get(G_237, N.scene, ref S[1334]), N.remove, ref S[1335], J.Get(s_273, N.mesh, ref S[1336]));
_ = J.M(J.Get(G_237, N.platforms, ref S[1337]), N.splice, ref S[1338], J.M(J.Get(G_237, N.platforms, ref S[1339]), N.indexOf, ref S[1340], s_273), 1d);
_ = J.M(J.Get(self, N.stones, ref S[1341]), N.splice, ref S[1342], i_272, 1d);
}
} } }
{ double i_275 = (J.Len(J.Get(self, N.whirls, ref S[1343])) - 1d);
for (; (i_275 >= 0d); i_275--) { { Val w_276 = J.At(J.Get(self, N.whirls, ref S[1344]), i_275);
_ = J.Set(w_276, N.life, ref S[1346], (J.Gn(w_276, N.life, ref S[1345]) - J.N(dt_236)));
_ = J.Set(w_276, N.t, ref S[1348], J.Add(J.Get(w_276, N.t, ref S[1347]), dt_236));
_ = J.Set(w_276, N.tick, ref S[1350], (J.N(J.Get(w_276, N.tick, ref S[1349])) - J.N(dt_236)));
_ = J.M(J.Get(w_276, N.pos, ref S[1351]), N.addScaledVector, ref S[1352], J.Get(w_276, N.drift, ref S[1353]), dt_236);
_ = J.M(J.Get(w_276, N.drift, ref S[1354]), N.multiplyScalar, ref S[1355], Lib.Max(0d, (1d - (J.N(dt_236) * 0.6d))));
double gy_277 = M_world.groundAt_144(J.Xn(J.Get(w_276, N.pos, ref S[1356]), ref S[1357]), J.Zn(J.Get(w_276, N.pos, ref S[1358]), ref S[1359]), (J.Yn(J.Get(w_276, N.pos, ref S[1360]), ref S[1361]) + 3d));
if ((gy_277 > (-100000000d))) { _ = J.Set(J.Get(w_276, N.pos, ref S[1363]), N.y, ref S[1364], gy_277);
}
double str_278 = Lib.Min(Lib.Min(1d, J.Gn(w_276, N.life, ref S[1365])), (J.N(J.Get(w_276, N.t, ref S[1366])) * 3d));
{ double k_282 = 0d;
for (; (k_282 < 7d); k_282++) { { double h_283 = (Lib.Random() * 15d);
double a_284 = (((J.N(J.Get(w_276, N.t, ref S[1367])) * 9d) + (h_283 * 0.9d)) + k_282);
double r_285 = ((0.8d + (h_283 * 0.16d)) * str_278);
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1368], (J.Xn(J.Get(w_276, N.pos, ref S[1369]), ref S[1370]) + (Lib.Cos(a_284) * r_285)), (J.Yn(J.Get(w_276, N.pos, ref S[1371]), ref S[1372]) + h_283), (J.Zn(J.Get(w_276, N.pos, ref S[1373]), ref S[1374]) + (Lib.Sin(a_284) * r_285))), J.O(L6, ((-Lib.Sin(a_284)) * 5d), (6d + (Lib.Random() * 4d)), (Lib.Cos(a_284) * 5d)), J.O(L7, ((h_283 < 5d) ? 16738842d : ((Lib.Random() < 0.5d) ? 16760928d : 11071231d)), 0.6d, (0.75d * str_278), 0.8d));
} } }
double dx_279 = (J.Xn(J.Get(pl_238, N.pos, ref S[1375]), ref S[1376]) - J.Xn(J.Get(w_276, N.pos, ref S[1377]), ref S[1378]));
double dz_280 = (J.Zn(J.Get(pl_238, N.pos, ref S[1379]), ref S[1380]) - J.Zn(J.Get(w_276, N.pos, ref S[1381]), ref S[1382]));
double d_281 = Lib.Hypot(dx_279, dz_280);
if ((((d_281 < 3.4d) && (J.Yn(J.Get(pl_238, N.pos, ref S[1387]), ref S[1388]) > (J.Yn(J.Get(w_276, N.pos, ref S[1389]), ref S[1390]) - 1d))) && (J.Yn(J.Get(pl_238, N.pos, ref S[1395]), ref S[1396]) < (J.Yn(J.Get(w_276, N.pos, ref S[1397]), ref S[1398]) + 15d)))) { _ = J.Set(pl_238, N.lift, ref S[1400], Lib.Max(J.N(J.Get(pl_238, N.lift, ref S[1399])), (14d * str_278)));
if (J.T(J.Get(pl_238, N.grounded, ref S[1401]))) { _ = J.Set(J.Get(pl_238, N.vel, ref S[1403]), N.y, ref S[1404], 9d);
_ = J.Set(pl_238, N.grounded, ref S[1405], false);
}
_ = J.Set(pl_238, N.launched, ref S[1406], true);
}
if ((J.N(J.Get(w_276, N.tick, ref S[1408])) <= 0d)) { _ = J.Set(w_276, N.tick, ref S[1409], 0.45d);
_ = J.M(self, N.fireAt, ref S[1410], J.M(v3_13, N.set, ref S[1411], J.X(J.Get(w_276, N.pos, ref S[1412]), ref S[1413]), (J.Yn(J.Get(w_276, N.pos, ref S[1414]), ref S[1415]) + 1.5d), J.Z(J.Get(w_276, N.pos, ref S[1416]), ref S[1417])), 3.2d, 1d);
{ Arr t119 = J.It(J.Get(G_237, N.gloomlings, ref S[1418])); for (int it119 = 0; it119 < t119.n; it119++) { Val g_286 = t119.a[it119];
{ if ((J.T(J.Get(g_286, N.dead, ref S[1419])) || J.T(J.Get(g_286, N.air, ref S[1420])))) { continue;
}
double gx_287 = (J.Xn(J.Get(w_276, N.pos, ref S[1421]), ref S[1422]) - J.Xn(J.Get(g_286, N.pos, ref S[1423]), ref S[1424]));
double gz_288 = (J.Zn(J.Get(w_276, N.pos, ref S[1425]), ref S[1426]) - J.Zn(J.Get(g_286, N.pos, ref S[1427]), ref S[1428]));
double gd_289 = Lib.Hypot(gx_287, gz_288);
if (((gd_289 < 9d) && (gd_289 > 0.5d))) { _ = J.Set(J.Tmp(out Val t120, J.Get(g_286, N.pos, ref S[1429])), N.x, ref S[1431], (J.Xn(t120, ref S[1430]) + ((gx_287 / gd_289) * 0.9d)));
_ = J.Set(J.Tmp(out Val t121, J.Get(g_286, N.pos, ref S[1432])), N.z, ref S[1434], (J.Zn(t121, ref S[1433]) + ((gz_288 / gd_289) * 0.9d)));
}
} } }
}
if ((J.Gn(w_276, N.life, ref S[1436]) <= 0d)) { _ = J.M(J.Get(self, N.whirls, ref S[1437]), N.splice, ref S[1438], i_275, 1d);
}
} } }
{ double i_290 = (J.Len(J.Get(self, N.meteors, ref S[1439])) - 1d);
for (; (i_290 >= 0d); i_290--) { { Val m_291 = J.At(J.Get(self, N.meteors, ref S[1440]), i_290);
_ = J.Set(m_291, N.life, ref S[1442], (J.Gn(m_291, N.life, ref S[1441]) - J.N(dt_236)));
{ Val best_294 = Val.Null;
double bd_295 = 12d;
{ Arr t122 = J.It(J.Get(G_237, N.gloomlings, ref S[1443])); for (int it122 = 0; it122 < t122.n; it122++) { Val g_296 = t122.a[it122];
{ if ((J.T(J.Get(g_296, N.dead, ref S[1444])) || J.T(J.M(J.Get(m_291, N.hit, ref S[1445]), N.has, ref S[1446], g_296)))) { continue;
}
double dx_297 = (J.Xn(J.Get(g_296, N.pos, ref S[1447]), ref S[1448]) - J.Xn(J.Get(m_291, N.pos, ref S[1449]), ref S[1450]));
double dz_298 = (J.Zn(J.Get(g_296, N.pos, ref S[1451]), ref S[1452]) - J.Zn(J.Get(m_291, N.pos, ref S[1453]), ref S[1454]));
double d_299 = Lib.Hypot(dx_297, dz_298);
if (((d_299 < bd_295) && (((dx_297 * J.Xn(J.Get(m_291, N.dir, ref S[1459]), ref S[1460])) + (dz_298 * J.Zn(J.Get(m_291, N.dir, ref S[1461]), ref S[1462]))) > 0d))) { _ = (bd_295 = d_299);
_ = (best_294 = g_296);
}
} } }
if (J.T(best_294)) { double dx_300 = (J.Xn(J.Get(best_294, N.pos, ref S[1463]), ref S[1464]) - J.Xn(J.Get(m_291, N.pos, ref S[1465]), ref S[1466]));
double dz_301 = (J.Zn(J.Get(best_294, N.pos, ref S[1467]), ref S[1468]) - J.Zn(J.Get(m_291, N.pos, ref S[1469]), ref S[1470]));
double d_302 = (J.T(out double t123, Lib.Hypot(dx_300, dz_301)) ? t123 : 1d);
_ = J.Set(J.Tmp(out Val t124, J.Get(m_291, N.dir, ref S[1471])), N.x, ref S[1475], (J.Xn(t124, ref S[1472]) + (((dx_300 / d_302) - J.Xn(J.Get(m_291, N.dir, ref S[1473]), ref S[1474])) * Lib.Min(1d, (J.N(dt_236) * 4d)))));
_ = J.Set(J.Tmp(out Val t125, J.Get(m_291, N.dir, ref S[1476])), N.z, ref S[1480], (J.Zn(t125, ref S[1477]) + (((dz_301 / d_302) - J.Zn(J.Get(m_291, N.dir, ref S[1478]), ref S[1479])) * Lib.Min(1d, (J.N(dt_236) * 4d)))));
double l_303 = (J.T(out double t126, Lib.Hypot(J.Xn(J.Get(m_291, N.dir, ref S[1481]), ref S[1482]), J.Zn(J.Get(m_291, N.dir, ref S[1483]), ref S[1484]))) ? t126 : 1d);
_ = J.Set(J.Tmp(out Val t127, J.Get(m_291, N.dir, ref S[1485])), N.x, ref S[1487], (J.Xn(t127, ref S[1486]) / l_303));
_ = J.Set(J.Tmp(out Val t128, J.Get(m_291, N.dir, ref S[1488])), N.z, ref S[1490], (J.Zn(t128, ref S[1489]) / l_303));
}
}
_ = J.Set(J.Tmp(out Val t129, J.Get(m_291, N.pos, ref S[1491])), N.x, ref S[1496], (J.Xn(t129, ref S[1492]) + ((J.Xn(J.Get(m_291, N.dir, ref S[1493]), ref S[1494]) * J.Gn(m_291, N.speed, ref S[1495])) * J.N(dt_236))));
_ = J.Set(J.Tmp(out Val t130, J.Get(m_291, N.pos, ref S[1497])), N.z, ref S[1502], (J.Zn(t130, ref S[1498]) + ((J.Zn(J.Get(m_291, N.dir, ref S[1499]), ref S[1500]) * J.Gn(m_291, N.speed, ref S[1501])) * J.N(dt_236))));
_ = J.Set(m_291, N.vy, ref S[1504], (J.N(J.Get(m_291, N.vy, ref S[1503])) - (30d * J.N(dt_236))));
_ = J.Set(J.Tmp(out Val t131, J.Get(m_291, N.pos, ref S[1505])), N.y, ref S[1508], (J.Yn(t131, ref S[1506]) + (J.N(J.Get(m_291, N.vy, ref S[1507])) * J.N(dt_236))));
double gy_292 = M_world.groundAt_144(J.Xn(J.Get(m_291, N.pos, ref S[1509]), ref S[1510]), J.Zn(J.Get(m_291, N.pos, ref S[1511]), ref S[1512]), (J.Yn(J.Get(m_291, N.pos, ref S[1513]), ref S[1514]) + 2d));
if (((gy_292 > (-100000000d)) && (J.Yn(J.Get(m_291, N.pos, ref S[1517]), ref S[1518]) < (gy_292 + 1.2d)))) { _ = J.Set(J.Get(m_291, N.pos, ref S[1520]), N.y, ref S[1521], (gy_292 + 1.2d));
if ((J.N(J.Get(m_291, N.vy, ref S[1523])) < (-6d))) { _ = J.Set(m_291, N.vy, ref S[1525], ((-J.N(J.Get(m_291, N.vy, ref S[1524]))) * 0.35d));
_ = J.M(G_237, N.shake, ref S[1526], 0.2d);
} else { _ = J.Set(m_291, N.vy, ref S[1527], 0d);
}
}
_ = J.M(J.Get(J.Get(m_291, N.mesh, ref S[1528]), N.position, ref S[1529]), N.copy, ref S[1530], J.Get(m_291, N.pos, ref S[1531]));
_ = J.M(J.Get(m_291, N.mesh, ref S[1532]), N.rotateOnWorldAxis, ref S[1533], J.M(v3_13, N.set, ref S[1534], J.Z(J.Get(m_291, N.dir, ref S[1535]), ref S[1536]), 0d, (-J.Xn(J.Get(m_291, N.dir, ref S[1537]), ref S[1538]))), ((J.Gn(m_291, N.speed, ref S[1539]) * J.N(dt_236)) / 1.25d));
{ double k_304 = 0d;
for (; (k_304 < 3d); k_304++) { { _ = M_fx.spawn_19(J.Get(m_291, N.pos, ref S[1540]), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (1d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L26, (J.T(k_304) ? 16742954d : 16765040d), 0.6d, 0.7d));
} } }
_ = J.M(self, N.fireAt, ref S[1541], J.Get(m_291, N.pos, ref S[1542]), 0.9d, 0d);
bool boom_293 = ((J.Gn(m_291, N.life, ref S[1544]) <= 0d) || (J.Yn(J.Get(m_291, N.pos, ref S[1547]), ref S[1548]) < (-30d)));
{ Arr t133 = J.It(J.Get(G_237, N.gloomlings, ref S[1549])); for (int it133 = 0; it133 < t133.n; it133++) { Val g_305 = t133.a[it133];
{ if ((((!J.T(J.Get(g_305, N.dead, ref S[1550])) && !J.T(J.M(J.Get(m_291, N.hit, ref S[1551]), N.has, ref S[1552], g_305))) && (Lib.Hypot((J.Xn(J.Get(g_305, N.pos, ref S[1561]), ref S[1562]) - J.Xn(J.Get(m_291, N.pos, ref S[1563]), ref S[1564])), (J.Zn(J.Get(g_305, N.pos, ref S[1565]), ref S[1566]) - J.Zn(J.Get(m_291, N.pos, ref S[1567]), ref S[1568]))) < 2.7d)) && (Math.Abs(((J.Yn(J.Get(g_305, N.pos, ref S[1573]), ref S[1574]) + 0.8d) - J.Yn(J.Get(m_291, N.pos, ref S[1575]), ref S[1576]))) < 4d))) { _ = J.M(J.Get(m_291, N.hit, ref S[1577]), N.add, ref S[1578], g_305);
_ = J.M(g_305, N.damage, ref S[1579], 3d, J.Get(m_291, N.pos, ref S[1580]), G_237, 14d, true);
}
} } }
if (boom_293) { _ = M_fx.burst_22(J.Get(m_291, N.pos, ref S[1581]), J.O(L2, 60d, 16747050d, 11d, 0.9d, 0.9d));
_ = M_fx.burst_22(J.Get(m_291, N.pos, ref S[1582]), J.O(L2, 30d, 16769162d, 6d, 0.6d, 0.6d));
_ = J.M(self, N.fireAt, ref S[1583], J.Get(m_291, N.pos, ref S[1584]), 5d, 3d, true);
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_237, N.shake, ref S[1585], 0.6d);
_ = M_input.rumble_8(1d, 1d, 300d);
_ = J.M(J.Get(G_237, N.scene, ref S[1586]), N.remove, ref S[1587], J.Get(m_291, N.mesh, ref S[1588]));
_ = J.M(J.Get(self, N.meteors, ref S[1589]), N.splice, ref S[1590], i_290, 1d);
}
} } }
return default(Val);
}
public static Val comboKey_17(Val a_26, Val b_27) { Val k_28 = (J.NN(out Val t134, J.GetK(comboKeys_16, a_26)) ? t134 : (Val)J.SetK(comboKeys_16, a_26, (Val)J.O0()));
return (J.NN(out Val t135, J.GetK(k_28, b_27)) ? t135 : (Val)J.SetK(k_28, b_27, J.M(J.M(J.A(a_26, b_27), N.sort, ref S[1591]), N.join, ref S[1592], "+")));
}
public static Val rockMat_20() => (J.NN(rockM_18) ? rockM_18 : (rockM_18 = M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L18, 9273208d)), false, false)));
public static Val turfMat_21() => (J.NN(turfM_19) ? turfM_19 : (turfM_19 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L27, 16777215d, true)))));
public static Val columnGeo_23(Val r_29, Val h_30) { string key_31 = ((J.S(r_29) + "|") + J.S(h_30));
if (J.T(J.GetK(colGeos_22, key_31))) { return J.GetK(colGeos_22, key_31);
}
Val H_32 = J.Add(h_30, (Val)(2d));
double rows_33 = Math.Ceiling((J.N(H_32) / 0.16d));
Val g_34 = (Val)new Three.CylinderGeometry(1d, 1d, H_32, 40d, rows_33);
Val p_35 = J.Get(J.Get(g_34, N.attributes, ref S[1593]), N.position, ref S[1594]);
_ = J.M(g_34, N.translate, ref S[1595], 0d, ((-J.N(H_32)) / 2d), 0d);
{ double i_36 = 0d;
for (; (i_36 < J.N(J.Get(p_35, N.count, ref S[1597]))); i_36++) { { double x_37 = J.N(J.M(p_35, N.getX, ref S[1598], i_36));
double y_38 = J.N(J.M(p_35, N.getY, ref S[1599], i_36));
double z_39 = J.N(J.M(p_35, N.getZ, ref S[1600], i_36));
double q_40 = Lib.Hypot(x_37, z_39);
if ((q_40 < 0.01d)) { continue;
}
double a_41 = Lib.Atan2(z_39, x_37);
double t_42 = ((-y_38) / J.N(H_32));
double led_43 = Lib.Sin(((y_38 * 3.1d) + (Lib.Sin(((a_41 * 2d) + 1d)) * 0.7d)));
double k_44 = (J.N(r_29) * (((((0.96d + (0.14d * t_42)) + (0.045d * Lib.Sin(((a_41 * 5d) + (y_38 * 0.35d))))) + (0.03d * Lib.Sin(((a_41 * 9d) - (y_38 * 0.8d))))) + (0.05d * Lib.Max((-0.4d), led_43))) - (0.05d * Lib.Max(0d, (1d + (y_38 * 4d))))));
_ = J.M(p_35, N.setXYZ, ref S[1601], i_36, (((x_37 / q_40) * k_44) * Lib.Min(1d, q_40)), y_38, (((z_39 / q_40) * k_44) * Lib.Min(1d, q_40)));
} } }
_ = J.M(g_34, N.computeVertexNormals, ref S[1602]);
return J.SetK(colGeos_22, key_31, g_34);
}
}
}
