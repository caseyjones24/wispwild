// Written by unity/tools/translate from src/missions.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_missions {
static readonly Site[] S = new Site[1289];
static readonly Lit L0 = new Lit(N.main, N.mist, N.gale, N.dusk, N.cinder, N.cspout, N.craft, N.chollow, N.rime, N.clock, N.bub, N.tee, N.sway, N.gliss, N.mum, N.span, N.slip, N.lode, N.trun, N.wool, N.weir, N.tind, N.year, N.ring, N.roll, N.cap, N.echo, N.prism, N.storm, N.dune, N.moon, N.bloom, N.tide);
static readonly Lit L1 = new Lit(N.chief, N.flag);
static readonly Lit L2 = new Lit(N.chief, N.flag, N.thief);
static readonly Lit L3 = new Lit(N.ash, N.mire, N.cliff, N.dusk);
static readonly Lit L4 = new Lit(N.col, N.rim, N.sub);
static readonly Lit L5 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L6 = new Lit(N.color, N.transparent, N.opacity, N.side, N.depthWrite);
static readonly Lit L7 = new Lit(N.color, N.emissive, N.rim);
static readonly Lit L8 = new Lit(N.vertexColors);
static readonly Lit L9 = new Lit(N.color);
static readonly Lit L10 = new Lit(N.vertexColors, N.side);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L12 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L13 = new Lit(N.x, N.y, N.z);
static readonly Lit L14 = new Lit(N.color, N.life, N.size);
static readonly Lit L15 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up, N.gravity);
static readonly Lit L17 = new Lit(N.m, N.t);
static readonly Lit L18 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L19 = new Lit(N.id, N.isle, N.k, N.name);
static readonly Lit L20 = new Lit(N.length);
static readonly Lit L21 = new Lit(N.k, N.name, N.open);
static readonly Lit L22 = new Lit(N.k, N.t, N.n, N.of);
public static Val MISSIONS_25;
public static Val ISLES_26;
public static Val v3_27;
public static Val v3b_28;
public static double CHIEF_HP_29;
public static double RING_V_30;
public static double RING_R_31;
public static Val patchGeo_32;
public static Val STYLE_33;
public static Val KINDS_34;
public static Val shapeL_35;
public static readonly Cls Chief_37 = new Cls("Chief");
public static readonly Cls Shade2_38 = new Cls("Shade2");
public static readonly Cls Thief_39 = new Cls("Thief");
public static readonly Cls Missions_40 = new Cls("Missions");
static Arr kept213;
static Arr kept214;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; MISSIONS_25 = default(Val); ISLES_26 = default(Val); v3_27 = default(Val); v3b_28 = default(Val); CHIEF_HP_29 = default(double); RING_V_30 = default(double); RING_R_31 = default(double); patchGeo_32 = default(Val); STYLE_33 = default(Val); KINDS_34 = default(Val); shapeL_35 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_entities.Init();
M_shaders.Init();
M_beasts.Init();
M_fx.Init();
M_audio.Init();
M_levels.Init();
M_furnace.Init();
M_road.Init();
Main();
}
static Val Main() { Val self = default(Val);
MISSIONS_25 = J.O(L0, J.O(L1, "The Furnace by the east cliff", "heart"), J.O(L1, "The Mire Chief in the reeds", "heart2"), J.O(L1, "The Cliff Chief keeps watch", "heart4"), J.O(L1, "The Dusk Chief in the deep dark", "heart5"), J.O(L1, "The Slag Chief on the black ridge", "heart6"), J.O(L1, "The Spout Chief among the fountains", "heart7"), J.O(L1, "The Drift Chief on the far shore", "heart8"), J.O(L1, "The Hollow Chief under the nests", "heart9"), J.O(L1, "The Frost Chief in the snow", "heart10"), J.O(L1, "The Gear Chief in the works", "heart11"), J.O(L1, "The Bubble Chief on the sand bar", "heart20"), J.O(L1, "The Teeter Chief by the windmill", "heart21"), J.O(L1, "The Bough Chief among the roots", "heart31"), J.O(L1, "The Floe Chief by the needle", "heart34"), J.O(L1, "The Green Chief by the maypoles", "heart33"), J.O(L1, "The Crag Chief by the towers", "heart32"), J.O(L1, "The Kiln Chief by the pits", "heart30"), J.O(L1, "The Rust Chief among the stones", "heart29"), J.O(L1, "The Yard Chief among the sidings", "heart28"), J.O(L1, "The Bell Chief by the walls", "heart27"), J.O(L1, "The Sluice Chief on the terraces", "heart26"), J.O(L1, "The Smoulder Chief in the stubble", "heart25"), J.O(L1, "The Bramble Chief in the old wood", "heart24"), J.O(L1, "The Ring Chief by the standing stones", "heart23"), J.O(L1, "The Tumble Chief on the summit", "heart22"), J.O(L1, "The Cap Chief under the gills", "heart19"), J.O(L1, "The Echo Chief in the mist", "heart18"), J.O(L1, "The Prism Chief among the crystals", "heart17"), J.O(L1, "The Gale Chief on the moor", "heart16"), J.O(L1, "The Sand Chief in the sinks", "heart15"), J.O(L1, "The Hollow Chief in the crater", "heart14"), J.O(L1, "The Thorn Chief in the ferns", "heart13"), J.O(L2, "The Brine Chief on the beach", "heart12", "Catch Nab, the gull thief"));
ISLES_26 = Lib.Object_keys(MISSIONS_25);
v3_27 = (Val)new Three.Vector3();
v3b_28 = (Val)new Three.Vector3();
CHIEF_HP_29 = 36d;
RING_V_30 = 9.5d;
RING_R_31 = 12d;
patchGeo_32 = J.M((Val)new Three.CircleGeometry(1d, 24d), N.rotateX, ref S[0], ((-Math.PI) / 2d));
STYLE_33 = J.O(L3, J.O(L4, 3808280d, 16747082d, "It ate every fire on the island"), J.O(L4, 1848374d, 7000240d, "It drank the lake, and it wants more"), J.O(L4, 2896984d, 10148095d, "It swallowed the wind"), J.O(L4, 2759236d, 12618495d, "It keeps the lights it stole"));
KINDS_34 = Lib.Object_keys(STYLE_33);
shapeL_35 = (Val)new Three.SphereGeometry(0.085d, 12d, 9d);
Chief_37.Setup((Val)M_entities.Gloomling_79);
Chief_37.ctor = (Fn)J.F4(Chief_37_ctor).o;
Chief_37.Method(N.dress, J.F0(Chief_37_dress));
Chief_37.Method(N.damage, J.F5(Chief_37_damage));
Chief_37.Method(N.freeze, J.F0(Chief_37_freeze));
Chief_37.Method(N.die, J.F2(Chief_37_die));
Chief_37.Method(N.tidy, J.F0(Chief_37_tidy));
Chief_37.Method(N.rise, J.F1(Chief_37_rise));
Chief_37.Method(N.landed, J.F0(Chief_37_landed));
Chief_37.Method(N.tumble, J.F2(Chief_37_tumble));
Chief_37.Method(N.again, J.F0(Chief_37_again));
Chief_37.Method(N.fight, J.F2(Chief_37_fight));
Chief_37.Method(N.endSp, J.F0(Chief_37_endSp));
Chief_37.Method(N.choke, J.F2(Chief_37_choke));
Chief_37.Method(N.special, J.F2(Chief_37_special));
Chief_37.Method(N.split, J.F1(Chief_37_split));
Chief_37.Method(N.cover, J.F2(Chief_37_cover));
Chief_37.Method(N.scorch, J.F1(Chief_37_scorch));
Chief_37.Method(N.blown, J.F3(Chief_37_blown));
Chief_37.Method(N.pound, J.F2(Chief_37_pound));
Chief_37.Method(N.update, J.F2(Chief_37_update));
Chief_37.Method(N.pose, J.F1(Chief_37_pose));
Shade2_38.Setup((Val)M_entities.Gloomling_79);
Shade2_38.ctor = (Fn)J.F3(Shade2_38_ctor).o;
Shade2_38.Method(N.blown, J.F1(Shade2_38_blown));
Shade2_38.Method(N.update, J.F2(Shade2_38_update));
Thief_39.Setup(default(Val));
Thief_39.ctor = (Fn)J.F2(Thief_39_ctor).o;
Thief_39.Method(N.hop, J.F0(Thief_39_hop));
Thief_39.Method(N.gust, J.F2(Thief_39_gust));
Thief_39.Method(N.update, J.F1(Thief_39_update));
Missions_40.Setup(default(Val));
Missions_40.ctor = (Fn)J.F1(Missions_40_ctor).o;
Missions_40.Method(N.extra, J.F4(Missions_40_extra));
Missions_40.Method(N.kinds, J.F1(Missions_40_kinds));
Missions_40.Method(N.gust, J.F2(Missions_40_gust));
Missions_40.Method(N.found, J.F0(Missions_40_found));
Missions_40.Method(N.count, J.F0(Missions_40_count));
Missions_40.Method(N.total, J.F0(Missions_40_total));
Missions_40.Method(N.open, J.F1(Missions_40_open));
Missions_40.Method(N.done, J.F2(Missions_40_done));
Missions_40.Method(N.win, J.F3(Missions_40_win));
Missions_40.Method(N.rows, J.F1(Missions_40_rows));
Missions_40.Getter(N.active, J.F0(Missions_40_get_active));
Missions_40.Method(N.pound, J.F2(Missions_40_pound));
Missions_40.Method(N.update, J.F1(Missions_40_update));
return default(Val);
}
public static Val Chief_37_ctor(Val self, Val pos_43, Val scene_44, Val isle_45, Val name_46) { _ = M_entities.Gloomling_79_ctor(self, pos_43, scene_44, isle_45);
_ = J.Set(self, N.name, ref S[1], name_46);
_ = J.Set(self, N.kind, ref S[3], J.At(KINDS_34, (Lib.Max(0d, J.N(J.M(ISLES_26, N.indexOf, ref S[2], isle_45))) % 4d)));
_ = J.Set(self, N.sub, ref S[6], J.Get(J.GetK(STYLE_33, J.Get(self, N.kind, ref S[4])), N.sub, ref S[5]));
_ = J.Set(self, N.hp, ref S[8], J.Set(self, N.maxHp, ref S[7], CHIEF_HP_29));
_ = J.Set(self, N.reach, ref S[9], 2.6d);
_ = J.Set(self, N.girth, ref S[10], 1.5d);
_ = J.Set(self, N.tall, ref S[11], 3.1d);
_ = J.Set(self, N.rush, ref S[12], 18d);
_ = J.Set(self, N.tellT, ref S[13], 0.7d);
_ = J.Set(self, N.far, ref S[14], 9d);
_ = J.Set(self, N.want, ref S[15], 6.5d);
_ = J.Set(self, N.reward, ref S[16], 20d);
_ = J.Set(self, N.fearless, ref S[20], J.Set(self, N.fighter, ref S[19], J.Set(self, N.chief, ref S[18], J.Set(self, N.poise, ref S[17], true))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[21]), N.scale, ref S[22]), N.setScalar, ref S[23], 2.1d);
_ = J.Set(self, N.left, ref S[24], 0d);
_ = J.Set(self, N.throwCd, ref S[25], 0d);
_ = J.Set(self, N.round, ref S[26], 0d);
_ = J.Set(self, N.spCd, ref S[27], 4d);
_ = J.Set(self, N.sp, ref S[28], Val.Null);
_ = J.Set(self, N.spT, ref S[29], 0d);
_ = J.Set(self, N.helpers, ref S[30], J.A());
_ = J.Set(self, N.pools, ref S[31], J.A());
_ = J.M(self, N.dress, ref S[32]);
Val flat_47 = J.F2((_2, color_48, opacity_49) => { Val m_50 = (Val)new Three.Mesh(patchGeo_32, (Val)new Three.MeshBasicMaterial(J.O(L5, color_48, true, opacity_49, false, true, (-4d), (-4d))));
_ = J.Set(m_50, N.visible, ref S[33], false);
_ = J.Set(J.Get(m_50, N.userData, ref S[38]), N.level, ref S[39], J.Get(J.Get(J.Get(self, N.obj, ref S[35]), N.userData, ref S[36]), N.level, ref S[37]));
_ = J.Set(J.Get(m_50, N.userData, ref S[41]), N.crisp, ref S[42], true);
_ = J.M(scene_44, N.add, ref S[43], m_50);
_ = M_levels.placeNew_13(m_50);
return m_50;
});
_ = J.Set(self, N.flat, ref S[44], flat_47);
_ = J.Set(self, N.shade, ref S[45], J.C(flat_47, 656916d, 0.55d));
_ = J.Set(self, N.ring, ref S[46], (Val)new Three.Mesh((Val)new Three.RingGeometry(0.86d, 1d, 56d), (Val)new Three.MeshBasicMaterial(J.O(L6, 16756832d, true, 0.8d, Three.DoubleSide, false))));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[49]), N.rotation, ref S[50]), N.x, ref S[51], ((-Math.PI) / 2d));
_ = J.Set(J.Get(self, N.ring, ref S[53]), N.visible, ref S[54], false);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[60]), N.userData, ref S[61]), N.level, ref S[62], J.Get(J.Get(J.Get(self, N.obj, ref S[57]), N.userData, ref S[58]), N.level, ref S[59]));
_ = J.M(scene_44, N.add, ref S[63], J.Get(self, N.ring, ref S[64]));
_ = M_levels.placeNew_13(J.Get(self, N.ring, ref S[65]));
_ = J.Set(self, N.ringR, ref S[66], 0d);
return default(Val);
}
public static Val Chief_37_dress(Val self) { Val s_52 = default(Val);
Val S_51 = J.GetK(STYLE_33, J.Get(self, N.kind, ref S[67]));
s_52 = J.New((Val)M_beasts.Sculpt_13);
Val g_53 = J.Get(self, N.obj, ref S[68]);
_ = J.Set(J.Get(self, N.body, ref S[72]), N.material, ref S[73], M_entities.gloomMat_68(J.O(L7, J.Get(S_51, N.col, ref S[70]), 1576750d, J.Get(S_51, N.rim, ref S[71]))));
Val mat_54 = Val.Null;
if (J.Eq(J.Get(self, N.kind, ref S[74]), (Val)("ash"))) { { double i_55 = 0d;
for (; (i_55 < 7d); i_55++) { { double a_56 = ((i_55 / 7d) * 6.283d);
_ = J.M(s_52, N.add, ref S[75], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_56) * 0.3d), 0d, (Lib.Sin(a_56) * 0.3d)), J.A((Lib.Cos(a_56) * 0.5d), 0.3d, (Lib.Sin(a_56) * 0.5d)), J.A((Lib.Cos(a_56) * 0.42d), 0.75d, (Lib.Sin(a_56) * 0.42d))), J.A(0.13d, 0.1d, 0.02d), 8d, 12d, default(Val)), 16751162d);
} } }
_ = (mat_54 = (Val)new Three.MeshBasicMaterial(J.O(L8, true)));
} else if (J.Eq(J.Get(self, N.kind, ref S[76]), (Val)("mire"))) { { double i_57 = 0d;
for (; (i_57 < 11d); i_57++) { { double a_58 = (i_57 * 2.4d);
double r_59 = (0.1d + (i_57 * 0.035d));
_ = J.M(s_52, N.add, ref S[77], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_58) * r_59), 0d, (Lib.Sin(a_58) * r_59)), J.A(((Lib.Cos(a_58) * r_59) * 1.5d), 0.6d, ((Lib.Sin(a_58) * r_59) * 1.5d)), J.A(((Lib.Cos(a_58) * r_59) * 2.4d), (1.15d - (i_57 * 0.04d)), ((Lib.Sin(a_58) * r_59) * 2.4d))), J.A(0.04d, 0.035d, 0.015d), 7d, 12d, default(Val)), (J.T((i_57 % 2d)) ? 6982218d : 9085018d));
if (((i_57 % 3d) == 0d)) { _ = J.M(s_52, N.add, ref S[78], M_beasts.egg_8(0.07d, 0.19d, 0.07d, Val.Null, 12d, default(Val)), 6964264d, J.A(((Lib.Cos(a_58) * r_59) * 2.1d), (0.95d - (i_57 * 0.03d)), ((Lib.Sin(a_58) * r_59) * 2.1d)));
}
} } }
} else if (J.Eq(J.Get(self, N.kind, ref S[79]), (Val)("cliff"))) { _ = J.M(s_52, N.pair, ref S[80], J.F1((_4, e_60) => J.M(s_52, N.add, ref S[81], M_beasts.tube_10(J.A(J.A((J.N(e_60) * 0.25d), 0d, 0d), J.A((J.N(e_60) * 0.8d), 0.3d, (-0.1d)), J.A((J.N(e_60) * 1.15d), 0.8d, 0d), J.A((J.N(e_60) * 1d), 1.25d, 0.2d)), J.A(0.19d, 0.16d, 0.11d, 0.02d), 12d, 30d, J.F1((_5, t_61) => (Val)((1d + (0.08d * Lib.Sin((J.N(t_61) * 60d))))))), 14735036d)));
{ double i_62 = 0d;
for (; (i_62 < 9d); i_62++) { { _ = J.M(s_52, N.add, ref S[82], M_beasts.blade_12((Val)(0.8d), 0.22d, 0.25d, 0.35d), (J.T((i_62 % 2d)) ? 14674164d : 10137804d), J.A(0d, (-0.1d), (-0.15d)), J.A(((-0.9d) - (0.1d * (i_62 % 3d))), ((i_62 - 4d) * 0.3d), 0d));
} } }
} else { _ = antlers_36(s_52);
_ = J.Set(self, N.lamp, ref S[83], (Val)new Three.Group());
{ double i_64 = 0d;
for (; (i_64 < 5d); i_64++) { { Val q_65 = (Val)new Three.Mesh(shapeL_35, (Val)new Three.MeshBasicMaterial(J.O(L9, 16767120d)));
double b_66 = ((i_64 - 2d) * 0.42d);
_ = J.M(J.Get(q_65, N.position, ref S[84]), N.set, ref S[85], (Lib.Sin(b_66) * 0.72d), (0.42d + ((i_64 % 2d) * 0.16d)), (Lib.Cos(b_66) * 0.72d));
_ = J.M(J.Get(self, N.lamp, ref S[86]), N.add, ref S[87], q_65);
} } }
Val gl_63 = M_fx.glowSprite_24((Val)(16760928d), 2.2d, 0.7d);
_ = J.M(J.Get(gl_63, N.position, ref S[88]), N.set, ref S[89], 0d, 0.5d, 0.8d);
_ = J.M(J.Get(self, N.lamp, ref S[90]), N.add, ref S[91], gl_63);
_ = J.M(g_53, N.add, ref S[92], J.Get(self, N.lamp, ref S[93]));
}


_ = J.Set(self, N.crown, ref S[95], J.M(s_52, N.mesh, ref S[94], (J.T(out Val t7, mat_54) ? t7 : M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, true, Three.DoubleSide)))), g_53, J.A(0d, 1.35d, (-0.05d))));
return default(Val);
}
public static Val Chief_37_damage(Val self, Val n_67, Val from_68, Val G_69, Val knock_70, Val heavy_71) { if (((J.T(J.Get(self, N.dead, ref S[96])) || !J.T(J.Get(self, N.awake, ref S[97]))) || J.T(J.Get(self, N.sunk, ref S[98])))) { return (Val)(false);
}
bool open_72 = (J.Eq(J.Get(self, N.mode, ref S[99]), (Val)("down")) && (J.N(J.Get(self, N.open, ref S[101])) > 0d));
if (J.T(J.Get(self, N.returned, ref S[102]))) { _ = (n_67 = (Val)(4d));
}
if ((J.Gn(self, N.soak, ref S[104]) > 0d)) { _ = (n_67 = J.Add(n_67, (Val)(0.5d)));
}
if (open_72) { _ = (n_67 = (J.N(n_67) * 2d));
}
_ = J.Set(self, N.hp, ref S[106], (J.Gn(self, N.hp, ref S[105]) - J.N(n_67)));
_ = J.Set(self, N.hitT, ref S[107], 0.2d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_69, N.hitStop, ref S[108], ((J.Gn(self, N.hp, ref S[110]) <= 0d) ? 0.14d : 0.03d));
_ = J.M(G_69, N.shake, ref S[111], (open_72 ? 0.25d : 0.12d));
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[112], J.X(J.Get(self, N.pos, ref S[113]), ref S[114]), (J.Yn(J.Get(self, N.pos, ref S[115]), ref S[116]) + 1.8d), J.Z(J.Get(self, N.pos, ref S[117]), ref S[118])), J.O(L11, (open_72 ? 18d : 9d), (open_72 ? (Val)(16767370d) : J.Get(J.GetK(STYLE_33, J.Get(self, N.kind, ref S[119])), N.rim, ref S[120])), 6d, 0.45d, 0.45d));
if ((J.Gn(self, N.hp, ref S[122]) <= 0d)) { _ = J.M(self, N.die, ref S[123], G_69, true);
return (Val)(true);
}
double r_73 = Lib.Min(2d, Math.Floor(((1d - (J.Gn(self, N.hp, ref S[124]) / J.Gn(self, N.maxHp, ref S[125]))) * 3d)));
if ((r_73 > J.N(J.Get(self, N.round, ref S[127])))) { _ = J.Set(self, N.round, ref S[128], r_73);
_ = J.M(self, N.rise, ref S[129], G_69);
return (Val)(true);
}
if (((((J.T(heavy_71) && (J.Gn(self, N.throwCd, ref S[131]) <= 0d)) && !open_72) && !J.Eq(J.Get(self, N.mode, ref S[132]), (Val)("lunge"))) && !J.T(J.Get(self, N.sp, ref S[133])))) { _ = J.Set(self, N.throwCd, ref S[134], 9d);
_ = J.M(self, N.tumble, ref S[135], G_69, false);
}
return (Val)(true);
}
public static Val Chief_37_freeze(Val self) { _ = J.Set(self, N.soak, ref S[136], 0d);
_ = J.Set(self, N.stun, ref S[138], Lib.Max(J.Gn(self, N.stun, ref S[137]), 0.8d));
_ = M_audio.sfx_20((Val)("ice"), default(Val));
return default(Val);
}
public static Val Chief_37_die(Val self, Val G_74, Val drop_75) { _ = M_entities.Gloomling_79_die(self, G_74, drop_75);
_ = J.M(self, N.tidy, ref S[139]);
return default(Val);
}
public static Val Chief_37_tidy(Val self) { _ = J.M(self, N.endSp, ref S[140]);
{ Arr t8 = J.It(J.Get(self, N.pools, ref S[141])); for (int it8 = 0; it8 < t8.n; it8++) { Val q_76 = t8.a[it8];
{ _ = J.Set(J.Get(q_76, N.m, ref S[143]), N.visible, ref S[144], false);
} } }
_ = J.Set(J.Get(self, N.pools, ref S[146]), N.length, ref S[147], 0d);
{ Arr t11 = J.It(J.Get(self, N.helpers, ref S[148])); for (int it11 = 0; it11 < t11.n; it11++) { Val g_77 = t11.a[it11];
{ if (!J.T(J.Get(g_77, N.dead, ref S[149]))) { _ = J.Set(g_77, N.dead, ref S[150], true);
_ = J.Set(J.Get(g_77, N.obj, ref S[152]), N.visible, ref S[153], false);
_ = M_fx.burst_22(J.Get(g_77, N.pos, ref S[154]), J.O(L11, 20d, 6967216d, 5d, 0.6d, 0.5d));
}
} } }
_ = J.Set(J.Get(self, N.helpers, ref S[156]), N.length, ref S[157], 0d);
return default(Val);
}
public static Val Chief_37_rise(Val self, Val G_78) { _ = J.M(self, N.endSp, ref S[158]);
_ = J.M(self, N.letGo, ref S[159], G_78);
_ = J.Set(self, N.open, ref S[160], 0d);
_ = J.Set(self, N.mode, ref S[161], "stalk");
_ = J.Set(self, N.atkCd, ref S[162], 1.6d);
_ = J.Set(self, N.spCd, ref S[163], 2.6d);
_ = J.Set(self, N.leap, ref S[164], true);
_ = J.Set(self, N.air, ref S[165], true);
_ = J.M(J.Get(self, N.vel, ref S[166]), N.set, ref S[167], 0d, 13d, 0d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(G_78, N.shake, ref S[168], 0.3d);
if ((J.Eq(J.Get(self, N.round, ref S[169]), (Val)(1d)) && !J.Eq(J.Get(self, N.kind, ref S[170]), (Val)("dusk")))) { { Arr t14 = (kept213 ??= J.It(J.A((-1d), 1d))); for (int it14 = 0; it14 < t14.n; it14++) { Val s_79 = t14.a[it14];
{ Val at_80 = J.M(J.Get(self, N.pos, ref S[171]), N.clone, ref S[172]);
_ = J.Set(at_80, N.x, ref S[174], (J.Xn(at_80, ref S[173]) + (J.N(s_79) * 5d)));
_ = J.Set(at_80, N.y, ref S[178], M_world.groundAt_145(J.Xn(at_80, ref S[175]), J.Zn(at_80, ref S[176]), (J.Yn(at_80, ref S[177]) + 6d)));
if ((J.Yn(at_80, ref S[180]) > (-100000000d))) { Val g_81 = J.New((Val)M_entities.Gloomling_79, at_80, J.Get(G_78, N.scene, ref S[181]), J.Get(self, N.isle, ref S[182]));
_ = J.Set(g_81, N.fearless, ref S[183], true);
_ = J.M(J.Get(self, N.helpers, ref S[184]), N.push, ref S[185], g_81);
_ = J.M(J.Get(G_78, N.gloomlings, ref S[186]), N.push, ref S[187], g_81);
_ = M_fx.burst_22(at_80, J.O(L11, 24d, 6967216d, 5d, 0.6d, 0.6d));
}
} } }
}
return default(Val);
}
public static Val Chief_37_landed(Val self) { if (J.T(J.Get(self, N.leap, ref S[188]))) { _ = J.Set(self, N.leap, ref S[189], false);
_ = J.Set(self, N.boom, ref S[190], true);
}
return default(Val);
}
public static Val Chief_37_tumble(Val self, Val G_82, Val perfect_83) { if ((J.T(perfect_83) && (J.N(J.Get(self, N.left, ref S[192])) > 0d))) { _ = J.M(self, N.again, ref S[193]);
return default(Val);
}
_ = M_entities.Gloomling_79_tumble(self, G_82, perfect_83);
_ = J.Set(self, N.open, ref S[194], (J.T(perfect_83) ? 3.2d : 2.8d));
_ = J.Set(self, N.left, ref S[195], 0d);
_ = J.Set(self, N.spCd, ref S[197], Lib.Max(J.Gn(self, N.spCd, ref S[196]), 2d));
_ = J.M(G_82, N.hintOnce, ref S[198], "chief-open", "It's seeing stars! Everything hurts it twice as much right now.", 5d);
return default(Val);
}
public static Val Chief_37_again(Val self) { _ = (J.N(J.Set(self, N.left, ref S[200], J.N(J.Get(self, N.left, ref S[199])) - 1d)) + 1d);
_ = J.Set(self, N.mode, ref S[201], "tell");
_ = J.Set(self, N.mt, ref S[202], 0.46d);
_ = J.Set(self, N.beaten, ref S[203], false);
_ = J.M(J.Get(self, N.lunge, ref S[204]), N.setLength, ref S[205], 1d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
return default(Val);
}
public static Val Chief_37_fight(Val self, Val dt_84, Val G_85) { if (((J.Gn(self, N.stun, ref S[207]) <= 0d) && (J.T(J.Get(self, N.sp, ref S[208])) || ((((J.Eq(J.Get(self, N.mode, ref S[209]), (Val)("stalk")) && (J.Set(self, N.spCd, ref S[213], (J.Gn(self, N.spCd, ref S[212]) - J.N(dt_84))) <= 0d)) && !J.Eq(J.Get(G_85, N.gloomTurn, ref S[214]), self)) && !J.T(J.Get(G_85, N.peace, ref S[215]))) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_85, N.player, ref S[226]), N.pos, ref S[227]), ref S[228]) - J.Xn(J.Get(self, N.pos, ref S[229]), ref S[230])), (J.Zn(J.Get(J.Get(G_85, N.player, ref S[231]), N.pos, ref S[232]), ref S[233]) - J.Zn(J.Get(self, N.pos, ref S[234]), ref S[235]))) < 22d))))) { _ = J.M(self, N.special, ref S[236], dt_84, G_85);
return (Val)(true);
}
Val was_86 = J.Get(self, N.mode, ref S[237]);
Val busy_87 = M_entities.Gloomling_79_fight(self, dt_84, G_85);
if ((J.Eq(J.Get(self, N.mode, ref S[238]), (Val)("tell")) && J.Eq(was_86, (Val)("stalk")))) { _ = J.Set(self, N.left, ref S[240], J.Get(self, N.round, ref S[239]));
}
if (((J.Eq(J.Get(self, N.mode, ref S[241]), (Val)("rest")) && J.Eq(was_86, (Val)("lunge"))) && (J.N(J.Get(self, N.left, ref S[243])) > 0d))) { _ = J.Set(G_85, N.gloomTurn, ref S[244], self);
_ = J.M(self, N.again, ref S[245]);
}
return busy_87;
}
public static Val Chief_37_endSp(Val self) { _ = J.Set(self, N.sp, ref S[246], Val.Null);
_ = J.Set(self, N.sunk, ref S[247], false);
_ = J.Set(self, N.noStomp, ref S[248], false);
_ = J.Set(J.Get(self, N.shade, ref S[250]), N.visible, ref S[251], false);
_ = J.Set(self, N.spCd, ref S[253], (6.5d - (J.N(J.Get(self, N.round, ref S[252])) * 1.2d)));
if (J.T(J.Get(self, N.fakes, ref S[254]))) { { Arr t16 = J.It(J.Get(self, N.fakes, ref S[255])); for (int it16 = 0; it16 < t16.n; it16++) { Val f_88 = t16.a[it16];
{ if (!J.T(J.Get(f_88, N.dead, ref S[256]))) { _ = J.Set(f_88, N.dead, ref S[257], true);
_ = J.Set(J.Get(f_88, N.obj, ref S[259]), N.visible, ref S[260], false);
_ = M_fx.burst_22(J.Get(f_88, N.pos, ref S[261]), J.O(L11, 26d, 11045592d, 5d, 0.6d, 0.6d));
}
} } }
}
_ = J.Set(self, N.fakes, ref S[262], Val.Null);
return default(Val);
}
public static Val Chief_37_choke(Val self, Val G_89, Val text_90) { _ = J.M(self, N.endSp, ref S[263]);
_ = J.M(self, N.tumble, ref S[264], G_89, false);
_ = J.Set(self, N.open, ref S[265], 3.6d);
_ = J.Set(self, N.spCd, ref S[266], 7d);
_ = J.M(G_89, N.slowMo, ref S[267], 0.25d);
if (J.T(text_90)) { _ = J.M(G_89, N.hintOnce, ref S[268], ("choke-" + J.S(J.Get(self, N.kind, ref S[269]))), text_90, 5d);
}
return default(Val);
}
public static Val Chief_37_special(Val self, Val dt_91, Val G_92) { Val pl_94 = default(Val);
Val p_93 = J.Get(self, N.pos, ref S[270]);
pl_94 = J.Get(G_92, N.player, ref S[271]);
double dx_95 = (J.Xn(J.Get(pl_94, N.pos, ref S[272]), ref S[273]) - J.Xn(p_93, ref S[274]));
double dz_96 = (J.Zn(J.Get(pl_94, N.pos, ref S[275]), ref S[276]) - J.Zn(p_93, ref S[277]));
double d_97 = (J.T(out double t18, Lib.Hypot(dx_95, dz_96)) ? t18 : 1d);
double ux_98 = (dx_95 / d_97);
double uz_99 = (dz_96 / d_97);
Val hint_100(string t_102) => J.M(G_92, N.hintOnce, ref S[278], ("sp-" + J.S(J.Get(self, N.kind, ref S[279]))), t_102, 8d);
_ = J.Set(self, N.spT, ref S[281], J.Add(J.Get(self, N.spT, ref S[280]), dt_91));
Val t_101 = J.Get(self, N.spT, ref S[282]);
if (!J.T(J.Get(self, N.sp, ref S[283]))) { _ = J.Set(self, N.sp, ref S[285], J.Get(self, N.kind, ref S[284]));
_ = J.Set(self, N.spT, ref S[286], 0d);
_ = J.Set(self, N.did, ref S[287], 0d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
if (J.Eq(J.Get(self, N.kind, ref S[288]), (Val)("dusk"))) { _ = J.M(self, N.split, ref S[289], G_92);
}
return default(Val);
}
if (J.Eq(J.Get(self, N.sp, ref S[290]), (Val)("ash"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[293]), N.rotation, ref S[294]), N.y, ref S[295], Lib.Atan2(ux_98, uz_99));
if ((J.N(t_101) < 0.95d)) { _ = hint_100("It's about to cough up fire! Throw water down its throat.");
if ((J.Gn(self, N.soak, ref S[297]) > 4d)) { _ = M_fx.burst_22(J.M(v3_27, N.set, ref S[298], J.X(p_93, ref S[299]), (J.Yn(p_93, ref S[300]) + 2.4d), J.Z(p_93, ref S[301])), J.O(L12, 40d, 15000812d, 5d, 1d, 0.8d, 4d));
_ = J.M(self, N.choke, ref S[302], G_92, "It choked on it!");
return default(Val);
}
if ((Lib.Random() < (J.N(dt_91) * 40d))) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[303], (J.Xn(p_93, ref S[304]) + (ux_98 * 1.6d)), (J.Yn(p_93, ref S[305]) + 1.8d), (J.Zn(p_93, ref S[306]) + (uz_99 * 1.6d))), J.O(L13, 0d, 3d, 0d), J.O(L14, 16747066d, 0.4d, 0.7d));
}
} else if (!J.T(J.Get(self, N.did, ref S[307]))) { _ = J.Set(self, N.did, ref S[308], 1d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(G_92, N.shake, ref S[309], 0.3d);
double n_103 = (3d + (J.N(J.Get(self, N.round, ref S[310])) * 2d));
Val from_104 = (Val)new Three.Vector3((J.Xn(p_93, ref S[311]) + (ux_98 * 1.8d)), (J.Yn(p_93, ref S[312]) + 2d), (J.Zn(p_93, ref S[313]) + (uz_99 * 1.8d)));
{ double i_105 = 0d;
for (; (i_105 < n_103); i_105++) { { double a_106 = ((i_105 - ((n_103 - 1d) / 2d)) * 0.27d);
double c_107 = Lib.Cos(a_106);
double s_108 = Lib.Sin(a_106);
double r_109 = Lib.Max(6d, d_97);
_ = J.M(J.Get(G_92, N.fight, ref S[314]), N.shoot, ref S[315], self, from_104, J.M(v3_27, N.set, ref S[316], (J.Xn(p_93, ref S[317]) + (((ux_98 * c_107) - (uz_99 * s_108)) * r_109)), (J.Yn(J.Get(pl_94, N.pos, ref S[318]), ref S[319]) + 0.6d), (J.Zn(p_93, ref S[320]) + (((ux_98 * s_108) + (uz_99 * c_107)) * r_109))), 13d, 16747066d, 0.22d);
_ = J.Set(J.At(J.Get(J.Get(G_92, N.fight, ref S[326]), N.shots, ref S[327]), (J.Len(J.Get(J.Get(G_92, N.fight, ref S[328]), N.shots, ref S[329])) - 1d)), N.end, ref S[330], J.F1((_19, q_110) => J.M(self, N.scorch, ref S[325], q_110)));
} } }
} else if ((J.N(t_101) > 1.7d)) { _ = J.M(self, N.endSp, ref S[331]);
}


} else if (J.Eq(J.Get(self, N.sp, ref S[332]), (Val)("mire"))) { if ((J.N(t_101) < 0.5d)) { _ = J.Set(self, N.sunk, ref S[334], J.Set(self, N.noStomp, ref S[333], true));
if ((Lib.Random() < (J.N(dt_91) * 60d))) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[335], (J.Xn(p_93, ref S[336]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(p_93, ref S[337]) + 0.2d), (J.Zn(p_93, ref S[338]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L13, 0d, 4d, 0d), J.O(L15, 6982272d, 0.5d, 0.5d, 9d));
}
} else if ((J.N(t_101) < 2.1d)) { _ = hint_100("It went under! Keep moving. A ground pound on its shadow will bring it up early.");
if ((J.N(t_101) < 1.75d)) { double nx_111 = (J.Xn(p_93, ref S[339]) + (ux_98 * Lib.Min(d_97, (8.2d * J.N(dt_91)))));
double nz_112 = (J.Zn(p_93, ref S[340]) + (uz_99 * Lib.Min(d_97, (8.2d * J.N(dt_91)))));
double y_113 = M_world.groundAt_145(nx_111, nz_112, (J.Yn(p_93, ref S[341]) + 2d));
if ((y_113 > (-100000000d))) { _ = J.M(p_93, N.set, ref S[342], nx_111, y_113, nz_112);
}
}
_ = J.Set(J.Get(self, N.shade, ref S[344]), N.visible, ref S[345], true);
_ = J.M(J.Get(J.Get(self, N.shade, ref S[346]), N.position, ref S[347]), N.set, ref S[348], J.X(p_93, ref S[349]), (J.Yn(p_93, ref S[350]) + 0.12d), J.Z(p_93, ref S[351]));
_ = J.M(J.Get(J.Get(self, N.shade, ref S[352]), N.scale, ref S[353]), N.setScalar, ref S[354], (1.6d + (Lib.Max(0d, (J.N(t_101) - 1.6d)) * 2.4d)));
} else if (!J.T(J.Get(self, N.did, ref S[355]))) { _ = J.Set(self, N.did, ref S[356], 1d);
_ = J.Set(self, N.sunk, ref S[358], J.Set(self, N.noStomp, ref S[357], false));
_ = J.Set(J.Get(self, N.shade, ref S[360]), N.visible, ref S[361], false);
_ = J.Set(self, N.boom, ref S[362], true);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.M(G_92, N.shake, ref S[363], 0.5d);
_ = M_fx.burst_22(p_93, J.O(L16, 60d, 9089184d, 10d, 0.8d, 0.7d, 6d, 9d));
if (((((d_97 < 2.8d) && (Math.Abs((J.Yn(J.Get(pl_94, N.pos, ref S[367]), ref S[368]) - J.Yn(p_93, ref S[369]))) < 3d)) && !J.T(J.Get(G_92, N.peace, ref S[370]))) && (J.Gn(pl_94, N.iframes, ref S[372]) <= 0d))) { _ = J.M(pl_94, N.hurt, ref S[373], p_93, G_92);
_ = J.Set(J.Get(pl_94, N.vel, ref S[375]), N.y, ref S[376], 15d);
}
} else if ((J.N(t_101) > 3d)) { _ = J.M(self, N.endSp, ref S[377]);
}



} else if (J.Eq(J.Get(self, N.sp, ref S[378]), (Val)("cliff"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[381]), N.rotation, ref S[382]), N.y, ref S[383], Lib.Atan2(ux_98, uz_99));
if ((J.N(t_101) < 1.1d)) { _ = hint_100("It's breathing in! Gust it right in the face, or get behind something.");
if ((Lib.Random() < (J.N(dt_91) * 60d))) { double a_114 = ((Lib.Random() * 1.2d) - 0.6d);
double r_115 = (5d + (Lib.Random() * 4d));
double c_116 = Lib.Cos(a_114);
double s_117 = Lib.Sin(a_114);
double qx_118 = ((ux_98 * c_116) - (uz_99 * s_117));
double qz_119 = ((ux_98 * s_117) + (uz_99 * c_116));
_ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[384], (J.Xn(p_93, ref S[385]) + (qx_118 * r_115)), ((J.Yn(p_93, ref S[386]) + 1d) + (Lib.Random() * 2d)), (J.Zn(p_93, ref S[387]) + (qz_119 * r_115))), J.O(L13, ((-qx_118) * 12d), 0d, ((-qz_119) * 12d)), J.O(L14, 13627647d, 0.5d, 0.35d));
}
} else if ((J.N(t_101) < 2.5d)) { if (!J.T(J.Get(self, N.did, ref S[388]))) { _ = J.Set(self, N.did, ref S[389], 1d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.Set(self, N.bx, ref S[390], ux_98);
_ = J.Set(self, N.bz, ref S[391], uz_99);
}
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[396]), N.rotation, ref S[397]), N.y, ref S[398], Lib.Atan2(J.Gn(self, N.bx, ref S[394]), J.Gn(self, N.bz, ref S[395])));
{ double i_120 = 0d;
for (; (i_120 < 3d); i_120++) { { if ((Lib.Random() < (J.N(dt_91) * 50d))) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[399], (J.Xn(p_93, ref S[400]) + (J.Gn(self, N.bx, ref S[401]) * 2d)), ((J.Yn(p_93, ref S[402]) + 1d) + (Lib.Random() * 1.8d)), (J.Zn(p_93, ref S[403]) + (J.Gn(self, N.bz, ref S[404]) * 2d))), J.O(L13, ((J.Gn(self, N.bx, ref S[405]) * 26d) + ((Lib.Random() - 0.5d) * 10d)), 0d, ((J.Gn(self, N.bz, ref S[406]) * 26d) + ((Lib.Random() - 0.5d) * 10d))), J.O(L14, 14677759d, 0.6d, 0.45d));
}
} } }
if (((((d_97 < 16d) && (((ux_98 * J.Gn(self, N.bx, ref S[409])) + (uz_99 * J.Gn(self, N.bz, ref S[410]))) > 0.72d)) && (Math.Abs((J.Yn(J.Get(pl_94, N.pos, ref S[414]), ref S[415]) - J.Yn(p_93, ref S[416]))) < 4d)) && !J.T(J.M(self, N.cover, ref S[417], p_93, J.Get(pl_94, N.pos, ref S[418]))))) { double k_121 = ((J.T(J.Get(pl_94, N.grounded, ref S[419])) ? 62d : 46d) * J.N(dt_91));
_ = J.Set(J.Tmp(out Val t26, J.Get(pl_94, N.vel, ref S[420])), N.x, ref S[423], (J.Xn(t26, ref S[421]) + ((J.Gn(self, N.bx, ref S[422]) * k_121) * 1.25d)));
_ = J.Set(J.Tmp(out Val t27, J.Get(pl_94, N.vel, ref S[424])), N.z, ref S[427], (J.Zn(t27, ref S[425]) + ((J.Gn(self, N.bz, ref S[426]) * k_121) * 1.25d)));
_ = J.Set(J.Tmp(out Val t28, J.Get(pl_94, N.pos, ref S[428])), N.x, ref S[431], (J.Xn(t28, ref S[429]) + ((J.Gn(self, N.bx, ref S[430]) * 7d) * J.N(dt_91))));
_ = J.Set(J.Tmp(out Val t29, J.Get(pl_94, N.pos, ref S[432])), N.z, ref S[435], (J.Zn(t29, ref S[433]) + ((J.Gn(self, N.bz, ref S[434]) * 7d) * J.N(dt_91))));
}
} else if ((J.N(t_101) > 3d)) { _ = J.M(self, N.endSp, ref S[436]);
}


} else { double a_123 = default(double);
_ = hint_100("There are three of them now! Only one's still carrying the lights.");
if (!J.T(J.Get(self, N.fakes, ref S[437]))) { _ = J.M(self, N.endSp, ref S[438]);
return default(Val);
}
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[441]), N.rotation, ref S[442]), N.y, ref S[443], Lib.Atan2(ux_98, uz_99));
if ((J.Gn(self, N.hp, ref S[446]) < J.Gn(self, N.hp0, ref S[447]))) { _ = J.M(self, N.choke, ref S[448], G_92, "That's the real one!");
return default(Val);
}
Val live_122 = J.M(J.Get(self, N.fakes, ref S[449]), N.filter, ref S[450], J.F1((_20, f_125) => (Val)(!J.T(J.Get(f_125, N.dead, ref S[451])))));
a_123 = J.Gn(J.Get(G_92, N.cam, ref S[452]), N.yaw, ref S[453]);
_ = J.Set(self, N.a0, ref S[455], (J.Gn(self, N.a0, ref S[454]) + (J.N(dt_91) * 1.3d)));
Val put_124(Val q_126, Val k_127) { double b_128 = (a_123 + (Lib.Sin((J.Gn(self, N.a0, ref S[456]) + (J.N(k_127) * 2.094d))) * 1.15d));
double r_129 = (6.5d + (Lib.Cos((J.Gn(self, N.a0, ref S[457]) + (J.N(k_127) * 2.094d))) * 1.8d));
double x_130 = (J.Xn(J.Get(pl_94, N.pos, ref S[458]), ref S[459]) - (Lib.Sin(b_128) * r_129));
double z_131 = (J.Zn(J.Get(pl_94, N.pos, ref S[460]), ref S[461]) - (Lib.Cos(b_128) * r_129));
double y_132 = M_world.groundAt_145(x_130, z_131, (J.Yn(J.Get(pl_94, N.pos, ref S[462]), ref S[463]) + 3d));
if (((y_132 > (-100000000d)) && (Math.Abs((y_132 - J.Yn(J.Get(pl_94, N.pos, ref S[466]), ref S[467]))) < 5d))) { _ = J.M(q_126, N.lerp, ref S[468], J.M(v3_27, N.set, ref S[469], x_130, y_132, z_131), Lib.Min(1d, (J.N(dt_91) * 4d)));
}
return default(Val);
}
_ = put_124(p_93, (Val)(0d));
{ Arr t31 = J.It(live_122); for (int it31 = 0; it31 < t31.n; it31++) { Val f_133 = t31.a[it31];
{ _ = put_124(J.Get(f_133, N.pos, ref S[470]), J.Get(f_133, N.k, ref S[471]));
_ = J.M(J.Get(f_133, N.vel, ref S[472]), N.set, ref S[473], 0d, 0d, 0d);
} } }
if ((!J.T(J.Len(live_122)) || (J.N(t_101) > 7d))) { { Arr t32 = J.It(live_122); for (int it32 = 0; it32 < t32.n; it32++) { Val f_134 = t32.a[it32];
{ _ = J.M(J.Get(G_92, N.fight, ref S[474]), N.shoot, ref S[475], f_134, J.M(J.M(J.Get(f_134, N.pos, ref S[476]), N.clone, ref S[477]), N.setY, ref S[478], (J.Yn(J.Get(f_134, N.pos, ref S[479]), ref S[480]) + 2d)), J.M(v3_27, N.set, ref S[481], J.X(J.Get(pl_94, N.pos, ref S[482]), ref S[483]), (J.Yn(J.Get(pl_94, N.pos, ref S[484]), ref S[485]) + 1d), J.Z(J.Get(pl_94, N.pos, ref S[486]), ref S[487])), 15d, 12094207d);
} } }
_ = J.M(J.Get(G_92, N.fight, ref S[488]), N.shoot, ref S[489], self, J.M(v3b_28, N.set, ref S[490], J.X(p_93, ref S[491]), (J.Yn(p_93, ref S[492]) + 2d), J.Z(p_93, ref S[493])), J.M(v3_27, N.set, ref S[494], J.X(J.Get(pl_94, N.pos, ref S[495]), ref S[496]), (J.Yn(J.Get(pl_94, N.pos, ref S[497]), ref S[498]) + 1d), J.Z(J.Get(pl_94, N.pos, ref S[499]), ref S[500])), 15d, 12094207d);
_ = J.M(self, N.endSp, ref S[501]);
} else if ((Math.Floor((J.N(t_101) / 1.5d)) > J.N(J.Get(self, N.did, ref S[503])))) { _ = (J.N(J.Set(self, N.did, ref S[505], J.N(J.Get(self, N.did, ref S[504])) + 1d)) - 1d);
Val f_135 = J.At(live_122, (J.N(J.Get(self, N.did, ref S[506])) % J.Len(live_122)));
_ = J.M(J.Get(G_92, N.fight, ref S[507]), N.shoot, ref S[508], f_135, J.M(J.M(J.Get(f_135, N.pos, ref S[509]), N.clone, ref S[510]), N.setY, ref S[511], (J.Yn(J.Get(f_135, N.pos, ref S[512]), ref S[513]) + 2d)), J.M(v3_27, N.set, ref S[514], J.X(J.Get(pl_94, N.pos, ref S[515]), ref S[516]), (J.Yn(J.Get(pl_94, N.pos, ref S[517]), ref S[518]) + 1d), J.Z(J.Get(pl_94, N.pos, ref S[519]), ref S[520])), 13d, 12094207d);
}

}


return default(Val);
}
public static Val Chief_37_split(Val self, Val G_136) { Val p_137 = default(Val);
p_137 = J.Get(self, N.pos, ref S[521]);
_ = J.Set(self, N.hp0, ref S[523], J.Get(self, N.hp, ref S[522]));
_ = J.Set(self, N.a0, ref S[524], (Lib.Random() * 6.28d));
_ = J.Set(self, N.fakes, ref S[532], J.M(J.A(1d, 2d), N.map, ref S[525], J.F1((_23, k_138) => { Val f_139 = J.New((Val)Shade2_38, J.M(p_137, N.clone, ref S[526]), J.Get(G_136, N.scene, ref S[527]), J.Get(self, N.isle, ref S[528]));
_ = J.Set(f_139, N.k, ref S[529], k_138);
_ = J.M(J.Get(G_136, N.gloomlings, ref S[530]), N.push, ref S[531], f_139);
return f_139;
})));
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[533], J.X(p_137, ref S[534]), (J.Yn(p_137, ref S[535]) + 1.5d), J.Z(p_137, ref S[536])), J.O(L11, 60d, 11045592d, 9d, 0.7d, 0.7d));
_ = M_audio.sfx_20((Val)("slip"), default(Val));
return default(Val);
}
public static Val Chief_37_cover(Val self, Val a_140, Val b_141) { double dx_142 = default(double);
double dz_143 = default(double);
double l_144 = default(double);
dx_142 = (J.Xn(b_141, ref S[537]) - J.Xn(a_140, ref S[538]));
dz_143 = (J.Zn(b_141, ref S[539]) - J.Zn(a_140, ref S[540]));
l_144 = (J.T(out double t33, Lib.Hypot(dx_142, dz_143)) ? t33 : 1d);
bool hid_145(Val c_146, Val top_147) { double u_148 = ((((J.Xn(c_146, ref S[541]) - J.Xn(a_140, ref S[542])) * dx_142) + ((J.Zn(c_146, ref S[543]) - J.Zn(a_140, ref S[544])) * dz_143)) / l_144);
if ((((u_148 < 1.5d) || (u_148 > (l_144 - 0.3d))) || (J.N(top_147) < (J.Yn(b_141, ref S[546]) + 1d)))) { return false;
}
return ((Math.Abs((((J.Xn(c_146, ref S[552]) - J.Xn(a_140, ref S[553])) * dz_143) - ((J.Zn(c_146, ref S[554]) - J.Zn(a_140, ref S[555])) * dx_142))) / l_144) < (J.Gn(c_146, N.r, ref S[556]) + 0.25d));
}
{ Arr t34 = J.It(M_world.colliders_155); for (int it34 = 0; it34 < t34.n; it34++) { Val c_149 = t34.a[it34];
{ if (((!J.T(J.Get(c_149, N.camOnly, ref S[557])) && (J.N((J.NN(out Val t36, J.Get(c_149, N.bottom, ref S[560])) ? t36 : (Val)((-1000000000d)))) < (J.Yn(b_141, ref S[561]) + 1d))) && hid_145(c_149, J.Get(c_149, N.top, ref S[562])))) { return (Val)(true);
}
} } }
{ Arr t37 = J.It(J.Get(J.Get(self, N.G0, ref S[563]), N.platforms, ref S[564])); for (int it37 = 0; it37 < t37.n; it37++) { Val c_150 = t37.a[it37];
{ if ((!J.Eq(J.Get(c_150, N.@base, ref S[565]), default(Val)) && hid_145(c_150, J.Get(c_150, N.top, ref S[566])))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Chief_37_scorch(Val self, Val q_151) { double y_152 = M_world.groundAt_145(J.Xn(q_151, ref S[567]), J.Zn(q_151, ref S[568]), (J.Yn(q_151, ref S[569]) + 2d));
if (((y_152 < (-100000000d)) || J.T(J.Get(self, N.dead, ref S[570])))) { return default(Val);
}
Val m_153 = J.M(self, N.flat, ref S[571], 16742954d, 0.5d);
_ = J.Set(m_153, N.visible, ref S[572], true);
_ = J.M(J.Get(m_153, N.position, ref S[573]), N.set, ref S[574], J.X(q_151, ref S[575]), (y_152 + 0.1d), J.Z(q_151, ref S[576]));
_ = J.M(J.Get(m_153, N.scale, ref S[577]), N.setScalar, ref S[578], 1.5d);
_ = J.M(J.Get(self, N.pools, ref S[579]), N.push, ref S[580], J.O(L17, m_153, 3.6d));
return default(Val);
}
public static Val Chief_37_blown(Val self, Val G_154, Val fx_155, Val fz_156) { if ((J.Eq(J.Get(self, N.sp, ref S[581]), (Val)("cliff")) && (J.N(J.Get(self, N.spT, ref S[583])) < 1.1d))) { _ = J.M(self, N.choke, ref S[584], G_154, "It swallowed the wrong way!");
return default(Val);
}
if (!J.T(J.Get(self, N.sunk, ref S[585]))) { _ = J.M(self, N.damage, ref S[586], 1d, J.Get(self, N.pos, ref S[587]), G_154, 1d);
}
return default(Val);
}
public static Val Chief_37_pound(Val self, Val p_157, Val r_158) { if (((J.Eq(J.Get(self, N.sp, ref S[588]), (Val)("mire")) && J.T(J.Get(self, N.sunk, ref S[589]))) && (Lib.Hypot((J.Xn(p_157, ref S[596]) - J.Xn(J.Get(self, N.pos, ref S[597]), ref S[598])), (J.Zn(p_157, ref S[599]) - J.Zn(J.Get(self, N.pos, ref S[600]), ref S[601]))) < J.N(J.Add(r_158, (Val)(1.6d)))))) { _ = J.Set(self, N.sunk, ref S[603], J.Set(self, N.noStomp, ref S[602], false));
_ = J.Set(J.Get(self, N.obj, ref S[605]), N.visible, ref S[606], true);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.M(self, N.choke, ref S[607], J.Get(self, N.G0, ref S[608]), "Got it!");
}
return default(Val);
}
public static Val Chief_37_update(Val self, Val dt_159, Val G_160) { _ = J.Set(self, N.G0, ref S[609], G_160);
{ double i_163 = (J.Len(J.Get(self, N.pools, ref S[610])) - 1d);
for (; (i_163 >= 0d); i_163--) { { Val q_164 = J.At(J.Get(self, N.pools, ref S[611]), i_163);
Val m_165 = J.Get(q_164, N.m, ref S[612]);
Val pl_166 = J.Get(G_160, N.player, ref S[613]);
_ = J.Set(q_164, N.t, ref S[615], (J.N(J.Get(q_164, N.t, ref S[614])) - J.N(dt_159)));
_ = J.Set(J.Get(m_165, N.material, ref S[618]), N.opacity, ref S[619], (0.5d * Lib.Min(1d, J.N(J.Get(q_164, N.t, ref S[617])))));
if ((Lib.Random() < (J.N(dt_159) * 16d))) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[620], (J.Xn(J.Get(m_165, N.position, ref S[621]), ref S[622]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(m_165, N.position, ref S[623]), ref S[624]) + 0.1d), (J.Zn(J.Get(m_165, N.position, ref S[625]), ref S[626]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L13, 0d, 2.6d, 0d), J.O(L14, 16747066d, 0.5d, 0.5d));
}
if ((((J.T(J.Get(pl_166, N.grounded, ref S[627])) && !J.T(J.Get(G_160, N.peace, ref S[628]))) && (Lib.Hypot((J.Xn(J.Get(pl_166, N.pos, ref S[637]), ref S[638]) - J.Xn(J.Get(m_165, N.position, ref S[639]), ref S[640])), (J.Zn(J.Get(pl_166, N.pos, ref S[641]), ref S[642]) - J.Zn(J.Get(m_165, N.position, ref S[643]), ref S[644]))) < 1.3d)) && (Math.Abs((J.Yn(J.Get(pl_166, N.pos, ref S[649]), ref S[650]) - J.Yn(J.Get(m_165, N.position, ref S[651]), ref S[652]))) < 1d))) { _ = J.M(pl_166, N.hurt, ref S[653], J.Get(m_165, N.position, ref S[654]), G_160);
}
if ((J.N(J.Get(q_164, N.t, ref S[656])) <= 0d)) { _ = J.M(J.Get(G_160, N.scene, ref S[657]), N.remove, ref S[658], m_165);
_ = J.M(J.Get(self, N.pools, ref S[659]), N.splice, ref S[660], i_163, 1d);
}
} } }
if (J.T(J.Get(self, N.dead, ref S[661]))) { if (J.T(J.Get(J.Get(self, N.ring, ref S[662]), N.visible, ref S[663]))) { _ = J.Set(J.Get(self, N.ring, ref S[665]), N.visible, ref S[666], false);
}
return default(Val);
}
_ = J.Set(self, N.throwCd, ref S[668], (J.Gn(self, N.throwCd, ref S[667]) - J.N(dt_159)));
_ = M_entities.Gloomling_79_update(self, dt_159, G_160);
if (J.T(J.Get(self, N.dead, ref S[669]))) { return default(Val);
}
Val p_161 = J.Get(self, N.pos, ref S[670]);
Val pl_162 = J.Get(G_160, N.player, ref S[671]);
if (J.T(J.Get(self, N.boom, ref S[672]))) { _ = J.Set(self, N.boom, ref S[673], false);
_ = J.Set(self, N.ringR, ref S[674], 1.5d);
_ = J.Set(J.Get(self, N.ring, ref S[676]), N.visible, ref S[677], true);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[678]), N.position, ref S[679]), N.set, ref S[680], J.X(p_161, ref S[681]), (J.Yn(p_161, ref S[682]) + 0.25d), J.Z(p_161, ref S[683]));
_ = J.Set(self, N.struck, ref S[684], false);
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = J.M(G_160, N.shake, ref S[685], 0.5d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[686], J.X(p_161, ref S[687]), (J.Yn(p_161, ref S[688]) + 0.2d), J.Z(p_161, ref S[689])), J.O(L18, 30d, 16756832d, 8d, 0.5d, 0.5d, true));
_ = J.M(G_160, N.hintOnce, ref S[690], "chief-ring", "Jump over the ring!", 4d);
}
if (J.T(J.Get(J.Get(self, N.ring, ref S[691]), N.visible, ref S[692]))) { _ = J.Set(self, N.ringR, ref S[694], (J.Gn(self, N.ringR, ref S[693]) + (RING_V_30 * J.N(dt_159))));
double R_167 = J.Gn(self, N.ringR, ref S[695]);
Val q_168 = J.Get(J.Get(self, N.ring, ref S[696]), N.position, ref S[697]);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[698]), N.scale, ref S[699]), N.setScalar, ref S[700], R_167);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[703]), N.material, ref S[704]), N.opacity, ref S[705], (0.85d * (1d - (R_167 / RING_R_31))));
double d_169 = Lib.Hypot((J.Xn(J.Get(pl_162, N.pos, ref S[706]), ref S[707]) - J.Xn(q_168, ref S[708])), (J.Zn(J.Get(pl_162, N.pos, ref S[709]), ref S[710]) - J.Zn(q_168, ref S[711])));
if ((((((!J.T(J.Get(self, N.struck, ref S[712])) && !J.T(J.Get(G_160, N.peace, ref S[713]))) && (Math.Abs((d_169 - R_167)) < 0.7d)) && ((J.Yn(J.Get(pl_162, N.pos, ref S[722]), ref S[723]) - M_world.groundAt_145(J.Xn(J.Get(pl_162, N.pos, ref S[724]), ref S[725]), J.Zn(J.Get(pl_162, N.pos, ref S[726]), ref S[727]), (J.Yn(J.Get(pl_162, N.pos, ref S[728]), ref S[729]) + 1d))) < 0.7d)) && (Math.Abs((J.Yn(J.Get(pl_162, N.pos, ref S[733]), ref S[734]) - J.Yn(q_168, ref S[735]))) < 3d)) && (J.Gn(pl_162, N.iframes, ref S[737]) <= 0d))) { _ = J.Set(self, N.struck, ref S[738], true);
_ = J.M(pl_162, N.hurt, ref S[739], q_168, G_160);
}
if ((R_167 > RING_R_31)) { _ = J.Set(J.Get(self, N.ring, ref S[741]), N.visible, ref S[742], false);
}
}
if ((J.T(J.Get(self, N.awake, ref S[743])) && (Lib.Hypot((J.Xn(J.Get(pl_162, N.pos, ref S[752]), ref S[753]) - J.Xn(J.Get(self, N.home, ref S[754]), ref S[755])), (J.Zn(J.Get(pl_162, N.pos, ref S[756]), ref S[757]) - J.Zn(J.Get(self, N.home, ref S[758]), ref S[759]))) > 46d))) { _ = J.Set(self, N.hp, ref S[761], J.Get(self, N.maxHp, ref S[760]));
_ = J.Set(self, N.round, ref S[762], 0d);
_ = J.Set(self, N.mode, ref S[763], "roam");
_ = J.Set(self, N.awake, ref S[764], false);
_ = J.M(self, N.tidy, ref S[765]);
_ = J.M(J.Get(self, N.pos, ref S[766]), N.copy, ref S[767], J.Get(self, N.home, ref S[768]));
}
return default(Val);
}
public static Val Chief_37_pose(Val self, Val dt_170) { _ = M_entities.Gloomling_79_pose(self, dt_170);
Val t_171 = J.Get(self, N.spT, ref S[769]);
_ = J.Set(J.Get(self, N.obj, ref S[772]), N.visible, ref S[773], !(J.T(J.Get(self, N.sunk, ref S[771])) && (J.N(t_171) > 0.5d)));
if (J.T(J.Get(self, N.sunk, ref S[774]))) { _ = J.Set(J.Tmp(out Val t45, J.Get(J.Get(self, N.obj, ref S[775]), N.position, ref S[776])), N.y, ref S[778], (J.Yn(t45, ref S[777]) - (Lib.Min(1d, (J.N(t_171) / 0.5d)) * 3.4d)));
}
if ((J.Eq(J.Get(self, N.sp, ref S[779]), (Val)("ash")) || J.Eq(J.Get(self, N.sp, ref S[780]), (Val)("cliff")))) { double k_172 = Lib.Min(1d, J.N(t_171));
_ = J.M(J.Get(J.Get(self, N.body, ref S[781]), N.scale, ref S[782]), N.multiplyScalar, ref S[783], ((J.N(t_171) < 1d) ? (1d + (0.35d * k_172)) : 1d));
_ = J.Set(J.Get(J.Get(self, N.crown, ref S[786]), N.position, ref S[787]), N.y, ref S[788], (1.35d + ((J.N(t_171) < 1d) ? (0.3d * k_172) : 0d)));
} else { _ = J.Set(J.Get(J.Get(self, N.crown, ref S[792]), N.position, ref S[793]), N.y, ref S[794], (J.Eq(J.Get(self, N.mode, ref S[791]), (Val)("tell")) ? 1.05d : 1.35d));
}
return default(Val);
}
public static Val Shade2_38_ctor(Val self, Val pos_173, Val scene_174, Val isle_175) { _ = M_entities.Gloomling_79_ctor(self, pos_173, scene_174, isle_175);
_ = J.Set(self, N.hp, ref S[795], 1d);
_ = J.Set(self, N.reward, ref S[796], 0d);
_ = J.Set(self, N.fearless, ref S[801], J.Set(self, N.fake, ref S[800], J.Set(self, N.chief, ref S[799], J.Set(self, N.fireproof, ref S[798], J.Set(self, N.wetHurts, ref S[797], true)))));
_ = J.Set(self, N.girth, ref S[802], 1.5d);
_ = J.Set(self, N.tall, ref S[803], 3.1d);
_ = J.M(J.Get(J.Get(self, N.obj, ref S[804]), N.scale, ref S[805]), N.setScalar, ref S[806], 2.1d);
_ = J.Set(J.Get(self, N.body, ref S[808]), N.material, ref S[809], M_entities.gloomMat_68(J.O(L7, 2759236d, 1576750d, 12618495d)));
Val s_176 = J.New((Val)M_beasts.Sculpt_13);
_ = antlers_36(s_176);
_ = J.M(s_176, N.mesh, ref S[810], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L10, true, Three.DoubleSide))), J.Get(self, N.obj, ref S[811]), J.A(0d, 1.35d, (-0.05d)));
return default(Val);
}
public static Val Shade2_38_blown(Val self, Val G_177) { _ = J.M(self, N.die, ref S[812], G_177, false);
return default(Val);
}
public static Val Shade2_38_update(Val self, Val dt_178, Val G_179) { if (J.T(J.Get(self, N.dead, ref S[813]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[814], dt_178);
Val pl_180 = J.Get(J.Get(G_179, N.player, ref S[815]), N.pos, ref S[816]);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[825]), N.rotation, ref S[826]), N.y, ref S[827], Lib.Atan2((J.Xn(pl_180, ref S[819]) - J.Xn(J.Get(self, N.pos, ref S[820]), ref S[821])), (J.Zn(pl_180, ref S[822]) - J.Zn(J.Get(self, N.pos, ref S[823]), ref S[824]))));
_ = J.M(self, N.pose, ref S[828], dt_178);
return default(Val);
}
public static Val Thief_39_ctor(Val self, Val G_181, Val perches_182) { Val g_183 = default(Val);
Val grey_185 = default(Val);
_ = J.Set(self, N.G, ref S[829], G_181);
_ = J.Set(self, N.perches, ref S[830], perches_182);
_ = J.Set(self, N.at, ref S[831], 0d);
_ = J.Set(self, N.pos, ref S[833], J.M(J.At(perches_182, 0d), N.clone, ref S[832]));
_ = J.Set(self, N.from, ref S[836], J.M(J.Get(self, N.pos, ref S[834]), N.clone, ref S[835]));
_ = J.Set(self, N.to, ref S[839], J.M(J.Get(self, N.pos, ref S[837]), N.clone, ref S[838]));
_ = J.Set(self, N.state, ref S[840], "perch");
_ = J.Set(self, N.t, ref S[841], 0d);
_ = J.Set(self, N.seen, ref S[842], false);
g_183 = (Val)new Three.Group();
Val white_184 = (Val)new Three.MeshLambertMaterial(J.O(L9, 15922422d));
grey_185 = (Val)new Three.MeshLambertMaterial(J.O(L9, 9082530d));
Val beak_186 = (Val)new Three.MeshLambertMaterial(J.O(L9, 15773744d));
Val body_187 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.5d, 10d, 8d), white_184);
_ = J.M(J.Get(body_187, N.scale, ref S[843]), N.set, ref S[844], 0.8d, 0.75d, 1.3d);
_ = J.Set(J.Get(body_187, N.position, ref S[846]), N.y, ref S[847], 0.55d);
_ = J.M(g_183, N.add, ref S[848], body_187);
Val head_188 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.3d, 10d, 8d), white_184);
_ = J.M(J.Get(head_188, N.position, ref S[849]), N.set, ref S[850], 0d, 0.95d, 0.5d);
_ = J.M(g_183, N.add, ref S[851], head_188);
Val b_189 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.09d, 0.42d, 6d), beak_186);
_ = J.Set(J.Get(b_189, N.rotation, ref S[853]), N.x, ref S[854], (Math.PI / 2d));
_ = J.M(J.Get(b_189, N.position, ref S[855]), N.set, ref S[856], 0d, 0.9d, 0.86d);
_ = J.M(g_183, N.add, ref S[857], b_189);
{ Arr t52 = (kept214 ??= J.It(J.A((-1d), 1d))); for (int it52 = 0; it52 < t52.n; it52++) { Val sx_192 = t52.a[it52];
{ Val e_193 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.06d, 6d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L9, 1052688d)));
_ = J.M(J.Get(e_193, N.position, ref S[858]), N.set, ref S[859], (J.N(sx_192) * 0.17d), 1.02d, 0.68d);
_ = J.M(g_183, N.add, ref S[860], e_193);
} } }
Val cap_190 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.31d, 10d, 6d, 0d, 6.283d, 0d, 1.2d), (Val)new Three.MeshLambertMaterial(J.O(L9, 2763316d)));
_ = J.M(J.Get(cap_190, N.position, ref S[861]), N.set, ref S[862], 0d, 0.98d, 0.48d);
_ = J.Set(J.Get(cap_190, N.rotation, ref S[864]), N.x, ref S[865], (-0.4d));
_ = J.M(g_183, N.add, ref S[866], cap_190);
_ = J.Set(self, N.wings, ref S[873], J.M(J.A((-1d), 1d), N.map, ref S[867], J.F1((_35, sx_194) => { Val w_195 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.3d, 0.06d, 0.5d), grey_185);
_ = J.M(J.Get(w_195, N.geometry, ref S[868]), N.translate, ref S[869], (J.N(sx_194) * 0.65d), 0d, 0d);
_ = J.M(J.Get(w_195, N.position, ref S[870]), N.set, ref S[871], (J.N(sx_194) * 0.3d), 0.7d, 0d);
_ = J.M(g_183, N.add, ref S[872], w_195);
return w_195;
})));
Val loot_191 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.22d), (Val)new Three.MeshBasicMaterial(J.O(L9, 16765530d)));
_ = J.M(J.Get(loot_191, N.position, ref S[874]), N.set, ref S[875], 0d, 0.78d, 1.05d);
_ = J.M(g_183, N.add, ref S[876], loot_191);
_ = J.Set(self, N.loot, ref S[877], loot_191);
_ = J.M(J.Get(g_183, N.scale, ref S[878]), N.setScalar, ref S[879], 1.3d);
_ = J.M(J.Get(g_183, N.position, ref S[880]), N.copy, ref S[881], J.Get(self, N.pos, ref S[882]));
_ = J.M(J.Get(G_181, N.scene, ref S[883]), N.add, ref S[884], g_183);
_ = M_levels.placeNew_13(g_183);
_ = J.Set(J.Get(g_183, N.userData, ref S[886]), N.level, ref S[887], "tide");
_ = J.Set(self, N.o, ref S[888], g_183);
return default(Val);
}
public static Val Thief_39_hop(Val self) { Val pl_196 = J.Get(J.Get(J.Get(self, N.G, ref S[889]), N.player, ref S[890]), N.pos, ref S[891]);
double best_197 = (-1d);
double bd_198 = (-1d);
{ double k_199 = 1d;
for (; (k_199 <= 3d); k_199++) { { double i_200 = (J.N(J.Add(J.Get(self, N.at, ref S[892]), (Val)(k_199))) % J.Len(J.Get(self, N.perches, ref S[893])));
Val q_201 = J.At(J.Get(self, N.perches, ref S[894]), i_200);
double d_202 = Lib.Hypot((J.Xn(q_201, ref S[895]) - J.Xn(pl_196, ref S[896])), (J.Zn(q_201, ref S[897]) - J.Zn(pl_196, ref S[898])));
if ((d_202 > bd_198)) { _ = (bd_198 = d_202);
_ = (best_197 = i_200);
}
} } }
_ = J.Set(self, N.at, ref S[899], best_197);
_ = J.M(J.Get(self, N.from, ref S[900]), N.copy, ref S[901], J.Get(self, N.pos, ref S[902]));
_ = J.M(J.Get(self, N.to, ref S[903]), N.copy, ref S[904], J.At(J.Get(self, N.perches, ref S[905]), best_197));
_ = J.Set(self, N.state, ref S[906], "fly");
_ = J.Set(self, N.t, ref S[907], 0d);
_ = J.Set(self, N.dur, ref S[911], Lib.Max(1.2d, (J.N(J.M(J.Get(self, N.from, ref S[908]), N.distanceTo, ref S[909], J.Get(self, N.to, ref S[910]))) / 10d)));
_ = M_audio.sfx_20((Val)("gust"), 0.5d);
return default(Val);
}
public static Val Thief_39_gust(Val self, Val pl_203, Val f_204) { if ((J.Eq(J.Get(self, N.state, ref S[912]), (Val)("dazed")) || J.Eq(J.Get(self, N.state, ref S[913]), (Val)("caught")))) { return (Val)(false);
}
double dx_205 = (J.Xn(J.Get(self, N.pos, ref S[914]), ref S[915]) - J.Xn(J.Get(pl_203, N.pos, ref S[916]), ref S[917]));
double dz_206 = (J.Zn(J.Get(self, N.pos, ref S[918]), ref S[919]) - J.Zn(J.Get(pl_203, N.pos, ref S[920]), ref S[921]));
double d_207 = Lib.Hypot(dx_205, dz_206);
if ((((d_207 > 14d) || (Math.Abs((J.Yn(J.Get(self, N.pos, ref S[926]), ref S[927]) - J.Yn(J.Get(pl_203, N.pos, ref S[928]), ref S[929]))) > 8d)) || ((((dx_205 * J.Xn(f_204, ref S[932])) + (dz_206 * J.Zn(f_204, ref S[933]))) / d_207) < 0.6d))) { return (Val)(false);
}
_ = J.Set(self, N.state, ref S[934], "fall");
_ = J.Set(self, N.t, ref S[935], 0d);
_ = J.M(J.Get(self, N.from, ref S[936]), N.copy, ref S[937], J.Get(self, N.pos, ref S[938]));
_ = J.M(J.M(J.Get(self, N.to, ref S[939]), N.copy, ref S[940], J.Get(self, N.pos, ref S[941])), N.addScaledVector, ref S[942], f_204, 2.5d);
_ = J.Set(J.Get(self, N.to, ref S[952]), N.y, ref S[953], J.M(J.Get(self, N.G, ref S[944]), N.groundAt, ref S[945], J.X(J.Get(self, N.to, ref S[946]), ref S[947]), J.Z(J.Get(self, N.to, ref S[948]), ref S[949]), (J.Yn(J.Get(self, N.pos, ref S[950]), ref S[951]) + 1d)));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
return (Val)(true);
}
public static Val Thief_39_update(Val self, Val dt_208) { Val G_209 = J.Get(self, N.G, ref S[954]);
Val pl_210 = J.Get(J.Get(G_209, N.player, ref S[955]), N.pos, ref S[956]);
Val o_211 = J.Get(self, N.o, ref S[957]);
_ = J.Set(self, N.t, ref S[959], J.Add(J.Get(self, N.t, ref S[958]), dt_208));
double d_212 = Lib.Hypot((J.Xn(pl_210, ref S[960]) - J.Xn(J.Get(self, N.pos, ref S[961]), ref S[962])), (J.Zn(pl_210, ref S[963]) - J.Zn(J.Get(self, N.pos, ref S[964]), ref S[965])));
if ((!J.T(J.Get(self, N.seen, ref S[966])) && (d_212 < 18d))) { _ = J.Set(self, N.seen, ref S[967], true);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(J.Get(G_209, N.ui, ref S[968]), N.banner, ref S[969], "a thief!", "Nab the gull", "Whatever that is, it isn't his");
}
if (J.Eq(J.Get(self, N.state, ref S[970]), (Val)("perch"))) { if (((d_212 < 8.5d) && J.T(J.Get(self, N.seen, ref S[971])))) { _ = J.M(self, N.hop, ref S[972]);
}
_ = J.M(J.Get(self, N.wings, ref S[973]), N.forEach, ref S[974], J.F2((_39, w_213, j_214) => (Val)(J.Set(J.Get(w_213, N.rotation, ref S[976]), N.z, ref S[977], ((J.T(j_214) ? (-1d) : 1d) * 0.1d)))));
} else if (J.Eq(J.Get(self, N.state, ref S[978]), (Val)("fly"))) { double u_215 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[979])) / J.Gn(self, N.dur, ref S[980])));
_ = J.M(J.Get(self, N.pos, ref S[981]), N.lerpVectors, ref S[982], J.Get(self, N.from, ref S[983]), J.Get(self, N.to, ref S[984]), u_215);
_ = J.Set(J.Tmp(out Val t57, J.Get(self, N.pos, ref S[985])), N.y, ref S[987], (J.Yn(t57, ref S[986]) + (Lib.Sin((u_215 * Math.PI)) * 5d)));
_ = J.Set(J.Get(o_211, N.rotation, ref S[997]), N.y, ref S[998], Lib.Atan2((J.Xn(J.Get(self, N.to, ref S[989]), ref S[990]) - J.Xn(J.Get(self, N.from, ref S[991]), ref S[992])), (J.Zn(J.Get(self, N.to, ref S[993]), ref S[994]) - J.Zn(J.Get(self, N.from, ref S[995]), ref S[996]))));
_ = J.M(J.Get(self, N.wings, ref S[999]), N.forEach, ref S[1000], J.F2((_40, w_216, j_217) => (Val)(J.Set(J.Get(w_216, N.rotation, ref S[1003]), N.z, ref S[1004], (((J.T(j_217) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[1002])) * 14d))) * 0.7d)))));
if ((u_215 >= 1d)) { _ = J.Set(self, N.state, ref S[1005], "perch");
_ = J.Set(self, N.t, ref S[1006], 0d);
}
} else if (J.Eq(J.Get(self, N.state, ref S[1007]), (Val)("fall"))) { double u_218 = Lib.Min(1d, (J.N(J.Get(self, N.t, ref S[1008])) / 0.6d));
_ = J.M(J.Get(self, N.pos, ref S[1009]), N.lerpVectors, ref S[1010], J.Get(self, N.from, ref S[1011]), J.Get(self, N.to, ref S[1012]), u_218);
_ = J.Set(J.Get(o_211, N.rotation, ref S[1014]), N.z, ref S[1015], (u_218 * 1.4d));
if ((u_218 >= 1d)) { _ = J.Set(self, N.state, ref S[1016], "dazed");
_ = J.Set(self, N.t, ref S[1017], 0d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[1018]), J.O(L11, 16d, 16777215d, 3d, 0.6d, 0.3d));
}
} else if (J.Eq(J.Get(self, N.state, ref S[1019]), (Val)("dazed"))) { _ = J.Set(J.Get(o_211, N.rotation, ref S[1021]), N.z, ref S[1022], 1.4d);
if ((Lib.Random() < (J.N(dt_208) * 6d))) { _ = M_fx.burst_22((J.T(J.Get(self, N.v, ref S[1023])) ? J.M(J.M(J.Get(self, N.v, ref S[1024]), N.copy, ref S[1025], J.Get(self, N.pos, ref S[1026])), N.setY, ref S[1027], (J.Yn(J.Get(self, N.pos, ref S[1028]), ref S[1029]) + 1.4d)) : J.Set(self, N.v, ref S[1032], J.M(J.Get(self, N.pos, ref S[1030]), N.clone, ref S[1031]))), J.O(L11, 1d, 16773280d, 1d, 0.5d, 0.25d));
}
if (((d_212 < 1.8d) && (Math.Abs((J.Yn(pl_210, ref S[1036]) - J.Yn(J.Get(self, N.pos, ref S[1037]), ref S[1038]))) < 2d))) { _ = J.Set(self, N.state, ref S[1039], "caught");
_ = J.Set(self, N.t, ref S[1040], 0d);
_ = J.Set(J.Get(self, N.loot, ref S[1042]), N.visible, ref S[1043], false);
return (Val)("caught");
}
if ((J.N(J.Get(self, N.t, ref S[1045])) > 4.5d)) { _ = J.Set(J.Get(o_211, N.rotation, ref S[1047]), N.z, ref S[1048], 0d);
_ = J.M(self, N.hop, ref S[1049]);
}
} else if (J.Eq(J.Get(self, N.state, ref S[1050]), (Val)("caught"))) { _ = J.Set(J.Tmp(out Val t64, J.Get(self, N.pos, ref S[1051])), N.y, ref S[1053], (J.Yn(t64, ref S[1052]) + (J.N(dt_208) * 6d)));
_ = J.M(J.Get(self, N.wings, ref S[1054]), N.forEach, ref S[1055], J.F2((_41, w_219, j_220) => (Val)(J.Set(J.Get(w_219, N.rotation, ref S[1058]), N.z, ref S[1059], (((J.T(j_220) ? (-1d) : 1d) * Lib.Sin((J.N(J.Get(self, N.t, ref S[1057])) * 16d))) * 0.7d)))));
_ = J.Set(J.Get(o_211, N.rotation, ref S[1061]), N.z, ref S[1062], 0d);
if ((J.N(J.Get(self, N.t, ref S[1064])) > 3d)) { _ = J.Set(o_211, N.visible, ref S[1065], false);
_ = J.Set(self, N.state, ref S[1066], "gone");
}
}




_ = J.M(J.Get(o_211, N.position, ref S[1067]), N.copy, ref S[1068], J.Get(self, N.pos, ref S[1069]));
return Val.Null;
}
public static Val Missions_40_ctor(Val self, Val G_221) { _ = J.Set(self, N.G, ref S[1070], G_221);
Val st_222 = J.Get(G_221, N.state, ref S[1071]);
_ = J.Set(st_222, N.missions, ref S[1073], (J.T(out Val t67, J.Get(st_222, N.missions, ref S[1072])) ? t67 : (Val)J.O0()));
Val M_223 = J.Get(st_222, N.missions, ref S[1074]);
_ = J.Set(M_223, N.seen, ref S[1076], (J.T(out Val t68, J.Get(M_223, N.seen, ref S[1075])) ? t68 : (Val)J.O0()));
_ = J.Set(self, N.extras, ref S[1077], (Val)J.O0());
_ = J.Set(self, N.chiefs, ref S[1078], (Val)J.O0());
_ = J.Set(self, N.chiefAt, ref S[1079], (Val)J.O0());
_ = J.Set(self, N.shards, ref S[1080], (Val)J.O0());
{ Arr t69 = J.It(ISLES_26); for (int it69 = 0; it69 < t69.n; it69++) { Val id_224 = t69.a[it69];
{ Val isl_225 = default(Val);
Val R_226 = default(Val);
Val r_227 = default(Val);
isl_225 = J.M(M_world.ISLANDS_128, N.find, ref S[1081], J.F1((_43, i_231) => (Val)(J.Eq(J.Get(i_231, N.id, ref S[1082]), id_224))));
R_226 = J.Get(isl_225, N.R, ref S[1083]);
r_227 = M_world.rng_19((9000d + (J.N(J.Get(isl_225, N.seed, ref S[1084])) * 31d)));
Val m_228 = J.GetK(MISSIONS_25, id_224);
bool ok_229(Val p_232) => ((((!J.T((J.NN(out Val t70, J.Get(G_221, N.dune, ref S[1085])) ? J.M(t70, N.pitAt, ref S[1086], J.X(p_232, ref S[1087]), J.Z(p_232, ref S[1088])) : default(Val))) && !J.T(J.M(J.Get(G_221, N.platforms, ref S[1089]), N.some, ref S[1090], J.F1((_45, q_233) => (J.T(out Val t71, J.Get(q_233, N.solid, ref S[1091])) ? (Val)((Lib.Hypot((J.Xn(p_232, ref S[1097]) - J.Xn(q_233, ref S[1098])), (J.Zn(p_232, ref S[1099]) - J.Zn(q_233, ref S[1100]))) < (J.Gn(q_233, N.r, ref S[1101]) + 1.2d))) : t71))))) && (!J.T(J.Get(G_221, N.cinder, ref S[1102])) || !J.T(J.Len(J.M(J.Get(G_221, N.cinder, ref S[1103]), N.cellsNear, ref S[1104], J.X(p_232, ref S[1105]), J.Z(p_232, ref S[1106]), 2.6d))))) && (!J.Eq(id_224, (Val)("tide")) || (J.Yn(p_232, ref S[1110]) > J.N(J.Add(J.Add(J.Get(isl_225, N.cy, ref S[1111]), J.Get(M_world.TSEA_71, N.high, ref S[1112])), (Val)(0.6d)))))) && !J.T((J.NN(out Val t72, J.Get(isl_225, N.wet, ref S[1113])) ? J.CS(t72, isl_225, ((J.Xn(p_232, ref S[1114]) - J.Gn(isl_225, N.cx, ref S[1115])) / J.N((J.T(out Val t73, J.Get(isl_225, N.S, ref S[1116])) ? t73 : (Val)(1d)))), ((J.Zn(p_232, ref S[1117]) - J.N(J.Get(isl_225, N.cz, ref S[1118]))) / J.N((J.T(out Val t74, J.Get(isl_225, N.S, ref S[1119])) ? t74 : (Val)(1d))))) : default(Val))));
Val spot_230(double minR_234, double maxR_235, double up_236) { { double k_237 = 0d;
for (; (k_237 < 90d); k_237++) { { double a_238 = (J.N(J.C(r_227)) * 6.283d);
double d_239 = (J.N(R_226) * (minR_234 + (J.N(J.C(r_227)) * (maxR_235 - minR_234))));
Val p_240 = M_world.P_148(id_224, (Lib.Cos(a_238) * d_239), (Lib.Sin(a_238) * d_239), up_236);
Val q_241 = M_world.surfaceAt_138(J.X(p_240, ref S[1120]), J.Z(p_240, ref S[1121]));
if ((((J.T(q_241) && J.Eq(J.Get(q_241, N.id, ref S[1122]), id_224)) && (Math.Abs(((J.Yn(q_241, ref S[1125]) + up_236) - J.Yn(p_240, ref S[1126]))) < 0.2d)) && ok_229(q_241))) { return p_240;
}
} } }
return M_world.P_148(id_224, 0d, 0d, up_236);
}
{ double i_242 = 0d;
for (; (i_242 < 8d); i_242++) { { _ = spot_230(0.2d, 0.82d, ((i_242 < 3d) ? 2.5d : 1d));
} } }
{ double i_243 = 0d;
for (; (i_243 < 3d); i_243++) { { _ = spot_230(0.25d, 0.75d, 0d);
} } }
_ = J.SetK(J.Get(self, N.chiefAt, ref S[1128]), id_224, spot_230(0.3d, 0.6d, 0d));
if (J.Eq(id_224, (Val)("main"))) { _ = J.Set(J.Get(self, N.chiefAt, ref S[1130]), N.main, ref S[1131], M_world.P_148((Val)("main"), 42.5d, (-11.25d), 0d));
}
{ Arr t77 = J.It(J.M(self, N.kinds, ref S[1132], id_224)); for (int it77 = 0; it77 < t77.n; it77++) { Val k_244 = t77.a[it77];
{ _ = J.SetK(J.Get(self, N.shards, ref S[1134]), string.Concat(J.S(id_224), "-", J.S(k_244)), J.O(L19, string.Concat(J.S(id_224), "-", J.S(k_244)), id_224, k_244, J.GetK(m_228, k_244)));
} } }
if (J.T(J.Get(m_228, N.thief, ref S[1135]))) { { double i_245 = 0d;
for (; (i_245 < 12d); i_245++) { { _ = J.C(r_227);
} } }
}
if (J.T(J.Get(m_228, N.thief, ref S[1136]))) { _ = J.Set(self, N.perches, ref S[1146], J.M(Lib.Array_from(J.O(L20, 9d), J.F2((_47, __246, i_247) => spot_230((0.3d + ((J.N(i_247) % 3d) * 0.17d)), (0.4d + ((J.N(i_247) % 3d) * 0.17d)), 0.05d))), N.sort, ref S[1137], J.F2((_48, a_248, b_249) => (Val)((Lib.Atan2((J.Zn(a_248, ref S[1138]) - J.N(J.Get(isl_225, N.cz, ref S[1139]))), (J.Xn(a_248, ref S[1140]) - J.Gn(isl_225, N.cx, ref S[1141]))) - Lib.Atan2((J.Zn(b_249, ref S[1142]) - J.N(J.Get(isl_225, N.cz, ref S[1143]))), (J.Xn(b_249, ref S[1144]) - J.Gn(isl_225, N.cx, ref S[1145]))))))));
}
} } }
_ = J.Set(self, N.gate, ref S[1147], J.Len(M_road.PIECES_20));
_ = J.Set(self, N.v, ref S[1148], (Val)new Three.Vector3());
return default(Val);
}
public static Val Missions_40_extra(Val self, Val id_250, Val k_251, Val name_252, Val p49_3) { Val open_253 = J.Def(p49_3) ? p49_3 : J.F0((_50) => (Val)(true));
Val q_254 = J.SetK(J.Get(self, N.shards, ref S[1150]), string.Concat(J.S(id_250), "-", J.S(k_251)), J.O(L19, string.Concat(J.S(id_250), "-", J.S(k_251)), id_250, k_251, name_252));
_ = J.M(J.SetK(J.Get(self, N.extras, ref S[1153]), id_250, (J.T(out Val t81, J.GetK(J.Get(self, N.extras, ref S[1152]), id_250)) ? t81 : J.A())), N.push, ref S[1154], J.O(L21, k_251, name_252, open_253));
return q_254;
}
public static Val Missions_40_kinds(Val self, Val id_255) { return (J.T(J.Get(J.GetK(MISSIONS_25, id_255), N.thief, ref S[1155])) ? J.A("chief", "thief") : J.A("chief"));
}
public static Val Missions_40_gust(Val self, Val pl_256, Val f_257) { if (((J.T(J.Get(self, N.thief, ref S[1156])) && J.Eq(J.Get(J.Get(self, N.G, ref S[1157]), N.level, ref S[1158]), (Val)("tide"))) && J.T(J.M(self, N.open, ref S[1159], "tide")))) { _ = J.M(J.Get(self, N.thief, ref S[1160]), N.gust, ref S[1161], pl_256, f_257);
}
return default(Val);
}
public static Val Missions_40_found(Val self) { return (Val)(M_road.foundOf_24(J.Get(J.Get(self, N.G, ref S[1162]), N.state, ref S[1163])));
}
public static Val Missions_40_count(Val self) { return (Val)(M_road.piecesOf_23(J.Get(J.Get(self, N.G, ref S[1164]), N.state, ref S[1165])));
}
public static Val Missions_40_total(Val self) { return (Val)(J.Len(M_road.PIECES_20));
}
public static Val Missions_40_open(Val self, Val id_258) { return (Val)((!!J.T(J.GetK(J.Get(J.Get(self, N.G, ref S[1166]), N.state, ref S[1167]), J.Get(J.GetK(MISSIONS_25, id_258), N.flag, ref S[1168]))) && !J.T((J.NN(out Val t84, J.Get(J.Get(self, N.G, ref S[1169]), N.showpiece, ref S[1170])) && J.NN(out Val t83, J.GetK(t84, id_258)) ? J.Get(t83, N.busy, ref S[1171]) : default(Val)))));
}
public static Val Missions_40_done(Val self, Val id_259, Val k_260) { return (Val)(!!J.T(J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[1172]), N.state, ref S[1173]), N.solved, ref S[1174]), string.Concat("m-", J.S(id_259), "-", J.S(k_260)))));
}
public static Val Missions_40_win(Val self, Val id_261, Val k_262, Val at_263) { Val G_264 = J.Get(self, N.G, ref S[1175]);
string key_265 = string.Concat(J.S(id_261), "-", J.S(k_262));
Val q_266 = J.GetK(J.Get(self, N.shards, ref S[1176]), key_265);
if (J.T(J.GetK(J.Get(J.Get(G_264, N.state, ref S[1177]), N.solved, ref S[1178]), ("m-" + key_265)))) { return default(Val);
}
_ = J.SetK(J.Get(J.Get(G_264, N.state, ref S[1181]), N.solved, ref S[1182]), ("m-" + key_265), 1d);
double n_267 = (J.Eq(k_262, (Val)("chief")) ? 60d : 30d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.v, ref S[1183]), N.copy, ref S[1184], at_263), N.setY, ref S[1185], (J.Yn(at_263, ref S[1186]) + 1.2d)), J.O(L12, 50d, 16767370d, 6d, 1d, 0.45d, 3d));
_ = J.M(G_264, N.addMotes, ref S[1187], n_267);
_ = J.M(J.Get(G_264, N.ui, ref S[1188]), N.hint, ref S[1189], string.Concat(J.S(J.Get(q_266, N.name, ref S[1190])), " &nbsp;&middot;&nbsp; done &nbsp;&middot;&nbsp; ", J.S(n_267), " motes"), 5d);
if (J.NN(out Val t86, J.Get(G_264, N.cheer, ref S[1191]))) { _ = J.M(t86, N.won, ref S[1192], id_261, at_263); }
_ = J.M(G_264, N.save, ref S[1193]);
return default(Val);
}
public static Val Missions_40_rows(Val self, Val id_268) { Val ex_269 = J.M(J.M((J.T(out Val t87, J.GetK(J.Get(self, N.extras, ref S[1194]), id_268)) ? t87 : J.A()), N.filter, ref S[1195], J.F1((_60, e_270) => J.M(e_270, N.open, ref S[1196]))), N.map, ref S[1197], J.F1((_61, e_271) => J.O(L22, J.Get(e_271, N.k, ref S[1198]), J.Get(e_271, N.name, ref S[1199]), (J.T(J.M(self, N.done, ref S[1200], id_268, J.Get(e_271, N.k, ref S[1201]))) ? 1d : 0d), 1d)));
if ((!J.T(J.GetK(MISSIONS_25, id_268)) || !J.T(J.M(self, N.open, ref S[1202], id_268)))) { return ex_269;
}
return J.M(J.M(J.M(self, N.kinds, ref S[1203], id_268), N.map, ref S[1204], J.F1((_62, k_272) => J.O(L22, k_272, J.GetK(J.GetK(MISSIONS_25, id_268), k_272), (J.T(J.M(self, N.done, ref S[1205], id_268, k_272)) ? 1d : 0d), 1d))), N.concat, ref S[1206], ex_269);
}
public static Val Missions_40_get_active(Val self) { Val c_273 = J.GetK(J.Get(self, N.chiefs, ref S[1207]), J.Get(J.Get(self, N.G, ref S[1208]), N.level, ref S[1209]));
return (((J.T(c_273) && !J.T(J.Get(c_273, N.dead, ref S[1210]))) && J.T(J.Get(c_273, N.awake, ref S[1211]))) ? c_273 : Val.Null);
}
public static Val Missions_40_pound(Val self, Val p_274, Val r_275) { if (J.NN(out Val t88, J.Get(self, N.active, ref S[1212]))) { _ = J.M(t88, N.pound, ref S[1213], p_274, r_275); }
return default(Val);
}
public static Val Missions_40_update(Val self, Val dt_276) { Val id_278 = default(Val);
Val G_277 = J.Get(self, N.G, ref S[1214]);
id_278 = J.Get(G_277, N.level, ref S[1215]);
Val st_279 = J.Get(G_277, N.state, ref S[1216]);
if ((!J.T(J.GetK(MISSIONS_25, id_278)) || !J.T(J.M(self, N.open, ref S[1217], id_278)))) { return default(Val);
}
Val pl_280 = J.Get(J.Get(G_277, N.player, ref S[1218]), N.pos, ref S[1219]);
if (((!J.T(J.M(self, N.done, ref S[1220], id_278, "chief")) && !J.T(J.GetK(J.Get(self, N.chiefs, ref S[1221]), id_278))) && !J.T(J.Get(G_277, N.cut, ref S[1222])))) { Val c_283 = default(Val);
Val name_282 = J.M(J.Get(J.GetK(MISSIONS_25, id_278), N.chief, ref S[1223]), N.replace, ref S[1224], Lib.Regex(" (by|in|keeps).*", ""), "");
c_283 = J.SetK(J.Get(self, N.chiefs, ref S[1230]), id_278, (J.Eq(id_278, (Val)("main")) ? J.New((Val)M_furnace.Furnace_22, J.GetK(J.Get(self, N.chiefAt, ref S[1226]), id_278), J.Get(G_277, N.scene, ref S[1227]), id_278, name_282) : J.New((Val)Chief_37, J.GetK(J.Get(self, N.chiefAt, ref S[1228]), id_278), J.Get(G_277, N.scene, ref S[1229]), id_278, name_282)));
_ = J.Set(c_283, N.awake, ref S[1231], false);
_ = J.M(J.Get(G_277, N.gloomlings, ref S[1232]), N.push, ref S[1233], c_283);
_ = J.Set(c_283, N.onDie, ref S[1236], J.F0((_66) => J.M(self, N.win, ref S[1234], id_278, "chief", J.Get(c_283, N.pos, ref S[1235]))));
}
if ((((J.Eq(id_278, (Val)("main")) && J.T(J.M(self, N.done, ref S[1237], id_278, "chief"))) && !J.T(J.GetK(J.Get(self, N.chiefs, ref S[1238]), id_278))) && !J.T(J.Get(G_277, N.cut, ref S[1239])))) { Val q_284 = J.SetK(J.Get(self, N.chiefs, ref S[1243]), id_278, J.New((Val)M_furnace.Furnace_22, J.GetK(J.Get(self, N.chiefAt, ref S[1241]), id_278), J.Get(G_277, N.scene, ref S[1242]), id_278, "The Furnace"));
_ = J.M(q_284, N.settle, ref S[1244]);
_ = J.M(J.Get(G_277, N.gloomlings, ref S[1245]), N.push, ref S[1246], q_284);
}
Val c_281 = J.GetK(J.Get(self, N.chiefs, ref S[1247]), id_278);
if (((((J.T(c_281) && !J.T(J.Get(c_281, N.dead, ref S[1248]))) && !J.T(J.Get(c_281, N.awake, ref S[1249]))) && !J.T(J.Get(G_277, N.celeb, ref S[1250]))) && (Lib.Hypot((J.Xn(pl_280, ref S[1257]) - J.Xn(J.Get(c_281, N.pos, ref S[1258]), ref S[1259])), (J.Zn(pl_280, ref S[1260]) - J.Zn(J.Get(c_281, N.pos, ref S[1261]), ref S[1262]))) < 14d))) { _ = J.Set(c_281, N.awake, ref S[1263], true);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
if (J.Eq(id_278, (Val)("main"))) { _ = J.M(J.Get(G_277, N.ui, ref S[1264]), N.call, ref S[1265], "Ember", "Uh... that furnace just stood up.");
} else { _ = J.M(J.Get(G_277, N.ui, ref S[1266]), N.banner, ref S[1267], "it won't let go of this place", J.Get(c_281, N.name, ref S[1268]), J.Get(c_281, N.sub, ref S[1269]));
}
}
if ((J.T(c_281) && !J.T(J.Get(c_281, N.awake, ref S[1270])))) { _ = J.Set(c_281, N.stun, ref S[1271], 1d);
}
if (((J.T(c_281) && J.T(J.Get(c_281, N.dead, ref S[1272]))) && !J.T(J.M(self, N.done, ref S[1273], id_278, "chief")))) { _ = J.M(self, N.win, ref S[1274], id_278, "chief", J.Get(c_281, N.pos, ref S[1275]));
}
if ((J.T(J.Get(J.GetK(MISSIONS_25, id_278), N.thief, ref S[1276])) && !J.T(J.M(self, N.done, ref S[1277], id_278, "thief")))) { if (!J.T(J.Get(self, N.thief, ref S[1278]))) { _ = J.Set(self, N.thief, ref S[1280], J.New((Val)Thief_39, G_277, J.Get(self, N.perches, ref S[1279])));
}
if (J.Eq(J.M(J.Get(self, N.thief, ref S[1281]), N.update, ref S[1282], dt_276), (Val)("caught"))) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(self, N.win, ref S[1283], id_278, "thief", J.Get(J.Get(self, N.thief, ref S[1284]), N.pos, ref S[1285]));
}
}
return default(Val);
}
public static Val antlers_36(Val s_41) => J.M(s_41, N.pair, ref S[1286], J.F1((_68, e_42) => { _ = J.M(s_41, N.add, ref S[1287], M_beasts.tube_10(J.A(J.A((J.N(e_42) * 0.2d), 0d, 0d), J.A((J.N(e_42) * 0.55d), 0.45d, 0d), J.A((J.N(e_42) * 0.5d), 0.95d, 0d), J.A((J.N(e_42) * 0.85d), 1.3d, 0.1d)), J.A(0.12d, 0.09d, 0.07d, 0.02d), 10d, 24d, default(Val)), 9075354d);
_ = J.M(s_41, N.add, ref S[1288], M_beasts.tube_10(J.A(J.A((J.N(e_42) * 0.54d), 0.6d, 0d), J.A((J.N(e_42) * 0.95d), 0.75d, 0.05d), J.A((J.N(e_42) * 1.05d), 1.05d, 0.1d)), J.A(0.07d, 0.05d, 0.015d), 8d, 14d, default(Val)), 9075354d);
return default(Val);
}));
}
}
