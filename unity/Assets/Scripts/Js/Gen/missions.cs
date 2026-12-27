// Written by unity/tools/translate from src/missions.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_missions {
static readonly Site[] S = new Site[1173];
static readonly Lit L0 = new Lit(N.main, N.mist, N.gale, N.dusk, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.bub, N.tee, N.sway, N.gliss, N.mum, N.span, N.slip, N.lode, N.trun, N.wool, N.weir, N.tind, N.year, N.ring, N.roll, N.cap, N.echo, N.prism, N.storm, N.dune, N.moon, N.bloom, N.tide);
static readonly Lit L1 = new Lit(N.tokens, N.chief, N.stones, N.tok, N.col, N.flag, N.sky);
static readonly Lit L2 = new Lit(N.tokens, N.chief, N.stones, N.tok, N.col, N.flag);
static readonly Lit L3 = new Lit(N.tokens, N.chief, N.stones, N.tok, N.col, N.flag, N.thief, N.sky);
static readonly Lit L4 = new Lit(N.color, N.transparent, N.opacity, N.side, N.depthWrite);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L7 = new Lit(N.color);
static readonly Lit L8 = new Lit(N.p, N.o, N.got);
static readonly Lit L9 = new Lit(N.p, N.o, N.broken);
static readonly Lit L10 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite);
static readonly Lit L11 = new Lit(N.on, N.i, N.t, N.rings);
static readonly Lit L12 = new Lit(N.length);
static readonly Lit L13 = new Lit(N.p, N.o);
static readonly Lit L14 = new Lit(N.color, N.side);
static readonly Lit L15 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L16 = new Lit(N.id, N.isle, N.k, N.o, N.p, N.shown, N.name);
static readonly Lit L17 = new Lit(N.k, N.name, N.open);
static readonly Lit L18 = new Lit(N.t, N.n, N.of);
public static Val MISSIONS_13;
public static Val ISLES_14;
public static Val v3_15;
public static double CHIEF_HP_16;
public static double CHIEF_ROUND_17;
public static double RING_V_18;
public static double RING_R_19;
public static readonly Cls Chief_20 = new Cls("Chief");
public static readonly Cls Thief_21 = new Cls("Thief");
public static readonly Cls Missions_22 = new Cls("Missions");
static Arr kept183;
static Arr kept184;
static Arr kept185;
static Arr kept186;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; MISSIONS_13 = default(Val); ISLES_14 = default(Val); v3_15 = default(Val); CHIEF_HP_16 = default(double); CHIEF_ROUND_17 = default(double); RING_V_18 = default(double); RING_R_19 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_entities.Init();
M_fx.Init();
M_audio.Init();
M_levels.Init();
M_voyage.Init();
Main();
}
static Val Main() { Val self = default(Val);
MISSIONS_13 = J.O(L0, J.O(L1, "Eight embers in high places", "The Ash Chief by the old mill", "Stamp on the humming stones", "ember", 16747066d, "heart", "Ride Loft through the ember rings"), J.O(L1, "Eight pearls along the water", "The Mire Chief in the reeds", "Three stones sunk in the mud", "pearl", 15267071d, "heart2", "Ride Loft through the mist rings"), J.O(L1, "Eight feathers on the wind", "The Cliff Chief keeps watch", "Stones the wind cannot move", "feather", 12578815d, "heart4", "Ride Loft round the windy crown"), J.O(L1, "Eight stars fallen on the moor", "The Dusk Chief in the deep dark", "Wake the sleeping stones", "star", 16773280d, "heart5", "Ride Loft under the stars"), J.O(L1, "Eight glass drops in the ash", "The Slag Chief on the black ridge", "Crack the cooling stones", "glass", 16738874d, "heart6", "Ride Loft over the lava"), J.O(L2, "Eight sparks over the spouts", "The Spout Chief among the fountains", "Stones between the fountains", "ember", 16756800d, "heart7"), J.O(L2, "Eight cinders adrift", "The Drift Chief on the far shore", "Stones on the pumice shore", "glass", 16765088d, "heart8"), J.O(L2, "Eight coals in the hollow", "The Hollow Chief under the nests", "Stones the cinderlings guard", "ember", 16730656d, "heart9"), J.O(L1, "Eight frost flowers", "The Frost Chief in the snow", "Stones frozen in the drifts", "flake", 13627647d, "heart10", "Ride Loft through the aurora"), J.O(L1, "Eight brass cogs", "The Gear Chief in the works", "Stones that keep time", "cog", 14725200d, "heart11", "Ride Loft round the towers"), J.O(L1, "Eight pearls in the shallows", "The Bubble Chief on the sand bar", "Stones under the coral", "star", 10152191d, "heart20", "Ride Loft over the bubbles"), J.O(L1, "Eight brass weights in the meadow", "The Teeter Chief by the windmill", "Stones under the hay", "star", 15253600d, "heart21", "Ride Loft over the scales"), J.O(L1, "Eight acorns in the canopy", "The Bough Chief among the roots", "Stones the roots have swallowed", "star", 8046698d, "heart31", "Ride Loft between the great trees"), J.O(L1, "Eight frost stars on the mere", "The Floe Chief by the needle", "Stones under the snow", "star", 12575990d, "heart34", "Ride Loft round the needle"), J.O(L1, "Eight bronze masks on the green", "The Green Chief by the maypoles", "Stones under the clover", "star", 15253600d, "heart33", "Ride Loft round the maypoles"), J.O(L1, "Eight brass pulleys on the moor", "The Crag Chief by the towers", "Stones the heather has swallowed", "star", 14205066d, "heart32", "Ride Loft between the towers"), J.O(L1, "Eight clay beads in the dale", "The Kiln Chief by the pits", "Stones the clay has swallowed", "star", 13662282d, "heart30", "Ride Loft round the chimneys"), J.O(L1, "Eight iron rivets on the moor", "The Rust Chief among the stones", "Stones the heather hides", "star", 8035032d, "heart29", "Ride Loft round the standing stones"), J.O(L1, "Eight brass tickets along the lines", "The Yard Chief among the sidings", "Stones in the ballast", "star", 13666896d, "heart28", "Ride Loft along the trestle"), J.O(L1, "Eight bells on the downs", "The Bell Chief by the walls", "Stones among the heather", "star", 15785120d, "heart27", "Ride Loft over the folds"), J.O(L1, "Eight drops in the high places", "The Sluice Chief on the terraces", "Stones in the stream beds", "star", 5943528d, "heart26", "Ride Loft down the falls"), J.O(L1, "Eight embers in the high places", "The Smoulder Chief in the stubble", "Stones under the ash", "star", 16742960d, "heart25", "Ride Loft over the burning heath"), J.O(L1, "Eight acorns from the tall places", "The Bramble Chief in the old wood", "Stones under the leaves", "star", 14721088d, "heart24", "Ride Loft through the four seasons"), J.O(L1, "Eight moonstones on the moor", "The Ring Chief by the standing stones", "Stones among the heather", "star", 12101887d, "heart23", "Ride Loft over the rings"), J.O(L1, "Eight bronze discs on the heath", "The Tumble Chief on the summit", "Stones in the heather", "star", 14196848d, "heart22", "Ride Loft round the hill"), J.O(L1, "Eight spore pearls", "The Cap Chief under the gills", "Stones grown over with moss", "star", 14196991d, "heart19", "Ride Loft over the caps"), J.O(L1, "Eight echoes of a lost song", "The Echo Chief in the mist", "Stones that hum back", "star", 10154200d, "heart18", "Ride Loft through the valley"), J.O(L1, "Eight shards of coloured glass", "The Prism Chief among the crystals", "Stones the crystals sing to", "star", 14731519d, "heart17", "Ride Loft round the crystals"), J.O(L1, "Eight sparks in the wind", "The Gale Chief on the moor", "Stones that hum before thunder", "star", 12572927d, "heart16", "Ride Loft through the storm"), J.O(L1, "Eight scarabs in the dunes", "The Sand Chief in the sinks", "Stones under the sand", "star", 16760928d, "heart15", "Ride Loft along the dunes"), J.O(L2, "Eight moonstones in the dust", "The Hollow Chief in the crater", "Stones that float", "star", 13162751d, "heart14"), J.O(L1, "Eight seeds in the canopy", "The Thorn Chief in the ferns", "Stones under the roots", "flake", 10157930d, "heart13", "Ride Loft over the canopy"), J.O(L3, "Eight shells above the tide line", "The Brine Chief on the beach", "Stones the sea buried", "pearl", 16763096d, "heart12", "Catch Nab, the gull thief", "Ride Loft over the breakers"));
ISLES_14 = Lib.Object_keys(MISSIONS_13);
v3_15 = (Val)new Three.Vector3();
CHIEF_HP_16 = 12d;
CHIEF_ROUND_17 = 4d;
RING_V_18 = 9.5d;
RING_R_19 = 12d;
Chief_20.Setup((Val)M_entities.Gloomling_69);
Chief_20.ctor = (Fn)J.F4(Chief_20_ctor).o;
Chief_20.Getter(N.round, J.F0(Chief_20_get_round));
Chief_20.Method(N.damage, J.F5(Chief_20_damage));
Chief_20.Method(N.freeze, J.F0(Chief_20_freeze));
Chief_20.Method(N.rise, J.F1(Chief_20_rise));
Chief_20.Method(N.landed, J.F0(Chief_20_landed));
Chief_20.Method(N.tumble, J.F2(Chief_20_tumble));
Chief_20.Method(N.again, J.F0(Chief_20_again));
Chief_20.Method(N.fight, J.F2(Chief_20_fight));
Chief_20.Method(N.update, J.F2(Chief_20_update));
Thief_21.Setup(default(Val));
Thief_21.ctor = (Fn)J.F2(Thief_21_ctor).o;
Thief_21.Method(N.hop, J.F0(Thief_21_hop));
Thief_21.Method(N.gust, J.F2(Thief_21_gust));
Thief_21.Method(N.update, J.F1(Thief_21_update));
Missions_22.Setup(default(Val));
Missions_22.ctor = (Fn)J.F1(Missions_22_ctor).o;
Missions_22.Method(N.token, J.F2(Missions_22_token));
Missions_22.Method(N.stone, J.F2(Missions_22_stone));
Missions_22.Method(N.shard, J.F2(Missions_22_shard));
Missions_22.Method(N.showShard, J.F3(Missions_22_showShard));
Missions_22.Method(N.extra, J.F4(Missions_22_extra));
Missions_22.Method(N.kinds, J.F1(Missions_22_kinds));
Missions_22.Method(N.gust, J.F2(Missions_22_gust));
Missions_22.Method(N.count, J.F0(Missions_22_count));
Missions_22.Method(N.total, J.F0(Missions_22_total));
Missions_22.Method(N.open, J.F1(Missions_22_open));
Missions_22.Method(N.done, J.F2(Missions_22_done));
Missions_22.Method(N.restore, J.F0(Missions_22_restore));
Missions_22.Method(N.win, J.F3(Missions_22_win));
Missions_22.Method(N.rows, J.F1(Missions_22_rows));
Missions_22.Getter(N.active, J.F0(Missions_22_get_active));
Missions_22.Method(N.pound, J.F2(Missions_22_pound));
Missions_22.Method(N.updateSky, J.F2(Missions_22_updateSky));
Missions_22.Method(N.breakStone, J.F2(Missions_22_breakStone));
Missions_22.Method(N.update, J.F1(Missions_22_update));
return default(Val);
}
public static Val Chief_20_ctor(Val self, Val pos_23, Val scene_24, Val isle_25, Val name_26) { _ = M_entities.Gloomling_69_ctor(self, pos_23, scene_24, isle_25);
_ = J.Set(self, N.name, ref S[0], name_26);
_ = J.Set(self, N.hp, ref S[2], J.Set(self, N.maxHp, ref S[1], CHIEF_HP_16));
_ = J.Set(self, N.reach, ref S[3], 2.6d);
_ = J.Set(self, N.girth, ref S[4], 1.3d);
_ = J.Set(self, N.rush, ref S[5], 18d);
_ = J.Set(self, N.reward, ref S[6], 20d);
_ = J.Set(self, N.fearless, ref S[9], J.Set(self, N.fighter, ref S[8], J.Set(self, N.chief, ref S[7], true)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[10]), N.scale, ref S[11]), N.setScalar, ref S[12], 2.1d);
_ = J.Set(self, N.flipped, ref S[13], 0d);
_ = J.Set(self, N.thrown, ref S[14], false);
_ = J.Set(self, N.took, ref S[15], 0d);
_ = J.Set(self, N.left, ref S[16], 0d);
_ = J.Set(self, N.throwCd, ref S[17], 0d);
_ = J.Set(self, N.helpers, ref S[18], J.A());
_ = J.Set(self, N.ring, ref S[19], (Val)new Three.Mesh((Val)new Three.RingGeometry(0.86d, 1d, 56d), (Val)new Three.MeshBasicMaterial(J.O(L4, 16756832d, true, 0.8d, Three.DoubleSide, false))));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[22]), N.rotation, ref S[23]), N.x, ref S[24], ((-Math.PI) / 2d));
_ = J.Set(J.Get(self, N.ring, ref S[26]), N.visible, ref S[27], false);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[33]), N.userData, ref S[34]), N.level, ref S[35], J.Get(J.Get(J.Get(self, N.obj, ref S[30]), N.userData, ref S[31]), N.level, ref S[32]));
_ = J.M(scene_24, N.add, ref S[36], J.Get(self, N.ring, ref S[37]));
_ = M_levels.placeNew_13(J.Get(self, N.ring, ref S[38]));
_ = J.Set(self, N.ringR, ref S[39], 0d);
return default(Val);
}
public static Val Chief_20_get_round(Val self) { return (Val)(Lib.Min(2d, Math.Floor(((J.Gn(self, N.maxHp, ref S[40]) - J.Gn(self, N.hp, ref S[41])) / CHIEF_ROUND_17))));
}
public static Val Chief_20_damage(Val self, Val n_27, Val from_28, Val G_29, Val knock_30, Val heavy_31) { if ((J.T(J.Get(self, N.dead, ref S[42])) || !J.T(J.Get(self, N.awake, ref S[43])))) { return (Val)(false);
}
bool open_32 = (J.Eq(J.Get(self, N.mode, ref S[44]), (Val)("down")) && (J.N(J.Get(self, N.open, ref S[46])) > 0d));
if (!open_32) { Val thrown_33 = (J.T(out Val t4, J.Get(self, N.thrown, ref S[47])) ? t4 : heavy_31);
_ = J.Set(self, N.thrown, ref S[48], false);
if (((J.T(thrown_33) && (J.Gn(self, N.throwCd, ref S[50]) <= 0d)) && !J.Eq(J.Get(self, N.mode, ref S[51]), (Val)("lunge")))) { _ = J.Set(self, N.throwCd, ref S[52], 9d);
_ = J.Set(self, N.left, ref S[53], 0d);
_ = J.M(self, N.tumble, ref S[54], G_29, false);
return (Val)(true);
}
_ = J.Set(self, N.hitT, ref S[55], 0.12d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = M_fx.burst_22(J.M(v3_15, N.set, ref S[56], J.X(J.Get(self, N.pos, ref S[57]), ref S[58]), (J.Yn(J.Get(self, N.pos, ref S[59]), ref S[60]) + 2d), J.Z(J.Get(self, N.pos, ref S[61]), ref S[62])), J.O(L5, 8d, 14673663d, 5d, 0.3d, 0.3d));
_ = J.M(G_29, N.hintOnce, ref S[63], "chief-hide", "Its hide turns your blows. Dodge its charge as it arrives, or let it run into something hard, and it lands on its back.", 9d);
return (Val)(false);
}
_ = (n_27 = (Val)(Lib.Min(Lib.Min(J.N(J.Add(n_27, (Val)(((J.Gn(self, N.soak, ref S[65]) > 0d) ? 1d : 0d)))), (CHIEF_ROUND_17 - J.N(J.Get(self, N.took, ref S[66])))), J.Gn(self, N.hp, ref S[67]))));
_ = J.Set(self, N.thrown, ref S[68], false);
if ((J.N(n_27) <= 0d)) { return (Val)(false);
}
_ = J.Set(self, N.took, ref S[70], J.Add(J.Get(self, N.took, ref S[69]), n_27));
_ = J.Set(self, N.hp, ref S[72], (J.Gn(self, N.hp, ref S[71]) - J.N(n_27)));
_ = J.Set(self, N.hitT, ref S[73], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = J.M(G_29, N.hitStop, ref S[74], ((J.Gn(self, N.hp, ref S[76]) <= 0d) ? 0.14d : 0.06d));
_ = J.M(G_29, N.shake, ref S[77], 0.25d);
_ = M_fx.burst_22(J.M(v3_15, N.set, ref S[78], J.X(J.Get(self, N.pos, ref S[79]), ref S[80]), (J.Yn(J.Get(self, N.pos, ref S[81]), ref S[82]) + 1.4d), J.Z(J.Get(self, N.pos, ref S[83]), ref S[84])), J.O(L5, 14d, 12165887d, 5d, 0.5d, 0.5d));
if ((J.Gn(self, N.hp, ref S[86]) <= 0d)) { _ = J.M(self, N.die, ref S[87], G_29, true);
} else if ((J.N(J.Get(self, N.took, ref S[89])) >= CHIEF_ROUND_17)) { _ = J.M(self, N.rise, ref S[90], G_29);
}

return (Val)(true);
}
public static Val Chief_20_freeze(Val self) { _ = J.Set(self, N.soak, ref S[91], 0d);
_ = J.Set(self, N.stun, ref S[93], Lib.Max(J.Gn(self, N.stun, ref S[92]), 0.8d));
_ = M_audio.sfx_20((Val)("ice"), 1d);
return default(Val);
}
public static Val Chief_20_rise(Val self, Val G_34) { _ = J.Set(self, N.open, ref S[94], 0d);
_ = J.Set(self, N.mode, ref S[95], "stalk");
_ = J.Set(self, N.atkCd, ref S[96], 1.6d);
_ = J.Set(self, N.leap, ref S[97], true);
_ = J.Set(self, N.air, ref S[98], true);
_ = J.M(J.Get(self, N.vel, ref S[99]), N.set, ref S[100], 0d, 13d, 0d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
if ((J.Eq(J.Get(self, N.round, ref S[101]), (Val)(1d)) && !J.T(J.Len(J.Get(self, N.helpers, ref S[102]))))) { { Arr t5 = (kept183 ??= J.It(J.A((-1d), 1d))); for (int it5 = 0; it5 < t5.n; it5++) { Val s_35 = t5.a[it5];
{ Val at_36 = J.M(J.Get(self, N.pos, ref S[103]), N.clone, ref S[104]);
_ = J.Set(at_36, N.x, ref S[106], (J.Xn(at_36, ref S[105]) + (J.N(s_35) * 5d)));
_ = J.Set(at_36, N.y, ref S[110], M_world.groundAt_143(J.Xn(at_36, ref S[107]), J.Zn(at_36, ref S[108]), (J.Yn(at_36, ref S[109]) + 6d)));
if ((J.Yn(at_36, ref S[112]) > (-100000000d))) { Val g_37 = J.New((Val)M_entities.Gloomling_69, at_36, J.Get(G_34, N.scene, ref S[113]), J.Get(self, N.isle, ref S[114]));
_ = J.M(J.Get(self, N.helpers, ref S[115]), N.push, ref S[116], g_37);
_ = J.M(J.Get(G_34, N.gloomlings, ref S[117]), N.push, ref S[118], g_37);
_ = M_fx.burst_22(at_36, J.O(L5, 24d, 6967216d, 5d, 0.6d, 0.6d));
}
} } }
}
return default(Val);
}
public static Val Chief_20_landed(Val self) { if (J.T(J.Get(self, N.leap, ref S[119]))) { _ = J.Set(self, N.leap, ref S[120], false);
_ = J.Set(self, N.boom, ref S[121], true);
} else if (J.T(J.Get(self, N.flung, ref S[122]))) { _ = J.Set(self, N.flung, ref S[123], false);
_ = J.Set(self, N.heave, ref S[124], true);
}

return default(Val);
}
public static Val Chief_20_tumble(Val self, Val G_38, Val perfect_39) { if ((J.T(perfect_39) && (J.N(J.Get(self, N.left, ref S[126])) > 0d))) { _ = J.M(self, N.again, ref S[127]);
return default(Val);
}
_ = M_entities.Gloomling_69_tumble(self, G_38, perfect_39);
_ = J.Set(self, N.open, ref S[128], (J.T(perfect_39) ? 3.4d : 2.8d));
_ = J.Set(self, N.took, ref S[129], 0d);
_ = J.Set(self, N.left, ref S[130], 0d);
_ = J.M(G_38, N.hintOnce, ref S[131], "chief-open", "It is on its back. Hit it with everything you have!", 5d);
return default(Val);
}
public static Val Chief_20_again(Val self) { _ = (J.N(J.Set(self, N.left, ref S[133], J.N(J.Get(self, N.left, ref S[132])) - 1d)) + 1d);
_ = J.Set(self, N.mode, ref S[134], "tell");
_ = J.Set(self, N.mt, ref S[135], 0.46d);
_ = J.Set(self, N.beaten, ref S[136], false);
_ = J.M(J.Get(self, N.lunge, ref S[137]), N.setLength, ref S[138], 1d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
return default(Val);
}
public static Val Chief_20_fight(Val self, Val dt_40, Val G_41) { Val was_42 = J.Get(self, N.mode, ref S[139]);
Val busy_43 = M_entities.Gloomling_69_fight(self, dt_40, G_41);
if ((J.Eq(J.Get(self, N.mode, ref S[140]), (Val)("tell")) && J.Eq(was_42, (Val)("stalk")))) { _ = J.Set(self, N.left, ref S[142], J.Get(self, N.round, ref S[141]));
}
if (((J.Eq(J.Get(self, N.mode, ref S[143]), (Val)("rest")) && J.Eq(was_42, (Val)("lunge"))) && (J.N(J.Get(self, N.left, ref S[145])) > 0d))) { _ = J.Set(G_41, N.gloomTurn, ref S[146], self);
_ = J.M(self, N.again, ref S[147]);
}
if ((((J.Eq(J.Get(self, N.mode, ref S[148]), (Val)("stalk")) && J.Eq(was_42, (Val)("down"))) && (J.N(J.Get(self, N.open, ref S[150])) <= 0d)) && !J.T(J.Get(self, N.leap, ref S[151])))) { _ = J.M(self, N.rise, ref S[152], G_41);
}
return busy_43;
}
public static Val Chief_20_update(Val self, Val dt_44, Val G_45) { if (J.T(J.Get(self, N.dead, ref S[153]))) { if (J.T(J.Get(J.Get(self, N.ring, ref S[154]), N.visible, ref S[155]))) { _ = J.Set(J.Get(self, N.ring, ref S[157]), N.visible, ref S[158], false);
}
{ Arr t7 = J.It(J.Get(self, N.helpers, ref S[159])); for (int it7 = 0; it7 < t7.n; it7++) { Val g_48 = t7.a[it7];
{ if (!J.T(J.Get(g_48, N.dead, ref S[160]))) { _ = J.M(g_48, N.die, ref S[161], G_45, true);
}
} } }
return default(Val);
}
_ = J.Set(self, N.throwCd, ref S[163], (J.Gn(self, N.throwCd, ref S[162]) - J.N(dt_44)));
if (((J.T(J.Get(self, N.air, ref S[164])) && !J.T(J.Get(self, N.leap, ref S[165]))) && (J.Yn(J.Get(self, N.vel, ref S[168]), ref S[169]) > 12d))) { _ = J.Set(self, N.flung, ref S[170], true);
}
_ = M_entities.Gloomling_69_update(self, dt_44, G_45);
Val p_46 = J.Get(self, N.pos, ref S[171]);
Val pl_47 = J.Get(G_45, N.player, ref S[172]);
if (J.T(J.Get(self, N.heave, ref S[173]))) { _ = J.Set(self, N.heave, ref S[174], false);
if ((J.Gn(self, N.throwCd, ref S[176]) <= 0d)) { _ = J.Set(self, N.throwCd, ref S[177], 9d);
_ = J.Set(self, N.left, ref S[178], 0d);
_ = J.M(self, N.tumble, ref S[179], G_45, false);
} else { _ = J.Set(self, N.boom, ref S[180], true);
}
}
if (J.T(J.Get(self, N.boom, ref S[181]))) { _ = J.Set(self, N.boom, ref S[182], false);
_ = J.Set(self, N.ringR, ref S[183], 1.5d);
_ = J.Set(J.Get(self, N.ring, ref S[185]), N.visible, ref S[186], true);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[187]), N.position, ref S[188]), N.set, ref S[189], J.X(p_46, ref S[190]), (J.Yn(p_46, ref S[191]) + 0.25d), J.Z(p_46, ref S[192]));
_ = J.Set(self, N.struck, ref S[193], false);
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = J.M(G_45, N.shake, ref S[194], 0.5d);
_ = M_fx.burst_22(J.M(v3_15, N.set, ref S[195], J.X(p_46, ref S[196]), (J.Yn(p_46, ref S[197]) + 0.2d), J.Z(p_46, ref S[198])), J.O(L6, 30d, 16756832d, 8d, 0.5d, 0.5d, true));
_ = J.M(G_45, N.hintOnce, ref S[199], "chief-ring", "Jump over the ring!", 4d);
}
if (J.T(J.Get(J.Get(self, N.ring, ref S[200]), N.visible, ref S[201]))) { _ = J.Set(self, N.ringR, ref S[203], (J.Gn(self, N.ringR, ref S[202]) + (RING_V_18 * J.N(dt_44))));
double R_49 = J.Gn(self, N.ringR, ref S[204]);
Val q_50 = J.Get(J.Get(self, N.ring, ref S[205]), N.position, ref S[206]);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[207]), N.scale, ref S[208]), N.setScalar, ref S[209], R_49);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[212]), N.material, ref S[213]), N.opacity, ref S[214], (0.85d * (1d - (R_49 / RING_R_19))));
double d_51 = Lib.Hypot((J.Xn(J.Get(pl_47, N.pos, ref S[215]), ref S[216]) - J.Xn(q_50, ref S[217])), (J.Zn(J.Get(pl_47, N.pos, ref S[218]), ref S[219]) - J.Zn(q_50, ref S[220])));
if ((((((!J.T(J.Get(self, N.struck, ref S[221])) && !J.T(J.Get(G_45, N.peace, ref S[222]))) && (Math.Abs((d_51 - R_49)) < 0.7d)) && ((J.Yn(J.Get(pl_47, N.pos, ref S[231]), ref S[232]) - M_world.groundAt_143(J.Xn(J.Get(pl_47, N.pos, ref S[233]), ref S[234]), J.Zn(J.Get(pl_47, N.pos, ref S[235]), ref S[236]), (J.Yn(J.Get(pl_47, N.pos, ref S[237]), ref S[238]) + 1d))) < 0.7d)) && (Math.Abs((J.Yn(J.Get(pl_47, N.pos, ref S[242]), ref S[243]) - J.Yn(q_50, ref S[244]))) < 3d)) && (J.Gn(pl_47, N.iframes, ref S[246]) <= 0d))) { _ = J.Set(self, N.struck, ref S[247], true);
_ = J.M(pl_47, N.hurt, ref S[248], q_50, G_45);
}
if ((R_49 > RING_R_19)) { _ = J.Set(J.Get(self, N.ring, ref S[250]), N.visible, ref S[251], false);
}
}
if (((J.T(J.Get(self, N.awake, ref S[252])) && (J.Gn(self, N.hp, ref S[255]) < J.Gn(self, N.maxHp, ref S[256]))) && (Lib.Hypot((J.Xn(J.Get(pl_47, N.pos, ref S[265]), ref S[266]) - J.Xn(J.Get(self, N.home, ref S[267]), ref S[268])), (J.Zn(J.Get(pl_47, N.pos, ref S[269]), ref S[270]) - J.Zn(J.Get(self, N.home, ref S[271]), ref S[272]))) > 42d))) { _ = J.Set(self, N.hp, ref S[274], J.Get(self, N.maxHp, ref S[273]));
_ = J.Set(self, N.mode, ref S[275], "roam");
_ = J.Set(self, N.awake, ref S[276], false);
{ Arr t11 = J.It(J.Get(self, N.helpers, ref S[277])); for (int it11 = 0; it11 < t11.n; it11++) { Val g_52 = t11.a[it11];
{ if (!J.T(J.Get(g_52, N.dead, ref S[278]))) { _ = J.Set(g_52, N.dead, ref S[279], true);
_ = J.Set(J.Get(g_52, N.obj, ref S[281]), N.visible, ref S[282], false);
}
} } }
_ = J.Set(J.Get(self, N.helpers, ref S[284]), N.length, ref S[285], 0d);
}
return default(Val);
}
public static Val Thief_21_ctor(Val self, Val G_53, Val perches_54) { Val g_55 = default(Val);
Val grey_57 = default(Val);
_ = J.Set(self, N.G, ref S[286], G_53);
_ = J.Set(self, N.perches, ref S[287], perches_54);
_ = J.Set(self, N.at, ref S[288], 0d);
_ = J.Set(self, N.pos, ref S[290], J.M(J.At(perches_54, 0d), N.clone, ref S[289]));
_ = J.Set(self, N.from, ref S[293], J.M(J.Get(self, N.pos, ref S[291]), N.clone, ref S[292]));
_ = J.Set(self, N.to, ref S[296], J.M(J.Get(self, N.pos, ref S[294]), N.clone, ref S[295]));
_ = J.Set(self, N.state, ref S[297], "perch");
_ = J.Set(self, N.t, ref S[298], 0d);
_ = J.Set(self, N.seen, ref S[299], false);
g_55 = (Val)new Three.Group();
Val white_56 = (Val)new Three.MeshLambertMaterial(J.O(L7, 15922422d));
grey_57 = (Val)new Three.MeshLambertMaterial(J.O(L7, 9082530d));
Val beak_58 = (Val)new Three.MeshLambertMaterial(J.O(L7, 15773744d));
Val body_59 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.5d, 10d, 8d), white_56);
_ = J.M(J.Get(body_59, N.scale, ref S[300]), N.set, ref S[301], 0.8d, 0.75d, 1.3d);
_ = J.Set(J.Get(body_59, N.position, ref S[303]), N.y, ref S[304], 0.55d);
_ = J.M(g_55, N.add, ref S[305], body_59);
Val head_60 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.3d, 10d, 8d), white_56);
_ = J.M(J.Get(head_60, N.position, ref S[306]), N.set, ref S[307], 0d, 0.95d, 0.5d);
_ = J.M(g_55, N.add, ref S[308], head_60);
Val b_61 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.09d, 0.42d, 6d), beak_58);
_ = J.Set(J.Get(b_61, N.rotation, ref S[310]), N.x, ref S[311], (Math.PI / 2d));
_ = J.M(J.Get(b_61, N.position, ref S[312]), N.set, ref S[313], 0d, 0.9d, 0.86d);
_ = J.M(g_55, N.add, ref S[314], b_61);
{ Arr t16 = (kept184 ??= J.It(J.A((-1d), 1d))); for (int it16 = 0; it16 < t16.n; it16++) { Val sx_64 = t16.a[it16];
{ Val e_65 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.06d, 6d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L7, 1052688d)));
_ = J.M(J.Get(e_65, N.position, ref S[315]), N.set, ref S[316], (J.N(sx_64) * 0.17d), 1.02d, 0.68d);
_ = J.M(g_55, N.add, ref S[317], e_65);
} } }
Val cap_62 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.31d, 10d, 6d, 0d, 6.283d, 0d, 1.2d), (Val)new Three.MeshLambertMaterial(J.O(L7, 2763316d)));
_ = J.M(J.Get(cap_62, N.position, ref S[318]), N.set, ref S[319], 0d, 0.98d, 0.48d);
_ = J.Set(J.Get(cap_62, N.rotation, ref S[321]), N.x, ref S[322], (-0.4d));
_ = J.M(g_55, N.add, ref S[323], cap_62);
_ = J.Set(self, N.wings, ref S[330], J.M(J.A((-1d), 1d), N.map, ref S[324], J.F1((_12, sx_66) => { Val w_67 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.3d, 0.06d, 0.5d), grey_57);
_ = J.M(J.Get(w_67, N.geometry, ref S[325]), N.translate, ref S[326], (J.N(sx_66) * 0.65d), 0d, 0d);
_ = J.M(J.Get(w_67, N.position, ref S[327]), N.set, ref S[328], (J.N(sx_66) * 0.3d), 0.7d, 0d);
_ = J.M(g_55, N.add, ref S[329], w_67);
return w_67;
})));
Val loot_63 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.22d), (Val)new Three.MeshBasicMaterial(J.O(L7, 16765530d)));
_ = J.M(J.Get(loot_63, N.position, ref S[331]), N.set, ref S[332], 0d, 0.78d, 1.05d);
_ = J.M(g_55, N.add, ref S[333], loot_63);
_ = J.Set(self, N.loot, ref S[334], loot_63);
_ = J.M(J.Get(g_55, N.scale, ref S[335]), N.setScalar, ref S[336], 1.3d);
_ = J.M(J.Get(g_55, N.position, ref S[337]), N.copy, ref S[338], J.Get(self, N.pos, ref S[339]));
_ = J.M(J.Get(G_53, N.scene, ref S[340]), N.add, ref S[341], g_55);
_ = M_levels.placeNew_13(g_55);
_ = J.Set(J.Get(g_55, N.userData, ref S[343]), N.level, ref S[344], "tide");
_ = J.Set(self, N.o, ref S[345], g_55);
return default(Val);
}
public static Val Thief_21_hop(Val self) { Val pl_68 = J.Get(J.Get(J.Get(self, N.G, ref S[346]), N.player, ref S[347]), N.pos, ref S[348]);
double best_69 = (-1d);
double bd_70 = (-1d);
{ double k_71 = 1d;
for (; (k_71 <= 3d); k_71++) { { double i_72 = (J.N(J.Add(J.Get(self, N.at, ref S[349]), (Val)(k_71))) % J.Len(J.Get(self, N.perches, ref S[350])));
Val q_73 = J.At(J.Get(self, N.perches, ref S[351]), i_72);
double d_74 = Lib.Hypot((J.Xn(q_73, ref S[352]) - J.Xn(pl_68, ref S[353])), (J.Zn(q_73, ref S[354]) - J.Zn(pl_68, ref S[355])));
if ((d_74 > bd_70)) { _ = (bd_70 = d_74);
_ = (best_69 = i_72);
}
} } }
_ = J.Set(self, N.at, ref S[356], best_69);
_ = J.M(J.Get(self, N.from, ref S[357]), N.copy, ref S[358], J.Get(self, N.pos, ref S[359]));
_ = J.M(J.Get(self, N.to, ref S[360]), N.copy, ref S[361], J.At(J.Get(self, N.perches, ref S[362]), best_69));
_ = J.Set(self, N.state, ref S[363], "fly");
_ = J.Set(self, N.t, ref S[364], 0d);
_ = J.Set(self, N.dur, ref S[368], Lib.Max(1.2d, (J.N(J.M(J.Get(self, N.from, ref S[365]), N.distanceTo, ref S[366], J.Get(self, N.to, ref S[367]))) / 10d)));
_ = M_audio.sfx_20((Val)("gust"), 0.5d);
return default(Val);
}
public static Val Thief_21_gust(Val self, Val pl_75, Val f_76) { if ((J.Eq(J.Get(self, N.state, ref S[369]), (Val)("dazed")) || J.Eq(J.Get(self, N.state, ref S[370]), (Val)("caught")))) { return (Val)(false);
}
double dx_77 = (J.Xn(J.Get(self, N.pos, ref S[371]), ref S[372]) - J.Xn(J.Get(pl_75, N.pos, ref S[373]), ref S[374]));
double dz_78 = (J.Zn(J.Get(self, N.pos, ref S[375]), ref S[376]) - J.Zn(J.Get(pl_75, N.pos, ref S[377]), ref S[378]));
double d_79 = Lib.Hypot(dx_77, dz_78);
if ((((d_79 > 14d) || (Math.Abs((J.Yn(J.Get(self, N.pos, ref S[383]), ref S[384]) - J.Yn(J.Get(pl_75, N.pos, ref S[385]), ref S[386]))) > 8d)) || ((((dx_77 * J.Xn(f_76, ref S[389])) + (dz_78 * J.Zn(f_76, ref S[390]))) / d_79) < 0.6d))) { return (Val)(false);
}
_ = J.Set(self, N.state, ref S[391], "fall");
_ = J.Set(self, N.t, ref S[392], 0d);
_ = J.M(J.Get(self, N.from, ref S[393]), N.copy, ref S[394], J.Get(self, N.pos, ref S[395]));
_ = J.M(J.M(J.Get(self, N.to, ref S[396]), N.copy, ref S[397], J.Get(self, N.pos, ref S[398])), N.addScaledVector, ref S[399], f_76, 2.5d);
_ = J.Set(J.Get(self, N.to, ref S[409]), N.y, ref S[410], J.M(J.Get(self, N.G, ref S[401]), N.groundAt, ref S[402], J.X(J.Get(self, N.to, ref S[403]), ref S[404]), J.Z(J.Get(self, N.to, ref S[405]), ref S[406]), (J.Yn(J.Get(self, N.pos, ref S[407]), ref S[408]) + 1d)));
_ = M_audio.sfx_20((Val)("hit"), 1d);
return (Val)(true);
}
public static Val Thief_21_update(Val self, Val dt_80) { Val G_81 = J.Get(self, N.G, ref S[411]);
Val pl_82 = J.Get(J.Get(G_81, N.player, ref S[412]), N.pos, ref S[413]);
Val o_83 = J.Get(self, N.o, ref S[414]);
_ = J.Set(self, N.t, ref S[416], J.Add(J.Get(self, N.t, ref S[415]), dt_80));
double d_84 = Lib.Hypot((J.Xn(pl_82, ref S[417]) - J.Xn(J.Get(self, N.pos, ref S[418]), ref S[419])), (J.Zn(pl_82, ref S[420]) - J.Zn(J.Get(self, N.pos, ref S[421]), ref S[422])));
if ((!J.T(J.Get(self, N.seen, ref S[423])) && (d_84 < 18d))) { _ = J.Set(self, N.seen, ref S[424], true);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(J.Get(G_81, N.ui, ref S[425]), N.banner, ref S[426], "a thief!", "Nab the gull", "It has a sun shard");
}
if (J.Eq(J.Get(self, N.state, ref S[427]), (Val)("perch"))) { if (((d_84 < 8.5d) && J.T(J.Get(self, N.seen, ref S[428])))) { _ = J.M(self, N.hop, ref S[429]);
}
_ = J.M(J.Get(self, N.wings, ref S[430]), N.forEach, ref S[431], J.F2((_16, w_85, j_86) => (Val)(J.Set(J.Get(w_85, N.rotation, ref S[433]), N.z, ref S[434], ((J.T(j_86) ? (-1d) : 1d) * 0.1d)))));
} else if (J.Eq(J.Get(self, N.state, ref S[435]), (Val)("fly"))) { double u_87 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[436])) / J.Gn(self, N.dur, ref S[437])));
_ = J.M(J.Get(self, N.pos, ref S[438]), N.lerpVectors, ref S[439], J.Get(self, N.from, ref S[440]), J.Get(self, N.to, ref S[441]), u_87);
_ = J.Set(J.Tmp(out Val t21, J.Get(self, N.pos, ref S[442])), N.y, ref S[444], (J.Yn(t21, ref S[443]) + (Lib.Sin((u_87 * Math.PI)) * 5d)));
_ = J.Set(J.Get(o_83, N.rotation, ref S[454]), N.y, ref S[455], Lib.Atan2((J.Xn(J.Get(self, N.to, ref S[446]), ref S[447]) - J.Xn(J.Get(self, N.from, ref S[448]), ref S[449])), (J.Zn(J.Get(self, N.to, ref S[450]), ref S[451]) - J.Zn(J.Get(self, N.from, ref S[452]), ref S[453]))));
_ = J.M(J.Get(self, N.wings, ref S[456]), N.forEach, ref S[457], J.F2((_17, w_88, j_89) => (Val)(J.Set(J.Get(w_88, N.rotation, ref S[460]), N.z, ref S[461], (((J.T(j_89) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[459])) * 14d))) * 0.7d)))));
if ((u_87 >= 1d)) { _ = J.Set(self, N.state, ref S[462], "perch");
_ = J.Set(self, N.t, ref S[463], 0d);
}
} else if (J.Eq(J.Get(self, N.state, ref S[464]), (Val)("fall"))) { double u_90 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[465])) / 0.6d));
_ = J.M(J.Get(self, N.pos, ref S[466]), N.lerpVectors, ref S[467], J.Get(self, N.from, ref S[468]), J.Get(self, N.to, ref S[469]), u_90);
_ = J.Set(J.Get(o_83, N.rotation, ref S[471]), N.z, ref S[472], (u_90 * 1.4d));
if ((u_90 >= 1d)) { _ = J.Set(self, N.state, ref S[473], "dazed");
_ = J.Set(self, N.t, ref S[474], 0d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[475]), J.O(L5, 16d, 16777215d, 3d, 0.6d, 0.3d));
}
} else if (J.Eq(J.Get(self, N.state, ref S[476]), (Val)("dazed"))) { _ = J.Set(J.Get(o_83, N.rotation, ref S[478]), N.z, ref S[479], 1.4d);
if ((Lib.Random() < (J.N(dt_80) * 6d))) { _ = M_fx.burst_22((J.T(J.Get(self, N.v, ref S[480])) ? J.M(J.M(J.Get(self, N.v, ref S[481]), N.copy, ref S[482], J.Get(self, N.pos, ref S[483])), N.setY, ref S[484], (J.Yn(J.Get(self, N.pos, ref S[485]), ref S[486]) + 1.4d)) : J.Set(self, N.v, ref S[489], J.M(J.Get(self, N.pos, ref S[487]), N.clone, ref S[488]))), J.O(L5, 1d, 16773280d, 1d, 0.5d, 0.25d));
}
if (((d_84 < 1.8d) && (Math.Abs((J.Yn(pl_82, ref S[493]) - J.Yn(J.Get(self, N.pos, ref S[494]), ref S[495]))) < 2d))) { _ = J.Set(self, N.state, ref S[496], "caught");
_ = J.Set(self, N.t, ref S[497], 0d);
_ = J.Set(J.Get(self, N.loot, ref S[499]), N.visible, ref S[500], false);
return (Val)("caught");
}
if ((J.N(J.Get(self, N.t, ref S[502])) > 4.5d)) { _ = J.Set(J.Get(o_83, N.rotation, ref S[504]), N.z, ref S[505], 0d);
_ = J.M(self, N.hop, ref S[506]);
}
} else if (J.Eq(J.Get(self, N.state, ref S[507]), (Val)("caught"))) { _ = J.Set(J.Tmp(out Val t28, J.Get(self, N.pos, ref S[508])), N.y, ref S[510], (J.Yn(t28, ref S[509]) + (J.N(dt_80) * 6d)));
_ = J.M(J.Get(self, N.wings, ref S[511]), N.forEach, ref S[512], J.F2((_18, w_91, j_92) => (Val)(J.Set(J.Get(w_91, N.rotation, ref S[515]), N.z, ref S[516], (((J.T(j_92) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[514])) * 16d))) * 0.7d)))));
_ = J.Set(J.Get(o_83, N.rotation, ref S[518]), N.z, ref S[519], 0d);
if ((J.N(J.Get(self, N.t, ref S[521])) > 3d)) { _ = J.Set(o_83, N.visible, ref S[522], false);
_ = J.Set(self, N.state, ref S[523], "gone");
}
}




_ = J.M(J.Get(o_83, N.position, ref S[524]), N.copy, ref S[525], J.Get(self, N.pos, ref S[526]));
return Val.Null;
}
public static Val Missions_22_ctor(Val self, Val G_93) { _ = J.Set(self, N.G, ref S[527], G_93);
Val s_94 = J.Get(G_93, N.scene, ref S[528]);
Val st_95 = J.Get(G_93, N.state, ref S[529]);
_ = J.Set(st_95, N.missions, ref S[531], (J.T(out Val t31, J.Get(st_95, N.missions, ref S[530])) ? t31 : (Val)J.O0()));
Val M_96 = J.Get(st_95, N.missions, ref S[532]);
{ Arr t32 = (kept185 ??= J.It(J.A("tokens", "chief", "stones", "seen"))); for (int it32 = 0; it32 < t32.n; it32++) { Val k_97 = t32.a[it32];
{ _ = J.SetK(M_96, k_97, (J.T(out Val t33, J.GetK(M_96, k_97)) ? t33 : (Val)J.O0()));
} } }
_ = J.Set(self, N.tokens, ref S[533], (Val)J.O0());
_ = J.Set(self, N.stones, ref S[534], (Val)J.O0());
_ = J.Set(self, N.sky, ref S[535], (Val)J.O0());
_ = J.Set(self, N.extras, ref S[536], (Val)J.O0());
_ = J.Set(self, N.chiefs, ref S[537], (Val)J.O0());
_ = J.Set(self, N.chiefAt, ref S[538], (Val)J.O0());
_ = J.Set(self, N.shards, ref S[539], (Val)J.O0());
{ Arr t34 = J.It(ISLES_14); for (int it34 = 0; it34 < t34.n; it34++) { Val id_98 = t34.a[it34];
{ Val isl_99 = default(Val);
Val R_100 = default(Val);
Val r_101 = default(Val);
Val m_102 = default(Val);
isl_99 = J.M(M_world.ISLANDS_127, N.find, ref S[540], J.F1((_20, i_105) => (Val)(J.Eq(J.Get(i_105, N.id, ref S[541]), id_98))));
R_100 = J.Get(isl_99, N.R, ref S[542]);
r_101 = M_world.rng_19((9000d + (J.N(J.Get(isl_99, N.seed, ref S[543])) * 31d)));
m_102 = J.GetK(MISSIONS_13, id_98);
bool ok_103(Val p_106) => ((((!J.T((J.NN(out Val t35, J.Get(G_93, N.dune, ref S[544])) ? J.M(t35, N.pitAt, ref S[545], J.X(p_106, ref S[546]), J.Z(p_106, ref S[547])) : default(Val))) && !J.T(J.M(J.Get(G_93, N.platforms, ref S[548]), N.some, ref S[549], J.F1((_22, q_107) => (J.T(out Val t36, J.Get(q_107, N.solid, ref S[550])) ? (Val)((Lib.Hypot((J.Xn(p_106, ref S[556]) - J.Xn(q_107, ref S[557])), (J.Zn(p_106, ref S[558]) - J.Zn(q_107, ref S[559]))) < (J.Gn(q_107, N.r, ref S[560]) + 1.2d))) : t36))))) && (!J.T(J.Get(G_93, N.cinder, ref S[561])) || !J.T(J.Len(J.M(J.Get(G_93, N.cinder, ref S[562]), N.cellsNear, ref S[563], J.X(p_106, ref S[564]), J.Z(p_106, ref S[565]), 2.6d))))) && (!J.Eq(id_98, (Val)("tide")) || (J.Yn(p_106, ref S[569]) > J.N(J.Add(J.Add(J.Get(isl_99, N.cy, ref S[570]), J.Get(M_world.TSEA_70, N.high, ref S[571])), (Val)(0.6d)))))) && !J.T((J.NN(out Val t37, J.Get(isl_99, N.wet, ref S[572])) ? J.CS(t37, isl_99, ((J.Xn(p_106, ref S[573]) - J.Gn(isl_99, N.cx, ref S[574])) / J.N((J.T(out Val t38, J.Get(isl_99, N.S, ref S[575])) ? t38 : (Val)(1d)))), ((J.Zn(p_106, ref S[576]) - J.Gn(isl_99, N.cz, ref S[577])) / J.N((J.T(out Val t39, J.Get(isl_99, N.S, ref S[578])) ? t39 : (Val)(1d))))) : default(Val))));
Val spot_104(double minR_108, double maxR_109, double up_110) { { double k_111 = 0d;
for (; (k_111 < 90d); k_111++) { { double a_112 = (J.N(J.C(r_101)) * 6.283d);
double d_113 = (J.N(R_100) * (minR_108 + (J.N(J.C(r_101)) * (maxR_109 - minR_108))));
Val p_114 = M_world.P_145(id_98, (Lib.Cos(a_112) * d_113), (Lib.Sin(a_112) * d_113), up_110);
Val q_115 = M_world.surfaceAt_136(J.Xn(p_114, ref S[579]), J.Zn(p_114, ref S[580]));
if ((((J.T(q_115) && J.Eq(J.Get(q_115, N.id, ref S[581]), id_98)) && (Math.Abs(((J.Yn(q_115, ref S[584]) + up_110) - J.Yn(p_114, ref S[585]))) < 0.2d)) && ok_103(q_115))) { return p_114;
}
} } }
return M_world.P_145(id_98, 0d, 0d, up_110);
}
_ = J.SetK(J.Get(M_96, N.tokens, ref S[588]), id_98, (J.T(out Val t41, J.GetK(J.Get(M_96, N.tokens, ref S[587]), id_98)) ? t41 : J.A(0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d)));
_ = J.SetK(J.Get(M_96, N.stones, ref S[591]), id_98, (J.T(out Val t43, J.GetK(J.Get(M_96, N.stones, ref S[590]), id_98)) ? t43 : J.A(0d, 0d, 0d)));
_ = J.SetK(J.Get(self, N.tokens, ref S[597]), id_98, J.M(J.GetK(J.Get(M_96, N.tokens, ref S[593]), id_98), N.map, ref S[594], J.F2((_24, got_116, i_117) => { Val p_118 = spot_104(0.2d, 0.82d, ((J.N(i_117) < 3d) ? 2.5d : 1d));
Val o_119 = J.M(self, N.token, ref S[595], m_102, p_118);
_ = J.Set(o_119, N.visible, ref S[596], false);
return J.O(L8, p_118, o_119, !!J.T(got_116));
})));
_ = J.SetK(J.Get(self, N.stones, ref S[602]), id_98, J.M(J.GetK(J.Get(M_96, N.stones, ref S[599]), id_98), N.map, ref S[600], J.F2((_25, b_120, i_121) => { Val p_122 = spot_104(0.25d, 0.75d, 0d);
Val o_123 = J.M(self, N.stone, ref S[601], m_102, p_122);
return J.O(L9, p_122, o_123, !!J.T(b_120));
})));
_ = J.SetK(J.Get(self, N.chiefAt, ref S[604]), id_98, spot_104(0.3d, 0.6d, 0d));
{ Arr t47 = J.It(J.M(self, N.kinds, ref S[605], id_98)); for (int it47 = 0; it47 < t47.n; it47++) { Val k_124 = t47.a[it47];
{ _ = J.SetK(J.Get(self, N.shards, ref S[608]), string.Concat(J.S(id_98), "-", J.S(k_124)), J.M(self, N.shard, ref S[607], id_98, k_124));
} } }
if (J.T(J.Get(m_102, N.sky, ref S[609]))) { double a0_126 = default(double);
double dir_127 = default(double);
Val ringMat_125() => (Val)new Three.MeshBasicMaterial(J.O(L10, 16765562d, true, 0.3d, Three.AdditiveBlending, false));
a0_126 = (J.N(J.C(r_101)) * 6.283d);
dir_127 = ((J.N(J.C(r_101)) < 0.5d) ? 1d : (-1d));
_ = J.SetK(J.Get(self, N.sky, ref S[630]), id_98, J.O(L11, false, 0d, 0d, Lib.Array_from(J.O(L12, 10d), J.F2((_27, __128, k_129) => { double a_130 = (a0_126 + (((dir_127 * J.N(k_129)) / 10d) * 6.283d));
double rr_131 = ((J.N(R_100) * J.N((J.T(out Val t50, J.Get(isl_99, N.S, ref S[611])) ? t50 : (Val)(1d)))) * (0.45d + (0.2d * Lib.Sin((J.N(k_129) * 1.7d)))));
Val p_132 = (Val)new Three.Vector3((J.Gn(isl_99, N.cx, ref S[612]) + (Lib.Cos(a_130) * rr_131)), (((J.Gn(isl_99, N.cy, ref S[613]) + 15d) + (9d * Lib.Sin(((J.N(k_129) * 0.9d) + 1d)))) + (J.N(J.C(r_101)) * 3d)), (J.Gn(isl_99, N.cz, ref S[614]) + (Lib.Sin(a_130) * rr_131)));
Val o_133 = (Val)new Three.Mesh((J.T(out Val t51, J.Get(self, N.ringGeo, ref S[615])) ? t51 : J.Set(self, N.ringGeo, ref S[616], (Val)new Three.TorusGeometry(3.2d, 0.28d, 8d, 36d))), ringMat_125());
_ = J.M(J.Get(o_133, N.position, ref S[617]), N.copy, ref S[618], p_132);
_ = J.M(o_133, N.lookAt, ref S[619], (J.Gn(isl_99, N.cx, ref S[620]) + (Lib.Cos((a_130 + (dir_127 * 0.3d))) * rr_131)), J.Y(p_132, ref S[621]), (J.Gn(isl_99, N.cz, ref S[622]) + (Lib.Sin((a_130 + (dir_127 * 0.3d))) * rr_131)));
_ = J.Set(J.Get(o_133, N.userData, ref S[624]), N.level, ref S[625], id_98);
_ = J.M(J.Get(J.Get(self, N.G, ref S[626]), N.scene, ref S[627]), N.add, ref S[628], o_133);
_ = M_levels.placeNew_13(o_133);
_ = J.Set(o_133, N.visible, ref S[629], false);
return J.O(L13, p_132, o_133);
}))));
}
if (J.T(J.Get(m_102, N.thief, ref S[631]))) { _ = J.Set(self, N.perches, ref S[641], J.M(Lib.Array_from(J.O(L12, 9d), J.F2((_28, __134, i_135) => spot_104((0.3d + ((J.N(i_135) % 3d) * 0.17d)), (0.4d + ((J.N(i_135) % 3d) * 0.17d)), 0.05d))), N.sort, ref S[632], J.F2((_29, a_136, b_137) => (Val)((Lib.Atan2((J.Zn(a_136, ref S[633]) - J.Gn(isl_99, N.cz, ref S[634])), (J.Xn(a_136, ref S[635]) - J.Gn(isl_99, N.cx, ref S[636]))) - Lib.Atan2((J.Zn(b_137, ref S[637]) - J.Gn(isl_99, N.cz, ref S[638])), (J.Xn(b_137, ref S[639]) - J.Gn(isl_99, N.cx, ref S[640]))))))));
}
} } }
_ = J.Set(st_95, N.shards, ref S[643], (J.T(out Val t53, J.Get(st_95, N.shards, ref S[642])) ? t53 : (Val)J.O0()));
_ = J.Set(self, N.gate, ref S[644], M_voyage.SUN_GATE_15);
_ = J.Set(self, N.v, ref S[645], (Val)new Three.Vector3());
return default(Val);
}
public static Val Missions_22_token(Val self, Val m_138, Val p_139) { Val g_140 = (Val)new Three.Group();
Val mat_141 = (Val)new Three.MeshBasicMaterial(J.O(L7, J.Get(m_138, N.col, ref S[646])));
Val geo_142 = (J.Eq(J.Get(m_138, N.tok, ref S[647]), (Val)("cog")) ? (Val)new Three.TorusGeometry(0.26d, 0.1d, 5d, 8d) : (J.Eq(J.Get(m_138, N.tok, ref S[648]), (Val)("flake")) ? (Val)new Three.OctahedronGeometry(0.34d, 0d) : (J.Eq(J.Get(m_138, N.tok, ref S[649]), (Val)("glass")) ? (Val)new Three.ConeGeometry(0.22d, 0.6d, 5d) : (J.Eq(J.Get(m_138, N.tok, ref S[650]), (Val)("feather")) ? (Val)new Three.ConeGeometry(0.14d, 0.75d, 6d) : (J.Eq(J.Get(m_138, N.tok, ref S[651]), (Val)("star")) ? (Val)new Three.OctahedronGeometry(0.32d) : (J.Eq(J.Get(m_138, N.tok, ref S[652]), (Val)("pearl")) ? (Val)new Three.SphereGeometry(0.27d, 12d, 8d) : (Val)new Three.TetrahedronGeometry(0.34d)))))));
Val mesh_143 = (Val)new Three.Mesh(geo_142, mat_141);
_ = J.M(g_140, N.add, ref S[653], mesh_143);
Val rim_144 = (Val)new Three.Mesh(geo_142, (Val)new Three.MeshBasicMaterial(J.O(L14, 2365968d, Three.BackSide)));
_ = J.M(J.Get(rim_144, N.scale, ref S[654]), N.setScalar, ref S[655], 1.25d);
_ = J.M(g_140, N.add, ref S[656], rim_144);
_ = J.M(J.Get(g_140, N.position, ref S[657]), N.copy, ref S[658], p_139);
_ = J.M(J.Get(J.Get(self, N.G, ref S[659]), N.scene, ref S[660]), N.add, ref S[661], g_140);
_ = M_levels.placeNew_13(g_140);
return g_140;
}
public static Val Missions_22_stone(Val self, Val m_145, Val p_146) { Val g_147 = (Val)new Three.Group();
Val body_148 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.75d, 0.95d, 1.1d, 7d), (Val)new Three.MeshLambertMaterial(J.O(L7, 6973040d)));
_ = J.Set(J.Get(body_148, N.position, ref S[663]), N.y, ref S[664], 0.55d);
_ = J.M(g_147, N.add, ref S[665], body_148);
Val cap_149 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.75d, 7d, 5d, 0d, 6.283d, 0d, 1.4d), J.Get(body_148, N.material, ref S[666]));
_ = J.Set(J.Get(cap_149, N.position, ref S[668]), N.y, ref S[669], 1.08d);
_ = J.M(g_147, N.add, ref S[670], cap_149);
Val seam_150 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.8d, 0.06d, 4d, 14d), (Val)new Three.MeshBasicMaterial(J.O(L7, J.Get(m_145, N.col, ref S[671]))));
_ = J.Set(J.Get(seam_150, N.rotation, ref S[673]), N.x, ref S[674], (Math.PI / 2d));
_ = J.Set(J.Get(seam_150, N.position, ref S[676]), N.y, ref S[677], 0.9d);
_ = J.M(g_147, N.add, ref S[678], seam_150);
_ = J.M(J.Get(g_147, N.position, ref S[679]), N.copy, ref S[680], p_146);
_ = J.M(J.Get(J.Get(self, N.G, ref S[681]), N.scene, ref S[682]), N.add, ref S[683], g_147);
_ = M_levels.placeNew_13(g_147);
_ = J.M(J.Get(J.Get(self, N.G, ref S[684]), N.platforms, ref S[685]), N.push, ref S[686], J.O(L15, J.X(p_146, ref S[687]), J.Z(p_146, ref S[688]), 0.95d, (J.Yn(p_146, ref S[689]) + 1.4d), J.Y(p_146, ref S[690]), true));
_ = J.Set(J.Get(g_147, N.userData, ref S[696]), N.plat, ref S[697], J.At(J.Get(J.Get(self, N.G, ref S[692]), N.platforms, ref S[693]), (J.Len(J.Get(J.Get(self, N.G, ref S[694]), N.platforms, ref S[695])) - 1d)));
return g_147;
}
public static Val Missions_22_shard(Val self, Val id_151, Val k_152) { Val g_153 = (Val)new Three.Group();
Val gold_154 = (Val)new Three.MeshBasicMaterial(J.O(L7, 16765530d));
Val dark_155 = (Val)new Three.MeshBasicMaterial(J.O(L14, 5913096d, Three.BackSide));
{ Arr t59 = (kept186 ??= J.It(J.A(J.A(1d, 1.6d), J.A(1.6d, 1d)))); for (int it59 = 0; it59 < t59.n; it59++) { Val sx_157 = J.At(t59.a[it59], 0d);
Val sy_158 = J.At(t59.a[it59], 1d);
{ Val m_159 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d), gold_154);
_ = J.M(J.Get(m_159, N.scale, ref S[698]), N.set, ref S[699], (J.N(sx_157) * 0.55d), (J.N(sy_158) * 0.95d), 0.35d);
_ = J.M(g_153, N.add, ref S[700], m_159);
Val e_160 = J.M(m_159, N.clone, ref S[701]);
_ = J.Set(e_160, N.material, ref S[702], dark_155);
_ = J.M(J.Get(e_160, N.scale, ref S[703]), N.multiplyScalar, ref S[704], 1.12d);
_ = J.M(g_153, N.add, ref S[705], e_160);
} } }
Val core_156 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.22d, 10d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L7, 16774872d)));
_ = J.M(g_153, N.add, ref S[706], core_156);
_ = J.Set(g_153, N.visible, ref S[707], false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[708]), N.scene, ref S[709]), N.add, ref S[710], g_153);
_ = M_levels.placeNew_13(g_153);
return J.O(L16, string.Concat(J.S(id_151), "-", J.S(k_152)), id_151, k_152, g_153, (Val)new Three.Vector3(), false, (J.NN(out Val t60, J.GetK(MISSIONS_13, id_151)) ? J.GetK(t60, k_152) : default(Val)));
}
public static Val Missions_22_showShard(Val self, Val sh_161, Val at_162, Val quiet_163) { _ = J.M(J.Get(sh_161, N.p, ref S[711]), N.copy, ref S[712], at_162);
_ = J.M(J.Get(J.Get(sh_161, N.o, ref S[713]), N.position, ref S[714]), N.copy, ref S[715], at_162);
_ = J.Set(J.Get(sh_161, N.o, ref S[717]), N.visible, ref S[718], true);
_ = J.Set(sh_161, N.shown, ref S[719], true);
if (!J.T(quiet_163)) { _ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(at_162, J.O(L5, 60d, 16765530d, 7d, 1.1d, 0.55d));
}
return default(Val);
}
public static Val Missions_22_extra(Val self, Val id_164, Val k_165, Val name_166, Val p34_3) { Val open_167 = J.Def(p34_3) ? p34_3 : J.F0((_35) => (Val)(true));
Val sh_168 = J.SetK(J.Get(self, N.shards, ref S[722]), string.Concat(J.S(id_164), "-", J.S(k_165)), J.M(self, N.shard, ref S[721], id_164, k_165));
_ = J.Set(sh_168, N.name, ref S[723], name_166);
_ = J.M(J.SetK(J.Get(self, N.extras, ref S[726]), id_164, (J.T(out Val t64, J.GetK(J.Get(self, N.extras, ref S[725]), id_164)) ? t64 : J.A())), N.push, ref S[727], J.O(L17, k_165, name_166, open_167));
if ((J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[728]), N.state, ref S[729]), N.solved, ref S[730]), string.Concat("m-", J.S(J.Get(sh_168, N.id, ref S[731]))))) && !J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[732]), N.state, ref S[733]), N.shards, ref S[734]), J.Get(sh_168, N.id, ref S[735]))))) { _ = J.M(self, N.showShard, ref S[736], sh_168, M_world.P_145(id_164, 0d, 0d, 2.2d), true);
}
return sh_168;
}
public static Val Missions_22_kinds(Val self, Val id_169) { Val m_170 = J.GetK(MISSIONS_13, id_169);
return (Val)J.A0().Add("tokens").Add("chief").Add("stones").AddAll((J.T(J.Get(m_170, N.thief, ref S[737])) ? J.A("thief") : J.A())).AddAll((J.T(J.Get(m_170, N.sky, ref S[738])) ? J.A("sky") : J.A()));
}
public static Val Missions_22_gust(Val self, Val pl_171, Val f_172) { if (((J.T(J.Get(self, N.thief, ref S[739])) && J.Eq(J.Get(J.Get(self, N.G, ref S[740]), N.level, ref S[741]), (Val)("tide"))) && J.T(J.M(self, N.open, ref S[742], "tide")))) { _ = J.M(J.Get(self, N.thief, ref S[743]), N.gust, ref S[744], pl_171, f_172);
}
return default(Val);
}
public static Val Missions_22_count(Val self) { return (Val)(J.KeyN((J.T(out Val t65, J.Get(J.Get(J.Get(self, N.G, ref S[745]), N.state, ref S[746]), N.shards, ref S[747])) ? t65 : (Val)J.O0())));
}
public static Val Missions_22_total(Val self) { return (Val)(J.KeyN(J.Get(self, N.shards, ref S[748])));
}
public static Val Missions_22_open(Val self, Val id_173) { return (Val)((!!J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[749]), N.state, ref S[750]), J.Get(J.GetK(MISSIONS_13, id_173), N.flag, ref S[751]))) && !J.T((J.NN(out Val t68, J.Get(J.Get(self, N.G, ref S[752]), N.showpiece, ref S[753])) && J.NN(out Val t67, J.GetK(t68, id_173)) ? J.Get(t67, N.busy, ref S[754]) : default(Val)))));
}
public static Val Missions_22_done(Val self, Val id_174, Val k_175) { return (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[755]), N.state, ref S[756]), N.solved, ref S[757]), string.Concat("m-", J.S(id_174), "-", J.S(k_175)))));
}
public static Val Missions_22_restore(Val self) { Val st_176 = J.Get(J.Get(self, N.G, ref S[758]), N.state, ref S[759]);
{ Arr t69 = J.It(ISLES_14); for (int it69 = 0; it69 < t69.n; it69++) { Val id_177 = t69.a[it69];
{ { Arr t70 = J.It(J.GetK(J.Get(self, N.stones, ref S[760]), id_177)); for (int it70 = 0; it70 < t70.n; it70++) { Val s_178 = t70.a[it70];
{ if (J.T(J.Get(s_178, N.broken, ref S[761]))) { _ = J.M(self, N.breakStone, ref S[762], s_178, true);
}
} } }
{ Arr t71 = J.It(J.M(self, N.kinds, ref S[763], id_177)); for (int it71 = 0; it71 < t71.n; it71++) { Val k_179 = t71.a[it71];
{ Val sh_180 = J.GetK(J.Get(self, N.shards, ref S[764]), string.Concat(J.S(id_177), "-", J.S(k_179)));
if ((J.T(J.GetK(J.Get(st_176, N.solved, ref S[765]), string.Concat("m-", J.S(J.Get(sh_180, N.id, ref S[766]))))) && !J.T(J.GetK(J.Get(st_176, N.shards, ref S[767]), J.Get(sh_180, N.id, ref S[768]))))) { _ = J.M(self, N.showShard, ref S[769], sh_180, M_world.P_145(id_177, 0d, 0d, 2.2d), true);
}
} } }
} } }
return default(Val);
}
public static Val Missions_22_win(Val self, Val id_181, Val k_182, Val at_183) { Val G_184 = J.Get(self, N.G, ref S[770]);
if (J.T(J.GetK(J.Get(J.Get(G_184, N.state, ref S[771]), N.solved, ref S[772]), string.Concat("m-", J.S(id_181), "-", J.S(k_182))))) { return default(Val);
}
_ = J.SetK(J.Get(J.Get(G_184, N.state, ref S[775]), N.solved, ref S[776]), string.Concat("m-", J.S(id_181), "-", J.S(k_182)), 1d);
_ = J.M(self, N.showShard, ref S[777], J.GetK(J.Get(self, N.shards, ref S[778]), string.Concat(J.S(id_181), "-", J.S(k_182))), J.M(J.M(J.Get(self, N.v, ref S[779]), N.copy, ref S[780], at_183), N.setY, ref S[781], (J.Yn(at_183, ref S[782]) + 1.8d)));
_ = J.M(J.Get(G_184, N.ui, ref S[783]), N.hint, ref S[784], "A sun shard", 4d);
_ = J.M(G_184, N.save, ref S[785]);
return default(Val);
}
public static Val Missions_22_rows(Val self, Val id_185) { Val ex_186 = J.M(J.M((J.T(out Val t73, J.GetK(J.Get(self, N.extras, ref S[786]), id_185)) ? t73 : J.A()), N.filter, ref S[787], J.F1((_45, e_191) => J.M(e_191, N.open, ref S[788]))), N.map, ref S[789], J.F1((_46, e_192) => J.O(L18, J.Get(e_192, N.name, ref S[790]), (J.T(J.M(self, N.done, ref S[791], id_185, J.Get(e_192, N.k, ref S[792]))) ? 1d : 0d), 1d)));
if ((!J.T(J.GetK(MISSIONS_13, id_185)) || !J.T(J.M(self, N.open, ref S[793], id_185)))) { return ex_186;
}
Val sky_187 = ((J.T(J.Get(J.GetK(MISSIONS_13, id_185), N.sky, ref S[794])) && J.T(J.Get(J.Get(J.Get(self, N.G, ref S[795]), N.state, ref S[796]), N.ray, ref S[797]))) ? J.A(J.O(L18, J.Get(J.GetK(MISSIONS_13, id_185), N.sky, ref S[798]), (J.T(J.M(self, N.done, ref S[799], id_185, "sky")) ? 1d : 0d), 1d)) : J.A());
Val t_188 = J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[800]), N.state, ref S[801]), N.missions, ref S[802]), N.tokens, ref S[803]), id_185);
Val s_189 = J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[804]), N.state, ref S[805]), N.missions, ref S[806]), N.stones, ref S[807]), id_185);
Val m_190 = J.GetK(MISSIONS_13, id_185);
return J.M(J.A(J.O(L18, J.Get(m_190, N.tokens, ref S[808]), (J.T(J.M(self, N.done, ref S[809], id_185, "tokens")) ? (Val)(8d) : J.M(t_188, N.reduce, ref S[810], J.F2((_47, a_193, c_194) => J.Add(a_193, c_194)), 0d)), 8d), J.O(L18, J.Get(m_190, N.chief, ref S[811]), (J.T(J.M(self, N.done, ref S[812], id_185, "chief")) ? 1d : 0d), 1d), J.O(L18, J.Get(m_190, N.stones, ref S[813]), (J.T(J.M(self, N.done, ref S[814], id_185, "stones")) ? (Val)(3d) : J.M(s_189, N.reduce, ref S[815], J.F2((_48, a_195, c_196) => J.Add(a_195, c_196)), 0d)), 3d)), N.concat, ref S[816], (J.T(J.Get(m_190, N.thief, ref S[817])) ? J.A(J.O(L18, J.Get(m_190, N.thief, ref S[818]), (J.T(J.M(self, N.done, ref S[819], id_185, "thief")) ? 1d : 0d), 1d)) : J.A()), sky_187, ex_186);
}
public static Val Missions_22_get_active(Val self) { Val c_197 = J.GetK(J.Get(self, N.chiefs, ref S[820]), J.Get(J.Get(self, N.G, ref S[821]), N.level, ref S[822]));
return (((J.T(c_197) && !J.T(J.Get(c_197, N.dead, ref S[823]))) && J.T(J.Get(c_197, N.awake, ref S[824]))) ? c_197 : Val.Null);
}
public static Val Missions_22_pound(Val self, Val p_198, Val r_199) { Val id_200 = default(Val);
id_200 = J.Get(J.Get(self, N.G, ref S[825]), N.level, ref S[826]);
if ((!J.T(J.GetK(J.Get(self, N.stones, ref S[827]), id_200)) || !J.T(J.M(self, N.open, ref S[828], id_200)))) { return default(Val);
}
_ = J.M(J.GetK(J.Get(self, N.stones, ref S[829]), id_200), N.forEach, ref S[830], J.F2((_51, s_201, i_202) => { if (((!J.T(J.Get(s_201, N.broken, ref S[831])) && (Lib.Hypot((J.Xn(J.Get(s_201, N.p, ref S[838]), ref S[839]) - J.Xn(p_198, ref S[840])), (J.Zn(J.Get(s_201, N.p, ref S[841]), ref S[842]) - J.Zn(p_198, ref S[843]))) < (J.N(r_199) * 0.75d))) && (Math.Abs((J.Yn(p_198, ref S[847]) - J.Yn(J.Get(s_201, N.p, ref S[848]), ref S[849]))) < 2.2d))) { _ = J.M(self, N.breakStone, ref S[850], s_201);
_ = J.SetK(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[855]), N.state, ref S[856]), N.missions, ref S[857]), N.stones, ref S[858]), id_200), i_202, 1d);
Val n_203 = J.M(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[859]), N.state, ref S[860]), N.missions, ref S[861]), N.stones, ref S[862]), id_200), N.reduce, ref S[863], J.F2((_52, a_204, c_205) => J.Add(a_204, c_205)), 0d);
if (J.Eq(n_203, (Val)(3d))) { _ = J.M(self, N.win, ref S[864], id_200, "stones", J.Get(s_201, N.p, ref S[865]));
} else { _ = J.M(J.Get(J.Get(self, N.G, ref S[866]), N.ui, ref S[867]), N.hint, ref S[868], string.Concat(J.S(J.Get(J.GetK(MISSIONS_13, id_200), N.stones, ref S[869])), " &nbsp; ", J.S(n_203), " / 3"), 4d);
}
_ = J.M(J.Get(self, N.G, ref S[870]), N.save, ref S[871]);
}
return default(Val);
}));
return default(Val);
}
public static Val Missions_22_updateSky(Val self, Val id_206, Val dt_207) { Val G_208 = default(Val);
Val k_209 = default(Val);
Val done_210 = default(Val);
bool met_211 = default(bool);
G_208 = J.Get(self, N.G, ref S[872]);
k_209 = J.GetK(J.Get(self, N.sky, ref S[873]), id_206);
done_210 = J.M(self, N.done, ref S[874], id_206, "sky");
met_211 = !!J.T(J.Get(J.Get(G_208, N.state, ref S[875]), N.ray, ref S[876]));
Val pl_212 = J.Get(J.Get(G_208, N.player, ref S[877]), N.pos, ref S[878]);
double LIMIT_213 = 45d;
_ = J.M(J.Get(k_209, N.rings, ref S[879]), N.forEach, ref S[880], J.F2((_54, g_216, i_217) => { _ = J.Set(J.Get(g_216, N.o, ref S[885]), N.visible, ref S[886], ((met_211 && !J.T(done_210)) && (J.T(J.Get(k_209, N.on, ref S[882])) ? J.Ge(i_217, J.Get(k_209, N.i, ref S[884])) : true)));
_ = J.Set(J.Get(J.Get(g_216, N.o, ref S[891]), N.material, ref S[892]), N.opacity, ref S[893], (J.T(J.Get(k_209, N.on, ref S[889])) ? (J.Eq(i_217, J.Get(k_209, N.i, ref S[890])) ? 0.95d : 0.25d) : (J.Eq(i_217, (Val)(0d)) ? 0.9d : 0.15d)));
_ = J.M(J.Get(J.Get(g_216, N.o, ref S[894]), N.scale, ref S[895]), N.setScalar, ref S[896], ((J.T(J.Get(k_209, N.on, ref S[897])) && J.Eq(i_217, J.Get(k_209, N.i, ref S[898]))) ? (1d + (Lib.Sin((J.N(J.Get(G_208, N.time, ref S[899])) * 6d)) * 0.05d)) : ((J.Eq(i_217, (Val)(0d)) && !J.T(J.Get(k_209, N.on, ref S[900]))) ? 1.2d : 0.85d)));
return default(Val);
}));
if ((J.T(done_210) || !met_211)) { return default(Val);
}
Val riding_214 = (J.NN(out Val t78, J.Get(G_208, N.ray, ref S[901])) ? J.Get(t78, N.riding, ref S[902]) : default(Val));
Val cur_215 = J.GetK(J.Get(k_209, N.rings, ref S[903]), (J.T(J.Get(k_209, N.on, ref S[904])) ? J.Get(k_209, N.i, ref S[905]) : (Val)(0d)));
if ((J.T(riding_214) && (J.N(J.M(J.Get(cur_215, N.p, ref S[913]), N.distanceTo, ref S[914], J.M(J.Get(self, N.v, ref S[915]), N.set, ref S[916], J.X(pl_212, ref S[917]), (J.Yn(pl_212, ref S[918]) + 0.6d), J.Z(pl_212, ref S[919])))) < 3.6d))) { if (!J.T(J.Get(k_209, N.on, ref S[920]))) { _ = J.Set(k_209, N.on, ref S[921], true);
_ = J.Set(k_209, N.i, ref S[922], 0d);
_ = J.Set(k_209, N.t, ref S[923], 0d);
_ = J.M(J.Get(G_208, N.ui, ref S[924]), N.banner, ref S[925], "a ring course", J.Get(J.GetK(MISSIONS_13, id_206), N.sky, ref S[926]), string.Concat(J.S(LIMIT_213), " seconds"));
}
_ = (J.N(J.Set(k_209, N.i, ref S[928], J.N(J.Get(k_209, N.i, ref S[927])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.Get(cur_215, N.p, ref S[929]), J.O(L5, 30d, 16765562d, 6d, 0.6d, 0.5d));
if ((J.N(J.Get(k_209, N.i, ref S[932])) >= J.Len(J.Get(k_209, N.rings, ref S[933])))) { _ = J.Set(k_209, N.on, ref S[934], false);
_ = J.M(self, N.win, ref S[935], id_206, "sky", J.Get(cur_215, N.p, ref S[936]));
return default(Val);
}
_ = J.M(J.Get(G_208, N.ui, ref S[937]), N.hint, ref S[938], string.Concat(new string[] { J.S(J.Get(k_209, N.i, ref S[939])), " / ", J.S(J.Len(J.Get(k_209, N.rings, ref S[940]))), " &nbsp; ", J.S(Math.Ceiling((LIMIT_213 - J.N(J.Get(k_209, N.t, ref S[941]))))), " s" }), 2d);
}
if (J.T(J.Get(k_209, N.on, ref S[942]))) { _ = J.Set(k_209, N.t, ref S[944], J.Add(J.Get(k_209, N.t, ref S[943]), dt_207));
if (((J.N(J.Get(k_209, N.t, ref S[946])) > LIMIT_213) || (!J.T(riding_214) && (J.N(J.Get(k_209, N.t, ref S[948])) > 2d)))) { _ = J.Set(k_209, N.on, ref S[949], false);
_ = M_audio.sfx_20((Val)("fall"), 1d);
_ = J.M(J.Get(G_208, N.ui, ref S[950]), N.hint, ref S[951], (J.T(riding_214) ? "Out of time. The first ring is waiting." : "The course ends when you leave Loft."), 4d);
}
}
return default(Val);
}
public static Val Missions_22_breakStone(Val self, Val s_218, Val quiet_219) { _ = J.Set(s_218, N.broken, ref S[952], true);
_ = J.Set(J.Get(s_218, N.o, ref S[954]), N.visible, ref S[955], false);
double i_220 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[956]), N.platforms, ref S[957]), N.indexOf, ref S[958], J.Get(J.Get(J.Get(s_218, N.o, ref S[959]), N.userData, ref S[960]), N.plat, ref S[961])));
if ((i_220 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[962]), N.platforms, ref S[963]), N.splice, ref S[964], i_220, 1d);
}
if (!J.T(quiet_219)) { _ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(J.Get(self, N.G, ref S[965]), N.shake, ref S[966], 0.3d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.v, ref S[967]), N.copy, ref S[968], J.Get(s_218, N.p, ref S[969])), N.setY, ref S[970], (J.Yn(J.Get(s_218, N.p, ref S[971]), ref S[972]) + 1d)), J.O(L5, 30d, 10131104d, 6d, 0.7d, 0.5d));
}
return default(Val);
}
public static Val Missions_22_update(Val self, Val dt_221) { Val G_222 = default(Val);
Val id_223 = default(Val);
Val st_224 = default(Val);
Val pl_226 = default(Val);
G_222 = J.Get(self, N.G, ref S[973]);
id_223 = J.Get(G_222, N.level, ref S[974]);
st_224 = J.Get(G_222, N.state, ref S[975]);
{ Arr t80 = J.Walk(J.Get(self, N.shards, ref S[976])); for (int it80 = 0; it80 < t80.n; it80++) { string k_228 = J.S(t80.a[it80]);
{ Val sh_229 = J.GetK(J.Get(self, N.shards, ref S[977]), k_228);
if ((!J.T(J.Get(sh_229, N.shown, ref S[978])) || J.T(J.GetK(J.Get(st_224, N.shards, ref S[979]), k_228)))) { continue;
}
_ = J.Set(J.Tmp(out Val t81, J.Get(J.Get(sh_229, N.o, ref S[980]), N.rotation, ref S[981])), N.y, ref S[983], (J.Yn(t81, ref S[982]) + (J.N(dt_221) * 2.6d)));
_ = J.Set(J.Get(J.Get(sh_229, N.o, ref S[989]), N.position, ref S[990]), N.y, ref S[991], (J.Yn(J.Get(sh_229, N.p, ref S[986]), ref S[987]) + (Lib.Sin((J.N(J.Get(G_222, N.time, ref S[988])) * 2d)) * 0.25d)));
Val pl_230 = J.Get(J.Get(G_222, N.player, ref S[992]), N.pos, ref S[993]);
if ((!J.T(J.Get(G_222, N.cut, ref S[994])) && (Lib.Hypot((J.Xn(pl_230, ref S[1007]) - J.Xn(J.Get(J.Get(sh_229, N.o, ref S[1008]), N.position, ref S[1009]), ref S[1010])), ((J.Yn(pl_230, ref S[1011]) + 1d) - J.Yn(J.Get(J.Get(sh_229, N.o, ref S[1012]), N.position, ref S[1013]), ref S[1014])), (J.Zn(pl_230, ref S[1015]) - J.Zn(J.Get(J.Get(sh_229, N.o, ref S[1016]), N.position, ref S[1017]), ref S[1018]))) < 1.8d))) { _ = J.SetK(J.Get(st_224, N.shards, ref S[1020]), k_228, 1d);
_ = J.Set(J.Get(sh_229, N.o, ref S[1022]), N.visible, ref S[1023], false);
_ = J.M(G_222, N.save, ref S[1024]);
_ = J.M(G_222, N.celebrate, ref S[1025], "Sun shard", J.Get(sh_229, N.name, ref S[1026]), string.Concat(J.S(J.M(self, N.count, ref S[1027])), " of ", J.S(J.M(self, N.total, ref S[1028]))));
}
} } }
if (!J.T(J.GetK(MISSIONS_13, id_223))) { return default(Val);
}
Val on_225 = J.M(self, N.open, ref S[1029], id_223);
{ Arr t85 = J.It(J.GetK(J.Get(self, N.tokens, ref S[1030]), id_223)); for (int it85 = 0; it85 < t85.n; it85++) { Val t_231 = t85.a[it85];
{ _ = J.Set(J.Get(t_231, N.o, ref S[1033]), N.visible, ref S[1034], (J.T(out Val t87, on_225) ? (Val)(!J.T(J.Get(t_231, N.got, ref S[1032]))) : t87));
} } }
if (!J.T(on_225)) { return default(Val);
}
if (((!J.T(J.GetK(J.Get(J.Get(st_224, N.missions, ref S[1035]), N.seen, ref S[1036]), id_223)) && !J.T(J.Get(G_222, N.cut, ref S[1037]))) && !J.Eq(J.Get(G_222, N.mode, ref S[1038]), (Val)("title")))) { _ = J.SetK(J.Get(J.Get(st_224, N.missions, ref S[1041]), N.seen, ref S[1042]), id_223, 1d);
_ = J.M(J.Get(G_222, N.ui, ref S[1043]), N.banner, ref S[1044], "three missions", (J.T(out Val t89, (J.NN(out Val t90, J.Get(G_222, N.isleName, ref S[1045])) ? J.CS(t90, G_222, id_223) : default(Val))) ? t89 : id_223), "Look for them on the list");
_ = J.M(G_222, N.save, ref S[1046]);
}
pl_226 = J.Get(J.Get(G_222, N.player, ref S[1047]), N.pos, ref S[1048]);
_ = J.M(J.GetK(J.Get(self, N.tokens, ref S[1049]), id_223), N.forEach, ref S[1050], J.F2((_57, t_232, i_233) => { if (J.T(J.Get(t_232, N.got, ref S[1051]))) { return default(Val);
}
_ = J.Set(J.Tmp(out Val t91, J.Get(J.Get(t_232, N.o, ref S[1052]), N.rotation, ref S[1053])), N.y, ref S[1055], (J.Yn(t91, ref S[1054]) + (J.N(dt_221) * 2.2d)));
_ = J.Set(J.Get(J.Get(t_232, N.o, ref S[1061]), N.position, ref S[1062]), N.y, ref S[1063], (J.Yn(J.Get(t_232, N.p, ref S[1058]), ref S[1059]) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_222, N.time, ref S[1060])) * 2.4d)), i_233))) * 0.15d)));
if ((Lib.Hypot((J.Xn(pl_226, ref S[1073]) - J.Xn(J.Get(t_232, N.p, ref S[1074]), ref S[1075])), ((J.Yn(pl_226, ref S[1076]) + 0.9d) - J.Yn(J.Get(t_232, N.p, ref S[1077]), ref S[1078])), (J.Zn(pl_226, ref S[1079]) - J.Zn(J.Get(t_232, N.p, ref S[1080]), ref S[1081]))) < 1.25d)) { _ = J.Set(t_232, N.got, ref S[1082], true);
_ = J.SetK(J.GetK(J.Get(J.Get(st_224, N.missions, ref S[1085]), N.tokens, ref S[1086]), id_223), i_233, 1d);
Val n_234 = J.M(J.GetK(J.Get(J.Get(st_224, N.missions, ref S[1087]), N.tokens, ref S[1088]), id_223), N.reduce, ref S[1089], J.F2((_58, a_235, c_236) => J.Add(a_235, c_236)), 0d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.Get(t_232, N.p, ref S[1090]), J.O(L5, 24d, J.Get(J.GetK(MISSIONS_13, id_223), N.col, ref S[1091]), 5d, 0.6d, 0.4d));
_ = J.M(J.Get(G_222, N.ui, ref S[1092]), N.hint, ref S[1093], string.Concat(J.S(J.Get(J.GetK(MISSIONS_13, id_223), N.tokens, ref S[1094])), " &nbsp; ", J.S(n_234), " / 8"), 3d);
if (J.Eq(n_234, (Val)(8d))) { _ = J.M(self, N.win, ref S[1095], id_223, "tokens", J.Get(t_232, N.p, ref S[1096]));
}
_ = J.M(G_222, N.save, ref S[1097]);
}
return default(Val);
}));
{ Arr t94 = J.It(J.GetK(J.Get(self, N.stones, ref S[1098]), id_223)); for (int it94 = 0; it94 < t94.n; it94++) { Val s_237 = t94.a[it94];
{ if (!J.T(J.Get(s_237, N.broken, ref S[1099]))) { _ = J.M(J.Get(J.Get(J.At(J.Get(J.Get(s_237, N.o, ref S[1100]), N.children, ref S[1101]), 2d), N.material, ref S[1102]), N.color, ref S[1103]), N.setHex, ref S[1104], (((Lib.Hypot((J.Xn(pl_226, ref S[1111]) - J.Xn(J.Get(s_237, N.p, ref S[1112]), ref S[1113])), (J.Zn(pl_226, ref S[1114]) - J.Zn(J.Get(s_237, N.p, ref S[1115]), ref S[1116]))) < 6d) && (Lib.Sin((J.N(J.Get(G_222, N.time, ref S[1118])) * 8d)) > 0d)) ? (Val)(16777215d) : J.Get(J.GetK(MISSIONS_13, id_223), N.col, ref S[1119])));
}
} } }
if (((!J.T(J.M(self, N.done, ref S[1120], id_223, "chief")) && !J.T(J.GetK(J.Get(self, N.chiefs, ref S[1121]), id_223))) && !J.T(J.Get(G_222, N.cut, ref S[1122])))) { Val c_238 = default(Val);
c_238 = J.SetK(J.Get(self, N.chiefs, ref S[1128]), id_223, J.New((Val)Chief_20, J.GetK(J.Get(self, N.chiefAt, ref S[1124]), id_223), J.Get(G_222, N.scene, ref S[1125]), id_223, J.M(J.Get(J.GetK(MISSIONS_13, id_223), N.chief, ref S[1126]), N.replace, ref S[1127], Lib.Regex(" (by|in|keeps).*", ""), "")));
_ = J.Set(c_238, N.awake, ref S[1129], false);
_ = J.M(J.Get(G_222, N.gloomlings, ref S[1130]), N.push, ref S[1131], c_238);
_ = J.Set(c_238, N.onDie, ref S[1134], J.F0((_59) => J.M(self, N.win, ref S[1132], id_223, "chief", J.Get(c_238, N.pos, ref S[1133]))));
}
Val c_227 = J.GetK(J.Get(self, N.chiefs, ref S[1135]), id_223);
if (((((J.T(c_227) && !J.T(J.Get(c_227, N.dead, ref S[1136]))) && !J.T(J.Get(c_227, N.awake, ref S[1137]))) && !J.T(J.Get(G_222, N.celeb, ref S[1138]))) && (Lib.Hypot((J.Xn(pl_226, ref S[1145]) - J.Xn(J.Get(c_227, N.pos, ref S[1146]), ref S[1147])), (J.Zn(pl_226, ref S[1148]) - J.Zn(J.Get(c_227, N.pos, ref S[1149]), ref S[1150]))) < 14d))) { _ = J.Set(c_227, N.awake, ref S[1151], true);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(J.Get(G_222, N.ui, ref S[1152]), N.banner, ref S[1153], "a chief stands its ground", J.Get(c_227, N.name, ref S[1154]), "Dodge its charge as it arrives");
}
if ((J.T(c_227) && !J.T(J.Get(c_227, N.awake, ref S[1155])))) { _ = J.Set(c_227, N.stun, ref S[1156], 1d);
}
if (((J.T(c_227) && J.T(J.Get(c_227, N.dead, ref S[1157]))) && !J.T(J.M(self, N.done, ref S[1158], id_223, "chief")))) { _ = J.M(self, N.win, ref S[1159], id_223, "chief", J.Get(c_227, N.pos, ref S[1160]));
}
if (J.T(J.GetK(J.Get(self, N.sky, ref S[1161]), id_223))) { _ = J.M(self, N.updateSky, ref S[1162], id_223, dt_221);
}
if ((J.T(J.Get(J.GetK(MISSIONS_13, id_223), N.thief, ref S[1163])) && !J.T(J.M(self, N.done, ref S[1164], id_223, "thief")))) { if (!J.T(J.Get(self, N.thief, ref S[1165]))) { _ = J.Set(self, N.thief, ref S[1167], J.New((Val)Thief_21, G_222, J.Get(self, N.perches, ref S[1166])));
}
if (J.Eq(J.M(J.Get(self, N.thief, ref S[1168]), N.update, ref S[1169], dt_221), (Val)("caught"))) { _ = M_audio.sfx_20((Val)("pop"), 1d);
_ = J.M(self, N.win, ref S[1170], id_223, "thief", J.Get(J.Get(self, N.thief, ref S[1171]), N.pos, ref S[1172]));
}
}
return default(Val);
}
}
}
