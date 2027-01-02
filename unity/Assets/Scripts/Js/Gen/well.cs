// Written by unity/tools/translate from src/well.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_well {
static readonly Site[] S = new Site[292];
static readonly Lit L0 = new Lit(N.color);
static readonly Lit L1 = new Lit(N.a, N.b, N.dir, N.len, N.lantern);
static readonly Lit L2 = new Lit(N.g, N.t, N.want, N.lit);
static readonly Lit L3 = new Lit(N.color, N.flatShading);
static readonly Lit L4 = new Lit(N.color, N.emissive);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L7 = new Lit(N.html, N.act);
public static readonly Cls Well_14 = new Cls("Well");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
Well_14.Setup(default(Val));
Well_14.ctor = (Fn)J.F1(Well_14_ctor).o;
Well_14.Method(N.restore, J.F0(Well_14_restore));
Well_14.Method(N.open, J.F1(Well_14_open));
Well_14.Method(N.fireAt, J.F0(Well_14_fireAt));
Well_14.Method(N.waterAt, J.F0(Well_14_waterAt));
Well_14.Method(N.gust, J.F0(Well_14_gust));
Well_14.Method(N.solidHit, J.F0(Well_14_solidHit));
Well_14.Method(N.targets, J.F2(Well_14_targets));
Well_14.Method(N.interact, J.F1(Well_14_interact));
Well_14.Method(N.update, J.F1(Well_14_update));
return default(Val);
}
public static Val Well_14_ctor(Val self, Val G_15) { Val M_16 = default(Val);
Val s_17 = default(Val);
Val d_18 = default(Val);
Val C_19 = default(Val);
Val sp_25 = default(Val);
Val L3_27 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_15);
M_16 = J.Get(G_15, N.moon, ref S[1]);
s_17 = J.Get(G_15, N.scene, ref S[2]);
_ = J.Set(J.Get(G_15, N.state, ref S[6]), N.well, ref S[7], (J.T(out Val t2, J.Get(J.Get(G_15, N.state, ref S[4]), N.well, ref S[5])) ? t2 : (Val)J.O0()));
d_18 = (Val)new Three.Vector3(0.7071d, 0d, 0.7071d);
C_19 = J.M(J.M(J.Get(M_16, N.C, ref S[8]), N.clone, ref S[9]), N.addScaledVector, ref S[10], d_18, 64d);
_ = J.Set(self, N.C, ref S[11], C_19);
double top_20 = J.Gn(M_16, N.cy, ref S[12]);
Val lv_21(Val o_28) { _ = J.Set(J.Get(o_28, N.userData, ref S[14]), N.level, ref S[15], "moon");
_ = J.M(s_17, N.add, ref S[16], o_28);
return o_28;
}
_ = J.Set(self, N.y1, ref S[17], (top_20 - 14d));
_ = J.Set(self, N.y2, ref S[18], (top_20 - 32d));
_ = J.Set(self, N.y3, ref S[19], (top_20 - 46d));
{ Val e_29 = J.M(J.M(J.Get(M_16, N.C, ref S[20]), N.clone, ref S[21]), N.addScaledVector, ref S[22], d_18, 39d);
_ = J.Set(e_29, N.y, ref S[25], M_world.groundAt_145(J.Xn(e_29, ref S[23]), J.Zn(e_29, ref S[24]), (top_20 + 10d)));
Val beam_30 = M_fx.lightBeam_29((Val)(13162751d), 22d, 1d);
_ = J.M(J.Get(beam_30, N.position, ref S[26]), N.copy, ref S[27], e_29);
_ = J.Set(J.Get(beam_30, N.userData, ref S[29]), N.level, ref S[30], "moon");
_ = J.M(s_17, N.add, ref S[31], beam_30);
_ = J.Set(self, N.entry, ref S[32], e_29);
}
Val L1_22 = J.M(J.M(J.M(C_19, N.clone, ref S[33]), N.addScaledVector, ref S[34], d_18, (-8d)), N.setY, ref S[35], J.Get(self, N.y1, ref S[36]));
_ = J.M(M_16, N.pad, ref S[37], L1_22, 4.5d);
Val H_23 = J.M(J.M(C_19, N.clone, ref S[38]), N.setY, ref S[39], (J.N(J.Get(self, N.y1, ref S[40])) - 7d));
_ = J.M(M_16, N.pad, ref S[41], H_23, 1.3d);
_ = J.Set(self, N.lamp1, ref S[43], J.M(M_16, N.lamp, ref S[42], "w1", H_23, 0.8d));
Val L2_24 = J.M(J.M(C_19, N.clone, ref S[44]), N.setY, ref S[45], J.Get(self, N.y2, ref S[46]));
_ = J.M(M_16, N.pad, ref S[47], L2_24, 4d);
sp_25 = J.A();
double n_26 = 14d;
{ double i_31 = 1d;
for (; (i_31 <= n_26); i_31++) { { double a_32 = (Lib.Atan2((J.Zn(L1_22, ref S[48]) - J.Zn(C_19, ref S[49])), (J.Xn(L1_22, ref S[50]) - J.Xn(C_19, ref S[51]))) + ((i_31 / n_26) * 5.2d));
double r_33 = (8d + (Lib.Sin(((i_31 / n_26) * 3.1d)) * 1.5d));
_ = J.M(sp_25, N.push, ref S[52], (Val)new Three.Vector3((J.Xn(C_19, ref S[53]) + (Lib.Cos(a_32) * r_33)), (J.N(J.Get(self, N.y1, ref S[54])) - ((((J.N(J.Get(self, N.y1, ref S[55])) - J.Gn(self, N.y2, ref S[56])) - 1d) * i_31) / n_26)), (J.Zn(C_19, ref S[57]) + (Lib.Sin(a_32) * r_33))));
} } }
_ = J.M(M_16, N.slabRun, ref S[58], sp_25, J.F1((_3, i_34) => (Val)(Lib.Atan2((J.Xn(J.GetK(sp_25, i_34), ref S[59]) - J.Xn(C_19, ref S[60])), (J.Zn(J.GetK(sp_25, i_34), ref S[61]) - J.Zn(C_19, ref S[62]))))));
_ = J.Set(self, N.lamp2, ref S[66], J.M(M_16, N.lamp, ref S[63], "w2", J.M(J.M(L2_24, N.clone, ref S[64]), N.add, ref S[65], (Val)new Three.Vector3(1.8d, 0d, (-1.8d))), 0.9d));
L3_27 = J.M(J.M(J.M(C_19, N.clone, ref S[67]), N.addScaledVector, ref S[68], d_18, 30d), N.setY, ref S[69], J.Get(self, N.y3, ref S[70]));
_ = J.M(M_16, N.pad, ref S[71], L3_27, 6d);
{ Val a_35 = J.M(J.M(L2_24, N.clone, ref S[72]), N.addScaledVector, ref S[73], d_18, 4d);
Val b_36 = J.M(J.M(L3_27, N.clone, ref S[74]), N.addScaledVector, ref S[75], d_18, (-5.5d));
double len_37 = J.N(J.M(a_35, N.distanceTo, ref S[76], b_36));
double k_38 = Lib.Round((len_37 / 2.3d));
Val pts_39 = J.A();
{ double i_43 = 0d;
for (; (i_43 <= k_38); i_43++) { { _ = J.M(pts_39, N.push, ref S[77], J.M(J.M(a_35, N.clone, ref S[78]), N.lerp, ref S[79], b_36, (i_43 / k_38)));
} } }
Val set_40 = J.M(M_16, N.slabRun, ref S[80], pts_39, J.F0((_4) => (Val)(Lib.Atan2(J.Xn(d_18, ref S[81]), J.Zn(d_18, ref S[82])))));
Val g_41 = lv_21((Val)new Three.Group());
_ = J.M(g_41, N.add, ref S[83], (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d), (Val)new Three.MeshBasicMaterial(J.O(L0, 16773296d))));
_ = J.M(g_41, N.add, ref S[84], M_fx.glowSprite_24((Val)(16765056d), 5d, 0.85d));
Val rail_42 = lv_21((Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.06d, len_37, 4d), (Val)new Three.MeshBasicMaterial(J.O(L0, 6974080d))));
_ = J.M(J.M(J.Get(rail_42, N.position, ref S[85]), N.copy, ref S[86], J.M(J.M(a_35, N.clone, ref S[87]), N.lerp, ref S[88], b_36, 0.5d)), N.setY, ref S[89], (((J.Yn(a_35, ref S[90]) + J.Yn(b_36, ref S[91])) / 2d) + 4d));
_ = J.M(rail_42, N.lookAt, ref S[92], J.X(b_36, ref S[93]), (J.Yn(b_36, ref S[94]) + 4d), J.Z(b_36, ref S[95]));
_ = J.M(rail_42, N.rotateX, ref S[96], (Math.PI / 2d));
_ = Lib.Object_assign(set_40, J.O(L1, a_35, b_36, J.M(d_18, N.clone, ref S[97]), len_37, J.O(L2, g_41, 0.02d, 0.02d, true)));
_ = J.Set(self, N.run, ref S[98], set_40);
}
_ = J.Set(self, N.lamps3, ref S[103], J.M(J.A(0d, 1d, 2d), N.map, ref S[99], J.F1((_5, i_44) => { double a_45 = (((J.N(i_44) / 3d) * 6.283d) + 0.5d);
Val q_46 = J.M(J.M(L3_27, N.clone, ref S[100]), N.add, ref S[101], (Val)new Three.Vector3((Lib.Cos(a_45) * 4.4d), 0d, (Lib.Sin(a_45) * 4.4d)));
return J.M(M_16, N.lamp, ref S[102], ("w3" + J.S(i_44)), q_46, 0.8d);
})));
_ = J.Set(self, N.L3, ref S[104], L3_27);
_ = J.Set(self, N.chest, ref S[105], lv_21((Val)new Three.Group()));
_ = J.M(J.Get(J.Get(self, N.chest, ref S[106]), N.position, ref S[107]), N.copy, ref S[108], L3_27);
{ Val wood_47 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 5921402d, true)));
Val silver_48 = (Val)new Three.MeshLambertMaterial(J.O(L4, 14673663d, 2767466d));
Val box_49 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 1d, 1.2d), wood_47);
_ = J.Set(J.Get(box_49, N.position, ref S[110]), N.y, ref S[111], 0.5d);
_ = J.M(J.Get(self, N.chest, ref S[112]), N.add, ref S[113], box_49);
_ = J.Set(self, N.lid, ref S[114], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.lid, ref S[115]), N.position, ref S[116]), N.set, ref S[117], 0d, 1d, (-0.6d));
_ = J.M(J.Get(self, N.chest, ref S[118]), N.add, ref S[119], J.Get(self, N.lid, ref S[120]));
Val lid_50 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 0.4d, 1.2d), wood_47);
_ = J.M(J.Get(lid_50, N.position, ref S[121]), N.set, ref S[122], 0d, 0.2d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[123]), N.add, ref S[124], lid_50);
Val band_51 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.86d, 0.12d, 1.26d), silver_48);
_ = J.M(J.Get(band_51, N.position, ref S[125]), N.set, ref S[126], 0d, 0.42d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[127]), N.add, ref S[128], band_51);
_ = J.Set(self, N.glow, ref S[129], M_fx.glowSprite_24((Val)(13162751d), 0.01d, 0.8d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[132]), N.position, ref S[133]), N.y, ref S[134], 1.4d);
_ = J.M(J.Get(self, N.chest, ref S[135]), N.add, ref S[136], J.Get(self, N.glow, ref S[137]));
_ = J.M(M_world.colliders_155, N.push, ref S[138], J.O(L5, J.X(L3_27, ref S[139]), J.Z(L3_27, ref S[140]), 1.1d, (J.Yn(L3_27, ref S[141]) + 1.2d)));
_ = J.Set(J.Get(self, N.chest, ref S[143]), N.visible, ref S[144], false);
}
_ = J.Set(self, N.guards, ref S[145], J.A());
_ = J.M(J.Get(G_15, N.missions, ref S[146]), N.extra, ref S[147], "moon", "well", "Descend the Lantern Well", J.F0((_6) => (Val)(!!J.T(J.Get(J.Get(J.Get(G_15, N.state, ref S[148]), N.well, ref S[149]), N.seen, ref S[150])))));
return default(Val);
}
public static Val Well_14_restore(Val self) { Val G_52 = J.Get(self, N.G, ref S[151]);
Val Ms_53 = J.Get(J.Get(G_52, N.state, ref S[152]), N.moon, ref S[153]);
{ Arr t8 = J.It((Val)J.A0().Add(J.Get(self, N.lamp1, ref S[154])).Add(J.Get(self, N.lamp2, ref S[155])).AddAll(J.Get(self, N.lamps3, ref S[156]))); for (int it8 = 0; it8 < t8.n; it8++) { Val l_54 = t8.a[it8];
{ if (J.T(J.GetK(J.Get(Ms_53, N.lamps, ref S[157]), J.Get(l_54, N.mid, ref S[158])))) { _ = J.M(l_54, N.light, ref S[159], G_52, true);
}
} } }
if (J.T(J.Get(J.Get(J.Get(G_52, N.state, ref S[160]), N.well, ref S[161]), N.done, ref S[162]))) { _ = J.M(self, N.open, ref S[163], true);
}
return default(Val);
}
public static Val Well_14_open(Val self, Val quiet_55) { Val G_56 = default(Val);
G_56 = J.Get(self, N.G, ref S[164]);
_ = J.Set(J.Get(J.Get(G_56, N.state, ref S[167]), N.well, ref S[168]), N.done, ref S[169], 1d);
_ = J.Set(J.Get(self, N.chest, ref S[171]), N.visible, ref S[172], true);
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[175]), N.rotation, ref S[176]), N.x, ref S[177], (-1.8d));
if (J.T(quiet_55)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(1d, 1d, 600d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.chest, ref S[178]), N.position, ref S[179]), N.clone, ref S[180]), N.setY, ref S[181], (J.Yn(J.Get(J.Get(self, N.chest, ref S[182]), N.position, ref S[183]), ref S[184]) + 1.5d)), J.O(L6, 120d, 13162751d, 9d, 1.4d, 0.6d, 4d));
if (J.NN(out Val t12, J.Get(G_56, N.celebrate, ref S[185]))) { _ = J.CS(t12, G_56, "from the deep chest", "The Moonlight Lantern", "You carry your own light now: ghost stairs hold wherever you stand"); }
_ = Lib.setTimeout(J.F0((_9) => J.M(J.Get(G_56, N.missions, ref S[186]), N.win, ref S[187], "moon", "well", J.M(J.M(J.Get(J.Get(self, N.chest, ref S[188]), N.position, ref S[189]), N.clone, ref S[190]), N.add, ref S[191], (Val)new Three.Vector3(0d, 0d, 2.5d)))), 10d);
_ = J.M(G_56, N.save, ref S[192]);
return default(Val);
}
public static Val Well_14_fireAt(Val self) { return (Val)(false);
}
public static Val Well_14_waterAt(Val self) { return (Val)(false);
}
public static Val Well_14_gust(Val self) { return default(Val);
}
public static Val Well_14_solidHit(Val self) { return (Val)(false);
}
public static Val Well_14_targets(Val self, Val consider_57, Val wantFire_58) { Val G_59 = J.Get(self, N.G, ref S[193]);
if ((!J.Eq(J.Get(G_59, N.level, ref S[194]), (Val)("moon")) || !J.T(wantFire_58))) { return default(Val);
}
Val p_60 = J.Get(J.Get(G_59, N.player, ref S[195]), N.pos, ref S[196]);
{ Arr t13 = J.It((Val)J.A0().Add(J.Get(self, N.lamp1, ref S[197])).Add(J.Get(self, N.lamp2, ref S[198])).AddAll(J.Get(self, N.lamps3, ref S[199]))); for (int it13 = 0; it13 < t13.n; it13++) { Val l_61 = t13.a[it13];
{ if ((!J.T(J.Get(l_61, N.lit, ref S[200])) && (Math.Abs((J.Yn(J.Get(l_61, N.pos, ref S[204]), ref S[205]) - J.Yn(p_60, ref S[206]))) < 24d))) { _ = J.C(consider_57, J.Get(l_61, N.top, ref S[207]), 0.2d);
}
} } }
return default(Val);
}
public static Val Well_14_interact(Val self, Val pl_62) { Val G_63 = J.Get(self, N.G, ref S[208]);
if (((!J.Eq(J.Get(G_63, N.level, ref S[209]), (Val)("moon")) || J.T(J.Get(J.Get(J.Get(G_63, N.state, ref S[210]), N.well, ref S[211]), N.done, ref S[212]))) || !J.T(J.Get(J.Get(self, N.chest, ref S[213]), N.visible, ref S[214])))) { return Val.Null;
}
Val c_64 = J.Get(J.Get(self, N.chest, ref S[215]), N.position, ref S[216]);
if (((Lib.Hypot((J.Xn(pl_62, ref S[221]) - J.Xn(c_64, ref S[222])), (J.Zn(pl_62, ref S[223]) - J.Zn(c_64, ref S[224]))) > 2.6d) || (Math.Abs((J.Yn(pl_62, ref S[227]) - J.Yn(c_64, ref S[228]))) > 2d))) { return Val.Null;
}
if (J.T(J.M(J.Get(self, N.guards, ref S[229]), N.some, ref S[230], J.F1((_16, g_65) => (Val)(!J.T(J.Get(g_65, N.dead, ref S[231]))))))) { return J.O(L7, "The chest is sealed while the gloomwings circle", J.F0((_17) => { return default(Val);
}));
}
return J.O(L7, "<span class=\"btn x\">X</span> Open the chest", J.F0((_18) => J.M(self, N.open, ref S[232])));
}
public static Val Well_14_update(Val self, Val dt_66) { Val G_67 = default(Val);
G_67 = J.Get(self, N.G, ref S[233]);
if (!J.Eq(J.Get(G_67, N.level, ref S[234]), (Val)("moon"))) { return default(Val);
}
Val p_68 = J.Get(J.Get(G_67, N.player, ref S[235]), N.pos, ref S[236]);
Val W_69 = J.Get(J.Get(G_67, N.state, ref S[237]), N.well, ref S[238]);
if (((!J.T(J.Get(W_69, N.seen, ref S[239])) && (J.Yn(p_68, ref S[242]) < J.N(J.Add(J.Get(self, N.y1, ref S[243]), (Val)(2d))))) && (Lib.Hypot((J.Xn(p_68, ref S[250]) - J.Xn(J.Get(self, N.C, ref S[251]), ref S[252])), (J.Zn(p_68, ref S[253]) - J.Zn(J.Get(self, N.C, ref S[254]), ref S[255]))) < 40d))) { _ = J.Set(W_69, N.seen, ref S[256], 1d);
_ = J.M(J.Get(G_67, N.ui, ref S[257]), N.banner, ref S[258], "under the moon", "The Lantern Well", "Only what is lit is there");
_ = J.M(G_67, N.save, ref S[259]);
}
if (((!J.T(J.Get(W_69, N.done, ref S[260])) && J.T(J.M(J.Get(self, N.lamps3, ref S[261]), N.every, ref S[262], J.F1((_20, l_70) => J.Get(l_70, N.lit, ref S[263]))))) && !J.T(J.Get(J.Get(self, N.chest, ref S[264]), N.visible, ref S[265])))) { _ = J.Set(J.Get(self, N.chest, ref S[267]), N.visible, ref S[268], true);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_67, N.ui, ref S[269]), N.hint, ref S[270], "A chest has risen out of the dark.", 5d);
_ = J.Set(self, N.guards, ref S[284], J.M(J.A(0d, 1d, 2d), N.map, ref S[271], J.F1((_21, i_71) => { double a_72 = (J.N(i_71) * 2.1d);
Val g_73 = J.New((Val)M_entities.Gloomwing_85, J.M(J.M(J.Get(self, N.L3, ref S[272]), N.clone, ref S[273]), N.add, ref S[274], (Val)new Three.Vector3((Lib.Cos(a_72) * 5d), 3d, (Lib.Sin(a_72) * 5d))), J.Get(G_67, N.scene, ref S[275]), "moon");
_ = J.Set(J.Get(J.Get(g_73, N.obj, ref S[278]), N.userData, ref S[279]), N.level, ref S[280], "moon");
_ = M_levels.placeNew_13(J.Get(g_73, N.obj, ref S[281]));
_ = J.M(J.Get(G_67, N.gloomlings, ref S[282]), N.push, ref S[283], g_73);
return g_73;
})));
}
_ = J.M(J.Get(J.Get(self, N.glow, ref S[285]), N.scale, ref S[286]), N.setScalar, ref S[287], ((J.T(J.Get(J.Get(self, N.chest, ref S[288]), N.visible, ref S[289])) && !J.T(J.Get(W_69, N.done, ref S[290]))) ? (3d + (Lib.Sin((J.N(J.Get(G_67, N.time, ref S[291])) * 3d)) * 0.5d)) : 0.01d));
return default(Val);
}
}
}
