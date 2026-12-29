// Written by unity/tools/translate from src/wick.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_wick {
static readonly Site[] S = new Site[2526];
static readonly Lit L0 = new Lit(N.agnes, N.tully, N.fitch, N.gus, N.dot, N.juniper);
static readonly Lit L1 = new Lit(N.x, N.z, N.col, N.roof, N.who, N.no, N.yes);
static readonly Lit L2 = new Lit(N.x, N.z, N.col, N.roof, N.who, N.no, N.yes, N.empty);
static readonly Lit L3 = new Lit(N.mill, N.bluff, N.land);
static readonly Lit L4 = new Lit(N.tex, N.grain);
static readonly Lit L5 = new Lit(N.pos, N.wave, N.awake);
static readonly Lit L6 = new Lit(N.pos, N.lv, N.off);
static readonly Lit L7 = new Lit(N.state, N.seed);
static readonly Lit L8 = new Lit(N.visible);
static readonly Lit L9 = new Lit(N.depth, N.bevelEnabled);
static readonly Lit L10 = new Lit(N.color);
static readonly Lit L11 = new Lit(N.a, N.b, N.w, N.hall);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L14 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L15 = new Lit(N.tex);
static readonly Lit L16 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.bounce);
static readonly Lit L17 = new Lit(N.p, N.k, N.y, N.on, N.t);
static readonly Lit L18 = new Lit(N.m, N.p, N.t);
static readonly Lit L19 = new Lit(N.agnes, N.tully, N.fitch, N.gus, N.dot);
static readonly Lit L20 = new Lit(N.html, N.act);
static readonly Lit L21 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L22 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L23 = new Lit(N.k, N.line, N.t);
static readonly Lit L24 = new Lit(N.t, N.a);
static readonly Lit L25 = new Lit(N.col, N.spot, N.seed, N.state);
static readonly Lit L26 = new Lit(N.id, N.g, N.k, N.side);
static readonly Lit L27 = new Lit(N.t, N.prog, N.last, N.n, N.@out);
static readonly Lit L28 = new Lit(N.t, N.wave, N.left, N.next);
static readonly Lit L29 = new Lit(N.top, N.hor, N.fog, N.sun, N.hemi, N.sea);
static readonly Lit L30 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L31 = new Lit(N.m, N.a, N.foe, N.t);
static readonly Lit L32 = new Lit(N.k, N.t, N.n, N.of);
static readonly Lit L33 = new Lit(N.title, N.rows);
static readonly Lit L34 = new Lit(N.t, N.at, N.lv);
static readonly Lit L35 = new Lit(N.x, N.y, N.z);
static readonly Lit L36 = new Lit(N.color, N.life, N.size);
public static Val v_25;
public static Val v2_26;
public static double TAU_27;
public static Val NAMES_31;
public static double EAVE_32;
public static double RIDGE_33;
public static double W2_34;
public static double L2_35;
public static double OVER_36;
public static Val HOMES_37;
public static Val PADS_38;
public static double PUMP_39;
public static double HOLD_T_40;
public static readonly Cls Nightling_41 = new Cls("Nightling");
public static readonly Cls Wick_42 = new Cls("Wick");
static Arr kept284;
static Arr kept285;
static Arr kept286;
static Arr kept287;
static Arr kept288;
static Arr kept289;
static Arr kept290;
static Arr kept291;
static Arr kept292;
static Arr kept293;
static Arr kept294;
static Arr kept295;
static Arr kept296;
static Arr kept297;
static Arr kept298;
static Arr kept299;
static Arr kept300;
static Arr kept301;
static Arr kept302;
static Arr kept303;
static Arr kept304;
static Arr kept305;
static Val at_30_c; public static Val at_30_v { get { if (!J.NN(at_30_c)) at_30_c = J.F3((_, a0, a1, a2) => at_30(a0, a1, a2)); return at_30_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_25 = default(Val); v2_26 = default(Val); TAU_27 = default(double); NAMES_31 = default(Val); EAVE_32 = default(double); RIDGE_33 = default(double); W2_34 = default(double); L2_35 = default(double); OVER_36 = default(double); HOMES_37 = default(Val); PADS_38 = default(Val); PUMP_39 = default(double); HOLD_T_40 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_levels.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_beasts.Init();
M_kin.Init();
M_balloon.Init();
M_pig.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_25 = (Val)new Three.Vector3();
v2_26 = (Val)new Three.Vector3();
TAU_27 = (Math.PI * 2d);
NAMES_31 = J.O(L0, "Agnes", "Tully, the baker", "Fitch", "Gus", "Dot Pobble", "A letter, much folded");
EAVE_32 = 2.95d;
RIDGE_33 = 6.5d;
W2_34 = 3.4d;
L2_35 = 4.6d;
OVER_36 = 0.85d;
HOMES_37 = J.A(J.O(L1, (-14d), 20d, 15326400d, 12622410d, "Fitch", "Mum says we have to pretend nobody's home. I'm not supposed to tell anyone.", "It's warm! Mum, the wall's getting warm!"), J.O(L1, (-25d), (-3d), 14271652d, 11043390d, "Gus", "Go away, please. We've already given all we can.", "Is that my chimney smoking? Did you light my chimney?"), J.O(L1, (-10d), (-28d), 14995392d, 12095044d, "Dot Pobble", "Quiet, Mo. Hold the cat and don't make a sound.", "The kettle's boiling! Mo, we've got hot water again!"), J.O(L1, 11d, (-29d), 13620420d, 11831872d, "Agnes", "There's nobody in here! Try next door. There's nobody in there either!", "Hey! Who said you could light my fire?"), J.O(L1, 26d, (-4d), 15258800d, 12885068d, "Tully", "We're closed. We've been closed for two years.", "Somebody's lit my oven! I can smell toast!"), J.O(L2, 12d, 23d, 13158612d, 10127962d, "Agnes", "Don't bother with that one. It's empty.", "Well, somebody had to do it. Thank you.", 1d));
PADS_38 = J.O(L3, J.A((-40d), (-40d)), J.A(54d, (-37d)), J.A(6d, 76d));
PUMP_39 = 34d;
HOLD_T_40 = 11d;
Nightling_41.Setup((Val)M_entities.Gloomling_69);
Nightling_41.ctor = (Fn)J.F4(Nightling_41_ctor).o;
Nightling_41.Method(N.damage, J.F5(Nightling_41_damage));
Nightling_41.Method(N.update, J.F2(Nightling_41_update));
Wick_42.Setup(default(Val));
Wick_42.ctor = (Fn)J.F1(Wick_42_ctor).o;
Wick_42.Method(N.lights, J.F0(Wick_42_lights));
Wick_42.Method(N.jobs, J.F0(Wick_42_jobs));
Wick_42.Method(N.put, J.F3(Wick_42_put));
Wick_42.Method(N.lamp, J.F3(Wick_42_lamp));
Wick_42.Method(N.cottage, J.F2(Wick_42_cottage));
Wick_42.Method(N.buildSquare, J.F0(Wick_42_buildSquare));
Wick_42.Method(N.buildMill, J.F0(Wick_42_buildMill));
Wick_42.Method(N.buildBakery, J.F0(Wick_42_buildBakery));
Wick_42.Method(N.buildFields, J.F0(Wick_42_buildFields));
Wick_42.Method(N.drawPump, J.F1(Wick_42_drawPump));
Wick_42.Method(N.buildTrack, J.F0(Wick_42_buildTrack));
Wick_42.Method(N.on, J.F2(Wick_42_on));
Wick_42.Method(N.yawAt, J.F1(Wick_42_yawAt));
Wick_42.Method(N.people, J.F0(Wick_42_people));
Wick_42.Method(N.at, J.F1(Wick_42_at));
Wick_42.Method(N.named, J.F1(Wick_42_named));
Wick_42.Method(N.call, J.F3(Wick_42_call));
Wick_42.Method(N.once, J.F4(Wick_42_once));
Wick_42.Method(N.win, J.F2(Wick_42_win));
Wick_42.Method(N.lines, J.F1(Wick_42_lines));
Wick_42.Method(N.talk, J.F1(Wick_42_talk));
Wick_42.Method(N.interact, J.F1(Wick_42_interact));
Wick_42.Method(N.light, J.F1(Wick_42_light));
Wick_42.Method(N.open, J.F0(Wick_42_open));
Wick_42.Method(N.tamed, J.F0(Wick_42_tamed));
Wick_42.Method(N.spots, J.F0(Wick_42_spots));
Wick_42.Method(N.hide, J.F1(Wick_42_hide));
Wick_42.Method(N.found, J.F0(Wick_42_found));
Wick_42.Method(N.grind, J.F1(Wick_42_grind));
Wick_42.Method(N.load, J.F1(Wick_42_load));
Wick_42.Method(N.carry, J.F1(Wick_42_carry));
Wick_42.Method(N.lunch, J.F0(Wick_42_lunch));
Wick_42.Method(N.startRace, J.F0(Wick_42_startRace));
Wick_42.Method(N.raceStep, J.F1(Wick_42_raceStep));
Wick_42.Method(N.endRace, J.F1(Wick_42_endRace));
Wick_42.Method(N.startNight, J.F0(Wick_42_startNight));
Wick_42.Method(N.bite, J.F2(Wick_42_bite));
Wick_42.Method(N.roar, J.F0(Wick_42_roar));
Wick_42.Method(N.nightStep, J.F1(Wick_42_nightStep));
Wick_42.Method(N.turnip, J.F2(Wick_42_turnip));
Wick_42.Method(N.endNight, J.F0(Wick_42_endNight));
Wick_42.Method(N.dawn, J.F0(Wick_42_dawn));
Wick_42.Method(N.letter, J.F0(Wick_42_letter));
Wick_42.Method(N.festoon, J.F1(Wick_42_festoon));
Wick_42.Method(N.fires, J.F0(Wick_42_fires));
Wick_42.Method(N.smash, J.F2(Wick_42_smash));
Wick_42.Method(N.squash, J.F1(Wick_42_squash));
Wick_42.Method(N.hitPump, J.F2(Wick_42_hitPump));
Wick_42.Method(N.fireAt, J.F2(Wick_42_fireAt));
Wick_42.Method(N.waterAt, J.F2(Wick_42_waterAt));
Wick_42.Method(N.solidHit, J.F0(Wick_42_solidHit));
Wick_42.Method(N.targets, J.F2(Wick_42_targets));
Wick_42.Method(N.gust, J.F2(Wick_42_gust));
Wick_42.Method(N.pound, J.F2(Wick_42_pound));
Wick_42.Method(N.goals, J.F1(Wick_42_goals));
Wick_42.Method(N.next, J.F0(Wick_42_next));
Wick_42.Method(N.update, J.F1(Wick_42_update));
return default(Val);
}
public static Val Nightling_41_ctor(Val self, Val pos_65, Val scene_66, Val W_67, Val big_68) { _ = M_entities.Gloomling_69_ctor(self, pos_65, scene_66, "wick");
_ = J.Set(self, N.W, ref S[0], W_67);
_ = J.Set(self, N.big, ref S[1], big_68);
_ = J.Set(self, N.fearless, ref S[2], true);
_ = J.Set(self, N.hp, ref S[3], (J.T(big_68) ? 16d : 2d));
_ = J.Set(self, N.maxHp, ref S[5], J.Get(self, N.hp, ref S[4]));
_ = J.Set(self, N.speed, ref S[6], (J.T(big_68) ? 1.9d : (4d + (Lib.Random() * 1.5d))));
_ = J.Set(self, N.reward, ref S[7], (J.T(big_68) ? 24d : 2d));
if (J.T(big_68)) { _ = J.M(J.Get(J.Get(self, N.obj, ref S[8]), N.scale, ref S[9]), N.setScalar, ref S[10], 2.5d);
_ = J.Set(self, N.name, ref S[11], "The Snuffer");
}
_ = J.Set(self, N.sway, ref S[12], (Lib.Random() * 9d));
_ = J.Set(self, N.biteT, ref S[13], 1d);
return default(Val);
}
public static Val Nightling_41_damage(Val self, Val n_69, Val from_70, Val G_71, Val knock_72, Val heavy_73) { if (J.T(J.Get(self, N.big, ref S[14]))) { if (((J.Gn(self, N.stun, ref S[16]) <= 0d) && !J.T(heavy_73))) { _ = (n_69 = (Val)(Lib.Min(J.N(n_69), 1d)));
}
_ = (knock_72 = (Val)((J.T(heavy_73) ? 7d : 0d)));
}
Val hit_74 = M_entities.Gloomling_69_damage(self, n_69, from_70, G_71, ((J.T(J.Get(self, N.big, ref S[17])) && !J.T(heavy_73)) ? (Val)(0.01d) : knock_72), heavy_73);
if ((J.T(J.Get(self, N.big, ref S[18])) && !J.T(J.Get(self, N.dead, ref S[19])))) { if (!J.T(heavy_73)) { _ = J.Set(self, N.air, ref S[20], false);
_ = J.M(J.Get(self, N.vel, ref S[21]), N.set, ref S[22], 0d, 0d, 0d);
} else { _ = J.Set(self, N.stun, ref S[23], 2.6d);
}
}
return hit_74;
}
public static Val Nightling_41_update(Val self, Val dt_75, Val G_76) { if (J.T(J.Get(self, N.dead, ref S[24]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[25], dt_75);
Val p_77 = J.Get(self, N.pos, ref S[26]);
Val f_78 = J.Get(J.Get(self, N.W, ref S[27]), N.fire, ref S[28]);
if (((!J.T(J.M(self, N.fall, ref S[29], dt_75, G_76)) && (J.Gn(self, N.stun, ref S[31]) <= 0d)) && !J.T(J.Get(self, N.dead, ref S[32])))) { double dx_79 = (J.Xn(f_78, ref S[33]) - J.Xn(p_77, ref S[34]));
double dz_80 = (J.Zn(f_78, ref S[35]) - J.Zn(p_77, ref S[36]));
double d_81 = (J.T(out double t1, Lib.Hypot(dx_79, dz_80)) ? t1 : 1d);
double r_82 = (J.T(J.Get(self, N.big, ref S[37])) ? 4.6d : 3.1d);
double s_83 = ((Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[38])) * 1.4d)), J.Get(self, N.sway, ref S[39])))) * 0.55d) * Lib.Min(1d, (d_81 / 14d)));
double k_84 = ((J.Gn(self, N.soak, ref S[41]) > 0d) ? 0.4d : 1d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[44]), N.rotation, ref S[45]), N.y, ref S[46], Lib.Atan2(dx_79, dz_80));
if ((d_81 > r_82)) { double nx_86 = (J.Xn(p_77, ref S[47]) + (((((dx_79 / d_81) - ((dz_80 / d_81) * s_83)) * J.Gn(self, N.speed, ref S[48])) * k_84) * J.N(dt_75)));
double nz_87 = (J.Zn(p_77, ref S[49]) + (((((dz_80 / d_81) + ((dx_79 / d_81) * s_83)) * J.Gn(self, N.speed, ref S[50])) * k_84) * J.N(dt_75)));
{ Arr t3 = J.It(M_world.colliders_153); for (int it3 = 0; it3 < t3.n; it3++) { Val c_89 = t3.a[it3];
{ if ((((J.Yn(p_77, ref S[53]) < J.N(J.Get(c_89, N.top, ref S[54]))) && !((J.Yn(p_77, ref S[57]) + 1d) < J.N((J.NN(out Val t5, J.Get(c_89, N.bottom, ref S[58])) ? t5 : (Val)((-1000000000d)))))) && ((Math.Pow((nx_86 - J.Xn(c_89, ref S[62])), 2d) + Math.Pow((nz_87 - J.Zn(c_89, ref S[63])), 2d)) < Math.Pow((J.Gn(c_89, N.r, ref S[64]) + 0.7d), 2d)))) { double a_90 = (Lib.Atan2((nx_86 - J.Xn(c_89, ref S[65])), (nz_87 - J.Zn(c_89, ref S[66]))) + (0.25d * ((J.N(J.Get(self, N.sway, ref S[68])) > 4.5d) ? 1d : (-1d))));
_ = (nx_86 = (J.Xn(c_89, ref S[69]) + (Lib.Sin(a_90) * (J.Gn(c_89, N.r, ref S[70]) + 0.75d))));
_ = (nz_87 = (J.Zn(c_89, ref S[71]) + (Lib.Cos(a_90) * (J.Gn(c_89, N.r, ref S[72]) + 0.75d))));
}
} } }
double g_88 = M_world.groundAt_143(nx_86, nz_87, (J.Yn(p_77, ref S[73]) + 2d));
if ((g_88 > (-100000000d))) { _ = J.Set(p_77, N.x, ref S[74], nx_86);
_ = J.Set(p_77, N.z, ref S[75], nz_87);
_ = J.Set(p_77, N.y, ref S[76], g_88);
}
} else if (J.T(J.Get(self, N.big, ref S[77]))) { if ((J.Set(self, N.biteT, ref S[81], (J.Gn(self, N.biteT, ref S[80]) - J.N(dt_75))) <= 0d)) { _ = J.Set(self, N.biteT, ref S[82], 3d);
_ = J.M(J.Get(self, N.W, ref S[83]), N.bite, ref S[84], 12d, p_77);
}
} else { _ = J.M(J.Get(self, N.W, ref S[85]), N.bite, ref S[86], 6d, p_77);
_ = J.Set(self, N.reward, ref S[87], 0d);
_ = J.M(self, N.die, ref S[88], G_76, false);
return default(Val);
}

Val pl_85 = J.Get(G_76, N.player, ref S[89]);
if ((((!J.T(J.Get(G_76, N.peace, ref S[90])) && (Lib.Hypot((J.Xn(J.Get(pl_85, N.pos, ref S[98]), ref S[99]) - J.Xn(p_77, ref S[100])), (J.Zn(J.Get(pl_85, N.pos, ref S[101]), ref S[102]) - J.Zn(p_77, ref S[103]))) < (J.T(J.Get(self, N.big, ref S[104])) ? 2.4d : 1.35d))) && (Math.Abs((J.Yn(J.Get(pl_85, N.pos, ref S[108]), ref S[109]) - J.Yn(p_77, ref S[110]))) < 1.6d)) && (J.Gn(pl_85, N.iframes, ref S[112]) <= 0d))) { _ = J.M(pl_85, N.hurt, ref S[113], p_77, G_76);
}
}
_ = J.M(self, N.pose, ref S[114], dt_75);
return default(Val);
}
public static Val Wick_42_ctor(Val self, Val G_91) { _ = J.Set(self, N.G, ref S[115], G_91);
_ = J.Set(self, N.t, ref S[116], 0d);
_ = J.Set(self, N.lv, ref S[117], "wick");
_ = J.Set(self, N.S, ref S[123], J.Set(J.Get(G_91, N.state, ref S[121]), N.wick, ref S[122], (Val)J.O0().Put(N.chim, J.A(0d, 0d, 0d, 0d, 0d, 0d)).Spread((J.T(out Val t7, J.Get(J.Get(G_91, N.state, ref S[119]), N.wick, ref S[120])) ? t7 : (Val)J.O0()))));
_ = J.Set(self, N.said, ref S[124], (Val)J.O0());
_ = J.Set(self, N.a, ref S[125], (Val)J.O0());
_ = J.Set(self, N.tur, ref S[126], J.A());
_ = J.Set(self, N.R, ref S[127], rng_28(4441d));
_ = J.Set(self, N.clay, ref S[128], M_beasts.skin_7(J.O(L4, 1d, 1.3d)));
_ = J.Set(self, N.wood, ref S[129], M_beasts.skin_7(J.O(L4, 0d, 1.6d)));
_ = J.Set(self, N.props, ref S[130], (Val)new Three.Group());
_ = J.Set(J.Get(J.Get(self, N.props, ref S[133]), N.userData, ref S[134]), N.level, ref S[135], "wick");
_ = J.M(J.Get(G_91, N.scene, ref S[136]), N.add, ref S[137], J.Get(self, N.props, ref S[138]));
_ = J.Set(self, N.heart, ref S[143], J.O(L5, at_30((Val)(0d), (Val)((-4d)), 1d), (J.T(J.Get(J.Get(self, N.S, ref S[139]), N.open, ref S[140])) ? 128d : 0d), !!J.T(J.Get(J.Get(self, N.S, ref S[141]), N.open, ref S[142]))));
_ = J.Set(self, N.fire, ref S[144], at_30((Val)(0d), (Val)((-4d)), default(Val)));
_ = J.M(self, N.buildSquare, ref S[145]);
_ = J.Set(self, N.homes, ref S[148], J.M(HOMES_37, N.map, ref S[146], J.F2((_5, h_94, i_95) => J.M(self, N.cottage, ref S[147], h_94, i_95))));
_ = J.M(self, N.buildMill, ref S[149]);
_ = J.M(self, N.buildBakery, ref S[150]);
_ = J.M(self, N.buildFields, ref S[151]);
_ = J.M(self, N.buildTrack, ref S[152]);
Val ring_92 = P0_43(G_91);
_ = J.Set(self, N.balloon, ref S[157], J.Set(G_91, N.balloon, ref S[156], J.New((Val)M_balloon.Balloon_25, G_91, J.A(J.O(L6, ring_92, "main", J.A(4.4d, 0d, 3d)), J.O(L6, J.CSN(at_30_v, default(Val), J.A0().AddAll(J.Get(PADS_38, N.land, ref S[153]))), "wick", J.A((-4d), 0d, (-2.5d))), J.O(L6, J.CSN(at_30_v, default(Val), J.A0().AddAll(J.Get(PADS_38, N.mill, ref S[154]))), "wick", J.A(3.6d, 0d, 3d)), J.O(L6, J.CSN(at_30_v, default(Val), J.A0().AddAll(J.Get(PADS_38, N.bluff, ref S[155]))), "wick", J.A((-3.6d), 0d, 3d))))));
_ = J.Set(self, N.sacks, ref S[167], J.M(J.A(0d, 1d, 2d), N.map, ref S[158], J.F1((_6, i_96) => { Val m_97 = J.M(sackShape_44(1d), N.mesh, ref S[159], J.Get(self, N.clay, ref S[160]), J.Get(J.Get(self, N.balloon, ref S[161]), N.o, ref S[162]), J.A((Lib.Cos(((J.N(i_96) * 2.1d) + 0.4d)) * 1.66d), 0.35d, (Lib.Sin(((J.N(i_96) * 2.1d) + 0.4d)) * 1.66d)));
_ = J.Set(J.Get(m_97, N.rotation, ref S[164]), N.y, ref S[165], ((-J.N(i_96)) * 2.1d));
_ = J.Set(m_97, N.visible, ref S[166], false);
return m_97;
})));
_ = J.Set(self, N.cargo, ref S[168], 0d);
_ = J.Set(self, N.pig, ref S[175], J.New((Val)M_pig.Pig_20, G_91, at_30(J.X(J.Get(M_world.WICK_116, N.sty, ref S[169]), ref S[170]), J.Z(J.Get(M_world.WICK_116, N.sty, ref S[171]), ref S[172]), default(Val)), "wick", J.O(L7, (J.T(J.Get(J.Get(self, N.S, ref S[173]), N.pig, ref S[174])) ? "tame" : "wild"), 2d)));
_ = J.Set(J.Get(self, N.pig, ref S[178]), N.onTame, ref S[179], J.F0((_7) => J.M(self, N.tamed, ref S[177])));
_ = J.Set(self, N.foes, ref S[180], J.A());
{ Arr t11 = (kept284 ??= J.It(J.A(J.A((-30d), 52d, 0d), J.A((-36d), 47d, 0d), J.A(24d, 50d, 0d), J.A(30d, 54d, 0d), J.A(36d, 48d, 0d), J.A((-60d), 4d, 1d), J.A((-66d), 10d, 0d), J.A((-30d), (-62d), 0d), J.A((-24d), (-58d), 0d), J.A(70d, 6d, 0d), J.A(76d, 2d, 1d), J.A(22d, (-60d), 0d), J.A(28d, (-64d), 0d), J.A((-12d), 44d, 0d)))); for (int it11 = 0; it11 < t11.n; it11++) { Val x_98 = J.At(t11.a[it11], 0d);
Val z_99 = J.At(t11.a[it11], 1d);
Val c_100 = J.At(t11.a[it11], 2d);
{ Val g_101 = J.New((J.T(c_100) ? (Val)M_entities.Gloomshell_78 : (Val)M_entities.Gloomling_69), at_30(x_98, z_99, default(Val)), J.Get(G_91, N.scene, ref S[181]), "wick");
_ = J.M(J.Get(G_91, N.gloomlings, ref S[182]), N.push, ref S[183], g_101);
_ = J.M(J.Get(self, N.foes, ref S[184]), N.push, ref S[185], g_101);
} } }
Val M_93 = J.Get(G_91, N.missions, ref S[186]);
_ = J.M(M_93, N.extra, ref S[187], "wick", "doors", "Every door open", J.F0((_8) => (Val)(true)));
_ = J.M(M_93, N.extra, ref S[188], "wick", "pig", "Hold on to Pudding", J.F0((_9) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[189]), N.open, ref S[190])))));
_ = J.M(M_93, N.extra, ref S[191], "wick", "flour", "Flour for the bluff", J.F0((_10) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[192]), N.open, ref S[193])))));
_ = J.M(M_93, N.extra, ref S[194], "wick", "seek", "Find Fitch", J.F0((_11) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[195]), N.open, ref S[196])))));
_ = J.M(M_93, N.extra, ref S[197], "wick", "derby", "The harvest derby", J.F0((_12) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[198]), N.pig, ref S[199])))));
_ = J.M(M_93, N.extra, ref S[200], "wick", "night", "The long night", J.F0((_13) => (Val)((J.N(J.M(self, N.jobs, ref S[202])) >= 3d))));
{ Arr t12 = (kept285 ??= J.It(J.A("doors", "pig", "flour", "seek", "derby", "night"))); for (int it12 = 0; it12 < t12.n; it12++) { Val k_102 = t12.a[it12];
{ if ((J.T((J.NN(out Val t13, J.Get(J.Get(G_91, N.state, ref S[203]), N.solved, ref S[204])) ? J.GetK(t13, string.Concat("m-wick-", J.S(k_102))) : default(Val))) && !J.T(J.GetK(J.Get(J.Get(G_91, N.state, ref S[205]), N.shards, ref S[206]), string.Concat("wick-", J.S(k_102)))))) { _ = J.M(M_93, N.showShard, ref S[207], J.GetK(J.Get(M_93, N.shards, ref S[208]), string.Concat("wick-", J.S(k_102))), at_30((Val)((2d + (J.N(J.M(J.A("doors", "pig", "flour", "seek", "derby", "night"), N.indexOf, ref S[209], k_102)) * 2.4d))), (Val)(8d), 2.2d), true);
}
} } }
_ = J.M(self, N.people, ref S[210]);
if (J.T(J.Get(J.Get(self, N.S, ref S[211]), N.night, ref S[212]))) { _ = J.M(self, N.festoon, ref S[213], true);
}
_ = J.Set(self, N.day, ref S[215], (Val)J.O0().Spread(J.Get(M_levels.LOOK_15, N.wick, ref S[214])));
return default(Val);
}
public static Val Wick_42_lights(Val self) { return J.M(J.M(J.Get(self, N.homes, ref S[216]), N.map, ref S[217], J.F1((_15, h_103) => J.Get(h_103, N.lamp, ref S[218]))), N.concat, ref S[219], J.A(J.Get(self, N.oven, ref S[220]), J.Get(self, N.fireLamp, ref S[221])));
}
public static Val Wick_42_jobs(Val self) { Val S_104 = J.Get(self, N.S, ref S[222]);
return (Val)(((((J.T(J.Get(S_104, N.pig, ref S[223])) ? 1d : 0d) + (J.T(J.Get(S_104, N.flour, ref S[224])) ? 1d : 0d)) + (J.T(J.Get(S_104, N.seek, ref S[225])) ? 1d : 0d)) + (J.T(J.Get(S_104, N.derby, ref S[226])) ? 1d : 0d)));
}
public static Val Wick_42_put(Val self, Val m_105, Val p_106, Val p17_2) { Val ry_107 = J.Def(p17_2) ? p17_2 : (Val)(0d);
_ = J.M(J.Get(m_105, N.position, ref S[227]), N.copy, ref S[228], p_106);
_ = J.Set(J.Get(m_105, N.rotation, ref S[230]), N.y, ref S[231], ry_107);
_ = J.M(J.Get(self, N.props, ref S[232]), N.add, ref S[233], m_105);
return m_105;
}
public static Val Wick_42_lamp(Val self, Val pos_108, Val r_109, Val lit_110) { Val L_111 = (Val)J.O0().Put(N.pos, pos_108).Put(N.top, J.M(J.M(pos_108, N.clone, ref S[234]), N.setY, ref S[235], (J.Yn(pos_108, ref S[236]) + 0.4d))).Put(N.lit, lit_110).Put(N.grow, (J.T(lit_110) ? 1d : 0d)).Put(N.r, r_109).Getter(N.radius, J.F0((self19) => { return (Val)((J.T(J.Get(self19, N.lit, ref S[237])) ? (J.Gn(self19, N.r, ref S[238]) * (1d - Math.Pow((1d - J.N(J.Get(self19, N.grow, ref S[239]))), 3d))) : 0d));
})).Put(N.kindle, J.F0((self20) => { _ = J.Set(self20, N.lit, ref S[240], true);
return default(Val);
})).Put(N.update, J.F0((self21) => { return default(Val);
})).Put(N.beacon, J.O(L8, false));
return L_111;
}
public static Val Wick_42_cottage(Val self, Val h_112, Val i_113) { Val o_120 = default(Val);
Val wall_121 = default(Val);
Val th_125 = default(Val);
Val M_131 = default(Val);
Val p_114 = at_30(J.X(h_112, ref S[241]), J.Z(h_112, ref S[242]), default(Val));
Val c_115 = at_30((Val)(0d), (Val)((-4d)), default(Val));
double ry_116 = Lib.Atan2((J.Xn(c_115, ref S[243]) - J.Xn(p_114, ref S[244])), (J.Zn(c_115, ref S[245]) - J.Zn(p_114, ref S[246])));
Val s_117 = J.New((Val)M_beasts.Sculpt_13);
double T_118 = 6964784d;
Val g_119 = (Val)new Three.Group();
o_120 = (Val)new Three.Color();
wall_121 = (Val)new Three.Color(J.Get(h_112, N.col, ref S[247]));
Val R_122 = rng_28((97d + (J.N(i_113) * 131d)));
_ = J.M(s_117, N.add, ref S[248], box_29(((L2_35 * 2d) + 0.3d), 0.9d, ((W2_34 * 2d) + 0.3d)), J.F1((_23, q_138) => J.M(J.M(o_120, N.set, ref S[249], 10129544d), N.multiplyScalar, ref S[250], (0.85d + ((0.25d * Lib.Sin(J.N(J.Add((Val)((J.Xn(q_138, ref S[251]) * 5d)), i_113)))) * Lib.Sin((J.Zn(q_138, ref S[252]) * 4d)))))), J.A(0d, 0.1d, 0d));
_ = J.M(s_117, N.add, ref S[253], box_29((L2_35 * 2d), (EAVE_32 + 0.4d), (W2_34 * 2d)), J.F1((_24, q_139) => J.M(J.M(o_120, N.copy, ref S[254], wall_121), N.multiplyScalar, ref S[255], (0.9d + (0.12d * ((J.Yn(q_139, ref S[256]) / EAVE_32) + 0.5d))))), J.A(0d, ((EAVE_32 + 0.4d) / 2d), 0d));
{ Arr t15 = (kept286 ??= J.It(J.A((-1d), 1d))); for (int it15 = 0; it15 < t15.n; it15++) { Val e_140 = t15.a[it15];
{ Val tri_141 = (Val)new Three.Shape();
_ = J.M(tri_141, N.moveTo, ref S[257], (-W2_34), 0d);
_ = J.M(tri_141, N.lineTo, ref S[258], W2_34, 0d);
_ = J.M(tri_141, N.lineTo, ref S[259], 0d, ((RIDGE_33 - EAVE_32) - 0.35d));
_ = J.M(tri_141, N.closePath, ref S[260]);
Val gb_142 = (Val)new Three.ExtrudeGeometry(tri_141, J.O(L9, 0.24d, false));
_ = J.M(s_117, N.add, ref S[261], gb_142, wall_121, J.A((J.N(e_140) * (L2_35 - 0.12d)), (EAVE_32 + 0.1d), 0d), J.A(0d, (Math.PI / 2d), 0d));
_ = J.M(s_117, N.add, ref S[262], M_beasts.tube_10(J.M(J.A(J.A((J.N(e_140) * (L2_35 + 0.05d)), EAVE_32, (-W2_34)), J.A((J.N(e_140) * (L2_35 + 0.05d)), (RIDGE_33 - 0.4d), 0d), J.A((J.N(e_140) * (L2_35 + 0.05d)), EAVE_32, W2_34)), N.map, ref S[263], J.F1((_25, q_143) => q_143)), J.A(0.13d, 0.13d, 0.13d), 6d, 2d, default(Val)), T_118);
_ = J.M(s_117, N.add, ref S[264], box_29(0.2d, ((RIDGE_33 - EAVE_32) - 0.4d), 0.22d), T_118, J.A((J.N(e_140) * (L2_35 + 0.05d)), (((RIDGE_33 + EAVE_32) / 2d) - 0.2d), 0d));
} } }
{ Arr t16 = (kept287 ??= J.It(J.A((-1d), 1d))); for (int it16 = 0; it16 < t16.n; it16++) { Val e_144 = t16.a[it16];
{ { Arr t17 = J.It(J.A((-L2_35), (-1.6d), 1.6d, L2_35)); for (int it17 = 0; it17 < t17.n; it17++) { Val x_145 = t17.a[it17];
{ _ = J.M(s_117, N.add, ref S[265], box_29(0.26d, (EAVE_32 + 0.2d), 0.2d), T_118, J.A(x_145, ((EAVE_32 / 2d) + 0.2d), (J.N(e_144) * (W2_34 + 0.02d))));
} } }
_ = J.M(s_117, N.add, ref S[266], box_29(((L2_35 * 2d) + 0.2d), 0.24d, 0.22d), T_118, J.A(0d, (EAVE_32 + 0.1d), (J.N(e_144) * (W2_34 + 0.04d))));
} } }
_ = J.M(s_117, N.add, ref S[267], box_29(1.5d, 2.3d, 0.2d), 8014380d, J.A(0d, 1.35d, (W2_34 + 0.06d)));
_ = J.M(s_117, N.add, ref S[268], box_29(1.75d, 0.2d, 0.36d), T_118, J.A(0d, 2.56d, (W2_34 + 0.1d)));
_ = J.M(s_117, N.add, ref S[269], box_29(1.9d, 0.24d, 0.9d), 9406591d, J.A(0d, 0.3d, (W2_34 + 0.5d)));
_ = J.M(s_117, N.add, ref S[270], M_beasts.egg_8(0.08d, 0.08d, 0.08d, Val.Null, 10d, default(Val)), 14198848d, J.A(0.5d, 1.35d, (W2_34 + 0.22d)));
double slope_123 = Lib.Atan2((RIDGE_33 - EAVE_32), (W2_34 + OVER_36));
double len_124 = Lib.Hypot((RIDGE_33 - EAVE_32), (W2_34 + OVER_36));
th_125 = (Val)new Three.Color(J.Get(h_112, N.roof, ref S[271]));
{ Arr t18 = (kept288 ??= J.It(J.A((-1d), 1d))); for (int it18 = 0; it18 < t18.n; it18++) { Val e_146 = t18.a[it18];
{ Val sl_147 = (Val)new Three.BoxGeometry(((L2_35 * 2d) + 1.5d), 0.5d, (len_124 + 0.1d), 36d, 2d, 14d);
Val P_148 = J.Get(J.Get(sl_147, N.attributes, ref S[272]), N.position, ref S[273]);
{ double k_149 = 0d;
for (; (k_149 < J.N(J.Get(P_148, N.count, ref S[275]))); k_149++) { { double x_150 = J.N(J.M(P_148, N.getX, ref S[276], k_149));
double y_151 = J.N(J.M(P_148, N.getY, ref S[277], k_149));
double z_152 = J.N(J.M(P_148, N.getZ, ref S[278], k_149));
if ((y_151 > 0.1d)) { _ = J.M(P_148, N.setY, ref S[279], k_149, ((y_151 + (0.05d * Lib.Sin(((x_150 * 7d) + (Lib.Sin((z_152 * 3d)) * 2d))))) - (0.06d * (((z_152 * 2.2d) + 9d) % 1d))));
}
if ((z_152 > ((len_124 / 2d) - 0.05d))) { _ = J.M(P_148, N.setY, ref S[280], k_149, ((y_151 - 0.12d) + (0.1d * Lib.Sin((x_150 * 11d)))));
}
if ((Math.Abs(x_150) > (L2_35 + 0.7d))) { _ = J.M(P_148, N.setY, ref S[281], k_149, ((y_151 * 0.6d) - 0.05d));
}
} } }
_ = J.M(sl_147, N.computeVertexNormals, ref S[282]);
_ = J.M(s_117, N.add, ref S[283], sl_147, J.F1((_26, q_153) => J.M(J.M(o_120, N.copy, ref S[284], th_125), N.multiplyScalar, ref S[285], ((0.74d + (0.3d * Math.Abs(Lib.Sin(((J.Xn(q_153, ref S[286]) * 9d) + (Lib.Sin((J.Zn(q_153, ref S[287]) * 4d)) * 1.5d)))))) + (0.12d * Lib.Sin((J.Zn(q_153, ref S[288]) * 14d)))))), J.A(0d, (((RIDGE_33 + EAVE_32) / 2d) - 0.22d), ((J.N(e_146) * (W2_34 + OVER_36)) / 2d)), J.A((J.N(e_146) * slope_123), 0d, 0d), J.A(1d, 1d, e_146));
} } }
_ = J.M(s_117, N.add, ref S[289], M_beasts.tube_10(J.A(J.A(((-L2_35) - 0.8d), (RIDGE_33 + 0.02d), 0d), J.A(0d, (RIDGE_33 - 0.04d), 0d), J.A((L2_35 + 0.8d), (RIDGE_33 + 0.02d), 0d)), J.A(0.32d, 0.3d, 0.32d), 10d, 16d, default(Val)), J.F1((_27, q_154) => J.M(J.M(o_120, N.copy, ref S[290], th_125), N.multiplyScalar, ref S[291], (0.8d + (0.2d * Lib.Sin((J.Xn(q_154, ref S[292]) * 6d)))))));
double cx_126 = ((J.T((J.N(i_113) % 2d)) ? 1d : (-1d)) * 2.7d);
{ double k_155 = 0d;
for (; (k_155 < 7d); k_155++) { { _ = J.M(s_117, N.add, ref S[293], box_29((1.25d - (k_155 * 0.03d)), 0.62d, (1.15d - (k_155 * 0.03d))), J.M(J.M(J.M(o_120, N.set, ref S[294], 10508868d), N.multiplyScalar, ref S[295], (0.85d + (J.N(J.C(R_122)) * 0.3d))), N.clone, ref S[296]), J.A((cx_126 + ((J.N(J.C(R_122)) - 0.5d) * 0.06d)), (4.7d + (k_155 * 0.56d)), ((J.N(J.C(R_122)) - 0.5d) * 0.06d)), J.A(0d, ((J.N(J.C(R_122)) - 0.5d) * 0.05d), 0d));
} } }
_ = J.M(s_117, N.add, ref S[297], box_29(1.5d, 0.3d, 1.4d), 9076856d, J.A(cx_126, 8.45d, 0d));
_ = J.M(s_117, N.add, ref S[298], M_beasts.lathe_11(J.A(J.A(0.36d, 0d), J.A(0.42d, 0.5d), J.A(0.33d, 0.62d), J.A(0.26d, 0.5d), J.A(0.24d, 0.05d)), Val.Null, 16d), 12085308d, J.A(cx_126, 8.55d, 0d));
_ = J.M(s_117, N.add, ref S[299], M_beasts.egg_8(0.55d, 0.62d, 0.55d, Val.Null, 18d, default(Val)), 8018490d, J.A((L2_35 - 0.4d), 0.65d, (W2_34 + 1d)));
{ double k_156 = 0d;
for (; (k_156 < 5d); k_156++) { { _ = J.M(s_117, N.add, ref S[300], M_beasts.tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.9d, 0.02d, 0d)), J.A(0.16d, 0.15d), 8d, 0d, default(Val)), 9069632d, J.A((((-L2_35) + 0.2d) + ((k_156 % 3d) * 0.02d)), (0.3d + ((k_156 > 2d) ? 0.3d : 0d)), ((W2_34 + 0.65d) + ((k_156 % 3d) * 0.32d))));
} } }
_ = J.Set(J.M(s_117, N.mesh, ref S[303], J.Get(self, N.clay, ref S[304]), g_119), N.receiveShadow, ref S[305], true);
Val wm_127 = (Val)new Three.MeshBasicMaterial(J.O(L10, 2302508d));
Val ws_128 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t20 = J.It(J.A(J.A((-3.1d), (W2_34 + 0.08d), 0d), J.A(3.1d, (W2_34 + 0.08d), 0d), J.A((-3.1d), ((-W2_34) - 0.08d), 0d), J.A(0d, ((-W2_34) - 0.08d), 0d), J.A((L2_35 + 0.08d), 0.9d, 1d), J.A(((-L2_35) - 0.08d), 0.9d, 1d))); for (int it20 = 0; it20 < t20.n; it20++) { Val x_157 = J.At(t20.a[it20], 0d);
Val z_158 = J.At(t20.a[it20], 1d);
Val r_159 = J.At(t20.a[it20], 2d);
{ _ = J.M(ws_128, N.add, ref S[306], (Val)new Three.BoxGeometry((J.T(r_159) ? 0.1d : 1.1d), 1d, (J.T(r_159) ? 1.1d : 0.1d)), 16777215d, J.A(x_157, 1.75d, z_158));
} } }
Val win_129 = J.M(ws_128, N.mesh, ref S[307], wm_127, g_119);
_ = J.Set(win_129, N.castShadow, ref S[308], false);
Val fr_130 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t21 = J.It(J.A(J.A((-3.1d), (W2_34 + 0.12d), 0d), J.A(3.1d, (W2_34 + 0.12d), 0d), J.A((-3.1d), ((-W2_34) - 0.12d), 0d), J.A(0d, ((-W2_34) - 0.12d), 0d), J.A((L2_35 + 0.12d), 0.9d, 1d), J.A(((-L2_35) - 0.12d), 0.9d, 1d))); for (int it21 = 0; it21 < t21.n; it21++) { Val x_160 = J.At(t21.a[it21], 0d);
Val z_161 = J.At(t21.a[it21], 1d);
Val r_162 = J.At(t21.a[it21], 2d);
{ _ = J.M(fr_130, N.add, ref S[309], box_29((J.T(r_162) ? 0.12d : 1.4d), 0.16d, (J.T(r_162) ? 1.4d : 0.16d)), T_118, J.A(x_160, 1.2d, z_161));
_ = J.M(fr_130, N.add, ref S[310], box_29((J.T(r_162) ? 0.1d : 0.1d), 1.1d, 0.1d), T_118, J.A(x_160, 1.75d, z_161));
_ = J.M(fr_130, N.add, ref S[311], box_29((J.T(r_162) ? 0.1d : 1.1d), 0.08d, (J.T(r_162) ? 1.1d : 0.1d)), T_118, J.A(x_160, 1.8d, z_161));
} } }
_ = J.M(fr_130, N.mesh, ref S[312], J.Get(self, N.clay, ref S[313]), g_119);
_ = J.M(self, N.put, ref S[314], g_119, p_114, ry_116);
M_131 = J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[315], ry_116), N.setPosition, ref S[316], p_114);
Val w_132 = J.F3((_28, x_163, y_164, z_165) => J.M((Val)new Three.Vector3(x_163, y_164, z_165), N.applyMatrix4, ref S[317], M_131));
{ Arr t22 = (kept289 ??= J.It(J.A((-1d), 1d))); for (int it22 = 0; it22 < t22.n; it22++) { Val e_166 = t22.a[it22];
{ _ = J.M(M_world.ramps_154, N.push, ref S[318], J.O(L11, J.C(w_132, 0d, (EAVE_32 + 0.12d), (J.N(e_166) * (W2_34 + OVER_36))), J.C(w_132, 0d, (RIDGE_33 + 0.1d), 0d), (L2_35 + 0.75d), 1d));
} } }
{ Arr t23 = (kept290 ??= J.It(J.A((-2.9d), 0d, 2.9d))); for (int it23 = 0; it23 < t23.n; it23++) { Val x_167 = t23.a[it23];
{ { Arr t24 = (kept291 ??= J.It(J.A((-1.5d), 1.5d))); for (int it24 = 0; it24 < t24.n; it24++) { Val z_168 = t24.a[it24];
{ Val q_169 = J.C(w_132, x_167, 0d, z_168);
_ = J.M(M_world.colliders_153, N.push, ref S[319], J.O(L12, J.X(q_169, ref S[320]), J.Z(q_169, ref S[321]), 1.9d, ((J.Yn(p_114, ref S[322]) + EAVE_32) - 0.35d)));
} } }
} } }
Val ct_133 = J.C(w_132, cx_126, 0d, 0d);
_ = J.M(M_world.colliders_153, N.push, ref S[323], J.O(L13, J.X(ct_133, ref S[324]), J.Z(ct_133, ref S[325]), 0.5d, (J.Yn(p_114, ref S[326]) + 8.3d), (J.Yn(p_114, ref S[327]) + 4d)));
{ Arr t25 = J.It(J.A(J.A((L2_35 - 0.4d), (W2_34 + 1d), 0.8d, 1.27d), J.A(((-L2_35) + 0.7d), (W2_34 + 1d), 0.9d, 0.8d))); for (int it25 = 0; it25 < t25.n; it25++) { Val x_170 = J.At(t25.a[it25], 0d);
Val z_171 = J.At(t25.a[it25], 1d);
Val r_172 = J.At(t25.a[it25], 2d);
Val t_173 = J.At(t25.a[it25], 3d);
{ Val q_174 = J.C(w_132, x_170, 0d, z_171);
_ = J.M(J.Get(J.Get(self, N.G, ref S[328]), N.platforms, ref S[329]), N.push, ref S[330], J.O(L14, J.X(q_174, ref S[331]), J.Z(q_174, ref S[332]), r_172, J.Add(J.Y(p_114, ref S[333]), t_173), (J.Yn(p_114, ref S[334]) - 0.2d), true));
} } }
Val top_134 = J.C(w_132, cx_126, 9.2d, 0d);
Val lamp_135 = J.M(self, N.lamp, ref S[335], J.M(top_134, N.clone, ref S[336]), 19d, !!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[337]), N.chim, ref S[338]), i_113)));
Val glow_136 = M_fx.glowSprite_24((Val)(16752704d), 0.01d, 0.9d);
_ = J.M(J.Get(glow_136, N.position, ref S[339]), N.copy, ref S[340], top_134);
_ = J.M(J.Get(self, N.props, ref S[341]), N.add, ref S[342], glow_136);
Val gl_137 = M_fx.glowSprite_24((Val)(16758880d), 0.01d, 0.4d);
_ = J.M(J.Get(gl_137, N.position, ref S[343]), N.copy, ref S[344], J.C(w_132, 0d, 1.7d, (W2_34 + 1d)));
_ = J.M(J.Get(self, N.props, ref S[345]), N.add, ref S[346], gl_137);
return (Val)J.O0().Spread(h_112).Put(N.i, i_113).Put(N.p, p_114).Put(N.w, w_132).Put(N.ry, ry_116).Put(N.top, top_134).Put(N.lamp, lamp_135).Put(N.glow, glow_136).Put(N.gl, gl_137).Put(N.wm, wm_127).Put(N.door, J.C(w_132, 0d, 0d, (W2_34 + 2.4d)));
}
public static Val Wick_42_buildSquare(Val self) { Val f_175 = J.Get(self, N.fire, ref S[347]);
Val s_176 = J.New((Val)M_beasts.Sculpt_13);
Val R_177 = rng_28(77d);
{ double i_183 = 0d;
for (; (i_183 < 14d); i_183++) { { double a_184 = ((i_183 / 14d) * TAU_27);
_ = J.M(s_176, N.add, ref S[348], M_beasts.egg_8(0.5d, 0.38d, 0.42d, Val.Null, 10d, 3d), J.M((Val)new Three.Color(9407122d), N.multiplyScalar, ref S[349], (0.8d + (J.N(J.C(R_177)) * 0.35d))), J.A((Lib.Cos(a_184) * 2.35d), 0.18d, (Lib.Sin(a_184) * 2.35d)), J.A(0d, (-a_184), 0d));
} } }
{ double i_185 = 0d;
for (; (i_185 < 9d); i_185++) { { double a_186 = ((i_185 / 9d) * TAU_27);
_ = J.M(s_176, N.add, ref S[350], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_186) * 1.75d), 0d, (Lib.Sin(a_186) * 1.75d)), J.A((Lib.Cos((a_186 + 0.3d)) * 0.15d), 3.1d, (Lib.Sin((a_186 + 0.3d)) * 0.15d))), J.A(0.2d, 0.13d), 8d, 0d, default(Val)), J.M((Val)new Three.Color(6964784d), N.multiplyScalar, ref S[351], (0.8d + (J.N(J.C(R_177)) * 0.4d))));
} } }
_ = J.M(self, N.put, ref S[352], J.M(s_176, N.mesh, ref S[353], J.Get(self, N.clay, ref S[354])), f_175);
_ = J.M(M_world.colliders_153, N.push, ref S[355], J.O(L12, J.X(f_175, ref S[356]), J.Z(f_175, ref S[357]), 2.1d, (J.Yn(f_175, ref S[358]) + 1.6d)));
_ = J.Set(self, N.fireLamp, ref S[363], J.M(self, N.lamp, ref S[359], J.M(f_175, N.clone, ref S[360]), 26d, !!J.T(J.Get(J.Get(self, N.S, ref S[361]), N.night, ref S[362]))));
_ = J.Set(self, N.flame, ref S[364], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Tmp(out Val t26, J.M(J.Get(J.Get(self, N.flame, ref S[365]), N.position, ref S[366]), N.copy, ref S[367], f_175)), N.y, ref S[369], (J.Yn(t26, ref S[368]) + 2.4d));
_ = J.Set(self, N.halo, ref S[370], M_fx.glowSprite_24((Val)(16747056d), 0.01d, 0.4d));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[371]), N.position, ref S[372]), N.copy, ref S[373], J.Get(J.Get(self, N.flame, ref S[374]), N.position, ref S[375]));
_ = J.M(J.Get(self, N.props, ref S[376]), N.add, ref S[377], J.Get(self, N.flame, ref S[378]), J.Get(self, N.halo, ref S[379]));
_ = J.Set(self, N.fuel, ref S[380], 100d);
_ = J.Set(self, N.flare, ref S[381], 0d);
Val b_178 = J.Set(self, N.bellAt, ref S[382], at_30((Val)(6.5d), (Val)(5d), default(Val)));
Val q_179 = J.New((Val)M_beasts.Sculpt_13);
double T_180 = 8016948d;
{ Arr t27 = (kept292 ??= J.It(J.A((-1d), 1d))); for (int it27 = 0; it27 < t27.n; it27++) { Val e_187 = t27.a[it27];
{ _ = J.M(q_179, N.add, ref S[383], M_beasts.tube_10(J.A(J.A((J.N(e_187) * 1.1d), (-0.3d), 0.5d), J.A((J.N(e_187) * 0.95d), 3.1d, 0d)), J.A(0.16d, 0.13d), 8d, 0d, default(Val)), T_180);
_ = J.M(q_179, N.add, ref S[384], M_beasts.tube_10(J.A(J.A((J.N(e_187) * 1.1d), (-0.3d), (-0.5d)), J.A((J.N(e_187) * 0.95d), 3.1d, 0d)), J.A(0.16d, 0.13d), 8d, 0d, default(Val)), T_180);
} } }
_ = J.M(q_179, N.add, ref S[385], M_beasts.tube_10(J.A(J.A((-1.3d), 3.1d, 0d), J.A(1.3d, 3.1d, 0d)), J.A(0.15d, 0.15d), 8d, 0d, default(Val)), T_180);
_ = J.M(self, N.put, ref S[386], J.M(q_179, N.mesh, ref S[387], J.Get(self, N.wood, ref S[388])), b_178, (-0.6d));
_ = J.M(M_world.colliders_153, N.push, ref S[389], J.O(L12, J.X(b_178, ref S[390]), J.Z(b_178, ref S[391]), 0.9d, (J.Yn(b_178, ref S[392]) + 3d)));
Val m_181 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(m_181, N.add, ref S[393], M_beasts.lathe_11(J.A(J.A(0.72d, (-1.2d)), J.A(0.62d, (-1.05d)), J.A(0.48d, (-0.5d)), J.A(0.34d, (-0.12d)), J.A(0.02d, 0d)), Val.Null, 28d), 13145660d);
_ = J.Set(self, N.bell, ref S[399], J.M(m_181, N.mesh, ref S[394], M_beasts.skin_7(J.O(L15, 4d)), J.Get(self, N.props, ref S[395]), J.A(J.X(b_178, ref S[396]), (J.Yn(b_178, ref S[397]) + 3d), J.Z(b_178, ref S[398]))));
_ = J.Set(self, N.ringT, ref S[400], 0d);
Val ss_182 = sackShape_44(1.5d);
_ = J.Set(self, N.sack, ref S[404], J.M(ss_182, N.mesh, ref S[401], J.Get(self, N.clay, ref S[402]), J.Get(self, N.bell, ref S[403]), J.A(0d, (-1.45d), 0d)));
_ = J.Set(J.Get(self, N.sack, ref S[408]), N.visible, ref S[409], !J.T(J.Get(J.Get(self, N.S, ref S[406]), N.open, ref S[407])));
{ Arr t29 = (kept293 ??= J.It(J.A(J.A((-6d), 4.5d, 0.3d), J.A((-7d), (-7d), 1.9d), J.A(7.4d, (-8d), (-1.2d))))); for (int it29 = 0; it29 < t29.n; it29++) { Val x_188 = J.At(t29.a[it29], 0d);
Val z_189 = J.At(t29.a[it29], 1d);
Val r_190 = J.At(t29.a[it29], 2d);
{ Val t_191 = J.New((Val)M_beasts.Sculpt_13);
Val p_192 = at_30(x_188, z_189, default(Val));
_ = J.M(t_191, N.add, ref S[410], box_29(3d, 0.16d, 1d), 11040840d, J.A(0d, 0.95d, 0d));
{ Arr t30 = (kept294 ??= J.It(J.A((-1d), 1d))); for (int it30 = 0; it30 < t30.n; it30++) { Val e_193 = t30.a[it30];
{ _ = J.M(t_191, N.add, ref S[411], box_29(2.8d, 0.14d, 0.42d), 9068600d, J.A(0d, 0.52d, (J.N(e_193) * 0.95d)));
{ Arr t31 = (kept295 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val k_194 = t31.a[it31];
{ _ = J.M(t_191, N.add, ref S[412], box_29(0.14d, 0.95d, 0.9d), 8016948d, J.A((J.N(k_194) * 1.1d), 0.45d, 0d));
} } }
} } }
_ = J.M(t_191, N.add, ref S[413], M_beasts.egg_8(0.3d, 0.24d, 0.3d, Val.Null, 14d, default(Val)), 14187050d, J.A(0.4d, 1.2d, 0.1d));
_ = J.M(t_191, N.add, ref S[414], M_beasts.egg_8(0.24d, 0.16d, 0.18d, Val.Null, 12d, default(Val)), 13144138d, J.A((-0.6d), 1.12d, (-0.1d)));
_ = J.M(self, N.put, ref S[415], J.M(t_191, N.mesh, ref S[416], J.Get(self, N.clay, ref S[417])), p_192, r_190);
_ = J.M(M_world.colliders_153, N.push, ref S[418], J.O(L12, J.X(p_192, ref S[419]), J.Z(p_192, ref S[420]), 1d, (J.Yn(p_192, ref S[421]) + 1.05d)));
} } }
return default(Val);
}
public static Val Wick_42_buildMill(Val self) { Val o_200 = default(Val);
Val G_195 = J.Get(self, N.G, ref S[422]);
Val m_196 = J.Get(M_world.WICK_116, N.mill, ref S[423]);
Val p_197 = at_30(J.X(m_196, ref S[424]), J.Z(m_196, ref S[425]), default(Val));
Val s_198 = J.New((Val)M_beasts.Sculpt_13);
double T_199 = 6964784d;
o_200 = (Val)new Three.Color();
_ = J.M(s_198, N.add, ref S[426], M_beasts.lathe_11(J.A(J.A(4.3d, (-1.5d)), J.A(4.2d, 0.6d), J.A(3.5d, 5d), J.A(3d, 9.6d), J.A(3.35d, 9.8d), J.A(3.35d, 10.2d)), Val.Null, 40d), J.F1((_31, q_209) => J.M(J.M(o_200, N.set, ref S[427], ((J.Yn(q_209, ref S[429]) < 0.9d) ? 9801094d : 15392712d)), N.multiplyScalar, ref S[430], (0.92d + ((0.1d * Lib.Sin((J.Yn(q_209, ref S[431]) * 6d))) * Lib.Sin((Lib.Atan2(J.Xn(q_209, ref S[432]), J.Zn(q_209, ref S[433])) * 9d)))))));
{ Arr t32 = (kept296 ??= J.It(J.A(3.4d, 6.6d))); for (int it32 = 0; it32 < t32.n; it32++) { Val y_210 = t32.a[it32];
{ _ = J.M(s_198, N.add, ref S[434], (Val)new Three.TorusGeometry((3.95d - (J.N(y_210) * 0.1d)), 0.14d, 8d, 40d), T_199, J.A(0d, y_210, 0d), J.A((Math.PI / 2d), 0d, 0d));
} } }
_ = J.M(s_198, N.add, ref S[435], M_beasts.lathe_11(J.A(J.A(3.75d, 10d), J.A(3.6d, 10.3d), J.A(2.4d, 11.9d), J.A(0.9d, 13.3d), J.A(0.02d, 13.7d)), Val.Null, 40d), J.F1((_32, q_211) => J.M(J.M(o_200, N.set, ref S[436], 11567676d), N.multiplyScalar, ref S[437], (0.78d + (0.28d * Math.Abs(Lib.Sin(((Lib.Atan2(J.Xn(q_211, ref S[438]), J.Zn(q_211, ref S[439])) * 22d) + J.Yn(q_211, ref S[440])))))))));
double ry_201 = 0.85d;
_ = J.M(self, N.put, ref S[441], J.M(s_198, N.mesh, ref S[442], J.Get(self, N.clay, ref S[443])), p_197, ry_201);
_ = J.M(M_world.colliders_153, N.push, ref S[444], J.O(L12, J.X(p_197, ref S[445]), J.Z(p_197, ref S[446]), 3.9d, (J.Yn(p_197, ref S[447]) + 10d)));
_ = J.M(J.Get(G_195, N.platforms, ref S[448]), N.push, ref S[449], J.O(L14, J.X(p_197, ref S[450]), J.Z(p_197, ref S[451]), 2d, (J.Yn(p_197, ref S[452]) + 12.2d), (J.Yn(p_197, ref S[453]) + 11.8d), true));
_ = J.Set(self, N.millTop, ref S[457], J.M(J.M(p_197, N.clone, ref S[454]), N.setY, ref S[455], (J.Yn(p_197, ref S[456]) + 12.2d)));
double fx_202 = Lib.Sin(ry_201);
double fz_203 = Lib.Cos(ry_201);
Val hub_204 = J.Set(self, N.hub, ref S[461], (Val)new Three.Vector3((J.Xn(p_197, ref S[458]) + (fx_202 * 3.7d)), (J.Yn(p_197, ref S[459]) + 9d), (J.Zn(p_197, ref S[460]) + (fz_203 * 3.7d))));
Val sails_205 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(sails_205, N.add, ref S[462], M_beasts.egg_8(0.5d, 0.5d, 0.7d, Val.Null, 16d, default(Val)), 8016948d);
{ double i_212 = 0d;
for (; (i_212 < 4d); i_212++) { { double c_214 = default(double);
double d_215 = default(double);
double a_213 = ((i_212 * TAU_27) / 4d);
c_214 = Lib.Cos(a_213);
d_215 = Lib.Sin(a_213);
Val pt_216(double r_222, double w_223, double z_224) => J.A(((c_214 * r_222) - (d_215 * w_223)), ((d_215 * r_222) + (c_214 * w_223)), z_224);
_ = J.M(sails_205, N.add, ref S[463], M_beasts.tube_10(J.A(pt_216(0d, 0d, 0d), pt_216(8.2d, 0d, 0d)), J.A(0.17d, 0.1d), 8d, 0d, default(Val)), T_199);
{ double k_225 = 0d;
for (; (k_225 < 6d); k_225++) { { _ = J.M(sails_205, N.add, ref S[464], M_beasts.tube_10(J.A(pt_216((2.2d + (k_225 * 1.15d)), 0d, 0d), pt_216((2.2d + (k_225 * 1.15d)), 1.7d, 0d)), J.A(0.05d, 0.05d), 5d, 0d, default(Val)), T_199);
} } }
Val cl_217 = (Val)new Three.BufferGeometry();
Val a0_218 = pt_216(2d, 0.05d, 0.08d);
Val b0_219 = pt_216(8.1d, 0.05d, 0.08d);
Val c0_220 = pt_216(8.1d, 1.7d, (-0.12d));
Val d0_221 = pt_216(2d, 1.7d, (-0.12d));
_ = J.M(cl_217, N.setAttribute, ref S[465], "position", (Val)new Three.Float32BufferAttribute((Val)J.A0().AddAll(a0_218).AddAll(b0_219).AddAll(c0_220).AddAll(a0_218).AddAll(c0_220).AddAll(d0_221).AddAll(a0_218).AddAll(c0_220).AddAll(b0_219).AddAll(a0_218).AddAll(d0_221).AddAll(c0_220), 3d));
_ = J.M(cl_217, N.computeVertexNormals, ref S[466]);
_ = J.M(sails_205, N.add, ref S[467], cl_217, (J.T((i_212 % 2d)) ? 14178362d : 16050380d));
} } }
_ = J.Set(self, N.sails, ref S[474], J.M(sails_205, N.mesh, ref S[468], J.Get(self, N.clay, ref S[469]), J.Get(self, N.props, ref S[470]), J.A(J.X(hub_204, ref S[471]), J.Y(hub_204, ref S[472]), J.Z(hub_204, ref S[473]))));
_ = J.Set(J.Get(J.Get(self, N.sails, ref S[477]), N.rotation, ref S[478]), N.y, ref S[479], ry_201);
_ = J.Set(self, N.spin, ref S[480], 0d);
_ = J.Set(self, N.grindT, ref S[481], 0d);
Val c_206 = J.New((Val)M_beasts.Sculpt_13);
Val d_207 = J.CSN(at_30_v, default(Val), J.A0().AddAll(J.Get(PADS_38, N.mill, ref S[482])));
_ = J.M(c_206, N.add, ref S[483], box_29(1.5d, 0.14d, 6d), 11040840d);
{ Arr t34 = (kept297 ??= J.It(J.A((-1d), 1d))); for (int it34 = 0; it34 < t34.n; it34++) { Val e_226 = t34.a[it34];
{ _ = J.M(c_206, N.add, ref S[484], box_29(0.12d, 0.4d, 6d), 8016948d, J.A((J.N(e_226) * 0.75d), 0.2d, 0d));
} } }
Val ch_208 = J.M(self, N.put, ref S[485], J.M(c_206, N.mesh, ref S[486], J.Get(self, N.clay, ref S[487])), J.M(J.M(J.M(J.M(v_25, N.copy, ref S[488], p_197), N.lerp, ref S[489], d_207, 0.55d), N.setY, ref S[490], (J.Yn(p_197, ref S[491]) + 1.6d)), N.clone, ref S[492]));
_ = J.M(ch_208, N.lookAt, ref S[493], (Val)new Three.Vector3(J.X(d_207, ref S[494]), (J.Yn(d_207, ref S[495]) + 0.6d), J.Z(d_207, ref S[496])));
_ = J.Set(self, N.chute, ref S[501], J.M(J.M(J.M(p_197, N.clone, ref S[497]), N.lerp, ref S[498], d_207, 0.35d), N.setY, ref S[499], (J.Yn(p_197, ref S[500]) + 3d)));
return default(Val);
}
public static Val Wick_42_buildBakery(Val self) { Val o_229 = default(Val);
Val p_227 = at_30((Val)((J.Xn(J.Get(M_world.WICK_116, N.bluff, ref S[502]), ref S[503]) + 5d)), (Val)((J.Zn(J.Get(M_world.WICK_116, N.bluff, ref S[504]), ref S[505]) - 6d)), default(Val));
Val s_228 = J.New((Val)M_beasts.Sculpt_13);
o_229 = (Val)new Three.Color();
Val R_230 = rng_28(515d);
_ = J.M(s_228, N.add, ref S[506], M_beasts.egg_8(4d, 3.9d, 4d, J.F2((_35, q_233, u_234) => { if ((J.Yn(u_234, ref S[508]) < 0d)) { _ = J.Set(q_233, N.y, ref S[510], (J.Yn(q_233, ref S[509]) * 0.2d));
}
return default(Val);
}), 40d, default(Val)), J.F1((_36, q_235) => J.M(J.M(o_229, N.set, ref S[511], 14196858d), N.multiplyScalar, ref S[512], (0.86d + (0.2d * Math.Abs((Lib.Sin((J.Yn(q_235, ref S[513]) * 7d)) * Lib.Sin(((Lib.Atan2(J.Xn(q_235, ref S[514]), J.Zn(q_235, ref S[515])) * 10d) + (Math.Floor((J.Yn(q_235, ref S[516]) * 2.2d)) * 1.5d))))))))), J.A(0d, 0.3d, 0d));
_ = J.M(s_228, N.add, ref S[517], M_beasts.lathe_11(J.A(J.A(1.5d, 0d), J.A(1.25d, 0.3d), J.A(1.05d, 2.8d), J.A(1.35d, 3d), J.A(1.3d, 3.4d), J.A(0.8d, 3.45d), J.A(0.7d, 2.9d)), Val.Null, 28d), 11033664d, J.A(0d, 3.4d, 0d));
_ = J.M(s_228, N.add, ref S[518], (Val)new Three.TorusGeometry(1.3d, 0.32d, 10d, 26d, Math.PI), 8022628d, J.A(0d, 0.9d, 3.75d));
_ = J.M(s_228, N.add, ref S[519], box_29(5.4d, 1.15d, 0.9d), 10119742d, J.A((-6.6d), 0.55d, 2.6d));
_ = J.M(s_228, N.add, ref S[520], box_29(5.7d, 0.16d, 1.2d), 13146200d, J.A((-6.6d), 1.18d, 2.6d));
{ Arr t35 = (kept298 ??= J.It(J.A((-9.2d), (-4d)))); for (int it35 = 0; it35 < t35.n; it35++) { Val x_236 = t35.a[it35];
{ { Arr t36 = (kept299 ??= J.It(J.A(2.1d, 4.4d))); for (int it36 = 0; it36 < t36.n; it36++) { Val z_237 = t36.a[it36];
{ _ = J.M(s_228, N.add, ref S[521], M_beasts.tube_10(J.A(J.A(x_236, 0d, z_237), J.A(x_236, (3.2d - ((J.N(z_237) - 2d) * 0.24d)), z_237)), J.A(0.1d, 0.09d), 7d, 0d, default(Val)), 8016948d);
} } }
} } }
{ double i_238 = 0d;
for (; (i_238 < 8d); i_238++) { { _ = J.M(s_228, N.add, ref S[522], box_29(0.72d, 0.1d, 3d), (J.T((i_238 % 2d)) ? 16050380d : 14178362d), J.A(((-9.1d) + (i_238 * 0.72d)), 3d, 3.3d), J.A(0.24d, 0d, 0d));
} } }
{ double i_239 = 0d;
for (; (i_239 < 7d); i_239++) { { _ = J.M(s_228, N.add, ref S[523], M_beasts.egg_8(0.34d, 0.2d, 0.22d, Val.Null, 12d, default(Val)), J.M((Val)new Three.Color(13142080d), N.multiplyScalar, ref S[524], (0.8d + (J.N(J.C(R_230)) * 0.4d))), J.A(((-8.8d) + (i_239 * 0.72d)), 1.42d, (2.6d + ((J.N(J.C(R_230)) - 0.5d) * 0.3d))), J.A(0d, J.C(R_230), 0d));
} } }
_ = J.Set(self, N.loaves, ref S[525], 0d);
_ = J.M(self, N.put, ref S[526], J.M(s_228, N.mesh, ref S[527], J.Get(self, N.clay, ref S[528])), p_227, (-0.5d));
_ = J.M(M_world.colliders_153, N.push, ref S[529], J.O(L12, J.X(p_227, ref S[530]), J.Z(p_227, ref S[531]), 3.9d, (J.Yn(p_227, ref S[532]) + 4.2d)));
Val M_231 = J.M(J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[533], (-0.5d)), N.setPosition, ref S[534], p_227);
{ Arr t37 = (kept300 ??= J.It(J.A((-8.4d), (-6.6d), (-4.8d)))); for (int it37 = 0; it37 < t37.n; it37++) { Val x_240 = t37.a[it37];
{ Val q_241 = J.M((Val)new Three.Vector3(x_240, 0d, 2.6d), N.applyMatrix4, ref S[535], M_231);
_ = J.M(M_world.colliders_153, N.push, ref S[536], J.O(L12, J.X(q_241, ref S[537]), J.Z(q_241, ref S[538]), 0.9d, (J.Yn(p_227, ref S[539]) + 1.2d)));
} } }
Val mouth_232 = J.M((Val)new Three.Vector3(0d, 1.3d, 3.6d), N.applyMatrix4, ref S[540], M_231);
_ = J.Set(self, N.counter, ref S[542], J.M((Val)new Three.Vector3((-6.6d), 0d, 1d), N.applyMatrix4, ref S[541], M_231));
_ = J.Set(J.Get(self, N.counter, ref S[548]), N.y, ref S[549], M_world.groundAt_143(J.Xn(J.Get(self, N.counter, ref S[544]), ref S[545]), J.Zn(J.Get(self, N.counter, ref S[546]), ref S[547]), 90d));
_ = J.Set(self, N.oven, ref S[556], J.M(self, N.lamp, ref S[550], (Val)new Three.Vector3(J.X(p_227, ref S[551]), (J.Yn(p_227, ref S[552]) + 7d), J.Z(p_227, ref S[553])), 24d, !!J.T(J.Get(J.Get(self, N.S, ref S[554]), N.flour, ref S[555]))));
_ = J.Set(self, N.ovenGlow, ref S[557], M_fx.glowSprite_24((Val)(16748592d), 0.01d, 0.95d));
_ = J.M(J.Get(J.Get(self, N.ovenGlow, ref S[558]), N.position, ref S[559]), N.copy, ref S[560], mouth_232);
_ = J.M(J.Get(self, N.props, ref S[561]), N.add, ref S[562], J.Get(self, N.ovenGlow, ref S[563]));
return default(Val);
}
public static Val Wick_42_buildFields(Val self) { Val G_242 = default(Val);
Val R_243 = default(Val);
Val im_247 = default(Val);
Val M_248 = default(Val);
G_242 = J.Get(self, N.G, ref S[564]);
R_243 = J.Get(self, N.R, ref S[565]);
Val st_244 = J.New((Val)M_beasts.Sculpt_13);
{ double k_251 = 0d;
for (; (k_251 < 7d); k_251++) { { double a_252 = ((k_251 / 7d) * TAU_27);
_ = J.M(st_244, N.add, ref S[566], M_beasts.lathe_11(J.A(J.A(0.3d, 0d), J.A(0.18d, 0.75d), J.A(0.3d, 1.15d), J.A(0.38d, 1.5d), J.A(0.04d, 1.62d)), Val.Null, 7d), J.M((Val)new Three.Color(14725196d), N.multiplyScalar, ref S[567], (0.85d + ((0.25d * (k_251 % 3d)) / 2d))), J.A((Lib.Cos(a_252) * 0.62d), 0d, (Lib.Sin(a_252) * 0.62d)), J.A(((-Lib.Sin(a_252)) * 0.32d), 0d, (Lib.Cos(a_252) * 0.32d)));
} } }
Val sg_245 = J.M(st_244, N.geo, ref S[568]);
Val spots_246 = J.A();
{ Arr t39 = J.It(J.Get(M_world.WICK_116, N.fields, ref S[569])); for (int it39 = 0; it39 < t39.n; it39++) { Val cx_253 = J.At(t39.a[it39], 0d);
Val cz_254 = J.At(t39.a[it39], 1d);
Val a_255 = J.At(t39.a[it39], 2d);
Val b_256 = J.At(t39.a[it39], 3d);
Val r_257 = J.At(t39.a[it39], 4d);
{ { double i_258 = ((-J.N(a_255)) + 4d);
for (; (i_258 < (J.N(a_255) - 2d)); _ = (i_258 += 7.5d)) { { { double j_259 = ((-J.N(b_256)) + 3d);
for (; (j_259 < (J.N(b_256) - 1d)); _ = (j_259 += 7d)) { { double x_260 = (J.N(J.Add(cx_253, (Val)((i_258 * Lib.Cos(J.N(r_257)))))) - (j_259 * Lib.Sin(J.N(r_257))));
Val z_261 = J.Add(J.Add(cz_254, (Val)((i_258 * Lib.Sin(J.N(r_257))))), (Val)((j_259 * Lib.Cos(J.N(r_257)))));
if ((Lib.Hypot(x_260, J.N(z_261)) < 92d)) { _ = J.M(spots_246, N.push, ref S[570], at_30((Val)((x_260 + ((J.N(J.C(R_243)) - 0.5d) * 2.4d))), J.Add(z_261, (Val)(((J.N(J.C(R_243)) - 0.5d) * 2.4d))), default(Val)));
}
} } }
} } }
} } }
im_247 = (Val)new Three.InstancedMesh(sg_245, J.Get(self, N.clay, ref S[571]), J.Len(spots_246));
M_248 = (Val)new Three.Matrix4();
_ = J.M(spots_246, N.forEach, ref S[572], J.F2((_38, p_262, i_263) => { _ = J.M(M_248, N.makeRotationY, ref S[573], (J.N(J.C(R_243)) * 6d));
double k_264 = (0.95d + (J.N(J.C(R_243)) * 0.4d));
_ = J.M(M_248, N.scale, ref S[574], J.M(v_25, N.set, ref S[575], k_264, k_264, k_264));
_ = J.M(M_248, N.setPosition, ref S[576], p_262);
_ = J.M(im_247, N.setMatrixAt, ref S[577], i_263, M_248);
_ = J.M(J.Get(G_242, N.platforms, ref S[578]), N.push, ref S[579], J.O(L16, J.X(p_262, ref S[580]), J.Z(p_262, ref S[581]), 1.05d, (J.Yn(p_262, ref S[582]) + 1.35d), (J.Yn(p_262, ref S[583]) - 0.2d), true, 17d));
return default(Val);
}));
_ = J.Set(im_247, N.castShadow, ref S[584], true);
_ = J.Set(J.Get(im_247, N.userData, ref S[586]), N.crisp, ref S[587], true);
_ = J.M(im_247, N.computeBoundingSphere, ref S[588]);
_ = J.M(J.Get(self, N.props, ref S[589]), N.add, ref S[590], im_247);
Val pk_249 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(pk_249, N.add, ref S[591], M_beasts.egg_8(0.62d, 0.48d, 0.62d, J.F2((_39, q_265, u_266) => { double k_267 = (1d - (0.1d * Math.Abs(Lib.Cos((Lib.Atan2(J.Xn(u_266, ref S[592]), J.Zn(u_266, ref S[593])) * 5d)))));
_ = J.Set(q_265, N.x, ref S[595], (J.Xn(q_265, ref S[594]) * k_267));
_ = J.Set(q_265, N.z, ref S[597], (J.Zn(q_265, ref S[596]) * k_267));
if ((J.Yn(u_266, ref S[599]) > 0.7d)) { _ = J.Set(q_265, N.y, ref S[602], (J.Yn(q_265, ref S[600]) - ((J.Yn(u_266, ref S[601]) - 0.7d) * 0.4d)));
}
return default(Val);
}), 20d, default(Val)), 14711332d, J.A(0d, 0.42d, 0d));
_ = J.M(pk_249, N.add, ref S[603], M_beasts.tube_10(J.A(J.A(0d, 0.78d, 0d), J.A(0.03d, 0.95d, 0d), J.A(0.14d, 1.06d, 0.02d)), J.A(0.09d, 0.06d, 0.05d), 7d, 0d, default(Val)), 6978100d);
_ = J.Set(self, N.pump, ref S[604], J.A());
Val pm_250 = J.Set(self, N.pumpM, ref S[607], (Val)new Three.InstancedMesh(J.M(pk_249, N.geo, ref S[605]), J.Get(self, N.clay, ref S[606]), PUMP_39));
_ = J.Set(pm_250, N.castShadow, ref S[608], true);
_ = J.Set(J.Get(pm_250, N.userData, ref S[610]), N.crisp, ref S[611], true);
{ double i_268 = 0d;
double t_269 = 0d;
for (; ((i_268 < PUMP_39) && (t_269 < 900d)); t_269++) { { double a_270 = (J.N(J.C(R_243)) * TAU_27);
double r_271 = (26d + (J.N(J.C(R_243)) * 62d));
double x_272 = (Lib.Cos(a_270) * r_271);
double z_273 = (Lib.Sin(a_270) * r_271);
if ((((Lib.Hypot((x_272 - J.Xn(J.Get(M_world.WICK_116, N.bluff, ref S[616]), ref S[617])), (z_273 - J.Zn(J.Get(M_world.WICK_116, N.bluff, ref S[618]), ref S[619]))) < 24d) || (Lib.Hypot((x_272 - J.Xn(J.Get(M_world.WICK_116, N.mill, ref S[624]), ref S[625])), (z_273 - J.Zn(J.Get(M_world.WICK_116, N.mill, ref S[626]), ref S[627]))) < 14d)) || (Lib.Hypot((x_272 - J.Xn(J.Get(M_world.WICK_116, N.sty, ref S[632]), ref S[633])), (z_273 - J.Zn(J.Get(M_world.WICK_116, N.sty, ref S[634]), ref S[635]))) < 9d))) { continue;
}
Val p_274 = at_30((Val)(x_272), (Val)(z_273), default(Val));
if ((J.Yn(p_274, ref S[637]) < (-100000000d))) { continue;
}
_ = J.M(J.Get(self, N.pump, ref S[638]), N.push, ref S[639], J.O(L17, p_274, (0.8d + (J.N(J.C(R_243)) * 0.9d)), (J.N(J.C(R_243)) * 6d), true, 0d));
i_268++;
} } }
_ = J.M(J.Get(self, N.pump, ref S[640]), N.forEach, ref S[641], J.F2((_40, q_275, i_276) => J.M(self, N.drawPump, ref S[642], i_276)));
_ = J.M(pm_250, N.computeBoundingSphere, ref S[643]);
_ = J.M(J.Get(self, N.props, ref S[644]), N.add, ref S[645], pm_250);
{ Val f_277 = J.New((Val)M_beasts.Sculpt_13);
Val c_278 = J.Get(M_world.WICK_116, N.sty, ref S[646]);
{ double i_279 = 0d;
for (; (i_279 < 22d); i_279++) { { if (((i_279 > 8d) && (i_279 < 12d))) { continue;
}
double a_280 = ((i_279 / 22d) * TAU_27);
double a2_281 = (((i_279 + 1d) / 22d) * TAU_27);
Val p_282 = at_30((Val)((J.Xn(c_278, ref S[647]) + (Lib.Sin(a_280) * 8.4d))), (Val)((J.Zn(c_278, ref S[648]) + (Lib.Cos(a_280) * 8.4d))), default(Val));
Val q_283 = at_30((Val)((J.Xn(c_278, ref S[649]) + (Lib.Sin(a2_281) * 8.4d))), (Val)((J.Zn(c_278, ref S[650]) + (Lib.Cos(a2_281) * 8.4d))), default(Val));
_ = J.M(f_277, N.add, ref S[651], M_beasts.tube_10(J.A(J.A(J.X(p_282, ref S[652]), (J.Yn(p_282, ref S[653]) - 0.3d), J.Z(p_282, ref S[654])), J.A(J.X(p_282, ref S[655]), (J.Yn(p_282, ref S[656]) + 1.25d), J.Z(p_282, ref S[657]))), J.A(0.13d, 0.1d), 7d, 0d, default(Val)), 8016948d);
if ((i_279 != 8d)) { { Arr t42 = (kept301 ??= J.It(J.A(0.45d, 0.95d))); for (int it42 = 0; it42 < t42.n; it42++) { Val y_284 = t42.a[it42];
{ _ = J.M(f_277, N.add, ref S[658], M_beasts.tube_10(J.A(J.A(J.X(p_282, ref S[659]), J.Add(J.Y(p_282, ref S[660]), y_284), J.Z(p_282, ref S[661])), J.A(J.X(q_283, ref S[662]), J.Add(J.Y(q_283, ref S[663]), y_284), J.Z(q_283, ref S[664]))), J.A(0.07d, 0.07d), 6d, 0d, default(Val)), 10121284d);
} } }
}
} } }
_ = J.M(f_277, N.mesh, ref S[665], J.Get(self, N.wood, ref S[666]), J.Get(self, N.props, ref S[667]));
}
return default(Val);
}
public static Val Wick_42_drawPump(Val self, Val i_285) { Val q_286 = J.GetK(J.Get(self, N.pump, ref S[668]), i_285);
Val M_287 = J.M((Val)new Three.Matrix4(), N.makeRotationY, ref S[669], J.Y(q_286, ref S[670]));
Val k_288 = (J.T(J.Get(q_286, N.on, ref S[671])) ? J.Get(q_286, N.k, ref S[672]) : (Val)(0.001d));
_ = J.M(M_287, N.scale, ref S[673], J.M(v_25, N.set, ref S[674], k_288, k_288, k_288));
_ = J.M(M_287, N.setPosition, ref S[675], J.Get(q_286, N.p, ref S[676]));
_ = J.M(J.Get(self, N.pumpM, ref S[677]), N.setMatrixAt, ref S[678], i_285, M_287);
_ = J.Set(J.Get(J.Get(self, N.pumpM, ref S[681]), N.instanceMatrix, ref S[682]), N.needsUpdate, ref S[683], true);
return default(Val);
}
public static Val Wick_42_buildTrack(Val self) { _ = J.Set(self, N.curve, ref S[688], (Val)new Three.CatmullRomCurve3(J.M(J.Get(M_world.WICK_116, N.track, ref S[684]), N.map, ref S[685], J.F1((_43, p43_0) => { Val x_295 = J.At(p43_0, 0d);
Val z_296 = J.At(p43_0, 1d);
return (Val)new Three.Vector3(J.Add(J.X(M_world.WICK_116, ref S[686]), x_295), 0d, J.Add(J.Z(M_world.WICK_116, ref S[687]), z_296)); })), true, "catmullrom", 0.5d));
_ = J.Set(self, N.pts, ref S[692], J.M(J.M(J.Get(self, N.curve, ref S[689]), N.getSpacedPoints, ref S[690], 260d), N.slice, ref S[691], 0d, 260d));
_ = J.Set(self, N.len, ref S[695], J.M(J.Get(self, N.curve, ref S[693]), N.getLength, ref S[694]));
Val s_289 = J.New((Val)M_beasts.Sculpt_13);
Val a_290 = J.M(self, N.on, ref S[696], 0d);
Val b_291 = J.M(self, N.on, ref S[697], 0d, 7d);
Val c_292 = J.M(self, N.on, ref S[698], 0d, (-7d));
double T_293 = 8016948d;
{ Arr t44 = J.It(J.A(b_291, c_292)); for (int it44 = 0; it44 < t44.n; it44++) { Val q_297 = t44.a[it44];
{ _ = J.M(s_289, N.add, ref S[699], M_beasts.tube_10(J.A(J.A(J.X(q_297, ref S[700]), (J.Yn(q_297, ref S[701]) - 0.4d), J.Z(q_297, ref S[702])), J.A(J.X(q_297, ref S[703]), (J.Yn(q_297, ref S[704]) + 6d), J.Z(q_297, ref S[705]))), J.A(0.24d, 0.18d), 8d, 0d, default(Val)), T_293);
_ = J.M(M_world.colliders_153, N.push, ref S[706], J.O(L12, J.X(q_297, ref S[707]), J.Z(q_297, ref S[708]), 0.3d, (J.Yn(q_297, ref S[709]) + 6d)));
} } }
_ = J.M(s_289, N.add, ref S[710], M_beasts.tube_10(J.A(J.A(J.X(b_291, ref S[711]), (J.Yn(b_291, ref S[712]) + 5.7d), J.Z(b_291, ref S[713])), J.A(J.X(a_290, ref S[714]), (J.Yn(a_290, ref S[715]) + 6.4d), J.Z(a_290, ref S[716])), J.A(J.X(c_292, ref S[717]), (J.Yn(c_292, ref S[718]) + 5.7d), J.Z(c_292, ref S[719]))), J.A(0.12d, 0.12d, 0.12d), 8d, 0d, default(Val)), T_293);
{ double i_298 = 0d;
for (; (i_298 < 13d); i_298++) { { double k_299 = (i_298 / 12d);
double x_300 = (J.Xn(b_291, ref S[720]) + ((J.Xn(c_292, ref S[721]) - J.Xn(b_291, ref S[722])) * k_299));
double z_301 = (J.Zn(b_291, ref S[723]) + ((J.Zn(c_292, ref S[724]) - J.Zn(b_291, ref S[725])) * k_299));
double y_302 = (((J.Yn(b_291, ref S[726]) + ((J.Yn(c_292, ref S[727]) - J.Yn(b_291, ref S[728])) * k_299)) + 5.5d) + (Lib.Sin((k_299 * Math.PI)) * 0.55d));
_ = J.M(s_289, N.add, ref S[729], M_beasts.blade_12((Val)(1.1d), 0.5d, 0.1d, 0.9d), (J.T((i_298 % 2d)) ? 14178362d : 16050380d), J.A(x_300, y_302, z_301), J.A(Math.PI, 0d, 0d));
} } }
_ = J.M(s_289, N.mesh, ref S[730], J.Get(self, N.clay, ref S[731]), J.Get(self, N.props, ref S[732]));
_ = J.Set(self, N.hurdles, ref S[733], J.A(0.17d, 0.38d, 0.62d, 0.84d));
Val h_294 = J.New((Val)M_beasts.Sculpt_13);
{ Arr t45 = J.It(J.Get(self, N.hurdles, ref S[734])); for (int it45 = 0; it45 < t45.n; it45++) { Val u_303 = t45.a[it45];
{ { Arr t46 = (kept302 ??= J.It(J.A((-4.2d), (-2.1d), 0d, 2.1d, 4.2d))); for (int it46 = 0; it46 < t46.n; it46++) { Val e_304 = t46.a[it46];
{ Val q_305 = J.M(self, N.on, ref S[735], u_303, e_304);
double d_306 = J.N(J.M(self, N.yawAt, ref S[736], u_303));
_ = J.M(h_294, N.add, ref S[737], box_29(2d, 0.95d, 1d), J.M((Val)new Three.Color(14198856d), N.multiplyScalar, ref S[738], (0.88d + (Math.Abs(J.N(e_304)) * 0.03d))), J.A(J.X(q_305, ref S[739]), (J.Yn(q_305, ref S[740]) + 0.45d), J.Z(q_305, ref S[741])), J.A(0d, d_306, 0d));
_ = J.M(M_world.colliders_153, N.push, ref S[742], J.O(L12, J.X(q_305, ref S[743]), J.Z(q_305, ref S[744]), 0.75d, (J.Yn(q_305, ref S[745]) + 0.95d)));
} } }
} } }
_ = J.M(h_294, N.mesh, ref S[746], J.Get(self, N.clay, ref S[747]), J.Get(self, N.props, ref S[748]));
_ = J.Set(self, N.car, ref S[762], J.M(J.A(0.07d, 0.11d, 0.28d, 0.32d, 0.5d, 0.55d, 0.73d, 0.94d), N.map, ref S[749], J.F2((_44, u_307, i_308) => { Val q_309 = J.M(self, N.on, ref S[750], u_307, (((J.N(i_308) % 3d) - 1d) * 3d));
Val c_310 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(c_310, N.add, ref S[751], M_beasts.lathe_11(J.A(J.A(0.02d, (-0.75d)), J.A(0.16d, (-0.3d)), J.A(0.24d, 0.25d), J.A(0.12d, 0.38d), J.A(0.01d, 0.4d)), Val.Null, 14d), 15764010d);
{ Arr t47 = (kept303 ??= J.It(J.A((-0.4d), 0d, 0.4d))); for (int it47 = 0; it47 < t47.n; it47++) { Val a_312 = t47.a[it47];
{ _ = J.M(c_310, N.add, ref S[752], M_beasts.blade_12((Val)(0.7d), 0.12d, 0.2d, 0.35d), 6987834d, J.A(0d, 0.36d, 0d), J.A(0d, (J.N(a_312) * 3d), a_312));
} } }
Val m_311 = J.M(c_310, N.mesh, ref S[753], J.Get(self, N.clay, ref S[754]), J.Get(self, N.props, ref S[755]), J.A(J.X(q_309, ref S[756]), (J.Yn(q_309, ref S[757]) + 1.5d), J.Z(q_309, ref S[758])));
_ = J.M(J.Get(m_311, N.scale, ref S[759]), N.setScalar, ref S[760], 1.5d);
_ = J.Set(m_311, N.visible, ref S[761], false);
return J.O(L18, m_311, q_309, 0d);
})));
return default(Val);
}
public static Val Wick_42_on(Val self, Val u_313, Val p45_1) { Val side_314 = J.Def(p45_1) ? p45_1 : (Val)(0d);
_ = (u_313 = (Val)((((J.N(u_313) % 1d) + 1d) % 1d)));
Val p_315 = J.M(J.Get(self, N.curve, ref S[763]), N.getPointAt, ref S[764], u_313);
Val t_316 = J.M(J.Get(self, N.curve, ref S[765]), N.getTangentAt, ref S[766], u_313);
_ = J.Set(p_315, N.x, ref S[769], (J.Xn(p_315, ref S[767]) + (J.Zn(t_316, ref S[768]) * J.N(side_314))));
_ = J.Set(p_315, N.z, ref S[772], (J.Zn(p_315, ref S[770]) - (J.Xn(t_316, ref S[771]) * J.N(side_314))));
_ = J.Set(p_315, N.y, ref S[775], M_world.groundAt_143(J.Xn(p_315, ref S[773]), J.Zn(p_315, ref S[774]), 90d));
return p_315;
}
public static Val Wick_42_yawAt(Val self, Val u_317) { Val t_318 = J.M(J.Get(self, N.curve, ref S[776]), N.getTangentAt, ref S[777], (((J.N(u_317) % 1d) + 1d) % 1d));
return (Val)(Lib.Atan2(J.Xn(t_318, ref S[778]), J.Zn(t_318, ref S[779])));
}
public static Val Wick_42_people(Val self) { Val G_319 = J.Get(self, N.G, ref S[780]);
Val spot_320 = J.Set(self, N.spot, ref S[784], J.O(L19, at_30((Val)(4.5d), (Val)(3d), default(Val)), (J.T(J.Get(J.Get(self, N.S, ref S[781]), N.flour, ref S[782])) ? J.Get(self, N.counter, ref S[783]) : at_30((Val)(17d), (Val)((-10d)), default(Val))), at_30((Val)((-6d)), (Val)(9d), default(Val)), at_30((Val)(38d), (Val)(17d), default(Val)), at_30((Val)((-9d)), (Val)((-14d)), default(Val))));
{ Arr t48 = J.Walk(spot_320); for (int it48 = 0; it48 < t48.n; it48++) { string id_321 = J.S(t48.a[it48]);
{ Val a_322 = J.SetK(J.Get(self, N.a, ref S[787]), id_321, J.New((Val)M_kin.Actor_21, id_321, J.GetK(spot_320, id_321), J.Get(G_319, N.scene, ref S[786]), "wick"));
_ = J.Set(a_322, N.yaw, ref S[796], Lib.Atan2((J.Xn(J.Get(self, N.fire, ref S[788]), ref S[789]) - J.Xn(J.Get(a_322, N.pos, ref S[790]), ref S[791])), (J.Zn(J.Get(self, N.fire, ref S[792]), ref S[793]) - J.Zn(J.Get(a_322, N.pos, ref S[794]), ref S[795]))));
if (J.T(J.Get(J.Get(self, N.S, ref S[797]), N.open, ref S[798]))) { _ = J.M(a_322, N.stand, ref S[799]);
} else { _ = J.Set(J.Get(a_322, N.model, ref S[801]), N.visible, ref S[802], false);
}
} } }
_ = J.Set(self, N.seekAt, ref S[803], Val.Null);
return default(Val);
}
public static Val Wick_42_at(Val self, Val who_323) { return (J.Eq(who_323, (Val)("juniper")) ? J.Get(J.Get(J.Get(self, N.a, ref S[804]), N.agnes, ref S[805]), N.pos, ref S[806]) : (J.NN(out Val t51, J.GetK(J.Get(self, N.a, ref S[807]), who_323)) ? J.Get(t51, N.pos, ref S[808]) : default(Val)));
}
public static Val Wick_42_named(Val self, Val who_324) { return J.GetK(NAMES_31, who_324);
}
public static Val Wick_42_call(Val self, Val who_325, Val line_326, Val p50_2) { Val secs_327 = J.Def(p50_2) ? p50_2 : (Val)(4.5d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[809]), N.ui, ref S[810]), N.call, ref S[811], (J.T(out Val t52, (J.NN(out Val t53, J.GetK(NAMES_31, who_325)) ? J.At(J.M(t53, N.split, ref S[812], ","), 0d) : default(Val))) ? t52 : who_325), line_326, secs_327);
return default(Val);
}
public static Val Wick_42_once(Val self, Val k_328, Val who_329, Val line_330, Val secs_331) { if (J.T(J.GetK(J.Get(self, N.said, ref S[813]), k_328))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[815]), k_328, 1d);
_ = J.M(self, N.call, ref S[816], who_329, line_330, secs_331);
return default(Val);
}
public static Val Wick_42_win(Val self, Val k_332, Val p_333) { _ = J.M(J.Get(J.Get(self, N.G, ref S[817]), N.missions, ref S[818]), N.win, ref S[819], "wick", k_332, p_333);
_ = J.M(J.Get(self, N.G, ref S[820]), N.save, ref S[821]);
return default(Val);
}
public static Val Wick_42_lines(Val self, Val id_334) { Val k_336 = default(Val);
Val S_335 = J.Get(self, N.S, ref S[822]);
k_336 = J.SetK(J.Get(self, N.said, ref S[825]), ("n" + J.S(id_334)), J.Add((J.NN(out Val t56, J.GetK(J.Get(self, N.said, ref S[824]), ("n" + J.S(id_334)))) ? t56 : (Val)((-1d))), (Val)(1d)));
Val pick_337(Val l_338) => J.At(l_338, (J.N(k_336) % J.Len(l_338)));
if (J.T(J.Get(S_335, N.night, ref S[826]))) { return pick_337(J.GetK(J.O(L19, J.A(J.A("Juniper will be able to see that fire from anywhere. You've done a wonderful thing for us."), J.A("Are you off again? Take a coat with you. Juniper never would take a coat.")), J.A(J.A("I hadn't baked in so long that I've burned one of everything. The next batch will be perfect!"), J.A("Sleep? How could I sleep when I've finally got my oven working?")), J.A(J.A("I hit eleven of those things with turnips! Eleven!"), J.A("Next year I'm going to enter the derby on a goose.")), J.A(J.A("Pudding slept through the whole fight. That's so typical of her."), J.A("I think Pudding likes you more than me. It's all right. I'd like you more too.")), J.A(J.A("Mo's opened the good jar of plums! We only do that on very special days."), J.A("Come and sit on our roof with us one evening. It's got the best view in the village."))), id_334));
}
return J.GetK(J.O(L19, ((J.N(J.M(self, N.jobs, ref S[828])) >= 3d) ? J.A("You got them all to come outside! I'd forgotten how much noise this village makes, and I've missed it.", "Whatever took the light will have noticed us by now. It always does when somebody lights a fire.", "So this time we're not going to hide. Ring that bell when you're ready for a fight. Whatever happens, don't let the bonfire go out.") : pick_337(J.A(J.A("If you want to help, there's plenty to do. The bakery needs flour from the mill, Fitch wants somebody to play with, and Gus has lost his pig again.", "There's no pressure, of course. But you did ask."), J.A("Juniper used to tie that balloon to my washing line. I lost three good sheets.")))), (J.T(J.Get(S_335, N.flour, ref S[829])) ? pick_337(J.A(J.A("Try the one with the seeds on top. Go on, it's free. Take two, in case you drop one."), J.A("The whole valley could smell that bread! That's how we'll get everybody to come back home."))) : J.A("My bakery's right up on that cliff, because my grandfather liked the view and never thought about how he'd get the flour up there.", "The mill's on the other hill. Use some wind to get the sails turning, and the sacks of flour will slide down the chute.", "If you park the balloon at the bottom of the chute, you could catch them and fly them up to me. Would you do that?")), (J.T(J.Get(S_335, N.seek, ref S[830])) ? pick_337(J.A(J.A("You're really good at hide-and-seek, for a grown-up!"), J.A("Juniper showed me that hiding place on the roof. She's still better at this than you, though."))) : Val.Null), (!J.T(J.Get(S_335, N.pig, ref S[831])) ? J.A("My pig's called Pudding. Don't chase her, she'll only run faster. I've tried it.", "Actually, all right, you'll have to chase her. Just hold on tight once you're on!") : (J.T(J.Get(S_335, N.derby, ref S[832])) ? pick_337(J.A(J.A("She keeps showing everyone her winner's ribbon. She's so proud of it."), J.A("We can race again whenever you like. I don't even mind losing. It's fun!", "race"))) : J.A("It's two laps. Jump over the hay bales, don't run through them, and grab the carrots if you see any. They make her faster.", "Watch out for Agnes. She's won nine years in a row, and she'll tell you all about it.", "race"))), pick_337(J.A(J.A("We've lived two doors apart this whole time, and I never knew if she was all right in there. I should've just knocked."), J.A("Mo says the hot air from that chimney is strong enough to lift a cow. I haven't asked how Mo found that out."), J.A("You can see the mill from our roof. You can see everything from our roof, actually. It's great for finding out what the neighbours are up to.")))), id_334);
}
public static Val Wick_42_talk(Val self, Val id_339) { Val race_342 = default(Val);
Val G_340 = J.Get(self, N.G, ref S[833]);
Val l_341 = J.M(self, N.lines, ref S[834], id_339);
if ((J.Eq(id_339, (Val)("fitch")) && !J.T(l_341))) { _ = J.M(J.Get(G_340, N.ui, ref S[835]), N.say, ref S[836], "Fitch", J.A("I've had to stay indoors where Mum can see me for two whole years. That was the rule.", "So now I'm going to hide where nobody can see me! Count to ten, and then come and find me!"), J.F0((_56) => J.M(self, N.hide, ref S[837], 0d)));
return default(Val);
}
race_342 = J.M(l_341, N.includes, ref S[838], "race");
_ = J.M(J.Get(G_340, N.ui, ref S[839]), N.say, ref S[840], J.GetK(NAMES_31, id_339), J.M(l_341, N.filter, ref S[841], J.F1((_57, x_343) => (Val)(!J.Eq(x_343, (Val)("race"))))), J.F0((_58) => { if (J.T(race_342)) { _ = J.M(self, N.startRace, ref S[842]);
}
return default(Val);
}));
return default(Val);
}
public static Val Wick_42_interact(Val self, Val p_344) { Val G_345 = J.Get(self, N.G, ref S[843]);
Val S_346 = J.Get(self, N.S, ref S[844]);
Val b_347 = J.M(J.Get(self, N.balloon, ref S[845]), N.interact, ref S[846], p_344);
if (J.T(b_347)) { return b_347;
}
if ((((!J.Eq(J.Get(G_345, N.level, ref S[847]), (Val)("wick")) || !J.T(J.Get(S_346, N.open, ref S[848]))) || J.T(J.Get(self, N.race, ref S[849]))) || J.T(J.Get(self, N.nightOn, ref S[850])))) { return Val.Null;
}
if (J.T(J.Get(self, N.seekAt, ref S[851]))) { if ((J.N(J.M(p_344, N.distanceTo, ref S[856], J.Get(J.Get(J.Get(self, N.a, ref S[857]), N.fitch, ref S[858]), N.pos, ref S[859]))) < 3d)) { return J.O(L20, "<span class=\"btn x\">X</span> Found you", J.F0((_60) => J.M(self, N.found, ref S[860])));
}
}
if ((((J.N(J.M(self, N.jobs, ref S[862])) >= 3d) && !J.T(J.Get(S_346, N.night, ref S[863]))) && (J.N(J.M(p_344, N.distanceTo, ref S[866], J.Get(self, N.bellAt, ref S[867]))) < 3d))) { return J.O(L20, "<span class=\"btn x\">X</span> Ring the bell", J.F0((_61) => J.M(self, N.startNight, ref S[868])));
}
{ Arr t57 = J.Walk(J.Get(self, N.a, ref S[869])); for (int it57 = 0; it57 < t57.n; it57++) { string id_348 = J.S(t57.a[it57]);
{ Val a_349 = J.GetK(J.Get(self, N.a, ref S[870]), id_348);
if (((id_348 == "fitch") && J.T(J.Get(self, N.seekAt, ref S[871])))) { continue;
}
if ((J.T(J.Get(J.Get(a_349, N.model, ref S[872]), N.visible, ref S[873])) && (J.N(J.M(p_344, N.distanceTo, ref S[876], J.Get(a_349, N.pos, ref S[877]))) < 3.2d))) { return J.O(L20, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.GetK(NAMES_31, id_348), N.split, ref S[878], ","), 0d))), J.F0((_62) => J.M(self, N.talk, ref S[879], id_348)));
}
} } }
return Val.Null;
}
public static Val Wick_42_light(Val self, Val h_350) { Val G_351 = J.Get(self, N.G, ref S[880]);
if (J.T(J.Get(J.Get(h_350, N.lamp, ref S[881]), N.lit, ref S[882]))) { return default(Val);
}
_ = J.Set(J.Get(h_350, N.lamp, ref S[884]), N.lit, ref S[885], true);
_ = J.Set(J.Get(h_350, N.lamp, ref S[887]), N.grow, ref S[888], 0d);
_ = J.SetK(J.Get(J.Get(self, N.S, ref S[892]), N.chim, ref S[893]), J.Get(h_350, N.i, ref S[891]), 1d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_audio.bell_26((J.T(out Val t61, J.At(J.A(0d, 4d, 7d, 12d, 16d, 19d), (J.N(J.M(J.Get(J.Get(self, N.S, ref S[894]), N.chim, ref S[895]), N.reduce, ref S[896], J.F2((_64, a_352, c_353) => J.Add(a_352, c_353)), 0d)) - 1d))) ? t61 : (Val)(0d)), 0.7d);
_ = J.M(G_351, N.shake, ref S[897], 0.15d);
_ = M_fx.burst_22(J.Get(h_350, N.top, ref S[898]), J.O(L21, 60d, 16756832d, 8d, 1.2d, 0.6d, 6d));
_ = J.M(self, N.call, ref S[899], J.Get(h_350, N.who, ref S[900]), J.Get(h_350, N.yes, ref S[901]), 4d);
_ = J.M(G_351, N.save, ref S[902]);
if (J.T(J.M(J.Get(J.Get(self, N.S, ref S[903]), N.chim, ref S[904]), N.every, ref S[905], Lib.g_Boolean))) { _ = J.Set(self, N.openT, ref S[906], 4.2d);
}
return default(Val);
}
public static Val Wick_42_open(Val self) { Val G_354 = default(Val);
G_354 = J.Get(self, N.G, ref S[907]);
_ = J.Set(J.Get(self, N.S, ref S[909]), N.open, ref S[910], 1d);
_ = J.Set(J.Get(self, N.heart, ref S[912]), N.awake, ref S[913], true);
_ = J.Set(J.Get(self, N.sack, ref S[915]), N.visible, ref S[916], false);
{ Arr t65 = J.Walk(J.Get(self, N.a, ref S[917])); for (int it65 = 0; it65 < t65.n; it65++) { string id_356 = J.S(t65.a[it65]);
{ _ = J.Set(J.Get(J.GetK(J.Get(self, N.a, ref S[920]), id_356), N.model, ref S[921]), N.visible, ref S[922], true);
_ = J.M(J.GetK(J.Get(self, N.a, ref S[923]), id_356), N.stand, ref S[924]);
_ = J.M(J.GetK(J.Get(self, N.a, ref S[925]), id_356), N.play, ref S[926], "Cheer", true);
} } }
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(G_354, N.shake, ref S[927], 0.3d);
{ Arr t67 = J.It(J.Get(self, N.homes, ref S[928])); for (int it67 = 0; it67 < t67.n; it67++) { Val h_357 = t67.a[it67];
{ _ = M_fx.burst_22(J.M(J.M(v_25, N.copy, ref S[929], J.Get(h_357, N.door, ref S[930])), N.setY, ref S[931], (J.Yn(J.Get(h_357, N.door, ref S[932]), ref S[933]) + 1.4d)), J.O(L22, 30d, 16767120d, 5d, 1d, 0.5d));
} } }
_ = J.M(G_354, N.save, ref S[934]);
{ Arr t68 = J.It(J.Get(self, N.foes, ref S[935])); for (int it68 = 0; it68 < t68.n; it68++) { Val g_358 = t68.a[it68];
{ if ((!J.T(J.Get(g_358, N.dead, ref S[936])) && (Lib.Hypot((J.Xn(J.Get(g_358, N.pos, ref S[945]), ref S[946]) - J.Xn(J.Get(self, N.fire, ref S[947]), ref S[948])), (J.Zn(J.Get(g_358, N.pos, ref S[949]), ref S[950]) - J.Zn(J.Get(self, N.fire, ref S[951]), ref S[952]))) < 46d))) { _ = J.M(g_358, N.die, ref S[953], G_354, true);
}
} } }
Val done_355 = J.F0((_66) => { _ = J.M(J.Get(G_354, N.ui, ref S[954]), N.banner, ref S[955], "the doors are open", "Highwick", "Five people and a pig, all outside at last");
_ = J.M(self, N.win, ref S[956], "doors", at_30((Val)(2.5d), (Val)(9d), default(Val)));
return default(Val);
});
_ = J.M(J.Get(G_354, N.story, ref S[957]), N.scene, ref S[958], J.A(J.A("agnes", "Fitch, shut that door! You'll let the dark in!", "Actually, no. Leave it open. I'd forgotten how good the air smells."), J.A("fitch", "You came in the balloon! Is Juniper in there with you?"), J.A("agnes", "No, love. She isn't.", "Juniper's my daughter. We were all putting our fires out, one house at a time, so the dark wouldn't notice us. She hated it. She said a fire's no good to anybody if you hide it.", "So she took the last burning ember in the village and flew off to find somebody who needed it more than we did. The balloon came back without her."), J.A("gus", "Sorry to interrupt, everyone, but has anybody seen my pig?")), done_355);
return default(Val);
}
public static Val Wick_42_tamed(Val self) { Val G_359 = J.Get(self, N.G, ref S[959]);
_ = J.Set(J.Get(self, N.S, ref S[961]), N.pig, ref S[962], 1d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = J.M(self, N.call, ref S[963], "gus", "You stopped her! Nobody's ever stopped her before! She must really like you!", 5d);
_ = J.M(J.Get(G_359, N.ui, ref S[964]), N.hint, ref S[965], "Pudding is yours to ride. <span class=\"btn a\">A</span> jumps, <span class=\"btn\">B</span> hops off.", 8d);
_ = J.M(self, N.win, ref S[966], "pig", J.M(J.M(J.Get(J.Get(self, N.pig, ref S[967]), N.pos, ref S[968]), N.clone, ref S[969]), N.add, ref S[970], J.M(v_25, N.set, ref S[971], 3d, 0.5d, 0d)));
return default(Val);
}
public static Val Wick_42_spots(Val self) { Val m_360 = J.Get(M_world.WICK_116, N.mill, ref S[972]);
Val b_361 = J.Get(M_world.WICK_116, N.bluff, ref S[973]);
Val h_362 = J.At(J.Get(self, N.homes, ref S[974]), 2d);
Val r_363 = J.M(h_362, N.w, ref S[975], 0d, (RIDGE_33 + 0.1d), 0d);
return J.A(J.A(at_30((Val)((J.Xn(m_360, ref S[976]) - 5d)), (Val)((J.Zn(m_360, ref S[977]) - 4d)), default(Val)), "You're getting warmer! And I'm definitely not behind the mill!"), J.A(at_30((Val)((J.Xn(b_361, ref S[978]) + 9d)), (Val)((J.Zn(b_361, ref S[979]) + 9.5d)), default(Val)), "You'll never get up here! It took me ages!"), J.A((Val)new Three.Vector3(J.X(r_363, ref S[980]), J.Y(r_363, ref S[981]), J.Z(r_363, ref S[982])), "I can see the top of your head from here!"));
}
public static Val Wick_42_hide(Val self, Val k_364) { Val t70 = J.GetK(J.M(self, N.spots, ref S[983]), k_364);
Val p_365 = J.At(t70, 0d);
Val l_366 = J.At(t70, 1d);
Val f_367 = J.Get(J.Get(self, N.a, ref S[984]), N.fitch, ref S[985]);
_ = J.Set(self, N.seekAt, ref S[986], J.O(L23, k_364, l_366, 0d));
_ = M_fx.burst_22(J.M(J.M(v_25, N.copy, ref S[987], J.Get(f_367, N.pos, ref S[988])), N.setY, ref S[989], (J.Yn(J.Get(f_367, N.pos, ref S[990]), ref S[991]) + 1d)), J.O(L22, 26d, 16769184d, 5d, 0.5d, 0.5d));
_ = M_audio.sfx_20((Val)("pop"), 1d);
if (J.T(J.Get(f_367, N.col, ref S[992]))) { double i_368 = J.N(J.M(M_world.colliders_153, N.indexOf, ref S[993], J.Get(f_367, N.col, ref S[994])));
if ((i_368 >= 0d)) { _ = J.M(M_world.colliders_153, N.splice, ref S[995], i_368, 1d);
}
_ = J.Set(f_367, N.col, ref S[996], Val.Null);
}
_ = J.M(J.Get(f_367, N.pos, ref S[997]), N.copy, ref S[998], p_365);
_ = J.M(J.Get(J.Get(f_367, N.model, ref S[999]), N.position, ref S[1000]), N.copy, ref S[1001], p_365);
_ = J.M(J.Get(J.Get(self, N.G, ref S[1002]), N.ui, ref S[1003]), N.objective, ref S[1004], (J.T(k_364) ? string.Concat("Fitch is hiding again &nbsp; ", J.S(k_364), " / 3") : "Find Fitch"), 8d);
if (J.T(k_364)) { _ = J.M(self, N.call, ref S[1005], "fitch", J.GetK(J.A("", "Let's play again! I'm going to hide somewhere even higher!", "One more time! This is my best hiding place!"), k_364), 4d);
}
return default(Val);
}
public static Val Wick_42_found(Val self) { Val f_370 = default(Val);
Val k_369 = J.Get(J.Get(self, N.seekAt, ref S[1006]), N.k, ref S[1007]);
f_370 = J.Get(J.Get(self, N.a, ref S[1008]), N.fitch, ref S[1009]);
_ = J.M(f_370, N.play, ref S[1010], "Cheer", true);
_ = M_audio.sfx_20((Val)("spark"), 1d);
if ((J.N(k_369) < 2d)) { _ = J.M(self, N.hide, ref S[1011], J.Add(k_369, (Val)(1d)));
return default(Val);
}
_ = J.Set(self, N.seekAt, ref S[1012], Val.Null);
_ = J.Set(J.Get(self, N.S, ref S[1014]), N.seek, ref S[1015], 1d);
_ = J.M(self, N.call, ref S[1016], "fitch", "That's the spot where Juniper always beat me!", 5d);
_ = J.M(self, N.win, ref S[1017], "seek", J.M(J.M(J.Get(f_370, N.pos, ref S[1018]), N.clone, ref S[1019]), N.add, ref S[1020], J.M(v_25, N.set, ref S[1021], 1.5d, 0.2d, 1d)));
_ = Lib.setTimeout(J.F0((_71) => { _ = J.M(J.Get(f_370, N.pos, ref S[1022]), N.copy, ref S[1023], J.Get(J.Get(self, N.spot, ref S[1024]), N.fitch, ref S[1025]));
return default(Val);
}), 9000d);
return default(Val);
}
public static Val Wick_42_grind(Val self, Val dt_371) { Val G_372 = J.Get(self, N.G, ref S[1026]);
Val b_373 = J.Get(self, N.balloon, ref S[1027]);
Val m_374 = J.At(J.Get(b_373, N.moor, ref S[1028]), 2d);
if ((J.Gn(self, N.grindT, ref S[1030]) <= 0d)) { return default(Val);
}
_ = J.Set(self, N.grindT, ref S[1032], (J.Gn(self, N.grindT, ref S[1031]) - J.N(dt_371)));
_ = J.Set(self, N.sackT, ref S[1034], ((J.NN(out Val t72, J.Get(self, N.sackT, ref S[1033])) ? J.N(t72) : 1.4d) - J.N(dt_371)));
if (((!J.T(J.Get(J.Get(self, N.S, ref S[1035]), N.open, ref S[1036])) || J.T(J.Get(J.Get(self, N.S, ref S[1037]), N.flour, ref S[1038]))) || (J.Gn(self, N.sackT, ref S[1040]) > 0d))) { return default(Val);
}
_ = J.Set(self, N.sackT, ref S[1041], 1.7d);
if ((((Lib.Hypot((J.Xn(J.Get(b_373, N.pos, ref S[1050]), ref S[1051]) - J.Xn(J.Get(m_374, N.pos, ref S[1052]), ref S[1053])), (J.Zn(J.Get(b_373, N.pos, ref S[1054]), ref S[1055]) - J.Zn(J.Get(m_374, N.pos, ref S[1056]), ref S[1057]))) < 6d) && (J.Yn(J.Get(b_373, N.pos, ref S[1062]), ref S[1063]) < (J.Yn(J.Get(m_374, N.pos, ref S[1064]), ref S[1065]) + 3d))) && !J.T(J.Get(b_373, N.going, ref S[1066])))) { if ((J.N(J.Get(self, N.cargo, ref S[1068])) < 3d)) { _ = J.Set(self, N.fly, ref S[1071], J.O(L24, 0d, J.M(J.Get(self, N.chute, ref S[1069]), N.clone, ref S[1070])));
}
} else { _ = J.M(self, N.once, ref S[1072], "noload", "Tully", "There goes a sack! Quick, get the balloon underneath it!", 5d);
}
return default(Val);
}
public static Val Wick_42_load(Val self, Val n_375) { _ = J.Set(self, N.cargo, ref S[1073], n_375);
_ = J.Set(J.Get(self, N.balloon, ref S[1075]), N.weight, ref S[1076], n_375);
_ = J.M(J.Get(self, N.sacks, ref S[1077]), N.forEach, ref S[1078], J.F2((_74, s_376, i_377) => { _ = J.Set(s_376, N.visible, ref S[1079], J.Lt(i_377, n_375));
return default(Val);
}));
return default(Val);
}
public static Val Wick_42_carry(Val self, Val dt_378) { Val G_379 = J.Get(self, N.G, ref S[1080]);
Val b_380 = J.Get(self, N.balloon, ref S[1081]);
if (J.T(J.Get(self, N.fly, ref S[1082]))) { Val f_381 = J.Get(self, N.fly, ref S[1083]);
_ = J.Set(f_381, N.t, ref S[1085], J.Add(J.Get(f_381, N.t, ref S[1084]), (Val)((J.N(dt_378) / 0.8d))));
_ = J.M(J.M(v_25, N.copy, ref S[1086], J.Get(f_381, N.a, ref S[1087])), N.lerp, ref S[1088], J.Get(b_380, N.pos, ref S[1089]), J.Get(f_381, N.t, ref S[1090]));
_ = J.Set(v_25, N.y, ref S[1093], (J.Yn(v_25, ref S[1091]) + (Lib.Sin((J.N(J.Get(f_381, N.t, ref S[1092])) * Math.PI)) * 1.5d)));
if (!J.T(J.Get(self, N.loose, ref S[1094]))) { _ = J.Set(self, N.loose, ref S[1098], J.M(sackShape_44(1d), N.mesh, ref S[1095], J.Get(self, N.clay, ref S[1096]), J.Get(self, N.props, ref S[1097])));
}
_ = J.Set(J.Get(self, N.loose, ref S[1100]), N.visible, ref S[1101], true);
_ = J.M(J.Get(J.Get(self, N.loose, ref S[1102]), N.position, ref S[1103]), N.copy, ref S[1104], v_25);
_ = J.Set(J.Get(J.Get(self, N.loose, ref S[1108]), N.rotation, ref S[1109]), N.x, ref S[1110], (J.N(J.Get(f_381, N.t, ref S[1107])) * 9d));
if ((J.N(J.Get(f_381, N.t, ref S[1112])) >= 1d)) { _ = J.Set(J.Get(self, N.loose, ref S[1114]), N.visible, ref S[1115], false);
_ = J.Set(self, N.fly, ref S[1116], Val.Null);
_ = J.M(self, N.load, ref S[1117], J.Add(J.Get(self, N.cargo, ref S[1118]), (Val)(1d)));
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_fx.burst_22(J.Get(b_380, N.pos, ref S[1119]), J.O(L22, 18d, 16314592d, 3d, 0.8d, 0.6d));
_ = J.M(J.Get(G_379, N.ui, ref S[1120]), N.hint, ref S[1121], string.Concat("Flour aboard &nbsp; ", J.S(J.Get(self, N.cargo, ref S[1122])), " / 3"), 3d);
if (J.Eq(J.Get(self, N.cargo, ref S[1123]), (Val)(3d))) { _ = J.M(self, N.call, ref S[1124], "Tully", "That's all three sacks! She'll be heavy now, so keep that fire burning!", 6d);
}
}
}
if ((J.T(J.Get(self, N.cargo, ref S[1125])) && !J.T(J.Get(J.Get(self, N.S, ref S[1126]), N.flour, ref S[1127])))) { Val pad_382 = J.Get(J.At(J.Get(b_380, N.moor, ref S[1128]), 3d), N.pos, ref S[1129]);
if (((Lib.Hypot((J.Xn(J.Get(b_380, N.pos, ref S[1136]), ref S[1137]) - J.Xn(pad_382, ref S[1138])), (J.Zn(J.Get(b_380, N.pos, ref S[1139]), ref S[1140]) - J.Zn(pad_382, ref S[1141]))) < 12d) && (J.Yn(J.Get(b_380, N.pos, ref S[1145]), ref S[1146]) < (J.Yn(pad_382, ref S[1147]) + 2.2d)))) { if ((J.N(J.Get(self, N.cargo, ref S[1149])) < 3d)) { _ = J.M(self, N.once, ref S[1150], "short", "Tully", "You're not finished yet, I need three sacks. Trust me, counting sacks is most of my job.", 5d);
return default(Val);
}
_ = J.M(self, N.load, ref S[1151], 0d);
_ = J.Set(J.Get(self, N.S, ref S[1153]), N.flour, ref S[1154], 1d);
_ = J.Set(J.Get(self, N.oven, ref S[1156]), N.lit, ref S[1157], true);
_ = J.Set(J.Get(self, N.oven, ref S[1159]), N.grow, ref S[1160], 0d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
Val t_383 = J.Get(J.Get(self, N.a, ref S[1161]), N.tully, ref S[1162]);
if (J.T(J.Get(t_383, N.col, ref S[1163]))) { _ = J.M(M_world.colliders_153, N.splice, ref S[1164], J.M(M_world.colliders_153, N.indexOf, ref S[1165], J.Get(t_383, N.col, ref S[1166])), 1d);
_ = J.Set(t_383, N.col, ref S[1167], Val.Null);
}
_ = J.M(t_383, N.stand, ref S[1168], J.Get(self, N.counter, ref S[1169]));
_ = J.M(t_383, N.play, ref S[1170], "Cheer", true);
_ = J.M(self, N.call, ref S[1171], "tully", "Watch out, everyone! First fresh bread in two years, coming through!", 6d);
_ = J.M(J.Get(G_379, N.ui, ref S[1172]), N.hint, ref S[1173], "Tully's packed you a lunch. If you run out of hearts, it'll bring you back once.", 9d);
_ = J.M(self, N.win, ref S[1174], "flour", J.M(J.M(v2_26, N.copy, ref S[1175], pad_382), N.add, ref S[1176], J.M(v_25, N.set, ref S[1177], (-3d), 0.4d, (-3d))));
}
}
return default(Val);
}
public static Val Wick_42_lunch(Val self) { Val G_384 = J.Get(self, N.G, ref S[1178]);
Val S_385 = J.Get(self, N.S, ref S[1179]);
if ((!J.T(J.Get(S_385, N.flour, ref S[1180])) || ((J.T(out double t82, J.Gn(S_385, N.lunchT, ref S[1184])) ? t82 : 0d) > (J.T(out double t83, J.Gn(J.Get(G_384, N.state, ref S[1185]), N.playSecs, ref S[1186])) ? t83 : 0d)))) { return (Val)(false);
}
_ = J.Set(S_385, N.lunchT, ref S[1189], ((J.T(out double t84, J.Gn(J.Get(G_384, N.state, ref S[1187]), N.playSecs, ref S[1188])) ? t84 : 0d) + 180d));
Val pl_386 = J.Get(G_384, N.player, ref S[1190]);
_ = J.Set(pl_386, N.hp, ref S[1192], Lib.Min(J.Gn(pl_386, N.maxHp, ref S[1191]), 2d));
_ = J.Set(pl_386, N.iframes, ref S[1194], Lib.Max(J.Gn(pl_386, N.iframes, ref S[1193]), 2d));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_fx.burst_22(J.M(J.M(v_25, N.copy, ref S[1195], J.Get(pl_386, N.pos, ref S[1196])), N.setY, ref S[1197], (J.Yn(J.Get(pl_386, N.pos, ref S[1198]), ref S[1199]) + 1d)), J.O(L22, 40d, 16767120d, 5d, 0.9d, 0.5d));
_ = J.M(J.Get(G_384, N.ui, ref S[1200]), N.hint, ref S[1201], "You eat Tully's lunch. It's still warm!", 5d);
return (Val)(true);
}
public static Val Wick_42_startRace(Val self) { Val G_387 = default(Val);
G_387 = J.Get(self, N.G, ref S[1202]);
Val P_388 = J.Get(self, N.pig, ref S[1203]);
if (!J.Eq(J.Get(P_388, N.state, ref S[1204]), (Val)("tame"))) { return default(Val);
}
_ = J.M(J.Get(G_387, N.ui, ref S[1205]), N.fadeTo, ref S[1206], 1d, 0.4d);
if (!J.T(J.Get(self, N.rivals, ref S[1207]))) { _ = J.Set(self, N.rivals, ref S[1213], J.M(J.A(J.A("agnes", 14207160d, 4866112d, 5d, 1.02d), J.A("fitch", 16041120d, 16052456d, 3d, 0.965d), J.A("gus", 10119770d, 5913140d, 7d, 0.93d)), N.map, ref S[1208], J.F2((_78, p78_0, i_395) => { Val id_390 = J.At(p78_0, 0d);
Val col_391 = J.At(p78_0, 1d);
Val spot_392 = J.At(p78_0, 2d);
Val seed_393 = J.At(p78_0, 3d);
Val k_394 = J.At(p78_0, 4d);
Val g_396 = J.New((Val)M_pig.Pig_20, G_387, J.M(self, N.on, ref S[1209], 0.99d, (((J.N(i_395) - 1d) * 2.6d) + 1.3d)), "wick", J.O(L25, col_391, spot_392, seed_393, "race"));
_ = J.Set(g_396, N.racing, ref S[1210], true);
_ = M_levels.placeNew_13(J.Get(J.Get(g_396, N.shape, ref S[1211]), N.g, ref S[1212]));
return J.O(L26, id_390, g_396, k_394, J.GetK(J.A((-4.2d), (-1.6d), 4d), i_395));
})));
}
_ = J.Set(self, N.race, ref S[1214], J.O(L27, (-3.6d), 0d, Val.Null, 4d, 0d));
Val a_389 = J.M(self, N.on, ref S[1215], 0.985d, 1.2d);
_ = J.M(J.Get(P_388, N.pos, ref S[1216]), N.copy, ref S[1217], a_389);
_ = J.Set(P_388, N.yaw, ref S[1219], J.M(self, N.yawAt, ref S[1218], 0.985d));
_ = J.Set(P_388, N.sp, ref S[1220], 0d);
_ = J.Set(P_388, N.air, ref S[1221], false);
_ = J.Set(P_388, N.locked, ref S[1222], true);
if (!J.T(J.Get(P_388, N.on, ref S[1223]))) { _ = J.M(J.Get(G_387, N.player, ref S[1224]), N.teleport, ref S[1225], J.M(J.M(v_25, N.copy, ref S[1226], a_389), N.setY, ref S[1227], (J.Yn(a_389, ref S[1228]) + 1.6d)), J.Get(P_388, N.yaw, ref S[1229]));
_ = J.M(P_388, N.mount, ref S[1230], true);
} else { _ = J.Set(P_388, N.seat, ref S[1237], J.M(J.M(J.M(J.Get(J.Get(G_387, N.player, ref S[1231]), N.pos, ref S[1232]), N.copy, ref S[1233], a_389), N.setY, ref S[1234], (J.Yn(a_389, ref S[1235]) + 1.6d)), N.clone, ref S[1236]));
}
if (J.NN(out Val t85, J.Get(G_387, N.snapYaw, ref S[1238]))) { _ = J.CS(t85, G_387, (J.Gn(P_388, N.yaw, ref S[1239]) + Math.PI)); }
_ = J.M(J.Get(self, N.rivals, ref S[1240]), N.forEach, ref S[1241], J.F1((_79, r_397) => { _ = J.Set(r_397, N.u, ref S[1242], (-0.015d));
_ = J.Set(r_397, N.hop, ref S[1243], 0d);
_ = J.Set(J.Get(J.Get(J.Get(r_397, N.g, ref S[1247]), N.shape, ref S[1248]), N.g, ref S[1249]), N.visible, ref S[1250], true);
Val A_398 = J.GetK(J.Get(self, N.a, ref S[1251]), J.Get(r_397, N.id, ref S[1252]));
if (J.T(J.Get(A_398, N.col, ref S[1253]))) { _ = J.M(M_world.colliders_153, N.splice, ref S[1254], J.M(M_world.colliders_153, N.indexOf, ref S[1255], J.Get(A_398, N.col, ref S[1256])), 1d);
_ = J.Set(A_398, N.col, ref S[1257], Val.Null);
}
_ = J.M(A_398, N.play, ref S[1258], "Sit_Chair_Idle");
_ = J.Set(A_398, N.watch, ref S[1259], false);
return default(Val);
}));
{ Arr t87 = J.It(J.Get(self, N.car, ref S[1260])); for (int it87 = 0; it87 < t87.n; it87++) { Val c_399 = t87.a[it87];
{ _ = J.Set(c_399, N.t, ref S[1261], 0d);
} } }
_ = J.M(J.Get(G_387, N.ui, ref S[1262]), N.fadeTo, ref S[1263], 0d, 0.5d);
return default(Val);
}
public static Val Wick_42_raceStep(Val self, Val dt_400) { Val R_402 = default(Val);
Val G_401 = J.Get(self, N.G, ref S[1264]);
R_402 = J.Get(self, N.race, ref S[1265]);
Val P_403 = J.Get(self, N.pig, ref S[1266]);
Val before_404 = J.Get(R_402, N.t, ref S[1267]);
_ = J.Set(R_402, N.t, ref S[1269], J.Add(J.Get(R_402, N.t, ref S[1268]), dt_400));
{ Arr t88 = (kept304 ??= J.It(J.A(3d, 2d, 1d))); for (int it88 = 0; it88 < t88.n; it88++) { Val k_412 = t88.a[it88];
{ if (((J.N(before_404) < (-J.N(k_412))) && (J.N(J.Get(R_402, N.t, ref S[1271])) >= (-J.N(k_412))))) { _ = J.M(J.Get(G_401, N.ui, ref S[1272]), N.objective, ref S[1273], Lib.String(k_412), 0.9d);
_ = M_audio.bell_26((Val)((-5d)), 0.6d);
}
} } }
if (((J.N(before_404) < 0d) && (J.N(J.Get(R_402, N.t, ref S[1275])) >= 0d))) { _ = J.M(J.Get(G_401, N.ui, ref S[1276]), N.objective, ref S[1277], "Go!", 1.4d);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.Set(P_403, N.locked, ref S[1278], false);
}
if ((!J.T(J.Get(P_403, N.on, ref S[1279])) && (J.N(J.Get(R_402, N.t, ref S[1281])) > 0d))) { _ = J.Set(R_402, N.@out, ref S[1283], J.Add(J.Get(R_402, N.@out, ref S[1282]), dt_400));
if ((J.N(J.Get(R_402, N.@out, ref S[1285])) > 5d)) { return J.M(self, N.endRace, ref S[1286], 0d);
}
if (((J.N(J.Get(R_402, N.@out, ref S[1288])) > 0.2d) && (J.N(J.Get(R_402, N.@out, ref S[1290])) < 0.3d))) { _ = J.M(J.Get(G_401, N.ui, ref S[1291]), N.hint, ref S[1292], "Quick, get back on her!", 3d);
}
if (((J.N(J.M(J.Get(P_403, N.pos, ref S[1297]), N.distanceTo, ref S[1298], J.Get(J.Get(G_401, N.player, ref S[1299]), N.pos, ref S[1300]))) < 2.6d) && (J.N(J.Get(R_402, N.@out, ref S[1302])) > 0.8d))) { _ = J.M(P_403, N.mount, ref S[1303], true);
_ = J.Set(R_402, N.@out, ref S[1304], 0d);
}
} else { _ = J.Set(R_402, N.@out, ref S[1305], 0d);
}
double best_405 = 0d;
double bd_406 = 1000000000d;
double n_407 = J.Len(J.Get(self, N.pts, ref S[1306]));
{ double i_413 = 0d;
for (; (i_413 < n_407); i_413++) { { Val q_414 = J.At(J.Get(self, N.pts, ref S[1307]), i_413);
double d_415 = (Math.Pow((J.Xn(q_414, ref S[1308]) - J.Xn(J.Get(P_403, N.pos, ref S[1309]), ref S[1310])), 2d) + Math.Pow((J.Zn(q_414, ref S[1311]) - J.Zn(J.Get(P_403, N.pos, ref S[1312]), ref S[1313])), 2d));
if ((d_415 < bd_406)) { _ = (bd_406 = d_415);
_ = (best_405 = i_413);
}
} } }
double u_408 = (best_405 / n_407);
if (J.Eq(J.Get(R_402, N.last, ref S[1314]), Val.Null)) { _ = J.Set(R_402, N.last, ref S[1315], u_408);
_ = J.Set(R_402, N.prog, ref S[1316], ((u_408 > 0.5d) ? (u_408 - 1d) : u_408));
}
double du_409 = ((((u_408 - J.N(J.Get(R_402, N.last, ref S[1317]))) + 1.5d) % 1d) - 0.5d);
if (((Math.Abs(du_409) < 0.08d) && (bd_406 < (18d * 18d)))) { _ = J.Set(R_402, N.prog, ref S[1319], (J.Gn(R_402, N.prog, ref S[1318]) + du_409));
_ = J.Set(R_402, N.last, ref S[1320], u_408);
} else if ((bd_406 > (22d * 22d))) { _ = J.M(J.Get(G_401, N.ui, ref S[1321]), N.hint, ref S[1322], "You've gone off the track! It's back that way!", 1.5d);
}

double place_410 = 1d;
{ Arr t89 = J.It(J.Get(self, N.rivals, ref S[1323])); for (int it89 = 0; it89 < t89.n; it89++) { Val r_416 = t89.a[it89];
{ if ((J.N(J.Get(R_402, N.t, ref S[1325])) > 0d)) { double gap_420 = (J.Gn(R_402, N.prog, ref S[1326]) - J.N(J.Get(r_416, N.u, ref S[1327])));
double sp_421 = ((((15.1d + Lib.Max((-2.6d), Lib.Min(2d, (gap_420 * 26d)))) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1328])) * 0.7d)), J.Get(r_416, N.side, ref S[1329])))) * 1.1d)) * J.N(J.Get(r_416, N.k, ref S[1330]))) * Lib.Min(1d, (J.N(J.Get(R_402, N.t, ref S[1331])) / 1.6d)));
_ = J.Set(r_416, N.u, ref S[1334], J.Add(J.Get(r_416, N.u, ref S[1332]), (Val)(((sp_421 * J.N(dt_400)) / J.Gn(self, N.len, ref S[1333])))));
_ = J.Set(J.Get(r_416, N.g, ref S[1336]), N.sp, ref S[1337], sp_421);
} else { _ = J.Set(J.Get(r_416, N.g, ref S[1339]), N.sp, ref S[1340], 0d);
}
double f_417 = (((J.N(J.Get(r_416, N.u, ref S[1341])) % 1d) + 1d) % 1d);
{ Arr t92 = J.It(J.Get(self, N.hurdles, ref S[1342])); for (int it92 = 0; it92 < t92.n; it92++) { Val h_422 = t92.a[it92];
{ double d_423 = ((J.N(h_422) - f_417) * J.Gn(self, N.len, ref S[1343]));
if ((((d_423 > 0d) && (d_423 < 4.5d)) && !J.T(J.Get(r_416, N.hop, ref S[1344])))) { _ = J.Set(r_416, N.hop, ref S[1345], 0.001d);
}
} } }
if (J.T(J.Get(r_416, N.hop, ref S[1346]))) { _ = J.Set(r_416, N.hop, ref S[1348], J.Add(J.Get(r_416, N.hop, ref S[1347]), dt_400));
if ((J.N(J.Get(r_416, N.hop, ref S[1350])) > 0.62d)) { _ = J.Set(r_416, N.hop, ref S[1351], 0d);
}
}
Val q_418 = J.M(self, N.on, ref S[1352], J.Get(r_416, N.u, ref S[1353]), J.Add(J.Get(r_416, N.side, ref S[1354]), (Val)((Lib.Sin(((J.N(J.Get(self, N.t, ref S[1355])) * 0.5d) + (J.N(J.Get(r_416, N.side, ref S[1356])) * 3d))) * 1.1d))));
_ = J.M(J.Get(J.Get(r_416, N.g, ref S[1357]), N.pos, ref S[1358]), N.copy, ref S[1359], q_418);
_ = J.Set(J.Tmp(out Val t93, J.Get(J.Get(r_416, N.g, ref S[1360]), N.pos, ref S[1361])), N.y, ref S[1364], (J.Yn(t93, ref S[1362]) + (Lib.Sin((Lib.Min(1d, (J.N((J.T(out Val t94, J.Get(r_416, N.hop, ref S[1363])) ? t94 : (Val)(0d))) / 0.62d)) * Math.PI)) * 2.3d)));
_ = J.Set(J.Get(r_416, N.g, ref S[1367]), N.air, ref S[1368], !!J.T(J.Get(r_416, N.hop, ref S[1366])));
_ = J.Set(J.Get(r_416, N.g, ref S[1372]), N.vy, ref S[1373], (J.T(J.Get(r_416, N.hop, ref S[1370])) ? (6d - (J.N(J.Get(r_416, N.hop, ref S[1371])) * 20d)) : 0d));
_ = J.Set(J.Get(r_416, N.g, ref S[1377]), N.yaw, ref S[1378], J.M(self, N.yawAt, ref S[1375], J.Get(r_416, N.u, ref S[1376])));
_ = J.M(J.Get(r_416, N.g, ref S[1379]), N.update, ref S[1380], dt_400);
Val A_419 = J.GetK(J.Get(self, N.a, ref S[1381]), J.Get(r_416, N.id, ref S[1382]));
_ = J.Set(J.Tmp(out Val t98, J.M(J.Get(A_419, N.pos, ref S[1383]), N.copy, ref S[1384], J.Get(J.Get(r_416, N.g, ref S[1385]), N.pos, ref S[1386]))), N.y, ref S[1388], (J.Yn(t98, ref S[1387]) + 1.05d));
_ = J.Set(A_419, N.yaw, ref S[1391], J.Get(J.Get(r_416, N.g, ref S[1389]), N.yaw, ref S[1390]));
if ((J.N(J.Get(r_416, N.u, ref S[1394])) > J.Gn(R_402, N.prog, ref S[1395]))) { place_410++;
}
if (((J.N(J.Get(r_416, N.u, ref S[1397])) >= 2d) && !J.T(J.Get(r_416, N.done, ref S[1398])))) { _ = J.Set(r_416, N.done, ref S[1399], true);
}
} } }
double lap_411 = Lib.Max(1d, Lib.Min(2d, (Math.Floor(J.Gn(R_402, N.prog, ref S[1400])) + 1d)));
if ((J.N(J.Get(R_402, N.t, ref S[1402])) > 1.4d)) { _ = J.M(J.Get(G_401, N.ui, ref S[1403]), N.objective, ref S[1404], string.Concat(J.S(J.At(J.A("", "1st", "2nd", "3rd", "4th"), place_410)), " &nbsp; lap ", J.S(lap_411), " / 2"), 0.4d);
}
if (((J.T(J.Get(R_402, N.place, ref S[1405])) && (place_410 < J.N(J.Get(R_402, N.place, ref S[1407])))) && (J.N(J.Get(R_402, N.t, ref S[1409])) > 4d))) { _ = M_audio.sfx_20((Val)("chime"), 1d);
if ((Lib.Random() < 0.5d)) { _ = J.M(self, N.call, ref S[1410], (J.T(out Val t99, (J.NN(out Val t100, J.M(J.Get(self, N.rivals, ref S[1411]), N.find, ref S[1412], J.F1((_81, r_424) => (Val)(((J.N(J.Get(r_424, N.u, ref S[1415])) < J.Gn(R_402, N.prog, ref S[1416])) && (J.N(J.Get(r_424, N.u, ref S[1419])) > (J.Gn(R_402, N.prog, ref S[1420]) - 0.03d))))))) ? J.Get(t100, N.id, ref S[1421]) : default(Val))) ? t99 : (Val)("gus")), J.At(J.A("Oi!", "See you at the finish line!", "Hey! I was about to take that corner!"), Math.Floor((Lib.Random() * 3d))), 2.4d);
}
}
_ = J.Set(R_402, N.place, ref S[1422], place_410);
if ((J.Gn(R_402, N.prog, ref S[1424]) >= 2d)) { _ = J.M(self, N.endRace, ref S[1425], place_410);
}
return default(Val);
}
public static Val Wick_42_endRace(Val self, Val place_425) { Val G_426 = J.Get(self, N.G, ref S[1426]);
_ = J.Set(self, N.race, ref S[1427], Val.Null);
{ Arr t102 = J.It(J.Get(self, N.rivals, ref S[1428])); for (int it102 = 0; it102 < t102.n; it102++) { Val r_427 = t102.a[it102];
{ _ = J.Set(J.Get(J.Get(J.Get(r_427, N.g, ref S[1432]), N.shape, ref S[1433]), N.g, ref S[1434]), N.visible, ref S[1435], false);
_ = J.Set(r_427, N.done, ref S[1436], false);
Val A_428 = J.GetK(J.Get(self, N.a, ref S[1437]), J.Get(r_427, N.id, ref S[1438]));
_ = J.M(A_428, N.stand, ref S[1439], J.GetK(J.Get(self, N.spot, ref S[1440]), J.Get(r_427, N.id, ref S[1441])));
} } }
_ = J.Set(J.Get(self, N.pig, ref S[1443]), N.locked, ref S[1444], false);
if (!J.T(place_425)) { _ = J.M(J.Get(G_426, N.ui, ref S[1445]), N.hint, ref S[1446], "Talk to Gus if you want to race again.", 5d);
return default(Val);
}
if (J.Eq(place_425, (Val)(1d))) { _ = M_audio.sfx_20((Val)("fanfare"), 1d);
bool first_429 = !J.T(J.Get(J.Get(self, N.S, ref S[1447]), N.derby, ref S[1448]));
_ = J.Set(J.Get(self, N.S, ref S[1450]), N.derby, ref S[1451], 1d);
_ = J.M(self, N.call, ref S[1452], "agnes", (first_429 ? "I've won this for nine years in a row! Nine! Well, I suppose you'd better have the winner's hat. Look after it." : "You won again? Somebody check that pig for springs!"), 6d);
if (first_429) { _ = J.M(J.Get(G_426, N.ui, ref S[1453]), N.hint, ref S[1454], "Pudding's decided she wants to live with you! Look for her on the other islands.", 9d);
Val p_430 = J.Get(J.Get(self, N.pig, ref S[1455]), N.pos, ref S[1456]);
_ = J.M(self, N.win, ref S[1457], "derby", J.M(v2_26, N.set, ref S[1458], (J.Xn(p_430, ref S[1459]) + (Lib.Sin(J.Gn(J.Get(self, N.pig, ref S[1460]), N.yaw, ref S[1461])) * 7d)), (J.Yn(p_430, ref S[1462]) + 0.4d), (J.Zn(p_430, ref S[1463]) + (Lib.Cos(J.Gn(J.Get(self, N.pig, ref S[1464]), N.yaw, ref S[1465])) * 7d))));
}
} else { _ = M_audio.sfx_20((Val)("fall"), 1d);
_ = J.M(self, N.call, ref S[1466], (J.Eq(place_425, (Val)(4d)) ? "gus" : "agnes"), (J.Eq(place_425, (Val)(4d)) ? "I beat somebody! I actually beat somebody!" : "That was close! Try going wide at the mill, then cutting in under the cliff."), 5d);
_ = J.M(J.Get(G_426, N.ui, ref S[1467]), N.objective, ref S[1468], string.Concat(J.S(J.GetK(J.A("", "", "2nd", "3rd", "4th"), place_425)), ". Talk to Gus to go again"), 7d);
}
_ = J.M(G_426, N.save, ref S[1469]);
return default(Val);
}
public static Val Wick_42_startNight(Val self) { Val G_431 = J.Get(self, N.G, ref S[1470]);
_ = J.Set(self, N.ringT, ref S[1471], 3d);
_ = M_audio.sfx_20((Val)("gong"), 1d);
_ = M_audio.bell_26((Val)((-12d)), 0.9d);
_ = J.Set(self, N.nightOn, ref S[1472], J.O(L28, (-5d), 0d, J.A(), 0d));
_ = J.Set(self, N.fuel, ref S[1473], 100d);
_ = J.Set(self, N.flare, ref S[1474], 0d);
_ = J.Set(J.Get(self, N.fireLamp, ref S[1476]), N.lit, ref S[1477], true);
_ = J.Set(J.Get(self, N.fireLamp, ref S[1479]), N.grow, ref S[1480], 0d);
{ Arr t108 = J.It(J.Get(self, N.homes, ref S[1481])); for (int it108 = 0; it108 < t108.n; it108++) { Val h_432 = t108.a[it108];
{ _ = J.Set(h_432, N.dim, ref S[1482], true);
} } }
_ = J.M(J.Get(G_431, N.ui, ref S[1483]), N.banner, ref S[1484], "the long night", "Keep the fire in", "");
_ = J.M(self, N.call, ref S[1485], "agnes", "Everybody get around the fire, and grab something you can throw!", 5d);
_ = J.M(J.Get(G_431, N.ui, ref S[1486]), N.hint, ref S[1487], "Hit the bonfire with Ember to make it <b>roar</b> and scare them back.", 8d);
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(J.A("agnes", "tully", "fitch", "gus", "dot"), N.forEach, ref S[1488], J.F2((_84, id_433, i_434) => { double a_435 = (((J.N(i_434) / 5d) * TAU_27) + 0.5d);
Val A_436 = J.GetK(J.Get(self, N.a, ref S[1489]), id_433);
if (J.T(J.Get(A_436, N.col, ref S[1490]))) { _ = J.M(M_world.colliders_153, N.splice, ref S[1491], J.M(M_world.colliders_153, N.indexOf, ref S[1492], J.Get(A_436, N.col, ref S[1493])), 1d);
_ = J.Set(A_436, N.col, ref S[1494], Val.Null);
}
_ = J.M(J.M(J.Get(A_436, N.pos, ref S[1495]), N.copy, ref S[1496], J.Get(self, N.fire, ref S[1497])), N.add, ref S[1498], J.M(v_25, N.set, ref S[1499], (Lib.Cos(a_435) * 4.6d), 0d, (Lib.Sin(a_435) * 4.6d)));
_ = J.Set(J.Get(A_436, N.pos, ref S[1505]), N.y, ref S[1506], M_world.groundAt_143(J.Xn(J.Get(A_436, N.pos, ref S[1501]), ref S[1502]), J.Zn(J.Get(A_436, N.pos, ref S[1503]), ref S[1504]), 90d));
_ = J.Set(A_436, N.throwT, ref S[1507], (1d + (J.N(i_434) * 0.6d)));
_ = J.Set(A_436, N.watch, ref S[1508], false);
_ = J.M(A_436, N.play, ref S[1509], "Idle");
return default(Val);
}));
_ = Lib.Object_assign(J.Get(M_levels.LOOK_15, N.wick, ref S[1510]), J.O(L29, J.A(1315370d, 1711172d), J.A(3023936d, 5913172d), J.A(2761784d, 4863048d), J.A(8423616d, 11051224d), J.A(5921416d, 8026280d), J.A(2762816d, 4864600d)));
return default(Val);
}
public static Val Wick_42_bite(Val self, Val n_437, Val p_438) { _ = J.Set(self, N.fuel, ref S[1512], Lib.Max(0d, (J.Gn(self, N.fuel, ref S[1511]) - J.N(n_437))));
_ = J.Set(self, N.dipT, ref S[1513], 0.5d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_fx.burst_22(J.M(J.M(v_25, N.copy, ref S[1514], p_438), N.setY, ref S[1515], (J.Yn(p_438, ref S[1516]) + 1d)), J.O(L22, 20d, 6969992d, 4d, 0.8d, 0.7d));
_ = M_input.rumble_8(0.3d, 0.2d, 90d);
return default(Val);
}
public static Val Wick_42_roar(Val self) { Val G_439 = J.Get(self, N.G, ref S[1517]);
if ((!J.T(J.Get(self, N.nightOn, ref S[1518])) || (J.Gn(self, N.flare, ref S[1520]) > 0d))) { return (Val)(false);
}
_ = J.Set(self, N.flare, ref S[1521], HOLD_T_40);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(G_439, N.shake, ref S[1522], 0.5d);
_ = M_input.rumble_8(0.8d, 0.6d, 250d);
Val f_440 = J.Get(self, N.fire, ref S[1523]);
_ = M_fx.burst_22(J.M(J.M(v_25, N.copy, ref S[1524], f_440), N.setY, ref S[1525], (J.Yn(f_440, ref S[1526]) + 2.4d)), J.O(L22, 110d, 16752704d, 15d, 0.9d, 1d));
_ = M_fx.burst_22(J.M(J.M(v_25, N.copy, ref S[1527], f_440), N.setY, ref S[1528], (J.Yn(f_440, ref S[1529]) + 0.6d)), J.O(L30, 70d, 16765040d, 20d, 0.6d, 0.7d, true));
_ = J.Set(self, N.roarT, ref S[1530], 0.7d);
{ Arr t110 = J.It(J.Get(J.Get(self, N.nightOn, ref S[1531]), N.left, ref S[1532])); for (int it110 = 0; it110 < t110.n; it110++) { Val g_441 = t110.a[it110];
{ if ((!J.T(J.Get(g_441, N.dead, ref S[1533])) && (Lib.Hypot((J.Xn(J.Get(g_441, N.pos, ref S[1540]), ref S[1541]) - J.Xn(f_440, ref S[1542])), (J.Zn(J.Get(g_441, N.pos, ref S[1543]), ref S[1544]) - J.Zn(f_440, ref S[1545]))) < 11.5d))) { _ = J.M(g_441, N.damage, ref S[1546], 3d, f_440, G_439, 15d, true);
}
} } }
return (Val)(true);
}
public static Val Wick_42_nightStep(Val self, Val dt_442) { Val G_443 = J.Get(self, N.G, ref S[1547]);
Val N_444 = J.Get(self, N.nightOn, ref S[1548]);
_ = J.Set(N_444, N.t, ref S[1550], J.Add(J.Get(N_444, N.t, ref S[1549]), dt_442));
Val WAVES_445 = J.A(J.A(10d, "They're coming in from the wheat field!"), J.A(14d, "There are more of them! Behind the mill!"), J.A(17d, "They're all around us!"), J.A(11d, "What on earth is that thing?"));
_ = J.Set(N_444, N.left, ref S[1554], J.M(J.Get(N_444, N.left, ref S[1551]), N.filter, ref S[1552], J.F1((_88, g_447) => (Val)(!J.T(J.Get(g_447, N.dead, ref S[1553]))))));
if ((J.T((J.NN(out Val t111, J.Get(N_444, N.queue, ref S[1555])) ? (Val)(J.Len(t111)) : default(Val))) && (J.Set(N_444, N.qT, ref S[1559], (J.N(J.Get(N_444, N.qT, ref S[1558])) - J.N(dt_442))) <= 0d))) { _ = J.Set(N_444, N.qT, ref S[1560], 0.42d);
Val q_448 = J.M(J.Get(N_444, N.queue, ref S[1561]), N.pop, ref S[1562]);
Val a_449 = J.Add(J.Get(N_444, N.dir, ref S[1563]), (Val)(((Lib.Random() - 0.5d) * ((J.N(J.Get(N_444, N.wave, ref S[1565])) > 2d) ? 6.2d : 1.7d))));
double r_450 = 40d;
bool big_451 = J.Eq(q_448, (Val)("big"));
Val g_452 = J.New((Val)Nightling_41, at_30((Val)((Lib.Cos(J.N(a_449)) * r_450)), (Val)(((Lib.Sin(J.N(a_449)) * r_450) - 4d)), default(Val)), J.Get(G_443, N.scene, ref S[1566]), self, big_451);
_ = M_levels.placeNew_13(J.Get(g_452, N.obj, ref S[1567]));
_ = J.Set(g_452, N.add, ref S[1568], true);
_ = J.M(J.Get(G_443, N.gloomlings, ref S[1569]), N.push, ref S[1570], g_452);
_ = J.M(J.Get(N_444, N.left, ref S[1571]), N.push, ref S[1572], g_452);
if (big_451) { _ = J.Set(self, N.boss, ref S[1573], g_452);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(G_443, N.shake, ref S[1574], 0.6d);
}
}
if ((((J.N(J.Get(N_444, N.t, ref S[1576])) > 0d) && !J.T(J.Len(J.Get(N_444, N.left, ref S[1577])))) && !J.T((J.NN(out Val t112, J.Get(N_444, N.queue, ref S[1578])) ? (Val)(J.Len(t112)) : default(Val))))) { if (J.Eq(J.Get(N_444, N.wave, ref S[1579]), (Val)(J.Len(WAVES_445)))) { return J.M(self, N.dawn, ref S[1580]);
}
if (!J.T(J.Get(N_444, N.rest, ref S[1581]))) { _ = J.Set(N_444, N.rest, ref S[1583], (J.T(J.Get(N_444, N.wave, ref S[1582])) ? 3.4d : 0.01d));
if (J.T(J.Get(N_444, N.wave, ref S[1584]))) { _ = J.Set(self, N.fuel, ref S[1586], Lib.Min(100d, (J.Gn(self, N.fuel, ref S[1585]) + 24d)));
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = J.M(self, N.call, ref S[1587], "tully", J.At(J.A("We need more wood! Here, burn my chair!", "Take my shelf! I never liked that shelf.", "Take the whole shop counter! Just keep it burning!"), (J.N(J.Get(N_444, N.wave, ref S[1588])) - 1d)), 3.4d);
}
} else if ((J.Set(N_444, N.rest, ref S[1592], (J.N(J.Get(N_444, N.rest, ref S[1591])) - J.N(dt_442))) <= 0d)) { _ = J.Set(N_444, N.rest, ref S[1593], 0d);
Val t113 = J.At(WAVES_445, (J.N(J.Set(N_444, N.wave, ref S[1595], J.N(J.Get(N_444, N.wave, ref S[1594])) + 1d)) - 1d));
Val n_453 = J.At(t113, 0d);
Val l_454 = J.At(t113, 1d);
_ = J.Set(N_444, N.queue, ref S[1597], J.M(Lib.Array(n_453), N.fill, ref S[1596], "s"));
if (J.Eq(J.Get(N_444, N.wave, ref S[1598]), (Val)(J.Len(WAVES_445)))) { _ = J.M(J.Get(N_444, N.queue, ref S[1599]), N.splice, ref S[1600], 2d, 0d, "big");
}
_ = J.Set(N_444, N.qT, ref S[1601], 0d);
_ = J.Set(N_444, N.dir, ref S[1603], J.At(J.A(2.4d, 4d, 0d, 5.2d), (J.N(J.Get(N_444, N.wave, ref S[1602])) - 1d)));
_ = J.M(self, N.call, ref S[1604], (J.Eq(J.Get(N_444, N.wave, ref S[1605]), (Val)(4d)) ? "fitch" : "agnes"), l_454, 3.5d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
_ = J.M(J.Get(G_443, N.ui, ref S[1606]), N.objective, ref S[1607], string.Concat("The dark comes &nbsp; ", J.S(J.Get(N_444, N.wave, ref S[1608])), " / ", J.S(J.Len(WAVES_445))), 4d);
}

}
{ Arr t114 = (kept305 ??= J.It(J.A("agnes", "tully", "fitch", "gus", "dot"))); for (int it114 = 0; it114 < t114.n; it114++) { Val id_455 = t114.a[it114];
{ Val A_456 = J.GetK(J.Get(self, N.a, ref S[1609]), id_455);
Val b_457 = Val.Null;
double bd_458 = 17d;
{ Arr t115 = J.It(J.Get(N_444, N.left, ref S[1610])); for (int it115 = 0; it115 < t115.n; it115++) { Val g_459 = t115.a[it115];
{ double d_460 = Lib.Hypot((J.Xn(J.Get(g_459, N.pos, ref S[1611]), ref S[1612]) - J.Xn(J.Get(A_456, N.pos, ref S[1613]), ref S[1614])), (J.Zn(J.Get(g_459, N.pos, ref S[1615]), ref S[1616]) - J.Zn(J.Get(A_456, N.pos, ref S[1617]), ref S[1618])));
if ((d_460 < bd_458)) { _ = (bd_458 = d_460);
_ = (b_457 = g_459);
}
} } }
if (J.T(b_457)) { _ = J.Set(A_456, N.yaw, ref S[1627], Lib.Atan2((J.Xn(J.Get(b_457, N.pos, ref S[1619]), ref S[1620]) - J.Xn(J.Get(A_456, N.pos, ref S[1621]), ref S[1622])), (J.Zn(J.Get(b_457, N.pos, ref S[1623]), ref S[1624]) - J.Zn(J.Get(A_456, N.pos, ref S[1625]), ref S[1626]))));
if ((J.Set(A_456, N.throwT, ref S[1631], (J.Gn(A_456, N.throwT, ref S[1630]) - J.N(dt_442))) <= 0d)) { _ = J.Set(A_456, N.throwT, ref S[1632], (3.8d + (Lib.Random() * 2d)));
_ = J.M(A_456, N.play, ref S[1633], "Throw", true, 1.4d);
_ = J.M(self, N.turnip, ref S[1634], J.Get(A_456, N.pos, ref S[1635]), b_457);
}
}
} } }
if ((J.Gn(self, N.fuel, ref S[1637]) <= 0d)) { _ = J.M(self, N.endNight, ref S[1638]);
{ Arr t116 = J.It(J.Get(N_444, N.left, ref S[1639])); for (int it116 = 0; it116 < t116.n; it116++) { Val g_461 = t116.a[it116];
{ _ = J.M(g_461, N.die, ref S[1640], G_443, false);
} } }
_ = J.Set(J.Get(self, N.fireLamp, ref S[1642]), N.lit, ref S[1643], false);
_ = M_audio.sfx_20((Val)("fall"), 1d);
_ = J.M(self, N.call, ref S[1644], "agnes", "Don't worry, we've got plenty more chairs. Catch your breath, then ring the bell and we'll try again.", 6d);
return default(Val);
}
Val pl_446 = J.Get(G_443, N.player, ref S[1645]);
if (((Lib.Hypot((J.Xn(J.Get(pl_446, N.pos, ref S[1654]), ref S[1655]) - J.Xn(J.Get(self, N.fire, ref S[1656]), ref S[1657])), (J.Zn(J.Get(pl_446, N.pos, ref S[1658]), ref S[1659]) - J.Zn(J.Get(self, N.fire, ref S[1660]), ref S[1661]))) > 85d) || !J.Eq(J.Get(G_443, N.level, ref S[1662]), (Val)("wick")))) { _ = J.M(self, N.endNight, ref S[1663]);
{ Arr t118 = J.It(J.Get(N_444, N.left, ref S[1664])); for (int it118 = 0; it118 < t118.n; it118++) { Val g_462 = t118.a[it118];
{ _ = J.M(g_462, N.die, ref S[1665], G_443, false);
} } }
_ = J.Set(J.Get(self, N.fireLamp, ref S[1667]), N.lit, ref S[1668], false);
}
return default(Val);
}
public static Val Wick_42_turnip(Val self, Val from_463, Val foe_464) { Val s_465 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_465, N.add, ref S[1669], M_beasts.egg_8(0.2d, 0.18d, 0.2d, Val.Null, 10d, default(Val)), 15259880d);
_ = J.M(s_465, N.add, ref S[1670], M_beasts.blade_12((Val)(0.3d), 0.1d, 0.2d, 0.35d), 8036426d, J.A(0d, 0.1d, 0d));
_ = J.M(J.Get(self, N.tur, ref S[1671]), N.push, ref S[1672], J.O(L31, J.M(s_465, N.mesh, ref S[1673], J.Get(self, N.clay, ref S[1674]), J.Get(self, N.props, ref S[1675])), J.M(J.M(from_463, N.clone, ref S[1676]), N.setY, ref S[1677], (J.Yn(from_463, ref S[1678]) + 1.6d)), foe_464, 0d));
return default(Val);
}
public static Val Wick_42_endNight(Val self) { _ = J.Set(self, N.nightOn, ref S[1679], Val.Null);
_ = J.Set(self, N.boss, ref S[1680], Val.Null);
{ Arr t120 = J.It(J.Get(self, N.homes, ref S[1681])); for (int it120 = 0; it120 < t120.n; it120++) { Val h_466 = t120.a[it120];
{ _ = J.Set(h_466, N.dim, ref S[1682], false);
} } }
_ = Lib.Object_assign(J.Get(M_levels.LOOK_15, N.wick, ref S[1683]), J.Get(self, N.day, ref S[1684]));
{ Arr t121 = J.Walk(J.Get(self, N.a, ref S[1685])); for (int it121 = 0; it121 < t121.n; it121++) { string id_467 = J.S(t121.a[it121]);
{ _ = J.M(J.GetK(J.Get(self, N.a, ref S[1686]), id_467), N.stand, ref S[1687], J.GetK(J.Get(self, N.spot, ref S[1688]), id_467));
} } }
return default(Val);
}
public static Val Wick_42_dawn(Val self) { Val G_468 = J.Get(self, N.G, ref S[1689]);
_ = J.M(self, N.endNight, ref S[1690]);
_ = J.Set(J.Get(self, N.S, ref S[1692]), N.night, ref S[1693], 1d);
_ = J.Set(self, N.fuel, ref S[1694], 100d);
_ = J.Set(J.Get(self, N.fireLamp, ref S[1696]), N.lit, ref S[1697], true);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = J.M(self, N.festoon, ref S[1698]);
{ Arr t124 = J.It(J.Get(self, N.homes, ref S[1699])); for (int it124 = 0; it124 < t124.n; it124++) { Val h_469 = t124.a[it124];
{ _ = M_fx.burst_22(J.Get(h_469, N.top, ref S[1700]), J.O(L21, 50d, 16765040d, 10d, 1.4d, 0.6d, 8d));
} } }
{ Arr t125 = J.Walk(J.Get(self, N.a, ref S[1701])); for (int it125 = 0; it125 < t125.n; it125++) { string id_470 = J.S(t125.a[it125]);
{ _ = J.M(J.GetK(J.Get(self, N.a, ref S[1702]), id_470), N.play, ref S[1703], "Cheer", true);
} } }
_ = J.M(G_468, N.save, ref S[1704]);
_ = J.Set(self, N.dawnT, ref S[1705], 3.4d);
return default(Val);
}
public static Val Wick_42_letter(Val self) { Val G_471 = default(Val);
G_471 = J.Get(self, N.G, ref S[1706]);
_ = J.M(J.Get(G_471, N.story, ref S[1707]), N.scene, ref S[1708], J.A(J.A("fitch", "Did we win? Is it morning?"), J.A("agnes", "It is. We did it, love.", "I've got something to show you. This letter was in the basket when the balloon came home. I told everyone I hadn't opened it, but of course I had."), J.A("juniper", "\"Mum, I met a man stuck at the top of a tower on Emberfall, and he was down to his last match. So I gave him half our ember. Please don't be cross.\"", "\"It's all water east of there, so I'm going to find a boat. The balloon uses too much fire, so I'm sending it home to you.\"", "\"Please leave a light on for me. It doesn't matter which one. I'll know it's you.\""), J.A("agnes", "Well, they're all on now. Every last one.", "You travel a lot more than I do. She's tall, she's loud, and she won't be wearing a coat. If you see her, tell her we're all right, and that I want my casserole dish back.")), J.F0((_93) => { _ = J.M(J.Get(G_471, N.ui, ref S[1709]), N.banner, ref S[1710], "the long night is over", "Highwick", "Nobody wants to go to bed");
_ = J.M(self, N.win, ref S[1711], "night", at_30((Val)((-3d)), (Val)(8d), default(Val)));
return default(Val);
}));
return default(Val);
}
public static Val Wick_42_festoon(Val self, Val quiet_472) { Val s_473 = default(Val);
if (J.T(J.Get(self, N.fest, ref S[1712]))) { return default(Val);
}
_ = J.Set(self, N.fest, ref S[1713], J.A());
s_473 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(J.Get(self, N.homes, ref S[1714]), N.forEach, ref S[1715], J.F2((_95, h_475, i_476) => { Val a_478 = default(Val);
Val b_479 = default(Val);
Val n_477 = J.At(J.Get(self, N.homes, ref S[1716]), (J.N(J.Add(i_476, (Val)(1d))) % 6d));
a_478 = J.M(h_475, N.w, ref S[1717], 0d, (RIDGE_33 + 0.4d), 0d);
b_479 = J.M(n_477, N.w, ref S[1718], 0d, (RIDGE_33 + 0.4d), 0d);
Val pt_480 = J.F1((_96, k_481) => J.A((J.Xn(a_478, ref S[1719]) + ((J.Xn(b_479, ref S[1720]) - J.Xn(a_478, ref S[1721])) * J.N(k_481))), ((J.Yn(a_478, ref S[1722]) + ((J.Yn(b_479, ref S[1723]) - J.Yn(a_478, ref S[1724])) * J.N(k_481))) - (Lib.Sin((J.N(k_481) * Math.PI)) * 1.9d)), (J.Zn(a_478, ref S[1725]) + ((J.Zn(b_479, ref S[1726]) - J.Zn(a_478, ref S[1727])) * J.N(k_481)))));
_ = J.M(s_473, N.add, ref S[1728], M_beasts.tube_10(J.M(J.A(0d, 0.25d, 0.5d, 0.75d, 1d), N.map, ref S[1729], pt_480), J.A(0.03d, 0.03d, 0.03d), 5d, 24d, default(Val)), 4864564d);
{ double k_482 = 1d;
for (; (k_482 < 8d); k_482++) { { Val q_483 = J.C(pt_480, (k_482 / 8d));
Val g_484 = M_fx.glowSprite_24(J.At(J.A(16760928d, 16747098d, 16769184d), (k_482 % 3d)), 1.5d, 0.95d);
_ = J.M(J.Get(g_484, N.position, ref S[1730]), N.set, ref S[1731], J.At(q_483, 0d), (J.N(J.At(q_483, 1d)) - 0.3d), J.At(q_483, 2d));
_ = J.M(J.Get(self, N.props, ref S[1732]), N.add, ref S[1733], g_484);
_ = J.M(J.Get(self, N.fest, ref S[1734]), N.push, ref S[1735], g_484);
} } }
return default(Val);
}));
Val m_474 = J.M(s_473, N.mesh, ref S[1736], J.Get(self, N.clay, ref S[1737]), J.Get(self, N.props, ref S[1738]));
_ = J.Set(m_474, N.castShadow, ref S[1739], false);
if (!J.T(quiet_472)) { _ = M_levels.placeNew_13(m_474);
}
return default(Val);
}
public static Val Wick_42_fires(Val self) { return J.M(J.M(J.Get(self, N.homes, ref S[1740]), N.filter, ref S[1741], J.F1((_98, h_485) => (J.T(out Val t126, J.Get(J.Get(h_485, N.lamp, ref S[1742]), N.lit, ref S[1743])) ? (Val)(!J.T(J.Get(h_485, N.dim, ref S[1744]))) : t126))), N.map, ref S[1745], J.F1((_99, h_486) => J.Get(h_486, N.top, ref S[1746])));
}
public static Val Wick_42_smash(Val self, Val p_487, Val r_488) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1747]), N.level, ref S[1748]), (Val)("wick"))) { return default(Val);
}
{ double i_489 = 0d;
for (; (i_489 < J.Len(J.Get(self, N.pump, ref S[1750]))); i_489++) { { Val q_490 = J.At(J.Get(self, N.pump, ref S[1751]), i_489);
if (((J.T(J.Get(q_490, N.on, ref S[1752])) && (Lib.Hypot((J.Xn(J.Get(q_490, N.p, ref S[1760]), ref S[1761]) - J.Xn(p_487, ref S[1762])), (J.Zn(J.Get(q_490, N.p, ref S[1763]), ref S[1764]) - J.Zn(p_487, ref S[1765]))) < J.N(J.Add(r_488, (Val)((0.5d * J.N(J.Get(q_490, N.k, ref S[1766])))))))) && (Math.Abs((J.Yn(J.Get(q_490, N.p, ref S[1770]), ref S[1771]) - J.Yn(p_487, ref S[1772]))) < 2d))) { _ = J.M(self, N.squash, ref S[1773], i_489);
}
} } }
return default(Val);
}
public static Val Wick_42_squash(Val self, Val i_491) { Val G_492 = J.Get(self, N.G, ref S[1774]);
Val q_493 = J.GetK(J.Get(self, N.pump, ref S[1775]), i_491);
_ = J.Set(q_493, N.on, ref S[1776], false);
_ = J.Set(q_493, N.t, ref S[1777], 0d);
_ = J.M(self, N.drawPump, ref S[1778], i_491);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_audio.sfx_20((Val)("slip"), 1d);
_ = M_input.rumble_8(0.3d, 0.3d, 60d);
_ = M_fx.burst_22(J.M(J.M(v_25, N.copy, ref S[1779], J.Get(q_493, N.p, ref S[1780])), N.setY, ref S[1781], (J.Yn(J.Get(q_493, N.p, ref S[1782]), ref S[1783]) + 0.6d)), J.O(L21, 34d, 16747050d, 8d, 0.7d, 0.5d, 3d));
_ = M_fx.burst_22(v_25, J.O(L21, 12d, 16773296d, 6d, 0.8d, 0.25d, 4d));
_ = J.Set(self, N.squashed, ref S[1785], ((J.T(out double t127, J.Gn(self, N.squashed, ref S[1784])) ? t127 : 0d) + 1d));
{ double k_494 = 0d;
for (; (k_494 < 2d); k_494++) { { _ = J.M(J.Get(G_492, N.motes, ref S[1786]), N.add, ref S[1787], J.M(v2_26, N.set, ref S[1788], ((J.Xn(J.Get(q_493, N.p, ref S[1789]), ref S[1790]) + Lib.Random()) - 0.5d), (J.Yn(J.Get(q_493, N.p, ref S[1791]), ref S[1792]) + 1.2d), ((J.Zn(J.Get(q_493, N.p, ref S[1793]), ref S[1794]) + Lib.Random()) - 0.5d)), false);
} } }
if ((J.Gn(self, N.squashed, ref S[1795]) == 8d)) { _ = J.M(self, N.call, ref S[1796], "dot", "Those were the prize pumpkins! You threw all of the prize pumpkins!", 5d);
}
return default(Val);
}
public static Val Wick_42_hitPump(Val self, Val pos_495, Val r_496) { bool hit_497 = default(bool);
hit_497 = false;
if (J.Eq(J.Get(J.Get(self, N.G, ref S[1797]), N.level, ref S[1798]), (Val)("wick"))) { _ = J.M(J.Get(self, N.pump, ref S[1799]), N.forEach, ref S[1800], J.F2((_103, q_498, i_499) => { if ((J.T(J.Get(q_498, N.on, ref S[1801])) && (Lib.Hypot((J.Xn(J.Get(q_498, N.p, ref S[1812]), ref S[1813]) - J.Xn(pos_495, ref S[1814])), ((J.Yn(J.Get(q_498, N.p, ref S[1815]), ref S[1816]) + 0.5d) - J.Yn(pos_495, ref S[1817])), (J.Zn(J.Get(q_498, N.p, ref S[1818]), ref S[1819]) - J.Zn(pos_495, ref S[1820]))) < J.N(J.Add(r_496, (Val)((0.55d * J.N(J.Get(q_498, N.k, ref S[1821]))))))))) { _ = J.M(self, N.squash, ref S[1822], i_499);
_ = (hit_497 = true);
}
return default(Val);
}));
}
return (Val)(hit_497);
}
public static Val Wick_42_fireAt(Val self, Val pos_500, Val r_501) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1823]), N.level, ref S[1824]), (Val)("wick"))) { return (Val)(false);
}
{ Arr t128 = J.It(J.Get(self, N.homes, ref S[1825])); for (int it128 = 0; it128 < t128.n; it128++) { Val h_503 = t128.a[it128];
{ if ((!J.T(J.Get(J.Get(h_503, N.lamp, ref S[1826]), N.lit, ref S[1827])) && (J.N(J.M(J.Get(h_503, N.top, ref S[1830]), N.distanceTo, ref S[1831], pos_500)) < J.N(J.Add(r_501, (Val)(1.5d)))))) { _ = J.M(self, N.light, ref S[1832], h_503);
return (Val)(true);
}
} } }
Val f_502 = J.Get(self, N.fire, ref S[1833]);
if (((J.T(J.Get(self, N.nightOn, ref S[1834])) && (Lib.Hypot((J.Xn(f_502, ref S[1839]) - J.Xn(pos_500, ref S[1840])), (J.Zn(f_502, ref S[1841]) - J.Zn(pos_500, ref S[1842]))) < J.N(J.Add(r_501, (Val)(2d))))) && (J.Yn(pos_500, ref S[1845]) < (J.Yn(f_502, ref S[1846]) + 4.5d)))) { _ = J.M(self, N.roar, ref S[1847]);
return (Val)(true);
}
return J.M(self, N.hitPump, ref S[1848], pos_500, r_501);
}
public static Val Wick_42_waterAt(Val self, Val pos_504, Val r_505) { return J.M(self, N.hitPump, ref S[1849], pos_504, (J.N(r_505) * 0.6d));
}
public static Val Wick_42_solidHit(Val self) { return (Val)(false);
}
public static Val Wick_42_targets(Val self, Val consider_506, Val fire_507) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1850]), N.level, ref S[1851]), (Val)("wick"))) { return default(Val);
}
if (J.T(fire_507)) { { Arr t129 = J.It(J.Get(self, N.homes, ref S[1852])); for (int it129 = 0; it129 < t129.n; it129++) { Val h_508 = t129.a[it129];
{ if (!J.T(J.Get(J.Get(h_508, N.lamp, ref S[1853]), N.lit, ref S[1854]))) { _ = J.C(consider_506, J.Get(h_508, N.top, ref S[1855]), 0.3d);
}
} } }
if ((J.T(J.Get(self, N.nightOn, ref S[1856])) && (J.Gn(self, N.flare, ref S[1858]) <= 0d))) { _ = J.C(consider_506, J.M(J.M(J.M(v_25, N.copy, ref S[1859], J.Get(self, N.fire, ref S[1860])), N.setY, ref S[1861], (J.Yn(J.Get(self, N.fire, ref S[1862]), ref S[1863]) + 1.8d)), N.clone, ref S[1864]), 0.12d);
}
}
return default(Val);
}
public static Val Wick_42_gust(Val self, Val pl_509, Val f_510) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1865]), N.level, ref S[1866]), (Val)("wick"))) { return default(Val);
}
double dx_511 = (J.Xn(J.Get(self, N.hub, ref S[1867]), ref S[1868]) - J.Xn(J.Get(pl_509, N.pos, ref S[1869]), ref S[1870]));
double dz_512 = (J.Zn(J.Get(self, N.hub, ref S[1871]), ref S[1872]) - J.Zn(J.Get(pl_509, N.pos, ref S[1873]), ref S[1874]));
double d_513 = Lib.Hypot(dx_511, dz_512);
if (((d_513 < 24d) && ((((dx_511 * J.Xn(f_510, ref S[1877])) + (dz_512 * J.Zn(f_510, ref S[1878]))) / (J.T(out double t131, d_513) ? t131 : 1d)) > 0.35d))) { _ = J.Set(self, N.spin, ref S[1880], Lib.Min(7d, J.N(J.Add(J.Get(self, N.spin, ref S[1879]), (Val)(3.6d)))));
_ = J.Set(self, N.grindT, ref S[1881], 9d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
}
{ double i_514 = 0d;
for (; (i_514 < J.Len(J.Get(self, N.pump, ref S[1883]))); i_514++) { { Val q_515 = J.At(J.Get(self, N.pump, ref S[1884]), i_514);
double x_516 = (J.Xn(J.Get(q_515, N.p, ref S[1885]), ref S[1886]) - J.Xn(J.Get(pl_509, N.pos, ref S[1887]), ref S[1888]));
double z_517 = (J.Zn(J.Get(q_515, N.p, ref S[1889]), ref S[1890]) - J.Zn(J.Get(pl_509, N.pos, ref S[1891]), ref S[1892]));
double e_518 = Lib.Hypot(x_516, z_517);
if (((J.T(J.Get(q_515, N.on, ref S[1893])) && (e_518 < 8d)) && ((((x_516 * J.Xn(f_510, ref S[1896])) + (z_517 * J.Zn(f_510, ref S[1897]))) / (J.T(out double t133, e_518) ? t133 : 1d)) > 0.7d))) { _ = J.M(self, N.squash, ref S[1898], i_514);
}
} } }
return default(Val);
}
public static Val Wick_42_pound(Val self, Val p_519, Val r_520) { _ = J.M(self, N.smash, ref S[1899], p_519, r_520);
return default(Val);
}
public static Val Wick_42_goals(Val self, Val level_521) { if (!J.Eq(level_521, (Val)("wick"))) { return Val.Null;
}
Val S_522 = J.Get(self, N.S, ref S[1900]);
Val G_523 = J.Get(self, N.G, ref S[1901]);
Val rows_524 = J.A();
Val n_525 = J.M(J.Get(S_522, N.chim, ref S[1902]), N.reduce, ref S[1903], J.F2((_111, a_526, c_527) => J.Add(a_526, c_527)), 0d);
if (!J.T(J.Get(S_522, N.open, ref S[1904]))) { _ = J.M(rows_524, N.push, ref S[1905], J.O(L32, "chim", "Light the chimneys", n_525, 6d));
}
{ Arr t134 = J.It(J.M(J.Get(G_523, N.missions, ref S[1906]), N.rows, ref S[1907], "wick")); for (int it134 = 0; it134 < t134.n; it134++) { Val r_528 = t134.a[it134];
{ if ((J.T(J.Get(S_522, N.open, ref S[1908])) || !J.T(J.M(Lib.Regex("door", ""), N.test, ref S[1909], J.Get(r_528, N.t, ref S[1910]))))) { _ = J.M(rows_524, N.push, ref S[1911], r_528);
}
} } }
if (J.T(J.Get(self, N.cargo, ref S[1912]))) { _ = J.M(rows_524, N.push, ref S[1913], J.O(L32, "flour", "Flour aboard", J.Get(self, N.cargo, ref S[1914]), 3d));
}
return J.O(L33, "Highwick", rows_524);
}
public static Val Wick_42_next(Val self) { Val S_529 = J.Get(self, N.S, ref S[1915]);
Val G_530 = J.Get(self, N.G, ref S[1916]);
if (!J.T(J.Get(S_529, N.open, ref S[1917]))) { Val p_531 = default(Val);
p_531 = J.Get(J.Get(G_530, N.player, ref S[1918]), N.pos, ref S[1919]);
Val h_532 = J.At(J.M(J.M(J.Get(self, N.homes, ref S[1920]), N.filter, ref S[1921], J.F1((_113, q_533) => (Val)(!J.T(J.Get(J.Get(q_533, N.lamp, ref S[1922]), N.lit, ref S[1923]))))), N.sort, ref S[1924], J.F2((_114, a_534, b_535) => (Val)((J.N(J.M(J.Get(a_534, N.p, ref S[1925]), N.distanceTo, ref S[1926], p_531)) - J.N(J.M(J.Get(b_535, N.p, ref S[1927]), N.distanceTo, ref S[1928], p_531)))))), 0d);
return J.O(L34, "Light Highwick's chimneys", (J.NN(out Val t135, h_532) ? J.Get(t135, N.p, ref S[1929]) : default(Val)), "wick");
}
if (J.T(J.Get(self, N.seekAt, ref S[1930]))) { return J.O(L34, "Find Fitch", Val.Null, "wick");
}
if (J.Eq(J.Get(self, N.cargo, ref S[1931]), (Val)(3d))) { return J.O(L34, "Fly the flour to the bakery on the bluff", J.Get(J.At(J.Get(J.Get(self, N.balloon, ref S[1932]), N.moor, ref S[1933]), 3d), N.pos, ref S[1934]), "wick");
}
if (!J.T(J.Get(S_529, N.pig, ref S[1935]))) { return J.O(L34, "Catch Gus's pig", J.Get(J.Get(self, N.pig, ref S[1936]), N.pos, ref S[1937]), "wick");
}
if (!J.T(J.Get(S_529, N.flour, ref S[1938]))) { return J.O(L34, "Fetch flour from the mill", J.Get(J.At(J.Get(J.Get(self, N.balloon, ref S[1939]), N.moor, ref S[1940]), 2d), N.pos, ref S[1941]), "wick");
}
if (!J.T(J.Get(S_529, N.seek, ref S[1942]))) { return J.O(L34, "Find Fitch", J.Get(J.Get(J.Get(self, N.a, ref S[1943]), N.fitch, ref S[1944]), N.pos, ref S[1945]), "wick");
}
if (!J.T(J.Get(S_529, N.derby, ref S[1946]))) { return J.O(L34, "Ride in the derby", J.Get(J.Get(J.Get(self, N.a, ref S[1947]), N.gus, ref S[1948]), N.pos, ref S[1949]), "wick");
}
if (!J.T(J.Get(S_529, N.night, ref S[1950]))) { return J.O(L34, "Ring the bell", J.Get(self, N.bellAt, ref S[1951]), "wick");
}
return Val.Null;
}
public static Val Wick_42_update(Val self, Val dt_536) { Val pl_539 = default(Val);
Val G_537 = J.Get(self, N.G, ref S[1952]);
Val S_538 = J.Get(self, N.S, ref S[1953]);
pl_539 = J.Get(G_537, N.player, ref S[1954]);
bool here_540 = J.Eq(J.Get(G_537, N.level, ref S[1955]), (Val)("wick"));
_ = J.Set(self, N.t, ref S[1957], J.Add(J.Get(self, N.t, ref S[1956]), dt_536));
_ = J.M(J.Get(self, N.balloon, ref S[1958]), N.update, ref S[1959], dt_536);
if ((((((((((!here_540 && !J.T(J.Get(J.Get(self, N.pig, ref S[1960]), N.on, ref S[1961]))) && J.T(J.Get(S_538, N.derby, ref S[1962]))) && J.T(J.M(J.A("main", "home", "mist", "gale", "dusk"), N.includes, ref S[1963], J.Get(G_537, N.level, ref S[1964])))) && J.T(J.Get(pl_539, N.grounded, ref S[1965]))) && !J.T(J.Get(pl_539, N.standingOn, ref S[1966]))) && !J.T(J.Get(G_537, N.cut, ref S[1967]))) && !J.T(J.Get(G_537, N.ferry, ref S[1968]))) && !J.Eq(J.Get(J.Get(self, N.pig, ref S[1969]), N.lv, ref S[1970]), J.Get(G_537, N.level, ref S[1971]))) && (J.Yn(J.Get(pl_539, N.pos, ref S[1974]), ref S[1975]) > (-5d)))) { { double k_544 = 0d;
for (; (k_544 < 8d); k_544++) { { double a_545 = ((J.Gn(pl_539, N.yaw, ref S[1976]) + Math.PI) + (k_544 * 0.8d));
double x_546 = (J.Xn(J.Get(pl_539, N.pos, ref S[1977]), ref S[1978]) + (Lib.Sin(a_545) * 7d));
double z_547 = (J.Zn(J.Get(pl_539, N.pos, ref S[1979]), ref S[1980]) + (Lib.Cos(a_545) * 7d));
double y_548 = M_world.groundAt_143(x_546, z_547, (J.Yn(J.Get(pl_539, N.pos, ref S[1981]), ref S[1982]) + 3d));
if ((y_548 < (J.Yn(J.Get(pl_539, N.pos, ref S[1985]), ref S[1986]) - 3d))) { continue;
}
Val P_549 = J.Get(self, N.pig, ref S[1987]);
_ = J.M(J.Get(P_549, N.pos, ref S[1988]), N.set, ref S[1989], x_546, y_548, z_547);
_ = J.M(J.Get(P_549, N.home, ref S[1990]), N.copy, ref S[1991], J.Get(P_549, N.pos, ref S[1992]));
_ = J.Set(P_549, N.lv, ref S[1994], J.Get(G_537, N.level, ref S[1993]));
_ = J.Set(J.Get(J.Get(J.Get(P_549, N.shape, ref S[1999]), N.g, ref S[2000]), N.userData, ref S[2001]), N.level, ref S[2002], J.Get(G_537, N.level, ref S[1998]));
_ = J.M(J.Get(J.Get(P_549, N.shape, ref S[2003]), N.g, ref S[2004]), N.traverse, ref S[2005], J.F1((_116, o_550) => { _ = J.Delete(J.Get(o_550, N.userData, ref S[2006]), "lvSeen");
return default(Val);
}));
_ = M_levels.placeNew_13(J.Get(J.Get(P_549, N.shape, ref S[2007]), N.g, ref S[2008]));
_ = J.M(P_549, N.hop, ref S[2009], 10d);
_ = J.M(P_549, N.squeal, ref S[2010]);
_ = M_fx.burst_22(J.Get(P_549, N.pos, ref S[2011]), J.O(L22, 26d, 16765120d, 5d, 0.6d, 0.5d));
break;
} } }
}
if (((here_540 && !J.Eq(J.Get(J.Get(self, N.pig, ref S[2012]), N.lv, ref S[2013]), (Val)("wick"))) && !J.T(J.Get(J.Get(self, N.pig, ref S[2014]), N.on, ref S[2015])))) { _ = J.Set(J.Get(self, N.pig, ref S[2017]), N.lv, ref S[2018], "wick");
_ = J.M(J.Get(J.Get(self, N.pig, ref S[2019]), N.pos, ref S[2020]), N.copy, ref S[2021], at_30(J.X(J.Get(M_world.WICK_116, N.sty, ref S[2022]), ref S[2023]), J.Z(J.Get(M_world.WICK_116, N.sty, ref S[2024]), ref S[2025]), default(Val)));
_ = J.M(J.Get(J.Get(self, N.pig, ref S[2026]), N.home, ref S[2027]), N.copy, ref S[2028], J.Get(J.Get(self, N.pig, ref S[2029]), N.pos, ref S[2030]));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.pig, ref S[2035]), N.shape, ref S[2036]), N.g, ref S[2037]), N.userData, ref S[2038]), N.level, ref S[2039], "wick");
_ = M_levels.placeNew_13(J.Get(J.Get(J.Get(self, N.pig, ref S[2040]), N.shape, ref S[2041]), N.g, ref S[2042]));
}
if (((J.T(J.Get(J.Get(self, N.pig, ref S[2043]), N.on, ref S[2044])) && !J.Eq(J.Get(G_537, N.level, ref S[2045]), J.Get(J.Get(self, N.pig, ref S[2046]), N.lv, ref S[2047]))) && !J.T(J.M(J.Get(G_537, N.level, ref S[2048]), N.startsWith, ref S[2049], "road-")))) { _ = J.Set(J.Get(self, N.pig, ref S[2052]), N.lv, ref S[2053], J.Get(G_537, N.level, ref S[2051]));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.pig, ref S[2059]), N.shape, ref S[2060]), N.g, ref S[2061]), N.userData, ref S[2062]), N.level, ref S[2063], J.Get(G_537, N.level, ref S[2058]));
_ = M_levels.placeNew_13(J.Get(J.Get(J.Get(self, N.pig, ref S[2064]), N.shape, ref S[2065]), N.g, ref S[2066]));
}
if (J.Eq(J.Get(J.Get(self, N.pig, ref S[2067]), N.lv, ref S[2068]), J.Get(G_537, N.level, ref S[2069]))) { _ = J.M(J.Get(self, N.pig, ref S[2070]), N.update, ref S[2071], dt_536);
}
if (((((((J.Eq(J.Get(G_537, N.level, ref S[2072]), (Val)("main")) && J.T(J.Get(J.Get(G_537, N.state, ref S[2073]), N.heart, ref S[2074]))) && !J.T(J.Get(S_538, N.met, ref S[2075]))) && (Lib.Hypot((J.Xn(J.Get(J.Get(self, N.balloon, ref S[2086]), N.pos, ref S[2087]), ref S[2088]) - J.Xn(J.Get(pl_539, N.pos, ref S[2089]), ref S[2090])), (J.Zn(J.Get(J.Get(self, N.balloon, ref S[2091]), N.pos, ref S[2092]), ref S[2093]) - J.Zn(J.Get(pl_539, N.pos, ref S[2094]), ref S[2095]))) < 24d)) && !J.T(J.Get(G_537, N.cut, ref S[2096]))) && !J.T(J.Get(G_537, N.celeb, ref S[2097]))) && !J.T(J.M(J.Get(G_537, N.ui, ref S[2098]), N.dialogueActive, ref S[2099])))) { _ = J.M(self, N.once, ref S[2100], "found", "Bram", "That balloon hasn't moved in two years. I think it wants to go home to Highwick.", 6d);
}
if ((!here_540 && !J.Eq(J.Get(G_537, N.level, ref S[2101]), (Val)("road-wick")))) { return default(Val);
}
if ((!J.T(J.Get(S_538, N.met, ref S[2102])) && here_540)) { _ = J.Set(S_538, N.met, ref S[2103], 1d);
_ = J.M(G_537, N.save, ref S[2104]);
}
if ((J.T(J.Get(J.Get(self, N.heart, ref S[2105]), N.awake, ref S[2106])) && (J.N(J.Get(J.Get(self, N.heart, ref S[2109]), N.wave, ref S[2110])) < 128d))) { _ = J.Set(J.Get(self, N.heart, ref S[2114]), N.wave, ref S[2115], Lib.Min(128d, J.N(J.Add(J.Get(J.Get(self, N.heart, ref S[2112]), N.wave, ref S[2113]), (Val)((J.N(dt_536) * 26d))))));
}
if (((J.Gn(self, N.openT, ref S[2117]) > 0d) && (J.Set(self, N.openT, ref S[2121], (J.Gn(self, N.openT, ref S[2120]) - J.N(dt_536))) <= 0d))) { if (((!J.T(J.Get(pl_539, N.grounded, ref S[2122])) || J.T(J.Get(G_537, N.hang, ref S[2123]))) || J.T((J.NN(out Val t142, J.Get(G_537, N.ray, ref S[2124])) ? J.Get(t142, N.riding, ref S[2125]) : default(Val))))) { _ = J.Set(self, N.openT, ref S[2126], 0.1d);
} else { _ = J.M(self, N.open, ref S[2127]);
}
}
if (((J.Gn(self, N.dawnT, ref S[2129]) > 0d) && (J.Set(self, N.dawnT, ref S[2133], (J.Gn(self, N.dawnT, ref S[2132]) - J.N(dt_536))) <= 0d))) { if ((J.T(J.Get(G_537, N.hang, ref S[2134])) || !J.T(J.Get(pl_539, N.grounded, ref S[2135])))) { _ = J.Set(self, N.dawnT, ref S[2136], 0.1d);
} else { _ = J.M(self, N.letter, ref S[2137]);
}
}
bool anyUp_541 = false;
{ Arr t143 = J.It(J.Get(self, N.homes, ref S[2138])); for (int it143 = 0; it143 < t143.n; it143++) { Val h_551 = t143.a[it143];
{ Val L_552 = J.Get(h_551, N.lamp, ref S[2139]);
Val lit_553 = (J.T(out Val t144, J.Get(L_552, N.lit, ref S[2140])) ? (Val)(!J.T(J.Get(h_551, N.dim, ref S[2141]))) : t144);
if (J.T(J.Get(L_552, N.lit, ref S[2142]))) { _ = J.Set(L_552, N.grow, ref S[2144], Lib.Min(1d, J.N(J.Add(J.Get(L_552, N.grow, ref S[2143]), (Val)((J.N(dt_536) * 0.5d))))));
}
_ = J.Set(L_552, N.r, ref S[2146], (J.T(J.Get(h_551, N.dim, ref S[2145])) ? 5d : 19d));
Val k_554 = (J.T(lit_553) ? J.Get(L_552, N.grow, ref S[2147]) : (Val)((J.T(J.Get(h_551, N.dim, ref S[2148])) ? 0.25d : 0d)));
_ = J.M(J.Get(J.Get(h_551, N.glow, ref S[2149]), N.scale, ref S[2150]), N.setScalar, ref S[2151], (0.01d + (J.N(k_554) * (2.6d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2152])) * 11d)), J.Get(h_551, N.i, ref S[2153])))) * 0.4d)))));
_ = J.M(J.Get(J.Get(h_551, N.gl, ref S[2154]), N.scale, ref S[2155]), N.setScalar, ref S[2156], (0.01d + (J.N(k_554) * 5d)));
_ = J.M(J.Get(J.Get(h_551, N.wm, ref S[2157]), N.color, ref S[2158]), N.setRGB, ref S[2159], (0.137d + (J.N(k_554) * 0.7d)), (0.133d + (J.N(k_554) * 0.24d)), (0.17d - (J.N(k_554) * 0.1d)));
if ((J.T(lit_553) && (Lib.Random() < (J.N(dt_536) * 9d)))) { _ = M_fx.spawn_19(J.Get(h_551, N.top, ref S[2160]), J.O(L35, ((Lib.Random() - 0.5d) * 0.8d), (4d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 0.8d)), J.O(L36, ((Lib.Random() < 0.4d) ? 16760944d : 15259848d), 1.8d, 0.7d));
}
double dx_555 = (J.Xn(J.Get(pl_539, N.pos, ref S[2161]), ref S[2162]) - J.Xn(J.Get(h_551, N.top, ref S[2163]), ref S[2164]));
double dz_556 = (J.Zn(J.Get(pl_539, N.pos, ref S[2165]), ref S[2166]) - J.Zn(J.Get(h_551, N.top, ref S[2167]), ref S[2168]));
double up_557 = (J.Yn(J.Get(pl_539, N.pos, ref S[2169]), ref S[2170]) - J.Yn(J.Get(h_551, N.top, ref S[2171]), ref S[2172]));
if (((((((J.T(lit_553) && !J.T(J.Get(G_537, N.hang, ref S[2173]))) && !J.T(J.Get(pl_539, N.grounded, ref S[2174]))) && (((dx_555 * dx_555) + (dz_556 * dz_556)) < 7.8d)) && (up_557 > (-3.5d))) && (up_557 < 11d)) && !J.T(J.Get(pl_539, N.pound, ref S[2175])))) { _ = J.Set(pl_539, N.lift, ref S[2177], Lib.Max(J.N(J.Get(pl_539, N.lift, ref S[2176])), (14d * Lib.Min(1d, ((12d - up_557) / 6d)))));
_ = J.Set(pl_539, N.airDodged, ref S[2178], false);
_ = J.Set(pl_539, N.airDodges, ref S[2179], 0d);
}
if (((!J.T(J.Get(L_552, N.lit, ref S[2180])) && !J.T(J.Get(S_538, N.open, ref S[2181]))) && (Lib.Hypot((J.Xn(J.Get(pl_539, N.pos, ref S[2190]), ref S[2191]) - J.Xn(J.Get(h_551, N.p, ref S[2192]), ref S[2193])), (J.Zn(J.Get(pl_539, N.pos, ref S[2194]), ref S[2195]) - J.Zn(J.Get(h_551, N.p, ref S[2196]), ref S[2197]))) < 9.5d))) { _ = J.M(self, N.once, ref S[2198], ("no" + J.S(J.Get(h_551, N.i, ref S[2199]))), J.Get(h_551, N.who, ref S[2200]), J.Get(h_551, N.no, ref S[2201]), 4.5d);
}
} } }
if (((((!J.T(J.Get(S_538, N.open, ref S[2202])) && here_540) && J.T(J.Get(pl_539, N.grounded, ref S[2203]))) && !J.T(J.Get(J.Get(self, N.said, ref S[2204]), N.come, ref S[2205]))) && (Lib.Hypot((J.Xn(J.Get(pl_539, N.pos, ref S[2214]), ref S[2215]) - J.Xn(J.Get(self, N.fire, ref S[2216]), ref S[2217])), (J.Zn(J.Get(pl_539, N.pos, ref S[2218]), ref S[2219]) - J.Zn(J.Get(self, N.fire, ref S[2220]), ref S[2221]))) < 40d))) { _ = J.Set(J.Get(self, N.said, ref S[2223]), N.come, ref S[2224], 1d);
_ = J.M(J.Get(G_537, N.ui, ref S[2225]), N.objective, ref S[2226], "Six cold chimneys", 7d);
}
Val fl_542 = J.Get(self, N.fireLamp, ref S[2227]);
if (J.T(J.Get(fl_542, N.lit, ref S[2228]))) { _ = J.Set(fl_542, N.grow, ref S[2230], Lib.Min(1d, J.N(J.Add(J.Get(fl_542, N.grow, ref S[2229]), (Val)((J.N(dt_536) * 0.6d))))));
}
_ = J.Set(self, N.flare, ref S[2232], Lib.Max(0d, (J.Gn(self, N.flare, ref S[2231]) - J.N(dt_536))));
_ = J.Set(self, N.roarT, ref S[2234], Lib.Max(0d, ((J.T(out double t146, J.Gn(self, N.roarT, ref S[2233])) ? t146 : 0d) - J.N(dt_536))));
_ = J.Set(self, N.dipT, ref S[2236], Lib.Max(0d, ((J.T(out double t147, J.Gn(self, N.dipT, ref S[2235])) ? t147 : 0d) - J.N(dt_536))));
double fk_543 = (J.T(J.Get(fl_542, N.lit, ref S[2237])) ? ((((0.45d + ((J.Gn(self, N.fuel, ref S[2238]) / 100d) * 0.75d)) + (J.Gn(self, N.roarT, ref S[2239]) * 2.4d)) - (J.Gn(self, N.dipT, ref S[2240]) * 0.5d)) * J.N(J.Get(fl_542, N.grow, ref S[2241]))) : 0d);
_ = J.Set(fl_542, N.r, ref S[2243], (J.T(J.Get(self, N.nightOn, ref S[2242])) ? 1.6d : 26d));
_ = J.M(J.Get(J.Get(self, N.flame, ref S[2244]), N.scale, ref S[2245]), N.set, ref S[2246], (0.01d + ((4.4d * fk_543) * (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2247])) * 13d)) * 0.08d)))), (0.01d + ((6.4d * fk_543) * (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2248])) * 9d)) * 0.1d)))), 1d);
_ = J.M(J.Get(J.Get(self, N.halo, ref S[2249]), N.scale, ref S[2250]), N.setScalar, ref S[2251], (0.01d + (20d * fk_543)));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[2256]), N.position, ref S[2257]), N.y, ref S[2258], ((J.Yn(J.Get(self, N.fire, ref S[2254]), ref S[2255]) + 1.2d) + (1.7d * fk_543)));
if ((J.T(J.Get(fl_542, N.lit, ref S[2259])) && (Lib.Random() < ((J.N(dt_536) * 40d) * fk_543)))) { _ = M_fx.spawn_19(J.M(J.M(v_25, N.copy, ref S[2260], J.Get(self, N.fire, ref S[2261])), N.add, ref S[2262], J.M(v2_26, N.set, ref S[2263], ((Lib.Random() - 0.5d) * 2d), 1.5d, ((Lib.Random() - 0.5d) * 2d))), J.O(L35, (Lib.Random() - 0.5d), (4d + (Lib.Random() * 5d)), (Lib.Random() - 0.5d)), J.O(L36, ((Lib.Random() < 0.5d) ? 16753212d : 16769162d), 1.3d, 0.5d));
}
_ = J.Set(self, N.ringT, ref S[2265], Lib.Max(0d, (J.N(J.Get(self, N.ringT, ref S[2264])) - J.N(dt_536))));
_ = J.Set(J.Get(J.Get(self, N.bell, ref S[2270]), N.rotation, ref S[2271]), N.z, ref S[2272], ((Lib.Sin((J.N(J.Get(self, N.t, ref S[2268])) * 6d)) * J.N(J.Get(self, N.ringT, ref S[2269]))) * 0.22d));
if (((J.N(J.Get(self, N.ringT, ref S[2274])) > 0d) && (Math.Floor((J.N(J.Get(self, N.ringT, ref S[2275])) / 0.8d)) != Math.Floor((J.N(J.Add(J.Get(self, N.ringT, ref S[2276]), dt_536)) / 0.8d))))) { _ = M_audio.sfx_20((Val)("gong"), 0.6d);
}
_ = J.M(J.Get(J.Get(self, N.ovenGlow, ref S[2277]), N.scale, ref S[2278]), N.setScalar, ref S[2279], (J.T(J.Get(S_538, N.flour, ref S[2280])) ? (3.2d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[2281])) * 9d)) * 0.3d)) : 0.01d));
if (J.T(J.Get(J.Get(self, N.oven, ref S[2282]), N.lit, ref S[2283]))) { _ = J.Set(J.Get(self, N.oven, ref S[2287]), N.grow, ref S[2288], Lib.Min(1d, J.N(J.Add(J.Get(J.Get(self, N.oven, ref S[2285]), N.grow, ref S[2286]), (Val)((J.N(dt_536) * 0.4d))))));
if ((Lib.Random() < (J.N(dt_536) * 8d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.oven, ref S[2289]), N.pos, ref S[2290]), J.O(L35, 0.4d, 3d, 0d), J.O(L36, 16051424d, 2.4d, 1d));
}
}
_ = J.Set(self, N.spin, ref S[2293], Lib.Max((J.T(J.Get(self, N.nightOn, ref S[2291])) ? 0d : 0.12d), (J.N(J.Get(self, N.spin, ref S[2292])) - (J.N(dt_536) * 0.6d))));
_ = J.Set(J.Tmp(out Val t151, J.Get(J.Get(self, N.sails, ref S[2294]), N.rotation, ref S[2295])), N.z, ref S[2298], (J.Zn(t151, ref S[2296]) - ((J.N(J.Get(self, N.spin, ref S[2297])) * J.N(dt_536)) * 0.6d)));
_ = J.M(self, N.grind, ref S[2299], dt_536);
_ = J.M(self, N.carry, ref S[2300], dt_536);
{ Arr t152 = J.Walk(J.Get(self, N.a, ref S[2301])); for (int it152 = 0; it152 < t152.n; it152++) { string id_558 = J.S(t152.a[it152]);
{ Val a_559 = J.GetK(J.Get(self, N.a, ref S[2302]), id_558);
if ((J.T(J.Get(J.Get(a_559, N.model, ref S[2303]), N.visible, ref S[2304])) && (Lib.Hypot((J.Xn(J.Get(a_559, N.pos, ref S[2313]), ref S[2314]) - J.Xn(J.Get(pl_539, N.pos, ref S[2315]), ref S[2316])), (J.Zn(J.Get(a_559, N.pos, ref S[2317]), ref S[2318]) - J.Zn(J.Get(pl_539, N.pos, ref S[2319]), ref S[2320]))) < 90d))) { _ = J.M(a_559, N.update, ref S[2321], dt_536, G_537);
}
} } }
if ((J.T(J.Get(self, N.seekAt, ref S[2322])) && (J.N(J.Set(J.Tmp(out Val t154, J.Get(self, N.seekAt, ref S[2326])), N.t, ref S[2328], J.Add(J.Get(t154, N.t, ref S[2327]), dt_536))) > 7d))) { _ = J.Set(J.Get(self, N.seekAt, ref S[2330]), N.t, ref S[2331], 0d);
if ((J.N(J.M(J.Get(pl_539, N.pos, ref S[2337]), N.distanceTo, ref S[2338], J.Get(J.Get(J.Get(self, N.a, ref S[2339]), N.fitch, ref S[2340]), N.pos, ref S[2341]))) < 26d)) { _ = J.M(self, N.call, ref S[2342], "fitch", J.Get(J.Get(self, N.seekAt, ref S[2343]), N.line, ref S[2344]), 4d);
}
}
if (J.T(J.Get(self, N.race, ref S[2345]))) { _ = J.M(self, N.raceStep, ref S[2346], dt_536);
}
if (J.T(J.Get(self, N.nightOn, ref S[2347]))) { _ = J.M(self, N.nightStep, ref S[2348], dt_536);
}
{ Arr t156 = J.It(J.Get(self, N.car, ref S[2349])); for (int it156 = 0; it156 < t156.n; it156++) { Val c_560 = t156.a[it156];
{ _ = J.Set(c_560, N.t, ref S[2351], Lib.Max(0d, (J.N(J.Get(c_560, N.t, ref S[2350])) - J.N(dt_536))));
_ = J.Set(J.Get(c_560, N.m, ref S[2356]), N.visible, ref S[2357], (!!J.T(J.Get(S_538, N.pig, ref S[2353])) && (J.N(J.Get(c_560, N.t, ref S[2355])) <= 0d)));
_ = J.Set(J.Tmp(out Val t159, J.Get(J.Get(c_560, N.m, ref S[2358]), N.rotation, ref S[2359])), N.y, ref S[2361], (J.Yn(t159, ref S[2360]) + (J.N(dt_536) * 2.4d)));
_ = J.Set(J.Get(J.Get(c_560, N.m, ref S[2369]), N.position, ref S[2370]), N.y, ref S[2371], ((J.Yn(J.Get(c_560, N.p, ref S[2364]), ref S[2365]) + 1.5d) + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[2366])) * 3d) + J.Xn(J.Get(c_560, N.p, ref S[2367]), ref S[2368]))) * 0.15d)));
if ((((J.T(J.Get(J.Get(c_560, N.m, ref S[2372]), N.visible, ref S[2373])) && J.T(J.Get(J.Get(self, N.pig, ref S[2374]), N.on, ref S[2375]))) && J.Eq(J.Get(J.Get(self, N.pig, ref S[2376]), N.state, ref S[2377]), (Val)("tame"))) && (Lib.Hypot((J.Xn(J.Get(J.Get(self, N.pig, ref S[2388]), N.pos, ref S[2389]), ref S[2390]) - J.Xn(J.Get(c_560, N.p, ref S[2391]), ref S[2392])), (J.Zn(J.Get(J.Get(self, N.pig, ref S[2393]), N.pos, ref S[2394]), ref S[2395]) - J.Zn(J.Get(c_560, N.p, ref S[2396]), ref S[2397]))) < 2.3d))) { _ = J.Set(c_560, N.t, ref S[2398], 7d);
_ = J.Set(J.Get(self, N.pig, ref S[2400]), N.boost, ref S[2401], 1.7d);
_ = J.Set(J.Get(self, N.pig, ref S[2405]), N.sp, ref S[2406], Lib.Max(J.N(J.Get(J.Get(self, N.pig, ref S[2403]), N.sp, ref S[2404])), 22d));
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(c_560, N.m, ref S[2407]), N.position, ref S[2408]), J.O(L22, 22d, 16751162d, 6d, 0.5d, 0.4d));
}
} } }
{ Arr t163 = J.It(J.Get(self, N.tur, ref S[2409])); for (int it163 = 0; it163 < t163.n; it163++) { Val q_561 = t163.a[it163];
{ _ = J.Set(q_561, N.t, ref S[2411], J.Add(J.Get(q_561, N.t, ref S[2410]), (Val)((J.N(dt_536) / 0.45d))));
_ = J.M(v_25, N.set, ref S[2412], J.X(J.Get(J.Get(q_561, N.foe, ref S[2413]), N.pos, ref S[2414]), ref S[2415]), (J.Yn(J.Get(J.Get(q_561, N.foe, ref S[2416]), N.pos, ref S[2417]), ref S[2418]) + 0.9d), J.Z(J.Get(J.Get(q_561, N.foe, ref S[2419]), N.pos, ref S[2420]), ref S[2421]));
_ = J.M(J.Get(J.Get(q_561, N.m, ref S[2422]), N.position, ref S[2423]), N.lerpVectors, ref S[2424], J.Get(q_561, N.a, ref S[2425]), v_25, Lib.Min(1d, J.N(J.Get(q_561, N.t, ref S[2426]))));
_ = J.Set(J.Tmp(out Val t164, J.Get(J.Get(q_561, N.m, ref S[2427]), N.position, ref S[2428])), N.y, ref S[2431], (J.Yn(t164, ref S[2429]) + (Lib.Sin((Lib.Min(1d, J.N(J.Get(q_561, N.t, ref S[2430]))) * Math.PI)) * 1.4d)));
_ = J.Set(J.Tmp(out Val t165, J.Get(J.Get(q_561, N.m, ref S[2432]), N.rotation, ref S[2433])), N.x, ref S[2435], (J.Xn(t165, ref S[2434]) + (J.N(dt_536) * 14d)));
if ((J.N(J.Get(q_561, N.t, ref S[2437])) >= 1d)) { _ = J.Set(q_561, N.gone, ref S[2438], true);
_ = J.M(J.Get(self, N.props, ref S[2439]), N.remove, ref S[2440], J.Get(q_561, N.m, ref S[2441]));
_ = J.M(J.Get(J.Get(q_561, N.m, ref S[2442]), N.geometry, ref S[2443]), N.dispose, ref S[2444]);
if ((!J.T(J.Get(J.Get(q_561, N.foe, ref S[2445]), N.dead, ref S[2446])) && !J.T(J.Get(J.Get(q_561, N.foe, ref S[2447]), N.air, ref S[2448])))) { _ = J.M(J.Get(q_561, N.foe, ref S[2449]), N.damage, ref S[2450], 1d, J.Get(q_561, N.a, ref S[2451]), G_537, 4d);
_ = M_fx.burst_22(v_25, J.O(L22, 8d, 16050416d, 4d, 0.4d, 0.3d));
}
}
} } }
if (J.T(J.M(J.Get(self, N.tur, ref S[2452]), N.some, ref S[2453], J.F1((_117, q_562) => J.Get(q_562, N.gone, ref S[2454]))))) { _ = J.Set(self, N.tur, ref S[2458], J.M(J.Get(self, N.tur, ref S[2455]), N.filter, ref S[2456], J.F1((_118, q_563) => (Val)(!J.T(J.Get(q_563, N.gone, ref S[2457]))))));
}
_ = J.M(J.Get(self, N.pump, ref S[2459]), N.forEach, ref S[2460], J.F2((_119, q_564, i_565) => { if (((!J.T(J.Get(q_564, N.on, ref S[2461])) && (J.N(J.Set(q_564, N.t, ref S[2465], J.Add(J.Get(q_564, N.t, ref S[2464]), dt_536))) > 60d)) && (Lib.Hypot((J.Xn(J.Get(q_564, N.p, ref S[2474]), ref S[2475]) - J.Xn(J.Get(pl_539, N.pos, ref S[2476]), ref S[2477])), (J.Zn(J.Get(q_564, N.p, ref S[2478]), ref S[2479]) - J.Zn(J.Get(pl_539, N.pos, ref S[2480]), ref S[2481]))) > 40d))) { _ = J.Set(q_564, N.on, ref S[2482], true);
_ = J.M(self, N.drawPump, ref S[2483], i_565);
}
return default(Val);
}));
if (J.T(J.Get(self, N.fest, ref S[2484]))) { _ = J.M(J.Get(self, N.fest, ref S[2485]), N.forEach, ref S[2486], J.F2((_120, g_566, i_567) => { _ = J.Set(J.Get(g_566, N.material, ref S[2489]), N.opacity, ref S[2490], (0.8d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[2488])) * 2d)), i_567))) * 0.18d)));
return default(Val);
}));
}
return default(Val);
}
public static Val rng_28(double s_45) => J.F0((_122) => (Val)(((s_45 = ((s_45 * 16807d) % 2147483647d)) / 2147483647d)));
public static Val box_29(double w_46, double h_47, double d_48) { Val g_49 = (Val)new Three.BoxGeometry(2d, 2d, 2d, 3d, 3d, 3d);
Val P_50 = J.Get(J.Get(g_49, N.attributes, ref S[2491]), N.position, ref S[2492]);
Val N_51 = J.Get(J.Get(g_49, N.attributes, ref S[2493]), N.normal, ref S[2494]);
Val H_52 = J.A((w_46 / 2d), (h_47 / 2d), (d_48 / 2d));
double c_53 = (Lib.Min(Lib.Min(w_46, h_47), d_48) * 0.18d);
Val q_54 = (Val)new Three.Vector3();
Val i3_55 = J.A(0d, 0d, 0d);
{ double i_56 = 0d;
for (; (i_56 < J.N(J.Get(P_50, N.count, ref S[2496]))); i_56++) { { _ = J.M(q_54, N.fromBufferAttribute, ref S[2497], P_50, i_56);
Val u_57 = J.A(J.X(q_54, ref S[2498]), J.Y(q_54, ref S[2499]), J.Z(q_54, ref S[2500]));
{ double k_58 = 0d;
for (; (k_58 < 3d); k_58++) { { _ = J.SetK(i3_55, k_58, (Lib.Sign(J.N(J.At(u_57, k_58))) * (J.N(J.At(H_52, k_58)) - c_53)));
} } }
_ = J.M(J.MN(q_54, N.set, ref S[2502], J.A0().AddAll(J.M(u_57, N.map, ref S[2501], J.F1((_124, e_59) => (Val)(((Math.Abs(J.N(e_59)) > 0.9d) ? Lib.Sign(J.N(e_59)) : 0d)))))), N.normalize, ref S[2503]);
_ = J.M(N_51, N.setXYZ, ref S[2504], i_56, J.X(q_54, ref S[2505]), J.Y(q_54, ref S[2506]), J.Z(q_54, ref S[2507]));
_ = J.M(P_50, N.setXYZ, ref S[2508], i_56, J.Add(J.At(i3_55, 0d), (Val)((J.Xn(q_54, ref S[2509]) * c_53))), J.Add(J.At(i3_55, 1d), (Val)((J.Yn(q_54, ref S[2510]) * c_53))), J.Add(J.At(i3_55, 2d), (Val)((J.Zn(q_54, ref S[2511]) * c_53))));
} } }
return g_49;
}
public static Val at_30(Val x_60, Val z_61, Val p125_2) { Val up_62 = J.Def(p125_2) ? p125_2 : (Val)(0d);
Val X_63 = J.Add(J.X(M_world.WICK_116, ref S[2512]), x_60);
Val Z_64 = J.Add(J.Z(M_world.WICK_116, ref S[2513]), z_61);
return (Val)new Three.Vector3(X_63, J.Add((Val)(M_world.groundAt_143(J.N(X_63), J.N(Z_64), 90d)), up_62), Z_64);
}
public static Val P0_43(Val G_568) { double x_569 = ((-4d) * 1.6d);
double z_570 = ((-118.24d) - (40d * 1.6d));
return (Val)new Three.Vector3(x_569, M_world.groundAt_143(x_569, z_570, 60d), z_570);
}
public static Val sackShape_44(double k_571) { Val s_572 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(s_572, N.add, ref S[2514], M_beasts.egg_8((0.42d * k_571), (0.5d * k_571), (0.36d * k_571), J.F2((_128, q_573, u_574) => { if ((J.Yn(u_574, ref S[2516]) > 0.55d)) { double t_575 = (1d - ((J.Yn(u_574, ref S[2517]) - 0.55d) * 1.5d));
_ = J.Set(q_573, N.x, ref S[2519], (J.Xn(q_573, ref S[2518]) * t_575));
_ = J.Set(q_573, N.z, ref S[2521], (J.Zn(q_573, ref S[2520]) * t_575));
_ = J.Set(q_573, N.y, ref S[2524], (J.Yn(q_573, ref S[2522]) + (((J.Yn(u_574, ref S[2523]) - 0.55d) * 0.35d) * k_571)));
}
return default(Val);
}), 20d, default(Val)), 14996656d);
_ = J.M(s_572, N.add, ref S[2525], (Val)new Three.TorusGeometry((0.14d * k_571), (0.035d * k_571), 6d, 14d), 9069632d, J.A(0d, (0.52d * k_571), 0d), J.A((Math.PI / 2d), 0d, 0d));
return s_572;
}
}
}
