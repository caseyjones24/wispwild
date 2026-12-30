// Written by unity/tools/translate from src/fair.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_fair {
static readonly Site[] S = new Site[1922];
static readonly Lit L0 = new Lit(N.juniper, N.agnes, N.bram, N.wren, N.nell, N.moss, N.tully, N.fitch, N.dot, N.linnet, N.cobb, N.hesper, N.marl, N.perrin, N.tibbs, N.nettie);
static readonly Lit L1 = new Lit(N.R, N.speed, N.heart, N.title, N.names);
static readonly Lit L2 = new Lit(N.k, N.name, N.at);
static readonly Lit L3 = new Lit(N.k, N.name, N.open, N.at);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.bounce);
static readonly Lit L6 = new Lit(N.color);
static readonly Lit L7 = new Lit(N.p, N.t, N.sd);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L9 = new Lit(N.u, N.sp, N.y, N.vy, N.on, N.wait, N.n);
static readonly Lit L10 = new Lit(N.p, N.u, N.m, N.gl, N.lit, N.col);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L12 = new Lit(N.s, N.l, N.d, N.t);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vy, N.vz);
static readonly Lit L14 = new Lit(N.m, N.P, N.i);
static readonly Lit L15 = new Lit(N.y, N.v);
static readonly Lit L16 = new Lit(N.yaw, N.up);
static readonly Lit L17 = new Lit(N.color, N.emissive, N.transparent, N.opacity);
static readonly Lit L18 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.vy, N.bounce);
static readonly Lit L19 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L20 = new Lit(N.y, N.x, N.z, N.vx, N.vz, N.n, N.t);
static readonly Lit L21 = new Lit(N.g, N.got);
static readonly Lit L22 = new Lit(N.map, N.color, N.size, N.transparent, N.depthWrite, N.blending, N.fog);
static readonly Lit L23 = new Lit(N.m, N.tgt, N.t, N.life, N.S);
static readonly Lit L24 = new Lit(N.x, N.y, N.z);
static readonly Lit L25 = new Lit(N.color, N.life, N.size);
static readonly Lit L26 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L27 = new Lit(N.html, N.act);
static readonly Lit L28 = new Lit(N.t, N.at, N.lv);
public static Val v_20;
public static Val v2_21;
public static Val v3_22;
public static double TAU_23;
public static Val WHEEL_28;
public static Val STRIKE_29;
public static Val GUN_30;
public static Val JELLY_31;
public static Val BIG_32;
public static Val BULB_33;
public static Val FOLK_34;
public static Val TALK_35;
public static Val HATS_36;
public static readonly Cls Fair_37 = new Cls("Fair");
public static double SHOT_38;
public static double HAT_Y_39;
public static double HAT_Z_40;
static Arr kept83;
static Arr kept84;
static Arr kept85;
static Arr kept86;
static Arr kept87;
static Arr kept88;
static Arr kept89;
static Arr kept90;
static Arr kept91;
static Arr kept92;
static Arr kept93;
static Arr kept94;
static Arr kept95;
static Arr kept96;
static Arr kept97;
static Arr kept98;
static Arr kept99;
static Val at_27_c; public static Val at_27_v { get { if (!J.NN(at_27_c)) at_27_c = J.F3((_, a0, a1, a2) => at_27(a0, a1, a2)); return at_27_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_20 = default(Val); v2_21 = default(Val); v3_22 = default(Val); TAU_23 = default(double); WHEEL_28 = default(Val); STRIKE_29 = default(Val); GUN_30 = default(Val); JELLY_31 = default(Val); BIG_32 = default(Val); BULB_33 = default(Val); FOLK_34 = default(Val); TALK_35 = default(Val); HATS_36 = default(Val); SHOT_38 = default(double); HAT_Y_39 = default(double); HAT_Z_40 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_beasts.Init();
M_kin.Init();
M_land.Init();
M_hare.Init();
M_house.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_20 = (Val)new Three.Vector3();
v2_21 = (Val)new Three.Vector3();
v3_22 = (Val)new Three.Vector3();
TAU_23 = (Math.PI * 2d);
WHEEL_28 = J.A(52d, (-22d), 14d);
STRIKE_29 = J.A(31d, (-8d));
GUN_30 = J.A((-60d), (-22d));
JELLY_31 = J.A(2d, (-60d));
BIG_32 = J.A(0d, (-34d));
BULB_33 = J.A(16765040d, 16747120d, 10148095d, 12120208d, 16754912d);
FOLK_34 = J.A(J.A("juniper", 4d, (-26d)), J.A("agnes", 7d, (-25d)), J.A("bram", 26d, 0d), J.A("wren", (-20d), 14d), J.A("nell", (-52d), (-14d)), J.A("moss", 10d, 14d), J.A("tully", (-26d), 2d, "wick"), J.A("fitch", 20d, 50d, "wick"), J.A("dot", (-10d), 24d, "wick"), J.A("linnet", 44d, (-8d), "reed"), J.A("cobb", (-30d), (-14d), "reed"), J.A("hesper", 16d, (-18d), "reed"), J.A("marl", (-12d), (-8d), "down"), J.A("perrin", (-46d), (-22d), "down"), J.A("tibbs", 14d, 32d, "holl"), J.A("nettie", (-8d), 8d, "holl"));
TALK_35 = J.O(L0, J.F1((_1, S_49) => (J.T(J.Get(S_49, N.big, ref S[0])) ? J.A(J.A("I could see you smiling the whole way up!", "I've still got a bit of fire left. I'm going to see if anybody needs it."), J.A("Mom says it's bedtime. She's been saying that since yesterday.")) : J.A(J.A("They asked me to light the big firework! I've been carrying this around all day, and I'm so scared I'll drop it.", "Go and have some fun on the rides first. I don't want to light it while people are still queuing.")))), J.F0((_2) => J.A(J.A("I've been holding on to Juniper's hood ever since we got here. She hasn't noticed yet."), J.A("She's had two dinners today. I made sure of it."))), J.F1((_3, S_50) => (J.T(J.Get(S_50, N.strong, ref S[1])) ? J.A(J.A("You hit it so hard that the bell broke! I'm not climbing up there to fix it."), J.A("You broke it! Good. That machine's been laughing at me all day.")) : J.A(J.A("You have to hit that pad hard enough to ring the bell. I've been trying all afternoon, and the best I've got is \"Turnip\".", "Being strong won't help. You need to come down on it from really high up. Have you been on the wheel yet?")))), J.F0((_4) => J.A(J.A("I've lent out half my stall today, and I'm not even charging for it. Don't tell anyone, I've got a reputation."), J.A("I just ate something on a stick. I'm not completely sure it was food."))), J.F1((_5, S_51) => (J.T(J.Get(S_51, N.jelly, ref S[2])) ? J.A(J.A("You went straight into the jelly! I heard the splat from here!"), J.A("Moss had a turn in the cannon. He didn't say a word the whole way over.")) : J.A(J.A("Come on, get in! It's perfectly safe! It's only a cannon!", "The jelly keeps moving, so don't aim at it. Aim at where it's going to be.")))), J.F0((_6) => J.A(J.A("It's very loud, it's very bright, and people keep hugging me.", "I'm actually having a really nice time."), J.A("Somebody gave me a balloon. Nobody's ever given me a balloon before."))), J.F0((_7) => J.A(J.A("You can have seeded, plain, or on fire. The on-fire ones were an accident, but now everyone wants one."))), J.F1((_8, S_52) => (J.T(J.Get(S_52, N.dip, ref S[3])) ? J.A(J.A("Go again! There are three gaps in the track. I counted!"), J.A("I'm too short to ride it. I wrote the height rule myself, and I'm too short. It's so unfair!")) : J.A(J.A("It goes all the way around, but there are bits of track missing, so you have to jump over the gaps!", "See those lanterns along the track? Try to light them all as you go past!")))), J.F0((_9) => J.A(J.A("Pudding's judging the vegetable contest. She's eaten two of the finalists."))), J.F0((_10) => J.A(J.A("Fifty-one, fifty-two! Wait, that man keeps going round and round. I've counted him four times!"), J.A("Everybody's here! Every single person! I'm going to count them all again, just because I can."))), J.F0((_11) => J.A(J.A("I checked over the edge, and there isn't any sea up here. I feel much better now."))), J.F0((_12) => J.A(J.A("I left the big lamp on, and I can see it from the top of the wheel! I've been up nine times to look at it."))), J.F0((_13) => J.A(J.A("What an awful noise! Come and stand next to me, it's even louder here!"))), J.F0((_14) => J.A(J.A("If I sat on your shoulders I'd be tall enough for the cannon. I won't tell anyone if you don't."))), J.F0((_15) => J.A(J.A("Nobody could find their tent, so I've given them all house numbers."), J.A("I've got a letter here for \"whoever comes next\", with no address on it. I think I'll leave it on the gate for them."))), J.F0((_16) => J.A(J.A("Number Nine came with us! She's over by those trees, pretending to be a shed."), J.A("My husband's gone to look for a toilet. I told him to take all the time he needs."))));
HATS_36 = J.A(J.A("dip", "Fitch's spinning cap"), J.A("jelly", "A copper jelly mold"), J.A("strong", "The Mighty Turnip crown"), J.A("big", "Two stars on springs"));
Fair_37.Setup((Val)M_land.Land_6);
Fair_37.ctor = (Fn)J.F1(Fair_37_ctor).o;
Fair_37.Method(N.ready, J.F0(Fair_37_ready));
Fair_37.Method(N.green, J.F0(Fair_37_green));
Fair_37.Method(N.strung, J.F0(Fair_37_strung));
Fair_37.Method(N.dipper, J.F0(Fair_37_dipper));
Fair_37.Method(N.ride, J.F2(Fair_37_ride));
Fair_37.Method(N.off, J.F3(Fair_37_off));
Fair_37.Method(N.boardCart, J.F0(Fair_37_boardCart));
Fair_37.Method(N.roll, J.F1(Fair_37_roll));
Fair_37.Method(N.spill, J.F1(Fair_37_spill));
Fair_37.Method(N.shoot, J.F0(Fair_37_shoot));
Fair_37.Method(N.lanterns, J.F1(Fair_37_lanterns));
Fair_37.Method(N.wheel, J.F0(Fair_37_wheel));
Fair_37.Method(N.turn, J.F1(Fair_37_turn));
Fair_37.Method(N.striker, J.F0(Fair_37_striker));
Fair_37.Method(N.pound, J.F1(Fair_37_pound));
Fair_37.Method(N.puckMove, J.F1(Fair_37_puckMove));
Fair_37.Method(N.cannon, J.F0(Fair_37_cannon));
Fair_37.Method(N.jelly, J.F1(Fair_37_jelly));
Fair_37.Method(N.splat, J.F1(Fair_37_splat));
Fair_37.Method(N.muzzle, J.F1(Fair_37_muzzle));
Fair_37.Method(N.gun, J.F1(Fair_37_gun));
Fair_37.Method(N.rocket, J.F0(Fair_37_rocket));
Fair_37.Method(N.light, J.F0(Fair_37_light));
Fair_37.Method(N.picture, J.F4(Fair_37_picture));
Fair_37.Method(N.skies, J.F1(Fair_37_skies));
Fair_37.Method(N.fireworks, J.F1(Fair_37_fireworks));
Fair_37.Method(N.bang, J.F0(Fair_37_bang));
Fair_37.Method(N.display, J.F0(Fair_37_display));
Fair_37.Method(N.after, J.F0(Fair_37_after));
Fair_37.Method(N.swing, J.F3(Fair_37_swing));
Fair_37.Method(N.cast, J.F1(Fair_37_cast));
Fair_37.Method(N.hats, J.F0(Fair_37_hats));
Fair_37.Method(N.prize, J.F1(Fair_37_prize));
Fair_37.Method(N.wear, J.F0(Fair_37_wear));
Fair_37.Method(N.come, J.F0(Fair_37_come));
Fair_37.Method(N.lines, J.F1(Fair_37_lines));
Fair_37.Method(N.board, J.F1(Fair_37_board));
Fair_37.Method(N.next, J.F0(Fair_37_next));
Fair_37.Method(N.update, J.F1(Fair_37_update));
SHOT_38 = 47d;
HAT_Y_39 = 1.78d;
HAT_Z_40 = 0d;
return default(Val);
}
public static Val Fair_37_ctor(Val self, Val G_53) { _ = M_land.Land_6_ctor(self, G_53, "fair", J.O(L1, 170d, 200d, J.A(0d, 0d), "Morrow Fair", J.O(L0, "Juniper", "Agnes", "Bram", "Wren", "Nell", "Moss", "Tully", "Fitch", "Dot Pobble", "Linnet", "Cobb", "Hesper", "Marl", "Perrin", "Mr Tibbs", "Nettie")));
_ = J.Set(J.Get(self, N.heart, ref S[5]), N.awake, ref S[6], true);
_ = J.Set(J.Get(self, N.heart, ref S[8]), N.wave, ref S[9], 170d);
_ = J.M(self, N.green, ref S[10]);
_ = J.M(self, N.dipper, ref S[11]);
_ = J.M(self, N.wheel, ref S[12]);
_ = J.M(self, N.striker, ref S[13]);
_ = J.M(self, N.cannon, ref S[14]);
_ = J.M(self, N.rocket, ref S[15]);
_ = J.M(self, N.hats, ref S[16]);
_ = J.Set(self, N.spot, ref S[17], (Val)J.O0());
_ = J.Set(self, N.mode, ref S[18], Val.Null);
_ = J.Set(self, N.sky, ref S[19], J.A());
_ = J.M(self, N.shards, ref S[20], J.A(J.O(L2, "dip", "Every lantern on the big dipper", at_27((Val)(18d), (Val)(56d), 2d)), J.O(L2, "jelly", "Into the jelly", at_27((Val)((-52d)), (Val)((-28d)), 2d)), J.O(L2, "strong", "Ring the bell", at_27((Val)(26d), (Val)((-8d)), 2d)), J.O(L3, "big", "The big one", J.F0((_18) => J.M(self, N.ready, ref S[21])), at_27((Val)((-6d)), (Val)((-28d)), 2d))));
return default(Val);
}
public static Val Fair_37_ready(Val self) { Val S_54 = J.Get(self, N.S, ref S[22]);
return (Val)(((J.N(J.Add(J.Add((J.T(out Val t7, J.Get(S_54, N.dip, ref S[26])) ? t7 : (Val)(0d)), (J.T(out Val t8, J.Get(S_54, N.jelly, ref S[27])) ? t8 : (Val)(0d))), (J.T(out Val t9, J.Get(S_54, N.strong, ref S[28])) ? t9 : (Val)(0d)))) >= 2d) || !!J.T(J.Get(S_54, N.big, ref S[29]))));
}
public static Val Fair_37_green(Val self) { Val s_55 = default(Val);
Val o_56 = default(Val);
Val bulbs_58 = default(Val);
Val poles_61 = default(Val);
Val c0_62 = default(Val);
s_55 = J.New((Val)M_beasts.Sculpt_13);
o_56 = (Val)new Three.Color();
Val R_57 = rng_26(606d);
bulbs_58 = J.Set(self, N.bulbs, ref S[30], J.A());
Val tent_59(double x_64, double z_65, double r_66, double h_67, double c1_68, double c2_69, double open_70) { double n_72 = default(double);
Val p_71 = at_27((Val)(x_64), (Val)(z_65), default(Val));
n_72 = 16d;
{ Arr t10 = J.It(J.A(J.A(J.A(J.A(r_66, 0d), J.A((r_66 * 1.02d), (h_67 * 0.45d)))), J.A(J.A(J.A((r_66 * 1.1d), (h_67 * 0.44d)), J.A((r_66 * 0.55d), (h_67 * 0.68d)), J.A(0.12d, h_67))))); for (int it10 = 0; it10 < t10.n; it10++) { Val prof_74 = J.At(t10.a[it10], 0d);
{ Val g_75 = M_beasts.lathe_11(prof_74, Val.Null, 64d);
_ = J.M(s_55, N.add, ref S[31], g_75, J.F1((_22, q_76) => J.M(o_56, N.set, ref S[32], (J.T((Math.Floor((((Lib.Atan2(J.Xn(q_76, ref S[33]), J.Zn(q_76, ref S[34])) / TAU_23) + 1d) * n_72)) % 2d)) ? c1_68 : c2_69))), J.A(J.X(p_71, ref S[35]), J.Y(p_71, ref S[36]), J.Z(p_71, ref S[37])));
} } }
{ double i_77 = 0d;
for (; (i_77 < n_72); i_77++) { { double a_78 = (((i_77 + 0.5d) / n_72) * TAU_23);
_ = J.M(s_55, N.add, ref S[38], M_beasts.egg_8((r_66 * 0.2d), 0.42d, 0.06d, Val.Null, 8d, default(Val)), (J.T((i_77 % 2d)) ? c1_68 : c2_69), J.A((J.Xn(p_71, ref S[39]) + ((Lib.Sin(a_78) * r_66) * 1.09d)), (J.Yn(p_71, ref S[40]) + (h_67 * 0.42d)), (J.Zn(p_71, ref S[41]) + ((Lib.Cos(a_78) * r_66) * 1.09d))), J.A(0d, a_78, 0d));
} } }
_ = J.M(s_55, N.add, ref S[42], M_beasts.tube_10(J.A(J.A(J.X(p_71, ref S[43]), ((J.Yn(p_71, ref S[44]) + h_67) - 0.2d), J.Z(p_71, ref S[45])), J.A(J.X(p_71, ref S[46]), ((J.Yn(p_71, ref S[47]) + h_67) + 1.4d), J.Z(p_71, ref S[48]))), J.A(0.07d, 0.05d), 6d, 2d, default(Val)), 8016948d);
_ = J.M(s_55, N.add, ref S[49], (Val)new Three.ConeGeometry(0.4d, 1.2d, 4d), c1_68, J.A((J.Xn(p_71, ref S[50]) + 0.6d), ((J.Yn(p_71, ref S[51]) + h_67) + 1.1d), J.Z(p_71, ref S[52])), J.A(0d, 0d, (-1.57d)));
double a_73 = Lib.Atan2((-x_64), (-z_65));
_ = J.M(s_55, N.add, ref S[53], M_beasts.egg_8((r_66 * 0.3d), (h_67 * 0.36d), 0.12d, Val.Null, 16d, default(Val)), 5909050d, J.A((J.Xn(p_71, ref S[54]) + (Lib.Sin(a_73) * r_66)), (J.Yn(p_71, ref S[55]) + (h_67 * 0.1d)), (J.Zn(p_71, ref S[56]) + (Lib.Cos(a_73) * r_66))), J.A(0d, a_73, 0d));
_ = J.M(M_world.colliders_154, N.push, ref S[57], J.O(L4, J.X(p_71, ref S[58]), J.Z(p_71, ref S[59]), (r_66 + 0.2d), (J.Yn(p_71, ref S[60]) + (h_67 * 0.8d))));
_ = J.M(J.Get(J.Get(self, N.G, ref S[61]), N.platforms, ref S[62]), N.push, ref S[63], J.O(L5, J.X(p_71, ref S[64]), J.Z(p_71, ref S[65]), (r_66 * 0.62d), (J.Yn(p_71, ref S[66]) + (h_67 * 0.7d)), (J.Yn(p_71, ref S[67]) + (h_67 * 0.5d)), true, 21d));
return default(Val);
}
_ = tent_59((-38d), 24d, 6.5d, 9d, 14174266d, 16314588d, 0d);
_ = tent_59(34d, 26d, 5.5d, 8d, 3832504d, 16314588d, 0d);
_ = tent_59((-34d), (-38d), 6d, 8.5d, 4889178d, 16312496d, 0d);
_ = tent_59(46d, 8d, 4.4d, 6.6d, 14721072d, 16314588d, 0d);
_ = tent_59(28d, (-50d), 5d, 7.4d, 10115760d, 16310508d, 0d);
Val stall_60(double x_79, double z_80, double c_81, Val goods_82) { Val M_85 = default(Val);
Val p_83 = at_27((Val)(x_79), (Val)(z_80), default(Val));
double a_84 = Lib.Atan2((-x_79), (-z_80));
M_85 = J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[68], a_84), N.setPosition, ref S[69], p_83);
Val A_86(Val g_87, Val col_88, double x_89, double y_90, double z_91, Val p24_5) { Val e_92 = J.Def(p24_5) ? p24_5 : J.A(0d, 0d, 0d);
return J.M(s_55, N.put, ref S[70], g_87, col_88, J.M(J.M(M_85, N.clone, ref S[71]), N.multiply, ref S[72], J.M((Val)new Three.Matrix4(), N.compose, ref S[73], (Val)new Three.Vector3(x_89, y_90, z_91), J.M((Val)new Three.Quaternion(), N.setFromEuler, ref S[74], (Val)new Three.Euler(J.A0().AddAll(e_92))), (Val)new Three.Vector3(1d, 1d, 1d)))); }
_ = A_86((Val)new Three.BoxGeometry(3.6d, 1.05d, 1.1d), (Val)(9070660d), 0d, 0.52d, 0d, default(Val));
_ = A_86((Val)new Three.BoxGeometry(3.9d, 0.12d, 1.4d), (Val)(11043928d), 0d, 1.1d, 0d, default(Val));
{ Arr t11 = (kept83 ??= J.It(J.A((-1d), 1d))); for (int it11 = 0; it11 < t11.n; it11++) { Val e_93 = t11.a[it11];
{ { Arr t12 = (kept84 ??= J.It(J.A((-1d), 1d))); for (int it12 = 0; it12 < t12.n; it12++) { Val f_94 = t12.a[it12];
{ _ = A_86((Val)new Three.CylinderGeometry(0.07d, 0.07d, 3d, 7d), (Val)(8016948d), (J.N(e_93) * 1.75d), 1.5d, ((J.N(f_94) * 0.8d) - 0.4d), default(Val));
} } }
} } }
{ double i_95 = 0d;
for (; (i_95 < 8d); i_95++) { { _ = A_86((Val)new Three.BoxGeometry(0.5d, 0.08d, 2.7d), (Val)((J.T((i_95 % 2d)) ? c_81 : 16314588d)), ((i_95 - 3.5d) * 0.5d), 3.05d, (-0.3d), J.A(0.2d, 0d, 0d));
} } }
{ double i_96 = 0d;
for (; (i_96 < 12d); i_96++) { { _ = A_86(J.C(goods_82, i_96), J.At(BULB_33, (i_96 % 5d)), (((i_96 % 6d) - 2.5d) * 0.56d), (1.32d + ((i_96 > 5d) ? 0.1d : 0d)), ((i_96 > 5d) ? (-0.3d) : 0.25d), default(Val));
} } }
_ = J.M(M_world.colliders_154, N.push, ref S[75], J.O(L4, J.X(p_83, ref S[76]), J.Z(p_83, ref S[77]), 1.9d, (J.Yn(p_83, ref S[78]) + 3d)));
return default(Val);
}
_ = stall_60((-24d), (-4d), 14174266d, J.F0((_25) => M_beasts.egg_8(0.22d, 0.16d, 0.22d, Val.Null, 10d, default(Val))));
_ = stall_60((-18d), 32d, 4889178d, J.F0((_26) => (Val)new Three.CylinderGeometry(0.12d, 0.09d, 0.4d, 9d)));
_ = J.Set(self, N.hatAt, ref S[79], at_27((Val)(14d), (Val)(22d), default(Val)));
_ = stall_60(14d, 22d, 14721072d, J.F0((_27) => (Val)new Three.ConeGeometry(0.2d, 0.42d, 10d)));
poles_61 = J.A();
{ double i_97 = 0d;
for (; (i_97 < 12d); i_97++) { { double a_98 = (((i_97 + 0.5d) / 12d) * TAU_23);
Val p_99 = at_27((Val)((Lib.Sin(a_98) * 38d)), (Val)((Lib.Cos(a_98) * 38d)), default(Val));
_ = J.M(poles_61, N.push, ref S[80], p_99);
_ = J.M(s_55, N.add, ref S[81], M_beasts.tube_10(J.A(J.A(J.X(p_99, ref S[82]), (J.Yn(p_99, ref S[83]) - 0.4d), J.Z(p_99, ref S[84])), J.A(J.X(p_99, ref S[85]), (J.Yn(p_99, ref S[86]) + 7.4d), J.Z(p_99, ref S[87]))), J.A(0.15d, 0.11d), 8d, 2d, default(Val)), 8016948d);
_ = J.M(s_55, N.add, ref S[88], M_beasts.egg_8(0.26d, 0.26d, 0.26d, Val.Null, 10d, default(Val)), 15253584d, J.A(J.X(p_99, ref S[89]), (J.Yn(p_99, ref S[90]) + 7.6d), J.Z(p_99, ref S[91])));
} } }
c0_62 = at_27((Val)(0d), (Val)(0d), 11d);
_ = J.M(s_55, N.add, ref S[92], M_beasts.tube_10(J.A(J.A(J.X(c0_62, ref S[93]), (J.Yn(c0_62, ref S[94]) - 11.4d), J.Z(c0_62, ref S[95])), J.A(J.X(c0_62, ref S[96]), J.Y(c0_62, ref S[97]), J.Z(c0_62, ref S[98]))), J.A(0.26d, 0.15d), 9d, 2d, default(Val)), 8016948d);
_ = J.M(s_55, N.add, ref S[99], M_beasts.lathe_11(J.A(J.A(1.5d, (-0.4d)), J.A(1.4d, 0.2d), J.A(0.4d, 0.5d)), Val.Null, 20d), 10127984d, J.A(J.X(c0_62, ref S[100]), (J.Yn(c0_62, ref S[101]) - 11d), J.Z(c0_62, ref S[102])));
_ = J.M(M_world.colliders_154, N.push, ref S[103], J.O(L4, J.X(c0_62, ref S[104]), J.Z(c0_62, ref S[105]), 0.7d, J.Y(c0_62, ref S[106])));
Val string_63(Val a_100, Val b_101, double sag_102, Val bunt_103) { Val pts_104 = J.A();
{ double i_107 = 0d;
for (; (i_107 <= 10d); i_107++) { { double k_108 = (i_107 / 10d);
_ = J.M(pts_104, N.push, ref S[107], J.A((J.Xn(a_100, ref S[108]) + ((J.Xn(b_101, ref S[109]) - J.Xn(a_100, ref S[110])) * k_108)), ((J.Yn(a_100, ref S[111]) + ((J.Yn(b_101, ref S[112]) - J.Yn(a_100, ref S[113])) * k_108)) - (Lib.Sin((k_108 * Math.PI)) * sag_102)), (J.Zn(a_100, ref S[114]) + ((J.Zn(b_101, ref S[115]) - J.Zn(a_100, ref S[116])) * k_108))));
} } }
_ = J.M(s_55, N.add, ref S[117], M_beasts.tube_10(pts_104, J.A(0.035d, 0.035d), 4d, 14d, default(Val)), 4866104d);
double n_105 = Lib.Round((J.N(J.M(a_100, N.distanceTo, ref S[118], b_101)) / 2.1d));
double ry_106 = (Lib.Atan2((J.Xn(b_101, ref S[119]) - J.Xn(a_100, ref S[120])), (J.Zn(b_101, ref S[121]) - J.Zn(a_100, ref S[122]))) + 1.57d);
{ double i_109 = 1d;
for (; (i_109 < n_105); i_109++) { { double k_110 = (i_109 / n_105);
double x_111 = (J.Xn(a_100, ref S[123]) + ((J.Xn(b_101, ref S[124]) - J.Xn(a_100, ref S[125])) * k_110));
double y_112 = ((J.Yn(a_100, ref S[126]) + ((J.Yn(b_101, ref S[127]) - J.Yn(a_100, ref S[128])) * k_110)) - (Lib.Sin((k_110 * Math.PI)) * sag_102));
double z_113 = (J.Zn(a_100, ref S[129]) + ((J.Zn(b_101, ref S[130]) - J.Zn(a_100, ref S[131])) * k_110));
if (J.T(bunt_103)) { _ = J.M(s_55, N.add, ref S[132], (Val)new Three.ConeGeometry(0.42d, 0.8d, 3d), J.At(BULB_33, (i_109 % 5d)), J.A(x_111, (y_112 - 0.42d), z_113), J.A(Math.PI, ry_106, 0d));
} else { _ = J.M(bulbs_58, N.push, ref S[133], J.A(x_111, (y_112 - 0.2d), z_113, (i_109 % 5d)));
}
} } }
return default(Val);
}
_ = J.M(poles_61, N.forEach, ref S[134], J.F2((_29, p_114, i_115) => { Val q_116 = J.At(poles_61, (J.N(J.Add(i_115, (Val)(1d))) % 12d));
_ = string_63(J.M(J.M(p_114, N.clone, ref S[135]), N.setY, ref S[136], (J.Yn(p_114, ref S[137]) + 7.3d)), J.M(J.M(q_116, N.clone, ref S[138]), N.setY, ref S[139], (J.Yn(q_116, ref S[140]) + 7.3d)), 1.7d, (Val)((J.N(i_115) % 2d)));
if (((J.N(i_115) % 2d) == 0d)) { _ = string_63(J.M(J.M(p_114, N.clone, ref S[141]), N.setY, ref S[142], (J.Yn(p_114, ref S[143]) + 7.4d)), c0_62, 1.6d, (Val)(false));
}
return default(Val);
}));
_ = J.M(s_55, N.mesh, ref S[144], J.Get(self, N.clay, ref S[145]), J.Get(self, N.props, ref S[146]));
_ = J.Set(self, N.hs, ref S[147], M_hare.hareShape_21());
_ = J.M(J.Get(J.Get(J.Get(self, N.hs, ref S[148]), N.g, ref S[149]), N.scale, ref S[150]), N.setScalar, ref S[151], 1.25d);
_ = J.M(J.Get(J.Get(J.Get(self, N.hs, ref S[152]), N.g, ref S[153]), N.position, ref S[154]), N.copy, ref S[155], at_27((Val)((-62d)), (Val)(14d), default(Val)));
_ = J.Set(J.Get(J.Get(J.Get(self, N.hs, ref S[159]), N.g, ref S[160]), N.rotation, ref S[161]), N.y, ref S[162], 1.6d);
_ = J.Set(J.Get(J.Get(self, N.hs, ref S[169]), N.g, ref S[170]), N.visible, ref S[171], !!J.T((J.NN(out Val t15, J.Get(J.Get(J.Get(self, N.G, ref S[165]), N.state, ref S[166]), N.down, ref S[167])) ? J.Get(t15, N.hare, ref S[168]) : default(Val))));
_ = J.M(J.Get(self, N.props, ref S[172]), N.add, ref S[173], J.Get(J.Get(self, N.hs, ref S[174]), N.g, ref S[175]));
_ = J.Set(self, N.ho, ref S[177], M_house.houseShape_24((Val)("nine"), J.Get(self, N.clay, ref S[176]), 6d));
_ = J.M(J.Get(J.Get(J.Get(self, N.ho, ref S[178]), N.g, ref S[179]), N.position, ref S[180]), N.copy, ref S[181], at_27((Val)(66d), (Val)(40d), default(Val)));
_ = J.Set(J.Get(J.Get(J.Get(self, N.ho, ref S[185]), N.g, ref S[186]), N.rotation, ref S[187]), N.y, ref S[188], (-2.1d));
_ = J.Set(J.Get(J.Get(J.Get(self, N.ho, ref S[192]), N.body, ref S[193]), N.position, ref S[194]), N.y, ref S[195], 0.3d);
_ = J.M(J.Get(J.Get(self, N.ho, ref S[196]), N.legs, ref S[197]), N.forEach, ref S[198], J.F1((_30, l_117) => { _ = J.Set(J.Get(l_117, N.th, ref S[206]), N.visible, ref S[207], J.Set(J.Get(l_117, N.sh, ref S[204]), N.visible, ref S[205], J.Set(J.Get(l_117, N.bt, ref S[202]), N.visible, ref S[203], false)));
return default(Val);
}));
_ = J.M(J.Get(J.Get(J.Get(self, N.ho, ref S[208]), N.wm, ref S[209]), N.color, ref S[210]), N.set, ref S[211], 16765056d);
_ = J.Set(J.Get(J.Get(self, N.ho, ref S[218]), N.g, ref S[219]), N.visible, ref S[220], !!J.T((J.NN(out Val t22, J.Get(J.Get(J.Get(self, N.G, ref S[214]), N.state, ref S[215]), N.holl, ref S[216])) ? J.Get(t22, N.open, ref S[217]) : default(Val))));
_ = J.M(J.Get(self, N.props, ref S[221]), N.add, ref S[222], J.Get(J.Get(self, N.ho, ref S[223]), N.g, ref S[224]));
if (J.T(J.Get(J.Get(J.Get(self, N.ho, ref S[225]), N.g, ref S[226]), N.visible, ref S[227]))) { _ = J.M(M_world.colliders_154, N.push, ref S[228], J.O(L4, J.X(J.Get(J.Get(J.Get(self, N.ho, ref S[229]), N.g, ref S[230]), N.position, ref S[231]), ref S[232]), J.Z(J.Get(J.Get(J.Get(self, N.ho, ref S[233]), N.g, ref S[234]), N.position, ref S[235]), ref S[236]), 3d, (J.Yn(J.Get(J.Get(J.Get(self, N.ho, ref S[237]), N.g, ref S[238]), N.position, ref S[239]), ref S[240]) + 5d)));
}
return default(Val);
}
public static Val Fair_37_strung(Val self) { Val m_119 = default(Val);
Val M_120 = default(Val);
Val c_121 = default(Val);
double n_118 = J.Len(J.Get(self, N.bulbs, ref S[241]));
m_119 = J.Set(self, N.bm, ref S[242], (Val)new Three.InstancedMesh((Val)new Three.SphereGeometry(0.2d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L6, 16777215d)), n_118));
M_120 = (Val)new Three.Matrix4();
c_121 = (Val)new Three.Color();
_ = J.M(J.Get(self, N.bulbs, ref S[243]), N.forEach, ref S[244], J.F2((_32, p32_0, k_126) => { Val x_122 = J.At(p32_0, 0d);
Val y_123 = J.At(p32_0, 1d);
Val z_124 = J.At(p32_0, 2d);
Val i_125 = J.At(p32_0, 3d);
_ = J.M(m_119, N.setMatrixAt, ref S[245], k_126, J.M(M_120, N.makeTranslation, ref S[246], x_122, y_123, z_124));
_ = J.M(m_119, N.setColorAt, ref S[247], k_126, J.M(c_121, N.set, ref S[248], J.GetK(BULB_33, i_125)));
return default(Val);
}));
_ = J.Set(m_119, N.frustumCulled, ref S[249], false);
_ = J.Set(J.Get(m_119, N.userData, ref S[251]), N.crisp, ref S[252], true);
_ = J.M(J.Get(self, N.props, ref S[253]), N.add, ref S[254], m_119);
return default(Val);
}
public static Val Fair_37_dipper(Val self) { Val c_130 = default(Val);
Val s_132 = default(Val);
Val up_134 = default(Val);
Val b_137 = default(Val);
Val pts_127 = J.A();
Val H_128 = J.A(3d, 3d, 15d, 27d, 25d, 7d, 13d, 9d, 20d, 18d, 6d, 11d, 7d, 16d, 9d, 4d);
double n_129 = J.Len(H_128);
{ double i_138 = 0d;
for (; (i_138 < n_129); i_138++) { { double a_139 = (0.32d - ((i_138 / n_129) * TAU_23));
double r_140 = (72d + (Lib.Sin((i_138 * 1.9d)) * 5d));
_ = J.M(pts_127, N.push, ref S[255], at_27((Val)((Lib.Sin(a_139) * r_140)), (Val)((Lib.Cos(a_139) * r_140)), J.At(H_128, i_138)));
} } }
c_130 = J.Set(self, N.rail, ref S[256], (Val)new Three.CatmullRomCurve3(pts_127, true, "catmullrom", 0.5d));
_ = J.Set(self, N.L, ref S[258], J.M(c_130, N.getLength, ref S[257]));
_ = J.Set(c_130, N.arcLengthDivisions, ref S[259], 400d);
_ = J.M(c_130, N.updateArcLengths, ref S[260]);
_ = J.Set(self, N.gaps, ref S[263], J.M(J.A(0.385d, 0.6d, 0.835d), N.map, ref S[261], J.F1((_34, u_141) => J.A(u_141, J.Add(u_141, (Val)((9.5d / J.N(J.Get(self, N.L, ref S[262])))))))));
_ = J.Set(self, N.top, ref S[266], J.Add(Lib.Math_maxN(J.A0().AddAll(J.M(pts_127, N.map, ref S[264], J.F1((_35, p_142) => J.Y(p_142, ref S[265]))))), (Val)(1d)));
Val inGap_131 = J.F2((_36, u_143, p36_1) => { Val e_144 = J.Def(p36_1) ? p36_1 : (Val)(0d);
return J.M(J.Get(self, N.gaps, ref S[267]), N.some, ref S[268], J.F1((_37, p37_0) => { Val a_145 = J.At(p37_0, 0d);
Val b_146 = J.At(p37_0, 1d);
return (Val)(((J.N(u_143) > (J.N(a_145) - J.N(e_144))) && J.Lt(u_143, J.Add(b_146, e_144)))); })); });
_ = J.Set(self, N.inGap, ref S[269], inGap_131);
s_132 = J.New((Val)M_beasts.Sculpt_13);
double N_133 = Lib.Round((J.N(J.Get(self, N.L, ref S[270])) / 2.2d));
up_134 = (Val)new Three.Vector3(0d, 1d, 0d);
Val fr_135(Val u_147) { Val p_148 = J.M(c_130, N.getPointAt, ref S[271], (J.N(J.Add(u_147, (Val)(1d))) % 1d));
Val t_149 = J.M(c_130, N.getTangentAt, ref S[272], (J.N(J.Add(u_147, (Val)(1d))) % 1d));
Val sd_150 = J.M(J.M((Val)new Three.Vector3(), N.crossVectors, ref S[273], t_149, up_134), N.normalize, ref S[274]);
return J.O(L7, p_148, t_149, sd_150);
}
{ Arr t25 = (kept85 ??= J.It(J.A((-0.75d), 0.75d))); for (int it25 = 0; it25 < t25.n; it25++) { Val e_151 = t25.a[it25];
{ Val run_152 = default(Val);
run_152 = J.A();
Val flush_153() { if ((J.Len(run_152) > 2d)) { _ = J.M(s_132, N.add, ref S[275], M_beasts.tube_10(run_152, J.A(0.13d, 0.13d), 6d, Lib.Round((J.Len(run_152) * 1.4d)), default(Val)), 14174266d);
}
_ = (run_152 = J.A());
return default(Val);
}
{ double i_154 = 0d;
for (; (i_154 <= N_133); i_154++) { { double u_155 = (i_154 / N_133);
if (J.T(J.C(inGap_131, u_155))) { _ = flush_153();
continue;
}
Val t26 = fr_135((Val)(u_155));
Val p_156 = J.Get(t26, N.p, ref S[276]);
Val sd_157 = J.Get(t26, N.sd, ref S[277]);
_ = J.M(run_152, N.push, ref S[278], J.A((J.Xn(p_156, ref S[279]) + (J.Xn(sd_157, ref S[280]) * J.N(e_151))), J.Y(p_156, ref S[281]), (J.Zn(p_156, ref S[282]) + (J.Zn(sd_157, ref S[283]) * J.N(e_151)))));
} } }
_ = flush_153();
} } }
{ double i_158 = 0d;
for (; (i_158 < N_133); i_158++) { { double u_159 = (i_158 / N_133);
if (J.T(J.C(inGap_131, u_159, 0.002d))) { continue;
}
Val t27 = fr_135((Val)(u_159));
Val p_160 = J.Get(t27, N.p, ref S[284]);
Val t_161 = J.Get(t27, N.t, ref S[285]);
Val sd_162 = J.Get(t27, N.sd, ref S[286]);
double ry_163 = Lib.Atan2(J.Xn(t_161, ref S[287]), J.Zn(t_161, ref S[288]));
_ = J.M(s_132, N.add, ref S[289], (Val)new Three.BoxGeometry(2.1d, 0.12d, 0.34d), 9070660d, J.A(J.X(p_160, ref S[290]), (J.Yn(p_160, ref S[291]) - 0.18d), J.Z(p_160, ref S[292])), J.A(0d, ry_163, 0d));
if (((i_158 % 4d) == 0d)) { double g_164 = M_world.groundAt_144(J.Xn(p_160, ref S[293]), J.Zn(p_160, ref S[294]), J.Yn(p_160, ref S[295]));
if (((g_164 > (-100000000d)) && ((J.Yn(p_160, ref S[297]) - g_164) > 1.4d))) { { Arr t28 = (kept86 ??= J.It(J.A((-1d), 1d))); for (int it28 = 0; it28 < t28.n; it28++) { Val e_166 = t28.a[it28];
{ _ = J.M(s_132, N.add, ref S[298], M_beasts.tube_10(J.A(J.A((J.Xn(p_160, ref S[299]) + ((J.Xn(sd_162, ref S[300]) * J.N(e_166)) * 0.9d)), (J.Yn(p_160, ref S[301]) - 0.25d), (J.Zn(p_160, ref S[302]) + ((J.Zn(sd_162, ref S[303]) * J.N(e_166)) * 0.9d))), J.A((J.Xn(p_160, ref S[304]) + ((J.Xn(sd_162, ref S[305]) * J.N(e_166)) * (1d + ((J.Yn(p_160, ref S[306]) - g_164) * 0.07d)))), (g_164 - 0.4d), (J.Zn(p_160, ref S[307]) + ((J.Zn(sd_162, ref S[308]) * J.N(e_166)) * (1d + ((J.Yn(p_160, ref S[309]) - g_164) * 0.07d)))))), J.A(0.13d, 0.16d), 6d, 2d, default(Val)), 16050900d);
} } }
double h_165 = (J.Yn(p_160, ref S[310]) - g_164);
{ double y_167 = 3d;
for (; (y_167 < (h_165 - 1d)); _ = (y_167 += 4d)) { { _ = J.M(s_132, N.add, ref S[311], M_beasts.tube_10(J.A(J.A((J.Xn(p_160, ref S[312]) + (J.Xn(sd_162, ref S[313]) * 1.1d)), (g_164 + y_167), (J.Zn(p_160, ref S[314]) + (J.Zn(sd_162, ref S[315]) * 1.1d))), J.A((J.Xn(p_160, ref S[316]) - (J.Xn(sd_162, ref S[317]) * 1.1d)), ((g_164 + y_167) + 1.6d), (J.Zn(p_160, ref S[318]) - (J.Zn(sd_162, ref S[319]) * 1.1d)))), J.A(0.08d, 0.08d), 5d, 2d, default(Val)), 15260864d);
} } }
}
}
} } }
{ Arr t29 = J.It(J.Get(self, N.gaps, ref S[320])); for (int it29 = 0; it29 < t29.n; it29++) { Val a_168 = J.At(t29.a[it29], 0d);
Val b_169 = J.At(t29.a[it29], 1d);
{ { Arr t30 = J.It(J.A(a_168, b_169)); for (int it30 = 0; it30 < t30.n; it30++) { Val u_170 = t30.a[it30];
{ Val t31 = fr_135(u_170);
Val p_171 = J.Get(t31, N.p, ref S[321]);
Val sd_172 = J.Get(t31, N.sd, ref S[322]);
{ Arr t32 = (kept87 ??= J.It(J.A((-1d), 1d))); for (int it32 = 0; it32 < t32.n; it32++) { Val e_173 = t32.a[it32];
{ _ = J.M(J.Get(self, N.bulbs, ref S[323]), N.push, ref S[324], J.A((J.Xn(p_171, ref S[325]) + ((J.Xn(sd_172, ref S[326]) * J.N(e_173)) * 1.2d)), (J.Yn(p_171, ref S[327]) + 0.9d), (J.Zn(p_171, ref S[328]) + ((J.Zn(sd_172, ref S[329]) * J.N(e_173)) * 1.2d)), 1d));
} } }
} } }
} } }
{ Val t33 = fr_135((Val)(0d));
Val p_174 = J.Get(t33, N.p, ref S[330]);
Val sd_175 = J.Get(t33, N.sd, ref S[331]);
_ = J.Set(self, N.stn, ref S[333], J.M(p_174, N.clone, ref S[332]));
Val q_176 = J.Set(self, N.stnAt, ref S[336], J.M(J.M(p_174, N.clone, ref S[334]), N.addScaledVector, ref S[335], sd_175, 3.4d));
_ = J.Set(q_176, N.y, ref S[340], M_world.groundAt_144(J.Xn(q_176, ref S[337]), J.Zn(q_176, ref S[338]), (J.Yn(q_176, ref S[339]) + 2d)));
double g_177 = J.Yn(q_176, ref S[341]);
_ = J.M(s_132, N.add, ref S[342], (Val)new Three.BoxGeometry(4.2d, 0.3d, 9d), 11043928d, J.A(J.X(q_176, ref S[343]), (J.Yn(p_174, ref S[344]) - 0.4d), J.Z(q_176, ref S[345])), J.A(0d, (Lib.Atan2(J.Xn(sd_175, ref S[346]), J.Zn(sd_175, ref S[347])) - 1.57d), 0d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[348]), N.platforms, ref S[349]), N.push, ref S[350], J.O(L8, J.X(q_176, ref S[351]), J.Z(q_176, ref S[352]), 2.6d, (J.Yn(p_174, ref S[353]) - 0.24d), (J.Yn(p_174, ref S[354]) - 0.8d), true));
Val st_178 = J.M(J.M(q_176, N.clone, ref S[355]), N.addScaledVector, ref S[356], sd_175, 3d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[357]), N.platforms, ref S[358]), N.push, ref S[359], J.O(L8, J.X(st_178, ref S[360]), J.Z(st_178, ref S[361]), 1.5d, (((g_177 + J.Yn(p_174, ref S[362])) / 2d) - 0.3d), (g_177 - 1d), true));
_ = J.M(s_132, N.add, ref S[363], (Val)new Three.CylinderGeometry(1.5d, 1.6d, (((J.Yn(p_174, ref S[364]) - g_177) / 2d) + 0.8d), 18d), 10123860d, J.A(J.X(st_178, ref S[365]), ((g_177 + ((J.Yn(p_174, ref S[366]) - g_177) / 4d)) - 0.5d), J.Z(st_178, ref S[367])));
_ = J.Set(q_176, N.y, ref S[369], J.Y(p_174, ref S[368]));
}
_ = J.M(s_132, N.mesh, ref S[370], J.Get(self, N.clay, ref S[371]), J.Get(self, N.props, ref S[372]));
Val k_136 = J.Set(self, N.cart, ref S[373], (Val)new Three.Group());
b_137 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(b_137, N.add, ref S[374], M_beasts.egg_8(1.05d, 0.62d, 1.7d, J.F1((_40, q_179) => { _ = J.Set(q_179, N.y, ref S[376], Lib.Min(J.Yn(q_179, ref S[375]), 0.28d));
return default(Val);
}), 26d, 2.6d), 3832504d, J.A(0d, 0.65d, 0d));
_ = J.M(b_137, N.add, ref S[377], J.M(J.M((Val)new Three.TorusGeometry(0.8d, 0.09d, 7d, 26d), N.scale, ref S[378], 1d, 1.55d, 1d), N.rotateX, ref S[379], (Math.PI / 2d)), 15253584d, J.A(0d, 0.93d, 0d));
_ = J.M(b_137, N.add, ref S[380], M_beasts.egg_8(0.4d, 0.45d, 0.4d, Val.Null, 14d, default(Val)), 16314588d, J.A(0d, 0.95d, 1.55d));
_ = J.M(b_137, N.pair, ref S[381], J.F1((_41, e_180) => { _ = J.M(b_137, N.add, ref S[382], M_beasts.egg_8(0.12d, 0.6d, 0.18d, Val.Null, 10d, default(Val)), 16314588d, J.A((J.N(e_180) * 0.18d), 1.6d, 1.4d), J.A((-0.5d), 0d, (J.N(e_180) * (-0.2d))));
_ = J.M(b_137, N.add, ref S[383], M_beasts.egg_8(0.06d, 0.08d, 0.05d, Val.Null, 8d, default(Val)), 2760752d, J.A((J.N(e_180) * 0.17d), 1.05d, 1.9d));
{ Arr t34 = (kept88 ??= J.It(J.A((-0.95d), 0.95d))); for (int it34 = 0; it34 < t34.n; it34++) { Val f_181 = t34.a[it34];
{ _ = J.M(b_137, N.add, ref S[384], J.M((Val)new Three.CylinderGeometry(0.28d, 0.28d, 0.14d, 14d), N.rotateZ, ref S[385], (Math.PI / 2d)), 3814468d, J.A((J.N(e_180) * 0.78d), 0.2d, f_181));
} } }
return default(Val);
}));
_ = J.M(b_137, N.mesh, ref S[386], J.Get(self, N.clay, ref S[387]), k_136);
_ = J.M(J.Get(self, N.props, ref S[388]), N.add, ref S[389], k_136);
_ = J.Set(self, N.car, ref S[390], J.O(L9, 0d, 0d, 0d, 0d, false, 0d, 0d));
_ = J.Set(self, N.lan, ref S[391], J.A());
{ double i_182 = 0d;
for (; (i_182 < 12d); i_182++) { { double u_183 = (0.13d + (i_182 * 0.07d));
Val t35 = fr_135((Val)(u_183));
Val p_184 = J.Get(t35, N.p, ref S[392]);
Val sd_185 = J.Get(t35, N.sd, ref S[393]);
double e_186 = (J.T((i_182 % 2d)) ? 1d : (-1d));
Val q_187 = J.M(J.M(p_184, N.clone, ref S[394]), N.addScaledVector, ref S[395], sd_185, (e_186 * (5.5d + (i_182 % 3d))));
_ = J.Set(q_187, N.y, ref S[397], (J.Yn(q_187, ref S[396]) + (2.6d + (i_182 % 3d))));
Val g_188 = (Val)new Three.Group();
Val m_189 = (Val)new Three.Mesh(M_beasts.lathe_11(J.A(J.A(0.25d, (-0.75d)), J.A(0.62d, (-0.4d)), J.A(0.72d, 0d), J.A(0.62d, 0.4d), J.A(0.25d, 0.75d)), Val.Null, 14d), (Val)new Three.MeshBasicMaterial(J.O(L6, 10115680d)));
Val gl_190 = M_fx.glowSprite_24(J.At(BULB_33, (i_182 % 5d)), 0.01d, 0.8d);
_ = J.M(g_188, N.add, ref S[398], m_189, gl_190);
_ = J.M(J.Get(g_188, N.position, ref S[399]), N.copy, ref S[400], q_187);
_ = J.M(J.Get(self, N.props, ref S[401]), N.add, ref S[402], g_188);
_ = J.M(J.Get(self, N.lan, ref S[403]), N.push, ref S[404], J.O(L10, q_187, u_183, m_189, gl_190, false, J.At(BULB_33, (i_182 % 5d))));
} } }
_ = J.Set(self, N.shots, ref S[405], J.A());
return default(Val);
}
public static Val Fair_37_ride(Val self, Val what_191, Val seat_192) { Val G_193 = J.Get(self, N.G, ref S[406]);
Val pl_194 = J.Get(G_193, N.player, ref S[407]);
_ = J.Set(self, N.mode, ref S[408], what_191);
_ = J.Set(G_193, N.hang, ref S[409], self);
_ = J.Set(self, N.seat, ref S[410], Val.Null);
_ = J.M(J.Get(pl_194, N.vel, ref S[411]), N.set, ref S[412], 0d, 0d, 0d);
_ = J.Set(pl_194, N.pound, ref S[413], 0d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
return default(Val);
}
public static Val Fair_37_off(Val self, Val x_195, Val y_196, Val z_197) { Val G_198 = J.Get(self, N.G, ref S[414]);
_ = J.Set(self, N.mode, ref S[415], Val.Null);
if (J.Eq(J.Get(G_198, N.hang, ref S[416]), self)) { _ = J.Set(G_198, N.hang, ref S[417], Val.Null);
}
_ = J.Set(G_198, N.camOut, ref S[418], 0d);
if (!J.Eq(x_195, default(Val))) { _ = J.M((Val)M_land.Land_6, N.fling, ref S[419], J.Get(G_198, N.player, ref S[420]), x_195, y_196, z_197);
}
return default(Val);
}
public static Val Fair_37_boardCart(Val self) { Val c_199 = J.Get(self, N.car, ref S[421]);
if ((J.T(J.Get(c_199, N.on, ref S[422])) || !J.Eq(J.Get(c_199, N.u, ref S[423]), (Val)(0d)))) { return default(Val);
}
{ Arr t36 = J.It(J.Get(self, N.lan, ref S[424])); for (int it36 = 0; it36 < t36.n; it36++) { Val l_200 = t36.a[it36];
{ _ = J.Set(l_200, N.lit, ref S[425], false);
} } }
_ = J.Set(c_199, N.n, ref S[426], 0d);
_ = J.Set(c_199, N.on, ref S[427], true);
_ = J.Set(c_199, N.sp, ref S[428], 3d);
_ = J.Set(c_199, N.y, ref S[429], 0d);
_ = J.Set(c_199, N.vy, ref S[430], 0d);
_ = J.M(self, N.ride, ref S[431], "cart");
_ = J.Set(J.Get(self, N.G, ref S[433]), N.camOut, ref S[434], 2d);
_ = M_audio.bell_26((Val)(7d), 0.6d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[435]), N.ui, ref S[436]), N.hint, ref S[437], "<span class=\"btn a\">A</span> to jump the gaps", 5d);
return default(Val);
}
public static Val Fair_37_roll(Val self, Val dt_201) { Val c_202 = J.Get(self, N.car, ref S[438]);
Val G_203 = J.Get(self, N.G, ref S[439]);
Val L_204 = J.Get(self, N.L, ref S[440]);
Val p_205 = J.M(J.Get(self, N.rail, ref S[441]), N.getPointAt, ref S[442], (J.N(J.Get(c_202, N.u, ref S[443])) % 1d), v_20);
Val t_206 = J.M(J.Get(self, N.rail, ref S[444]), N.getTangentAt, ref S[445], (J.N(J.Get(c_202, N.u, ref S[446])) % 1d), v2_21);
if (((J.N(J.Get(c_202, N.u, ref S[448])) > 0d) || J.T(J.Get(c_202, N.on, ref S[449])))) { bool lift_207 = (J.N(J.Get(c_202, N.u, ref S[451])) < 0.18d);
double want_208 = (lift_207 ? 11d : Math.Sqrt(Lib.Max(140d, ((2d * 13d) * (J.N(J.Get(self, N.top, ref S[452])) - J.Yn(p_205, ref S[453]))))));
_ = J.Set(c_202, N.sp, ref S[456], J.Add(J.Get(c_202, N.sp, ref S[454]), (Val)(((want_208 - J.N(J.Get(c_202, N.sp, ref S[455]))) * Lib.Min(1d, (J.N(dt_201) * 1.6d))))));
if ((lift_207 && (Math.Floor((J.N(J.Get(self, N.t, ref S[457])) * 9d)) != Math.Floor(((J.N(J.Get(self, N.t, ref S[458])) - J.N(dt_201)) * 9d))))) { _ = M_audio.sfx_20((Val)("tick"), 1d);
}
_ = J.Set(c_202, N.u, ref S[461], J.Add(J.Get(c_202, N.u, ref S[459]), (Val)(((J.N(J.Get(c_202, N.sp, ref S[460])) * J.N(dt_201)) / J.N(L_204)))));
if (J.T(J.Get(c_202, N.air, ref S[462]))) { _ = J.Set(c_202, N.vy, ref S[464], (J.N(J.Get(c_202, N.vy, ref S[463])) - (34d * J.N(dt_201))));
_ = J.Set(c_202, N.y, ref S[467], (J.Yn(c_202, ref S[465]) + (J.N(J.Get(c_202, N.vy, ref S[466])) * J.N(dt_201))));
if ((J.Yn(c_202, ref S[469]) <= 0d)) { if (J.T(J.M(self, N.inGap, ref S[470], J.Get(c_202, N.u, ref S[471])))) { if (J.T(J.Get(c_202, N.on, ref S[472]))) { _ = J.M(self, N.spill, ref S[473], t_206);
}
_ = J.Set(c_202, N.y, ref S[474], 0d);
_ = J.Set(c_202, N.air, ref S[475], false);
_ = J.Set(c_202, N.vy, ref S[476], 0d);
} else { _ = J.Set(c_202, N.y, ref S[477], 0d);
_ = J.Set(c_202, N.air, ref S[478], false);
_ = J.Set(c_202, N.vy, ref S[479], 0d);
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
if (J.T(J.Get(c_202, N.on, ref S[480]))) { _ = M_input.rumble_8(0.6d, 0.4d, 120d);
_ = J.M(G_203, N.shake, ref S[481], 0.15d);
}
}
}
} else if (J.T(J.M(self, N.inGap, ref S[482], J.Get(c_202, N.u, ref S[483])))) { if (J.T(J.Get(c_202, N.on, ref S[484]))) { _ = J.M(self, N.spill, ref S[485], t_206);
}
}

if ((J.N(J.Get(c_202, N.u, ref S[487])) >= 1d)) { Val was_209 = J.Get(c_202, N.on, ref S[488]);
_ = J.Set(c_202, N.u, ref S[489], 0d);
_ = J.Set(c_202, N.sp, ref S[490], 0d);
if (J.T(was_209)) { _ = J.M(self, N.off, ref S[491]);
Val q_210 = J.Get(self, N.stnAt, ref S[492]);
_ = J.M(J.Get(G_203, N.player, ref S[493]), N.teleport, ref S[494], (Val)new Three.Vector3(J.X(q_210, ref S[495]), (J.Yn(q_210, ref S[496]) + 0.3d), J.Z(q_210, ref S[497])));
_ = J.Set(c_202, N.on, ref S[498], false);
double n_211 = J.Len(J.M(J.Get(self, N.lan, ref S[499]), N.filter, ref S[500], J.F1((_46, l_212) => J.Get(l_212, N.lit, ref S[501]))));
if ((n_211 == 12d)) { _ = J.Set(J.Get(self, N.S, ref S[503]), N.dip, ref S[504], 1d);
_ = J.M(self, N.prize, ref S[505], 0d);
_ = J.M(self, N.win, ref S[506], "dip", at_27((Val)(18d), (Val)(56d), default(Val)));
_ = J.M(self, N.call, ref S[507], "fitch", "You lit every one! And you jumped all the gaps!", 5d);
} else { _ = J.M(J.Get(J.Get(self, N.G, ref S[508]), N.ui, ref S[509]), N.objective, ref S[510], string.Concat(J.S(n_211), " of 12 lanterns"), 4d);
}
}
}
}
_ = J.M(J.Get(self, N.rail, ref S[511]), N.getPointAt, ref S[512], (J.N(J.Get(c_202, N.u, ref S[513])) % 1d), J.Get(J.Get(self, N.cart, ref S[514]), N.position, ref S[515]));
_ = J.Set(J.Tmp(out Val t39, J.Get(J.Get(self, N.cart, ref S[516]), N.position, ref S[517])), N.y, ref S[520], (J.Yn(t39, ref S[518]) + (0.1d + J.Yn(c_202, ref S[519]))));
_ = J.M(J.Get(self, N.rail, ref S[521]), N.getTangentAt, ref S[522], (J.N(J.Get(c_202, N.u, ref S[523])) % 1d), v2_21);
_ = J.M(J.Get(J.Get(self, N.cart, ref S[524]), N.rotation, ref S[525]), N.set, ref S[526], ((-Math.Asin(clamp_25(J.Yn(v2_21, ref S[527]), (-1d), 1d))) + (J.T(J.Get(c_202, N.air, ref S[528])) ? ((-J.N(J.Get(c_202, N.vy, ref S[529]))) * 0.012d) : 0d)), Lib.Atan2(J.Xn(v2_21, ref S[530]), J.Zn(v2_21, ref S[531])), 0d, "YXZ");
return default(Val);
}
public static Val Fair_37_spill(Val self, Val t_213) { Val c_214 = J.Get(self, N.car, ref S[532]);
_ = J.Set(c_214, N.on, ref S[533], false);
_ = J.Set(c_214, N.y, ref S[534], 0d);
_ = J.Set(c_214, N.air, ref S[535], false);
_ = M_audio.sfx_20((Val)("slip"), 1d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(J.Get(self, N.G, ref S[536]), N.shake, ref S[537], 0.5d);
Val p_215 = J.Get(J.Get(J.Get(self, N.G, ref S[538]), N.player, ref S[539]), N.pos, ref S[540]);
double ix_216 = (J.Xn(M_world.FAIR_126, ref S[541]) - J.Xn(p_215, ref S[542]));
double iz_217 = (J.Zn(M_world.FAIR_126, ref S[543]) - J.Zn(p_215, ref S[544]));
double l_218 = (J.T(out double t40, Lib.Hypot(ix_216, iz_217)) ? t40 : 1d);
_ = M_fx.burst_22(p_215, J.O(L11, 50d, 16765040d, 9d, 0.8d, 0.5d));
_ = J.M(self, N.off, ref S[545], (((ix_216 / l_218) * 15d) + (J.Xn(t_213, ref S[546]) * 6d)), 17d, (((iz_217 / l_218) * 15d) + (J.Zn(t_213, ref S[547]) * 6d)));
_ = J.Set(c_214, N.u, ref S[548], 0d);
_ = J.Set(c_214, N.sp, ref S[549], 0d);
_ = J.M(self, N.once, ref S[550], "spill", "fitch", "You have to jump over the gaps!", 4d);
return default(Val);
}
public static Val Fair_37_shoot(Val self) { Val pl_219 = J.Get(J.Get(self, N.G, ref S[551]), N.player, ref S[552]);
Val f_220 = J.M(J.Get(self, N.rail, ref S[553]), N.getTangentAt, ref S[554], (J.N(J.Get(J.Get(self, N.car, ref S[555]), N.u, ref S[556])) % 1d), (Val)new Three.Vector3());
Val best_221 = Val.Null;
double bd_222 = 34d;
{ Arr t41 = J.It(J.Get(self, N.lan, ref S[557])); for (int it41 = 0; it41 < t41.n; it41++) { Val l_224 = t41.a[it41];
{ if ((!J.T(J.Get(l_224, N.lit, ref S[558])) && !J.T(J.Get(l_224, N.shot, ref S[559])))) { _ = J.M(v3_22, N.subVectors, ref S[560], J.Get(l_224, N.p, ref S[561]), J.Get(pl_219, N.pos, ref S[562]));
double d_225 = J.N(J.M(v3_22, N.length, ref S[563]));
if (((d_225 < bd_222) && ((J.N(J.M(v3_22, N.dot, ref S[565], f_220)) / d_225) > (-0.15d)))) { _ = (bd_222 = d_225);
_ = (best_221 = l_224);
}
}
} } }
Val s_223 = M_fx.glowSprite_24((Val)(16751168d), 1.6d, 1d);
_ = J.Set(J.Tmp(out Val t42, J.M(J.Get(s_223, N.position, ref S[566]), N.copy, ref S[567], J.Get(pl_219, N.pos, ref S[568]))), N.y, ref S[570], (J.Yn(t42, ref S[569]) + 1d));
_ = J.M(J.Get(self, N.props, ref S[571]), N.add, ref S[572], s_223);
if (J.T(best_221)) { _ = J.Set(best_221, N.shot, ref S[573], true);
}
_ = J.M(J.Get(self, N.shots, ref S[574]), N.push, ref S[575], J.O(L12, s_223, best_221, J.M(J.M(J.M(f_220, N.clone, ref S[576]), N.multiplyScalar, ref S[577], 40d), N.setY, ref S[578], 6d), 0d));
_ = M_audio.sfx_20((Val)("ember"), 1d);
return default(Val);
}
public static Val Fair_37_lanterns(Val self, Val dt_226) { { double i_227 = (J.Len(J.Get(self, N.shots, ref S[579])) - 1d);
for (; (i_227 >= 0d); i_227--) { { Val q_228 = J.At(J.Get(self, N.shots, ref S[580]), i_227);
_ = J.Set(q_228, N.t, ref S[582], J.Add(J.Get(q_228, N.t, ref S[581]), dt_226));
Val p_229 = J.Get(J.Get(q_228, N.s, ref S[583]), N.position, ref S[584]);
if (J.T(J.Get(q_228, N.l, ref S[585]))) { _ = J.M(v_20, N.subVectors, ref S[586], J.Get(J.Get(q_228, N.l, ref S[587]), N.p, ref S[588]), p_229);
double d_230 = J.N(J.M(v_20, N.length, ref S[589]));
_ = J.M(p_229, N.addScaledVector, ref S[590], v_20, Lib.Min(1d, ((J.N(dt_226) * 55d) / d_230)));
if ((d_230 < 1.2d)) { _ = J.Set(J.Get(q_228, N.l, ref S[592]), N.lit, ref S[593], true);
_ = J.Set(J.Get(q_228, N.l, ref S[595]), N.shot, ref S[596], false);
_ = M_audio.bell_26(J.At(J.A(0d, 2d, 4d, 7d, 9d, 12d, 14d, 16d, 19d, 21d, 24d, 28d), Lib.Min(11d, (J.N(J.Set(J.Tmp(out Val t46, J.Get(self, N.car, ref S[597])), N.n, ref S[599], J.N(J.Get(t46, N.n, ref S[598])) + 1d)) - 1d))), 0.7d);
_ = M_fx.burst_22(J.Get(J.Get(q_228, N.l, ref S[600]), N.p, ref S[601]), J.O(L11, 34d, J.Get(J.Get(q_228, N.l, ref S[602]), N.col, ref S[603]), 7d, 0.8d, 0.5d));
_ = J.Set(q_228, N.t, ref S[604], 9d);
}
} else { _ = J.M(p_229, N.addScaledVector, ref S[605], J.Get(q_228, N.d, ref S[606]), dt_226);
}
if ((J.N(J.Get(q_228, N.t, ref S[608])) > 1.6d)) { if (J.T(J.Get(q_228, N.l, ref S[609]))) { _ = J.Set(J.Get(q_228, N.l, ref S[611]), N.shot, ref S[612], false);
}
_ = J.M(J.Get(self, N.props, ref S[613]), N.remove, ref S[614], J.Get(q_228, N.s, ref S[615]));
_ = J.M(J.Get(self, N.shots, ref S[616]), N.splice, ref S[617], i_227, 1d);
}
} } }
{ Arr t48 = J.It(J.Get(self, N.lan, ref S[618])); for (int it48 = 0; it48 < t48.n; it48++) { Val l_231 = t48.a[it48];
{ _ = J.M(J.Get(J.Get(J.Get(l_231, N.m, ref S[619]), N.material, ref S[620]), N.color, ref S[621]), N.set, ref S[622], (J.T(J.Get(l_231, N.lit, ref S[623])) ? J.Get(l_231, N.col, ref S[624]) : (Val)(10115680d)));
_ = J.M(J.Get(J.Get(l_231, N.gl, ref S[625]), N.scale, ref S[626]), N.setScalar, ref S[627], (J.T(J.Get(l_231, N.lit, ref S[628])) ? 5d : 0.01d));
_ = J.Set(J.Get(J.Get(l_231, N.m, ref S[633]), N.rotation, ref S[634]), N.z, ref S[635], (Lib.Sin(((J.N(J.Get(self, N.t, ref S[631])) * 1.4d) + (J.N(J.Get(l_231, N.u, ref S[632])) * 40d))) * 0.12d));
} } }
return default(Val);
}
public static Val Fair_37_wheel(Val self) { Val t50 = WHEEL_28;
Val x_232 = J.At(t50, 0d);
Val z_233 = J.At(t50, 1d);
Val r_234 = J.At(t50, 2d);
Val p_235 = J.Set(self, N.wp, ref S[636], at_27(x_232, z_233, J.Add(r_234, (Val)(3.4d))));
Val s_236 = J.New((Val)M_beasts.Sculpt_13);
Val w_237 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t51 = (kept89 ??= J.It(J.A((-1d), 1d))); for (int it51 = 0; it51 < t51.n; it51++) { Val e_240 = t51.a[it51];
{ { Arr t52 = (kept90 ??= J.It(J.A((-1d), 1d))); for (int it52 = 0; it52 < t52.n; it52++) { Val f_241 = t52.a[it52];
{ _ = J.M(s_236, N.add, ref S[637], M_beasts.tube_10(J.A(J.A(J.X(p_235, ref S[638]), J.Y(p_235, ref S[639]), (J.Zn(p_235, ref S[640]) + (J.N(e_240) * 2.1d))), J.A((J.Xn(p_235, ref S[641]) + (J.N(f_241) * 7d)), ((J.Yn(p_235, ref S[642]) - J.N(r_234)) - 3.8d), (J.Zn(p_235, ref S[643]) + (J.N(e_240) * 3.4d)))), J.A(0.32d, 0.42d), 8d, 3d, default(Val)), 16050900d);
} } }
} } }
_ = J.M(s_236, N.add, ref S[644], M_beasts.tube_10(J.A(J.A(J.X(p_235, ref S[645]), J.Y(p_235, ref S[646]), (J.Zn(p_235, ref S[647]) - 2.4d)), J.A(J.X(p_235, ref S[648]), J.Y(p_235, ref S[649]), (J.Zn(p_235, ref S[650]) + 2.4d))), J.A(0.5d, 0.5d), 12d, 2d, default(Val)), 15253584d);
_ = J.M(s_236, N.mesh, ref S[651], J.Get(self, N.clay, ref S[652]), J.Get(self, N.props, ref S[653]));
{ Arr t53 = (kept91 ??= J.It(J.A((-1.35d), 1.35d))); for (int it53 = 0; it53 < t53.n; it53++) { Val e_242 = t53.a[it53];
{ _ = J.M(w_237, N.add, ref S[654], (Val)new Three.TorusGeometry(r_234, 0.19d, 7d, 60d), 14174266d, J.A(0d, 0d, e_242));
_ = J.M(w_237, N.add, ref S[655], (Val)new Three.TorusGeometry((J.N(r_234) * 0.55d), 0.12d, 6d, 40d), 15253584d, J.A(0d, 0d, e_242));
{ double i_243 = 0d;
for (; (i_243 < 9d); i_243++) { { double a_244 = ((i_243 / 9d) * TAU_23);
_ = J.M(w_237, N.add, ref S[656], M_beasts.tube_10(J.A(J.A(0d, 0d, e_242), J.A((Lib.Cos(a_244) * J.N(r_234)), (Lib.Sin(a_244) * J.N(r_234)), e_242)), J.A(0.15d, 0.11d), 6d, 2d, default(Val)), (J.T((i_243 % 2d)) ? 16050900d : 3832504d));
} } }
} } }
_ = J.Set(self, N.wh, ref S[659], J.M(w_237, N.mesh, ref S[657], J.Get(self, N.clay, ref S[658])));
_ = J.M(J.Get(J.Get(self, N.wh, ref S[660]), N.position, ref S[661]), N.copy, ref S[662], p_235);
_ = J.Set(J.Get(J.Get(self, N.wh, ref S[665]), N.userData, ref S[666]), N.crisp, ref S[667], true);
_ = J.M(J.Get(self, N.props, ref S[668]), N.add, ref S[669], J.Get(self, N.wh, ref S[670]));
Val g_238 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(g_238, N.add, ref S[671], M_beasts.lathe_11(J.A(J.A(0.02d, 0d), J.A(1.4d, 0.05d), J.A(1.62d, 0.5d), J.A(1.66d, 0.85d), J.A(1.54d, 0.85d), J.A(1.4d, 0.2d), J.A(0.02d, 0.18d)), Val.Null, 28d), 16314588d);
_ = J.M(g_238, N.add, ref S[672], J.M((Val)new Three.TorusGeometry(1.62d, 0.09d, 7d, 30d), N.rotateX, ref S[673], (Math.PI / 2d)), 15253584d, J.A(0d, 0.88d, 0d));
{ Arr t55 = (kept92 ??= J.It(J.A((-1d), 1d))); for (int it55 = 0; it55 < t55.n; it55++) { Val e_245 = t55.a[it55];
{ _ = J.M(g_238, N.add, ref S[674], M_beasts.tube_10(J.A(J.A(0d, 2.6d, (J.N(e_245) * 1.35d)), J.A(0d, 0.8d, (J.N(e_245) * 1.58d))), J.A(0.07d, 0.07d), 6d, 2d, default(Val)), 15253584d);
} } }
Val cm_239 = J.Get(self, N.clay, ref S[675]);
_ = J.Set(self, N.gon, ref S[676], J.A());
{ double i_246 = 0d;
for (; (i_246 < 9d); i_246++) { { Val m_247 = J.M(g_238, N.mesh, ref S[677], cm_239);
_ = J.Set(J.Get(m_247, N.userData, ref S[679]), N.crisp, ref S[680], true);
_ = J.M(J.Get(self, N.props, ref S[681]), N.add, ref S[682], m_247);
Val P_248 = J.O(L13, 0d, J.Z(p_235, ref S[683]), 1.55d, 0d, 0d, true, 0d, 0d, 0d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[684]), N.platforms, ref S[685]), N.push, ref S[686], P_248);
_ = J.M(J.Get(self, N.gon, ref S[687]), N.push, ref S[688], J.O(L14, m_247, P_248, i_246));
} } }
_ = J.Set(self, N.wa, ref S[689], 0d);
{ double i_249 = 0d;
for (; (i_249 < 27d); i_249++) { { _ = J.M(J.Get(self, N.bulbs, ref S[690]), N.push, ref S[691], J.A((J.Xn(p_235, ref S[692]) + (Lib.Cos(((i_249 / 27d) * TAU_23)) * J.N(J.Add(r_234, (Val)(0.3d))))), (J.Yn(p_235, ref S[693]) + (Lib.Sin(((i_249 / 27d) * TAU_23)) * J.N(J.Add(r_234, (Val)(0.3d))))), (J.Zn(p_235, ref S[694]) + 1.7d), (i_249 % 5d)));
} } }
return default(Val);
}
public static Val Fair_37_turn(Val self, Val dt_250) { Val r_251 = J.At(WHEEL_28, 2d);
Val p_252 = J.Get(self, N.wp, ref S[695]);
_ = J.Set(self, N.wa, ref S[697], (J.Gn(self, N.wa, ref S[696]) + (J.N(dt_250) * 0.19d)));
_ = J.Set(J.Get(J.Get(self, N.wh, ref S[701]), N.rotation, ref S[702]), N.z, ref S[703], J.Get(self, N.wa, ref S[700]));
{ Arr t58 = J.It(J.Get(self, N.gon, ref S[704])); for (int it58 = 0; it58 < t58.n; it58++) { Val g_253 = t58.a[it58];
{ double a_254 = (J.Gn(self, N.wa, ref S[705]) + ((J.N(J.Get(g_253, N.i, ref S[706])) / 9d) * TAU_23));
double x_255 = (J.Xn(p_252, ref S[707]) + (Lib.Cos(a_254) * J.N(r_251)));
double y_256 = ((J.Yn(p_252, ref S[708]) + (Lib.Sin(a_254) * J.N(r_251))) - 2.6d);
Val P_257 = J.Get(g_253, N.P, ref S[709]);
_ = J.Set(P_257, N.vx, ref S[711], ((x_255 - J.Xn(P_257, ref S[710])) / Lib.Max(J.N(dt_250), 0.001d)));
_ = J.Set(P_257, N.vy, ref S[713], (((y_256 + 0.18d) - J.N(J.Get(P_257, N.top, ref S[712]))) / Lib.Max(J.N(dt_250), 0.001d)));
if ((Math.Abs(J.Gn(P_257, N.vx, ref S[715])) > 20d)) { _ = J.Set(P_257, N.vx, ref S[717], J.Set(P_257, N.vy, ref S[716], 0d));
}
_ = J.Set(P_257, N.x, ref S[718], x_255);
_ = J.Set(P_257, N.top, ref S[719], (y_256 + 0.18d));
_ = J.Set(P_257, N.bottom, ref S[720], (y_256 - 0.1d));
_ = J.M(J.Get(J.Get(g_253, N.m, ref S[721]), N.position, ref S[722]), N.set, ref S[723], x_255, y_256, J.Z(p_252, ref S[724]));
_ = J.Set(J.Get(J.Get(g_253, N.m, ref S[729]), N.rotation, ref S[730]), N.z, ref S[731], (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[727])) * 1.3d)), J.Get(g_253, N.i, ref S[728])))) * 0.05d));
} } }
return default(Val);
}
public static Val Fair_37_striker(Val self) { Val t60 = STRIKE_29;
Val x_258 = J.At(t60, 0d);
Val z_259 = J.At(t60, 1d);
Val p_260 = J.Set(self, N.sp, ref S[732], at_27(x_258, z_259, default(Val)));
Val s_261 = J.New((Val)M_beasts.Sculpt_13);
Val b_262 = z_259;
_ = J.M(s_261, N.add, ref S[733], (Val)new Three.BoxGeometry(1.7d, 17d, 0.5d), 16050900d, J.A(J.X(p_260, ref S[734]), (J.Yn(p_260, ref S[735]) + 8.2d), (J.Zn(p_260, ref S[736]) - 3d)));
{ Arr t61 = (kept93 ??= J.It(J.A((-1d), 1d))); for (int it61 = 0; it61 < t61.n; it61++) { Val e_264 = t61.a[it61];
{ _ = J.M(s_261, N.add, ref S[737], (Val)new Three.BoxGeometry(0.22d, 17.4d, 0.7d), 14174266d, J.A((J.Xn(p_260, ref S[738]) + (J.N(e_264) * 0.95d)), (J.Yn(p_260, ref S[739]) + 8.4d), (J.Zn(p_260, ref S[740]) - 3d)));
} } }
{ double i_265 = 0d;
for (; (i_265 < 8d); i_265++) { { _ = J.M(s_261, N.add, ref S[741], (Val)new Three.BoxGeometry((J.T((i_265 % 2d)) ? 0.8d : 1.4d), 0.13d, 0.1d), J.At(BULB_33, (i_265 % 5d)), J.A(J.X(p_260, ref S[742]), ((J.Yn(p_260, ref S[743]) + 2d) + (i_265 * 1.85d)), (J.Zn(p_260, ref S[744]) - 2.72d)));
} } }
_ = J.M(s_261, N.add, ref S[745], (Val)new Three.CylinderGeometry(2.1d, 2.3d, 0.5d, 26d), 3832504d, J.A(J.X(p_260, ref S[746]), (J.Yn(p_260, ref S[747]) + 0.15d), J.Z(p_260, ref S[748])));
_ = J.M(s_261, N.add, ref S[749], (Val)new Three.CylinderGeometry(1.7d, 1.7d, 0.24d, 26d), 15777872d, J.A(J.X(p_260, ref S[750]), (J.Yn(p_260, ref S[751]) + 0.46d), J.Z(p_260, ref S[752])));
_ = J.M(s_261, N.add, ref S[753], J.M((Val)new Three.TorusGeometry(0.75d, 0.12d, 7d, 24d), N.rotateX, ref S[754], (Math.PI / 2d)), 14174266d, J.A(J.X(p_260, ref S[755]), (J.Yn(p_260, ref S[756]) + 0.6d), J.Z(p_260, ref S[757])));
_ = J.M(s_261, N.mesh, ref S[758], J.Get(self, N.clay, ref S[759]), J.Get(self, N.props, ref S[760]));
Val l_263 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(l_263, N.add, ref S[761], M_beasts.lathe_11(J.A(J.A(1.15d, 0d), J.A(1.05d, 0.3d), J.A(0.72d, 0.9d), J.A(0.5d, 1.5d), J.A(0.1d, 1.7d)), Val.Null, 28d), 15251520d);
_ = J.Set(self, N.bl, ref S[768], J.M(l_263, N.mesh, ref S[762], J.Get(self, N.clay, ref S[763]), J.Get(self, N.props, ref S[764]), J.A(J.X(p_260, ref S[765]), (J.Yn(p_260, ref S[766]) + 16.8d), (J.Zn(p_260, ref S[767]) - 3d))));
_ = J.Set(self, N.puck, ref S[769], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.42d, 0.42d, 0.34d, 16d), (Val)new Three.MeshBasicMaterial(J.O(L6, 16738896d))));
_ = J.M(J.Get(self, N.props, ref S[770]), N.add, ref S[771], J.Get(self, N.puck, ref S[772]));
_ = J.Set(self, N.pk, ref S[773], J.O(L15, 0d, 0d));
_ = J.M(M_world.colliders_154, N.push, ref S[774], J.O(L4, J.X(p_260, ref S[775]), (J.Zn(p_260, ref S[776]) - 3d), 1d, (J.Yn(p_260, ref S[777]) + 16d)));
_ = J.M(J.Get(J.Get(self, N.G, ref S[778]), N.platforms, ref S[779]), N.push, ref S[780], J.O(L8, J.X(p_260, ref S[781]), J.Z(p_260, ref S[782]), 2.1d, (J.Yn(p_260, ref S[783]) + 0.58d), (J.Yn(p_260, ref S[784]) - 0.4d), true));
return default(Val);
}
public static Val Fair_37_pound(Val self, Val p_266) { if (((!J.Eq(J.Get(J.Get(self, N.G, ref S[785]), N.level, ref S[786]), (Val)("fair")) || (Lib.Hypot((J.Xn(p_266, ref S[793]) - J.Xn(J.Get(self, N.sp, ref S[794]), ref S[795])), (J.Zn(p_266, ref S[796]) - J.Zn(J.Get(self, N.sp, ref S[797]), ref S[798]))) > 2.6d)) || (Math.Abs(((J.Yn(p_266, ref S[802]) - J.Yn(J.Get(self, N.sp, ref S[803]), ref S[804])) - 0.6d)) > 1.6d))) { return default(Val);
}
double h_267 = Lib.Max(1d, ((J.T(out double t62, J.Gn(self, N.peak, ref S[805])) ? t62 : J.Yn(p_266, ref S[806])) - J.Yn(p_266, ref S[807])));
_ = J.Set(J.Get(self, N.pk, ref S[809]), N.want, ref S[810], Lib.Min(16.4d, (3d + (h_267 * 1.02d))));
_ = J.Set(J.Get(self, N.pk, ref S[814]), N.v, ref S[815], Math.Sqrt(((2d * 26d) * J.N(J.Get(J.Get(self, N.pk, ref S[812]), N.want, ref S[813])))));
_ = J.Set(J.Get(self, N.pk, ref S[817]), N.y, ref S[818], 0.1d);
_ = J.Set(J.Get(self, N.pk, ref S[820]), N.rung, ref S[821], false);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(J.Get(self, N.G, ref S[822]), N.shake, ref S[823], 0.3d);
return default(Val);
}
public static Val Fair_37_puckMove(Val self, Val dt_268) { Val pl_269 = J.Get(J.Get(self, N.G, ref S[824]), N.player, ref S[825]);
Val k_270 = J.Get(self, N.pk, ref S[826]);
if ((J.T(J.Get(pl_269, N.grounded, ref S[827])) || J.T(J.Get(pl_269, N.lift, ref S[828])))) { _ = J.Set(self, N.peak, ref S[831], J.Y(J.Get(pl_269, N.pos, ref S[829]), ref S[830]));
} else { _ = J.Set(self, N.peak, ref S[837], Lib.Max((J.NN(out Val t67, J.Get(self, N.peak, ref S[832])) ? J.N(t67) : J.Yn(J.Get(pl_269, N.pos, ref S[833]), ref S[834])), J.Yn(J.Get(pl_269, N.pos, ref S[835]), ref S[836])));
}
if (((J.Yn(k_270, ref S[839]) > 0d) || (J.N(J.Get(k_270, N.v, ref S[841])) > 0d))) { _ = J.Set(k_270, N.v, ref S[843], (J.N(J.Get(k_270, N.v, ref S[842])) - (26d * J.N(dt_268))));
_ = J.Set(k_270, N.y, ref S[846], (J.Yn(k_270, ref S[844]) + (J.N(J.Get(k_270, N.v, ref S[845])) * J.N(dt_268))));
if (((J.Yn(k_270, ref S[848]) >= 15.6d) && !J.T(J.Get(k_270, N.rung, ref S[849])))) { _ = J.Set(k_270, N.rung, ref S[850], true);
_ = J.Set(k_270, N.v, ref S[851], (-4d));
{ Arr t68 = (kept94 ??= J.It(J.A(J.A(0d, 0d), J.A(7d, 90d), J.A(12d, 180d), J.A(19d, 270d)))); for (int it68 = 0; it68 < t68.n; it68++) { Val n_271 = J.At(t68.a[it68], 0d);
Val d_272 = J.At(t68.a[it68], 1d);
{ _ = Lib.setTimeout(J.F0((_55) => M_audio.bell_26(n_271, 0.9d)), d_272);
} } }
_ = M_input.rumble_8(1d, 1d, 300d);
_ = J.Set(self, N.bt, ref S[852], 2d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.bl, ref S[853]), N.position, ref S[854]), J.O(L11, 90d, 16765040d, 12d, 1d, 0.6d));
_ = J.M(self, N.fireworks, ref S[855], 3d);
if (!J.T(J.Get(J.Get(self, N.S, ref S[856]), N.strong, ref S[857]))) { _ = J.Set(J.Get(self, N.S, ref S[859]), N.strong, ref S[860], 1d);
_ = J.M(self, N.prize, ref S[861], 2d);
_ = J.M(self, N.win, ref S[862], "strong", J.M(J.M(v_20, N.copy, ref S[863], J.Get(self, N.sp, ref S[864])), N.add, ref S[865], J.M(v2_21, N.set, ref S[866], (-4d), 0d, 3d)));
}
}
if (((((J.N(J.Get(k_270, N.v, ref S[868])) < 0d) && !J.T(J.Get(k_270, N.rung, ref S[869]))) && !J.T(J.Get(k_270, N.said, ref S[870]))) && (J.Yn(k_270, ref S[872]) > 1d))) { _ = J.Set(k_270, N.said, ref S[873], 1d);
Val w_273 = J.At(J.A("LETTUCE", "PEA", "SPROUT", "TURNIP", "BIG TURNIP", "NEARLY A PERSON"), clamp_25(Math.Floor((J.N(J.Get(k_270, N.want, ref S[874])) / 2.7d)), 0d, 5d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[875]), N.ui, ref S[876]), N.objective, ref S[877], w_273, 2.5d);
}
if ((J.Yn(k_270, ref S[879]) <= 0d)) { _ = J.Set(k_270, N.y, ref S[881], J.Set(k_270, N.v, ref S[880], 0d));
_ = J.Set(k_270, N.said, ref S[882], 0d);
}
}
_ = J.M(J.Get(J.Get(self, N.puck, ref S[883]), N.position, ref S[884]), N.set, ref S[885], J.X(J.Get(self, N.sp, ref S[886]), ref S[887]), ((J.Yn(J.Get(self, N.sp, ref S[888]), ref S[889]) + 1.1d) + J.Yn(k_270, ref S[890])), (J.Zn(J.Get(self, N.sp, ref S[891]), ref S[892]) - 2.6d));
_ = J.Set(self, N.bt, ref S[894], Lib.Max(0d, (J.N((J.T(out Val t70, J.Get(self, N.bt, ref S[893])) ? t70 : (Val)(0d))) - J.N(dt_268))));
_ = J.Set(J.Get(J.Get(self, N.bl, ref S[899]), N.rotation, ref S[900]), N.z, ref S[901], ((Lib.Sin((J.N(J.Get(self, N.t, ref S[897])) * 22d)) * 0.25d) * J.N(J.Get(self, N.bt, ref S[898]))));
return default(Val);
}
public static Val Fair_37_cannon(Val self) { Val p_274 = J.Set(self, N.gp, ref S[902], J.CSN(at_27_v, default(Val), J.A0().AddAll(GUN_30)));
Val s_275 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t72 = (kept95 ??= J.It(J.A((-1d), 1d))); for (int it72 = 0; it72 < t72.n; it72++) { Val e_282 = t72.a[it72];
{ _ = J.M(s_275, N.add, ref S[903], J.M((Val)new Three.TorusGeometry(1.5d, 0.2d, 8d, 28d), N.rotateY, ref S[904], (Math.PI / 2d)), 14174266d, J.A((J.N(e_282) * 1.5d), 1.6d, 0d));
{ double i_283 = 0d;
for (; (i_283 < 4d); i_283++) { { _ = J.M(s_275, N.add, ref S[905], (Val)new Three.BoxGeometry(0.16d, 3d, 0.2d), 16050900d, J.A((J.N(e_282) * 1.5d), 1.6d, 0d), J.A(((i_283 * Math.PI) / 4d), 0d, 0d));
} } }
_ = J.M(s_275, N.add, ref S[906], (Val)new Three.BoxGeometry(0.35d, 0.5d, 4.4d), 8016948d, J.A((J.N(e_282) * 0.95d), 1.1d, (-0.9d)), J.A(0.18d, 0d, 0d));
} } }
_ = J.Set(self, N.gc, ref S[909], J.M(s_275, N.mesh, ref S[907], J.Get(self, N.clay, ref S[908])));
_ = J.M(J.Get(J.Get(self, N.gc, ref S[910]), N.position, ref S[911]), N.copy, ref S[912], p_274);
_ = J.M(J.Get(self, N.props, ref S[913]), N.add, ref S[914], J.Get(self, N.gc, ref S[915]));
Val b_276 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(b_276, N.add, ref S[916], M_beasts.lathe_11(J.A(J.A(0.02d, (-1.5d)), J.A(0.9d, (-1.35d)), J.A(1.25d, (-0.6d)), J.A(1.15d, 0.4d), J.A(1.05d, 3d), J.A(1.25d, 3.2d), J.A(1.25d, 3.5d), J.A(0.85d, 3.5d), J.A(0.85d, 2.4d)), Val.Null, 30d), 3820152d);
{ Arr t73 = (kept96 ??= J.It(J.A((-0.5d), 1d, 2.4d))); for (int it73 = 0; it73 < t73.n; it73++) { Val y_284 = t73.a[it73];
{ _ = J.M(b_276, N.add, ref S[917], J.M((Val)new Three.TorusGeometry(1.18d, 0.1d, 7d, 30d), N.rotateX, ref S[918], (Math.PI / 2d)), 15253584d, J.A(0d, y_284, 0d));
} } }
{ double i_285 = 0d;
for (; (i_285 < 5d); i_285++) { { _ = J.M(b_276, N.add, ref S[919], M_beasts.egg_8(0.2d, 0.2d, 0.07d, Val.Null, 8d, default(Val)), 16312480d, J.A((Lib.Sin((i_285 * 1.26d)) * 1.08d), 1.7d, (Lib.Cos((i_285 * 1.26d)) * 1.08d)), J.A(0d, (i_285 * 1.26d), 0d));
} } }
_ = J.Set(self, N.gb, ref S[922], J.M(b_276, N.mesh, ref S[920], J.Get(self, N.clay, ref S[921])));
_ = J.Set(J.Get(J.Get(self, N.gb, ref S[925]), N.userData, ref S[926]), N.crisp, ref S[927], true);
_ = J.M(J.Get(self, N.props, ref S[928]), N.add, ref S[929], J.Get(self, N.gb, ref S[930]));
_ = J.Set(self, N.aim, ref S[931], J.O(L16, Lib.Atan2((J.N(J.At(JELLY_31, 0d)) - J.N(J.At(GUN_30, 0d))), (J.N(J.At(JELLY_31, 1d)) - J.N(J.At(GUN_30, 1d)))), 0.8d));
_ = J.M(M_world.colliders_154, N.push, ref S[932], J.O(L4, J.X(p_274, ref S[933]), J.Z(p_274, ref S[934]), 1.7d, (J.Yn(p_274, ref S[935]) + 3d)));
_ = J.Set(self, N.dots, ref S[936], J.A());
Val g_277 = (Val)new Three.SphereGeometry(0.2d, 8d, 6d);
Val m_278 = (Val)new Three.MeshBasicMaterial(J.O(L6, 16773312d));
{ double i_286 = 0d;
for (; (i_286 < 16d); i_286++) { { Val d_287 = (Val)new Three.Mesh(g_277, m_278);
_ = J.Set(d_287, N.visible, ref S[937], false);
_ = J.Set(J.Get(d_287, N.userData, ref S[939]), N.crisp, ref S[940], true);
_ = J.M(J.Get(self, N.props, ref S[941]), N.add, ref S[942], d_287);
_ = J.M(J.Get(self, N.dots, ref S[943]), N.push, ref S[944], d_287);
} } }
Val jm_279 = J.Set(self, N.jm, ref S[945], (Val)new Three.MeshLambertMaterial(J.O(L17, 15222890d, 8001584d, true, 0.86d)));
_ = J.Set(self, N.jl, ref S[946], (Val)new Three.Group());
Val j_280 = (Val)new Three.Mesh(M_beasts.lathe_11(J.A(J.A(0.02d, 0d), J.A(4.6d, 0d), J.A(4.9d, 0.5d), J.A(4.2d, 2.3d), J.A(3.9d, 2.6d), J.A(3.2d, 3.9d), J.A(2.2d, 4.2d), J.A(0.02d, 4.3d)), J.F1((_57, q_288) => { double a_289 = Lib.Atan2(J.Xn(q_288, ref S[947]), J.Zn(q_288, ref S[948]));
double k_290 = (1d + ((Lib.Cos((a_289 * 10d)) * 0.06d) * ((J.Yn(q_288, ref S[950]) < 4d) ? 1d : 0d)));
_ = J.Set(q_288, N.x, ref S[952], (J.Xn(q_288, ref S[951]) * k_290));
_ = J.Set(q_288, N.z, ref S[954], (J.Zn(q_288, ref S[953]) * k_290));
return default(Val);
}), 60d), jm_279);
_ = J.Set(J.Get(j_280, N.userData, ref S[956]), N.crisp, ref S[957], true);
_ = J.Set(self, N.jj, ref S[958], j_280);
_ = J.M(J.Get(self, N.jl, ref S[959]), N.add, ref S[960], j_280);
Val pl_281 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(pl_281, N.add, ref S[961], M_beasts.lathe_11(J.A(J.A(0.02d, (-0.3d)), J.A(4d, (-0.25d)), J.A(6.4d, 0.15d), J.A(6.5d, 0.3d), J.A(0.02d, 0.02d)), Val.Null, 44d), 16314604d);
_ = J.M(pl_281, N.add, ref S[962], M_beasts.egg_8(0.75d, 0.7d, 0.75d, Val.Null, 16d, default(Val)), 15747130d, J.A(0d, 4.8d, 0d));
{ double i_291 = 0d;
for (; (i_291 < 6d); i_291++) { { double a_292 = ((i_291 / 6d) * TAU_23);
_ = J.M(pl_281, N.add, ref S[963], M_beasts.tube_10(J.A(J.A((Lib.Sin(a_292) * 5.8d), 0.2d, (Lib.Cos(a_292) * 5.8d)), J.A((Lib.Sin(a_292) * 3d), 8d, (Lib.Cos(a_292) * 3d)), J.A(0d, 11.5d, 0d)), J.A(0.06d, 0.05d, 0.05d), 5d, 6d, default(Val)), 14207136d);
} } }
{ Arr t77 = (kept97 ??= J.It(J.A(J.A((-1.8d), 14.6d, 0.6d, 15769648d), J.A(1.8d, 14.8d, 0.4d, 4889304d), J.A(0d, 15.4d, (-1.8d), 6994010d), J.A(0d, 17.6d, 0.3d, 15231642d)))); for (int it77 = 0; it77 < t77.n; it77++) { Val x_293 = J.At(t77.a[it77], 0d);
Val y_294 = J.At(t77.a[it77], 1d);
Val z_295 = J.At(t77.a[it77], 2d);
Val c_296 = J.At(t77.a[it77], 3d);
{ _ = J.M(pl_281, N.add, ref S[964], M_beasts.egg_8(2d, 2.4d, 2d, Val.Null, 20d, default(Val)), c_296, J.A(x_293, y_294, z_295));
} } }
_ = J.M(pl_281, N.mesh, ref S[965], J.Get(self, N.clay, ref S[966]), J.Get(self, N.jl, ref S[967]));
_ = J.M(J.Get(self, N.props, ref S[968]), N.add, ref S[969], J.Get(self, N.jl, ref S[970]));
_ = J.Set(self, N.jw, ref S[971], 0d);
_ = J.Set(self, N.jp, ref S[972], J.O(L18, 0d, 0d, 4.7d, 0d, 0d, true, 0d, 0d, 0d, 24d));
_ = J.M(J.Get(J.Get(self, N.G, ref S[973]), N.platforms, ref S[974]), N.push, ref S[975], J.Get(self, N.jp, ref S[976]));
return default(Val);
}
public static Val Fair_37_jelly(Val self, Val dt_297) { double a_298 = (J.N(J.Get(self, N.t, ref S[977])) * 0.33d);
Val p_299 = J.M(v_20, N.set, ref S[978], J.Add(J.Add(J.X(M_world.FAIR_126, ref S[979]), J.At(JELLY_31, 0d)), (Val)((Lib.Sin(a_298) * 17d))), ((J.Yn(M_world.FAIR_126, ref S[980]) + 15d) + (Lib.Sin((a_298 * 2.3d)) * 2.5d)), J.Add(J.Add(J.Z(M_world.FAIR_126, ref S[981]), J.At(JELLY_31, 1d)), (Val)((Lib.Cos(a_298) * 11d))));
Val J_300 = J.Get(self, N.jl, ref S[982]);
Val P_301 = J.Get(self, N.jp, ref S[983]);
_ = J.Set(P_301, N.vx, ref S[987], ((J.Xn(p_299, ref S[984]) - J.Xn(J.Get(J_300, N.position, ref S[985]), ref S[986])) / Lib.Max(J.N(dt_297), 0.001d)));
_ = J.Set(P_301, N.vz, ref S[991], ((J.Zn(p_299, ref S[988]) - J.Zn(J.Get(J_300, N.position, ref S[989]), ref S[990])) / Lib.Max(J.N(dt_297), 0.001d)));
if ((Math.Abs(J.Gn(P_301, N.vx, ref S[993])) > 30d)) { _ = J.Set(P_301, N.vx, ref S[995], J.Set(P_301, N.vz, ref S[994], 0d));
}
_ = J.M(J.Get(J_300, N.position, ref S[996]), N.copy, ref S[997], p_299);
_ = J.Set(P_301, N.x, ref S[999], J.X(p_299, ref S[998]));
_ = J.Set(P_301, N.z, ref S[1001], J.Z(p_299, ref S[1000]));
_ = J.Set(P_301, N.top, ref S[1003], (J.Yn(p_299, ref S[1002]) + 4.1d));
_ = J.Set(P_301, N.bottom, ref S[1005], (J.Yn(p_299, ref S[1004]) + 0.2d));
_ = J.Set(self, N.jw, ref S[1007], Lib.Max(0d, (J.Gn(self, N.jw, ref S[1006]) - (J.N(dt_297) * 0.7d))));
double w_302 = (((Lib.Sin((J.N(J.Get(self, N.t, ref S[1008])) * 17d)) * J.Gn(self, N.jw, ref S[1009])) * 0.3d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[1010])) * 3d)) * 0.025d));
_ = J.M(J.Get(J.Get(self, N.jj, ref S[1011]), N.scale, ref S[1012]), N.set, ref S[1013], (1d + (w_302 * 0.6d)), (1d - w_302), (1d + (w_302 * 0.6d)));
return default(Val);
}
public static Val Fair_37_splat(Val self, Val p_303) { if ((J.Gn(self, N.jw, ref S[1015]) > 0.5d)) { return default(Val);
}
_ = J.Set(self, N.jw, ref S[1016], 1d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = M_input.rumble_8(1d, 0.7d, 250d);
_ = M_fx.burst_22(p_303, J.O(L19, 120d, 16738954d, 13d, 1.1d, 0.8d, 6d));
if (!J.T(J.Get(J.Get(self, N.S, ref S[1017]), N.jelly, ref S[1018]))) { _ = J.Set(J.Get(self, N.S, ref S[1020]), N.jelly, ref S[1021], 1d);
_ = J.M(self, N.prize, ref S[1022], 1d);
_ = J.M(self, N.win, ref S[1023], "jelly", at_27(J.Add(J.At(GUN_30, 0d), (Val)(8d)), (Val)((J.N(J.At(GUN_30, 1d)) - 6d)), default(Val)));
_ = J.M(self, N.call, ref S[1024], "nell", "STRAIGHT IN!", 4d);
}
return default(Val);
}
public static Val Fair_37_muzzle(Val self, Val o_304) { Val a_305 = J.Get(self, N.aim, ref S[1025]);
double c_306 = Lib.Cos(J.N(J.Get(a_305, N.up, ref S[1026])));
return J.M(o_304, N.set, ref S[1027], (J.Xn(J.Get(self, N.gp, ref S[1028]), ref S[1029]) + ((Lib.Sin(J.Gn(a_305, N.yaw, ref S[1030])) * c_306) * 3.6d)), ((J.Yn(J.Get(self, N.gp, ref S[1031]), ref S[1032]) + 1.8d) + (Lib.Sin(J.N(J.Get(a_305, N.up, ref S[1033]))) * 3.6d)), (J.Zn(J.Get(self, N.gp, ref S[1034]), ref S[1035]) + ((Lib.Cos(J.Gn(a_305, N.yaw, ref S[1036])) * c_306) * 3.6d)));
}
public static Val Fair_37_gun(Val self, Val dt_307) { Val a_308 = default(Val);
bool s_309 = default(bool);
Val m_310 = default(Val);
double c_311 = default(double);
a_308 = J.Get(self, N.aim, ref S[1037]);
_ = J.Set(J.Get(J.Get(self, N.gc, ref S[1041]), N.rotation, ref S[1042]), N.y, ref S[1043], J.Get(a_308, N.yaw, ref S[1040]));
_ = J.M(J.Get(J.Get(self, N.gb, ref S[1044]), N.position, ref S[1045]), N.set, ref S[1046], J.X(J.Get(self, N.gp, ref S[1047]), ref S[1048]), (J.Yn(J.Get(self, N.gp, ref S[1049]), ref S[1050]) + 1.8d), J.Z(J.Get(self, N.gp, ref S[1051]), ref S[1052]));
_ = J.M(J.Get(J.Get(self, N.gb, ref S[1053]), N.rotation, ref S[1054]), N.set, ref S[1055], ((Math.PI / 2d) - J.N(J.Get(a_308, N.up, ref S[1056]))), J.Get(a_308, N.yaw, ref S[1057]), 0d, "YXZ");
s_309 = J.Eq(J.Get(self, N.mode, ref S[1058]), (Val)("gun"));
m_310 = J.M(self, N.muzzle, ref S[1059], v_20);
c_311 = Lib.Cos(J.N(J.Get(a_308, N.up, ref S[1060])));
_ = J.M(J.Get(self, N.dots, ref S[1061]), N.forEach, ref S[1062], J.F2((_62, d_312, i_313) => { _ = J.Set(d_312, N.visible, ref S[1063], s_309);
if (!s_309) { return default(Val);
}
double t_314 = (J.N(J.Add(i_313, (Val)(1d))) * 0.13d);
_ = J.M(J.Get(d_312, N.position, ref S[1064]), N.set, ref S[1065], (J.Xn(m_310, ref S[1066]) + (((Lib.Sin(J.Gn(a_308, N.yaw, ref S[1067])) * c_311) * SHOT_38) * t_314)), ((J.Yn(m_310, ref S[1068]) + ((Lib.Sin(J.N(J.Get(a_308, N.up, ref S[1069]))) * SHOT_38) * t_314)) - ((11d * t_314) * t_314)), (J.Zn(m_310, ref S[1070]) + (((Lib.Cos(J.Gn(a_308, N.yaw, ref S[1071])) * c_311) * SHOT_38) * t_314)));
_ = J.M(J.Get(d_312, N.scale, ref S[1072]), N.setScalar, ref S[1073], (1d - (J.N(i_313) * 0.045d)));
return default(Val);
}));
return default(Val);
}
public static Val Fair_37_rocket(Val self) { Val o_317 = default(Val);
Val p_315 = J.Set(self, N.rp, ref S[1074], J.CSN(at_27_v, default(Val), J.A0().AddAll(BIG_32)));
Val s_316 = J.New((Val)M_beasts.Sculpt_13);
o_317 = (Val)new Three.Color();
_ = J.M(s_316, N.add, ref S[1075], M_beasts.lathe_11(J.A(J.A(0.02d, 0d), J.A(1.1d, 0d), J.A(1.25d, 0.3d), J.A(1.25d, 5.2d), J.A(1.5d, 5.3d), J.A(1.45d, 5.6d), J.A(0.8d, 7d), J.A(0.02d, 8.2d)), Val.Null, 40d), J.F1((_64, q_322) => ((J.Yn(q_322, ref S[1077]) > 5.25d) ? J.M(o_317, N.set, ref S[1078], 15253584d) : J.M(o_317, N.set, ref S[1079], (J.T((Math.Floor(((((Lib.Atan2(J.Xn(q_322, ref S[1080]), J.Zn(q_322, ref S[1081])) / TAU_23) * 5d) + (J.Yn(q_322, ref S[1082]) * 0.55d)) + 20d)) % 2d)) ? 14174266d : 16314588d)))));
_ = J.M(s_316, N.add, ref S[1083], M_beasts.tube_10(J.A(J.A(1.4d, (-3d), 0d), J.A(1.4d, 4.6d, 0d)), J.A(0.16d, 0.16d), 8d, 2d, default(Val)), 10123860d);
{ double i_323 = 0d;
for (; (i_323 < 3d); i_323++) { { _ = J.M(s_316, N.add, ref S[1084], J.M((Val)new Three.TorusGeometry(1.3d, 0.09d, 6d, 30d), N.rotateX, ref S[1085], (Math.PI / 2d)), 15253584d, J.A(0d, (0.5d + (i_323 * 2.2d)), 0d));
} } }
_ = J.M(s_316, N.add, ref S[1086], (Val)new Three.BoxGeometry(1.3d, 0.16d, 0.8d), 8016948d, J.A(0d, 2.6d, (-1.6d)));
{ Arr t80 = (kept98 ??= J.It(J.A((-1d), 1d))); for (int it80 = 0; it80 < t80.n; it80++) { Val e_324 = t80.a[it80];
{ _ = J.M(s_316, N.add, ref S[1087], M_beasts.tube_10(J.A(J.A((J.N(e_324) * 0.55d), 3.5d, (-1.2d)), J.A((J.N(e_324) * 0.55d), 3.6d, (-1.9d))), J.A(0.07d, 0.07d), 6d, 2d, default(Val)), 15253584d);
} } }
_ = J.Set(self, N.rk, ref S[1090], J.M(s_316, N.mesh, ref S[1088], J.Get(self, N.clay, ref S[1089])));
_ = J.Set(J.Get(J.Get(self, N.rk, ref S[1093]), N.userData, ref S[1094]), N.crisp, ref S[1095], true);
_ = J.Set(J.Tmp(out Val t82, J.M(J.Get(J.Get(self, N.rk, ref S[1096]), N.position, ref S[1097]), N.copy, ref S[1098], p_315)), N.y, ref S[1100], (J.Yn(t82, ref S[1099]) + 1.6d));
_ = J.M(J.Get(self, N.props, ref S[1101]), N.add, ref S[1102], J.Get(self, N.rk, ref S[1103]));
Val b_318 = J.New((Val)M_beasts.Sculpt_13);
{ double i_325 = 0d;
for (; (i_325 < 4d); i_325++) { { double a_326 = (((i_325 / 4d) * TAU_23) + 0.78d);
_ = J.M(b_318, N.add, ref S[1104], M_beasts.tube_10(J.A(J.A((Lib.Sin(a_326) * 1.25d), 3.4d, (Lib.Cos(a_326) * 1.25d)), J.A((Lib.Sin(a_326) * 3d), (-0.4d), (Lib.Cos(a_326) * 3d))), J.A(0.14d, 0.18d), 7d, 2d, default(Val)), 8016948d);
} } }
_ = J.M(b_318, N.mesh, ref S[1105], J.Get(self, N.clay, ref S[1106]), J.Get(self, N.props, ref S[1107]), J.A(J.X(p_315, ref S[1108]), J.Y(p_315, ref S[1109]), J.Z(p_315, ref S[1110])));
_ = J.Set(self, N.rc, ref S[1114], J.O(L4, J.X(p_315, ref S[1111]), J.Z(p_315, ref S[1112]), 1.9d, (J.Yn(p_315, ref S[1113]) + 7d)));
_ = J.M(M_world.colliders_154, N.push, ref S[1115], J.Get(self, N.rc, ref S[1116]));
_ = J.Set(self, N.fly, ref S[1117], J.O(L20, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
_ = J.Set(self, N.stars, ref S[1118], J.A());
Val R_319 = rng_26(41d);
double a_320 = 0d;
double r_321 = 4d;
{ double i_327 = 0d;
for (; (i_327 < 40d); i_327++) { { _ = (a_320 += ((J.N(J.C(R_319)) - 0.5d) * 1.5d));
_ = (r_321 = clamp_25((r_321 + ((J.N(J.C(R_319)) - 0.5d) * 6d)), 0d, 13d));
Val g_328 = M_fx.glowSprite_24(J.At(BULB_33, (i_327 % 5d)), 2.6d, 1d);
_ = J.Set(g_328, N.visible, ref S[1119], false);
_ = J.M(J.Get(g_328, N.position, ref S[1120]), N.set, ref S[1121], (J.Xn(p_315, ref S[1122]) + (Lib.Sin(a_320) * r_321)), ((J.Yn(p_315, ref S[1123]) + 26d) + (i_327 * 6.2d)), (J.Zn(p_315, ref S[1124]) + (Lib.Cos(a_320) * r_321)));
_ = J.M(J.Get(self, N.props, ref S[1125]), N.add, ref S[1126], g_328);
_ = J.M(J.Get(self, N.stars, ref S[1127]), N.push, ref S[1128], J.O(L21, g_328, false));
} } }
return default(Val);
}
public static Val Fair_37_light(Val self) { Val G_329 = J.Get(self, N.G, ref S[1129]);
bool first_330 = !J.T(J.Get(J.Get(self, N.S, ref S[1130]), N.big, ref S[1131]));
Val go_331 = J.F0((_66) => { _ = M_audio.sfx_20((Val)("ember"), 1d);
_ = J.Set(self, N.fuse, ref S[1132], 1.6d);
_ = J.M(self, N.ride, ref S[1133], "rocket");
_ = J.Set(self, N.fly, ref S[1134], J.O(L20, 0d, 0d, 0d, 0d, 0d, 0d, 0d));
{ Arr t83 = J.It(J.Get(self, N.stars, ref S[1135])); for (int it83 = 0; it83 < t83.n; it83++) { Val s_332 = t83.a[it83];
{ _ = J.Set(s_332, N.got, ref S[1136], false);
_ = J.Set(J.Get(s_332, N.g, ref S[1138]), N.visible, ref S[1139], true);
} } }
return default(Val);
});
if (!first_330) { _ = J.C(go_331);
return default(Val);
}
_ = J.M(J.Get(G_329, N.story, ref S[1140]), N.scene, ref S[1141], J.A(J.A("juniper", "Right, that's everyone! We've all been on everything. Moss has been on the wheel twice!", "I always thought I'd have to light this by myself. I don't know why. Will you hold the other end for me?"), J.A("agnes", "Is that safe?"), J.A("juniper", "No!", "Go on, climb on! Somebody should see it from up there, and I think it should be you!")), go_331);
return default(Val);
}
public static Val Fair_37_picture(Val self, Val kind_333, Val c_334, Val col_335, Val p67_3) { Val S_336 = J.Def(p67_3) ? p67_3 : (Val)(1d);
Val pts_337 = default(Val);
Val tgt_343 = default(Val);
double cy_347 = default(double);
double sy_348 = default(double);
pts_337 = J.A();
Val add_338(double x_350, double y_351) => J.M(pts_337, N.push, ref S[1142], J.A(x_350, y_351));
Val arc_339(double cx_352, double cy_353, double rx_354, double ry_355, double n_356, double a0_357, Val p69_6) { Val a1_358 = J.Def(p69_6) ? p69_6 : (Val)(TAU_23);
{ double i_359 = 0d;
for (; (i_359 < n_356); i_359++) { { double a_360 = (a0_357 + (((J.N(a1_358) - a0_357) * i_359) / n_356));
_ = add_338((cx_352 + (Lib.Cos(a_360) * rx_354)), (cy_353 + (Lib.Sin(a_360) * ry_355)));
} } }
return default(Val);
}
Val line_340(double x1_361, double y1_362, double x2_363, double y2_364, double n_365) { { double i_366 = 0d;
for (; (i_366 < n_365); i_366++) { { _ = add_338((x1_361 + (((x2_363 - x1_361) * i_366) / n_365)), (y1_362 + (((y2_364 - y1_362) * i_366) / n_365)));
} } }
return default(Val);
}
if (J.Eq(kind_333, (Val)("wisp"))) { _ = arc_339(0d, (-3d), 7d, 7d, 60d, (Math.PI * 0.86d), (Math.PI * 2.14d));
_ = line_340((-6.2d), (-0.2d), 0d, 11d, 24d);
_ = line_340(6.2d, (-0.2d), 0d, 11d, 24d);
_ = arc_339((-2.4d), (-3d), 0.8d, 1.2d, 10d, 0d, default(Val));
_ = arc_339(2.4d, (-3d), 0.8d, 1.2d, 10d, 0d, default(Val));
_ = arc_339(0d, (-5d), 1.6d, 1.1d, 10d, Math.PI, TAU_23);
} else if (J.Eq(kind_333, (Val)("hare"))) { _ = arc_339(0d, (-4d), 6d, 5.4d, 46d, 0d, default(Val));
_ = arc_339((-2.6d), 6d, 1.5d, 6d, 32d, 0d, default(Val));
_ = arc_339(2.6d, 6d, 1.5d, 6d, 32d, 0d, default(Val));
_ = arc_339((-2.2d), (-3.4d), 0.7d, 0.9d, 8d, 0d, default(Val));
_ = arc_339(2.2d, (-3.4d), 0.7d, 0.9d, 8d, 0d, default(Val));
_ = arc_339(0d, (-5.6d), 0.6d, 0.4d, 6d, 0d, default(Val));
} else if (J.Eq(kind_333, (Val)("house"))) { _ = line_340((-6d), (-7d), 6d, (-7d), 18d);
_ = line_340((-6d), (-7d), (-6d), 1d, 14d);
_ = line_340(6d, (-7d), 6d, 1d, 14d);
_ = line_340((-7.6d), 0d, 0d, 7.4d, 20d);
_ = line_340(7.6d, 0d, 0d, 7.4d, 20d);
_ = line_340((-1.4d), (-7d), (-1.4d), (-2.6d), 8d);
_ = line_340(1.4d, (-7d), 1.4d, (-2.6d), 8d);
_ = line_340((-1.4d), (-2.6d), 1.4d, (-2.6d), 5d);
_ = line_340((-4d), (-7d), (-4.6d), (-11d), 8d);
_ = line_340(4d, (-7d), 4.6d, (-11d), 8d);
} else if (J.Eq(kind_333, (Val)("boat"))) { _ = arc_339(0d, (-3d), 9d, 6d, 36d, Math.PI, TAU_23);
_ = line_340((-9d), (-3d), 9d, (-3d), 26d);
_ = line_340(0d, (-3d), 0d, 10d, 18d);
_ = line_340(0d, 10d, 7.4d, (-1d), 20d);
_ = line_340(0d, 10d, (-5.4d), (-1d), 18d);
} else { { double i_367 = 0d;
for (; (i_367 < 150d); i_367++) { { double a_368 = (i_367 * 2.4d);
double r_369 = (Math.Sqrt((i_367 / 150d)) * 9d);
_ = add_338((Lib.Cos(a_368) * r_369), (Lib.Sin(a_368) * r_369));
} } }
}



double n_341 = J.Len(pts_337);
Val g_342 = (Val)new Three.BufferGeometry();
tgt_343 = Lib.New_Float32Array((n_341 * 3d));
Val pos_344 = Lib.New_Float32Array((n_341 * 3d));
Val cam_345 = J.Get(J.Get(J.Get(self, N.G, ref S[1143]), N.player, ref S[1144]), N.pos, ref S[1145]);
double yaw_346 = Lib.Atan2((J.Xn(cam_345, ref S[1146]) - J.Xn(c_334, ref S[1147])), (J.Zn(cam_345, ref S[1148]) - J.Zn(c_334, ref S[1149])));
cy_347 = Lib.Cos(yaw_346);
sy_348 = Lib.Sin(yaw_346);
_ = J.M(pts_337, N.forEach, ref S[1150], J.F2((_71, p71_0, i_372) => { Val x_370 = J.At(p71_0, 0d);
Val y_371 = J.At(p71_0, 1d);
_ = J.SetK(tgt_343, (J.N(i_372) * 3d), ((J.N(x_370) * cy_347) * J.N(S_336)));
_ = J.SetK(tgt_343, ((J.N(i_372) * 3d) + 1d), (J.N(y_371) * J.N(S_336)));
_ = J.SetK(tgt_343, ((J.N(i_372) * 3d) + 2d), (((-J.N(x_370)) * sy_348) * J.N(S_336)));
return default(Val);
}));
_ = J.M(g_342, N.setAttribute, ref S[1151], "position", (Val)new Three.BufferAttribute(pos_344, 3d));
Val m_349 = (Val)new Three.Points(g_342, (Val)new Three.PointsMaterial(J.O(L22, (J.T(out Val t85, J.Get(J.Get(self, N.G, ref S[1152]), N.glowTex, ref S[1153])) ? t85 : (J.T(out Val t86, J.Get(self, N.tex, ref S[1154])) ? t86 : (Val)J.Set(self, N.tex, ref S[1157], J.Get(J.Get(M_fx.glowSprite_24((Val)(16777215d), 1d, 1d), N.material, ref S[1155]), N.map, ref S[1156])))), col_335, (2.1d * J.N(S_336)), true, false, Three.AdditiveBlending, false)));
_ = J.M(J.Get(m_349, N.position, ref S[1158]), N.copy, ref S[1159], c_334);
_ = J.Set(m_349, N.frustumCulled, ref S[1160], false);
_ = J.Set(J.Get(m_349, N.userData, ref S[1162]), N.crisp, ref S[1163], true);
_ = J.M(J.Get(self, N.props, ref S[1164]), N.add, ref S[1165], m_349);
_ = J.M(J.Get(self, N.sky, ref S[1166]), N.push, ref S[1167], J.O(L23, m_349, tgt_343, 0d, (J.Eq(kind_333, (Val)("ball")) ? 1.9d : 4.6d), S_336));
return default(Val);
}
public static Val Fair_37_skies(Val self, Val dt_373) { { double i_374 = (J.Len(J.Get(self, N.sky, ref S[1168])) - 1d);
for (; (i_374 >= 0d); i_374--) { { Val q_375 = J.At(J.Get(self, N.sky, ref S[1169]), i_374);
Val a_376 = J.Get(J.Get(J.Get(J.Get(q_375, N.m, ref S[1170]), N.geometry, ref S[1171]), N.attributes, ref S[1172]), N.position, ref S[1173]);
_ = J.Set(q_375, N.t, ref S[1175], J.Add(J.Get(q_375, N.t, ref S[1174]), dt_373));
double k_377 = (1d - Math.Exp(((-J.N(J.Get(q_375, N.t, ref S[1176]))) * 5d)));
double f_378 = Lib.Max(0d, (J.N(J.Get(q_375, N.t, ref S[1177])) - (J.Gn(q_375, N.life, ref S[1178]) * 0.55d)));
{ double n_379 = 0d;
for (; (n_379 < J.N(J.Get(a_376, N.count, ref S[1180]))); n_379++) { { _ = J.SetK(J.Get(a_376, N.array, ref S[1183]), (n_379 * 3d), (J.N(J.At(J.Get(q_375, N.tgt, ref S[1182]), (n_379 * 3d))) * k_377));
_ = J.SetK(J.Get(a_376, N.array, ref S[1186]), ((n_379 * 3d) + 1d), ((J.N(J.At(J.Get(q_375, N.tgt, ref S[1185]), ((n_379 * 3d) + 1d))) * k_377) - (((f_378 * f_378) * 1.6d) * (1d + ((n_379 % 5d) * 0.3d)))));
_ = J.SetK(J.Get(a_376, N.array, ref S[1189]), ((n_379 * 3d) + 2d), (J.N(J.At(J.Get(q_375, N.tgt, ref S[1188]), ((n_379 * 3d) + 2d))) * k_377));
} } }
_ = J.Set(a_376, N.needsUpdate, ref S[1190], true);
_ = J.Set(J.Get(J.Get(q_375, N.m, ref S[1196]), N.material, ref S[1197]), N.opacity, ref S[1198], Lib.Max(0d, Lib.Min(1d, ((J.Gn(q_375, N.life, ref S[1193]) - J.N(J.Get(q_375, N.t, ref S[1194]))) / (J.Gn(q_375, N.life, ref S[1195]) * 0.45d)))));
if ((J.N(J.Get(q_375, N.t, ref S[1201])) > J.Gn(q_375, N.life, ref S[1202]))) { _ = J.M(J.Get(self, N.props, ref S[1203]), N.remove, ref S[1204], J.Get(q_375, N.m, ref S[1205]));
_ = J.M(J.Get(J.Get(q_375, N.m, ref S[1206]), N.geometry, ref S[1207]), N.dispose, ref S[1208]);
_ = J.M(J.Get(J.Get(q_375, N.m, ref S[1209]), N.material, ref S[1210]), N.dispose, ref S[1211]);
_ = J.M(J.Get(self, N.sky, ref S[1212]), N.splice, ref S[1213], i_374, 1d);
}
} } }
if (J.T((J.NN(out Val t92, J.Get(self, N.show, ref S[1214])) ? (Val)(J.Len(t92)) : default(Val)))) { _ = J.Set(self, N.showT, ref S[1216], (J.N(J.Get(self, N.showT, ref S[1215])) - J.N(dt_373)));
if ((J.N(J.Get(self, N.showT, ref S[1218])) <= 0d)) { Val t93 = J.M(J.Get(self, N.show, ref S[1219]), N.shift, ref S[1220]);
Val d_380 = J.At(t93, 0d);
Val k_381 = J.At(t93, 1d);
Val x_382 = J.At(t93, 2d);
Val y_383 = J.At(t93, 3d);
Val z_384 = J.At(t93, 4d);
Val c_385 = J.At(t93, 5d);
Val S_386 = J.At(t93, 6d);
_ = J.Set(self, N.showT, ref S[1223], (J.T(J.Len(J.Get(self, N.show, ref S[1221]))) ? J.At(J.At(J.Get(self, N.show, ref S[1222]), 0d), 0d) : (Val)(0d)));
_ = J.M(self, N.picture, ref S[1224], k_381, J.M(J.M(v_20, N.set, ref S[1225], J.Add(J.X(M_world.FAIR_126, ref S[1226]), x_382), Lib.Max(J.N(J.Add(J.Y(M_world.FAIR_126, ref S[1227]), y_383)), (J.Yn(J.Get(J.Get(J.Get(self, N.G, ref S[1228]), N.player, ref S[1229]), N.pos, ref S[1230]), ref S[1231]) + (J.Eq(k_381, (Val)("ball")) ? (J.N(y_383) - 80d) : 14d))), J.Add(J.Z(M_world.FAIR_126, ref S[1232]), z_384)), N.clone, ref S[1233]), c_385, S_386);
_ = M_audio.sfx_20((Val)((J.Eq(k_381, (Val)("ball")) ? "pop" : "thunder")), 1d);
if (!J.Eq(k_381, (Val)("ball"))) { _ = M_audio.sfx_20((Val)("spark"), 1d);
}
}
}
return default(Val);
}
public static Val Fair_37_fireworks(Val self, Val n_387) { Val l_388 = J.A();
{ double i_389 = 0d;
for (; (i_389 < J.N(n_387)); i_389++) { { _ = J.M(l_388, N.push, ref S[1234], J.A((0.35d + (Lib.Random() * 0.4d)), "ball", ((Lib.Random() - 0.5d) * 120d), (45d + (Lib.Random() * 30d)), ((Lib.Random() - 0.5d) * 120d), J.At(BULB_33, Math.Floor((Lib.Random() * 5d))), (1.1d + (Lib.Random() * 0.8d))));
} } }
_ = J.Set(self, N.show, ref S[1236], (Val)J.A0().AddAll((J.T(out Val t94, J.Get(self, N.show, ref S[1235])) ? t94 : J.A())).AddAll(l_388));
_ = J.Set(self, N.showT, ref S[1240], ((J.N(J.Get(self, N.showT, ref S[1238])) > 0d) ? J.Get(self, N.showT, ref S[1239]) : (Val)(0.05d)));
return default(Val);
}
public static Val Fair_37_bang(Val self) { Val G_390 = J.Get(self, N.G, ref S[1241]);
Val pl_391 = J.Get(G_390, N.player, ref S[1242]);
Val n_392 = J.Get(J.Get(self, N.fly, ref S[1243]), N.n, ref S[1244]);
bool first_393 = !J.T(J.Get(J.Get(self, N.S, ref S[1245]), N.big, ref S[1246]));
_ = J.Set(J.Get(self, N.rk, ref S[1248]), N.visible, ref S[1249], false);
{ Arr t96 = J.It(J.Get(self, N.stars, ref S[1250])); for (int it96 = 0; it96 < t96.n; it96++) { Val s_394 = t96.a[it96];
{ _ = J.Set(J.Get(s_394, N.g, ref S[1252]), N.visible, ref S[1253], false);
} } }
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = J.M(G_390, N.shake, ref S[1254], 1d);
_ = M_input.rumble_8(1d, 1d, 600d);
_ = M_fx.burst_22(J.Get(pl_391, N.pos, ref S[1255]), J.O(L11, 200d, 16765040d, 26d, 1.6d, 1d));
{ double i_395 = 0d;
for (; (i_395 < 5d); i_395++) { { _ = J.M(self, N.picture, ref S[1256], "ball", J.M(J.M(J.Get(pl_391, N.pos, ref S[1257]), N.clone, ref S[1258]), N.add, ref S[1259], J.M(v_20, N.set, ref S[1260], (Lib.Cos((i_395 * 1.26d)) * 26d), (((i_395 % 2d) * 12d) - 6d), (Lib.Sin((i_395 * 1.26d)) * 26d))), J.At(BULB_33, i_395), (1.6d + (J.N(n_392) * 0.03d)));
} } }
_ = J.M(self, N.off, ref S[1261], 0d, 9d, 13d);
_ = J.Set(J.Get(pl_391, N.pos, ref S[1264]), N.x, ref S[1265], J.X(M_world.FAIR_126, ref S[1263]));
_ = J.Set(J.Get(pl_391, N.pos, ref S[1268]), N.z, ref S[1269], (J.Zn(M_world.FAIR_126, ref S[1267]) - 30d));
_ = J.M(self, N.display, ref S[1270]);
_ = J.Set(self, N.showT, ref S[1271], 0.5d);
{ Arr t100 = J.Walk(J.Get(self, N.a, ref S[1272])); for (int it100 = 0; it100 < t100.n; it100++) { string id_396 = J.S(t100.a[it100]);
{ _ = J.M(J.GetK(J.Get(self, N.a, ref S[1273]), id_396), N.play, ref S[1274], "Cheer", true);
} } }
_ = J.M(J.Get(G_390, N.ui, ref S[1275]), N.objective, ref S[1276], string.Concat(J.S(n_392), " of 40 stars"), 5d);
if (first_393) { _ = J.Set(self, N.landT, ref S[1277], 1d);
}
_ = J.Set(self, N.back, ref S[1278], 25d);
return default(Val);
}
public static Val Fair_37_display(Val self) { Val Q_397 = J.A(J.A(1.1d, "wisp", 0d, 92d, (-190d), 16752704d, 3.4d), J.A(2.2d, "hare", (-95d), 86d, (-165d), 15253648d, 3.2d), J.A(1.8d, "house", 98d, 84d, (-165d), 16765040d, 3.2d), J.A(1.8d, "boat", 0d, 84d, (-185d), 9097471d, 3.4d));
_ = J.Set(self, N.show, ref S[1279], J.A());
{ Arr t101 = J.It(Q_397); for (int it101 = 0; it101 < t101.n; it101++) { Val q_398 = t101.a[it101];
{ _ = J.M(J.Get(self, N.show, ref S[1280]), N.push, ref S[1281], q_398);
{ double i_399 = 0d;
for (; (i_399 < 4d); i_399++) { { _ = J.M(J.Get(self, N.show, ref S[1282]), N.push, ref S[1283], J.A(0.22d, "ball", ((Lib.Random() - 0.5d) * 220d), (50d + (Lib.Random() * 50d)), ((-90d) - (Lib.Random() * 90d)), J.At(BULB_33, ((i_399 + J.N(J.M(Q_397, N.indexOf, ref S[1284], q_398))) % 5d)), 1.6d));
} } }
} } }
{ double i_400 = 0d;
for (; (i_400 < 14d); i_400++) { { _ = J.M(J.Get(self, N.show, ref S[1285]), N.push, ref S[1286], J.A(0.16d, "ball", ((Lib.Random() - 0.5d) * 200d), (45d + (Lib.Random() * 60d)), ((-40d) - (Lib.Random() * 120d)), J.At(BULB_33, (i_400 % 5d)), 1.9d));
} } }
return default(Val);
}
public static Val Fair_37_after(Val self) { Val G_401 = default(Val);
G_401 = J.Get(self, N.G, ref S[1287]);
_ = J.Set(J.Get(self, N.S, ref S[1289]), N.big, ref S[1290], 1d);
_ = J.M(self, N.prize, ref S[1291], 3d);
_ = J.M(G_401, N.save, ref S[1292]);
_ = J.M(J.Get(G_401, N.story, ref S[1293]), N.scene, ref S[1294], J.A(J.A("juniper", "I bet people could see that for miles!"), J.A("agnes", "Who do you think saw it, love?"), J.A("juniper", "I don't know. Whoever needs it next, I suppose.")), J.F0((_77) => { _ = J.M(J.Get(G_401, N.ui, ref S[1295]), N.banner, ref S[1296], "Nobody went to bed", "Morrow Fair", "Leave the lights on for whoever comes next");
_ = J.M(self, N.win, ref S[1297], "big", at_27((Val)((-6d)), (Val)((-26d)), default(Val)));
_ = J.M(self, N.display, ref S[1298]);
_ = J.Set(self, N.showT, ref S[1299], 1.5d);
return default(Val);
}));
return default(Val);
}
public static Val Fair_37_swing(Val self, Val dt_402, Val input_403, Val cam_404) { Val G_405 = J.Get(self, N.G, ref S[1300]);
Val pl_406 = J.Get(G_405, N.player, ref S[1301]);
Val none_407 = (Val)J.O0().Spread(input_403).Put(N.pressed, (Val)J.O0());
if ((!J.T(J.Get(self, N.mode, ref S[1302])) || (J.T(J.Get(self, N.seat, ref S[1303])) && (J.N(J.M(J.Get(pl_406, N.pos, ref S[1307]), N.distanceTo, ref S[1308], J.Get(self, N.seat, ref S[1309]))) > 9d)))) { if (J.Eq(J.Get(self, N.mode, ref S[1310]), (Val)("cart"))) { _ = J.Set(J.Get(self, N.car, ref S[1312]), N.on, ref S[1313], false);
}
if (J.Eq(J.Get(self, N.mode, ref S[1314]), (Val)("rocket"))) { _ = J.Set(self, N.fuse, ref S[1315], 0d);
_ = J.Set(J.Get(self, N.fly, ref S[1317]), N.y, ref S[1318], 0d);
{ Arr t105 = J.It(J.Get(self, N.stars, ref S[1319])); for (int it105 = 0; it105 < t105.n; it105++) { Val s_408 = t105.a[it105];
{ _ = J.Set(J.Get(s_408, N.g, ref S[1321]), N.visible, ref S[1322], false);
} } }
}
_ = J.M(self, N.off, ref S[1323]);
_ = J.M(pl_406, N.update, ref S[1324], dt_402, input_403, J.Get(cam_404, N.yaw, ref S[1325]), G_405);
return default(Val);
}
if (J.Eq(J.Get(self, N.mode, ref S[1326]), (Val)("cart"))) { Val c_409 = J.Get(self, N.car, ref S[1327]);
if (((J.T(J.Get(J.Get(input_403, N.pressed, ref S[1328]), N.jump, ref S[1329])) && !J.T(J.Get(c_409, N.air, ref S[1330]))) && (J.N(J.Get(c_409, N.u, ref S[1332])) > 0.17d))) { _ = J.Set(c_409, N.air, ref S[1333], true);
_ = J.Set(c_409, N.vy, ref S[1334], 13.5d);
_ = J.Set(c_409, N.y, ref S[1335], 0.05d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
}
if (J.T(J.Get(J.Get(input_403, N.pressed, ref S[1336]), N.dodge, ref S[1337]))) { Val t_410 = J.M(J.Get(self, N.rail, ref S[1338]), N.getTangentAt, ref S[1339], (J.N(J.Get(c_409, N.u, ref S[1340])) % 1d), v2_21);
_ = J.Set(c_409, N.on, ref S[1341], false);
_ = J.Set(c_409, N.u, ref S[1342], 0d);
_ = J.Set(c_409, N.sp, ref S[1343], 0d);
_ = J.Set(c_409, N.y, ref S[1344], 0d);
_ = J.Set(c_409, N.air, ref S[1345], false);
_ = J.M(self, N.off, ref S[1346], ((J.Xn(t_410, ref S[1347]) * 8d) + ((J.Xn(M_world.FAIR_126, ref S[1348]) - J.Xn(J.Get(pl_406, N.pos, ref S[1349]), ref S[1350])) * 0.12d)), 14d, ((J.Zn(t_410, ref S[1351]) * 8d) + ((J.Zn(M_world.FAIR_126, ref S[1352]) - J.Zn(J.Get(pl_406, N.pos, ref S[1353]), ref S[1354])) * 0.12d)));
_ = J.M(pl_406, N.update, ref S[1355], dt_402, none_407, J.Get(cam_404, N.yaw, ref S[1356]), G_405);
return default(Val);
}
_ = J.M(J.Get(self, N.rail, ref S[1357]), N.getPointAt, ref S[1358], (J.N(J.Get(c_409, N.u, ref S[1359])) % 1d), v_20);
_ = J.M(J.Get(self, N.rail, ref S[1360]), N.getTangentAt, ref S[1361], (J.N(J.Get(c_409, N.u, ref S[1362])) % 1d), v2_21);
_ = J.M(J.Get(pl_406, N.pos, ref S[1363]), N.set, ref S[1364], J.X(v_20, ref S[1365]), ((J.Yn(v_20, ref S[1366]) + 1.15d) + J.Yn(c_409, ref S[1367])), J.Z(v_20, ref S[1368]));
_ = J.Set(pl_406, N.yaw, ref S[1371], Lib.Atan2(J.Xn(v2_21, ref S[1369]), J.Zn(v2_21, ref S[1370])));
_ = J.Set(cam_404, N.yaw, ref S[1375], (J.Gn(cam_404, N.yaw, ref S[1372]) + (wrap_24(((J.Gn(pl_406, N.yaw, ref S[1373]) - Math.PI) - J.Gn(cam_404, N.yaw, ref S[1374]))) * Lib.Min(1d, (J.N(dt_402) * 3.4d)))));
_ = J.Set(G_405, N.camOut, ref S[1376], 2.5d);
_ = J.M(J.Get(pl_406, N.vel, ref S[1377]), N.set, ref S[1378], 0d, 0d, 0d);
_ = J.Set(self, N.seat, ref S[1381], J.M(J.Get(pl_406, N.pos, ref S[1379]), N.clone, ref S[1380]));
_ = J.M(pl_406, N.ridePose, ref S[1382], dt_402, G_405, 0d, (J.Yn(v2_21, ref S[1383]) * 0.6d));
} else if (J.Eq(J.Get(self, N.mode, ref S[1384]), (Val)("gun"))) { Val a_411 = J.Get(self, N.aim, ref S[1385]);
_ = J.Set(a_411, N.yaw, ref S[1388], wrap_24((J.Gn(a_411, N.yaw, ref S[1386]) - ((J.Gn(input_403, N.moveX, ref S[1387]) * J.N(dt_402)) * 0.8d))));
_ = J.Set(a_411, N.up, ref S[1391], clamp_25((J.N(J.Get(a_411, N.up, ref S[1389])) - ((J.Gn(input_403, N.moveY, ref S[1390]) * J.N(dt_402)) * 0.6d)), 0.35d, 1.35d));
_ = J.Set(cam_404, N.yaw, ref S[1395], (J.Gn(cam_404, N.yaw, ref S[1392]) + (wrap_24(((J.Gn(a_411, N.yaw, ref S[1393]) - Math.PI) - J.Gn(cam_404, N.yaw, ref S[1394]))) * Lib.Min(1d, (J.N(dt_402) * 5d)))));
_ = J.Set(G_405, N.camOut, ref S[1396], 5d);
_ = J.M(self, N.muzzle, ref S[1397], J.Get(pl_406, N.pos, ref S[1398]));
_ = J.Set(J.Tmp(out Val t107, J.Get(pl_406, N.pos, ref S[1399])), N.y, ref S[1401], (J.Yn(t107, ref S[1400]) - 0.5d));
_ = J.Set(pl_406, N.yaw, ref S[1403], J.Get(a_411, N.yaw, ref S[1402]));
_ = J.M(J.Get(pl_406, N.vel, ref S[1404]), N.set, ref S[1405], 0d, 0d, 0d);
_ = J.Set(self, N.seat, ref S[1408], J.M(J.Get(pl_406, N.pos, ref S[1406]), N.clone, ref S[1407]));
_ = J.M(pl_406, N.hangPose, ref S[1409], dt_402, G_405, 0d, 0d, "Idle");
if (J.T(J.Get(J.Get(input_403, N.pressed, ref S[1410]), N.dodge, ref S[1411]))) { _ = J.M(self, N.off, ref S[1412], ((-Lib.Sin(J.Gn(a_411, N.yaw, ref S[1413]))) * 5d), 8d, ((-Lib.Cos(J.Gn(a_411, N.yaw, ref S[1414]))) * 5d));
return default(Val);
}
if (J.T(J.Get(J.Get(input_403, N.pressed, ref S[1415]), N.jump, ref S[1416]))) { double c_412 = Lib.Cos(J.N(J.Get(a_411, N.up, ref S[1417])));
_ = J.Set(self, N.mode, ref S[1418], "shell");
_ = J.Set(self, N.sv, ref S[1422], (Val)new Three.Vector3(((Lib.Sin(J.Gn(a_411, N.yaw, ref S[1419])) * c_412) * SHOT_38), (Lib.Sin(J.N(J.Get(a_411, N.up, ref S[1420]))) * SHOT_38), ((Lib.Cos(J.Gn(a_411, N.yaw, ref S[1421])) * c_412) * SHOT_38)));
_ = J.Set(J.Tmp(out Val t108, J.Get(pl_406, N.pos, ref S[1423])), N.y, ref S[1425], (J.Yn(t108, ref S[1424]) + 0.5d));
_ = J.Set(self, N.seat, ref S[1428], J.M(J.Get(pl_406, N.pos, ref S[1426]), N.clone, ref S[1427]));
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_405, N.shake, ref S[1429], 0.6d);
_ = M_input.rumble_8(1d, 0.8d, 250d);
_ = M_fx.burst_22(J.Get(pl_406, N.pos, ref S[1430]), J.O(L11, 70d, 15788256d, 13d, 0.9d, 0.9d));
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1431]), (Val)("shell"))) { Val q_413 = J.Get(self, N.sv, ref S[1432]);
double o_414 = J.Yn(J.Get(pl_406, N.pos, ref S[1433]), ref S[1434]);
_ = J.Set(q_413, N.y, ref S[1436], (J.Yn(q_413, ref S[1435]) - (22d * J.N(dt_402))));
_ = J.M(J.Get(pl_406, N.pos, ref S[1437]), N.addScaledVector, ref S[1438], q_413, dt_402);
_ = J.Set(self, N.seat, ref S[1441], J.M(J.Get(pl_406, N.pos, ref S[1439]), N.clone, ref S[1440]));
_ = J.Set(pl_406, N.yaw, ref S[1444], Lib.Atan2(J.Xn(q_413, ref S[1442]), J.Zn(q_413, ref S[1443])));
_ = J.M(J.Get(pl_406, N.vel, ref S[1445]), N.copy, ref S[1446], q_413);
_ = J.M(pl_406, N.hangPose, ref S[1447], dt_402, G_405, ((Math.PI / 2d) - Lib.Atan2(J.Yn(q_413, ref S[1448]), Lib.Hypot(J.Xn(q_413, ref S[1449]), J.Zn(q_413, ref S[1450])))), 0d, "Jump_Idle");
_ = J.Set(G_405, N.camOut, ref S[1451], 4d);
_ = M_fx.spawn_19(J.Get(pl_406, N.pos, ref S[1452]), J.O(L24, 0d, 0d, 0d), J.O(L25, J.At(BULB_33, (Math.Floor((J.N(J.Get(self, N.t, ref S[1453])) * 20d)) % 5d)), 0.8d, 0.7d));
Val J_415 = J.Get(self, N.jp, ref S[1454]);
double d_416 = Lib.Hypot((J.Xn(J.Get(pl_406, N.pos, ref S[1455]), ref S[1456]) - J.Xn(J_415, ref S[1457])), (J.Zn(J.Get(pl_406, N.pos, ref S[1458]), ref S[1459]) - J.Zn(J_415, ref S[1460])));
if ((((d_416 < 5.2d) && (J.Yn(J.Get(pl_406, N.pos, ref S[1464]), ref S[1465]) < J.N(J.Add(J.Get(J_415, N.top, ref S[1466]), (Val)(0.6d))))) && (J.Yn(J.Get(pl_406, N.pos, ref S[1470]), ref S[1471]) > (J.N(J.Get(J_415, N.bottom, ref S[1472])) - 1d)))) { _ = J.M(self, N.off, ref S[1473], J.Get(J_415, N.vx, ref S[1474]), 21d, J.Get(J_415, N.vz, ref S[1475]));
_ = J.M(self, N.splat, ref S[1476], J.Get(pl_406, N.pos, ref S[1477]));
return default(Val);
}
if ((((J.T(J.Get(J.Get(input_403, N.pressed, ref S[1478]), N.jump, ref S[1479])) || J.T(J.Get(J.Get(input_403, N.pressed, ref S[1480]), N.dodge, ref S[1481]))) || (J.Yn(J.Get(pl_406, N.pos, ref S[1488]), ref S[1489]) < (M_world.groundAt_144(J.Xn(J.Get(pl_406, N.pos, ref S[1490]), ref S[1491]), J.Zn(J.Get(pl_406, N.pos, ref S[1492]), ref S[1493]), (o_414 + 1d)) + 0.3d))) || (J.Yn(J.Get(pl_406, N.pos, ref S[1497]), ref S[1498]) < (J.Yn(M_world.FAIR_126, ref S[1499]) + 1d)))) { _ = J.M(self, N.off, ref S[1500], (J.Xn(q_413, ref S[1501]) * 0.35d), Lib.Max(6d, (J.Yn(q_413, ref S[1502]) * 0.3d)), (J.Zn(q_413, ref S[1503]) * 0.35d));
if ((Lib.Hypot((J.Xn(J.Get(pl_406, N.pos, ref S[1510]), ref S[1511]) - J.Xn(J_415, ref S[1512])), (J.Zn(J.Get(pl_406, N.pos, ref S[1513]), ref S[1514]) - J.Zn(J_415, ref S[1515]))) < 13d)) { _ = J.M(J.Get(G_405, N.ui, ref S[1516]), N.objective, ref S[1517], "So close", 2d);
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1518]), (Val)("rocket"))) { Val f_417 = J.Get(self, N.fly, ref S[1519]);
_ = J.Set(f_417, N.t, ref S[1521], J.Add(J.Get(f_417, N.t, ref S[1520]), dt_402));
if ((J.N(J.Get(self, N.fuse, ref S[1523])) > 0d)) { _ = J.Set(self, N.fuse, ref S[1525], (J.N(J.Get(self, N.fuse, ref S[1524])) - J.N(dt_402)));
_ = M_fx.spawn_19(J.M(v_20, N.set, ref S[1526], J.X(J.Get(self, N.rp, ref S[1527]), ref S[1528]), (J.Yn(J.Get(self, N.rp, ref S[1529]), ref S[1530]) + 1.4d), J.Z(J.Get(self, N.rp, ref S[1531]), ref S[1532])), J.O(L24, ((Lib.Random() - 0.5d) * 6d), (Lib.Random() * 4d), ((Lib.Random() - 0.5d) * 6d)), J.O(L25, 16769168d, 0.4d, 0.5d));
if ((J.N(J.Get(self, N.fuse, ref S[1534])) <= 0d)) { _ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(G_405, N.shake, ref S[1535], 0.8d);
_ = M_fx.burst_22(J.Get(self, N.rp, ref S[1536]), J.O(L26, 120d, 16756832d, 16d, 1d, 0.9d, true));
}
} else { _ = J.Set(f_417, N.sp, ref S[1538], Lib.Min(30d, J.N(J.Add((J.T(out Val t109, J.Get(f_417, N.sp, ref S[1537])) ? t109 : (Val)(4d)), (Val)((J.N(dt_402) * 14d))))));
_ = J.Set(f_417, N.y, ref S[1541], (J.Yn(f_417, ref S[1539]) + (J.N(J.Get(f_417, N.sp, ref S[1540])) * J.N(dt_402))));
double c_421 = Lib.Cos(J.Gn(cam_404, N.yaw, ref S[1542]));
double s_422 = Lib.Sin(J.Gn(cam_404, N.yaw, ref S[1543]));
double ax_423 = ((c_421 * J.Gn(input_403, N.moveX, ref S[1544])) + (s_422 * J.Gn(input_403, N.moveY, ref S[1545])));
double az_424 = (((-s_422) * J.Gn(input_403, N.moveX, ref S[1546])) + (c_421 * J.Gn(input_403, N.moveY, ref S[1547])));
_ = J.Set(f_417, N.vx, ref S[1550], (J.Gn(f_417, N.vx, ref S[1548]) + (((ax_423 * 17d) - J.Gn(f_417, N.vx, ref S[1549])) * Lib.Min(1d, (J.N(dt_402) * 4d)))));
_ = J.Set(f_417, N.vz, ref S[1553], (J.Gn(f_417, N.vz, ref S[1551]) + (((az_424 * 17d) - J.Gn(f_417, N.vz, ref S[1552])) * Lib.Min(1d, (J.N(dt_402) * 4d)))));
_ = J.Set(f_417, N.x, ref S[1556], (J.Xn(f_417, ref S[1554]) + (J.Gn(f_417, N.vx, ref S[1555]) * J.N(dt_402))));
_ = J.Set(f_417, N.z, ref S[1559], (J.Zn(f_417, ref S[1557]) + (J.Gn(f_417, N.vz, ref S[1558]) * J.N(dt_402))));
double r_425 = Lib.Hypot(J.Xn(f_417, ref S[1560]), J.Zn(f_417, ref S[1561]));
if ((r_425 > 17d)) { _ = J.Set(f_417, N.x, ref S[1563], (J.Xn(f_417, ref S[1562]) * (17d / r_425)));
_ = J.Set(f_417, N.z, ref S[1565], (J.Zn(f_417, ref S[1564]) * (17d / r_425)));
}
{ double i_426 = 0d;
for (; (i_426 < 3d); i_426++) { { _ = M_fx.spawn_19(J.M(v_20, N.set, ref S[1566], ((J.Xn(J.Get(self, N.rp, ref S[1567]), ref S[1568]) + J.Xn(f_417, ref S[1569])) + (Lib.Random() - 0.5d)), ((J.Yn(J.Get(self, N.rp, ref S[1570]), ref S[1571]) + J.Yn(f_417, ref S[1572])) + 1d), ((J.Zn(J.Get(self, N.rp, ref S[1573]), ref S[1574]) + J.Zn(f_417, ref S[1575])) + (Lib.Random() - 0.5d))), J.O(L24, ((Lib.Random() - 0.5d) * 4d), (-14d), ((Lib.Random() - 0.5d) * 4d)), J.O(L25, J.At(BULB_33, Math.Floor((Lib.Random() * 5d))), 1.1d, 0.9d));
} } }
}
double x_418 = (J.Xn(J.Get(self, N.rp, ref S[1576]), ref S[1577]) + J.Xn(f_417, ref S[1578]));
double y_419 = (J.Yn(J.Get(self, N.rp, ref S[1579]), ref S[1580]) + J.Yn(f_417, ref S[1581]));
double z_420 = (J.Zn(J.Get(self, N.rp, ref S[1582]), ref S[1583]) + J.Zn(f_417, ref S[1584]));
_ = J.M(J.Get(J.Get(self, N.rk, ref S[1585]), N.position, ref S[1586]), N.set, ref S[1587], x_418, (y_419 + 1.6d), z_420);
_ = J.M(J.Get(J.Get(self, N.rk, ref S[1588]), N.rotation, ref S[1589]), N.set, ref S[1590], (J.Gn(f_417, N.vz, ref S[1591]) * 0.022d), 0d, ((-J.Gn(f_417, N.vx, ref S[1592])) * 0.022d));
_ = J.M(J.Get(pl_406, N.pos, ref S[1593]), N.set, ref S[1594], x_418, (y_419 + 4.6d), (z_420 - 1.75d));
_ = J.Set(pl_406, N.yaw, ref S[1595], 0d);
_ = J.M(J.Get(pl_406, N.vel, ref S[1596]), N.set, ref S[1597], 0d, 0d, 0d);
_ = J.Set(self, N.seat, ref S[1600], J.M(J.Get(pl_406, N.pos, ref S[1598]), N.clone, ref S[1599]));
_ = J.M(pl_406, N.ridePose, ref S[1601], dt_402, G_405, 0d, 0d);
_ = J.Set(G_405, N.camOut, ref S[1602], 9d);
{ Arr t110 = J.It(J.Get(self, N.stars, ref S[1603])); for (int it110 = 0; it110 < t110.n; it110++) { Val st_427 = t110.a[it110];
{ if ((!J.T(J.Get(st_427, N.got, ref S[1604])) && (J.N(J.M(J.Get(J.Get(st_427, N.g, ref S[1609]), N.position, ref S[1610]), N.distanceTo, ref S[1611], J.M(v_20, N.set, ref S[1612], x_418, (y_419 + 5d), z_420))) < 4.6d))) { _ = J.Set(st_427, N.got, ref S[1613], true);
_ = J.Set(J.Get(st_427, N.g, ref S[1615]), N.visible, ref S[1616], false);
_ = M_audio.bell_26(J.Add(J.At(J.A(0d, 2d, 4d, 7d, 9d), (J.N(J.Get(f_417, N.n, ref S[1617])) % 5d)), (Val)((Math.Floor((J.N(J.Get(f_417, N.n, ref S[1618])) / 5d)) * 3d))), 0.6d);
_ = (J.N(J.Set(f_417, N.n, ref S[1620], J.N(J.Get(f_417, N.n, ref S[1619])) + 1d)) - 1d);
_ = M_input.rumble_8(0.2d, 0.3d, 50d);
_ = M_fx.burst_22(J.Get(J.Get(st_427, N.g, ref S[1621]), N.position, ref S[1622]), J.O(L11, 22d, J.M(J.Get(J.Get(J.Get(st_427, N.g, ref S[1623]), N.material, ref S[1624]), N.color, ref S[1625]), N.getHex, ref S[1626]), 8d, 0.6d, 0.5d));
}
} } }
if ((J.Yn(f_417, ref S[1628]) > 275d)) { _ = J.M(self, N.bang, ref S[1629]);
}
}



_ = J.Set(pl_406, N.grounded, ref S[1630], false);
_ = J.Set(pl_406, N.standingOn, ref S[1631], Val.Null);
_ = J.Set(pl_406, N.lift, ref S[1632], 0d);
_ = J.Set(pl_406, N.airT, ref S[1633], 0d);
return default(Val);
}
public static Val Fair_37_cast(Val self, Val kind_428) { if ((!J.Eq(J.Get(J.Get(self, N.G, ref S[1634]), N.level, ref S[1635]), (Val)("fair")) || !J.Eq(J.Get(self, N.mode, ref S[1636]), (Val)("cart")))) { return (Val)(false);
}
if (J.Eq(kind_428, (Val)("ember"))) { _ = J.M(self, N.shoot, ref S[1637]);
return (Val)(true);
}
return (Val)(false);
}
public static Val Fair_37_hats(Val self) { _ = J.Set(self, N.hg, ref S[1675], J.M(HATS_36, N.map, ref S[1638], J.F2((_81, __429, i_430) => { Val o_433 = default(Val);
Val s_431 = J.New((Val)M_beasts.Sculpt_13);
Val g_432 = (Val)new Three.Group();
o_433 = (Val)new Three.Color();
if (J.Eq(i_430, (Val)(0d))) { _ = J.M(s_431, N.add, ref S[1639], M_beasts.egg_8(0.52d, 0.4d, 0.52d, J.F1((_82, q_436) => { _ = J.Set(q_436, N.y, ref S[1641], Lib.Max(0d, J.Yn(q_436, ref S[1640])));
return default(Val);
}), 26d, default(Val)), J.F1((_83, q_437) => J.M(o_433, N.set, ref S[1642], J.At(J.A(14174266d, 15777872d, 3832504d, 4889178d), (Math.Floor((((Lib.Atan2(J.Xn(q_437, ref S[1643]), J.Zn(q_437, ref S[1644])) / TAU_23) + 1d) * 8d)) % 4d)))));
_ = J.M(s_431, N.add, ref S[1645], M_beasts.tube_10(J.A(J.A(0d, 0.38d, 0d), J.A(0d, 0.56d, 0d)), J.A(0.03d, 0.03d), 5d, 2d, default(Val)), 9079444d);
Val p_435 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(p_435, N.add, ref S[1646], (Val)new Three.BoxGeometry(0.75d, 0.03d, 0.13d), 15253584d, J.A(0d, 0d, 0d), J.A(0.25d, 0d, 0d));
_ = J.Set(self, N.prop, ref S[1649], J.M(p_435, N.mesh, ref S[1647], J.Get(self, N.clay, ref S[1648]), g_432, J.A(0d, 0.57d, 0d)));
}
if (J.Eq(i_430, (Val)(1d))) { _ = J.M(s_431, N.add, ref S[1650], M_beasts.lathe_11(J.A(J.A(0.5d, 0d), J.A(0.55d, 0.04d), J.A(0.46d, 0.3d), J.A(0.42d, 0.32d), J.A(0.34d, 0.52d), J.A(0.2d, 0.58d), J.A(0.02d, 0.58d)), J.F1((_84, q_438) => { double a_439 = Lib.Atan2(J.Xn(q_438, ref S[1651]), J.Zn(q_438, ref S[1652]));
double k_440 = (1d + (Lib.Cos((a_439 * 9d)) * 0.07d));
_ = J.Set(q_438, N.x, ref S[1654], (J.Xn(q_438, ref S[1653]) * k_440));
_ = J.Set(q_438, N.z, ref S[1656], (J.Zn(q_438, ref S[1655]) * k_440));
return default(Val);
}), 54d), 13138506d);
}
if (J.Eq(i_430, (Val)(2d))) { _ = J.M(s_431, N.add, ref S[1657], M_beasts.lathe_11(J.A(J.A(0.46d, 0d), J.A(0.5d, 0.1d), J.A(0.5d, 0.22d)), Val.Null, 40d), 15253584d);
{ double k_441 = 0d;
for (; (k_441 < 7d); k_441++) { { double a_442 = ((k_441 / 7d) * TAU_23);
_ = J.M(s_431, N.add, ref S[1658], (Val)new Three.ConeGeometry(0.12d, 0.3d, 4d), 15253584d, J.A((Lib.Sin(a_442) * 0.49d), 0.34d, (Lib.Cos(a_442) * 0.49d)), J.A(0d, a_442, 0d));
} } }
_ = J.M(s_431, N.add, ref S[1659], M_beasts.egg_8(0.17d, 0.16d, 0.12d, Val.Null, 12d, default(Val)), 14192840d, J.A(0d, 0.17d, 0.52d));
_ = J.M(s_431, N.add, ref S[1660], (Val)new Three.ConeGeometry(0.05d, 0.16d, 5d), 5937738d, J.A(0d, 0.36d, 0.53d));
}
if (J.Eq(i_430, (Val)(3d))) { _ = J.M(s_431, N.add, ref S[1661], M_beasts.tube_10(J.A(J.A((-0.45d), (-0.06d), 0.05d), J.A(0d, 0.17d, 0.05d), J.A(0.45d, (-0.06d), 0.05d)), J.A(0.035d, 0.035d), 6d, 12d, default(Val)), 5913210d);
{ Arr t112 = (kept99 ??= J.It(J.A((-1d), 1d))); for (int it112 = 0; it112 < t112.n; it112++) { Val e_443 = t112.a[it112];
{ Val pts_444 = J.A();
{ double k_445 = 0d;
for (; (k_445 <= 24d); k_445++) { { _ = J.M(pts_444, N.push, ref S[1662], J.A(((J.N(e_443) * (0.2d + (k_445 * 0.007d))) + (Lib.Cos((k_445 * 1.3d)) * 0.035d)), (0.12d + (k_445 * 0.019d)), (0.05d + (Lib.Sin((k_445 * 1.3d)) * 0.035d))));
} } }
_ = J.M(s_431, N.add, ref S[1663], M_beasts.tube_10(pts_444, J.A(0.012d, 0.012d), 4d, 50d, default(Val)), 14211296d);
{ double k_446 = 0d;
for (; (k_446 < 5d); k_446++) { { _ = J.M(s_431, N.add, ref S[1664], (Val)new Three.ConeGeometry(0.07d, 0.17d, 4d), 16767050d, J.A(((J.N(e_443) * 0.37d) + (Lib.Sin((k_446 * 1.257d)) * 0.09d)), (0.66d + (Lib.Cos((k_446 * 1.257d)) * 0.09d)), 0.05d), J.A(0d, 0d, ((-k_446) * 1.257d)));
} } }
_ = J.M(s_431, N.add, ref S[1665], M_beasts.egg_8(0.09d, 0.09d, 0.06d, Val.Null, 8d, default(Val)), 16767050d, J.A((J.N(e_443) * 0.37d), 0.66d, 0.05d));
} } }
}
Val m_434 = J.M(s_431, N.mesh, ref S[1666], J.Get(self, N.clay, ref S[1667]), g_432);
_ = J.Set(J.Get(m_434, N.userData, ref S[1669]), N.crisp, ref S[1670], true);
_ = J.Set(m_434, N.castShadow, ref S[1671], true);
_ = J.Set(J.Get(g_432, N.userData, ref S[1673]), N.global, ref S[1674], true);
return g_432;
})));
_ = J.Set(self, N.hatOn, ref S[1676], (-1d));
_ = J.Set(self, N.worn, ref S[1677], Val.Null);
return default(Val);
}
public static Val Fair_37_prize(Val self, Val i_447) { if (!J.T((J.NN(out Val t115, J.Get(J.Get(self, N.S, ref S[1678]), N.hats, ref S[1679])) ? J.M(t115, N.includes, ref S[1680], i_447) : default(Val)))) { _ = J.M((J.T(out Val t117, J.Get(J.Tmp(out Val t116, J.Get(self, N.S, ref S[1681])), N.hats, ref S[1682])) ? t117 : (Val)J.Set(t116, N.hats, ref S[1683], J.A())), N.push, ref S[1684], i_447);
}
_ = J.Set(J.Get(self, N.S, ref S[1686]), N.hat, ref S[1687], i_447);
_ = Lib.setTimeout(J.F0((_86) => J.M(J.Get(J.Get(self, N.G, ref S[1688]), N.ui, ref S[1689]), N.hint, ref S[1690], string.Concat(J.S(J.At(J.GetK(HATS_36, i_447), 1d)), ". It suits you."), 5d)), 2500d);
_ = J.M(J.Get(self, N.G, ref S[1691]), N.save, ref S[1692]);
return default(Val);
}
public static Val Fair_37_wear(Val self) { Val S_448 = J.Get(self, N.S, ref S[1693]);
Val i_449 = (J.NN(out Val t119, J.Get(S_448, N.hat, ref S[1694])) ? t119 : (Val)((-1d)));
Val h_450 = (J.NN(out Val t122, J.Get(J.Get(J.Get(self, N.G, ref S[1695]), N.player, ref S[1696]), N.look, ref S[1697])) && J.NN(out Val t121, J.Get(t122, N.man, ref S[1698])) && J.NN(out Val t120, J.Get(t121, N.b, ref S[1699])) ? J.Get(t120, N.head, ref S[1700]) : default(Val));
if (!J.T(h_450)) { return default(Val);
}
if ((!J.Eq(J.Get(self, N.hatOn, ref S[1701]), i_449) || !J.Eq(J.Get(self, N.worn, ref S[1702]), h_450))) { { Arr t123 = J.It(J.Get(self, N.hg, ref S[1703])); for (int it123 = 0; it123 < t123.n; it123++) { Val g_451 = t123.a[it123];
{ if (J.NN(out Val t124, J.Get(g_451, N.parent, ref S[1704]))) { _ = J.M(t124, N.remove, ref S[1705], g_451); }
} } }
_ = J.Set(self, N.hatOn, ref S[1706], i_449);
_ = J.Set(self, N.worn, ref S[1707], h_450);
if ((J.N(i_449) >= 0d)) { Val g_452 = J.GetK(J.Get(self, N.hg, ref S[1708]), i_449);
_ = J.M(h_450, N.add, ref S[1709], g_452);
_ = J.Set(g_452, N.matrixAutoUpdate, ref S[1710], true);
Val m_453 = J.M(J.M(J.Get(J.Get(h_450, N.userData, ref S[1711]), N.inv, ref S[1712]), N.clone, ref S[1713]), N.multiply, ref S[1714], J.M((Val)new Three.Matrix4(), N.makeTranslation, ref S[1715], 0d, HAT_Y_39, HAT_Z_40));
_ = J.M(m_453, N.decompose, ref S[1716], J.Get(g_452, N.position, ref S[1717]), J.Get(g_452, N.quaternion, ref S[1718]), J.Get(g_452, N.scale, ref S[1719]));
}
}
if (J.Eq(i_449, (Val)(0d))) { _ = J.Set(J.Tmp(out Val t125, J.Get(J.Get(self, N.prop, ref S[1720]), N.rotation, ref S[1721])), N.y, ref S[1727], (J.Yn(t125, ref S[1722]) + (0.05d + ((J.T(out double t126, J.N(J.M(J.Get(J.Get(J.Get(self, N.G, ref S[1723]), N.player, ref S[1724]), N.vel, ref S[1725]), N.length, ref S[1726]))) ? t126 : 0d) * 0.03d))));
}
return default(Val);
}
public static Val Fair_37_come(Val self) { { Arr t127 = J.It(FOLK_34); for (int it127 = 0; it127 < t127.n; it127++) { Val id_454 = J.At(t127.a[it127], 0d);
Val x_455 = J.At(t127.a[it127], 1d);
Val z_456 = J.At(t127.a[it127], 2d);
Val need_457 = J.At(t127.a[it127], 3d);
{ if ((!J.T(J.GetK(J.Get(self, N.a, ref S[1728]), id_454)) && (!J.T(need_457) || J.T((J.NN(out Val t128, J.GetK(J.Get(J.Get(self, N.G, ref S[1729]), N.state, ref S[1730]), need_457)) ? J.Get(t128, N.met, ref S[1731]) : default(Val)))))) { Val p_458 = at_27(x_455, z_456, default(Val));
Val a_459 = J.SetK(J.Get(self, N.a, ref S[1735]), id_454, J.New((Val)M_kin.Actor_24, id_454, p_458, J.Get(J.Get(self, N.G, ref S[1733]), N.scene, ref S[1734]), "fair"));
_ = J.M(a_459, N.stand, ref S[1736]);
_ = J.Set(a_459, N.yaw, ref S[1737], Lib.Atan2((-J.N(x_455)), (-J.N(z_456))));
_ = J.SetK(J.Get(self, N.spot, ref S[1739]), id_454, p_458);
if (J.Is1(out Val t131, J.Get(self, N.G, ref S[1740])) && J.NN(out Val t132, J.Get(t131, N.placeNew, ref S[1741]))) { _ = J.CS(t132, t131, J.Get(a_459, N.model, ref S[1742])); }
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Fair_37_lines(Val self, Val id_460) { return J.M(self, N.pick, ref S[1743], id_460, J.CS(J.GetK(J.Tmp(out Val t133, TALK_35), id_460), t133, J.Get(self, N.S, ref S[1744])));
}
public static Val Fair_37_board(Val self, Val p_461) { Val S_462 = default(Val);
if (J.T(J.Get(self, N.mode, ref S[1745]))) { return Val.Null;
}
S_462 = J.Get(self, N.S, ref S[1746]);
string X_463 = "<span class=\"btn x\">X</span> ";
if (((!J.T(J.Get(J.Get(self, N.car, ref S[1747]), N.on, ref S[1748])) && J.Eq(J.Get(J.Get(self, N.car, ref S[1749]), N.u, ref S[1750]), (Val)(0d))) && (J.N(J.M(p_461, N.distanceTo, ref S[1753], J.Get(self, N.stnAt, ref S[1754]))) < 4.5d))) { return J.O(L27, (X_463 + "Get in"), J.F0((_91) => J.M(self, N.boardCart, ref S[1755])));
}
if ((Lib.Hypot((J.Xn(p_461, ref S[1762]) - J.Xn(J.Get(self, N.gp, ref S[1763]), ref S[1764])), (J.Zn(p_461, ref S[1765]) - J.Zn(J.Get(self, N.gp, ref S[1766]), ref S[1767]))) < 4d)) { return J.O(L27, (X_463 + "Climb into the cannon"), J.F0((_92) => { _ = J.M(self, N.ride, ref S[1768], "gun");
_ = J.M(J.Get(J.Get(self, N.G, ref S[1769]), N.ui, ref S[1770]), N.hint, ref S[1771], "<span class=\"btn a\">A</span> to go off", 5d);
return default(Val);
}));
}
if (((J.T(J.M(self, N.ready, ref S[1772])) && J.T(J.Get(J.Get(self, N.rk, ref S[1773]), N.visible, ref S[1774]))) && (Lib.Hypot((J.Xn(p_461, ref S[1781]) - J.Xn(J.Get(self, N.rp, ref S[1782]), ref S[1783])), (J.Zn(p_461, ref S[1784]) - J.Zn(J.Get(self, N.rp, ref S[1785]), ref S[1786]))) < 4.6d))) { return J.O(L27, (X_463 + "Get on the rocket"), J.F0((_93) => J.M(self, N.light, ref S[1787])));
}
if ((J.T((J.NN(out Val t134, J.Get(S_462, N.hats, ref S[1788])) ? (Val)(J.Len(t134)) : default(Val))) && (Lib.Hypot((J.Xn(p_461, ref S[1795]) - J.Xn(J.Get(self, N.hatAt, ref S[1796]), ref S[1797])), (J.Zn(p_461, ref S[1798]) - J.Zn(J.Get(self, N.hatAt, ref S[1799]), ref S[1800]))) < 4d))) { return J.O(L27, (X_463 + "Try a hat"), J.F0((_94) => { Val l_464 = (Val)J.A0().AddAll(J.Get(S_462, N.hats, ref S[1801])).Add((-1d));
double i_465 = J.N(J.M(l_464, N.indexOf, ref S[1802], (J.NN(out Val t135, J.Get(S_462, N.hat, ref S[1803])) ? t135 : (Val)((-1d)))));
_ = J.Set(S_462, N.hat, ref S[1804], J.At(l_464, ((i_465 + 1d) % J.Len(l_464))));
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[1805]), N.ui, ref S[1806]), N.hint, ref S[1807], ((J.N(J.Get(S_462, N.hat, ref S[1809])) < 0d) ? (Val)("Your own hair") : J.At(J.GetK(HATS_36, J.Get(S_462, N.hat, ref S[1810])), 1d)), 3d);
_ = J.M(J.Get(self, N.G, ref S[1811]), N.save, ref S[1812]);
return default(Val);
}));
}
return Val.Null;
}
public static Val Fair_37_next(Val self) { Val S_466 = J.Get(self, N.S, ref S[1813]);
if ((J.T(J.M(self, N.ready, ref S[1814])) && !J.T(J.Get(S_466, N.big, ref S[1815])))) { return J.O(L28, "Juniper is ready to light the big one", J.Get(self, N.rp, ref S[1816]), "fair");
}
if (!J.T(J.Get(S_466, N.dip, ref S[1817]))) { return J.O(L28, "Ride the big dipper", J.Get(self, N.stnAt, ref S[1818]), "fair");
}
if (!J.T(J.Get(S_466, N.jelly, ref S[1819]))) { return J.O(L28, "Get in the cannon", J.Get(self, N.gp, ref S[1820]), "fair");
}
if (!J.T(J.Get(S_466, N.strong, ref S[1821]))) { return J.O(L28, "Ring the bell", J.Get(self, N.sp, ref S[1822]), "fair");
}
return Val.Null;
}
public static Val Fair_37_update(Val self, Val dt_467) { Val G_468 = J.Get(self, N.G, ref S[1823]);
Val S_469 = J.Get(self, N.S, ref S[1824]);
Val pl_470 = J.Get(G_468, N.player, ref S[1825]);
_ = J.M(self, N.wear, ref S[1826]);
if (!J.T(J.M(self, N.tick, ref S[1827], dt_467))) { if (J.T(J.Get(self, N.mode, ref S[1828]))) { _ = J.M(self, N.off, ref S[1829]);
}
return default(Val);
}
if (!J.T(J.Get(self, N.bm, ref S[1830]))) { _ = J.M(self, N.strung, ref S[1831]);
}
_ = J.Set(self, N.popT, ref S[1833], (J.N((J.T(out Val t136, J.Get(self, N.popT, ref S[1832])) ? t136 : (Val)(0d))) - J.N(dt_467)));
if ((J.N(J.Get(self, N.popT, ref S[1835])) <= 0d)) { _ = J.Set(self, N.popT, ref S[1836], 0.25d);
_ = J.M(self, N.come, ref S[1837]);
}
if (!J.Eq(J.Get(G_468, N.level, ref S[1838]), (Val)("fair"))) { return default(Val);
}
_ = J.Set(S_469, N.open, ref S[1839], 1d);
_ = J.M(self, N.roll, ref S[1840], dt_467);
_ = J.M(self, N.lanterns, ref S[1841], dt_467);
_ = J.M(self, N.turn, ref S[1842], dt_467);
_ = J.M(self, N.puckMove, ref S[1843], dt_467);
_ = J.M(self, N.jelly, ref S[1844], dt_467);
_ = J.M(self, N.gun, ref S[1845], dt_467);
_ = J.M(self, N.skies, ref S[1846], dt_467);
if (((J.N(J.Get(self, N.back, ref S[1848])) > 0d) && (J.Set(self, N.back, ref S[1852], (J.N(J.Get(self, N.back, ref S[1851])) - J.N(dt_467))) <= 0d))) { _ = J.Set(J.Get(self, N.rk, ref S[1854]), N.visible, ref S[1855], true);
_ = J.Set(J.Tmp(out Val t138, J.M(J.Get(J.Get(self, N.rk, ref S[1856]), N.position, ref S[1857]), N.copy, ref S[1858], J.Get(self, N.rp, ref S[1859]))), N.y, ref S[1861], (J.Yn(t138, ref S[1860]) + 1.6d));
_ = J.M(J.Get(J.Get(self, N.rk, ref S[1862]), N.rotation, ref S[1863]), N.set, ref S[1864], 0d, 0d, 0d);
}
Val J_471 = J.Get(self, N.jp, ref S[1865]);
if ((J.Gn(J_471, N.bounceT, ref S[1867]) > 0.3d)) { _ = J.M(self, N.splat, ref S[1868], J.Get(pl_470, N.pos, ref S[1869]));
}
if ((((((J.T(J.Get(self, N.landT, ref S[1870])) && J.T(J.Get(pl_470, N.grounded, ref S[1871]))) && !J.T(J.Get(G_468, N.celeb, ref S[1872]))) && !J.T(J.Get(G_468, N.hang, ref S[1873]))) && J.T(J.Get(G_468, N.ui, ref S[1874]))) && (J.N(J.Set(self, N.landT, ref S[1878], J.Add(J.Get(self, N.landT, ref S[1877]), dt_467))) > 2.2d))) { _ = J.Set(self, N.landT, ref S[1879], 0d);
_ = J.M(self, N.after, ref S[1880]);
}
if ((J.T(J.Get(S_469, N.big, ref S[1881])) && !J.T((J.NN(out Val t139, J.Get(self, N.show, ref S[1882])) ? (Val)(J.Len(t139)) : default(Val))))) { _ = J.Set(self, N.fw, ref S[1884], ((J.NN(out Val t140, J.Get(self, N.fw, ref S[1883])) ? J.N(t140) : 12d) - J.N(dt_467)));
if ((J.Gn(self, N.fw, ref S[1886]) <= 0d)) { _ = J.Set(self, N.fw, ref S[1887], (9d + (Lib.Random() * 9d)));
_ = J.M(self, N.fireworks, ref S[1888], (2d + Math.Floor((Lib.Random() * 3d))));
}
}
if ((((J.T(J.M(self, N.ready, ref S[1889])) && !J.T(J.Get(S_469, N.big, ref S[1890]))) && !J.T(J.Get(self, N.mode, ref S[1891]))) && !J.T(J.Get(G_468, N.celeb, ref S[1892])))) { _ = J.M(self, N.once, ref S[1893], "rdy", "juniper", "I think everyone's here! Come on, I can't wait any longer!", 5d);
}
if (J.T(J.Get(J.Get(J.Get(self, N.hs, ref S[1894]), N.g, ref S[1895]), N.visible, ref S[1896]))) { _ = J.M(J.Get(J.Get(self, N.hs, ref S[1897]), N.ears, ref S[1898]), N.forEach, ref S[1899], J.F2((_97, e_472, i_473) => { _ = J.Set(J.Get(e_472, N.rotation, ref S[1902]), N.x, ref S[1903], ((-0.15d) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1901])) * 2d)), i_473))) * 0.08d)));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(J.Get(self, N.hs, ref S[1908]), N.body, ref S[1909]), N.position, ref S[1910]), N.y, ref S[1911], (1.05d + (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[1907])) * 5d))) * 0.12d)));
}
if ((!J.T(J.Get(J.Get(self, N.said, ref S[1912]), N.hi, ref S[1913])) && J.T(J.Get(pl_470, N.grounded, ref S[1914])))) { _ = J.Set(J.Get(self, N.said, ref S[1916]), N.hi, ref S[1917], 1d);
_ = J.M(self, N.call, ref S[1918], "moss", "Oh good, it's you! Will you stand next to me?", 5d);
}
return default(Val);
}
public static double wrap_24(double a_41) => Lib.Atan2(Lib.Sin(a_41), Lib.Cos(a_41));
public static double clamp_25(double x_42, double a_43, double b_44) => Lib.Max(a_43, Lib.Min(b_44, x_42));
public static Val rng_26(double s_45) => J.F0((_101) => (Val)(((s_45 = ((s_45 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val at_27(Val x_46, Val z_47, Val p102_2) { Val up_48 = J.Def(p102_2) ? p102_2 : (Val)(0d);
return (Val)new Three.Vector3(J.Add(J.X(M_world.FAIR_126, ref S[1919]), x_46), J.Add((Val)((J.Yn(M_world.FAIR_126, ref S[1920]) + M_world.fairH_127(x_46, z_47))), up_48), J.Add(J.Z(M_world.FAIR_126, ref S[1921]), z_47)); }
}
}
