// Written by unity/tools/translate from src/stalker.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_stalker {
static readonly Site[] S = new Site[190];
static readonly Lit L0 = new Lit(N.map, N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L1 = new Lit(N.x, N.y, N.z);
static readonly Lit L2 = new Lit(N.color, N.life, N.size);
public static Val v_9;
public static readonly Cls Stalker_10 = new Cls("Stalker");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_9 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_kin.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_9 = (Val)new Three.Vector3();
Stalker_10.Setup(default(Val));
Stalker_10.ctor = (Fn)J.F3(Stalker_10_ctor).o;
Stalker_10.Method(N.start, J.F4(Stalker_10_start));
Stalker_10.Method(N.stop, J.F0(Stalker_10_stop));
Stalker_10.Method(N.floor, J.F2(Stalker_10_floor));
Stalker_10.Method(N.update, J.F1(Stalker_10_update));
return default(Val);
}
public static Val Stalker_10_ctor(Val self, Val G_11, Val pos_12, Val lv_13) { _ = J.Set(self, N.G, ref S[0], G_11);
_ = J.Set(self, N.on, ref S[1], false);
_ = J.Set(self, N.t, ref S[2], 0d);
Val a_14 = J.Set(self, N.a, ref S[5], J.New((Val)M_kin.Actor_24, "lark", J.M(pos_12, N.clone, ref S[3]), J.Get(G_11, N.scene, ref S[4]), lv_13));
_ = J.Set(J.Get(a_14, N.model, ref S[7]), N.visible, ref S[8], false);
_ = J.Set(J.Get(J.Get(a_14, N.flame, ref S[11]), N.g, ref S[12]), N.visible, ref S[13], false);
_ = J.Set(self, N.dark, ref S[15], (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L0, J.Get(M_fx.GLOW_15, N.tex, ref S[14]), 328460d, true, 0.75d, false))));
_ = J.M(J.Get(J.Get(self, N.dark, ref S[16]), N.scale, ref S[17]), N.setScalar, ref S[18], 15d);
_ = J.Set(J.Get(self, N.dark, ref S[20]), N.visible, ref S[21], false);
_ = J.Set(J.Get(self, N.dark, ref S[23]), N.renderOrder, ref S[24], 4d);
_ = J.M(J.Get(G_11, N.scene, ref S[25]), N.add, ref S[26], J.Get(self, N.dark, ref S[27]));
_ = J.Set(self, N.lamp, ref S[28], M_fx.glowSprite_24((Val)(13624063d), 4.5d, 0.9d));
_ = J.Set(J.Get(self, N.lamp, ref S[30]), N.visible, ref S[31], false);
_ = J.M(J.Get(G_11, N.scene, ref S[32]), N.add, ref S[33], J.Get(self, N.lamp, ref S[34]));
return default(Val);
}
public static Val Stalker_10_start(Val self, Val pos_15, Val lv_16, Val speed_17, Val caught_18) { Val a_19 = J.Get(self, N.a, ref S[35]);
_ = J.Set(self, N.on, ref S[36], true);
_ = J.Set(self, N.t, ref S[37], 0d);
_ = J.Set(self, N.speed, ref S[38], speed_17);
_ = J.Set(self, N.caught, ref S[39], caught_18);
_ = J.Set(self, N.lv, ref S[40], lv_16);
_ = J.M(J.Get(a_19, N.pos, ref S[41]), N.copy, ref S[42], pos_15);
_ = J.Set(J.Get(a_19, N.pos, ref S[46]), N.y, ref S[47], J.M(self, N.floor, ref S[44], pos_15, J.Y(pos_15, ref S[45])));
_ = J.Set(a_19, N.lv, ref S[48], lv_16);
_ = J.Set(a_19, N.watch, ref S[49], false);
_ = J.Set(a_19, N.ran, ref S[50], true);
_ = J.M(a_19, N.play, ref S[51], "Walking_A", false, 0.9d);
_ = J.Set(J.Get(a_19, N.model, ref S[58]), N.visible, ref S[59], J.Set(J.Get(J.Get(a_19, N.flame, ref S[55]), N.g, ref S[56]), N.visible, ref S[57], true));
{ Arr t9 = J.It(J.A(J.Get(a_19, N.model, ref S[60]), J.Get(self, N.dark, ref S[61]), J.Get(self, N.lamp, ref S[62]))); for (int it9 = 0; it9 < t9.n; it9++) { Val o_20 = t9.a[it9];
{ _ = J.Set(J.Get(o_20, N.userData, ref S[64]), N.level, ref S[65], lv_16);
} } }
_ = J.M(J.Get(J.Get(a_19, N.model, ref S[66]), N.position, ref S[67]), N.copy, ref S[68], J.Get(a_19, N.pos, ref S[69]));
_ = J.Set(J.Get(self, N.dark, ref S[74]), N.visible, ref S[75], J.Set(J.Get(self, N.lamp, ref S[72]), N.visible, ref S[73], true));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.Set(self, N.beat, ref S[76], 0d);
return default(Val);
}
public static Val Stalker_10_stop(Val self) { _ = J.Set(self, N.on, ref S[77], false);
_ = J.Set(J.Get(J.Get(self, N.G, ref S[80]), N.loss, ref S[81]), N.gloom, ref S[82], 0d);
_ = J.Set(J.Get(J.Get(self, N.a, ref S[92]), N.model, ref S[93]), N.visible, ref S[94], J.Set(J.Get(J.Get(J.Get(self, N.a, ref S[88]), N.flame, ref S[89]), N.g, ref S[90]), N.visible, ref S[91], false));
_ = J.Set(J.Get(self, N.dark, ref S[99]), N.visible, ref S[100], J.Set(J.Get(self, N.lamp, ref S[97]), N.visible, ref S[98], false));
return default(Val);
}
public static Val Stalker_10_floor(Val self, Val q_21, Val y_22) { double g_23 = M_world.groundAt_145(J.Xn(q_21, ref S[101]), J.Zn(q_21, ref S[102]), J.N(J.Add(y_22, (Val)(6d))));
return ((g_23 > (-100000000d)) ? (Val)(g_23) : y_22);
}
public static Val Stalker_10_update(Val self, Val dt_24) { Val G_25 = J.Get(self, N.G, ref S[103]);
if (!J.T(J.Get(self, N.on, ref S[104]))) { return default(Val);
}
if (!J.Eq(J.Get(G_25, N.level, ref S[105]), J.Get(self, N.lv, ref S[106]))) { _ = J.M(self, N.stop, ref S[107]);
return default(Val);
}
_ = J.Set(self, N.t, ref S[109], J.Add(J.Get(self, N.t, ref S[108]), dt_24));
Val a_26 = J.Get(self, N.a, ref S[110]);
Val p_27 = J.Get(J.Get(G_25, N.player, ref S[111]), N.pos, ref S[112]);
double dx_28 = (J.Xn(p_27, ref S[113]) - J.Xn(J.Get(a_26, N.pos, ref S[114]), ref S[115]));
double dz_29 = (J.Zn(p_27, ref S[116]) - J.Zn(J.Get(a_26, N.pos, ref S[117]), ref S[118]));
double d_30 = (J.T(out double t18, Lib.Hypot(dx_28, dz_29)) ? t18 : 1d);
Val busy_31 = (J.T(out Val t19, (J.T(out Val t20, J.M(J.Get(G_25, N.ui, ref S[119]), N.dialogueActive, ref S[120])) ? t20 : J.Get(G_25, N.cut, ref S[121]))) ? t19 : J.Get(G_25, N.camView, ref S[122]));
_ = J.Set(self, N.d, ref S[123], d_30);
_ = J.Set(J.Tmp(out Val t21, J.Get(G_25, N.loss, ref S[124])), N.gloom, ref S[128], (J.Gn(t21, N.gloom, ref S[125]) + ((Lib.Min(0.72d, (0.3d + (12d / (d_30 + 8d)))) - J.Gn(J.Get(G_25, N.loss, ref S[126]), N.gloom, ref S[127])) * Lib.Min(1d, (J.N(dt_24) * 1.5d)))));
_ = J.Set(a_26, N.yaw, ref S[129], Lib.Atan2(dx_28, dz_29));
if ((!J.T(busy_31) && (J.N(J.Get(self, N.t, ref S[131])) > 1.6d))) { double s_33 = (J.Gn(self, N.speed, ref S[132]) * J.N(dt_24));
_ = J.Set(J.Tmp(out Val t22, J.Get(a_26, N.pos, ref S[133])), N.x, ref S[135], (J.Xn(t22, ref S[134]) + ((dx_28 / d_30) * s_33)));
_ = J.Set(J.Tmp(out Val t23, J.Get(a_26, N.pos, ref S[136])), N.z, ref S[138], (J.Zn(t23, ref S[137]) + ((dz_29 / d_30) * s_33)));
}
Val y_32 = J.M(self, N.floor, ref S[139], J.Get(a_26, N.pos, ref S[140]), J.Y(J.Get(a_26, N.pos, ref S[141]), ref S[142]));
_ = J.Set(J.Tmp(out Val t24, J.Get(a_26, N.pos, ref S[143])), N.y, ref S[147], (J.Yn(t24, ref S[144]) + ((J.N(y_32) - J.Yn(J.Get(a_26, N.pos, ref S[145]), ref S[146])) * Lib.Min(1d, (J.N(dt_24) * 7d)))));
_ = J.M(a_26, N.update, ref S[148], dt_24, G_25);
_ = J.Set(J.Tmp(out Val t25, J.M(J.Get(J.Get(self, N.dark, ref S[149]), N.position, ref S[150]), N.copy, ref S[151], J.Get(a_26, N.pos, ref S[152]))), N.y, ref S[154], (J.Yn(t25, ref S[153]) + 1.6d));
_ = J.M(J.Get(J.Get(self, N.lamp, ref S[155]), N.position, ref S[156]), N.set, ref S[157], (J.Xn(J.Get(a_26, N.pos, ref S[158]), ref S[159]) + (Lib.Cos(J.Gn(a_26, N.yaw, ref S[160])) * 0.5d)), (J.Yn(J.Get(a_26, N.pos, ref S[161]), ref S[162]) + 1.05d), (J.Zn(J.Get(a_26, N.pos, ref S[163]), ref S[164]) - (Lib.Sin(J.Gn(a_26, N.yaw, ref S[165])) * 0.5d)));
_ = J.M(J.Get(J.Get(self, N.lamp, ref S[166]), N.scale, ref S[167]), N.setScalar, ref S[168], (4.5d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[169])) * 3d)) * 0.3d)));
if ((Lib.Random() < (J.N(dt_24) * 26d))) { _ = M_fx.spawn_19(J.M(v_9, N.set, ref S[170], (J.Xn(J.Get(a_26, N.pos, ref S[171]), ref S[172]) + ((Lib.Random() - 0.5d) * 5d)), (J.Yn(J.Get(a_26, N.pos, ref S[173]), ref S[174]) + 0.3d), (J.Zn(J.Get(a_26, N.pos, ref S[175]), ref S[176]) + ((Lib.Random() - 0.5d) * 5d))), J.O(L1, 0d, 1.6d, 0d), J.O(L2, 3811952d, 1.4d, 1d));
}
if ((J.Set(self, N.beat, ref S[180], (J.N(J.Get(self, N.beat, ref S[179])) - J.N(dt_24))) <= 0d)) { _ = J.Set(self, N.beat, ref S[181], Lib.Max(0.55d, Lib.Min(1.6d, (d_30 / 14d))));
_ = M_input.rumble_8(0.25d, 0d, 90d);
_ = M_audio.sfx_20((Val)("thud"), Lib.Max(0.1d, (0.7d - (d_30 / 40d))));
}
if (((((d_30 < 2.1d) && (Math.Abs((J.Yn(p_27, ref S[185]) - J.Yn(J.Get(a_26, N.pos, ref S[186]), ref S[187]))) < 4d)) && !J.T(busy_31)) && !J.T(J.Get(G_25, N.peace, ref S[188])))) { _ = J.M(self, N.caught, ref S[189], self);
}
return default(Val);
}
}
}
