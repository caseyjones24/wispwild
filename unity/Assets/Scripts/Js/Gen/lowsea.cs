// Written by unity/tools/translate from src/lowsea.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_lowsea {
static readonly Site[] S = new Site[2368];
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
static Arr kept162;
static Arr kept163;
static Arr kept164;
static Arr kept165;
static Arr kept166;
static Arr kept167;
static Arr kept168;
static Arr kept169;
static Arr kept170;
static Arr kept171;
static Arr kept172;
static Arr kept173;
static Arr kept174;
static Arr kept175;
static Arr kept176;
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
NAMES_35 = J.O(L0, "Hesper, the harbour keeper", "Cobb, who builds boats", "Linnet", "A letter in a jam jar");
LOST_36 = J.A(J.O(L1, 34d, (-28d), 12079162d, 15786176d, 4156058d, "Big Tam", "Is that a light? Please tell me that's a light!", "Is there any soup left? We've been out here forever!"), J.O(L1, (-14d), 72d, 14196794d, 15266016d, 5937770d, "The twins", "We're not lost. We're just going round in circles!", "I was sure we were nearly there. We've been nearly there for months."), J.O(L1, 108d, 42d, 6970010d, 16049388d, 13130362d, "Nan Oster", "You took your time! I've been out here so long that I've knitted four jumpers.", "One of them's for you. It's got three arms, sorry. I was knitting in the dark."), J.O(L1, 46d, (-118d), 8030794d, 15788240d, 8018490d, "A goat", "Meh.", "Meh!"));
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
_ = J.Set(self, N.sea, ref S[24], J.New((Val)M_boat.Sea_21, J.Get(G_54, N.scene, ref S[22]), M_world.REED_119, 146d, M_world.reedH_120_v, (J.NN(out Val t4, J.Get(G_54, N.quality, ref S[23])) ? J.N(t4) : 1d)));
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
if ((J.T((J.NN(out Val t7, J.Get(J.Get(G_54, N.state, ref S[71]), N.solved, ref S[72])) ? J.GetK(t7, string.Concat("m-reed-", J.S(k_61))) : default(Val))) && !J.T(J.GetK(J.Get(J.Get(G_54, N.state, ref S[73]), N.shards, ref S[74]), string.Concat("reed-", J.S(k_61)))))) { _ = J.M(M_55, N.showShard, ref S[75], J.GetK(J.Get(M_55, N.shards, ref S[76]), string.Concat("reed-", J.S(k_61))), at_33((Val)(((-112d) + (J.N(J.M((Val)("bwre"), N.indexOf, ref S[77], J.At(k_61, 0d))) * 2.6d))), (Val)(9d), 2.2d), true);
}
} } }
Val spot_56 = J.Set(self, N.spot, ref S[80], J.O(L5, at_33((Val)((-99d)), (Val)(4d), 0d), at_33((Val)((-104d)), (Val)((-16d)), 0d), J.M(on_34((Val)((-75d)), (Val)(6.2d)), N.setY, ref S[78], (J.Yn(M_world.REED_119, ref S[79]) + 1.5d))));
{ Arr t8 = J.Walk(spot_56); for (int it8 = 0; it8 < t8.n; it8++) { string id_64 = J.S(t8.a[it8]);
{ Val a_65 = J.SetK(J.Get(self, N.a, ref S[83]), id_64, J.New((Val)M_kin.Actor_21, id_64, J.GetK(spot_56, id_64), J.Get(G_54, N.scene, ref S[82]), "reed"));
_ = J.Set(a_65, N.yaw, ref S[84], 1.6d);
_ = J.M(a_65, N.stand, ref S[85]);
} } }
return default(Val);
}
public static Val LowSea_43_lamp(Val self, Val pos_66, Val r_67, Val lit_68) { return (Val)J.O0().Put(N.pos, pos_66).Put(N.top, J.M(J.M(pos_66, N.clone, ref S[86]), N.setY, ref S[87], (J.Yn(pos_66, ref S[88]) + 0.4d))).Put(N.lit, lit_68).Put(N.grow, (J.T(lit_68) ? 1d : 0d)).Put(N.r, r_67).Getter(N.radius, J.F0((self8) => { return (Val)((J.T(J.Get(self8, N.lit, ref S[89])) ? (J.Gn(self8, N.r, ref S[90]) * (1d - Math.Pow((1d - J.N(J.Get(self8, N.grow, ref S[91]))), 3d))) : 0d));
})).Put(N.kindle, J.F0((self9) => { _ = J.Set(self9, N.lit, ref S[92], true);
return default(Val);
})).Put(N.update, J.F0((self10) => { return default(Val);
})).Put(N.beacon, J.O(L6, false));
}
public static Val LowSea_43_lights(Val self) { return J.A(J.Get(self, N.hl, ref S[93]), J.Get(self, N.far, ref S[94]), J.Get(self, N.stern, ref S[95]));
}
public static Val LowSea_43_put(Val self, Val m_69, Val p_70, Val p12_2) { Val ry_71 = J.Def(p12_2) ? p12_2 : (Val)(0d);
_ = J.M(J.Get(m_69, N.position, ref S[96]), N.copy, ref S[97], p_70);
_ = J.Set(J.Get(m_69, N.rotation, ref S[99]), N.y, ref S[100], ry_71);
_ = J.M(J.Get(self, N.props, ref S[101]), N.add, ref S[102], m_69);
return m_69;
}
public static Val LowSea_43_track(Val self) { _ = J.Set(self, N.curve, ref S[104], (Val)new Three.CatmullRomCurve3(J.M(TRACK_39, N.map, ref S[103], J.F1((_14, p14_0) => { Val x_72 = J.At(p14_0, 0d);
Val z_73 = J.At(p14_0, 1d);
return on_34(x_72, z_73); })), true, "catmullrom", 0.5d));
_ = J.Set(self, N.pts, ref S[108], J.M(J.M(J.Get(self, N.curve, ref S[105]), N.getSpacedPoints, ref S[106], 280d), N.slice, ref S[107], 0d, 280d));
_ = J.Set(self, N.len, ref S[111], J.M(J.Get(self, N.curve, ref S[109]), N.getLength, ref S[110]));
return default(Val);
}
public static Val LowSea_43_on(Val self, Val u_74, Val p15_1) { Val side_75 = J.Def(p15_1) ? p15_1 : (Val)(0d);
_ = (u_74 = (Val)((((J.N(u_74) % 1d) + 1d) % 1d)));
Val p_76 = J.M(J.Get(self, N.curve, ref S[112]), N.getPointAt, ref S[113], u_74);
Val t_77 = J.M(J.Get(self, N.curve, ref S[114]), N.getTangentAt, ref S[115], u_74);
_ = J.Set(p_76, N.x, ref S[118], (J.Xn(p_76, ref S[116]) + (J.Zn(t_77, ref S[117]) * J.N(side_75))));
_ = J.Set(p_76, N.z, ref S[121], (J.Zn(p_76, ref S[119]) - (J.Xn(t_77, ref S[120]) * J.N(side_75))));
_ = J.Set(p_76, N.y, ref S[123], J.Y(M_world.REED_119, ref S[122]));
return p_76;
}
public static Val LowSea_43_yawAt(Val self, Val u_78) { Val t_79 = J.M(J.Get(self, N.curve, ref S[124]), N.getTangentAt, ref S[125], (((J.N(u_78) % 1d) + 1d) % 1d));
return (Val)(Lib.Atan2(J.Xn(t_79, ref S[126]), J.Zn(t_79, ref S[127])));
}
public static Val LowSea_43_harbour(Val self) { Val s_83 = default(Val);
Val o_84 = default(Val);
Val G_80 = J.Get(self, N.G, ref S[128]);
Val R_81 = rng_32(311d);
double T_82 = 8017462d;
s_83 = J.New((Val)M_beasts.Sculpt_13);
o_84 = (Val)new Three.Color();
Val n_85 = J.M(J.Get(J.Get(self, N.S, ref S[129]), N.home, ref S[130]), N.reduce, ref S[131], J.F2((_18, a_90, c_91) => J.Add(a_90, c_91)), 0d);
_ = J.Set(self, N.hl, ref S[133], J.M(self, N.lamp, ref S[132], at_33((Val)((-100d)), (Val)(1d), 3d), (13d + (J.N(n_85) * 7d)), true));
_ = J.Set(self, N.stern, ref S[138], J.M(self, N.lamp, ref S[134], J.M(J.Get(J.Get(self, N.boat, ref S[135]), N.pos, ref S[136]), N.clone, ref S[137]), 9d, true));
_ = J.Set(self, N.wins, ref S[139], J.A());
Val wm_86 = J.Set(self, N.wm, ref S[142], (Val)new Three.MeshBasicMaterial(J.O(L7, (J.T(J.Get(J.Get(self, N.S, ref S[140]), N.open, ref S[141])) ? 16764792d : 2763318d))));
Val win_87 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t11 = (kept162 ??= J.It(J.A(J.A((-126d), (-13d), 0.5d, 4.6d, 12079162d, 15260868d), J.A((-116d), (-21d), 1.2d, 3.8d, 3111552d, 14207144d), J.A((-126d), 12d, (-0.6d), 4.4d, 14196794d, 14476512d), J.A((-114d), 20d, (-1.3d), 4d, 6970010d, 15258820d), J.A((-134d), 1d, 0d, 4.2d, 5933658d, 14999760d)))); for (int it11 = 0; it11 < t11.n; it11++) { Val x_92 = J.At(t11.a[it11], 0d);
Val z_93 = J.At(t11.a[it11], 1d);
Val ry_94 = J.At(t11.a[it11], 2d);
Val L_95 = J.At(t11.a[it11], 3d);
Val hull_96 = J.At(t11.a[it11], 4d);
Val wall_97 = J.At(t11.a[it11], 5d);
{ Val M_99 = default(Val);
Val p_98 = at_33(x_92, z_93, 0d);
M_99 = J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[143], J.Add(ry_94, (Val)((Math.PI / 2d)))), N.setPosition, ref S[144], p_98);
Val w_100(Val q_105) => J.M(q_105, N.applyMatrix4, ref S[145], M_99);
Val A_101(Val g_106, Val c_107, Val p20_2, double y_109, Val p20_4, Val p20_5) { Val x_108 = J.Def(p20_2) ? p20_2 : (Val)(0d);
Val z_110 = J.Def(p20_4) ? p20_4 : (Val)(0d);
Val r_111 = J.Def(p20_5) ? p20_5 : J.A(0d, 0d, 0d);
Val m_112 = J.M((Val)new Three.Matrix4(), N.compose, ref S[146], (Val)new Three.Vector3(x_108, y_109, z_110), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[147], (Val)new Three.Euler(J.A0().AddAll(r_111))), (Val)new Three.Vector3(1d, 1d, 1d));
_ = J.M(s_83, N.put, ref S[148], g_106, c_107, J.M(J.M(M_99, N.clone, ref S[149]), N.multiply, ref S[150], m_112));
return default(Val);
}
_ = A_101(J.M((Val)new Three.CylinderGeometry(2.05d, 2.15d, 2.9d, 18d, 3d), N.scale, ref S[151], 1d, 1d, (J.N(L_95) / 2.6d)), J.F1((_21, q_113) => J.M(J.M(o_84, N.set, ref S[152], wall_97), N.multiplyScalar, ref S[153], (0.8d + (0.2d * Math.Abs(Lib.Sin((Lib.Atan2(J.Xn(q_113, ref S[154]), ((J.Zn(q_113, ref S[155]) / J.N(L_95)) * 2.6d)) * 14d))))))), 0d, 1.2d, 0d, default(Val));
Val H_102 = (Val)new Three.SphereGeometry(1d, 26d, 14d, 0d, TAU_30, 0d, (Math.PI / 2d));
Val P_103 = J.Get(J.Get(H_102, N.attributes, ref S[156]), N.position, ref S[157]);
{ double i_114 = 0d;
for (; (i_114 < J.N(J.Get(P_103, N.count, ref S[159]))); i_114++) { { double y_115 = J.N(J.M(P_103, N.getY, ref S[160], i_114));
double z_116 = J.N(J.M(P_103, N.getZ, ref S[161], i_114));
_ = J.M(P_103, N.setXYZ, ref S[162], i_114, ((J.N(J.M(P_103, N.getX, ref S[163], i_114)) * 2.75d) * (1d - ((0.25d * z_116) * z_116))), ((y_115 * 2.5d) + (((0.35d * z_116) * z_116) * (1d - y_115))), (z_116 * J.N(J.Add(L_95, (Val)(0.4d)))));
} } }
_ = J.M(H_102, N.computeVertexNormals, ref S[164]);
_ = A_101(H_102, J.F1((_22, q_117) => J.M(J.M(o_84, N.set, ref S[165], ((J.Yn(q_117, ref S[167]) < 0.35d) ? (Val)(15786688d) : hull_96)), N.multiplyScalar, ref S[168], (0.78d + (0.22d * Math.Abs(Lib.Sin((J.Yn(q_117, ref S[169]) * 9d))))))), 0d, 2.5d, 0d, default(Val));
_ = A_101(M_beasts.tube_10(J.M(J.A((-0.99d), (-0.85d), (-0.6d), (-0.3d), 0d, 0.3d, 0.6d, 0.85d, 0.99d), N.map, ref S[170], J.F1((_23, t_118) => { double y_119 = Math.Sqrt((1d - (J.N(t_118) * J.N(t_118))));
return J.A(0d, ((2.5d + (y_119 * 2.5d)) + (((0.35d * J.N(t_118)) * J.N(t_118)) * (1d - y_119))), (J.N(t_118) * J.N(J.Add(L_95, (Val)(0.4d)))));
})), J.A(0.08d, 0.14d, 0.08d), 8d, 24d, default(Val)), (Val)(5913124d), default(Val), 0d, default(Val), default(Val));
_ = A_101((Val)new Three.BoxGeometry(0.16d, 1.9d, 1.15d), (Val)(8014380d), 2.13d, 1d, 0d, default(Val));
_ = A_101((Val)new Three.CylinderGeometry(0.2d, 0.26d, 1.5d, 10d), (Val)(4867664d), (-0.6d), 5.2d, (J.N(L_95) * 0.45d), default(Val));
_ = A_101(M_beasts.lathe_11(J.A(J.A(0.42d, 0d), J.A(0.05d, 0.3d)), Val.Null, 10d), (Val)(4867664d), (-0.6d), 5.95d, (J.N(L_95) * 0.45d), default(Val));
{ Arr t12 = (kept163 ??= J.It(J.A(J.A(2.02d, 1.75d, 0d), J.A(2.02d, (-1.75d), 0d), J.A((-2.1d), 0.6d, 0d)))); for (int it12 = 0; it12 < t12.n; it12++) { Val wx_120 = J.At(t12.a[it12], 0d);
Val wz_121 = J.At(t12.a[it12], 1d);
Val wr_122 = J.At(t12.a[it12], 2d);
{ Val g_123 = J.M((Val)new Three.CylinderGeometry(0.42d, 0.42d, 0.14d, 16d), N.rotateZ, ref S[171], (Math.PI / 2d));
_ = J.M(win_87, N.put, ref S[172], g_123, 16777215d, J.M(J.M(M_99, N.clone, ref S[173]), N.multiply, ref S[174], J.M((Val)new Three.Matrix4(), N.makeTranslation, ref S[175], wx_120, 1.7d, wz_121)));
_ = A_101(J.M((Val)new Three.TorusGeometry(0.44d, 0.08d, 6d, 18d), N.rotateY, ref S[176], (Math.PI / 2d)), (Val)(6965808d), J.Add(wx_120, (Val)((Lib.Sign(J.N(wx_120)) * 0.05d))), 1.7d, wz_121, default(Val));
} } }
{ Arr t13 = (kept164 ??= J.It(J.A((-0.6d), 0d, 0.6d))); for (int it13 = 0; it13 < t13.n; it13++) { Val k_124 = t13.a[it13];
{ _ = J.M(v_28, N.set, ref S[177], 0d, 0d, ((J.N(k_124) * J.N(L_95)) * 0.8d));
_ = w_100(v_28);
_ = J.M(M_world.colliders_153, N.push, ref S[178], J.O(L8, J.X(v_28, ref S[179]), J.Z(v_28, ref S[180]), 2.1d, (J.Yn(p_98, ref S[181]) + 4.6d)));
_ = J.M(J.Get(G_80, N.platforms, ref S[182]), N.push, ref S[183], J.O(L9, J.X(v_28, ref S[184]), J.Z(v_28, ref S[185]), 1.7d, ((J.Yn(p_98, ref S[186]) + 4.75d) - (Math.Abs(J.N(k_124)) * 0.4d)), (J.Yn(p_98, ref S[187]) + 4.3d), true));
} } }
Val gl_104 = M_fx.glowSprite_24((Val)(16758880d), (J.T(J.Get(J.Get(self, N.S, ref S[188]), N.open, ref S[189])) ? 4d : 0.01d), 0.4d);
_ = J.M(J.Get(gl_104, N.position, ref S[190]), N.copy, ref S[191], w_100(J.M(v_28, N.set, ref S[192], 3d, 1.7d, 0d)));
_ = J.M(J.Get(self, N.props, ref S[193]), N.add, ref S[194], gl_104);
_ = J.M(J.Get(self, N.wins, ref S[195]), N.push, ref S[196], gl_104);
} } }
_ = J.Set(J.M(win_87, N.mesh, ref S[199], wm_86, J.Get(self, N.props, ref S[200])), N.castShadow, ref S[201], false);
{ Arr t15 = J.It(J.A(J.A(at_33((Val)((-94d)), (Val)(4d), 0d), on_34((Val)((-71d)), (Val)(7.4d))), J.A(at_33((Val)((-96d)), (Val)((-14d)), 0d), on_34((Val)((-77d)), (Val)((-22d)))))); for (int it15 = 0; it15 < t15.n; it15++) { Val a_125 = J.At(t15.a[it15], 0d);
Val b_126 = J.At(t15.a[it15], 1d);
{ double y_127 = (J.Yn(M_world.REED_119, ref S[202]) + 1.42d);
double dx_128 = (J.Xn(b_126, ref S[203]) - J.Xn(a_125, ref S[204]));
double dz_129 = (J.Zn(b_126, ref S[205]) - J.Zn(a_125, ref S[206]));
double L_130 = Lib.Hypot(dx_128, dz_129);
double ry_131 = Lib.Atan2(dx_128, dz_129);
double N_132 = Lib.Round((L_130 / 0.62d));
_ = J.Set(a_125, N.y, ref S[208], Lib.Max((J.Yn(a_125, ref S[207]) - 0.1d), y_127));
double y0_133 = J.Yn(a_125, ref S[209]);
_ = J.Set(b_126, N.y, ref S[210], y_127);
_ = J.M(M_world.ramps_154, N.push, ref S[211], J.O(L10, J.M(a_125, N.clone, ref S[212]), J.M(b_126, N.clone, ref S[213]), 1.6d));
{ double i_134 = 0d;
for (; (i_134 <= N_132); i_134++) { { double t_135 = (i_134 / N_132);
_ = J.M(s_83, N.add, ref S[214], (Val)new Three.BoxGeometry((3.1d + (J.N(J.C(R_81)) * 0.3d)), 0.14d, 0.52d), J.M(J.M(J.M(o_84, N.set, ref S[215], 11043930d), N.multiplyScalar, ref S[216], (0.78d + (J.N(J.C(R_81)) * 0.32d))), N.clone, ref S[217]), J.A((J.Xn(a_125, ref S[218]) + (dx_128 * t_135)), ((y0_133 + ((y_127 - y0_133) * t_135)) - 0.08d), (J.Zn(a_125, ref S[219]) + (dz_129 * t_135))), J.A(0d, (ry_131 + ((J.N(J.C(R_81)) - 0.5d) * 0.04d)), 0d));
} } }
{ double i_136 = 0d;
for (; (i_136 <= 4d); i_136++) { { { Arr t16 = (kept165 ??= J.It(J.A((-1.5d), 1.5d))); for (int it16 = 0; it16 < t16.n; it16++) { Val e_137 = t16.a[it16];
{ double t_138 = (i_136 / 4d);
double x_139 = ((J.Xn(a_125, ref S[220]) + (dx_128 * t_138)) + (Lib.Cos(ry_131) * J.N(e_137)));
double z_140 = ((J.Zn(a_125, ref S[221]) + (dz_129 * t_138)) - (Lib.Sin(ry_131) * J.N(e_137)));
_ = J.M(s_83, N.add, ref S[222], M_beasts.tube_10(J.A(J.A(x_139, (y_127 - 5d), z_140), J.A(x_139, (y_127 + 0.55d), z_140)), J.A(0.17d, 0.16d), 8d, 2d, default(Val)), T_82);
} } }
} } }
} } }
Val lp_88 = at_33((Val)((-97d)), (Val)(0.6d), 0d);
_ = J.M(s_83, N.add, ref S[223], M_beasts.tube_10(J.A(J.A(J.X(lp_88, ref S[224]), (J.Yn(lp_88, ref S[225]) - 0.4d), J.Z(lp_88, ref S[226])), J.A((J.Xn(lp_88, ref S[227]) + 0.05d), (J.Yn(lp_88, ref S[228]) + 2.6d), J.Z(lp_88, ref S[229])), J.A((J.Xn(lp_88, ref S[230]) + 0.6d), (J.Yn(lp_88, ref S[231]) + 3.5d), J.Z(lp_88, ref S[232]))), J.A(0.14d, 0.12d, 0.1d), 8d, 8d, default(Val)), T_82);
_ = J.M(s_83, N.add, ref S[233], M_beasts.lathe_11(J.A(J.A(0.02d, 0.62d), J.A(0.3d, 0.42d), J.A(0.27d, 0.36d), J.A(0.24d, 0.02d), J.A(0.3d, (-0.05d)), J.A(0.02d, (-0.08d))), Val.Null, 12d), 4865076d, J.A((J.Xn(lp_88, ref S[234]) + 0.68d), (J.Yn(lp_88, ref S[235]) + 2.8d), J.Z(lp_88, ref S[236])));
_ = J.M(s_83, N.add, ref S[237], M_beasts.tube_10(J.A(J.A((J.Xn(lp_88, ref S[238]) + 0.62d), (J.Yn(lp_88, ref S[239]) + 3.46d), J.Z(lp_88, ref S[240])), J.A((J.Xn(lp_88, ref S[241]) + 0.68d), (J.Yn(lp_88, ref S[242]) + 3.4d), J.Z(lp_88, ref S[243]))), J.A(0.05d, 0.05d), 6d, 2d, default(Val)), T_82);
_ = J.Set(self, N.lg, ref S[244], M_fx.glowSprite_24((Val)(16760928d), 2d, 0.95d));
_ = J.M(J.Get(J.Get(self, N.lg, ref S[245]), N.position, ref S[246]), N.set, ref S[247], (J.Xn(lp_88, ref S[248]) + 0.7d), (J.Yn(lp_88, ref S[249]) + 3.1d), J.Z(lp_88, ref S[250]));
_ = J.M(J.Get(self, N.props, ref S[251]), N.add, ref S[252], J.Get(self, N.lg, ref S[253]));
_ = J.M(M_world.colliders_153, N.push, ref S[254], J.O(L8, J.X(lp_88, ref S[255]), J.Z(lp_88, ref S[256]), 0.25d, (J.Yn(lp_88, ref S[257]) + 3d)));
{ double i_141 = 0d;
for (; (i_141 < 9d); i_141++) { { Val p_142 = at_33((Val)(((-103d) + (J.N(J.C(R_81)) * 5d))), (Val)((9d + (J.N(J.C(R_81)) * 6d))), 0d);
_ = J.M(s_83, N.add, ref S[258], M_beasts.lathe_11(J.A(J.A(0.36d, 0d), J.A(0.42d, 0.3d), J.A(0.36d, 0.62d), J.A(0.05d, 0.66d)), Val.Null, 10d), J.M(J.M(o_84, N.set, ref S[259], (J.T((i_141 % 3d)) ? 9071172d : 13130298d)), N.clone, ref S[260]), J.A(J.X(p_142, ref S[261]), (J.Yn(p_142, ref S[262]) - 0.03d), J.Z(p_142, ref S[263])), J.A(0d, 0d, ((J.N(J.C(R_81)) - 0.5d) * 0.3d)));
} } }
_ = J.M(s_83, N.mesh, ref S[264], J.Get(self, N.clay, ref S[265]), J.Get(self, N.props, ref S[266]));
Val half_89 = M_boat.boatShape_22(J.O(L11, 13150328d, 13150328d));
_ = J.Set(J.Get(half_89, N.sail, ref S[268]), N.visible, ref S[269], false);
_ = J.M(self, N.put, ref S[270], J.Get(half_89, N.g, ref S[271]), at_33((Val)((-106d)), (Val)((-21d)), 1d), 0.6d);
_ = J.Set(J.Get(J.Get(half_89, N.g, ref S[274]), N.rotation, ref S[275]), N.z, ref S[276], 0.12d);
_ = J.M(M_world.colliders_153, N.push, ref S[277], J.O(L8, J.X(J.Get(J.Get(half_89, N.g, ref S[278]), N.position, ref S[279]), ref S[280]), J.Z(J.Get(J.Get(half_89, N.g, ref S[281]), N.position, ref S[282]), ref S[283]), 1.8d, (J.Yn(J.Get(J.Get(half_89, N.g, ref S[284]), N.position, ref S[285]), ref S[286]) + 0.6d)));
return default(Val);
}
public static Val LowSea_43_goat(Val self, Val g_143) { Val s_144 = J.New((Val)M_beasts.Sculpt_13);
double W_145 = 15525596d;
_ = J.M(s_144, N.add, ref S[287], M_beasts.egg_8(0.34d, 0.36d, 0.6d, Val.Null, 16d, default(Val)), W_145, J.A(0d, 0.95d, (-0.4d)));
_ = J.M(s_144, N.add, ref S[288], M_beasts.egg_8(0.2d, 0.22d, 0.3d, Val.Null, 14d, default(Val)), W_145, J.A(0d, 1.5d, 0.22d));
_ = J.M(s_144, N.add, ref S[289], M_beasts.egg_8(0.12d, 0.11d, 0.16d, Val.Null, 10d, default(Val)), 14207160d, J.A(0d, 1.42d, 0.46d));
{ Arr t19 = (kept166 ??= J.It(J.A((-1d), 1d))); for (int it19 = 0; it19 < t19.n; it19++) { Val e_146 = t19.a[it19];
{ _ = J.M(s_144, N.add, ref S[290], M_beasts.tube_10(J.A(J.A((J.N(e_146) * 0.09d), 1.66d, 0.14d), J.A((J.N(e_146) * 0.14d), 1.9d, 0d), J.A((J.N(e_146) * 0.18d), 1.96d, (-0.2d))), J.A(0.05d, 0.04d, 0.02d), 7d, 6d, default(Val)), 8022616d);
_ = J.M(s_144, N.add, ref S[291], M_beasts.egg_8(0.045d, 0.045d, 0.04d, Val.Null, 8d, default(Val)), 2103328d, J.A((J.N(e_146) * 0.15d), 1.56d, 0.38d));
_ = J.M(s_144, N.add, ref S[292], M_beasts.egg_8(0.05d, 0.03d, 0.16d, Val.Null, 8d, default(Val)), W_145, J.A((J.N(e_146) * 0.26d), 1.56d, 0.12d), J.A(0d, (J.N(e_146) * 1.1d), 0d));
{ Arr t20 = (kept167 ??= J.It(J.A((-0.1d), (-0.7d)))); for (int it20 = 0; it20 < t20.n; it20++) { Val z_147 = t20.a[it20];
{ _ = J.M(s_144, N.add, ref S[293], M_beasts.tube_10(J.A(J.A((J.N(e_146) * 0.17d), 0.2d, z_147), J.A((J.N(e_146) * 0.17d), 0.8d, z_147)), J.A(0.06d, 0.08d), 7d, 2d, default(Val)), W_145);
} } }
} } }
_ = J.M(s_144, N.add, ref S[294], M_beasts.blade_12((Val)(0.35d), 0.1d, 0.1d, 0.35d), W_145, J.A(0d, 1.34d, 0.4d), J.A(Math.PI, 0d, 0d));
_ = J.M(s_144, N.mesh, ref S[295], M_beasts.skin_7(J.O(L12, 0d)), g_143);
return default(Val);
}
public static Val LowSea_43_lighthouse(Val self) { Val p_148 = default(Val);
Val o_150 = default(Val);
double H_151 = default(double);
double y_152 = default(double);
double N_153 = default(double);
double turns_154 = default(double);
double r_155 = default(double);
p_148 = J.Set(self, N.rock, ref S[300], at_33(J.X(J.Get(M_world.REED_119, N.lamp, ref S[296]), ref S[297]), J.Z(J.Get(M_world.REED_119, N.lamp, ref S[298]), ref S[299]), 0d));
Val s_149 = J.New((Val)M_beasts.Sculpt_13);
o_150 = (Val)new Three.Color();
H_151 = 17d;
y_152 = J.Yn(p_148, ref S[301]);
_ = J.Set(self, N.top, ref S[304], (Val)new Three.Vector3(J.X(p_148, ref S[302]), ((y_152 + H_151) + 1.9d), J.Z(p_148, ref S[303])));
_ = J.Set(self, N.far, ref S[309], J.M(self, N.lamp, ref S[305], J.Get(self, N.top, ref S[306]), 60d, !!J.T(J.Get(J.Get(self, N.S, ref S[307]), N.eel, ref S[308]))));
_ = J.M(s_149, N.add, ref S[310], M_beasts.lathe_11(J.A(J.A(3.6d, (-2d)), J.A(3.4d, 0.6d), J.A(2.7d, (H_151 * 0.5d)), J.A(2.3d, (H_151 - 0.6d)), J.A(2.9d, (H_151 - 0.2d)), J.A(4.1d, (H_151 - 0.1d)), J.A(4.1d, (H_151 + 0.15d)), J.A(0.1d, (H_151 + 0.16d))), Val.Null, 40d), J.F1((_26, q_157) => J.M(J.M(o_150, N.set, ref S[311], ((J.Yn(q_157, ref S[313]) > (H_151 - 0.7d)) ? 6965812d : (J.T((Math.Floor(((J.Yn(q_157, ref S[314]) + 1d) / 3.2d)) % 2d)) ? 13127740d : 15919832d))), N.multiplyScalar, ref S[315], (0.9d + ((0.1d * Lib.Sin((J.Yn(q_157, ref S[316]) * 8d))) * Lib.Sin((Lib.Atan2(J.Xn(q_157, ref S[317]), J.Zn(q_157, ref S[318])) * 11d)))))));
_ = J.M(s_149, N.add, ref S[319], M_beasts.lathe_11(J.A(J.A(1.5d, (H_151 + 3.5d)), J.A(1.62d, (H_151 + 3.6d)), J.A(0.9d, (H_151 + 4.5d)), J.A(0.12d, (H_151 + 5d)), J.A(0.1d, (H_151 + 5.7d)), J.A(0.01d, (H_151 + 5.7d))), Val.Null, 24d), 13127740d);
{ double i_158 = 0d;
for (; (i_158 < 6d); i_158++) { { double a_159 = ((i_158 / 6d) * TAU_30);
_ = J.M(s_149, N.add, ref S[320], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_159) * 1.35d), H_151, (Lib.Sin(a_159) * 1.35d)), J.A((Lib.Cos(a_159) * 1.35d), (H_151 + 3.6d), (Lib.Sin(a_159) * 1.35d))), J.A(0.07d, 0.07d), 6d, 1d, default(Val)), 3814464d);
} } }
_ = J.M(s_149, N.add, ref S[321], M_beasts.lathe_11(J.A(J.A(0.7d, H_151), J.A(0.5d, (H_151 + 0.8d)), J.A(0.9d, (H_151 + 1.2d)), J.A(0.8d, (H_151 + 1.3d)), J.A(0.02d, (H_151 + 1.1d))), Val.Null, 20d), 12092474d);
N_153 = 26d;
turns_154 = 1.75d;
r_155 = 4.5d;
Val pt_156(double k_160) { double a_161 = (2.6d + (((k_160 / N_153) * turns_154) * TAU_30));
return (Val)new Three.Vector3((J.Xn(p_148, ref S[322]) + (Lib.Cos(a_161) * r_155)), ((y_152 + 0.2d) + (((H_151 - 0.05d) * k_160) / N_153)), (J.Zn(p_148, ref S[323]) + (Lib.Sin(a_161) * r_155)));
}
{ double i_162 = 0d;
for (; (i_162 < N_153); i_162++) { { Val a_163 = pt_156(i_162);
Val b_164 = pt_156((i_162 + 1d));
_ = J.M(M_world.ramps_154, N.push, ref S[324], J.O(L10, J.M(a_163, N.clone, ref S[325]), J.M(b_164, N.clone, ref S[326]), 1.05d));
Val m_165 = J.M(J.M(a_163, N.clone, ref S[327]), N.lerp, ref S[328], b_164, 0.5d);
double ry_166 = Lib.Atan2((J.Xn(b_164, ref S[329]) - J.Xn(a_163, ref S[330])), (J.Zn(b_164, ref S[331]) - J.Zn(a_163, ref S[332])));
{ Arr t21 = (kept168 ??= J.It(J.A(0.25d, 0.75d))); for (int it21 = 0; it21 < t21.n; it21++) { Val e_167 = t21.a[it21];
{ Val q_168 = J.M(J.M(a_163, N.clone, ref S[333]), N.lerp, ref S[334], b_164, e_167);
_ = J.M(s_149, N.add, ref S[335], (Val)new Three.BoxGeometry(2d, 0.2d, 1.5d), J.M(J.M(J.M(o_150, N.set, ref S[336], 10122312d), N.multiplyScalar, ref S[337], (0.85d + ((i_162 % 3d) * 0.08d))), N.clone, ref S[338]), J.A((J.Xn(q_168, ref S[339]) - J.Xn(p_148, ref S[340])), ((J.Yn(q_168, ref S[341]) - y_152) - 0.12d), (J.Zn(q_168, ref S[342]) - J.Zn(p_148, ref S[343]))), J.A(0d, ry_166, 0d));
} } }
_ = J.M(s_149, N.add, ref S[344], M_beasts.tube_10(J.A(J.A((J.Xn(m_165, ref S[345]) - J.Xn(p_148, ref S[346])), ((J.Yn(m_165, ref S[347]) - y_152) - 0.2d), (J.Zn(m_165, ref S[348]) - J.Zn(p_148, ref S[349]))), J.A(((J.Xn(m_165, ref S[350]) - J.Xn(p_148, ref S[351])) * 0.55d), ((J.Yn(m_165, ref S[352]) - y_152) - 1.5d), ((J.Zn(m_165, ref S[353]) - J.Zn(p_148, ref S[354])) * 0.55d))), J.A(0.09d, 0.09d), 6d, 1d, default(Val)), 5914672d);
} } }
_ = J.M(self, N.put, ref S[355], J.M(s_149, N.mesh, ref S[356], J.Get(self, N.clay, ref S[357])), J.M(p_148, N.clone, ref S[358]));
_ = J.M(J.Get(J.Get(self, N.G, ref S[359]), N.platforms, ref S[360]), N.push, ref S[361], J.O(L9, J.X(p_148, ref S[362]), J.Z(p_148, ref S[363]), 4.9d, ((y_152 + H_151) + 0.16d), ((y_152 + H_151) - 0.25d), true));
_ = J.M(M_world.colliders_153, N.push, ref S[364], J.O(L8, J.X(p_148, ref S[365]), J.Z(p_148, ref S[366]), 2.75d, ((y_152 + H_151) - 0.8d)), J.O(L13, J.X(p_148, ref S[367]), J.Z(p_148, ref S[368]), 0.9d, ((y_152 + H_151) + 1.4d), (y_152 + H_151)));
_ = J.Set(self, N.fg, ref S[369], M_fx.glowSprite_24((Val)(16769184d), 0.01d, 1d));
_ = J.M(J.Get(J.Get(self, N.fg, ref S[370]), N.position, ref S[371]), N.copy, ref S[372], J.Get(self, N.top, ref S[373]));
_ = J.M(J.Get(self, N.props, ref S[374]), N.add, ref S[375], J.Get(self, N.fg, ref S[376]));
_ = J.Set(self, N.beams, ref S[401], J.M(J.A(0d, Math.PI), N.map, ref S[377], J.F0((_28) => { Val g_169 = J.M(J.M((Val)new Three.CylinderGeometry(9d, 0.7d, 110d, 20d, 1d, true), N.rotateX, ref S[378], (Math.PI / 2d)), N.translate, ref S[379], 0d, 0d, 55d);
Val c_170 = Lib.New_Float32Array((J.N(J.Get(J.Get(J.Get(g_169, N.attributes, ref S[380]), N.position, ref S[381]), N.count, ref S[382])) * 3d));
{ double i_172 = 0d;
for (; (i_172 < (J.Len(c_170) / 3d)); i_172++) { { double k_173 = ((J.N(J.M(J.Get(J.Get(g_169, N.attributes, ref S[386]), N.position, ref S[387]), N.getZ, ref S[388], i_172)) > 50d) ? 0d : 1d);
_ = J.M(c_170, N.fill, ref S[389], k_173, (i_172 * 3d), ((i_172 * 3d) + 3d));
} } }
_ = J.M(g_169, N.setAttribute, ref S[390], "color", (Val)new Three.BufferAttribute(c_170, 3d));
Val m_171 = (Val)new Three.Mesh(g_169, (Val)new Three.MeshBasicMaterial(J.O(L14, 16769696d, true, true, 0.3d, Three.AdditiveBlending, false, Three.DoubleSide, false)));
_ = J.Set(J.Get(m_171, N.userData, ref S[392]), N.crisp, ref S[393], true);
_ = J.M(J.Get(m_171, N.position, ref S[394]), N.copy, ref S[395], J.Get(self, N.top, ref S[396]));
_ = J.Set(m_171, N.visible, ref S[397], false);
_ = J.Set(m_171, N.renderOrder, ref S[398], 5d);
_ = J.M(J.Get(self, N.props, ref S[399]), N.add, ref S[400], m_171);
return m_171;
})));
_ = J.Set(self, N.beamA, ref S[402], 0d);
return default(Val);
}
public static Val LowSea_43_needle(Val self) { Val n_174 = J.Get(M_world.REED_119, N.needle, ref S[403]);
Val p_175 = at_33(J.X(n_174, ref S[404]), J.Z(n_174, ref S[405]), 0d);
Val y_176 = J.Add(J.Y(M_world.REED_119, ref S[406]), J.Get(n_174, N.h, ref S[407]));
Val m_177 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.Gn(n_174, N.r, ref S[408]) - 0.6d), (J.Gn(n_174, N.r, ref S[409]) + 1.2d), J.Add(J.Get(n_174, N.h, ref S[410]), (Val)(7d)), 14d), M_beasts.skin_7(J.O(L12, 3d)));
_ = J.M(J.Get(J.Get(m_177, N.material, ref S[411]), N.color, ref S[412]), N.set, ref S[413], 9079444d);
_ = J.M(J.Get(m_177, N.position, ref S[414]), N.set, ref S[415], J.X(p_175, ref S[416]), (J.N(y_176) - (J.N(J.Add(J.Get(n_174, N.h, ref S[417]), (Val)(7d))) / 2d)), J.Z(p_175, ref S[418]));
_ = J.Set(J.Get(m_177, N.userData, ref S[420]), N.look, ref S[421], "crag");
_ = J.M(J.Get(self, N.props, ref S[422]), N.add, ref S[423], m_177);
_ = J.M(J.Get(J.Get(self, N.G, ref S[424]), N.platforms, ref S[425]), N.push, ref S[426], J.O(L9, J.X(p_175, ref S[427]), J.Z(p_175, ref S[428]), (J.Gn(n_174, N.r, ref S[429]) - 0.3d), y_176, (J.N(y_176) - 0.4d), true));
_ = J.M(M_world.colliders_153, N.push, ref S[430], J.O(L8, J.X(p_175, ref S[431]), J.Z(p_175, ref S[432]), (J.Gn(n_174, N.r, ref S[433]) - 0.4d), (J.N(y_176) - 0.4d)));
_ = J.Set(self, N.crown, ref S[436], (Val)new Three.Vector3(J.X(p_175, ref S[434]), y_176, J.Z(p_175, ref S[435])));
_ = J.M(J.Get(J.Get(self, N.boat, ref S[437]), N.rocks, ref S[438]), N.push, ref S[439], J.O(L15, J.X(p_175, ref S[440]), J.Z(p_175, ref S[441]), (J.Gn(n_174, N.r, ref S[442]) + 1d)));
return default(Val);
}
public static Val LowSea_43_crates(Val self) { Val s_178 = J.New((Val)M_beasts.Sculpt_13);
Val R_179 = rng_32(907d);
_ = J.M(s_178, N.add, ref S[443], (Val)new Three.BoxGeometry(1.5d, 1.1d, 1.5d), 12093518d, J.A(0d, 0.1d, 0d));
{ Arr t24 = (kept169 ??= J.It(J.A((-1d), 1d))); for (int it24 = 0; it24 < t24.n; it24++) { Val e_180 = t24.a[it24];
{ { Arr t25 = (kept170 ??= J.It(J.A((-1d), 1d))); for (int it25 = 0; it25 < t25.n; it25++) { Val k_181 = t25.a[it25];
{ _ = J.M(s_178, N.add, ref S[444], (Val)new Three.BoxGeometry(0.2d, 1.24d, 0.2d), 8016948d, J.A((J.N(e_180) * 0.72d), 0.1d, (J.N(k_181) * 0.72d)));
_ = J.M(s_178, N.add, ref S[445], (Val)new Three.BoxGeometry(1.62d, 0.18d, 0.12d), 9069632d, J.A(0d, (0.1d + (J.N(e_180) * 0.5d)), (J.N(k_181) * 0.76d)));
} } }
} } }
_ = J.Set(self, N.cr, ref S[446], J.A());
{ double i_182 = 0d;
for (; ((i_182 < 400d) && (J.Len(J.Get(self, N.cr, ref S[448])) < 28d)); i_182++) { { double x_185 = default(double);
double z_186 = default(double);
double a_183 = (J.N(J.C(R_179)) * TAU_30);
double r_184 = (20d + (J.N(J.C(R_179)) * 100d));
x_185 = (Lib.Cos(a_183) * r_184);
z_186 = (Lib.Sin(a_183) * r_184);
if (((M_world.reedH_120((Val)(x_185), (Val)(z_186)) > (-3d)) || J.T(J.M(J.Get(self, N.cr, ref S[449]), N.some, ref S[450], J.F1((_31, q_187) => (Val)((Lib.Hypot(((J.Xn(q_187, ref S[455]) - J.Xn(M_world.REED_119, ref S[456])) - x_185), ((J.Zn(q_187, ref S[457]) - J.Zn(M_world.REED_119, ref S[458])) - z_186)) < 11d))))))) { continue;
}
_ = J.M(J.Get(self, N.cr, ref S[459]), N.push, ref S[460], J.O(L16, (J.Xn(M_world.REED_119, ref S[461]) + x_185), (J.Zn(M_world.REED_119, ref S[462]) + z_186), (J.N(J.C(R_179)) * 6d), true, 0d));
} } }
_ = J.Set(self, N.crM, ref S[466], (Val)new Three.InstancedMesh(J.M(s_178, N.geo, ref S[463]), J.Get(self, N.clay, ref S[464]), J.Len(J.Get(self, N.cr, ref S[465]))));
_ = J.Set(J.Get(self, N.crM, ref S[468]), N.frustumCulled, ref S[469], false);
_ = J.Set(J.Get(self, N.crM, ref S[471]), N.castShadow, ref S[472], true);
_ = J.M(J.Get(self, N.props, ref S[473]), N.add, ref S[474], J.Get(self, N.crM, ref S[475]));
_ = J.Set(J.Get(J.Get(self, N.crM, ref S[478]), N.userData, ref S[479]), N.crisp, ref S[480], true);
return default(Val);
}
public static Val LowSea_43_gates(Val self) { Val g_191 = default(Val);
Val s_188 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_188, N.add, ref S[481], M_beasts.lathe_11(J.A(J.A(0.02d, (-0.6d)), J.A(0.6d, (-0.5d)), J.A(0.85d, (-0.1d)), J.A(0.85d, 0.35d), J.A(0.6d, 0.7d), J.A(0.16d, 0.8d), J.A(0.1d, 0.85d)), Val.Null, 18d), J.F1((_33, q_192) => (Val)new Three.Color((((J.Yn(q_192, ref S[483]) > (-0.05d)) && (J.Yn(q_192, ref S[485]) < 0.4d)) ? 15919832d : 14176316d))));
_ = J.M(s_188, N.add, ref S[486], (Val)new Three.CylinderGeometry(0.06d, 0.08d, 2.9d, 8d), 8016948d, J.A(0d, 2.1d, 0d));
_ = J.M(s_188, N.add, ref S[487], M_beasts.egg_8(0.13d, 0.13d, 0.13d, Val.Null, 8d, default(Val)), 15777872d, J.A(0d, 3.6d, 0d));
{ Val f_193 = (Val)new Three.PlaneGeometry(1.3d, 0.8d, 8d, 3d);
Val P_194 = J.Get(J.Get(f_193, N.attributes, ref S[488]), N.position, ref S[489]);
{ double i_196 = 0d;
for (; (i_196 < J.N(J.Get(P_194, N.count, ref S[491]))); i_196++) { { double x_197 = ((J.N(J.M(P_194, N.getX, ref S[492], i_196)) + 0.65d) / 1.3d);
_ = J.M(P_194, N.setXYZ, ref S[493], i_196, (x_197 * 1.3d), (J.N(J.M(P_194, N.getY, ref S[494], i_196)) * (1d - (x_197 * 0.75d))), (Lib.Sin((x_197 * 5d)) * 0.12d));
} } }
_ = J.M(f_193, N.computeVertexNormals, ref S[495]);
Val b_195 = J.M(f_193, N.clone, ref S[496]);
_ = J.M(J.Get(J.Get(b_195, N.index, ref S[497]), N.array, ref S[498]), N.reverse, ref S[499]);
_ = J.M(J.Get(J.Get(J.Get(b_195, N.attributes, ref S[500]), N.normal, ref S[501]), N.array, ref S[502]), N.forEach, ref S[503], J.F3((_34, q_198, i_199, a_200) => { _ = J.SetK(a_200, i_199, (-J.N(q_198)));
return default(Val);
}));
{ Arr t29 = J.It(J.A(f_193, b_195)); for (int it29 = 0; it29 < t29.n; it29++) { Val g_201 = t29.a[it29];
{ _ = J.M(s_188, N.add, ref S[504], g_201, 15775808d, J.A(0.05d, 3.05d, 0d));
} } }
}
_ = J.Set(self, N.gt, ref S[505], J.A());
{ double i_202 = 0d;
for (; (i_202 < 9d); i_202++) { { { Arr t30 = (kept171 ??= J.It(J.A((-7.5d), 7.5d))); for (int it30 = 0; it30 < t30.n; it30++) { Val e_203 = t30.a[it30];
{ _ = J.M(J.Get(self, N.gt, ref S[506]), N.push, ref S[507], J.M(self, N.on, ref S[508], (i_202 / 9d), e_203));
} } }
} } }
_ = J.Set(self, N.gM, ref S[512], (Val)new Three.InstancedMesh(J.M(s_188, N.geo, ref S[509]), J.Get(self, N.clay, ref S[510]), J.Len(J.Get(self, N.gt, ref S[511]))));
_ = J.Set(J.Get(self, N.gM, ref S[514]), N.frustumCulled, ref S[515], false);
_ = J.Set(J.Get(J.Get(self, N.gM, ref S[518]), N.userData, ref S[519]), N.crisp, ref S[520], true);
_ = J.M(J.Get(self, N.props, ref S[521]), N.add, ref S[522], J.Get(self, N.gM, ref S[523]));
Val r_189 = J.New((Val)M_beasts.Sculpt_13);
double T_190 = 11041352d;
{ double i_204 = 0d;
for (; (i_204 < 9d); i_204++) { { double k_205 = (i_204 / 8d);
_ = J.M(r_189, N.add, ref S[524], (Val)new Three.BoxGeometry(5.4d, 0.16d, 0.86d), (J.T((i_204 % 2d)) ? T_190 : 12619864d), J.A(0d, ((-0.35d) + (k_205 * 2.3d)), ((-3.6d) + (k_205 * 7.2d))), J.A((-0.31d), 0d, 0d));
} } }
{ Arr t33 = (kept172 ??= J.It(J.A((-2.4d), 2.4d))); for (int it33 = 0; it33 < t33.n; it33++) { Val e_206 = t33.a[it33];
{ _ = J.M(r_189, N.add, ref S[525], M_beasts.tube_10(J.A(J.A(e_206, (-0.8d), 3.5d), J.A(e_206, 1.9d, 3.6d)), J.A(0.14d, 0.14d), 7d, 2d, default(Val)), 6965808d);
_ = J.M(r_189, N.add, ref S[526], M_beasts.egg_8(0.45d, 0.45d, 3.4d, Val.Null, 12d, default(Val)), 8018490d, J.A(e_206, (-0.5d), 0.4d));
} } }
g_191 = J.M(r_189, N.geo, ref S[527]);
_ = J.Set(self, N.rp, ref S[539], J.M(J.A(0.17d, 0.47d, 0.8d), N.map, ref S[528], J.F1((_35, u_207) => { Val p_208 = J.M(self, N.on, ref S[529], u_207);
Val m_209 = (Val)new Three.Mesh(g_191, J.Get(self, N.clay, ref S[530]));
_ = J.Set(m_209, N.castShadow, ref S[531], true);
_ = J.Set(J.Get(m_209, N.userData, ref S[533]), N.crisp, ref S[534], true);
_ = J.M(self, N.put, ref S[535], m_209, p_208, J.M(self, N.yawAt, ref S[536], u_207));
return J.O(L17, p_208, m_209, Lib.Sin(J.N(J.M(self, N.yawAt, ref S[537], u_207))), Lib.Cos(J.N(J.M(self, N.yawAt, ref S[538], u_207))));
})));
_ = J.M(J.Get(J.Get(self, N.sea, ref S[540]), N.extra, ref S[541]), N.push, ref S[542], J.F2((_36, x_210, z_211) => { double y_212 = (-1000000000d);
{ Arr t35 = J.It(J.Get(self, N.rp, ref S[543])); for (int it35 = 0; it35 < t35.n; it35++) { Val q_213 = t35.a[it35];
{ double dx_214 = (J.N(x_210) - J.Xn(J.Get(q_213, N.p, ref S[544]), ref S[545]));
double dz_215 = (J.N(z_211) - J.Zn(J.Get(q_213, N.p, ref S[546]), ref S[547]));
double u_216 = ((dx_214 * J.N(J.Get(q_213, N.s, ref S[548]))) + (dz_215 * J.N(J.Get(q_213, N.c, ref S[549]))));
double w_217 = ((dx_214 * J.N(J.Get(q_213, N.c, ref S[550]))) - (dz_215 * J.N(J.Get(q_213, N.s, ref S[551]))));
if ((((u_216 > (-4d)) && (u_216 < 3.9d)) && (Math.Abs(w_217) < 2.7d))) { _ = (y_212 = Lib.Max(y_212, ((J.Yn(J.Get(J.Get(q_213, N.m, ref S[552]), N.position, ref S[553]), ref S[554]) - 0.2d) + (((u_216 + 3.6d) / 7.2d) * 2.3d))));
}
} } }
return (Val)(y_212);
}));
return default(Val);
}
public static Val LowSea_43_whaleShape(Val self) { Val g_218 = default(Val);
Val o_220 = default(Val);
g_218 = J.Set(self, N.wh, ref S[555], (Val)new Three.Group());
Val s_219 = J.New((Val)M_beasts.Sculpt_13);
o_220 = (Val)new Three.Color();
Val body_221 = M_beasts.egg_8(4.7d, 4.3d, 14d, J.F2((_38, q_223, u_224) => { double t_225 = J.Zn(u_224, ref S[556]);
if ((t_225 < 0d)) { double k_226 = (1d + (t_225 * 0.55d));
_ = J.Set(q_223, N.x, ref S[558], (J.Xn(q_223, ref S[557]) * k_226));
_ = J.Set(q_223, N.y, ref S[560], (J.Yn(q_223, ref S[559]) * (k_226 + 0.05d)));
}
_ = J.Set(q_223, N.y, ref S[562], (J.Yn(q_223, ref S[561]) - ((t_225 * t_225) * 0.5d)));
if ((J.Yn(u_224, ref S[564]) < (-0.2d))) { _ = J.Set(q_223, N.y, ref S[566], (J.Yn(q_223, ref S[565]) * 0.8d));
}
return default(Val);
}), 44d, default(Val));
_ = J.M(s_219, N.add, ref S[567], body_221, J.F1((_39, q_227) => J.M(J.M(J.M(o_220, N.set, ref S[568], ((J.Yn(q_227, ref S[570]) < (-0.4d)) ? 14999772d : 5533836d)), N.lerp, ref S[571], (Val)new Three.Color(7311014d), Lib.Max(0d, ((Lib.Sin(((J.Xn(q_227, ref S[572]) * 2d) + J.Zn(q_227, ref S[573]))) * Lib.Sin((J.Zn(q_227, ref S[574]) * 1.7d))) * 0.7d))), N.multiplyScalar, ref S[575], ((J.Yn(q_227, ref S[577]) < (-0.6d)) ? (0.85d + (0.15d * Lib.Sin((J.Xn(q_227, ref S[578]) * 7d)))) : 1d))));
{ double i_228 = 0d;
for (; (i_228 < 26d); i_228++) { { double a_229 = (i_228 * 2.4d);
double z_230 = ((-8d) + ((i_228 * 5.3d) % 19d));
double w_231 = (1.2d + ((i_228 * 1.7d) % 2.6d));
double x_232 = (Lib.Sin(a_229) * w_231);
double y_233 = ((4.3d * Math.Sqrt(Lib.Max(0d, ((1d - Math.Pow((z_230 / 14d), 2d)) - Math.Pow((x_232 / 4.7d), 2d))))) - (Math.Pow((z_230 / 14d), 2d) * 0.5d));
if ((Lib.Hypot(x_232, (z_230 - 7.5d)) > 2d)) { _ = J.M(s_219, N.add, ref S[579], M_beasts.egg_8(0.3d, 0.22d, 0.3d, Val.Null, 8d, default(Val)), 13617332d, J.A((x_232 * ((z_230 < 0d) ? (1d + ((z_230 / 14d) * 0.55d)) : 1d)), ((y_233 - 0.05d) + ((z_230 < 0d) ? (z_230 * 0.12d) : 0d)), z_230));
}
} } }
{ Arr t36 = (kept173 ??= J.It(J.A((-1d), 1d))); for (int it36 = 0; it36 < t36.n; it36++) { Val e_234 = t36.a[it36];
{ _ = J.M(s_219, N.add, ref S[580], M_beasts.egg_8(0.36d, 0.36d, 0.3d, Val.Null, 14d, default(Val)), 1841700d, J.A((J.N(e_234) * 4d), 0.3d, 8.2d));
_ = J.M(s_219, N.add, ref S[581], M_beasts.egg_8(0.1d, 0.1d, 0.1d, Val.Null, 8d, default(Val)), 16777215d, J.A((J.N(e_234) * 4.28d), 0.46d, 8.35d));
_ = J.M(s_219, N.add, ref S[582], M_beasts.tube_10(J.A(J.A((J.N(e_234) * 3.4d), 0.95d, 7.4d), J.A((J.N(e_234) * 4d), 0.95d, 8.2d), J.A((J.N(e_234) * 3.7d), 0.9d, 9d)), J.A(0.12d, 0.16d, 0.12d), 8d, 8d, default(Val)), 4612218d);
_ = J.M(s_219, N.add, ref S[583], M_beasts.tube_10(J.A(J.A((J.N(e_234) * 2.2d), (-1.9d), 12.4d), J.A((J.N(e_234) * 3.7d), (-1.5d), 10.6d), J.A((J.N(e_234) * 4.3d), (-0.7d), 9d)), J.A(0.07d, 0.09d, 0.05d), 6d, 10d, default(Val)), 3097174d);
} } }
_ = J.M(s_219, N.add, ref S[584], M_beasts.lathe_11(J.A(J.A(0.95d, 0d), J.A(0.8d, 0.2d), J.A(0.5d, 0.18d), J.A(0.35d, (-0.2d))), Val.Null, 16d), 4150892d, J.A(0d, 3.45d, 7.5d));
_ = J.M(s_219, N.mesh, ref S[585], M_beasts.skin_7(J.O(L3, 0d, 0.7d)), g_218);
_ = J.Set(self, N.fins, ref S[592], J.M(J.A((-1d), 1d), N.map, ref S[586], J.F1((_40, e_235) => { Val f_236 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(f_236, N.add, ref S[587], M_beasts.egg_8(3.2d, 0.3d, 1.2d, J.F2((_41, q_237, u_238) => { _ = J.Set(q_237, N.z, ref S[590], (J.Zn(q_237, ref S[588]) - (Math.Abs(J.Xn(q_237, ref S[589])) * 0.3d)));
return default(Val);
}), 16d, default(Val)), 4875390d, J.A((J.N(e_235) * 2.6d), 0d, 0d));
return J.M(f_236, N.mesh, ref S[591], M_beasts.skin_7(J.O(L12, 0d)), g_218, J.A((J.N(e_235) * 3.6d), (-1.6d), 4d));
})));
Val tl_222 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(tl_222, N.add, ref S[593], M_beasts.tube_10(J.A(J.A(0d, 0d, 3d), J.A(0d, 0d, 0d), J.A(0d, 0.1d, (-3d))), J.A(1.5d, 1d, 0.5d), 14d, 10d, default(Val)), 5139078d);
{ Arr t37 = (kept174 ??= J.It(J.A((-1d), 1d))); for (int it37 = 0; it37 < t37.n; it37++) { Val e_239 = t37.a[it37];
{ _ = J.M(tl_222, N.add, ref S[594], M_beasts.egg_8(2.5d, 0.22d, 1.1d, J.F1((_42, q_240) => { _ = J.Set(q_240, N.z, ref S[597], (J.Zn(q_240, ref S[595]) - (Math.Abs(J.Xn(q_240, ref S[596])) * 0.35d)));
return default(Val);
}), 14d, default(Val)), 4875390d, J.A((J.N(e_239) * 1.9d), 0.1d, (-3.4d)), J.A(0d, (J.N(e_239) * 0.35d), 0d));
} } }
_ = J.Set(self, N.tail, ref S[599], J.M(tl_222, N.mesh, ref S[598], M_beasts.skin_7(J.O(L12, 0d)), g_218, J.A(0d, (-0.6d), (-13d))));
_ = J.Set(J.Get(g_218, N.userData, ref S[601]), N.level, ref S[602], "reed");
_ = J.M(J.Get(J.Get(self, N.G, ref S[603]), N.scene, ref S[604]), N.add, ref S[605], g_218);
_ = J.Set(self, N.wc, ref S[607], (Val)new Three.CatmullRomCurve3(J.M(WHALE_40, N.map, ref S[606], J.F1((_43, p43_0) => { Val x_241 = J.At(p43_0, 0d);
Val z_242 = J.At(p43_0, 1d);
return on_34(x_241, z_242); })), true, "catmullrom", 0.5d));
_ = J.Set(self, N.wl, ref S[610], J.M(J.Get(self, N.wc, ref S[608]), N.getLength, ref S[609]));
_ = J.Set(self, N.wu, ref S[611], 0.05d);
_ = J.Set(self, N.wp, ref S[612], (Val)new Three.Vector3());
_ = J.Set(self, N.wy, ref S[613], 0d);
_ = J.Set(self, N.blowT, ref S[614], 0d);
_ = J.Set(self, N.wpf, ref S[619], J.M(J.A((-9d), (-5.5d), (-2d), 1.5d, 5d, 8d), N.map, ref S[615], J.F1((_44, z_243) => { Val f_244 = J.O(L18, z_243, 0d, 0d, 3.1d, 0d, 0d, true, 0d, 0d, 0d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[616]), N.platforms, ref S[617]), N.push, ref S[618], f_244);
return f_244;
})));
_ = J.Set(self, N.hole, ref S[620], (Val)new Three.Vector3());
_ = J.M(self, N.moveWhale, ref S[621], 0.001d, 0d);
_ = J.M(J.Get(J.Get(self, N.sea, ref S[622]), N.extra, ref S[623]), N.push, ref S[624], J.F2((_45, x_245, z_246) => J.M(self, N.back, ref S[625], x_245, z_246)));
return default(Val);
}
public static Val LowSea_43_back(Val self, Val x_247, Val z_248) { double dx_249 = (J.N(x_247) - J.Xn(J.Get(self, N.wp, ref S[626]), ref S[627]));
double dz_250 = (J.N(z_248) - J.Zn(J.Get(self, N.wp, ref S[628]), ref S[629]));
if ((((dx_249 * dx_249) + (dz_250 * dz_250)) > 210d)) { return (Val)((-1000000000d));
}
double s_251 = Lib.Sin(J.Gn(self, N.wyaw, ref S[630]));
double c_252 = Lib.Cos(J.Gn(self, N.wyaw, ref S[631]));
double lz_253 = ((dx_249 * s_251) + (dz_250 * c_252));
double lx_254 = ((dx_249 * c_252) - (dz_250 * s_251));
double k_255 = ((1d - Math.Pow((lz_253 / 14d), 2d)) - Math.Pow((lx_254 / (4.7d * ((lz_253 < 0d) ? (1d + ((lz_253 / 14d) * 0.55d)) : 1d))), 2d));
return (Val)(((k_255 <= 0d) ? (-1000000000d) : ((J.Yn(J.Get(self, N.wp, ref S[632]), ref S[633]) + ((4.3d * Math.Sqrt(k_255)) * ((lz_253 < 0d) ? (1.05d + ((lz_253 / 14d) * 0.55d)) : 1d))) - (Math.Pow((lz_253 / 14d), 2d) * 0.5d))));
}
public static Val LowSea_43_moveWhale(Val self, Val dt_256, Val sp_257) { _ = J.Set(self, N.wu, ref S[636], ((J.Gn(self, N.wu, ref S[634]) + ((J.N(sp_257) * J.N(dt_256)) / J.N(J.Get(self, N.wl, ref S[635])))) % 1d));
Val p_258 = J.M(J.Get(self, N.wc, ref S[637]), N.getPointAt, ref S[638], J.Get(self, N.wu, ref S[639]));
Val t_259 = J.M(J.Get(self, N.wc, ref S[640]), N.getTangentAt, ref S[641], J.Get(self, N.wu, ref S[642]));
_ = J.Set(self, N.wyaw, ref S[645], Lib.Atan2(J.Xn(t_259, ref S[643]), J.Zn(t_259, ref S[644])));
_ = J.Set(p_258, N.y, ref S[651], (((J.Yn(M_world.REED_119, ref S[646]) - 2.5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[647])) * 0.5d)) * 0.35d)) + ((J.Gn(self, N.blowT, ref S[649]) > 0d) ? (Lib.Sin((J.Gn(self, N.blowT, ref S[650]) * 9d)) * 0.25d) : 0d)));
_ = J.M(J.Get(self, N.wp, ref S[652]), N.copy, ref S[653], p_258);
_ = J.M(J.Get(J.Get(self, N.wh, ref S[654]), N.position, ref S[655]), N.copy, ref S[656], p_258);
_ = J.M(J.Get(J.Get(self, N.wh, ref S[657]), N.rotation, ref S[658]), N.set, ref S[659], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[660])) * 0.5d) + 1d)) * 0.02d), J.Get(self, N.wyaw, ref S[661]), 0d);
_ = J.M(J.Get(self, N.hole, ref S[662]), N.set, ref S[663], (J.Xn(p_258, ref S[664]) + (J.Xn(t_259, ref S[665]) * 7.5d)), 0d, (J.Zn(p_258, ref S[666]) + (J.Zn(t_259, ref S[667]) * 7.5d)));
_ = J.Set(J.Get(self, N.hole, ref S[674]), N.y, ref S[675], J.Add(J.M(self, N.back, ref S[669], J.X(J.Get(self, N.hole, ref S[670]), ref S[671]), J.Z(J.Get(self, N.hole, ref S[672]), ref S[673])), (Val)(0.2d)));
return default(Val);
}
public static Val LowSea_43_eelShape(Val self) { Val g_260 = J.Set(self, N.eg, ref S[676], (Val)new Three.Group());
Val m_261 = J.Set(self, N.em, ref S[677], M_entities.gloomMat_58(default(Val)));
Val h_262 = J.Set(self, N.eh, ref S[678], (Val)new Three.Group());
Val hd_263 = (Val)new Three.Mesh(M_entities.sootGeo_59(1.7d, J.A(J.A(1.57d, 0.5d, 1.1d, 0.5d), J.A(1.2d, 0.95d, 0.8d, 0.4d), J.A(1.95d, 0.95d, 0.8d, 0.4d)), 0.7d), m_261);
_ = J.M(J.Get(hd_263, N.scale, ref S[679]), N.set, ref S[680], 0.9d, 0.8d, 1.35d);
_ = J.M(h_262, N.add, ref S[681], hd_263);
Val eye_264 = (Val)new Three.MeshBasicMaterial(J.O(L7, 15269856d));
{ Arr t40 = (kept175 ??= J.It(J.A((-1d), 1d))); for (int it40 = 0; it40 < t40.n; it40++) { Val e_266 = t40.a[it40];
{ Val q_267 = (Val)new Three.Mesh(M_entities.sulkEye_60(0.4d, e_266, 0.25d, 0.45d), eye_264);
_ = J.M(J.Get(q_267, N.position, ref S[682]), N.set, ref S[683], (J.N(e_266) * 0.72d), 0.5d, 1.75d);
_ = J.Set(J.Get(q_267, N.rotation, ref S[685]), N.y, ref S[686], (J.N(e_266) * 0.35d));
_ = J.M(h_262, N.add, ref S[687], q_267);
} } }
_ = J.M(g_260, N.add, ref S[688], h_262);
Val sg_265 = M_entities.sootGeo_59(1.25d, J.A(J.A(1.57d, 0.05d, 1d, 0.45d)), 0.9d);
_ = J.Set(self, N.seg, ref S[689], J.A());
{ double i_268 = 0d;
for (; (i_268 < EEL_N_42); i_268++) { { Val q_269 = (Val)new Three.Mesh(sg_265, m_261);
double k_270 = Lib.Min(1d, (1.12d - (Math.Pow((i_268 / EEL_N_42), 1.6d) * 0.85d)));
_ = J.M(J.Get(q_269, N.scale, ref S[690]), N.set, ref S[691], k_270, k_270, (k_270 * 1.25d));
_ = J.Set(q_269, N.castShadow, ref S[692], true);
_ = J.M(g_260, N.add, ref S[693], q_269);
_ = J.M(J.Get(self, N.seg, ref S[694]), N.push, ref S[695], q_269);
} } }
_ = J.Set(J.Get(g_260, N.userData, ref S[697]), N.level, ref S[698], "reed");
_ = J.Set(g_260, N.visible, ref S[699], false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[700]), N.scene, ref S[701]), N.add, ref S[702], g_260);
_ = J.Set(self, N.eel, ref S[709], J.O(L19, on_34((Val)((J.Xn(J.Get(M_world.REED_119, N.lamp, ref S[703]), ref S[704]) - 34d)), (Val)((J.Zn(J.Get(M_world.REED_119, N.lamp, ref S[705]), ref S[706]) + 10d))), 0d, (J.T(J.Get(J.Get(self, N.S, ref S[707]), N.eel, ref S[708])) ? "gone" : "sleep"), 0d, 12d, J.A(), 0d));
{ double i_271 = 0d;
for (; (i_271 < ((EEL_N_42 * 4d) + 8d)); i_271++) { { _ = J.M(J.Get(J.Get(self, N.eel, ref S[710]), N.trail, ref S[711]), N.push, ref S[712], J.M(J.Get(J.Get(self, N.eel, ref S[713]), N.pos, ref S[714]), N.clone, ref S[715]));
} } }
return default(Val);
}
public static Val LowSea_43_at(Val self, Val who_272) { return (J.Eq(who_272, (Val)("letter")) ? J.Get(J.Get(J.Get(self, N.a, ref S[716]), N.hesper, ref S[717]), N.pos, ref S[718]) : (J.NN(out Val t43, J.GetK(J.Get(self, N.a, ref S[719]), who_272)) ? J.Get(t43, N.pos, ref S[720]) : default(Val)));
}
public static Val LowSea_43_named(Val self, Val who_273) { return J.GetK(NAMES_35, who_273);
}
public static Val LowSea_43_call(Val self, Val who_274, Val l_275, Val p51_2) { Val secs_276 = J.Def(p51_2) ? p51_2 : (Val)(4.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[721]), N.ui, ref S[722]), N.call, ref S[723], (J.T(out Val t44, (J.NN(out Val t45, J.GetK(NAMES_35, who_274)) ? J.At(J.M(t45, N.split, ref S[724], ","), 0d) : default(Val))) ? t44 : who_274), l_275, secs_276);
return default(Val);
}
public static Val LowSea_43_once(Val self, Val k_277, Val who_278, Val l_279, Val secs_280) { if (J.T(J.GetK(J.Get(self, N.said, ref S[725]), k_277))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[727]), k_277, 1d);
_ = J.M(self, N.call, ref S[728], who_278, l_279, secs_280);
return default(Val);
}
public static Val LowSea_43_win(Val self, Val k_281, Val p_282) { _ = J.M(J.Get(J.Get(self, N.G, ref S[729]), N.missions, ref S[730]), N.win, ref S[731], "reed", k_281, p_282);
_ = J.M(J.Get(self, N.G, ref S[732]), N.save, ref S[733]);
return default(Val);
}
public static Val LowSea_43_lines(Val self, Val id_283) { Val n_285 = default(Val);
Val S_284 = J.Get(self, N.S, ref S[734]);
n_285 = J.SetK(J.Get(self, N.said, ref S[737]), ("n" + J.S(id_283)), J.Add((J.NN(out Val t48, J.GetK(J.Get(self, N.said, ref S[736]), ("n" + J.S(id_283)))) ? t48 : (Val)((-1d))), (Val)(1d)));
Val pick_286(Val l_287) => J.At(l_287, (J.N(n_285) % J.Len(l_287)));
if (!J.T(J.Get(S_284, N.open, ref S[738]))) { return J.GetK(J.O(L5, pick_286(J.A(J.A("We don't sail any more. Nobody made it a rule, but since the big lamp went out, everyone's been too scared.", "Four of our boats never came home. They're still out there, going round in circles, because they can't see the harbour in the dark.", "You can borrow the Dabchick, she's by the jetty. I've stopped tying her up. She only wriggles loose and goes out by herself."), J.A("Sail close to a lost boat with your light on, and it'll follow you. Then you can lead it back here to us."))), pick_286(J.A(J.A("I built every single one of these eleven boats, and all they do now is sit here tied to the dock."), J.A("The Dabchick can jump, you know. Hit a wave straight on, then jump right at the top. If Hesper asks, you didn't hear that from me!"))), pick_286(J.A(J.A("There are eleven boats in the harbour and four still missing. I count them every day, just in case that's changed."), J.A("One of the missing boats only has a goat on it. It still counts.")))), id_283);
}
if (!J.T(J.Get(S_284, N.eel, ref S[739]))) { return J.GetK(J.O(L5, pick_286(J.A(J.A("The Far Lamp's up on that big rock. There are stairs on the side.", "There's a giant eel asleep at the bottom, and that's what put the lamp out. It hates bright light, so it'll wake up angry when you light the lamp."), J.A("I keep thinking about Juniper. She walked off into the dark with no light and terrible boots, and I just let her go."))), (J.T(J.Get(S_284, N.race, ref S[740])) ? pick_286(J.A(J.A("All right, you won. Shall we say best of three? Best of five?", "race"), J.A("I've put a feather on my mast. It doesn't do anything, but I feel faster.", "race"))) : J.A("It's two laps around the buoys. You can jump over the planks, or duck under them if you're as clever as me.", "The loser has to paint the winner's boat. Deal?", "race")), pick_286(J.A(J.A("Every boat's home! I've been counting them for so long that I don't know what to do with myself now."), J.A("That's Humble. She's older than the harbour, and she lets me sit on her. If you climb on and pour some water down her blowhole, you'll go flying!")))), id_283);
}
return J.GetK(J.O(L5, pick_286(J.A(J.A("That lamp burned for nine whole nights on one little ember. Imagine how long it'll last now!"), J.A("Five boats came in this morning that I'd never seen before. They saw the light from miles away! I've run out of rope to tie them up with."))), pick_286(J.A(J.A("Careful, the paint's still wet. It looks good, though!", "race"), J.A("You hit a sea monster with my boat. I'm not even angry. That was amazing.", "race"))), pick_286(J.A(J.A("I've started counting giant eels instead. There aren't any. It's a very easy job."), J.A("The goat wants to go sailing again.")))), id_283);
}
public static Val LowSea_43_talk(Val self, Val id_288) { Val race_290 = default(Val);
Val l_289 = J.M(self, N.lines, ref S[741], id_288);
race_290 = J.M(l_289, N.includes, ref S[742], "race");
_ = J.M(J.Get(J.Get(self, N.G, ref S[743]), N.ui, ref S[744]), N.say, ref S[745], J.GetK(NAMES_35, id_288), J.M(l_289, N.filter, ref S[746], J.F1((_57, q_291) => (Val)(!J.Eq(q_291, (Val)("race"))))), J.F0((_58) => { if (J.T(race_290)) { _ = J.M(self, N.startRace, ref S[747]);
}
return default(Val);
}));
return default(Val);
}
public static Val LowSea_43_interact(Val self, Val p_292) { Val G_293 = J.Get(self, N.G, ref S[748]);
if (((!J.Eq(J.Get(G_293, N.level, ref S[749]), (Val)("reed")) || J.T(J.Get(self, N.race, ref S[750]))) || J.T(J.Get(G_293, N.hang, ref S[751])))) { return Val.Null;
}
Val b_294 = J.M(J.Get(self, N.boat, ref S[752]), N.interact, ref S[753], p_292);
if (J.T(b_294)) { return b_294;
}
{ Arr t49 = J.Walk(J.Get(self, N.a, ref S[754])); for (int it49 = 0; it49 < t49.n; it49++) { string id_295 = J.S(t49.a[it49]);
{ if ((J.N(J.M(p_292, N.distanceTo, ref S[758], J.Get(J.GetK(J.Get(self, N.a, ref S[759]), id_295), N.pos, ref S[760]))) < 3.2d)) { return J.O(L20, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.GetK(NAMES_35, id_295), N.split, ref S[761], ","), 0d))), J.F0((_60) => J.M(self, N.talk, ref S[762], id_295)));
}
} } }
return Val.Null;
}
public static Val LowSea_43_boats(Val self, Val dt_296) { Val G_297 = J.Get(self, N.G, ref S[763]);
Val B_298 = J.Get(self, N.boat, ref S[764]);
Val E_299 = J.Get(self, N.eel, ref S[765]);
{ Arr t50 = J.It(J.Get(self, N.lost, ref S[766])); for (int it50 = 0; it50 < t50.n; it50++) { Val b_300 = t50.a[it50];
{ _ = J.M(J.Get(J.Get(J.Get(b_300, N.sh, ref S[767]), N.glow, ref S[768]), N.scale, ref S[769]), N.setScalar, ref S[770], (J.Eq(J.Get(b_300, N.state, ref S[771]), (Val)("adrift")) ? 0.01d : 1.4d));
double y0_301 = J.Yn(J.Get(b_300, N.pos, ref S[772]), ref S[773]);
if (J.Eq(J.Get(b_300, N.state, ref S[774]), (Val)("adrift"))) { double a_303 = ((J.N(J.Get(self, N.t, ref S[775])) * 0.16d) + (J.N(J.Get(b_300, N.i, ref S[776])) * 2d));
_ = J.Set(J.Tmp(out Val t51, J.Get(b_300, N.pos, ref S[777])), N.x, ref S[783], (J.Xn(t51, ref S[778]) + ((((J.Xn(M_world.REED_119, ref S[779]) + J.Xn(b_300, ref S[780])) + (Lib.Sin(a_303) * 5d)) - J.Xn(J.Get(b_300, N.pos, ref S[781]), ref S[782])) * Lib.Min(1d, (J.N(dt_296) * 0.6d)))));
_ = J.Set(J.Tmp(out Val t52, J.Get(b_300, N.pos, ref S[784])), N.z, ref S[790], (J.Zn(t52, ref S[785]) + ((((J.Zn(M_world.REED_119, ref S[786]) + J.Zn(b_300, ref S[787])) + (Lib.Cos(a_303) * 5d)) - J.Zn(J.Get(b_300, N.pos, ref S[788]), ref S[789])) * Lib.Min(1d, (J.N(dt_296) * 0.6d)))));
_ = J.Set(b_300, N.yaw, ref S[793], (J.Gn(b_300, N.yaw, ref S[791]) + (wrap_31(((a_303 + (Math.PI / 2d)) - J.Gn(b_300, N.yaw, ref S[792]))) * Lib.Min(1d, J.N(dt_296)))));
if ((((J.T(J.Get(B_298, N.on, ref S[794])) && !J.T(J.Get(self, N.race, ref S[795]))) && !J.T(J.Get(b_300, N.shy, ref S[796]))) && (Lib.Hypot((J.Xn(J.Get(b_300, N.pos, ref S[805]), ref S[806]) - J.Xn(J.Get(B_298, N.pos, ref S[807]), ref S[808])), (J.Zn(J.Get(b_300, N.pos, ref S[809]), ref S[810]) - J.Zn(J.Get(B_298, N.pos, ref S[811]), ref S[812]))) < 11d))) { _ = J.Set(b_300, N.state, ref S[813], "tow");
_ = J.M(J.Get(self, N.chain, ref S[814]), N.push, ref S[815], b_300);
_ = M_audio.bell_26((Val)((J.Len(J.Get(self, N.chain, ref S[816])) * 4d)), 0.7d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(J.M(v_28, N.copy, ref S[817], J.Get(b_300, N.pos, ref S[818])), N.setY, ref S[819], (J.Yn(J.Get(b_300, N.pos, ref S[820]), ref S[821]) + 2d)), J.O(L21, 30d, 16765056d, 5d, 0.9d, 0.5d));
_ = J.M(self, N.call, ref S[822], J.Get(b_300, N.who, ref S[823]), J.Get(b_300, N.see, ref S[824]), 5d);
if (J.Eq(J.Get(E_299, N.mode, ref S[825]), (Val)("sleep"))) { _ = J.Set(E_299, N.mode, ref S[826], "hunt");
_ = J.Set(E_299, N.t, ref S[827], (-7d));
}
}
_ = J.Set(b_300, N.shy, ref S[829], Lib.Max(0d, (J.N((J.T(out Val t53, J.Get(b_300, N.shy, ref S[828])) ? t53 : (Val)(0d))) - J.N(dt_296))));
} else if (J.Eq(J.Get(b_300, N.state, ref S[830]), (Val)("tow"))) { double k_304 = J.N(J.M(J.Get(self, N.chain, ref S[831]), N.indexOf, ref S[832], b_300));
Val L_305 = (J.T(k_304) ? J.At(J.Get(self, N.chain, ref S[833]), (k_304 - 1d)) : B_298);
double dx_306 = (J.Xn(J.Get(L_305, N.pos, ref S[834]), ref S[835]) - J.Xn(J.Get(b_300, N.pos, ref S[836]), ref S[837]));
double dz_307 = (J.Zn(J.Get(L_305, N.pos, ref S[838]), ref S[839]) - J.Zn(J.Get(b_300, N.pos, ref S[840]), ref S[841]));
double d_308 = (J.T(out double t54, Lib.Hypot(dx_306, dz_307)) ? t54 : 1d);
_ = J.Set(b_300, N.yaw, ref S[844], (J.Gn(b_300, N.yaw, ref S[842]) + (wrap_31((Lib.Atan2(dx_306, dz_307) - J.Gn(b_300, N.yaw, ref S[843]))) * Lib.Min(1d, (J.N(dt_296) * 5d)))));
if ((d_308 > 6.4d)) { double m_309 = Lib.Min((d_308 - 6.4d), (30d * J.N(dt_296)));
_ = J.Set(J.Tmp(out Val t55, J.Get(b_300, N.pos, ref S[845])), N.x, ref S[847], (J.Xn(t55, ref S[846]) + ((dx_306 / d_308) * m_309)));
_ = J.Set(J.Tmp(out Val t56, J.Get(b_300, N.pos, ref S[848])), N.z, ref S[850], (J.Zn(t56, ref S[849]) + ((dz_307 / d_308) * m_309)));
}
if ((Lib.Hypot(((J.Xn(J.Get(b_300, N.pos, ref S[859]), ref S[860]) - J.Xn(M_world.REED_119, ref S[861])) - J.Xn(DOCK_38, ref S[862])), ((J.Zn(J.Get(b_300, N.pos, ref S[863]), ref S[864]) - J.Zn(M_world.REED_119, ref S[865])) - J.Zn(DOCK_38, ref S[866]))) < 24d)) { _ = J.Set(b_300, N.state, ref S[867], "in");
_ = J.Set(self, N.chain, ref S[870], J.M(J.Get(self, N.chain, ref S[868]), N.filter, ref S[869], J.F1((_62, q_310) => (Val)(!J.Eq(q_310, b_300)))));
_ = J.M(self, N.arrive, ref S[871], b_300);
}
} else if (J.Eq(J.Get(b_300, N.state, ref S[872]), (Val)("in"))) { double dx_311 = (J.Xn(J.Get(b_300, N.berth, ref S[873]), ref S[874]) - J.Xn(J.Get(b_300, N.pos, ref S[875]), ref S[876]));
double dz_312 = (J.Zn(J.Get(b_300, N.berth, ref S[877]), ref S[878]) - J.Zn(J.Get(b_300, N.pos, ref S[879]), ref S[880]));
double d_313 = Lib.Hypot(dx_311, dz_312);
if ((d_313 > 0.4d)) { double m_314 = Lib.Min(d_313, (J.N(dt_296) * 7d));
_ = J.Set(J.Tmp(out Val t57, J.Get(b_300, N.pos, ref S[881])), N.x, ref S[883], (J.Xn(t57, ref S[882]) + ((dx_311 / d_313) * m_314)));
_ = J.Set(J.Tmp(out Val t58, J.Get(b_300, N.pos, ref S[884])), N.z, ref S[886], (J.Zn(t58, ref S[885]) + ((dz_312 / d_313) * m_314)));
_ = J.Set(b_300, N.yaw, ref S[890], (J.Gn(b_300, N.yaw, ref S[887]) + (wrap_31((J.N(((d_313 > 3d) ? (Val)(Lib.Atan2(dx_311, dz_312)) : J.At(J.GetK(BERTH_37, J.Get(b_300, N.i, ref S[888])), 2d))) - J.Gn(b_300, N.yaw, ref S[889]))) * Lib.Min(1d, (J.N(dt_296) * 3d)))));
} else { _ = J.Set(b_300, N.state, ref S[891], "home");
}
} else if (((J.T(J.Get(J.Get(self, N.S, ref S[892]), N.open, ref S[893])) && !J.T(J.Get(self, N.race, ref S[894]))) && (J.N(J.Get(b_300, N.i, ref S[896])) < 3d))) { _ = J.Set(b_300, N.u, ref S[899], J.Add(J.Get(b_300, N.u, ref S[897]), (Val)(((J.N(dt_296) * 5.5d) / J.Gn(self, N.len, ref S[898])))));
Val q_315 = J.M(self, N.on, ref S[900], J.Get(b_300, N.u, ref S[901]), (J.T((J.N(J.Get(b_300, N.i, ref S[902])) % 2d)) ? 11d : (-11d)));
if (J.T(J.Get(b_300, N.@out, ref S[903]))) { _ = J.Set(J.Tmp(out Val t59, J.Get(b_300, N.pos, ref S[904])), N.x, ref S[909], (J.Xn(t59, ref S[905]) + ((J.Xn(q_315, ref S[906]) - J.Xn(J.Get(b_300, N.pos, ref S[907]), ref S[908])) * Lib.Min(1d, J.N(dt_296)))));
_ = J.Set(J.Tmp(out Val t60, J.Get(b_300, N.pos, ref S[910])), N.z, ref S[915], (J.Zn(t60, ref S[911]) + ((J.Zn(q_315, ref S[912]) - J.Zn(J.Get(b_300, N.pos, ref S[913]), ref S[914])) * Lib.Min(1d, J.N(dt_296)))));
_ = J.Set(b_300, N.yaw, ref S[920], (J.Gn(b_300, N.yaw, ref S[916]) + (wrap_31((J.N(J.M(self, N.yawAt, ref S[917], J.Get(b_300, N.u, ref S[918]))) - J.Gn(b_300, N.yaw, ref S[919]))) * Lib.Min(1d, (J.N(dt_296) * 2d)))));
} else if ((Lib.Hypot((J.Xn(q_315, ref S[927]) - J.Xn(J.Get(b_300, N.pos, ref S[928]), ref S[929])), (J.Zn(q_315, ref S[930]) - J.Zn(J.Get(b_300, N.pos, ref S[931]), ref S[932]))) < 40d)) { _ = J.Set(b_300, N.@out, ref S[933], true);
}

}



Val y_302 = J.M(J.Get(self, N.sea, ref S[934]), N.surf, ref S[935], J.X(J.Get(b_300, N.pos, ref S[936]), ref S[937]), J.Z(J.Get(b_300, N.pos, ref S[938]), ref S[939]));
_ = J.Set(J.Get(b_300, N.pos, ref S[945]), N.y, ref S[946], ((J.Eq(J.Get(b_300, N.state, ref S[941]), (Val)("tow")) && (y0_301 > J.N(J.Add(y_302, (Val)(0.05d))))) ? (Val)(Lib.Max(J.N(y_302), (y0_301 + (J.Set(b_300, N.vy, ref S[943], (J.N((J.T(out Val t62, J.Get(b_300, N.vy, ref S[942])) ? t62 : (Val)(0d))) - (20d * J.N(dt_296)))) * J.N(dt_296))))) : J.Last((Val)(J.Set(b_300, N.vy, ref S[944], Lib.Min(9d, Lib.Max(0d, ((J.N(y_302) - y0_301) / Lib.Max(J.N(dt_296), 0.001d)))))), y_302)));
_ = M_boat.settle_23(J.Get(self, N.sea, ref S[947]), J.Get(b_300, N.sh, ref S[948]), J.Get(b_300, N.pos, ref S[949]), J.Gn(b_300, N.yaw, ref S[950]), dt_296, default(Val), 0d);
_ = J.M(J.Get(b_300, N.sh, ref S[951]), N.belly, ref S[952], ((J.Eq(J.Get(b_300, N.state, ref S[953]), (Val)("tow")) || J.T(J.Get(b_300, N.@out, ref S[954]))) ? 0.55d : 0.12d));
} } }
if ((J.T(J.Len(J.Get(self, N.chain, ref S[955]))) && !J.T(J.Get(B_298, N.on, ref S[956])))) { _ = J.Set(self, N.towT, ref S[958], J.Add((J.T(out Val t63, J.Get(self, N.towT, ref S[957])) ? t63 : (Val)(0d)), dt_296));
if ((J.N(J.Get(self, N.towT, ref S[960])) > 14d)) { { Arr t64 = J.It(J.Get(self, N.chain, ref S[961])); for (int it64 = 0; it64 < t64.n; it64++) { Val b_316 = t64.a[it64];
{ _ = J.Set(b_316, N.state, ref S[962], "adrift");
} } }
_ = J.Set(self, N.chain, ref S[963], J.A());
}
} else { _ = J.Set(self, N.towT, ref S[964], 0d);
}
return default(Val);
}
public static Val LowSea_43_arrive(Val self, Val b_317) { Val G_318 = J.Get(self, N.G, ref S[965]);
Val S_319 = J.Get(self, N.S, ref S[966]);
_ = J.SetK(J.Get(S_319, N.home, ref S[969]), J.Get(b_317, N.i, ref S[968]), 1d);
Val n_320 = J.M(J.Get(S_319, N.home, ref S[970]), N.reduce, ref S[971], J.F2((_64, a_321, c_322) => J.Add(a_321, c_322)), 0d);
_ = J.Set(J.Get(self, N.hl, ref S[973]), N.r, ref S[974], (13d + (J.N(n_320) * 7d)));
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_audio.bell_26(J.At(J.A(0d, 4d, 7d, 12d), (J.N(n_320) - 1d)), 0.8d);
_ = M_fx.burst_22(J.M(J.M(v_28, N.copy, ref S[975], J.Get(b_317, N.pos, ref S[976])), N.setY, ref S[977], (J.Yn(J.Get(b_317, N.pos, ref S[978]), ref S[979]) + 3d)), J.O(L22, 50d, 16765056d, 8d, 1.1d, 0.6d, 4d));
_ = J.M(self, N.call, ref S[980], J.Get(b_317, N.who, ref S[981]), J.Get(b_317, N.home, ref S[982]), 4.5d);
_ = J.M(J.Get(G_318, N.ui, ref S[983]), N.objective, ref S[984], string.Concat("Boats home &nbsp; ", J.S(n_320), " / 4"), 5d);
{ Arr t67 = J.Walk(J.Get(self, N.a, ref S[985])); for (int it67 = 0; it67 < t67.n; it67++) { string id_323 = J.S(t67.a[it67]);
{ _ = J.M(J.GetK(J.Get(self, N.a, ref S[986]), id_323), N.play, ref S[987], "Cheer", true);
} } }
_ = J.M(G_318, N.save, ref S[988]);
if (J.Eq(n_320, (Val)(4d))) { _ = J.Set(self, N.openT, ref S[989], 3d);
}
return default(Val);
}
public static Val LowSea_43_open(Val self) { Val G_324 = default(Val);
G_324 = J.Get(self, N.G, ref S[990]);
_ = J.Set(J.Get(self, N.S, ref S[992]), N.open, ref S[993], 1d);
_ = J.Set(J.Get(self, N.heart, ref S[995]), N.awake, ref S[996], true);
_ = J.Set(self, N.chain, ref S[997], J.A());
if (J.T(J.M(J.A("hunt", "dive", "flinch"), N.includes, ref S[998], J.Get(J.Get(self, N.eel, ref S[999]), N.mode, ref S[1000])))) { _ = J.Set(J.Get(self, N.eel, ref S[1002]), N.mode, ref S[1003], "sleep");
}
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(G_324, N.shake, ref S[1004], 0.3d);
_ = J.M(G_324, N.save, ref S[1005]);
if (J.T(J.Get(J.Get(self, N.boat, ref S[1006]), N.on, ref S[1007]))) { _ = J.M(J.Get(self, N.boat, ref S[1008]), N.leave, ref S[1009], false);
_ = J.M(J.Get(G_324, N.player, ref S[1010]), N.teleport, ref S[1011], at_33((Val)((-96d)), (Val)(6d), 0.3d), (-1.6d));
}
_ = J.M(J.Get(G_324, N.story, ref S[1012]), N.scene, ref S[1013], J.A(J.A("hesper", "That's one, two, three, and the goat.", "Linnet, would you say it out loud for me, please? I can't see very well at the moment."), J.A("linnet", "All the boats are home, Hesper. There's nobody left out there."), J.A("hesper", "When the Far Lamp went out, nineteen of our boats were still at sea.", "Then a young woman called Juniper turned up, carrying one little ember in a jar. She was seasick the whole way out there, but she climbed up and put it in the lamp.", "It burned for nine nights, and fifteen of our boats followed it home."), J.A("cobb", "I told her she'd need that ember herself. She just looked at me and said, \"What for?\""), J.A("hesper", "Then she carried on west in the dark, with no light at all. I should've stopped her. I was too busy counting boats.")), J.F0((_66) => { _ = J.M(J.Get(G_324, N.ui, ref S[1014]), N.banner, ref S[1015], "the boats are in", "The Lantern Sea", "Four boats, and one very happy goat");
_ = J.M(self, N.win, ref S[1016], "boats", at_33((Val)((-92d)), (Val)(8d), 0d));
return default(Val);
}));
return default(Val);
}
public static Val LowSea_43_startRace(Val self) { Val G_325 = default(Val);
G_325 = J.Get(self, N.G, ref S[1017]);
Val B_326 = J.Get(self, N.boat, ref S[1018]);
_ = J.Set(self, N.chain, ref S[1019], J.A());
_ = J.M(J.Get(G_325, N.ui, ref S[1020]), N.fadeTo, ref S[1021], 1d, 0.4d);
if (!J.T(J.Get(self, N.riv, ref S[1022]))) { _ = J.Set(self, N.riv, ref S[1033], J.M(J.A(J.A("cobb", 1d, (-4.4d), 13150328d, 14178362d), J.A("linnet", 0.955d, 4.4d, 15243952d, 15777856d), J.A("hesper", 0.925d, (-1.6d), 4872826d, 10141912d)), N.map, ref S[1023], J.F1((_68, p68_0) => { Val id_328 = J.At(p68_0, 0d);
Val k_329 = J.At(p68_0, 1d);
Val side_330 = J.At(p68_0, 2d);
Val hull_331 = J.At(p68_0, 3d);
Val stripe_332 = J.At(p68_0, 4d);
Val sh_333 = M_boat.boatShape_22(J.O(L23, hull_331, stripe_332));
_ = J.Set(J.Get(J.Get(sh_333, N.g, ref S[1026]), N.userData, ref S[1027]), N.level, ref S[1028], "reed");
_ = J.M(J.Get(G_325, N.scene, ref S[1029]), N.add, ref S[1030], J.Get(sh_333, N.g, ref S[1031]));
_ = M_levels.placeNew_13(J.Get(sh_333, N.g, ref S[1032]));
return J.O(L24, id_328, k_329, side_330, sh_333, (Val)new Three.Vector3(), 0d, 0d);
})));
}
Val a_327 = J.M(self, N.on, ref S[1034], 0.985d, 1.5d);
_ = J.M(J.Get(B_326, N.pos, ref S[1035]), N.copy, ref S[1036], a_327);
_ = J.Set(B_326, N.ly, ref S[1037], default(Val));
_ = J.Set(B_326, N.yaw, ref S[1039], J.M(self, N.yawAt, ref S[1038], 0.985d));
_ = J.Set(B_326, N.sp, ref S[1040], 0d);
_ = J.Set(B_326, N.puff, ref S[1041], 0d);
_ = J.M(J.Get(G_325, N.player, ref S[1042]), N.teleport, ref S[1043], J.M(J.M(v_28, N.copy, ref S[1044], a_327), N.setY, ref S[1045], (J.Yn(a_327, ref S[1046]) + 1d)), J.Get(B_326, N.yaw, ref S[1047]));
if (!J.T(J.Get(B_326, N.on, ref S[1048]))) { _ = J.M(B_326, N.board, ref S[1049]);
}
_ = J.Set(B_326, N.seat, ref S[1050], Val.Null);
_ = J.Set(B_326, N.locked, ref S[1051], true);
if (J.NN(out Val t72, J.Get(G_325, N.snapCamera, ref S[1052]))) { _ = J.CS(t72, G_325); }
_ = J.Set(J.Get(Lib.g_window, N.__cam, ref S[1055]), N.yaw, ref S[1056], (J.Gn(B_326, N.yaw, ref S[1054]) + Math.PI));
_ = J.Set(self, N.race, ref S[1057], J.O(L25, (-3.6d), 0d, Val.Null, 0d));
{ Arr t74 = J.It(J.Get(self, N.riv, ref S[1058])); for (int it74 = 0; it74 < t74.n; it74++) { Val r_334 = t74.a[it74];
{ _ = J.Set(r_334, N.u, ref S[1060], (J.Eq(J.Get(r_334, N.id, ref S[1059]), (Val)("hesper")) ? (-0.036d) : (-0.015d)));
_ = J.Set(J.Get(J.Get(r_334, N.sh, ref S[1063]), N.g, ref S[1064]), N.visible, ref S[1065], true);
Val A_335 = J.GetK(J.Get(self, N.a, ref S[1066]), J.Get(r_334, N.id, ref S[1067]));
if (J.T(J.Get(A_335, N.col, ref S[1068]))) { _ = J.M(M_world.colliders_153, N.splice, ref S[1069], J.M(M_world.colliders_153, N.indexOf, ref S[1070], J.Get(A_335, N.col, ref S[1071])), 1d);
_ = J.Set(A_335, N.col, ref S[1072], Val.Null);
}
_ = J.Set(A_335, N.watch, ref S[1073], false);
_ = J.M(A_335, N.play, ref S[1074], "Idle");
_ = J.M(J.Get(r_334, N.pos, ref S[1075]), N.copy, ref S[1076], J.M(self, N.on, ref S[1077], J.Get(r_334, N.u, ref S[1078]), J.Get(r_334, N.side, ref S[1079])));
_ = J.Set(J.Get(r_334, N.pos, ref S[1082]), N.y, ref S[1083], J.Y(M_world.REED_119, ref S[1081]));
} } }
_ = J.M(J.Get(G_325, N.ui, ref S[1084]), N.fadeTo, ref S[1085], 0d, 0.5d);
return default(Val);
}
public static Val LowSea_43_raceStep(Val self, Val dt_336) { Val R_338 = default(Val);
Val G_337 = J.Get(self, N.G, ref S[1086]);
R_338 = J.Get(self, N.race, ref S[1087]);
Val B_339 = J.Get(self, N.boat, ref S[1088]);
Val was_340 = J.Get(R_338, N.t, ref S[1089]);
_ = J.Set(R_338, N.t, ref S[1091], J.Add(J.Get(R_338, N.t, ref S[1090]), dt_336));
{ Arr t77 = (kept176 ??= J.It(J.A(3d, 2d, 1d))); for (int it77 = 0; it77 < t77.n; it77++) { Val k_348 = t77.a[it77];
{ if (((J.N(was_340) < (-J.N(k_348))) && (J.N(J.Get(R_338, N.t, ref S[1093])) >= (-J.N(k_348))))) { _ = J.M(J.Get(G_337, N.ui, ref S[1094]), N.objective, ref S[1095], Lib.String(k_348), 0.9d);
_ = M_audio.bell_26((Val)((-5d)), 0.6d);
}
} } }
if (((J.N(was_340) < 0d) && (J.N(J.Get(R_338, N.t, ref S[1097])) >= 0d))) { _ = J.M(J.Get(G_337, N.ui, ref S[1098]), N.objective, ref S[1099], "Go!", 1.4d);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.Set(B_339, N.locked, ref S[1100], false);
}
if ((!J.T(J.Get(B_339, N.on, ref S[1101])) && (J.N(J.Get(R_338, N.t, ref S[1103])) > 0d))) { if ((J.N(J.Set(R_338, N.@out, ref S[1107], J.Add(J.Get(R_338, N.@out, ref S[1106]), dt_336))) > 9d)) { return J.M(self, N.endRace, ref S[1108], 0d);
}
} else { _ = J.Set(R_338, N.@out, ref S[1109], 0d);
}
double best_341 = 0d;
double bd_342 = 1000000000d;
double n_343 = J.Len(J.Get(self, N.pts, ref S[1110]));
{ double i_349 = 0d;
for (; (i_349 < n_343); i_349++) { { Val q_350 = J.At(J.Get(self, N.pts, ref S[1111]), i_349);
double d_351 = (Math.Pow((J.Xn(q_350, ref S[1112]) - J.Xn(J.Get(B_339, N.pos, ref S[1113]), ref S[1114])), 2d) + Math.Pow((J.Zn(q_350, ref S[1115]) - J.Zn(J.Get(B_339, N.pos, ref S[1116]), ref S[1117])), 2d));
if ((d_351 < bd_342)) { _ = (bd_342 = d_351);
_ = (best_341 = i_349);
}
} } }
double u_344 = (best_341 / n_343);
if (J.Eq(J.Get(R_338, N.last, ref S[1118]), Val.Null)) { _ = J.Set(R_338, N.last, ref S[1119], u_344);
_ = J.Set(R_338, N.prog, ref S[1120], ((u_344 > 0.5d) ? (u_344 - 1d) : u_344));
}
double du_345 = ((((u_344 - J.N(J.Get(R_338, N.last, ref S[1121]))) + 1.5d) % 1d) - 0.5d);
if (((Math.Abs(du_345) < 0.09d) && (bd_342 < 400d))) { _ = J.Set(R_338, N.prog, ref S[1123], (J.Gn(R_338, N.prog, ref S[1122]) + du_345));
_ = J.Set(R_338, N.last, ref S[1124], u_344);
} else if ((bd_342 > 700d)) { _ = J.M(J.Get(G_337, N.ui, ref S[1125]), N.hint, ref S[1126], "You've missed the course! The buoys are back that way!", 1.5d);
}

double place_346 = 1d;
{ Arr t78 = J.It(J.Get(self, N.riv, ref S[1127])); for (int it78 = 0; it78 < t78.n; it78++) { Val r_352 = t78.a[it78];
{ if ((J.N(J.Get(R_338, N.t, ref S[1129])) > 0d)) { double gap_357 = (J.Gn(R_338, N.prog, ref S[1130]) - J.N(J.Get(r_352, N.u, ref S[1131])));
double sp_358 = ((((17.6d + Lib.Max((-4.5d), Lib.Min(2.4d, (gap_357 * 28d)))) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1132])) * 0.8d)), J.Get(r_352, N.side, ref S[1133])))) * 1.4d)) * J.N(J.Get(r_352, N.k, ref S[1134]))) * Lib.Min(1d, (J.N(J.Get(R_338, N.t, ref S[1135])) / 1.8d)));
_ = J.Set(r_352, N.u, ref S[1138], J.Add(J.Get(r_352, N.u, ref S[1136]), (Val)(((sp_358 * J.N(dt_336)) / J.Gn(self, N.len, ref S[1137])))));
}
Val q_353 = J.M(self, N.on, ref S[1139], J.Get(r_352, N.u, ref S[1140]), J.Add(J.Get(r_352, N.side, ref S[1141]), (Val)((Lib.Sin(((J.N(J.Get(self, N.t, ref S[1142])) * 0.45d) + (J.N(J.Get(r_352, N.side, ref S[1143])) * 3d))) * 1.3d))));
_ = J.Set(J.Get(r_352, N.pos, ref S[1146]), N.x, ref S[1147], J.X(q_353, ref S[1145]));
_ = J.Set(J.Get(r_352, N.pos, ref S[1150]), N.z, ref S[1151], J.Z(q_353, ref S[1149]));
Val y_354 = J.M(J.Get(self, N.sea, ref S[1152]), N.surf, ref S[1153], J.X(q_353, ref S[1154]), J.Z(q_353, ref S[1155]));
double vs_355 = ((J.N(y_354) - J.N((J.NN(out Val t81, J.Get(r_352, N.ly, ref S[1156])) ? t81 : y_354))) / Lib.Max(J.N(dt_336), 0.001d));
_ = J.Set(r_352, N.ly, ref S[1157], y_354);
_ = J.Set(r_352, N.vy, ref S[1159], (J.N(J.Get(r_352, N.vy, ref S[1158])) - (GRV_44 * J.N(dt_336))));
_ = J.Set(J.Tmp(out Val t82, J.Get(r_352, N.pos, ref S[1160])), N.y, ref S[1163], (J.Yn(t82, ref S[1161]) + (J.N(J.Get(r_352, N.vy, ref S[1162])) * J.N(dt_336))));
if (((J.Yn(J.Get(r_352, N.pos, ref S[1166]), ref S[1167]) <= J.N(y_354)) || ((J.N(J.Get(r_352, N.vy, ref S[1169])) > (vs_355 - 0.8d)) && ((J.Yn(J.Get(r_352, N.pos, ref S[1172]), ref S[1173]) - J.N(y_354)) < 0.3d)))) { if ((J.N(J.Get(r_352, N.air, ref S[1175])) > 0.4d)) { _ = M_fx.burst_22(J.Get(r_352, N.pos, ref S[1176]), J.O(L22, 24d, 15006463d, 7d, 0.6d, 0.5d, 3d));
}
_ = J.Set(J.Get(r_352, N.pos, ref S[1178]), N.y, ref S[1179], y_354);
_ = J.Set(r_352, N.vy, ref S[1180], Lib.Max((-10d), Lib.Min(11d, vs_355)));
_ = J.Set(r_352, N.air, ref S[1181], 0d);
} else { _ = J.Set(r_352, N.air, ref S[1183], J.Add((J.T(out Val t84, J.Get(r_352, N.air, ref S[1182])) ? t84 : (Val)(0d)), dt_336));
}
_ = M_boat.settle_23(J.Get(self, N.sea, ref S[1184]), J.Get(r_352, N.sh, ref S[1185]), J.Get(r_352, N.pos, ref S[1186]), J.N(J.M(self, N.yawAt, ref S[1187], J.Get(r_352, N.u, ref S[1188]))), dt_336, default(Val), 0d);
_ = J.M(J.Get(r_352, N.sh, ref S[1189]), N.belly, ref S[1190], 0.95d);
Val A_356 = J.GetK(J.Get(self, N.a, ref S[1191]), J.Get(r_352, N.id, ref S[1192]));
_ = J.Set(J.Tmp(out Val t85, J.M(J.Get(A_356, N.pos, ref S[1193]), N.copy, ref S[1194], J.Get(r_352, N.pos, ref S[1195]))), N.y, ref S[1197], (J.Yn(t85, ref S[1196]) + 0.32d));
_ = J.Set(A_356, N.yaw, ref S[1200], J.M(self, N.yawAt, ref S[1198], J.Get(r_352, N.u, ref S[1199])));
if ((J.N(J.Get(r_352, N.u, ref S[1203])) > J.Gn(R_338, N.prog, ref S[1204]))) { place_346++;
}
} } }
double lap_347 = Lib.Max(1d, Lib.Min(LAPS_41, (Math.Floor(J.Gn(R_338, N.prog, ref S[1205])) + 1d)));
if ((J.N(J.Get(R_338, N.t, ref S[1207])) > 1.4d)) { _ = J.M(J.Get(G_337, N.ui, ref S[1208]), N.objective, ref S[1209], string.Concat(new string[] { J.S(J.At(J.A("", "1st", "2nd", "3rd", "4th"), place_346)), " &nbsp; lap ", J.S(lap_347), " / ", J.S(LAPS_41) }), 0.4d);
}
if (((J.T(J.Get(R_338, N.place, ref S[1210])) && (place_346 < J.N(J.Get(R_338, N.place, ref S[1212])))) && (J.N(J.Get(R_338, N.t, ref S[1214])) > 4d))) { _ = M_audio.sfx_20((Val)("chime"), 1d);
if ((Lib.Random() < 0.5d)) { _ = J.M(self, N.call, ref S[1215], (J.T(out Val t86, (J.NN(out Val t87, J.M(J.Get(self, N.riv, ref S[1216]), N.find, ref S[1217], J.F1((_70, r_359) => (Val)(((J.N(J.Get(r_359, N.u, ref S[1220])) < J.Gn(R_338, N.prog, ref S[1221])) && (J.N(J.Get(r_359, N.u, ref S[1224])) > (J.Gn(R_338, N.prog, ref S[1225]) - 0.03d))))))) ? J.Get(t87, N.id, ref S[1226]) : default(Val))) ? t86 : (Val)("cobb")), J.At(J.A("Hey! That was my wind!", "Watch the paint!", "She's not even trying, Cobb!"), Math.Floor((Lib.Random() * 3d))), 2.4d);
}
}
_ = J.Set(R_338, N.place, ref S[1227], place_346);
if ((J.Gn(R_338, N.prog, ref S[1229]) >= LAPS_41)) { _ = J.M(self, N.endRace, ref S[1230], place_346);
}
return default(Val);
}
public static Val LowSea_43_endRace(Val self, Val place_360) { Val G_361 = J.Get(self, N.G, ref S[1231]);
Val B_362 = J.Get(self, N.boat, ref S[1232]);
bool first_363 = !J.T(J.Get(J.Get(self, N.S, ref S[1233]), N.race, ref S[1234]));
_ = J.Set(self, N.race, ref S[1235], Val.Null);
_ = J.Set(B_362, N.locked, ref S[1236], false);
{ Arr t89 = J.It(J.Get(self, N.riv, ref S[1237])); for (int it89 = 0; it89 < t89.n; it89++) { Val r_364 = t89.a[it89];
{ _ = J.Set(J.Get(J.Get(r_364, N.sh, ref S[1240]), N.g, ref S[1241]), N.visible, ref S[1242], false);
_ = J.M(J.GetK(J.Get(self, N.a, ref S[1243]), J.Get(r_364, N.id, ref S[1244])), N.stand, ref S[1245], J.GetK(J.Get(self, N.spot, ref S[1246]), J.Get(r_364, N.id, ref S[1247])));
} } }
if (!J.T(place_360)) { _ = J.M(J.Get(G_361, N.ui, ref S[1248]), N.hint, ref S[1249], "Talk to Cobb if you want to race again.", 5d);
return default(Val);
}
if (J.Eq(place_360, (Val)(1d))) { _ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = J.Set(J.Get(self, N.S, ref S[1251]), N.race, ref S[1252], 1d);
_ = J.M(self, N.call, ref S[1253], "cobb", (first_363 ? "Beaten by a boat I built myself! I'm going to call that a win for me." : "You beat me again! It has to be the boat."), 6d);
if (first_363) { _ = J.M(self, N.win, ref S[1254], "race", J.M(v2_29, N.set, ref S[1255], (J.Xn(J.Get(B_362, N.pos, ref S[1256]), ref S[1257]) + (Lib.Sin(J.Gn(B_362, N.yaw, ref S[1258])) * 9d)), (J.Yn(J.Get(B_362, N.pos, ref S[1259]), ref S[1260]) + 1.6d), (J.Zn(J.Get(B_362, N.pos, ref S[1261]), ref S[1262]) + (Lib.Cos(J.Gn(B_362, N.yaw, ref S[1263])) * 9d))));
}
} else { _ = M_audio.sfx_20((Val)("fall"), 1d);
_ = J.M(self, N.call, ref S[1264], (J.Eq(place_360, (Val)(4d)) ? "linnet" : "cobb"), (J.Eq(place_360, (Val)(4d)) ? "I'm nine years old and I beat you!" : "That was close! Try saving your wind for the planks."), 5d);
_ = J.M(J.Get(G_361, N.ui, ref S[1265]), N.objective, ref S[1266], string.Concat(J.S(J.GetK(J.A("", "", "2nd", "3rd", "4th"), place_360)), ". Talk to Cobb to go again"), 7d);
}
_ = J.M(G_361, N.save, ref S[1267]);
return default(Val);
}
public static Val LowSea_43_kindle(Val self) { Val E_367 = default(Val);
Val G_365 = J.Get(self, N.G, ref S[1268]);
Val L_366 = J.Get(self, N.far, ref S[1269]);
E_367 = J.Get(self, N.eel, ref S[1270]);
if (J.T(J.Get(L_366, N.lit, ref S[1271]))) { return default(Val);
}
_ = J.Set(L_366, N.lit, ref S[1272], true);
_ = J.Set(L_366, N.grow, ref S[1273], 0d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[1274]), J.O(L21, 80d, 16769184d, 12d, 1.2d, 0.7d));
_ = J.M(G_365, N.shake, ref S[1275], 0.4d);
if (!J.T(J.Get(J.Get(self, N.S, ref S[1276]), N.open, ref S[1277]))) { _ = J.Set(self, N.snuffT, ref S[1278], 2.4d);
return default(Val);
}
_ = J.Set(E_367, N.mode, ref S[1279], "rise");
_ = J.Set(E_367, N.t, ref S[1280], 0d);
_ = J.Set(E_367, N.hp, ref S[1284], ((J.Gn(E_367, N.hp, ref S[1282]) > 0d) ? J.Gn(E_367, N.hp, ref S[1283]) : 12d));
_ = J.M(J.Get(E_367, N.pos, ref S[1285]), N.copy, ref S[1286], J.M(self, N.on, ref S[1287], 0.5d));
_ = J.M(J.Get(E_367, N.pos, ref S[1288]), N.set, ref S[1289], ((J.Xn(M_world.REED_119, ref S[1290]) + J.Xn(J.Get(M_world.REED_119, N.lamp, ref S[1291]), ref S[1292])) - 30d), J.Y(M_world.REED_119, ref S[1293]), ((J.Zn(M_world.REED_119, ref S[1294]) + J.Zn(J.Get(M_world.REED_119, N.lamp, ref S[1295]), ref S[1296])) + 14d));
_ = J.M(J.Get(E_367, N.trail, ref S[1297]), N.forEach, ref S[1298], J.F1((_73, q_368) => J.M(q_368, N.copy, ref S[1299], J.Get(E_367, N.pos, ref S[1300]))));
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(self, N.call, ref S[1301], "hesper", "The eel's awake! Get back to the boat, and keep the light between you and it!", 6d);
return default(Val);
}
public static Val LowSea_43_get_boss(Val self) { Val E_369 = default(Val);
E_369 = J.Get(self, N.eel, ref S[1302]);
return (J.T(J.M(J.A("boss", "lit", "reel"), N.includes, ref S[1303], J.Get(E_369, N.mode, ref S[1304]))) ? (J.T(out Val t92, J.Get(self, N.bossO, ref S[1305])) ? t92 : (Val)J.Set(self, N.bossO, ref S[1309], (Val)J.O0().Put(N.name, "The Slick").Put(N.maxHp, 12d).Getter(N.hp, J.F0((self75) => { return J.Get(E_369, N.hp, ref S[1306]);
})).Getter(N.dead, J.F0((self76) => { return (Val)((J.Gn(E_369, N.hp, ref S[1308]) <= 0d));
})))) : Val.Null);
}
public static Val LowSea_43_hitEel(Val self, Val n_370, Val p_371) { Val G_372 = J.Get(self, N.G, ref S[1310]);
Val E_373 = J.Get(self, N.eel, ref S[1311]);
if ((J.Gn(E_373, N.hp, ref S[1313]) <= 0d)) { return default(Val);
}
_ = J.Set(E_373, N.hp, ref S[1315], (J.Gn(E_373, N.hp, ref S[1314]) - J.N(n_370)));
_ = M_audio.sfx_20((Val)("hit"), 1d);
if (J.NN(out Val t93, J.Get(G_372, N.hitStop, ref S[1316]))) { _ = J.CS(t93, G_372, ((J.N(n_370) > 1d) ? 0.12d : 0.04d)); }
_ = M_fx.burst_22(J.M(J.M(v_28, N.copy, ref S[1317], p_371), N.setY, ref S[1318], (J.Yn(p_371, ref S[1319]) + 1d)), J.O(L21, ((J.N(n_370) > 1d) ? 80d : 20d), 9399551d, ((J.N(n_370) > 1d) ? 13d : 6d), 0.9d, 0.7d));
if ((J.N(n_370) > 1d)) { _ = J.M(G_372, N.shake, ref S[1320], 0.7d);
_ = M_input.rumble_8(1d, 0.7d, 260d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
_ = J.Set(E_373, N.mode, ref S[1321], "reel");
_ = J.Set(E_373, N.t, ref S[1322], 0d);
_ = J.M(self, N.once, ref S[1323], ("ram" + J.S(J.Get(E_373, N.hp, ref S[1324]))), J.At(J.A("linnet", "cobb", "hesper"), (Math.Floor((J.Gn(E_373, N.hp, ref S[1325]) / 4d)) % 3d)), J.At(J.A("You rammed it! You actually rammed it!", "Be careful with my boat!", "Look out, it's coming around for another go!"), (Math.Floor((J.Gn(E_373, N.hp, ref S[1326]) / 4d)) % 3d)), 3.5d);
}
if ((J.Gn(E_373, N.hp, ref S[1328]) <= 0d)) { _ = J.Set(E_373, N.mode, ref S[1329], "dying");
_ = J.Set(E_373, N.t, ref S[1330], 0d);
if (J.NN(out Val t94, J.Get(G_372, N.slowMo, ref S[1331]))) { _ = J.CS(t94, G_372, 0.6d); }
}
return default(Val);
}
public static Val LowSea_43_eelStep(Val self, Val dt_374) { Val E_376 = default(Val);
bool lit_386 = default(bool);
double dv_387 = default(double);
Val G_375 = J.Get(self, N.G, ref S[1332]);
E_376 = J.Get(self, N.eel, ref S[1333]);
Val B_377 = J.Get(self, N.boat, ref S[1334]);
Val g_378 = J.Get(self, N.eg, ref S[1335]);
_ = J.Set(E_376, N.t, ref S[1337], J.Add(J.Get(E_376, N.t, ref S[1336]), dt_374));
bool vis_379 = (!J.T(J.M(J.A("gone", "sleep"), N.includes, ref S[1338], J.Get(E_376, N.mode, ref S[1339]))) && !(J.Eq(J.Get(E_376, N.mode, ref S[1340]), (Val)("hunt")) && (J.N(J.Get(E_376, N.t, ref S[1342])) < 0d)));
_ = J.Set(g_378, N.visible, ref S[1343], vis_379);
if (!vis_379) { if ((J.Eq(J.Get(E_376, N.mode, ref S[1344]), (Val)("hunt")) && !J.T(J.Len(J.Get(self, N.chain, ref S[1345]))))) { _ = J.Set(E_376, N.mode, ref S[1346], "sleep");
}
if (((J.Eq(J.Get(E_376, N.mode, ref S[1347]), (Val)("sleep")) && J.T(J.Len(J.Get(self, N.chain, ref S[1348])))) && !J.T(J.Get(self, N.race, ref S[1349])))) { _ = J.Set(E_376, N.mode, ref S[1350], "hunt");
_ = J.Set(E_376, N.t, ref S[1351], (-5d));
}
if (((J.Eq(J.Get(E_376, N.mode, ref S[1352]), (Val)("hunt")) && (J.N(J.Get(E_376, N.t, ref S[1354])) < 0d)) && (J.N(J.Add(J.Get(E_376, N.t, ref S[1356]), dt_374)) >= 0d))) { _ = J.Set(E_376, N.t, ref S[1357], 0.01d);
Val l_389 = J.At(J.Get(self, N.chain, ref S[1358]), (J.Len(J.Get(self, N.chain, ref S[1359])) - 1d));
double a_390 = (J.Gn(l_389, N.yaw, ref S[1360]) + Math.PI);
_ = J.M(J.Get(E_376, N.pos, ref S[1361]), N.set, ref S[1362], (J.Xn(J.Get(l_389, N.pos, ref S[1363]), ref S[1364]) + (Lib.Sin(a_390) * 34d)), J.Y(M_world.REED_119, ref S[1365]), (J.Zn(J.Get(l_389, N.pos, ref S[1366]), ref S[1367]) + (Lib.Cos(a_390) * 34d)));
_ = J.M(self, N.keep, ref S[1368], J.Get(E_376, N.pos, ref S[1369]), 118d);
_ = J.M(J.Get(E_376, N.trail, ref S[1370]), N.forEach, ref S[1371], J.F1((_79, q_391) => J.M(q_391, N.copy, ref S[1372], J.Get(E_376, N.pos, ref S[1373]))));
_ = M_audio.sfx_20((Val)("growl"), 1d);
_ = J.M(self, N.once, ref S[1374], "slick", "Hesper", "There's something behind you! Don't let it get the boat at the back!", 5d);
}
return default(Val);
}
Val want_380 = Val.Null;
double sp_381 = 0d;
double turn_382 = 1.9d;
Val last_383 = J.At(J.Get(self, N.chain, ref S[1375]), (J.Len(J.Get(self, N.chain, ref S[1376])) - 1d));
if (J.Eq(J.Get(E_376, N.mode, ref S[1377]), (Val)("hunt"))) { if (!J.T(last_383)) { _ = J.Set(E_376, N.mode, ref S[1378], "dive");
_ = J.Set(E_376, N.t, ref S[1379], 0d);
} else { _ = (want_380 = J.Get(last_383, N.pos, ref S[1380]));
_ = (sp_381 = (13.5d + Lib.Min(3d, (J.N(J.Get(E_376, N.t, ref S[1381])) * 0.1d))));
_ = (turn_382 = 2.6d);
if ((Lib.Hypot((J.Xn(want_380, ref S[1388]) - J.Xn(J.Get(E_376, N.pos, ref S[1389]), ref S[1390])), (J.Zn(want_380, ref S[1391]) - J.Zn(J.Get(E_376, N.pos, ref S[1392]), ref S[1393]))) < 2.8d)) { _ = J.M(J.Get(self, N.chain, ref S[1394]), N.pop, ref S[1395]);
_ = J.Set(last_383, N.state, ref S[1396], "adrift");
_ = J.Set(last_383, N.shy, ref S[1397], 4d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.M(v_28, N.copy, ref S[1398], J.Get(last_383, N.pos, ref S[1399])), J.O(L21, 60d, 9399551d, 9d, 0.9d, 0.7d));
_ = J.M(self, N.call, ref S[1400], J.Get(last_383, N.who, ref S[1401]), (J.Eq(J.Get(last_383, N.i, ref S[1402]), (Val)(3d)) ? "MEH!" : "It's got us! Please come back!"), 3.5d);
_ = J.M(G_375, N.shake, ref S[1403], 0.3d);
_ = J.Set(E_376, N.mode, ref S[1404], "dive");
_ = J.Set(E_376, N.t, ref S[1405], 0d);
}
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1406]), (Val)("flinch"))) { _ = (sp_381 = 9d);
_ = (want_380 = J.M(v2_29, N.set, ref S[1407], (J.Xn(J.Get(E_376, N.pos, ref S[1408]), ref S[1409]) + (Lib.Sin(J.N(J.Get(E_376, N.away, ref S[1410]))) * 30d)), 0d, (J.Zn(J.Get(E_376, N.pos, ref S[1411]), ref S[1412]) + (Lib.Cos(J.N(J.Get(E_376, N.away, ref S[1413]))) * 30d))));
if ((J.N(J.Get(E_376, N.t, ref S[1415])) > 3.2d)) { _ = J.Set(E_376, N.mode, ref S[1416], "hunt");
_ = J.Set(E_376, N.t, ref S[1417], 0.01d);
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1418]), (Val)("dive"))) { _ = (sp_381 = 8d);
if ((J.N(J.Get(E_376, N.t, ref S[1420])) > 1.6d)) { _ = J.Set(E_376, N.mode, ref S[1422], (J.T(J.Len(J.Get(self, N.chain, ref S[1421]))) ? "hunt" : "sleep"));
_ = J.Set(E_376, N.t, ref S[1423], (-9d));
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1424]), (Val)("rise"))) { _ = (want_380 = J.Get(B_377, N.pos, ref S[1425]));
_ = (sp_381 = 9d);
if ((J.N(J.Get(E_376, N.t, ref S[1427])) > 1.5d)) { _ = J.Set(E_376, N.mode, ref S[1428], "boss");
_ = J.Set(E_376, N.t, ref S[1429], 0d);
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1430]), (Val)("boss"))) { bool far_392 = !J.T(J.Get(B_377, N.on, ref S[1431]));
double a_393 = (J.N(J.Get(self, N.t, ref S[1432])) * 0.35d);
_ = (want_380 = (far_392 ? J.M(v2_29, N.set, ref S[1433], (J.Xn(J.Get(self, N.rock, ref S[1434]), ref S[1435]) + (Lib.Sin(a_393) * 32d)), 0d, (J.Zn(J.Get(self, N.rock, ref S[1436]), ref S[1437]) + (Lib.Cos(a_393) * 32d))) : J.Get(B_377, N.pos, ref S[1438])));
_ = (sp_381 = (far_392 ? 9d : (15d + ((12d - J.Gn(E_376, N.hp, ref S[1439])) * 0.35d))));
double d_394 = Lib.Hypot((J.Xn(J.Get(B_377, N.pos, ref S[1440]), ref S[1441]) - J.Xn(J.Get(E_376, N.pos, ref S[1442]), ref S[1443])), (J.Zn(J.Get(B_377, N.pos, ref S[1444]), ref S[1445]) - J.Zn(J.Get(E_376, N.pos, ref S[1446]), ref S[1447])));
if ((d_394 > 60d)) { _ = (sp_381 += 10d);
}
if ((((J.T(J.Get(B_377, N.on, ref S[1448])) && (d_394 < 3.2d)) && !J.T(J.Get(G_375, N.peace, ref S[1449]))) && (J.Gn(J.Get(G_375, N.player, ref S[1452]), N.iframes, ref S[1453]) <= 0d))) { _ = J.M(J.Get(G_375, N.player, ref S[1454]), N.hurt, ref S[1455], J.Get(E_376, N.pos, ref S[1456]), G_375);
_ = J.Set(B_377, N.sp, ref S[1458], Lib.Max(J.N(J.Get(B_377, N.sp, ref S[1457])), 18d));
_ = J.Set(B_377, N.vy, ref S[1459], 9d);
_ = J.Set(B_377, N.air, ref S[1460], true);
_ = J.Set(B_377, N.airT, ref S[1461], 0d);
_ = J.Set(E_376, N.mode, ref S[1462], "flinch2");
_ = J.Set(E_376, N.t, ref S[1463], 0d);
_ = J.Set(E_376, N.away, ref S[1472], Lib.Atan2((J.Xn(J.Get(E_376, N.pos, ref S[1464]), ref S[1465]) - J.Xn(J.Get(B_377, N.pos, ref S[1466]), ref S[1467])), (J.Zn(J.Get(E_376, N.pos, ref S[1468]), ref S[1469]) - J.Zn(J.Get(B_377, N.pos, ref S[1470]), ref S[1471]))));
}
if (J.T(J.M(self, N.inBeam, ref S[1473], J.Get(E_376, N.pos, ref S[1474])))) { _ = J.Set(E_376, N.mode, ref S[1475], "lit");
_ = J.Set(E_376, N.t, ref S[1476], 0d);
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.Get(E_376, N.pos, ref S[1477]), J.O(L21, 50d, 16771248d, 7d, 0.9d, 0.6d));
if (!J.T(J.Get(J.Get(self, N.said, ref S[1478]), N.lit, ref S[1479]))) { _ = J.Set(J.Get(self, N.said, ref S[1481]), N.lit, ref S[1482], 1d);
_ = J.M(self, N.call, ref S[1483], "hesper", "The light's frozen it! Quick, hit it with the boat!", 5d);
}
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1484]), (Val)("flinch2"))) { _ = (sp_381 = 13d);
_ = (want_380 = J.M(v2_29, N.set, ref S[1485], (J.Xn(J.Get(E_376, N.pos, ref S[1486]), ref S[1487]) + (Lib.Sin(J.N(J.Get(E_376, N.away, ref S[1488]))) * 30d)), 0d, (J.Zn(J.Get(E_376, N.pos, ref S[1489]), ref S[1490]) + (Lib.Cos(J.N(J.Get(E_376, N.away, ref S[1491]))) * 30d))));
if ((J.N(J.Get(E_376, N.t, ref S[1493])) > 2.2d)) { _ = J.Set(E_376, N.mode, ref S[1494], "boss");
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1495]), (Val)("lit"))) { if ((J.N(J.Get(E_376, N.t, ref S[1497])) > 5.5d)) { _ = J.Set(E_376, N.mode, ref S[1498], "flinch2");
_ = J.Set(E_376, N.t, ref S[1499], 0d);
_ = J.Set(E_376, N.away, ref S[1500], (Lib.Random() * 6d));
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1501]), (Val)("reel"))) { _ = (sp_381 = 24d);
_ = (turn_382 = 4d);
_ = (want_380 = J.M(v2_29, N.set, ref S[1502], (J.Xn(J.Get(self, N.rock, ref S[1503]), ref S[1504]) + (Lib.Sin(J.N(J.Get(self, N.t, ref S[1505]))) * 60d)), 0d, (J.Zn(J.Get(self, N.rock, ref S[1506]), ref S[1507]) + 60d)));
if ((J.N(J.Get(E_376, N.t, ref S[1509])) > 2.6d)) { _ = J.Set(E_376, N.mode, ref S[1510], "boss");
_ = J.Set(E_376, N.t, ref S[1511], 0d);
}
} else if (J.Eq(J.Get(E_376, N.mode, ref S[1512]), (Val)("dying"))) { if ((Lib.Random() < (J.N(dt_374) * 14d))) { Val q_395 = J.At(J.Get(self, N.seg, ref S[1513]), Math.Floor((Lib.Random() * EEL_N_42)));
_ = M_fx.burst_22(J.Get(q_395, N.position, ref S[1514]), J.O(L22, 30d, ((Lib.Random() < 0.5d) ? 9399551d : 16769184d), 9d, 1d, 0.7d, 4d));
_ = M_audio.sfx_20((Val)("pop"), 1d);
}
if ((J.N(J.Get(E_376, N.t, ref S[1516])) > 2.8d)) { _ = J.Set(E_376, N.mode, ref S[1517], "gone");
_ = J.Set(g_378, N.visible, ref S[1518], false);
_ = J.Set(J.Get(self, N.S, ref S[1520]), N.eel, ref S[1521], 1d);
_ = J.Set(self, N.endT, ref S[1522], 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
{ Arr t97 = J.It(J.Get(self, N.seg, ref S[1523])); for (int it97 = 0; it97 < t97.n; it97++) { Val q_396 = t97.a[it97];
{ _ = M_fx.burst_22(J.Get(q_396, N.position, ref S[1524]), J.O(L22, 24d, 16769184d, 8d, 1.4d, 0.6d, 9d));
} } }
_ = J.M(G_375, N.save, ref S[1525]);
return default(Val);
}
}








if (J.T(want_380)) { double d_397 = wrap_31(((Lib.Atan2((J.Xn(want_380, ref S[1526]) - J.Xn(J.Get(E_376, N.pos, ref S[1527]), ref S[1528])), (J.Zn(want_380, ref S[1529]) - J.Zn(J.Get(E_376, N.pos, ref S[1530]), ref S[1531]))) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1532])) * 3d)) * 0.25d)) - J.Gn(E_376, N.yaw, ref S[1533])));
_ = J.Set(E_376, N.yaw, ref S[1535], wrap_31((J.Gn(E_376, N.yaw, ref S[1534]) + Lib.Max(((-turn_382) * J.N(dt_374)), Lib.Min((turn_382 * J.N(dt_374)), d_397)))));
}
_ = J.Set(E_376, N.sp, ref S[1538], J.Add(J.Get(E_376, N.sp, ref S[1536]), (Val)(((sp_381 - J.N(J.Get(E_376, N.sp, ref S[1537]))) * Lib.Min(1d, (J.N(dt_374) * 3d))))));
double nx_384 = (J.Xn(J.Get(E_376, N.pos, ref S[1539]), ref S[1540]) + ((Lib.Sin(J.Gn(E_376, N.yaw, ref S[1541])) * J.N(J.Get(E_376, N.sp, ref S[1542]))) * J.N(dt_374)));
double nz_385 = (J.Zn(J.Get(E_376, N.pos, ref S[1543]), ref S[1544]) + ((Lib.Cos(J.Gn(E_376, N.yaw, ref S[1545])) * J.N(J.Get(E_376, N.sp, ref S[1546]))) * J.N(dt_374)));
{ double k_398 = 0d;
for (; ((k_398 < 6d) && (J.N(J.M(J.Get(self, N.sea, ref S[1549]), N.depth, ref S[1550], nx_384, nz_385)) < 1.5d)); k_398++) { { double a_399 = (J.Gn(E_376, N.yaw, ref S[1551]) + (((J.T((k_398 % 2d)) ? 1d : (-1d)) * (k_398 + 1d)) * 0.35d));
_ = (nx_384 = (J.Xn(J.Get(E_376, N.pos, ref S[1552]), ref S[1553]) + ((Lib.Sin(a_399) * J.N(J.Get(E_376, N.sp, ref S[1554]))) * J.N(dt_374))));
_ = (nz_385 = (J.Zn(J.Get(E_376, N.pos, ref S[1555]), ref S[1556]) + ((Lib.Cos(a_399) * J.N(J.Get(E_376, N.sp, ref S[1557]))) * J.N(dt_374))));
} } }
_ = J.Set(J.Get(E_376, N.pos, ref S[1559]), N.x, ref S[1560], nx_384);
_ = J.Set(J.Get(E_376, N.pos, ref S[1562]), N.z, ref S[1563], nz_385);
_ = J.M(self, N.keep, ref S[1564], J.Get(E_376, N.pos, ref S[1565]), 130d);
lit_386 = J.Eq(J.Get(E_376, N.mode, ref S[1566]), (Val)("lit"));
dv_387 = (J.Eq(J.Get(E_376, N.mode, ref S[1567]), (Val)("dive")) ? Lib.Min(6d, (J.N(J.Get(E_376, N.t, ref S[1568])) * 4d)) : (J.Eq(J.Get(E_376, N.mode, ref S[1569]), (Val)("rise")) ? Lib.Max(0d, (5d - (J.N(J.Get(E_376, N.t, ref S[1570])) * 4d))) : (J.Eq(J.Get(E_376, N.mode, ref S[1571]), (Val)("dying")) ? (J.N(J.Get(E_376, N.t, ref S[1572])) * 0.8d) : 0d)));
if ((J.N(J.M(J.Get(E_376, N.pos, ref S[1576]), N.distanceToSquared, ref S[1577], J.At(J.Get(E_376, N.trail, ref S[1578]), 0d))) > 0.2d)) { _ = J.M(J.Get(E_376, N.trail, ref S[1579]), N.unshift, ref S[1580], J.M(J.M(J.Get(E_376, N.trail, ref S[1581]), N.pop, ref S[1582]), N.copy, ref S[1583], J.Get(E_376, N.pos, ref S[1584])));
}
double col_388 = (lit_386 ? 12101752d : 2366262d);
_ = J.M(J.Get(J.Get(self, N.em, ref S[1585]), N.color, ref S[1586]), N.lerp, ref S[1587], J.M(v3c_46, N.set, ref S[1588], col_388), Lib.Min(1d, (J.N(dt_374) * 6d)));
_ = J.M(J.Get(J.Get(self, N.em, ref S[1589]), N.emissive, ref S[1590]), N.lerp, ref S[1591], J.M(v3c_46, N.set, ref S[1592], (lit_386 ? 4865056d : 1576750d)), Lib.Min(1d, (J.N(dt_374) * 6d)));
_ = J.Set(J.Get(E_376, N.pos, ref S[1601]), N.y, ref S[1602], (J.N(J.Add(J.M(J.Get(self, N.sea, ref S[1594]), N.height, ref S[1595], J.X(J.Get(E_376, N.pos, ref S[1596]), ref S[1597]), J.Z(J.Get(E_376, N.pos, ref S[1598]), ref S[1599])), (Val)((lit_386 ? 0.9d : (0.5d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1600])) * 2.4d)) * 0.35d)))))) - dv_387));
_ = J.M(J.Get(J.Get(self, N.eh, ref S[1603]), N.position, ref S[1604]), N.copy, ref S[1605], J.Get(E_376, N.pos, ref S[1606]));
_ = J.M(J.Get(J.Get(self, N.eh, ref S[1607]), N.rotation, ref S[1608]), N.set, ref S[1609], 0d, J.Get(E_376, N.yaw, ref S[1610]), 0d);
_ = J.M(J.Get(self, N.seg, ref S[1611]), N.forEach, ref S[1612], J.F2((_80, q_400, i_401) => { Val a_402 = J.At(J.Get(E_376, N.trail, ref S[1613]), Lib.Min((J.Len(J.Get(E_376, N.trail, ref S[1614])) - 1d), (4d + (J.N(i_401) * 4d))));
Val b_403 = J.At(J.Get(E_376, N.trail, ref S[1615]), Lib.Min((J.Len(J.Get(E_376, N.trail, ref S[1616])) - 1d), (2d + (J.N(i_401) * 4d))));
_ = J.M(J.Get(q_400, N.position, ref S[1617]), N.set, ref S[1618], J.X(a_402, ref S[1619]), (((J.N(J.M(J.Get(self, N.sea, ref S[1620]), N.height, ref S[1621], J.X(a_402, ref S[1622]), J.Z(a_402, ref S[1623]))) - 0.35d) + (lit_386 ? 0.8d : (Lib.Sin(((J.N(i_401) * 0.95d) - (J.N(J.Get(self, N.t, ref S[1624])) * 4.2d))) * 0.95d))) - dv_387), J.Z(a_402, ref S[1625]));
if ((J.N(J.M(b_403, N.distanceToSquared, ref S[1627], a_402)) > 0.01d)) { _ = J.Set(J.Get(q_400, N.rotation, ref S[1633]), N.y, ref S[1634], Lib.Atan2((J.Xn(b_403, ref S[1629]) - J.Xn(a_402, ref S[1630])), (J.Zn(b_403, ref S[1631]) - J.Zn(a_402, ref S[1632]))));
}
return default(Val);
}));
if (((lit_386 && J.T(J.Get(B_377, N.on, ref S[1635]))) && (J.N(J.Get(B_377, N.sp, ref S[1637])) > 11d))) { { Arr t102 = J.It((Val)J.A0().Add(J.Get(self, N.eh, ref S[1638])).AddAll(J.Get(self, N.seg, ref S[1639]))); for (int it102 = 0; it102 < t102.n; it102++) { Val q_404 = t102.a[it102];
{ if (((Lib.Hypot((J.Xn(J.Get(q_404, N.position, ref S[1648]), ref S[1649]) - J.Xn(J.Get(B_377, N.pos, ref S[1650]), ref S[1651])), (J.Zn(J.Get(q_404, N.position, ref S[1652]), ref S[1653]) - J.Zn(J.Get(B_377, N.pos, ref S[1654]), ref S[1655]))) < 2.9d) && (Math.Abs((J.Yn(J.Get(q_404, N.position, ref S[1660]), ref S[1661]) - J.Yn(J.Get(B_377, N.pos, ref S[1662]), ref S[1663]))) < 3d))) { _ = J.M(self, N.hitEel, ref S[1664], 4d, J.Get(q_404, N.position, ref S[1665]));
_ = J.Set(B_377, N.vy, ref S[1666], 8d);
_ = J.Set(B_377, N.air, ref S[1667], true);
_ = J.Set(B_377, N.airT, ref S[1668], 0d);
_ = J.Set(J.Get(G_375, N.player, ref S[1672]), N.iframes, ref S[1673], Lib.Max(J.Gn(J.Get(G_375, N.player, ref S[1670]), N.iframes, ref S[1671]), 1.6d));
break;
}
} } }
}
return default(Val);
}
public static Val LowSea_43_keep(Val self, Val p_405, Val r_406) { double d_407 = Lib.Hypot((J.Xn(p_405, ref S[1674]) - J.Xn(M_world.REED_119, ref S[1675])), (J.Zn(p_405, ref S[1676]) - J.Zn(M_world.REED_119, ref S[1677])));
if ((d_407 > J.N(r_406))) { _ = J.Set(p_405, N.x, ref S[1681], (J.Xn(M_world.REED_119, ref S[1678]) + (((J.Xn(p_405, ref S[1679]) - J.Xn(M_world.REED_119, ref S[1680])) * J.N(r_406)) / d_407)));
_ = J.Set(p_405, N.z, ref S[1685], (J.Zn(M_world.REED_119, ref S[1682]) + (((J.Zn(p_405, ref S[1683]) - J.Zn(M_world.REED_119, ref S[1684])) * J.N(r_406)) / d_407)));
}
return default(Val);
}
public static Val LowSea_43_inBeam(Val self, Val p_408) { double d_411 = default(double);
double a_412 = default(double);
if ((!J.T(J.Get(J.Get(self, N.far, ref S[1686]), N.lit, ref S[1687])) || (J.N(J.Get(J.Get(self, N.far, ref S[1690]), N.grow, ref S[1691])) < 0.5d))) { return (Val)(false);
}
double dx_409 = (J.Xn(p_408, ref S[1692]) - J.Xn(J.Get(self, N.top, ref S[1693]), ref S[1694]));
double dz_410 = (J.Zn(p_408, ref S[1695]) - J.Zn(J.Get(self, N.top, ref S[1696]), ref S[1697]));
d_411 = Lib.Hypot(dx_409, dz_410);
if ((d_411 > 105d)) { return (Val)(false);
}
a_412 = Lib.Atan2(dx_409, dz_410);
return J.M(J.A(0d, Math.PI), N.some, ref S[1698], J.F1((_83, o_413) => (Val)((Math.Abs(wrap_31(((a_412 - J.Gn(self, N.beamA, ref S[1700])) - J.N(o_413)))) < (0.09d + (2d / d_411))))));
}
public static Val LowSea_43_letter(Val self) { Val G_414 = default(Val);
G_414 = J.Get(self, N.G, ref S[1701]);
if (J.T(J.Get(J.Get(self, N.boat, ref S[1702]), N.on, ref S[1703]))) { _ = J.M(J.Get(self, N.boat, ref S[1704]), N.leave, ref S[1705], false);
_ = J.M(J.Get(G_414, N.player, ref S[1706]), N.teleport, ref S[1707], at_33((Val)((-96d)), (Val)(6d), 0.3d), (-1.6d));
}
_ = J.M(J.Get(G_414, N.story, ref S[1708]), N.scene, ref S[1709], J.A(J.A("linnet", "You hit a giant eel with a boat."), J.A("hesper", "I went up to polish the lamp, and I found this jar with a letter in it. It's from Juniper."), J.A("letter", "\"Mum, I've been on a boat now, and I never want to do it again.\"", "\"I gave them the rest of the ember. You'd have done the same. You'd have told me off first, but then you'd have done the same.\"", "\"They say there's a high hill out west where you can hear anybody, no matter how far away they are. I'm going to stand on it and ask if anyone else is still awake.\"", "\"It's really dark without the ember. I didn't think about that part.\""), J.A("hesper", "She walked away from here with nothing, and we all just stood there and watched her go.", "If you find her, please tell her there's a bed here for her, any time she wants it. I've painted her name on the door.")), J.F0((_85) => { _ = J.M(J.Get(G_414, N.ui, ref S[1710]), N.banner, ref S[1711], "the Far Lamp is lit", "The Lantern Sea", "You can see it from anywhere");
_ = J.M(self, N.win, ref S[1712], "eel", at_33((Val)((-92d)), (Val)((-4d)), 0d));
return default(Val);
}));
return default(Val);
}
public static Val LowSea_43_blow(Val self) { Val G_415 = J.Get(self, N.G, ref S[1713]);
Val pl_416 = J.Get(G_415, N.player, ref S[1714]);
Val h_417 = J.Get(self, N.hole, ref S[1715]);
if ((J.Gn(self, N.blowT, ref S[1717]) > 0d)) { return default(Val);
}
_ = J.Set(self, N.blowT, ref S[1718], 1.6d);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(G_415, N.shake, ref S[1719], 0.35d);
{ double i_418 = 0d;
for (; (i_418 < 90d); i_418++) { { _ = M_fx.spawn_19(J.M(v_28, N.copy, ref S[1720], h_417), J.O(L26, ((Lib.Random() - 0.5d) * 6d), (18d + (Lib.Random() * 28d)), ((Lib.Random() - 0.5d) * 6d)), J.O(L27, 14678271d, 1.3d, 0.8d, 0.4d));
} } }
if (((!J.T(J.Get(G_415, N.hang, ref S[1721])) && (Lib.Hypot((J.Xn(J.Get(pl_416, N.pos, ref S[1728]), ref S[1729]) - J.Xn(h_417, ref S[1730])), (J.Zn(J.Get(pl_416, N.pos, ref S[1731]), ref S[1732]) - J.Zn(h_417, ref S[1733]))) < 5d)) && (Math.Abs((J.Yn(J.Get(pl_416, N.pos, ref S[1737]), ref S[1738]) - J.Yn(h_417, ref S[1739]))) < 6d))) { _ = J.M(J.Get(pl_416, N.vel, ref S[1740]), N.set, ref S[1741], 0d, 45d, 0d);
_ = J.Set(pl_416, N.grounded, ref S[1742], false);
_ = J.Set(pl_416, N.standingOn, ref S[1743], Val.Null);
_ = J.Set(pl_416, N.launched, ref S[1744], true);
_ = J.Set(pl_416, N.jumpsUsed, ref S[1745], 0d);
_ = J.Set(pl_416, N.airDodged, ref S[1746], false);
_ = J.Set(pl_416, N.airDodges, ref S[1747], 0d);
_ = J.Set(pl_416, N.gustJumped, ref S[1748], false);
_ = J.M(pl_416, N.play, ref S[1749], "Jump_Start", 0.05d, true, 1.4d);
_ = J.Set(pl_416, N.lockT, ref S[1750], 0.2d);
_ = M_input.rumble_8(0.9d, 0.6d, 260d);
}
_ = J.M(self, N.once, ref S[1751], "blow", "Linnet", "She does that to me too!", 4d);
return default(Val);
}
public static Val LowSea_43_fireAt(Val self, Val pos_419, Val r_420) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1752]), N.level, ref S[1753]), (Val)("reed"))) { return (Val)(false);
}
Val E_421 = J.Get(self, N.eel, ref S[1754]);
if ((!J.T(J.Get(J.Get(self, N.far, ref S[1755]), N.lit, ref S[1756])) && (J.N(J.M(J.Get(self, N.top, ref S[1759]), N.distanceTo, ref S[1760], pos_419)) < J.N(J.Add(r_420, (Val)(1.6d)))))) { _ = J.M(self, N.kindle, ref S[1761]);
return (Val)(true);
}
if ((J.T(J.Get(J.Get(self, N.eg, ref S[1762]), N.visible, ref S[1763])) && J.T(J.M(J.A("hunt", "boss", "lit"), N.includes, ref S[1764], J.Get(E_421, N.mode, ref S[1765]))))) { { Arr t104 = J.It((Val)J.A0().Add(J.Get(self, N.eh, ref S[1766])).AddAll(J.M(J.Get(self, N.seg, ref S[1767]), N.slice, ref S[1768], 0d, 9d))); for (int it104 = 0; it104 < t104.n; it104++) { Val q_422 = t104.a[it104];
{ if (((Lib.Hypot((J.Xn(J.Get(q_422, N.position, ref S[1775]), ref S[1776]) - J.Xn(pos_419, ref S[1777])), (J.Zn(J.Get(q_422, N.position, ref S[1778]), ref S[1779]) - J.Zn(pos_419, ref S[1780]))) < J.N(J.Add(r_420, (Val)(1.3d)))) && (Math.Abs((J.Yn(J.Get(q_422, N.position, ref S[1784]), ref S[1785]) - J.Yn(pos_419, ref S[1786]))) < 2.6d))) { if (J.Eq(J.Get(E_421, N.mode, ref S[1787]), (Val)("hunt"))) { _ = J.Set(E_421, N.mode, ref S[1788], "flinch");
_ = J.Set(E_421, N.t, ref S[1789], 0d);
_ = J.Set(E_421, N.away, ref S[1800], Lib.Atan2((J.Xn(J.Get(E_421, N.pos, ref S[1790]), ref S[1791]) - J.Xn(J.Get(J.Get(self, N.boat, ref S[1792]), N.pos, ref S[1793]), ref S[1794])), (J.Zn(J.Get(E_421, N.pos, ref S[1795]), ref S[1796]) - J.Zn(J.Get(J.Get(self, N.boat, ref S[1797]), N.pos, ref S[1798]), ref S[1799]))));
_ = M_audio.sfx_20((Val)("growl"), 1d);
_ = M_fx.burst_22(J.Get(q_422, N.position, ref S[1801]), J.O(L21, 30d, 16752704d, 7d, 0.7d, 0.6d));
} else { _ = J.M(self, N.hitEel, ref S[1802], (J.Eq(J.Get(E_421, N.mode, ref S[1803]), (Val)("lit")) ? 1d : 0.5d), J.Get(q_422, N.position, ref S[1804]));
}
return (Val)(true);
}
} } }
}
return J.M(self, N.smash, ref S[1805], pos_419, r_420);
}
public static Val LowSea_43_waterAt(Val self, Val pos_423, Val r_424) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1806]), N.level, ref S[1807]), (Val)("reed"))) { return (Val)(false);
}
if (((Lib.Hypot((J.Xn(pos_423, ref S[1814]) - J.Xn(J.Get(self, N.hole, ref S[1815]), ref S[1816])), (J.Zn(pos_423, ref S[1817]) - J.Zn(J.Get(self, N.hole, ref S[1818]), ref S[1819]))) < J.N(J.Add(r_424, (Val)(1.6d)))) && (Math.Abs((J.Yn(pos_423, ref S[1823]) - J.Yn(J.Get(self, N.hole, ref S[1824]), ref S[1825]))) < 3.5d))) { _ = J.M(self, N.blow, ref S[1826]);
return (Val)(true);
}
return (Val)(false);
}
public static Val LowSea_43_solidHit(Val self, Val pos_425) { return (Val)(((J.Eq(J.Get(J.Get(self, N.G, ref S[1827]), N.level, ref S[1828]), (Val)("reed")) && (J.Yn(pos_425, ref S[1833]) < J.N(J.M(self, N.back, ref S[1834], J.X(pos_425, ref S[1835]), J.Z(pos_425, ref S[1836]))))) && (J.Yn(pos_425, ref S[1840]) > J.Yn(J.Get(self, N.wp, ref S[1841]), ref S[1842]))));
}
public static Val LowSea_43_targets(Val self, Val consider_426, Val fire_427, Val water_428) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1843]), N.level, ref S[1844]), (Val)("reed"))) { return default(Val);
}
if (J.T(fire_427)) { if (!J.T(J.Get(J.Get(self, N.far, ref S[1845]), N.lit, ref S[1846]))) { _ = J.C(consider_426, J.Get(self, N.top, ref S[1847]), 0.3d);
}
if ((J.T(J.Get(J.Get(self, N.eg, ref S[1848]), N.visible, ref S[1849])) && J.T(J.M(J.A("hunt", "boss", "lit"), N.includes, ref S[1850], J.Get(J.Get(self, N.eel, ref S[1851]), N.mode, ref S[1852]))))) { _ = J.C(consider_426, J.Get(J.Get(self, N.eh, ref S[1853]), N.position, ref S[1854]), (J.T(J.Get(J.Get(self, N.boat, ref S[1855]), N.on, ref S[1856])) ? 2.2d : 0.35d));
}
}
if ((J.T(water_428) && (J.Gn(self, N.blowT, ref S[1858]) <= 0d))) { _ = J.C(consider_426, J.Get(self, N.hole, ref S[1859]), 0.4d);
}
return default(Val);
}
public static Val LowSea_43_gust(Val self) { return default(Val);
}
public static Val LowSea_43_pound(Val self, Val p_429, Val r_430) { _ = J.M(self, N.smash, ref S[1860], p_429, r_430);
return default(Val);
}
public static Val LowSea_43_smash(Val self, Val p_431, Val r_432) { bool hit_433 = default(bool);
hit_433 = false;
_ = J.M(J.Get(self, N.cr, ref S[1861]), N.forEach, ref S[1862], J.F2((_94, q_434, i_435) => { if (((J.T(J.Get(q_434, N.on, ref S[1863])) && (Lib.Hypot((J.Xn(q_434, ref S[1868]) - J.Xn(p_431, ref S[1869])), (J.Zn(q_434, ref S[1870]) - J.Zn(p_431, ref S[1871]))) < J.N(J.Add(r_432, (Val)(0.9d))))) && (Math.Abs((J.N(J.M(J.Get(self, N.sea, ref S[1877]), N.height, ref S[1878], J.X(q_434, ref S[1879]), J.Z(q_434, ref S[1880]))) - J.Yn(p_431, ref S[1881]))) < 2.4d))) { _ = (hit_433 = true);
_ = J.Set(q_434, N.on, ref S[1882], false);
_ = J.Set(q_434, N.t, ref S[1883], 0d);
Val G_436 = J.Get(self, N.G, ref S[1884]);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_input.rumble_8(0.35d, 0.3d, 80d);
_ = J.M(v_28, N.set, ref S[1885], J.X(q_434, ref S[1886]), (J.Yn(p_431, ref S[1887]) + 0.6d), J.Z(q_434, ref S[1888]));
_ = M_fx.burst_22(v_28, J.O(L22, 28d, 13146200d, 8d, 0.7d, 0.5d, 3d));
{ double k_437 = 0d;
for (; (k_437 < 2d); k_437++) { { _ = J.M(J.Get(G_436, N.motes, ref S[1889]), N.add, ref S[1890], J.M(v2_29, N.set, ref S[1891], ((J.Xn(q_434, ref S[1892]) + Lib.Random()) - 0.5d), (J.Yn(M_world.REED_119, ref S[1893]) + 1.4d), ((J.Zn(q_434, ref S[1894]) + Lib.Random()) - 0.5d)), false);
} } }
_ = J.Set(self, N.smashed, ref S[1896], ((J.T(out double t106, J.Gn(self, N.smashed, ref S[1895])) ? t106 : 0d) + 1d));
if ((J.Gn(self, N.smashed, ref S[1897]) == 6d)) { _ = J.M(self, N.call, ref S[1898], "cobb", "Those crates were my spares!", 3.5d);
}
}
return default(Val);
}));
return (Val)(hit_433);
}
public static Val LowSea_43_goals(Val self, Val level_438) { Val S_439 = J.Get(self, N.S, ref S[1899]);
Val rows_440 = J.A();
if (!J.Eq(level_438, (Val)("reed"))) { return Val.Null;
}
if (!J.T(J.Get(S_439, N.open, ref S[1900]))) { _ = J.M(rows_440, N.push, ref S[1901], J.O(L28, "boats", "Bring the boats home", J.M(J.Get(S_439, N.home, ref S[1902]), N.reduce, ref S[1903], J.F2((_96, a_441, c_442) => J.Add(a_441, c_442)), 0d), 4d));
}
{ Arr t107 = J.It(J.M(J.Get(J.Get(self, N.G, ref S[1904]), N.missions, ref S[1905]), N.rows, ref S[1906], "reed")); for (int it107 = 0; it107 < t107.n; it107++) { Val r_443 = t107.a[it107];
{ if ((J.T(J.Get(S_439, N.open, ref S[1907])) || !J.T(J.M(Lib.Regex("boats", ""), N.test, ref S[1908], J.Get(r_443, N.t, ref S[1909]))))) { _ = J.M(rows_440, N.push, ref S[1910], r_443);
}
} } }
return J.O(L29, "The Lantern Sea", rows_440);
}
public static Val LowSea_43_next(Val self) { Val p_445 = default(Val);
Val S_444 = J.Get(self, N.S, ref S[1911]);
p_445 = J.Get(J.Get(J.Get(self, N.G, ref S[1912]), N.player, ref S[1913]), N.pos, ref S[1914]);
if (!J.T(J.Get(S_444, N.open, ref S[1915]))) { if (J.T(J.Len(J.Get(self, N.chain, ref S[1916])))) { return J.O(L30, "Lead them back to the harbour", on_34(J.X(DOCK_38, ref S[1917]), J.Z(DOCK_38, ref S[1918])), "reed");
}
Val b_446 = J.At(J.M(J.M(J.Get(self, N.lost, ref S[1919]), N.filter, ref S[1920], J.F1((_98, q_447) => (Val)(J.Eq(J.Get(q_447, N.state, ref S[1921]), (Val)("adrift"))))), N.sort, ref S[1922], J.F2((_99, a_448, c_449) => (Val)((J.N(J.M(J.Get(a_448, N.pos, ref S[1923]), N.distanceTo, ref S[1924], p_445)) - J.N(J.M(J.Get(c_449, N.pos, ref S[1925]), N.distanceTo, ref S[1926], p_445)))))), 0d);
return J.O(L30, "Sail out to the lost boats", (J.NN(out Val t108, b_446) ? J.Get(t108, N.pos, ref S[1927]) : default(Val)), "reed");
}
if (!J.T(J.Get(S_444, N.race, ref S[1928]))) { return J.O(L30, "Race Cobb round the buoys", J.Get(J.Get(J.Get(self, N.a, ref S[1929]), N.cobb, ref S[1930]), N.pos, ref S[1931]), "reed");
}
if (!J.T(J.Get(S_444, N.eel, ref S[1932]))) { return (J.T(J.Get(J.Get(self, N.far, ref S[1933]), N.lit, ref S[1934])) ? J.O(L30, "Lead the Slick through the light", J.Get(J.Get(self, N.eel, ref S[1935]), N.pos, ref S[1936]), "reed") : J.O(L30, "Light the Far Lamp", J.Get(self, N.top, ref S[1937]), "reed"));
}
if (!J.T((J.NN(out Val t109, J.Get(J.Get(J.Get(self, N.G, ref S[1938]), N.state, ref S[1939]), N.solved, ref S[1940])) ? J.GetK(t109, "m-reed-whale") : default(Val)))) { return J.O(L30, "Find Humble", J.Get(self, N.wp, ref S[1941]), "reed");
}
return Val.Null;
}
public static Val LowSea_43_update(Val self, Val dt_450) { Val q_457 = default(Val);
Val M_461 = default(Val);
Val L_462 = default(Val);
Val G_451 = J.Get(self, N.G, ref S[1942]);
Val S_452 = J.Get(self, N.S, ref S[1943]);
Val pl_453 = J.Get(G_451, N.player, ref S[1944]);
bool here_454 = J.Eq(J.Get(G_451, N.level, ref S[1945]), (Val)("reed"));
if ((!here_454 && !J.Eq(J.Get(G_451, N.level, ref S[1946]), (Val)("road-reed")))) { if (J.T(J.Get(J.Get(self, N.boat, ref S[1947]), N.on, ref S[1948]))) { _ = J.M(J.Get(self, N.boat, ref S[1949]), N.leave, ref S[1950], false);
}
if (((((J.Eq(J.Get(G_451, N.level, ref S[1951]), (Val)("mist")) && J.T(J.Get(J.Get(G_451, N.state, ref S[1952]), N.heart2, ref S[1953]))) && !J.T(J.Get(S_452, N.met, ref S[1954]))) && !J.T(J.Get(J.Get(self, N.said, ref S[1955]), N.fish, ref S[1956]))) && !J.T(J.Get(G_451, N.cut, ref S[1957])))) { Val w_463 = (J.T(out Val t110, J.Get(self, N.way, ref S[1958])) ? t110 : (Val)J.Set(self, N.way, ref S[1964], (J.NN(out Val t111, J.M(J.Get(G_451, N.roadVents, ref S[1959]), N.find, ref S[1960], J.F1((_101, q_464) => (Val)(J.Eq(J.Get(J.Get(q_464, N.road, ref S[1961]), N.to, ref S[1962]), (Val)("reed")))))) ? J.Get(t111, N.pos, ref S[1963]) : default(Val))));
if ((J.T(w_463) && (Lib.Hypot((J.Xn(w_463, ref S[1971]) - J.Xn(J.Get(pl_453, N.pos, ref S[1972]), ref S[1973])), (J.Zn(w_463, ref S[1974]) - J.Zn(J.Get(pl_453, N.pos, ref S[1975]), ref S[1976]))) < 60d))) { _ = J.Set(J.Get(self, N.said, ref S[1978]), N.fish, ref S[1979], 1d);
_ = J.M(self, N.call, ref S[1980], "Wren", "There's a harbour out east. They used to send us fish every week, and then one day they just stopped.", 5d);
}
}
return default(Val);
}
_ = J.Set(self, N.t, ref S[1982], J.Add(J.Get(self, N.t, ref S[1981]), dt_450));
_ = J.M(J.Get(self, N.sea, ref S[1983]), N.update, ref S[1984], dt_450);
if ((here_454 && !J.T(J.Get(S_452, N.met, ref S[1985])))) { _ = J.Set(S_452, N.met, ref S[1986], 1d);
_ = J.M(G_451, N.save, ref S[1987]);
}
Val ox_455 = J.M(J.Get(self, N.wpf, ref S[1988]), N.map, ref S[1989], J.F1((_102, f_465) => J.A(J.X(f_465, ref S[1990]), (J.NN(out Val t113, J.Get(f_465, N.zw, ref S[1991])) ? J.N(t113) : 0d), J.Get(f_465, N.top, ref S[1992]))));
Val riding_456 = J.M(J.Get(self, N.wpf, ref S[1993]), N.includes, ref S[1994], J.Get(pl_453, N.standingOn, ref S[1995]));
_ = J.Set(self, N.blowT, ref S[1997], Lib.Max(0d, (J.Gn(self, N.blowT, ref S[1996]) - J.N(dt_450))));
_ = J.M(self, N.moveW, ref S[1998], dt_450, (J.T(riding_456) ? 5d : 3.6d), ox_455);
_ = J.Set(J.Get(J.Get(self, N.tail, ref S[2002]), N.rotation, ref S[2003]), N.x, ref S[2004], (Lib.Sin((J.N(J.Get(self, N.t, ref S[2001])) * 1.1d)) * 0.22d));
_ = J.M(J.Get(self, N.fins, ref S[2005]), N.forEach, ref S[2006], J.F2((_103, f_466, i_467) => { _ = J.Set(J.Get(f_466, N.rotation, ref S[2009]), N.z, ref S[2010], (((J.T(i_467) ? 1d : (-1d)) * Lib.Sin((J.N(J.Get(self, N.t, ref S[2008])) * 0.9d))) * 0.2d));
return default(Val);
}));
q_457 = J.Get(pl_453, N.pos, ref S[2011]);
Val dep_458 = J.M(J.Get(self, N.sea, ref S[2012]), N.depth, ref S[2013], J.X(q_457, ref S[2014]), J.Z(q_457, ref S[2015]));
Val y_459 = J.M(J.Get(self, N.sea, ref S[2016]), N.height, ref S[2017], J.X(q_457, ref S[2018]), J.Z(q_457, ref S[2019]));
bool wet_460 = ((((here_454 && !J.T(J.Get(G_451, N.hang, ref S[2020]))) && !J.T((J.NN(out Val t116, J.Get(G_451, N.ray, ref S[2021])) ? J.Get(t116, N.riding, ref S[2022]) : default(Val)))) && (J.N(dep_458) > 1.1d)) && (Lib.Hypot((J.Xn(q_457, ref S[2027]) - J.Xn(M_world.REED_119, ref S[2028])), (J.Zn(q_457, ref S[2029]) - J.Zn(M_world.REED_119, ref S[2030]))) < 146d));
if (!J.T(J.Get(self, N.swim, ref S[2031]))) { _ = J.M(J.Get(G_451, N.platforms, ref S[2032]), N.push, ref S[2033], J.Set(self, N.swim, ref S[2034], J.O(L31, 0d, 0d, 0d, (-999d), (-1000d), true, true)));
}
if (wet_460) { _ = Lib.Object_assign(J.Get(self, N.swim, ref S[2035]), J.O(L13, J.X(q_457, ref S[2036]), J.Z(q_457, ref S[2037]), 2.4d, (J.N(y_459) - 0.85d), (J.N(y_459) - 1.2d)));
if ((J.Yn(q_457, ref S[2039]) < (J.N(y_459) - 1.1d))) { _ = J.Set(q_457, N.y, ref S[2040], (J.N(y_459) - 0.85d));
_ = J.Set(J.Get(pl_453, N.vel, ref S[2044]), N.y, ref S[2045], Lib.Max(0d, J.Yn(J.Get(pl_453, N.vel, ref S[2042]), ref S[2043])));
}
if (J.Eq(J.Get(pl_453, N.standingOn, ref S[2046]), J.Get(self, N.swim, ref S[2047]))) { _ = J.Set(G_451, N.sandMul, ref S[2048], 0.55d);
if (!J.T(J.Get(self, N.wasIn, ref S[2049]))) { _ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.M(J.M(v_28, N.copy, ref S[2050], q_457), N.setY, ref S[2051], y_459), J.O(L22, 34d, 15006463d, 6d, 0.7d, 0.5d, 4d));
}
_ = J.Set(self, N.wasIn, ref S[2052], true);
if ((Lib.Random() < (J.N(dt_450) * 12d))) { _ = M_fx.spawn_19(J.M(v_28, N.set, ref S[2053], (J.Xn(q_457, ref S[2054]) + ((Lib.Random() - 0.5d) * 1.4d)), J.Add(y_459, (Val)(0.1d)), (J.Zn(q_457, ref S[2055]) + ((Lib.Random() - 0.5d) * 1.4d))), J.O(L26, 0d, 1.4d, 0d), J.O(L32, 15006463d, 0.5d, 0.35d));
}
} else if (J.T(J.Get(self, N.wasIn, ref S[2056]))) { _ = J.Set(self, N.wasIn, ref S[2057], false);
_ = J.Set(G_451, N.sandMul, ref S[2058], 1d);
}

} else { _ = J.Set(J.Get(self, N.swim, ref S[2060]), N.top, ref S[2061], (-999d));
_ = J.Set(J.Get(self, N.swim, ref S[2063]), N.bottom, ref S[2064], (-1000d));
if (J.T(J.Get(self, N.wasIn, ref S[2065]))) { _ = J.Set(self, N.wasIn, ref S[2066], false);
_ = J.Set(G_451, N.sandMul, ref S[2067], 1d);
}
}
_ = J.M(J.Get(self, N.boat, ref S[2068]), N.update, ref S[2069], dt_450, J.Get(self, N.wasIn, ref S[2070]));
if (J.T(J.Get(self, N.race, ref S[2071]))) { _ = J.M(self, N.raceStep, ref S[2072], dt_450);
}
_ = J.M(self, N.boats, ref S[2073], dt_450);
_ = J.M(self, N.eelStep, ref S[2074], dt_450);
if ((J.T(J.Get(J.Get(self, N.boat, ref S[2075]), N.on, ref S[2076])) && (J.N(J.Get(J.Get(self, N.boat, ref S[2079]), N.sp, ref S[2080])) > 6d))) { _ = J.M(self, N.smash, ref S[2081], J.Get(J.Get(self, N.boat, ref S[2082]), N.pos, ref S[2083]), 1.6d);
}
M_461 = (Val)new Three.Matrix4();
_ = J.M(J.Get(self, N.cr, ref S[2084]), N.forEach, ref S[2085], J.F2((_104, c_468, i_469) => { if (((!J.T(J.Get(c_468, N.on, ref S[2086])) && (J.N(J.Set(c_468, N.t, ref S[2090], J.Add(J.Get(c_468, N.t, ref S[2089]), dt_450))) > 50d)) && (Lib.Hypot((J.Xn(c_468, ref S[2095]) - J.Xn(q_457, ref S[2096])), (J.Zn(c_468, ref S[2097]) - J.Zn(q_457, ref S[2098]))) > 45d))) { _ = J.Set(c_468, N.on, ref S[2099], true);
}
Val h_470 = J.M(J.Get(self, N.sea, ref S[2100]), N.height, ref S[2101], J.X(c_468, ref S[2102]), J.Z(c_468, ref S[2103]));
double k_471 = (J.T(J.Get(c_468, N.on, ref S[2104])) ? 1d : 0.001d);
_ = J.M(M_461, N.makeRotationFromEuler, ref S[2105], J.M(eu_45, N.set, ref S[2106], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2107])) * 1.3d)), i_469))) * 0.14d), (J.Yn(c_468, ref S[2108]) + (J.N(J.Get(self, N.t, ref S[2109])) * 0.05d)), (Lib.Cos(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2110])) * 1.1d)), i_469))) * 0.14d)));
_ = J.M(M_461, N.scale, ref S[2111], J.M(v_28, N.set, ref S[2112], k_471, k_471, k_471));
_ = J.M(M_461, N.setPosition, ref S[2113], J.X(c_468, ref S[2114]), h_470, J.Z(c_468, ref S[2115]));
_ = J.M(J.Get(self, N.crM, ref S[2116]), N.setMatrixAt, ref S[2117], i_469, M_461);
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.crM, ref S[2120]), N.instanceMatrix, ref S[2121]), N.needsUpdate, ref S[2122], true);
_ = J.M(J.Get(self, N.gt, ref S[2123]), N.forEach, ref S[2124], J.F2((_105, c_472, i_473) => { _ = J.M(M_461, N.makeRotationFromEuler, ref S[2125], J.M(eu_45, N.set, ref S[2126], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2127])) * 1.5d)), i_473))) * 0.16d), i_473, (Lib.Cos(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2128])) * 1.2d)), i_473))) * 0.16d)));
_ = J.M(M_461, N.setPosition, ref S[2129], J.X(c_472, ref S[2130]), J.M(J.Get(self, N.sea, ref S[2131]), N.height, ref S[2132], J.X(c_472, ref S[2133]), J.Z(c_472, ref S[2134])), J.Z(c_472, ref S[2135]));
_ = J.M(J.Get(self, N.gM, ref S[2136]), N.setMatrixAt, ref S[2137], i_473, M_461);
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.gM, ref S[2140]), N.instanceMatrix, ref S[2141]), N.needsUpdate, ref S[2142], true);
{ Arr t122 = J.It(J.Get(self, N.rp, ref S[2143])); for (int it122 = 0; it122 < t122.n; it122++) { Val r_474 = t122.a[it122];
{ _ = J.Set(J.Get(J.Get(r_474, N.m, ref S[2153]), N.position, ref S[2154]), N.y, ref S[2155], ((J.N(J.M(J.Get(self, N.sea, ref S[2146]), N.height, ref S[2147], J.X(J.Get(r_474, N.p, ref S[2148]), ref S[2149]), J.Z(J.Get(r_474, N.p, ref S[2150]), ref S[2151]))) * 0.6d) + (J.Yn(M_world.REED_119, ref S[2152]) * 0.4d)));
} } }
if ((J.T(J.Get(J.Get(self, N.heart, ref S[2156]), N.awake, ref S[2157])) && (J.N(J.Get(J.Get(self, N.heart, ref S[2160]), N.wave, ref S[2161])) < 250d))) { _ = J.Set(J.Get(self, N.heart, ref S[2165]), N.wave, ref S[2166], Lib.Min(250d, J.N(J.Add(J.Get(J.Get(self, N.heart, ref S[2163]), N.wave, ref S[2164]), (Val)((J.N(dt_450) * 38d))))));
}
_ = J.M(J.Get(J.Get(self, N.stern, ref S[2167]), N.pos, ref S[2168]), N.copy, ref S[2169], J.Get(J.Get(self, N.boat, ref S[2170]), N.pos, ref S[2171]));
_ = J.M(J.Get(J.Get(self, N.stern, ref S[2172]), N.top, ref S[2173]), N.copy, ref S[2174], J.Get(J.Get(self, N.boat, ref S[2175]), N.pos, ref S[2176]));
_ = J.Set(J.Get(self, N.stern, ref S[2180]), N.r, ref S[2181], (J.T(J.Get(J.Get(self, N.boat, ref S[2178]), N.on, ref S[2179])) ? 15d : 7d));
_ = J.M(J.Get(J.Get(self, N.wm, ref S[2182]), N.color, ref S[2183]), N.lerp, ref S[2184], J.M(v3c_46, N.set, ref S[2185], (J.T(J.Get(S_452, N.open, ref S[2186])) ? 16764792d : 2763318d)), Lib.Min(1d, J.N(dt_450)));
{ Arr t126 = J.It(J.Get(self, N.wins, ref S[2187])); for (int it126 = 0; it126 < t126.n; it126++) { Val g_475 = t126.a[it126];
{ _ = J.M(J.Get(g_475, N.scale, ref S[2188]), N.setScalar, ref S[2189], (J.T(J.Get(S_452, N.open, ref S[2190])) ? 3.6d : 0.01d));
} } }
_ = J.M(J.Get(J.Get(self, N.lg, ref S[2191]), N.scale, ref S[2192]), N.setScalar, ref S[2193], (2d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2194])) * 8d)) * 0.15d)));
L_462 = J.Get(self, N.far, ref S[2195]);
if (J.T(J.Get(L_462, N.lit, ref S[2196]))) { _ = J.Set(L_462, N.grow, ref S[2198], Lib.Min(1d, J.N(J.Add(J.Get(L_462, N.grow, ref S[2197]), (Val)((J.N(dt_450) * 0.7d))))));
}
_ = J.Set(self, N.beamA, ref S[2200], wrap_31((J.Gn(self, N.beamA, ref S[2199]) + (J.N(dt_450) * 0.62d))));
_ = J.M(J.Get(J.Get(self, N.fg, ref S[2201]), N.scale, ref S[2202]), N.setScalar, ref S[2203], (J.T(J.Get(L_462, N.lit, ref S[2204])) ? ((7d * J.N(J.Get(L_462, N.grow, ref S[2205]))) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2206])) * 9d)) * 0.3d)) : 0.01d));
_ = J.M(J.Get(self, N.beams, ref S[2207]), N.forEach, ref S[2208], J.F2((_106, b_476, i_477) => { _ = J.Set(b_476, N.visible, ref S[2210], J.Get(L_462, N.lit, ref S[2209]));
_ = J.M(J.Get(b_476, N.rotation, ref S[2211]), N.set, ref S[2212], 0.12d, (J.Gn(self, N.beamA, ref S[2213]) + (J.N(i_477) * Math.PI)), 0d, "YXZ");
_ = J.Set(J.Get(b_476, N.material, ref S[2216]), N.opacity, ref S[2217], (0.3d * J.N(J.Get(L_462, N.grow, ref S[2215]))));
return default(Val);
}));
if (((J.Gn(self, N.snuffT, ref S[2219]) > 0d) && (J.Set(self, N.snuffT, ref S[2223], (J.Gn(self, N.snuffT, ref S[2222]) - J.N(dt_450))) <= 0d))) { _ = J.Set(L_462, N.lit, ref S[2224], false);
_ = J.Set(L_462, N.grow, ref S[2225], 0d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[2226]), J.O(L21, 60d, 9399551d, 8d, 1d, 0.8d));
_ = J.M(self, N.call, ref S[2227], "linnet", "That eel does this every time! Bring the lost boats home first, then we'll deal with it!", 5d);
}
if (((J.Gn(self, N.openT, ref S[2229]) > 0d) && (J.Set(self, N.openT, ref S[2233], (J.Gn(self, N.openT, ref S[2232]) - J.N(dt_450))) <= 0d))) { if ((J.T(J.Get(G_451, N.celeb, ref S[2234])) || J.T(J.Get(self, N.race, ref S[2235])))) { _ = J.Set(self, N.openT, ref S[2236], 0.1d);
} else { _ = J.M(self, N.open, ref S[2237]);
}
}
if (((J.Gn(self, N.endT, ref S[2239]) > 0d) && (J.Set(self, N.endT, ref S[2243], (J.Gn(self, N.endT, ref S[2242]) - J.N(dt_450))) <= 0d))) { if (J.T(J.Get(G_451, N.celeb, ref S[2244]))) { _ = J.Set(self, N.endT, ref S[2245], 0.1d);
} else { _ = J.M(self, N.letter, ref S[2246]);
}
}
if ((((((here_454 && !J.T((J.NN(out Val t128, J.Get(J.Get(G_451, N.state, ref S[2247]), N.solved, ref S[2248])) ? J.GetK(t128, "m-reed-whale") : default(Val)))) && J.T(J.Get(pl_453, N.grounded, ref S[2249]))) && !J.T(J.Get(G_451, N.hang, ref S[2250]))) && (Lib.Hypot((J.Xn(q_457, ref S[2259]) - J.Xn(J.Get(self, N.crown, ref S[2260]), ref S[2261])), (J.Zn(q_457, ref S[2262]) - J.Zn(J.Get(self, N.crown, ref S[2263]), ref S[2264]))) < J.Gn(J.Get(M_world.REED_119, N.needle, ref S[2265]), N.r, ref S[2266]))) && (Math.Abs((J.Yn(q_457, ref S[2270]) - J.Yn(J.Get(self, N.crown, ref S[2271]), ref S[2272]))) < 1d))) { _ = J.M(self, N.win, ref S[2273], "whale", J.M(J.M(J.Get(self, N.crown, ref S[2274]), N.clone, ref S[2275]), N.add, ref S[2276], J.M(v_28, N.set, ref S[2277], 0d, 1.8d, 0d)));
}
if ((here_454 && (Lib.Hypot((J.Xn(q_457, ref S[2284]) - J.Xn(J.Get(self, N.wp, ref S[2285]), ref S[2286])), (J.Zn(q_457, ref S[2287]) - J.Zn(J.Get(self, N.wp, ref S[2288]), ref S[2289]))) < 34d))) { _ = J.M(self, N.once, ref S[2290], "humble", "Linnet", "That's Humble the whale! Don't worry, she's friendly. She was here before the harbour was.", 5d);
_ = J.Set(self, N.songT, ref S[2292], ((J.T(out double t129, J.Gn(self, N.songT, ref S[2291])) ? t129 : 0d) - J.N(dt_450)));
if ((J.Gn(self, N.songT, ref S[2294]) <= 0d)) { _ = J.Set(self, N.songT, ref S[2295], 9d);
_ = M_audio.bell_26((Val)((-17d)), 0.5d);
_ = Lib.setTimeout(J.F0((_107) => M_audio.bell_26((Val)((-12d)), 0.35d)), 700d);
_ = Lib.setTimeout(J.F0((_108) => M_audio.bell_26((Val)((-14d)), 0.4d)), 1500d);
}
}
if (((((here_454 && !J.T(J.Get(S_452, N.open, ref S[2296]))) && J.T(J.Get(pl_453, N.grounded, ref S[2297]))) && !J.T(J.Get(J.Get(self, N.said, ref S[2298]), N.come, ref S[2299]))) && (Lib.Hypot((J.Xn(q_457, ref S[2308]) - J.Xn(J.Get(J.Get(self, N.spot, ref S[2309]), N.linnet, ref S[2310]), ref S[2311])), (J.Zn(q_457, ref S[2312]) - J.Zn(J.Get(J.Get(self, N.spot, ref S[2313]), N.linnet, ref S[2314]), ref S[2315]))) < 34d))) { _ = J.Set(J.Get(self, N.said, ref S[2317]), N.come, ref S[2318], 1d);
_ = J.M(self, N.call, ref S[2319], "linnet", "Eleven here, four missing. Eleven here, four missing.", 4.5d);
}
{ Arr t131 = J.Walk(J.Get(self, N.a, ref S[2320])); for (int it131 = 0; it131 < t131.n; it131++) { string id_478 = J.S(t131.a[it131]);
{ Val a_479 = J.GetK(J.Get(self, N.a, ref S[2321]), id_478);
if ((Lib.Hypot((J.Xn(J.Get(a_479, N.pos, ref S[2328]), ref S[2329]) - J.Xn(q_457, ref S[2330])), (J.Zn(J.Get(a_479, N.pos, ref S[2331]), ref S[2332]) - J.Zn(q_457, ref S[2333]))) < 90d)) { _ = J.M(a_479, N.update, ref S[2334], dt_450, G_451);
}
} } }
return default(Val);
}
public static Val LowSea_43_moveW(Val self, Val dt_480, Val sp_481, Val was_482) { double s_483 = default(double);
double c_484 = default(double);
double d_485 = default(double);
_ = J.Set(self, N.wu, ref S[2337], ((J.Gn(self, N.wu, ref S[2335]) + ((J.N(sp_481) * J.N(dt_480)) / J.N(J.Get(self, N.wl, ref S[2336])))) % 1d));
_ = J.M(self, N.moveWhale, ref S[2338], dt_480, 0d);
s_483 = Lib.Sin(J.Gn(self, N.wyaw, ref S[2339]));
c_484 = Lib.Cos(J.Gn(self, N.wyaw, ref S[2340]));
d_485 = Lib.Max(J.N(dt_480), 0.001d);
_ = J.M(J.Get(self, N.wpf, ref S[2341]), N.forEach, ref S[2342], J.F2((_110, f_486, i_487) => { double x_488 = (J.Xn(J.Get(self, N.wp, ref S[2343]), ref S[2344]) + (s_483 * J.N(J.Get(f_486, N.l, ref S[2345]))));
double z_489 = (J.Zn(J.Get(self, N.wp, ref S[2346]), ref S[2347]) + (c_484 * J.N(J.Get(f_486, N.l, ref S[2348]))));
double top_490 = (J.N(J.M(self, N.back, ref S[2349], x_488, z_489)) - 0.12d);
_ = J.Set(f_486, N.vx, ref S[2350], ((x_488 - J.N(J.At(J.GetK(was_482, i_487), 0d))) / d_485));
_ = J.Set(f_486, N.vz, ref S[2351], ((z_489 - J.N(J.At(J.GetK(was_482, i_487), 1d))) / d_485));
_ = J.Set(f_486, N.vy, ref S[2352], Lib.Max((-4d), Lib.Min(4d, ((top_490 - J.N(J.At(J.GetK(was_482, i_487), 2d))) / d_485))));
if ((Math.Abs(J.Gn(f_486, N.vx, ref S[2354])) > 40d)) { _ = J.Set(f_486, N.vx, ref S[2356], J.Set(f_486, N.vz, ref S[2355], 0d));
}
_ = J.Set(f_486, N.x, ref S[2357], x_488);
_ = J.Set(f_486, N.z, ref S[2358], z_489);
_ = J.Set(f_486, N.zw, ref S[2359], z_489);
_ = J.Set(f_486, N.top, ref S[2360], top_490);
_ = J.Set(f_486, N.bottom, ref S[2361], (top_490 - 0.5d));
return default(Val);
}));
return default(Val);
}
public static double wrap_31(double a_47) => Lib.Atan2(Lib.Sin(a_47), Lib.Cos(a_47));
public static Val rng_32(double s_48) => J.F0((_113) => (Val)(((s_48 = ((s_48 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val at_33(Val x_49, Val z_50, double up_51) => (Val)new Three.Vector3(J.Add(J.X(M_world.REED_119, ref S[2362]), x_49), ((J.Yn(M_world.REED_119, ref S[2363]) + M_world.reedH_120(x_49, z_50)) + up_51), J.Add(J.Z(M_world.REED_119, ref S[2364]), z_50));
public static Val on_34(Val x_52, Val z_53) => (Val)new Three.Vector3(J.Add(J.X(M_world.REED_119, ref S[2365]), x_52), J.Y(M_world.REED_119, ref S[2366]), J.Add(J.Z(M_world.REED_119, ref S[2367]), z_53));
}
}
