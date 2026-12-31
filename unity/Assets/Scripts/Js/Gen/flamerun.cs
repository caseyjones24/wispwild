// Written by unity/tools/translate from src/flamerun.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_flamerun {
static readonly Site[] S = new Site[478];
static readonly Lit L0 = new Lit(N.t, N.at, N.lv);
static readonly Lit L1 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L2 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L3 = new Lit(N.html, N.act);
static readonly Lit L4 = new Lit(N.x, N.y, N.z);
static readonly Lit L5 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L6 = new Lit(N.color, N.life, N.size);
public static Val v_10;
public static double LIFE_11;
public static double GUST_12;
public static double PUSH_13;
public static readonly Cls FlameRun_14 = new Cls("FlameRun");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_10 = default(Val); LIFE_11 = default(double); GUST_12 = default(double); PUSH_13 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_stalker.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_10 = (Val)new Three.Vector3();
LIFE_11 = 20d;
GUST_12 = 3.2d;
PUSH_13 = 5.4d;
FlameRun_14.Setup(default(Val));
FlameRun_14.ctor = (Fn)J.F1(FlameRun_14_ctor).o;
FlameRun_14.Getter(N.due, J.F0(FlameRun_14_get_due));
FlameRun_14.Getter(N.ready, J.F0(FlameRun_14_get_ready));
FlameRun_14.Getter(N.fire, J.F0(FlameRun_14_get_fire));
FlameRun_14.Method(N.next, J.F0(FlameRun_14_next));
FlameRun_14.Method(N.asked, J.F0(FlameRun_14_asked));
FlameRun_14.Method(N.take, J.F0(FlameRun_14_take));
FlameRun_14.Method(N.end, J.F0(FlameRun_14_end));
FlameRun_14.Method(N.lost, J.F1(FlameRun_14_lost));
FlameRun_14.Method(N.give, J.F0(FlameRun_14_give));
FlameRun_14.Method(N.fireAt, J.F0(FlameRun_14_fireAt));
FlameRun_14.Method(N.gust, J.F0(FlameRun_14_gust));
FlameRun_14.Method(N.targets, J.F1(FlameRun_14_targets));
FlameRun_14.Method(N.solidHit, J.F0(FlameRun_14_solidHit));
FlameRun_14.Method(N.pound, J.F0(FlameRun_14_pound));
FlameRun_14.Method(N.waterAt, J.F2(FlameRun_14_waterAt));
FlameRun_14.Method(N.interact, J.F1(FlameRun_14_interact));
FlameRun_14.Method(N.dig, J.F0(FlameRun_14_dig));
FlameRun_14.Method(N.mound, J.F0(FlameRun_14_mound));
FlameRun_14.Method(N.update, J.F1(FlameRun_14_update));
return default(Val);
}
public static Val FlameRun_14_ctor(Val self, Val G_15) { _ = J.Set(self, N.G, ref S[0], G_15);
_ = J.Set(self, N.S, ref S[6], J.Set(J.Get(G_15, N.state, ref S[4]), N.flame, ref S[5], (Val)J.O0().Spread((J.T(out Val t2, J.Get(J.Get(G_15, N.state, ref S[2]), N.flame, ref S[3])) ? t2 : (Val)J.O0()))));
if (J.T(J.Get(J.Get(G_15, N.state, ref S[7]), N.heart10, ref S[8]))) { _ = J.Set(J.Get(self, N.S, ref S[13]), N.done, ref S[14], J.Set(J.Get(self, N.S, ref S[11]), N.terra, ref S[12], 1d));
}
_ = J.Set(self, N.on, ref S[15], false);
_ = J.Set(self, N.k, ref S[16], 1d);
_ = J.Set(self, N.t, ref S[17], 0d);
_ = J.Set(self, N.drift, ref S[18], M_world.P_148((Val)("rime"), (-4.5d), 35d, 0d));
_ = J.Set(self, N.lark, ref S[19], J.New((Val)M_stalker.Stalker_10, G_15, M_world.P_148((Val)("rime"), 0d, (-40d), 0d), "rime"));
Val g_16 = J.Set(self, N.g, ref S[20], (Val)new Three.Group());
_ = J.Set(self, N.fl, ref S[21], M_fx.glowSprite_24((Val)(16752704d), 2.4d, 1d));
_ = J.Set(self, N.hot, ref S[22], M_fx.glowSprite_24((Val)(16773312d), 1.1d, 1d));
_ = J.M(g_16, N.add, ref S[23], J.Get(self, N.fl, ref S[24]), J.Get(self, N.hot, ref S[25]));
_ = J.Set(g_16, N.visible, ref S[26], false);
_ = J.Set(J.Get(g_16, N.userData, ref S[28]), N.global, ref S[29], true);
_ = J.M(J.Get(G_15, N.scene, ref S[30]), N.add, ref S[31], g_16);
if (J.T(J.Get(self, N.due, ref S[32]))) { Val h_17 = J.Get(J.Get(G_15, N.heartOf, ref S[33]), N.rime, ref S[34]);
_ = J.Set(h_17, N.ready, ref S[35], false);
_ = J.M(h_17, N.setProgress, ref S[36], 2d);
}
return default(Val);
}
public static Val FlameRun_14_get_due(Val self) { Val R_18 = J.Get(J.Get(J.Get(self, N.G, ref S[37]), N.state, ref S[38]), N.rime, ref S[39]);
return (J.T(out Val t6, (J.T(out Val t7, (J.T(out Val t8, (J.T(out Val t9, J.M(J.Get(J.Get(self, N.G, ref S[40]), N.loss, ref S[41]), N.gone, ref S[42])) ? (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[43]), N.done, ref S[44]))) : t9)) ? (Val)(!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[45]), N.state, ref S[46]), N.heart10, ref S[47]))) : t8)) ? (Val)(!J.T((J.NN(out Val t10, J.Get(J.Get(J.Get(self, N.G, ref S[48]), N.state, ref S[49]), N.guard, ref S[50])) ? J.Get(t10, N.rime, ref S[51]) : default(Val)))) : t7)) ? J.M(J.Get(R_18, N.fires, ref S[52]), N.every, ref S[53], Lib.g_Boolean) : t6);
}
public static Val FlameRun_14_get_ready(Val self) { return (Val)(!J.T(J.Get(self, N.due, ref S[54])));
}
public static Val FlameRun_14_get_fire(Val self) { return J.At(J.Get(J.Get(J.Get(self, N.G, ref S[55]), N.rime, ref S[56]), N.fires, ref S[57]), 0d);
}
public static Val FlameRun_14_next(Val self) { Val G_19 = J.Get(self, N.G, ref S[58]);
if (!J.Eq(J.Get(G_19, N.level, ref S[59]), (Val)("rime"))) { return Val.Null;
}
if ((!J.T(J.Get(J.Get(self, N.S, ref S[60]), N.terra, ref S[61])) && J.T(J.M(J.Get(J.Get(J.Get(G_19, N.loss, ref S[62]), N.S, ref S[63]), N.wisps, ref S[64]), N.includes, ref S[65], "terra")))) { return J.O(L0, "Dig Terra out of the snow", J.Get(self, N.drift, ref S[66]), "rime");
}
return (J.T(J.Get(self, N.due, ref S[67])) ? (J.T(J.Get(self, N.on, ref S[68])) ? J.O(L0, "Carry the flame to the beacon in the middle", J.Get(J.Get(J.Get(G_19, N.heartOf, ref S[69]), N.rime, ref S[70]), N.pos, ref S[71]), "rime") : J.O(L0, "Take a flame from the north watchfire", J.Get(J.Get(self, N.fire, ref S[72]), N.pos, ref S[73]), "rime")) : Val.Null);
}
public static Val FlameRun_14_asked(Val self) { Val G_20 = J.Get(self, N.G, ref S[74]);
_ = J.M(J.Get(G_20, N.ui, ref S[75]), N.banner, ref S[76], "all three burn", "One flame to go", "Take it from the north fire");
_ = J.M(J.Get(G_20, N.ui, ref S[77]), N.call, ref S[78], "Brannoch", "The big one won't catch from a spark. You'll have to carry it a flame, from the north fire.", 6d);
_ = J.M(J.Get(G_20, N.ui, ref S[79]), N.objective, ref S[80], "Take a flame from the north watchfire", 14d);
return default(Val);
}
public static Val FlameRun_14_take(Val self) { Val G_21 = J.Get(self, N.G, ref S[81]);
Val f_22 = J.Get(self, N.fire, ref S[82]);
_ = J.Set(self, N.on, ref S[83], true);
_ = J.Set(self, N.k, ref S[84], 1d);
_ = J.Set(self, N.t, ref S[85], 0d);
_ = J.Set(J.Get(self, N.g, ref S[87]), N.visible, ref S[88], true);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_fx.burst_22(J.Get(f_22, N.top, ref S[89]), J.O(L1, 40d, 16756832d, 6d, 1d, 0.5d));
Val p_23 = J.M(v_10, N.copy, ref S[90], J.Get(f_22, N.pos, ref S[91]));
_ = J.Set(p_23, N.z, ref S[93], (J.Zn(p_23, ref S[92]) - 9d));
_ = J.M(J.Get(self, N.lark, ref S[94]), N.start, ref S[95], p_23, "rime", 5.2d, J.F0((_8) => J.M(self, N.lost, ref S[96], 1d)));
_ = J.Set(J.Get(self, N.lark, ref S[98]), N.t, ref S[99], (-2.2d));
if (!J.T(J.Get(self, N.told, ref S[100]))) { _ = J.Set(self, N.told, ref S[101], 1d);
_ = J.M(J.Get(G_21, N.ui, ref S[102]), N.call, ref S[103], "Ember", "Did the wind just turn around?", 3d);
_ = J.Set(self, N.sayT, ref S[104], 3.6d);
}
_ = J.M(J.Get(G_21, N.ui, ref S[105]), N.objective, ref S[106], "Carry the flame to the beacon in the middle", 9d);
return default(Val);
}
public static Val FlameRun_14_end(Val self) { _ = J.Set(self, N.on, ref S[107], false);
_ = J.Set(J.Get(self, N.g, ref S[109]), N.visible, ref S[110], false);
_ = J.M(J.Get(self, N.lark, ref S[111]), N.stop, ref S[112]);
_ = J.Set(J.Get(self, N.G, ref S[114]), N.slowMul, ref S[115], 1d);
if (!J.T(J.Get(J.Get(self, N.fire, ref S[116]), N.lit, ref S[117]))) { _ = J.M(J.Get(self, N.fire, ref S[118]), N.light, ref S[119], J.Get(self, N.G, ref S[120]), true);
}
return default(Val);
}
public static Val FlameRun_14_lost(Val self, Val caught_24) { Val G_25 = J.Get(self, N.G, ref S[121]);
Val pl_26 = J.Get(G_25, N.player, ref S[122]);
_ = J.M(self, N.end, ref S[123]);
_ = M_fx.burst_22(J.Get(J.Get(self, N.g, ref S[124]), N.position, ref S[125]), J.O(L1, 30d, 9082040d, 4d, 0.8d, 0.5d));
_ = M_audio.sfx_20((Val)((J.T(caught_24) ? "gust" : "burn")), default(Val));
_ = J.M(J.Get(G_25, N.ui, ref S[126]), N.flash, ref S[127], 0.6d, "#0b0f1a");
Val f_27 = J.Get(J.Get(self, N.fire, ref S[128]), N.pos, ref S[129]);
_ = J.M(pl_26, N.teleport, ref S[130], (Val)new Three.Vector3(J.X(f_27, ref S[131]), (M_world.groundAt_145(J.Xn(f_27, ref S[132]), (J.Zn(f_27, ref S[133]) + 3.5d), (J.Yn(f_27, ref S[134]) + 4d)) + 0.2d), (J.Zn(f_27, ref S[135]) + 3.5d)), 0d);
_ = J.M(J.Get(pl_26, N.vel, ref S[136]), N.set, ref S[137], 0d, 0d, 0d);
_ = J.Set(J.Get(G_25, N.rime, ref S[139]), N.warmth, ref S[140], 1d);
_ = J.M(G_25, N.turnCamera, ref S[141], (-Math.PI), 0.2d);
_ = J.M(G_25, N.snapCamera, ref S[142]);
if (J.T(caught_24)) { _ = J.M(J.Get(G_25, N.ui, ref S[143]), N.call, ref S[144], "Lark", "I'll look after that one. You're cold. Go home.", 4.5d);
} else { _ = J.M(J.Get(G_25, N.ui, ref S[145]), N.call, ref S[146], "Ember", "It went out! Get behind something when it blows!", 4d);
}
return default(Val);
}
public static Val FlameRun_14_give(Val self) { Val G_28 = J.Get(self, N.G, ref S[147]);
_ = J.M(self, N.end, ref S[148]);
_ = J.Set(J.Get(self, N.S, ref S[150]), N.done, ref S[151], 1d);
_ = J.M(J.Get(J.Get(G_28, N.heartOf, ref S[152]), N.rime, ref S[153]), N.setProgress, ref S[154], 3d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(J.Get(G_28, N.heartOf, ref S[155]), N.rime, ref S[156]), N.pos, ref S[157]), N.clone, ref S[158]), N.setY, ref S[159], (J.Yn(J.Get(J.Get(J.Get(G_28, N.heartOf, ref S[160]), N.rime, ref S[161]), N.pos, ref S[162]), ref S[163]) + 3d)), J.O(L2, 120d, 16756832d, 13d, 1.4d, 0.8d, 6d));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(G_28, N.save, ref S[164]);
_ = J.M(G_28, N.startHeart, ref S[165], "rime");
return default(Val);
}
public static Val FlameRun_14_fireAt(Val self) { return (Val)(false);
}
public static Val FlameRun_14_gust(Val self) { return default(Val);
}
public static Val FlameRun_14_targets(Val self, Val consider_29) { Val G_30 = J.Get(self, N.G, ref S[166]);
Val p_31 = J.Get(J.Get(G_30, N.player, ref S[167]), N.pos, ref S[168]);
if ((J.T(J.Get(self, N.on, ref S[169])) && J.Eq(J.Get(J.Get(G_30, N.spells, ref S[170]), N.kind, ref S[171]), (Val)("terra")))) { double x_32 = J.Xn(p_31, ref S[172]);
double z_33 = (J.Zn(p_31, ref S[173]) + 3.6d);
_ = J.C(consider_29, (Val)new Three.Vector3(x_32, (M_world.groundAt_145(x_32, z_33, (J.Yn(p_31, ref S[174]) + 3d)) + 0.2d), z_33), 1.6d);
}
return default(Val);
}
public static Val FlameRun_14_solidHit(Val self) { return (Val)(false);
}
public static Val FlameRun_14_pound(Val self) { return default(Val);
}
public static Val FlameRun_14_waterAt(Val self, Val pos_34, Val r_35) { if ((J.T(J.Get(self, N.on, ref S[175])) && (J.N(J.M(J.Get(J.Get(self, N.g, ref S[179]), N.position, ref S[180]), N.distanceTo, ref S[181], pos_34)) < J.N(r_35)))) { _ = J.Set(self, N.k, ref S[183], Lib.Min(J.N(J.Get(self, N.k, ref S[182])), 0.15d));
}
return (Val)(false);
}
public static Val FlameRun_14_interact(Val self, Val p_36) { Val G_37 = J.Get(self, N.G, ref S[184]);
if (!J.Eq(J.Get(G_37, N.level, ref S[185]), (Val)("rime"))) { return Val.Null;
}
if (((!J.T(J.Get(J.Get(self, N.S, ref S[186]), N.terra, ref S[187])) && J.T(J.M(J.Get(J.Get(J.Get(G_37, N.loss, ref S[188]), N.S, ref S[189]), N.wisps, ref S[190]), N.includes, ref S[191], "terra"))) && (J.N(J.M(p_36, N.distanceTo, ref S[194], J.Get(self, N.drift, ref S[195]))) < 4d))) { return J.O(L3, "<span class=\"btn x\">X</span> Dig Terra out", J.F0((_19) => J.M(self, N.dig, ref S[196])));
}
if (((J.T(J.Get(self, N.due, ref S[197])) && !J.T(J.Get(self, N.on, ref S[198]))) && (J.N(J.M(p_36, N.distanceTo, ref S[202], J.Get(J.Get(self, N.fire, ref S[203]), N.pos, ref S[204]))) < 6.5d))) { return J.O(L3, "<span class=\"btn x\">X</span> Take a flame", J.F0((_20) => J.M(self, N.take, ref S[205])));
}
return ((J.T(J.Get(self, N.on, ref S[206])) && (J.N(J.M(p_36, N.distanceTo, ref S[211], J.Get(J.Get(J.Get(G_37, N.heartOf, ref S[212]), N.rime, ref S[213]), N.pos, ref S[214]))) < 5d)) ? J.O(L3, "<span class=\"btn x\">X</span> Light the beacon", J.F0((_21) => J.M(self, N.give, ref S[215]))) : Val.Null);
}
public static Val FlameRun_14_dig(Val self) { Val G_38 = J.Get(self, N.G, ref S[216]);
_ = J.Set(J.Get(self, N.S, ref S[218]), N.terra, ref S[219], 1d);
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.drift, ref S[220]), J.O(L2, 70d, 16054527d, 8d, 1d, 0.7d, 6d));
_ = J.M(J.Get(J.Get(J.Get(J.Get(G_38, N.wisps, ref S[221]), N.terra, ref S[222]), N.obj, ref S[223]), N.position, ref S[224]), N.copy, ref S[225], J.Get(self, N.drift, ref S[226]));
_ = J.M(J.Get(G_38, N.loss, ref S[227]), N.back, ref S[228], "terra");
_ = J.M(J.Get(G_38, N.ui, ref S[229]), N.call, ref S[230], "Ember", "Terra! It says it wasn't cold and it wasn't waiting. It was a bit waiting.", 5d);
_ = J.M(J.Get(G_38, N.ui, ref S[231]), N.objective, ref S[232], "Light the three watchfires of Rimehollow &nbsp; 0 / 3", 12d);
_ = J.Set(J.Get(self, N.heap, ref S[234]), N.visible, ref S[235], false);
_ = J.M(G_38, N.save, ref S[236]);
return default(Val);
}
public static Val FlameRun_14_mound(Val self) { Val m_39 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1.7d, 20d, 12d), J.M(J.Get(J.Get(J.Get(self, N.G, ref S[237]), N.rime, ref S[238]), N.iceMat, ref S[239]), N.clone, ref S[240]));
_ = J.M(J.Get(J.Get(m_39, N.material, ref S[241]), N.color, ref S[242]), N.setHex, ref S[243], 16054527d);
_ = J.M(J.Get(J.Get(m_39, N.material, ref S[244]), N.emissive, ref S[245]), N.setHex, ref S[246], 0d);
_ = J.Set(J.Get(m_39, N.scale, ref S[248]), N.y, ref S[249], 0.62d);
_ = J.Set(J.Get(self, N.drift, ref S[255]), N.y, ref S[256], M_world.groundAt_145(J.Xn(J.Get(self, N.drift, ref S[251]), ref S[252]), J.Zn(J.Get(self, N.drift, ref S[253]), ref S[254]), 60d));
_ = J.M(J.Get(m_39, N.position, ref S[257]), N.copy, ref S[258], J.Get(self, N.drift, ref S[259]));
_ = J.Set(J.Get(m_39, N.userData, ref S[261]), N.level, ref S[262], "rime");
_ = J.Set(J.Get(m_39, N.userData, ref S[264]), N.crisp, ref S[265], true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[266]), N.scene, ref S[267]), N.add, ref S[268], m_39);
return m_39;
}
public static Val FlameRun_14_update(Val self, Val dt_40) { Val p_43 = default(Val);
Val G_41 = J.Get(self, N.G, ref S[269]);
Val pl_42 = J.Get(G_41, N.player, ref S[270]);
p_43 = J.Get(pl_42, N.pos, ref S[271]);
_ = J.Set(G_41, N.slowMul, ref S[272], 1d);
if (!J.T(J.Get(self, N.heap, ref S[273]))) { _ = J.Set(self, N.heap, ref S[275], J.M(self, N.mound, ref S[274]));
}
if (!J.Eq(J.Get(G_41, N.level, ref S[276]), (Val)("rime"))) { if (J.T(J.Get(self, N.on, ref S[277]))) { _ = J.M(self, N.end, ref S[278]);
}
return default(Val);
}
_ = J.Set(self, N.t, ref S[280], J.Add(J.Get(self, N.t, ref S[279]), dt_40));
Val buried_44 = (J.T(out Val t23, (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[281]), N.terra, ref S[282])))) ? J.M(J.Get(J.Get(J.Get(G_41, N.loss, ref S[283]), N.S, ref S[284]), N.wisps, ref S[285]), N.includes, ref S[286], "terra") : t23);
_ = J.Set(J.Get(self, N.heap, ref S[288]), N.visible, ref S[289], buried_44);
if (J.T(buried_44)) { Val w_52 = J.Get(J.Get(G_41, N.wisps, ref S[290]), N.terra, ref S[291]);
_ = J.Set(J.Tmp(out Val t25, J.M(J.Get(w_52, N.home, ref S[292]), N.copy, ref S[293], J.Get(self, N.drift, ref S[294]))), N.y, ref S[296], (J.Yn(t25, ref S[295]) + 1.25d));
_ = J.M(J.Get(J.Get(w_52, N.obj, ref S[297]), N.position, ref S[298]), N.copy, ref S[299], J.Get(w_52, N.home, ref S[300]));
_ = J.Set(J.Get(w_52, N.obj, ref S[302]), N.visible, ref S[303], true);
if (((!J.T(J.Get(self, N.hey, ref S[304])) && (J.N(J.M(p_43, N.distanceTo, ref S[307], J.Get(self, N.drift, ref S[308]))) < 22d)) && !J.T(J.Get(J.Get(G_41, N.voyage, ref S[309]), N.travel, ref S[310])))) { _ = J.Set(self, N.hey, ref S[311], 1d);
_ = J.M(J.Get(G_41, N.ui, ref S[312]), N.call, ref S[313], "Ember", "Is that Terra? It's up to its neck!", 4d);
}
}
if (!J.T(J.Get(self, N.on, ref S[314]))) { return default(Val);
}
if (((J.Gn(self, N.sayT, ref S[316]) > 0d) && (J.Set(self, N.sayT, ref S[320], (J.Gn(self, N.sayT, ref S[319]) - J.N(dt_40))) <= 0d))) { _ = J.M(J.Get(G_41, N.ui, ref S[321]), N.call, ref S[322], "Ember", "It's Lark! She's coming! Go, go, go!", 4d);
}
if ((J.Gn(pl_42, N.hp, ref S[324]) <= 0d)) { _ = J.M(self, N.end, ref S[325]);
return default(Val);
}
_ = J.Set(G_41, N.slowMul, ref S[326], 0.8d);
_ = J.M(J.Get(self, N.lark, ref S[327]), N.update, ref S[328], dt_40);
Val R_45 = J.Get(G_41, N.rime, ref S[329]);
bool blow_46 = ((J.N(J.Get(self, N.t, ref S[331])) % 6.4d) > 3.2d);
bool cover_47(Val q_53, double r_54) => (((J.Zn(q_53, ref S[334]) > J.Zn(p_43, ref S[335])) && ((J.Zn(q_53, ref S[338]) - J.Zn(p_43, ref S[339])) < 5.5d)) && (Math.Abs((J.Xn(q_53, ref S[342]) - J.Xn(p_43, ref S[343]))) < (r_54 + 0.6d)));
Val calm_48 = (J.T(out Val t27, J.M(J.Get(R_45, N.stones, ref S[344]), N.some, ref S[345], J.F1((_26, s_55) => (Val)(cover_47(s_55, 2.4d))))) ? t27 : J.M(J.Get(J.Get(G_41, N.spells, ref S[346]), N.pillars, ref S[347]), N.some, ref S[348], J.F1((_27, s_56) => (Val)(((J.Yn(p_43, ref S[351]) < (J.N(J.Get(s_56, N.top, ref S[352])) - 0.5d)) && cover_47(s_56, J.Gn(s_56, N.r, ref S[353])))))));
bool wind_49 = (blow_46 && !J.T(calm_48));
if (!J.Eq((Val)(blow_46), J.Get(self, N.was, ref S[354]))) { _ = J.Set(self, N.was, ref S[355], blow_46);
if (blow_46) { _ = M_audio.sfx_20((Val)("glide"), default(Val));
_ = M_input.rumble_8(0.3d, 0.2d, 300d);
_ = J.M(G_41, N.hintOnce, ref S[356], "flame-wind", "The wind is eating the flame. Get behind a stone, or raise one with Terra. A lit fire bowl feeds it.", 8d);
}
}
if ((wind_49 && !J.T(J.Get(pl_42, N.frozen, ref S[357])))) { _ = J.Set(p_43, N.z, ref S[360], (J.Zn(p_43, ref S[358]) - ((PUSH_13 * J.N(dt_40)) * (J.T(J.Get(pl_42, N.grounded, ref S[359])) ? 1d : 1.3d))));
}
if (blow_46) { { double i_57 = 0d;
for (; (i_57 < 3d); i_57++) { { if ((Lib.Random() < (J.N(dt_40) * 60d))) { _ = M_fx.spawn_19(J.M(v_10, N.set, ref S[361], (J.Xn(p_43, ref S[362]) + ((Lib.Random() - 0.5d) * 34d)), (J.Yn(p_43, ref S[363]) + (Lib.Random() * 6d)), (J.Zn(p_43, ref S[364]) + 16d)), J.O(L4, 0d, 0d, (-34d)), J.O(L5, 15266559d, 1d, 0.5d, 0d));
}
} } }
}
Val fed_50 = J.M(J.Get(R_45, N.bowls, ref S[365]), N.some, ref S[366], J.F1((_28, b_58) => (J.T(out Val t29, J.Get(b_58, N.lit, ref S[367])) ? (Val)((Lib.Hypot((J.Xn(J.Get(b_58, N.pos, ref S[374]), ref S[375]) - J.Xn(p_43, ref S[376])), (J.Zn(J.Get(b_58, N.pos, ref S[377]), ref S[378]) - J.Zn(p_43, ref S[379]))) < 4.6d)) : t29)));
_ = J.Set(self, N.k, ref S[382], (J.T(fed_50) ? Lib.Min(1d, J.N(J.Add(J.Get(self, N.k, ref S[380]), (Val)((J.N(dt_40) * 0.9d))))) : (J.N(J.Get(self, N.k, ref S[381])) - ((J.N(dt_40) / LIFE_11) * (wind_49 ? GUST_12 : 1d)))));
_ = J.Set(R_45, N.warmth, ref S[385], Lib.Max(J.Gn(R_45, N.warmth, ref S[383]), (0.5d + (J.N(J.Get(self, N.k, ref S[384])) * 0.5d))));
{ Arr t30 = J.It(J.Get(R_45, N.bowls, ref S[386])); for (int it30 = 0; it30 < t30.n; it30++) { Val b_59 = t30.a[it30];
{ if ((J.T(J.Get(b_59, N.lit, ref S[387])) && (Lib.Hypot((J.Xn(J.Get(b_59, N.pos, ref S[400]), ref S[401]) - J.Xn(J.Get(J.Get(J.Get(self, N.lark, ref S[402]), N.a, ref S[403]), N.pos, ref S[404]), ref S[405])), (J.Zn(J.Get(b_59, N.pos, ref S[406]), ref S[407]) - J.Zn(J.Get(J.Get(J.Get(self, N.lark, ref S[408]), N.a, ref S[409]), N.pos, ref S[410]), ref S[411]))) < 7d))) { _ = J.M(b_59, N.snuff, ref S[412]);
_ = J.Set(b_59, N.life, ref S[413], 0d);
_ = M_audio.sfx_20((Val)("burn"), 0.5d);
}
} } }
if ((((J.T(J.Get(J.Get(self, N.lark, ref S[414]), N.on, ref S[415])) && J.T(J.Get(J.Get(self, N.fire, ref S[416]), N.lit, ref S[417]))) && (J.N(J.Get(J.Get(self, N.lark, ref S[420]), N.t, ref S[421])) > 0.4d)) && (J.Zn(J.Get(J.Get(J.Get(self, N.lark, ref S[429]), N.a, ref S[430]), N.pos, ref S[431]), ref S[432]) > (J.Zn(J.Get(J.Get(self, N.fire, ref S[433]), N.pos, ref S[434]), ref S[435]) - 3d)))) { _ = J.M(J.Get(self, N.fire, ref S[436]), N.snuff, ref S[437]);
_ = M_audio.sfx_20((Val)("burn"), 0.6d);
}
double s_51 = (0.55d + (J.N(J.Get(self, N.k, ref S[438])) * 0.9d));
_ = J.M(J.Get(J.Get(self, N.g, ref S[439]), N.position, ref S[440]), N.set, ref S[441], (J.Xn(p_43, ref S[442]) + (Lib.Sin(J.Gn(pl_42, N.yaw, ref S[443])) * 0.5d)), (J.Yn(p_43, ref S[444]) + 2.25d), (J.Zn(p_43, ref S[445]) + (Lib.Cos(J.Gn(pl_42, N.yaw, ref S[446])) * 0.5d)));
_ = J.M(J.Get(J.Get(self, N.fl, ref S[447]), N.scale, ref S[448]), N.set, ref S[449], (2.6d * s_51), ((3.6d * s_51) * (0.9d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[450])) * 17d)) * 0.12d))), 1d);
_ = J.M(J.Get(J.Get(self, N.hot, ref S[451]), N.scale, ref S[452]), N.setScalar, ref S[453], (1.1d * s_51));
if ((Lib.Random() < ((J.N(dt_40) * 40d) * s_51))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.g, ref S[454]), N.position, ref S[455]), J.O(L4, 0d, 2.4d, (wind_49 ? (-9d) : 0d)), J.O(L6, 16752704d, 0.5d, 0.4d));
}
if (((J.N(J.Get(self, N.k, ref S[457])) < 0.3d) && !J.T(J.Get(self, N.low, ref S[458])))) { _ = J.Set(self, N.low, ref S[459], 1d);
_ = J.M(J.Get(G_41, N.ui, ref S[460]), N.call, ref S[461], "Ember", "It's going out! Find a bowl! I'll light it!", 3d);
}
if ((J.N(J.Get(self, N.k, ref S[463])) > 0.7d)) { _ = J.Set(self, N.low, ref S[464], 0d);
}
if ((J.N(J.Get(self, N.k, ref S[466])) <= 0d)) { _ = J.M(self, N.lost, ref S[467], 0d);
} else if ((J.T(J.Get(self, N.on, ref S[468])) && (J.N(J.M(p_43, N.distanceTo, ref S[473], J.Get(J.Get(J.Get(G_41, N.heartOf, ref S[474]), N.rime, ref S[475]), N.pos, ref S[476]))) < 3.4d))) { _ = J.M(self, N.give, ref S[477]);
}

return default(Val);
}
}
}
