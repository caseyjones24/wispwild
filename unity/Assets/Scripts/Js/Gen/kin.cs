// Written by unity/tools/translate from src/kin.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_kin {
static readonly Site[] S = new Site[1124];
static readonly Lit L0 = new Lit(N.main, N.mist, N.gale, N.dusk);
static readonly Lit L1 = new Lit(N.a, N.to, N.T, N.hop, N.t, N.done);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L3 = new Lit(N.color);
static readonly Lit L4 = new Lit(N.at, N.cut);
static readonly Lit L5 = new Lit(N.gate, N.w, N.at, N.k, N.l);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L8 = new Lit(N.g, N.hull, N.q, N.sp, N.t, N.pf, N.yaw);
static readonly Lit L9 = new Lit(N.x, N.y, N.z);
static readonly Lit L10 = new Lit(N.color, N.life, N.size);
static readonly Lit L11 = new Lit(N.color, N.emissive);
static readonly Lit L12 = new Lit(N.color, N.side, N.emissive);
static readonly Lit L13 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L14 = new Lit(N.glass, N.glow);
static readonly Lit L15 = new Lit(N.vertexColors, N.transparent, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L17 = new Lit(N.html, N.act);
static readonly Lit L18 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L19 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
public static Val v_13;
public static Val AFTER_15;
public static Val WHO_16;
public static Val SPOT_17;
public static double JAR_18;
public static Val SENT_19;
public static readonly Cls Actor_20 = new Cls("Actor");
public static readonly Cls Kin_21 = new Cls("Kin");
static Arr kept159;
static Arr kept160;
static Arr kept161;
static Arr kept162;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_13 = default(Val); AFTER_15 = default(Val); WHO_16 = default(Val); SPOT_17 = default(Val); JAR_18 = default(double); SENT_19 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_entities.Init();
M_cast.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_13 = (Val)new Three.Vector3();
AFTER_15 = J.O(L0, "heart", "heart2", "heart4", "heart5");
WHO_16 = J.O(L0, "bram", "wren", "nell", "moss");
SPOT_17 = J.O(L0, J.A(5d, 6d), J.A((-30d), 18d), J.A(6d, 5d), J.A(5d, 6d));
JAR_18 = 5d;
SENT_19 = J.A(J.A(3.4d, "bram", "I've sent you my best lamp! I'm not even looking at it!"), J.A(7d, "wren", "You can borrow mine! But I want it back!"), J.A(10.6d, "nell", "Louder!"), J.A(14.2d, "moss", "I sent seventy lights. I counted them, so I want all seventy back!"), J.A(17.8d, "sable", "You can do this! And there's soup when you get home!"));
Actor_20.Setup((Val)M_entities.Keeper_89);
Actor_20.ctor = (Fn)J.F4(Actor_20_ctor).o;
Actor_20.Method(N.play, J.F3(Actor_20_play));
Actor_20.Method(N.fly, J.F4(Actor_20_fly));
Actor_20.Method(N.stand, J.F1(Actor_20_stand));
Actor_20.Method(N.update, J.F2(Actor_20_update));
Kin_21.Setup(default(Val));
Kin_21.ctor = (Fn)J.F1(Kin_21_ctor).o;
Kin_21.Method(N.put, J.F2(Kin_21_put));
Kin_21.Method(N.seat, J.F0(Kin_21_seat));
Kin_21.Method(N.winch, J.F0(Kin_21_winch));
Kin_21.Method(N.boat, J.F0(Kin_21_boat));
Kin_21.Method(N.broke, J.F0(Kin_21_broke));
Kin_21.Method(N.ticket, J.F0(Kin_21_ticket));
Kin_21.Method(N.ride, J.F1(Kin_21_ride));
Kin_21.Method(N.tray, J.F0(Kin_21_tray));
Kin_21.Method(N.kite, J.F0(Kin_21_kite));
Kin_21.Method(N.lamp, J.F2(Kin_21_lamp));
Kin_21.Method(N.hand, J.F0(Kin_21_hand));
Kin_21.Method(N.call, J.F3(Kin_21_call));
Kin_21.Method(N.once, J.F3(Kin_21_once));
Kin_21.Method(N.spot, J.F1(Kin_21_spot));
Kin_21.Method(N.settle, J.F1(Kin_21_settle));
Kin_21.Method(N.land, J.F1(Kin_21_land));
Kin_21.Method(N.leave, J.F1(Kin_21_leave));
Kin_21.Method(N.fireAt, J.F0(Kin_21_fireAt));
Kin_21.Method(N.waterAt, J.F0(Kin_21_waterAt));
Kin_21.Method(N.gust, J.F0(Kin_21_gust));
Kin_21.Method(N.targets, J.F0(Kin_21_targets));
Kin_21.Method(N.solidHit, J.F0(Kin_21_solidHit));
Kin_21.Method(N.interact, J.F1(Kin_21_interact));
Kin_21.Method(N.update, J.F1(Kin_21_update));
Kin_21.Method(N.main, J.F3(Kin_21_main));
Kin_21.Method(N.mist, J.F3(Kin_21_mist));
Kin_21.Method(N.gale, J.F3(Kin_21_gale));
Kin_21.Method(N.dusk, J.F3(Kin_21_dusk));
Kin_21.Method(N.night, J.F0(Kin_21_night));
return default(Val);
}
public static Val Actor_20_ctor(Val self, Val id_25, Val pos_26, Val scene_27, Val lv_28) { _ = M_entities.Keeper_89_ctor(self, ("v-" + J.S(id_25)), pos_26, scene_27);
_ = J.M(M_world.colliders_154, N.pop, ref S[0]);
_ = J.Set(self, N.id, ref S[1], id_25);
_ = J.Set(self, N.lv, ref S[2], lv_28);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[5]), N.userData, ref S[6]), N.level, ref S[7], lv_28);
_ = J.Set(self, N.acts, ref S[8], (Val)J.O0());
_ = J.Set(self, N.now, ref S[10], J.Get(self, N.idle, ref S[9]));
_ = J.Set(self, N.yaw, ref S[14], J.Y(J.Get(J.Get(self, N.model, ref S[11]), N.rotation, ref S[12]), ref S[13]));
_ = J.Set(self, N.watch, ref S[15], true);
_ = J.Set(self, N.move, ref S[16], Val.Null);
return default(Val);
}
public static Val Actor_20_play(Val self, Val name_29, Val once_30, Val p2_2) { Val speed_31 = J.Def(p2_2) ? p2_2 : (Val)(1d);
Val c_32 = J.M(M_cast.animations_24(), N.find, ref S[17], J.F1((_3, a_34) => (Val)(J.Eq(J.Get(a_34, N.name, ref S[18]), name_29))));
if (!J.T(c_32)) { return default(Val);
}
Val a_33 = (J.T(out Val t3, J.GetK(J.Tmp(out Val t2, J.Get(self, N.acts, ref S[19])), name_29)) ? t3 : (Val)J.SetK(t2, name_29, J.M(J.Get(self, N.mixer, ref S[20]), N.clipAction, ref S[21], c_32)));
if ((J.Eq(a_33, J.Get(self, N.now, ref S[22])) && !J.T(once_30))) { _ = J.Set(a_33, N.timeScale, ref S[23], speed_31);
return default(Val);
}
_ = J.M(J.M(a_33, N.reset, ref S[24]), N.setLoop, ref S[25], (J.T(once_30) ? Three.LoopOnce : Three.LoopRepeat), (J.T(once_30) ? 1d : double.PositiveInfinity));
_ = J.Set(a_33, N.clampWhenFinished, ref S[26], true);
_ = J.Set(a_33, N.timeScale, ref S[27], speed_31);
_ = J.M(a_33, N.play, ref S[28]);
if ((J.T(J.Get(self, N.now, ref S[29])) && !J.Eq(J.Get(self, N.now, ref S[30]), a_33))) { _ = J.M(a_33, N.crossFadeFrom, ref S[31], J.Get(self, N.now, ref S[32]), 0.18d, false);
}
_ = J.Set(self, N.now, ref S[33], a_33);
_ = J.Set(self, N.onceT, ref S[35], (J.T(once_30) ? (J.Gn(c_32, N.duration, ref S[34]) / J.N(speed_31)) : 0d));
return default(Val);
}
public static Val Actor_20_fly(Val self, Val to_35, Val T_36, Val hop_37, Val done_38) { _ = J.Set(self, N.move, ref S[39], J.O(L1, J.M(J.Get(self, N.pos, ref S[36]), N.clone, ref S[37]), J.M(to_35, N.clone, ref S[38]), T_36, hop_37, 0d, done_38));
_ = J.Set(self, N.watch, ref S[40], false);
_ = J.M(self, N.play, ref S[41], "Jump_Idle");
return default(Val);
}
public static Val Actor_20_stand(Val self, Val pos_39) { if (J.T(pos_39)) { _ = J.M(J.Get(self, N.pos, ref S[42]), N.copy, ref S[43], pos_39);
}
_ = J.Set(self, N.move, ref S[44], Val.Null);
_ = J.Set(self, N.watch, ref S[45], true);
_ = J.M(self, N.play, ref S[46], "Idle");
if (!J.T(J.Get(self, N.col, ref S[47]))) { _ = J.M(M_world.colliders_154, N.push, ref S[48], J.Set(self, N.col, ref S[57], J.O(L2, J.X(J.Get(self, N.pos, ref S[49]), ref S[50]), J.Z(J.Get(self, N.pos, ref S[51]), ref S[52]), 0.6d, (J.Yn(J.Get(self, N.pos, ref S[53]), ref S[54]) + 2d), (J.Yn(J.Get(self, N.pos, ref S[55]), ref S[56]) - 1d))));
}
return default(Val);
}
public static Val Actor_20_update(Val self, Val dt_40, Val G_41) { Val p_42 = J.Get(J.Get(G_41, N.player, ref S[58]), N.pos, ref S[59]);
Val m_43 = J.Get(self, N.move, ref S[60]);
if (J.T(m_43)) { _ = J.Set(m_43, N.t, ref S[63], Lib.Min(1d, J.N(J.Add(J.Get(m_43, N.t, ref S[61]), (Val)((J.N(dt_40) / J.N(J.Get(m_43, N.T, ref S[62]))))))));
Val k_44 = J.Get(m_43, N.t, ref S[64]);
double e_45 = ((J.N(k_44) * (2d - (J.N(k_44) * 0.6d))) / 1.4d);
_ = J.M(J.Get(self, N.pos, ref S[65]), N.lerpVectors, ref S[66], J.Get(m_43, N.a, ref S[67]), J.Get(m_43, N.to, ref S[68]), e_45);
_ = J.Set(J.Get(self, N.pos, ref S[77]), N.y, ref S[78], ((J.Yn(J.Get(m_43, N.a, ref S[70]), ref S[71]) + ((J.Yn(J.Get(m_43, N.to, ref S[72]), ref S[73]) - J.Yn(J.Get(m_43, N.a, ref S[74]), ref S[75])) * Math.Pow(J.N(k_44), 1.15d))) + (Lib.Sin((J.N(k_44) * Math.PI)) * J.N(J.Get(m_43, N.hop, ref S[76])))));
_ = J.Set(self, N.yaw, ref S[87], (Lib.Atan2((J.Xn(J.Get(m_43, N.to, ref S[79]), ref S[80]) - J.Xn(J.Get(m_43, N.a, ref S[81]), ref S[82])), (J.Zn(J.Get(m_43, N.to, ref S[83]), ref S[84]) - J.Zn(J.Get(m_43, N.a, ref S[85]), ref S[86]))) + (Lib.Sin((J.N(k_44) * 14d)) * 0.25d)));
if (J.Eq(k_44, (Val)(1d))) { _ = J.Set(self, N.move, ref S[88], Val.Null);
if (J.NN(out Val t5, J.Get(m_43, N.done, ref S[89]))) { _ = J.CS(t5, m_43); }
}
} else if ((J.T(J.Get(self, N.watch, ref S[90])) && (Lib.Hypot((J.Xn(p_42, ref S[97]) - J.Xn(J.Get(self, N.pos, ref S[98]), ref S[99])), (J.Zn(p_42, ref S[100]) - J.Zn(J.Get(self, N.pos, ref S[101]), ref S[102]))) < 14d))) { _ = J.Set(self, N.yaw, ref S[110], turn_14(J.Gn(self, N.yaw, ref S[103]), Lib.Atan2((J.Xn(p_42, ref S[104]) - J.Xn(J.Get(self, N.pos, ref S[105]), ref S[106])), (J.Zn(p_42, ref S[107]) - J.Zn(J.Get(self, N.pos, ref S[108]), ref S[109]))), Lib.Min(1d, (J.N(dt_40) * 4d))));
}

if (((J.Gn(self, N.onceT, ref S[112]) > 0d) && (J.Set(self, N.onceT, ref S[116], (J.Gn(self, N.onceT, ref S[115]) - J.N(dt_40))) <= 0d))) { _ = J.M(self, N.play, ref S[117], (J.T(out Val t6, J.Get(self, N.rest, ref S[118])) ? t6 : (Val)("Idle")));
}
_ = J.M(J.Get(J.Get(self, N.model, ref S[119]), N.position, ref S[120]), N.copy, ref S[121], J.Get(self, N.pos, ref S[122]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[123]), N.rotation, ref S[124]), N.set, ref S[125], 0d, J.Get(self, N.yaw, ref S[126]), (J.T(m_43) ? (Lib.Sin((J.N(J.Get(m_43, N.t, ref S[127])) * 14d)) * 0.12d) : 0d));
_ = J.M(J.Get(self, N.mixer, ref S[128]), N.update, ref S[129], dt_40);
_ = J.Set(J.Tmp(out Val t7, J.Get(self, N.person, ref S[130])), N.joy, ref S[134], (J.Gn(t7, N.joy, ref S[131]) + ((0.6d - J.Gn(J.Get(self, N.person, ref S[132]), N.joy, ref S[133])) * Lib.Min(1d, (J.N(dt_40) * 2d)))));
_ = J.M(J.Get(self, N.person, ref S[135]), N.update, ref S[136], dt_40, ((J.T(m_43) || J.T(J.Get(self, N.ran, ref S[137]))) ? 7d : 0d), (J.T(m_43) ? (-3d) : 0d));
return default(Val);
}
public static Val Kin_21_ctor(Val self, Val G_46) { Val S_47 = default(Val);
_ = J.Set(self, N.G, ref S[138], G_46);
_ = J.Set(self, N.t, ref S[139], 0d);
_ = J.Set(self, N.said, ref S[140], (Val)J.O0());
_ = J.Set(self, N.a, ref S[141], (Val)J.O0());
_ = J.Set(self, N.crumbs, ref S[142], J.A());
S_47 = J.Get(G_46, N.state, ref S[143]);
_ = J.Set(self, N.wood, ref S[144], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 8017462d))));
_ = J.Set(self, N.rope, ref S[145], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 13150312d))));
_ = J.Set(self, N.brass, ref S[146], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 13145660d))));
Val make_48(string lv_49, Val pos_50) { Val id_51 = J.GetK(WHO_16, lv_49);
if (J.T((J.NN(out Val t8, J.Get(S_47, N.villagers, ref S[147])) ? J.GetK(t8, id_51) : default(Val)))) { return Val.Null;
}
Val a_52 = J.SetK(J.Get(self, N.a, ref S[150]), lv_49, J.New((Val)Actor_20, id_51, pos_50, J.Get(G_46, N.scene, ref S[149]), lv_49));
if (J.T(J.GetK(S_47, J.GetK(AFTER_15, lv_49)))) { _ = J.M(self, N.settle, ref S[151], a_52);
}
return a_52;
}
_ = J.Set(self, N.props, ref S[157], J.O(L0, J.M(self, N.seat, ref S[152]), J.M(self, N.winch, ref S[153]), J.O(L4, M_world.P_147((Val)("gc3"), (-3.4d), (-3.2d), 0d), !!J.T(J.Get(S_47, N.heart4, ref S[154]))), J.Get(J.Get(G_46, N.home, ref S[155]), N.jar, ref S[156])));
{ Val T_53 = J.Get(J.Get(G_46, N.hot, ref S[158]), N.T, ref S[159]);
Val a_54 = make_48("main", (Val)new Three.Vector3((J.Xn(T_53, ref S[160]) + 2.5d), J.Get(J.Get(G_46, N.hot, ref S[161]), N.top, ref S[162]), (J.Zn(T_53, ref S[163]) + 0.5d)));
if ((J.T(a_54) && !J.T(J.Get(a_54, N.free, ref S[164])))) { _ = J.Set(a_54, N.rest, ref S[165], "Sit_Floor_Idle");
_ = J.M(a_54, N.play, ref S[166], "Sit_Floor_Idle");
_ = J.Set(a_54, N.watch, ref S[167], false);
_ = J.Set(a_54, N.yaw, ref S[168], Lib.Atan2((-2.5d), 0.6d));
}
}
{ Val c_55 = J.Get(J.Get(G_46, N.surf, ref S[169]), N.cis, ref S[170]);
Val w_56 = J.Get(J.Get(J.Get(self, N.props, ref S[171]), N.mist, ref S[172]), N.at, ref S[173]);
double l_57 = Lib.Hypot((J.Xn(w_56, ref S[174]) - J.Xn(c_55, ref S[175])), (J.Zn(w_56, ref S[176]) - J.Zn(c_55, ref S[177])));
Val a_58 = make_48("mist", (Val)new Three.Vector3((J.Xn(c_55, ref S[178]) + (((J.Xn(w_56, ref S[179]) - J.Xn(c_55, ref S[180])) / l_57) * 5.3d)), J.Y(c_55, ref S[181]), (J.Zn(c_55, ref S[182]) + (((J.Zn(w_56, ref S[183]) - J.Zn(c_55, ref S[184])) / l_57) * 5.3d))));
if (J.T(a_58)) { _ = J.Set(a_58, N.tray, ref S[186], J.M(self, N.tray, ref S[185]));
_ = J.Set(J.Get(a_58, N.tray, ref S[188]), N.visible, ref S[189], false);
}
}
{ Val q_59 = J.Get(J.Get(J.Get(self, N.props, ref S[190]), N.gale, ref S[191]), N.at, ref S[192]);
Val a_60 = make_48("gale", (Val)new Three.Vector3((J.Xn(q_59, ref S[193]) - 1.6d), J.Y(q_59, ref S[194]), (J.Zn(q_59, ref S[195]) - 1d)));
if (J.T(a_60)) { _ = J.Set(a_60, N.kite, ref S[197], J.M(self, N.kite, ref S[196]));
_ = J.Set(J.Get(a_60, N.kite, ref S[199]), N.visible, ref S[200], false);
}
}
{ Val j_61 = J.Get(J.Get(G_46, N.home, ref S[201]), N.jar, ref S[202]);
Val a_62 = make_48("dusk", J.M(J.Get(j_61, N.pos, ref S[203]), N.clone, ref S[204]));
if (J.T(a_62)) { _ = J.M(self, N.lamp, ref S[205], a_62, !J.T(J.Get(a_62, N.free, ref S[206])));
if (J.T(J.Get(a_62, N.free, ref S[207]))) { _ = J.Set(j_61, N.dead, ref S[208], true);
} else { _ = J.Set(a_62, N.rest, ref S[209], "Sit_Floor_Idle");
_ = J.M(a_62, N.play, ref S[210], "Sit_Floor_Idle");
_ = J.Set(a_62, N.watch, ref S[211], false);
}
} else { _ = J.Set(j_61, N.dead, ref S[212], true);
}
}
_ = J.M(self, N.hand, ref S[213]);
return default(Val);
}
public static Val Kin_21_put(Val self, Val m_63, Val lv_64) { _ = J.M(m_63, N.traverse, ref S[214], J.F1((_10, o_65) => { if (J.T(J.Get(o_65, N.isMesh, ref S[215]))) { _ = J.Set(o_65, N.castShadow, ref S[217], J.Set(o_65, N.receiveShadow, ref S[216], true));
}
return default(Val);
}));
_ = J.Set(J.Get(m_63, N.userData, ref S[219]), N.level, ref S[220], lv_64);
_ = J.M(J.Get(J.Get(self, N.G, ref S[221]), N.scene, ref S[222]), N.add, ref S[223], m_63);
return m_63;
}
public static Val Kin_21_seat(Val self) { Val H_66 = J.Get(J.Get(self, N.G, ref S[224]), N.hot, ref S[225]);
Val g_67 = (Val)new Three.Group();
Val rug_68 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.15d, 1.2d, 0.09d, 20d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 10111546d))));
_ = J.Set(J.Get(rug_68, N.position, ref S[227]), N.y, ref S[228], 0.04d);
_ = J.M(g_67, N.add, ref S[229], rug_68);
_ = J.M(J.Get(g_67, N.position, ref S[230]), N.set, ref S[231], (J.Xn(J.Get(H_66, N.T, ref S[232]), ref S[233]) + 2.5d), J.Get(H_66, N.top, ref S[234]), (J.Zn(J.Get(H_66, N.T, ref S[235]), ref S[236]) + 0.5d));
_ = J.Set(J.Get(g_67, N.rotation, ref S[238]), N.y, ref S[239], 2.4d);
Val pot_69 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.3d, 14d, 10d), J.Get(self, N.brass, ref S[240]));
_ = J.Set(J.Get(pot_69, N.scale, ref S[242]), N.y, ref S[243], 0.85d);
_ = J.M(J.Get(pot_69, N.position, ref S[244]), N.set, ref S[245], (-1.5d), 0.26d, 0.5d);
_ = J.M(g_67, N.add, ref S[246], pot_69);
Val sp_70 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.08d, 0.36d, 7d), J.Get(self, N.brass, ref S[247]));
_ = J.Set(J.Get(sp_70, N.rotation, ref S[249]), N.z, ref S[250], (-0.9d));
_ = J.M(J.Get(sp_70, N.position, ref S[251]), N.set, ref S[252], (-1.2d), 0.34d, 0.5d);
_ = J.M(g_67, N.add, ref S[253], sp_70);
Val h_71 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.2d, 0.03d, 6d, 14d, Math.PI), J.Get(self, N.wood, ref S[254]));
_ = J.M(J.Get(h_71, N.position, ref S[255]), N.set, ref S[256], (-1.5d), 0.48d, 0.5d);
_ = J.M(g_67, N.add, ref S[257], h_71);
{ double i_72 = 0d;
for (; (i_72 < 7d); i_72++) { { Val s_73 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.07d, 1d, 6d), J.Get(self, N.wood, ref S[258]));
_ = J.M(J.Get(s_73, N.rotation, ref S[259]), N.set, ref S[260], (Math.PI / 2d), 0d, (0.3d + ((i_72 % 3d) * 0.12d)));
_ = J.M(J.Get(s_73, N.position, ref S[261]), N.set, ref S[262], ((-0.6d) + ((i_72 % 4d) * 0.15d)), (0.08d + (Math.Floor((i_72 / 4d)) * 0.13d)), (-1.7d));
_ = J.M(g_67, N.add, ref S[263], s_73);
} } }
return J.M(self, N.put, ref S[264], g_67, "main");
}
public static Val Kin_21_winch(Val self) { Val c_74 = J.Get(J.Get(J.Get(self, N.G, ref S[265]), N.surf, ref S[266]), N.cis, ref S[267]);
Val g_75 = (Val)new Three.Group();
Val gate_76 = (Val)new Three.Group();
Val rod_77(Val a_89, Val b_90, double r_91, Val mat_92, Val par_93) { Val d_94 = J.M(J.M(b_90, N.clone, ref S[268]), N.sub, ref S[269], a_89);
Val m_95 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_91 * 0.85d), r_91, J.M(d_94, N.length, ref S[270]), 8d), mat_92);
_ = J.M(J.M(J.M(J.Get(m_95, N.position, ref S[271]), N.copy, ref S[272], a_89), N.add, ref S[273], b_90), N.multiplyScalar, ref S[274], 0.5d);
_ = J.M(J.Get(m_95, N.quaternion, ref S[275]), N.setFromUnitVectors, ref S[276], (Val)new Three.Vector3(0d, 1d, 0d), J.M(d_94, N.normalize, ref S[277]));
_ = J.M(par_93, N.add, ref S[278], m_95);
return m_95;
}
Val V_78(double x_96, double y_97, double z_98) => (Val)new Three.Vector3(x_96, y_97, z_98);
_ = J.M(J.Get(g_75, N.position, ref S[279]), N.copy, ref S[280], c_74);
Val top_79 = V_78(0d, 6.4d, 0d);
{ double i_99 = 0d;
for (; (i_99 < 3d); i_99++) { { double a_100 = ((i_99 * 2.094d) + 0.5d);
_ = rod_77(V_78((Lib.Cos(a_100) * 4.3d), 0d, (Lib.Sin(a_100) * 4.3d)), J.M(J.M(top_79, N.clone, ref S[281]), N.add, ref S[282], V_78(((-Lib.Cos(a_100)) * 0.3d), 0.4d, ((-Lib.Sin(a_100)) * 0.3d))), 0.13d, J.Get(self, N.wood, ref S[283]), gate_76);
} } }
{ double i_101 = 0d;
for (; (i_101 < 3d); i_101++) { { Val m_102 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.3d, 0.07d, 6d, 14d), J.Get(self, N.rope, ref S[284]));
_ = J.Set(J.Get(m_102, N.rotation, ref S[286]), N.x, ref S[287], (Math.PI / 2d));
_ = J.M(J.Get(m_102, N.position, ref S[288]), N.set, ref S[289], 0d, (6.2d + (i_101 * 0.14d)), 0d);
_ = J.M(gate_76, N.add, ref S[290], m_102);
} } }
_ = rod_77(V_78(0d, 6.3d, 0d), V_78(0d, 2.2d, 0d), 0.06d, J.Get(self, N.rope, ref S[291]), gate_76);
{ Arr t18 = (kept159 ??= J.It(J.A(0d, 1.05d))); for (int it18 = 0; it18 < t18.n; it18++) { Val s_103 = t18.a[it18];
{ Val m_104 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.35d, 0.07d, 6d, 20d), J.Get(self, N.rope, ref S[292]));
_ = J.Set(J.Get(m_104, N.position, ref S[294]), N.y, ref S[295], 1.2d);
_ = J.Set(J.Get(m_104, N.rotation, ref S[297]), N.y, ref S[298], (J.N(s_103) * 1.5d));
_ = J.Set(J.Get(m_104, N.scale, ref S[300]), N.y, ref S[301], 0.9d);
_ = J.M(gate_76, N.add, ref S[302], m_104);
} } }
Val spoon_80 = (Val)new Three.Group();
_ = rod_77(V_78(0d, 0d, 0d), V_78(0d, 4.6d, 0d), 0.1d, J.Get(self, N.brass, ref S[303]), spoon_80);
Val bowl_81 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.75d, 18d, 12d), J.Get(self, N.brass, ref S[304]));
_ = J.M(J.Get(bowl_81, N.scale, ref S[305]), N.set, ref S[306], 0.8d, 1.15d, 0.28d);
_ = J.Set(J.Get(bowl_81, N.position, ref S[308]), N.y, ref S[309], 5.2d);
_ = J.M(spoon_80, N.add, ref S[310], bowl_81);
_ = J.M(J.Get(spoon_80, N.position, ref S[311]), N.set, ref S[312], (-2.4d), 0.2d, 2.6d);
_ = J.M(J.Get(spoon_80, N.rotation, ref S[313]), N.set, ref S[314], (-0.42d), 0d, (-0.34d));
_ = J.M(gate_76, N.add, ref S[315], spoon_80);
_ = J.M(g_75, N.add, ref S[316], gate_76);
Val w_82 = (Val)new Three.Group();
double l_83 = Lib.Hypot((J.Xn(J.M(J.Get(J.Get(self, N.G, ref S[317]), N.surf, ref S[318]), N.pt, ref S[319], J.Get(J.Get(J.Get(self, N.G, ref S[320]), N.surf, ref S[321]), N.down, ref S[322]), 2.2d), ref S[323]) - J.Xn(c_74, ref S[324])), (J.Zn(J.M(J.Get(J.Get(self, N.G, ref S[325]), N.surf, ref S[326]), N.pt, ref S[327], J.Get(J.Get(J.Get(self, N.G, ref S[328]), N.surf, ref S[329]), N.down, ref S[330]), 2.2d), ref S[331]) - J.Zn(c_74, ref S[332])));
Val q_84 = J.M(J.Get(J.Get(self, N.G, ref S[333]), N.surf, ref S[334]), N.pt, ref S[335], J.Get(J.Get(J.Get(self, N.G, ref S[336]), N.surf, ref S[337]), N.down, ref S[338]), 2.2d);
double a_85 = (Lib.Atan2((J.Zn(q_84, ref S[339]) - J.Zn(c_74, ref S[340])), (J.Xn(q_84, ref S[341]) - J.Xn(c_74, ref S[342]))) + 1.1d);
Val at_86 = V_78((J.Xn(c_74, ref S[343]) + (Lib.Cos(a_85) * 5d)), J.Yn(c_74, ref S[344]), (J.Zn(c_74, ref S[345]) + (Lib.Sin(a_85) * 5d)));
_ = J.M(J.Get(w_82, N.position, ref S[346]), N.set, ref S[347], (J.Xn(at_86, ref S[348]) - J.Xn(c_74, ref S[349])), 1d, (J.Zn(at_86, ref S[350]) - J.Zn(c_74, ref S[351])));
_ = J.Set(J.Get(w_82, N.rotation, ref S[353]), N.y, ref S[354], (-a_85));
Val drum_87 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.4d, 0.4d, 1d, 14d), J.Get(self, N.rope, ref S[355]));
_ = J.Set(J.Get(drum_87, N.rotation, ref S[357]), N.x, ref S[358], (Math.PI / 2d));
_ = J.M(w_82, N.add, ref S[359], drum_87);
Val wh_88 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.55d, 0.07d, 8d, 20d), J.Get(self, N.brass, ref S[360]));
_ = J.Set(J.Get(wh_88, N.position, ref S[362]), N.z, ref S[363], 0.7d);
_ = J.M(w_82, N.add, ref S[364], wh_88);
{ double i_105 = 0d;
for (; (i_105 < 3d); i_105++) { { Val m_106 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.04d, 0.04d, 1.1d, 6d), J.Get(self, N.brass, ref S[365]));
_ = J.Set(J.Get(m_106, N.position, ref S[367]), N.z, ref S[368], 0.7d);
_ = J.Set(J.Get(m_106, N.rotation, ref S[370]), N.z, ref S[371], (i_105 * 1.047d));
_ = J.M(w_82, N.add, ref S[372], m_106);
} } }
_ = J.M(g_75, N.add, ref S[373], w_82);
{ Arr t28 = (kept160 ??= J.It(J.A((-0.65d), 0.65d))); for (int it28 = 0; it28 < t28.n; it28++) { Val z_107 = t28.a[it28];
{ _ = rod_77(J.M(V_78((J.Xn(at_86, ref S[374]) - J.Xn(c_74, ref S[375])), 0d, (J.Zn(at_86, ref S[376]) - J.Zn(c_74, ref S[377]))), N.add, ref S[378], V_78((Lib.Sin(a_85) * J.N(z_107)), 0d, ((-Lib.Cos(a_85)) * J.N(z_107)))), J.M(V_78((J.Xn(at_86, ref S[379]) - J.Xn(c_74, ref S[380])), 1.1d, (J.Zn(at_86, ref S[381]) - J.Zn(c_74, ref S[382]))), N.add, ref S[383], V_78((Lib.Sin(a_85) * J.N(z_107)), 0d, ((-Lib.Cos(a_85)) * J.N(z_107)))), 0.12d, J.Get(self, N.wood, ref S[384]), g_75);
} } }
_ = J.M(self, N.put, ref S[385], g_75, "mist");
_ = J.M(self, N.boat, ref S[386]);
if (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[387]), N.state, ref S[388]), N.heart2, ref S[389]))) { _ = J.Set(gate_76, N.visible, ref S[390], false);
}
return J.O(L5, gate_76, w_82, at_86, (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[391]), N.state, ref S[392]), N.heart2, ref S[393])) ? 1d : 0d), l_83);
}
public static Val Kin_21_boat(Val self) { Val g_111 = default(Val);
Val G_108 = J.Get(self, N.G, ref S[394]);
Val c_109 = M_world.P_147((Val)("mist"), 0d, 0d, 0d);
Val q_110 = M_world.P_147((Val)("mist"), (-12.1d), 16.7d, 0d);
g_111 = (Val)new Three.Group();
Val hull_112 = (Val)new Three.Group();
Val red_113 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 11554876d)));
Val cream_114 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 15260864d)));
_ = J.Set(q_110, N.y, ref S[398], M_world.groundAt_144(J.Xn(q_110, ref S[395]), J.Zn(q_110, ref S[396]), (J.Yn(c_109, ref S[397]) + 10d)));
Val h_115 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1d, 28d, 16d, 0d, (Math.PI * 2d), (Math.PI / 2d), (Math.PI / 2d)), red_113);
_ = J.M(J.Get(h_115, N.scale, ref S[399]), N.set, ref S[400], 3.4d, 1.35d, 1.6d);
_ = J.Set(J.Get(h_115, N.position, ref S[402]), N.y, ref S[403], 1.75d);
_ = J.M(hull_112, N.add, ref S[404], h_115);
Val deck_116 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 1d, 0.12d, 28d), J.Get(self, N.wood, ref S[405]));
_ = J.M(J.Get(deck_116, N.scale, ref S[406]), N.set, ref S[407], 3.4d, 1d, 1.6d);
_ = J.Set(J.Get(deck_116, N.position, ref S[409]), N.y, ref S[410], 1.78d);
_ = J.M(hull_112, N.add, ref S[411], deck_116);
Val rim_117 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1d, 0.045d, 8d, 40d), cream_114);
_ = J.Set(J.Get(rim_117, N.rotation, ref S[413]), N.x, ref S[414], (Math.PI / 2d));
_ = J.M(J.Get(rim_117, N.scale, ref S[415]), N.set, ref S[416], 3.42d, 1.62d, 1.6d);
_ = J.Set(J.Get(rim_117, N.position, ref S[418]), N.y, ref S[419], 1.84d);
_ = J.M(hull_112, N.add, ref S[420], rim_117);
{ Arr t33 = (kept161 ??= J.It(J.A(J.A((-1.8d), (-0.7d)), J.A((-1.8d), 0.7d), J.A(1.4d, (-0.7d)), J.A(1.4d, 0.7d)))); for (int it33 = 0; it33 < t33.n; it33++) { Val x_126 = J.At(t33.a[it33], 0d);
Val z_127 = J.At(t33.a[it33], 1d);
{ Val m_128 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.06d, 1.7d, 6d), cream_114);
_ = J.M(J.Get(m_128, N.position, ref S[421]), N.set, ref S[422], x_126, 2.6d, z_127);
_ = J.M(hull_112, N.add, ref S[423], m_128);
} } }
Val roof_118 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(3.9d, 0.14d, 2d), red_113);
_ = J.M(J.Get(roof_118, N.position, ref S[424]), N.set, ref S[425], (-0.2d), 3.5d, 0d);
_ = J.M(hull_112, N.add, ref S[426], roof_118);
Val bench_119 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.4d, 0.4d, 0.5d), J.Get(self, N.wood, ref S[427]));
_ = J.M(J.Get(bench_119, N.position, ref S[428]), N.set, ref S[429], (-0.2d), 2.05d, 0d);
_ = J.M(hull_112, N.add, ref S[430], bench_119);
_ = J.M(g_111, N.add, ref S[431], hull_112);
_ = J.Set(self, N.wheels, ref S[443], J.M(J.A(J.A((-1.7d), 1.5d), J.A(1.7d, 1.5d), J.A((-1.7d), (-1.5d)), J.A(1.7d, (-1.5d))), N.map, ref S[432], J.F1((_16, p16_0) => { Val x_129 = J.At(p16_0, 0d);
Val z_130 = J.At(p16_0, 1d);
Val w_131 = (Val)new Three.Group();
_ = J.M(w_131, N.add, ref S[433], (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.62d, 0.1d, 8d, 20d), J.Get(self, N.wood, ref S[434])));
{ double i_132 = 0d;
for (; (i_132 < 4d); i_132++) { { Val m_133 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, 1.2d, 6d), J.Get(self, N.wood, ref S[435]));
_ = J.Set(J.Get(m_133, N.rotation, ref S[437]), N.z, ref S[438], (i_132 * 0.785d));
_ = J.M(w_131, N.add, ref S[439], m_133);
} } }
_ = J.M(J.Get(w_131, N.position, ref S[440]), N.set, ref S[441], x_129, 0.7d, z_130);
_ = J.M(g_111, N.add, ref S[442], w_131);
return w_131;
})));
_ = J.M(J.Get(g_111, N.position, ref S[444]), N.copy, ref S[445], q_110);
_ = J.Set(J.Get(g_111, N.rotation, ref S[447]), N.y, ref S[448], 0.5d);
_ = J.M(self, N.put, ref S[449], g_111, "mist");
Val s_120 = (Val)new Three.Group();
Val post_121 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.08d, 0.1d, 1.7d, 7d), J.Get(self, N.wood, ref S[450]));
_ = J.Set(J.Get(post_121, N.position, ref S[452]), N.y, ref S[453], 0.8d);
_ = J.M(s_120, N.add, ref S[454], post_121);
Val box_122 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.6d, 0.42d, 0.4d), J.Get(self, N.brass, ref S[455]));
_ = J.M(J.Get(box_122, N.position, ref S[456]), N.set, ref S[457], 0d, 1.15d, 0.2d);
_ = J.M(s_120, N.add, ref S[458], box_122);
Val board_123 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.5d, 0.75d, 0.1d), cream_114);
_ = J.Set(J.Get(board_123, N.position, ref S[460]), N.y, ref S[461], 2d);
_ = J.M(s_120, N.add, ref S[462], board_123);
Val sp_124 = (Val)new Three.Vector3((J.Xn(q_110, ref S[463]) + 1.6d), 0d, (J.Zn(q_110, ref S[464]) + 3.4d));
_ = J.Set(sp_124, N.y, ref S[468], M_world.groundAt_144(J.Xn(sp_124, ref S[465]), J.Zn(sp_124, ref S[466]), (J.Yn(c_109, ref S[467]) + 10d)));
_ = J.M(J.Get(s_120, N.position, ref S[469]), N.copy, ref S[470], sp_124);
_ = J.Set(J.Get(s_120, N.rotation, ref S[472]), N.y, ref S[473], 0.5d);
_ = J.M(self, N.put, ref S[474], s_120, "mist");
_ = J.M(M_world.colliders_154, N.push, ref S[475], J.O(L6, J.X(q_110, ref S[476]), J.Z(q_110, ref S[477]), 2d, (J.Yn(q_110, ref S[478]) + 3d)));
Val pf_125 = J.O(L7, J.X(q_110, ref S[479]), J.Z(q_110, ref S[480]), 1.9d, (J.Yn(q_110, ref S[481]) + 3.57d), (J.Yn(q_110, ref S[482]) + 3.2d), true);
_ = J.M(J.Get(G_108, N.platforms, ref S[483]), N.push, ref S[484], pf_125);
_ = J.Set(self, N.fer, ref S[485], J.O(L8, g_111, hull_112, q_110, sp_124, (-1d), pf_125, 0.5d));
if (J.T(J.Get(J.Get(G_108, N.state, ref S[486]), N.ticket, ref S[487]))) { _ = J.M(self, N.broke, ref S[488]);
}
return default(Val);
}
public static Val Kin_21_broke(Val self) { Val f_134 = J.Get(self, N.fer, ref S[489]);
Val w_135 = J.At(J.Get(self, N.wheels, ref S[490]), 1d);
_ = J.Set(J.Get(J.Get(f_134, N.hull, ref S[493]), N.rotation, ref S[494]), N.x, ref S[495], 0d);
_ = J.Set(J.Get(J.Get(f_134, N.hull, ref S[498]), N.rotation, ref S[499]), N.z, ref S[500], (-0.1d));
_ = J.Set(J.Get(J.Get(f_134, N.hull, ref S[503]), N.position, ref S[504]), N.y, ref S[505], (-0.12d));
_ = J.Set(J.Get(w_135, N.rotation, ref S[507]), N.x, ref S[508], (Math.PI / 2d));
_ = J.M(J.Get(w_135, N.position, ref S[509]), N.set, ref S[510], 3.2d, 0.12d, 2.6d);
return default(Val);
}
public static Val Kin_21_ticket(Val self) { Val G_136 = J.Get(self, N.G, ref S[511]);
if ((J.N(J.Get(J.Get(G_136, N.state, ref S[514]), N.motes, ref S[515])) < 5d)) { _ = J.M(J.Get(G_136, N.ui, ref S[516]), N.hint, ref S[517], "Tickets are 5 motes.", 4d);
return default(Val);
}
_ = J.Set(J.Tmp(out Val t43, J.Get(G_136, N.state, ref S[518])), N.motes, ref S[520], (J.N(J.Get(t43, N.motes, ref S[519])) - 5d));
_ = J.M(J.Get(G_136, N.ui, ref S[521]), N.motes, ref S[522], J.Get(J.Get(G_136, N.state, ref S[523]), N.motes, ref S[524]));
_ = J.Set(J.Get(G_136, N.state, ref S[526]), N.ticket, ref S[527], 1d);
_ = J.Set(J.Get(self, N.fer, ref S[529]), N.t, ref S[530], 0d);
_ = M_audio.sfx_20((Val)("buy"), 1d);
_ = J.M(G_136, N.save, ref S[531]);
return default(Val);
}
public static Val Kin_21_ride(Val self, Val dt_137) { Val f_138 = J.Get(self, N.fer, ref S[532]);
if (((J.N(J.Get(f_138, N.t, ref S[534])) < 0d) || (J.N(J.Get(f_138, N.t, ref S[536])) > 4d))) { return default(Val);
}
Val G_139 = J.Get(self, N.G, ref S[537]);
Val a_140 = J.Get(f_138, N.t, ref S[538]);
_ = J.Set(f_138, N.t, ref S[540], J.Add(J.Get(f_138, N.t, ref S[539]), dt_137));
Val t_141 = J.Get(f_138, N.t, ref S[541]);
_ = J.Set(J.Get(J.Get(f_138, N.hull, ref S[544]), N.rotation, ref S[545]), N.x, ref S[546], ((Lib.Sin((J.N(t_141) * 40d)) * 0.03d) * ((J.N(t_141) < 2d) ? 1d : 0d)));
_ = J.Set(J.Get(J.Get(f_138, N.hull, ref S[549]), N.position, ref S[550]), N.y, ref S[551], ((Lib.Sin((J.N(t_141) * 33d)) * 0.05d) * ((J.N(t_141) < 2d) ? 1d : 0d)));
if (((J.N(t_141) < 2d) && (Lib.Random() < (J.N(dt_137) * 20d)))) { _ = M_fx.spawn_19(J.M(J.M(v_13, N.copy, ref S[552], J.Get(f_138, N.q, ref S[553])), N.setY, ref S[554], (J.Yn(J.Get(f_138, N.q, ref S[555]), ref S[556]) + 3.8d)), J.O(L9, 1d, 3d, 0d), J.O(L10, 14211288d, 0.9d, 0.6d));
}
if (((J.N(a_140) < 1d) && (J.N(t_141) >= 1d))) { _ = M_audio.sfx_20((Val)("clang"), 1d);
}
if ((J.N(t_141) > 2d)) { double k_142 = Lib.Min(1d, (J.N(t_141) - 2d));
Val w_143 = J.At(J.Get(self, N.wheels, ref S[557]), 1d);
if ((J.N(a_140) <= 2d)) { _ = M_audio.sfx_20((Val)("clang"), 1d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_139, N.shake, ref S[558], 0.2d);
}
_ = J.Set(J.Get(w_143, N.rotation, ref S[560]), N.x, ref S[561], ((k_142 * Math.PI) / 2d));
_ = J.M(J.Get(w_143, N.position, ref S[562]), N.set, ref S[563], (1.7d + (k_142 * 1.5d)), ((0.7d - (k_142 * 0.58d)) + (Lib.Sin((k_142 * Math.PI)) * 0.7d)), (1.5d + (k_142 * 1.1d)));
_ = J.Set(J.Get(J.Get(f_138, N.hull, ref S[566]), N.rotation, ref S[567]), N.x, ref S[568], 0d);
_ = J.Set(J.Get(J.Get(f_138, N.hull, ref S[571]), N.rotation, ref S[572]), N.z, ref S[573], ((-0.1d) * k_142));
_ = J.Set(J.Get(J.Get(f_138, N.hull, ref S[576]), N.position, ref S[577]), N.y, ref S[578], ((-0.12d) * k_142));
}
if (((J.N(a_140) < 3.4d) && (J.N(t_141) >= 3.4d))) { _ = J.M(J.Get(G_139, N.ui, ref S[579]), N.call, ref S[580], "Ember", "Is that it? Is that the whole ride?", 4d);
}
return default(Val);
}
public static Val Kin_21_tray(Val self) { Val g_144 = (Val)new Three.Group();
Val m_145 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.95d, 0.8d, 0.09d, 26d), (Val)new Three.MeshLambertMaterial(J.O(L11, 14212324d, 2764342d)));
_ = J.M(g_144, N.add, ref S[581], m_145);
Val r_146 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.94d, 0.06d, 6d, 28d), J.Get(self, N.brass, ref S[582]));
_ = J.Set(J.Get(r_146, N.rotation, ref S[584]), N.x, ref S[585], (Math.PI / 2d));
_ = J.Set(J.Get(r_146, N.position, ref S[587]), N.y, ref S[588], 0.05d);
_ = J.M(g_144, N.add, ref S[589], r_146);
return J.M(self, N.put, ref S[590], g_144, "mist");
}
public static Val Kin_21_kite(Val self) { Val g_147 = (Val)new Three.Group();
Val geo_148 = (Val)new Three.BufferGeometry();
_ = J.M(geo_148, N.setAttribute, ref S[591], "position", (Val)new Three.Float32BufferAttribute(J.A(0d, 0d, 1.9d, (-1.7d), (-0.25d), 0d, 0d, 0.35d, 0d, 0d, 0d, 1.9d, 0d, 0.35d, 0d, 1.7d, (-0.25d), 0d, (-1.7d), (-0.25d), 0d, 0d, 0d, (-1.5d), 0d, 0.35d, 0d, 0d, 0.35d, 0d, 0d, 0d, (-1.5d), 1.7d, (-0.25d), 0d), 3d));
_ = J.M(geo_148, N.computeVertexNormals, ref S[592]);
Val m_149 = (Val)new Three.Mesh(geo_148, (Val)new Three.MeshLambertMaterial(J.O(L12, 14178362d, Three.DoubleSide, 3805704d)));
_ = J.Set(J.Get(m_149, N.position, ref S[594]), N.y, ref S[595], 3.6d);
_ = J.Set(J.Get(m_149, N.userData, ref S[597]), N.crisp, ref S[598], true);
_ = J.M(g_147, N.add, ref S[599], m_149);
{ Arr t56 = (kept162 ??= J.It(J.A((-1d), 1d))); for (int it56 = 0; it56 < t56.n; it56++) { Val s_150 = t56.a[it56];
{ Val l_151 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.02d, 0.02d, 2.1d, 4d), J.Get(self, N.rope, ref S[600]));
_ = J.M(J.Get(l_151, N.position, ref S[601]), N.set, ref S[602], (J.N(s_150) * 0.3d), 2.6d, 0d);
_ = J.Set(J.Get(l_151, N.rotation, ref S[604]), N.z, ref S[605], ((-J.N(s_150)) * 0.12d));
_ = J.M(g_147, N.add, ref S[606], l_151);
} } }
return J.M(self, N.put, ref S[607], g_147, "gale");
}
public static Val Kin_21_lamp(Val self, Val a_152, Val full_153) { Val g_154 = (Val)new Three.Group();
Val glass_155 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.17d, 0.17d, 0.34d, 12d), (Val)new Three.MeshBasicMaterial(J.O(L13, (J.T(full_153) ? 16767120d : 4868698d), true, 0.75d)));
Val cap_156 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.19d, 0.19d, 0.07d, 12d), J.Get(self, N.brass, ref S[608]));
Val glow_157 = M_fx.glowSprite_24((Val)(16758880d), (J.T(full_153) ? 2.6d : 0.01d), 0.7d);
_ = J.Set(J.Get(cap_156, N.position, ref S[610]), N.y, ref S[611], 0.2d);
_ = J.M(g_154, N.add, ref S[612], glass_155, cap_156, glow_157);
_ = J.Set(J.Get(g_154, N.position, ref S[614]), N.y, ref S[615], (-0.25d));
_ = J.M(J.Get(J.Get(J.Get(a_152, N.person, ref S[616]), N.b, ref S[617]), N.handslotr, ref S[618]), N.add, ref S[619], g_154);
_ = J.Set(a_152, N.jar, ref S[620], J.O(L14, glass_155, glow_157));
return default(Val);
}
public static Val Kin_21_hand(Val self) { Val c_158 = default(Val);
double ox_159 = default(double);
double oz_160 = default(double);
double rot_161 = default(double);
Val L_162 = default(Val);
double N_165 = default(double);
double st_166 = default(double);
Val pos_167 = default(Val);
Val col_168 = default(Val);
Val id_170 = default(Val);
c_158 = M_world.P_147((Val)("mist"), 0d, 0d, 0d);
ox_159 = (J.Xn(c_158, ref S[621]) - 5d);
oz_160 = (J.Zn(c_158, ref S[622]) + 13.5d);
rot_161 = 2.7d;
L_162 = J.A();
double cap_163(double x_174, double y_175, double ax_176, double ay_177, double bx_178, double by_179, double r_180) { double dx_181 = (bx_178 - ax_176);
double dy_182 = (by_179 - ay_177);
double k_183 = Lib.Max(0d, Lib.Min(1d, ((((x_174 - ax_176) * dx_181) + ((y_175 - ay_177) * dy_182)) / ((dx_181 * dx_181) + (dy_182 * dy_182)))));
return (Lib.Hypot(((x_174 - ax_176) - (dx_181 * k_183)), ((y_175 - ay_177) - (dy_182 * k_183))) - (r_180 * (1d - (k_183 * 0.22d))));
}
double sd_164(double x_184, double y_185) => Lib.Min(Lib.Min(Lib.Min(Lib.Min(Lib.Min(Lib.Min(cap_163(x_184, y_185, (-0.7d), (-1.2d), 0.7d, (-1d), 2.1d), cap_163(x_184, y_185, (-0.8d), 0d, 0.9d, 0.2d, 1.9d)), cap_163(x_184, y_185, (-2d), 1.4d, (-2.9d), 5.2d, 0.62d)), cap_163(x_184, y_185, (-0.7d), 1.8d, (-0.95d), 6.5d, 0.68d)), cap_163(x_184, y_185, 0.75d, 1.8d, 1.05d, 6.3d, 0.66d)), cap_163(x_184, y_185, 2d, 1d, 2.9d, 4.7d, 0.56d)), cap_163(x_184, y_185, (-1.8d), (-1.6d), (-4.7d), 0.9d, 0.72d));
N_165 = 72d;
st_166 = 0.21d;
pos_167 = J.A();
col_168 = J.A();
Val idx_169 = J.A();
id_170 = Lib.New_Map();
Val at_171(double i_186, double j_187) { double key_188 = ((i_186 * 1000d) + j_187);
if (J.T(J.M(id_170, N.has, ref S[623], key_188))) { return J.M(id_170, N.get, ref S[624], key_188);
}
double x_189 = ((i_186 - (N_165 / 2d)) * st_166);
double y_190 = ((j_187 - (N_165 / 2d)) * st_166);
double d_191 = sd_164(x_189, (y_190 - 0.6d));
double wx_192 = ((ox_159 + (x_189 * Lib.Cos(rot_161))) - (y_190 * Lib.Sin(rot_161)));
double wz_193 = ((oz_160 + (x_189 * Lib.Sin(rot_161))) + (y_190 * Lib.Cos(rot_161)));
_ = J.M(pos_167, N.push, ref S[625], wx_192, ((M_world.groundAt_144(wx_192, wz_193, (J.Yn(c_158, ref S[626]) + 6d)) + 0.07d) + Lib.Max(0d, (0.16d - (Math.Abs((d_191 - 0.2d)) * 0.5d)))), wz_193);
bool dark_194 = (d_191 < 0d);
_ = J.M(col_168, N.push, ref S[627], (dark_194 ? 0.05d : 0.2d), (dark_194 ? 0.05d : 0.19d), (dark_194 ? 0.07d : 0.22d), (dark_194 ? Lib.Min(0.8d, ((-d_191) * 2.2d)) : Lib.Max(0d, (0.45d - (d_191 * 1.2d)))));
_ = J.M(id_170, N.set, ref S[628], key_188, J.Len(L_162));
_ = J.M(L_162, N.push, ref S[629], 1d);
return (Val)((J.Len(L_162) - 1d));
}
{ double i_195 = 0d;
for (; (i_195 < N_165); i_195++) { { { double j_196 = 0d;
for (; (j_196 < N_165); j_196++) { { if ((sd_164(((i_195 - (N_165 / 2d)) * st_166), (((j_196 - (N_165 / 2d)) * st_166) - 0.6d)) < 0.55d)) { Val a_197 = at_171(i_195, j_196);
Val b_198 = at_171((i_195 + 1d), j_196);
Val d_199 = at_171(i_195, (j_196 + 1d));
Val e_200 = at_171((i_195 + 1d), (j_196 + 1d));
_ = J.M(idx_169, N.push, ref S[630], a_197, d_199, b_198, b_198, d_199, e_200);
}
} } }
} } }
Val g_172 = (Val)new Three.BufferGeometry();
_ = J.M(g_172, N.setAttribute, ref S[631], "position", (Val)new Three.Float32BufferAttribute(pos_167, 3d));
_ = J.M(g_172, N.setAttribute, ref S[632], "color", (Val)new Three.Float32BufferAttribute(col_168, 4d));
_ = J.M(g_172, N.setIndex, ref S[633], idx_169);
_ = J.M(g_172, N.computeVertexNormals, ref S[634]);
Val m_173 = J.Set(self, N.print, ref S[635], (Val)new Three.Mesh(g_172, (Val)new Three.MeshBasicMaterial(J.O(L15, true, true, false, true, (-2d), (-2d)))));
_ = J.Set(J.Get(m_173, N.userData, ref S[637]), N.crisp, ref S[638], true);
_ = J.Set(J.Get(m_173, N.userData, ref S[640]), N.level, ref S[641], "mist");
_ = J.Set(m_173, N.receiveShadow, ref S[642], false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[643]), N.scene, ref S[644]), N.add, ref S[645], m_173);
return default(Val);
}
public static Val Kin_21_call(Val self, Val id_201, Val text_202, Val secs_203) { Val d_204 = (J.Eq(id_201, (Val)("sable")) ? (Val)("Sable") : J.Add(J.M(J.At(id_201, 0d), N.toUpperCase, ref S[646]), J.M(id_201, N.slice, ref S[647], 1d)));
_ = J.M(J.Get(J.Get(self, N.G, ref S[648]), N.ui, ref S[649]), N.call, ref S[650], d_204, text_202, secs_203);
_ = M_audio.sfx_20((Val)("talk"), 1d);
_ = J.Set(self, N.quietT, ref S[651], 0d);
return default(Val);
}
public static Val Kin_21_once(Val self, Val id_205, Val key_206, Val text_207) { if (J.T(J.GetK(J.Get(self, N.said, ref S[652]), key_206))) { return (Val)(false);
}
_ = J.SetK(J.Get(self, N.said, ref S[654]), key_206, 1d);
_ = J.M(self, N.call, ref S[655], id_205, text_207);
return (Val)(true);
}
public static Val Kin_21_spot(Val self, Val lv_208) { Val h_209 = J.GetK(J.O(L0, "heart", "heart2", "heart4", "heart5"), lv_208);
Val o_210 = J.Get(J.GetK(J.Get(self, N.G, ref S[656]), h_209), N.pos, ref S[657]);
Val x_211 = J.Add(J.X(o_210, ref S[658]), J.At(J.GetK(SPOT_17, lv_208), 0d));
Val z_212 = J.Add(J.Z(o_210, ref S[659]), J.At(J.GetK(SPOT_17, lv_208), 1d));
return (Val)new Three.Vector3(x_211, M_world.groundAt_144(J.N(x_211), J.N(z_212), (J.Yn(o_210, ref S[660]) + 6d)), z_212);
}
public static Val Kin_21_settle(Val self, Val a_213) { _ = J.Set(a_213, N.free, ref S[661], true);
_ = J.Set(a_213, N.rest, ref S[662], Val.Null);
_ = J.M(a_213, N.stand, ref S[663], J.M(self, N.spot, ref S[664], J.Get(a_213, N.lv, ref S[665])));
if (J.T(J.Get(a_213, N.tray, ref S[666]))) { _ = J.Set(J.Get(a_213, N.tray, ref S[668]), N.visible, ref S[669], false);
}
if (J.T(J.Get(a_213, N.kite, ref S[670]))) { _ = J.Set(J.Get(a_213, N.kite, ref S[672]), N.visible, ref S[673], false);
}
if (J.T(J.Get(a_213, N.jar, ref S[674]))) { _ = J.Set(J.Get(J.Get(a_213, N.jar, ref S[677]), N.glow, ref S[678]), N.visible, ref S[679], false);
_ = J.M(J.Get(J.Get(J.Get(J.Get(a_213, N.jar, ref S[680]), N.glass, ref S[681]), N.material, ref S[682]), N.color, ref S[683]), N.set, ref S[684], 4868698d);
}
return default(Val);
}
public static Val Kin_21_land(Val self, Val a_214) { _ = J.M(self, N.settle, ref S[685], a_214);
_ = J.M(a_214, N.play, ref S[686], "Cheer", true);
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[687], J.Get(a_214, N.pos, ref S[688])), N.setY, ref S[689], (J.Yn(J.Get(a_214, N.pos, ref S[690]), ref S[691]) + 0.3d)), J.O(L16, 16d, 15260864d, 4d, 0.5d, 0.4d, true));
return default(Val);
}
public static Val Kin_21_leave(Val self, Val a_215) { _ = J.Set(J.Get(a_215, N.model, ref S[693]), N.visible, ref S[694], false);
double i_216 = J.N(J.M(M_world.colliders_154, N.indexOf, ref S[695], J.Get(a_215, N.col, ref S[696])));
if ((i_216 >= 0d)) { _ = J.M(M_world.colliders_154, N.splice, ref S[697], i_216, 1d);
}
_ = J.Delete(J.Get(self, N.a, ref S[698]), J.Get(a_215, N.lv, ref S[699]));
return default(Val);
}
public static Val Kin_21_fireAt(Val self) { return (Val)(false);
}
public static Val Kin_21_waterAt(Val self) { return (Val)(false);
}
public static Val Kin_21_gust(Val self) { return default(Val);
}
public static Val Kin_21_targets(Val self) { return default(Val);
}
public static Val Kin_21_solidHit(Val self) { return (Val)(false);
}
public static Val Kin_21_interact(Val self, Val pl_217) { Val G_218 = default(Val);
Val a_219 = default(Val);
Val d_221 = default(Val);
G_218 = J.Get(self, N.G, ref S[700]);
a_219 = J.GetK(J.Get(self, N.a, ref S[701]), J.Get(G_218, N.level, ref S[702]));
Val f_220 = J.Get(self, N.fer, ref S[703]);
if ((J.Eq(J.Get(G_218, N.level, ref S[704]), (Val)("mist")) && (J.N(J.M(pl_217, N.distanceTo, ref S[707], J.Get(f_220, N.sp, ref S[708]))) < 2.8d))) { return (J.T(J.Get(J.Get(G_218, N.state, ref S[709]), N.ticket, ref S[710])) ? J.O(L17, "<span class=\"btn x\">X</span> Read the sign", J.F0((_39) => J.M(J.Get(G_218, N.ui, ref S[711]), N.say, ref S[712], "The back of the sign", J.A("No refunds.")))) : J.O(L17, "<span class=\"btn x\">X</span> Buy a ferry ticket &nbsp; 5 motes", J.F0((_40) => J.M(J.Get(G_218, N.ui, ref S[713]), N.say, ref S[714], "A sign", J.A("Ferry. Every ten minutes, water permitting.", "Please put your 5 motes in the tin and hold on tight."), J.F0((_41) => J.M(self, N.ticket, ref S[715]))))));
}
if (((!J.T((J.NN(out Val t67, a_219) ? J.Get(t67, N.free, ref S[716]) : default(Val))) || J.T(J.Get(a_219, N.move, ref S[717]))) || (J.N(J.M(J.Get(a_219, N.pos, ref S[720]), N.distanceTo, ref S[721], pl_217)) > 3.6d))) { return Val.Null;
}
d_221 = J.Get(J.GetK(J.Get(J.Get(G_218, N.home, ref S[722]), N.v, ref S[723]), J.Get(a_219, N.id, ref S[724])), N.d, ref S[725]);
return J.O(L17, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.Get(d_221, N.name, ref S[726]), N.split, ref S[727], ","), 0d))), J.F0((_42) => J.M(J.Get(G_218, N.ui, ref S[728]), N.say, ref S[729], J.Get(d_221, N.name, ref S[730]), J.Get(d_221, N.found, ref S[731]), J.F0((_43) => { if (!J.Eq(J.GetK(J.Get(self, N.a, ref S[732]), J.Get(a_219, N.lv, ref S[733])), a_219)) { return default(Val);
}
_ = J.M(self, N.leave, ref S[734], a_219);
_ = J.M(J.Get(G_218, N.home, ref S[735]), N.moveHome, ref S[736], J.Get(a_219, N.id, ref S[737]), false, J.Get(a_219, N.pos, ref S[738]));
return default(Val);
}))));
}
public static Val Kin_21_update(Val self, Val dt_222) { Val G_223 = J.Get(self, N.G, ref S[739]);
Val lv_224 = J.Get(G_223, N.level, ref S[740]);
_ = J.Set(self, N.t, ref S[742], J.Add(J.Get(self, N.t, ref S[741]), dt_222));
_ = J.Set(self, N.quietT, ref S[744], J.Add((J.T(out Val t68, J.Get(self, N.quietT, ref S[743])) ? t68 : (Val)(0d)), dt_222));
if (J.Eq(lv_224, (Val)("hush"))) { _ = J.M(self, N.night, ref S[745]);
return default(Val);
}
if (!J.T(J.GetK(AFTER_15, lv_224))) { return default(Val);
}
Val a_225 = J.GetK(J.Get(self, N.a, ref S[746]), lv_224);
_ = J.CS(J.GetK(J.Tmp(out Val t69, self), lv_224), t69, dt_222, a_225, J.Get(J.Get(G_223, N.player, ref S[747]), N.pos, ref S[748]));
if ((!J.T(a_225) || !J.Eq(J.GetK(J.Get(self, N.a, ref S[749]), lv_224), a_225))) { return default(Val);
}
if (((((!J.T(J.Get(a_225, N.free, ref S[750])) && !J.T(J.Get(a_225, N.move, ref S[751]))) && !J.T(J.Get(a_225, N.ride, ref S[752]))) && J.T(J.GetK(J.Get(G_223, N.state, ref S[753]), J.GetK(AFTER_15, lv_224)))) && J.Eq(J.Get(J.GetK(J.Get(G_223, N.showpiece, ref S[754]), lv_224), N.stage, ref S[755]), (Val)(3d)))) { _ = J.M(self, N.settle, ref S[756], a_225);
}
_ = J.M(a_225, N.update, ref S[757], dt_222, G_223);
return default(Val);
}
public static Val Kin_21_main(Val self, Val dt_226, Val a_227, Val p_228) { Val H_229 = J.Get(J.Get(self, N.G, ref S[758]), N.hot, ref S[759]);
if ((!J.T(a_227) || J.T(J.Get(a_227, N.free, ref S[760])))) { return default(Val);
}
if (J.Eq(J.Get(H_229, N.stage, ref S[761]), (Val)(0d))) { if ((((J.Yn(p_228, ref S[764]) > (J.N(J.Get(H_229, N.top, ref S[765])) - 13d)) && (J.Yn(p_228, ref S[768]) < (J.N(J.Get(H_229, N.top, ref S[769])) - 4d))) && (Lib.Hypot((J.Xn(p_228, ref S[776]) - J.Xn(J.Get(H_229, N.T, ref S[777]), ref S[778])), (J.Zn(p_228, ref S[779]) - J.Zn(J.Get(H_229, N.T, ref S[780]), ref S[781]))) < 14d))) { _ = J.M(self, N.once, ref S[782], "bram", "b0", "Hello? Is somebody down there? Please don't make a breeze!");
}
return default(Val);
}
if (!J.T(J.Get(a_227, N.up, ref S[783]))) { _ = J.Set(a_227, N.up, ref S[784], 1d);
_ = J.Set(a_227, N.rest, ref S[785], Val.Null);
_ = J.Set(a_227, N.watch, ref S[786], true);
_ = J.M(a_227, N.play, ref S[787], "Use_Item", true, 1.3d);
}
if ((J.Eq(J.Get(H_229, N.stage, ref S[788]), (Val)(2d)) && J.Eq(J.Get(a_227, N.up, ref S[789]), (Val)(1d)))) { _ = J.Set(a_227, N.up, ref S[790], 2d);
_ = J.Set(a_227, N.wait, ref S[791], 1.1d);
}
if ((J.Eq(J.Get(a_227, N.up, ref S[792]), (Val)(2d)) && (J.Set(a_227, N.wait, ref S[796], (J.N(J.Get(a_227, N.wait, ref S[795])) - J.N(dt_226))) <= 0d))) { _ = J.Set(a_227, N.up, ref S[797], 3d);
_ = J.M(self, N.once, ref S[798], "bram", "b2", "Wait a minute! How am I supposed to get down?");
_ = J.M(a_227, N.fly, ref S[799], J.M(self, N.spot, ref S[800], "main"), 9.5d, 3d, J.F0((_46) => J.M(self, N.land, ref S[801], a_227)));
}
return default(Val);
}
public static Val Kin_21_mist(Val self, Val dt_230, Val a_231, Val p_232) { Val W_233 = J.Get(J.Get(self, N.G, ref S[802]), N.surf, ref S[803]);
Val w_234 = J.Get(J.Get(self, N.props, ref S[804]), N.mist, ref S[805]);
_ = J.M(self, N.ride, ref S[806], dt_230);
if (((J.N(J.Get(W_233, N.stage, ref S[808])) > 0d) && (J.N(J.Get(w_234, N.k, ref S[810])) < 1d))) { _ = J.Set(w_234, N.k, ref S[812], Lib.Min(1d, J.N(J.Add(J.Get(w_234, N.k, ref S[811]), (Val)((J.N(dt_230) * 0.8d))))));
Val k_240 = J.Get(w_234, N.k, ref S[813]);
_ = J.M(J.Get(J.Get(w_234, N.gate, ref S[814]), N.position, ref S[815]), N.set, ref S[816], (J.N(k_240) * 14d), (Lib.Sin((J.N(k_240) * 2.4d)) * 15d), ((-J.N(k_240)) * 10d));
_ = J.M(J.Get(J.Get(w_234, N.gate, ref S[817]), N.rotation, ref S[818]), N.set, ref S[819], (J.N(k_240) * 5d), 0d, ((-J.N(k_240)) * 3d));
if (J.Eq(k_240, (Val)(1d))) { _ = J.Set(J.Get(w_234, N.gate, ref S[821]), N.visible, ref S[822], false);
}
}
if (((J.Eq(J.Get(W_233, N.stage, ref S[823]), (Val)(0d)) && J.T(a_231)) && !J.T(J.Get(a_231, N.free, ref S[824])))) { _ = J.Set(J.Get(J.Get(w_234, N.w, ref S[828]), N.rotation, ref S[829]), N.z, ref S[830], (Lib.Sin((J.N(J.Get(self, N.t, ref S[827])) * 0.9d)) * 0.5d));
}
if (J.T(J.Get(self, N.print, ref S[831]))) { _ = J.Set(J.Get(self, N.print, ref S[835]), N.visible, ref S[836], (J.N(J.Get(M_world.LAKE_86, N.level, ref S[834])) < (-3d)));
}
if ((!J.T(a_231) || J.T(J.Get(a_231, N.free, ref S[837])))) { return default(Val);
}
Val c_235 = J.Get(W_233, N.cis, ref S[838]);
if (J.Eq(J.Get(W_233, N.stage, ref S[839]), (Val)(0d))) { double d_241 = J.N(J.M(p_232, N.distanceTo, ref S[840], c_235));
Val ui_242 = J.Get(J.Get(self, N.G, ref S[841]), N.ui, ref S[842]);
if ((d_241 < 11d)) { _ = J.M(self, N.once, ref S[843], "wren", "w0", "Stand back! It's about to come loose. It's been about to come loose for three years.");
} else if (((d_241 > 16d) || J.T(J.M(ui_242, N.calling, ref S[844])))) { return default(Val);
}

if ((J.N(J.Get(self, N.quietT, ref S[846])) > 6.5d)) { if (!J.T(J.M(self, N.once, ref S[847], "wren", "wa", "I've tried ropes. I've tried a winch. I've tried a very large spoon."))) { if ((J.N(J.Get(self, N.quietT, ref S[849])) > 9d)) { _ = J.M(self, N.once, ref S[850], "wren", "wb", "What it needs is a good push from behind. But the only thing behind it is water!");
}
}
}
return default(Val);
}
if (!J.T(J.Get(a_231, N.up, ref S[851]))) { _ = J.Set(a_231, N.up, ref S[852], 1d);
_ = J.Set(a_231, N.wait, ref S[853], 0.55d);
_ = J.Set(a_231, N.watch, ref S[854], false);
_ = J.M(a_231, N.play, ref S[855], "Interact", true, 1.6d);
_ = J.M(self, N.call, ref S[856], "wren", "I loosened it!", 2.6d);
}
if ((J.Eq(J.Get(a_231, N.up, ref S[857]), (Val)(1d)) && (J.Set(a_231, N.wait, ref S[861], (J.N(J.Get(a_231, N.wait, ref S[860])) - J.N(dt_230))) <= 0d))) { _ = J.Set(a_231, N.up, ref S[862], 2d);
_ = J.Set(a_231, N.ride, ref S[863], 6d);
_ = J.Set(a_231, N.v, ref S[864], 16d);
_ = J.Set(J.Get(a_231, N.tray, ref S[866]), N.visible, ref S[867], true);
_ = J.M(a_231, N.play, ref S[868], "Sit_Floor_Idle");
_ = J.Set(a_231, N.rest, ref S[869], "Sit_Floor_Idle");
}
if (!J.T(J.Get(a_231, N.ride, ref S[870]))) { if (J.T(J.Get(a_231, N.move, ref S[871]))) { _ = J.M(J.Get(J.Get(a_231, N.tray, ref S[872]), N.position, ref S[873]), N.copy, ref S[874], J.Get(a_231, N.pos, ref S[875]));
}
return default(Val);
}
Val me_236 = (J.Eq((J.NN(out Val t74, J.Get(W_233, N.cur, ref S[876])) ? J.Get(t74, N.ch, ref S[877]) : default(Val)), J.Get(W_233, N.down, ref S[878])) ? J.Get(W_233, N.cur, ref S[879]) : Val.Null);
if ((!J.T(me_236) && !J.Eq(J.Get(a_231, N.up, ref S[880]), (Val)(2d)))) { return default(Val);
}
double want_237 = (J.T(me_236) ? (Lib.Max(J.N(J.Get(me_236, N.v, ref S[881])), 14d) + ((J.N(J.Add(J.Get(me_236, N.s, ref S[882]), (Val)(15d))) - J.N(J.Get(a_231, N.ride, ref S[883]))) * 1.5d)) : 26d);
_ = J.Set(a_231, N.v, ref S[886], J.Add(J.Get(a_231, N.v, ref S[884]), (Val)(((Lib.Max(12d, Lib.Min(52d, want_237)) - J.N(J.Get(a_231, N.v, ref S[885]))) * Lib.Min(1d, (J.N(dt_230) * 4d))))));
_ = J.Set(a_231, N.ride, ref S[889], J.Add(J.Get(a_231, N.ride, ref S[887]), (Val)((J.N(J.Get(a_231, N.v, ref S[888])) * J.N(dt_230)))));
if ((J.N(J.Get(a_231, N.ride, ref S[893])) > (J.Gn(J.Get(W_233, N.down, ref S[894]), N.len, ref S[895]) * 0.3d))) { _ = J.M(self, N.once, ref S[896], "wren", "w1", "This is my good tray! Best day of my life!");
}
if ((J.N(J.Get(a_231, N.ride, ref S[900])) >= (J.Gn(J.Get(W_233, N.down, ref S[901]), N.len, ref S[902]) - 1d))) { Val q_243 = J.M(W_233, N.pt, ref S[903], J.Get(W_233, N.down, ref S[904]), (J.Gn(J.Get(W_233, N.down, ref S[905]), N.len, ref S[906]) - 1d));
_ = J.Set(a_231, N.ride, ref S[907], 0d);
_ = J.M(J.Get(a_231, N.pos, ref S[908]), N.copy, ref S[909], q_243);
_ = J.M(a_231, N.play, ref S[910], "Jump_Idle");
_ = J.M(a_231, N.fly, ref S[911], J.M(self, N.spot, ref S[912], "mist"), 2.6d, 11d, J.F0((_48) => J.M(self, N.land, ref S[913], a_231)));
_ = J.M(J.Get(J.Get(a_231, N.tray, ref S[914]), N.position, ref S[915]), N.copy, ref S[916], J.Get(a_231, N.pos, ref S[917]));
return default(Val);
}
Val q_238 = J.M(W_233, N.pt, ref S[918], J.Get(W_233, N.down, ref S[919]), J.Get(a_231, N.ride, ref S[920]));
Val d_239 = J.M(W_233, N.dir, ref S[921], J.Get(W_233, N.down, ref S[922]), J.Get(a_231, N.ride, ref S[923]));
_ = J.Set(J.Tmp(out Val t75, J.M(J.Get(a_231, N.pos, ref S[924]), N.copy, ref S[925], q_238)), N.y, ref S[927], (J.Yn(t75, ref S[926]) + 0.42d));
_ = J.Set(a_231, N.yaw, ref S[931], (Lib.Atan2(J.Xn(d_239, ref S[928]), J.Zn(d_239, ref S[929])) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[930])) * 2.2d)) * 0.5d)));
_ = J.Set(J.Tmp(out Val t76, J.M(J.Get(J.Get(a_231, N.tray, ref S[932]), N.position, ref S[933]), N.copy, ref S[934], J.Get(a_231, N.pos, ref S[935]))), N.y, ref S[937], (J.Yn(t76, ref S[936]) - 0.04d));
_ = J.Set(J.Get(J.Get(a_231, N.tray, ref S[941]), N.rotation, ref S[942]), N.x, ref S[943], ((-J.Yn(d_239, ref S[940])) * 0.6d));
{ double i_244 = 0d;
for (; (i_244 < 2d); i_244++) { { if ((Lib.Random() < (J.N(dt_230) * 40d))) { _ = M_fx.spawn_19(J.M(v_13, N.copy, ref S[944], J.Get(a_231, N.pos, ref S[945])), J.O(L9, (((-J.Xn(d_239, ref S[946])) * 6d) + ((Lib.Random() - 0.5d) * 4d)), (3d + (Lib.Random() * 3d)), (((-J.Zn(d_239, ref S[947])) * 6d) + ((Lib.Random() - 0.5d) * 4d))), J.O(L18, 15268095d, 0.5d, 0.45d, 12d));
}
} } }
return default(Val);
}
public static Val Kin_21_gale(Val self, Val dt_245, Val a_246, Val p_247) { Val B_248 = J.Get(J.Get(self, N.G, ref S[948]), N.peal, ref S[949]);
Val r_249 = J.Get(J.Get(self, N.props, ref S[950]), N.gale, ref S[951]);
double n_250 = J.Len(J.Get(B_248, N.chain, ref S[952]));
if ((!J.T(J.Get(r_249, N.cut, ref S[953])) && ((n_250 >= 8d) || (J.N(J.Get(B_248, N.stage, ref S[955])) > 0d)))) { _ = J.Set(r_249, N.cut, ref S[956], true);
if ((J.T(a_246) && !J.T(J.Get(a_246, N.free, ref S[957])))) { _ = J.M(a_246, N.play, ref S[958], "Cheer", true);
_ = J.M(self, N.call, ref S[959], "nell", "Now the big one! Hit it as hard as you can!", 3.5d);
}
}
if ((!J.T(a_246) || J.T(J.Get(a_246, N.free, ref S[960])))) { return default(Val);
}
if (J.T(J.Get(J.Get(a_246, N.kite, ref S[961]), N.visible, ref S[962]))) { _ = J.M(J.Get(J.Get(a_246, N.kite, ref S[963]), N.position, ref S[964]), N.copy, ref S[965], J.Get(a_246, N.pos, ref S[966]));
_ = J.Set(J.Get(J.Get(a_246, N.kite, ref S[970]), N.rotation, ref S[971]), N.y, ref S[972], J.Get(a_246, N.yaw, ref S[969]));
}
if (J.Eq(J.Get(B_248, N.stage, ref S[973]), (Val)(0d))) { if ((J.N(J.M(p_247, N.distanceTo, ref S[976], J.Get(a_246, N.pos, ref S[977]))) < 8d)) { _ = J.M(self, N.once, ref S[978], "nell", "n0", "See the big one? I rang it once, after that thing fell in. It took the roof off the chapel!");
if ((J.N(J.Get(self, N.quietT, ref S[980])) > 6.5d)) { _ = J.M(self, N.once, ref S[981], "nell", "na", "I've been dying to do it again. I just can't get up there! You could.");
}
}
if ((n_250 == 4d)) { _ = J.M(self, N.once, ref S[982], "nell", "n1", "That's it! Louder!");
}
if ((n_250 == 6d)) { _ = J.M(self, N.once, ref S[983], "nell", "n2", "I can feel it in my teeth!");
}
if (((J.Gn(self, N.lastN, ref S[985]) >= 5d) && (n_250 == 0d))) { _ = J.M(self, N.once, ref S[986], "nell", "n3", "Oh, you were so close! Go again!");
}
_ = J.Set(self, N.lastN, ref S[987], n_250);
return default(Val);
}
if (!J.T(J.Get(a_246, N.up, ref S[988]))) { _ = J.Set(a_246, N.up, ref S[989], 1d);
_ = J.Set(a_246, N.wait, ref S[990], 2d);
}
if ((J.Eq(J.Get(a_246, N.up, ref S[991]), (Val)(1d)) && (J.Set(a_246, N.wait, ref S[995], (J.N(J.Get(a_246, N.wait, ref S[994])) - J.N(dt_245))) <= 0d))) { _ = J.Set(a_246, N.up, ref S[996], 2d);
_ = J.Set(J.Get(a_246, N.kite, ref S[998]), N.visible, ref S[999], true);
_ = J.M(a_246, N.fly, ref S[1000], J.M(self, N.spot, ref S[1001], "gale"), 8d, 4d, J.F0((_50) => J.M(self, N.land, ref S[1002], a_246)));
_ = J.M(self, N.once, ref S[1003], "nell", "n4", "NOW that was a noise! I can't hear a thing!");
}
return default(Val);
}
public static Val Kin_21_dusk(Val self, Val dt_251, Val a_252, Val p_253) { Val G_254 = J.Get(self, N.G, ref S[1004]);
Val L_255 = J.Get(G_254, N.glim, ref S[1005]);
Val j_256 = J.Get(J.Get(self, N.props, ref S[1006]), N.dusk, ref S[1007]);
if ((!J.T(a_252) || J.T(J.Get(a_252, N.free, ref S[1008])))) { return default(Val);
}
Val pl_257 = J.Get(G_254, N.player, ref S[1009]);
double d_258 = J.N(J.M(p_253, N.distanceTo, ref S[1010], J.Get(a_252, N.pos, ref S[1011])));
if (!J.T(J.Get(a_252, N.with, ref S[1012]))) { if (!J.Eq(J.Get(L_255, N.stage, ref S[1013]), (Val)(0d))) { return default(Val);
}
if ((d_258 < 11d)) { _ = J.Set(a_252, N.yaw, ref S[1021], turn_14(J.Gn(a_252, N.yaw, ref S[1014]), Lib.Atan2((J.Xn(p_253, ref S[1015]) - J.Xn(J.Get(a_252, N.pos, ref S[1016]), ref S[1017])), (J.Zn(p_253, ref S[1018]) - J.Zn(J.Get(a_252, N.pos, ref S[1019]), ref S[1020]))), Lib.Min(1d, (J.N(dt_251) * 3d))));
if ((J.N(J.Get(L_255, N.n, ref S[1023])) < JAR_18)) { _ = J.M(self, N.once, ref S[1024], "moss", "m0", "That's close enough! I've got eleven lights in this jar, and I'm not sharing.");
}
}
if (((d_258 < 6d) && (J.N(J.Get(L_255, N.n, ref S[1026])) >= JAR_18))) { _ = J.Set(a_252, N.with, ref S[1027], true);
_ = J.Set(a_252, N.wait, ref S[1028], 1.5d);
_ = J.Set(j_256, N.dead, ref S[1029], true);
_ = J.Set(a_252, N.rest, ref S[1030], Val.Null);
_ = J.M(a_252, N.play, ref S[1031], "Sit_Floor_StandUp", true, 1.4d);
_ = J.Set(J.Get(J.Get(a_252, N.jar, ref S[1034]), N.glow, ref S[1035]), N.visible, ref S[1036], false);
_ = J.M(J.Get(J.Get(J.Get(J.Get(a_252, N.jar, ref S[1037]), N.glass, ref S[1038]), N.material, ref S[1039]), N.color, ref S[1040]), N.set, ref S[1041], 4868698d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(J.M(J.M(v_13, N.copy, ref S[1042], J.Get(a_252, N.pos, ref S[1043])), N.setY, ref S[1044], (J.Yn(J.Get(a_252, N.pos, ref S[1045]), ref S[1046]) + 1d)), J.O(L19, 40d, 16767120d, 5d, 0.9d, 0.45d, 3d));
_ = J.M(self, N.call, ref S[1047], "moss", "Wait, come back! Where are you all going?", 3d);
_ = J.Set(self, N.crumbs, ref S[1048], J.A());
}
return default(Val);
}
if ((J.N(J.Get(a_252, N.wait, ref S[1050])) > 0d)) { _ = J.Set(a_252, N.wait, ref S[1052], (J.N(J.Get(a_252, N.wait, ref S[1051])) - J.N(dt_251)));
if ((J.N(J.Get(a_252, N.wait, ref S[1054])) <= 0d)) { _ = J.M(self, N.call, ref S[1055], "moss", "They like you better than my jar. Fine, I'm coming with you.", 3.5d);
}
return default(Val);
}
if (J.T(J.Get(L_255, N.comet, ref S[1056]))) { _ = J.M(self, N.once, ref S[1057], "moss", "m1", "You've got a hundred lights! I'm going to need more paper!");
}
if ((J.Eq(J.Get(L_255, N.stage, ref S[1058]), (Val)(2d)) && J.T(J.M(self, N.once, ref S[1059], "moss", "m2", "I'm writing this down! How do you spell \"whoosh\"?")))) { _ = J.Set(a_252, N.watch, ref S[1060], true);
}
if ((J.N(J.Get(L_255, N.stage, ref S[1062])) >= 2d)) { _ = J.Set(a_252, N.ran, ref S[1063], false);
_ = J.M(a_252, N.play, ref S[1064], "Idle");
if (J.Eq(J.Get(L_255, N.stage, ref S[1065]), (Val)(3d))) { _ = J.M(self, N.land, ref S[1066], a_252);
}
return default(Val);
}
Val C_259 = J.Get(self, N.crumbs, ref S[1067]);
Val last_260 = J.At(C_259, (J.Len(C_259) - 1d));
if (((J.T(J.Get(pl_257, N.grounded, ref S[1068])) && (M_world.groundAt_144(J.Xn(p_253, ref S[1073]), J.Zn(p_253, ref S[1074]), (J.Yn(p_253, ref S[1075]) + 1d)) > (J.Yn(p_253, ref S[1076]) - 0.6d))) && (!J.T(last_260) || (J.N(J.M(last_260, N.distanceTo, ref S[1078], p_253)) > 1d)))) { _ = J.M(C_259, N.push, ref S[1079], J.M(p_253, N.clone, ref S[1080]));
}
if (((d_258 > 32d) && (J.Len(C_259) > 3d))) { _ = J.M(C_259, N.splice, ref S[1081], 0d, (J.Len(C_259) - 3d));
_ = J.M(J.Get(a_252, N.pos, ref S[1082]), N.copy, ref S[1083], J.At(C_259, 0d));
}
double go_261 = (((d_258 > 3.2d) && (J.Len(C_259) > 2d)) ? Lib.Min(20d, (3d + (d_258 * 1.1d))) : 0d);
_ = J.Set(a_252, N.ran, ref S[1084], (go_261 > 5d));
_ = J.Set(a_252, N.watch, ref S[1085], !J.T(go_261));
_ = J.M(a_252, N.play, ref S[1086], ((go_261 > 5d) ? "Running_A" : (J.T(go_261) ? "Walking_A" : "Idle")), false, ((go_261 > 5d) ? Lib.Min(1.7d, (go_261 / 8d)) : 1d));
double left_262 = (go_261 * J.N(dt_251));
while (((left_262 > 0d) && (J.Len(C_259) > 2d))) { _ = J.M(J.M(v_13, N.copy, ref S[1087], J.At(C_259, 0d)), N.sub, ref S[1088], J.Get(a_252, N.pos, ref S[1089]));
double h_264 = J.N(J.M(v_13, N.length, ref S[1090]));
if ((h_264 > 0.05d)) { _ = J.Set(a_252, N.yaw, ref S[1094], turn_14(J.Gn(a_252, N.yaw, ref S[1091]), Lib.Atan2(J.Xn(v_13, ref S[1092]), J.Zn(v_13, ref S[1093])), Lib.Min(1d, (J.N(dt_251) * 12d))));
}
if ((h_264 <= left_262)) { _ = J.M(J.Get(a_252, N.pos, ref S[1095]), N.copy, ref S[1096], J.M(C_259, N.shift, ref S[1097]));
_ = (left_262 = (left_262 - h_264));
} else { _ = J.M(J.Get(a_252, N.pos, ref S[1098]), N.addScaledVector, ref S[1099], v_13, (left_262 / h_264));
_ = (left_262 = 0d);
}
}
double gy_263 = M_world.groundAt_144(J.Xn(J.Get(a_252, N.pos, ref S[1100]), ref S[1101]), J.Zn(J.Get(a_252, N.pos, ref S[1102]), ref S[1103]), (J.Yn(J.Get(a_252, N.pos, ref S[1104]), ref S[1105]) + 1.5d));
if ((gy_263 > (J.Yn(J.Get(a_252, N.pos, ref S[1108]), ref S[1109]) - 1.5d))) { _ = J.Set(J.Get(a_252, N.pos, ref S[1111]), N.y, ref S[1112], gy_263);
}
return default(Val);
}
public static Val Kin_21_night(Val self) { Val G_265 = J.Get(self, N.G, ref S[1113]);
Val H_266 = J.Get(G_265, N.hush, ref S[1114]);
if (!J.T((J.NN(out Val t82, H_266) ? J.Get(t82, N.night, ref S[1115]) : default(Val)))) { _ = J.Set(self, N.nt, ref S[1116], 0d);
return default(Val);
}
double i_267 = (J.T(out double t83, J.Gn(self, N.nt, ref S[1117])) ? t83 : 0d);
Val s_268 = J.At(SENT_19, i_267);
if ((!J.T(s_268) || J.Lt(J.Get(H_266, N.nightT, ref S[1119]), J.At(s_268, 0d)))) { return default(Val);
}
_ = J.Set(self, N.nt, ref S[1120], (i_267 + 1d));
if ((J.Eq(J.At(s_268, 1d), (Val)("sable")) || J.T((J.NN(out Val t84, J.Get(J.Get(G_265, N.state, ref S[1121]), N.villagers, ref S[1122])) ? J.GetK(t84, J.At(s_268, 1d)) : default(Val))))) { _ = J.M(self, N.call, ref S[1123], J.At(s_268, 1d), J.At(s_268, 2d), 3.2d);
}
return default(Val);
}
public static double turn_14(double a_22, double b_23, double k_24) => (a_22 + (Lib.Atan2(Lib.Sin((b_23 - a_22)), Lib.Cos((b_23 - a_22))) * k_24));
}
}
