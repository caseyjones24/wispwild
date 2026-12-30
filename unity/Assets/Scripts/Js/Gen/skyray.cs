// Written by unity/tools/translate from src/skyray.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_skyray {
static readonly Site[] S = new Site[651];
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
static Arr kept228;
static Arr kept229;
static Arr kept230;
static Arr kept231;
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
_ = J.Set(self, N.rest, ref S[29], (Val)new Three.Vector3((J.Gn(gale_101, N.cx, ref S[25]) + (9d * J.N((J.T(out Val t2, J.Get(gale_101, N.S, ref S[26])) ? t2 : (Val)(1d))))), 0d, (J.Gn(gale_101, N.cz, ref S[27]) + (6d * J.N((J.T(out Val t3, J.Get(gale_101, N.S, ref S[28])) ? t3 : (Val)(1d)))))));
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
return (J.T(out Val t18, (J.T(out Val t19, (J.T(out Val t20, (J.T(out Val t21, (J.T(out Val t22, (J.T(out Val t23, (J.T(out Val t24, (J.T(out Val t25, J.Get(self, N.met, ref S[166])) ? (Val)(!J.T(J.Get(self, N.riding, ref S[167]))) : t25)) ? (Val)(!J.Eq(J.Get(self, N.mode, ref S[168]), (Val)("come"))) : t24)) ? (Val)((J.Gn(self, N.tired, ref S[170]) <= 0d)) : t23)) ? (Val)(J.Eq(J.Get(G_127, N.mode, ref S[171]), (Val)("play"))) : t22)) ? (Val)(!J.T(J.Get(G_127, N.cut, ref S[172]))) : t21)) ? (Val)(!J.T(J.Get(G_127, N.ferry, ref S[173]))) : t20)) ? (Val)(!J.T(J.Get(J.Get(G_127, N.voyage, ref S[174]), N.travel, ref S[175]))) : t19)) ? (Val)(!J.T(J.M(J.Get(G_127, N.ui, ref S[176]), N.dialogueActive, ref S[177]))) : t18);
}
public static Val SkyRay_22_call(Val self) { Val G_128 = J.Get(self, N.G, ref S[178]);
Val pl_129 = J.Get(G_128, N.player, ref S[179]);
if (!J.T(J.M(self, N.canCall, ref S[180]))) { if ((J.T(J.Get(self, N.met, ref S[181])) && (J.Gn(self, N.tired, ref S[183]) > 0d))) { _ = J.M(J.Get(G_128, N.ui, ref S[184]), N.hint, ref S[185], "Loft is resting. Call again in a moment.", 3d);
}
return default(Val);
}
_ = J.Set(self, N.yaw, ref S[187], J.Get(pl_129, N.yaw, ref S[186]));
_ = J.M(J.Get(self, N.from, ref S[188]), N.set, ref S[189], (J.Xn(J.Get(pl_129, N.pos, ref S[190]), ref S[191]) - (Lib.Sin(J.Gn(pl_129, N.yaw, ref S[192])) * 16d)), (J.Yn(J.Get(pl_129, N.pos, ref S[193]), ref S[194]) + 9d), (J.Zn(J.Get(pl_129, N.pos, ref S[195]), ref S[196]) - (Lib.Cos(J.Gn(pl_129, N.yaw, ref S[197])) * 16d)));
_ = J.Set(self, N.mode, ref S[198], "come");
_ = J.Set(self, N.t, ref S[199], 0d);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
return default(Val);
}
public static Val SkyRay_22_mount(Val self) { Val G_130 = J.Get(self, N.G, ref S[200]);
Val pl_131 = J.Get(G_130, N.player, ref S[201]);
_ = J.Set(self, N.mode, ref S[202], "ride");
_ = J.Set(self, N.riding, ref S[203], true);
_ = J.Set(self, N.t, ref S[204], 0d);
_ = J.Set(self, N.yaw, ref S[206], J.Get(pl_131, N.yaw, ref S[205]));
_ = J.Set(self, N.pitch, ref S[207], 0.25d);
_ = J.Set(self, N.sp, ref S[208], (BASE_12 * 0.8d));
_ = J.Set(self, N.vy, ref S[210], (J.T(J.Get(pl_131, N.grounded, ref S[209])) ? 7d : 2d));
_ = J.Set(self, N.boost, ref S[211], 0d);
_ = J.Set(self, N.stam, ref S[213], Lib.Max(J.Gn(self, N.stam, ref S[212]), 0.6d));
_ = J.Set(pl_131, N.grounded, ref S[214], false);
_ = J.Set(pl_131, N.standingOn, ref S[215], Val.Null);
_ = J.Set(pl_131, N.gliding, ref S[216], false);
_ = J.M(J.Get(pl_131, N.vel, ref S[217]), N.set, ref S[218], 0d, 0d, 0d);
_ = J.M(J.Get(self, N.pos, ref S[219]), N.copy, ref S[220], J.Get(pl_131, N.pos, ref S[221]));
_ = J.M(J.Get(J.Get(self, N.bar, ref S[222]), N.classList, ref S[223]), N.remove, ref S[224], "hidden");
_ = M_fx.burst_22(J.M(v3_16, N.copy, ref S[225], J.Get(pl_131, N.pos, ref S[226])), J.O(L2, 30d, 8382207d, 6d, 0.6d, 0.4d));
_ = M_input.rumble_8(0.3d, 0.5d, 160d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(G_130, N.hintOnce, ref S[227], "rayride", "Riding Loft: <span class=\"btn\">LS</span> steer, push forward to dive and pull back to climb &nbsp; <span class=\"btn a\">A</span> flap &nbsp; <span class=\"btn b\">B</span> jump off. Loft tires as it flies: rising air from vents and fires gives its strength back.", 14d);
return default(Val);
}
public static Val SkyRay_22_dismount(Val self, Val p15_0) { Val jump_132 = J.Def(p15_0) ? p15_0 : (Val)(true);
Val G_133 = J.Get(self, N.G, ref S[228]);
Val pl_134 = J.Get(G_133, N.player, ref S[229]);
if (!J.T(J.Get(self, N.riding, ref S[230]))) { return default(Val);
}
_ = J.Set(self, N.riding, ref S[231], false);
_ = J.Set(self, N.mode, ref S[232], "leave");
_ = J.Set(self, N.t, ref S[233], 0d);
_ = J.M(J.Get(J.Get(self, N.bar, ref S[234]), N.classList, ref S[235]), N.add, ref S[236], "hidden");
if (J.T(jump_132)) { _ = J.M(J.Get(pl_134, N.vel, ref S[237]), N.set, ref S[238], ((Lib.Sin(J.Gn(self, N.yaw, ref S[239])) * J.N(J.Get(self, N.sp, ref S[240]))) * 0.45d), 8d, ((Lib.Cos(J.Gn(self, N.yaw, ref S[241])) * J.N(J.Get(self, N.sp, ref S[242]))) * 0.45d));
_ = J.Set(pl_134, N.launched, ref S[243], true);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
_ = J.Set(pl_134, N.grounded, ref S[244], false);
if ((J.Gn(self, N.stam, ref S[246]) < 0.05d)) { _ = J.Set(self, N.tired, ref S[247], 6d);
}
return default(Val);
}
public static Val SkyRay_22_drop(Val self) { if (J.T(J.Get(self, N.riding, ref S[248]))) { _ = J.M(self, N.dismount, ref S[249], false);
_ = J.Set(J.Get(self, N.obj, ref S[251]), N.visible, ref S[252], false);
_ = J.Set(self, N.mode, ref S[253], "away");
}
return default(Val);
}
public static Val SkyRay_22_ride(Val self, Val dt_135, Val input_136, Val cam_137) { Val p_141 = default(Val);
Val G_138 = J.Get(self, N.G, ref S[254]);
Val pl_139 = J.Get(G_138, N.player, ref S[255]);
Val s_140 = self;
p_141 = J.Get(self, N.pos, ref S[256]);
if ((J.T(J.Get(J.Get(input_136, N.pressed, ref S[257]), N.dodge, ref S[258])) || J.T(J.Get(J.Get(input_136, N.pressed, ref S[259]), N.back, ref S[260])))) { _ = J.M(self, N.dismount, ref S[261], true);
return default(Val);
}
bool up_142 = (J.N(J.Get(pl_139, N.lift, ref S[263])) > 0d);
_ = J.Set(pl_139, N.lift, ref S[264], 0d);
{ Arr t27 = J.It(J.Get(G_138, N.vents, ref S[265])); for (int it27 = 0; it27 < t27.n; it27++) { Val v_154 = t27.a[it27];
{ if ((((J.T(J.Get(v_154, N.on, ref S[266])) && (Lib.Hypot((J.Xn(p_141, ref S[273]) - J.Xn(J.Get(v_154, N.pos, ref S[274]), ref S[275])), (J.Zn(p_141, ref S[276]) - J.Zn(J.Get(v_154, N.pos, ref S[277]), ref S[278]))) < 4d)) && (J.Yn(p_141, ref S[282]) > (J.Yn(J.Get(v_154, N.pos, ref S[283]), ref S[284]) - 2d))) && (J.Yn(p_141, ref S[289]) < J.N(J.Add(J.Add(J.Y(J.Get(v_154, N.pos, ref S[290]), ref S[291]), J.Get(v_154, N.h, ref S[292])), (Val)(14d)))))) { _ = (up_142 = true);
break;
}
} } }
if (!up_142) { { Arr t28 = J.It(J.Get(G_138, N.allLamps, ref S[293])); for (int it28 = 0; it28 < t28.n; it28++) { Val l_155 = t28.a[it28];
{ if (((((J.T(J.Get(l_155, N.lit, ref S[294])) && J.T(J.Get(l_155, N.pos, ref S[295]))) && (Lib.Hypot((J.Xn(p_141, ref S[302]) - J.Xn(J.Get(l_155, N.pos, ref S[303]), ref S[304])), (J.Zn(p_141, ref S[305]) - J.Zn(J.Get(l_155, N.pos, ref S[306]), ref S[307]))) < 4.5d)) && (J.Yn(p_141, ref S[311]) > J.Yn(J.Get(l_155, N.pos, ref S[312]), ref S[313]))) && (J.Yn(p_141, ref S[317]) < (J.Yn(J.Get(l_155, N.pos, ref S[318]), ref S[319]) + 26d)))) { _ = (up_142 = true);
break;
}
} } }
}
_ = J.Set(self, N.lifting, ref S[320], up_142);
double turn_143 = (-J.Gn(input_136, N.moveX, ref S[321]));
double want_144 = (Lib.Max((-1d), Lib.Min(1d, J.Gn(input_136, N.moveY, ref S[322]))) * 0.55d);
_ = J.Set(self, N.yaw, ref S[324], (J.Gn(self, N.yaw, ref S[323]) + ((turn_143 * 1.75d) * J.N(dt_135))));
_ = J.Set(self, N.roll, ref S[327], J.Add(J.Get(self, N.roll, ref S[325]), (Val)((((turn_143 * 0.55d) - J.N(J.Get(self, N.roll, ref S[326]))) * Lib.Min(1d, (J.N(dt_135) * 4d))))));
double tp_145 = ((J.Gn(self, N.stam, ref S[329]) > 0d) ? want_144 : Lib.Min(want_144, (-0.28d)));
if ((J.Yn(p_141, ref S[331]) > CEIL_15)) { _ = (tp_145 = Lib.Min(tp_145, (-0.1d)));
}
_ = J.Set(self, N.pitch, ref S[334], J.Add(J.Get(self, N.pitch, ref S[332]), (Val)(((tp_145 - J.N(J.Get(self, N.pitch, ref S[333]))) * Lib.Min(1d, (J.N(dt_135) * 3d))))));
if (!J.T(J.Get(J.Get(G_138, N.state, ref S[335]), N.heart5, ref S[336]))) { { Arr t29 = J.It(J.Get(self, N.hush, ref S[337])); for (int it29 = 0; it29 < t29.n; it29++) { Val i_156 = t29.a[it29];
{ double dx_157 = (J.Xn(p_141, ref S[338]) - J.Gn(i_156, N.cx, ref S[339]));
double dz_158 = (J.Zn(p_141, ref S[340]) - J.Gn(i_156, N.cz, ref S[341]));
double d_159 = Lib.Hypot(dx_157, dz_158);
double r_160 = ((J.N(J.Get(i_156, N.R, ref S[342])) * J.N((J.T(out Val t30, J.Get(i_156, N.S, ref S[343])) ? t30 : (Val)(1d)))) + 28d);
if ((d_159 < r_160)) { double away_161 = Lib.Atan2(dx_157, dz_158);
_ = J.Set(self, N.yaw, ref S[346], (J.Gn(self, N.yaw, ref S[344]) + (ang_17((away_161 - J.Gn(self, N.yaw, ref S[345]))) * Lib.Min(1d, (J.N(dt_135) * 3d)))));
_ = J.Set(p_141, N.x, ref S[348], (J.Gn(i_156, N.cx, ref S[347]) + ((dx_157 / d_159) * r_160)));
_ = J.Set(p_141, N.z, ref S[350], (J.Gn(i_156, N.cz, ref S[349]) + ((dz_158 / d_159) * r_160)));
_ = J.M(G_138, N.hintOnce, ref S[351], "rayhush", "Loft won't go near Hushpeak. Something up there scares it.", 6d);
}
} } }
}
if (up_142) { _ = J.Set(self, N.stam, ref S[353], Lib.Min(1d, (J.Gn(self, N.stam, ref S[352]) + (J.N(dt_135) * 0.55d))));
_ = J.Set(self, N.vy, ref S[356], J.Add(J.Get(self, N.vy, ref S[354]), (Val)(((11d - J.N(J.Get(self, N.vy, ref S[355]))) * Lib.Min(1d, (J.N(dt_135) * 2.5d))))));
if ((Lib.Random() < 0.5d)) { _ = M_fx.spawn_19(J.M(v3_16, N.set, ref S[357], (J.Xn(p_141, ref S[358]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_141, ref S[359]) - 1d), (J.Zn(p_141, ref S[360]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L0, 0d, 6d, 0d), J.O(L1, 16773312d, 0.6d, 0.25d));
}
} else { _ = J.Set(self, N.stam, ref S[365], Lib.Max(0d, (J.Gn(self, N.stam, ref S[361]) - ((J.N(dt_135) / (STAMINA_SECS_11 * (J.T((J.NN(out Val t31, J.Get(G_138, N.charms, ref S[362])) ? J.M(t31, N.on, ref S[363], "pearl") : default(Val))) ? 2d : 1d))) * (1d + (Lib.Max(0d, J.N(J.Get(self, N.pitch, ref S[364]))) * 1.6d))))));
}
if (J.T(J.Get(J.Get(input_136, N.pressed, ref S[366]), N.jump, ref S[367]))) { if ((J.Gn(self, N.stam, ref S[369]) > 0.1d)) { _ = J.Set(self, N.vy, ref S[371], (Lib.Max(J.N(J.Get(self, N.vy, ref S[370])), 0d) + 7d));
_ = J.Set(self, N.stam, ref S[373], (J.Gn(self, N.stam, ref S[372]) - 0.1d));
_ = J.Set(self, N.flapT, ref S[375], (J.Gn(self, N.flapT, ref S[374]) + 2d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.2d, 0.3d, 80d);
_ = M_fx.burst_22(J.M(v3_16, N.set, ref S[376], J.X(p_141, ref S[377]), (J.Yn(p_141, ref S[378]) - 0.4d), J.Z(p_141, ref S[379])), J.O(L3, 14d, 13629183d, 4d, 0.4d, 0.35d, true));
} else { _ = M_audio.sfx_20((Val)("ui"), default(Val));
}
}
_ = J.Set(self, N.sp, ref S[383], J.Add(J.Get(self, N.sp, ref S[380]), (Val)(((((-Lib.Sin(J.N(J.Get(self, N.pitch, ref S[381])))) * 16d) + ((BASE_12 - J.N(J.Get(self, N.sp, ref S[382]))) * 0.45d)) * J.N(dt_135)))));
_ = J.Set(self, N.boost, ref S[385], Lib.Max(0d, (J.N(J.Get(self, N.boost, ref S[384])) - (J.N(dt_135) * 7d))));
_ = J.Set(self, N.sp, ref S[387], Lib.Max(MINSP_14, Lib.Min(MAXSP_13, J.N(J.Get(self, N.sp, ref S[386])))));
Val spd_146 = J.Add(J.Get(self, N.sp, ref S[388]), J.Get(self, N.boost, ref S[389]));
_ = J.Set(self, N.vy, ref S[392], J.Add(J.Get(self, N.vy, ref S[390]), (Val)(((0d - J.N(J.Get(self, N.vy, ref S[391]))) * Lib.Min(1d, (J.N(dt_135) * (up_142 ? 0.3d : 1.2d)))))));
if (((J.Gn(self, N.stam, ref S[394]) <= 0d) && !up_142)) { _ = J.Set(self, N.vy, ref S[396], Lib.Min(J.N(J.Get(self, N.vy, ref S[395])), (-2.5d)));
}
double cp_147 = Lib.Cos(J.N(J.Get(self, N.pitch, ref S[397])));
double vx_148 = ((Lib.Sin(J.Gn(self, N.yaw, ref S[398])) * cp_147) * J.N(spd_146));
double vz_149 = ((Lib.Cos(J.Gn(self, N.yaw, ref S[399])) * cp_147) * J.N(spd_146));
Val vyy_150 = J.Add((Val)((Lib.Sin(J.N(J.Get(self, N.pitch, ref S[400]))) * J.N(spd_146))), J.Get(self, N.vy, ref S[401]));
_ = J.Set(p_141, N.x, ref S[403], (J.Xn(p_141, ref S[402]) + (vx_148 * J.N(dt_135))));
_ = J.Set(p_141, N.z, ref S[405], (J.Zn(p_141, ref S[404]) + (vz_149 * J.N(dt_135))));
_ = J.Set(p_141, N.y, ref S[407], (J.Yn(p_141, ref S[406]) + (J.N(vyy_150) * J.N(dt_135))));
Val gy_151 = Lib.Math_maxN(J.A0().Add(M_world.groundAt_144(J.Xn(p_141, ref S[408]), J.Zn(p_141, ref S[409]), (J.Yn(p_141, ref S[410]) + 1.5d))).AddAll(J.M(J.M(J.Get(G_138, N.platforms, ref S[411]), N.filter, ref S[412], J.F1((_18, q_162) => (J.T(out Val t32, (J.T(out Val t33, J.Get(q_162, N.solid, ref S[413])) ? (Val)((Lib.Hypot((J.Xn(p_141, ref S[419]) - J.Xn(q_162, ref S[420])), (J.Zn(p_141, ref S[421]) - J.Zn(q_162, ref S[422]))) < J.Gn(q_162, N.r, ref S[423]))) : t33)) ? (Val)((J.N(J.Get(q_162, N.top, ref S[426])) <= (J.Yn(p_141, ref S[427]) + 1.5d))) : t32))), N.map, ref S[428], J.F1((_19, q_163) => J.Get(q_163, N.top, ref S[429])))));
if ((J.Yn(p_141, ref S[431]) < J.N(J.Add(gy_151, (Val)(0.9d))))) { if ((((J.N(vyy_150) < 0.5d) && (J.N(spd_146) < 22d)) || (J.Gn(self, N.stam, ref S[433]) <= 0d))) { _ = J.Set(p_141, N.y, ref S[434], gy_151);
_ = J.M(J.Get(pl_139, N.pos, ref S[435]), N.copy, ref S[436], p_141);
_ = J.M(self, N.dismount, ref S[437], false);
_ = J.M(J.Get(pl_139, N.vel, ref S[438]), N.set, ref S[439], (vx_148 * 0.2d), 0d, (vz_149 * 0.2d));
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = M_fx.burst_22(J.M(v3_16, N.set, ref S[440], J.X(p_141, ref S[441]), J.Add(gy_151, (Val)(0.1d)), J.Z(p_141, ref S[442])), J.O(L3, 16d, 15985360d, 3d, 0.5d, 0.4d, true));
return default(Val);
}
_ = J.Set(p_141, N.y, ref S[443], J.Add(gy_151, (Val)(0.9d)));
_ = J.Set(self, N.pitch, ref S[445], Lib.Max(J.N(J.Get(self, N.pitch, ref S[444])), 0.1d));
_ = J.Set(self, N.vy, ref S[447], Lib.Max(J.N(J.Get(self, N.vy, ref S[446])), 1d));
}
if ((J.Yn(p_141, ref S[449]) < (-28d))) { _ = J.M(self, N.dismount, ref S[450], false);
return default(Val);
}
Val o_152 = J.Get(self, N.obj, ref S[451]);
_ = J.Set(o_152, N.visible, ref S[452], true);
_ = J.M(J.Get(o_152, N.position, ref S[453]), N.set, ref S[454], J.X(p_141, ref S[455]), (J.Yn(p_141, ref S[456]) - 0.42d), J.Z(p_141, ref S[457]));
_ = J.M(J.Get(o_152, N.rotation, ref S[458]), N.set, ref S[459], 0d, 0d, 0d);
_ = J.M(o_152, N.rotateY, ref S[460], J.Get(self, N.yaw, ref S[461]));
_ = J.M(o_152, N.rotateX, ref S[462], ((-J.N(J.Get(self, N.pitch, ref S[463]))) * 0.8d));
_ = J.M(o_152, N.rotateZ, ref S[464], (-J.N(J.Get(self, N.roll, ref S[465]))));
_ = J.M(self, N.flap, ref S[466], dt_135, (up_142 ? 0.6d : ((J.N(J.Get(self, N.pitch, ref S[468])) > 0.15d) ? 1.6d : 0.7d)));
_ = J.M(J.Get(pl_139, N.pos, ref S[469]), N.copy, ref S[470], p_141);
_ = J.M(J.Get(pl_139, N.vel, ref S[471]), N.set, ref S[472], vx_148, vyy_150, vz_149);
_ = J.Set(pl_139, N.yaw, ref S[474], J.Get(self, N.yaw, ref S[473]));
_ = J.Set(pl_139, N.grounded, ref S[475], false);
_ = J.M(pl_139, N.ridePose, ref S[476], dt_135, G_138, J.Get(self, N.roll, ref S[477]), J.Get(self, N.pitch, ref S[478]));
if ((Lib.Random() < 0.35d)) { { Arr t34 = (kept228 ??= J.It(J.A((-1d), 1d))); for (int it34 = 0; it34 < t34.n; it34++) { Val sd_164 = t34.a[it34];
{ _ = M_fx.spawn_19(J.M(v3_16, N.set, ref S[479], (J.Xn(p_141, ref S[480]) + ((Lib.Cos(J.Gn(self, N.yaw, ref S[481])) * 2.7d) * J.N(sd_164))), (J.Yn(p_141, ref S[482]) - 0.4d), (J.Zn(p_141, ref S[483]) - ((Lib.Sin(J.Gn(self, N.yaw, ref S[484])) * 2.7d) * J.N(sd_164)))), J.O(L0, ((-vx_148) * 0.1d), 0d, ((-vz_149) * 0.1d)), J.O(L4, 8382207d, 0.5d, 0.22d, 1d));
} } }
}
if ((J.T(cam_137) && (J.N(J.Get(cam_137, N.idle, ref S[486])) > 0.35d))) { double d_165 = ang_17(((J.Gn(self, N.yaw, ref S[487]) - Math.PI) - J.Gn(cam_137, N.yaw, ref S[488])));
_ = J.Set(cam_137, N.yaw, ref S[490], (J.Gn(cam_137, N.yaw, ref S[489]) + (d_165 * Lib.Min(1d, (J.N(dt_135) * 2.2d)))));
_ = J.Set(cam_137, N.pitch, ref S[494], J.Add(J.Get(cam_137, N.pitch, ref S[491]), (Val)((((0.32d - (J.N(J.Get(self, N.pitch, ref S[492])) * 0.4d)) - J.N(J.Get(cam_137, N.pitch, ref S[493]))) * Lib.Min(1d, (J.N(dt_135) * 1.5d))))));
}
Val f_153 = J.M(Lib.g_document, N.getElementById, ref S[495], "raybar-fill");
_ = J.Set(J.Get(f_153, N.style, ref S[499]), N.width, ref S[500], (J.S(J.M((Val)((J.Gn(self, N.stam, ref S[497]) * 100d)), N.toFixed, ref S[498], 1d)) + "%"));
_ = J.M(J.Get(J.Get(self, N.bar, ref S[501]), N.classList, ref S[502]), N.toggle, ref S[503], "lift", up_142);
_ = J.M(J.Get(J.Get(self, N.bar, ref S[504]), N.classList, ref S[505]), N.toggle, ref S[506], "low", ((J.Gn(self, N.stam, ref S[508]) < 0.25d) && !up_142));
return default(Val);
}
public static Val SkyRay_22_interact(Val self, Val pl_166) { if (((!J.T(J.M(self, N.waiting, ref S[509])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[510]), N.level, ref S[511]), (Val)("gale"))) || J.T(J.Get(self, N.riding, ref S[512])))) { return Val.Null;
}
if ((Lib.Hypot((J.Xn(pl_166, ref S[519]) - J.Xn(J.Get(self, N.rest, ref S[520]), ref S[521])), (J.Zn(pl_166, ref S[522]) - J.Zn(J.Get(self, N.rest, ref S[523]), ref S[524]))) > 4.5d)) { return Val.Null;
}
return J.O(L5, "<span class=\"btn x\">X</span> Climb onto the skyray", J.F0((_21) => J.M(self, N.meet, ref S[525])));
}
public static Val SkyRay_22_meet(Val self) { Val G_167 = default(Val);
G_167 = J.Get(self, N.G, ref S[526]);
_ = J.Set(J.Get(G_167, N.state, ref S[528]), N.ray, ref S[529], 1d);
_ = J.M(G_167, N.save, ref S[530]);
_ = J.M(J.Get(G_167, N.ui, ref S[531]), N.banner, ref S[532], "a friend of the wind", "Loft the skyray", string.Concat("Press ", M_ui.DPAD_DOWN_6, " to call Loft from anywhere"));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = Lib.setTimeout(J.F0((_23) => J.M(J.Get(G_167, N.ui, ref S[533]), N.hint, ref S[534], "Far to the west of Galecrest there's a beam of light over an old tower. The only way to get there is to fly.", 12d)), 6000d);
_ = J.Set(self, N.yaw, ref S[545], (Lib.Atan2((J.Xn(J.Get(J.Get(G_167, N.player, ref S[535]), N.pos, ref S[536]), ref S[537]) - J.Xn(J.Get(self, N.rest, ref S[538]), ref S[539])), (J.Zn(J.Get(J.Get(G_167, N.player, ref S[540]), N.pos, ref S[541]), ref S[542]) - J.Zn(J.Get(self, N.rest, ref S[543]), ref S[544]))) + Math.PI));
_ = J.Set(J.Get(G_167, N.player, ref S[548]), N.yaw, ref S[549], J.Get(self, N.yaw, ref S[547]));
_ = J.M(self, N.mount, ref S[550]);
return default(Val);
}
public static Val SkyRay_22_mapMark(Val self) { return (J.T(J.M(self, N.waiting, ref S[551])) ? J.Get(self, N.rest, ref S[552]) : Val.Null);
}
public static double ang_17(double a_23) => Lib.Atan2(Lib.Sin(a_23), Lib.Cos(a_23));
public static Val paint_18(Val g_24) { _ = J.M(g_24, N.computeVertexNormals, ref S[553]);
Val p_25 = J.Get(J.Get(g_24, N.attributes, ref S[554]), N.position, ref S[555]);
Val n_26 = J.Get(J.Get(g_24, N.attributes, ref S[556]), N.normal, ref S[557]);
Val c_27 = J.A();
Val A_28 = (Val)new Three.Color(2783400d);
Val B_29 = (Val)new Three.Color(14873332d);
Val D_30 = (Val)new Three.Color(1525870d);
Val S_31 = (Val)new Three.Color(9425124d);
Val x_32 = (Val)new Three.Color();
{ double i_33 = 0d;
for (; (i_33 < J.N(J.Get(p_25, N.count, ref S[559]))); i_33++) { { double u_34 = Lib.Min(1d, Lib.Max(0d, ((J.N(J.M(n_26, N.getY, ref S[560], i_33)) * 3d) + 0.9d)));
_ = J.M(J.M(x_32, N.copy, ref S[561], D_30), N.lerp, ref S[562], A_28, (0.5d + ((0.5d * Lib.Sin((J.N(J.M(p_25, N.getX, ref S[563], i_33)) * 1.7d))) * Lib.Cos((J.N(J.M(p_25, N.getZ, ref S[564], i_33)) * 1.3d)))));
double sp_35 = ((Lib.Sin(((J.N(J.M(p_25, N.getX, ref S[565], i_33)) * 7.3d) + 1d)) * Lib.Sin((J.N(J.M(p_25, N.getZ, ref S[566], i_33)) * 6.7d))) * Lib.Sin(((J.N(J.M(p_25, N.getX, ref S[567], i_33)) * 3d) - (J.N(J.M(p_25, N.getZ, ref S[568], i_33)) * 2.2d))));
if ((sp_35 > 0.42d)) { _ = J.M(x_32, N.lerp, ref S[569], S_31, Lib.Min(1d, ((sp_35 - 0.42d) * 5d)));
}
_ = J.M(x_32, N.lerp, ref S[570], B_29, (1d - u_34));
_ = J.M(c_27, N.push, ref S[571], J.Get(x_32, N.r, ref S[572]), J.Get(x_32, N.g, ref S[573]), J.Get(x_32, N.b, ref S[574]));
} } }
_ = J.M(g_24, N.setAttribute, ref S[575], "color", (Val)new Three.Float32BufferAttribute(c_27, 3d));
return g_24;
}
public static Val bodyGeo_19() { Val g_36 = (Val)new Three.SphereGeometry(1d, 48d, 32d);
Val p_37 = J.Get(J.Get(g_36, N.attributes, ref S[576]), N.position, ref S[577]);
{ double i_38 = 0d;
for (; (i_38 < J.N(J.Get(p_37, N.count, ref S[579]))); i_38++) { { double x_39 = J.N(J.M(p_37, N.getX, ref S[580], i_38));
double y_40 = J.N(J.M(p_37, N.getY, ref S[581], i_38));
double z_41 = J.N(J.M(p_37, N.getZ, ref S[582], i_38));
double t_42 = ((1d - z_41) / 2d);
double w_43 = ((0.98d * (1d - ((0.35d * t_42) * t_42))) * (1d + (0.1d * Lib.Max(0d, z_41))));
_ = J.M(p_37, N.setXYZ, ref S[583], i_38, (x_39 * w_43), ((y_40 * ((y_40 > 0d) ? 0.36d : 0.26d)) * (1d + (0.15d * Lib.Max(0d, z_41)))), (z_41 * ((z_41 > 0d) ? 1.32d : 1.5d)));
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
_ = J.M(pos_47, N.push, ref S[584], ((J.N(sd_44) * 2.95d) * u_51), ((((Lib.Sin(a_59) * th_57) * (1d + (0.25d * Lib.Cos(a_59)))) + (0.16d * Lib.Sin((u_51 * 2.6d)))) - (0.1d * u_51)), (mid_55 + (Lib.Cos(a_59) * half_56)));
} } }
} } }
{ double i_60 = 0d;
for (; (i_60 < U_45); i_60++) { { { double j_61 = 0d;
for (; (j_61 < V_46); j_61++) { { double a_62 = ((i_60 * V_46) + j_61);
double b_63 = ((i_60 * V_46) + ((j_61 + 1d) % V_46));
double c_64 = (a_62 + V_46);
double d_65 = (b_63 + V_46);
if ((J.N(sd_44) > 0d)) { _ = J.M(idx_48, N.push, ref S[585], a_62, b_63, c_64, b_63, d_65, c_64);
} else { _ = J.M(idx_48, N.push, ref S[586], a_62, c_64, b_63, b_63, c_64, d_65);
}
} } }
} } }
Val g_49 = (Val)new Three.BufferGeometry();
_ = J.M(g_49, N.setAttribute, ref S[587], "position", (Val)new Three.Float32BufferAttribute(pos_47, 3d));
_ = J.M(g_49, N.setIndex, ref S[588], idx_48);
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
_ = J.M(g_66, N.add, ref S[589], body_73);
Val wings_74 = J.A();
{ Arr t39 = (kept229 ??= J.It(J.A((-1d), 1d))); for (int it39 = 0; it39 < t39.n; it39++) { Val side_80 = t39.a[it39];
{ Val piv_81 = (Val)new Three.Group();
_ = J.M(J.Get(piv_81, N.position, ref S[590]), N.set, ref S[591], (J.N(side_80) * 0.7d), 0d, 0.1d);
_ = J.M(g_66, N.add, ref S[592], piv_81);
Val w_82 = (Val)new Three.Mesh(wingGeo_20(side_80), skin_72);
_ = J.M(J.Get(w_82, N.position, ref S[593]), N.set, ref S[594], ((-J.N(side_80)) * 0.25d), 0d, (-0.1d));
_ = J.M(piv_81, N.add, ref S[595], w_82);
{ Arr t40 = (kept230 ??= J.It(J.A(J.A(1.15d, 0.12d, 0.1d), J.A(1.75d, (-0.12d), 0.08d), J.A(0.8d, (-0.5d), 0.075d), J.A(2.25d, (-0.42d), 0.06d)))); for (int it40 = 0; it40 < t40.n; it40++) { Val x_84 = J.At(t40.a[it40], 0d);
Val z_85 = J.At(t40.a[it40], 1d);
Val r_86 = J.At(t40.a[it40], 2d);
{ Val d_87 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(r_86, 12d, 8d), glow_71);
_ = J.Set(J.Get(d_87, N.scale, ref S[597]), N.y, ref S[598], 0.4d);
_ = J.M(J.Get(d_87, N.position, ref S[599]), N.set, ref S[600], (J.N(side_80) * J.N(x_84)), (0.17d - (J.N(x_84) * 0.045d)), z_85);
_ = J.M(piv_81, N.add, ref S[601], d_87);
} } }
Val tip_83 = M_fx.glowSprite_24((Val)(8382207d), 1.2d, 0.7d);
_ = J.M(J.Get(tip_83, N.position, ref S[602]), N.set, ref S[603], (J.N(side_80) * 2.8d), 0.1d, (-0.45d));
_ = J.M(piv_81, N.add, ref S[604], tip_83);
_ = J.M(wings_74, N.push, ref S[605], piv_81);
} } }
{ Arr t42 = (kept231 ??= J.It(J.A((-1d), 1d))); for (int it42 = 0; it42 < t42.n; it42++) { Val side_88 = t42.a[it42];
{ Val f_89 = (Val)new Three.Mesh((Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(J.M(J.A(J.A(0.44d, 0.02d, 1d), J.A(0.52d, 0d, 1.45d), J.A(0.42d, (-0.06d), 1.82d), J.A(0.26d, (-0.12d), 1.92d)), N.map, ref S[606], J.F1((_30, p30_0) => { Val x_93 = J.At(p30_0, 0d);
Val y_94 = J.At(p30_0, 1d);
Val z_95 = J.At(p30_0, 2d);
return (Val)new Three.Vector3((J.N(side_88) * J.N(x_93)), y_94, z_95); }))), 18d, 0.095d, 12d), mat_69);
_ = J.M(g_66, N.add, ref S[607], f_89);
Val ft_90 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.095d, 12d, 8d), mat_69);
_ = J.M(J.Get(ft_90, N.position, ref S[608]), N.set, ref S[609], (J.N(side_88) * 0.26d), (-0.12d), 1.92d);
_ = J.M(g_66, N.add, ref S[610], ft_90);
Val e_91 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.15d, 18d, 12d), M_shaders.shiny_9(J.O(L10, 1053727d, 0.15d)));
_ = J.M(J.Get(e_91, N.position, ref S[611]), N.set, ref S[612], (J.N(side_88) * 0.66d), 0.12d, 1.02d);
_ = J.M(g_66, N.add, ref S[613], e_91);
Val s_92 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.045d, 10d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L11, 16777215d)));
_ = J.M(J.Get(s_92, N.position, ref S[614]), N.set, ref S[615], (J.N(side_88) * 0.735d), 0.2d, 1.11d);
_ = J.M(g_66, N.add, ref S[616], s_92);
} } }
Val tail_75 = (Val)new Three.Group();
_ = J.M(J.Get(tail_75, N.position, ref S[617]), N.set, ref S[618], 0d, 0d, (-1.35d));
_ = J.M(g_66, N.add, ref S[619], tail_75);
Val seg_76 = tail_75;
Val segs_77 = J.A();
{ double i_96 = 0d;
for (; (i_96 < 3d); i_96++) { { Val t_97 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(J.At(J.A(0.05d, 0.03d, 0.008d), i_96), J.At(J.A(0.09d, 0.05d, 0.03d), i_96), 1.1d, 10d), mat_69);
_ = J.Set(J.Get(t_97, N.rotation, ref S[621]), N.x, ref S[622], ((-Math.PI) / 2d));
_ = J.Set(J.Get(t_97, N.position, ref S[624]), N.z, ref S[625], (-0.55d));
Val j_98 = (Val)new Three.Group();
_ = J.M(j_98, N.add, ref S[626], t_97);
_ = J.M(seg_76, N.add, ref S[627], j_98);
if (J.T(i_96)) { _ = J.Set(J.Get(j_98, N.position, ref S[629]), N.z, ref S[630], (-1.05d));
}
_ = J.M(segs_77, N.push, ref S[631], j_98);
_ = (seg_76 = j_98);
} } }
Val tl_78 = M_fx.glowSprite_24((Val)(8382207d), 0.8d, 0.8d);
_ = J.Set(J.Get(tl_78, N.position, ref S[633]), N.z, ref S[634], (-1.2d));
_ = J.M(seg_76, N.add, ref S[635], tl_78);
Val saddle_79 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.42d, 0.48d, 0.14d, 10d), M_shaders.shiny_9(J.O(L10, 13146714d, 0.9d)));
_ = J.M(J.Get(saddle_79, N.position, ref S[636]), N.set, ref S[637], 0d, 0.3d, 0.05d);
_ = J.M(g_66, N.add, ref S[638], saddle_79);
_ = J.M(g_66, N.traverse, ref S[639], J.F1((_31, o_99) => { if (J.T(J.Get(o_99, N.isMesh, ref S[640]))) { _ = J.Set(o_99, N.castShadow, ref S[641], true);
}
return default(Val);
}));
_ = J.Set(J.Get(g_66, N.userData, ref S[643]), N.global, ref S[644], true);
_ = J.Set(J.Get(g_66, N.userData, ref S[646]), N.wings, ref S[647], wings_74);
_ = J.Set(J.Get(g_66, N.userData, ref S[649]), N.tail, ref S[650], segs_77);
return g_66;
}
}
}
