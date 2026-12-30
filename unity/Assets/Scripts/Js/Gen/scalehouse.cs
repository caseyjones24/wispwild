// Written by unity/tools/translate from src/scalehouse.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_scalehouse {
static readonly Site[] S = new Site[161];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.water);
static readonly Lit L5 = new Lit(N.color);
static readonly Lit L6 = new Lit(N.color, N.emissive);
static readonly Lit L7 = new Lit(N.@base, N.rope, N.to, N.floorY);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size);
public static double DRIP_7;
public static readonly Cls Scalehouse_8 = new Cls("Scalehouse");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; DRIP_7 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_shaders.Init();
M_world.Init();
M_audio.Init();
M_fx.Init();
Main();
}
static Val Main() { Val self = default(Val);
DRIP_7 = 3d;
Scalehouse_8.Setup((Val)M_dungeon.Dungeon_16);
Scalehouse_8.ctor = (Fn)J.F1(Scalehouse_8_ctor).o;
Scalehouse_8.Method(N.tick, J.F1(Scalehouse_8_tick));
Scalehouse_8.Method(N.prize, J.F0(Scalehouse_8_prize));
return default(Val);
}
public static Val Scalehouse_8_ctor(Val self, Val G_9) { Val C_11 = default(Val);
double y0_12 = default(double);
Val dir_13 = default(Val);
Val side_14 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_9, J.O(L0, "scalehouse", "tscale", "tee", "tee", "tee", "Scalehouse", "The Scalehouse", "east of Teeterfall", "Weigh, wait, throw", "Reach the top of the Scalehouse", "The drip keeps filling the far pan. Boil it dry, then be quick.", 10521200d, J.O(L1, "The Tumbler's Sash", "Dodge a second time in the air", 15253600d)));
Val T_10 = J.Get(G_9, N.tee, ref S[0]);
C_11 = J.Get(self, N.C, ref S[1]);
y0_12 = J.Gn(self, N.y0, ref S[2]);
dir_13 = J.Get(self, N.dir, ref S[3]);
side_14 = J.Get(self, N.side, ref S[4]);
Val at_15(double a_23, double b_24, double y_25) => J.M(J.M(J.M(J.M(C_11, N.clone, ref S[5]), N.addScaledVector, ref S[6], dir_13, a_23), N.addScaledVector, ref S[7], side_14, b_24), N.setY, ref S[8], (y0_12 + y_25));
double F1_16 = 7.9d;
_ = J.Set(self, N.f1, ref S[9], at_15(2d, 0d, F1_16));
_ = J.M(self, N.floor, ref S[10], J.Get(self, N.f1, ref S[11]), J.Y(J.Get(self, N.f1, ref S[12]), ref S[13]), 6.5d, 15253600d);
Val colM_17 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 9068600d, true)));
Val col_18 = J.M(self, N.lv, ref S[14], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1.8d, F1_16, 10d), colM_17));
_ = J.Set(J.Get(col_18, N.userData, ref S[16]), N.look, ref S[17], "brick");
_ = J.M(J.M(J.Get(col_18, N.position, ref S[18]), N.copy, ref S[19], J.Get(self, N.f1, ref S[20])), N.setY, ref S[21], ((y0_12 + (F1_16 / 2d)) - 0.6d));
_ = J.M(M_world.colliders_154, N.push, ref S[22], J.O(L3, J.X(J.Get(self, N.f1, ref S[23]), ref S[24]), J.Z(J.Get(self, N.f1, ref S[25]), ref S[26]), 1.8d, (J.Yn(J.Get(self, N.f1, ref S[27]), ref S[28]) - 0.7d)));
Val TP_19 = at_15(13d, 0d, 0d);
_ = J.Set(self, N.T, ref S[31], J.M(J.M(TP_19, N.clone, ref S[29]), N.setY, ref S[30], ((y0_12 + F1_16) + 7d)));
_ = J.M(self, N.floor, ref S[32], J.Get(self, N.T, ref S[33]), J.Y(J.Get(self, N.T, ref S[34]), ref S[35]), 4d, 15253600d);
Val tc_20 = J.M(self, N.lv, ref S[36], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.2d, 2.8d, (J.Yn(J.Get(self, N.T, ref S[37]), ref S[38]) - y0_12), 10d), J.Get(self, N.stoneM, ref S[39])));
_ = J.Set(J.Get(tc_20, N.userData, ref S[41]), N.look, ref S[42], "brick");
_ = J.M(J.M(J.Get(tc_20, N.position, ref S[43]), N.copy, ref S[44], TP_19), N.setY, ref S[45], (((J.Yn(J.Get(self, N.T, ref S[46]), ref S[47]) + y0_12) / 2d) - 0.6d));
_ = J.M(M_world.colliders_154, N.push, ref S[48], J.O(L3, J.X(TP_19, ref S[49]), J.Z(TP_19, ref S[50]), 2.6d, (J.Yn(J.Get(self, N.T, ref S[51]), ref S[52]) - 0.7d)));
_ = J.M(self, N.beam, ref S[53], J.Get(self, N.T, ref S[54]), 15253600d);
_ = J.M(self, N.makeChest, ref S[55], J.M(J.M(J.Get(self, N.T, ref S[56]), N.clone, ref S[57]), N.addScaledVector, ref S[58], dir_13, 1.6d), 6965800d, 15253600d);
Val pC_21 = at_15(2d, (-8.3d), 0d);
Val pv_22 = at_15((2d - 4.6d), (-8.3d), 0d);
_ = J.Set(self, N.drop, ref S[61], J.M(T_10, N.addScale, ref S[59], J.M(T_10, N.pivotOver, ref S[60], pv_22), dir_13, J.O(L4, J.A(3d, 0d))));
_ = J.Set(self, N.D, ref S[64], J.At(J.Get(J.Get(self, N.drop, ref S[62]), N.pans, ref S[63]), 0d));
_ = J.Set(self, N.Cp, ref S[67], J.At(J.Get(J.Get(self, N.drop, ref S[65]), N.pans, ref S[66]), 1d));
{ Val d0_26 = J.Get(J.Get(self, N.D, ref S[68]), N.at, ref S[69]);
Val sp_27 = at_15((2d - 9.2d), ((-8.3d) + 2.6d), 0d);
Val post_28 = J.M(self, N.lv, ref S[70], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.4d, 11.5d, 8d), J.Get(self, N.stoneM, ref S[71])));
_ = J.M(J.M(J.Get(post_28, N.position, ref S[72]), N.copy, ref S[73], sp_27), N.setY, ref S[74], (y0_12 + 5.75d));
Val arm_29 = J.M(self, N.lv, ref S[75], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.4d, 0.4d, 2.8d), J.Get(self, N.stoneM, ref S[76])));
_ = J.M(J.Get(arm_29, N.position, ref S[77]), N.set, ref S[78], ((J.Xn(sp_27, ref S[79]) + J.Xn(d0_26, ref S[80])) / 2d), (y0_12 + 11.3d), ((J.Zn(sp_27, ref S[81]) + J.Zn(d0_26, ref S[82])) / 2d));
_ = J.M(arm_29, N.lookAt, ref S[83], J.X(d0_26, ref S[84]), (y0_12 + 11.3d), J.Z(d0_26, ref S[85]));
_ = J.Set(self, N.spout, ref S[88], (Val)new Three.Vector3(J.X(d0_26, ref S[86]), (y0_12 + 11d), J.Z(d0_26, ref S[87])));
Val head_30 = J.M(self, N.lv, ref S[89], (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.4d, 0.7d, 8d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L5, 13148240d)))));
_ = J.M(J.Get(head_30, N.position, ref S[90]), N.copy, ref S[91], J.Get(self, N.spout, ref S[92]));
_ = J.Set(J.Get(head_30, N.rotation, ref S[94]), N.x, ref S[95], Math.PI);
_ = J.Set(self, N.dropM, ref S[97], J.M(self, N.lv, ref S[96], (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.22d, 8d, 6d), (Val)new Three.MeshLambertMaterial(J.O(L6, 5943528d, 1060938d)))));
_ = J.Set(J.Get(self, N.dropM, ref S[99]), N.visible, ref S[100], false);
}
_ = J.Set(self, N.dripT, ref S[101], DRIP_7);
_ = J.Set(self, N.fall, ref S[102], (-1d));
_ = J.Set(self, N.cat, ref S[117], J.M(T_10, N.addScale, ref S[103], J.M(J.M(J.Get(self, N.f1, ref S[104]), N.clone, ref S[105]), N.setY, ref S[106], J.Add(J.Y(J.Get(self, N.f1, ref S[107]), ref S[108]), J.Get(T_10, N.LIFT, ref S[109]))), J.M(J.M(dir_13, N.clone, ref S[110]), N.negate, ref S[111]), J.O(L7, J.A(1d, 0d), 0d, J.M(J.M(J.Get(self, N.T, ref S[112]), N.clone, ref S[113]), N.addScaledVector, ref S[114], side_14, (-0.8d)), J.Y(J.Get(self, N.f1, ref S[115]), ref S[116]))));
return default(Val);
}
public static Val Scalehouse_8_tick(Val self, Val dt_31) { Val D_32 = J.Get(self, N.drop, ref S[118]);
Val q_33 = J.Get(J.Get(J.Get(self, N.D, ref S[119]), N.g, ref S[120]), N.position, ref S[121]);
if ((J.N(J.Get(self, N.fall, ref S[123])) >= 0d)) { _ = J.Set(self, N.fall, ref S[125], J.Add(J.Get(self, N.fall, ref S[124]), (Val)((J.N(dt_31) * 1.6d))));
double y_34 = (J.Yn(J.Get(self, N.spout, ref S[126]), ref S[127]) - (((J.Yn(J.Get(self, N.spout, ref S[128]), ref S[129]) - J.Yn(q_33, ref S[130])) * J.N(J.Get(self, N.fall, ref S[131]))) * J.N(J.Get(self, N.fall, ref S[132]))));
_ = J.M(J.Get(J.Get(self, N.dropM, ref S[133]), N.position, ref S[134]), N.set, ref S[135], J.X(q_33, ref S[136]), y_34, J.Z(q_33, ref S[137]));
if ((J.N(J.Get(self, N.fall, ref S[139])) >= 1d)) { _ = J.Set(self, N.fall, ref S[140], (-1d));
_ = J.Set(J.Get(self, N.dropM, ref S[142]), N.visible, ref S[143], false);
if ((J.N(J.At(J.Get(D_32, N.water, ref S[145]), 0d)) < 3d)) { _ = (J.N(J.SetK(J.Tmp(out Val t6, J.Get(D_32, N.water, ref S[146])), J.Tmp(out double t7, 0d), J.N(J.GetK(t6, t7)) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(q_33, N.clone, ref S[147]), N.setY, ref S[148], (J.Yn(q_33, ref S[149]) + 0.3d)), J.O(L8, 12d, 9097471d, 3d, 0.4d, 0.3d));
}
}
} else if (((J.N(J.At(J.Get(D_32, N.water, ref S[151]), 0d)) < 3d) && (J.Set(self, N.dripT, ref S[155], (J.Gn(self, N.dripT, ref S[154]) - J.N(dt_31))) <= 0d))) { _ = J.Set(self, N.dripT, ref S[156], DRIP_7);
_ = J.Set(self, N.fall, ref S[157], 0d);
_ = J.Set(J.Get(self, N.dropM, ref S[159]), N.visible, ref S[160], true);
}

return default(Val);
}
public static Val Scalehouse_8_prize(Val self) { return default(Val);
}
}
}
