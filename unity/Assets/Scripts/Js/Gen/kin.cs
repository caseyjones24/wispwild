// Written by unity/tools/translate from src/kin.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_kin {
static readonly Site[] S = new Site[904];
static readonly Lit L0 = new Lit(N.main, N.mist, N.gale, N.dusk);
static readonly Lit L1 = new Lit(N.a, N.to, N.T, N.hop, N.t, N.done);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L3 = new Lit(N.color);
static readonly Lit L4 = new Lit(N.gate, N.w, N.at, N.k);
static readonly Lit L5 = new Lit(N.rope, N.at, N.cut);
static readonly Lit L6 = new Lit(N.color, N.emissive);
static readonly Lit L7 = new Lit(N.color, N.side, N.emissive);
static readonly Lit L8 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L9 = new Lit(N.glass, N.glow);
static readonly Lit L10 = new Lit(N.vertexColors, N.transparent, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L12 = new Lit(N.html, N.act);
static readonly Lit L13 = new Lit(N.x, N.y, N.z);
static readonly Lit L14 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
public static Val v_14;
public static Val AFTER_16;
public static Val WHO_17;
public static Val SPOT_18;
public static double JAR_19;
public static Val SENT_20;
public static readonly Cls Actor_21 = new Cls("Actor");
public static readonly Cls Kin_22 = new Cls("Kin");
static Arr kept148;
static Arr kept149;
static Arr kept150;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_14 = default(Val); AFTER_16 = default(Val); WHO_17 = default(Val); SPOT_18 = default(Val); JAR_19 = default(double); SENT_20 = default(Val); }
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
v_14 = (Val)new Three.Vector3();
AFTER_16 = J.O(L0, "heart", "heart2", "heart4", "heart5");
WHO_17 = J.O(L0, "bram", "wren", "nell", "moss");
SPOT_18 = J.O(L0, J.A(5d, 6d), J.A((-30d), 18d), J.A(6d, 5d), J.A(5d, 6d));
JAR_19 = 5d;
SENT_20 = J.A(J.A(3.4d, "bram", "I've sent you my flame! Careful, it's hot!"), J.A(7d, "wren", "You can borrow mine! But I want it back!"), J.A(10.6d, "nell", "Louder!"), J.A(14.2d, "moss", "I sent seventy lights. I counted them, so I want all seventy back!"), J.A(17.8d, "sable", "You can do this! And there's soup when you get home!"));
Actor_21.Setup((Val)M_entities.Keeper_89);
Actor_21.ctor = (Fn)J.F4(Actor_21_ctor).o;
Actor_21.Method(N.play, J.F3(Actor_21_play));
Actor_21.Method(N.fly, J.F4(Actor_21_fly));
Actor_21.Method(N.stand, J.F1(Actor_21_stand));
Actor_21.Method(N.update, J.F2(Actor_21_update));
Kin_22.Setup(default(Val));
Kin_22.ctor = (Fn)J.F1(Kin_22_ctor).o;
Kin_22.Method(N.put, J.F2(Kin_22_put));
Kin_22.Method(N.seat, J.F0(Kin_22_seat));
Kin_22.Method(N.wheel, J.F0(Kin_22_wheel));
Kin_22.Method(N.tie, J.F0(Kin_22_tie));
Kin_22.Method(N.tray, J.F0(Kin_22_tray));
Kin_22.Method(N.kite, J.F0(Kin_22_kite));
Kin_22.Method(N.lamp, J.F2(Kin_22_lamp));
Kin_22.Method(N.hand, J.F0(Kin_22_hand));
Kin_22.Method(N.call, J.F3(Kin_22_call));
Kin_22.Method(N.once, J.F3(Kin_22_once));
Kin_22.Method(N.spot, J.F1(Kin_22_spot));
Kin_22.Method(N.settle, J.F1(Kin_22_settle));
Kin_22.Method(N.land, J.F1(Kin_22_land));
Kin_22.Method(N.leave, J.F1(Kin_22_leave));
Kin_22.Method(N.fireAt, J.F0(Kin_22_fireAt));
Kin_22.Method(N.waterAt, J.F0(Kin_22_waterAt));
Kin_22.Method(N.gust, J.F0(Kin_22_gust));
Kin_22.Method(N.targets, J.F0(Kin_22_targets));
Kin_22.Method(N.solidHit, J.F0(Kin_22_solidHit));
Kin_22.Method(N.interact, J.F1(Kin_22_interact));
Kin_22.Method(N.update, J.F1(Kin_22_update));
Kin_22.Method(N.main, J.F3(Kin_22_main));
Kin_22.Method(N.mist, J.F3(Kin_22_mist));
Kin_22.Method(N.gale, J.F3(Kin_22_gale));
Kin_22.Method(N.dusk, J.F3(Kin_22_dusk));
Kin_22.Method(N.night, J.F0(Kin_22_night));
return default(Val);
}
public static Val Actor_21_ctor(Val self, Val id_26, Val pos_27, Val scene_28, Val lv_29) { _ = M_entities.Keeper_89_ctor(self, ("v-" + J.S(id_26)), pos_27, scene_28);
_ = J.M(M_world.colliders_153, N.pop, ref S[0]);
_ = J.Set(self, N.id, ref S[1], id_26);
_ = J.Set(self, N.lv, ref S[2], lv_29);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[5]), N.userData, ref S[6]), N.level, ref S[7], lv_29);
_ = J.Set(self, N.acts, ref S[8], (Val)J.O0());
_ = J.Set(self, N.now, ref S[10], J.Get(self, N.idle, ref S[9]));
_ = J.Set(self, N.yaw, ref S[14], J.Y(J.Get(J.Get(self, N.model, ref S[11]), N.rotation, ref S[12]), ref S[13]));
_ = J.Set(self, N.watch, ref S[15], true);
_ = J.Set(self, N.move, ref S[16], Val.Null);
return default(Val);
}
public static Val Actor_21_play(Val self, Val name_30, Val once_31, Val p2_2) { Val speed_32 = J.Def(p2_2) ? p2_2 : (Val)(1d);
Val c_33 = J.M(M_cast.animations_24(), N.find, ref S[17], J.F1((_3, a_35) => (Val)(J.Eq(J.Get(a_35, N.name, ref S[18]), name_30))));
if (!J.T(c_33)) { return default(Val);
}
Val a_34 = (J.T(out Val t3, J.GetK(J.Tmp(out Val t2, J.Get(self, N.acts, ref S[19])), name_30)) ? t3 : (Val)J.SetK(t2, name_30, J.M(J.Get(self, N.mixer, ref S[20]), N.clipAction, ref S[21], c_33)));
if ((J.Eq(a_34, J.Get(self, N.now, ref S[22])) && !J.T(once_31))) { _ = J.Set(a_34, N.timeScale, ref S[23], speed_32);
return default(Val);
}
_ = J.M(J.M(a_34, N.reset, ref S[24]), N.setLoop, ref S[25], (J.T(once_31) ? Three.LoopOnce : Three.LoopRepeat), (J.T(once_31) ? 1d : double.PositiveInfinity));
_ = J.Set(a_34, N.clampWhenFinished, ref S[26], true);
_ = J.Set(a_34, N.timeScale, ref S[27], speed_32);
_ = J.M(a_34, N.play, ref S[28]);
if ((J.T(J.Get(self, N.now, ref S[29])) && !J.Eq(J.Get(self, N.now, ref S[30]), a_34))) { _ = J.M(a_34, N.crossFadeFrom, ref S[31], J.Get(self, N.now, ref S[32]), 0.18d, false);
}
_ = J.Set(self, N.now, ref S[33], a_34);
_ = J.Set(self, N.onceT, ref S[35], (J.T(once_31) ? (J.Gn(c_33, N.duration, ref S[34]) / J.N(speed_32)) : 0d));
return default(Val);
}
public static Val Actor_21_fly(Val self, Val to_36, Val T_37, Val hop_38, Val done_39) { _ = J.Set(self, N.move, ref S[39], J.O(L1, J.M(J.Get(self, N.pos, ref S[36]), N.clone, ref S[37]), J.M(to_36, N.clone, ref S[38]), T_37, hop_38, 0d, done_39));
_ = J.Set(self, N.watch, ref S[40], false);
_ = J.M(self, N.play, ref S[41], "Jump_Idle");
return default(Val);
}
public static Val Actor_21_stand(Val self, Val pos_40) { if (J.T(pos_40)) { _ = J.M(J.Get(self, N.pos, ref S[42]), N.copy, ref S[43], pos_40);
}
_ = J.Set(self, N.move, ref S[44], Val.Null);
_ = J.Set(self, N.watch, ref S[45], true);
_ = J.M(self, N.play, ref S[46], "Idle");
if (!J.T(J.Get(self, N.col, ref S[47]))) { _ = J.M(M_world.colliders_153, N.push, ref S[48], J.Set(self, N.col, ref S[57], J.O(L2, J.X(J.Get(self, N.pos, ref S[49]), ref S[50]), J.Z(J.Get(self, N.pos, ref S[51]), ref S[52]), 0.6d, (J.Yn(J.Get(self, N.pos, ref S[53]), ref S[54]) + 2d), (J.Yn(J.Get(self, N.pos, ref S[55]), ref S[56]) - 1d))));
}
return default(Val);
}
public static Val Actor_21_update(Val self, Val dt_41, Val G_42) { Val p_43 = J.Get(J.Get(G_42, N.player, ref S[58]), N.pos, ref S[59]);
Val m_44 = J.Get(self, N.move, ref S[60]);
if (J.T(m_44)) { _ = J.Set(m_44, N.t, ref S[63], Lib.Min(1d, J.N(J.Add(J.Get(m_44, N.t, ref S[61]), (Val)((J.N(dt_41) / J.N(J.Get(m_44, N.T, ref S[62]))))))));
Val k_45 = J.Get(m_44, N.t, ref S[64]);
double e_46 = ((J.N(k_45) * (2d - (J.N(k_45) * 0.6d))) / 1.4d);
_ = J.M(J.Get(self, N.pos, ref S[65]), N.lerpVectors, ref S[66], J.Get(m_44, N.a, ref S[67]), J.Get(m_44, N.to, ref S[68]), e_46);
_ = J.Set(J.Get(self, N.pos, ref S[77]), N.y, ref S[78], ((J.Yn(J.Get(m_44, N.a, ref S[70]), ref S[71]) + ((J.Yn(J.Get(m_44, N.to, ref S[72]), ref S[73]) - J.Yn(J.Get(m_44, N.a, ref S[74]), ref S[75])) * Math.Pow(J.N(k_45), 1.15d))) + (Lib.Sin((J.N(k_45) * Math.PI)) * J.N(J.Get(m_44, N.hop, ref S[76])))));
_ = J.Set(self, N.yaw, ref S[87], (Lib.Atan2((J.Xn(J.Get(m_44, N.to, ref S[79]), ref S[80]) - J.Xn(J.Get(m_44, N.a, ref S[81]), ref S[82])), (J.Zn(J.Get(m_44, N.to, ref S[83]), ref S[84]) - J.Zn(J.Get(m_44, N.a, ref S[85]), ref S[86]))) + (Lib.Sin((J.N(k_45) * 14d)) * 0.25d)));
if (J.Eq(k_45, (Val)(1d))) { _ = J.Set(self, N.move, ref S[88], Val.Null);
if (J.NN(out Val t5, J.Get(m_44, N.done, ref S[89]))) { _ = J.CS(t5, m_44); }
}
} else if ((J.T(J.Get(self, N.watch, ref S[90])) && (Lib.Hypot((J.Xn(p_43, ref S[97]) - J.Xn(J.Get(self, N.pos, ref S[98]), ref S[99])), (J.Zn(p_43, ref S[100]) - J.Zn(J.Get(self, N.pos, ref S[101]), ref S[102]))) < 14d))) { _ = J.Set(self, N.yaw, ref S[110], turn_15(J.Gn(self, N.yaw, ref S[103]), Lib.Atan2((J.Xn(p_43, ref S[104]) - J.Xn(J.Get(self, N.pos, ref S[105]), ref S[106])), (J.Zn(p_43, ref S[107]) - J.Zn(J.Get(self, N.pos, ref S[108]), ref S[109]))), Lib.Min(1d, (J.N(dt_41) * 4d))));
}

if (((J.Gn(self, N.onceT, ref S[112]) > 0d) && (J.Set(self, N.onceT, ref S[116], (J.Gn(self, N.onceT, ref S[115]) - J.N(dt_41))) <= 0d))) { _ = J.M(self, N.play, ref S[117], (J.T(out Val t6, J.Get(self, N.rest, ref S[118])) ? t6 : (Val)("Idle")));
}
_ = J.M(J.Get(J.Get(self, N.model, ref S[119]), N.position, ref S[120]), N.copy, ref S[121], J.Get(self, N.pos, ref S[122]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[123]), N.rotation, ref S[124]), N.set, ref S[125], 0d, J.Get(self, N.yaw, ref S[126]), (J.T(m_44) ? (Lib.Sin((J.N(J.Get(m_44, N.t, ref S[127])) * 14d)) * 0.12d) : 0d));
_ = J.M(J.Get(self, N.mixer, ref S[128]), N.update, ref S[129], dt_41);
_ = J.Set(J.Tmp(out Val t7, J.Get(self, N.person, ref S[130])), N.joy, ref S[134], (J.Gn(t7, N.joy, ref S[131]) + ((0.6d - J.Gn(J.Get(self, N.person, ref S[132]), N.joy, ref S[133])) * Lib.Min(1d, (J.N(dt_41) * 2d)))));
_ = J.M(J.Get(self, N.person, ref S[135]), N.update, ref S[136], dt_41, ((J.T(m_44) || J.T(J.Get(self, N.ran, ref S[137]))) ? 7d : 0d), (J.T(m_44) ? (-3d) : 0d));
return default(Val);
}
public static Val Kin_22_ctor(Val self, Val G_47) { Val S_48 = default(Val);
_ = J.Set(self, N.G, ref S[138], G_47);
_ = J.Set(self, N.t, ref S[139], 0d);
_ = J.Set(self, N.said, ref S[140], (Val)J.O0());
_ = J.Set(self, N.a, ref S[141], (Val)J.O0());
_ = J.Set(self, N.crumbs, ref S[142], J.A());
S_48 = J.Get(G_47, N.state, ref S[143]);
_ = J.Set(self, N.wood, ref S[144], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 8017462d))));
_ = J.Set(self, N.rope, ref S[145], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 13150312d))));
_ = J.Set(self, N.brass, ref S[146], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 13145660d))));
Val make_49(string lv_50, Val pos_51) { Val id_52 = J.GetK(WHO_17, lv_50);
if (J.T((J.NN(out Val t8, J.Get(S_48, N.villagers, ref S[147])) ? J.GetK(t8, id_52) : default(Val)))) { return Val.Null;
}
Val a_53 = J.SetK(J.Get(self, N.a, ref S[150]), lv_50, J.New((Val)Actor_21, id_52, pos_51, J.Get(G_47, N.scene, ref S[149]), lv_50));
if (J.T(J.GetK(S_48, J.GetK(AFTER_16, lv_50)))) { _ = J.M(self, N.settle, ref S[151], a_53);
}
return a_53;
}
_ = J.Set(self, N.props, ref S[157], J.O(L0, J.M(self, N.seat, ref S[152]), J.M(self, N.wheel, ref S[153]), J.M(self, N.tie, ref S[154]), J.Get(J.Get(G_47, N.home, ref S[155]), N.jar, ref S[156])));
{ Val T_54 = J.Get(J.Get(G_47, N.hot, ref S[158]), N.T, ref S[159]);
Val a_55 = make_49("main", (Val)new Three.Vector3((J.Xn(T_54, ref S[160]) + 2.5d), J.Get(J.Get(G_47, N.hot, ref S[161]), N.top, ref S[162]), (J.Zn(T_54, ref S[163]) + 0.5d)));
if ((J.T(a_55) && !J.T(J.Get(a_55, N.free, ref S[164])))) { _ = J.Set(a_55, N.rest, ref S[165], "Sit_Floor_Idle");
_ = J.M(a_55, N.play, ref S[166], "Sit_Floor_Idle");
_ = J.Set(a_55, N.watch, ref S[167], false);
_ = J.Set(a_55, N.yaw, ref S[168], Lib.Atan2((-2.5d), 0.6d));
}
}
{ Val c_56 = J.Get(J.Get(G_47, N.surf, ref S[169]), N.cis, ref S[170]);
Val w_57 = J.Get(J.Get(J.Get(self, N.props, ref S[171]), N.mist, ref S[172]), N.at, ref S[173]);
double l_58 = Lib.Hypot((J.Xn(w_57, ref S[174]) - J.Xn(c_56, ref S[175])), (J.Zn(w_57, ref S[176]) - J.Zn(c_56, ref S[177])));
Val a_59 = make_49("mist", (Val)new Three.Vector3((J.Xn(c_56, ref S[178]) + (((J.Xn(w_57, ref S[179]) - J.Xn(c_56, ref S[180])) / l_58) * 5.3d)), J.Y(c_56, ref S[181]), (J.Zn(c_56, ref S[182]) + (((J.Zn(w_57, ref S[183]) - J.Zn(c_56, ref S[184])) / l_58) * 5.3d))));
if (J.T(a_59)) { _ = J.Set(a_59, N.tray, ref S[186], J.M(self, N.tray, ref S[185]));
_ = J.Set(J.Get(a_59, N.tray, ref S[188]), N.visible, ref S[189], false);
}
}
{ Val q_60 = J.Get(J.Get(J.Get(self, N.props, ref S[190]), N.gale, ref S[191]), N.at, ref S[192]);
Val a_61 = make_49("gale", (Val)new Three.Vector3((J.Xn(q_60, ref S[193]) - 1.6d), J.Y(q_60, ref S[194]), (J.Zn(q_60, ref S[195]) - 1d)));
if (J.T(a_61)) { _ = J.Set(a_61, N.kite, ref S[197], J.M(self, N.kite, ref S[196]));
_ = J.Set(J.Get(a_61, N.kite, ref S[199]), N.visible, ref S[200], false);
}
}
{ Val j_62 = J.Get(J.Get(G_47, N.home, ref S[201]), N.jar, ref S[202]);
Val a_63 = make_49("dusk", J.M(J.Get(j_62, N.pos, ref S[203]), N.clone, ref S[204]));
if (J.T(a_63)) { _ = J.M(self, N.lamp, ref S[205], a_63, !J.T(J.Get(a_63, N.free, ref S[206])));
if (J.T(J.Get(a_63, N.free, ref S[207]))) { _ = J.Set(j_62, N.dead, ref S[208], true);
} else { _ = J.Set(a_63, N.rest, ref S[209], "Sit_Floor_Idle");
_ = J.M(a_63, N.play, ref S[210], "Sit_Floor_Idle");
_ = J.Set(a_63, N.watch, ref S[211], false);
}
} else { _ = J.Set(j_62, N.dead, ref S[212], true);
}
}
_ = J.M(self, N.hand, ref S[213]);
return default(Val);
}
public static Val Kin_22_put(Val self, Val m_64, Val lv_65) { _ = J.M(m_64, N.traverse, ref S[214], J.F1((_10, o_66) => { if (J.T(J.Get(o_66, N.isMesh, ref S[215]))) { _ = J.Set(o_66, N.castShadow, ref S[217], J.Set(o_66, N.receiveShadow, ref S[216], true));
}
return default(Val);
}));
_ = J.Set(J.Get(m_64, N.userData, ref S[219]), N.level, ref S[220], lv_65);
_ = J.M(J.Get(J.Get(self, N.G, ref S[221]), N.scene, ref S[222]), N.add, ref S[223], m_64);
return m_64;
}
public static Val Kin_22_seat(Val self) { Val H_67 = J.Get(J.Get(self, N.G, ref S[224]), N.hot, ref S[225]);
Val g_68 = (Val)new Three.Group();
Val rug_69 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.15d, 1.2d, 0.09d, 20d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 10111546d))));
_ = J.Set(J.Get(rug_69, N.position, ref S[227]), N.y, ref S[228], 0.04d);
_ = J.M(g_68, N.add, ref S[229], rug_69);
_ = J.M(J.Get(g_68, N.position, ref S[230]), N.set, ref S[231], (J.Xn(J.Get(H_67, N.T, ref S[232]), ref S[233]) + 2.5d), J.Get(H_67, N.top, ref S[234]), (J.Zn(J.Get(H_67, N.T, ref S[235]), ref S[236]) + 0.5d));
_ = J.Set(J.Get(g_68, N.rotation, ref S[238]), N.y, ref S[239], 2.4d);
Val pot_70 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.3d, 14d, 10d), J.Get(self, N.brass, ref S[240]));
_ = J.Set(J.Get(pot_70, N.scale, ref S[242]), N.y, ref S[243], 0.85d);
_ = J.M(J.Get(pot_70, N.position, ref S[244]), N.set, ref S[245], (-1.5d), 0.26d, 0.5d);
_ = J.M(g_68, N.add, ref S[246], pot_70);
Val sp_71 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.08d, 0.36d, 7d), J.Get(self, N.brass, ref S[247]));
_ = J.Set(J.Get(sp_71, N.rotation, ref S[249]), N.z, ref S[250], (-0.9d));
_ = J.M(J.Get(sp_71, N.position, ref S[251]), N.set, ref S[252], (-1.2d), 0.34d, 0.5d);
_ = J.M(g_68, N.add, ref S[253], sp_71);
Val h_72 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.2d, 0.03d, 6d, 14d, Math.PI), J.Get(self, N.wood, ref S[254]));
_ = J.M(J.Get(h_72, N.position, ref S[255]), N.set, ref S[256], (-1.5d), 0.48d, 0.5d);
_ = J.M(g_68, N.add, ref S[257], h_72);
{ double i_73 = 0d;
for (; (i_73 < 7d); i_73++) { { Val s_74 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.07d, 1d, 6d), J.Get(self, N.wood, ref S[258]));
_ = J.M(J.Get(s_74, N.rotation, ref S[259]), N.set, ref S[260], (Math.PI / 2d), 0d, (0.3d + ((i_73 % 3d) * 0.12d)));
_ = J.M(J.Get(s_74, N.position, ref S[261]), N.set, ref S[262], ((-0.6d) + ((i_73 % 4d) * 0.15d)), (0.08d + (Math.Floor((i_73 / 4d)) * 0.13d)), (-1.7d));
_ = J.M(g_68, N.add, ref S[263], s_74);
} } }
return J.M(self, N.put, ref S[264], g_68, "main");
}
public static Val Kin_22_wheel(Val self) { Val W_75 = J.Get(J.Get(self, N.G, ref S[265]), N.surf, ref S[266]);
Val q_76 = J.M(W_75, N.pt, ref S[267], J.Get(W_75, N.down, ref S[268]), 2.2d, (Val)new Three.Vector3());
Val d_77 = J.M(W_75, N.dir, ref S[269], J.Get(W_75, N.down, ref S[270]), 2.2d, (Val)new Three.Vector3());
double h_78 = Lib.Hypot(J.Xn(d_77, ref S[271]), J.Zn(d_77, ref S[272]));
Val g_79 = (Val)new Three.Group();
_ = J.M(J.Get(g_79, N.position, ref S[273]), N.copy, ref S[274], q_76);
_ = J.Set(J.Get(g_79, N.rotation, ref S[278]), N.y, ref S[279], Lib.Atan2((J.Xn(d_77, ref S[276]) / h_78), (J.Zn(d_77, ref S[277]) / h_78)));
Val gate_80 = (Val)new Three.Group();
{ double i_84 = (-2d);
for (; (i_84 <= 2d); i_84++) { { Val m_85 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.62d, 1.7d, 0.16d), J.Get(self, N.wood, ref S[280]));
_ = J.M(J.Get(m_85, N.position, ref S[281]), N.set, ref S[282], (i_84 * 0.66d), 0.75d, 0d);
_ = J.M(gate_80, N.add, ref S[283], m_85);
} } }
{ Arr t18 = (kept148 ??= J.It(J.A(0.35d, 1.2d))); for (int it18 = 0; it18 < t18.n; it18++) { Val y_86 = t18.a[it18];
{ Val m_87 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(3.3d, 0.16d, 0.24d), J.Get(self, N.brass, ref S[284]));
_ = J.Set(J.Get(m_87, N.position, ref S[286]), N.y, ref S[287], y_86);
_ = J.M(gate_80, N.add, ref S[288], m_87);
} } }
_ = J.M(g_79, N.add, ref S[289], gate_80);
{ Arr t20 = (kept149 ??= J.It(J.A((-1d), 1d))); for (int it20 = 0; it20 < t20.n; it20++) { Val s_88 = t20.a[it20];
{ Val m_89 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.32d, 4.2d, 0.4d), J.Get(self, N.wood, ref S[290]));
_ = J.M(J.Get(m_89, N.position, ref S[291]), N.set, ref S[292], (J.N(s_88) * 1.95d), 1.2d, 0d);
_ = J.M(g_79, N.add, ref S[293], m_89);
} } }
Val bar_81 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(4.4d, 0.3d, 0.44d), J.Get(self, N.wood, ref S[294]));
_ = J.Set(J.Get(bar_81, N.position, ref S[296]), N.y, ref S[297], 3.3d);
_ = J.M(g_79, N.add, ref S[298], bar_81);
Val w_82 = (Val)new Three.Group();
_ = J.M(w_82, N.add, ref S[299], (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.62d, 0.09d, 8d, 22d), J.Get(self, N.brass, ref S[300])));
{ double i_90 = 0d;
for (; (i_90 < 3d); i_90++) { { Val s_91 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.045d, 0.045d, 1.2d, 6d), J.Get(self, N.brass, ref S[301]));
_ = J.Set(J.Get(s_91, N.rotation, ref S[303]), N.z, ref S[304], ((i_90 * Math.PI) / 3d));
_ = J.M(w_82, N.add, ref S[305], s_91);
} } }
_ = J.M(J.Get(w_82, N.position, ref S[306]), N.set, ref S[307], 1.95d, 1.5d, (-0.4d));
_ = J.M(g_79, N.add, ref S[308], w_82);
_ = J.M(self, N.put, ref S[309], g_79, "mist");
if (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[310]), N.state, ref S[311]), N.heart2, ref S[312]))) { _ = J.Set(J.Get(gate_80, N.position, ref S[314]), N.y, ref S[315], 2.6d);
}
Val at_83 = J.M(J.M((Val)new Three.Vector3(1.95d, 0d, (-0.4d)), N.applyAxisAngle, ref S[316], (Val)new Three.Vector3(0d, 1d, 0d), J.Y(J.Get(g_79, N.rotation, ref S[317]), ref S[318])), N.add, ref S[319], q_76);
return J.O(L4, gate_80, w_82, at_83, 0d);
}
public static Val Kin_22_tie(Val self) { Val B_92 = J.Get(J.Get(J.Get(self, N.G, ref S[320]), N.peal, ref S[321]), N.at, ref S[322]);
Val q_93 = M_world.P_146((Val)("gc3"), (-3.4d), (-3.2d), 0d);
Val g_94 = (Val)new Three.Group();
Val post_95 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.2d, 0.3d, 2.2d, 8d), J.Get(self, N.wood, ref S[323]));
_ = J.Set(J.Tmp(out Val t24, J.M(J.Get(post_95, N.position, ref S[324]), N.copy, ref S[325], q_93)), N.y, ref S[327], (J.Yn(t24, ref S[326]) + 1d));
_ = J.Set(J.Get(post_95, N.rotation, ref S[329]), N.z, ref S[330], 0.12d);
_ = J.M(g_94, N.add, ref S[331], post_95);
{ double i_101 = 0d;
for (; (i_101 < 4d); i_101++) { { Val m_102 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.3d, 0.07d, 6d, 14d), J.Get(self, N.rope, ref S[332]));
_ = J.Set(J.Get(m_102, N.rotation, ref S[334]), N.x, ref S[335], (Math.PI / 2d));
_ = J.M(J.Get(m_102, N.position, ref S[336]), N.set, ref S[337], J.X(q_93, ref S[338]), ((J.Yn(q_93, ref S[339]) + 1.3d) + (i_101 * 0.13d)), J.Z(q_93, ref S[340]));
_ = J.M(g_94, N.add, ref S[341], m_102);
} } }
_ = J.M(self, N.put, ref S[342], g_94, "gale");
Val a_96 = (Val)new Three.Vector3(J.X(q_93, ref S[343]), (J.Yn(q_93, ref S[344]) + 1.6d), J.Z(q_93, ref S[345]));
Val b_97 = (Val)new Three.Vector3(J.X(B_92, ref S[346]), (J.Yn(B_92, ref S[347]) - 1.5d), J.Z(B_92, ref S[348]));
Val pts_98 = J.A();
{ double i_103 = 0d;
for (; (i_103 <= 20d); i_103++) { { double k_104 = (i_103 / 20d);
Val o_105 = J.M(J.M(a_96, N.clone, ref S[349]), N.lerp, ref S[350], b_97, k_104);
_ = J.Set(o_105, N.y, ref S[352], (J.Yn(o_105, ref S[351]) - (Lib.Sin((k_104 * Math.PI)) * 3.5d)));
_ = J.M(pts_98, N.push, ref S[353], o_105);
} } }
Val r_99 = (Val)new Three.Mesh((Val)new Three.TubeGeometry((Val)new Three.CatmullRomCurve3(pts_98), 50d, 0.13d, 6d), J.Get(self, N.rope, ref S[354]));
_ = J.Set(J.Get(r_99, N.userData, ref S[356]), N.crisp, ref S[357], true);
Val o_100 = (Val)new Three.Group();
_ = J.M(J.Get(o_100, N.position, ref S[358]), N.copy, ref S[359], b_97);
_ = J.M(J.M(J.Get(r_99, N.position, ref S[360]), N.copy, ref S[361], b_97), N.negate, ref S[362]);
_ = J.M(o_100, N.add, ref S[363], r_99);
_ = J.M(self, N.put, ref S[364], o_100, "gale");
_ = J.Set(o_100, N.visible, ref S[368], !J.T(J.Get(J.Get(J.Get(self, N.G, ref S[365]), N.state, ref S[366]), N.heart4, ref S[367])));
return J.O(L5, o_100, q_93, !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[369]), N.state, ref S[370]), N.heart4, ref S[371])));
}
public static Val Kin_22_tray(Val self) { Val g_106 = (Val)new Three.Group();
Val m_107 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.95d, 0.8d, 0.09d, 26d), (Val)new Three.MeshLambertMaterial(J.O(L6, 14212324d, 2764342d)));
_ = J.M(g_106, N.add, ref S[372], m_107);
Val r_108 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.94d, 0.06d, 6d, 28d), J.Get(self, N.brass, ref S[373]));
_ = J.Set(J.Get(r_108, N.rotation, ref S[375]), N.x, ref S[376], (Math.PI / 2d));
_ = J.Set(J.Get(r_108, N.position, ref S[378]), N.y, ref S[379], 0.05d);
_ = J.M(g_106, N.add, ref S[380], r_108);
return J.M(self, N.put, ref S[381], g_106, "mist");
}
public static Val Kin_22_kite(Val self) { Val g_109 = (Val)new Three.Group();
Val geo_110 = (Val)new Three.BufferGeometry();
_ = J.M(geo_110, N.setAttribute, ref S[382], "position", (Val)new Three.Float32BufferAttribute(J.A(0d, 0d, 1.9d, (-1.7d), (-0.25d), 0d, 0d, 0.35d, 0d, 0d, 0d, 1.9d, 0d, 0.35d, 0d, 1.7d, (-0.25d), 0d, (-1.7d), (-0.25d), 0d, 0d, 0d, (-1.5d), 0d, 0.35d, 0d, 0d, 0.35d, 0d, 0d, 0d, (-1.5d), 1.7d, (-0.25d), 0d), 3d));
_ = J.M(geo_110, N.computeVertexNormals, ref S[383]);
Val m_111 = (Val)new Three.Mesh(geo_110, (Val)new Three.MeshLambertMaterial(J.O(L7, 14178362d, Three.DoubleSide, 3805704d)));
_ = J.Set(J.Get(m_111, N.position, ref S[385]), N.y, ref S[386], 3.6d);
_ = J.Set(J.Get(m_111, N.userData, ref S[388]), N.crisp, ref S[389], true);
_ = J.M(g_109, N.add, ref S[390], m_111);
{ Arr t32 = (kept150 ??= J.It(J.A((-1d), 1d))); for (int it32 = 0; it32 < t32.n; it32++) { Val s_112 = t32.a[it32];
{ Val l_113 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.02d, 0.02d, 2.1d, 4d), J.Get(self, N.rope, ref S[391]));
_ = J.M(J.Get(l_113, N.position, ref S[392]), N.set, ref S[393], (J.N(s_112) * 0.3d), 2.6d, 0d);
_ = J.Set(J.Get(l_113, N.rotation, ref S[395]), N.z, ref S[396], ((-J.N(s_112)) * 0.12d));
_ = J.M(g_109, N.add, ref S[397], l_113);
} } }
return J.M(self, N.put, ref S[398], g_109, "gale");
}
public static Val Kin_22_lamp(Val self, Val a_114, Val full_115) { Val g_116 = (Val)new Three.Group();
Val glass_117 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.17d, 0.17d, 0.34d, 12d), (Val)new Three.MeshBasicMaterial(J.O(L8, (J.T(full_115) ? 16767120d : 4868698d), true, 0.75d)));
Val cap_118 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.19d, 0.19d, 0.07d, 12d), J.Get(self, N.brass, ref S[399]));
Val glow_119 = M_fx.glowSprite_24((Val)(16758880d), (J.T(full_115) ? 2.6d : 0.01d), 0.7d);
_ = J.Set(J.Get(cap_118, N.position, ref S[401]), N.y, ref S[402], 0.2d);
_ = J.M(g_116, N.add, ref S[403], glass_117, cap_118, glow_119);
_ = J.Set(J.Get(g_116, N.position, ref S[405]), N.y, ref S[406], (-0.25d));
_ = J.M(J.Get(J.Get(J.Get(a_114, N.person, ref S[407]), N.b, ref S[408]), N.handslotr, ref S[409]), N.add, ref S[410], g_116);
_ = J.Set(a_114, N.jar, ref S[411], J.O(L9, glass_117, glow_119));
return default(Val);
}
public static Val Kin_22_hand(Val self) { Val c_120 = default(Val);
double ox_121 = default(double);
double oz_122 = default(double);
double rot_123 = default(double);
Val L_124 = default(Val);
double N_127 = default(double);
double st_128 = default(double);
Val pos_129 = default(Val);
Val col_130 = default(Val);
Val id_132 = default(Val);
c_120 = M_world.P_146((Val)("mist"), 0d, 0d, 0d);
ox_121 = (J.Xn(c_120, ref S[412]) - 5d);
oz_122 = (J.Zn(c_120, ref S[413]) + 13.5d);
rot_123 = 2.7d;
L_124 = J.A();
double cap_125(double x_136, double y_137, double ax_138, double ay_139, double bx_140, double by_141, double r_142) { double dx_143 = (bx_140 - ax_138);
double dy_144 = (by_141 - ay_139);
double k_145 = Lib.Max(0d, Lib.Min(1d, ((((x_136 - ax_138) * dx_143) + ((y_137 - ay_139) * dy_144)) / ((dx_143 * dx_143) + (dy_144 * dy_144)))));
return (Lib.Hypot(((x_136 - ax_138) - (dx_143 * k_145)), ((y_137 - ay_139) - (dy_144 * k_145))) - (r_142 * (1d - (k_145 * 0.22d))));
}
double sd_126(double x_146, double y_147) => Lib.Min(Lib.Min(Lib.Min(Lib.Min(Lib.Min(Lib.Min(cap_125(x_146, y_147, (-0.7d), (-1.2d), 0.7d, (-1d), 2.1d), cap_125(x_146, y_147, (-0.8d), 0d, 0.9d, 0.2d, 1.9d)), cap_125(x_146, y_147, (-2d), 1.4d, (-2.9d), 5.2d, 0.62d)), cap_125(x_146, y_147, (-0.7d), 1.8d, (-0.95d), 6.5d, 0.68d)), cap_125(x_146, y_147, 0.75d, 1.8d, 1.05d, 6.3d, 0.66d)), cap_125(x_146, y_147, 2d, 1d, 2.9d, 4.7d, 0.56d)), cap_125(x_146, y_147, (-1.8d), (-1.6d), (-4.7d), 0.9d, 0.72d));
N_127 = 72d;
st_128 = 0.21d;
pos_129 = J.A();
col_130 = J.A();
Val idx_131 = J.A();
id_132 = Lib.New_Map();
Val at_133(double i_148, double j_149) { double key_150 = ((i_148 * 1000d) + j_149);
if (J.T(J.M(id_132, N.has, ref S[414], key_150))) { return J.M(id_132, N.get, ref S[415], key_150);
}
double x_151 = ((i_148 - (N_127 / 2d)) * st_128);
double y_152 = ((j_149 - (N_127 / 2d)) * st_128);
double d_153 = sd_126(x_151, (y_152 - 0.6d));
double wx_154 = ((ox_121 + (x_151 * Lib.Cos(rot_123))) - (y_152 * Lib.Sin(rot_123)));
double wz_155 = ((oz_122 + (x_151 * Lib.Sin(rot_123))) + (y_152 * Lib.Cos(rot_123)));
_ = J.M(pos_129, N.push, ref S[416], wx_154, ((M_world.groundAt_143(wx_154, wz_155, (J.Yn(c_120, ref S[417]) + 6d)) + 0.07d) + Lib.Max(0d, (0.16d - (Math.Abs((d_153 - 0.2d)) * 0.5d)))), wz_155);
bool dark_156 = (d_153 < 0d);
_ = J.M(col_130, N.push, ref S[418], (dark_156 ? 0.05d : 0.2d), (dark_156 ? 0.05d : 0.19d), (dark_156 ? 0.07d : 0.22d), (dark_156 ? Lib.Min(0.8d, ((-d_153) * 2.2d)) : Lib.Max(0d, (0.45d - (d_153 * 1.2d)))));
_ = J.M(id_132, N.set, ref S[419], key_150, J.Len(L_124));
_ = J.M(L_124, N.push, ref S[420], 1d);
return (Val)((J.Len(L_124) - 1d));
}
{ double i_157 = 0d;
for (; (i_157 < N_127); i_157++) { { { double j_158 = 0d;
for (; (j_158 < N_127); j_158++) { { if ((sd_126(((i_157 - (N_127 / 2d)) * st_128), (((j_158 - (N_127 / 2d)) * st_128) - 0.6d)) < 0.55d)) { Val a_159 = at_133(i_157, j_158);
Val b_160 = at_133((i_157 + 1d), j_158);
Val d_161 = at_133(i_157, (j_158 + 1d));
Val e_162 = at_133((i_157 + 1d), (j_158 + 1d));
_ = J.M(idx_131, N.push, ref S[421], a_159, d_161, b_160, b_160, d_161, e_162);
}
} } }
} } }
Val g_134 = (Val)new Three.BufferGeometry();
_ = J.M(g_134, N.setAttribute, ref S[422], "position", (Val)new Three.Float32BufferAttribute(pos_129, 3d));
_ = J.M(g_134, N.setAttribute, ref S[423], "color", (Val)new Three.Float32BufferAttribute(col_130, 4d));
_ = J.M(g_134, N.setIndex, ref S[424], idx_131);
_ = J.M(g_134, N.computeVertexNormals, ref S[425]);
Val m_135 = J.Set(self, N.print, ref S[426], (Val)new Three.Mesh(g_134, (Val)new Three.MeshBasicMaterial(J.O(L10, true, true, false, true, (-2d), (-2d)))));
_ = J.Set(J.Get(m_135, N.userData, ref S[428]), N.crisp, ref S[429], true);
_ = J.Set(J.Get(m_135, N.userData, ref S[431]), N.level, ref S[432], "mist");
_ = J.Set(m_135, N.receiveShadow, ref S[433], false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[434]), N.scene, ref S[435]), N.add, ref S[436], m_135);
return default(Val);
}
public static Val Kin_22_call(Val self, Val id_163, Val text_164, Val secs_165) { Val d_166 = (J.Eq(id_163, (Val)("sable")) ? (Val)("Sable") : J.Add(J.M(J.At(id_163, 0d), N.toUpperCase, ref S[437]), J.M(id_163, N.slice, ref S[438], 1d)));
_ = J.M(J.Get(J.Get(self, N.G, ref S[439]), N.ui, ref S[440]), N.call, ref S[441], d_166, text_164, secs_165);
_ = M_audio.sfx_20((Val)("talk"), 1d);
_ = J.Set(self, N.quietT, ref S[442], 0d);
return default(Val);
}
public static Val Kin_22_once(Val self, Val id_167, Val key_168, Val text_169) { if (J.T(J.GetK(J.Get(self, N.said, ref S[443]), key_168))) { return (Val)(false);
}
_ = J.SetK(J.Get(self, N.said, ref S[445]), key_168, 1d);
_ = J.M(self, N.call, ref S[446], id_167, text_169);
return (Val)(true);
}
public static Val Kin_22_spot(Val self, Val lv_170) { Val h_171 = J.GetK(J.O(L0, "heart", "heart2", "heart4", "heart5"), lv_170);
Val o_172 = J.Get(J.GetK(J.Get(self, N.G, ref S[447]), h_171), N.pos, ref S[448]);
Val x_173 = J.Add(J.X(o_172, ref S[449]), J.At(J.GetK(SPOT_18, lv_170), 0d));
Val z_174 = J.Add(J.Z(o_172, ref S[450]), J.At(J.GetK(SPOT_18, lv_170), 1d));
return (Val)new Three.Vector3(x_173, M_world.groundAt_143(J.N(x_173), J.N(z_174), (J.Yn(o_172, ref S[451]) + 6d)), z_174);
}
public static Val Kin_22_settle(Val self, Val a_175) { _ = J.Set(a_175, N.free, ref S[452], true);
_ = J.Set(a_175, N.rest, ref S[453], Val.Null);
_ = J.M(a_175, N.stand, ref S[454], J.M(self, N.spot, ref S[455], J.Get(a_175, N.lv, ref S[456])));
if (J.T(J.Get(a_175, N.tray, ref S[457]))) { _ = J.Set(J.Get(a_175, N.tray, ref S[459]), N.visible, ref S[460], false);
}
if (J.T(J.Get(a_175, N.kite, ref S[461]))) { _ = J.Set(J.Get(a_175, N.kite, ref S[463]), N.visible, ref S[464], false);
}
if (J.T(J.Get(a_175, N.jar, ref S[465]))) { _ = J.Set(J.Get(J.Get(a_175, N.jar, ref S[468]), N.glow, ref S[469]), N.visible, ref S[470], false);
_ = J.M(J.Get(J.Get(J.Get(J.Get(a_175, N.jar, ref S[471]), N.glass, ref S[472]), N.material, ref S[473]), N.color, ref S[474]), N.set, ref S[475], 4868698d);
}
return default(Val);
}
public static Val Kin_22_land(Val self, Val a_176) { _ = J.M(self, N.settle, ref S[476], a_176);
_ = J.M(a_176, N.play, ref S[477], "Cheer", true);
_ = M_fx.burst_22(J.M(J.M(v_14, N.copy, ref S[478], J.Get(a_176, N.pos, ref S[479])), N.setY, ref S[480], (J.Yn(J.Get(a_176, N.pos, ref S[481]), ref S[482]) + 0.3d)), J.O(L11, 16d, 15260864d, 4d, 0.5d, 0.4d, true));
return default(Val);
}
public static Val Kin_22_leave(Val self, Val a_177) { _ = J.Set(J.Get(a_177, N.model, ref S[484]), N.visible, ref S[485], false);
double i_178 = J.N(J.M(M_world.colliders_153, N.indexOf, ref S[486], J.Get(a_177, N.col, ref S[487])));
if ((i_178 >= 0d)) { _ = J.M(M_world.colliders_153, N.splice, ref S[488], i_178, 1d);
}
_ = J.Delete(J.Get(self, N.a, ref S[489]), J.Get(a_177, N.lv, ref S[490]));
return default(Val);
}
public static Val Kin_22_fireAt(Val self) { return (Val)(false);
}
public static Val Kin_22_waterAt(Val self) { return (Val)(false);
}
public static Val Kin_22_gust(Val self) { return default(Val);
}
public static Val Kin_22_targets(Val self) { return default(Val);
}
public static Val Kin_22_solidHit(Val self) { return (Val)(false);
}
public static Val Kin_22_interact(Val self, Val pl_179) { Val G_180 = default(Val);
Val a_181 = default(Val);
Val d_182 = default(Val);
G_180 = J.Get(self, N.G, ref S[491]);
a_181 = J.GetK(J.Get(self, N.a, ref S[492]), J.Get(G_180, N.level, ref S[493]));
if (((!J.T((J.NN(out Val t43, a_181) ? J.Get(t43, N.free, ref S[494]) : default(Val))) || J.T(J.Get(a_181, N.move, ref S[495]))) || (J.N(J.M(J.Get(a_181, N.pos, ref S[498]), N.distanceTo, ref S[499], pl_179)) > 3.6d))) { return Val.Null;
}
d_182 = J.Get(J.GetK(J.Get(J.Get(G_180, N.home, ref S[500]), N.v, ref S[501]), J.Get(a_181, N.id, ref S[502])), N.d, ref S[503]);
return J.O(L12, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.Get(d_182, N.name, ref S[504]), N.split, ref S[505], ","), 0d))), J.F0((_33) => J.M(J.Get(G_180, N.ui, ref S[506]), N.say, ref S[507], J.Get(d_182, N.name, ref S[508]), J.Get(d_182, N.found, ref S[509]), J.F0((_34) => { if (!J.Eq(J.GetK(J.Get(self, N.a, ref S[510]), J.Get(a_181, N.lv, ref S[511])), a_181)) { return default(Val);
}
_ = J.M(self, N.leave, ref S[512], a_181);
_ = J.M(J.Get(G_180, N.home, ref S[513]), N.moveHome, ref S[514], J.Get(a_181, N.id, ref S[515]), false, J.Get(a_181, N.pos, ref S[516]));
return default(Val);
}))));
}
public static Val Kin_22_update(Val self, Val dt_183) { Val G_184 = J.Get(self, N.G, ref S[517]);
Val lv_185 = J.Get(G_184, N.level, ref S[518]);
_ = J.Set(self, N.t, ref S[520], J.Add(J.Get(self, N.t, ref S[519]), dt_183));
if (J.Eq(lv_185, (Val)("hush"))) { _ = J.M(self, N.night, ref S[521]);
return default(Val);
}
if (!J.T(J.GetK(AFTER_16, lv_185))) { return default(Val);
}
Val a_186 = J.GetK(J.Get(self, N.a, ref S[522]), lv_185);
_ = J.CS(J.GetK(J.Tmp(out Val t44, self), lv_185), t44, dt_183, a_186, J.Get(J.Get(G_184, N.player, ref S[523]), N.pos, ref S[524]));
if ((!J.T(a_186) || !J.Eq(J.GetK(J.Get(self, N.a, ref S[525]), lv_185), a_186))) { return default(Val);
}
if (((((!J.T(J.Get(a_186, N.free, ref S[526])) && !J.T(J.Get(a_186, N.move, ref S[527]))) && !J.T(J.Get(a_186, N.ride, ref S[528]))) && J.T(J.GetK(J.Get(G_184, N.state, ref S[529]), J.GetK(AFTER_16, lv_185)))) && J.Eq(J.Get(J.GetK(J.Get(G_184, N.showpiece, ref S[530]), lv_185), N.stage, ref S[531]), (Val)(3d)))) { _ = J.M(self, N.settle, ref S[532], a_186);
}
_ = J.M(a_186, N.update, ref S[533], dt_183, G_184);
return default(Val);
}
public static Val Kin_22_main(Val self, Val dt_187, Val a_188, Val p_189) { Val H_190 = J.Get(J.Get(self, N.G, ref S[534]), N.hot, ref S[535]);
if ((!J.T(a_188) || J.T(J.Get(a_188, N.free, ref S[536])))) { return default(Val);
}
if (J.Eq(J.Get(H_190, N.stage, ref S[537]), (Val)(0d))) { if ((((J.Yn(p_189, ref S[540]) > (J.N(J.Get(H_190, N.top, ref S[541])) - 13d)) && (J.Yn(p_189, ref S[544]) < (J.N(J.Get(H_190, N.top, ref S[545])) - 4d))) && (Lib.Hypot((J.Xn(p_189, ref S[552]) - J.Xn(J.Get(H_190, N.T, ref S[553]), ref S[554])), (J.Zn(p_189, ref S[555]) - J.Zn(J.Get(H_190, N.T, ref S[556]), ref S[557]))) < 14d))) { _ = J.M(self, N.once, ref S[558], "bram", "b0", "Hello? Is somebody down there? Please don't blow my flame out!");
}
return default(Val);
}
if (!J.T(J.Get(a_188, N.up, ref S[559]))) { _ = J.Set(a_188, N.up, ref S[560], 1d);
_ = J.Set(a_188, N.rest, ref S[561], Val.Null);
_ = J.Set(a_188, N.watch, ref S[562], true);
_ = J.M(a_188, N.play, ref S[563], "Use_Item", true, 1.3d);
_ = J.M(self, N.once, ref S[564], "bram", "b1", "Here, you take it! I've been holding this up for years!");
}
if ((J.Eq(J.Get(H_190, N.stage, ref S[565]), (Val)(2d)) && J.Eq(J.Get(a_188, N.up, ref S[566]), (Val)(1d)))) { _ = J.Set(a_188, N.up, ref S[567], 2d);
_ = J.Set(a_188, N.wait, ref S[568], 1.1d);
}
if ((J.Eq(J.Get(a_188, N.up, ref S[569]), (Val)(2d)) && (J.Set(a_188, N.wait, ref S[573], (J.N(J.Get(a_188, N.wait, ref S[572])) - J.N(dt_187))) <= 0d))) { _ = J.Set(a_188, N.up, ref S[574], 3d);
_ = J.M(self, N.once, ref S[575], "bram", "b2", "Wait a minute! How am I supposed to get down?");
_ = J.M(a_188, N.fly, ref S[576], J.M(self, N.spot, ref S[577], "main"), 9.5d, 3d, J.F0((_37) => J.M(self, N.land, ref S[578], a_188)));
}
return default(Val);
}
public static Val Kin_22_mist(Val self, Val dt_191, Val a_192, Val p_193) { Val W_194 = J.Get(J.Get(self, N.G, ref S[579]), N.surf, ref S[580]);
Val w_195 = J.Get(J.Get(self, N.props, ref S[581]), N.mist, ref S[582]);
if (((J.N(J.Get(W_194, N.stage, ref S[584])) > 0d) && (J.N(J.Get(w_195, N.k, ref S[586])) < 1d))) { _ = J.Set(w_195, N.k, ref S[588], Lib.Min(1d, J.N(J.Add(J.Get(w_195, N.k, ref S[587]), (Val)((J.N(dt_191) * 1.6d))))));
_ = J.Set(J.Get(J.Get(w_195, N.gate, ref S[592]), N.position, ref S[593]), N.y, ref S[594], (2.6d * J.N(J.Get(w_195, N.k, ref S[591]))));
_ = J.Set(J.Tmp(out Val t46, J.Get(J.Get(w_195, N.w, ref S[595]), N.rotation, ref S[596])), N.z, ref S[598], (J.Zn(t46, ref S[597]) + (J.N(dt_191) * 14d)));
}
if (J.T(J.Get(self, N.print, ref S[599]))) { _ = J.Set(J.Get(self, N.print, ref S[603]), N.visible, ref S[604], (J.N(J.Get(M_world.LAKE_85, N.level, ref S[602])) < (-3d)));
}
if ((!J.T(a_192) || J.T(J.Get(a_192, N.free, ref S[605])))) { return default(Val);
}
Val c_196 = J.Get(W_194, N.cis, ref S[606]);
if (J.Eq(J.Get(W_194, N.stage, ref S[607]), (Val)(0d))) { if ((J.N(J.M(p_193, N.distanceTo, ref S[609], c_196)) < 9d)) { _ = J.M(self, N.once, ref S[610], "wren", "w0", "Don't touch that gate! It's the last water we've got left!");
}
return default(Val);
}
if (!J.T(J.Get(a_192, N.up, ref S[611]))) { _ = J.Set(a_192, N.up, ref S[612], 1d);
_ = J.Set(a_192, N.wait, ref S[613], 0.55d);
_ = J.Set(a_192, N.watch, ref S[614], false);
_ = J.M(a_192, N.play, ref S[615], "Interact", true, 1.6d);
_ = J.M(self, N.call, ref S[616], "wren", "Oh, fine! Let it all out, then!", 3d);
}
if ((J.Eq(J.Get(a_192, N.up, ref S[617]), (Val)(1d)) && (J.Set(a_192, N.wait, ref S[621], (J.N(J.Get(a_192, N.wait, ref S[620])) - J.N(dt_191))) <= 0d))) { _ = J.Set(a_192, N.up, ref S[622], 2d);
_ = J.Set(a_192, N.ride, ref S[623], 6d);
_ = J.Set(a_192, N.v, ref S[624], 16d);
_ = J.Set(J.Get(a_192, N.tray, ref S[626]), N.visible, ref S[627], true);
_ = J.M(a_192, N.play, ref S[628], "Sit_Floor_Idle");
_ = J.Set(a_192, N.rest, ref S[629], "Sit_Floor_Idle");
}
if (!J.T(J.Get(a_192, N.ride, ref S[630]))) { if (J.T(J.Get(a_192, N.move, ref S[631]))) { _ = J.M(J.Get(J.Get(a_192, N.tray, ref S[632]), N.position, ref S[633]), N.copy, ref S[634], J.Get(a_192, N.pos, ref S[635]));
}
return default(Val);
}
Val me_197 = (J.Eq((J.NN(out Val t49, J.Get(W_194, N.cur, ref S[636])) ? J.Get(t49, N.ch, ref S[637]) : default(Val)), J.Get(W_194, N.down, ref S[638])) ? J.Get(W_194, N.cur, ref S[639]) : Val.Null);
if ((!J.T(me_197) && !J.Eq(J.Get(a_192, N.up, ref S[640]), (Val)(2d)))) { return default(Val);
}
double want_198 = (J.T(me_197) ? (Lib.Max(J.N(J.Get(me_197, N.v, ref S[641])), 14d) + ((J.N(J.Add(J.Get(me_197, N.s, ref S[642]), (Val)(15d))) - J.N(J.Get(a_192, N.ride, ref S[643]))) * 1.5d)) : 26d);
_ = J.Set(a_192, N.v, ref S[646], J.Add(J.Get(a_192, N.v, ref S[644]), (Val)(((Lib.Max(12d, Lib.Min(52d, want_198)) - J.N(J.Get(a_192, N.v, ref S[645]))) * Lib.Min(1d, (J.N(dt_191) * 4d))))));
_ = J.Set(a_192, N.ride, ref S[649], J.Add(J.Get(a_192, N.ride, ref S[647]), (Val)((J.N(J.Get(a_192, N.v, ref S[648])) * J.N(dt_191)))));
if ((J.N(J.Get(a_192, N.ride, ref S[653])) > (J.Gn(J.Get(W_194, N.down, ref S[654]), N.len, ref S[655]) * 0.3d))) { _ = J.M(self, N.once, ref S[656], "wren", "w1", "This is my best tray! Don't you dare scratch it!");
}
if ((J.N(J.Get(a_192, N.ride, ref S[660])) >= (J.Gn(J.Get(W_194, N.down, ref S[661]), N.len, ref S[662]) - 1d))) { Val q_201 = J.M(W_194, N.pt, ref S[663], J.Get(W_194, N.down, ref S[664]), (J.Gn(J.Get(W_194, N.down, ref S[665]), N.len, ref S[666]) - 1d));
_ = J.Set(a_192, N.ride, ref S[667], 0d);
_ = J.M(J.Get(a_192, N.pos, ref S[668]), N.copy, ref S[669], q_201);
_ = J.M(a_192, N.play, ref S[670], "Jump_Idle");
_ = J.M(a_192, N.fly, ref S[671], J.M(self, N.spot, ref S[672], "mist"), 2.6d, 11d, J.F0((_39) => J.M(self, N.land, ref S[673], a_192)));
_ = J.M(J.Get(J.Get(a_192, N.tray, ref S[674]), N.position, ref S[675]), N.copy, ref S[676], J.Get(a_192, N.pos, ref S[677]));
return default(Val);
}
Val q_199 = J.M(W_194, N.pt, ref S[678], J.Get(W_194, N.down, ref S[679]), J.Get(a_192, N.ride, ref S[680]));
Val d_200 = J.M(W_194, N.dir, ref S[681], J.Get(W_194, N.down, ref S[682]), J.Get(a_192, N.ride, ref S[683]));
_ = J.Set(J.Tmp(out Val t50, J.M(J.Get(a_192, N.pos, ref S[684]), N.copy, ref S[685], q_199)), N.y, ref S[687], (J.Yn(t50, ref S[686]) + 0.42d));
_ = J.Set(a_192, N.yaw, ref S[691], (Lib.Atan2(J.Xn(d_200, ref S[688]), J.Zn(d_200, ref S[689])) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[690])) * 2.2d)) * 0.5d)));
_ = J.Set(J.Tmp(out Val t51, J.M(J.Get(J.Get(a_192, N.tray, ref S[692]), N.position, ref S[693]), N.copy, ref S[694], J.Get(a_192, N.pos, ref S[695]))), N.y, ref S[697], (J.Yn(t51, ref S[696]) - 0.04d));
_ = J.Set(J.Get(J.Get(a_192, N.tray, ref S[701]), N.rotation, ref S[702]), N.x, ref S[703], ((-J.Yn(d_200, ref S[700])) * 0.6d));
{ double i_202 = 0d;
for (; (i_202 < 2d); i_202++) { { if ((Lib.Random() < (J.N(dt_191) * 40d))) { _ = M_fx.spawn_19(J.M(v_14, N.copy, ref S[704], J.Get(a_192, N.pos, ref S[705])), J.O(L13, (((-J.Xn(d_200, ref S[706])) * 6d) + ((Lib.Random() - 0.5d) * 4d)), (3d + (Lib.Random() * 3d)), (((-J.Zn(d_200, ref S[707])) * 6d) + ((Lib.Random() - 0.5d) * 4d))), J.O(L14, 15268095d, 0.5d, 0.45d, 12d));
}
} } }
return default(Val);
}
public static Val Kin_22_gale(Val self, Val dt_203, Val a_204, Val p_205) { Val B_206 = J.Get(J.Get(self, N.G, ref S[708]), N.peal, ref S[709]);
Val r_207 = J.Get(J.Get(self, N.props, ref S[710]), N.gale, ref S[711]);
double n_208 = J.Len(J.Get(B_206, N.chain, ref S[712]));
if ((!J.T(J.Get(r_207, N.cut, ref S[713])) && ((n_208 >= 8d) || (J.N(J.Get(B_206, N.stage, ref S[715])) > 0d)))) { _ = J.Set(r_207, N.cut, ref S[716], true);
_ = J.Set(r_207, N.fall, ref S[717], 0d);
_ = M_audio.sfx_20((Val)("slip"), 1d);
_ = M_audio.bell_26((Val)((-17d)), 0.8d);
if ((J.T(a_204) && !J.T(J.Get(a_204, N.free, ref S[718])))) { _ = J.M(a_204, N.play, ref S[719], "1H_Melee_Attack_Chop", true, 1.4d);
_ = J.M(self, N.call, ref S[720], "nell", "Oh, go on then! Ring it as loud as you can!", 3.5d);
}
}
if ((J.T(J.Get(r_207, N.cut, ref S[721])) && J.T(J.Get(J.Get(r_207, N.rope, ref S[722]), N.visible, ref S[723])))) { _ = J.Set(r_207, N.fall, ref S[725], J.Add((J.NN(out Val t53, J.Get(r_207, N.fall, ref S[724])) ? t53 : (Val)(9d)), dt_203));
_ = J.Set(J.Get(J.Get(r_207, N.rope, ref S[730]), N.rotation, ref S[731]), N.x, ref S[732], ((Lib.Sin((J.N(J.Get(r_207, N.fall, ref S[728])) * 3d)) * 0.3d) * Lib.Min(1d, J.N(J.Get(r_207, N.fall, ref S[729])))));
_ = J.Set(J.Tmp(out Val t55, J.Get(J.Get(r_207, N.rope, ref S[733]), N.position, ref S[734])), N.y, ref S[737], (J.Yn(t55, ref S[735]) - ((J.N(J.Get(r_207, N.fall, ref S[736])) * 22d) * J.N(dt_203))));
if ((J.N(J.Get(r_207, N.fall, ref S[739])) > 2.4d)) { _ = J.Set(J.Get(r_207, N.rope, ref S[741]), N.visible, ref S[742], false);
}
}
if ((!J.T(a_204) || J.T(J.Get(a_204, N.free, ref S[743])))) { return default(Val);
}
if (J.T(J.Get(J.Get(a_204, N.kite, ref S[744]), N.visible, ref S[745]))) { _ = J.M(J.Get(J.Get(a_204, N.kite, ref S[746]), N.position, ref S[747]), N.copy, ref S[748], J.Get(a_204, N.pos, ref S[749]));
_ = J.Set(J.Get(J.Get(a_204, N.kite, ref S[753]), N.rotation, ref S[754]), N.y, ref S[755], J.Get(a_204, N.yaw, ref S[752]));
}
if (J.Eq(J.Get(B_206, N.stage, ref S[756]), (Val)(0d))) { if ((J.N(J.M(p_205, N.distanceTo, ref S[759], J.Get(a_204, N.pos, ref S[760]))) < 7d)) { _ = J.M(self, N.once, ref S[761], "nell", "n0", "Shh! I tied that bell up so the dark wouldn't hear us!");
}
if ((n_208 == 4d)) { _ = J.M(self, N.once, ref S[762], "nell", "n1", "Not so loud! It'll hear you!");
}
if ((n_208 == 6d)) { _ = J.M(self, N.once, ref S[763], "nell", "n2", "Oh! I used to know this song.");
}
if (((J.Gn(self, N.lastN, ref S[765]) >= 5d) && (n_208 == 0d))) { _ = J.M(self, N.once, ref S[766], "nell", "n3", "Is that it? I mean, good. Nice and quiet.");
}
_ = J.Set(self, N.lastN, ref S[767], n_208);
return default(Val);
}
if (!J.T(J.Get(a_204, N.up, ref S[768]))) { _ = J.Set(a_204, N.up, ref S[769], 1d);
_ = J.Set(a_204, N.wait, ref S[770], 2d);
}
if ((J.Eq(J.Get(a_204, N.up, ref S[771]), (Val)(1d)) && (J.Set(a_204, N.wait, ref S[775], (J.N(J.Get(a_204, N.wait, ref S[774])) - J.N(dt_203))) <= 0d))) { _ = J.Set(a_204, N.up, ref S[776], 2d);
_ = J.Set(J.Get(a_204, N.kite, ref S[778]), N.visible, ref S[779], true);
_ = J.M(a_204, N.fly, ref S[780], J.M(self, N.spot, ref S[781], "gale"), 8d, 4d, J.F0((_41) => J.M(self, N.land, ref S[782], a_204)));
_ = J.M(self, N.once, ref S[783], "nell", "n4", "That was brilliant! Do it again!");
}
return default(Val);
}
public static Val Kin_22_dusk(Val self, Val dt_209, Val a_210, Val p_211) { Val G_212 = J.Get(self, N.G, ref S[784]);
Val L_213 = J.Get(G_212, N.glim, ref S[785]);
Val j_214 = J.Get(J.Get(self, N.props, ref S[786]), N.dusk, ref S[787]);
if ((!J.T(a_210) || J.T(J.Get(a_210, N.free, ref S[788])))) { return default(Val);
}
Val pl_215 = J.Get(G_212, N.player, ref S[789]);
double d_216 = J.N(J.M(p_211, N.distanceTo, ref S[790], J.Get(a_210, N.pos, ref S[791])));
if (!J.T(J.Get(a_210, N.with, ref S[792]))) { if (!J.Eq(J.Get(L_213, N.stage, ref S[793]), (Val)(0d))) { return default(Val);
}
if ((d_216 < 11d)) { _ = J.Set(a_210, N.yaw, ref S[801], turn_15(J.Gn(a_210, N.yaw, ref S[794]), Lib.Atan2((J.Xn(p_211, ref S[795]) - J.Xn(J.Get(a_210, N.pos, ref S[796]), ref S[797])), (J.Zn(p_211, ref S[798]) - J.Zn(J.Get(a_210, N.pos, ref S[799]), ref S[800]))), Lib.Min(1d, (J.N(dt_209) * 3d))));
if ((J.N(J.Get(L_213, N.n, ref S[803])) < JAR_19)) { _ = J.M(self, N.once, ref S[804], "moss", "m0", "That's close enough! I've got eleven lights in this jar, and I'm not sharing.");
}
}
if (((d_216 < 6d) && (J.N(J.Get(L_213, N.n, ref S[806])) >= JAR_19))) { _ = J.Set(a_210, N.with, ref S[807], true);
_ = J.Set(a_210, N.wait, ref S[808], 1.5d);
_ = J.Set(j_214, N.dead, ref S[809], true);
_ = J.Set(a_210, N.rest, ref S[810], Val.Null);
_ = J.M(a_210, N.play, ref S[811], "Sit_Floor_StandUp", true, 1.4d);
_ = J.Set(J.Get(J.Get(a_210, N.jar, ref S[814]), N.glow, ref S[815]), N.visible, ref S[816], false);
_ = J.M(J.Get(J.Get(J.Get(J.Get(a_210, N.jar, ref S[817]), N.glass, ref S[818]), N.material, ref S[819]), N.color, ref S[820]), N.set, ref S[821], 4868698d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(J.M(J.M(v_14, N.copy, ref S[822], J.Get(a_210, N.pos, ref S[823])), N.setY, ref S[824], (J.Yn(J.Get(a_210, N.pos, ref S[825]), ref S[826]) + 1d)), J.O(L15, 40d, 16767120d, 5d, 0.9d, 0.45d, 3d));
_ = J.M(self, N.call, ref S[827], "moss", "Wait, come back! Where are you all going?", 3d);
_ = J.Set(self, N.crumbs, ref S[828], J.A());
}
return default(Val);
}
if ((J.N(J.Get(a_210, N.wait, ref S[830])) > 0d)) { _ = J.Set(a_210, N.wait, ref S[832], (J.N(J.Get(a_210, N.wait, ref S[831])) - J.N(dt_209)));
if ((J.N(J.Get(a_210, N.wait, ref S[834])) <= 0d)) { _ = J.M(self, N.call, ref S[835], "moss", "They like you better than my jar. Fine, I'm coming with you.", 3.5d);
}
return default(Val);
}
if (J.T(J.Get(L_213, N.comet, ref S[836]))) { _ = J.M(self, N.once, ref S[837], "moss", "m1", "You've got a hundred lights! I'm going to need more paper!");
}
if ((J.Eq(J.Get(L_213, N.stage, ref S[838]), (Val)(2d)) && J.T(J.M(self, N.once, ref S[839], "moss", "m2", "I'm writing this down! How do you spell \"whoosh\"?")))) { _ = J.Set(a_210, N.watch, ref S[840], true);
}
if ((J.N(J.Get(L_213, N.stage, ref S[842])) >= 2d)) { _ = J.Set(a_210, N.ran, ref S[843], false);
_ = J.M(a_210, N.play, ref S[844], "Idle");
if (J.Eq(J.Get(L_213, N.stage, ref S[845]), (Val)(3d))) { _ = J.M(self, N.land, ref S[846], a_210);
}
return default(Val);
}
Val C_217 = J.Get(self, N.crumbs, ref S[847]);
Val last_218 = J.At(C_217, (J.Len(C_217) - 1d));
if (((J.T(J.Get(pl_215, N.grounded, ref S[848])) && (M_world.groundAt_143(J.Xn(p_211, ref S[853]), J.Zn(p_211, ref S[854]), (J.Yn(p_211, ref S[855]) + 1d)) > (J.Yn(p_211, ref S[856]) - 0.6d))) && (!J.T(last_218) || (J.N(J.M(last_218, N.distanceTo, ref S[858], p_211)) > 1d)))) { _ = J.M(C_217, N.push, ref S[859], J.M(p_211, N.clone, ref S[860]));
}
if (((d_216 > 32d) && (J.Len(C_217) > 3d))) { _ = J.M(C_217, N.splice, ref S[861], 0d, (J.Len(C_217) - 3d));
_ = J.M(J.Get(a_210, N.pos, ref S[862]), N.copy, ref S[863], J.At(C_217, 0d));
}
double go_219 = (((d_216 > 3.2d) && (J.Len(C_217) > 2d)) ? Lib.Min(20d, (3d + (d_216 * 1.1d))) : 0d);
_ = J.Set(a_210, N.ran, ref S[864], (go_219 > 5d));
_ = J.Set(a_210, N.watch, ref S[865], !J.T(go_219));
_ = J.M(a_210, N.play, ref S[866], ((go_219 > 5d) ? "Running_A" : (J.T(go_219) ? "Walking_A" : "Idle")), false, ((go_219 > 5d) ? Lib.Min(1.7d, (go_219 / 8d)) : 1d));
double left_220 = (go_219 * J.N(dt_209));
while (((left_220 > 0d) && (J.Len(C_217) > 2d))) { _ = J.M(J.M(v_14, N.copy, ref S[867], J.At(C_217, 0d)), N.sub, ref S[868], J.Get(a_210, N.pos, ref S[869]));
double h_222 = J.N(J.M(v_14, N.length, ref S[870]));
if ((h_222 > 0.05d)) { _ = J.Set(a_210, N.yaw, ref S[874], turn_15(J.Gn(a_210, N.yaw, ref S[871]), Lib.Atan2(J.Xn(v_14, ref S[872]), J.Zn(v_14, ref S[873])), Lib.Min(1d, (J.N(dt_209) * 12d))));
}
if ((h_222 <= left_220)) { _ = J.M(J.Get(a_210, N.pos, ref S[875]), N.copy, ref S[876], J.M(C_217, N.shift, ref S[877]));
_ = (left_220 = (left_220 - h_222));
} else { _ = J.M(J.Get(a_210, N.pos, ref S[878]), N.addScaledVector, ref S[879], v_14, (left_220 / h_222));
_ = (left_220 = 0d);
}
}
double gy_221 = M_world.groundAt_143(J.Xn(J.Get(a_210, N.pos, ref S[880]), ref S[881]), J.Zn(J.Get(a_210, N.pos, ref S[882]), ref S[883]), (J.Yn(J.Get(a_210, N.pos, ref S[884]), ref S[885]) + 1.5d));
if ((gy_221 > (J.Yn(J.Get(a_210, N.pos, ref S[888]), ref S[889]) - 1.5d))) { _ = J.Set(J.Get(a_210, N.pos, ref S[891]), N.y, ref S[892], gy_221);
}
return default(Val);
}
public static Val Kin_22_night(Val self) { Val G_223 = J.Get(self, N.G, ref S[893]);
Val H_224 = J.Get(G_223, N.hush, ref S[894]);
if (!J.T((J.NN(out Val t61, H_224) ? J.Get(t61, N.night, ref S[895]) : default(Val)))) { _ = J.Set(self, N.nt, ref S[896], 0d);
return default(Val);
}
double i_225 = (J.T(out double t62, J.Gn(self, N.nt, ref S[897])) ? t62 : 0d);
Val s_226 = J.At(SENT_20, i_225);
if ((!J.T(s_226) || J.Lt(J.Get(H_224, N.nightT, ref S[899]), J.At(s_226, 0d)))) { return default(Val);
}
_ = J.Set(self, N.nt, ref S[900], (i_225 + 1d));
if ((J.Eq(J.At(s_226, 1d), (Val)("sable")) || J.T((J.NN(out Val t63, J.Get(J.Get(G_223, N.state, ref S[901]), N.villagers, ref S[902])) ? J.GetK(t63, J.At(s_226, 1d)) : default(Val))))) { _ = J.M(self, N.call, ref S[903], J.At(s_226, 1d), J.At(s_226, 2d), 3.2d);
}
return default(Val);
}
public static double turn_15(double a_23, double b_24, double k_25) => (a_23 + (Lib.Atan2(Lib.Sin((b_24 - a_23)), Lib.Cos((b_24 - a_23))) * k_25));
}
}
