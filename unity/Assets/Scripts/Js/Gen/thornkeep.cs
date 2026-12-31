// Written by unity/tools/translate from src/thornkeep.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_thornkeep {
static readonly Site[] S = new Site[521];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.color, N.flatShading, N.side);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L6 = new Lit(N.p, N.top, N.inward, N.state, N.leaves, N.plats);
static readonly Lit L7 = new Lit(N.color, N.emissive);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L9 = new Lit(N.p, N.ball, N.t, N.seeds);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L12 = new Lit(N.o, N.p, N.v, N.life);
public static double F1_10;
public static double F2_11;
public static double LEAF_DY_12;
public static readonly Cls Thornkeep_13 = new Cls("Thornkeep");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_10 = default(double); F2_11 = default(double); LEAF_DY_12 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_levels.Init();
M_dungeon.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_10 = 12d;
F2_11 = 24d;
LEAF_DY_12 = 1.6d;
Thornkeep_13.Setup((Val)M_dungeon.Dungeon_16);
Thornkeep_13.ctor = (Fn)J.F1(Thornkeep_13_ctor).o;
Thornkeep_13.Method(N.prize, J.F0(Thornkeep_13_prize));
Thornkeep_13.Method(N.restoreMore, J.F0(Thornkeep_13_restoreMore));
Thornkeep_13.Method(N.burnThorns, J.F1(Thornkeep_13_burnThorns));
Thornkeep_13.Method(N.grow, J.F1(Thornkeep_13_grow));
Thornkeep_13.Method(N.burnVine, J.F1(Thornkeep_13_burnVine));
Thornkeep_13.Method(N.addLeaf, J.F2(Thornkeep_13_addLeaf));
Thornkeep_13.Method(N.fireAt, J.F2(Thornkeep_13_fireAt));
Thornkeep_13.Method(N.waterAt, J.F2(Thornkeep_13_waterAt));
Thornkeep_13.Method(N.gust, J.F2(Thornkeep_13_gust));
Thornkeep_13.Method(N.targets, J.F3(Thornkeep_13_targets));
Thornkeep_13.Method(N.tick, J.F1(Thornkeep_13_tick));
return default(Val);
}
public static Val Thornkeep_13_ctor(Val self, Val G_14) { _ = M_dungeon.Dungeon_16_ctor(self, G_14, J.O(L0, "thornkeep", "bkeep", "bloom", "bloom", "bloom", "keep", "The Thornkeep", "south of Bloomreach", "Burn, water, blow, climb", "Climb the Thornkeep", "Thorns choke the bud. Burn them, then water it.", 6978138d, J.O(L1, "The Heartwood Seed", "One more heart, grown from the oldest tree", 10157930d)));
Val C_15 = J.Get(self, N.C, ref S[0]);
double y0_16 = J.Gn(self, N.y0, ref S[1]);
Val dir_17 = J.Get(self, N.dir, ref S[2]);
Val lv_18 = J.Get(self, N.lv, ref S[3]);
Val s_19 = J.Get(G_14, N.scene, ref S[4]);
_ = J.Set(self, N.stem, ref S[5], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 3832362d, true))));
_ = J.Set(self, N.leafM, ref S[6], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 5943360d, true, Three.DoubleSide))));
_ = J.Set(self, N.leafGeo, ref S[7], (Val)new Three.CircleGeometry(1.15d, 7d));
_ = J.M(J.Get(self, N.leafGeo, ref S[8]), N.rotateX, ref S[9], ((-Math.PI) / 2d));
_ = J.M(J.Get(self, N.leafGeo, ref S[10]), N.scale, ref S[11], 1d, 1d, 0.75d);
Val pdir_20 = J.M(J.Get(self, N.dir, ref S[12]), N.clone, ref S[13]);
_ = J.M(self, N.floor, ref S[14], C_15, (y0_16 + F1_10), 7.5d, 10157930d);
Val P_21 = J.Set(self, N.pillar, ref S[17], J.M(J.M(C_15, N.clone, ref S[15]), N.addScaledVector, ref S[16], pdir_20, 13.2d));
_ = J.Set(P_21, N.y, ref S[18], (y0_16 + F1_10));
{ Val m_26 = J.C(lv_18, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2d, 2.3d, (F1_10 + 6d), 8d), J.Get(self, N.stoneM, ref S[19])));
_ = J.M(J.Get(m_26, N.position, ref S[20]), N.set, ref S[21], J.X(P_21, ref S[22]), (J.Yn(P_21, ref S[23]) - ((F1_10 + 6d) / 2d)), J.Z(P_21, ref S[24]));
_ = J.Set(m_26, N.castShadow, ref S[25], true);
_ = J.M(J.Get(G_14, N.platforms, ref S[26]), N.push, ref S[27], J.O(L4, J.X(P_21, ref S[28]), J.Z(P_21, ref S[29]), 2d, J.Y(P_21, ref S[30]), ((J.Yn(P_21, ref S[31]) - F1_10) - 6d), true));
_ = J.M(M_world.colliders_155, N.push, ref S[32], J.O(L5, J.X(P_21, ref S[33]), J.Z(P_21, ref S[34]), 2d, J.Y(P_21, ref S[35]), true));
}
Val T_22 = J.M(J.M(C_15, N.clone, ref S[36]), N.addScaledVector, ref S[37], pdir_20, 5.2d);
_ = J.Set(T_22, N.y, ref S[38], (y0_16 + F2_11));
_ = J.M(self, N.floor, ref S[39], T_22, J.Y(T_22, ref S[40]), 6d, 10157930d);
_ = J.M(self, N.columns, ref S[41], C_15, 5d, 9.2d, (F2_11 - 1d), 0.9d);
_ = J.M(self, N.beam, ref S[42], T_22, 10157930d);
_ = J.M(self, N.makeChest, ref S[43], J.M(J.M(T_22, N.clone, ref S[44]), N.addScaledVector, ref S[45], pdir_20, (-1.5d)), 4864554d, 10157930d);
Val b1_23 = J.M(J.M(C_15, N.clone, ref S[46]), N.addScaledVector, ref S[47], pdir_20, (-9d));
_ = J.Set(b1_23, N.y, ref S[50], M_world.groundAt_145(J.Xn(b1_23, ref S[48]), J.Zn(b1_23, ref S[49]), (y0_16 + 3d)));
Val b2_24 = J.M(J.M(P_21, N.clone, ref S[51]), N.addScaledVector, ref S[52], pdir_20, (-1d));
_ = J.Set(b2_24, N.y, ref S[54], J.Y(P_21, ref S[53]));
_ = J.Set(self, N.buds, ref S[58], J.A(J.O(L6, b1_23, (y0_16 + F1_10), J.M(pdir_20, N.clone, ref S[55]), "bud", J.A(), J.A()), J.O(L6, b2_24, (y0_16 + F2_11), J.M(J.M(pdir_20, N.clone, ref S[56]), N.negate, ref S[57]), "soil", J.A(), J.A())));
{ Arr t1 = J.It(J.Get(self, N.buds, ref S[59])); for (int it1 = 0; it1 < t1.n; it1++) { Val b_27 = t1.a[it1];
{ _ = J.Set(b_27, N.o, ref S[60], J.C(lv_18, (Val)new Three.Group()));
_ = J.M(J.Get(J.Get(b_27, N.o, ref S[61]), N.position, ref S[62]), N.copy, ref S[63], J.Get(b_27, N.p, ref S[64]));
Val bud_28 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.45d, 8d, 6d), (Val)new Three.MeshLambertMaterial(J.O(L7, 8044624d, 1718794d)));
_ = J.Set(J.Get(bud_28, N.scale, ref S[66]), N.y, ref S[67], 1.4d);
_ = J.Set(J.Get(bud_28, N.position, ref S[69]), N.y, ref S[70], 0.5d);
_ = J.M(J.Get(b_27, N.o, ref S[71]), N.add, ref S[72], bud_28);
_ = J.Set(b_27, N.bud, ref S[73], bud_28);
} } }
{ Val pot_29 = J.C(lv_18, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 0.7d, 0.8d, 10d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 10508858d, true)))));
_ = J.M(J.M(J.Get(pot_29, N.position, ref S[74]), N.copy, ref S[75], b2_24), N.setY, ref S[76], (J.Yn(b2_24, ref S[77]) + 0.2d));
}
_ = J.Set(self, N.thorns, ref S[78], J.C(lv_18, (Val)new Three.Group()));
_ = J.M(J.Get(J.Get(self, N.thorns, ref S[79]), N.position, ref S[80]), N.copy, ref S[81], b1_23);
Val tm_25 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 4860474d, true)));
{ double i_30 = 0d;
for (; (i_30 < 9d); i_30++) { { Val sp_31 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.25d, 1.6d, 4d), tm_25);
double a_32 = ((i_30 / 9d) * 6.283d);
_ = J.M(J.Get(sp_31, N.position, ref S[82]), N.set, ref S[83], (Lib.Cos(a_32) * 1.1d), 0.8d, (Lib.Sin(a_32) * 1.1d));
_ = J.M(J.Get(sp_31, N.rotation, ref S[84]), N.set, ref S[85], (Lib.Sin(a_32) * 0.6d), 0d, ((-Lib.Cos(a_32)) * 0.6d));
_ = J.M(J.Get(self, N.thorns, ref S[86]), N.add, ref S[87], sp_31);
} } }
{ Val bush_33 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1.3d, 0d), tm_25);
_ = J.Set(J.Get(bush_33, N.position, ref S[89]), N.y, ref S[90], 0.9d);
_ = J.Set(J.Get(bush_33, N.scale, ref S[92]), N.y, ref S[93], 0.8d);
_ = J.M(J.Get(self, N.thorns, ref S[94]), N.add, ref S[95], bush_33);
}
_ = J.Set(self, N.thornCol, ref S[100], J.O(L8, J.X(b1_23, ref S[96]), J.Z(b1_23, ref S[97]), 1.6d, (J.Yn(b1_23, ref S[98]) + 2d), (J.Yn(b1_23, ref S[99]) - 1d)));
_ = J.M(M_world.colliders_155, N.push, ref S[101], J.Get(self, N.thornCol, ref S[102]));
_ = J.Set(self, N.thornHp, ref S[103], 2d);
{ Val pp_34 = J.M(J.M(J.M(C_15, N.clone, ref S[104]), N.addScaledVector, ref S[105], J.Get(self, N.side, ref S[106]), 2.6d), N.addScaledVector, ref S[107], pdir_20, 2.5d);
_ = J.Set(pp_34, N.y, ref S[108], (y0_16 + F1_10));
Val ball_35 = J.C(lv_18, (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.9d, 10d, 8d), (Val)new Three.MeshLambertMaterial(J.O(L7, 16052448d, 2763296d))));
_ = J.M(J.M(J.Get(ball_35, N.position, ref S[109]), N.copy, ref S[110], pp_34), N.setY, ref S[111], (J.Yn(pp_34, ref S[112]) + 1.2d));
Val st_36 = J.C(lv_18, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.12d, 0.16d, 0.7d, 6d), J.Get(self, N.stem, ref S[113])));
_ = J.M(J.M(J.Get(st_36, N.position, ref S[114]), N.copy, ref S[115], pp_34), N.setY, ref S[116], (J.Yn(pp_34, ref S[117]) + 0.35d));
_ = J.Set(self, N.puff, ref S[118], J.O(L9, pp_34, ball_35, 0d, J.A()));
_ = J.M(M_world.colliders_155, N.push, ref S[119], J.O(L8, J.X(pp_34, ref S[120]), J.Z(pp_34, ref S[121]), 0.8d, (J.Yn(pp_34, ref S[122]) + 2d), (J.Yn(pp_34, ref S[123]) - 1d)));
}
return default(Val);
}
public static Val Thornkeep_13_prize(Val self) { Val G_37 = J.Get(self, N.G, ref S[124]);
_ = J.Set(J.Tmp(out Val t6, J.Get(G_37, N.state, ref S[125])), N.maxHp, ref S[127], (J.Gn(t6, N.maxHp, ref S[126]) + 1d));
_ = J.Set(J.Get(G_37, N.player, ref S[131]), N.maxHp, ref S[132], J.Get(J.Get(G_37, N.state, ref S[129]), N.maxHp, ref S[130]));
_ = J.Set(J.Get(G_37, N.player, ref S[136]), N.hp, ref S[137], J.Get(J.Get(G_37, N.player, ref S[134]), N.maxHp, ref S[135]));
return default(Val);
}
public static Val Thornkeep_13_restoreMore(Val self) { Val S_38 = J.Get(self, N.S, ref S[138]);
if (J.T(J.Get(S_38, N.thorns, ref S[139]))) { _ = J.M(self, N.burnThorns, ref S[140], true);
}
if (J.T(J.Get(S_38, N.planted, ref S[141]))) { _ = J.Set(J.At(J.Get(self, N.buds, ref S[143]), 1d), N.state, ref S[144], "bud");
}
return default(Val);
}
public static Val Thornkeep_13_burnThorns(Val self, Val quiet_39) { _ = J.Set(J.Get(self, N.S, ref S[146]), N.thorns, ref S[147], 1d);
_ = J.Set(J.Get(self, N.thorns, ref S[149]), N.visible, ref S[150], false);
double i_40 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[151], J.Get(self, N.thornCol, ref S[152])));
if ((i_40 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[153], i_40, 1d);
}
if (J.T(quiet_39)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(J.At(J.Get(self, N.buds, ref S[154]), 0d), N.p, ref S[155]), N.clone, ref S[156]), N.setY, ref S[157], (J.Yn(J.Get(J.At(J.Get(self, N.buds, ref S[158]), 0d), N.p, ref S[159]), ref S[160]) + 1d)), J.O(L10, 50d, 16744496d, 5d, 0.9d, 0.5d, 3d));
_ = J.M(J.Get(self, N.G, ref S[161]), N.hintOnce, ref S[162], "keep-bud", "The bud is free. Water it.", 6d);
_ = J.M(J.Get(self, N.G, ref S[163]), N.save, ref S[164]);
return default(Val);
}
public static Val Thornkeep_13_grow(Val self, Val b_41) { if (!J.Eq(J.Get(b_41, N.state, ref S[165]), (Val)("bud"))) { return default(Val);
}
_ = J.Set(b_41, N.state, ref S[166], "growing");
_ = J.Set(b_41, N.grow, ref S[167], 0d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
return default(Val);
}
public static Val Thornkeep_13_burnVine(Val self, Val b_42) { if ((!J.Eq(J.Get(b_42, N.state, ref S[168]), (Val)("growing")) && !J.Eq(J.Get(b_42, N.state, ref S[169]), (Val)("grown")))) { return default(Val);
}
{ Arr t12 = J.It(J.Get(b_42, N.leaves, ref S[170])); for (int it12 = 0; it12 < t12.n; it12++) { Val o_43 = t12.a[it12];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[171]), N.scene, ref S[172]), N.remove, ref S[173], o_43);
} } }
{ Arr t13 = J.It(J.Get(b_42, N.plats, ref S[174])); for (int it13 = 0; it13 < t13.n; it13++) { Val p_44 = t13.a[it13];
{ double i_45 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[175]), N.platforms, ref S[176]), N.indexOf, ref S[177], p_44));
if ((i_45 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[178]), N.platforms, ref S[179]), N.splice, ref S[180], i_45, 1d);
}
} } }
if (J.T(J.Get(b_42, N.vine, ref S[181]))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[182]), N.scene, ref S[183]), N.remove, ref S[184], J.Get(b_42, N.vine, ref S[185]));
}
_ = J.Set(b_42, N.leaves, ref S[186], J.A());
_ = J.Set(b_42, N.plats, ref S[187], J.A());
_ = J.Set(b_42, N.vine, ref S[188], Val.Null);
_ = J.Set(b_42, N.state, ref S[189], "bud");
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(b_42, N.p, ref S[190]), N.clone, ref S[191]), N.setY, ref S[192], (J.Yn(J.Get(b_42, N.p, ref S[193]), ref S[194]) + 4d)), J.O(L10, 40d, 16744496d, 5d, 0.8d, 0.5d, 3d));
return default(Val);
}
public static Val Thornkeep_13_addLeaf(Val self, Val b_46, Val i_47) { Val perp_48 = (Val)new Three.Vector3((-J.Zn(J.Get(b_46, N.inward, ref S[195]), ref S[196])), 0d, J.X(J.Get(b_46, N.inward, ref S[197]), ref S[198]));
double side_49 = (J.T((J.N(i_47) % 2d)) ? 1d : (-1d));
double y_50 = ((J.Yn(J.Get(b_46, N.p, ref S[199]), ref S[200]) + 0.9d) + (J.N(i_47) * LEAF_DY_12));
bool last_51 = (y_50 >= (J.N(J.Get(b_46, N.top, ref S[202])) - 0.3d));
Val p_52 = J.M(J.M(J.M(J.Get(b_46, N.p, ref S[203]), N.clone, ref S[204]), N.addScaledVector, ref S[205], perp_48, (last_51 ? 0d : (side_49 * 0.8d))), N.addScaledVector, ref S[206], J.Get(b_46, N.inward, ref S[207]), (last_51 ? 1.3d : (-0.6d)));
_ = J.Set(p_52, N.y, ref S[209], Lib.Min(y_50, J.N(J.Add(J.Get(b_46, N.top, ref S[208]), (Val)(0.2d)))));
Val leaf_53 = (Val)new Three.Mesh(J.Get(self, N.leafGeo, ref S[210]), J.Get(self, N.leafM, ref S[211]));
_ = J.M(J.Get(leaf_53, N.position, ref S[212]), N.copy, ref S[213], p_52);
_ = J.Set(J.Get(leaf_53, N.rotation, ref S[217]), N.y, ref S[218], (Lib.Atan2(J.Xn(perp_48, ref S[215]), J.Zn(perp_48, ref S[216])) * side_49));
_ = J.Set(J.Get(leaf_53, N.userData, ref S[220]), N.level, ref S[221], "bloom");
_ = J.M(J.Get(J.Get(self, N.G, ref S[222]), N.scene, ref S[223]), N.add, ref S[224], leaf_53);
_ = M_levels.placeNew_13(leaf_53);
_ = J.M(J.Get(b_46, N.leaves, ref S[225]), N.push, ref S[226], leaf_53);
Val pl_54 = J.O(L4, J.X(p_52, ref S[227]), J.Z(p_52, ref S[228]), 1.15d, J.Y(p_52, ref S[229]), (J.Yn(p_52, ref S[230]) - 0.4d), true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[231]), N.platforms, ref S[232]), N.push, ref S[233], pl_54);
_ = J.M(J.Get(b_46, N.plats, ref S[234]), N.push, ref S[235], pl_54);
return (Val)(last_51);
}
public static Val Thornkeep_13_fireAt(Val self, Val pos_55, Val r_56) { if (!J.T(J.M(self, N.here, ref S[236]))) { return (Val)(false);
}
bool hit_57 = false;
Val b0_58 = J.At(J.Get(self, N.buds, ref S[237]), 0d);
if (((!J.T(J.Get(J.Get(self, N.S, ref S[238]), N.thorns, ref S[239])) && (Lib.Hypot((J.Xn(pos_55, ref S[246]) - J.Xn(J.Get(b0_58, N.p, ref S[247]), ref S[248])), (J.Zn(pos_55, ref S[249]) - J.Zn(J.Get(b0_58, N.p, ref S[250]), ref S[251]))) < J.N(J.Add(r_56, (Val)(1.9d))))) && (Math.Abs(((J.Yn(pos_55, ref S[255]) - J.Yn(J.Get(b0_58, N.p, ref S[256]), ref S[257])) - 1d)) < 2.5d))) { _ = (hit_57 = true);
if ((J.N(J.Set(self, N.thornHp, ref S[261], J.Gn(self, N.thornHp, ref S[260]) - 1d)) <= 0d)) { _ = J.M(self, N.burnThorns, ref S[262]);
} else { _ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(pos_55, J.O(L11, 16d, 16744496d, 4d, 0.6d, 0.4d));
}
}
{ Arr t16 = J.It(J.Get(self, N.buds, ref S[263])); for (int it16 = 0; it16 < t16.n; it16++) { Val b_59 = t16.a[it16];
{ { Arr t17 = J.It(J.Get(b_59, N.plats, ref S[264])); for (int it17 = 0; it17 < t17.n; it17++) { Val p_60 = t17.a[it17];
{ if (((Lib.Hypot((J.Xn(pos_55, ref S[269]) - J.Xn(p_60, ref S[270])), (J.Zn(pos_55, ref S[271]) - J.Zn(p_60, ref S[272]))) < J.N(J.Add(r_56, (Val)(1.2d)))) && (Math.Abs((J.Yn(pos_55, ref S[275]) - J.N(J.Get(p_60, N.top, ref S[276])))) < 1.5d))) { _ = J.M(self, N.burnVine, ref S[277], b_59);
_ = (hit_57 = true);
break;
}
} } }
} } }
return (Val)(hit_57);
}
public static Val Thornkeep_13_waterAt(Val self, Val pos_61, Val r_62) { if (!J.T(J.M(self, N.here, ref S[278]))) { return (Val)(false);
}
bool hit_63 = false;
{ Arr t18 = J.It(J.M(J.Get(self, N.buds, ref S[279]), N.entries, ref S[280])); for (int it18 = 0; it18 < t18.n; it18++) { Val k_64 = J.At(t18.a[it18], 0d);
Val b_65 = J.At(t18.a[it18], 1d);
{ if ((!J.Eq(J.Get(b_65, N.state, ref S[281]), (Val)("bud")) || (J.Eq(k_64, (Val)(0d)) && !J.T(J.Get(J.Get(self, N.S, ref S[282]), N.thorns, ref S[283]))))) { continue;
}
if (((Lib.Hypot((J.Xn(pos_61, ref S[290]) - J.Xn(J.Get(b_65, N.p, ref S[291]), ref S[292])), (J.Zn(pos_61, ref S[293]) - J.Zn(J.Get(b_65, N.p, ref S[294]), ref S[295]))) < J.N(J.Add(r_62, (Val)(1.6d)))) && (Math.Abs(((J.Yn(pos_61, ref S[299]) - J.Yn(J.Get(b_65, N.p, ref S[300]), ref S[301])) - 0.5d)) < 2.5d))) { _ = J.M(self, N.grow, ref S[302], b_65);
_ = (hit_63 = true);
}
} } }
if (((!hit_63 && !J.T(J.Get(J.Get(self, N.S, ref S[303]), N.thorns, ref S[304]))) && (J.N(J.M(pos_61, N.distanceTo, ref S[308], J.Get(J.At(J.Get(self, N.buds, ref S[309]), 0d), N.p, ref S[310]))) < J.N(J.Add(r_62, (Val)(2d)))))) { _ = J.M(J.Get(self, N.G, ref S[311]), N.hintOnce, ref S[312], "keep-thorny", "The thorns drink it all. Burn them first.", 5d);
}
return (Val)(hit_63);
}
public static Val Thornkeep_13_gust(Val self, Val pl_66, Val f_67) { if (!J.T(J.M(self, N.here, ref S[313]))) { return default(Val);
}
Val pf_68 = J.Get(self, N.puff, ref S[314]);
double d_69 = Lib.Hypot((J.Xn(J.Get(pf_68, N.p, ref S[315]), ref S[316]) - J.Xn(J.Get(pl_66, N.pos, ref S[317]), ref S[318])), (J.Zn(J.Get(pf_68, N.p, ref S[319]), ref S[320]) - J.Zn(J.Get(pl_66, N.pos, ref S[321]), ref S[322])));
if ((((d_69 > 9d) || (Math.Abs((J.Yn(J.Get(pf_68, N.p, ref S[327]), ref S[328]) - J.Yn(J.Get(pl_66, N.pos, ref S[329]), ref S[330]))) > 3.5d)) || (J.N(J.Get(pf_68, N.t, ref S[332])) > 0d))) { return default(Val);
}
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.Set(pf_68, N.t, ref S[333], 3d);
double fx_70 = J.Xn(f_67, ref S[334]);
double fz_71 = J.Zn(f_67, ref S[335]);
double n_72 = (J.T(out double t19, Lib.Hypot(fx_70, fz_71)) ? t19 : 1d);
{ double i_73 = (-2d);
for (; (i_73 <= 2d); i_73++) { { double a_74 = (Lib.Atan2((fx_70 / n_72), (fz_71 / n_72)) + (i_73 * 0.12d));
Val v_75 = (Val)new Three.Vector3((Lib.Sin(a_74) * 8d), 3.2d, (Lib.Cos(a_74) * 8d));
Val o_76 = M_fx.glowSprite_24((Val)(16775392d), 0.6d, 0.9d);
_ = J.M(J.Get(o_76, N.position, ref S[336]), N.copy, ref S[337], J.Get(J.Get(pf_68, N.ball, ref S[338]), N.position, ref S[339]));
_ = J.Set(J.Get(o_76, N.userData, ref S[341]), N.level, ref S[342], "bloom");
_ = J.M(J.Get(J.Get(self, N.G, ref S[343]), N.scene, ref S[344]), N.add, ref S[345], o_76);
_ = M_levels.placeNew_13(o_76);
_ = J.M(J.Get(pf_68, N.seeds, ref S[346]), N.push, ref S[347], J.O(L12, o_76, J.M(J.Get(J.Get(pf_68, N.ball, ref S[348]), N.position, ref S[349]), N.clone, ref S[350]), v_75, 4d));
} } }
return default(Val);
}
public static Val Thornkeep_13_targets(Val self, Val consider_77, Val wantFire_78, Val wantWater_79) { if (!J.T(J.M(self, N.here, ref S[351]))) { return default(Val);
}
Val p_80 = J.Get(J.Get(J.Get(self, N.G, ref S[352]), N.player, ref S[353]), N.pos, ref S[354]);
if ((Lib.Hypot((J.Xn(p_80, ref S[361]) - J.Xn(J.Get(self, N.C, ref S[362]), ref S[363])), (J.Zn(p_80, ref S[364]) - J.Zn(J.Get(self, N.C, ref S[365]), ref S[366]))) > 30d)) { return default(Val);
}
Val b0_81 = J.At(J.Get(self, N.buds, ref S[367]), 0d);
if ((J.T(wantFire_78) && !J.T(J.Get(J.Get(self, N.S, ref S[368]), N.thorns, ref S[369])))) { _ = J.C(consider_77, J.M(J.M(J.Get(b0_81, N.p, ref S[370]), N.clone, ref S[371]), N.setY, ref S[372], (J.Yn(J.Get(b0_81, N.p, ref S[373]), ref S[374]) + 1d)), 0.3d);
}
if (J.T(wantWater_79)) { { Arr t21 = J.It(J.M(J.Get(self, N.buds, ref S[375]), N.entries, ref S[376])); for (int it21 = 0; it21 < t21.n; it21++) { Val k_82 = J.At(t21.a[it21], 0d);
Val b_83 = J.At(t21.a[it21], 1d);
{ if (((J.Eq(J.Get(b_83, N.state, ref S[377]), (Val)("bud")) && (J.T(k_82) || J.T(J.Get(J.Get(self, N.S, ref S[378]), N.thorns, ref S[379])))) && (Math.Abs((J.Yn(J.Get(b_83, N.p, ref S[383]), ref S[384]) - J.Yn(p_80, ref S[385]))) < 4d))) { _ = J.C(consider_77, J.M(J.M(J.Get(b_83, N.p, ref S[386]), N.clone, ref S[387]), N.setY, ref S[388], (J.Yn(J.Get(b_83, N.p, ref S[389]), ref S[390]) + 0.6d)), 0.3d);
}
} } }
}
if ((((!J.T(wantFire_78) && !J.T(wantWater_79)) && (J.Gn(J.Get(self, N.S, ref S[391]), N.planted, ref S[392]) != 1d)) && (Math.Abs((J.Yn(J.Get(J.Get(self, N.puff, ref S[397]), N.p, ref S[398]), ref S[399]) - J.Yn(p_80, ref S[400]))) < 3.5d))) { _ = J.C(consider_77, J.Get(J.Get(J.Get(self, N.puff, ref S[401]), N.ball, ref S[402]), N.position, ref S[403]), 0.2d);
}
return default(Val);
}
public static Val Thornkeep_13_tick(Val self, Val dt_84) { Val G_85 = J.Get(self, N.G, ref S[404]);
{ Arr t22 = J.It(J.Get(self, N.buds, ref S[405])); for (int it22 = 0; it22 < t22.n; it22++) { Val b_88 = t22.a[it22];
{ _ = J.Set(J.Get(b_88, N.bud, ref S[408]), N.visible, ref S[409], !J.Eq(J.Get(b_88, N.state, ref S[407]), (Val)("soil")));
_ = J.M(J.Get(J.Get(b_88, N.bud, ref S[410]), N.scale, ref S[411]), N.setScalar, ref S[412], (J.Eq(J.Get(b_88, N.state, ref S[413]), (Val)("bud")) ? (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[414])) * 3d)) * 0.08d)) : 0.6d));
if (J.Eq(J.Get(b_88, N.state, ref S[415]), (Val)("growing"))) { _ = J.Set(b_88, N.grow, ref S[417], J.Add(J.Get(b_88, N.grow, ref S[416]), dt_84));
double want_89 = Math.Floor((J.N(J.Get(b_88, N.grow, ref S[418])) / 0.22d));
if (!J.T(J.Get(b_88, N.vine, ref S[419]))) { _ = J.Set(b_88, N.vine, ref S[421], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.2d, 0.3d, 1d, 6d), J.Get(self, N.stem, ref S[420])));
_ = J.M(J.Get(J.Get(b_88, N.vine, ref S[422]), N.geometry, ref S[423]), N.translate, ref S[424], 0d, 0.5d, 0d);
_ = J.M(J.Get(J.Get(b_88, N.vine, ref S[425]), N.position, ref S[426]), N.copy, ref S[427], J.Get(b_88, N.p, ref S[428]));
_ = J.Set(J.Get(J.Get(b_88, N.vine, ref S[431]), N.userData, ref S[432]), N.level, ref S[433], "bloom");
_ = J.M(J.Get(G_85, N.scene, ref S[434]), N.add, ref S[435], J.Get(b_88, N.vine, ref S[436]));
_ = M_levels.placeNew_13(J.Get(b_88, N.vine, ref S[437]));
}
while (((J.Len(J.Get(b_88, N.leaves, ref S[439])) < want_89) && J.Eq(J.Get(b_88, N.state, ref S[440]), (Val)("growing")))) { if (J.T(J.M(self, N.addLeaf, ref S[441], b_88, J.Len(J.Get(b_88, N.leaves, ref S[442]))))) { _ = J.Set(b_88, N.state, ref S[443], "grown");
}
_ = M_audio.sfx_20((Val)("pop"), 0.4d);
}
_ = J.Set(J.Get(J.Get(b_88, N.vine, ref S[450]), N.scale, ref S[451]), N.y, ref S[452], Lib.Max(0.1d, Lib.Min(((J.N(J.Get(b_88, N.top, ref S[446])) - J.Yn(J.Get(b_88, N.p, ref S[447]), ref S[448])) + 0.4d), ((J.Len(J.Get(b_88, N.leaves, ref S[449])) * LEAF_DY_12) + 0.6d))));
}
} } }
Val pf_86 = J.Get(self, N.puff, ref S[453]);
_ = J.Set(pf_86, N.t, ref S[455], (J.N(J.Get(pf_86, N.t, ref S[454])) - J.N(dt_84)));
_ = J.M(J.Get(J.Get(pf_86, N.ball, ref S[456]), N.scale, ref S[457]), N.setScalar, ref S[458], ((J.N(J.Get(pf_86, N.t, ref S[460])) > 0d) ? (0.6d + ((3d - J.N(J.Get(pf_86, N.t, ref S[461]))) * 0.13d)) : 1d));
Val b2_87 = J.At(J.Get(self, N.buds, ref S[462]), 1d);
{ Arr t26 = J.It(J.Get(pf_86, N.seeds, ref S[463])); for (int it26 = 0; it26 < t26.n; it26++) { Val sd_90 = t26.a[it26];
{ _ = J.Set(sd_90, N.life, ref S[465], (J.Gn(sd_90, N.life, ref S[464]) - J.N(dt_84)));
_ = J.Set(J.Tmp(out Val t27, J.Get(sd_90, N.v, ref S[466])), N.y, ref S[468], (J.Yn(t27, ref S[467]) - (J.N(dt_84) * 5d)));
_ = J.M(J.Get(sd_90, N.p, ref S[469]), N.addScaledVector, ref S[470], J.Get(sd_90, N.v, ref S[471]), dt_84);
_ = J.M(J.Get(J.Get(sd_90, N.o, ref S[472]), N.position, ref S[473]), N.copy, ref S[474], J.Get(sd_90, N.p, ref S[475]));
if (((J.Eq(J.Get(b2_87, N.state, ref S[476]), (Val)("soil")) && (Lib.Hypot((J.Xn(J.Get(sd_90, N.p, ref S[485]), ref S[486]) - J.Xn(J.Get(b2_87, N.p, ref S[487]), ref S[488])), (J.Zn(J.Get(sd_90, N.p, ref S[489]), ref S[490]) - J.Zn(J.Get(b2_87, N.p, ref S[491]), ref S[492]))) < 2.2d)) && (Math.Abs((J.Yn(J.Get(sd_90, N.p, ref S[497]), ref S[498]) - J.Yn(J.Get(b2_87, N.p, ref S[499]), ref S[500]))) < 3d))) { _ = J.Set(b2_87, N.state, ref S[501], "bud");
_ = J.Set(J.Get(self, N.S, ref S[503]), N.planted, ref S[504], 1d);
_ = J.Set(sd_90, N.life, ref S[505], 0d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.Get(b2_87, N.p, ref S[506]), J.O(L10, 24d, 10157930d, 3d, 0.7d, 0.4d, 2d));
_ = J.M(J.Get(G_85, N.ui, ref S[507]), N.hint, ref S[508], "A seed takes root in the pot. Water it.", 5d);
_ = J.M(G_85, N.save, ref S[509]);
}
} } }
{ Arr t29 = J.It(J.Get(pf_86, N.seeds, ref S[510])); for (int it29 = 0; it29 < t29.n; it29++) { Val sd_91 = t29.a[it29];
{ if ((J.Gn(sd_91, N.life, ref S[512]) <= 0d)) { _ = J.M(J.Get(G_85, N.scene, ref S[513]), N.remove, ref S[514], J.Get(sd_91, N.o, ref S[515]));
}
} } }
_ = J.Set(pf_86, N.seeds, ref S[520], J.M(J.Get(pf_86, N.seeds, ref S[516]), N.filter, ref S[517], J.F1((_13, sd_92) => (Val)((J.Gn(sd_92, N.life, ref S[519]) > 0d)))));
return default(Val);
}
}
}
