// Written by unity/tools/translate from src/missions.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_missions {
static readonly Site[] S = new Site[723];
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
public static Val MISSIONS_15;
public static Val ISLES_16;
public static Val v3_17;
public static double CHIEF_HP_18;
public static double CHIEF_ROUND_19;
public static double RING_V_20;
public static double RING_R_21;
public static readonly Cls Chief_22 = new Cls("Chief");
public static readonly Cls Thief_23 = new Cls("Thief");
public static readonly Cls Missions_24 = new Cls("Missions");
static Arr kept213;
static Arr kept214;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; MISSIONS_15 = default(Val); ISLES_16 = default(Val); v3_17 = default(Val); CHIEF_HP_18 = default(double); CHIEF_ROUND_19 = default(double); RING_V_20 = default(double); RING_R_21 = default(double); }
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
MISSIONS_15 = J.O(L0, J.O(L1, "The Ash Chief by the old mill", "heart"), J.O(L1, "The Mire Chief in the reeds", "heart2"), J.O(L1, "The Cliff Chief keeps watch", "heart4"), J.O(L1, "The Dusk Chief in the deep dark", "heart5"), J.O(L1, "The Slag Chief on the black ridge", "heart6"), J.O(L1, "The Spout Chief among the fountains", "heart7"), J.O(L1, "The Drift Chief on the far shore", "heart8"), J.O(L1, "The Hollow Chief under the nests", "heart9"), J.O(L1, "The Frost Chief in the snow", "heart10"), J.O(L1, "The Gear Chief in the works", "heart11"), J.O(L1, "The Bubble Chief on the sand bar", "heart20"), J.O(L1, "The Teeter Chief by the windmill", "heart21"), J.O(L1, "The Bough Chief among the roots", "heart31"), J.O(L1, "The Floe Chief by the needle", "heart34"), J.O(L1, "The Green Chief by the maypoles", "heart33"), J.O(L1, "The Crag Chief by the towers", "heart32"), J.O(L1, "The Kiln Chief by the pits", "heart30"), J.O(L1, "The Rust Chief among the stones", "heart29"), J.O(L1, "The Yard Chief among the sidings", "heart28"), J.O(L1, "The Bell Chief by the walls", "heart27"), J.O(L1, "The Sluice Chief on the terraces", "heart26"), J.O(L1, "The Smoulder Chief in the stubble", "heart25"), J.O(L1, "The Bramble Chief in the old wood", "heart24"), J.O(L1, "The Ring Chief by the standing stones", "heart23"), J.O(L1, "The Tumble Chief on the summit", "heart22"), J.O(L1, "The Cap Chief under the gills", "heart19"), J.O(L1, "The Echo Chief in the mist", "heart18"), J.O(L1, "The Prism Chief among the crystals", "heart17"), J.O(L1, "The Gale Chief on the moor", "heart16"), J.O(L1, "The Sand Chief in the sinks", "heart15"), J.O(L1, "The Hollow Chief in the crater", "heart14"), J.O(L1, "The Thorn Chief in the ferns", "heart13"), J.O(L2, "The Brine Chief on the beach", "heart12", "Catch Nab, the gull thief"));
ISLES_16 = Lib.Object_keys(MISSIONS_15);
v3_17 = (Val)new Three.Vector3();
CHIEF_HP_18 = 12d;
CHIEF_ROUND_19 = 4d;
RING_V_20 = 9.5d;
RING_R_21 = 12d;
Chief_22.Setup((Val)M_entities.Gloomling_69);
Chief_22.ctor = (Fn)J.F4(Chief_22_ctor).o;
Chief_22.Getter(N.round, J.F0(Chief_22_get_round));
Chief_22.Method(N.damage, J.F5(Chief_22_damage));
Chief_22.Method(N.freeze, J.F0(Chief_22_freeze));
Chief_22.Method(N.rise, J.F1(Chief_22_rise));
Chief_22.Method(N.landed, J.F0(Chief_22_landed));
Chief_22.Method(N.tumble, J.F2(Chief_22_tumble));
Chief_22.Method(N.again, J.F0(Chief_22_again));
Chief_22.Method(N.fight, J.F2(Chief_22_fight));
Chief_22.Method(N.update, J.F2(Chief_22_update));
Thief_23.Setup(default(Val));
Thief_23.ctor = (Fn)J.F2(Thief_23_ctor).o;
Thief_23.Method(N.hop, J.F0(Thief_23_hop));
Thief_23.Method(N.gust, J.F2(Thief_23_gust));
Thief_23.Method(N.update, J.F1(Thief_23_update));
Missions_24.Setup(default(Val));
Missions_24.ctor = (Fn)J.F1(Missions_24_ctor).o;
Missions_24.Method(N.extra, J.F4(Missions_24_extra));
Missions_24.Method(N.kinds, J.F1(Missions_24_kinds));
Missions_24.Method(N.gust, J.F2(Missions_24_gust));
Missions_24.Method(N.found, J.F0(Missions_24_found));
Missions_24.Method(N.count, J.F0(Missions_24_count));
Missions_24.Method(N.total, J.F0(Missions_24_total));
Missions_24.Method(N.open, J.F1(Missions_24_open));
Missions_24.Method(N.done, J.F2(Missions_24_done));
Missions_24.Method(N.win, J.F3(Missions_24_win));
Missions_24.Method(N.rows, J.F1(Missions_24_rows));
Missions_24.Getter(N.active, J.F0(Missions_24_get_active));
Missions_24.Method(N.pound, J.F0(Missions_24_pound));
Missions_24.Method(N.update, J.F1(Missions_24_update));
return default(Val);
}
public static Val Chief_22_ctor(Val self, Val pos_25, Val scene_26, Val isle_27, Val name_28) { _ = M_entities.Gloomling_69_ctor(self, pos_25, scene_26, isle_27);
_ = J.Set(self, N.name, ref S[0], name_28);
_ = J.Set(self, N.hp, ref S[2], J.Set(self, N.maxHp, ref S[1], CHIEF_HP_18));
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
_ = J.M(scene_26, N.add, ref S[36], J.Get(self, N.ring, ref S[37]));
_ = M_levels.placeNew_13(J.Get(self, N.ring, ref S[38]));
_ = J.Set(self, N.ringR, ref S[39], 0d);
return default(Val);
}
public static Val Chief_22_get_round(Val self) { return (Val)(Lib.Min(2d, Math.Floor(((J.Gn(self, N.maxHp, ref S[40]) - J.Gn(self, N.hp, ref S[41])) / CHIEF_ROUND_19))));
}
public static Val Chief_22_damage(Val self, Val n_29, Val from_30, Val G_31, Val knock_32, Val heavy_33) { if ((J.T(J.Get(self, N.dead, ref S[42])) || !J.T(J.Get(self, N.awake, ref S[43])))) { return (Val)(false);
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
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.M(v3_17, N.set, ref S[56], J.X(J.Get(self, N.pos, ref S[57]), ref S[58]), (J.Yn(J.Get(self, N.pos, ref S[59]), ref S[60]) + 2d), J.Z(J.Get(self, N.pos, ref S[61]), ref S[62])), J.O(L4, 8d, 14673663d, 5d, 0.3d, 0.3d));
_ = J.M(G_31, N.hintOnce, ref S[63], "chief-hide", "Its thick hide blocks your attacks. Dodge when it charges, or get it to crash into something hard, and it'll fall on its back.", 9d);
return (Val)(false);
}
_ = (n_29 = (Val)(Lib.Min(Lib.Min(J.N(J.Add(n_29, (Val)(((J.Gn(self, N.soak, ref S[65]) > 0d) ? 1d : 0d)))), (CHIEF_ROUND_19 - J.N(J.Get(self, N.took, ref S[66])))), J.Gn(self, N.hp, ref S[67]))));
_ = J.Set(self, N.thrown, ref S[68], false);
if ((J.N(n_29) <= 0d)) { return (Val)(false);
}
_ = J.Set(self, N.took, ref S[70], J.Add(J.Get(self, N.took, ref S[69]), n_29));
_ = J.Set(self, N.hp, ref S[72], (J.Gn(self, N.hp, ref S[71]) - J.N(n_29)));
_ = J.Set(self, N.hitT, ref S[73], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_31, N.hitStop, ref S[74], ((J.Gn(self, N.hp, ref S[76]) <= 0d) ? 0.14d : 0.06d));
_ = J.M(G_31, N.shake, ref S[77], 0.25d);
_ = M_fx.burst_22(J.M(v3_17, N.set, ref S[78], J.X(J.Get(self, N.pos, ref S[79]), ref S[80]), (J.Yn(J.Get(self, N.pos, ref S[81]), ref S[82]) + 1.4d), J.Z(J.Get(self, N.pos, ref S[83]), ref S[84])), J.O(L4, 14d, 12165887d, 5d, 0.5d, 0.5d));
if ((J.Gn(self, N.hp, ref S[86]) <= 0d)) { _ = J.M(self, N.die, ref S[87], G_31, true);
} else if ((J.N(J.Get(self, N.took, ref S[89])) >= CHIEF_ROUND_19)) { _ = J.M(self, N.rise, ref S[90], G_31);
}

return (Val)(true);
}
public static Val Chief_22_freeze(Val self) { _ = J.Set(self, N.soak, ref S[91], 0d);
_ = J.Set(self, N.stun, ref S[93], Lib.Max(J.Gn(self, N.stun, ref S[92]), 0.8d));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
return default(Val);
}
public static Val Chief_22_rise(Val self, Val G_36) { _ = J.Set(self, N.open, ref S[94], 0d);
_ = J.Set(self, N.mode, ref S[95], "stalk");
_ = J.Set(self, N.atkCd, ref S[96], 1.6d);
_ = J.Set(self, N.leap, ref S[97], true);
_ = J.Set(self, N.air, ref S[98], true);
_ = J.M(J.Get(self, N.vel, ref S[99]), N.set, ref S[100], 0d, 13d, 0d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
if ((J.Eq(J.Get(self, N.round, ref S[101]), (Val)(1d)) && !J.T(J.Len(J.Get(self, N.helpers, ref S[102]))))) { { Arr t5 = (kept213 ??= J.It(J.A((-1d), 1d))); for (int it5 = 0; it5 < t5.n; it5++) { Val s_37 = t5.a[it5];
{ Val at_38 = J.M(J.Get(self, N.pos, ref S[103]), N.clone, ref S[104]);
_ = J.Set(at_38, N.x, ref S[106], (J.Xn(at_38, ref S[105]) + (J.N(s_37) * 5d)));
_ = J.Set(at_38, N.y, ref S[110], M_world.groundAt_144(J.Xn(at_38, ref S[107]), J.Zn(at_38, ref S[108]), (J.Yn(at_38, ref S[109]) + 6d)));
if ((J.Yn(at_38, ref S[112]) > (-100000000d))) { Val g_39 = J.New((Val)M_entities.Gloomling_69, at_38, J.Get(G_36, N.scene, ref S[113]), J.Get(self, N.isle, ref S[114]));
_ = J.M(J.Get(self, N.helpers, ref S[115]), N.push, ref S[116], g_39);
_ = J.M(J.Get(G_36, N.gloomlings, ref S[117]), N.push, ref S[118], g_39);
_ = M_fx.burst_22(at_38, J.O(L4, 24d, 6967216d, 5d, 0.6d, 0.6d));
}
} } }
}
return default(Val);
}
public static Val Chief_22_landed(Val self) { if (J.T(J.Get(self, N.leap, ref S[119]))) { _ = J.Set(self, N.leap, ref S[120], false);
_ = J.Set(self, N.boom, ref S[121], true);
} else if (J.T(J.Get(self, N.flung, ref S[122]))) { _ = J.Set(self, N.flung, ref S[123], false);
_ = J.Set(self, N.heave, ref S[124], true);
}

return default(Val);
}
public static Val Chief_22_tumble(Val self, Val G_40, Val perfect_41) { if ((J.T(perfect_41) && (J.N(J.Get(self, N.left, ref S[126])) > 0d))) { _ = J.M(self, N.again, ref S[127]);
return default(Val);
}
_ = M_entities.Gloomling_69_tumble(self, G_40, perfect_41);
_ = J.Set(self, N.open, ref S[128], (J.T(perfect_41) ? 3.4d : 2.8d));
_ = J.Set(self, N.took, ref S[129], 0d);
_ = J.Set(self, N.left, ref S[130], 0d);
_ = J.M(G_40, N.hintOnce, ref S[131], "chief-open", "It is on its back. Hit it with everything you have!", 5d);
return default(Val);
}
public static Val Chief_22_again(Val self) { _ = (J.N(J.Set(self, N.left, ref S[133], J.N(J.Get(self, N.left, ref S[132])) - 1d)) + 1d);
_ = J.Set(self, N.mode, ref S[134], "tell");
_ = J.Set(self, N.mt, ref S[135], 0.46d);
_ = J.Set(self, N.beaten, ref S[136], false);
_ = J.M(J.Get(self, N.lunge, ref S[137]), N.setLength, ref S[138], 1d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
return default(Val);
}
public static Val Chief_22_fight(Val self, Val dt_42, Val G_43) { Val was_44 = J.Get(self, N.mode, ref S[139]);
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
public static Val Chief_22_update(Val self, Val dt_46, Val G_47) { if (J.T(J.Get(self, N.dead, ref S[153]))) { if (J.T(J.Get(J.Get(self, N.ring, ref S[154]), N.visible, ref S[155]))) { _ = J.Set(J.Get(self, N.ring, ref S[157]), N.visible, ref S[158], false);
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
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = J.M(G_47, N.shake, ref S[194], 0.5d);
_ = M_fx.burst_22(J.M(v3_17, N.set, ref S[195], J.X(p_48, ref S[196]), (J.Yn(p_48, ref S[197]) + 0.2d), J.Z(p_48, ref S[198])), J.O(L5, 30d, 16756832d, 8d, 0.5d, 0.5d, true));
_ = J.M(G_47, N.hintOnce, ref S[199], "chief-ring", "Jump over the ring!", 4d);
}
if (J.T(J.Get(J.Get(self, N.ring, ref S[200]), N.visible, ref S[201]))) { _ = J.Set(self, N.ringR, ref S[203], (J.Gn(self, N.ringR, ref S[202]) + (RING_V_20 * J.N(dt_46))));
double R_51 = J.Gn(self, N.ringR, ref S[204]);
Val q_52 = J.Get(J.Get(self, N.ring, ref S[205]), N.position, ref S[206]);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[207]), N.scale, ref S[208]), N.setScalar, ref S[209], R_51);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[212]), N.material, ref S[213]), N.opacity, ref S[214], (0.85d * (1d - (R_51 / RING_R_21))));
double d_53 = Lib.Hypot((J.Xn(J.Get(pl_49, N.pos, ref S[215]), ref S[216]) - J.Xn(q_52, ref S[217])), (J.Zn(J.Get(pl_49, N.pos, ref S[218]), ref S[219]) - J.Zn(q_52, ref S[220])));
if ((((((!J.T(J.Get(self, N.struck, ref S[221])) && !J.T(J.Get(G_47, N.peace, ref S[222]))) && (Math.Abs((d_53 - R_51)) < 0.7d)) && ((J.Yn(J.Get(pl_49, N.pos, ref S[231]), ref S[232]) - M_world.groundAt_144(J.Xn(J.Get(pl_49, N.pos, ref S[233]), ref S[234]), J.Zn(J.Get(pl_49, N.pos, ref S[235]), ref S[236]), (J.Yn(J.Get(pl_49, N.pos, ref S[237]), ref S[238]) + 1d))) < 0.7d)) && (Math.Abs((J.Yn(J.Get(pl_49, N.pos, ref S[242]), ref S[243]) - J.Yn(q_52, ref S[244]))) < 3d)) && (J.Gn(pl_49, N.iframes, ref S[246]) <= 0d))) { _ = J.Set(self, N.struck, ref S[247], true);
_ = J.M(pl_49, N.hurt, ref S[248], q_52, G_47);
}
if ((R_51 > RING_R_21)) { _ = J.Set(J.Get(self, N.ring, ref S[250]), N.visible, ref S[251], false);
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
public static Val Thief_23_ctor(Val self, Val G_55, Val perches_56) { Val g_57 = default(Val);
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
Val white_58 = (Val)new Three.MeshLambertMaterial(J.O(L6, 15922422d));
grey_59 = (Val)new Three.MeshLambertMaterial(J.O(L6, 9082530d));
Val beak_60 = (Val)new Three.MeshLambertMaterial(J.O(L6, 15773744d));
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
{ Arr t16 = (kept214 ??= J.It(J.A((-1d), 1d))); for (int it16 = 0; it16 < t16.n; it16++) { Val sx_66 = t16.a[it16];
{ Val e_67 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.06d, 6d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L6, 1052688d)));
_ = J.M(J.Get(e_67, N.position, ref S[315]), N.set, ref S[316], (J.N(sx_66) * 0.17d), 1.02d, 0.68d);
_ = J.M(g_57, N.add, ref S[317], e_67);
} } }
Val cap_64 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.31d, 10d, 6d, 0d, 6.283d, 0d, 1.2d), (Val)new Three.MeshLambertMaterial(J.O(L6, 2763316d)));
_ = J.M(J.Get(cap_64, N.position, ref S[318]), N.set, ref S[319], 0d, 0.98d, 0.48d);
_ = J.Set(J.Get(cap_64, N.rotation, ref S[321]), N.x, ref S[322], (-0.4d));
_ = J.M(g_57, N.add, ref S[323], cap_64);
_ = J.Set(self, N.wings, ref S[330], J.M(J.A((-1d), 1d), N.map, ref S[324], J.F1((_12, sx_68) => { Val w_69 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.3d, 0.06d, 0.5d), grey_59);
_ = J.M(J.Get(w_69, N.geometry, ref S[325]), N.translate, ref S[326], (J.N(sx_68) * 0.65d), 0d, 0d);
_ = J.M(J.Get(w_69, N.position, ref S[327]), N.set, ref S[328], (J.N(sx_68) * 0.3d), 0.7d, 0d);
_ = J.M(g_57, N.add, ref S[329], w_69);
return w_69;
})));
Val loot_65 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.22d), (Val)new Three.MeshBasicMaterial(J.O(L6, 16765530d)));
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
public static Val Thief_23_hop(Val self) { Val pl_70 = J.Get(J.Get(J.Get(self, N.G, ref S[346]), N.player, ref S[347]), N.pos, ref S[348]);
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
public static Val Thief_23_gust(Val self, Val pl_77, Val f_78) { if ((J.Eq(J.Get(self, N.state, ref S[369]), (Val)("dazed")) || J.Eq(J.Get(self, N.state, ref S[370]), (Val)("caught")))) { return (Val)(false);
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
_ = M_audio.sfx_20((Val)("hit"), default(Val));
return (Val)(true);
}
public static Val Thief_23_update(Val self, Val dt_82) { Val G_83 = J.Get(self, N.G, ref S[411]);
Val pl_84 = J.Get(J.Get(G_83, N.player, ref S[412]), N.pos, ref S[413]);
Val o_85 = J.Get(self, N.o, ref S[414]);
_ = J.Set(self, N.t, ref S[416], J.Add(J.Get(self, N.t, ref S[415]), dt_82));
double d_86 = Lib.Hypot((J.Xn(pl_84, ref S[417]) - J.Xn(J.Get(self, N.pos, ref S[418]), ref S[419])), (J.Zn(pl_84, ref S[420]) - J.Zn(J.Get(self, N.pos, ref S[421]), ref S[422])));
if ((!J.T(J.Get(self, N.seen, ref S[423])) && (d_86 < 18d))) { _ = J.Set(self, N.seen, ref S[424], true);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(J.Get(G_83, N.ui, ref S[425]), N.banner, ref S[426], "a thief!", "Nab the gull", "Whatever that is, it isn't his");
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
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[475]), J.O(L4, 16d, 16777215d, 3d, 0.6d, 0.3d));
}
} else if (J.Eq(J.Get(self, N.state, ref S[476]), (Val)("dazed"))) { _ = J.Set(J.Get(o_85, N.rotation, ref S[478]), N.z, ref S[479], 1.4d);
if ((Lib.Random() < (J.N(dt_82) * 6d))) { _ = M_fx.burst_22((J.T(J.Get(self, N.v, ref S[480])) ? J.M(J.M(J.Get(self, N.v, ref S[481]), N.copy, ref S[482], J.Get(self, N.pos, ref S[483])), N.setY, ref S[484], (J.Yn(J.Get(self, N.pos, ref S[485]), ref S[486]) + 1.4d)) : J.Set(self, N.v, ref S[489], J.M(J.Get(self, N.pos, ref S[487]), N.clone, ref S[488]))), J.O(L4, 1d, 16773280d, 1d, 0.5d, 0.25d));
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
public static Val Missions_24_ctor(Val self, Val G_95) { _ = J.Set(self, N.G, ref S[527], G_95);
Val st_96 = J.Get(G_95, N.state, ref S[528]);
_ = J.Set(st_96, N.missions, ref S[530], (J.T(out Val t31, J.Get(st_96, N.missions, ref S[529])) ? t31 : (Val)J.O0()));
Val M_97 = J.Get(st_96, N.missions, ref S[531]);
_ = J.Set(M_97, N.seen, ref S[533], (J.T(out Val t32, J.Get(M_97, N.seen, ref S[532])) ? t32 : (Val)J.O0()));
_ = J.Set(self, N.extras, ref S[534], (Val)J.O0());
_ = J.Set(self, N.chiefs, ref S[535], (Val)J.O0());
_ = J.Set(self, N.chiefAt, ref S[536], (Val)J.O0());
_ = J.Set(self, N.shards, ref S[537], (Val)J.O0());
{ Arr t33 = J.It(ISLES_16); for (int it33 = 0; it33 < t33.n; it33++) { Val id_98 = t33.a[it33];
{ Val isl_99 = default(Val);
Val R_100 = default(Val);
Val r_101 = default(Val);
isl_99 = J.M(M_world.ISLANDS_128, N.find, ref S[538], J.F1((_20, i_105) => (Val)(J.Eq(J.Get(i_105, N.id, ref S[539]), id_98))));
R_100 = J.Get(isl_99, N.R, ref S[540]);
r_101 = M_world.rng_19((9000d + (J.N(J.Get(isl_99, N.seed, ref S[541])) * 31d)));
Val m_102 = J.GetK(MISSIONS_15, id_98);
bool ok_103(Val p_106) => ((((!J.T((J.NN(out Val t34, J.Get(G_95, N.dune, ref S[542])) ? J.M(t34, N.pitAt, ref S[543], J.X(p_106, ref S[544]), J.Z(p_106, ref S[545])) : default(Val))) && !J.T(J.M(J.Get(G_95, N.platforms, ref S[546]), N.some, ref S[547], J.F1((_22, q_107) => (J.T(out Val t35, J.Get(q_107, N.solid, ref S[548])) ? (Val)((Lib.Hypot((J.Xn(p_106, ref S[554]) - J.Xn(q_107, ref S[555])), (J.Zn(p_106, ref S[556]) - J.Zn(q_107, ref S[557]))) < (J.Gn(q_107, N.r, ref S[558]) + 1.2d))) : t35))))) && (!J.T(J.Get(G_95, N.cinder, ref S[559])) || !J.T(J.Len(J.M(J.Get(G_95, N.cinder, ref S[560]), N.cellsNear, ref S[561], J.X(p_106, ref S[562]), J.Z(p_106, ref S[563]), 2.6d))))) && (!J.Eq(id_98, (Val)("tide")) || (J.Yn(p_106, ref S[567]) > J.N(J.Add(J.Add(J.Get(isl_99, N.cy, ref S[568]), J.Get(M_world.TSEA_71, N.high, ref S[569])), (Val)(0.6d)))))) && !J.T((J.NN(out Val t36, J.Get(isl_99, N.wet, ref S[570])) ? J.CS(t36, isl_99, ((J.Xn(p_106, ref S[571]) - J.Gn(isl_99, N.cx, ref S[572])) / J.N((J.T(out Val t37, J.Get(isl_99, N.S, ref S[573])) ? t37 : (Val)(1d)))), ((J.Zn(p_106, ref S[574]) - J.N(J.Get(isl_99, N.cz, ref S[575]))) / J.N((J.T(out Val t38, J.Get(isl_99, N.S, ref S[576])) ? t38 : (Val)(1d))))) : default(Val))));
Val spot_104(double minR_108, double maxR_109, double up_110) { { double k_111 = 0d;
for (; (k_111 < 90d); k_111++) { { double a_112 = (J.N(J.C(r_101)) * 6.283d);
double d_113 = (J.N(R_100) * (minR_108 + (J.N(J.C(r_101)) * (maxR_109 - minR_108))));
Val p_114 = M_world.P_147(id_98, (Lib.Cos(a_112) * d_113), (Lib.Sin(a_112) * d_113), up_110);
Val q_115 = M_world.surfaceAt_137(J.X(p_114, ref S[577]), J.Z(p_114, ref S[578]));
if ((((J.T(q_115) && J.Eq(J.Get(q_115, N.id, ref S[579]), id_98)) && (Math.Abs(((J.Yn(q_115, ref S[582]) + up_110) - J.Yn(p_114, ref S[583]))) < 0.2d)) && ok_103(q_115))) { return p_114;
}
} } }
return M_world.P_147(id_98, 0d, 0d, up_110);
}
{ double i_116 = 0d;
for (; (i_116 < 8d); i_116++) { { _ = spot_104(0.2d, 0.82d, ((i_116 < 3d) ? 2.5d : 1d));
} } }
{ double i_117 = 0d;
for (; (i_117 < 3d); i_117++) { { _ = spot_104(0.25d, 0.75d, 0d);
} } }
_ = J.SetK(J.Get(self, N.chiefAt, ref S[585]), id_98, spot_104(0.3d, 0.6d, 0d));
{ Arr t40 = J.It(J.M(self, N.kinds, ref S[586], id_98)); for (int it40 = 0; it40 < t40.n; it40++) { Val k_118 = t40.a[it40];
{ _ = J.SetK(J.Get(self, N.shards, ref S[588]), string.Concat(J.S(id_98), "-", J.S(k_118)), J.O(L7, string.Concat(J.S(id_98), "-", J.S(k_118)), id_98, k_118, J.GetK(m_102, k_118)));
} } }
if (J.T(J.Get(m_102, N.thief, ref S[589]))) { { double i_119 = 0d;
for (; (i_119 < 12d); i_119++) { { _ = J.C(r_101);
} } }
}
if (J.T(J.Get(m_102, N.thief, ref S[590]))) { _ = J.Set(self, N.perches, ref S[600], J.M(Lib.Array_from(J.O(L8, 9d), J.F2((_24, __120, i_121) => spot_104((0.3d + ((J.N(i_121) % 3d) * 0.17d)), (0.4d + ((J.N(i_121) % 3d) * 0.17d)), 0.05d))), N.sort, ref S[591], J.F2((_25, a_122, b_123) => (Val)((Lib.Atan2((J.Zn(a_122, ref S[592]) - J.N(J.Get(isl_99, N.cz, ref S[593]))), (J.Xn(a_122, ref S[594]) - J.Gn(isl_99, N.cx, ref S[595]))) - Lib.Atan2((J.Zn(b_123, ref S[596]) - J.N(J.Get(isl_99, N.cz, ref S[597]))), (J.Xn(b_123, ref S[598]) - J.Gn(isl_99, N.cx, ref S[599]))))))));
}
} } }
_ = J.Set(self, N.gate, ref S[601], J.Len(M_road.PIECES_20));
_ = J.Set(self, N.v, ref S[602], (Val)new Three.Vector3());
return default(Val);
}
public static Val Missions_24_extra(Val self, Val id_124, Val k_125, Val name_126, Val p26_3) { Val open_127 = J.Def(p26_3) ? p26_3 : J.F0((_27) => (Val)(true));
Val q_128 = J.SetK(J.Get(self, N.shards, ref S[604]), string.Concat(J.S(id_124), "-", J.S(k_125)), J.O(L7, string.Concat(J.S(id_124), "-", J.S(k_125)), id_124, k_125, name_126));
_ = J.M(J.SetK(J.Get(self, N.extras, ref S[607]), id_124, (J.T(out Val t44, J.GetK(J.Get(self, N.extras, ref S[606]), id_124)) ? t44 : J.A())), N.push, ref S[608], J.O(L9, k_125, name_126, open_127));
return q_128;
}
public static Val Missions_24_kinds(Val self, Val id_129) { return (J.T(J.Get(J.GetK(MISSIONS_15, id_129), N.thief, ref S[609])) ? J.A("chief", "thief") : J.A("chief"));
}
public static Val Missions_24_gust(Val self, Val pl_130, Val f_131) { if (((J.T(J.Get(self, N.thief, ref S[610])) && J.Eq(J.Get(J.Get(self, N.G, ref S[611]), N.level, ref S[612]), (Val)("tide"))) && J.T(J.M(self, N.open, ref S[613], "tide")))) { _ = J.M(J.Get(self, N.thief, ref S[614]), N.gust, ref S[615], pl_130, f_131);
}
return default(Val);
}
public static Val Missions_24_found(Val self) { return (Val)(M_road.foundOf_24(J.Get(J.Get(self, N.G, ref S[616]), N.state, ref S[617])));
}
public static Val Missions_24_count(Val self) { return (Val)(M_road.piecesOf_23(J.Get(J.Get(self, N.G, ref S[618]), N.state, ref S[619])));
}
public static Val Missions_24_total(Val self) { return (Val)(J.Len(M_road.PIECES_20));
}
public static Val Missions_24_open(Val self, Val id_132) { return (Val)((!!J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[620]), N.state, ref S[621]), J.Get(J.GetK(MISSIONS_15, id_132), N.flag, ref S[622]))) && !J.T((J.NN(out Val t47, J.Get(J.Get(self, N.G, ref S[623]), N.showpiece, ref S[624])) && J.NN(out Val t46, J.GetK(t47, id_132)) ? J.Get(t46, N.busy, ref S[625]) : default(Val)))));
}
public static Val Missions_24_done(Val self, Val id_133, Val k_134) { return (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[626]), N.state, ref S[627]), N.solved, ref S[628]), string.Concat("m-", J.S(id_133), "-", J.S(k_134)))));
}
public static Val Missions_24_win(Val self, Val id_135, Val k_136, Val at_137) { Val G_138 = J.Get(self, N.G, ref S[629]);
string key_139 = string.Concat(J.S(id_135), "-", J.S(k_136));
Val q_140 = J.GetK(J.Get(self, N.shards, ref S[630]), key_139);
if (J.T(J.GetK(J.Get(J.Get(G_138, N.state, ref S[631]), N.solved, ref S[632]), ("m-" + key_139)))) { return default(Val);
}
_ = J.SetK(J.Get(J.Get(G_138, N.state, ref S[635]), N.solved, ref S[636]), ("m-" + key_139), 1d);
double n_141 = (J.Eq(k_136, (Val)("chief")) ? 60d : 30d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.v, ref S[637]), N.copy, ref S[638], at_137), N.setY, ref S[639], (J.Yn(at_137, ref S[640]) + 1.2d)), J.O(L10, 50d, 16767370d, 6d, 1d, 0.45d, 3d));
_ = J.M(G_138, N.addMotes, ref S[641], n_141);
_ = J.M(J.Get(G_138, N.ui, ref S[642]), N.hint, ref S[643], string.Concat(J.S(J.Get(q_140, N.name, ref S[644])), " &nbsp;&middot;&nbsp; done &nbsp;&middot;&nbsp; ", J.S(n_141), " motes"), 5d);
if (J.NN(out Val t49, J.Get(G_138, N.cheer, ref S[645]))) { _ = J.M(t49, N.won, ref S[646], id_135, at_137); }
_ = J.M(G_138, N.save, ref S[647]);
return default(Val);
}
public static Val Missions_24_rows(Val self, Val id_142) { Val ex_143 = J.M(J.M((J.T(out Val t50, J.GetK(J.Get(self, N.extras, ref S[648]), id_142)) ? t50 : J.A()), N.filter, ref S[649], J.F1((_37, e_144) => J.M(e_144, N.open, ref S[650]))), N.map, ref S[651], J.F1((_38, e_145) => J.O(L11, J.Get(e_145, N.k, ref S[652]), J.Get(e_145, N.name, ref S[653]), (J.T(J.M(self, N.done, ref S[654], id_142, J.Get(e_145, N.k, ref S[655]))) ? 1d : 0d), 1d)));
if ((!J.T(J.GetK(MISSIONS_15, id_142)) || !J.T(J.M(self, N.open, ref S[656], id_142)))) { return ex_143;
}
return J.M(J.M(J.M(self, N.kinds, ref S[657], id_142), N.map, ref S[658], J.F1((_39, k_146) => J.O(L11, k_146, J.GetK(J.GetK(MISSIONS_15, id_142), k_146), (J.T(J.M(self, N.done, ref S[659], id_142, k_146)) ? 1d : 0d), 1d))), N.concat, ref S[660], ex_143);
}
public static Val Missions_24_get_active(Val self) { Val c_147 = J.GetK(J.Get(self, N.chiefs, ref S[661]), J.Get(J.Get(self, N.G, ref S[662]), N.level, ref S[663]));
return (((J.T(c_147) && !J.T(J.Get(c_147, N.dead, ref S[664]))) && J.T(J.Get(c_147, N.awake, ref S[665]))) ? c_147 : Val.Null);
}
public static Val Missions_24_pound(Val self) { return default(Val);
}
public static Val Missions_24_update(Val self, Val dt_148) { Val id_150 = default(Val);
Val G_149 = J.Get(self, N.G, ref S[666]);
id_150 = J.Get(G_149, N.level, ref S[667]);
Val st_151 = J.Get(G_149, N.state, ref S[668]);
if ((!J.T(J.GetK(MISSIONS_15, id_150)) || !J.T(J.M(self, N.open, ref S[669], id_150)))) { return default(Val);
}
Val pl_152 = J.Get(J.Get(G_149, N.player, ref S[670]), N.pos, ref S[671]);
if (((!J.T(J.M(self, N.done, ref S[672], id_150, "chief")) && !J.T(J.GetK(J.Get(self, N.chiefs, ref S[673]), id_150))) && !J.T(J.Get(G_149, N.cut, ref S[674])))) { Val c_154 = default(Val);
c_154 = J.SetK(J.Get(self, N.chiefs, ref S[680]), id_150, J.New((Val)Chief_22, J.GetK(J.Get(self, N.chiefAt, ref S[676]), id_150), J.Get(G_149, N.scene, ref S[677]), id_150, J.M(J.Get(J.GetK(MISSIONS_15, id_150), N.chief, ref S[678]), N.replace, ref S[679], Lib.Regex(" (by|in|keeps).*", ""), "")));
_ = J.Set(c_154, N.awake, ref S[681], false);
_ = J.M(J.Get(G_149, N.gloomlings, ref S[682]), N.push, ref S[683], c_154);
_ = J.Set(c_154, N.onDie, ref S[686], J.F0((_43) => J.M(self, N.win, ref S[684], id_150, "chief", J.Get(c_154, N.pos, ref S[685]))));
}
Val c_153 = J.GetK(J.Get(self, N.chiefs, ref S[687]), id_150);
if (((((J.T(c_153) && !J.T(J.Get(c_153, N.dead, ref S[688]))) && !J.T(J.Get(c_153, N.awake, ref S[689]))) && !J.T(J.Get(G_149, N.celeb, ref S[690]))) && (Lib.Hypot((J.Xn(pl_152, ref S[697]) - J.Xn(J.Get(c_153, N.pos, ref S[698]), ref S[699])), (J.Zn(pl_152, ref S[700]) - J.Zn(J.Get(c_153, N.pos, ref S[701]), ref S[702]))) < 14d))) { _ = J.Set(c_153, N.awake, ref S[703], true);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(J.Get(G_149, N.ui, ref S[704]), N.banner, ref S[705], "a chief stands its ground", J.Get(c_153, N.name, ref S[706]), "Dodge its charge as it arrives");
}
if ((J.T(c_153) && !J.T(J.Get(c_153, N.awake, ref S[707])))) { _ = J.Set(c_153, N.stun, ref S[708], 1d);
}
if (((J.T(c_153) && J.T(J.Get(c_153, N.dead, ref S[709]))) && !J.T(J.M(self, N.done, ref S[710], id_150, "chief")))) { _ = J.M(self, N.win, ref S[711], id_150, "chief", J.Get(c_153, N.pos, ref S[712]));
}
if ((J.T(J.Get(J.GetK(MISSIONS_15, id_150), N.thief, ref S[713])) && !J.T(J.M(self, N.done, ref S[714], id_150, "thief")))) { if (!J.T(J.Get(self, N.thief, ref S[715]))) { _ = J.Set(self, N.thief, ref S[717], J.New((Val)Thief_23, G_149, J.Get(self, N.perches, ref S[716])));
}
if (J.Eq(J.M(J.Get(self, N.thief, ref S[718]), N.update, ref S[719], dt_148), (Val)("caught"))) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(self, N.win, ref S[720], id_150, "thief", J.Get(J.Get(self, N.thief, ref S[721]), N.pos, ref S[722]));
}
}
return default(Val);
}
}
}
