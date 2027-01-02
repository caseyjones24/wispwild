// Written by unity/tools/translate from src/toll.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_toll {
static readonly Site[] S = new Site[609];
static readonly Lit L0 = new Lit(N.s3572_, N.s2794_, N.s3573_, N.s3574_, N.s3575_, N.s3576_, N.s3577_);
static readonly Lit L1 = new Lit(N.color, N.emissive);
static readonly Lit L2 = new Lit(N.color, N.fog);
static readonly Lit L3 = new Lit(N.t, N.at, N.lv);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L6 = new Lit(N.html, N.act);
static readonly Lit L7 = new Lit(N.i, N.k, N.T);
static readonly Lit L8 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L9 = new Lit(N.i, N.k, N.T, N.end);
static readonly Lit L10 = new Lit(N.x, N.y, N.z);
static readonly Lit L11 = new Lit(N.color, N.life, N.size);
public static Val v_14;
public static double YEARS_15;
public static double K_16;
public static Val SPEED_17;
public static Val VOICE_18;
public static Val LETTER_19;
public static readonly Cls Toll_20 = new Cls("Toll");
static Arr kept295;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_14 = default(Val); YEARS_15 = default(double); K_16 = default(double); SPEED_17 = default(Val); VOICE_18 = default(Val); LETTER_19 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_beasts.Init();
M_clock.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_14 = (Val)new Three.Vector3();
YEARS_15 = 16d;
K_16 = 0.72d;
SPEED_17 = J.A(0d, 3.6d, 4.6d, 0d);
VOICE_18 = J.O(L0, "Good morning! Good morning, everybody!", "Good morning! That one was pink. Did you like it?", "Happy birthday, Sable!", "Good morning! Seven years! Look at the edges on that!", "I'm late. I'm late, I'm sorry, I'm late.", "Good morning. That's enough for today.", "It's only a little one. I have to be careful.");
LETTER_19 = J.A(J.A("ember", "Something fell out of the works! It's got writing on it!"), J.A("juniper", "It's from Orrin. It says, \"To whoever comes next.\"", "\"Don't fight her. She's been alone too long. Give it back to her, all of it, and she'll let go.\""), J.A("ember", "Give it BACK? She's already got ten of them!"), J.A("juniper", "You heard those mornings. That's the same person, Ember. She just got frightened, and nobody came.", "Orrin was her friend. If anybody knows what she needs, it's Orrin."), J.A("ember", "I don't like it."), J.A("juniper", "You don't have to like it. You just have to be nice to her."));
Toll_20.Setup(default(Val));
Toll_20.ctor = (Fn)J.F1(Toll_20_ctor).o;
Toll_20.Getter(N.story, J.F0(Toll_20_get_story));
Toll_20.Getter(N.n, J.F0(Toll_20_get_n));
Toll_20.Getter(N.due, J.F0(Toll_20_get_due));
Toll_20.Getter(N.caged, J.F0(Toll_20_get_caged));
Toll_20.Method(N.next, J.F0(Toll_20_next));
Toll_20.Method(N.free, J.F0(Toll_20_free));
Toll_20.Method(N.targets, J.F1(Toll_20_targets));
Toll_20.Method(N.gust, J.F2(Toll_20_gust));
Toll_20.Method(N.fireAt, J.F0(Toll_20_fireAt));
Toll_20.Method(N.waterAt, J.F0(Toll_20_waterAt));
Toll_20.Method(N.solidHit, J.F1(Toll_20_solidHit));
Toll_20.Method(N.pound, J.F2(Toll_20_pound));
Toll_20.Method(N.interact, J.F1(Toll_20_interact));
Toll_20.Method(N.wound, J.F1(Toll_20_wound));
Toll_20.Method(N.start, J.F0(Toll_20_start));
Toll_20.Method(N.strike, J.F0(Toll_20_strike));
Toll_20.Method(N.amp, J.F1(Toll_20_amp));
Toll_20.Method(N.mornings, J.F1(Toll_20_mornings));
Toll_20.Method(N.after, J.F0(Toll_20_after));
Toll_20.Method(N.update, J.F1(Toll_20_update));
return default(Val);
}
public static Val Toll_20_ctor(Val self, Val G_21) { _ = J.Set(self, N.G, ref S[0], G_21);
_ = J.Set(self, N.S, ref S[6], J.Set(J.Get(G_21, N.state, ref S[4]), N.toll, ref S[5], (Val)J.O0().Spread((J.T(out Val t2, J.Get(J.Get(G_21, N.state, ref S[2]), N.toll, ref S[3])) ? t2 : (Val)J.O0()))));
if (J.T(J.Get(J.Get(G_21, N.state, ref S[7]), N.heart11, ref S[8]))) { _ = J.Set(J.Get(self, N.S, ref S[13]), N.done, ref S[14], J.Set(J.Get(self, N.S, ref S[11]), N.gale, ref S[12], 1d));
}
_ = J.Set(self, N.t, ref S[15], 0d);
_ = J.Set(self, N.stun, ref S[16], 0d);
_ = J.Set(self, N.walk, ref S[17], 0d);
_ = J.Set(self, N.show, ref S[18], Val.Null);
Val lv_22(Val o_30) { _ = J.Set(J.Get(o_30, N.userData, ref S[20]), N.level, ref S[21], "clock");
_ = J.M(J.Get(G_21, N.scene, ref S[22]), N.add, ref S[23], o_30);
return o_30;
}
Val brass_23 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 13146696d, 2759174d)));
Val c_24 = J.Set(self, N.at, ref S[24], M_world.P_148((Val)("clock"), 9d, 27d, 0d));
Val d_25 = J.Set(self, N.drum, ref S[25], (Val)new Three.Group());
Val stand_26 = lv_22((Val)new Three.Group());
_ = J.M(J.Get(stand_26, N.position, ref S[26]), N.copy, ref S[27], c_24);
_ = J.Set(J.Get(d_25, N.position, ref S[29]), N.y, ref S[30], 2.7d);
{ Arr t7 = (kept295 ??= J.It(J.A((-1d), 1d))); for (int it7 = 0; it7 < t7.n; it7++) { Val s_31 = t7.a[it7];
{ Val w_32 = M_clock.gearMesh_24(2d, 14d, 0.3d, brass_23);
_ = J.Set(J.Get(w_32, N.position, ref S[32]), N.z, ref S[33], (J.N(s_31) * 1.1d));
_ = J.M(d_25, N.add, ref S[34], w_32);
Val post_33 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.4d, 3d, 0.35d), brass_23);
_ = J.M(J.Get(post_33, N.position, ref S[35]), N.set, ref S[36], 0d, 1.4d, (J.N(s_31) * 1.55d));
_ = J.Set(post_33, N.castShadow, ref S[37], true);
_ = J.M(stand_26, N.add, ref S[38], post_33);
{ Arr t9 = J.It(J.Get(w_32, N.children, ref S[39])); for (int it9 = 0; it9 < t9.n; it9++) { Val m_35 = t9.a[it9];
{ if ((J.Eq(J.Get(J.Get(m_35, N.geometry, ref S[40]), N.type, ref S[41]), (Val)("CylinderGeometry")) && J.Eq((J.NN(out Val t10, J.Get(J.Get(m_35, N.geometry, ref S[42]), N.parameters, ref S[43])) ? J.Get(t10, N.radiusTop, ref S[44]) : default(Val)), (Val)(2d)))) { _ = J.Set(m_35, N.visible, ref S[45], false);
}
} } }
Val ring_34 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(2d, 0.16d, 8d, 40d), brass_23);
_ = J.Set(J.Get(ring_34, N.position, ref S[47]), N.z, ref S[48], (J.N(s_31) * 1.1d));
_ = J.Set(ring_34, N.castShadow, ref S[49], true);
_ = J.M(d_25, N.add, ref S[50], ring_34);
} } }
{ double i_36 = 0d;
for (; (i_36 < 12d); i_36++) { { double a_37 = (((i_36 / 12d) * Math.PI) * 2d);
Val b_38 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.07d, 0.07d, 2.2d, 8d), brass_23);
_ = J.Set(J.Get(b_38, N.rotation, ref S[52]), N.x, ref S[53], (Math.PI / 2d));
_ = J.M(J.Get(b_38, N.position, ref S[54]), N.set, ref S[55], (Lib.Cos(a_37) * 1.95d), (Lib.Sin(a_37) * 1.95d), 0d);
_ = J.Set(b_38, N.castShadow, ref S[56], true);
_ = J.M(d_25, N.add, ref S[57], b_38);
} } }
_ = J.M(stand_26, N.add, ref S[58], d_25);
Val g_27 = J.Set(self, N.guard, ref S[59], lv_22((Val)new Three.Group()));
Val q_28 = J.M(M_beasts.BEASTS_24, N.sentinel, ref S[60], g_27);
_ = J.Set(self, N.legs, ref S[62], J.Get(q_28, N.legs, ref S[61]));
_ = J.M(J.Get(g_27, N.scale, ref S[63]), N.setScalar, ref S[64], K_16);
_ = J.Set(g_27, N.visible, ref S[65], false);
_ = J.Set(self, N.wheel, ref S[66], M_clock.gearMesh_24(1.4d, 10d, 0.3d, brass_23));
_ = J.M(J.Get(J.Get(self, N.wheel, ref S[67]), N.position, ref S[68]), N.set, ref S[69], 0d, 4.6d, (-1.35d));
_ = J.M(g_27, N.add, ref S[70], J.Get(self, N.wheel, ref S[71]));
_ = J.Set(self, N.home, ref S[72], M_world.P_148((Val)("clock"), 0d, 9d, 0d));
_ = J.Set(self, N.pos, ref S[75], J.M(J.Get(self, N.home, ref S[73]), N.clone, ref S[74]));
_ = J.Set(self, N.yaw, ref S[76], Math.PI);
Val s_29 = J.Set(self, N.sun, ref S[77], (Val)new Three.Group());
_ = J.Set(self, N.halo, ref S[78], M_fx.glowSprite_24((Val)(16756816d), 1d, 0.9d));
_ = J.Set(self, N.disc, ref S[79], (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.17d, 40d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16773312d, false))));
_ = J.M(s_29, N.add, ref S[80], J.Get(self, N.halo, ref S[81]), J.Get(self, N.disc, ref S[82]));
_ = J.Set(s_29, N.visible, ref S[83], false);
_ = J.Set(J.Get(s_29, N.userData, ref S[85]), N.global, ref S[86], true);
_ = J.M(J.Get(G_21, N.scene, ref S[87]), N.add, ref S[88], s_29);
if (J.T(J.Get(self, N.due, ref S[89]))) { Val h_39 = J.Get(J.Get(G_21, N.heartOf, ref S[90]), N.clock, ref S[91]);
_ = J.Set(h_39, N.ready, ref S[92], false);
_ = J.M(h_39, N.setProgress, ref S[93], 2d);
}
return default(Val);
}
public static Val Toll_20_get_story(Val self) { return (J.T(out Val t14, (J.T(out Val t15, (J.T(out Val t16, J.M(J.Get(J.Get(self, N.G, ref S[94]), N.loss, ref S[95]), N.gone, ref S[96])) ? (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[97]), N.done, ref S[98]))) : t16)) ? (Val)(!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[99]), N.state, ref S[100]), N.heart11, ref S[101]))) : t15)) ? (Val)(!J.T((J.NN(out Val t17, J.Get(J.Get(J.Get(self, N.G, ref S[102]), N.state, ref S[103]), N.guard, ref S[104])) ? J.Get(t17, N.clock, ref S[105]) : default(Val)))) : t14);
}
public static Val Toll_20_get_n(Val self) { return (Val)(J.Len(J.M(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[106]), N.state, ref S[107]), N.clock, ref S[108]), N.clocks, ref S[109]), N.filter, ref S[110], Lib.g_Boolean)));
}
public static Val Toll_20_get_due(Val self) { return (J.T(out Val t18, J.Get(self, N.story, ref S[111])) ? (Val)((J.N(J.Get(self, N.n, ref S[113])) >= 3d)) : t18);
}
public static Val Toll_20_get_caged(Val self) { return (J.T(out Val t19, (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[114]), N.gale, ref S[115])))) ? J.M(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[116]), N.loss, ref S[117]), N.S, ref S[118]), N.wisps, ref S[119]), N.includes, ref S[120], "gale") : t19);
}
public static Val Toll_20_next(Val self) { Val G_40 = J.Get(self, N.G, ref S[121]);
if (!J.Eq(J.Get(G_40, N.level, ref S[122]), (Val)("clock"))) { return Val.Null;
}
if (J.T(J.Get(self, N.caged, ref S[123]))) { return J.O(L3, "Jam the spinning drum and let Gale out", J.Get(self, N.at, ref S[124]), "clock");
}
return (J.T(J.Get(self, N.due, ref S[125])) ? J.O(L3, "Listen to the great clock", J.Get(J.Get(J.Get(G_40, N.heartOf, ref S[126]), N.clock, ref S[127]), N.pos, ref S[128]), "clock") : Val.Null);
}
public static Val Toll_20_free(Val self) { Val G_41 = J.Get(self, N.G, ref S[129]);
_ = J.Set(J.Get(self, N.S, ref S[131]), N.gale, ref S[132], 1d);
_ = J.Set(self, N.jam, ref S[133], 1.2d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.8d, 0.6d, 400d);
_ = J.M(G_41, N.shake, ref S[134], 0.4d);
_ = M_fx.burst_22(J.M(J.M(v_14, N.copy, ref S[135], J.Get(self, N.at, ref S[136])), N.setY, ref S[137], (J.Yn(J.Get(self, N.at, ref S[138]), ref S[139]) + 2.7d)), J.O(L4, 70d, 12579032d, 10d, 1d, 0.6d, 4d));
_ = J.Set(J.Tmp(out Val t21, J.M(J.Get(J.Get(J.Get(J.Get(G_41, N.wisps, ref S[140]), N.gale, ref S[141]), N.obj, ref S[142]), N.position, ref S[143]), N.copy, ref S[144], J.Get(self, N.at, ref S[145]))), N.y, ref S[147], (J.Yn(t21, ref S[146]) + 3d));
_ = J.M(J.Get(G_41, N.loss, ref S[148]), N.back, ref S[149], "gale");
_ = J.M(J.Get(G_41, N.ui, ref S[150]), N.call, ref S[151], "Ember", "Gale! It says it nearly had it going. It says it did NOT need help.", 5d);
_ = J.M(J.Get(G_41, N.ui, ref S[152]), N.objective, ref S[153], "Wind the three clocks of Clockroot &nbsp; 0 / 3", 14d);
_ = J.M(G_41, N.save, ref S[154]);
return default(Val);
}
public static Val Toll_20_targets(Val self, Val consider_42) { Val G_43 = J.Get(self, N.G, ref S[155]);
if ((((J.Eq(J.Get(G_43, N.level, ref S[156]), (Val)("clock")) && J.T(J.Get(self, N.caged, ref S[157]))) && J.Eq(J.Get(J.Get(G_43, N.spells, ref S[158]), N.kind, ref S[159]), (Val)("terra"))) && (J.N(J.M(J.Get(self, N.at, ref S[164]), N.distanceTo, ref S[165], J.Get(J.Get(G_43, N.player, ref S[166]), N.pos, ref S[167]))) < 13d))) { _ = J.C(consider_42, J.M(J.M(J.M(v_14, N.copy, ref S[168], J.Get(self, N.at, ref S[169])), N.setY, ref S[170], (J.Yn(J.Get(self, N.at, ref S[171]), ref S[172]) + 0.2d)), N.clone, ref S[173]), 1.6d);
}
return default(Val);
}
public static Val Toll_20_gust(Val self, Val pl_44, Val f_45) { if ((!J.T(J.Get(J.Get(self, N.guard, ref S[174]), N.visible, ref S[175])) || !J.Eq(J.Get(J.Get(self, N.G, ref S[176]), N.level, ref S[177]), (Val)("clock")))) { return default(Val);
}
double dx_46 = (J.Xn(J.Get(self, N.pos, ref S[178]), ref S[179]) - J.Xn(J.Get(pl_44, N.pos, ref S[180]), ref S[181]));
double dz_47 = (J.Zn(J.Get(self, N.pos, ref S[182]), ref S[183]) - J.Zn(J.Get(pl_44, N.pos, ref S[184]), ref S[185]));
double d_48 = (J.T(out double t22, Lib.Hypot(dx_46, dz_47)) ? t22 : 1d);
if ((((d_48 < 9d) && (Math.Abs((J.Yn(J.Get(self, N.pos, ref S[190]), ref S[191]) - J.Yn(J.Get(pl_44, N.pos, ref S[192]), ref S[193]))) < 5d)) && ((d_48 < 2.5d) || ((((dx_46 * J.Xn(f_45, ref S[196])) + (dz_47 * J.Zn(f_45, ref S[197]))) / d_48) > 0.3d)))) { _ = J.Set(self, N.stun, ref S[198], 5d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_14, N.copy, ref S[199], J.Get(self, N.pos, ref S[200])), N.setY, ref S[201], (J.Yn(J.Get(self, N.pos, ref S[202]), ref S[203]) + 3d)), J.O(L5, 30d, 16767120d, 6d, 0.7d, 0.4d));
_ = J.M(J.Get(self, N.G, ref S[204]), N.hintOnce, ref S[205], "toll-stun", "The gust winds it the wrong way. It won't last.", 5d);
}
return default(Val);
}
public static Val Toll_20_fireAt(Val self) { return (Val)(false);
}
public static Val Toll_20_waterAt(Val self) { return (Val)(false);
}
public static Val Toll_20_solidHit(Val self, Val p_49) { return (J.T(out Val t23, (J.T(out Val t24, (J.T(out Val t25, (J.T(out Val t26, J.Get(J.Get(self, N.guard, ref S[206]), N.visible, ref S[207])) ? (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[208]), N.level, ref S[209]), (Val)("clock"))) : t26)) ? (Val)((Lib.Hypot((J.Xn(p_49, ref S[216]) - J.Xn(J.Get(self, N.pos, ref S[217]), ref S[218])), (J.Zn(p_49, ref S[219]) - J.Zn(J.Get(self, N.pos, ref S[220]), ref S[221]))) < 1.4d)) : t25)) ? (Val)((J.Yn(p_49, ref S[225]) < (J.Yn(J.Get(self, N.pos, ref S[226]), ref S[227]) + 5d))) : t24)) ? (Val)((J.Yn(p_49, ref S[231]) > J.Yn(J.Get(self, N.pos, ref S[232]), ref S[233]))) : t23);
}
public static Val Toll_20_pound(Val self, Val p_50, Val r_51) { if ((J.T(J.Get(J.Get(self, N.guard, ref S[234]), N.visible, ref S[235])) && (J.N(J.M(p_50, N.distanceTo, ref S[238], J.Get(self, N.pos, ref S[239]))) < J.N(J.Add(r_51, (Val)(1d)))))) { _ = J.Set(self, N.stun, ref S[240], 4d);
}
return default(Val);
}
public static Val Toll_20_interact(Val self, Val p_52) { return ((((J.T(J.Get(self, N.due, ref S[241])) && !J.T(J.Get(self, N.show, ref S[242]))) && J.Eq(J.Get(J.Get(self, N.G, ref S[243]), N.level, ref S[244]), (Val)("clock"))) && (J.N(J.M(p_52, N.distanceTo, ref S[250], J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[251]), N.heartOf, ref S[252]), N.clock, ref S[253]), N.pos, ref S[254]))) < 6d)) ? J.O(L6, "<span class=\"btn x\">X</span> Listen to the great clock", J.F0((_16) => J.M(self, N.strike, ref S[255]))) : Val.Null);
}
public static Val Toll_20_wound(Val self, Val n_53) { Val G_54 = J.Get(self, N.G, ref S[256]);
if (!J.T(J.Get(self, N.story, ref S[257]))) { return (Val)(false);
}
if (J.Eq(n_53, (Val)(1d))) { _ = J.M(self, N.start, ref S[258]);
_ = J.M(J.Get(G_54, N.ui, ref S[259]), N.call, ref S[260], "Ember", "Did that statue just get DOWN?", 4d);
}
if (J.Eq(n_53, (Val)(2d))) { _ = J.M(J.Get(G_54, N.ui, ref S[261]), N.call, ref S[262], "Ember", "It's speeding up! One more! One more!", 4d);
}
if ((J.N(n_53) >= 3d)) { _ = J.M(self, N.strike, ref S[263]);
}
return (Val)((J.N(n_53) >= 3d));
}
public static Val Toll_20_start(Val self) { _ = J.M(J.Get(self, N.pos, ref S[264]), N.copy, ref S[265], J.Get(self, N.home, ref S[266]));
_ = J.Set(self, N.stun, ref S[267], 1.5d);
_ = J.Set(J.Get(self, N.guard, ref S[269]), N.visible, ref S[270], true);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[271]), N.shake, ref S[272], 0.4d);
return default(Val);
}
public static Val Toll_20_strike(Val self) { Val G_55 = J.Get(self, N.G, ref S[273]);
Val pl_56 = J.Get(G_55, N.player, ref S[274]);
_ = J.Set(J.Get(self, N.guard, ref S[276]), N.visible, ref S[277], false);
_ = J.Set(pl_56, N.frozen, ref S[278], true);
_ = J.M(J.Get(pl_56, N.vel, ref S[279]), N.set, ref S[280], 0d, 0d, 0d);
_ = J.Set(self, N.show, ref S[281], J.O(L7, (-1d), 1d, 1.4d));
Val h_57 = J.Get(J.Get(J.Get(G_55, N.heartOf, ref S[282]), N.clock, ref S[283]), N.pos, ref S[284]);
_ = J.Set(self, N.eye, ref S[288], (Val)new Three.Vector3(J.X(h_57, ref S[285]), (J.Yn(h_57, ref S[286]) + 7d), (J.Zn(h_57, ref S[287]) - 7d)));
_ = J.M(J.Get(G_55, N.ui, ref S[289]), N.endCall, ref S[290]);
_ = J.M(J.Get(G_55, N.ui, ref S[291]), N.showHud, ref S[292], false);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(G_55, N.shake, ref S[293], 0.5d);
_ = M_input.rumble_8(1d, 0.8d, 700d);
_ = J.Set(self, N.night, ref S[294], 0.95d);
return default(Val);
}
public static Val Toll_20_amp(Val self, Val i_58) { return (Val)(((J.N(i_58) < 9d) ? 1d : (J.Eq(i_58, (Val)(10d)) ? 0.62d : Lib.Max(0.1d, (1d - ((J.N(i_58) - 8d) * 0.125d))))));
}
public static Val Toll_20_mornings(Val self, Val dt_59) { Val G_60 = J.Get(self, N.G, ref S[295]);
Val q_61 = J.Get(self, N.show, ref S[296]);
_ = J.Set(q_61, N.k, ref S[299], J.Add(J.Get(q_61, N.k, ref S[297]), (Val)((J.N(dt_59) / J.N(J.Get(q_61, N.T, ref S[298]))))));
if (((J.N(J.Get(q_61, N.i, ref S[301])) > 0d) && J.T(J.Get(J.Get(J.Get(G_60, N.input, ref S[302]), N.pressed, ref S[303]), N.back, ref S[304])))) { _ = J.Set(q_61, N.i, ref S[305], YEARS_15);
}
if ((J.N(J.Get(q_61, N.k, ref S[307])) >= 1d)) { _ = (J.N(J.Set(q_61, N.i, ref S[309], J.N(J.Get(q_61, N.i, ref S[308])) + 1d)) - 1d);
_ = J.Set(q_61, N.k, ref S[310], 0d);
if ((J.N(J.Get(q_61, N.i, ref S[312])) >= YEARS_15)) { _ = J.M(self, N.after, ref S[313]);
return default(Val);
}
Val a_67 = J.M(self, N.amp, ref S[314], J.Get(q_61, N.i, ref S[315]));
_ = J.Set(q_61, N.a, ref S[316], a_67);
_ = J.Set(q_61, N.T, ref S[320], (J.Eq(J.Get(q_61, N.i, ref S[317]), (Val)(0d)) ? 3.6d : ((J.N(J.Get(q_61, N.i, ref S[319])) < 9d) ? 1.9d : 1.7d)));
if (J.Eq(J.Get(q_61, N.i, ref S[321]), (Val)(10d))) { _ = J.Set(q_61, N.k, ref S[322], (-0.7d));
}
_ = M_audio.sfx_20((Val)("morning"), a_67);
if (J.T(J.GetK(VOICE_18, J.Get(q_61, N.i, ref S[323])))) { _ = J.M(J.Get(G_60, N.ui, ref S[324]), N.call, ref S[325], "Lark", J.GetK(VOICE_18, J.Get(q_61, N.i, ref S[326])), (J.T(J.Get(q_61, N.i, ref S[327])) ? 3d : 3.4d));
}
if (J.Eq(J.Get(q_61, N.i, ref S[328]), (Val)(13d))) { _ = J.M(J.Get(J.Get(J.Get(self, N.halo, ref S[329]), N.material, ref S[330]), N.color, ref S[331]), N.setHex, ref S[332], 14195312d);
}
}
double k_62 = Lib.Max(0d, J.N(J.Get(q_61, N.k, ref S[333])));
double th_63 = (Math.PI * ((k_62 * 1.12d) - 0.06d));
double y_64 = Lib.Sin(th_63);
_ = J.Set(J.Get(self, N.sun, ref S[337]), N.visible, ref S[338], (J.N(J.Get(q_61, N.i, ref S[336])) >= 0d));
_ = J.M(J.Get(J.Get(self, N.sun, ref S[339]), N.position, ref S[340]), N.set, ref S[341], (J.Xn(J.Get(self, N.eye, ref S[342]), ref S[343]) + (Lib.Cos((Math.PI - th_63)) * 74d)), ((J.Yn(J.Get(self, N.eye, ref S[344]), ref S[345]) + ((y_64 * 46d) * (0.45d + (J.N((J.T(out Val t30, J.Get(q_61, N.a, ref S[346])) ? t30 : (Val)(1d))) * 0.55d)))) - 6d), (J.Zn(J.Get(self, N.eye, ref S[347]), ref S[348]) - 110d));
double s_65 = (90d * J.N((J.T(out Val t31, J.Get(q_61, N.a, ref S[349])) ? t31 : (Val)(1d))));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[350]), N.scale, ref S[351]), N.setScalar, ref S[352], (s_65 * (0.9d + (y_64 * 0.3d))));
_ = J.M(J.Get(J.Get(self, N.disc, ref S[353]), N.scale, ref S[354]), N.setScalar, ref S[355], s_65);
_ = J.Set(J.Get(J.Get(self, N.disc, ref S[358]), N.position, ref S[359]), N.z, ref S[360], 0.2d);
double day_66 = ((J.N(J.Get(q_61, N.i, ref S[362])) < 0d) ? 0d : (Lib.Max(0d, y_64) * J.N((J.T(out Val t33, J.Get(q_61, N.a, ref S[363])) ? t33 : (Val)(1d)))));
_ = J.Set(J.Get(G_60, N.loss, ref S[366]), N.gloom, ref S[367], J.Set(G_60, N.dark, ref S[365], (0.95d - (day_66 * 0.95d))));
_ = J.Set(G_60, N.warm, ref S[368], day_66);
_ = J.Set(G_60, N.camView, ref S[378], J.O(L8, J.Get(self, N.eye, ref S[369]), J.M(J.M(v_14, N.set, ref S[370], J.X(J.Get(self, N.eye, ref S[371]), ref S[372]), (J.Yn(J.Get(self, N.eye, ref S[373]), ref S[374]) + 17d), (J.Zn(J.Get(self, N.eye, ref S[375]), ref S[376]) - 110d)), N.clone, ref S[377]), 62d));
return default(Val);
}
public static Val Toll_20_after(Val self) { Val G_68 = default(Val);
Val pl_69 = default(Val);
G_68 = J.Get(self, N.G, ref S[379]);
pl_69 = J.Get(G_68, N.player, ref S[380]);
Val h_70 = J.Get(J.Get(J.Get(G_68, N.heartOf, ref S[381]), N.clock, ref S[382]), N.pos, ref S[383]);
_ = J.Set(J.Get(self, N.sun, ref S[385]), N.visible, ref S[386], false);
_ = J.Set(self, N.show, ref S[387], J.O(L9, 99d, 0d, 1d, 1d));
_ = J.Set(J.Get(G_68, N.loss, ref S[389]), N.gloom, ref S[390], 0.35d);
_ = J.Set(G_68, N.dark, ref S[391], 0.6d);
_ = J.Set(G_68, N.camView, ref S[392], Val.Null);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
double x_71 = J.Xn(h_70, ref S[393]);
double z_72 = (J.Zn(h_70, ref S[394]) + 7d);
_ = J.M(pl_69, N.teleport, ref S[395], (Val)new Three.Vector3(x_71, (M_world.groundAt_145(x_71, z_72, (J.Yn(h_70, ref S[396]) + 5d)) + 0.1d), z_72), Math.PI);
_ = J.M(J.Get(G_68, N.cold, ref S[397]), N.stand, ref S[398], (Val)new Three.Vector3((x_71 + 1.7d), M_world.groundAt_145((x_71 + 1.7d), (z_72 - 1.6d), (J.Yn(h_70, ref S[399]) + 5d)), (z_72 - 1.6d)), J.Get(pl_69, N.pos, ref S[400]), "clock");
_ = J.Set(J.Get(G_68, N.cold, ref S[402]), N.held, ref S[403], 1d);
_ = J.M(G_68, N.turnCamera, ref S[404], Math.PI, 0.2d);
_ = J.M(G_68, N.snapCamera, ref S[405]);
_ = J.M(J.Get(G_68, N.ui, ref S[406]), N.showHud, ref S[407], true);
_ = J.M(J.Get(G_68, N.story, ref S[408]), N.scene, ref S[409], LETTER_19, J.F0((_23) => { _ = J.Set(J.Get(self, N.S, ref S[411]), N.done, ref S[412], 1d);
_ = J.Set(self, N.show, ref S[413], Val.Null);
_ = J.Set(J.Get(G_68, N.loss, ref S[415]), N.gloom, ref S[416], 0d);
_ = J.Set(pl_69, N.frozen, ref S[417], false);
_ = J.Set(J.Get(G_68, N.cold, ref S[419]), N.held, ref S[420], 0d);
_ = J.M(J.Get(J.Get(G_68, N.heartOf, ref S[421]), N.clock, ref S[422]), N.setProgress, ref S[423], 3d);
_ = J.M(G_68, N.save, ref S[424]);
_ = J.M(J.Get(G_68, N.ui, ref S[425]), N.objective, ref S[426], "Wake the Root Heart", 14d);
return default(Val);
}));
return default(Val);
}
public static Val Toll_20_update(Val self, Val dt_73) { Val mv_83 = default(Val);
Val G_74 = J.Get(self, N.G, ref S[427]);
Val pl_75 = J.Get(G_74, N.player, ref S[428]);
Val p_76 = J.Get(pl_75, N.pos, ref S[429]);
if (!J.Eq(J.Get(G_74, N.level, ref S[430]), (Val)("clock"))) { if (J.T(J.Get(J.Get(self, N.guard, ref S[431]), N.visible, ref S[432]))) { _ = J.Set(J.Get(self, N.guard, ref S[434]), N.visible, ref S[435], false);
}
return default(Val);
}
_ = J.Set(self, N.t, ref S[437], J.Add(J.Get(self, N.t, ref S[436]), dt_73));
Val S0_77 = J.M(J.Get(J.Get(G_74, N.guardians, ref S[438]), N.all, ref S[439]), N.find, ref S[440], J.F1((_25, q_85) => (Val)(J.Eq(J.Get(q_85, N.isle, ref S[441]), (Val)("clock")))));
if (J.T(J.Get(self, N.show, ref S[442]))) { if (!J.T(J.Get(J.Get(self, N.show, ref S[443]), N.end, ref S[444]))) { _ = J.M(self, N.mornings, ref S[445], dt_73);
}
return default(Val);
}
_ = J.Set(self, N.jam, ref S[447], Lib.Max(0d, (J.N((J.T(out Val t42, J.Get(self, N.jam, ref S[446])) ? t42 : (Val)(0d))) - J.N(dt_73))));
if (J.T(J.Get(self, N.caged, ref S[448]))) { _ = J.Set(J.Tmp(out Val t43, J.Get(J.Get(self, N.drum, ref S[449]), N.rotation, ref S[450])), N.z, ref S[452], (J.Zn(t43, ref S[451]) + (J.N(dt_73) * 9d)));
Val w_86 = J.Get(J.Get(G_74, N.wisps, ref S[453]), N.gale, ref S[454]);
_ = J.Set(J.Tmp(out Val t44, J.M(J.Get(w_86, N.home, ref S[455]), N.copy, ref S[456], J.Get(self, N.at, ref S[457]))), N.y, ref S[459], (J.Yn(t44, ref S[458]) + 2.7d));
_ = J.Set(J.Get(w_86, N.obj, ref S[461]), N.visible, ref S[462], true);
_ = J.M(J.M(J.Get(J.Get(w_86, N.obj, ref S[463]), N.position, ref S[464]), N.copy, ref S[465], J.Get(w_86, N.home, ref S[466])), N.add, ref S[467], J.M(v_14, N.set, ref S[468], (Lib.Cos((J.N(J.Get(self, N.t, ref S[469])) * 7d)) * 1.1d), (Lib.Sin((J.N(J.Get(self, N.t, ref S[470])) * 7d)) * 1.1d), 0d));
if ((Lib.Random() < (J.N(dt_73) * 14d))) { _ = M_fx.spawn_19(J.M(v_14, N.set, ref S[471], (J.Xn(J.Get(self, N.at, ref S[472]), ref S[473]) + ((Lib.Random() - 0.5d) * 3d)), ((J.Yn(J.Get(self, N.at, ref S[474]), ref S[475]) + 2.7d) + ((Lib.Random() - 0.5d) * 3d)), J.Z(J.Get(self, N.at, ref S[476]), ref S[477])), J.O(L10, 4d, 1d, 0d), J.O(L11, 12579032d, 0.7d, 0.5d));
}
if (((!J.T(J.Get(self, N.hey, ref S[478])) && (J.N(J.M(p_76, N.distanceTo, ref S[481], J.Get(self, N.at, ref S[482]))) < 26d)) && !J.T(J.Get(J.Get(G_74, N.voyage, ref S[483]), N.travel, ref S[484])))) { _ = J.Set(self, N.hey, ref S[485], 1d);
_ = J.M(J.Get(G_74, N.ui, ref S[486]), N.call, ref S[487], "Ember", "That's Gale in there! It can't stop! Terra, stick something in it!", 5d);
}
if (J.T(J.M(J.Get(J.Get(G_74, N.spells, ref S[488]), N.pillars, ref S[489]), N.some, ref S[490], J.F1((_26, q_87) => (Val)((Lib.Hypot((J.Xn(q_87, ref S[498]) - J.Xn(J.Get(self, N.at, ref S[499]), ref S[500])), (J.Zn(q_87, ref S[501]) - J.Zn(J.Get(self, N.at, ref S[502]), ref S[503]))) < (J.Gn(q_87, N.r, ref S[504]) + 2d))))))) { _ = J.M(self, N.free, ref S[505]);
}
}
Val on_78 = (J.T(out Val t46, (J.T(out Val t47, J.Get(self, N.story, ref S[506])) ? (Val)((J.N(J.Get(self, N.n, ref S[508])) > 0d)) : t47)) ? (Val)((J.N(J.Get(self, N.n, ref S[510])) < 3d)) : t46);
if ((J.T(on_78) && !J.T(J.Get(J.Get(self, N.guard, ref S[511]), N.visible, ref S[512])))) { _ = J.M(self, N.start, ref S[513]);
}
if (!J.T(on_78)) { _ = J.Set(J.Get(self, N.guard, ref S[515]), N.visible, ref S[516], false);
return default(Val);
}
if (J.T(S0_77)) { _ = J.Set(J.Get(S0_77, N.obj, ref S[518]), N.visible, ref S[519], false);
}
Val q_79 = J.Get(self, N.pos, ref S[520]);
double dx_80 = (J.Xn(p_76, ref S[521]) - J.Xn(q_79, ref S[522]));
double dz_81 = (J.Zn(p_76, ref S[523]) - J.Zn(q_79, ref S[524]));
double d_82 = (J.T(out double t50, Lib.Hypot(dx_80, dz_81)) ? t50 : 1d);
mv_83 = (Val)(0d);
if ((J.Gn(self, N.stun, ref S[526]) > 0d)) { _ = J.Set(self, N.stun, ref S[528], (J.Gn(self, N.stun, ref S[527]) - J.N(dt_73)));
_ = J.Set(J.Tmp(out Val t51, J.Get(J.Get(self, N.wheel, ref S[529]), N.rotation, ref S[530])), N.z, ref S[532], (J.Zn(t51, ref S[531]) - (J.N(dt_73) * 22d)));
_ = J.Set(J.Get(J.Get(self, N.guard, ref S[536]), N.rotation, ref S[537]), N.z, ref S[538], (Lib.Sin((J.N(J.Get(self, N.t, ref S[535])) * 34d)) * 0.03d));
} else if (((!J.T(J.M(J.Get(G_74, N.ui, ref S[539]), N.dialogueActive, ref S[540])) && !J.T(J.Get(G_74, N.cut, ref S[541]))) && !J.T(J.Get(G_74, N.peace, ref S[542])))) { _ = J.Set(J.Get(J.Get(self, N.guard, ref S[545]), N.rotation, ref S[546]), N.z, ref S[547], 0d);
_ = J.Set(J.Tmp(out Val t54, J.Get(J.Get(self, N.wheel, ref S[548]), N.rotation, ref S[549])), N.z, ref S[551], (J.Zn(t54, ref S[550]) + (J.N(dt_73) * 3d)));
double da_88 = (Lib.Atan2(dx_80, dz_81) - J.Gn(self, N.yaw, ref S[552]));
_ = J.Set(self, N.yaw, ref S[554], (J.Gn(self, N.yaw, ref S[553]) + (Lib.Atan2(Lib.Sin(da_88), Lib.Cos(da_88)) * Lib.Min(1d, (J.N(dt_73) * 4d)))));
_ = (mv_83 = ((d_82 > 1.4d) ? J.GetK(SPEED_17, J.Get(self, N.n, ref S[555])) : (Val)(0d)));
double x_89 = (J.Xn(q_79, ref S[556]) + (((dx_80 / d_82) * J.N(mv_83)) * J.N(dt_73)));
double z_90 = (J.Zn(q_79, ref S[557]) + (((dz_81 / d_82) * J.N(mv_83)) * J.N(dt_73)));
if (((Lib.Hypot((x_89 - J.Xn(M_world.CLOCK_36, ref S[560])), (z_90 - J.Zn(M_world.CLOCK_36, ref S[561]))) < (36d * M_world.SC_28)) && (M_world.groundAt_145(x_89, z_90, (J.Yn(q_79, ref S[563]) + 2d)) > (-10000d)))) { _ = J.Set(q_79, N.x, ref S[564], x_89);
_ = J.Set(q_79, N.z, ref S[565], z_90);
} else { _ = (mv_83 = (Val)(0d));
}
}

_ = J.Set(q_79, N.y, ref S[571], (J.Yn(q_79, ref S[566]) + ((M_world.groundAt_145(J.Xn(q_79, ref S[567]), J.Zn(q_79, ref S[568]), (J.Yn(q_79, ref S[569]) + 2d)) - J.Yn(q_79, ref S[570])) * Lib.Min(1d, (J.N(dt_73) * 10d)))));
double was_84 = Lib.Sin(J.N(J.Get(self, N.walk, ref S[572])));
_ = J.Set(self, N.walk, ref S[574], J.Add(J.Get(self, N.walk, ref S[573]), (Val)(((J.N(dt_73) * J.N(mv_83)) * 1.1d))));
if ((J.T(mv_83) && ((was_84 * Lib.Sin(J.N(J.Get(self, N.walk, ref S[576])))) < 0d))) { _ = M_audio.sfx_20((Val)("thud"), Lib.Max(0.05d, (0.6d - (d_82 / 45d))));
if ((d_82 < 14d)) { _ = M_input.rumble_8((0.3d * (1d - (d_82 / 14d))), 0d, 90d);
}
}
_ = J.M(J.Get(self, N.legs, ref S[577]), N.forEach, ref S[578], J.F2((_27, l_91, i_92) => { _ = J.Set(J.Get(l_91, N.rotation, ref S[581]), N.x, ref S[582], ((Lib.Sin(J.N(J.Add(J.Get(self, N.walk, ref S[580]), (Val)((J.N(i_92) * Math.PI))))) * 0.45d) * (J.T(mv_83) ? 1d : 0d)));
return default(Val);
}));
_ = J.M(J.Get(J.Get(self, N.guard, ref S[583]), N.position, ref S[584]), N.copy, ref S[585], q_79);
_ = J.Set(J.Get(J.Get(self, N.guard, ref S[589]), N.rotation, ref S[590]), N.y, ref S[591], J.Get(self, N.yaw, ref S[588]));
if (((((((d_82 < 1.9d) && (J.Gn(self, N.stun, ref S[593]) <= 0d)) && (Math.Abs((J.Yn(p_76, ref S[596]) - J.Yn(q_79, ref S[597]))) < 3d)) && (J.Gn(pl_75, N.iframes, ref S[599]) <= 0d)) && !J.T(J.Get(pl_75, N.frozen, ref S[600]))) && !J.T(J.Get(G_74, N.peace, ref S[601])))) { _ = J.M(pl_75, N.hurt, ref S[602], J.M(q_79, N.clone, ref S[603]), G_74);
_ = J.Set(J.Get(pl_75, N.vel, ref S[605]), N.y, ref S[606], 9d);
_ = J.Set(self, N.stun, ref S[607], 2.4d);
_ = J.M(G_74, N.shake, ref S[608], 0.5d);
}
return default(Val);
}
}
}
