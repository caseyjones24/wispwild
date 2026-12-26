// Written by unity/tools/translate from src/spells.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_spells {
static readonly Site[] S = new Site[1596];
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
static Arr kept195;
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
if ((J.T((J.NN(out Val t14, J.Get(G_86, N.balloon, ref S[123])) ? J.M(t14, N.cast, ref S[124], kind_85) : default(Val))) || J.T((J.NN(out Val t15, J.Get(G_86, N.boat, ref S[125])) ? J.M(t15, N.cast, ref S[126], kind_85) : default(Val))))) { if (J.NN(out Val t16, J.Get(G_86, N.bond, ref S[127]))) { _ = J.M(t16, N.gain, ref S[128], kind_85, 0.2d); }
return (Val)(true);
}
if (J.NN(out Val t17, J.Get(G_86, N.echo, ref S[129]))) { _ = J.M(t17, N.cast, ref S[130], kind_85); }
if (J.NN(out Val t18, J.Get(G_86, N.surf, ref S[131]))) { _ = J.M(t18, N.cast, ref S[132], kind_85); }
if ((((((J.Eq(kind_85, (Val)("tide")) && !J.T(J.Get(self, N.echoing, ref S[133]))) && J.T((J.NN(out Val t19, J.Get(G_86, N.charms, ref S[134])) ? J.M(t19, N.on, ref S[135], "maw") : default(Val)))) && !J.T(J.Get(pl_87, N.grounded, ref S[136]))) && !J.T(J.Get(pl_87, N.bubbleHop, ref S[137]))) && !J.T((J.NN(out Val t20, J.Get(G_86, N.ray, ref S[138])) ? J.Get(t20, N.riding, ref S[139]) : default(Val))))) { _ = J.Set(pl_87, N.bubbleHop, ref S[140], true);
_ = J.Set(J.Get(pl_87, N.vel, ref S[144]), N.y, ref S[145], Lib.Max(J.Yn(J.Get(pl_87, N.vel, ref S[142]), ref S[143]), 9.5d));
_ = J.Set(pl_87, N.gliding, ref S[146], false);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[147]), J.O(L2, 18d, 13169919d, 3d, 0.5d, 0.4d));
}
if (((!J.T(J.Get(self, N.echoing, ref S[148])) && J.T((J.NN(out Val t22, J.Get(G_86, N.charms, ref S[149])) ? J.M(t22, N.on, ref S[150], "kettle") : default(Val)))) && !J.T((J.NN(out Val t23, J.Get(G_86, N.ray, ref S[151])) ? J.Get(t23, N.riding, ref S[152]) : default(Val))))) { if (J.T(J.Get(pl_87, N.grounded, ref S[153]))) { _ = J.Set(pl_87, N.steamHop, ref S[154], false);
}
if (J.Eq(kind_85, (Val)("tide"))) { _ = J.Set(self, N.tideAt, ref S[156], J.Get(G_86, N.time, ref S[155]));
} else if (((J.Eq(kind_85, (Val)("ember")) && ((J.N(J.Get(G_86, N.time, ref S[159])) - J.N((J.NN(out Val t25, J.Get(self, N.tideAt, ref S[160])) ? t25 : (Val)((-9d))))) < 1.5d)) && !J.T(J.Get(pl_87, N.steamHop, ref S[161])))) { _ = J.Set(self, N.tideAt, ref S[162], (-9d));
_ = J.Set(pl_87, N.steamHop, ref S[164], !J.T(J.Get(pl_87, N.grounded, ref S[163])));
_ = J.Set(J.Get(pl_87, N.vel, ref S[168]), N.y, ref S[169], Lib.Max(J.Yn(J.Get(pl_87, N.vel, ref S[166]), ref S[167]), 15d));
_ = J.Set(pl_87, N.grounded, ref S[170], false);
_ = J.Set(pl_87, N.standingOn, ref S[171], Val.Null);
_ = J.Set(pl_87, N.gliding, ref S[172], false);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[173]), J.O(L3, 26d, 15790320d, 4d, 0.7d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("gust"), 1d);
}

}
bool evo_88 = !!J.T((J.NN(out Val t27, J.Get(J.Get(G_86, N.state, ref S[174]), N.evo, ref S[175])) ? J.GetK(t27, kind_85) : default(Val)));
Val bond_89(double n_90) => (J.T(out Val t28, (Val)(!J.T(J.Get(self, N.echoing, ref S[176])))) ? (J.NN(out Val t29, J.Get(G_86, N.bond, ref S[177])) ? J.M(t29, N.gain, ref S[178], kind_85, n_90) : default(Val)) : t28);
if (J.Eq(kind_85, (Val)("ember"))) { Val t_91 = J.M(self, N.aim, ref S[179], 34d, true);
_ = J.M(self, N.faceTo, ref S[180], t_91);
Val f_92 = J.M(pl_87, N.facing, ref S[181]);
Val from_93 = (Val)new Three.Vector3((J.Xn(J.Get(pl_87, N.pos, ref S[182]), ref S[183]) + (J.Xn(f_92, ref S[184]) * 0.9d)), (J.Yn(J.Get(pl_87, N.pos, ref S[185]), ref S[186]) + 1.35d), (J.Zn(J.Get(pl_87, N.pos, ref S[187]), ref S[188]) + (J.Zn(f_92, ref S[189]) * 0.9d)));
Val dir_94 = (J.T(t_91) ? J.M(J.M(J.M(t_91, N.clone, ref S[190]), N.sub, ref S[191], from_93), N.normalize, ref S[192]) : J.M((Val)new Three.Vector3(J.X(f_92, ref S[193]), 0.02d, J.Z(f_92, ref S[194])), N.normalize, ref S[195]));
Val spr_95 = M_fx.spellOrb_26((evo_88 ? 16765024d : 16752704d), (evo_88 ? 2.4d : 1.8d));
_ = J.M(J.Get(G_86, N.scene, ref S[196]), N.add, ref S[197], spr_95);
_ = J.M(J.Get(self, N.bolts, ref S[198]), N.push, ref S[199], J.O(L4, from_93, J.M(J.M(dir_94, N.clone, ref S[200]), N.multiplyScalar, ref S[201], 34d), 1.4d, spr_95));
if (evo_88) { { Arr t30 = (kept195 ??= J.It(J.A((-0.16d), 0.16d))); for (int it30 = 0; it30 < t30.n; it30++) { Val a_96 = t30.a[it30];
{ double c_97 = Lib.Cos(J.N(a_96));
double sn_98 = Lib.Sin(J.N(a_96));
Val d_99 = J.M((Val)new Three.Vector3(((J.Xn(dir_94, ref S[202]) * c_97) - (J.Zn(dir_94, ref S[203]) * sn_98)), J.Y(dir_94, ref S[204]), ((J.Xn(dir_94, ref S[205]) * sn_98) + (J.Zn(dir_94, ref S[206]) * c_97))), N.normalize, ref S[207]);
Val sp_100 = M_fx.spellOrb_26(16742954d, 1.3d);
_ = J.M(J.Get(G_86, N.scene, ref S[208]), N.add, ref S[209], sp_100);
_ = J.M(J.Get(self, N.bolts, ref S[210]), N.push, ref S[211], J.O(L5, J.M(from_93, N.clone, ref S[212]), J.M(d_99, N.multiplyScalar, ref S[213], 30d), 1.1d, sp_100, true));
} } }
}
if (J.T(t_91)) { _ = bond_89(1d);
}
_ = J.M(pl_87, N.oneShot, ref S[214], "Spellcast_Shoot", 0.3d, 2.2d);
_ = M_audio.sfx_20((Val)("ember"), 1d);
_ = M_input.rumble_8(0.2d, 0.4d, 60d);
} else if (J.Eq(kind_85, (Val)("gale"))) { if ((!J.T(J.Get(self, N.echoing, ref S[215])) && J.T((J.NN(out Val t31, J.Get(G_86, N.peal, ref S[216])) ? J.M(t31, N.fling, ref S[217]) : default(Val))))) { _ = J.M(pl_87, N.oneShot, ref S[218], "Spellcast_Shoot", 0.2d, 2d);
_ = bond_89(0.4d);
return (Val)(true);
}
double reach_101 = (evo_88 ? 15d : 11d);
Val t_102 = J.M(self, N.aim, ref S[219], reach_101, false);
_ = J.M(self, N.faceTo, ref S[220], t_102);
Val f_103 = J.M(J.M(pl_87, N.facing, ref S[221]), N.clone, ref S[222]);
_ = bond_89((J.T(t_102) ? 1d : 0.4d));
_ = J.M(pl_87, N.oneShot, ref S[223], "Spellcast_Shoot", 0.35d, 1.8d);
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_input.rumble_8(0.4d, 0.2d, 120d);
if (J.T((J.NN(out Val t32, J.Get(G_86, N.ray, ref S[224])) ? J.Get(t32, N.riding, ref S[225]) : default(Val)))) { _ = J.Set(J.Get(G_86, N.ray, ref S[227]), N.boost, ref S[228], (evo_88 ? 18d : 13d));
}
{ double i_105 = 0d;
for (; (i_105 < 46d); i_105++) { { double sp_106 = 0.5d;
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[229], (J.Xn(J.Get(pl_87, N.pos, ref S[230]), ref S[231]) + J.Xn(f_103, ref S[232])), ((J.Yn(J.Get(pl_87, N.pos, ref S[233]), ref S[234]) + 0.6d) + (Lib.Random() * 1.6d)), (J.Zn(J.Get(pl_87, N.pos, ref S[235]), ref S[236]) + J.Zn(f_103, ref S[237]))), J.O(L6, ((J.Xn(f_103, ref S[238]) + ((Lib.Random() - 0.5d) * sp_106)) * (14d + (Lib.Random() * 14d))), ((Lib.Random() - 0.3d) * 4d), ((J.Zn(f_103, ref S[239]) + ((Lib.Random() - 0.5d) * sp_106)) * (14d + (Lib.Random() * 14d)))), J.O(L7, (J.T((i_105 % 3d)) ? 9429247d : 15268863d), 0.55d, 0.45d, 2.5d));
} } }
{ Arr t34 = J.It(J.Get(G_86, N.gloomlings, ref S[240])); for (int it34 = 0; it34 < t34.n; it34++) { Val g_107 = t34.a[it34];
{ if (J.T(J.Get(g_107, N.dead, ref S[241]))) { continue;
}
double dx_108 = (J.Xn(J.Get(g_107, N.pos, ref S[242]), ref S[243]) - J.Xn(J.Get(pl_87, N.pos, ref S[244]), ref S[245]));
double dz_109 = (J.Zn(J.Get(g_107, N.pos, ref S[246]), ref S[247]) - J.Zn(J.Get(pl_87, N.pos, ref S[248]), ref S[249]));
double d_110 = Lib.Hypot(dx_108, dz_109);
if ((((d_110 < reach_101) && ((((dx_108 * J.Xn(f_103, ref S[252])) + (dz_109 * J.Zn(f_103, ref S[253]))) / (J.T(out double t36, d_110) ? t36 : 1d)) > 0.45d)) && (Math.Abs((J.Yn(J.Get(g_107, N.pos, ref S[258]), ref S[259]) - J.Yn(J.Get(pl_87, N.pos, ref S[260]), ref S[261]))) < 8d))) { if (((J.Gn(g_107, N.soak, ref S[263]) > 0d) && (J.N(J.Get(g_107, N.frozen, ref S[265])) <= 0d))) { _ = J.M(g_107, N.freeze, ref S[266], G_86);
} else if ((J.N(J.Get(g_107, N.frozen, ref S[268])) <= 0d)) { _ = J.M(J.Get(g_107, N.vel, ref S[269]), N.set, ref S[270], (J.Xn(f_103, ref S[271]) * 19d), 9d, (J.Zn(f_103, ref S[272]) * 19d));
_ = J.Set(g_107, N.air, ref S[273], true);
_ = J.Set(g_107, N.stun, ref S[275], Lib.Max(J.Gn(g_107, N.stun, ref S[274]), 1.5d));
_ = J.Set(g_107, N.hitT, ref S[276], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
}

}
} } }
{ Arr t37 = J.It(J.Get(self, N.whirls, ref S[277])); for (int it37 = 0; it37 < t37.n; it37++) { Val w_111 = t37.a[it37];
{ double dx_112 = (J.Xn(J.Get(w_111, N.pos, ref S[278]), ref S[279]) - J.Xn(J.Get(pl_87, N.pos, ref S[280]), ref S[281]));
double dz_113 = (J.Zn(J.Get(w_111, N.pos, ref S[282]), ref S[283]) - J.Zn(J.Get(pl_87, N.pos, ref S[284]), ref S[285]));
double d_114 = Lib.Hypot(dx_112, dz_113);
if (((d_114 < 12d) && ((((dx_112 * J.Xn(f_103, ref S[288])) + (dz_113 * J.Zn(f_103, ref S[289]))) / (J.T(out double t39, d_114) ? t39 : 1d)) > 0.4d))) { _ = J.M(J.Get(w_111, N.drift, ref S[290]), N.set, ref S[291], (J.Xn(f_103, ref S[292]) * 6d), 0d, (J.Zn(f_103, ref S[293]) * 6d));
}
} } }
{ Arr t40 = J.It(J.Get(self, N.meteors, ref S[294])); for (int it40 = 0; it40 < t40.n; it40++) { Val m_115 = t40.a[it40];
{ double dx_116 = (J.Xn(J.Get(m_115, N.pos, ref S[295]), ref S[296]) - J.Xn(J.Get(pl_87, N.pos, ref S[297]), ref S[298]));
double dz_117 = (J.Zn(J.Get(m_115, N.pos, ref S[299]), ref S[300]) - J.Zn(J.Get(pl_87, N.pos, ref S[301]), ref S[302]));
if ((Lib.Hypot(dx_116, dz_117) < 10d)) { _ = J.M(J.Get(m_115, N.dir, ref S[303]), N.set, ref S[304], J.X(f_103, ref S[305]), 0d, J.Z(f_103, ref S[306]));
_ = J.Set(m_115, N.speed, ref S[308], (J.Gn(m_115, N.speed, ref S[307]) + 6d));
}
} } }
Val wm_104 = J.Get(M_world.world_161, N.windmill, ref S[309]);
if ((J.T(wm_104) && (Lib.Hypot((J.Xn(J.Get(wm_104, N.position, ref S[318]), ref S[319]) - J.Xn(J.Get(pl_87, N.pos, ref S[320]), ref S[321])), (J.Zn(J.Get(wm_104, N.position, ref S[322]), ref S[323]) - J.Zn(J.Get(pl_87, N.pos, ref S[324]), ref S[325]))) < 20d))) { _ = J.M(G_86, N.spinWindmill, ref S[326]);
}
{ Arr t41 = J.It(J.Get(G_86, N.mills, ref S[327])); for (int it41 = 0; it41 < t41.n; it41++) { Val m_118 = t41.a[it41];
{ if ((Lib.Hypot((J.Xn(m_118, ref S[334]) - J.Xn(J.Get(pl_87, N.pos, ref S[335]), ref S[336])), (J.Zn(m_118, ref S[337]) - J.Zn(J.Get(pl_87, N.pos, ref S[338]), ref S[339]))) < 18d)) { _ = J.Set(m_118, N.spin, ref S[340], 16d);
_ = J.Set(J.Get(m_118, N.vent, ref S[342]), N.timer, ref S[343], 14d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
_ = J.M(G_86, N.hintOnce, ref S[344], "mill", "The windmill drives the vent beside it, but only while it spins. Hurry.", 7d);
}
} } }
_ = J.M(J.Get(G_86, N.quests, ref S[345]), N.gust, ref S[346], pl_87, f_103);
_ = J.M(J.Get(G_86, N.wonders, ref S[347]), N.gust, ref S[348], pl_87, f_103);
_ = J.M(J.Get(G_86, N.cisles, ref S[349]), N.gust, ref S[350], pl_87, f_103);
{ Arr t43 = J.It(J.Get(G_86, N.extras, ref S[351])); for (int it43 = 0; it43 < t43.n; it43++) { Val m_119 = t43.a[it43];
{ if (J.NN(out Val t44, J.Get(m_119, N.gust, ref S[352]))) { _ = J.CS(t44, m_119, pl_87, f_103); }
} } }
_ = J.M(J.Get(G_86, N.home, ref S[353]), N.gust, ref S[354], pl_87, f_103);
if (J.NN(out Val t45, J.Get(G_86, N.missions, ref S[355]))) { _ = J.M(t45, N.gust, ref S[356], pl_87, f_103); }
if ((!J.T(J.Get(pl_87, N.grounded, ref S[357])) && ((J.T(out double t47, J.N(J.Get(pl_87, N.gustJumped, ref S[359]))) ? t47 : 0d) < (evo_88 ? 2d : 1d)))) { _ = J.Set(pl_87, N.gustJumped, ref S[361], ((J.T(out double t48, J.N(J.Get(pl_87, N.gustJumped, ref S[360]))) ? t48 : 0d) + 1d));
_ = J.Set(J.Get(pl_87, N.vel, ref S[366]), N.y, ref S[367], Lib.Max(J.Yn(J.Get(pl_87, N.vel, ref S[363]), ref S[364]), (J.T(out double t50, J.Gn(G_86, N.hopV, ref S[365])) ? t50 : 10.5d)));
_ = J.Set(pl_87, N.launched, ref S[368], true);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[369]), J.O(L8, 14d, 13629183d, 5d, 0.4d, 0.4d, true));
}
} else if (J.Eq(kind_85, (Val)("terra"))) { Val t_120 = default(Val);
t_120 = J.M(self, N.aim, ref S[370], (J.Eq(J.Get(G_86, N.level, ref S[371]), (Val)("tee")) ? 13d : 8d), false);
double x_121 = J.Xn(J.Get(pl_87, N.pos, ref S[372]), ref S[373]);
double z_122 = J.Zn(J.Get(pl_87, N.pos, ref S[374]), ref S[375]);
bool under_123 = true;
if (J.T(t_120)) { _ = J.M(self, N.faceTo, ref S[376], t_120);
_ = (x_121 = J.Xn(t_120, ref S[377]));
_ = (z_122 = J.Zn(t_120, ref S[378]));
_ = (under_123 = false);
}
if ((J.T(t_120) && J.T(J.M(J.Get(G_86, N.extras, ref S[379]), N.some, ref S[380], J.F1((_8, m_125) => (J.NN(out Val t51, J.Get(m_125, N.terraAt, ref S[381])) ? J.CS(t51, m_125, t_120) : default(Val))))))) { _ = J.M(pl_87, N.oneShot, ref S[382], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_89(1d);
return (Val)(true);
}
if ((!J.T(t_120) && J.T(J.M(J.Get(G_86, N.extras, ref S[383]), N.some, ref S[384], J.F1((_9, m_126) => (J.NN(out Val t52, J.Get(m_126, N.terraHere, ref S[385])) ? J.CS(t52, m_126, J.Get(pl_87, N.pos, ref S[386])) : default(Val))))))) { _ = J.M(pl_87, N.oneShot, ref S[387], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_89(0.4d);
return (Val)(true);
}
double gy_124 = M_world.groundAt_137(x_121, z_122, (J.Yn(J.Get(pl_87, N.pos, ref S[388]), ref S[389]) + 0.5d));
if (((gy_124 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_87, N.pos, ref S[392]), ref S[393]) - gy_124) > 14d))) { _ = J.Set(J.Get(self, N.cd, ref S[395]), N.terra, ref S[396], 0.3d);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[397]), J.O(L2, 8d, 11985770d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.stone, ref S[398], x_121, gy_124, z_122);
_ = J.M(pl_87, N.oneShot, ref S[399], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_89((under_123 ? 0.4d : 1d));
if (!under_123) { { Arr t54 = J.It(J.Get(G_86, N.gloomlings, ref S[400])); for (int it54 = 0; it54 < t54.n; it54++) { Val g_127 = t54.a[it54];
{ if (((!J.T(J.Get(g_127, N.dead, ref S[401])) && (Lib.Hypot((J.Xn(J.Get(g_127, N.pos, ref S[406]), ref S[407]) - x_121), (J.Zn(J.Get(g_127, N.pos, ref S[408]), ref S[409]) - z_122)) < (evo_88 ? 3d : 2.4d))) && (Math.Abs((J.Yn(J.Get(g_127, N.pos, ref S[412]), ref S[413]) - gy_124)) < 3d))) { _ = J.M(g_127, N.damage, ref S[414], 2d, J.M(v3_13, N.set, ref S[415], x_121, 0d, z_122), G_86, 2d);
if (!J.T(J.Get(g_127, N.dead, ref S[416]))) { _ = J.M(J.Get(g_127, N.vel, ref S[417]), N.set, ref S[418], 0d, 15d, 0d);
_ = J.Set(g_127, N.air, ref S[419], true);
}
}
} } }
}
if (evo_88) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[420], x_121, (gy_124 + 0.3d), z_122), J.O(L8, 40d, 15007642d, 11d, 0.5d, 0.5d, true));
{ Arr t55 = J.It(J.Get(G_86, N.gloomlings, ref S[421])); for (int it55 = 0; it55 < t55.n; it55++) { Val g_128 = t55.a[it55];
{ if ((J.T(J.Get(g_128, N.dead, ref S[422])) || J.T(J.Get(g_128, N.boss, ref S[423])))) { continue;
}
double dx_129 = (J.Xn(J.Get(g_128, N.pos, ref S[424]), ref S[425]) - x_121);
double dz_130 = (J.Zn(J.Get(g_128, N.pos, ref S[426]), ref S[427]) - z_122);
double d_131 = Lib.Hypot(dx_129, dz_130);
if ((((d_131 >= (under_123 ? 0d : 3d)) && (d_131 < 6d)) && (Math.Abs((J.Yn(J.Get(g_128, N.pos, ref S[430]), ref S[431]) - gy_124)) < 3d))) { _ = J.M(g_128, N.damage, ref S[432], 1d, J.M(v3_13, N.set, ref S[433], x_121, 0d, z_122), G_86, 10d);
if (!J.T(J.Get(g_128, N.dead, ref S[434]))) { _ = J.Set(J.Get(g_128, N.vel, ref S[436]), N.y, ref S[437], 8d);
_ = J.Set(g_128, N.air, ref S[438], true);
_ = J.Set(g_128, N.stun, ref S[440], Lib.Max(J.Gn(g_128, N.stun, ref S[439]), 1d));
}
}
} } }
}
} else if (J.Eq(kind_85, (Val)("tide"))) { Val t_132 = J.M(self, N.aim, ref S[441], 26d, false, true);
_ = J.M(self, N.faceTo, ref S[442], t_132);
Val f_133 = J.M(pl_87, N.facing, ref S[443]);
Val from_134 = (Val)new Three.Vector3((J.Xn(J.Get(pl_87, N.pos, ref S[444]), ref S[445]) + (J.Xn(f_133, ref S[446]) * 0.8d)), (J.Yn(J.Get(pl_87, N.pos, ref S[447]), ref S[448]) + 1.5d), (J.Zn(J.Get(pl_87, N.pos, ref S[449]), ref S[450]) + (J.Zn(f_133, ref S[451]) * 0.8d)));
Val to_135 = (J.T(t_132) ? J.M(t_132, N.clone, ref S[452]) : (Val)new Three.Vector3((J.Xn(J.Get(pl_87, N.pos, ref S[453]), ref S[454]) + (J.Xn(f_133, ref S[455]) * 9d)), J.Y(J.Get(pl_87, N.pos, ref S[456]), ref S[457]), (J.Zn(J.Get(pl_87, N.pos, ref S[458]), ref S[459]) + (J.Zn(f_133, ref S[460]) * 9d))));
double dx_136 = (J.Xn(to_135, ref S[461]) - J.Xn(from_134, ref S[462]));
double dz_137 = (J.Zn(to_135, ref S[463]) - J.Zn(from_134, ref S[464]));
double T_138 = Lib.Max(0.4d, (Lib.Hypot(dx_136, dz_137) / 20d));
double gr_139 = 26d;
Val spr_140 = M_fx.spellOrb_26(6990079d, (evo_88 ? 2.2d : 1.6d));
_ = J.M(J.Get(G_86, N.scene, ref S[465]), N.add, ref S[466], spr_140);
if (J.T(t_132)) { _ = bond_89(1d);
}
_ = J.M(J.Get(self, N.splashes, ref S[467]), N.push, ref S[468], J.O(L9, from_134, (Val)new Three.Vector3((dx_136 / T_138), (((J.Yn(to_135, ref S[469]) - J.Yn(from_134, ref S[470])) + (((0.5d * gr_139) * T_138) * T_138)) / T_138), (dz_137 / T_138)), 3.5d, spr_140, (evo_88 ? 4d : 3d), (evo_88 ? 1d : 0d)));
_ = J.M(pl_87, N.oneShot, ref S[471], "Throw", 0.35d, 2d);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = M_input.rumble_8(0.2d, 0.3d, 60d);
}



return (Val)(true);
}
public static Val Spells_24_waterAt(Val self, Val pos_141, Val r_142) { Val G_143 = J.Get(self, N.G, ref S[472]);
bool hit_144 = false;
bool near_145(Val q_146, Val rr_147, double dy_148) => ((Lib.Hypot((J.Xn(q_146, ref S[477]) - J.Xn(pos_141, ref S[478])), (J.Zn(q_146, ref S[479]) - J.Zn(pos_141, ref S[480]))) < J.N(rr_147)) && (Math.Abs((J.Yn(q_146, ref S[483]) - J.Yn(pos_141, ref S[484]))) < dy_148));
{ Arr t57 = J.It(J.Get(G_143, N.wells, ref S[485])); for (int it57 = 0; it57 < t57.n; it57++) { Val sp_149 = t57.a[it57];
{ if ((!J.T(J.Get(sp_149, N.lit, ref S[486])) && near_145(J.Get(sp_149, N.pos, ref S[487]), r_142, 5d))) { _ = J.M(sp_149, N.wake, ref S[488], G_143);
_ = (hit_144 = true);
}
} } }
{ Arr t58 = J.It(J.Get(G_143, N.seeds, ref S[489])); for (int it58 = 0; it58 < t58.n; it58++) { Val sd_150 = t58.a[it58];
{ if ((!J.T(J.Get(sd_150, N.grown, ref S[490])) && near_145(J.Get(sd_150, N.pos, ref S[491]), r_142, 5d))) { _ = J.M(sd_150, N.grow, ref S[492], G_143);
_ = (hit_144 = true);
}
} } }
{ Arr t59 = J.It(J.Get(G_143, N.brambles, ref S[493])); for (int it59 = 0; it59 < t59.n; it59++) { Val b_151 = t59.a[it59];
{ if ((near_145(J.Get(b_151, N.pos, ref S[494]), J.Add(r_142, (Val)(1d)), 5d) && J.T(J.M(b_151, N.douse, ref S[495])))) { _ = (hit_144 = true);
}
} } }
{ Arr t60 = J.It(J.Get(G_143, N.gloomlings, ref S[496])); for (int it60 = 0; it60 < t60.n; it60++) { Val g_152 = t60.a[it60];
{ if ((!J.T(J.Get(g_152, N.dead, ref S[497])) && near_145(J.Get(g_152, N.pos, ref S[498]), J.Add(r_142, (Val)(0.6d)), 5d))) { _ = J.Set(g_152, N.soak, ref S[499], 5d);
_ = J.Set(g_152, N.hitT, ref S[500], 0.2d);
_ = (hit_144 = true);
if ((J.T((J.NN(out Val t61, J.Get(G_143, N.charms, ref S[501])) ? J.M(t61, N.on, ref S[502], "rime") : default(Val))) && !(J.N(J.Get(g_152, N.frozen, ref S[504])) > 0d))) { _ = J.M(g_152, N.freeze, ref S[505], G_143);
}
}
} } }
if (J.T(J.M(J.Get(G_143, N.quests, ref S[506]), N.waterAt, ref S[507], pos_141, r_142))) { _ = (hit_144 = true);
}
if (J.T(J.M(J.Get(G_143, N.wonders, ref S[508]), N.waterAt, ref S[509], pos_141, r_142))) { _ = (hit_144 = true);
}
if (J.T(J.M(J.Get(G_143, N.cinder, ref S[510]), N.waterAt, ref S[511], pos_141, r_142))) { _ = (hit_144 = true);
}
if (J.T(J.M(J.Get(G_143, N.cisles, ref S[512]), N.waterAt, ref S[513], pos_141, r_142))) { _ = (hit_144 = true);
}
{ Arr t62 = J.It(J.Get(G_143, N.extras, ref S[514])); for (int it62 = 0; it62 < t62.n; it62++) { Val m_153 = t62.a[it62];
{ if (J.T(J.M(m_153, N.waterAt, ref S[515], pos_141, r_142))) { _ = (hit_144 = true);
}
} } }
if (J.T(J.M(J.Get(G_143, N.home, ref S[516]), N.waterAt, ref S[517], pos_141, r_142))) { _ = (hit_144 = true);
}
{ Arr t63 = J.It(J.Get(self, N.whirls, ref S[518])); for (int it63 = 0; it63 < t63.n; it63++) { Val w_154 = t63.a[it63];
{ if (near_145(J.Get(w_154, N.pos, ref S[519]), J.Add(r_142, (Val)(2d)), 16d)) { _ = J.Set(w_154, N.life, ref S[521], Lib.Min(J.Gn(w_154, N.life, ref S[520]), 0.05d));
_ = M_fx.burst_22(J.M(J.M(J.Get(w_154, N.pos, ref S[522]), N.clone, ref S[523]), N.setY, ref S[524], (J.Yn(J.Get(w_154, N.pos, ref S[525]), ref S[526]) + 2d)), J.O(L3, 50d, 15267071d, 7d, 1.2d, 0.9d, 4d));
_ = (hit_144 = true);
}
} } }
return (Val)(hit_144);
}
public static Val Spells_24_stone(Val self, Val x_155, Val gy_156, Val z_157) { Val G_158 = J.Get(self, N.G, ref S[527]);
bool evo_159 = !!J.T((J.NN(out Val t64, J.Get(J.Get(G_158, N.state, ref S[528]), N.evo, ref S[529])) ? J.Get(t64, N.terra, ref S[530]) : default(Val)));
_ = J.MN(self, N.raisePillar, ref S[531], J.L(x_155, gy_156, z_157, 4.7d, (evo_159 ? 2.3d : 1.75d), ((evo_159 ? 16d : 11d) * (J.T((J.NN(out Val t65, J.Get(G_158, N.charms, ref S[532])) ? J.M(t65, N.on, ref S[533], "acorn") : default(Val))) ? 2d : 1d)), ((evo_159 ? 4d : 3d) + (J.T((J.NN(out Val t66, J.Get(G_158, N.charms, ref S[534])) ? J.M(t66, N.on, ref S[535], "mill") : default(Val))) ? 1d : 0d))));
return default(Val);
}
public static Val Spells_24_raisePillar(Val self, Val[] v13) { Val x_160 = J.Arg(v13, 0);
Val gy_161 = J.Arg(v13, 1);
Val z_162 = J.Arg(v13, 2);
Val h_163 = J.Arg(v13, 3);
Val r_164 = J.Arg(v13, 4);
Val life_165 = J.Arg(v13, 5);
Val max_166 = J.Def(J.Arg(v13, 6)) ? J.Arg(v13, 6) : (Val)(3d);
Val G_167 = J.Get(self, N.G, ref S[536]);
Val up_168 = J.M(J.Get(self, N.pillars, ref S[537]), N.filter, ref S[538], J.F1((_14, p_173) => (Val)((J.Gn(p_173, N.life, ref S[540]) > 0d))));
if ((J.Len(up_168) >= J.N(max_166))) { _ = J.Set(J.At(up_168, 0d), N.life, ref S[542], Lib.Min(J.Gn(J.At(up_168, 0d), N.life, ref S[541]), 0.01d));
}
Val geo_169 = columnGeo_22(r_164, h_163);
Val mesh_170 = (Val)new Three.Mesh(geo_169, rockMat_19());
_ = J.Set(mesh_170, N.castShadow, ref S[543], true);
_ = J.Set(mesh_170, N.receiveShadow, ref S[544], true);
_ = J.Set(J.Get(mesh_170, N.rotation, ref S[546]), N.y, ref S[547], (Lib.Random() * 6d));
_ = J.M(J.Get(mesh_170, N.position, ref S[548]), N.set, ref S[549], x_160, gy_161, z_162);
_ = J.M(J.Get(G_167, N.scene, ref S[550]), N.add, ref S[551], mesh_170);
Val cap_171 = (Val)new Three.Mesh(turfGeo_23, turfMat_20());
_ = J.M(J.Get(cap_171, N.scale, ref S[552]), N.set, ref S[553], r_164, 1d, r_164);
_ = J.M(mesh_170, N.add, ref S[554], cap_171);
Val p_172 = J.O(L10, x_160, z_162, r_164, gy_161, gy_161, J.Add(gy_161, h_163), (J.N(h_163) / 0.32d), true, (J.N(gy_161) - 1d), life_165, mesh_170, true);
_ = J.M(J.Get(G_167, N.platforms, ref S[555]), N.push, ref S[556], p_172);
_ = J.M(J.Get(self, N.pillars, ref S[557]), N.push, ref S[558], p_172);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_input.rumble_8(0.8d, 0.3d, 260d);
_ = J.M(G_167, N.shake, ref S[559], 0.3d);
_ = M_fx.burst_22(J.M(v3_13, N.set, ref S[560], x_160, J.Add(gy_161, (Val)(0.2d)), z_162), J.O(L11, 26d, 14272936d, 5d, 0.7d, 0.5d, true, 1d));
return p_172;
}
public static Val Spells_24_combo(Val self, Val a_174, Val b_175) { if ((J.N(J.Get(J.Get(self, N.cd, ref S[563]), N.combo, ref S[564])) > 0d)) { return (Val)(false);
}
Val G_176 = J.Get(self, N.G, ref S[565]);
Val pl_177 = J.Get(G_176, N.player, ref S[566]);
Val key_178 = comboKey_16(a_174, b_175);
Val f_179 = J.M(J.M(pl_177, N.facing, ref S[567]), N.clone, ref S[568]);
_ = J.Set(J.Get(self, N.cd, ref S[571]), N.combo, ref S[572], J.Get(COOLDOWN_15, N.combo, ref S[570]));
_ = J.Set(J.GetK(J.Get(G_176, N.wisps, ref S[574]), a_174), N.pulse, ref S[575], 1d);
_ = J.Set(J.GetK(J.Get(G_176, N.wisps, ref S[577]), b_175), N.pulse, ref S[578], 1d);
_ = M_audio.sfx_20((Val)("combo"), 1d);
_ = M_input.rumble_8(0.7d, 0.7d, 260d);
_ = J.M(pl_177, N.oneShot, ref S[579], "Spellcast_Long", 0.5d, 2.2d);
if (J.Eq(key_178, (Val)("ember+gale"))) { Val t_180 = J.M(self, N.aim, ref S[580], 16d, true);
_ = J.M(self, N.faceTo, ref S[581], t_180);
double x_181 = (J.T(t_180) ? J.Xn(t_180, ref S[582]) : (J.Xn(J.Get(pl_177, N.pos, ref S[583]), ref S[584]) + (J.Xn(f_179, ref S[585]) * 6d)));
double z_182 = (J.T(t_180) ? J.Zn(t_180, ref S[586]) : (J.Zn(J.Get(pl_177, N.pos, ref S[587]), ref S[588]) + (J.Zn(f_179, ref S[589]) * 6d)));
double gy_183 = M_world.groundAt_137(x_181, z_182, (J.Yn(J.Get(pl_177, N.pos, ref S[590]), ref S[591]) + 3d));
if ((gy_183 == (-double.PositiveInfinity))) { _ = (gy_183 = (J.Yn(J.Get(pl_177, N.pos, ref S[592]), ref S[593]) - 1d));
}
_ = J.M(J.Get(self, N.whirls, ref S[594]), N.push, ref S[595], J.O(L12, (Val)new Three.Vector3(x_181, gy_183, z_182), 7.5d, 0d, 0d, (Val)new Three.Vector3()));
} else if (J.Eq(key_178, (Val)("gale+terra"))) { { Arr t72 = J.It(J.Get(self, N.stones, ref S[596])); for (int it72 = 0; it72 < t72.n; it72++) { Val s_188 = t72.a[it72];
{ _ = J.Set(s_188, N.life, ref S[598], Lib.Min(J.Gn(s_188, N.life, ref S[597]), 0.01d));
} } }
Val geo_184 = (Val)new Three.CylinderGeometry(2.3d, 1.2d, 0.9d, 8d);
_ = J.M(geo_184, N.translate, ref S[599], 0d, (-0.45d), 0d);
Val mesh_185 = (Val)new Three.Mesh(geo_184, rockMat_19());
_ = J.Set(mesh_185, N.castShadow, ref S[600], true);
_ = J.M(J.Get(mesh_185, N.position, ref S[601]), N.set, ref S[602], J.X(J.Get(pl_177, N.pos, ref S[603]), ref S[604]), (J.Yn(J.Get(pl_177, N.pos, ref S[605]), ref S[606]) - 0.05d), J.Z(J.Get(pl_177, N.pos, ref S[607]), ref S[608]));
_ = J.M(J.Get(G_176, N.scene, ref S[609]), N.add, ref S[610], mesh_185);
Val glow_186 = M_fx.glowSprite_24((Val)(8382207d), 6d, 0.6d);
_ = J.Set(J.Get(glow_186, N.position, ref S[612]), N.y, ref S[613], (-1d));
_ = J.M(mesh_185, N.add, ref S[614], glow_186);
Val s_187 = J.O(L13, J.X(J.Get(pl_177, N.pos, ref S[615]), ref S[616]), J.Z(J.Get(pl_177, N.pos, ref S[617]), ref S[618]), 2.3d, (J.Yn(J.Get(pl_177, N.pos, ref S[619]), ref S[620]) - 0.05d), (J.Yn(J.Get(pl_177, N.pos, ref S[621]), ref S[622]) - 1.2d), (J.Xn(f_179, ref S[623]) * 8.5d), (J.Zn(f_179, ref S[624]) * 8.5d), 2.4d, true, 6.5d, mesh_185);
_ = J.M(J.Get(G_176, N.platforms, ref S[625]), N.push, ref S[626], s_187);
_ = J.M(J.Get(self, N.stones, ref S[627]), N.push, ref S[628], s_187);
_ = J.Set(J.Get(pl_177, N.vel, ref S[630]), N.y, ref S[631], 0d);
} else if (J.Eq(key_178, (Val)("ember+terra"))) { Val mesh_189 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.25d, 0d), M_shaders.shiny_9(J.O(L14, 3811878d, 16734746d, 1.3d, true, 0.8d)));
_ = J.Set(mesh_189, N.castShadow, ref S[632], true);
_ = J.M(J.Get(G_176, N.scene, ref S[633]), N.add, ref S[634], mesh_189);
Val glow_190 = M_fx.glowSprite_24((Val)(16742954d), 7d, 0.6d);
_ = J.M(mesh_189, N.add, ref S[635], glow_190);
_ = J.M(J.Get(self, N.meteors, ref S[636]), N.push, ref S[637], J.O(L15, (Val)new Three.Vector3((J.Xn(J.Get(pl_177, N.pos, ref S[638]), ref S[639]) + (J.Xn(f_179, ref S[640]) * 2d)), (J.Yn(J.Get(pl_177, N.pos, ref S[641]), ref S[642]) + 1.4d), (J.Zn(J.Get(pl_177, N.pos, ref S[643]), ref S[644]) + (J.Zn(f_179, ref S[645]) * 2d))), J.M(f_179, N.clone, ref S[646]), 15d, 3d, 3.4d, mesh_189, Lib.New_Set()));
} else if (J.Eq(key_178, (Val)("ember+tide"))) { Val base_191 = J.M(J.Get(pl_177, N.pos, ref S[647]), N.clone, ref S[648]);
_ = J.Set(J.Get(pl_177, N.vel, ref S[650]), N.y, ref S[651], 26d);
_ = J.Set(pl_177, N.grounded, ref S[652], false);
_ = J.Set(pl_177, N.standingOn, ref S[653], Val.Null);
_ = J.Set(pl_177, N.launched, ref S[654], true);
_ = J.Set(pl_177, N.airT, ref S[655], 0.2d);
_ = J.Set(pl_177, N.coyote, ref S[656], 0d);
_ = J.M(J.Get(self, N.geysers, ref S[657]), N.push, ref S[658], J.O(L16, base_191, 0d));
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(G_176, N.shake, ref S[659], 0.5d);
_ = J.M(self, N.waterAt, ref S[660], base_191, 4d);
{ Arr t76 = J.It(J.Get(G_176, N.gloomlings, ref S[661])); for (int it76 = 0; it76 < t76.n; it76++) { Val g_192 = t76.a[it76];
{ if ((!J.T(J.Get(g_192, N.dead, ref S[662])) && (J.N(J.M(J.Get(g_192, N.pos, ref S[665]), N.distanceTo, ref S[666], base_191)) < 6.5d))) { _ = J.M(g_192, N.damage, ref S[667], 1d, base_191, G_176, 7d);
if (!J.T(J.Get(g_192, N.dead, ref S[668]))) { _ = J.Set(J.Get(g_192, N.vel, ref S[670]), N.y, ref S[671], 14d);
_ = J.Set(g_192, N.air, ref S[672], true);
_ = J.Set(g_192, N.soak, ref S[673], 5d);
}
}
} } }
} else if (J.Eq(key_178, (Val)("gale+tide"))) { _ = J.Set(self, N.frost, ref S[676], J.O(L17, 6d, (J.Yn(J.Get(pl_177, N.pos, ref S[674]), ref S[675]) - 0.02d), 1000000000d, 1000000000d));
if (!J.T(J.Get(pl_177, N.grounded, ref S[677]))) { _ = J.Set(J.Get(pl_177, N.vel, ref S[681]), N.y, ref S[682], Lib.Max(J.Yn(J.Get(pl_177, N.vel, ref S[679]), ref S[680]), 0d));
}
_ = M_audio.sfx_20((Val)("ice"), 1d);
} else if (J.Eq(key_178, (Val)("terra+tide"))) { double bx_193 = (J.Xn(J.Get(pl_177, N.pos, ref S[683]), ref S[684]) + (J.Xn(f_179, ref S[685]) * 2.6d));
double bz_194 = (J.Zn(J.Get(pl_177, N.pos, ref S[686]), ref S[687]) + (J.Zn(f_179, ref S[688]) * 2.6d));
double gy_195 = M_world.groundAt_137(bx_193, bz_194, (J.Yn(J.Get(pl_177, N.pos, ref S[689]), ref S[690]) + 1.5d));
if (((gy_195 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_177, N.pos, ref S[693]), ref S[694]) - gy_195) > 12d))) { _ = J.Set(J.Get(self, N.cd, ref S[696]), N.combo, ref S[697], 0.4d);
_ = M_fx.burst_22(J.Get(pl_177, N.pos, ref S[698]), J.O(L2, 10d, 10217594d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.endBloom, ref S[699]);
Val grp_196 = (Val)new Three.Group();
_ = J.M(J.Get(grp_196, N.position, ref S[700]), N.set, ref S[701], bx_193, gy_195, bz_194);
double H_197 = 12.6d;
Val sg_198 = (Val)new Three.CylinderGeometry(0.3d, 0.55d, H_197, 7d);
_ = J.M(sg_198, N.translate, ref S[702], 0d, (H_197 / 2d), 0d);
Val stalk_199 = (Val)new Three.Mesh(sg_198, (Val)new Three.MeshLambertMaterial(J.O(L18, 5221962d)));
_ = J.Set(stalk_199, N.castShadow, ref S[703], true);
_ = J.M(grp_196, N.add, ref S[704], stalk_199);
Val top_200 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.9d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L19, 16752324d, 5579315d, true)));
_ = J.Set(J.Get(top_200, N.position, ref S[706]), N.y, ref S[707], (H_197 + 0.5d));
_ = J.M(grp_196, N.add, ref S[708], top_200);
Val leafGeo_201 = (Val)new Three.CylinderGeometry(1.6d, 1.1d, 0.3d, 8d);
Val leafMat_202 = (Val)new Three.MeshLambertMaterial(J.O(L20, 8313175d, true));
Val leaves_203 = J.A();
double a0_204 = Lib.Atan2((J.Zn(J.Get(pl_177, N.pos, ref S[709]), ref S[710]) - bz_194), (J.Xn(J.Get(pl_177, N.pos, ref S[711]), ref S[712]) - bx_193));
{ double i_205 = 0d;
for (; (i_205 < 5d); i_205++) { { double a_206 = (a0_204 + (i_205 * 1.75d));
double h_207 = (2.3d * (i_205 + 1d));
Val m_208 = (Val)new Three.Mesh(leafGeo_201, leafMat_202);
_ = J.Set(m_208, N.castShadow, ref S[713], true);
_ = J.Set(m_208, N.receiveShadow, ref S[714], true);
_ = J.M(J.Get(m_208, N.position, ref S[715]), N.set, ref S[716], (Lib.Cos(a_206) * 2.3d), (h_207 - 0.15d), (Lib.Sin(a_206) * 2.3d));
_ = J.M(grp_196, N.add, ref S[717], m_208);
Val pf_209 = J.O(L21, (bx_193 + (Lib.Cos(a_206) * 2.3d)), (bz_194 + (Lib.Sin(a_206) * 2.3d)), 1.6d, gy_195, (gy_195 - 0.4d), true, h_207);
_ = J.M(J.Get(G_176, N.platforms, ref S[718]), N.push, ref S[719], pf_209);
_ = J.M(leaves_203, N.push, ref S[720], pf_209);
} } }
_ = J.Set(J.Get(grp_196, N.scale, ref S[722]), N.y, ref S[723], 0.01d);
_ = J.M(J.Get(G_176, N.scene, ref S[724]), N.add, ref S[725], grp_196);
_ = J.Set(self, N.bloom, ref S[726], J.O(L22, grp_196, leaves_203, gy_195, 0d, 24d));
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
_ = J.M(self, N.waterAt, ref S[727], (Val)new Three.Vector3(bx_193, gy_195, bz_194), 3d);
}





return (Val)(true);
}
public static Val Spells_24_endBloom(Val self) { Val b_210 = J.Get(self, N.bloom, ref S[728]);
if (!J.T(b_210)) { return default(Val);
}
Val G_211 = J.Get(self, N.G, ref S[729]);
{ Arr t82 = J.It(J.Get(b_210, N.leaves, ref S[730])); for (int it82 = 0; it82 < t82.n; it82++) { Val l_212 = t82.a[it82];
{ double i_213 = J.N(J.M(J.Get(G_211, N.platforms, ref S[731]), N.indexOf, ref S[732], l_212));
if ((i_213 >= 0d)) { _ = J.M(J.Get(G_211, N.platforms, ref S[733]), N.splice, ref S[734], i_213, 1d);
}
} } }
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(b_210, N.grp, ref S[735]), N.position, ref S[736]), N.clone, ref S[737]), N.setY, ref S[738], J.Add(J.Get(b_210, N.gy, ref S[739]), (Val)(6d))), J.O(L2, 40d, 10217594d, 6d, 0.8d, 0.5d));
_ = J.M(J.Get(G_211, N.scene, ref S[740]), N.remove, ref S[741], J.Get(b_210, N.grp, ref S[742]));
_ = J.Set(self, N.bloom, ref S[743], Val.Null);
return default(Val);
}
public static Val Spells_24_fireAt(Val self, Val pos_214, Val r_215, Val dmg_216, Val p17_3) { Val heavy_217 = J.Def(p17_3) ? p17_3 : (Val)(false);
Val G_218 = J.Get(self, N.G, ref S[744]);
bool hit_219 = false;
{ Arr t83 = J.It(J.Get(G_218, N.fires, ref S[745])); for (int it83 = 0; it83 < t83.n; it83++) { Val b_220 = t83.a[it83];
{ if (((!J.T(J.Get(b_220, N.lit, ref S[746])) || J.T(J.Get(b_220, N.minor, ref S[747]))) && (J.N(J.M(J.Get(b_220, N.top, ref S[750]), N.distanceTo, ref S[751], pos_214)) < J.N(J.Add(r_215, (Val)(1.2d)))))) { _ = J.M(b_220, N.light, ref S[752], G_218);
_ = (hit_219 = true);
}
} } }
{ Arr t84 = J.It(J.Get(G_218, N.brambles, ref S[753])); for (int it84 = 0; it84 < t84.n; it84++) { Val b_221 = t84.a[it84];
{ if (((J.Eq(J.Get(b_221, N.state, ref S[754]), (Val)(0d)) && (Lib.Hypot((J.Xn(J.Get(b_221, N.pos, ref S[761]), ref S[762]) - J.Xn(pos_214, ref S[763])), (J.Zn(J.Get(b_221, N.pos, ref S[764]), ref S[765]) - J.Zn(pos_214, ref S[766]))) < J.N(J.Add(r_215, (Val)(1.3d))))) && (Math.Abs(((J.Yn(J.Get(b_221, N.pos, ref S[770]), ref S[771]) + 1.5d) - J.Yn(pos_214, ref S[772]))) < J.N(J.Add(r_215, (Val)(2.5d)))))) { _ = J.M(b_221, N.ignite, ref S[773]);
_ = (hit_219 = true);
}
} } }
if (J.T(J.M(J.Get(G_218, N.quests, ref S[774]), N.fireAt, ref S[775], pos_214, r_215, dmg_216))) { _ = (hit_219 = true);
}
if (J.T(J.M(J.Get(G_218, N.wonders, ref S[776]), N.fireAt, ref S[777], pos_214, r_215))) { _ = (hit_219 = true);
}
if (J.T(J.M(J.Get(G_218, N.cinder, ref S[778]), N.fireAt, ref S[779], pos_214, r_215))) { _ = (hit_219 = true);
}
if (J.T(J.M(J.Get(G_218, N.cisles, ref S[780]), N.fireAt, ref S[781], pos_214, r_215))) { _ = (hit_219 = true);
}
{ Arr t85 = J.It(J.Get(G_218, N.extras, ref S[782])); for (int it85 = 0; it85 < t85.n; it85++) { Val m_222 = t85.a[it85];
{ if (J.T(J.M(m_222, N.fireAt, ref S[783], pos_214, r_215))) { _ = (hit_219 = true);
}
} } }
if (J.T(J.M(J.Get(G_218, N.home, ref S[784]), N.fireAt, ref S[785], pos_214, r_215))) { _ = (hit_219 = true);
}
_ = J.Set(self, N.hitKind, ref S[786], "fire");
if (J.T(dmg_216)) { { Arr t86 = J.It(J.Get(G_218, N.gloomlings, ref S[787])); for (int it86 = 0; it86 < t86.n; it86++) { Val g_223 = t86.a[it86];
{ if (((!J.T(J.Get(g_223, N.dead, ref S[788])) && (Lib.Hypot((J.Xn(J.Get(g_223, N.pos, ref S[795]), ref S[796]) - J.Xn(pos_214, ref S[797])), (J.Zn(J.Get(g_223, N.pos, ref S[798]), ref S[799]) - J.Zn(pos_214, ref S[800]))) < J.N(J.Add(r_215, (Val)(0.9d))))) && (Math.Abs(((J.Yn(J.Get(g_223, N.pos, ref S[804]), ref S[805]) + 0.8d) - J.Yn(pos_214, ref S[806]))) < J.N(J.Add(r_215, (Val)(1.4d)))))) { _ = J.M(g_223, N.damage, ref S[807], dmg_216, pos_214, G_218, 9d, heavy_217);
_ = (hit_219 = true);
}
} } }
}
_ = J.Set(self, N.hitKind, ref S[808], Val.Null);
return (Val)(hit_219);
}
public static Val Spells_24_sideHit(Val self, Val b_224) { Val G_225 = J.Get(self, N.G, ref S[809]);
Val best_226 = Val.Null;
double bd_227 = 14d;
{ Arr t87 = J.It(J.Get(G_225, N.gloomlings, ref S[810])); for (int it87 = 0; it87 < t87.n; it87++) { Val g_228 = t87.a[it87];
{ if ((J.T(J.Get(g_228, N.dead, ref S[811])) || (J.T(J.Get(g_228, N.boss, ref S[812])) && !J.Eq(J.Get(g_228, N.state, ref S[813]), (Val)("exposed"))))) { continue;
}
double dx_229 = (J.Xn(J.Get(g_228, N.pos, ref S[814]), ref S[815]) - J.Xn(J.Get(b_224, N.pos, ref S[816]), ref S[817]));
double dz_230 = (J.Zn(J.Get(g_228, N.pos, ref S[818]), ref S[819]) - J.Zn(J.Get(b_224, N.pos, ref S[820]), ref S[821]));
double d_231 = Lib.Hypot(dx_229, dz_230);
if (((d_231 < bd_227) && (((dx_229 * J.Xn(J.Get(b_224, N.vel, ref S[826]), ref S[827])) + (dz_230 * J.Zn(J.Get(b_224, N.vel, ref S[828]), ref S[829]))) > 0d))) { _ = (bd_227 = d_231);
_ = (best_226 = g_228);
}
} } }
if (J.T(best_226)) { double sp_232 = J.N(J.M(J.Get(b_224, N.vel, ref S[830]), N.length, ref S[831]));
_ = J.M(J.M(J.M(v3_13, N.set, ref S[832], (J.Xn(J.Get(best_226, N.pos, ref S[833]), ref S[834]) - J.Xn(J.Get(b_224, N.pos, ref S[835]), ref S[836])), ((J.Yn(J.Get(best_226, N.pos, ref S[837]), ref S[838]) + 0.8d) - J.Yn(J.Get(b_224, N.pos, ref S[839]), ref S[840])), (J.Zn(J.Get(best_226, N.pos, ref S[841]), ref S[842]) - J.Zn(J.Get(b_224, N.pos, ref S[843]), ref S[844]))), N.normalize, ref S[845]), N.multiplyScalar, ref S[846], sp_232);
_ = J.M(J.M(J.Get(b_224, N.vel, ref S[847]), N.lerp, ref S[848], v3_13, 0.18d), N.setLength, ref S[849], sp_232);
}
{ Arr t88 = J.It(J.Get(G_225, N.gloomlings, ref S[850])); for (int it88 = 0; it88 < t88.n; it88++) { Val g_233 = t88.a[it88];
{ if (((!J.T(J.Get(g_233, N.dead, ref S[851])) && (Lib.Hypot((J.Xn(J.Get(g_233, N.pos, ref S[860]), ref S[861]) - J.Xn(J.Get(b_224, N.pos, ref S[862]), ref S[863])), (J.Zn(J.Get(g_233, N.pos, ref S[864]), ref S[865]) - J.Zn(J.Get(b_224, N.pos, ref S[866]), ref S[867]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_233, N.pos, ref S[872]), ref S[873]) + 0.8d) - J.Yn(J.Get(b_224, N.pos, ref S[874]), ref S[875]))) < 1.6d))) { _ = J.Set(self, N.hitKind, ref S[876], "fire");
_ = J.M(g_233, N.damage, ref S[877], 1d, J.Get(b_224, N.pos, ref S[878]), G_225, 7d);
_ = J.Set(self, N.hitKind, ref S[879], Val.Null);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Spells_24_update(Val self, Val dt_234) { Val G_235 = J.Get(self, N.G, ref S[880]);
Val pl_236 = J.Get(G_235, N.player, ref S[881]);
{ Arr t89 = J.Walk(J.Get(self, N.cd, ref S[882])); for (int it89 = 0; it89 < t89.n; it89++) { string k_237 = J.S(t89.a[it89]);
{ _ = J.SetK(J.Get(self, N.cd, ref S[888]), k_237, Lib.Max(0d, (J.N(J.GetK(J.Get(self, N.cd, ref S[884]), k_237)) - (((J.N(dt_234) * (J.NN(out Val t91, J.Get(G_235, N.cdRate, ref S[885])) ? J.N(t91) : 1d)) * ((k_237 == "combo") ? (J.NN(out Val t92, J.Get(G_235, N.comboRate, ref S[886])) ? J.N(t92) : 1d) : 1d)) * (((k_237 == "tide") && J.T(J.Get(G_235, N.gourd, ref S[887]))) ? 2d : 1d)))));
} } }
{ double i_238 = (J.Len(J.Get(self, N.splashes, ref S[889])) - 1d);
for (; (i_238 >= 0d); i_238--) { { Val b_239 = default(Val);
b_239 = J.At(J.Get(self, N.splashes, ref S[890]), i_238);
_ = J.Set(b_239, N.life, ref S[892], (J.Gn(b_239, N.life, ref S[891]) - J.N(dt_234)));
_ = J.Set(J.Tmp(out Val t93, J.Get(b_239, N.vel, ref S[893])), N.y, ref S[895], (J.Yn(t93, ref S[894]) - (26d * J.N(dt_234))));
_ = J.M(J.Get(b_239, N.pos, ref S[896]), N.addScaledVector, ref S[897], J.Get(b_239, N.vel, ref S[898]), dt_234);
_ = J.M(J.Get(J.Get(b_239, N.spr, ref S[899]), N.position, ref S[900]), N.copy, ref S[901], J.Get(b_239, N.pos, ref S[902]));
_ = M_fx.spawn_19(J.Get(b_239, N.pos, ref S[903]), J.O(L6, ((Lib.Random() - 0.5d) * 1.5d), Lib.Random(), ((Lib.Random() - 0.5d) * 1.5d)), J.O(L23, 9422079d, 0.4d, 0.4d, 6d));
bool floor_240 = (J.Yn(J.Get(b_239, N.pos, ref S[912]), ref S[913]) < (M_world.groundAt_137(J.Xn(J.Get(b_239, N.pos, ref S[914]), ref S[915]), J.Zn(J.Get(b_239, N.pos, ref S[916]), ref S[917]), (J.Yn(J.Get(b_239, N.pos, ref S[918]), ref S[919]) + 2.5d)) + 0.15d));
bool hit_241 = ((floor_240 || (J.Gn(b_239, N.life, ref S[921]) <= 0d)) || (J.Yn(J.Get(b_239, N.pos, ref S[924]), ref S[925]) < (-40d)));
if (!hit_241) { { Arr t94 = J.It(J.Get(G_235, N.wells, ref S[926])); for (int it94 = 0; it94 < t94.n; it94++) { Val sp_242 = t94.a[it94];
{ if ((J.N(J.M(J.Get(sp_242, N.top, ref S[930]), N.distanceTo, ref S[931], J.Get(b_239, N.pos, ref S[932]))) < 1.7d)) { _ = (hit_241 = true);
}
} } }
{ Arr t95 = J.It(J.Get(J.Get(G_235, N.quests, ref S[933]), N.charges, ref S[934])); for (int it95 = 0; it95 < t95.n; it95++) { Val c_243 = t95.a[it95];
{ if ((!J.Eq(J.Get(c_243, N.kind, ref S[935]), (Val)("wind")) && (J.N(J.M(J.Get(c_243, N.top, ref S[939]), N.distanceTo, ref S[940], J.Get(b_239, N.pos, ref S[941]))) < 1.7d))) { _ = (hit_241 = true);
}
} } }
if (((((J.T(J.M(J.Get(G_235, N.quests, ref S[942]), N.solidHit, ref S[943], J.Get(b_239, N.pos, ref S[944]))) || J.T(J.M(J.Get(G_235, N.wonders, ref S[945]), N.solidHit, ref S[946], J.Get(b_239, N.pos, ref S[947])))) || J.T(J.M(J.Get(G_235, N.cinder, ref S[948]), N.solidHit, ref S[949], J.Get(b_239, N.pos, ref S[950])))) || J.T(J.M(J.Get(G_235, N.cisles, ref S[951]), N.solidHit, ref S[952], J.Get(b_239, N.pos, ref S[953])))) || J.T(J.M(J.Get(G_235, N.extras, ref S[954]), N.some, ref S[955], J.F1((_20, m_244) => J.M(m_244, N.solidHit, ref S[956], J.Get(b_239, N.pos, ref S[957]))))))) { _ = (hit_241 = true);
}
{ Arr t96 = J.It(J.Get(J.Get(G_235, N.quests, ref S[958]), N.nests, ref S[959])); for (int it96 = 0; it96 < t96.n; it96++) { Val n_245 = t96.a[it96];
{ if ((!J.T(J.Get(n_245, N.dead, ref S[960])) && (J.N(J.M(J.Get(n_245, N.top, ref S[964]), N.distanceTo, ref S[965], J.Get(b_239, N.pos, ref S[966]))) < 2.2d))) { _ = (hit_241 = true);
}
} } }
{ Arr t97 = J.It(J.Get(G_235, N.seeds, ref S[967])); for (int it97 = 0; it97 < t97.n; it97++) { Val sd_246 = t97.a[it97];
{ if ((!J.T(J.Get(sd_246, N.grown, ref S[968])) && (J.N(J.M(J.Get(sd_246, N.pos, ref S[972]), N.distanceTo, ref S[973], J.Get(b_239, N.pos, ref S[974]))) < 1.6d))) { _ = (hit_241 = true);
}
} } }
{ Arr t98 = J.It(J.Get(G_235, N.gloomlings, ref S[975])); for (int it98 = 0; it98 < t98.n; it98++) { Val g_247 = t98.a[it98];
{ if (((!J.T(J.Get(g_247, N.dead, ref S[976])) && (Lib.Hypot((J.Xn(J.Get(g_247, N.pos, ref S[985]), ref S[986]) - J.Xn(J.Get(b_239, N.pos, ref S[987]), ref S[988])), (J.Zn(J.Get(g_247, N.pos, ref S[989]), ref S[990]) - J.Zn(J.Get(b_239, N.pos, ref S[991]), ref S[992]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_247, N.pos, ref S[997]), ref S[998]) + 0.8d) - J.Yn(J.Get(b_239, N.pos, ref S[999]), ref S[1000]))) < 1.4d))) { _ = (hit_241 = true);
}
} } }
}
if ((((hit_241 && floor_240) && (J.N(J.Get(b_239, N.bounce, ref S[1002])) > 0d)) && (J.Gn(b_239, N.life, ref S[1004]) > 0d))) { _ = (J.N(J.Set(b_239, N.bounce, ref S[1006], J.N(J.Get(b_239, N.bounce, ref S[1005])) - 1d)) + 1d);
_ = J.M(self, N.waterAt, ref S[1007], J.Get(b_239, N.pos, ref S[1008]), J.Get(b_239, N.r, ref S[1009]));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.Get(b_239, N.pos, ref S[1010]), J.O(L24, 20d, 9422079d, 5d, 0.5d, 0.4d, 3d, 16d));
_ = J.Set(J.Get(b_239, N.pos, ref S[1018]), N.y, ref S[1019], (M_world.groundAt_137(J.Xn(J.Get(b_239, N.pos, ref S[1012]), ref S[1013]), J.Zn(J.Get(b_239, N.pos, ref S[1014]), ref S[1015]), (J.Yn(J.Get(b_239, N.pos, ref S[1016]), ref S[1017]) + 2.5d)) + 0.2d));
_ = J.Set(J.Get(b_239, N.vel, ref S[1021]), N.y, ref S[1022], 9d);
_ = J.Set(J.Tmp(out Val t101, J.Get(b_239, N.vel, ref S[1023])), N.x, ref S[1025], (J.Xn(t101, ref S[1024]) * 0.6d));
_ = J.Set(J.Tmp(out Val t102, J.Get(b_239, N.vel, ref S[1026])), N.z, ref S[1028], (J.Zn(t102, ref S[1027]) * 0.6d));
continue;
}
if (hit_241) { _ = J.M(self, N.waterAt, ref S[1029], J.Get(b_239, N.pos, ref S[1030]), (J.T(out double t103, J.Gn(b_239, N.r, ref S[1031])) ? t103 : 3d));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.Get(b_239, N.pos, ref S[1032]), J.O(L24, 26d, 9422079d, 6d, 0.6d, 0.45d, 3d, 16d));
_ = J.M(J.Get(G_235, N.scene, ref S[1033]), N.remove, ref S[1034], J.Get(b_239, N.spr, ref S[1035]));
_ = J.M(J.Get(self, N.splashes, ref S[1036]), N.splice, ref S[1037], i_238, 1d);
}
} } }
{ double i_248 = (J.Len(J.Get(self, N.geysers, ref S[1038])) - 1d);
for (; (i_248 >= 0d); i_248--) { { Val g_249 = J.At(J.Get(self, N.geysers, ref S[1039]), i_248);
_ = J.Set(g_249, N.t, ref S[1041], J.Add(J.Get(g_249, N.t, ref S[1040]), dt_234));
{ double k_250 = 0d;
for (; (k_250 < 8d); k_250++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1042], (J.Xn(J.Get(g_249, N.pos, ref S[1043]), ref S[1044]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(g_249, N.pos, ref S[1045]), ref S[1046]) + (Lib.Random() * 2d)), (J.Zn(J.Get(g_249, N.pos, ref S[1047]), ref S[1048]) + ((Lib.Random() - 0.5d) * 1.6d))), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (14d + (Lib.Random() * 12d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L7, ((Lib.Random() < 0.7d) ? 15398655d : 10473727d), 0.9d, 0.9d, 1.2d));
} } }
if ((J.N(J.Get(g_249, N.t, ref S[1050])) > 0.9d)) { _ = J.M(J.Get(self, N.geysers, ref S[1051]), N.splice, ref S[1052], i_248, 1d);
}
} } }
if (J.T(J.Get(self, N.frost, ref S[1053]))) { Val fr_251 = J.Get(self, N.frost, ref S[1054]);
_ = J.Set(fr_251, N.t, ref S[1056], (J.N(J.Get(fr_251, N.t, ref S[1055])) - J.N(dt_234)));
if ((J.T(J.Get(pl_236, N.grounded, ref S[1057])) && !(J.T(J.Get(pl_236, N.standingOn, ref S[1058])) && J.T(J.Get(J.Get(pl_236, N.standingOn, ref S[1059]), N.ice, ref S[1060]))))) { _ = J.Set(fr_251, N.y, ref S[1063], (J.Yn(J.Get(pl_236, N.pos, ref S[1061]), ref S[1062]) - 0.02d));
}
if (((Lib.Hypot((J.Xn(J.Get(pl_236, N.pos, ref S[1070]), ref S[1071]) - J.Gn(fr_251, N.lx, ref S[1072])), (J.Zn(J.Get(pl_236, N.pos, ref S[1073]), ref S[1074]) - J.Gn(fr_251, N.lz, ref S[1075]))) > 1.15d) && (J.Yn(J.Get(pl_236, N.pos, ref S[1079]), ref S[1080]) > (J.Yn(fr_251, ref S[1081]) - 1.2d)))) { Val f_252 = J.M(pl_236, N.facing, ref S[1082]);
double x_253 = (J.Xn(J.Get(pl_236, N.pos, ref S[1083]), ref S[1084]) + (J.Xn(f_252, ref S[1085]) * 0.7d));
double z_254 = (J.Zn(J.Get(pl_236, N.pos, ref S[1086]), ref S[1087]) + (J.Zn(f_252, ref S[1088]) * 0.7d));
_ = J.Set(fr_251, N.lx, ref S[1091], J.X(J.Get(pl_236, N.pos, ref S[1089]), ref S[1090]));
_ = J.Set(fr_251, N.lz, ref S[1094], J.Z(J.Get(pl_236, N.pos, ref S[1092]), ref S[1093]));
Val mesh_255 = (Val)new Three.Mesh(J.Get(self, N.iceGeo, ref S[1095]), J.Get(self, N.iceMat, ref S[1096]));
_ = J.M(J.Get(mesh_255, N.position, ref S[1097]), N.set, ref S[1098], x_253, J.Y(fr_251, ref S[1099]), z_254);
_ = J.Set(J.Get(mesh_255, N.rotation, ref S[1101]), N.y, ref S[1102], (Lib.Random() * 6d));
_ = J.Set(mesh_255, N.receiveShadow, ref S[1103], true);
_ = J.M(J.Get(G_235, N.scene, ref S[1104]), N.add, ref S[1105], mesh_255);
Val pf_256 = J.O(L25, x_253, z_254, 1.95d, J.Y(fr_251, ref S[1106]), (J.Yn(fr_251, ref S[1107]) - 0.5d), true, true, 7d, mesh_255);
_ = J.M(J.Get(G_235, N.platforms, ref S[1108]), N.push, ref S[1109], pf_256);
_ = J.M(J.Get(self, N.ices, ref S[1110]), N.push, ref S[1111], pf_256);
{ double k_257 = 0d;
for (; (k_257 < 4d); k_257++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1112], (x_253 + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(fr_251, ref S[1113]) + 0.2d), (z_254 + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, 1.5d, 0d), J.O(L26, 14677759d, 0.6d, 0.25d));
} } }
}
if ((J.N(J.Get(fr_251, N.t, ref S[1115])) <= 0d)) { _ = J.Set(self, N.frost, ref S[1116], Val.Null);
}
}
{ double i_258 = (J.Len(J.Get(self, N.ices, ref S[1117])) - 1d);
for (; (i_258 >= 0d); i_258--) { { Val c_259 = J.At(J.Get(self, N.ices, ref S[1118]), i_258);
_ = J.Set(c_259, N.life, ref S[1120], (J.Gn(c_259, N.life, ref S[1119]) - J.N(dt_234)));
if ((J.Gn(c_259, N.life, ref S[1122]) < 0.6d)) { _ = J.M(J.Get(J.Get(c_259, N.mesh, ref S[1123]), N.scale, ref S[1124]), N.setScalar, ref S[1125], Lib.Max(0.01d, (J.Gn(c_259, N.life, ref S[1126]) / 0.6d)));
}
if ((J.Gn(c_259, N.life, ref S[1128]) <= 0d)) { _ = J.Set(c_259, N.solid, ref S[1129], false);
_ = J.M(J.Get(G_235, N.scene, ref S[1130]), N.remove, ref S[1131], J.Get(c_259, N.mesh, ref S[1132]));
_ = J.M(J.Get(G_235, N.platforms, ref S[1133]), N.splice, ref S[1134], J.M(J.Get(G_235, N.platforms, ref S[1135]), N.indexOf, ref S[1136], c_259), 1d);
_ = J.M(J.Get(self, N.ices, ref S[1137]), N.splice, ref S[1138], i_258, 1d);
}
} } }
if (J.T(J.Get(self, N.bloom, ref S[1139]))) { Val b_260 = J.Get(self, N.bloom, ref S[1140]);
_ = J.Set(b_260, N.t, ref S[1142], J.Add(J.Get(b_260, N.t, ref S[1141]), dt_234));
_ = J.Set(b_260, N.life, ref S[1144], (J.Gn(b_260, N.life, ref S[1143]) - J.N(dt_234)));
double e_261 = (1d - Lib.Pow((1d - Lib.Min(1d, (J.N(J.Get(b_260, N.t, ref S[1145])) / 0.7d))), 3d));
_ = J.Set(J.Get(J.Get(b_260, N.grp, ref S[1148]), N.scale, ref S[1149]), N.y, ref S[1150], Lib.Max(0.01d, e_261));
{ Arr t106 = J.It(J.Get(b_260, N.leaves, ref S[1151])); for (int it106 = 0; it106 < t106.n; it106++) { Val l_262 = t106.a[it106];
{ _ = J.Set(l_262, N.top, ref S[1154], J.Add(J.Get(b_260, N.gy, ref S[1152]), (Val)((J.N(J.Get(l_262, N.h, ref S[1153])) * e_261))));
_ = J.Set(l_262, N.bottom, ref S[1156], (J.N(J.Get(l_262, N.top, ref S[1155])) - 0.4d));
} } }
if ((J.Gn(b_260, N.life, ref S[1158]) < 1.5d)) { _ = J.Set(J.Get(J.Get(b_260, N.grp, ref S[1162]), N.rotation, ref S[1163]), N.z, ref S[1164], (Lib.Sin((J.Gn(b_260, N.life, ref S[1161]) * 30d)) * 0.01d));
}
if ((J.Gn(b_260, N.life, ref S[1166]) <= 0d)) { _ = J.M(self, N.endBloom, ref S[1167]);
}
}
{ double i_263 = (J.Len(J.Get(self, N.bolts, ref S[1168])) - 1d);
for (; (i_263 >= 0d); i_263--) { { Val b_264 = J.At(J.Get(self, N.bolts, ref S[1169]), i_263);
_ = J.Set(b_264, N.life, ref S[1171], (J.Gn(b_264, N.life, ref S[1170]) - J.N(dt_234)));
_ = J.M(J.Get(b_264, N.pos, ref S[1172]), N.addScaledVector, ref S[1173], J.Get(b_264, N.vel, ref S[1174]), dt_234);
_ = J.M(J.Get(J.Get(b_264, N.spr, ref S[1175]), N.position, ref S[1176]), N.copy, ref S[1177], J.Get(b_264, N.pos, ref S[1178]));
_ = J.M(J.Get(J.Get(b_264, N.spr, ref S[1179]), N.scale, ref S[1180]), N.setScalar, ref S[1181], (1.6d + (Lib.Random() * 0.5d)));
{ double k_267 = 0d;
for (; (k_267 < 2d); k_267++) { { _ = M_fx.spawn_19(J.Get(b_264, N.pos, ref S[1182]), J.O(L6, ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d)), J.O(L26, (J.T(k_267) ? 16765040d : 16742954d), 0.35d, 0.4d));
} } }
Val hit_265 = (J.T(J.Get(b_264, N.side, ref S[1183])) ? J.M(self, N.sideHit, ref S[1184], b_264) : J.M(self, N.fireAt, ref S[1185], J.Get(b_264, N.pos, ref S[1186]), 0.5d, 1d));
bool ground_266 = (J.Yn(J.Get(b_264, N.pos, ref S[1195]), ref S[1196]) < (M_world.groundAt_137(J.Xn(J.Get(b_264, N.pos, ref S[1197]), ref S[1198]), J.Zn(J.Get(b_264, N.pos, ref S[1199]), ref S[1200]), (J.Yn(J.Get(b_264, N.pos, ref S[1201]), ref S[1202]) + 3d)) + 0.1d));
if (((J.T(hit_265) || ground_266) || (J.Gn(b_264, N.life, ref S[1204]) <= 0d))) { _ = M_fx.burst_22(J.Get(b_264, N.pos, ref S[1205]), J.O(L2, 16d, 16752704d, 5d, 0.45d, 0.45d));
if (((!J.T(J.Get(b_264, N.side, ref S[1206])) && (J.T(hit_265) || ground_266)) && J.T((J.NN(out Val t108, J.Get(G_235, N.charms, ref S[1207])) ? J.M(t108, N.on, ref S[1208], "slag") : default(Val))))) { _ = J.M(self, N.fireAt, ref S[1209], J.Get(b_264, N.pos, ref S[1210]), 2.6d, 1d);
_ = M_fx.burst_22(J.Get(b_264, N.pos, ref S[1211]), J.O(L3, 40d, 16738848d, 9d, 0.6d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("ember"), 1d);
}
_ = J.M(J.Get(G_235, N.scene, ref S[1212]), N.remove, ref S[1213], J.Get(b_264, N.spr, ref S[1214]));
_ = J.M(J.Get(self, N.bolts, ref S[1215]), N.splice, ref S[1216], i_263, 1d);
}
} } }
{ double i_268 = (J.Len(J.Get(self, N.pillars, ref S[1217])) - 1d);
for (; (i_268 >= 0d); i_268--) { { Val p_269 = J.At(J.Get(self, N.pillars, ref S[1218]), i_268);
if (J.T(J.Get(p_269, N.rising, ref S[1219]))) { _ = J.Set(p_269, N.top, ref S[1223], Lib.Min(J.N(J.Get(p_269, N.target, ref S[1220])), J.N(J.Add(J.Get(p_269, N.top, ref S[1221]), (Val)((J.N(J.Get(p_269, N.vy, ref S[1222])) * J.N(dt_234)))))));
if (J.Ge(J.Get(p_269, N.top, ref S[1226]), J.Get(p_269, N.target, ref S[1227]))) { _ = J.Set(p_269, N.rising, ref S[1228], false);
_ = J.Set(p_269, N.vy, ref S[1229], 0d);
if (J.Eq(J.Get(pl_236, N.standingOn, ref S[1230]), p_269)) { _ = J.Set(J.Get(pl_236, N.vel, ref S[1232]), N.y, ref S[1233], 10.5d);
_ = J.Set(pl_236, N.grounded, ref S[1234], false);
_ = J.Set(pl_236, N.standingOn, ref S[1235], Val.Null);
_ = J.Set(pl_236, N.launched, ref S[1236], true);
_ = J.Set(pl_236, N.coyote, ref S[1237], 0.12d);
}
}
}
_ = J.Set(p_269, N.life, ref S[1239], (J.Gn(p_269, N.life, ref S[1238]) - J.N(dt_234)));
if ((J.Gn(p_269, N.life, ref S[1241]) < 1d)) { _ = J.Set(J.Get(J.Get(p_269, N.mesh, ref S[1245]), N.position, ref S[1246]), N.x, ref S[1247], (J.Xn(p_269, ref S[1244]) + ((Lib.Random() - 0.5d) * 0.08d)));
}
if ((J.Gn(p_269, N.life, ref S[1249]) <= 0d)) { _ = J.Set(p_269, N.solid, ref S[1250], false);
_ = J.Set(p_269, N.top, ref S[1252], (J.N(J.Get(p_269, N.top, ref S[1251])) - (14d * J.N(dt_234))));
if ((J.N(J.Get(p_269, N.top, ref S[1255])) < (J.N(J.Get(p_269, N.@base, ref S[1256])) - 1d))) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1257], J.X(p_269, ref S[1258]), J.Add(J.Get(p_269, N.@base, ref S[1259]), (Val)(0.3d)), J.Z(p_269, ref S[1260])), J.O(L8, 18d, 14272936d, 4d, 0.6d, 0.5d, true));
_ = J.M(J.Get(G_235, N.scene, ref S[1261]), N.remove, ref S[1262], J.Get(p_269, N.mesh, ref S[1263]));
_ = J.M(J.Get(G_235, N.platforms, ref S[1264]), N.splice, ref S[1265], J.M(J.Get(G_235, N.platforms, ref S[1266]), N.indexOf, ref S[1267], p_269), 1d);
_ = J.M(J.Get(self, N.pillars, ref S[1268]), N.splice, ref S[1269], i_268, 1d);
continue;
}
}
_ = J.Set(J.Get(J.Get(p_269, N.mesh, ref S[1273]), N.position, ref S[1274]), N.y, ref S[1275], J.Get(p_269, N.top, ref S[1272]));
} } }
{ double i_270 = (J.Len(J.Get(self, N.stones, ref S[1276])) - 1d);
for (; (i_270 >= 0d); i_270--) { { Val s_271 = J.At(J.Get(self, N.stones, ref S[1277]), i_270);
_ = J.Set(s_271, N.life, ref S[1279], (J.Gn(s_271, N.life, ref S[1278]) - J.N(dt_234)));
if (J.Eq(J.Get(pl_236, N.standingOn, ref S[1280]), s_271)) { Val f_272 = J.M(pl_236, N.facing, ref S[1281]);
_ = J.Set(s_271, N.vx, ref S[1285], (J.Gn(s_271, N.vx, ref S[1282]) + (((J.Xn(f_272, ref S[1283]) * 8.5d) - J.Gn(s_271, N.vx, ref S[1284])) * Lib.Min(1d, (J.N(dt_234) * 2.5d)))));
_ = J.Set(s_271, N.vz, ref S[1289], (J.Gn(s_271, N.vz, ref S[1286]) + (((J.Zn(f_272, ref S[1287]) * 8.5d) - J.Gn(s_271, N.vz, ref S[1288])) * Lib.Min(1d, (J.N(dt_234) * 2.5d)))));
}
_ = J.Set(s_271, N.x, ref S[1292], (J.Xn(s_271, ref S[1290]) + (J.Gn(s_271, N.vx, ref S[1291]) * J.N(dt_234))));
_ = J.Set(s_271, N.z, ref S[1295], (J.Zn(s_271, ref S[1293]) + (J.Gn(s_271, N.vz, ref S[1294]) * J.N(dt_234))));
_ = J.Set(s_271, N.top, ref S[1298], J.Add(J.Get(s_271, N.top, ref S[1296]), (Val)((J.N(J.Get(s_271, N.vy, ref S[1297])) * J.N(dt_234)))));
_ = J.Set(s_271, N.bottom, ref S[1300], (J.N(J.Get(s_271, N.top, ref S[1299])) - 1.2d));
_ = J.M(J.Get(J.Get(s_271, N.mesh, ref S[1301]), N.position, ref S[1302]), N.set, ref S[1303], J.X(s_271, ref S[1304]), J.Get(s_271, N.top, ref S[1305]), J.Z(s_271, ref S[1306]));
_ = J.Set(J.Tmp(out Val t112, J.Get(J.Get(s_271, N.mesh, ref S[1307]), N.rotation, ref S[1308])), N.y, ref S[1310], (J.Yn(t112, ref S[1309]) + (J.N(dt_234) * 0.8d)));
if ((Lib.Random() < (J.N(dt_234) * 30d))) { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1311], (J.Xn(s_271, ref S[1312]) + ((Lib.Random() - 0.5d) * 3d)), (J.N(J.Get(s_271, N.top, ref S[1313])) - 0.8d), (J.Zn(s_271, ref S[1314]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, (-2d), 0d), J.O(L26, 10481663d, 0.6d, 0.35d));
}
if ((J.Gn(s_271, N.life, ref S[1316]) < 1.2d)) { _ = J.Set(J.Tmp(out Val t113, J.Get(J.Get(s_271, N.mesh, ref S[1317]), N.position, ref S[1318])), N.x, ref S[1320], (J.Xn(t113, ref S[1319]) + ((Lib.Random() - 0.5d) * 0.1d)));
}
if ((J.Gn(s_271, N.life, ref S[1322]) <= 0d)) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1323], J.X(s_271, ref S[1324]), J.Get(s_271, N.top, ref S[1325]), J.Z(s_271, ref S[1326])), J.O(L2, 24d, 12572880d, 5d, 0.6d, 0.5d));
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = J.M(J.Get(G_235, N.scene, ref S[1327]), N.remove, ref S[1328], J.Get(s_271, N.mesh, ref S[1329]));
_ = J.M(J.Get(G_235, N.platforms, ref S[1330]), N.splice, ref S[1331], J.M(J.Get(G_235, N.platforms, ref S[1332]), N.indexOf, ref S[1333], s_271), 1d);
_ = J.M(J.Get(self, N.stones, ref S[1334]), N.splice, ref S[1335], i_270, 1d);
}
} } }
{ double i_273 = (J.Len(J.Get(self, N.whirls, ref S[1336])) - 1d);
for (; (i_273 >= 0d); i_273--) { { Val w_274 = J.At(J.Get(self, N.whirls, ref S[1337]), i_273);
_ = J.Set(w_274, N.life, ref S[1339], (J.Gn(w_274, N.life, ref S[1338]) - J.N(dt_234)));
_ = J.Set(w_274, N.t, ref S[1341], J.Add(J.Get(w_274, N.t, ref S[1340]), dt_234));
_ = J.Set(w_274, N.tick, ref S[1343], (J.N(J.Get(w_274, N.tick, ref S[1342])) - J.N(dt_234)));
_ = J.M(J.Get(w_274, N.pos, ref S[1344]), N.addScaledVector, ref S[1345], J.Get(w_274, N.drift, ref S[1346]), dt_234);
_ = J.M(J.Get(w_274, N.drift, ref S[1347]), N.multiplyScalar, ref S[1348], Lib.Max(0d, (1d - (J.N(dt_234) * 0.6d))));
double gy_275 = M_world.groundAt_137(J.Xn(J.Get(w_274, N.pos, ref S[1349]), ref S[1350]), J.Zn(J.Get(w_274, N.pos, ref S[1351]), ref S[1352]), (J.Yn(J.Get(w_274, N.pos, ref S[1353]), ref S[1354]) + 3d));
if ((gy_275 > (-100000000d))) { _ = J.Set(J.Get(w_274, N.pos, ref S[1356]), N.y, ref S[1357], gy_275);
}
double str_276 = Lib.Min(Lib.Min(1d, J.Gn(w_274, N.life, ref S[1358])), (J.N(J.Get(w_274, N.t, ref S[1359])) * 3d));
{ double k_280 = 0d;
for (; (k_280 < 7d); k_280++) { { double h_281 = (Lib.Random() * 15d);
double a_282 = (((J.N(J.Get(w_274, N.t, ref S[1360])) * 9d) + (h_281 * 0.9d)) + k_280);
double r_283 = ((0.8d + (h_281 * 0.16d)) * str_276);
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1361], (J.Xn(J.Get(w_274, N.pos, ref S[1362]), ref S[1363]) + (Lib.Cos(a_282) * r_283)), (J.Yn(J.Get(w_274, N.pos, ref S[1364]), ref S[1365]) + h_281), (J.Zn(J.Get(w_274, N.pos, ref S[1366]), ref S[1367]) + (Lib.Sin(a_282) * r_283))), J.O(L6, ((-Lib.Sin(a_282)) * 5d), (6d + (Lib.Random() * 4d)), (Lib.Cos(a_282) * 5d)), J.O(L7, ((h_281 < 5d) ? 16738842d : ((Lib.Random() < 0.5d) ? 16760928d : 11071231d)), 0.6d, (0.75d * str_276), 0.8d));
} } }
double dx_277 = (J.Xn(J.Get(pl_236, N.pos, ref S[1368]), ref S[1369]) - J.Xn(J.Get(w_274, N.pos, ref S[1370]), ref S[1371]));
double dz_278 = (J.Zn(J.Get(pl_236, N.pos, ref S[1372]), ref S[1373]) - J.Zn(J.Get(w_274, N.pos, ref S[1374]), ref S[1375]));
double d_279 = Lib.Hypot(dx_277, dz_278);
if ((((d_279 < 3.4d) && (J.Yn(J.Get(pl_236, N.pos, ref S[1380]), ref S[1381]) > (J.Yn(J.Get(w_274, N.pos, ref S[1382]), ref S[1383]) - 1d))) && (J.Yn(J.Get(pl_236, N.pos, ref S[1388]), ref S[1389]) < (J.Yn(J.Get(w_274, N.pos, ref S[1390]), ref S[1391]) + 15d)))) { _ = J.Set(pl_236, N.lift, ref S[1393], Lib.Max(J.N(J.Get(pl_236, N.lift, ref S[1392])), (14d * str_276)));
if (J.T(J.Get(pl_236, N.grounded, ref S[1394]))) { _ = J.Set(J.Get(pl_236, N.vel, ref S[1396]), N.y, ref S[1397], 9d);
_ = J.Set(pl_236, N.grounded, ref S[1398], false);
}
_ = J.Set(pl_236, N.launched, ref S[1399], true);
}
if ((J.N(J.Get(w_274, N.tick, ref S[1401])) <= 0d)) { _ = J.Set(w_274, N.tick, ref S[1402], 0.45d);
_ = J.M(self, N.fireAt, ref S[1403], J.M(v3_13, N.set, ref S[1404], J.X(J.Get(w_274, N.pos, ref S[1405]), ref S[1406]), (J.Yn(J.Get(w_274, N.pos, ref S[1407]), ref S[1408]) + 1.5d), J.Z(J.Get(w_274, N.pos, ref S[1409]), ref S[1410])), 3.2d, 1d);
{ Arr t116 = J.It(J.Get(G_235, N.gloomlings, ref S[1411])); for (int it116 = 0; it116 < t116.n; it116++) { Val g_284 = t116.a[it116];
{ if ((J.T(J.Get(g_284, N.dead, ref S[1412])) || J.T(J.Get(g_284, N.air, ref S[1413])))) { continue;
}
double gx_285 = (J.Xn(J.Get(w_274, N.pos, ref S[1414]), ref S[1415]) - J.Xn(J.Get(g_284, N.pos, ref S[1416]), ref S[1417]));
double gz_286 = (J.Zn(J.Get(w_274, N.pos, ref S[1418]), ref S[1419]) - J.Zn(J.Get(g_284, N.pos, ref S[1420]), ref S[1421]));
double gd_287 = Lib.Hypot(gx_285, gz_286);
if (((gd_287 < 9d) && (gd_287 > 0.5d))) { _ = J.Set(J.Tmp(out Val t117, J.Get(g_284, N.pos, ref S[1422])), N.x, ref S[1424], (J.Xn(t117, ref S[1423]) + ((gx_285 / gd_287) * 0.9d)));
_ = J.Set(J.Tmp(out Val t118, J.Get(g_284, N.pos, ref S[1425])), N.z, ref S[1427], (J.Zn(t118, ref S[1426]) + ((gz_286 / gd_287) * 0.9d)));
}
} } }
}
if ((J.Gn(w_274, N.life, ref S[1429]) <= 0d)) { _ = J.M(J.Get(self, N.whirls, ref S[1430]), N.splice, ref S[1431], i_273, 1d);
}
} } }
{ double i_288 = (J.Len(J.Get(self, N.meteors, ref S[1432])) - 1d);
for (; (i_288 >= 0d); i_288--) { { Val m_289 = J.At(J.Get(self, N.meteors, ref S[1433]), i_288);
_ = J.Set(m_289, N.life, ref S[1435], (J.Gn(m_289, N.life, ref S[1434]) - J.N(dt_234)));
{ Val best_292 = Val.Null;
double bd_293 = 12d;
{ Arr t119 = J.It(J.Get(G_235, N.gloomlings, ref S[1436])); for (int it119 = 0; it119 < t119.n; it119++) { Val g_294 = t119.a[it119];
{ if ((J.T(J.Get(g_294, N.dead, ref S[1437])) || J.T(J.M(J.Get(m_289, N.hit, ref S[1438]), N.has, ref S[1439], g_294)))) { continue;
}
double dx_295 = (J.Xn(J.Get(g_294, N.pos, ref S[1440]), ref S[1441]) - J.Xn(J.Get(m_289, N.pos, ref S[1442]), ref S[1443]));
double dz_296 = (J.Zn(J.Get(g_294, N.pos, ref S[1444]), ref S[1445]) - J.Zn(J.Get(m_289, N.pos, ref S[1446]), ref S[1447]));
double d_297 = Lib.Hypot(dx_295, dz_296);
if (((d_297 < bd_293) && (((dx_295 * J.Xn(J.Get(m_289, N.dir, ref S[1452]), ref S[1453])) + (dz_296 * J.Zn(J.Get(m_289, N.dir, ref S[1454]), ref S[1455]))) > 0d))) { _ = (bd_293 = d_297);
_ = (best_292 = g_294);
}
} } }
if (J.T(best_292)) { double dx_298 = (J.Xn(J.Get(best_292, N.pos, ref S[1456]), ref S[1457]) - J.Xn(J.Get(m_289, N.pos, ref S[1458]), ref S[1459]));
double dz_299 = (J.Zn(J.Get(best_292, N.pos, ref S[1460]), ref S[1461]) - J.Zn(J.Get(m_289, N.pos, ref S[1462]), ref S[1463]));
double d_300 = (J.T(out double t120, Lib.Hypot(dx_298, dz_299)) ? t120 : 1d);
_ = J.Set(J.Tmp(out Val t121, J.Get(m_289, N.dir, ref S[1464])), N.x, ref S[1468], (J.Xn(t121, ref S[1465]) + (((dx_298 / d_300) - J.Xn(J.Get(m_289, N.dir, ref S[1466]), ref S[1467])) * Lib.Min(1d, (J.N(dt_234) * 4d)))));
_ = J.Set(J.Tmp(out Val t122, J.Get(m_289, N.dir, ref S[1469])), N.z, ref S[1473], (J.Zn(t122, ref S[1470]) + (((dz_299 / d_300) - J.Zn(J.Get(m_289, N.dir, ref S[1471]), ref S[1472])) * Lib.Min(1d, (J.N(dt_234) * 4d)))));
double l_301 = (J.T(out double t123, Lib.Hypot(J.Xn(J.Get(m_289, N.dir, ref S[1474]), ref S[1475]), J.Zn(J.Get(m_289, N.dir, ref S[1476]), ref S[1477]))) ? t123 : 1d);
_ = J.Set(J.Tmp(out Val t124, J.Get(m_289, N.dir, ref S[1478])), N.x, ref S[1480], (J.Xn(t124, ref S[1479]) / l_301));
_ = J.Set(J.Tmp(out Val t125, J.Get(m_289, N.dir, ref S[1481])), N.z, ref S[1483], (J.Zn(t125, ref S[1482]) / l_301));
}
}
_ = J.Set(J.Tmp(out Val t126, J.Get(m_289, N.pos, ref S[1484])), N.x, ref S[1489], (J.Xn(t126, ref S[1485]) + ((J.Xn(J.Get(m_289, N.dir, ref S[1486]), ref S[1487]) * J.Gn(m_289, N.speed, ref S[1488])) * J.N(dt_234))));
_ = J.Set(J.Tmp(out Val t127, J.Get(m_289, N.pos, ref S[1490])), N.z, ref S[1495], (J.Zn(t127, ref S[1491]) + ((J.Zn(J.Get(m_289, N.dir, ref S[1492]), ref S[1493]) * J.Gn(m_289, N.speed, ref S[1494])) * J.N(dt_234))));
_ = J.Set(m_289, N.vy, ref S[1497], (J.N(J.Get(m_289, N.vy, ref S[1496])) - (30d * J.N(dt_234))));
_ = J.Set(J.Tmp(out Val t128, J.Get(m_289, N.pos, ref S[1498])), N.y, ref S[1501], (J.Yn(t128, ref S[1499]) + (J.N(J.Get(m_289, N.vy, ref S[1500])) * J.N(dt_234))));
double gy_290 = M_world.groundAt_137(J.Xn(J.Get(m_289, N.pos, ref S[1502]), ref S[1503]), J.Zn(J.Get(m_289, N.pos, ref S[1504]), ref S[1505]), (J.Yn(J.Get(m_289, N.pos, ref S[1506]), ref S[1507]) + 2d));
if (((gy_290 > (-100000000d)) && (J.Yn(J.Get(m_289, N.pos, ref S[1510]), ref S[1511]) < (gy_290 + 1.2d)))) { _ = J.Set(J.Get(m_289, N.pos, ref S[1513]), N.y, ref S[1514], (gy_290 + 1.2d));
if ((J.N(J.Get(m_289, N.vy, ref S[1516])) < (-6d))) { _ = J.Set(m_289, N.vy, ref S[1518], ((-J.N(J.Get(m_289, N.vy, ref S[1517]))) * 0.35d));
_ = J.M(G_235, N.shake, ref S[1519], 0.2d);
} else { _ = J.Set(m_289, N.vy, ref S[1520], 0d);
}
}
_ = J.M(J.Get(J.Get(m_289, N.mesh, ref S[1521]), N.position, ref S[1522]), N.copy, ref S[1523], J.Get(m_289, N.pos, ref S[1524]));
_ = J.M(J.Get(m_289, N.mesh, ref S[1525]), N.rotateOnWorldAxis, ref S[1526], J.M(v3_13, N.set, ref S[1527], J.Z(J.Get(m_289, N.dir, ref S[1528]), ref S[1529]), 0d, (-J.Xn(J.Get(m_289, N.dir, ref S[1530]), ref S[1531]))), ((J.Gn(m_289, N.speed, ref S[1532]) * J.N(dt_234)) / 1.25d));
{ double k_302 = 0d;
for (; (k_302 < 3d); k_302++) { { _ = M_fx.spawn_19(J.Get(m_289, N.pos, ref S[1533]), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (1d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L26, (J.T(k_302) ? 16742954d : 16765040d), 0.6d, 0.7d));
} } }
_ = J.M(self, N.fireAt, ref S[1534], J.Get(m_289, N.pos, ref S[1535]), 0.9d, 0d);
bool boom_291 = ((J.Gn(m_289, N.life, ref S[1537]) <= 0d) || (J.Yn(J.Get(m_289, N.pos, ref S[1540]), ref S[1541]) < (-30d)));
{ Arr t130 = J.It(J.Get(G_235, N.gloomlings, ref S[1542])); for (int it130 = 0; it130 < t130.n; it130++) { Val g_303 = t130.a[it130];
{ if ((((!J.T(J.Get(g_303, N.dead, ref S[1543])) && !J.T(J.M(J.Get(m_289, N.hit, ref S[1544]), N.has, ref S[1545], g_303))) && (Lib.Hypot((J.Xn(J.Get(g_303, N.pos, ref S[1554]), ref S[1555]) - J.Xn(J.Get(m_289, N.pos, ref S[1556]), ref S[1557])), (J.Zn(J.Get(g_303, N.pos, ref S[1558]), ref S[1559]) - J.Zn(J.Get(m_289, N.pos, ref S[1560]), ref S[1561]))) < 2.7d)) && (Math.Abs(((J.Yn(J.Get(g_303, N.pos, ref S[1566]), ref S[1567]) + 0.8d) - J.Yn(J.Get(m_289, N.pos, ref S[1568]), ref S[1569]))) < 4d))) { _ = J.M(J.Get(m_289, N.hit, ref S[1570]), N.add, ref S[1571], g_303);
_ = J.M(g_303, N.damage, ref S[1572], 3d, J.Get(m_289, N.pos, ref S[1573]), G_235, 14d, true);
}
} } }
if (boom_291) { _ = M_fx.burst_22(J.Get(m_289, N.pos, ref S[1574]), J.O(L2, 60d, 16747050d, 11d, 0.9d, 0.9d));
_ = M_fx.burst_22(J.Get(m_289, N.pos, ref S[1575]), J.O(L2, 30d, 16769162d, 6d, 0.6d, 0.6d));
_ = J.M(self, N.fireAt, ref S[1576], J.Get(m_289, N.pos, ref S[1577]), 5d, 3d, true);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(G_235, N.shake, ref S[1578], 0.6d);
_ = M_input.rumble_8(1d, 1d, 300d);
_ = J.M(J.Get(G_235, N.scene, ref S[1579]), N.remove, ref S[1580], J.Get(m_289, N.mesh, ref S[1581]));
_ = J.M(J.Get(self, N.meteors, ref S[1582]), N.splice, ref S[1583], i_288, 1d);
}
} } }
return default(Val);
}
public static Val comboKey_16(Val a_25, Val b_26) => J.M(J.M(J.A(a_25, b_26), N.sort, ref S[1584]), N.join, ref S[1585], "+");
public static Val rockMat_19() => (J.NN(rockM_17) ? rockM_17 : (rockM_17 = M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L18, 9273208d)), false, false)));
public static Val turfMat_20() => (J.NN(turfM_18) ? turfM_18 : (turfM_18 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L27, 16777215d, true)))));
public static Val columnGeo_22(Val r_27, Val h_28) { string key_29 = ((J.S(r_27) + "|") + J.S(h_28));
if (J.T(J.GetK(colGeos_21, key_29))) { return J.GetK(colGeos_21, key_29);
}
Val H_30 = J.Add(h_28, (Val)(2d));
double rows_31 = Math.Ceiling((J.N(H_30) / 0.16d));
Val g_32 = (Val)new Three.CylinderGeometry(1d, 1d, H_30, 40d, rows_31);
Val p_33 = J.Get(J.Get(g_32, N.attributes, ref S[1586]), N.position, ref S[1587]);
_ = J.M(g_32, N.translate, ref S[1588], 0d, ((-J.N(H_30)) / 2d), 0d);
{ double i_34 = 0d;
for (; (i_34 < J.N(J.Get(p_33, N.count, ref S[1590]))); i_34++) { { double x_35 = J.N(J.M(p_33, N.getX, ref S[1591], i_34));
double y_36 = J.N(J.M(p_33, N.getY, ref S[1592], i_34));
double z_37 = J.N(J.M(p_33, N.getZ, ref S[1593], i_34));
double q_38 = Lib.Hypot(x_35, z_37);
if ((q_38 < 0.01d)) { continue;
}
double a_39 = Lib.Atan2(z_37, x_35);
double t_40 = ((-y_36) / J.N(H_30));
double led_41 = Lib.Sin(((y_36 * 3.1d) + (Lib.Sin(((a_39 * 2d) + 1d)) * 0.7d)));
double k_42 = (J.N(r_27) * (((((0.96d + (0.14d * t_40)) + (0.045d * Lib.Sin(((a_39 * 5d) + (y_36 * 0.35d))))) + (0.03d * Lib.Sin(((a_39 * 9d) - (y_36 * 0.8d))))) + (0.05d * Lib.Max((-0.4d), led_41))) - (0.05d * Lib.Max(0d, (1d + (y_36 * 4d))))));
_ = J.M(p_33, N.setXYZ, ref S[1594], i_34, (((x_35 / q_38) * k_42) * Lib.Min(1d, q_38)), y_36, (((z_37 / q_38) * k_42) * Lib.Min(1d, q_38)));
} } }
_ = J.M(g_32, N.computeVertexNormals, ref S[1595]);
return J.SetK(colGeos_21, key_29, g_32);
}
}
}
