// Written by unity/tools/translate from src/drop.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_drop {
static readonly Site[] S = new Site[538];
static readonly Lit L0 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L1 = new Lit(N.t, N.at);
static readonly Lit L2 = new Lit(N.x, N.y, N.z);
static readonly Lit L3 = new Lit(N.color, N.life, N.size);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vy, N.vz);
static readonly Lit L5 = new Lit(N.x, N.z, N.top, N.bottom);
static readonly Lit L6 = new Lit(N.at, N.hits, N.throwT, N.col, N.goal, N.foe, N.hit, N.done);
static readonly Lit L7 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size);
public static Val v_11;
public static readonly Cls Drop_13 = new Cls("Drop");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_11 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_fall.Init();
M_land.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_11 = (Val)new Three.Vector3();
Drop_13.Setup(default(Val));
Drop_13.ctor = (Fn)J.F2(Drop_13_ctor).o;
Drop_13.Method(N.start, J.F0(Drop_13_start));
Drop_13.Method(N.stop, J.F0(Drop_13_stop));
Drop_13.Method(N.again, J.F0(Drop_13_again));
Drop_13.Getter(N.still, J.F0(Drop_13_get_still));
Drop_13.Method(N.next, J.F0(Drop_13_next));
Drop_13.Method(N.once, J.F2(Drop_13_once));
Drop_13.Method(N.cast, J.F1(Drop_13_cast));
Drop_13.Method(N.hand, J.F1(Drop_13_hand));
Drop_13.Method(N.dark, J.F0(Drop_13_dark));
Drop_13.Method(N.begin, J.F0(Drop_13_begin));
Drop_13.Method(N.caught, J.F0(Drop_13_caught));
Drop_13.Method(N.swing, J.F1(Drop_13_swing));
Drop_13.Method(N.deck, J.F0(Drop_13_deck));
Drop_13.Method(N.flare, J.F0(Drop_13_flare));
Drop_13.Method(N.update, J.F1(Drop_13_update));
return default(Val);
}
public static Val Drop_13_ctor(Val self, Val G_17, Val D_18) { _ = J.Set(self, N.G, ref S[0], G_17);
_ = J.Set(self, N.D, ref S[1], D_18);
_ = J.Set(self, N.gloom, ref S[2], 0d);
_ = J.Set(self, N.mode, ref S[3], Val.Null);
_ = J.Set(self, N.t, ref S[4], 0d);
return default(Val);
}
public static Val Drop_13_start(Val self) { Val G_19 = J.Get(self, N.G, ref S[5]);
Val B_20 = J.Get(G_19, N.giant, ref S[6]);
Val pl_21 = J.Get(G_19, N.player, ref S[7]);
Val c_22 = J.Get(B_20, N.c, ref S[8]);
_ = J.Set(self, N.mode, ref S[9], "look");
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.said, ref S[11], (Val)J.O0());
_ = J.Set(self, N.gloom, ref S[12], 0d);
_ = J.Set(J.Get(B_20, N.S, ref S[14]), N.n, ref S[15], 0d);
_ = J.Set(J.Get(B_20, N.S, ref S[17]), N.gone, ref S[18], J.A());
_ = J.M(G_19, N.save, ref S[19]);
if (J.T(J.Get(G_19, N.hang, ref S[20]))) { _ = J.Set(G_19, N.hang, ref S[21], Val.Null);
}
_ = J.M(pl_21, N.teleport, ref S[22], (Val)new Three.Vector3(J.X(c_22, ref S[23]), J.Add(J.M(B_20, N.floor, ref S[24], J.X(c_22, ref S[25]), (J.Zn(c_22, ref S[26]) + 4d)), (Val)(0.1d)), (J.Zn(c_22, ref S[27]) + 4d)), Math.PI);
_ = J.Set(pl_21, N.frozen, ref S[28], true);
_ = J.Set(pl_21, N.hp, ref S[30], J.Get(pl_21, N.maxHp, ref S[29]));
_ = J.M(J.Get(G_19, N.ui, ref S[31]), N.showHud, ref S[32], false);
_ = J.M(J.Get(G_19, N.ui, ref S[33]), N.objective, ref S[34], "");
_ = J.M(J.Get(B_20, N.gems, ref S[35]), N.forEach, ref S[36], J.F2((_3, q_24, i_25) => { _ = J.Set(J.Get(q_24, N.o, ref S[39]), N.visible, ref S[40], J.Set(q_24, N.on, ref S[38], (J.N(i_25) > 2d)));
return default(Val);
}));
{ Arr t4 = J.It(J.Get(B_20, N.holes, ref S[41])); for (int it4 = 0; it4 < t4.n; it4++) { Val h_26 = t4.a[it4];
{ _ = J.Set(h_26, N.on, ref S[42], true);
} } }
{ Arr t5 = J.It(J.Get(B_20, N.arms, ref S[43])); for (int it5 = 0; it5 < t5.n; it5++) { Val a_27 = t5.a[it5];
{ _ = J.Set(J.Get(a_27, N.g, ref S[45]), N.visible, ref S[46], true);
_ = J.M(a_27, N.release, ref S[47], true);
} } }
_ = (J.T(out Val t7, J.Get(self, N.blue, ref S[48])) ? t7 : (Val)J.Set(self, N.blue, ref S[49], M_fx.glowSprite_24((Val)(6993151d), 4d, 1d)));
_ = J.Set(J.Get(self, N.blue, ref S[51]), N.visible, ref S[52], false);
_ = J.Set(J.Get(J.Get(self, N.blue, ref S[55]), N.userData, ref S[56]), N.global, ref S[57], true);
_ = J.M(J.Get(G_19, N.scene, ref S[58]), N.add, ref S[59], J.Get(self, N.blue, ref S[60]));
_ = (J.T(out Val t10, J.Get(self, N.spark, ref S[61])) ? t10 : (Val)J.Set(self, N.spark, ref S[62], M_fx.glowSprite_24((Val)(16762992d), 3d, 1d)));
_ = J.Set(J.Get(J.Get(self, N.spark, ref S[65]), N.userData, ref S[66]), N.global, ref S[67], true);
_ = J.Set(J.Get(self, N.spark, ref S[69]), N.visible, ref S[70], false);
_ = J.M(J.Get(G_19, N.scene, ref S[71]), N.add, ref S[72], J.Get(self, N.spark, ref S[73]));
if ((J.Yn(J.Get(J.Get(B_20, N.hd, ref S[78]), N.position, ref S[79]), ref S[80]) < (J.Yn(c_22, ref S[81]) + 20d))) { _ = J.M(J.Get(J.Get(B_20, N.hd, ref S[82]), N.position, ref S[83]), N.set, ref S[84], J.X(c_22, ref S[85]), (J.Yn(c_22, ref S[86]) + 48d), (J.Zn(c_22, ref S[87]) - 62d));
_ = J.Set(J.Get(B_20, N.head, ref S[89]), N.x, ref S[90], 0d);
_ = J.Set(J.Get(B_20, N.head, ref S[92]), N.y, ref S[93], 48d);
_ = J.Set(J.Get(B_20, N.head, ref S[95]), N.z, ref S[96], (-62d));
}
_ = J.M(J.Get(B_20, N.hd, ref S[97]), N.updateMatrixWorld, ref S[98], true);
Val h_23 = J.Get(J.Get(B_20, N.hd, ref S[99]), N.position, ref S[100]);
_ = J.Set(G_19, N.camView, ref S[107], J.O(L0, (Val)new Three.Vector3((J.Xn(c_22, ref S[101]) + 5d), (J.Yn(c_22, ref S[102]) + 5d), (J.Zn(c_22, ref S[103]) + 13d)), J.M(J.M(h_23, N.clone, ref S[104]), N.setY, ref S[105], (J.Yn(h_23, ref S[106]) - 5d)), 52d));
return default(Val);
}
public static Val Drop_13_stop(Val self) { Val G_28 = J.Get(self, N.G, ref S[108]);
if (J.T((J.NN(out Val t16, J.Get(self, N.fall, ref S[109])) ? J.Get(t16, N.on, ref S[110]) : default(Val)))) { _ = J.Set(J.Get(self, N.fall, ref S[112]), N.on, ref S[113], false);
_ = J.M(J.Get(G_28, N.scene, ref S[114]), N.remove, ref S[115], J.Get(J.Get(self, N.fall, ref S[116]), N.grp, ref S[117]));
}
if ((J.Eq(J.Get(G_28, N.hang, ref S[118]), self) || J.Eq(J.Get(G_28, N.hang, ref S[119]), J.Get(self, N.fall, ref S[120])))) { _ = J.Set(G_28, N.hang, ref S[121], Val.Null);
}
_ = J.Set(G_28, N.camView, ref S[122], Val.Null);
_ = J.Set(J.Get(G_28, N.player, ref S[124]), N.frozen, ref S[125], false);
if (J.T(J.Get(self, N.blue, ref S[126]))) { _ = J.Set(J.Get(self, N.blue, ref S[131]), N.visible, ref S[132], J.Set(J.Get(self, N.spark, ref S[129]), N.visible, ref S[130], false));
}
_ = J.M(self, N.hand, ref S[133], Val.Null);
{ Arr t21 = J.Walk(J.Get(G_28, N.wisps, ref S[134])); for (int it21 = 0; it21 < t21.n; it21++) { string k_29 = J.S(t21.a[it21]);
{ if (J.T(J.Get(J.GetK(J.Get(G_28, N.wisps, ref S[135]), k_29), N.friend, ref S[136]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_28, N.wisps, ref S[139]), k_29), N.obj, ref S[140]), N.visible, ref S[141], true);
_ = J.M(J.Get(J.Get(J.GetK(J.Get(G_28, N.wisps, ref S[142]), k_29), N.obj, ref S[143]), N.scale, ref S[144]), N.setScalar, ref S[145], 1d);
}
} } }
if (J.Is1(out Val t23, J.Get(G_28, N.giant, ref S[146])) && J.NN(out Val t24, J.Get(t23, N.body0, ref S[147]))) { _ = J.CS(t24, t23); }
_ = M_audio.setQuiet_28(false);
_ = J.Set(J.Get(self, N.D, ref S[149]), N.dud, ref S[150], false);
return default(Val);
}
public static Val Drop_13_again(Val self) { _ = J.M(self, N.stop, ref S[151]);
_ = J.M(self, N.start, ref S[152]);
return (Val)(true);
}
public static Val Drop_13_get_still(Val self) { return (Val)((J.Eq(J.Get(self, N.mode, ref S[153]), (Val)("look")) || J.Eq(J.Get(self, N.mode, ref S[154]), (Val)("deck"))));
}
public static Val Drop_13_next(Val self) { return J.O(L1, (J.Eq(J.Get(self, N.mode, ref S[155]), (Val)("fall")) ? "Catch Ember" : "Hold on"), Val.Null);
}
public static Val Drop_13_once(Val self, Val k_30, Val f_31) { if (J.T(J.GetK(J.Get(self, N.said, ref S[156]), k_30))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[158]), k_30, 1d);
_ = J.C(f_31);
return default(Val);
}
public static Val Drop_13_cast(Val self, Val kind_32) { if (J.Eq(J.Get(self, N.mode, ref S[159]), (Val)("deck"))) { return (Val)(true);
}
Val p_33 = J.Get(J.Get(J.Get(self, N.G, ref S[160]), N.player, ref S[161]), N.pos, ref S[162]);
_ = M_audio.sfx_20((Val)("pop"), 0.35d);
{ double i_34 = 0d;
for (; (i_34 < 5d); i_34++) { { _ = M_fx.spawn_19(J.M(v_11, N.set, ref S[163], (J.Xn(p_33, ref S[164]) + (Lib.Random() - 0.5d)), (J.Yn(p_33, ref S[165]) + 1.2d), (J.Zn(p_33, ref S[166]) + (Lib.Random() - 0.5d))), J.O(L2, 0d, 0.8d, 0d), J.O(L3, 4868184d, 0.7d, 0.4d));
} } }
return (Val)(true);
}
public static Val Drop_13_hand(Val self, Val p_35) { Val G_36 = J.Get(self, N.G, ref S[167]);
if (!J.T(J.Get(self, N.pf, ref S[168]))) { _ = J.Set(self, N.pf, ref S[169], J.O(L4, 0d, 0d, 6d, (-10000d), (-10000d), true, 0d, 0d, 0d));
_ = J.M(J.Get(G_36, N.platforms, ref S[170]), N.push, ref S[171], J.Get(self, N.pf, ref S[172]));
}
if (!J.T(p_35)) { _ = J.Set(J.Get(self, N.pf, ref S[177]), N.top, ref S[178], J.Set(J.Get(self, N.pf, ref S[175]), N.bottom, ref S[176], (-10000d)));
return default(Val);
}
_ = Lib.Object_assign(J.Get(self, N.pf, ref S[179]), J.O(L5, J.X(p_35, ref S[180]), (J.Zn(p_35, ref S[181]) + 2d), (J.Yn(p_35, ref S[182]) + 2d), (J.Yn(p_35, ref S[183]) + 0.5d)));
return default(Val);
}
public static Val Drop_13_dark(Val self) { Val G_37 = J.Get(self, N.G, ref S[184]);
Val B_38 = J.Get(G_37, N.giant, ref S[185]);
Val c_39 = J.Get(B_38, N.c, ref S[186]);
Val a_40 = J.At(J.Get(B_38, N.arms, ref S[187]), 0d);
_ = J.Set(self, N.mode, ref S[188], "dark");
_ = J.Set(self, N.t, ref S[189], 0d);
_ = J.Set(self, N.gloom, ref S[190], 1d);
_ = J.Set(G_37, N.dark, ref S[191], 1d);
_ = M_audio.setQuiet_28(true);
_ = J.M(J.Get(G_37, N.ui, ref S[192]), N.flash, ref S[193], 1d, "#000000");
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(1d, 0d, 900d);
{ Arr t30 = J.It(J.Get(B_38, N.gems, ref S[194])); for (int it30 = 0; it30 < t30.n; it30++) { Val q_41 = t30.a[it30];
{ _ = J.Set(J.Get(q_41, N.o, ref S[196]), N.visible, ref S[197], false);
} } }
{ Arr t32 = J.It(J.Get(B_38, N.holes, ref S[198])); for (int it32 = 0; it32 < t32.n; it32++) { Val h_42 = t32.a[it32];
{ _ = J.Set(h_42, N.on, ref S[199], false);
_ = J.Set(h_42, N.heat, ref S[200], 0d);
_ = J.Set(J.Get(h_42, N.seat, ref S[202]), N.visible, ref S[203], false);
_ = J.M(J.Get(J.Get(h_42, N.mat, ref S[204]), N.color, ref S[205]), N.setRGB, ref S[206], 0.02d, 0.01d, 0.02d);
_ = J.M(J.Get(J.Get(J.Get(h_42, N.pit, ref S[207]), N.material, ref S[208]), N.color, ref S[209]), N.setRGB, ref S[210], 0d, 0d, 0d);
} } }
_ = J.Set(self, N.lark, ref S[211], 0d);
{ Arr t34 = J.Walk(J.Get(G_37, N.wisps, ref S[212])); for (int it34 = 0; it34 < t34.n; it34++) { string k_43 = J.S(t34.a[it34]);
{ _ = J.Set(J.Get(J.GetK(J.Get(G_37, N.wisps, ref S[215]), k_43), N.obj, ref S[216]), N.visible, ref S[217], false);
} } }
_ = J.Set(J.Get(self, N.spark, ref S[219]), N.visible, ref S[220], false);
_ = J.M(J.Get(a_40, N.pos, ref S[221]), N.set, ref S[222], J.X(c_39, ref S[223]), (J.Yn(c_39, ref S[224]) + 27d), (J.Zn(c_39, ref S[225]) - 14d));
_ = J.Set(a_40, N.yaw, ref S[226], 0d);
_ = J.Set(a_40, N.k, ref S[227], 0d);
_ = J.Set(a_40, N.roll, ref S[228], 0d);
_ = J.Set(a_40, N.curl, ref S[229], 0.12d);
_ = J.M(a_40, N.pose, ref S[230], 0d);
_ = J.M(self, N.hand, ref S[231], J.Get(a_40, N.pos, ref S[232]));
_ = J.M(J.Get(G_37, N.player, ref S[233]), N.teleport, ref S[234], (Val)new Three.Vector3(J.X(c_39, ref S[235]), (J.Yn(c_39, ref S[236]) + 29.1d), (J.Zn(c_39, ref S[237]) - 11d)), Math.PI);
_ = J.Set(J.Get(G_37, N.player, ref S[239]), N.frozen, ref S[240], false);
_ = J.Set(G_37, N.camView, ref S[241], Val.Null);
_ = J.M(G_37, N.turnCamera, ref S[242], 0d, 0.05d);
_ = J.M(G_37, N.snapCamera, ref S[243]);
_ = J.M(J.Get(G_37, N.ui, ref S[244]), N.showHud, ref S[245], true);
return default(Val);
}
public static Val Drop_13_begin(Val self) { Val G_44 = J.Get(self, N.G, ref S[246]);
Val D_45 = J.Get(self, N.D, ref S[247]);
_ = J.Set(self, N.mode, ref S[248], "fall");
_ = J.Set(self, N.t, ref S[249], 0d);
_ = J.M(self, N.hand, ref S[250], Val.Null);
_ = J.Set(G_44, N.camView, ref S[251], Val.Null);
_ = J.Set(J.Get(self, N.blue, ref S[253]), N.visible, ref S[254], true);
_ = J.Set(self, N.fall, ref S[268], J.New((Val)M_fall.Fall_10, G_44, J.O(L6, (Val)new Three.Vector3((J.Xn(M_world.SHELL_65, ref S[255]) + 500d), (J.Yn(M_world.SHELL_65, ref S[256]) + 160d), (J.Zn(M_world.SHELL_65, ref S[257]) + 500d)), 1d, 0.62d, 9061408d, "Catch Ember! &nbsp; Hold <span class=\"btn a\">A</span> to dive", J.F2((_13, p_46, t_47) => { _ = J.M(J.Get(J.Get(self, N.blue, ref S[258]), N.position, ref S[259]), N.copy, ref S[260], p_46);
_ = J.M(J.Get(J.Get(self, N.blue, ref S[261]), N.scale, ref S[262]), N.setScalar, ref S[263], (2.4d + (Lib.Sin((J.N(t_47) * 7d)) * 0.5d)));
return default(Val);
}), J.F0((_14) => { _ = J.Set(J.Get(self, N.blue, ref S[265]), N.visible, ref S[266], false);
return default(Val);
}), J.F0((_15) => J.M(self, N.caught, ref S[267])))));
_ = J.M(J.Get(self, N.fall, ref S[269]), N.start, ref S[270]);
_ = J.Set(J.Get(self, N.fall, ref S[272]), N.gap, ref S[273], 48d);
_ = J.M(J.Get(self, N.G, ref S[274]), N.shake, ref S[275], 0.4d);
return default(Val);
}
public static Val Drop_13_caught(Val self) { Val G_48 = J.Get(self, N.G, ref S[276]);
_ = J.Set(self, N.mode, ref S[277], "nothing");
_ = J.Set(self, N.t, ref S[278], 0d);
_ = J.Set(self, N.p, ref S[282], J.M(J.Get(J.Get(G_48, N.player, ref S[279]), N.pos, ref S[280]), N.clone, ref S[281]));
_ = J.M(J.Get(self, N.p, ref S[283]), N.set, ref S[284], J.X(M_world.SHELL_65, ref S[285]), (J.Yn(M_world.SHELL_65, ref S[286]) + 120d), (J.Zn(M_world.SHELL_65, ref S[287]) + 360d));
_ = J.Set(G_48, N.hang, ref S[288], self);
_ = J.Set(G_48, N.camView, ref S[289], Val.Null);
_ = J.M(J.Get(G_48, N.ui, ref S[290]), N.objective, ref S[291], "");
_ = J.M(J.Get(G_48, N.ui, ref S[292]), N.showHud, ref S[293], false);
_ = J.M(J.Get(G_48, N.ui, ref S[294]), N.call, ref S[295], "Ember", "You came and got me.", 3d);
return default(Val);
}
public static Val Drop_13_swing(Val self, Val dt_49) { Val G_50 = J.Get(self, N.G, ref S[296]);
Val pl_51 = J.Get(G_50, N.player, ref S[297]);
Val t_52 = J.Get(self, N.t, ref S[298]);
Val F_53 = J.Get(J.Get(self, N.D, ref S[299]), N.fleet, ref S[300]);
if (J.Eq(J.Get(self, N.mode, ref S[301]), (Val)("nothing"))) { double near_54 = ((J.N(t_52) > 11d) ? sm_12(((J.N(t_52) - 11d) / 3.2d)) : 0d);
if ((near_54 > 0d)) { _ = J.M(J.M(v_11, N.copy, ref S[302], J.Get(F_53, N.at, ref S[303])), N.add, ref S[304], (Val)new Three.Vector3(0.6d, (1.2d + ((1d - near_54) * 40d)), 0.6d));
_ = J.M(J.Get(self, N.p, ref S[305]), N.lerp, ref S[306], v_11, ((near_54 < 1d) ? Lib.Min(1d, ((J.N(dt_49) * 3d) + (near_54 * 0.15d))) : 1d));
}
_ = J.M(J.Get(pl_51, N.pos, ref S[307]), N.copy, ref S[308], J.Get(self, N.p, ref S[309]));
_ = J.Set(pl_51, N.yaw, ref S[310], (Math.PI + ((J.N(t_52) * 0.2d) * (1d - near_54))));
_ = J.M(J.Get(pl_51, N.vel, ref S[311]), N.set, ref S[312], 0d, 0d, 0d);
_ = J.M(J.Get(pl_51, N.lastSafe, ref S[313]), N.copy, ref S[314], J.Get(pl_51, N.pos, ref S[315]));
_ = J.M(pl_51, N.hangPose, ref S[316], dt_49, G_50, (1.35d * (1d - near_54)), ((Lib.Sin((J.N(t_52) * 0.8d)) * 0.2d) * (1d - near_54)));
double a_55 = (0.6d + (J.N(t_52) * 0.09d));
double r_56 = (6.5d + (near_54 * 5d));
_ = J.Set(G_50, N.camView, ref S[329], J.O(L0, (Val)new Three.Vector3((J.Xn(J.Get(self, N.p, ref S[317]), ref S[318]) + (Lib.Sin(a_55) * r_56)), ((J.Yn(J.Get(self, N.p, ref S[319]), ref S[320]) + 3.4d) + (near_54 * 3d)), (J.Zn(J.Get(self, N.p, ref S[321]), ref S[322]) + (Lib.Cos(a_55) * r_56))), (Val)new Three.Vector3(J.X(J.Get(self, N.p, ref S[323]), ref S[324]), (J.Yn(J.Get(self, N.p, ref S[325]), ref S[326]) - 0.6d), J.Z(J.Get(self, N.p, ref S[327]), ref S[328])), 56d));
if ((Lib.Random() < (J.N(dt_49) * 30d))) { _ = M_fx.spawn_19(J.M(v_11, N.set, ref S[330], (J.Xn(J.Get(self, N.p, ref S[331]), ref S[332]) + ((Lib.Random() - 0.5d) * 16d)), (J.Yn(J.Get(self, N.p, ref S[333]), ref S[334]) - 8d), (J.Zn(J.Get(self, N.p, ref S[335]), ref S[336]) + ((Lib.Random() - 0.5d) * 16d))), J.O(L2, 0d, (26d * (1d - near_54)), 0d), J.O(L7, 4872832d, 0.8d, 0.25d, 0d));
}
if (((near_54 == 1d) && (J.N(J.M(J.Get(self, N.p, ref S[341]), N.distanceTo, ref S[342], J.M(v_11, N.copy, ref S[343], J.Get(F_53, N.at, ref S[344])))) < 6d))) { _ = J.M(self, N.deck, ref S[345]);
}
}
return default(Val);
}
public static Val Drop_13_deck(Val self) { Val G_57 = J.Get(self, N.G, ref S[346]);
Val D_58 = J.Get(self, N.D, ref S[347]);
Val F_59 = J.Get(D_58, N.fleet, ref S[348]);
Val pl_60 = J.Get(G_57, N.player, ref S[349]);
Val d_61 = J.Get(F_59, N.at, ref S[350]);
_ = J.Set(self, N.mode, ref S[351], "deck");
_ = J.Set(self, N.t, ref S[352], 0d);
_ = J.Set(G_57, N.hang, ref S[353], Val.Null);
_ = J.M(pl_60, N.teleport, ref S[354], (Val)new Three.Vector3((J.Xn(d_61, ref S[355]) + 0.4d), J.Add(J.Get(J.Get(F_59, N.pf, ref S[356]), N.top, ref S[357]), (Val)(0.05d)), (J.Zn(d_61, ref S[358]) + 0.6d)), (Math.PI + 0.3d));
_ = J.Set(pl_60, N.frozen, ref S[359], true);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_57, N.shake, ref S[360], 0.4d);
_ = M_input.rumble_8(0.6d, 0.4d, 200d);
_ = J.M(D_58, N.person, ref S[361], J.Get(D_58, N.june, ref S[362]), (Val)new Three.Vector3((J.Xn(d_61, ref S[363]) - 0.8d), J.Get(J.Get(F_59, N.pf, ref S[364]), N.top, ref S[365]), (J.Zn(d_61, ref S[366]) - 2.1d)), J.Get(pl_60, N.pos, ref S[367]), "shell");
_ = J.Set(G_57, N.camView, ref S[374], J.O(L0, (Val)new Three.Vector3((J.Xn(d_61, ref S[368]) + 6.2d), (J.Yn(d_61, ref S[369]) + 3.6d), (J.Zn(d_61, ref S[370]) + 4.6d)), (Val)new Three.Vector3((J.Xn(d_61, ref S[371]) - 0.4d), (J.Yn(d_61, ref S[372]) + 1.6d), (J.Zn(d_61, ref S[373]) - 0.8d)), 48d));
return default(Val);
}
public static Val Drop_13_flare(Val self) { Val G_62 = J.Get(self, N.G, ref S[375]);
Val D_63 = J.Get(self, N.D, ref S[376]);
Val w_64 = J.Get(J.Get(G_62, N.wisps, ref S[377]), N.ember, ref S[378]);
_ = J.M(J.Get(D_63, N.june, ref S[379]), N.play, ref S[380], "Cheer", true);
_ = M_audio.setQuiet_28(false);
_ = J.Set(self, N.gloom, ref S[381], 0.25d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(J.Get(G_62, N.ui, ref S[382]), N.flash, ref S[383], 0.8d, "#ffd890");
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(G_62, N.shake, ref S[384], 0.4d);
_ = M_fx.burst_22(J.Get(J.Get(w_64, N.obj, ref S[385]), N.position, ref S[386]), J.O(L8, 220d, 16754744d, 17d, 1.6d, 0.9d));
_ = J.Set(w_64, N.pulse, ref S[387], 2d);
{ Arr t41 = J.Walk(J.Get(G_62, N.wisps, ref S[388])); for (int it41 = 0; it41 < t41.n; it41++) { string k_65 = J.S(t41.a[it41]);
{ if (J.T(J.Get(J.GetK(J.Get(G_62, N.wisps, ref S[389]), k_65), N.friend, ref S[390]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_62, N.wisps, ref S[393]), k_65), N.obj, ref S[394]), N.visible, ref S[395], true);
}
} } }
_ = J.M(J.Get(J.Get(w_64, N.obj, ref S[396]), N.scale, ref S[397]), N.setScalar, ref S[398], 1d);
return default(Val);
}
public static Val Drop_13_update(Val self, Val dt_66) { Val G_67 = default(Val);
Val F_71 = default(Val);
_ = J.Set(self, N.t, ref S[400], J.Add(J.Get(self, N.t, ref S[399]), dt_66));
G_67 = J.Get(self, N.G, ref S[401]);
Val B_68 = J.Get(G_67, N.giant, ref S[402]);
Val pl_69 = J.Get(G_67, N.player, ref S[403]);
Val t_70 = J.Get(self, N.t, ref S[404]);
F_71 = J.Get(J.Get(self, N.D, ref S[405]), N.fleet, ref S[406]);
Val once_72(string k_73, Val f_74) => J.M(self, N.once, ref S[407], k_73, f_74);
if (J.Eq(J.Get(self, N.mode, ref S[408]), (Val)("look"))) { _ = J.Set(J.Tmp(out Val t43, J.Get(J.Get(B_68, N.hd, ref S[409]), N.rotation, ref S[410])), N.x, ref S[415], (J.Xn(t43, ref S[411]) + ((0.62d - J.Xn(J.Get(J.Get(B_68, N.hd, ref S[412]), N.rotation, ref S[413]), ref S[414])) * J.N(dt_66))));
_ = J.Set(J.Tmp(out Val t44, J.Get(J.Get(B_68, N.hd, ref S[416]), N.position, ref S[417])), N.y, ref S[419], (J.Yn(t44, ref S[418]) - (J.N(dt_66) * 2d)));
if ((J.N(t_70) > 1.6d)) { _ = J.Set(J.Get(self, N.spark, ref S[421]), N.visible, ref S[422], true);
double k_75 = sm_12(((J.N(t_70) - 1.6d) / 1.8d));
_ = J.M(J.M(J.Get(J.Get(self, N.spark, ref S[423]), N.position, ref S[424]), N.set, ref S[425], J.X(J.Get(B_68, N.c, ref S[426]), ref S[427]), (J.Yn(J.Get(B_68, N.c, ref S[428]), ref S[429]) + 2.5d), (J.Zn(J.Get(B_68, N.c, ref S[430]), ref S[431]) + 4d)), N.lerp, ref S[432], J.M(J.M(v_11, N.copy, ref S[433], J.Get(J.Get(B_68, N.hd, ref S[434]), N.position, ref S[435])), N.setY, ref S[436], (J.Yn(J.Get(J.Get(B_68, N.hd, ref S[437]), N.position, ref S[438]), ref S[439]) - 6d)), k_75);
_ = once_72("take", J.F0((_22) => { _ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_67, N.ui, ref S[440]), N.call, ref S[441], "Ember", "She's got our piece! She just TOOK it!", 2.4d);
return default(Val);
}));
}
if ((J.N(t_70) > 3.8d)) { _ = J.M(self, N.dark, ref S[442]);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[443]), (Val)("dark"))) { _ = J.Set(self, N.gloom, ref S[444], 1d);
{ Arr t46 = J.Walk(J.Get(G_67, N.wisps, ref S[445])); for (int it46 = 0; it46 < t46.n; it46++) { string k_77 = J.S(t46.a[it46]);
{ _ = J.Set(J.Get(J.GetK(J.Get(G_67, N.wisps, ref S[448]), k_77), N.obj, ref S[449]), N.visible, ref S[450], false);
} } }
Val a_76 = J.At(J.Get(B_68, N.arms, ref S[451]), 0d);
if ((J.N(t_70) > 3.2d)) { double k_78 = sm_12(((J.N(t_70) - 3.2d) / 1.5d));
_ = J.Set(a_76, N.roll, ref S[452], (k_78 * 1.5d));
_ = J.Set(a_76, N.shake, ref S[453], 0.6d);
_ = J.M(a_76, N.pose, ref S[454], dt_66);
_ = once_72("tip", J.F0((_23) => { _ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_input.rumble_8(0.7d, 0.4d, 900d);
_ = J.M(G_67, N.shake, ref S[455], 0.5d);
return default(Val);
}));
if (((k_78 > 0.35d) && (J.N(J.Get(J.Get(self, N.pf, ref S[458]), N.top, ref S[459])) > 0d))) { _ = J.M(self, N.hand, ref S[460], Val.Null);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[461], pl_69, 9d, 2d, 2d);
}
}
if ((J.N(t_70) > 5.4d)) { _ = J.M(self, N.begin, ref S[462]);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[463]), (Val)("fall"))) { _ = J.Set(self, N.gloom, ref S[464], 0.9d);
{ Arr t48 = J.Walk(J.Get(G_67, N.wisps, ref S[465])); for (int it48 = 0; it48 < t48.n; it48++) { string k_79 = J.S(t48.a[it48]);
{ _ = J.Set(J.Get(J.GetK(J.Get(G_67, N.wisps, ref S[468]), k_79), N.obj, ref S[469]), N.visible, ref S[470], false);
} } }
} else if (J.Eq(J.Get(self, N.mode, ref S[471]), (Val)("nothing"))) { { Arr t50 = J.Walk(J.Get(G_67, N.wisps, ref S[472])); for (int it50 = 0; it50 < t50.n; it50++) { string k_81 = J.S(t50.a[it50]);
{ _ = J.Set(J.Get(J.GetK(J.Get(G_67, N.wisps, ref S[475]), k_81), N.obj, ref S[476]), N.visible, ref S[477], (k_81 == "ember"));
} } }
Val w_80 = J.Get(J.Get(G_67, N.wisps, ref S[478]), N.ember, ref S[479]);
_ = J.M(J.M(J.Get(J.Get(w_80, N.obj, ref S[480]), N.position, ref S[481]), N.copy, ref S[482], J.Get(pl_69, N.pos, ref S[483])), N.add, ref S[484], J.M(v_11, N.set, ref S[485], (Lib.Sin(J.Gn(pl_69, N.yaw, ref S[486])) * 0.7d), 0.3d, (Lib.Cos(J.Gn(pl_69, N.yaw, ref S[487])) * 0.7d)));
_ = J.M(J.Get(J.Get(w_80, N.obj, ref S[488]), N.scale, ref S[489]), N.setScalar, ref S[490], 0.45d);
_ = J.Set(self, N.gloom, ref S[491], 1d);
if ((J.N(t_70) > 4.4d)) { _ = once_72("horn", J.F0((_24) => { _ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = M_input.rumble_8(0.3d, 0d, 500d);
return default(Val);
}));
}
if ((J.N(t_70) > 6.6d)) { _ = once_72("who", J.F0((_25) => J.M(J.Get(G_67, N.ui, ref S[492]), N.call, ref S[493], "Juniper", "Is anybody there?", 3d)));
}
if ((J.N(t_70) > 8.6d)) { _ = J.Set(self, N.gloom, ref S[494], 0.6d);
_ = once_72("up", J.F0((_26) => { _ = J.M(F_71, N.show, ref S[495], 1d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_audio.sfx_20((Val)("horn"), default(Val));
return default(Val);
}));
}
} else if (J.Eq(J.Get(self, N.mode, ref S[496]), (Val)("deck"))) { Val w_82 = J.Get(J.Get(G_67, N.wisps, ref S[497]), N.ember, ref S[498]);
_ = D2_14(self, w_82, F_71, t_70);
if ((J.N(t_70) > 1.3d)) { _ = once_72("fire", J.F0((_27) => J.M(self, N.flare, ref S[499])));
}
if ((J.N(t_70) > 2.2d)) { _ = once_72("a", J.F0((_28) => J.M(J.Get(G_67, N.ui, ref S[500]), N.call, ref S[501], "Juniper", "I asked. I just asked them! And they all said YES!", 3.6d)));
}
if ((J.N(t_70) > 6d)) { _ = once_72("b", J.F0((_29) => { _ = J.M(J.Get(G_67, N.ui, ref S[502]), N.call, ref S[503], "Juniper", "Hold on. I'm going to be sick again.", 2.6d);
_ = J.Set(J.Get(J.Get(self, N.D, ref S[506]), N.june, ref S[507]), N.watch, ref S[508], false);
_ = J.Set(J.Get(J.Get(self, N.D, ref S[511]), N.june, ref S[512]), N.yaw, ref S[513], (Math.PI * 0.6d));
return default(Val);
}));
}
if ((J.N(t_70) > 8.8d)) { _ = once_72("c", J.F0((_30) => { _ = J.M(J.Get(G_67, N.ui, ref S[514]), N.call, ref S[515], "Ember", "Everybody's here! EVERYBODY! Let's go back up there!", 3d);
_ = J.M(J.Get(G_67, N.ui, ref S[516]), N.fadeTo, ref S[517], 1d, 1d);
return default(Val);
}));
}
if ((J.N(t_70) > 10.2d)) { _ = J.M(J.Get(G_67, N.ui, ref S[518]), N.fadeTo, ref S[519], 0d, 0.9d);
_ = J.M(J.Get(self, N.D, ref S[520]), N.begin, ref S[521], 5d);
}
_ = J.M(J.Get(J.Get(self, N.D, ref S[522]), N.june, ref S[523]), N.update, ref S[524], dt_66, G_67);
}




_ = J.M(F_71, N.update, ref S[525], dt_66);
return default(Val);
}
public static double sm_12(double k_15) { double x_16 = Lib.Max(0d, Lib.Min(1d, k_15));
return ((x_16 * x_16) * (3d - (2d * x_16)));
}
public static Val D2_14(Val o_83, Val w_84, Val F_85, Val t_86) { if ((J.N(t_86) < 1.3d)) { _ = J.M(J.Get(J.Get(w_84, N.obj, ref S[526]), N.position, ref S[527]), N.lerp, ref S[528], J.M(J.M(v_11, N.copy, ref S[529], J.Get(F_85, N.at, ref S[530])), N.add, ref S[531], (Val)new Three.Vector3((-0.6d), 2.6d, (-2.6d))), Lib.Min(1d, J.N(t_86)));
_ = J.M(J.Get(J.Get(w_84, N.obj, ref S[532]), N.scale, ref S[533]), N.setScalar, ref S[534], 0.45d);
_ = J.Set(J.Get(w_84, N.obj, ref S[536]), N.visible, ref S[537], true);
}
return default(Val);
}
}
}
