// Written by unity/tools/translate from src/loss.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_loss {
static readonly Site[] S = new Site[1137];
static readonly Lit L0 = new Lit(N.P, N.A, N.R, N.T, N.Y);
static readonly Lit L1 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L2 = new Lit(N.size, N.vertexColors, N.transparent, N.depthWrite, N.fog, N.blending);
static readonly Lit L3 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L4 = new Lit(N.x, N.y, N.z);
static readonly Lit L5 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L7 = new Lit(N.gale, N.terra, N.tide);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L9 = new Lit(N.html, N.act);
static readonly Lit L10 = new Lit(N.t, N.at);
public static Val v_17;
public static Val FIRST_18;
public static Val HOME_19;
public static Val LET_20;
public static readonly Cls Loss_21 = new Cls("Loss");
static Arr kept189;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_17 = default(Val); FIRST_18 = default(Val); HOME_19 = default(Val); LET_20 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_levels.Init();
M_kin.Init();
M_cast.Init();
M_road.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_17 = (Val)new Three.Vector3();
FIRST_18 = J.M(M_road.PIECES_20, N.slice, ref S[0], 0d, 9d);
HOME_19 = J.M(M_road.PIECES_20, N.slice, ref S[1], 0d, 10d);
LET_20 = J.O(L0, J.A(J.A(0d, 0d, 0d, 1.4d), J.A(0d, 1.4d, 0.8d, 1.3d), J.A(0.8d, 1.3d, 0.8d, 0.75d), J.A(0.8d, 0.75d, 0d, 0.65d)), J.A(J.A(0d, 0d, 0.45d, 1.4d), J.A(0.45d, 1.4d, 0.9d, 0d), J.A(0.18d, 0.5d, 0.72d, 0.5d)), J.A(J.A(0.8d, 0d, 0.8d, 1.4d), J.A(0.8d, 1.4d, 0d, 1.3d), J.A(0d, 1.3d, 0d, 0.75d), J.A(0d, 0.75d, 0.8d, 0.65d), J.A(0.5d, 0.68d, 0d, 0d)), J.A(J.A(0d, 1.4d, 0.9d, 1.4d), J.A(0.45d, 1.4d, 0.45d, 0d)), J.A(J.A(0d, 1.4d, 0.45d, 0.7d), J.A(0.9d, 1.4d, 0.45d, 0.7d), J.A(0.45d, 0.7d, 0.45d, 0d)));
Loss_21.Setup(default(Val));
Loss_21.ctor = (Fn)J.F1(Loss_21_ctor).o;
Loss_21.Getter(N.on, J.F0(Loss_21_get_on));
Loss_21.Method(N.canSup, J.F0(Loss_21_canSup));
Loss_21.Method(N.due, J.F0(Loss_21_due));
Loss_21.Method(N.at, J.F1(Loss_21_at));
Loss_21.Method(N.gone, J.F0(Loss_21_gone));
Loss_21.Getter(N.still, J.F0(Loss_21_get_still));
Loss_21.Method(N.put, J.F4(Loss_21_put));
Loss_21.Method(N.hide, J.F1(Loss_21_hide));
Loss_21.Method(N.empty, J.F0(Loss_21_empty));
Loss_21.Method(N.supper, J.F0(Loss_21_supper));
Loss_21.Method(N.seat, J.F2(Loss_21_seat));
Loss_21.Method(N.rocket, J.F0(Loss_21_rocket));
Loss_21.Method(N.letters, J.F0(Loss_21_letters));
Loss_21.Method(N.skyStep, J.F1(Loss_21_skyStep));
Loss_21.Method(N.swing, J.F1(Loss_21_swing));
Loss_21.Method(N.party, J.F0(Loss_21_party));
Loss_21.Method(N.crowd, J.F2(Loss_21_crowd));
Loss_21.Method(N.run, J.F0(Loss_21_run));
Loss_21.Method(N.ring, J.F0(Loss_21_ring));
Loss_21.Method(N.runStep, J.F1(Loss_21_runStep));
Loss_21.Method(N.orbit, J.F1(Loss_21_orbit));
Loss_21.Method(N.thief, J.F0(Loss_21_thief));
Loss_21.Method(N.lose, J.F1(Loss_21_lose));
Loss_21.Method(N.back, J.F1(Loss_21_back));
Loss_21.Method(N.goneStep, J.F1(Loss_21_goneStep));
Loss_21.Method(N.letterBox, J.F0(Loss_21_letterBox));
Loss_21.Method(N.finish, J.F0(Loss_21_finish));
Loss_21.Method(N.fireAt, J.F0(Loss_21_fireAt));
Loss_21.Method(N.waterAt, J.F0(Loss_21_waterAt));
Loss_21.Method(N.gust, J.F0(Loss_21_gust));
Loss_21.Method(N.targets, J.F0(Loss_21_targets));
Loss_21.Method(N.solidHit, J.F0(Loss_21_solidHit));
Loss_21.Method(N.pound, J.F0(Loss_21_pound));
Loss_21.Method(N.interact, J.F1(Loss_21_interact));
Loss_21.Method(N.talk, J.F0(Loss_21_talk));
Loss_21.Method(N.next, J.F0(Loss_21_next));
Loss_21.Method(N.update, J.F1(Loss_21_update));
return default(Val);
}
public static Val Loss_21_ctor(Val self, Val G_22) { _ = J.Set(self, N.G, ref S[2], G_22);
Val s_23 = J.Get(G_22, N.state, ref S[3]);
_ = J.Set(self, N.t, ref S[4], 0d);
_ = J.Set(self, N.S, ref S[7], J.Set(s_23, N.loss, ref S[6], (Val)J.O0().Put(N.supper, 0d).Put(N.party, 0d).Put(N.done, 0d).Put(N.taken, J.A()).Put(N.wisps, J.A()).Spread((J.T(out Val t1, J.Get(s_23, N.loss, ref S[5])) ? t1 : (Val)J.O0()))));
if ((J.T(J.Get(s_23, N.sunEnd, ref S[8])) && !J.T(J.Get(J.Get(self, N.S, ref S[9]), N.done, ref S[10])))) { _ = J.Set(J.Get(self, N.S, ref S[18]), N.supper, ref S[19], J.Set(J.Get(self, N.S, ref S[16]), N.done, ref S[17], J.Set(J.Get(self, N.S, ref S[14]), N.old, ref S[15], 1d)));
}
_ = J.Set(self, N.mode, ref S[20], Val.Null);
_ = J.Set(self, N.ch, ref S[21], J.A());
_ = J.Set(self, N.gloom, ref S[22], 0d);
_ = J.Set(self, N.frame, ref S[23], Val.Null);
_ = J.Set(self, N.bed, ref S[24], M_world.P_147((Val)("home"), 0.6d, 2.2d, 0d));
Val lark_24 = J.Set(self, N.lark, ref S[27], J.New((Val)M_kin.Actor_24, "lark", J.Get(self, N.bed, ref S[25]), J.Get(G_22, N.scene, ref S[26]), "home"));
Val june_25 = J.Set(self, N.june, ref S[30], J.New((Val)M_kin.Actor_24, "juniper", J.Get(self, N.bed, ref S[28]), J.Get(G_22, N.scene, ref S[29]), "home"));
_ = J.Set(J.Get(lark_24, N.model, ref S[32]), N.visible, ref S[33], false);
_ = J.Set(J.Get(J.Get(lark_24, N.flame, ref S[36]), N.g, ref S[37]), N.visible, ref S[38], false);
_ = J.Set(J.Get(june_25, N.model, ref S[40]), N.visible, ref S[41], false);
_ = J.M(J.Get(june_25, N.person, ref S[42]), N.wear, ref S[43], J.M(J.Get(J.Get(G_22, N.lands, ref S[44]), N.holl, ref S[45]), N.coat, ref S[46]));
Val g_26 = J.M((Val)new Three.CircleGeometry(1d, 28d), N.rotateX, ref S[47], ((-Math.PI) / 2d));
Val m_27 = (Val)new Three.Mesh(g_26, (Val)new Three.MeshBasicMaterial(J.O(L1, 1054732d, true, 0.32d, false, true, (-3d), (-3d))));
_ = J.M(J.Get(m_27, N.scale, ref S[48]), N.set, ref S[49], 0.55d, 1d, 1.05d);
_ = J.Set(J.Get(m_27, N.rotation, ref S[51]), N.y, ref S[52], 2.3d);
_ = J.Set(J.Tmp(out Val t9, J.M(J.Get(m_27, N.position, ref S[53]), N.copy, ref S[54], J.Get(self, N.bed, ref S[55]))), N.y, ref S[57], (J.Yn(t9, ref S[56]) + 0.05d));
_ = J.Set(J.Get(m_27, N.userData, ref S[59]), N.crisp, ref S[60], true);
_ = J.Set(J.Get(m_27, N.userData, ref S[62]), N.level, ref S[63], "home");
_ = J.M(J.Get(G_22, N.scene, ref S[64]), N.add, ref S[65], m_27);
_ = J.Set(self, N.dent, ref S[66], m_27);
if ((J.T(J.Get(J.Get(self, N.S, ref S[67]), N.done, ref S[68])) && !J.T(J.Get(J.Get(self, N.S, ref S[69]), N.old, ref S[70])))) { _ = J.M(self, N.empty, ref S[71]);
}
return default(Val);
}
public static Val Loss_21_get_on(Val self) { return (Val)(!!J.T(J.Get(self, N.mode, ref S[72])));
}
public static Val Loss_21_canSup(Val self) { Val s_28 = default(Val);
s_28 = J.Get(J.Get(self, N.G, ref S[73]), N.state, ref S[74]);
return (J.T(out Val t12, (J.T(out Val t13, (Val)(!J.T(J.Get(J.Get(self, N.S, ref S[75]), N.supper, ref S[76])))) ? J.M(FIRST_18, N.every, ref S[77], J.F1((_4, q_29) => M_road.hasPiece_22(s_28, q_29))) : t13)) ? (Val)(!J.T(J.M(J.Get(J.Get(self, N.G, ref S[78]), N.road, ref S[79]), N.waiting, ref S[80]))) : t12);
}
public static Val Loss_21_due(Val self) { return (Val)((!!J.T(J.Get(J.Get(self, N.S, ref S[81]), N.supper, ref S[82])) && !J.T(J.Get(J.Get(self, N.S, ref S[83]), N.done, ref S[84]))));
}
public static Val Loss_21_at(Val self, Val who_30) { return ((J.Eq(who_30, (Val)("lark")) && J.T(J.Get(J.Get(J.Get(self, N.lark, ref S[85]), N.model, ref S[86]), N.visible, ref S[87]))) ? J.Get(J.Get(self, N.lark, ref S[88]), N.pos, ref S[89]) : ((J.Eq(who_30, (Val)("juniper")) && J.T(J.Get(J.Get(J.Get(self, N.june, ref S[90]), N.model, ref S[91]), N.visible, ref S[92]))) ? J.Get(J.Get(self, N.june, ref S[93]), N.pos, ref S[94]) : Val.Null));
}
public static Val Loss_21_gone(Val self) { return (Val)(((!!J.T(J.Get(J.Get(self, N.S, ref S[95]), N.done, ref S[96])) && !J.T(J.Get(J.Get(self, N.S, ref S[97]), N.old, ref S[98]))) && !J.T(J.Get(J.Get(J.Get(self, N.G, ref S[99]), N.state, ref S[100]), N.sunEnd, ref S[101]))));
}
public static Val Loss_21_get_still(Val self) { return (Val)((((J.Eq(J.Get(self, N.mode, ref S[102]), (Val)("supper")) || J.Eq(J.Get(self, N.mode, ref S[103]), (Val)("rocket"))) || J.Eq(J.Get(self, N.mode, ref S[104]), (Val)("going"))) || J.Eq(J.Get(self, N.mode, ref S[105]), (Val)("gone"))));
}
public static Val Loss_21_put(Val self, Val a_31, Val p_32, Val look_33, Val p9_3) { Val lv_34 = J.Def(p9_3) ? p9_3 : (Val)("home");
_ = J.M(J.Get(a_31, N.pos, ref S[106]), N.copy, ref S[107], p_32);
_ = J.Set(J.Get(a_31, N.pos, ref S[112]), N.y, ref S[113], M_world.groundAt_144(J.Xn(p_32, ref S[109]), J.Zn(p_32, ref S[110]), (J.Yn(p_32, ref S[111]) + 3d)));
if (J.T(look_33)) { _ = J.Set(a_31, N.yaw, ref S[118], Lib.Atan2((J.Xn(look_33, ref S[114]) - J.Xn(p_32, ref S[115])), (J.Zn(look_33, ref S[116]) - J.Zn(p_32, ref S[117]))));
}
_ = J.Set(a_31, N.lv, ref S[119], lv_34);
_ = J.Set(J.Get(J.Get(a_31, N.model, ref S[122]), N.userData, ref S[123]), N.level, ref S[124], lv_34);
_ = J.Set(a_31, N.watch, ref S[125], false);
_ = J.Set(J.Get(a_31, N.model, ref S[127]), N.visible, ref S[128], true);
_ = J.M(J.Get(J.Get(a_31, N.model, ref S[129]), N.position, ref S[130]), N.copy, ref S[131], J.Get(a_31, N.pos, ref S[132]));
_ = J.M(a_31, N.play, ref S[133], "Idle");
if (J.T(J.Get(a_31, N.flame, ref S[134]))) { _ = J.Set(J.Get(J.Get(J.Get(a_31, N.flame, ref S[138]), N.g, ref S[139]), N.userData, ref S[140]), N.level, ref S[141], lv_34);
_ = J.Set(J.Get(J.Get(a_31, N.flame, ref S[144]), N.g, ref S[145]), N.visible, ref S[146], true);
}
_ = M_levels.placeNew_13(J.Get(a_31, N.model, ref S[147]));
if (J.T(J.Get(a_31, N.flame, ref S[148]))) { _ = M_levels.placeNew_13(J.Get(J.Get(a_31, N.flame, ref S[149]), N.g, ref S[150]));
}
return default(Val);
}
public static Val Loss_21_hide(Val self, Val a_35) { _ = J.Set(J.Get(a_35, N.model, ref S[152]), N.visible, ref S[153], false);
if (J.T(J.Get(a_35, N.flame, ref S[154]))) { _ = J.Set(J.Get(J.Get(a_35, N.flame, ref S[157]), N.g, ref S[158]), N.visible, ref S[159], false);
}
return default(Val);
}
public static Val Loss_21_empty(Val self) { Val G_36 = J.Get(self, N.G, ref S[160]);
Val k_37 = J.Get(G_36, N.keeper, ref S[161]);
if (J.T(J.Get(M_world.world_169, N.beams, ref S[162]))) { _ = J.Set(J.Get(M_world.world_169, N.beams, ref S[164]), N.visible, ref S[165], false);
}
if (J.T(J.Get(G_36, N.lampGlow, ref S[166]))) { _ = J.Set(J.Get(G_36, N.lampGlow, ref S[168]), N.visible, ref S[169], false);
}
_ = J.Set(J.Get(k_37, N.model, ref S[171]), N.visible, ref S[172], false);
if (J.T(J.Get(k_37, N.flame, ref S[173]))) { _ = J.Set(J.Get(J.Get(k_37, N.flame, ref S[176]), N.g, ref S[177]), N.visible, ref S[178], false);
}
_ = J.Set(G_36, N.absent, ref S[179], true);
return default(Val);
}
public static Val Loss_21_supper(Val self) { Val G_38 = J.Get(self, N.G, ref S[180]);
Val pl_39 = J.Get(G_38, N.player, ref S[181]);
Val b_40 = J.Get(self, N.bed, ref S[182]);
Val k_41 = J.Get(G_38, N.keeper, ref S[183]);
_ = J.Set(self, N.mode, ref S[184], "supper");
_ = J.Set(self, N.gloom, ref S[185], 0.85d);
_ = J.Set(self, N.keep, ref S[188], J.M(J.Get(k_41, N.pos, ref S[186]), N.clone, ref S[187]));
_ = J.Set(G_38, N.hang, ref S[189], self);
_ = J.M(J.Get(pl_39, N.pos, ref S[190]), N.copy, ref S[191], b_40);
_ = J.M(J.Get(pl_39, N.vel, ref S[192]), N.set, ref S[193], 0d, 0d, 0d);
Val s_42 = J.M(J.M(b_40, N.clone, ref S[194]), N.add, ref S[195], (Val)new Three.Vector3(1.5d, 0d, (-0.75d)));
_ = J.Set(s_42, N.y, ref S[199], M_world.groundAt_144(J.Xn(s_42, ref S[196]), J.Zn(s_42, ref S[197]), (J.Yn(b_40, ref S[198]) + 2d)));
_ = J.M(J.Get(k_41, N.pos, ref S[200]), N.copy, ref S[201], s_42);
_ = J.M(J.Get(J.Get(k_41, N.model, ref S[202]), N.position, ref S[203]), N.copy, ref S[204], s_42);
_ = J.Set(J.Get(J.Get(k_41, N.model, ref S[211]), N.rotation, ref S[212]), N.y, ref S[213], Lib.Atan2((J.Xn(b_40, ref S[207]) - J.Xn(s_42, ref S[208])), (J.Zn(b_40, ref S[209]) - J.Zn(s_42, ref S[210]))));
_ = J.M(self, N.seat, ref S[214], k_41, true);
_ = J.M(J.Get(G_38, N.story, ref S[215]), N.scene, ref S[216], J.A(J.A("ember", "You left a dent! There's a dent in the grass and it's shaped like you!"), J.A("sable", "Leave him alone, Ember. He was very tired.", "That roof still leaks, you know. You only did half.", "Does anyone want more soup?"), J.A("ember", "You always do that."), J.A("sable", "Do what?"), J.A("ember", "Soup."), J.A("sable", "I couldn't get my lantern to light that night. I'd found a hot little stone in the yard, so I put that in. Still nothing.", "And you came down off my roof and lit it for me. I could see it was taking everything you had.", "I could have stopped you. I held the lantern still.", "That's why you slept so long. I'm so sorry."), J.A("ember", "He's holding his bowl out. I think he wants more.", "Can we watch the morning from here? When there is one? All three of us?"), J.A("sable", "I'll bring a blanket.", "Listen, there's something else. About the sun. I should've...")), J.F0((_13) => J.M(self, N.rocket, ref S[217])));
return default(Val);
}
public static Val Loss_21_seat(Val self, Val k_43, Val on_44) { Val c_45 = J.M(M_cast.animations_24(), N.find, ref S[218], J.F1((_15, a_47) => (Val)(J.Eq(J.Get(a_47, N.name, ref S[219]), (Val)("Sit_Floor_Idle")))));
if (!J.T(c_45)) { return default(Val);
}
Val a_46 = (J.T(out Val t29, J.Get(self, N.sit, ref S[220])) ? t29 : (Val)J.Set(self, N.sit, ref S[223], J.M(J.Get(k_43, N.mixer, ref S[221]), N.clipAction, ref S[222], c_45)));
if (J.T(on_44)) { _ = J.M(J.M(a_46, N.reset, ref S[224]), N.play, ref S[225]);
_ = J.M(J.Get(k_43, N.idle, ref S[226]), N.stop, ref S[227]);
} else { _ = J.M(a_46, N.stop, ref S[228]);
_ = J.M(J.M(J.Get(k_43, N.idle, ref S[229]), N.reset, ref S[230]), N.play, ref S[231]);
}
if (J.T(J.Get(k_43, N.staff, ref S[232]))) { _ = J.Set(J.Get(k_43, N.staff, ref S[234]), N.visible, ref S[235], !J.T(on_44));
}
if (J.T(J.Get(k_43, N.flame, ref S[236]))) { _ = J.M(J.Get(J.Get(J.Get(k_43, N.flame, ref S[237]), N.g, ref S[238]), N.scale, ref S[239]), N.setScalar, ref S[240], (J.T(on_44) ? 0.001d : 1d));
}
return default(Val);
}
public static Val Loss_21_rocket(Val self) { Val G_48 = J.Get(self, N.G, ref S[241]);
_ = J.Set(self, N.mode, ref S[242], "rocket");
_ = J.Set(self, N.t, ref S[243], 0d);
_ = J.M(J.Get(G_48, N.ui, ref S[244]), N.showHud, ref S[245], false);
Val d_49 = J.Set(self, N.sky, ref S[247], J.M((Val)new Three.Vector3(0.5d, 0d, 0.87d), N.normalize, ref S[246]));
Val b_50 = J.Get(self, N.bed, ref S[248]);
_ = J.Set(self, N.word, ref S[253], J.M(J.M(J.M(b_50, N.clone, ref S[249]), N.addScaledVector, ref S[250], d_49, 92d), N.setY, ref S[251], (J.Yn(b_50, ref S[252]) + 38d)));
_ = J.Set(self, N.eye, ref S[257], J.M(J.M(J.M(b_50, N.clone, ref S[254]), N.addScaledVector, ref S[255], d_49, (-4.4d)), N.add, ref S[256], (Val)new Three.Vector3(0.75d, 0d, (-0.38d))));
_ = J.Set(J.Get(self, N.eye, ref S[265]), N.y, ref S[266], Lib.Max((J.Yn(b_50, ref S[259]) + 1.3d), (M_world.groundAt_144(J.Xn(J.Get(self, N.eye, ref S[260]), ref S[261]), J.Zn(J.Get(self, N.eye, ref S[262]), ref S[263]), (J.Yn(b_50, ref S[264]) + 3d)) + 1.1d)));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
return default(Val);
}
public static Val Loss_21_letters(Val self) { Val r_53 = default(Val);
Val pts_54 = default(Val);
Val col_55 = default(Val);
Val c_56 = default(Val);
Val H_57 = default(Val);
Val G_51 = J.Get(self, N.G, ref S[267]);
Val d_52 = J.Get(self, N.sky, ref S[268]);
r_53 = (Val)new Three.Vector3((-J.Zn(d_52, ref S[269])), 0d, J.X(d_52, ref S[270]));
pts_54 = J.A();
col_55 = J.A();
c_56 = (Val)new Three.Color();
H_57 = J.A(16765024d, 16743002d, 8048895d, 16751312d, 10154122d);
_ = J.M((Val)J.A0().AddAll((Val)("PARTY")), N.forEach, ref S[271], J.F2((_18, ch_60, i_61) => { _ = J.M(c_56, N.setHex, ref S[272], J.GetK(H_57, i_61));
{ Arr t32 = J.It(J.GetK(LET_20, ch_60)); for (int it32 = 0; it32 < t32.n; it32++) { Val x0_62 = J.At(t32.a[it32], 0d);
Val y0_63 = J.At(t32.a[it32], 1d);
Val x1_64 = J.At(t32.a[it32], 2d);
Val y1_65 = J.At(t32.a[it32], 3d);
{ double n_66 = Math.Ceiling((Lib.Hypot((J.N(x1_64) - J.N(x0_62)), (J.N(y1_65) - J.N(y0_63))) * 20d));
{ double j_67 = 0d;
for (; (j_67 <= n_66); j_67++) { { double x_68 = ((J.N(J.Add(J.Add(x0_62, (Val)((((J.N(x1_64) - J.N(x0_62)) * j_67) / n_66))), (Val)((J.N(i_61) * 1.35d)))) - 3.2d) * 9.5d);
double y_69 = ((J.N(J.Add(y0_63, (Val)((((J.N(y1_65) - J.N(y0_63)) * j_67) / n_66)))) - 0.7d) * 11d);
_ = J.M(pts_54, N.push, ref S[273], (J.Xn(r_53, ref S[274]) * x_68), y_69, (J.Zn(r_53, ref S[275]) * x_68));
_ = J.M(col_55, N.push, ref S[276], J.Get(c_56, N.r, ref S[277]), J.Get(c_56, N.g, ref S[278]), J.Get(c_56, N.b, ref S[279]));
} } }
} } }
return default(Val);
}));
Val g_58 = (Val)new Three.BufferGeometry();
_ = J.Set(self, N.tgt, ref S[280], Lib.New_Float32Array(pts_54));
_ = J.M(g_58, N.setAttribute, ref S[281], "position", (Val)new Three.BufferAttribute(Lib.New_Float32Array(J.Len(pts_54)), 3d));
_ = J.M(g_58, N.setAttribute, ref S[282], "color", (Val)new Three.BufferAttribute(Lib.New_Float32Array(col_55), 3d));
Val m_59 = J.Set(self, N.ink, ref S[283], (Val)new Three.Points(g_58, (Val)new Three.PointsMaterial(J.O(L2, 1.7d, true, true, false, false, Three.AdditiveBlending))));
_ = J.M(J.Get(m_59, N.position, ref S[284]), N.copy, ref S[285], J.Get(self, N.word, ref S[286]));
_ = J.Set(m_59, N.frustumCulled, ref S[287], false);
_ = J.Set(J.Get(m_59, N.userData, ref S[289]), N.global, ref S[290], true);
_ = J.M(J.Get(G_51, N.scene, ref S[291]), N.add, ref S[292], m_59);
return default(Val);
}
public static Val Loss_21_skyStep(Val self, Val dt_70) { Val G_71 = J.Get(self, N.G, ref S[293]);
Val t_72 = J.Get(self, N.t, ref S[294]);
Val b_73 = J.Get(self, N.bed, ref S[295]);
_ = J.M(J.Get(G_71, N.story, ref S[296]), N.wisps, ref S[297], false);
_ = J.Set(G_71, N.camView, ref S[304], J.O(L3, J.Get(self, N.eye, ref S[298]), J.M(J.M(J.M(b_73, N.clone, ref S[299]), N.addScaledVector, ref S[300], J.Get(self, N.sky, ref S[301]), 40d), N.setY, ref S[302], (J.Yn(b_73, ref S[303]) + 13d)), 62d));
_ = J.Set(J.Get(G_71, N.player, ref S[310]), N.yaw, ref S[311], Lib.Atan2(J.Xn(J.Get(self, N.sky, ref S[306]), ref S[307]), J.Zn(J.Get(self, N.sky, ref S[308]), ref S[309])));
if ((J.N(t_72) < 1.5d)) { double k_78 = (J.N(t_72) / 1.5d);
_ = J.M(v_17, N.copy, ref S[312], J.Get(self, N.word, ref S[313]));
_ = J.Set(v_17, N.y, ref S[318], ((J.Yn(b_73, ref S[314]) - 10d) + (((J.Yn(J.Get(self, N.word, ref S[315]), ref S[316]) - J.Yn(b_73, ref S[317])) + 10d) * k_78)));
{ double i_79 = 0d;
for (; (i_79 < 3d); i_79++) { { _ = M_fx.spawn_19(v_17, J.O(L4, ((Lib.Random() - 0.5d) * 3d), (-4d), ((Lib.Random() - 0.5d) * 3d)), J.O(L5, 16767120d, 0.9d, 1.6d, 0d));
} } }
return default(Val);
}
if (!J.T(J.Get(self, N.ink, ref S[319]))) { _ = J.M(self, N.letters, ref S[320]);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 400d);
_ = J.M(J.Get(G_71, N.ui, ref S[321]), N.flash, ref S[322], 0.5d, "#fff0c0");
_ = J.M(J.Get(G_71, N.ui, ref S[323]), N.call, ref S[324], "Ember", "Party! It says party! What's a party?", 4d);
}
Val a_74 = J.Get(J.Get(J.Get(J.Get(self, N.ink, ref S[325]), N.geometry, ref S[326]), N.attributes, ref S[327]), N.position, ref S[328]);
double q_75 = (J.N(t_72) - 1.5d);
double k_76 = (1d - Math.Exp(((-q_75) * 5d)));
double f_77 = Lib.Max(0d, (q_75 - 3d));
{ double i_80 = 0d;
for (; (i_80 < J.N(J.Get(a_74, N.count, ref S[330]))); i_80++) { { _ = J.SetK(J.Get(a_74, N.array, ref S[333]), (i_80 * 3d), (J.N(J.At(J.Get(self, N.tgt, ref S[332]), (i_80 * 3d))) * k_76));
_ = J.SetK(J.Get(a_74, N.array, ref S[336]), ((i_80 * 3d) + 1d), ((J.N(J.At(J.Get(self, N.tgt, ref S[335]), ((i_80 * 3d) + 1d))) * k_76) - (((f_77 * f_77) * 1.8d) * (1d + ((i_80 % 5d) * 0.3d)))));
_ = J.SetK(J.Get(a_74, N.array, ref S[339]), ((i_80 * 3d) + 2d), (J.N(J.At(J.Get(self, N.tgt, ref S[338]), ((i_80 * 3d) + 2d))) * k_76));
} } }
_ = J.Set(a_74, N.needsUpdate, ref S[340], true);
_ = J.Set(J.Get(J.Get(self, N.ink, ref S[343]), N.material, ref S[344]), N.opacity, ref S[345], Lib.Max(0d, (1d - (f_77 / 2d))));
if ((J.N(t_72) > 6.2d)) { _ = J.M(J.Get(G_71, N.scene, ref S[346]), N.remove, ref S[347], J.Get(self, N.ink, ref S[348]));
_ = J.M(J.Get(J.Get(self, N.ink, ref S[349]), N.geometry, ref S[350]), N.dispose, ref S[351]);
_ = J.M(J.Get(J.Get(self, N.ink, ref S[352]), N.material, ref S[353]), N.dispose, ref S[354]);
_ = J.Set(self, N.ink, ref S[355], Val.Null);
_ = J.Set(self, N.mode, ref S[356], Val.Null);
if (J.Eq(J.Get(G_71, N.hang, ref S[357]), self)) { _ = J.Set(G_71, N.hang, ref S[358], Val.Null);
}
_ = J.Set(G_71, N.camView, ref S[359], Val.Null);
_ = J.Set(J.Get(self, N.S, ref S[361]), N.supper, ref S[362], 1d);
Val p_81 = J.Get(G_71, N.keeper, ref S[363]);
_ = J.Set(self, N.gloom, ref S[364], 0d);
_ = J.M(self, N.seat, ref S[365], p_81, false);
_ = J.M(J.Get(G_71, N.story, ref S[366]), N.wisps, ref S[367], true);
_ = J.M(J.Get(p_81, N.pos, ref S[368]), N.copy, ref S[369], J.Get(self, N.keep, ref S[370]));
_ = J.M(J.Get(J.Get(p_81, N.model, ref S[371]), N.position, ref S[372]), N.copy, ref S[373], J.Get(self, N.keep, ref S[374]));
_ = J.M(J.Get(G_71, N.ui, ref S[375]), N.showHud, ref S[376], true);
_ = J.M(G_71, N.snapCamera, ref S[377]);
_ = J.M(J.Get(G_71, N.ui, ref S[378]), N.banner, ref S[379], "everybody's invited", "Morrow Fair", "Follow the hot air past Hushpeak");
_ = J.M(J.Get(G_71, N.ui, ref S[380]), N.objective, ref S[381], "Go to the party at Morrow Fair", 14d);
_ = J.M(G_71, N.save, ref S[382]);
}
return default(Val);
}
public static Val Loss_21_swing(Val self, Val dt_82) { Val pl_83 = J.Get(J.Get(self, N.G, ref S[383]), N.player, ref S[384]);
_ = J.M(J.Get(pl_83, N.vel, ref S[385]), N.set, ref S[386], 0d, 0d, 0d);
_ = J.M(pl_83, N.hangPose, ref S[387], dt_82, J.Get(self, N.G, ref S[388]), 0d, 0d, "Sit_Floor_Idle");
_ = J.Set(pl_83, N.grounded, ref S[389], true);
return default(Val);
}
public static Val Loss_21_party(Val self) { Val G_84 = default(Val);
Val F_85 = default(Val);
Val p_87 = default(Val);
G_84 = J.Get(self, N.G, ref S[390]);
F_85 = J.Get(J.Get(G_84, N.lands, ref S[391]), N.fair, ref S[392]);
Val J_86 = J.Get(J.Get(F_85, N.a, ref S[393]), N.juniper, ref S[394]);
p_87 = J.Get(J.Get(G_84, N.player, ref S[395]), N.pos, ref S[396]);
_ = J.Set(J.Get(self, N.S, ref S[398]), N.party, ref S[399], 1d);
_ = J.Set(self, N.mode, ref S[400], "party");
Val d_88 = J.M(J.M(v_17, N.set, ref S[401], (J.Xn(p_87, ref S[402]) - J.Xn(J.Get(J_86, N.pos, ref S[403]), ref S[404])), 0d, (J.Zn(p_87, ref S[405]) - J.Zn(J.Get(J_86, N.pos, ref S[406]), ref S[407]))), N.normalize, ref S[408]);
Val at_89 = J.M(J.M(J.Get(J_86, N.pos, ref S[409]), N.clone, ref S[410]), N.add, ref S[411], (Val)new Three.Vector3((((-J.Zn(d_88, ref S[412])) * 7d) - (J.Xn(d_88, ref S[413]) * 2d)), 0d, ((J.Xn(d_88, ref S[414]) * 7d) - (J.Zn(d_88, ref S[415]) * 2d))));
_ = J.M(self, N.put, ref S[416], J.Get(self, N.lark, ref S[417]), at_89, p_87, "fair");
_ = J.M(self, N.hide, ref S[418], J.Get(self, N.june, ref S[419]));
_ = J.M(self, N.crowd, ref S[420], at_89, p_87);
Val pieces_90 = J.Get(J.Get(G_84, N.state, ref S[421]), N.road, ref S[422]);
_ = J.Set(J.Get(pieces_90, N.got, ref S[424]), N.fair, ref S[425], 1d);
_ = J.Set(J.Get(G_84, N.road, ref S[427]), N.holding, ref S[428], true);
_ = J.M(G_84, N.save, ref S[429]);
_ = J.M(J.Get(G_84, N.story, ref S[430]), N.scene, ref S[431], J.A(J.A("agnes", "Look at that! You could see it from anywhere!"), J.A("do", J.F0((_22) => { Val f_92 = default(Val);
Val e_93 = default(Val);
Val a_94 = default(Val);
_ = J.M(J.Get(self, N.lark, ref S[432]), N.play, ref S[433], "Cheer");
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
Val l_91 = J.Get(J.Get(self, N.lark, ref S[434]), N.pos, ref S[435]);
f_92 = J.M(J.M(v_17, N.set, ref S[436], (J.Xn(p_87, ref S[437]) - J.Xn(l_91, ref S[438])), 0d, (J.Zn(p_87, ref S[439]) - J.Zn(l_91, ref S[440]))), N.normalize, ref S[441]);
e_93 = J.M(J.M(J.M(l_91, N.clone, ref S[442]), N.addScaledVector, ref S[443], f_92, 5d), N.add, ref S[444], (Val)new Three.Vector3(((-J.Zn(f_92, ref S[445])) * 1.1d), 1.7d, (J.Xn(f_92, ref S[446]) * 1.1d)));
a_94 = J.M(J.M(l_91, N.clone, ref S[447]), N.setY, ref S[448], (J.Yn(l_91, ref S[449]) + 1.25d));
_ = J.Set(self, N.frame, ref S[451], J.F0((_23) => J.O(L3, J.M(e_93, N.addScaledVector, ref S[450], f_92, (-0.004d)), a_94, 40d)));
return default(Val);
})), J.A("ember", "Hey, it's Lark! Lark came!", "She's got her hand out of her pocket. She's clapping!"), J.A("do", J.F0((_24) => { _ = J.Set(self, N.frame, ref S[452], Val.Null);
return default(Val);
})), J.A("juniper", "That's her.", "She's the lady who told me to sit down at the well."), J.A("do", J.F0((_25) => { Val l_95 = default(Val);
Val e_96 = default(Val);
_ = J.Set(self, N.gloom, ref S[453], 0.75d);
l_95 = J.M(J.Get(J.Get(self, N.lark, ref S[454]), N.pos, ref S[455]), N.clone, ref S[456]);
e_96 = J.M(J.M(J.M(l_95, N.clone, ref S[457]), N.lerp, ref S[458], p_87, 0.6d), N.add, ref S[459], (Val)new Three.Vector3(0d, 3.4d, 0d));
_ = J.Set(self, N.frame, ref S[463], J.F0((_26) => J.O(L3, e_96, J.M(J.M(l_95, N.clone, ref S[460]), N.setY, ref S[461], (J.Yn(l_95, ref S[462]) + 2.4d)), 58d)));
_ = J.M(self, N.hide, ref S[464], J.Get(self, N.lark, ref S[465]));
_ = J.M(J.Get(G_84, N.ui, ref S[466]), N.flash, ref S[467], 0.7d, "#05030c");
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_84, N.shake, ref S[468], 0.6d);
_ = J.Set(J.Get(J.Get(self, N.G, ref S[471]), N.opening, ref S[472]), N.day, ref S[473], 0.04d);
_ = J.Set(F_85, N.@out, ref S[474], true);
return default(Val);
})), J.A("ember", "The lamps are going out. All of them!", "The lighthouse! Come on! Run!")), J.F0((_27) => { _ = J.Set(self, N.frame, ref S[475], Val.Null);
_ = J.M(J.Get(G_84, N.ui, ref S[476]), N.fadeTo, ref S[477], 1d, 0.7d);
_ = J.Set(self, N.mode, ref S[478], "going");
_ = J.Set(self, N.t, ref S[479], 0d);
return default(Val);
}));
return default(Val);
}
public static Val Loss_21_crowd(Val self, Val at_97, Val p_98) { Val F_99 = J.Get(J.Get(J.Get(self, N.G, ref S[480]), N.lands, ref S[481]), N.fair, ref S[482]);
Val f_100 = J.M(J.M(v_17, N.set, ref S[483], (J.Xn(at_97, ref S[484]) - J.Xn(p_98, ref S[485])), 0d, (J.Zn(at_97, ref S[486]) - J.Zn(p_98, ref S[487]))), N.normalize, ref S[488]);
Val S_101 = J.A(J.A(1.3d, (-1.6d)), J.A(1.5d, 1.6d), J.A(2.8d, (-0.5d)), J.A(2.9d, 0.9d), J.A(3.2d, (-2.6d)), J.A(3d, 2.8d), J.A(4.6d, 0.2d), J.A(4.6d, (-1.7d)), J.A(4.5d, 2d));
double i_102 = 0d;
{ Arr t44 = (kept189 ??= J.It(J.A("moss", "nell", "bram", "wren", "tully", "hesper", "dot", "marl", "cobb"))); for (int it44 = 0; it44 < t44.n; it44++) { Val id_103 = t44.a[it44];
{ Val a_104 = J.GetK(J.Get(F_99, N.a, ref S[489]), id_103);
Val q_105 = J.At(S_101, i_102++);
if (!J.T(a_104)) { continue;
}
_ = J.M(J.Get(a_104, N.pos, ref S[490]), N.set, ref S[491], ((J.Xn(at_97, ref S[492]) + (J.Xn(f_100, ref S[493]) * J.N(J.At(q_105, 0d)))) - (J.Zn(f_100, ref S[494]) * J.N(J.At(q_105, 1d)))), 0d, ((J.Zn(at_97, ref S[495]) + (J.Zn(f_100, ref S[496]) * J.N(J.At(q_105, 0d)))) + (J.Xn(f_100, ref S[497]) * J.N(J.At(q_105, 1d)))));
_ = J.Set(J.Get(a_104, N.pos, ref S[504]), N.y, ref S[505], M_world.groundAt_144(J.Xn(J.Get(a_104, N.pos, ref S[499]), ref S[500]), J.Zn(J.Get(a_104, N.pos, ref S[501]), ref S[502]), (J.Yn(at_97, ref S[503]) + 3d)));
_ = J.Set(a_104, N.watch, ref S[506], false);
_ = J.Set(a_104, N.yaw, ref S[509], Lib.Atan2((-J.Xn(f_100, ref S[507])), (-J.Zn(f_100, ref S[508]))));
_ = J.M(a_104, N.play, ref S[510], "Cheer", false, (0.85d + ((i_102 % 4d) * 0.1d)));
} } }
return default(Val);
}
public static Val Loss_21_run(Val self) { Val G_106 = J.Get(self, N.G, ref S[511]);
Val pl_107 = J.Get(G_106, N.player, ref S[512]);
_ = J.Set(self, N.mode, ref S[513], "run");
_ = J.Set(self, N.t, ref S[514], 0d);
_ = J.Set(self, N.gloom, ref S[515], 0.7d);
_ = J.Set(pl_107, N.frozen, ref S[516], false);
{ Val F_109 = J.Get(J.Get(G_106, N.lands, ref S[517]), N.fair, ref S[518]);
{ Arr t46 = J.Walk(J.Get(F_109, N.a, ref S[519])); for (int it46 = 0; it46 < t46.n; it46++) { string id_110 = J.S(t46.a[it46]);
{ if ((J.T(J.GetK(J.Get(F_109, N.spot, ref S[520]), id_110)) && !J.T(J.Get(J.GetK(J.Get(F_109, N.a, ref S[521]), id_110), N.watch, ref S[522])))) { _ = J.M(J.GetK(J.Get(F_109, N.a, ref S[523]), id_110), N.stand, ref S[524], J.GetK(J.Get(F_109, N.spot, ref S[525]), id_110));
_ = J.Set(J.GetK(J.Get(F_109, N.a, ref S[527]), id_110), N.watch, ref S[528], true);
}
} } }
}
Val from_108 = (Val)new Three.Vector3(0d, 0d, (-96d));
_ = J.Set(from_108, N.y, ref S[529], (M_world.groundAt_144(0d, (-96d), 20d) + 0.1d));
_ = J.Set(J.Get(J.Get(G_106, N.keeper, ref S[532]), N.model, ref S[533]), N.visible, ref S[534], false);
if (J.T(J.Get(J.Get(G_106, N.keeper, ref S[535]), N.flame, ref S[536]))) { _ = J.Set(J.Get(J.Get(J.Get(G_106, N.keeper, ref S[540]), N.flame, ref S[541]), N.g, ref S[542]), N.visible, ref S[543], false);
}
_ = J.Set(self, N.calm, ref S[545], J.Get(G_106, N.peace, ref S[544]));
_ = J.Set(G_106, N.peace, ref S[546], true);
_ = J.M(pl_107, N.teleport, ref S[547], from_108, 0d);
_ = J.Set(G_106, N.region, ref S[548], "home");
_ = M_levels.showLevel_12(G_106, (Val)("home"));
if (J.NN(out Val t50, J.Get(G_106, N.needWorld, ref S[549]))) { _ = J.CS(t50, G_106, "home"); }
_ = J.Set(G_106, N.level, ref S[550], "home");
_ = J.M(G_106, N.turnCamera, ref S[551], Math.PI, 0.12d);
_ = J.M(G_106, N.snapCamera, ref S[552]);
_ = J.Set(J.Get(G_106, N.opening, ref S[554]), N.day, ref S[555], 0.04d);
_ = J.M(J.Get(G_106, N.ui, ref S[556]), N.showHud, ref S[557], true);
_ = J.M(J.Get(G_106, N.ui, ref S[558]), N.fadeTo, ref S[559], 0d, 0.8d);
_ = J.Set(self, N.n, ref S[560], 9d);
_ = J.Set(self, N.said, ref S[561], 0d);
_ = J.Set(J.Get(G_106, N.state, ref S[563]), N.checkpoint, ref S[564], "home");
if (J.T(J.Get(M_world.world_169, N.beams, ref S[565]))) { _ = J.Set(J.Get(M_world.world_169, N.beams, ref S[567]), N.visible, ref S[568], true);
}
if (J.T(J.Get(G_106, N.lampGlow, ref S[569]))) { _ = J.Set(J.Get(G_106, N.lampGlow, ref S[571]), N.visible, ref S[572], true);
}
_ = J.M(self, N.put, ref S[573], J.Get(self, N.lark, ref S[574]), J.M(J.M(J.Get(J.Get(G_106, N.road, ref S[575]), N.door, ref S[576]), N.clone, ref S[577]), N.add, ref S[578], (Val)new Three.Vector3(0.9d, 0d, 0.7d)), (Val)new Three.Vector3(0d, 0d, (-12d)));
_ = J.M(self, N.ring, ref S[579]);
_ = J.M(J.Get(G_106, N.ui, ref S[580]), N.objective, ref S[581], "Get to the lighthouse!", 20d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
return default(Val);
}
public static Val Loss_21_ring(Val self) { { Arr t55 = J.It(J.Get(self, N.ch, ref S[582])); for (int it55 = 0; it55 < t55.n; it55++) { Val c_111 = t55.a[it55];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[583]), N.scene, ref S[584]), N.remove, ref S[585], c_111);
} } }
_ = J.Set(self, N.ch, ref S[586], J.A());
{ double i_112 = 0d;
for (; (i_112 < 9d); i_112++) { { Val c_113 = M_road.chunk_26(0.3d, (i_112 + 3d));
_ = J.Set(c_113, N.visible, ref S[587], false);
_ = J.Set(J.Get(c_113, N.userData, ref S[589]), N.level, ref S[590], "home");
_ = J.M(J.Get(self, N.ch, ref S[591]), N.push, ref S[592], c_113);
_ = J.M(J.Get(J.Get(self, N.G, ref S[593]), N.scene, ref S[594]), N.add, ref S[595], c_113);
} } }
return default(Val);
}
public static Val Loss_21_runStep(Val self, Val dt_114) { Val G_115 = J.Get(self, N.G, ref S[596]);
Val p_116 = J.Get(J.Get(G_115, N.player, ref S[597]), N.pos, ref S[598]);
Val D_117 = J.Get(J.Get(G_115, N.road, ref S[599]), N.door, ref S[600]);
double d_118 = Lib.Hypot((J.Xn(p_116, ref S[601]) - J.Xn(D_117, ref S[602])), (J.Zn(p_116, ref S[603]) - J.Zn(D_117, ref S[604])));
double left_119 = Lib.Min(Lib.Min(J.N(J.Get(self, N.n, ref S[605])), Math.Floor((Lib.Max(0d, (d_118 - 6d)) / 9.4d))), Lib.Max(0d, (9d - Math.Floor((J.N(J.Get(self, N.t, ref S[606])) / 2.4d)))));
if ((left_119 < J.N(J.Get(self, N.n, ref S[608])))) { Val c_120 = J.At(J.Get(self, N.ch, ref S[609]), (J.N(J.Get(self, N.n, ref S[610])) - 1d));
_ = J.Set(self, N.n, ref S[611], left_119);
{ double i_121 = left_119;
for (; (i_121 < 9d); i_121++) { { _ = J.Set(J.At(J.Get(self, N.ch, ref S[613]), i_121), N.visible, ref S[614], true);
} } }
_ = J.M(J.Get(c_120, N.position, ref S[615]), N.copy, ref S[616], J.Get(J.Get(G_115, N.road, ref S[617]), N.top, ref S[618]));
_ = M_fx.burst_22(J.Get(J.Get(G_115, N.road, ref S[619]), N.top, ref S[620]), J.O(L6, 40d, 16767370d, 10d, 0.8d, 0.7d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_audio.sfx_20((Val)("growl"), 0.5d);
_ = J.M(G_115, N.shake, ref S[621], 0.25d);
_ = M_input.rumble_8(0.5d, 0.2d, 200d);
}
if (J.T(J.Get(G_115, N.lampGlow, ref S[622]))) { _ = J.M(J.Get(J.Get(G_115, N.lampGlow, ref S[623]), N.scale, ref S[624]), N.setScalar, ref S[625], (4d + (J.N(J.Get(self, N.n, ref S[626])) * 2.4d)));
}
if (J.T(J.Get(M_world.world_169, N.beams, ref S[627]))) { _ = J.Set(J.Get(M_world.world_169, N.beams, ref S[633]), N.visible, ref S[634], ((J.N(J.Get(self, N.n, ref S[630])) > 0d) && (Lib.Sin((J.N(J.Get(self, N.t, ref S[632])) * 31d)) > (-0.7d))));
}
_ = J.M(self, N.orbit, ref S[635], dt_114);
if (((J.N(J.Get(self, N.t, ref S[637])) > 1.2d) && !J.T(J.Get(self, N.said, ref S[638])))) { _ = J.Set(self, N.said, ref S[639], 1d);
_ = J.M(J.Get(G_115, N.ui, ref S[640]), N.call, ref S[641], "Ember", "It's getting darker! Faster!", 3d);
}
if (((J.N(J.Get(self, N.t, ref S[643])) > 5d) && J.Eq(J.Get(self, N.said, ref S[644]), (Val)(1d)))) { _ = J.Set(self, N.said, ref S[645], 2d);
_ = J.M(J.Get(G_115, N.ui, ref S[646]), N.call, ref S[647], "Juniper", "I'm right behind you! Don't wait for me!", 3d);
}
if (((d_118 < 6.5d) || (J.N(J.Get(self, N.t, ref S[649])) > 45d))) { _ = J.M(self, N.thief, ref S[650]);
}
return default(Val);
}
public static Val Loss_21_orbit(Val self, Val dt_122) { Val L_123 = default(Val);
L_123 = J.Get(J.Get(self, N.lark, ref S[651]), N.pos, ref S[652]);
_ = J.M(J.Get(self, N.ch, ref S[653]), N.forEach, ref S[654], J.F2((_33, c_124, i_125) => { if (!J.T(J.Get(c_124, N.visible, ref S[655]))) { return default(Val);
}
double a_126 = (((J.N(i_125) / 9d) * 6.283d) + (J.N(J.Get(J.Get(self, N.G, ref S[656]), N.time, ref S[657])) * 0.9d));
_ = J.M(v_17, N.set, ref S[658], (J.Xn(L_123, ref S[659]) + (Lib.Cos(a_126) * 1.35d)), ((J.Yn(L_123, ref S[660]) + 2.5d) + (Lib.Sin(J.N(J.Add((Val)((a_126 * 2d)), J.Get(J.Get(self, N.G, ref S[661]), N.time, ref S[662])))) * 0.25d)), (J.Zn(L_123, ref S[663]) + (Lib.Sin(a_126) * 1.35d)));
_ = J.M(J.Get(c_124, N.position, ref S[664]), N.lerp, ref S[665], v_17, Lib.Min(1d, (J.N(dt_122) * 3.4d)));
_ = J.Set(J.Tmp(out Val t60, J.Get(J.Get(J.Get(c_124, N.userData, ref S[666]), N.rock, ref S[667]), N.rotation, ref S[668])), N.y, ref S[670], (J.Yn(t60, ref S[669]) + (J.N(dt_122) * 2d)));
return default(Val);
}));
return default(Val);
}
public static Val Loss_21_thief(Val self) { Val G_127 = default(Val);
Val pl_128 = default(Val);
Val D_129 = default(Val);
Val L_130 = default(Val);
Val S_131 = default(Val);
Val taken_133 = default(Val);
G_127 = J.Get(self, N.G, ref S[671]);
pl_128 = J.Get(G_127, N.player, ref S[672]);
D_129 = J.Get(J.Get(G_127, N.road, ref S[673]), N.door, ref S[674]);
L_130 = J.Get(J.Get(self, N.lark, ref S[675]), N.pos, ref S[676]);
S_131 = J.Get(self, N.S, ref S[677]);
_ = J.Set(self, N.mode, ref S[678], "thief");
_ = J.Set(self, N.n, ref S[679], 0d);
{ Arr t61 = J.It(J.Get(self, N.ch, ref S[680])); for (int it61 = 0; it61 < t61.n; it61++) { Val c_135 = t61.a[it61];
{ _ = J.Set(c_135, N.visible, ref S[681], true);
} } }
if (J.T(J.Get(G_127, N.lampGlow, ref S[682]))) { _ = J.Set(J.Get(G_127, N.lampGlow, ref S[684]), N.visible, ref S[685], false);
}
if (J.T(J.Get(M_world.world_169, N.beams, ref S[686]))) { _ = J.Set(J.Get(M_world.world_169, N.beams, ref S[688]), N.visible, ref S[689], false);
}
Val q_132 = (Val)new Three.Vector3((J.Xn(L_130, ref S[690]) + 3d), 0d, (J.Zn(L_130, ref S[691]) + 0.6d));
_ = J.Set(q_132, N.y, ref S[695], (M_world.groundAt_144(J.Xn(q_132, ref S[692]), J.Zn(q_132, ref S[693]), (J.Yn(L_130, ref S[694]) + 3d)) + 0.05d));
_ = J.M(pl_128, N.teleport, ref S[696], q_132, Lib.Atan2((J.Xn(L_130, ref S[697]) - J.Xn(q_132, ref S[698])), (J.Zn(L_130, ref S[699]) - J.Zn(q_132, ref S[700]))));
_ = J.Set(pl_128, N.gliding, ref S[701], false);
_ = J.Set(J.Get(pl_128, N.sail, ref S[703]), N.visible, ref S[704], false);
_ = J.Set(J.Get(self, N.lark, ref S[710]), N.yaw, ref S[711], Lib.Atan2((J.Xn(q_132, ref S[706]) - J.Xn(L_130, ref S[707])), (J.Zn(q_132, ref S[708]) - J.Zn(L_130, ref S[709]))));
_ = J.M(J.Get(G_127, N.ui, ref S[712]), N.objective, ref S[713], "", 0.01d);
taken_133 = J.M(J.A("gale", "terra", "tide"), N.filter, ref S[714], J.F1((_35, k_136) => J.M(J.Get(J.Get(G_127, N.state, ref S[715]), N.wisps, ref S[716]), N.includes, ref S[717], k_136)));
Val sab_134 = J.F0((_36) => { Val k_137 = J.Get(G_127, N.keeper, ref S[718]);
Val z_138 = (Val)new Three.Vector3((J.Xn(D_129, ref S[719]) - 0.4d), 0d, (J.Zn(D_129, ref S[720]) + 3.1d));
_ = J.Set(z_138, N.y, ref S[724], M_world.groundAt_144(J.Xn(z_138, ref S[721]), J.Zn(z_138, ref S[722]), (J.Yn(D_129, ref S[723]) + 3d)));
_ = J.M(J.Get(k_137, N.pos, ref S[725]), N.copy, ref S[726], z_138);
_ = J.M(J.Get(J.Get(k_137, N.model, ref S[727]), N.position, ref S[728]), N.copy, ref S[729], z_138);
_ = J.Set(J.Get(k_137, N.model, ref S[731]), N.visible, ref S[732], true);
if (J.T(J.Get(k_137, N.flame, ref S[733]))) { _ = J.Set(J.Get(J.Get(k_137, N.flame, ref S[736]), N.g, ref S[737]), N.visible, ref S[738], true);
}
return default(Val);
});
_ = J.M(J.Get(G_127, N.story, ref S[739]), N.scene, ref S[740], J.A(J.A("lark", "You've been so good at this. I couldn't wake a single one. They just go cold on me."), J.A("do", J.F0((_37) => { _ = J.Set(J.Get(G_127, N.road, ref S[742]), N.holding, ref S[743], false);
_ = J.Set(J.Get(J.Get(G_127, N.road, ref S[746]), N.piece, ref S[747]), N.visible, ref S[748], false);
Val c_139 = M_road.chunk_26(0.4d, 21d);
_ = J.Set(J.Tmp(out Val t70, J.M(J.Get(c_139, N.position, ref S[749]), N.copy, ref S[750], J.Get(pl_128, N.pos, ref S[751]))), N.y, ref S[753], (J.Yn(t70, ref S[752]) + 2.4d));
_ = J.M(J.Get(self, N.ch, ref S[754]), N.push, ref S[755], c_139);
_ = J.M(J.Get(G_127, N.scene, ref S[756]), N.add, ref S[757], c_139);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.7d, 0.5d, 300d);
_ = J.Set(S_131, N.taken, ref S[767], J.M(J.M(J.M(HOME_19, N.concat, ref S[758], J.M(M_road.PIECES_20, N.slice, ref S[759], 10d, 13d)), N.filter, ref S[760], J.F1((_38, x_140) => J.GetK(J.Get(J.Get(J.Get(G_127, N.state, ref S[761]), N.road, ref S[762]), N.got, ref S[763]), J.Get(x_140, N.id, ref S[764])))), N.map, ref S[765], J.F1((_39, x_141) => J.Get(x_141, N.id, ref S[766]))));
return default(Val);
})), J.A("ember", "Hey! Those are ours! We found those!"), J.A("do", J.F0((_40) => { _ = J.Set(S_131, N.wisps, ref S[768], taken_133);
{ Arr t71 = J.It(taken_133); for (int it71 = 0; it71 < t71.n; it71++) { Val k_142 = t71.a[it71];
{ Val w_143 = J.GetK(J.Get(G_127, N.wisps, ref S[769]), k_142);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(w_143, N.obj, ref S[770]), N.position, ref S[771]), N.copy, ref S[772], J.Get(pl_128, N.pos, ref S[773])), N.setY, ref S[774], (J.Yn(J.Get(pl_128, N.pos, ref S[775]), ref S[776]) + 2d)), J.O(L6, 34d, J.Get(w_143, N.color, ref S[777]), 6d, 0.9d, 0.5d));
_ = J.M(self, N.lose, ref S[778], k_142);
} } }
_ = J.M(G_127, N.slotWisps, ref S[779]);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_audio.sfx_20((Val)("hurt"), default(Val));
_ = M_input.rumble_8(0.9d, 0.7d, 500d);
_ = J.M(G_127, N.shake, ref S[780], 0.4d);
return default(Val);
})), J.A("ember", "Gale! Terra! Tide! Give them back!", "You can't just grab me! You have to ask!"), J.A("do", J.F0((_41) => { _ = M_fx.burst_22(J.M(J.M(L_130, N.clone, ref S[781]), N.setY, ref S[782], (J.Yn(L_130, ref S[783]) + 1.4d)), J.O(L6, 50d, 16747056d, 7d, 0.7d, 0.5d));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_audio.sfx_20((Val)("hurt"), default(Val));
_ = J.M(J.Get(self, N.lark, ref S[784]), N.play, ref S[785], "Hit_A", true, 0.9d);
return default(Val);
})), J.A("lark", "Ow.", "I'd have left you one, you know. For a night-light."), J.A("do", sab_134), J.A("sable", "Lark?"), J.A("lark", "Oh, there you are. You're late.")), J.F0((_42) => { _ = J.Set(self, N.mode, ref S[786], "gone");
_ = J.Set(self, N.t, ref S[787], 0d);
_ = J.M(J.Get(G_127, N.ui, ref S[788]), N.showHud, ref S[789], false);
_ = J.Set(self, N.eye, ref S[793], J.M(J.M(J.Get(pl_128, N.pos, ref S[790]), N.clone, ref S[791]), N.add, ref S[792], (Val)new Three.Vector3(3.4d, 2.6d, 2.6d)));
return default(Val);
}));
return default(Val);
}
public static Val Loss_21_lose(Val self, Val k_144) { Val w_145 = J.GetK(J.Get(J.Get(self, N.G, ref S[794]), N.wisps, ref S[795]), k_144);
Val s_146 = J.Get(J.Get(self, N.G, ref S[796]), N.state, ref S[797]);
double i_147 = J.N(J.M(J.Get(s_146, N.wisps, ref S[798]), N.indexOf, ref S[799], k_144));
if ((i_147 >= 0d)) { _ = J.M(J.Get(s_146, N.wisps, ref S[800]), N.splice, ref S[801], i_147, 1d);
}
_ = J.Set(w_145, N.friend, ref S[802], false);
_ = J.Set(J.Get(w_145, N.obj, ref S[804]), N.visible, ref S[805], false);
_ = J.Set(J.Get(J.Get(w_145, N.obj, ref S[808]), N.position, ref S[809]), N.y, ref S[810], (-900d));
_ = J.Set(J.Get(w_145, N.home, ref S[812]), N.y, ref S[813], (-900d));
if (J.Eq(J.Get(s_146, N.slot1, ref S[814]), k_144)) { _ = J.Set(s_146, N.slot1, ref S[815], Val.Null);
}
if (J.Eq(J.Get(s_146, N.slot2, ref S[816]), k_144)) { _ = J.Set(s_146, N.slot2, ref S[817], Val.Null);
}
return default(Val);
}
public static Val Loss_21_back(Val self, Val k_148) { Val G_149 = J.Get(self, N.G, ref S[818]);
Val S_150 = J.Get(self, N.S, ref S[819]);
Val s_151 = J.Get(G_149, N.state, ref S[820]);
double i_152 = J.N(J.M(J.Get(S_150, N.wisps, ref S[821]), N.indexOf, ref S[822], k_148));
if ((i_152 < 0d)) { return (Val)(false);
}
_ = J.M(J.Get(S_150, N.wisps, ref S[823]), N.splice, ref S[824], i_152, 1d);
_ = J.M(G_149, N.join, ref S[825], k_148);
Val w_153 = J.GetK(J.Get(G_149, N.wisps, ref S[826]), k_148);
_ = J.Set(J.Get(w_153, N.obj, ref S[828]), N.visible, ref S[829], true);
_ = J.Set(J.Tmp(out Val t76, J.M(J.Get(J.Get(w_153, N.obj, ref S[830]), N.position, ref S[831]), N.copy, ref S[832], J.Get(J.Get(G_149, N.player, ref S[833]), N.pos, ref S[834]))), N.y, ref S[836], (J.Yn(t76, ref S[835]) + 2d));
if (J.T(J.M(J.Get(G_149, N.bond, ref S[837]), N.evolved, ref S[838], k_148))) { _ = J.Set(s_151, N.maxHp, ref S[840], (J.Gn(s_151, N.maxHp, ref S[839]) + 1d));
_ = J.Set(J.Get(G_149, N.player, ref S[843]), N.maxHp, ref S[844], J.Get(s_151, N.maxHp, ref S[842]));
_ = J.Set(J.Get(G_149, N.player, ref S[847]), N.hp, ref S[848], J.Get(s_151, N.maxHp, ref S[846]));
_ = J.M(J.Get(G_149, N.ui, ref S[849]), N.banner, ref S[850], "back with you", J.GetK(J.O(L7, "Gale", "Terra", "Tide"), k_148), "You feel stronger: one more heart");
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
} else { _ = J.M(J.Get(G_149, N.bond, ref S[851]), N.evolve, ref S[852], k_148);
}
_ = J.M(G_149, N.save, ref S[853]);
return (Val)(true);
}
public static Val Loss_21_goneStep(Val self, Val dt_154) { Val G_155 = J.Get(self, N.G, ref S[854]);
Val L_156 = J.Get(J.Get(self, N.lark, ref S[855]), N.pos, ref S[856]);
Val k_157 = J.Get(G_155, N.keeper, ref S[857]);
Val t_158 = J.Get(self, N.t, ref S[858]);
_ = J.Set(G_155, N.camView, ref S[865], J.O(L3, J.Get(self, N.eye, ref S[859]), J.M(J.M(J.M(L_156, N.clone, ref S[860]), N.lerp, ref S[861], J.Get(k_157, N.pos, ref S[862]), 0.5d), N.setY, ref S[863], (J.Yn(L_156, ref S[864]) + 1.1d)), 50d));
_ = J.M(self, N.orbit, ref S[866], dt_154);
if ((J.N(t_158) < 2.2d)) { _ = J.M(v_17, N.set, ref S[867], (J.Xn(L_156, ref S[868]) - J.Xn(J.Get(k_157, N.pos, ref S[869]), ref S[870])), 0d, (J.Zn(L_156, ref S[871]) - J.Zn(J.Get(k_157, N.pos, ref S[872]), ref S[873])));
double d_159 = J.N(J.M(v_17, N.length, ref S[874]));
if ((d_159 > 1.1d)) { _ = J.M(J.Get(k_157, N.pos, ref S[875]), N.addScaledVector, ref S[876], v_17, ((J.N(dt_154) * 1.5d) / d_159));
_ = J.Set(J.Get(k_157, N.pos, ref S[883]), N.y, ref S[884], M_world.groundAt_144(J.Xn(J.Get(k_157, N.pos, ref S[878]), ref S[879]), J.Zn(J.Get(k_157, N.pos, ref S[880]), ref S[881]), (J.Yn(L_156, ref S[882]) + 2d)));
_ = J.M(J.Get(J.Get(k_157, N.model, ref S[885]), N.position, ref S[886]), N.copy, ref S[887], J.Get(k_157, N.pos, ref S[888]));
_ = J.Set(J.Get(J.Get(k_157, N.model, ref S[893]), N.rotation, ref S[894]), N.y, ref S[895], Lib.Atan2(J.Xn(v_17, ref S[891]), J.Zn(v_17, ref S[892])));
}
return default(Val);
}
if (J.T(J.Get(J.Get(J.Get(self, N.lark, ref S[896]), N.model, ref S[897]), N.visible, ref S[898]))) { { Arr t81 = J.It(J.A(L_156, J.Get(k_157, N.pos, ref S[899]))); for (int it81 = 0; it81 < t81.n; it81++) { Val q_160 = t81.a[it81];
{ _ = M_fx.burst_22(J.M(J.M(v_17, N.copy, ref S[900], q_160), N.setY, ref S[901], (J.Yn(q_160, ref S[902]) + 1d)), J.O(L6, 46d, 2760252d, 5d, 1.2d, 1.1d));
} } }
_ = J.M(self, N.hide, ref S[903], J.Get(self, N.lark, ref S[904]));
{ Arr t82 = J.It(J.Get(self, N.ch, ref S[905])); for (int it82 = 0; it82 < t82.n; it82++) { Val c_161 = t82.a[it82];
{ _ = J.M(J.Get(G_155, N.scene, ref S[906]), N.remove, ref S[907], c_161);
} } }
_ = J.Set(self, N.ch, ref S[908], J.A());
_ = J.M(self, N.empty, ref S[909]);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(G_155, N.shake, ref S[910], 0.3d);
}
if (((J.N(t_158) > 4.2d) && !J.T(J.Get(self, N.fade, ref S[911])))) { _ = J.Set(self, N.fade, ref S[912], 1d);
_ = J.M(J.Get(G_155, N.ui, ref S[913]), N.fadeTo, ref S[914], 1d, 1d);
}
if ((J.N(t_158) > 5.6d)) { _ = J.Set(self, N.fade, ref S[915], 0d);
_ = J.M(self, N.letterBox, ref S[916]);
}
return default(Val);
}
public static Val Loss_21_letterBox(Val self) { Val G_162 = default(Val);
G_162 = J.Get(self, N.G, ref S[917]);
Val H_163 = J.Get(G_162, N.house, ref S[918]);
Val pl_164 = J.Get(G_162, N.player, ref S[919]);
_ = J.Set(self, N.mode, ref S[920], "left");
_ = J.Set(self, N.gloom, ref S[921], 0.35d);
Val j_165 = J.M(J.Get(H_163, N.yard, ref S[922]), N.clone, ref S[923]);
_ = J.M(self, N.put, ref S[924], J.Get(self, N.june, ref S[925]), j_165, Val.Null);
Val q_166 = J.M(H_163, N.w, ref S[926], 1.6d, 0d, 9.4d);
_ = J.Set(q_166, N.y, ref S[931], (M_world.groundAt_144(J.Xn(q_166, ref S[927]), J.Zn(q_166, ref S[928]), (J.Yn(J.Get(H_163, N.p, ref S[929]), ref S[930]) + 3d)) + 0.05d));
_ = J.M(pl_164, N.teleport, ref S[932], q_166, Lib.Atan2((J.Xn(j_165, ref S[933]) - J.Xn(q_166, ref S[934])), (J.Zn(j_165, ref S[935]) - J.Zn(q_166, ref S[936]))));
_ = J.Set(J.Get(self, N.june, ref S[942]), N.yaw, ref S[943], Lib.Atan2((J.Xn(q_166, ref S[938]) - J.Xn(j_165, ref S[939])), (J.Zn(q_166, ref S[940]) - J.Zn(j_165, ref S[941]))));
_ = J.M(J.Get(G_162, N.ui, ref S[944]), N.fadeTo, ref S[945], 0d, 1.4d);
_ = J.M(J.Get(G_162, N.story, ref S[946]), N.scene, ref S[947], J.A(J.A("juniper", "There's another room back there. Under the hole in the roof.", "There's a little bed in it, and a hat on a hook. It's much too small for Orrin.", "And there's a box of letters. Forty-one of them, all from the sun.", "Nobody's opened them. Not one."), J.A("ember", "She took Gale. She took Terra. She took Tide!", "I'm so angry I could set fire to the SEA!"), J.A("do", J.F0((_47) => { Val s_167 = J.Get(G_162, N.state, ref S[948]);
if (J.T(J.M(J.Get(G_162, N.bond, ref S[949]), N.evolved, ref S[950], "ember"))) { _ = J.Set(s_167, N.maxHp, ref S[952], (J.Gn(s_167, N.maxHp, ref S[951]) + 1d));
_ = J.Set(J.Get(G_162, N.player, ref S[955]), N.maxHp, ref S[956], J.Get(s_167, N.maxHp, ref S[954]));
_ = J.Set(J.Get(G_162, N.player, ref S[959]), N.hp, ref S[960], J.Get(s_167, N.maxHp, ref S[958]));
} else { _ = J.M(J.Get(G_162, N.bond, ref S[961]), N.evolve, ref S[962], "ember", true);
}
Val w_168 = J.Get(J.Get(J.Get(J.Get(G_162, N.wisps, ref S[963]), N.ember, ref S[964]), N.obj, ref S[965]), N.position, ref S[966]);
_ = M_fx.burst_22(w_168, J.O(L8, 120d, 16742944d, 14d, 1.2d, 0.9d, 4d));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.sfx_20((Val)("evolve"), default(Val));
_ = J.M(G_162, N.shake, ref S[967], 0.5d);
_ = M_input.rumble_8(1d, 0.8d, 500d);
return default(Val);
})), J.A("juniper", "Ember. Look at you. You're enormous."), J.A("ember", "Medium!"), J.A("do", J.F0((_48) => { _ = J.Set(J.Get(G_162, N.state, ref S[969]), N.ship, ref S[970], 1d);
_ = J.Set(J.Get(G_162, N.state, ref S[972]), N.shipAt, ref S[973], "home");
_ = J.M(J.Get(G_162, N.voyage, ref S[974]), N.reveal, ref S[975], true);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
return default(Val);
})), J.A("juniper", "What was that?", "It's a ship. It just bumped into the island, all by itself. There's nobody on it.", "It says Wayfarer on the side."), J.A("ember", "That's Orrin's! We can go after her!", "And there are four pieces she hasn't got yet. We could get there first!"), J.A("juniper", "Can you sail?", "No? Me neither.")), J.F0((_49) => J.M(self, N.finish, ref S[976])));
return default(Val);
}
public static Val Loss_21_finish(Val self) { Val G_169 = J.Get(self, N.G, ref S[977]);
Val s_170 = J.Get(G_169, N.state, ref S[978]);
_ = J.Set(self, N.mode, ref S[979], Val.Null);
_ = J.Set(self, N.gloom, ref S[980], 0d);
_ = J.Set(J.Get(self, N.S, ref S[982]), N.done, ref S[983], 1d);
_ = J.Set(G_169, N.peace, ref S[985], J.Get(self, N.calm, ref S[984]));
_ = J.Set(J.Get(G_169, N.opening, ref S[987]), N.day, ref S[988], Val.Null);
_ = J.Set(J.Get(J.Get(G_169, N.lands, ref S[991]), N.fair, ref S[992]), N.@out, ref S[993], false);
_ = J.Set(J.Get(s_170, N.wonders, ref S[995]), N.cinder, ref S[996], 1d);
_ = J.Set(s_170, N.checkpoint, ref S[997], "home");
_ = J.Set(J.Get(J.Get(G_169, N.story, ref S[1003]), N.S, ref S[1004]), N.told, ref S[1005], Lib.Max(1d, J.N(J.Get(J.Get(J.Get(G_169, N.story, ref S[1000]), N.S, ref S[1001]), N.told, ref S[1002]))));
_ = J.M(J.Get(G_169, N.ui, ref S[1006]), N.showHud, ref S[1007], true);
_ = J.M(G_169, N.snapCamera, ref S[1008]);
_ = J.M(J.Get(G_169, N.ui, ref S[1009]), N.banner, ref S[1010], "part two", "The Cold Road", "Four pieces left");
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(J.Get(G_169, N.ui, ref S[1011]), N.objective, ref S[1012], "Get on Orrin's ship, off the west cliff", 14d);
_ = J.M(J.Get(G_169, N.ui, ref S[1013]), N.hint, ref S[1014], "Ember throws three bolts at once now, and a fire Ember lights sends you much higher.", 10d);
_ = J.M(G_169, N.save, ref S[1015]);
return default(Val);
}
public static Val Loss_21_fireAt(Val self) { return (Val)(false);
}
public static Val Loss_21_waterAt(Val self) { return (Val)(false);
}
public static Val Loss_21_gust(Val self) { return default(Val);
}
public static Val Loss_21_targets(Val self) { return default(Val);
}
public static Val Loss_21_solidHit(Val self) { return (Val)(false);
}
public static Val Loss_21_pound(Val self) { return default(Val);
}
public static Val Loss_21_interact(Val self, Val p_171) { return (((((J.T(J.M(self, N.gone, ref S[1016])) && !J.T(J.Get(self, N.mode, ref S[1017]))) && !J.T(J.Get(J.Get(J.Get(self, N.G, ref S[1018]), N.dawn, ref S[1019]), N.night, ref S[1020]))) && J.T(J.Get(J.Get(J.Get(self, N.june, ref S[1021]), N.model, ref S[1022]), N.visible, ref S[1023]))) && (J.N(J.M(p_171, N.distanceTo, ref S[1027], J.Get(J.Get(self, N.june, ref S[1028]), N.pos, ref S[1029]))) < 3.2d)) ? J.O(L9, "<span class=\"btn x\">X</span> Talk to Juniper", J.F0((_58) => J.M(self, N.talk, ref S[1030]))) : Val.Null);
}
public static Val Loss_21_talk(Val self) { Val l_172 = J.A(J.A("You don't need to know how to sail. I looked. It only does one thing, and that's go where Orrin went.", "I'll sit up front and shout if we're about to hit something."), J.A("I read the back of one of the envelopes. It says \"Please write back.\"", "I don't think anyone did."), J.A("Sable didn't even look surprised. Did you see that? She looked sorry."));
_ = J.Set(self, N.nth, ref S[1032], ((J.NN(out Val t93, J.Get(self, N.nth, ref S[1031])) ? J.N(t93) : (-1d)) + 1d));
if ((J.Gn(self, N.nth, ref S[1034]) < J.Len(l_172))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[1035]), N.ui, ref S[1036]), N.say, ref S[1037], "Juniper", J.GetK(l_172, J.Get(self, N.nth, ref S[1038])));
} else { _ = J.M(J.Get(J.Get(self, N.G, ref S[1039]), N.cold, ref S[1040]), N.chat, ref S[1041], "There's a whole box of these. I've been putting them in order.");
}
return default(Val);
}
public static Val Loss_21_next(Val self) { Val s_174 = default(Val);
Val G_173 = J.Get(self, N.G, ref S[1042]);
s_174 = J.Get(G_173, N.state, ref S[1043]);
if (J.Eq(J.Get(self, N.mode, ref S[1044]), (Val)("run"))) { return J.O(L10, "Get to the lighthouse!", J.Get(J.Get(G_173, N.road, ref S[1045]), N.door, ref S[1046]));
}
if (J.T(J.M(self, N.canSup, ref S[1047]))) { return J.O(L10, "Have supper with Sable", J.Get(J.Get(G_173, N.keeper, ref S[1048]), N.pos, ref S[1049]));
}
if (J.T(J.Get(J.Get(self, N.S, ref S[1050]), N.supper, ref S[1051]))) { return J.O(L10, "Go to the party at Morrow Fair", Val.Null);
}
Val q_175 = J.M(FIRST_18, N.find, ref S[1052], J.F1((_61, x_176) => (Val)(!J.T(M_road.hasPiece_22(s_174, x_176)))));
return J.O(L10, (J.T(q_175) ? string.Concat("Get the piece of the sun at ", J.S(J.Get(q_175, N.name, ref S[1053]))) : "Go home to Sable"), Val.Null);
}
public static Val Loss_21_update(Val self, Val dt_177) { _ = J.Set(self, N.t, ref S[1055], J.Add(J.Get(self, N.t, ref S[1054]), dt_177));
Val G_178 = J.Get(self, N.G, ref S[1056]);
Val S_179 = J.Get(self, N.S, ref S[1057]);
if (J.Eq(J.Get(G_178, N.mode, ref S[1058]), (Val)("title"))) { return default(Val);
}
{ Arr t94 = J.It(J.Get(S_179, N.wisps, ref S[1059])); for (int it94 = 0; it94 < t94.n; it94++) { Val k_180 = t94.a[it94];
{ if ((J.T(J.Get(J.Get(J.GetK(J.Get(G_178, N.wisps, ref S[1060]), k_180), N.obj, ref S[1061]), N.visible, ref S[1062])) || J.T(J.Get(J.GetK(J.Get(G_178, N.wisps, ref S[1063]), k_180), N.friend, ref S[1064])))) { _ = J.M(self, N.lose, ref S[1065], k_180);
}
} } }
if ((((J.T(J.M(self, N.gone, ref S[1066])) && !J.T(J.Get(self, N.mode, ref S[1067]))) && !J.T(J.Get(J.Get(G_178, N.dawn, ref S[1068]), N.sable, ref S[1069]))) && (J.T(J.Get(J.Get(J.Get(G_178, N.keeper, ref S[1070]), N.model, ref S[1071]), N.visible, ref S[1072])) || J.T(J.Get(J.Get(M_world.world_169, N.beams, ref S[1073]), N.visible, ref S[1074]))))) { _ = J.M(self, N.empty, ref S[1075]);
}
if (((J.T(J.Get(G_178, N.absent, ref S[1076])) && !J.T(J.M(self, N.gone, ref S[1077]))) && !J.T(J.Get(self, N.mode, ref S[1078])))) { _ = J.Set(G_178, N.absent, ref S[1079], false);
_ = J.Set(J.Get(J.Get(G_178, N.keeper, ref S[1082]), N.model, ref S[1083]), N.visible, ref S[1084], true);
if (J.T(J.Get(J.Get(G_178, N.keeper, ref S[1085]), N.flame, ref S[1086]))) { _ = J.Set(J.Get(J.Get(J.Get(G_178, N.keeper, ref S[1090]), N.flame, ref S[1091]), N.g, ref S[1092]), N.visible, ref S[1093], true);
}
_ = J.Set(J.Get(M_world.world_169, N.beams, ref S[1095]), N.visible, ref S[1096], true);
if (J.T(J.Get(G_178, N.lampGlow, ref S[1097]))) { _ = J.Set(J.Get(G_178, N.lampGlow, ref S[1099]), N.visible, ref S[1100], true);
}
}
if ((((J.T(J.M(self, N.gone, ref S[1101])) && !J.T(J.Get(self, N.mode, ref S[1102]))) && !J.T(J.Get(J.Get(G_178, N.dawn, ref S[1103]), N.night, ref S[1104]))) && !J.T(J.Get(J.Get(J.Get(self, N.june, ref S[1105]), N.model, ref S[1106]), N.visible, ref S[1107])))) { _ = J.M(self, N.put, ref S[1108], J.Get(self, N.june, ref S[1109]), J.Get(J.Get(G_178, N.house, ref S[1110]), N.yard, ref S[1111]), Val.Null);
}
{ Arr t99 = J.It(J.A(J.Get(self, N.lark, ref S[1112]), J.Get(self, N.june, ref S[1113]))); for (int it99 = 0; it99 < t99.n; it99++) { Val a_181 = t99.a[it99];
{ if (J.T(J.Get(J.Get(a_181, N.model, ref S[1114]), N.visible, ref S[1115]))) { _ = J.M(a_181, N.update, ref S[1116], dt_177, G_178);
}
} } }
if (J.Eq(J.Get(self, N.mode, ref S[1117]), (Val)("rocket"))) { _ = J.M(self, N.skyStep, ref S[1118], dt_177);
} else if (J.Eq(J.Get(self, N.mode, ref S[1119]), (Val)("going"))) { if ((J.N(J.Get(self, N.t, ref S[1121])) > 1d)) { _ = J.M(self, N.run, ref S[1122]);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1123]), (Val)("run"))) { _ = J.M(self, N.runStep, ref S[1124], dt_177);
} else if (J.Eq(J.Get(self, N.mode, ref S[1125]), (Val)("thief"))) { _ = J.M(self, N.orbit, ref S[1126], dt_177);
} else if (J.Eq(J.Get(self, N.mode, ref S[1127]), (Val)("gone"))) { _ = J.M(self, N.goneStep, ref S[1128], dt_177);
} else if ((((((J.T(J.Get(S_179, N.party, ref S[1129])) && !J.T(J.Get(S_179, N.done, ref S[1130]))) && !J.T(J.Get(self, N.mode, ref S[1131]))) && J.Eq(J.Get(G_178, N.mode, ref S[1132]), (Val)("play"))) && !J.T(J.M(J.Get(G_178, N.ui, ref S[1133]), N.dialogueActive, ref S[1134]))) && !J.T(J.Get(G_178, N.camView, ref S[1135])))) { _ = J.M(self, N.run, ref S[1136]);
}





return default(Val);
}
}
}
