// Written by unity/tools/translate from src/roll.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_roll {
static readonly Site[] S = new Site[1156];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.color);
static readonly Lit L2 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor);
static readonly Lit L3 = new Lit(N.chock);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L6 = new Lit(N.pos, N.m, N.crack, N.col, N.broken);
static readonly Lit L7 = new Lit(N.i, N.cradle, N.pos, N.vel, N.m, N.state, N.gone, N.air, N.lastSp, N.chockDir, N.chock, N.lane);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.vy);
static readonly Lit L9 = new Lit(N.m, N.pos, N.burnt);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top, N.gate);
static readonly Lit L11 = new Lit(N.pos, N.g, N.cols, N.burnt, N.top);
static readonly Lit L12 = new Lit(N.i, N.pos, N.top, N.g, N.b, N.plat);
static readonly Lit L13 = new Lit(N.i, N.pos, N.face, N.side, N.g, N.disc, N.col, N.lamp, N.swing, N.rung);
static readonly Lit L14 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L15 = new Lit(N.x, N.y, N.z, N.r, N.t, N.m);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L17 = new Lit(N.x, N.z, N.top, N.bottom, N.vx, N.vz, N.vy, N.solid);
static readonly Lit L18 = new Lit(N.x, N.y, N.z);
static readonly Lit L19 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L20 = new Lit(N.color, N.life, N.size);
public static double BR_17;
public static double GRAV_18;
public static double SLOPE_19;
public static double FRIC_20;
public static double DRAG_21;
public static double STATIC_22;
public static double MUD_23;
public static double PUSH_24;
public static double VMAX_25;
public static double RING_26;
public static double HURT_27;
public static double MUD_T_28;
public static Val v3_29;
public static Val AX_30;
public static Val Q_31;
public static readonly Cls Roll_32 = new Cls("Roll");
static Arr kept232;
static Arr kept233;
static Arr kept234;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; BR_17 = default(double); GRAV_18 = default(double); SLOPE_19 = default(double); FRIC_20 = default(double); DRAG_21 = default(double); STATIC_22 = default(double); MUD_23 = default(double); PUSH_24 = default(double); VMAX_25 = default(double); RING_26 = default(double); HURT_27 = default(double); MUD_T_28 = default(double); v3_29 = default(Val); AX_30 = default(Val); Q_31 = default(Val); }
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
BR_17 = 1.5d;
GRAV_18 = 30d;
SLOPE_19 = 16d;
FRIC_20 = 0.6d;
DRAG_21 = 0.08d;
STATIC_22 = 1.6d;
MUD_23 = 16d;
PUSH_24 = 10d;
VMAX_25 = 18d;
RING_26 = 2d;
HURT_27 = 5d;
MUD_T_28 = 12d;
v3_29 = (Val)new Three.Vector3();
AX_30 = (Val)new Three.Vector3();
Q_31 = (Val)new Three.Quaternion();
Roll_32.Setup(default(Val));
Roll_32.ctor = (Fn)J.F1(Roll_32_ctor).o;
Roll_32.Method(N.addBoulder, J.F2(Roll_32_addBoulder));
Roll_32.Method(N.gate, J.F2(Roll_32_gate));
Roll_32.Method(N.addNet, J.F2(Roll_32_addNet));
Roll_32.Method(N.makeGong, J.F3(Roll_32_makeGong));
Roll_32.Method(N.lights, J.F0(Roll_32_lights));
Roll_32.Method(N.restore, J.F0(Roll_32_restore));
Roll_32.Method(N.floor, J.F3(Roll_32_floor));
Roll_32.Method(N.release, J.F1(Roll_32_release));
Roll_32.Method(N.catchIn, J.F3(Roll_32_catchIn));
Roll_32.Method(N.respawn, J.F1(Roll_32_respawn));
Roll_32.Method(N.ring, J.F2(Roll_32_ring));
Roll_32.Method(N.breakDoor, J.F0(Roll_32_breakDoor));
Roll_32.Method(N.mud, J.F3(Roll_32_mud));
Roll_32.Method(N.inMud, J.F1(Roll_32_inMud));
Roll_32.Method(N.fireAt, J.F2(Roll_32_fireAt));
Roll_32.Method(N.waterAt, J.F2(Roll_32_waterAt));
Roll_32.Method(N.gust, J.F2(Roll_32_gust));
Roll_32.Method(N.terraTarget, J.F1(Roll_32_terraTarget));
Roll_32.Method(N.targets, J.F3(Roll_32_targets));
Roll_32.Method(N.solidHit, J.F1(Roll_32_solidHit));
Roll_32.Method(N.interact, J.F0(Roll_32_interact));
Roll_32.Method(N.step, J.F2(Roll_32_step));
Roll_32.Method(N.update, J.F1(Roll_32_update));
return default(Val);
}
public static Val Roll_32_ctor(Val self, Val G_34) { Val s_35 = default(Val);
Val snap_39 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_34);
s_35 = J.Get(G_34, N.scene, ref S[1]);
Val st_36 = J.Get(G_34, N.state, ref S[2]);
_ = J.Set(st_36, N.roll, ref S[4], (J.T(out Val t1, J.Get(st_36, N.roll, ref S[3])) ? t1 : (Val)J.O0()));
Val S_37 = J.Get(st_36, N.roll, ref S[5]);
_ = J.Set(S_37, N.gongs, ref S[7], (J.T(out Val t2, J.Get(S_37, N.gongs, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(S_37, N.nets, ref S[9], (J.T(out Val t3, J.Get(S_37, N.nets, ref S[8])) ? t3 : J.A()));
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.boulders, ref S[11], J.A());
_ = J.Set(self, N.muds, ref S[12], J.A());
_ = J.Set(self, N.gates, ref S[13], J.A());
_ = J.Set(self, N.nets, ref S[14], J.A());
_ = J.Set(self, N.gongs, ref S[15], J.A());
_ = J.Set(self, N.chain, ref S[16], 0d);
_ = J.Set(self, N.decks, ref S[17], J.A());
_ = J.Set(self, N.xg, ref S[18], J.A());
Val lv_38 = J.Set(self, N.lv, ref S[23], J.F1((_2, o_45) => { _ = J.Set(J.Get(o_45, N.userData, ref S[20]), N.level, ref S[21], "roll");
_ = J.M(s_35, N.add, ref S[22], o_45);
return o_45;
}));
_ = J.Set(self, N.rockM, ref S[24], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 9341050d, true))));
_ = J.Set(self, N.darkM, ref S[25], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 5920332d, true))));
_ = J.Set(self, N.woodM, ref S[26], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 8017462d, true))));
_ = J.Set(self, N.bronzeM, ref S[27], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 12618314d, true))));
_ = J.Set(self, N.ropeM, ref S[28], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, 12099696d))));
_ = J.Set(self, N.mudM, ref S[29], (Val)new Three.MeshLambertMaterial(J.O(L2, 4863526d, true, 0.85d, false, true, (-2d))));
_ = J.Set(self, N.bGeo, ref S[30], (Val)new Three.DodecahedronGeometry(BR_17, 1d));
_ = J.Set(self, N.mudG, ref S[31], (Val)new Three.CircleGeometry(2.8d, 18d));
_ = J.M(J.Get(self, N.mudG, ref S[32]), N.rotateX, ref S[33], ((-Math.PI) / 2d));
snap_39 = J.Set(self, N.snap, ref S[38], J.F1((_3, p_46) => { _ = J.Set(p_46, N.y, ref S[37], M_world.groundAt_145(J.Xn(p_46, ref S[34]), J.Zn(p_46, ref S[35]), (J.Yn(p_46, ref S[36]) + 8d)));
return p_46;
}));
_ = J.Set(self, N.y0, ref S[40], J.Y(J.C(snap_39, M_world.P_148((Val)("roll"), 0d, 40d, 0d)), ref S[39]));
Val gong_40(Val p_47, Val face_48) { Val G1_49 = J.M(self, N.makeGong, ref S[41], p_47, face_48, ("roll" + J.S(J.Len(J.Get(self, N.gongs, ref S[42])))));
_ = J.Set(G1_49, N.i, ref S[44], J.Len(J.Get(self, N.gongs, ref S[43])));
_ = J.M(J.Get(self, N.gongs, ref S[45]), N.push, ref S[46], G1_49);
return G1_49;
}
_ = gong_40(J.C(snap_39, M_world.P_148((Val)("roll"), 34d, 0d, 0d)), (Val)new Three.Vector3((-1d), 0d, 0d));
_ = J.M(self, N.gate, ref S[47], J.C(snap_39, M_world.P_148((Val)("roll"), 19d, 0d, 0d)), (Val)new Three.Vector3(1d, 0d, 0d));
_ = J.Set(self, N.east, ref S[49], J.M(self, N.addBoulder, ref S[48], J.C(snap_39, M_world.P_148((Val)("roll"), 8d, 0d, 0d)), J.O(L3, (Val)new Three.Vector3(1d, 0d, 0d))));
{ Val isl_50 = J.M(M_world.ISLANDS_128, N.find, ref S[50], J.F1((_5, i_59) => (Val)(J.Eq(J.Get(i_59, N.id, ref S[51]), (Val)("rollW")))));
Val wC_51 = J.C(snap_39, (Val)new Three.Vector3(J.Get(isl_50, N.cx, ref S[52]), (J.Gn(isl_50, N.cy, ref S[53]) + 4d), J.Get(isl_50, N.cz, ref S[54])));
double z_52 = J.Zn(M_world.P_148((Val)("roll"), 0d, 0d, 0d), ref S[55]);
double ex_53 = J.Xn(M_world.P_148((Val)("roll"), (-30d), 0d, 0d), ref S[56]);
double ey_54 = J.Yn(J.C(snap_39, M_world.P_148((Val)("roll"), (-30d), 0d, 0d)), ref S[57]);
{ double k_60 = 0d;
for (; (k_60 < 200d); k_60++) { { double y_61 = M_world.groundAt_145((ex_53 - 0.5d), z_52, (ey_54 + 2d));
if ((y_61 < (ey_54 - 2.5d))) { break;
}
_ = (ex_53 = (ex_53 - 0.5d));
_ = (ey_54 = y_61);
} } }
double ix_55 = J.Xn(wC_51, ref S[58]);
{ double k_62 = 0d;
for (; (k_62 < 100d); k_62++) { { double y_63 = M_world.groundAt_145((ix_55 + 0.5d), z_52, (J.Yn(wC_51, ref S[59]) + 2d));
if ((y_63 < (J.Yn(wC_51, ref S[61]) - 2.5d))) { break;
}
_ = (ix_55 += 0.5d);
} } }
double gap_56 = (ex_53 - ix_55);
double n_57 = Lib.Max(2d, Math.Ceiling(((gap_56 - 1.2d) / 3.6d)));
double step_58 = ((gap_56 - 1.2d) / n_57);
_ = J.Set(self, N.wEdge, ref S[62], (Val)new Three.Vector3(ex_53, ey_54, z_52));
{ double k_64 = 0d;
for (; (k_64 < n_57); k_64++) { { _ = J.M(self, N.addNet, ref S[63], (Val)new Three.Vector3(((ex_53 - 0.6d) - (step_58 * (k_64 + 0.5d))), (ey_54 + 0.1d), z_52), step_58);
} } }
_ = gong_40(J.C(snap_39, J.M(J.M(wC_51, N.clone, ref S[64]), N.add, ref S[65], J.M(v3_29, N.set, ref S[66], (-3d), 0d, 0d))), (Val)new Three.Vector3(1d, 0d, 0d));
_ = J.Set(self, N.wIslet, ref S[67], wC_51);
_ = J.Set(self, N.west, ref S[71], J.M(J.M(J.A(0d, 1d, 2d, 3d), N.slice, ref S[68], 0d, (n_57 + 1d)), N.map, ref S[69], J.F1((_6, k_65) => J.M(self, N.addBoulder, ref S[70], J.C(snap_39, M_world.P_148((Val)("roll"), ((-38d) + (J.N(k_65) * 3.5d)), 0d, 0d))))));
}
_ = gong_40(J.C(snap_39, M_world.P_148((Val)("roll"), 14d, (-30d), 0d)), (Val)new Three.Vector3((-1d), 0d, 0d));
_ = J.Set(self, N.north, ref S[73], J.M(self, N.addBoulder, ref S[72], J.C(snap_39, M_world.P_148((Val)("roll"), 0d, (-8d), 0d)), J.O(L3, (Val)new Three.Vector3(0d, 0d, (-1d)))));
{ Val H_66 = J.Set(self, N.hutAt, ref S[74], J.C(snap_39, M_world.P_148((Val)("roll"), 0d, 29d, 0d)));
Val g_67 = J.C(lv_38, (Val)new Three.Group());
_ = J.M(J.Get(g_67, N.position, ref S[75]), N.copy, ref S[76], H_66);
Val wall_68 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.7d, 2.9d, 3.6d, 12d, 1d, true), J.Get(self, N.rockM, ref S[77]));
_ = J.Set(J.Get(wall_68, N.position, ref S[79]), N.y, ref S[80], 1.8d);
_ = J.Set(J.Get(wall_68, N.material, ref S[82]), N.side, ref S[83], Three.DoubleSide);
_ = J.M(g_67, N.add, ref S[84], wall_68);
Val roof_69 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(3.3d, 2.2d, 12d), J.Get(self, N.darkM, ref S[85]));
_ = J.Set(J.Get(roof_69, N.position, ref S[87]), N.y, ref S[88], 4.7d);
_ = J.M(g_67, N.add, ref S[89], roof_69);
{ double k_73 = 0d;
for (; (k_73 < 12d); k_73++) { { double a_74 = (((k_73 / 12d) * 6.283d) + (Math.PI / 12d));
if ((Math.Abs(Lib.Atan2(Lib.Sin((a_74 + (Math.PI / 2d))), Lib.Cos((a_74 + (Math.PI / 2d))))) < 0.5d)) { continue;
}
_ = J.M(M_world.colliders_155, N.push, ref S[90], J.O(L4, (J.Xn(H_66, ref S[91]) + (Lib.Cos(a_74) * 2.8d)), (J.Zn(H_66, ref S[92]) + (Lib.Sin(a_74) * 2.8d)), 0.75d, (J.Yn(H_66, ref S[93]) + 3.7d)));
} } }
_ = J.M(J.Get(G_34, N.platforms, ref S[94]), N.push, ref S[95], J.O(L5, J.X(H_66, ref S[96]), J.Z(H_66, ref S[97]), 3.1d, (J.Yn(H_66, ref S[98]) + 3.8d), (J.Yn(H_66, ref S[99]) + 3.3d), true));
Val door_70 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.4d, 3.2d, 0.5d), J.Get(self, N.darkM, ref S[100]));
_ = J.M(J.Get(door_70, N.position, ref S[101]), N.set, ref S[102], 0d, 1.6d, (-2.75d));
_ = J.M(g_67, N.add, ref S[103], door_70);
Val crack_71 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.12d, 2.6d, 0.55d), (Val)new Three.MeshBasicMaterial(J.O(L1, 1709586d)));
_ = J.M(J.Get(crack_71, N.position, ref S[104]), N.set, ref S[105], 0.2d, 1.6d, (-2.76d));
_ = J.Set(J.Get(crack_71, N.rotation, ref S[107]), N.z, ref S[108], 0.4d);
_ = J.M(g_67, N.add, ref S[109], crack_71);
_ = J.Set(self, N.door, ref S[116], J.O(L6, J.M(J.M(H_66, N.clone, ref S[110]), N.add, ref S[111], J.M(v3_29, N.set, ref S[112], 0d, 0d, (-2.75d))), door_70, crack_71, J.O(L4, J.X(H_66, ref S[113]), (J.Zn(H_66, ref S[114]) - 2.75d), 1.3d, (J.Yn(H_66, ref S[115]) + 3.4d)), false));
_ = J.M(M_world.colliders_155, N.push, ref S[117], J.Get(J.Get(self, N.door, ref S[118]), N.col, ref S[119]));
Val Qs_72 = J.Get(G_34, N.quests, ref S[120]);
_ = J.SetK(J.Get(Qs_72, N.blossoms, ref S[125]), "roll-hut", J.New((Val)M_quests.Blossom_17, "roll-hut", "roll", J.M(J.M(H_66, N.clone, ref S[122]), N.setY, ref S[123], (J.Yn(H_66, ref S[124]) + 1d)), s_35));
_ = J.Set(Qs_72, N.all, ref S[127], Lib.Object_values(J.Get(Qs_72, N.blossoms, ref S[126])));
_ = J.Set(self, N.summit, ref S[129], J.M(self, N.addBoulder, ref S[128], J.C(snap_39, M_world.P_148((Val)("roll"), 0d, 2.6d, 0d))));
}
_ = J.Set(self, N.lamps, ref S[133], J.M(J.Get(self, N.gongs, ref S[130]), N.map, ref S[131], J.F1((_7, g_75) => J.Get(g_75, N.lamp, ref S[132]))));
_ = J.Set(self, N.heart, ref S[134], J.New((Val)M_entities.Heart_92, M_world.P_148((Val)("roll"), 0d, (-2d), 0d), s_35, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[135]), N.mat, ref S[136]), N.color, ref S[137]), N.setHex, ref S[138], 14196848d);
Val R_41 = mulberry_33(2833d);
Val keep_42 = J.A(J.A(34d, 0d), J.A(19d, 0d), J.A(8d, 0d), J.A((-30d), 0d), J.A((-36d), 0d), J.A((-40d), 0d), J.A(14d, (-30d)), J.A(0d, (-8d)), J.A(0d, (-30d)), J.A(0d, 29d), J.A(0d, 2d), J.A(0d, 38d), J.A((-22d), 28d), J.A(24d, 26d), J.A(16d, 34d), J.A(20d, 26d), J.A(25d, 21d), J.A(30d, 16d), J.A(32d, 14d));
Val heath_43 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 9067146d, true)));
{ double i_76 = 0d;
for (; (i_76 < 40d); i_76++) { { double lx_79 = default(double);
double lz_80 = default(double);
double a_77 = (J.N(J.C(R_41)) * 6.283d);
double dd_78 = (10d + (J.N(J.C(R_41)) * 32d));
lx_79 = (Lib.Cos(a_77) * dd_78);
lz_80 = (Lib.Sin(a_77) * dd_78);
if ((((J.T(J.M(keep_42, N.some, ref S[139], J.F1((_8, p8_0) => { Val x_83 = J.At(p8_0, 0d);
Val z_84 = J.At(p8_0, 1d);
return (Val)((Lib.Hypot((lx_79 - J.N(x_83)), (lz_80 - J.N(z_84))) < 9d)); }))) || (Math.Abs(lz_80) < 5d)) || (Math.Abs(lx_79) < 5d)) || (((lz_80 < (-24d)) && (lx_79 > (-6d))) && (lx_79 < 30d)))) { continue;
}
Val p_81 = J.C(snap_39, M_world.P_148((Val)("roll"), lx_79, lz_80, 0d));
Val g_82 = J.C(lv_38, (Val)new Three.Group());
_ = J.M(J.Get(g_82, N.position, ref S[140]), N.copy, ref S[141], p_81);
_ = J.Set(J.Get(g_82, N.rotation, ref S[143]), N.y, ref S[144], (J.N(J.C(R_41)) * 6.283d));
if ((J.N(J.C(R_41)) < 0.55d)) { double h_85 = (1.2d + (J.N(J.C(R_41)) * 2.2d));
Val m_86 = (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1d, 0d), ((J.N(J.C(R_41)) < 0.5d) ? J.Get(self, N.rockM, ref S[145]) : J.Get(self, N.darkM, ref S[146])));
_ = J.M(J.Get(m_86, N.scale, ref S[147]), N.set, ref S[148], (1d + (J.N(J.C(R_41)) * 0.6d)), h_85, (1d + (J.N(J.C(R_41)) * 0.6d)));
_ = J.Set(J.Get(m_86, N.position, ref S[150]), N.y, ref S[151], (h_85 * 0.4d));
_ = J.M(g_82, N.add, ref S[152], m_86);
_ = J.M(M_world.colliders_155, N.push, ref S[153], J.O(L4, J.X(p_81, ref S[154]), J.Z(p_81, ref S[155]), 1.1d, (J.Yn(p_81, ref S[156]) + (h_85 * 1.2d))));
} else { { double k_87 = 0d;
for (; (k_87 < 4d); k_87++) { { Val b_88 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((0.45d + (J.N(J.C(R_41)) * 0.25d)), 0d), heath_43);
_ = J.M(J.Get(b_88, N.position, ref S[157]), N.set, ref S[158], ((J.N(J.C(R_41)) - 0.5d) * 2d), 0.25d, ((J.N(J.C(R_41)) - 0.5d) * 2d));
_ = J.Set(J.Get(b_88, N.scale, ref S[160]), N.y, ref S[161], 0.6d);
_ = J.M(g_82, N.add, ref S[162], b_88);
} } }
}
} } }
Val foes_44 = J.M(J.A(J.A(18d, 18d, 0d), J.A((-20d), 14d, 0d), J.A(18d, (-18d), 1d), J.A((-24d), (-16d), 1d), J.A((-12d), 20d, 0d), J.A(30d, 14d, 0d)), N.map, ref S[163], J.F1((_9, p9_0) => { Val x_89 = J.At(p9_0, 0d);
Val z_90 = J.At(p9_0, 1d);
Val k_91 = J.At(p9_0, 2d);
Val g_92 = (J.T(k_91) ? J.New((Val)M_entities.Gloomwing_85, M_world.P_148((Val)("roll"), J.N(x_89), J.N(z_90), 3d), s_35, "roll") : J.New((Val)M_entities.Gloomling_79, M_world.P_148((Val)("roll"), J.N(x_89), J.N(z_90), 0d), s_35, "roll"));
_ = J.Set(J.Get(J.Get(g_92, N.obj, ref S[166]), N.userData, ref S[167]), N.level, ref S[168], "roll");
return g_92;
}));
_ = J.MN(J.Get(G_34, N.gloomlings, ref S[169]), N.push, ref S[170], J.A0().AddAll(foes_44));
return default(Val);
}
public static Val Roll_32_addBoulder(Val self, Val p_93, Val p10_1) { Val o_94 = J.Def(p10_1) ? p10_1 : (Val)J.O0();
Val G_95 = J.Get(self, N.G, ref S[171]);
Val m_96 = J.M(self, N.lv, ref S[172], (Val)new Three.Mesh(J.Get(self, N.bGeo, ref S[173]), J.Get(self, N.rockM, ref S[174])));
_ = J.Set(m_96, N.castShadow, ref S[175], true);
_ = J.M(J.Get(m_96, N.rotation, ref S[176]), N.set, ref S[177], (Lib.Random() * 3d), (Lib.Random() * 3d), 0d);
Val b_97 = J.O(L7, J.Len(J.Get(self, N.boulders, ref S[178])), J.M(p_93, N.clone, ref S[179]), J.M(J.M(p_93, N.clone, ref S[180]), N.setY, ref S[181], (J.Yn(p_93, ref S[182]) + BR_17)), (Val)new Three.Vector3(), m_96, "rest", 0d, false, 0d, (J.T(out Val t14, J.Get(o_94, N.chock, ref S[183])) ? t14 : Val.Null), Val.Null, (J.T(out Val t15, J.Get(o_94, N.lane, ref S[184])) ? t15 : Val.Null));
_ = J.Set(b_97, N.plat, ref S[191], J.O(L8, J.X(p_93, ref S[185]), J.Z(p_93, ref S[186]), 1.15d, (J.Yn(J.Get(b_97, N.pos, ref S[187]), ref S[188]) + (BR_17 * 0.8d)), (J.Yn(J.Get(b_97, N.pos, ref S[189]), ref S[190]) + 0.1d), true, 0d, 0d, 0d));
_ = J.M(J.Get(G_95, N.platforms, ref S[192]), N.push, ref S[193], J.Get(b_97, N.plat, ref S[194]));
if (J.T(J.Get(o_94, N.chock, ref S[195]))) { Val c_98 = J.M(self, N.lv, ref S[196], (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 0.8d, 0.9d), J.Get(self, N.woodM, ref S[197])));
Val cp_99 = J.M(J.M(p_93, N.clone, ref S[198]), N.addScaledVector, ref S[199], J.Get(o_94, N.chock, ref S[200]), (BR_17 + 0.35d));
_ = J.Set(cp_99, N.y, ref S[205], J.Add(J.M(self, N.floor, ref S[201], J.X(cp_99, ref S[202]), J.Z(cp_99, ref S[203]), (J.Yn(p_93, ref S[204]) + 2d)), (Val)(0.35d)));
_ = J.M(J.Get(c_98, N.position, ref S[206]), N.copy, ref S[207], cp_99);
_ = J.Set(J.Get(c_98, N.rotation, ref S[213]), N.y, ref S[214], Lib.Atan2(J.Xn(J.Get(o_94, N.chock, ref S[209]), ref S[210]), J.Zn(J.Get(o_94, N.chock, ref S[211]), ref S[212])));
_ = J.Set(J.Get(c_98, N.rotation, ref S[216]), N.x, ref S[217], (-0.35d));
_ = J.Set(b_97, N.chock, ref S[218], J.O(L9, c_98, cp_99, false));
_ = J.Set(b_97, N.state, ref S[219], "held");
}
_ = J.M(J.Get(m_96, N.position, ref S[220]), N.copy, ref S[221], J.Get(b_97, N.pos, ref S[222]));
_ = J.M(J.Get(self, N.boulders, ref S[223]), N.push, ref S[224], b_97);
return b_97;
}
public static Val Roll_32_gate(Val self, Val p_100, Val dir_101) { Val side_102 = default(Val);
side_102 = (Val)new Three.Vector3((-J.Zn(dir_101, ref S[225])), 0d, J.X(dir_101, ref S[226]));
Val g_103 = J.M(self, N.lv, ref S[227], (Val)new Three.Group());
_ = J.M(J.Get(g_103, N.position, ref S[228]), N.copy, ref S[229], p_100);
_ = J.Set(J.Get(g_103, N.rotation, ref S[233]), N.y, ref S[234], Lib.Atan2(J.Xn(dir_101, ref S[231]), J.Zn(dir_101, ref S[232])));
{ double k_106 = 0d;
for (; (k_106 < 6d); k_106++) { { Val pl_107 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.75d, 2.6d, 0.3d), J.Get(self, N.woodM, ref S[235]));
_ = J.M(J.Get(pl_107, N.position, ref S[236]), N.set, ref S[237], ((-2.1d) + (k_106 * 0.84d)), 1.3d, 0d);
_ = J.Set(J.Get(pl_107, N.rotation, ref S[239]), N.z, ref S[240], (J.T((k_106 % 2d)) ? 0.04d : (-0.03d)));
_ = J.M(g_103, N.add, ref S[241], pl_107);
} } }
{ Arr t20 = (kept232 ??= J.It(J.A(0.7d, 2d))); for (int it20 = 0; it20 < t20.n; it20++) { Val y_108 = t20.a[it20];
{ Val r_109 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(5.2d, 0.25d, 0.35d), J.Get(self, N.woodM, ref S[242]));
_ = J.M(J.Get(r_109, N.position, ref S[243]), N.set, ref S[244], 0d, y_108, 0.12d);
_ = J.M(g_103, N.add, ref S[245], r_109);
} } }
Val cols_104 = J.M(J.A((-1.7d), 0d, 1.7d), N.map, ref S[246], J.F1((_12, o_110) => { Val c_111 = J.O(L10, (J.Xn(p_100, ref S[247]) + (J.Xn(side_102, ref S[248]) * J.N(o_110))), (J.Zn(p_100, ref S[249]) + (J.Zn(side_102, ref S[250]) * J.N(o_110))), 0.9d, (J.Yn(p_100, ref S[251]) + 2.6d), true);
_ = J.M(M_world.colliders_155, N.push, ref S[252], c_111);
return c_111;
}));
Val gt_105 = J.O(L11, p_100, g_103, cols_104, false, J.M(J.M(p_100, N.clone, ref S[253]), N.setY, ref S[254], (J.Yn(p_100, ref S[255]) + 1.4d)));
_ = J.M(J.Get(self, N.gates, ref S[256]), N.push, ref S[257], gt_105);
return gt_105;
}
public static Val Roll_32_addNet(Val self, Val p_112, Val w_113) { Val G_114 = J.Get(self, N.G, ref S[258]);
Val g_115 = J.M(self, N.lv, ref S[259], (Val)new Three.Group());
_ = J.M(J.Get(g_115, N.position, ref S[260]), N.copy, ref S[261], p_112);
Val ring_116 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.5d, 0.09d, 5d, 20d), J.Get(self, N.ropeM, ref S[262]));
_ = J.Set(J.Get(ring_116, N.rotation, ref S[264]), N.x, ref S[265], (Math.PI / 2d));
_ = J.Set(J.Get(ring_116, N.position, ref S[267]), N.y, ref S[268], ((-BR_17) - 0.1d));
_ = J.M(g_115, N.add, ref S[269], ring_116);
{ double k_118 = 0d;
for (; (k_118 < 4d); k_118++) { { double a_119 = (((k_118 * Math.PI) / 2d) + (Math.PI / 4d));
Val l_120 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.05d, 0.05d, (BR_17 + 0.3d), 4d), J.Get(self, N.ropeM, ref S[270]));
_ = J.M(J.Get(l_120, N.position, ref S[271]), N.set, ref S[272], (Lib.Cos(a_119) * 1.2d), ((-BR_17) / 2d), (Lib.Sin(a_119) * 1.2d));
_ = J.Set(J.Get(l_120, N.rotation, ref S[274]), N.z, ref S[275], (Lib.Cos(a_119) * 0.4d));
_ = J.Set(J.Get(l_120, N.rotation, ref S[277]), N.x, ref S[278], ((-Lib.Sin(a_119)) * 0.4d));
_ = J.M(g_115, N.add, ref S[279], l_120);
} } }
{ Arr t25 = (kept233 ??= J.It(J.A((-1d), 1d))); for (int it25 = 0; it25 < t25.n; it25++) { Val e_121 = t25.a[it25];
{ Val rope_122 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.06d, J.Add(w_113, (Val)(0.4d)), 4d), J.Get(self, N.ropeM, ref S[280]));
_ = J.Set(J.Get(rope_122, N.rotation, ref S[282]), N.z, ref S[283], (Math.PI / 2d));
_ = J.M(J.Get(rope_122, N.position, ref S[284]), N.set, ref S[285], 0d, (-0.05d), (J.N(e_121) * 1.6d));
_ = J.M(g_115, N.add, ref S[286], rope_122);
} } }
Val n_117 = J.O(L12, J.Len(J.Get(self, N.nets, ref S[287])), p_112, J.Y(p_112, ref S[288]), g_115, Val.Null, J.O(L5, J.X(p_112, ref S[289]), J.Z(p_112, ref S[290]), 1.9d, J.Y(p_112, ref S[291]), (J.Yn(p_112, ref S[292]) - 0.4d), false));
_ = J.M(J.Get(G_114, N.platforms, ref S[293]), N.push, ref S[294], J.Get(n_117, N.plat, ref S[295]));
_ = J.M(J.Get(self, N.nets, ref S[296]), N.push, ref S[297], n_117);
return n_117;
}
public static Val Roll_32_makeGong(Val self, Val p_123, Val face_124, Val id_125) { Val s_126 = J.Get(J.Get(self, N.G, ref S[298]), N.scene, ref S[299]);
Val lv_127 = J.Get(self, N.lv, ref S[300]);
Val g_128 = J.C(lv_127, (Val)new Three.Group());
_ = J.M(J.Get(g_128, N.position, ref S[301]), N.copy, ref S[302], p_123);
_ = J.Set(J.Get(g_128, N.rotation, ref S[306]), N.y, ref S[307], Lib.Atan2(J.Xn(face_124, ref S[304]), J.Zn(face_124, ref S[305])));
Val side_129 = (Val)new Three.Vector3(J.Z(face_124, ref S[308]), 0d, (-J.Xn(face_124, ref S[309])));
{ Arr t28 = (kept234 ??= J.It(J.A((-1d), 1d))); for (int it28 = 0; it28 < t28.n; it28++) { Val e_135 = t28.a[it28];
{ Val post_136 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.35d, 4.4d, 0.35d), J.Get(self, N.woodM, ref S[310]));
_ = J.M(J.Get(post_136, N.position, ref S[311]), N.set, ref S[312], (J.N(e_135) * 1.9d), 2.2d, 0d);
_ = J.M(g_128, N.add, ref S[313], post_136);
} } }
Val bar_130 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(4.3d, 0.35d, 0.4d), J.Get(self, N.woodM, ref S[314]));
_ = J.Set(J.Get(bar_130, N.position, ref S[316]), N.y, ref S[317], 4.3d);
_ = J.M(g_128, N.add, ref S[318], bar_130);
Val disc_131 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 1.5d, 0.18d, 24d), J.Get(self, N.bronzeM, ref S[319]));
_ = J.Set(J.Get(disc_131, N.rotation, ref S[321]), N.x, ref S[322], (Math.PI / 2d));
_ = J.Set(J.Get(disc_131, N.position, ref S[324]), N.y, ref S[325], 2.4d);
_ = J.M(g_128, N.add, ref S[326], disc_131);
Val boss_132 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.4d, 10d, 8d), J.Get(self, N.bronzeM, ref S[327]));
_ = J.M(J.Get(boss_132, N.position, ref S[328]), N.set, ref S[329], 0d, 2.4d, 0.12d);
_ = J.M(g_128, N.add, ref S[330], boss_132);
Val col_133 = J.O(L4, J.X(p_123, ref S[331]), J.Z(p_123, ref S[332]), 1.3d, (J.Yn(p_123, ref S[333]) + 4.4d));
_ = J.M(M_world.colliders_155, N.push, ref S[334], col_133);
Val lamp_134 = J.New((Val)M_entities.Brazier_59, id_125, J.M(J.M(p_123, N.clone, ref S[335]), N.setY, ref S[336], (J.Yn(p_123, ref S[337]) + 4.5d)), s_126);
_ = J.Set(J.Get(J.Get(lamp_134, N.obj, ref S[340]), N.userData, ref S[341]), N.level, ref S[342], "roll");
return J.O(L13, (-1d), p_123, J.M(face_124, N.clone, ref S[343]), side_129, g_128, disc_131, col_133, lamp_134, 0d, false);
}
public static Val Roll_32_lights(Val self) { return J.Get(self, N.lamps, ref S[344]);
}
public static Val Roll_32_restore(Val self) { Val G_137 = default(Val);
Val S_138 = default(Val);
G_137 = J.Get(self, N.G, ref S[345]);
S_138 = J.Get(J.Get(G_137, N.state, ref S[346]), N.roll, ref S[347]);
_ = J.M(J.Get(self, N.gongs, ref S[348]), N.forEach, ref S[349], J.F2((_17, g_140, i_141) => { if (J.T(J.GetK(J.Get(S_138, N.gongs, ref S[350]), i_141))) { _ = J.Set(g_140, N.rung, ref S[351], true);
_ = J.M(J.Get(g_140, N.lamp, ref S[352]), N.light, ref S[353], G_137, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[354]), N.setProgress, ref S[355], J.Len(J.M(J.Get(S_138, N.gongs, ref S[356]), N.filter, ref S[357], Lib.g_Boolean)));
double k_139 = 0d;
{ Arr t33 = J.It(J.Get(self, N.nets, ref S[358])); for (int it33 = 0; it33 < t33.n; it33++) { Val n_142 = t33.a[it33];
{ if (J.T(J.GetK(J.Get(S_138, N.nets, ref S[359]), J.Get(n_142, N.i, ref S[360])))) { Val b_143 = J.At(J.Get(self, N.west, ref S[361]), k_139++);
if (J.T(b_143)) { _ = J.M(self, N.catchIn, ref S[362], b_143, n_142, true);
}
}
} } }
return default(Val);
}
public static Val Roll_32_floor(Val self, Val x_144, Val z_145, Val y_146) { Val f_147 = (Val)(Lib.Max(M_world.groundAt_145(J.N(x_144), J.N(z_145), J.N(J.Add(y_146, (Val)(1d)))), M_world.rampAt_157(J.N(x_144), J.N(z_145), J.N(J.Add(y_146, (Val)(0.3d))))));
{ Arr t34 = J.It(J.Get(self, N.nets, ref S[363])); for (int it34 = 0; it34 < t34.n; it34++) { Val n_148 = t34.a[it34];
{ if (((J.T(J.Get(n_148, N.b, ref S[364])) && (Lib.Hypot((J.N(x_144) - J.Xn(J.Get(n_148, N.pos, ref S[369]), ref S[370])), (J.N(z_145) - J.Zn(J.Get(n_148, N.pos, ref S[371]), ref S[372]))) < 2.5d)) && J.Gt(J.Get(n_148, N.top, ref S[374]), f_147))) { _ = (f_147 = J.Get(n_148, N.top, ref S[375]));
}
} } }
{ Arr t35 = J.It(J.Get(self, N.decks, ref S[376])); for (int it35 = 0; it35 < t35.n; it35++) { Val d_149 = t35.a[it35];
{ if (((((Math.Pow((J.N(x_144) - J.Xn(d_149, ref S[381])), 2d) + Math.Pow((J.N(z_145) - J.Zn(d_149, ref S[382])), 2d)) < (J.Gn(d_149, N.r, ref S[383]) * J.Gn(d_149, N.r, ref S[384]))) && J.Le(J.Get(d_149, N.top, ref S[386]), J.Add(y_146, (Val)(1d)))) && J.Gt(J.Get(d_149, N.top, ref S[388]), f_147))) { _ = (f_147 = J.Get(d_149, N.top, ref S[389]));
}
} } }
return f_147;
}
public static Val Roll_32_release(Val self, Val b_150) { if (!J.Eq(J.Get(b_150, N.state, ref S[390]), (Val)("held"))) { return default(Val);
}
_ = J.Set(b_150, N.state, ref S[391], "rest");
if (J.T(J.Get(b_150, N.chock, ref S[392]))) { _ = J.Set(J.Get(b_150, N.chock, ref S[394]), N.burnt, ref S[395], true);
_ = J.Set(J.Get(J.Get(b_150, N.chock, ref S[398]), N.m, ref S[399]), N.visible, ref S[400], false);
_ = M_fx.burst_22(J.Get(J.Get(b_150, N.chock, ref S[401]), N.pos, ref S[402]), J.O(L14, 30d, 16751168d, 5d, 0.7d, 0.45d, 2d));
}
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[403]), N.hintOnce, ref S[404], "roll-chock", "The chock burns away, and the boulder starts to roll.", 6d);
return default(Val);
}
public static Val Roll_32_catchIn(Val self, Val b_151, Val n_152, Val quiet_153) { Val S_154 = J.Get(J.Get(J.Get(self, N.G, ref S[405]), N.state, ref S[406]), N.roll, ref S[407]);
_ = J.Set(n_152, N.b, ref S[408], b_151);
_ = J.Set(b_151, N.state, ref S[409], "net");
_ = J.M(J.Get(b_151, N.vel, ref S[410]), N.set, ref S[411], 0d, 0d, 0d);
_ = J.M(J.Get(b_151, N.pos, ref S[412]), N.set, ref S[413], J.X(J.Get(n_152, N.pos, ref S[414]), ref S[415]), ((J.N(J.Get(n_152, N.top, ref S[416])) - BR_17) + 0.15d), J.Z(J.Get(n_152, N.pos, ref S[417]), ref S[418]));
_ = J.Set(J.Get(n_152, N.plat, ref S[420]), N.solid, ref S[421], true);
_ = J.Set(J.Get(n_152, N.plat, ref S[424]), N.top, ref S[425], J.Get(n_152, N.top, ref S[423]));
_ = J.Set(J.Get(b_151, N.plat, ref S[427]), N.solid, ref S[428], false);
_ = J.SetK(J.Get(S_154, N.nets, ref S[431]), J.Get(n_152, N.i, ref S[430]), 1d);
_ = J.M(J.Get(J.Get(b_151, N.m, ref S[432]), N.position, ref S[433]), N.copy, ref S[434], J.Get(b_151, N.pos, ref S[435]));
if (J.T(quiet_153)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 200d);
_ = J.M(J.Get(self, N.G, ref S[436]), N.shake, ref S[437], 0.3d);
_ = M_fx.burst_22(J.M(J.M(J.Get(b_151, N.pos, ref S[438]), N.clone, ref S[439]), N.setY, ref S[440], J.Get(n_152, N.top, ref S[441])), J.O(L14, 30d, 12099696d, 5d, 0.6d, 0.45d, 2d));
_ = J.M(J.Get(self, N.G, ref S[442]), N.hintOnce, ref S[443], "roll-net", "The net holds it, flush with the edge: a stepping stone. Boulders roll over it too.", 7d);
_ = J.M(J.Get(self, N.G, ref S[444]), N.save, ref S[445]);
return default(Val);
}
public static Val Roll_32_respawn(Val self, Val b_155) { _ = J.Set(b_155, N.state, ref S[447], (J.T(J.Get(b_155, N.chock, ref S[446])) ? "held" : "rest"));
_ = J.M(J.M(J.Get(b_155, N.pos, ref S[448]), N.copy, ref S[449], J.Get(b_155, N.cradle, ref S[450])), N.setY, ref S[451], (J.Yn(J.Get(b_155, N.cradle, ref S[452]), ref S[453]) + BR_17));
_ = J.M(J.Get(b_155, N.vel, ref S[454]), N.set, ref S[455], 0d, 0d, 0d);
_ = J.Set(J.Get(b_155, N.m, ref S[457]), N.visible, ref S[458], true);
_ = J.M(J.Get(J.Get(b_155, N.m, ref S[459]), N.scale, ref S[460]), N.setScalar, ref S[461], 0.2d);
_ = J.Set(J.Get(b_155, N.plat, ref S[463]), N.solid, ref S[464], true);
if (J.T(J.Get(b_155, N.chock, ref S[465]))) { _ = J.Set(J.Get(b_155, N.chock, ref S[467]), N.burnt, ref S[468], false);
_ = J.Set(J.Get(J.Get(b_155, N.chock, ref S[471]), N.m, ref S[472]), N.visible, ref S[473], true);
}
_ = M_fx.burst_22(J.Get(b_155, N.pos, ref S[474]), J.O(L14, 24d, 13156528d, 4d, 0.6d, 0.5d, 2d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
return default(Val);
}
public static Val Roll_32_ring(Val self, Val gg_156, Val b_157) { Val G_158 = J.Get(self, N.G, ref S[475]);
Val S_159 = J.Get(J.Get(G_158, N.state, ref S[476]), N.roll, ref S[477]);
_ = J.Set(gg_156, N.swing, ref S[478], 1d);
_ = M_audio.sfx_20((Val)("gong"), default(Val));
_ = M_input.rumble_8(0.9d, 0.7d, 300d);
_ = J.M(G_158, N.shake, ref S[479], 0.5d);
_ = M_fx.burst_22(J.M(J.M(J.Get(gg_156, N.disc, ref S[480]), N.getWorldPosition, ref S[481], v3_29), N.clone, ref S[482]), J.O(L14, 60d, 16765072d, 9d, 1d, 0.5d, 2d));
if (J.T(J.Get(gg_156, N.onRing, ref S[483]))) { if (!J.T(J.Get(gg_156, N.rung, ref S[484]))) { _ = J.Set(gg_156, N.rung, ref S[485], true);
_ = J.M(J.Get(gg_156, N.lamp, ref S[486]), N.light, ref S[487], G_158, true);
_ = J.M(gg_156, N.onRing, ref S[488], b_157);
}
return default(Val);
}
if (J.Eq(J.Get(J.Get(G_158, N.player, ref S[489]), N.standingOn, ref S[490]), J.Get(b_157, N.plat, ref S[491]))) { _ = J.Set(self, N.rodeIn, ref S[493], J.Get(G_158, N.time, ref S[492]));
}
if (J.T(J.Get(gg_156, N.rung, ref S[494]))) { return default(Val);
}
_ = J.Set(gg_156, N.rung, ref S[495], true);
_ = J.SetK(J.Get(S_159, N.gongs, ref S[498]), J.Get(gg_156, N.i, ref S[497]), 1d);
_ = J.M(J.Get(gg_156, N.lamp, ref S[499]), N.light, ref S[500], G_158, true);
double n_160 = J.Len(J.M(J.Get(S_159, N.gongs, ref S[501]), N.filter, ref S[502], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[503]), N.setProgress, ref S[504], n_160);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
if ((n_160 < 3d)) { _ = J.M(J.Get(G_158, N.ui, ref S[505]), N.banner, ref S[506], "a gong rings out", string.Concat(J.S(n_160), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_158, N.ui, ref S[507]), N.objective, ref S[508], string.Concat("Ring the three gongs of Tumbledown &nbsp; ", J.S(n_160), " / 3"), 9d);
} else { _ = J.M(J.Get(G_158, N.ui, ref S[509]), N.banner, ref S[510], "all three ring", "The Roll Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_158, N.ui, ref S[511]), N.objective, ref S[512], "Wake the Roll Heart", 14d);
}
_ = J.M(G_158, N.save, ref S[513]);
return default(Val);
}
public static Val Roll_32_breakDoor(Val self) { Val D_161 = J.Get(self, N.door, ref S[514]);
Val G_162 = J.Get(self, N.G, ref S[515]);
if (J.T(J.Get(D_161, N.broken, ref S[516]))) { return default(Val);
}
_ = J.Set(D_161, N.broken, ref S[517], true);
_ = J.Set(J.Get(D_161, N.m, ref S[522]), N.visible, ref S[523], J.Set(J.Get(D_161, N.crack, ref S[520]), N.visible, ref S[521], false));
double k_163 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[524], J.Get(D_161, N.col, ref S[525])));
if ((k_163 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[526], k_163, 1d);
}
_ = M_fx.burst_22(J.M(J.M(J.Get(D_161, N.pos, ref S[527]), N.clone, ref S[528]), N.setY, ref S[529], (J.Yn(J.Get(D_161, N.pos, ref S[530]), ref S[531]) + 1.6d)), J.O(L14, 70d, 9341050d, 9d, 1d, 0.6d, 3d));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_input.rumble_8(1d, 0.8d, 400d);
_ = J.M(G_162, N.shake, ref S[532], 0.7d);
if (J.Is1(out Val t49, J.Get(G_162, N.quests, ref S[533])) && J.NN(out Val t50, J.Get(t49, N.solve, ref S[534]))) { _ = J.CS(t50, t49, "roll-hut", false); }
_ = J.M(J.Get(G_162, N.ui, ref S[535]), N.hint, ref S[536], "The door bursts. Something grows inside.", 5d);
return default(Val);
}
public static Val Roll_32_mud(Val self, Val x_164, Val z_165, Val p24_2) { Val yRef_166 = J.Def(p24_2) ? p24_2 : (Val)(1000000000d);
Val G_167 = J.Get(self, N.G, ref S[537]);
Val y_168 = J.M(self, N.floor, ref S[538], x_164, z_165, yRef_166);
if (J.Eq(y_168, (Val)((-double.PositiveInfinity)))) { return default(Val);
}
if ((J.Len(J.Get(self, N.muds, ref S[540])) >= 4d)) { Val o_170 = J.M(J.Get(self, N.muds, ref S[541]), N.shift, ref S[542]);
_ = J.M(J.Get(G_167, N.scene, ref S[543]), N.remove, ref S[544], J.Get(o_170, N.m, ref S[545]));
}
Val m_169 = J.M(self, N.lv, ref S[546], (Val)new Three.Mesh(J.Get(self, N.mudG, ref S[547]), J.Get(self, N.mudM, ref S[548])));
_ = J.M(J.Get(m_169, N.position, ref S[549]), N.set, ref S[550], x_164, J.Add(y_168, (Val)(0.06d)), z_165);
_ = J.M(J.Get(self, N.muds, ref S[551]), N.push, ref S[552], J.O(L15, x_164, y_168, z_165, 2.8d, MUD_T_28, m_169));
_ = J.M(G_167, N.hintOnce, ref S[553], "roll-mud", "Water makes mud here. A boulder that rolls into it stops dead.", 6d);
return default(Val);
}
public static Val Roll_32_inMud(Val self, Val p_171) { return J.M(J.Get(self, N.muds, ref S[554]), N.some, ref S[555], J.F1((_26, u_172) => (Val)((((J.N(J.Get(u_172, N.t, ref S[557])) > 0.5d) && (Math.Abs((J.Yn(p_171, ref S[560]) - J.Yn(u_172, ref S[561]))) < 3.2d)) && (Lib.Hypot((J.Xn(p_171, ref S[567]) - J.Xn(u_172, ref S[568])), (J.Zn(p_171, ref S[569]) - J.Zn(u_172, ref S[570]))) < J.Gn(u_172, N.r, ref S[571]))))));
}
public static Val Roll_32_fireAt(Val self, Val pos_173, Val r_174) { Val G_175 = J.Get(self, N.G, ref S[572]);
if (!J.Eq(J.Get(G_175, N.level, ref S[573]), (Val)("roll"))) { return (Val)(false);
}
bool hit_176 = false;
{ Arr t52 = J.It(J.Get(self, N.boulders, ref S[574])); for (int it52 = 0; it52 < t52.n; it52++) { Val b_177 = t52.a[it52];
{ if ((((J.Eq(J.Get(b_177, N.state, ref S[575]), (Val)("held")) && J.T(J.Get(b_177, N.chock, ref S[576]))) && !J.T(J.Get(J.Get(b_177, N.chock, ref S[577]), N.burnt, ref S[578]))) && (J.N(J.M(J.Get(J.Get(b_177, N.chock, ref S[582]), N.pos, ref S[583]), N.distanceTo, ref S[584], pos_173)) < J.N(J.Add(r_174, (Val)(1.3d)))))) { _ = J.M(self, N.release, ref S[585], b_177);
_ = (hit_176 = true);
}
} } }
{ Arr t53 = J.It(J.Get(self, N.gates, ref S[586])); for (int it53 = 0; it53 < t53.n; it53++) { Val gt_178 = t53.a[it53];
{ if ((!J.T(J.Get(gt_178, N.burnt, ref S[587])) && (J.N(J.M(J.Get(gt_178, N.top, ref S[590]), N.distanceTo, ref S[591], pos_173)) < J.N(J.Add(r_174, (Val)(2.6d)))))) { _ = J.Set(gt_178, N.burnt, ref S[592], true);
_ = J.Set(J.Get(gt_178, N.g, ref S[594]), N.visible, ref S[595], false);
{ Arr t55 = J.It(J.Get(gt_178, N.cols, ref S[596])); for (int it55 = 0; it55 < t55.n; it55++) { Val c_179 = t55.a[it55];
{ double k_180 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[597], c_179));
if ((k_180 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[598], k_180, 1d);
}
} } }
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.Get(gt_178, N.top, ref S[599]), J.O(L14, 60d, 16751168d, 7d, 1d, 0.5d, 3d));
_ = (hit_176 = true);
}
} } }
{ Arr t56 = J.It(J.Get(self, N.muds, ref S[600])); for (int it56 = 0; it56 < t56.n; it56++) { Val u_181 = t56.a[it56];
{ if (((Lib.Hypot((J.Xn(pos_173, ref S[606]) - J.Xn(u_181, ref S[607])), (J.Zn(pos_173, ref S[608]) - J.Zn(u_181, ref S[609]))) < J.N(J.Add(J.Get(u_181, N.r, ref S[610]), r_174))) && (Math.Abs((J.Yn(pos_173, ref S[615]) - J.Yn(J.Get(J.Get(u_181, N.m, ref S[616]), N.position, ref S[617]), ref S[618]))) < 2d))) { _ = J.Set(u_181, N.t, ref S[620], Lib.Min(J.N(J.Get(u_181, N.t, ref S[619])), 0.6d));
}
} } }
return (Val)(hit_176);
}
public static Val Roll_32_waterAt(Val self, Val pos_182, Val r_183) { Val G_184 = J.Get(self, N.G, ref S[621]);
if (!J.Eq(J.Get(G_184, N.level, ref S[622]), (Val)("roll"))) { return (Val)(false);
}
Val gy_185 = J.M(self, N.floor, ref S[623], J.X(pos_182, ref S[624]), J.Z(pos_182, ref S[625]), (J.Yn(pos_182, ref S[626]) + 1d));
if (((J.Yn(pos_182, ref S[628]) - J.N(gy_185)) < 3.4d)) { _ = J.M(self, N.mud, ref S[629], J.X(pos_182, ref S[630]), J.Z(pos_182, ref S[631]), (J.Yn(pos_182, ref S[632]) + 1d));
}
return (Val)(false);
}
public static Val Roll_32_gust(Val self, Val pl_186, Val f_187) { Val G_188 = J.Get(self, N.G, ref S[633]);
if (!J.Eq(J.Get(G_188, N.level, ref S[634]), (Val)("roll"))) { return default(Val);
}
Val best_189 = Val.Null;
double bd_190 = 1000000000d;
{ Arr t57 = J.It(J.Get(self, N.boulders, ref S[635])); for (int it57 = 0; it57 < t57.n; it57++) { Val b_199 = t57.a[it57];
{ if ((J.Eq(J.Get(b_199, N.state, ref S[636]), (Val)("net")) || J.Eq(J.Get(b_199, N.state, ref S[637]), (Val)("gone")))) { continue;
}
bool riding_200 = J.Eq(J.Get(pl_186, N.standingOn, ref S[638]), J.Get(b_199, N.plat, ref S[639]));
double dx_201 = (J.Xn(J.Get(b_199, N.pos, ref S[640]), ref S[641]) - J.Xn(J.Get(pl_186, N.pos, ref S[642]), ref S[643]));
double dz_202 = (J.Zn(J.Get(b_199, N.pos, ref S[644]), ref S[645]) - J.Zn(J.Get(pl_186, N.pos, ref S[646]), ref S[647]));
double d_203 = (riding_200 ? (-1d) : Lib.Hypot(dx_201, dz_202));
if ((!riding_200 && !(((d_203 < 12d) && (Math.Abs((J.Yn(J.Get(b_199, N.pos, ref S[652]), ref S[653]) - J.Yn(J.Get(pl_186, N.pos, ref S[654]), ref S[655]))) < 5d)) && ((((dx_201 * J.Xn(f_187, ref S[658])) + (dz_202 * J.Zn(f_187, ref S[659]))) / Lib.Max(d_203, 0.01d)) > 0.55d)))) { continue;
}
if ((d_203 < bd_190)) { _ = (bd_190 = d_203);
_ = (best_189 = b_199);
}
} } }
Val b_191 = best_189;
if (!J.T(b_191)) { return default(Val);
}
if (J.Eq(J.Get(b_191, N.state, ref S[660]), (Val)("held"))) { _ = J.M(G_188, N.hintOnce, ref S[661], "roll-held", "A wooden chock holds this one. Burn it.", 6d);
return default(Val);
}
bool riding_192 = (bd_190 < 0d);
double dx_193 = (J.Xn(J.Get(b_191, N.pos, ref S[662]), ref S[663]) - J.Xn(J.Get(pl_186, N.pos, ref S[664]), ref S[665]));
double dz_194 = (J.Zn(J.Get(b_191, N.pos, ref S[666]), ref S[667]) - J.Zn(J.Get(pl_186, N.pos, ref S[668]), ref S[669]));
double d_195 = Lib.Max(Lib.Hypot(dx_193, dz_194), 0.01d);
{ double i_204 = (J.Len(J.Get(self, N.muds, ref S[670])) - 1d);
for (; (i_204 >= 0d); i_204--) { { Val u_205 = J.At(J.Get(self, N.muds, ref S[671]), i_204);
if ((Lib.Hypot((J.Xn(J.Get(b_191, N.pos, ref S[679]), ref S[680]) - J.Xn(u_205, ref S[681])), (J.Zn(J.Get(b_191, N.pos, ref S[682]), ref S[683]) - J.Zn(u_205, ref S[684]))) < (J.Gn(u_205, N.r, ref S[685]) + 0.5d))) { _ = J.Set(u_205, N.t, ref S[687], Lib.Min(J.N(J.Get(u_205, N.t, ref S[686])), 0.4d));
}
} } }
double ux_196 = (riding_192 ? J.Xn(f_187, ref S[688]) : ((J.Xn(f_187, ref S[689]) * 0.45d) + ((dx_193 / d_195) * 0.55d)));
double uz_197 = (riding_192 ? J.Zn(f_187, ref S[690]) : ((J.Zn(f_187, ref S[691]) * 0.45d) + ((dz_194 / d_195) * 0.55d)));
double ul_198 = (J.T(out double t58, Lib.Hypot(ux_196, uz_197)) ? t58 : 1d);
_ = J.Set(b_191, N.state, ref S[692], "rest");
_ = J.Set(J.Get(b_191, N.vel, ref S[694]), N.x, ref S[695], ((ux_196 / ul_198) * PUSH_24));
_ = J.Set(J.Get(b_191, N.vel, ref S[697]), N.z, ref S[698], ((uz_197 / ul_198) * PUSH_24));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.Get(b_191, N.pos, ref S[699]), J.O(L16, 14d, 14215408d, 4d, 0.4d, 0.4d));
return default(Val);
}
public static Val Roll_32_terraTarget(Val self, Val b_206) { double sp_207 = Lib.Hypot(J.Xn(J.Get(b_206, N.vel, ref S[700]), ref S[701]), J.Zn(J.Get(b_206, N.vel, ref S[702]), ref S[703]));
return J.M(J.M(J.M(J.Get(b_206, N.pos, ref S[704]), N.clone, ref S[705]), N.addScaledVector, ref S[706], J.M(v3_29, N.set, ref S[707], (J.Xn(J.Get(b_206, N.vel, ref S[708]), ref S[709]) / sp_207), 0d, (J.Zn(J.Get(b_206, N.vel, ref S[710]), ref S[711]) / sp_207)), Lib.Min(6d, (2.5d + (sp_207 * 0.3d)))), N.setY, ref S[712], (J.Yn(J.Get(b_206, N.pos, ref S[713]), ref S[714]) - BR_17));
}
public static Val Roll_32_targets(Val self, Val consider_208, Val wantFire_209, Val wantWater_210) { Val G_211 = J.Get(self, N.G, ref S[715]);
if (!J.Eq(J.Get(G_211, N.level, ref S[716]), (Val)("roll"))) { return default(Val);
}
Val rolling_212 = J.M(J.Get(self, N.boulders, ref S[717]), N.filter, ref S[718], J.F1((_32, b_213) => (Val)(((J.Eq(J.Get(b_213, N.state, ref S[719]), (Val)("rest")) && (Lib.Hypot(J.Xn(J.Get(b_213, N.vel, ref S[724]), ref S[725]), J.Zn(J.Get(b_213, N.vel, ref S[726]), ref S[727])) > 2.5d)) && !J.T(J.Get(b_213, N.air, ref S[728]))))));
if (J.Eq(J.Get(J.Get(G_211, N.spells, ref S[729]), N.kind, ref S[730]), (Val)("terra"))) { { Arr t62 = J.It(rolling_212); for (int it62 = 0; it62 < t62.n; it62++) { Val b_214 = t62.a[it62];
{ _ = J.C(consider_208, J.M(self, N.terraTarget, ref S[731], b_214), 0.45d);
} } }
}
if (J.T(wantWater_210)) { { Arr t63 = J.It(rolling_212); for (int it63 = 0; it63 < t63.n; it63++) { Val b_215 = t63.a[it63];
{ _ = J.C(consider_208, J.M(J.M(J.Get(b_215, N.pos, ref S[732]), N.clone, ref S[733]), N.addScaledVector, ref S[734], J.Get(b_215, N.vel, ref S[735]), 0.3d), 0.35d);
} } }
}
if (J.T(wantFire_209)) { { Arr t64 = J.It(J.Get(self, N.boulders, ref S[736])); for (int it64 = 0; it64 < t64.n; it64++) { Val b_216 = t64.a[it64];
{ if (((J.Eq(J.Get(b_216, N.state, ref S[737]), (Val)("held")) && J.T(J.Get(b_216, N.chock, ref S[738]))) && !J.T(J.Get(J.Get(b_216, N.chock, ref S[739]), N.burnt, ref S[740])))) { _ = J.C(consider_208, J.Get(J.Get(b_216, N.chock, ref S[741]), N.pos, ref S[742]), 0.3d);
}
} } }
{ Arr t65 = J.It(J.Get(self, N.gates, ref S[743])); for (int it65 = 0; it65 < t65.n; it65++) { Val gt_217 = t65.a[it65];
{ if (!J.T(J.Get(gt_217, N.burnt, ref S[744]))) { _ = J.C(consider_208, J.Get(gt_217, N.top, ref S[745]), 0.25d);
}
} } }
}
return default(Val);
}
public static Val Roll_32_solidHit(Val self, Val pos_218) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[746]), N.level, ref S[747]), (Val)("roll"))) { return (Val)(false);
}
return J.M(J.Get(self, N.boulders, ref S[748]), N.some, ref S[749], J.F1((_34, b_219) => (Val)((!J.Eq(J.Get(b_219, N.state, ref S[750]), (Val)("gone")) && (J.N(J.M(J.Get(b_219, N.pos, ref S[753]), N.distanceTo, ref S[754], pos_218)) < (BR_17 + 0.3d))))));
}
public static Val Roll_32_interact(Val self) { return Val.Null;
}
public static Val Roll_32_step(Val self, Val b_220, Val dt_221) { Val p_223 = default(Val);
Val fl_228 = default(Val);
Val G_222 = J.Get(self, N.G, ref S[755]);
p_223 = J.Get(b_220, N.pos, ref S[756]);
Val v_224 = J.Get(b_220, N.vel, ref S[757]);
if (J.Eq(J.Get(b_220, N.state, ref S[758]), (Val)("gone"))) { if ((J.Set(b_220, N.gone, ref S[762], (J.N(J.Get(b_220, N.gone, ref S[761])) - J.N(dt_221))) <= 0d)) { _ = J.M(self, N.respawn, ref S[763], b_220);
}
return default(Val);
}
if ((J.Xn(J.Get(J.Get(b_220, N.m, ref S[767]), N.scale, ref S[768]), ref S[769]) < 1d)) { _ = J.M(J.Get(J.Get(b_220, N.m, ref S[770]), N.scale, ref S[771]), N.setScalar, ref S[772], Lib.Min(1d, (J.Xn(J.Get(J.Get(b_220, N.m, ref S[773]), N.scale, ref S[774]), ref S[775]) + (J.N(dt_221) * 3d))));
}
if ((J.Eq(J.Get(b_220, N.state, ref S[776]), (Val)("held")) || J.Eq(J.Get(b_220, N.state, ref S[777]), (Val)("net")))) { _ = J.Set(J.Get(b_220, N.plat, ref S[785]), N.vx, ref S[786], J.Set(J.Get(b_220, N.plat, ref S[783]), N.vz, ref S[784], J.Set(J.Get(b_220, N.plat, ref S[781]), N.vy, ref S[782], 0d)));
return default(Val);
}
double ox_225 = J.Xn(p_223, ref S[787]);
double oz_226 = J.Zn(p_223, ref S[788]);
double oy_227 = J.Yn(p_223, ref S[789]);
fl_228 = J.M(self, N.floor, ref S[790], J.X(p_223, ref S[791]), J.Z(p_223, ref S[792]), J.Y(p_223, ref S[793]));
if ((((J.Yn(p_223, ref S[795]) - BR_17) > J.N(J.Add(fl_228, (Val)(0.08d)))) || (J.Yn(v_224, ref S[797]) > 0.01d))) { _ = J.Set(v_224, N.y, ref S[799], (J.Yn(v_224, ref S[798]) - (GRAV_18 * J.N(dt_221))));
_ = J.Set(b_220, N.air, ref S[800], true);
} else { _ = J.Set(b_220, N.air, ref S[801], false);
_ = J.Set(v_224, N.y, ref S[802], 0d);
_ = J.Set(p_223, N.y, ref S[803], J.Add(fl_228, (Val)(BR_17)));
double e_237 = 0.7d;
Val sl_238(double x_245, double z_246) { Val y_247 = J.M(self, N.floor, ref S[804], x_245, z_246, J.Y(p_223, ref S[805]));
return (J.Eq(y_247, (Val)((-double.PositiveInfinity))) ? (Val)((J.N(fl_228) - 1.2d)) : y_247);
}
double gx_239 = ((J.N(sl_238((J.Xn(p_223, ref S[806]) + e_237), J.Zn(p_223, ref S[807]))) - J.N(sl_238((J.Xn(p_223, ref S[808]) - e_237), J.Zn(p_223, ref S[809])))) / (2d * e_237));
double gz_240 = ((J.N(sl_238(J.Xn(p_223, ref S[810]), (J.Zn(p_223, ref S[811]) + e_237))) - J.N(sl_238(J.Xn(p_223, ref S[812]), (J.Zn(p_223, ref S[813]) - e_237)))) / (2d * e_237));
_ = (gx_239 = Lib.Max((-1d), Lib.Min(1d, gx_239)));
_ = (gz_240 = Lib.Max((-1d), Lib.Min(1d, gz_240)));
double ax_241 = ((-SLOPE_19) * gx_239);
double az_242 = ((-SLOPE_19) * gz_240);
double sp_243 = Lib.Hypot(J.Xn(v_224, ref S[814]), J.Zn(v_224, ref S[815]));
Val mud_244 = J.M(self, N.inMud, ref S[816], p_223);
if (((sp_243 < 0.4d) && ((Lib.Hypot(ax_241, az_242) < STATIC_22) || J.T(mud_244)))) { _ = J.Set(v_224, N.x, ref S[818], J.Set(v_224, N.z, ref S[817], 0d));
} else { _ = J.Set(v_224, N.x, ref S[820], (J.Xn(v_224, ref S[819]) + (ax_241 * J.N(dt_221))));
_ = J.Set(v_224, N.z, ref S[822], (J.Zn(v_224, ref S[821]) + (az_242 * J.N(dt_221))));
double s2_248 = Lib.Hypot(J.Xn(v_224, ref S[823]), J.Zn(v_224, ref S[824]));
double ns_249 = Lib.Max(0d, Lib.Min(VMAX_25, (s2_248 - (((J.T(mud_244) ? MUD_23 : FRIC_20) + (DRAG_21 * s2_248)) * J.N(dt_221)))));
if ((s2_248 > 0.0001d)) { _ = J.Set(v_224, N.x, ref S[826], (J.Xn(v_224, ref S[825]) * (ns_249 / s2_248)));
_ = J.Set(v_224, N.z, ref S[828], (J.Zn(v_224, ref S[827]) * (ns_249 / s2_248)));
}
}
}
_ = J.M(p_223, N.addScaledVector, ref S[829], v_224, dt_221);
Val f2_229 = J.M(self, N.floor, ref S[830], J.X(p_223, ref S[831]), J.Z(p_223, ref S[832]), (J.Yn(p_223, ref S[833]) + 0.6d));
if ((((J.Yn(p_223, ref S[835]) - BR_17) < J.N(f2_229)) && ((J.N(f2_229) - (J.Yn(p_223, ref S[837]) - BR_17)) < 1.4d))) { if ((J.Yn(v_224, ref S[839]) < (-10d))) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_222, N.shake, ref S[840], Lib.Min(0.5d, ((-J.Yn(v_224, ref S[841])) * 0.02d)));
}
_ = J.Set(p_223, N.y, ref S[842], J.Add(f2_229, (Val)(BR_17)));
if ((J.Yn(v_224, ref S[844]) < 0d)) { _ = J.Set(v_224, N.y, ref S[845], 0d);
}
}
if (((J.T(J.Get(b_220, N.air, ref S[846])) && (J.Yn(v_224, ref S[848]) < 0d)) && J.Eq(J.Get(b_220, N.lane, ref S[849]), Val.Null))) { { Arr t70 = J.It(J.Get(self, N.nets, ref S[850])); for (int it70 = 0; it70 < t70.n; it70++) { Val n_250 = t70.a[it70];
{ if ((((!J.T(J.Get(n_250, N.b, ref S[851])) && (Lib.Hypot((J.Xn(p_223, ref S[858]) - J.Xn(J.Get(n_250, N.pos, ref S[859]), ref S[860])), (J.Zn(p_223, ref S[861]) - J.Zn(J.Get(n_250, N.pos, ref S[862]), ref S[863]))) < 2.5d)) && (J.Yn(p_223, ref S[866]) < J.N(J.Add(J.Get(n_250, N.top, ref S[867]), (Val)(1d))))) && (J.Yn(p_223, ref S[870]) > ((J.N(J.Get(n_250, N.top, ref S[871])) - BR_17) - 4d)))) { _ = J.M(self, N.catchIn, ref S[872], b_220, n_250);
return default(Val);
}
} } }
}
double sp0_230 = Lib.Hypot(J.Xn(v_224, ref S[873]), J.Zn(v_224, ref S[874]));
{ Arr t71 = J.It(J.Get(self, N.walls, ref S[875])); for (int it71 = 0; it71 < t71.n; it71++) { Val c_251 = t71.a[it71];
{ if (((J.T(J.Get(c_251, N.camOnly, ref S[876])) || ((J.Yn(p_223, ref S[879]) - (BR_17 * 0.6d)) > J.N(J.Get(c_251, N.top, ref S[880])))) || ((J.Yn(p_223, ref S[883]) + BR_17) < J.N((J.NN(out Val t73, J.Get(c_251, N.bottom, ref S[884])) ? t73 : (Val)((-1000000000d))))))) { continue;
}
double dx_252 = (J.Xn(p_223, ref S[885]) - J.Xn(c_251, ref S[886]));
double dz_253 = (J.Zn(p_223, ref S[887]) - J.Zn(c_251, ref S[888]));
double rr_254 = (J.Gn(c_251, N.r, ref S[889]) + (BR_17 * 0.85d));
double d_255 = Lib.Hypot(dx_252, dz_253);
if (((d_255 >= rr_254) || (d_255 < 0.0001d))) { continue;
}
double nx_256 = (dx_252 / d_255);
double nz_257 = (dz_253 / d_255);
double vn_258 = ((J.Xn(v_224, ref S[890]) * nx_256) + (J.Zn(v_224, ref S[891]) * nz_257));
_ = J.Set(p_223, N.x, ref S[893], (J.Xn(c_251, ref S[892]) + (nx_256 * rr_254)));
_ = J.Set(p_223, N.z, ref S[895], (J.Zn(c_251, ref S[894]) + (nz_257 * rr_254)));
if ((vn_258 < 0d)) { Val gg_259 = (J.T(out Val t74, J.M(J.Get(self, N.gongs, ref S[896]), N.find, ref S[897], J.F1((_38, g_260) => (Val)(J.Eq(J.Get(g_260, N.col, ref S[898]), c_251))))) ? t74 : J.M(J.Get(self, N.xg, ref S[899]), N.find, ref S[900], J.F1((_39, g_261) => (Val)(J.Eq(J.Get(g_261, N.col, ref S[901]), c_251)))));
if ((J.T(gg_259) && (sp0_230 > RING_26))) { _ = J.M(self, N.ring, ref S[902], gg_259, b_220);
} else if ((J.Eq(c_251, J.Get(J.Get(self, N.door, ref S[903]), N.col, ref S[904])) && (sp0_230 > 5d))) { _ = J.M(self, N.breakDoor, ref S[905]);
} else if (((-vn_258) > 4d)) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_222, N.shake, ref S[906], 0.2d);
}


_ = J.Set(v_224, N.x, ref S[908], (J.Xn(v_224, ref S[907]) - ((1.35d * vn_258) * nx_256)));
_ = J.Set(v_224, N.z, ref S[910], (J.Zn(v_224, ref S[909]) - ((1.35d * vn_258) * nz_257)));
}
} } }
{ Arr t75 = J.It(J.Get(J.Get(G_222, N.spells, ref S[911]), N.pillars, ref S[912])); for (int it75 = 0; it75 < t75.n; it75++) { Val q_262 = t75.a[it75];
{ if (((J.Gn(q_262, N.life, ref S[914]) <= 0d) || (J.N(J.Get(q_262, N.top, ref S[917])) < (J.Yn(p_223, ref S[918]) - (BR_17 * 0.5d))))) { continue;
}
double dx_263 = (J.Xn(p_223, ref S[919]) - J.Xn(q_262, ref S[920]));
double dz_264 = (J.Zn(p_223, ref S[921]) - J.Zn(q_262, ref S[922]));
double rr_265 = (J.Gn(q_262, N.r, ref S[923]) + (BR_17 * 0.9d));
double d_266 = Lib.Hypot(dx_263, dz_264);
if (((d_266 >= rr_265) || (d_266 < 0.0001d))) { continue;
}
double nx_267 = (dx_263 / d_266);
double nz_268 = (dz_264 / d_266);
double vn_269 = ((J.Xn(v_224, ref S[924]) * nx_267) + (J.Zn(v_224, ref S[925]) * nz_268));
_ = J.Set(p_223, N.x, ref S[927], (J.Xn(q_262, ref S[926]) + (nx_267 * rr_265)));
_ = J.Set(p_223, N.z, ref S[929], (J.Zn(q_262, ref S[928]) + (nz_268 * rr_265)));
if ((vn_269 < 0d)) { _ = J.Set(v_224, N.x, ref S[931], (J.Xn(v_224, ref S[930]) - ((1.15d * vn_269) * nx_267)));
_ = J.Set(v_224, N.z, ref S[933], (J.Zn(v_224, ref S[932]) - ((1.15d * vn_269) * nz_268)));
_ = J.Set(v_224, N.x, ref S[935], (J.Xn(v_224, ref S[934]) * 0.5d));
_ = J.Set(v_224, N.z, ref S[937], (J.Zn(v_224, ref S[936]) * 0.5d));
if (((-vn_269) > 3d)) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_222, N.hintOnce, ref S[938], "roll-pillar", "A Terra pillar stops a boulder like a wall.", 6d);
}
}
} } }
{ Arr t76 = J.It(J.Get(self, N.boulders, ref S[939])); for (int it76 = 0; it76 < t76.n; it76++) { Val o_270 = t76.a[it76];
{ if (((J.Eq(o_270, b_220) || J.Eq(J.Get(o_270, N.state, ref S[940]), (Val)("gone"))) || J.Eq(J.Get(o_270, N.state, ref S[941]), (Val)("net")))) { continue;
}
double dx_271 = (J.Xn(p_223, ref S[942]) - J.Xn(J.Get(o_270, N.pos, ref S[943]), ref S[944]));
double dz_272 = (J.Zn(p_223, ref S[945]) - J.Zn(J.Get(o_270, N.pos, ref S[946]), ref S[947]));
double dy_273 = (J.Yn(p_223, ref S[948]) - J.Yn(J.Get(o_270, N.pos, ref S[949]), ref S[950]));
double d_274 = Lib.Hypot(dx_271, dz_272, dy_273);
double rr_275 = (2d * BR_17);
if (((d_274 >= rr_275) || (d_274 < 0.0001d))) { continue;
}
double nx_276 = (dx_271 / d_274);
double nz_277 = (dz_272 / d_274);
double push_278 = ((rr_275 - d_274) / 2d);
_ = J.Set(p_223, N.x, ref S[952], (J.Xn(p_223, ref S[951]) + (nx_276 * push_278)));
_ = J.Set(p_223, N.z, ref S[954], (J.Zn(p_223, ref S[953]) + (nz_277 * push_278)));
if (!J.Eq(J.Get(o_270, N.state, ref S[955]), (Val)("held"))) { _ = J.Set(J.Tmp(out Val t77, J.Get(o_270, N.pos, ref S[956])), N.x, ref S[958], (J.Xn(t77, ref S[957]) - (nx_276 * push_278)));
_ = J.Set(J.Tmp(out Val t78, J.Get(o_270, N.pos, ref S[959])), N.z, ref S[961], (J.Zn(t78, ref S[960]) - (nz_277 * push_278)));
}
double rel_279 = (((J.Xn(v_224, ref S[962]) - J.Xn(J.Get(o_270, N.vel, ref S[963]), ref S[964])) * nx_276) + ((J.Zn(v_224, ref S[965]) - J.Zn(J.Get(o_270, N.vel, ref S[966]), ref S[967])) * nz_277));
if ((rel_279 < 0d)) { if (J.Eq(J.Get(o_270, N.state, ref S[968]), (Val)("held"))) { _ = J.Set(v_224, N.x, ref S[970], (J.Xn(v_224, ref S[969]) - ((1.4d * rel_279) * nx_276)));
_ = J.Set(v_224, N.z, ref S[972], (J.Zn(v_224, ref S[971]) - ((1.4d * rel_279) * nz_277)));
} else { _ = J.Set(v_224, N.x, ref S[974], (J.Xn(v_224, ref S[973]) - (rel_279 * nx_276)));
_ = J.Set(v_224, N.z, ref S[976], (J.Zn(v_224, ref S[975]) - (rel_279 * nz_277)));
_ = J.Set(J.Tmp(out Val t79, J.Get(o_270, N.vel, ref S[977])), N.x, ref S[979], (J.Xn(t79, ref S[978]) + (rel_279 * nx_276)));
_ = J.Set(J.Tmp(out Val t80, J.Get(o_270, N.vel, ref S[980])), N.z, ref S[982], (J.Zn(t80, ref S[981]) + (rel_279 * nz_277)));
if (J.Eq(J.Get(o_270, N.state, ref S[983]), (Val)("rest"))) { _ = J.Set(o_270, N.state, ref S[984], "rest");
}
}
if (((-rel_279) > 3d)) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
}
}
} } }
if ((J.Yn(p_223, ref S[987]) < (J.Gn(self, N.y0, ref S[988]) - 30d))) { _ = J.Set(b_220, N.state, ref S[989], "gone");
_ = J.Set(b_220, N.gone, ref S[990], 2.5d);
_ = J.Set(J.Get(b_220, N.m, ref S[992]), N.visible, ref S[993], false);
_ = J.Set(J.Get(b_220, N.plat, ref S[995]), N.solid, ref S[996], false);
return default(Val);
}
double sp_231 = Lib.Hypot(J.Xn(v_224, ref S[997]), J.Zn(v_224, ref S[998]));
Val pl_232 = J.Get(G_222, N.player, ref S[999]);
bool riding_233 = J.Eq(J.Get(pl_232, N.standingOn, ref S[1000]), J.Get(b_220, N.plat, ref S[1001]));
if (((sp_231 > HURT_27) && !riding_233)) { double d_280 = Lib.Hypot((J.Xn(J.Get(pl_232, N.pos, ref S[1002]), ref S[1003]) - J.Xn(p_223, ref S[1004])), (J.Zn(J.Get(pl_232, N.pos, ref S[1005]), ref S[1006]) - J.Zn(p_223, ref S[1007])));
if ((((d_280 < (BR_17 + 0.55d)) && (J.Yn(J.Get(pl_232, N.pos, ref S[1011]), ref S[1012]) > ((J.Yn(p_223, ref S[1013]) - BR_17) - 1.6d))) && (J.Yn(J.Get(pl_232, N.pos, ref S[1017]), ref S[1018]) < (J.Yn(p_223, ref S[1019]) + (BR_17 * 0.55d))))) { _ = J.M(pl_232, N.hurt, ref S[1020], p_223, G_222);
}
{ Arr t83 = J.It(J.Get(G_222, N.gloomlings, ref S[1021])); for (int it83 = 0; it83 < t83.n; it83++) { Val g_281 = t83.a[it83];
{ if ((((!J.T(J.Get(g_281, N.dead, ref S[1022])) && J.Eq(J.Get(g_281, N.isle, ref S[1023]), (Val)("roll"))) && (Lib.Hypot((J.Xn(J.Get(g_281, N.pos, ref S[1030]), ref S[1031]) - J.Xn(p_223, ref S[1032])), (J.Zn(J.Get(g_281, N.pos, ref S[1033]), ref S[1034]) - J.Zn(p_223, ref S[1035]))) < (BR_17 + 0.7d))) && (Math.Abs(((J.Yn(J.Get(g_281, N.pos, ref S[1039]), ref S[1040]) + 0.6d) - J.Yn(p_223, ref S[1041]))) < (BR_17 + 0.8d)))) { _ = J.M(g_281, N.damage, ref S[1042], 2d, p_223, G_222, 12d, true);
}
} } }
}
double mx_234 = (J.Xn(p_223, ref S[1043]) - ox_225);
double mz_235 = (J.Zn(p_223, ref S[1044]) - oz_226);
double dist_236 = Lib.Hypot(mx_234, mz_235);
if (((dist_236 > 0.0001d) && !J.T(J.Get(b_220, N.air, ref S[1045])))) { _ = J.M(J.M(AX_30, N.set, ref S[1046], mz_235, 0d, (-mx_234)), N.normalize, ref S[1047]);
_ = J.M(Q_31, N.setFromAxisAngle, ref S[1048], AX_30, (dist_236 / BR_17));
_ = J.M(J.Get(J.Get(b_220, N.m, ref S[1049]), N.quaternion, ref S[1050]), N.premultiply, ref S[1051], Q_31);
}
_ = J.M(J.Get(J.Get(b_220, N.m, ref S[1052]), N.position, ref S[1053]), N.copy, ref S[1054], p_223);
_ = Lib.Object_assign(J.Get(b_220, N.plat, ref S[1055]), J.O(L17, J.X(p_223, ref S[1056]), J.Z(p_223, ref S[1057]), (J.Yn(p_223, ref S[1058]) + (BR_17 * 0.8d)), (J.Yn(p_223, ref S[1059]) + 0.1d), J.X(v_224, ref S[1060]), J.Z(v_224, ref S[1061]), ((J.Yn(p_223, ref S[1062]) - oy_227) / Lib.Max(J.N(dt_221), 0.001d)), true));
if ((((sp_231 > 4d) && !J.T(J.Get(b_220, N.air, ref S[1063]))) && (Lib.Random() < ((J.N(dt_221) * sp_231) * 1.5d)))) { _ = M_fx.spawn_19(J.M(v3_29, N.set, ref S[1064], J.X(p_223, ref S[1065]), ((J.Yn(p_223, ref S[1066]) - BR_17) + 0.2d), J.Z(p_223, ref S[1067])), J.O(L18, (((-J.Xn(v_224, ref S[1068])) * 0.15d) + (Lib.Random() - 0.5d)), 1.5d, (((-J.Zn(v_224, ref S[1069])) * 0.15d) + (Lib.Random() - 0.5d))), J.O(L19, 11049080d, 0.5d, 0.3d, 6d));
}
_ = J.Set(b_220, N.lastSp, ref S[1070], sp_231);
return default(Val);
}
public static Val Roll_32_update(Val self, Val dt_282) { Val G_283 = J.Get(self, N.G, ref S[1071]);
_ = J.Set(self, N.t, ref S[1073], J.Add(J.Get(self, N.t, ref S[1072]), dt_282));
_ = J.M(J.Get(self, N.heart, ref S[1074]), N.update, ref S[1075], dt_282, G_283);
{ Arr t84 = J.It(J.Get(self, N.lamps, ref S[1076])); for (int it84 = 0; it84 < t84.n; it84++) { Val l_288 = t84.a[it84];
{ if (J.NN(out Val t85, J.Get(l_288, N.update, ref S[1077]))) { _ = J.CS(t85, l_288, dt_282, G_283); }
} } }
{ Arr t86 = J.It(J.Get(self, N.xg, ref S[1078])); for (int it86 = 0; it86 < t86.n; it86++) { Val l_289 = t86.a[it86];
{ if (J.Is1(out Val t87, J.Get(l_289, N.lamp, ref S[1079])) && J.NN(out Val t88, J.Get(t87, N.update, ref S[1080]))) { _ = J.CS(t88, t87, dt_282, G_283); }
} } }
{ Arr t89 = J.It((Val)J.A0().AddAll(J.Get(self, N.gongs, ref S[1081])).AddAll(J.Get(self, N.xg, ref S[1082]))); for (int it89 = 0; it89 < t89.n; it89++) { Val gg_290 = t89.a[it89];
{ if ((J.N(J.Get(gg_290, N.swing, ref S[1084])) > 0d)) { _ = J.Set(gg_290, N.swing, ref S[1086], Lib.Max(0d, (J.N(J.Get(gg_290, N.swing, ref S[1085])) - (J.N(dt_282) * 0.5d))));
_ = J.Set(J.Get(J.Get(gg_290, N.disc, ref S[1091]), N.rotation, ref S[1092]), N.y, ref S[1093], ((Lib.Sin((J.N(J.Get(self, N.t, ref S[1089])) * 14d)) * 0.25d) * J.N(J.Get(gg_290, N.swing, ref S[1090]))));
}
} } }
{ double i_291 = (J.Len(J.Get(self, N.muds, ref S[1094])) - 1d);
for (; (i_291 >= 0d); i_291--) { { Val u_292 = J.At(J.Get(self, N.muds, ref S[1095]), i_291);
_ = J.Set(u_292, N.t, ref S[1097], (J.N(J.Get(u_292, N.t, ref S[1096])) - J.N(dt_282)));
_ = J.Set(J.Get(J.Get(u_292, N.m, ref S[1100]), N.material, ref S[1101]), N.opacity, ref S[1102], 0.85d);
_ = J.M(J.Get(J.Get(u_292, N.m, ref S[1103]), N.scale, ref S[1104]), N.setScalar, ref S[1105], Lib.Min(1d, ((J.N(J.Get(u_292, N.t, ref S[1106])) / 1.2d) + 0.05d)));
if ((J.N(J.Get(u_292, N.t, ref S[1108])) <= 0d)) { _ = J.M(J.Get(G_283, N.scene, ref S[1109]), N.remove, ref S[1110], J.Get(u_292, N.m, ref S[1111]));
_ = J.M(J.Get(self, N.muds, ref S[1112]), N.splice, ref S[1113], i_291, 1d);
}
} } }
if (!J.Eq(J.Get(G_283, N.level, ref S[1114]), (Val)("roll"))) { return default(Val);
}
double n_284 = Lib.Max(1d, Math.Ceiling((J.N(dt_282) / 0.02d)));
double h_285 = (J.N(dt_282) / n_284);
_ = J.Set(self, N.walls, ref S[1116], Lib.Quick_around(M_world.colliders_155, J.Get(self, N.boulders, ref S[1115]), 40d));
{ double k_293 = 0d;
for (; (k_293 < n_284); k_293++) { { { Arr t92 = J.It(J.Get(self, N.boulders, ref S[1117])); for (int it92 = 0; it92 < t92.n; it92++) { Val b_294 = t92.a[it92];
{ _ = J.M(self, N.step, ref S[1118], b_294, h_285);
} } }
} } }
Val pl_286 = J.Get(G_283, N.player, ref S[1119]);
Val pp_287 = J.Get(pl_286, N.pos, ref S[1120]);
{ Arr t93 = J.It(J.Get(self, N.boulders, ref S[1121])); for (int it93 = 0; it93 < t93.n; it93++) { Val b_295 = t93.a[it93];
{ if (((J.Eq(J.Get(b_295, N.state, ref S[1122]), (Val)("gone")) || J.Eq(J.Get(b_295, N.state, ref S[1123]), (Val)("net"))) || J.Eq(J.Get(pl_286, N.standingOn, ref S[1124]), J.Get(b_295, N.plat, ref S[1125])))) { continue;
}
double dx_296 = (J.Xn(pp_287, ref S[1126]) - J.Xn(J.Get(b_295, N.pos, ref S[1127]), ref S[1128]));
double dz_297 = (J.Zn(pp_287, ref S[1129]) - J.Zn(J.Get(b_295, N.pos, ref S[1130]), ref S[1131]));
double d_298 = Lib.Hypot(dx_296, dz_297);
double rr_299 = (BR_17 + 0.45d);
if (((((d_298 < rr_299) && (d_298 > 0.0001d)) && (J.Yn(pp_287, ref S[1135]) < (J.Yn(J.Get(b_295, N.pos, ref S[1136]), ref S[1137]) + (BR_17 * 0.6d)))) && (J.Yn(pp_287, ref S[1141]) > ((J.Yn(J.Get(b_295, N.pos, ref S[1142]), ref S[1143]) - BR_17) - 1.6d)))) { _ = J.Set(pp_287, N.x, ref S[1146], (J.Xn(J.Get(b_295, N.pos, ref S[1144]), ref S[1145]) + ((dx_296 / d_298) * rr_299)));
_ = J.Set(pp_287, N.z, ref S[1149], (J.Zn(J.Get(b_295, N.pos, ref S[1147]), ref S[1148]) + ((dz_297 / d_298) * rr_299)));
}
} } }
if ((Lib.Random() < (J.N(dt_282) * 3d))) { double a_300 = (Lib.Random() * 6.283d);
double d_301 = (Lib.Random() * 30d);
Val p_302 = J.Get(J.Get(G_283, N.player, ref S[1150]), N.pos, ref S[1151]);
_ = M_fx.spawn_19(J.M(v3_29, N.set, ref S[1152], (J.Xn(p_302, ref S[1153]) + (Lib.Cos(a_300) * d_301)), ((J.Yn(p_302, ref S[1154]) + 1d) + (Lib.Random() * 4d)), (J.Zn(p_302, ref S[1155]) + (Lib.Sin(a_300) * d_301))), J.O(L18, 2.2d, 0.1d, 0.6d), J.O(L20, 15261904d, 2.5d, 0.1d));
}
return default(Val);
}
public static Val mulberry_33(double seed_303) { return Lib.Quick_dice(seed_303);
}
}
}
