// Written by unity/tools/translate from src/lowsea.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_lowsea {
static readonly Site[] S = new Site[2361];
static readonly Lit L0 = new Lit(N.hesper, N.cobb, N.linnet, N.letter);
static readonly Lit L1 = new Lit(N.x, N.z, N.hull, N.sail, N.stripe, N.who, N.see, N.home);
static readonly Lit L2 = new Lit(N.x, N.z);
static readonly Lit L3 = new Lit(N.tex, N.grain);
static readonly Lit L4 = new Lit(N.pos, N.wave, N.awake);
static readonly Lit L5 = new Lit(N.hesper, N.cobb, N.linnet);
static readonly Lit L6 = new Lit(N.visible);
static readonly Lit L7 = new Lit(N.color);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L10 = new Lit(N.a, N.b, N.w);
static readonly Lit L11 = new Lit(N.hull, N.trim);
static readonly Lit L12 = new Lit(N.tex);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L14 = new Lit(N.color, N.vertexColors, N.transparent, N.opacity, N.blending, N.depthWrite, N.side, N.fog);
static readonly Lit L15 = new Lit(N.x, N.z, N.r);
static readonly Lit L16 = new Lit(N.x, N.z, N.y, N.on, N.t);
static readonly Lit L17 = new Lit(N.p, N.m, N.s, N.c);
static readonly Lit L18 = new Lit(N.l, N.z, N.x, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.vy);
static readonly Lit L19 = new Lit(N.pos, N.yaw, N.mode, N.t, N.hp, N.trail, N.sp);
static readonly Lit L20 = new Lit(N.html, N.act);
static readonly Lit L21 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L22 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L23 = new Lit(N.hull, N.stripe);
static readonly Lit L24 = new Lit(N.id, N.k, N.side, N.sh, N.pos, N.u, N.vy);
static readonly Lit L25 = new Lit(N.t, N.prog, N.last, N.@out);
static readonly Lit L26 = new Lit(N.x, N.y, N.z);
static readonly Lit L27 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L28 = new Lit(N.k, N.t, N.n, N.of);
static readonly Lit L29 = new Lit(N.title, N.rows);
static readonly Lit L30 = new Lit(N.t, N.at, N.lv);
static readonly Lit L31 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.swim);
static readonly Lit L32 = new Lit(N.color, N.life, N.size);
public static Val v_28;
public static Val v2_29;
public static double TAU_30;
public static Val NAMES_35;
public static Val LOST_36;
public static Val BERTH_37;
public static Val DOCK_38;
public static Val TRACK_39;
public static Val WHALE_40;
public static double LAPS_41;
public static double EEL_N_42;
public static readonly Cls LowSea_43 = new Cls("LowSea");
public static double GRV_44;
public static Val eu_45;
public static Val v3c_46;
static Arr kept191;
static Arr kept192;
static Arr kept193;
static Arr kept194;
static Arr kept195;
static Arr kept196;
static Arr kept197;
static Arr kept198;
static Arr kept199;
static Arr kept200;
static Arr kept201;
static Arr kept202;
static Arr kept203;
static Arr kept204;
static Arr kept205;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_28 = default(Val); v2_29 = default(Val); TAU_30 = default(double); NAMES_35 = default(Val); LOST_36 = default(Val); BERTH_37 = default(Val); DOCK_38 = default(Val); TRACK_39 = default(Val); WHALE_40 = default(Val); LAPS_41 = default(double); EEL_N_42 = default(double); GRV_44 = default(double); eu_45 = default(Val); v3c_46 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_levels.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_beasts.Init();
M_kin.Init();
M_boat.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_28 = (Val)new Three.Vector3();
v2_29 = (Val)new Three.Vector3();
TAU_30 = (Math.PI * 2d);
NAMES_35 = J.O(L0, "Hesper, the harbor keeper", "Cobb, who builds boats", "Linnet", "A letter in a jam jar");
LOST_36 = J.A(J.O(L1, 34d, (-28d), 12079162d, 15786176d, 4156058d, "Big Tam", "Is that a light? Please tell me that's a light!", "Is there any soup left? We've been out here forever!"), J.O(L1, (-14d), 72d, 14196794d, 15266016d, 5937770d, "The twins", "We're not lost. We're just going round in circles!", "I was sure we were nearly there. We've been nearly there for months."), J.O(L1, 108d, 42d, 6970010d, 16049388d, 13130362d, "Nan Oster", "You took your time! I've been out here so long that I've knitted four sweaters.", "One of them's for you. It's got three arms, sorry. I was knitting in the dark."), J.O(L1, 46d, (-118d), 8030794d, 15788240d, 8018490d, "A goat", "Meh.", "Meh!"));
BERTH_37 = J.A(J.A((-74d), (-25d), 1.9d), J.A((-72d), (-19d), 1.9d), J.A((-70d), (-13d), 1.9d), J.A((-74d), 24d, 1.2d));
DOCK_38 = J.O(L2, (-72d), 12d);
TRACK_39 = J.A(J.A((-62d), 10d), J.A((-34d), 22d), J.A((-22d), 62d), J.A(20d, 84d), J.A(58d, 92d), J.A(86d, 54d), J.A(76d, (-6d)), J.A(44d, (-44d)), J.A(10d, (-88d)), J.A((-34d), (-86d)), J.A((-52d), (-34d)));
WHALE_40 = J.A(J.A(34d, 48d), J.A(42d, 90d), J.A(78d, 94d), J.A(92d, 56d), J.A(74d, 22d), J.A(44d, 14d));
LAPS_41 = 2d;
EEL_N_42 = 15d;
LowSea_43.Setup(default(Val));
LowSea_43.ctor = (Fn)J.F1(LowSea_43_ctor).o;
LowSea_43.Method(N.lamp, J.F3(LowSea_43_lamp));
LowSea_43.Method(N.lights, J.F0(LowSea_43_lights));
LowSea_43.Method(N.put, J.F3(LowSea_43_put));
LowSea_43.Method(N.track, J.F0(LowSea_43_track));
LowSea_43.Method(N.on, J.F2(LowSea_43_on));
LowSea_43.Method(N.yawAt, J.F1(LowSea_43_yawAt));
LowSea_43.Method(N.harbour, J.F0(LowSea_43_harbour));
LowSea_43.Method(N.goat, J.F1(LowSea_43_goat));
LowSea_43.Method(N.lighthouse, J.F0(LowSea_43_lighthouse));
LowSea_43.Method(N.needle, J.F0(LowSea_43_needle));
LowSea_43.Method(N.crates, J.F0(LowSea_43_crates));
LowSea_43.Method(N.gates, J.F0(LowSea_43_gates));
LowSea_43.Method(N.whaleShape, J.F0(LowSea_43_whaleShape));
LowSea_43.Method(N.back, J.F2(LowSea_43_back));
LowSea_43.Method(N.moveWhale, J.F2(LowSea_43_moveWhale));
LowSea_43.Method(N.eelShape, J.F0(LowSea_43_eelShape));
LowSea_43.Method(N.at, J.F1(LowSea_43_at));
LowSea_43.Method(N.named, J.F1(LowSea_43_named));
LowSea_43.Method(N.call, J.F3(LowSea_43_call));
LowSea_43.Method(N.once, J.F4(LowSea_43_once));
LowSea_43.Method(N.win, J.F2(LowSea_43_win));
LowSea_43.Method(N.lines, J.F1(LowSea_43_lines));
LowSea_43.Method(N.talk, J.F1(LowSea_43_talk));
LowSea_43.Method(N.interact, J.F1(LowSea_43_interact));
LowSea_43.Method(N.boats, J.F1(LowSea_43_boats));
LowSea_43.Method(N.arrive, J.F1(LowSea_43_arrive));
LowSea_43.Method(N.open, J.F0(LowSea_43_open));
LowSea_43.Method(N.startRace, J.F0(LowSea_43_startRace));
LowSea_43.Method(N.raceStep, J.F1(LowSea_43_raceStep));
LowSea_43.Method(N.endRace, J.F1(LowSea_43_endRace));
LowSea_43.Method(N.kindle, J.F0(LowSea_43_kindle));
LowSea_43.Getter(N.boss, J.F0(LowSea_43_get_boss));
LowSea_43.Method(N.hitEel, J.F2(LowSea_43_hitEel));
LowSea_43.Method(N.eelStep, J.F1(LowSea_43_eelStep));
LowSea_43.Method(N.keep, J.F2(LowSea_43_keep));
LowSea_43.Method(N.inBeam, J.F1(LowSea_43_inBeam));
LowSea_43.Method(N.letter, J.F0(LowSea_43_letter));
LowSea_43.Method(N.blow, J.F0(LowSea_43_blow));
LowSea_43.Method(N.fireAt, J.F2(LowSea_43_fireAt));
LowSea_43.Method(N.waterAt, J.F2(LowSea_43_waterAt));
LowSea_43.Method(N.solidHit, J.F1(LowSea_43_solidHit));
LowSea_43.Method(N.targets, J.F3(LowSea_43_targets));
LowSea_43.Method(N.gust, J.F0(LowSea_43_gust));
LowSea_43.Method(N.pound, J.F2(LowSea_43_pound));
LowSea_43.Method(N.smash, J.F2(LowSea_43_smash));
LowSea_43.Method(N.goals, J.F1(LowSea_43_goals));
LowSea_43.Method(N.next, J.F0(LowSea_43_next));
LowSea_43.Method(N.update, J.F1(LowSea_43_update));
LowSea_43.Method(N.moveW, J.F3(LowSea_43_moveW));
GRV_44 = 22d;
eu_45 = (Val)new Three.Euler();
v3c_46 = (Val)new Three.Color();
return default(Val);
}
public static Val LowSea_43_ctor(Val self, Val G_54) { _ = J.Set(self, N.G, ref S[0], G_54);
_ = J.Set(self, N.lv, ref S[1], "reed");
_ = J.Set(self, N.t, ref S[2], 0d);
_ = J.Set(self, N.S, ref S[8], J.Set(J.Get(G_54, N.state, ref S[6]), N.reed, ref S[7], (Val)J.O0().Put(N.home, J.A(0d, 0d, 0d, 0d)).Spread((J.T(out Val t2, J.Get(J.Get(G_54, N.state, ref S[4]), N.reed, ref S[5])) ? t2 : (Val)J.O0()))));
_ = J.Set(self, N.said, ref S[9], (Val)J.O0());
_ = J.Set(self, N.a, ref S[10], (Val)J.O0());
_ = J.Set(self, N.props, ref S[11], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.props, ref S[14]), N.userData, ref S[15]), N.level, ref S[16], "reed");
_ = J.M(J.Get(G_54, N.scene, ref S[17]), N.add, ref S[18], J.Get(self, N.props, ref S[19]));
_ = J.Set(self, N.wood, ref S[20], M_beasts.skin_7(J.O(L3, 0d, 1.6d)));
_ = J.Set(self, N.clay, ref S[21], M_beasts.skin_7(J.O(L3, 1d, 1.3d)));
_ = J.Set(self, N.sea, ref S[24], J.New((Val)M_boat.Sea_21, J.Get(G_54, N.scene, ref S[22]), M_world.REED_120, 146d, M_world.reedH_121_v, (J.NN(out Val t4, J.Get(G_54, N.quality, ref S[23])) ? J.N(t4) : 1d)));
_ = J.Set(self, N.heart, ref S[29], J.O(L4, on_34((Val)((-90d)), (Val)(0d)), (J.T(J.Get(J.Get(self, N.S, ref S[25]), N.open, ref S[26])) ? 250d : 0d), !!J.T(J.Get(J.Get(self, N.S, ref S[27]), N.open, ref S[28]))));
_ = J.Set(self, N.boat, ref S[34], J.Set(G_54, N.boat, ref S[33], J.New((Val)M_boat.Boat_24, G_54, J.Get(self, N.sea, ref S[30]), on_34((Val)((J.Xn(DOCK_38, ref S[31]) + 1d)), J.Z(DOCK_38, ref S[32])), 1.9d)));
_ = J.M(self, N.track, ref S[35]);
_ = J.M(self, N.harbour, ref S[36]);
_ = J.M(self, N.lighthouse, ref S[37]);
_ = J.M(self, N.needle, ref S[38]);
_ = J.M(self, N.crates, ref S[39]);
_ = J.M(self, N.whaleShape, ref S[40]);
_ = J.M(self, N.eelShape, ref S[41]);
_ = J.M(self, N.gates, ref S[42]);
_ = J.Set(self, N.lost, ref S[63], J.M(LOST_36, N.map, ref S[43], J.F2((_2, d_57, i_58) => { Val sh_59 = M_boat.boatShape_22(d_57);
_ = J.Set(J.Get(J.Get(sh_59, N.g, ref S[46]), N.userData, ref S[47]), N.level, ref S[48], "reed");
_ = J.M(J.Get(G_54, N.scene, ref S[49]), N.add, ref S[50], J.Get(sh_59, N.g, ref S[51]));
Val b_60 = (Val)J.O0().Spread(d_57).Put(N.i, i_58).Put(N.sh, sh_59).Put(N.pos, on_34(J.X(d_57, ref S[52]), J.Z(d_57, ref S[53]))).Put(N.yaw, (J.N(i_58) * 1.7d)).Put(N.state, (J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[54]), N.home, ref S[55]), i_58)) ? "home" : "adrift")).Put(N.u, ((J.N(i_58) * 0.24d) + 0.1d)).Put(N.berth, on_34(J.At(J.GetK(BERTH_37, i_58), 0d), J.At(J.GetK(BERTH_37, i_58), 1d)));
if (J.Eq(J.Get(b_60, N.state, ref S[56]), (Val)("home"))) { _ = J.M(J.Get(b_60, N.pos, ref S[57]), N.copy, ref S[58], J.Get(b_60, N.berth, ref S[59]));
_ = J.Set(b_60, N.yaw, ref S[60], J.At(J.GetK(BERTH_37, i_58), 2d));
}
if (J.Eq(i_58, (Val)(3d))) { _ = J.M(self, N.goat, ref S[61], J.Get(sh_59, N.g, ref S[62]));
}
return b_60;
})));
_ = J.Set(self, N.chain, ref S[64], J.A());
Val M_55 = J.Get(G_54, N.missions, ref S[65]);
{ Arr t6 = J.It(J.A(J.A("boats", "Bring the boats home", J.F0((_3) => (Val)(true))), J.A("whale", "As high as Humble blows", J.F0((_4) => (Val)(true))), J.A("race", "The regatta", J.F0((_5) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[66]), N.open, ref S[67]))))), J.A("eel", "Light the Far Lamp", J.F0((_6) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[68]), N.open, ref S[69]))))))); for (int it6 = 0; it6 < t6.n; it6++) { Val k_61 = J.At(t6.a[it6], 0d);
Val n_62 = J.At(t6.a[it6], 1d);
Val open_63 = J.At(t6.a[it6], 2d);
{ _ = J.M(M_55, N.extra, ref S[70], "reed", k_61, n_62, open_63);
} } }
Val spot_56 = J.Set(self, N.spot, ref S[73], J.O(L5, at_33((Val)((-99d)), (Val)(4d), 0d), at_33((Val)((-104d)), (Val)((-16d)), 0d), J.M(on_34((Val)((-75d)), (Val)(6.2d)), N.setY, ref S[71], (J.Yn(M_world.REED_120, ref S[72]) + 1.5d))));
{ Arr t7 = J.Walk(spot_56); for (int it7 = 0; it7 < t7.n; it7++) { string id_64 = J.S(t7.a[it7]);
{ Val a_65 = J.SetK(J.Get(self, N.a, ref S[76]), id_64, J.New((Val)M_kin.Actor_24, id_64, J.GetK(spot_56, id_64), J.Get(G_54, N.scene, ref S[75]), "reed"));
_ = J.Set(a_65, N.yaw, ref S[77], 1.6d);
_ = J.M(a_65, N.stand, ref S[78]);
} } }
return default(Val);
}
public static Val LowSea_43_lamp(Val self, Val pos_66, Val r_67, Val lit_68) { return (Val)J.O0().Put(N.pos, pos_66).Put(N.top, J.M(J.M(pos_66, N.clone, ref S[79]), N.setY, ref S[80], (J.Yn(pos_66, ref S[81]) + 0.4d))).Put(N.lit, lit_68).Put(N.grow, (J.T(lit_68) ? 1d : 0d)).Put(N.r, r_67).Getter(N.radius, J.F0((self8) => { return (Val)((J.T(J.Get(self8, N.lit, ref S[82])) ? (J.Gn(self8, N.r, ref S[83]) * (1d - Math.Pow((1d - J.N(J.Get(self8, N.grow, ref S[84]))), 3d))) : 0d));
})).Put(N.kindle, J.F0((self9) => { _ = J.Set(self9, N.lit, ref S[85], true);
return default(Val);
})).Put(N.update, J.F0((self10) => { return default(Val);
})).Put(N.beacon, J.O(L6, false));
}
public static Val LowSea_43_lights(Val self) { return J.A(J.Get(self, N.hl, ref S[86]), J.Get(self, N.far, ref S[87]), J.Get(self, N.stern, ref S[88]));
}
public static Val LowSea_43_put(Val self, Val m_69, Val p_70, Val p12_2) { Val ry_71 = J.Def(p12_2) ? p12_2 : (Val)(0d);
_ = J.M(J.Get(m_69, N.position, ref S[89]), N.copy, ref S[90], p_70);
_ = J.Set(J.Get(m_69, N.rotation, ref S[92]), N.y, ref S[93], ry_71);
_ = J.M(J.Get(self, N.props, ref S[94]), N.add, ref S[95], m_69);
return m_69;
}
public static Val LowSea_43_track(Val self) { _ = J.Set(self, N.curve, ref S[97], (Val)new Three.CatmullRomCurve3(J.M(TRACK_39, N.map, ref S[96], J.F1((_14, p14_0) => { Val x_72 = J.At(p14_0, 0d);
Val z_73 = J.At(p14_0, 1d);
return on_34(x_72, z_73); })), true, "catmullrom", 0.5d));
_ = J.Set(self, N.pts, ref S[101], J.M(J.M(J.Get(self, N.curve, ref S[98]), N.getSpacedPoints, ref S[99], 280d), N.slice, ref S[100], 0d, 280d));
_ = J.Set(self, N.len, ref S[104], J.M(J.Get(self, N.curve, ref S[102]), N.getLength, ref S[103]));
return default(Val);
}
public static Val LowSea_43_on(Val self, Val u_74, Val p15_1) { Val side_75 = J.Def(p15_1) ? p15_1 : (Val)(0d);
_ = (u_74 = (Val)((((J.N(u_74) % 1d) + 1d) % 1d)));
Val p_76 = J.M(J.Get(self, N.curve, ref S[105]), N.getPointAt, ref S[106], u_74);
Val t_77 = J.M(J.Get(self, N.curve, ref S[107]), N.getTangentAt, ref S[108], u_74);
_ = J.Set(p_76, N.x, ref S[111], (J.Xn(p_76, ref S[109]) + (J.Zn(t_77, ref S[110]) * J.N(side_75))));
_ = J.Set(p_76, N.z, ref S[114], (J.Zn(p_76, ref S[112]) - (J.Xn(t_77, ref S[113]) * J.N(side_75))));
_ = J.Set(p_76, N.y, ref S[116], J.Y(M_world.REED_120, ref S[115]));
return p_76;
}
public static Val LowSea_43_yawAt(Val self, Val u_78) { Val t_79 = J.M(J.Get(self, N.curve, ref S[117]), N.getTangentAt, ref S[118], (((J.N(u_78) % 1d) + 1d) % 1d));
return (Val)(Lib.Atan2(J.Xn(t_79, ref S[119]), J.Zn(t_79, ref S[120])));
}
public static Val LowSea_43_harbour(Val self) { Val s_83 = default(Val);
Val o_84 = default(Val);
Val G_80 = J.Get(self, N.G, ref S[121]);
Val R_81 = rng_32(311d);
double T_82 = 8017462d;
s_83 = J.New((Val)M_beasts.Sculpt_13);
o_84 = (Val)new Three.Color();
Val n_85 = J.M(J.Get(J.Get(self, N.S, ref S[122]), N.home, ref S[123]), N.reduce, ref S[124], J.F2((_18, a_90, c_91) => J.Add(a_90, c_91)), 0d);
_ = J.Set(self, N.hl, ref S[126], J.M(self, N.lamp, ref S[125], at_33((Val)((-100d)), (Val)(1d), 3d), (13d + (J.N(n_85) * 7d)), true));
_ = J.Set(self, N.stern, ref S[131], J.M(self, N.lamp, ref S[127], J.M(J.Get(J.Get(self, N.boat, ref S[128]), N.pos, ref S[129]), N.clone, ref S[130]), 9d, true));
_ = J.Set(self, N.wins, ref S[132], J.A());
Val wm_86 = J.Set(self, N.wm, ref S[135], (Val)new Three.MeshBasicMaterial(J.O(L7, (J.T(J.Get(J.Get(self, N.S, ref S[133]), N.open, ref S[134])) ? 16764792d : 2763318d))));
Val win_87 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t10 = (kept191 ??= J.It(J.A(J.A((-126d), (-13d), 0.5d, 4.6d, 12079162d, 15260868d), J.A((-116d), (-21d), 1.2d, 3.8d, 3111552d, 14207144d), J.A((-126d), 12d, (-0.6d), 4.4d, 14196794d, 14476512d), J.A((-114d), 20d, (-1.3d), 4d, 6970010d, 15258820d), J.A((-134d), 1d, 0d, 4.2d, 5933658d, 14999760d)))); for (int it10 = 0; it10 < t10.n; it10++) { Val x_92 = J.At(t10.a[it10], 0d);
Val z_93 = J.At(t10.a[it10], 1d);
Val ry_94 = J.At(t10.a[it10], 2d);
Val L_95 = J.At(t10.a[it10], 3d);
Val hull_96 = J.At(t10.a[it10], 4d);
Val wall_97 = J.At(t10.a[it10], 5d);
{ Val M_99 = default(Val);
Val p_98 = at_33(x_92, z_93, 0d);
M_99 = J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[136], J.Add(ry_94, (Val)((Math.PI / 2d)))), N.setPosition, ref S[137], p_98);
Val w_100(Val q_105) => J.M(q_105, N.applyMatrix4, ref S[138], M_99);
Val A_101(Val g_106, Val c_107, Val p20_2, double y_109, Val p20_4, Val p20_5) { Val x_108 = J.Def(p20_2) ? p20_2 : (Val)(0d);
Val z_110 = J.Def(p20_4) ? p20_4 : (Val)(0d);
Val r_111 = J.Def(p20_5) ? p20_5 : J.A(0d, 0d, 0d);
Val m_112 = J.M((Val)new Three.Matrix4(), N.compose, ref S[139], (Val)new Three.Vector3(x_108, y_109, z_110), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[140], (Val)new Three.Euler(J.A0().AddAll(r_111))), (Val)new Three.Vector3(1d, 1d, 1d));
_ = J.M(s_83, N.put, ref S[141], g_106, c_107, J.M(J.M(M_99, N.clone, ref S[142]), N.multiply, ref S[143], m_112));
return default(Val);
}
_ = A_101(J.M((Val)new Three.CylinderGeometry(2.05d, 2.15d, 2.9d, 18d, 3d), N.scale, ref S[144], 1d, 1d, (J.N(L_95) / 2.6d)), J.F1((_21, q_113) => J.M(J.M(o_84, N.set, ref S[145], wall_97), N.multiplyScalar, ref S[146], (0.8d + (0.2d * Math.Abs(Lib.Sin((Lib.Atan2(J.Xn(q_113, ref S[147]), ((J.Zn(q_113, ref S[148]) / J.N(L_95)) * 2.6d)) * 14d))))))), 0d, 1.2d, 0d, default(Val));
Val H_102 = (Val)new Three.SphereGeometry(1d, 26d, 14d, 0d, TAU_30, 0d, (Math.PI / 2d));
Val P_103 = J.Get(J.Get(H_102, N.attributes, ref S[149]), N.position, ref S[150]);
{ double i_114 = 0d;
for (; (i_114 < J.N(J.Get(P_103, N.count, ref S[152]))); i_114++) { { double y_115 = J.N(J.M(P_103, N.getY, ref S[153], i_114));
double z_116 = J.N(J.M(P_103, N.getZ, ref S[154], i_114));
_ = J.M(P_103, N.setXYZ, ref S[155], i_114, ((J.N(J.M(P_103, N.getX, ref S[156], i_114)) * 2.75d) * (1d - ((0.25d * z_116) * z_116))), ((y_115 * 2.5d) + (((0.35d * z_116) * z_116) * (1d - y_115))), (z_116 * J.N(J.Add(L_95, (Val)(0.4d)))));
} } }
_ = J.M(H_102, N.computeVertexNormals, ref S[157]);
_ = A_101(H_102, J.F1((_22, q_117) => J.M(J.M(o_84, N.set, ref S[158], ((J.Yn(q_117, ref S[160]) < 0.35d) ? (Val)(15786688d) : hull_96)), N.multiplyScalar, ref S[161], (0.78d + (0.22d * Math.Abs(Lib.Sin((J.Yn(q_117, ref S[162]) * 9d))))))), 0d, 2.5d, 0d, default(Val));
_ = A_101(M_beasts.tube_10(J.M(J.A((-0.99d), (-0.85d), (-0.6d), (-0.3d), 0d, 0.3d, 0.6d, 0.85d, 0.99d), N.map, ref S[163], J.F1((_23, t_118) => { double y_119 = Math.Sqrt((1d - (J.N(t_118) * J.N(t_118))));
return J.A(0d, ((2.5d + (y_119 * 2.5d)) + (((0.35d * J.N(t_118)) * J.N(t_118)) * (1d - y_119))), (J.N(t_118) * J.N(J.Add(L_95, (Val)(0.4d)))));
})), J.A(0.08d, 0.14d, 0.08d), 8d, 24d, default(Val)), (Val)(5913124d), default(Val), 0d, default(Val), default(Val));
_ = A_101((Val)new Three.BoxGeometry(0.16d, 1.9d, 1.15d), (Val)(8014380d), 2.13d, 1d, 0d, default(Val));
_ = A_101((Val)new Three.CylinderGeometry(0.2d, 0.26d, 1.5d, 10d), (Val)(4867664d), (-0.6d), 5.2d, (J.N(L_95) * 0.45d), default(Val));
_ = A_101(M_beasts.lathe_11(J.A(J.A(0.42d, 0d), J.A(0.05d, 0.3d)), Val.Null, 10d), (Val)(4867664d), (-0.6d), 5.95d, (J.N(L_95) * 0.45d), default(Val));
{ Arr t11 = (kept192 ??= J.It(J.A(J.A(2.02d, 1.75d, 0d), J.A(2.02d, (-1.75d), 0d), J.A((-2.1d), 0.6d, 0d)))); for (int it11 = 0; it11 < t11.n; it11++) { Val wx_120 = J.At(t11.a[it11], 0d);
Val wz_121 = J.At(t11.a[it11], 1d);
Val wr_122 = J.At(t11.a[it11], 2d);
{ Val g_123 = J.M((Val)new Three.CylinderGeometry(0.42d, 0.42d, 0.14d, 16d), N.rotateZ, ref S[164], (Math.PI / 2d));
_ = J.M(win_87, N.put, ref S[165], g_123, 16777215d, J.M(J.M(M_99, N.clone, ref S[166]), N.multiply, ref S[167], J.M((Val)new Three.Matrix4(), N.makeTranslation, ref S[168], wx_120, 1.7d, wz_121)));
_ = A_101(J.M((Val)new Three.TorusGeometry(0.44d, 0.08d, 6d, 18d), N.rotateY, ref S[169], (Math.PI / 2d)), (Val)(6965808d), J.Add(wx_120, (Val)((Lib.Sign(J.N(wx_120)) * 0.05d))), 1.7d, wz_121, default(Val));
} } }
{ Arr t12 = (kept193 ??= J.It(J.A((-0.6d), 0d, 0.6d))); for (int it12 = 0; it12 < t12.n; it12++) { Val k_124 = t12.a[it12];
{ _ = J.M(v_28, N.set, ref S[170], 0d, 0d, ((J.N(k_124) * J.N(L_95)) * 0.8d));
_ = w_100(v_28);
_ = J.M(M_world.colliders_155, N.push, ref S[171], J.O(L8, J.X(v_28, ref S[172]), J.Z(v_28, ref S[173]), 2.1d, (J.Yn(p_98, ref S[174]) + 4.6d)));
_ = J.M(J.Get(G_80, N.platforms, ref S[175]), N.push, ref S[176], J.O(L9, J.X(v_28, ref S[177]), J.Z(v_28, ref S[178]), 1.7d, ((J.Yn(p_98, ref S[179]) + 4.75d) - (Math.Abs(J.N(k_124)) * 0.4d)), (J.Yn(p_98, ref S[180]) + 4.3d), true));
} } }
Val gl_104 = M_fx.glowSprite_24((Val)(16758880d), (J.T(J.Get(J.Get(self, N.S, ref S[181]), N.open, ref S[182])) ? 4d : 0.01d), 0.4d);
_ = J.M(J.Get(gl_104, N.position, ref S[183]), N.copy, ref S[184], w_100(J.M(v_28, N.set, ref S[185], 3d, 1.7d, 0d)));
_ = J.M(J.Get(self, N.props, ref S[186]), N.add, ref S[187], gl_104);
_ = J.M(J.Get(self, N.wins, ref S[188]), N.push, ref S[189], gl_104);
} } }
_ = J.Set(J.M(win_87, N.mesh, ref S[192], wm_86, J.Get(self, N.props, ref S[193])), N.castShadow, ref S[194], false);
{ Arr t14 = J.It(J.A(J.A(at_33((Val)((-94d)), (Val)(4d), 0d), on_34((Val)((-71d)), (Val)(7.4d))), J.A(at_33((Val)((-96d)), (Val)((-14d)), 0d), on_34((Val)((-77d)), (Val)((-22d)))))); for (int it14 = 0; it14 < t14.n; it14++) { Val a_125 = J.At(t14.a[it14], 0d);
Val b_126 = J.At(t14.a[it14], 1d);
{ double y_127 = (J.Yn(M_world.REED_120, ref S[195]) + 1.42d);
double dx_128 = (J.Xn(b_126, ref S[196]) - J.Xn(a_125, ref S[197]));
double dz_129 = (J.Zn(b_126, ref S[198]) - J.Zn(a_125, ref S[199]));
double L_130 = Lib.Hypot(dx_128, dz_129);
double ry_131 = Lib.Atan2(dx_128, dz_129);
double N_132 = Lib.Round((L_130 / 0.62d));
_ = J.Set(a_125, N.y, ref S[201], Lib.Max((J.Yn(a_125, ref S[200]) - 0.1d), y_127));
double y0_133 = J.Yn(a_125, ref S[202]);
_ = J.Set(b_126, N.y, ref S[203], y_127);
_ = J.M(M_world.ramps_156, N.push, ref S[204], J.O(L10, J.M(a_125, N.clone, ref S[205]), J.M(b_126, N.clone, ref S[206]), 1.6d));
{ double i_134 = 0d;
for (; (i_134 <= N_132); i_134++) { { double t_135 = (i_134 / N_132);
_ = J.M(s_83, N.add, ref S[207], (Val)new Three.BoxGeometry((3.1d + (J.N(J.C(R_81)) * 0.3d)), 0.14d, 0.52d), J.M(J.M(J.M(o_84, N.set, ref S[208], 11043930d), N.multiplyScalar, ref S[209], (0.78d + (J.N(J.C(R_81)) * 0.32d))), N.clone, ref S[210]), J.A((J.Xn(a_125, ref S[211]) + (dx_128 * t_135)), ((y0_133 + ((y_127 - y0_133) * t_135)) - 0.08d), (J.Zn(a_125, ref S[212]) + (dz_129 * t_135))), J.A(0d, (ry_131 + ((J.N(J.C(R_81)) - 0.5d) * 0.04d)), 0d));
} } }
{ double i_136 = 0d;
for (; (i_136 <= 4d); i_136++) { { { Arr t15 = (kept194 ??= J.It(J.A((-1.5d), 1.5d))); for (int it15 = 0; it15 < t15.n; it15++) { Val e_137 = t15.a[it15];
{ double t_138 = (i_136 / 4d);
double x_139 = ((J.Xn(a_125, ref S[213]) + (dx_128 * t_138)) + (Lib.Cos(ry_131) * J.N(e_137)));
double z_140 = ((J.Zn(a_125, ref S[214]) + (dz_129 * t_138)) - (Lib.Sin(ry_131) * J.N(e_137)));
_ = J.M(s_83, N.add, ref S[215], M_beasts.tube_10(J.A(J.A(x_139, (y_127 - 5d), z_140), J.A(x_139, (y_127 + 0.55d), z_140)), J.A(0.17d, 0.16d), 8d, 2d, default(Val)), T_82);
} } }
} } }
} } }
Val lp_88 = at_33((Val)((-97d)), (Val)(0.6d), 0d);
_ = J.M(s_83, N.add, ref S[216], M_beasts.tube_10(J.A(J.A(J.X(lp_88, ref S[217]), (J.Yn(lp_88, ref S[218]) - 0.4d), J.Z(lp_88, ref S[219])), J.A((J.Xn(lp_88, ref S[220]) + 0.05d), (J.Yn(lp_88, ref S[221]) + 2.6d), J.Z(lp_88, ref S[222])), J.A((J.Xn(lp_88, ref S[223]) + 0.6d), (J.Yn(lp_88, ref S[224]) + 3.5d), J.Z(lp_88, ref S[225]))), J.A(0.14d, 0.12d, 0.1d), 8d, 8d, default(Val)), T_82);
_ = J.M(s_83, N.add, ref S[226], M_beasts.lathe_11(J.A(J.A(0.02d, 0.62d), J.A(0.3d, 0.42d), J.A(0.27d, 0.36d), J.A(0.24d, 0.02d), J.A(0.3d, (-0.05d)), J.A(0.02d, (-0.08d))), Val.Null, 12d), 4865076d, J.A((J.Xn(lp_88, ref S[227]) + 0.68d), (J.Yn(lp_88, ref S[228]) + 2.8d), J.Z(lp_88, ref S[229])));
_ = J.M(s_83, N.add, ref S[230], M_beasts.tube_10(J.A(J.A((J.Xn(lp_88, ref S[231]) + 0.62d), (J.Yn(lp_88, ref S[232]) + 3.46d), J.Z(lp_88, ref S[233])), J.A((J.Xn(lp_88, ref S[234]) + 0.68d), (J.Yn(lp_88, ref S[235]) + 3.4d), J.Z(lp_88, ref S[236]))), J.A(0.05d, 0.05d), 6d, 2d, default(Val)), T_82);
_ = J.Set(self, N.lg, ref S[237], M_fx.glowSprite_24((Val)(16760928d), 2d, 0.95d));
_ = J.M(J.Get(J.Get(self, N.lg, ref S[238]), N.position, ref S[239]), N.set, ref S[240], (J.Xn(lp_88, ref S[241]) + 0.7d), (J.Yn(lp_88, ref S[242]) + 3.1d), J.Z(lp_88, ref S[243]));
_ = J.M(J.Get(self, N.props, ref S[244]), N.add, ref S[245], J.Get(self, N.lg, ref S[246]));
_ = J.M(M_world.colliders_155, N.push, ref S[247], J.O(L8, J.X(lp_88, ref S[248]), J.Z(lp_88, ref S[249]), 0.25d, (J.Yn(lp_88, ref S[250]) + 3d)));
{ double i_141 = 0d;
for (; (i_141 < 9d); i_141++) { { Val p_142 = at_33((Val)(((-103d) + (J.N(J.C(R_81)) * 5d))), (Val)((9d + (J.N(J.C(R_81)) * 6d))), 0d);
_ = J.M(s_83, N.add, ref S[251], M_beasts.lathe_11(J.A(J.A(0.36d, 0d), J.A(0.42d, 0.3d), J.A(0.36d, 0.62d), J.A(0.05d, 0.66d)), Val.Null, 10d), J.M(J.M(o_84, N.set, ref S[252], (J.T((i_141 % 3d)) ? 9071172d : 13130298d)), N.clone, ref S[253]), J.A(J.X(p_142, ref S[254]), (J.Yn(p_142, ref S[255]) - 0.03d), J.Z(p_142, ref S[256])), J.A(0d, 0d, ((J.N(J.C(R_81)) - 0.5d) * 0.3d)));
} } }
_ = J.M(s_83, N.mesh, ref S[257], J.Get(self, N.clay, ref S[258]), J.Get(self, N.props, ref S[259]));
Val half_89 = M_boat.boatShape_22(J.O(L11, 13150328d, 13150328d));
_ = J.Set(J.Get(half_89, N.sail, ref S[261]), N.visible, ref S[262], false);
_ = J.M(self, N.put, ref S[263], J.Get(half_89, N.g, ref S[264]), at_33((Val)((-106d)), (Val)((-21d)), 1d), 0.6d);
_ = J.Set(J.Get(J.Get(half_89, N.g, ref S[267]), N.rotation, ref S[268]), N.z, ref S[269], 0.12d);
_ = J.M(M_world.colliders_155, N.push, ref S[270], J.O(L8, J.X(J.Get(J.Get(half_89, N.g, ref S[271]), N.position, ref S[272]), ref S[273]), J.Z(J.Get(J.Get(half_89, N.g, ref S[274]), N.position, ref S[275]), ref S[276]), 1.8d, (J.Yn(J.Get(J.Get(half_89, N.g, ref S[277]), N.position, ref S[278]), ref S[279]) + 0.6d)));
return default(Val);
}
public static Val LowSea_43_goat(Val self, Val g_143) { Val s_144 = J.New((Val)M_beasts.Sculpt_13);
double W_145 = 15525596d;
_ = J.M(s_144, N.add, ref S[280], M_beasts.egg_8(0.34d, 0.36d, 0.6d, Val.Null, 16d, default(Val)), W_145, J.A(0d, 0.95d, (-0.4d)));
_ = J.M(s_144, N.add, ref S[281], M_beasts.egg_8(0.2d, 0.22d, 0.3d, Val.Null, 14d, default(Val)), W_145, J.A(0d, 1.5d, 0.22d));
_ = J.M(s_144, N.add, ref S[282], M_beasts.egg_8(0.12d, 0.11d, 0.16d, Val.Null, 10d, default(Val)), 14207160d, J.A(0d, 1.42d, 0.46d));
{ Arr t18 = (kept195 ??= J.It(J.A((-1d), 1d))); for (int it18 = 0; it18 < t18.n; it18++) { Val e_146 = t18.a[it18];
{ _ = J.M(s_144, N.add, ref S[283], M_beasts.tube_10(J.A(J.A((J.N(e_146) * 0.09d), 1.66d, 0.14d), J.A((J.N(e_146) * 0.14d), 1.9d, 0d), J.A((J.N(e_146) * 0.18d), 1.96d, (-0.2d))), J.A(0.05d, 0.04d, 0.02d), 7d, 6d, default(Val)), 8022616d);
_ = J.M(s_144, N.add, ref S[284], M_beasts.egg_8(0.045d, 0.045d, 0.04d, Val.Null, 8d, default(Val)), 2103328d, J.A((J.N(e_146) * 0.15d), 1.56d, 0.38d));
_ = J.M(s_144, N.add, ref S[285], M_beasts.egg_8(0.05d, 0.03d, 0.16d, Val.Null, 8d, default(Val)), W_145, J.A((J.N(e_146) * 0.26d), 1.56d, 0.12d), J.A(0d, (J.N(e_146) * 1.1d), 0d));
{ Arr t19 = (kept196 ??= J.It(J.A((-0.1d), (-0.7d)))); for (int it19 = 0; it19 < t19.n; it19++) { Val z_147 = t19.a[it19];
{ _ = J.M(s_144, N.add, ref S[286], M_beasts.tube_10(J.A(J.A((J.N(e_146) * 0.17d), 0.2d, z_147), J.A((J.N(e_146) * 0.17d), 0.8d, z_147)), J.A(0.06d, 0.08d), 7d, 2d, default(Val)), W_145);
} } }
} } }
_ = J.M(s_144, N.add, ref S[287], M_beasts.blade_12((Val)(0.35d), 0.1d, 0.1d, 0.35d), W_145, J.A(0d, 1.34d, 0.4d), J.A(Math.PI, 0d, 0d));
_ = J.M(s_144, N.mesh, ref S[288], M_beasts.skin_7(J.O(L12, 0d)), g_143);
return default(Val);
}
public static Val LowSea_43_lighthouse(Val self) { Val p_148 = default(Val);
Val o_150 = default(Val);
double H_151 = default(double);
double y_152 = default(double);
double N_153 = default(double);
double turns_154 = default(double);
double r_155 = default(double);
p_148 = J.Set(self, N.rock, ref S[293], at_33(J.X(J.Get(M_world.REED_120, N.lamp, ref S[289]), ref S[290]), J.Z(J.Get(M_world.REED_120, N.lamp, ref S[291]), ref S[292]), 0d));
Val s_149 = J.New((Val)M_beasts.Sculpt_13);
o_150 = (Val)new Three.Color();
H_151 = 17d;
y_152 = J.Yn(p_148, ref S[294]);
_ = J.Set(self, N.top, ref S[297], (Val)new Three.Vector3(J.X(p_148, ref S[295]), ((y_152 + H_151) + 1.9d), J.Z(p_148, ref S[296])));
_ = J.Set(self, N.far, ref S[302], J.M(self, N.lamp, ref S[298], J.Get(self, N.top, ref S[299]), 60d, !!J.T(J.Get(J.Get(self, N.S, ref S[300]), N.eel, ref S[301]))));
_ = J.M(s_149, N.add, ref S[303], M_beasts.lathe_11(J.A(J.A(3.6d, (-2d)), J.A(3.4d, 0.6d), J.A(2.7d, (H_151 * 0.5d)), J.A(2.3d, (H_151 - 0.6d)), J.A(2.9d, (H_151 - 0.2d)), J.A(4.1d, (H_151 - 0.1d)), J.A(4.1d, (H_151 + 0.15d)), J.A(0.1d, (H_151 + 0.16d))), Val.Null, 40d), J.F1((_26, q_157) => J.M(J.M(o_150, N.set, ref S[304], ((J.Yn(q_157, ref S[306]) > (H_151 - 0.7d)) ? 6965812d : (J.T((Math.Floor(((J.Yn(q_157, ref S[307]) + 1d) / 3.2d)) % 2d)) ? 13127740d : 15919832d))), N.multiplyScalar, ref S[308], (0.9d + ((0.1d * Lib.Sin((J.Yn(q_157, ref S[309]) * 8d))) * Lib.Sin((Lib.Atan2(J.Xn(q_157, ref S[310]), J.Zn(q_157, ref S[311])) * 11d)))))));
_ = J.M(s_149, N.add, ref S[312], M_beasts.lathe_11(J.A(J.A(1.5d, (H_151 + 3.5d)), J.A(1.62d, (H_151 + 3.6d)), J.A(0.9d, (H_151 + 4.5d)), J.A(0.12d, (H_151 + 5d)), J.A(0.1d, (H_151 + 5.7d)), J.A(0.01d, (H_151 + 5.7d))), Val.Null, 24d), 13127740d);
{ double i_158 = 0d;
for (; (i_158 < 6d); i_158++) { { double a_159 = ((i_158 / 6d) * TAU_30);
_ = J.M(s_149, N.add, ref S[313], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_159) * 1.35d), H_151, (Lib.Sin(a_159) * 1.35d)), J.A((Lib.Cos(a_159) * 1.35d), (H_151 + 3.6d), (Lib.Sin(a_159) * 1.35d))), J.A(0.07d, 0.07d), 6d, 1d, default(Val)), 3814464d);
} } }
_ = J.M(s_149, N.add, ref S[314], M_beasts.lathe_11(J.A(J.A(0.7d, H_151), J.A(0.5d, (H_151 + 0.8d)), J.A(0.9d, (H_151 + 1.2d)), J.A(0.8d, (H_151 + 1.3d)), J.A(0.02d, (H_151 + 1.1d))), Val.Null, 20d), 12092474d);
N_153 = 26d;
turns_154 = 1.75d;
r_155 = 4.5d;
Val pt_156(double k_160) { double a_161 = (2.6d + (((k_160 / N_153) * turns_154) * TAU_30));
return (Val)new Three.Vector3((J.Xn(p_148, ref S[315]) + (Lib.Cos(a_161) * r_155)), ((y_152 + 0.2d) + (((H_151 - 0.05d) * k_160) / N_153)), (J.Zn(p_148, ref S[316]) + (Lib.Sin(a_161) * r_155)));
}
{ double i_162 = 0d;
for (; (i_162 < N_153); i_162++) { { Val a_163 = pt_156(i_162);
Val b_164 = pt_156((i_162 + 1d));
_ = J.M(M_world.ramps_156, N.push, ref S[317], J.O(L10, J.M(a_163, N.clone, ref S[318]), J.M(b_164, N.clone, ref S[319]), 1.05d));
Val m_165 = J.M(J.M(a_163, N.clone, ref S[320]), N.lerp, ref S[321], b_164, 0.5d);
double ry_166 = Lib.Atan2((J.Xn(b_164, ref S[322]) - J.Xn(a_163, ref S[323])), (J.Zn(b_164, ref S[324]) - J.Zn(a_163, ref S[325])));
{ Arr t20 = (kept197 ??= J.It(J.A(0.25d, 0.75d))); for (int it20 = 0; it20 < t20.n; it20++) { Val e_167 = t20.a[it20];
{ Val q_168 = J.M(J.M(a_163, N.clone, ref S[326]), N.lerp, ref S[327], b_164, e_167);
_ = J.M(s_149, N.add, ref S[328], (Val)new Three.BoxGeometry(2d, 0.2d, 1.5d), J.M(J.M(J.M(o_150, N.set, ref S[329], 10122312d), N.multiplyScalar, ref S[330], (0.85d + ((i_162 % 3d) * 0.08d))), N.clone, ref S[331]), J.A((J.Xn(q_168, ref S[332]) - J.Xn(p_148, ref S[333])), ((J.Yn(q_168, ref S[334]) - y_152) - 0.12d), (J.Zn(q_168, ref S[335]) - J.Zn(p_148, ref S[336]))), J.A(0d, ry_166, 0d));
} } }
_ = J.M(s_149, N.add, ref S[337], M_beasts.tube_10(J.A(J.A((J.Xn(m_165, ref S[338]) - J.Xn(p_148, ref S[339])), ((J.Yn(m_165, ref S[340]) - y_152) - 0.2d), (J.Zn(m_165, ref S[341]) - J.Zn(p_148, ref S[342]))), J.A(((J.Xn(m_165, ref S[343]) - J.Xn(p_148, ref S[344])) * 0.55d), ((J.Yn(m_165, ref S[345]) - y_152) - 1.5d), ((J.Zn(m_165, ref S[346]) - J.Zn(p_148, ref S[347])) * 0.55d))), J.A(0.09d, 0.09d), 6d, 1d, default(Val)), 5914672d);
} } }
_ = J.M(self, N.put, ref S[348], J.M(s_149, N.mesh, ref S[349], J.Get(self, N.clay, ref S[350])), J.M(p_148, N.clone, ref S[351]));
_ = J.M(J.Get(J.Get(self, N.G, ref S[352]), N.platforms, ref S[353]), N.push, ref S[354], J.O(L9, J.X(p_148, ref S[355]), J.Z(p_148, ref S[356]), 4.9d, ((y_152 + H_151) + 0.16d), ((y_152 + H_151) - 0.25d), true));
_ = J.M(M_world.colliders_155, N.push, ref S[357], J.O(L8, J.X(p_148, ref S[358]), J.Z(p_148, ref S[359]), 2.75d, ((y_152 + H_151) - 0.8d)), J.O(L13, J.X(p_148, ref S[360]), J.Z(p_148, ref S[361]), 0.9d, ((y_152 + H_151) + 1.4d), (y_152 + H_151)));
_ = J.Set(self, N.fg, ref S[362], M_fx.glowSprite_24((Val)(16769184d), 0.01d, 1d));
_ = J.M(J.Get(J.Get(self, N.fg, ref S[363]), N.position, ref S[364]), N.copy, ref S[365], J.Get(self, N.top, ref S[366]));
_ = J.M(J.Get(self, N.props, ref S[367]), N.add, ref S[368], J.Get(self, N.fg, ref S[369]));
_ = J.Set(self, N.beams, ref S[394], J.M(J.A(0d, Math.PI), N.map, ref S[370], J.F0((_28) => { Val g_169 = J.M(J.M((Val)new Three.CylinderGeometry(9d, 0.7d, 110d, 20d, 1d, true), N.rotateX, ref S[371], (Math.PI / 2d)), N.translate, ref S[372], 0d, 0d, 55d);
Val c_170 = Lib.New_Float32Array((J.N(J.Get(J.Get(J.Get(g_169, N.attributes, ref S[373]), N.position, ref S[374]), N.count, ref S[375])) * 3d));
{ double i_172 = 0d;
for (; (i_172 < (J.Len(c_170) / 3d)); i_172++) { { double k_173 = ((J.N(J.M(J.Get(J.Get(g_169, N.attributes, ref S[379]), N.position, ref S[380]), N.getZ, ref S[381], i_172)) > 50d) ? 0d : 1d);
_ = J.M(c_170, N.fill, ref S[382], k_173, (i_172 * 3d), ((i_172 * 3d) + 3d));
} } }
_ = J.M(g_169, N.setAttribute, ref S[383], "color", (Val)new Three.BufferAttribute(c_170, 3d));
Val m_171 = (Val)new Three.Mesh(g_169, (Val)new Three.MeshBasicMaterial(J.O(L14, 16769696d, true, true, 0.3d, Three.AdditiveBlending, false, Three.DoubleSide, false)));
_ = J.Set(J.Get(m_171, N.userData, ref S[385]), N.crisp, ref S[386], true);
_ = J.M(J.Get(m_171, N.position, ref S[387]), N.copy, ref S[388], J.Get(self, N.top, ref S[389]));
_ = J.Set(m_171, N.visible, ref S[390], false);
_ = J.Set(m_171, N.renderOrder, ref S[391], 5d);
_ = J.M(J.Get(self, N.props, ref S[392]), N.add, ref S[393], m_171);
return m_171;
})));
_ = J.Set(self, N.beamA, ref S[395], 0d);
return default(Val);
}
public static Val LowSea_43_needle(Val self) { Val n_174 = J.Get(M_world.REED_120, N.needle, ref S[396]);
Val p_175 = at_33(J.X(n_174, ref S[397]), J.Z(n_174, ref S[398]), 0d);
Val y_176 = J.Add(J.Y(M_world.REED_120, ref S[399]), J.Get(n_174, N.h, ref S[400]));
Val m_177 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.Gn(n_174, N.r, ref S[401]) - 0.6d), (J.Gn(n_174, N.r, ref S[402]) + 1.2d), J.Add(J.Get(n_174, N.h, ref S[403]), (Val)(7d)), 14d), M_beasts.skin_7(J.O(L12, 3d)));
_ = J.M(J.Get(J.Get(m_177, N.material, ref S[404]), N.color, ref S[405]), N.set, ref S[406], 9079444d);
_ = J.M(J.Get(m_177, N.position, ref S[407]), N.set, ref S[408], J.X(p_175, ref S[409]), (J.N(y_176) - (J.N(J.Add(J.Get(n_174, N.h, ref S[410]), (Val)(7d))) / 2d)), J.Z(p_175, ref S[411]));
_ = J.Set(J.Get(m_177, N.userData, ref S[413]), N.look, ref S[414], "crag");
_ = J.M(J.Get(self, N.props, ref S[415]), N.add, ref S[416], m_177);
_ = J.M(J.Get(J.Get(self, N.G, ref S[417]), N.platforms, ref S[418]), N.push, ref S[419], J.O(L9, J.X(p_175, ref S[420]), J.Z(p_175, ref S[421]), (J.Gn(n_174, N.r, ref S[422]) - 0.3d), y_176, (J.N(y_176) - 0.4d), true));
_ = J.M(M_world.colliders_155, N.push, ref S[423], J.O(L8, J.X(p_175, ref S[424]), J.Z(p_175, ref S[425]), (J.Gn(n_174, N.r, ref S[426]) - 0.4d), (J.N(y_176) - 0.4d)));
_ = J.Set(self, N.crown, ref S[429], (Val)new Three.Vector3(J.X(p_175, ref S[427]), y_176, J.Z(p_175, ref S[428])));
_ = J.M(J.Get(J.Get(self, N.boat, ref S[430]), N.rocks, ref S[431]), N.push, ref S[432], J.O(L15, J.X(p_175, ref S[433]), J.Z(p_175, ref S[434]), (J.Gn(n_174, N.r, ref S[435]) + 1d)));
return default(Val);
}
public static Val LowSea_43_crates(Val self) { Val s_178 = J.New((Val)M_beasts.Sculpt_13);
Val R_179 = rng_32(907d);
_ = J.M(s_178, N.add, ref S[436], (Val)new Three.BoxGeometry(1.5d, 1.1d, 1.5d), 12093518d, J.A(0d, 0.1d, 0d));
{ Arr t23 = (kept198 ??= J.It(J.A((-1d), 1d))); for (int it23 = 0; it23 < t23.n; it23++) { Val e_180 = t23.a[it23];
{ { Arr t24 = (kept199 ??= J.It(J.A((-1d), 1d))); for (int it24 = 0; it24 < t24.n; it24++) { Val k_181 = t24.a[it24];
{ _ = J.M(s_178, N.add, ref S[437], (Val)new Three.BoxGeometry(0.2d, 1.24d, 0.2d), 8016948d, J.A((J.N(e_180) * 0.72d), 0.1d, (J.N(k_181) * 0.72d)));
_ = J.M(s_178, N.add, ref S[438], (Val)new Three.BoxGeometry(1.62d, 0.18d, 0.12d), 9069632d, J.A(0d, (0.1d + (J.N(e_180) * 0.5d)), (J.N(k_181) * 0.76d)));
} } }
} } }
_ = J.Set(self, N.cr, ref S[439], J.A());
{ double i_182 = 0d;
for (; ((i_182 < 400d) && (J.Len(J.Get(self, N.cr, ref S[441])) < 28d)); i_182++) { { double x_185 = default(double);
double z_186 = default(double);
double a_183 = (J.N(J.C(R_179)) * TAU_30);
double r_184 = (20d + (J.N(J.C(R_179)) * 100d));
x_185 = (Lib.Cos(a_183) * r_184);
z_186 = (Lib.Sin(a_183) * r_184);
if (((M_world.reedH_121((Val)(x_185), (Val)(z_186)) > (-3d)) || J.T(J.M(J.Get(self, N.cr, ref S[442]), N.some, ref S[443], J.F1((_31, q_187) => (Val)((Lib.Hypot(((J.Xn(q_187, ref S[448]) - J.Xn(M_world.REED_120, ref S[449])) - x_185), ((J.Zn(q_187, ref S[450]) - J.Zn(M_world.REED_120, ref S[451])) - z_186)) < 11d))))))) { continue;
}
_ = J.M(J.Get(self, N.cr, ref S[452]), N.push, ref S[453], J.O(L16, (J.Xn(M_world.REED_120, ref S[454]) + x_185), (J.Zn(M_world.REED_120, ref S[455]) + z_186), (J.N(J.C(R_179)) * 6d), true, 0d));
} } }
_ = J.Set(self, N.crM, ref S[459], (Val)new Three.InstancedMesh(J.M(s_178, N.geo, ref S[456]), J.Get(self, N.clay, ref S[457]), J.Len(J.Get(self, N.cr, ref S[458]))));
_ = J.Set(J.Get(self, N.crM, ref S[461]), N.frustumCulled, ref S[462], false);
_ = J.Set(J.Get(self, N.crM, ref S[464]), N.castShadow, ref S[465], true);
_ = J.M(J.Get(self, N.props, ref S[466]), N.add, ref S[467], J.Get(self, N.crM, ref S[468]));
_ = J.Set(J.Get(J.Get(self, N.crM, ref S[471]), N.userData, ref S[472]), N.crisp, ref S[473], true);
return default(Val);
}
public static Val LowSea_43_gates(Val self) { Val g_191 = default(Val);
Val s_188 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_188, N.add, ref S[474], M_beasts.lathe_11(J.A(J.A(0.02d, (-0.6d)), J.A(0.6d, (-0.5d)), J.A(0.85d, (-0.1d)), J.A(0.85d, 0.35d), J.A(0.6d, 0.7d), J.A(0.16d, 0.8d), J.A(0.1d, 0.85d)), Val.Null, 18d), J.F1((_33, q_192) => (Val)new Three.Color((((J.Yn(q_192, ref S[476]) > (-0.05d)) && (J.Yn(q_192, ref S[478]) < 0.4d)) ? 15919832d : 14176316d))));
_ = J.M(s_188, N.add, ref S[479], (Val)new Three.CylinderGeometry(0.06d, 0.08d, 2.9d, 8d), 8016948d, J.A(0d, 2.1d, 0d));
_ = J.M(s_188, N.add, ref S[480], M_beasts.egg_8(0.13d, 0.13d, 0.13d, Val.Null, 8d, default(Val)), 15777872d, J.A(0d, 3.6d, 0d));
{ Val f_193 = (Val)new Three.PlaneGeometry(1.3d, 0.8d, 8d, 3d);
Val P_194 = J.Get(J.Get(f_193, N.attributes, ref S[481]), N.position, ref S[482]);
{ double i_196 = 0d;
for (; (i_196 < J.N(J.Get(P_194, N.count, ref S[484]))); i_196++) { { double x_197 = ((J.N(J.M(P_194, N.getX, ref S[485], i_196)) + 0.65d) / 1.3d);
_ = J.M(P_194, N.setXYZ, ref S[486], i_196, (x_197 * 1.3d), (J.N(J.M(P_194, N.getY, ref S[487], i_196)) * (1d - (x_197 * 0.75d))), (Lib.Sin((x_197 * 5d)) * 0.12d));
} } }
_ = J.M(f_193, N.computeVertexNormals, ref S[488]);
Val b_195 = J.M(f_193, N.clone, ref S[489]);
_ = J.M(J.Get(J.Get(b_195, N.index, ref S[490]), N.array, ref S[491]), N.reverse, ref S[492]);
_ = J.M(J.Get(J.Get(J.Get(b_195, N.attributes, ref S[493]), N.normal, ref S[494]), N.array, ref S[495]), N.forEach, ref S[496], J.F3((_34, q_198, i_199, a_200) => { _ = J.SetK(a_200, i_199, (-J.N(q_198)));
return default(Val);
}));
{ Arr t28 = J.It(J.A(f_193, b_195)); for (int it28 = 0; it28 < t28.n; it28++) { Val g_201 = t28.a[it28];
{ _ = J.M(s_188, N.add, ref S[497], g_201, 15775808d, J.A(0.05d, 3.05d, 0d));
} } }
}
_ = J.Set(self, N.gt, ref S[498], J.A());
{ double i_202 = 0d;
for (; (i_202 < 9d); i_202++) { { { Arr t29 = (kept200 ??= J.It(J.A((-7.5d), 7.5d))); for (int it29 = 0; it29 < t29.n; it29++) { Val e_203 = t29.a[it29];
{ _ = J.M(J.Get(self, N.gt, ref S[499]), N.push, ref S[500], J.M(self, N.on, ref S[501], (i_202 / 9d), e_203));
} } }
} } }
_ = J.Set(self, N.gM, ref S[505], (Val)new Three.InstancedMesh(J.M(s_188, N.geo, ref S[502]), J.Get(self, N.clay, ref S[503]), J.Len(J.Get(self, N.gt, ref S[504]))));
_ = J.Set(J.Get(self, N.gM, ref S[507]), N.frustumCulled, ref S[508], false);
_ = J.Set(J.Get(J.Get(self, N.gM, ref S[511]), N.userData, ref S[512]), N.crisp, ref S[513], true);
_ = J.M(J.Get(self, N.props, ref S[514]), N.add, ref S[515], J.Get(self, N.gM, ref S[516]));
Val r_189 = J.New((Val)M_beasts.Sculpt_13);
double T_190 = 11041352d;
{ double i_204 = 0d;
for (; (i_204 < 9d); i_204++) { { double k_205 = (i_204 / 8d);
_ = J.M(r_189, N.add, ref S[517], (Val)new Three.BoxGeometry(5.4d, 0.16d, 0.86d), (J.T((i_204 % 2d)) ? T_190 : 12619864d), J.A(0d, ((-0.35d) + (k_205 * 2.3d)), ((-3.6d) + (k_205 * 7.2d))), J.A((-0.31d), 0d, 0d));
} } }
{ Arr t32 = (kept201 ??= J.It(J.A((-2.4d), 2.4d))); for (int it32 = 0; it32 < t32.n; it32++) { Val e_206 = t32.a[it32];
{ _ = J.M(r_189, N.add, ref S[518], M_beasts.tube_10(J.A(J.A(e_206, (-0.8d), 3.5d), J.A(e_206, 1.9d, 3.6d)), J.A(0.14d, 0.14d), 7d, 2d, default(Val)), 6965808d);
_ = J.M(r_189, N.add, ref S[519], M_beasts.egg_8(0.45d, 0.45d, 3.4d, Val.Null, 12d, default(Val)), 8018490d, J.A(e_206, (-0.5d), 0.4d));
} } }
g_191 = J.M(r_189, N.geo, ref S[520]);
_ = J.Set(self, N.rp, ref S[532], J.M(J.A(0.17d, 0.47d, 0.8d), N.map, ref S[521], J.F1((_35, u_207) => { Val p_208 = J.M(self, N.on, ref S[522], u_207);
Val m_209 = (Val)new Three.Mesh(g_191, J.Get(self, N.clay, ref S[523]));
_ = J.Set(m_209, N.castShadow, ref S[524], true);
_ = J.Set(J.Get(m_209, N.userData, ref S[526]), N.crisp, ref S[527], true);
_ = J.M(self, N.put, ref S[528], m_209, p_208, J.M(self, N.yawAt, ref S[529], u_207));
return J.O(L17, p_208, m_209, Lib.Sin(J.N(J.M(self, N.yawAt, ref S[530], u_207))), Lib.Cos(J.N(J.M(self, N.yawAt, ref S[531], u_207))));
})));
_ = J.M(J.Get(J.Get(self, N.sea, ref S[533]), N.extra, ref S[534]), N.push, ref S[535], J.F2((_36, x_210, z_211) => { double y_212 = (-1000000000d);
{ Arr t34 = J.It(J.Get(self, N.rp, ref S[536])); for (int it34 = 0; it34 < t34.n; it34++) { Val q_213 = t34.a[it34];
{ double dx_214 = (J.N(x_210) - J.Xn(J.Get(q_213, N.p, ref S[537]), ref S[538]));
double dz_215 = (J.N(z_211) - J.Zn(J.Get(q_213, N.p, ref S[539]), ref S[540]));
double u_216 = ((dx_214 * J.N(J.Get(q_213, N.s, ref S[541]))) + (dz_215 * J.N(J.Get(q_213, N.c, ref S[542]))));
double w_217 = ((dx_214 * J.N(J.Get(q_213, N.c, ref S[543]))) - (dz_215 * J.N(J.Get(q_213, N.s, ref S[544]))));
if ((((u_216 > (-4d)) && (u_216 < 3.9d)) && (Math.Abs(w_217) < 2.7d))) { _ = (y_212 = Lib.Max(y_212, ((J.Yn(J.Get(J.Get(q_213, N.m, ref S[545]), N.position, ref S[546]), ref S[547]) - 0.2d) + (((u_216 + 3.6d) / 7.2d) * 2.3d))));
}
} } }
return (Val)(y_212);
}));
return default(Val);
}
public static Val LowSea_43_whaleShape(Val self) { Val g_218 = default(Val);
Val o_220 = default(Val);
g_218 = J.Set(self, N.wh, ref S[548], (Val)new Three.Group());
Val s_219 = J.New((Val)M_beasts.Sculpt_13);
o_220 = (Val)new Three.Color();
Val body_221 = M_beasts.egg_8(4.7d, 4.3d, 14d, J.F2((_38, q_223, u_224) => { double t_225 = J.Zn(u_224, ref S[549]);
if ((t_225 < 0d)) { double k_226 = (1d + (t_225 * 0.55d));
_ = J.Set(q_223, N.x, ref S[551], (J.Xn(q_223, ref S[550]) * k_226));
_ = J.Set(q_223, N.y, ref S[553], (J.Yn(q_223, ref S[552]) * (k_226 + 0.05d)));
}
_ = J.Set(q_223, N.y, ref S[555], (J.Yn(q_223, ref S[554]) - ((t_225 * t_225) * 0.5d)));
if ((J.Yn(u_224, ref S[557]) < (-0.2d))) { _ = J.Set(q_223, N.y, ref S[559], (J.Yn(q_223, ref S[558]) * 0.8d));
}
return default(Val);
}), 44d, default(Val));
_ = J.M(s_219, N.add, ref S[560], body_221, J.F1((_39, q_227) => J.M(J.M(J.M(o_220, N.set, ref S[561], ((J.Yn(q_227, ref S[563]) < (-0.4d)) ? 14999772d : 5533836d)), N.lerp, ref S[564], (Val)new Three.Color(7311014d), Lib.Max(0d, ((Lib.Sin(((J.Xn(q_227, ref S[565]) * 2d) + J.Zn(q_227, ref S[566]))) * Lib.Sin((J.Zn(q_227, ref S[567]) * 1.7d))) * 0.7d))), N.multiplyScalar, ref S[568], ((J.Yn(q_227, ref S[570]) < (-0.6d)) ? (0.85d + (0.15d * Lib.Sin((J.Xn(q_227, ref S[571]) * 7d)))) : 1d))));
{ double i_228 = 0d;
for (; (i_228 < 26d); i_228++) { { double a_229 = (i_228 * 2.4d);
double z_230 = ((-8d) + ((i_228 * 5.3d) % 19d));
double w_231 = (1.2d + ((i_228 * 1.7d) % 2.6d));
double x_232 = (Lib.Sin(a_229) * w_231);
double y_233 = ((4.3d * Math.Sqrt(Lib.Max(0d, ((1d - Math.Pow((z_230 / 14d), 2d)) - Math.Pow((x_232 / 4.7d), 2d))))) - (Math.Pow((z_230 / 14d), 2d) * 0.5d));
if ((Lib.Hypot(x_232, (z_230 - 7.5d)) > 2d)) { _ = J.M(s_219, N.add, ref S[572], M_beasts.egg_8(0.3d, 0.22d, 0.3d, Val.Null, 8d, default(Val)), 13617332d, J.A((x_232 * ((z_230 < 0d) ? (1d + ((z_230 / 14d) * 0.55d)) : 1d)), ((y_233 - 0.05d) + ((z_230 < 0d) ? (z_230 * 0.12d) : 0d)), z_230));
}
} } }
{ Arr t35 = (kept202 ??= J.It(J.A((-1d), 1d))); for (int it35 = 0; it35 < t35.n; it35++) { Val e_234 = t35.a[it35];
{ _ = J.M(s_219, N.add, ref S[573], M_beasts.egg_8(0.36d, 0.36d, 0.3d, Val.Null, 14d, default(Val)), 1841700d, J.A((J.N(e_234) * 4d), 0.3d, 8.2d));
_ = J.M(s_219, N.add, ref S[574], M_beasts.egg_8(0.1d, 0.1d, 0.1d, Val.Null, 8d, default(Val)), 16777215d, J.A((J.N(e_234) * 4.28d), 0.46d, 8.35d));
_ = J.M(s_219, N.add, ref S[575], M_beasts.tube_10(J.A(J.A((J.N(e_234) * 3.4d), 0.95d, 7.4d), J.A((J.N(e_234) * 4d), 0.95d, 8.2d), J.A((J.N(e_234) * 3.7d), 0.9d, 9d)), J.A(0.12d, 0.16d, 0.12d), 8d, 8d, default(Val)), 4612218d);
_ = J.M(s_219, N.add, ref S[576], M_beasts.tube_10(J.A(J.A((J.N(e_234) * 2.2d), (-1.9d), 12.4d), J.A((J.N(e_234) * 3.7d), (-1.5d), 10.6d), J.A((J.N(e_234) * 4.3d), (-0.7d), 9d)), J.A(0.07d, 0.09d, 0.05d), 6d, 10d, default(Val)), 3097174d);
} } }
_ = J.M(s_219, N.add, ref S[577], M_beasts.lathe_11(J.A(J.A(0.95d, 0d), J.A(0.8d, 0.2d), J.A(0.5d, 0.18d), J.A(0.35d, (-0.2d))), Val.Null, 16d), 4150892d, J.A(0d, 3.45d, 7.5d));
_ = J.M(s_219, N.mesh, ref S[578], M_beasts.skin_7(J.O(L3, 0d, 0.7d)), g_218);
_ = J.Set(self, N.fins, ref S[585], J.M(J.A((-1d), 1d), N.map, ref S[579], J.F1((_40, e_235) => { Val f_236 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(f_236, N.add, ref S[580], M_beasts.egg_8(3.2d, 0.3d, 1.2d, J.F2((_41, q_237, u_238) => { _ = J.Set(q_237, N.z, ref S[583], (J.Zn(q_237, ref S[581]) - (Math.Abs(J.Xn(q_237, ref S[582])) * 0.3d)));
return default(Val);
}), 16d, default(Val)), 4875390d, J.A((J.N(e_235) * 2.6d), 0d, 0d));
return J.M(f_236, N.mesh, ref S[584], M_beasts.skin_7(J.O(L12, 0d)), g_218, J.A((J.N(e_235) * 3.6d), (-1.6d), 4d));
})));
Val tl_222 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(tl_222, N.add, ref S[586], M_beasts.tube_10(J.A(J.A(0d, 0d, 3d), J.A(0d, 0d, 0d), J.A(0d, 0.1d, (-3d))), J.A(1.5d, 1d, 0.5d), 14d, 10d, default(Val)), 5139078d);
{ Arr t36 = (kept203 ??= J.It(J.A((-1d), 1d))); for (int it36 = 0; it36 < t36.n; it36++) { Val e_239 = t36.a[it36];
{ _ = J.M(tl_222, N.add, ref S[587], M_beasts.egg_8(2.5d, 0.22d, 1.1d, J.F1((_42, q_240) => { _ = J.Set(q_240, N.z, ref S[590], (J.Zn(q_240, ref S[588]) - (Math.Abs(J.Xn(q_240, ref S[589])) * 0.35d)));
return default(Val);
}), 14d, default(Val)), 4875390d, J.A((J.N(e_239) * 1.9d), 0.1d, (-3.4d)), J.A(0d, (J.N(e_239) * 0.35d), 0d));
} } }
_ = J.Set(self, N.tail, ref S[592], J.M(tl_222, N.mesh, ref S[591], M_beasts.skin_7(J.O(L12, 0d)), g_218, J.A(0d, (-0.6d), (-13d))));
_ = J.Set(J.Get(g_218, N.userData, ref S[594]), N.level, ref S[595], "reed");
_ = J.M(J.Get(J.Get(self, N.G, ref S[596]), N.scene, ref S[597]), N.add, ref S[598], g_218);
_ = J.Set(self, N.wc, ref S[600], (Val)new Three.CatmullRomCurve3(J.M(WHALE_40, N.map, ref S[599], J.F1((_43, p43_0) => { Val x_241 = J.At(p43_0, 0d);
Val z_242 = J.At(p43_0, 1d);
return on_34(x_241, z_242); })), true, "catmullrom", 0.5d));
_ = J.Set(self, N.wl, ref S[603], J.M(J.Get(self, N.wc, ref S[601]), N.getLength, ref S[602]));
_ = J.Set(self, N.wu, ref S[604], 0.05d);
_ = J.Set(self, N.wp, ref S[605], (Val)new Three.Vector3());
_ = J.Set(self, N.wy, ref S[606], 0d);
_ = J.Set(self, N.blowT, ref S[607], 0d);
_ = J.Set(self, N.wpf, ref S[612], J.M(J.A((-9d), (-5.5d), (-2d), 1.5d, 5d, 8d), N.map, ref S[608], J.F1((_44, z_243) => { Val f_244 = J.O(L18, z_243, 0d, 0d, 3.1d, 0d, 0d, true, 0d, 0d, 0d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[609]), N.platforms, ref S[610]), N.push, ref S[611], f_244);
return f_244;
})));
_ = J.Set(self, N.hole, ref S[613], (Val)new Three.Vector3());
_ = J.M(self, N.moveWhale, ref S[614], 0.001d, 0d);
_ = J.M(J.Get(J.Get(self, N.sea, ref S[615]), N.extra, ref S[616]), N.push, ref S[617], J.F2((_45, x_245, z_246) => J.M(self, N.back, ref S[618], x_245, z_246)));
return default(Val);
}
public static Val LowSea_43_back(Val self, Val x_247, Val z_248) { double dx_249 = (J.N(x_247) - J.Xn(J.Get(self, N.wp, ref S[619]), ref S[620]));
double dz_250 = (J.N(z_248) - J.Zn(J.Get(self, N.wp, ref S[621]), ref S[622]));
if ((((dx_249 * dx_249) + (dz_250 * dz_250)) > 210d)) { return (Val)((-1000000000d));
}
double s_251 = Lib.Sin(J.Gn(self, N.wyaw, ref S[623]));
double c_252 = Lib.Cos(J.Gn(self, N.wyaw, ref S[624]));
double lz_253 = ((dx_249 * s_251) + (dz_250 * c_252));
double lx_254 = ((dx_249 * c_252) - (dz_250 * s_251));
double k_255 = ((1d - Math.Pow((lz_253 / 14d), 2d)) - Math.Pow((lx_254 / (4.7d * ((lz_253 < 0d) ? (1d + ((lz_253 / 14d) * 0.55d)) : 1d))), 2d));
return (Val)(((k_255 <= 0d) ? (-1000000000d) : ((J.Yn(J.Get(self, N.wp, ref S[625]), ref S[626]) + ((4.3d * Math.Sqrt(k_255)) * ((lz_253 < 0d) ? (1.05d + ((lz_253 / 14d) * 0.55d)) : 1d))) - (Math.Pow((lz_253 / 14d), 2d) * 0.5d))));
}
public static Val LowSea_43_moveWhale(Val self, Val dt_256, Val sp_257) { _ = J.Set(self, N.wu, ref S[629], ((J.Gn(self, N.wu, ref S[627]) + ((J.N(sp_257) * J.N(dt_256)) / J.N(J.Get(self, N.wl, ref S[628])))) % 1d));
Val p_258 = J.M(J.Get(self, N.wc, ref S[630]), N.getPointAt, ref S[631], J.Get(self, N.wu, ref S[632]));
Val t_259 = J.M(J.Get(self, N.wc, ref S[633]), N.getTangentAt, ref S[634], J.Get(self, N.wu, ref S[635]));
_ = J.Set(self, N.wyaw, ref S[638], Lib.Atan2(J.Xn(t_259, ref S[636]), J.Zn(t_259, ref S[637])));
_ = J.Set(p_258, N.y, ref S[644], (((J.Yn(M_world.REED_120, ref S[639]) - 2.5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[640])) * 0.5d)) * 0.35d)) + ((J.Gn(self, N.blowT, ref S[642]) > 0d) ? (Lib.Sin((J.Gn(self, N.blowT, ref S[643]) * 9d)) * 0.25d) : 0d)));
_ = J.M(J.Get(self, N.wp, ref S[645]), N.copy, ref S[646], p_258);
_ = J.M(J.Get(J.Get(self, N.wh, ref S[647]), N.position, ref S[648]), N.copy, ref S[649], p_258);
_ = J.M(J.Get(J.Get(self, N.wh, ref S[650]), N.rotation, ref S[651]), N.set, ref S[652], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[653])) * 0.5d) + 1d)) * 0.02d), J.Get(self, N.wyaw, ref S[654]), 0d);
_ = J.M(J.Get(self, N.hole, ref S[655]), N.set, ref S[656], (J.Xn(p_258, ref S[657]) + (J.Xn(t_259, ref S[658]) * 7.5d)), 0d, (J.Zn(p_258, ref S[659]) + (J.Zn(t_259, ref S[660]) * 7.5d)));
_ = J.Set(J.Get(self, N.hole, ref S[667]), N.y, ref S[668], J.Add(J.M(self, N.back, ref S[662], J.X(J.Get(self, N.hole, ref S[663]), ref S[664]), J.Z(J.Get(self, N.hole, ref S[665]), ref S[666])), (Val)(0.2d)));
return default(Val);
}
public static Val LowSea_43_eelShape(Val self) { Val g_260 = J.Set(self, N.eg, ref S[669], (Val)new Three.Group());
Val m_261 = J.Set(self, N.em, ref S[670], M_entities.gloomMat_68(default(Val)));
Val h_262 = J.Set(self, N.eh, ref S[671], (Val)new Three.Group());
Val hd_263 = (Val)new Three.Mesh(M_entities.sootGeo_69(1.7d, J.A(J.A(1.57d, 0.5d, 1.1d, 0.5d), J.A(1.2d, 0.95d, 0.8d, 0.4d), J.A(1.95d, 0.95d, 0.8d, 0.4d)), 0.7d), m_261);
_ = J.M(J.Get(hd_263, N.scale, ref S[672]), N.set, ref S[673], 0.9d, 0.8d, 1.35d);
_ = J.M(h_262, N.add, ref S[674], hd_263);
Val eye_264 = (Val)new Three.MeshBasicMaterial(J.O(L7, 15269856d));
{ Arr t39 = (kept204 ??= J.It(J.A((-1d), 1d))); for (int it39 = 0; it39 < t39.n; it39++) { Val e_266 = t39.a[it39];
{ Val q_267 = (Val)new Three.Mesh(M_entities.sulkEye_70(0.4d, e_266, 0.25d, 0.45d), eye_264);
_ = J.M(J.Get(q_267, N.position, ref S[675]), N.set, ref S[676], (J.N(e_266) * 0.72d), 0.5d, 1.75d);
_ = J.Set(J.Get(q_267, N.rotation, ref S[678]), N.y, ref S[679], (J.N(e_266) * 0.35d));
_ = J.M(h_262, N.add, ref S[680], q_267);
} } }
_ = J.M(g_260, N.add, ref S[681], h_262);
Val sg_265 = M_entities.sootGeo_69(1.25d, J.A(J.A(1.57d, 0.05d, 1d, 0.45d)), 0.9d);
_ = J.Set(self, N.seg, ref S[682], J.A());
{ double i_268 = 0d;
for (; (i_268 < EEL_N_42); i_268++) { { Val q_269 = (Val)new Three.Mesh(sg_265, m_261);
double k_270 = Lib.Min(1d, (1.12d - (Math.Pow((i_268 / EEL_N_42), 1.6d) * 0.85d)));
_ = J.M(J.Get(q_269, N.scale, ref S[683]), N.set, ref S[684], k_270, k_270, (k_270 * 1.25d));
_ = J.Set(q_269, N.castShadow, ref S[685], true);
_ = J.M(g_260, N.add, ref S[686], q_269);
_ = J.M(J.Get(self, N.seg, ref S[687]), N.push, ref S[688], q_269);
} } }
_ = J.Set(J.Get(g_260, N.userData, ref S[690]), N.level, ref S[691], "reed");
_ = J.Set(g_260, N.visible, ref S[692], false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[693]), N.scene, ref S[694]), N.add, ref S[695], g_260);
_ = J.Set(self, N.eel, ref S[702], J.O(L19, on_34((Val)((J.Xn(J.Get(M_world.REED_120, N.lamp, ref S[696]), ref S[697]) - 34d)), (Val)((J.Zn(J.Get(M_world.REED_120, N.lamp, ref S[698]), ref S[699]) + 10d))), 0d, (J.T(J.Get(J.Get(self, N.S, ref S[700]), N.eel, ref S[701])) ? "gone" : "sleep"), 0d, 12d, J.A(), 0d));
{ double i_271 = 0d;
for (; (i_271 < ((EEL_N_42 * 4d) + 8d)); i_271++) { { _ = J.M(J.Get(J.Get(self, N.eel, ref S[703]), N.trail, ref S[704]), N.push, ref S[705], J.M(J.Get(J.Get(self, N.eel, ref S[706]), N.pos, ref S[707]), N.clone, ref S[708]));
} } }
return default(Val);
}
public static Val LowSea_43_at(Val self, Val who_272) { return (J.Eq(who_272, (Val)("letter")) ? J.Get(J.Get(J.Get(self, N.a, ref S[709]), N.hesper, ref S[710]), N.pos, ref S[711]) : (J.NN(out Val t42, J.GetK(J.Get(self, N.a, ref S[712]), who_272)) ? J.Get(t42, N.pos, ref S[713]) : default(Val)));
}
public static Val LowSea_43_named(Val self, Val who_273) { return J.GetK(NAMES_35, who_273);
}
public static Val LowSea_43_call(Val self, Val who_274, Val l_275, Val p51_2) { Val secs_276 = J.Def(p51_2) ? p51_2 : (Val)(4.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[714]), N.ui, ref S[715]), N.call, ref S[716], (J.T(out Val t43, (J.NN(out Val t44, J.GetK(NAMES_35, who_274)) ? J.At(J.M(t44, N.split, ref S[717], ","), 0d) : default(Val))) ? t43 : who_274), l_275, secs_276);
return default(Val);
}
public static Val LowSea_43_once(Val self, Val k_277, Val who_278, Val l_279, Val secs_280) { if (J.T(J.GetK(J.Get(self, N.said, ref S[718]), k_277))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[720]), k_277, 1d);
_ = J.M(self, N.call, ref S[721], who_278, l_279, secs_280);
return default(Val);
}
public static Val LowSea_43_win(Val self, Val k_281, Val p_282) { _ = J.M(J.Get(J.Get(self, N.G, ref S[722]), N.missions, ref S[723]), N.win, ref S[724], "reed", k_281, p_282);
_ = J.M(J.Get(self, N.G, ref S[725]), N.save, ref S[726]);
return default(Val);
}
public static Val LowSea_43_lines(Val self, Val id_283) { Val n_285 = default(Val);
Val S_284 = J.Get(self, N.S, ref S[727]);
n_285 = J.SetK(J.Get(self, N.said, ref S[730]), ("n" + J.S(id_283)), J.Add((J.NN(out Val t47, J.GetK(J.Get(self, N.said, ref S[729]), ("n" + J.S(id_283)))) ? t47 : (Val)((-1d))), (Val)(1d)));
Val pick_286(Val l_287) => J.At(l_287, (J.N(n_285) % J.Len(l_287)));
if (!J.T(J.Get(S_284, N.open, ref S[731]))) { return J.GetK(J.O(L5, pick_286(J.A(J.A("We don't sail any more. Nobody made it a rule, but since the big lamp went out, everyone's been too scared.", "Four of our boats never came home. They're still out there, going round in circles, because they can't see the harbor in the dark.", "You can borrow the Dabchick, she's by the jetty. I've stopped tying her up. She only wriggles loose and goes out by herself."), J.A("Sail close to a lost boat with your light on, and it'll follow you. Then you can lead it back here to us."))), pick_286(J.A(J.A("I built every single one of these eleven boats, and all they do now is sit here tied to the dock."), J.A("The Dabchick can jump, you know. Hit a wave straight on, then jump right at the top. If Hesper asks, you didn't hear that from me!"))), pick_286(J.A(J.A("There are eleven boats in the harbor and four still missing. I count them every day, just in case that's changed."), J.A("One of the missing boats only has a goat on it. It still counts.")))), id_283);
}
if (!J.T(J.Get(S_284, N.eel, ref S[732]))) { return J.GetK(J.O(L5, pick_286(J.A(J.A("The Far Lamp's up on that big rock. There are stairs on the side.", "There's a giant eel asleep at the bottom, and that's what put the lamp out. It hates bright light, so it'll wake up angry when you light the lamp.", "Good. Let it come. Get it into the beam, and then hit it with your boat."), J.A("I keep thinking about Juniper. She walked off into the dark with no light and terrible boots, and I just let her go."))), (J.T(J.Get(S_284, N.race, ref S[733])) ? pick_286(J.A(J.A("All right, you won. Shall we say best of three? Best of five?", "race"), J.A("I've put a feather on my mast. It doesn't do anything, but I feel faster.", "race"))) : J.A("It's two laps around the buoys. You can jump over the planks, or duck under them if you're as clever as me.", "The loser has to paint the winner's boat. Deal?", "race")), pick_286(J.A(J.A("Every boat's home! I've been counting them for so long that I don't know what to do with myself now."), J.A("That's Humble. She's older than the harbor, and she lets me sit on her. If you climb on and pour some water down her blowhole, you'll go flying!")))), id_283);
}
return J.GetK(J.O(L5, pick_286(J.A(J.A("That lamp burned for nine whole nights on one little coal. Now it's got a proper wick and three people arguing about who gets to fill it."), J.A("Five boats came in this morning that I'd never seen before. They saw the light from miles away! I've run out of rope to tie them up with."))), pick_286(J.A(J.A("Careful, the paint's still wet. It looks good, though!", "race"), J.A("You hit a sea monster with my boat. I'm not even angry. That was amazing.", "race"))), pick_286(J.A(J.A("I've started counting giant eels instead. There aren't any. It's a very easy job."), J.A("The goat wants to go sailing again.")))), id_283);
}
public static Val LowSea_43_talk(Val self, Val id_288) { Val race_290 = default(Val);
Val l_289 = J.M(self, N.lines, ref S[734], id_288);
race_290 = J.M(l_289, N.includes, ref S[735], "race");
_ = J.M(J.Get(J.Get(self, N.G, ref S[736]), N.ui, ref S[737]), N.say, ref S[738], J.GetK(NAMES_35, id_288), J.M(l_289, N.filter, ref S[739], J.F1((_57, q_291) => (Val)(!J.Eq(q_291, (Val)("race"))))), J.F0((_58) => { if (J.T(race_290)) { _ = J.M(self, N.startRace, ref S[740]);
}
return default(Val);
}));
return default(Val);
}
public static Val LowSea_43_interact(Val self, Val p_292) { Val G_293 = J.Get(self, N.G, ref S[741]);
if (((!J.Eq(J.Get(G_293, N.level, ref S[742]), (Val)("reed")) || J.T(J.Get(self, N.race, ref S[743]))) || J.T(J.Get(G_293, N.hang, ref S[744])))) { return Val.Null;
}
Val b_294 = J.M(J.Get(self, N.boat, ref S[745]), N.interact, ref S[746], p_292);
if (J.T(b_294)) { return b_294;
}
{ Arr t48 = J.Walk(J.Get(self, N.a, ref S[747])); for (int it48 = 0; it48 < t48.n; it48++) { string id_295 = J.S(t48.a[it48]);
{ if ((J.N(J.M(p_292, N.distanceTo, ref S[751], J.Get(J.GetK(J.Get(self, N.a, ref S[752]), id_295), N.pos, ref S[753]))) < 3.2d)) { return J.O(L20, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.GetK(NAMES_35, id_295), N.split, ref S[754], ","), 0d))), J.F0((_60) => J.M(self, N.talk, ref S[755], id_295)));
}
} } }
return Val.Null;
}
public static Val LowSea_43_boats(Val self, Val dt_296) { Val G_297 = J.Get(self, N.G, ref S[756]);
Val B_298 = J.Get(self, N.boat, ref S[757]);
Val E_299 = J.Get(self, N.eel, ref S[758]);
{ Arr t49 = J.It(J.Get(self, N.lost, ref S[759])); for (int it49 = 0; it49 < t49.n; it49++) { Val b_300 = t49.a[it49];
{ _ = J.M(J.Get(J.Get(J.Get(b_300, N.sh, ref S[760]), N.glow, ref S[761]), N.scale, ref S[762]), N.setScalar, ref S[763], (J.Eq(J.Get(b_300, N.state, ref S[764]), (Val)("adrift")) ? 0.01d : 1.4d));
double y0_301 = J.Yn(J.Get(b_300, N.pos, ref S[765]), ref S[766]);
if (J.Eq(J.Get(b_300, N.state, ref S[767]), (Val)("adrift"))) { double a_303 = ((J.N(J.Get(self, N.t, ref S[768])) * 0.16d) + (J.N(J.Get(b_300, N.i, ref S[769])) * 2d));
_ = J.Set(J.Tmp(out Val t50, J.Get(b_300, N.pos, ref S[770])), N.x, ref S[776], (J.Xn(t50, ref S[771]) + ((((J.Xn(M_world.REED_120, ref S[772]) + J.Xn(b_300, ref S[773])) + (Lib.Sin(a_303) * 5d)) - J.Xn(J.Get(b_300, N.pos, ref S[774]), ref S[775])) * Lib.Min(1d, (J.N(dt_296) * 0.6d)))));
_ = J.Set(J.Tmp(out Val t51, J.Get(b_300, N.pos, ref S[777])), N.z, ref S[783], (J.Zn(t51, ref S[778]) + ((((J.Zn(M_world.REED_120, ref S[779]) + J.Zn(b_300, ref S[780])) + (Lib.Cos(a_303) * 5d)) - J.Zn(J.Get(b_300, N.pos, ref S[781]), ref S[782])) * Lib.Min(1d, (J.N(dt_296) * 0.6d)))));
_ = J.Set(b_300, N.yaw, ref S[786], (J.Gn(b_300, N.yaw, ref S[784]) + (wrap_31(((a_303 + (Math.PI / 2d)) - J.Gn(b_300, N.yaw, ref S[785]))) * Lib.Min(1d, J.N(dt_296)))));
if ((((J.T(J.Get(B_298, N.on, ref S[787])) && !J.T(J.Get(self, N.race, ref S[788]))) && !J.T(J.Get(b_300, N.shy, ref S[789]))) && (Lib.Hypot((J.Xn(J.Get(b_300, N.pos, ref S[798]), ref S[799]) - J.Xn(J.Get(B_298, N.pos, ref S[800]), ref S[801])), (J.Zn(J.Get(b_300, N.pos, ref S[802]), ref S[803]) - J.Zn(J.Get(B_298, N.pos, ref S[804]), ref S[805]))) < 11d))) { _ = J.Set(b_300, N.state, ref S[806], "tow");
_ = J.M(J.Get(self, N.chain, ref S[807]), N.push, ref S[808], b_300);
_ = M_audio.bell_26((Val)((J.Len(J.Get(self, N.chain, ref S[809])) * 4d)), 0.7d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_28, N.copy, ref S[810], J.Get(b_300, N.pos, ref S[811])), N.setY, ref S[812], (J.Yn(J.Get(b_300, N.pos, ref S[813]), ref S[814]) + 2d)), J.O(L21, 30d, 16765056d, 5d, 0.9d, 0.5d));
_ = J.M(self, N.call, ref S[815], J.Get(b_300, N.who, ref S[816]), J.Get(b_300, N.see, ref S[817]), 5d);
if (J.Eq(J.Get(E_299, N.mode, ref S[818]), (Val)("sleep"))) { _ = J.Set(E_299, N.mode, ref S[819], "hunt");
_ = J.Set(E_299, N.t, ref S[820], (-7d));
}
}
_ = J.Set(b_300, N.shy, ref S[822], Lib.Max(0d, (J.N((J.T(out Val t52, J.Get(b_300, N.shy, ref S[821])) ? t52 : (Val)(0d))) - J.N(dt_296))));
} else if (J.Eq(J.Get(b_300, N.state, ref S[823]), (Val)("tow"))) { double k_304 = J.N(J.M(J.Get(self, N.chain, ref S[824]), N.indexOf, ref S[825], b_300));
Val L_305 = (J.T(k_304) ? J.At(J.Get(self, N.chain, ref S[826]), (k_304 - 1d)) : B_298);
double dx_306 = (J.Xn(J.Get(L_305, N.pos, ref S[827]), ref S[828]) - J.Xn(J.Get(b_300, N.pos, ref S[829]), ref S[830]));
double dz_307 = (J.Zn(J.Get(L_305, N.pos, ref S[831]), ref S[832]) - J.Zn(J.Get(b_300, N.pos, ref S[833]), ref S[834]));
double d_308 = (J.T(out double t53, Lib.Hypot(dx_306, dz_307)) ? t53 : 1d);
_ = J.Set(b_300, N.yaw, ref S[837], (J.Gn(b_300, N.yaw, ref S[835]) + (wrap_31((Lib.Atan2(dx_306, dz_307) - J.Gn(b_300, N.yaw, ref S[836]))) * Lib.Min(1d, (J.N(dt_296) * 5d)))));
if ((d_308 > 6.4d)) { double m_309 = Lib.Min((d_308 - 6.4d), (30d * J.N(dt_296)));
_ = J.Set(J.Tmp(out Val t54, J.Get(b_300, N.pos, ref S[838])), N.x, ref S[840], (J.Xn(t54, ref S[839]) + ((dx_306 / d_308) * m_309)));
_ = J.Set(J.Tmp(out Val t55, J.Get(b_300, N.pos, ref S[841])), N.z, ref S[843], (J.Zn(t55, ref S[842]) + ((dz_307 / d_308) * m_309)));
}
if ((Lib.Hypot(((J.Xn(J.Get(b_300, N.pos, ref S[852]), ref S[853]) - J.Xn(M_world.REED_120, ref S[854])) - J.Xn(DOCK_38, ref S[855])), ((J.Zn(J.Get(b_300, N.pos, ref S[856]), ref S[857]) - J.Zn(M_world.REED_120, ref S[858])) - J.Zn(DOCK_38, ref S[859]))) < 24d)) { _ = J.Set(b_300, N.state, ref S[860], "in");
_ = J.Set(self, N.chain, ref S[863], J.M(J.Get(self, N.chain, ref S[861]), N.filter, ref S[862], J.F1((_62, q_310) => (Val)(!J.Eq(q_310, b_300)))));
_ = J.M(self, N.arrive, ref S[864], b_300);
}
} else if (J.Eq(J.Get(b_300, N.state, ref S[865]), (Val)("in"))) { double dx_311 = (J.Xn(J.Get(b_300, N.berth, ref S[866]), ref S[867]) - J.Xn(J.Get(b_300, N.pos, ref S[868]), ref S[869]));
double dz_312 = (J.Zn(J.Get(b_300, N.berth, ref S[870]), ref S[871]) - J.Zn(J.Get(b_300, N.pos, ref S[872]), ref S[873]));
double d_313 = Lib.Hypot(dx_311, dz_312);
if ((d_313 > 0.4d)) { double m_314 = Lib.Min(d_313, (J.N(dt_296) * 7d));
_ = J.Set(J.Tmp(out Val t56, J.Get(b_300, N.pos, ref S[874])), N.x, ref S[876], (J.Xn(t56, ref S[875]) + ((dx_311 / d_313) * m_314)));
_ = J.Set(J.Tmp(out Val t57, J.Get(b_300, N.pos, ref S[877])), N.z, ref S[879], (J.Zn(t57, ref S[878]) + ((dz_312 / d_313) * m_314)));
_ = J.Set(b_300, N.yaw, ref S[883], (J.Gn(b_300, N.yaw, ref S[880]) + (wrap_31((J.N(((d_313 > 3d) ? (Val)(Lib.Atan2(dx_311, dz_312)) : J.At(J.GetK(BERTH_37, J.Get(b_300, N.i, ref S[881])), 2d))) - J.Gn(b_300, N.yaw, ref S[882]))) * Lib.Min(1d, (J.N(dt_296) * 3d)))));
} else { _ = J.Set(b_300, N.state, ref S[884], "home");
}
} else if (((J.T(J.Get(J.Get(self, N.S, ref S[885]), N.open, ref S[886])) && !J.T(J.Get(self, N.race, ref S[887]))) && (J.N(J.Get(b_300, N.i, ref S[889])) < 3d))) { _ = J.Set(b_300, N.u, ref S[892], J.Add(J.Get(b_300, N.u, ref S[890]), (Val)(((J.N(dt_296) * 5.5d) / J.Gn(self, N.len, ref S[891])))));
Val q_315 = J.M(self, N.on, ref S[893], J.Get(b_300, N.u, ref S[894]), (J.T((J.N(J.Get(b_300, N.i, ref S[895])) % 2d)) ? 11d : (-11d)));
if (J.T(J.Get(b_300, N.@out, ref S[896]))) { _ = J.Set(J.Tmp(out Val t58, J.Get(b_300, N.pos, ref S[897])), N.x, ref S[902], (J.Xn(t58, ref S[898]) + ((J.Xn(q_315, ref S[899]) - J.Xn(J.Get(b_300, N.pos, ref S[900]), ref S[901])) * Lib.Min(1d, J.N(dt_296)))));
_ = J.Set(J.Tmp(out Val t59, J.Get(b_300, N.pos, ref S[903])), N.z, ref S[908], (J.Zn(t59, ref S[904]) + ((J.Zn(q_315, ref S[905]) - J.Zn(J.Get(b_300, N.pos, ref S[906]), ref S[907])) * Lib.Min(1d, J.N(dt_296)))));
_ = J.Set(b_300, N.yaw, ref S[913], (J.Gn(b_300, N.yaw, ref S[909]) + (wrap_31((J.N(J.M(self, N.yawAt, ref S[910], J.Get(b_300, N.u, ref S[911]))) - J.Gn(b_300, N.yaw, ref S[912]))) * Lib.Min(1d, (J.N(dt_296) * 2d)))));
} else if ((Lib.Hypot((J.Xn(q_315, ref S[920]) - J.Xn(J.Get(b_300, N.pos, ref S[921]), ref S[922])), (J.Zn(q_315, ref S[923]) - J.Zn(J.Get(b_300, N.pos, ref S[924]), ref S[925]))) < 40d)) { _ = J.Set(b_300, N.@out, ref S[926], true);
}

}



Val y_302 = J.M(J.Get(self, N.sea, ref S[927]), N.surf, ref S[928], J.X(J.Get(b_300, N.pos, ref S[929]), ref S[930]), J.Z(J.Get(b_300, N.pos, ref S[931]), ref S[932]));
_ = J.Set(J.Get(b_300, N.pos, ref S[938]), N.y, ref S[939], ((J.Eq(J.Get(b_300, N.state, ref S[934]), (Val)("tow")) && (y0_301 > J.N(J.Add(y_302, (Val)(0.05d))))) ? (Val)(Lib.Max(J.N(y_302), (y0_301 + (J.Set(b_300, N.vy, ref S[936], (J.N((J.T(out Val t61, J.Get(b_300, N.vy, ref S[935])) ? t61 : (Val)(0d))) - (20d * J.N(dt_296)))) * J.N(dt_296))))) : J.Last((Val)(J.Set(b_300, N.vy, ref S[937], Lib.Min(9d, Lib.Max(0d, ((J.N(y_302) - y0_301) / Lib.Max(J.N(dt_296), 0.001d)))))), y_302)));
_ = M_boat.settle_23(J.Get(self, N.sea, ref S[940]), J.Get(b_300, N.sh, ref S[941]), J.Get(b_300, N.pos, ref S[942]), J.Gn(b_300, N.yaw, ref S[943]), dt_296, default(Val), 0d);
_ = J.M(J.Get(b_300, N.sh, ref S[944]), N.belly, ref S[945], ((J.Eq(J.Get(b_300, N.state, ref S[946]), (Val)("tow")) || J.T(J.Get(b_300, N.@out, ref S[947]))) ? 0.55d : 0.12d));
} } }
if ((J.T(J.Len(J.Get(self, N.chain, ref S[948]))) && !J.T(J.Get(B_298, N.on, ref S[949])))) { _ = J.Set(self, N.towT, ref S[951], J.Add((J.T(out Val t62, J.Get(self, N.towT, ref S[950])) ? t62 : (Val)(0d)), dt_296));
if ((J.N(J.Get(self, N.towT, ref S[953])) > 14d)) { { Arr t63 = J.It(J.Get(self, N.chain, ref S[954])); for (int it63 = 0; it63 < t63.n; it63++) { Val b_316 = t63.a[it63];
{ _ = J.Set(b_316, N.state, ref S[955], "adrift");
} } }
_ = J.Set(self, N.chain, ref S[956], J.A());
}
} else { _ = J.Set(self, N.towT, ref S[957], 0d);
}
return default(Val);
}
public static Val LowSea_43_arrive(Val self, Val b_317) { Val G_318 = J.Get(self, N.G, ref S[958]);
Val S_319 = J.Get(self, N.S, ref S[959]);
_ = J.SetK(J.Get(S_319, N.home, ref S[962]), J.Get(b_317, N.i, ref S[961]), 1d);
Val n_320 = J.M(J.Get(S_319, N.home, ref S[963]), N.reduce, ref S[964], J.F2((_64, a_321, c_322) => J.Add(a_321, c_322)), 0d);
_ = J.Set(J.Get(self, N.hl, ref S[966]), N.r, ref S[967], (13d + (J.N(n_320) * 7d)));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = M_audio.bell_26(J.At(J.A(0d, 4d, 7d, 12d), (J.N(n_320) - 1d)), 0.8d);
_ = M_fx.burst_22(J.M(J.M(v_28, N.copy, ref S[968], J.Get(b_317, N.pos, ref S[969])), N.setY, ref S[970], (J.Yn(J.Get(b_317, N.pos, ref S[971]), ref S[972]) + 3d)), J.O(L22, 50d, 16765056d, 8d, 1.1d, 0.6d, 4d));
_ = J.M(self, N.call, ref S[973], J.Get(b_317, N.who, ref S[974]), J.Get(b_317, N.home, ref S[975]), 4.5d);
_ = J.M(J.Get(G_318, N.ui, ref S[976]), N.objective, ref S[977], string.Concat("Boats home &nbsp; ", J.S(n_320), " / 4"), 5d);
{ Arr t66 = J.Walk(J.Get(self, N.a, ref S[978])); for (int it66 = 0; it66 < t66.n; it66++) { string id_323 = J.S(t66.a[it66]);
{ _ = J.M(J.GetK(J.Get(self, N.a, ref S[979]), id_323), N.play, ref S[980], "Cheer", true);
} } }
_ = J.M(G_318, N.save, ref S[981]);
if (J.Eq(n_320, (Val)(4d))) { _ = J.Set(self, N.openT, ref S[982], 3d);
}
return default(Val);
}
public static Val LowSea_43_open(Val self) { Val G_324 = default(Val);
G_324 = J.Get(self, N.G, ref S[983]);
_ = J.Set(J.Get(self, N.S, ref S[985]), N.open, ref S[986], 1d);
_ = J.Set(J.Get(self, N.heart, ref S[988]), N.awake, ref S[989], true);
_ = J.Set(self, N.chain, ref S[990], J.A());
if (J.T(J.M(J.A("hunt", "dive", "flinch"), N.includes, ref S[991], J.Get(J.Get(self, N.eel, ref S[992]), N.mode, ref S[993])))) { _ = J.Set(J.Get(self, N.eel, ref S[995]), N.mode, ref S[996], "sleep");
}
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(G_324, N.shake, ref S[997], 0.3d);
_ = J.M(G_324, N.save, ref S[998]);
if (J.T(J.Get(J.Get(self, N.boat, ref S[999]), N.on, ref S[1000]))) { _ = J.M(J.Get(self, N.boat, ref S[1001]), N.leave, ref S[1002], false);
_ = J.M(J.Get(G_324, N.player, ref S[1003]), N.teleport, ref S[1004], at_33((Val)((-96d)), (Val)(6d), 0.3d), (-1.6d));
}
_ = J.M(J.Get(G_324, N.story, ref S[1005]), N.scene, ref S[1006], J.A(J.A("hesper", "One. Two. Three. And the goat makes four.", "Let me do that again. One. Two. Three. Four.", "Excuse me. I have to go look at something behind that shed."), J.A("linnet", "There's nothing behind that shed. She just doesn't like people to see her cry."), J.A("cobb", "There were nineteen boats out there the night the big lamp died. Then a girl named Juniper walked in with a burning coal in a lantern. She was seasick the whole way out to that rock, and she gave the lamp every last bit of it.", "It burned for nine nights, and fifteen boats followed it in. I told her she ought to keep some for herself. She looked at me and said, \"What for?\""), J.A("hesper", "I'm back. It was just a shed.", "Now, about that lamp. There's a piece of the sun in it. It fell in the night everything went dark, and it won't stay lit, because the eel keeps putting it out.", "Get rid of that eel for us, and the piece is yours.")), J.F0((_66) => { _ = J.M(J.Get(G_324, N.ui, ref S[1007]), N.banner, ref S[1008], "the boats are in", "The Lantern Sea", "Four boats, and one very happy goat");
_ = J.M(self, N.win, ref S[1009], "boats", at_33((Val)((-92d)), (Val)(8d), 0d));
return default(Val);
}));
return default(Val);
}
public static Val LowSea_43_startRace(Val self) { Val G_325 = default(Val);
G_325 = J.Get(self, N.G, ref S[1010]);
Val B_326 = J.Get(self, N.boat, ref S[1011]);
_ = J.Set(self, N.chain, ref S[1012], J.A());
_ = J.M(J.Get(G_325, N.ui, ref S[1013]), N.fadeTo, ref S[1014], 1d, 0.4d);
if (!J.T(J.Get(self, N.riv, ref S[1015]))) { _ = J.Set(self, N.riv, ref S[1026], J.M(J.A(J.A("cobb", 1d, (-4.4d), 13150328d, 14178362d), J.A("linnet", 0.955d, 4.4d, 15243952d, 15777856d), J.A("hesper", 0.925d, (-1.6d), 4872826d, 10141912d)), N.map, ref S[1016], J.F1((_68, p68_0) => { Val id_328 = J.At(p68_0, 0d);
Val k_329 = J.At(p68_0, 1d);
Val side_330 = J.At(p68_0, 2d);
Val hull_331 = J.At(p68_0, 3d);
Val stripe_332 = J.At(p68_0, 4d);
Val sh_333 = M_boat.boatShape_22(J.O(L23, hull_331, stripe_332));
_ = J.Set(J.Get(J.Get(sh_333, N.g, ref S[1019]), N.userData, ref S[1020]), N.level, ref S[1021], "reed");
_ = J.M(J.Get(G_325, N.scene, ref S[1022]), N.add, ref S[1023], J.Get(sh_333, N.g, ref S[1024]));
_ = M_levels.placeNew_13(J.Get(sh_333, N.g, ref S[1025]));
return J.O(L24, id_328, k_329, side_330, sh_333, (Val)new Three.Vector3(), 0d, 0d);
})));
}
Val a_327 = J.M(self, N.on, ref S[1027], 0.985d, 1.5d);
_ = J.M(J.Get(B_326, N.pos, ref S[1028]), N.copy, ref S[1029], a_327);
_ = J.Set(B_326, N.ly, ref S[1030], default(Val));
_ = J.Set(B_326, N.yaw, ref S[1032], J.M(self, N.yawAt, ref S[1031], 0.985d));
_ = J.Set(B_326, N.sp, ref S[1033], 0d);
_ = J.Set(B_326, N.puff, ref S[1034], 0d);
_ = J.M(J.Get(G_325, N.player, ref S[1035]), N.teleport, ref S[1036], J.M(J.M(v_28, N.copy, ref S[1037], a_327), N.setY, ref S[1038], (J.Yn(a_327, ref S[1039]) + 1d)), J.Get(B_326, N.yaw, ref S[1040]));
if (!J.T(J.Get(B_326, N.on, ref S[1041]))) { _ = J.M(B_326, N.board, ref S[1042]);
}
_ = J.Set(B_326, N.seat, ref S[1043], Val.Null);
_ = J.Set(B_326, N.locked, ref S[1044], true);
if (J.NN(out Val t71, J.Get(G_325, N.snapCamera, ref S[1045]))) { _ = J.CS(t71, G_325); }
_ = J.Set(J.Get(Lib.g_window, N.__cam, ref S[1048]), N.yaw, ref S[1049], (J.Gn(B_326, N.yaw, ref S[1047]) + Math.PI));
_ = J.Set(self, N.race, ref S[1050], J.O(L25, (-3.6d), 0d, Val.Null, 0d));
{ Arr t73 = J.It(J.Get(self, N.riv, ref S[1051])); for (int it73 = 0; it73 < t73.n; it73++) { Val r_334 = t73.a[it73];
{ _ = J.Set(r_334, N.u, ref S[1053], (J.Eq(J.Get(r_334, N.id, ref S[1052]), (Val)("hesper")) ? (-0.036d) : (-0.015d)));
_ = J.Set(J.Get(J.Get(r_334, N.sh, ref S[1056]), N.g, ref S[1057]), N.visible, ref S[1058], true);
Val A_335 = J.GetK(J.Get(self, N.a, ref S[1059]), J.Get(r_334, N.id, ref S[1060]));
if (J.T(J.Get(A_335, N.col, ref S[1061]))) { _ = J.M(M_world.colliders_155, N.splice, ref S[1062], J.M(M_world.colliders_155, N.indexOf, ref S[1063], J.Get(A_335, N.col, ref S[1064])), 1d);
_ = J.Set(A_335, N.col, ref S[1065], Val.Null);
}
_ = J.Set(A_335, N.watch, ref S[1066], false);
_ = J.M(A_335, N.play, ref S[1067], "Idle");
_ = J.M(J.Get(r_334, N.pos, ref S[1068]), N.copy, ref S[1069], J.M(self, N.on, ref S[1070], J.Get(r_334, N.u, ref S[1071]), J.Get(r_334, N.side, ref S[1072])));
_ = J.Set(J.Get(r_334, N.pos, ref S[1075]), N.y, ref S[1076], J.Y(M_world.REED_120, ref S[1074]));
} } }
_ = J.M(J.Get(G_325, N.ui, ref S[1077]), N.fadeTo, ref S[1078], 0d, 0.5d);
return default(Val);
}
public static Val LowSea_43_raceStep(Val self, Val dt_336) { Val R_338 = default(Val);
Val G_337 = J.Get(self, N.G, ref S[1079]);
R_338 = J.Get(self, N.race, ref S[1080]);
Val B_339 = J.Get(self, N.boat, ref S[1081]);
Val was_340 = J.Get(R_338, N.t, ref S[1082]);
_ = J.Set(R_338, N.t, ref S[1084], J.Add(J.Get(R_338, N.t, ref S[1083]), dt_336));
{ Arr t76 = (kept205 ??= J.It(J.A(3d, 2d, 1d))); for (int it76 = 0; it76 < t76.n; it76++) { Val k_348 = t76.a[it76];
{ if (((J.N(was_340) < (-J.N(k_348))) && (J.N(J.Get(R_338, N.t, ref S[1086])) >= (-J.N(k_348))))) { _ = J.M(J.Get(G_337, N.ui, ref S[1087]), N.objective, ref S[1088], Lib.String(k_348), 0.9d);
_ = M_audio.bell_26((Val)((-5d)), 0.6d);
}
} } }
if (((J.N(was_340) < 0d) && (J.N(J.Get(R_338, N.t, ref S[1090])) >= 0d))) { _ = J.M(J.Get(G_337, N.ui, ref S[1091]), N.objective, ref S[1092], "Go!", 1.4d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.Set(B_339, N.locked, ref S[1093], false);
}
if ((!J.T(J.Get(B_339, N.on, ref S[1094])) && (J.N(J.Get(R_338, N.t, ref S[1096])) > 0d))) { if ((J.N(J.Set(R_338, N.@out, ref S[1100], J.Add(J.Get(R_338, N.@out, ref S[1099]), dt_336))) > 9d)) { return J.M(self, N.endRace, ref S[1101], 0d);
}
} else { _ = J.Set(R_338, N.@out, ref S[1102], 0d);
}
double best_341 = 0d;
double bd_342 = 1000000000d;
double n_343 = J.Len(J.Get(self, N.pts, ref S[1103]));
{ double i_349 = 0d;
for (; (i_349 < n_343); i_349++) { { Val q_350 = J.At(J.Get(self, N.pts, ref S[1104]), i_349);
double d_351 = (Math.Pow((J.Xn(q_350, ref S[1105]) - J.Xn(J.Get(B_339, N.pos, ref S[1106]), ref S[1107])), 2d) + Math.Pow((J.Zn(q_350, ref S[1108]) - J.Zn(J.Get(B_339, N.pos, ref S[1109]), ref S[1110])), 2d));
if ((d_351 < bd_342)) { _ = (bd_342 = d_351);
_ = (best_341 = i_349);
}
} } }
double u_344 = (best_341 / n_343);
if (J.Eq(J.Get(R_338, N.last, ref S[1111]), Val.Null)) { _ = J.Set(R_338, N.last, ref S[1112], u_344);
_ = J.Set(R_338, N.prog, ref S[1113], ((u_344 > 0.5d) ? (u_344 - 1d) : u_344));
}
double du_345 = ((((u_344 - J.N(J.Get(R_338, N.last, ref S[1114]))) + 1.5d) % 1d) - 0.5d);
if (((Math.Abs(du_345) < 0.09d) && (bd_342 < 400d))) { _ = J.Set(R_338, N.prog, ref S[1116], (J.Gn(R_338, N.prog, ref S[1115]) + du_345));
_ = J.Set(R_338, N.last, ref S[1117], u_344);
} else if ((bd_342 > 700d)) { _ = J.M(J.Get(G_337, N.ui, ref S[1118]), N.hint, ref S[1119], "You've missed the course! The buoys are back that way!", 1.5d);
}

double place_346 = 1d;
{ Arr t77 = J.It(J.Get(self, N.riv, ref S[1120])); for (int it77 = 0; it77 < t77.n; it77++) { Val r_352 = t77.a[it77];
{ if ((J.N(J.Get(R_338, N.t, ref S[1122])) > 0d)) { double gap_357 = (J.Gn(R_338, N.prog, ref S[1123]) - J.N(J.Get(r_352, N.u, ref S[1124])));
double sp_358 = ((((17.6d + Lib.Max((-4.5d), Lib.Min(2.4d, (gap_357 * 28d)))) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1125])) * 0.8d)), J.Get(r_352, N.side, ref S[1126])))) * 1.4d)) * J.N(J.Get(r_352, N.k, ref S[1127]))) * Lib.Min(1d, (J.N(J.Get(R_338, N.t, ref S[1128])) / 1.8d)));
_ = J.Set(r_352, N.u, ref S[1131], J.Add(J.Get(r_352, N.u, ref S[1129]), (Val)(((sp_358 * J.N(dt_336)) / J.Gn(self, N.len, ref S[1130])))));
}
Val q_353 = J.M(self, N.on, ref S[1132], J.Get(r_352, N.u, ref S[1133]), J.Add(J.Get(r_352, N.side, ref S[1134]), (Val)((Lib.Sin(((J.N(J.Get(self, N.t, ref S[1135])) * 0.45d) + (J.N(J.Get(r_352, N.side, ref S[1136])) * 3d))) * 1.3d))));
_ = J.Set(J.Get(r_352, N.pos, ref S[1139]), N.x, ref S[1140], J.X(q_353, ref S[1138]));
_ = J.Set(J.Get(r_352, N.pos, ref S[1143]), N.z, ref S[1144], J.Z(q_353, ref S[1142]));
Val y_354 = J.M(J.Get(self, N.sea, ref S[1145]), N.surf, ref S[1146], J.X(q_353, ref S[1147]), J.Z(q_353, ref S[1148]));
double vs_355 = ((J.N(y_354) - J.N((J.NN(out Val t80, J.Get(r_352, N.ly, ref S[1149])) ? t80 : y_354))) / Lib.Max(J.N(dt_336), 0.001d));
_ = J.Set(r_352, N.ly, ref S[1150], y_354);
_ = J.Set(r_352, N.vy, ref S[1152], (J.N(J.Get(r_352, N.vy, ref S[1151])) - (GRV_44 * J.N(dt_336))));
_ = J.Set(J.Tmp(out Val t81, J.Get(r_352, N.pos, ref S[1153])), N.y, ref S[1156], (J.Yn(t81, ref S[1154]) + (J.N(J.Get(r_352, N.vy, ref S[1155])) * J.N(dt_336))));
if (((J.Yn(J.Get(r_352, N.pos, ref S[1159]), ref S[1160]) <= J.N(y_354)) || ((J.N(J.Get(r_352, N.vy, ref S[1162])) > (vs_355 - 0.8d)) && ((J.Yn(J.Get(r_352, N.pos, ref S[1165]), ref S[1166]) - J.N(y_354)) < 0.3d)))) { if ((J.N(J.Get(r_352, N.air, ref S[1168])) > 0.4d)) { _ = M_fx.burst_22(J.Get(r_352, N.pos, ref S[1169]), J.O(L22, 24d, 15006463d, 7d, 0.6d, 0.5d, 3d));
}
_ = J.Set(J.Get(r_352, N.pos, ref S[1171]), N.y, ref S[1172], y_354);
_ = J.Set(r_352, N.vy, ref S[1173], Lib.Max((-10d), Lib.Min(11d, vs_355)));
_ = J.Set(r_352, N.air, ref S[1174], 0d);
} else { _ = J.Set(r_352, N.air, ref S[1176], J.Add((J.T(out Val t83, J.Get(r_352, N.air, ref S[1175])) ? t83 : (Val)(0d)), dt_336));
}
_ = M_boat.settle_23(J.Get(self, N.sea, ref S[1177]), J.Get(r_352, N.sh, ref S[1178]), J.Get(r_352, N.pos, ref S[1179]), J.N(J.M(self, N.yawAt, ref S[1180], J.Get(r_352, N.u, ref S[1181]))), dt_336, default(Val), 0d);
_ = J.M(J.Get(r_352, N.sh, ref S[1182]), N.belly, ref S[1183], 0.95d);
Val A_356 = J.GetK(J.Get(self, N.a, ref S[1184]), J.Get(r_352, N.id, ref S[1185]));
_ = J.Set(J.Tmp(out Val t84, J.M(J.Get(A_356, N.pos, ref S[1186]), N.copy, ref S[1187], J.Get(r_352, N.pos, ref S[1188]))), N.y, ref S[1190], (J.Yn(t84, ref S[1189]) + 0.32d));
_ = J.Set(A_356, N.yaw, ref S[1193], J.M(self, N.yawAt, ref S[1191], J.Get(r_352, N.u, ref S[1192])));
if ((J.N(J.Get(r_352, N.u, ref S[1196])) > J.Gn(R_338, N.prog, ref S[1197]))) { place_346++;
}
} } }
double lap_347 = Lib.Max(1d, Lib.Min(LAPS_41, (Math.Floor(J.Gn(R_338, N.prog, ref S[1198])) + 1d)));
if ((J.N(J.Get(R_338, N.t, ref S[1200])) > 1.4d)) { _ = J.M(J.Get(G_337, N.ui, ref S[1201]), N.objective, ref S[1202], string.Concat(new string[] { J.S(J.At(J.A("", "1st", "2nd", "3rd", "4th"), place_346)), " &nbsp; lap ", J.S(lap_347), " / ", J.S(LAPS_41) }), 0.4d);
}
if (((J.T(J.Get(R_338, N.place, ref S[1203])) && (place_346 < J.N(J.Get(R_338, N.place, ref S[1205])))) && (J.N(J.Get(R_338, N.t, ref S[1207])) > 4d))) { _ = M_audio.sfx_20((Val)("chime"), default(Val));
if ((Lib.Random() < 0.5d)) { _ = J.M(self, N.call, ref S[1208], (J.T(out Val t85, (J.NN(out Val t86, J.M(J.Get(self, N.riv, ref S[1209]), N.find, ref S[1210], J.F1((_70, r_359) => (Val)(((J.N(J.Get(r_359, N.u, ref S[1213])) < J.Gn(R_338, N.prog, ref S[1214])) && (J.N(J.Get(r_359, N.u, ref S[1217])) > (J.Gn(R_338, N.prog, ref S[1218]) - 0.03d))))))) ? J.Get(t86, N.id, ref S[1219]) : default(Val))) ? t85 : (Val)("cobb")), J.At(J.A("Hey! That was my wind!", "Watch the paint!", "She's not even trying, Cobb!"), Math.Floor((Lib.Random() * 3d))), 2.4d);
}
}
_ = J.Set(R_338, N.place, ref S[1220], place_346);
if ((J.Gn(R_338, N.prog, ref S[1222]) >= LAPS_41)) { _ = J.M(self, N.endRace, ref S[1223], place_346);
}
return default(Val);
}
public static Val LowSea_43_endRace(Val self, Val place_360) { Val G_361 = J.Get(self, N.G, ref S[1224]);
Val B_362 = J.Get(self, N.boat, ref S[1225]);
bool first_363 = !J.T(J.Get(J.Get(self, N.S, ref S[1226]), N.race, ref S[1227]));
_ = J.Set(self, N.race, ref S[1228], Val.Null);
_ = J.Set(B_362, N.locked, ref S[1229], false);
{ Arr t88 = J.It(J.Get(self, N.riv, ref S[1230])); for (int it88 = 0; it88 < t88.n; it88++) { Val r_364 = t88.a[it88];
{ _ = J.Set(J.Get(J.Get(r_364, N.sh, ref S[1233]), N.g, ref S[1234]), N.visible, ref S[1235], false);
_ = J.M(J.GetK(J.Get(self, N.a, ref S[1236]), J.Get(r_364, N.id, ref S[1237])), N.stand, ref S[1238], J.GetK(J.Get(self, N.spot, ref S[1239]), J.Get(r_364, N.id, ref S[1240])));
} } }
if (!J.T(place_360)) { _ = J.M(J.Get(G_361, N.ui, ref S[1241]), N.hint, ref S[1242], "Talk to Cobb if you want to race again.", 5d);
return default(Val);
}
if (J.Eq(place_360, (Val)(1d))) { _ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.Set(J.Get(self, N.S, ref S[1244]), N.race, ref S[1245], 1d);
_ = J.M(self, N.call, ref S[1246], "cobb", (first_363 ? "Beaten by a boat I built myself! I'm going to call that a win for me." : "You beat me again! It has to be the boat."), 6d);
if (first_363) { _ = J.M(self, N.win, ref S[1247], "race", J.M(v2_29, N.set, ref S[1248], (J.Xn(J.Get(B_362, N.pos, ref S[1249]), ref S[1250]) + (Lib.Sin(J.Gn(B_362, N.yaw, ref S[1251])) * 9d)), (J.Yn(J.Get(B_362, N.pos, ref S[1252]), ref S[1253]) + 1.6d), (J.Zn(J.Get(B_362, N.pos, ref S[1254]), ref S[1255]) + (Lib.Cos(J.Gn(B_362, N.yaw, ref S[1256])) * 9d))));
}
} else { _ = M_audio.sfx_20((Val)("fall"), default(Val));
_ = J.M(self, N.call, ref S[1257], (J.Eq(place_360, (Val)(4d)) ? "linnet" : "cobb"), (J.Eq(place_360, (Val)(4d)) ? "I'm nine years old and I beat you!" : "That was close! Try saving your wind for the planks."), 5d);
_ = J.M(J.Get(G_361, N.ui, ref S[1258]), N.objective, ref S[1259], string.Concat(J.S(J.GetK(J.A("", "", "2nd", "3rd", "4th"), place_360)), ". Talk to Cobb to go again"), 7d);
}
_ = J.M(G_361, N.save, ref S[1260]);
return default(Val);
}
public static Val LowSea_43_kindle(Val self) { Val E_367 = default(Val);
Val G_365 = J.Get(self, N.G, ref S[1261]);
Val L_366 = J.Get(self, N.far, ref S[1262]);
E_367 = J.Get(self, N.eel, ref S[1263]);
if (J.T(J.Get(L_366, N.lit, ref S[1264]))) { return default(Val);
}
_ = J.Set(L_366, N.lit, ref S[1265], true);
_ = J.Set(L_366, N.grow, ref S[1266], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[1267]), J.O(L21, 80d, 16769184d, 12d, 1.2d, 0.7d));
_ = J.M(G_365, N.shake, ref S[1268], 0.4d);
if (!J.T(J.Get(J.Get(self, N.S, ref S[1269]), N.open, ref S[1270]))) { _ = J.Set(self, N.snuffT, ref S[1271], 2.4d);
return default(Val);
}
_ = J.Set(E_367, N.mode, ref S[1272], "rise");
_ = J.Set(E_367, N.t, ref S[1273], 0d);
_ = J.Set(E_367, N.hp, ref S[1277], ((J.Gn(E_367, N.hp, ref S[1275]) > 0d) ? J.Gn(E_367, N.hp, ref S[1276]) : 12d));
_ = J.M(J.Get(E_367, N.pos, ref S[1278]), N.copy, ref S[1279], J.M(self, N.on, ref S[1280], 0.5d));
_ = J.M(J.Get(E_367, N.pos, ref S[1281]), N.set, ref S[1282], ((J.Xn(M_world.REED_120, ref S[1283]) + J.Xn(J.Get(M_world.REED_120, N.lamp, ref S[1284]), ref S[1285])) - 30d), J.Y(M_world.REED_120, ref S[1286]), ((J.Zn(M_world.REED_120, ref S[1287]) + J.Zn(J.Get(M_world.REED_120, N.lamp, ref S[1288]), ref S[1289])) + 14d));
_ = J.M(J.Get(E_367, N.trail, ref S[1290]), N.forEach, ref S[1291], J.F1((_73, q_368) => J.M(q_368, N.copy, ref S[1292], J.Get(E_367, N.pos, ref S[1293]))));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(self, N.call, ref S[1294], "hesper", "The eel's awake! Get back to the boat, and keep the light between you and it!", 6d);
return default(Val);
}
public static Val LowSea_43_get_boss(Val self) { Val E_369 = default(Val);
E_369 = J.Get(self, N.eel, ref S[1295]);
return (J.T(J.M(J.A("boss", "lit", "reel"), N.includes, ref S[1296], J.Get(E_369, N.mode, ref S[1297]))) ? (J.T(out Val t91, J.Get(self, N.bossO, ref S[1298])) ? t91 : (Val)J.Set(self, N.bossO, ref S[1302], (Val)J.O0().Put(N.name, "The Slick").Put(N.maxHp, 12d).Getter(N.hp, J.F0((self75) => { return J.Get(E_369, N.hp, ref S[1299]);
})).Getter(N.dead, J.F0((self76) => { return (Val)((J.Gn(E_369, N.hp, ref S[1301]) <= 0d));
})))) : Val.Null);
}
public static Val LowSea_43_hitEel(Val self, Val n_370, Val p_371) { Val G_372 = J.Get(self, N.G, ref S[1303]);
Val E_373 = J.Get(self, N.eel, ref S[1304]);
if ((J.Gn(E_373, N.hp, ref S[1306]) <= 0d)) { return default(Val);
}
_ = J.Set(E_373, N.hp, ref S[1308], (J.Gn(E_373, N.hp, ref S[1307]) - J.N(n_370)));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
if (J.NN(out Val t92, J.Get(G_372, N.hitStop, ref S[1309]))) { _ = J.CS(t92, G_372, ((J.N(n_370) > 1d) ? 0.12d : 0.04d)); }
_ = M_fx.burst_22(J.M(J.M(v_28, N.copy, ref S[1310], p_371), N.setY, ref S[1311], (J.Yn(p_371, ref S[1312]) + 1d)), J.O(L21, ((J.N(n_370) > 1d) ? 80d : 20d), 9399551d, ((J.N(n_370) > 1d) ? 13d : 6d), 0.9d, 0.7d));
if ((J.N(n_370) > 1d)) { _ = J.M(G_372, N.shake, ref S[1313], 0.7d);
_ = M_input.rumble_8(1d, 0.7d, 260d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.Set(E_373, N.mode, ref S[1314], "reel");
_ = J.Set(E_373, N.t, ref S[1315], 0d);
_ = J.M(self, N.once, ref S[1316], ("ram" + J.S(J.Get(E_373, N.hp, ref S[1317]))), J.At(J.A("linnet", "cobb", "hesper"), (Math.Floor((J.Gn(E_373, N.hp, ref S[1318]) / 4d)) % 3d)), J.At(J.A("You rammed it! You actually rammed it!", "Be careful with my boat!", "Look out, it's coming around for another go!"), (Math.Floor((J.Gn(E_373, N.hp, ref S[1319]) / 4d)) % 3d)), 3.5d);
}
if ((J.Gn(E_373, N.hp, ref S[1321]) <= 0d)) { _ = J.Set(E_373, N.mode, ref S[1322], "dying");
_ = J.Set(E_373, N.t, ref S[1323], 0d);
if (J.NN(out Val t93, J.Get(G_372, N.slowMo, ref S[1324]))) { _ = J.CS(t93, G_372, 0.6d); }
}
return default(Val);
}
public static Val LowSea_43_eelStep(Val self, Val dt_374) { Val E_376 = default(Val);
bool lit_386 = default(bool);
double dv_387 = default(double);
Val G_375 = J.Get(self, N.G, ref S[1325]);
E_376 = J.Get(self, N.eel, ref S[1326]);
Val B_377 = J.Get(self, N.boat, ref S[1327]);
Val g_378 = J.Get(self, N.eg, ref S[1328]);
_ = J.Set(E_376, N.t, ref S[1330], J.Add(J.Get(E_376, N.t, ref S[1329]), dt_374));
bool vis_379 = (!J.T(J.M(J.A("gone", "sleep"), N.includes, ref S[1331], J.Get(E_376, N.mode, ref S[1332]))) && !(J.Eq(J.Get(E_376, N.mode, ref S[1333]), (Val)("hunt")) && (J.N(J.Get(E_376, N.t, ref S[1335])) < 0d)));
_ = J.Set(g_378, N.visible, ref S[1336], vis_379);
if (!vis_379) { if ((J.Eq(J.Get(E_376, N.mode, ref S[1337]), (Val)("hunt")) && !J.T(J.Len(J.Get(self, N.chain, ref S[1338]))))) { _ = J.Set(E_376, N.mode, ref S[1339], "sleep");
}
if (((J.Eq(J.Get(E_376, N.mode, ref S[1340]), (Val)("sleep")) && J.T(J.Len(J.Get(self, N.chain, ref S[1341])))) && !J.T(J.Get(self, N.race, ref S[1342])))) { _ = J.Set(E_376, N.mode, ref S[1343], "hunt");
_ = J.Set(E_376, N.t, ref S[1344], (-5d));
}
if (((J.Eq(J.Get(E_376, N.mode, ref S[1345]), (Val)("hunt")) && (J.N(J.Get(E_376, N.t, ref S[1347])) < 0d)) && (J.N(J.Add(J.Get(E_376, N.t, ref S[1349]), dt_374)) >= 0d))) { _ = J.Set(E_376, N.t, ref S[1350], 0.01d);
Val l_389 = J.At(J.Get(self, N.chain, ref S[1351]), (J.Len(J.Get(self, N.chain, ref S[1352])) - 1d));
double a_390 = (J.Gn(l_389, N.yaw, ref S[1353]) + Math.PI);
_ = J.M(J.Get(E_376, N.pos, ref S[1354]), N.set, ref S[1355], (J.Xn(J.Get(l_389, N.pos, ref S[1356]), ref S[1357]) + (Lib.Sin(a_390) * 34d)), J.Y(M_world.REED_120, ref S[1358]), (J.Zn(J.Get(l_389, N.pos, ref S[1359]), ref S[1360]) + (Lib.Cos(a_390) * 34d)));
_ = J.M(self, N.keep, ref S[1361], J.Get(E_376, N.pos, ref S[1362]), 118d);
_ = J.M(J.Get(E_376, N.trail, ref S[1363]), N.forEach, ref S[1364], J.F1((_79, q_391) => J.M(q_391, N.copy, ref S[1365], J.Get(E_376, N.pos, ref S[1366]))));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(self, N.once, ref S[1367], "slick", "Hesper", "There's something behind you! Don't let it get the boat at the back!", 5d);
}
return default(Val);
}
Val want_380 = Val.Null;
double sp_381 = 0d;
double turn_382 = 1.9d;
Val last_383 = J.At(J.Get(self, N.chain, ref S[1368]), (J.Len(J.Get(self, N.chain, ref S[1369])) - 1d));
if (J.Eq(J.Get(E_376, N.mode, ref S[1370]), (Val)("hunt"))) { if (!J.T(last_383)) { _ = J.Set(E_376, N.mode, ref S[1371], "dive");
_ = J.Set(E_376, N.t, ref S[1372], 0d);
} else { _ = (want_380 = J.Get(last_383, N.pos, ref S[1373]));
_ = (sp_381 = (13.5d + Lib.Min(3d, (J.N(J.Get(E_376, N.t, ref S[1374])) * 0.1d))));
_ = (turn_382 = 2.6d);
if ((Lib.Hypot((J.Xn(want_380, ref S[1381]) - J.Xn(J.Get(E_376, N.pos, ref S[1382]), ref S[1383])), (J.Zn(want_380, ref S[1384]) - J.Zn(J.Get(E_376, N.pos, ref S[1385]), ref S[1386]))) < 2.8d)) { _ = J.M(J.Get(self, N.chain, ref S[1387]), N.pop, ref S[1388]);
_ = J.Set(last_383, N.state, ref S[1389], "adrift");
_ = J.Set(last_383, N.shy, ref S[1390], 4d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(v_28, N.copy, ref S[1391], J.Get(last_383, N.pos, ref S[1392])), J.O(L21, 60d, 9399551d, 9d, 0.9d, 0.7d));
_ = J.M(self, N.call, ref S[1393], J.Get(last_383, N.who, ref S[1394]), (J.Eq(J.Get(last_383, N.i, ref S[1395]), (Val)(3d)) ? "MEH!" : "It's got us! Please come back!"), 3.5d);
_ = J.M(G_375, N.shake, ref S[1396], 0.3d);
_ = J.Set(E_376, N.mode, ref S[1397], "dive");
_ = J.Set(E_376, N.t, ref S[1398], 0d);
}
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1399]), (Val)("flinch"))) { _ = (sp_381 = 9d);
_ = (want_380 = J.M(v2_29, N.set, ref S[1400], (J.Xn(J.Get(E_376, N.pos, ref S[1401]), ref S[1402]) + (Lib.Sin(J.N(J.Get(E_376, N.away, ref S[1403]))) * 30d)), 0d, (J.Zn(J.Get(E_376, N.pos, ref S[1404]), ref S[1405]) + (Lib.Cos(J.N(J.Get(E_376, N.away, ref S[1406]))) * 30d))));
if ((J.N(J.Get(E_376, N.t, ref S[1408])) > 3.2d)) { _ = J.Set(E_376, N.mode, ref S[1409], "hunt");
_ = J.Set(E_376, N.t, ref S[1410], 0.01d);
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1411]), (Val)("dive"))) { _ = (sp_381 = 8d);
if ((J.N(J.Get(E_376, N.t, ref S[1413])) > 1.6d)) { _ = J.Set(E_376, N.mode, ref S[1415], (J.T(J.Len(J.Get(self, N.chain, ref S[1414]))) ? "hunt" : "sleep"));
_ = J.Set(E_376, N.t, ref S[1416], (-9d));
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1417]), (Val)("rise"))) { _ = (want_380 = J.Get(B_377, N.pos, ref S[1418]));
_ = (sp_381 = 9d);
if ((J.N(J.Get(E_376, N.t, ref S[1420])) > 1.5d)) { _ = J.Set(E_376, N.mode, ref S[1421], "boss");
_ = J.Set(E_376, N.t, ref S[1422], 0d);
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1423]), (Val)("boss"))) { bool far_392 = !J.T(J.Get(B_377, N.on, ref S[1424]));
double a_393 = (J.N(J.Get(self, N.t, ref S[1425])) * 0.35d);
_ = (want_380 = (far_392 ? J.M(v2_29, N.set, ref S[1426], (J.Xn(J.Get(self, N.rock, ref S[1427]), ref S[1428]) + (Lib.Sin(a_393) * 32d)), 0d, (J.Zn(J.Get(self, N.rock, ref S[1429]), ref S[1430]) + (Lib.Cos(a_393) * 32d))) : J.Get(B_377, N.pos, ref S[1431])));
_ = (sp_381 = (far_392 ? 9d : (15d + ((12d - J.Gn(E_376, N.hp, ref S[1432])) * 0.35d))));
double d_394 = Lib.Hypot((J.Xn(J.Get(B_377, N.pos, ref S[1433]), ref S[1434]) - J.Xn(J.Get(E_376, N.pos, ref S[1435]), ref S[1436])), (J.Zn(J.Get(B_377, N.pos, ref S[1437]), ref S[1438]) - J.Zn(J.Get(E_376, N.pos, ref S[1439]), ref S[1440])));
if ((d_394 > 60d)) { _ = (sp_381 += 10d);
}
if ((((J.T(J.Get(B_377, N.on, ref S[1441])) && (d_394 < 3.2d)) && !J.T(J.Get(G_375, N.peace, ref S[1442]))) && (J.Gn(J.Get(G_375, N.player, ref S[1445]), N.iframes, ref S[1446]) <= 0d))) { _ = J.M(J.Get(G_375, N.player, ref S[1447]), N.hurt, ref S[1448], J.Get(E_376, N.pos, ref S[1449]), G_375);
_ = J.Set(B_377, N.sp, ref S[1451], Lib.Max(J.N(J.Get(B_377, N.sp, ref S[1450])), 18d));
_ = J.Set(B_377, N.vy, ref S[1452], 9d);
_ = J.Set(B_377, N.air, ref S[1453], true);
_ = J.Set(B_377, N.airT, ref S[1454], 0d);
_ = J.Set(E_376, N.mode, ref S[1455], "flinch2");
_ = J.Set(E_376, N.t, ref S[1456], 0d);
_ = J.Set(E_376, N.away, ref S[1465], Lib.Atan2((J.Xn(J.Get(E_376, N.pos, ref S[1457]), ref S[1458]) - J.Xn(J.Get(B_377, N.pos, ref S[1459]), ref S[1460])), (J.Zn(J.Get(E_376, N.pos, ref S[1461]), ref S[1462]) - J.Zn(J.Get(B_377, N.pos, ref S[1463]), ref S[1464]))));
}
if (J.T(J.M(self, N.inBeam, ref S[1466], J.Get(E_376, N.pos, ref S[1467])))) { _ = J.Set(E_376, N.mode, ref S[1468], "lit");
_ = J.Set(E_376, N.t, ref S[1469], 0d);
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.Get(E_376, N.pos, ref S[1470]), J.O(L21, 50d, 16771248d, 7d, 0.9d, 0.6d));
if (!J.T(J.Get(J.Get(self, N.said, ref S[1471]), N.lit, ref S[1472]))) { _ = J.Set(J.Get(self, N.said, ref S[1474]), N.lit, ref S[1475], 1d);
_ = J.M(self, N.call, ref S[1476], "hesper", "The light's frozen it! Quick, hit it with the boat!", 5d);
}
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1477]), (Val)("flinch2"))) { _ = (sp_381 = 13d);
_ = (want_380 = J.M(v2_29, N.set, ref S[1478], (J.Xn(J.Get(E_376, N.pos, ref S[1479]), ref S[1480]) + (Lib.Sin(J.N(J.Get(E_376, N.away, ref S[1481]))) * 30d)), 0d, (J.Zn(J.Get(E_376, N.pos, ref S[1482]), ref S[1483]) + (Lib.Cos(J.N(J.Get(E_376, N.away, ref S[1484]))) * 30d))));
if ((J.N(J.Get(E_376, N.t, ref S[1486])) > 2.2d)) { _ = J.Set(E_376, N.mode, ref S[1487], "boss");
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1488]), (Val)("lit"))) { if ((J.N(J.Get(E_376, N.t, ref S[1490])) > 5.5d)) { _ = J.Set(E_376, N.mode, ref S[1491], "flinch2");
_ = J.Set(E_376, N.t, ref S[1492], 0d);
_ = J.Set(E_376, N.away, ref S[1493], (Lib.Random() * 6d));
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1494]), (Val)("reel"))) { _ = (sp_381 = 24d);
_ = (turn_382 = 4d);
_ = (want_380 = J.M(v2_29, N.set, ref S[1495], (J.Xn(J.Get(self, N.rock, ref S[1496]), ref S[1497]) + (Lib.Sin(J.N(J.Get(self, N.t, ref S[1498]))) * 60d)), 0d, (J.Zn(J.Get(self, N.rock, ref S[1499]), ref S[1500]) + 60d)));
if ((J.N(J.Get(E_376, N.t, ref S[1502])) > 2.6d)) { _ = J.Set(E_376, N.mode, ref S[1503], "boss");
_ = J.Set(E_376, N.t, ref S[1504], 0d);
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1505]), (Val)("dying"))) { if ((Lib.Random() < (J.N(dt_374) * 14d))) { Val q_395 = J.At(J.Get(self, N.seg, ref S[1506]), Math.Floor((Lib.Random() * EEL_N_42)));
_ = M_fx.burst_22(J.Get(q_395, N.position, ref S[1507]), J.O(L22, 30d, ((Lib.Random() < 0.5d) ? 9399551d : 16769184d), 9d, 1d, 0.7d, 4d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
}
if ((J.N(J.Get(E_376, N.t, ref S[1509])) > 2.8d)) { _ = J.Set(E_376, N.mode, ref S[1510], "gone");
_ = J.Set(g_378, N.visible, ref S[1511], false);
_ = J.Set(J.Get(self, N.S, ref S[1513]), N.eel, ref S[1514], 1d);
_ = J.Set(self, N.endT, ref S[1515], 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
{ Arr t96 = J.It(J.Get(self, N.seg, ref S[1516])); for (int it96 = 0; it96 < t96.n; it96++) { Val q_396 = t96.a[it96];
{ _ = M_fx.burst_22(J.Get(q_396, N.position, ref S[1517]), J.O(L22, 24d, 16769184d, 8d, 1.4d, 0.6d, 9d));
} } }
_ = J.M(G_375, N.save, ref S[1518]);
return default(Val);
}
}








if (J.T(want_380)) { double d_397 = wrap_31(((Lib.Atan2((J.Xn(want_380, ref S[1519]) - J.Xn(J.Get(E_376, N.pos, ref S[1520]), ref S[1521])), (J.Zn(want_380, ref S[1522]) - J.Zn(J.Get(E_376, N.pos, ref S[1523]), ref S[1524]))) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1525])) * 3d)) * 0.25d)) - J.Gn(E_376, N.yaw, ref S[1526])));
_ = J.Set(E_376, N.yaw, ref S[1528], wrap_31((J.Gn(E_376, N.yaw, ref S[1527]) + Lib.Max(((-turn_382) * J.N(dt_374)), Lib.Min((turn_382 * J.N(dt_374)), d_397)))));
}
_ = J.Set(E_376, N.sp, ref S[1531], J.Add(J.Get(E_376, N.sp, ref S[1529]), (Val)(((sp_381 - J.N(J.Get(E_376, N.sp, ref S[1530]))) * Lib.Min(1d, (J.N(dt_374) * 3d))))));
double nx_384 = (J.Xn(J.Get(E_376, N.pos, ref S[1532]), ref S[1533]) + ((Lib.Sin(J.Gn(E_376, N.yaw, ref S[1534])) * J.N(J.Get(E_376, N.sp, ref S[1535]))) * J.N(dt_374)));
double nz_385 = (J.Zn(J.Get(E_376, N.pos, ref S[1536]), ref S[1537]) + ((Lib.Cos(J.Gn(E_376, N.yaw, ref S[1538])) * J.N(J.Get(E_376, N.sp, ref S[1539]))) * J.N(dt_374)));
{ double k_398 = 0d;
for (; ((k_398 < 6d) && (J.N(J.M(J.Get(self, N.sea, ref S[1542]), N.depth, ref S[1543], nx_384, nz_385)) < 1.5d)); k_398++) { { double a_399 = (J.Gn(E_376, N.yaw, ref S[1544]) + (((J.T((k_398 % 2d)) ? 1d : (-1d)) * (k_398 + 1d)) * 0.35d));
_ = (nx_384 = (J.Xn(J.Get(E_376, N.pos, ref S[1545]), ref S[1546]) + ((Lib.Sin(a_399) * J.N(J.Get(E_376, N.sp, ref S[1547]))) * J.N(dt_374))));
_ = (nz_385 = (J.Zn(J.Get(E_376, N.pos, ref S[1548]), ref S[1549]) + ((Lib.Cos(a_399) * J.N(J.Get(E_376, N.sp, ref S[1550]))) * J.N(dt_374))));
} } }
_ = J.Set(J.Get(E_376, N.pos, ref S[1552]), N.x, ref S[1553], nx_384);
_ = J.Set(J.Get(E_376, N.pos, ref S[1555]), N.z, ref S[1556], nz_385);
_ = J.M(self, N.keep, ref S[1557], J.Get(E_376, N.pos, ref S[1558]), 130d);
lit_386 = J.Eq(J.Get(E_376, N.mode, ref S[1559]), (Val)("lit"));
dv_387 = (J.Eq(J.Get(E_376, N.mode, ref S[1560]), (Val)("dive")) ? Lib.Min(6d, (J.N(J.Get(E_376, N.t, ref S[1561])) * 4d)) : (J.Eq(J.Get(E_376, N.mode, ref S[1562]), (Val)("rise")) ? Lib.Max(0d, (5d - (J.N(J.Get(E_376, N.t, ref S[1563])) * 4d))) : (J.Eq(J.Get(E_376, N.mode, ref S[1564]), (Val)("dying")) ? (J.N(J.Get(E_376, N.t, ref S[1565])) * 0.8d) : 0d)));
if ((J.N(J.M(J.Get(E_376, N.pos, ref S[1569]), N.distanceToSquared, ref S[1570], J.At(J.Get(E_376, N.trail, ref S[1571]), 0d))) > 0.2d)) { _ = J.M(J.Get(E_376, N.trail, ref S[1572]), N.unshift, ref S[1573], J.M(J.M(J.Get(E_376, N.trail, ref S[1574]), N.pop, ref S[1575]), N.copy, ref S[1576], J.Get(E_376, N.pos, ref S[1577])));
}
double col_388 = (lit_386 ? 12101752d : 2366262d);
_ = J.M(J.Get(J.Get(self, N.em, ref S[1578]), N.color, ref S[1579]), N.lerp, ref S[1580], J.M(v3c_46, N.set, ref S[1581], col_388), Lib.Min(1d, (J.N(dt_374) * 6d)));
_ = J.M(J.Get(J.Get(self, N.em, ref S[1582]), N.emissive, ref S[1583]), N.lerp, ref S[1584], J.M(v3c_46, N.set, ref S[1585], (lit_386 ? 4865056d : 1576750d)), Lib.Min(1d, (J.N(dt_374) * 6d)));
_ = J.Set(J.Get(E_376, N.pos, ref S[1594]), N.y, ref S[1595], (J.N(J.Add(J.M(J.Get(self, N.sea, ref S[1587]), N.height, ref S[1588], J.X(J.Get(E_376, N.pos, ref S[1589]), ref S[1590]), J.Z(J.Get(E_376, N.pos, ref S[1591]), ref S[1592])), (Val)((lit_386 ? 0.9d : (0.5d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1593])) * 2.4d)) * 0.35d)))))) - dv_387));
_ = J.M(J.Get(J.Get(self, N.eh, ref S[1596]), N.position, ref S[1597]), N.copy, ref S[1598], J.Get(E_376, N.pos, ref S[1599]));
_ = J.M(J.Get(J.Get(self, N.eh, ref S[1600]), N.rotation, ref S[1601]), N.set, ref S[1602], 0d, J.Get(E_376, N.yaw, ref S[1603]), 0d);
_ = J.M(J.Get(self, N.seg, ref S[1604]), N.forEach, ref S[1605], J.F2((_80, q_400, i_401) => { Val a_402 = J.At(J.Get(E_376, N.trail, ref S[1606]), Lib.Min((J.Len(J.Get(E_376, N.trail, ref S[1607])) - 1d), (4d + (J.N(i_401) * 4d))));
Val b_403 = J.At(J.Get(E_376, N.trail, ref S[1608]), Lib.Min((J.Len(J.Get(E_376, N.trail, ref S[1609])) - 1d), (2d + (J.N(i_401) * 4d))));
_ = J.M(J.Get(q_400, N.position, ref S[1610]), N.set, ref S[1611], J.X(a_402, ref S[1612]), (((J.N(J.M(J.Get(self, N.sea, ref S[1613]), N.height, ref S[1614], J.X(a_402, ref S[1615]), J.Z(a_402, ref S[1616]))) - 0.35d) + (lit_386 ? 0.8d : (Lib.Sin(((J.N(i_401) * 0.95d) - (J.N(J.Get(self, N.t, ref S[1617])) * 4.2d))) * 0.95d))) - dv_387), J.Z(a_402, ref S[1618]));
if ((J.N(J.M(b_403, N.distanceToSquared, ref S[1620], a_402)) > 0.01d)) { _ = J.Set(J.Get(q_400, N.rotation, ref S[1626]), N.y, ref S[1627], Lib.Atan2((J.Xn(b_403, ref S[1622]) - J.Xn(a_402, ref S[1623])), (J.Zn(b_403, ref S[1624]) - J.Zn(a_402, ref S[1625]))));
}
return default(Val);
}));
if (((lit_386 && J.T(J.Get(B_377, N.on, ref S[1628]))) && (J.N(J.Get(B_377, N.sp, ref S[1630])) > 11d))) { { Arr t101 = J.It((Val)J.A0().Add(J.Get(self, N.eh, ref S[1631])).AddAll(J.Get(self, N.seg, ref S[1632]))); for (int it101 = 0; it101 < t101.n; it101++) { Val q_404 = t101.a[it101];
{ if (((Lib.Hypot((J.Xn(J.Get(q_404, N.position, ref S[1641]), ref S[1642]) - J.Xn(J.Get(B_377, N.pos, ref S[1643]), ref S[1644])), (J.Zn(J.Get(q_404, N.position, ref S[1645]), ref S[1646]) - J.Zn(J.Get(B_377, N.pos, ref S[1647]), ref S[1648]))) < 2.9d) && (Math.Abs((J.Yn(J.Get(q_404, N.position, ref S[1653]), ref S[1654]) - J.Yn(J.Get(B_377, N.pos, ref S[1655]), ref S[1656]))) < 3d))) { _ = J.M(self, N.hitEel, ref S[1657], 4d, J.Get(q_404, N.position, ref S[1658]));
_ = J.Set(B_377, N.vy, ref S[1659], 8d);
_ = J.Set(B_377, N.air, ref S[1660], true);
_ = J.Set(B_377, N.airT, ref S[1661], 0d);
_ = J.Set(J.Get(G_375, N.player, ref S[1665]), N.iframes, ref S[1666], Lib.Max(J.Gn(J.Get(G_375, N.player, ref S[1663]), N.iframes, ref S[1664]), 1.6d));
break;
}
} } }
}
return default(Val);
}
public static Val LowSea_43_keep(Val self, Val p_405, Val r_406) { double d_407 = Lib.Hypot((J.Xn(p_405, ref S[1667]) - J.Xn(M_world.REED_120, ref S[1668])), (J.Zn(p_405, ref S[1669]) - J.Zn(M_world.REED_120, ref S[1670])));
if ((d_407 > J.N(r_406))) { _ = J.Set(p_405, N.x, ref S[1674], (J.Xn(M_world.REED_120, ref S[1671]) + (((J.Xn(p_405, ref S[1672]) - J.Xn(M_world.REED_120, ref S[1673])) * J.N(r_406)) / d_407)));
_ = J.Set(p_405, N.z, ref S[1678], (J.Zn(M_world.REED_120, ref S[1675]) + (((J.Zn(p_405, ref S[1676]) - J.Zn(M_world.REED_120, ref S[1677])) * J.N(r_406)) / d_407)));
}
return default(Val);
}
public static Val LowSea_43_inBeam(Val self, Val p_408) { double d_411 = default(double);
double a_412 = default(double);
if ((!J.T(J.Get(J.Get(self, N.far, ref S[1679]), N.lit, ref S[1680])) || (J.N(J.Get(J.Get(self, N.far, ref S[1683]), N.grow, ref S[1684])) < 0.5d))) { return (Val)(false);
}
double dx_409 = (J.Xn(p_408, ref S[1685]) - J.Xn(J.Get(self, N.top, ref S[1686]), ref S[1687]));
double dz_410 = (J.Zn(p_408, ref S[1688]) - J.Zn(J.Get(self, N.top, ref S[1689]), ref S[1690]));
d_411 = Lib.Hypot(dx_409, dz_410);
if ((d_411 > 105d)) { return (Val)(false);
}
a_412 = Lib.Atan2(dx_409, dz_410);
return J.M(J.A(0d, Math.PI), N.some, ref S[1691], J.F1((_83, o_413) => (Val)((Math.Abs(wrap_31(((a_412 - J.Gn(self, N.beamA, ref S[1693])) - J.N(o_413)))) < (0.09d + (2d / d_411))))));
}
public static Val LowSea_43_letter(Val self) { Val G_414 = default(Val);
G_414 = J.Get(self, N.G, ref S[1694]);
if (J.T(J.Get(J.Get(self, N.boat, ref S[1695]), N.on, ref S[1696]))) { _ = J.M(J.Get(self, N.boat, ref S[1697]), N.leave, ref S[1698], false);
_ = J.M(J.Get(G_414, N.player, ref S[1699]), N.teleport, ref S[1700], at_33((Val)((-96d)), (Val)(6d), 0.3d), (-1.6d));
}
_ = J.M(J.Get(G_414, N.story, ref S[1701]), N.scene, ref S[1702], J.A(J.A("linnet", "You hit a giant eel with a boat."), J.A("hesper", "Here. I climbed up and unscrewed it myself. One piece of the sun, hardly a scratch on it.", "Don't look so worried. We've got a good ordinary flame to put in there now, and nineteen boats to keep an eye on it.", "And this was tucked in behind it. It's a letter, from Juniper."), J.A("letter", "\"Mom, I've been on a boat now, and I never want to do it again.\"", "\"I gave them the rest of my coal. You'd have done the same. You'd have told me off first, but then you'd have done the same.\"", "\"They say there's a high hill out west where you can hear anybody, no matter how far away they are. I'm going to stand on it and ask if anyone else is still awake.\"", "\"It's really dark without it. I didn't think about that part.\""), J.A("hesper", "She walked away from here with nothing, and we all just stood there and watched her go.", "If you find her, please tell her there's a bed here for her, any time she wants it. I've painted her name on the door.")), J.F0((_85) => { _ = J.M(J.Get(G_414, N.ui, ref S[1703]), N.banner, ref S[1704], "the Far Lamp is lit", "The Lantern Sea", "You can see it from anywhere");
_ = J.M(self, N.win, ref S[1705], "eel", at_33((Val)((-92d)), (Val)((-4d)), 0d));
return default(Val);
}));
return default(Val);
}
public static Val LowSea_43_blow(Val self) { Val G_415 = J.Get(self, N.G, ref S[1706]);
Val pl_416 = J.Get(G_415, N.player, ref S[1707]);
Val h_417 = J.Get(self, N.hole, ref S[1708]);
if ((J.Gn(self, N.blowT, ref S[1710]) > 0d)) { return default(Val);
}
_ = J.Set(self, N.blowT, ref S[1711], 1.6d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(G_415, N.shake, ref S[1712], 0.35d);
{ double i_418 = 0d;
for (; (i_418 < 90d); i_418++) { { _ = M_fx.spawn_19(J.M(v_28, N.copy, ref S[1713], h_417), J.O(L26, ((Lib.Random() - 0.5d) * 6d), (18d + (Lib.Random() * 28d)), ((Lib.Random() - 0.5d) * 6d)), J.O(L27, 14678271d, 1.3d, 0.8d, 0.4d));
} } }
if (((!J.T(J.Get(G_415, N.hang, ref S[1714])) && (Lib.Hypot((J.Xn(J.Get(pl_416, N.pos, ref S[1721]), ref S[1722]) - J.Xn(h_417, ref S[1723])), (J.Zn(J.Get(pl_416, N.pos, ref S[1724]), ref S[1725]) - J.Zn(h_417, ref S[1726]))) < 5d)) && (Math.Abs((J.Yn(J.Get(pl_416, N.pos, ref S[1730]), ref S[1731]) - J.Yn(h_417, ref S[1732]))) < 6d))) { _ = J.M(J.Get(pl_416, N.vel, ref S[1733]), N.set, ref S[1734], 0d, 45d, 0d);
_ = J.Set(pl_416, N.grounded, ref S[1735], false);
_ = J.Set(pl_416, N.standingOn, ref S[1736], Val.Null);
_ = J.Set(pl_416, N.launched, ref S[1737], true);
_ = J.Set(pl_416, N.jumpsUsed, ref S[1738], 0d);
_ = J.Set(pl_416, N.airDodged, ref S[1739], false);
_ = J.Set(pl_416, N.airDodges, ref S[1740], 0d);
_ = J.Set(pl_416, N.gustJumped, ref S[1741], false);
_ = J.M(pl_416, N.play, ref S[1742], "Jump_Start", 0.05d, true, 1.4d);
_ = J.Set(pl_416, N.lockT, ref S[1743], 0.2d);
_ = M_input.rumble_8(0.9d, 0.6d, 260d);
}
_ = J.M(self, N.once, ref S[1744], "blow", "Linnet", "She does that to me too!", 4d);
return default(Val);
}
public static Val LowSea_43_fireAt(Val self, Val pos_419, Val r_420) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1745]), N.level, ref S[1746]), (Val)("reed"))) { return (Val)(false);
}
Val E_421 = J.Get(self, N.eel, ref S[1747]);
if ((!J.T(J.Get(J.Get(self, N.far, ref S[1748]), N.lit, ref S[1749])) && (J.N(J.M(J.Get(self, N.top, ref S[1752]), N.distanceTo, ref S[1753], pos_419)) < J.N(J.Add(r_420, (Val)(1.6d)))))) { _ = J.M(self, N.kindle, ref S[1754]);
return (Val)(true);
}
if ((J.T(J.Get(J.Get(self, N.eg, ref S[1755]), N.visible, ref S[1756])) && J.T(J.M(J.A("hunt", "boss", "lit"), N.includes, ref S[1757], J.Get(E_421, N.mode, ref S[1758]))))) { { Arr t103 = J.It((Val)J.A0().Add(J.Get(self, N.eh, ref S[1759])).AddAll(J.M(J.Get(self, N.seg, ref S[1760]), N.slice, ref S[1761], 0d, 9d))); for (int it103 = 0; it103 < t103.n; it103++) { Val q_422 = t103.a[it103];
{ if (((Lib.Hypot((J.Xn(J.Get(q_422, N.position, ref S[1768]), ref S[1769]) - J.Xn(pos_419, ref S[1770])), (J.Zn(J.Get(q_422, N.position, ref S[1771]), ref S[1772]) - J.Zn(pos_419, ref S[1773]))) < J.N(J.Add(r_420, (Val)(1.3d)))) && (Math.Abs((J.Yn(J.Get(q_422, N.position, ref S[1777]), ref S[1778]) - J.Yn(pos_419, ref S[1779]))) < 2.6d))) { if (J.Eq(J.Get(E_421, N.mode, ref S[1780]), (Val)("hunt"))) { _ = J.Set(E_421, N.mode, ref S[1781], "flinch");
_ = J.Set(E_421, N.t, ref S[1782], 0d);
_ = J.Set(E_421, N.away, ref S[1793], Lib.Atan2((J.Xn(J.Get(E_421, N.pos, ref S[1783]), ref S[1784]) - J.Xn(J.Get(J.Get(self, N.boat, ref S[1785]), N.pos, ref S[1786]), ref S[1787])), (J.Zn(J.Get(E_421, N.pos, ref S[1788]), ref S[1789]) - J.Zn(J.Get(J.Get(self, N.boat, ref S[1790]), N.pos, ref S[1791]), ref S[1792]))));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_fx.burst_22(J.Get(q_422, N.position, ref S[1794]), J.O(L21, 30d, 16752704d, 7d, 0.7d, 0.6d));
} else { _ = J.M(self, N.hitEel, ref S[1795], (J.Eq(J.Get(E_421, N.mode, ref S[1796]), (Val)("lit")) ? 1d : 0.5d), J.Get(q_422, N.position, ref S[1797]));
}
return (Val)(true);
}
} } }
}
return J.M(self, N.smash, ref S[1798], pos_419, r_420);
}
public static Val LowSea_43_waterAt(Val self, Val pos_423, Val r_424) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1799]), N.level, ref S[1800]), (Val)("reed"))) { return (Val)(false);
}
if (((Lib.Hypot((J.Xn(pos_423, ref S[1807]) - J.Xn(J.Get(self, N.hole, ref S[1808]), ref S[1809])), (J.Zn(pos_423, ref S[1810]) - J.Zn(J.Get(self, N.hole, ref S[1811]), ref S[1812]))) < J.N(J.Add(r_424, (Val)(1.6d)))) && (Math.Abs((J.Yn(pos_423, ref S[1816]) - J.Yn(J.Get(self, N.hole, ref S[1817]), ref S[1818]))) < 3.5d))) { _ = J.M(self, N.blow, ref S[1819]);
return (Val)(true);
}
return (Val)(false);
}
public static Val LowSea_43_solidHit(Val self, Val pos_425) { return (Val)(((J.Eq(J.Get(J.Get(self, N.G, ref S[1820]), N.level, ref S[1821]), (Val)("reed")) && (J.Yn(pos_425, ref S[1826]) < J.N(J.M(self, N.back, ref S[1827], J.X(pos_425, ref S[1828]), J.Z(pos_425, ref S[1829]))))) && (J.Yn(pos_425, ref S[1833]) > J.Yn(J.Get(self, N.wp, ref S[1834]), ref S[1835]))));
}
public static Val LowSea_43_targets(Val self, Val consider_426, Val fire_427, Val water_428) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1836]), N.level, ref S[1837]), (Val)("reed"))) { return default(Val);
}
if (J.T(fire_427)) { if (!J.T(J.Get(J.Get(self, N.far, ref S[1838]), N.lit, ref S[1839]))) { _ = J.C(consider_426, J.Get(self, N.top, ref S[1840]), 0.3d);
}
if ((J.T(J.Get(J.Get(self, N.eg, ref S[1841]), N.visible, ref S[1842])) && J.T(J.M(J.A("hunt", "boss", "lit"), N.includes, ref S[1843], J.Get(J.Get(self, N.eel, ref S[1844]), N.mode, ref S[1845]))))) { _ = J.C(consider_426, J.Get(J.Get(self, N.eh, ref S[1846]), N.position, ref S[1847]), (J.T(J.Get(J.Get(self, N.boat, ref S[1848]), N.on, ref S[1849])) ? 2.2d : 0.35d));
}
}
if ((J.T(water_428) && (J.Gn(self, N.blowT, ref S[1851]) <= 0d))) { _ = J.C(consider_426, J.Get(self, N.hole, ref S[1852]), 0.4d);
}
return default(Val);
}
public static Val LowSea_43_gust(Val self) { return default(Val);
}
public static Val LowSea_43_pound(Val self, Val p_429, Val r_430) { _ = J.M(self, N.smash, ref S[1853], p_429, r_430);
return default(Val);
}
public static Val LowSea_43_smash(Val self, Val p_431, Val r_432) { bool hit_433 = default(bool);
hit_433 = false;
_ = J.M(J.Get(self, N.cr, ref S[1854]), N.forEach, ref S[1855], J.F2((_94, q_434, i_435) => { if (((J.T(J.Get(q_434, N.on, ref S[1856])) && (Lib.Hypot((J.Xn(q_434, ref S[1861]) - J.Xn(p_431, ref S[1862])), (J.Zn(q_434, ref S[1863]) - J.Zn(p_431, ref S[1864]))) < J.N(J.Add(r_432, (Val)(0.9d))))) && (Math.Abs((J.N(J.M(J.Get(self, N.sea, ref S[1870]), N.height, ref S[1871], J.X(q_434, ref S[1872]), J.Z(q_434, ref S[1873]))) - J.Yn(p_431, ref S[1874]))) < 2.4d))) { _ = (hit_433 = true);
_ = J.Set(q_434, N.on, ref S[1875], false);
_ = J.Set(q_434, N.t, ref S[1876], 0d);
Val G_436 = J.Get(self, N.G, ref S[1877]);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_input.rumble_8(0.35d, 0.3d, 80d);
_ = J.M(v_28, N.set, ref S[1878], J.X(q_434, ref S[1879]), (J.Yn(p_431, ref S[1880]) + 0.6d), J.Z(q_434, ref S[1881]));
_ = M_fx.burst_22(v_28, J.O(L22, 28d, 13146200d, 8d, 0.7d, 0.5d, 3d));
{ double k_437 = 0d;
for (; (k_437 < 2d); k_437++) { { _ = J.M(J.Get(G_436, N.motes, ref S[1882]), N.add, ref S[1883], J.M(v2_29, N.set, ref S[1884], ((J.Xn(q_434, ref S[1885]) + Lib.Random()) - 0.5d), (J.Yn(M_world.REED_120, ref S[1886]) + 1.4d), ((J.Zn(q_434, ref S[1887]) + Lib.Random()) - 0.5d)), false);
} } }
_ = J.Set(self, N.smashed, ref S[1889], ((J.T(out double t105, J.Gn(self, N.smashed, ref S[1888])) ? t105 : 0d) + 1d));
if ((J.Gn(self, N.smashed, ref S[1890]) == 6d)) { _ = J.M(self, N.call, ref S[1891], "cobb", "Those crates were my spares!", 3.5d);
}
}
return default(Val);
}));
return (Val)(hit_433);
}
public static Val LowSea_43_goals(Val self, Val level_438) { Val S_439 = J.Get(self, N.S, ref S[1892]);
Val rows_440 = J.A();
if (!J.Eq(level_438, (Val)("reed"))) { return Val.Null;
}
if (!J.T(J.Get(S_439, N.open, ref S[1893]))) { _ = J.M(rows_440, N.push, ref S[1894], J.O(L28, "boats", "Bring the boats home", J.M(J.Get(S_439, N.home, ref S[1895]), N.reduce, ref S[1896], J.F2((_96, a_441, c_442) => J.Add(a_441, c_442)), 0d), 4d));
}
{ Arr t106 = J.It(J.M(J.Get(J.Get(self, N.G, ref S[1897]), N.missions, ref S[1898]), N.rows, ref S[1899], "reed")); for (int it106 = 0; it106 < t106.n; it106++) { Val r_443 = t106.a[it106];
{ if ((J.T(J.Get(S_439, N.open, ref S[1900])) || !J.T(J.M(Lib.Regex("boats", ""), N.test, ref S[1901], J.Get(r_443, N.t, ref S[1902]))))) { _ = J.M(rows_440, N.push, ref S[1903], r_443);
}
} } }
return J.O(L29, "The Lantern Sea", rows_440);
}
public static Val LowSea_43_next(Val self) { Val p_445 = default(Val);
Val S_444 = J.Get(self, N.S, ref S[1904]);
p_445 = J.Get(J.Get(J.Get(self, N.G, ref S[1905]), N.player, ref S[1906]), N.pos, ref S[1907]);
if (!J.T(J.Get(S_444, N.open, ref S[1908]))) { if (J.T(J.Len(J.Get(self, N.chain, ref S[1909])))) { return J.O(L30, "Lead them back to the harbor", on_34(J.X(DOCK_38, ref S[1910]), J.Z(DOCK_38, ref S[1911])), "reed");
}
Val b_446 = J.At(J.M(J.M(J.Get(self, N.lost, ref S[1912]), N.filter, ref S[1913], J.F1((_98, q_447) => (Val)(J.Eq(J.Get(q_447, N.state, ref S[1914]), (Val)("adrift"))))), N.sort, ref S[1915], J.F2((_99, a_448, c_449) => (Val)((J.N(J.M(J.Get(a_448, N.pos, ref S[1916]), N.distanceTo, ref S[1917], p_445)) - J.N(J.M(J.Get(c_449, N.pos, ref S[1918]), N.distanceTo, ref S[1919], p_445)))))), 0d);
return J.O(L30, "Sail out to the lost boats", (J.NN(out Val t107, b_446) ? J.Get(t107, N.pos, ref S[1920]) : default(Val)), "reed");
}
if (!J.T(J.Get(S_444, N.race, ref S[1921]))) { return J.O(L30, "Race Cobb round the buoys", J.Get(J.Get(J.Get(self, N.a, ref S[1922]), N.cobb, ref S[1923]), N.pos, ref S[1924]), "reed");
}
if (!J.T(J.Get(S_444, N.eel, ref S[1925]))) { return (J.T(J.Get(J.Get(self, N.far, ref S[1926]), N.lit, ref S[1927])) ? J.O(L30, "Lead the Slick through the light", J.Get(J.Get(self, N.eel, ref S[1928]), N.pos, ref S[1929]), "reed") : J.O(L30, "Light the Far Lamp", J.Get(self, N.top, ref S[1930]), "reed"));
}
if (!J.T((J.NN(out Val t108, J.Get(J.Get(J.Get(self, N.G, ref S[1931]), N.state, ref S[1932]), N.solved, ref S[1933])) ? J.GetK(t108, "m-reed-whale") : default(Val)))) { return J.O(L30, "Find Humble", J.Get(self, N.wp, ref S[1934]), "reed");
}
return Val.Null;
}
public static Val LowSea_43_update(Val self, Val dt_450) { Val q_457 = default(Val);
Val M_461 = default(Val);
Val L_462 = default(Val);
Val G_451 = J.Get(self, N.G, ref S[1935]);
Val S_452 = J.Get(self, N.S, ref S[1936]);
Val pl_453 = J.Get(G_451, N.player, ref S[1937]);
bool here_454 = J.Eq(J.Get(G_451, N.level, ref S[1938]), (Val)("reed"));
if ((!here_454 && !J.Eq(J.Get(G_451, N.level, ref S[1939]), (Val)("road-reed")))) { if (J.T(J.Get(J.Get(self, N.boat, ref S[1940]), N.on, ref S[1941]))) { _ = J.M(J.Get(self, N.boat, ref S[1942]), N.leave, ref S[1943], false);
}
if (((((J.Eq(J.Get(G_451, N.level, ref S[1944]), (Val)("mist")) && J.T(J.Get(J.Get(G_451, N.state, ref S[1945]), N.heart2, ref S[1946]))) && !J.T(J.Get(S_452, N.met, ref S[1947]))) && !J.T(J.Get(J.Get(self, N.said, ref S[1948]), N.fish, ref S[1949]))) && !J.T(J.Get(G_451, N.cut, ref S[1950])))) { Val w_463 = (J.T(out Val t109, J.Get(self, N.way, ref S[1951])) ? t109 : (Val)J.Set(self, N.way, ref S[1957], (J.NN(out Val t110, J.M(J.Get(G_451, N.roadVents, ref S[1952]), N.find, ref S[1953], J.F1((_101, q_464) => (Val)(J.Eq(J.Get(J.Get(q_464, N.road, ref S[1954]), N.to, ref S[1955]), (Val)("reed")))))) ? J.Get(t110, N.pos, ref S[1956]) : default(Val))));
if ((J.T(w_463) && (Lib.Hypot((J.Xn(w_463, ref S[1964]) - J.Xn(J.Get(pl_453, N.pos, ref S[1965]), ref S[1966])), (J.Zn(w_463, ref S[1967]) - J.Zn(J.Get(pl_453, N.pos, ref S[1968]), ref S[1969]))) < 60d))) { _ = J.Set(J.Get(self, N.said, ref S[1971]), N.fish, ref S[1972], 1d);
_ = J.M(self, N.call, ref S[1973], "Wren", "There's a harbor out east. They used to send us fish every week, and then one day they just stopped.", 5d);
}
}
return default(Val);
}
_ = J.Set(self, N.t, ref S[1975], J.Add(J.Get(self, N.t, ref S[1974]), dt_450));
_ = J.M(J.Get(self, N.sea, ref S[1976]), N.update, ref S[1977], dt_450);
if ((here_454 && !J.T(J.Get(S_452, N.met, ref S[1978])))) { _ = J.Set(S_452, N.met, ref S[1979], 1d);
_ = J.M(G_451, N.save, ref S[1980]);
}
Val ox_455 = J.M(J.Get(self, N.wpf, ref S[1981]), N.map, ref S[1982], J.F1((_102, f_465) => J.A(J.X(f_465, ref S[1983]), (J.NN(out Val t112, J.Get(f_465, N.zw, ref S[1984])) ? J.N(t112) : 0d), J.Get(f_465, N.top, ref S[1985]))));
Val riding_456 = J.M(J.Get(self, N.wpf, ref S[1986]), N.includes, ref S[1987], J.Get(pl_453, N.standingOn, ref S[1988]));
_ = J.Set(self, N.blowT, ref S[1990], Lib.Max(0d, (J.Gn(self, N.blowT, ref S[1989]) - J.N(dt_450))));
_ = J.M(self, N.moveW, ref S[1991], dt_450, (J.T(riding_456) ? 5d : 3.6d), ox_455);
_ = J.Set(J.Get(J.Get(self, N.tail, ref S[1995]), N.rotation, ref S[1996]), N.x, ref S[1997], (Lib.Sin((J.N(J.Get(self, N.t, ref S[1994])) * 1.1d)) * 0.22d));
_ = J.M(J.Get(self, N.fins, ref S[1998]), N.forEach, ref S[1999], J.F2((_103, f_466, i_467) => { _ = J.Set(J.Get(f_466, N.rotation, ref S[2002]), N.z, ref S[2003], (((J.T(i_467) ? 1d : (-1d)) * Lib.Sin((J.N(J.Get(self, N.t, ref S[2001])) * 0.9d))) * 0.2d));
return default(Val);
}));
q_457 = J.Get(pl_453, N.pos, ref S[2004]);
Val dep_458 = J.M(J.Get(self, N.sea, ref S[2005]), N.depth, ref S[2006], J.X(q_457, ref S[2007]), J.Z(q_457, ref S[2008]));
Val y_459 = J.M(J.Get(self, N.sea, ref S[2009]), N.height, ref S[2010], J.X(q_457, ref S[2011]), J.Z(q_457, ref S[2012]));
bool wet_460 = ((((here_454 && !J.T(J.Get(G_451, N.hang, ref S[2013]))) && !J.T((J.NN(out Val t115, J.Get(G_451, N.ray, ref S[2014])) ? J.Get(t115, N.riding, ref S[2015]) : default(Val)))) && (J.N(dep_458) > 1.1d)) && (Lib.Hypot((J.Xn(q_457, ref S[2020]) - J.Xn(M_world.REED_120, ref S[2021])), (J.Zn(q_457, ref S[2022]) - J.Zn(M_world.REED_120, ref S[2023]))) < 146d));
if (!J.T(J.Get(self, N.swim, ref S[2024]))) { _ = J.M(J.Get(G_451, N.platforms, ref S[2025]), N.push, ref S[2026], J.Set(self, N.swim, ref S[2027], J.O(L31, 0d, 0d, 0d, (-999d), (-1000d), true, true)));
}
if (wet_460) { _ = Lib.Object_assign(J.Get(self, N.swim, ref S[2028]), J.O(L13, J.X(q_457, ref S[2029]), J.Z(q_457, ref S[2030]), 2.4d, (J.N(y_459) - 0.85d), (J.N(y_459) - 1.2d)));
if ((J.Yn(q_457, ref S[2032]) < (J.N(y_459) - 1.1d))) { _ = J.Set(q_457, N.y, ref S[2033], (J.N(y_459) - 0.85d));
_ = J.Set(J.Get(pl_453, N.vel, ref S[2037]), N.y, ref S[2038], Lib.Max(0d, J.Yn(J.Get(pl_453, N.vel, ref S[2035]), ref S[2036])));
}
if (J.Eq(J.Get(pl_453, N.standingOn, ref S[2039]), J.Get(self, N.swim, ref S[2040]))) { _ = J.Set(G_451, N.sandMul, ref S[2041], 0.55d);
if (!J.T(J.Get(self, N.wasIn, ref S[2042]))) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_28, N.copy, ref S[2043], q_457), N.setY, ref S[2044], y_459), J.O(L22, 34d, 15006463d, 6d, 0.7d, 0.5d, 4d));
}
_ = J.Set(self, N.wasIn, ref S[2045], true);
if ((Lib.Random() < (J.N(dt_450) * 12d))) { _ = M_fx.spawn_19(J.M(v_28, N.set, ref S[2046], (J.Xn(q_457, ref S[2047]) + ((Lib.Random() - 0.5d) * 1.4d)), J.Add(y_459, (Val)(0.1d)), (J.Zn(q_457, ref S[2048]) + ((Lib.Random() - 0.5d) * 1.4d))), J.O(L26, 0d, 1.4d, 0d), J.O(L32, 15006463d, 0.5d, 0.35d));
}
} else if (J.T(J.Get(self, N.wasIn, ref S[2049]))) { _ = J.Set(self, N.wasIn, ref S[2050], false);
_ = J.Set(G_451, N.sandMul, ref S[2051], 1d);
}

} else { _ = J.Set(J.Get(self, N.swim, ref S[2053]), N.top, ref S[2054], (-999d));
_ = J.Set(J.Get(self, N.swim, ref S[2056]), N.bottom, ref S[2057], (-1000d));
if (J.T(J.Get(self, N.wasIn, ref S[2058]))) { _ = J.Set(self, N.wasIn, ref S[2059], false);
_ = J.Set(G_451, N.sandMul, ref S[2060], 1d);
}
}
_ = J.M(J.Get(self, N.boat, ref S[2061]), N.update, ref S[2062], dt_450, J.Get(self, N.wasIn, ref S[2063]));
if (J.T(J.Get(self, N.race, ref S[2064]))) { _ = J.M(self, N.raceStep, ref S[2065], dt_450);
}
_ = J.M(self, N.boats, ref S[2066], dt_450);
_ = J.M(self, N.eelStep, ref S[2067], dt_450);
if ((J.T(J.Get(J.Get(self, N.boat, ref S[2068]), N.on, ref S[2069])) && (J.N(J.Get(J.Get(self, N.boat, ref S[2072]), N.sp, ref S[2073])) > 6d))) { _ = J.M(self, N.smash, ref S[2074], J.Get(J.Get(self, N.boat, ref S[2075]), N.pos, ref S[2076]), 1.6d);
}
M_461 = (Val)new Three.Matrix4();
_ = J.M(J.Get(self, N.cr, ref S[2077]), N.forEach, ref S[2078], J.F2((_104, c_468, i_469) => { if (((!J.T(J.Get(c_468, N.on, ref S[2079])) && (J.N(J.Set(c_468, N.t, ref S[2083], J.Add(J.Get(c_468, N.t, ref S[2082]), dt_450))) > 50d)) && (Lib.Hypot((J.Xn(c_468, ref S[2088]) - J.Xn(q_457, ref S[2089])), (J.Zn(c_468, ref S[2090]) - J.Zn(q_457, ref S[2091]))) > 45d))) { _ = J.Set(c_468, N.on, ref S[2092], true);
}
Val h_470 = J.M(J.Get(self, N.sea, ref S[2093]), N.height, ref S[2094], J.X(c_468, ref S[2095]), J.Z(c_468, ref S[2096]));
double k_471 = (J.T(J.Get(c_468, N.on, ref S[2097])) ? 1d : 0.001d);
_ = J.M(M_461, N.makeRotationFromEuler, ref S[2098], J.M(eu_45, N.set, ref S[2099], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2100])) * 1.3d)), i_469))) * 0.14d), (J.Yn(c_468, ref S[2101]) + (J.N(J.Get(self, N.t, ref S[2102])) * 0.05d)), (Lib.Cos(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2103])) * 1.1d)), i_469))) * 0.14d)));
_ = J.M(M_461, N.scale, ref S[2104], J.M(v_28, N.set, ref S[2105], k_471, k_471, k_471));
_ = J.M(M_461, N.setPosition, ref S[2106], J.X(c_468, ref S[2107]), h_470, J.Z(c_468, ref S[2108]));
_ = J.M(J.Get(self, N.crM, ref S[2109]), N.setMatrixAt, ref S[2110], i_469, M_461);
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.crM, ref S[2113]), N.instanceMatrix, ref S[2114]), N.needsUpdate, ref S[2115], true);
_ = J.M(J.Get(self, N.gt, ref S[2116]), N.forEach, ref S[2117], J.F2((_105, c_472, i_473) => { _ = J.M(M_461, N.makeRotationFromEuler, ref S[2118], J.M(eu_45, N.set, ref S[2119], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2120])) * 1.5d)), i_473))) * 0.16d), i_473, (Lib.Cos(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2121])) * 1.2d)), i_473))) * 0.16d)));
_ = J.M(M_461, N.setPosition, ref S[2122], J.X(c_472, ref S[2123]), J.M(J.Get(self, N.sea, ref S[2124]), N.height, ref S[2125], J.X(c_472, ref S[2126]), J.Z(c_472, ref S[2127])), J.Z(c_472, ref S[2128]));
_ = J.M(J.Get(self, N.gM, ref S[2129]), N.setMatrixAt, ref S[2130], i_473, M_461);
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.gM, ref S[2133]), N.instanceMatrix, ref S[2134]), N.needsUpdate, ref S[2135], true);
{ Arr t121 = J.It(J.Get(self, N.rp, ref S[2136])); for (int it121 = 0; it121 < t121.n; it121++) { Val r_474 = t121.a[it121];
{ _ = J.Set(J.Get(J.Get(r_474, N.m, ref S[2146]), N.position, ref S[2147]), N.y, ref S[2148], ((J.N(J.M(J.Get(self, N.sea, ref S[2139]), N.height, ref S[2140], J.X(J.Get(r_474, N.p, ref S[2141]), ref S[2142]), J.Z(J.Get(r_474, N.p, ref S[2143]), ref S[2144]))) * 0.6d) + (J.Yn(M_world.REED_120, ref S[2145]) * 0.4d)));
} } }
if ((J.T(J.Get(J.Get(self, N.heart, ref S[2149]), N.awake, ref S[2150])) && (J.N(J.Get(J.Get(self, N.heart, ref S[2153]), N.wave, ref S[2154])) < 250d))) { _ = J.Set(J.Get(self, N.heart, ref S[2158]), N.wave, ref S[2159], Lib.Min(250d, J.N(J.Add(J.Get(J.Get(self, N.heart, ref S[2156]), N.wave, ref S[2157]), (Val)((J.N(dt_450) * 38d))))));
}
_ = J.M(J.Get(J.Get(self, N.stern, ref S[2160]), N.pos, ref S[2161]), N.copy, ref S[2162], J.Get(J.Get(self, N.boat, ref S[2163]), N.pos, ref S[2164]));
_ = J.M(J.Get(J.Get(self, N.stern, ref S[2165]), N.top, ref S[2166]), N.copy, ref S[2167], J.Get(J.Get(self, N.boat, ref S[2168]), N.pos, ref S[2169]));
_ = J.Set(J.Get(self, N.stern, ref S[2173]), N.r, ref S[2174], (J.T(J.Get(J.Get(self, N.boat, ref S[2171]), N.on, ref S[2172])) ? 15d : 7d));
_ = J.M(J.Get(J.Get(self, N.wm, ref S[2175]), N.color, ref S[2176]), N.lerp, ref S[2177], J.M(v3c_46, N.set, ref S[2178], (J.T(J.Get(S_452, N.open, ref S[2179])) ? 16764792d : 2763318d)), Lib.Min(1d, J.N(dt_450)));
{ Arr t125 = J.It(J.Get(self, N.wins, ref S[2180])); for (int it125 = 0; it125 < t125.n; it125++) { Val g_475 = t125.a[it125];
{ _ = J.M(J.Get(g_475, N.scale, ref S[2181]), N.setScalar, ref S[2182], (J.T(J.Get(S_452, N.open, ref S[2183])) ? 3.6d : 0.01d));
} } }
_ = J.M(J.Get(J.Get(self, N.lg, ref S[2184]), N.scale, ref S[2185]), N.setScalar, ref S[2186], (2d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2187])) * 8d)) * 0.15d)));
L_462 = J.Get(self, N.far, ref S[2188]);
if (J.T(J.Get(L_462, N.lit, ref S[2189]))) { _ = J.Set(L_462, N.grow, ref S[2191], Lib.Min(1d, J.N(J.Add(J.Get(L_462, N.grow, ref S[2190]), (Val)((J.N(dt_450) * 0.7d))))));
}
_ = J.Set(self, N.beamA, ref S[2193], wrap_31((J.Gn(self, N.beamA, ref S[2192]) + (J.N(dt_450) * 0.62d))));
_ = J.M(J.Get(J.Get(self, N.fg, ref S[2194]), N.scale, ref S[2195]), N.setScalar, ref S[2196], (J.T(J.Get(L_462, N.lit, ref S[2197])) ? ((7d * J.N(J.Get(L_462, N.grow, ref S[2198]))) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2199])) * 9d)) * 0.3d)) : 0.01d));
_ = J.M(J.Get(self, N.beams, ref S[2200]), N.forEach, ref S[2201], J.F2((_106, b_476, i_477) => { _ = J.Set(b_476, N.visible, ref S[2203], J.Get(L_462, N.lit, ref S[2202]));
_ = J.M(J.Get(b_476, N.rotation, ref S[2204]), N.set, ref S[2205], 0.12d, (J.Gn(self, N.beamA, ref S[2206]) + (J.N(i_477) * Math.PI)), 0d, "YXZ");
_ = J.Set(J.Get(b_476, N.material, ref S[2209]), N.opacity, ref S[2210], (0.3d * J.N(J.Get(L_462, N.grow, ref S[2208]))));
return default(Val);
}));
if (((J.Gn(self, N.snuffT, ref S[2212]) > 0d) && (J.Set(self, N.snuffT, ref S[2216], (J.Gn(self, N.snuffT, ref S[2215]) - J.N(dt_450))) <= 0d))) { _ = J.Set(L_462, N.lit, ref S[2217], false);
_ = J.Set(L_462, N.grow, ref S[2218], 0d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[2219]), J.O(L21, 60d, 9399551d, 8d, 1d, 0.8d));
_ = J.M(self, N.call, ref S[2220], "linnet", "That eel does this every time! Bring the lost boats home first, then we'll deal with it!", 5d);
}
if (((J.Gn(self, N.openT, ref S[2222]) > 0d) && (J.Set(self, N.openT, ref S[2226], (J.Gn(self, N.openT, ref S[2225]) - J.N(dt_450))) <= 0d))) { if ((J.T(J.Get(G_451, N.celeb, ref S[2227])) || J.T(J.Get(self, N.race, ref S[2228])))) { _ = J.Set(self, N.openT, ref S[2229], 0.1d);
} else { _ = J.M(self, N.open, ref S[2230]);
}
}
if (((J.Gn(self, N.endT, ref S[2232]) > 0d) && (J.Set(self, N.endT, ref S[2236], (J.Gn(self, N.endT, ref S[2235]) - J.N(dt_450))) <= 0d))) { if (J.T(J.Get(G_451, N.celeb, ref S[2237]))) { _ = J.Set(self, N.endT, ref S[2238], 0.1d);
} else { _ = J.M(self, N.letter, ref S[2239]);
}
}
if ((((((here_454 && !J.T((J.NN(out Val t127, J.Get(J.Get(G_451, N.state, ref S[2240]), N.solved, ref S[2241])) ? J.GetK(t127, "m-reed-whale") : default(Val)))) && J.T(J.Get(pl_453, N.grounded, ref S[2242]))) && !J.T(J.Get(G_451, N.hang, ref S[2243]))) && (Lib.Hypot((J.Xn(q_457, ref S[2252]) - J.Xn(J.Get(self, N.crown, ref S[2253]), ref S[2254])), (J.Zn(q_457, ref S[2255]) - J.Zn(J.Get(self, N.crown, ref S[2256]), ref S[2257]))) < J.Gn(J.Get(M_world.REED_120, N.needle, ref S[2258]), N.r, ref S[2259]))) && (Math.Abs((J.Yn(q_457, ref S[2263]) - J.Yn(J.Get(self, N.crown, ref S[2264]), ref S[2265]))) < 1d))) { _ = J.M(self, N.win, ref S[2266], "whale", J.M(J.M(J.Get(self, N.crown, ref S[2267]), N.clone, ref S[2268]), N.add, ref S[2269], J.M(v_28, N.set, ref S[2270], 0d, 1.8d, 0d)));
}
if ((here_454 && (Lib.Hypot((J.Xn(q_457, ref S[2277]) - J.Xn(J.Get(self, N.wp, ref S[2278]), ref S[2279])), (J.Zn(q_457, ref S[2280]) - J.Zn(J.Get(self, N.wp, ref S[2281]), ref S[2282]))) < 34d))) { _ = J.M(self, N.once, ref S[2283], "humble", "Linnet", "That's Humble the whale! Don't worry, she's friendly. She was here before the harbor was.", 5d);
_ = J.Set(self, N.songT, ref S[2285], ((J.T(out double t128, J.Gn(self, N.songT, ref S[2284])) ? t128 : 0d) - J.N(dt_450)));
if ((J.Gn(self, N.songT, ref S[2287]) <= 0d)) { _ = J.Set(self, N.songT, ref S[2288], 9d);
_ = M_audio.bell_26((Val)((-17d)), 0.5d);
_ = Lib.setTimeout(J.F0((_107) => M_audio.bell_26((Val)((-12d)), 0.35d)), 700d);
_ = Lib.setTimeout(J.F0((_108) => M_audio.bell_26((Val)((-14d)), 0.4d)), 1500d);
}
}
if (((((here_454 && !J.T(J.Get(S_452, N.open, ref S[2289]))) && J.T(J.Get(pl_453, N.grounded, ref S[2290]))) && !J.T(J.Get(J.Get(self, N.said, ref S[2291]), N.come, ref S[2292]))) && (Lib.Hypot((J.Xn(q_457, ref S[2301]) - J.Xn(J.Get(J.Get(self, N.spot, ref S[2302]), N.linnet, ref S[2303]), ref S[2304])), (J.Zn(q_457, ref S[2305]) - J.Zn(J.Get(J.Get(self, N.spot, ref S[2306]), N.linnet, ref S[2307]), ref S[2308]))) < 34d))) { _ = J.Set(J.Get(self, N.said, ref S[2310]), N.come, ref S[2311], 1d);
_ = J.M(self, N.call, ref S[2312], "linnet", "Eleven here, four missing. Eleven here, four missing.", 4.5d);
}
{ Arr t130 = J.Walk(J.Get(self, N.a, ref S[2313])); for (int it130 = 0; it130 < t130.n; it130++) { string id_478 = J.S(t130.a[it130]);
{ Val a_479 = J.GetK(J.Get(self, N.a, ref S[2314]), id_478);
if ((Lib.Hypot((J.Xn(J.Get(a_479, N.pos, ref S[2321]), ref S[2322]) - J.Xn(q_457, ref S[2323])), (J.Zn(J.Get(a_479, N.pos, ref S[2324]), ref S[2325]) - J.Zn(q_457, ref S[2326]))) < 90d)) { _ = J.M(a_479, N.update, ref S[2327], dt_450, G_451);
}
} } }
return default(Val);
}
public static Val LowSea_43_moveW(Val self, Val dt_480, Val sp_481, Val was_482) { double s_483 = default(double);
double c_484 = default(double);
double d_485 = default(double);
_ = J.Set(self, N.wu, ref S[2330], ((J.Gn(self, N.wu, ref S[2328]) + ((J.N(sp_481) * J.N(dt_480)) / J.N(J.Get(self, N.wl, ref S[2329])))) % 1d));
_ = J.M(self, N.moveWhale, ref S[2331], dt_480, 0d);
s_483 = Lib.Sin(J.Gn(self, N.wyaw, ref S[2332]));
c_484 = Lib.Cos(J.Gn(self, N.wyaw, ref S[2333]));
d_485 = Lib.Max(J.N(dt_480), 0.001d);
_ = J.M(J.Get(self, N.wpf, ref S[2334]), N.forEach, ref S[2335], J.F2((_110, f_486, i_487) => { double x_488 = (J.Xn(J.Get(self, N.wp, ref S[2336]), ref S[2337]) + (s_483 * J.N(J.Get(f_486, N.l, ref S[2338]))));
double z_489 = (J.Zn(J.Get(self, N.wp, ref S[2339]), ref S[2340]) + (c_484 * J.N(J.Get(f_486, N.l, ref S[2341]))));
double top_490 = (J.N(J.M(self, N.back, ref S[2342], x_488, z_489)) - 0.12d);
_ = J.Set(f_486, N.vx, ref S[2343], ((x_488 - J.N(J.At(J.GetK(was_482, i_487), 0d))) / d_485));
_ = J.Set(f_486, N.vz, ref S[2344], ((z_489 - J.N(J.At(J.GetK(was_482, i_487), 1d))) / d_485));
_ = J.Set(f_486, N.vy, ref S[2345], Lib.Max((-4d), Lib.Min(4d, ((top_490 - J.N(J.At(J.GetK(was_482, i_487), 2d))) / d_485))));
if ((Math.Abs(J.N(J.Get(f_486, N.vx, ref S[2347]))) > 40d)) { _ = J.Set(f_486, N.vx, ref S[2349], J.Set(f_486, N.vz, ref S[2348], 0d));
}
_ = J.Set(f_486, N.x, ref S[2350], x_488);
_ = J.Set(f_486, N.z, ref S[2351], z_489);
_ = J.Set(f_486, N.zw, ref S[2352], z_489);
_ = J.Set(f_486, N.top, ref S[2353], top_490);
_ = J.Set(f_486, N.bottom, ref S[2354], (top_490 - 0.5d));
return default(Val);
}));
return default(Val);
}
public static double wrap_31(double a_47) => Lib.Atan2(Lib.Sin(a_47), Lib.Cos(a_47));
public static Val rng_32(double s_48) => J.F0((_113) => (Val)(((s_48 = ((s_48 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val at_33(Val x_49, Val z_50, double up_51) => (Val)new Three.Vector3(J.Add(J.X(M_world.REED_120, ref S[2355]), x_49), ((J.Yn(M_world.REED_120, ref S[2356]) + M_world.reedH_121(x_49, z_50)) + up_51), J.Add(J.Z(M_world.REED_120, ref S[2357]), z_50));
public static Val on_34(Val x_52, Val z_53) => (Val)new Three.Vector3(J.Add(J.X(M_world.REED_120, ref S[2358]), x_52), J.Y(M_world.REED_120, ref S[2359]), J.Add(J.Z(M_world.REED_120, ref S[2360]), z_53));
}
}
