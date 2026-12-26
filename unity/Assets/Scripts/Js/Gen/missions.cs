// Written by unity/tools/translate from src/missions.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_missions {
static readonly Site[] S = new Site[906];
static readonly Lit L0 = new Lit(N.main, N.mist, N.gale, N.dusk, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.bub, N.tee, N.sway, N.gliss, N.mum, N.span, N.slip, N.lode, N.trun, N.wool, N.weir, N.tind, N.year, N.ring, N.roll, N.cap, N.echo, N.prism, N.storm, N.dune, N.moon, N.bloom, N.tide);
static readonly Lit L1 = new Lit(N.tokens, N.chief, N.stones, N.tok, N.col, N.flag, N.sky);
static readonly Lit L2 = new Lit(N.tokens, N.chief, N.stones, N.tok, N.col, N.flag);
static readonly Lit L3 = new Lit(N.tokens, N.chief, N.stones, N.tok, N.col, N.flag, N.thief, N.sky);
static readonly Lit L4 = new Lit(N.color);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L6 = new Lit(N.p, N.o, N.got);
static readonly Lit L7 = new Lit(N.p, N.o, N.broken);
static readonly Lit L8 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite);
static readonly Lit L9 = new Lit(N.on, N.i, N.t, N.rings);
static readonly Lit L10 = new Lit(N.length);
static readonly Lit L11 = new Lit(N.p, N.o);
static readonly Lit L12 = new Lit(N.color, N.side);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L14 = new Lit(N.id, N.isle, N.k, N.o, N.p, N.shown, N.name);
static readonly Lit L15 = new Lit(N.k, N.name, N.open);
static readonly Lit L16 = new Lit(N.t, N.n, N.of);
public static Val MISSIONS_12;
public static Val ISLES_13;
public static readonly Cls Chief_14 = new Cls("Chief");
public static readonly Cls Thief_15 = new Cls("Thief");
public static readonly Cls Missions_16 = new Cls("Missions");
static Arr kept146;
static Arr kept147;
static Arr kept148;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; MISSIONS_12 = default(Val); ISLES_13 = default(Val); }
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
MISSIONS_12 = J.O(L0, J.O(L1, "Eight embers in high places", "The Ash Chief by the old mill", "Stamp on the humming stones", "ember", 16747066d, "heart", "Ride Loft through the ember rings"), J.O(L1, "Eight pearls along the water", "The Mire Chief in the reeds", "Three stones sunk in the mud", "pearl", 15267071d, "heart2", "Ride Loft through the mist rings"), J.O(L1, "Eight feathers on the wind", "The Cliff Chief keeps watch", "Stones the wind cannot move", "feather", 12578815d, "heart4", "Ride Loft round the windy crown"), J.O(L1, "Eight stars fallen on the moor", "The Dusk Chief in the deep dark", "Wake the sleeping stones", "star", 16773280d, "heart5", "Ride Loft under the stars"), J.O(L1, "Eight glass drops in the ash", "The Slag Chief on the black ridge", "Crack the cooling stones", "glass", 16738874d, "heart6", "Ride Loft over the lava"), J.O(L2, "Eight sparks over the spouts", "The Spout Chief among the fountains", "Stones between the fountains", "ember", 16756800d, "heart7"), J.O(L2, "Eight cinders adrift", "The Drift Chief on the far shore", "Stones on the pumice shore", "glass", 16765088d, "heart8"), J.O(L2, "Eight coals in the hollow", "The Hollow Chief under the nests", "Stones the cinderlings guard", "ember", 16730656d, "heart9"), J.O(L1, "Eight frost flowers", "The Frost Chief in the snow", "Stones frozen in the drifts", "flake", 13627647d, "heart10", "Ride Loft through the aurora"), J.O(L1, "Eight brass cogs", "The Gear Chief in the works", "Stones that keep time", "cog", 14725200d, "heart11", "Ride Loft round the towers"), J.O(L1, "Eight pearls in the shallows", "The Bubble Chief on the sand bar", "Stones under the coral", "star", 10152191d, "heart20", "Ride Loft over the bubbles"), J.O(L1, "Eight brass weights in the meadow", "The Teeter Chief by the windmill", "Stones under the hay", "star", 15253600d, "heart21", "Ride Loft over the scales"), J.O(L1, "Eight acorns in the canopy", "The Bough Chief among the roots", "Stones the roots have swallowed", "star", 8046698d, "heart31", "Ride Loft between the great trees"), J.O(L1, "Eight frost stars on the mere", "The Floe Chief by the needle", "Stones under the snow", "star", 12575990d, "heart34", "Ride Loft round the needle"), J.O(L1, "Eight bronze masks on the green", "The Green Chief by the maypoles", "Stones under the clover", "star", 15253600d, "heart33", "Ride Loft round the maypoles"), J.O(L1, "Eight brass pulleys on the moor", "The Crag Chief by the towers", "Stones the heather has swallowed", "star", 14205066d, "heart32", "Ride Loft between the towers"), J.O(L1, "Eight clay beads in the dale", "The Kiln Chief by the pits", "Stones the clay has swallowed", "star", 13662282d, "heart30", "Ride Loft round the chimneys"), J.O(L1, "Eight iron rivets on the moor", "The Rust Chief among the stones", "Stones the heather hides", "star", 8035032d, "heart29", "Ride Loft round the standing stones"), J.O(L1, "Eight brass tickets along the lines", "The Yard Chief among the sidings", "Stones in the ballast", "star", 13666896d, "heart28", "Ride Loft along the trestle"), J.O(L1, "Eight bells on the downs", "The Bell Chief by the walls", "Stones among the heather", "star", 15785120d, "heart27", "Ride Loft over the folds"), J.O(L1, "Eight drops in the high places", "The Sluice Chief on the terraces", "Stones in the stream beds", "star", 5943528d, "heart26", "Ride Loft down the falls"), J.O(L1, "Eight embers in the high places", "The Smoulder Chief in the stubble", "Stones under the ash", "star", 16742960d, "heart25", "Ride Loft over the burning heath"), J.O(L1, "Eight acorns from the tall places", "The Bramble Chief in the old wood", "Stones under the leaves", "star", 14721088d, "heart24", "Ride Loft through the four seasons"), J.O(L1, "Eight moonstones on the moor", "The Ring Chief by the standing stones", "Stones among the heather", "star", 12101887d, "heart23", "Ride Loft over the rings"), J.O(L1, "Eight bronze discs on the heath", "The Tumble Chief on the summit", "Stones in the heather", "star", 14196848d, "heart22", "Ride Loft round the hill"), J.O(L1, "Eight spore pearls", "The Cap Chief under the gills", "Stones grown over with moss", "star", 14196991d, "heart19", "Ride Loft over the caps"), J.O(L1, "Eight echoes of a lost song", "The Echo Chief in the mist", "Stones that hum back", "star", 10154200d, "heart18", "Ride Loft through the valley"), J.O(L1, "Eight shards of coloured glass", "The Prism Chief among the crystals", "Stones the crystals sing to", "star", 14731519d, "heart17", "Ride Loft round the crystals"), J.O(L1, "Eight sparks in the wind", "The Gale Chief on the moor", "Stones that hum before thunder", "star", 12572927d, "heart16", "Ride Loft through the storm"), J.O(L1, "Eight scarabs in the dunes", "The Sand Chief in the sinks", "Stones under the sand", "star", 16760928d, "heart15", "Ride Loft along the dunes"), J.O(L2, "Eight moonstones in the dust", "The Hollow Chief in the crater", "Stones that float", "star", 13162751d, "heart14"), J.O(L1, "Eight seeds in the canopy", "The Thorn Chief in the ferns", "Stones under the roots", "flake", 10157930d, "heart13", "Ride Loft over the canopy"), J.O(L3, "Eight shells above the tide line", "The Brine Chief on the beach", "Stones the sea buried", "pearl", 16763096d, "heart12", "Catch Nab, the gull thief", "Ride Loft over the breakers"));
ISLES_13 = Lib.Object_keys(MISSIONS_12);
Chief_14.Setup((Val)M_entities.Gloomling_69);
Chief_14.ctor = (Fn)J.F4(Chief_14_ctor).o;
Chief_14.Method(N.blocks, J.F1(Chief_14_blocks));
Chief_14.Method(N.landed, J.F0(Chief_14_landed));
Thief_15.Setup(default(Val));
Thief_15.ctor = (Fn)J.F2(Thief_15_ctor).o;
Thief_15.Method(N.hop, J.F0(Thief_15_hop));
Thief_15.Method(N.gust, J.F2(Thief_15_gust));
Thief_15.Method(N.update, J.F1(Thief_15_update));
Missions_16.Setup(default(Val));
Missions_16.ctor = (Fn)J.F1(Missions_16_ctor).o;
Missions_16.Method(N.token, J.F2(Missions_16_token));
Missions_16.Method(N.stone, J.F2(Missions_16_stone));
Missions_16.Method(N.shard, J.F2(Missions_16_shard));
Missions_16.Method(N.showShard, J.F3(Missions_16_showShard));
Missions_16.Method(N.extra, J.F4(Missions_16_extra));
Missions_16.Method(N.kinds, J.F1(Missions_16_kinds));
Missions_16.Method(N.gust, J.F2(Missions_16_gust));
Missions_16.Method(N.count, J.F0(Missions_16_count));
Missions_16.Method(N.total, J.F0(Missions_16_total));
Missions_16.Method(N.open, J.F1(Missions_16_open));
Missions_16.Method(N.done, J.F2(Missions_16_done));
Missions_16.Method(N.restore, J.F0(Missions_16_restore));
Missions_16.Method(N.win, J.F3(Missions_16_win));
Missions_16.Method(N.rows, J.F1(Missions_16_rows));
Missions_16.Getter(N.active, J.F0(Missions_16_get_active));
Missions_16.Method(N.pound, J.F2(Missions_16_pound));
Missions_16.Method(N.updateSky, J.F2(Missions_16_updateSky));
Missions_16.Method(N.breakStone, J.F2(Missions_16_breakStone));
Missions_16.Method(N.update, J.F1(Missions_16_update));
return default(Val);
}
public static Val Chief_14_ctor(Val self, Val pos_17, Val scene_18, Val isle_19, Val name_20) { _ = M_entities.Gloomling_69_ctor(self, pos_17, scene_18, isle_19);
_ = J.Set(self, N.name, ref S[0], name_20);
_ = J.Set(self, N.hp, ref S[2], J.Set(self, N.maxHp, ref S[1], 10d));
_ = J.Set(self, N.speed, ref S[3], 3.4d);
_ = J.Set(self, N.reach, ref S[4], 2.6d);
_ = J.Set(self, N.reward, ref S[5], 20d);
_ = J.Set(self, N.fearless, ref S[6], true);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[7]), N.scale, ref S[8]), N.setScalar, ref S[9], 2.1d);
_ = J.Set(self, N.flipped, ref S[10], 0d);
_ = J.Set(self, N.thrown, ref S[11], false);
_ = J.Set(self, N.chief, ref S[12], true);
return default(Val);
}
public static Val Chief_14_blocks(Val self, Val heavy_21) { return (Val)((((J.Gn(self, N.flipped, ref S[14]) <= 0d) && !J.T(heavy_21)) && (Lib.Random() < 0.5d)));
}
public static Val Chief_14_landed(Val self) { if (J.T(J.Get(self, N.thrown, ref S[15]))) { _ = J.Set(self, N.flipped, ref S[16], 3d);
_ = J.Set(self, N.stun, ref S[17], 3d);
_ = J.Set(self, N.thrown, ref S[18], false);
_ = M_audio.sfx_20((Val)("land"), 1d);
}
return default(Val);
}
public static Val Thief_15_ctor(Val self, Val G_22, Val perches_23) { Val g_24 = default(Val);
Val grey_26 = default(Val);
_ = J.Set(self, N.G, ref S[19], G_22);
_ = J.Set(self, N.perches, ref S[20], perches_23);
_ = J.Set(self, N.at, ref S[21], 0d);
_ = J.Set(self, N.pos, ref S[23], J.M(J.At(perches_23, 0d), N.clone, ref S[22]));
_ = J.Set(self, N.from, ref S[26], J.M(J.Get(self, N.pos, ref S[24]), N.clone, ref S[25]));
_ = J.Set(self, N.to, ref S[29], J.M(J.Get(self, N.pos, ref S[27]), N.clone, ref S[28]));
_ = J.Set(self, N.state, ref S[30], "perch");
_ = J.Set(self, N.t, ref S[31], 0d);
_ = J.Set(self, N.seen, ref S[32], false);
g_24 = (Val)new Three.Group();
Val white_25 = (Val)new Three.MeshLambertMaterial(J.O(L4, 15922422d));
grey_26 = (Val)new Three.MeshLambertMaterial(J.O(L4, 9082530d));
Val beak_27 = (Val)new Three.MeshLambertMaterial(J.O(L4, 15773744d));
Val body_28 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.5d, 10d, 8d), white_25);
_ = J.M(J.Get(body_28, N.scale, ref S[33]), N.set, ref S[34], 0.8d, 0.75d, 1.3d);
_ = J.Set(J.Get(body_28, N.position, ref S[36]), N.y, ref S[37], 0.55d);
_ = J.M(g_24, N.add, ref S[38], body_28);
Val head_29 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.3d, 10d, 8d), white_25);
_ = J.M(J.Get(head_29, N.position, ref S[39]), N.set, ref S[40], 0d, 0.95d, 0.5d);
_ = J.M(g_24, N.add, ref S[41], head_29);
Val b_30 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.09d, 0.42d, 6d), beak_27);
_ = J.Set(J.Get(b_30, N.rotation, ref S[43]), N.x, ref S[44], (Math.PI / 2d));
_ = J.M(J.Get(b_30, N.position, ref S[45]), N.set, ref S[46], 0d, 0.9d, 0.86d);
_ = J.M(g_24, N.add, ref S[47], b_30);
{ Arr t4 = (kept146 ??= J.It(J.A((-1d), 1d))); for (int it4 = 0; it4 < t4.n; it4++) { Val sx_33 = t4.a[it4];
{ Val e_34 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.06d, 6d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L4, 1052688d)));
_ = J.M(J.Get(e_34, N.position, ref S[48]), N.set, ref S[49], (J.N(sx_33) * 0.17d), 1.02d, 0.68d);
_ = J.M(g_24, N.add, ref S[50], e_34);
} } }
Val cap_31 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.31d, 10d, 6d, 0d, 6.283d, 0d, 1.2d), (Val)new Three.MeshLambertMaterial(J.O(L4, 2763316d)));
_ = J.M(J.Get(cap_31, N.position, ref S[51]), N.set, ref S[52], 0d, 0.98d, 0.48d);
_ = J.Set(J.Get(cap_31, N.rotation, ref S[54]), N.x, ref S[55], (-0.4d));
_ = J.M(g_24, N.add, ref S[56], cap_31);
_ = J.Set(self, N.wings, ref S[63], J.M(J.A((-1d), 1d), N.map, ref S[57], J.F1((_5, sx_35) => { Val w_36 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.3d, 0.06d, 0.5d), grey_26);
_ = J.M(J.Get(w_36, N.geometry, ref S[58]), N.translate, ref S[59], (J.N(sx_35) * 0.65d), 0d, 0d);
_ = J.M(J.Get(w_36, N.position, ref S[60]), N.set, ref S[61], (J.N(sx_35) * 0.3d), 0.7d, 0d);
_ = J.M(g_24, N.add, ref S[62], w_36);
return w_36;
})));
Val loot_32 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.22d), (Val)new Three.MeshBasicMaterial(J.O(L4, 16765530d)));
_ = J.M(J.Get(loot_32, N.position, ref S[64]), N.set, ref S[65], 0d, 0.78d, 1.05d);
_ = J.M(g_24, N.add, ref S[66], loot_32);
_ = J.Set(self, N.loot, ref S[67], loot_32);
_ = J.M(J.Get(g_24, N.scale, ref S[68]), N.setScalar, ref S[69], 1.3d);
_ = J.M(J.Get(g_24, N.position, ref S[70]), N.copy, ref S[71], J.Get(self, N.pos, ref S[72]));
_ = J.M(J.Get(G_22, N.scene, ref S[73]), N.add, ref S[74], g_24);
_ = M_levels.placeNew_13(g_24);
_ = J.Set(J.Get(g_24, N.userData, ref S[76]), N.level, ref S[77], "tide");
_ = J.Set(self, N.o, ref S[78], g_24);
return default(Val);
}
public static Val Thief_15_hop(Val self) { Val pl_37 = J.Get(J.Get(J.Get(self, N.G, ref S[79]), N.player, ref S[80]), N.pos, ref S[81]);
double best_38 = (-1d);
double bd_39 = (-1d);
{ double k_40 = 1d;
for (; (k_40 <= 3d); k_40++) { { double i_41 = (J.N(J.Add(J.Get(self, N.at, ref S[82]), (Val)(k_40))) % J.Len(J.Get(self, N.perches, ref S[83])));
Val q_42 = J.At(J.Get(self, N.perches, ref S[84]), i_41);
double d_43 = Lib.Hypot((J.Xn(q_42, ref S[85]) - J.Xn(pl_37, ref S[86])), (J.Zn(q_42, ref S[87]) - J.Zn(pl_37, ref S[88])));
if ((d_43 > bd_39)) { _ = (bd_39 = d_43);
_ = (best_38 = i_41);
}
} } }
_ = J.Set(self, N.at, ref S[89], best_38);
_ = J.M(J.Get(self, N.from, ref S[90]), N.copy, ref S[91], J.Get(self, N.pos, ref S[92]));
_ = J.M(J.Get(self, N.to, ref S[93]), N.copy, ref S[94], J.At(J.Get(self, N.perches, ref S[95]), best_38));
_ = J.Set(self, N.state, ref S[96], "fly");
_ = J.Set(self, N.t, ref S[97], 0d);
_ = J.Set(self, N.dur, ref S[101], Lib.Max(1.2d, (J.N(J.M(J.Get(self, N.from, ref S[98]), N.distanceTo, ref S[99], J.Get(self, N.to, ref S[100]))) / 10d)));
_ = M_audio.sfx_20((Val)("gust"), 0.5d);
return default(Val);
}
public static Val Thief_15_gust(Val self, Val pl_44, Val f_45) { if ((J.Eq(J.Get(self, N.state, ref S[102]), (Val)("dazed")) || J.Eq(J.Get(self, N.state, ref S[103]), (Val)("caught")))) { return (Val)(false);
}
double dx_46 = (J.Xn(J.Get(self, N.pos, ref S[104]), ref S[105]) - J.Xn(J.Get(pl_44, N.pos, ref S[106]), ref S[107]));
double dz_47 = (J.Zn(J.Get(self, N.pos, ref S[108]), ref S[109]) - J.Zn(J.Get(pl_44, N.pos, ref S[110]), ref S[111]));
double d_48 = Lib.Hypot(dx_46, dz_47);
if ((((d_48 > 14d) || (Math.Abs((J.Yn(J.Get(self, N.pos, ref S[116]), ref S[117]) - J.Yn(J.Get(pl_44, N.pos, ref S[118]), ref S[119]))) > 8d)) || ((((dx_46 * J.Xn(f_45, ref S[122])) + (dz_47 * J.Zn(f_45, ref S[123]))) / d_48) < 0.6d))) { return (Val)(false);
}
_ = J.Set(self, N.state, ref S[124], "fall");
_ = J.Set(self, N.t, ref S[125], 0d);
_ = J.M(J.Get(self, N.from, ref S[126]), N.copy, ref S[127], J.Get(self, N.pos, ref S[128]));
_ = J.M(J.M(J.Get(self, N.to, ref S[129]), N.copy, ref S[130], J.Get(self, N.pos, ref S[131])), N.addScaledVector, ref S[132], f_45, 2.5d);
_ = J.Set(J.Get(self, N.to, ref S[142]), N.y, ref S[143], J.M(J.Get(self, N.G, ref S[134]), N.groundAt, ref S[135], J.X(J.Get(self, N.to, ref S[136]), ref S[137]), J.Z(J.Get(self, N.to, ref S[138]), ref S[139]), (J.Yn(J.Get(self, N.pos, ref S[140]), ref S[141]) + 1d)));
_ = M_audio.sfx_20((Val)("hit"), 1d);
return (Val)(true);
}
public static Val Thief_15_update(Val self, Val dt_49) { Val G_50 = J.Get(self, N.G, ref S[144]);
Val pl_51 = J.Get(J.Get(G_50, N.player, ref S[145]), N.pos, ref S[146]);
Val o_52 = J.Get(self, N.o, ref S[147]);
_ = J.Set(self, N.t, ref S[149], J.Add(J.Get(self, N.t, ref S[148]), dt_49));
double d_53 = Lib.Hypot((J.Xn(pl_51, ref S[150]) - J.Xn(J.Get(self, N.pos, ref S[151]), ref S[152])), (J.Zn(pl_51, ref S[153]) - J.Zn(J.Get(self, N.pos, ref S[154]), ref S[155])));
if ((!J.T(J.Get(self, N.seen, ref S[156])) && (d_53 < 18d))) { _ = J.Set(self, N.seen, ref S[157], true);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(J.Get(G_50, N.ui, ref S[158]), N.banner, ref S[159], "a thief!", "Nab the gull", "It has a sun shard");
}
if (J.Eq(J.Get(self, N.state, ref S[160]), (Val)("perch"))) { if (((d_53 < 8.5d) && J.T(J.Get(self, N.seen, ref S[161])))) { _ = J.M(self, N.hop, ref S[162]);
}
_ = J.M(J.Get(self, N.wings, ref S[163]), N.forEach, ref S[164], J.F2((_9, w_54, j_55) => (Val)(J.Set(J.Get(w_54, N.rotation, ref S[166]), N.z, ref S[167], ((J.T(j_55) ? (-1d) : 1d) * 0.1d)))));
} else if (J.Eq(J.Get(self, N.state, ref S[168]), (Val)("fly"))) { double u_56 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[169])) / J.Gn(self, N.dur, ref S[170])));
_ = J.M(J.Get(self, N.pos, ref S[171]), N.lerpVectors, ref S[172], J.Get(self, N.from, ref S[173]), J.Get(self, N.to, ref S[174]), u_56);
_ = J.Set(J.Tmp(out Val t9, J.Get(self, N.pos, ref S[175])), N.y, ref S[177], (J.Yn(t9, ref S[176]) + (Lib.Sin((u_56 * Math.PI)) * 5d)));
_ = J.Set(J.Get(o_52, N.rotation, ref S[187]), N.y, ref S[188], Lib.Atan2((J.Xn(J.Get(self, N.to, ref S[179]), ref S[180]) - J.Xn(J.Get(self, N.from, ref S[181]), ref S[182])), (J.Zn(J.Get(self, N.to, ref S[183]), ref S[184]) - J.Zn(J.Get(self, N.from, ref S[185]), ref S[186]))));
_ = J.M(J.Get(self, N.wings, ref S[189]), N.forEach, ref S[190], J.F2((_10, w_57, j_58) => (Val)(J.Set(J.Get(w_57, N.rotation, ref S[193]), N.z, ref S[194], (((J.T(j_58) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[192])) * 14d))) * 0.7d)))));
if ((u_56 >= 1d)) { _ = J.Set(self, N.state, ref S[195], "perch");
_ = J.Set(self, N.t, ref S[196], 0d);
}
} else if (J.Eq(J.Get(self, N.state, ref S[197]), (Val)("fall"))) { double u_59 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[198])) / 0.6d));
_ = J.M(J.Get(self, N.pos, ref S[199]), N.lerpVectors, ref S[200], J.Get(self, N.from, ref S[201]), J.Get(self, N.to, ref S[202]), u_59);
_ = J.Set(J.Get(o_52, N.rotation, ref S[204]), N.z, ref S[205], (u_59 * 1.4d));
if ((u_59 >= 1d)) { _ = J.Set(self, N.state, ref S[206], "dazed");
_ = J.Set(self, N.t, ref S[207], 0d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[208]), J.O(L5, 16d, 16777215d, 3d, 0.6d, 0.3d));
}
} else if (J.Eq(J.Get(self, N.state, ref S[209]), (Val)("dazed"))) { _ = J.Set(J.Get(o_52, N.rotation, ref S[211]), N.z, ref S[212], 1.4d);
if ((Lib.Random() < (J.N(dt_49) * 6d))) { _ = M_fx.burst_22((J.T(J.Get(self, N.v, ref S[213])) ? J.M(J.M(J.Get(self, N.v, ref S[214]), N.copy, ref S[215], J.Get(self, N.pos, ref S[216])), N.setY, ref S[217], (J.Yn(J.Get(self, N.pos, ref S[218]), ref S[219]) + 1.4d)) : J.Set(self, N.v, ref S[222], J.M(J.Get(self, N.pos, ref S[220]), N.clone, ref S[221]))), J.O(L5, 1d, 16773280d, 1d, 0.5d, 0.25d));
}
if (((d_53 < 1.8d) && (Math.Abs((J.Yn(pl_51, ref S[226]) - J.Yn(J.Get(self, N.pos, ref S[227]), ref S[228]))) < 2d))) { _ = J.Set(self, N.state, ref S[229], "caught");
_ = J.Set(self, N.t, ref S[230], 0d);
_ = J.Set(J.Get(self, N.loot, ref S[232]), N.visible, ref S[233], false);
return (Val)("caught");
}
if ((J.N(J.Get(self, N.t, ref S[235])) > 4.5d)) { _ = J.Set(J.Get(o_52, N.rotation, ref S[237]), N.z, ref S[238], 0d);
_ = J.M(self, N.hop, ref S[239]);
}
} else if (J.Eq(J.Get(self, N.state, ref S[240]), (Val)("caught"))) { _ = J.Set(J.Tmp(out Val t16, J.Get(self, N.pos, ref S[241])), N.y, ref S[243], (J.Yn(t16, ref S[242]) + (J.N(dt_49) * 6d)));
_ = J.M(J.Get(self, N.wings, ref S[244]), N.forEach, ref S[245], J.F2((_11, w_60, j_61) => (Val)(J.Set(J.Get(w_60, N.rotation, ref S[248]), N.z, ref S[249], (((J.T(j_61) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[247])) * 16d))) * 0.7d)))));
_ = J.Set(J.Get(o_52, N.rotation, ref S[251]), N.z, ref S[252], 0d);
if ((J.N(J.Get(self, N.t, ref S[254])) > 3d)) { _ = J.Set(o_52, N.visible, ref S[255], false);
_ = J.Set(self, N.state, ref S[256], "gone");
}
}




_ = J.M(J.Get(o_52, N.position, ref S[257]), N.copy, ref S[258], J.Get(self, N.pos, ref S[259]));
return Val.Null;
}
public static Val Missions_16_ctor(Val self, Val G_62) { _ = J.Set(self, N.G, ref S[260], G_62);
Val s_63 = J.Get(G_62, N.scene, ref S[261]);
Val st_64 = J.Get(G_62, N.state, ref S[262]);
_ = J.Set(st_64, N.missions, ref S[264], (J.T(out Val t19, J.Get(st_64, N.missions, ref S[263])) ? t19 : (Val)J.O0()));
Val M_65 = J.Get(st_64, N.missions, ref S[265]);
{ Arr t20 = (kept147 ??= J.It(J.A("tokens", "chief", "stones", "seen"))); for (int it20 = 0; it20 < t20.n; it20++) { Val k_66 = t20.a[it20];
{ _ = J.SetK(M_65, k_66, (J.T(out Val t21, J.GetK(M_65, k_66)) ? t21 : (Val)J.O0()));
} } }
_ = J.Set(self, N.tokens, ref S[266], (Val)J.O0());
_ = J.Set(self, N.stones, ref S[267], (Val)J.O0());
_ = J.Set(self, N.sky, ref S[268], (Val)J.O0());
_ = J.Set(self, N.extras, ref S[269], (Val)J.O0());
_ = J.Set(self, N.chiefs, ref S[270], (Val)J.O0());
_ = J.Set(self, N.chiefAt, ref S[271], (Val)J.O0());
_ = J.Set(self, N.shards, ref S[272], (Val)J.O0());
{ Arr t22 = J.It(ISLES_13); for (int it22 = 0; it22 < t22.n; it22++) { Val id_67 = t22.a[it22];
{ Val isl_68 = default(Val);
Val R_69 = default(Val);
Val r_70 = default(Val);
Val m_71 = default(Val);
isl_68 = J.M(M_world.ISLANDS_121, N.find, ref S[273], J.F1((_13, i_74) => (Val)(J.Eq(J.Get(i_74, N.id, ref S[274]), id_67))));
R_69 = J.Get(isl_68, N.R, ref S[275]);
r_70 = M_world.rng_19((9000d + (J.N(J.Get(isl_68, N.seed, ref S[276])) * 31d)));
m_71 = J.GetK(MISSIONS_12, id_67);
bool ok_72(Val p_75) => ((((!J.T((J.NN(out Val t23, J.Get(G_62, N.dune, ref S[277])) ? J.M(t23, N.pitAt, ref S[278], J.X(p_75, ref S[279]), J.Z(p_75, ref S[280])) : default(Val))) && !J.T(J.M(J.Get(G_62, N.platforms, ref S[281]), N.some, ref S[282], J.F1((_15, q_76) => (J.T(out Val t24, J.Get(q_76, N.solid, ref S[283])) ? (Val)((Lib.Hypot((J.Xn(p_75, ref S[289]) - J.Xn(q_76, ref S[290])), (J.Zn(p_75, ref S[291]) - J.Zn(q_76, ref S[292]))) < (J.Gn(q_76, N.r, ref S[293]) + 1.2d))) : t24))))) && (!J.T(J.Get(G_62, N.cinder, ref S[294])) || !J.T(J.Len(J.M(J.Get(G_62, N.cinder, ref S[295]), N.cellsNear, ref S[296], J.X(p_75, ref S[297]), J.Z(p_75, ref S[298]), 2.6d))))) && (!J.Eq(id_67, (Val)("tide")) || (J.Yn(p_75, ref S[302]) > J.N(J.Add(J.Add(J.Get(isl_68, N.cy, ref S[303]), J.Get(M_world.TSEA_70, N.high, ref S[304])), (Val)(0.6d)))))) && !J.T((J.NN(out Val t25, J.Get(isl_68, N.wet, ref S[305])) ? J.CS(t25, isl_68, ((J.Xn(p_75, ref S[306]) - J.Gn(isl_68, N.cx, ref S[307])) / J.N((J.T(out Val t26, J.Get(isl_68, N.S, ref S[308])) ? t26 : (Val)(1d)))), ((J.Zn(p_75, ref S[309]) - J.Gn(isl_68, N.cz, ref S[310])) / J.N((J.T(out Val t27, J.Get(isl_68, N.S, ref S[311])) ? t27 : (Val)(1d))))) : default(Val))));
Val spot_73(double minR_77, double maxR_78, double up_79) { { double k_80 = 0d;
for (; (k_80 < 90d); k_80++) { { double a_81 = (J.N(J.C(r_70)) * 6.283d);
double d_82 = (J.N(R_69) * (minR_77 + (J.N(J.C(r_70)) * (maxR_78 - minR_77))));
Val p_83 = M_world.P_139(id_67, (Lib.Cos(a_81) * d_82), (Lib.Sin(a_81) * d_82), up_79);
Val q_84 = M_world.surfaceAt_130(J.Xn(p_83, ref S[312]), J.Zn(p_83, ref S[313]));
if ((((J.T(q_84) && J.Eq(J.Get(q_84, N.id, ref S[314]), id_67)) && (Math.Abs(((J.Yn(q_84, ref S[317]) + up_79) - J.Yn(p_83, ref S[318]))) < 0.2d)) && ok_72(q_84))) { return p_83;
}
} } }
return M_world.P_139(id_67, 0d, 0d, up_79);
}
_ = J.SetK(J.Get(M_65, N.tokens, ref S[321]), id_67, (J.T(out Val t29, J.GetK(J.Get(M_65, N.tokens, ref S[320]), id_67)) ? t29 : J.A(0d, 0d, 0d, 0d, 0d, 0d, 0d, 0d)));
_ = J.SetK(J.Get(M_65, N.stones, ref S[324]), id_67, (J.T(out Val t31, J.GetK(J.Get(M_65, N.stones, ref S[323]), id_67)) ? t31 : J.A(0d, 0d, 0d)));
_ = J.SetK(J.Get(self, N.tokens, ref S[330]), id_67, J.M(J.GetK(J.Get(M_65, N.tokens, ref S[326]), id_67), N.map, ref S[327], J.F2((_17, got_85, i_86) => { Val p_87 = spot_73(0.2d, 0.82d, ((J.N(i_86) < 3d) ? 2.5d : 1d));
Val o_88 = J.M(self, N.token, ref S[328], m_71, p_87);
_ = J.Set(o_88, N.visible, ref S[329], false);
return J.O(L6, p_87, o_88, !!J.T(got_85));
})));
_ = J.SetK(J.Get(self, N.stones, ref S[335]), id_67, J.M(J.GetK(J.Get(M_65, N.stones, ref S[332]), id_67), N.map, ref S[333], J.F2((_18, b_89, i_90) => { Val p_91 = spot_73(0.25d, 0.75d, 0d);
Val o_92 = J.M(self, N.stone, ref S[334], m_71, p_91);
return J.O(L7, p_91, o_92, !!J.T(b_89));
})));
_ = J.SetK(J.Get(self, N.chiefAt, ref S[337]), id_67, spot_73(0.3d, 0.6d, 0d));
{ Arr t35 = J.It(J.M(self, N.kinds, ref S[338], id_67)); for (int it35 = 0; it35 < t35.n; it35++) { Val k_93 = t35.a[it35];
{ _ = J.SetK(J.Get(self, N.shards, ref S[341]), string.Concat(J.S(id_67), "-", J.S(k_93)), J.M(self, N.shard, ref S[340], id_67, k_93));
} } }
if (J.T(J.Get(m_71, N.sky, ref S[342]))) { double a0_95 = default(double);
double dir_96 = default(double);
Val ringMat_94() => (Val)new Three.MeshBasicMaterial(J.O(L8, 16765562d, true, 0.3d, Three.AdditiveBlending, false));
a0_95 = (J.N(J.C(r_70)) * 6.283d);
dir_96 = ((J.N(J.C(r_70)) < 0.5d) ? 1d : (-1d));
_ = J.SetK(J.Get(self, N.sky, ref S[363]), id_67, J.O(L9, false, 0d, 0d, Lib.Array_from(J.O(L10, 10d), J.F2((_20, __97, k_98) => { double a_99 = (a0_95 + (((dir_96 * J.N(k_98)) / 10d) * 6.283d));
double rr_100 = ((J.N(R_69) * J.N((J.T(out Val t38, J.Get(isl_68, N.S, ref S[344])) ? t38 : (Val)(1d)))) * (0.45d + (0.2d * Lib.Sin((J.N(k_98) * 1.7d)))));
Val p_101 = (Val)new Three.Vector3((J.Gn(isl_68, N.cx, ref S[345]) + (Lib.Cos(a_99) * rr_100)), (((J.Gn(isl_68, N.cy, ref S[346]) + 15d) + (9d * Lib.Sin(((J.N(k_98) * 0.9d) + 1d)))) + (J.N(J.C(r_70)) * 3d)), (J.Gn(isl_68, N.cz, ref S[347]) + (Lib.Sin(a_99) * rr_100)));
Val o_102 = (Val)new Three.Mesh((J.T(out Val t39, J.Get(self, N.ringGeo, ref S[348])) ? t39 : J.Set(self, N.ringGeo, ref S[349], (Val)new Three.TorusGeometry(3.2d, 0.28d, 8d, 36d))), ringMat_94());
_ = J.M(J.Get(o_102, N.position, ref S[350]), N.copy, ref S[351], p_101);
_ = J.M(o_102, N.lookAt, ref S[352], (J.Gn(isl_68, N.cx, ref S[353]) + (Lib.Cos((a_99 + (dir_96 * 0.3d))) * rr_100)), J.Y(p_101, ref S[354]), (J.Gn(isl_68, N.cz, ref S[355]) + (Lib.Sin((a_99 + (dir_96 * 0.3d))) * rr_100)));
_ = J.Set(J.Get(o_102, N.userData, ref S[357]), N.level, ref S[358], id_67);
_ = J.M(J.Get(J.Get(self, N.G, ref S[359]), N.scene, ref S[360]), N.add, ref S[361], o_102);
_ = M_levels.placeNew_13(o_102);
_ = J.Set(o_102, N.visible, ref S[362], false);
return J.O(L11, p_101, o_102);
}))));
}
if (J.T(J.Get(m_71, N.thief, ref S[364]))) { _ = J.Set(self, N.perches, ref S[374], J.M(Lib.Array_from(J.O(L10, 9d), J.F2((_21, __103, i_104) => spot_73((0.3d + ((J.N(i_104) % 3d) * 0.17d)), (0.4d + ((J.N(i_104) % 3d) * 0.17d)), 0.05d))), N.sort, ref S[365], J.F2((_22, a_105, b_106) => (Val)((Lib.Atan2((J.Zn(a_105, ref S[366]) - J.Gn(isl_68, N.cz, ref S[367])), (J.Xn(a_105, ref S[368]) - J.Gn(isl_68, N.cx, ref S[369]))) - Lib.Atan2((J.Zn(b_106, ref S[370]) - J.Gn(isl_68, N.cz, ref S[371])), (J.Xn(b_106, ref S[372]) - J.Gn(isl_68, N.cx, ref S[373]))))))));
}
} } }
_ = J.Set(st_64, N.shards, ref S[376], (J.T(out Val t41, J.Get(st_64, N.shards, ref S[375])) ? t41 : (Val)J.O0()));
_ = J.Set(self, N.gate, ref S[377], M_voyage.SUN_GATE_15);
_ = J.Set(self, N.v, ref S[378], (Val)new Three.Vector3());
return default(Val);
}
public static Val Missions_16_token(Val self, Val m_107, Val p_108) { Val g_109 = (Val)new Three.Group();
Val mat_110 = (Val)new Three.MeshBasicMaterial(J.O(L4, J.Get(m_107, N.col, ref S[379])));
Val geo_111 = (J.Eq(J.Get(m_107, N.tok, ref S[380]), (Val)("cog")) ? (Val)new Three.TorusGeometry(0.26d, 0.1d, 5d, 8d) : (J.Eq(J.Get(m_107, N.tok, ref S[381]), (Val)("flake")) ? (Val)new Three.OctahedronGeometry(0.34d, 0d) : (J.Eq(J.Get(m_107, N.tok, ref S[382]), (Val)("glass")) ? (Val)new Three.ConeGeometry(0.22d, 0.6d, 5d) : (J.Eq(J.Get(m_107, N.tok, ref S[383]), (Val)("feather")) ? (Val)new Three.ConeGeometry(0.14d, 0.75d, 6d) : (J.Eq(J.Get(m_107, N.tok, ref S[384]), (Val)("star")) ? (Val)new Three.OctahedronGeometry(0.32d) : (J.Eq(J.Get(m_107, N.tok, ref S[385]), (Val)("pearl")) ? (Val)new Three.SphereGeometry(0.27d, 12d, 8d) : (Val)new Three.TetrahedronGeometry(0.34d)))))));
Val mesh_112 = (Val)new Three.Mesh(geo_111, mat_110);
_ = J.M(g_109, N.add, ref S[386], mesh_112);
Val rim_113 = (Val)new Three.Mesh(geo_111, (Val)new Three.MeshBasicMaterial(J.O(L12, 2365968d, Three.BackSide)));
_ = J.M(J.Get(rim_113, N.scale, ref S[387]), N.setScalar, ref S[388], 1.25d);
_ = J.M(g_109, N.add, ref S[389], rim_113);
_ = J.M(J.Get(g_109, N.position, ref S[390]), N.copy, ref S[391], p_108);
_ = J.M(J.Get(J.Get(self, N.G, ref S[392]), N.scene, ref S[393]), N.add, ref S[394], g_109);
_ = M_levels.placeNew_13(g_109);
return g_109;
}
public static Val Missions_16_stone(Val self, Val m_114, Val p_115) { Val g_116 = (Val)new Three.Group();
Val body_117 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.75d, 0.95d, 1.1d, 7d), (Val)new Three.MeshLambertMaterial(J.O(L4, 6973040d)));
_ = J.Set(J.Get(body_117, N.position, ref S[396]), N.y, ref S[397], 0.55d);
_ = J.M(g_116, N.add, ref S[398], body_117);
Val cap_118 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.75d, 7d, 5d, 0d, 6.283d, 0d, 1.4d), J.Get(body_117, N.material, ref S[399]));
_ = J.Set(J.Get(cap_118, N.position, ref S[401]), N.y, ref S[402], 1.08d);
_ = J.M(g_116, N.add, ref S[403], cap_118);
Val seam_119 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.8d, 0.06d, 4d, 14d), (Val)new Three.MeshBasicMaterial(J.O(L4, J.Get(m_114, N.col, ref S[404]))));
_ = J.Set(J.Get(seam_119, N.rotation, ref S[406]), N.x, ref S[407], (Math.PI / 2d));
_ = J.Set(J.Get(seam_119, N.position, ref S[409]), N.y, ref S[410], 0.9d);
_ = J.M(g_116, N.add, ref S[411], seam_119);
_ = J.M(J.Get(g_116, N.position, ref S[412]), N.copy, ref S[413], p_115);
_ = J.M(J.Get(J.Get(self, N.G, ref S[414]), N.scene, ref S[415]), N.add, ref S[416], g_116);
_ = M_levels.placeNew_13(g_116);
_ = J.M(J.Get(J.Get(self, N.G, ref S[417]), N.platforms, ref S[418]), N.push, ref S[419], J.O(L13, J.X(p_115, ref S[420]), J.Z(p_115, ref S[421]), 0.95d, (J.Yn(p_115, ref S[422]) + 1.4d), J.Y(p_115, ref S[423]), true));
_ = J.Set(J.Get(g_116, N.userData, ref S[429]), N.plat, ref S[430], J.At(J.Get(J.Get(self, N.G, ref S[425]), N.platforms, ref S[426]), (J.Len(J.Get(J.Get(self, N.G, ref S[427]), N.platforms, ref S[428])) - 1d)));
return g_116;
}
public static Val Missions_16_shard(Val self, Val id_120, Val k_121) { Val g_122 = (Val)new Three.Group();
Val gold_123 = (Val)new Three.MeshBasicMaterial(J.O(L4, 16765530d));
Val dark_124 = (Val)new Three.MeshBasicMaterial(J.O(L12, 5913096d, Three.BackSide));
{ Arr t47 = (kept148 ??= J.It(J.A(J.A(1d, 1.6d), J.A(1.6d, 1d)))); for (int it47 = 0; it47 < t47.n; it47++) { Val sx_126 = J.At(t47.a[it47], 0d);
Val sy_127 = J.At(t47.a[it47], 1d);
{ Val m_128 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.55d), gold_123);
_ = J.M(J.Get(m_128, N.scale, ref S[431]), N.set, ref S[432], (J.N(sx_126) * 0.55d), (J.N(sy_127) * 0.95d), 0.35d);
_ = J.M(g_122, N.add, ref S[433], m_128);
Val e_129 = J.M(m_128, N.clone, ref S[434]);
_ = J.Set(e_129, N.material, ref S[435], dark_124);
_ = J.M(J.Get(e_129, N.scale, ref S[436]), N.multiplyScalar, ref S[437], 1.12d);
_ = J.M(g_122, N.add, ref S[438], e_129);
} } }
Val core_125 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.22d, 10d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L4, 16774872d)));
_ = J.M(g_122, N.add, ref S[439], core_125);
_ = J.Set(g_122, N.visible, ref S[440], false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[441]), N.scene, ref S[442]), N.add, ref S[443], g_122);
_ = M_levels.placeNew_13(g_122);
return J.O(L14, string.Concat(J.S(id_120), "-", J.S(k_121)), id_120, k_121, g_122, (Val)new Three.Vector3(), false, (J.NN(out Val t48, J.GetK(MISSIONS_12, id_120)) ? J.GetK(t48, k_121) : default(Val)));
}
public static Val Missions_16_showShard(Val self, Val sh_130, Val at_131, Val quiet_132) { _ = J.M(J.Get(sh_130, N.p, ref S[444]), N.copy, ref S[445], at_131);
_ = J.M(J.Get(J.Get(sh_130, N.o, ref S[446]), N.position, ref S[447]), N.copy, ref S[448], at_131);
_ = J.Set(J.Get(sh_130, N.o, ref S[450]), N.visible, ref S[451], true);
_ = J.Set(sh_130, N.shown, ref S[452], true);
if (!J.T(quiet_132)) { _ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(at_131, J.O(L5, 60d, 16765530d, 7d, 1.1d, 0.55d));
}
return default(Val);
}
public static Val Missions_16_extra(Val self, Val id_133, Val k_134, Val name_135, Val p27_3) { Val open_136 = J.Def(p27_3) ? p27_3 : J.F0((_28) => (Val)(true));
Val sh_137 = J.SetK(J.Get(self, N.shards, ref S[455]), string.Concat(J.S(id_133), "-", J.S(k_134)), J.M(self, N.shard, ref S[454], id_133, k_134));
_ = J.Set(sh_137, N.name, ref S[456], name_135);
_ = J.M(J.SetK(J.Get(self, N.extras, ref S[459]), id_133, (J.T(out Val t52, J.GetK(J.Get(self, N.extras, ref S[458]), id_133)) ? t52 : J.A())), N.push, ref S[460], J.O(L15, k_134, name_135, open_136));
if ((J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[461]), N.state, ref S[462]), N.solved, ref S[463]), string.Concat("m-", J.S(J.Get(sh_137, N.id, ref S[464]))))) && !J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[465]), N.state, ref S[466]), N.shards, ref S[467]), J.Get(sh_137, N.id, ref S[468]))))) { _ = J.M(self, N.showShard, ref S[469], sh_137, M_world.P_139(id_133, 0d, 0d, 2.2d), true);
}
return sh_137;
}
public static Val Missions_16_kinds(Val self, Val id_138) { Val m_139 = J.GetK(MISSIONS_12, id_138);
return (Val)J.A0().Add("tokens").Add("chief").Add("stones").AddAll((J.T(J.Get(m_139, N.thief, ref S[470])) ? J.A("thief") : J.A())).AddAll((J.T(J.Get(m_139, N.sky, ref S[471])) ? J.A("sky") : J.A()));
}
public static Val Missions_16_gust(Val self, Val pl_140, Val f_141) { if (((J.T(J.Get(self, N.thief, ref S[472])) && J.Eq(J.Get(J.Get(self, N.G, ref S[473]), N.level, ref S[474]), (Val)("tide"))) && J.T(J.M(self, N.open, ref S[475], "tide")))) { _ = J.M(J.Get(self, N.thief, ref S[476]), N.gust, ref S[477], pl_140, f_141);
}
return default(Val);
}
public static Val Missions_16_count(Val self) { return (Val)(J.KeyN((J.T(out Val t53, J.Get(J.Get(J.Get(self, N.G, ref S[478]), N.state, ref S[479]), N.shards, ref S[480])) ? t53 : (Val)J.O0())));
}
public static Val Missions_16_total(Val self) { return (Val)(J.KeyN(J.Get(self, N.shards, ref S[481])));
}
public static Val Missions_16_open(Val self, Val id_142) { return (Val)((!!J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[482]), N.state, ref S[483]), J.Get(J.GetK(MISSIONS_12, id_142), N.flag, ref S[484]))) && !J.T((J.NN(out Val t56, J.Get(J.Get(self, N.G, ref S[485]), N.showpiece, ref S[486])) && J.NN(out Val t55, J.GetK(t56, id_142)) ? J.Get(t55, N.busy, ref S[487]) : default(Val)))));
}
public static Val Missions_16_done(Val self, Val id_143, Val k_144) { return (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[488]), N.state, ref S[489]), N.solved, ref S[490]), string.Concat("m-", J.S(id_143), "-", J.S(k_144)))));
}
public static Val Missions_16_restore(Val self) { Val st_145 = J.Get(J.Get(self, N.G, ref S[491]), N.state, ref S[492]);
{ Arr t57 = J.It(ISLES_13); for (int it57 = 0; it57 < t57.n; it57++) { Val id_146 = t57.a[it57];
{ { Arr t58 = J.It(J.GetK(J.Get(self, N.stones, ref S[493]), id_146)); for (int it58 = 0; it58 < t58.n; it58++) { Val s_147 = t58.a[it58];
{ if (J.T(J.Get(s_147, N.broken, ref S[494]))) { _ = J.M(self, N.breakStone, ref S[495], s_147, true);
}
} } }
{ Arr t59 = J.It(J.M(self, N.kinds, ref S[496], id_146)); for (int it59 = 0; it59 < t59.n; it59++) { Val k_148 = t59.a[it59];
{ Val sh_149 = J.GetK(J.Get(self, N.shards, ref S[497]), string.Concat(J.S(id_146), "-", J.S(k_148)));
if ((J.T(J.GetK(J.Get(st_145, N.solved, ref S[498]), string.Concat("m-", J.S(J.Get(sh_149, N.id, ref S[499]))))) && !J.T(J.GetK(J.Get(st_145, N.shards, ref S[500]), J.Get(sh_149, N.id, ref S[501]))))) { _ = J.M(self, N.showShard, ref S[502], sh_149, M_world.P_139(id_146, 0d, 0d, 2.2d), true);
}
} } }
} } }
return default(Val);
}
public static Val Missions_16_win(Val self, Val id_150, Val k_151, Val at_152) { Val G_153 = J.Get(self, N.G, ref S[503]);
if (J.T(J.GetK(J.Get(J.Get(G_153, N.state, ref S[504]), N.solved, ref S[505]), string.Concat("m-", J.S(id_150), "-", J.S(k_151))))) { return default(Val);
}
_ = J.SetK(J.Get(J.Get(G_153, N.state, ref S[508]), N.solved, ref S[509]), string.Concat("m-", J.S(id_150), "-", J.S(k_151)), 1d);
_ = J.M(self, N.showShard, ref S[510], J.GetK(J.Get(self, N.shards, ref S[511]), string.Concat(J.S(id_150), "-", J.S(k_151))), J.M(J.M(J.Get(self, N.v, ref S[512]), N.copy, ref S[513], at_152), N.setY, ref S[514], (J.Yn(at_152, ref S[515]) + 1.8d)));
_ = J.M(J.Get(G_153, N.ui, ref S[516]), N.hint, ref S[517], "A sun shard", 4d);
_ = J.M(G_153, N.save, ref S[518]);
return default(Val);
}
public static Val Missions_16_rows(Val self, Val id_154) { Val ex_155 = J.M(J.M((J.T(out Val t61, J.GetK(J.Get(self, N.extras, ref S[519]), id_154)) ? t61 : J.A()), N.filter, ref S[520], J.F1((_38, e_160) => J.M(e_160, N.open, ref S[521]))), N.map, ref S[522], J.F1((_39, e_161) => J.O(L16, J.Get(e_161, N.name, ref S[523]), (J.T(J.M(self, N.done, ref S[524], id_154, J.Get(e_161, N.k, ref S[525]))) ? 1d : 0d), 1d)));
if ((!J.T(J.GetK(MISSIONS_12, id_154)) || !J.T(J.M(self, N.open, ref S[526], id_154)))) { return ex_155;
}
Val sky_156 = ((J.T(J.Get(J.GetK(MISSIONS_12, id_154), N.sky, ref S[527])) && J.T(J.Get(J.Get(J.Get(self, N.G, ref S[528]), N.state, ref S[529]), N.ray, ref S[530]))) ? J.A(J.O(L16, J.Get(J.GetK(MISSIONS_12, id_154), N.sky, ref S[531]), (J.T(J.M(self, N.done, ref S[532], id_154, "sky")) ? 1d : 0d), 1d)) : J.A());
Val t_157 = J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[533]), N.state, ref S[534]), N.missions, ref S[535]), N.tokens, ref S[536]), id_154);
Val s_158 = J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[537]), N.state, ref S[538]), N.missions, ref S[539]), N.stones, ref S[540]), id_154);
Val m_159 = J.GetK(MISSIONS_12, id_154);
return J.M(J.A(J.O(L16, J.Get(m_159, N.tokens, ref S[541]), (J.T(J.M(self, N.done, ref S[542], id_154, "tokens")) ? (Val)(8d) : J.M(t_157, N.reduce, ref S[543], J.F2((_40, a_162, c_163) => J.Add(a_162, c_163)), 0d)), 8d), J.O(L16, J.Get(m_159, N.chief, ref S[544]), (J.T(J.M(self, N.done, ref S[545], id_154, "chief")) ? 1d : 0d), 1d), J.O(L16, J.Get(m_159, N.stones, ref S[546]), (J.T(J.M(self, N.done, ref S[547], id_154, "stones")) ? (Val)(3d) : J.M(s_158, N.reduce, ref S[548], J.F2((_41, a_164, c_165) => J.Add(a_164, c_165)), 0d)), 3d)), N.concat, ref S[549], (J.T(J.Get(m_159, N.thief, ref S[550])) ? J.A(J.O(L16, J.Get(m_159, N.thief, ref S[551]), (J.T(J.M(self, N.done, ref S[552], id_154, "thief")) ? 1d : 0d), 1d)) : J.A()), sky_156, ex_155);
}
public static Val Missions_16_get_active(Val self) { Val c_166 = J.GetK(J.Get(self, N.chiefs, ref S[553]), J.Get(J.Get(self, N.G, ref S[554]), N.level, ref S[555]));
return (((J.T(c_166) && !J.T(J.Get(c_166, N.dead, ref S[556]))) && J.T(J.Get(c_166, N.awake, ref S[557]))) ? c_166 : Val.Null);
}
public static Val Missions_16_pound(Val self, Val p_167, Val r_168) { Val id_169 = default(Val);
id_169 = J.Get(J.Get(self, N.G, ref S[558]), N.level, ref S[559]);
if ((!J.T(J.GetK(J.Get(self, N.stones, ref S[560]), id_169)) || !J.T(J.M(self, N.open, ref S[561], id_169)))) { return default(Val);
}
_ = J.M(J.GetK(J.Get(self, N.stones, ref S[562]), id_169), N.forEach, ref S[563], J.F2((_44, s_170, i_171) => { if (((!J.T(J.Get(s_170, N.broken, ref S[564])) && (Lib.Hypot((J.Xn(J.Get(s_170, N.p, ref S[571]), ref S[572]) - J.Xn(p_167, ref S[573])), (J.Zn(J.Get(s_170, N.p, ref S[574]), ref S[575]) - J.Zn(p_167, ref S[576]))) < (J.N(r_168) * 0.75d))) && (Math.Abs((J.Yn(p_167, ref S[580]) - J.Yn(J.Get(s_170, N.p, ref S[581]), ref S[582]))) < 2.2d))) { _ = J.M(self, N.breakStone, ref S[583], s_170);
_ = J.SetK(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[588]), N.state, ref S[589]), N.missions, ref S[590]), N.stones, ref S[591]), id_169), i_171, 1d);
Val n_172 = J.M(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[592]), N.state, ref S[593]), N.missions, ref S[594]), N.stones, ref S[595]), id_169), N.reduce, ref S[596], J.F2((_45, a_173, c_174) => J.Add(a_173, c_174)), 0d);
if (J.Eq(n_172, (Val)(3d))) { _ = J.M(self, N.win, ref S[597], id_169, "stones", J.Get(s_170, N.p, ref S[598]));
} else { _ = J.M(J.Get(J.Get(self, N.G, ref S[599]), N.ui, ref S[600]), N.hint, ref S[601], string.Concat(J.S(J.Get(J.GetK(MISSIONS_12, id_169), N.stones, ref S[602])), " &nbsp; ", J.S(n_172), " / 3"), 4d);
}
_ = J.M(J.Get(self, N.G, ref S[603]), N.save, ref S[604]);
}
return default(Val);
}));
return default(Val);
}
public static Val Missions_16_updateSky(Val self, Val id_175, Val dt_176) { Val G_177 = default(Val);
Val k_178 = default(Val);
Val done_179 = default(Val);
bool met_180 = default(bool);
G_177 = J.Get(self, N.G, ref S[605]);
k_178 = J.GetK(J.Get(self, N.sky, ref S[606]), id_175);
done_179 = J.M(self, N.done, ref S[607], id_175, "sky");
met_180 = !!J.T(J.Get(J.Get(G_177, N.state, ref S[608]), N.ray, ref S[609]));
Val pl_181 = J.Get(J.Get(G_177, N.player, ref S[610]), N.pos, ref S[611]);
double LIMIT_182 = 45d;
_ = J.M(J.Get(k_178, N.rings, ref S[612]), N.forEach, ref S[613], J.F2((_47, g_185, i_186) => { _ = J.Set(J.Get(g_185, N.o, ref S[618]), N.visible, ref S[619], ((met_180 && !J.T(done_179)) && (J.T(J.Get(k_178, N.on, ref S[615])) ? J.Ge(i_186, J.Get(k_178, N.i, ref S[617])) : true)));
_ = J.Set(J.Get(J.Get(g_185, N.o, ref S[624]), N.material, ref S[625]), N.opacity, ref S[626], (J.T(J.Get(k_178, N.on, ref S[622])) ? (J.Eq(i_186, J.Get(k_178, N.i, ref S[623])) ? 0.95d : 0.25d) : (J.Eq(i_186, (Val)(0d)) ? 0.9d : 0.15d)));
_ = J.M(J.Get(J.Get(g_185, N.o, ref S[627]), N.scale, ref S[628]), N.setScalar, ref S[629], ((J.T(J.Get(k_178, N.on, ref S[630])) && J.Eq(i_186, J.Get(k_178, N.i, ref S[631]))) ? (1d + (Lib.Sin((J.N(J.Get(G_177, N.time, ref S[632])) * 6d)) * 0.05d)) : ((J.Eq(i_186, (Val)(0d)) && !J.T(J.Get(k_178, N.on, ref S[633]))) ? 1.2d : 0.85d)));
return default(Val);
}));
if ((J.T(done_179) || !met_180)) { return default(Val);
}
Val riding_183 = (J.NN(out Val t66, J.Get(G_177, N.ray, ref S[634])) ? J.Get(t66, N.riding, ref S[635]) : default(Val));
Val cur_184 = J.GetK(J.Get(k_178, N.rings, ref S[636]), (J.T(J.Get(k_178, N.on, ref S[637])) ? J.Get(k_178, N.i, ref S[638]) : (Val)(0d)));
if ((J.T(riding_183) && (J.N(J.M(J.Get(cur_184, N.p, ref S[646]), N.distanceTo, ref S[647], J.M(J.Get(self, N.v, ref S[648]), N.set, ref S[649], J.X(pl_181, ref S[650]), (J.Yn(pl_181, ref S[651]) + 0.6d), J.Z(pl_181, ref S[652])))) < 3.6d))) { if (!J.T(J.Get(k_178, N.on, ref S[653]))) { _ = J.Set(k_178, N.on, ref S[654], true);
_ = J.Set(k_178, N.i, ref S[655], 0d);
_ = J.Set(k_178, N.t, ref S[656], 0d);
_ = J.M(J.Get(G_177, N.ui, ref S[657]), N.banner, ref S[658], "a ring course", J.Get(J.GetK(MISSIONS_12, id_175), N.sky, ref S[659]), string.Concat(J.S(LIMIT_182), " seconds"));
}
_ = (J.N(J.Set(k_178, N.i, ref S[661], J.N(J.Get(k_178, N.i, ref S[660])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.Get(cur_184, N.p, ref S[662]), J.O(L5, 30d, 16765562d, 6d, 0.6d, 0.5d));
if ((J.N(J.Get(k_178, N.i, ref S[665])) >= J.Len(J.Get(k_178, N.rings, ref S[666])))) { _ = J.Set(k_178, N.on, ref S[667], false);
_ = J.M(self, N.win, ref S[668], id_175, "sky", J.Get(cur_184, N.p, ref S[669]));
return default(Val);
}
_ = J.M(J.Get(G_177, N.ui, ref S[670]), N.hint, ref S[671], string.Concat(new string[] { J.S(J.Get(k_178, N.i, ref S[672])), " / ", J.S(J.Len(J.Get(k_178, N.rings, ref S[673]))), " &nbsp; ", J.S(Math.Ceiling((LIMIT_182 - J.N(J.Get(k_178, N.t, ref S[674]))))), " s" }), 2d);
}
if (J.T(J.Get(k_178, N.on, ref S[675]))) { _ = J.Set(k_178, N.t, ref S[677], J.Add(J.Get(k_178, N.t, ref S[676]), dt_176));
if (((J.N(J.Get(k_178, N.t, ref S[679])) > LIMIT_182) || (!J.T(riding_183) && (J.N(J.Get(k_178, N.t, ref S[681])) > 2d)))) { _ = J.Set(k_178, N.on, ref S[682], false);
_ = M_audio.sfx_20((Val)("fall"), 1d);
_ = J.M(J.Get(G_177, N.ui, ref S[683]), N.hint, ref S[684], (J.T(riding_183) ? "Out of time. The first ring is waiting." : "The course ends when you leave Loft."), 4d);
}
}
return default(Val);
}
public static Val Missions_16_breakStone(Val self, Val s_187, Val quiet_188) { _ = J.Set(s_187, N.broken, ref S[685], true);
_ = J.Set(J.Get(s_187, N.o, ref S[687]), N.visible, ref S[688], false);
double i_189 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[689]), N.platforms, ref S[690]), N.indexOf, ref S[691], J.Get(J.Get(J.Get(s_187, N.o, ref S[692]), N.userData, ref S[693]), N.plat, ref S[694])));
if ((i_189 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[695]), N.platforms, ref S[696]), N.splice, ref S[697], i_189, 1d);
}
if (!J.T(quiet_188)) { _ = M_audio.sfx_20((Val)("terra"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(J.Get(self, N.G, ref S[698]), N.shake, ref S[699], 0.3d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.v, ref S[700]), N.copy, ref S[701], J.Get(s_187, N.p, ref S[702])), N.setY, ref S[703], (J.Yn(J.Get(s_187, N.p, ref S[704]), ref S[705]) + 1d)), J.O(L5, 30d, 10131104d, 6d, 0.7d, 0.5d));
}
return default(Val);
}
public static Val Missions_16_update(Val self, Val dt_190) { Val G_191 = default(Val);
Val id_192 = default(Val);
Val st_193 = default(Val);
Val pl_195 = default(Val);
G_191 = J.Get(self, N.G, ref S[706]);
id_192 = J.Get(G_191, N.level, ref S[707]);
st_193 = J.Get(G_191, N.state, ref S[708]);
{ Arr t68 = J.Walk(J.Get(self, N.shards, ref S[709])); for (int it68 = 0; it68 < t68.n; it68++) { string k_197 = J.S(t68.a[it68]);
{ Val sh_198 = J.GetK(J.Get(self, N.shards, ref S[710]), k_197);
if ((!J.T(J.Get(sh_198, N.shown, ref S[711])) || J.T(J.GetK(J.Get(st_193, N.shards, ref S[712]), k_197)))) { continue;
}
_ = J.Set(J.Tmp(out Val t69, J.Get(J.Get(sh_198, N.o, ref S[713]), N.rotation, ref S[714])), N.y, ref S[716], (J.Yn(t69, ref S[715]) + (J.N(dt_190) * 2.6d)));
_ = J.Set(J.Get(J.Get(sh_198, N.o, ref S[722]), N.position, ref S[723]), N.y, ref S[724], (J.Yn(J.Get(sh_198, N.p, ref S[719]), ref S[720]) + (Lib.Sin((J.N(J.Get(G_191, N.time, ref S[721])) * 2d)) * 0.25d)));
Val pl_199 = J.Get(J.Get(G_191, N.player, ref S[725]), N.pos, ref S[726]);
if ((!J.T(J.Get(G_191, N.cut, ref S[727])) && (Lib.Hypot((J.Xn(pl_199, ref S[740]) - J.Xn(J.Get(J.Get(sh_198, N.o, ref S[741]), N.position, ref S[742]), ref S[743])), ((J.Yn(pl_199, ref S[744]) + 1d) - J.Yn(J.Get(J.Get(sh_198, N.o, ref S[745]), N.position, ref S[746]), ref S[747])), (J.Zn(pl_199, ref S[748]) - J.Zn(J.Get(J.Get(sh_198, N.o, ref S[749]), N.position, ref S[750]), ref S[751]))) < 1.8d))) { _ = J.SetK(J.Get(st_193, N.shards, ref S[753]), k_197, 1d);
_ = J.Set(J.Get(sh_198, N.o, ref S[755]), N.visible, ref S[756], false);
_ = J.M(G_191, N.save, ref S[757]);
_ = J.M(G_191, N.celebrate, ref S[758], "Sun shard", J.Get(sh_198, N.name, ref S[759]), string.Concat(J.S(J.M(self, N.count, ref S[760])), " of ", J.S(J.M(self, N.total, ref S[761]))));
}
} } }
if (!J.T(J.GetK(MISSIONS_12, id_192))) { return default(Val);
}
Val on_194 = J.M(self, N.open, ref S[762], id_192);
{ Arr t73 = J.It(J.GetK(J.Get(self, N.tokens, ref S[763]), id_192)); for (int it73 = 0; it73 < t73.n; it73++) { Val t_200 = t73.a[it73];
{ _ = J.Set(J.Get(t_200, N.o, ref S[766]), N.visible, ref S[767], (J.T(out Val t75, on_194) ? (Val)(!J.T(J.Get(t_200, N.got, ref S[765]))) : t75));
} } }
if (!J.T(on_194)) { return default(Val);
}
if (((!J.T(J.GetK(J.Get(J.Get(st_193, N.missions, ref S[768]), N.seen, ref S[769]), id_192)) && !J.T(J.Get(G_191, N.cut, ref S[770]))) && !J.Eq(J.Get(G_191, N.mode, ref S[771]), (Val)("title")))) { _ = J.SetK(J.Get(J.Get(st_193, N.missions, ref S[774]), N.seen, ref S[775]), id_192, 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[776]), N.banner, ref S[777], "three missions", (J.T(out Val t77, (J.NN(out Val t78, J.Get(G_191, N.isleName, ref S[778])) ? J.CS(t78, G_191, id_192) : default(Val))) ? t77 : id_192), "Look for them on the list");
_ = J.M(G_191, N.save, ref S[779]);
}
pl_195 = J.Get(J.Get(G_191, N.player, ref S[780]), N.pos, ref S[781]);
_ = J.M(J.GetK(J.Get(self, N.tokens, ref S[782]), id_192), N.forEach, ref S[783], J.F2((_50, t_201, i_202) => { if (J.T(J.Get(t_201, N.got, ref S[784]))) { return default(Val);
}
_ = J.Set(J.Tmp(out Val t79, J.Get(J.Get(t_201, N.o, ref S[785]), N.rotation, ref S[786])), N.y, ref S[788], (J.Yn(t79, ref S[787]) + (J.N(dt_190) * 2.2d)));
_ = J.Set(J.Get(J.Get(t_201, N.o, ref S[794]), N.position, ref S[795]), N.y, ref S[796], (J.Yn(J.Get(t_201, N.p, ref S[791]), ref S[792]) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_191, N.time, ref S[793])) * 2.4d)), i_202))) * 0.15d)));
if ((Lib.Hypot((J.Xn(pl_195, ref S[806]) - J.Xn(J.Get(t_201, N.p, ref S[807]), ref S[808])), ((J.Yn(pl_195, ref S[809]) + 0.9d) - J.Yn(J.Get(t_201, N.p, ref S[810]), ref S[811])), (J.Zn(pl_195, ref S[812]) - J.Zn(J.Get(t_201, N.p, ref S[813]), ref S[814]))) < 1.25d)) { _ = J.Set(t_201, N.got, ref S[815], true);
_ = J.SetK(J.GetK(J.Get(J.Get(st_193, N.missions, ref S[818]), N.tokens, ref S[819]), id_192), i_202, 1d);
Val n_203 = J.M(J.GetK(J.Get(J.Get(st_193, N.missions, ref S[820]), N.tokens, ref S[821]), id_192), N.reduce, ref S[822], J.F2((_51, a_204, c_205) => J.Add(a_204, c_205)), 0d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_fx.burst_22(J.Get(t_201, N.p, ref S[823]), J.O(L5, 24d, J.Get(J.GetK(MISSIONS_12, id_192), N.col, ref S[824]), 5d, 0.6d, 0.4d));
_ = J.M(J.Get(G_191, N.ui, ref S[825]), N.hint, ref S[826], string.Concat(J.S(J.Get(J.GetK(MISSIONS_12, id_192), N.tokens, ref S[827])), " &nbsp; ", J.S(n_203), " / 8"), 3d);
if (J.Eq(n_203, (Val)(8d))) { _ = J.M(self, N.win, ref S[828], id_192, "tokens", J.Get(t_201, N.p, ref S[829]));
}
_ = J.M(G_191, N.save, ref S[830]);
}
return default(Val);
}));
{ Arr t82 = J.It(J.GetK(J.Get(self, N.stones, ref S[831]), id_192)); for (int it82 = 0; it82 < t82.n; it82++) { Val s_206 = t82.a[it82];
{ if (!J.T(J.Get(s_206, N.broken, ref S[832]))) { _ = J.M(J.Get(J.Get(J.At(J.Get(J.Get(s_206, N.o, ref S[833]), N.children, ref S[834]), 2d), N.material, ref S[835]), N.color, ref S[836]), N.setHex, ref S[837], (((Lib.Hypot((J.Xn(pl_195, ref S[844]) - J.Xn(J.Get(s_206, N.p, ref S[845]), ref S[846])), (J.Zn(pl_195, ref S[847]) - J.Zn(J.Get(s_206, N.p, ref S[848]), ref S[849]))) < 6d) && (Lib.Sin((J.N(J.Get(G_191, N.time, ref S[851])) * 8d)) > 0d)) ? (Val)(16777215d) : J.Get(J.GetK(MISSIONS_12, id_192), N.col, ref S[852])));
}
} } }
if (((!J.T(J.M(self, N.done, ref S[853], id_192, "chief")) && !J.T(J.GetK(J.Get(self, N.chiefs, ref S[854]), id_192))) && !J.T(J.Get(G_191, N.cut, ref S[855])))) { Val c_207 = default(Val);
c_207 = J.SetK(J.Get(self, N.chiefs, ref S[861]), id_192, J.New((Val)Chief_14, J.GetK(J.Get(self, N.chiefAt, ref S[857]), id_192), J.Get(G_191, N.scene, ref S[858]), id_192, J.M(J.Get(J.GetK(MISSIONS_12, id_192), N.chief, ref S[859]), N.replace, ref S[860], Lib.Regex(" (by|in|keeps).*", ""), "")));
_ = J.Set(c_207, N.awake, ref S[862], false);
_ = J.M(J.Get(G_191, N.gloomlings, ref S[863]), N.push, ref S[864], c_207);
_ = J.Set(c_207, N.onDie, ref S[867], J.F0((_52) => J.M(self, N.win, ref S[865], id_192, "chief", J.Get(c_207, N.pos, ref S[866]))));
}
Val c_196 = J.GetK(J.Get(self, N.chiefs, ref S[868]), id_192);
if (((((J.T(c_196) && !J.T(J.Get(c_196, N.dead, ref S[869]))) && !J.T(J.Get(c_196, N.awake, ref S[870]))) && !J.T(J.Get(G_191, N.celeb, ref S[871]))) && (Lib.Hypot((J.Xn(pl_195, ref S[878]) - J.Xn(J.Get(c_196, N.pos, ref S[879]), ref S[880])), (J.Zn(pl_195, ref S[881]) - J.Zn(J.Get(c_196, N.pos, ref S[882]), ref S[883]))) < 14d))) { _ = J.Set(c_196, N.awake, ref S[884], true);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[885]), N.banner, ref S[886], "a chief stands its ground", J.Get(c_196, N.name, ref S[887]), "Throw it onto its back first");
}
if ((J.T(c_196) && !J.T(J.Get(c_196, N.awake, ref S[888])))) { _ = J.Set(c_196, N.stun, ref S[889], 1d);
}
if (((J.T(c_196) && J.T(J.Get(c_196, N.dead, ref S[890]))) && !J.T(J.M(self, N.done, ref S[891], id_192, "chief")))) { _ = J.M(self, N.win, ref S[892], id_192, "chief", J.Get(c_196, N.pos, ref S[893]));
}
if (J.T(J.GetK(J.Get(self, N.sky, ref S[894]), id_192))) { _ = J.M(self, N.updateSky, ref S[895], id_192, dt_190);
}
if ((J.T(J.Get(J.GetK(MISSIONS_12, id_192), N.thief, ref S[896])) && !J.T(J.M(self, N.done, ref S[897], id_192, "thief")))) { if (!J.T(J.Get(self, N.thief, ref S[898]))) { _ = J.Set(self, N.thief, ref S[900], J.New((Val)Thief_15, G_191, J.Get(self, N.perches, ref S[899])));
}
if (J.Eq(J.M(J.Get(self, N.thief, ref S[901]), N.update, ref S[902], dt_190), (Val)("caught"))) { _ = M_audio.sfx_20((Val)("pop"), 1d);
_ = J.M(self, N.win, ref S[903], id_192, "thief", J.Get(J.Get(self, N.thief, ref S[904]), N.pos, ref S[905]));
}
}
return default(Val);
}
}
}
