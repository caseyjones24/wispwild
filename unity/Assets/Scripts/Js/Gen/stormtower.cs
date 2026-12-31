// Written by unity/tools/translate from src/stormtower.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_stormtower {
static readonly Site[] S = new Site[243];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.side);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.cloud);
static readonly Lit L5 = new Lit(N.i, N.home, N.pos, N.vel, N.alt, N.rest, N.g, N.plat, N.spark, N.wet, N.thunder, N.strikeT, N.bolt, N.idle);
static readonly Lit L6 = new Lit(N.color, N.flatShading);
static readonly Lit L7 = new Lit(N.i, N.p, N.top, N.ball, N.glow);
static readonly Lit L8 = new Lit(N.color);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L10 = new Lit(N.x, N.y, N.z);
static readonly Lit L11 = new Lit(N.color, N.life, N.size);
public static double F1_11;
public static double F2_12;
public static Val v3_13;
public static readonly Cls StormTower_14 = new Cls("StormTower");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_11 = default(double); F2_12 = default(double); v3_13 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_shaders.Init();
M_dungeon.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_11 = 12d;
F2_12 = 24d;
v3_13 = (Val)new Three.Vector3();
StormTower_14.Setup((Val)M_dungeon.Dungeon_16);
StormTower_14.ctor = (Fn)J.F1(StormTower_14_ctor).o;
StormTower_14.Method(N.restoreMore, J.F0(StormTower_14_restoreMore));
StormTower_14.Method(N.strike, J.F2(StormTower_14_strike));
StormTower_14.Method(N.pound, J.F1(StormTower_14_pound));
StormTower_14.Method(N.tick, J.F1(StormTower_14_tick));
return default(Val);
}
public static Val StormTower_14_ctor(Val self, Val G_15) { Val dir_18 = default(Val);
Val side_19 = default(Val);
Val lv_20 = default(Val);
Val St_21 = default(Val);
Val Fc_23 = default(Val);
Val puff_28 = default(Val);
double seed_29 = default(double);
Val copper_34 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_15, J.O(L0, "stormtower", "stower", "storm", "storm", "storm", "tower", "The Thunder Tower", "south of Stormcrest", "Lift, soak, strike, rise", "Break the seal of the Thunder Tower", "Light the bowl and push a cloud over it. Hot air lifts clouds.", 5922928d, J.O(L1, "The Thunder Crest", "A ground pound calls lightning down on foes close by", 12572927d)));
Val C_16 = J.Get(self, N.C, ref S[0]);
double y0_17 = J.Gn(self, N.y0, ref S[1]);
dir_18 = J.Get(self, N.dir, ref S[2]);
side_19 = J.Get(self, N.side, ref S[3]);
lv_20 = J.Get(self, N.lv, ref S[4]);
St_21 = J.Get(G_15, N.storm, ref S[5]);
Val S_22 = J.Get(self, N.S, ref S[6]);
_ = J.Set(S_22, N.rods, ref S[8], (J.T(out Val t1, J.Get(S_22, N.rods, ref S[7])) ? t1 : J.A(0d, 0d)));
Fc_23 = J.Set(self, N.F1c, ref S[11], J.M(J.M(C_16, N.clone, ref S[9]), N.addScaledVector, ref S[10], dir_18, 3d));
_ = J.Set(Fc_23, N.y, ref S[12], (y0_17 + F1_11));
_ = J.M(self, N.floor, ref S[13], Fc_23, J.Y(Fc_23, ref S[14]), 6.5d, 12572927d);
Val T_24 = J.M(J.M(C_16, N.clone, ref S[15]), N.addScaledVector, ref S[16], dir_18, 11d);
_ = J.Set(T_24, N.y, ref S[17], (y0_17 + F2_12));
_ = J.M(self, N.floor, ref S[18], T_24, J.Y(T_24, ref S[19]), 5.5d, 12572927d);
_ = J.M(self, N.beam, ref S[20], T_24, 12572927d);
_ = J.M(self, N.makeChest, ref S[21], J.M(J.M(T_24, N.clone, ref S[22]), N.addScaledVector, ref S[23], dir_18, 1.6d), 3817552d, 12572927d);
_ = J.M(self, N.columns, ref S[24], J.M(J.M(C_16, N.clone, ref S[25]), N.addScaledVector, ref S[26], dir_18, 4d), 5d, 11.5d, (F2_12 - 1d), 0.2d);
_ = J.Set(self, N.seal, ref S[27], J.C(lv_20, (Val)new Three.Mesh((Val)new Three.SphereGeometry(5.9d, 24d, 12d, 0d, 6.283d, 0d, (Math.PI / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L2, 12572927d, true, 0.22d, false, Three.DoubleSide)))));
_ = J.M(J.Get(J.Get(self, N.seal, ref S[28]), N.position, ref S[29]), N.copy, ref S[30], T_24);
_ = J.Set(self, N.sealCol, ref S[35], J.O(L3, J.X(T_24, ref S[31]), J.Z(T_24, ref S[32]), 5.6d, (J.Yn(T_24, ref S[33]) + 6d), (J.Yn(T_24, ref S[34]) - 1.5d)));
_ = J.M(M_world.colliders_155, N.push, ref S[36], J.Get(self, N.sealCol, ref S[37]));
Val bowl_25(Val p_35, double si_36) { Val b_37 = J.New((Val)M_entities.Brazier_49, ("stormT" + J.S(si_36)), p_35, J.Get(G_15, N.scene, ref S[38]));
_ = J.Set(J.Get(J.Get(b_37, N.obj, ref S[41]), N.userData, ref S[42]), N.level, ref S[43], "storm");
_ = J.Set(b_37, N.isle, ref S[44], "storm");
_ = J.Set(b_37, N.si, ref S[45], si_36);
_ = J.M(J.Get(St_21, N.bowls, ref S[46]), N.push, ref S[47], b_37);
_ = J.M(J.Get(G_15, N.allLamps, ref S[48]), N.push, ref S[49], b_37);
return b_37;
}
Val bA_26 = J.M(J.M(C_16, N.clone, ref S[50]), N.addScaledVector, ref S[51], dir_18, (-6.5d));
_ = J.Set(bA_26, N.y, ref S[52], y0_17);
Val bB_27 = J.M(J.M(C_16, N.clone, ref S[53]), N.addScaledVector, ref S[54], dir_18, 2d);
_ = J.Set(bB_27, N.y, ref S[55], (y0_17 + F1_11));
_ = J.Set(self, N.bowls, ref S[56], J.A(bowl_25(bA_26, 3d), bowl_25(bB_27, 4d)));
_ = J.M(M_world.colliders_155, N.push, ref S[57], J.O(L3, J.X(bA_26, ref S[58]), J.Z(bA_26, ref S[59]), 0.9d, (y0_17 + 1.5d), (y0_17 - 1d)), J.O(L3, J.X(bB_27, ref S[60]), J.Z(bB_27, ref S[61]), 0.9d, (J.Yn(bB_27, ref S[62]) + 1.5d), (J.Yn(bB_27, ref S[63]) - 1d)));
puff_28 = (Val)new Three.IcosahedronGeometry(1d, 2d);
seed_29 = 77d;
double R_30() => ((seed_29 = ((seed_29 * 16807d) % 2147483647d)) / 2147483647d);
Val cloud_31(Val p_38, double i_39) { Val g_40 = J.C(lv_20, (Val)new Three.Group());
_ = J.M(J.Get(g_40, N.position, ref S[64]), N.copy, ref S[65], p_38);
{ double k_44 = 0d;
for (; (k_44 < 7d); k_44++) { { Val m_45 = (Val)new Three.Mesh(puff_28, J.Get(St_21, N.cloudM, ref S[66]));
double a_46 = ((k_44 / 7d) * 6.283d);
double d_47 = (J.T(k_44) ? (1.5d + (R_30() * 0.6d)) : 0d);
_ = J.M(J.Get(m_45, N.position, ref S[67]), N.set, ref S[68], (Lib.Cos(a_46) * d_47), ((R_30() - 0.3d) * 0.5d), (Lib.Sin(a_46) * d_47));
_ = J.M(J.Get(m_45, N.scale, ref S[69]), N.set, ref S[70], (1.5d + (R_30() * 0.6d)), (0.8d + (R_30() * 0.4d)), (1.5d + (R_30() * 0.6d)));
_ = J.M(g_40, N.add, ref S[71], m_45);
} } }
Val spark_41 = M_fx.glowSprite_24((Val)(12572927d), 0.01d, 0.9d);
_ = J.Set(J.Get(spark_41, N.position, ref S[73]), N.y, ref S[74], (-0.6d));
_ = J.M(g_40, N.add, ref S[75], spark_41);
Val plat_42 = J.O(L4, J.X(p_38, ref S[76]), J.Z(p_38, ref S[77]), 2.7d, (J.Yn(p_38, ref S[78]) + 0.7d), (J.Yn(p_38, ref S[79]) + 0.3d), true, 0d, 0d, true);
_ = J.M(J.Get(G_15, N.platforms, ref S[80]), N.push, ref S[81], plat_42);
Val c_43 = J.O(L5, i_39, J.M(p_38, N.clone, ref S[82]), J.M(p_38, N.clone, ref S[83]), (Val)new Three.Vector3(), J.Y(p_38, ref S[84]), J.Y(p_38, ref S[85]), g_40, plat_42, spark_41, 0d, 0d, 1d, Val.Null, 0d);
_ = J.M(J.Get(St_21, N.clouds, ref S[86]), N.push, ref S[87], c_43);
return c_43;
}
Val cA_32 = J.M(J.M(J.M(C_16, N.clone, ref S[88]), N.addScaledVector, ref S[89], dir_18, (-6.5d)), N.addScaledVector, ref S[90], side_19, 5.5d);
_ = J.Set(cA_32, N.y, ref S[91], (y0_17 + 2.4d));
Val cB_33 = J.M(J.M(J.M(Fc_23, N.clone, ref S[92]), N.addScaledVector, ref S[93], side_19, (-2.5d)), N.addScaledVector, ref S[94], dir_18, 1d);
_ = J.Set(cB_33, N.y, ref S[96], (J.Yn(Fc_23, ref S[95]) + 2.4d));
_ = J.Set(self, N.clouds, ref S[97], J.A(cloud_31(cA_32, 10d), cloud_31(cB_33, 11d)));
copper_34 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L6, 12614218d, true)));
_ = J.Set(self, N.rods, ref S[124], J.M(J.A(1d, (-1d)), N.map, ref S[98], J.F2((_5, sg_48, i_49) => { Val p_50 = J.M(J.M(J.M(Fc_23, N.clone, ref S[99]), N.addScaledVector, ref S[100], side_19, (J.N(sg_48) * 4.6d)), N.addScaledVector, ref S[101], dir_18, (-1.5d));
Val g_51 = J.C(lv_20, (Val)new Three.Group());
_ = J.M(J.Get(g_51, N.position, ref S[102]), N.copy, ref S[103], p_50);
Val pole_52 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.12d, 0.2d, 2.2d, 6d), copper_34);
_ = J.Set(J.Get(pole_52, N.position, ref S[105]), N.y, ref S[106], 1.1d);
_ = J.M(g_51, N.add, ref S[107], pole_52);
Val ball_53 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.4d, 12d, 8d), copper_34);
_ = J.Set(J.Get(ball_53, N.position, ref S[109]), N.y, ref S[110], 2.3d);
_ = J.M(g_51, N.add, ref S[111], ball_53);
Val glow_54 = M_fx.glowSprite_24((Val)(12572927d), 0.01d, 0.95d);
_ = J.Set(J.Get(glow_54, N.position, ref S[113]), N.y, ref S[114], 2.3d);
_ = J.M(g_51, N.add, ref S[115], glow_54);
_ = J.M(M_world.colliders_155, N.push, ref S[116], J.O(L3, J.X(p_50, ref S[117]), J.Z(p_50, ref S[118]), 0.5d, (J.Yn(p_50, ref S[119]) + 2.4d), (J.Yn(p_50, ref S[120]) - 1d)));
return J.O(L7, i_49, p_50, J.M(J.M(p_50, N.clone, ref S[121]), N.setY, ref S[122], (J.Yn(p_50, ref S[123]) + 2.4d)), ball_53, glow_54);
})));
return default(Val);
}
public static Val StormTower_14_restoreMore(Val self) { Val Ss_56 = default(Val);
Val S_55 = J.Get(self, N.S, ref S[125]);
Ss_56 = J.Get(J.Get(J.Get(self, N.G, ref S[126]), N.state, ref S[127]), N.storm, ref S[128]);
_ = J.M(J.Get(S_55, N.rods, ref S[129]), N.forEach, ref S[130], J.F2((_7, v_57, i_58) => { if (J.T(v_57)) { _ = J.M(self, N.strike, ref S[131], J.GetK(J.Get(self, N.rods, ref S[132]), i_58), true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.bowls, ref S[133]), N.forEach, ref S[134], J.F1((_8, b_59) => { if (J.T((J.NN(out Val t7, J.Get(Ss_56, N.fires, ref S[135])) ? J.GetK(t7, J.Get(b_59, N.si, ref S[136])) : default(Val)))) { _ = J.M(b_59, N.light, ref S[137], J.Get(self, N.G, ref S[138]), true);
}
return default(Val);
}));
return default(Val);
}
public static Val StormTower_14_strike(Val self, Val r_60, Val quiet_61) { Val S_62 = J.Get(self, N.S, ref S[139]);
_ = J.SetK(J.Get(S_62, N.rods, ref S[142]), J.Get(r_60, N.i, ref S[141]), 1d);
_ = J.Set(J.Get(r_60, N.ball, ref S[144]), N.material, ref S[145], (Val)new Three.MeshBasicMaterial(J.O(L8, 14674687d)));
Val both_63 = J.M(J.Get(S_62, N.rods, ref S[146]), N.every, ref S[147], Lib.g_Boolean);
if (J.T(both_63)) { _ = J.Set(J.Get(self, N.seal, ref S[149]), N.visible, ref S[150], false);
double i_64 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[151], J.Get(self, N.sealCol, ref S[152])));
if ((i_64 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[153], i_64, 1d);
}
}
if (J.T(quiet_61)) { return default(Val);
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[154]), N.storm, ref S[155]), N.zap, ref S[156], J.Get(J.At(J.Get(self, N.clouds, ref S[157]), 1d), N.pos, ref S[158]), J.Get(r_60, N.top, ref S[159]));
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
_ = M_fx.burst_22(J.Get(r_60, N.top, ref S[160]), J.O(L9, 50d, 14674687d, 7d, 0.8d, 0.5d, 3d));
if (J.T(both_63)) { _ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[161]), N.ui, ref S[162]), N.banner, ref S[163], "both rods sing", "The seal breaks", "Ride a cloud up to the top");
} else { _ = J.M(J.Get(J.Get(self, N.G, ref S[164]), N.ui, ref S[165]), N.hint, ref S[166], "One rod struck. One more.", 4d);
}
_ = J.M(J.Get(self, N.G, ref S[167]), N.save, ref S[168]);
return default(Val);
}
public static Val StormTower_14_pound(Val self, Val p_65) { if (!J.T(J.Get(J.Get(self, N.S, ref S[169]), N.done, ref S[170]))) { return default(Val);
}
Val G_66 = J.Get(self, N.G, ref S[171]);
double n_67 = 0d;
{ Arr t11 = J.It(J.Get(G_66, N.gloomlings, ref S[172])); for (int it11 = 0; it11 < t11.n; it11++) { Val g_68 = t11.a[it11];
{ if (((!J.T(J.Get(g_68, N.dead, ref S[173])) && (J.N(J.M(J.Get(g_68, N.pos, ref S[176]), N.distanceTo, ref S[177], p_65)) < 6d)) && (n_67 < 4d))) { n_67++;
_ = J.M(g_68, N.damage, ref S[178], 2d, p_65, G_66, 6d, true);
_ = M_fx.burst_22(J.M(J.M(J.Get(g_68, N.pos, ref S[179]), N.clone, ref S[180]), N.setY, ref S[181], (J.Yn(J.Get(g_68, N.pos, ref S[182]), ref S[183]) + 1.2d)), J.O(L9, 30d, 14674687d, 6d, 0.5d, 0.4d, 4d));
{ double k_69 = 0d;
for (; (k_69 < 10d); k_69++) { { _ = M_fx.spawn_19(J.M(v3_13, N.set, ref S[184], J.X(J.Get(g_68, N.pos, ref S[185]), ref S[186]), ((J.Yn(J.Get(g_68, N.pos, ref S[187]), ref S[188]) + 1d) + (k_69 * 0.8d)), J.Z(J.Get(g_68, N.pos, ref S[189]), ref S[190])), J.O(L10, ((Lib.Random() - 0.5d) * 2d), 2d, ((Lib.Random() - 0.5d) * 2d)), J.O(L11, 15660287d, 0.3d, 0.35d));
} } }
}
} } }
if (J.T(n_67)) { _ = M_audio.sfx_20((Val)("thunder"), 0.6d);
if (J.Is1(out Val t12, J.Get(G_66, N.ui, ref S[191])) && J.NN(out Val t13, J.Get(t12, N.flash, ref S[192]))) { _ = J.CS(t13, t12, 0.12d, "#dfeaff"); }
}
return default(Val);
}
public static Val StormTower_14_tick(Val self, Val dt_70) { Val S_71 = J.Get(self, N.S, ref S[193]);
{ Arr t14 = J.It(J.Get(self, N.rods, ref S[194])); for (int it14 = 0; it14 < t14.n; it14++) { Val r_72 = t14.a[it14];
{ _ = J.M(J.Get(J.Get(r_72, N.glow, ref S[195]), N.scale, ref S[196]), N.setScalar, ref S[197], (J.T(J.GetK(J.Get(S_71, N.rods, ref S[198]), J.Get(r_72, N.i, ref S[199]))) ? (3.5d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[200])) * 5d)), J.Get(r_72, N.i, ref S[201])))) * 0.5d)) : 0.01d));
} } }
if (J.T(J.Get(J.Get(self, N.seal, ref S[202]), N.visible, ref S[203]))) { _ = J.Set(J.Get(J.Get(self, N.seal, ref S[207]), N.material, ref S[208]), N.opacity, ref S[209], (0.18d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[206])) * 2d)) * 0.05d)));
}
{ Arr t16 = J.It(J.Get(J.Get(J.Get(self, N.G, ref S[210]), N.storm, ref S[211]), N.clouds, ref S[212])); for (int it16 = 0; it16 < t16.n; it16++) { Val c_73 = t16.a[it16];
{ if ((J.Gn(c_73, N.thunder, ref S[214]) > 0d)) { { Arr t17 = J.It(J.Get(self, N.rods, ref S[215])); for (int it17 = 0; it17 < t17.n; it17++) { Val r_74 = t17.a[it17];
{ if (((!J.T(J.GetK(J.Get(S_71, N.rods, ref S[216]), J.Get(r_74, N.i, ref S[217]))) && (Lib.Hypot((J.Xn(J.Get(c_73, N.pos, ref S[226]), ref S[227]) - J.Xn(J.Get(r_74, N.p, ref S[228]), ref S[229])), (J.Zn(J.Get(c_73, N.pos, ref S[230]), ref S[231]) - J.Zn(J.Get(r_74, N.p, ref S[232]), ref S[233]))) < 4d)) && (Math.Abs((J.Yn(J.Get(c_73, N.pos, ref S[238]), ref S[239]) - J.Yn(J.Get(r_74, N.top, ref S[240]), ref S[241]))) < 6d))) { _ = J.M(self, N.strike, ref S[242], r_74);
}
} } }
}
} } }
return default(Val);
}
}
}
