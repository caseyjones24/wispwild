// Written by unity/tools/translate from src/wick.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_wick {
static readonly Site[] S = new Site[2445];
static readonly Lit L0 = new Lit(N.agnes, N.tully, N.fitch, N.gus, N.dot, N.juniper);
static readonly Lit L1 = new Lit(N.x, N.z, N.col, N.roof, N.who, N.no, N.yes);
static readonly Lit L2 = new Lit(N.x, N.z, N.col, N.roof, N.who, N.no, N.yes, N.empty);
static readonly Lit L3 = new Lit(N.mill, N.bluff, N.land);
static readonly Lit L4 = new Lit(N.tex, N.grain);
static readonly Lit L5 = new Lit(N.pos, N.wave, N.awake);
static readonly Lit L6 = new Lit(N.pos, N.lv, N.off);
static readonly Lit L7 = new Lit(N.state, N.seed);
static readonly Lit L8 = new Lit(N.visible);
static readonly Lit L9 = new Lit(N.a, N.b, N.w, N.hall);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L13 = new Lit(N.tex);
static readonly Lit L14 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.bounce);
static readonly Lit L15 = new Lit(N.p, N.k, N.y, N.on, N.t);
static readonly Lit L16 = new Lit(N.m, N.p, N.t);
static readonly Lit L17 = new Lit(N.agnes, N.tully, N.fitch, N.gus, N.dot);
static readonly Lit L18 = new Lit(N.html, N.act);
static readonly Lit L19 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L20 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L21 = new Lit(N.k, N.line, N.t);
static readonly Lit L22 = new Lit(N.t, N.a);
static readonly Lit L23 = new Lit(N.col, N.spot, N.seed, N.state);
static readonly Lit L24 = new Lit(N.id, N.g, N.k, N.side);
static readonly Lit L25 = new Lit(N.t, N.prog, N.last, N.n, N.@out);
static readonly Lit L26 = new Lit(N.t, N.wave, N.left, N.next);
static readonly Lit L27 = new Lit(N.top, N.hor, N.fog, N.sun, N.hemi, N.sea);
static readonly Lit L28 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L29 = new Lit(N.m, N.a, N.foe, N.t);
static readonly Lit L30 = new Lit(N.k, N.t, N.n, N.of);
static readonly Lit L31 = new Lit(N.title, N.rows);
static readonly Lit L32 = new Lit(N.t, N.at, N.lv);
static readonly Lit L33 = new Lit(N.x, N.y, N.z);
static readonly Lit L34 = new Lit(N.color, N.life, N.size);
public static Val v_32;
public static Val v2_33;
public static double TAU_34;
public static Val NAMES_37;
public static Val HOMES_38;
public static Val PADS_39;
public static double PUMP_40;
public static double HOLD_T_41;
public static readonly Cls Nightling_42 = new Cls("Nightling");
public static readonly Cls Wick_43 = new Cls("Wick");
static Arr kept322;
static Arr kept323;
static Arr kept324;
static Arr kept325;
static Arr kept326;
static Arr kept327;
static Arr kept328;
static Arr kept329;
static Arr kept330;
static Arr kept331;
static Arr kept332;
static Arr kept333;
static Arr kept334;
static Arr kept335;
static Arr kept336;
static Arr kept337;
static Arr kept338;
static Arr kept339;
static Val at_36_c; public static Val at_36_v { get { if (!J.NN(at_36_c)) at_36_c = J.F3((_, a0, a1, a2) => at_36(a0, a1, a2)); return at_36_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_32 = default(Val); v2_33 = default(Val); TAU_34 = default(double); NAMES_37 = default(Val); HOMES_38 = default(Val); PADS_39 = default(Val); PUMP_40 = default(double); HOLD_T_41 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_levels.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_beasts.Init();
M_kin.Init();
M_cottage.Init();
M_balloon.Init();
M_pig.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_32 = (Val)new Three.Vector3();
v2_33 = (Val)new Three.Vector3();
TAU_34 = (Math.PI * 2d);
NAMES_37 = J.O(L0, "Agnes", "Tully, the baker", "Fitch", "Gus", "Dot Pobble", "Juniper");
HOMES_38 = J.A(J.O(L1, (-14d), 20d, 15326400d, 12622410d, "Fitch", "Mom says we have to pretend nobody's home. I'm not supposed to tell anyone.", "It's warm! Mom, the wall's getting warm!"), J.O(L1, (-25d), (-3d), 14271652d, 11043390d, "Gus", "Go away, please. We've already given all we can.", "Is that my chimney smoking? Did you light my chimney?"), J.O(L1, (-10d), (-28d), 14995392d, 12095044d, "Dot Pobble", "Quiet, Mo. Hold the cat and don't make a sound.", "The kettle's boiling! Mo, we've got hot water again!"), J.O(L1, 11d, (-29d), 13620420d, 11831872d, "Agnes", "There's nobody in here! Try next door. There's nobody in there either!", "Hey! Who said you could light my fire?"), J.O(L1, 26d, (-4d), 15258800d, 12885068d, "Tully", "We're closed. We've been closed for three years.", "Somebody's lit my oven! I can smell toast!"), J.O(L2, 12d, 23d, 13158612d, 10127962d, "Agnes", "Don't bother with that one. It's empty.", "Well, somebody had to do it. Thank you.", 1d));
PADS_39 = J.O(L3, J.A((-40d), (-40d)), J.A(54d, (-37d)), J.A(6d, 76d));
PUMP_40 = 34d;
HOLD_T_41 = 11d;
Nightling_42.Setup((Val)M_entities.Gloomling_79);
Nightling_42.ctor = (Fn)J.F4(Nightling_42_ctor).o;
Nightling_42.Method(N.build, J.F1(Nightling_42_build));
Nightling_42.Method(N.damage, J.F5(Nightling_42_damage));
Nightling_42.Method(N.update, J.F2(Nightling_42_update));
Wick_43.Setup(default(Val));
Wick_43.ctor = (Fn)J.F1(Wick_43_ctor).o;
Wick_43.Method(N.lights, J.F0(Wick_43_lights));
Wick_43.Method(N.jobs, J.F0(Wick_43_jobs));
Wick_43.Method(N.put, J.F3(Wick_43_put));
Wick_43.Method(N.lamp, J.F3(Wick_43_lamp));
Wick_43.Method(N.cottage, J.F2(Wick_43_cottage));
Wick_43.Method(N.buildSquare, J.F0(Wick_43_buildSquare));
Wick_43.Method(N.buildMill, J.F0(Wick_43_buildMill));
Wick_43.Method(N.buildBakery, J.F0(Wick_43_buildBakery));
Wick_43.Method(N.buildFields, J.F0(Wick_43_buildFields));
Wick_43.Method(N.drawPump, J.F1(Wick_43_drawPump));
Wick_43.Method(N.buildTrack, J.F0(Wick_43_buildTrack));
Wick_43.Method(N.on, J.F2(Wick_43_on));
Wick_43.Method(N.yawAt, J.F1(Wick_43_yawAt));
Wick_43.Method(N.people, J.F0(Wick_43_people));
Wick_43.Method(N.at, J.F1(Wick_43_at));
Wick_43.Method(N.named, J.F1(Wick_43_named));
Wick_43.Method(N.call, J.F3(Wick_43_call));
Wick_43.Method(N.once, J.F4(Wick_43_once));
Wick_43.Method(N.win, J.F2(Wick_43_win));
Wick_43.Method(N.lines, J.F1(Wick_43_lines));
Wick_43.Method(N.talk, J.F1(Wick_43_talk));
Wick_43.Method(N.interact, J.F1(Wick_43_interact));
Wick_43.Method(N.light, J.F1(Wick_43_light));
Wick_43.Method(N.open, J.F0(Wick_43_open));
Wick_43.Method(N.tamed, J.F0(Wick_43_tamed));
Wick_43.Method(N.spots, J.F0(Wick_43_spots));
Wick_43.Method(N.hide, J.F1(Wick_43_hide));
Wick_43.Method(N.found, J.F0(Wick_43_found));
Wick_43.Method(N.grind, J.F1(Wick_43_grind));
Wick_43.Method(N.load, J.F1(Wick_43_load));
Wick_43.Method(N.carry, J.F1(Wick_43_carry));
Wick_43.Method(N.lunch, J.F0(Wick_43_lunch));
Wick_43.Method(N.startRace, J.F0(Wick_43_startRace));
Wick_43.Method(N.raceStep, J.F1(Wick_43_raceStep));
Wick_43.Method(N.endRace, J.F1(Wick_43_endRace));
Wick_43.Method(N.startNight, J.F0(Wick_43_startNight));
Wick_43.Method(N.bite, J.F2(Wick_43_bite));
Wick_43.Method(N.roar, J.F0(Wick_43_roar));
Wick_43.Method(N.nightStep, J.F1(Wick_43_nightStep));
Wick_43.Method(N.turnip, J.F2(Wick_43_turnip));
Wick_43.Method(N.endNight, J.F0(Wick_43_endNight));
Wick_43.Method(N.dawn, J.F0(Wick_43_dawn));
Wick_43.Method(N.gift, J.F0(Wick_43_gift));
Wick_43.Method(N.festoon, J.F1(Wick_43_festoon));
Wick_43.Method(N.fires, J.F0(Wick_43_fires));
Wick_43.Method(N.smash, J.F2(Wick_43_smash));
Wick_43.Method(N.squash, J.F1(Wick_43_squash));
Wick_43.Method(N.hitPump, J.F2(Wick_43_hitPump));
Wick_43.Method(N.fireAt, J.F2(Wick_43_fireAt));
Wick_43.Method(N.waterAt, J.F2(Wick_43_waterAt));
Wick_43.Method(N.solidHit, J.F0(Wick_43_solidHit));
Wick_43.Method(N.targets, J.F2(Wick_43_targets));
Wick_43.Method(N.gust, J.F2(Wick_43_gust));
Wick_43.Method(N.pound, J.F2(Wick_43_pound));
Wick_43.Method(N.goals, J.F1(Wick_43_goals));
Wick_43.Method(N.next, J.F0(Wick_43_next));
Wick_43.Method(N.update, J.F1(Wick_43_update));
return default(Val);
}
public static Val Nightling_42_ctor(Val self, Val pos_52, Val scene_53, Val W_54, Val big_55) { _ = M_entities.Gloomling_79_ctor(self, pos_52, scene_53, "wick");
_ = J.Set(self, N.W, ref S[0], W_54);
_ = J.Set(self, N.big, ref S[1], big_55);
_ = J.Set(self, N.fearless, ref S[2], true);
_ = J.Set(self, N.hp, ref S[3], (J.T(big_55) ? 16d : 2d));
_ = J.Set(self, N.maxHp, ref S[5], J.Get(self, N.hp, ref S[4]));
_ = J.Set(self, N.speed, ref S[6], (J.T(big_55) ? 1.9d : (4d + (Lib.Random() * 1.5d))));
_ = J.Set(self, N.reward, ref S[7], (J.T(big_55) ? 24d : 2d));
if (J.T(big_55)) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[8]), N.scale, ref S[9]), N.setScalar, ref S[10], 2.5d);
_ = J.Set(self, N.name, ref S[11], "The Snuffer");
}
_ = J.Set(self, N.sway, ref S[12], (Lib.Random() * 9d));
_ = J.Set(self, N.biteT, ref S[13], 1d);
return default(Val);
}
public static Val Nightling_42_build(Val self, Val g_56) { _ = J.M(self, N.soot, ref S[14], g_56);
return default(Val);
}
public static Val Nightling_42_damage(Val self, Val n_57, Val from_58, Val G_59, Val knock_60, Val heavy_61) { if (J.T(J.Get(self, N.big, ref S[15]))) { if (((J.Gn(self, N.stun, ref S[17]) <= 0d) && !J.T(heavy_61))) { _ = (n_57 = (Val)(Lib.Min(J.N(n_57), 1d)));
}
_ = (knock_60 = (Val)((J.T(heavy_61) ? 7d : 0d)));
}
Val hit_62 = M_entities.Gloomling_79_damage(self, n_57, from_58, G_59, ((J.T(J.Get(self, N.big, ref S[18])) && !J.T(heavy_61)) ? (Val)(0.01d) : knock_60), heavy_61);
if ((J.T(J.Get(self, N.big, ref S[19])) && !J.T(J.Get(self, N.dead, ref S[20])))) { if (!J.T(heavy_61)) { _ = J.Set(self, N.air, ref S[21], false);
_ = J.M(J.Get(self, N.vel, ref S[22]), N.set, ref S[23], 0d, 0d, 0d);
} else { _ = J.Set(self, N.stun, ref S[24], 2.6d);
}
}
return hit_62;
}
public static Val Nightling_42_update(Val self, Val dt_63, Val G_64) { if (J.T(J.Get(self, N.dead, ref S[25]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[26], dt_63);
Val p_65 = J.Get(self, N.pos, ref S[27]);
Val f_66 = J.Get(J.Get(self, N.W, ref S[28]), N.fire, ref S[29]);
if (((!J.T(J.M(self, N.fall, ref S[30], dt_63, G_64)) && (J.Gn(self, N.stun, ref S[32]) <= 0d)) && !J.T(J.Get(self, N.dead, ref S[33])))) { double dx_67 = (J.Xn(f_66, ref S[34]) - J.Xn(p_65, ref S[35]));
double dz_68 = (J.Zn(f_66, ref S[36]) - J.Zn(p_65, ref S[37]));
double d_69 = (J.T(out double t1, Lib.Hypot(dx_67, dz_68)) ? t1 : 1d);
double r_70 = (J.T(J.Get(self, N.big, ref S[38])) ? 4.6d : 3.1d);
double s_71 = ((Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[39])) * 1.4d)), J.Get(self, N.sway, ref S[40])))) * 0.55d) * Lib.Min(1d, (d_69 / 14d)));
double k_72 = ((J.Gn(self, N.soak, ref S[42]) > 0d) ? 0.4d : 1d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[45]), N.rotation, ref S[46]), N.y, ref S[47], Lib.Atan2(dx_67, dz_68));
if ((d_69 > r_70)) { double nx_74 = (J.Xn(p_65, ref S[48]) + (((((dx_67 / d_69) - ((dz_68 / d_69) * s_71)) * J.Gn(self, N.speed, ref S[49])) * k_72) * J.N(dt_63)));
double nz_75 = (J.Zn(p_65, ref S[50]) + (((((dz_68 / d_69) + ((dx_67 / d_69) * s_71)) * J.Gn(self, N.speed, ref S[51])) * k_72) * J.N(dt_63)));
{ Arr t3 = J.It(M_world.colliders_155); for (int it3 = 0; it3 < t3.n; it3++) { Val c_77 = t3.a[it3];
{ if ((((J.Yn(p_65, ref S[54]) < J.N(J.Get(c_77, N.top, ref S[55]))) && !((J.Yn(p_65, ref S[58]) + 1d) < J.N((J.NN(out Val t5, J.Get(c_77, N.bottom, ref S[59])) ? t5 : (Val)((-1000000000d)))))) && ((Math.Pow((nx_74 - J.Xn(c_77, ref S[63])), 2d) + Math.Pow((nz_75 - J.Zn(c_77, ref S[64])), 2d)) < Math.Pow((J.Gn(c_77, N.r, ref S[65]) + 0.7d), 2d)))) { double a_78 = (Lib.Atan2((nx_74 - J.Xn(c_77, ref S[66])), (nz_75 - J.Zn(c_77, ref S[67]))) + (0.25d * ((J.N(J.Get(self, N.sway, ref S[69])) > 4.5d) ? 1d : (-1d))));
_ = (nx_74 = (J.Xn(c_77, ref S[70]) + (Lib.Sin(a_78) * (J.Gn(c_77, N.r, ref S[71]) + 0.75d))));
_ = (nz_75 = (J.Zn(c_77, ref S[72]) + (Lib.Cos(a_78) * (J.Gn(c_77, N.r, ref S[73]) + 0.75d))));
}
} } }
double g_76 = M_world.groundAt_145(nx_74, nz_75, (J.Yn(p_65, ref S[74]) + 2d));
if ((g_76 > (-100000000d))) { _ = J.Set(p_65, N.x, ref S[75], nx_74);
_ = J.Set(p_65, N.z, ref S[76], nz_75);
_ = J.Set(p_65, N.y, ref S[77], g_76);
}
} else if (J.T(J.Get(self, N.big, ref S[78]))) { if ((J.Set(self, N.biteT, ref S[82], (J.Gn(self, N.biteT, ref S[81]) - J.N(dt_63))) <= 0d)) { _ = J.Set(self, N.biteT, ref S[83], 3d);
_ = J.M(J.Get(self, N.W, ref S[84]), N.bite, ref S[85], 12d, p_65);
}
} else { _ = J.M(J.Get(self, N.W, ref S[86]), N.bite, ref S[87], 6d, p_65);
_ = J.Set(self, N.reward, ref S[88], 0d);
_ = J.M(self, N.die, ref S[89], G_64, false);
return default(Val);
}

Val pl_73 = J.Get(G_64, N.player, ref S[90]);
if ((((!J.T(J.Get(G_64, N.peace, ref S[91])) && (Lib.Hypot((J.Xn(J.Get(pl_73, N.pos, ref S[99]), ref S[100]) - J.Xn(p_65, ref S[101])), (J.Zn(J.Get(pl_73, N.pos, ref S[102]), ref S[103]) - J.Zn(p_65, ref S[104]))) < (J.T(J.Get(self, N.big, ref S[105])) ? 2.4d : 1.35d))) && (Math.Abs((J.Yn(J.Get(pl_73, N.pos, ref S[109]), ref S[110]) - J.Yn(p_65, ref S[111]))) < 1.6d)) && (J.Gn(pl_73, N.iframes, ref S[113]) <= 0d))) { _ = J.M(pl_73, N.hurt, ref S[114], p_65, G_64);
}
}
_ = J.M(self, N.pose, ref S[115], dt_63);
return default(Val);
}
public static Val Wick_43_ctor(Val self, Val G_79) { _ = J.Set(self, N.G, ref S[116], G_79);
_ = J.Set(self, N.t, ref S[117], 0d);
_ = J.Set(self, N.lv, ref S[118], "wick");
_ = J.Set(self, N.S, ref S[124], J.Set(J.Get(G_79, N.state, ref S[122]), N.wick, ref S[123], (Val)J.O0().Put(N.chim, J.A(0d, 0d, 0d, 0d, 0d, 0d)).Spread((J.T(out Val t7, J.Get(J.Get(G_79, N.state, ref S[120]), N.wick, ref S[121])) ? t7 : (Val)J.O0()))));
_ = J.Set(self, N.said, ref S[125], (Val)J.O0());
_ = J.Set(self, N.a, ref S[126], (Val)J.O0());
_ = J.Set(self, N.tur, ref S[127], J.A());
_ = J.Set(self, N.R, ref S[128], rng_35(4441d));
_ = J.Set(self, N.clay, ref S[129], M_beasts.skin_7(J.O(L4, 1d, 1.3d)));
_ = J.Set(self, N.wood, ref S[130], M_beasts.skin_7(J.O(L4, 0d, 1.6d)));
_ = J.Set(self, N.props, ref S[131], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.props, ref S[134]), N.userData, ref S[135]), N.level, ref S[136], "wick");
_ = J.M(J.Get(G_79, N.scene, ref S[137]), N.add, ref S[138], J.Get(self, N.props, ref S[139]));
_ = J.Set(self, N.heart, ref S[144], J.O(L5, at_36((Val)(0d), (Val)((-4d)), 1d), (J.T(J.Get(J.Get(self, N.S, ref S[140]), N.open, ref S[141])) ? 128d : 0d), !!J.T(J.Get(J.Get(self, N.S, ref S[142]), N.open, ref S[143]))));
_ = J.Set(self, N.fire, ref S[145], at_36((Val)(0d), (Val)((-4d)), default(Val)));
_ = J.M(self, N.buildSquare, ref S[146]);
_ = J.Set(self, N.homes, ref S[149], J.M(HOMES_38, N.map, ref S[147], J.F2((_6, h_82, i_83) => J.M(self, N.cottage, ref S[148], h_82, i_83))));
_ = J.M(self, N.buildMill, ref S[150]);
_ = J.M(self, N.buildBakery, ref S[151]);
_ = J.M(self, N.buildFields, ref S[152]);
_ = J.M(self, N.buildTrack, ref S[153]);
Val ring_80 = P0_44(G_79);
_ = J.Set(self, N.balloon, ref S[158], J.Set(G_79, N.balloon, ref S[157], J.New((Val)M_balloon.Balloon_25, G_79, J.A(J.O(L6, ring_80, "main", J.A(4.4d, 0d, 3d)), J.O(L6, J.CSN(at_36_v, default(Val), J.A0().AddAll(J.Get(PADS_39, N.land, ref S[154]))), "wick", J.A((-4d), 0d, (-2.5d))), J.O(L6, J.CSN(at_36_v, default(Val), J.A0().AddAll(J.Get(PADS_39, N.mill, ref S[155]))), "wick", J.A(3.6d, 0d, 3d)), J.O(L6, J.CSN(at_36_v, default(Val), J.A0().AddAll(J.Get(PADS_39, N.bluff, ref S[156]))), "wick", J.A((-3.6d), 0d, 3d))))));
_ = J.Set(self, N.sacks, ref S[168], J.M(J.A(0d, 1d, 2d), N.map, ref S[159], J.F1((_7, i_84) => { Val m_85 = J.M(sackShape_45(1d), N.mesh, ref S[160], J.Get(self, N.clay, ref S[161]), J.Get(J.Get(self, N.balloon, ref S[162]), N.o, ref S[163]), J.A((Lib.Cos(((J.N(i_84) * 2.1d) + 0.4d)) * 1.66d), 0.35d, (Lib.Sin(((J.N(i_84) * 2.1d) + 0.4d)) * 1.66d)));
_ = J.Set(J.Get(m_85, N.rotation, ref S[165]), N.y, ref S[166], ((-J.N(i_84)) * 2.1d));
_ = J.Set(m_85, N.visible, ref S[167], false);
return m_85;
})));
_ = J.Set(self, N.cargo, ref S[169], 0d);
_ = J.Set(self, N.pig, ref S[176], J.New((Val)M_pig.Pig_20, G_79, at_36(J.X(J.Get(M_world.WICK_117, N.sty, ref S[170]), ref S[171]), J.Z(J.Get(M_world.WICK_117, N.sty, ref S[172]), ref S[173]), default(Val)), "wick", J.O(L7, (J.T(J.Get(J.Get(self, N.S, ref S[174]), N.pig, ref S[175])) ? "tame" : "wild"), 2d)));
_ = J.Set(J.Get(self, N.pig, ref S[179]), N.onTame, ref S[180], J.F0((_8) => J.M(self, N.tamed, ref S[178])));
_ = J.Set(self, N.foes, ref S[181], J.A());
{ Arr t11 = (kept322 ??= J.It(J.A(J.A((-30d), 52d, 0d), J.A((-36d), 47d, 0d), J.A(24d, 50d, 0d), J.A(30d, 54d, 0d), J.A(36d, 48d, 0d), J.A((-60d), 4d, 1d), J.A((-66d), 10d, 0d), J.A((-30d), (-62d), 0d), J.A((-24d), (-58d), 0d), J.A(70d, 6d, 0d), J.A(76d, 2d, 1d), J.A(22d, (-60d), 0d), J.A(28d, (-64d), 0d), J.A((-12d), 44d, 0d)))); for (int it11 = 0; it11 < t11.n; it11++) { Val x_86 = J.At(t11.a[it11], 0d);
Val z_87 = J.At(t11.a[it11], 1d);
Val c_88 = J.At(t11.a[it11], 2d);
{ Val g_89 = J.New((J.T(c_88) ? (Val)M_entities.Gloomshell_84 : (Val)M_entities.Gloomling_79), at_36(x_86, z_87, default(Val)), J.Get(G_79, N.scene, ref S[182]), "wick");
_ = J.M(J.Get(G_79, N.gloomlings, ref S[183]), N.push, ref S[184], g_89);
_ = J.M(J.Get(self, N.foes, ref S[185]), N.push, ref S[186], g_89);
} } }
Val M_81 = J.Get(G_79, N.missions, ref S[187]);
_ = J.M(M_81, N.extra, ref S[188], "wick", "doors", "Every door open", J.F0((_9) => (Val)(true)));
_ = J.M(M_81, N.extra, ref S[189], "wick", "pig", "Hold on to Pudding", J.F0((_10) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[190]), N.open, ref S[191])))));
_ = J.M(M_81, N.extra, ref S[192], "wick", "flour", "Flour for the bluff", J.F0((_11) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[193]), N.open, ref S[194])))));
_ = J.M(M_81, N.extra, ref S[195], "wick", "seek", "Find Fitch", J.F0((_12) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[196]), N.open, ref S[197])))));
_ = J.M(M_81, N.extra, ref S[198], "wick", "derby", "The harvest derby", J.F0((_13) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[199]), N.pig, ref S[200])))));
_ = J.M(M_81, N.extra, ref S[201], "wick", "night", "The long night", J.F0((_14) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[202]), N.open, ref S[203])))));
_ = J.M(self, N.people, ref S[204]);
if (J.T(J.Get(J.Get(self, N.S, ref S[205]), N.night, ref S[206]))) { _ = J.M(self, N.festoon, ref S[207], true);
}
_ = J.Set(self, N.day, ref S[209], (Val)J.O0().Spread(J.Get(M_levels.LOOK_15, N.wick, ref S[208])));
return default(Val);
}
public static Val Wick_43_lights(Val self) { return J.M(J.M(J.Get(self, N.homes, ref S[210]), N.map, ref S[211], J.F1((_16, h_90) => J.Get(h_90, N.lamp, ref S[212]))), N.concat, ref S[213], J.A(J.Get(self, N.oven, ref S[214]), J.Get(self, N.fireLamp, ref S[215])));
}
public static Val Wick_43_jobs(Val self) { Val S_91 = J.Get(self, N.S, ref S[216]);
return (Val)(((((J.T(J.Get(S_91, N.pig, ref S[217])) ? 1d : 0d) + (J.T(J.Get(S_91, N.flour, ref S[218])) ? 1d : 0d)) + (J.T(J.Get(S_91, N.seek, ref S[219])) ? 1d : 0d)) + (J.T(J.Get(S_91, N.derby, ref S[220])) ? 1d : 0d)));
}
public static Val Wick_43_put(Val self, Val m_92, Val p_93, Val p18_2) { Val ry_94 = J.Def(p18_2) ? p18_2 : (Val)(0d);
_ = J.M(J.Get(m_92, N.position, ref S[221]), N.copy, ref S[222], p_93);
_ = J.Set(J.Get(m_92, N.rotation, ref S[224]), N.y, ref S[225], ry_94);
_ = J.M(J.Get(self, N.props, ref S[226]), N.add, ref S[227], m_92);
return m_92;
}
public static Val Wick_43_lamp(Val self, Val pos_95, Val r_96, Val lit_97) { Val L_98 = (Val)J.O0().Put(N.pos, pos_95).Put(N.top, J.M(J.M(pos_95, N.clone, ref S[228]), N.setY, ref S[229], (J.Yn(pos_95, ref S[230]) + 0.4d))).Put(N.lit, lit_97).Put(N.grow, (J.T(lit_97) ? 1d : 0d)).Put(N.r, r_96).Getter(N.radius, J.F0((self20) => { return (Val)((J.T(J.Get(self20, N.lit, ref S[231])) ? (J.Gn(self20, N.r, ref S[232]) * (1d - Math.Pow((1d - J.N(J.Get(self20, N.grow, ref S[233]))), 3d))) : 0d));
})).Put(N.kindle, J.F0((self21) => { _ = J.Set(self21, N.lit, ref S[234], true);
return default(Val);
})).Put(N.update, J.F0((self22) => { return default(Val);
})).Put(N.beacon, J.O(L8, false));
return L_98;
}
public static Val Wick_43_cottage(Val self, Val h_99, Val i_100) { Val M_107 = default(Val);
Val p_101 = at_36(J.X(h_99, ref S[235]), J.Z(h_99, ref S[236]), default(Val));
Val c_102 = at_36((Val)(0d), (Val)((-4d)), default(Val));
double ry_103 = Lib.Atan2((J.Xn(c_102, ref S[237]) - J.Xn(p_101, ref S[238])), (J.Zn(c_102, ref S[239]) - J.Zn(p_101, ref S[240])));
Val t13 = M_cottage.cottageMesh_18(h_99, i_100, J.Get(self, N.clay, ref S[241]));
Val g_104 = J.Get(t13, N.g, ref S[242]);
Val wm_105 = J.Get(t13, N.wm, ref S[243]);
Val cx_106 = J.Get(t13, N.cx, ref S[244]);
_ = J.M(self, N.put, ref S[245], g_104, p_101, ry_103);
M_107 = J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[246], ry_103), N.setPosition, ref S[247], p_101);
Val w_108 = J.F3((_24, x_114, y_115, z_116) => J.M((Val)new Three.Vector3(x_114, y_115, z_116), N.applyMatrix4, ref S[248], M_107));
{ Arr t14 = (kept323 ??= J.It(J.A((-1d), 1d))); for (int it14 = 0; it14 < t14.n; it14++) { Val e_117 = t14.a[it14];
{ _ = J.M(M_world.ramps_156, N.push, ref S[249], J.O(L9, J.C(w_108, 0d, (M_cottage.EAVE_12 + 0.12d), (J.N(e_117) * (M_cottage.W2_14 + M_cottage.OVER_16))), J.C(w_108, 0d, (M_cottage.RIDGE_13 + 0.1d), 0d), (M_cottage.L2_15 + 0.75d), 1d));
} } }
{ Arr t15 = (kept324 ??= J.It(J.A((-2.9d), 0d, 2.9d))); for (int it15 = 0; it15 < t15.n; it15++) { Val x_118 = t15.a[it15];
{ { Arr t16 = (kept325 ??= J.It(J.A((-1.5d), 1.5d))); for (int it16 = 0; it16 < t16.n; it16++) { Val z_119 = t16.a[it16];
{ Val q_120 = J.C(w_108, x_118, 0d, z_119);
_ = J.M(M_world.colliders_155, N.push, ref S[250], J.O(L10, J.X(q_120, ref S[251]), J.Z(q_120, ref S[252]), 1.9d, ((J.Yn(p_101, ref S[253]) + M_cottage.EAVE_12) - 0.35d)));
} } }
} } }
Val ct_109 = J.C(w_108, cx_106, 0d, 0d);
_ = J.M(M_world.colliders_155, N.push, ref S[254], J.O(L11, J.X(ct_109, ref S[255]), J.Z(ct_109, ref S[256]), 0.5d, (J.Yn(p_101, ref S[257]) + 8.3d), (J.Yn(p_101, ref S[258]) + 4d)));
{ Arr t17 = J.It(J.A(J.A((M_cottage.L2_15 - 0.4d), (M_cottage.W2_14 + 1d), 0.8d, 1.27d), J.A(((-M_cottage.L2_15) + 0.7d), (M_cottage.W2_14 + 1d), 0.9d, 0.8d))); for (int it17 = 0; it17 < t17.n; it17++) { Val x_121 = J.At(t17.a[it17], 0d);
Val z_122 = J.At(t17.a[it17], 1d);
Val r_123 = J.At(t17.a[it17], 2d);
Val t_124 = J.At(t17.a[it17], 3d);
{ Val q_125 = J.C(w_108, x_121, 0d, z_122);
_ = J.M(J.Get(J.Get(self, N.G, ref S[259]), N.platforms, ref S[260]), N.push, ref S[261], J.O(L12, J.X(q_125, ref S[262]), J.Z(q_125, ref S[263]), r_123, J.Add(J.Y(p_101, ref S[264]), t_124), (J.Yn(p_101, ref S[265]) - 0.2d), true));
} } }
Val top_110 = J.C(w_108, cx_106, 9.2d, 0d);
Val lamp_111 = J.M(self, N.lamp, ref S[266], J.M(top_110, N.clone, ref S[267]), 19d, !!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[268]), N.chim, ref S[269]), i_100)));
Val glow_112 = M_fx.glowSprite_24((Val)(16752704d), 0.01d, 0.9d);
_ = J.M(J.Get(glow_112, N.position, ref S[270]), N.copy, ref S[271], top_110);
_ = J.M(J.Get(self, N.props, ref S[272]), N.add, ref S[273], glow_112);
Val gl_113 = M_fx.glowSprite_24((Val)(16758880d), 0.01d, 0.4d);
_ = J.M(J.Get(gl_113, N.position, ref S[274]), N.copy, ref S[275], J.C(w_108, 0d, 1.7d, (M_cottage.W2_14 + 1d)));
_ = J.M(J.Get(self, N.props, ref S[276]), N.add, ref S[277], gl_113);
return (Val)J.O0().Spread(h_99).Put(N.i, i_100).Put(N.p, p_101).Put(N.w, w_108).Put(N.ry, ry_103).Put(N.top, top_110).Put(N.lamp, lamp_111).Put(N.glow, glow_112).Put(N.gl, gl_113).Put(N.wm, wm_105).Put(N.door, J.C(w_108, 0d, 0d, (M_cottage.W2_14 + 2.4d)));
}
public static Val Wick_43_buildSquare(Val self) { Val f_126 = J.Get(self, N.fire, ref S[278]);
Val s_127 = J.New((Val)M_beasts.Sculpt_13);
Val R_128 = rng_35(77d);
{ double i_134 = 0d;
for (; (i_134 < 14d); i_134++) { { double a_135 = ((i_134 / 14d) * TAU_34);
_ = J.M(s_127, N.add, ref S[279], M_beasts.egg_8(0.5d, 0.38d, 0.42d, Val.Null, 10d, 3d), J.M((Val)new Three.Color(9407122d), N.multiplyScalar, ref S[280], (0.8d + (J.N(J.C(R_128)) * 0.35d))), J.A((Lib.Cos(a_135) * 2.35d), 0.18d, (Lib.Sin(a_135) * 2.35d)), J.A(0d, (-a_135), 0d));
} } }
{ double i_136 = 0d;
for (; (i_136 < 9d); i_136++) { { double a_137 = ((i_136 / 9d) * TAU_34);
_ = J.M(s_127, N.add, ref S[281], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_137) * 1.75d), 0d, (Lib.Sin(a_137) * 1.75d)), J.A((Lib.Cos((a_137 + 0.3d)) * 0.15d), 3.1d, (Lib.Sin((a_137 + 0.3d)) * 0.15d))), J.A(0.2d, 0.13d), 8d, 0d, default(Val)), J.M((Val)new Three.Color(6964784d), N.multiplyScalar, ref S[282], (0.8d + (J.N(J.C(R_128)) * 0.4d))));
} } }
_ = J.M(self, N.put, ref S[283], J.M(s_127, N.mesh, ref S[284], J.Get(self, N.clay, ref S[285])), f_126);
_ = J.M(M_world.colliders_155, N.push, ref S[286], J.O(L10, J.X(f_126, ref S[287]), J.Z(f_126, ref S[288]), 2.1d, (J.Yn(f_126, ref S[289]) + 1.6d)));
_ = J.Set(self, N.fireLamp, ref S[294], J.M(self, N.lamp, ref S[290], J.M(f_126, N.clone, ref S[291]), 26d, !!J.T(J.Get(J.Get(self, N.S, ref S[292]), N.night, ref S[293]))));
_ = J.Set(self, N.flame, ref S[295], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Tmp(out Val t18, J.M(J.Get(J.Get(self, N.flame, ref S[296]), N.position, ref S[297]), N.copy, ref S[298], f_126)), N.y, ref S[300], (J.Yn(t18, ref S[299]) + 2.4d));
_ = J.Set(self, N.halo, ref S[301], M_fx.glowSprite_24((Val)(16747056d), 0.01d, 0.4d));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[302]), N.position, ref S[303]), N.copy, ref S[304], J.Get(J.Get(self, N.flame, ref S[305]), N.position, ref S[306]));
_ = J.M(J.Get(self, N.props, ref S[307]), N.add, ref S[308], J.Get(self, N.flame, ref S[309]), J.Get(self, N.halo, ref S[310]));
_ = J.Set(self, N.fuel, ref S[311], 100d);
_ = J.Set(self, N.flare, ref S[312], 0d);
Val b_129 = J.Set(self, N.bellAt, ref S[313], at_36((Val)(6.5d), (Val)(5d), default(Val)));
Val q_130 = J.New((Val)M_beasts.Sculpt_13);
double T_131 = 8016948d;
{ Arr t19 = (kept326 ??= J.It(J.A((-1d), 1d))); for (int it19 = 0; it19 < t19.n; it19++) { Val e_138 = t19.a[it19];
{ _ = J.M(q_130, N.add, ref S[314], M_beasts.tube_10(J.A(J.A((J.N(e_138) * 1.1d), (-0.3d), 0.5d), J.A((J.N(e_138) * 0.95d), 3.1d, 0d)), J.A(0.16d, 0.13d), 8d, 0d, default(Val)), T_131);
_ = J.M(q_130, N.add, ref S[315], M_beasts.tube_10(J.A(J.A((J.N(e_138) * 1.1d), (-0.3d), (-0.5d)), J.A((J.N(e_138) * 0.95d), 3.1d, 0d)), J.A(0.16d, 0.13d), 8d, 0d, default(Val)), T_131);
} } }
_ = J.M(q_130, N.add, ref S[316], M_beasts.tube_10(J.A(J.A((-1.3d), 3.1d, 0d), J.A(1.3d, 3.1d, 0d)), J.A(0.15d, 0.15d), 8d, 0d, default(Val)), T_131);
_ = J.M(self, N.put, ref S[317], J.M(q_130, N.mesh, ref S[318], J.Get(self, N.wood, ref S[319])), b_129, (-0.6d));
_ = J.M(M_world.colliders_155, N.push, ref S[320], J.O(L10, J.X(b_129, ref S[321]), J.Z(b_129, ref S[322]), 0.9d, (J.Yn(b_129, ref S[323]) + 3d)));
Val m_132 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(m_132, N.add, ref S[324], M_beasts.lathe_11(J.A(J.A(0.72d, (-1.2d)), J.A(0.62d, (-1.05d)), J.A(0.48d, (-0.5d)), J.A(0.34d, (-0.12d)), J.A(0.02d, 0d)), Val.Null, 28d), 13145660d);
_ = J.Set(self, N.bell, ref S[330], J.M(m_132, N.mesh, ref S[325], M_beasts.skin_7(J.O(L13, 4d)), J.Get(self, N.props, ref S[326]), J.A(J.X(b_129, ref S[327]), (J.Yn(b_129, ref S[328]) + 3d), J.Z(b_129, ref S[329]))));
_ = J.Set(self, N.ringT, ref S[331], 0d);
Val ss_133 = sackShape_45(1.5d);
_ = J.Set(self, N.sack, ref S[335], J.M(ss_133, N.mesh, ref S[332], J.Get(self, N.clay, ref S[333]), J.Get(self, N.bell, ref S[334]), J.A(0d, (-1.45d), 0d)));
_ = J.Set(J.Get(self, N.sack, ref S[339]), N.visible, ref S[340], !J.T(J.Get(J.Get(self, N.S, ref S[337]), N.open, ref S[338])));
{ Arr t21 = (kept327 ??= J.It(J.A(J.A((-6d), 4.5d, 0.3d), J.A((-7d), (-7d), 1.9d), J.A(7.4d, (-8d), (-1.2d))))); for (int it21 = 0; it21 < t21.n; it21++) { Val x_139 = J.At(t21.a[it21], 0d);
Val z_140 = J.At(t21.a[it21], 1d);
Val r_141 = J.At(t21.a[it21], 2d);
{ Val t_142 = J.New((Val)M_beasts.Sculpt_13);
Val p_143 = at_36(x_139, z_140, default(Val));
_ = J.M(t_142, N.add, ref S[341], M_cottage.box_17(3d, 0.16d, 1d), 11040840d, J.A(0d, 0.95d, 0d));
{ Arr t22 = (kept328 ??= J.It(J.A((-1d), 1d))); for (int it22 = 0; it22 < t22.n; it22++) { Val e_144 = t22.a[it22];
{ _ = J.M(t_142, N.add, ref S[342], M_cottage.box_17(2.8d, 0.14d, 0.42d), 9068600d, J.A(0d, 0.52d, (J.N(e_144) * 0.95d)));
{ Arr t23 = (kept329 ??= J.It(J.A((-1d), 1d))); for (int it23 = 0; it23 < t23.n; it23++) { Val k_145 = t23.a[it23];
{ _ = J.M(t_142, N.add, ref S[343], M_cottage.box_17(0.14d, 0.95d, 0.9d), 8016948d, J.A((J.N(k_145) * 1.1d), 0.45d, 0d));
} } }
} } }
_ = J.M(t_142, N.add, ref S[344], M_beasts.egg_8(0.3d, 0.24d, 0.3d, Val.Null, 14d, default(Val)), 14187050d, J.A(0.4d, 1.2d, 0.1d));
_ = J.M(t_142, N.add, ref S[345], M_beasts.egg_8(0.24d, 0.16d, 0.18d, Val.Null, 12d, default(Val)), 13144138d, J.A((-0.6d), 1.12d, (-0.1d)));
_ = J.M(self, N.put, ref S[346], J.M(t_142, N.mesh, ref S[347], J.Get(self, N.clay, ref S[348])), p_143, r_141);
_ = J.M(M_world.colliders_155, N.push, ref S[349], J.O(L10, J.X(p_143, ref S[350]), J.Z(p_143, ref S[351]), 1d, (J.Yn(p_143, ref S[352]) + 1.05d)));
} } }
return default(Val);
}
public static Val Wick_43_buildMill(Val self) { Val o_151 = default(Val);
Val G_146 = J.Get(self, N.G, ref S[353]);
Val m_147 = J.Get(M_world.WICK_117, N.mill, ref S[354]);
Val p_148 = at_36(J.X(m_147, ref S[355]), J.Z(m_147, ref S[356]), default(Val));
Val s_149 = J.New((Val)M_beasts.Sculpt_13);
double T_150 = 6964784d;
o_151 = (Val)new Three.Color();
_ = J.M(s_149, N.add, ref S[357], M_beasts.lathe_11(J.A(J.A(4.3d, (-1.5d)), J.A(4.2d, 0.6d), J.A(3.5d, 5d), J.A(3d, 9.6d), J.A(3.35d, 9.8d), J.A(3.35d, 10.2d)), Val.Null, 40d), J.F1((_27, q_160) => J.M(J.M(o_151, N.set, ref S[358], ((J.Yn(q_160, ref S[360]) < 0.9d) ? 9801094d : 15392712d)), N.multiplyScalar, ref S[361], (0.92d + ((0.1d * Lib.Sin((J.Yn(q_160, ref S[362]) * 6d))) * Lib.Sin((Lib.Atan2(J.Xn(q_160, ref S[363]), J.Zn(q_160, ref S[364])) * 9d)))))));
{ Arr t24 = (kept330 ??= J.It(J.A(3.4d, 6.6d))); for (int it24 = 0; it24 < t24.n; it24++) { Val y_161 = t24.a[it24];
{ _ = J.M(s_149, N.add, ref S[365], (Val)new Three.TorusGeometry((3.95d - (J.N(y_161) * 0.1d)), 0.14d, 8d, 40d), T_150, J.A(0d, y_161, 0d), J.A((Math.PI / 2d), 0d, 0d));
} } }
_ = J.M(s_149, N.add, ref S[366], M_beasts.lathe_11(J.A(J.A(3.75d, 10d), J.A(3.6d, 10.3d), J.A(2.4d, 11.9d), J.A(0.9d, 13.3d), J.A(0.02d, 13.7d)), Val.Null, 40d), J.F1((_28, q_162) => J.M(J.M(o_151, N.set, ref S[367], 11567676d), N.multiplyScalar, ref S[368], (0.78d + (0.28d * Math.Abs(Lib.Sin(((Lib.Atan2(J.Xn(q_162, ref S[369]), J.Zn(q_162, ref S[370])) * 22d) + J.Yn(q_162, ref S[371])))))))));
double ry_152 = 0.85d;
_ = J.M(self, N.put, ref S[372], J.M(s_149, N.mesh, ref S[373], J.Get(self, N.clay, ref S[374])), p_148, ry_152);
_ = J.M(M_world.colliders_155, N.push, ref S[375], J.O(L10, J.X(p_148, ref S[376]), J.Z(p_148, ref S[377]), 3.9d, (J.Yn(p_148, ref S[378]) + 10d)));
_ = J.M(J.Get(G_146, N.platforms, ref S[379]), N.push, ref S[380], J.O(L12, J.X(p_148, ref S[381]), J.Z(p_148, ref S[382]), 2d, (J.Yn(p_148, ref S[383]) + 12.2d), (J.Yn(p_148, ref S[384]) + 11.8d), true));
_ = J.Set(self, N.millTop, ref S[388], J.M(J.M(p_148, N.clone, ref S[385]), N.setY, ref S[386], (J.Yn(p_148, ref S[387]) + 12.2d)));
double fx_153 = Lib.Sin(ry_152);
double fz_154 = Lib.Cos(ry_152);
Val hub_155 = J.Set(self, N.hub, ref S[392], (Val)new Three.Vector3((J.Xn(p_148, ref S[389]) + (fx_153 * 3.7d)), (J.Yn(p_148, ref S[390]) + 9d), (J.Zn(p_148, ref S[391]) + (fz_154 * 3.7d))));
Val sails_156 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(sails_156, N.add, ref S[393], M_beasts.egg_8(0.5d, 0.5d, 0.7d, Val.Null, 16d, default(Val)), 8016948d);
{ double i_163 = 0d;
for (; (i_163 < 4d); i_163++) { { double c_165 = default(double);
double d_166 = default(double);
double a_164 = ((i_163 * TAU_34) / 4d);
c_165 = Lib.Cos(a_164);
d_166 = Lib.Sin(a_164);
Val pt_167(double r_173, double w_174, double z_175) => J.A(((c_165 * r_173) - (d_166 * w_174)), ((d_166 * r_173) + (c_165 * w_174)), z_175);
_ = J.M(sails_156, N.add, ref S[394], M_beasts.tube_10(J.A(pt_167(0d, 0d, 0d), pt_167(8.2d, 0d, 0d)), J.A(0.17d, 0.1d), 8d, 0d, default(Val)), T_150);
{ double k_176 = 0d;
for (; (k_176 < 6d); k_176++) { { _ = J.M(sails_156, N.add, ref S[395], M_beasts.tube_10(J.A(pt_167((2.2d + (k_176 * 1.15d)), 0d, 0d), pt_167((2.2d + (k_176 * 1.15d)), 1.7d, 0d)), J.A(0.05d, 0.05d), 5d, 0d, default(Val)), T_150);
} } }
Val cl_168 = (Val)new Three.BufferGeometry();
Val a0_169 = pt_167(2d, 0.05d, 0.08d);
Val b0_170 = pt_167(8.1d, 0.05d, 0.08d);
Val c0_171 = pt_167(8.1d, 1.7d, (-0.12d));
Val d0_172 = pt_167(2d, 1.7d, (-0.12d));
_ = J.M(cl_168, N.setAttribute, ref S[396], "position", (Val)new Three.Float32BufferAttribute((Val)J.A0().AddAll(a0_169).AddAll(b0_170).AddAll(c0_171).AddAll(a0_169).AddAll(c0_171).AddAll(d0_172).AddAll(a0_169).AddAll(c0_171).AddAll(b0_170).AddAll(a0_169).AddAll(d0_172).AddAll(c0_171), 3d));
_ = J.M(cl_168, N.computeVertexNormals, ref S[397]);
_ = J.M(sails_156, N.add, ref S[398], cl_168, (J.T((i_163 % 2d)) ? 14178362d : 16050380d));
} } }
_ = J.Set(self, N.sails, ref S[405], J.M(sails_156, N.mesh, ref S[399], J.Get(self, N.clay, ref S[400]), J.Get(self, N.props, ref S[401]), J.A(J.X(hub_155, ref S[402]), J.Y(hub_155, ref S[403]), J.Z(hub_155, ref S[404]))));
_ = J.Set(J.Get(J.Get(self, N.sails, ref S[408]), N.rotation, ref S[409]), N.y, ref S[410], ry_152);
_ = J.Set(self, N.spin, ref S[411], 0d);
_ = J.Set(self, N.grindT, ref S[412], 0d);
Val c_157 = J.New((Val)M_beasts.Sculpt_13);
Val d_158 = J.CSN(at_36_v, default(Val), J.A0().AddAll(J.Get(PADS_39, N.mill, ref S[413])));
_ = J.M(c_157, N.add, ref S[414], M_cottage.box_17(1.5d, 0.14d, 6d), 11040840d);
{ Arr t26 = (kept331 ??= J.It(J.A((-1d), 1d))); for (int it26 = 0; it26 < t26.n; it26++) { Val e_177 = t26.a[it26];
{ _ = J.M(c_157, N.add, ref S[415], M_cottage.box_17(0.12d, 0.4d, 6d), 8016948d, J.A((J.N(e_177) * 0.75d), 0.2d, 0d));
} } }
Val ch_159 = J.M(self, N.put, ref S[416], J.M(c_157, N.mesh, ref S[417], J.Get(self, N.clay, ref S[418])), J.M(J.M(J.M(J.M(v_32, N.copy, ref S[419], p_148), N.lerp, ref S[420], d_158, 0.55d), N.setY, ref S[421], (J.Yn(p_148, ref S[422]) + 1.6d)), N.clone, ref S[423]));
_ = J.M(ch_159, N.lookAt, ref S[424], (Val)new Three.Vector3(J.X(d_158, ref S[425]), (J.Yn(d_158, ref S[426]) + 0.6d), J.Z(d_158, ref S[427])));
_ = J.Set(self, N.chute, ref S[432], J.M(J.M(J.M(p_148, N.clone, ref S[428]), N.lerp, ref S[429], d_158, 0.35d), N.setY, ref S[430], (J.Yn(p_148, ref S[431]) + 3d)));
return default(Val);
}
public static Val Wick_43_buildBakery(Val self) { Val o_180 = default(Val);
Val p_178 = at_36((Val)((J.Xn(J.Get(M_world.WICK_117, N.bluff, ref S[433]), ref S[434]) + 5d)), (Val)((J.Zn(J.Get(M_world.WICK_117, N.bluff, ref S[435]), ref S[436]) - 6d)), default(Val));
Val s_179 = J.New((Val)M_beasts.Sculpt_13);
o_180 = (Val)new Three.Color();
Val R_181 = rng_35(515d);
_ = J.M(s_179, N.add, ref S[437], M_beasts.egg_8(4d, 3.9d, 4d, J.F2((_31, q_184, u_185) => { if ((J.Yn(u_185, ref S[439]) < 0d)) { _ = J.Set(q_184, N.y, ref S[441], (J.Yn(q_184, ref S[440]) * 0.2d));
}
return default(Val);
}), 40d, default(Val)), J.F1((_32, q_186) => J.M(J.M(o_180, N.set, ref S[442], 14196858d), N.multiplyScalar, ref S[443], (0.86d + (0.2d * Math.Abs((Lib.Sin((J.Yn(q_186, ref S[444]) * 7d)) * Lib.Sin(((Lib.Atan2(J.Xn(q_186, ref S[445]), J.Zn(q_186, ref S[446])) * 10d) + (Math.Floor((J.Yn(q_186, ref S[447]) * 2.2d)) * 1.5d))))))))), J.A(0d, 0.3d, 0d));
_ = J.M(s_179, N.add, ref S[448], M_beasts.lathe_11(J.A(J.A(1.5d, 0d), J.A(1.25d, 0.3d), J.A(1.05d, 2.8d), J.A(1.35d, 3d), J.A(1.3d, 3.4d), J.A(0.8d, 3.45d), J.A(0.7d, 2.9d)), Val.Null, 28d), 11033664d, J.A(0d, 3.4d, 0d));
_ = J.M(s_179, N.add, ref S[449], (Val)new Three.TorusGeometry(1.3d, 0.32d, 10d, 26d, Math.PI), 8022628d, J.A(0d, 0.9d, 3.75d));
_ = J.M(s_179, N.add, ref S[450], M_cottage.box_17(5.4d, 1.15d, 0.9d), 10119742d, J.A((-6.6d), 0.55d, 2.6d));
_ = J.M(s_179, N.add, ref S[451], M_cottage.box_17(5.7d, 0.16d, 1.2d), 13146200d, J.A((-6.6d), 1.18d, 2.6d));
{ Arr t27 = (kept332 ??= J.It(J.A((-9.2d), (-4d)))); for (int it27 = 0; it27 < t27.n; it27++) { Val x_187 = t27.a[it27];
{ { Arr t28 = (kept333 ??= J.It(J.A(2.1d, 4.4d))); for (int it28 = 0; it28 < t28.n; it28++) { Val z_188 = t28.a[it28];
{ _ = J.M(s_179, N.add, ref S[452], M_beasts.tube_10(J.A(J.A(x_187, 0d, z_188), J.A(x_187, (3.2d - ((J.N(z_188) - 2d) * 0.24d)), z_188)), J.A(0.1d, 0.09d), 7d, 0d, default(Val)), 8016948d);
} } }
} } }
{ double i_189 = 0d;
for (; (i_189 < 8d); i_189++) { { _ = J.M(s_179, N.add, ref S[453], M_cottage.box_17(0.72d, 0.1d, 3d), (J.T((i_189 % 2d)) ? 16050380d : 14178362d), J.A(((-9.1d) + (i_189 * 0.72d)), 3d, 3.3d), J.A(0.24d, 0d, 0d));
} } }
{ double i_190 = 0d;
for (; (i_190 < 7d); i_190++) { { _ = J.M(s_179, N.add, ref S[454], M_beasts.egg_8(0.34d, 0.2d, 0.22d, Val.Null, 12d, default(Val)), J.M((Val)new Three.Color(13142080d), N.multiplyScalar, ref S[455], (0.8d + (J.N(J.C(R_181)) * 0.4d))), J.A(((-8.8d) + (i_190 * 0.72d)), 1.42d, (2.6d + ((J.N(J.C(R_181)) - 0.5d) * 0.3d))), J.A(0d, J.C(R_181), 0d));
} } }
_ = J.Set(self, N.loaves, ref S[456], 0d);
_ = J.M(self, N.put, ref S[457], J.M(s_179, N.mesh, ref S[458], J.Get(self, N.clay, ref S[459])), p_178, (-0.5d));
_ = J.M(M_world.colliders_155, N.push, ref S[460], J.O(L10, J.X(p_178, ref S[461]), J.Z(p_178, ref S[462]), 3.9d, (J.Yn(p_178, ref S[463]) + 4.2d)));
Val M_182 = J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[464], (-0.5d)), N.setPosition, ref S[465], p_178);
{ Arr t29 = (kept334 ??= J.It(J.A((-8.4d), (-6.6d), (-4.8d)))); for (int it29 = 0; it29 < t29.n; it29++) { Val x_191 = t29.a[it29];
{ Val q_192 = J.M((Val)new Three.Vector3(x_191, 0d, 2.6d), N.applyMatrix4, ref S[466], M_182);
_ = J.M(M_world.colliders_155, N.push, ref S[467], J.O(L10, J.X(q_192, ref S[468]), J.Z(q_192, ref S[469]), 0.9d, (J.Yn(p_178, ref S[470]) + 1.2d)));
} } }
Val mouth_183 = J.M((Val)new Three.Vector3(0d, 1.3d, 3.6d), N.applyMatrix4, ref S[471], M_182);
_ = J.Set(self, N.counter, ref S[473], J.M((Val)new Three.Vector3((-6.6d), 0d, 1d), N.applyMatrix4, ref S[472], M_182));
_ = J.Set(J.Get(self, N.counter, ref S[479]), N.y, ref S[480], M_world.groundAt_145(J.Xn(J.Get(self, N.counter, ref S[475]), ref S[476]), J.Zn(J.Get(self, N.counter, ref S[477]), ref S[478]), 90d));
_ = J.Set(self, N.oven, ref S[487], J.M(self, N.lamp, ref S[481], (Val)new Three.Vector3(J.X(p_178, ref S[482]), (J.Yn(p_178, ref S[483]) + 7d), J.Z(p_178, ref S[484])), 24d, !!J.T(J.Get(J.Get(self, N.S, ref S[485]), N.flour, ref S[486]))));
_ = J.Set(self, N.ovenGlow, ref S[488], M_fx.glowSprite_24((Val)(16748592d), 0.01d, 0.95d));
_ = J.M(J.Get(J.Get(self, N.ovenGlow, ref S[489]), N.position, ref S[490]), N.copy, ref S[491], mouth_183);
_ = J.M(J.Get(self, N.props, ref S[492]), N.add, ref S[493], J.Get(self, N.ovenGlow, ref S[494]));
return default(Val);
}
public static Val Wick_43_buildFields(Val self) { Val G_193 = default(Val);
Val R_194 = default(Val);
Val im_198 = default(Val);
Val M_199 = default(Val);
G_193 = J.Get(self, N.G, ref S[495]);
R_194 = J.Get(self, N.R, ref S[496]);
Val st_195 = J.New((Val)M_beasts.Sculpt_13);
{ double k_202 = 0d;
for (; (k_202 < 7d); k_202++) { { double a_203 = ((k_202 / 7d) * TAU_34);
_ = J.M(st_195, N.add, ref S[497], M_beasts.lathe_11(J.A(J.A(0.3d, 0d), J.A(0.18d, 0.75d), J.A(0.3d, 1.15d), J.A(0.38d, 1.5d), J.A(0.04d, 1.62d)), Val.Null, 7d), J.M((Val)new Three.Color(14725196d), N.multiplyScalar, ref S[498], (0.85d + ((0.25d * (k_202 % 3d)) / 2d))), J.A((Lib.Cos(a_203) * 0.62d), 0d, (Lib.Sin(a_203) * 0.62d)), J.A(((-Lib.Sin(a_203)) * 0.32d), 0d, (Lib.Cos(a_203) * 0.32d)));
} } }
Val sg_196 = J.M(st_195, N.geo, ref S[499]);
Val spots_197 = J.A();
{ Arr t31 = J.It(J.Get(M_world.WICK_117, N.fields, ref S[500])); for (int it31 = 0; it31 < t31.n; it31++) { Val cx_204 = J.At(t31.a[it31], 0d);
Val cz_205 = J.At(t31.a[it31], 1d);
Val a_206 = J.At(t31.a[it31], 2d);
Val b_207 = J.At(t31.a[it31], 3d);
Val r_208 = J.At(t31.a[it31], 4d);
{ { double i_209 = ((-J.N(a_206)) + 4d);
for (; (i_209 < (J.N(a_206) - 2d)); _ = (i_209 += 7.5d)) { { { double j_210 = ((-J.N(b_207)) + 3d);
for (; (j_210 < (J.N(b_207) - 1d)); _ = (j_210 += 7d)) { { double x_211 = (J.N(J.Add(cx_204, (Val)((i_209 * Lib.Cos(J.N(r_208)))))) - (j_210 * Lib.Sin(J.N(r_208))));
Val z_212 = J.Add(J.Add(cz_205, (Val)((i_209 * Lib.Sin(J.N(r_208))))), (Val)((j_210 * Lib.Cos(J.N(r_208)))));
if ((Lib.Hypot(x_211, J.N(z_212)) < 92d)) { _ = J.M(spots_197, N.push, ref S[501], at_36((Val)((x_211 + ((J.N(J.C(R_194)) - 0.5d) * 2.4d))), J.Add(z_212, (Val)(((J.N(J.C(R_194)) - 0.5d) * 2.4d))), default(Val)));
}
} } }
} } }
} } }
im_198 = (Val)new Three.InstancedMesh(sg_196, J.Get(self, N.clay, ref S[502]), J.Len(spots_197));
M_199 = (Val)new Three.Matrix4();
_ = J.M(spots_197, N.forEach, ref S[503], J.F2((_34, p_213, i_214) => { _ = J.M(M_199, N.makeRotationY, ref S[504], (J.N(J.C(R_194)) * 6d));
double k_215 = (0.95d + (J.N(J.C(R_194)) * 0.4d));
_ = J.M(M_199, N.scale, ref S[505], J.M(v_32, N.set, ref S[506], k_215, k_215, k_215));
_ = J.M(M_199, N.setPosition, ref S[507], p_213);
_ = J.M(im_198, N.setMatrixAt, ref S[508], i_214, M_199);
_ = J.M(J.Get(G_193, N.platforms, ref S[509]), N.push, ref S[510], J.O(L14, J.X(p_213, ref S[511]), J.Z(p_213, ref S[512]), 1.05d, (J.Yn(p_213, ref S[513]) + 1.35d), (J.Yn(p_213, ref S[514]) - 0.2d), true, 17d));
return default(Val);
}));
_ = J.Set(im_198, N.castShadow, ref S[515], true);
_ = J.Set(J.Get(im_198, N.userData, ref S[517]), N.crisp, ref S[518], true);
_ = J.M(im_198, N.computeBoundingSphere, ref S[519]);
_ = J.M(J.Get(self, N.props, ref S[520]), N.add, ref S[521], im_198);
Val pk_200 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(pk_200, N.add, ref S[522], M_beasts.egg_8(0.62d, 0.48d, 0.62d, J.F2((_35, q_216, u_217) => { double k_218 = (1d - (0.1d * Math.Abs(Lib.Cos((Lib.Atan2(J.Xn(u_217, ref S[523]), J.Zn(u_217, ref S[524])) * 5d)))));
_ = J.Set(q_216, N.x, ref S[526], (J.Xn(q_216, ref S[525]) * k_218));
_ = J.Set(q_216, N.z, ref S[528], (J.Zn(q_216, ref S[527]) * k_218));
if ((J.Yn(u_217, ref S[530]) > 0.7d)) { _ = J.Set(q_216, N.y, ref S[533], (J.Yn(q_216, ref S[531]) - ((J.Yn(u_217, ref S[532]) - 0.7d) * 0.4d)));
}
return default(Val);
}), 20d, default(Val)), 14711332d, J.A(0d, 0.42d, 0d));
_ = J.M(pk_200, N.add, ref S[534], M_beasts.tube_10(J.A(J.A(0d, 0.78d, 0d), J.A(0.03d, 0.95d, 0d), J.A(0.14d, 1.06d, 0.02d)), J.A(0.09d, 0.06d, 0.05d), 7d, 0d, default(Val)), 6978100d);
_ = J.Set(self, N.pump, ref S[535], J.A());
Val pm_201 = J.Set(self, N.pumpM, ref S[538], (Val)new Three.InstancedMesh(J.M(pk_200, N.geo, ref S[536]), J.Get(self, N.clay, ref S[537]), PUMP_40));
_ = J.Set(pm_201, N.castShadow, ref S[539], true);
_ = J.Set(J.Get(pm_201, N.userData, ref S[541]), N.crisp, ref S[542], true);
{ double i_219 = 0d;
double t_220 = 0d;
for (; ((i_219 < PUMP_40) && (t_220 < 900d)); t_220++) { { double a_221 = (J.N(J.C(R_194)) * TAU_34);
double r_222 = (26d + (J.N(J.C(R_194)) * 62d));
double x_223 = (Lib.Cos(a_221) * r_222);
double z_224 = (Lib.Sin(a_221) * r_222);
if ((((Lib.Hypot((x_223 - J.Xn(J.Get(M_world.WICK_117, N.bluff, ref S[547]), ref S[548])), (z_224 - J.Zn(J.Get(M_world.WICK_117, N.bluff, ref S[549]), ref S[550]))) < 24d) || (Lib.Hypot((x_223 - J.Xn(J.Get(M_world.WICK_117, N.mill, ref S[555]), ref S[556])), (z_224 - J.Zn(J.Get(M_world.WICK_117, N.mill, ref S[557]), ref S[558]))) < 14d)) || (Lib.Hypot((x_223 - J.Xn(J.Get(M_world.WICK_117, N.sty, ref S[563]), ref S[564])), (z_224 - J.Zn(J.Get(M_world.WICK_117, N.sty, ref S[565]), ref S[566]))) < 9d))) { continue;
}
Val p_225 = at_36((Val)(x_223), (Val)(z_224), default(Val));
if ((J.Yn(p_225, ref S[568]) < (-100000000d))) { continue;
}
_ = J.M(J.Get(self, N.pump, ref S[569]), N.push, ref S[570], J.O(L15, p_225, (0.8d + (J.N(J.C(R_194)) * 0.9d)), (J.N(J.C(R_194)) * 6d), true, 0d));
i_219++;
} } }
_ = J.M(J.Get(self, N.pump, ref S[571]), N.forEach, ref S[572], J.F2((_36, q_226, i_227) => J.M(self, N.drawPump, ref S[573], i_227)));
_ = J.M(pm_201, N.computeBoundingSphere, ref S[574]);
_ = J.M(J.Get(self, N.props, ref S[575]), N.add, ref S[576], pm_201);
{ Val f_228 = J.New((Val)M_beasts.Sculpt_13);
Val c_229 = J.Get(M_world.WICK_117, N.sty, ref S[577]);
{ double i_230 = 0d;
for (; (i_230 < 22d); i_230++) { { if (((i_230 > 8d) && (i_230 < 12d))) { continue;
}
double a_231 = ((i_230 / 22d) * TAU_34);
double a2_232 = (((i_230 + 1d) / 22d) * TAU_34);
Val p_233 = at_36((Val)((J.Xn(c_229, ref S[578]) + (Lib.Sin(a_231) * 8.4d))), (Val)((J.Zn(c_229, ref S[579]) + (Lib.Cos(a_231) * 8.4d))), default(Val));
Val q_234 = at_36((Val)((J.Xn(c_229, ref S[580]) + (Lib.Sin(a2_232) * 8.4d))), (Val)((J.Zn(c_229, ref S[581]) + (Lib.Cos(a2_232) * 8.4d))), default(Val));
_ = J.M(f_228, N.add, ref S[582], M_beasts.tube_10(J.A(J.A(J.X(p_233, ref S[583]), (J.Yn(p_233, ref S[584]) - 0.3d), J.Z(p_233, ref S[585])), J.A(J.X(p_233, ref S[586]), (J.Yn(p_233, ref S[587]) + 1.25d), J.Z(p_233, ref S[588]))), J.A(0.13d, 0.1d), 7d, 0d, default(Val)), 8016948d);
if ((i_230 != 8d)) { { Arr t34 = (kept335 ??= J.It(J.A(0.45d, 0.95d))); for (int it34 = 0; it34 < t34.n; it34++) { Val y_235 = t34.a[it34];
{ _ = J.M(f_228, N.add, ref S[589], M_beasts.tube_10(J.A(J.A(J.X(p_233, ref S[590]), J.Add(J.Y(p_233, ref S[591]), y_235), J.Z(p_233, ref S[592])), J.A(J.X(q_234, ref S[593]), J.Add(J.Y(q_234, ref S[594]), y_235), J.Z(q_234, ref S[595]))), J.A(0.07d, 0.07d), 6d, 0d, default(Val)), 10121284d);
} } }
}
} } }
_ = J.M(f_228, N.mesh, ref S[596], J.Get(self, N.wood, ref S[597]), J.Get(self, N.props, ref S[598]));
}
return default(Val);
}
public static Val Wick_43_drawPump(Val self, Val i_236) { Val q_237 = J.GetK(J.Get(self, N.pump, ref S[599]), i_236);
Val M_238 = J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[600], J.Y(q_237, ref S[601]));
Val k_239 = (J.T(J.Get(q_237, N.on, ref S[602])) ? J.Get(q_237, N.k, ref S[603]) : (Val)(0.001d));
_ = J.M(M_238, N.scale, ref S[604], J.M(v_32, N.set, ref S[605], k_239, k_239, k_239));
_ = J.M(M_238, N.setPosition, ref S[606], J.Get(q_237, N.p, ref S[607]));
_ = J.M(J.Get(self, N.pumpM, ref S[608]), N.setMatrixAt, ref S[609], i_236, M_238);
_ = J.Set(J.Get(J.Get(self, N.pumpM, ref S[612]), N.instanceMatrix, ref S[613]), N.needsUpdate, ref S[614], true);
return default(Val);
}
public static Val Wick_43_buildTrack(Val self) { _ = J.Set(self, N.curve, ref S[619], (Val)new Three.CatmullRomCurve3(J.M(J.Get(M_world.WICK_117, N.track, ref S[615]), N.map, ref S[616], J.F1((_39, p39_0) => { Val x_246 = J.At(p39_0, 0d);
Val z_247 = J.At(p39_0, 1d);
return (Val)new Three.Vector3(J.Add(J.X(M_world.WICK_117, ref S[617]), x_246), 0d, J.Add(J.Z(M_world.WICK_117, ref S[618]), z_247)); })), true, "catmullrom", 0.5d));
_ = J.Set(self, N.pts, ref S[623], J.M(J.M(J.Get(self, N.curve, ref S[620]), N.getSpacedPoints, ref S[621], 260d), N.slice, ref S[622], 0d, 260d));
_ = J.Set(self, N.len, ref S[626], J.M(J.Get(self, N.curve, ref S[624]), N.getLength, ref S[625]));
Val s_240 = J.New((Val)M_beasts.Sculpt_13);
Val a_241 = J.M(self, N.on, ref S[627], 0d);
Val b_242 = J.M(self, N.on, ref S[628], 0d, 7d);
Val c_243 = J.M(self, N.on, ref S[629], 0d, (-7d));
double T_244 = 8016948d;
{ Arr t36 = J.It(J.A(b_242, c_243)); for (int it36 = 0; it36 < t36.n; it36++) { Val q_248 = t36.a[it36];
{ _ = J.M(s_240, N.add, ref S[630], M_beasts.tube_10(J.A(J.A(J.X(q_248, ref S[631]), (J.Yn(q_248, ref S[632]) - 0.4d), J.Z(q_248, ref S[633])), J.A(J.X(q_248, ref S[634]), (J.Yn(q_248, ref S[635]) + 6d), J.Z(q_248, ref S[636]))), J.A(0.24d, 0.18d), 8d, 0d, default(Val)), T_244);
_ = J.M(M_world.colliders_155, N.push, ref S[637], J.O(L10, J.X(q_248, ref S[638]), J.Z(q_248, ref S[639]), 0.3d, (J.Yn(q_248, ref S[640]) + 6d)));
} } }
_ = J.M(s_240, N.add, ref S[641], M_beasts.tube_10(J.A(J.A(J.X(b_242, ref S[642]), (J.Yn(b_242, ref S[643]) + 5.7d), J.Z(b_242, ref S[644])), J.A(J.X(a_241, ref S[645]), (J.Yn(a_241, ref S[646]) + 6.4d), J.Z(a_241, ref S[647])), J.A(J.X(c_243, ref S[648]), (J.Yn(c_243, ref S[649]) + 5.7d), J.Z(c_243, ref S[650]))), J.A(0.12d, 0.12d, 0.12d), 8d, 0d, default(Val)), T_244);
{ double i_249 = 0d;
for (; (i_249 < 13d); i_249++) { { double k_250 = (i_249 / 12d);
double x_251 = (J.Xn(b_242, ref S[651]) + ((J.Xn(c_243, ref S[652]) - J.Xn(b_242, ref S[653])) * k_250));
double z_252 = (J.Zn(b_242, ref S[654]) + ((J.Zn(c_243, ref S[655]) - J.Zn(b_242, ref S[656])) * k_250));
double y_253 = (((J.Yn(b_242, ref S[657]) + ((J.Yn(c_243, ref S[658]) - J.Yn(b_242, ref S[659])) * k_250)) + 5.5d) + (Lib.Sin((k_250 * Math.PI)) * 0.55d));
_ = J.M(s_240, N.add, ref S[660], M_beasts.blade_12((Val)(1.1d), 0.5d, 0.1d, 0.9d), (J.T((i_249 % 2d)) ? 14178362d : 16050380d), J.A(x_251, y_253, z_252), J.A(Math.PI, 0d, 0d));
} } }
_ = J.M(s_240, N.mesh, ref S[661], J.Get(self, N.clay, ref S[662]), J.Get(self, N.props, ref S[663]));
_ = J.Set(self, N.hurdles, ref S[664], J.A(0.17d, 0.38d, 0.62d, 0.84d));
Val h_245 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t37 = J.It(J.Get(self, N.hurdles, ref S[665])); for (int it37 = 0; it37 < t37.n; it37++) { Val u_254 = t37.a[it37];
{ { Arr t38 = (kept336 ??= J.It(J.A((-4.2d), (-2.1d), 0d, 2.1d, 4.2d))); for (int it38 = 0; it38 < t38.n; it38++) { Val e_255 = t38.a[it38];
{ Val q_256 = J.M(self, N.on, ref S[666], u_254, e_255);
double d_257 = J.N(J.M(self, N.yawAt, ref S[667], u_254));
_ = J.M(h_245, N.add, ref S[668], M_cottage.box_17(2d, 0.95d, 1d), J.M((Val)new Three.Color(14198856d), N.multiplyScalar, ref S[669], (0.88d + (Math.Abs(J.N(e_255)) * 0.03d))), J.A(J.X(q_256, ref S[670]), (J.Yn(q_256, ref S[671]) + 0.45d), J.Z(q_256, ref S[672])), J.A(0d, d_257, 0d));
_ = J.M(M_world.colliders_155, N.push, ref S[673], J.O(L10, J.X(q_256, ref S[674]), J.Z(q_256, ref S[675]), 0.75d, (J.Yn(q_256, ref S[676]) + 0.95d)));
} } }
} } }
_ = J.M(h_245, N.mesh, ref S[677], J.Get(self, N.clay, ref S[678]), J.Get(self, N.props, ref S[679]));
_ = J.Set(self, N.car, ref S[693], J.M(J.A(0.07d, 0.11d, 0.28d, 0.32d, 0.5d, 0.55d, 0.73d, 0.94d), N.map, ref S[680], J.F2((_40, u_258, i_259) => { Val q_260 = J.M(self, N.on, ref S[681], u_258, (((J.N(i_259) % 3d) - 1d) * 3d));
Val c_261 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(c_261, N.add, ref S[682], M_beasts.lathe_11(J.A(J.A(0.02d, (-0.75d)), J.A(0.16d, (-0.3d)), J.A(0.24d, 0.25d), J.A(0.12d, 0.38d), J.A(0.01d, 0.4d)), Val.Null, 14d), 15764010d);
{ Arr t39 = (kept337 ??= J.It(J.A((-0.4d), 0d, 0.4d))); for (int it39 = 0; it39 < t39.n; it39++) { Val a_263 = t39.a[it39];
{ _ = J.M(c_261, N.add, ref S[683], M_beasts.blade_12((Val)(0.7d), 0.12d, 0.2d, 0.35d), 6987834d, J.A(0d, 0.36d, 0d), J.A(0d, (J.N(a_263) * 3d), a_263));
} } }
Val m_262 = J.M(c_261, N.mesh, ref S[684], J.Get(self, N.clay, ref S[685]), J.Get(self, N.props, ref S[686]), J.A(J.X(q_260, ref S[687]), (J.Yn(q_260, ref S[688]) + 1.5d), J.Z(q_260, ref S[689])));
_ = J.M(J.Get(m_262, N.scale, ref S[690]), N.setScalar, ref S[691], 1.5d);
_ = J.Set(m_262, N.visible, ref S[692], false);
return J.O(L16, m_262, q_260, 0d);
})));
return default(Val);
}
public static Val Wick_43_on(Val self, Val u_264, Val p41_1) { Val side_265 = J.Def(p41_1) ? p41_1 : (Val)(0d);
_ = (u_264 = (Val)((((J.N(u_264) % 1d) + 1d) % 1d)));
Val p_266 = J.M(J.Get(self, N.curve, ref S[694]), N.getPointAt, ref S[695], u_264);
Val t_267 = J.M(J.Get(self, N.curve, ref S[696]), N.getTangentAt, ref S[697], u_264);
_ = J.Set(p_266, N.x, ref S[700], (J.Xn(p_266, ref S[698]) + (J.Zn(t_267, ref S[699]) * J.N(side_265))));
_ = J.Set(p_266, N.z, ref S[703], (J.Zn(p_266, ref S[701]) - (J.Xn(t_267, ref S[702]) * J.N(side_265))));
_ = J.Set(p_266, N.y, ref S[706], M_world.groundAt_145(J.Xn(p_266, ref S[704]), J.Zn(p_266, ref S[705]), 90d));
return p_266;
}
public static Val Wick_43_yawAt(Val self, Val u_268) { Val t_269 = J.M(J.Get(self, N.curve, ref S[707]), N.getTangentAt, ref S[708], (((J.N(u_268) % 1d) + 1d) % 1d));
return (Val)(Lib.Atan2(J.Xn(t_269, ref S[709]), J.Zn(t_269, ref S[710])));
}
public static Val Wick_43_people(Val self) { Val G_270 = J.Get(self, N.G, ref S[711]);
Val spot_271 = J.Set(self, N.spot, ref S[715], J.O(L17, at_36((Val)(4.5d), (Val)(3d), default(Val)), (J.T(J.Get(J.Get(self, N.S, ref S[712]), N.flour, ref S[713])) ? J.Get(self, N.counter, ref S[714]) : at_36((Val)(17d), (Val)((-10d)), default(Val))), at_36((Val)((-6d)), (Val)(9d), default(Val)), at_36((Val)(38d), (Val)(17d), default(Val)), at_36((Val)((-9d)), (Val)((-14d)), default(Val))));
{ Arr t40 = J.Walk(spot_271); for (int it40 = 0; it40 < t40.n; it40++) { string id_272 = J.S(t40.a[it40]);
{ Val a_273 = J.SetK(J.Get(self, N.a, ref S[718]), id_272, J.New((Val)M_kin.Actor_24, id_272, J.GetK(spot_271, id_272), J.Get(G_270, N.scene, ref S[717]), "wick"));
_ = J.Set(a_273, N.yaw, ref S[727], Lib.Atan2((J.Xn(J.Get(self, N.fire, ref S[719]), ref S[720]) - J.Xn(J.Get(a_273, N.pos, ref S[721]), ref S[722])), (J.Zn(J.Get(self, N.fire, ref S[723]), ref S[724]) - J.Zn(J.Get(a_273, N.pos, ref S[725]), ref S[726]))));
if (J.T(J.Get(J.Get(self, N.S, ref S[728]), N.open, ref S[729]))) { _ = J.M(a_273, N.stand, ref S[730]);
} else { _ = J.Set(J.Get(a_273, N.model, ref S[732]), N.visible, ref S[733], false);
}
} } }
_ = J.Set(self, N.seekAt, ref S[734], Val.Null);
return default(Val);
}
public static Val Wick_43_at(Val self, Val who_274) { return (J.Eq(who_274, (Val)("juniper")) ? J.Get(J.Get(J.Get(self, N.a, ref S[735]), N.agnes, ref S[736]), N.pos, ref S[737]) : (J.NN(out Val t43, J.GetK(J.Get(self, N.a, ref S[738]), who_274)) ? J.Get(t43, N.pos, ref S[739]) : default(Val)));
}
public static Val Wick_43_named(Val self, Val who_275) { return J.GetK(NAMES_37, who_275);
}
public static Val Wick_43_call(Val self, Val who_276, Val line_277, Val p46_2) { Val secs_278 = J.Def(p46_2) ? p46_2 : (Val)(4.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[740]), N.ui, ref S[741]), N.call, ref S[742], (J.T(out Val t44, (J.NN(out Val t45, J.GetK(NAMES_37, who_276)) ? J.At(J.M(t45, N.split, ref S[743], ","), 0d) : default(Val))) ? t44 : who_276), line_277, secs_278);
return default(Val);
}
public static Val Wick_43_once(Val self, Val k_279, Val who_280, Val line_281, Val secs_282) { if (J.T(J.GetK(J.Get(self, N.said, ref S[744]), k_279))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[746]), k_279, 1d);
_ = J.M(self, N.call, ref S[747], who_280, line_281, secs_282);
return default(Val);
}
public static Val Wick_43_win(Val self, Val k_283, Val p_284) { _ = J.M(J.Get(J.Get(self, N.G, ref S[748]), N.missions, ref S[749]), N.win, ref S[750], "wick", k_283, p_284);
_ = J.M(J.Get(self, N.G, ref S[751]), N.save, ref S[752]);
return default(Val);
}
public static Val Wick_43_lines(Val self, Val id_285) { Val k_287 = default(Val);
Val S_286 = J.Get(self, N.S, ref S[753]);
k_287 = J.SetK(J.Get(self, N.said, ref S[756]), ("n" + J.S(id_285)), J.Add((J.NN(out Val t48, J.GetK(J.Get(self, N.said, ref S[755]), ("n" + J.S(id_285)))) ? t48 : (Val)((-1d))), (Val)(1d)));
Val pick_288(Val l_289) => J.At(l_289, (J.N(k_287) % J.Len(l_289)));
if (J.T(J.Get(S_286, N.night, ref S[757]))) { return pick_288(J.GetK(J.O(L17, J.A(J.A("I keep looking at that fire and thinking somebody's going to tell me off for it."), J.A("Are you off again? Have you eaten? You haven't. Sit down for a second.")), J.A(J.A("I hadn't baked in so long that I've burned one of everything. The next batch will be perfect!"), J.A("Sleep? How could I sleep when I've finally got my oven working?")), J.A(J.A("I hit eleven of those things with turnips! Eleven!"), J.A("Next year I'm going to enter the derby on a goose.")), J.A(J.A("Pudding slept through the whole fight. That's so typical of her."), J.A("I think Pudding likes you more than me. It's all right. I'd like you more too.")), J.A(J.A("Mo's opened the good jar of plums! We only do that on very special days."), J.A("Come and sit on our roof with us one evening. It's got the best view in the village."))), id_285));
}
return J.GetK(J.O(L17, pick_288(J.A(J.A("Ring that bell when you're ready, and don't let the bonfire go out. That's all there is to it. I say that as if it's nothing.", "It'll go better on a full stomach, mind you. Tully needs flour. Gus needs his pig. And Fitch needs tiring out."), J.A("Juniper used to tie that balloon to my clothesline. I lost three good sheets."))), (J.T(J.Get(S_286, N.flour, ref S[758])) ? pick_288(J.A(J.A("Try the one with the seeds on top. Go on, it's free. Take two, in case you drop one."), J.A("The whole valley could smell that bread! That's how we'll get everybody to come back home."))) : J.A("My bakery's right up on that cliff, because my grandfather liked the view and never thought about how he'd get the flour up there.", "The mill's on the other hill. Use some wind to get the sails turning, and the sacks of flour will slide down the chute.", "If you park the balloon at the bottom of the chute, you could catch them and fly them up to me. Would you do that?")), (J.T(J.Get(S_286, N.seek, ref S[759])) ? pick_288(J.A(J.A("You're really good at hide-and-seek, for a grown-up!"), J.A("Juniper showed me that hiding place on the roof. She's still better at this than you, though."))) : Val.Null), (!J.T(J.Get(S_286, N.pig, ref S[760])) ? J.A("My pig's called Pudding. Don't chase her, she'll only run faster. I've tried it.", "Actually, all right, you'll have to chase her. Just hold on tight once you're on!") : (J.T(J.Get(S_286, N.derby, ref S[761])) ? pick_288(J.A(J.A("She keeps showing everyone her winner's ribbon. She's so proud of it."), J.A("We can race again whenever you like. I don't even mind losing. It's fun!", "race"))) : J.A("It's two laps. Jump over the hay bales, don't run through them, and grab the carrots if you see any. They make her faster.", "Watch out for Agnes. She's won nine years in a row, and she'll tell you all about it.", "race"))), pick_288(J.A(J.A("We've lived two doors apart this whole time, and I never knew if she was all right in there. I should've just knocked."), J.A("Mo says the hot air from that chimney is strong enough to lift a cow. I haven't asked how Mo found that out."), J.A("You can see the mill from our roof. You can see everything from our roof, actually. It's great for finding out what the neighbors are up to.")))), id_285);
}
public static Val Wick_43_talk(Val self, Val id_290) { Val race_293 = default(Val);
Val G_291 = J.Get(self, N.G, ref S[762]);
Val l_292 = J.M(self, N.lines, ref S[763], id_290);
if ((J.Eq(id_290, (Val)("fitch")) && !J.T(l_292))) { _ = J.M(J.Get(G_291, N.ui, ref S[764]), N.say, ref S[765], "Fitch", J.A("I've had to stay indoors where Mom can see me for three whole years. That was the rule.", "So now I'm going to hide where nobody can see me! Count to ten, and then come and find me!"), J.F0((_52) => J.M(self, N.hide, ref S[766], 0d)));
return default(Val);
}
race_293 = J.M(l_292, N.includes, ref S[767], "race");
_ = J.M(J.Get(G_291, N.ui, ref S[768]), N.say, ref S[769], J.GetK(NAMES_37, id_290), J.M(l_292, N.filter, ref S[770], J.F1((_53, x_294) => (Val)(!J.Eq(x_294, (Val)("race"))))), J.F0((_54) => { if (J.T(race_293)) { _ = J.M(self, N.startRace, ref S[771]);
}
return default(Val);
}));
return default(Val);
}
public static Val Wick_43_interact(Val self, Val p_295) { Val G_296 = J.Get(self, N.G, ref S[772]);
Val S_297 = J.Get(self, N.S, ref S[773]);
Val b_298 = J.M(J.Get(self, N.balloon, ref S[774]), N.interact, ref S[775], p_295);
if (J.T(b_298)) { return b_298;
}
if ((((!J.Eq(J.Get(G_296, N.level, ref S[776]), (Val)("wick")) || !J.T(J.Get(S_297, N.open, ref S[777]))) || J.T(J.Get(self, N.race, ref S[778]))) || J.T(J.Get(self, N.nightOn, ref S[779])))) { return Val.Null;
}
if (J.T(J.Get(self, N.seekAt, ref S[780]))) { if ((J.N(J.M(p_295, N.distanceTo, ref S[785], J.Get(J.Get(J.Get(self, N.a, ref S[786]), N.fitch, ref S[787]), N.pos, ref S[788]))) < 3d)) { return J.O(L18, "<span class=\"btn x\">X</span> Found you", J.F0((_56) => J.M(self, N.found, ref S[789])));
}
}
if ((!J.T(J.Get(S_297, N.night, ref S[790])) && (J.N(J.M(p_295, N.distanceTo, ref S[793], J.Get(self, N.bellAt, ref S[794]))) < 3d))) { return J.O(L18, "<span class=\"btn x\">X</span> Ring the bell", J.F0((_57) => J.M(self, N.startNight, ref S[795])));
}
{ Arr t49 = J.Walk(J.Get(self, N.a, ref S[796])); for (int it49 = 0; it49 < t49.n; it49++) { string id_299 = J.S(t49.a[it49]);
{ Val a_300 = J.GetK(J.Get(self, N.a, ref S[797]), id_299);
if (((id_299 == "fitch") && J.T(J.Get(self, N.seekAt, ref S[798])))) { continue;
}
if ((J.T(J.Get(J.Get(a_300, N.model, ref S[799]), N.visible, ref S[800])) && (J.N(J.M(p_295, N.distanceTo, ref S[803], J.Get(a_300, N.pos, ref S[804]))) < 3.2d))) { return J.O(L18, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.GetK(NAMES_37, id_299), N.split, ref S[805], ","), 0d))), J.F0((_58) => J.M(self, N.talk, ref S[806], id_299)));
}
} } }
return Val.Null;
}
public static Val Wick_43_light(Val self, Val h_301) { Val G_302 = J.Get(self, N.G, ref S[807]);
if (J.T(J.Get(J.Get(h_301, N.lamp, ref S[808]), N.lit, ref S[809]))) { return default(Val);
}
_ = J.Set(J.Get(h_301, N.lamp, ref S[811]), N.lit, ref S[812], true);
_ = J.Set(J.Get(h_301, N.lamp, ref S[814]), N.grow, ref S[815], 0d);
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[819]), N.chim, ref S[820]), J.Get(h_301, N.i, ref S[818]), 1d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.bell_26((J.T(out Val t53, J.At(J.A(0d, 4d, 7d, 12d, 16d, 19d), (J.N(J.M(J.Get(J.Get(self, N.S, ref S[821]), N.chim, ref S[822]), N.reduce, ref S[823], J.F2((_60, a_303, c_304) => J.Add(a_303, c_304)), 0d)) - 1d))) ? t53 : (Val)(0d)), 0.7d);
_ = J.M(G_302, N.shake, ref S[824], 0.15d);
_ = M_fx.burst_22(J.Get(h_301, N.top, ref S[825]), J.O(L19, 60d, 16756832d, 8d, 1.2d, 0.6d, 6d));
_ = J.M(self, N.call, ref S[826], J.Get(h_301, N.who, ref S[827]), J.Get(h_301, N.yes, ref S[828]), 4d);
_ = J.M(G_302, N.save, ref S[829]);
if (J.T(J.M(J.Get(J.Get(self, N.S, ref S[830]), N.chim, ref S[831]), N.every, ref S[832], Lib.g_Boolean))) { _ = J.Set(self, N.openT, ref S[833], 4.2d);
}
return default(Val);
}
public static Val Wick_43_open(Val self) { Val G_305 = default(Val);
G_305 = J.Get(self, N.G, ref S[834]);
_ = J.Set(J.Get(self, N.S, ref S[836]), N.open, ref S[837], 1d);
_ = J.Set(J.Get(self, N.heart, ref S[839]), N.awake, ref S[840], true);
_ = J.Set(J.Get(self, N.sack, ref S[842]), N.visible, ref S[843], false);
{ Arr t57 = J.Walk(J.Get(self, N.a, ref S[844])); for (int it57 = 0; it57 < t57.n; it57++) { string id_307 = J.S(t57.a[it57]);
{ _ = J.Set(J.Get(J.GetK(J.Get(self, N.a, ref S[847]), id_307), N.model, ref S[848]), N.visible, ref S[849], true);
_ = J.M(J.GetK(J.Get(self, N.a, ref S[850]), id_307), N.stand, ref S[851]);
_ = J.M(J.GetK(J.Get(self, N.a, ref S[852]), id_307), N.play, ref S[853], "Cheer", true);
} } }
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(G_305, N.shake, ref S[854], 0.3d);
{ Arr t59 = J.It(J.Get(self, N.homes, ref S[855])); for (int it59 = 0; it59 < t59.n; it59++) { Val h_308 = t59.a[it59];
{ _ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[856], J.Get(h_308, N.door, ref S[857])), N.setY, ref S[858], (J.Yn(J.Get(h_308, N.door, ref S[859]), ref S[860]) + 1.4d)), J.O(L20, 30d, 16767120d, 5d, 1d, 0.5d));
} } }
_ = J.M(G_305, N.save, ref S[861]);
{ Arr t60 = J.It(J.Get(self, N.foes, ref S[862])); for (int it60 = 0; it60 < t60.n; it60++) { Val g_309 = t60.a[it60];
{ if ((!J.T(J.Get(g_309, N.dead, ref S[863])) && (Lib.Hypot((J.Xn(J.Get(g_309, N.pos, ref S[872]), ref S[873]) - J.Xn(J.Get(self, N.fire, ref S[874]), ref S[875])), (J.Zn(J.Get(g_309, N.pos, ref S[876]), ref S[877]) - J.Zn(J.Get(self, N.fire, ref S[878]), ref S[879]))) < 46d))) { _ = J.M(g_309, N.die, ref S[880], G_305, true);
}
} } }
Val done_306 = J.F0((_62) => { _ = J.M(J.Get(G_305, N.ui, ref S[881]), N.banner, ref S[882], "the doors are open", "Highwick", "Five people and a pig, all outside at last");
_ = J.M(self, N.win, ref S[883], "doors", at_36((Val)(2.5d), (Val)(9d), default(Val)));
_ = Lib.setTimeout(J.F0((_63) => { if ((!J.T(J.Get(J.Get(self, N.S, ref S[884]), N.night, ref S[885])) && J.Eq(J.Get(G_305, N.level, ref S[886]), (Val)("wick")))) { _ = J.M(J.Get(G_305, N.ui, ref S[887]), N.objective, ref S[888], "Help out, or ring the bell when you're ready", 12d);
}
return default(Val);
}), 6000d);
return default(Val);
});
_ = J.M(J.Get(G_305, N.story, ref S[889]), N.scene, ref S[890], J.A(J.A("agnes", "Fitch, shut that door! You'll let the dark in!", "No. Leave it. I'd forgotten what the air smells like."), J.A("fitch", "You came in the balloon! Is Juniper with you?"), J.A("agnes", "No, honey.", "We put all the fires out so the dark wouldn't see us. Somebody passing through told us it'd be safer. Well, it's seen us now.", "It'll come tonight. So we'll have one big fire, and everybody around it. Ring that bell when you're ready."), J.A("gus", "Sorry, but has anybody seen my pig?")), done_306);
return default(Val);
}
public static Val Wick_43_tamed(Val self) { Val G_310 = J.Get(self, N.G, ref S[891]);
_ = J.Set(J.Get(self, N.S, ref S[893]), N.pig, ref S[894], 1d);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = J.M(self, N.call, ref S[895], "gus", "You stopped her! Nobody's ever stopped her before! She must really like you!", 5d);
_ = J.M(J.Get(G_310, N.ui, ref S[896]), N.hint, ref S[897], "Pudding is yours to ride. <span class=\"btn a\">A</span> jumps, <span class=\"btn\">B</span> hops off.", 8d);
_ = J.M(self, N.win, ref S[898], "pig", J.M(J.M(J.Get(J.Get(self, N.pig, ref S[899]), N.pos, ref S[900]), N.clone, ref S[901]), N.add, ref S[902], J.M(v_32, N.set, ref S[903], 3d, 0.5d, 0d)));
return default(Val);
}
public static Val Wick_43_spots(Val self) { Val m_311 = J.Get(M_world.WICK_117, N.mill, ref S[904]);
Val b_312 = J.Get(M_world.WICK_117, N.bluff, ref S[905]);
Val h_313 = J.At(J.Get(self, N.homes, ref S[906]), 2d);
Val r_314 = J.M(h_313, N.w, ref S[907], 0d, (M_cottage.RIDGE_13 + 0.1d), 0d);
return J.A(J.A(at_36((Val)((J.Xn(m_311, ref S[908]) - 5d)), (Val)((J.Zn(m_311, ref S[909]) - 4d)), default(Val)), "You're getting warmer! And I'm definitely not behind the mill!"), J.A(at_36((Val)((J.Xn(b_312, ref S[910]) + 9d)), (Val)((J.Zn(b_312, ref S[911]) + 9.5d)), default(Val)), "You'll never get up here! It took me ages!"), J.A((Val)new Three.Vector3(J.X(r_314, ref S[912]), J.Y(r_314, ref S[913]), J.Z(r_314, ref S[914])), "I can see the top of your head from here!"));
}
public static Val Wick_43_hide(Val self, Val k_315) { Val t62 = J.GetK(J.M(self, N.spots, ref S[915]), k_315);
Val p_316 = J.At(t62, 0d);
Val l_317 = J.At(t62, 1d);
Val f_318 = J.Get(J.Get(self, N.a, ref S[916]), N.fitch, ref S[917]);
_ = J.Set(self, N.seekAt, ref S[918], J.O(L21, k_315, l_317, 0d));
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[919], J.Get(f_318, N.pos, ref S[920])), N.setY, ref S[921], (J.Yn(J.Get(f_318, N.pos, ref S[922]), ref S[923]) + 1d)), J.O(L20, 26d, 16769184d, 5d, 0.5d, 0.5d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
if (J.T(J.Get(f_318, N.col, ref S[924]))) { double i_319 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[925], J.Get(f_318, N.col, ref S[926])));
if ((i_319 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[927], i_319, 1d);
}
_ = J.Set(f_318, N.col, ref S[928], Val.Null);
}
_ = J.M(J.Get(f_318, N.pos, ref S[929]), N.copy, ref S[930], p_316);
_ = J.M(J.Get(J.Get(f_318, N.model, ref S[931]), N.position, ref S[932]), N.copy, ref S[933], p_316);
_ = J.M(J.Get(J.Get(self, N.G, ref S[934]), N.ui, ref S[935]), N.objective, ref S[936], (J.T(k_315) ? string.Concat("Fitch is hiding again &nbsp; ", J.S(k_315), " / 3") : "Find Fitch"), 8d);
if (J.T(k_315)) { _ = J.M(self, N.call, ref S[937], "fitch", J.GetK(J.A("", "Let's play again! I'm going to hide somewhere even higher!", "One more time! This is my best hiding place!"), k_315), 4d);
}
return default(Val);
}
public static Val Wick_43_found(Val self) { Val f_321 = default(Val);
Val k_320 = J.Get(J.Get(self, N.seekAt, ref S[938]), N.k, ref S[939]);
f_321 = J.Get(J.Get(self, N.a, ref S[940]), N.fitch, ref S[941]);
_ = J.M(f_321, N.play, ref S[942], "Cheer", true);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
if ((J.N(k_320) < 2d)) { _ = J.M(self, N.hide, ref S[943], J.Add(k_320, (Val)(1d)));
return default(Val);
}
_ = J.Set(self, N.seekAt, ref S[944], Val.Null);
_ = J.Set(J.Get(self, N.S, ref S[946]), N.seek, ref S[947], 1d);
_ = J.M(self, N.call, ref S[948], "fitch", "That's the spot where Juniper always beat me!", 5d);
_ = J.M(self, N.win, ref S[949], "seek", J.M(J.M(J.Get(f_321, N.pos, ref S[950]), N.clone, ref S[951]), N.add, ref S[952], J.M(v_32, N.set, ref S[953], 1.5d, 0.2d, 1d)));
_ = Lib.setTimeout(J.F0((_68) => { _ = J.M(J.Get(f_321, N.pos, ref S[954]), N.copy, ref S[955], J.Get(J.Get(self, N.spot, ref S[956]), N.fitch, ref S[957]));
return default(Val);
}), 9000d);
return default(Val);
}
public static Val Wick_43_grind(Val self, Val dt_322) { Val G_323 = J.Get(self, N.G, ref S[958]);
Val b_324 = J.Get(self, N.balloon, ref S[959]);
Val m_325 = J.At(J.Get(b_324, N.moor, ref S[960]), 2d);
if ((J.Gn(self, N.grindT, ref S[962]) <= 0d)) { return default(Val);
}
_ = J.Set(self, N.grindT, ref S[964], (J.Gn(self, N.grindT, ref S[963]) - J.N(dt_322)));
_ = J.Set(self, N.sackT, ref S[966], ((J.NN(out Val t64, J.Get(self, N.sackT, ref S[965])) ? J.N(t64) : 1.4d) - J.N(dt_322)));
if (((!J.T(J.Get(J.Get(self, N.S, ref S[967]), N.open, ref S[968])) || J.T(J.Get(J.Get(self, N.S, ref S[969]), N.flour, ref S[970]))) || (J.Gn(self, N.sackT, ref S[972]) > 0d))) { return default(Val);
}
_ = J.Set(self, N.sackT, ref S[973], 1.7d);
if ((((Lib.Hypot((J.Xn(J.Get(b_324, N.pos, ref S[982]), ref S[983]) - J.Xn(J.Get(m_325, N.pos, ref S[984]), ref S[985])), (J.Zn(J.Get(b_324, N.pos, ref S[986]), ref S[987]) - J.Zn(J.Get(m_325, N.pos, ref S[988]), ref S[989]))) < 6d) && (J.Yn(J.Get(b_324, N.pos, ref S[994]), ref S[995]) < (J.Yn(J.Get(m_325, N.pos, ref S[996]), ref S[997]) + 3d))) && !J.T(J.Get(b_324, N.going, ref S[998])))) { if ((J.N(J.Get(self, N.cargo, ref S[1000])) < 3d)) { _ = J.Set(self, N.fly, ref S[1003], J.O(L22, 0d, J.M(J.Get(self, N.chute, ref S[1001]), N.clone, ref S[1002])));
}
} else { _ = J.M(self, N.once, ref S[1004], "noload", "Tully", "There goes a sack! Quick, get the balloon underneath it!", 5d);
}
return default(Val);
}
public static Val Wick_43_load(Val self, Val n_326) { _ = J.Set(self, N.cargo, ref S[1005], n_326);
_ = J.Set(J.Get(self, N.balloon, ref S[1007]), N.weight, ref S[1008], n_326);
_ = J.M(J.Get(self, N.sacks, ref S[1009]), N.forEach, ref S[1010], J.F2((_71, s_327, i_328) => { _ = J.Set(s_327, N.visible, ref S[1011], J.Lt(i_328, n_326));
return default(Val);
}));
return default(Val);
}
public static Val Wick_43_carry(Val self, Val dt_329) { Val G_330 = J.Get(self, N.G, ref S[1012]);
Val b_331 = J.Get(self, N.balloon, ref S[1013]);
if (J.T(J.Get(self, N.fly, ref S[1014]))) { Val f_332 = J.Get(self, N.fly, ref S[1015]);
_ = J.Set(f_332, N.t, ref S[1017], J.Add(J.Get(f_332, N.t, ref S[1016]), (Val)((J.N(dt_329) / 0.8d))));
_ = J.M(J.M(v_32, N.copy, ref S[1018], J.Get(f_332, N.a, ref S[1019])), N.lerp, ref S[1020], J.Get(b_331, N.pos, ref S[1021]), J.Get(f_332, N.t, ref S[1022]));
_ = J.Set(v_32, N.y, ref S[1025], (J.Yn(v_32, ref S[1023]) + (Lib.Sin((J.N(J.Get(f_332, N.t, ref S[1024])) * Math.PI)) * 1.5d)));
if (!J.T(J.Get(self, N.loose, ref S[1026]))) { _ = J.Set(self, N.loose, ref S[1030], J.M(sackShape_45(1d), N.mesh, ref S[1027], J.Get(self, N.clay, ref S[1028]), J.Get(self, N.props, ref S[1029])));
}
_ = J.Set(J.Get(self, N.loose, ref S[1032]), N.visible, ref S[1033], true);
_ = J.M(J.Get(J.Get(self, N.loose, ref S[1034]), N.position, ref S[1035]), N.copy, ref S[1036], v_32);
_ = J.Set(J.Get(J.Get(self, N.loose, ref S[1040]), N.rotation, ref S[1041]), N.x, ref S[1042], (J.N(J.Get(f_332, N.t, ref S[1039])) * 9d));
if ((J.N(J.Get(f_332, N.t, ref S[1044])) >= 1d)) { _ = J.Set(J.Get(self, N.loose, ref S[1046]), N.visible, ref S[1047], false);
_ = J.Set(self, N.fly, ref S[1048], Val.Null);
_ = J.M(self, N.load, ref S[1049], J.Add(J.Get(self, N.cargo, ref S[1050]), (Val)(1d)));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.Get(b_331, N.pos, ref S[1051]), J.O(L20, 18d, 16314592d, 3d, 0.8d, 0.6d));
_ = J.M(J.Get(G_330, N.ui, ref S[1052]), N.hint, ref S[1053], string.Concat("Flour aboard &nbsp; ", J.S(J.Get(self, N.cargo, ref S[1054])), " / 3"), 3d);
if (J.Eq(J.Get(self, N.cargo, ref S[1055]), (Val)(3d))) { _ = J.M(self, N.call, ref S[1056], "Tully", "That's all three sacks! She'll be heavy now, so keep that fire burning!", 6d);
}
}
}
if ((J.T(J.Get(self, N.cargo, ref S[1057])) && !J.T(J.Get(J.Get(self, N.S, ref S[1058]), N.flour, ref S[1059])))) { Val pad_333 = J.Get(J.At(J.Get(b_331, N.moor, ref S[1060]), 3d), N.pos, ref S[1061]);
if (((Lib.Hypot((J.Xn(J.Get(b_331, N.pos, ref S[1068]), ref S[1069]) - J.Xn(pad_333, ref S[1070])), (J.Zn(J.Get(b_331, N.pos, ref S[1071]), ref S[1072]) - J.Zn(pad_333, ref S[1073]))) < 12d) && (J.Yn(J.Get(b_331, N.pos, ref S[1077]), ref S[1078]) < (J.Yn(pad_333, ref S[1079]) + 2.2d)))) { if ((J.N(J.Get(self, N.cargo, ref S[1081])) < 3d)) { _ = J.M(self, N.once, ref S[1082], "short", "Tully", "You're not finished yet, I need three sacks. Trust me, counting sacks is most of my job.", 5d);
return default(Val);
}
_ = J.M(self, N.load, ref S[1083], 0d);
_ = J.Set(J.Get(self, N.S, ref S[1085]), N.flour, ref S[1086], 1d);
_ = J.Set(J.Get(self, N.oven, ref S[1088]), N.lit, ref S[1089], true);
_ = J.Set(J.Get(self, N.oven, ref S[1091]), N.grow, ref S[1092], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
Val t_334 = J.Get(J.Get(self, N.a, ref S[1093]), N.tully, ref S[1094]);
if (J.T(J.Get(t_334, N.col, ref S[1095]))) { _ = J.M(M_world.colliders_155, N.splice, ref S[1096], J.M(M_world.colliders_155, N.indexOf, ref S[1097], J.Get(t_334, N.col, ref S[1098])), 1d);
_ = J.Set(t_334, N.col, ref S[1099], Val.Null);
}
_ = J.M(t_334, N.stand, ref S[1100], J.Get(self, N.counter, ref S[1101]));
_ = J.M(t_334, N.play, ref S[1102], "Cheer", true);
_ = J.M(self, N.call, ref S[1103], "tully", "Watch out, everyone! First fresh bread in three years, coming through!", 6d);
_ = J.M(J.Get(G_330, N.ui, ref S[1104]), N.hint, ref S[1105], "Tully's packed you a lunch. If you run out of hearts, it'll bring you back once.", 9d);
_ = J.M(self, N.win, ref S[1106], "flour", J.M(J.M(v2_33, N.copy, ref S[1107], pad_333), N.add, ref S[1108], J.M(v_32, N.set, ref S[1109], (-3d), 0.4d, (-3d))));
}
}
return default(Val);
}
public static Val Wick_43_lunch(Val self) { Val G_335 = J.Get(self, N.G, ref S[1110]);
Val S_336 = J.Get(self, N.S, ref S[1111]);
if ((!J.T(J.Get(S_336, N.flour, ref S[1112])) || ((J.T(out double t74, J.Gn(S_336, N.lunchT, ref S[1116])) ? t74 : 0d) > (J.T(out double t75, J.Gn(J.Get(G_335, N.state, ref S[1117]), N.playSecs, ref S[1118])) ? t75 : 0d)))) { return (Val)(false);
}
_ = J.Set(S_336, N.lunchT, ref S[1121], ((J.T(out double t76, J.Gn(J.Get(G_335, N.state, ref S[1119]), N.playSecs, ref S[1120])) ? t76 : 0d) + 180d));
Val pl_337 = J.Get(G_335, N.player, ref S[1122]);
_ = J.Set(pl_337, N.hp, ref S[1124], Lib.Min(J.Gn(pl_337, N.maxHp, ref S[1123]), 2d));
_ = J.Set(pl_337, N.iframes, ref S[1126], Lib.Max(J.Gn(pl_337, N.iframes, ref S[1125]), 2d));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[1127], J.Get(pl_337, N.pos, ref S[1128])), N.setY, ref S[1129], (J.Yn(J.Get(pl_337, N.pos, ref S[1130]), ref S[1131]) + 1d)), J.O(L20, 40d, 16767120d, 5d, 0.9d, 0.5d));
_ = J.M(J.Get(G_335, N.ui, ref S[1132]), N.hint, ref S[1133], "You eat Tully's lunch. It's still warm!", 5d);
return (Val)(true);
}
public static Val Wick_43_startRace(Val self) { Val G_338 = default(Val);
G_338 = J.Get(self, N.G, ref S[1134]);
Val P_339 = J.Get(self, N.pig, ref S[1135]);
if (!J.Eq(J.Get(P_339, N.state, ref S[1136]), (Val)("tame"))) { return default(Val);
}
_ = J.M(J.Get(G_338, N.ui, ref S[1137]), N.fadeTo, ref S[1138], 1d, 0.4d);
if (!J.T(J.Get(self, N.rivals, ref S[1139]))) { _ = J.Set(self, N.rivals, ref S[1145], J.M(J.A(J.A("agnes", 14207160d, 4866112d, 5d, 1.02d), J.A("fitch", 16041120d, 16052456d, 3d, 0.965d), J.A("gus", 10119770d, 5913140d, 7d, 0.93d)), N.map, ref S[1140], J.F2((_75, p75_0, i_346) => { Val id_341 = J.At(p75_0, 0d);
Val col_342 = J.At(p75_0, 1d);
Val spot_343 = J.At(p75_0, 2d);
Val seed_344 = J.At(p75_0, 3d);
Val k_345 = J.At(p75_0, 4d);
Val g_347 = J.New((Val)M_pig.Pig_20, G_338, J.M(self, N.on, ref S[1141], 0.99d, (((J.N(i_346) - 1d) * 2.6d) + 1.3d)), "wick", J.O(L23, col_342, spot_343, seed_344, "race"));
_ = J.Set(g_347, N.racing, ref S[1142], true);
_ = M_levels.placeNew_13(J.Get(J.Get(g_347, N.shape, ref S[1143]), N.g, ref S[1144]));
return J.O(L24, id_341, g_347, k_345, J.GetK(J.A((-4.2d), (-1.6d), 4d), i_346));
})));
}
_ = J.Set(self, N.race, ref S[1146], J.O(L25, (-3.6d), 0d, Val.Null, 4d, 0d));
Val a_340 = J.M(self, N.on, ref S[1147], 0.985d, 1.2d);
_ = J.M(J.Get(P_339, N.pos, ref S[1148]), N.copy, ref S[1149], a_340);
_ = J.Set(P_339, N.yaw, ref S[1151], J.M(self, N.yawAt, ref S[1150], 0.985d));
_ = J.Set(P_339, N.sp, ref S[1152], 0d);
_ = J.Set(P_339, N.air, ref S[1153], false);
_ = J.Set(P_339, N.locked, ref S[1154], true);
if (!J.T(J.Get(P_339, N.on, ref S[1155]))) { _ = J.M(J.Get(G_338, N.player, ref S[1156]), N.teleport, ref S[1157], J.M(J.M(v_32, N.copy, ref S[1158], a_340), N.setY, ref S[1159], (J.Yn(a_340, ref S[1160]) + 1.6d)), J.Get(P_339, N.yaw, ref S[1161]));
_ = J.M(P_339, N.mount, ref S[1162], true);
} else { _ = J.Set(P_339, N.seat, ref S[1169], J.M(J.M(J.M(J.Get(J.Get(G_338, N.player, ref S[1163]), N.pos, ref S[1164]), N.copy, ref S[1165], a_340), N.setY, ref S[1166], (J.Yn(a_340, ref S[1167]) + 1.6d)), N.clone, ref S[1168]));
}
if (J.NN(out Val t77, J.Get(G_338, N.snapYaw, ref S[1170]))) { _ = J.CS(t77, G_338, (J.Gn(P_339, N.yaw, ref S[1171]) + Math.PI)); }
_ = J.M(J.Get(self, N.rivals, ref S[1172]), N.forEach, ref S[1173], J.F1((_76, r_348) => { _ = J.Set(r_348, N.u, ref S[1174], (-0.015d));
_ = J.Set(r_348, N.hop, ref S[1175], 0d);
_ = J.Set(J.Get(J.Get(J.Get(r_348, N.g, ref S[1179]), N.shape, ref S[1180]), N.g, ref S[1181]), N.visible, ref S[1182], true);
Val A_349 = J.GetK(J.Get(self, N.a, ref S[1183]), J.Get(r_348, N.id, ref S[1184]));
if (J.T(J.Get(A_349, N.col, ref S[1185]))) { _ = J.M(M_world.colliders_155, N.splice, ref S[1186], J.M(M_world.colliders_155, N.indexOf, ref S[1187], J.Get(A_349, N.col, ref S[1188])), 1d);
_ = J.Set(A_349, N.col, ref S[1189], Val.Null);
}
_ = J.M(A_349, N.play, ref S[1190], "Sit_Chair_Idle");
_ = J.Set(A_349, N.watch, ref S[1191], false);
return default(Val);
}));
{ Arr t79 = J.It(J.Get(self, N.car, ref S[1192])); for (int it79 = 0; it79 < t79.n; it79++) { Val c_350 = t79.a[it79];
{ _ = J.Set(c_350, N.t, ref S[1193], 0d);
} } }
_ = J.M(J.Get(G_338, N.ui, ref S[1194]), N.fadeTo, ref S[1195], 0d, 0.5d);
return default(Val);
}
public static Val Wick_43_raceStep(Val self, Val dt_351) { Val R_353 = default(Val);
Val G_352 = J.Get(self, N.G, ref S[1196]);
R_353 = J.Get(self, N.race, ref S[1197]);
Val P_354 = J.Get(self, N.pig, ref S[1198]);
Val before_355 = J.Get(R_353, N.t, ref S[1199]);
_ = J.Set(R_353, N.t, ref S[1201], J.Add(J.Get(R_353, N.t, ref S[1200]), dt_351));
{ Arr t80 = (kept338 ??= J.It(J.A(3d, 2d, 1d))); for (int it80 = 0; it80 < t80.n; it80++) { Val k_363 = t80.a[it80];
{ if (((J.N(before_355) < (-J.N(k_363))) && (J.N(J.Get(R_353, N.t, ref S[1203])) >= (-J.N(k_363))))) { _ = J.M(J.Get(G_352, N.ui, ref S[1204]), N.objective, ref S[1205], Lib.String(k_363), 0.9d);
_ = M_audio.bell_26((Val)((-5d)), 0.6d);
}
} } }
if (((J.N(before_355) < 0d) && (J.N(J.Get(R_353, N.t, ref S[1207])) >= 0d))) { _ = J.M(J.Get(G_352, N.ui, ref S[1208]), N.objective, ref S[1209], "Go!", 1.4d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.Set(P_354, N.locked, ref S[1210], false);
}
if ((!J.T(J.Get(P_354, N.on, ref S[1211])) && (J.N(J.Get(R_353, N.t, ref S[1213])) > 0d))) { _ = J.Set(R_353, N.@out, ref S[1215], J.Add(J.Get(R_353, N.@out, ref S[1214]), dt_351));
if ((J.N(J.Get(R_353, N.@out, ref S[1217])) > 5d)) { return J.M(self, N.endRace, ref S[1218], 0d);
}
if (((J.N(J.Get(R_353, N.@out, ref S[1220])) > 0.2d) && (J.N(J.Get(R_353, N.@out, ref S[1222])) < 0.3d))) { _ = J.M(J.Get(G_352, N.ui, ref S[1223]), N.hint, ref S[1224], "Quick, get back on her!", 3d);
}
if (((J.N(J.M(J.Get(P_354, N.pos, ref S[1229]), N.distanceTo, ref S[1230], J.Get(J.Get(G_352, N.player, ref S[1231]), N.pos, ref S[1232]))) < 2.6d) && (J.N(J.Get(R_353, N.@out, ref S[1234])) > 0.8d))) { _ = J.M(P_354, N.mount, ref S[1235], true);
_ = J.Set(R_353, N.@out, ref S[1236], 0d);
}
} else { _ = J.Set(R_353, N.@out, ref S[1237], 0d);
}
double best_356 = 0d;
double bd_357 = 1000000000d;
double n_358 = J.Len(J.Get(self, N.pts, ref S[1238]));
{ double i_364 = 0d;
for (; (i_364 < n_358); i_364++) { { Val q_365 = J.At(J.Get(self, N.pts, ref S[1239]), i_364);
double d_366 = (Math.Pow((J.Xn(q_365, ref S[1240]) - J.Xn(J.Get(P_354, N.pos, ref S[1241]), ref S[1242])), 2d) + Math.Pow((J.Zn(q_365, ref S[1243]) - J.Zn(J.Get(P_354, N.pos, ref S[1244]), ref S[1245])), 2d));
if ((d_366 < bd_357)) { _ = (bd_357 = d_366);
_ = (best_356 = i_364);
}
} } }
double u_359 = (best_356 / n_358);
if (J.Eq(J.Get(R_353, N.last, ref S[1246]), Val.Null)) { _ = J.Set(R_353, N.last, ref S[1247], u_359);
_ = J.Set(R_353, N.prog, ref S[1248], ((u_359 > 0.5d) ? (u_359 - 1d) : u_359));
}
double du_360 = ((((u_359 - J.N(J.Get(R_353, N.last, ref S[1249]))) + 1.5d) % 1d) - 0.5d);
if (((Math.Abs(du_360) < 0.08d) && (bd_357 < (18d * 18d)))) { _ = J.Set(R_353, N.prog, ref S[1251], (J.Gn(R_353, N.prog, ref S[1250]) + du_360));
_ = J.Set(R_353, N.last, ref S[1252], u_359);
} else if ((bd_357 > (22d * 22d))) { _ = J.M(J.Get(G_352, N.ui, ref S[1253]), N.hint, ref S[1254], "You've gone off the track! It's back that way!", 1.5d);
}

double place_361 = 1d;
{ Arr t81 = J.It(J.Get(self, N.rivals, ref S[1255])); for (int it81 = 0; it81 < t81.n; it81++) { Val r_367 = t81.a[it81];
{ if ((J.N(J.Get(R_353, N.t, ref S[1257])) > 0d)) { double gap_371 = (J.Gn(R_353, N.prog, ref S[1258]) - J.N(J.Get(r_367, N.u, ref S[1259])));
double sp_372 = ((((15.1d + Lib.Max((-2.6d), Lib.Min(2d, (gap_371 * 26d)))) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1260])) * 0.7d)), J.Get(r_367, N.side, ref S[1261])))) * 1.1d)) * J.N(J.Get(r_367, N.k, ref S[1262]))) * Lib.Min(1d, (J.N(J.Get(R_353, N.t, ref S[1263])) / 1.6d)));
_ = J.Set(r_367, N.u, ref S[1266], J.Add(J.Get(r_367, N.u, ref S[1264]), (Val)(((sp_372 * J.N(dt_351)) / J.Gn(self, N.len, ref S[1265])))));
_ = J.Set(J.Get(r_367, N.g, ref S[1268]), N.sp, ref S[1269], sp_372);
} else { _ = J.Set(J.Get(r_367, N.g, ref S[1271]), N.sp, ref S[1272], 0d);
}
double f_368 = (((J.N(J.Get(r_367, N.u, ref S[1273])) % 1d) + 1d) % 1d);
{ Arr t84 = J.It(J.Get(self, N.hurdles, ref S[1274])); for (int it84 = 0; it84 < t84.n; it84++) { Val h_373 = t84.a[it84];
{ double d_374 = ((J.N(h_373) - f_368) * J.Gn(self, N.len, ref S[1275]));
if ((((d_374 > 0d) && (d_374 < 4.5d)) && !J.T(J.Get(r_367, N.hop, ref S[1276])))) { _ = J.Set(r_367, N.hop, ref S[1277], 0.001d);
}
} } }
if (J.T(J.Get(r_367, N.hop, ref S[1278]))) { _ = J.Set(r_367, N.hop, ref S[1280], J.Add(J.Get(r_367, N.hop, ref S[1279]), dt_351));
if ((J.N(J.Get(r_367, N.hop, ref S[1282])) > 0.62d)) { _ = J.Set(r_367, N.hop, ref S[1283], 0d);
}
}
Val q_369 = J.M(self, N.on, ref S[1284], J.Get(r_367, N.u, ref S[1285]), J.Add(J.Get(r_367, N.side, ref S[1286]), (Val)((Lib.Sin(((J.N(J.Get(self, N.t, ref S[1287])) * 0.5d) + (J.N(J.Get(r_367, N.side, ref S[1288])) * 3d))) * 1.1d))));
_ = J.M(J.Get(J.Get(r_367, N.g, ref S[1289]), N.pos, ref S[1290]), N.copy, ref S[1291], q_369);
_ = J.Set(J.Tmp(out Val t85, J.Get(J.Get(r_367, N.g, ref S[1292]), N.pos, ref S[1293])), N.y, ref S[1296], (J.Yn(t85, ref S[1294]) + (Lib.Sin((Lib.Min(1d, (J.N((J.T(out Val t86, J.Get(r_367, N.hop, ref S[1295])) ? t86 : (Val)(0d))) / 0.62d)) * Math.PI)) * 2.3d)));
_ = J.Set(J.Get(r_367, N.g, ref S[1299]), N.air, ref S[1300], !!J.T(J.Get(r_367, N.hop, ref S[1298])));
_ = J.Set(J.Get(r_367, N.g, ref S[1304]), N.vy, ref S[1305], (J.T(J.Get(r_367, N.hop, ref S[1302])) ? (6d - (J.N(J.Get(r_367, N.hop, ref S[1303])) * 20d)) : 0d));
_ = J.Set(J.Get(r_367, N.g, ref S[1309]), N.yaw, ref S[1310], J.M(self, N.yawAt, ref S[1307], J.Get(r_367, N.u, ref S[1308])));
_ = J.M(J.Get(r_367, N.g, ref S[1311]), N.update, ref S[1312], dt_351);
Val A_370 = J.GetK(J.Get(self, N.a, ref S[1313]), J.Get(r_367, N.id, ref S[1314]));
_ = J.Set(J.Tmp(out Val t90, J.M(J.Get(A_370, N.pos, ref S[1315]), N.copy, ref S[1316], J.Get(J.Get(r_367, N.g, ref S[1317]), N.pos, ref S[1318]))), N.y, ref S[1320], (J.Yn(t90, ref S[1319]) + 1.05d));
_ = J.Set(A_370, N.yaw, ref S[1323], J.Get(J.Get(r_367, N.g, ref S[1321]), N.yaw, ref S[1322]));
if ((J.N(J.Get(r_367, N.u, ref S[1326])) > J.Gn(R_353, N.prog, ref S[1327]))) { place_361++;
}
if (((J.N(J.Get(r_367, N.u, ref S[1329])) >= 2d) && !J.T(J.Get(r_367, N.done, ref S[1330])))) { _ = J.Set(r_367, N.done, ref S[1331], true);
}
} } }
double lap_362 = Lib.Max(1d, Lib.Min(2d, (Math.Floor(J.Gn(R_353, N.prog, ref S[1332])) + 1d)));
if ((J.N(J.Get(R_353, N.t, ref S[1334])) > 1.4d)) { _ = J.M(J.Get(G_352, N.ui, ref S[1335]), N.objective, ref S[1336], string.Concat(J.S(J.At(J.A("", "1st", "2nd", "3rd", "4th"), place_361)), " &nbsp; lap ", J.S(lap_362), " / 2"), 0.4d);
}
if (((J.T(J.Get(R_353, N.place, ref S[1337])) && (place_361 < J.N(J.Get(R_353, N.place, ref S[1339])))) && (J.N(J.Get(R_353, N.t, ref S[1341])) > 4d))) { _ = M_audio.sfx_20((Val)("chime"), default(Val));
if ((Lib.Random() < 0.5d)) { _ = J.M(self, N.call, ref S[1342], (J.T(out Val t91, (J.NN(out Val t92, J.M(J.Get(self, N.rivals, ref S[1343]), N.find, ref S[1344], J.F1((_78, r_375) => (Val)(((J.N(J.Get(r_375, N.u, ref S[1347])) < J.Gn(R_353, N.prog, ref S[1348])) && (J.N(J.Get(r_375, N.u, ref S[1351])) > (J.Gn(R_353, N.prog, ref S[1352]) - 0.03d))))))) ? J.Get(t92, N.id, ref S[1353]) : default(Val))) ? t91 : (Val)("gus")), J.At(J.A("Hey!", "See you at the finish line!", "I was about to take that corner!"), Math.Floor((Lib.Random() * 3d))), 2.4d);
}
}
_ = J.Set(R_353, N.place, ref S[1354], place_361);
if ((J.Gn(R_353, N.prog, ref S[1356]) >= 2d)) { _ = J.M(self, N.endRace, ref S[1357], place_361);
}
return default(Val);
}
public static Val Wick_43_endRace(Val self, Val place_376) { Val G_377 = J.Get(self, N.G, ref S[1358]);
_ = J.Set(self, N.race, ref S[1359], Val.Null);
{ Arr t94 = J.It(J.Get(self, N.rivals, ref S[1360])); for (int it94 = 0; it94 < t94.n; it94++) { Val r_378 = t94.a[it94];
{ _ = J.Set(J.Get(J.Get(J.Get(r_378, N.g, ref S[1364]), N.shape, ref S[1365]), N.g, ref S[1366]), N.visible, ref S[1367], false);
_ = J.Set(r_378, N.done, ref S[1368], false);
Val A_379 = J.GetK(J.Get(self, N.a, ref S[1369]), J.Get(r_378, N.id, ref S[1370]));
_ = J.M(A_379, N.stand, ref S[1371], J.GetK(J.Get(self, N.spot, ref S[1372]), J.Get(r_378, N.id, ref S[1373])));
} } }
_ = J.Set(J.Get(self, N.pig, ref S[1375]), N.locked, ref S[1376], false);
if (!J.T(place_376)) { _ = J.M(J.Get(G_377, N.ui, ref S[1377]), N.hint, ref S[1378], "Talk to Gus if you want to race again.", 5d);
return default(Val);
}
if (J.Eq(place_376, (Val)(1d))) { _ = M_audio.sfx_20((Val)("fanfare"), default(Val));
bool first_380 = !J.T(J.Get(J.Get(self, N.S, ref S[1379]), N.derby, ref S[1380]));
_ = J.Set(J.Get(self, N.S, ref S[1382]), N.derby, ref S[1383], 1d);
_ = J.M(self, N.call, ref S[1384], "agnes", (first_380 ? "I've won this for nine years in a row! Nine! Well, I suppose you'd better have the winner's hat. Look after it." : "You won again? Somebody check that pig for springs!"), 6d);
if (first_380) { _ = J.M(J.Get(G_377, N.ui, ref S[1385]), N.hint, ref S[1386], "Pudding's decided she wants to live with you! Look for her on the other islands.", 9d);
Val p_381 = J.Get(J.Get(self, N.pig, ref S[1387]), N.pos, ref S[1388]);
_ = J.M(self, N.win, ref S[1389], "derby", J.M(v2_33, N.set, ref S[1390], (J.Xn(p_381, ref S[1391]) + (Lib.Sin(J.Gn(J.Get(self, N.pig, ref S[1392]), N.yaw, ref S[1393])) * 7d)), (J.Yn(p_381, ref S[1394]) + 0.4d), (J.Zn(p_381, ref S[1395]) + (Lib.Cos(J.Gn(J.Get(self, N.pig, ref S[1396]), N.yaw, ref S[1397])) * 7d))));
}
} else { _ = M_audio.sfx_20((Val)("fall"), default(Val));
_ = J.M(self, N.call, ref S[1398], (J.Eq(place_376, (Val)(4d)) ? "gus" : "agnes"), (J.Eq(place_376, (Val)(4d)) ? "I beat somebody! I actually beat somebody!" : "That was close! Try going wide at the mill, then cutting in under the cliff."), 5d);
_ = J.M(J.Get(G_377, N.ui, ref S[1399]), N.objective, ref S[1400], string.Concat(J.S(J.GetK(J.A("", "", "2nd", "3rd", "4th"), place_376)), ". Talk to Gus to go again"), 7d);
}
_ = J.M(G_377, N.save, ref S[1401]);
return default(Val);
}
public static Val Wick_43_startNight(Val self) { Val G_382 = J.Get(self, N.G, ref S[1402]);
_ = J.Set(self, N.ringT, ref S[1403], 3d);
_ = M_audio.sfx_20((Val)("gong"), default(Val));
_ = M_audio.bell_26((Val)((-12d)), 0.9d);
_ = J.Set(self, N.nightOn, ref S[1404], J.O(L26, (-5d), 0d, J.A(), 0d));
_ = J.Set(self, N.fuel, ref S[1405], 100d);
_ = J.Set(self, N.flare, ref S[1406], 0d);
_ = J.Set(J.Get(self, N.fireLamp, ref S[1408]), N.lit, ref S[1409], true);
_ = J.Set(J.Get(self, N.fireLamp, ref S[1411]), N.grow, ref S[1412], 0d);
{ Arr t100 = J.It(J.Get(self, N.homes, ref S[1413])); for (int it100 = 0; it100 < t100.n; it100++) { Val h_383 = t100.a[it100];
{ _ = J.Set(h_383, N.dim, ref S[1414], true);
} } }
_ = J.M(J.Get(G_382, N.ui, ref S[1415]), N.banner, ref S[1416], "the long night", "Keep the fire in", "");
_ = J.M(self, N.call, ref S[1417], "agnes", "Everybody get around the fire, and grab something you can throw!", 5d);
_ = J.M(J.Get(G_382, N.ui, ref S[1418]), N.hint, ref S[1419], "Hit the bonfire with Ember to make it <b>roar</b> and scare them back.", 8d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(J.A("agnes", "tully", "fitch", "gus", "dot"), N.forEach, ref S[1420], J.F2((_81, id_384, i_385) => { double a_386 = (((J.N(i_385) / 5d) * TAU_34) + 0.5d);
Val A_387 = J.GetK(J.Get(self, N.a, ref S[1421]), id_384);
if (J.T(J.Get(A_387, N.col, ref S[1422]))) { _ = J.M(M_world.colliders_155, N.splice, ref S[1423], J.M(M_world.colliders_155, N.indexOf, ref S[1424], J.Get(A_387, N.col, ref S[1425])), 1d);
_ = J.Set(A_387, N.col, ref S[1426], Val.Null);
}
_ = J.M(J.M(J.Get(A_387, N.pos, ref S[1427]), N.copy, ref S[1428], J.Get(self, N.fire, ref S[1429])), N.add, ref S[1430], J.M(v_32, N.set, ref S[1431], (Lib.Cos(a_386) * 4.6d), 0d, (Lib.Sin(a_386) * 4.6d)));
_ = J.Set(J.Get(A_387, N.pos, ref S[1437]), N.y, ref S[1438], M_world.groundAt_145(J.Xn(J.Get(A_387, N.pos, ref S[1433]), ref S[1434]), J.Zn(J.Get(A_387, N.pos, ref S[1435]), ref S[1436]), 90d));
_ = J.Set(A_387, N.throwT, ref S[1439], (1d + (J.N(i_385) * 0.6d)));
_ = J.Set(A_387, N.watch, ref S[1440], false);
_ = J.M(A_387, N.play, ref S[1441], "Idle");
return default(Val);
}));
_ = Lib.Object_assign(J.Get(M_levels.LOOK_15, N.wick, ref S[1442]), J.O(L27, J.A(1315370d, 1711172d), J.A(3023936d, 5913172d), J.A(2761784d, 4863048d), J.A(8423616d, 11051224d), J.A(5921416d, 8026280d), J.A(2762816d, 4864600d)));
return default(Val);
}
public static Val Wick_43_bite(Val self, Val n_388, Val p_389) { _ = J.Set(self, N.fuel, ref S[1445], Lib.Max(0d, (J.Gn(self, N.fuel, ref S[1443]) - (J.N(n_388) * (1d - (J.N(J.M(self, N.jobs, ref S[1444])) * 0.12d))))));
_ = J.Set(self, N.dipT, ref S[1446], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[1447], p_389), N.setY, ref S[1448], (J.Yn(p_389, ref S[1449]) + 1d)), J.O(L20, 20d, 6969992d, 4d, 0.8d, 0.7d));
_ = M_input.rumble_8(0.3d, 0.2d, 90d);
return default(Val);
}
public static Val Wick_43_roar(Val self) { Val G_390 = J.Get(self, N.G, ref S[1450]);
if ((!J.T(J.Get(self, N.nightOn, ref S[1451])) || (J.N(J.Get(self, N.flare, ref S[1453])) > 0d))) { return (Val)(false);
}
_ = J.Set(self, N.flare, ref S[1454], HOLD_T_41);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_390, N.shake, ref S[1455], 0.5d);
_ = M_input.rumble_8(0.8d, 0.6d, 250d);
Val f_391 = J.Get(self, N.fire, ref S[1456]);
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[1457], f_391), N.setY, ref S[1458], (J.Yn(f_391, ref S[1459]) + 2.4d)), J.O(L20, 110d, 16752704d, 15d, 0.9d, 1d));
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[1460], f_391), N.setY, ref S[1461], (J.Yn(f_391, ref S[1462]) + 0.6d)), J.O(L28, 70d, 16765040d, 20d, 0.6d, 0.7d, true));
_ = J.Set(self, N.roarT, ref S[1463], 0.7d);
{ Arr t102 = J.It(J.Get(J.Get(self, N.nightOn, ref S[1464]), N.left, ref S[1465])); for (int it102 = 0; it102 < t102.n; it102++) { Val g_392 = t102.a[it102];
{ if ((!J.T(J.Get(g_392, N.dead, ref S[1466])) && (Lib.Hypot((J.Xn(J.Get(g_392, N.pos, ref S[1473]), ref S[1474]) - J.Xn(f_391, ref S[1475])), (J.Zn(J.Get(g_392, N.pos, ref S[1476]), ref S[1477]) - J.Zn(f_391, ref S[1478]))) < 11.5d))) { _ = J.M(g_392, N.damage, ref S[1479], 3d, f_391, G_390, 15d, true);
}
} } }
return (Val)(true);
}
public static Val Wick_43_nightStep(Val self, Val dt_393) { Val G_394 = J.Get(self, N.G, ref S[1480]);
Val N_395 = J.Get(self, N.nightOn, ref S[1481]);
_ = J.Set(N_395, N.t, ref S[1483], J.Add(J.Get(N_395, N.t, ref S[1482]), dt_393));
Val WAVES_396 = J.A(J.A(10d, "They're coming in from the wheat field!"), J.A(14d, "There are more of them! Behind the mill!"), J.A(17d, "They're all around us!"), J.A(11d, "What on earth is that thing?"));
_ = J.Set(N_395, N.left, ref S[1487], J.M(J.Get(N_395, N.left, ref S[1484]), N.filter, ref S[1485], J.F1((_85, g_398) => (Val)(!J.T(J.Get(g_398, N.dead, ref S[1486]))))));
if ((J.T((J.NN(out Val t103, J.Get(N_395, N.queue, ref S[1488])) ? (Val)(J.Len(t103)) : default(Val))) && (J.Set(N_395, N.qT, ref S[1492], (J.N(J.Get(N_395, N.qT, ref S[1491])) - J.N(dt_393))) <= 0d))) { _ = J.Set(N_395, N.qT, ref S[1493], 0.42d);
Val q_399 = J.M(J.Get(N_395, N.queue, ref S[1494]), N.pop, ref S[1495]);
Val a_400 = J.Add(J.Get(N_395, N.dir, ref S[1496]), (Val)(((Lib.Random() - 0.5d) * ((J.N(J.Get(N_395, N.wave, ref S[1498])) > 2d) ? 6.2d : 1.7d))));
double r_401 = 40d;
bool big_402 = J.Eq(q_399, (Val)("big"));
Val g_403 = J.New((Val)Nightling_42, at_36((Val)((Lib.Cos(J.N(a_400)) * r_401)), (Val)(((Lib.Sin(J.N(a_400)) * r_401) - 4d)), default(Val)), J.Get(G_394, N.scene, ref S[1499]), self, big_402);
_ = M_levels.placeNew_13(J.Get(g_403, N.obj, ref S[1500]));
_ = J.Set(g_403, N.add, ref S[1501], true);
_ = J.M(J.Get(G_394, N.gloomlings, ref S[1502]), N.push, ref S[1503], g_403);
_ = J.M(J.Get(N_395, N.left, ref S[1504]), N.push, ref S[1505], g_403);
if (big_402) { _ = J.Set(self, N.boss, ref S[1506], g_403);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(G_394, N.shake, ref S[1507], 0.6d);
}
}
if ((((J.N(J.Get(N_395, N.t, ref S[1509])) > 0d) && !J.T(J.Len(J.Get(N_395, N.left, ref S[1510])))) && !J.T((J.NN(out Val t104, J.Get(N_395, N.queue, ref S[1511])) ? (Val)(J.Len(t104)) : default(Val))))) { if (J.Eq(J.Get(N_395, N.wave, ref S[1512]), (Val)(J.Len(WAVES_396)))) { return J.M(self, N.dawn, ref S[1513]);
}
if (!J.T(J.Get(N_395, N.rest, ref S[1514]))) { _ = J.Set(N_395, N.rest, ref S[1516], (J.T(J.Get(N_395, N.wave, ref S[1515])) ? 3.4d : 0.01d));
if (J.T(J.Get(N_395, N.wave, ref S[1517]))) { _ = J.Set(self, N.fuel, ref S[1519], Lib.Min(100d, (J.Gn(self, N.fuel, ref S[1518]) + 24d)));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = J.M(self, N.call, ref S[1520], "tully", J.At(J.A("We need more wood! Here, burn my chair!", "Take my shelf! I never liked that shelf.", "Take the whole shop counter! Just keep it burning!"), (J.N(J.Get(N_395, N.wave, ref S[1521])) - 1d)), 3.4d);
}
} else if ((J.Set(N_395, N.rest, ref S[1525], (J.N(J.Get(N_395, N.rest, ref S[1524])) - J.N(dt_393))) <= 0d)) { _ = J.Set(N_395, N.rest, ref S[1526], 0d);
Val t105 = J.At(WAVES_396, (J.N(J.Set(N_395, N.wave, ref S[1528], J.N(J.Get(N_395, N.wave, ref S[1527])) + 1d)) - 1d));
Val n_404 = J.At(t105, 0d);
Val l_405 = J.At(t105, 1d);
_ = J.Set(N_395, N.queue, ref S[1530], J.M(Lib.Array(n_404), N.fill, ref S[1529], "s"));
if (J.Eq(J.Get(N_395, N.wave, ref S[1531]), (Val)(J.Len(WAVES_396)))) { _ = J.M(J.Get(N_395, N.queue, ref S[1532]), N.splice, ref S[1533], 2d, 0d, "big");
}
_ = J.Set(N_395, N.qT, ref S[1534], 0d);
_ = J.Set(N_395, N.dir, ref S[1536], J.At(J.A(2.4d, 4d, 0d, 5.2d), (J.N(J.Get(N_395, N.wave, ref S[1535])) - 1d)));
_ = J.M(self, N.call, ref S[1537], (J.Eq(J.Get(N_395, N.wave, ref S[1538]), (Val)(4d)) ? "fitch" : "agnes"), l_405, 3.5d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(J.Get(G_394, N.ui, ref S[1539]), N.objective, ref S[1540], string.Concat("The dark comes &nbsp; ", J.S(J.Get(N_395, N.wave, ref S[1541])), " / ", J.S(J.Len(WAVES_396))), 4d);
}

}
{ Arr t106 = (kept339 ??= J.It(J.A("agnes", "tully", "fitch", "gus", "dot"))); for (int it106 = 0; it106 < t106.n; it106++) { Val id_406 = t106.a[it106];
{ Val A_407 = J.GetK(J.Get(self, N.a, ref S[1542]), id_406);
Val b_408 = Val.Null;
double bd_409 = 17d;
{ Arr t107 = J.It(J.Get(N_395, N.left, ref S[1543])); for (int it107 = 0; it107 < t107.n; it107++) { Val g_410 = t107.a[it107];
{ double d_411 = Lib.Hypot((J.Xn(J.Get(g_410, N.pos, ref S[1544]), ref S[1545]) - J.Xn(J.Get(A_407, N.pos, ref S[1546]), ref S[1547])), (J.Zn(J.Get(g_410, N.pos, ref S[1548]), ref S[1549]) - J.Zn(J.Get(A_407, N.pos, ref S[1550]), ref S[1551])));
if ((d_411 < bd_409)) { _ = (bd_409 = d_411);
_ = (b_408 = g_410);
}
} } }
if (J.T(b_408)) { _ = J.Set(A_407, N.yaw, ref S[1560], Lib.Atan2((J.Xn(J.Get(b_408, N.pos, ref S[1552]), ref S[1553]) - J.Xn(J.Get(A_407, N.pos, ref S[1554]), ref S[1555])), (J.Zn(J.Get(b_408, N.pos, ref S[1556]), ref S[1557]) - J.Zn(J.Get(A_407, N.pos, ref S[1558]), ref S[1559]))));
if ((J.Set(A_407, N.throwT, ref S[1564], (J.Gn(A_407, N.throwT, ref S[1563]) - J.N(dt_393))) <= 0d)) { _ = J.Set(A_407, N.throwT, ref S[1565], (3.8d + (Lib.Random() * 2d)));
_ = J.M(A_407, N.play, ref S[1566], "Throw", true, 1.4d);
_ = J.M(self, N.turnip, ref S[1567], J.Get(A_407, N.pos, ref S[1568]), b_408);
}
}
} } }
if ((J.Gn(self, N.fuel, ref S[1570]) <= 0d)) { _ = J.M(self, N.endNight, ref S[1571]);
{ Arr t108 = J.It(J.Get(N_395, N.left, ref S[1572])); for (int it108 = 0; it108 < t108.n; it108++) { Val g_412 = t108.a[it108];
{ _ = J.M(g_412, N.die, ref S[1573], G_394, false);
} } }
_ = J.Set(J.Get(self, N.fireLamp, ref S[1575]), N.lit, ref S[1576], false);
_ = M_audio.sfx_20((Val)("fall"), default(Val));
_ = J.M(self, N.call, ref S[1577], "agnes", "Don't worry, we've got plenty more chairs. Catch your breath, then ring the bell and we'll try again.", 6d);
return default(Val);
}
Val pl_397 = J.Get(G_394, N.player, ref S[1578]);
if (((Lib.Hypot((J.Xn(J.Get(pl_397, N.pos, ref S[1587]), ref S[1588]) - J.Xn(J.Get(self, N.fire, ref S[1589]), ref S[1590])), (J.Zn(J.Get(pl_397, N.pos, ref S[1591]), ref S[1592]) - J.Zn(J.Get(self, N.fire, ref S[1593]), ref S[1594]))) > 85d) || !J.Eq(J.Get(G_394, N.level, ref S[1595]), (Val)("wick")))) { _ = J.M(self, N.endNight, ref S[1596]);
{ Arr t110 = J.It(J.Get(N_395, N.left, ref S[1597])); for (int it110 = 0; it110 < t110.n; it110++) { Val g_413 = t110.a[it110];
{ _ = J.M(g_413, N.die, ref S[1598], G_394, false);
} } }
_ = J.Set(J.Get(self, N.fireLamp, ref S[1600]), N.lit, ref S[1601], false);
}
return default(Val);
}
public static Val Wick_43_turnip(Val self, Val from_414, Val foe_415) { Val s_416 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_416, N.add, ref S[1602], M_beasts.egg_8(0.2d, 0.18d, 0.2d, Val.Null, 10d, default(Val)), 15259880d);
_ = J.M(s_416, N.add, ref S[1603], M_beasts.blade_12((Val)(0.3d), 0.1d, 0.2d, 0.35d), 8036426d, J.A(0d, 0.1d, 0d));
_ = J.M(J.Get(self, N.tur, ref S[1604]), N.push, ref S[1605], J.O(L29, J.M(s_416, N.mesh, ref S[1606], J.Get(self, N.clay, ref S[1607]), J.Get(self, N.props, ref S[1608])), J.M(J.M(from_414, N.clone, ref S[1609]), N.setY, ref S[1610], (J.Yn(from_414, ref S[1611]) + 1.6d)), foe_415, 0d));
return default(Val);
}
public static Val Wick_43_endNight(Val self) { _ = J.Set(self, N.nightOn, ref S[1612], Val.Null);
_ = J.Set(self, N.boss, ref S[1613], Val.Null);
{ Arr t112 = J.It(J.Get(self, N.homes, ref S[1614])); for (int it112 = 0; it112 < t112.n; it112++) { Val h_417 = t112.a[it112];
{ _ = J.Set(h_417, N.dim, ref S[1615], false);
} } }
_ = Lib.Object_assign(J.Get(M_levels.LOOK_15, N.wick, ref S[1616]), J.Get(self, N.day, ref S[1617]));
{ Arr t113 = J.Walk(J.Get(self, N.a, ref S[1618])); for (int it113 = 0; it113 < t113.n; it113++) { string id_418 = J.S(t113.a[it113]);
{ _ = J.M(J.GetK(J.Get(self, N.a, ref S[1619]), id_418), N.stand, ref S[1620], J.GetK(J.Get(self, N.spot, ref S[1621]), id_418));
} } }
return default(Val);
}
public static Val Wick_43_dawn(Val self) { Val G_419 = J.Get(self, N.G, ref S[1622]);
_ = J.M(self, N.endNight, ref S[1623]);
_ = J.Set(J.Get(self, N.S, ref S[1625]), N.night, ref S[1626], 1d);
_ = J.Set(self, N.fuel, ref S[1627], 100d);
_ = J.Set(J.Get(self, N.fireLamp, ref S[1629]), N.lit, ref S[1630], true);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(self, N.festoon, ref S[1631]);
{ Arr t116 = J.It(J.Get(self, N.homes, ref S[1632])); for (int it116 = 0; it116 < t116.n; it116++) { Val h_420 = t116.a[it116];
{ _ = M_fx.burst_22(J.Get(h_420, N.top, ref S[1633]), J.O(L19, 50d, 16765040d, 10d, 1.4d, 0.6d, 8d));
} } }
{ Arr t117 = J.Walk(J.Get(self, N.a, ref S[1634])); for (int it117 = 0; it117 < t117.n; it117++) { string id_421 = J.S(t117.a[it117]);
{ _ = J.M(J.GetK(J.Get(self, N.a, ref S[1635]), id_421), N.play, ref S[1636], "Cheer", true);
} } }
_ = J.M(G_419, N.save, ref S[1637]);
_ = J.Set(self, N.dawnT, ref S[1638], 3.4d);
return default(Val);
}
public static Val Wick_43_gift(Val self) { Val G_422 = default(Val);
G_422 = J.Get(self, N.G, ref S[1639]);
_ = J.M(J.Get(G_422, N.story, ref S[1640]), N.scene, ref S[1641], J.A(J.A("fitch", "Did we win? I hit eleven of them! Eleven!"), J.A("agnes", "We've got something for you. It's been in the cellar the whole time, under the turnips.", "We were told we'd be better off if nothing was lit. It sounded so reasonable. So we put it where we couldn't see it, and then we never said a word about it.", "You take it. It'll do more good with you."), J.A("ember", "It smells like turnip."), J.A("agnes", "Are you going far? Only, my daughter's out there. Juniper. She took a hot coal in a lantern and went off to help people.", "She slipped out one night. I didn't hear her go.", "She's tall, and she's loud, and she hasn't got her coat. Would you look out for her?")), J.F0((_90) => { _ = J.M(J.Get(G_422, N.ui, ref S[1642]), N.banner, ref S[1643], "the long night is over", "Highwick", "Nobody wants to go to bed");
_ = J.Set(J.Get(self, N.S, ref S[1645]), N.gift, ref S[1646], 1d);
_ = J.M(self, N.win, ref S[1647], "night", at_36((Val)((-3d)), (Val)(8d), default(Val)));
_ = Lib.setTimeout(J.F0((_91) => { if (J.Eq(J.Get(G_422, N.level, ref S[1648]), (Val)("wick"))) { _ = J.M(J.Get(G_422, N.ui, ref S[1649]), N.call, ref S[1650], "Ember", "Why did Agnes say that last part to her shoes?", 5d);
}
return default(Val);
}), 14000d);
return default(Val);
}));
return default(Val);
}
public static Val Wick_43_festoon(Val self, Val quiet_423) { Val s_424 = default(Val);
if (J.T(J.Get(self, N.fest, ref S[1651]))) { return default(Val);
}
_ = J.Set(self, N.fest, ref S[1652], J.A());
s_424 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(J.Get(self, N.homes, ref S[1653]), N.forEach, ref S[1654], J.F2((_93, h_426, i_427) => { Val a_429 = default(Val);
Val b_430 = default(Val);
Val n_428 = J.At(J.Get(self, N.homes, ref S[1655]), (J.N(J.Add(i_427, (Val)(1d))) % 6d));
a_429 = J.M(h_426, N.w, ref S[1656], 0d, (M_cottage.RIDGE_13 + 0.4d), 0d);
b_430 = J.M(n_428, N.w, ref S[1657], 0d, (M_cottage.RIDGE_13 + 0.4d), 0d);
Val pt_431 = J.F1((_94, k_432) => J.A((J.Xn(a_429, ref S[1658]) + ((J.Xn(b_430, ref S[1659]) - J.Xn(a_429, ref S[1660])) * J.N(k_432))), ((J.Yn(a_429, ref S[1661]) + ((J.Yn(b_430, ref S[1662]) - J.Yn(a_429, ref S[1663])) * J.N(k_432))) - (Lib.Sin((J.N(k_432) * Math.PI)) * 1.9d)), (J.Zn(a_429, ref S[1664]) + ((J.Zn(b_430, ref S[1665]) - J.Zn(a_429, ref S[1666])) * J.N(k_432)))));
_ = J.M(s_424, N.add, ref S[1667], M_beasts.tube_10(J.M(J.A(0d, 0.25d, 0.5d, 0.75d, 1d), N.map, ref S[1668], pt_431), J.A(0.03d, 0.03d, 0.03d), 5d, 24d, default(Val)), 4864564d);
{ double k_433 = 1d;
for (; (k_433 < 8d); k_433++) { { Val q_434 = J.C(pt_431, (k_433 / 8d));
Val g_435 = M_fx.glowSprite_24(J.At(J.A(16760928d, 16747098d, 16769184d), (k_433 % 3d)), 1.5d, 0.95d);
_ = J.M(J.Get(g_435, N.position, ref S[1669]), N.set, ref S[1670], J.At(q_434, 0d), (J.N(J.At(q_434, 1d)) - 0.3d), J.At(q_434, 2d));
_ = J.M(J.Get(self, N.props, ref S[1671]), N.add, ref S[1672], g_435);
_ = J.M(J.Get(self, N.fest, ref S[1673]), N.push, ref S[1674], g_435);
} } }
return default(Val);
}));
Val m_425 = J.M(s_424, N.mesh, ref S[1675], J.Get(self, N.clay, ref S[1676]), J.Get(self, N.props, ref S[1677]));
_ = J.Set(m_425, N.castShadow, ref S[1678], false);
if (!J.T(quiet_423)) { _ = M_levels.placeNew_13(m_425);
}
return default(Val);
}
public static Val Wick_43_fires(Val self) { return J.M(J.M(J.Get(self, N.homes, ref S[1679]), N.filter, ref S[1680], J.F1((_96, h_436) => (J.T(out Val t119, J.Get(J.Get(h_436, N.lamp, ref S[1681]), N.lit, ref S[1682])) ? (Val)(!J.T(J.Get(h_436, N.dim, ref S[1683]))) : t119))), N.map, ref S[1684], J.F1((_97, h_437) => J.Get(h_437, N.top, ref S[1685])));
}
public static Val Wick_43_smash(Val self, Val p_438, Val r_439) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1686]), N.level, ref S[1687]), (Val)("wick"))) { return default(Val);
}
{ double i_440 = 0d;
for (; (i_440 < J.Len(J.Get(self, N.pump, ref S[1689]))); i_440++) { { Val q_441 = J.At(J.Get(self, N.pump, ref S[1690]), i_440);
if (((J.T(J.Get(q_441, N.on, ref S[1691])) && (Lib.Hypot((J.Xn(J.Get(q_441, N.p, ref S[1699]), ref S[1700]) - J.Xn(p_438, ref S[1701])), (J.Zn(J.Get(q_441, N.p, ref S[1702]), ref S[1703]) - J.Zn(p_438, ref S[1704]))) < J.N(J.Add(r_439, (Val)((0.5d * J.N(J.Get(q_441, N.k, ref S[1705])))))))) && (Math.Abs((J.Yn(J.Get(q_441, N.p, ref S[1709]), ref S[1710]) - J.Yn(p_438, ref S[1711]))) < 2d))) { _ = J.M(self, N.squash, ref S[1712], i_440);
}
} } }
return default(Val);
}
public static Val Wick_43_squash(Val self, Val i_442) { Val G_443 = J.Get(self, N.G, ref S[1713]);
Val q_444 = J.GetK(J.Get(self, N.pump, ref S[1714]), i_442);
_ = J.Set(q_444, N.on, ref S[1715], false);
_ = J.Set(q_444, N.t, ref S[1716], 0d);
_ = J.M(self, N.drawPump, ref S[1717], i_442);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_audio.sfx_20((Val)("slip"), default(Val));
_ = M_input.rumble_8(0.3d, 0.3d, 60d);
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[1718], J.Get(q_444, N.p, ref S[1719])), N.setY, ref S[1720], (J.Yn(J.Get(q_444, N.p, ref S[1721]), ref S[1722]) + 0.6d)), J.O(L19, 34d, 16747050d, 8d, 0.7d, 0.5d, 3d));
_ = M_fx.burst_22(v_32, J.O(L19, 12d, 16773296d, 6d, 0.8d, 0.25d, 4d));
_ = J.Set(self, N.squashed, ref S[1724], ((J.T(out double t120, J.Gn(self, N.squashed, ref S[1723])) ? t120 : 0d) + 1d));
{ double k_445 = 0d;
for (; (k_445 < 2d); k_445++) { { _ = J.M(J.Get(G_443, N.motes, ref S[1725]), N.add, ref S[1726], J.M(v2_33, N.set, ref S[1727], ((J.Xn(J.Get(q_444, N.p, ref S[1728]), ref S[1729]) + Lib.Random()) - 0.5d), (J.Yn(J.Get(q_444, N.p, ref S[1730]), ref S[1731]) + 1.2d), ((J.Zn(J.Get(q_444, N.p, ref S[1732]), ref S[1733]) + Lib.Random()) - 0.5d)), false);
} } }
if ((J.Gn(self, N.squashed, ref S[1734]) == 8d)) { _ = J.M(self, N.call, ref S[1735], "dot", "Those were the prize pumpkins! You threw all of the prize pumpkins!", 5d);
}
return default(Val);
}
public static Val Wick_43_hitPump(Val self, Val pos_446, Val r_447) { bool hit_448 = default(bool);
hit_448 = false;
if (J.Eq(J.Get(J.Get(self, N.G, ref S[1736]), N.level, ref S[1737]), (Val)("wick"))) { _ = J.M(J.Get(self, N.pump, ref S[1738]), N.forEach, ref S[1739], J.F2((_101, q_449, i_450) => { if ((J.T(J.Get(q_449, N.on, ref S[1740])) && (Lib.Hypot((J.Xn(J.Get(q_449, N.p, ref S[1751]), ref S[1752]) - J.Xn(pos_446, ref S[1753])), ((J.Yn(J.Get(q_449, N.p, ref S[1754]), ref S[1755]) + 0.5d) - J.Yn(pos_446, ref S[1756])), (J.Zn(J.Get(q_449, N.p, ref S[1757]), ref S[1758]) - J.Zn(pos_446, ref S[1759]))) < J.N(J.Add(r_447, (Val)((0.55d * J.N(J.Get(q_449, N.k, ref S[1760]))))))))) { _ = J.M(self, N.squash, ref S[1761], i_450);
_ = (hit_448 = true);
}
return default(Val);
}));
}
return (Val)(hit_448);
}
public static Val Wick_43_fireAt(Val self, Val pos_451, Val r_452) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1762]), N.level, ref S[1763]), (Val)("wick"))) { return (Val)(false);
}
{ Arr t121 = J.It(J.Get(self, N.homes, ref S[1764])); for (int it121 = 0; it121 < t121.n; it121++) { Val h_454 = t121.a[it121];
{ if ((!J.T(J.Get(J.Get(h_454, N.lamp, ref S[1765]), N.lit, ref S[1766])) && (J.N(J.M(J.Get(h_454, N.top, ref S[1769]), N.distanceTo, ref S[1770], pos_451)) < J.N(J.Add(r_452, (Val)(1.5d)))))) { _ = J.M(self, N.light, ref S[1771], h_454);
return (Val)(true);
}
} } }
Val f_453 = J.Get(self, N.fire, ref S[1772]);
if (((J.T(J.Get(self, N.nightOn, ref S[1773])) && (Lib.Hypot((J.Xn(f_453, ref S[1778]) - J.Xn(pos_451, ref S[1779])), (J.Zn(f_453, ref S[1780]) - J.Zn(pos_451, ref S[1781]))) < J.N(J.Add(r_452, (Val)(2d))))) && (J.Yn(pos_451, ref S[1784]) < (J.Yn(f_453, ref S[1785]) + 4.5d)))) { _ = J.M(self, N.roar, ref S[1786]);
return (Val)(true);
}
return J.M(self, N.hitPump, ref S[1787], pos_451, r_452);
}
public static Val Wick_43_waterAt(Val self, Val pos_455, Val r_456) { return J.M(self, N.hitPump, ref S[1788], pos_455, (J.N(r_456) * 0.6d));
}
public static Val Wick_43_solidHit(Val self) { return (Val)(false);
}
public static Val Wick_43_targets(Val self, Val consider_457, Val fire_458) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1789]), N.level, ref S[1790]), (Val)("wick"))) { return default(Val);
}
if (J.T(fire_458)) { { Arr t122 = J.It(J.Get(self, N.homes, ref S[1791])); for (int it122 = 0; it122 < t122.n; it122++) { Val h_459 = t122.a[it122];
{ if (!J.T(J.Get(J.Get(h_459, N.lamp, ref S[1792]), N.lit, ref S[1793]))) { _ = J.C(consider_457, J.Get(h_459, N.top, ref S[1794]), 0.3d);
}
} } }
if ((J.T(J.Get(self, N.nightOn, ref S[1795])) && (J.N(J.Get(self, N.flare, ref S[1797])) <= 0d))) { _ = J.C(consider_457, J.M(J.M(J.M(v_32, N.copy, ref S[1798], J.Get(self, N.fire, ref S[1799])), N.setY, ref S[1800], (J.Yn(J.Get(self, N.fire, ref S[1801]), ref S[1802]) + 1.8d)), N.clone, ref S[1803]), 0.12d);
}
}
return default(Val);
}
public static Val Wick_43_gust(Val self, Val pl_460, Val f_461) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1804]), N.level, ref S[1805]), (Val)("wick"))) { return default(Val);
}
double dx_462 = (J.Xn(J.Get(self, N.hub, ref S[1806]), ref S[1807]) - J.Xn(J.Get(pl_460, N.pos, ref S[1808]), ref S[1809]));
double dz_463 = (J.Zn(J.Get(self, N.hub, ref S[1810]), ref S[1811]) - J.Zn(J.Get(pl_460, N.pos, ref S[1812]), ref S[1813]));
double d_464 = Lib.Hypot(dx_462, dz_463);
if (((d_464 < 24d) && ((((dx_462 * J.Xn(f_461, ref S[1816])) + (dz_463 * J.Zn(f_461, ref S[1817]))) / (J.T(out double t124, d_464) ? t124 : 1d)) > 0.35d))) { _ = J.Set(self, N.spin, ref S[1819], Lib.Min(7d, J.N(J.Add(J.Get(self, N.spin, ref S[1818]), (Val)(3.6d)))));
_ = J.Set(self, N.grindT, ref S[1820], 9d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
}
{ double i_465 = 0d;
for (; (i_465 < J.Len(J.Get(self, N.pump, ref S[1822]))); i_465++) { { Val q_466 = J.At(J.Get(self, N.pump, ref S[1823]), i_465);
double x_467 = (J.Xn(J.Get(q_466, N.p, ref S[1824]), ref S[1825]) - J.Xn(J.Get(pl_460, N.pos, ref S[1826]), ref S[1827]));
double z_468 = (J.Zn(J.Get(q_466, N.p, ref S[1828]), ref S[1829]) - J.Zn(J.Get(pl_460, N.pos, ref S[1830]), ref S[1831]));
double e_469 = Lib.Hypot(x_467, z_468);
if (((J.T(J.Get(q_466, N.on, ref S[1832])) && (e_469 < 8d)) && ((((x_467 * J.Xn(f_461, ref S[1835])) + (z_468 * J.Zn(f_461, ref S[1836]))) / (J.T(out double t126, e_469) ? t126 : 1d)) > 0.7d))) { _ = J.M(self, N.squash, ref S[1837], i_465);
}
} } }
return default(Val);
}
public static Val Wick_43_pound(Val self, Val p_470, Val r_471) { _ = J.M(self, N.smash, ref S[1838], p_470, r_471);
return default(Val);
}
public static Val Wick_43_goals(Val self, Val level_472) { if (!J.Eq(level_472, (Val)("wick"))) { return Val.Null;
}
Val S_473 = J.Get(self, N.S, ref S[1839]);
Val G_474 = J.Get(self, N.G, ref S[1840]);
Val rows_475 = J.A();
Val n_476 = J.M(J.Get(S_473, N.chim, ref S[1841]), N.reduce, ref S[1842], J.F2((_109, a_477, c_478) => J.Add(a_477, c_478)), 0d);
if (!J.T(J.Get(S_473, N.open, ref S[1843]))) { _ = J.M(rows_475, N.push, ref S[1844], J.O(L30, "chim", "Light the chimneys", n_476, 6d));
}
{ Arr t127 = J.It(J.M(J.Get(G_474, N.missions, ref S[1845]), N.rows, ref S[1846], "wick")); for (int it127 = 0; it127 < t127.n; it127++) { Val r_479 = t127.a[it127];
{ if ((J.T(J.Get(S_473, N.open, ref S[1847])) || !J.T(J.M(Lib.Regex("door", ""), N.test, ref S[1848], J.Get(r_479, N.t, ref S[1849]))))) { _ = J.M(rows_475, N.push, ref S[1850], r_479);
}
} } }
if (J.T(J.Get(self, N.cargo, ref S[1851]))) { _ = J.M(rows_475, N.push, ref S[1852], J.O(L30, "flour", "Flour aboard", J.Get(self, N.cargo, ref S[1853]), 3d));
}
return J.O(L31, "Highwick", rows_475);
}
public static Val Wick_43_next(Val self) { Val S_480 = J.Get(self, N.S, ref S[1854]);
Val G_481 = J.Get(self, N.G, ref S[1855]);
if (!J.T(J.Get(S_480, N.open, ref S[1856]))) { Val p_482 = default(Val);
p_482 = J.Get(J.Get(G_481, N.player, ref S[1857]), N.pos, ref S[1858]);
Val h_483 = J.At(J.M(J.M(J.Get(self, N.homes, ref S[1859]), N.filter, ref S[1860], J.F1((_111, q_484) => (Val)(!J.T(J.Get(J.Get(q_484, N.lamp, ref S[1861]), N.lit, ref S[1862]))))), N.sort, ref S[1863], J.F2((_112, a_485, b_486) => (Val)((J.N(J.M(J.Get(a_485, N.p, ref S[1864]), N.distanceTo, ref S[1865], p_482)) - J.N(J.M(J.Get(b_486, N.p, ref S[1866]), N.distanceTo, ref S[1867], p_482)))))), 0d);
return J.O(L32, "Light Highwick's chimneys", (J.NN(out Val t128, h_483) ? J.Get(t128, N.p, ref S[1868]) : default(Val)), "wick");
}
if (J.T(J.Get(self, N.seekAt, ref S[1869]))) { return J.O(L32, "Find Fitch", Val.Null, "wick");
}
if (J.Eq(J.Get(self, N.cargo, ref S[1870]), (Val)(3d))) { return J.O(L32, "Fly the flour to the bakery on the bluff", J.Get(J.At(J.Get(J.Get(self, N.balloon, ref S[1871]), N.moor, ref S[1872]), 3d), N.pos, ref S[1873]), "wick");
}
if (!J.T(J.Get(S_480, N.night, ref S[1874]))) { return J.O(L32, "Ring the bell when you're ready", J.Get(self, N.bellAt, ref S[1875]), "wick");
}
return Val.Null;
}
public static Val Wick_43_update(Val self, Val dt_487) { Val pl_490 = default(Val);
Val G_488 = J.Get(self, N.G, ref S[1876]);
Val S_489 = J.Get(self, N.S, ref S[1877]);
pl_490 = J.Get(G_488, N.player, ref S[1878]);
bool here_491 = J.Eq(J.Get(G_488, N.level, ref S[1879]), (Val)("wick"));
_ = J.Set(self, N.t, ref S[1881], J.Add(J.Get(self, N.t, ref S[1880]), dt_487));
_ = J.M(J.Get(self, N.balloon, ref S[1882]), N.update, ref S[1883], dt_487);
if ((((((((((!here_491 && !J.T(J.Get(J.Get(self, N.pig, ref S[1884]), N.on, ref S[1885]))) && J.T(J.Get(S_489, N.derby, ref S[1886]))) && J.T(J.M(J.A("main", "home", "mist", "gale", "dusk"), N.includes, ref S[1887], J.Get(G_488, N.level, ref S[1888])))) && J.T(J.Get(pl_490, N.grounded, ref S[1889]))) && !J.T(J.Get(pl_490, N.standingOn, ref S[1890]))) && !J.T(J.Get(G_488, N.cut, ref S[1891]))) && !J.T(J.Get(G_488, N.ferry, ref S[1892]))) && !J.Eq(J.Get(J.Get(self, N.pig, ref S[1893]), N.lv, ref S[1894]), J.Get(G_488, N.level, ref S[1895]))) && (J.Yn(J.Get(pl_490, N.pos, ref S[1898]), ref S[1899]) > (-5d)))) { { double k_495 = 0d;
for (; (k_495 < 8d); k_495++) { { double a_496 = ((J.Gn(pl_490, N.yaw, ref S[1900]) + Math.PI) + (k_495 * 0.8d));
double x_497 = (J.Xn(J.Get(pl_490, N.pos, ref S[1901]), ref S[1902]) + (Lib.Sin(a_496) * 7d));
double z_498 = (J.Zn(J.Get(pl_490, N.pos, ref S[1903]), ref S[1904]) + (Lib.Cos(a_496) * 7d));
double y_499 = M_world.groundAt_145(x_497, z_498, (J.Yn(J.Get(pl_490, N.pos, ref S[1905]), ref S[1906]) + 3d));
if ((y_499 < (J.Yn(J.Get(pl_490, N.pos, ref S[1909]), ref S[1910]) - 3d))) { continue;
}
Val P_500 = J.Get(self, N.pig, ref S[1911]);
_ = J.M(J.Get(P_500, N.pos, ref S[1912]), N.set, ref S[1913], x_497, y_499, z_498);
_ = J.M(J.Get(P_500, N.home, ref S[1914]), N.copy, ref S[1915], J.Get(P_500, N.pos, ref S[1916]));
_ = J.Set(P_500, N.lv, ref S[1918], J.Get(G_488, N.level, ref S[1917]));
_ = J.Set(J.Get(J.Get(J.Get(P_500, N.shape, ref S[1923]), N.g, ref S[1924]), N.userData, ref S[1925]), N.level, ref S[1926], J.Get(G_488, N.level, ref S[1922]));
_ = J.M(J.Get(J.Get(P_500, N.shape, ref S[1927]), N.g, ref S[1928]), N.traverse, ref S[1929], J.F1((_114, o_501) => { _ = J.Delete(J.Get(o_501, N.userData, ref S[1930]), "lvSeen");
return default(Val);
}));
_ = M_levels.placeNew_13(J.Get(J.Get(P_500, N.shape, ref S[1931]), N.g, ref S[1932]));
_ = J.M(P_500, N.hop, ref S[1933], 10d);
_ = J.M(P_500, N.squeal, ref S[1934]);
_ = M_fx.burst_22(J.Get(P_500, N.pos, ref S[1935]), J.O(L20, 26d, 16765120d, 5d, 0.6d, 0.5d));
break;
} } }
}
if (((here_491 && !J.Eq(J.Get(J.Get(self, N.pig, ref S[1936]), N.lv, ref S[1937]), (Val)("wick"))) && !J.T(J.Get(J.Get(self, N.pig, ref S[1938]), N.on, ref S[1939])))) { _ = J.Set(J.Get(self, N.pig, ref S[1941]), N.lv, ref S[1942], "wick");
_ = J.M(J.Get(J.Get(self, N.pig, ref S[1943]), N.pos, ref S[1944]), N.copy, ref S[1945], at_36(J.X(J.Get(M_world.WICK_117, N.sty, ref S[1946]), ref S[1947]), J.Z(J.Get(M_world.WICK_117, N.sty, ref S[1948]), ref S[1949]), default(Val)));
_ = J.M(J.Get(J.Get(self, N.pig, ref S[1950]), N.home, ref S[1951]), N.copy, ref S[1952], J.Get(J.Get(self, N.pig, ref S[1953]), N.pos, ref S[1954]));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.pig, ref S[1959]), N.shape, ref S[1960]), N.g, ref S[1961]), N.userData, ref S[1962]), N.level, ref S[1963], "wick");
_ = M_levels.placeNew_13(J.Get(J.Get(J.Get(self, N.pig, ref S[1964]), N.shape, ref S[1965]), N.g, ref S[1966]));
}
if (((J.T(J.Get(J.Get(self, N.pig, ref S[1967]), N.on, ref S[1968])) && !J.Eq(J.Get(G_488, N.level, ref S[1969]), J.Get(J.Get(self, N.pig, ref S[1970]), N.lv, ref S[1971]))) && !J.T(J.M(J.Get(G_488, N.level, ref S[1972]), N.startsWith, ref S[1973], "road-")))) { _ = J.Set(J.Get(self, N.pig, ref S[1976]), N.lv, ref S[1977], J.Get(G_488, N.level, ref S[1975]));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.pig, ref S[1983]), N.shape, ref S[1984]), N.g, ref S[1985]), N.userData, ref S[1986]), N.level, ref S[1987], J.Get(G_488, N.level, ref S[1982]));
_ = M_levels.placeNew_13(J.Get(J.Get(J.Get(self, N.pig, ref S[1988]), N.shape, ref S[1989]), N.g, ref S[1990]));
}
if (J.Eq(J.Get(J.Get(self, N.pig, ref S[1991]), N.lv, ref S[1992]), J.Get(G_488, N.level, ref S[1993]))) { _ = J.M(J.Get(self, N.pig, ref S[1994]), N.update, ref S[1995], dt_487);
}
if (((((((J.Eq(J.Get(G_488, N.level, ref S[1996]), (Val)("main")) && J.T(J.Get(J.Get(G_488, N.state, ref S[1997]), N.heart, ref S[1998]))) && !J.T(J.Get(S_489, N.met, ref S[1999]))) && (Lib.Hypot((J.Xn(J.Get(J.Get(self, N.balloon, ref S[2010]), N.pos, ref S[2011]), ref S[2012]) - J.Xn(J.Get(pl_490, N.pos, ref S[2013]), ref S[2014])), (J.Zn(J.Get(J.Get(self, N.balloon, ref S[2015]), N.pos, ref S[2016]), ref S[2017]) - J.Zn(J.Get(pl_490, N.pos, ref S[2018]), ref S[2019]))) < 24d)) && !J.T(J.Get(G_488, N.cut, ref S[2020]))) && !J.T(J.Get(G_488, N.celeb, ref S[2021]))) && !J.T(J.M(J.Get(G_488, N.ui, ref S[2022]), N.dialogueActive, ref S[2023])))) { _ = J.M(self, N.once, ref S[2024], "found", "Bram", "That's Juniper's balloon. She came in it from Highwick, and left it here. They'll be wanting it back.", 6d);
}
if ((!here_491 && !J.Eq(J.Get(G_488, N.level, ref S[2025]), (Val)("road-wick")))) { return default(Val);
}
if ((!J.T(J.Get(S_489, N.met, ref S[2026])) && here_491)) { _ = J.Set(S_489, N.met, ref S[2027], 1d);
_ = J.M(G_488, N.save, ref S[2028]);
}
if ((J.T(J.Get(J.Get(self, N.heart, ref S[2029]), N.awake, ref S[2030])) && (J.N(J.Get(J.Get(self, N.heart, ref S[2033]), N.wave, ref S[2034])) < 128d))) { _ = J.Set(J.Get(self, N.heart, ref S[2038]), N.wave, ref S[2039], Lib.Min(128d, J.N(J.Add(J.Get(J.Get(self, N.heart, ref S[2036]), N.wave, ref S[2037]), (Val)((J.N(dt_487) * 26d))))));
}
if (((J.Gn(self, N.openT, ref S[2041]) > 0d) && (J.Set(self, N.openT, ref S[2045], (J.Gn(self, N.openT, ref S[2044]) - J.N(dt_487))) <= 0d))) { if (((!J.T(J.Get(pl_490, N.grounded, ref S[2046])) || J.T(J.Get(G_488, N.hang, ref S[2047]))) || J.T((J.NN(out Val t135, J.Get(G_488, N.ray, ref S[2048])) ? J.Get(t135, N.riding, ref S[2049]) : default(Val))))) { _ = J.Set(self, N.openT, ref S[2050], 0.1d);
} else { _ = J.M(self, N.open, ref S[2051]);
}
}
if ((((((J.T(J.Get(J.Get(self, N.S, ref S[2052]), N.night, ref S[2053])) && !J.T(J.Get(J.Get(self, N.S, ref S[2054]), N.gift, ref S[2055]))) && !J.T(J.Get(self, N.nightOn, ref S[2056]))) && !(J.Gn(self, N.dawnT, ref S[2058]) > 0d)) && !J.T(J.M(J.Get(J.Get(self, N.G, ref S[2059]), N.ui, ref S[2060]), N.dialogueActive, ref S[2061]))) && !J.T(J.Get(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[2062]), N.road, ref S[2063]), N.S, ref S[2064]), N.had, ref S[2065]), N.wick, ref S[2066])))) { _ = J.Set(self, N.dawnT, ref S[2067], 2d);
}
if (((J.Gn(self, N.dawnT, ref S[2069]) > 0d) && (J.Set(self, N.dawnT, ref S[2073], (J.Gn(self, N.dawnT, ref S[2072]) - J.N(dt_487))) <= 0d))) { if ((J.T(J.Get(G_488, N.hang, ref S[2074])) || !J.T(J.Get(pl_490, N.grounded, ref S[2075])))) { _ = J.Set(self, N.dawnT, ref S[2076], 0.1d);
} else { _ = J.M(self, N.gift, ref S[2077]);
}
}
bool anyUp_492 = false;
{ Arr t136 = J.It(J.Get(self, N.homes, ref S[2078])); for (int it136 = 0; it136 < t136.n; it136++) { Val h_502 = t136.a[it136];
{ Val L_503 = J.Get(h_502, N.lamp, ref S[2079]);
Val lit_504 = (J.T(out Val t137, J.Get(L_503, N.lit, ref S[2080])) ? (Val)(!J.T(J.Get(h_502, N.dim, ref S[2081]))) : t137);
if (J.T(J.Get(L_503, N.lit, ref S[2082]))) { _ = J.Set(L_503, N.grow, ref S[2084], Lib.Min(1d, J.N(J.Add(J.Get(L_503, N.grow, ref S[2083]), (Val)((J.N(dt_487) * 0.5d))))));
}
_ = J.Set(L_503, N.r, ref S[2086], (J.T(J.Get(h_502, N.dim, ref S[2085])) ? 5d : 19d));
Val k_505 = (J.T(lit_504) ? J.Get(L_503, N.grow, ref S[2087]) : (Val)((J.T(J.Get(h_502, N.dim, ref S[2088])) ? 0.25d : 0d)));
_ = J.M(J.Get(J.Get(h_502, N.glow, ref S[2089]), N.scale, ref S[2090]), N.setScalar, ref S[2091], (0.01d + (J.N(k_505) * (2.6d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2092])) * 11d)), J.Get(h_502, N.i, ref S[2093])))) * 0.4d)))));
_ = J.M(J.Get(J.Get(h_502, N.gl, ref S[2094]), N.scale, ref S[2095]), N.setScalar, ref S[2096], (0.01d + (J.N(k_505) * 5d)));
_ = J.M(J.Get(J.Get(h_502, N.wm, ref S[2097]), N.color, ref S[2098]), N.setRGB, ref S[2099], (0.137d + (J.N(k_505) * 0.7d)), (0.133d + (J.N(k_505) * 0.24d)), (0.17d - (J.N(k_505) * 0.1d)));
if ((J.T(lit_504) && (Lib.Random() < (J.N(dt_487) * 9d)))) { _ = M_fx.spawn_19(J.Get(h_502, N.top, ref S[2100]), J.O(L33, ((Lib.Random() - 0.5d) * 0.8d), (4d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 0.8d)), J.O(L34, ((Lib.Random() < 0.4d) ? 16760944d : 15259848d), 1.8d, 0.7d));
}
double dx_506 = (J.Xn(J.Get(pl_490, N.pos, ref S[2101]), ref S[2102]) - J.Xn(J.Get(h_502, N.top, ref S[2103]), ref S[2104]));
double dz_507 = (J.Zn(J.Get(pl_490, N.pos, ref S[2105]), ref S[2106]) - J.Zn(J.Get(h_502, N.top, ref S[2107]), ref S[2108]));
double up_508 = (J.Yn(J.Get(pl_490, N.pos, ref S[2109]), ref S[2110]) - J.Yn(J.Get(h_502, N.top, ref S[2111]), ref S[2112]));
if (((((((J.T(lit_504) && !J.T(J.Get(G_488, N.hang, ref S[2113]))) && !J.T(J.Get(pl_490, N.grounded, ref S[2114]))) && (((dx_506 * dx_506) + (dz_507 * dz_507)) < 7.8d)) && (up_508 > (-3.5d))) && (up_508 < 11d)) && !J.T(J.Get(pl_490, N.pound, ref S[2115])))) { _ = J.Set(pl_490, N.lift, ref S[2117], Lib.Max(J.N(J.Get(pl_490, N.lift, ref S[2116])), (14d * Lib.Min(1d, ((12d - up_508) / 6d)))));
_ = J.Set(pl_490, N.airDodged, ref S[2118], false);
_ = J.Set(pl_490, N.airDodges, ref S[2119], 0d);
}
if (((!J.T(J.Get(L_503, N.lit, ref S[2120])) && !J.T(J.Get(S_489, N.open, ref S[2121]))) && (Lib.Hypot((J.Xn(J.Get(pl_490, N.pos, ref S[2130]), ref S[2131]) - J.Xn(J.Get(h_502, N.p, ref S[2132]), ref S[2133])), (J.Zn(J.Get(pl_490, N.pos, ref S[2134]), ref S[2135]) - J.Zn(J.Get(h_502, N.p, ref S[2136]), ref S[2137]))) < 9.5d))) { _ = J.M(self, N.once, ref S[2138], ("no" + J.S(J.Get(h_502, N.i, ref S[2139]))), J.Get(h_502, N.who, ref S[2140]), J.Get(h_502, N.no, ref S[2141]), 4.5d);
}
} } }
if (((((!J.T(J.Get(S_489, N.open, ref S[2142])) && here_491) && J.T(J.Get(pl_490, N.grounded, ref S[2143]))) && !J.T(J.Get(J.Get(self, N.said, ref S[2144]), N.come, ref S[2145]))) && (Lib.Hypot((J.Xn(J.Get(pl_490, N.pos, ref S[2154]), ref S[2155]) - J.Xn(J.Get(self, N.fire, ref S[2156]), ref S[2157])), (J.Zn(J.Get(pl_490, N.pos, ref S[2158]), ref S[2159]) - J.Zn(J.Get(self, N.fire, ref S[2160]), ref S[2161]))) < 40d))) { _ = J.Set(J.Get(self, N.said, ref S[2163]), N.come, ref S[2164], 1d);
_ = J.M(J.Get(G_488, N.ui, ref S[2165]), N.objective, ref S[2166], "Six cold chimneys", 7d);
}
Val fl_493 = J.Get(self, N.fireLamp, ref S[2167]);
if (J.T(J.Get(fl_493, N.lit, ref S[2168]))) { _ = J.Set(fl_493, N.grow, ref S[2170], Lib.Min(1d, J.N(J.Add(J.Get(fl_493, N.grow, ref S[2169]), (Val)((J.N(dt_487) * 0.6d))))));
}
_ = J.Set(self, N.flare, ref S[2172], Lib.Max(0d, (J.N(J.Get(self, N.flare, ref S[2171])) - J.N(dt_487))));
_ = J.Set(self, N.roarT, ref S[2174], Lib.Max(0d, ((J.T(out double t139, J.Gn(self, N.roarT, ref S[2173])) ? t139 : 0d) - J.N(dt_487))));
_ = J.Set(self, N.dipT, ref S[2176], Lib.Max(0d, ((J.T(out double t140, J.Gn(self, N.dipT, ref S[2175])) ? t140 : 0d) - J.N(dt_487))));
double fk_494 = (J.T(J.Get(fl_493, N.lit, ref S[2177])) ? ((((0.45d + ((J.Gn(self, N.fuel, ref S[2178]) / 100d) * 0.75d)) + (J.Gn(self, N.roarT, ref S[2179]) * 2.4d)) - (J.Gn(self, N.dipT, ref S[2180]) * 0.5d)) * J.N(J.Get(fl_493, N.grow, ref S[2181]))) : 0d);
_ = J.Set(fl_493, N.r, ref S[2183], (J.T(J.Get(self, N.nightOn, ref S[2182])) ? 1.6d : 26d));
_ = J.M(J.Get(J.Get(self, N.flame, ref S[2184]), N.scale, ref S[2185]), N.set, ref S[2186], (0.01d + ((4.4d * fk_494) * (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2187])) * 13d)) * 0.08d)))), (0.01d + ((6.4d * fk_494) * (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2188])) * 9d)) * 0.1d)))), 1d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[2189]), N.scale, ref S[2190]), N.setScalar, ref S[2191], (0.01d + (20d * fk_494)));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[2196]), N.position, ref S[2197]), N.y, ref S[2198], ((J.Yn(J.Get(self, N.fire, ref S[2194]), ref S[2195]) + 1.2d) + (1.7d * fk_494)));
if ((J.T(J.Get(fl_493, N.lit, ref S[2199])) && (Lib.Random() < ((J.N(dt_487) * 40d) * fk_494)))) { _ = M_fx.spawn_19(J.M(J.M(v_32, N.copy, ref S[2200], J.Get(self, N.fire, ref S[2201])), N.add, ref S[2202], J.M(v2_33, N.set, ref S[2203], ((Lib.Random() - 0.5d) * 2d), 1.5d, ((Lib.Random() - 0.5d) * 2d))), J.O(L33, (Lib.Random() - 0.5d), (4d + (Lib.Random() * 5d)), (Lib.Random() - 0.5d)), J.O(L34, ((Lib.Random() < 0.5d) ? 16753212d : 16769162d), 1.3d, 0.5d));
}
_ = J.Set(self, N.ringT, ref S[2205], Lib.Max(0d, (J.N(J.Get(self, N.ringT, ref S[2204])) - J.N(dt_487))));
_ = J.Set(J.Get(J.Get(self, N.bell, ref S[2210]), N.rotation, ref S[2211]), N.z, ref S[2212], ((Lib.Sin((J.N(J.Get(self, N.t, ref S[2208])) * 6d)) * J.N(J.Get(self, N.ringT, ref S[2209]))) * 0.22d));
if (((J.N(J.Get(self, N.ringT, ref S[2214])) > 0d) && (Math.Floor((J.N(J.Get(self, N.ringT, ref S[2215])) / 0.8d)) != Math.Floor((J.N(J.Add(J.Get(self, N.ringT, ref S[2216]), dt_487)) / 0.8d))))) { _ = M_audio.sfx_20((Val)("gong"), 0.6d);
}
_ = J.M(J.Get(J.Get(self, N.ovenGlow, ref S[2217]), N.scale, ref S[2218]), N.setScalar, ref S[2219], (J.T(J.Get(S_489, N.flour, ref S[2220])) ? (3.2d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2221])) * 9d)) * 0.3d)) : 0.01d));
if (J.T(J.Get(J.Get(self, N.oven, ref S[2222]), N.lit, ref S[2223]))) { _ = J.Set(J.Get(self, N.oven, ref S[2227]), N.grow, ref S[2228], Lib.Min(1d, J.N(J.Add(J.Get(J.Get(self, N.oven, ref S[2225]), N.grow, ref S[2226]), (Val)((J.N(dt_487) * 0.4d))))));
if ((Lib.Random() < (J.N(dt_487) * 8d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.oven, ref S[2229]), N.pos, ref S[2230]), J.O(L33, 0.4d, 3d, 0d), J.O(L34, 16051424d, 2.4d, 1d));
}
}
_ = J.Set(self, N.spin, ref S[2233], Lib.Max((J.T(J.Get(self, N.nightOn, ref S[2231])) ? 0d : 0.12d), (J.N(J.Get(self, N.spin, ref S[2232])) - (J.N(dt_487) * 0.6d))));
_ = J.Set(J.Tmp(out Val t144, J.Get(J.Get(self, N.sails, ref S[2234]), N.rotation, ref S[2235])), N.z, ref S[2238], (J.Zn(t144, ref S[2236]) - ((J.N(J.Get(self, N.spin, ref S[2237])) * J.N(dt_487)) * 0.6d)));
_ = J.M(self, N.grind, ref S[2239], dt_487);
_ = J.M(self, N.carry, ref S[2240], dt_487);
{ Arr t145 = J.Walk(J.Get(self, N.a, ref S[2241])); for (int it145 = 0; it145 < t145.n; it145++) { string id_509 = J.S(t145.a[it145]);
{ Val a_510 = J.GetK(J.Get(self, N.a, ref S[2242]), id_509);
if ((J.T(J.Get(J.Get(a_510, N.model, ref S[2243]), N.visible, ref S[2244])) && (Lib.Hypot((J.Xn(J.Get(a_510, N.pos, ref S[2253]), ref S[2254]) - J.Xn(J.Get(pl_490, N.pos, ref S[2255]), ref S[2256])), (J.Zn(J.Get(a_510, N.pos, ref S[2257]), ref S[2258]) - J.Zn(J.Get(pl_490, N.pos, ref S[2259]), ref S[2260]))) < 90d))) { _ = J.M(a_510, N.update, ref S[2261], dt_487, G_488);
}
} } }
if ((J.T(J.Get(self, N.seekAt, ref S[2262])) && (J.N(J.Set(J.Tmp(out Val t147, J.Get(self, N.seekAt, ref S[2266])), N.t, ref S[2268], J.Add(J.Get(t147, N.t, ref S[2267]), dt_487))) > 7d))) { _ = J.Set(J.Get(self, N.seekAt, ref S[2270]), N.t, ref S[2271], 0d);
if ((J.N(J.M(J.Get(pl_490, N.pos, ref S[2277]), N.distanceTo, ref S[2278], J.Get(J.Get(J.Get(self, N.a, ref S[2279]), N.fitch, ref S[2280]), N.pos, ref S[2281]))) < 26d)) { _ = J.M(self, N.call, ref S[2282], "fitch", J.Get(J.Get(self, N.seekAt, ref S[2283]), N.line, ref S[2284]), 4d);
}
}
if (J.T(J.Get(self, N.race, ref S[2285]))) { _ = J.M(self, N.raceStep, ref S[2286], dt_487);
}
if (J.T(J.Get(self, N.nightOn, ref S[2287]))) { _ = J.M(self, N.nightStep, ref S[2288], dt_487);
}
{ Arr t149 = J.It(J.Get(self, N.car, ref S[2289])); for (int it149 = 0; it149 < t149.n; it149++) { Val c_511 = t149.a[it149];
{ _ = J.Set(c_511, N.t, ref S[2291], Lib.Max(0d, (J.N(J.Get(c_511, N.t, ref S[2290])) - J.N(dt_487))));
_ = J.Set(J.Get(c_511, N.m, ref S[2296]), N.visible, ref S[2297], (!!J.T(J.Get(S_489, N.pig, ref S[2293])) && (J.N(J.Get(c_511, N.t, ref S[2295])) <= 0d)));
_ = J.Set(J.Tmp(out Val t152, J.Get(J.Get(c_511, N.m, ref S[2298]), N.rotation, ref S[2299])), N.y, ref S[2301], (J.Yn(t152, ref S[2300]) + (J.N(dt_487) * 2.4d)));
_ = J.Set(J.Get(J.Get(c_511, N.m, ref S[2309]), N.position, ref S[2310]), N.y, ref S[2311], ((J.Yn(J.Get(c_511, N.p, ref S[2304]), ref S[2305]) + 1.5d) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[2306])) * 3d) + J.Xn(J.Get(c_511, N.p, ref S[2307]), ref S[2308]))) * 0.15d)));
if ((((J.T(J.Get(J.Get(c_511, N.m, ref S[2312]), N.visible, ref S[2313])) && J.T(J.Get(J.Get(self, N.pig, ref S[2314]), N.on, ref S[2315]))) && J.Eq(J.Get(J.Get(self, N.pig, ref S[2316]), N.state, ref S[2317]), (Val)("tame"))) && (Lib.Hypot((J.Xn(J.Get(J.Get(self, N.pig, ref S[2328]), N.pos, ref S[2329]), ref S[2330]) - J.Xn(J.Get(c_511, N.p, ref S[2331]), ref S[2332])), (J.Zn(J.Get(J.Get(self, N.pig, ref S[2333]), N.pos, ref S[2334]), ref S[2335]) - J.Zn(J.Get(c_511, N.p, ref S[2336]), ref S[2337]))) < 2.3d))) { _ = J.Set(c_511, N.t, ref S[2338], 7d);
_ = J.Set(J.Get(self, N.pig, ref S[2340]), N.boost, ref S[2341], 1.7d);
_ = J.Set(J.Get(self, N.pig, ref S[2345]), N.sp, ref S[2346], Lib.Max(J.N(J.Get(J.Get(self, N.pig, ref S[2343]), N.sp, ref S[2344])), 22d));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(c_511, N.m, ref S[2347]), N.position, ref S[2348]), J.O(L20, 22d, 16751162d, 6d, 0.5d, 0.4d));
}
} } }
{ Arr t156 = J.It(J.Get(self, N.tur, ref S[2349])); for (int it156 = 0; it156 < t156.n; it156++) { Val q_512 = t156.a[it156];
{ _ = J.Set(q_512, N.t, ref S[2351], J.Add(J.Get(q_512, N.t, ref S[2350]), (Val)((J.N(dt_487) / 0.45d))));
_ = J.M(v_32, N.set, ref S[2352], J.X(J.Get(J.Get(q_512, N.foe, ref S[2353]), N.pos, ref S[2354]), ref S[2355]), (J.Yn(J.Get(J.Get(q_512, N.foe, ref S[2356]), N.pos, ref S[2357]), ref S[2358]) + 0.9d), J.Z(J.Get(J.Get(q_512, N.foe, ref S[2359]), N.pos, ref S[2360]), ref S[2361]));
_ = J.M(J.Get(J.Get(q_512, N.m, ref S[2362]), N.position, ref S[2363]), N.lerpVectors, ref S[2364], J.Get(q_512, N.a, ref S[2365]), v_32, Lib.Min(1d, J.N(J.Get(q_512, N.t, ref S[2366]))));
_ = J.Set(J.Tmp(out Val t157, J.Get(J.Get(q_512, N.m, ref S[2367]), N.position, ref S[2368])), N.y, ref S[2371], (J.Yn(t157, ref S[2369]) + (Lib.Sin((Lib.Min(1d, J.N(J.Get(q_512, N.t, ref S[2370]))) * Math.PI)) * 1.4d)));
_ = J.Set(J.Tmp(out Val t158, J.Get(J.Get(q_512, N.m, ref S[2372]), N.rotation, ref S[2373])), N.x, ref S[2375], (J.Xn(t158, ref S[2374]) + (J.N(dt_487) * 14d)));
if ((J.N(J.Get(q_512, N.t, ref S[2377])) >= 1d)) { _ = J.Set(q_512, N.gone, ref S[2378], true);
_ = J.M(J.Get(self, N.props, ref S[2379]), N.remove, ref S[2380], J.Get(q_512, N.m, ref S[2381]));
_ = J.M(J.Get(J.Get(q_512, N.m, ref S[2382]), N.geometry, ref S[2383]), N.dispose, ref S[2384]);
if ((!J.T(J.Get(J.Get(q_512, N.foe, ref S[2385]), N.dead, ref S[2386])) && !J.T(J.Get(J.Get(q_512, N.foe, ref S[2387]), N.air, ref S[2388])))) { _ = J.M(J.Get(q_512, N.foe, ref S[2389]), N.damage, ref S[2390], 1d, J.Get(q_512, N.a, ref S[2391]), G_488, 4d);
_ = M_fx.burst_22(v_32, J.O(L20, 8d, 16050416d, 4d, 0.4d, 0.3d));
}
}
} } }
if (J.T(J.M(J.Get(self, N.tur, ref S[2392]), N.some, ref S[2393], J.F1((_115, q_513) => J.Get(q_513, N.gone, ref S[2394]))))) { _ = J.Set(self, N.tur, ref S[2398], J.M(J.Get(self, N.tur, ref S[2395]), N.filter, ref S[2396], J.F1((_116, q_514) => (Val)(!J.T(J.Get(q_514, N.gone, ref S[2397]))))));
}
_ = J.M(J.Get(self, N.pump, ref S[2399]), N.forEach, ref S[2400], J.F2((_117, q_515, i_516) => { if (((!J.T(J.Get(q_515, N.on, ref S[2401])) && (J.N(J.Set(q_515, N.t, ref S[2405], J.Add(J.Get(q_515, N.t, ref S[2404]), dt_487))) > 60d)) && (Lib.Hypot((J.Xn(J.Get(q_515, N.p, ref S[2414]), ref S[2415]) - J.Xn(J.Get(pl_490, N.pos, ref S[2416]), ref S[2417])), (J.Zn(J.Get(q_515, N.p, ref S[2418]), ref S[2419]) - J.Zn(J.Get(pl_490, N.pos, ref S[2420]), ref S[2421]))) > 40d))) { _ = J.Set(q_515, N.on, ref S[2422], true);
_ = J.M(self, N.drawPump, ref S[2423], i_516);
}
return default(Val);
}));
if (J.T(J.Get(self, N.fest, ref S[2424]))) { _ = J.M(J.Get(self, N.fest, ref S[2425]), N.forEach, ref S[2426], J.F2((_118, g_517, i_518) => { _ = J.Set(J.Get(g_517, N.material, ref S[2429]), N.opacity, ref S[2430], (0.8d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2428])) * 2d)), i_518))) * 0.18d)));
return default(Val);
}));
}
return default(Val);
}
public static Val rng_35(double s_46) => J.F0((_120) => (Val)(((s_46 = ((s_46 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val at_36(Val x_47, Val z_48, Val p121_2) { Val up_49 = J.Def(p121_2) ? p121_2 : (Val)(0d);
Val X_50 = J.Add(J.X(M_world.WICK_117, ref S[2431]), x_47);
Val Z_51 = J.Add(J.Z(M_world.WICK_117, ref S[2432]), z_48);
return (Val)new Three.Vector3(X_50, J.Add((Val)(M_world.groundAt_145(J.N(X_50), J.N(Z_51), 90d)), up_49), Z_51);
}
public static Val P0_44(Val G_519) { double x_520 = ((-4d) * 1.6d);
double z_521 = ((-118.24d) - (40d * 1.6d));
return (Val)new Three.Vector3(x_520, M_world.groundAt_145(x_520, z_521, 60d), z_521);
}
public static Val sackShape_45(double k_522) { Val s_523 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_523, N.add, ref S[2433], M_beasts.egg_8((0.42d * k_522), (0.5d * k_522), (0.36d * k_522), J.F2((_124, q_524, u_525) => { if ((J.Yn(u_525, ref S[2435]) > 0.55d)) { double t_526 = (1d - ((J.Yn(u_525, ref S[2436]) - 0.55d) * 1.5d));
_ = J.Set(q_524, N.x, ref S[2438], (J.Xn(q_524, ref S[2437]) * t_526));
_ = J.Set(q_524, N.z, ref S[2440], (J.Zn(q_524, ref S[2439]) * t_526));
_ = J.Set(q_524, N.y, ref S[2443], (J.Yn(q_524, ref S[2441]) + (((J.Yn(u_525, ref S[2442]) - 0.55d) * 0.35d) * k_522)));
}
return default(Val);
}), 20d, default(Val)), 14996656d);
_ = J.M(s_523, N.add, ref S[2444], (Val)new Three.TorusGeometry((0.14d * k_522), (0.035d * k_522), 6d, 14d), 9069632d, J.A(0d, (0.52d * k_522), 0d), J.A((Math.PI / 2d), 0d, 0d));
return s_523;
}
}
}
