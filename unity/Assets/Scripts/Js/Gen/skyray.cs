// Written by unity/tools/translate from src/skyray.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_skyray {
static readonly Site[] S = new Site[654];
static readonly Lit L0 = new Lit(N.x, N.y, N.z);
static readonly Lit L1 = new Lit(N.color, N.life, N.size);
static readonly Lit L2 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L3 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L4 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L5 = new Lit(N.html, N.act);
static readonly Lit L6 = new Lit(N.color, N.roughness, N.flatShading, N.emissive, N.emissiveIntensity);
static readonly Lit L7 = new Lit(N.color, N.roughness, N.flatShading);
static readonly Lit L8 = new Lit(N.color, N.toneMapped, N.fog);
static readonly Lit L9 = new Lit(N.color, N.vertexColors, N.roughness, N.emissive, N.emissiveIntensity);
static readonly Lit L10 = new Lit(N.color, N.roughness);
static readonly Lit L11 = new Lit(N.color);
public static double STAMINA_SECS_11;
public static double BASE_12;
public static double MAXSP_13;
public static double MINSP_14;
public static double CEIL_15;
public static Val v3_16;
public static readonly Cls SkyRay_22 = new Cls("SkyRay");
static Arr kept240;
static Arr kept241;
static Arr kept242;
static Arr kept243;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; STAMINA_SECS_11 = default(double); BASE_12 = default(double); MAXSP_13 = default(double); MINSP_14 = default(double); CEIL_15 = default(double); v3_16 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_shaders.Init();
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_ui.Init();
Main();
}
static Val Main() { Val self = default(Val);
STAMINA_SECS_11 = 24d;
BASE_12 = 15d;
MAXSP_13 = 34d;
MINSP_14 = 8d;
CEIL_15 = 90d;
v3_16 = (Val)new Three.Vector3();
SkyRay_22.Setup(default(Val));
SkyRay_22.ctor = (Fn)J.F1(SkyRay_22_ctor).o;
SkyRay_22.Getter(N.met, J.F0(SkyRay_22_get_met));
SkyRay_22.Method(N.waiting, J.F0(SkyRay_22_waiting));
SkyRay_22.Method(N.update, J.F1(SkyRay_22_update));
SkyRay_22.Method(N.seat, J.F1(SkyRay_22_seat));
SkyRay_22.Method(N.flap, J.F2(SkyRay_22_flap));
SkyRay_22.Method(N.canCall, J.F0(SkyRay_22_canCall));
SkyRay_22.Method(N.call, J.F0(SkyRay_22_call));
SkyRay_22.Method(N.mount, J.F0(SkyRay_22_mount));
SkyRay_22.Method(N.dismount, J.F1(SkyRay_22_dismount));
SkyRay_22.Method(N.drop, J.F0(SkyRay_22_drop));
SkyRay_22.Method(N.ride, J.F3(SkyRay_22_ride));
SkyRay_22.Method(N.interact, J.F1(SkyRay_22_interact));
SkyRay_22.Method(N.meet, J.F0(SkyRay_22_meet));
SkyRay_22.Method(N.mapMark, J.F0(SkyRay_22_mapMark));
return default(Val);
}
public static Val SkyRay_22_ctor(Val self, Val G_100) { _ = J.Set(self, N.G, ref S[0], G_100);
_ = J.Set(self, N.obj, ref S[1], buildRay_21());
_ = J.Set(J.Get(self, N.obj, ref S[3]), N.visible, ref S[4], false);
_ = J.M(J.Get(G_100, N.scene, ref S[5]), N.add, ref S[6], J.Get(self, N.obj, ref S[7]));
_ = J.Set(self, N.riding, ref S[8], false);
_ = J.Set(self, N.mode, ref S[9], "away");
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.stam, ref S[11], 1d);
_ = J.Set(self, N.boost, ref S[12], 0d);
_ = J.Set(self, N.vy, ref S[13], 0d);
_ = J.Set(self, N.sp, ref S[14], BASE_12);
_ = J.Set(self, N.yaw, ref S[15], 0d);
_ = J.Set(self, N.pitch, ref S[16], 0d);
_ = J.Set(self, N.roll, ref S[17], 0d);
_ = J.Set(self, N.flapT, ref S[18], 0d);
_ = J.Set(self, N.tired, ref S[19], 0d);
_ = J.Set(self, N.lifting, ref S[20], false);
_ = J.Set(self, N.pos, ref S[21], (Val)new Three.Vector3());
_ = J.Set(self, N.from, ref S[22], (Val)new Three.Vector3());
Val gale_101 = J.M(M_world.ISLANDS_128, N.find, ref S[23], J.F1((_2, i_103) => (Val)(J.Eq(J.Get(i_103, N.id, ref S[24]), (Val)("gale")))));
_ = J.Set(self, N.rest, ref S[29], (Val)new Three.Vector3((J.Gn(gale_101, N.cx, ref S[25]) + (9d * J.N((J.T(out Val t2, J.Get(gale_101, N.S, ref S[26])) ? t2 : (Val)(1d))))), 0d, J.Add(J.Get(gale_101, N.cz, ref S[27]), (Val)((6d * J.N((J.T(out Val t3, J.Get(gale_101, N.S, ref S[28])) ? t3 : (Val)(1d))))))));
_ = J.Set(J.Get(self, N.rest, ref S[35]), N.y, ref S[36], (M_world.groundAt_144(J.Xn(J.Get(self, N.rest, ref S[31]), ref S[32]), J.Zn(J.Get(self, N.rest, ref S[33]), ref S[34]), 1000000000d) + 1.3d));
_ = J.Set(self, N.hush, ref S[40], J.M(M_world.ISLANDS_128, N.filter, ref S[37], J.F1((_3, i_104) => (Val)((J.Eq(J.Get(i_104, N.id, ref S[38]), (Val)("hush")) || J.Eq(J.Get(i_104, N.id, ref S[39]), (Val)("arena")))))));
Val bar_102 = J.M(Lib.g_document, N.createElement, ref S[41], "div");
_ = J.Set(bar_102, N.id, ref S[42], "raybar");
_ = J.Set(bar_102, N.className, ref S[43], "hidden");
_ = J.Set(bar_102, N.innerHTML, ref S[44], "<div id=\"raybar-name\">Loft</div><div id=\"raybar-track\"><div id=\"raybar-fill\"></div></div>");
_ = J.M(J.M(Lib.g_document, N.getElementById, ref S[45], "hud"), N.appendChild, ref S[46], bar_102);
_ = J.Set(self, N.bar, ref S[47], bar_102);
return default(Val);
}
public static Val SkyRay_22_get_met(Val self) { return (Val)(!!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[48]), N.state, ref S[49]), N.ray, ref S[50])));
}
public static Val SkyRay_22_waiting(Val self) { Val s_105 = J.Get(J.Get(self, N.G, ref S[51]), N.state, ref S[52]);
return (Val)((!J.T(J.Get(s_105, N.ray, ref S[53])) && !!J.T(J.Get(s_105, N.heart4, ref S[54]))));
}
public static Val SkyRay_22_update(Val self, Val dt_106) { if (!J.T(J.Get(self, N.riding, ref S[55]))) { _ = J.Set(self, N.stam, ref S[57], Lib.Min(1d, (J.Gn(self, N.stam, ref S[56]) + (J.N(dt_106) / 15d))));
}
Val G_107 = J.Get(self, N.G, ref S[58]);
Val o_108 = J.Get(self, N.obj, ref S[59]);
_ = J.Set(self, N.t, ref S[61], J.Add(J.Get(self, N.t, ref S[60]), dt_106));
_ = J.Set(self, N.tired, ref S[63], Lib.Max(0d, (J.Gn(self, N.tired, ref S[62]) - J.N(dt_106))));
Val w_109 = J.Get(J.Get(o_108, N.userData, ref S[64]), N.wings, ref S[65]);
Val tl_110 = J.Get(J.Get(o_108, N.userData, ref S[66]), N.tail, ref S[67]);
if ((J.T(J.M(self, N.waiting, ref S[68])) && !J.T(J.Get(self, N.riding, ref S[69])))) { _ = J.Set(o_108, N.visible, ref S[71], J.Eq(J.Get(G_107, N.level, ref S[70]), (Val)("gale")));
_ = J.Set(self, N.mode, ref S[72], "rest");
_ = J.M(J.Get(o_108, N.position, ref S[73]), N.copy, ref S[74], J.Get(self, N.rest, ref S[75]));
_ = J.Set(J.Tmp(out Val t7, J.Get(o_108, N.position, ref S[76])), N.y, ref S[79], (J.Yn(t7, ref S[77]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[78])) * 1.3d)) * 0.25d)));
_ = J.M(J.Get(o_108, N.rotation, ref S[80]), N.set, ref S[81], 0d, (J.N(J.Get(self, N.t, ref S[82])) * 0.15d), 0d);
_ = J.M(w_109, N.forEach, ref S[83], J.F2((_7, p_111, i_112) => { _ = J.Set(J.Get(p_111, N.rotation, ref S[86]), N.z, ref S[87], (((J.T(i_112) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[85])) * 1.6d))) * 0.18d));
return default(Val);
}));
_ = J.M(tl_110, N.forEach, ref S[88], J.F2((_8, j_113, i_114) => { _ = J.Set(J.Get(j_113, N.rotation, ref S[91]), N.y, ref S[92], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[90])) * 1.8d) - J.N(i_114))) * 0.25d));
return default(Val);
}));
return default(Val);
}
if (J.Eq(J.Get(self, N.mode, ref S[93]), (Val)("come"))) { Val pl_115 = J.Get(G_107, N.player, ref S[94]);
double k_116 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[95])) / 0.9d));
double e_117 = ((k_116 * k_116) * (3d - (2d * k_116)));
Val seat_118 = J.M(self, N.seat, ref S[96], J.Get(pl_115, N.pos, ref S[97]));
_ = J.Set(o_108, N.visible, ref S[98], true);
_ = J.M(J.Get(o_108, N.position, ref S[99]), N.lerpVectors, ref S[100], J.Get(self, N.from, ref S[101]), seat_118, e_117);
_ = J.Set(J.Tmp(out Val t10, J.Get(o_108, N.position, ref S[102])), N.y, ref S[104], (J.Yn(t10, ref S[103]) + (Lib.Sin((e_117 * Math.PI)) * 3d)));
_ = J.M(J.Get(o_108, N.rotation, ref S[105]), N.set, ref S[106], (0.2d * (1d - e_117)), J.Get(self, N.yaw, ref S[107]), 0d);
_ = J.M(self, N.flap, ref S[108], dt_106, 2.2d);
if ((Lib.Random() < 0.6d)) { _ = M_fx.spawn_19(J.M(v3_16, N.copy, ref S[109], J.Get(o_108, N.position, ref S[110])), J.O(L0, 0d, 0.3d, 0d), J.O(L1, 8382207d, 0.5d, 0.3d));
}
if ((k_116 >= 1d)) { _ = J.M(self, N.mount, ref S[111]);
}
return default(Val);
}
if (J.Eq(J.Get(self, N.mode, ref S[112]), (Val)("leave"))) { double k_119 = (J.N(J.Get(self, N.t, ref S[113])) / 1.6d);
_ = J.Set(J.Tmp(out Val t11, J.Get(o_108, N.position, ref S[114])), N.x, ref S[117], (J.Xn(t11, ref S[115]) + ((Lib.Sin(J.Gn(self, N.yaw, ref S[116])) * 18d) * J.N(dt_106))));
_ = J.Set(J.Tmp(out Val t12, J.Get(o_108, N.position, ref S[118])), N.z, ref S[121], (J.Zn(t12, ref S[119]) + ((Lib.Cos(J.Gn(self, N.yaw, ref S[120])) * 18d) * J.N(dt_106))));
_ = J.Set(J.Tmp(out Val t13, J.Get(o_108, N.position, ref S[122])), N.y, ref S[124], (J.Yn(t13, ref S[123]) + ((6d + (k_119 * 10d)) * J.N(dt_106))));
_ = J.M(J.Get(o_108, N.rotation, ref S[125]), N.set, ref S[126], (-0.4d), J.Get(self, N.yaw, ref S[127]), 0d);
_ = J.M(self, N.flap, ref S[128], dt_106, 2d);
if ((k_119 >= 1d)) { _ = J.Set(self, N.mode, ref S[129], "away");
_ = J.Set(o_108, N.visible, ref S[130], false);
}
return default(Val);
}
if (!J.T(J.Get(self, N.riding, ref S[131]))) { _ = J.Set(o_108, N.visible, ref S[132], false);
_ = J.M(J.Get(J.Get(self, N.bar, ref S[133]), N.classList, ref S[134]), N.add, ref S[135], "hidden");
}
return default(Val);
}
public static Val SkyRay_22_seat(Val self, Val p_120) { return J.M(J.M(v3_16, N.set, ref S[136], J.X(p_120, ref S[137]), (J.Yn(p_120, ref S[138]) - 0.42d), J.Z(p_120, ref S[139])), N.clone, ref S[140]);
}
public static Val SkyRay_22_flap(Val self, Val dt_121, Val rate_122) { Val w_123 = J.Get(J.Get(J.Get(self, N.obj, ref S[141]), N.userData, ref S[142]), N.wings, ref S[143]);
_ = J.Set(self, N.flapT, ref S[145], (J.Gn(self, N.flapT, ref S[144]) + ((J.N(dt_121) * J.N(rate_122)) * 6d)));
double a_124 = (Lib.Sin(J.Gn(self, N.flapT, ref S[146])) * 0.55d);
_ = J.Set(J.Get(J.At(w_123, 0d), N.rotation, ref S[148]), N.z, ref S[149], a_124);
_ = J.Set(J.Get(J.At(w_123, 1d), N.rotation, ref S[151]), N.z, ref S[152], (-a_124));
_ = J.M(J.Get(J.Get(J.Get(self, N.obj, ref S[153]), N.userData, ref S[154]), N.tail, ref S[155]), N.forEach, ref S[156], J.F2((_11, j_125, i_126) => { _ = J.Set(J.Get(j_125, N.rotation, ref S[159]), N.y, ref S[160], (Lib.Sin(((J.Gn(self, N.flapT, ref S[158]) * 0.5d) - (J.N(i_126) * 0.8d))) * 0.2d));
_ = J.Set(J.Get(j_125, N.rotation, ref S[163]), N.x, ref S[164], (Lib.Sin(((J.Gn(self, N.flapT, ref S[162]) * 0.5d) - J.N(i_126))) * 0.12d));
return default(Val);
}));
return default(Val);
}
public static Val SkyRay_22_canCall(Val self) { Val G_127 = J.Get(self, N.G, ref S[165]);
return (J.T(out Val t18, (J.T(out Val t19, (J.T(out Val t20, (J.T(out Val t21, (J.T(out Val t22, (J.T(out Val t23, (J.T(out Val t24, (J.T(out Val t25, (J.T(out Val t26, (Val)((!J.Eq(J.Get(G_127, N.level, ref S[166]), (Val)("shell")) && !J.T((J.NN(out Val t28, J.Get(G_127, N.dawn, ref S[167])) ? J.Get(t28, N.phase, ref S[168]) : default(Val)))))) ? J.Get(self, N.met, ref S[169]) : t26)) ? (Val)(!J.T(J.Get(self, N.riding, ref S[170]))) : t25)) ? (Val)(!J.Eq(J.Get(self, N.mode, ref S[171]), (Val)("come"))) : t24)) ? (Val)((J.Gn(self, N.tired, ref S[173]) <= 0d)) : t23)) ? (Val)(J.Eq(J.Get(G_127, N.mode, ref S[174]), (Val)("play"))) : t22)) ? (Val)(!J.T(J.Get(G_127, N.cut, ref S[175]))) : t21)) ? (Val)(!J.T(J.Get(G_127, N.ferry, ref S[176]))) : t20)) ? (Val)(!J.T(J.Get(J.Get(G_127, N.voyage, ref S[177]), N.travel, ref S[178]))) : t19)) ? (Val)(!J.T(J.M(J.Get(G_127, N.ui, ref S[179]), N.dialogueActive, ref S[180]))) : t18);
}
public static Val SkyRay_22_call(Val self) { Val G_128 = J.Get(self, N.G, ref S[181]);
Val pl_129 = J.Get(G_128, N.player, ref S[182]);
if (!J.T(J.M(self, N.canCall, ref S[183]))) { if ((J.T(J.Get(self, N.met, ref S[184])) && (J.Gn(self, N.tired, ref S[186]) > 0d))) { _ = J.M(J.Get(G_128, N.ui, ref S[187]), N.hint, ref S[188], "Loft is resting. Call again in a moment.", 3d);
}
return default(Val);
}
_ = J.Set(self, N.yaw, ref S[190], J.Get(pl_129, N.yaw, ref S[189]));
_ = J.M(J.Get(self, N.from, ref S[191]), N.set, ref S[192], (J.Xn(J.Get(pl_129, N.pos, ref S[193]), ref S[194]) - (Lib.Sin(J.Gn(pl_129, N.yaw, ref S[195])) * 16d)), (J.Yn(J.Get(pl_129, N.pos, ref S[196]), ref S[197]) + 9d), (J.Zn(J.Get(pl_129, N.pos, ref S[198]), ref S[199]) - (Lib.Cos(J.Gn(pl_129, N.yaw, ref S[200])) * 16d)));
_ = J.Set(self, N.mode, ref S[201], "come");
_ = J.Set(self, N.t, ref S[202], 0d);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
return default(Val);
}
public static Val SkyRay_22_mount(Val self) { Val G_130 = J.Get(self, N.G, ref S[203]);
Val pl_131 = J.Get(G_130, N.player, ref S[204]);
_ = J.Set(self, N.mode, ref S[205], "ride");
_ = J.Set(self, N.riding, ref S[206], true);
_ = J.Set(self, N.t, ref S[207], 0d);
_ = J.Set(self, N.yaw, ref S[209], J.Get(pl_131, N.yaw, ref S[208]));
_ = J.Set(self, N.pitch, ref S[210], 0.25d);
_ = J.Set(self, N.sp, ref S[211], (BASE_12 * 0.8d));
_ = J.Set(self, N.vy, ref S[213], (J.T(J.Get(pl_131, N.grounded, ref S[212])) ? 7d : 2d));
_ = J.Set(self, N.boost, ref S[214], 0d);
_ = J.Set(self, N.stam, ref S[216], Lib.Max(J.Gn(self, N.stam, ref S[215]), 0.6d));
_ = J.Set(pl_131, N.grounded, ref S[217], false);
_ = J.Set(pl_131, N.standingOn, ref S[218], Val.Null);
_ = J.Set(pl_131, N.gliding, ref S[219], false);
_ = J.M(J.Get(pl_131, N.vel, ref S[220]), N.set, ref S[221], 0d, 0d, 0d);
_ = J.M(J.Get(self, N.pos, ref S[222]), N.copy, ref S[223], J.Get(pl_131, N.pos, ref S[224]));
_ = J.M(J.Get(J.Get(self, N.bar, ref S[225]), N.classList, ref S[226]), N.remove, ref S[227], "hidden");
_ = M_fx.burst_22(J.M(v3_16, N.copy, ref S[228], J.Get(pl_131, N.pos, ref S[229])), J.O(L2, 30d, 8382207d, 6d, 0.6d, 0.4d));
_ = M_input.rumble_8(0.3d, 0.5d, 160d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(G_130, N.hintOnce, ref S[230], "rayride", "Riding Loft: <span class=\"btn\">LS</span> steer, push forward to dive and pull back to climb &nbsp; <span class=\"btn a\">A</span> flap &nbsp; <span class=\"btn b\">B</span> jump off. Loft tires as it flies: rising air from vents and fires gives its strength back.", 14d);
return default(Val);
}
public static Val SkyRay_22_dismount(Val self, Val p15_0) { Val jump_132 = J.Def(p15_0) ? p15_0 : (Val)(true);
Val G_133 = J.Get(self, N.G, ref S[231]);
Val pl_134 = J.Get(G_133, N.player, ref S[232]);
if (!J.T(J.Get(self, N.riding, ref S[233]))) { return default(Val);
}
_ = J.Set(self, N.riding, ref S[234], false);
_ = J.Set(self, N.mode, ref S[235], "leave");
_ = J.Set(self, N.t, ref S[236], 0d);
_ = J.M(J.Get(J.Get(self, N.bar, ref S[237]), N.classList, ref S[238]), N.add, ref S[239], "hidden");
if (J.T(jump_132)) { _ = J.M(J.Get(pl_134, N.vel, ref S[240]), N.set, ref S[241], ((Lib.Sin(J.Gn(self, N.yaw, ref S[242])) * J.N(J.Get(self, N.sp, ref S[243]))) * 0.45d), 8d, ((Lib.Cos(J.Gn(self, N.yaw, ref S[244])) * J.N(J.Get(self, N.sp, ref S[245]))) * 0.45d));
_ = J.Set(pl_134, N.launched, ref S[246], true);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
_ = J.Set(pl_134, N.grounded, ref S[247], false);
if ((J.Gn(self, N.stam, ref S[249]) < 0.05d)) { _ = J.Set(self, N.tired, ref S[250], 6d);
}
return default(Val);
}
public static Val SkyRay_22_drop(Val self) { if (J.T(J.Get(self, N.riding, ref S[251]))) { _ = J.M(self, N.dismount, ref S[252], false);
_ = J.Set(J.Get(self, N.obj, ref S[254]), N.visible, ref S[255], false);
_ = J.Set(self, N.mode, ref S[256], "away");
}
return default(Val);
}
public static Val SkyRay_22_ride(Val self, Val dt_135, Val input_136, Val cam_137) { Val p_141 = default(Val);
Val G_138 = J.Get(self, N.G, ref S[257]);
Val pl_139 = J.Get(G_138, N.player, ref S[258]);
Val s_140 = self;
p_141 = J.Get(self, N.pos, ref S[259]);
if ((J.T(J.Get(J.Get(input_136, N.pressed, ref S[260]), N.dodge, ref S[261])) || J.T(J.Get(J.Get(input_136, N.pressed, ref S[262]), N.back, ref S[263])))) { _ = J.M(self, N.dismount, ref S[264], true);
return default(Val);
}
bool up_142 = (J.N(J.Get(pl_139, N.lift, ref S[266])) > 0d);
_ = J.Set(pl_139, N.lift, ref S[267], 0d);
{ Arr t30 = J.It(J.Get(G_138, N.vents, ref S[268])); for (int it30 = 0; it30 < t30.n; it30++) { Val v_154 = t30.a[it30];
{ if ((((J.T(J.Get(v_154, N.on, ref S[269])) && (Lib.Hypot((J.Xn(p_141, ref S[276]) - J.Xn(J.Get(v_154, N.pos, ref S[277]), ref S[278])), (J.Zn(p_141, ref S[279]) - J.Zn(J.Get(v_154, N.pos, ref S[280]), ref S[281]))) < 4d)) && (J.Yn(p_141, ref S[285]) > (J.Yn(J.Get(v_154, N.pos, ref S[286]), ref S[287]) - 2d))) && (J.Yn(p_141, ref S[292]) < J.N(J.Add(J.Add(J.Y(J.Get(v_154, N.pos, ref S[293]), ref S[294]), J.Get(v_154, N.h, ref S[295])), (Val)(14d)))))) { _ = (up_142 = true);
break;
}
} } }
if (!up_142) { { Arr t31 = J.It(J.Get(G_138, N.allLamps, ref S[296])); for (int it31 = 0; it31 < t31.n; it31++) { Val l_155 = t31.a[it31];
{ if (((((J.T(J.Get(l_155, N.lit, ref S[297])) && J.T(J.Get(l_155, N.pos, ref S[298]))) && (Lib.Hypot((J.Xn(p_141, ref S[305]) - J.Xn(J.Get(l_155, N.pos, ref S[306]), ref S[307])), (J.Zn(p_141, ref S[308]) - J.Zn(J.Get(l_155, N.pos, ref S[309]), ref S[310]))) < 4.5d)) && (J.Yn(p_141, ref S[314]) > J.Yn(J.Get(l_155, N.pos, ref S[315]), ref S[316]))) && (J.Yn(p_141, ref S[320]) < (J.Yn(J.Get(l_155, N.pos, ref S[321]), ref S[322]) + 26d)))) { _ = (up_142 = true);
break;
}
} } }
}
_ = J.Set(self, N.lifting, ref S[323], up_142);
double turn_143 = (-J.Gn(input_136, N.moveX, ref S[324]));
double want_144 = (Lib.Max((-1d), Lib.Min(1d, J.Gn(input_136, N.moveY, ref S[325]))) * 0.55d);
_ = J.Set(self, N.yaw, ref S[327], (J.Gn(self, N.yaw, ref S[326]) + ((turn_143 * 1.75d) * J.N(dt_135))));
_ = J.Set(self, N.roll, ref S[330], J.Add(J.Get(self, N.roll, ref S[328]), (Val)((((turn_143 * 0.55d) - J.N(J.Get(self, N.roll, ref S[329]))) * Lib.Min(1d, (J.N(dt_135) * 4d))))));
double tp_145 = ((J.Gn(self, N.stam, ref S[332]) > 0d) ? want_144 : Lib.Min(want_144, (-0.28d)));
if ((J.Yn(p_141, ref S[334]) > CEIL_15)) { _ = (tp_145 = Lib.Min(tp_145, (-0.1d)));
}
_ = J.Set(self, N.pitch, ref S[337], J.Add(J.Get(self, N.pitch, ref S[335]), (Val)(((tp_145 - J.N(J.Get(self, N.pitch, ref S[336]))) * Lib.Min(1d, (J.N(dt_135) * 3d))))));
if (!J.T(J.Get(J.Get(G_138, N.state, ref S[338]), N.heart5, ref S[339]))) { { Arr t32 = J.It(J.Get(self, N.hush, ref S[340])); for (int it32 = 0; it32 < t32.n; it32++) { Val i_156 = t32.a[it32];
{ double dx_157 = (J.Xn(p_141, ref S[341]) - J.Gn(i_156, N.cx, ref S[342]));
double dz_158 = (J.Zn(p_141, ref S[343]) - J.N(J.Get(i_156, N.cz, ref S[344])));
double d_159 = Lib.Hypot(dx_157, dz_158);
double r_160 = ((J.N(J.Get(i_156, N.R, ref S[345])) * J.N((J.T(out Val t33, J.Get(i_156, N.S, ref S[346])) ? t33 : (Val)(1d)))) + 28d);
if ((d_159 < r_160)) { double away_161 = Lib.Atan2(dx_157, dz_158);
_ = J.Set(self, N.yaw, ref S[349], (J.Gn(self, N.yaw, ref S[347]) + (ang_17((away_161 - J.Gn(self, N.yaw, ref S[348]))) * Lib.Min(1d, (J.N(dt_135) * 3d)))));
_ = J.Set(p_141, N.x, ref S[351], (J.Gn(i_156, N.cx, ref S[350]) + ((dx_157 / d_159) * r_160)));
_ = J.Set(p_141, N.z, ref S[353], J.Add(J.Get(i_156, N.cz, ref S[352]), (Val)(((dz_158 / d_159) * r_160))));
_ = J.M(G_138, N.hintOnce, ref S[354], "rayhush", "Loft won't go near Hushpeak. Something up there scares it.", 6d);
}
} } }
}
if (up_142) { _ = J.Set(self, N.stam, ref S[356], Lib.Min(1d, (J.Gn(self, N.stam, ref S[355]) + (J.N(dt_135) * 0.55d))));
_ = J.Set(self, N.vy, ref S[359], J.Add(J.Get(self, N.vy, ref S[357]), (Val)(((11d - J.N(J.Get(self, N.vy, ref S[358]))) * Lib.Min(1d, (J.N(dt_135) * 2.5d))))));
if ((Lib.Random() < 0.5d)) { _ = M_fx.spawn_19(J.M(v3_16, N.set, ref S[360], (J.Xn(p_141, ref S[361]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_141, ref S[362]) - 1d), (J.Zn(p_141, ref S[363]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L0, 0d, 6d, 0d), J.O(L1, 16773312d, 0.6d, 0.25d));
}
} else { _ = J.Set(self, N.stam, ref S[368], Lib.Max(0d, (J.Gn(self, N.stam, ref S[364]) - ((J.N(dt_135) / (STAMINA_SECS_11 * (J.T((J.NN(out Val t34, J.Get(G_138, N.charms, ref S[365])) ? J.M(t34, N.on, ref S[366], "pearl") : default(Val))) ? 2d : 1d))) * (1d + (Lib.Max(0d, J.N(J.Get(self, N.pitch, ref S[367]))) * 1.6d))))));
}
if (J.T(J.Get(J.Get(input_136, N.pressed, ref S[369]), N.jump, ref S[370]))) { if ((J.Gn(self, N.stam, ref S[372]) > 0.1d)) { _ = J.Set(self, N.vy, ref S[374], (Lib.Max(J.N(J.Get(self, N.vy, ref S[373])), 0d) + 7d));
_ = J.Set(self, N.stam, ref S[376], (J.Gn(self, N.stam, ref S[375]) - 0.1d));
_ = J.Set(self, N.flapT, ref S[378], (J.Gn(self, N.flapT, ref S[377]) + 2d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.2d, 0.3d, 80d);
_ = M_fx.burst_22(J.M(v3_16, N.set, ref S[379], J.X(p_141, ref S[380]), (J.Yn(p_141, ref S[381]) - 0.4d), J.Z(p_141, ref S[382])), J.O(L3, 14d, 13629183d, 4d, 0.4d, 0.35d, true));
} else { _ = M_audio.sfx_20((Val)("ui"), default(Val));
}
}
_ = J.Set(self, N.sp, ref S[386], J.Add(J.Get(self, N.sp, ref S[383]), (Val)(((((-Lib.Sin(J.N(J.Get(self, N.pitch, ref S[384])))) * 16d) + ((BASE_12 - J.N(J.Get(self, N.sp, ref S[385]))) * 0.45d)) * J.N(dt_135)))));
_ = J.Set(self, N.boost, ref S[388], Lib.Max(0d, (J.N(J.Get(self, N.boost, ref S[387])) - (J.N(dt_135) * 7d))));
_ = J.Set(self, N.sp, ref S[390], Lib.Max(MINSP_14, Lib.Min(MAXSP_13, J.N(J.Get(self, N.sp, ref S[389])))));
Val spd_146 = J.Add(J.Get(self, N.sp, ref S[391]), J.Get(self, N.boost, ref S[392]));
_ = J.Set(self, N.vy, ref S[395], J.Add(J.Get(self, N.vy, ref S[393]), (Val)(((0d - J.N(J.Get(self, N.vy, ref S[394]))) * Lib.Min(1d, (J.N(dt_135) * (up_142 ? 0.3d : 1.2d)))))));
if (((J.Gn(self, N.stam, ref S[397]) <= 0d) && !up_142)) { _ = J.Set(self, N.vy, ref S[399], Lib.Min(J.N(J.Get(self, N.vy, ref S[398])), (-2.5d)));
}
double cp_147 = Lib.Cos(J.N(J.Get(self, N.pitch, ref S[400])));
double vx_148 = ((Lib.Sin(J.Gn(self, N.yaw, ref S[401])) * cp_147) * J.N(spd_146));
double vz_149 = ((Lib.Cos(J.Gn(self, N.yaw, ref S[402])) * cp_147) * J.N(spd_146));
Val vyy_150 = J.Add((Val)((Lib.Sin(J.N(J.Get(self, N.pitch, ref S[403]))) * J.N(spd_146))), J.Get(self, N.vy, ref S[404]));
_ = J.Set(p_141, N.x, ref S[406], (J.Xn(p_141, ref S[405]) + (vx_148 * J.N(dt_135))));
_ = J.Set(p_141, N.z, ref S[408], (J.Zn(p_141, ref S[407]) + (vz_149 * J.N(dt_135))));
_ = J.Set(p_141, N.y, ref S[410], (J.Yn(p_141, ref S[409]) + (J.N(vyy_150) * J.N(dt_135))));
Val gy_151 = Lib.Math_maxN(J.A0().Add(M_world.groundAt_144(J.Xn(p_141, ref S[411]), J.Zn(p_141, ref S[412]), (J.Yn(p_141, ref S[413]) + 1.5d))).AddAll(J.M(J.M(J.Get(G_138, N.platforms, ref S[414]), N.filter, ref S[415], J.F1((_18, q_162) => (J.T(out Val t35, (J.T(out Val t36, J.Get(q_162, N.solid, ref S[416])) ? (Val)((Lib.Hypot((J.Xn(p_141, ref S[422]) - J.Xn(q_162, ref S[423])), (J.Zn(p_141, ref S[424]) - J.Zn(q_162, ref S[425]))) < J.Gn(q_162, N.r, ref S[426]))) : t36)) ? (Val)((J.N(J.Get(q_162, N.top, ref S[429])) <= (J.Yn(p_141, ref S[430]) + 1.5d))) : t35))), N.map, ref S[431], J.F1((_19, q_163) => J.Get(q_163, N.top, ref S[432])))));
if ((J.Yn(p_141, ref S[434]) < J.N(J.Add(gy_151, (Val)(0.9d))))) { if ((((J.N(vyy_150) < 0.5d) && (J.N(spd_146) < 22d)) || (J.Gn(self, N.stam, ref S[436]) <= 0d))) { _ = J.Set(p_141, N.y, ref S[437], gy_151);
_ = J.M(J.Get(pl_139, N.pos, ref S[438]), N.copy, ref S[439], p_141);
_ = J.M(self, N.dismount, ref S[440], false);
_ = J.M(J.Get(pl_139, N.vel, ref S[441]), N.set, ref S[442], (vx_148 * 0.2d), 0d, (vz_149 * 0.2d));
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = M_fx.burst_22(J.M(v3_16, N.set, ref S[443], J.X(p_141, ref S[444]), J.Add(gy_151, (Val)(0.1d)), J.Z(p_141, ref S[445])), J.O(L3, 16d, 15985360d, 3d, 0.5d, 0.4d, true));
return default(Val);
}
_ = J.Set(p_141, N.y, ref S[446], J.Add(gy_151, (Val)(0.9d)));
_ = J.Set(self, N.pitch, ref S[448], Lib.Max(J.N(J.Get(self, N.pitch, ref S[447])), 0.1d));
_ = J.Set(self, N.vy, ref S[450], Lib.Max(J.N(J.Get(self, N.vy, ref S[449])), 1d));
}
if ((J.Yn(p_141, ref S[452]) < (-28d))) { _ = J.M(self, N.dismount, ref S[453], false);
return default(Val);
}
Val o_152 = J.Get(self, N.obj, ref S[454]);
_ = J.Set(o_152, N.visible, ref S[455], true);
_ = J.M(J.Get(o_152, N.position, ref S[456]), N.set, ref S[457], J.X(p_141, ref S[458]), (J.Yn(p_141, ref S[459]) - 0.42d), J.Z(p_141, ref S[460]));
_ = J.M(J.Get(o_152, N.rotation, ref S[461]), N.set, ref S[462], 0d, 0d, 0d);
_ = J.M(o_152, N.rotateY, ref S[463], J.Get(self, N.yaw, ref S[464]));
_ = J.M(o_152, N.rotateX, ref S[465], ((-J.N(J.Get(self, N.pitch, ref S[466]))) * 0.8d));
_ = J.M(o_152, N.rotateZ, ref S[467], (-J.N(J.Get(self, N.roll, ref S[468]))));
_ = J.M(self, N.flap, ref S[469], dt_135, (up_142 ? 0.6d : ((J.N(J.Get(self, N.pitch, ref S[471])) > 0.15d) ? 1.6d : 0.7d)));
_ = J.M(J.Get(pl_139, N.pos, ref S[472]), N.copy, ref S[473], p_141);
_ = J.M(J.Get(pl_139, N.vel, ref S[474]), N.set, ref S[475], vx_148, vyy_150, vz_149);
_ = J.Set(pl_139, N.yaw, ref S[477], J.Get(self, N.yaw, ref S[476]));
_ = J.Set(pl_139, N.grounded, ref S[478], false);
_ = J.M(pl_139, N.ridePose, ref S[479], dt_135, G_138, J.Get(self, N.roll, ref S[480]), J.Get(self, N.pitch, ref S[481]));
if ((Lib.Random() < 0.35d)) { { Arr t37 = (kept240 ??= J.It(J.A((-1d), 1d))); for (int it37 = 0; it37 < t37.n; it37++) { Val sd_164 = t37.a[it37];
{ _ = M_fx.spawn_19(J.M(v3_16, N.set, ref S[482], (J.Xn(p_141, ref S[483]) + ((Lib.Cos(J.Gn(self, N.yaw, ref S[484])) * 2.7d) * J.N(sd_164))), (J.Yn(p_141, ref S[485]) - 0.4d), (J.Zn(p_141, ref S[486]) - ((Lib.Sin(J.Gn(self, N.yaw, ref S[487])) * 2.7d) * J.N(sd_164)))), J.O(L0, ((-vx_148) * 0.1d), 0d, ((-vz_149) * 0.1d)), J.O(L4, 8382207d, 0.5d, 0.22d, 1d));
} } }
}
if ((J.T(cam_137) && (J.N(J.Get(cam_137, N.idle, ref S[489])) > 0.35d))) { double d_165 = ang_17(((J.Gn(self, N.yaw, ref S[490]) - Math.PI) - J.Gn(cam_137, N.yaw, ref S[491])));
_ = J.Set(cam_137, N.yaw, ref S[493], (J.Gn(cam_137, N.yaw, ref S[492]) + (d_165 * Lib.Min(1d, (J.N(dt_135) * 2.2d)))));
_ = J.Set(cam_137, N.pitch, ref S[497], J.Add(J.Get(cam_137, N.pitch, ref S[494]), (Val)((((0.32d - (J.N(J.Get(self, N.pitch, ref S[495])) * 0.4d)) - J.N(J.Get(cam_137, N.pitch, ref S[496]))) * Lib.Min(1d, (J.N(dt_135) * 1.5d))))));
}
Val f_153 = J.M(Lib.g_document, N.getElementById, ref S[498], "raybar-fill");
_ = J.Set(J.Get(f_153, N.style, ref S[502]), N.width, ref S[503], (J.S(J.M((Val)((J.Gn(self, N.stam, ref S[500]) * 100d)), N.toFixed, ref S[501], 1d)) + "%"));
_ = J.M(J.Get(J.Get(self, N.bar, ref S[504]), N.classList, ref S[505]), N.toggle, ref S[506], "lift", up_142);
_ = J.M(J.Get(J.Get(self, N.bar, ref S[507]), N.classList, ref S[508]), N.toggle, ref S[509], "low", ((J.Gn(self, N.stam, ref S[511]) < 0.25d) && !up_142));
return default(Val);
}
public static Val SkyRay_22_interact(Val self, Val pl_166) { if (((!J.T(J.M(self, N.waiting, ref S[512])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[513]), N.level, ref S[514]), (Val)("gale"))) || J.T(J.Get(self, N.riding, ref S[515])))) { return Val.Null;
}
if ((Lib.Hypot((J.Xn(pl_166, ref S[522]) - J.Xn(J.Get(self, N.rest, ref S[523]), ref S[524])), (J.Zn(pl_166, ref S[525]) - J.Zn(J.Get(self, N.rest, ref S[526]), ref S[527]))) > 4.5d)) { return Val.Null;
}
return J.O(L5, "<span class=\"btn x\">X</span> Climb onto the skyray", J.F0((_21) => J.M(self, N.meet, ref S[528])));
}
public static Val SkyRay_22_meet(Val self) { Val G_167 = default(Val);
G_167 = J.Get(self, N.G, ref S[529]);
_ = J.Set(J.Get(G_167, N.state, ref S[531]), N.ray, ref S[532], 1d);
_ = J.M(G_167, N.save, ref S[533]);
_ = J.M(J.Get(G_167, N.ui, ref S[534]), N.banner, ref S[535], "a friend of the wind", "Loft the skyray", string.Concat("Press ", M_ui.DPAD_DOWN_6, " to call Loft from anywhere"));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = Lib.setTimeout(J.F0((_23) => J.M(J.Get(G_167, N.ui, ref S[536]), N.hint, ref S[537], "Far to the west of Galecrest there's a beam of light over an old tower. The only way to get there is to fly.", 12d)), 6000d);
_ = J.Set(self, N.yaw, ref S[548], (Lib.Atan2((J.Xn(J.Get(J.Get(G_167, N.player, ref S[538]), N.pos, ref S[539]), ref S[540]) - J.Xn(J.Get(self, N.rest, ref S[541]), ref S[542])), (J.Zn(J.Get(J.Get(G_167, N.player, ref S[543]), N.pos, ref S[544]), ref S[545]) - J.Zn(J.Get(self, N.rest, ref S[546]), ref S[547]))) + Math.PI));
_ = J.Set(J.Get(G_167, N.player, ref S[551]), N.yaw, ref S[552], J.Get(self, N.yaw, ref S[550]));
_ = J.M(self, N.mount, ref S[553]);
return default(Val);
}
public static Val SkyRay_22_mapMark(Val self) { return (J.T(J.M(self, N.waiting, ref S[554])) ? J.Get(self, N.rest, ref S[555]) : Val.Null);
}
public static double ang_17(double a_23) => Lib.Atan2(Lib.Sin(a_23), Lib.Cos(a_23));
public static Val paint_18(Val g_24) { _ = J.M(g_24, N.computeVertexNormals, ref S[556]);
Val p_25 = J.Get(J.Get(g_24, N.attributes, ref S[557]), N.position, ref S[558]);
Val n_26 = J.Get(J.Get(g_24, N.attributes, ref S[559]), N.normal, ref S[560]);
Val c_27 = J.A();
Val A_28 = (Val)new Three.Color(2783400d);
Val B_29 = (Val)new Three.Color(14873332d);
Val D_30 = (Val)new Three.Color(1525870d);
Val S_31 = (Val)new Three.Color(9425124d);
Val x_32 = (Val)new Three.Color();
{ double i_33 = 0d;
for (; (i_33 < J.N(J.Get(p_25, N.count, ref S[562]))); i_33++) { { double u_34 = Lib.Min(1d, Lib.Max(0d, ((J.N(J.M(n_26, N.getY, ref S[563], i_33)) * 3d) + 0.9d)));
_ = J.M(J.M(x_32, N.copy, ref S[564], D_30), N.lerp, ref S[565], A_28, (0.5d + ((0.5d * Lib.Sin((J.N(J.M(p_25, N.getX, ref S[566], i_33)) * 1.7d))) * Lib.Cos((J.N(J.M(p_25, N.getZ, ref S[567], i_33)) * 1.3d)))));
double sp_35 = ((Lib.Sin(((J.N(J.M(p_25, N.getX, ref S[568], i_33)) * 7.3d) + 1d)) * Lib.Sin((J.N(J.M(p_25, N.getZ, ref S[569], i_33)) * 6.7d))) * Lib.Sin(((J.N(J.M(p_25, N.getX, ref S[570], i_33)) * 3d) - (J.N(J.M(p_25, N.getZ, ref S[571], i_33)) * 2.2d))));
if ((sp_35 > 0.42d)) { _ = J.M(x_32, N.lerp, ref S[572], S_31, Lib.Min(1d, ((sp_35 - 0.42d) * 5d)));
}
_ = J.M(x_32, N.lerp, ref S[573], B_29, (1d - u_34));
_ = J.M(c_27, N.push, ref S[574], J.Get(x_32, N.r, ref S[575]), J.Get(x_32, N.g, ref S[576]), J.Get(x_32, N.b, ref S[577]));
} } }
_ = J.M(g_24, N.setAttribute, ref S[578], "color", (Val)new Three.Float32BufferAttribute(c_27, 3d));
return g_24;
}
public static Val bodyGeo_19() { Val g_36 = (Val)new Three.SphereGeometry(1d, 48d, 32d);
Val p_37 = J.Get(J.Get(g_36, N.attributes, ref S[579]), N.position, ref S[580]);
{ double i_38 = 0d;
for (; (i_38 < J.N(J.Get(p_37, N.count, ref S[582]))); i_38++) { { double x_39 = J.N(J.M(p_37, N.getX, ref S[583], i_38));
double y_40 = J.N(J.M(p_37, N.getY, ref S[584], i_38));
double z_41 = J.N(J.M(p_37, N.getZ, ref S[585], i_38));
double t_42 = ((1d - z_41) / 2d);
double w_43 = ((0.98d * (1d - ((0.35d * t_42) * t_42))) * (1d + (0.1d * Lib.Max(0d, z_41))));
_ = J.M(p_37, N.setXYZ, ref S[586], i_38, (x_39 * w_43), ((y_40 * ((y_40 > 0d) ? 0.36d : 0.26d)) * (1d + (0.15d * Lib.Max(0d, z_41)))), (z_41 * ((z_41 > 0d) ? 1.32d : 1.5d)));
} } }
return paint_18(g_36);
}
public static Val wingGeo_20(Val sd_44) { double U_45 = 30d;
double V_46 = 24d;
Val pos_47 = J.A();
Val idx_48 = J.A();
{ double i_50 = 0d;
for (; (i_50 <= U_45); i_50++) { { double u_51 = (i_50 / U_45);
double zf_52 = ((0.98d - (0.25d * u_51)) - (1.25d * Math.Pow(u_51, 2.4d)));
double zb_53 = ((((-1.12d) + ((0.95d * Lib.Sin((Lib.Min(1d, (u_51 * 1.15d)) * 1.5708d))) * Math.Pow((1d - u_51), 0.35d))) - 0.02d) - (0d * u_51));
double tip_54 = Math.Pow(Lib.Min(1d, ((1d - u_51) * 7d)), 0.5d);
double mid_55 = (((zf_52 + zb_53) / 2d) - ((0.2d * u_51) * u_51));
double half_56 = (Lib.Max(0.02d, ((zf_52 - zb_53) / 2d)) * tip_54);
double th_57 = (((0.235d * Math.Pow((1d - u_51), 1.1d)) + 0.022d) * tip_54);
{ double j_58 = 0d;
for (; (j_58 < V_46); j_58++) { { double a_59 = ((j_58 / V_46) * 6.2832d);
_ = J.M(pos_47, N.push, ref S[587], ((J.N(sd_44) * 2.95d) * u_51), ((((Lib.Sin(a_59) * th_57) * (1d + (0.25d * Lib.Cos(a_59)))) + (0.16d * Lib.Sin((u_51 * 2.6d)))) - (0.1d * u_51)), (mid_55 + (Lib.Cos(a_59) * half_56)));
} } }
} } }
{ double i_60 = 0d;
for (; (i_60 < U_45); i_60++) { { { double j_61 = 0d;
for (; (j_61 < V_46); j_61++) { { double a_62 = ((i_60 * V_46) + j_61);
double b_63 = ((i_60 * V_46) + ((j_61 + 1d) % V_46));
double c_64 = (a_62 + V_46);
double d_65 = (b_63 + V_46);
if ((J.N(sd_44) > 0d)) { _ = J.M(idx_48, N.push, ref S[588], a_62, b_63, c_64, b_63, d_65, c_64);
} else { _ = J.M(idx_48, N.push, ref S[589], a_62, c_64, b_63, b_63, c_64, d_65);
}
} } }
} } }
Val g_49 = (Val)new Three.BufferGeometry();
_ = J.M(g_49, N.setAttribute, ref S[590], "position", (Val)new Three.Float32BufferAttribute(pos_47, 3d));
_ = J.M(g_49, N.setIndex, ref S[591], idx_48);
return paint_18(g_49);
}
public static Val buildRay_21() { Val g_66 = (Val)new Three.Group();
double top_67 = 2056074d;
double under_68 = 13626098d;
Val mat_69 = M_shaders.shiny_9(J.O(L6, top_67, 0.55d, true, 666176d, 0.6d));
Val pale_70 = M_shaders.shiny_9(J.O(L7, under_68, 0.7d, true));
Val glow_71 = (Val)new Three.MeshBasicMaterial(J.O(L8, (Val)new Three.Color(0.6d, 1.6d, 1.9d), false, false));
Val skin_72 = M_shaders.shiny_9(J.O(L9, 16777215d, true, 0.5d, 666176d, 0.45d));
Val body_73 = (Val)new Three.Mesh(bodyGeo_19(), skin_72);
_ = J.M(g_66, N.add, ref S[592], body_73);
Val wings_74 = J.A();
{ Arr t42 = (kept241 ??= J.It(J.A((-1d), 1d))); for (int it42 = 0; it42 < t42.n; it42++) { Val side_80 = t42.a[it42];
{ Val piv_81 = (Val)new Three.Group();
_ = J.M(J.Get(piv_81, N.position, ref S[593]), N.set, ref S[594], (J.N(side_80) * 0.7d), 0d, 0.1d);
_ = J.M(g_66, N.add, ref S[595], piv_81);
Val w_82 = (Val)new Three.Mesh(wingGeo_20(side_80), skin_72);
_ = J.M(J.Get(w_82, N.position, ref S[596]), N.set, ref S[597], ((-J.N(side_80)) * 0.25d), 0d, (-0.1d));
_ = J.M(piv_81, N.add, ref S[598], w_82);
{ Arr t43 = (kept242 ??= J.It(J.A(J.A(1.15d, 0.12d, 0.1d), J.A(1.75d, (-0.12d), 0.08d), J.A(0.8d, (-0.5d), 0.075d), J.A(2.25d, (-0.42d), 0.06d)))); for (int it43 = 0; it43 < t43.n; it43++) { Val x_84 = J.At(t43.a[it43], 0d);
Val z_85 = J.At(t43.a[it43], 1d);
Val r_86 = J.At(t43.a[it43], 2d);
{ Val d_87 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(r_86, 12d, 8d), glow_71);
_ = J.Set(J.Get(d_87, N.scale, ref S[600]), N.y, ref S[601], 0.4d);
_ = J.M(J.Get(d_87, N.position, ref S[602]), N.set, ref S[603], (J.N(side_80) * J.N(x_84)), (0.17d - (J.N(x_84) * 0.045d)), z_85);
_ = J.M(piv_81, N.add, ref S[604], d_87);
} } }
Val tip_83 = M_fx.glowSprite_24((Val)(8382207d), 1.2d, 0.7d);
_ = J.M(J.Get(tip_83, N.position, ref S[605]), N.set, ref S[606], (J.N(side_80) * 2.8d), 0.1d, (-0.45d));
_ = J.M(piv_81, N.add, ref S[607], tip_83);
_ = J.M(wings_74, N.push, ref S[608], piv_81);
} } }
{ Arr t45 = (kept243 ??= J.It(J.A((-1d), 1d))); for (int it45 = 0; it45 < t45.n; it45++) { Val side_88 = t45.a[it45];
{ Val f_89 = (Val)new Three.Mesh((Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(J.M(J.A(J.A(0.44d, 0.02d, 1d), J.A(0.52d, 0d, 1.45d), J.A(0.42d, (-0.06d), 1.82d), J.A(0.26d, (-0.12d), 1.92d)), N.map, ref S[609], J.F1((_30, p30_0) => { Val x_93 = J.At(p30_0, 0d);
Val y_94 = J.At(p30_0, 1d);
Val z_95 = J.At(p30_0, 2d);
return (Val)new Three.Vector3((J.N(side_88) * J.N(x_93)), y_94, z_95); }))), 18d, 0.095d, 12d), mat_69);
_ = J.M(g_66, N.add, ref S[610], f_89);
Val ft_90 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.095d, 12d, 8d), mat_69);
_ = J.M(J.Get(ft_90, N.position, ref S[611]), N.set, ref S[612], (J.N(side_88) * 0.26d), (-0.12d), 1.92d);
_ = J.M(g_66, N.add, ref S[613], ft_90);
Val e_91 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.15d, 18d, 12d), M_shaders.shiny_9(J.O(L10, 1053727d, 0.15d)));
_ = J.M(J.Get(e_91, N.position, ref S[614]), N.set, ref S[615], (J.N(side_88) * 0.66d), 0.12d, 1.02d);
_ = J.M(g_66, N.add, ref S[616], e_91);
Val s_92 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.045d, 10d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L11, 16777215d)));
_ = J.M(J.Get(s_92, N.position, ref S[617]), N.set, ref S[618], (J.N(side_88) * 0.735d), 0.2d, 1.11d);
_ = J.M(g_66, N.add, ref S[619], s_92);
} } }
Val tail_75 = (Val)new Three.Group();
_ = J.M(J.Get(tail_75, N.position, ref S[620]), N.set, ref S[621], 0d, 0d, (-1.35d));
_ = J.M(g_66, N.add, ref S[622], tail_75);
Val seg_76 = tail_75;
Val segs_77 = J.A();
{ double i_96 = 0d;
for (; (i_96 < 3d); i_96++) { { Val t_97 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(J.At(J.A(0.05d, 0.03d, 0.008d), i_96), J.At(J.A(0.09d, 0.05d, 0.03d), i_96), 1.1d, 10d), mat_69);
_ = J.Set(J.Get(t_97, N.rotation, ref S[624]), N.x, ref S[625], ((-Math.PI) / 2d));
_ = J.Set(J.Get(t_97, N.position, ref S[627]), N.z, ref S[628], (-0.55d));
Val j_98 = (Val)new Three.Group();
_ = J.M(j_98, N.add, ref S[629], t_97);
_ = J.M(seg_76, N.add, ref S[630], j_98);
if (J.T(i_96)) { _ = J.Set(J.Get(j_98, N.position, ref S[632]), N.z, ref S[633], (-1.05d));
}
_ = J.M(segs_77, N.push, ref S[634], j_98);
_ = (seg_76 = j_98);
} } }
Val tl_78 = M_fx.glowSprite_24((Val)(8382207d), 0.8d, 0.8d);
_ = J.Set(J.Get(tl_78, N.position, ref S[636]), N.z, ref S[637], (-1.2d));
_ = J.M(seg_76, N.add, ref S[638], tl_78);
Val saddle_79 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.42d, 0.48d, 0.14d, 10d), M_shaders.shiny_9(J.O(L10, 13146714d, 0.9d)));
_ = J.M(J.Get(saddle_79, N.position, ref S[639]), N.set, ref S[640], 0d, 0.3d, 0.05d);
_ = J.M(g_66, N.add, ref S[641], saddle_79);
_ = J.M(g_66, N.traverse, ref S[642], J.F1((_31, o_99) => { if (J.T(J.Get(o_99, N.isMesh, ref S[643]))) { _ = J.Set(o_99, N.castShadow, ref S[644], true);
}
return default(Val);
}));
_ = J.Set(J.Get(g_66, N.userData, ref S[646]), N.global, ref S[647], true);
_ = J.Set(J.Get(g_66, N.userData, ref S[649]), N.wings, ref S[650], wings_74);
_ = J.Set(J.Get(g_66, N.userData, ref S[652]), N.tail, ref S[653], segs_77);
return g_66;
}
}
}
