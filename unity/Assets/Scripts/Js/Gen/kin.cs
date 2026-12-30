// Written by unity/tools/translate from src/kin.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_kin {
static readonly Site[] S = new Site[1435];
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
static readonly Lit L19 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L20 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
public static Val v_14;
public static Val AFTER_16;
public static Val WHO_17;
public static Val SPOT_18;
public static double OWN_19;
public static double BAG_20;
public static Val TAUNT_21;
public static Val DROP_22;
public static Val SENT_23;
public static readonly Cls Actor_24 = new Cls("Actor");
public static readonly Cls Kin_25 = new Cls("Kin");
static Arr kept162;
static Arr kept163;
static Arr kept164;
static Arr kept165;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_14 = default(Val); AFTER_16 = default(Val); WHO_17 = default(Val); SPOT_18 = default(Val); OWN_19 = default(double); BAG_20 = default(double); TAUNT_21 = default(Val); DROP_22 = default(Val); SENT_23 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_cast.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_14 = (Val)new Three.Vector3();
AFTER_16 = J.O(L0, "heart", "heart2", "heart4", "heart5");
WHO_17 = J.O(L0, "bram", "wren", "nell", "moss");
SPOT_18 = J.O(L0, J.A(5d, 6d), J.A((-30d), 18d), J.A(6d, 5d), J.A(5d, 6d));
OWN_19 = 89d;
BAG_20 = 7d;
TAUNT_21 = J.A("Mine!", "Too slow!", "I saw that one first!", "That's going in the notebook!", "Finders keepers!", "Ooh, that's a good one!");
DROP_22 = J.A("Hey! Those were alphabetical!", "Ow! I just sorted those!", "All right, all right! Take them!", "You bumped me on purpose!");
SENT_23 = J.A(J.A(3.4d, "bram", "I've sent you my best lamp! I'm not even looking at it!"), J.A(7d, "wren", "You can borrow mine! But I want it back!"), J.A(10.6d, "nell", "Louder!"), J.A(14.2d, "moss", "I sent seventy lights. I counted them, so I want all seventy back!"), J.A(17.8d, "sable", "You can do this! And there's soup when you get home!"));
Actor_24.Setup((Val)M_entities.Keeper_89);
Actor_24.ctor = (Fn)J.F4(Actor_24_ctor).o;
Actor_24.Method(N.play, J.F3(Actor_24_play));
Actor_24.Method(N.fly, J.F4(Actor_24_fly));
Actor_24.Method(N.stand, J.F1(Actor_24_stand));
Actor_24.Method(N.update, J.F2(Actor_24_update));
Kin_25.Setup(default(Val));
Kin_25.ctor = (Fn)J.F1(Kin_25_ctor).o;
Kin_25.Method(N.put, J.F2(Kin_25_put));
Kin_25.Method(N.seat, J.F0(Kin_25_seat));
Kin_25.Method(N.winch, J.F0(Kin_25_winch));
Kin_25.Method(N.boat, J.F0(Kin_25_boat));
Kin_25.Method(N.broke, J.F0(Kin_25_broke));
Kin_25.Method(N.ticket, J.F0(Kin_25_ticket));
Kin_25.Method(N.ride, J.F1(Kin_25_ride));
Kin_25.Method(N.tray, J.F0(Kin_25_tray));
Kin_25.Method(N.kite, J.F0(Kin_25_kite));
Kin_25.Method(N.lamp, J.F2(Kin_25_lamp));
Kin_25.Method(N.hand, J.F0(Kin_25_hand));
Kin_25.Method(N.call, J.F3(Kin_25_call));
Kin_25.Method(N.once, J.F3(Kin_25_once));
Kin_25.Method(N.spot, J.F1(Kin_25_spot));
Kin_25.Method(N.settle, J.F1(Kin_25_settle));
Kin_25.Method(N.land, J.F1(Kin_25_land));
Kin_25.Method(N.leave, J.F1(Kin_25_leave));
Kin_25.Method(N.fireAt, J.F0(Kin_25_fireAt));
Kin_25.Method(N.waterAt, J.F0(Kin_25_waterAt));
Kin_25.Method(N.gust, J.F1(Kin_25_gust));
Kin_25.Method(N.targets, J.F0(Kin_25_targets));
Kin_25.Method(N.solidHit, J.F0(Kin_25_solidHit));
Kin_25.Method(N.interact, J.F1(Kin_25_interact));
Kin_25.Method(N.update, J.F1(Kin_25_update));
Kin_25.Method(N.main, J.F3(Kin_25_main));
Kin_25.Method(N.mist, J.F3(Kin_25_mist));
Kin_25.Method(N.gale, J.F3(Kin_25_gale));
Kin_25.Method(N.dusk, J.F3(Kin_25_dusk));
Kin_25.Method(N.race, J.F4(Kin_25_race));
Kin_25.Method(N.spill, J.F2(Kin_25_spill));
Kin_25.Method(N.pop, J.F2(Kin_25_pop));
Kin_25.Method(N.sums, J.F4(Kin_25_sums));
Kin_25.Method(N.night, J.F0(Kin_25_night));
return default(Val);
}
public static Val Actor_24_ctor(Val self, Val id_29, Val pos_30, Val scene_31, Val lv_32) { _ = M_entities.Keeper_89_ctor(self, ("v-" + J.S(id_29)), pos_30, scene_31);
_ = J.M(M_world.colliders_154, N.pop, ref S[0]);
_ = J.Set(self, N.id, ref S[1], id_29);
_ = J.Set(self, N.lv, ref S[2], lv_32);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[5]), N.userData, ref S[6]), N.level, ref S[7], lv_32);
_ = J.Set(self, N.acts, ref S[8], (Val)J.O0());
_ = J.Set(self, N.now, ref S[10], J.Get(self, N.idle, ref S[9]));
_ = J.Set(self, N.yaw, ref S[14], J.Y(J.Get(J.Get(self, N.model, ref S[11]), N.rotation, ref S[12]), ref S[13]));
_ = J.Set(self, N.watch, ref S[15], true);
_ = J.Set(self, N.move, ref S[16], Val.Null);
return default(Val);
}
public static Val Actor_24_play(Val self, Val name_33, Val once_34, Val p2_2) { Val speed_35 = J.Def(p2_2) ? p2_2 : (Val)(1d);
Val c_36 = J.M(M_cast.animations_24(), N.find, ref S[17], J.F1((_3, a_38) => (Val)(J.Eq(J.Get(a_38, N.name, ref S[18]), name_33))));
if (!J.T(c_36)) { return default(Val);
}
Val a_37 = (J.T(out Val t3, J.GetK(J.Tmp(out Val t2, J.Get(self, N.acts, ref S[19])), name_33)) ? t3 : (Val)J.SetK(t2, name_33, J.M(J.Get(self, N.mixer, ref S[20]), N.clipAction, ref S[21], c_36)));
if ((J.Eq(a_37, J.Get(self, N.now, ref S[22])) && !J.T(once_34))) { _ = J.Set(a_37, N.timeScale, ref S[23], speed_35);
return default(Val);
}
_ = J.M(J.M(a_37, N.reset, ref S[24]), N.setLoop, ref S[25], (J.T(once_34) ? Three.LoopOnce : Three.LoopRepeat), (J.T(once_34) ? 1d : double.PositiveInfinity));
_ = J.Set(a_37, N.clampWhenFinished, ref S[26], true);
_ = J.Set(a_37, N.timeScale, ref S[27], speed_35);
_ = J.M(a_37, N.play, ref S[28]);
if ((J.T(J.Get(self, N.now, ref S[29])) && !J.Eq(J.Get(self, N.now, ref S[30]), a_37))) { _ = J.M(a_37, N.crossFadeFrom, ref S[31], J.Get(self, N.now, ref S[32]), 0.18d, false);
}
_ = J.Set(self, N.now, ref S[33], a_37);
_ = J.Set(self, N.onceT, ref S[35], (J.T(once_34) ? (J.Gn(c_36, N.duration, ref S[34]) / J.N(speed_35)) : 0d));
return default(Val);
}
public static Val Actor_24_fly(Val self, Val to_39, Val T_40, Val hop_41, Val done_42) { _ = J.Set(self, N.move, ref S[39], J.O(L1, J.M(J.Get(self, N.pos, ref S[36]), N.clone, ref S[37]), J.M(to_39, N.clone, ref S[38]), T_40, hop_41, 0d, done_42));
_ = J.Set(self, N.watch, ref S[40], false);
_ = J.M(self, N.play, ref S[41], "Jump_Idle");
return default(Val);
}
public static Val Actor_24_stand(Val self, Val pos_43) { if (J.T(pos_43)) { _ = J.M(J.Get(self, N.pos, ref S[42]), N.copy, ref S[43], pos_43);
}
_ = J.Set(self, N.move, ref S[44], Val.Null);
_ = J.Set(self, N.watch, ref S[45], true);
_ = J.M(self, N.play, ref S[46], "Idle");
if (!J.T(J.Get(self, N.col, ref S[47]))) { _ = J.M(M_world.colliders_154, N.push, ref S[48], J.Set(self, N.col, ref S[57], J.O(L2, J.X(J.Get(self, N.pos, ref S[49]), ref S[50]), J.Z(J.Get(self, N.pos, ref S[51]), ref S[52]), 0.6d, (J.Yn(J.Get(self, N.pos, ref S[53]), ref S[54]) + 2d), (J.Yn(J.Get(self, N.pos, ref S[55]), ref S[56]) - 1d))));
}
return default(Val);
}
public static Val Actor_24_update(Val self, Val dt_44, Val G_45) { Val p_46 = J.Get(J.Get(G_45, N.player, ref S[58]), N.pos, ref S[59]);
Val m_47 = J.Get(self, N.move, ref S[60]);
if (J.T(m_47)) { _ = J.Set(m_47, N.t, ref S[63], Lib.Min(1d, J.N(J.Add(J.Get(m_47, N.t, ref S[61]), (Val)((J.N(dt_44) / J.N(J.Get(m_47, N.T, ref S[62]))))))));
Val k_48 = J.Get(m_47, N.t, ref S[64]);
double e_49 = ((J.N(k_48) * (2d - (J.N(k_48) * 0.6d))) / 1.4d);
_ = J.M(J.Get(self, N.pos, ref S[65]), N.lerpVectors, ref S[66], J.Get(m_47, N.a, ref S[67]), J.Get(m_47, N.to, ref S[68]), e_49);
_ = J.Set(J.Get(self, N.pos, ref S[77]), N.y, ref S[78], ((J.Yn(J.Get(m_47, N.a, ref S[70]), ref S[71]) + ((J.Yn(J.Get(m_47, N.to, ref S[72]), ref S[73]) - J.Yn(J.Get(m_47, N.a, ref S[74]), ref S[75])) * Math.Pow(J.N(k_48), 1.15d))) + (Lib.Sin((J.N(k_48) * Math.PI)) * J.N(J.Get(m_47, N.hop, ref S[76])))));
_ = J.Set(self, N.yaw, ref S[87], (Lib.Atan2((J.Xn(J.Get(m_47, N.to, ref S[79]), ref S[80]) - J.Xn(J.Get(m_47, N.a, ref S[81]), ref S[82])), (J.Zn(J.Get(m_47, N.to, ref S[83]), ref S[84]) - J.Zn(J.Get(m_47, N.a, ref S[85]), ref S[86]))) + (Lib.Sin((J.N(k_48) * 14d)) * 0.25d)));
if (J.Eq(k_48, (Val)(1d))) { _ = J.Set(self, N.move, ref S[88], Val.Null);
if (J.NN(out Val t5, J.Get(m_47, N.done, ref S[89]))) { _ = J.CS(t5, m_47); }
}
} else if ((J.T(J.Get(self, N.watch, ref S[90])) && (Lib.Hypot((J.Xn(p_46, ref S[97]) - J.Xn(J.Get(self, N.pos, ref S[98]), ref S[99])), (J.Zn(p_46, ref S[100]) - J.Zn(J.Get(self, N.pos, ref S[101]), ref S[102]))) < 14d))) { _ = J.Set(self, N.yaw, ref S[110], turn_15(J.Gn(self, N.yaw, ref S[103]), Lib.Atan2((J.Xn(p_46, ref S[104]) - J.Xn(J.Get(self, N.pos, ref S[105]), ref S[106])), (J.Zn(p_46, ref S[107]) - J.Zn(J.Get(self, N.pos, ref S[108]), ref S[109]))), Lib.Min(1d, (J.N(dt_44) * 4d))));
}

if (((J.Gn(self, N.onceT, ref S[112]) > 0d) && (J.Set(self, N.onceT, ref S[116], (J.Gn(self, N.onceT, ref S[115]) - J.N(dt_44))) <= 0d))) { _ = J.M(self, N.play, ref S[117], (J.T(out Val t6, J.Get(self, N.rest, ref S[118])) ? t6 : (Val)("Idle")));
}
_ = J.M(J.Get(J.Get(self, N.model, ref S[119]), N.position, ref S[120]), N.copy, ref S[121], J.Get(self, N.pos, ref S[122]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[123]), N.rotation, ref S[124]), N.set, ref S[125], 0d, J.Get(self, N.yaw, ref S[126]), (J.T(m_47) ? (Lib.Sin((J.N(J.Get(m_47, N.t, ref S[127])) * 14d)) * 0.12d) : 0d));
_ = J.M(J.Get(self, N.mixer, ref S[128]), N.update, ref S[129], dt_44);
_ = J.Set(J.Tmp(out Val t7, J.Get(self, N.person, ref S[130])), N.joy, ref S[134], (J.Gn(t7, N.joy, ref S[131]) + ((0.6d - J.Gn(J.Get(self, N.person, ref S[132]), N.joy, ref S[133])) * Lib.Min(1d, (J.N(dt_44) * 2d)))));
_ = J.M(J.Get(self, N.person, ref S[135]), N.update, ref S[136], dt_44, ((J.T(m_47) || J.T(J.Get(self, N.ran, ref S[137]))) ? 7d : 0d), (J.T(m_47) ? (-3d) : 0d));
return default(Val);
}
public static Val Kin_25_ctor(Val self, Val G_50) { Val S_51 = default(Val);
_ = J.Set(self, N.G, ref S[138], G_50);
_ = J.Set(self, N.t, ref S[139], 0d);
_ = J.Set(self, N.said, ref S[140], (Val)J.O0());
_ = J.Set(self, N.a, ref S[141], (Val)J.O0());
_ = J.Set(self, N.crumbs, ref S[142], J.A());
S_51 = J.Get(G_50, N.state, ref S[143]);
_ = J.Set(self, N.wood, ref S[144], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 8017462d))));
_ = J.Set(self, N.rope, ref S[145], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 13150312d))));
_ = J.Set(self, N.brass, ref S[146], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 13145660d))));
Val make_52(string lv_53, Val pos_54) { Val id_55 = J.GetK(WHO_17, lv_53);
if (J.T((J.NN(out Val t8, J.Get(S_51, N.villagers, ref S[147])) ? J.GetK(t8, id_55) : default(Val)))) { return Val.Null;
}
Val a_56 = J.SetK(J.Get(self, N.a, ref S[150]), lv_53, J.New((Val)Actor_24, id_55, pos_54, J.Get(G_50, N.scene, ref S[149]), lv_53));
if (J.T(J.GetK(S_51, J.GetK(AFTER_16, lv_53)))) { _ = J.M(self, N.settle, ref S[151], a_56);
}
return a_56;
}
_ = J.Set(self, N.props, ref S[157], J.O(L0, J.M(self, N.seat, ref S[152]), J.M(self, N.winch, ref S[153]), J.O(L4, M_world.P_147((Val)("gc3"), (-3.4d), (-3.2d), 0d), !!J.T(J.Get(S_51, N.heart4, ref S[154]))), J.Get(J.Get(G_50, N.home, ref S[155]), N.jar, ref S[156])));
{ Val T_57 = J.Get(J.Get(G_50, N.hot, ref S[158]), N.T, ref S[159]);
Val a_58 = make_52("main", (Val)new Three.Vector3((J.Xn(T_57, ref S[160]) + 2.5d), J.Get(J.Get(G_50, N.hot, ref S[161]), N.top, ref S[162]), (J.Zn(T_57, ref S[163]) + 0.5d)));
if ((J.T(a_58) && !J.T(J.Get(a_58, N.free, ref S[164])))) { _ = J.Set(a_58, N.rest, ref S[165], "Sit_Floor_Idle");
_ = J.M(a_58, N.play, ref S[166], "Sit_Floor_Idle");
_ = J.Set(a_58, N.watch, ref S[167], false);
_ = J.Set(a_58, N.yaw, ref S[168], Lib.Atan2((-2.5d), 0.6d));
}
}
{ Val c_59 = J.Get(J.Get(G_50, N.surf, ref S[169]), N.cis, ref S[170]);
Val w_60 = J.Get(J.Get(J.Get(self, N.props, ref S[171]), N.mist, ref S[172]), N.at, ref S[173]);
double l_61 = Lib.Hypot((J.Xn(w_60, ref S[174]) - J.Xn(c_59, ref S[175])), (J.Zn(w_60, ref S[176]) - J.Zn(c_59, ref S[177])));
Val a_62 = make_52("mist", (Val)new Three.Vector3((J.Xn(c_59, ref S[178]) + (((J.Xn(w_60, ref S[179]) - J.Xn(c_59, ref S[180])) / l_61) * 5.3d)), J.Y(c_59, ref S[181]), (J.Zn(c_59, ref S[182]) + (((J.Zn(w_60, ref S[183]) - J.Zn(c_59, ref S[184])) / l_61) * 5.3d))));
if (J.T(a_62)) { _ = J.Set(a_62, N.tray, ref S[186], J.M(self, N.tray, ref S[185]));
_ = J.Set(J.Get(a_62, N.tray, ref S[188]), N.visible, ref S[189], false);
}
}
{ Val q_63 = J.Get(J.Get(J.Get(self, N.props, ref S[190]), N.gale, ref S[191]), N.at, ref S[192]);
Val a_64 = make_52("gale", (Val)new Three.Vector3((J.Xn(q_63, ref S[193]) - 1.6d), J.Y(q_63, ref S[194]), (J.Zn(q_63, ref S[195]) - 1d)));
if (J.T(a_64)) { _ = J.Set(a_64, N.kite, ref S[197], J.M(self, N.kite, ref S[196]));
_ = J.Set(J.Get(a_64, N.kite, ref S[199]), N.visible, ref S[200], false);
}
}
{ Val j_65 = J.Get(J.Get(G_50, N.home, ref S[201]), N.jar, ref S[202]);
Val a_66 = make_52("dusk", J.M(J.Get(j_65, N.pos, ref S[203]), N.clone, ref S[204]));
if (J.T(a_66)) { _ = J.M(self, N.lamp, ref S[205], a_66, !J.T(J.Get(a_66, N.free, ref S[206])));
if (J.T(J.Get(a_66, N.free, ref S[207]))) { _ = J.Set(j_65, N.dead, ref S[208], true);
} else { _ = J.Set(a_66, N.rest, ref S[209], "Sit_Floor_Idle");
_ = J.M(a_66, N.play, ref S[210], "Sit_Floor_Idle");
_ = J.Set(a_66, N.watch, ref S[211], false);
}
} else { _ = J.Set(j_65, N.dead, ref S[212], true);
}
}
_ = J.M(self, N.hand, ref S[213]);
return default(Val);
}
public static Val Kin_25_put(Val self, Val m_67, Val lv_68) { _ = J.M(m_67, N.traverse, ref S[214], J.F1((_10, o_69) => { if (J.T(J.Get(o_69, N.isMesh, ref S[215]))) { _ = J.Set(o_69, N.castShadow, ref S[217], J.Set(o_69, N.receiveShadow, ref S[216], true));
}
return default(Val);
}));
_ = J.Set(J.Get(m_67, N.userData, ref S[219]), N.level, ref S[220], lv_68);
_ = J.M(J.Get(J.Get(self, N.G, ref S[221]), N.scene, ref S[222]), N.add, ref S[223], m_67);
return m_67;
}
public static Val Kin_25_seat(Val self) { Val H_70 = J.Get(J.Get(self, N.G, ref S[224]), N.hot, ref S[225]);
Val g_71 = (Val)new Three.Group();
Val rug_72 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.15d, 1.2d, 0.09d, 20d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 10111546d))));
_ = J.Set(J.Get(rug_72, N.position, ref S[227]), N.y, ref S[228], 0.04d);
_ = J.M(g_71, N.add, ref S[229], rug_72);
_ = J.M(J.Get(g_71, N.position, ref S[230]), N.set, ref S[231], (J.Xn(J.Get(H_70, N.T, ref S[232]), ref S[233]) + 2.5d), J.Get(H_70, N.top, ref S[234]), (J.Zn(J.Get(H_70, N.T, ref S[235]), ref S[236]) + 0.5d));
_ = J.Set(J.Get(g_71, N.rotation, ref S[238]), N.y, ref S[239], 2.4d);
Val pot_73 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.3d, 14d, 10d), J.Get(self, N.brass, ref S[240]));
_ = J.Set(J.Get(pot_73, N.scale, ref S[242]), N.y, ref S[243], 0.85d);
_ = J.M(J.Get(pot_73, N.position, ref S[244]), N.set, ref S[245], (-1.5d), 0.26d, 0.5d);
_ = J.M(g_71, N.add, ref S[246], pot_73);
Val sp_74 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.08d, 0.36d, 7d), J.Get(self, N.brass, ref S[247]));
_ = J.Set(J.Get(sp_74, N.rotation, ref S[249]), N.z, ref S[250], (-0.9d));
_ = J.M(J.Get(sp_74, N.position, ref S[251]), N.set, ref S[252], (-1.2d), 0.34d, 0.5d);
_ = J.M(g_71, N.add, ref S[253], sp_74);
Val h_75 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.2d, 0.03d, 6d, 14d, Math.PI), J.Get(self, N.wood, ref S[254]));
_ = J.M(J.Get(h_75, N.position, ref S[255]), N.set, ref S[256], (-1.5d), 0.48d, 0.5d);
_ = J.M(g_71, N.add, ref S[257], h_75);
{ double i_76 = 0d;
for (; (i_76 < 7d); i_76++) { { Val s_77 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.07d, 1d, 6d), J.Get(self, N.wood, ref S[258]));
_ = J.M(J.Get(s_77, N.rotation, ref S[259]), N.set, ref S[260], (Math.PI / 2d), 0d, (0.3d + ((i_76 % 3d) * 0.12d)));
_ = J.M(J.Get(s_77, N.position, ref S[261]), N.set, ref S[262], ((-0.6d) + ((i_76 % 4d) * 0.15d)), (0.08d + (Math.Floor((i_76 / 4d)) * 0.13d)), (-1.7d));
_ = J.M(g_71, N.add, ref S[263], s_77);
} } }
return J.M(self, N.put, ref S[264], g_71, "main");
}
public static Val Kin_25_winch(Val self) { Val c_78 = J.Get(J.Get(J.Get(self, N.G, ref S[265]), N.surf, ref S[266]), N.cis, ref S[267]);
Val g_79 = (Val)new Three.Group();
Val gate_80 = (Val)new Three.Group();
Val rod_81(Val a_93, Val b_94, double r_95, Val mat_96, Val par_97) { Val d_98 = J.M(J.M(b_94, N.clone, ref S[268]), N.sub, ref S[269], a_93);
Val m_99 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_95 * 0.85d), r_95, J.M(d_98, N.length, ref S[270]), 8d), mat_96);
_ = J.M(J.M(J.M(J.Get(m_99, N.position, ref S[271]), N.copy, ref S[272], a_93), N.add, ref S[273], b_94), N.multiplyScalar, ref S[274], 0.5d);
_ = J.M(J.Get(m_99, N.quaternion, ref S[275]), N.setFromUnitVectors, ref S[276], (Val)new Three.Vector3(0d, 1d, 0d), J.M(d_98, N.normalize, ref S[277]));
_ = J.M(par_97, N.add, ref S[278], m_99);
return m_99;
}
Val V_82(double x_100, double y_101, double z_102) => (Val)new Three.Vector3(x_100, y_101, z_102);
_ = J.M(J.Get(g_79, N.position, ref S[279]), N.copy, ref S[280], c_78);
Val top_83 = V_82(0d, 6.4d, 0d);
{ double i_103 = 0d;
for (; (i_103 < 3d); i_103++) { { double a_104 = ((i_103 * 2.094d) + 0.5d);
_ = rod_81(V_82((Lib.Cos(a_104) * 4.3d), 0d, (Lib.Sin(a_104) * 4.3d)), J.M(J.M(top_83, N.clone, ref S[281]), N.add, ref S[282], V_82(((-Lib.Cos(a_104)) * 0.3d), 0.4d, ((-Lib.Sin(a_104)) * 0.3d))), 0.13d, J.Get(self, N.wood, ref S[283]), gate_80);
} } }
{ double i_105 = 0d;
for (; (i_105 < 3d); i_105++) { { Val m_106 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.3d, 0.07d, 6d, 14d), J.Get(self, N.rope, ref S[284]));
_ = J.Set(J.Get(m_106, N.rotation, ref S[286]), N.x, ref S[287], (Math.PI / 2d));
_ = J.M(J.Get(m_106, N.position, ref S[288]), N.set, ref S[289], 0d, (6.2d + (i_105 * 0.14d)), 0d);
_ = J.M(gate_80, N.add, ref S[290], m_106);
} } }
_ = rod_81(V_82(0d, 6.3d, 0d), V_82(0d, 2.2d, 0d), 0.06d, J.Get(self, N.rope, ref S[291]), gate_80);
{ Arr t18 = (kept162 ??= J.It(J.A(0d, 1.05d))); for (int it18 = 0; it18 < t18.n; it18++) { Val s_107 = t18.a[it18];
{ Val m_108 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.35d, 0.07d, 6d, 20d), J.Get(self, N.rope, ref S[292]));
_ = J.Set(J.Get(m_108, N.position, ref S[294]), N.y, ref S[295], 1.2d);
_ = J.Set(J.Get(m_108, N.rotation, ref S[297]), N.y, ref S[298], (J.N(s_107) * 1.5d));
_ = J.Set(J.Get(m_108, N.scale, ref S[300]), N.y, ref S[301], 0.9d);
_ = J.M(gate_80, N.add, ref S[302], m_108);
} } }
Val spoon_84 = (Val)new Three.Group();
_ = rod_81(V_82(0d, 0d, 0d), V_82(0d, 4.6d, 0d), 0.1d, J.Get(self, N.brass, ref S[303]), spoon_84);
Val bowl_85 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.75d, 18d, 12d), J.Get(self, N.brass, ref S[304]));
_ = J.M(J.Get(bowl_85, N.scale, ref S[305]), N.set, ref S[306], 0.8d, 1.15d, 0.28d);
_ = J.Set(J.Get(bowl_85, N.position, ref S[308]), N.y, ref S[309], 5.2d);
_ = J.M(spoon_84, N.add, ref S[310], bowl_85);
_ = J.M(J.Get(spoon_84, N.position, ref S[311]), N.set, ref S[312], (-2.4d), 0.2d, 2.6d);
_ = J.M(J.Get(spoon_84, N.rotation, ref S[313]), N.set, ref S[314], (-0.42d), 0d, (-0.34d));
_ = J.M(gate_80, N.add, ref S[315], spoon_84);
_ = J.M(g_79, N.add, ref S[316], gate_80);
Val w_86 = (Val)new Three.Group();
double l_87 = Lib.Hypot((J.Xn(J.M(J.Get(J.Get(self, N.G, ref S[317]), N.surf, ref S[318]), N.pt, ref S[319], J.Get(J.Get(J.Get(self, N.G, ref S[320]), N.surf, ref S[321]), N.down, ref S[322]), 2.2d), ref S[323]) - J.Xn(c_78, ref S[324])), (J.Zn(J.M(J.Get(J.Get(self, N.G, ref S[325]), N.surf, ref S[326]), N.pt, ref S[327], J.Get(J.Get(J.Get(self, N.G, ref S[328]), N.surf, ref S[329]), N.down, ref S[330]), 2.2d), ref S[331]) - J.Zn(c_78, ref S[332])));
Val q_88 = J.M(J.Get(J.Get(self, N.G, ref S[333]), N.surf, ref S[334]), N.pt, ref S[335], J.Get(J.Get(J.Get(self, N.G, ref S[336]), N.surf, ref S[337]), N.down, ref S[338]), 2.2d);
double a_89 = (Lib.Atan2((J.Zn(q_88, ref S[339]) - J.Zn(c_78, ref S[340])), (J.Xn(q_88, ref S[341]) - J.Xn(c_78, ref S[342]))) + 1.1d);
Val at_90 = V_82((J.Xn(c_78, ref S[343]) + (Lib.Cos(a_89) * 5d)), J.Yn(c_78, ref S[344]), (J.Zn(c_78, ref S[345]) + (Lib.Sin(a_89) * 5d)));
_ = J.M(J.Get(w_86, N.position, ref S[346]), N.set, ref S[347], (J.Xn(at_90, ref S[348]) - J.Xn(c_78, ref S[349])), 1d, (J.Zn(at_90, ref S[350]) - J.Zn(c_78, ref S[351])));
_ = J.Set(J.Get(w_86, N.rotation, ref S[353]), N.y, ref S[354], (-a_89));
Val drum_91 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.4d, 0.4d, 1d, 14d), J.Get(self, N.rope, ref S[355]));
_ = J.Set(J.Get(drum_91, N.rotation, ref S[357]), N.x, ref S[358], (Math.PI / 2d));
_ = J.M(w_86, N.add, ref S[359], drum_91);
Val wh_92 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.55d, 0.07d, 8d, 20d), J.Get(self, N.brass, ref S[360]));
_ = J.Set(J.Get(wh_92, N.position, ref S[362]), N.z, ref S[363], 0.7d);
_ = J.M(w_86, N.add, ref S[364], wh_92);
{ double i_109 = 0d;
for (; (i_109 < 3d); i_109++) { { Val m_110 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.04d, 0.04d, 1.1d, 6d), J.Get(self, N.brass, ref S[365]));
_ = J.Set(J.Get(m_110, N.position, ref S[367]), N.z, ref S[368], 0.7d);
_ = J.Set(J.Get(m_110, N.rotation, ref S[370]), N.z, ref S[371], (i_109 * 1.047d));
_ = J.M(w_86, N.add, ref S[372], m_110);
} } }
_ = J.M(g_79, N.add, ref S[373], w_86);
{ Arr t28 = (kept163 ??= J.It(J.A((-0.65d), 0.65d))); for (int it28 = 0; it28 < t28.n; it28++) { Val z_111 = t28.a[it28];
{ _ = rod_81(J.M(V_82((J.Xn(at_90, ref S[374]) - J.Xn(c_78, ref S[375])), 0d, (J.Zn(at_90, ref S[376]) - J.Zn(c_78, ref S[377]))), N.add, ref S[378], V_82((Lib.Sin(a_89) * J.N(z_111)), 0d, ((-Lib.Cos(a_89)) * J.N(z_111)))), J.M(V_82((J.Xn(at_90, ref S[379]) - J.Xn(c_78, ref S[380])), 1.1d, (J.Zn(at_90, ref S[381]) - J.Zn(c_78, ref S[382]))), N.add, ref S[383], V_82((Lib.Sin(a_89) * J.N(z_111)), 0d, ((-Lib.Cos(a_89)) * J.N(z_111)))), 0.12d, J.Get(self, N.wood, ref S[384]), g_79);
} } }
_ = J.M(self, N.put, ref S[385], g_79, "mist");
_ = J.M(self, N.boat, ref S[386]);
if (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[387]), N.state, ref S[388]), N.heart2, ref S[389]))) { _ = J.Set(gate_80, N.visible, ref S[390], false);
}
return J.O(L5, gate_80, w_86, at_90, (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[391]), N.state, ref S[392]), N.heart2, ref S[393])) ? 1d : 0d), l_87);
}
public static Val Kin_25_boat(Val self) { Val g_115 = default(Val);
Val G_112 = J.Get(self, N.G, ref S[394]);
Val c_113 = M_world.P_147((Val)("mist"), 0d, 0d, 0d);
Val q_114 = M_world.P_147((Val)("mist"), (-12.1d), 16.7d, 0d);
g_115 = (Val)new Three.Group();
Val hull_116 = (Val)new Three.Group();
Val red_117 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 11554876d)));
Val cream_118 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 15260864d)));
_ = J.Set(q_114, N.y, ref S[398], M_world.groundAt_144(J.Xn(q_114, ref S[395]), J.Zn(q_114, ref S[396]), (J.Yn(c_113, ref S[397]) + 10d)));
Val h_119 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1d, 28d, 16d, 0d, (Math.PI * 2d), (Math.PI / 2d), (Math.PI / 2d)), red_117);
_ = J.M(J.Get(h_119, N.scale, ref S[399]), N.set, ref S[400], 3.4d, 1.35d, 1.6d);
_ = J.Set(J.Get(h_119, N.position, ref S[402]), N.y, ref S[403], 1.75d);
_ = J.M(hull_116, N.add, ref S[404], h_119);
Val deck_120 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 1d, 0.12d, 28d), J.Get(self, N.wood, ref S[405]));
_ = J.M(J.Get(deck_120, N.scale, ref S[406]), N.set, ref S[407], 3.4d, 1d, 1.6d);
_ = J.Set(J.Get(deck_120, N.position, ref S[409]), N.y, ref S[410], 1.78d);
_ = J.M(hull_116, N.add, ref S[411], deck_120);
Val rim_121 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1d, 0.045d, 8d, 40d), cream_118);
_ = J.Set(J.Get(rim_121, N.rotation, ref S[413]), N.x, ref S[414], (Math.PI / 2d));
_ = J.M(J.Get(rim_121, N.scale, ref S[415]), N.set, ref S[416], 3.42d, 1.62d, 1.6d);
_ = J.Set(J.Get(rim_121, N.position, ref S[418]), N.y, ref S[419], 1.84d);
_ = J.M(hull_116, N.add, ref S[420], rim_121);
{ Arr t33 = (kept164 ??= J.It(J.A(J.A((-1.8d), (-0.7d)), J.A((-1.8d), 0.7d), J.A(1.4d, (-0.7d)), J.A(1.4d, 0.7d)))); for (int it33 = 0; it33 < t33.n; it33++) { Val x_130 = J.At(t33.a[it33], 0d);
Val z_131 = J.At(t33.a[it33], 1d);
{ Val m_132 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.06d, 1.7d, 6d), cream_118);
_ = J.M(J.Get(m_132, N.position, ref S[421]), N.set, ref S[422], x_130, 2.6d, z_131);
_ = J.M(hull_116, N.add, ref S[423], m_132);
} } }
Val roof_122 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(3.9d, 0.14d, 2d), red_117);
_ = J.M(J.Get(roof_122, N.position, ref S[424]), N.set, ref S[425], (-0.2d), 3.5d, 0d);
_ = J.M(hull_116, N.add, ref S[426], roof_122);
Val bench_123 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.4d, 0.4d, 0.5d), J.Get(self, N.wood, ref S[427]));
_ = J.M(J.Get(bench_123, N.position, ref S[428]), N.set, ref S[429], (-0.2d), 2.05d, 0d);
_ = J.M(hull_116, N.add, ref S[430], bench_123);
_ = J.M(g_115, N.add, ref S[431], hull_116);
_ = J.Set(self, N.wheels, ref S[443], J.M(J.A(J.A((-1.7d), 1.5d), J.A(1.7d, 1.5d), J.A((-1.7d), (-1.5d)), J.A(1.7d, (-1.5d))), N.map, ref S[432], J.F1((_16, p16_0) => { Val x_133 = J.At(p16_0, 0d);
Val z_134 = J.At(p16_0, 1d);
Val w_135 = (Val)new Three.Group();
_ = J.M(w_135, N.add, ref S[433], (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.62d, 0.1d, 8d, 20d), J.Get(self, N.wood, ref S[434])));
{ double i_136 = 0d;
for (; (i_136 < 4d); i_136++) { { Val m_137 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, 1.2d, 6d), J.Get(self, N.wood, ref S[435]));
_ = J.Set(J.Get(m_137, N.rotation, ref S[437]), N.z, ref S[438], (i_136 * 0.785d));
_ = J.M(w_135, N.add, ref S[439], m_137);
} } }
_ = J.M(J.Get(w_135, N.position, ref S[440]), N.set, ref S[441], x_133, 0.7d, z_134);
_ = J.M(g_115, N.add, ref S[442], w_135);
return w_135;
})));
_ = J.M(J.Get(g_115, N.position, ref S[444]), N.copy, ref S[445], q_114);
_ = J.Set(J.Get(g_115, N.rotation, ref S[447]), N.y, ref S[448], 0.5d);
_ = J.M(self, N.put, ref S[449], g_115, "mist");
Val s_124 = (Val)new Three.Group();
Val post_125 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.08d, 0.1d, 1.7d, 7d), J.Get(self, N.wood, ref S[450]));
_ = J.Set(J.Get(post_125, N.position, ref S[452]), N.y, ref S[453], 0.8d);
_ = J.M(s_124, N.add, ref S[454], post_125);
Val box_126 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.6d, 0.42d, 0.4d), J.Get(self, N.brass, ref S[455]));
_ = J.M(J.Get(box_126, N.position, ref S[456]), N.set, ref S[457], 0d, 1.15d, 0.2d);
_ = J.M(s_124, N.add, ref S[458], box_126);
Val board_127 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.5d, 0.75d, 0.1d), cream_118);
_ = J.Set(J.Get(board_127, N.position, ref S[460]), N.y, ref S[461], 2d);
_ = J.M(s_124, N.add, ref S[462], board_127);
Val sp_128 = (Val)new Three.Vector3((J.Xn(q_114, ref S[463]) + 1.6d), 0d, (J.Zn(q_114, ref S[464]) + 3.4d));
_ = J.Set(sp_128, N.y, ref S[468], M_world.groundAt_144(J.Xn(sp_128, ref S[465]), J.Zn(sp_128, ref S[466]), (J.Yn(c_113, ref S[467]) + 10d)));
_ = J.M(J.Get(s_124, N.position, ref S[469]), N.copy, ref S[470], sp_128);
_ = J.Set(J.Get(s_124, N.rotation, ref S[472]), N.y, ref S[473], 0.5d);
_ = J.M(self, N.put, ref S[474], s_124, "mist");
_ = J.M(M_world.colliders_154, N.push, ref S[475], J.O(L6, J.X(q_114, ref S[476]), J.Z(q_114, ref S[477]), 2d, (J.Yn(q_114, ref S[478]) + 3d)));
Val pf_129 = J.O(L7, J.X(q_114, ref S[479]), J.Z(q_114, ref S[480]), 1.9d, (J.Yn(q_114, ref S[481]) + 3.57d), (J.Yn(q_114, ref S[482]) + 3.2d), true);
_ = J.M(J.Get(G_112, N.platforms, ref S[483]), N.push, ref S[484], pf_129);
_ = J.Set(self, N.fer, ref S[485], J.O(L8, g_115, hull_116, q_114, sp_128, (-1d), pf_129, 0.5d));
if (J.T(J.Get(J.Get(G_112, N.state, ref S[486]), N.ticket, ref S[487]))) { _ = J.M(self, N.broke, ref S[488]);
}
return default(Val);
}
public static Val Kin_25_broke(Val self) { Val f_138 = J.Get(self, N.fer, ref S[489]);
Val w_139 = J.At(J.Get(self, N.wheels, ref S[490]), 1d);
_ = J.Set(J.Get(J.Get(f_138, N.hull, ref S[493]), N.rotation, ref S[494]), N.x, ref S[495], 0d);
_ = J.Set(J.Get(J.Get(f_138, N.hull, ref S[498]), N.rotation, ref S[499]), N.z, ref S[500], (-0.1d));
_ = J.Set(J.Get(J.Get(f_138, N.hull, ref S[503]), N.position, ref S[504]), N.y, ref S[505], (-0.12d));
_ = J.Set(J.Get(w_139, N.rotation, ref S[507]), N.x, ref S[508], (Math.PI / 2d));
_ = J.M(J.Get(w_139, N.position, ref S[509]), N.set, ref S[510], 3.2d, 0.12d, 2.6d);
return default(Val);
}
public static Val Kin_25_ticket(Val self) { Val G_140 = J.Get(self, N.G, ref S[511]);
if ((J.N(J.Get(J.Get(G_140, N.state, ref S[514]), N.motes, ref S[515])) < 5d)) { _ = J.M(J.Get(G_140, N.ui, ref S[516]), N.hint, ref S[517], "Tickets are 5 motes.", 4d);
return default(Val);
}
_ = J.Set(J.Tmp(out Val t43, J.Get(G_140, N.state, ref S[518])), N.motes, ref S[520], (J.N(J.Get(t43, N.motes, ref S[519])) - 5d));
_ = J.M(J.Get(G_140, N.ui, ref S[521]), N.motes, ref S[522], J.Get(J.Get(G_140, N.state, ref S[523]), N.motes, ref S[524]));
_ = J.Set(J.Get(G_140, N.state, ref S[526]), N.ticket, ref S[527], 1d);
_ = J.Set(J.Get(self, N.fer, ref S[529]), N.t, ref S[530], 0d);
_ = M_audio.sfx_20((Val)("buy"), default(Val));
_ = J.M(G_140, N.save, ref S[531]);
return default(Val);
}
public static Val Kin_25_ride(Val self, Val dt_141) { Val f_142 = J.Get(self, N.fer, ref S[532]);
if (((J.N(J.Get(f_142, N.t, ref S[534])) < 0d) || (J.N(J.Get(f_142, N.t, ref S[536])) > 4d))) { return default(Val);
}
Val G_143 = J.Get(self, N.G, ref S[537]);
Val a_144 = J.Get(f_142, N.t, ref S[538]);
_ = J.Set(f_142, N.t, ref S[540], J.Add(J.Get(f_142, N.t, ref S[539]), dt_141));
Val t_145 = J.Get(f_142, N.t, ref S[541]);
_ = J.Set(J.Get(J.Get(f_142, N.hull, ref S[544]), N.rotation, ref S[545]), N.x, ref S[546], ((Lib.Sin((J.N(t_145) * 40d)) * 0.03d) * ((J.N(t_145) < 2d) ? 1d : 0d)));
_ = J.Set(J.Get(J.Get(f_142, N.hull, ref S[549]), N.position, ref S[550]), N.y, ref S[551], ((Lib.Sin((J.N(t_145) * 33d)) * 0.05d) * ((J.N(t_145) < 2d) ? 1d : 0d)));
if (((J.N(t_145) < 2d) && (Lib.Random() < (J.N(dt_141) * 20d)))) { _ = M_fx.spawn_19(J.M(J.M(v_14, N.copy, ref S[552], J.Get(f_142, N.q, ref S[553])), N.setY, ref S[554], (J.Yn(J.Get(f_142, N.q, ref S[555]), ref S[556]) + 3.8d)), J.O(L9, 1d, 3d, 0d), J.O(L10, 14211288d, 0.9d, 0.6d));
}
if (((J.N(a_144) < 1d) && (J.N(t_145) >= 1d))) { _ = M_audio.sfx_20((Val)("clang"), default(Val));
}
if ((J.N(t_145) > 2d)) { double k_146 = Lib.Min(1d, (J.N(t_145) - 2d));
Val w_147 = J.At(J.Get(self, N.wheels, ref S[557]), 1d);
if ((J.N(a_144) <= 2d)) { _ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_143, N.shake, ref S[558], 0.2d);
}
_ = J.Set(J.Get(w_147, N.rotation, ref S[560]), N.x, ref S[561], ((k_146 * Math.PI) / 2d));
_ = J.M(J.Get(w_147, N.position, ref S[562]), N.set, ref S[563], (1.7d + (k_146 * 1.5d)), ((0.7d - (k_146 * 0.58d)) + (Lib.Sin((k_146 * Math.PI)) * 0.7d)), (1.5d + (k_146 * 1.1d)));
_ = J.Set(J.Get(J.Get(f_142, N.hull, ref S[566]), N.rotation, ref S[567]), N.x, ref S[568], 0d);
_ = J.Set(J.Get(J.Get(f_142, N.hull, ref S[571]), N.rotation, ref S[572]), N.z, ref S[573], ((-0.1d) * k_146));
_ = J.Set(J.Get(J.Get(f_142, N.hull, ref S[576]), N.position, ref S[577]), N.y, ref S[578], ((-0.12d) * k_146));
}
if (((J.N(a_144) < 3.4d) && (J.N(t_145) >= 3.4d))) { _ = J.M(J.Get(G_143, N.ui, ref S[579]), N.call, ref S[580], "Ember", "Is that it? Is that the whole ride?", 4d);
}
return default(Val);
}
public static Val Kin_25_tray(Val self) { Val g_148 = (Val)new Three.Group();
Val m_149 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.95d, 0.8d, 0.09d, 26d), (Val)new Three.MeshLambertMaterial(J.O(L11, 14212324d, 2764342d)));
_ = J.M(g_148, N.add, ref S[581], m_149);
Val r_150 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.94d, 0.06d, 6d, 28d), J.Get(self, N.brass, ref S[582]));
_ = J.Set(J.Get(r_150, N.rotation, ref S[584]), N.x, ref S[585], (Math.PI / 2d));
_ = J.Set(J.Get(r_150, N.position, ref S[587]), N.y, ref S[588], 0.05d);
_ = J.M(g_148, N.add, ref S[589], r_150);
return J.M(self, N.put, ref S[590], g_148, "mist");
}
public static Val Kin_25_kite(Val self) { Val g_151 = (Val)new Three.Group();
Val geo_152 = (Val)new Three.BufferGeometry();
_ = J.M(geo_152, N.setAttribute, ref S[591], "position", (Val)new Three.Float32BufferAttribute(J.A(0d, 0d, 1.9d, (-1.7d), (-0.25d), 0d, 0d, 0.35d, 0d, 0d, 0d, 1.9d, 0d, 0.35d, 0d, 1.7d, (-0.25d), 0d, (-1.7d), (-0.25d), 0d, 0d, 0d, (-1.5d), 0d, 0.35d, 0d, 0d, 0.35d, 0d, 0d, 0d, (-1.5d), 1.7d, (-0.25d), 0d), 3d));
_ = J.M(geo_152, N.computeVertexNormals, ref S[592]);
Val m_153 = (Val)new Three.Mesh(geo_152, (Val)new Three.MeshLambertMaterial(J.O(L12, 14178362d, Three.DoubleSide, 3805704d)));
_ = J.Set(J.Get(m_153, N.position, ref S[594]), N.y, ref S[595], 3.6d);
_ = J.Set(J.Get(m_153, N.userData, ref S[597]), N.crisp, ref S[598], true);
_ = J.M(g_151, N.add, ref S[599], m_153);
{ Arr t56 = (kept165 ??= J.It(J.A((-1d), 1d))); for (int it56 = 0; it56 < t56.n; it56++) { Val s_154 = t56.a[it56];
{ Val l_155 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.02d, 0.02d, 2.1d, 4d), J.Get(self, N.rope, ref S[600]));
_ = J.M(J.Get(l_155, N.position, ref S[601]), N.set, ref S[602], (J.N(s_154) * 0.3d), 2.6d, 0d);
_ = J.Set(J.Get(l_155, N.rotation, ref S[604]), N.z, ref S[605], ((-J.N(s_154)) * 0.12d));
_ = J.M(g_151, N.add, ref S[606], l_155);
} } }
return J.M(self, N.put, ref S[607], g_151, "gale");
}
public static Val Kin_25_lamp(Val self, Val a_156, Val full_157) { Val g_158 = (Val)new Three.Group();
Val glass_159 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.17d, 0.17d, 0.34d, 12d), (Val)new Three.MeshBasicMaterial(J.O(L13, (J.T(full_157) ? 16767120d : 4868698d), true, 0.75d)));
Val cap_160 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.19d, 0.19d, 0.07d, 12d), J.Get(self, N.brass, ref S[608]));
Val glow_161 = M_fx.glowSprite_24((Val)(16758880d), (J.T(full_157) ? 2.6d : 0.01d), 0.7d);
_ = J.Set(J.Get(cap_160, N.position, ref S[610]), N.y, ref S[611], 0.2d);
_ = J.M(g_158, N.add, ref S[612], glass_159, cap_160, glow_161);
_ = J.Set(J.Get(g_158, N.position, ref S[614]), N.y, ref S[615], (-0.25d));
_ = J.M(J.Get(J.Get(J.Get(a_156, N.person, ref S[616]), N.b, ref S[617]), N.handslotr, ref S[618]), N.add, ref S[619], g_158);
_ = J.Set(a_156, N.jar, ref S[620], J.O(L14, glass_159, glow_161));
return default(Val);
}
public static Val Kin_25_hand(Val self) { Val c_162 = default(Val);
double ox_163 = default(double);
double oz_164 = default(double);
double rot_165 = default(double);
Val L_166 = default(Val);
double N_169 = default(double);
double st_170 = default(double);
Val pos_171 = default(Val);
Val col_172 = default(Val);
Val id_174 = default(Val);
c_162 = M_world.P_147((Val)("mist"), 0d, 0d, 0d);
ox_163 = (J.Xn(c_162, ref S[621]) - 5d);
oz_164 = (J.Zn(c_162, ref S[622]) + 13.5d);
rot_165 = 2.7d;
L_166 = J.A();
double cap_167(double x_178, double y_179, double ax_180, double ay_181, double bx_182, double by_183, double r_184) { double dx_185 = (bx_182 - ax_180);
double dy_186 = (by_183 - ay_181);
double k_187 = Lib.Max(0d, Lib.Min(1d, ((((x_178 - ax_180) * dx_185) + ((y_179 - ay_181) * dy_186)) / ((dx_185 * dx_185) + (dy_186 * dy_186)))));
return (Lib.Hypot(((x_178 - ax_180) - (dx_185 * k_187)), ((y_179 - ay_181) - (dy_186 * k_187))) - (r_184 * (1d - (k_187 * 0.22d))));
}
double sd_168(double x_188, double y_189) => Lib.Min(Lib.Min(Lib.Min(Lib.Min(Lib.Min(Lib.Min(cap_167(x_188, y_189, (-0.7d), (-1.2d), 0.7d, (-1d), 2.1d), cap_167(x_188, y_189, (-0.8d), 0d, 0.9d, 0.2d, 1.9d)), cap_167(x_188, y_189, (-2d), 1.4d, (-2.9d), 5.2d, 0.62d)), cap_167(x_188, y_189, (-0.7d), 1.8d, (-0.95d), 6.5d, 0.68d)), cap_167(x_188, y_189, 0.75d, 1.8d, 1.05d, 6.3d, 0.66d)), cap_167(x_188, y_189, 2d, 1d, 2.9d, 4.7d, 0.56d)), cap_167(x_188, y_189, (-1.8d), (-1.6d), (-4.7d), 0.9d, 0.72d));
N_169 = 72d;
st_170 = 0.21d;
pos_171 = J.A();
col_172 = J.A();
Val idx_173 = J.A();
id_174 = Lib.New_Map();
Val at_175(double i_190, double j_191) { double key_192 = ((i_190 * 1000d) + j_191);
if (J.T(J.M(id_174, N.has, ref S[623], key_192))) { return J.M(id_174, N.get, ref S[624], key_192);
}
double x_193 = ((i_190 - (N_169 / 2d)) * st_170);
double y_194 = ((j_191 - (N_169 / 2d)) * st_170);
double d_195 = sd_168(x_193, (y_194 - 0.6d));
double wx_196 = ((ox_163 + (x_193 * Lib.Cos(rot_165))) - (y_194 * Lib.Sin(rot_165)));
double wz_197 = ((oz_164 + (x_193 * Lib.Sin(rot_165))) + (y_194 * Lib.Cos(rot_165)));
_ = J.M(pos_171, N.push, ref S[625], wx_196, ((M_world.groundAt_144(wx_196, wz_197, (J.Yn(c_162, ref S[626]) + 6d)) + 0.07d) + Lib.Max(0d, (0.16d - (Math.Abs((d_195 - 0.2d)) * 0.5d)))), wz_197);
bool dark_198 = (d_195 < 0d);
_ = J.M(col_172, N.push, ref S[627], (dark_198 ? 0.05d : 0.2d), (dark_198 ? 0.05d : 0.19d), (dark_198 ? 0.07d : 0.22d), (dark_198 ? Lib.Min(0.8d, ((-d_195) * 2.2d)) : Lib.Max(0d, (0.45d - (d_195 * 1.2d)))));
_ = J.M(id_174, N.set, ref S[628], key_192, J.Len(L_166));
_ = J.M(L_166, N.push, ref S[629], 1d);
return (Val)((J.Len(L_166) - 1d));
}
{ double i_199 = 0d;
for (; (i_199 < N_169); i_199++) { { { double j_200 = 0d;
for (; (j_200 < N_169); j_200++) { { if ((sd_168(((i_199 - (N_169 / 2d)) * st_170), (((j_200 - (N_169 / 2d)) * st_170) - 0.6d)) < 0.55d)) { Val a_201 = at_175(i_199, j_200);
Val b_202 = at_175((i_199 + 1d), j_200);
Val d_203 = at_175(i_199, (j_200 + 1d));
Val e_204 = at_175((i_199 + 1d), (j_200 + 1d));
_ = J.M(idx_173, N.push, ref S[630], a_201, d_203, b_202, b_202, d_203, e_204);
}
} } }
} } }
Val g_176 = (Val)new Three.BufferGeometry();
_ = J.M(g_176, N.setAttribute, ref S[631], "position", (Val)new Three.Float32BufferAttribute(pos_171, 3d));
_ = J.M(g_176, N.setAttribute, ref S[632], "color", (Val)new Three.Float32BufferAttribute(col_172, 4d));
_ = J.M(g_176, N.setIndex, ref S[633], idx_173);
_ = J.M(g_176, N.computeVertexNormals, ref S[634]);
Val m_177 = J.Set(self, N.print, ref S[635], (Val)new Three.Mesh(g_176, (Val)new Three.MeshBasicMaterial(J.O(L15, true, true, false, true, (-2d), (-2d)))));
_ = J.Set(J.Get(m_177, N.userData, ref S[637]), N.crisp, ref S[638], true);
_ = J.Set(J.Get(m_177, N.userData, ref S[640]), N.level, ref S[641], "mist");
_ = J.Set(m_177, N.receiveShadow, ref S[642], false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[643]), N.scene, ref S[644]), N.add, ref S[645], m_177);
return default(Val);
}
public static Val Kin_25_call(Val self, Val id_205, Val text_206, Val secs_207) { Val d_208 = (J.Eq(id_205, (Val)("sable")) ? (Val)("Sable") : J.Add(J.M(J.At(id_205, 0d), N.toUpperCase, ref S[646]), J.M(id_205, N.slice, ref S[647], 1d)));
_ = J.M(J.Get(J.Get(self, N.G, ref S[648]), N.ui, ref S[649]), N.call, ref S[650], d_208, text_206, secs_207);
_ = M_audio.sfx_20((Val)("talk"), default(Val));
_ = J.Set(self, N.quietT, ref S[651], 0d);
return default(Val);
}
public static Val Kin_25_once(Val self, Val id_209, Val key_210, Val text_211) { if (J.T(J.GetK(J.Get(self, N.said, ref S[652]), key_210))) { return (Val)(false);
}
_ = J.SetK(J.Get(self, N.said, ref S[654]), key_210, 1d);
_ = J.M(self, N.call, ref S[655], id_209, text_211);
return (Val)(true);
}
public static Val Kin_25_spot(Val self, Val lv_212) { Val h_213 = J.GetK(J.O(L0, "heart", "heart2", "heart4", "heart5"), lv_212);
Val o_214 = J.Get(J.GetK(J.Get(self, N.G, ref S[656]), h_213), N.pos, ref S[657]);
Val x_215 = J.Add(J.X(o_214, ref S[658]), J.At(J.GetK(SPOT_18, lv_212), 0d));
Val z_216 = J.Add(J.Z(o_214, ref S[659]), J.At(J.GetK(SPOT_18, lv_212), 1d));
return (Val)new Three.Vector3(x_215, M_world.groundAt_144(J.N(x_215), J.N(z_216), (J.Yn(o_214, ref S[660]) + 6d)), z_216);
}
public static Val Kin_25_settle(Val self, Val a_217) { _ = J.Set(a_217, N.free, ref S[661], true);
_ = J.Set(a_217, N.rest, ref S[662], Val.Null);
_ = J.M(a_217, N.stand, ref S[663], J.M(self, N.spot, ref S[664], J.Get(a_217, N.lv, ref S[665])));
if (J.T(J.Get(a_217, N.tray, ref S[666]))) { _ = J.Set(J.Get(a_217, N.tray, ref S[668]), N.visible, ref S[669], false);
}
if (J.T(J.Get(a_217, N.kite, ref S[670]))) { _ = J.Set(J.Get(a_217, N.kite, ref S[672]), N.visible, ref S[673], false);
}
if (J.T(J.Get(a_217, N.jar, ref S[674]))) { _ = J.Set(J.Get(J.Get(a_217, N.jar, ref S[677]), N.glow, ref S[678]), N.visible, ref S[679], false);
_ = J.M(J.Get(J.Get(J.Get(J.Get(a_217, N.jar, ref S[680]), N.glass, ref S[681]), N.material, ref S[682]), N.color, ref S[683]), N.set, ref S[684], 4868698d);
}
return default(Val);
}
public static Val Kin_25_land(Val self, Val a_218) { _ = J.M(self, N.settle, ref S[685], a_218);
_ = J.M(a_218, N.play, ref S[686], "Cheer", true);
_ = M_fx.burst_22(J.M(J.M(v_14, N.copy, ref S[687], J.Get(a_218, N.pos, ref S[688])), N.setY, ref S[689], (J.Yn(J.Get(a_218, N.pos, ref S[690]), ref S[691]) + 0.3d)), J.O(L16, 16d, 15260864d, 4d, 0.5d, 0.4d, true));
return default(Val);
}
public static Val Kin_25_leave(Val self, Val a_219) { _ = J.Set(J.Get(a_219, N.model, ref S[693]), N.visible, ref S[694], false);
double i_220 = J.N(J.M(M_world.colliders_154, N.indexOf, ref S[695], J.Get(a_219, N.col, ref S[696])));
if ((i_220 >= 0d)) { _ = J.M(M_world.colliders_154, N.splice, ref S[697], i_220, 1d);
}
_ = J.Delete(J.Get(self, N.a, ref S[698]), J.Get(a_219, N.lv, ref S[699]));
return default(Val);
}
public static Val Kin_25_fireAt(Val self) { return (Val)(false);
}
public static Val Kin_25_waterAt(Val self) { return (Val)(false);
}
public static Val Kin_25_gust(Val self, Val pl_221) { Val a_222 = J.Get(J.Get(self, N.a, ref S[700]), N.dusk, ref S[701]);
if ((((J.Eq(J.Get(J.Get(self, N.G, ref S[702]), N.level, ref S[703]), (Val)("dusk")) && J.T((J.NN(out Val t67, a_222) ? J.Get(t67, N.run, ref S[704]) : default(Val)))) && J.T(J.Len(J.Get(a_222, N.bag, ref S[705])))) && (J.N(J.M(J.Get(a_222, N.pos, ref S[709]), N.distanceTo, ref S[710], J.Get(pl_221, N.pos, ref S[711]))) < 12d))) { _ = J.M(self, N.spill, ref S[712], a_222, "No fair! That's wind!");
}
return default(Val);
}
public static Val Kin_25_targets(Val self) { return default(Val);
}
public static Val Kin_25_solidHit(Val self) { return (Val)(false);
}
public static Val Kin_25_interact(Val self, Val pl_223) { Val G_224 = default(Val);
Val a_225 = default(Val);
Val d_227 = default(Val);
G_224 = J.Get(self, N.G, ref S[713]);
a_225 = J.GetK(J.Get(self, N.a, ref S[714]), J.Get(G_224, N.level, ref S[715]));
Val f_226 = J.Get(self, N.fer, ref S[716]);
if ((J.Eq(J.Get(G_224, N.level, ref S[717]), (Val)("mist")) && (J.N(J.M(pl_223, N.distanceTo, ref S[720], J.Get(f_226, N.sp, ref S[721]))) < 2.8d))) { return (J.T(J.Get(J.Get(G_224, N.state, ref S[722]), N.ticket, ref S[723])) ? J.O(L17, "<span class=\"btn x\">X</span> Read the sign", J.F0((_39) => J.M(J.Get(G_224, N.ui, ref S[724]), N.say, ref S[725], "The back of the sign", J.A("No refunds.")))) : J.O(L17, "<span class=\"btn x\">X</span> Buy a ferry ticket &nbsp; 5 motes", J.F0((_40) => J.M(J.Get(G_224, N.ui, ref S[726]), N.say, ref S[727], "A sign", J.A("Ferry. Every ten minutes, water permitting.", "Please put your 5 motes in the tin and hold on tight."), J.F0((_41) => J.M(self, N.ticket, ref S[728]))))));
}
if (((!J.T((J.NN(out Val t68, a_225) ? J.Get(t68, N.free, ref S[729]) : default(Val))) || J.T(J.Get(a_225, N.move, ref S[730]))) || (J.N(J.M(J.Get(a_225, N.pos, ref S[733]), N.distanceTo, ref S[734], pl_223)) > 3.6d))) { return Val.Null;
}
d_227 = J.Get(J.GetK(J.Get(J.Get(G_224, N.home, ref S[735]), N.v, ref S[736]), J.Get(a_225, N.id, ref S[737])), N.d, ref S[738]);
return J.O(L17, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.Get(d_227, N.name, ref S[739]), N.split, ref S[740], ","), 0d))), J.F0((_42) => J.M(J.Get(G_224, N.ui, ref S[741]), N.say, ref S[742], J.Get(d_227, N.name, ref S[743]), J.Get(d_227, N.found, ref S[744]), J.F0((_43) => { if (!J.Eq(J.GetK(J.Get(self, N.a, ref S[745]), J.Get(a_225, N.lv, ref S[746])), a_225)) { return default(Val);
}
_ = J.M(self, N.leave, ref S[747], a_225);
_ = J.M(J.Get(G_224, N.home, ref S[748]), N.moveHome, ref S[749], J.Get(a_225, N.id, ref S[750]), false, J.Get(a_225, N.pos, ref S[751]));
return default(Val);
}))));
}
public static Val Kin_25_update(Val self, Val dt_228) { Val G_229 = J.Get(self, N.G, ref S[752]);
Val lv_230 = J.Get(G_229, N.level, ref S[753]);
_ = J.Set(self, N.t, ref S[755], J.Add(J.Get(self, N.t, ref S[754]), dt_228));
_ = J.Set(self, N.quietT, ref S[757], J.Add((J.T(out Val t69, J.Get(self, N.quietT, ref S[756])) ? t69 : (Val)(0d)), dt_228));
if (J.Eq(lv_230, (Val)("hush"))) { _ = J.M(self, N.night, ref S[758]);
return default(Val);
}
if (!J.T(J.GetK(AFTER_16, lv_230))) { return default(Val);
}
Val a_231 = J.GetK(J.Get(self, N.a, ref S[759]), lv_230);
_ = J.CS(J.GetK(J.Tmp(out Val t70, self), lv_230), t70, dt_228, a_231, J.Get(J.Get(G_229, N.player, ref S[760]), N.pos, ref S[761]));
if ((!J.T(a_231) || !J.Eq(J.GetK(J.Get(self, N.a, ref S[762]), lv_230), a_231))) { return default(Val);
}
if (((((!J.T(J.Get(a_231, N.free, ref S[763])) && !J.T(J.Get(a_231, N.move, ref S[764]))) && !J.T(J.Get(a_231, N.ride, ref S[765]))) && J.T(J.GetK(J.Get(G_229, N.state, ref S[766]), J.GetK(AFTER_16, lv_230)))) && J.Eq(J.Get(J.GetK(J.Get(G_229, N.showpiece, ref S[767]), lv_230), N.stage, ref S[768]), (Val)(3d)))) { _ = J.M(self, N.settle, ref S[769], a_231);
}
_ = J.M(a_231, N.update, ref S[770], dt_228, G_229);
return default(Val);
}
public static Val Kin_25_main(Val self, Val dt_232, Val a_233, Val p_234) { Val H_235 = J.Get(J.Get(self, N.G, ref S[771]), N.hot, ref S[772]);
if ((!J.T(a_233) || J.T(J.Get(a_233, N.free, ref S[773])))) { return default(Val);
}
if (J.Eq(J.Get(H_235, N.stage, ref S[774]), (Val)(0d))) { if ((((J.Yn(p_234, ref S[777]) > (J.N(J.Get(H_235, N.top, ref S[778])) - 13d)) && (J.Yn(p_234, ref S[781]) < (J.N(J.Get(H_235, N.top, ref S[782])) - 4d))) && (Lib.Hypot((J.Xn(p_234, ref S[789]) - J.Xn(J.Get(H_235, N.T, ref S[790]), ref S[791])), (J.Zn(p_234, ref S[792]) - J.Zn(J.Get(H_235, N.T, ref S[793]), ref S[794]))) < 14d))) { _ = J.M(self, N.once, ref S[795], "bram", "b0", "Hello? Is somebody down there? Please don't make a breeze!");
}
return default(Val);
}
if (!J.T(J.Get(a_233, N.up, ref S[796]))) { _ = J.Set(a_233, N.up, ref S[797], 1d);
_ = J.Set(a_233, N.rest, ref S[798], Val.Null);
_ = J.Set(a_233, N.watch, ref S[799], true);
_ = J.M(a_233, N.play, ref S[800], "Use_Item", true, 1.3d);
}
if ((J.Eq(J.Get(H_235, N.stage, ref S[801]), (Val)(2d)) && J.Eq(J.Get(a_233, N.up, ref S[802]), (Val)(1d)))) { _ = J.Set(a_233, N.up, ref S[803], 2d);
_ = J.Set(a_233, N.wait, ref S[804], 1.1d);
}
if ((J.Eq(J.Get(a_233, N.up, ref S[805]), (Val)(2d)) && (J.Set(a_233, N.wait, ref S[809], (J.N(J.Get(a_233, N.wait, ref S[808])) - J.N(dt_232))) <= 0d))) { _ = J.Set(a_233, N.up, ref S[810], 3d);
_ = J.M(self, N.once, ref S[811], "bram", "b2", "Wait a minute! How am I supposed to get down?");
_ = J.M(a_233, N.fly, ref S[812], J.M(self, N.spot, ref S[813], "main"), 9.5d, 3d, J.F0((_46) => J.M(self, N.land, ref S[814], a_233)));
}
return default(Val);
}
public static Val Kin_25_mist(Val self, Val dt_236, Val a_237, Val p_238) { Val W_239 = J.Get(J.Get(self, N.G, ref S[815]), N.surf, ref S[816]);
Val w_240 = J.Get(J.Get(self, N.props, ref S[817]), N.mist, ref S[818]);
_ = J.M(self, N.ride, ref S[819], dt_236);
if (((J.N(J.Get(W_239, N.stage, ref S[821])) > 0d) && (J.N(J.Get(w_240, N.k, ref S[823])) < 1d))) { _ = J.Set(w_240, N.k, ref S[825], Lib.Min(1d, J.N(J.Add(J.Get(w_240, N.k, ref S[824]), (Val)((J.N(dt_236) * 0.8d))))));
Val k_246 = J.Get(w_240, N.k, ref S[826]);
_ = J.M(J.Get(J.Get(w_240, N.gate, ref S[827]), N.position, ref S[828]), N.set, ref S[829], (J.N(k_246) * 14d), (Lib.Sin((J.N(k_246) * 2.4d)) * 15d), ((-J.N(k_246)) * 10d));
_ = J.M(J.Get(J.Get(w_240, N.gate, ref S[830]), N.rotation, ref S[831]), N.set, ref S[832], (J.N(k_246) * 5d), 0d, ((-J.N(k_246)) * 3d));
if (J.Eq(k_246, (Val)(1d))) { _ = J.Set(J.Get(w_240, N.gate, ref S[834]), N.visible, ref S[835], false);
}
}
if (((J.Eq(J.Get(W_239, N.stage, ref S[836]), (Val)(0d)) && J.T(a_237)) && !J.T(J.Get(a_237, N.free, ref S[837])))) { _ = J.Set(J.Get(J.Get(w_240, N.w, ref S[841]), N.rotation, ref S[842]), N.z, ref S[843], (Lib.Sin((J.N(J.Get(self, N.t, ref S[840])) * 0.9d)) * 0.5d));
}
if (J.T(J.Get(self, N.print, ref S[844]))) { _ = J.Set(J.Get(self, N.print, ref S[848]), N.visible, ref S[849], (J.N(J.Get(M_world.LAKE_86, N.level, ref S[847])) < (-3d)));
}
if ((!J.T(a_237) || J.T(J.Get(a_237, N.free, ref S[850])))) { return default(Val);
}
Val c_241 = J.Get(W_239, N.cis, ref S[851]);
if (J.Eq(J.Get(W_239, N.stage, ref S[852]), (Val)(0d))) { double d_247 = J.N(J.M(p_238, N.distanceTo, ref S[853], c_241));
Val ui_248 = J.Get(J.Get(self, N.G, ref S[854]), N.ui, ref S[855]);
if ((d_247 < 11d)) { _ = J.M(self, N.once, ref S[856], "wren", "w0", "Stand back! It's about to come loose. It's been about to come loose for three years.");
} else if (((d_247 > 16d) || J.T(J.M(ui_248, N.calling, ref S[857])))) { return default(Val);
}

if ((J.N(J.Get(self, N.quietT, ref S[859])) > 6.5d)) { if (!J.T(J.M(self, N.once, ref S[860], "wren", "wa", "I've tried ropes. I've tried a winch. I've tried a very large spoon."))) { if ((J.N(J.Get(self, N.quietT, ref S[862])) > 9d)) { _ = J.M(self, N.once, ref S[863], "wren", "wb", "What it needs is a good push from behind. But the only thing behind it is water!");
}
}
}
return default(Val);
}
if (!J.T(J.Get(a_237, N.up, ref S[864]))) { _ = J.Set(a_237, N.up, ref S[865], 1d);
_ = J.Set(a_237, N.wait, ref S[866], 0.55d);
_ = J.Set(a_237, N.watch, ref S[867], false);
_ = J.M(a_237, N.play, ref S[868], "Interact", true, 1.6d);
_ = J.M(self, N.call, ref S[869], "wren", "I loosened it!", 2.6d);
}
if ((J.Eq(J.Get(a_237, N.up, ref S[870]), (Val)(1d)) && (J.Set(a_237, N.wait, ref S[874], (J.N(J.Get(a_237, N.wait, ref S[873])) - J.N(dt_236))) <= 0d))) { _ = J.Set(a_237, N.up, ref S[875], 2d);
_ = J.Set(a_237, N.ride, ref S[876], 6d);
_ = J.Set(a_237, N.v, ref S[877], 16d);
_ = J.Set(J.Get(a_237, N.tray, ref S[879]), N.visible, ref S[880], true);
_ = J.M(a_237, N.play, ref S[881], "Sit_Floor_Idle");
_ = J.Set(a_237, N.rest, ref S[882], "Sit_Floor_Idle");
}
if (!J.T(J.Get(a_237, N.ride, ref S[883]))) { if (J.T(J.Get(a_237, N.move, ref S[884]))) { _ = J.M(J.Get(J.Get(a_237, N.tray, ref S[885]), N.position, ref S[886]), N.copy, ref S[887], J.Get(a_237, N.pos, ref S[888]));
}
return default(Val);
}
Val me_242 = (J.Eq((J.NN(out Val t75, J.Get(W_239, N.cur, ref S[889])) ? J.Get(t75, N.ch, ref S[890]) : default(Val)), J.Get(W_239, N.down, ref S[891])) ? J.Get(W_239, N.cur, ref S[892]) : Val.Null);
if ((!J.T(me_242) && !J.Eq(J.Get(a_237, N.up, ref S[893]), (Val)(2d)))) { return default(Val);
}
double want_243 = (J.T(me_242) ? (Lib.Max(J.N(J.Get(me_242, N.v, ref S[894])), 14d) + ((J.N(J.Add(J.Get(me_242, N.s, ref S[895]), (Val)(15d))) - J.N(J.Get(a_237, N.ride, ref S[896]))) * 1.5d)) : 26d);
_ = J.Set(a_237, N.v, ref S[899], J.Add(J.Get(a_237, N.v, ref S[897]), (Val)(((Lib.Max(12d, Lib.Min(52d, want_243)) - J.N(J.Get(a_237, N.v, ref S[898]))) * Lib.Min(1d, (J.N(dt_236) * 4d))))));
_ = J.Set(a_237, N.ride, ref S[902], J.Add(J.Get(a_237, N.ride, ref S[900]), (Val)((J.N(J.Get(a_237, N.v, ref S[901])) * J.N(dt_236)))));
if ((J.N(J.Get(a_237, N.ride, ref S[906])) > (J.Gn(J.Get(W_239, N.down, ref S[907]), N.len, ref S[908]) * 0.3d))) { _ = J.M(self, N.once, ref S[909], "wren", "w1", "This is my good tray! Best day of my life!");
}
if ((J.N(J.Get(a_237, N.ride, ref S[913])) >= (J.Gn(J.Get(W_239, N.down, ref S[914]), N.len, ref S[915]) - 1d))) { Val q_249 = J.M(W_239, N.pt, ref S[916], J.Get(W_239, N.down, ref S[917]), (J.Gn(J.Get(W_239, N.down, ref S[918]), N.len, ref S[919]) - 1d));
_ = J.Set(a_237, N.ride, ref S[920], 0d);
_ = J.M(J.Get(a_237, N.pos, ref S[921]), N.copy, ref S[922], q_249);
_ = J.M(a_237, N.play, ref S[923], "Jump_Idle");
_ = J.M(a_237, N.fly, ref S[924], J.M(self, N.spot, ref S[925], "mist"), 2.6d, 11d, J.F0((_48) => J.M(self, N.land, ref S[926], a_237)));
_ = J.M(J.Get(J.Get(a_237, N.tray, ref S[927]), N.position, ref S[928]), N.copy, ref S[929], J.Get(a_237, N.pos, ref S[930]));
return default(Val);
}
Val q_244 = J.M(W_239, N.pt, ref S[931], J.Get(W_239, N.down, ref S[932]), J.Get(a_237, N.ride, ref S[933]));
Val d_245 = J.M(W_239, N.dir, ref S[934], J.Get(W_239, N.down, ref S[935]), J.Get(a_237, N.ride, ref S[936]));
_ = J.Set(J.Tmp(out Val t76, J.M(J.Get(a_237, N.pos, ref S[937]), N.copy, ref S[938], q_244)), N.y, ref S[940], (J.Yn(t76, ref S[939]) + 0.42d));
_ = J.Set(a_237, N.yaw, ref S[944], (Lib.Atan2(J.Xn(d_245, ref S[941]), J.Zn(d_245, ref S[942])) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[943])) * 2.2d)) * 0.5d)));
_ = J.Set(J.Tmp(out Val t77, J.M(J.Get(J.Get(a_237, N.tray, ref S[945]), N.position, ref S[946]), N.copy, ref S[947], J.Get(a_237, N.pos, ref S[948]))), N.y, ref S[950], (J.Yn(t77, ref S[949]) - 0.04d));
_ = J.Set(J.Get(J.Get(a_237, N.tray, ref S[954]), N.rotation, ref S[955]), N.x, ref S[956], ((-J.Yn(d_245, ref S[953])) * 0.6d));
{ double i_250 = 0d;
for (; (i_250 < 2d); i_250++) { { if ((Lib.Random() < (J.N(dt_236) * 40d))) { _ = M_fx.spawn_19(J.M(v_14, N.copy, ref S[957], J.Get(a_237, N.pos, ref S[958])), J.O(L9, (((-J.Xn(d_245, ref S[959])) * 6d) + ((Lib.Random() - 0.5d) * 4d)), (3d + (Lib.Random() * 3d)), (((-J.Zn(d_245, ref S[960])) * 6d) + ((Lib.Random() - 0.5d) * 4d))), J.O(L18, 15268095d, 0.5d, 0.45d, 12d));
}
} } }
return default(Val);
}
public static Val Kin_25_gale(Val self, Val dt_251, Val a_252, Val p_253) { Val B_254 = J.Get(J.Get(self, N.G, ref S[961]), N.peal, ref S[962]);
Val r_255 = J.Get(J.Get(self, N.props, ref S[963]), N.gale, ref S[964]);
double n_256 = J.Len(J.Get(B_254, N.chain, ref S[965]));
if ((!J.T(J.Get(r_255, N.cut, ref S[966])) && ((n_256 >= 8d) || (J.N(J.Get(B_254, N.stage, ref S[968])) > 0d)))) { _ = J.Set(r_255, N.cut, ref S[969], true);
if ((J.T(a_252) && !J.T(J.Get(a_252, N.free, ref S[970])))) { _ = J.M(a_252, N.play, ref S[971], "Cheer", true);
_ = J.M(self, N.call, ref S[972], "nell", "Now the big one! Hit it as hard as you can!", 3.5d);
}
}
if ((!J.T(a_252) || J.T(J.Get(a_252, N.free, ref S[973])))) { return default(Val);
}
if (J.T(J.Get(J.Get(a_252, N.kite, ref S[974]), N.visible, ref S[975]))) { _ = J.M(J.Get(J.Get(a_252, N.kite, ref S[976]), N.position, ref S[977]), N.copy, ref S[978], J.Get(a_252, N.pos, ref S[979]));
_ = J.Set(J.Get(J.Get(a_252, N.kite, ref S[983]), N.rotation, ref S[984]), N.y, ref S[985], J.Get(a_252, N.yaw, ref S[982]));
}
if (J.Eq(J.Get(B_254, N.stage, ref S[986]), (Val)(0d))) { if ((J.N(J.M(p_253, N.distanceTo, ref S[989], J.Get(a_252, N.pos, ref S[990]))) < 8d)) { _ = J.M(self, N.once, ref S[991], "nell", "n0", "See the big one? I rang it once, after that thing fell in. It took the roof off the chapel!");
if ((J.N(J.Get(self, N.quietT, ref S[993])) > 6.5d)) { _ = J.M(self, N.once, ref S[994], "nell", "na", "I've been dying to do it again. I just can't get up there! You could.");
}
}
if ((n_256 == 4d)) { _ = J.M(self, N.once, ref S[995], "nell", "n1", "That's it! Louder!");
}
if ((n_256 == 6d)) { _ = J.M(self, N.once, ref S[996], "nell", "n2", "I can feel it in my teeth!");
}
if (((J.Gn(self, N.lastN, ref S[998]) >= 5d) && (n_256 == 0d))) { _ = J.M(self, N.once, ref S[999], "nell", "n3", "Oh, you were so close! Go again!");
}
_ = J.Set(self, N.lastN, ref S[1000], n_256);
return default(Val);
}
if (!J.T(J.Get(a_252, N.up, ref S[1001]))) { _ = J.Set(a_252, N.up, ref S[1002], 1d);
_ = J.Set(a_252, N.wait, ref S[1003], 2d);
}
if ((J.Eq(J.Get(a_252, N.up, ref S[1004]), (Val)(1d)) && (J.Set(a_252, N.wait, ref S[1008], (J.N(J.Get(a_252, N.wait, ref S[1007])) - J.N(dt_251))) <= 0d))) { _ = J.Set(a_252, N.up, ref S[1009], 2d);
_ = J.Set(J.Get(a_252, N.kite, ref S[1011]), N.visible, ref S[1012], true);
_ = J.M(a_252, N.fly, ref S[1013], J.M(self, N.spot, ref S[1014], "gale"), 8d, 4d, J.F0((_50) => J.M(self, N.land, ref S[1015], a_252)));
_ = J.M(self, N.once, ref S[1016], "nell", "n4", "NOW that was a noise! I can't hear a thing!");
}
return default(Val);
}
public static Val Kin_25_dusk(Val self, Val dt_257, Val a_258, Val p_259) { Val G_260 = J.Get(self, N.G, ref S[1017]);
Val L_261 = J.Get(G_260, N.glim, ref S[1018]);
Val j_262 = J.Get(J.Get(self, N.props, ref S[1019]), N.dusk, ref S[1020]);
if ((!J.T(a_258) || J.T(J.Get(a_258, N.free, ref S[1021])))) { return default(Val);
}
Val pl_263 = J.Get(G_260, N.player, ref S[1022]);
double d_264 = J.N(J.M(p_259, N.distanceTo, ref S[1023], J.Get(a_258, N.pos, ref S[1024])));
if (!J.T(J.Get(a_258, N.with, ref S[1025]))) { if (!J.Eq(J.Get(L_261, N.stage, ref S[1026]), (Val)(0d))) { return default(Val);
}
_ = (J.T(out Val t81, J.Get(a_258, N.bag, ref S[1027])) ? t81 : (Val)J.Set(a_258, N.bag, ref S[1028], J.A()));
_ = J.M(J.Get(J.Get(J.Get(a_258, N.jar, ref S[1029]), N.glow, ref S[1030]), N.scale, ref S[1031]), N.setScalar, ref S[1032], 2.6d);
if (!J.Eq(J.Get(a_258, N.sum, ref S[1033]), default(Val))) { _ = J.M(self, N.sums, ref S[1034], dt_257, a_258, p_259, d_264);
return default(Val);
}
if ((J.N(J.Get(L_261, N.n, ref S[1036])) >= OWN_19)) { _ = J.Set(a_258, N.sum, ref S[1037], 0d);
_ = J.Set(a_258, N.said, ref S[1038], 0d);
if ((d_264 > 14d)) { _ = J.M(self, N.pop, ref S[1039], a_258, 5d);
}
return default(Val);
}
if (!J.T(J.Get(a_258, N.run, ref S[1040]))) { if ((d_264 < 11d)) { _ = J.Set(a_258, N.yaw, ref S[1048], turn_15(J.Gn(a_258, N.yaw, ref S[1041]), Lib.Atan2((J.Xn(p_259, ref S[1042]) - J.Xn(J.Get(a_258, N.pos, ref S[1043]), ref S[1044])), (J.Zn(p_259, ref S[1045]) - J.Zn(J.Get(a_258, N.pos, ref S[1046]), ref S[1047]))), Lib.Min(1d, (J.N(dt_257) * 3d))));
if (J.T(J.M(self, N.once, ref S[1049], "moss", "m0", "Eleven lights, all labeled! Wait. You're not collecting them too, are you?"))) { _ = J.Set(a_258, N.getT, ref S[1050], 3.6d);
}
}
if (((J.N(J.Get(L_261, N.n, ref S[1052])) >= 6d) && J.Eq(J.Get(a_258, N.getT, ref S[1053]), default(Val)))) { _ = J.Set(a_258, N.getT, ref S[1054], 0d);
}
if ((!J.Eq(J.Get(a_258, N.getT, ref S[1055]), default(Val)) && (J.Set(a_258, N.getT, ref S[1059], (J.Gn(a_258, N.getT, ref S[1058]) - J.N(dt_257))) <= 0d))) { _ = J.Set(a_258, N.run, ref S[1060], true);
_ = J.Set(a_258, N.hold, ref S[1061], 0.9d);
_ = J.Set(a_258, N.rest, ref S[1062], Val.Null);
_ = J.M(a_258, N.play, ref S[1063], "Sit_Floor_StandUp", true, 1.6d);
if (J.T(J.Get(a_258, N.col, ref S[1064]))) { _ = J.M(M_world.colliders_154, N.splice, ref S[1065], J.M(M_world.colliders_154, N.indexOf, ref S[1066], J.Get(a_258, N.col, ref S[1067])), 1d);
_ = J.Set(a_258, N.col, ref S[1068], Val.Null);
}
_ = J.M(self, N.call, ref S[1069], "moss", "Then it's a race! And I know all the shortcuts!", 3d);
}
return default(Val);
}
_ = J.M(self, N.race, ref S[1070], dt_257, a_258, p_259, d_264);
return default(Val);
}
if ((J.N(J.Get(a_258, N.wait, ref S[1072])) > 0d)) { _ = J.Set(a_258, N.wait, ref S[1074], (J.N(J.Get(a_258, N.wait, ref S[1073])) - J.N(dt_257)));
return default(Val);
}
if (J.T(J.Get(L_261, N.comet, ref S[1075]))) { _ = J.M(self, N.once, ref S[1076], "moss", "m1", "A hundred! It's a hundred! Go on, before I change my mind!");
}
if ((J.Eq(J.Get(L_261, N.stage, ref S[1077]), (Val)(2d)) && J.T(J.M(self, N.once, ref S[1078], "moss", "m2", "I'm writing this down! How do you spell \"whoosh\"?")))) { _ = J.Set(a_258, N.watch, ref S[1079], true);
}
if ((J.N(J.Get(L_261, N.stage, ref S[1081])) >= 2d)) { _ = J.Set(a_258, N.ran, ref S[1082], false);
_ = J.M(a_258, N.play, ref S[1083], "Idle");
if (J.Eq(J.Get(L_261, N.stage, ref S[1084]), (Val)(3d))) { _ = J.M(self, N.land, ref S[1085], a_258);
}
return default(Val);
}
Val C_265 = J.Get(self, N.crumbs, ref S[1086]);
Val last_266 = J.At(C_265, (J.Len(C_265) - 1d));
if (((J.T(J.Get(pl_263, N.grounded, ref S[1087])) && (M_world.groundAt_144(J.Xn(p_259, ref S[1092]), J.Zn(p_259, ref S[1093]), (J.Yn(p_259, ref S[1094]) + 1d)) > (J.Yn(p_259, ref S[1095]) - 0.6d))) && (!J.T(last_266) || (J.N(J.M(last_266, N.distanceTo, ref S[1097], p_259)) > 1d)))) { _ = J.M(C_265, N.push, ref S[1098], J.M(p_259, N.clone, ref S[1099]));
}
if (((d_264 > 32d) && (J.Len(C_265) > 3d))) { _ = J.M(C_265, N.splice, ref S[1100], 0d, (J.Len(C_265) - 3d));
_ = J.M(J.Get(a_258, N.pos, ref S[1101]), N.copy, ref S[1102], J.At(C_265, 0d));
}
double go_267 = (((d_264 > 3.2d) && (J.Len(C_265) > 2d)) ? Lib.Min(20d, (3d + (d_264 * 1.1d))) : 0d);
_ = J.Set(a_258, N.ran, ref S[1103], (go_267 > 5d));
_ = J.Set(a_258, N.watch, ref S[1104], !J.T(go_267));
_ = J.M(a_258, N.play, ref S[1105], ((go_267 > 5d) ? "Running_A" : (J.T(go_267) ? "Walking_A" : "Idle")), false, ((go_267 > 5d) ? Lib.Min(1.7d, (go_267 / 8d)) : 1d));
double left_268 = (go_267 * J.N(dt_257));
while (((left_268 > 0d) && (J.Len(C_265) > 2d))) { _ = J.M(J.M(v_14, N.copy, ref S[1106], J.At(C_265, 0d)), N.sub, ref S[1107], J.Get(a_258, N.pos, ref S[1108]));
double h_270 = J.N(J.M(v_14, N.length, ref S[1109]));
if ((h_270 > 0.05d)) { _ = J.Set(a_258, N.yaw, ref S[1113], turn_15(J.Gn(a_258, N.yaw, ref S[1110]), Lib.Atan2(J.Xn(v_14, ref S[1111]), J.Zn(v_14, ref S[1112])), Lib.Min(1d, (J.N(dt_257) * 12d))));
}
if ((h_270 <= left_268)) { _ = J.M(J.Get(a_258, N.pos, ref S[1114]), N.copy, ref S[1115], J.M(C_265, N.shift, ref S[1116]));
_ = (left_268 = (left_268 - h_270));
} else { _ = J.M(J.Get(a_258, N.pos, ref S[1117]), N.addScaledVector, ref S[1118], v_14, (left_268 / h_270));
_ = (left_268 = 0d);
}
}
double gy_269 = M_world.groundAt_144(J.Xn(J.Get(a_258, N.pos, ref S[1119]), ref S[1120]), J.Zn(J.Get(a_258, N.pos, ref S[1121]), ref S[1122]), (J.Yn(J.Get(a_258, N.pos, ref S[1123]), ref S[1124]) + 1.5d));
if ((gy_269 > (J.Yn(J.Get(a_258, N.pos, ref S[1127]), ref S[1128]) - 1.5d))) { _ = J.Set(J.Get(a_258, N.pos, ref S[1130]), N.y, ref S[1131], gy_269);
}
return default(Val);
}
public static Val Kin_25_race(Val self, Val dt_271, Val a_272, Val p_273, Val d_274) { Val G_275 = J.Get(self, N.G, ref S[1132]);
Val L_276 = J.Get(G_275, N.glim, ref S[1133]);
Val step_277(double sp_280, double yaw_281) { _ = J.Set(a_272, N.yaw, ref S[1135], turn_15(J.Gn(a_272, N.yaw, ref S[1134]), yaw_281, Lib.Min(1d, (J.N(dt_271) * 9d))));
double x_282 = (J.Xn(J.Get(a_272, N.pos, ref S[1136]), ref S[1137]) + ((Lib.Sin(J.Gn(a_272, N.yaw, ref S[1138])) * sp_280) * J.N(dt_271)));
double z_283 = (J.Zn(J.Get(a_272, N.pos, ref S[1139]), ref S[1140]) + ((Lib.Cos(J.Gn(a_272, N.yaw, ref S[1141])) * sp_280) * J.N(dt_271)));
double gy_284 = M_world.groundAt_144(x_282, z_283, (J.Yn(J.Get(a_272, N.pos, ref S[1142]), ref S[1143]) + 2d));
if ((gy_284 < (J.Yn(J.Get(a_272, N.pos, ref S[1146]), ref S[1147]) - 2.5d))) { _ = J.Set(a_272, N.yaw, ref S[1149], (J.Gn(a_272, N.yaw, ref S[1148]) + (J.N(dt_271) * 9d)));
return default(Val);
}
_ = J.Set(J.Get(a_272, N.pos, ref S[1151]), N.x, ref S[1152], x_282);
_ = J.Set(J.Get(a_272, N.pos, ref S[1154]), N.z, ref S[1155], z_283);
_ = J.Set(J.Get(a_272, N.pos, ref S[1157]), N.y, ref S[1158], gy_284);
{ Arr t86 = J.It(M_world.colliders_154); for (int it86 = 0; it86 < t86.n; it86++) { Val c_285 = t86.a[it86];
{ double r_286 = (J.Gn(c_285, N.r, ref S[1159]) + 0.5d);
double dx_287 = (J.Xn(J.Get(a_272, N.pos, ref S[1160]), ref S[1161]) - J.Xn(c_285, ref S[1162]));
double dz_288 = (J.Zn(J.Get(a_272, N.pos, ref S[1163]), ref S[1164]) - J.Zn(c_285, ref S[1165]));
double q_289 = ((dx_287 * dx_287) + (dz_288 * dz_288));
if ((((((q_289 < (r_286 * r_286)) && (q_289 > 0.0001d)) && (J.N(J.Get(c_285, N.top, ref S[1169])) > (J.Yn(J.Get(a_272, N.pos, ref S[1170]), ref S[1171]) + 0.6d))) && !(J.N(J.Get(c_285, N.bottom, ref S[1175])) > (J.Yn(J.Get(a_272, N.pos, ref S[1176]), ref S[1177]) + 2d))) && !J.T(J.Get(c_285, N.camOnly, ref S[1178])))) { double l_290 = Math.Sqrt(q_289);
_ = J.Set(J.Get(a_272, N.pos, ref S[1181]), N.x, ref S[1182], (J.Xn(c_285, ref S[1180]) + ((dx_287 / l_290) * r_286)));
_ = J.Set(J.Get(a_272, N.pos, ref S[1185]), N.z, ref S[1186], (J.Zn(c_285, ref S[1184]) + ((dz_288 / l_290) * r_286)));
}
} } }
return default(Val);
}
_ = J.Set(a_272, N.tauntT, ref S[1188], Lib.Max(0d, ((J.T(out double t89, J.Gn(a_272, N.tauntT, ref S[1187])) ? t89 : 0d) - J.N(dt_271))));
_ = J.Set(a_272, N.grabT, ref S[1190], Lib.Max(0d, ((J.T(out double t90, J.Gn(a_272, N.grabT, ref S[1189])) ? t90 : 0d) - J.N(dt_271))));
_ = J.Set(a_272, N.watch, ref S[1191], false);
if ((J.N(J.Get(a_272, N.hold, ref S[1193])) > 0d)) { _ = J.Set(a_272, N.hold, ref S[1195], (J.N(J.Get(a_272, N.hold, ref S[1194])) - J.N(dt_271)));
_ = J.Set(a_272, N.ran, ref S[1196], false);
return default(Val);
}
if ((((J.N(d_274) < 1.9d) && (Math.Abs((J.Yn(p_273, ref S[1200]) - J.Yn(J.Get(a_272, N.pos, ref S[1201]), ref S[1202]))) < 2.5d)) && J.T(J.Len(J.Get(a_272, N.bag, ref S[1203]))))) { _ = J.M(self, N.spill, ref S[1204], a_272, J.At(DROP_22, (J.Set(a_272, N.dn, ref S[1206], ((J.T(out double t91, J.Gn(a_272, N.dn, ref S[1205])) ? t91 : 0d) + 1d)) % J.Len(DROP_22))));
return default(Val);
}
if ((J.N(d_274) > 38d)) { _ = J.M(self, N.pop, ref S[1207], a_272, 12d);
return default(Val);
}
_ = J.Set(a_272, N.findT, ref S[1209], ((J.T(out double t92, J.Gn(a_272, N.findT, ref S[1208])) ? t92 : 0d) - J.N(dt_271)));
if (((J.Gn(a_272, N.findT, ref S[1211]) <= 0d) || ((J.T(J.Get(a_272, N.goal, ref S[1212])) && !J.Eq(J.Get(J.Get(a_272, N.goal, ref S[1213]), N.st, ref S[1214]), (Val)("wait"))) && !J.Eq(J.Get(J.Get(a_272, N.goal, ref S[1215]), N.st, ref S[1216]), (Val)("loose"))))) { _ = J.Set(a_272, N.findT, ref S[1217], 0.8d);
_ = J.Set(a_272, N.goal, ref S[1218], Val.Null);
double b_291 = 40d;
if ((J.Len(J.Get(a_272, N.bag, ref S[1220])) < BAG_20)) { { Arr t93 = J.It(J.Get(L_276, N.all, ref S[1221])); for (int it93 = 0; it93 < t93.n; it93++) { Val g_292 = t93.a[it93];
{ if (((J.Eq(J.Get(g_292, N.st, ref S[1222]), (Val)("wait")) || (J.Eq(J.Get(g_292, N.st, ref S[1223]), (Val)("loose")) && (J.N(J.Get(g_292, N.@out, ref S[1225])) > 1.5d))) && (Lib.Hypot((J.Xn(J.Get(g_292, N.pos, ref S[1232]), ref S[1233]) - J.Xn(p_273, ref S[1234])), (J.Zn(J.Get(g_292, N.pos, ref S[1235]), ref S[1236]) - J.Zn(p_273, ref S[1237]))) < 36d))) { double q_293 = Lib.Hypot((J.Xn(J.Get(g_292, N.pos, ref S[1238]), ref S[1239]) - J.Xn(J.Get(a_272, N.pos, ref S[1240]), ref S[1241])), (J.Zn(J.Get(g_292, N.pos, ref S[1242]), ref S[1243]) - J.Zn(J.Get(a_272, N.pos, ref S[1244]), ref S[1245])));
if ((q_293 < b_291)) { _ = (b_291 = q_293);
_ = J.Set(a_272, N.goal, ref S[1246], g_292);
}
}
} } }
}
}
Val g_278 = J.Get(a_272, N.goal, ref S[1247]);
Val run_279 = (J.T(out Val t94, g_278) ? t94 : (Val)((J.N(d_274) < 9d)));
_ = J.Set(a_272, N.ran, ref S[1248], !!J.T(run_279));
_ = J.M(a_272, N.play, ref S[1249], (J.T(run_279) ? "Running_A" : "Idle"), false, (J.T(run_279) ? 1.25d : 1d));
if (J.T(g_278)) { _ = step_277(8d, Lib.Atan2((J.Xn(J.Get(g_278, N.pos, ref S[1250]), ref S[1251]) - J.Xn(J.Get(a_272, N.pos, ref S[1252]), ref S[1253])), (J.Zn(J.Get(g_278, N.pos, ref S[1254]), ref S[1255]) - J.Zn(J.Get(a_272, N.pos, ref S[1256]), ref S[1257]))));
if (((Lib.Hypot((J.Xn(J.Get(g_278, N.pos, ref S[1266]), ref S[1267]) - J.Xn(J.Get(a_272, N.pos, ref S[1268]), ref S[1269])), (J.Zn(J.Get(g_278, N.pos, ref S[1270]), ref S[1271]) - J.Zn(J.Get(a_272, N.pos, ref S[1272]), ref S[1273]))) < 1.4d) && !J.T(J.Get(a_272, N.grabT, ref S[1274])))) { _ = J.Set(a_272, N.grabT, ref S[1275], 1.1d);
_ = J.Set(g_278, N.st, ref S[1276], "bag");
_ = J.Set(g_278, N.bag, ref S[1277], a_272);
_ = J.M(J.Get(a_272, N.bag, ref S[1278]), N.push, ref S[1279], g_278);
_ = J.Set(a_272, N.goal, ref S[1280], Val.Null);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
if ((!J.T(J.Get(a_272, N.tauntT, ref S[1281])) && !J.T(J.M(J.Get(G_275, N.ui, ref S[1282]), N.calling, ref S[1283])))) { _ = J.Set(a_272, N.tauntT, ref S[1284], 7d);
_ = J.M(self, N.call, ref S[1285], "moss", J.At(TAUNT_21, (J.Set(a_272, N.tn, ref S[1287], ((J.T(out double t95, J.Gn(a_272, N.tn, ref S[1286])) ? t95 : 0d) + 1d)) % J.Len(TAUNT_21))), 2.2d);
}
}
} else if ((J.N(d_274) < 9d)) { _ = step_277(6.6d, (Lib.Atan2((J.Xn(J.Get(a_272, N.pos, ref S[1288]), ref S[1289]) - J.Xn(p_273, ref S[1290])), (J.Zn(J.Get(a_272, N.pos, ref S[1291]), ref S[1292]) - J.Zn(p_273, ref S[1293]))) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1294])) * 1.7d)) * 0.8d)));
} else { _ = J.Set(a_272, N.yaw, ref S[1302], turn_15(J.Gn(a_272, N.yaw, ref S[1295]), Lib.Atan2((J.Xn(p_273, ref S[1296]) - J.Xn(J.Get(a_272, N.pos, ref S[1297]), ref S[1298])), (J.Zn(p_273, ref S[1299]) - J.Zn(J.Get(a_272, N.pos, ref S[1300]), ref S[1301]))), Lib.Min(1d, (J.N(dt_271) * 5d))));
}

return default(Val);
}
public static Val Kin_25_spill(Val self, Val a_294, Val line_295) { { Arr t96 = J.It(J.Get(a_294, N.bag, ref S[1303])); for (int it96 = 0; it96 < t96.n; it96++) { Val g_296 = t96.a[it96];
{ _ = J.Set(g_296, N.st, ref S[1304], "loose");
_ = J.Set(g_296, N.@out, ref S[1305], 0d);
_ = J.Set(g_296, N.hold, ref S[1306], 0.35d);
_ = J.Set(g_296, N.call, ref S[1307], 2.6d);
double k_297 = (Lib.Random() * 6.28d);
_ = J.M(J.Get(g_296, N.vel, ref S[1308]), N.set, ref S[1309], (Lib.Cos(k_297) * 5d), 8d, (Lib.Sin(k_297) * 5d));
} } }
_ = J.Set(J.Get(a_294, N.bag, ref S[1311]), N.length, ref S[1312], 0d);
_ = J.Set(a_294, N.hold, ref S[1313], 2.4d);
_ = J.Set(a_294, N.goal, ref S[1314], Val.Null);
_ = J.Set(a_294, N.rest, ref S[1315], Val.Null);
_ = J.M(a_294, N.play, ref S[1316], "Hit_A", true, 0.9d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(0.4d, 0.3d, 120d);
_ = M_fx.burst_22(J.M(J.M(v_14, N.copy, ref S[1317], J.Get(a_294, N.pos, ref S[1318])), N.setY, ref S[1319], (J.Yn(J.Get(a_294, N.pos, ref S[1320]), ref S[1321]) + 1.2d)), J.O(L19, 30d, 16767120d, 6d, 0.7d, 0.45d));
_ = J.M(self, N.call, ref S[1322], "moss", line_295, 2.6d);
return default(Val);
}
public static Val Kin_25_pop(Val self, Val a_298, Val far_299) { Val G_300 = J.Get(self, N.G, ref S[1323]);
Val pl_301 = J.Get(G_300, N.player, ref S[1324]);
Val p_302 = J.Get(pl_301, N.pos, ref S[1325]);
Val c_303 = J.Get(J.Get(G_300, N.glim, ref S[1326]), N.c, ref S[1327]);
{ double i_304 = 0d;
for (; (i_304 < 12d); i_304++) { { double x_306 = default(double);
double z_307 = default(double);
double y_308 = default(double);
double k_305 = (J.Gn(pl_301, N.yaw, ref S[1328]) + (((J.T((i_304 % 2d)) ? 1d : (-1d)) * Math.Ceiling((i_304 / 2d))) * 0.5d));
x_306 = (J.Xn(p_302, ref S[1329]) + (Lib.Sin(k_305) * J.N(far_299)));
z_307 = (J.Zn(p_302, ref S[1330]) + (Lib.Cos(k_305) * J.N(far_299)));
y_308 = M_world.groundAt_144(x_306, z_307, (J.Yn(p_302, ref S[1331]) + 3d));
if ((((Math.Abs((y_308 - J.Yn(p_302, ref S[1333]))) > 4d) || (Lib.Hypot((x_306 - J.Xn(c_303, ref S[1336])), (z_307 - J.Zn(c_303, ref S[1337]))) < 16d)) || J.T(J.M(M_world.colliders_154, N.some, ref S[1338], J.F1((_56, q_309) => (Val)(((Lib.Hypot((J.Xn(q_309, ref S[1342]) - x_306), (J.Zn(q_309, ref S[1343]) - z_307)) < (J.Gn(q_309, N.r, ref S[1344]) + 1d)) && (J.N(J.Get(q_309, N.top, ref S[1346])) > (y_308 + 0.6d))))))))) { continue;
}
_ = J.M(J.Get(a_298, N.pos, ref S[1347]), N.set, ref S[1348], x_306, y_308, z_307);
_ = J.Set(a_298, N.yaw, ref S[1351], Lib.Atan2((J.Xn(p_302, ref S[1349]) - x_306), (J.Zn(p_302, ref S[1350]) - z_307)));
_ = M_fx.burst_22(J.M(J.M(v_14, N.copy, ref S[1352], J.Get(a_298, N.pos, ref S[1353])), N.setY, ref S[1354], (y_308 + 0.4d)), J.O(L20, 26d, 8022666d, 6d, 0.6d, 0.6d, 4d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.Set(a_298, N.hold, ref S[1355], 0.5d);
_ = J.M(a_298, N.play, ref S[1356], "Jump_Land", true, 1.4d);
if (!J.T(J.Get(a_298, N.tauntT, ref S[1357]))) { _ = J.Set(a_298, N.tauntT, ref S[1358], 9d);
if ((J.Eq(J.Get(a_298, N.sum, ref S[1359]), default(Val)) && !J.T(J.M(J.Get(G_300, N.ui, ref S[1360]), N.calling, ref S[1361])))) { _ = J.M(self, N.call, ref S[1362], "moss", "Shortcut!", 2d);
}
}
return (Val)(true);
} } }
return (Val)(false);
}
public static Val Kin_25_sums(Val self, Val dt_310, Val a_311, Val p_312, Val d_313) { Val G_314 = J.Get(self, N.G, ref S[1363]);
Val L_315 = J.Get(G_314, N.glim, ref S[1364]);
Val S_316 = J.A(J.A(0.4d, "Stop! Hold still a second. You've got eighty-nine. I've got eleven.", 3.6d), J.A(4.2d, "Eighty-nine and eleven. That can't be right. Let me do that again.", 3.8d), J.A(8.2d, "Eighty-nine... and eleven...", 2.6d));
_ = J.Set(a_311, N.sum, ref S[1366], J.Add(J.Get(a_311, N.sum, ref S[1365]), dt_310));
_ = J.Set(a_311, N.ran, ref S[1367], false);
if (((J.N(d_313) > 9d) && !J.Gt(J.Get(a_311, N.popT, ref S[1370]), J.Get(self, N.t, ref S[1371])))) { _ = J.Set(a_311, N.popT, ref S[1373], J.Add(J.Get(self, N.t, ref S[1372]), (Val)(1.5d)));
_ = J.M(self, N.pop, ref S[1374], a_311, 4.5d);
}
_ = J.Set(a_311, N.watch, ref S[1375], true);
if (!(J.Gn(a_311, N.onceT, ref S[1377]) > 0d)) { _ = J.M(a_311, N.play, ref S[1378], "Idle");
}
Val q_317 = J.GetK(S_316, J.Get(a_311, N.said, ref S[1379]));
if ((J.T(q_317) && J.Gt(J.Get(a_311, N.sum, ref S[1381]), J.At(q_317, 0d)))) { _ = (J.N(J.Set(a_311, N.said, ref S[1383], J.N(J.Get(a_311, N.said, ref S[1382])) + 1d)) - 1d);
_ = J.M(self, N.call, ref S[1384], "moss", J.At(q_317, 1d), J.At(q_317, 2d));
_ = M_audio.sfx_20((Val)("talk"), default(Val));
}
if ((J.N(J.Get(a_311, N.sum, ref S[1386])) < 11.4d)) { return default(Val);
}
Val j_318 = J.Get(J.Get(self, N.props, ref S[1387]), N.dusk, ref S[1388]);
_ = J.M(J.Get(j_318, N.pos, ref S[1389]), N.copy, ref S[1390], J.Get(a_311, N.pos, ref S[1391]));
_ = J.Set(j_318, N.dead, ref S[1392], true);
_ = J.Set(a_311, N.with, ref S[1393], true);
_ = J.Set(a_311, N.wait, ref S[1394], 2.4d);
_ = J.M(a_311, N.play, ref S[1395], "Interact", true, 1.2d);
_ = J.Set(J.Get(J.Get(a_311, N.jar, ref S[1398]), N.glow, ref S[1399]), N.visible, ref S[1400], false);
_ = J.M(J.Get(J.Get(J.Get(J.Get(a_311, N.jar, ref S[1401]), N.glass, ref S[1402]), N.material, ref S[1403]), N.color, ref S[1404]), N.set, ref S[1405], 4868698d);
if (J.T(J.Len(J.Get(a_311, N.bag, ref S[1406])))) { { Arr t100 = J.It(J.Get(a_311, N.bag, ref S[1407])); for (int it100 = 0; it100 < t100.n; it100++) { Val g_319 = t100.a[it100];
{ _ = J.Set(g_319, N.st, ref S[1408], "loose");
_ = J.Set(g_319, N.hold, ref S[1409], 0.4d);
_ = J.Set(g_319, N.call, ref S[1410], 3d);
_ = J.Set(g_319, N.@out, ref S[1411], 0d);
_ = J.M(J.Get(g_319, N.vel, ref S[1412]), N.set, ref S[1413], ((Lib.Random() - 0.5d) * 8d), 8d, ((Lib.Random() - 0.5d) * 8d));
} } }
_ = J.Set(J.Get(a_311, N.bag, ref S[1415]), N.length, ref S[1416], 0d);
}
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_14, N.copy, ref S[1417], J.Get(a_311, N.pos, ref S[1418])), N.setY, ref S[1419], (J.Yn(J.Get(a_311, N.pos, ref S[1420]), ref S[1421]) + 1d)), J.O(L20, 40d, 16767120d, 5d, 0.9d, 0.45d, 3d));
_ = J.M(self, N.call, ref S[1422], "moss", "Take them. They're supposed to be together.", 3.4d);
_ = J.Set(self, N.crumbs, ref S[1423], J.A());
return default(Val);
}
public static Val Kin_25_night(Val self) { Val G_320 = J.Get(self, N.G, ref S[1424]);
Val H_321 = J.Get(G_320, N.hush, ref S[1425]);
if (!J.T((J.NN(out Val t102, H_321) ? J.Get(t102, N.night, ref S[1426]) : default(Val)))) { _ = J.Set(self, N.nt, ref S[1427], 0d);
return default(Val);
}
double i_322 = (J.T(out double t103, J.Gn(self, N.nt, ref S[1428])) ? t103 : 0d);
Val s_323 = J.At(SENT_23, i_322);
if ((!J.T(s_323) || J.Lt(J.Get(H_321, N.nightT, ref S[1430]), J.At(s_323, 0d)))) { return default(Val);
}
_ = J.Set(self, N.nt, ref S[1431], (i_322 + 1d));
if ((J.Eq(J.At(s_323, 1d), (Val)("sable")) || J.T((J.NN(out Val t104, J.Get(J.Get(G_320, N.state, ref S[1432]), N.villagers, ref S[1433])) ? J.GetK(t104, J.At(s_323, 1d)) : default(Val))))) { _ = J.M(self, N.call, ref S[1434], J.At(s_323, 1d), J.At(s_323, 2d), 3.2d);
}
return default(Val);
}
public static double turn_15(double a_26, double b_27, double k_28) => (a_26 + (Lib.Atan2(Lib.Sin((b_27 - a_26)), Lib.Cos((b_27 - a_26))) * k_28));
}
}
