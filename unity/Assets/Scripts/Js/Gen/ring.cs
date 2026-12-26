// Written by unity/tools/translate from src/ring.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_ring {
static readonly Site[] S = new Site[1327];
static readonly Lit L0 = new Lit(N.R, N.T, N.H);
static readonly Lit L1 = new Lit(N.color, N.flatShading);
static readonly Lit L2 = new Lit(N.turn);
static readonly Lit L3 = new Lit(N.eye);
static readonly Lit L4 = new Lit(N.eye, N.wall, N.h);
static readonly Lit L5 = new Lit(N.eye, N.h);
static readonly Lit L6 = new Lit(N.sunk);
static readonly Lit L7 = new Lit(N.tag);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L9 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L10 = new Lit(N.color);
static readonly Lit L11 = new Lit(N.i, N.big, N.D, N.H, N.@base, N.yaw, N.g, N.lift, N.film, N.runeM, N.glow, N.turn, N.sunk, N.sinkable, N.twin, N.col, N.tag, N.c, N.n, N.rv, N.cols, N.turnT, N.from, N.to, N.raiseT);
static readonly Lit L12 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L14 = new Lit(N.c, N.r, N.top, N.@base, N.g);
static readonly Lit L15 = new Lit(N.i, N.pos, N.how, N.lamp);
static readonly Lit L16 = new Lit(N.color, N.side);
static readonly Lit L17 = new Lit(N.pos, N.hub, N.li, N.spin, N.spun);
static readonly Lit L18 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L19 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L20 = new Lit(N.t, N.q);
static readonly Lit L21 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L22 = new Lit(N.x, N.y, N.z);
static readonly Lit L23 = new Lit(N.color, N.life, N.size);
public static Val BIG_18;
public static Val EYE_19;
public static double SINK_20;
public static double TURN_T_21;
public static double RAISE_T_22;
public static double LANE_T_23;
public static Val v3_24;
public static Val vA_25;
public static Val vP_26;
public static readonly Cls Ring_28 = new Cls("Ring");
static Arr kept135;
static Arr kept136;
internal static bool begun;
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
Main();
}
static Val Main() { Val self = default(Val);
BIG_18 = J.O(L0, 2.4d, 0.38d, 2.45d);
EYE_19 = J.O(L0, 0.95d, 0.18d, 2.3d);
SINK_20 = 5.2d;
TURN_T_21 = 0.6d;
RAISE_T_22 = 1.6d;
LANE_T_23 = 8d;
v3_24 = (Val)new Three.Vector3();
vA_25 = (Val)new Three.Vector3();
vP_26 = (Val)new Three.Vector3();
Ring_28.Setup(default(Val));
Ring_28.ctor = (Fn)J.F1(Ring_28_ctor).o;
Ring_28.Method(N.addRing, J.F3(Ring_28_addRing));
Ring_28.Method(N.place, J.F1(Ring_28_place));
Ring_28.Method(N.link, J.F3(Ring_28_link));
Ring_28.Method(N.open, J.F1(Ring_28_open));
Ring_28.Method(N.pillar, J.F3(Ring_28_pillar));
Ring_28.Method(N.pen, J.F3(Ring_28_pen));
Ring_28.Method(N.court, J.F4(Ring_28_court));
Ring_28.Method(N.lamp, J.F3(Ring_28_lamp));
Ring_28.Method(N.wheel, J.F2(Ring_28_wheel));
Ring_28.Method(N.spinWheel, J.F1(Ring_28_spinWheel));
Ring_28.Method(N.turnRing, J.F1(Ring_28_turnRing));
Ring_28.Method(N.raise, J.F2(Ring_28_raise));
Ring_28.Method(N.lightLamp, J.F1(Ring_28_lightLamp));
Ring_28.Method(N.carry, J.F4(Ring_28_carry));
Ring_28.Method(N.cross, J.F4(Ring_28_cross));
Ring_28.Method(N.block, J.F4(Ring_28_block));
Ring_28.Method(N.walkThrough, J.F1(Ring_28_walkThrough));
Ring_28.Method(N.sendThrough, J.F5(Ring_28_sendThrough));
Ring_28.Method(N.aimOut, J.F2(Ring_28_aimOut));
Ring_28.Method(N.gustTargets, J.F2(Ring_28_gustTargets));
Ring_28.Method(N.gustOut, J.F2(Ring_28_gustOut));
Ring_28.Method(N.wallHit, J.F1(Ring_28_wallHit));
Ring_28.Method(N.fireAt, J.F2(Ring_28_fireAt));
Ring_28.Method(N.waterAt, J.F0(Ring_28_waterAt));
Ring_28.Method(N.solidHit, J.F1(Ring_28_solidHit));
Ring_28.Method(N.gust, J.F2(Ring_28_gust));
Ring_28.Method(N.terraAt, J.F1(Ring_28_terraAt));
Ring_28.Method(N.targets, J.F3(Ring_28_targets));
Ring_28.Method(N.interact, J.F0(Ring_28_interact));
Ring_28.Method(N.lights, J.F0(Ring_28_lights));
Ring_28.Method(N.restore, J.F0(Ring_28_restore));
Ring_28.Method(N.update, J.F1(Ring_28_update));
return default(Val);
}
public static Val Ring_28_ctor(Val self, Val G_33) { Val s_34 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_33);
s_34 = J.Get(G_33, N.scene, ref S[1]);
Val st_35 = J.Get(G_33, N.state, ref S[2]);
_ = J.Set(st_35, N.ring, ref S[4], (J.T(out Val t1, J.Get(st_35, N.ring, ref S[3])) ? t1 : (Val)J.O0()));
Val S_36 = J.Get(st_35, N.ring, ref S[5]);
_ = J.Set(S_36, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_36, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(S_36, N.turns, ref S[9], (J.T(out Val t3, J.Get(S_36, N.turns, ref S[8])) ? t3 : (Val)J.O0()));
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.rings, ref S[11], J.A());
_ = J.Set(self, N.courts, ref S[12], J.A());
_ = J.Set(self, N.wanted, ref S[13], J.A());
_ = J.Set(self, N.wheels, ref S[14], J.A());
_ = J.Set(self, N.lamps, ref S[15], J.A());
_ = J.Set(self, N.lane, ref S[16], J.A());
_ = J.Set(self, N.pc, ref S[17], Val.Null);
Val lv_37 = J.Set(self, N.lv, ref S[22], J.F1((_2, o_43) => { _ = J.Set(J.Get(o_43, N.userData, ref S[19]), N.level, ref S[20], "ring");
_ = J.M(s_34, N.add, ref S[21], o_43);
return o_43;
}));
_ = J.Set(self, N.stoneM, ref S[23], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 10131120d, true))));
_ = J.Set(self, N.darkM, ref S[24], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 4868700d, true))));
_ = J.Set(self, N.mossM, ref S[25], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 10135658d, true))));
_ = J.Set(self, N.woodM, ref S[26], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 8018490d, true))));
Val snap_38 = J.Set(self, N.snap, ref S[31], J.F1((_3, p_44) => { _ = J.Set(p_44, N.y, ref S[30], M_world.groundAt_132(J.Xn(p_44, ref S[27]), J.Zn(p_44, ref S[28]), (J.Yn(p_44, ref S[29]) + 8d)));
return p_44;
}));
{ Val E_45 = J.C(snap_38, M_world.P_134((Val)("ring"), 36d, (-6d), 0d));
Val top_46 = J.M(self, N.pillar, ref S[32], E_45, 4.2d, 14d);
Val pen_47 = J.C(snap_38, M_world.P_134((Val)("ring"), 20d, (-6d), 0d));
_ = J.M(self, N.pen, ref S[33], pen_47, 3.6d, 5.5d);
Val a_48 = J.M(self, N.addRing, ref S[34], pen_47, (Math.PI / 2d), J.O(L2, true));
Val b_49 = J.M(self, N.addRing, ref S[35], J.M(J.M(top_46, N.clone, ref S[36]), N.add, ref S[37], J.M(v3_24, N.set, ref S[38], (-2.6d), 0d, 0d)), (Math.PI / 2d), (Val)J.O0());
_ = J.M(self, N.link, ref S[39], a_48, b_49, 16756832d);
_ = J.Set(self, N.penRing, ref S[40], a_48);
_ = J.M(self, N.lamp, ref S[41], 0d, J.M(top_46, N.clone, ref S[42]), "touch");
}
{ Val N_50 = J.C(snap_38, M_world.P_134((Val)("ring"), 0d, (-36d), 0d));
_ = J.M(self, N.court, ref S[43], N_50, 6.5d, 12d);
_ = J.M(self, N.lamp, ref S[44], 1d, J.M(N_50, N.clone, ref S[45]), "fire");
_ = J.Set(self, N.courtC, ref S[46], N_50);
Val a_51 = J.M(self, N.addRing, ref S[47], J.C(snap_38, M_world.P_134((Val)("ring"), 0d, (-22d), 0d)), 0d, J.O(L3, true));
Val b_52 = J.M(self, N.addRing, ref S[48], J.M(J.M(N_50, N.clone, ref S[49]), N.add, ref S[50], J.M(v3_24, N.set, ref S[51], 0d, 0d, 4.6d)), Math.PI, J.O(L4, true, 1.9d, 3.2d));
_ = J.M(self, N.link, ref S[52], a_51, b_52, 16743080d);
_ = J.Set(self, N.northEye, ref S[53], a_51);
}
{ Val isl_53 = J.M(M_world.ISLANDS_116, N.find, ref S[54], J.F1((_4, i_60) => (Val)(J.Eq(J.Get(i_60, N.id, ref S[55]), (Val)("ringW")))));
Val W_54 = J.Set(self, N.wIslet, ref S[59], J.C(snap_38, (Val)new Three.Vector3(J.Get(isl_53, N.cx, ref S[56]), (J.Gn(isl_53, N.cy, ref S[57]) + 4d), J.Get(isl_53, N.cz, ref S[58]))));
Val a_55 = J.M(self, N.addRing, ref S[60], J.C(snap_38, M_world.P_134((Val)("ring"), (-36d), 6d, 0d)), (Math.PI / 2d), (Val)J.O0());
Val b_56 = J.M(self, N.addRing, ref S[61], J.C(snap_38, J.M(J.M(W_54, N.clone, ref S[62]), N.add, ref S[63], J.M(v3_24, N.set, ref S[64], 5d, 0d, 3d))), ((-Math.PI) / 2d), (Val)J.O0());
_ = J.M(self, N.link, ref S[65], a_55, b_56, 5955792d);
_ = J.Set(self, N.westRing, ref S[66], a_55);
_ = J.Set(self, N.isleRing, ref S[67], b_56);
Val top_57 = J.M(self, N.pillar, ref S[68], J.C(snap_38, J.M(J.M(W_54, N.clone, ref S[69]), N.add, ref S[70], J.M(v3_24, N.set, ref S[71], (-4d), 0d, (-2d)))), 2.3d, 9d);
_ = J.Set(self, N.spireTop, ref S[72], top_57);
_ = J.M(self, N.lamp, ref S[73], 2d, J.M(J.M(top_57, N.clone, ref S[74]), N.add, ref S[75], J.M(v3_24, N.set, ref S[76], 0d, 0d, 1d)), "wind");
_ = J.M(self, N.wheel, ref S[77], J.M(J.M(top_57, N.clone, ref S[78]), N.add, ref S[79], J.M(v3_24, N.set, ref S[80], (-0.9d), 0d, (-0.7d))), 2d);
Val ea_58 = J.M(self, N.addRing, ref S[81], J.C(snap_38, J.M(J.M(W_54, N.clone, ref S[82]), N.add, ref S[83], J.M(v3_24, N.set, ref S[84], 2d, 0d, (-5d)))), 0d, J.O(L3, true));
Val eb_59 = J.M(self, N.addRing, ref S[85], J.M(J.M(top_57, N.clone, ref S[86]), N.add, ref S[87], J.M(v3_24, N.set, ref S[88], 1.3d, 0d, (-0.7d))), ((-Math.PI) / 2d), J.O(L5, true, 1.5d));
_ = J.M(self, N.link, ref S[89], ea_58, eb_59, 9095423d);
_ = J.Set(self, N.isleEye, ref S[90], ea_58);
}
{ Val Nd_61 = J.C(snap_38, M_world.P_134((Val)("ring"), 30d, 28d, 0d));
Val top_62 = J.M(self, N.pillar, ref S[91], Nd_61, 3.2d, 16d);
_ = J.Set(self, N.needleTop, ref S[92], top_62);
Val a_63 = J.M(self, N.addRing, ref S[93], J.C(snap_38, M_world.P_134((Val)("ring"), 16d, 34d, 0d)), ((-Math.PI) / 2d), J.O(L6, true));
Val b_64 = J.M(self, N.addRing, ref S[94], J.M(J.M(top_62, N.clone, ref S[95]), N.add, ref S[96], J.M(v3_24, N.set, ref S[97], (-2d), 0d, 0d)), (Math.PI / 2d), (Val)J.O0());
_ = J.M(self, N.link, ref S[98], a_63, b_64, 16769136d);
_ = J.Set(self, N.sunk, ref S[99], a_63);
Val Q_65 = J.Get(G_33, N.quests, ref S[100]);
Val bp_66 = J.M(J.M(top_62, N.clone, ref S[101]), N.add, ref S[102], J.M(v3_24, N.set, ref S[103], 0.6d, 0d, 0d));
_ = J.SetK(J.Get(Q_65, N.blossoms, ref S[108]), "ring-needle", J.New((Val)M_quests.Blossom_17, "ring-needle", "ring", J.M(J.M(bp_66, N.clone, ref S[105]), N.setY, ref S[106], (J.Yn(bp_66, ref S[107]) + 1.3d)), s_34));
_ = J.M(J.Get(Q_65, N.summits, ref S[109]), N.push, ref S[110], J.New((Val)M_quests.Summit_26, "ring-needle", bp_66, 2.2d));
_ = J.Set(Q_65, N.all, ref S[112], Lib.Object_values(J.Get(Q_65, N.blossoms, ref S[111])));
}
{ Val a_67 = J.M(self, N.addRing, ref S[113], J.C(snap_38, M_world.P_134((Val)("ring"), (-21d), 22d, 0d)), (Math.PI / 2d), J.O(L7, "lane"));
Val b_68 = J.M(self, N.addRing, ref S[114], J.C(snap_38, M_world.P_134((Val)("ring"), (-9d), 22d, 0d)), ((-Math.PI) / 2d), J.O(L7, "lane"));
_ = J.M(self, N.link, ref S[115], a_67, b_68, 11569919d);
_ = J.Set(self, N.laneA, ref S[116], a_67);
}
{ Val H0_69 = J.Set(self, N.arenaC, ref S[117], J.C(snap_38, M_world.P_134((Val)("ring"), (-20d), (-18d), 0d)));
_ = J.Set(self, N.arena, ref S[118], J.A());
{ double k_70 = 0d;
for (; (k_70 < 4d); k_70++) { { double a_71 = (((k_70 * Math.PI) / 2d) + (Math.PI / 4d));
Val d_72 = (Val)new Three.Vector3(Lib.Sin(a_71), 0d, Lib.Cos(a_71));
Val o_73 = J.M(self, N.addRing, ref S[119], J.C(snap_38, J.M(J.M(H0_69, N.clone, ref S[120]), N.addScaledVector, ref S[121], d_72, 15d)), a_71, J.O(L3, true));
Val i_74 = J.M(self, N.addRing, ref S[122], J.C(snap_38, J.M(J.M(H0_69, N.clone, ref S[123]), N.addScaledVector, ref S[124], d_72, (-5.5d))), a_71, J.O(L3, true));
_ = J.M(self, N.link, ref S[125], o_73, i_74, 14207231d);
_ = J.M(J.Get(self, N.arena, ref S[126]), N.push, ref S[127], o_73, i_74);
} } }
}
_ = J.M(J.Get(self, N.wanted, ref S[128]), N.push, ref S[129], J.F1((_5, kind_75) => (J.Eq(kind_75, (Val)("fire")) ? J.M(J.M(J.Get(self, N.lamps, ref S[130]), N.filter, ref S[131], J.F1((_6, l_76) => (Val)((!J.T(J.Get(J.Get(l_76, N.lamp, ref S[132]), N.lit, ref S[133])) && !J.Eq(J.Get(l_76, N.how, ref S[134]), (Val)("wind")))))), N.map, ref S[135], J.F1((_7, l_77) => J.Get(J.Get(l_77, N.lamp, ref S[136]), N.top, ref S[137]))) : J.A())));
_ = J.M(J.Get(self, N.wanted, ref S[138]), N.push, ref S[139], J.F1((_8, kind_78) => { Val g_79 = (J.NN(out Val t8, J.Get(J.Get(self, N.G, ref S[140]), N.guardians, ref S[141])) && J.NN(out Val t7, J.Get(t8, N.by, ref S[142])) ? J.Get(t7, N.ring, ref S[143]) : default(Val));
return (((J.T(g_79) && J.T(J.Get(g_79, N.awake, ref S[144]))) && (J.Eq(kind_78, (Val)("fire")) || J.Eq(kind_78, (Val)("water")))) ? J.A(J.M(g_79, N.backPoint, ref S[145])) : J.A());
}));
_ = J.Set(self, N.heart, ref S[146], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("ring"), 0d, (-2d), 0d), s_34, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[147]), N.mat, ref S[148]), N.color, ref S[149]), N.setHex, ref S[150], 12101887d);
Val R_39 = mulberry_29(2939d);
Val keep_40 = J.A(J.A(0d, 38d), J.A(0d, (-2d)), J.A(36d, (-6d)), J.A(20d, (-6d)), J.A(0d, (-36d)), J.A(0d, (-22d)), J.A((-36d), 6d), J.A((-21d), 22d), J.A((-9d), 22d), J.A((-15d), 22d), J.A(30d, 28d), J.A(16d, 34d), J.A((-20d), (-18d)), J.A((-6d), 40d), J.A((-10d), 40d), J.A((-2d), 44d), J.A(6d, 40d));
Val heath_41 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 10521272d, true)));
{ double i_80 = 0d;
for (; (i_80 < 46d); i_80++) { { double lx_83 = default(double);
double lz_84 = default(double);
double a_81 = (J.N(J.C(R_39)) * 6.283d);
double dd_82 = (8d + (J.N(J.C(R_39)) * 34d));
lx_83 = (Lib.Cos(a_81) * dd_82);
lz_84 = (Lib.Sin(a_81) * dd_82);
if ((J.T(J.M(keep_40, N.some, ref S[151], J.F1((_9, p9_0) => { Val x_87 = J.At(p9_0, 0d);
Val z_88 = J.At(p9_0, 1d);
return (Val)((Lib.Hypot((lx_83 - J.N(x_87)), (lz_84 - J.N(z_88))) < 9d)); }))) || (Lib.Hypot((lx_83 + 20d), (lz_84 + 18d)) < 17d))) { continue;
}
Val p_85 = J.C(snap_38, M_world.P_134((Val)("ring"), lx_83, lz_84, 0d));
Val g_86 = J.C(lv_37, (Val)new Three.Group());
_ = J.M(J.Get(g_86, N.position, ref S[152]), N.copy, ref S[153], p_85);
_ = J.Set(J.Get(g_86, N.rotation, ref S[155]), N.y, ref S[156], (J.N(J.C(R_39)) * 6.283d));
if ((J.N(J.C(R_39)) < 0.5d)) { double h_89 = (1.6d + (J.N(J.C(R_39)) * 2.6d));
Val m_90 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((0.9d + (J.N(J.C(R_39)) * 0.5d)), h_89, (0.6d + (J.N(J.C(R_39)) * 0.3d))), ((J.N(J.C(R_39)) < 0.5d) ? J.Get(self, N.stoneM, ref S[157]) : J.Get(self, N.darkM, ref S[158])));
_ = J.Set(J.Get(m_90, N.position, ref S[160]), N.y, ref S[161], ((h_89 / 2d) - 0.2d));
_ = J.Set(J.Get(m_90, N.rotation, ref S[163]), N.z, ref S[164], ((J.N(J.C(R_39)) - 0.5d) * 0.2d));
_ = J.M(g_86, N.add, ref S[165], m_90);
_ = J.M(M_world.colliders_141, N.push, ref S[166], J.O(L8, J.X(p_85, ref S[167]), J.Z(p_85, ref S[168]), 0.8d, ((J.Yn(p_85, ref S[169]) + h_89) - 0.2d)));
} else { { double k_91 = 0d;
for (; (k_91 < 5d); k_91++) { { Val b_92 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((0.4d + (J.N(J.C(R_39)) * 0.25d)), 0d), heath_41);
_ = J.M(J.Get(b_92, N.position, ref S[170]), N.set, ref S[171], ((J.N(J.C(R_39)) - 0.5d) * 2.2d), 0.22d, ((J.N(J.C(R_39)) - 0.5d) * 2.2d));
_ = J.Set(J.Get(b_92, N.scale, ref S[173]), N.y, ref S[174], 0.6d);
_ = J.M(g_86, N.add, ref S[175], b_92);
} } }
}
} } }
Val foes_42 = J.M(J.A(J.A(16d, 16d, 0d), J.A((-14d), 8d, 0d), J.A(14d, (-18d), 1d), J.A((-32d), (-4d), 0d), J.A(26d, (-24d), 1d), J.A(10d, 6d, 0d)), N.map, ref S[176], J.F1((_10, p10_0) => { Val x_93 = J.At(p10_0, 0d);
Val z_94 = J.At(p10_0, 1d);
Val k_95 = J.At(p10_0, 2d);
Val g_96 = (J.T(k_95) ? J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("ring"), J.N(x_93), J.N(z_94), 3d), s_34, "ring") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("ring"), J.N(x_93), J.N(z_94), 0d), s_34, "ring"));
_ = J.Set(J.Get(J.Get(g_96, N.obj, ref S[179]), N.userData, ref S[180]), N.level, ref S[181], "ring");
return g_96;
}));
_ = J.MN(J.Get(G_33, N.gloomlings, ref S[182]), N.push, ref S[183], J.A0().AddAll(foes_42));
return default(Val);
}
public static Val Ring_28_addRing(Val self, Val base_97, Val yaw_98, Val p11_2) { Val o_99 = J.Def(p11_2) ? p11_2 : (Val)J.O0();
bool big_100 = !J.T(J.Get(o_99, N.eye, ref S[184]));
Val D_101 = (big_100 ? BIG_18 : EYE_19);
Val H_102 = (J.NN(out Val t14, J.Get(o_99, N.h, ref S[185])) ? t14 : J.Get(D_101, N.H, ref S[186]));
Val g_103 = J.M(self, N.lv, ref S[187], (Val)new Three.Group());
Val lift_104 = (Val)new Three.Group();
_ = J.M(g_103, N.add, ref S[188], lift_104);
_ = J.M(J.Get(g_103, N.position, ref S[189]), N.copy, ref S[190], base_97);
Val tor_105 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(J.Get(D_101, N.R, ref S[191]), J.Get(D_101, N.T, ref S[192]), 8d, (big_100 ? 32d : 20d)), J.Get(self, N.stoneM, ref S[193]));
_ = J.Set(J.Get(tor_105, N.position, ref S[195]), N.y, ref S[196], H_102);
_ = J.Set(tor_105, N.castShadow, ref S[197], true);
_ = J.M(lift_104, N.add, ref S[198], tor_105);
Val film_106 = (Val)new Three.Mesh((Val)new Three.CircleGeometry((J.N(J.Get(D_101, N.R, ref S[199])) - (J.N(J.Get(D_101, N.T, ref S[200])) * 0.3d)), 28d), (Val)new Three.MeshBasicMaterial(J.O(L9, 16777215d, true, 0.42d, false)));
_ = J.M(J.Get(film_106, N.position, ref S[201]), N.set, ref S[202], 0d, H_102, 0.03d);
_ = J.M(lift_104, N.add, ref S[203], film_106);
Val back_107 = (Val)new Three.Mesh((Val)new Three.CircleGeometry((J.N(J.Get(D_101, N.R, ref S[204])) - (J.N(J.Get(D_101, N.T, ref S[205])) * 0.3d)), 28d), J.Get(self, N.darkM, ref S[206]));
_ = J.Set(J.Get(back_107, N.rotation, ref S[208]), N.y, ref S[209], Math.PI);
_ = J.M(J.Get(back_107, N.position, ref S[210]), N.set, ref S[211], 0d, H_102, (-0.05d));
_ = J.M(lift_104, N.add, ref S[212], back_107);
Val runeM_108 = (Val)new Three.MeshBasicMaterial(J.O(L10, 16777215d));
double nr_109 = (big_100 ? 8d : 4d);
{ double k_112 = 0d;
for (; (k_112 < nr_109); k_112++) { { double a_113 = ((k_112 / nr_109) * 6.283d);
Val m_114 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((big_100 ? 0.22d : 0.12d), (big_100 ? 0.22d : 0.12d), 0.08d), runeM_108);
_ = J.M(J.Get(m_114, N.position, ref S[213]), N.set, ref S[214], (Lib.Cos(a_113) * J.N(J.Get(D_101, N.R, ref S[215]))), J.Add(H_102, (Val)((Lib.Sin(a_113) * J.N(J.Get(D_101, N.R, ref S[216]))))), (J.N(J.Get(D_101, N.T, ref S[217])) * 0.85d));
_ = J.Set(J.Get(m_114, N.rotation, ref S[219]), N.z, ref S[220], a_113);
_ = J.M(lift_104, N.add, ref S[221], m_114);
} } }
if (big_100) { { Arr t18 = (kept135 ??= J.It(J.A((-1d), 1d))); for (int it18 = 0; it18 < t18.n; it18++) { Val e_115 = t18.a[it18];
{ Val f_116 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1d, 0.9d, 1.1d), J.Get(self, N.stoneM, ref S[222]));
_ = J.M(J.Get(f_116, N.position, ref S[223]), N.set, ref S[224], ((J.N(e_115) * J.N(J.Get(D_101, N.R, ref S[225]))) * 0.72d), 0.42d, 0d);
_ = J.M(lift_104, N.add, ref S[226], f_116);
} } }
} else if (J.T(J.Get(o_99, N.wall, ref S[227]))) { Val br_117 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 0.3d, J.Get(o_99, N.wall, ref S[228])), J.Get(self, N.darkM, ref S[229]));
_ = J.M(J.Get(br_117, N.position, ref S[230]), N.set, ref S[231], 0d, H_102, ((-J.N(J.Get(o_99, N.wall, ref S[232]))) / 2d));
_ = J.M(lift_104, N.add, ref S[233], br_117);
} else { Val post_118 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.16d, 0.24d, (J.N(H_102) - J.N(J.Get(D_101, N.R, ref S[234]))), 6d), J.Get(self, N.stoneM, ref S[235]));
_ = J.Set(J.Get(post_118, N.position, ref S[238]), N.y, ref S[239], ((J.N(H_102) - J.N(J.Get(D_101, N.R, ref S[237]))) / 2d));
_ = J.M(lift_104, N.add, ref S[240], post_118);
}

if ((J.T(J.Get(o_99, N.turn, ref S[241])) && !J.T(J.Get(o_99, N.bare, ref S[242])))) { Val tt_119 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(J.Add(J.Get(D_101, N.R, ref S[243]), (Val)(0.6d)), J.Add(J.Get(D_101, N.R, ref S[244]), (Val)(0.8d)), 0.3d, 20d), J.Get(self, N.darkM, ref S[245]));
_ = J.Set(J.Get(tt_119, N.position, ref S[247]), N.y, ref S[248], 0.1d);
_ = J.M(g_103, N.add, ref S[249], tt_119);
}
Val glow_110 = M_fx.glowSprite_24((Val)(16777215d), 0.01d, 0.5d);
_ = J.Set(J.Get(glow_110, N.position, ref S[251]), N.y, ref S[252], H_102);
_ = J.M(lift_104, N.add, ref S[253], glow_110);
Val r_111 = J.O(L11, J.Len(J.Get(self, N.rings, ref S[254])), big_100, D_101, H_102, J.M(base_97, N.clone, ref S[255]), yaw_98, g_103, lift_104, film_106, runeM_108, glow_110, !!J.T(J.Get(o_99, N.turn, ref S[256])), (J.T(J.Get(o_99, N.sunk, ref S[257])) ? 1d : 0d), !!J.T(J.Get(o_99, N.sunk, ref S[258])), (-1d), 16777215d, (J.T(out Val t22, J.Get(o_99, N.tag, ref S[259])) ? t22 : Val.Null), (Val)new Three.Vector3(), (Val)new Three.Vector3(), (Val)new Three.Vector3(), J.A(), 0d, yaw_98, yaw_98, 0d);
if (big_100) { _ = J.Set(r_111, N.cols, ref S[262], J.M(J.A((-1d), 1d), N.map, ref S[260], J.F0((_12) => { Val c_120 = J.O(L8, 0d, 0d, 0.6d, 0d);
_ = J.M(M_world.colliders_141, N.push, ref S[261], c_120);
return c_120;
})));
} else if (!J.T(J.Get(o_99, N.wall, ref S[263]))) { _ = J.M(M_world.colliders_141, N.push, ref S[264], J.O(L8, J.X(base_97, ref S[265]), J.Z(base_97, ref S[266]), 0.32d, (J.N(J.Add(J.Y(base_97, ref S[267]), H_102)) - J.N(J.Get(D_101, N.R, ref S[268])))));
}

_ = J.M(J.Get(self, N.rings, ref S[269]), N.push, ref S[270], r_111);
_ = J.M(self, N.place, ref S[271], r_111);
return r_111;
}
public static Val Ring_28_place(Val self, Val r_121) { _ = J.M(J.Get(r_121, N.n, ref S[272]), N.set, ref S[273], Lib.Sin(J.Gn(r_121, N.yaw, ref S[274])), 0d, Lib.Cos(J.Gn(r_121, N.yaw, ref S[275])));
_ = J.M(J.Get(r_121, N.rv, ref S[276]), N.set, ref S[277], Lib.Cos(J.Gn(r_121, N.yaw, ref S[278])), 0d, (-Lib.Sin(J.Gn(r_121, N.yaw, ref S[279]))));
_ = J.M(J.M(J.Get(r_121, N.c, ref S[280]), N.copy, ref S[281], J.Get(r_121, N.@base, ref S[282])), N.setY, ref S[283], (J.N(J.Add(J.Y(J.Get(r_121, N.@base, ref S[284]), ref S[285]), J.Get(r_121, N.H, ref S[286]))) - (J.N(J.Get(r_121, N.sunk, ref S[287])) * SINK_20)));
_ = J.Set(J.Get(J.Get(r_121, N.g, ref S[291]), N.rotation, ref S[292]), N.y, ref S[293], J.Get(r_121, N.yaw, ref S[290]));
_ = J.Set(J.Get(J.Get(r_121, N.lift, ref S[297]), N.position, ref S[298]), N.y, ref S[299], ((-J.N(J.Get(r_121, N.sunk, ref S[296]))) * SINK_20));
_ = J.M(J.Get(r_121, N.cols, ref S[300]), N.forEach, ref S[301], J.F2((_14, c_122, k_123) => { double e_124 = (J.T(k_123) ? 1d : (-1d));
_ = J.Set(c_122, N.x, ref S[308], (J.Xn(J.Get(r_121, N.@base, ref S[302]), ref S[303]) + ((J.Xn(J.Get(r_121, N.rv, ref S[304]), ref S[305]) * e_124) * J.N(J.Add(J.Get(J.Get(r_121, N.D, ref S[306]), N.R, ref S[307]), (Val)(0.05d))))));
_ = J.Set(c_122, N.z, ref S[315], (J.Zn(J.Get(r_121, N.@base, ref S[309]), ref S[310]) + ((J.Zn(J.Get(r_121, N.rv, ref S[311]), ref S[312]) * e_124) * J.N(J.Add(J.Get(J.Get(r_121, N.D, ref S[313]), N.R, ref S[314]), (Val)(0.05d))))));
_ = J.Set(c_122, N.top, ref S[320], (J.N(J.Add(J.Add(J.Y(J.Get(r_121, N.@base, ref S[316]), ref S[317]), J.Get(r_121, N.H, ref S[318])), (Val)(1.2d))) - (J.N(J.Get(r_121, N.sunk, ref S[319])) * SINK_20)));
return default(Val);
}));
return default(Val);
}
public static Val Ring_28_link(Val self, Val a_125, Val b_126, Val col_127) { _ = J.Set(a_125, N.twin, ref S[322], J.Get(b_126, N.i, ref S[321]));
_ = J.Set(b_126, N.twin, ref S[324], J.Get(a_125, N.i, ref S[323]));
{ Arr t25 = J.It(J.A(a_125, b_126)); for (int it25 = 0; it25 < t25.n; it25++) { Val r_128 = t25.a[it25];
{ _ = J.Set(r_128, N.col, ref S[325], col_127);
_ = J.M(J.Get(J.Get(J.Get(r_128, N.film, ref S[326]), N.material, ref S[327]), N.color, ref S[328]), N.setHex, ref S[329], col_127);
_ = J.M(J.Get(J.Get(r_128, N.runeM, ref S[330]), N.color, ref S[331]), N.setHex, ref S[332], col_127);
_ = J.M(J.Get(J.Get(J.Get(r_128, N.glow, ref S[333]), N.material, ref S[334]), N.color, ref S[335]), N.setHex, ref S[336], col_127);
} } }
return default(Val);
}
public static Val Ring_28_open(Val self, Val r_129) { Val b_130 = J.GetK(J.Get(self, N.rings, ref S[337]), J.Get(r_129, N.twin, ref S[338]));
return (Val)(((((!!J.T(b_130) && (J.N(J.Get(r_129, N.sunk, ref S[340])) < 0.02d)) && (J.N(J.Get(b_130, N.sunk, ref S[342])) < 0.02d)) && (J.Gn(r_129, N.turnT, ref S[344]) <= 0d)) && (J.Gn(b_130, N.turnT, ref S[346]) <= 0d)));
}
public static Val Ring_28_pillar(Val self, Val c_131, Val r_132, Val h_133) { Val g_134 = J.M(self, N.lv, ref S[347], (Val)new Three.Group());
_ = J.M(J.Get(g_134, N.position, ref S[348]), N.copy, ref S[349], c_131);
Val col_135 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_132) * 0.96d), (J.N(r_132) * 1.12d), J.Add(h_133, (Val)(3d)), 12d, 4d), J.Get(self, N.stoneM, ref S[350]));
_ = J.Set(J.Get(col_135, N.position, ref S[352]), N.y, ref S[353], ((J.N(h_133) - 3d) / 2d));
_ = J.Set(col_135, N.castShadow, ref S[354], true);
_ = J.M(g_134, N.add, ref S[355], col_135);
{ Val pa_137 = J.Get(J.Get(J.Get(col_135, N.geometry, ref S[356]), N.attributes, ref S[357]), N.position, ref S[358]);
Val R2_138 = mulberry_29(Lib.Round(((J.Xn(c_131, ref S[359]) * 7d) + (J.Zn(c_131, ref S[360]) * 13d))));
{ double i_139 = 0d;
for (; (i_139 < J.N(J.Get(pa_137, N.count, ref S[362]))); i_139++) { { double q_140 = (1d + ((J.N(J.C(R2_138)) - 0.5d) * 0.12d));
_ = J.M(pa_137, N.setX, ref S[363], i_139, (J.N(J.M(pa_137, N.getX, ref S[364], i_139)) * q_140));
_ = J.M(pa_137, N.setZ, ref S[365], i_139, (J.N(J.M(pa_137, N.getZ, ref S[366], i_139)) * q_140));
} } }
_ = J.M(J.Get(col_135, N.geometry, ref S[367]), N.computeVertexNormals, ref S[368]);
}
Val cap_136 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((J.N(r_132) * 1d), (J.N(r_132) * 0.95d), 0.5d, 12d), J.Get(self, N.mossM, ref S[369]));
_ = J.Set(J.Get(cap_136, N.position, ref S[371]), N.y, ref S[372], (J.N(h_133) - 0.2d));
_ = J.M(g_134, N.add, ref S[373], cap_136);
_ = J.M(J.Get(J.Get(self, N.G, ref S[374]), N.platforms, ref S[375]), N.push, ref S[376], J.O(L12, J.X(c_131, ref S[377]), J.Z(c_131, ref S[378]), r_132, J.Add(J.Y(c_131, ref S[379]), h_133), (J.Yn(c_131, ref S[380]) - 3d), true));
_ = J.M(M_world.colliders_141, N.push, ref S[381], J.O(L13, J.X(c_131, ref S[382]), J.Z(c_131, ref S[383]), r_132, J.Add(J.Y(c_131, ref S[384]), h_133), true));
return J.M(J.M(c_131, N.clone, ref S[385]), N.setY, ref S[386], J.Add(J.Y(c_131, ref S[387]), h_133));
}
public static Val Ring_28_pen(Val self, Val c_141, Val r_142, Val h_143) { Val g_144 = J.M(self, N.lv, ref S[388], (Val)new Three.Group());
_ = J.M(J.Get(g_144, N.position, ref S[389]), N.copy, ref S[390], c_141);
double gap_145 = 0.42d;
Val wall_146 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_142, r_142, h_143, 24d, 1d, true, (((-Math.PI) / 2d) + gap_145), ((Math.PI * 2d) - (gap_145 * 2d))), J.Get(self, N.stoneM, ref S[391]));
_ = J.Set(wall_146, N.material, ref S[394], J.M(J.Get(self, N.stoneM, ref S[392]), N.clone, ref S[393]));
_ = J.Set(J.Get(wall_146, N.material, ref S[396]), N.side, ref S[397], Three.DoubleSide);
_ = J.Set(J.Get(wall_146, N.position, ref S[399]), N.y, ref S[400], ((J.N(h_143) / 2d) - 0.3d));
_ = J.M(g_144, N.add, ref S[401], wall_146);
{ double k_147 = 0d;
for (; (k_147 <= 22d); k_147++) { { double th_148 = ((((-Math.PI) / 2d) + gap_145) + ((k_147 / 22d) * ((Math.PI * 2d) - (gap_145 * 2d))));
_ = J.M(M_world.colliders_141, N.push, ref S[402], J.O(L8, (J.Xn(c_141, ref S[403]) + (Lib.Sin(th_148) * J.N(r_142))), (J.Zn(c_141, ref S[404]) + (Lib.Cos(th_148) * J.N(r_142))), 0.45d, (J.N(J.Add(J.Y(c_141, ref S[405]), h_143)) - 0.3d)));
} } }
{ Arr t31 = (kept136 ??= J.It(J.A((-1d), 1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val e_149 = t31.a[it31];
{ double th_150 = (((-Math.PI) / 2d) + (J.N(e_149) * gap_145));
Val p_151 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.7d, J.Add(h_143, (Val)(0.6d)), 0.7d), J.Get(self, N.darkM, ref S[406]));
_ = J.M(J.Get(p_151, N.position, ref S[407]), N.set, ref S[408], (Lib.Sin(th_150) * J.N(r_142)), (J.N(h_143) / 2d), (Lib.Cos(th_150) * J.N(r_142)));
_ = J.M(g_144, N.add, ref S[409], p_151);
} } }
return default(Val);
}
public static Val Ring_28_court(Val self, Val c_152, Val r_153, Val h_154, Val mat_155) { Val g_156 = J.M(self, N.lv, ref S[410], (Val)new Three.Group());
_ = J.M(J.Get(g_156, N.position, ref S[411]), N.copy, ref S[412], c_152);
Val m_157 = (J.T(out Val t32, mat_155) ? t32 : J.M(J.Get(self, N.stoneM, ref S[413]), N.clone, ref S[414]));
_ = J.Set(m_157, N.side, ref S[415], Three.DoubleSide);
Val wall_158 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_153, (J.N(r_153) * 1.04d), J.Add(h_154, (Val)(1d)), 28d, 1d, true), m_157);
_ = J.Set(J.Get(wall_158, N.position, ref S[417]), N.y, ref S[418], ((J.N(h_154) - 1d) / 2d));
_ = J.Set(wall_158, N.castShadow, ref S[419], !J.T(mat_155));
_ = J.M(g_156, N.add, ref S[420], wall_158);
if (!J.T(mat_155)) { Val rim_161 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(r_153, 0.35d, 6d, 28d), J.Get(self, N.darkM, ref S[421]));
_ = J.Set(J.Get(rim_161, N.rotation, ref S[423]), N.x, ref S[424], (Math.PI / 2d));
_ = J.Set(J.Get(rim_161, N.position, ref S[426]), N.y, ref S[427], h_154);
_ = J.M(g_156, N.add, ref S[428], rim_161);
Val band_162 = J.M(rim_161, N.clone, ref S[429]);
_ = J.Set(J.Get(band_162, N.position, ref S[431]), N.y, ref S[432], (J.N(h_154) * 0.45d));
_ = J.M(J.Get(band_162, N.scale, ref S[433]), N.setScalar, ref S[434], 1.02d);
_ = J.M(g_156, N.add, ref S[435], band_162);
{ double k_163 = 0d;
for (; (k_163 < 8d); k_163++) { { double a_164 = (((k_163 + 0.5d) / 8d) * 6.283d);
Val bt_165 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.1d, (J.N(h_154) * 0.8d), 1d), J.Get(self, N.stoneM, ref S[436]));
_ = J.M(J.Get(bt_165, N.position, ref S[437]), N.set, ref S[438], (Lib.Sin(a_164) * J.N(J.Add(r_153, (Val)(0.45d)))), ((J.N(h_154) * 0.4d) - 0.4d), (Lib.Cos(a_164) * J.N(J.Add(r_153, (Val)(0.45d)))));
_ = J.Set(J.Get(bt_165, N.rotation, ref S[440]), N.y, ref S[441], a_164);
_ = J.Set(bt_165, N.castShadow, ref S[442], true);
_ = J.M(g_156, N.add, ref S[443], bt_165);
} } }
}
double n_159 = Math.Ceiling(((J.N(r_153) * 6.283d) / 1.1d));
{ double k_166 = 0d;
for (; (k_166 < n_159); k_166++) { { double a_167 = ((k_166 / n_159) * 6.283d);
_ = J.M(M_world.colliders_141, N.push, ref S[444], J.O(L8, (J.Xn(c_152, ref S[445]) + (Lib.Sin(a_167) * J.N(r_153))), (J.Zn(c_152, ref S[446]) + (Lib.Cos(a_167) * J.N(r_153))), 0.6d, J.Add(J.Y(c_152, ref S[447]), h_154)));
} } }
Val ct_160 = J.O(L14, J.M(c_152, N.clone, ref S[448]), r_153, J.Add(J.Y(c_152, ref S[449]), h_154), J.Y(c_152, ref S[450]), g_156);
_ = J.M(J.Get(self, N.courts, ref S[451]), N.push, ref S[452], ct_160);
return ct_160;
}
public static Val Ring_28_lamp(Val self, Val i_168, Val pos_169, Val how_170) { Val b_171 = J.New((Val)M_entities.Brazier_49, ("ring" + J.S(i_168)), pos_169, J.Get(J.Get(self, N.G, ref S[453]), N.scene, ref S[454]));
_ = J.Set(J.Get(J.Get(b_171, N.obj, ref S[457]), N.userData, ref S[458]), N.level, ref S[459], "ring");
_ = J.SetK(J.Get(self, N.lamps, ref S[462]), i_168, J.O(L15, i_168, J.M(pos_169, N.clone, ref S[461]), how_170, b_171));
return default(Val);
}
public static Val Ring_28_wheel(Val self, Val pos_172, Val li_173) { Val g_174 = J.M(self, N.lv, ref S[463], (Val)new Three.Group());
_ = J.M(J.Get(g_174, N.position, ref S[464]), N.copy, ref S[465], pos_172);
Val mast_175 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.1d, 0.14d, 2.2d, 6d), J.Get(self, N.woodM, ref S[466]));
_ = J.Set(J.Get(mast_175, N.position, ref S[468]), N.y, ref S[469], 1.1d);
_ = J.M(g_174, N.add, ref S[470], mast_175);
Val hub_176 = (Val)new Three.Group();
_ = J.Set(J.Get(hub_176, N.position, ref S[472]), N.y, ref S[473], 2.2d);
_ = J.M(g_174, N.add, ref S[474], hub_176);
Val sail_177 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L16, 15261936d, Three.DoubleSide)));
{ double k_178 = 0d;
for (; (k_178 < 4d); k_178++) { { Val b_179 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.06d, 1.1d, 0.45d), sail_177);
_ = J.Set(J.Get(b_179, N.position, ref S[476]), N.y, ref S[477], 0.6d);
Val arm_180 = (Val)new Three.Group();
_ = J.Set(J.Get(arm_180, N.rotation, ref S[479]), N.x, ref S[480], ((k_178 * Math.PI) / 2d));
_ = J.M(arm_180, N.add, ref S[481], b_179);
_ = J.M(hub_176, N.add, ref S[482], arm_180);
} } }
_ = J.M(J.Get(self, N.wheels, ref S[483]), N.push, ref S[484], J.O(L17, J.M(J.M(pos_172, N.clone, ref S[485]), N.setY, ref S[486], (J.Yn(pos_172, ref S[487]) + 2.2d)), hub_176, li_173, 0d, false));
return default(Val);
}
public static Val Ring_28_spinWheel(Val self, Val w_181) { Val G_182 = J.Get(self, N.G, ref S[488]);
_ = J.Set(w_181, N.spin, ref S[489], 6d);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
if (!J.T(J.Get(w_181, N.spun, ref S[490]))) { _ = J.Set(w_181, N.spun, ref S[491], true);
_ = J.M(self, N.lightLamp, ref S[492], J.Get(w_181, N.li, ref S[493]));
}
return default(Val);
}
public static Val Ring_28_turnRing(Val self, Val r_183) { Val G_184 = J.Get(self, N.G, ref S[494]);
Val S_185 = J.Get(J.Get(G_184, N.state, ref S[495]), N.ring, ref S[496]);
_ = J.Set(r_183, N.from, ref S[498], J.Get(r_183, N.yaw, ref S[497]));
_ = J.Set(r_183, N.to, ref S[500], (J.Gn(r_183, N.yaw, ref S[499]) + (Math.PI / 2d)));
_ = J.Set(r_183, N.turnT, ref S[501], TURN_T_21);
_ = M_audio.sfx_20((Val)("windmill"), 1d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_input.rumble_8(0.4d, 0.3d, 120d);
_ = M_fx.burst_22(J.M(J.M(J.Get(r_183, N.@base, ref S[502]), N.clone, ref S[503]), N.setY, ref S[504], (J.Yn(J.Get(r_183, N.@base, ref S[505]), ref S[506]) + 0.4d)), J.O(L18, 24d, 14209248d, 4d, 0.5d, 0.4d, true));
_ = J.SetK(J.Get(S_185, N.turns, ref S[511]), J.Get(r_183, N.i, ref S[508]), (J.N(J.Add((J.T(out Val t45, J.GetK(J.Get(S_185, N.turns, ref S[509]), J.Get(r_183, N.i, ref S[510]))) ? t45 : (Val)(0d)), (Val)(1d))) % 4d));
_ = J.M(G_184, N.hintOnce, ref S[512], "ring-turn", "A gust turns a ring on a turntable a quarter turn. Only its glowing face is open.", 7d);
_ = J.M(G_184, N.save, ref S[513]);
return default(Val);
}
public static Val Ring_28_raise(Val self, Val r_186, Val quiet_187) { Val G_188 = J.Get(self, N.G, ref S[514]);
if (J.T(quiet_187)) { _ = J.Set(r_186, N.sunk, ref S[515], 0d);
_ = J.M(self, N.place, ref S[516], r_186);
return default(Val);
}
_ = J.Set(r_186, N.raiseT, ref S[517], RAISE_T_22);
_ = J.Set(J.Get(J.Get(G_188, N.state, ref S[520]), N.ring, ref S[521]), N.raised, ref S[522], 1d);
_ = M_audio.sfx_20((Val)("thud"), 1d);
_ = M_input.rumble_8(0.8d, 0.6d, 600d);
_ = J.M(G_188, N.shake, ref S[523], 0.4d);
_ = J.M(G_188, N.hintOnce, ref S[524], "ring-raise", "The ring rises out of the heath.", 5d);
_ = J.M(G_188, N.save, ref S[525]);
return default(Val);
}
public static Val Ring_28_lightLamp(Val self, Val i_189) { Val G_190 = J.Get(self, N.G, ref S[526]);
Val S_191 = J.Get(J.Get(G_190, N.state, ref S[527]), N.ring, ref S[528]);
Val l_192 = J.GetK(J.Get(self, N.lamps, ref S[529]), i_189);
if ((!J.T(l_192) || J.T(J.GetK(J.Get(S_191, N.lamps, ref S[530]), i_189)))) { return default(Val);
}
_ = J.SetK(J.Get(S_191, N.lamps, ref S[532]), i_189, 1d);
_ = J.M(J.Get(l_192, N.lamp, ref S[533]), N.light, ref S[534], G_190, true);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(l_192, N.lamp, ref S[535]), N.top, ref S[536]), J.O(L19, 60d, 14207231d, 8d, 1.1d, 0.5d, 3d));
double n_193 = J.Len(J.M(J.Get(S_191, N.lamps, ref S[537]), N.filter, ref S[538], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[539]), N.setProgress, ref S[540], n_193);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_193 < 3d)) { _ = J.M(J.Get(G_190, N.ui, ref S[541]), N.banner, ref S[542], "a beacon burns", string.Concat(J.S(n_193), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_190, N.ui, ref S[543]), N.objective, ref S[544], string.Concat("Light the three beacons of Ringwold &nbsp; ", J.S(n_193), " / 3"), 9d);
} else { _ = J.M(J.Get(G_190, N.ui, ref S[545]), N.banner, ref S[546], "all three burn", "The Ring Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_190, N.ui, ref S[547]), N.objective, ref S[548], "Wake the Ring Heart", 14d);
}
_ = J.M(G_190, N.save, ref S[549]);
return default(Val);
}
public static Val Ring_28_carry(Val self, Val A_194, Val B_195, Val p_196, Val vel_197) { double a_198 = ((J.Gn(B_195, N.yaw, ref S[550]) + Math.PI) - J.Gn(A_194, N.yaw, ref S[551]));
Val t48 = rotXZ_27((J.Xn(p_196, ref S[552]) - J.Xn(J.Get(A_194, N.c, ref S[553]), ref S[554])), (J.Zn(p_196, ref S[555]) - J.Zn(J.Get(A_194, N.c, ref S[556]), ref S[557])), a_198);
Val x_199 = J.At(t48, 0d);
Val z_200 = J.At(t48, 1d);
_ = J.M(p_196, N.set, ref S[558], J.Add(J.X(J.Get(B_195, N.c, ref S[559]), ref S[560]), x_199), (J.Yn(J.Get(B_195, N.c, ref S[561]), ref S[562]) + (J.Yn(p_196, ref S[563]) - J.Yn(J.Get(A_194, N.c, ref S[564]), ref S[565]))), J.Add(J.Z(J.Get(B_195, N.c, ref S[566]), ref S[567]), z_200));
if (J.T(vel_197)) { Val t49 = rotXZ_27(J.Xn(vel_197, ref S[568]), J.Zn(vel_197, ref S[569]), a_198);
Val vx_201 = J.At(t49, 0d);
Val vz_202 = J.At(t49, 1d);
_ = J.Set(vel_197, N.x, ref S[570], vx_201);
_ = J.Set(vel_197, N.z, ref S[571], vz_202);
}
return (Val)(a_198);
}
public static Val Ring_28_cross(Val self, Val A_203, Val p0_204, Val p1_205, Val rad_206) { Val n_207 = J.Get(A_203, N.n, ref S[572]);
double w0_208 = (((J.Xn(p0_204, ref S[573]) - J.Xn(J.Get(A_203, N.c, ref S[574]), ref S[575])) * J.Xn(n_207, ref S[576])) + ((J.Zn(p0_204, ref S[577]) - J.Zn(J.Get(A_203, N.c, ref S[578]), ref S[579])) * J.Zn(n_207, ref S[580])));
double w1_209 = (((J.Xn(p1_205, ref S[581]) - J.Xn(J.Get(A_203, N.c, ref S[582]), ref S[583])) * J.Xn(n_207, ref S[584])) + ((J.Zn(p1_205, ref S[585]) - J.Zn(J.Get(A_203, N.c, ref S[586]), ref S[587])) * J.Zn(n_207, ref S[588])));
if (!((w0_208 > 0d) && (w1_209 <= 0d))) { return Val.Null;
}
double t_210 = (w0_208 / (w0_208 - w1_209));
Val q_211 = (Val)new Three.Vector3((J.Xn(p0_204, ref S[589]) + ((J.Xn(p1_205, ref S[590]) - J.Xn(p0_204, ref S[591])) * t_210)), (J.Yn(p0_204, ref S[592]) + ((J.Yn(p1_205, ref S[593]) - J.Yn(p0_204, ref S[594])) * t_210)), (J.Zn(p0_204, ref S[595]) + ((J.Zn(p1_205, ref S[596]) - J.Zn(p0_204, ref S[597])) * t_210)));
double u_212 = (((J.Xn(q_211, ref S[598]) - J.Xn(J.Get(A_203, N.c, ref S[599]), ref S[600])) * J.Xn(J.Get(A_203, N.rv, ref S[601]), ref S[602])) + ((J.Zn(q_211, ref S[603]) - J.Zn(J.Get(A_203, N.c, ref S[604]), ref S[605])) * J.Zn(J.Get(A_203, N.rv, ref S[606]), ref S[607])));
return ((Lib.Hypot(u_212, (J.Yn(q_211, ref S[611]) - J.Yn(J.Get(A_203, N.c, ref S[612]), ref S[613]))) < J.N(rad_206)) ? J.O(L20, t_210, q_211) : Val.Null);
}
public static Val Ring_28_block(Val self, Val A_213, Val p0_214, Val p1_215, Val both_216) { if ((((J.Gn(A_213, N.turnT, ref S[615]) > 0d) || (J.Gn(A_213, N.raiseT, ref S[617]) > 0d)) || (J.N(J.Get(A_213, N.sunk, ref S[619])) > 0.5d))) { return default(Val);
}
Val n_217 = J.Get(A_213, N.n, ref S[620]);
double w0_218 = (((J.Xn(p0_214, ref S[621]) - J.Xn(J.Get(A_213, N.c, ref S[622]), ref S[623])) * J.Xn(n_217, ref S[624])) + ((J.Zn(p0_214, ref S[625]) - J.Zn(J.Get(A_213, N.c, ref S[626]), ref S[627])) * J.Zn(n_217, ref S[628])));
double w1_219 = (((J.Xn(p1_215, ref S[629]) - J.Xn(J.Get(A_213, N.c, ref S[630]), ref S[631])) * J.Xn(n_217, ref S[632])) + ((J.Zn(p1_215, ref S[633]) - J.Zn(J.Get(A_213, N.c, ref S[634]), ref S[635])) * J.Zn(n_217, ref S[636])));
bool fromBack_220 = ((w0_218 < 0d) && (w1_219 >= (-0.06d)));
Val fromFront_221 = (J.T(out Val t50, (J.T(out Val t51, both_216) ? (Val)((w0_218 > 0d)) : t51)) ? (Val)((w1_219 <= 0.06d)) : t50);
if ((!fromBack_220 && !J.T(fromFront_221))) { return default(Val);
}
double u_222 = (((J.Xn(p1_215, ref S[637]) - J.Xn(J.Get(A_213, N.c, ref S[638]), ref S[639])) * J.Xn(J.Get(A_213, N.rv, ref S[640]), ref S[641])) + ((J.Zn(p1_215, ref S[642]) - J.Zn(J.Get(A_213, N.c, ref S[643]), ref S[644])) * J.Zn(J.Get(A_213, N.rv, ref S[645]), ref S[646])));
if ((Lib.Hypot(u_222, (J.Yn(p1_215, ref S[652]) - J.Yn(J.Get(A_213, N.c, ref S[653]), ref S[654]))) > J.N(J.Add(J.Get(J.Get(A_213, N.D, ref S[655]), N.R, ref S[656]), (Val)(0.3d))))) { return default(Val);
}
Val pl_223 = J.Get(J.Get(self, N.G, ref S[657]), N.player, ref S[658]);
double side_224 = (fromBack_220 ? (-1d) : 1d);
double push_225 = ((side_224 * 0.08d) - w1_219);
_ = J.Set(J.Tmp(out Val t52, J.Get(pl_223, N.pos, ref S[659])), N.x, ref S[662], (J.Xn(t52, ref S[660]) + (J.Xn(n_217, ref S[661]) * push_225)));
_ = J.Set(J.Tmp(out Val t53, J.Get(pl_223, N.pos, ref S[663])), N.z, ref S[666], (J.Zn(t53, ref S[664]) + (J.Zn(n_217, ref S[665]) * push_225)));
double vn_226 = ((J.Xn(J.Get(pl_223, N.vel, ref S[667]), ref S[668]) * J.Xn(n_217, ref S[669])) + (J.Zn(J.Get(pl_223, N.vel, ref S[670]), ref S[671]) * J.Zn(n_217, ref S[672])));
if (((vn_226 * side_224) < 0d)) { _ = J.Set(J.Tmp(out Val t54, J.Get(pl_223, N.vel, ref S[673])), N.x, ref S[676], (J.Xn(t54, ref S[674]) - (J.Xn(n_217, ref S[675]) * vn_226)));
_ = J.Set(J.Tmp(out Val t55, J.Get(pl_223, N.vel, ref S[677])), N.z, ref S[680], (J.Zn(t55, ref S[678]) - (J.Zn(n_217, ref S[679]) * vn_226)));
}
return default(Val);
}
public static Val Ring_28_walkThrough(Val self, Val A_227) { Val G_228 = default(Val);
G_228 = J.Get(self, N.G, ref S[681]);
Val pl_229 = J.Get(G_228, N.player, ref S[682]);
Val B_230 = J.GetK(J.Get(self, N.rings, ref S[683]), J.Get(A_227, N.twin, ref S[684]));
Val p_231 = J.M(vP_26, N.set, ref S[685], J.X(J.Get(pl_229, N.pos, ref S[686]), ref S[687]), (J.Yn(J.Get(pl_229, N.pos, ref S[688]), ref S[689]) + 0.9d), J.Z(J.Get(pl_229, N.pos, ref S[690]), ref S[691]));
_ = M_fx.burst_22(J.Get(A_227, N.c, ref S[692]), J.O(L21, 30d, J.Get(A_227, N.col, ref S[693]), 5d, 0.5d, 0.45d));
double a_232 = J.N(J.M(self, N.carry, ref S[694], A_227, B_230, p_231, J.Get(pl_229, N.vel, ref S[695])));
_ = J.M(p_231, N.addScaledVector, ref S[696], J.Get(B_230, N.n, ref S[697]), 0.25d);
_ = J.M(J.Get(pl_229, N.pos, ref S[698]), N.set, ref S[699], J.X(p_231, ref S[700]), (J.Yn(p_231, ref S[701]) - 0.9d), J.Z(p_231, ref S[702]));
_ = J.Set(pl_229, N.yaw, ref S[704], (J.Gn(pl_229, N.yaw, ref S[703]) + a_232));
_ = J.Set(J.Tmp(out Val t56, J.Get(G_228, N.cam, ref S[705])), N.yaw, ref S[707], (J.Gn(t56, N.yaw, ref S[706]) + a_232));
_ = J.Set(pl_229, N.standingOn, ref S[708], Val.Null);
_ = J.Set(pl_229, N.grounded, ref S[709], false);
if (J.NN(out Val t57, J.Get(G_228, N.snapCamera, ref S[710]))) { _ = J.CS(t57, G_228); }
_ = M_fx.burst_22(J.Get(B_230, N.c, ref S[711]), J.O(L21, 30d, J.Get(A_227, N.col, ref S[712]), 5d, 0.5d, 0.45d));
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_input.rumble_8(0.3d, 0.2d, 80d);
if (J.Eq(J.Get(A_227, N.tag, ref S[713]), (Val)("lane"))) { _ = J.M(J.Get(self, N.lane, ref S[714]), N.push, ref S[715], J.Get(G_228, N.time, ref S[716]));
_ = J.Set(self, N.lane, ref S[721], J.M(J.Get(self, N.lane, ref S[717]), N.filter, ref S[718], J.F1((_30, t_233) => (Val)(((J.N(J.Get(G_228, N.time, ref S[720])) - J.N(t_233)) < LANE_T_23)))));
if ((J.Len(J.Get(self, N.lane, ref S[723])) >= 3d)) { _ = J.Set(self, N.looped, ref S[725], J.Get(G_228, N.time, ref S[724]));
}
}
_ = J.M(G_228, N.hintOnce, ref S[726], "ring-walk", "In at one ring, out of its twin, the same way round. Spells go through too.", 7d);
return default(Val);
}
public static Val Ring_28_sendThrough(Val self, Val b_234, Val A_235, Val q_236, Val kind_237, Val dt_238) { Val G_239 = J.Get(self, N.G, ref S[727]);
Val B_240 = J.GetK(J.Get(self, N.rings, ref S[728]), J.Get(A_235, N.twin, ref S[729]));
Val p_241 = J.M(q_236, N.clone, ref S[730]);
_ = M_fx.burst_22(J.Get(A_235, N.c, ref S[731]), J.O(L21, 14d, J.Get(A_235, N.col, ref S[732]), 4d, 0.4d, 0.35d));
_ = J.M(self, N.carry, ref S[733], A_235, B_240, p_241, J.Get(b_234, N.vel, ref S[734]));
_ = J.M(p_241, N.addScaledVector, ref S[735], J.Get(B_240, N.n, ref S[736]), 0.2d);
Val t_242 = (J.T(J.Get(b_234, N.side, ref S[737])) ? Val.Null : J.M(self, N.aimOut, ref S[738], B_240, kind_237));
if (J.T(t_242)) { if (J.Eq(kind_237, (Val)("fire"))) { double sp_243 = J.N(J.M(J.Get(b_234, N.vel, ref S[739]), N.length, ref S[740]));
_ = J.M(J.M(J.M(J.M(J.Get(b_234, N.vel, ref S[741]), N.copy, ref S[742], t_242), N.sub, ref S[743], p_241), N.normalize, ref S[744]), N.multiplyScalar, ref S[745], sp_243);
} else { double dx_244 = (J.Xn(t_242, ref S[746]) - J.Xn(p_241, ref S[747]));
double dz_245 = (J.Zn(t_242, ref S[748]) - J.Zn(p_241, ref S[749]));
double T_246 = Lib.Max(0.3d, (Lib.Hypot(dx_244, dz_245) / 20d));
_ = J.M(J.Get(b_234, N.vel, ref S[750]), N.set, ref S[751], (dx_244 / T_246), (((J.Yn(t_242, ref S[752]) - J.Yn(p_241, ref S[753])) + ((13d * T_246) * T_246)) / T_246), (dz_245 / T_246));
}
}
_ = J.M(J.M(J.Get(b_234, N.pos, ref S[754]), N.copy, ref S[755], p_241), N.addScaledVector, ref S[756], J.Get(b_234, N.vel, ref S[757]), (-J.N(dt_238)));
_ = J.Set(b_234, N.ringT, ref S[759], J.Get(G_239, N.time, ref S[758]));
_ = J.Set(b_234, N.ringed, ref S[761], ((J.T(out double t58, J.Gn(b_234, N.ringed, ref S[760])) ? t58 : 0d) + 1d));
_ = J.Set(b_234, N.life, ref S[763], Lib.Max(J.Gn(b_234, N.life, ref S[762]), (J.Eq(kind_237, (Val)("fire")) ? 1.2d : 2.5d)));
_ = M_fx.burst_22(J.Get(B_240, N.c, ref S[764]), J.O(L21, 14d, J.Get(A_235, N.col, ref S[765]), 4d, 0.4d, 0.35d));
_ = J.M(G_239, N.hintOnce, ref S[766], "ring-spell", "Your spell went in one ring and out of its twin.", 6d);
return default(Val);
}
public static Val Ring_28_aimOut(Val self, Val B_247, Val kind_248) { Val best_249 = default(Val);
double bs_250 = default(double);
best_249 = Val.Null;
bs_250 = (-1000000000d);
Val take_251(Val p_252) { double dx_253 = (J.Xn(p_252, ref S[767]) - J.Xn(J.Get(B_247, N.c, ref S[768]), ref S[769]));
double dz_254 = (J.Zn(p_252, ref S[770]) - J.Zn(J.Get(B_247, N.c, ref S[771]), ref S[772]));
double d_255 = Lib.Hypot(dx_253, dz_254);
if (((d_255 > 30d) || (d_255 < 0.4d))) { return default(Val);
}
double dot_256 = (((dx_253 * J.Xn(J.Get(B_247, N.n, ref S[773]), ref S[774])) + (dz_254 * J.Zn(J.Get(B_247, N.n, ref S[775]), ref S[776]))) / d_255);
if (((dot_256 < 0.72d) || (Math.Abs((J.Yn(p_252, ref S[780]) - J.Yn(J.Get(B_247, N.c, ref S[781]), ref S[782]))) > ((d_255 * 0.8d) + 2d)))) { return default(Val);
}
double sc_257 = (dot_256 - (d_255 / 60d));
if ((sc_257 > bs_250)) { _ = (bs_250 = sc_257);
_ = (best_249 = J.M(p_252, N.clone, ref S[783]));
}
return default(Val);
}
{ Arr t59 = J.It(J.Get(self, N.wanted, ref S[784])); for (int it59 = 0; it59 < t59.n; it59++) { Val w_258 = t59.a[it59];
{ { Arr t60 = J.It(J.C(w_258, kind_248, B_247)); for (int it60 = 0; it60 < t60.n; it60++) { Val p_259 = t60.a[it60];
{ _ = take_251(p_259);
} } }
} } }
{ Arr t61 = J.It(J.Get(J.Get(self, N.G, ref S[785]), N.gloomlings, ref S[786])); for (int it61 = 0; it61 < t61.n; it61++) { Val g_260 = t61.a[it61];
{ if ((!J.T(J.Get(g_260, N.dead, ref S[787])) && J.Eq(J.Get(g_260, N.isle, ref S[788]), (Val)("ring")))) { _ = take_251(J.M(vA_25, N.set, ref S[789], J.X(J.Get(g_260, N.pos, ref S[790]), ref S[791]), (J.Yn(J.Get(g_260, N.pos, ref S[792]), ref S[793]) + 0.8d), J.Z(J.Get(g_260, N.pos, ref S[794]), ref S[795])));
}
} } }
return best_249;
}
public static Val Ring_28_gustTargets(Val self, Val B_261, Val aim_262) { Val g_265 = default(Val);
Val out_263 = J.A();
bool front_264(Val p_266, double reach_267, double dy_268) { double dx_269 = (J.Xn(p_266, ref S[796]) - J.Xn(J.Get(B_261, N.c, ref S[797]), ref S[798]));
double dz_270 = (J.Zn(p_266, ref S[799]) - J.Zn(J.Get(B_261, N.c, ref S[800]), ref S[801]));
double d_271 = (J.T(out double t62, Lib.Hypot(dx_269, dz_270)) ? t62 : 0.01d);
return (((d_271 < reach_267) && (Math.Abs((J.Yn(p_266, ref S[805]) - J.Yn(J.Get(B_261, N.c, ref S[806]), ref S[807]))) < dy_268)) && ((d_271 < 1.2d) || ((((dx_269 * J.Xn(J.Get(B_261, N.n, ref S[812]), ref S[813])) + (dz_270 * J.Zn(J.Get(B_261, N.n, ref S[814]), ref S[815]))) / d_271) > 0.55d)));
}
{ Arr t63 = J.It(J.Get(self, N.wheels, ref S[816])); for (int it63 = 0; it63 < t63.n; it63++) { Val w_272 = t63.a[it63];
{ if (((!J.T(aim_262) || !J.T(J.Get(w_272, N.spun, ref S[817]))) && front_264(J.Get(w_272, N.pos, ref S[818]), 7d, 3d))) { _ = J.M(out_263, N.push, ref S[819], J.F0((_36) => J.M(self, N.spinWheel, ref S[820], w_272)));
}
} } }
g_265 = (J.NN(out Val t65, J.Get(J.Get(self, N.G, ref S[821]), N.guardians, ref S[822])) && J.NN(out Val t64, J.Get(t65, N.by, ref S[823])) ? J.Get(t64, N.ring, ref S[824]) : default(Val));
if ((J.T((J.NN(out Val t66, g_265) ? J.Get(t66, N.awake, ref S[825]) : default(Val))) && front_264(J.M(g_265, N.hitSphere, ref S[826]), 11d, 4d))) { _ = J.M(out_263, N.push, ref S[827], J.F0((_37) => J.M(g_265, N.windHit, ref S[828], B_261)));
}
if (!J.T(aim_262)) { { Arr t67 = J.It(J.Get(self, N.rings, ref S[829])); for (int it67 = 0; it67 < t67.n; it67++) { Val r_273 = t67.a[it67];
{ if ((((!J.Eq(r_273, B_261) && J.T(J.Get(r_273, N.turn, ref S[830]))) && (J.Gn(r_273, N.turnT, ref S[832]) <= 0d)) && front_264(J.Get(r_273, N.c, ref S[833]), 11d, 5d))) { _ = J.M(out_263, N.push, ref S[834], J.F0((_38) => J.M(self, N.turnRing, ref S[835], r_273)));
}
} } }
{ Arr t68 = J.It(J.Get(J.Get(self, N.G, ref S[836]), N.gloomlings, ref S[837])); for (int it68 = 0; it68 < t68.n; it68++) { Val gl_274 = t68.a[it68];
{ if (((!J.T(J.Get(gl_274, N.dead, ref S[838])) && J.Eq(J.Get(gl_274, N.isle, ref S[839]), (Val)("ring"))) && front_264(J.Get(gl_274, N.pos, ref S[840]), 10d, 4d))) { _ = J.M(out_263, N.push, ref S[841], J.F0((_39) => J.M(gl_274, N.damage, ref S[842], 1d, J.Get(B_261, N.c, ref S[843]), J.Get(self, N.G, ref S[844]), 12d)));
}
} } }
}
return out_263;
}
public static Val Ring_28_gustOut(Val self, Val A_275, Val B_276) { Val G_277 = J.Get(self, N.G, ref S[845]);
Val n_278 = J.Get(B_276, N.n, ref S[846]);
_ = M_fx.burst_22(J.Get(A_275, N.c, ref S[847]), J.O(L21, 16d, 13629183d, 4d, 0.4d, 0.35d));
{ double i_279 = 0d;
for (; (i_279 < 30d); i_279++) { { _ = M_fx.spawn_19(J.M(v3_24, N.set, ref S[848], (J.Xn(J.Get(B_276, N.c, ref S[849]), ref S[850]) + ((Lib.Random() - 0.5d) * J.N(J.Get(J.Get(B_276, N.D, ref S[851]), N.R, ref S[852])))), (J.Yn(J.Get(B_276, N.c, ref S[853]), ref S[854]) + ((Lib.Random() - 0.5d) * J.N(J.Get(J.Get(B_276, N.D, ref S[855]), N.R, ref S[856])))), (J.Zn(J.Get(B_276, N.c, ref S[857]), ref S[858]) + ((Lib.Random() - 0.5d) * J.N(J.Get(J.Get(B_276, N.D, ref S[859]), N.R, ref S[860]))))), J.O(L22, (J.Xn(n_278, ref S[861]) * (12d + (Lib.Random() * 8d))), ((Lib.Random() - 0.5d) * 2d), (J.Zn(n_278, ref S[862]) * (12d + (Lib.Random() * 8d)))), J.O(L23, 13629183d, 0.5d, 0.35d));
} } }
{ Arr t69 = J.It(J.M(self, N.gustTargets, ref S[863], B_276, false)); for (int it69 = 0; it69 < t69.n; it69++) { Val f_280 = t69.a[it69];
{ _ = J.C(f_280);
} } }
_ = J.M(G_277, N.hintOnce, ref S[864], "ring-gust", "The gust went in one ring and out of its twin.", 6d);
return default(Val);
}
public static Val Ring_28_wallHit(Val self, Val pos_281) { { Arr t70 = J.It(J.Get(self, N.courts, ref S[865])); for (int it70 = 0; it70 < t70.n; it70++) { Val ct_282 = t70.a[it70];
{ double d_283 = Lib.Hypot((J.Xn(pos_281, ref S[866]) - J.Xn(J.Get(ct_282, N.c, ref S[867]), ref S[868])), (J.Zn(pos_281, ref S[869]) - J.Zn(J.Get(ct_282, N.c, ref S[870]), ref S[871])));
if ((((Math.Abs((d_283 - J.Gn(ct_282, N.r, ref S[873]))) < 0.7d) && (J.Yn(pos_281, ref S[876]) < J.N(J.Add(J.Get(ct_282, N.top, ref S[877]), (Val)(0.3d))))) && (J.Yn(pos_281, ref S[880]) > (J.N(J.Get(ct_282, N.@base, ref S[881])) - 1d)))) { return (Val)(true);
}
if (((J.T(J.Get(ct_282, N.dome, ref S[882])) && (J.Yn(pos_281, ref S[885]) > J.N(J.Get(ct_282, N.top, ref S[886])))) && (Math.Abs((Lib.Hypot(d_283, (J.Yn(pos_281, ref S[890]) - J.N(J.Get(ct_282, N.top, ref S[891])))) - J.Gn(ct_282, N.r, ref S[892]))) < 0.6d))) { return (Val)(true);
}
} } }
{ Arr t71 = J.It(J.Get(self, N.rings, ref S[893])); for (int it71 = 0; it71 < t71.n; it71++) { Val A_284 = t71.a[it71];
{ if ((J.N(J.Get(A_284, N.sunk, ref S[895])) > 0.5d)) { continue;
}
double w_285 = (((J.Xn(pos_281, ref S[896]) - J.Xn(J.Get(A_284, N.c, ref S[897]), ref S[898])) * J.Xn(J.Get(A_284, N.n, ref S[899]), ref S[900])) + ((J.Zn(pos_281, ref S[901]) - J.Zn(J.Get(A_284, N.c, ref S[902]), ref S[903])) * J.Zn(J.Get(A_284, N.n, ref S[904]), ref S[905])));
double u_286 = (((J.Xn(pos_281, ref S[906]) - J.Xn(J.Get(A_284, N.c, ref S[907]), ref S[908])) * J.Xn(J.Get(A_284, N.rv, ref S[909]), ref S[910])) + ((J.Zn(pos_281, ref S[911]) - J.Zn(J.Get(A_284, N.c, ref S[912]), ref S[913])) * J.Zn(J.Get(A_284, N.rv, ref S[914]), ref S[915])));
if ((((Math.Abs(w_285) < 0.45d) && ((w_285 < 0d) || !J.T(J.M(self, N.open, ref S[916], A_284)))) && (Lib.Hypot(u_286, (J.Yn(pos_281, ref S[922]) - J.Yn(J.Get(A_284, N.c, ref S[923]), ref S[924]))) < J.N(J.Get(J.Get(A_284, N.D, ref S[925]), N.R, ref S[926]))))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Ring_28_fireAt(Val self, Val pos_287, Val r_288) { Val G_289 = J.Get(self, N.G, ref S[927]);
if (!J.Eq(J.Get(G_289, N.level, ref S[928]), (Val)("ring"))) { return (Val)(false);
}
{ Arr t72 = J.It(J.Get(self, N.lamps, ref S[929])); for (int it72 = 0; it72 < t72.n; it72++) { Val l_290 = t72.a[it72];
{ if (((!J.T(J.Get(J.Get(l_290, N.lamp, ref S[930]), N.lit, ref S[931])) && !J.Eq(J.Get(l_290, N.how, ref S[932]), (Val)("wind"))) && (J.N(J.M(J.Get(J.Get(l_290, N.lamp, ref S[936]), N.top, ref S[937]), N.distanceTo, ref S[938], pos_287)) < J.N(J.Add(r_288, (Val)(1.2d)))))) { _ = J.M(self, N.lightLamp, ref S[939], J.Get(l_290, N.i, ref S[940]));
return (Val)(true);
}
} } }
return J.M(self, N.wallHit, ref S[941], pos_287);
}
public static Val Ring_28_waterAt(Val self) { return (Val)(false);
}
public static Val Ring_28_solidHit(Val self, Val pos_291) { return (J.T(out Val t73, (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[942]), N.level, ref S[943]), (Val)("ring")))) ? J.M(self, N.wallHit, ref S[944], pos_291) : t73);
}
public static Val Ring_28_gust(Val self, Val pl_292, Val f_293) { Val G_294 = J.Get(self, N.G, ref S[945]);
if (!J.Eq(J.Get(G_294, N.level, ref S[946]), (Val)("ring"))) { return default(Val);
}
double reach_295 = (J.T((J.NN(out Val t74, J.Get(J.Get(G_294, N.state, ref S[947]), N.evo, ref S[948])) ? J.Get(t74, N.gale, ref S[949]) : default(Val))) ? 15d : 11d);
double py_296 = (J.Yn(J.Get(pl_292, N.pos, ref S[950]), ref S[951]) + 1d);
Val thru_297 = Val.Null;
double td_298 = 1000000000d;
{ Arr t75 = J.It(J.Get(self, N.rings, ref S[952])); for (int it75 = 0; it75 < t75.n; it75++) { Val A_301 = t75.a[it75];
{ if (!J.T(J.M(self, N.open, ref S[953], A_301))) { continue;
}
double dx_302 = (J.Xn(J.Get(A_301, N.c, ref S[954]), ref S[955]) - J.Xn(J.Get(pl_292, N.pos, ref S[956]), ref S[957]));
double dz_303 = (J.Zn(J.Get(A_301, N.c, ref S[958]), ref S[959]) - J.Zn(J.Get(pl_292, N.pos, ref S[960]), ref S[961]));
double d_304 = Lib.Hypot(dx_302, dz_303);
if ((((d_304 > reach_295) || (d_304 < 0.6d)) || (Math.Abs((J.Yn(J.Get(A_301, N.c, ref S[964]), ref S[965]) - py_296)) > 3.5d))) { continue;
}
if ((((-((dx_302 * J.Xn(J.Get(A_301, N.n, ref S[970]), ref S[971])) + (dz_303 * J.Zn(J.Get(A_301, N.n, ref S[972]), ref S[973])))) < (d_304 * 0.5d)) || ((((dx_302 * J.Xn(f_293, ref S[976])) + (dz_303 * J.Zn(f_293, ref S[977]))) / d_304) < 0.85d))) { continue;
}
if ((d_304 < td_298)) { _ = (td_298 = d_304);
_ = (thru_297 = A_301);
}
} } }
if (J.T(thru_297)) { _ = J.M(self, N.gustOut, ref S[978], thru_297, J.GetK(J.Get(self, N.rings, ref S[979]), J.Get(thru_297, N.twin, ref S[980])));
return default(Val);
}
Val best_299 = Val.Null;
double bd_300 = 1000000000d;
{ Arr t76 = J.It(J.Get(self, N.rings, ref S[981])); for (int it76 = 0; it76 < t76.n; it76++) { Val r_305 = t76.a[it76];
{ if ((!J.T(J.Get(r_305, N.turn, ref S[982])) || (J.Gn(r_305, N.turnT, ref S[984]) > 0d))) { continue;
}
double dx_306 = (J.Xn(J.Get(r_305, N.@base, ref S[985]), ref S[986]) - J.Xn(J.Get(pl_292, N.pos, ref S[987]), ref S[988]));
double dz_307 = (J.Zn(J.Get(r_305, N.@base, ref S[989]), ref S[990]) - J.Zn(J.Get(pl_292, N.pos, ref S[991]), ref S[992]));
double d_308 = (J.T(out double t77, Lib.Hypot(dx_306, dz_307)) ? t77 : 0.01d);
if (((((d_308 < reach_295) && (Math.Abs((J.Yn(J.Get(r_305, N.@base, ref S[997]), ref S[998]) - J.Yn(J.Get(pl_292, N.pos, ref S[999]), ref S[1000]))) < 5d)) && ((d_308 < 3d) || ((((dx_306 * J.Xn(f_293, ref S[1003])) + (dz_307 * J.Zn(f_293, ref S[1004]))) / d_308) > 0.5d))) && (d_308 < bd_300))) { _ = (bd_300 = d_308);
_ = (best_299 = r_305);
}
} } }
if (J.T(best_299)) { _ = J.M(self, N.turnRing, ref S[1005], best_299);
}
{ Arr t78 = J.It(J.Get(self, N.wheels, ref S[1006])); for (int it78 = 0; it78 < t78.n; it78++) { Val w_309 = t78.a[it78];
{ double dx_310 = (J.Xn(J.Get(w_309, N.pos, ref S[1007]), ref S[1008]) - J.Xn(J.Get(pl_292, N.pos, ref S[1009]), ref S[1010]));
double dz_311 = (J.Zn(J.Get(w_309, N.pos, ref S[1011]), ref S[1012]) - J.Zn(J.Get(pl_292, N.pos, ref S[1013]), ref S[1014]));
double d_312 = (J.T(out double t79, Lib.Hypot(dx_310, dz_311)) ? t79 : 0.01d);
if ((((d_312 < 5d) && (Math.Abs((J.Yn(J.Get(w_309, N.pos, ref S[1017]), ref S[1018]) - py_296)) < 3d)) && ((d_312 < 1.5d) || ((((dx_310 * J.Xn(f_293, ref S[1021])) + (dz_311 * J.Zn(f_293, ref S[1022]))) / d_312) > 0.4d)))) { _ = J.M(self, N.spinWheel, ref S[1023], w_309);
} else if (((!J.T(J.Get(w_309, N.spun, ref S[1024])) && (d_312 < 9d)) && ((J.Yn(J.Get(w_309, N.pos, ref S[1027]), ref S[1028]) - py_296) > 3d))) { _ = J.M(G_294, N.hintOnce, ref S[1029], "ring-high", "The wind cannot climb that high on its own. A ring could carry it up.", 7d);
}

} } }
return default(Val);
}
public static Val Ring_28_terraAt(Val self, Val t_313) { Val G_314 = J.Get(self, N.G, ref S[1030]);
if (!J.Eq(J.Get(G_314, N.level, ref S[1031]), (Val)("ring"))) { return (Val)(false);
}
{ Arr t80 = J.It(J.Get(self, N.rings, ref S[1032])); for (int it80 = 0; it80 < t80.n; it80++) { Val r_315 = t80.a[it80];
{ if ((((J.T(J.Get(r_315, N.sinkable, ref S[1033])) && (J.N(J.Get(r_315, N.sunk, ref S[1035])) > 0.5d)) && (J.Gn(r_315, N.raiseT, ref S[1037]) <= 0d)) && (Lib.Hypot((J.Xn(t_313, ref S[1044]) - J.Xn(J.Get(r_315, N.@base, ref S[1045]), ref S[1046])), (J.Zn(t_313, ref S[1047]) - J.Zn(J.Get(r_315, N.@base, ref S[1048]), ref S[1049]))) < 3.5d))) { _ = J.M(self, N.raise, ref S[1050], r_315);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Ring_28_targets(Val self, Val consider_316, Val wantFire_317, Val wantWater_318) { Val G_319 = J.Get(self, N.G, ref S[1051]);
if (!J.Eq(J.Get(G_319, N.level, ref S[1052]), (Val)("ring"))) { return default(Val);
}
Val pl_320 = J.Get(G_319, N.player, ref S[1053]);
Val kind_321 = (J.T(wantFire_317) ? (Val)("fire") : (J.T(wantWater_318) ? (Val)("water") : J.Get(J.Get(G_319, N.spells, ref S[1054]), N.kind, ref S[1055])));
if (J.Eq(kind_321, (Val)("terra"))) { { Arr t81 = J.It(J.Get(self, N.rings, ref S[1056])); for (int it81 = 0; it81 < t81.n; it81++) { Val r_322 = t81.a[it81];
{ if (((J.T(J.Get(r_322, N.sinkable, ref S[1057])) && (J.N(J.Get(r_322, N.sunk, ref S[1059])) > 0.5d)) && (J.Gn(r_322, N.raiseT, ref S[1061]) <= 0d))) { _ = J.C(consider_316, J.M(J.Get(r_322, N.@base, ref S[1062]), N.clone, ref S[1063]), 0.5d);
}
} } }
}
if (J.T(wantFire_317)) { { Arr t82 = J.It(J.Get(self, N.lamps, ref S[1064])); for (int it82 = 0; it82 < t82.n; it82++) { Val l_323 = t82.a[it82];
{ if (((!J.T(J.Get(J.Get(l_323, N.lamp, ref S[1065]), N.lit, ref S[1066])) && J.Eq(J.Get(l_323, N.how, ref S[1067]), (Val)("touch"))) && (Math.Abs((J.Yn(J.Get(J.Get(l_323, N.lamp, ref S[1073]), N.top, ref S[1074]), ref S[1075]) - J.Yn(J.Get(pl_320, N.pos, ref S[1076]), ref S[1077]))) < 4d))) { _ = J.C(consider_316, J.M(J.Get(J.Get(l_323, N.lamp, ref S[1078]), N.top, ref S[1079]), N.clone, ref S[1080]), 0.1d);
}
} } }
}
{ Arr t83 = J.It(J.Get(self, N.rings, ref S[1081])); for (int it83 = 0; it83 < t83.n; it83++) { Val A_324 = t83.a[it83];
{ if (!J.T(J.M(self, N.open, ref S[1082], A_324))) { continue;
}
double dx_325 = (J.Xn(J.Get(A_324, N.c, ref S[1083]), ref S[1084]) - J.Xn(J.Get(pl_320, N.pos, ref S[1085]), ref S[1086]));
double dz_326 = (J.Zn(J.Get(A_324, N.c, ref S[1087]), ref S[1088]) - J.Zn(J.Get(pl_320, N.pos, ref S[1089]), ref S[1090]));
double d_327 = Lib.Hypot(dx_325, dz_326);
if (((d_327 < 1d) || ((-((dx_325 * J.Xn(J.Get(A_324, N.n, ref S[1095]), ref S[1096])) + (dz_326 * J.Zn(J.Get(A_324, N.n, ref S[1097]), ref S[1098])))) < (d_327 * 0.5d)))) { continue;
}
Val B_328 = J.GetK(J.Get(self, N.rings, ref S[1099]), J.Get(A_324, N.twin, ref S[1100]));
Val out_329 = (J.Eq(kind_321, (Val)("gale")) ? (Val)((J.Len(J.M(self, N.gustTargets, ref S[1102], B_328, true)) > 0d)) : (J.T(out Val t84, (Val)((J.Eq(kind_321, (Val)("fire")) || J.Eq(kind_321, (Val)("water"))))) ? J.M(self, N.aimOut, ref S[1103], B_328, kind_321) : t84));
if (J.T(out_329)) { _ = J.C(consider_316, J.M(J.Get(A_324, N.c, ref S[1104]), N.clone, ref S[1105]), 0.35d);
}
} } }
return default(Val);
}
public static Val Ring_28_interact(Val self) { return Val.Null;
}
public static Val Ring_28_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1106]), N.map, ref S[1107], J.F1((_50, l_330) => J.Get(l_330, N.lamp, ref S[1108])));
}
public static Val Ring_28_restore(Val self) { Val G_331 = default(Val);
Val S_332 = default(Val);
G_331 = J.Get(self, N.G, ref S[1109]);
S_332 = J.Get(J.Get(G_331, N.state, ref S[1110]), N.ring, ref S[1111]);
_ = J.M(J.Get(self, N.lamps, ref S[1112]), N.forEach, ref S[1113], J.F2((_52, l_333, i_334) => { if (J.T(J.GetK(J.Get(S_332, N.lamps, ref S[1114]), i_334))) { _ = J.M(J.Get(l_333, N.lamp, ref S[1115]), N.light, ref S[1116], G_331, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1117]), N.setProgress, ref S[1118], J.Len(J.M(J.Get(S_332, N.lamps, ref S[1119]), N.filter, ref S[1120], Lib.g_Boolean)));
{ Arr t86 = J.It(J.Get(self, N.wheels, ref S[1121])); for (int it86 = 0; it86 < t86.n; it86++) { Val w_335 = t86.a[it86];
{ if (J.T(J.GetK(J.Get(S_332, N.lamps, ref S[1122]), J.Get(w_335, N.li, ref S[1123])))) { _ = J.Set(w_335, N.spun, ref S[1124], true);
}
} } }
{ Arr t87 = J.It(Lib.Object_entries(J.Get(S_332, N.turns, ref S[1125]))); for (int it87 = 0; it87 < t87.n; it87++) { Val k_336 = J.At(t87.a[it87], 0d);
Val n_337 = J.At(t87.a[it87], 1d);
{ Val r_338 = J.At(J.Get(self, N.rings, ref S[1126]), J.N(k_336));
if (J.T((J.NN(out Val t88, r_338) ? J.Get(t88, N.turn, ref S[1127]) : default(Val)))) { _ = J.Set(r_338, N.yaw, ref S[1129], (J.Gn(r_338, N.yaw, ref S[1128]) + ((J.N(n_337) * Math.PI) / 2d)));
_ = J.M(self, N.place, ref S[1130], r_338);
}
} } }
if (J.T(J.Get(S_332, N.raised, ref S[1131]))) { { Arr t89 = J.It(J.Get(self, N.rings, ref S[1132])); for (int it89 = 0; it89 < t89.n; it89++) { Val r_339 = t89.a[it89];
{ if (J.T(J.Get(r_339, N.sinkable, ref S[1133]))) { _ = J.M(self, N.raise, ref S[1134], r_339, true);
}
} } }
}
return default(Val);
}
public static Val Ring_28_update(Val self, Val dt_340) { Val G_341 = J.Get(self, N.G, ref S[1135]);
_ = J.Set(self, N.t, ref S[1137], J.Add(J.Get(self, N.t, ref S[1136]), dt_340));
_ = J.M(J.Get(self, N.heart, ref S[1138]), N.update, ref S[1139], dt_340, G_341);
{ Arr t90 = J.It(J.Get(self, N.lamps, ref S[1140])); for (int it90 = 0; it90 < t90.n; it90++) { Val l_345 = t90.a[it90];
{ if (J.Is1(out Val t91, J.Get(l_345, N.lamp, ref S[1141])) && J.NN(out Val t92, J.Get(t91, N.update, ref S[1142]))) { _ = J.CS(t92, t91, dt_340, G_341); }
} } }
if (!J.Eq(J.Get(G_341, N.level, ref S[1143]), (Val)("ring"))) { _ = J.Set(self, N.pc, ref S[1144], Val.Null);
return default(Val);
}
{ Arr t93 = J.It(J.Get(self, N.rings, ref S[1145])); for (int it93 = 0; it93 < t93.n; it93++) { Val r_346 = t93.a[it93];
{ if ((J.Gn(r_346, N.turnT, ref S[1147]) > 0d)) { _ = J.Set(r_346, N.turnT, ref S[1149], Lib.Max(0d, (J.Gn(r_346, N.turnT, ref S[1148]) - J.N(dt_340))));
double k_348 = (1d - (J.Gn(r_346, N.turnT, ref S[1150]) / TURN_T_21));
double e_349 = ((k_348 * k_348) * (3d - (2d * k_348)));
_ = J.Set(r_346, N.yaw, ref S[1154], J.Add(J.Get(r_346, N.from, ref S[1151]), (Val)(((J.N(J.Get(r_346, N.to, ref S[1152])) - J.N(J.Get(r_346, N.from, ref S[1153]))) * e_349))));
if ((J.Gn(r_346, N.turnT, ref S[1156]) <= 0d)) { _ = J.Set(r_346, N.yaw, ref S[1159], Lib.Atan2(Lib.Sin(J.N(J.Get(r_346, N.to, ref S[1157]))), Lib.Cos(J.N(J.Get(r_346, N.to, ref S[1158])))));
}
_ = J.M(self, N.place, ref S[1160], r_346);
}
if ((J.Gn(r_346, N.raiseT, ref S[1162]) > 0d)) { _ = J.Set(r_346, N.raiseT, ref S[1164], Lib.Max(0d, (J.Gn(r_346, N.raiseT, ref S[1163]) - J.N(dt_340))));
_ = J.Set(r_346, N.sunk, ref S[1166], (J.Gn(r_346, N.raiseT, ref S[1165]) / RAISE_T_22));
_ = J.M(self, N.place, ref S[1167], r_346);
if ((Lib.Random() < (J.N(dt_340) * 30d))) { _ = M_fx.spawn_19(J.M(v3_24, N.set, ref S[1168], (J.Xn(J.Get(r_346, N.@base, ref S[1169]), ref S[1170]) + ((Lib.Random() - 0.5d) * 5d)), (J.Yn(J.Get(r_346, N.@base, ref S[1171]), ref S[1172]) + 0.3d), (J.Zn(J.Get(r_346, N.@base, ref S[1173]), ref S[1174]) + ((Lib.Random() - 0.5d) * 5d))), J.O(L22, 0d, 3d, 0d), J.O(L23, 11049080d, 0.6d, 0.45d));
}
}
Val op_347 = J.M(self, N.open, ref S[1175], r_346);
_ = J.Set(J.Get(J.Get(r_346, N.film, ref S[1180]), N.material, ref S[1181]), N.opacity, ref S[1182], (J.T(op_347) ? (0.38d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1178])) * 3d)), J.Get(r_346, N.i, ref S[1179])))) * 0.08d)) : 0.1d));
_ = J.M(J.Get(J.Get(r_346, N.glow, ref S[1183]), N.scale, ref S[1184]), N.setScalar, ref S[1185], (J.T(op_347) ? (J.T(J.Get(r_346, N.big, ref S[1186])) ? 4.5d : 2.2d) : 0.01d));
if (((J.T(op_347) && (Lib.Random() < (J.N(dt_340) * (J.T(J.Get(r_346, N.big, ref S[1188])) ? 5d : 2d)))) && (J.N(J.M(J.Get(r_346, N.c, ref S[1193]), N.distanceToSquared, ref S[1194], J.Get(J.Get(G_341, N.player, ref S[1195]), N.pos, ref S[1196]))) < 1600d))) { double a_350 = (Lib.Random() * 6.283d);
double rr_351 = ((Lib.Random() * J.N(J.Get(J.Get(r_346, N.D, ref S[1197]), N.R, ref S[1198]))) * 0.8d);
_ = M_fx.spawn_19(J.M(v3_24, N.set, ref S[1199], (J.Xn(J.Get(r_346, N.c, ref S[1200]), ref S[1201]) + ((J.Xn(J.Get(r_346, N.rv, ref S[1202]), ref S[1203]) * Lib.Cos(a_350)) * rr_351)), (J.Yn(J.Get(r_346, N.c, ref S[1204]), ref S[1205]) + (Lib.Sin(a_350) * rr_351)), (J.Zn(J.Get(r_346, N.c, ref S[1206]), ref S[1207]) + ((J.Zn(J.Get(r_346, N.rv, ref S[1208]), ref S[1209]) * Lib.Cos(a_350)) * rr_351))), J.O(L22, (J.Xn(J.Get(r_346, N.n, ref S[1210]), ref S[1211]) * 1.5d), 0.2d, (J.Zn(J.Get(r_346, N.n, ref S[1212]), ref S[1213]) * 1.5d)), J.O(L23, J.Get(r_346, N.col, ref S[1214]), 1.2d, 0.25d));
}
} } }
{ Arr t95 = J.It(J.Get(self, N.wheels, ref S[1215])); for (int it95 = 0; it95 < t95.n; it95++) { Val w_352 = t95.a[it95];
{ if ((J.N(J.Get(w_352, N.spin, ref S[1217])) > 0d)) { _ = J.Set(w_352, N.spin, ref S[1219], Lib.Max(0d, (J.N(J.Get(w_352, N.spin, ref S[1218])) - J.N(dt_340))));
}
_ = J.Set(J.Tmp(out Val t96, J.Get(J.Get(w_352, N.hub, ref S[1220]), N.rotation, ref S[1221])), N.x, ref S[1226], (J.Xn(t96, ref S[1222]) + (J.N(dt_340) * ((J.N(J.Get(w_352, N.spin, ref S[1224])) > 0d) ? 14d : (J.T(J.Get(w_352, N.spun, ref S[1225])) ? 1.5d : 0d)))));
} } }
Val pl_342 = J.Get(G_341, N.player, ref S[1227]);
Val now_343 = J.M(v3_24, N.set, ref S[1228], J.X(J.Get(pl_342, N.pos, ref S[1229]), ref S[1230]), (J.Yn(J.Get(pl_342, N.pos, ref S[1231]), ref S[1232]) + 0.9d), J.Z(J.Get(pl_342, N.pos, ref S[1233]), ref S[1234]));
if (((J.T(J.Get(self, N.pc, ref S[1235])) && !J.T((J.NN(out Val t97, J.Get(G_341, N.ray, ref S[1236])) ? J.Get(t97, N.riding, ref S[1237]) : default(Val)))) && (J.N(J.M(J.Get(self, N.pc, ref S[1240]), N.distanceTo, ref S[1241], now_343)) < 4d))) { { Arr t98 = J.It(J.Get(self, N.rings, ref S[1242])); for (int it98 = 0; it98 < t98.n; it98++) { Val A_353 = t98.a[it98];
{ if (((J.T(J.Get(A_353, N.big, ref S[1243])) && J.T(J.M(self, N.open, ref S[1244], A_353))) && J.T(J.M(self, N.cross, ref S[1245], A_353, J.Get(self, N.pc, ref S[1246]), now_343, J.Add(J.Get(J.Get(A_353, N.D, ref S[1247]), N.R, ref S[1248]), (Val)(0.1d)))))) { _ = J.M(self, N.walkThrough, ref S[1249], A_353);
break;
}
_ = J.M(self, N.block, ref S[1250], A_353, J.Get(self, N.pc, ref S[1251]), now_343, (!J.T(J.Get(A_353, N.big, ref S[1252])) || !J.T(J.M(self, N.open, ref S[1253], A_353))));
} } }
}
_ = J.Set(self, N.pc, ref S[1262], J.M((J.T(out Val t100, J.Get(self, N.pc, ref S[1254])) ? t100 : (Val)new Three.Vector3()), N.set, ref S[1255], J.X(J.Get(pl_342, N.pos, ref S[1256]), ref S[1257]), (J.Yn(J.Get(pl_342, N.pos, ref S[1258]), ref S[1259]) + 0.9d), J.Z(J.Get(pl_342, N.pos, ref S[1260]), ref S[1261])));
Val sp_344 = J.Get(G_341, N.spells, ref S[1263]);
{ Arr t101 = J.It(J.A(J.A(J.Get(sp_344, N.bolts, ref S[1264]), "fire"), J.A(J.Get(sp_344, N.splashes, ref S[1265]), "water"))); for (int it101 = 0; it101 < t101.n; it101++) { Val list_354 = J.At(t101.a[it101], 0d);
Val kind_355 = J.At(t101.a[it101], 1d);
{ { Arr t102 = J.It(list_354); for (int it102 = 0; it102 < t102.n; it102++) { Val b_356 = t102.a[it102];
{ if ((J.T(J.Get(b_356, N.ringT, ref S[1266])) && ((J.N(J.Get(G_341, N.time, ref S[1269])) - J.N(J.Get(b_356, N.ringT, ref S[1270]))) < 0.05d))) { continue;
}
double gr_357 = (J.Eq(kind_355, (Val)("water")) ? 26d : 0d);
Val p1_358 = J.M(vP_26, N.set, ref S[1271], (J.Xn(J.Get(b_356, N.pos, ref S[1272]), ref S[1273]) + (J.Xn(J.Get(b_356, N.vel, ref S[1274]), ref S[1275]) * J.N(dt_340))), (J.Yn(J.Get(b_356, N.pos, ref S[1276]), ref S[1277]) + ((J.Yn(J.Get(b_356, N.vel, ref S[1278]), ref S[1279]) - (gr_357 * J.N(dt_340))) * J.N(dt_340))), (J.Zn(J.Get(b_356, N.pos, ref S[1280]), ref S[1281]) + (J.Zn(J.Get(b_356, N.vel, ref S[1282]), ref S[1283]) * J.N(dt_340))));
{ Arr t103 = J.It(J.Get(self, N.rings, ref S[1284])); for (int it103 = 0; it103 < t103.n; it103++) { Val A_359 = t103.a[it103];
{ if (!J.T(J.M(self, N.open, ref S[1285], A_359))) { continue;
}
Val h_360 = J.M(self, N.cross, ref S[1286], A_359, J.Get(b_356, N.pos, ref S[1287]), p1_358, (J.N(J.Get(J.Get(A_359, N.D, ref S[1288]), N.R, ref S[1289])) - 0.05d));
if (J.T(h_360)) { _ = J.M(self, N.sendThrough, ref S[1290], b_356, A_359, J.Get(h_360, N.q, ref S[1291]), kind_355, dt_340);
break;
}
} } }
} } }
} } }
{ Arr t104 = J.It(J.Get(self, N.lamps, ref S[1292])); for (int it104 = 0; it104 < t104.n; it104++) { Val l_361 = t104.a[it104];
{ if ((((J.Eq(J.Get(l_361, N.how, ref S[1293]), (Val)("touch")) && !J.T(J.Get(J.Get(l_361, N.lamp, ref S[1294]), N.lit, ref S[1295]))) && (Lib.Hypot((J.Xn(J.Get(pl_342, N.pos, ref S[1304]), ref S[1305]) - J.Xn(J.Get(l_361, N.pos, ref S[1306]), ref S[1307])), (J.Zn(J.Get(pl_342, N.pos, ref S[1308]), ref S[1309]) - J.Zn(J.Get(l_361, N.pos, ref S[1310]), ref S[1311]))) < 2.6d)) && (Math.Abs((J.Yn(J.Get(pl_342, N.pos, ref S[1316]), ref S[1317]) - J.Yn(J.Get(l_361, N.pos, ref S[1318]), ref S[1319]))) < 2.5d))) { _ = J.M(self, N.lightLamp, ref S[1320], J.Get(l_361, N.i, ref S[1321]));
}
} } }
if ((Lib.Random() < (J.N(dt_340) * 3d))) { double a_362 = (Lib.Random() * 6.283d);
double d_363 = (Lib.Random() * 30d);
Val p_364 = J.Get(pl_342, N.pos, ref S[1322]);
_ = M_fx.spawn_19(J.M(v3_24, N.set, ref S[1323], (J.Xn(p_364, ref S[1324]) + (Lib.Cos(a_362) * d_363)), ((J.Yn(p_364, ref S[1325]) + 1d) + (Lib.Random() * 4d)), (J.Zn(p_364, ref S[1326]) + (Lib.Sin(a_362) * d_363))), J.O(L22, 0.4d, 0.3d, 0.2d), J.O(L23, 14207231d, 2.5d, 0.12d));
}
return default(Val);
}
public static Val rotXZ_27(double x_30, double z_31, double a_32) => J.A(((x_30 * Lib.Cos(a_32)) + (z_31 * Lib.Sin(a_32))), (((-x_30) * Lib.Sin(a_32)) + (z_31 * Lib.Cos(a_32))));
public static Val mulberry_29(double seed_365) { double a_366 = default(double);
a_366 = (double)((uint)J.I(seed_365) >> (J.I(0d) & 31));
return J.F0((_56) => { _ = (a_366 = (double)(J.I((a_366 + 1831565813d)) | J.I(0d)));
double t_367 = Lib.Imul((double)(J.I(a_366) ^ J.I((double)((uint)J.I(a_366) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_366)));
_ = (t_367 = (double)(J.I((t_367 + Lib.Imul((double)(J.I(t_367) ^ J.I((double)((uint)J.I(t_367) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_367))))) ^ J.I(t_367)));
return (Val)(((double)((uint)J.I((double)(J.I(t_367) ^ J.I((double)((uint)J.I(t_367) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
}
}
