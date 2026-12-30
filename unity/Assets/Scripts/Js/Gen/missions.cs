// Written by unity/tools/translate from src/missions.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_missions {
static readonly Site[] S = new Site[721];
static readonly Lit L0 = new Lit(N.main, N.mist, N.gale, N.dusk, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.bub, N.tee, N.sway, N.gliss, N.mum, N.span, N.slip, N.lode, N.trun, N.wool, N.weir, N.tind, N.year, N.ring, N.roll, N.cap, N.echo, N.prism, N.storm, N.dune, N.moon, N.bloom, N.tide);
static readonly Lit L1 = new Lit(N.chief, N.flag);
static readonly Lit L2 = new Lit(N.chief, N.flag, N.thief);
static readonly Lit L3 = new Lit(N.color, N.transparent, N.opacity, N.side, N.depthWrite);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L6 = new Lit(N.color);
static readonly Lit L7 = new Lit(N.id, N.isle, N.k, N.name);
static readonly Lit L8 = new Lit(N.length);
static readonly Lit L9 = new Lit(N.k, N.name, N.open);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L11 = new Lit(N.k, N.t, N.n, N.of);
public static Val MISSIONS_14;
public static Val ISLES_15;
public static Val v3_16;
public static double CHIEF_HP_17;
public static double CHIEF_ROUND_18;
public static double RING_V_19;
public static double RING_R_20;
public static readonly Cls Chief_21 = new Cls("Chief");
public static readonly Cls Thief_22 = new Cls("Thief");
public static readonly Cls Missions_23 = new Cls("Missions");
static Arr kept196;
static Arr kept197;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; MISSIONS_14 = default(Val); ISLES_15 = default(Val); v3_16 = default(Val); CHIEF_HP_17 = default(double); CHIEF_ROUND_18 = default(double); RING_V_19 = default(double); RING_R_20 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_entities.Init();
M_fx.Init();
M_audio.Init();
M_levels.Init();
M_road.Init();
Main();
}
static Val Main() { Val self = default(Val);
MISSIONS_14 = J.O(L0, J.O(L1, "The Ash Chief by the old mill", "heart"), J.O(L1, "The Mire Chief in the reeds", "heart2"), J.O(L1, "The Cliff Chief keeps watch", "heart4"), J.O(L1, "The Dusk Chief in the deep dark", "heart5"), J.O(L1, "The Slag Chief on the black ridge", "heart6"), J.O(L1, "The Spout Chief among the fountains", "heart7"), J.O(L1, "The Drift Chief on the far shore", "heart8"), J.O(L1, "The Hollow Chief under the nests", "heart9"), J.O(L1, "The Frost Chief in the snow", "heart10"), J.O(L1, "The Gear Chief in the works", "heart11"), J.O(L1, "The Bubble Chief on the sand bar", "heart20"), J.O(L1, "The Teeter Chief by the windmill", "heart21"), J.O(L1, "The Bough Chief among the roots", "heart31"), J.O(L1, "The Floe Chief by the needle", "heart34"), J.O(L1, "The Green Chief by the maypoles", "heart33"), J.O(L1, "The Crag Chief by the towers", "heart32"), J.O(L1, "The Kiln Chief by the pits", "heart30"), J.O(L1, "The Rust Chief among the stones", "heart29"), J.O(L1, "The Yard Chief among the sidings", "heart28"), J.O(L1, "The Bell Chief by the walls", "heart27"), J.O(L1, "The Sluice Chief on the terraces", "heart26"), J.O(L1, "The Smoulder Chief in the stubble", "heart25"), J.O(L1, "The Bramble Chief in the old wood", "heart24"), J.O(L1, "The Ring Chief by the standing stones", "heart23"), J.O(L1, "The Tumble Chief on the summit", "heart22"), J.O(L1, "The Cap Chief under the gills", "heart19"), J.O(L1, "The Echo Chief in the mist", "heart18"), J.O(L1, "The Prism Chief among the crystals", "heart17"), J.O(L1, "The Gale Chief on the moor", "heart16"), J.O(L1, "The Sand Chief in the sinks", "heart15"), J.O(L1, "The Hollow Chief in the crater", "heart14"), J.O(L1, "The Thorn Chief in the ferns", "heart13"), J.O(L2, "The Brine Chief on the beach", "heart12", "Catch Nab, the gull thief"));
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
Missions_23.Setup(default(Val));
Missions_23.ctor = (Fn)J.F1(Missions_23_ctor).o;
Missions_23.Method(N.extra, J.F4(Missions_23_extra));
Missions_23.Method(N.kinds, J.F1(Missions_23_kinds));
Missions_23.Method(N.gust, J.F2(Missions_23_gust));
Missions_23.Method(N.count, J.F0(Missions_23_count));
Missions_23.Method(N.total, J.F0(Missions_23_total));
Missions_23.Method(N.open, J.F1(Missions_23_open));
Missions_23.Method(N.done, J.F2(Missions_23_done));
Missions_23.Method(N.win, J.F3(Missions_23_win));
Missions_23.Method(N.rows, J.F1(Missions_23_rows));
Missions_23.Getter(N.active, J.F0(Missions_23_get_active));
Missions_23.Method(N.pound, J.F0(Missions_23_pound));
Missions_23.Method(N.update, J.F1(Missions_23_update));
return default(Val);
}
public static Val Chief_21_ctor(Val self, Val pos_24, Val scene_25, Val isle_26, Val name_27) { _ = M_entities.Gloomling_69_ctor(self, pos_24, scene_25, isle_26);
_ = J.Set(self, N.name, ref S[0], name_27);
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
_ = J.Set(self, N.ring, ref S[19], (Val)new Three.Mesh((Val)new Three.RingGeometry(0.86d, 1d, 56d), (Val)new Three.MeshBasicMaterial(J.O(L3, 16756832d, true, 0.8d, Three.DoubleSide, false))));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[22]), N.rotation, ref S[23]), N.x, ref S[24], ((-Math.PI) / 2d));
_ = J.Set(J.Get(self, N.ring, ref S[26]), N.visible, ref S[27], false);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[33]), N.userData, ref S[34]), N.level, ref S[35], J.Get(J.Get(J.Get(self, N.obj, ref S[30]), N.userData, ref S[31]), N.level, ref S[32]));
_ = J.M(scene_25, N.add, ref S[36], J.Get(self, N.ring, ref S[37]));
_ = M_levels.placeNew_13(J.Get(self, N.ring, ref S[38]));
_ = J.Set(self, N.ringR, ref S[39], 0d);
return default(Val);
}
public static Val Chief_21_get_round(Val self) { return (Val)(Lib.Min(2d, Math.Floor(((J.Gn(self, N.maxHp, ref S[40]) - J.Gn(self, N.hp, ref S[41])) / CHIEF_ROUND_18))));
}
public static Val Chief_21_damage(Val self, Val n_28, Val from_29, Val G_30, Val knock_31, Val heavy_32) { if ((J.T(J.Get(self, N.dead, ref S[42])) || !J.T(J.Get(self, N.awake, ref S[43])))) { return (Val)(false);
}
bool open_33 = (J.Eq(J.Get(self, N.mode, ref S[44]), (Val)("down")) && (J.N(J.Get(self, N.open, ref S[46])) > 0d));
if (!open_33) { Val thrown_34 = (J.T(out Val t4, J.Get(self, N.thrown, ref S[47])) ? t4 : heavy_32);
_ = J.Set(self, N.thrown, ref S[48], false);
if (((J.T(thrown_34) && (J.Gn(self, N.throwCd, ref S[50]) <= 0d)) && !J.Eq(J.Get(self, N.mode, ref S[51]), (Val)("lunge")))) { _ = J.Set(self, N.throwCd, ref S[52], 9d);
_ = J.Set(self, N.left, ref S[53], 0d);
_ = J.M(self, N.tumble, ref S[54], G_30, false);
return (Val)(true);
}
_ = J.Set(self, N.hitT, ref S[55], 0.12d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = M_fx.burst_22(J.M(v3_16, N.set, ref S[56], J.X(J.Get(self, N.pos, ref S[57]), ref S[58]), (J.Yn(J.Get(self, N.pos, ref S[59]), ref S[60]) + 2d), J.Z(J.Get(self, N.pos, ref S[61]), ref S[62])), J.O(L4, 8d, 14673663d, 5d, 0.3d, 0.3d));
_ = J.M(G_30, N.hintOnce, ref S[63], "chief-hide", "Its thick hide blocks your attacks. Dodge when it charges, or get it to crash into something hard, and it'll fall on its back.", 9d);
return (Val)(false);
}
_ = (n_28 = (Val)(Lib.Min(Lib.Min(J.N(J.Add(n_28, (Val)(((J.Gn(self, N.soak, ref S[65]) > 0d) ? 1d : 0d)))), (CHIEF_ROUND_18 - J.N(J.Get(self, N.took, ref S[66])))), J.Gn(self, N.hp, ref S[67]))));
_ = J.Set(self, N.thrown, ref S[68], false);
if ((J.N(n_28) <= 0d)) { return (Val)(false);
}
_ = J.Set(self, N.took, ref S[70], J.Add(J.Get(self, N.took, ref S[69]), n_28));
_ = J.Set(self, N.hp, ref S[72], (J.Gn(self, N.hp, ref S[71]) - J.N(n_28)));
_ = J.Set(self, N.hitT, ref S[73], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = J.M(G_30, N.hitStop, ref S[74], ((J.Gn(self, N.hp, ref S[76]) <= 0d) ? 0.14d : 0.06d));
_ = J.M(G_30, N.shake, ref S[77], 0.25d);
_ = M_fx.burst_22(J.M(v3_16, N.set, ref S[78], J.X(J.Get(self, N.pos, ref S[79]), ref S[80]), (J.Yn(J.Get(self, N.pos, ref S[81]), ref S[82]) + 1.4d), J.Z(J.Get(self, N.pos, ref S[83]), ref S[84])), J.O(L4, 14d, 12165887d, 5d, 0.5d, 0.5d));
if ((J.Gn(self, N.hp, ref S[86]) <= 0d)) { _ = J.M(self, N.die, ref S[87], G_30, true);
} else if ((J.N(J.Get(self, N.took, ref S[89])) >= CHIEF_ROUND_18)) { _ = J.M(self, N.rise, ref S[90], G_30);
}

return (Val)(true);
}
public static Val Chief_21_freeze(Val self) { _ = J.Set(self, N.soak, ref S[91], 0d);
_ = J.Set(self, N.stun, ref S[93], Lib.Max(J.Gn(self, N.stun, ref S[92]), 0.8d));
_ = M_audio.sfx_20((Val)("ice"), 1d);
return default(Val);
}
public static Val Chief_21_rise(Val self, Val G_35) { _ = J.Set(self, N.open, ref S[94], 0d);
_ = J.Set(self, N.mode, ref S[95], "stalk");
_ = J.Set(self, N.atkCd, ref S[96], 1.6d);
_ = J.Set(self, N.leap, ref S[97], true);
_ = J.Set(self, N.air, ref S[98], true);
_ = J.M(J.Get(self, N.vel, ref S[99]), N.set, ref S[100], 0d, 13d, 0d);
_ = M_audio.sfx_20((Val)("growl"), 1d);
if ((J.Eq(J.Get(self, N.round, ref S[101]), (Val)(1d)) && !J.T(J.Len(J.Get(self, N.helpers, ref S[102]))))) { { Arr t5 = (kept196 ??= J.It(J.A((-1d), 1d))); for (int it5 = 0; it5 < t5.n; it5++) { Val s_36 = t5.a[it5];
{ Val at_37 = J.M(J.Get(self, N.pos, ref S[103]), N.clone, ref S[104]);
_ = J.Set(at_37, N.x, ref S[106], (J.Xn(at_37, ref S[105]) + (J.N(s_36) * 5d)));
_ = J.Set(at_37, N.y, ref S[110], M_world.groundAt_143(J.Xn(at_37, ref S[107]), J.Zn(at_37, ref S[108]), (J.Yn(at_37, ref S[109]) + 6d)));
if ((J.Yn(at_37, ref S[112]) > (-100000000d))) { Val g_38 = J.New((Val)M_entities.Gloomling_69, at_37, J.Get(G_35, N.scene, ref S[113]), J.Get(self, N.isle, ref S[114]));
_ = J.M(J.Get(self, N.helpers, ref S[115]), N.push, ref S[116], g_38);
_ = J.M(J.Get(G_35, N.gloomlings, ref S[117]), N.push, ref S[118], g_38);
_ = M_fx.burst_22(at_37, J.O(L4, 24d, 6967216d, 5d, 0.6d, 0.6d));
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
public static Val Chief_21_tumble(Val self, Val G_39, Val perfect_40) { if ((J.T(perfect_40) && (J.N(J.Get(self, N.left, ref S[126])) > 0d))) { _ = J.M(self, N.again, ref S[127]);
return default(Val);
}
_ = M_entities.Gloomling_69_tumble(self, G_39, perfect_40);
_ = J.Set(self, N.open, ref S[128], (J.T(perfect_40) ? 3.4d : 2.8d));
_ = J.Set(self, N.took, ref S[129], 0d);
_ = J.Set(self, N.left, ref S[130], 0d);
_ = J.M(G_39, N.hintOnce, ref S[131], "chief-open", "It is on its back. Hit it with everything you have!", 5d);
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
public static Val Chief_21_fight(Val self, Val dt_41, Val G_42) { Val was_43 = J.Get(self, N.mode, ref S[139]);
Val busy_44 = M_entities.Gloomling_69_fight(self, dt_41, G_42);
if ((J.Eq(J.Get(self, N.mode, ref S[140]), (Val)("tell")) && J.Eq(was_43, (Val)("stalk")))) { _ = J.Set(self, N.left, ref S[142], J.Get(self, N.round, ref S[141]));
}
if (((J.Eq(J.Get(self, N.mode, ref S[143]), (Val)("rest")) && J.Eq(was_43, (Val)("lunge"))) && (J.N(J.Get(self, N.left, ref S[145])) > 0d))) { _ = J.Set(G_42, N.gloomTurn, ref S[146], self);
_ = J.M(self, N.again, ref S[147]);
}
if ((((J.Eq(J.Get(self, N.mode, ref S[148]), (Val)("stalk")) && J.Eq(was_43, (Val)("down"))) && (J.N(J.Get(self, N.open, ref S[150])) <= 0d)) && !J.T(J.Get(self, N.leap, ref S[151])))) { _ = J.M(self, N.rise, ref S[152], G_42);
}
return busy_44;
}
public static Val Chief_21_update(Val self, Val dt_45, Val G_46) { if (J.T(J.Get(self, N.dead, ref S[153]))) { if (J.T(J.Get(J.Get(self, N.ring, ref S[154]), N.visible, ref S[155]))) { _ = J.Set(J.Get(self, N.ring, ref S[157]), N.visible, ref S[158], false);
}
{ Arr t7 = J.It(J.Get(self, N.helpers, ref S[159])); for (int it7 = 0; it7 < t7.n; it7++) { Val g_49 = t7.a[it7];
{ if (!J.T(J.Get(g_49, N.dead, ref S[160]))) { _ = J.M(g_49, N.die, ref S[161], G_46, true);
}
} } }
return default(Val);
}
_ = J.Set(self, N.throwCd, ref S[163], (J.Gn(self, N.throwCd, ref S[162]) - J.N(dt_45)));
if (((J.T(J.Get(self, N.air, ref S[164])) && !J.T(J.Get(self, N.leap, ref S[165]))) && (J.Yn(J.Get(self, N.vel, ref S[168]), ref S[169]) > 12d))) { _ = J.Set(self, N.flung, ref S[170], true);
}
_ = M_entities.Gloomling_69_update(self, dt_45, G_46);
Val p_47 = J.Get(self, N.pos, ref S[171]);
Val pl_48 = J.Get(G_46, N.player, ref S[172]);
if (J.T(J.Get(self, N.heave, ref S[173]))) { _ = J.Set(self, N.heave, ref S[174], false);
if ((J.Gn(self, N.throwCd, ref S[176]) <= 0d)) { _ = J.Set(self, N.throwCd, ref S[177], 9d);
_ = J.Set(self, N.left, ref S[178], 0d);
_ = J.M(self, N.tumble, ref S[179], G_46, false);
} else { _ = J.Set(self, N.boom, ref S[180], true);
}
}
if (J.T(J.Get(self, N.boom, ref S[181]))) { _ = J.Set(self, N.boom, ref S[182], false);
_ = J.Set(self, N.ringR, ref S[183], 1.5d);
_ = J.Set(J.Get(self, N.ring, ref S[185]), N.visible, ref S[186], true);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[187]), N.position, ref S[188]), N.set, ref S[189], J.X(p_47, ref S[190]), (J.Yn(p_47, ref S[191]) + 0.25d), J.Z(p_47, ref S[192]));
_ = J.Set(self, N.struck, ref S[193], false);
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = J.M(G_46, N.shake, ref S[194], 0.5d);
_ = M_fx.burst_22(J.M(v3_16, N.set, ref S[195], J.X(p_47, ref S[196]), (J.Yn(p_47, ref S[197]) + 0.2d), J.Z(p_47, ref S[198])), J.O(L5, 30d, 16756832d, 8d, 0.5d, 0.5d, true));
_ = J.M(G_46, N.hintOnce, ref S[199], "chief-ring", "Jump over the ring!", 4d);
}
if (J.T(J.Get(J.Get(self, N.ring, ref S[200]), N.visible, ref S[201]))) { _ = J.Set(self, N.ringR, ref S[203], (J.Gn(self, N.ringR, ref S[202]) + (RING_V_19 * J.N(dt_45))));
double R_50 = J.Gn(self, N.ringR, ref S[204]);
Val q_51 = J.Get(J.Get(self, N.ring, ref S[205]), N.position, ref S[206]);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[207]), N.scale, ref S[208]), N.setScalar, ref S[209], R_50);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[212]), N.material, ref S[213]), N.opacity, ref S[214], (0.85d * (1d - (R_50 / RING_R_20))));
double d_52 = Lib.Hypot((J.Xn(J.Get(pl_48, N.pos, ref S[215]), ref S[216]) - J.Xn(q_51, ref S[217])), (J.Zn(J.Get(pl_48, N.pos, ref S[218]), ref S[219]) - J.Zn(q_51, ref S[220])));
if ((((((!J.T(J.Get(self, N.struck, ref S[221])) && !J.T(J.Get(G_46, N.peace, ref S[222]))) && (Math.Abs((d_52 - R_50)) < 0.7d)) && ((J.Yn(J.Get(pl_48, N.pos, ref S[231]), ref S[232]) - M_world.groundAt_143(J.Xn(J.Get(pl_48, N.pos, ref S[233]), ref S[234]), J.Zn(J.Get(pl_48, N.pos, ref S[235]), ref S[236]), (J.Yn(J.Get(pl_48, N.pos, ref S[237]), ref S[238]) + 1d))) < 0.7d)) && (Math.Abs((J.Yn(J.Get(pl_48, N.pos, ref S[242]), ref S[243]) - J.Yn(q_51, ref S[244]))) < 3d)) && (J.Gn(pl_48, N.iframes, ref S[246]) <= 0d))) { _ = J.Set(self, N.struck, ref S[247], true);
_ = J.M(pl_48, N.hurt, ref S[248], q_51, G_46);
}
if ((R_50 > RING_R_20)) { _ = J.Set(J.Get(self, N.ring, ref S[250]), N.visible, ref S[251], false);
}
}
if (((J.T(J.Get(self, N.awake, ref S[252])) && (J.Gn(self, N.hp, ref S[255]) < J.Gn(self, N.maxHp, ref S[256]))) && (Lib.Hypot((J.Xn(J.Get(pl_48, N.pos, ref S[265]), ref S[266]) - J.Xn(J.Get(self, N.home, ref S[267]), ref S[268])), (J.Zn(J.Get(pl_48, N.pos, ref S[269]), ref S[270]) - J.Zn(J.Get(self, N.home, ref S[271]), ref S[272]))) > 42d))) { _ = J.Set(self, N.hp, ref S[274], J.Get(self, N.maxHp, ref S[273]));
_ = J.Set(self, N.mode, ref S[275], "roam");
_ = J.Set(self, N.awake, ref S[276], false);
{ Arr t11 = J.It(J.Get(self, N.helpers, ref S[277])); for (int it11 = 0; it11 < t11.n; it11++) { Val g_53 = t11.a[it11];
{ if (!J.T(J.Get(g_53, N.dead, ref S[278]))) { _ = J.Set(g_53, N.dead, ref S[279], true);
_ = J.Set(J.Get(g_53, N.obj, ref S[281]), N.visible, ref S[282], false);
}
} } }
_ = J.Set(J.Get(self, N.helpers, ref S[284]), N.length, ref S[285], 0d);
}
return default(Val);
}
public static Val Thief_22_ctor(Val self, Val G_54, Val perches_55) { Val g_56 = default(Val);
Val grey_58 = default(Val);
_ = J.Set(self, N.G, ref S[286], G_54);
_ = J.Set(self, N.perches, ref S[287], perches_55);
_ = J.Set(self, N.at, ref S[288], 0d);
_ = J.Set(self, N.pos, ref S[290], J.M(J.At(perches_55, 0d), N.clone, ref S[289]));
_ = J.Set(self, N.from, ref S[293], J.M(J.Get(self, N.pos, ref S[291]), N.clone, ref S[292]));
_ = J.Set(self, N.to, ref S[296], J.M(J.Get(self, N.pos, ref S[294]), N.clone, ref S[295]));
_ = J.Set(self, N.state, ref S[297], "perch");
_ = J.Set(self, N.t, ref S[298], 0d);
_ = J.Set(self, N.seen, ref S[299], false);
g_56 = (Val)new Three.Group();
Val white_57 = (Val)new Three.MeshLambertMaterial(J.O(L6, 15922422d));
grey_58 = (Val)new Three.MeshLambertMaterial(J.O(L6, 9082530d));
Val beak_59 = (Val)new Three.MeshLambertMaterial(J.O(L6, 15773744d));
Val body_60 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.5d, 10d, 8d), white_57);
_ = J.M(J.Get(body_60, N.scale, ref S[300]), N.set, ref S[301], 0.8d, 0.75d, 1.3d);
_ = J.Set(J.Get(body_60, N.position, ref S[303]), N.y, ref S[304], 0.55d);
_ = J.M(g_56, N.add, ref S[305], body_60);
Val head_61 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.3d, 10d, 8d), white_57);
_ = J.M(J.Get(head_61, N.position, ref S[306]), N.set, ref S[307], 0d, 0.95d, 0.5d);
_ = J.M(g_56, N.add, ref S[308], head_61);
Val b_62 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.09d, 0.42d, 6d), beak_59);
_ = J.Set(J.Get(b_62, N.rotation, ref S[310]), N.x, ref S[311], (Math.PI / 2d));
_ = J.M(J.Get(b_62, N.position, ref S[312]), N.set, ref S[313], 0d, 0.9d, 0.86d);
_ = J.M(g_56, N.add, ref S[314], b_62);
{ Arr t16 = (kept197 ??= J.It(J.A((-1d), 1d))); for (int it16 = 0; it16 < t16.n; it16++) { Val sx_65 = t16.a[it16];
{ Val e_66 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.06d, 6d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L6, 1052688d)));
_ = J.M(J.Get(e_66, N.position, ref S[315]), N.set, ref S[316], (J.N(sx_65) * 0.17d), 1.02d, 0.68d);
_ = J.M(g_56, N.add, ref S[317], e_66);
} } }
Val cap_63 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.31d, 10d, 6d, 0d, 6.283d, 0d, 1.2d), (Val)new Three.MeshLambertMaterial(J.O(L6, 2763316d)));
_ = J.M(J.Get(cap_63, N.position, ref S[318]), N.set, ref S[319], 0d, 0.98d, 0.48d);
_ = J.Set(J.Get(cap_63, N.rotation, ref S[321]), N.x, ref S[322], (-0.4d));
_ = J.M(g_56, N.add, ref S[323], cap_63);
_ = J.Set(self, N.wings, ref S[330], J.M(J.A((-1d), 1d), N.map, ref S[324], J.F1((_12, sx_67) => { Val w_68 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.3d, 0.06d, 0.5d), grey_58);
_ = J.M(J.Get(w_68, N.geometry, ref S[325]), N.translate, ref S[326], (J.N(sx_67) * 0.65d), 0d, 0d);
_ = J.M(J.Get(w_68, N.position, ref S[327]), N.set, ref S[328], (J.N(sx_67) * 0.3d), 0.7d, 0d);
_ = J.M(g_56, N.add, ref S[329], w_68);
return w_68;
})));
Val loot_64 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.22d), (Val)new Three.MeshBasicMaterial(J.O(L6, 16765530d)));
_ = J.M(J.Get(loot_64, N.position, ref S[331]), N.set, ref S[332], 0d, 0.78d, 1.05d);
_ = J.M(g_56, N.add, ref S[333], loot_64);
_ = J.Set(self, N.loot, ref S[334], loot_64);
_ = J.M(J.Get(g_56, N.scale, ref S[335]), N.setScalar, ref S[336], 1.3d);
_ = J.M(J.Get(g_56, N.position, ref S[337]), N.copy, ref S[338], J.Get(self, N.pos, ref S[339]));
_ = J.M(J.Get(G_54, N.scene, ref S[340]), N.add, ref S[341], g_56);
_ = M_levels.placeNew_13(g_56);
_ = J.Set(J.Get(g_56, N.userData, ref S[343]), N.level, ref S[344], "tide");
_ = J.Set(self, N.o, ref S[345], g_56);
return default(Val);
}
public static Val Thief_22_hop(Val self) { Val pl_69 = J.Get(J.Get(J.Get(self, N.G, ref S[346]), N.player, ref S[347]), N.pos, ref S[348]);
double best_70 = (-1d);
double bd_71 = (-1d);
{ double k_72 = 1d;
for (; (k_72 <= 3d); k_72++) { { double i_73 = (J.N(J.Add(J.Get(self, N.at, ref S[349]), (Val)(k_72))) % J.Len(J.Get(self, N.perches, ref S[350])));
Val q_74 = J.At(J.Get(self, N.perches, ref S[351]), i_73);
double d_75 = Lib.Hypot((J.Xn(q_74, ref S[352]) - J.Xn(pl_69, ref S[353])), (J.Zn(q_74, ref S[354]) - J.Zn(pl_69, ref S[355])));
if ((d_75 > bd_71)) { _ = (bd_71 = d_75);
_ = (best_70 = i_73);
}
} } }
_ = J.Set(self, N.at, ref S[356], best_70);
_ = J.M(J.Get(self, N.from, ref S[357]), N.copy, ref S[358], J.Get(self, N.pos, ref S[359]));
_ = J.M(J.Get(self, N.to, ref S[360]), N.copy, ref S[361], J.At(J.Get(self, N.perches, ref S[362]), best_70));
_ = J.Set(self, N.state, ref S[363], "fly");
_ = J.Set(self, N.t, ref S[364], 0d);
_ = J.Set(self, N.dur, ref S[368], Lib.Max(1.2d, (J.N(J.M(J.Get(self, N.from, ref S[365]), N.distanceTo, ref S[366], J.Get(self, N.to, ref S[367]))) / 10d)));
_ = M_audio.sfx_20((Val)("gust"), 0.5d);
return default(Val);
}
public static Val Thief_22_gust(Val self, Val pl_76, Val f_77) { if ((J.Eq(J.Get(self, N.state, ref S[369]), (Val)("dazed")) || J.Eq(J.Get(self, N.state, ref S[370]), (Val)("caught")))) { return (Val)(false);
}
double dx_78 = (J.Xn(J.Get(self, N.pos, ref S[371]), ref S[372]) - J.Xn(J.Get(pl_76, N.pos, ref S[373]), ref S[374]));
double dz_79 = (J.Zn(J.Get(self, N.pos, ref S[375]), ref S[376]) - J.Zn(J.Get(pl_76, N.pos, ref S[377]), ref S[378]));
double d_80 = Lib.Hypot(dx_78, dz_79);
if ((((d_80 > 14d) || (Math.Abs((J.Yn(J.Get(self, N.pos, ref S[383]), ref S[384]) - J.Yn(J.Get(pl_76, N.pos, ref S[385]), ref S[386]))) > 8d)) || ((((dx_78 * J.Xn(f_77, ref S[389])) + (dz_79 * J.Zn(f_77, ref S[390]))) / d_80) < 0.6d))) { return (Val)(false);
}
_ = J.Set(self, N.state, ref S[391], "fall");
_ = J.Set(self, N.t, ref S[392], 0d);
_ = J.M(J.Get(self, N.from, ref S[393]), N.copy, ref S[394], J.Get(self, N.pos, ref S[395]));
_ = J.M(J.M(J.Get(self, N.to, ref S[396]), N.copy, ref S[397], J.Get(self, N.pos, ref S[398])), N.addScaledVector, ref S[399], f_77, 2.5d);
_ = J.Set(J.Get(self, N.to, ref S[409]), N.y, ref S[410], J.M(J.Get(self, N.G, ref S[401]), N.groundAt, ref S[402], J.X(J.Get(self, N.to, ref S[403]), ref S[404]), J.Z(J.Get(self, N.to, ref S[405]), ref S[406]), (J.Yn(J.Get(self, N.pos, ref S[407]), ref S[408]) + 1d)));
_ = M_audio.sfx_20((Val)("hit"), 1d);
return (Val)(true);
}
public static Val Thief_22_update(Val self, Val dt_81) { Val G_82 = J.Get(self, N.G, ref S[411]);
Val pl_83 = J.Get(J.Get(G_82, N.player, ref S[412]), N.pos, ref S[413]);
Val o_84 = J.Get(self, N.o, ref S[414]);
_ = J.Set(self, N.t, ref S[416], J.Add(J.Get(self, N.t, ref S[415]), dt_81));
double d_85 = Lib.Hypot((J.Xn(pl_83, ref S[417]) - J.Xn(J.Get(self, N.pos, ref S[418]), ref S[419])), (J.Zn(pl_83, ref S[420]) - J.Zn(J.Get(self, N.pos, ref S[421]), ref S[422])));
if ((!J.T(J.Get(self, N.seen, ref S[423])) && (d_85 < 18d))) { _ = J.Set(self, N.seen, ref S[424], true);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(J.Get(G_82, N.ui, ref S[425]), N.banner, ref S[426], "a thief!", "Nab the gull", "Whatever that is, it isn't his");
}
if (J.Eq(J.Get(self, N.state, ref S[427]), (Val)("perch"))) { if (((d_85 < 8.5d) && J.T(J.Get(self, N.seen, ref S[428])))) { _ = J.M(self, N.hop, ref S[429]);
}
_ = J.M(J.Get(self, N.wings, ref S[430]), N.forEach, ref S[431], J.F2((_16, w_86, j_87) => (Val)(J.Set(J.Get(w_86, N.rotation, ref S[433]), N.z, ref S[434], ((J.T(j_87) ? (-1d) : 1d) * 0.1d)))));
} else if (J.Eq(J.Get(self, N.state, ref S[435]), (Val)("fly"))) { double u_88 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[436])) / J.Gn(self, N.dur, ref S[437])));
_ = J.M(J.Get(self, N.pos, ref S[438]), N.lerpVectors, ref S[439], J.Get(self, N.from, ref S[440]), J.Get(self, N.to, ref S[441]), u_88);
_ = J.Set(J.Tmp(out Val t21, J.Get(self, N.pos, ref S[442])), N.y, ref S[444], (J.Yn(t21, ref S[443]) + (Lib.Sin((u_88 * Math.PI)) * 5d)));
_ = J.Set(J.Get(o_84, N.rotation, ref S[454]), N.y, ref S[455], Lib.Atan2((J.Xn(J.Get(self, N.to, ref S[446]), ref S[447]) - J.Xn(J.Get(self, N.from, ref S[448]), ref S[449])), (J.Zn(J.Get(self, N.to, ref S[450]), ref S[451]) - J.Zn(J.Get(self, N.from, ref S[452]), ref S[453]))));
_ = J.M(J.Get(self, N.wings, ref S[456]), N.forEach, ref S[457], J.F2((_17, w_89, j_90) => (Val)(J.Set(J.Get(w_89, N.rotation, ref S[460]), N.z, ref S[461], (((J.T(j_90) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[459])) * 14d))) * 0.7d)))));
if ((u_88 >= 1d)) { _ = J.Set(self, N.state, ref S[462], "perch");
_ = J.Set(self, N.t, ref S[463], 0d);
}
} else if (J.Eq(J.Get(self, N.state, ref S[464]), (Val)("fall"))) { double u_91 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[465])) / 0.6d));
_ = J.M(J.Get(self, N.pos, ref S[466]), N.lerpVectors, ref S[467], J.Get(self, N.from, ref S[468]), J.Get(self, N.to, ref S[469]), u_91);
_ = J.Set(J.Get(o_84, N.rotation, ref S[471]), N.z, ref S[472], (u_91 * 1.4d));
if ((u_91 >= 1d)) { _ = J.Set(self, N.state, ref S[473], "dazed");
_ = J.Set(self, N.t, ref S[474], 0d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[475]), J.O(L4, 16d, 16777215d, 3d, 0.6d, 0.3d));
}
} else if (J.Eq(J.Get(self, N.state, ref S[476]), (Val)("dazed"))) { _ = J.Set(J.Get(o_84, N.rotation, ref S[478]), N.z, ref S[479], 1.4d);
if ((Lib.Random() < (J.N(dt_81) * 6d))) { _ = M_fx.burst_22((J.T(J.Get(self, N.v, ref S[480])) ? J.M(J.M(J.Get(self, N.v, ref S[481]), N.copy, ref S[482], J.Get(self, N.pos, ref S[483])), N.setY, ref S[484], (J.Yn(J.Get(self, N.pos, ref S[485]), ref S[486]) + 1.4d)) : J.Set(self, N.v, ref S[489], J.M(J.Get(self, N.pos, ref S[487]), N.clone, ref S[488]))), J.O(L4, 1d, 16773280d, 1d, 0.5d, 0.25d));
}
if (((d_85 < 1.8d) && (Math.Abs((J.Yn(pl_83, ref S[493]) - J.Yn(J.Get(self, N.pos, ref S[494]), ref S[495]))) < 2d))) { _ = J.Set(self, N.state, ref S[496], "caught");
_ = J.Set(self, N.t, ref S[497], 0d);
_ = J.Set(J.Get(self, N.loot, ref S[499]), N.visible, ref S[500], false);
return (Val)("caught");
}
if ((J.N(J.Get(self, N.t, ref S[502])) > 4.5d)) { _ = J.Set(J.Get(o_84, N.rotation, ref S[504]), N.z, ref S[505], 0d);
_ = J.M(self, N.hop, ref S[506]);
}
} else if (J.Eq(J.Get(self, N.state, ref S[507]), (Val)("caught"))) { _ = J.Set(J.Tmp(out Val t28, J.Get(self, N.pos, ref S[508])), N.y, ref S[510], (J.Yn(t28, ref S[509]) + (J.N(dt_81) * 6d)));
_ = J.M(J.Get(self, N.wings, ref S[511]), N.forEach, ref S[512], J.F2((_18, w_92, j_93) => (Val)(J.Set(J.Get(w_92, N.rotation, ref S[515]), N.z, ref S[516], (((J.T(j_93) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[514])) * 16d))) * 0.7d)))));
_ = J.Set(J.Get(o_84, N.rotation, ref S[518]), N.z, ref S[519], 0d);
if ((J.N(J.Get(self, N.t, ref S[521])) > 3d)) { _ = J.Set(o_84, N.visible, ref S[522], false);
_ = J.Set(self, N.state, ref S[523], "gone");
}
}




_ = J.M(J.Get(o_84, N.position, ref S[524]), N.copy, ref S[525], J.Get(self, N.pos, ref S[526]));
return Val.Null;
}
public static Val Missions_23_ctor(Val self, Val G_94) { _ = J.Set(self, N.G, ref S[527], G_94);
Val st_95 = J.Get(G_94, N.state, ref S[528]);
_ = J.Set(st_95, N.missions, ref S[530], (J.T(out Val t31, J.Get(st_95, N.missions, ref S[529])) ? t31 : (Val)J.O0()));
Val M_96 = J.Get(st_95, N.missions, ref S[531]);
_ = J.Set(M_96, N.seen, ref S[533], (J.T(out Val t32, J.Get(M_96, N.seen, ref S[532])) ? t32 : (Val)J.O0()));
_ = J.Set(self, N.extras, ref S[534], (Val)J.O0());
_ = J.Set(self, N.chiefs, ref S[535], (Val)J.O0());
_ = J.Set(self, N.chiefAt, ref S[536], (Val)J.O0());
_ = J.Set(self, N.shards, ref S[537], (Val)J.O0());
{ Arr t33 = J.It(ISLES_15); for (int it33 = 0; it33 < t33.n; it33++) { Val id_97 = t33.a[it33];
{ Val isl_98 = default(Val);
Val R_99 = default(Val);
Val r_100 = default(Val);
isl_98 = J.M(M_world.ISLANDS_127, N.find, ref S[538], J.F1((_20, i_104) => (Val)(J.Eq(J.Get(i_104, N.id, ref S[539]), id_97))));
R_99 = J.Get(isl_98, N.R, ref S[540]);
r_100 = M_world.rng_19((9000d + (J.N(J.Get(isl_98, N.seed, ref S[541])) * 31d)));
Val m_101 = J.GetK(MISSIONS_14, id_97);
bool ok_102(Val p_105) => ((((!J.T((J.NN(out Val t34, J.Get(G_94, N.dune, ref S[542])) ? J.M(t34, N.pitAt, ref S[543], J.X(p_105, ref S[544]), J.Z(p_105, ref S[545])) : default(Val))) && !J.T(J.M(J.Get(G_94, N.platforms, ref S[546]), N.some, ref S[547], J.F1((_22, q_106) => (J.T(out Val t35, J.Get(q_106, N.solid, ref S[548])) ? (Val)((Lib.Hypot((J.Xn(p_105, ref S[554]) - J.Xn(q_106, ref S[555])), (J.Zn(p_105, ref S[556]) - J.Zn(q_106, ref S[557]))) < (J.Gn(q_106, N.r, ref S[558]) + 1.2d))) : t35))))) && (!J.T(J.Get(G_94, N.cinder, ref S[559])) || !J.T(J.Len(J.M(J.Get(G_94, N.cinder, ref S[560]), N.cellsNear, ref S[561], J.X(p_105, ref S[562]), J.Z(p_105, ref S[563]), 2.6d))))) && (!J.Eq(id_97, (Val)("tide")) || (J.Yn(p_105, ref S[567]) > J.N(J.Add(J.Add(J.Get(isl_98, N.cy, ref S[568]), J.Get(M_world.TSEA_70, N.high, ref S[569])), (Val)(0.6d)))))) && !J.T((J.NN(out Val t36, J.Get(isl_98, N.wet, ref S[570])) ? J.CS(t36, isl_98, ((J.Xn(p_105, ref S[571]) - J.Gn(isl_98, N.cx, ref S[572])) / J.N((J.T(out Val t37, J.Get(isl_98, N.S, ref S[573])) ? t37 : (Val)(1d)))), ((J.Zn(p_105, ref S[574]) - J.Gn(isl_98, N.cz, ref S[575])) / J.N((J.T(out Val t38, J.Get(isl_98, N.S, ref S[576])) ? t38 : (Val)(1d))))) : default(Val))));
Val spot_103(double minR_107, double maxR_108, double up_109) { { double k_110 = 0d;
for (; (k_110 < 90d); k_110++) { { double a_111 = (J.N(J.C(r_100)) * 6.283d);
double d_112 = (J.N(R_99) * (minR_107 + (J.N(J.C(r_100)) * (maxR_108 - minR_107))));
Val p_113 = M_world.P_146(id_97, (Lib.Cos(a_111) * d_112), (Lib.Sin(a_111) * d_112), up_109);
Val q_114 = M_world.surfaceAt_136(J.X(p_113, ref S[577]), J.Z(p_113, ref S[578]));
if ((((J.T(q_114) && J.Eq(J.Get(q_114, N.id, ref S[579]), id_97)) && (Math.Abs(((J.Yn(q_114, ref S[582]) + up_109) - J.Yn(p_113, ref S[583]))) < 0.2d)) && ok_102(q_114))) { return p_113;
}
} } }
return M_world.P_146(id_97, 0d, 0d, up_109);
}
{ double i_115 = 0d;
for (; (i_115 < 8d); i_115++) { { _ = spot_103(0.2d, 0.82d, ((i_115 < 3d) ? 2.5d : 1d));
} } }
{ double i_116 = 0d;
for (; (i_116 < 3d); i_116++) { { _ = spot_103(0.25d, 0.75d, 0d);
} } }
_ = J.SetK(J.Get(self, N.chiefAt, ref S[585]), id_97, spot_103(0.3d, 0.6d, 0d));
{ Arr t40 = J.It(J.M(self, N.kinds, ref S[586], id_97)); for (int it40 = 0; it40 < t40.n; it40++) { Val k_117 = t40.a[it40];
{ _ = J.SetK(J.Get(self, N.shards, ref S[588]), string.Concat(J.S(id_97), "-", J.S(k_117)), J.O(L7, string.Concat(J.S(id_97), "-", J.S(k_117)), id_97, k_117, J.GetK(m_101, k_117)));
} } }
if (J.T(J.Get(m_101, N.thief, ref S[589]))) { { double i_118 = 0d;
for (; (i_118 < 12d); i_118++) { { _ = J.C(r_100);
} } }
}
if (J.T(J.Get(m_101, N.thief, ref S[590]))) { _ = J.Set(self, N.perches, ref S[600], J.M(Lib.Array_from(J.O(L8, 9d), J.F2((_24, __119, i_120) => spot_103((0.3d + ((J.N(i_120) % 3d) * 0.17d)), (0.4d + ((J.N(i_120) % 3d) * 0.17d)), 0.05d))), N.sort, ref S[591], J.F2((_25, a_121, b_122) => (Val)((Lib.Atan2((J.Zn(a_121, ref S[592]) - J.Gn(isl_98, N.cz, ref S[593])), (J.Xn(a_121, ref S[594]) - J.Gn(isl_98, N.cx, ref S[595]))) - Lib.Atan2((J.Zn(b_122, ref S[596]) - J.Gn(isl_98, N.cz, ref S[597])), (J.Xn(b_122, ref S[598]) - J.Gn(isl_98, N.cx, ref S[599]))))))));
}
} } }
_ = J.Set(self, N.gate, ref S[601], J.Len(M_road.PIECES_20));
_ = J.Set(self, N.v, ref S[602], (Val)new Three.Vector3());
return default(Val);
}
public static Val Missions_23_extra(Val self, Val id_123, Val k_124, Val name_125, Val p26_3) { Val open_126 = J.Def(p26_3) ? p26_3 : J.F0((_27) => (Val)(true));
Val q_127 = J.SetK(J.Get(self, N.shards, ref S[604]), string.Concat(J.S(id_123), "-", J.S(k_124)), J.O(L7, string.Concat(J.S(id_123), "-", J.S(k_124)), id_123, k_124, name_125));
_ = J.M(J.SetK(J.Get(self, N.extras, ref S[607]), id_123, (J.T(out Val t44, J.GetK(J.Get(self, N.extras, ref S[606]), id_123)) ? t44 : J.A())), N.push, ref S[608], J.O(L9, k_124, name_125, open_126));
return q_127;
}
public static Val Missions_23_kinds(Val self, Val id_128) { return (J.T(J.Get(J.GetK(MISSIONS_14, id_128), N.thief, ref S[609])) ? J.A("chief", "thief") : J.A("chief"));
}
public static Val Missions_23_gust(Val self, Val pl_129, Val f_130) { if (((J.T(J.Get(self, N.thief, ref S[610])) && J.Eq(J.Get(J.Get(self, N.G, ref S[611]), N.level, ref S[612]), (Val)("tide"))) && J.T(J.M(self, N.open, ref S[613], "tide")))) { _ = J.M(J.Get(self, N.thief, ref S[614]), N.gust, ref S[615], pl_129, f_130);
}
return default(Val);
}
public static Val Missions_23_count(Val self) { return (Val)(M_road.piecesOf_23(J.Get(J.Get(self, N.G, ref S[616]), N.state, ref S[617])));
}
public static Val Missions_23_total(Val self) { return (Val)(J.Len(M_road.PIECES_20));
}
public static Val Missions_23_open(Val self, Val id_131) { return (Val)((!!J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[618]), N.state, ref S[619]), J.Get(J.GetK(MISSIONS_14, id_131), N.flag, ref S[620]))) && !J.T((J.NN(out Val t47, J.Get(J.Get(self, N.G, ref S[621]), N.showpiece, ref S[622])) && J.NN(out Val t46, J.GetK(t47, id_131)) ? J.Get(t46, N.busy, ref S[623]) : default(Val)))));
}
public static Val Missions_23_done(Val self, Val id_132, Val k_133) { return (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[624]), N.state, ref S[625]), N.solved, ref S[626]), string.Concat("m-", J.S(id_132), "-", J.S(k_133)))));
}
public static Val Missions_23_win(Val self, Val id_134, Val k_135, Val at_136) { Val G_137 = J.Get(self, N.G, ref S[627]);
string key_138 = string.Concat(J.S(id_134), "-", J.S(k_135));
Val q_139 = J.GetK(J.Get(self, N.shards, ref S[628]), key_138);
if (J.T(J.GetK(J.Get(J.Get(G_137, N.state, ref S[629]), N.solved, ref S[630]), ("m-" + key_138)))) { return default(Val);
}
_ = J.SetK(J.Get(J.Get(G_137, N.state, ref S[633]), N.solved, ref S[634]), ("m-" + key_138), 1d);
double n_140 = (J.Eq(k_135, (Val)("chief")) ? 60d : 30d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.v, ref S[635]), N.copy, ref S[636], at_136), N.setY, ref S[637], (J.Yn(at_136, ref S[638]) + 1.2d)), J.O(L10, 50d, 16767370d, 6d, 1d, 0.45d, 3d));
_ = J.M(G_137, N.addMotes, ref S[639], n_140);
_ = J.M(J.Get(G_137, N.ui, ref S[640]), N.hint, ref S[641], string.Concat(J.S(J.Get(q_139, N.name, ref S[642])), " &nbsp;&middot;&nbsp; done &nbsp;&middot;&nbsp; ", J.S(n_140), " motes"), 5d);
if (J.NN(out Val t49, J.Get(G_137, N.cheer, ref S[643]))) { _ = J.M(t49, N.won, ref S[644], id_134, at_136); }
_ = J.M(G_137, N.save, ref S[645]);
return default(Val);
}
public static Val Missions_23_rows(Val self, Val id_141) { Val ex_142 = J.M(J.M((J.T(out Val t50, J.GetK(J.Get(self, N.extras, ref S[646]), id_141)) ? t50 : J.A()), N.filter, ref S[647], J.F1((_36, e_143) => J.M(e_143, N.open, ref S[648]))), N.map, ref S[649], J.F1((_37, e_144) => J.O(L11, J.Get(e_144, N.k, ref S[650]), J.Get(e_144, N.name, ref S[651]), (J.T(J.M(self, N.done, ref S[652], id_141, J.Get(e_144, N.k, ref S[653]))) ? 1d : 0d), 1d)));
if ((!J.T(J.GetK(MISSIONS_14, id_141)) || !J.T(J.M(self, N.open, ref S[654], id_141)))) { return ex_142;
}
return J.M(J.M(J.M(self, N.kinds, ref S[655], id_141), N.map, ref S[656], J.F1((_38, k_145) => J.O(L11, k_145, J.GetK(J.GetK(MISSIONS_14, id_141), k_145), (J.T(J.M(self, N.done, ref S[657], id_141, k_145)) ? 1d : 0d), 1d))), N.concat, ref S[658], ex_142);
}
public static Val Missions_23_get_active(Val self) { Val c_146 = J.GetK(J.Get(self, N.chiefs, ref S[659]), J.Get(J.Get(self, N.G, ref S[660]), N.level, ref S[661]));
return (((J.T(c_146) && !J.T(J.Get(c_146, N.dead, ref S[662]))) && J.T(J.Get(c_146, N.awake, ref S[663]))) ? c_146 : Val.Null);
}
public static Val Missions_23_pound(Val self) { return default(Val);
}
public static Val Missions_23_update(Val self, Val dt_147) { Val id_149 = default(Val);
Val G_148 = J.Get(self, N.G, ref S[664]);
id_149 = J.Get(G_148, N.level, ref S[665]);
Val st_150 = J.Get(G_148, N.state, ref S[666]);
if ((!J.T(J.GetK(MISSIONS_14, id_149)) || !J.T(J.M(self, N.open, ref S[667], id_149)))) { return default(Val);
}
Val pl_151 = J.Get(J.Get(G_148, N.player, ref S[668]), N.pos, ref S[669]);
if (((!J.T(J.M(self, N.done, ref S[670], id_149, "chief")) && !J.T(J.GetK(J.Get(self, N.chiefs, ref S[671]), id_149))) && !J.T(J.Get(G_148, N.cut, ref S[672])))) { Val c_153 = default(Val);
c_153 = J.SetK(J.Get(self, N.chiefs, ref S[678]), id_149, J.New((Val)Chief_21, J.GetK(J.Get(self, N.chiefAt, ref S[674]), id_149), J.Get(G_148, N.scene, ref S[675]), id_149, J.M(J.Get(J.GetK(MISSIONS_14, id_149), N.chief, ref S[676]), N.replace, ref S[677], Lib.Regex(" (by|in|keeps).*", ""), "")));
_ = J.Set(c_153, N.awake, ref S[679], false);
_ = J.M(J.Get(G_148, N.gloomlings, ref S[680]), N.push, ref S[681], c_153);
_ = J.Set(c_153, N.onDie, ref S[684], J.F0((_42) => J.M(self, N.win, ref S[682], id_149, "chief", J.Get(c_153, N.pos, ref S[683]))));
}
Val c_152 = J.GetK(J.Get(self, N.chiefs, ref S[685]), id_149);
if (((((J.T(c_152) && !J.T(J.Get(c_152, N.dead, ref S[686]))) && !J.T(J.Get(c_152, N.awake, ref S[687]))) && !J.T(J.Get(G_148, N.celeb, ref S[688]))) && (Lib.Hypot((J.Xn(pl_151, ref S[695]) - J.Xn(J.Get(c_152, N.pos, ref S[696]), ref S[697])), (J.Zn(pl_151, ref S[698]) - J.Zn(J.Get(c_152, N.pos, ref S[699]), ref S[700]))) < 14d))) { _ = J.Set(c_152, N.awake, ref S[701], true);
_ = M_audio.sfx_20((Val)("horn"), 1d);
_ = J.M(J.Get(G_148, N.ui, ref S[702]), N.banner, ref S[703], "a chief stands its ground", J.Get(c_152, N.name, ref S[704]), "Dodge its charge as it arrives");
}
if ((J.T(c_152) && !J.T(J.Get(c_152, N.awake, ref S[705])))) { _ = J.Set(c_152, N.stun, ref S[706], 1d);
}
if (((J.T(c_152) && J.T(J.Get(c_152, N.dead, ref S[707]))) && !J.T(J.M(self, N.done, ref S[708], id_149, "chief")))) { _ = J.M(self, N.win, ref S[709], id_149, "chief", J.Get(c_152, N.pos, ref S[710]));
}
if ((J.T(J.Get(J.GetK(MISSIONS_14, id_149), N.thief, ref S[711])) && !J.T(J.M(self, N.done, ref S[712], id_149, "thief")))) { if (!J.T(J.Get(self, N.thief, ref S[713]))) { _ = J.Set(self, N.thief, ref S[715], J.New((Val)Thief_22, G_148, J.Get(self, N.perches, ref S[714])));
}
if (J.Eq(J.M(J.Get(self, N.thief, ref S[716]), N.update, ref S[717], dt_147), (Val)("caught"))) { _ = M_audio.sfx_20((Val)("pop"), 1d);
_ = J.M(self, N.win, ref S[718], id_149, "thief", J.Get(J.Get(self, N.thief, ref S[719]), N.pos, ref S[720]));
}
}
return default(Val);
}
}
}
