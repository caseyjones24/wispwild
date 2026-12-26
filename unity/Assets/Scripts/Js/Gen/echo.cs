// Written by unity/tools/translate from src/echo.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_echo {
static readonly Site[] S = new Site[699];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L2 = new Lit(N.pos, N.top, N.fl, N.t);
static readonly Lit L3 = new Lit(N.color, N.emissive);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L5 = new Lit(N.i, N.pos, N.top, N.g, N.gem, N.glow, N.beam, N.lit, N.radius);
static readonly Lit L6 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.side);
static readonly Lit L7 = new Lit(N.color);
static readonly Lit L8 = new Lit(N.pos, N.m, N.down);
static readonly Lit L9 = new Lit(N.pos, N.top, N.w, N.t);
static readonly Lit L10 = new Lit(N.color, N.transparent, N.opacity, N.emissive);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
static readonly Lit L12 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L13 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L14 = new Lit(N.i, N.pos, N.g, N.cd, N.ghost, N.glow);
static readonly Lit L15 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L16 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L17 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L18 = new Lit(N.st, N.kind, N.yaw, N.pos, N.t, N.tick);
static readonly Lit L19 = new Lit(N.pos, N.yaw, N.grounded, N.vel, N.gj, N.cd, N.kind, N.one, N.riding);
static readonly Lit L20 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L21 = new Lit(N.x, N.y, N.z);
static readonly Lit L22 = new Lit(N.color, N.life, N.size);
static readonly Lit L23 = new Lit(N.top, N.vy);
public static double ECHO_T_18;
public static double TWIN_19;
public static double GEYSER_20;
public static Val v3_21;
public static readonly Cls Echo_22 = new Cls("Echo");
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
ECHO_T_18 = 4d;
TWIN_19 = 1.2d;
GEYSER_20 = 14.5d;
v3_21 = (Val)new Three.Vector3();
Echo_22.Setup(default(Val));
Echo_22.ctor = (Fn)J.F1(Echo_22_ctor).o;
Echo_22.Method(N.addStone, J.F1(Echo_22_addStone));
Echo_22.Method(N.pillar, J.F4(Echo_22_pillar));
Echo_22.Method(N.lights, J.F0(Echo_22_lights));
Echo_22.Method(N.restore, J.F0(Echo_22_restore));
Echo_22.Method(N.lightLamp, J.F2(Echo_22_lightLamp));
Echo_22.Method(N.stoneUnder, J.F1(Echo_22_stoneUnder));
Echo_22.Method(N.cast, J.F1(Echo_22_cast));
Echo_22.Method(N.replay, J.F1(Echo_22_replay));
Echo_22.Method(N.fireAt, J.F2(Echo_22_fireAt));
Echo_22.Method(N.waterAt, J.F2(Echo_22_waterAt));
Echo_22.Method(N.gust, J.F0(Echo_22_gust));
Echo_22.Method(N.targets, J.F3(Echo_22_targets));
Echo_22.Method(N.solidHit, J.F0(Echo_22_solidHit));
Echo_22.Method(N.interact, J.F0(Echo_22_interact));
Echo_22.Method(N.update, J.F1(Echo_22_update));
return default(Val);
}
public static Val Echo_22_ctor(Val self, Val G_24) { Val s_25 = default(Val);
Val lv_28 = default(Val);
Val stone_29 = default(Val);
Val dark_30 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_24);
s_25 = J.Get(G_24, N.scene, ref S[1]);
Val st_26 = J.Get(G_24, N.state, ref S[2]);
_ = J.Set(st_26, N.echo, ref S[4], (J.T(out Val t1, J.Get(st_26, N.echo, ref S[3])) ? t1 : (Val)J.O0()));
Val S_27 = J.Get(st_26, N.echo, ref S[5]);
_ = J.Set(S_27, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_27, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(self, N.C, ref S[8], M_world.P_134((Val)("echo"), 0d, 0d, 0d));
_ = J.Set(self, N.pending, ref S[9], J.A());
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.charmN, ref S[11], 0d);
lv_28 = J.Set(self, N.lv, ref S[16], J.F1((_2, o_38) => { _ = J.Set(J.Get(o_38, N.userData, ref S[13]), N.level, ref S[14], "echo");
_ = J.M(s_25, N.add, ref S[15], o_38);
return o_38;
}));
stone_29 = J.Set(self, N.stoneM, ref S[17], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 11057332d, true))));
dark_30 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 5139034d, true)));
_ = J.Set(self, N.ringG, ref S[18], (Val)new Three.TorusGeometry(1.2d, 0.1d, 6d, 32d));
_ = J.Set(self, N.stones, ref S[19], J.A());
_ = J.M(J.A(M_world.P_134((Val)("echo"), 28d, (-8d), 0d), M_world.P_134((Val)("echo"), (-20d), 12d, 0d), M_world.P_134((Val)("echo"), (-8d), (-34d), 0d), M_world.P_134((Val)("echo"), 4d, 30d, 0d), M_world.P_134((Val)("echo"), (-7d), (-7d), 0d), M_world.P_134((Val)("echo"), 7d, (-7d), 0d), M_world.P_134((Val)("echo"), 0d, (-20d), 0d)), N.forEach, ref S[20], J.F1((_3, p_39) => J.M(self, N.addStone, ref S[21], p_39)));
Val bowl_31(Val p_40) { Val g_41 = J.C(lv_28, (Val)new Three.Group());
_ = J.M(J.Get(g_41, N.position, ref S[22]), N.copy, ref S[23], p_40);
Val b_42 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 0.5d, 0.8d, 10d), dark_30);
_ = J.Set(J.Get(b_42, N.position, ref S[25]), N.y, ref S[26], 1.4d);
_ = J.M(g_41, N.add, ref S[27], b_42);
Val leg_43 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.18d, 0.25d, 1.2d, 6d), dark_30);
_ = J.Set(J.Get(leg_43, N.position, ref S[29]), N.y, ref S[30], 0.6d);
_ = J.M(g_41, N.add, ref S[31], leg_43);
Val fl_44 = M_fx.glowSprite_24((Val)(16751168d), 0.01d, 0.95d);
_ = J.Set(J.Get(fl_44, N.position, ref S[33]), N.y, ref S[34], 2.2d);
_ = J.M(g_41, N.add, ref S[35], fl_44);
_ = J.M(M_world.colliders_141, N.push, ref S[36], J.O(L1, J.X(p_40, ref S[37]), J.Z(p_40, ref S[38]), 0.7d, (J.Yn(p_40, ref S[39]) + 1.8d)));
return J.O(L2, p_40, J.M(J.M(p_40, N.clone, ref S[40]), N.setY, ref S[41], (J.Yn(p_40, ref S[42]) + 1.9d)), fl_44, 0d);
}
_ = J.Set(self, N.twins, ref S[43], J.A(bowl_31(M_world.P_134((Val)("echo"), 34d, (-12d), 0d)), bowl_31(M_world.P_134((Val)("echo"), 14d, 30d, 0d))));
Val NP_32 = M_world.P_134((Val)("echo"), 6d, (-38d), 0d);
Val nTop_33 = J.M(self, N.pillar, ref S[44], NP_32, 2.6d, 14d, dark_30);
Val lampAt_34 = J.A(M_world.P_134((Val)("echo"), 30d, 12d, 0d), M_world.P_134((Val)("echo"), (-34d), 8d, 0d), nTop_33);
_ = J.Set(self, N.lamps, ref S[71], J.M(lampAt_34, N.map, ref S[45], J.F2((_5, p_45, i_46) => { Val g_47 = J.C(lv_28, (Val)new Three.Group());
_ = J.M(J.Get(g_47, N.position, ref S[46]), N.copy, ref S[47], p_45);
Val ped_48 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.5d, 0.75d, 1.6d, 6d), stone_29);
_ = J.Set(J.Get(ped_48, N.position, ref S[49]), N.y, ref S[50], 0.8d);
_ = J.M(g_47, N.add, ref S[51], ped_48);
Val gem_49 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.55d, 0d), (Val)new Three.MeshLambertMaterial(J.O(L3, 5926506d, 659984d)));
_ = J.Set(J.Get(gem_49, N.position, ref S[53]), N.y, ref S[54], 2.1d);
_ = J.M(g_47, N.add, ref S[55], gem_49);
Val glow_50 = M_fx.glowSprite_24((Val)(10154200d), 0.01d, 0.95d);
_ = J.Set(J.Get(glow_50, N.position, ref S[57]), N.y, ref S[58], 2.1d);
_ = J.M(g_47, N.add, ref S[59], glow_50);
_ = J.M(M_world.colliders_141, N.push, ref S[60], J.O(L4, J.X(p_45, ref S[61]), J.Z(p_45, ref S[62]), 0.65d, (J.Yn(p_45, ref S[63]) + 2.7d), (J.Yn(p_45, ref S[64]) - 1d)));
Val beam_51 = M_fx.lightBeam_29((Val)(10154200d), 40d, 1d);
_ = J.M(J.Get(beam_51, N.position, ref S[65]), N.copy, ref S[66], p_45);
_ = J.Set(beam_51, N.visible, ref S[67], false);
_ = J.C(lv_28, beam_51);
return J.O(L5, i_46, p_45, J.M(J.M(p_45, N.clone, ref S[68]), N.setY, ref S[69], (J.Yn(p_45, ref S[70]) + 2.1d)), g_47, gem_49, glow_50, beam_51, false, 0d);
})));
{ Val L_52 = J.Get(J.At(J.Get(self, N.lamps, ref S[72]), 1d), N.pos, ref S[73]);
_ = J.Set(self, N.ward, ref S[74], J.C(lv_28, (Val)new Three.Mesh((Val)new Three.SphereGeometry(3d, 24d, 12d, 0d, 6.283d, 0d, (Math.PI / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L6, 10154200d, true, 0.25d, false, Three.DoubleSide)))));
_ = J.M(J.Get(J.Get(self, N.ward, ref S[75]), N.position, ref S[76]), N.copy, ref S[77], L_52);
_ = J.Set(self, N.wardCol, ref S[82], J.O(L4, J.X(L_52, ref S[78]), J.Z(L_52, ref S[79]), 2.9d, (J.Yn(L_52, ref S[80]) + 3d), (J.Yn(L_52, ref S[81]) - 1d)));
_ = J.M(M_world.colliders_141, N.push, ref S[83], J.Get(self, N.wardCol, ref S[84]));
Val pp_53 = M_world.P_134((Val)("echo"), (-18d), 26d, 0d);
Val plate_54 = J.C(lv_28, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1.5d, 0.3d, 16d), (Val)new Three.MeshLambertMaterial(J.O(L7, 10127962d))));
_ = J.M(J.M(J.Get(plate_54, N.position, ref S[85]), N.copy, ref S[86], pp_53), N.setY, ref S[87], (J.Yn(pp_53, ref S[88]) + 0.1d));
_ = J.Set(self, N.plate, ref S[89], J.O(L8, pp_53, plate_54, false));
}
{ Val gp_55 = M_world.PW_135("echo", ((J.Xn(NP_32, ref S[90]) - J.Xn(J.Get(self, N.C, ref S[91]), ref S[92])) + 4.4d), ((J.Zn(NP_32, ref S[93]) - J.Zn(J.Get(self, N.C, ref S[94]), ref S[95])) + 1d), 0d);
_ = J.Set(gp_55, N.y, ref S[99], M_world.groundAt_132(J.Xn(gp_55, ref S[96]), J.Zn(gp_55, ref S[97]), (J.Yn(gp_55, ref S[98]) + 4d)));
Val far_56 = M_world.P_134((Val)("echo"), (-10d), (-30d), 0d);
Val spring_57(Val p_58) { Val g_59 = J.C(lv_28, (Val)new Three.Group());
_ = J.M(J.Get(g_59, N.position, ref S[100]), N.copy, ref S[101], p_58);
Val b_60 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.3d, 1.5d, 0.5d, 14d), stone_29);
_ = J.Set(J.Get(b_60, N.position, ref S[103]), N.y, ref S[104], 0.2d);
_ = J.M(g_59, N.add, ref S[105], b_60);
Val w_61 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.05d, 16d), (Val)new Three.MeshBasicMaterial(J.O(L7, 2767424d)));
_ = J.Set(J.Get(w_61, N.rotation, ref S[107]), N.x, ref S[108], ((-Math.PI) / 2d));
_ = J.Set(J.Get(w_61, N.position, ref S[110]), N.y, ref S[111], 0.47d);
_ = J.M(g_59, N.add, ref S[112], w_61);
return J.O(L9, p_58, J.M(J.M(p_58, N.clone, ref S[113]), N.setY, ref S[114], (J.Yn(p_58, ref S[115]) + 0.6d)), w_61, 0d);
}
_ = J.Set(self, N.springs, ref S[116], J.A(spring_57(gp_55), spring_57(far_56)));
_ = J.Set(self, N.geyser, ref S[117], J.C(lv_28, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.25d, 1.05d, 1d, 14d, 1d, true), (Val)new Three.MeshLambertMaterial(J.O(L10, 7002367d, true, 0.6d, 666170d)))));
_ = J.Set(J.Get(self, N.geyser, ref S[119]), N.visible, ref S[120], false);
_ = J.Set(self, N.gP, ref S[125], J.O(L11, J.X(gp_55, ref S[121]), J.Z(gp_55, ref S[122]), 1.4d, (J.Yn(gp_55, ref S[123]) + 0.5d), J.Y(gp_55, ref S[124]), true, 0d));
_ = J.M(J.Get(G_24, N.platforms, ref S[126]), N.push, ref S[127], J.Get(self, N.gP, ref S[128]));
_ = J.Set(self, N.gH, ref S[129], 0.5d);
_ = J.Set(self, N.gT, ref S[130], 0d);
}
_ = J.Set(self, N.heart, ref S[131], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("echo"), 0d, 0d, 0d), s_25, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[132]), N.mat, ref S[133]), N.color, ref S[134]), N.setHex, ref S[135], 10154200d);
{ Val BP_62 = M_world.P_134((Val)("echo"), 16d, (-22d), 0d);
Val bTop_63 = J.M(self, N.pillar, ref S[136], BP_62, 2.2d, 9.5d, stone_29);
Val Q_64 = J.Get(G_24, N.quests, ref S[137]);
_ = J.SetK(J.Get(Q_64, N.blossoms, ref S[142]), "echo-high", J.New((Val)M_quests.Blossom_17, "echo-high", "echo", J.M(J.M(bTop_63, N.clone, ref S[139]), N.setY, ref S[140], (J.Yn(bTop_63, ref S[141]) + 1.3d)), s_25));
_ = J.M(J.Get(Q_64, N.summits, ref S[143]), N.push, ref S[144], J.New((Val)M_quests.Summit_26, "echo-high", bTop_63, 1.6d));
_ = J.Set(Q_64, N.all, ref S[146], Lib.Object_values(J.Get(Q_64, N.blossoms, ref S[145])));
}
Val R_35 = mulberry_23(1818d);
Val keep_36 = J.A(J.A((-7d), (-7d)), J.A(7d, (-7d)), J.A(0d, (-20d)), J.A(28d, (-8d)), J.A((-20d), 12d), J.A((-8d), (-34d)), J.A(4d, 30d), J.A(34d, (-12d)), J.A(14d, 30d), J.A(30d, 12d), J.A((-34d), 8d), J.A(6d, (-38d)), J.A((-18d), 26d), J.A((-10d), (-30d)), J.A(16d, (-22d)));
{ double i_65 = 0d;
for (; (i_65 < 46d); i_65++) { { double lx_68 = default(double);
double lz_69 = default(double);
double a_66 = (J.N(J.C(R_35)) * 6.283d);
double dd_67 = (8d + (J.N(J.C(R_35)) * 35d));
lx_68 = (Lib.Cos(a_66) * dd_67);
lz_69 = (Lib.Sin(a_66) * dd_67);
if ((J.T(J.M(keep_36, N.some, ref S[147], J.F1((_7, p7_0) => { Val x_73 = J.At(p7_0, 0d);
Val z_74 = J.At(p7_0, 1d);
return (Val)((Lib.Hypot((lx_68 - J.N(x_73)), (lz_69 - J.N(z_74))) < 7d)); }))) || ((Math.Abs(lx_68) < 4d) && (lz_69 > 4d)))) { continue;
}
Val p_70 = M_world.P_134((Val)("echo"), lx_68, lz_69, 0d);
double h_71 = (1d + (J.N(J.C(R_35)) * 2.6d));
Val m_72 = J.C(lv_28, (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1d, 0d), (J.T((i_65 % 4d)) ? stone_29 : dark_30)));
_ = J.M(J.Get(m_72, N.scale, ref S[148]), N.set, ref S[149], (0.8d + (J.N(J.C(R_35)) * 0.8d)), h_71, (0.8d + (J.N(J.C(R_35)) * 0.8d)));
_ = J.M(J.Get(m_72, N.position, ref S[150]), N.set, ref S[151], J.X(p_70, ref S[152]), (J.Yn(p_70, ref S[153]) + (h_71 * 0.4d)), J.Z(p_70, ref S[154]));
_ = J.Set(J.Get(m_72, N.rotation, ref S[156]), N.y, ref S[157], (J.N(J.C(R_35)) * 6d));
_ = J.Set(m_72, N.castShadow, ref S[158], true);
_ = J.M(M_world.colliders_141, N.push, ref S[159], J.O(L1, J.X(p_70, ref S[160]), J.Z(p_70, ref S[161]), 0.9d, (J.Yn(p_70, ref S[162]) + (h_71 * 1.2d))));
} } }
Val foes_37 = J.M(J.A(J.A(20d, 20d, 0d), J.A((-14d), 18d, 0d), J.A(18d, (-14d), 1d), J.A((-24d), (-12d), 1d), J.A((-6d), (-14d), 0d), J.A(30d, (-16d), 0d)), N.map, ref S[163], J.F1((_8, p8_0) => { Val x_75 = J.At(p8_0, 0d);
Val z_76 = J.At(p8_0, 1d);
Val k_77 = J.At(p8_0, 2d);
Val g_78 = (J.T(k_77) ? J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("echo"), J.N(x_75), J.N(z_76), 3d), s_25, "echo") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("echo"), J.N(x_75), J.N(z_76), 0d), s_25, "echo"));
_ = J.Set(J.Get(J.Get(g_78, N.obj, ref S[166]), N.userData, ref S[167]), N.level, ref S[168], "echo");
return g_78;
}));
_ = J.MN(J.Get(G_24, N.gloomlings, ref S[169]), N.push, ref S[170], J.A0().AddAll(foes_37));
return default(Val);
}
public static Val Echo_22_addStone(Val self, Val p_79) { Val lv_80 = J.Get(self, N.lv, ref S[171]);
Val stone_81 = J.Get(self, N.stoneM, ref S[172]);
Val ring_82 = J.Get(self, N.ringG, ref S[173]);
double i_83 = J.Len(J.Get(self, N.stones, ref S[174]));
Val g_84 = J.C(lv_80, (Val)new Three.Group());
_ = J.M(J.Get(g_84, N.position, ref S[175]), N.copy, ref S[176], p_79);
Val d_85 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.35d, 1.5d, 0.4d, 20d), stone_81);
_ = J.Set(J.Get(d_85, N.position, ref S[178]), N.y, ref S[179], 0.05d);
_ = J.M(g_84, N.add, ref S[180], d_85);
Val r_86 = (Val)new Three.Mesh(ring_82, (Val)new Three.MeshBasicMaterial(J.O(L7, 10154200d)));
_ = J.Set(J.Get(r_86, N.rotation, ref S[182]), N.x, ref S[183], (Math.PI / 2d));
_ = J.Set(J.Get(r_86, N.position, ref S[185]), N.y, ref S[186], 0.3d);
_ = J.M(g_84, N.add, ref S[187], r_86);
Val cd_87 = (Val)new Three.Mesh(ring_82, (Val)new Three.MeshBasicMaterial(J.O(L12, 16777215d, true, 0.9d)));
_ = J.Set(J.Get(cd_87, N.rotation, ref S[189]), N.x, ref S[190], (Math.PI / 2d));
_ = J.Set(J.Get(cd_87, N.position, ref S[192]), N.y, ref S[193], 0.32d);
_ = J.Set(cd_87, N.visible, ref S[194], false);
_ = J.M(g_84, N.add, ref S[195], cd_87);
Val ghost_88 = (Val)new Three.Mesh((Val)new Three.CapsuleGeometry(0.45d, 1d, 4d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L13, 10154200d, true, 0.35d, false)));
_ = J.Set(J.Get(ghost_88, N.position, ref S[197]), N.y, ref S[198], 1.2d);
_ = J.Set(ghost_88, N.visible, ref S[199], false);
_ = J.M(g_84, N.add, ref S[200], ghost_88);
Val glow_89 = M_fx.glowSprite_24((Val)(10154200d), 2.4d, 0.5d);
_ = J.Set(J.Get(glow_89, N.position, ref S[202]), N.y, ref S[203], 0.5d);
_ = J.M(g_84, N.add, ref S[204], glow_89);
Val st_90 = J.O(L14, i_83, J.M(J.M(p_79, N.clone, ref S[205]), N.setY, ref S[206], (J.Yn(p_79, ref S[207]) + 0.25d)), g_84, cd_87, ghost_88, glow_89);
_ = J.M(J.Get(self, N.stones, ref S[208]), N.push, ref S[209], st_90);
return st_90;
}
public static Val Echo_22_pillar(Val self, Val p_91, Val r_92, Val h_93, Val mat_94) { Val G_95 = J.Get(self, N.G, ref S[210]);
Val m_96 = J.M(self, N.lv, ref S[211], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_92, (J.N(r_92) * 1.2d), J.Add(h_93, (Val)(3d)), 9d), mat_94));
_ = J.M(J.M(J.Get(m_96, N.position, ref S[212]), N.copy, ref S[213], p_91), N.setY, ref S[214], (J.Yn(p_91, ref S[215]) + ((J.N(h_93) - 3d) / 2d)));
_ = J.Set(m_96, N.castShadow, ref S[216], true);
_ = J.M(J.Get(G_95, N.platforms, ref S[217]), N.push, ref S[218], J.O(L15, J.X(p_91, ref S[219]), J.Z(p_91, ref S[220]), r_92, J.Add(J.Y(p_91, ref S[221]), h_93), (J.Yn(p_91, ref S[222]) - 3d), true));
_ = J.M(M_world.colliders_141, N.push, ref S[223], J.O(L16, J.X(p_91, ref S[224]), J.Z(p_91, ref S[225]), r_92, J.Add(J.Y(p_91, ref S[226]), h_93), true));
return J.M(J.M(p_91, N.clone, ref S[227]), N.setY, ref S[228], J.Add(J.Y(p_91, ref S[229]), h_93));
}
public static Val Echo_22_lights(Val self) { return J.Get(self, N.lamps, ref S[230]);
}
public static Val Echo_22_restore(Val self) { Val S_97 = default(Val);
S_97 = J.Get(J.Get(J.Get(self, N.G, ref S[231]), N.state, ref S[232]), N.echo, ref S[233]);
_ = J.M(J.Get(self, N.lamps, ref S[234]), N.forEach, ref S[235], J.F2((_13, l_98, i_99) => { if (J.T(J.GetK(J.Get(S_97, N.lamps, ref S[236]), i_99))) { _ = J.M(self, N.lightLamp, ref S[237], l_98, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[238]), N.setProgress, ref S[239], J.Len(J.M(J.Get(S_97, N.lamps, ref S[240]), N.filter, ref S[241], Lib.g_Boolean)));
return default(Val);
}
public static Val Echo_22_lightLamp(Val self, Val l_100, Val quiet_101) { Val G_102 = J.Get(self, N.G, ref S[242]);
Val S_103 = J.Get(J.Get(G_102, N.state, ref S[243]), N.echo, ref S[244]);
if (J.T(J.Get(l_100, N.lit, ref S[245]))) { return default(Val);
}
_ = J.Set(l_100, N.lit, ref S[246], true);
_ = J.Set(l_100, N.radius, ref S[247], 15d);
_ = J.Set(J.Get(l_100, N.gem, ref S[249]), N.material, ref S[250], (Val)new Three.MeshBasicMaterial(J.O(L7, 15269880d)));
_ = J.Set(J.Get(l_100, N.beam, ref S[252]), N.visible, ref S[253], true);
_ = J.SetK(J.Get(S_103, N.lamps, ref S[256]), J.Get(l_100, N.i, ref S[255]), 1d);
if (J.Eq(J.Get(l_100, N.i, ref S[257]), (Val)(1d))) { _ = J.Set(J.Get(self, N.ward, ref S[259]), N.visible, ref S[260], false);
double k_105 = J.N(J.M(M_world.colliders_141, N.indexOf, ref S[261], J.Get(self, N.wardCol, ref S[262])));
if ((k_105 >= 0d)) { _ = J.M(M_world.colliders_141, N.splice, ref S[263], k_105, 1d);
}
}
if (J.Eq(J.Get(l_100, N.i, ref S[264]), (Val)(0d))) { { Arr t28 = J.It(J.Get(self, N.twins, ref S[265])); for (int it28 = 0; it28 < t28.n; it28++) { Val b_106 = t28.a[it28];
{ _ = J.Set(b_106, N.t, ref S[266], 1000000000d);
} } }
}
if (J.T(quiet_101)) { return default(Val);
}
double n_104 = J.Len(J.M(J.Get(S_103, N.lamps, ref S[267]), N.filter, ref S[268], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[269]), N.setProgress, ref S[270], n_104);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(0.8d, 0.7d, 300d);
_ = M_fx.burst_22(J.Get(l_100, N.top, ref S[271]), J.O(L17, 70d, 10154200d, 8d, 1d, 0.5d, 3d));
if ((n_104 < 3d)) { _ = J.M(J.Get(G_102, N.ui, ref S[272]), N.banner, ref S[273], "an echo lamp shines", string.Concat(J.S(n_104), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_102, N.ui, ref S[274]), N.objective, ref S[275], string.Concat("Light the three echo lamps of Echovale &nbsp; ", J.S(n_104), " / 3"), 9d);
} else { _ = J.M(J.Get(G_102, N.ui, ref S[276]), N.banner, ref S[277], "all three shine", "The Echo Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_102, N.ui, ref S[278]), N.objective, ref S[279], "Wake the Echo Heart", 14d);
}
_ = J.M(G_102, N.save, ref S[280]);
return default(Val);
}
public static Val Echo_22_stoneUnder(Val self, Val p_107) { return J.M(J.Get(self, N.stones, ref S[281]), N.find, ref S[282], J.F1((_16, s_108) => (Val)(((Lib.Hypot((J.Xn(p_107, ref S[289]) - J.Xn(J.Get(s_108, N.pos, ref S[290]), ref S[291])), (J.Zn(p_107, ref S[292]) - J.Zn(J.Get(s_108, N.pos, ref S[293]), ref S[294]))) < 1.4d) && (Math.Abs((J.Yn(p_107, ref S[298]) - J.Yn(J.Get(s_108, N.pos, ref S[299]), ref S[300]))) < 0.8d)))));
}
public static Val Echo_22_cast(Val self, Val kind_109) { Val st_112 = default(Val);
Val G_110 = J.Get(self, N.G, ref S[301]);
if ((J.T(J.Get(J.Get(G_110, N.spells, ref S[302]), N.echoing, ref S[303])) || J.Eq(kind_109, (Val)("combo")))) { return default(Val);
}
Val pl_111 = J.Get(G_110, N.player, ref S[304]);
if ((J.T((J.NN(out Val t30, J.Get(G_110, N.charms, ref S[305])) ? J.M(t30, N.on, ref S[306], "choir") : default(Val))) && ((J.N(J.Set(self, N.charmN, ref S[308], J.Gn(self, N.charmN, ref S[307]) + 1d)) % 4d) == 0d))) { _ = J.M(J.Get(self, N.pending, ref S[309]), N.push, ref S[310], J.O(L18, Val.Null, kind_109, J.Get(pl_111, N.yaw, ref S[311]), J.M(J.Get(pl_111, N.pos, ref S[312]), N.clone, ref S[313]), 1d, 1d));
return default(Val);
}
if (!J.Eq(J.Get(G_110, N.level, ref S[314]), (Val)("echo"))) { return default(Val);
}
st_112 = J.M(self, N.stoneUnder, ref S[315], J.Get(pl_111, N.pos, ref S[316]));
if ((!J.T(st_112) || J.T(J.M(J.Get(self, N.pending, ref S[317]), N.some, ref S[318], J.F1((_18, e_113) => (Val)(J.Eq(J.Get(e_113, N.st, ref S[319]), st_112))))))) { return default(Val);
}
_ = J.M(J.Get(self, N.pending, ref S[320]), N.push, ref S[321], J.O(L18, st_112, kind_109, J.Get(pl_111, N.yaw, ref S[322]), J.M(J.Get(pl_111, N.pos, ref S[323]), N.clone, ref S[324]), ECHO_T_18, Math.Ceiling(ECHO_T_18)));
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(G_110, N.hintOnce, ref S[325], "echo-cast", string.Concat("The stone heard that. In ", J.S(ECHO_T_18), " seconds it casts it again from here, facing the same way."), 6d);
return default(Val);
}
public static Val Echo_22_replay(Val self, Val e_114) { Val G_115 = J.Get(self, N.G, ref S[326]);
Val sp_116 = J.Get(G_115, N.spells, ref S[327]);
Val pl_117 = J.Get(G_115, N.player, ref S[328]);
Val save_118 = J.O(L19, J.M(J.Get(pl_117, N.pos, ref S[329]), N.clone, ref S[330]), J.Get(pl_117, N.yaw, ref S[331]), J.Get(pl_117, N.grounded, ref S[332]), J.M(J.Get(pl_117, N.vel, ref S[333]), N.clone, ref S[334]), J.Get(pl_117, N.gustJumped, ref S[335]), J.GetK(J.Get(sp_116, N.cd, ref S[336]), J.Get(e_114, N.kind, ref S[337])), J.Get(sp_116, N.kind, ref S[338]), J.Get(pl_117, N.oneShot, ref S[339]), (J.NN(out Val t31, J.Get(G_115, N.ray, ref S[340])) ? J.Get(t31, N.riding, ref S[341]) : default(Val)));
_ = J.M(J.Get(pl_117, N.pos, ref S[342]), N.copy, ref S[343], J.Get(e_114, N.pos, ref S[344]));
_ = J.Set(pl_117, N.yaw, ref S[346], J.Get(e_114, N.yaw, ref S[345]));
_ = J.Set(pl_117, N.grounded, ref S[347], true);
_ = J.SetK(J.Get(sp_116, N.cd, ref S[350]), J.Get(e_114, N.kind, ref S[349]), 0d);
_ = J.Set(sp_116, N.echoing, ref S[351], true);
_ = J.Set(pl_117, N.oneShot, ref S[352], J.F0((_20) => { return default(Val);
}));
if (J.T(J.Get(G_115, N.ray, ref S[353]))) { _ = J.Set(J.Get(G_115, N.ray, ref S[355]), N.riding, ref S[356], false);
}
try { _ = J.M(sp_116, N.cast, ref S[357], J.Get(e_114, N.kind, ref S[358]));
} finally { _ = J.M(J.Get(pl_117, N.pos, ref S[359]), N.copy, ref S[360], J.Get(save_118, N.pos, ref S[361]));
_ = J.Set(pl_117, N.yaw, ref S[363], J.Get(save_118, N.yaw, ref S[362]));
_ = J.Set(pl_117, N.grounded, ref S[365], J.Get(save_118, N.grounded, ref S[364]));
_ = J.M(J.Get(pl_117, N.vel, ref S[366]), N.copy, ref S[367], J.Get(save_118, N.vel, ref S[368]));
_ = J.Set(pl_117, N.gustJumped, ref S[370], J.Get(save_118, N.gj, ref S[369]));
_ = J.SetK(J.Get(sp_116, N.cd, ref S[374]), J.Get(e_114, N.kind, ref S[372]), J.Get(save_118, N.cd, ref S[373]));
_ = J.Set(sp_116, N.kind, ref S[376], J.Get(save_118, N.kind, ref S[375]));
_ = J.Set(sp_116, N.echoing, ref S[377], false);
_ = J.Set(pl_117, N.oneShot, ref S[379], J.Get(save_118, N.one, ref S[378]));
if (J.T(J.Get(G_115, N.ray, ref S[380]))) { _ = J.Set(J.Get(G_115, N.ray, ref S[383]), N.riding, ref S[384], J.Get(save_118, N.riding, ref S[382]));
}
}
_ = M_audio.sfx_20((Val)("twinkle"), 1d);
_ = M_fx.burst_22(J.M(J.M((J.T(J.Get(e_114, N.st, ref S[385])) ? J.Get(J.Get(e_114, N.st, ref S[386]), N.pos, ref S[387]) : J.Get(e_114, N.pos, ref S[388])), N.clone, ref S[389]), N.setY, ref S[390], (J.Yn((J.T(J.Get(e_114, N.st, ref S[391])) ? J.Get(J.Get(e_114, N.st, ref S[392]), N.pos, ref S[393]) : J.Get(e_114, N.pos, ref S[394])), ref S[395]) + 1.2d)), J.O(L17, 40d, 10154200d, 6d, 0.7d, 0.5d, 2d));
return default(Val);
}
public static Val Echo_22_fireAt(Val self, Val pos_119, Val r_120) { Val G_121 = J.Get(self, N.G, ref S[396]);
if (!J.Eq(J.Get(G_121, N.level, ref S[397]), (Val)("echo"))) { return (Val)(false);
}
bool hit_122 = false;
{ Arr t36 = J.It(J.Get(self, N.twins, ref S[398])); for (int it36 = 0; it36 < t36.n; it36++) { Val b_124 = t36.a[it36];
{ if ((J.N(J.M(J.Get(b_124, N.top, ref S[401]), N.distanceTo, ref S[402], pos_119)) < J.N(J.Add(r_120, (Val)(1.4d))))) { _ = (hit_122 = true);
if ((J.N(J.Get(b_124, N.t, ref S[404])) <= 0d)) { _ = J.Set(b_124, N.t, ref S[405], TWIN_19);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(b_124, N.top, ref S[406]), J.O(L17, 20d, 16751168d, 4d, 0.5d, 0.4d, 2d));
}
if ((J.T(J.M(J.Get(self, N.twins, ref S[407]), N.every, ref S[408], J.F1((_22, x_125) => (Val)((J.N(J.Get(x_125, N.t, ref S[410])) > 0d))))) && !J.T(J.Get(J.At(J.Get(self, N.lamps, ref S[411]), 0d), N.lit, ref S[412])))) { _ = J.M(self, N.lightLamp, ref S[413], J.At(J.Get(self, N.lamps, ref S[414]), 0d));
} else if (!J.T(J.Get(J.At(J.Get(self, N.lamps, ref S[415]), 0d), N.lit, ref S[416]))) { _ = J.M(G_121, N.hintOnce, ref S[417], "echo-twin", "A twin bowl. It gutters out unless its twin catches at the same moment.", 6d);
}

}
} } }
Val L1_123 = J.At(J.Get(self, N.lamps, ref S[418]), 1d);
if ((((!J.T(J.Get(L1_123, N.lit, ref S[419])) && J.T(J.Get(J.Get(self, N.ward, ref S[420]), N.visible, ref S[421]))) && (Lib.Hypot((J.Xn(pos_119, ref S[428]) - J.Xn(J.Get(L1_123, N.pos, ref S[429]), ref S[430])), (J.Zn(pos_119, ref S[431]) - J.Zn(J.Get(L1_123, N.pos, ref S[432]), ref S[433]))) < J.N(J.Add((Val)(3.4d), r_120)))) && (J.Yn(pos_119, ref S[437]) < (J.Yn(J.Get(L1_123, N.pos, ref S[438]), ref S[439]) + 3.4d)))) { _ = (hit_122 = true);
_ = M_fx.burst_22(pos_119, J.O(L20, 14d, 10154200d, 4d, 0.4d, 0.4d));
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(G_121, N.hintOnce, ref S[440], "echo-ward", "The ward turns it away. It drops while someone stands on the plate nearby.", 6d);
return (Val)(hit_122);
}
{ Arr t37 = J.It(J.Get(self, N.lamps, ref S[441])); for (int it37 = 0; it37 < t37.n; it37++) { Val l_126 = t37.a[it37];
{ if ((!J.T(J.Get(l_126, N.lit, ref S[442])) && (J.N(J.M(J.Get(l_126, N.top, ref S[445]), N.distanceTo, ref S[446], pos_119)) < J.N(J.Add(r_120, (Val)(1.6d)))))) { _ = (hit_122 = true);
if (J.Eq(J.Get(l_126, N.i, ref S[447]), (Val)(0d))) { _ = J.M(G_121, N.hintOnce, ref S[448], "echo-beacon", "The beacon takes its fire from the twin bowls, both at once.", 6d);
} else { _ = J.M(self, N.lightLamp, ref S[449], l_126);
}
}
} } }
return (Val)(hit_122);
}
public static Val Echo_22_waterAt(Val self, Val pos_127, Val r_128) { Val G_129 = J.Get(self, N.G, ref S[450]);
if (!J.Eq(J.Get(G_129, N.level, ref S[451]), (Val)("echo"))) { return (Val)(false);
}
bool hit_130 = false;
{ Arr t38 = J.It(J.Get(self, N.springs, ref S[452])); for (int it38 = 0; it38 < t38.n; it38++) { Val s_131 = t38.a[it38];
{ if ((J.N(J.M(J.Get(s_131, N.top, ref S[455]), N.distanceTo, ref S[456], pos_127)) < J.N(J.Add(r_128, (Val)(1.6d))))) { _ = (hit_130 = true);
_ = J.Set(s_131, N.t, ref S[457], TWIN_19);
_ = J.M(J.Get(J.Get(J.Get(s_131, N.w, ref S[458]), N.material, ref S[459]), N.color, ref S[460]), N.setHex, ref S[461], 7002367d);
_ = M_audio.sfx_20((Val)("splash"), 1d);
}
} } }
if ((J.T(J.M(J.Get(self, N.springs, ref S[462]), N.every, ref S[463], J.F1((_24, s_132) => (Val)((J.N(J.Get(s_132, N.t, ref S[465])) > 0d))))) && (J.Gn(self, N.gT, ref S[467]) <= 0d))) { _ = J.Set(self, N.gT, ref S[468], 9d);
_ = M_audio.sfx_20((Val)("tide"), 1d);
_ = J.M(J.Get(G_129, N.ui, ref S[469]), N.hint, ref S[470], "Both springs at once: the geyser rises!", 4d);
} else if ((hit_130 && (J.Gn(self, N.gT, ref S[472]) <= 0d))) { _ = J.M(G_129, N.hintOnce, ref S[473], "echo-spring", "A twin spring. The geyser only rises if both fill at the same moment.", 6d);
}

{ Arr t39 = J.It(J.Get(self, N.twins, ref S[474])); for (int it39 = 0; it39 < t39.n; it39++) { Val b_133 = t39.a[it39];
{ if ((((J.N(J.Get(b_133, N.t, ref S[476])) > 0d) && (J.N(J.Get(b_133, N.t, ref S[478])) < 100000000d)) && (J.N(J.M(J.Get(b_133, N.top, ref S[481]), N.distanceTo, ref S[482], pos_127)) < J.N(J.Add(r_128, (Val)(1.4d)))))) { _ = J.Set(b_133, N.t, ref S[483], 0d);
_ = (hit_130 = true);
}
} } }
return (Val)(hit_130);
}
public static Val Echo_22_gust(Val self) { return default(Val);
}
public static Val Echo_22_targets(Val self, Val consider_134, Val wantFire_135, Val wantWater_136) { Val G_137 = J.Get(self, N.G, ref S[484]);
if (!J.Eq(J.Get(G_137, N.level, ref S[485]), (Val)("echo"))) { return default(Val);
}
if (J.T(wantFire_135)) { { Arr t40 = J.It(J.Get(self, N.lamps, ref S[486])); for (int it40 = 0; it40 < t40.n; it40++) { Val l_138 = t40.a[it40];
{ if ((!J.T(J.Get(l_138, N.lit, ref S[487])) && J.T(J.Get(l_138, N.i, ref S[488])))) { _ = J.C(consider_134, J.Get(l_138, N.top, ref S[489]), 0.3d);
}
} } }
if (!J.T(J.Get(J.At(J.Get(self, N.lamps, ref S[490]), 0d), N.lit, ref S[491]))) { { Arr t41 = J.It(J.Get(self, N.twins, ref S[492])); for (int it41 = 0; it41 < t41.n; it41++) { Val b_139 = t41.a[it41];
{ if ((J.N(J.Get(b_139, N.t, ref S[494])) <= 0d)) { _ = J.C(consider_134, J.Get(b_139, N.top, ref S[495]), 0.25d);
}
} } }
}
}
if (J.T(wantWater_136)) { { Arr t42 = J.It(J.Get(self, N.springs, ref S[496])); for (int it42 = 0; it42 < t42.n; it42++) { Val s_140 = t42.a[it42];
{ if ((J.N(J.Get(s_140, N.t, ref S[498])) <= 0d)) { _ = J.C(consider_134, J.Get(s_140, N.top, ref S[499]), 0.25d);
}
} } }
}
return default(Val);
}
public static Val Echo_22_solidHit(Val self) { return (Val)(false);
}
public static Val Echo_22_interact(Val self) { return Val.Null;
}
public static Val Echo_22_update(Val self, Val dt_141) { Val G_142 = J.Get(self, N.G, ref S[500]);
_ = J.Set(self, N.t, ref S[502], J.Add(J.Get(self, N.t, ref S[501]), dt_141));
_ = J.M(J.Get(self, N.heart, ref S[503]), N.update, ref S[504], dt_141, G_142);
Val pl_143 = J.Get(G_142, N.player, ref S[505]);
Val p_144 = J.Get(pl_143, N.pos, ref S[506]);
{ double i_145 = (J.Len(J.Get(self, N.pending, ref S[507])) - 1d);
for (; (i_145 >= 0d); i_145--) { { Val e_146 = J.At(J.Get(self, N.pending, ref S[508]), i_145);
if ((J.T(J.Get(e_146, N.st, ref S[509])) && !J.Eq(J.Get(G_142, N.level, ref S[510]), (Val)("echo")))) { _ = J.M(J.Get(self, N.pending, ref S[511]), N.splice, ref S[512], i_145, 1d);
continue;
}
_ = J.Set(e_146, N.t, ref S[514], (J.N(J.Get(e_146, N.t, ref S[513])) - J.N(dt_141)));
if (((J.T(J.Get(e_146, N.st, ref S[515])) && (Math.Ceiling(J.N(J.Get(e_146, N.t, ref S[518]))) < J.N(J.Get(e_146, N.tick, ref S[519])))) && (J.N(J.Get(e_146, N.t, ref S[521])) > 0d))) { _ = J.Set(e_146, N.tick, ref S[523], Math.Ceiling(J.N(J.Get(e_146, N.t, ref S[522]))));
_ = M_audio.sfx_20((Val)("pop"), 1d);
}
if ((J.N(J.Get(e_146, N.t, ref S[525])) <= 0d)) { _ = J.M(J.Get(self, N.pending, ref S[526]), N.splice, ref S[527], i_145, 1d);
_ = J.M(self, N.replay, ref S[528], e_146);
}
} } }
if (!J.Eq(J.Get(G_142, N.level, ref S[529]), (Val)("echo"))) { return default(Val);
}
if (J.T(J.M(self, N.stoneUnder, ref S[530], p_144))) { _ = J.M(G_142, N.hintOnce, ref S[531], "echo-stone", string.Concat("An echo stone. Cast a spell standing on it: ", J.S(ECHO_T_18), " seconds later the stone casts it again, from here, the way you faced."), 9d);
}
{ Arr t43 = J.It(J.Get(self, N.stones, ref S[532])); for (int it43 = 0; it43 < t43.n; it43++) { Val s_147 = t43.a[it43];
{ Val e_148 = J.M(J.Get(self, N.pending, ref S[533]), N.find, ref S[534], J.F1((_30, x_149) => (Val)(J.Eq(J.Get(x_149, N.st, ref S[535]), s_147))));
_ = J.Set(J.Get(s_147, N.cd, ref S[540]), N.visible, ref S[541], J.Set(J.Get(s_147, N.ghost, ref S[538]), N.visible, ref S[539], !!J.T(e_148)));
if (J.T(e_148)) { double k_150 = Lib.Max(0.05d, (J.N(J.Get(e_148, N.t, ref S[542])) / ECHO_T_18));
_ = J.M(J.Get(J.Get(s_147, N.cd, ref S[543]), N.scale, ref S[544]), N.set, ref S[545], k_150, k_150, 1d);
_ = J.Set(J.Get(J.Get(s_147, N.ghost, ref S[549]), N.rotation, ref S[550]), N.y, ref S[551], (-J.Gn(e_148, N.yaw, ref S[548])));
_ = J.Set(J.Get(J.Get(s_147, N.ghost, ref S[555]), N.material, ref S[556]), N.opacity, ref S[557], (0.25d + (0.2d * Lib.Sin((J.N(J.Get(self, N.t, ref S[554])) * 10d)))));
}
_ = J.Set(J.Get(J.Get(s_147, N.glow, ref S[562]), N.material, ref S[563]), N.opacity, ref S[564], (0.4d + (0.2d * Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[560])) * 2d)), J.Get(s_147, N.i, ref S[561])))))));
} } }
{ Arr t49 = J.It(J.Get(self, N.twins, ref S[565])); for (int it49 = 0; it49 < t49.n; it49++) { Val b_151 = t49.a[it49];
{ if (((J.N(J.Get(b_151, N.t, ref S[567])) > 0d) && (J.N(J.Get(b_151, N.t, ref S[569])) < 100000000d))) { _ = J.Set(b_151, N.t, ref S[571], (J.N(J.Get(b_151, N.t, ref S[570])) - J.N(dt_141)));
if ((J.N(J.Get(b_151, N.t, ref S[573])) <= 0d)) { _ = M_audio.sfx_20((Val)("pop"), 1d);
}
}
_ = J.M(J.Get(J.Get(b_151, N.fl, ref S[574]), N.scale, ref S[575]), N.setScalar, ref S[576], ((J.N(J.Get(b_151, N.t, ref S[578])) > 0d) ? (2.6d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[579])) * 9d)) * 0.3d)) : 0.01d));
if (((J.N(J.Get(b_151, N.t, ref S[581])) > 0d) && (Lib.Random() < (J.N(dt_141) * 10d)))) { _ = M_fx.spawn_19(J.Get(b_151, N.top, ref S[582]), J.O(L21, 0d, 3d, 0d), J.O(L22, 16752704d, 0.6d, 0.35d));
}
} } }
{ Val L1_152 = J.At(J.Get(self, N.lamps, ref S[583]), 1d);
bool on_153 = ((Lib.Hypot((J.Xn(p_144, ref S[592]) - J.Xn(J.Get(J.Get(self, N.plate, ref S[593]), N.pos, ref S[594]), ref S[595])), (J.Zn(p_144, ref S[596]) - J.Zn(J.Get(J.Get(self, N.plate, ref S[597]), N.pos, ref S[598]), ref S[599]))) < 1.5d) && (Math.Abs((J.Yn(p_144, ref S[604]) - J.Yn(J.Get(J.Get(self, N.plate, ref S[605]), N.pos, ref S[606]), ref S[607]))) < 1d));
if (!J.Eq((Val)(on_153), J.Get(J.Get(self, N.plate, ref S[608]), N.down, ref S[609]))) { _ = J.Set(J.Get(self, N.plate, ref S[611]), N.down, ref S[612], on_153);
_ = M_audio.sfx_20((Val)((on_153 ? "ui" : "pop")), 1d);
_ = J.Set(J.Get(J.Get(J.Get(self, N.plate, ref S[619]), N.m, ref S[620]), N.position, ref S[621]), N.y, ref S[622], (J.Yn(J.Get(J.Get(self, N.plate, ref S[616]), N.pos, ref S[617]), ref S[618]) + (on_153 ? (-0.05d) : 0.1d)));
}
if (!J.T(J.Get(L1_152, N.lit, ref S[623]))) { bool open_154 = on_153;
_ = J.Set(J.Get(self, N.ward, ref S[625]), N.visible, ref S[626], !open_154);
double k_155 = J.N(J.M(M_world.colliders_141, N.indexOf, ref S[627], J.Get(self, N.wardCol, ref S[628])));
if ((open_154 && (k_155 >= 0d))) { _ = J.M(M_world.colliders_141, N.splice, ref S[629], k_155, 1d);
}
if ((!open_154 && (k_155 < 0d))) { _ = J.M(M_world.colliders_141, N.push, ref S[630], J.Get(self, N.wardCol, ref S[631]));
}
}
}
{ Arr t53 = J.It(J.Get(self, N.springs, ref S[632])); for (int it53 = 0; it53 < t53.n; it53++) { Val s_156 = t53.a[it53];
{ if ((J.N(J.Get(s_156, N.t, ref S[634])) > 0d)) { _ = J.Set(s_156, N.t, ref S[636], (J.N(J.Get(s_156, N.t, ref S[635])) - J.N(dt_141)));
if ((J.N(J.Get(s_156, N.t, ref S[638])) <= 0d)) { _ = J.M(J.Get(J.Get(J.Get(s_156, N.w, ref S[639]), N.material, ref S[640]), N.color, ref S[641]), N.setHex, ref S[642], 2767424d);
}
}
} } }
{ double was_157 = J.Gn(self, N.gH, ref S[643]);
double want_158 = ((J.Gn(self, N.gT, ref S[645]) > 0d) ? GEYSER_20 : 0.5d);
if ((J.Gn(self, N.gT, ref S[647]) > 0d)) { _ = J.Set(self, N.gT, ref S[649], (J.Gn(self, N.gT, ref S[648]) - J.N(dt_141)));
}
_ = J.Set(self, N.gH, ref S[655], (J.Gn(self, N.gH, ref S[650]) + (Lib.Sign((want_158 - J.Gn(self, N.gH, ref S[651]))) * Lib.Min(Math.Abs((want_158 - J.Gn(self, N.gH, ref S[652]))), (J.N(dt_141) * ((want_158 > J.Gn(self, N.gH, ref S[654])) ? 3.2d : 5d))))));
Val sp_159 = J.Get(J.At(J.Get(self, N.springs, ref S[656]), 0d), N.pos, ref S[657]);
_ = J.Set(J.Get(self, N.geyser, ref S[661]), N.visible, ref S[662], (J.Gn(self, N.gH, ref S[660]) > 0.6d));
if (J.T(J.Get(J.Get(self, N.geyser, ref S[663]), N.visible, ref S[664]))) { _ = J.Set(J.Get(J.Get(self, N.geyser, ref S[668]), N.scale, ref S[669]), N.y, ref S[670], J.Get(self, N.gH, ref S[667]));
_ = J.M(J.Get(J.Get(self, N.geyser, ref S[671]), N.position, ref S[672]), N.set, ref S[673], J.X(sp_159, ref S[674]), (J.Yn(sp_159, ref S[675]) + (J.Gn(self, N.gH, ref S[676]) / 2d)), J.Z(sp_159, ref S[677]));
if ((Lib.Random() < (J.N(dt_141) * 24d))) { _ = M_fx.spawn_19(J.M(v3_21, N.set, ref S[678], (J.Xn(sp_159, ref S[679]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(sp_159, ref S[680]) + J.Gn(self, N.gH, ref S[681])), (J.Zn(sp_159, ref S[682]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L21, ((Lib.Random() - 0.5d) * 3d), 3d, ((Lib.Random() - 0.5d) * 3d)), J.O(L22, 10150143d, 0.6d, 0.3d));
}
}
_ = Lib.Object_assign(J.Get(self, N.gP, ref S[683]), J.O(L23, (J.Yn(sp_159, ref S[684]) + J.Gn(self, N.gH, ref S[685])), ((J.Gn(self, N.gH, ref S[686]) - was_157) / Lib.Max(J.N(dt_141), 0.001d))));
}
{ Arr t56 = J.It(J.Get(self, N.lamps, ref S[687])); for (int it56 = 0; it56 < t56.n; it56++) { Val l_160 = t56.a[it56];
{ _ = J.M(J.Get(J.Get(l_160, N.glow, ref S[688]), N.scale, ref S[689]), N.setScalar, ref S[690], (J.T(J.Get(l_160, N.lit, ref S[691])) ? (4d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[692])) * 3d)), J.Get(l_160, N.i, ref S[693])))) * 0.4d)) : 0.01d));
_ = J.Set(J.Tmp(out Val t57, J.Get(J.Get(l_160, N.gem, ref S[694]), N.rotation, ref S[695])), N.y, ref S[698], (J.Yn(t57, ref S[696]) + (J.N(dt_141) * (J.T(J.Get(l_160, N.lit, ref S[697])) ? 1.4d : 0.2d))));
} } }
return default(Val);
}
public static Val mulberry_23(double seed_161) { double a_162 = default(double);
a_162 = (double)((uint)J.I(seed_161) >> (J.I(0d) & 31));
return J.F0((_32) => { _ = (a_162 = (double)(J.I((a_162 + 1831565813d)) | J.I(0d)));
double t_163 = Lib.Imul((double)(J.I(a_162) ^ J.I((double)((uint)J.I(a_162) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_162)));
_ = (t_163 = (double)(J.I((t_163 + Lib.Imul((double)(J.I(t_163) ^ J.I((double)((uint)J.I(t_163) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_163))))) ^ J.I(t_163)));
return (Val)(((double)((uint)J.I((double)(J.I(t_163) ^ J.I((double)((uint)J.I(t_163) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
}
}
