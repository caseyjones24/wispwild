// Written by unity/tools/translate from src/wick.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_wick {
static readonly Site[] S = new Site[2444];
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
static Arr kept313;
static Arr kept314;
static Arr kept315;
static Arr kept316;
static Arr kept317;
static Arr kept318;
static Arr kept319;
static Arr kept320;
static Arr kept321;
static Arr kept322;
static Arr kept323;
static Arr kept324;
static Arr kept325;
static Arr kept326;
static Arr kept327;
static Arr kept328;
static Arr kept329;
static Arr kept330;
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
Nightling_42.Setup((Val)M_entities.Gloomling_69);
Nightling_42.ctor = (Fn)J.F4(Nightling_42_ctor).o;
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
public static Val Nightling_42_ctor(Val self, Val pos_52, Val scene_53, Val W_54, Val big_55) { _ = M_entities.Gloomling_69_ctor(self, pos_52, scene_53, "wick");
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
public static Val Nightling_42_damage(Val self, Val n_56, Val from_57, Val G_58, Val knock_59, Val heavy_60) { if (J.T(J.Get(self, N.big, ref S[14]))) { if (((J.Gn(self, N.stun, ref S[16]) <= 0d) && !J.T(heavy_60))) { _ = (n_56 = (Val)(Lib.Min(J.N(n_56), 1d)));
}
_ = (knock_59 = (Val)((J.T(heavy_60) ? 7d : 0d)));
}
Val hit_61 = M_entities.Gloomling_69_damage(self, n_56, from_57, G_58, ((J.T(J.Get(self, N.big, ref S[17])) && !J.T(heavy_60)) ? (Val)(0.01d) : knock_59), heavy_60);
if ((J.T(J.Get(self, N.big, ref S[18])) && !J.T(J.Get(self, N.dead, ref S[19])))) { if (!J.T(heavy_60)) { _ = J.Set(self, N.air, ref S[20], false);
_ = J.M(J.Get(self, N.vel, ref S[21]), N.set, ref S[22], 0d, 0d, 0d);
} else { _ = J.Set(self, N.stun, ref S[23], 2.6d);
}
}
return hit_61;
}
public static Val Nightling_42_update(Val self, Val dt_62, Val G_63) { if (J.T(J.Get(self, N.dead, ref S[24]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[25], dt_62);
Val p_64 = J.Get(self, N.pos, ref S[26]);
Val f_65 = J.Get(J.Get(self, N.W, ref S[27]), N.fire, ref S[28]);
if (((!J.T(J.M(self, N.fall, ref S[29], dt_62, G_63)) && (J.Gn(self, N.stun, ref S[31]) <= 0d)) && !J.T(J.Get(self, N.dead, ref S[32])))) { double dx_66 = (J.Xn(f_65, ref S[33]) - J.Xn(p_64, ref S[34]));
double dz_67 = (J.Zn(f_65, ref S[35]) - J.Zn(p_64, ref S[36]));
double d_68 = (J.T(out double t1, Lib.Hypot(dx_66, dz_67)) ? t1 : 1d);
double r_69 = (J.T(J.Get(self, N.big, ref S[37])) ? 4.6d : 3.1d);
double s_70 = ((Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[38])) * 1.4d)), J.Get(self, N.sway, ref S[39])))) * 0.55d) * Lib.Min(1d, (d_68 / 14d)));
double k_71 = ((J.Gn(self, N.soak, ref S[41]) > 0d) ? 0.4d : 1d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[44]), N.rotation, ref S[45]), N.y, ref S[46], Lib.Atan2(dx_66, dz_67));
if ((d_68 > r_69)) { double nx_73 = (J.Xn(p_64, ref S[47]) + (((((dx_66 / d_68) - ((dz_67 / d_68) * s_70)) * J.Gn(self, N.speed, ref S[48])) * k_71) * J.N(dt_62)));
double nz_74 = (J.Zn(p_64, ref S[49]) + (((((dz_67 / d_68) + ((dx_66 / d_68) * s_70)) * J.Gn(self, N.speed, ref S[50])) * k_71) * J.N(dt_62)));
{ Arr t3 = J.It(M_world.colliders_154); for (int it3 = 0; it3 < t3.n; it3++) { Val c_76 = t3.a[it3];
{ if ((((J.Yn(p_64, ref S[53]) < J.N(J.Get(c_76, N.top, ref S[54]))) && !((J.Yn(p_64, ref S[57]) + 1d) < J.N((J.NN(out Val t5, J.Get(c_76, N.bottom, ref S[58])) ? t5 : (Val)((-1000000000d)))))) && ((Math.Pow((nx_73 - J.Xn(c_76, ref S[62])), 2d) + Math.Pow((nz_74 - J.Zn(c_76, ref S[63])), 2d)) < Math.Pow((J.Gn(c_76, N.r, ref S[64]) + 0.7d), 2d)))) { double a_77 = (Lib.Atan2((nx_73 - J.Xn(c_76, ref S[65])), (nz_74 - J.Zn(c_76, ref S[66]))) + (0.25d * ((J.N(J.Get(self, N.sway, ref S[68])) > 4.5d) ? 1d : (-1d))));
_ = (nx_73 = (J.Xn(c_76, ref S[69]) + (Lib.Sin(a_77) * (J.Gn(c_76, N.r, ref S[70]) + 0.75d))));
_ = (nz_74 = (J.Zn(c_76, ref S[71]) + (Lib.Cos(a_77) * (J.Gn(c_76, N.r, ref S[72]) + 0.75d))));
}
} } }
double g_75 = M_world.groundAt_144(nx_73, nz_74, (J.Yn(p_64, ref S[73]) + 2d));
if ((g_75 > (-100000000d))) { _ = J.Set(p_64, N.x, ref S[74], nx_73);
_ = J.Set(p_64, N.z, ref S[75], nz_74);
_ = J.Set(p_64, N.y, ref S[76], g_75);
}
} else if (J.T(J.Get(self, N.big, ref S[77]))) { if ((J.Set(self, N.biteT, ref S[81], (J.Gn(self, N.biteT, ref S[80]) - J.N(dt_62))) <= 0d)) { _ = J.Set(self, N.biteT, ref S[82], 3d);
_ = J.M(J.Get(self, N.W, ref S[83]), N.bite, ref S[84], 12d, p_64);
}
} else { _ = J.M(J.Get(self, N.W, ref S[85]), N.bite, ref S[86], 6d, p_64);
_ = J.Set(self, N.reward, ref S[87], 0d);
_ = J.M(self, N.die, ref S[88], G_63, false);
return default(Val);
}

Val pl_72 = J.Get(G_63, N.player, ref S[89]);
if ((((!J.T(J.Get(G_63, N.peace, ref S[90])) && (Lib.Hypot((J.Xn(J.Get(pl_72, N.pos, ref S[98]), ref S[99]) - J.Xn(p_64, ref S[100])), (J.Zn(J.Get(pl_72, N.pos, ref S[101]), ref S[102]) - J.Zn(p_64, ref S[103]))) < (J.T(J.Get(self, N.big, ref S[104])) ? 2.4d : 1.35d))) && (Math.Abs((J.Yn(J.Get(pl_72, N.pos, ref S[108]), ref S[109]) - J.Yn(p_64, ref S[110]))) < 1.6d)) && (J.Gn(pl_72, N.iframes, ref S[112]) <= 0d))) { _ = J.M(pl_72, N.hurt, ref S[113], p_64, G_63);
}
}
_ = J.M(self, N.pose, ref S[114], dt_62);
return default(Val);
}
public static Val Wick_43_ctor(Val self, Val G_78) { _ = J.Set(self, N.G, ref S[115], G_78);
_ = J.Set(self, N.t, ref S[116], 0d);
_ = J.Set(self, N.lv, ref S[117], "wick");
_ = J.Set(self, N.S, ref S[123], J.Set(J.Get(G_78, N.state, ref S[121]), N.wick, ref S[122], (Val)J.O0().Put(N.chim, J.A(0d, 0d, 0d, 0d, 0d, 0d)).Spread((J.T(out Val t7, J.Get(J.Get(G_78, N.state, ref S[119]), N.wick, ref S[120])) ? t7 : (Val)J.O0()))));
_ = J.Set(self, N.said, ref S[124], (Val)J.O0());
_ = J.Set(self, N.a, ref S[125], (Val)J.O0());
_ = J.Set(self, N.tur, ref S[126], J.A());
_ = J.Set(self, N.R, ref S[127], rng_35(4441d));
_ = J.Set(self, N.clay, ref S[128], M_beasts.skin_7(J.O(L4, 1d, 1.3d)));
_ = J.Set(self, N.wood, ref S[129], M_beasts.skin_7(J.O(L4, 0d, 1.6d)));
_ = J.Set(self, N.props, ref S[130], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.props, ref S[133]), N.userData, ref S[134]), N.level, ref S[135], "wick");
_ = J.M(J.Get(G_78, N.scene, ref S[136]), N.add, ref S[137], J.Get(self, N.props, ref S[138]));
_ = J.Set(self, N.heart, ref S[143], J.O(L5, at_36((Val)(0d), (Val)((-4d)), 1d), (J.T(J.Get(J.Get(self, N.S, ref S[139]), N.open, ref S[140])) ? 128d : 0d), !!J.T(J.Get(J.Get(self, N.S, ref S[141]), N.open, ref S[142]))));
_ = J.Set(self, N.fire, ref S[144], at_36((Val)(0d), (Val)((-4d)), default(Val)));
_ = J.M(self, N.buildSquare, ref S[145]);
_ = J.Set(self, N.homes, ref S[148], J.M(HOMES_38, N.map, ref S[146], J.F2((_5, h_81, i_82) => J.M(self, N.cottage, ref S[147], h_81, i_82))));
_ = J.M(self, N.buildMill, ref S[149]);
_ = J.M(self, N.buildBakery, ref S[150]);
_ = J.M(self, N.buildFields, ref S[151]);
_ = J.M(self, N.buildTrack, ref S[152]);
Val ring_79 = P0_44(G_78);
_ = J.Set(self, N.balloon, ref S[157], J.Set(G_78, N.balloon, ref S[156], J.New((Val)M_balloon.Balloon_25, G_78, J.A(J.O(L6, ring_79, "main", J.A(4.4d, 0d, 3d)), J.O(L6, J.CSN(at_36_v, default(Val), J.A0().AddAll(J.Get(PADS_39, N.land, ref S[153]))), "wick", J.A((-4d), 0d, (-2.5d))), J.O(L6, J.CSN(at_36_v, default(Val), J.A0().AddAll(J.Get(PADS_39, N.mill, ref S[154]))), "wick", J.A(3.6d, 0d, 3d)), J.O(L6, J.CSN(at_36_v, default(Val), J.A0().AddAll(J.Get(PADS_39, N.bluff, ref S[155]))), "wick", J.A((-3.6d), 0d, 3d))))));
_ = J.Set(self, N.sacks, ref S[167], J.M(J.A(0d, 1d, 2d), N.map, ref S[158], J.F1((_6, i_83) => { Val m_84 = J.M(sackShape_45(1d), N.mesh, ref S[159], J.Get(self, N.clay, ref S[160]), J.Get(J.Get(self, N.balloon, ref S[161]), N.o, ref S[162]), J.A((Lib.Cos(((J.N(i_83) * 2.1d) + 0.4d)) * 1.66d), 0.35d, (Lib.Sin(((J.N(i_83) * 2.1d) + 0.4d)) * 1.66d)));
_ = J.Set(J.Get(m_84, N.rotation, ref S[164]), N.y, ref S[165], ((-J.N(i_83)) * 2.1d));
_ = J.Set(m_84, N.visible, ref S[166], false);
return m_84;
})));
_ = J.Set(self, N.cargo, ref S[168], 0d);
_ = J.Set(self, N.pig, ref S[175], J.New((Val)M_pig.Pig_20, G_78, at_36(J.X(J.Get(M_world.WICK_117, N.sty, ref S[169]), ref S[170]), J.Z(J.Get(M_world.WICK_117, N.sty, ref S[171]), ref S[172]), default(Val)), "wick", J.O(L7, (J.T(J.Get(J.Get(self, N.S, ref S[173]), N.pig, ref S[174])) ? "tame" : "wild"), 2d)));
_ = J.Set(J.Get(self, N.pig, ref S[178]), N.onTame, ref S[179], J.F0((_7) => J.M(self, N.tamed, ref S[177])));
_ = J.Set(self, N.foes, ref S[180], J.A());
{ Arr t11 = (kept313 ??= J.It(J.A(J.A((-30d), 52d, 0d), J.A((-36d), 47d, 0d), J.A(24d, 50d, 0d), J.A(30d, 54d, 0d), J.A(36d, 48d, 0d), J.A((-60d), 4d, 1d), J.A((-66d), 10d, 0d), J.A((-30d), (-62d), 0d), J.A((-24d), (-58d), 0d), J.A(70d, 6d, 0d), J.A(76d, 2d, 1d), J.A(22d, (-60d), 0d), J.A(28d, (-64d), 0d), J.A((-12d), 44d, 0d)))); for (int it11 = 0; it11 < t11.n; it11++) { Val x_85 = J.At(t11.a[it11], 0d);
Val z_86 = J.At(t11.a[it11], 1d);
Val c_87 = J.At(t11.a[it11], 2d);
{ Val g_88 = J.New((J.T(c_87) ? (Val)M_entities.Gloomshell_78 : (Val)M_entities.Gloomling_69), at_36(x_85, z_86, default(Val)), J.Get(G_78, N.scene, ref S[181]), "wick");
_ = J.M(J.Get(G_78, N.gloomlings, ref S[182]), N.push, ref S[183], g_88);
_ = J.M(J.Get(self, N.foes, ref S[184]), N.push, ref S[185], g_88);
} } }
Val M_80 = J.Get(G_78, N.missions, ref S[186]);
_ = J.M(M_80, N.extra, ref S[187], "wick", "doors", "Every door open", J.F0((_8) => (Val)(true)));
_ = J.M(M_80, N.extra, ref S[188], "wick", "pig", "Hold on to Pudding", J.F0((_9) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[189]), N.open, ref S[190])))));
_ = J.M(M_80, N.extra, ref S[191], "wick", "flour", "Flour for the bluff", J.F0((_10) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[192]), N.open, ref S[193])))));
_ = J.M(M_80, N.extra, ref S[194], "wick", "seek", "Find Fitch", J.F0((_11) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[195]), N.open, ref S[196])))));
_ = J.M(M_80, N.extra, ref S[197], "wick", "derby", "The harvest derby", J.F0((_12) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[198]), N.pig, ref S[199])))));
_ = J.M(M_80, N.extra, ref S[200], "wick", "night", "The long night", J.F0((_13) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[201]), N.open, ref S[202])))));
_ = J.M(self, N.people, ref S[203]);
if (J.T(J.Get(J.Get(self, N.S, ref S[204]), N.night, ref S[205]))) { _ = J.M(self, N.festoon, ref S[206], true);
}
_ = J.Set(self, N.day, ref S[208], (Val)J.O0().Spread(J.Get(M_levels.LOOK_15, N.wick, ref S[207])));
return default(Val);
}
public static Val Wick_43_lights(Val self) { return J.M(J.M(J.Get(self, N.homes, ref S[209]), N.map, ref S[210], J.F1((_15, h_89) => J.Get(h_89, N.lamp, ref S[211]))), N.concat, ref S[212], J.A(J.Get(self, N.oven, ref S[213]), J.Get(self, N.fireLamp, ref S[214])));
}
public static Val Wick_43_jobs(Val self) { Val S_90 = J.Get(self, N.S, ref S[215]);
return (Val)(((((J.T(J.Get(S_90, N.pig, ref S[216])) ? 1d : 0d) + (J.T(J.Get(S_90, N.flour, ref S[217])) ? 1d : 0d)) + (J.T(J.Get(S_90, N.seek, ref S[218])) ? 1d : 0d)) + (J.T(J.Get(S_90, N.derby, ref S[219])) ? 1d : 0d)));
}
public static Val Wick_43_put(Val self, Val m_91, Val p_92, Val p17_2) { Val ry_93 = J.Def(p17_2) ? p17_2 : (Val)(0d);
_ = J.M(J.Get(m_91, N.position, ref S[220]), N.copy, ref S[221], p_92);
_ = J.Set(J.Get(m_91, N.rotation, ref S[223]), N.y, ref S[224], ry_93);
_ = J.M(J.Get(self, N.props, ref S[225]), N.add, ref S[226], m_91);
return m_91;
}
public static Val Wick_43_lamp(Val self, Val pos_94, Val r_95, Val lit_96) { Val L_97 = (Val)J.O0().Put(N.pos, pos_94).Put(N.top, J.M(J.M(pos_94, N.clone, ref S[227]), N.setY, ref S[228], (J.Yn(pos_94, ref S[229]) + 0.4d))).Put(N.lit, lit_96).Put(N.grow, (J.T(lit_96) ? 1d : 0d)).Put(N.r, r_95).Getter(N.radius, J.F0((self19) => { return (Val)((J.T(J.Get(self19, N.lit, ref S[230])) ? (J.Gn(self19, N.r, ref S[231]) * (1d - Math.Pow((1d - J.N(J.Get(self19, N.grow, ref S[232]))), 3d))) : 0d));
})).Put(N.kindle, J.F0((self20) => { _ = J.Set(self20, N.lit, ref S[233], true);
return default(Val);
})).Put(N.update, J.F0((self21) => { return default(Val);
})).Put(N.beacon, J.O(L8, false));
return L_97;
}
public static Val Wick_43_cottage(Val self, Val h_98, Val i_99) { Val M_106 = default(Val);
Val p_100 = at_36(J.X(h_98, ref S[234]), J.Z(h_98, ref S[235]), default(Val));
Val c_101 = at_36((Val)(0d), (Val)((-4d)), default(Val));
double ry_102 = Lib.Atan2((J.Xn(c_101, ref S[236]) - J.Xn(p_100, ref S[237])), (J.Zn(c_101, ref S[238]) - J.Zn(p_100, ref S[239])));
Val t13 = M_cottage.cottageMesh_18(h_98, i_99, J.Get(self, N.clay, ref S[240]));
Val g_103 = J.Get(t13, N.g, ref S[241]);
Val wm_104 = J.Get(t13, N.wm, ref S[242]);
Val cx_105 = J.Get(t13, N.cx, ref S[243]);
_ = J.M(self, N.put, ref S[244], g_103, p_100, ry_102);
M_106 = J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[245], ry_102), N.setPosition, ref S[246], p_100);
Val w_107 = J.F3((_23, x_113, y_114, z_115) => J.M((Val)new Three.Vector3(x_113, y_114, z_115), N.applyMatrix4, ref S[247], M_106));
{ Arr t14 = (kept314 ??= J.It(J.A((-1d), 1d))); for (int it14 = 0; it14 < t14.n; it14++) { Val e_116 = t14.a[it14];
{ _ = J.M(M_world.ramps_155, N.push, ref S[248], J.O(L9, J.C(w_107, 0d, (M_cottage.EAVE_12 + 0.12d), (J.N(e_116) * (M_cottage.W2_14 + M_cottage.OVER_16))), J.C(w_107, 0d, (M_cottage.RIDGE_13 + 0.1d), 0d), (M_cottage.L2_15 + 0.75d), 1d));
} } }
{ Arr t15 = (kept315 ??= J.It(J.A((-2.9d), 0d, 2.9d))); for (int it15 = 0; it15 < t15.n; it15++) { Val x_117 = t15.a[it15];
{ { Arr t16 = (kept316 ??= J.It(J.A((-1.5d), 1.5d))); for (int it16 = 0; it16 < t16.n; it16++) { Val z_118 = t16.a[it16];
{ Val q_119 = J.C(w_107, x_117, 0d, z_118);
_ = J.M(M_world.colliders_154, N.push, ref S[249], J.O(L10, J.X(q_119, ref S[250]), J.Z(q_119, ref S[251]), 1.9d, ((J.Yn(p_100, ref S[252]) + M_cottage.EAVE_12) - 0.35d)));
} } }
} } }
Val ct_108 = J.C(w_107, cx_105, 0d, 0d);
_ = J.M(M_world.colliders_154, N.push, ref S[253], J.O(L11, J.X(ct_108, ref S[254]), J.Z(ct_108, ref S[255]), 0.5d, (J.Yn(p_100, ref S[256]) + 8.3d), (J.Yn(p_100, ref S[257]) + 4d)));
{ Arr t17 = J.It(J.A(J.A((M_cottage.L2_15 - 0.4d), (M_cottage.W2_14 + 1d), 0.8d, 1.27d), J.A(((-M_cottage.L2_15) + 0.7d), (M_cottage.W2_14 + 1d), 0.9d, 0.8d))); for (int it17 = 0; it17 < t17.n; it17++) { Val x_120 = J.At(t17.a[it17], 0d);
Val z_121 = J.At(t17.a[it17], 1d);
Val r_122 = J.At(t17.a[it17], 2d);
Val t_123 = J.At(t17.a[it17], 3d);
{ Val q_124 = J.C(w_107, x_120, 0d, z_121);
_ = J.M(J.Get(J.Get(self, N.G, ref S[258]), N.platforms, ref S[259]), N.push, ref S[260], J.O(L12, J.X(q_124, ref S[261]), J.Z(q_124, ref S[262]), r_122, J.Add(J.Y(p_100, ref S[263]), t_123), (J.Yn(p_100, ref S[264]) - 0.2d), true));
} } }
Val top_109 = J.C(w_107, cx_105, 9.2d, 0d);
Val lamp_110 = J.M(self, N.lamp, ref S[265], J.M(top_109, N.clone, ref S[266]), 19d, !!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[267]), N.chim, ref S[268]), i_99)));
Val glow_111 = M_fx.glowSprite_24((Val)(16752704d), 0.01d, 0.9d);
_ = J.M(J.Get(glow_111, N.position, ref S[269]), N.copy, ref S[270], top_109);
_ = J.M(J.Get(self, N.props, ref S[271]), N.add, ref S[272], glow_111);
Val gl_112 = M_fx.glowSprite_24((Val)(16758880d), 0.01d, 0.4d);
_ = J.M(J.Get(gl_112, N.position, ref S[273]), N.copy, ref S[274], J.C(w_107, 0d, 1.7d, (M_cottage.W2_14 + 1d)));
_ = J.M(J.Get(self, N.props, ref S[275]), N.add, ref S[276], gl_112);
return (Val)J.O0().Spread(h_98).Put(N.i, i_99).Put(N.p, p_100).Put(N.w, w_107).Put(N.ry, ry_102).Put(N.top, top_109).Put(N.lamp, lamp_110).Put(N.glow, glow_111).Put(N.gl, gl_112).Put(N.wm, wm_104).Put(N.door, J.C(w_107, 0d, 0d, (M_cottage.W2_14 + 2.4d)));
}
public static Val Wick_43_buildSquare(Val self) { Val f_125 = J.Get(self, N.fire, ref S[277]);
Val s_126 = J.New((Val)M_beasts.Sculpt_13);
Val R_127 = rng_35(77d);
{ double i_133 = 0d;
for (; (i_133 < 14d); i_133++) { { double a_134 = ((i_133 / 14d) * TAU_34);
_ = J.M(s_126, N.add, ref S[278], M_beasts.egg_8(0.5d, 0.38d, 0.42d, Val.Null, 10d, 3d), J.M((Val)new Three.Color(9407122d), N.multiplyScalar, ref S[279], (0.8d + (J.N(J.C(R_127)) * 0.35d))), J.A((Lib.Cos(a_134) * 2.35d), 0.18d, (Lib.Sin(a_134) * 2.35d)), J.A(0d, (-a_134), 0d));
} } }
{ double i_135 = 0d;
for (; (i_135 < 9d); i_135++) { { double a_136 = ((i_135 / 9d) * TAU_34);
_ = J.M(s_126, N.add, ref S[280], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_136) * 1.75d), 0d, (Lib.Sin(a_136) * 1.75d)), J.A((Lib.Cos((a_136 + 0.3d)) * 0.15d), 3.1d, (Lib.Sin((a_136 + 0.3d)) * 0.15d))), J.A(0.2d, 0.13d), 8d, 0d, default(Val)), J.M((Val)new Three.Color(6964784d), N.multiplyScalar, ref S[281], (0.8d + (J.N(J.C(R_127)) * 0.4d))));
} } }
_ = J.M(self, N.put, ref S[282], J.M(s_126, N.mesh, ref S[283], J.Get(self, N.clay, ref S[284])), f_125);
_ = J.M(M_world.colliders_154, N.push, ref S[285], J.O(L10, J.X(f_125, ref S[286]), J.Z(f_125, ref S[287]), 2.1d, (J.Yn(f_125, ref S[288]) + 1.6d)));
_ = J.Set(self, N.fireLamp, ref S[293], J.M(self, N.lamp, ref S[289], J.M(f_125, N.clone, ref S[290]), 26d, !!J.T(J.Get(J.Get(self, N.S, ref S[291]), N.night, ref S[292]))));
_ = J.Set(self, N.flame, ref S[294], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Tmp(out Val t18, J.M(J.Get(J.Get(self, N.flame, ref S[295]), N.position, ref S[296]), N.copy, ref S[297], f_125)), N.y, ref S[299], (J.Yn(t18, ref S[298]) + 2.4d));
_ = J.Set(self, N.halo, ref S[300], M_fx.glowSprite_24((Val)(16747056d), 0.01d, 0.4d));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[301]), N.position, ref S[302]), N.copy, ref S[303], J.Get(J.Get(self, N.flame, ref S[304]), N.position, ref S[305]));
_ = J.M(J.Get(self, N.props, ref S[306]), N.add, ref S[307], J.Get(self, N.flame, ref S[308]), J.Get(self, N.halo, ref S[309]));
_ = J.Set(self, N.fuel, ref S[310], 100d);
_ = J.Set(self, N.flare, ref S[311], 0d);
Val b_128 = J.Set(self, N.bellAt, ref S[312], at_36((Val)(6.5d), (Val)(5d), default(Val)));
Val q_129 = J.New((Val)M_beasts.Sculpt_13);
double T_130 = 8016948d;
{ Arr t19 = (kept317 ??= J.It(J.A((-1d), 1d))); for (int it19 = 0; it19 < t19.n; it19++) { Val e_137 = t19.a[it19];
{ _ = J.M(q_129, N.add, ref S[313], M_beasts.tube_10(J.A(J.A((J.N(e_137) * 1.1d), (-0.3d), 0.5d), J.A((J.N(e_137) * 0.95d), 3.1d, 0d)), J.A(0.16d, 0.13d), 8d, 0d, default(Val)), T_130);
_ = J.M(q_129, N.add, ref S[314], M_beasts.tube_10(J.A(J.A((J.N(e_137) * 1.1d), (-0.3d), (-0.5d)), J.A((J.N(e_137) * 0.95d), 3.1d, 0d)), J.A(0.16d, 0.13d), 8d, 0d, default(Val)), T_130);
} } }
_ = J.M(q_129, N.add, ref S[315], M_beasts.tube_10(J.A(J.A((-1.3d), 3.1d, 0d), J.A(1.3d, 3.1d, 0d)), J.A(0.15d, 0.15d), 8d, 0d, default(Val)), T_130);
_ = J.M(self, N.put, ref S[316], J.M(q_129, N.mesh, ref S[317], J.Get(self, N.wood, ref S[318])), b_128, (-0.6d));
_ = J.M(M_world.colliders_154, N.push, ref S[319], J.O(L10, J.X(b_128, ref S[320]), J.Z(b_128, ref S[321]), 0.9d, (J.Yn(b_128, ref S[322]) + 3d)));
Val m_131 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(m_131, N.add, ref S[323], M_beasts.lathe_11(J.A(J.A(0.72d, (-1.2d)), J.A(0.62d, (-1.05d)), J.A(0.48d, (-0.5d)), J.A(0.34d, (-0.12d)), J.A(0.02d, 0d)), Val.Null, 28d), 13145660d);
_ = J.Set(self, N.bell, ref S[329], J.M(m_131, N.mesh, ref S[324], M_beasts.skin_7(J.O(L13, 4d)), J.Get(self, N.props, ref S[325]), J.A(J.X(b_128, ref S[326]), (J.Yn(b_128, ref S[327]) + 3d), J.Z(b_128, ref S[328]))));
_ = J.Set(self, N.ringT, ref S[330], 0d);
Val ss_132 = sackShape_45(1.5d);
_ = J.Set(self, N.sack, ref S[334], J.M(ss_132, N.mesh, ref S[331], J.Get(self, N.clay, ref S[332]), J.Get(self, N.bell, ref S[333]), J.A(0d, (-1.45d), 0d)));
_ = J.Set(J.Get(self, N.sack, ref S[338]), N.visible, ref S[339], !J.T(J.Get(J.Get(self, N.S, ref S[336]), N.open, ref S[337])));
{ Arr t21 = (kept318 ??= J.It(J.A(J.A((-6d), 4.5d, 0.3d), J.A((-7d), (-7d), 1.9d), J.A(7.4d, (-8d), (-1.2d))))); for (int it21 = 0; it21 < t21.n; it21++) { Val x_138 = J.At(t21.a[it21], 0d);
Val z_139 = J.At(t21.a[it21], 1d);
Val r_140 = J.At(t21.a[it21], 2d);
{ Val t_141 = J.New((Val)M_beasts.Sculpt_13);
Val p_142 = at_36(x_138, z_139, default(Val));
_ = J.M(t_141, N.add, ref S[340], M_cottage.box_17(3d, 0.16d, 1d), 11040840d, J.A(0d, 0.95d, 0d));
{ Arr t22 = (kept319 ??= J.It(J.A((-1d), 1d))); for (int it22 = 0; it22 < t22.n; it22++) { Val e_143 = t22.a[it22];
{ _ = J.M(t_141, N.add, ref S[341], M_cottage.box_17(2.8d, 0.14d, 0.42d), 9068600d, J.A(0d, 0.52d, (J.N(e_143) * 0.95d)));
{ Arr t23 = (kept320 ??= J.It(J.A((-1d), 1d))); for (int it23 = 0; it23 < t23.n; it23++) { Val k_144 = t23.a[it23];
{ _ = J.M(t_141, N.add, ref S[342], M_cottage.box_17(0.14d, 0.95d, 0.9d), 8016948d, J.A((J.N(k_144) * 1.1d), 0.45d, 0d));
} } }
} } }
_ = J.M(t_141, N.add, ref S[343], M_beasts.egg_8(0.3d, 0.24d, 0.3d, Val.Null, 14d, default(Val)), 14187050d, J.A(0.4d, 1.2d, 0.1d));
_ = J.M(t_141, N.add, ref S[344], M_beasts.egg_8(0.24d, 0.16d, 0.18d, Val.Null, 12d, default(Val)), 13144138d, J.A((-0.6d), 1.12d, (-0.1d)));
_ = J.M(self, N.put, ref S[345], J.M(t_141, N.mesh, ref S[346], J.Get(self, N.clay, ref S[347])), p_142, r_140);
_ = J.M(M_world.colliders_154, N.push, ref S[348], J.O(L10, J.X(p_142, ref S[349]), J.Z(p_142, ref S[350]), 1d, (J.Yn(p_142, ref S[351]) + 1.05d)));
} } }
return default(Val);
}
public static Val Wick_43_buildMill(Val self) { Val o_150 = default(Val);
Val G_145 = J.Get(self, N.G, ref S[352]);
Val m_146 = J.Get(M_world.WICK_117, N.mill, ref S[353]);
Val p_147 = at_36(J.X(m_146, ref S[354]), J.Z(m_146, ref S[355]), default(Val));
Val s_148 = J.New((Val)M_beasts.Sculpt_13);
double T_149 = 6964784d;
o_150 = (Val)new Three.Color();
_ = J.M(s_148, N.add, ref S[356], M_beasts.lathe_11(J.A(J.A(4.3d, (-1.5d)), J.A(4.2d, 0.6d), J.A(3.5d, 5d), J.A(3d, 9.6d), J.A(3.35d, 9.8d), J.A(3.35d, 10.2d)), Val.Null, 40d), J.F1((_26, q_159) => J.M(J.M(o_150, N.set, ref S[357], ((J.Yn(q_159, ref S[359]) < 0.9d) ? 9801094d : 15392712d)), N.multiplyScalar, ref S[360], (0.92d + ((0.1d * Lib.Sin((J.Yn(q_159, ref S[361]) * 6d))) * Lib.Sin((Lib.Atan2(J.Xn(q_159, ref S[362]), J.Zn(q_159, ref S[363])) * 9d)))))));
{ Arr t24 = (kept321 ??= J.It(J.A(3.4d, 6.6d))); for (int it24 = 0; it24 < t24.n; it24++) { Val y_160 = t24.a[it24];
{ _ = J.M(s_148, N.add, ref S[364], (Val)new Three.TorusGeometry((3.95d - (J.N(y_160) * 0.1d)), 0.14d, 8d, 40d), T_149, J.A(0d, y_160, 0d), J.A((Math.PI / 2d), 0d, 0d));
} } }
_ = J.M(s_148, N.add, ref S[365], M_beasts.lathe_11(J.A(J.A(3.75d, 10d), J.A(3.6d, 10.3d), J.A(2.4d, 11.9d), J.A(0.9d, 13.3d), J.A(0.02d, 13.7d)), Val.Null, 40d), J.F1((_27, q_161) => J.M(J.M(o_150, N.set, ref S[366], 11567676d), N.multiplyScalar, ref S[367], (0.78d + (0.28d * Math.Abs(Lib.Sin(((Lib.Atan2(J.Xn(q_161, ref S[368]), J.Zn(q_161, ref S[369])) * 22d) + J.Yn(q_161, ref S[370])))))))));
double ry_151 = 0.85d;
_ = J.M(self, N.put, ref S[371], J.M(s_148, N.mesh, ref S[372], J.Get(self, N.clay, ref S[373])), p_147, ry_151);
_ = J.M(M_world.colliders_154, N.push, ref S[374], J.O(L10, J.X(p_147, ref S[375]), J.Z(p_147, ref S[376]), 3.9d, (J.Yn(p_147, ref S[377]) + 10d)));
_ = J.M(J.Get(G_145, N.platforms, ref S[378]), N.push, ref S[379], J.O(L12, J.X(p_147, ref S[380]), J.Z(p_147, ref S[381]), 2d, (J.Yn(p_147, ref S[382]) + 12.2d), (J.Yn(p_147, ref S[383]) + 11.8d), true));
_ = J.Set(self, N.millTop, ref S[387], J.M(J.M(p_147, N.clone, ref S[384]), N.setY, ref S[385], (J.Yn(p_147, ref S[386]) + 12.2d)));
double fx_152 = Lib.Sin(ry_151);
double fz_153 = Lib.Cos(ry_151);
Val hub_154 = J.Set(self, N.hub, ref S[391], (Val)new Three.Vector3((J.Xn(p_147, ref S[388]) + (fx_152 * 3.7d)), (J.Yn(p_147, ref S[389]) + 9d), (J.Zn(p_147, ref S[390]) + (fz_153 * 3.7d))));
Val sails_155 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(sails_155, N.add, ref S[392], M_beasts.egg_8(0.5d, 0.5d, 0.7d, Val.Null, 16d, default(Val)), 8016948d);
{ double i_162 = 0d;
for (; (i_162 < 4d); i_162++) { { double c_164 = default(double);
double d_165 = default(double);
double a_163 = ((i_162 * TAU_34) / 4d);
c_164 = Lib.Cos(a_163);
d_165 = Lib.Sin(a_163);
Val pt_166(double r_172, double w_173, double z_174) => J.A(((c_164 * r_172) - (d_165 * w_173)), ((d_165 * r_172) + (c_164 * w_173)), z_174);
_ = J.M(sails_155, N.add, ref S[393], M_beasts.tube_10(J.A(pt_166(0d, 0d, 0d), pt_166(8.2d, 0d, 0d)), J.A(0.17d, 0.1d), 8d, 0d, default(Val)), T_149);
{ double k_175 = 0d;
for (; (k_175 < 6d); k_175++) { { _ = J.M(sails_155, N.add, ref S[394], M_beasts.tube_10(J.A(pt_166((2.2d + (k_175 * 1.15d)), 0d, 0d), pt_166((2.2d + (k_175 * 1.15d)), 1.7d, 0d)), J.A(0.05d, 0.05d), 5d, 0d, default(Val)), T_149);
} } }
Val cl_167 = (Val)new Three.BufferGeometry();
Val a0_168 = pt_166(2d, 0.05d, 0.08d);
Val b0_169 = pt_166(8.1d, 0.05d, 0.08d);
Val c0_170 = pt_166(8.1d, 1.7d, (-0.12d));
Val d0_171 = pt_166(2d, 1.7d, (-0.12d));
_ = J.M(cl_167, N.setAttribute, ref S[395], "position", (Val)new Three.Float32BufferAttribute((Val)J.A0().AddAll(a0_168).AddAll(b0_169).AddAll(c0_170).AddAll(a0_168).AddAll(c0_170).AddAll(d0_171).AddAll(a0_168).AddAll(c0_170).AddAll(b0_169).AddAll(a0_168).AddAll(d0_171).AddAll(c0_170), 3d));
_ = J.M(cl_167, N.computeVertexNormals, ref S[396]);
_ = J.M(sails_155, N.add, ref S[397], cl_167, (J.T((i_162 % 2d)) ? 14178362d : 16050380d));
} } }
_ = J.Set(self, N.sails, ref S[404], J.M(sails_155, N.mesh, ref S[398], J.Get(self, N.clay, ref S[399]), J.Get(self, N.props, ref S[400]), J.A(J.X(hub_154, ref S[401]), J.Y(hub_154, ref S[402]), J.Z(hub_154, ref S[403]))));
_ = J.Set(J.Get(J.Get(self, N.sails, ref S[407]), N.rotation, ref S[408]), N.y, ref S[409], ry_151);
_ = J.Set(self, N.spin, ref S[410], 0d);
_ = J.Set(self, N.grindT, ref S[411], 0d);
Val c_156 = J.New((Val)M_beasts.Sculpt_13);
Val d_157 = J.CSN(at_36_v, default(Val), J.A0().AddAll(J.Get(PADS_39, N.mill, ref S[412])));
_ = J.M(c_156, N.add, ref S[413], M_cottage.box_17(1.5d, 0.14d, 6d), 11040840d);
{ Arr t26 = (kept322 ??= J.It(J.A((-1d), 1d))); for (int it26 = 0; it26 < t26.n; it26++) { Val e_176 = t26.a[it26];
{ _ = J.M(c_156, N.add, ref S[414], M_cottage.box_17(0.12d, 0.4d, 6d), 8016948d, J.A((J.N(e_176) * 0.75d), 0.2d, 0d));
} } }
Val ch_158 = J.M(self, N.put, ref S[415], J.M(c_156, N.mesh, ref S[416], J.Get(self, N.clay, ref S[417])), J.M(J.M(J.M(J.M(v_32, N.copy, ref S[418], p_147), N.lerp, ref S[419], d_157, 0.55d), N.setY, ref S[420], (J.Yn(p_147, ref S[421]) + 1.6d)), N.clone, ref S[422]));
_ = J.M(ch_158, N.lookAt, ref S[423], (Val)new Three.Vector3(J.X(d_157, ref S[424]), (J.Yn(d_157, ref S[425]) + 0.6d), J.Z(d_157, ref S[426])));
_ = J.Set(self, N.chute, ref S[431], J.M(J.M(J.M(p_147, N.clone, ref S[427]), N.lerp, ref S[428], d_157, 0.35d), N.setY, ref S[429], (J.Yn(p_147, ref S[430]) + 3d)));
return default(Val);
}
public static Val Wick_43_buildBakery(Val self) { Val o_179 = default(Val);
Val p_177 = at_36((Val)((J.Xn(J.Get(M_world.WICK_117, N.bluff, ref S[432]), ref S[433]) + 5d)), (Val)((J.Zn(J.Get(M_world.WICK_117, N.bluff, ref S[434]), ref S[435]) - 6d)), default(Val));
Val s_178 = J.New((Val)M_beasts.Sculpt_13);
o_179 = (Val)new Three.Color();
Val R_180 = rng_35(515d);
_ = J.M(s_178, N.add, ref S[436], M_beasts.egg_8(4d, 3.9d, 4d, J.F2((_30, q_183, u_184) => { if ((J.Yn(u_184, ref S[438]) < 0d)) { _ = J.Set(q_183, N.y, ref S[440], (J.Yn(q_183, ref S[439]) * 0.2d));
}
return default(Val);
}), 40d, default(Val)), J.F1((_31, q_185) => J.M(J.M(o_179, N.set, ref S[441], 14196858d), N.multiplyScalar, ref S[442], (0.86d + (0.2d * Math.Abs((Lib.Sin((J.Yn(q_185, ref S[443]) * 7d)) * Lib.Sin(((Lib.Atan2(J.Xn(q_185, ref S[444]), J.Zn(q_185, ref S[445])) * 10d) + (Math.Floor((J.Yn(q_185, ref S[446]) * 2.2d)) * 1.5d))))))))), J.A(0d, 0.3d, 0d));
_ = J.M(s_178, N.add, ref S[447], M_beasts.lathe_11(J.A(J.A(1.5d, 0d), J.A(1.25d, 0.3d), J.A(1.05d, 2.8d), J.A(1.35d, 3d), J.A(1.3d, 3.4d), J.A(0.8d, 3.45d), J.A(0.7d, 2.9d)), Val.Null, 28d), 11033664d, J.A(0d, 3.4d, 0d));
_ = J.M(s_178, N.add, ref S[448], (Val)new Three.TorusGeometry(1.3d, 0.32d, 10d, 26d, Math.PI), 8022628d, J.A(0d, 0.9d, 3.75d));
_ = J.M(s_178, N.add, ref S[449], M_cottage.box_17(5.4d, 1.15d, 0.9d), 10119742d, J.A((-6.6d), 0.55d, 2.6d));
_ = J.M(s_178, N.add, ref S[450], M_cottage.box_17(5.7d, 0.16d, 1.2d), 13146200d, J.A((-6.6d), 1.18d, 2.6d));
{ Arr t27 = (kept323 ??= J.It(J.A((-9.2d), (-4d)))); for (int it27 = 0; it27 < t27.n; it27++) { Val x_186 = t27.a[it27];
{ { Arr t28 = (kept324 ??= J.It(J.A(2.1d, 4.4d))); for (int it28 = 0; it28 < t28.n; it28++) { Val z_187 = t28.a[it28];
{ _ = J.M(s_178, N.add, ref S[451], M_beasts.tube_10(J.A(J.A(x_186, 0d, z_187), J.A(x_186, (3.2d - ((J.N(z_187) - 2d) * 0.24d)), z_187)), J.A(0.1d, 0.09d), 7d, 0d, default(Val)), 8016948d);
} } }
} } }
{ double i_188 = 0d;
for (; (i_188 < 8d); i_188++) { { _ = J.M(s_178, N.add, ref S[452], M_cottage.box_17(0.72d, 0.1d, 3d), (J.T((i_188 % 2d)) ? 16050380d : 14178362d), J.A(((-9.1d) + (i_188 * 0.72d)), 3d, 3.3d), J.A(0.24d, 0d, 0d));
} } }
{ double i_189 = 0d;
for (; (i_189 < 7d); i_189++) { { _ = J.M(s_178, N.add, ref S[453], M_beasts.egg_8(0.34d, 0.2d, 0.22d, Val.Null, 12d, default(Val)), J.M((Val)new Three.Color(13142080d), N.multiplyScalar, ref S[454], (0.8d + (J.N(J.C(R_180)) * 0.4d))), J.A(((-8.8d) + (i_189 * 0.72d)), 1.42d, (2.6d + ((J.N(J.C(R_180)) - 0.5d) * 0.3d))), J.A(0d, J.C(R_180), 0d));
} } }
_ = J.Set(self, N.loaves, ref S[455], 0d);
_ = J.M(self, N.put, ref S[456], J.M(s_178, N.mesh, ref S[457], J.Get(self, N.clay, ref S[458])), p_177, (-0.5d));
_ = J.M(M_world.colliders_154, N.push, ref S[459], J.O(L10, J.X(p_177, ref S[460]), J.Z(p_177, ref S[461]), 3.9d, (J.Yn(p_177, ref S[462]) + 4.2d)));
Val M_181 = J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[463], (-0.5d)), N.setPosition, ref S[464], p_177);
{ Arr t29 = (kept325 ??= J.It(J.A((-8.4d), (-6.6d), (-4.8d)))); for (int it29 = 0; it29 < t29.n; it29++) { Val x_190 = t29.a[it29];
{ Val q_191 = J.M((Val)new Three.Vector3(x_190, 0d, 2.6d), N.applyMatrix4, ref S[465], M_181);
_ = J.M(M_world.colliders_154, N.push, ref S[466], J.O(L10, J.X(q_191, ref S[467]), J.Z(q_191, ref S[468]), 0.9d, (J.Yn(p_177, ref S[469]) + 1.2d)));
} } }
Val mouth_182 = J.M((Val)new Three.Vector3(0d, 1.3d, 3.6d), N.applyMatrix4, ref S[470], M_181);
_ = J.Set(self, N.counter, ref S[472], J.M((Val)new Three.Vector3((-6.6d), 0d, 1d), N.applyMatrix4, ref S[471], M_181));
_ = J.Set(J.Get(self, N.counter, ref S[478]), N.y, ref S[479], M_world.groundAt_144(J.Xn(J.Get(self, N.counter, ref S[474]), ref S[475]), J.Zn(J.Get(self, N.counter, ref S[476]), ref S[477]), 90d));
_ = J.Set(self, N.oven, ref S[486], J.M(self, N.lamp, ref S[480], (Val)new Three.Vector3(J.X(p_177, ref S[481]), (J.Yn(p_177, ref S[482]) + 7d), J.Z(p_177, ref S[483])), 24d, !!J.T(J.Get(J.Get(self, N.S, ref S[484]), N.flour, ref S[485]))));
_ = J.Set(self, N.ovenGlow, ref S[487], M_fx.glowSprite_24((Val)(16748592d), 0.01d, 0.95d));
_ = J.M(J.Get(J.Get(self, N.ovenGlow, ref S[488]), N.position, ref S[489]), N.copy, ref S[490], mouth_182);
_ = J.M(J.Get(self, N.props, ref S[491]), N.add, ref S[492], J.Get(self, N.ovenGlow, ref S[493]));
return default(Val);
}
public static Val Wick_43_buildFields(Val self) { Val G_192 = default(Val);
Val R_193 = default(Val);
Val im_197 = default(Val);
Val M_198 = default(Val);
G_192 = J.Get(self, N.G, ref S[494]);
R_193 = J.Get(self, N.R, ref S[495]);
Val st_194 = J.New((Val)M_beasts.Sculpt_13);
{ double k_201 = 0d;
for (; (k_201 < 7d); k_201++) { { double a_202 = ((k_201 / 7d) * TAU_34);
_ = J.M(st_194, N.add, ref S[496], M_beasts.lathe_11(J.A(J.A(0.3d, 0d), J.A(0.18d, 0.75d), J.A(0.3d, 1.15d), J.A(0.38d, 1.5d), J.A(0.04d, 1.62d)), Val.Null, 7d), J.M((Val)new Three.Color(14725196d), N.multiplyScalar, ref S[497], (0.85d + ((0.25d * (k_201 % 3d)) / 2d))), J.A((Lib.Cos(a_202) * 0.62d), 0d, (Lib.Sin(a_202) * 0.62d)), J.A(((-Lib.Sin(a_202)) * 0.32d), 0d, (Lib.Cos(a_202) * 0.32d)));
} } }
Val sg_195 = J.M(st_194, N.geo, ref S[498]);
Val spots_196 = J.A();
{ Arr t31 = J.It(J.Get(M_world.WICK_117, N.fields, ref S[499])); for (int it31 = 0; it31 < t31.n; it31++) { Val cx_203 = J.At(t31.a[it31], 0d);
Val cz_204 = J.At(t31.a[it31], 1d);
Val a_205 = J.At(t31.a[it31], 2d);
Val b_206 = J.At(t31.a[it31], 3d);
Val r_207 = J.At(t31.a[it31], 4d);
{ { double i_208 = ((-J.N(a_205)) + 4d);
for (; (i_208 < (J.N(a_205) - 2d)); _ = (i_208 += 7.5d)) { { { double j_209 = ((-J.N(b_206)) + 3d);
for (; (j_209 < (J.N(b_206) - 1d)); _ = (j_209 += 7d)) { { double x_210 = (J.N(J.Add(cx_203, (Val)((i_208 * Lib.Cos(J.N(r_207)))))) - (j_209 * Lib.Sin(J.N(r_207))));
Val z_211 = J.Add(J.Add(cz_204, (Val)((i_208 * Lib.Sin(J.N(r_207))))), (Val)((j_209 * Lib.Cos(J.N(r_207)))));
if ((Lib.Hypot(x_210, J.N(z_211)) < 92d)) { _ = J.M(spots_196, N.push, ref S[500], at_36((Val)((x_210 + ((J.N(J.C(R_193)) - 0.5d) * 2.4d))), J.Add(z_211, (Val)(((J.N(J.C(R_193)) - 0.5d) * 2.4d))), default(Val)));
}
} } }
} } }
} } }
im_197 = (Val)new Three.InstancedMesh(sg_195, J.Get(self, N.clay, ref S[501]), J.Len(spots_196));
M_198 = (Val)new Three.Matrix4();
_ = J.M(spots_196, N.forEach, ref S[502], J.F2((_33, p_212, i_213) => { _ = J.M(M_198, N.makeRotationY, ref S[503], (J.N(J.C(R_193)) * 6d));
double k_214 = (0.95d + (J.N(J.C(R_193)) * 0.4d));
_ = J.M(M_198, N.scale, ref S[504], J.M(v_32, N.set, ref S[505], k_214, k_214, k_214));
_ = J.M(M_198, N.setPosition, ref S[506], p_212);
_ = J.M(im_197, N.setMatrixAt, ref S[507], i_213, M_198);
_ = J.M(J.Get(G_192, N.platforms, ref S[508]), N.push, ref S[509], J.O(L14, J.X(p_212, ref S[510]), J.Z(p_212, ref S[511]), 1.05d, (J.Yn(p_212, ref S[512]) + 1.35d), (J.Yn(p_212, ref S[513]) - 0.2d), true, 17d));
return default(Val);
}));
_ = J.Set(im_197, N.castShadow, ref S[514], true);
_ = J.Set(J.Get(im_197, N.userData, ref S[516]), N.crisp, ref S[517], true);
_ = J.M(im_197, N.computeBoundingSphere, ref S[518]);
_ = J.M(J.Get(self, N.props, ref S[519]), N.add, ref S[520], im_197);
Val pk_199 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(pk_199, N.add, ref S[521], M_beasts.egg_8(0.62d, 0.48d, 0.62d, J.F2((_34, q_215, u_216) => { double k_217 = (1d - (0.1d * Math.Abs(Lib.Cos((Lib.Atan2(J.Xn(u_216, ref S[522]), J.Zn(u_216, ref S[523])) * 5d)))));
_ = J.Set(q_215, N.x, ref S[525], (J.Xn(q_215, ref S[524]) * k_217));
_ = J.Set(q_215, N.z, ref S[527], (J.Zn(q_215, ref S[526]) * k_217));
if ((J.Yn(u_216, ref S[529]) > 0.7d)) { _ = J.Set(q_215, N.y, ref S[532], (J.Yn(q_215, ref S[530]) - ((J.Yn(u_216, ref S[531]) - 0.7d) * 0.4d)));
}
return default(Val);
}), 20d, default(Val)), 14711332d, J.A(0d, 0.42d, 0d));
_ = J.M(pk_199, N.add, ref S[533], M_beasts.tube_10(J.A(J.A(0d, 0.78d, 0d), J.A(0.03d, 0.95d, 0d), J.A(0.14d, 1.06d, 0.02d)), J.A(0.09d, 0.06d, 0.05d), 7d, 0d, default(Val)), 6978100d);
_ = J.Set(self, N.pump, ref S[534], J.A());
Val pm_200 = J.Set(self, N.pumpM, ref S[537], (Val)new Three.InstancedMesh(J.M(pk_199, N.geo, ref S[535]), J.Get(self, N.clay, ref S[536]), PUMP_40));
_ = J.Set(pm_200, N.castShadow, ref S[538], true);
_ = J.Set(J.Get(pm_200, N.userData, ref S[540]), N.crisp, ref S[541], true);
{ double i_218 = 0d;
double t_219 = 0d;
for (; ((i_218 < PUMP_40) && (t_219 < 900d)); t_219++) { { double a_220 = (J.N(J.C(R_193)) * TAU_34);
double r_221 = (26d + (J.N(J.C(R_193)) * 62d));
double x_222 = (Lib.Cos(a_220) * r_221);
double z_223 = (Lib.Sin(a_220) * r_221);
if ((((Lib.Hypot((x_222 - J.Xn(J.Get(M_world.WICK_117, N.bluff, ref S[546]), ref S[547])), (z_223 - J.Zn(J.Get(M_world.WICK_117, N.bluff, ref S[548]), ref S[549]))) < 24d) || (Lib.Hypot((x_222 - J.Xn(J.Get(M_world.WICK_117, N.mill, ref S[554]), ref S[555])), (z_223 - J.Zn(J.Get(M_world.WICK_117, N.mill, ref S[556]), ref S[557]))) < 14d)) || (Lib.Hypot((x_222 - J.Xn(J.Get(M_world.WICK_117, N.sty, ref S[562]), ref S[563])), (z_223 - J.Zn(J.Get(M_world.WICK_117, N.sty, ref S[564]), ref S[565]))) < 9d))) { continue;
}
Val p_224 = at_36((Val)(x_222), (Val)(z_223), default(Val));
if ((J.Yn(p_224, ref S[567]) < (-100000000d))) { continue;
}
_ = J.M(J.Get(self, N.pump, ref S[568]), N.push, ref S[569], J.O(L15, p_224, (0.8d + (J.N(J.C(R_193)) * 0.9d)), (J.N(J.C(R_193)) * 6d), true, 0d));
i_218++;
} } }
_ = J.M(J.Get(self, N.pump, ref S[570]), N.forEach, ref S[571], J.F2((_35, q_225, i_226) => J.M(self, N.drawPump, ref S[572], i_226)));
_ = J.M(pm_200, N.computeBoundingSphere, ref S[573]);
_ = J.M(J.Get(self, N.props, ref S[574]), N.add, ref S[575], pm_200);
{ Val f_227 = J.New((Val)M_beasts.Sculpt_13);
Val c_228 = J.Get(M_world.WICK_117, N.sty, ref S[576]);
{ double i_229 = 0d;
for (; (i_229 < 22d); i_229++) { { if (((i_229 > 8d) && (i_229 < 12d))) { continue;
}
double a_230 = ((i_229 / 22d) * TAU_34);
double a2_231 = (((i_229 + 1d) / 22d) * TAU_34);
Val p_232 = at_36((Val)((J.Xn(c_228, ref S[577]) + (Lib.Sin(a_230) * 8.4d))), (Val)((J.Zn(c_228, ref S[578]) + (Lib.Cos(a_230) * 8.4d))), default(Val));
Val q_233 = at_36((Val)((J.Xn(c_228, ref S[579]) + (Lib.Sin(a2_231) * 8.4d))), (Val)((J.Zn(c_228, ref S[580]) + (Lib.Cos(a2_231) * 8.4d))), default(Val));
_ = J.M(f_227, N.add, ref S[581], M_beasts.tube_10(J.A(J.A(J.X(p_232, ref S[582]), (J.Yn(p_232, ref S[583]) - 0.3d), J.Z(p_232, ref S[584])), J.A(J.X(p_232, ref S[585]), (J.Yn(p_232, ref S[586]) + 1.25d), J.Z(p_232, ref S[587]))), J.A(0.13d, 0.1d), 7d, 0d, default(Val)), 8016948d);
if ((i_229 != 8d)) { { Arr t34 = (kept326 ??= J.It(J.A(0.45d, 0.95d))); for (int it34 = 0; it34 < t34.n; it34++) { Val y_234 = t34.a[it34];
{ _ = J.M(f_227, N.add, ref S[588], M_beasts.tube_10(J.A(J.A(J.X(p_232, ref S[589]), J.Add(J.Y(p_232, ref S[590]), y_234), J.Z(p_232, ref S[591])), J.A(J.X(q_233, ref S[592]), J.Add(J.Y(q_233, ref S[593]), y_234), J.Z(q_233, ref S[594]))), J.A(0.07d, 0.07d), 6d, 0d, default(Val)), 10121284d);
} } }
}
} } }
_ = J.M(f_227, N.mesh, ref S[595], J.Get(self, N.wood, ref S[596]), J.Get(self, N.props, ref S[597]));
}
return default(Val);
}
public static Val Wick_43_drawPump(Val self, Val i_235) { Val q_236 = J.GetK(J.Get(self, N.pump, ref S[598]), i_235);
Val M_237 = J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[599], J.Y(q_236, ref S[600]));
Val k_238 = (J.T(J.Get(q_236, N.on, ref S[601])) ? J.Get(q_236, N.k, ref S[602]) : (Val)(0.001d));
_ = J.M(M_237, N.scale, ref S[603], J.M(v_32, N.set, ref S[604], k_238, k_238, k_238));
_ = J.M(M_237, N.setPosition, ref S[605], J.Get(q_236, N.p, ref S[606]));
_ = J.M(J.Get(self, N.pumpM, ref S[607]), N.setMatrixAt, ref S[608], i_235, M_237);
_ = J.Set(J.Get(J.Get(self, N.pumpM, ref S[611]), N.instanceMatrix, ref S[612]), N.needsUpdate, ref S[613], true);
return default(Val);
}
public static Val Wick_43_buildTrack(Val self) { _ = J.Set(self, N.curve, ref S[618], (Val)new Three.CatmullRomCurve3(J.M(J.Get(M_world.WICK_117, N.track, ref S[614]), N.map, ref S[615], J.F1((_38, p38_0) => { Val x_245 = J.At(p38_0, 0d);
Val z_246 = J.At(p38_0, 1d);
return (Val)new Three.Vector3(J.Add(J.X(M_world.WICK_117, ref S[616]), x_245), 0d, J.Add(J.Z(M_world.WICK_117, ref S[617]), z_246)); })), true, "catmullrom", 0.5d));
_ = J.Set(self, N.pts, ref S[622], J.M(J.M(J.Get(self, N.curve, ref S[619]), N.getSpacedPoints, ref S[620], 260d), N.slice, ref S[621], 0d, 260d));
_ = J.Set(self, N.len, ref S[625], J.M(J.Get(self, N.curve, ref S[623]), N.getLength, ref S[624]));
Val s_239 = J.New((Val)M_beasts.Sculpt_13);
Val a_240 = J.M(self, N.on, ref S[626], 0d);
Val b_241 = J.M(self, N.on, ref S[627], 0d, 7d);
Val c_242 = J.M(self, N.on, ref S[628], 0d, (-7d));
double T_243 = 8016948d;
{ Arr t36 = J.It(J.A(b_241, c_242)); for (int it36 = 0; it36 < t36.n; it36++) { Val q_247 = t36.a[it36];
{ _ = J.M(s_239, N.add, ref S[629], M_beasts.tube_10(J.A(J.A(J.X(q_247, ref S[630]), (J.Yn(q_247, ref S[631]) - 0.4d), J.Z(q_247, ref S[632])), J.A(J.X(q_247, ref S[633]), (J.Yn(q_247, ref S[634]) + 6d), J.Z(q_247, ref S[635]))), J.A(0.24d, 0.18d), 8d, 0d, default(Val)), T_243);
_ = J.M(M_world.colliders_154, N.push, ref S[636], J.O(L10, J.X(q_247, ref S[637]), J.Z(q_247, ref S[638]), 0.3d, (J.Yn(q_247, ref S[639]) + 6d)));
} } }
_ = J.M(s_239, N.add, ref S[640], M_beasts.tube_10(J.A(J.A(J.X(b_241, ref S[641]), (J.Yn(b_241, ref S[642]) + 5.7d), J.Z(b_241, ref S[643])), J.A(J.X(a_240, ref S[644]), (J.Yn(a_240, ref S[645]) + 6.4d), J.Z(a_240, ref S[646])), J.A(J.X(c_242, ref S[647]), (J.Yn(c_242, ref S[648]) + 5.7d), J.Z(c_242, ref S[649]))), J.A(0.12d, 0.12d, 0.12d), 8d, 0d, default(Val)), T_243);
{ double i_248 = 0d;
for (; (i_248 < 13d); i_248++) { { double k_249 = (i_248 / 12d);
double x_250 = (J.Xn(b_241, ref S[650]) + ((J.Xn(c_242, ref S[651]) - J.Xn(b_241, ref S[652])) * k_249));
double z_251 = (J.Zn(b_241, ref S[653]) + ((J.Zn(c_242, ref S[654]) - J.Zn(b_241, ref S[655])) * k_249));
double y_252 = (((J.Yn(b_241, ref S[656]) + ((J.Yn(c_242, ref S[657]) - J.Yn(b_241, ref S[658])) * k_249)) + 5.5d) + (Lib.Sin((k_249 * Math.PI)) * 0.55d));
_ = J.M(s_239, N.add, ref S[659], M_beasts.blade_12((Val)(1.1d), 0.5d, 0.1d, 0.9d), (J.T((i_248 % 2d)) ? 14178362d : 16050380d), J.A(x_250, y_252, z_251), J.A(Math.PI, 0d, 0d));
} } }
_ = J.M(s_239, N.mesh, ref S[660], J.Get(self, N.clay, ref S[661]), J.Get(self, N.props, ref S[662]));
_ = J.Set(self, N.hurdles, ref S[663], J.A(0.17d, 0.38d, 0.62d, 0.84d));
Val h_244 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t37 = J.It(J.Get(self, N.hurdles, ref S[664])); for (int it37 = 0; it37 < t37.n; it37++) { Val u_253 = t37.a[it37];
{ { Arr t38 = (kept327 ??= J.It(J.A((-4.2d), (-2.1d), 0d, 2.1d, 4.2d))); for (int it38 = 0; it38 < t38.n; it38++) { Val e_254 = t38.a[it38];
{ Val q_255 = J.M(self, N.on, ref S[665], u_253, e_254);
double d_256 = J.N(J.M(self, N.yawAt, ref S[666], u_253));
_ = J.M(h_244, N.add, ref S[667], M_cottage.box_17(2d, 0.95d, 1d), J.M((Val)new Three.Color(14198856d), N.multiplyScalar, ref S[668], (0.88d + (Math.Abs(J.N(e_254)) * 0.03d))), J.A(J.X(q_255, ref S[669]), (J.Yn(q_255, ref S[670]) + 0.45d), J.Z(q_255, ref S[671])), J.A(0d, d_256, 0d));
_ = J.M(M_world.colliders_154, N.push, ref S[672], J.O(L10, J.X(q_255, ref S[673]), J.Z(q_255, ref S[674]), 0.75d, (J.Yn(q_255, ref S[675]) + 0.95d)));
} } }
} } }
_ = J.M(h_244, N.mesh, ref S[676], J.Get(self, N.clay, ref S[677]), J.Get(self, N.props, ref S[678]));
_ = J.Set(self, N.car, ref S[692], J.M(J.A(0.07d, 0.11d, 0.28d, 0.32d, 0.5d, 0.55d, 0.73d, 0.94d), N.map, ref S[679], J.F2((_39, u_257, i_258) => { Val q_259 = J.M(self, N.on, ref S[680], u_257, (((J.N(i_258) % 3d) - 1d) * 3d));
Val c_260 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(c_260, N.add, ref S[681], M_beasts.lathe_11(J.A(J.A(0.02d, (-0.75d)), J.A(0.16d, (-0.3d)), J.A(0.24d, 0.25d), J.A(0.12d, 0.38d), J.A(0.01d, 0.4d)), Val.Null, 14d), 15764010d);
{ Arr t39 = (kept328 ??= J.It(J.A((-0.4d), 0d, 0.4d))); for (int it39 = 0; it39 < t39.n; it39++) { Val a_262 = t39.a[it39];
{ _ = J.M(c_260, N.add, ref S[682], M_beasts.blade_12((Val)(0.7d), 0.12d, 0.2d, 0.35d), 6987834d, J.A(0d, 0.36d, 0d), J.A(0d, (J.N(a_262) * 3d), a_262));
} } }
Val m_261 = J.M(c_260, N.mesh, ref S[683], J.Get(self, N.clay, ref S[684]), J.Get(self, N.props, ref S[685]), J.A(J.X(q_259, ref S[686]), (J.Yn(q_259, ref S[687]) + 1.5d), J.Z(q_259, ref S[688])));
_ = J.M(J.Get(m_261, N.scale, ref S[689]), N.setScalar, ref S[690], 1.5d);
_ = J.Set(m_261, N.visible, ref S[691], false);
return J.O(L16, m_261, q_259, 0d);
})));
return default(Val);
}
public static Val Wick_43_on(Val self, Val u_263, Val p40_1) { Val side_264 = J.Def(p40_1) ? p40_1 : (Val)(0d);
_ = (u_263 = (Val)((((J.N(u_263) % 1d) + 1d) % 1d)));
Val p_265 = J.M(J.Get(self, N.curve, ref S[693]), N.getPointAt, ref S[694], u_263);
Val t_266 = J.M(J.Get(self, N.curve, ref S[695]), N.getTangentAt, ref S[696], u_263);
_ = J.Set(p_265, N.x, ref S[699], (J.Xn(p_265, ref S[697]) + (J.Zn(t_266, ref S[698]) * J.N(side_264))));
_ = J.Set(p_265, N.z, ref S[702], (J.Zn(p_265, ref S[700]) - (J.Xn(t_266, ref S[701]) * J.N(side_264))));
_ = J.Set(p_265, N.y, ref S[705], M_world.groundAt_144(J.Xn(p_265, ref S[703]), J.Zn(p_265, ref S[704]), 90d));
return p_265;
}
public static Val Wick_43_yawAt(Val self, Val u_267) { Val t_268 = J.M(J.Get(self, N.curve, ref S[706]), N.getTangentAt, ref S[707], (((J.N(u_267) % 1d) + 1d) % 1d));
return (Val)(Lib.Atan2(J.Xn(t_268, ref S[708]), J.Zn(t_268, ref S[709])));
}
public static Val Wick_43_people(Val self) { Val G_269 = J.Get(self, N.G, ref S[710]);
Val spot_270 = J.Set(self, N.spot, ref S[714], J.O(L17, at_36((Val)(4.5d), (Val)(3d), default(Val)), (J.T(J.Get(J.Get(self, N.S, ref S[711]), N.flour, ref S[712])) ? J.Get(self, N.counter, ref S[713]) : at_36((Val)(17d), (Val)((-10d)), default(Val))), at_36((Val)((-6d)), (Val)(9d), default(Val)), at_36((Val)(38d), (Val)(17d), default(Val)), at_36((Val)((-9d)), (Val)((-14d)), default(Val))));
{ Arr t40 = J.Walk(spot_270); for (int it40 = 0; it40 < t40.n; it40++) { string id_271 = J.S(t40.a[it40]);
{ Val a_272 = J.SetK(J.Get(self, N.a, ref S[717]), id_271, J.New((Val)M_kin.Actor_24, id_271, J.GetK(spot_270, id_271), J.Get(G_269, N.scene, ref S[716]), "wick"));
_ = J.Set(a_272, N.yaw, ref S[726], Lib.Atan2((J.Xn(J.Get(self, N.fire, ref S[718]), ref S[719]) - J.Xn(J.Get(a_272, N.pos, ref S[720]), ref S[721])), (J.Zn(J.Get(self, N.fire, ref S[722]), ref S[723]) - J.Zn(J.Get(a_272, N.pos, ref S[724]), ref S[725]))));
if (J.T(J.Get(J.Get(self, N.S, ref S[727]), N.open, ref S[728]))) { _ = J.M(a_272, N.stand, ref S[729]);
} else { _ = J.Set(J.Get(a_272, N.model, ref S[731]), N.visible, ref S[732], false);
}
} } }
_ = J.Set(self, N.seekAt, ref S[733], Val.Null);
return default(Val);
}
public static Val Wick_43_at(Val self, Val who_273) { return (J.Eq(who_273, (Val)("juniper")) ? J.Get(J.Get(J.Get(self, N.a, ref S[734]), N.agnes, ref S[735]), N.pos, ref S[736]) : (J.NN(out Val t43, J.GetK(J.Get(self, N.a, ref S[737]), who_273)) ? J.Get(t43, N.pos, ref S[738]) : default(Val)));
}
public static Val Wick_43_named(Val self, Val who_274) { return J.GetK(NAMES_37, who_274);
}
public static Val Wick_43_call(Val self, Val who_275, Val line_276, Val p45_2) { Val secs_277 = J.Def(p45_2) ? p45_2 : (Val)(4.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[739]), N.ui, ref S[740]), N.call, ref S[741], (J.T(out Val t44, (J.NN(out Val t45, J.GetK(NAMES_37, who_275)) ? J.At(J.M(t45, N.split, ref S[742], ","), 0d) : default(Val))) ? t44 : who_275), line_276, secs_277);
return default(Val);
}
public static Val Wick_43_once(Val self, Val k_278, Val who_279, Val line_280, Val secs_281) { if (J.T(J.GetK(J.Get(self, N.said, ref S[743]), k_278))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[745]), k_278, 1d);
_ = J.M(self, N.call, ref S[746], who_279, line_280, secs_281);
return default(Val);
}
public static Val Wick_43_win(Val self, Val k_282, Val p_283) { _ = J.M(J.Get(J.Get(self, N.G, ref S[747]), N.missions, ref S[748]), N.win, ref S[749], "wick", k_282, p_283);
_ = J.M(J.Get(self, N.G, ref S[750]), N.save, ref S[751]);
return default(Val);
}
public static Val Wick_43_lines(Val self, Val id_284) { Val k_286 = default(Val);
Val S_285 = J.Get(self, N.S, ref S[752]);
k_286 = J.SetK(J.Get(self, N.said, ref S[755]), ("n" + J.S(id_284)), J.Add((J.NN(out Val t48, J.GetK(J.Get(self, N.said, ref S[754]), ("n" + J.S(id_284)))) ? t48 : (Val)((-1d))), (Val)(1d)));
Val pick_287(Val l_288) => J.At(l_288, (J.N(k_286) % J.Len(l_288)));
if (J.T(J.Get(S_285, N.night, ref S[756]))) { return pick_287(J.GetK(J.O(L17, J.A(J.A("I keep looking at that fire and thinking somebody's going to tell me off for it."), J.A("Are you off again? Have you eaten? You haven't. Sit down for a second.")), J.A(J.A("I hadn't baked in so long that I've burned one of everything. The next batch will be perfect!"), J.A("Sleep? How could I sleep when I've finally got my oven working?")), J.A(J.A("I hit eleven of those things with turnips! Eleven!"), J.A("Next year I'm going to enter the derby on a goose.")), J.A(J.A("Pudding slept through the whole fight. That's so typical of her."), J.A("I think Pudding likes you more than me. It's all right. I'd like you more too.")), J.A(J.A("Mo's opened the good jar of plums! We only do that on very special days."), J.A("Come and sit on our roof with us one evening. It's got the best view in the village."))), id_284));
}
return J.GetK(J.O(L17, pick_287(J.A(J.A("Ring that bell when you're ready, and don't let the bonfire go out. That's all there is to it. I say that as if it's nothing.", "It'll go better on a full stomach, mind you. Tully needs flour. Gus needs his pig. And Fitch needs tiring out."), J.A("Juniper used to tie that balloon to my clothesline. I lost three good sheets."))), (J.T(J.Get(S_285, N.flour, ref S[757])) ? pick_287(J.A(J.A("Try the one with the seeds on top. Go on, it's free. Take two, in case you drop one."), J.A("The whole valley could smell that bread! That's how we'll get everybody to come back home."))) : J.A("My bakery's right up on that cliff, because my grandfather liked the view and never thought about how he'd get the flour up there.", "The mill's on the other hill. Use some wind to get the sails turning, and the sacks of flour will slide down the chute.", "If you park the balloon at the bottom of the chute, you could catch them and fly them up to me. Would you do that?")), (J.T(J.Get(S_285, N.seek, ref S[758])) ? pick_287(J.A(J.A("You're really good at hide-and-seek, for a grown-up!"), J.A("Juniper showed me that hiding place on the roof. She's still better at this than you, though."))) : Val.Null), (!J.T(J.Get(S_285, N.pig, ref S[759])) ? J.A("My pig's called Pudding. Don't chase her, she'll only run faster. I've tried it.", "Actually, all right, you'll have to chase her. Just hold on tight once you're on!") : (J.T(J.Get(S_285, N.derby, ref S[760])) ? pick_287(J.A(J.A("She keeps showing everyone her winner's ribbon. She's so proud of it."), J.A("We can race again whenever you like. I don't even mind losing. It's fun!", "race"))) : J.A("It's two laps. Jump over the hay bales, don't run through them, and grab the carrots if you see any. They make her faster.", "Watch out for Agnes. She's won nine years in a row, and she'll tell you all about it.", "race"))), pick_287(J.A(J.A("We've lived two doors apart this whole time, and I never knew if she was all right in there. I should've just knocked."), J.A("Mo says the hot air from that chimney is strong enough to lift a cow. I haven't asked how Mo found that out."), J.A("You can see the mill from our roof. You can see everything from our roof, actually. It's great for finding out what the neighbors are up to.")))), id_284);
}
public static Val Wick_43_talk(Val self, Val id_289) { Val race_292 = default(Val);
Val G_290 = J.Get(self, N.G, ref S[761]);
Val l_291 = J.M(self, N.lines, ref S[762], id_289);
if ((J.Eq(id_289, (Val)("fitch")) && !J.T(l_291))) { _ = J.M(J.Get(G_290, N.ui, ref S[763]), N.say, ref S[764], "Fitch", J.A("I've had to stay indoors where Mom can see me for three whole years. That was the rule.", "So now I'm going to hide where nobody can see me! Count to ten, and then come and find me!"), J.F0((_51) => J.M(self, N.hide, ref S[765], 0d)));
return default(Val);
}
race_292 = J.M(l_291, N.includes, ref S[766], "race");
_ = J.M(J.Get(G_290, N.ui, ref S[767]), N.say, ref S[768], J.GetK(NAMES_37, id_289), J.M(l_291, N.filter, ref S[769], J.F1((_52, x_293) => (Val)(!J.Eq(x_293, (Val)("race"))))), J.F0((_53) => { if (J.T(race_292)) { _ = J.M(self, N.startRace, ref S[770]);
}
return default(Val);
}));
return default(Val);
}
public static Val Wick_43_interact(Val self, Val p_294) { Val G_295 = J.Get(self, N.G, ref S[771]);
Val S_296 = J.Get(self, N.S, ref S[772]);
Val b_297 = J.M(J.Get(self, N.balloon, ref S[773]), N.interact, ref S[774], p_294);
if (J.T(b_297)) { return b_297;
}
if ((((!J.Eq(J.Get(G_295, N.level, ref S[775]), (Val)("wick")) || !J.T(J.Get(S_296, N.open, ref S[776]))) || J.T(J.Get(self, N.race, ref S[777]))) || J.T(J.Get(self, N.nightOn, ref S[778])))) { return Val.Null;
}
if (J.T(J.Get(self, N.seekAt, ref S[779]))) { if ((J.N(J.M(p_294, N.distanceTo, ref S[784], J.Get(J.Get(J.Get(self, N.a, ref S[785]), N.fitch, ref S[786]), N.pos, ref S[787]))) < 3d)) { return J.O(L18, "<span class=\"btn x\">X</span> Found you", J.F0((_55) => J.M(self, N.found, ref S[788])));
}
}
if ((!J.T(J.Get(S_296, N.night, ref S[789])) && (J.N(J.M(p_294, N.distanceTo, ref S[792], J.Get(self, N.bellAt, ref S[793]))) < 3d))) { return J.O(L18, "<span class=\"btn x\">X</span> Ring the bell", J.F0((_56) => J.M(self, N.startNight, ref S[794])));
}
{ Arr t49 = J.Walk(J.Get(self, N.a, ref S[795])); for (int it49 = 0; it49 < t49.n; it49++) { string id_298 = J.S(t49.a[it49]);
{ Val a_299 = J.GetK(J.Get(self, N.a, ref S[796]), id_298);
if (((id_298 == "fitch") && J.T(J.Get(self, N.seekAt, ref S[797])))) { continue;
}
if ((J.T(J.Get(J.Get(a_299, N.model, ref S[798]), N.visible, ref S[799])) && (J.N(J.M(p_294, N.distanceTo, ref S[802], J.Get(a_299, N.pos, ref S[803]))) < 3.2d))) { return J.O(L18, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.GetK(NAMES_37, id_298), N.split, ref S[804], ","), 0d))), J.F0((_57) => J.M(self, N.talk, ref S[805], id_298)));
}
} } }
return Val.Null;
}
public static Val Wick_43_light(Val self, Val h_300) { Val G_301 = J.Get(self, N.G, ref S[806]);
if (J.T(J.Get(J.Get(h_300, N.lamp, ref S[807]), N.lit, ref S[808]))) { return default(Val);
}
_ = J.Set(J.Get(h_300, N.lamp, ref S[810]), N.lit, ref S[811], true);
_ = J.Set(J.Get(h_300, N.lamp, ref S[813]), N.grow, ref S[814], 0d);
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[818]), N.chim, ref S[819]), J.Get(h_300, N.i, ref S[817]), 1d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.bell_26((J.T(out Val t53, J.At(J.A(0d, 4d, 7d, 12d, 16d, 19d), (J.N(J.M(J.Get(J.Get(self, N.S, ref S[820]), N.chim, ref S[821]), N.reduce, ref S[822], J.F2((_59, a_302, c_303) => J.Add(a_302, c_303)), 0d)) - 1d))) ? t53 : (Val)(0d)), 0.7d);
_ = J.M(G_301, N.shake, ref S[823], 0.15d);
_ = M_fx.burst_22(J.Get(h_300, N.top, ref S[824]), J.O(L19, 60d, 16756832d, 8d, 1.2d, 0.6d, 6d));
_ = J.M(self, N.call, ref S[825], J.Get(h_300, N.who, ref S[826]), J.Get(h_300, N.yes, ref S[827]), 4d);
_ = J.M(G_301, N.save, ref S[828]);
if (J.T(J.M(J.Get(J.Get(self, N.S, ref S[829]), N.chim, ref S[830]), N.every, ref S[831], Lib.g_Boolean))) { _ = J.Set(self, N.openT, ref S[832], 4.2d);
}
return default(Val);
}
public static Val Wick_43_open(Val self) { Val G_304 = default(Val);
G_304 = J.Get(self, N.G, ref S[833]);
_ = J.Set(J.Get(self, N.S, ref S[835]), N.open, ref S[836], 1d);
_ = J.Set(J.Get(self, N.heart, ref S[838]), N.awake, ref S[839], true);
_ = J.Set(J.Get(self, N.sack, ref S[841]), N.visible, ref S[842], false);
{ Arr t57 = J.Walk(J.Get(self, N.a, ref S[843])); for (int it57 = 0; it57 < t57.n; it57++) { string id_306 = J.S(t57.a[it57]);
{ _ = J.Set(J.Get(J.GetK(J.Get(self, N.a, ref S[846]), id_306), N.model, ref S[847]), N.visible, ref S[848], true);
_ = J.M(J.GetK(J.Get(self, N.a, ref S[849]), id_306), N.stand, ref S[850]);
_ = J.M(J.GetK(J.Get(self, N.a, ref S[851]), id_306), N.play, ref S[852], "Cheer", true);
} } }
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(G_304, N.shake, ref S[853], 0.3d);
{ Arr t59 = J.It(J.Get(self, N.homes, ref S[854])); for (int it59 = 0; it59 < t59.n; it59++) { Val h_307 = t59.a[it59];
{ _ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[855], J.Get(h_307, N.door, ref S[856])), N.setY, ref S[857], (J.Yn(J.Get(h_307, N.door, ref S[858]), ref S[859]) + 1.4d)), J.O(L20, 30d, 16767120d, 5d, 1d, 0.5d));
} } }
_ = J.M(G_304, N.save, ref S[860]);
{ Arr t60 = J.It(J.Get(self, N.foes, ref S[861])); for (int it60 = 0; it60 < t60.n; it60++) { Val g_308 = t60.a[it60];
{ if ((!J.T(J.Get(g_308, N.dead, ref S[862])) && (Lib.Hypot((J.Xn(J.Get(g_308, N.pos, ref S[871]), ref S[872]) - J.Xn(J.Get(self, N.fire, ref S[873]), ref S[874])), (J.Zn(J.Get(g_308, N.pos, ref S[875]), ref S[876]) - J.Zn(J.Get(self, N.fire, ref S[877]), ref S[878]))) < 46d))) { _ = J.M(g_308, N.die, ref S[879], G_304, true);
}
} } }
Val done_305 = J.F0((_61) => { _ = J.M(J.Get(G_304, N.ui, ref S[880]), N.banner, ref S[881], "the doors are open", "Highwick", "Five people and a pig, all outside at last");
_ = J.M(self, N.win, ref S[882], "doors", at_36((Val)(2.5d), (Val)(9d), default(Val)));
_ = Lib.setTimeout(J.F0((_62) => { if ((!J.T(J.Get(J.Get(self, N.S, ref S[883]), N.night, ref S[884])) && J.Eq(J.Get(G_304, N.level, ref S[885]), (Val)("wick")))) { _ = J.M(J.Get(G_304, N.ui, ref S[886]), N.objective, ref S[887], "Help out, or ring the bell when you're ready", 12d);
}
return default(Val);
}), 6000d);
return default(Val);
});
_ = J.M(J.Get(G_304, N.story, ref S[888]), N.scene, ref S[889], J.A(J.A("agnes", "Fitch, shut that door! You'll let the dark in!", "No. Leave it. I'd forgotten what the air smells like."), J.A("fitch", "You came in the balloon! Is Juniper with you?"), J.A("agnes", "No, honey.", "We put all the fires out so the dark wouldn't see us. Somebody passing through told us it'd be safer. Well, it's seen us now.", "It'll come tonight. So we'll have one big fire, and everybody around it. Ring that bell when you're ready."), J.A("gus", "Sorry, but has anybody seen my pig?")), done_305);
return default(Val);
}
public static Val Wick_43_tamed(Val self) { Val G_309 = J.Get(self, N.G, ref S[890]);
_ = J.Set(J.Get(self, N.S, ref S[892]), N.pig, ref S[893], 1d);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = J.M(self, N.call, ref S[894], "gus", "You stopped her! Nobody's ever stopped her before! She must really like you!", 5d);
_ = J.M(J.Get(G_309, N.ui, ref S[895]), N.hint, ref S[896], "Pudding is yours to ride. <span class=\"btn a\">A</span> jumps, <span class=\"btn\">B</span> hops off.", 8d);
_ = J.M(self, N.win, ref S[897], "pig", J.M(J.M(J.Get(J.Get(self, N.pig, ref S[898]), N.pos, ref S[899]), N.clone, ref S[900]), N.add, ref S[901], J.M(v_32, N.set, ref S[902], 3d, 0.5d, 0d)));
return default(Val);
}
public static Val Wick_43_spots(Val self) { Val m_310 = J.Get(M_world.WICK_117, N.mill, ref S[903]);
Val b_311 = J.Get(M_world.WICK_117, N.bluff, ref S[904]);
Val h_312 = J.At(J.Get(self, N.homes, ref S[905]), 2d);
Val r_313 = J.M(h_312, N.w, ref S[906], 0d, (M_cottage.RIDGE_13 + 0.1d), 0d);
return J.A(J.A(at_36((Val)((J.Xn(m_310, ref S[907]) - 5d)), (Val)((J.Zn(m_310, ref S[908]) - 4d)), default(Val)), "You're getting warmer! And I'm definitely not behind the mill!"), J.A(at_36((Val)((J.Xn(b_311, ref S[909]) + 9d)), (Val)((J.Zn(b_311, ref S[910]) + 9.5d)), default(Val)), "You'll never get up here! It took me ages!"), J.A((Val)new Three.Vector3(J.X(r_313, ref S[911]), J.Y(r_313, ref S[912]), J.Z(r_313, ref S[913])), "I can see the top of your head from here!"));
}
public static Val Wick_43_hide(Val self, Val k_314) { Val t62 = J.GetK(J.M(self, N.spots, ref S[914]), k_314);
Val p_315 = J.At(t62, 0d);
Val l_316 = J.At(t62, 1d);
Val f_317 = J.Get(J.Get(self, N.a, ref S[915]), N.fitch, ref S[916]);
_ = J.Set(self, N.seekAt, ref S[917], J.O(L21, k_314, l_316, 0d));
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[918], J.Get(f_317, N.pos, ref S[919])), N.setY, ref S[920], (J.Yn(J.Get(f_317, N.pos, ref S[921]), ref S[922]) + 1d)), J.O(L20, 26d, 16769184d, 5d, 0.5d, 0.5d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
if (J.T(J.Get(f_317, N.col, ref S[923]))) { double i_318 = J.N(J.M(M_world.colliders_154, N.indexOf, ref S[924], J.Get(f_317, N.col, ref S[925])));
if ((i_318 >= 0d)) { _ = J.M(M_world.colliders_154, N.splice, ref S[926], i_318, 1d);
}
_ = J.Set(f_317, N.col, ref S[927], Val.Null);
}
_ = J.M(J.Get(f_317, N.pos, ref S[928]), N.copy, ref S[929], p_315);
_ = J.M(J.Get(J.Get(f_317, N.model, ref S[930]), N.position, ref S[931]), N.copy, ref S[932], p_315);
_ = J.M(J.Get(J.Get(self, N.G, ref S[933]), N.ui, ref S[934]), N.objective, ref S[935], (J.T(k_314) ? string.Concat("Fitch is hiding again &nbsp; ", J.S(k_314), " / 3") : "Find Fitch"), 8d);
if (J.T(k_314)) { _ = J.M(self, N.call, ref S[936], "fitch", J.GetK(J.A("", "Let's play again! I'm going to hide somewhere even higher!", "One more time! This is my best hiding place!"), k_314), 4d);
}
return default(Val);
}
public static Val Wick_43_found(Val self) { Val f_320 = default(Val);
Val k_319 = J.Get(J.Get(self, N.seekAt, ref S[937]), N.k, ref S[938]);
f_320 = J.Get(J.Get(self, N.a, ref S[939]), N.fitch, ref S[940]);
_ = J.M(f_320, N.play, ref S[941], "Cheer", true);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
if ((J.N(k_319) < 2d)) { _ = J.M(self, N.hide, ref S[942], J.Add(k_319, (Val)(1d)));
return default(Val);
}
_ = J.Set(self, N.seekAt, ref S[943], Val.Null);
_ = J.Set(J.Get(self, N.S, ref S[945]), N.seek, ref S[946], 1d);
_ = J.M(self, N.call, ref S[947], "fitch", "That's the spot where Juniper always beat me!", 5d);
_ = J.M(self, N.win, ref S[948], "seek", J.M(J.M(J.Get(f_320, N.pos, ref S[949]), N.clone, ref S[950]), N.add, ref S[951], J.M(v_32, N.set, ref S[952], 1.5d, 0.2d, 1d)));
_ = Lib.setTimeout(J.F0((_67) => { _ = J.M(J.Get(f_320, N.pos, ref S[953]), N.copy, ref S[954], J.Get(J.Get(self, N.spot, ref S[955]), N.fitch, ref S[956]));
return default(Val);
}), 9000d);
return default(Val);
}
public static Val Wick_43_grind(Val self, Val dt_321) { Val G_322 = J.Get(self, N.G, ref S[957]);
Val b_323 = J.Get(self, N.balloon, ref S[958]);
Val m_324 = J.At(J.Get(b_323, N.moor, ref S[959]), 2d);
if ((J.Gn(self, N.grindT, ref S[961]) <= 0d)) { return default(Val);
}
_ = J.Set(self, N.grindT, ref S[963], (J.Gn(self, N.grindT, ref S[962]) - J.N(dt_321)));
_ = J.Set(self, N.sackT, ref S[965], ((J.NN(out Val t64, J.Get(self, N.sackT, ref S[964])) ? J.N(t64) : 1.4d) - J.N(dt_321)));
if (((!J.T(J.Get(J.Get(self, N.S, ref S[966]), N.open, ref S[967])) || J.T(J.Get(J.Get(self, N.S, ref S[968]), N.flour, ref S[969]))) || (J.Gn(self, N.sackT, ref S[971]) > 0d))) { return default(Val);
}
_ = J.Set(self, N.sackT, ref S[972], 1.7d);
if ((((Lib.Hypot((J.Xn(J.Get(b_323, N.pos, ref S[981]), ref S[982]) - J.Xn(J.Get(m_324, N.pos, ref S[983]), ref S[984])), (J.Zn(J.Get(b_323, N.pos, ref S[985]), ref S[986]) - J.Zn(J.Get(m_324, N.pos, ref S[987]), ref S[988]))) < 6d) && (J.Yn(J.Get(b_323, N.pos, ref S[993]), ref S[994]) < (J.Yn(J.Get(m_324, N.pos, ref S[995]), ref S[996]) + 3d))) && !J.T(J.Get(b_323, N.going, ref S[997])))) { if ((J.N(J.Get(self, N.cargo, ref S[999])) < 3d)) { _ = J.Set(self, N.fly, ref S[1002], J.O(L22, 0d, J.M(J.Get(self, N.chute, ref S[1000]), N.clone, ref S[1001])));
}
} else { _ = J.M(self, N.once, ref S[1003], "noload", "Tully", "There goes a sack! Quick, get the balloon underneath it!", 5d);
}
return default(Val);
}
public static Val Wick_43_load(Val self, Val n_325) { _ = J.Set(self, N.cargo, ref S[1004], n_325);
_ = J.Set(J.Get(self, N.balloon, ref S[1006]), N.weight, ref S[1007], n_325);
_ = J.M(J.Get(self, N.sacks, ref S[1008]), N.forEach, ref S[1009], J.F2((_70, s_326, i_327) => { _ = J.Set(s_326, N.visible, ref S[1010], J.Lt(i_327, n_325));
return default(Val);
}));
return default(Val);
}
public static Val Wick_43_carry(Val self, Val dt_328) { Val G_329 = J.Get(self, N.G, ref S[1011]);
Val b_330 = J.Get(self, N.balloon, ref S[1012]);
if (J.T(J.Get(self, N.fly, ref S[1013]))) { Val f_331 = J.Get(self, N.fly, ref S[1014]);
_ = J.Set(f_331, N.t, ref S[1016], J.Add(J.Get(f_331, N.t, ref S[1015]), (Val)((J.N(dt_328) / 0.8d))));
_ = J.M(J.M(v_32, N.copy, ref S[1017], J.Get(f_331, N.a, ref S[1018])), N.lerp, ref S[1019], J.Get(b_330, N.pos, ref S[1020]), J.Get(f_331, N.t, ref S[1021]));
_ = J.Set(v_32, N.y, ref S[1024], (J.Yn(v_32, ref S[1022]) + (Lib.Sin((J.N(J.Get(f_331, N.t, ref S[1023])) * Math.PI)) * 1.5d)));
if (!J.T(J.Get(self, N.loose, ref S[1025]))) { _ = J.Set(self, N.loose, ref S[1029], J.M(sackShape_45(1d), N.mesh, ref S[1026], J.Get(self, N.clay, ref S[1027]), J.Get(self, N.props, ref S[1028])));
}
_ = J.Set(J.Get(self, N.loose, ref S[1031]), N.visible, ref S[1032], true);
_ = J.M(J.Get(J.Get(self, N.loose, ref S[1033]), N.position, ref S[1034]), N.copy, ref S[1035], v_32);
_ = J.Set(J.Get(J.Get(self, N.loose, ref S[1039]), N.rotation, ref S[1040]), N.x, ref S[1041], (J.N(J.Get(f_331, N.t, ref S[1038])) * 9d));
if ((J.N(J.Get(f_331, N.t, ref S[1043])) >= 1d)) { _ = J.Set(J.Get(self, N.loose, ref S[1045]), N.visible, ref S[1046], false);
_ = J.Set(self, N.fly, ref S[1047], Val.Null);
_ = J.M(self, N.load, ref S[1048], J.Add(J.Get(self, N.cargo, ref S[1049]), (Val)(1d)));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.Get(b_330, N.pos, ref S[1050]), J.O(L20, 18d, 16314592d, 3d, 0.8d, 0.6d));
_ = J.M(J.Get(G_329, N.ui, ref S[1051]), N.hint, ref S[1052], string.Concat("Flour aboard &nbsp; ", J.S(J.Get(self, N.cargo, ref S[1053])), " / 3"), 3d);
if (J.Eq(J.Get(self, N.cargo, ref S[1054]), (Val)(3d))) { _ = J.M(self, N.call, ref S[1055], "Tully", "That's all three sacks! She'll be heavy now, so keep that fire burning!", 6d);
}
}
}
if ((J.T(J.Get(self, N.cargo, ref S[1056])) && !J.T(J.Get(J.Get(self, N.S, ref S[1057]), N.flour, ref S[1058])))) { Val pad_332 = J.Get(J.At(J.Get(b_330, N.moor, ref S[1059]), 3d), N.pos, ref S[1060]);
if (((Lib.Hypot((J.Xn(J.Get(b_330, N.pos, ref S[1067]), ref S[1068]) - J.Xn(pad_332, ref S[1069])), (J.Zn(J.Get(b_330, N.pos, ref S[1070]), ref S[1071]) - J.Zn(pad_332, ref S[1072]))) < 12d) && (J.Yn(J.Get(b_330, N.pos, ref S[1076]), ref S[1077]) < (J.Yn(pad_332, ref S[1078]) + 2.2d)))) { if ((J.N(J.Get(self, N.cargo, ref S[1080])) < 3d)) { _ = J.M(self, N.once, ref S[1081], "short", "Tully", "You're not finished yet, I need three sacks. Trust me, counting sacks is most of my job.", 5d);
return default(Val);
}
_ = J.M(self, N.load, ref S[1082], 0d);
_ = J.Set(J.Get(self, N.S, ref S[1084]), N.flour, ref S[1085], 1d);
_ = J.Set(J.Get(self, N.oven, ref S[1087]), N.lit, ref S[1088], true);
_ = J.Set(J.Get(self, N.oven, ref S[1090]), N.grow, ref S[1091], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
Val t_333 = J.Get(J.Get(self, N.a, ref S[1092]), N.tully, ref S[1093]);
if (J.T(J.Get(t_333, N.col, ref S[1094]))) { _ = J.M(M_world.colliders_154, N.splice, ref S[1095], J.M(M_world.colliders_154, N.indexOf, ref S[1096], J.Get(t_333, N.col, ref S[1097])), 1d);
_ = J.Set(t_333, N.col, ref S[1098], Val.Null);
}
_ = J.M(t_333, N.stand, ref S[1099], J.Get(self, N.counter, ref S[1100]));
_ = J.M(t_333, N.play, ref S[1101], "Cheer", true);
_ = J.M(self, N.call, ref S[1102], "tully", "Watch out, everyone! First fresh bread in three years, coming through!", 6d);
_ = J.M(J.Get(G_329, N.ui, ref S[1103]), N.hint, ref S[1104], "Tully's packed you a lunch. If you run out of hearts, it'll bring you back once.", 9d);
_ = J.M(self, N.win, ref S[1105], "flour", J.M(J.M(v2_33, N.copy, ref S[1106], pad_332), N.add, ref S[1107], J.M(v_32, N.set, ref S[1108], (-3d), 0.4d, (-3d))));
}
}
return default(Val);
}
public static Val Wick_43_lunch(Val self) { Val G_334 = J.Get(self, N.G, ref S[1109]);
Val S_335 = J.Get(self, N.S, ref S[1110]);
if ((!J.T(J.Get(S_335, N.flour, ref S[1111])) || ((J.T(out double t74, J.Gn(S_335, N.lunchT, ref S[1115])) ? t74 : 0d) > (J.T(out double t75, J.Gn(J.Get(G_334, N.state, ref S[1116]), N.playSecs, ref S[1117])) ? t75 : 0d)))) { return (Val)(false);
}
_ = J.Set(S_335, N.lunchT, ref S[1120], ((J.T(out double t76, J.Gn(J.Get(G_334, N.state, ref S[1118]), N.playSecs, ref S[1119])) ? t76 : 0d) + 180d));
Val pl_336 = J.Get(G_334, N.player, ref S[1121]);
_ = J.Set(pl_336, N.hp, ref S[1123], Lib.Min(J.Gn(pl_336, N.maxHp, ref S[1122]), 2d));
_ = J.Set(pl_336, N.iframes, ref S[1125], Lib.Max(J.Gn(pl_336, N.iframes, ref S[1124]), 2d));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[1126], J.Get(pl_336, N.pos, ref S[1127])), N.setY, ref S[1128], (J.Yn(J.Get(pl_336, N.pos, ref S[1129]), ref S[1130]) + 1d)), J.O(L20, 40d, 16767120d, 5d, 0.9d, 0.5d));
_ = J.M(J.Get(G_334, N.ui, ref S[1131]), N.hint, ref S[1132], "You eat Tully's lunch. It's still warm!", 5d);
return (Val)(true);
}
public static Val Wick_43_startRace(Val self) { Val G_337 = default(Val);
G_337 = J.Get(self, N.G, ref S[1133]);
Val P_338 = J.Get(self, N.pig, ref S[1134]);
if (!J.Eq(J.Get(P_338, N.state, ref S[1135]), (Val)("tame"))) { return default(Val);
}
_ = J.M(J.Get(G_337, N.ui, ref S[1136]), N.fadeTo, ref S[1137], 1d, 0.4d);
if (!J.T(J.Get(self, N.rivals, ref S[1138]))) { _ = J.Set(self, N.rivals, ref S[1144], J.M(J.A(J.A("agnes", 14207160d, 4866112d, 5d, 1.02d), J.A("fitch", 16041120d, 16052456d, 3d, 0.965d), J.A("gus", 10119770d, 5913140d, 7d, 0.93d)), N.map, ref S[1139], J.F2((_74, p74_0, i_345) => { Val id_340 = J.At(p74_0, 0d);
Val col_341 = J.At(p74_0, 1d);
Val spot_342 = J.At(p74_0, 2d);
Val seed_343 = J.At(p74_0, 3d);
Val k_344 = J.At(p74_0, 4d);
Val g_346 = J.New((Val)M_pig.Pig_20, G_337, J.M(self, N.on, ref S[1140], 0.99d, (((J.N(i_345) - 1d) * 2.6d) + 1.3d)), "wick", J.O(L23, col_341, spot_342, seed_343, "race"));
_ = J.Set(g_346, N.racing, ref S[1141], true);
_ = M_levels.placeNew_13(J.Get(J.Get(g_346, N.shape, ref S[1142]), N.g, ref S[1143]));
return J.O(L24, id_340, g_346, k_344, J.GetK(J.A((-4.2d), (-1.6d), 4d), i_345));
})));
}
_ = J.Set(self, N.race, ref S[1145], J.O(L25, (-3.6d), 0d, Val.Null, 4d, 0d));
Val a_339 = J.M(self, N.on, ref S[1146], 0.985d, 1.2d);
_ = J.M(J.Get(P_338, N.pos, ref S[1147]), N.copy, ref S[1148], a_339);
_ = J.Set(P_338, N.yaw, ref S[1150], J.M(self, N.yawAt, ref S[1149], 0.985d));
_ = J.Set(P_338, N.sp, ref S[1151], 0d);
_ = J.Set(P_338, N.air, ref S[1152], false);
_ = J.Set(P_338, N.locked, ref S[1153], true);
if (!J.T(J.Get(P_338, N.on, ref S[1154]))) { _ = J.M(J.Get(G_337, N.player, ref S[1155]), N.teleport, ref S[1156], J.M(J.M(v_32, N.copy, ref S[1157], a_339), N.setY, ref S[1158], (J.Yn(a_339, ref S[1159]) + 1.6d)), J.Get(P_338, N.yaw, ref S[1160]));
_ = J.M(P_338, N.mount, ref S[1161], true);
} else { _ = J.Set(P_338, N.seat, ref S[1168], J.M(J.M(J.M(J.Get(J.Get(G_337, N.player, ref S[1162]), N.pos, ref S[1163]), N.copy, ref S[1164], a_339), N.setY, ref S[1165], (J.Yn(a_339, ref S[1166]) + 1.6d)), N.clone, ref S[1167]));
}
if (J.NN(out Val t77, J.Get(G_337, N.snapYaw, ref S[1169]))) { _ = J.CS(t77, G_337, (J.Gn(P_338, N.yaw, ref S[1170]) + Math.PI)); }
_ = J.M(J.Get(self, N.rivals, ref S[1171]), N.forEach, ref S[1172], J.F1((_75, r_347) => { _ = J.Set(r_347, N.u, ref S[1173], (-0.015d));
_ = J.Set(r_347, N.hop, ref S[1174], 0d);
_ = J.Set(J.Get(J.Get(J.Get(r_347, N.g, ref S[1178]), N.shape, ref S[1179]), N.g, ref S[1180]), N.visible, ref S[1181], true);
Val A_348 = J.GetK(J.Get(self, N.a, ref S[1182]), J.Get(r_347, N.id, ref S[1183]));
if (J.T(J.Get(A_348, N.col, ref S[1184]))) { _ = J.M(M_world.colliders_154, N.splice, ref S[1185], J.M(M_world.colliders_154, N.indexOf, ref S[1186], J.Get(A_348, N.col, ref S[1187])), 1d);
_ = J.Set(A_348, N.col, ref S[1188], Val.Null);
}
_ = J.M(A_348, N.play, ref S[1189], "Sit_Chair_Idle");
_ = J.Set(A_348, N.watch, ref S[1190], false);
return default(Val);
}));
{ Arr t79 = J.It(J.Get(self, N.car, ref S[1191])); for (int it79 = 0; it79 < t79.n; it79++) { Val c_349 = t79.a[it79];
{ _ = J.Set(c_349, N.t, ref S[1192], 0d);
} } }
_ = J.M(J.Get(G_337, N.ui, ref S[1193]), N.fadeTo, ref S[1194], 0d, 0.5d);
return default(Val);
}
public static Val Wick_43_raceStep(Val self, Val dt_350) { Val R_352 = default(Val);
Val G_351 = J.Get(self, N.G, ref S[1195]);
R_352 = J.Get(self, N.race, ref S[1196]);
Val P_353 = J.Get(self, N.pig, ref S[1197]);
Val before_354 = J.Get(R_352, N.t, ref S[1198]);
_ = J.Set(R_352, N.t, ref S[1200], J.Add(J.Get(R_352, N.t, ref S[1199]), dt_350));
{ Arr t80 = (kept329 ??= J.It(J.A(3d, 2d, 1d))); for (int it80 = 0; it80 < t80.n; it80++) { Val k_362 = t80.a[it80];
{ if (((J.N(before_354) < (-J.N(k_362))) && (J.N(J.Get(R_352, N.t, ref S[1202])) >= (-J.N(k_362))))) { _ = J.M(J.Get(G_351, N.ui, ref S[1203]), N.objective, ref S[1204], Lib.String(k_362), 0.9d);
_ = M_audio.bell_26((Val)((-5d)), 0.6d);
}
} } }
if (((J.N(before_354) < 0d) && (J.N(J.Get(R_352, N.t, ref S[1206])) >= 0d))) { _ = J.M(J.Get(G_351, N.ui, ref S[1207]), N.objective, ref S[1208], "Go!", 1.4d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.Set(P_353, N.locked, ref S[1209], false);
}
if ((!J.T(J.Get(P_353, N.on, ref S[1210])) && (J.N(J.Get(R_352, N.t, ref S[1212])) > 0d))) { _ = J.Set(R_352, N.@out, ref S[1214], J.Add(J.Get(R_352, N.@out, ref S[1213]), dt_350));
if ((J.N(J.Get(R_352, N.@out, ref S[1216])) > 5d)) { return J.M(self, N.endRace, ref S[1217], 0d);
}
if (((J.N(J.Get(R_352, N.@out, ref S[1219])) > 0.2d) && (J.N(J.Get(R_352, N.@out, ref S[1221])) < 0.3d))) { _ = J.M(J.Get(G_351, N.ui, ref S[1222]), N.hint, ref S[1223], "Quick, get back on her!", 3d);
}
if (((J.N(J.M(J.Get(P_353, N.pos, ref S[1228]), N.distanceTo, ref S[1229], J.Get(J.Get(G_351, N.player, ref S[1230]), N.pos, ref S[1231]))) < 2.6d) && (J.N(J.Get(R_352, N.@out, ref S[1233])) > 0.8d))) { _ = J.M(P_353, N.mount, ref S[1234], true);
_ = J.Set(R_352, N.@out, ref S[1235], 0d);
}
} else { _ = J.Set(R_352, N.@out, ref S[1236], 0d);
}
double best_355 = 0d;
double bd_356 = 1000000000d;
double n_357 = J.Len(J.Get(self, N.pts, ref S[1237]));
{ double i_363 = 0d;
for (; (i_363 < n_357); i_363++) { { Val q_364 = J.At(J.Get(self, N.pts, ref S[1238]), i_363);
double d_365 = (Math.Pow((J.Xn(q_364, ref S[1239]) - J.Xn(J.Get(P_353, N.pos, ref S[1240]), ref S[1241])), 2d) + Math.Pow((J.Zn(q_364, ref S[1242]) - J.Zn(J.Get(P_353, N.pos, ref S[1243]), ref S[1244])), 2d));
if ((d_365 < bd_356)) { _ = (bd_356 = d_365);
_ = (best_355 = i_363);
}
} } }
double u_358 = (best_355 / n_357);
if (J.Eq(J.Get(R_352, N.last, ref S[1245]), Val.Null)) { _ = J.Set(R_352, N.last, ref S[1246], u_358);
_ = J.Set(R_352, N.prog, ref S[1247], ((u_358 > 0.5d) ? (u_358 - 1d) : u_358));
}
double du_359 = ((((u_358 - J.N(J.Get(R_352, N.last, ref S[1248]))) + 1.5d) % 1d) - 0.5d);
if (((Math.Abs(du_359) < 0.08d) && (bd_356 < (18d * 18d)))) { _ = J.Set(R_352, N.prog, ref S[1250], (J.Gn(R_352, N.prog, ref S[1249]) + du_359));
_ = J.Set(R_352, N.last, ref S[1251], u_358);
} else if ((bd_356 > (22d * 22d))) { _ = J.M(J.Get(G_351, N.ui, ref S[1252]), N.hint, ref S[1253], "You've gone off the track! It's back that way!", 1.5d);
}

double place_360 = 1d;
{ Arr t81 = J.It(J.Get(self, N.rivals, ref S[1254])); for (int it81 = 0; it81 < t81.n; it81++) { Val r_366 = t81.a[it81];
{ if ((J.N(J.Get(R_352, N.t, ref S[1256])) > 0d)) { double gap_370 = (J.Gn(R_352, N.prog, ref S[1257]) - J.N(J.Get(r_366, N.u, ref S[1258])));
double sp_371 = ((((15.1d + Lib.Max((-2.6d), Lib.Min(2d, (gap_370 * 26d)))) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1259])) * 0.7d)), J.Get(r_366, N.side, ref S[1260])))) * 1.1d)) * J.N(J.Get(r_366, N.k, ref S[1261]))) * Lib.Min(1d, (J.N(J.Get(R_352, N.t, ref S[1262])) / 1.6d)));
_ = J.Set(r_366, N.u, ref S[1265], J.Add(J.Get(r_366, N.u, ref S[1263]), (Val)(((sp_371 * J.N(dt_350)) / J.Gn(self, N.len, ref S[1264])))));
_ = J.Set(J.Get(r_366, N.g, ref S[1267]), N.sp, ref S[1268], sp_371);
} else { _ = J.Set(J.Get(r_366, N.g, ref S[1270]), N.sp, ref S[1271], 0d);
}
double f_367 = (((J.N(J.Get(r_366, N.u, ref S[1272])) % 1d) + 1d) % 1d);
{ Arr t84 = J.It(J.Get(self, N.hurdles, ref S[1273])); for (int it84 = 0; it84 < t84.n; it84++) { Val h_372 = t84.a[it84];
{ double d_373 = ((J.N(h_372) - f_367) * J.Gn(self, N.len, ref S[1274]));
if ((((d_373 > 0d) && (d_373 < 4.5d)) && !J.T(J.Get(r_366, N.hop, ref S[1275])))) { _ = J.Set(r_366, N.hop, ref S[1276], 0.001d);
}
} } }
if (J.T(J.Get(r_366, N.hop, ref S[1277]))) { _ = J.Set(r_366, N.hop, ref S[1279], J.Add(J.Get(r_366, N.hop, ref S[1278]), dt_350));
if ((J.N(J.Get(r_366, N.hop, ref S[1281])) > 0.62d)) { _ = J.Set(r_366, N.hop, ref S[1282], 0d);
}
}
Val q_368 = J.M(self, N.on, ref S[1283], J.Get(r_366, N.u, ref S[1284]), J.Add(J.Get(r_366, N.side, ref S[1285]), (Val)((Lib.Sin(((J.N(J.Get(self, N.t, ref S[1286])) * 0.5d) + (J.N(J.Get(r_366, N.side, ref S[1287])) * 3d))) * 1.1d))));
_ = J.M(J.Get(J.Get(r_366, N.g, ref S[1288]), N.pos, ref S[1289]), N.copy, ref S[1290], q_368);
_ = J.Set(J.Tmp(out Val t85, J.Get(J.Get(r_366, N.g, ref S[1291]), N.pos, ref S[1292])), N.y, ref S[1295], (J.Yn(t85, ref S[1293]) + (Lib.Sin((Lib.Min(1d, (J.N((J.T(out Val t86, J.Get(r_366, N.hop, ref S[1294])) ? t86 : (Val)(0d))) / 0.62d)) * Math.PI)) * 2.3d)));
_ = J.Set(J.Get(r_366, N.g, ref S[1298]), N.air, ref S[1299], !!J.T(J.Get(r_366, N.hop, ref S[1297])));
_ = J.Set(J.Get(r_366, N.g, ref S[1303]), N.vy, ref S[1304], (J.T(J.Get(r_366, N.hop, ref S[1301])) ? (6d - (J.N(J.Get(r_366, N.hop, ref S[1302])) * 20d)) : 0d));
_ = J.Set(J.Get(r_366, N.g, ref S[1308]), N.yaw, ref S[1309], J.M(self, N.yawAt, ref S[1306], J.Get(r_366, N.u, ref S[1307])));
_ = J.M(J.Get(r_366, N.g, ref S[1310]), N.update, ref S[1311], dt_350);
Val A_369 = J.GetK(J.Get(self, N.a, ref S[1312]), J.Get(r_366, N.id, ref S[1313]));
_ = J.Set(J.Tmp(out Val t90, J.M(J.Get(A_369, N.pos, ref S[1314]), N.copy, ref S[1315], J.Get(J.Get(r_366, N.g, ref S[1316]), N.pos, ref S[1317]))), N.y, ref S[1319], (J.Yn(t90, ref S[1318]) + 1.05d));
_ = J.Set(A_369, N.yaw, ref S[1322], J.Get(J.Get(r_366, N.g, ref S[1320]), N.yaw, ref S[1321]));
if ((J.N(J.Get(r_366, N.u, ref S[1325])) > J.Gn(R_352, N.prog, ref S[1326]))) { place_360++;
}
if (((J.N(J.Get(r_366, N.u, ref S[1328])) >= 2d) && !J.T(J.Get(r_366, N.done, ref S[1329])))) { _ = J.Set(r_366, N.done, ref S[1330], true);
}
} } }
double lap_361 = Lib.Max(1d, Lib.Min(2d, (Math.Floor(J.Gn(R_352, N.prog, ref S[1331])) + 1d)));
if ((J.N(J.Get(R_352, N.t, ref S[1333])) > 1.4d)) { _ = J.M(J.Get(G_351, N.ui, ref S[1334]), N.objective, ref S[1335], string.Concat(J.S(J.At(J.A("", "1st", "2nd", "3rd", "4th"), place_360)), " &nbsp; lap ", J.S(lap_361), " / 2"), 0.4d);
}
if (((J.T(J.Get(R_352, N.place, ref S[1336])) && (place_360 < J.N(J.Get(R_352, N.place, ref S[1338])))) && (J.N(J.Get(R_352, N.t, ref S[1340])) > 4d))) { _ = M_audio.sfx_20((Val)("chime"), default(Val));
if ((Lib.Random() < 0.5d)) { _ = J.M(self, N.call, ref S[1341], (J.T(out Val t91, (J.NN(out Val t92, J.M(J.Get(self, N.rivals, ref S[1342]), N.find, ref S[1343], J.F1((_77, r_374) => (Val)(((J.N(J.Get(r_374, N.u, ref S[1346])) < J.Gn(R_352, N.prog, ref S[1347])) && (J.N(J.Get(r_374, N.u, ref S[1350])) > (J.Gn(R_352, N.prog, ref S[1351]) - 0.03d))))))) ? J.Get(t92, N.id, ref S[1352]) : default(Val))) ? t91 : (Val)("gus")), J.At(J.A("Hey!", "See you at the finish line!", "I was about to take that corner!"), Math.Floor((Lib.Random() * 3d))), 2.4d);
}
}
_ = J.Set(R_352, N.place, ref S[1353], place_360);
if ((J.Gn(R_352, N.prog, ref S[1355]) >= 2d)) { _ = J.M(self, N.endRace, ref S[1356], place_360);
}
return default(Val);
}
public static Val Wick_43_endRace(Val self, Val place_375) { Val G_376 = J.Get(self, N.G, ref S[1357]);
_ = J.Set(self, N.race, ref S[1358], Val.Null);
{ Arr t94 = J.It(J.Get(self, N.rivals, ref S[1359])); for (int it94 = 0; it94 < t94.n; it94++) { Val r_377 = t94.a[it94];
{ _ = J.Set(J.Get(J.Get(J.Get(r_377, N.g, ref S[1363]), N.shape, ref S[1364]), N.g, ref S[1365]), N.visible, ref S[1366], false);
_ = J.Set(r_377, N.done, ref S[1367], false);
Val A_378 = J.GetK(J.Get(self, N.a, ref S[1368]), J.Get(r_377, N.id, ref S[1369]));
_ = J.M(A_378, N.stand, ref S[1370], J.GetK(J.Get(self, N.spot, ref S[1371]), J.Get(r_377, N.id, ref S[1372])));
} } }
_ = J.Set(J.Get(self, N.pig, ref S[1374]), N.locked, ref S[1375], false);
if (!J.T(place_375)) { _ = J.M(J.Get(G_376, N.ui, ref S[1376]), N.hint, ref S[1377], "Talk to Gus if you want to race again.", 5d);
return default(Val);
}
if (J.Eq(place_375, (Val)(1d))) { _ = M_audio.sfx_20((Val)("fanfare"), default(Val));
bool first_379 = !J.T(J.Get(J.Get(self, N.S, ref S[1378]), N.derby, ref S[1379]));
_ = J.Set(J.Get(self, N.S, ref S[1381]), N.derby, ref S[1382], 1d);
_ = J.M(self, N.call, ref S[1383], "agnes", (first_379 ? "I've won this for nine years in a row! Nine! Well, I suppose you'd better have the winner's hat. Look after it." : "You won again? Somebody check that pig for springs!"), 6d);
if (first_379) { _ = J.M(J.Get(G_376, N.ui, ref S[1384]), N.hint, ref S[1385], "Pudding's decided she wants to live with you! Look for her on the other islands.", 9d);
Val p_380 = J.Get(J.Get(self, N.pig, ref S[1386]), N.pos, ref S[1387]);
_ = J.M(self, N.win, ref S[1388], "derby", J.M(v2_33, N.set, ref S[1389], (J.Xn(p_380, ref S[1390]) + (Lib.Sin(J.Gn(J.Get(self, N.pig, ref S[1391]), N.yaw, ref S[1392])) * 7d)), (J.Yn(p_380, ref S[1393]) + 0.4d), (J.Zn(p_380, ref S[1394]) + (Lib.Cos(J.Gn(J.Get(self, N.pig, ref S[1395]), N.yaw, ref S[1396])) * 7d))));
}
} else { _ = M_audio.sfx_20((Val)("fall"), default(Val));
_ = J.M(self, N.call, ref S[1397], (J.Eq(place_375, (Val)(4d)) ? "gus" : "agnes"), (J.Eq(place_375, (Val)(4d)) ? "I beat somebody! I actually beat somebody!" : "That was close! Try going wide at the mill, then cutting in under the cliff."), 5d);
_ = J.M(J.Get(G_376, N.ui, ref S[1398]), N.objective, ref S[1399], string.Concat(J.S(J.GetK(J.A("", "", "2nd", "3rd", "4th"), place_375)), ". Talk to Gus to go again"), 7d);
}
_ = J.M(G_376, N.save, ref S[1400]);
return default(Val);
}
public static Val Wick_43_startNight(Val self) { Val G_381 = J.Get(self, N.G, ref S[1401]);
_ = J.Set(self, N.ringT, ref S[1402], 3d);
_ = M_audio.sfx_20((Val)("gong"), default(Val));
_ = M_audio.bell_26((Val)((-12d)), 0.9d);
_ = J.Set(self, N.nightOn, ref S[1403], J.O(L26, (-5d), 0d, J.A(), 0d));
_ = J.Set(self, N.fuel, ref S[1404], 100d);
_ = J.Set(self, N.flare, ref S[1405], 0d);
_ = J.Set(J.Get(self, N.fireLamp, ref S[1407]), N.lit, ref S[1408], true);
_ = J.Set(J.Get(self, N.fireLamp, ref S[1410]), N.grow, ref S[1411], 0d);
{ Arr t100 = J.It(J.Get(self, N.homes, ref S[1412])); for (int it100 = 0; it100 < t100.n; it100++) { Val h_382 = t100.a[it100];
{ _ = J.Set(h_382, N.dim, ref S[1413], true);
} } }
_ = J.M(J.Get(G_381, N.ui, ref S[1414]), N.banner, ref S[1415], "the long night", "Keep the fire in", "");
_ = J.M(self, N.call, ref S[1416], "agnes", "Everybody get around the fire, and grab something you can throw!", 5d);
_ = J.M(J.Get(G_381, N.ui, ref S[1417]), N.hint, ref S[1418], "Hit the bonfire with Ember to make it <b>roar</b> and scare them back.", 8d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(J.A("agnes", "tully", "fitch", "gus", "dot"), N.forEach, ref S[1419], J.F2((_80, id_383, i_384) => { double a_385 = (((J.N(i_384) / 5d) * TAU_34) + 0.5d);
Val A_386 = J.GetK(J.Get(self, N.a, ref S[1420]), id_383);
if (J.T(J.Get(A_386, N.col, ref S[1421]))) { _ = J.M(M_world.colliders_154, N.splice, ref S[1422], J.M(M_world.colliders_154, N.indexOf, ref S[1423], J.Get(A_386, N.col, ref S[1424])), 1d);
_ = J.Set(A_386, N.col, ref S[1425], Val.Null);
}
_ = J.M(J.M(J.Get(A_386, N.pos, ref S[1426]), N.copy, ref S[1427], J.Get(self, N.fire, ref S[1428])), N.add, ref S[1429], J.M(v_32, N.set, ref S[1430], (Lib.Cos(a_385) * 4.6d), 0d, (Lib.Sin(a_385) * 4.6d)));
_ = J.Set(J.Get(A_386, N.pos, ref S[1436]), N.y, ref S[1437], M_world.groundAt_144(J.Xn(J.Get(A_386, N.pos, ref S[1432]), ref S[1433]), J.Zn(J.Get(A_386, N.pos, ref S[1434]), ref S[1435]), 90d));
_ = J.Set(A_386, N.throwT, ref S[1438], (1d + (J.N(i_384) * 0.6d)));
_ = J.Set(A_386, N.watch, ref S[1439], false);
_ = J.M(A_386, N.play, ref S[1440], "Idle");
return default(Val);
}));
_ = Lib.Object_assign(J.Get(M_levels.LOOK_15, N.wick, ref S[1441]), J.O(L27, J.A(1315370d, 1711172d), J.A(3023936d, 5913172d), J.A(2761784d, 4863048d), J.A(8423616d, 11051224d), J.A(5921416d, 8026280d), J.A(2762816d, 4864600d)));
return default(Val);
}
public static Val Wick_43_bite(Val self, Val n_387, Val p_388) { _ = J.Set(self, N.fuel, ref S[1444], Lib.Max(0d, (J.Gn(self, N.fuel, ref S[1442]) - (J.N(n_387) * (1d - (J.N(J.M(self, N.jobs, ref S[1443])) * 0.12d))))));
_ = J.Set(self, N.dipT, ref S[1445], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[1446], p_388), N.setY, ref S[1447], (J.Yn(p_388, ref S[1448]) + 1d)), J.O(L20, 20d, 6969992d, 4d, 0.8d, 0.7d));
_ = M_input.rumble_8(0.3d, 0.2d, 90d);
return default(Val);
}
public static Val Wick_43_roar(Val self) { Val G_389 = J.Get(self, N.G, ref S[1449]);
if ((!J.T(J.Get(self, N.nightOn, ref S[1450])) || (J.N(J.Get(self, N.flare, ref S[1452])) > 0d))) { return (Val)(false);
}
_ = J.Set(self, N.flare, ref S[1453], HOLD_T_41);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_389, N.shake, ref S[1454], 0.5d);
_ = M_input.rumble_8(0.8d, 0.6d, 250d);
Val f_390 = J.Get(self, N.fire, ref S[1455]);
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[1456], f_390), N.setY, ref S[1457], (J.Yn(f_390, ref S[1458]) + 2.4d)), J.O(L20, 110d, 16752704d, 15d, 0.9d, 1d));
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[1459], f_390), N.setY, ref S[1460], (J.Yn(f_390, ref S[1461]) + 0.6d)), J.O(L28, 70d, 16765040d, 20d, 0.6d, 0.7d, true));
_ = J.Set(self, N.roarT, ref S[1462], 0.7d);
{ Arr t102 = J.It(J.Get(J.Get(self, N.nightOn, ref S[1463]), N.left, ref S[1464])); for (int it102 = 0; it102 < t102.n; it102++) { Val g_391 = t102.a[it102];
{ if ((!J.T(J.Get(g_391, N.dead, ref S[1465])) && (Lib.Hypot((J.Xn(J.Get(g_391, N.pos, ref S[1472]), ref S[1473]) - J.Xn(f_390, ref S[1474])), (J.Zn(J.Get(g_391, N.pos, ref S[1475]), ref S[1476]) - J.Zn(f_390, ref S[1477]))) < 11.5d))) { _ = J.M(g_391, N.damage, ref S[1478], 3d, f_390, G_389, 15d, true);
}
} } }
return (Val)(true);
}
public static Val Wick_43_nightStep(Val self, Val dt_392) { Val G_393 = J.Get(self, N.G, ref S[1479]);
Val N_394 = J.Get(self, N.nightOn, ref S[1480]);
_ = J.Set(N_394, N.t, ref S[1482], J.Add(J.Get(N_394, N.t, ref S[1481]), dt_392));
Val WAVES_395 = J.A(J.A(10d, "They're coming in from the wheat field!"), J.A(14d, "There are more of them! Behind the mill!"), J.A(17d, "They're all around us!"), J.A(11d, "What on earth is that thing?"));
_ = J.Set(N_394, N.left, ref S[1486], J.M(J.Get(N_394, N.left, ref S[1483]), N.filter, ref S[1484], J.F1((_84, g_397) => (Val)(!J.T(J.Get(g_397, N.dead, ref S[1485]))))));
if ((J.T((J.NN(out Val t103, J.Get(N_394, N.queue, ref S[1487])) ? (Val)(J.Len(t103)) : default(Val))) && (J.Set(N_394, N.qT, ref S[1491], (J.N(J.Get(N_394, N.qT, ref S[1490])) - J.N(dt_392))) <= 0d))) { _ = J.Set(N_394, N.qT, ref S[1492], 0.42d);
Val q_398 = J.M(J.Get(N_394, N.queue, ref S[1493]), N.pop, ref S[1494]);
Val a_399 = J.Add(J.Get(N_394, N.dir, ref S[1495]), (Val)(((Lib.Random() - 0.5d) * ((J.N(J.Get(N_394, N.wave, ref S[1497])) > 2d) ? 6.2d : 1.7d))));
double r_400 = 40d;
bool big_401 = J.Eq(q_398, (Val)("big"));
Val g_402 = J.New((Val)Nightling_42, at_36((Val)((Lib.Cos(J.N(a_399)) * r_400)), (Val)(((Lib.Sin(J.N(a_399)) * r_400) - 4d)), default(Val)), J.Get(G_393, N.scene, ref S[1498]), self, big_401);
_ = M_levels.placeNew_13(J.Get(g_402, N.obj, ref S[1499]));
_ = J.Set(g_402, N.add, ref S[1500], true);
_ = J.M(J.Get(G_393, N.gloomlings, ref S[1501]), N.push, ref S[1502], g_402);
_ = J.M(J.Get(N_394, N.left, ref S[1503]), N.push, ref S[1504], g_402);
if (big_401) { _ = J.Set(self, N.boss, ref S[1505], g_402);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(G_393, N.shake, ref S[1506], 0.6d);
}
}
if ((((J.N(J.Get(N_394, N.t, ref S[1508])) > 0d) && !J.T(J.Len(J.Get(N_394, N.left, ref S[1509])))) && !J.T((J.NN(out Val t104, J.Get(N_394, N.queue, ref S[1510])) ? (Val)(J.Len(t104)) : default(Val))))) { if (J.Eq(J.Get(N_394, N.wave, ref S[1511]), (Val)(J.Len(WAVES_395)))) { return J.M(self, N.dawn, ref S[1512]);
}
if (!J.T(J.Get(N_394, N.rest, ref S[1513]))) { _ = J.Set(N_394, N.rest, ref S[1515], (J.T(J.Get(N_394, N.wave, ref S[1514])) ? 3.4d : 0.01d));
if (J.T(J.Get(N_394, N.wave, ref S[1516]))) { _ = J.Set(self, N.fuel, ref S[1518], Lib.Min(100d, (J.Gn(self, N.fuel, ref S[1517]) + 24d)));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = J.M(self, N.call, ref S[1519], "tully", J.At(J.A("We need more wood! Here, burn my chair!", "Take my shelf! I never liked that shelf.", "Take the whole shop counter! Just keep it burning!"), (J.N(J.Get(N_394, N.wave, ref S[1520])) - 1d)), 3.4d);
}
} else if ((J.Set(N_394, N.rest, ref S[1524], (J.N(J.Get(N_394, N.rest, ref S[1523])) - J.N(dt_392))) <= 0d)) { _ = J.Set(N_394, N.rest, ref S[1525], 0d);
Val t105 = J.At(WAVES_395, (J.N(J.Set(N_394, N.wave, ref S[1527], J.N(J.Get(N_394, N.wave, ref S[1526])) + 1d)) - 1d));
Val n_403 = J.At(t105, 0d);
Val l_404 = J.At(t105, 1d);
_ = J.Set(N_394, N.queue, ref S[1529], J.M(Lib.Array(n_403), N.fill, ref S[1528], "s"));
if (J.Eq(J.Get(N_394, N.wave, ref S[1530]), (Val)(J.Len(WAVES_395)))) { _ = J.M(J.Get(N_394, N.queue, ref S[1531]), N.splice, ref S[1532], 2d, 0d, "big");
}
_ = J.Set(N_394, N.qT, ref S[1533], 0d);
_ = J.Set(N_394, N.dir, ref S[1535], J.At(J.A(2.4d, 4d, 0d, 5.2d), (J.N(J.Get(N_394, N.wave, ref S[1534])) - 1d)));
_ = J.M(self, N.call, ref S[1536], (J.Eq(J.Get(N_394, N.wave, ref S[1537]), (Val)(4d)) ? "fitch" : "agnes"), l_404, 3.5d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(J.Get(G_393, N.ui, ref S[1538]), N.objective, ref S[1539], string.Concat("The dark comes &nbsp; ", J.S(J.Get(N_394, N.wave, ref S[1540])), " / ", J.S(J.Len(WAVES_395))), 4d);
}

}
{ Arr t106 = (kept330 ??= J.It(J.A("agnes", "tully", "fitch", "gus", "dot"))); for (int it106 = 0; it106 < t106.n; it106++) { Val id_405 = t106.a[it106];
{ Val A_406 = J.GetK(J.Get(self, N.a, ref S[1541]), id_405);
Val b_407 = Val.Null;
double bd_408 = 17d;
{ Arr t107 = J.It(J.Get(N_394, N.left, ref S[1542])); for (int it107 = 0; it107 < t107.n; it107++) { Val g_409 = t107.a[it107];
{ double d_410 = Lib.Hypot((J.Xn(J.Get(g_409, N.pos, ref S[1543]), ref S[1544]) - J.Xn(J.Get(A_406, N.pos, ref S[1545]), ref S[1546])), (J.Zn(J.Get(g_409, N.pos, ref S[1547]), ref S[1548]) - J.Zn(J.Get(A_406, N.pos, ref S[1549]), ref S[1550])));
if ((d_410 < bd_408)) { _ = (bd_408 = d_410);
_ = (b_407 = g_409);
}
} } }
if (J.T(b_407)) { _ = J.Set(A_406, N.yaw, ref S[1559], Lib.Atan2((J.Xn(J.Get(b_407, N.pos, ref S[1551]), ref S[1552]) - J.Xn(J.Get(A_406, N.pos, ref S[1553]), ref S[1554])), (J.Zn(J.Get(b_407, N.pos, ref S[1555]), ref S[1556]) - J.Zn(J.Get(A_406, N.pos, ref S[1557]), ref S[1558]))));
if ((J.Set(A_406, N.throwT, ref S[1563], (J.Gn(A_406, N.throwT, ref S[1562]) - J.N(dt_392))) <= 0d)) { _ = J.Set(A_406, N.throwT, ref S[1564], (3.8d + (Lib.Random() * 2d)));
_ = J.M(A_406, N.play, ref S[1565], "Throw", true, 1.4d);
_ = J.M(self, N.turnip, ref S[1566], J.Get(A_406, N.pos, ref S[1567]), b_407);
}
}
} } }
if ((J.Gn(self, N.fuel, ref S[1569]) <= 0d)) { _ = J.M(self, N.endNight, ref S[1570]);
{ Arr t108 = J.It(J.Get(N_394, N.left, ref S[1571])); for (int it108 = 0; it108 < t108.n; it108++) { Val g_411 = t108.a[it108];
{ _ = J.M(g_411, N.die, ref S[1572], G_393, false);
} } }
_ = J.Set(J.Get(self, N.fireLamp, ref S[1574]), N.lit, ref S[1575], false);
_ = M_audio.sfx_20((Val)("fall"), default(Val));
_ = J.M(self, N.call, ref S[1576], "agnes", "Don't worry, we've got plenty more chairs. Catch your breath, then ring the bell and we'll try again.", 6d);
return default(Val);
}
Val pl_396 = J.Get(G_393, N.player, ref S[1577]);
if (((Lib.Hypot((J.Xn(J.Get(pl_396, N.pos, ref S[1586]), ref S[1587]) - J.Xn(J.Get(self, N.fire, ref S[1588]), ref S[1589])), (J.Zn(J.Get(pl_396, N.pos, ref S[1590]), ref S[1591]) - J.Zn(J.Get(self, N.fire, ref S[1592]), ref S[1593]))) > 85d) || !J.Eq(J.Get(G_393, N.level, ref S[1594]), (Val)("wick")))) { _ = J.M(self, N.endNight, ref S[1595]);
{ Arr t110 = J.It(J.Get(N_394, N.left, ref S[1596])); for (int it110 = 0; it110 < t110.n; it110++) { Val g_412 = t110.a[it110];
{ _ = J.M(g_412, N.die, ref S[1597], G_393, false);
} } }
_ = J.Set(J.Get(self, N.fireLamp, ref S[1599]), N.lit, ref S[1600], false);
}
return default(Val);
}
public static Val Wick_43_turnip(Val self, Val from_413, Val foe_414) { Val s_415 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_415, N.add, ref S[1601], M_beasts.egg_8(0.2d, 0.18d, 0.2d, Val.Null, 10d, default(Val)), 15259880d);
_ = J.M(s_415, N.add, ref S[1602], M_beasts.blade_12((Val)(0.3d), 0.1d, 0.2d, 0.35d), 8036426d, J.A(0d, 0.1d, 0d));
_ = J.M(J.Get(self, N.tur, ref S[1603]), N.push, ref S[1604], J.O(L29, J.M(s_415, N.mesh, ref S[1605], J.Get(self, N.clay, ref S[1606]), J.Get(self, N.props, ref S[1607])), J.M(J.M(from_413, N.clone, ref S[1608]), N.setY, ref S[1609], (J.Yn(from_413, ref S[1610]) + 1.6d)), foe_414, 0d));
return default(Val);
}
public static Val Wick_43_endNight(Val self) { _ = J.Set(self, N.nightOn, ref S[1611], Val.Null);
_ = J.Set(self, N.boss, ref S[1612], Val.Null);
{ Arr t112 = J.It(J.Get(self, N.homes, ref S[1613])); for (int it112 = 0; it112 < t112.n; it112++) { Val h_416 = t112.a[it112];
{ _ = J.Set(h_416, N.dim, ref S[1614], false);
} } }
_ = Lib.Object_assign(J.Get(M_levels.LOOK_15, N.wick, ref S[1615]), J.Get(self, N.day, ref S[1616]));
{ Arr t113 = J.Walk(J.Get(self, N.a, ref S[1617])); for (int it113 = 0; it113 < t113.n; it113++) { string id_417 = J.S(t113.a[it113]);
{ _ = J.M(J.GetK(J.Get(self, N.a, ref S[1618]), id_417), N.stand, ref S[1619], J.GetK(J.Get(self, N.spot, ref S[1620]), id_417));
} } }
return default(Val);
}
public static Val Wick_43_dawn(Val self) { Val G_418 = J.Get(self, N.G, ref S[1621]);
_ = J.M(self, N.endNight, ref S[1622]);
_ = J.Set(J.Get(self, N.S, ref S[1624]), N.night, ref S[1625], 1d);
_ = J.Set(self, N.fuel, ref S[1626], 100d);
_ = J.Set(J.Get(self, N.fireLamp, ref S[1628]), N.lit, ref S[1629], true);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(self, N.festoon, ref S[1630]);
{ Arr t116 = J.It(J.Get(self, N.homes, ref S[1631])); for (int it116 = 0; it116 < t116.n; it116++) { Val h_419 = t116.a[it116];
{ _ = M_fx.burst_22(J.Get(h_419, N.top, ref S[1632]), J.O(L19, 50d, 16765040d, 10d, 1.4d, 0.6d, 8d));
} } }
{ Arr t117 = J.Walk(J.Get(self, N.a, ref S[1633])); for (int it117 = 0; it117 < t117.n; it117++) { string id_420 = J.S(t117.a[it117]);
{ _ = J.M(J.GetK(J.Get(self, N.a, ref S[1634]), id_420), N.play, ref S[1635], "Cheer", true);
} } }
_ = J.M(G_418, N.save, ref S[1636]);
_ = J.Set(self, N.dawnT, ref S[1637], 3.4d);
return default(Val);
}
public static Val Wick_43_gift(Val self) { Val G_421 = default(Val);
G_421 = J.Get(self, N.G, ref S[1638]);
_ = J.M(J.Get(G_421, N.story, ref S[1639]), N.scene, ref S[1640], J.A(J.A("fitch", "Did we win? I hit eleven of them! Eleven!"), J.A("agnes", "We've got something for you. It's been in the cellar the whole time, under the turnips.", "We were told we'd be better off if nothing was lit. It sounded so reasonable. So we put it where we couldn't see it, and then we never said a word about it.", "You take it. It'll do more good with you."), J.A("ember", "It smells like turnip."), J.A("agnes", "Are you going far? Only, my daughter's out there. Juniper. She took a hot coal in a lantern and went off to help people.", "She slipped out one night. I didn't hear her go.", "She's tall, and she's loud, and she hasn't got her coat. Would you look out for her?")), J.F0((_89) => { _ = J.M(J.Get(G_421, N.ui, ref S[1641]), N.banner, ref S[1642], "the long night is over", "Highwick", "Nobody wants to go to bed");
_ = J.Set(J.Get(self, N.S, ref S[1644]), N.gift, ref S[1645], 1d);
_ = J.M(self, N.win, ref S[1646], "night", at_36((Val)((-3d)), (Val)(8d), default(Val)));
_ = Lib.setTimeout(J.F0((_90) => { if (J.Eq(J.Get(G_421, N.level, ref S[1647]), (Val)("wick"))) { _ = J.M(J.Get(G_421, N.ui, ref S[1648]), N.call, ref S[1649], "Ember", "Why did Agnes say that last part to her shoes?", 5d);
}
return default(Val);
}), 14000d);
return default(Val);
}));
return default(Val);
}
public static Val Wick_43_festoon(Val self, Val quiet_422) { Val s_423 = default(Val);
if (J.T(J.Get(self, N.fest, ref S[1650]))) { return default(Val);
}
_ = J.Set(self, N.fest, ref S[1651], J.A());
s_423 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(J.Get(self, N.homes, ref S[1652]), N.forEach, ref S[1653], J.F2((_92, h_425, i_426) => { Val a_428 = default(Val);
Val b_429 = default(Val);
Val n_427 = J.At(J.Get(self, N.homes, ref S[1654]), (J.N(J.Add(i_426, (Val)(1d))) % 6d));
a_428 = J.M(h_425, N.w, ref S[1655], 0d, (M_cottage.RIDGE_13 + 0.4d), 0d);
b_429 = J.M(n_427, N.w, ref S[1656], 0d, (M_cottage.RIDGE_13 + 0.4d), 0d);
Val pt_430 = J.F1((_93, k_431) => J.A((J.Xn(a_428, ref S[1657]) + ((J.Xn(b_429, ref S[1658]) - J.Xn(a_428, ref S[1659])) * J.N(k_431))), ((J.Yn(a_428, ref S[1660]) + ((J.Yn(b_429, ref S[1661]) - J.Yn(a_428, ref S[1662])) * J.N(k_431))) - (Lib.Sin((J.N(k_431) * Math.PI)) * 1.9d)), (J.Zn(a_428, ref S[1663]) + ((J.Zn(b_429, ref S[1664]) - J.Zn(a_428, ref S[1665])) * J.N(k_431)))));
_ = J.M(s_423, N.add, ref S[1666], M_beasts.tube_10(J.M(J.A(0d, 0.25d, 0.5d, 0.75d, 1d), N.map, ref S[1667], pt_430), J.A(0.03d, 0.03d, 0.03d), 5d, 24d, default(Val)), 4864564d);
{ double k_432 = 1d;
for (; (k_432 < 8d); k_432++) { { Val q_433 = J.C(pt_430, (k_432 / 8d));
Val g_434 = M_fx.glowSprite_24(J.At(J.A(16760928d, 16747098d, 16769184d), (k_432 % 3d)), 1.5d, 0.95d);
_ = J.M(J.Get(g_434, N.position, ref S[1668]), N.set, ref S[1669], J.At(q_433, 0d), (J.N(J.At(q_433, 1d)) - 0.3d), J.At(q_433, 2d));
_ = J.M(J.Get(self, N.props, ref S[1670]), N.add, ref S[1671], g_434);
_ = J.M(J.Get(self, N.fest, ref S[1672]), N.push, ref S[1673], g_434);
} } }
return default(Val);
}));
Val m_424 = J.M(s_423, N.mesh, ref S[1674], J.Get(self, N.clay, ref S[1675]), J.Get(self, N.props, ref S[1676]));
_ = J.Set(m_424, N.castShadow, ref S[1677], false);
if (!J.T(quiet_422)) { _ = M_levels.placeNew_13(m_424);
}
return default(Val);
}
public static Val Wick_43_fires(Val self) { return J.M(J.M(J.Get(self, N.homes, ref S[1678]), N.filter, ref S[1679], J.F1((_95, h_435) => (J.T(out Val t119, J.Get(J.Get(h_435, N.lamp, ref S[1680]), N.lit, ref S[1681])) ? (Val)(!J.T(J.Get(h_435, N.dim, ref S[1682]))) : t119))), N.map, ref S[1683], J.F1((_96, h_436) => J.Get(h_436, N.top, ref S[1684])));
}
public static Val Wick_43_smash(Val self, Val p_437, Val r_438) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1685]), N.level, ref S[1686]), (Val)("wick"))) { return default(Val);
}
{ double i_439 = 0d;
for (; (i_439 < J.Len(J.Get(self, N.pump, ref S[1688]))); i_439++) { { Val q_440 = J.At(J.Get(self, N.pump, ref S[1689]), i_439);
if (((J.T(J.Get(q_440, N.on, ref S[1690])) && (Lib.Hypot((J.Xn(J.Get(q_440, N.p, ref S[1698]), ref S[1699]) - J.Xn(p_437, ref S[1700])), (J.Zn(J.Get(q_440, N.p, ref S[1701]), ref S[1702]) - J.Zn(p_437, ref S[1703]))) < J.N(J.Add(r_438, (Val)((0.5d * J.N(J.Get(q_440, N.k, ref S[1704])))))))) && (Math.Abs((J.Yn(J.Get(q_440, N.p, ref S[1708]), ref S[1709]) - J.Yn(p_437, ref S[1710]))) < 2d))) { _ = J.M(self, N.squash, ref S[1711], i_439);
}
} } }
return default(Val);
}
public static Val Wick_43_squash(Val self, Val i_441) { Val G_442 = J.Get(self, N.G, ref S[1712]);
Val q_443 = J.GetK(J.Get(self, N.pump, ref S[1713]), i_441);
_ = J.Set(q_443, N.on, ref S[1714], false);
_ = J.Set(q_443, N.t, ref S[1715], 0d);
_ = J.M(self, N.drawPump, ref S[1716], i_441);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_audio.sfx_20((Val)("slip"), default(Val));
_ = M_input.rumble_8(0.3d, 0.3d, 60d);
_ = M_fx.burst_22(J.M(J.M(v_32, N.copy, ref S[1717], J.Get(q_443, N.p, ref S[1718])), N.setY, ref S[1719], (J.Yn(J.Get(q_443, N.p, ref S[1720]), ref S[1721]) + 0.6d)), J.O(L19, 34d, 16747050d, 8d, 0.7d, 0.5d, 3d));
_ = M_fx.burst_22(v_32, J.O(L19, 12d, 16773296d, 6d, 0.8d, 0.25d, 4d));
_ = J.Set(self, N.squashed, ref S[1723], ((J.T(out double t120, J.Gn(self, N.squashed, ref S[1722])) ? t120 : 0d) + 1d));
{ double k_444 = 0d;
for (; (k_444 < 2d); k_444++) { { _ = J.M(J.Get(G_442, N.motes, ref S[1724]), N.add, ref S[1725], J.M(v2_33, N.set, ref S[1726], ((J.Xn(J.Get(q_443, N.p, ref S[1727]), ref S[1728]) + Lib.Random()) - 0.5d), (J.Yn(J.Get(q_443, N.p, ref S[1729]), ref S[1730]) + 1.2d), ((J.Zn(J.Get(q_443, N.p, ref S[1731]), ref S[1732]) + Lib.Random()) - 0.5d)), false);
} } }
if ((J.Gn(self, N.squashed, ref S[1733]) == 8d)) { _ = J.M(self, N.call, ref S[1734], "dot", "Those were the prize pumpkins! You threw all of the prize pumpkins!", 5d);
}
return default(Val);
}
public static Val Wick_43_hitPump(Val self, Val pos_445, Val r_446) { bool hit_447 = default(bool);
hit_447 = false;
if (J.Eq(J.Get(J.Get(self, N.G, ref S[1735]), N.level, ref S[1736]), (Val)("wick"))) { _ = J.M(J.Get(self, N.pump, ref S[1737]), N.forEach, ref S[1738], J.F2((_100, q_448, i_449) => { if ((J.T(J.Get(q_448, N.on, ref S[1739])) && (Lib.Hypot((J.Xn(J.Get(q_448, N.p, ref S[1750]), ref S[1751]) - J.Xn(pos_445, ref S[1752])), ((J.Yn(J.Get(q_448, N.p, ref S[1753]), ref S[1754]) + 0.5d) - J.Yn(pos_445, ref S[1755])), (J.Zn(J.Get(q_448, N.p, ref S[1756]), ref S[1757]) - J.Zn(pos_445, ref S[1758]))) < J.N(J.Add(r_446, (Val)((0.55d * J.N(J.Get(q_448, N.k, ref S[1759]))))))))) { _ = J.M(self, N.squash, ref S[1760], i_449);
_ = (hit_447 = true);
}
return default(Val);
}));
}
return (Val)(hit_447);
}
public static Val Wick_43_fireAt(Val self, Val pos_450, Val r_451) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1761]), N.level, ref S[1762]), (Val)("wick"))) { return (Val)(false);
}
{ Arr t121 = J.It(J.Get(self, N.homes, ref S[1763])); for (int it121 = 0; it121 < t121.n; it121++) { Val h_453 = t121.a[it121];
{ if ((!J.T(J.Get(J.Get(h_453, N.lamp, ref S[1764]), N.lit, ref S[1765])) && (J.N(J.M(J.Get(h_453, N.top, ref S[1768]), N.distanceTo, ref S[1769], pos_450)) < J.N(J.Add(r_451, (Val)(1.5d)))))) { _ = J.M(self, N.light, ref S[1770], h_453);
return (Val)(true);
}
} } }
Val f_452 = J.Get(self, N.fire, ref S[1771]);
if (((J.T(J.Get(self, N.nightOn, ref S[1772])) && (Lib.Hypot((J.Xn(f_452, ref S[1777]) - J.Xn(pos_450, ref S[1778])), (J.Zn(f_452, ref S[1779]) - J.Zn(pos_450, ref S[1780]))) < J.N(J.Add(r_451, (Val)(2d))))) && (J.Yn(pos_450, ref S[1783]) < (J.Yn(f_452, ref S[1784]) + 4.5d)))) { _ = J.M(self, N.roar, ref S[1785]);
return (Val)(true);
}
return J.M(self, N.hitPump, ref S[1786], pos_450, r_451);
}
public static Val Wick_43_waterAt(Val self, Val pos_454, Val r_455) { return J.M(self, N.hitPump, ref S[1787], pos_454, (J.N(r_455) * 0.6d));
}
public static Val Wick_43_solidHit(Val self) { return (Val)(false);
}
public static Val Wick_43_targets(Val self, Val consider_456, Val fire_457) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1788]), N.level, ref S[1789]), (Val)("wick"))) { return default(Val);
}
if (J.T(fire_457)) { { Arr t122 = J.It(J.Get(self, N.homes, ref S[1790])); for (int it122 = 0; it122 < t122.n; it122++) { Val h_458 = t122.a[it122];
{ if (!J.T(J.Get(J.Get(h_458, N.lamp, ref S[1791]), N.lit, ref S[1792]))) { _ = J.C(consider_456, J.Get(h_458, N.top, ref S[1793]), 0.3d);
}
} } }
if ((J.T(J.Get(self, N.nightOn, ref S[1794])) && (J.N(J.Get(self, N.flare, ref S[1796])) <= 0d))) { _ = J.C(consider_456, J.M(J.M(J.M(v_32, N.copy, ref S[1797], J.Get(self, N.fire, ref S[1798])), N.setY, ref S[1799], (J.Yn(J.Get(self, N.fire, ref S[1800]), ref S[1801]) + 1.8d)), N.clone, ref S[1802]), 0.12d);
}
}
return default(Val);
}
public static Val Wick_43_gust(Val self, Val pl_459, Val f_460) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1803]), N.level, ref S[1804]), (Val)("wick"))) { return default(Val);
}
double dx_461 = (J.Xn(J.Get(self, N.hub, ref S[1805]), ref S[1806]) - J.Xn(J.Get(pl_459, N.pos, ref S[1807]), ref S[1808]));
double dz_462 = (J.Zn(J.Get(self, N.hub, ref S[1809]), ref S[1810]) - J.Zn(J.Get(pl_459, N.pos, ref S[1811]), ref S[1812]));
double d_463 = Lib.Hypot(dx_461, dz_462);
if (((d_463 < 24d) && ((((dx_461 * J.Xn(f_460, ref S[1815])) + (dz_462 * J.Zn(f_460, ref S[1816]))) / (J.T(out double t124, d_463) ? t124 : 1d)) > 0.35d))) { _ = J.Set(self, N.spin, ref S[1818], Lib.Min(7d, J.N(J.Add(J.Get(self, N.spin, ref S[1817]), (Val)(3.6d)))));
_ = J.Set(self, N.grindT, ref S[1819], 9d);
_ = M_audio.sfx_20((Val)("windmill"), default(Val));
}
{ double i_464 = 0d;
for (; (i_464 < J.Len(J.Get(self, N.pump, ref S[1821]))); i_464++) { { Val q_465 = J.At(J.Get(self, N.pump, ref S[1822]), i_464);
double x_466 = (J.Xn(J.Get(q_465, N.p, ref S[1823]), ref S[1824]) - J.Xn(J.Get(pl_459, N.pos, ref S[1825]), ref S[1826]));
double z_467 = (J.Zn(J.Get(q_465, N.p, ref S[1827]), ref S[1828]) - J.Zn(J.Get(pl_459, N.pos, ref S[1829]), ref S[1830]));
double e_468 = Lib.Hypot(x_466, z_467);
if (((J.T(J.Get(q_465, N.on, ref S[1831])) && (e_468 < 8d)) && ((((x_466 * J.Xn(f_460, ref S[1834])) + (z_467 * J.Zn(f_460, ref S[1835]))) / (J.T(out double t126, e_468) ? t126 : 1d)) > 0.7d))) { _ = J.M(self, N.squash, ref S[1836], i_464);
}
} } }
return default(Val);
}
public static Val Wick_43_pound(Val self, Val p_469, Val r_470) { _ = J.M(self, N.smash, ref S[1837], p_469, r_470);
return default(Val);
}
public static Val Wick_43_goals(Val self, Val level_471) { if (!J.Eq(level_471, (Val)("wick"))) { return Val.Null;
}
Val S_472 = J.Get(self, N.S, ref S[1838]);
Val G_473 = J.Get(self, N.G, ref S[1839]);
Val rows_474 = J.A();
Val n_475 = J.M(J.Get(S_472, N.chim, ref S[1840]), N.reduce, ref S[1841], J.F2((_108, a_476, c_477) => J.Add(a_476, c_477)), 0d);
if (!J.T(J.Get(S_472, N.open, ref S[1842]))) { _ = J.M(rows_474, N.push, ref S[1843], J.O(L30, "chim", "Light the chimneys", n_475, 6d));
}
{ Arr t127 = J.It(J.M(J.Get(G_473, N.missions, ref S[1844]), N.rows, ref S[1845], "wick")); for (int it127 = 0; it127 < t127.n; it127++) { Val r_478 = t127.a[it127];
{ if ((J.T(J.Get(S_472, N.open, ref S[1846])) || !J.T(J.M(Lib.Regex("door", ""), N.test, ref S[1847], J.Get(r_478, N.t, ref S[1848]))))) { _ = J.M(rows_474, N.push, ref S[1849], r_478);
}
} } }
if (J.T(J.Get(self, N.cargo, ref S[1850]))) { _ = J.M(rows_474, N.push, ref S[1851], J.O(L30, "flour", "Flour aboard", J.Get(self, N.cargo, ref S[1852]), 3d));
}
return J.O(L31, "Highwick", rows_474);
}
public static Val Wick_43_next(Val self) { Val S_479 = J.Get(self, N.S, ref S[1853]);
Val G_480 = J.Get(self, N.G, ref S[1854]);
if (!J.T(J.Get(S_479, N.open, ref S[1855]))) { Val p_481 = default(Val);
p_481 = J.Get(J.Get(G_480, N.player, ref S[1856]), N.pos, ref S[1857]);
Val h_482 = J.At(J.M(J.M(J.Get(self, N.homes, ref S[1858]), N.filter, ref S[1859], J.F1((_110, q_483) => (Val)(!J.T(J.Get(J.Get(q_483, N.lamp, ref S[1860]), N.lit, ref S[1861]))))), N.sort, ref S[1862], J.F2((_111, a_484, b_485) => (Val)((J.N(J.M(J.Get(a_484, N.p, ref S[1863]), N.distanceTo, ref S[1864], p_481)) - J.N(J.M(J.Get(b_485, N.p, ref S[1865]), N.distanceTo, ref S[1866], p_481)))))), 0d);
return J.O(L32, "Light Highwick's chimneys", (J.NN(out Val t128, h_482) ? J.Get(t128, N.p, ref S[1867]) : default(Val)), "wick");
}
if (J.T(J.Get(self, N.seekAt, ref S[1868]))) { return J.O(L32, "Find Fitch", Val.Null, "wick");
}
if (J.Eq(J.Get(self, N.cargo, ref S[1869]), (Val)(3d))) { return J.O(L32, "Fly the flour to the bakery on the bluff", J.Get(J.At(J.Get(J.Get(self, N.balloon, ref S[1870]), N.moor, ref S[1871]), 3d), N.pos, ref S[1872]), "wick");
}
if (!J.T(J.Get(S_479, N.night, ref S[1873]))) { return J.O(L32, "Ring the bell when you're ready", J.Get(self, N.bellAt, ref S[1874]), "wick");
}
return Val.Null;
}
public static Val Wick_43_update(Val self, Val dt_486) { Val pl_489 = default(Val);
Val G_487 = J.Get(self, N.G, ref S[1875]);
Val S_488 = J.Get(self, N.S, ref S[1876]);
pl_489 = J.Get(G_487, N.player, ref S[1877]);
bool here_490 = J.Eq(J.Get(G_487, N.level, ref S[1878]), (Val)("wick"));
_ = J.Set(self, N.t, ref S[1880], J.Add(J.Get(self, N.t, ref S[1879]), dt_486));
_ = J.M(J.Get(self, N.balloon, ref S[1881]), N.update, ref S[1882], dt_486);
if ((((((((((!here_490 && !J.T(J.Get(J.Get(self, N.pig, ref S[1883]), N.on, ref S[1884]))) && J.T(J.Get(S_488, N.derby, ref S[1885]))) && J.T(J.M(J.A("main", "home", "mist", "gale", "dusk"), N.includes, ref S[1886], J.Get(G_487, N.level, ref S[1887])))) && J.T(J.Get(pl_489, N.grounded, ref S[1888]))) && !J.T(J.Get(pl_489, N.standingOn, ref S[1889]))) && !J.T(J.Get(G_487, N.cut, ref S[1890]))) && !J.T(J.Get(G_487, N.ferry, ref S[1891]))) && !J.Eq(J.Get(J.Get(self, N.pig, ref S[1892]), N.lv, ref S[1893]), J.Get(G_487, N.level, ref S[1894]))) && (J.Yn(J.Get(pl_489, N.pos, ref S[1897]), ref S[1898]) > (-5d)))) { { double k_494 = 0d;
for (; (k_494 < 8d); k_494++) { { double a_495 = ((J.Gn(pl_489, N.yaw, ref S[1899]) + Math.PI) + (k_494 * 0.8d));
double x_496 = (J.Xn(J.Get(pl_489, N.pos, ref S[1900]), ref S[1901]) + (Lib.Sin(a_495) * 7d));
double z_497 = (J.Zn(J.Get(pl_489, N.pos, ref S[1902]), ref S[1903]) + (Lib.Cos(a_495) * 7d));
double y_498 = M_world.groundAt_144(x_496, z_497, (J.Yn(J.Get(pl_489, N.pos, ref S[1904]), ref S[1905]) + 3d));
if ((y_498 < (J.Yn(J.Get(pl_489, N.pos, ref S[1908]), ref S[1909]) - 3d))) { continue;
}
Val P_499 = J.Get(self, N.pig, ref S[1910]);
_ = J.M(J.Get(P_499, N.pos, ref S[1911]), N.set, ref S[1912], x_496, y_498, z_497);
_ = J.M(J.Get(P_499, N.home, ref S[1913]), N.copy, ref S[1914], J.Get(P_499, N.pos, ref S[1915]));
_ = J.Set(P_499, N.lv, ref S[1917], J.Get(G_487, N.level, ref S[1916]));
_ = J.Set(J.Get(J.Get(J.Get(P_499, N.shape, ref S[1922]), N.g, ref S[1923]), N.userData, ref S[1924]), N.level, ref S[1925], J.Get(G_487, N.level, ref S[1921]));
_ = J.M(J.Get(J.Get(P_499, N.shape, ref S[1926]), N.g, ref S[1927]), N.traverse, ref S[1928], J.F1((_113, o_500) => { _ = J.Delete(J.Get(o_500, N.userData, ref S[1929]), "lvSeen");
return default(Val);
}));
_ = M_levels.placeNew_13(J.Get(J.Get(P_499, N.shape, ref S[1930]), N.g, ref S[1931]));
_ = J.M(P_499, N.hop, ref S[1932], 10d);
_ = J.M(P_499, N.squeal, ref S[1933]);
_ = M_fx.burst_22(J.Get(P_499, N.pos, ref S[1934]), J.O(L20, 26d, 16765120d, 5d, 0.6d, 0.5d));
break;
} } }
}
if (((here_490 && !J.Eq(J.Get(J.Get(self, N.pig, ref S[1935]), N.lv, ref S[1936]), (Val)("wick"))) && !J.T(J.Get(J.Get(self, N.pig, ref S[1937]), N.on, ref S[1938])))) { _ = J.Set(J.Get(self, N.pig, ref S[1940]), N.lv, ref S[1941], "wick");
_ = J.M(J.Get(J.Get(self, N.pig, ref S[1942]), N.pos, ref S[1943]), N.copy, ref S[1944], at_36(J.X(J.Get(M_world.WICK_117, N.sty, ref S[1945]), ref S[1946]), J.Z(J.Get(M_world.WICK_117, N.sty, ref S[1947]), ref S[1948]), default(Val)));
_ = J.M(J.Get(J.Get(self, N.pig, ref S[1949]), N.home, ref S[1950]), N.copy, ref S[1951], J.Get(J.Get(self, N.pig, ref S[1952]), N.pos, ref S[1953]));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.pig, ref S[1958]), N.shape, ref S[1959]), N.g, ref S[1960]), N.userData, ref S[1961]), N.level, ref S[1962], "wick");
_ = M_levels.placeNew_13(J.Get(J.Get(J.Get(self, N.pig, ref S[1963]), N.shape, ref S[1964]), N.g, ref S[1965]));
}
if (((J.T(J.Get(J.Get(self, N.pig, ref S[1966]), N.on, ref S[1967])) && !J.Eq(J.Get(G_487, N.level, ref S[1968]), J.Get(J.Get(self, N.pig, ref S[1969]), N.lv, ref S[1970]))) && !J.T(J.M(J.Get(G_487, N.level, ref S[1971]), N.startsWith, ref S[1972], "road-")))) { _ = J.Set(J.Get(self, N.pig, ref S[1975]), N.lv, ref S[1976], J.Get(G_487, N.level, ref S[1974]));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.pig, ref S[1982]), N.shape, ref S[1983]), N.g, ref S[1984]), N.userData, ref S[1985]), N.level, ref S[1986], J.Get(G_487, N.level, ref S[1981]));
_ = M_levels.placeNew_13(J.Get(J.Get(J.Get(self, N.pig, ref S[1987]), N.shape, ref S[1988]), N.g, ref S[1989]));
}
if (J.Eq(J.Get(J.Get(self, N.pig, ref S[1990]), N.lv, ref S[1991]), J.Get(G_487, N.level, ref S[1992]))) { _ = J.M(J.Get(self, N.pig, ref S[1993]), N.update, ref S[1994], dt_486);
}
if (((((((J.Eq(J.Get(G_487, N.level, ref S[1995]), (Val)("main")) && J.T(J.Get(J.Get(G_487, N.state, ref S[1996]), N.heart, ref S[1997]))) && !J.T(J.Get(S_488, N.met, ref S[1998]))) && (Lib.Hypot((J.Xn(J.Get(J.Get(self, N.balloon, ref S[2009]), N.pos, ref S[2010]), ref S[2011]) - J.Xn(J.Get(pl_489, N.pos, ref S[2012]), ref S[2013])), (J.Zn(J.Get(J.Get(self, N.balloon, ref S[2014]), N.pos, ref S[2015]), ref S[2016]) - J.Zn(J.Get(pl_489, N.pos, ref S[2017]), ref S[2018]))) < 24d)) && !J.T(J.Get(G_487, N.cut, ref S[2019]))) && !J.T(J.Get(G_487, N.celeb, ref S[2020]))) && !J.T(J.M(J.Get(G_487, N.ui, ref S[2021]), N.dialogueActive, ref S[2022])))) { _ = J.M(self, N.once, ref S[2023], "found", "Bram", "That's Juniper's balloon. She came in it from Highwick, and left it here. They'll be wanting it back.", 6d);
}
if ((!here_490 && !J.Eq(J.Get(G_487, N.level, ref S[2024]), (Val)("road-wick")))) { return default(Val);
}
if ((!J.T(J.Get(S_488, N.met, ref S[2025])) && here_490)) { _ = J.Set(S_488, N.met, ref S[2026], 1d);
_ = J.M(G_487, N.save, ref S[2027]);
}
if ((J.T(J.Get(J.Get(self, N.heart, ref S[2028]), N.awake, ref S[2029])) && (J.N(J.Get(J.Get(self, N.heart, ref S[2032]), N.wave, ref S[2033])) < 128d))) { _ = J.Set(J.Get(self, N.heart, ref S[2037]), N.wave, ref S[2038], Lib.Min(128d, J.N(J.Add(J.Get(J.Get(self, N.heart, ref S[2035]), N.wave, ref S[2036]), (Val)((J.N(dt_486) * 26d))))));
}
if (((J.Gn(self, N.openT, ref S[2040]) > 0d) && (J.Set(self, N.openT, ref S[2044], (J.Gn(self, N.openT, ref S[2043]) - J.N(dt_486))) <= 0d))) { if (((!J.T(J.Get(pl_489, N.grounded, ref S[2045])) || J.T(J.Get(G_487, N.hang, ref S[2046]))) || J.T((J.NN(out Val t135, J.Get(G_487, N.ray, ref S[2047])) ? J.Get(t135, N.riding, ref S[2048]) : default(Val))))) { _ = J.Set(self, N.openT, ref S[2049], 0.1d);
} else { _ = J.M(self, N.open, ref S[2050]);
}
}
if ((((((J.T(J.Get(J.Get(self, N.S, ref S[2051]), N.night, ref S[2052])) && !J.T(J.Get(J.Get(self, N.S, ref S[2053]), N.gift, ref S[2054]))) && !J.T(J.Get(self, N.nightOn, ref S[2055]))) && !(J.Gn(self, N.dawnT, ref S[2057]) > 0d)) && !J.T(J.M(J.Get(J.Get(self, N.G, ref S[2058]), N.ui, ref S[2059]), N.dialogueActive, ref S[2060]))) && !J.T(J.Get(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[2061]), N.road, ref S[2062]), N.S, ref S[2063]), N.had, ref S[2064]), N.wick, ref S[2065])))) { _ = J.Set(self, N.dawnT, ref S[2066], 2d);
}
if (((J.Gn(self, N.dawnT, ref S[2068]) > 0d) && (J.Set(self, N.dawnT, ref S[2072], (J.Gn(self, N.dawnT, ref S[2071]) - J.N(dt_486))) <= 0d))) { if ((J.T(J.Get(G_487, N.hang, ref S[2073])) || !J.T(J.Get(pl_489, N.grounded, ref S[2074])))) { _ = J.Set(self, N.dawnT, ref S[2075], 0.1d);
} else { _ = J.M(self, N.gift, ref S[2076]);
}
}
bool anyUp_491 = false;
{ Arr t136 = J.It(J.Get(self, N.homes, ref S[2077])); for (int it136 = 0; it136 < t136.n; it136++) { Val h_501 = t136.a[it136];
{ Val L_502 = J.Get(h_501, N.lamp, ref S[2078]);
Val lit_503 = (J.T(out Val t137, J.Get(L_502, N.lit, ref S[2079])) ? (Val)(!J.T(J.Get(h_501, N.dim, ref S[2080]))) : t137);
if (J.T(J.Get(L_502, N.lit, ref S[2081]))) { _ = J.Set(L_502, N.grow, ref S[2083], Lib.Min(1d, J.N(J.Add(J.Get(L_502, N.grow, ref S[2082]), (Val)((J.N(dt_486) * 0.5d))))));
}
_ = J.Set(L_502, N.r, ref S[2085], (J.T(J.Get(h_501, N.dim, ref S[2084])) ? 5d : 19d));
Val k_504 = (J.T(lit_503) ? J.Get(L_502, N.grow, ref S[2086]) : (Val)((J.T(J.Get(h_501, N.dim, ref S[2087])) ? 0.25d : 0d)));
_ = J.M(J.Get(J.Get(h_501, N.glow, ref S[2088]), N.scale, ref S[2089]), N.setScalar, ref S[2090], (0.01d + (J.N(k_504) * (2.6d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2091])) * 11d)), J.Get(h_501, N.i, ref S[2092])))) * 0.4d)))));
_ = J.M(J.Get(J.Get(h_501, N.gl, ref S[2093]), N.scale, ref S[2094]), N.setScalar, ref S[2095], (0.01d + (J.N(k_504) * 5d)));
_ = J.M(J.Get(J.Get(h_501, N.wm, ref S[2096]), N.color, ref S[2097]), N.setRGB, ref S[2098], (0.137d + (J.N(k_504) * 0.7d)), (0.133d + (J.N(k_504) * 0.24d)), (0.17d - (J.N(k_504) * 0.1d)));
if ((J.T(lit_503) && (Lib.Random() < (J.N(dt_486) * 9d)))) { _ = M_fx.spawn_19(J.Get(h_501, N.top, ref S[2099]), J.O(L33, ((Lib.Random() - 0.5d) * 0.8d), (4d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 0.8d)), J.O(L34, ((Lib.Random() < 0.4d) ? 16760944d : 15259848d), 1.8d, 0.7d));
}
double dx_505 = (J.Xn(J.Get(pl_489, N.pos, ref S[2100]), ref S[2101]) - J.Xn(J.Get(h_501, N.top, ref S[2102]), ref S[2103]));
double dz_506 = (J.Zn(J.Get(pl_489, N.pos, ref S[2104]), ref S[2105]) - J.Zn(J.Get(h_501, N.top, ref S[2106]), ref S[2107]));
double up_507 = (J.Yn(J.Get(pl_489, N.pos, ref S[2108]), ref S[2109]) - J.Yn(J.Get(h_501, N.top, ref S[2110]), ref S[2111]));
if (((((((J.T(lit_503) && !J.T(J.Get(G_487, N.hang, ref S[2112]))) && !J.T(J.Get(pl_489, N.grounded, ref S[2113]))) && (((dx_505 * dx_505) + (dz_506 * dz_506)) < 7.8d)) && (up_507 > (-3.5d))) && (up_507 < 11d)) && !J.T(J.Get(pl_489, N.pound, ref S[2114])))) { _ = J.Set(pl_489, N.lift, ref S[2116], Lib.Max(J.N(J.Get(pl_489, N.lift, ref S[2115])), (14d * Lib.Min(1d, ((12d - up_507) / 6d)))));
_ = J.Set(pl_489, N.airDodged, ref S[2117], false);
_ = J.Set(pl_489, N.airDodges, ref S[2118], 0d);
}
if (((!J.T(J.Get(L_502, N.lit, ref S[2119])) && !J.T(J.Get(S_488, N.open, ref S[2120]))) && (Lib.Hypot((J.Xn(J.Get(pl_489, N.pos, ref S[2129]), ref S[2130]) - J.Xn(J.Get(h_501, N.p, ref S[2131]), ref S[2132])), (J.Zn(J.Get(pl_489, N.pos, ref S[2133]), ref S[2134]) - J.Zn(J.Get(h_501, N.p, ref S[2135]), ref S[2136]))) < 9.5d))) { _ = J.M(self, N.once, ref S[2137], ("no" + J.S(J.Get(h_501, N.i, ref S[2138]))), J.Get(h_501, N.who, ref S[2139]), J.Get(h_501, N.no, ref S[2140]), 4.5d);
}
} } }
if (((((!J.T(J.Get(S_488, N.open, ref S[2141])) && here_490) && J.T(J.Get(pl_489, N.grounded, ref S[2142]))) && !J.T(J.Get(J.Get(self, N.said, ref S[2143]), N.come, ref S[2144]))) && (Lib.Hypot((J.Xn(J.Get(pl_489, N.pos, ref S[2153]), ref S[2154]) - J.Xn(J.Get(self, N.fire, ref S[2155]), ref S[2156])), (J.Zn(J.Get(pl_489, N.pos, ref S[2157]), ref S[2158]) - J.Zn(J.Get(self, N.fire, ref S[2159]), ref S[2160]))) < 40d))) { _ = J.Set(J.Get(self, N.said, ref S[2162]), N.come, ref S[2163], 1d);
_ = J.M(J.Get(G_487, N.ui, ref S[2164]), N.objective, ref S[2165], "Six cold chimneys", 7d);
}
Val fl_492 = J.Get(self, N.fireLamp, ref S[2166]);
if (J.T(J.Get(fl_492, N.lit, ref S[2167]))) { _ = J.Set(fl_492, N.grow, ref S[2169], Lib.Min(1d, J.N(J.Add(J.Get(fl_492, N.grow, ref S[2168]), (Val)((J.N(dt_486) * 0.6d))))));
}
_ = J.Set(self, N.flare, ref S[2171], Lib.Max(0d, (J.N(J.Get(self, N.flare, ref S[2170])) - J.N(dt_486))));
_ = J.Set(self, N.roarT, ref S[2173], Lib.Max(0d, ((J.T(out double t139, J.Gn(self, N.roarT, ref S[2172])) ? t139 : 0d) - J.N(dt_486))));
_ = J.Set(self, N.dipT, ref S[2175], Lib.Max(0d, ((J.T(out double t140, J.Gn(self, N.dipT, ref S[2174])) ? t140 : 0d) - J.N(dt_486))));
double fk_493 = (J.T(J.Get(fl_492, N.lit, ref S[2176])) ? ((((0.45d + ((J.Gn(self, N.fuel, ref S[2177]) / 100d) * 0.75d)) + (J.Gn(self, N.roarT, ref S[2178]) * 2.4d)) - (J.Gn(self, N.dipT, ref S[2179]) * 0.5d)) * J.N(J.Get(fl_492, N.grow, ref S[2180]))) : 0d);
_ = J.Set(fl_492, N.r, ref S[2182], (J.T(J.Get(self, N.nightOn, ref S[2181])) ? 1.6d : 26d));
_ = J.M(J.Get(J.Get(self, N.flame, ref S[2183]), N.scale, ref S[2184]), N.set, ref S[2185], (0.01d + ((4.4d * fk_493) * (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2186])) * 13d)) * 0.08d)))), (0.01d + ((6.4d * fk_493) * (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2187])) * 9d)) * 0.1d)))), 1d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[2188]), N.scale, ref S[2189]), N.setScalar, ref S[2190], (0.01d + (20d * fk_493)));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[2195]), N.position, ref S[2196]), N.y, ref S[2197], ((J.Yn(J.Get(self, N.fire, ref S[2193]), ref S[2194]) + 1.2d) + (1.7d * fk_493)));
if ((J.T(J.Get(fl_492, N.lit, ref S[2198])) && (Lib.Random() < ((J.N(dt_486) * 40d) * fk_493)))) { _ = M_fx.spawn_19(J.M(J.M(v_32, N.copy, ref S[2199], J.Get(self, N.fire, ref S[2200])), N.add, ref S[2201], J.M(v2_33, N.set, ref S[2202], ((Lib.Random() - 0.5d) * 2d), 1.5d, ((Lib.Random() - 0.5d) * 2d))), J.O(L33, (Lib.Random() - 0.5d), (4d + (Lib.Random() * 5d)), (Lib.Random() - 0.5d)), J.O(L34, ((Lib.Random() < 0.5d) ? 16753212d : 16769162d), 1.3d, 0.5d));
}
_ = J.Set(self, N.ringT, ref S[2204], Lib.Max(0d, (J.N(J.Get(self, N.ringT, ref S[2203])) - J.N(dt_486))));
_ = J.Set(J.Get(J.Get(self, N.bell, ref S[2209]), N.rotation, ref S[2210]), N.z, ref S[2211], ((Lib.Sin((J.N(J.Get(self, N.t, ref S[2207])) * 6d)) * J.N(J.Get(self, N.ringT, ref S[2208]))) * 0.22d));
if (((J.N(J.Get(self, N.ringT, ref S[2213])) > 0d) && (Math.Floor((J.N(J.Get(self, N.ringT, ref S[2214])) / 0.8d)) != Math.Floor((J.N(J.Add(J.Get(self, N.ringT, ref S[2215]), dt_486)) / 0.8d))))) { _ = M_audio.sfx_20((Val)("gong"), 0.6d);
}
_ = J.M(J.Get(J.Get(self, N.ovenGlow, ref S[2216]), N.scale, ref S[2217]), N.setScalar, ref S[2218], (J.T(J.Get(S_488, N.flour, ref S[2219])) ? (3.2d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2220])) * 9d)) * 0.3d)) : 0.01d));
if (J.T(J.Get(J.Get(self, N.oven, ref S[2221]), N.lit, ref S[2222]))) { _ = J.Set(J.Get(self, N.oven, ref S[2226]), N.grow, ref S[2227], Lib.Min(1d, J.N(J.Add(J.Get(J.Get(self, N.oven, ref S[2224]), N.grow, ref S[2225]), (Val)((J.N(dt_486) * 0.4d))))));
if ((Lib.Random() < (J.N(dt_486) * 8d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.oven, ref S[2228]), N.pos, ref S[2229]), J.O(L33, 0.4d, 3d, 0d), J.O(L34, 16051424d, 2.4d, 1d));
}
}
_ = J.Set(self, N.spin, ref S[2232], Lib.Max((J.T(J.Get(self, N.nightOn, ref S[2230])) ? 0d : 0.12d), (J.N(J.Get(self, N.spin, ref S[2231])) - (J.N(dt_486) * 0.6d))));
_ = J.Set(J.Tmp(out Val t144, J.Get(J.Get(self, N.sails, ref S[2233]), N.rotation, ref S[2234])), N.z, ref S[2237], (J.Zn(t144, ref S[2235]) - ((J.N(J.Get(self, N.spin, ref S[2236])) * J.N(dt_486)) * 0.6d)));
_ = J.M(self, N.grind, ref S[2238], dt_486);
_ = J.M(self, N.carry, ref S[2239], dt_486);
{ Arr t145 = J.Walk(J.Get(self, N.a, ref S[2240])); for (int it145 = 0; it145 < t145.n; it145++) { string id_508 = J.S(t145.a[it145]);
{ Val a_509 = J.GetK(J.Get(self, N.a, ref S[2241]), id_508);
if ((J.T(J.Get(J.Get(a_509, N.model, ref S[2242]), N.visible, ref S[2243])) && (Lib.Hypot((J.Xn(J.Get(a_509, N.pos, ref S[2252]), ref S[2253]) - J.Xn(J.Get(pl_489, N.pos, ref S[2254]), ref S[2255])), (J.Zn(J.Get(a_509, N.pos, ref S[2256]), ref S[2257]) - J.Zn(J.Get(pl_489, N.pos, ref S[2258]), ref S[2259]))) < 90d))) { _ = J.M(a_509, N.update, ref S[2260], dt_486, G_487);
}
} } }
if ((J.T(J.Get(self, N.seekAt, ref S[2261])) && (J.N(J.Set(J.Tmp(out Val t147, J.Get(self, N.seekAt, ref S[2265])), N.t, ref S[2267], J.Add(J.Get(t147, N.t, ref S[2266]), dt_486))) > 7d))) { _ = J.Set(J.Get(self, N.seekAt, ref S[2269]), N.t, ref S[2270], 0d);
if ((J.N(J.M(J.Get(pl_489, N.pos, ref S[2276]), N.distanceTo, ref S[2277], J.Get(J.Get(J.Get(self, N.a, ref S[2278]), N.fitch, ref S[2279]), N.pos, ref S[2280]))) < 26d)) { _ = J.M(self, N.call, ref S[2281], "fitch", J.Get(J.Get(self, N.seekAt, ref S[2282]), N.line, ref S[2283]), 4d);
}
}
if (J.T(J.Get(self, N.race, ref S[2284]))) { _ = J.M(self, N.raceStep, ref S[2285], dt_486);
}
if (J.T(J.Get(self, N.nightOn, ref S[2286]))) { _ = J.M(self, N.nightStep, ref S[2287], dt_486);
}
{ Arr t149 = J.It(J.Get(self, N.car, ref S[2288])); for (int it149 = 0; it149 < t149.n; it149++) { Val c_510 = t149.a[it149];
{ _ = J.Set(c_510, N.t, ref S[2290], Lib.Max(0d, (J.N(J.Get(c_510, N.t, ref S[2289])) - J.N(dt_486))));
_ = J.Set(J.Get(c_510, N.m, ref S[2295]), N.visible, ref S[2296], (!!J.T(J.Get(S_488, N.pig, ref S[2292])) && (J.N(J.Get(c_510, N.t, ref S[2294])) <= 0d)));
_ = J.Set(J.Tmp(out Val t152, J.Get(J.Get(c_510, N.m, ref S[2297]), N.rotation, ref S[2298])), N.y, ref S[2300], (J.Yn(t152, ref S[2299]) + (J.N(dt_486) * 2.4d)));
_ = J.Set(J.Get(J.Get(c_510, N.m, ref S[2308]), N.position, ref S[2309]), N.y, ref S[2310], ((J.Yn(J.Get(c_510, N.p, ref S[2303]), ref S[2304]) + 1.5d) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[2305])) * 3d) + J.Xn(J.Get(c_510, N.p, ref S[2306]), ref S[2307]))) * 0.15d)));
if ((((J.T(J.Get(J.Get(c_510, N.m, ref S[2311]), N.visible, ref S[2312])) && J.T(J.Get(J.Get(self, N.pig, ref S[2313]), N.on, ref S[2314]))) && J.Eq(J.Get(J.Get(self, N.pig, ref S[2315]), N.state, ref S[2316]), (Val)("tame"))) && (Lib.Hypot((J.Xn(J.Get(J.Get(self, N.pig, ref S[2327]), N.pos, ref S[2328]), ref S[2329]) - J.Xn(J.Get(c_510, N.p, ref S[2330]), ref S[2331])), (J.Zn(J.Get(J.Get(self, N.pig, ref S[2332]), N.pos, ref S[2333]), ref S[2334]) - J.Zn(J.Get(c_510, N.p, ref S[2335]), ref S[2336]))) < 2.3d))) { _ = J.Set(c_510, N.t, ref S[2337], 7d);
_ = J.Set(J.Get(self, N.pig, ref S[2339]), N.boost, ref S[2340], 1.7d);
_ = J.Set(J.Get(self, N.pig, ref S[2344]), N.sp, ref S[2345], Lib.Max(J.N(J.Get(J.Get(self, N.pig, ref S[2342]), N.sp, ref S[2343])), 22d));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(c_510, N.m, ref S[2346]), N.position, ref S[2347]), J.O(L20, 22d, 16751162d, 6d, 0.5d, 0.4d));
}
} } }
{ Arr t156 = J.It(J.Get(self, N.tur, ref S[2348])); for (int it156 = 0; it156 < t156.n; it156++) { Val q_511 = t156.a[it156];
{ _ = J.Set(q_511, N.t, ref S[2350], J.Add(J.Get(q_511, N.t, ref S[2349]), (Val)((J.N(dt_486) / 0.45d))));
_ = J.M(v_32, N.set, ref S[2351], J.X(J.Get(J.Get(q_511, N.foe, ref S[2352]), N.pos, ref S[2353]), ref S[2354]), (J.Yn(J.Get(J.Get(q_511, N.foe, ref S[2355]), N.pos, ref S[2356]), ref S[2357]) + 0.9d), J.Z(J.Get(J.Get(q_511, N.foe, ref S[2358]), N.pos, ref S[2359]), ref S[2360]));
_ = J.M(J.Get(J.Get(q_511, N.m, ref S[2361]), N.position, ref S[2362]), N.lerpVectors, ref S[2363], J.Get(q_511, N.a, ref S[2364]), v_32, Lib.Min(1d, J.N(J.Get(q_511, N.t, ref S[2365]))));
_ = J.Set(J.Tmp(out Val t157, J.Get(J.Get(q_511, N.m, ref S[2366]), N.position, ref S[2367])), N.y, ref S[2370], (J.Yn(t157, ref S[2368]) + (Lib.Sin((Lib.Min(1d, J.N(J.Get(q_511, N.t, ref S[2369]))) * Math.PI)) * 1.4d)));
_ = J.Set(J.Tmp(out Val t158, J.Get(J.Get(q_511, N.m, ref S[2371]), N.rotation, ref S[2372])), N.x, ref S[2374], (J.Xn(t158, ref S[2373]) + (J.N(dt_486) * 14d)));
if ((J.N(J.Get(q_511, N.t, ref S[2376])) >= 1d)) { _ = J.Set(q_511, N.gone, ref S[2377], true);
_ = J.M(J.Get(self, N.props, ref S[2378]), N.remove, ref S[2379], J.Get(q_511, N.m, ref S[2380]));
_ = J.M(J.Get(J.Get(q_511, N.m, ref S[2381]), N.geometry, ref S[2382]), N.dispose, ref S[2383]);
if ((!J.T(J.Get(J.Get(q_511, N.foe, ref S[2384]), N.dead, ref S[2385])) && !J.T(J.Get(J.Get(q_511, N.foe, ref S[2386]), N.air, ref S[2387])))) { _ = J.M(J.Get(q_511, N.foe, ref S[2388]), N.damage, ref S[2389], 1d, J.Get(q_511, N.a, ref S[2390]), G_487, 4d);
_ = M_fx.burst_22(v_32, J.O(L20, 8d, 16050416d, 4d, 0.4d, 0.3d));
}
}
} } }
if (J.T(J.M(J.Get(self, N.tur, ref S[2391]), N.some, ref S[2392], J.F1((_114, q_512) => J.Get(q_512, N.gone, ref S[2393]))))) { _ = J.Set(self, N.tur, ref S[2397], J.M(J.Get(self, N.tur, ref S[2394]), N.filter, ref S[2395], J.F1((_115, q_513) => (Val)(!J.T(J.Get(q_513, N.gone, ref S[2396]))))));
}
_ = J.M(J.Get(self, N.pump, ref S[2398]), N.forEach, ref S[2399], J.F2((_116, q_514, i_515) => { if (((!J.T(J.Get(q_514, N.on, ref S[2400])) && (J.N(J.Set(q_514, N.t, ref S[2404], J.Add(J.Get(q_514, N.t, ref S[2403]), dt_486))) > 60d)) && (Lib.Hypot((J.Xn(J.Get(q_514, N.p, ref S[2413]), ref S[2414]) - J.Xn(J.Get(pl_489, N.pos, ref S[2415]), ref S[2416])), (J.Zn(J.Get(q_514, N.p, ref S[2417]), ref S[2418]) - J.Zn(J.Get(pl_489, N.pos, ref S[2419]), ref S[2420]))) > 40d))) { _ = J.Set(q_514, N.on, ref S[2421], true);
_ = J.M(self, N.drawPump, ref S[2422], i_515);
}
return default(Val);
}));
if (J.T(J.Get(self, N.fest, ref S[2423]))) { _ = J.M(J.Get(self, N.fest, ref S[2424]), N.forEach, ref S[2425], J.F2((_117, g_516, i_517) => { _ = J.Set(J.Get(g_516, N.material, ref S[2428]), N.opacity, ref S[2429], (0.8d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2427])) * 2d)), i_517))) * 0.18d)));
return default(Val);
}));
}
return default(Val);
}
public static Val rng_35(double s_46) => J.F0((_119) => (Val)(((s_46 = ((s_46 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val at_36(Val x_47, Val z_48, Val p120_2) { Val up_49 = J.Def(p120_2) ? p120_2 : (Val)(0d);
Val X_50 = J.Add(J.X(M_world.WICK_117, ref S[2430]), x_47);
Val Z_51 = J.Add(J.Z(M_world.WICK_117, ref S[2431]), z_48);
return (Val)new Three.Vector3(X_50, J.Add((Val)(M_world.groundAt_144(J.N(X_50), J.N(Z_51), 90d)), up_49), Z_51);
}
public static Val P0_44(Val G_518) { double x_519 = ((-4d) * 1.6d);
double z_520 = ((-118.24d) - (40d * 1.6d));
return (Val)new Three.Vector3(x_519, M_world.groundAt_144(x_519, z_520, 60d), z_520);
}
public static Val sackShape_45(double k_521) { Val s_522 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_522, N.add, ref S[2432], M_beasts.egg_8((0.42d * k_521), (0.5d * k_521), (0.36d * k_521), J.F2((_123, q_523, u_524) => { if ((J.Yn(u_524, ref S[2434]) > 0.55d)) { double t_525 = (1d - ((J.Yn(u_524, ref S[2435]) - 0.55d) * 1.5d));
_ = J.Set(q_523, N.x, ref S[2437], (J.Xn(q_523, ref S[2436]) * t_525));
_ = J.Set(q_523, N.z, ref S[2439], (J.Zn(q_523, ref S[2438]) * t_525));
_ = J.Set(q_523, N.y, ref S[2442], (J.Yn(q_523, ref S[2440]) + (((J.Yn(u_524, ref S[2441]) - 0.55d) * 0.35d) * k_521)));
}
return default(Val);
}), 20d, default(Val)), 14996656d);
_ = J.M(s_522, N.add, ref S[2443], (Val)new Three.TorusGeometry((0.14d * k_521), (0.035d * k_521), 6d, 14d), 9069632d, J.A(0d, (0.52d * k_521), 0d), J.A((Math.PI / 2d), 0d, 0d));
return s_522;
}
}
}
