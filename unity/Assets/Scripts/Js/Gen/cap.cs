// Written by unity/tools/translate from src/cap.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_cap {
static readonly Site[] S = new Site[585];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L2 = new Lit(N.puff);
static readonly Lit L3 = new Lit(N.onLedge);
static readonly Lit L4 = new Lit(N.color, N.emissive);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L6 = new Lit(N.i, N.pos, N.top, N.g, N.cap, N.capM, N.glow, N.beam, N.lit, N.radius);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L8 = new Lit(N.color, N.vertexColors);
static readonly Lit L9 = new Lit(N.color, N.vertexColors, N.side);
static readonly Lit L10 = new Lit(N.color);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L12 = new Lit(N.i, N.@base, N.g, N.stalk, N.cap, N.arrow, N.col, N.puff, N.size, N.dir, N.shown, N.k, N.plat);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.bounce);
static readonly Lit L14 = new Lit(N.r, N.top, N.solid, N.bounce, N.fling);
static readonly Lit L15 = new Lit(N.x, N.z, N.up);
static readonly Lit L16 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L17 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L18 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L19 = new Lit(N.x, N.y, N.z);
static readonly Lit L20 = new Lit(N.color, N.life, N.size);
public static Val H_20;
public static Val CR_21;
public static Val B_22;
public static double FLING_23;
public static Val CAPCOL_24;
public static Val v3_25;
public static readonly Cls Cap_26 = new Cls("Cap");
public static Val SPOTS_28;
internal static bool begun;
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_flora.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
Main();
}
static Val Main() { Val self = default(Val);
H_20 = J.A(0.5d, 1.6d, 2.6d, 3.6d);
CR_21 = J.A(0.5d, 1.3d, 1.8d, 2.3d);
B_22 = J.A(0d, 16d, 21d, 26d);
FLING_23 = 15d;
CAPCOL_24 = J.A(12606090d, 13658730d, 14195274d, 9067216d);
v3_25 = (Val)new Three.Vector3();
Cap_26.Setup(default(Val));
Cap_26.ctor = (Fn)J.F1(Cap_26_ctor).o;
Cap_26.Method(N.pillar, J.F4(Cap_26_pillar));
Cap_26.Method(N.capOn, J.F2(Cap_26_capOn));
Cap_26.Method(N.addShroom, J.F3(Cap_26_addShroom));
Cap_26.Method(N.shape, J.F2(Cap_26_shape));
Cap_26.Method(N.grow, J.F2(Cap_26_grow));
Cap_26.Method(N.capAt, J.F1(Cap_26_capAt));
Cap_26.Method(N.lights, J.F0(Cap_26_lights));
Cap_26.Method(N.restore, J.F0(Cap_26_restore));
Cap_26.Method(N.lightLamp, J.F2(Cap_26_lightLamp));
Cap_26.Method(N.fireAt, J.F2(Cap_26_fireAt));
Cap_26.Method(N.waterAt, J.F2(Cap_26_waterAt));
Cap_26.Method(N.gust, J.F2(Cap_26_gust));
Cap_26.Method(N.pound, J.F1(Cap_26_pound));
Cap_26.Method(N.targets, J.F3(Cap_26_targets));
Cap_26.Method(N.solidHit, J.F0(Cap_26_solidHit));
Cap_26.Method(N.interact, J.F0(Cap_26_interact));
Cap_26.Method(N.update, J.F1(Cap_26_update));
SPOTS_28 = J.A();
return default(Val);
}
public static Val Cap_26_ctor(Val self, Val G_30) { Val s_31 = default(Val);
Val lv_34 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_30);
s_31 = J.Get(G_30, N.scene, ref S[1]);
Val st_32 = J.Get(G_30, N.state, ref S[2]);
_ = J.Set(st_32, N.cap, ref S[4], (J.T(out Val t1, J.Get(st_32, N.cap, ref S[3])) ? t1 : (Val)J.O0()));
Val S_33 = J.Get(st_32, N.cap, ref S[5]);
_ = J.Set(S_33, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_33, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
_ = J.Set(S_33, N.sizes, ref S[9], (J.T(out Val t3, J.Get(S_33, N.sizes, ref S[8])) ? t3 : J.A()));
_ = J.Set(S_33, N.dirs, ref S[11], (J.T(out Val t4, J.Get(S_33, N.dirs, ref S[10])) ? t4 : J.A()));
_ = J.Set(self, N.C, ref S[12], M_world.P_134((Val)("cap"), 0d, 0d, 0d));
_ = J.Set(self, N.t, ref S[13], 0d);
_ = J.Set(self, N.shrooms, ref S[14], J.A());
_ = J.Set(self, N.chain, ref S[15], Lib.New_Set());
lv_34 = J.Set(self, N.lv, ref S[20], J.F1((_2, o_48) => { _ = J.Set(J.Get(o_48, N.userData, ref S[17]), N.level, ref S[18], "cap");
_ = J.M(s_31, N.add, ref S[19], o_48);
return o_48;
}));
_ = J.Set(self, N.stalkM, ref S[21], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 15260872d, true))));
_ = J.Set(self, N.rockM, ref S[22], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 4866640d, true))));
Val W_35(Val a_49, double dx_50, double dz_51) => J.M(J.M(a_49, N.clone, ref S[23]), N.add, ref S[24], (Val)new Three.Vector3(dx_50, 0d, dz_51));
Val snap_36(Val p_52) { _ = J.Set(p_52, N.y, ref S[28], M_world.groundAt_132(J.Xn(p_52, ref S[25]), J.Zn(p_52, ref S[26]), (J.Yn(p_52, ref S[27]) + 8d)));
return p_52;
}
Val E_37 = M_world.P_134((Val)("cap"), 30d, 0d, 0d);
Val eTop_38 = J.M(self, N.pillar, ref S[29], E_37, 6d, 9.5d, J.Get(self, N.rockM, ref S[30]));
_ = J.M(self, N.addShroom, ref S[31], snap_36(W_35(E_37, (-7.4d), 0d)), 1d);
Val isl_39 = J.M(M_world.ISLANDS_116, N.find, ref S[32], J.F1((_5, i_53) => (Val)(J.Eq(J.Get(i_53, N.id, ref S[33]), (Val)("capW")))));
Val wTop_40 = snap_36((Val)new Three.Vector3(J.Get(isl_39, N.cx, ref S[34]), (J.Gn(isl_39, N.cy, ref S[35]) + 4d), J.Get(isl_39, N.cz, ref S[36])));
_ = J.M(self, N.addShroom, ref S[37], snap_36(M_world.P_134((Val)("cap"), (-41d), 0d, 0d)), 1d);
Val Q_41 = M_world.P_134((Val)("cap"), 0d, (-32d), 0d);
{ double k_54 = 0d;
for (; (k_54 < 18d); k_54++) { { double a_55 = ((k_54 / 18d) * 6.283d);
if ((Math.Abs(Lib.Atan2(Lib.Sin((a_55 - (Math.PI / 2d))), Lib.Cos((a_55 - (Math.PI / 2d))))) < 0.2d)) { continue;
}
Val p_56 = snap_36(W_35(Q_41, (Lib.Cos(a_55) * 9d), (Lib.Sin(a_55) * 9d)));
Val m_57 = J.C(lv_34, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 1.8d, 20d, 7d), J.Get(self, N.rockM, ref S[38])));
_ = J.M(J.M(J.Get(m_57, N.position, ref S[39]), N.copy, ref S[40], p_56), N.setY, ref S[41], (J.Yn(p_56, ref S[42]) + 8d));
_ = J.Set(m_57, N.castShadow, ref S[43], true);
_ = J.M(M_world.colliders_141, N.push, ref S[44], J.O(L1, J.X(p_56, ref S[45]), J.Z(p_56, ref S[46]), 1.7d, (J.Yn(p_56, ref S[47]) + 18d)));
} } }
Val ledge_42 = J.M(self, N.pillar, ref S[48], Q_41, 3d, 8d, J.Get(self, N.rockM, ref S[49]));
_ = J.Set(self, N.puff, ref S[51], J.M(self, N.addShroom, ref S[50], snap_36(W_35(Q_41, 0d, 9d)), 3d, J.O(L2, true)));
_ = J.M(self, N.addShroom, ref S[52], snap_36(W_35(Q_41, 2.6d, 3.2d)), 3d);
Val NP_43 = W_35(Q_41, 0d, (-5.6d));
_ = J.Set(NP_43, N.y, ref S[54], J.Y(Q_41, ref S[53]));
_ = snap_36(NP_43);
Val nTop_44 = J.M(self, N.pillar, ref S[55], NP_43, 2.4d, 15d, J.Get(self, N.rockM, ref S[56]));
_ = J.M(self, N.addShroom, ref S[57], J.M(W_35(ledge_42, 0d, (-1.6d)), N.setY, ref S[58], J.Y(ledge_42, ref S[59])), 0d, J.O(L3, true));
_ = J.Set(self, N.lamps, ref S[91], J.M(J.A(eTop_38, wTop_40, nTop_44), N.map, ref S[60], J.F2((_6, p_58, i_59) => { Val g_60 = J.C(lv_34, (Val)new Three.Group());
_ = J.M(J.Get(g_60, N.position, ref S[61]), N.copy, ref S[62], p_58);
Val stalk_61 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.35d, 0.5d, 1.4d, 8d), J.Get(self, N.stalkM, ref S[63]));
_ = J.Set(J.Get(stalk_61, N.position, ref S[65]), N.y, ref S[66], 0.7d);
_ = J.M(g_60, N.add, ref S[67], stalk_61);
Val capM_62 = (Val)new Three.MeshLambertMaterial(J.O(L4, 4872810d, 658964d));
Val cap_63 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1.2d, 14d, 8d, 0d, 6.283d, 0d, (Math.PI / 2d)), capM_62);
_ = J.Set(J.Get(cap_63, N.position, ref S[69]), N.y, ref S[70], 1.3d);
_ = J.Set(J.Get(cap_63, N.scale, ref S[72]), N.y, ref S[73], 0.6d);
_ = J.M(g_60, N.add, ref S[74], cap_63);
Val glow_64 = M_fx.glowSprite_24((Val)(10158032d), 0.01d, 0.95d);
_ = J.Set(J.Get(glow_64, N.position, ref S[76]), N.y, ref S[77], 1.8d);
_ = J.M(g_60, N.add, ref S[78], glow_64);
Val beam_65 = M_fx.lightBeam_29((Val)(10158032d), 40d, 1d);
_ = J.M(J.Get(beam_65, N.position, ref S[79]), N.copy, ref S[80], p_58);
_ = J.Set(beam_65, N.visible, ref S[81], false);
_ = J.C(lv_34, beam_65);
_ = J.M(J.Get(G_30, N.platforms, ref S[82]), N.push, ref S[83], J.O(L5, J.X(p_58, ref S[84]), J.Z(p_58, ref S[85]), 1.2d, (J.Yn(p_58, ref S[86]) + 2d), (J.Yn(p_58, ref S[87]) + 1.6d), true));
return J.O(L6, i_59, p_58, J.M(J.M(p_58, N.clone, ref S[88]), N.setY, ref S[89], (J.Yn(p_58, ref S[90]) + 2d)), g_60, cap_63, capM_62, glow_64, beam_65, false, 0d);
})));
_ = J.Set(self, N.heart, ref S[92], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("cap"), 0d, 0d, 0d), s_31, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[93]), N.mat, ref S[94]), N.color, ref S[95]), N.setHex, ref S[96], 14196991d);
{ Val BP_66 = M_world.P_134((Val)("cap"), (-16d), 18d, 0d);
Val bTop_67 = J.M(self, N.pillar, ref S[97], BP_66, 2d, 11d, J.Get(self, N.rockM, ref S[98]));
_ = J.M(self, N.addShroom, ref S[99], snap_36(W_35(BP_66, 3.6d, 0d)), 3d);
Val Qs_68 = J.Get(G_30, N.quests, ref S[100]);
_ = J.SetK(J.Get(Qs_68, N.blossoms, ref S[105]), "cap-high", J.New((Val)M_quests.Blossom_17, "cap-high", "cap", J.M(J.M(bTop_67, N.clone, ref S[102]), N.setY, ref S[103], (J.Yn(bTop_67, ref S[104]) + 1.3d)), s_31));
_ = J.M(J.Get(Qs_68, N.summits, ref S[106]), N.push, ref S[107], J.New((Val)M_quests.Summit_26, "cap-high", bTop_67, 1.6d));
_ = J.Set(Qs_68, N.all, ref S[109], Lib.Object_values(J.Get(Qs_68, N.blossoms, ref S[108])));
}
Val R_45 = mulberry_27(2323d);
Val keep_46 = J.A(J.A(30d, 0d), J.A((-41d), 0d), J.A(0d, (-32d)), J.A((-16d), 18d), J.A(25d, 0d));
{ double i_69 = 0d;
for (; (i_69 < 40d); i_69++) { { double lx_72 = default(double);
double lz_73 = default(double);
double a_70 = (J.N(J.C(R_45)) * 6.283d);
double dd_71 = (9d + (J.N(J.C(R_45)) * 34d));
lx_72 = (Lib.Cos(a_70) * dd_71);
lz_73 = (Lib.Sin(a_70) * dd_71);
if ((J.T(J.M(keep_46, N.some, ref S[110], J.F1((_7, p7_0) => { Val x_80 = J.At(p7_0, 0d);
Val z_81 = J.At(p7_0, 1d);
return (Val)((Lib.Hypot((lx_72 - J.N(x_80)), (lz_73 - J.N(z_81))) < 9d)); }))) || ((Math.Abs(lx_72) < 4d) && (lz_73 > 4d)))) { continue;
}
Val p_74 = M_world.P_134((Val)("cap"), lx_72, lz_73, 0d);
double h_75 = (2d + (J.N(J.C(R_45)) * 5d));
double sc_76 = (1d + (J.N(J.C(R_45)) * 1.6d));
Val g_77 = J.C(lv_34, (Val)new Three.Group());
_ = J.M(J.Get(g_77, N.position, ref S[111]), N.copy, ref S[112], p_74);
Val st2_78 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((0.25d * sc_76), (0.35d * sc_76), h_75, 7d), J.Get(self, N.stalkM, ref S[113]));
_ = J.Set(J.Get(st2_78, N.position, ref S[115]), N.y, ref S[116], (h_75 / 2d));
_ = J.M(g_77, N.add, ref S[117], st2_78);
Val cp_79 = J.M(self, N.capOn, ref S[118], J.At(CAPCOL_24, (i_69 % 4d)), i_69);
_ = J.Set(J.Get(cp_79, N.position, ref S[120]), N.y, ref S[121], h_75);
_ = J.M(J.Get(cp_79, N.scale, ref S[122]), N.set, ref S[123], (1.15d * sc_76), (0.68d * sc_76), (1.15d * sc_76));
_ = J.M(J.Get(cp_79, N.rotation, ref S[124]), N.set, ref S[125], (Lib.Sin((i_69 * 2.1d)) * 0.12d), i_69, (Lib.Cos((i_69 * 1.7d)) * 0.12d));
_ = J.Set(st2_78, N.castShadow, ref S[126], true);
_ = J.M(g_77, N.add, ref S[127], cp_79);
_ = J.M(M_world.colliders_141, N.push, ref S[128], J.O(L1, J.X(p_74, ref S[129]), J.Z(p_74, ref S[130]), ((0.35d * sc_76) + 0.2d), (J.Yn(p_74, ref S[131]) + h_75)));
} } }
Val foes_47 = J.M(J.A(J.A(16d, 22d, 0d), J.A((-20d), 10d, 0d), J.A(20d, (-16d), 1d), J.A((-24d), (-14d), 1d), J.A(10d, (-10d), 0d), J.A(36d, 14d, 0d)), N.map, ref S[132], J.F1((_8, p8_0) => { Val x_82 = J.At(p8_0, 0d);
Val z_83 = J.At(p8_0, 1d);
Val k_84 = J.At(p8_0, 2d);
Val g_85 = (J.T(k_84) ? J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("cap"), J.N(x_82), J.N(z_83), 3d), s_31, "cap") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("cap"), J.N(x_82), J.N(z_83), 0d), s_31, "cap"));
_ = J.Set(J.Get(J.Get(g_85, N.obj, ref S[135]), N.userData, ref S[136]), N.level, ref S[137], "cap");
return g_85;
}));
_ = J.MN(J.Get(G_30, N.gloomlings, ref S[138]), N.push, ref S[139], J.A0().AddAll(foes_47));
return default(Val);
}
public static Val Cap_26_pillar(Val self, Val p_86, Val r_87, Val h_88, Val mat_89) { Val G_90 = J.Get(self, N.G, ref S[140]);
Val m_91 = J.M(self, N.lv, ref S[141], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_87, (J.N(r_87) * 1.2d), J.Add(h_88, (Val)(3d)), 9d), mat_89));
_ = J.M(J.M(J.Get(m_91, N.position, ref S[142]), N.copy, ref S[143], p_86), N.setY, ref S[144], (J.Yn(p_86, ref S[145]) + ((J.N(h_88) - 3d) / 2d)));
_ = J.Set(m_91, N.castShadow, ref S[146], true);
_ = J.M(J.Get(G_90, N.platforms, ref S[147]), N.push, ref S[148], J.O(L5, J.X(p_86, ref S[149]), J.Z(p_86, ref S[150]), r_87, J.Add(J.Y(p_86, ref S[151]), h_88), (J.Yn(p_86, ref S[152]) - 3d), true));
_ = J.M(M_world.colliders_141, N.push, ref S[153], J.O(L7, J.X(p_86, ref S[154]), J.Z(p_86, ref S[155]), r_87, J.Add(J.Y(p_86, ref S[156]), h_88), true));
return J.M(J.M(p_86, N.clone, ref S[157]), N.setY, ref S[158], J.Add(J.Y(p_86, ref S[159]), h_88));
}
public static Val Cap_26_capOn(Val self, Val color_92, Val i_93) { Val m_94 = (Val)new Three.Mesh(J.C(M_flora.capGeo_35), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, color_92, true))));
_ = J.Set(m_94, N.castShadow, ref S[160], true);
_ = (J.NN(out Val t14, J.Get(self, N.gillM, ref S[161])) ? t14 : (Val)J.Set(self, N.gillM, ref S[162], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L9, 15785156d, true, Three.DoubleSide)))));
_ = J.M(m_94, N.add, ref S[163], (Val)new Three.Mesh(J.C(M_flora.gillGeo_36), J.Get(self, N.gillM, ref S[164])));
_ = (J.NN(out Val t15, J.Get(self, N.spotM, ref S[165])) ? t15 : (Val)J.Set(self, N.spotM, ref S[166], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 16314078d, 2762272d)))));
_ = J.M(m_94, N.add, ref S[167], (Val)new Three.Mesh(spotGeo_29((J.N(i_93) % 6d)), J.Get(self, N.spotM, ref S[168])));
return m_94;
}
public static Val Cap_26_addShroom(Val self, Val base_95, Val size_96, Val p11_2) { Val o_97 = J.Def(p11_2) ? p11_2 : (Val)J.O0();
Val G_98 = J.Get(self, N.G, ref S[169]);
Val S_99 = J.Get(J.Get(G_98, N.state, ref S[170]), N.cap, ref S[171]);
double i_100 = J.Len(J.Get(self, N.shrooms, ref S[172]));
Val g_101 = J.M(self, N.lv, ref S[173], (Val)new Three.Group());
_ = J.M(J.Get(g_101, N.position, ref S[174]), N.copy, ref S[175], base_95);
Val stalk_102 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.3d, 0.42d, 1d, 8d), J.Get(self, N.stalkM, ref S[176]));
_ = J.M(g_101, N.add, ref S[177], stalk_102);
Val cap_103 = J.M(self, N.capOn, ref S[178], (J.T(J.Get(o_97, N.puff, ref S[179])) ? (Val)(9079440d) : J.At(CAPCOL_24, (i_100 % 4d))), i_100);
_ = J.M(g_101, N.add, ref S[180], cap_103);
Val arrow_104 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.3d, 0.9d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L10, 10152191d)));
_ = J.Set(arrow_104, N.visible, ref S[181], false);
_ = J.M(g_101, N.add, ref S[182], arrow_104);
Val col_105 = J.O(L11, J.X(base_95, ref S[183]), J.Z(base_95, ref S[184]), 0.5d, (J.Yn(base_95, ref S[185]) - 5d), (J.Yn(base_95, ref S[186]) - 1d));
_ = J.M(M_world.colliders_141, N.push, ref S[187], col_105);
Val m_106 = J.O(L12, i_100, base_95, g_101, stalk_102, cap_103, arrow_104, col_105, !!J.T(J.Get(o_97, N.puff, ref S[188])), (J.NN(out Val t16, J.At(J.Get(S_99, N.sizes, ref S[189]), i_100)) ? t16 : size_96), Val.Null, (-1d), 0d, J.O(L13, J.X(base_95, ref S[190]), J.Z(base_95, ref S[191]), 1d, J.Y(base_95, ref S[192]), (J.Yn(base_95, ref S[193]) - 0.4d), false, 0d));
if (J.T(J.At(J.Get(S_99, N.dirs, ref S[194]), i_100))) { _ = J.Set(m_106, N.dir, ref S[197], (Val)new Three.Vector3(J.At(J.At(J.Get(S_99, N.dirs, ref S[195]), i_100), 0d), 0d, J.At(J.At(J.Get(S_99, N.dirs, ref S[196]), i_100), 1d)));
}
_ = J.M(J.Get(G_98, N.platforms, ref S[198]), N.push, ref S[199], J.Get(m_106, N.plat, ref S[200]));
_ = J.M(J.Get(self, N.shrooms, ref S[201]), N.push, ref S[202], m_106);
_ = J.M(self, N.shape, ref S[203], m_106, true);
return m_106;
}
public static Val Cap_26_shape(Val self, Val m_107, Val now_108) { Val s_109 = J.Get(m_107, N.size, ref S[204]);
Val G_110 = J.Get(self, N.G, ref S[205]);
_ = J.Set(m_107, N.shown, ref S[207], (J.T(now_108) ? s_109 : J.Get(m_107, N.shown, ref S[206])));
Val tilt_111 = (J.T(out Val t17, J.Get(m_107, N.dir, ref S[208])) ? (Val)(!J.T(J.Get(m_107, N.puff, ref S[209]))) : t17);
_ = Lib.Object_assign(J.Get(m_107, N.plat, ref S[210]), J.O(L14, (J.N(J.GetK(CR_21, s_109)) * 0.92d), J.Add(J.Add(J.Y(J.Get(m_107, N.@base, ref S[211]), ref S[212]), J.GetK(H_20, s_109)), (Val)((J.N(J.GetK(CR_21, s_109)) * 0.35d))), (J.N(s_109) > 0d), (J.T(J.Get(m_107, N.puff, ref S[213])) ? (Val)(0d) : J.GetK(B_22, s_109)), ((J.T(tilt_111) && (J.N(s_109) > 0d)) ? J.O(L15, (J.Xn(J.Get(m_107, N.dir, ref S[214]), ref S[215]) * (5d + (3.5d * J.N(s_109)))), (J.Zn(J.Get(m_107, N.dir, ref S[216]), ref S[217]) * (5d + (3.5d * J.N(s_109)))), 0.6d) : Val.Null)));
_ = J.Set(J.Get(m_107, N.plat, ref S[221]), N.bottom, ref S[222], (J.N(J.Get(J.Get(m_107, N.plat, ref S[219]), N.top, ref S[220])) - 0.4d));
_ = J.Set(J.Get(m_107, N.col, ref S[225]), N.r, ref S[226], (J.T(J.Get(m_107, N.puff, ref S[224])) ? J.GetK(CR_21, s_109) : (Val)(0.42d)));
_ = J.Set(J.Get(m_107, N.col, ref S[233]), N.top, ref S[234], ((J.T(J.Get(m_107, N.puff, ref S[228])) && (J.N(s_109) >= 2d)) ? (J.N(J.Get(J.Get(m_107, N.plat, ref S[229]), N.top, ref S[230])) - 0.2d) : (J.N(J.Add(J.Y(J.Get(m_107, N.@base, ref S[231]), ref S[232]), J.GetK(H_20, s_109))) - 0.2d)));
_ = J.Set(J.Get(m_107, N.arrow, ref S[236]), N.visible, ref S[237], (!!J.T(tilt_111) && (J.N(s_109) > 0d)));
if (J.T(J.Get(J.Get(m_107, N.arrow, ref S[238]), N.visible, ref S[239]))) { _ = J.M(J.Get(J.Get(m_107, N.arrow, ref S[240]), N.position, ref S[241]), N.set, ref S[242], (J.Xn(J.Get(m_107, N.dir, ref S[243]), ref S[244]) * J.N(J.Add(J.GetK(CR_21, s_109), (Val)(0.6d)))), J.Add(J.GetK(H_20, s_109), (Val)(0.5d)), (J.Zn(J.Get(m_107, N.dir, ref S[245]), ref S[246]) * J.N(J.Add(J.GetK(CR_21, s_109), (Val)(0.6d)))));
_ = J.M(J.Get(J.Get(m_107, N.arrow, ref S[247]), N.quaternion, ref S[248]), N.setFromUnitVectors, ref S[249], (Val)new Three.Vector3(0d, 1d, 0d), J.Get(m_107, N.dir, ref S[250]));
}
_ = J.SetK(J.Get(J.Get(J.Get(G_110, N.state, ref S[255]), N.cap, ref S[256]), N.sizes, ref S[257]), J.Get(m_107, N.i, ref S[254]), s_109);
_ = J.SetK(J.Get(J.Get(J.Get(G_110, N.state, ref S[269]), N.cap, ref S[270]), N.dirs, ref S[271]), J.Get(m_107, N.i, ref S[261]), (J.T(J.Get(m_107, N.dir, ref S[262])) ? J.A(J.N(J.M(J.X(J.Get(m_107, N.dir, ref S[263]), ref S[264]), N.toFixed, ref S[265], 3d)), J.N(J.M(J.Z(J.Get(m_107, N.dir, ref S[266]), ref S[267]), N.toFixed, ref S[268], 3d))) : Val.Null));
return default(Val);
}
public static Val Cap_26_grow(Val self, Val m_112, Val d_113) { Val was_114 = J.Get(m_112, N.size, ref S[272]);
_ = J.Set(m_112, N.size, ref S[274], Lib.Max(0d, Lib.Min(3d, J.N(J.Add(J.Get(m_112, N.size, ref S[273]), d_113)))));
if (J.Eq(J.Get(m_112, N.size, ref S[275]), was_114)) { return (Val)(false);
}
if ((J.Eq(J.Get(m_112, N.size, ref S[276]), (Val)(0d)) && J.T(J.Get(m_112, N.dir, ref S[277])))) { _ = J.Set(m_112, N.dir, ref S[278], Val.Null);
if (J.T(J.Get(J.Get(J.Get(self, N.G, ref S[279]), N.state, ref S[280]), N.sporeway, ref S[281]))) { _ = J.Set(J.Get(J.Get(J.Get(self, N.G, ref S[285]), N.state, ref S[286]), N.sporeway, ref S[287]), N.straight, ref S[288], 1d);
}
}
_ = J.M(self, N.shape, ref S[289], m_112);
Val at_115 = J.M(J.M(J.Get(m_112, N.@base, ref S[290]), N.clone, ref S[291]), N.setY, ref S[292], J.Add(J.Y(J.Get(m_112, N.@base, ref S[293]), ref S[294]), J.GetK(H_20, J.Get(m_112, N.size, ref S[295]))));
_ = M_audio.sfx_20((Val)(((J.N(d_113) > 0d) ? "tide" : "burn")), 1d);
_ = M_fx.burst_22(at_115, J.O(L16, 26d, ((J.N(d_113) > 0d) ? 10146047d : 16747072d), 4d, 0.6d, 0.45d, 2d));
_ = J.M(J.Get(self, N.G, ref S[296]), N.hintOnce, ref S[297], ((J.N(d_113) > 0d) ? "cap-grow" : "cap-shrink"), ((J.N(d_113) > 0d) ? "Water makes a cap grow: the bigger it is, the higher it throws you." : "Fire shrinks a cap."), 6d);
_ = J.M(J.Get(self, N.G, ref S[298]), N.save, ref S[299]);
return (Val)(true);
}
public static Val Cap_26_capAt(Val self, Val m_116) { return J.M(J.M(J.Get(m_116, N.@base, ref S[300]), N.clone, ref S[301]), N.setY, ref S[302], J.Add(J.Add(J.Y(J.Get(m_116, N.@base, ref S[303]), ref S[304]), J.GetK(H_20, J.Get(m_116, N.size, ref S[305]))), (Val)(0.4d)));
}
public static Val Cap_26_lights(Val self) { return J.Get(self, N.lamps, ref S[306]);
}
public static Val Cap_26_restore(Val self) { Val S_117 = default(Val);
S_117 = J.Get(J.Get(J.Get(self, N.G, ref S[307]), N.state, ref S[308]), N.cap, ref S[309]);
_ = J.M(J.Get(self, N.lamps, ref S[310]), N.forEach, ref S[311], J.F2((_17, l_118, i_119) => { if (J.T(J.GetK(J.Get(S_117, N.lamps, ref S[312]), i_119))) { _ = J.M(self, N.lightLamp, ref S[313], l_118, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[314]), N.setProgress, ref S[315], J.Len(J.M(J.Get(S_117, N.lamps, ref S[316]), N.filter, ref S[317], Lib.g_Boolean)));
return default(Val);
}
public static Val Cap_26_lightLamp(Val self, Val l_120, Val quiet_121) { Val G_122 = J.Get(self, N.G, ref S[318]);
Val S_123 = J.Get(J.Get(G_122, N.state, ref S[319]), N.cap, ref S[320]);
if (J.T(J.Get(l_120, N.lit, ref S[321]))) { return default(Val);
}
_ = J.Set(l_120, N.lit, ref S[322], true);
_ = J.Set(l_120, N.radius, ref S[323], 15d);
_ = J.M(J.Get(J.Get(l_120, N.capM, ref S[324]), N.color, ref S[325]), N.setHex, ref S[326], 10158032d);
_ = J.M(J.Get(J.Get(l_120, N.capM, ref S[327]), N.emissive, ref S[328]), N.setHex, ref S[329], 2787936d);
_ = J.Set(J.Get(l_120, N.beam, ref S[331]), N.visible, ref S[332], true);
_ = J.SetK(J.Get(S_123, N.lamps, ref S[335]), J.Get(l_120, N.i, ref S[334]), 1d);
if (J.T(quiet_121)) { return default(Val);
}
double n_124 = J.Len(J.M(J.Get(S_123, N.lamps, ref S[336]), N.filter, ref S[337], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[338]), N.setProgress, ref S[339], n_124);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(0.8d, 0.7d, 300d);
_ = M_fx.burst_22(J.Get(l_120, N.top, ref S[340]), J.O(L16, 70d, 10158032d, 8d, 1d, 0.5d, 3d));
if ((n_124 < 3d)) { _ = J.M(J.Get(G_122, N.ui, ref S[341]), N.banner, ref S[342], "a glowcap shines", string.Concat(J.S(n_124), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_122, N.ui, ref S[343]), N.objective, ref S[344], string.Concat("Light the three glowcaps of Capwood &nbsp; ", J.S(n_124), " / 3"), 9d);
} else { _ = J.M(J.Get(G_122, N.ui, ref S[345]), N.banner, ref S[346], "all three shine", "The Cap Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_122, N.ui, ref S[347]), N.objective, ref S[348], "Wake the Cap Heart", 14d);
}
_ = J.M(G_122, N.save, ref S[349]);
return default(Val);
}
public static Val Cap_26_fireAt(Val self, Val pos_125, Val r_126) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[350]), N.level, ref S[351]), (Val)("cap"))) { return (Val)(false);
}
bool hit_127 = false;
{ Arr t28 = J.It(J.Get(self, N.shrooms, ref S[352])); for (int it28 = 0; it28 < t28.n; it28++) { Val m_128 = t28.a[it28];
{ if ((J.N(J.M(J.M(self, N.capAt, ref S[356], m_128), N.distanceTo, ref S[357], pos_125)) < J.N(J.Add(J.Add(r_126, J.GetK(CR_21, J.Get(m_128, N.size, ref S[358]))), (Val)(0.6d))))) { _ = J.M(self, N.grow, ref S[359], m_128, (-1d));
_ = (hit_127 = true);
}
} } }
{ Arr t29 = J.It(J.Get(self, N.lamps, ref S[360])); for (int it29 = 0; it29 < t29.n; it29++) { Val l_129 = t29.a[it29];
{ if ((!J.T(J.Get(l_129, N.lit, ref S[361])) && (J.N(J.M(J.Get(l_129, N.top, ref S[364]), N.distanceTo, ref S[365], pos_125)) < J.N(J.Add(r_126, (Val)(1.4d)))))) { _ = (hit_127 = true);
_ = J.M(J.Get(self, N.G, ref S[366]), N.hintOnce, ref S[367], "cap-glow", "A glowcap. It lights when you ground-pound it: jump on top and press dodge in the air.", 7d);
}
} } }
return (Val)(hit_127);
}
public static Val Cap_26_waterAt(Val self, Val pos_130, Val r_131) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[368]), N.level, ref S[369]), (Val)("cap"))) { return (Val)(false);
}
bool hit_132 = false;
{ Arr t30 = J.It(J.Get(self, N.shrooms, ref S[370])); for (int it30 = 0; it30 < t30.n; it30++) { Val m_133 = t30.a[it30];
{ if ((J.N(J.M(J.M(self, N.capAt, ref S[374], m_133), N.distanceTo, ref S[375], pos_130)) < J.N(J.Add(J.Add(r_131, J.GetK(CR_21, J.Get(m_133, N.size, ref S[376]))), (Val)(0.6d))))) { _ = J.M(self, N.grow, ref S[377], m_133, 1d);
_ = (hit_132 = true);
}
} } }
return (Val)(hit_132);
}
public static Val Cap_26_gust(Val self, Val pl_134, Val f_135) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[378]), N.level, ref S[379]), (Val)("cap"))) { return default(Val);
}
{ Arr t31 = J.It(J.Get(self, N.shrooms, ref S[380])); for (int it31 = 0; it31 < t31.n; it31++) { Val m_136 = t31.a[it31];
{ if ((J.T(J.Get(m_136, N.puff, ref S[381])) || J.Eq(J.Get(m_136, N.size, ref S[382]), (Val)(0d)))) { continue;
}
Val q_137 = J.M(self, N.capAt, ref S[383], m_136);
double dx_138 = (J.Xn(q_137, ref S[384]) - J.Xn(J.Get(pl_134, N.pos, ref S[385]), ref S[386]));
double dz_139 = (J.Zn(q_137, ref S[387]) - J.Zn(J.Get(pl_134, N.pos, ref S[388]), ref S[389]));
double d_140 = Lib.Hypot(dx_138, dz_139);
if ((((d_140 < 9d) && (Math.Abs(((J.Yn(q_137, ref S[393]) - J.Yn(J.Get(pl_134, N.pos, ref S[394]), ref S[395])) - 1d)) < 4d)) && ((d_140 < 2.5d) || ((((dx_138 * J.Xn(f_135, ref S[398])) + (dz_139 * J.Zn(f_135, ref S[399]))) / d_140) > 0.6d)))) { _ = J.Set(m_136, N.dir, ref S[403], J.M((Val)new Three.Vector3(J.X(f_135, ref S[400]), 0d, J.Z(f_135, ref S[401])), N.normalize, ref S[402]));
_ = J.M(self, N.shape, ref S[404], m_136);
_ = M_audio.sfx_20((Val)("gust"), 1d);
_ = M_fx.burst_22(q_137, J.O(L17, 20d, 10152191d, 5d, 0.5d, 0.4d));
_ = J.M(J.Get(self, N.G, ref S[405]), N.hintOnce, ref S[406], "cap-tilt", "The gust tilted the cap: now it throws you that way. The bigger the cap, the further it throws.", 6d);
_ = J.M(J.Get(self, N.G, ref S[407]), N.save, ref S[408]);
}
} } }
return default(Val);
}
public static Val Cap_26_pound(Val self, Val p_141) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[409]), N.level, ref S[410]), (Val)("cap"))) { return default(Val);
}
{ Arr t32 = J.It(J.Get(self, N.lamps, ref S[411])); for (int it32 = 0; it32 < t32.n; it32++) { Val l_142 = t32.a[it32];
{ if (((!J.T(J.Get(l_142, N.lit, ref S[412])) && (Lib.Hypot((J.Xn(p_141, ref S[419]) - J.Xn(J.Get(l_142, N.pos, ref S[420]), ref S[421])), (J.Zn(p_141, ref S[422]) - J.Zn(J.Get(l_142, N.pos, ref S[423]), ref S[424]))) < 2d)) && (Math.Abs((J.Yn(p_141, ref S[428]) - J.Yn(J.Get(l_142, N.top, ref S[429]), ref S[430]))) < 1.2d))) { _ = J.M(self, N.lightLamp, ref S[431], l_142);
}
} } }
return default(Val);
}
public static Val Cap_26_targets(Val self, Val consider_143, Val wantFire_144, Val wantWater_145) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[432]), N.level, ref S[433]), (Val)("cap"))) { return default(Val);
}
Val p_146 = J.Get(J.Get(J.Get(self, N.G, ref S[434]), N.player, ref S[435]), N.pos, ref S[436]);
{ Arr t33 = J.It(J.Get(self, N.shrooms, ref S[437])); for (int it33 = 0; it33 < t33.n; it33++) { Val m_147 = t33.a[it33];
{ Val q_148 = J.M(self, N.capAt, ref S[438], m_147);
if ((Math.Abs((J.Yn(q_148, ref S[441]) - J.Yn(p_146, ref S[442]))) > 7d)) { continue;
}
if ((J.T(wantWater_145) && (J.N(J.Get(m_147, N.size, ref S[444])) < 3d))) { _ = J.C(consider_143, q_148, 0.12d);
}
if (((J.T(wantFire_144) && (J.N(J.Get(m_147, N.size, ref S[446])) > 0d)) && J.T(J.Get(m_147, N.puff, ref S[447])))) { _ = J.C(consider_143, q_148, 0.15d);
}
} } }
return default(Val);
}
public static Val Cap_26_solidHit(Val self) { return (Val)(false);
}
public static Val Cap_26_interact(Val self) { return Val.Null;
}
public static Val Cap_26_update(Val self, Val dt_149) { Val G_150 = J.Get(self, N.G, ref S[448]);
_ = J.Set(self, N.t, ref S[450], J.Add(J.Get(self, N.t, ref S[449]), dt_149));
_ = J.M(J.Get(self, N.heart, ref S[451]), N.update, ref S[452], dt_149, G_150);
if (J.T((J.NN(out Val t34, J.Get(G_150, N.charms, ref S[453])) ? J.M(t34, N.on, ref S[454], "spore") : default(Val)))) { Val pl_151 = J.Get(G_150, N.player, ref S[455]);
Val p_152 = J.Get(pl_151, N.pos, ref S[456]);
if (((J.Yn(J.Get(pl_151, N.vel, ref S[459]), ref S[460]) < (-2d)) && !J.T(J.Get(pl_151, N.grounded, ref S[461])))) { { Arr t35 = J.It(J.Get(G_150, N.gloomlings, ref S[462])); for (int it35 = 0; it35 < t35.n; it35++) { Val g_153 = t35.a[it35];
{ if ((J.T(J.Get(g_153, N.dead, ref S[463])) || J.T(J.Get(g_153, N.boss, ref S[464])))) { continue;
}
double dy_154 = (J.Yn(p_152, ref S[465]) - J.Yn(J.Get(g_153, N.pos, ref S[466]), ref S[467]));
if ((((Lib.Hypot((J.Xn(p_152, ref S[474]) - J.Xn(J.Get(g_153, N.pos, ref S[475]), ref S[476])), (J.Zn(p_152, ref S[477]) - J.Zn(J.Get(g_153, N.pos, ref S[478]), ref S[479]))) < 1.3d) && (dy_154 > 0.4d)) && (dy_154 < 1.9d))) { _ = J.M(g_153, N.damage, ref S[480], 1d, J.M(J.Get(g_153, N.pos, ref S[481]), N.clone, ref S[482]), G_150, 1d);
if (!J.T(J.Get(g_153, N.dead, ref S[483]))) { _ = J.Set(g_153, N.stun, ref S[485], Lib.Max((J.T(out double t36, J.Gn(g_153, N.stun, ref S[484])) ? t36 : 0d), 1.2d));
}
_ = J.Set(J.Get(pl_151, N.vel, ref S[487]), N.y, ref S[488], 15d);
_ = J.Set(pl_151, N.launched, ref S[489], true);
_ = J.Set(pl_151, N.airDodged, ref S[490], false);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(p_152, J.O(L18, 16d, 14196991d, 4d, 0.4d, 0.4d, true));
break;
}
} } }
}
}
if (!J.Eq(J.Get(G_150, N.level, ref S[491]), (Val)("cap"))) { return default(Val);
}
{ Val pl_155 = default(Val);
pl_155 = J.Get(G_150, N.player, ref S[492]);
{ Arr t38 = J.It(J.Get(self, N.shrooms, ref S[493])); for (int it38 = 0; it38 < t38.n; it38++) { Val m_156 = t38.a[it38];
{ if (((J.Gn(J.Get(m_156, N.plat, ref S[496]), N.bounceT, ref S[497]) > 0.3d) && !J.T(J.Get(m_156, N.counted, ref S[498])))) { _ = J.Set(m_156, N.counted, ref S[499], true);
_ = J.M(J.Get(self, N.chain, ref S[500]), N.add, ref S[501], J.Get(m_156, N.i, ref S[502]));
}
if ((J.Gn(J.Get(m_156, N.plat, ref S[505]), N.bounceT, ref S[506]) > 0d)) { _ = J.Set(J.Tmp(out Val t39, J.Get(m_156, N.plat, ref S[507])), N.bounceT, ref S[509], (J.Gn(t39, N.bounceT, ref S[508]) - J.N(dt_149)));
} else { _ = J.Set(m_156, N.counted, ref S[510], false);
}
} } }
if ((J.T(J.Get(pl_155, N.grounded, ref S[511])) && !(J.T(J.Get(pl_155, N.standingOn, ref S[512])) && J.T(J.M(J.Get(self, N.shrooms, ref S[513]), N.some, ref S[514], J.F1((_27, m_157) => (Val)(J.Eq(J.Get(m_157, N.plat, ref S[515]), J.Get(pl_155, N.standingOn, ref S[516]))))))))) { _ = J.M(J.Get(self, N.chain, ref S[517]), N.clear, ref S[518]);
}
}
{ Arr t40 = J.It(J.Get(self, N.shrooms, ref S[519])); for (int it40 = 0; it40 < t40.n; it40++) { Val m_158 = t40.a[it40];
{ _ = J.Set(m_158, N.k, ref S[523], J.Add(J.Get(m_158, N.k, ref S[520]), (Val)(((J.N(J.Get(m_158, N.size, ref S[521])) - J.N(J.Get(m_158, N.k, ref S[522]))) * Lib.Min(1d, (J.N(dt_149) * 6d))))));
Val s_159 = J.Get(m_158, N.k, ref S[524]);
double h_160 = (0.5d + (J.N(s_159) * 1.033d));
double cr_161 = (0.5d + (J.N(s_159) * 0.6d));
_ = J.M(J.Get(J.Get(m_158, N.stalk, ref S[525]), N.scale, ref S[526]), N.set, ref S[527], (0.6d + (J.N(s_159) * 0.3d)), h_160, (0.6d + (J.N(s_159) * 0.3d)));
_ = J.Set(J.Get(J.Get(m_158, N.stalk, ref S[530]), N.position, ref S[531]), N.y, ref S[532], (h_160 / 2d));
_ = J.M(J.Get(J.Get(m_158, N.cap, ref S[533]), N.scale, ref S[534]), N.set, ref S[535], cr_161, (cr_161 * 0.55d), cr_161);
_ = J.Set(J.Get(J.Get(m_158, N.cap, ref S[538]), N.position, ref S[539]), N.y, ref S[540], h_160);
double sq_162 = ((J.Gn(J.Get(m_158, N.plat, ref S[543]), N.bounceT, ref S[544]) > 0d) ? 0.8d : 1d);
_ = J.Set(J.Tmp(out Val t43, J.Get(J.Get(m_158, N.cap, ref S[545]), N.scale, ref S[546])), N.y, ref S[548], (J.Yn(t43, ref S[547]) * sq_162));
} } }
{ Arr t44 = J.It(J.Get(self, N.lamps, ref S[549])); for (int it44 = 0; it44 < t44.n; it44++) { Val l_163 = t44.a[it44];
{ _ = J.M(J.Get(J.Get(l_163, N.glow, ref S[550]), N.scale, ref S[551]), N.setScalar, ref S[552], (J.T(J.Get(l_163, N.lit, ref S[553])) ? (4d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[554])) * 3d)), J.Get(l_163, N.i, ref S[555])))) * 0.4d)) : 0.01d));
} } }
if ((Lib.Random() < (J.N(dt_149) * 6d))) { double a_164 = (Lib.Random() * 6.283d);
double d_165 = (Lib.Random() * 30d);
Val p_166 = J.Get(J.Get(G_150, N.player, ref S[556]), N.pos, ref S[557]);
_ = M_fx.spawn_19(J.M(v3_25, N.set, ref S[558], (J.Xn(p_166, ref S[559]) + (Lib.Cos(a_164) * d_165)), ((J.Yn(p_166, ref S[560]) + 1d) + (Lib.Random() * 6d)), (J.Zn(p_166, ref S[561]) + (Lib.Sin(a_164) * d_165))), J.O(L19, 0d, 0.4d, 0d), J.O(L20, 13148415d, 2.5d, 0.18d));
}
return default(Val);
}
public static Val mulberry_27(double seed_167) { double a_168 = default(double);
a_168 = (double)((uint)J.I(seed_167) >> (J.I(0d) & 31));
return J.F0((_29) => { _ = (a_168 = (double)(J.I((a_168 + 1831565813d)) | J.I(0d)));
double t_169 = Lib.Imul((double)(J.I(a_168) ^ J.I((double)((uint)J.I(a_168) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_168)));
_ = (t_169 = (double)(J.I((t_169 + Lib.Imul((double)(J.I(t_169) ^ J.I((double)((uint)J.I(t_169) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_169))))) ^ J.I(t_169)));
return (Val)(((double)((uint)J.I((double)(J.I(t_169) ^ J.I((double)((uint)J.I(t_169) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
public static Val spotGeo_29(double i_170) { if (J.T(J.At(SPOTS_28, i_170))) { return J.At(SPOTS_28, i_170);
}
Val o_171 = (Val)new Three.Object3D();
Val base_172 = (Val)new Three.SphereGeometry(1d, 10d, 6d);
Val pos_173 = J.A();
Val nor_174 = J.A();
Val idx_175 = J.A();
{ double k_177 = 0d;
for (; (k_177 < 9d); k_177++) { { double a_178 = ((k_177 * 2.4d) + i_170);
double t_179 = (0.16d + (Math.Sqrt((k_177 / 9d)) * 0.68d));
double y_180 = (Math.Sqrt(Lib.Max(0d, (1d - ((t_179 * t_179) * 0.99d)))) * 0.985d);
double s_181 = (0.07d + ((((k_177 * 7d) + i_170) % 4d) * 0.028d));
double b_182 = (J.Len(pos_173) / 3d);
_ = J.M(J.Get(o_171, N.position, ref S[562]), N.set, ref S[563], (Lib.Cos(a_178) * t_179), y_180, (Lib.Sin(a_178) * t_179));
_ = J.M(o_171, N.lookAt, ref S[564], ((Lib.Cos(a_178) * t_179) * 2d), (y_180 * 2d), ((Lib.Sin(a_178) * t_179) * 2d));
_ = J.M(J.Get(o_171, N.scale, ref S[565]), N.set, ref S[566], s_181, s_181, 0.035d);
_ = J.M(o_171, N.updateMatrix, ref S[567]);
Val g_183 = J.M(J.M(base_172, N.clone, ref S[568]), N.applyMatrix4, ref S[569], J.Get(o_171, N.matrix, ref S[570]));
_ = J.MN(pos_173, N.push, ref S[574], J.A0().AddAll(J.Get(J.Get(J.Get(g_183, N.attributes, ref S[571]), N.position, ref S[572]), N.array, ref S[573])));
_ = J.MN(nor_174, N.push, ref S[578], J.A0().AddAll(J.Get(J.Get(J.Get(g_183, N.attributes, ref S[575]), N.normal, ref S[576]), N.array, ref S[577])));
{ Arr t45 = J.It(J.Get(J.Get(g_183, N.index, ref S[579]), N.array, ref S[580])); for (int it45 = 0; it45 < t45.n; it45++) { Val j_184 = t45.a[it45];
{ _ = J.M(idx_175, N.push, ref S[581], J.Add((Val)(b_182), j_184));
} } }
} } }
Val g_176 = (Val)new Three.BufferGeometry();
_ = J.M(g_176, N.setAttribute, ref S[582], "position", (Val)new Three.Float32BufferAttribute(pos_173, 3d));
_ = J.M(g_176, N.setAttribute, ref S[583], "normal", (Val)new Three.Float32BufferAttribute(nor_174, 3d));
_ = J.M(g_176, N.setIndex, ref S[584], idx_175);
return J.SetK(SPOTS_28, i_170, g_176);
}
}
}
