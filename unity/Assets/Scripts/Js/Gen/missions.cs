// Written by unity/tools/translate from src/missions.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_missions {
static readonly Site[] S = new Site[1199];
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
static readonly Lit L18 = new Lit(N.k, N.t, N.n, N.of);
public static Val MISSIONS_14;
public static Val ISLES_15;
public static Val v3_16;
public static double CHIEF_HP_17;
public static double CHIEF_ROUND_18;
public static double RING_V_19;
public static double RING_R_20;
public static readonly Cls Chief_21 = new Cls("Chief");
public static readonly Cls Thief_22 = new Cls("Thief");
public static readonly Cls Missions_24 = new Cls("Missions");
static Arr kept185;
static Arr kept186;
static Arr kept187;
static Arr kept188;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; MISSIONS_14 = default(Val); ISLES_15 = default(Val); v3_16 = default(Val); CHIEF_HP_17 = default(double); CHIEF_ROUND_18 = default(double); RING_V_19 = default(double); RING_R_20 = default(double); }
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
MISSIONS_14 = J.O(L0, J.O(L1, "Eight embers in high places", "The Ash Chief by the old mill", "Stamp on the humming stones", "ember", 16747066d, "heart", "Ride Loft through the ember rings"), J.O(L1, "Eight pearls along the water", "The Mire Chief in the reeds", "Three stones sunk in the mud", "pearl", 15267071d, "heart2", "Ride Loft through the mist rings"), J.O(L1, "Eight feathers on the wind", "The Cliff Chief keeps watch", "Stones the wind cannot move", "feather", 12578815d, "heart4", "Ride Loft round the windy crown"), J.O(L1, "Eight stars fallen on the moor", "The Dusk Chief in the deep dark", "Wake the sleeping stones", "star", 16773280d, "heart5", "Ride Loft under the stars"), J.O(L1, "Eight glass drops in the ash", "The Slag Chief on the black ridge", "Crack the cooling stones", "glass", 16738874d, "heart6", "Ride Loft over the lava"), J.O(L2, "Eight sparks over the spouts", "The Spout Chief among the fountains", "Stones between the fountains", "ember", 16756800d, "heart7"), J.O(L2, "Eight cinders adrift", "The Drift Chief on the far shore", "Stones on the pumice shore", "glass", 16765088d, "heart8"), J.O(L2, "Eight coals in the hollow", "The Hollow Chief under the nests", "Stones the cinderlings guard", "ember", 16730656d, "heart9"), J.O(L1, "Eight frost flowers", "The Frost Chief in the snow", "Stones frozen in the drifts", "flake", 13627647d, "heart10", "Ride Loft through the aurora"), J.O(L1, "Eight brass cogs", "The Gear Chief in the works", "Stones that keep time", "cog", 14725200d, "heart11", "Ride Loft round the towers"), J.O(L1, "Eight pearls in the shallows", "The Bubble Chief on the sand bar", "Stones under the coral", "star", 10152191d, "heart20", "Ride Loft over the bubbles"), J.O(L1, "Eight brass weights in the meadow", "The Teeter Chief by the windmill", "Stones under the hay", "star", 15253600d, "heart21", "Ride Loft over the scales"), J.O(L1, "Eight acorns in the canopy", "The Bough Chief among the roots", "Stones the roots have swallowed", "star", 8046698d, "heart31", "Ride Loft between the great trees"), J.O(L1, "Eight frost stars on the mere", "The Floe Chief by the needle", "Stones under the snow", "star", 12575990d, "heart34", "Ride Loft round the needle"), J.O(L1, "Eight bronze masks on the green", "The Green Chief by the maypoles", "Stones under the clover", "star", 15253600d, "heart33", "Ride Loft round the maypoles"), J.O(L1, "Eight brass pulleys on the moor", "The Crag Chief by the towers", "Stones the heather has swallowed", "star", 14205066d, "heart32", "Ride Loft between the towers"), J.O(L1, "Eight clay beads in the dale", "The Kiln Chief by the pits", "Stones the clay has swallowed", "star", 13662282d, "heart30", "Ride Loft round the chimneys"), J.O(L1, "Eight iron rivets on the moor", "The Rust Chief among the stones", "Stones the heather hides", "star", 8035032d, "heart29", "Ride Loft round the standing stones"), J.O(L1, "Eight brass tickets along the lines", "The Yard Chief among the sidings", "Stones in the ballast", "star", 13666896d, "heart28", "Ride Loft along the trestle"), J.O(L1, "Eight bells on the downs", "The Bell Chief by the walls", "Stones among the heather", "star", 15785120d, "heart27", "Ride Loft over the folds"), J.O(L1, "Eight drops in the high places", "The Sluice Chief on the terraces", "Stones in the stream beds", "star", 5943528d, "heart26", "Ride Loft down the falls"), J.O(L1, "Eight embers in the high places", "The Smoulder Chief in the stubble", "Stones under the ash", "star", 16742960d, "heart25", "Ride Loft over the burning heath"), J.O(L1, "Eight acorns from the tall places", "The Bramble Chief in the old wood", "Stones under the leaves", "star", 14721088d, "heart24", "Ride Loft through the four seasons"), J.O(L1, "Eight moonstones on the moor", "The Ring Chief by the standing stones", "Stones among the heather", "star", 12101887d, "heart23", "Ride Loft over the rings"), J.O(L1, "Eight bronze discs on the heath", "The Tumble Chief on the summit", "Stones in the heather", "star", 14196848d, "heart22", "Ride Loft round the hill"), J.O(L1, "Eight spore pearls", "The Cap Chief under the gills", "Stones grown over with moss", "star", 14196991d, "heart19", "Ride Loft over the caps"), J.O(L1, "Eight echoes of a lost song", "The Echo Chief in the mist", "Stones that hum back", "star", 10154200d, "heart18", "Ride Loft through the valley"), J.O(L1, "Eight shards of coloured glass", "The Prism Chief among the crystals", "Stones the crystals sing to", "star", 14731519d, "heart17", "Ride Loft round the crystals"), J.O(L1, "Eight sparks in the wind", "The Gale Chief on the moor", "Stones that hum before thunder", "star", 12572927d, "heart16", "Ride Loft through the storm"), J.O(L1, "Eight scarabs in the dunes", "The Sand Chief in the sinks", "Stones under the sand", "star", 16760928d, "heart15", "Ride Loft along the dunes"), J.O(L2, "Eight moonstones in the dust", "The Hollow Chief in the crater", "Stones that float", "star", 13162751d, "heart14"), J.O(L1, "Eight seeds in the canopy", "The Thorn Chief in the ferns", "Stones under the roots", "flake", 10157930d, "heart13", "Ride Loft over the canopy"), J.O(L3, "Eight shells above the tide line", "The Brine Chief on the beach", "Stones the sea buried", "pearl", 16763096d, "heart12", "Catch Nab, the gull thief", "Ride Loft over the breakers"));
ISLES_15 = Lib.Object_keys(MISSIONS_14);
v3_16 = (Val)new Three.Vector3();
CHIEF_HP_17 = 12d;
CHIEF_ROUND_18 = 4d;
RING_V_19 = 9.5d;
RING_R_20 = 12d;
Chief_21.Setup((Val)M_entities.Gloomling_69);
Chief_21.ctor = (Fn)J.F4(Chief_21_ctor).o;
Chief_21.Getter(N.round, J.F0(Chief_21_get_round));
Chief_21.Method(N.damage, J.F5(Chief_21_damage));
Chief_21.Method(N.freeze, J.F0(Chief_21_freeze));
Chief_21.Method(N.rise, J.F1(Chief_21_rise));
Chief_21.Method(N.landed, J.F0(Chief_21_landed));
Chief_21.Method(N.tumble, J.F2(Chief_21_tumble));
Chief_21.Method(N.again, J.F0(Chief_21_again));
Chief_21.Method(N.fight, J.F2(Chief_21_fight));
Chief_21.Method(N.update, J.F2(Chief_21_update));
Thief_22.Setup(default(Val));
Thief_22.ctor = (Fn)J.F2(Thief_22_ctor).o;
Thief_22.Method(N.hop, J.F0(Thief_22_hop));
Thief_22.Method(N.gust, J.F2(Thief_22_gust));
Thief_22.Method(N.update, J.F1(Thief_22_update));
Missions_24.Setup(default(Val));
Missions_24.ctor = (Fn)J.F1(Missions_24_ctor).o;
Missions_24.Method(N.token, J.F2(Missions_24_token));
Missions_24.Method(N.stone, J.F2(Missions_24_stone));
Missions_24.Method(N.shard, J.F2(Missions_24_shard));
Missions_24.Method(N.showShard, J.F3(Missions_24_showShard));
Missions_24.Method(N.extra, J.F4(Missions_24_extra));
Missions_24.Method(N.kinds, J.F1(Missions_24_kinds));
Missions_24.Method(N.gust, J.F2(Missions_24_gust));
Missions_24.Method(N.count, J.F0(Missions_24_count));
Missions_24.Method(N.total, J.F0(Missions_24_total));
Missions_24.Method(N.open, J.F1(Missions_24_open));
Missions_24.Method(N.done, J.F2(Missions_24_done));
Missions_24.Method(N.restore, J.F0(Missions_24_restore));
Missions_24.Method(N.win, J.F3(Missions_24_win));
Missions_24.Method(N.rows, J.F1(Missions_24_rows));
Missions_24.Getter(N.active, J.F0(Missions_24_get_active));
Missions_24.Method(N.pound, J.F2(Missions_24_pound));
Missions_24.Method(N.updateSky, J.F2(Missions_24_updateSky));
Missions_24.Method(N.breakStone, J.F2(Missions_24_breakStone));
Missions_24.Method(N.update, J.F1(Missions_24_update));
return default(Val);
}
public static Val Chief_21_ctor(Val self, Val pos_25, Val scene_26, Val isle_27, Val name_28) { _ = M_entities.Gloomling_69_ctor(self, pos_25, scene_26, isle_27);
_ = J.Set(self, N.name, ref S[0], name_28);
_ = J.Set(self, N.hp, ref S[2], J.Set(self, N.maxHp, ref S[1], CHIEF_HP_17));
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
_ = J.M(scene_26, N.add, ref S[36], J.Get(self, N.ring, ref S[37]));
_ = M_levels.placeNew_13(J.Get(self, N.ring, ref S[38]));
_ = J.Set(self, N.ringR, ref S[39], 0d);
return default(Val);
}
public static Val Chief_21_get_round(Val self) { return (Val)(Lib.Min(2d, Math.Floor(((J.Gn(self, N.maxHp, ref S[40]) - J.Gn(self, N.hp, ref S[41])) / CHIEF_ROUND_18))));
}
public static Val Chief_21_damage(Val self, Val n_29, Val from_30, Val G_31, Val knock_32, Val heavy_33) { if ((J.T(J.Get(self, N.dead, ref S[42])) || !J.T(J.Get(self, N.awake, ref S[43])))) { return (Val)(false);
}
bool open_34 = (J.Eq(J.Get(self, N.mode, ref S[44]), (Val)("down")) && (J.N(J.Get(self, N.open, ref S[46])) > 0d));
if (!open_34) { Val thrown_35 = (J.T(out Val t4, J.Get(self, N.thrown, ref S[47])) ? t4 : heavy_33);
_ = J.Set(self, N.thrown, ref S[48], false);
if (((J.T(thrown_35) && (J.Gn(self, N.throwCd, ref S[50]) <= 0d)) && !J.Eq(J.Get(self, N.mode, ref S[51]), (Val)("lunge")))) { _ = J.Set(self, N.throwCd, ref S[52], 9d);
_ = J.Set(self, N.left, ref S[53], 0d);
_ = J.M(self, N.tumble, ref S[54], G_31, false);
return (Val)(true);
}
_ = J.Set(self, N.hitT, ref S[55], 0.12d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = M_fx.burst_22(J.M(v3_16, N.set, ref S[56], J.X(J.Get(self, N.pos, ref S[57]), ref S[58]), (J.Yn(J.Get(self, N.pos, ref S[59]), ref S[60]) + 2d), J.Z(J.Get(self, N.pos, ref S[61]), ref S[62])), J.O(L5, 8d, 14673663d, 5d, 0.3d, 0.3d));
_ = J.M(G_31, N.hintOnce, ref S[63], "chief-hide", "Its thick hide blocks your attacks. Dodge when it charges, or get it to crash into something hard, and it'll fall on its back.", 9d);
return (Val)(false);
}
_ = (n_29 = (Val)(Lib.Min(Lib.Min(J.N(J.Add(n_29, (Val)(((J.Gn(self, N.soak, ref S[65]) > 0d) ? 1d : 0d)))), (CHIEF_ROUND_18 - J.N(J.Get(self, N.took, ref S[66])))), J.Gn(self, N.hp, ref S[67]))));
_ = J.Set(self, N.thrown, ref S[68], false);
if ((J.N(n_29) <= 0d)) { return (Val)(false);
}
_ = J.Set(self, N.took, ref S[70], J.Add(J.Get(self, N.took, ref S[69]), n_29));
_ = J.Set(self, N.hp, ref S[72], (J.Gn(self, N.hp, ref S[71]) - J.N(n_29)));
_ = J.Set(self, N.hitT, ref S[73], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = J.M(G_31, N.hitStop, ref S[74], ((J.Gn(self, N.hp, ref S[76]) <= 0d) ? 0.14d : 0.06d));
_ = J.M(G_31, N.shake, ref S[77], 0.25d);
_ = M_fx.burst_22(J.M(v3_16, N.set, ref S[78], J.X(J.Get(self, N.pos, ref S[79]), ref S[80]), (J.Yn(J.Get(self, N.pos, ref S[81]), ref S[82]) + 1.4d), J.Z(J.Get(self, N.pos, ref S[83]), ref S[84])), J.O(L5, 14d, 12165887d, 5d, 0.5d, 0.5d));
if ((J.Gn(self, N.hp, ref S[86]) <= 0d)) { _ = J.M(self, N.die, ref S[87], G_31, true);
} else if ((J.N(J.Get(self, N.took, ref S[89])) >= CHIEF_ROUND_18)) { _ = J.M(self, N.rise, ref S[90], G_31);
}

return (Val)(true);
}
public static Val Chief_21_freeze(Val self) { _ = J.Set(self, N.soak, ref S[91], 0d);
_ = J.Set(self, N.stun, ref S[93], Lib.Max(J.Gn(self, N.stun, ref S[92]), 0.8d));
_ = M_audio.sfx_20((Val)("ice"), 1d);
return default(Val);
}
public static Val Chief_21_rise(Val self, Val G_36) { _ = J.Set(self, N.open, ref S[94], 0d);
_ = J.Set(self, N.mode, ref S[95], "stalk");
_ = J.Set(self, N.atkCd, ref S[96], 1.6d);
_ = J.Set(self, N.leap, ref S[97], true);
_ = J.Set(self, N.air, ref S[98], true);
_ = J.M(J.Get(self, N.vel, ref S[99]), N.set, ref S[100], 0d, 13d, 0d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
if ((J.Eq(J.Get(self, N.round, ref S[101]), (Val)(1d)) && !J.T(J.Len(J.Get(self, N.helpers, ref S[102]))))) { { Arr t5 = (kept185 ??= J.It(J.A((-1d), 1d))); for (int it5 = 0; it5 < t5.n; it5++) { Val s_37 = t5.a[it5];
{ Val at_38 = J.M(J.Get(self, N.pos, ref S[103]), N.clone, ref S[104]);
_ = J.Set(at_38, N.x, ref S[106], (J.Xn(at_38, ref S[105]) + (J.N(s_37) * 5d)));
_ = J.Set(at_38, N.y, ref S[110], M_world.groundAt_143(J.Xn(at_38, ref S[107]), J.Zn(at_38, ref S[108]), (J.Yn(at_38, ref S[109]) + 6d)));
if ((J.Yn(at_38, ref S[112]) > (-100000000d))) { Val g_39 = J.New((Val)M_entities.Gloomling_69, at_38, J.Get(G_36, N.scene, ref S[113]), J.Get(self, N.isle, ref S[114]));
_ = J.M(J.Get(self, N.helpers, ref S[115]), N.push, ref S[116], g_39);
_ = J.M(J.Get(G_36, N.gloomlings, ref S[117]), N.push, ref S[118], g_39);
_ = M_fx.burst_22(at_38, J.O(L5, 24d, 6967216d, 5d, 0.6d, 0.6d));
}
} } }
}
return default(Val);
}
public static Val Chief_21_landed(Val self) { if (J.T(J.Get(self, N.leap, ref S[119]))) { _ = J.Set(self, N.leap, ref S[120], false);
_ = J.Set(self, N.boom, ref S[121], true);
} else if (J.T(J.Get(self, N.flung, ref S[122]))) { _ = J.Set(self, N.flung, ref S[123], false);
_ = J.Set(self, N.heave, ref S[124], true);
}

return default(Val);
}
public static Val Chief_21_tumble(Val self, Val G_40, Val perfect_41) { if ((J.T(perfect_41) && (J.N(J.Get(self, N.left, ref S[126])) > 0d))) { _ = J.M(self, N.again, ref S[127]);
return default(Val);
}
_ = M_entities.Gloomling_69_tumble(self, G_40, perfect_41);
_ = J.Set(self, N.open, ref S[128], (J.T(perfect_41) ? 3.4d : 2.8d));
_ = J.Set(self, N.took, ref S[129], 0d);
_ = J.Set(self, N.left, ref S[130], 0d);
_ = J.M(G_40, N.hintOnce, ref S[131], "chief-open", "It is on its back. Hit it with everything you have!", 5d);
return default(Val);
}
public static Val Chief_21_again(Val self) { _ = (J.N(J.Set(self, N.left, ref S[133], J.N(J.Get(self, N.left, ref S[132])) - 1d)) + 1d);
_ = J.Set(self, N.mode, ref S[134], "tell");
_ = J.Set(self, N.mt, ref S[135], 0.46d);
_ = J.Set(self, N.beaten, ref S[136], false);
_ = J.M(J.Get(self, N.lunge, ref S[137]), N.setLength, ref S[138], 1d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
return default(Val);
}
public static Val Chief_21_fight(Val self, Val dt_42, Val G_43) { Val was_44 = J.Get(self, N.mode, ref S[139]);
Val busy_45 = M_entities.Gloomling_69_fight(self, dt_42, G_43);
if ((J.Eq(J.Get(self, N.mode, ref S[140]), (Val)("tell")) && J.Eq(was_44, (Val)("stalk")))) { _ = J.Set(self, N.left, ref S[142], J.Get(self, N.round, ref S[141]));
}
if (((J.Eq(J.Get(self, N.mode, ref S[143]), (Val)("rest")) && J.Eq(was_44, (Val)("lunge"))) && (J.N(J.Get(self, N.left, ref S[145])) > 0d))) { _ = J.Set(G_43, N.gloomTurn, ref S[146], self);
_ = J.M(self, N.again, ref S[147]);
}
if ((((J.Eq(J.Get(self, N.mode, ref S[148]), (Val)("stalk")) && J.Eq(was_44, (Val)("down"))) && (J.N(J.Get(self, N.open, ref S[150])) <= 0d)) && !J.T(J.Get(self, N.leap, ref S[151])))) { _ = J.M(self, N.rise, ref S[152], G_43);
}
return busy_45;
}
public static Val Chief_21_update(Val self, Val dt_46, Val G_47) { if (J.T(J.Get(self, N.dead, ref S[153]))) { if (J.T(J.Get(J.Get(self, N.ring, ref S[154]), N.visible, ref S[155]))) { _ = J.Set(J.Get(self, N.ring, ref S[157]), N.visible, ref S[158], false);
}
{ Arr t7 = J.It(J.Get(self, N.helpers, ref S[159])); for (int it7 = 0; it7 < t7.n; it7++) { Val g_50 = t7.a[it7];
{ if (!J.T(J.Get(g_50, N.dead, ref S[160]))) { _ = J.M(g_50, N.die, ref S[161], G_47, true);
}
} } }
return default(Val);
}
_ = J.Set(self, N.throwCd, ref S[163], (J.Gn(self, N.throwCd, ref S[162]) - J.N(dt_46)));
if (((J.T(J.Get(self, N.air, ref S[164])) && !J.T(J.Get(self, N.leap, ref S[165]))) && (J.Yn(J.Get(self, N.vel, ref S[168]), ref S[169]) > 12d))) { _ = J.Set(self, N.flung, ref S[170], true);
}
_ = M_entities.Gloomling_69_update(self, dt_46, G_47);
Val p_48 = J.Get(self, N.pos, ref S[171]);
Val pl_49 = J.Get(G_47, N.player, ref S[172]);
if (J.T(J.Get(self, N.heave, ref S[173]))) { _ = J.Set(self, N.heave, ref S[174], false);
if ((J.Gn(self, N.throwCd, ref S[176]) <= 0d)) { _ = J.Set(self, N.throwCd, ref S[177], 9d);
_ = J.Set(self, N.left, ref S[178], 0d);
_ = J.M(self, N.tumble, ref S[179], G_47, false);
} else { _ = J.Set(self, N.boom, ref S[180], true);
}
}
if (J.T(J.Get(self, N.boom, ref S[181]))) { _ = J.Set(self, N.boom, ref S[182], false);
_ = J.Set(self, N.ringR, ref S[183], 1.5d);
_ = J.Set(J.Get(self, N.ring, ref S[185]), N.visible, ref S[186], true);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[187]), N.position, ref S[188]), N.set, ref S[189], J.X(p_48, ref S[190]), (J.Yn(p_48, ref S[191]) + 0.25d), J.Z(p_48, ref S[192]));
_ = J.Set(self, N.struck, ref S[193], false);
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = J.M(G_47, N.shake, ref S[194], 0.5d);
_ = M_fx.burst_22(J.M(v3_16, N.set, ref S[195], J.X(p_48, ref S[196]), (J.Yn(p_48, ref S[197]) + 0.2d), J.Z(p_48, ref S[198])), J.O(L6, 30d, 16756832d, 8d, 0.5d, 0.5d, true));
_ = J.M(G_47, N.hintOnce, ref S[199], "chief-ring", "Jump over the ring!", 4d);
}
if (J.T(J.Get(J.Get(self, N.ring, ref S[200]), N.visible, ref S[201]))) { _ = J.Set(self, N.ringR, ref S[203], (J.Gn(self, N.ringR, ref S[202]) + (RING_V_19 * J.N(dt_46))));
double R_51 = J.Gn(self, N.ringR, ref S[204]);
Val q_52 = J.Get(J.Get(self, N.ring, ref S[205]), N.position, ref S[206]);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[207]), N.scale, ref S[208]), N.setScalar, ref S[209], R_51);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[212]), N.material, ref S[213]), N.opacity, ref S[214], (0.85d * (1d - (R_51 / RING_R_20))));
double d_53 = Lib.Hypot((J.Xn(J.Get(pl_49, N.pos, ref S[215]), ref S[216]) - J.Xn(q_52, ref S[217])), (J.Zn(J.Get(pl_49, N.pos, ref S[218]), ref S[219]) - J.Zn(q_52, ref S[220])));
if ((((((!J.T(J.Get(self, N.struck, ref S[221])) && !J.T(J.Get(G_47, N.peace, ref S[222]))) && (Math.Abs((d_53 - R_51)) < 0.7d)) && ((J.Yn(J.Get(pl_49, N.pos, ref S[231]), ref S[232]) - M_world.groundAt_143(J.Xn(J.Get(pl_49, N.pos, ref S[233]), ref S[234]), J.Zn(J.Get(pl_49, N.pos, ref S[235]), ref S[236]), (J.Yn(J.Get(pl_49, N.pos, ref S[237]), ref S[238]) + 1d))) < 0.7d)) && (Math.Abs((J.Yn(J.Get(pl_49, N.pos, ref S[242]), ref S[243]) - J.Yn(q_52, ref S[244]))) < 3d)) && (J.Gn(pl_49, N.iframes, ref S[246]) <= 0d))) { _ = J.Set(self, N.struck, ref S[247], true);
_ = J.M(pl_49, N.hurt, ref S[248], q_52, G_47);
}
if ((R_51 > RING_R_20)) { _ = J.Set(J.Get(self, N.ring, ref S[250]), N.visible, ref S[251], false);
}
}
if (((J.T(J.Get(self, N.awake, ref S[252])) && (J.Gn(self, N.hp, ref S[255]) < J.Gn(self, N.maxHp, ref S[256]))) && (Lib.Hypot((J.Xn(J.Get(pl_49, N.pos, ref S[265]), ref S[266]) - J.Xn(J.Get(self, N.home, ref S[267]), ref S[268])), (J.Zn(J.Get(pl_49, N.pos, ref S[269]), ref S[270]) - J.Zn(J.Get(self, N.home, ref S[271]), ref S[272]))) > 42d))) { _ = J.Set(self, N.hp, ref S[274], J.Get(self, N.maxHp, ref S[273]));
_ = J.Set(self, N.mode, ref S[275], "roam");
_ = J.Set(self, N.awake, ref S[276], false);
{ Arr t11 = J.It(J.Get(self, N.helpers, ref S[277])); for (int it11 = 0; it11 < t11.n; it11++) { Val g_54 = t11.a[it11];
{ if (!J.T(J.Get(g_54, N.dead, ref S[278]))) { _ = J.Set(g_54, N.dead, ref S[279], true);
_ = J.Set(J.Get(g_54, N.obj, ref S[281]), N.visible, ref S[282], false);
}
} } }
_ = J.Set(J.Get(self, N.helpers, ref S[284]), N.length, ref S[285], 0d);
}
return default(Val);
}
public static Val Thief_22_ctor(Val self, Val G_55, Val perches_56) { Val g_57 = default(Val);
Val grey_59 = default(Val);
_ = J.Set(self, N.G, ref S[286], G_55);
_ = J.Set(self, N.perches, ref S[287], perches_56);
_ = J.Set(self, N.at, ref S[288], 0d);
_ = J.Set(self, N.pos, ref S[290], J.M(J.At(perches_56, 0d), N.clone, ref S[289]));
_ = J.Set(self, N.from, ref S[293], J.M(J.Get(self, N.pos, ref S[291]), N.clone, ref S[292]));
_ = J.Set(self, N.to, ref S[296], J.M(J.Get(self, N.pos, ref S[294]), N.clone, ref S[295]));
_ = J.Set(self, N.state, ref S[297], "perch");
_ = J.Set(self, N.t, ref S[298], 0d);
_ = J.Set(self, N.seen, ref S[299], false);
g_57 = (Val)new Three.Group();
Val white_58 = (Val)new Three.MeshLambertMaterial(J.O(L7, 15922422d));
grey_59 = (Val)new Three.MeshLambertMaterial(J.O(L7, 9082530d));
Val beak_60 = (Val)new Three.MeshLambertMaterial(J.O(L7, 15773744d));
Val body_61 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.5d, 10d, 8d), white_58);
_ = J.M(J.Get(body_61, N.scale, ref S[300]), N.set, ref S[301], 0.8d, 0.75d, 1.3d);
_ = J.Set(J.Get(body_61, N.position, ref S[303]), N.y, ref S[304], 0.55d);
_ = J.M(g_57, N.add, ref S[305], body_61);
Val head_62 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.3d, 10d, 8d), white_58);
_ = J.M(J.Get(head_62, N.position, ref S[306]), N.set, ref S[307], 0d, 0.95d, 0.5d);
_ = J.M(g_57, N.add, ref S[308], head_62);
Val b_63 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.09d, 0.42d, 6d), beak_60);
_ = J.Set(J.Get(b_63, N.rotation, ref S[310]), N.x, ref S[311], (Math.PI / 2d));
_ = J.M(J.Get(b_63, N.position, ref S[312]), N.set, ref S[313], 0d, 0.9d, 0.86d);
_ = J.M(g_57, N.add, ref S[314], b_63);
{ Arr t16 = (kept186 ??= J.It(J.A((-1d), 1d))); for (int it16 = 0; it16 < t16.n; it16++) { Val sx_66 = t16.a[it16];
{ Val e_67 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.06d, 6d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L7, 1052688d)));
_ = J.M(J.Get(e_67, N.position, ref S[315]), N.set, ref S[316], (J.N(sx_66) * 0.17d), 1.02d, 0.68d);
_ = J.M(g_57, N.add, ref S[317], e_67);
} } }
Val cap_64 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.31d, 10d, 6d, 0d, 6.283d, 0d, 1.2d), (Val)new Three.MeshLambertMaterial(J.O(L7, 2763316d)));
_ = J.M(J.Get(cap_64, N.position, ref S[318]), N.set, ref S[319], 0d, 0.98d, 0.48d);
_ = J.Set(J.Get(cap_64, N.rotation, ref S[321]), N.x, ref S[322], (-0.4d));
_ = J.M(g_57, N.add, ref S[323], cap_64);
_ = J.Set(self, N.wings, ref S[330], J.M(J.A((-1d), 1d), N.map, ref S[324], J.F1((_12, sx_68) => { Val w_69 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.3d, 0.06d, 0.5d), grey_59);
_ = J.M(J.Get(w_69, N.geometry, ref S[325]), N.translate, ref S[326], (J.N(sx_68) * 0.65d), 0d, 0d);
_ = J.M(J.Get(w_69, N.position, ref S[327]), N.set, ref S[328], (J.N(sx_68) * 0.3d), 0.7d, 0d);
_ = J.M(g_57, N.add, ref S[329], w_69);
return w_69;
})));
Val loot_65 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.22d), (Val)new Three.MeshBasicMaterial(J.O(L7, 16765530d)));
_ = J.M(J.Get(loot_65, N.position, ref S[331]), N.set, ref S[332], 0d, 0.78d, 1.05d);
_ = J.M(g_57, N.add, ref S[333], loot_65);
_ = J.Set(self, N.loot, ref S[334], loot_65);
_ = J.M(J.Get(g_57, N.scale, ref S[335]), N.setScalar, ref S[336], 1.3d);
_ = J.M(J.Get(g_57, N.position, ref S[337]), N.copy, ref S[338], J.Get(self, N.pos, ref S[339]));
_ = J.M(J.Get(G_55, N.scene, ref S[340]), N.add, ref S[341], g_57);
_ = M_levels.placeNew_13(g_57);
_ = J.Set(J.Get(g_57, N.userData, ref S[343]), N.level, ref S[344], "tide");
_ = J.Set(self, N.o, ref S[345], g_57);
return default(Val);
}
public static Val Thief_22_hop(Val self) { Val pl_70 = J.Get(J.Get(J.Get(self, N.G, ref S[346]), N.player, ref S[347]), N.pos, ref S[348]);
double best_71 = (-1d);
double bd_72 = (-1d);
{ double k_73 = 1d;
for (; (k_73 <= 3d); k_73++) { { double i_74 = (J.N(J.Add(J.Get(self, N.at, ref S[349]), (Val)(k_73))) % J.Len(J.Get(self, N.perches, ref S[350])));
Val q_75 = J.At(J.Get(self, N.perches, ref S[351]), i_74);
double d_76 = Lib.Hypot((J.Xn(q_75, ref S[352]) - J.Xn(pl_70, ref S[353])), (J.Zn(q_75, ref S[354]) - J.Zn(pl_70, ref S[355])));
if ((d_76 > bd_72)) { _ = (bd_72 = d_76);
_ = (best_71 = i_74);
}
} } }
_ = J.Set(self, N.at, ref S[356], best_71);
_ = J.M(J.Get(self, N.from, ref S[357]), N.copy, ref S[358], J.Get(self, N.pos, ref S[359]));
_ = J.M(J.Get(self, N.to, ref S[360]), N.copy, ref S[361], J.At(J.Get(self, N.perches, ref S[362]), best_71));
_ = J.Set(self, N.state, ref S[363], "fly");
_ = J.Set(self, N.t, ref S[364], 0d);
_ = J.Set(self, N.dur, ref S[368], Lib.Max(1.2d, (J.N(J.M(J.Get(self, N.from, ref S[365]), N.distanceTo, ref S[366], J.Get(self, N.to, ref S[367]))) / 10d)));
_ = M_audio.sfx_20((Val)("gust"), 0.5d);
return default(Val);
}
public static Val Thief_22_gust(Val self, Val pl_77, Val f_78) { if ((J.Eq(J.Get(self, N.state, ref S[369]), (Val)("dazed")) || J.Eq(J.Get(self, N.state, ref S[370]), (Val)("caught")))) { return (Val)(false);
}
double dx_79 = (J.Xn(J.Get(self, N.pos, ref S[371]), ref S[372]) - J.Xn(J.Get(pl_77, N.pos, ref S[373]), ref S[374]));
double dz_80 = (J.Zn(J.Get(self, N.pos, ref S[375]), ref S[376]) - J.Zn(J.Get(pl_77, N.pos, ref S[377]), ref S[378]));
double d_81 = Lib.Hypot(dx_79, dz_80);
if ((((d_81 > 14d) || (Math.Abs((J.Yn(J.Get(self, N.pos, ref S[383]), ref S[384]) - J.Yn(J.Get(pl_77, N.pos, ref S[385]), ref S[386]))) > 8d)) || ((((dx_79 * J.Xn(f_78, ref S[389])) + (dz_80 * J.Zn(f_78, ref S[390]))) / d_81) < 0.6d))) { return (Val)(false);
}
_ = J.Set(self, N.state, ref S[391], "fall");
_ = J.Set(self, N.t, ref S[392], 0d);
_ = J.M(J.Get(self, N.from, ref S[393]), N.copy, ref S[394], J.Get(self, N.pos, ref S[395]));
_ = J.M(J.M(J.Get(self, N.to, ref S[396]), N.copy, ref S[397], J.Get(self, N.pos, ref S[398])), N.addScaledVector, ref S[399], f_78, 2.5d);
_ = J.Set(J.Get(self, N.to, ref S[409]), N.y, ref S[410], J.M(J.Get(self, N.G, ref S[401]), N.groundAt, ref S[402], J.X(J.Get(self, N.to, ref S[403]), ref S[404]), J.Z(J.Get(self, N.to, ref S[405]), ref S[406]), (J.Yn(J.Get(self, N.pos, ref S[407]), ref S[408]) + 1d)));
_ = M_audio.sfx_20((Val)("hit"), 1d);
return (Val)(true);
}
public static Val Thief_22_update(Val self, Val dt_82) { Val G_83 = J.Get(self, N.G, ref S[411]);
Val pl_84 = J.Get(J.Get(G_83, N.player, ref S[412]), N.pos, ref S[413]);
Val o_85 = J.Get(self, N.o, ref S[414]);
_ = J.Set(self, N.t, ref S[416], J.Add(J.Get(self, N.t, ref S[415]), dt_82));
double d_86 = Lib.Hypot((J.Xn(pl_84, ref S[417]) - J.Xn(J.Get(self, N.pos, ref S[418]), ref S[419])), (J.Zn(pl_84, ref S[420]) - J.Zn(J.Get(self, N.pos, ref S[421]), ref S[422])));
if ((!J.T(J.Get(self, N.seen, ref S[423])) && (d_86 < 18d))) { _ = J.Set(self, N.seen, ref S[424], true);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(J.Get(G_83, N.ui, ref S[425]), N.banner, ref S[426], "a thief!", "Nab the gull", "It has a sun shard");
}
if (J.Eq(J.Get(self, N.state, ref S[427]), (Val)("perch"))) { if (((d_86 < 8.5d) && J.T(J.Get(self, N.seen, ref S[428])))) { _ = J.M(self, N.hop, ref S[429]);
}
_ = J.M(J.Get(self, N.wings, ref S[430]), N.forEach, ref S[431], J.F2((_16, w_87, j_88) => (Val)(J.Set(J.Get(w_87, N.rotation, ref S[433]), N.z, ref S[434], ((J.T(j_88) ? (-1d) : 1d) * 0.1d)))));
} else if (J.Eq(J.Get(self, N.state, ref S[435]), (Val)("fly"))) { double u_89 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[436])) / J.Gn(self, N.dur, ref S[437])));
_ = J.M(J.Get(self, N.pos, ref S[438]), N.lerpVectors, ref S[439], J.Get(self, N.from, ref S[440]), J.Get(self, N.to, ref S[441]), u_89);
_ = J.Set(J.Tmp(out Val t21, J.Get(self, N.pos, ref S[442])), N.y, ref S[444], (J.Yn(t21, ref S[443]) + (Lib.Sin((u_89 * Math.PI)) * 5d)));
_ = J.Set(J.Get(o_85, N.rotation, ref S[454]), N.y, ref S[455], Lib.Atan2((J.Xn(J.Get(self, N.to, ref S[446]), ref S[447]) - J.Xn(J.Get(self, N.from, ref S[448]), ref S[449])), (J.Zn(J.Get(self, N.to, ref S[450]), ref S[451]) - J.Zn(J.Get(self, N.from, ref S[452]), ref S[453]))));
_ = J.M(J.Get(self, N.wings, ref S[456]), N.forEach, ref S[457], J.F2((_17, w_90, j_91) => (Val)(J.Set(J.Get(w_90, N.rotation, ref S[460]), N.z, ref S[461], (((J.T(j_91) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[459])) * 14d))) * 0.7d)))));
if ((u_89 >= 1d)) { _ = J.Set(self, N.state, ref S[462], "perch");
_ = J.Set(self, N.t, ref S[463], 0d);
}
} else if (J.Eq(J.Get(self, N.state, ref S[464]), (Val)("fall"))) { double u_92 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[465])) / 0.6d));
_ = J.M(J.Get(self, N.pos, ref S[466]), N.lerpVectors, ref S[467], J.Get(self, N.from, ref S[468]), J.Get(self, N.to, ref S[469]), u_92);
_ = J.Set(J.Get(o_85, N.rotation, ref S[471]), N.z, ref S[472], (u_92 * 1.4d));
if ((u_92 >= 1d)) { _ = J.Set(self, N.state, ref S[473], "dazed");
_ = J.Set(self, N.t, ref S[474], 0d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[475]), J.O(L5, 16d, 16777215d, 3d, 0.6d, 0.3d));
}
} else if (J.Eq(J.Get(self, N.state, ref S[476]), (Val)("dazed"))) { _ = J.Set(J.Get(o_85, N.rotation, ref S[478]), N.z, ref S[479], 1.4d);
if ((Lib.Random() < (J.N(dt_82) * 6d))) { _ = M_fx.burst_22((J.T(J.Get(self, N.v, ref S[480])) ? J.M(J.M(J.Get(self, N.v, ref S[481]), N.copy, ref S[482], J.Get(self, N.pos, ref S[483])), N.setY, ref S[484], (J.Yn(J.Get(self, N.pos, ref S[485]), ref S[486]) + 1.4d)) : J.Set(self, N.v, ref S[489], J.M(J.Get(self, N.pos, ref S[487]), N.clone, ref S[488]))), J.O(L5, 1d, 16773280d, 1d, 0.5d, 0.25d));
}
if (((d_86 < 1.8d) && (Math.Abs((J.Yn(pl_84, ref S[493]) - J.Yn(J.Get(self, N.pos, ref S[494]), ref S[495]))) < 2d))) { _ = J.Set(self, N.state, ref S[496], "caught");
_ = J.Set(self, N.t, ref S[497], 0d);
_ = J.Set(J.Get(self, N.loot, ref S[499]), N.visible, ref S[500], false);
return (Val)("caught");
}
if ((J.N(J.Get(self, N.t, ref S[502])) > 4.5d)) { _ = J.Set(J.Get(o_85, N.rotation, ref S[504]), N.z, ref S[505], 0d);
_ = J.M(self, N.hop, ref S[506]);
}
} else if (J.Eq(J.Get(self, N.state, ref S[507]), (Val)("caught"))) { _ = J.Set(J.Tmp(out Val t28, J.Get(self, N.pos, ref S[508])), N.y, ref S[510], (J.Yn(t28, ref S[509]) + (J.N(dt_82) * 6d)));
_ = J.M(J.Get(self, N.wings, ref S[511]), N.forEach, ref S[512], J.F2((_18, w_93, j_94) => (Val)(J.Set(J.Get(w_93, N.rotation, ref S[515]), N.z, ref S[516], (((J.T(j_94) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[514])) * 16d))) * 0.7d)))));
_ = J.Set(J.Get(o_85, N.rotation, ref S[518]), N.z, ref S[519], 0d);
if ((J.N(J.Get(self, N.t, ref S[521])) > 3d)) { _ = J.Set(o_85, N.visible, ref S[522], false);
_ = J.Set(self, N.state, ref S[523], "gone");
}
}




_ = J.M(J.Get(o_85, N.position, ref S[524]), N.copy, ref S[525], J.Get(self, N.pos, ref S[526]));
return Val.Null;
}
public static Val Missions_24_ctor(Val self, Val G_105) { _ = J.Set(self, N.G, ref S[527], G_105);
Val s_106 = J.Get(G_105, N.scene, ref S[528]);
Val st_107 = J.Get(G_105, N.state, ref S[529]);
_ = J.Set(st_107, N.missions, ref S[531], (J.T(out Val t31, J.Get(st_107, N.missions, ref S[530])) ? t31 : (Val)J.O0()));
Val M_108 = J.Get(st_107, N.missions, ref S[532]);
{ Arr t32 = (kept187 ??= J.It(J.A("tokens", "chief", "stones", "seen"))); for (int it32 = 0; it32 < t32.n; it32++) { Val k_109 = t32.a[it32];
{ _ = J.SetK(M_108, k_109, (J.T(out Val t33, J.GetK(M_108, k_109)) ? t33 : (Val)J.O0()));
} } }
_ = J.Set(self, N.tokens, ref S[533], (Val)J.O0());
_ = J.Set(self, N.stones, ref S[534], (Val)J.O0());
_ = J.Set(self, N.sky, ref S[535], (Val)J.O0());
_ = J.Set(self, N.extras, ref S[536], (Val)J.O0());
_ = J.Set(self, N.chiefs, ref S[537], (Val)J.O0());
_ = J.Set(self, N.chiefAt, ref S[538], (Val)J.O0());
_ = J.Set(self, N.shards, ref S[539], (Val)J.O0());
{ Arr t34 = J.It(ISLES_15); for (int it34 = 0; it34 < t34.n; it34++) { Val id_110 = t34.a[it34];
{ Val isl_111 = default(Val);
Val R_112 = default(Val);
Val r_113 = default(Val);
Val m_114 = default(Val);
isl_111 = J.M(M_world.ISLANDS_127, N.find, ref S[540], J.F1((_20, i_117) => (Val)(J.Eq(J.Get(i_117, N.id, ref S[541]), id_110))));
R_112 = J.Get(isl_111, N.R, ref S[542]);
r_113 = M_world.rng_19((9000d + (J.N(J.Get(isl_111, N.seed, ref S[543])) * 31d)));
m_114 = J.GetK(MISSIONS_14, id_110);
bool ok_115(Val p_118) => ((((!J.T((J.NN(out Val t35, J.Get(G_105, N.dune, ref S[544])) ? J.M(t35, N.pitAt, ref S[545], J.X(p_118, ref S[546]), J.Z(p_118, ref S[547])) : default(Val))) && !J.T(J.M(J.Get(G_105, N.platforms, ref S[548]), N.some, ref S[549], J.F1((_22, q_119) => (J.T(out Val t36, J.Get(q_119, N.solid, ref S[550])) ? (Val)((Lib.Hypot((J.Xn(p_118, ref S[556]) - J.Xn(q_119, ref S[557])), (J.Zn(p_118, ref S[558]) - J.Zn(q_119, ref S[559]))) < (J.Gn(q_119, N.r, ref S[560]) + 1.2d))) : t36))))) && (!J.T(J.Get(G_105, N.cinder, ref S[561])) || !J.T(J.Len(J.M(J.Get(G_105, N.cinder, ref S[562]), N.cellsNear, ref S[563], J.X(p_118, ref S[564]), J.Z(p_118, ref S[565]), 2.6d))))) && (!J.Eq(id_110, (Val)("tide")) || (J.Yn(p_118, ref S[569]) > J.N(J.Add(J.Add(J.Get(isl_111, N.cy, ref S[570]), J.Get(M_world.TSEA_70, N.high, ref S[571])), (Val)(0.6d)))))) && !J.T((J.NN(out Val t37, J.Get(isl_111, N.wet, ref S[572])) ? J.CS(t37, isl_111, ((J.Xn(p_118, ref S[573]) - J.Gn(isl_111, N.cx, ref S[574])) / J.N((J.T(out Val t38, J.Get(isl_111, N.S, ref S[575])) ? t38 : (Val)(1d)))), ((J.Zn(p_118, ref S[576]) - J.Gn(isl_111, N.cz, ref S[577])) / J.N((J.T(out Val t39, J.Get(isl_111, N.S, ref S[578])) ? t39 : (Val)(1d))))) : default(Val))));
Val spot_116(double minR_120, double maxR_121, double up_122) { { double k_123 = 0d;
for (; (k_123 < 90d); k_123++) { { double a_124 = (J.N(J.C(r_113)) * 6.283d);
double d_125 = (J.N(R_112) * (minR_120 + (J.N(J.C(r_113)) * (maxR_121 - minR_120))));
Val p_126 = M_world.P_146(id_110, (Lib.Cos(a_124) * d_125), (Lib.Sin(a_124) * d_125), up_122);
Val q_127 = M_world.surfaceAt_136(J.X(p_126, ref S[579]), J.Z(p_126, ref S[580]));
if ((((J.T(q_127) && J.Eq(J.Get(q_127, N.id, ref S[581]), id_110)) && (Math.Abs(((J.Yn(q_127, ref S[584]) + up_122) - J.Yn(p_126, ref S[585]))) < 0.2d)) && ok_115(q_127))) { return p_126;
}
} } }
return M_world.P_146(id_110, 0d, 0d, up_122);
}
_ = J.SetK(J.Get(M_108, N.tokens, ref S[588]), id_110, (J.T(out Val t41, J.GetK(J.Get(M_108, N.tokens, ref S[587]), id_110)) ? t41 : J.A(0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d)));
_ = J.SetK(J.Get(M_108, N.stones, ref S[591]), id_110, (J.T(out Val t43, J.GetK(J.Get(M_108, N.stones, ref S[590]), id_110)) ? t43 : J.A(0d, 0d, 0d)));
_ = J.SetK(J.Get(self, N.tokens, ref S[602]), id_110, J.M(J.GetK(J.Get(M_108, N.tokens, ref S[593]), id_110), N.map, ref S[594], J.F2((_24, got_128, i_129) => { Val p_130 = spot_116(0.2d, 0.82d, ((J.N(i_129) < 3d) ? 2.5d : 1d));
Val w_131 = M_world.lakeAt_144(J.Xn(p_130, ref S[595]), J.Zn(p_130, ref S[596]), true);
if (J.T(w_131)) { _ = J.Set(p_130, N.y, ref S[599], Lib.Max(J.Yn(p_130, ref S[597]), (J.Yn(w_131, ref S[598]) + 1d)));
}
Val o_132 = J.M(self, N.token, ref S[600], m_114, p_130);
_ = J.Set(o_132, N.visible, ref S[601], false);
return J.O(L8, p_130, o_132, !!J.T(got_128));
})));
_ = J.SetK(J.Get(self, N.stones, ref S[607]), id_110, J.M(J.GetK(J.Get(M_108, N.stones, ref S[604]), id_110), N.map, ref S[605], J.F2((_25, b_133, i_134) => { Val p_135 = spot_116(0.25d, 0.75d, 0d);
_ = ashore_23(p_135);
Val o_136 = J.M(self, N.stone, ref S[606], m_114, p_135);
return J.O(L9, p_135, o_136, !!J.T(b_133));
})));
_ = J.SetK(J.Get(self, N.chiefAt, ref S[609]), id_110, spot_116(0.3d, 0.6d, 0d));
{ Arr t47 = J.It(J.M(self, N.kinds, ref S[610], id_110)); for (int it47 = 0; it47 < t47.n; it47++) { Val k_137 = t47.a[it47];
{ _ = J.SetK(J.Get(self, N.shards, ref S[613]), string.Concat(J.S(id_110), "-", J.S(k_137)), J.M(self, N.shard, ref S[612], id_110, k_137));
} } }
if (J.T(J.Get(m_114, N.sky, ref S[614]))) { double a0_139 = default(double);
double dir_140 = default(double);
Val ringMat_138() => (Val)new Three.MeshBasicMaterial(J.O(L10, 16765562d, true, 0.3d, Three.AdditiveBlending, false));
a0_139 = (J.N(J.C(r_113)) * 6.283d);
dir_140 = ((J.N(J.C(r_113)) < 0.5d) ? 1d : (-1d));
_ = J.SetK(J.Get(self, N.sky, ref S[635]), id_110, J.O(L11, false, 0d, 0d, Lib.Array_from(J.O(L12, 10d), J.F2((_27, __141, k_142) => { double a_143 = (a0_139 + (((dir_140 * J.N(k_142)) / 10d) * 6.283d));
double rr_144 = ((J.N(R_112) * J.N((J.T(out Val t50, J.Get(isl_111, N.S, ref S[616])) ? t50 : (Val)(1d)))) * (0.45d + (0.2d * Lib.Sin((J.N(k_142) * 1.7d)))));
Val p_145 = (Val)new Three.Vector3((J.Gn(isl_111, N.cx, ref S[617]) + (Lib.Cos(a_143) * rr_144)), (((J.Gn(isl_111, N.cy, ref S[618]) + 15d) + (9d * Lib.Sin(((J.N(k_142) * 0.9d) + 1d)))) + (J.N(J.C(r_113)) * 3d)), (J.Gn(isl_111, N.cz, ref S[619]) + (Lib.Sin(a_143) * rr_144)));
Val o_146 = (Val)new Three.Mesh((J.T(out Val t51, J.Get(self, N.ringGeo, ref S[620])) ? t51 : J.Set(self, N.ringGeo, ref S[621], (Val)new Three.TorusGeometry(3.2d, 0.28d, 8d, 36d))), ringMat_138());
_ = J.M(J.Get(o_146, N.position, ref S[622]), N.copy, ref S[623], p_145);
_ = J.M(o_146, N.lookAt, ref S[624], (J.Gn(isl_111, N.cx, ref S[625]) + (Lib.Cos((a_143 + (dir_140 * 0.3d))) * rr_144)), J.Y(p_145, ref S[626]), (J.Gn(isl_111, N.cz, ref S[627]) + (Lib.Sin((a_143 + (dir_140 * 0.3d))) * rr_144)));
_ = J.Set(J.Get(o_146, N.userData, ref S[629]), N.level, ref S[630], id_110);
_ = J.M(J.Get(J.Get(self, N.G, ref S[631]), N.scene, ref S[632]), N.add, ref S[633], o_146);
_ = M_levels.placeNew_13(o_146);
_ = J.Set(o_146, N.visible, ref S[634], false);
return J.O(L13, p_145, o_146);
}))));
}
if (J.T(J.Get(m_114, N.thief, ref S[636]))) { _ = J.Set(self, N.perches, ref S[646], J.M(Lib.Array_from(J.O(L12, 9d), J.F2((_28, __147, i_148) => spot_116((0.3d + ((J.N(i_148) % 3d) * 0.17d)), (0.4d + ((J.N(i_148) % 3d) * 0.17d)), 0.05d))), N.sort, ref S[637], J.F2((_29, a_149, b_150) => (Val)((Lib.Atan2((J.Zn(a_149, ref S[638]) - J.Gn(isl_111, N.cz, ref S[639])), (J.Xn(a_149, ref S[640]) - J.Gn(isl_111, N.cx, ref S[641]))) - Lib.Atan2((J.Zn(b_150, ref S[642]) - J.Gn(isl_111, N.cz, ref S[643])), (J.Xn(b_150, ref S[644]) - J.Gn(isl_111, N.cx, ref S[645]))))))));
}
} } }
_ = J.Set(st_107, N.shards, ref S[648], (J.T(out Val t53, J.Get(st_107, N.shards, ref S[647])) ? t53 : (Val)J.O0()));
_ = J.Set(self, N.gate, ref S[649], M_voyage.SUN_GATE_15);
_ = J.Set(self, N.v, ref S[650], (Val)new Three.Vector3());
return default(Val);
}
public static Val Missions_24_token(Val self, Val m_151, Val p_152) { Val g_153 = (Val)new Three.Group();
Val mat_154 = (Val)new Three.MeshBasicMaterial(J.O(L7, J.Get(m_151, N.col, ref S[651])));
Val geo_155 = (J.Eq(J.Get(m_151, N.tok, ref S[652]), (Val)("cog")) ? (Val)new Three.TorusGeometry(0.26d, 0.1d, 5d, 8d) : (J.Eq(J.Get(m_151, N.tok, ref S[653]), (Val)("flake")) ? (Val)new Three.OctahedronGeometry(0.34d, 0d) : (J.Eq(J.Get(m_151, N.tok, ref S[654]), (Val)("glass")) ? (Val)new Three.ConeGeometry(0.22d, 0.6d, 5d) : (J.Eq(J.Get(m_151, N.tok, ref S[655]), (Val)("feather")) ? (Val)new Three.ConeGeometry(0.14d, 0.75d, 6d) : (J.Eq(J.Get(m_151, N.tok, ref S[656]), (Val)("star")) ? (Val)new Three.OctahedronGeometry(0.32d) : (J.Eq(J.Get(m_151, N.tok, ref S[657]), (Val)("pearl")) ? (Val)new Three.SphereGeometry(0.27d, 12d, 8d) : (Val)new Three.TetrahedronGeometry(0.34d)))))));
Val mesh_156 = (Val)new Three.Mesh(geo_155, mat_154);
_ = J.M(g_153, N.add, ref S[658], mesh_156);
Val rim_157 = (Val)new Three.Mesh(geo_155, (Val)new Three.MeshBasicMaterial(J.O(L14, 2365968d, Three.BackSide)));
_ = J.M(J.Get(rim_157, N.scale, ref S[659]), N.setScalar, ref S[660], 1.25d);
_ = J.M(g_153, N.add, ref S[661], rim_157);
_ = J.M(J.Get(g_153, N.position, ref S[662]), N.copy, ref S[663], p_152);
_ = J.M(J.Get(J.Get(self, N.G, ref S[664]), N.scene, ref S[665]), N.add, ref S[666], g_153);
_ = M_levels.placeNew_13(g_153);
return g_153;
}
public static Val Missions_24_stone(Val self, Val m_158, Val p_159) { Val g_160 = (Val)new Three.Group();
Val body_161 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.75d, 0.95d, 1.1d, 7d), (Val)new Three.MeshLambertMaterial(J.O(L7, 6973040d)));
_ = J.Set(J.Get(body_161, N.position, ref S[668]), N.y, ref S[669], 0.55d);
_ = J.M(g_160, N.add, ref S[670], body_161);
Val cap_162 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.75d, 7d, 5d, 0d, 6.283d, 0d, 1.4d), J.Get(body_161, N.material, ref S[671]));
_ = J.Set(J.Get(cap_162, N.position, ref S[673]), N.y, ref S[674], 1.08d);
_ = J.M(g_160, N.add, ref S[675], cap_162);
Val seam_163 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.8d, 0.06d, 4d, 14d), (Val)new Three.MeshBasicMaterial(J.O(L7, J.Get(m_158, N.col, ref S[676]))));
_ = J.Set(J.Get(seam_163, N.rotation, ref S[678]), N.x, ref S[679], (Math.PI / 2d));
_ = J.Set(J.Get(seam_163, N.position, ref S[681]), N.y, ref S[682], 0.9d);
_ = J.M(g_160, N.add, ref S[683], seam_163);
_ = J.M(J.Get(g_160, N.position, ref S[684]), N.copy, ref S[685], p_159);
_ = J.M(J.Get(J.Get(self, N.G, ref S[686]), N.scene, ref S[687]), N.add, ref S[688], g_160);
_ = M_levels.placeNew_13(g_160);
_ = J.M(J.Get(J.Get(self, N.G, ref S[689]), N.platforms, ref S[690]), N.push, ref S[691], J.O(L15, J.X(p_159, ref S[692]), J.Z(p_159, ref S[693]), 0.95d, (J.Yn(p_159, ref S[694]) + 1.4d), J.Y(p_159, ref S[695]), true));
_ = J.Set(J.Get(g_160, N.userData, ref S[701]), N.plat, ref S[702], J.At(J.Get(J.Get(self, N.G, ref S[697]), N.platforms, ref S[698]), (J.Len(J.Get(J.Get(self, N.G, ref S[699]), N.platforms, ref S[700])) - 1d)));
return g_160;
}
public static Val Missions_24_shard(Val self, Val id_164, Val k_165) { Val g_166 = (Val)new Three.Group();
Val gold_167 = (Val)new Three.MeshBasicMaterial(J.O(L7, 16765530d));
Val dark_168 = (Val)new Three.MeshBasicMaterial(J.O(L14, 5913096d, Three.BackSide));
{ Arr t59 = (kept188 ??= J.It(J.A(J.A(1d, 1.6d), J.A(1.6d, 1d)))); for (int it59 = 0; it59 < t59.n; it59++) { Val sx_170 = J.At(t59.a[it59], 0d);
Val sy_171 = J.At(t59.a[it59], 1d);
{ Val m_172 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d), gold_167);
_ = J.M(J.Get(m_172, N.scale, ref S[703]), N.set, ref S[704], (J.N(sx_170) * 0.55d), (J.N(sy_171) * 0.95d), 0.35d);
_ = J.M(g_166, N.add, ref S[705], m_172);
Val e_173 = J.M(m_172, N.clone, ref S[706]);
_ = J.Set(e_173, N.material, ref S[707], dark_168);
_ = J.M(J.Get(e_173, N.scale, ref S[708]), N.multiplyScalar, ref S[709], 1.12d);
_ = J.M(g_166, N.add, ref S[710], e_173);
} } }
Val core_169 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.22d, 10d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L7, 16774872d)));
_ = J.M(g_166, N.add, ref S[711], core_169);
_ = J.Set(g_166, N.visible, ref S[712], false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[713]), N.scene, ref S[714]), N.add, ref S[715], g_166);
_ = M_levels.placeNew_13(g_166);
return J.O(L16, string.Concat(J.S(id_164), "-", J.S(k_165)), id_164, k_165, g_166, (Val)new Three.Vector3(), false, (J.NN(out Val t60, J.GetK(MISSIONS_14, id_164)) ? J.GetK(t60, k_165) : default(Val)));
}
public static Val Missions_24_showShard(Val self, Val sh_174, Val at_175, Val quiet_176) { _ = J.M(J.Get(sh_174, N.p, ref S[716]), N.copy, ref S[717], at_175);
_ = J.M(J.Get(J.Get(sh_174, N.o, ref S[718]), N.position, ref S[719]), N.copy, ref S[720], at_175);
_ = J.Set(J.Get(sh_174, N.o, ref S[722]), N.visible, ref S[723], true);
_ = J.Set(sh_174, N.shown, ref S[724], true);
if (!J.T(quiet_176)) { _ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(at_175, J.O(L5, 60d, 16765530d, 7d, 1.1d, 0.55d));
}
return default(Val);
}
public static Val Missions_24_extra(Val self, Val id_177, Val k_178, Val name_179, Val p34_3) { Val open_180 = J.Def(p34_3) ? p34_3 : J.F0((_35) => (Val)(true));
Val sh_181 = J.SetK(J.Get(self, N.shards, ref S[727]), string.Concat(J.S(id_177), "-", J.S(k_178)), J.M(self, N.shard, ref S[726], id_177, k_178));
_ = J.Set(sh_181, N.name, ref S[728], name_179);
_ = J.M(J.SetK(J.Get(self, N.extras, ref S[731]), id_177, (J.T(out Val t64, J.GetK(J.Get(self, N.extras, ref S[730]), id_177)) ? t64 : J.A())), N.push, ref S[732], J.O(L17, k_178, name_179, open_180));
if ((J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[733]), N.state, ref S[734]), N.solved, ref S[735]), string.Concat("m-", J.S(J.Get(sh_181, N.id, ref S[736]))))) && !J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[737]), N.state, ref S[738]), N.shards, ref S[739]), J.Get(sh_181, N.id, ref S[740]))))) { _ = J.M(self, N.showShard, ref S[741], sh_181, M_world.P_146(id_177, 0d, 0d, 2.2d), true);
}
return sh_181;
}
public static Val Missions_24_kinds(Val self, Val id_182) { Val m_183 = J.GetK(MISSIONS_14, id_182);
return (Val)J.A0().Add("tokens").Add("chief").Add("stones").AddAll((J.T(J.Get(m_183, N.thief, ref S[742])) ? J.A("thief") : J.A())).AddAll((J.T(J.Get(m_183, N.sky, ref S[743])) ? J.A("sky") : J.A()));
}
public static Val Missions_24_gust(Val self, Val pl_184, Val f_185) { if (((J.T(J.Get(self, N.thief, ref S[744])) && J.Eq(J.Get(J.Get(self, N.G, ref S[745]), N.level, ref S[746]), (Val)("tide"))) && J.T(J.M(self, N.open, ref S[747], "tide")))) { _ = J.M(J.Get(self, N.thief, ref S[748]), N.gust, ref S[749], pl_184, f_185);
}
return default(Val);
}
public static Val Missions_24_count(Val self) { return (Val)(J.KeyN((J.T(out Val t65, J.Get(J.Get(J.Get(self, N.G, ref S[750]), N.state, ref S[751]), N.shards, ref S[752])) ? t65 : (Val)J.O0())));
}
public static Val Missions_24_total(Val self) { return (Val)(J.KeyN(J.Get(self, N.shards, ref S[753])));
}
public static Val Missions_24_open(Val self, Val id_186) { return (Val)((!!J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[754]), N.state, ref S[755]), J.Get(J.GetK(MISSIONS_14, id_186), N.flag, ref S[756]))) && !J.T((J.NN(out Val t68, J.Get(J.Get(self, N.G, ref S[757]), N.showpiece, ref S[758])) && J.NN(out Val t67, J.GetK(t68, id_186)) ? J.Get(t67, N.busy, ref S[759]) : default(Val)))));
}
public static Val Missions_24_done(Val self, Val id_187, Val k_188) { return (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[760]), N.state, ref S[761]), N.solved, ref S[762]), string.Concat("m-", J.S(id_187), "-", J.S(k_188)))));
}
public static Val Missions_24_restore(Val self) { Val st_189 = J.Get(J.Get(self, N.G, ref S[763]), N.state, ref S[764]);
{ Arr t69 = J.It(ISLES_15); for (int it69 = 0; it69 < t69.n; it69++) { Val id_190 = t69.a[it69];
{ { Arr t70 = J.It(J.GetK(J.Get(self, N.stones, ref S[765]), id_190)); for (int it70 = 0; it70 < t70.n; it70++) { Val s_191 = t70.a[it70];
{ if (J.T(J.Get(s_191, N.broken, ref S[766]))) { _ = J.M(self, N.breakStone, ref S[767], s_191, true);
}
} } }
{ Arr t71 = J.It(J.M(self, N.kinds, ref S[768], id_190)); for (int it71 = 0; it71 < t71.n; it71++) { Val k_192 = t71.a[it71];
{ Val sh_193 = J.GetK(J.Get(self, N.shards, ref S[769]), string.Concat(J.S(id_190), "-", J.S(k_192)));
if ((J.T(J.GetK(J.Get(st_189, N.solved, ref S[770]), string.Concat("m-", J.S(J.Get(sh_193, N.id, ref S[771]))))) && !J.T(J.GetK(J.Get(st_189, N.shards, ref S[772]), J.Get(sh_193, N.id, ref S[773]))))) { _ = J.M(self, N.showShard, ref S[774], sh_193, M_world.P_146(id_190, 0d, 0d, 2.2d), true);
}
} } }
} } }
return default(Val);
}
public static Val Missions_24_win(Val self, Val id_194, Val k_195, Val at_196) { Val G_197 = J.Get(self, N.G, ref S[775]);
if (J.T(J.GetK(J.Get(J.Get(G_197, N.state, ref S[776]), N.solved, ref S[777]), string.Concat("m-", J.S(id_194), "-", J.S(k_195))))) { return default(Val);
}
_ = J.SetK(J.Get(J.Get(G_197, N.state, ref S[780]), N.solved, ref S[781]), string.Concat("m-", J.S(id_194), "-", J.S(k_195)), 1d);
_ = J.M(self, N.showShard, ref S[782], J.GetK(J.Get(self, N.shards, ref S[783]), string.Concat(J.S(id_194), "-", J.S(k_195))), J.M(J.M(J.Get(self, N.v, ref S[784]), N.copy, ref S[785], at_196), N.setY, ref S[786], (J.Yn(at_196, ref S[787]) + 1.8d)));
_ = J.M(J.Get(G_197, N.ui, ref S[788]), N.hint, ref S[789], "A sun shard", 4d);
if (J.NN(out Val t73, J.Get(G_197, N.cheer, ref S[790]))) { _ = J.M(t73, N.won, ref S[791], id_194, at_196); }
_ = J.M(G_197, N.save, ref S[792]);
return default(Val);
}
public static Val Missions_24_rows(Val self, Val id_198) { Val ex_199 = J.M(J.M((J.T(out Val t74, J.GetK(J.Get(self, N.extras, ref S[793]), id_198)) ? t74 : J.A()), N.filter, ref S[794], J.F1((_45, e_204) => J.M(e_204, N.open, ref S[795]))), N.map, ref S[796], J.F1((_46, e_205) => J.O(L18, J.Get(e_205, N.k, ref S[797]), J.Get(e_205, N.name, ref S[798]), (J.T(J.M(self, N.done, ref S[799], id_198, J.Get(e_205, N.k, ref S[800]))) ? 1d : 0d), 1d)));
if ((!J.T(J.GetK(MISSIONS_14, id_198)) || !J.T(J.M(self, N.open, ref S[801], id_198)))) { return ex_199;
}
Val sky_200 = ((J.T(J.Get(J.GetK(MISSIONS_14, id_198), N.sky, ref S[802])) && J.T(J.Get(J.Get(J.Get(self, N.G, ref S[803]), N.state, ref S[804]), N.ray, ref S[805]))) ? J.A(J.O(L18, "sky", J.Get(J.GetK(MISSIONS_14, id_198), N.sky, ref S[806]), (J.T(J.M(self, N.done, ref S[807], id_198, "sky")) ? 1d : 0d), 1d)) : J.A());
Val t_201 = J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[808]), N.state, ref S[809]), N.missions, ref S[810]), N.tokens, ref S[811]), id_198);
Val s_202 = J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[812]), N.state, ref S[813]), N.missions, ref S[814]), N.stones, ref S[815]), id_198);
Val m_203 = J.GetK(MISSIONS_14, id_198);
return J.M(J.A(J.O(L18, "tokens", J.Get(m_203, N.tokens, ref S[816]), (J.T(J.M(self, N.done, ref S[817], id_198, "tokens")) ? (Val)(8d) : J.M(t_201, N.reduce, ref S[818], J.F2((_47, a_206, c_207) => J.Add(a_206, c_207)), 0d)), 8d), J.O(L18, "chief", J.Get(m_203, N.chief, ref S[819]), (J.T(J.M(self, N.done, ref S[820], id_198, "chief")) ? 1d : 0d), 1d), J.O(L18, "stones", J.Get(m_203, N.stones, ref S[821]), (J.T(J.M(self, N.done, ref S[822], id_198, "stones")) ? (Val)(3d) : J.M(s_202, N.reduce, ref S[823], J.F2((_48, a_208, c_209) => J.Add(a_208, c_209)), 0d)), 3d)), N.concat, ref S[824], (J.T(J.Get(m_203, N.thief, ref S[825])) ? J.A(J.O(L18, "thief", J.Get(m_203, N.thief, ref S[826]), (J.T(J.M(self, N.done, ref S[827], id_198, "thief")) ? 1d : 0d), 1d)) : J.A()), sky_200, ex_199);
}
public static Val Missions_24_get_active(Val self) { Val c_210 = J.GetK(J.Get(self, N.chiefs, ref S[828]), J.Get(J.Get(self, N.G, ref S[829]), N.level, ref S[830]));
return (((J.T(c_210) && !J.T(J.Get(c_210, N.dead, ref S[831]))) && J.T(J.Get(c_210, N.awake, ref S[832]))) ? c_210 : Val.Null);
}
public static Val Missions_24_pound(Val self, Val p_211, Val r_212) { Val id_213 = default(Val);
id_213 = J.Get(J.Get(self, N.G, ref S[833]), N.level, ref S[834]);
if ((!J.T(J.GetK(J.Get(self, N.stones, ref S[835]), id_213)) || !J.T(J.M(self, N.open, ref S[836], id_213)))) { return default(Val);
}
_ = J.M(J.GetK(J.Get(self, N.stones, ref S[837]), id_213), N.forEach, ref S[838], J.F2((_51, s_214, i_215) => { if (((!J.T(J.Get(s_214, N.broken, ref S[839])) && (Lib.Hypot((J.Xn(J.Get(s_214, N.p, ref S[846]), ref S[847]) - J.Xn(p_211, ref S[848])), (J.Zn(J.Get(s_214, N.p, ref S[849]), ref S[850]) - J.Zn(p_211, ref S[851]))) < (J.N(r_212) * 0.75d))) && (Math.Abs((J.Yn(p_211, ref S[855]) - J.Yn(J.Get(s_214, N.p, ref S[856]), ref S[857]))) < 2.2d))) { _ = J.M(self, N.breakStone, ref S[858], s_214);
_ = J.SetK(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[863]), N.state, ref S[864]), N.missions, ref S[865]), N.stones, ref S[866]), id_213), i_215, 1d);
Val n_216 = J.M(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[867]), N.state, ref S[868]), N.missions, ref S[869]), N.stones, ref S[870]), id_213), N.reduce, ref S[871], J.F2((_52, a_217, c_218) => J.Add(a_217, c_218)), 0d);
if (J.Eq(n_216, (Val)(3d))) { _ = J.M(self, N.win, ref S[872], id_213, "stones", J.Get(s_214, N.p, ref S[873]));
} else { _ = J.M(J.Get(J.Get(self, N.G, ref S[874]), N.ui, ref S[875]), N.hint, ref S[876], string.Concat(J.S(J.Get(J.GetK(MISSIONS_14, id_213), N.stones, ref S[877])), " &nbsp; ", J.S(n_216), " / 3"), 4d);
}
_ = J.M(J.Get(self, N.G, ref S[878]), N.save, ref S[879]);
}
return default(Val);
}));
return default(Val);
}
public static Val Missions_24_updateSky(Val self, Val id_219, Val dt_220) { Val G_221 = default(Val);
Val k_222 = default(Val);
Val done_223 = default(Val);
bool met_224 = default(bool);
G_221 = J.Get(self, N.G, ref S[880]);
k_222 = J.GetK(J.Get(self, N.sky, ref S[881]), id_219);
done_223 = J.M(self, N.done, ref S[882], id_219, "sky");
met_224 = !!J.T(J.Get(J.Get(G_221, N.state, ref S[883]), N.ray, ref S[884]));
Val pl_225 = J.Get(J.Get(G_221, N.player, ref S[885]), N.pos, ref S[886]);
double LIMIT_226 = 45d;
_ = J.M(J.Get(k_222, N.rings, ref S[887]), N.forEach, ref S[888], J.F2((_54, g_229, i_230) => { _ = J.Set(J.Get(g_229, N.o, ref S[893]), N.visible, ref S[894], ((met_224 && !J.T(done_223)) && (J.T(J.Get(k_222, N.on, ref S[890])) ? J.Ge(i_230, J.Get(k_222, N.i, ref S[892])) : true)));
_ = J.Set(J.Get(J.Get(g_229, N.o, ref S[899]), N.material, ref S[900]), N.opacity, ref S[901], (J.T(J.Get(k_222, N.on, ref S[897])) ? (J.Eq(i_230, J.Get(k_222, N.i, ref S[898])) ? 0.95d : 0.25d) : (J.Eq(i_230, (Val)(0d)) ? 0.9d : 0.15d)));
_ = J.M(J.Get(J.Get(g_229, N.o, ref S[902]), N.scale, ref S[903]), N.setScalar, ref S[904], ((J.T(J.Get(k_222, N.on, ref S[905])) && J.Eq(i_230, J.Get(k_222, N.i, ref S[906]))) ? (1d + (Lib.Sin((J.N(J.Get(G_221, N.time, ref S[907])) * 6d)) * 0.05d)) : ((J.Eq(i_230, (Val)(0d)) && !J.T(J.Get(k_222, N.on, ref S[908]))) ? 1.2d : 0.85d)));
return default(Val);
}));
if ((J.T(done_223) || !met_224)) { return default(Val);
}
Val riding_227 = (J.NN(out Val t79, J.Get(G_221, N.ray, ref S[909])) ? J.Get(t79, N.riding, ref S[910]) : default(Val));
Val cur_228 = J.GetK(J.Get(k_222, N.rings, ref S[911]), (J.T(J.Get(k_222, N.on, ref S[912])) ? J.Get(k_222, N.i, ref S[913]) : (Val)(0d)));
if ((J.T(riding_227) && (J.N(J.M(J.Get(cur_228, N.p, ref S[921]), N.distanceTo, ref S[922], J.M(J.Get(self, N.v, ref S[923]), N.set, ref S[924], J.X(pl_225, ref S[925]), (J.Yn(pl_225, ref S[926]) + 0.6d), J.Z(pl_225, ref S[927])))) < 3.6d))) { if (!J.T(J.Get(k_222, N.on, ref S[928]))) { _ = J.Set(k_222, N.on, ref S[929], true);
_ = J.Set(k_222, N.i, ref S[930], 0d);
_ = J.Set(k_222, N.t, ref S[931], 0d);
_ = J.M(J.Get(G_221, N.ui, ref S[932]), N.banner, ref S[933], "a ring course", J.Get(J.GetK(MISSIONS_14, id_219), N.sky, ref S[934]), string.Concat(J.S(LIMIT_226), " seconds"));
}
_ = (J.N(J.Set(k_222, N.i, ref S[936], J.N(J.Get(k_222, N.i, ref S[935])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.Get(cur_228, N.p, ref S[937]), J.O(L5, 30d, 16765562d, 6d, 0.6d, 0.5d));
if ((J.N(J.Get(k_222, N.i, ref S[940])) >= J.Len(J.Get(k_222, N.rings, ref S[941])))) { _ = J.Set(k_222, N.on, ref S[942], false);
_ = J.M(self, N.win, ref S[943], id_219, "sky", J.Get(cur_228, N.p, ref S[944]));
return default(Val);
}
_ = J.M(J.Get(G_221, N.ui, ref S[945]), N.hint, ref S[946], string.Concat(new string[] { J.S(J.Get(k_222, N.i, ref S[947])), " / ", J.S(J.Len(J.Get(k_222, N.rings, ref S[948]))), " &nbsp; ", J.S(Math.Ceiling((LIMIT_226 - J.N(J.Get(k_222, N.t, ref S[949]))))), " s" }), 2d);
}
if (J.T(J.Get(k_222, N.on, ref S[950]))) { _ = J.Set(k_222, N.t, ref S[952], J.Add(J.Get(k_222, N.t, ref S[951]), dt_220));
if (((J.N(J.Get(k_222, N.t, ref S[954])) > LIMIT_226) || (!J.T(riding_227) && (J.N(J.Get(k_222, N.t, ref S[956])) > 2d)))) { _ = J.Set(k_222, N.on, ref S[957], false);
_ = M_audio.sfx_20((Val)("fall"), 1d);
_ = J.M(J.Get(G_221, N.ui, ref S[958]), N.hint, ref S[959], (J.T(riding_227) ? "Out of time. The first ring is waiting." : "The course ends when you leave Loft."), 4d);
}
}
return default(Val);
}
public static Val Missions_24_breakStone(Val self, Val s_231, Val quiet_232) { _ = J.Set(s_231, N.broken, ref S[960], true);
_ = J.Set(J.Get(s_231, N.o, ref S[962]), N.visible, ref S[963], false);
double i_233 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[964]), N.platforms, ref S[965]), N.indexOf, ref S[966], J.Get(J.Get(J.Get(s_231, N.o, ref S[967]), N.userData, ref S[968]), N.plat, ref S[969])));
if ((i_233 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[970]), N.platforms, ref S[971]), N.splice, ref S[972], i_233, 1d);
}
if (!J.T(quiet_232)) { _ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(J.Get(self, N.G, ref S[973]), N.shake, ref S[974], 0.3d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.v, ref S[975]), N.copy, ref S[976], J.Get(s_231, N.p, ref S[977])), N.setY, ref S[978], (J.Yn(J.Get(s_231, N.p, ref S[979]), ref S[980]) + 1d)), J.O(L5, 30d, 10131104d, 6d, 0.7d, 0.5d));
}
return default(Val);
}
public static Val Missions_24_update(Val self, Val dt_234) { Val G_235 = default(Val);
Val id_236 = default(Val);
Val st_237 = default(Val);
Val pl_239 = default(Val);
G_235 = J.Get(self, N.G, ref S[981]);
id_236 = J.Get(G_235, N.level, ref S[982]);
st_237 = J.Get(G_235, N.state, ref S[983]);
{ Arr t81 = J.Walk(J.Get(self, N.shards, ref S[984])); for (int it81 = 0; it81 < t81.n; it81++) { string k_241 = J.S(t81.a[it81]);
{ Val sh_242 = J.GetK(J.Get(self, N.shards, ref S[985]), k_241);
if ((!J.T(J.Get(sh_242, N.shown, ref S[986])) || J.T(J.GetK(J.Get(st_237, N.shards, ref S[987]), k_241)))) { continue;
}
_ = J.Set(J.Tmp(out Val t82, J.Get(J.Get(sh_242, N.o, ref S[988]), N.rotation, ref S[989])), N.y, ref S[991], (J.Yn(t82, ref S[990]) + (J.N(dt_234) * 2.6d)));
_ = J.Set(J.Get(J.Get(sh_242, N.o, ref S[997]), N.position, ref S[998]), N.y, ref S[999], (J.Yn(J.Get(sh_242, N.p, ref S[994]), ref S[995]) + (Lib.Sin((J.N(J.Get(G_235, N.time, ref S[996])) * 2d)) * 0.25d)));
Val pl_243 = J.Get(J.Get(G_235, N.player, ref S[1000]), N.pos, ref S[1001]);
if ((!J.T(J.Get(G_235, N.cut, ref S[1002])) && (Lib.Hypot((J.Xn(pl_243, ref S[1015]) - J.Xn(J.Get(J.Get(sh_242, N.o, ref S[1016]), N.position, ref S[1017]), ref S[1018])), ((J.Yn(pl_243, ref S[1019]) + 1d) - J.Yn(J.Get(J.Get(sh_242, N.o, ref S[1020]), N.position, ref S[1021]), ref S[1022])), (J.Zn(pl_243, ref S[1023]) - J.Zn(J.Get(J.Get(sh_242, N.o, ref S[1024]), N.position, ref S[1025]), ref S[1026]))) < 1.8d))) { _ = J.SetK(J.Get(st_237, N.shards, ref S[1028]), k_241, 1d);
_ = J.Set(J.Get(sh_242, N.o, ref S[1030]), N.visible, ref S[1031], false);
_ = J.M(G_235, N.save, ref S[1032]);
_ = J.M(G_235, N.celebrate, ref S[1033], "Sun shard", J.Get(sh_242, N.name, ref S[1034]), string.Concat(J.S(J.M(self, N.count, ref S[1035])), " of ", J.S(J.M(self, N.total, ref S[1036]))));
}
} } }
if (!J.T(J.GetK(MISSIONS_14, id_236))) { return default(Val);
}
Val on_238 = J.M(self, N.open, ref S[1037], id_236);
{ Arr t86 = J.It(J.GetK(J.Get(self, N.tokens, ref S[1038]), id_236)); for (int it86 = 0; it86 < t86.n; it86++) { Val t_244 = t86.a[it86];
{ _ = J.Set(J.Get(t_244, N.o, ref S[1041]), N.visible, ref S[1042], (J.T(out Val t88, on_238) ? (Val)(!J.T(J.Get(t_244, N.got, ref S[1040]))) : t88));
} } }
if (!J.T(on_238)) { return default(Val);
}
if (((!J.T(J.GetK(J.Get(J.Get(st_237, N.missions, ref S[1043]), N.seen, ref S[1044]), id_236)) && !J.T(J.Get(G_235, N.cut, ref S[1045]))) && !J.Eq(J.Get(G_235, N.mode, ref S[1046]), (Val)("title")))) { _ = J.SetK(J.Get(J.Get(st_237, N.missions, ref S[1049]), N.seen, ref S[1050]), id_236, 1d);
_ = J.M(J.Get(G_235, N.ui, ref S[1051]), N.banner, ref S[1052], "three missions", (J.T(out Val t90, (J.NN(out Val t91, J.Get(G_235, N.isleName, ref S[1053])) ? J.CS(t91, G_235, id_236) : default(Val))) ? t90 : id_236), "Look for them on the list");
_ = J.M(G_235, N.save, ref S[1054]);
}
pl_239 = J.Get(J.Get(G_235, N.player, ref S[1055]), N.pos, ref S[1056]);
_ = J.M(J.GetK(J.Get(self, N.tokens, ref S[1057]), id_236), N.forEach, ref S[1058], J.F2((_57, t_245, i_246) => { if (J.T(J.Get(t_245, N.got, ref S[1059]))) { return default(Val);
}
_ = J.Set(J.Tmp(out Val t92, J.Get(J.Get(t_245, N.o, ref S[1060]), N.rotation, ref S[1061])), N.y, ref S[1063], (J.Yn(t92, ref S[1062]) + (J.N(dt_234) * 2.2d)));
_ = J.Set(J.Get(J.Get(t_245, N.o, ref S[1069]), N.position, ref S[1070]), N.y, ref S[1071], (J.Yn(J.Get(t_245, N.p, ref S[1066]), ref S[1067]) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_235, N.time, ref S[1068])) * 2.4d)), i_246))) * 0.15d)));
if ((Lib.Hypot((J.Xn(pl_239, ref S[1081]) - J.Xn(J.Get(t_245, N.p, ref S[1082]), ref S[1083])), ((J.Yn(pl_239, ref S[1084]) + 0.9d) - J.Yn(J.Get(t_245, N.p, ref S[1085]), ref S[1086])), (J.Zn(pl_239, ref S[1087]) - J.Zn(J.Get(t_245, N.p, ref S[1088]), ref S[1089]))) < 1.25d)) { _ = J.Set(t_245, N.got, ref S[1090], true);
_ = J.SetK(J.GetK(J.Get(J.Get(st_237, N.missions, ref S[1093]), N.tokens, ref S[1094]), id_236), i_246, 1d);
Val n_247 = J.M(J.GetK(J.Get(J.Get(st_237, N.missions, ref S[1095]), N.tokens, ref S[1096]), id_236), N.reduce, ref S[1097], J.F2((_58, a_248, c_249) => J.Add(a_248, c_249)), 0d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.Get(t_245, N.p, ref S[1098]), J.O(L5, 24d, J.Get(J.GetK(MISSIONS_14, id_236), N.col, ref S[1099]), 5d, 0.6d, 0.4d));
_ = J.M(J.Get(G_235, N.ui, ref S[1100]), N.hint, ref S[1101], string.Concat(J.S(J.Get(J.GetK(MISSIONS_14, id_236), N.tokens, ref S[1102])), " &nbsp; ", J.S(n_247), " / 8"), 3d);
if (J.Eq(n_247, (Val)(8d))) { _ = J.M(self, N.win, ref S[1103], id_236, "tokens", J.Get(t_245, N.p, ref S[1104]));
}
_ = J.M(G_235, N.save, ref S[1105]);
}
return default(Val);
}));
{ Arr t95 = J.It(J.GetK(J.Get(self, N.stones, ref S[1106]), id_236)); for (int it95 = 0; it95 < t95.n; it95++) { Val s_250 = t95.a[it95];
{ if (!J.T(J.Get(s_250, N.broken, ref S[1107]))) { _ = J.M(J.Get(J.Get(J.At(J.Get(J.Get(s_250, N.o, ref S[1108]), N.children, ref S[1109]), 2d), N.material, ref S[1110]), N.color, ref S[1111]), N.setHex, ref S[1112], (((Lib.Hypot((J.Xn(pl_239, ref S[1119]) - J.Xn(J.Get(s_250, N.p, ref S[1120]), ref S[1121])), (J.Zn(pl_239, ref S[1122]) - J.Zn(J.Get(s_250, N.p, ref S[1123]), ref S[1124]))) < 6d) && (Lib.Sin((J.N(J.Get(G_235, N.time, ref S[1126])) * 8d)) > 0d)) ? (Val)(16777215d) : J.Get(J.GetK(MISSIONS_14, id_236), N.col, ref S[1127])));
}
} } }
if (((!J.T(J.M(self, N.done, ref S[1128], id_236, "chief")) && !J.T(J.GetK(J.Get(self, N.chiefs, ref S[1129]), id_236))) && !J.T(J.Get(G_235, N.cut, ref S[1130])))) { Val c_251 = default(Val);
c_251 = J.SetK(J.Get(self, N.chiefs, ref S[1136]), id_236, J.New((Val)Chief_21, J.GetK(J.Get(self, N.chiefAt, ref S[1132]), id_236), J.Get(G_235, N.scene, ref S[1133]), id_236, J.M(J.Get(J.GetK(MISSIONS_14, id_236), N.chief, ref S[1134]), N.replace, ref S[1135], Lib.Regex(" (by|in|keeps).*", ""), "")));
_ = J.Set(c_251, N.awake, ref S[1137], false);
_ = J.M(J.Get(G_235, N.gloomlings, ref S[1138]), N.push, ref S[1139], c_251);
_ = J.Set(c_251, N.onDie, ref S[1142], J.F0((_59) => J.M(self, N.win, ref S[1140], id_236, "chief", J.Get(c_251, N.pos, ref S[1141]))));
}
Val c_240 = J.GetK(J.Get(self, N.chiefs, ref S[1143]), id_236);
if (((((J.T(c_240) && !J.T(J.Get(c_240, N.dead, ref S[1144]))) && !J.T(J.Get(c_240, N.awake, ref S[1145]))) && !J.T(J.Get(G_235, N.celeb, ref S[1146]))) && (Lib.Hypot((J.Xn(pl_239, ref S[1153]) - J.Xn(J.Get(c_240, N.pos, ref S[1154]), ref S[1155])), (J.Zn(pl_239, ref S[1156]) - J.Zn(J.Get(c_240, N.pos, ref S[1157]), ref S[1158]))) < 14d))) { _ = J.Set(c_240, N.awake, ref S[1159], true);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(J.Get(G_235, N.ui, ref S[1160]), N.banner, ref S[1161], "a chief stands its ground", J.Get(c_240, N.name, ref S[1162]), "Dodge its charge as it arrives");
}
if ((J.T(c_240) && !J.T(J.Get(c_240, N.awake, ref S[1163])))) { _ = J.Set(c_240, N.stun, ref S[1164], 1d);
}
if (((J.T(c_240) && J.T(J.Get(c_240, N.dead, ref S[1165]))) && !J.T(J.M(self, N.done, ref S[1166], id_236, "chief")))) { _ = J.M(self, N.win, ref S[1167], id_236, "chief", J.Get(c_240, N.pos, ref S[1168]));
}
if (J.T(J.GetK(J.Get(self, N.sky, ref S[1169]), id_236))) { _ = J.M(self, N.updateSky, ref S[1170], id_236, dt_234);
}
if ((J.T(J.Get(J.GetK(MISSIONS_14, id_236), N.thief, ref S[1171])) && !J.T(J.M(self, N.done, ref S[1172], id_236, "thief")))) { if (!J.T(J.Get(self, N.thief, ref S[1173]))) { _ = J.Set(self, N.thief, ref S[1175], J.New((Val)Thief_22, G_235, J.Get(self, N.perches, ref S[1174])));
}
if (J.Eq(J.M(J.Get(self, N.thief, ref S[1176]), N.update, ref S[1177], dt_234), (Val)("caught"))) { _ = M_audio.sfx_20((Val)("pop"), 1d);
_ = J.M(self, N.win, ref S[1178], id_236, "thief", J.Get(J.Get(self, N.thief, ref S[1179]), N.pos, ref S[1180]));
}
}
return default(Val);
}
public static Val ashore_23(Val p_95) { Val w_96 = M_world.lakeAt_144(J.Xn(p_95, ref S[1181]), J.Zn(p_95, ref S[1182]), true);
if ((!J.T(w_96) || (J.N(J.Get(w_96, N.depth, ref S[1184])) < 0.5d))) { return default(Val);
}
double d_97 = (J.T(out double t97, Lib.Hypot((J.Xn(p_95, ref S[1185]) - J.Xn(w_96, ref S[1186])), (J.Zn(p_95, ref S[1187]) - J.Zn(w_96, ref S[1188])))) ? t97 : 1d);
double ux_98 = (J.T(out double t98, ((J.Xn(p_95, ref S[1189]) - J.Xn(w_96, ref S[1190])) / d_97)) ? t98 : 1d);
double uz_99 = ((J.Zn(p_95, ref S[1191]) - J.Zn(w_96, ref S[1192])) / d_97);
{ double r_100 = d_97;
for (; (r_100 < (d_97 + 40d)); _ = (r_100 += 0.5d)) { { double x_101 = (J.Xn(w_96, ref S[1193]) + (ux_98 * r_100));
double z_102 = (J.Zn(w_96, ref S[1194]) + (uz_99 * r_100));
Val q_103 = M_world.lakeAt_144(x_101, z_102, true);
if ((J.T(q_103) && (J.N(J.Get(q_103, N.depth, ref S[1196])) >= 0.5d))) { continue;
}
Val g_104 = M_world.surfaceAt_136((Val)(x_101), (Val)(z_102));
if (J.T(g_104)) { _ = J.M(p_95, N.set, ref S[1197], x_101, J.Y(g_104, ref S[1198]), z_102);
}
return default(Val);
} } }
return default(Val);
}
}
}
