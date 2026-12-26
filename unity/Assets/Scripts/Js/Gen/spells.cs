// Written by unity/tools/translate from src/spells.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_spells {
static readonly Site[] S = new Site[1605];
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
static Arr kept169;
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
_ = (range_56 = (J.N(range_56) * (J.T(out double t1, J.Gn(G_59, N.reachMul, ref S[32])) ? t1 : 1d)));
Val consider_66 = J.F2((_4, pos_67, p4_1) => { Val bonus_68 = J.Def(p4_1) ? p4_1 : (Val)(0d);
double dx_69 = (J.Xn(pos_67, ref S[33]) - J.Xn(J.Get(pl_60, N.pos, ref S[34]), ref S[35]));
double dz_70 = (J.Zn(pos_67, ref S[36]) - J.Zn(J.Get(pl_60, N.pos, ref S[37]), ref S[38]));
double d_71 = Lib.Hypot(dx_69, dz_70);
if (((d_71 > J.N(range_56)) || (d_71 < 0.01d))) { return default(Val);
}
double dot_72 = (((dx_69 * fx_62) + (dz_70 * fz_63)) / d_71);
double dy_73 = (J.Yn(pos_67, ref S[39]) - (J.Yn(J.Get(pl_60, N.pos, ref S[40]), ref S[41]) + 1d));
double steep_74 = Lib.Max(0d, (Lib.Atan2(Math.Abs(dy_73), d_71) - 0.45d));
if ((steep_74 > 0.75d)) { return default(Val);
}
double sc_75 = (((J.N(J.Add((Val)(dot_72), bonus_68)) - ((d_71 / J.N(range_56)) * 0.25d)) + (((d_71 < 7d) && (Math.Abs(dy_73) < 3d)) ? 0.35d : 0d)) - (steep_74 * 1.4d));
if ((sc_75 > bestScore_65)) { _ = (bestScore_65 = sc_75);
_ = (best_64 = pos_67);
}
return default(Val);
});
if (!J.T(J.Get(G_59, N.peace, ref S[42]))) { { Arr t2 = J.It(J.Get(G_59, N.gloomlings, ref S[43])); for (int it2 = 0; it2 < t2.n; it2++) { Val g_76 = t2.a[it2];
{ if ((!J.T(J.Get(g_76, N.dead, ref S[44])) && !(J.T(J.Get(g_76, N.boss, ref S[45])) && !J.Eq(J.Get(g_76, N.state, ref S[46]), (Val)("exposed"))))) { _ = J.C(consider_66, J.M(J.M(v3b_14, N.set, ref S[47], J.X(J.Get(g_76, N.pos, ref S[48]), ref S[49]), (J.Yn(J.Get(g_76, N.pos, ref S[50]), ref S[51]) + 0.8d), J.Z(J.Get(g_76, N.pos, ref S[52]), ref S[53])), N.clone, ref S[54]), 0.1d);
}
} } }
}
if (J.T(wantFire_57)) { { Arr t3 = J.It(J.Get(G_59, N.fires, ref S[55])); for (int it3 = 0; it3 < t3.n; it3++) { Val b_77 = t3.a[it3];
{ if (!J.T(J.Get(b_77, N.lit, ref S[56]))) { _ = J.C(consider_66, J.Get(b_77, N.top, ref S[57]), 0.05d);
}
} } }
{ Arr t4 = J.It(J.Get(G_59, N.brambles, ref S[58])); for (int it4 = 0; it4 < t4.n; it4++) { Val b_78 = t4.a[it4];
{ if (J.Eq(J.Get(b_78, N.state, ref S[59]), (Val)(0d))) { _ = J.C(consider_66, J.M(J.M(J.Get(b_78, N.pos, ref S[60]), N.clone, ref S[61]), N.setY, ref S[62], (J.Yn(J.Get(b_78, N.pos, ref S[63]), ref S[64]) + 1.4d)));
}
} } }
}
if (J.T(wantWater_58)) { { Arr t5 = J.It(J.Get(G_59, N.wells, ref S[65])); for (int it5 = 0; it5 < t5.n; it5++) { Val sp_79 = t5.a[it5];
{ if (!J.T(J.Get(sp_79, N.lit, ref S[66]))) { _ = J.C(consider_66, J.Get(sp_79, N.top, ref S[67]), 0.4d);
}
} } }
{ Arr t6 = J.It(J.Get(G_59, N.seeds, ref S[68])); for (int it6 = 0; it6 < t6.n; it6++) { Val sd_80 = t6.a[it6];
{ if (!J.T(J.Get(sd_80, N.grown, ref S[69]))) { _ = J.C(consider_66, J.M(J.M(J.Get(sd_80, N.pos, ref S[70]), N.clone, ref S[71]), N.setY, ref S[72], (J.Yn(J.Get(sd_80, N.pos, ref S[73]), ref S[74]) + 0.6d)), 0.35d);
}
} } }
{ Arr t7 = J.It(J.Get(G_59, N.brambles, ref S[75])); for (int it7 = 0; it7 < t7.n; it7++) { Val b_81 = t7.a[it7];
{ if (J.Eq(J.Get(b_81, N.state, ref S[76]), (Val)(1d))) { _ = J.C(consider_66, J.M(J.M(J.Get(b_81, N.pos, ref S[77]), N.clone, ref S[78]), N.setY, ref S[79], (J.Yn(J.Get(b_81, N.pos, ref S[80]), ref S[81]) + 1.4d)));
}
} } }
}
_ = J.M(J.Get(G_59, N.quests, ref S[82]), N.targets, ref S[83], consider_66, wantFire_57, wantWater_58);
_ = J.M(J.Get(G_59, N.wonders, ref S[84]), N.targets, ref S[85], consider_66, wantFire_57, wantWater_58);
_ = J.M(J.Get(G_59, N.cinder, ref S[86]), N.targets, ref S[87], consider_66, wantFire_57, wantWater_58);
_ = J.M(J.Get(G_59, N.cisles, ref S[88]), N.targets, ref S[89], consider_66, wantFire_57, wantWater_58);
{ Arr t8 = J.It(J.Get(G_59, N.extras, ref S[90])); for (int it8 = 0; it8 < t8.n; it8++) { Val m_82 = t8.a[it8];
{ _ = J.M(m_82, N.targets, ref S[91], consider_66, wantFire_57, wantWater_58);
} } }
_ = J.M(J.Get(G_59, N.home, ref S[92]), N.targets, ref S[93], consider_66, wantFire_57, wantWater_58);
_ = J.Set(self, N.lastAim, ref S[95], (J.T(best_64) ? J.M(best_64, N.clone, ref S[94]) : Val.Null));
return best_64;
}
public static Val Spells_24_faceTo(Val self, Val t_83) { Val pl_84 = J.Get(J.Get(self, N.G, ref S[96]), N.player, ref S[97]);
if (J.T(t_83)) { _ = J.Set(pl_84, N.yaw, ref S[104], Lib.Atan2((J.Xn(t_83, ref S[98]) - J.Xn(J.Get(pl_84, N.pos, ref S[99]), ref S[100])), (J.Zn(t_83, ref S[101]) - J.Zn(J.Get(pl_84, N.pos, ref S[102]), ref S[103]))));
}
return default(Val);
}
public static Val Spells_24_cast(Val self, Val kind_85) { Val G_86 = default(Val);
Val pl_87 = default(Val);
if ((J.N(J.GetK(J.Get(self, N.cd, ref S[106]), kind_85)) > 0d)) { return (Val)(false);
}
G_86 = J.Get(self, N.G, ref S[107]);
pl_87 = J.Get(G_86, N.player, ref S[108]);
_ = J.SetK(J.Get(self, N.cd, ref S[116]), kind_85, ((J.N(J.GetK(COOLDOWN_15, kind_85)) * ((J.Eq(kind_85, (Val)("gale")) && J.T((J.NN(out Val t10, J.Get(G_86, N.charms, ref S[110])) ? J.M(t10, N.on, ref S[111], "brass") : default(Val)))) ? 0.5d : 1d)) * (((J.T((J.NN(out Val t11, J.Get(G_86, N.charms, ref S[112])) ? J.M(t11, N.on, ref S[113], "prismc") : default(Val))) && J.T(J.Get(self, N.kind, ref S[114]))) && !J.Eq(J.Get(self, N.kind, ref S[115]), kind_85)) ? 0.7d : 1d)));
_ = J.Set(J.GetK(J.Get(G_86, N.wisps, ref S[118]), kind_85), N.pulse, ref S[119], 1d);
_ = J.Set(self, N.kind, ref S[120], kind_85);
if (J.NN(out Val t13, J.Get(G_86, N.echo, ref S[121]))) { _ = J.M(t13, N.cast, ref S[122], kind_85); }
if ((((((J.Eq(kind_85, (Val)("tide")) && !J.T(J.Get(self, N.echoing, ref S[123]))) && J.T((J.NN(out Val t14, J.Get(G_86, N.charms, ref S[124])) ? J.M(t14, N.on, ref S[125], "maw") : default(Val)))) && !J.T(J.Get(pl_87, N.grounded, ref S[126]))) && !J.T(J.Get(pl_87, N.bubbleHop, ref S[127]))) && !J.T((J.NN(out Val t15, J.Get(G_86, N.ray, ref S[128])) ? J.Get(t15, N.riding, ref S[129]) : default(Val))))) { _ = J.Set(pl_87, N.bubbleHop, ref S[130], true);
_ = J.Set(J.Get(pl_87, N.vel, ref S[134]), N.y, ref S[135], Lib.Max(J.Yn(J.Get(pl_87, N.vel, ref S[132]), ref S[133]), 9.5d));
_ = J.Set(pl_87, N.gliding, ref S[136], false);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[137]), J.O(L2, 18d, 13169919d, 3d, 0.5d, 0.4d));
}
if (((!J.T(J.Get(self, N.echoing, ref S[138])) && J.T((J.NN(out Val t17, J.Get(G_86, N.charms, ref S[139])) ? J.M(t17, N.on, ref S[140], "kettle") : default(Val)))) && !J.T((J.NN(out Val t18, J.Get(G_86, N.ray, ref S[141])) ? J.Get(t18, N.riding, ref S[142]) : default(Val))))) { if (J.T(J.Get(pl_87, N.grounded, ref S[143]))) { _ = J.Set(pl_87, N.steamHop, ref S[144], false);
}
if (J.Eq(kind_85, (Val)("tide"))) { _ = J.Set(self, N.tideAt, ref S[146], J.Get(G_86, N.time, ref S[145]));
} else if (((J.Eq(kind_85, (Val)("ember")) && ((J.N(J.Get(G_86, N.time, ref S[149])) - J.N((J.NN(out Val t20, J.Get(self, N.tideAt, ref S[150])) ? t20 : (Val)((-9d))))) < 1.5d)) && !J.T(J.Get(pl_87, N.steamHop, ref S[151])))) { _ = J.Set(self, N.tideAt, ref S[152], (-9d));
_ = J.Set(pl_87, N.steamHop, ref S[154], !J.T(J.Get(pl_87, N.grounded, ref S[153])));
_ = J.Set(J.Get(pl_87, N.vel, ref S[158]), N.y, ref S[159], Lib.Max(J.Yn(J.Get(pl_87, N.vel, ref S[156]), ref S[157]), 15d));
_ = J.Set(pl_87, N.grounded, ref S[160], false);
_ = J.Set(pl_87, N.standingOn, ref S[161], Val.Null);
_ = J.Set(pl_87, N.gliding, ref S[162], false);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[163]), J.O(L3, 26d, 15790320d, 4d, 0.7d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("gust"), 1d);
}

}
bool evo_88 = !!J.T((J.NN(out Val t22, J.Get(J.Get(G_86, N.state, ref S[164]), N.evo, ref S[165])) ? J.GetK(t22, kind_85) : default(Val)));
Val bond_89(double n_90) => (J.T(out Val t23, (Val)(!J.T(J.Get(self, N.echoing, ref S[166])))) ? (J.NN(out Val t24, J.Get(G_86, N.bond, ref S[167])) ? J.M(t24, N.gain, ref S[168], kind_85, n_90) : default(Val)) : t23);
if (J.Eq(kind_85, (Val)("ember"))) { Val t_91 = J.M(self, N.aim, ref S[169], 34d, true);
_ = J.M(self, N.faceTo, ref S[170], t_91);
Val f_92 = J.M(pl_87, N.facing, ref S[171]);
Val from_93 = (Val)new Three.Vector3((J.Xn(J.Get(pl_87, N.pos, ref S[172]), ref S[173]) + (J.Xn(f_92, ref S[174]) * 0.9d)), (J.Yn(J.Get(pl_87, N.pos, ref S[175]), ref S[176]) + 1.35d), (J.Zn(J.Get(pl_87, N.pos, ref S[177]), ref S[178]) + (J.Zn(f_92, ref S[179]) * 0.9d)));
Val dir_94 = (J.T(t_91) ? J.M(J.M(J.M(t_91, N.clone, ref S[180]), N.sub, ref S[181], from_93), N.normalize, ref S[182]) : J.M((Val)new Three.Vector3(J.X(f_92, ref S[183]), 0.02d, J.Z(f_92, ref S[184])), N.normalize, ref S[185]));
Val spr_95 = M_fx.spellOrb_26((evo_88 ? 16765024d : 16752704d), (evo_88 ? 2.4d : 1.8d));
_ = J.M(J.Get(G_86, N.scene, ref S[186]), N.add, ref S[187], spr_95);
_ = J.M(J.Get(self, N.bolts, ref S[188]), N.push, ref S[189], J.O(L4, from_93, J.M(J.M(dir_94, N.clone, ref S[190]), N.multiplyScalar, ref S[191], 34d), 1.4d, spr_95));
if (evo_88) { { Arr t25 = (kept169 ??= J.It(J.A((-0.16d), 0.16d))); for (int it25 = 0; it25 < t25.n; it25++) { Val a_96 = t25.a[it25];
{ double c_97 = Lib.Cos(J.N(a_96));
double sn_98 = Lib.Sin(J.N(a_96));
Val d_99 = J.M((Val)new Three.Vector3(((J.Xn(dir_94, ref S[192]) * c_97) - (J.Zn(dir_94, ref S[193]) * sn_98)), J.Y(dir_94, ref S[194]), ((J.Xn(dir_94, ref S[195]) * sn_98) + (J.Zn(dir_94, ref S[196]) * c_97))), N.normalize, ref S[197]);
Val sp_100 = M_fx.spellOrb_26(16742954d, 1.3d);
_ = J.M(J.Get(G_86, N.scene, ref S[198]), N.add, ref S[199], sp_100);
_ = J.M(J.Get(self, N.bolts, ref S[200]), N.push, ref S[201], J.O(L5, J.M(from_93, N.clone, ref S[202]), J.M(d_99, N.multiplyScalar, ref S[203], 30d), 1.1d, sp_100, true));
} } }
}
if (J.T(t_91)) { _ = bond_89(1d);
}
_ = J.M(pl_87, N.oneShot, ref S[204], "Spellcast_Shoot", 0.3d, 2.2d);
_ = M_audio.sfx_20((Val)("ember"), 1d);
_ = M_input.rumble_8(0.2d, 0.4d, 60d);
} else if (J.Eq(kind_85, (Val)("gale"))) { double reach_101 = (evo_88 ? 15d : 11d);
Val t_102 = J.M(self, N.aim, ref S[205], reach_101, false);
_ = J.M(self, N.faceTo, ref S[206], t_102);
Val f_103 = J.M(J.M(pl_87, N.facing, ref S[207]), N.clone, ref S[208]);
_ = bond_89((J.T(t_102) ? 1d : 0.4d));
_ = J.M(pl_87, N.oneShot, ref S[209], "Spellcast_Shoot", 0.35d, 1.8d);
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_input.rumble_8(0.4d, 0.2d, 120d);
if (J.T((J.NN(out Val t26, J.Get(G_86, N.ray, ref S[210])) ? J.Get(t26, N.riding, ref S[211]) : default(Val)))) { _ = J.Set(J.Get(G_86, N.ray, ref S[213]), N.boost, ref S[214], (evo_88 ? 18d : 13d));
}
{ double i_105 = 0d;
for (; (i_105 < 46d); i_105++) { { double sp_106 = 0.5d;
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[215], (J.Xn(J.Get(pl_87, N.pos, ref S[216]), ref S[217]) + J.Xn(f_103, ref S[218])), ((J.Yn(J.Get(pl_87, N.pos, ref S[219]), ref S[220]) + 0.6d) + (Lib.Random() * 1.6d)), (J.Zn(J.Get(pl_87, N.pos, ref S[221]), ref S[222]) + J.Zn(f_103, ref S[223]))), J.O(L6, ((J.Xn(f_103, ref S[224]) + ((Lib.Random() - 0.5d) * sp_106)) * (14d + (Lib.Random() * 14d))), ((Lib.Random() - 0.3d) * 4d), ((J.Zn(f_103, ref S[225]) + ((Lib.Random() - 0.5d) * sp_106)) * (14d + (Lib.Random() * 14d)))), J.O(L7, (J.T((i_105 % 3d)) ? 9429247d : 15268863d), 0.55d, 0.45d, 2.5d));
} } }
{ Arr t28 = J.It(J.Get(G_86, N.gloomlings, ref S[226])); for (int it28 = 0; it28 < t28.n; it28++) { Val g_107 = t28.a[it28];
{ if (J.T(J.Get(g_107, N.dead, ref S[227]))) { continue;
}
double dx_108 = (J.Xn(J.Get(g_107, N.pos, ref S[228]), ref S[229]) - J.Xn(J.Get(pl_87, N.pos, ref S[230]), ref S[231]));
double dz_109 = (J.Zn(J.Get(g_107, N.pos, ref S[232]), ref S[233]) - J.Zn(J.Get(pl_87, N.pos, ref S[234]), ref S[235]));
double d_110 = Lib.Hypot(dx_108, dz_109);
if ((((d_110 < reach_101) && ((((dx_108 * J.Xn(f_103, ref S[238])) + (dz_109 * J.Zn(f_103, ref S[239]))) / (J.T(out double t30, d_110) ? t30 : 1d)) > 0.45d)) && (Math.Abs((J.Yn(J.Get(g_107, N.pos, ref S[244]), ref S[245]) - J.Yn(J.Get(pl_87, N.pos, ref S[246]), ref S[247]))) < 8d))) { if (((J.Gn(g_107, N.soak, ref S[249]) > 0d) && (J.N(J.Get(g_107, N.frozen, ref S[251])) <= 0d))) { _ = J.M(g_107, N.freeze, ref S[252], G_86);
} else if ((J.N(J.Get(g_107, N.frozen, ref S[254])) <= 0d)) { _ = J.M(J.Get(g_107, N.vel, ref S[255]), N.set, ref S[256], (J.Xn(f_103, ref S[257]) * 19d), 9d, (J.Zn(f_103, ref S[258]) * 19d));
_ = J.Set(g_107, N.air, ref S[259], true);
_ = J.Set(g_107, N.stun, ref S[261], Lib.Max(J.Gn(g_107, N.stun, ref S[260]), 1.5d));
_ = J.Set(g_107, N.hitT, ref S[262], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
}

}
} } }
{ Arr t31 = J.It(J.Get(self, N.whirls, ref S[263])); for (int it31 = 0; it31 < t31.n; it31++) { Val w_111 = t31.a[it31];
{ double dx_112 = (J.Xn(J.Get(w_111, N.pos, ref S[264]), ref S[265]) - J.Xn(J.Get(pl_87, N.pos, ref S[266]), ref S[267]));
double dz_113 = (J.Zn(J.Get(w_111, N.pos, ref S[268]), ref S[269]) - J.Zn(J.Get(pl_87, N.pos, ref S[270]), ref S[271]));
double d_114 = Lib.Hypot(dx_112, dz_113);
if (((d_114 < 12d) && ((((dx_112 * J.Xn(f_103, ref S[274])) + (dz_113 * J.Zn(f_103, ref S[275]))) / (J.T(out double t33, d_114) ? t33 : 1d)) > 0.4d))) { _ = J.M(J.Get(w_111, N.drift, ref S[276]), N.set, ref S[277], (J.Xn(f_103, ref S[278]) * 6d), 0d, (J.Zn(f_103, ref S[279]) * 6d));
}
} } }
{ Arr t34 = J.It(J.Get(self, N.meteors, ref S[280])); for (int it34 = 0; it34 < t34.n; it34++) { Val m_115 = t34.a[it34];
{ double dx_116 = (J.Xn(J.Get(m_115, N.pos, ref S[281]), ref S[282]) - J.Xn(J.Get(pl_87, N.pos, ref S[283]), ref S[284]));
double dz_117 = (J.Zn(J.Get(m_115, N.pos, ref S[285]), ref S[286]) - J.Zn(J.Get(pl_87, N.pos, ref S[287]), ref S[288]));
if ((Lib.Hypot(dx_116, dz_117) < 10d)) { _ = J.M(J.Get(m_115, N.dir, ref S[289]), N.set, ref S[290], J.X(f_103, ref S[291]), 0d, J.Z(f_103, ref S[292]));
_ = J.Set(m_115, N.speed, ref S[294], (J.Gn(m_115, N.speed, ref S[293]) + 6d));
}
} } }
Val wm_104 = J.Get(M_world.world_156, N.windmill, ref S[295]);
if ((J.T(wm_104) && (Lib.Hypot((J.Xn(J.Get(wm_104, N.position, ref S[304]), ref S[305]) - J.Xn(J.Get(pl_87, N.pos, ref S[306]), ref S[307])), (J.Zn(J.Get(wm_104, N.position, ref S[308]), ref S[309]) - J.Zn(J.Get(pl_87, N.pos, ref S[310]), ref S[311]))) < 20d))) { _ = J.M(G_86, N.spinWindmill, ref S[312]);
}
{ Arr t35 = J.It(J.Get(G_86, N.mills, ref S[313])); for (int it35 = 0; it35 < t35.n; it35++) { Val m_118 = t35.a[it35];
{ if ((Lib.Hypot((J.Xn(m_118, ref S[320]) - J.Xn(J.Get(pl_87, N.pos, ref S[321]), ref S[322])), (J.Zn(m_118, ref S[323]) - J.Zn(J.Get(pl_87, N.pos, ref S[324]), ref S[325]))) < 18d)) { _ = J.Set(m_118, N.spin, ref S[326], 16d);
_ = J.Set(J.Get(m_118, N.vent, ref S[328]), N.timer, ref S[329], 14d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
_ = J.M(G_86, N.hintOnce, ref S[330], "mill", "The windmill drives the vent beside it, but only while it spins. Hurry.", 7d);
}
} } }
_ = J.M(J.Get(G_86, N.quests, ref S[331]), N.gust, ref S[332], pl_87, f_103);
_ = J.M(J.Get(G_86, N.wonders, ref S[333]), N.gust, ref S[334], pl_87, f_103);
_ = J.M(J.Get(G_86, N.cisles, ref S[335]), N.gust, ref S[336], pl_87, f_103);
{ Arr t37 = J.It(J.Get(G_86, N.extras, ref S[337])); for (int it37 = 0; it37 < t37.n; it37++) { Val m_119 = t37.a[it37];
{ if (J.NN(out Val t38, J.Get(m_119, N.gust, ref S[338]))) { _ = J.CS(t38, m_119, pl_87, f_103); }
} } }
_ = J.M(J.Get(G_86, N.home, ref S[339]), N.gust, ref S[340], pl_87, f_103);
if (J.NN(out Val t39, J.Get(G_86, N.missions, ref S[341]))) { _ = J.M(t39, N.gust, ref S[342], pl_87, f_103); }
{ Arr t40 = J.It(J.Get(G_86, N.chimes, ref S[343])); for (int it40 = 0; it40 < t40.n; it40++) { Val c_120 = t40.a[it40];
{ double dx_121 = (J.Xn(J.Get(c_120, N.pos, ref S[344]), ref S[345]) - J.Xn(J.Get(pl_87, N.pos, ref S[346]), ref S[347]));
double dz_122 = (J.Zn(J.Get(c_120, N.pos, ref S[348]), ref S[349]) - J.Zn(J.Get(pl_87, N.pos, ref S[350]), ref S[351]));
double d_123 = Lib.Hypot(dx_121, dz_122);
if ((((!J.T(J.Get(c_120, N.lit, ref S[352])) && (d_123 < 14d)) && (Math.Abs((J.Yn(J.Get(c_120, N.pos, ref S[357]), ref S[358]) - J.Yn(J.Get(pl_87, N.pos, ref S[359]), ref S[360]))) < 9d)) && ((d_123 < 3d) || ((((dx_121 * J.Xn(f_103, ref S[363])) + (dz_122 * J.Zn(f_103, ref S[364]))) / d_123) > 0.3d)))) { _ = J.M(c_120, N.ring, ref S[365], G_86);
}
} } }
if ((!J.T(J.Get(pl_87, N.grounded, ref S[366])) && ((J.T(out double t42, J.N(J.Get(pl_87, N.gustJumped, ref S[368]))) ? t42 : 0d) < (evo_88 ? 2d : 1d)))) { _ = J.Set(pl_87, N.gustJumped, ref S[370], ((J.T(out double t43, J.N(J.Get(pl_87, N.gustJumped, ref S[369]))) ? t43 : 0d) + 1d));
_ = J.Set(J.Get(pl_87, N.vel, ref S[375]), N.y, ref S[376], Lib.Max(J.Yn(J.Get(pl_87, N.vel, ref S[372]), ref S[373]), (J.T(out double t45, J.Gn(G_86, N.hopV, ref S[374])) ? t45 : 10.5d)));
_ = J.Set(pl_87, N.launched, ref S[377], true);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[378]), J.O(L8, 14d, 13629183d, 5d, 0.4d, 0.4d, true));
}
} else if (J.Eq(kind_85, (Val)("terra"))) { Val t_124 = default(Val);
t_124 = J.M(self, N.aim, ref S[379], (J.Eq(J.Get(G_86, N.level, ref S[380]), (Val)("tee")) ? 13d : 8d), false);
double x_125 = J.Xn(J.Get(pl_87, N.pos, ref S[381]), ref S[382]);
double z_126 = J.Zn(J.Get(pl_87, N.pos, ref S[383]), ref S[384]);
bool under_127 = true;
if (J.T(t_124)) { _ = J.M(self, N.faceTo, ref S[385], t_124);
_ = (x_125 = J.Xn(t_124, ref S[386]));
_ = (z_126 = J.Zn(t_124, ref S[387]));
_ = (under_127 = false);
}
if ((J.T(t_124) && J.T(J.M(J.Get(G_86, N.extras, ref S[388]), N.some, ref S[389], J.F1((_8, m_129) => (J.NN(out Val t46, J.Get(m_129, N.terraAt, ref S[390])) ? J.CS(t46, m_129, t_124) : default(Val))))))) { _ = J.M(pl_87, N.oneShot, ref S[391], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_89(1d);
return (Val)(true);
}
if ((!J.T(t_124) && J.T(J.M(J.Get(G_86, N.extras, ref S[392]), N.some, ref S[393], J.F1((_9, m_130) => (J.NN(out Val t47, J.Get(m_130, N.terraHere, ref S[394])) ? J.CS(t47, m_130, J.Get(pl_87, N.pos, ref S[395])) : default(Val))))))) { _ = J.M(pl_87, N.oneShot, ref S[396], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_89(0.4d);
return (Val)(true);
}
double gy_128 = M_world.groundAt_132(x_125, z_126, (J.Yn(J.Get(pl_87, N.pos, ref S[397]), ref S[398]) + 0.5d));
if (((gy_128 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_87, N.pos, ref S[401]), ref S[402]) - gy_128) > 14d))) { _ = J.Set(J.Get(self, N.cd, ref S[404]), N.terra, ref S[405], 0.3d);
_ = M_fx.burst_22(J.Get(pl_87, N.pos, ref S[406]), J.O(L2, 8d, 11985770d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.stone, ref S[407], x_125, gy_128, z_126);
_ = J.M(pl_87, N.oneShot, ref S[408], "Spellcast_Raise", 0.4d, 1.8d);
_ = bond_89((under_127 ? 0.4d : 1d));
if (!under_127) { { Arr t49 = J.It(J.Get(G_86, N.gloomlings, ref S[409])); for (int it49 = 0; it49 < t49.n; it49++) { Val g_131 = t49.a[it49];
{ if (((!J.T(J.Get(g_131, N.dead, ref S[410])) && (Lib.Hypot((J.Xn(J.Get(g_131, N.pos, ref S[415]), ref S[416]) - x_125), (J.Zn(J.Get(g_131, N.pos, ref S[417]), ref S[418]) - z_126)) < (evo_88 ? 3d : 2.4d))) && (Math.Abs((J.Yn(J.Get(g_131, N.pos, ref S[421]), ref S[422]) - gy_128)) < 3d))) { _ = J.M(g_131, N.damage, ref S[423], 2d, J.M(v3_13, N.set, ref S[424], x_125, 0d, z_126), G_86, 2d);
if (!J.T(J.Get(g_131, N.dead, ref S[425]))) { _ = J.M(J.Get(g_131, N.vel, ref S[426]), N.set, ref S[427], 0d, 15d, 0d);
_ = J.Set(g_131, N.air, ref S[428], true);
}
}
} } }
}
if (evo_88) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[429], x_125, (gy_128 + 0.3d), z_126), J.O(L8, 40d, 15007642d, 11d, 0.5d, 0.5d, true));
{ Arr t50 = J.It(J.Get(G_86, N.gloomlings, ref S[430])); for (int it50 = 0; it50 < t50.n; it50++) { Val g_132 = t50.a[it50];
{ if ((J.T(J.Get(g_132, N.dead, ref S[431])) || J.T(J.Get(g_132, N.boss, ref S[432])))) { continue;
}
double dx_133 = (J.Xn(J.Get(g_132, N.pos, ref S[433]), ref S[434]) - x_125);
double dz_134 = (J.Zn(J.Get(g_132, N.pos, ref S[435]), ref S[436]) - z_126);
double d_135 = Lib.Hypot(dx_133, dz_134);
if ((((d_135 >= (under_127 ? 0d : 3d)) && (d_135 < 6d)) && (Math.Abs((J.Yn(J.Get(g_132, N.pos, ref S[439]), ref S[440]) - gy_128)) < 3d))) { _ = J.M(g_132, N.damage, ref S[441], 1d, J.M(v3_13, N.set, ref S[442], x_125, 0d, z_126), G_86, 10d);
if (!J.T(J.Get(g_132, N.dead, ref S[443]))) { _ = J.Set(J.Get(g_132, N.vel, ref S[445]), N.y, ref S[446], 8d);
_ = J.Set(g_132, N.air, ref S[447], true);
_ = J.Set(g_132, N.stun, ref S[449], Lib.Max(J.Gn(g_132, N.stun, ref S[448]), 1d));
}
}
} } }
}
} else if (J.Eq(kind_85, (Val)("tide"))) { Val t_136 = J.M(self, N.aim, ref S[450], 26d, false, true);
_ = J.M(self, N.faceTo, ref S[451], t_136);
Val f_137 = J.M(pl_87, N.facing, ref S[452]);
Val from_138 = (Val)new Three.Vector3((J.Xn(J.Get(pl_87, N.pos, ref S[453]), ref S[454]) + (J.Xn(f_137, ref S[455]) * 0.8d)), (J.Yn(J.Get(pl_87, N.pos, ref S[456]), ref S[457]) + 1.5d), (J.Zn(J.Get(pl_87, N.pos, ref S[458]), ref S[459]) + (J.Zn(f_137, ref S[460]) * 0.8d)));
Val to_139 = (J.T(t_136) ? J.M(t_136, N.clone, ref S[461]) : (Val)new Three.Vector3((J.Xn(J.Get(pl_87, N.pos, ref S[462]), ref S[463]) + (J.Xn(f_137, ref S[464]) * 9d)), J.Y(J.Get(pl_87, N.pos, ref S[465]), ref S[466]), (J.Zn(J.Get(pl_87, N.pos, ref S[467]), ref S[468]) + (J.Zn(f_137, ref S[469]) * 9d))));
double dx_140 = (J.Xn(to_139, ref S[470]) - J.Xn(from_138, ref S[471]));
double dz_141 = (J.Zn(to_139, ref S[472]) - J.Zn(from_138, ref S[473]));
double T_142 = Lib.Max(0.4d, (Lib.Hypot(dx_140, dz_141) / 20d));
double gr_143 = 26d;
Val spr_144 = M_fx.spellOrb_26(6990079d, (evo_88 ? 2.2d : 1.6d));
_ = J.M(J.Get(G_86, N.scene, ref S[474]), N.add, ref S[475], spr_144);
if (J.T(t_136)) { _ = bond_89(1d);
}
_ = J.M(J.Get(self, N.splashes, ref S[476]), N.push, ref S[477], J.O(L9, from_138, (Val)new Three.Vector3((dx_140 / T_142), (((J.Yn(to_139, ref S[478]) - J.Yn(from_138, ref S[479])) + (((0.5d * gr_143) * T_142) * T_142)) / T_142), (dz_141 / T_142)), 3.5d, spr_144, (evo_88 ? 4d : 3d), (evo_88 ? 1d : 0d)));
_ = J.M(pl_87, N.oneShot, ref S[480], "Throw", 0.35d, 2d);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = M_input.rumble_8(0.2d, 0.3d, 60d);
}



return (Val)(true);
}
public static Val Spells_24_waterAt(Val self, Val pos_145, Val r_146) { Val G_147 = J.Get(self, N.G, ref S[481]);
bool hit_148 = false;
bool near_149(Val q_150, Val rr_151, double dy_152) => ((Lib.Hypot((J.Xn(q_150, ref S[486]) - J.Xn(pos_145, ref S[487])), (J.Zn(q_150, ref S[488]) - J.Zn(pos_145, ref S[489]))) < J.N(rr_151)) && (Math.Abs((J.Yn(q_150, ref S[492]) - J.Yn(pos_145, ref S[493]))) < dy_152));
{ Arr t52 = J.It(J.Get(G_147, N.wells, ref S[494])); for (int it52 = 0; it52 < t52.n; it52++) { Val sp_153 = t52.a[it52];
{ if ((!J.T(J.Get(sp_153, N.lit, ref S[495])) && near_149(J.Get(sp_153, N.pos, ref S[496]), r_146, 5d))) { _ = J.M(sp_153, N.wake, ref S[497], G_147);
_ = (hit_148 = true);
}
} } }
{ Arr t53 = J.It(J.Get(G_147, N.seeds, ref S[498])); for (int it53 = 0; it53 < t53.n; it53++) { Val sd_154 = t53.a[it53];
{ if ((!J.T(J.Get(sd_154, N.grown, ref S[499])) && near_149(J.Get(sd_154, N.pos, ref S[500]), r_146, 5d))) { _ = J.M(sd_154, N.grow, ref S[501], G_147);
_ = (hit_148 = true);
}
} } }
{ Arr t54 = J.It(J.Get(G_147, N.brambles, ref S[502])); for (int it54 = 0; it54 < t54.n; it54++) { Val b_155 = t54.a[it54];
{ if ((near_149(J.Get(b_155, N.pos, ref S[503]), J.Add(r_146, (Val)(1d)), 5d) && J.T(J.M(b_155, N.douse, ref S[504])))) { _ = (hit_148 = true);
}
} } }
{ Arr t55 = J.It(J.Get(G_147, N.gloomlings, ref S[505])); for (int it55 = 0; it55 < t55.n; it55++) { Val g_156 = t55.a[it55];
{ if ((!J.T(J.Get(g_156, N.dead, ref S[506])) && near_149(J.Get(g_156, N.pos, ref S[507]), J.Add(r_146, (Val)(0.6d)), 5d))) { _ = J.Set(g_156, N.soak, ref S[508], 5d);
_ = J.Set(g_156, N.hitT, ref S[509], 0.2d);
_ = (hit_148 = true);
if ((J.T((J.NN(out Val t56, J.Get(G_147, N.charms, ref S[510])) ? J.M(t56, N.on, ref S[511], "rime") : default(Val))) && !(J.N(J.Get(g_156, N.frozen, ref S[513])) > 0d))) { _ = J.M(g_156, N.freeze, ref S[514], G_147);
}
}
} } }
if (J.T(J.M(J.Get(G_147, N.quests, ref S[515]), N.waterAt, ref S[516], pos_145, r_146))) { _ = (hit_148 = true);
}
if (J.T(J.M(J.Get(G_147, N.wonders, ref S[517]), N.waterAt, ref S[518], pos_145, r_146))) { _ = (hit_148 = true);
}
if (J.T(J.M(J.Get(G_147, N.cinder, ref S[519]), N.waterAt, ref S[520], pos_145, r_146))) { _ = (hit_148 = true);
}
if (J.T(J.M(J.Get(G_147, N.cisles, ref S[521]), N.waterAt, ref S[522], pos_145, r_146))) { _ = (hit_148 = true);
}
{ Arr t57 = J.It(J.Get(G_147, N.extras, ref S[523])); for (int it57 = 0; it57 < t57.n; it57++) { Val m_157 = t57.a[it57];
{ if (J.T(J.M(m_157, N.waterAt, ref S[524], pos_145, r_146))) { _ = (hit_148 = true);
}
} } }
if (J.T(J.M(J.Get(G_147, N.home, ref S[525]), N.waterAt, ref S[526], pos_145, r_146))) { _ = (hit_148 = true);
}
{ Arr t58 = J.It(J.Get(self, N.whirls, ref S[527])); for (int it58 = 0; it58 < t58.n; it58++) { Val w_158 = t58.a[it58];
{ if (near_149(J.Get(w_158, N.pos, ref S[528]), J.Add(r_146, (Val)(2d)), 16d)) { _ = J.Set(w_158, N.life, ref S[530], Lib.Min(J.Gn(w_158, N.life, ref S[529]), 0.05d));
_ = M_fx.burst_22(J.M(J.M(J.Get(w_158, N.pos, ref S[531]), N.clone, ref S[532]), N.setY, ref S[533], (J.Yn(J.Get(w_158, N.pos, ref S[534]), ref S[535]) + 2d)), J.O(L3, 50d, 15267071d, 7d, 1.2d, 0.9d, 4d));
_ = (hit_148 = true);
}
} } }
return (Val)(hit_148);
}
public static Val Spells_24_stone(Val self, Val x_159, Val gy_160, Val z_161) { Val G_162 = J.Get(self, N.G, ref S[536]);
bool evo_163 = !!J.T((J.NN(out Val t59, J.Get(J.Get(G_162, N.state, ref S[537]), N.evo, ref S[538])) ? J.Get(t59, N.terra, ref S[539]) : default(Val)));
_ = J.MN(self, N.raisePillar, ref S[540], J.L(x_159, gy_160, z_161, 4.7d, (evo_163 ? 2.3d : 1.75d), ((evo_163 ? 16d : 11d) * (J.T((J.NN(out Val t60, J.Get(G_162, N.charms, ref S[541])) ? J.M(t60, N.on, ref S[542], "acorn") : default(Val))) ? 2d : 1d)), ((evo_163 ? 4d : 3d) + (J.T((J.NN(out Val t61, J.Get(G_162, N.charms, ref S[543])) ? J.M(t61, N.on, ref S[544], "mill") : default(Val))) ? 1d : 0d))));
return default(Val);
}
public static Val Spells_24_raisePillar(Val self, Val[] v13) { Val x_164 = J.Arg(v13, 0);
Val gy_165 = J.Arg(v13, 1);
Val z_166 = J.Arg(v13, 2);
Val h_167 = J.Arg(v13, 3);
Val r_168 = J.Arg(v13, 4);
Val life_169 = J.Arg(v13, 5);
Val max_170 = J.Def(J.Arg(v13, 6)) ? J.Arg(v13, 6) : (Val)(3d);
Val G_171 = J.Get(self, N.G, ref S[545]);
Val up_172 = J.M(J.Get(self, N.pillars, ref S[546]), N.filter, ref S[547], J.F1((_14, p_177) => (Val)((J.Gn(p_177, N.life, ref S[549]) > 0d))));
if ((J.Len(up_172) >= J.N(max_170))) { _ = J.Set(J.At(up_172, 0d), N.life, ref S[551], Lib.Min(J.Gn(J.At(up_172, 0d), N.life, ref S[550]), 0.01d));
}
Val geo_173 = columnGeo_22(r_168, h_167);
Val mesh_174 = (Val)new Three.Mesh(geo_173, rockMat_19());
_ = J.Set(mesh_174, N.castShadow, ref S[552], true);
_ = J.Set(mesh_174, N.receiveShadow, ref S[553], true);
_ = J.Set(J.Get(mesh_174, N.rotation, ref S[555]), N.y, ref S[556], (Lib.Random() * 6d));
_ = J.M(J.Get(mesh_174, N.position, ref S[557]), N.set, ref S[558], x_164, gy_165, z_166);
_ = J.M(J.Get(G_171, N.scene, ref S[559]), N.add, ref S[560], mesh_174);
Val cap_175 = (Val)new Three.Mesh(turfGeo_23, turfMat_20());
_ = J.M(J.Get(cap_175, N.scale, ref S[561]), N.set, ref S[562], r_168, 1d, r_168);
_ = J.M(mesh_174, N.add, ref S[563], cap_175);
Val p_176 = J.O(L10, x_164, z_166, r_168, gy_165, gy_165, J.Add(gy_165, h_167), (J.N(h_167) / 0.32d), true, (J.N(gy_165) - 1d), life_169, mesh_174, true);
_ = J.M(J.Get(G_171, N.platforms, ref S[564]), N.push, ref S[565], p_176);
_ = J.M(J.Get(self, N.pillars, ref S[566]), N.push, ref S[567], p_176);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_input.rumble_8(0.8d, 0.3d, 260d);
_ = J.M(G_171, N.shake, ref S[568], 0.3d);
_ = M_fx.burst_22(J.M(v3_13, N.set, ref S[569], x_164, J.Add(gy_165, (Val)(0.2d)), z_166), J.O(L11, 26d, 14272936d, 5d, 0.7d, 0.5d, true, 1d));
return p_176;
}
public static Val Spells_24_combo(Val self, Val a_178, Val b_179) { if ((J.N(J.Get(J.Get(self, N.cd, ref S[572]), N.combo, ref S[573])) > 0d)) { return (Val)(false);
}
Val G_180 = J.Get(self, N.G, ref S[574]);
Val pl_181 = J.Get(G_180, N.player, ref S[575]);
Val key_182 = comboKey_16(a_178, b_179);
Val f_183 = J.M(J.M(pl_181, N.facing, ref S[576]), N.clone, ref S[577]);
_ = J.Set(J.Get(self, N.cd, ref S[580]), N.combo, ref S[581], J.Get(COOLDOWN_15, N.combo, ref S[579]));
_ = J.Set(J.GetK(J.Get(G_180, N.wisps, ref S[583]), a_178), N.pulse, ref S[584], 1d);
_ = J.Set(J.GetK(J.Get(G_180, N.wisps, ref S[586]), b_179), N.pulse, ref S[587], 1d);
_ = M_audio.sfx_20((Val)("combo"), 1d);
_ = M_input.rumble_8(0.7d, 0.7d, 260d);
_ = J.M(pl_181, N.oneShot, ref S[588], "Spellcast_Long", 0.5d, 2.2d);
if (J.Eq(key_182, (Val)("ember+gale"))) { Val t_184 = J.M(self, N.aim, ref S[589], 16d, true);
_ = J.M(self, N.faceTo, ref S[590], t_184);
double x_185 = (J.T(t_184) ? J.Xn(t_184, ref S[591]) : (J.Xn(J.Get(pl_181, N.pos, ref S[592]), ref S[593]) + (J.Xn(f_183, ref S[594]) * 6d)));
double z_186 = (J.T(t_184) ? J.Zn(t_184, ref S[595]) : (J.Zn(J.Get(pl_181, N.pos, ref S[596]), ref S[597]) + (J.Zn(f_183, ref S[598]) * 6d)));
double gy_187 = M_world.groundAt_132(x_185, z_186, (J.Yn(J.Get(pl_181, N.pos, ref S[599]), ref S[600]) + 3d));
if ((gy_187 == (-double.PositiveInfinity))) { _ = (gy_187 = (J.Yn(J.Get(pl_181, N.pos, ref S[601]), ref S[602]) - 1d));
}
_ = J.M(J.Get(self, N.whirls, ref S[603]), N.push, ref S[604], J.O(L12, (Val)new Three.Vector3(x_185, gy_187, z_186), 7.5d, 0d, 0d, (Val)new Three.Vector3()));
} else if (J.Eq(key_182, (Val)("gale+terra"))) { { Arr t67 = J.It(J.Get(self, N.stones, ref S[605])); for (int it67 = 0; it67 < t67.n; it67++) { Val s_192 = t67.a[it67];
{ _ = J.Set(s_192, N.life, ref S[607], Lib.Min(J.Gn(s_192, N.life, ref S[606]), 0.01d));
} } }
Val geo_188 = (Val)new Three.CylinderGeometry(2.3d, 1.2d, 0.9d, 8d);
_ = J.M(geo_188, N.translate, ref S[608], 0d, (-0.45d), 0d);
Val mesh_189 = (Val)new Three.Mesh(geo_188, rockMat_19());
_ = J.Set(mesh_189, N.castShadow, ref S[609], true);
_ = J.M(J.Get(mesh_189, N.position, ref S[610]), N.set, ref S[611], J.X(J.Get(pl_181, N.pos, ref S[612]), ref S[613]), (J.Yn(J.Get(pl_181, N.pos, ref S[614]), ref S[615]) - 0.05d), J.Z(J.Get(pl_181, N.pos, ref S[616]), ref S[617]));
_ = J.M(J.Get(G_180, N.scene, ref S[618]), N.add, ref S[619], mesh_189);
Val glow_190 = M_fx.glowSprite_24((Val)(8382207d), 6d, 0.6d);
_ = J.Set(J.Get(glow_190, N.position, ref S[621]), N.y, ref S[622], (-1d));
_ = J.M(mesh_189, N.add, ref S[623], glow_190);
Val s_191 = J.O(L13, J.X(J.Get(pl_181, N.pos, ref S[624]), ref S[625]), J.Z(J.Get(pl_181, N.pos, ref S[626]), ref S[627]), 2.3d, (J.Yn(J.Get(pl_181, N.pos, ref S[628]), ref S[629]) - 0.05d), (J.Yn(J.Get(pl_181, N.pos, ref S[630]), ref S[631]) - 1.2d), (J.Xn(f_183, ref S[632]) * 8.5d), (J.Zn(f_183, ref S[633]) * 8.5d), 2.4d, true, 6.5d, mesh_189);
_ = J.M(J.Get(G_180, N.platforms, ref S[634]), N.push, ref S[635], s_191);
_ = J.M(J.Get(self, N.stones, ref S[636]), N.push, ref S[637], s_191);
_ = J.Set(J.Get(pl_181, N.vel, ref S[639]), N.y, ref S[640], 0d);
} else if (J.Eq(key_182, (Val)("ember+terra"))) { Val mesh_193 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.25d, 0d), M_shaders.shiny_9(J.O(L14, 3811878d, 16734746d, 1.3d, true, 0.8d)));
_ = J.Set(mesh_193, N.castShadow, ref S[641], true);
_ = J.M(J.Get(G_180, N.scene, ref S[642]), N.add, ref S[643], mesh_193);
Val glow_194 = M_fx.glowSprite_24((Val)(16742954d), 7d, 0.6d);
_ = J.M(mesh_193, N.add, ref S[644], glow_194);
_ = J.M(J.Get(self, N.meteors, ref S[645]), N.push, ref S[646], J.O(L15, (Val)new Three.Vector3((J.Xn(J.Get(pl_181, N.pos, ref S[647]), ref S[648]) + (J.Xn(f_183, ref S[649]) * 2d)), (J.Yn(J.Get(pl_181, N.pos, ref S[650]), ref S[651]) + 1.4d), (J.Zn(J.Get(pl_181, N.pos, ref S[652]), ref S[653]) + (J.Zn(f_183, ref S[654]) * 2d))), J.M(f_183, N.clone, ref S[655]), 15d, 3d, 3.4d, mesh_193, Lib.New_Set()));
} else if (J.Eq(key_182, (Val)("ember+tide"))) { Val base_195 = J.M(J.Get(pl_181, N.pos, ref S[656]), N.clone, ref S[657]);
_ = J.Set(J.Get(pl_181, N.vel, ref S[659]), N.y, ref S[660], 26d);
_ = J.Set(pl_181, N.grounded, ref S[661], false);
_ = J.Set(pl_181, N.standingOn, ref S[662], Val.Null);
_ = J.Set(pl_181, N.launched, ref S[663], true);
_ = J.Set(pl_181, N.airT, ref S[664], 0.2d);
_ = J.Set(pl_181, N.coyote, ref S[665], 0d);
_ = J.M(J.Get(self, N.geysers, ref S[666]), N.push, ref S[667], J.O(L16, base_195, 0d));
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(G_180, N.shake, ref S[668], 0.5d);
_ = J.M(self, N.waterAt, ref S[669], base_195, 4d);
{ Arr t71 = J.It(J.Get(G_180, N.gloomlings, ref S[670])); for (int it71 = 0; it71 < t71.n; it71++) { Val g_196 = t71.a[it71];
{ if ((!J.T(J.Get(g_196, N.dead, ref S[671])) && (J.N(J.M(J.Get(g_196, N.pos, ref S[674]), N.distanceTo, ref S[675], base_195)) < 6.5d))) { _ = J.M(g_196, N.damage, ref S[676], 1d, base_195, G_180, 7d);
if (!J.T(J.Get(g_196, N.dead, ref S[677]))) { _ = J.Set(J.Get(g_196, N.vel, ref S[679]), N.y, ref S[680], 14d);
_ = J.Set(g_196, N.air, ref S[681], true);
_ = J.Set(g_196, N.soak, ref S[682], 5d);
}
}
} } }
} else if (J.Eq(key_182, (Val)("gale+tide"))) { _ = J.Set(self, N.frost, ref S[685], J.O(L17, 6d, (J.Yn(J.Get(pl_181, N.pos, ref S[683]), ref S[684]) - 0.02d), 1000000000d, 1000000000d));
if (!J.T(J.Get(pl_181, N.grounded, ref S[686]))) { _ = J.Set(J.Get(pl_181, N.vel, ref S[690]), N.y, ref S[691], Lib.Max(J.Yn(J.Get(pl_181, N.vel, ref S[688]), ref S[689]), 0d));
}
_ = M_audio.sfx_20((Val)("ice"), 1d);
} else if (J.Eq(key_182, (Val)("terra+tide"))) { double bx_197 = (J.Xn(J.Get(pl_181, N.pos, ref S[692]), ref S[693]) + (J.Xn(f_183, ref S[694]) * 2.6d));
double bz_198 = (J.Zn(J.Get(pl_181, N.pos, ref S[695]), ref S[696]) + (J.Zn(f_183, ref S[697]) * 2.6d));
double gy_199 = M_world.groundAt_132(bx_197, bz_198, (J.Yn(J.Get(pl_181, N.pos, ref S[698]), ref S[699]) + 1.5d));
if (((gy_199 == (-double.PositiveInfinity)) || ((J.Yn(J.Get(pl_181, N.pos, ref S[702]), ref S[703]) - gy_199) > 12d))) { _ = J.Set(J.Get(self, N.cd, ref S[705]), N.combo, ref S[706], 0.4d);
_ = M_fx.burst_22(J.Get(pl_181, N.pos, ref S[707]), J.O(L2, 10d, 10217594d, 2d, 0.4d, 0.3d));
return (Val)(false);
}
_ = J.M(self, N.endBloom, ref S[708]);
Val grp_200 = (Val)new Three.Group();
_ = J.M(J.Get(grp_200, N.position, ref S[709]), N.set, ref S[710], bx_197, gy_199, bz_198);
double H_201 = 12.6d;
Val sg_202 = (Val)new Three.CylinderGeometry(0.3d, 0.55d, H_201, 7d);
_ = J.M(sg_202, N.translate, ref S[711], 0d, (H_201 / 2d), 0d);
Val stalk_203 = (Val)new Three.Mesh(sg_202, (Val)new Three.MeshLambertMaterial(J.O(L18, 5221962d)));
_ = J.Set(stalk_203, N.castShadow, ref S[712], true);
_ = J.M(grp_200, N.add, ref S[713], stalk_203);
Val top_204 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.9d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L19, 16752324d, 5579315d, true)));
_ = J.Set(J.Get(top_204, N.position, ref S[715]), N.y, ref S[716], (H_201 + 0.5d));
_ = J.M(grp_200, N.add, ref S[717], top_204);
Val leafGeo_205 = (Val)new Three.CylinderGeometry(1.6d, 1.1d, 0.3d, 8d);
Val leafMat_206 = (Val)new Three.MeshLambertMaterial(J.O(L20, 8313175d, true));
Val leaves_207 = J.A();
double a0_208 = Lib.Atan2((J.Zn(J.Get(pl_181, N.pos, ref S[718]), ref S[719]) - bz_198), (J.Xn(J.Get(pl_181, N.pos, ref S[720]), ref S[721]) - bx_197));
{ double i_209 = 0d;
for (; (i_209 < 5d); i_209++) { { double a_210 = (a0_208 + (i_209 * 1.75d));
double h_211 = (2.3d * (i_209 + 1d));
Val m_212 = (Val)new Three.Mesh(leafGeo_205, leafMat_206);
_ = J.Set(m_212, N.castShadow, ref S[722], true);
_ = J.Set(m_212, N.receiveShadow, ref S[723], true);
_ = J.M(J.Get(m_212, N.position, ref S[724]), N.set, ref S[725], (Lib.Cos(a_210) * 2.3d), (h_211 - 0.15d), (Lib.Sin(a_210) * 2.3d));
_ = J.M(grp_200, N.add, ref S[726], m_212);
Val pf_213 = J.O(L21, (bx_197 + (Lib.Cos(a_210) * 2.3d)), (bz_198 + (Lib.Sin(a_210) * 2.3d)), 1.6d, gy_199, (gy_199 - 0.4d), true, h_211);
_ = J.M(J.Get(G_180, N.platforms, ref S[727]), N.push, ref S[728], pf_213);
_ = J.M(leaves_207, N.push, ref S[729], pf_213);
} } }
_ = J.Set(J.Get(grp_200, N.scale, ref S[731]), N.y, ref S[732], 0.01d);
_ = J.M(J.Get(G_180, N.scene, ref S[733]), N.add, ref S[734], grp_200);
_ = J.Set(self, N.bloom, ref S[735], J.O(L22, grp_200, leaves_207, gy_199, 0d, 24d));
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
_ = J.M(self, N.waterAt, ref S[736], (Val)new Three.Vector3(bx_197, gy_199, bz_198), 3d);
}





return (Val)(true);
}
public static Val Spells_24_endBloom(Val self) { Val b_214 = J.Get(self, N.bloom, ref S[737]);
if (!J.T(b_214)) { return default(Val);
}
Val G_215 = J.Get(self, N.G, ref S[738]);
{ Arr t77 = J.It(J.Get(b_214, N.leaves, ref S[739])); for (int it77 = 0; it77 < t77.n; it77++) { Val l_216 = t77.a[it77];
{ double i_217 = J.N(J.M(J.Get(G_215, N.platforms, ref S[740]), N.indexOf, ref S[741], l_216));
if ((i_217 >= 0d)) { _ = J.M(J.Get(G_215, N.platforms, ref S[742]), N.splice, ref S[743], i_217, 1d);
}
} } }
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(b_214, N.grp, ref S[744]), N.position, ref S[745]), N.clone, ref S[746]), N.setY, ref S[747], J.Add(J.Get(b_214, N.gy, ref S[748]), (Val)(6d))), J.O(L2, 40d, 10217594d, 6d, 0.8d, 0.5d));
_ = J.M(J.Get(G_215, N.scene, ref S[749]), N.remove, ref S[750], J.Get(b_214, N.grp, ref S[751]));
_ = J.Set(self, N.bloom, ref S[752], Val.Null);
return default(Val);
}
public static Val Spells_24_fireAt(Val self, Val pos_218, Val r_219, Val dmg_220, Val p17_3) { Val heavy_221 = J.Def(p17_3) ? p17_3 : (Val)(false);
Val G_222 = J.Get(self, N.G, ref S[753]);
bool hit_223 = false;
{ Arr t78 = J.It(J.Get(G_222, N.fires, ref S[754])); for (int it78 = 0; it78 < t78.n; it78++) { Val b_224 = t78.a[it78];
{ if (((!J.T(J.Get(b_224, N.lit, ref S[755])) || J.T(J.Get(b_224, N.minor, ref S[756]))) && (J.N(J.M(J.Get(b_224, N.top, ref S[759]), N.distanceTo, ref S[760], pos_218)) < J.N(J.Add(r_219, (Val)(1.2d)))))) { _ = J.M(b_224, N.light, ref S[761], G_222);
_ = (hit_223 = true);
}
} } }
{ Arr t79 = J.It(J.Get(G_222, N.brambles, ref S[762])); for (int it79 = 0; it79 < t79.n; it79++) { Val b_225 = t79.a[it79];
{ if (((J.Eq(J.Get(b_225, N.state, ref S[763]), (Val)(0d)) && (Lib.Hypot((J.Xn(J.Get(b_225, N.pos, ref S[770]), ref S[771]) - J.Xn(pos_218, ref S[772])), (J.Zn(J.Get(b_225, N.pos, ref S[773]), ref S[774]) - J.Zn(pos_218, ref S[775]))) < J.N(J.Add(r_219, (Val)(1.3d))))) && (Math.Abs(((J.Yn(J.Get(b_225, N.pos, ref S[779]), ref S[780]) + 1.5d) - J.Yn(pos_218, ref S[781]))) < J.N(J.Add(r_219, (Val)(2.5d)))))) { _ = J.M(b_225, N.ignite, ref S[782]);
_ = (hit_223 = true);
}
} } }
if (J.T(J.M(J.Get(G_222, N.quests, ref S[783]), N.fireAt, ref S[784], pos_218, r_219, dmg_220))) { _ = (hit_223 = true);
}
if (J.T(J.M(J.Get(G_222, N.wonders, ref S[785]), N.fireAt, ref S[786], pos_218, r_219))) { _ = (hit_223 = true);
}
if (J.T(J.M(J.Get(G_222, N.cinder, ref S[787]), N.fireAt, ref S[788], pos_218, r_219))) { _ = (hit_223 = true);
}
if (J.T(J.M(J.Get(G_222, N.cisles, ref S[789]), N.fireAt, ref S[790], pos_218, r_219))) { _ = (hit_223 = true);
}
{ Arr t80 = J.It(J.Get(G_222, N.extras, ref S[791])); for (int it80 = 0; it80 < t80.n; it80++) { Val m_226 = t80.a[it80];
{ if (J.T(J.M(m_226, N.fireAt, ref S[792], pos_218, r_219))) { _ = (hit_223 = true);
}
} } }
if (J.T(J.M(J.Get(G_222, N.home, ref S[793]), N.fireAt, ref S[794], pos_218, r_219))) { _ = (hit_223 = true);
}
_ = J.Set(self, N.hitKind, ref S[795], "fire");
if (J.T(dmg_220)) { { Arr t81 = J.It(J.Get(G_222, N.gloomlings, ref S[796])); for (int it81 = 0; it81 < t81.n; it81++) { Val g_227 = t81.a[it81];
{ if (((!J.T(J.Get(g_227, N.dead, ref S[797])) && (Lib.Hypot((J.Xn(J.Get(g_227, N.pos, ref S[804]), ref S[805]) - J.Xn(pos_218, ref S[806])), (J.Zn(J.Get(g_227, N.pos, ref S[807]), ref S[808]) - J.Zn(pos_218, ref S[809]))) < J.N(J.Add(r_219, (Val)(0.9d))))) && (Math.Abs(((J.Yn(J.Get(g_227, N.pos, ref S[813]), ref S[814]) + 0.8d) - J.Yn(pos_218, ref S[815]))) < J.N(J.Add(r_219, (Val)(1.4d)))))) { _ = J.M(g_227, N.damage, ref S[816], dmg_220, pos_218, G_222, 9d, heavy_221);
_ = (hit_223 = true);
}
} } }
}
_ = J.Set(self, N.hitKind, ref S[817], Val.Null);
return (Val)(hit_223);
}
public static Val Spells_24_sideHit(Val self, Val b_228) { Val G_229 = J.Get(self, N.G, ref S[818]);
Val best_230 = Val.Null;
double bd_231 = 14d;
{ Arr t82 = J.It(J.Get(G_229, N.gloomlings, ref S[819])); for (int it82 = 0; it82 < t82.n; it82++) { Val g_232 = t82.a[it82];
{ if ((J.T(J.Get(g_232, N.dead, ref S[820])) || (J.T(J.Get(g_232, N.boss, ref S[821])) && !J.Eq(J.Get(g_232, N.state, ref S[822]), (Val)("exposed"))))) { continue;
}
double dx_233 = (J.Xn(J.Get(g_232, N.pos, ref S[823]), ref S[824]) - J.Xn(J.Get(b_228, N.pos, ref S[825]), ref S[826]));
double dz_234 = (J.Zn(J.Get(g_232, N.pos, ref S[827]), ref S[828]) - J.Zn(J.Get(b_228, N.pos, ref S[829]), ref S[830]));
double d_235 = Lib.Hypot(dx_233, dz_234);
if (((d_235 < bd_231) && (((dx_233 * J.Xn(J.Get(b_228, N.vel, ref S[835]), ref S[836])) + (dz_234 * J.Zn(J.Get(b_228, N.vel, ref S[837]), ref S[838]))) > 0d))) { _ = (bd_231 = d_235);
_ = (best_230 = g_232);
}
} } }
if (J.T(best_230)) { double sp_236 = J.N(J.M(J.Get(b_228, N.vel, ref S[839]), N.length, ref S[840]));
_ = J.M(J.M(J.M(v3_13, N.set, ref S[841], (J.Xn(J.Get(best_230, N.pos, ref S[842]), ref S[843]) - J.Xn(J.Get(b_228, N.pos, ref S[844]), ref S[845])), ((J.Yn(J.Get(best_230, N.pos, ref S[846]), ref S[847]) + 0.8d) - J.Yn(J.Get(b_228, N.pos, ref S[848]), ref S[849])), (J.Zn(J.Get(best_230, N.pos, ref S[850]), ref S[851]) - J.Zn(J.Get(b_228, N.pos, ref S[852]), ref S[853]))), N.normalize, ref S[854]), N.multiplyScalar, ref S[855], sp_236);
_ = J.M(J.M(J.Get(b_228, N.vel, ref S[856]), N.lerp, ref S[857], v3_13, 0.18d), N.setLength, ref S[858], sp_236);
}
{ Arr t83 = J.It(J.Get(G_229, N.gloomlings, ref S[859])); for (int it83 = 0; it83 < t83.n; it83++) { Val g_237 = t83.a[it83];
{ if (((!J.T(J.Get(g_237, N.dead, ref S[860])) && (Lib.Hypot((J.Xn(J.Get(g_237, N.pos, ref S[869]), ref S[870]) - J.Xn(J.Get(b_228, N.pos, ref S[871]), ref S[872])), (J.Zn(J.Get(g_237, N.pos, ref S[873]), ref S[874]) - J.Zn(J.Get(b_228, N.pos, ref S[875]), ref S[876]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_237, N.pos, ref S[881]), ref S[882]) + 0.8d) - J.Yn(J.Get(b_228, N.pos, ref S[883]), ref S[884]))) < 1.6d))) { _ = J.Set(self, N.hitKind, ref S[885], "fire");
_ = J.M(g_237, N.damage, ref S[886], 1d, J.Get(b_228, N.pos, ref S[887]), G_229, 7d);
_ = J.Set(self, N.hitKind, ref S[888], Val.Null);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Spells_24_update(Val self, Val dt_238) { Val G_239 = J.Get(self, N.G, ref S[889]);
Val pl_240 = J.Get(G_239, N.player, ref S[890]);
{ Arr t84 = J.Walk(J.Get(self, N.cd, ref S[891])); for (int it84 = 0; it84 < t84.n; it84++) { string k_241 = J.S(t84.a[it84]);
{ _ = J.SetK(J.Get(self, N.cd, ref S[897]), k_241, Lib.Max(0d, (J.N(J.GetK(J.Get(self, N.cd, ref S[893]), k_241)) - (((J.N(dt_238) * (J.NN(out Val t86, J.Get(G_239, N.cdRate, ref S[894])) ? J.N(t86) : 1d)) * ((k_241 == "combo") ? (J.NN(out Val t87, J.Get(G_239, N.comboRate, ref S[895])) ? J.N(t87) : 1d) : 1d)) * (((k_241 == "tide") && J.T(J.Get(G_239, N.gourd, ref S[896]))) ? 2d : 1d)))));
} } }
{ double i_242 = (J.Len(J.Get(self, N.splashes, ref S[898])) - 1d);
for (; (i_242 >= 0d); i_242--) { { Val b_243 = default(Val);
b_243 = J.At(J.Get(self, N.splashes, ref S[899]), i_242);
_ = J.Set(b_243, N.life, ref S[901], (J.Gn(b_243, N.life, ref S[900]) - J.N(dt_238)));
_ = J.Set(J.Tmp(out Val t88, J.Get(b_243, N.vel, ref S[902])), N.y, ref S[904], (J.Yn(t88, ref S[903]) - (26d * J.N(dt_238))));
_ = J.M(J.Get(b_243, N.pos, ref S[905]), N.addScaledVector, ref S[906], J.Get(b_243, N.vel, ref S[907]), dt_238);
_ = J.M(J.Get(J.Get(b_243, N.spr, ref S[908]), N.position, ref S[909]), N.copy, ref S[910], J.Get(b_243, N.pos, ref S[911]));
_ = M_fx.spawn_19(J.Get(b_243, N.pos, ref S[912]), J.O(L6, ((Lib.Random() - 0.5d) * 1.5d), Lib.Random(), ((Lib.Random() - 0.5d) * 1.5d)), J.O(L23, 9422079d, 0.4d, 0.4d, 6d));
bool floor_244 = (J.Yn(J.Get(b_243, N.pos, ref S[921]), ref S[922]) < (M_world.groundAt_132(J.Xn(J.Get(b_243, N.pos, ref S[923]), ref S[924]), J.Zn(J.Get(b_243, N.pos, ref S[925]), ref S[926]), (J.Yn(J.Get(b_243, N.pos, ref S[927]), ref S[928]) + 2.5d)) + 0.15d));
bool hit_245 = ((floor_244 || (J.Gn(b_243, N.life, ref S[930]) <= 0d)) || (J.Yn(J.Get(b_243, N.pos, ref S[933]), ref S[934]) < (-40d)));
if (!hit_245) { { Arr t89 = J.It(J.Get(G_239, N.wells, ref S[935])); for (int it89 = 0; it89 < t89.n; it89++) { Val sp_246 = t89.a[it89];
{ if ((J.N(J.M(J.Get(sp_246, N.top, ref S[939]), N.distanceTo, ref S[940], J.Get(b_243, N.pos, ref S[941]))) < 1.7d)) { _ = (hit_245 = true);
}
} } }
{ Arr t90 = J.It(J.Get(J.Get(G_239, N.quests, ref S[942]), N.charges, ref S[943])); for (int it90 = 0; it90 < t90.n; it90++) { Val c_247 = t90.a[it90];
{ if ((!J.Eq(J.Get(c_247, N.kind, ref S[944]), (Val)("wind")) && (J.N(J.M(J.Get(c_247, N.top, ref S[948]), N.distanceTo, ref S[949], J.Get(b_243, N.pos, ref S[950]))) < 1.7d))) { _ = (hit_245 = true);
}
} } }
if (((((J.T(J.M(J.Get(G_239, N.quests, ref S[951]), N.solidHit, ref S[952], J.Get(b_243, N.pos, ref S[953]))) || J.T(J.M(J.Get(G_239, N.wonders, ref S[954]), N.solidHit, ref S[955], J.Get(b_243, N.pos, ref S[956])))) || J.T(J.M(J.Get(G_239, N.cinder, ref S[957]), N.solidHit, ref S[958], J.Get(b_243, N.pos, ref S[959])))) || J.T(J.M(J.Get(G_239, N.cisles, ref S[960]), N.solidHit, ref S[961], J.Get(b_243, N.pos, ref S[962])))) || J.T(J.M(J.Get(G_239, N.extras, ref S[963]), N.some, ref S[964], J.F1((_20, m_248) => J.M(m_248, N.solidHit, ref S[965], J.Get(b_243, N.pos, ref S[966]))))))) { _ = (hit_245 = true);
}
{ Arr t91 = J.It(J.Get(J.Get(G_239, N.quests, ref S[967]), N.nests, ref S[968])); for (int it91 = 0; it91 < t91.n; it91++) { Val n_249 = t91.a[it91];
{ if ((!J.T(J.Get(n_249, N.dead, ref S[969])) && (J.N(J.M(J.Get(n_249, N.top, ref S[973]), N.distanceTo, ref S[974], J.Get(b_243, N.pos, ref S[975]))) < 2.2d))) { _ = (hit_245 = true);
}
} } }
{ Arr t92 = J.It(J.Get(G_239, N.seeds, ref S[976])); for (int it92 = 0; it92 < t92.n; it92++) { Val sd_250 = t92.a[it92];
{ if ((!J.T(J.Get(sd_250, N.grown, ref S[977])) && (J.N(J.M(J.Get(sd_250, N.pos, ref S[981]), N.distanceTo, ref S[982], J.Get(b_243, N.pos, ref S[983]))) < 1.6d))) { _ = (hit_245 = true);
}
} } }
{ Arr t93 = J.It(J.Get(G_239, N.gloomlings, ref S[984])); for (int it93 = 0; it93 < t93.n; it93++) { Val g_251 = t93.a[it93];
{ if (((!J.T(J.Get(g_251, N.dead, ref S[985])) && (Lib.Hypot((J.Xn(J.Get(g_251, N.pos, ref S[994]), ref S[995]) - J.Xn(J.Get(b_243, N.pos, ref S[996]), ref S[997])), (J.Zn(J.Get(g_251, N.pos, ref S[998]), ref S[999]) - J.Zn(J.Get(b_243, N.pos, ref S[1000]), ref S[1001]))) < 1.3d)) && (Math.Abs(((J.Yn(J.Get(g_251, N.pos, ref S[1006]), ref S[1007]) + 0.8d) - J.Yn(J.Get(b_243, N.pos, ref S[1008]), ref S[1009]))) < 1.4d))) { _ = (hit_245 = true);
}
} } }
}
if ((((hit_245 && floor_244) && (J.N(J.Get(b_243, N.bounce, ref S[1011])) > 0d)) && (J.Gn(b_243, N.life, ref S[1013]) > 0d))) { _ = (J.N(J.Set(b_243, N.bounce, ref S[1015], J.N(J.Get(b_243, N.bounce, ref S[1014])) - 1d)) + 1d);
_ = J.M(self, N.waterAt, ref S[1016], J.Get(b_243, N.pos, ref S[1017]), J.Get(b_243, N.r, ref S[1018]));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.Get(b_243, N.pos, ref S[1019]), J.O(L24, 20d, 9422079d, 5d, 0.5d, 0.4d, 3d, 16d));
_ = J.Set(J.Get(b_243, N.pos, ref S[1027]), N.y, ref S[1028], (M_world.groundAt_132(J.Xn(J.Get(b_243, N.pos, ref S[1021]), ref S[1022]), J.Zn(J.Get(b_243, N.pos, ref S[1023]), ref S[1024]), (J.Yn(J.Get(b_243, N.pos, ref S[1025]), ref S[1026]) + 2.5d)) + 0.2d));
_ = J.Set(J.Get(b_243, N.vel, ref S[1030]), N.y, ref S[1031], 9d);
_ = J.Set(J.Tmp(out Val t96, J.Get(b_243, N.vel, ref S[1032])), N.x, ref S[1034], (J.Xn(t96, ref S[1033]) * 0.6d));
_ = J.Set(J.Tmp(out Val t97, J.Get(b_243, N.vel, ref S[1035])), N.z, ref S[1037], (J.Zn(t97, ref S[1036]) * 0.6d));
continue;
}
if (hit_245) { _ = J.M(self, N.waterAt, ref S[1038], J.Get(b_243, N.pos, ref S[1039]), (J.T(out double t98, J.Gn(b_243, N.r, ref S[1040])) ? t98 : 3d));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.Get(b_243, N.pos, ref S[1041]), J.O(L24, 26d, 9422079d, 6d, 0.6d, 0.45d, 3d, 16d));
_ = J.M(J.Get(G_239, N.scene, ref S[1042]), N.remove, ref S[1043], J.Get(b_243, N.spr, ref S[1044]));
_ = J.M(J.Get(self, N.splashes, ref S[1045]), N.splice, ref S[1046], i_242, 1d);
}
} } }
{ double i_252 = (J.Len(J.Get(self, N.geysers, ref S[1047])) - 1d);
for (; (i_252 >= 0d); i_252--) { { Val g_253 = J.At(J.Get(self, N.geysers, ref S[1048]), i_252);
_ = J.Set(g_253, N.t, ref S[1050], J.Add(J.Get(g_253, N.t, ref S[1049]), dt_238));
{ double k_254 = 0d;
for (; (k_254 < 8d); k_254++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1051], (J.Xn(J.Get(g_253, N.pos, ref S[1052]), ref S[1053]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(g_253, N.pos, ref S[1054]), ref S[1055]) + (Lib.Random() * 2d)), (J.Zn(J.Get(g_253, N.pos, ref S[1056]), ref S[1057]) + ((Lib.Random() - 0.5d) * 1.6d))), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (14d + (Lib.Random() * 12d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L7, ((Lib.Random() < 0.7d) ? 15398655d : 10473727d), 0.9d, 0.9d, 1.2d));
} } }
if ((J.N(J.Get(g_253, N.t, ref S[1059])) > 0.9d)) { _ = J.M(J.Get(self, N.geysers, ref S[1060]), N.splice, ref S[1061], i_252, 1d);
}
} } }
if (J.T(J.Get(self, N.frost, ref S[1062]))) { Val fr_255 = J.Get(self, N.frost, ref S[1063]);
_ = J.Set(fr_255, N.t, ref S[1065], (J.N(J.Get(fr_255, N.t, ref S[1064])) - J.N(dt_238)));
if ((J.T(J.Get(pl_240, N.grounded, ref S[1066])) && !(J.T(J.Get(pl_240, N.standingOn, ref S[1067])) && J.T(J.Get(J.Get(pl_240, N.standingOn, ref S[1068]), N.ice, ref S[1069]))))) { _ = J.Set(fr_255, N.y, ref S[1072], (J.Yn(J.Get(pl_240, N.pos, ref S[1070]), ref S[1071]) - 0.02d));
}
if (((Lib.Hypot((J.Xn(J.Get(pl_240, N.pos, ref S[1079]), ref S[1080]) - J.Gn(fr_255, N.lx, ref S[1081])), (J.Zn(J.Get(pl_240, N.pos, ref S[1082]), ref S[1083]) - J.Gn(fr_255, N.lz, ref S[1084]))) > 1.15d) && (J.Yn(J.Get(pl_240, N.pos, ref S[1088]), ref S[1089]) > (J.Yn(fr_255, ref S[1090]) - 1.2d)))) { Val f_256 = J.M(pl_240, N.facing, ref S[1091]);
double x_257 = (J.Xn(J.Get(pl_240, N.pos, ref S[1092]), ref S[1093]) + (J.Xn(f_256, ref S[1094]) * 0.7d));
double z_258 = (J.Zn(J.Get(pl_240, N.pos, ref S[1095]), ref S[1096]) + (J.Zn(f_256, ref S[1097]) * 0.7d));
_ = J.Set(fr_255, N.lx, ref S[1100], J.X(J.Get(pl_240, N.pos, ref S[1098]), ref S[1099]));
_ = J.Set(fr_255, N.lz, ref S[1103], J.Z(J.Get(pl_240, N.pos, ref S[1101]), ref S[1102]));
Val mesh_259 = (Val)new Three.Mesh(J.Get(self, N.iceGeo, ref S[1104]), J.Get(self, N.iceMat, ref S[1105]));
_ = J.M(J.Get(mesh_259, N.position, ref S[1106]), N.set, ref S[1107], x_257, J.Y(fr_255, ref S[1108]), z_258);
_ = J.Set(J.Get(mesh_259, N.rotation, ref S[1110]), N.y, ref S[1111], (Lib.Random() * 6d));
_ = J.Set(mesh_259, N.receiveShadow, ref S[1112], true);
_ = J.M(J.Get(G_239, N.scene, ref S[1113]), N.add, ref S[1114], mesh_259);
Val pf_260 = J.O(L25, x_257, z_258, 1.95d, J.Y(fr_255, ref S[1115]), (J.Yn(fr_255, ref S[1116]) - 0.5d), true, true, 7d, mesh_259);
_ = J.M(J.Get(G_239, N.platforms, ref S[1117]), N.push, ref S[1118], pf_260);
_ = J.M(J.Get(self, N.ices, ref S[1119]), N.push, ref S[1120], pf_260);
{ double k_261 = 0d;
for (; (k_261 < 4d); k_261++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1121], (x_257 + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(fr_255, ref S[1122]) + 0.2d), (z_258 + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, 1.5d, 0d), J.O(L26, 14677759d, 0.6d, 0.25d));
} } }
}
if ((J.N(J.Get(fr_255, N.t, ref S[1124])) <= 0d)) { _ = J.Set(self, N.frost, ref S[1125], Val.Null);
}
}
{ double i_262 = (J.Len(J.Get(self, N.ices, ref S[1126])) - 1d);
for (; (i_262 >= 0d); i_262--) { { Val c_263 = J.At(J.Get(self, N.ices, ref S[1127]), i_262);
_ = J.Set(c_263, N.life, ref S[1129], (J.Gn(c_263, N.life, ref S[1128]) - J.N(dt_238)));
if ((J.Gn(c_263, N.life, ref S[1131]) < 0.6d)) { _ = J.M(J.Get(J.Get(c_263, N.mesh, ref S[1132]), N.scale, ref S[1133]), N.setScalar, ref S[1134], Lib.Max(0.01d, (J.Gn(c_263, N.life, ref S[1135]) / 0.6d)));
}
if ((J.Gn(c_263, N.life, ref S[1137]) <= 0d)) { _ = J.Set(c_263, N.solid, ref S[1138], false);
_ = J.M(J.Get(G_239, N.scene, ref S[1139]), N.remove, ref S[1140], J.Get(c_263, N.mesh, ref S[1141]));
_ = J.M(J.Get(G_239, N.platforms, ref S[1142]), N.splice, ref S[1143], J.M(J.Get(G_239, N.platforms, ref S[1144]), N.indexOf, ref S[1145], c_263), 1d);
_ = J.M(J.Get(self, N.ices, ref S[1146]), N.splice, ref S[1147], i_262, 1d);
}
} } }
if (J.T(J.Get(self, N.bloom, ref S[1148]))) { Val b_264 = J.Get(self, N.bloom, ref S[1149]);
_ = J.Set(b_264, N.t, ref S[1151], J.Add(J.Get(b_264, N.t, ref S[1150]), dt_238));
_ = J.Set(b_264, N.life, ref S[1153], (J.Gn(b_264, N.life, ref S[1152]) - J.N(dt_238)));
double e_265 = (1d - Lib.Pow((1d - Lib.Min(1d, (J.N(J.Get(b_264, N.t, ref S[1154])) / 0.7d))), 3d));
_ = J.Set(J.Get(J.Get(b_264, N.grp, ref S[1157]), N.scale, ref S[1158]), N.y, ref S[1159], Lib.Max(0.01d, e_265));
{ Arr t101 = J.It(J.Get(b_264, N.leaves, ref S[1160])); for (int it101 = 0; it101 < t101.n; it101++) { Val l_266 = t101.a[it101];
{ _ = J.Set(l_266, N.top, ref S[1163], J.Add(J.Get(b_264, N.gy, ref S[1161]), (Val)((J.N(J.Get(l_266, N.h, ref S[1162])) * e_265))));
_ = J.Set(l_266, N.bottom, ref S[1165], (J.N(J.Get(l_266, N.top, ref S[1164])) - 0.4d));
} } }
if ((J.Gn(b_264, N.life, ref S[1167]) < 1.5d)) { _ = J.Set(J.Get(J.Get(b_264, N.grp, ref S[1171]), N.rotation, ref S[1172]), N.z, ref S[1173], (Lib.Sin((J.Gn(b_264, N.life, ref S[1170]) * 30d)) * 0.01d));
}
if ((J.Gn(b_264, N.life, ref S[1175]) <= 0d)) { _ = J.M(self, N.endBloom, ref S[1176]);
}
}
{ double i_267 = (J.Len(J.Get(self, N.bolts, ref S[1177])) - 1d);
for (; (i_267 >= 0d); i_267--) { { Val b_268 = J.At(J.Get(self, N.bolts, ref S[1178]), i_267);
_ = J.Set(b_268, N.life, ref S[1180], (J.Gn(b_268, N.life, ref S[1179]) - J.N(dt_238)));
_ = J.M(J.Get(b_268, N.pos, ref S[1181]), N.addScaledVector, ref S[1182], J.Get(b_268, N.vel, ref S[1183]), dt_238);
_ = J.M(J.Get(J.Get(b_268, N.spr, ref S[1184]), N.position, ref S[1185]), N.copy, ref S[1186], J.Get(b_268, N.pos, ref S[1187]));
_ = J.M(J.Get(J.Get(b_268, N.spr, ref S[1188]), N.scale, ref S[1189]), N.setScalar, ref S[1190], (1.6d + (Lib.Random() * 0.5d)));
{ double k_271 = 0d;
for (; (k_271 < 2d); k_271++) { { _ = M_fx.spawn_19(J.Get(b_268, N.pos, ref S[1191]), J.O(L6, ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d), ((Lib.Random() - 0.5d) * 2d)), J.O(L26, (J.T(k_271) ? 16765040d : 16742954d), 0.35d, 0.4d));
} } }
Val hit_269 = (J.T(J.Get(b_268, N.side, ref S[1192])) ? J.M(self, N.sideHit, ref S[1193], b_268) : J.M(self, N.fireAt, ref S[1194], J.Get(b_268, N.pos, ref S[1195]), 0.5d, 1d));
bool ground_270 = (J.Yn(J.Get(b_268, N.pos, ref S[1204]), ref S[1205]) < (M_world.groundAt_132(J.Xn(J.Get(b_268, N.pos, ref S[1206]), ref S[1207]), J.Zn(J.Get(b_268, N.pos, ref S[1208]), ref S[1209]), (J.Yn(J.Get(b_268, N.pos, ref S[1210]), ref S[1211]) + 3d)) + 0.1d));
if (((J.T(hit_269) || ground_270) || (J.Gn(b_268, N.life, ref S[1213]) <= 0d))) { _ = M_fx.burst_22(J.Get(b_268, N.pos, ref S[1214]), J.O(L2, 16d, 16752704d, 5d, 0.45d, 0.45d));
if (((!J.T(J.Get(b_268, N.side, ref S[1215])) && (J.T(hit_269) || ground_270)) && J.T((J.NN(out Val t103, J.Get(G_239, N.charms, ref S[1216])) ? J.M(t103, N.on, ref S[1217], "slag") : default(Val))))) { _ = J.M(self, N.fireAt, ref S[1218], J.Get(b_268, N.pos, ref S[1219]), 2.6d, 1d);
_ = M_fx.burst_22(J.Get(b_268, N.pos, ref S[1220]), J.O(L3, 40d, 16738848d, 9d, 0.6d, 0.6d, 2d));
_ = M_audio.sfx_20((Val)("ember"), 1d);
}
_ = J.M(J.Get(G_239, N.scene, ref S[1221]), N.remove, ref S[1222], J.Get(b_268, N.spr, ref S[1223]));
_ = J.M(J.Get(self, N.bolts, ref S[1224]), N.splice, ref S[1225], i_267, 1d);
}
} } }
{ double i_272 = (J.Len(J.Get(self, N.pillars, ref S[1226])) - 1d);
for (; (i_272 >= 0d); i_272--) { { Val p_273 = J.At(J.Get(self, N.pillars, ref S[1227]), i_272);
if (J.T(J.Get(p_273, N.rising, ref S[1228]))) { _ = J.Set(p_273, N.top, ref S[1232], Lib.Min(J.N(J.Get(p_273, N.target, ref S[1229])), J.N(J.Add(J.Get(p_273, N.top, ref S[1230]), (Val)((J.N(J.Get(p_273, N.vy, ref S[1231])) * J.N(dt_238)))))));
if (J.Ge(J.Get(p_273, N.top, ref S[1235]), J.Get(p_273, N.target, ref S[1236]))) { _ = J.Set(p_273, N.rising, ref S[1237], false);
_ = J.Set(p_273, N.vy, ref S[1238], 0d);
if (J.Eq(J.Get(pl_240, N.standingOn, ref S[1239]), p_273)) { _ = J.Set(J.Get(pl_240, N.vel, ref S[1241]), N.y, ref S[1242], 10.5d);
_ = J.Set(pl_240, N.grounded, ref S[1243], false);
_ = J.Set(pl_240, N.standingOn, ref S[1244], Val.Null);
_ = J.Set(pl_240, N.launched, ref S[1245], true);
_ = J.Set(pl_240, N.coyote, ref S[1246], 0.12d);
}
}
}
_ = J.Set(p_273, N.life, ref S[1248], (J.Gn(p_273, N.life, ref S[1247]) - J.N(dt_238)));
if ((J.Gn(p_273, N.life, ref S[1250]) < 1d)) { _ = J.Set(J.Get(J.Get(p_273, N.mesh, ref S[1254]), N.position, ref S[1255]), N.x, ref S[1256], (J.Xn(p_273, ref S[1253]) + ((Lib.Random() - 0.5d) * 0.08d)));
}
if ((J.Gn(p_273, N.life, ref S[1258]) <= 0d)) { _ = J.Set(p_273, N.solid, ref S[1259], false);
_ = J.Set(p_273, N.top, ref S[1261], (J.N(J.Get(p_273, N.top, ref S[1260])) - (14d * J.N(dt_238))));
if ((J.N(J.Get(p_273, N.top, ref S[1264])) < (J.N(J.Get(p_273, N.@base, ref S[1265])) - 1d))) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1266], J.X(p_273, ref S[1267]), J.Add(J.Get(p_273, N.@base, ref S[1268]), (Val)(0.3d)), J.Z(p_273, ref S[1269])), J.O(L8, 18d, 14272936d, 4d, 0.6d, 0.5d, true));
_ = J.M(J.Get(G_239, N.scene, ref S[1270]), N.remove, ref S[1271], J.Get(p_273, N.mesh, ref S[1272]));
_ = J.M(J.Get(G_239, N.platforms, ref S[1273]), N.splice, ref S[1274], J.M(J.Get(G_239, N.platforms, ref S[1275]), N.indexOf, ref S[1276], p_273), 1d);
_ = J.M(J.Get(self, N.pillars, ref S[1277]), N.splice, ref S[1278], i_272, 1d);
continue;
}
}
_ = J.Set(J.Get(J.Get(p_273, N.mesh, ref S[1282]), N.position, ref S[1283]), N.y, ref S[1284], J.Get(p_273, N.top, ref S[1281]));
} } }
{ double i_274 = (J.Len(J.Get(self, N.stones, ref S[1285])) - 1d);
for (; (i_274 >= 0d); i_274--) { { Val s_275 = J.At(J.Get(self, N.stones, ref S[1286]), i_274);
_ = J.Set(s_275, N.life, ref S[1288], (J.Gn(s_275, N.life, ref S[1287]) - J.N(dt_238)));
if (J.Eq(J.Get(pl_240, N.standingOn, ref S[1289]), s_275)) { Val f_276 = J.M(pl_240, N.facing, ref S[1290]);
_ = J.Set(s_275, N.vx, ref S[1294], (J.Gn(s_275, N.vx, ref S[1291]) + (((J.Xn(f_276, ref S[1292]) * 8.5d) - J.Gn(s_275, N.vx, ref S[1293])) * Lib.Min(1d, (J.N(dt_238) * 2.5d)))));
_ = J.Set(s_275, N.vz, ref S[1298], (J.Gn(s_275, N.vz, ref S[1295]) + (((J.Zn(f_276, ref S[1296]) * 8.5d) - J.Gn(s_275, N.vz, ref S[1297])) * Lib.Min(1d, (J.N(dt_238) * 2.5d)))));
}
_ = J.Set(s_275, N.x, ref S[1301], (J.Xn(s_275, ref S[1299]) + (J.Gn(s_275, N.vx, ref S[1300]) * J.N(dt_238))));
_ = J.Set(s_275, N.z, ref S[1304], (J.Zn(s_275, ref S[1302]) + (J.Gn(s_275, N.vz, ref S[1303]) * J.N(dt_238))));
_ = J.Set(s_275, N.top, ref S[1307], J.Add(J.Get(s_275, N.top, ref S[1305]), (Val)((J.N(J.Get(s_275, N.vy, ref S[1306])) * J.N(dt_238)))));
_ = J.Set(s_275, N.bottom, ref S[1309], (J.N(J.Get(s_275, N.top, ref S[1308])) - 1.2d));
_ = J.M(J.Get(J.Get(s_275, N.mesh, ref S[1310]), N.position, ref S[1311]), N.set, ref S[1312], J.X(s_275, ref S[1313]), J.Get(s_275, N.top, ref S[1314]), J.Z(s_275, ref S[1315]));
_ = J.Set(J.Tmp(out Val t107, J.Get(J.Get(s_275, N.mesh, ref S[1316]), N.rotation, ref S[1317])), N.y, ref S[1319], (J.Yn(t107, ref S[1318]) + (J.N(dt_238) * 0.8d)));
if ((Lib.Random() < (J.N(dt_238) * 30d))) { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1320], (J.Xn(s_275, ref S[1321]) + ((Lib.Random() - 0.5d) * 3d)), (J.N(J.Get(s_275, N.top, ref S[1322])) - 0.8d), (J.Zn(s_275, ref S[1323]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L6, 0d, (-2d), 0d), J.O(L26, 10481663d, 0.6d, 0.35d));
}
if ((J.Gn(s_275, N.life, ref S[1325]) < 1.2d)) { _ = J.Set(J.Tmp(out Val t108, J.Get(J.Get(s_275, N.mesh, ref S[1326]), N.position, ref S[1327])), N.x, ref S[1329], (J.Xn(t108, ref S[1328]) + ((Lib.Random() - 0.5d) * 0.1d)));
}
if ((J.Gn(s_275, N.life, ref S[1331]) <= 0d)) { _ = M_fx.burst_22(J.M(v3_13, N.set, ref S[1332], J.X(s_275, ref S[1333]), J.Get(s_275, N.top, ref S[1334]), J.Z(s_275, ref S[1335])), J.O(L2, 24d, 12572880d, 5d, 0.6d, 0.5d));
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = J.M(J.Get(G_239, N.scene, ref S[1336]), N.remove, ref S[1337], J.Get(s_275, N.mesh, ref S[1338]));
_ = J.M(J.Get(G_239, N.platforms, ref S[1339]), N.splice, ref S[1340], J.M(J.Get(G_239, N.platforms, ref S[1341]), N.indexOf, ref S[1342], s_275), 1d);
_ = J.M(J.Get(self, N.stones, ref S[1343]), N.splice, ref S[1344], i_274, 1d);
}
} } }
{ double i_277 = (J.Len(J.Get(self, N.whirls, ref S[1345])) - 1d);
for (; (i_277 >= 0d); i_277--) { { Val w_278 = J.At(J.Get(self, N.whirls, ref S[1346]), i_277);
_ = J.Set(w_278, N.life, ref S[1348], (J.Gn(w_278, N.life, ref S[1347]) - J.N(dt_238)));
_ = J.Set(w_278, N.t, ref S[1350], J.Add(J.Get(w_278, N.t, ref S[1349]), dt_238));
_ = J.Set(w_278, N.tick, ref S[1352], (J.N(J.Get(w_278, N.tick, ref S[1351])) - J.N(dt_238)));
_ = J.M(J.Get(w_278, N.pos, ref S[1353]), N.addScaledVector, ref S[1354], J.Get(w_278, N.drift, ref S[1355]), dt_238);
_ = J.M(J.Get(w_278, N.drift, ref S[1356]), N.multiplyScalar, ref S[1357], Lib.Max(0d, (1d - (J.N(dt_238) * 0.6d))));
double gy_279 = M_world.groundAt_132(J.Xn(J.Get(w_278, N.pos, ref S[1358]), ref S[1359]), J.Zn(J.Get(w_278, N.pos, ref S[1360]), ref S[1361]), (J.Yn(J.Get(w_278, N.pos, ref S[1362]), ref S[1363]) + 3d));
if ((gy_279 > (-100000000d))) { _ = J.Set(J.Get(w_278, N.pos, ref S[1365]), N.y, ref S[1366], gy_279);
}
double str_280 = Lib.Min(Lib.Min(1d, J.Gn(w_278, N.life, ref S[1367])), (J.N(J.Get(w_278, N.t, ref S[1368])) * 3d));
{ double k_284 = 0d;
for (; (k_284 < 7d); k_284++) { { double h_285 = (Lib.Random() * 15d);
double a_286 = (((J.N(J.Get(w_278, N.t, ref S[1369])) * 9d) + (h_285 * 0.9d)) + k_284);
double r_287 = ((0.8d + (h_285 * 0.16d)) * str_280);
_ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[1370], (J.Xn(J.Get(w_278, N.pos, ref S[1371]), ref S[1372]) + (Lib.Cos(a_286) * r_287)), (J.Yn(J.Get(w_278, N.pos, ref S[1373]), ref S[1374]) + h_285), (J.Zn(J.Get(w_278, N.pos, ref S[1375]), ref S[1376]) + (Lib.Sin(a_286) * r_287))), J.O(L6, ((-Lib.Sin(a_286)) * 5d), (6d + (Lib.Random() * 4d)), (Lib.Cos(a_286) * 5d)), J.O(L7, ((h_285 < 5d) ? 16738842d : ((Lib.Random() < 0.5d) ? 16760928d : 11071231d)), 0.6d, (0.75d * str_280), 0.8d));
} } }
double dx_281 = (J.Xn(J.Get(pl_240, N.pos, ref S[1377]), ref S[1378]) - J.Xn(J.Get(w_278, N.pos, ref S[1379]), ref S[1380]));
double dz_282 = (J.Zn(J.Get(pl_240, N.pos, ref S[1381]), ref S[1382]) - J.Zn(J.Get(w_278, N.pos, ref S[1383]), ref S[1384]));
double d_283 = Lib.Hypot(dx_281, dz_282);
if ((((d_283 < 3.4d) && (J.Yn(J.Get(pl_240, N.pos, ref S[1389]), ref S[1390]) > (J.Yn(J.Get(w_278, N.pos, ref S[1391]), ref S[1392]) - 1d))) && (J.Yn(J.Get(pl_240, N.pos, ref S[1397]), ref S[1398]) < (J.Yn(J.Get(w_278, N.pos, ref S[1399]), ref S[1400]) + 15d)))) { _ = J.Set(pl_240, N.lift, ref S[1402], Lib.Max(J.N(J.Get(pl_240, N.lift, ref S[1401])), (14d * str_280)));
if (J.T(J.Get(pl_240, N.grounded, ref S[1403]))) { _ = J.Set(J.Get(pl_240, N.vel, ref S[1405]), N.y, ref S[1406], 9d);
_ = J.Set(pl_240, N.grounded, ref S[1407], false);
}
_ = J.Set(pl_240, N.launched, ref S[1408], true);
}
if ((J.N(J.Get(w_278, N.tick, ref S[1410])) <= 0d)) { _ = J.Set(w_278, N.tick, ref S[1411], 0.45d);
_ = J.M(self, N.fireAt, ref S[1412], J.M(v3_13, N.set, ref S[1413], J.X(J.Get(w_278, N.pos, ref S[1414]), ref S[1415]), (J.Yn(J.Get(w_278, N.pos, ref S[1416]), ref S[1417]) + 1.5d), J.Z(J.Get(w_278, N.pos, ref S[1418]), ref S[1419])), 3.2d, 1d);
{ Arr t111 = J.It(J.Get(G_239, N.gloomlings, ref S[1420])); for (int it111 = 0; it111 < t111.n; it111++) { Val g_288 = t111.a[it111];
{ if ((J.T(J.Get(g_288, N.dead, ref S[1421])) || J.T(J.Get(g_288, N.air, ref S[1422])))) { continue;
}
double gx_289 = (J.Xn(J.Get(w_278, N.pos, ref S[1423]), ref S[1424]) - J.Xn(J.Get(g_288, N.pos, ref S[1425]), ref S[1426]));
double gz_290 = (J.Zn(J.Get(w_278, N.pos, ref S[1427]), ref S[1428]) - J.Zn(J.Get(g_288, N.pos, ref S[1429]), ref S[1430]));
double gd_291 = Lib.Hypot(gx_289, gz_290);
if (((gd_291 < 9d) && (gd_291 > 0.5d))) { _ = J.Set(J.Tmp(out Val t112, J.Get(g_288, N.pos, ref S[1431])), N.x, ref S[1433], (J.Xn(t112, ref S[1432]) + ((gx_289 / gd_291) * 0.9d)));
_ = J.Set(J.Tmp(out Val t113, J.Get(g_288, N.pos, ref S[1434])), N.z, ref S[1436], (J.Zn(t113, ref S[1435]) + ((gz_290 / gd_291) * 0.9d)));
}
} } }
}
if ((J.Gn(w_278, N.life, ref S[1438]) <= 0d)) { _ = J.M(J.Get(self, N.whirls, ref S[1439]), N.splice, ref S[1440], i_277, 1d);
}
} } }
{ double i_292 = (J.Len(J.Get(self, N.meteors, ref S[1441])) - 1d);
for (; (i_292 >= 0d); i_292--) { { Val m_293 = J.At(J.Get(self, N.meteors, ref S[1442]), i_292);
_ = J.Set(m_293, N.life, ref S[1444], (J.Gn(m_293, N.life, ref S[1443]) - J.N(dt_238)));
{ Val best_296 = Val.Null;
double bd_297 = 12d;
{ Arr t114 = J.It(J.Get(G_239, N.gloomlings, ref S[1445])); for (int it114 = 0; it114 < t114.n; it114++) { Val g_298 = t114.a[it114];
{ if ((J.T(J.Get(g_298, N.dead, ref S[1446])) || J.T(J.M(J.Get(m_293, N.hit, ref S[1447]), N.has, ref S[1448], g_298)))) { continue;
}
double dx_299 = (J.Xn(J.Get(g_298, N.pos, ref S[1449]), ref S[1450]) - J.Xn(J.Get(m_293, N.pos, ref S[1451]), ref S[1452]));
double dz_300 = (J.Zn(J.Get(g_298, N.pos, ref S[1453]), ref S[1454]) - J.Zn(J.Get(m_293, N.pos, ref S[1455]), ref S[1456]));
double d_301 = Lib.Hypot(dx_299, dz_300);
if (((d_301 < bd_297) && (((dx_299 * J.Xn(J.Get(m_293, N.dir, ref S[1461]), ref S[1462])) + (dz_300 * J.Zn(J.Get(m_293, N.dir, ref S[1463]), ref S[1464]))) > 0d))) { _ = (bd_297 = d_301);
_ = (best_296 = g_298);
}
} } }
if (J.T(best_296)) { double dx_302 = (J.Xn(J.Get(best_296, N.pos, ref S[1465]), ref S[1466]) - J.Xn(J.Get(m_293, N.pos, ref S[1467]), ref S[1468]));
double dz_303 = (J.Zn(J.Get(best_296, N.pos, ref S[1469]), ref S[1470]) - J.Zn(J.Get(m_293, N.pos, ref S[1471]), ref S[1472]));
double d_304 = (J.T(out double t115, Lib.Hypot(dx_302, dz_303)) ? t115 : 1d);
_ = J.Set(J.Tmp(out Val t116, J.Get(m_293, N.dir, ref S[1473])), N.x, ref S[1477], (J.Xn(t116, ref S[1474]) + (((dx_302 / d_304) - J.Xn(J.Get(m_293, N.dir, ref S[1475]), ref S[1476])) * Lib.Min(1d, (J.N(dt_238) * 4d)))));
_ = J.Set(J.Tmp(out Val t117, J.Get(m_293, N.dir, ref S[1478])), N.z, ref S[1482], (J.Zn(t117, ref S[1479]) + (((dz_303 / d_304) - J.Zn(J.Get(m_293, N.dir, ref S[1480]), ref S[1481])) * Lib.Min(1d, (J.N(dt_238) * 4d)))));
double l_305 = (J.T(out double t118, Lib.Hypot(J.Xn(J.Get(m_293, N.dir, ref S[1483]), ref S[1484]), J.Zn(J.Get(m_293, N.dir, ref S[1485]), ref S[1486]))) ? t118 : 1d);
_ = J.Set(J.Tmp(out Val t119, J.Get(m_293, N.dir, ref S[1487])), N.x, ref S[1489], (J.Xn(t119, ref S[1488]) / l_305));
_ = J.Set(J.Tmp(out Val t120, J.Get(m_293, N.dir, ref S[1490])), N.z, ref S[1492], (J.Zn(t120, ref S[1491]) / l_305));
}
}
_ = J.Set(J.Tmp(out Val t121, J.Get(m_293, N.pos, ref S[1493])), N.x, ref S[1498], (J.Xn(t121, ref S[1494]) + ((J.Xn(J.Get(m_293, N.dir, ref S[1495]), ref S[1496]) * J.Gn(m_293, N.speed, ref S[1497])) * J.N(dt_238))));
_ = J.Set(J.Tmp(out Val t122, J.Get(m_293, N.pos, ref S[1499])), N.z, ref S[1504], (J.Zn(t122, ref S[1500]) + ((J.Zn(J.Get(m_293, N.dir, ref S[1501]), ref S[1502]) * J.Gn(m_293, N.speed, ref S[1503])) * J.N(dt_238))));
_ = J.Set(m_293, N.vy, ref S[1506], (J.N(J.Get(m_293, N.vy, ref S[1505])) - (30d * J.N(dt_238))));
_ = J.Set(J.Tmp(out Val t123, J.Get(m_293, N.pos, ref S[1507])), N.y, ref S[1510], (J.Yn(t123, ref S[1508]) + (J.N(J.Get(m_293, N.vy, ref S[1509])) * J.N(dt_238))));
double gy_294 = M_world.groundAt_132(J.Xn(J.Get(m_293, N.pos, ref S[1511]), ref S[1512]), J.Zn(J.Get(m_293, N.pos, ref S[1513]), ref S[1514]), (J.Yn(J.Get(m_293, N.pos, ref S[1515]), ref S[1516]) + 2d));
if (((gy_294 > (-100000000d)) && (J.Yn(J.Get(m_293, N.pos, ref S[1519]), ref S[1520]) < (gy_294 + 1.2d)))) { _ = J.Set(J.Get(m_293, N.pos, ref S[1522]), N.y, ref S[1523], (gy_294 + 1.2d));
if ((J.N(J.Get(m_293, N.vy, ref S[1525])) < (-6d))) { _ = J.Set(m_293, N.vy, ref S[1527], ((-J.N(J.Get(m_293, N.vy, ref S[1526]))) * 0.35d));
_ = J.M(G_239, N.shake, ref S[1528], 0.2d);
} else { _ = J.Set(m_293, N.vy, ref S[1529], 0d);
}
}
_ = J.M(J.Get(J.Get(m_293, N.mesh, ref S[1530]), N.position, ref S[1531]), N.copy, ref S[1532], J.Get(m_293, N.pos, ref S[1533]));
_ = J.M(J.Get(m_293, N.mesh, ref S[1534]), N.rotateOnWorldAxis, ref S[1535], J.M(v3_13, N.set, ref S[1536], J.Z(J.Get(m_293, N.dir, ref S[1537]), ref S[1538]), 0d, (-J.Xn(J.Get(m_293, N.dir, ref S[1539]), ref S[1540]))), ((J.Gn(m_293, N.speed, ref S[1541]) * J.N(dt_238)) / 1.25d));
{ double k_306 = 0d;
for (; (k_306 < 3d); k_306++) { { _ = M_fx.spawn_19(J.Get(m_293, N.pos, ref S[1542]), J.O(L6, ((Lib.Random() - 0.5d) * 3d), (1d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 3d)), J.O(L26, (J.T(k_306) ? 16742954d : 16765040d), 0.6d, 0.7d));
} } }
_ = J.M(self, N.fireAt, ref S[1543], J.Get(m_293, N.pos, ref S[1544]), 0.9d, 0d);
bool boom_295 = ((J.Gn(m_293, N.life, ref S[1546]) <= 0d) || (J.Yn(J.Get(m_293, N.pos, ref S[1549]), ref S[1550]) < (-30d)));
{ Arr t125 = J.It(J.Get(G_239, N.gloomlings, ref S[1551])); for (int it125 = 0; it125 < t125.n; it125++) { Val g_307 = t125.a[it125];
{ if ((((!J.T(J.Get(g_307, N.dead, ref S[1552])) && !J.T(J.M(J.Get(m_293, N.hit, ref S[1553]), N.has, ref S[1554], g_307))) && (Lib.Hypot((J.Xn(J.Get(g_307, N.pos, ref S[1563]), ref S[1564]) - J.Xn(J.Get(m_293, N.pos, ref S[1565]), ref S[1566])), (J.Zn(J.Get(g_307, N.pos, ref S[1567]), ref S[1568]) - J.Zn(J.Get(m_293, N.pos, ref S[1569]), ref S[1570]))) < 2.7d)) && (Math.Abs(((J.Yn(J.Get(g_307, N.pos, ref S[1575]), ref S[1576]) + 0.8d) - J.Yn(J.Get(m_293, N.pos, ref S[1577]), ref S[1578]))) < 4d))) { _ = J.M(J.Get(m_293, N.hit, ref S[1579]), N.add, ref S[1580], g_307);
_ = J.M(g_307, N.damage, ref S[1581], 3d, J.Get(m_293, N.pos, ref S[1582]), G_239, 14d, true);
}
} } }
if (boom_295) { _ = M_fx.burst_22(J.Get(m_293, N.pos, ref S[1583]), J.O(L2, 60d, 16747050d, 11d, 0.9d, 0.9d));
_ = M_fx.burst_22(J.Get(m_293, N.pos, ref S[1584]), J.O(L2, 30d, 16769162d, 6d, 0.6d, 0.6d));
_ = J.M(self, N.fireAt, ref S[1585], J.Get(m_293, N.pos, ref S[1586]), 5d, 3d, true);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(G_239, N.shake, ref S[1587], 0.6d);
_ = M_input.rumble_8(1d, 1d, 300d);
_ = J.M(J.Get(G_239, N.scene, ref S[1588]), N.remove, ref S[1589], J.Get(m_293, N.mesh, ref S[1590]));
_ = J.M(J.Get(self, N.meteors, ref S[1591]), N.splice, ref S[1592], i_292, 1d);
}
} } }
return default(Val);
}
public static Val comboKey_16(Val a_25, Val b_26) => J.M(J.M(J.A(a_25, b_26), N.sort, ref S[1593]), N.join, ref S[1594], "+");
public static Val rockMat_19() => (J.NN(rockM_17) ? rockM_17 : (rockM_17 = M_shaders.patchRock_23((Val)new Three.MeshLambertMaterial(J.O(L18, 9273208d)), false, false)));
public static Val turfMat_20() => (J.NN(turfM_18) ? turfM_18 : (turfM_18 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L27, 16777215d, true)))));
public static Val columnGeo_22(Val r_27, Val h_28) { string key_29 = ((J.S(r_27) + "|") + J.S(h_28));
if (J.T(J.GetK(colGeos_21, key_29))) { return J.GetK(colGeos_21, key_29);
}
Val H_30 = J.Add(h_28, (Val)(2d));
double rows_31 = Math.Ceiling((J.N(H_30) / 0.16d));
Val g_32 = (Val)new Three.CylinderGeometry(1d, 1d, H_30, 40d, rows_31);
Val p_33 = J.Get(J.Get(g_32, N.attributes, ref S[1595]), N.position, ref S[1596]);
_ = J.M(g_32, N.translate, ref S[1597], 0d, ((-J.N(H_30)) / 2d), 0d);
{ double i_34 = 0d;
for (; (i_34 < J.N(J.Get(p_33, N.count, ref S[1599]))); i_34++) { { double x_35 = J.N(J.M(p_33, N.getX, ref S[1600], i_34));
double y_36 = J.N(J.M(p_33, N.getY, ref S[1601], i_34));
double z_37 = J.N(J.M(p_33, N.getZ, ref S[1602], i_34));
double q_38 = Lib.Hypot(x_35, z_37);
if ((q_38 < 0.01d)) { continue;
}
double a_39 = Lib.Atan2(z_37, x_35);
double t_40 = ((-y_36) / J.N(H_30));
double led_41 = Lib.Sin(((y_36 * 3.1d) + (Lib.Sin(((a_39 * 2d) + 1d)) * 0.7d)));
double k_42 = (J.N(r_27) * (((((0.96d + (0.14d * t_40)) + (0.045d * Lib.Sin(((a_39 * 5d) + (y_36 * 0.35d))))) + (0.03d * Lib.Sin(((a_39 * 9d) - (y_36 * 0.8d))))) + (0.05d * Lib.Max((-0.4d), led_41))) - (0.05d * Lib.Max(0d, (1d + (y_36 * 4d))))));
_ = J.M(p_33, N.setXYZ, ref S[1603], i_34, (((x_35 / q_38) * k_42) * Lib.Min(1d, q_38)), y_36, (((z_37 / q_38) * k_42) * Lib.Min(1d, q_38)));
} } }
_ = J.M(g_32, N.computeVertexNormals, ref S[1604]);
return J.SetK(colGeos_21, key_29, g_32);
}
}
}
