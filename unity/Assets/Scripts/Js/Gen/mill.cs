// Written by unity/tools/translate from src/mill.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_mill {
static readonly Site[] S = new Site[425];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.a, N.b, N.w);
static readonly Lit L5 = new Lit(N.chock);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
public static double F1_9;
public static double F2_10;
public static double TOP_11;
public static double STREAM_12;
public static readonly Cls Mill_13 = new Cls("Mill");
static Arr kept212;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_9 = default(double); F2_10 = default(double); TOP_11 = default(double); STREAM_12 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_shaders.Init();
M_world.Init();
M_audio.Init();
M_fx.Init();
M_input.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_9 = 6d;
F2_10 = 12d;
TOP_11 = 17.2d;
STREAM_12 = 3d;
Mill_13.Setup((Val)M_dungeon.Dungeon_16);
Mill_13.ctor = (Fn)J.F1(Mill_13_ctor).o;
Mill_13.Method(N.vanish, J.F2(Mill_13_vanish));
Mill_13.Method(N.openGate, J.F1(Mill_13_openGate));
Mill_13.Method(N.restoreMore, J.F0(Mill_13_restoreMore));
Mill_13.Method(N.tick, J.F1(Mill_13_tick));
Mill_13.Method(N.crumble, J.F2(Mill_13_crumble));
Mill_13.Method(N.prize, J.F0(Mill_13_prize));
return default(Val);
}
public static Val Mill_13_ctor(Val self, Val G_14) { Val R_15 = default(Val);
Val C_16 = default(Val);
double y0_17 = default(double);
Val dir_18 = default(Val);
Val side_19 = default(Val);
Val wood_21 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_14, J.O(L0, "mill", "rmill", "roll", "roll", "roll", "Rumble Mill", "The Rumble Mill", "east of Tumbledown", "Mind the chutes", "Reach the top of the Rumble Mill", "Boulders come down the chutes you go up. Mud stops them.", 10127986d, J.O(L1, "The Millstone Greaves", "Your dodge rolls a third further", 14196848d)));
R_15 = J.Set(self, N.R, ref S[1], J.Get(G_14, N.roll, ref S[0]));
C_16 = J.Get(self, N.C, ref S[2]);
y0_17 = J.Gn(self, N.y0, ref S[3]);
dir_18 = J.Get(self, N.dir, ref S[4]);
side_19 = J.Get(self, N.side, ref S[5]);
Val at_20(double a_32, double b_33, double y_34) => J.M(J.M(J.M(J.M(C_16, N.clone, ref S[6]), N.addScaledVector, ref S[7], dir_18, a_32), N.addScaledVector, ref S[8], side_19, b_33), N.setY, ref S[9], (y0_17 + y_34));
wood_21 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 9071172d, true)));
Val deck_22(Val p_35, double r_36) { _ = J.M(self, N.floor, ref S[10], p_35, J.Y(p_35, ref S[11]), r_36, 14196848d);
_ = J.M(J.Get(R_15, N.decks, ref S[12]), N.push, ref S[13], J.O(L3, J.X(p_35, ref S[14]), J.Z(p_35, ref S[15]), r_36, J.Y(p_35, ref S[16])));
double h_37 = (J.Yn(p_35, ref S[17]) - y0_17);
Val col_38 = J.M(self, N.lv, ref S[18], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.3d, 1.7d, h_37, 10d), J.Get(self, N.stoneM, ref S[19])));
_ = J.M(J.M(J.Get(col_38, N.position, ref S[20]), N.copy, ref S[21], p_35), N.setY, ref S[22], ((y0_17 + (h_37 / 2d)) - 0.6d));
_ = J.M(M_world.colliders_155, N.push, ref S[23], J.O(L3, J.X(p_35, ref S[24]), J.Z(p_35, ref S[25]), 1.5d, (J.Yn(p_35, ref S[26]) - 0.8d)));
return default(Val);
}
Val chute_23(Val a_39, Val b_40) { Val d_41 = J.M(J.M(b_40, N.clone, ref S[27]), N.sub, ref S[28], a_39);
double L_42 = J.N(J.M(d_41, N.length, ref S[29]));
_ = J.M(M_world.ramps_156, N.push, ref S[30], J.O(L4, J.M(a_39, N.clone, ref S[31]), J.M(b_40, N.clone, ref S[32]), 2d));
Val m_43 = J.M(self, N.lv, ref S[33], (Val)new Three.Mesh((Val)new Three.BoxGeometry(4.2d, 0.4d, (L_42 + 0.6d)), wood_21));
_ = J.M(J.M(J.M(J.M(J.Get(m_43, N.position, ref S[34]), N.copy, ref S[35], a_39), N.add, ref S[36], b_40), N.multiplyScalar, ref S[37], 0.5d), N.setY, ref S[38], (((J.Yn(a_39, ref S[39]) + J.Yn(b_40, ref S[40])) / 2d) - 0.22d));
_ = J.M(m_43, N.lookAt, ref S[41], J.X(b_40, ref S[42]), (J.Yn(b_40, ref S[43]) - 0.22d), J.Z(b_40, ref S[44]));
_ = J.Set(m_43, N.receiveShadow, ref S[45], true);
{ Arr t1 = (kept212 ??= J.It(J.A((-1d), 1d))); for (int it1 = 0; it1 < t1.n; it1++) { Val e_45 = t1.a[it1];
{ Val rail_46 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.25d, 0.5d, (L_42 + 0.6d)), wood_21);
_ = J.M(J.Get(rail_46, N.position, ref S[46]), N.set, ref S[47], (J.N(e_45) * 2.1d), 0.4d, 0d);
_ = J.M(m_43, N.add, ref S[48], rail_46);
} } }
double legs_44 = Math.Floor((L_42 / 3d));
{ double k_47 = 1d;
for (; (k_47 < legs_44); k_47++) { { Val q_48 = J.M(J.M(a_39, N.clone, ref S[49]), N.lerp, ref S[50], b_40, (k_47 / legs_44));
Val lg_49 = J.M(self, N.lv, ref S[51], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.28d, (J.Yn(q_48, ref S[52]) - y0_17), 6d), wood_21));
_ = J.M(J.M(J.Get(lg_49, N.position, ref S[53]), N.copy, ref S[54], q_48), N.setY, ref S[55], (((J.Yn(q_48, ref S[56]) + y0_17) / 2d) - 0.3d));
} } }
return m_43;
}
_ = J.Set(self, N.f1, ref S[57], at_20(6d, (-6d), F1_9));
_ = deck_22(J.Get(self, N.f1, ref S[58]), 5d);
_ = J.Set(self, N.f2, ref S[59], at_20(16d, 10d, F2_10));
_ = deck_22(J.Get(self, N.f2, ref S[60]), 5d);
Val Tc_24 = at_20(10.5d, 14d, TOP_11);
_ = J.Set(self, N.T, ref S[61], Tc_24);
_ = J.M(self, N.floor, ref S[62], Tc_24, J.Y(Tc_24, ref S[63]), 5d, 14196848d);
_ = J.M(J.Get(R_15, N.decks, ref S[64]), N.push, ref S[65], J.O(L3, J.X(Tc_24, ref S[66]), J.Z(Tc_24, ref S[67]), 5d, J.Y(Tc_24, ref S[68])));
{ double h_50 = TOP_11;
Val col_51 = J.M(self, N.lv, ref S[69], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.3d, 1.6d, h_50, 10d), J.Get(self, N.stoneM, ref S[70])));
_ = J.M(J.M(J.Get(col_51, N.position, ref S[71]), N.copy, ref S[72], Tc_24), N.setY, ref S[73], ((y0_17 + (h_50 / 2d)) - 0.6d));
_ = J.M(M_world.colliders_155, N.push, ref S[74], J.O(L3, J.X(Tc_24, ref S[75]), J.Z(Tc_24, ref S[76]), 1.4d, (J.Yn(Tc_24, ref S[77]) - 0.8d)));
}
_ = J.M(self, N.beam, ref S[78], Tc_24, 14196848d);
_ = J.M(self, N.makeChest, ref S[79], J.M(J.M(J.M(Tc_24, N.clone, ref S[80]), N.addScaledVector, ref S[81], dir_18, (-1.6d)), N.addScaledVector, ref S[82], side_19, 1.2d), 6965800d, 14196848d);
Val u1_25 = J.M(J.M(dir_18, N.clone, ref S[83]), N.negate, ref S[84]);
_ = J.Set(self, N.A1, ref S[88], J.M(J.M(J.Get(self, N.f1, ref S[85]), N.clone, ref S[86]), N.addScaledVector, ref S[87], u1_25, 4d));
_ = J.Set(self, N.B1, ref S[93], J.M(J.M(J.M(J.Get(self, N.A1, ref S[89]), N.clone, ref S[90]), N.addScaledVector, ref S[91], u1_25, 10d), N.setY, ref S[92], y0_17));
_ = chute_23(J.Get(self, N.A1, ref S[94]), J.Get(self, N.B1, ref S[95]));
Val cb_26 = J.M(J.M(J.Get(self, N.A1, ref S[96]), N.clone, ref S[97]), N.addScaledVector, ref S[98], u1_25, 1.9d);
_ = J.Set(cb_26, N.y, ref S[105], (J.Yn(J.Get(self, N.A1, ref S[99]), ref S[100]) + ((J.Yn(J.Get(self, N.B1, ref S[101]), ref S[102]) - J.Yn(J.Get(self, N.A1, ref S[103]), ref S[104])) * (1.9d / 10d))));
_ = J.Set(self, N.first, ref S[107], J.M(R_15, N.addBoulder, ref S[106], cb_26, J.O(L5, u1_25)));
_ = J.Set(J.Get(self, N.first, ref S[109]), N.mill, ref S[110], 1d);
{ Val g_52 = J.M(self, N.lv, ref S[111], (Val)new Three.Group());
_ = J.M(J.Get(g_52, N.position, ref S[112]), N.copy, ref S[113], J.Get(self, N.A1, ref S[114]));
_ = J.Set(self, N.bars, ref S[115], g_52);
_ = J.Set(self, N.barCols, ref S[116], J.A());
{ double k_54 = (-2d);
for (; (k_54 <= 2d); k_54++) { { Val p_55 = J.M(J.M(J.Get(self, N.A1, ref S[117]), N.clone, ref S[118]), N.addScaledVector, ref S[119], side_19, (k_54 * 0.85d));
Val bar_56 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.16d, 0.16d, 3.4d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 5920336d, true))));
_ = J.M(J.Get(bar_56, N.position, ref S[120]), N.set, ref S[121], (J.Xn(p_55, ref S[122]) - J.Xn(J.Get(self, N.A1, ref S[123]), ref S[124])), 1.7d, (J.Zn(p_55, ref S[125]) - J.Zn(J.Get(self, N.A1, ref S[126]), ref S[127])));
_ = J.M(g_52, N.add, ref S[128], bar_56);
Val c_57 = J.O(L6, J.X(p_55, ref S[129]), J.Z(p_55, ref S[130]), 0.42d, (J.Yn(J.Get(self, N.A1, ref S[131]), ref S[132]) + 3.4d), (J.Yn(J.Get(self, N.A1, ref S[133]), ref S[134]) - 1d));
_ = J.M(M_world.colliders_155, N.push, ref S[135], c_57);
_ = J.M(J.Get(self, N.barCols, ref S[136]), N.push, ref S[137], c_57);
} } }
Val top_53 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 0.3d, 4.2d), wood_21);
_ = J.Set(J.Get(top_53, N.position, ref S[139]), N.y, ref S[140], 3.45d);
_ = J.Set(J.Get(top_53, N.rotation, ref S[144]), N.y, ref S[145], (Lib.Atan2(J.Xn(u1_25, ref S[142]), J.Zn(u1_25, ref S[143])) + (Math.PI / 2d)));
_ = J.M(g_52, N.add, ref S[146], top_53);
}
Val gp_27 = at_20((-9d), 5d, 0d);
_ = J.Set(gp_27, N.y, ref S[151], J.Y(J.M(R_15, N.snap, ref S[147], J.M(J.M(gp_27, N.clone, ref S[148]), N.setY, ref S[149], (y0_17 + 6d))), ref S[150]));
Val face_28 = J.M(J.M(J.M(J.M(J.Get(self, N.B1, ref S[152]), N.clone, ref S[153]), N.sub, ref S[154], gp_27), N.setY, ref S[155], 0d), N.normalize, ref S[156]);
_ = J.Set(self, N.gong, ref S[158], J.M(R_15, N.makeGong, ref S[157], gp_27, face_28, "rollmill"));
_ = J.Set(J.Get(self, N.gong, ref S[161]), N.onRing, ref S[162], J.F0((_5) => J.M(self, N.openGate, ref S[160])));
_ = J.M(J.Get(R_15, N.xg, ref S[163]), N.push, ref S[164], J.Get(self, N.gong, ref S[165]));
if (J.NN(out Val t6, J.Get(G_14, N.allLamps, ref S[166]))) { _ = J.M(t6, N.push, ref S[167], J.Get(J.Get(self, N.gong, ref S[168]), N.lamp, ref S[169])); }
Val u2_29 = J.M(J.M(J.M(J.M(J.Get(self, N.f1, ref S[170]), N.clone, ref S[171]), N.sub, ref S[172], J.Get(self, N.f2, ref S[173])), N.setY, ref S[174], 0d), N.normalize, ref S[175]);
_ = J.Set(self, N.u2, ref S[176], u2_29);
_ = J.Set(self, N.A2, ref S[180], J.M(J.M(J.Get(self, N.f2, ref S[177]), N.clone, ref S[178]), N.addScaledVector, ref S[179], u2_29, 4d));
_ = J.Set(self, N.B2, ref S[184], J.M(J.M(J.Get(self, N.f1, ref S[181]), N.clone, ref S[182]), N.addScaledVector, ref S[183], u2_29, (-3.5d)));
_ = chute_23(J.Get(self, N.A2, ref S[185]), J.Get(self, N.B2, ref S[186]));
Val hp_30 = J.M(J.M(J.Get(self, N.A2, ref S[187]), N.clone, ref S[188]), N.addScaledVector, ref S[189], u2_29, 1.2d);
_ = J.Set(hp_30, N.y, ref S[203], (J.Yn(J.Get(self, N.A2, ref S[190]), ref S[191]) + ((J.Yn(J.Get(self, N.B2, ref S[192]), ref S[193]) - J.Yn(J.Get(self, N.A2, ref S[194]), ref S[195])) * (1.2d / J.N(J.M(J.Get(self, N.A2, ref S[196]), N.distanceTo, ref S[197], J.M(J.M(J.Get(self, N.B2, ref S[198]), N.clone, ref S[199]), N.setY, ref S[200], J.Y(J.Get(self, N.A2, ref S[201]), ref S[202]))))))));
_ = J.Set(self, N.hopper, ref S[204], hp_30);
{ Val box_58 = J.M(self, N.lv, ref S[205], (Val)new Three.Mesh((Val)new Three.BoxGeometry(4.6d, 3.2d, 3d), wood_21));
_ = J.M(J.M(J.M(J.Get(box_58, N.position, ref S[206]), N.copy, ref S[207], J.Get(self, N.A2, ref S[208])), N.addScaledVector, ref S[209], u2_29, (-2.2d)), N.setY, ref S[210], (J.Yn(J.Get(self, N.A2, ref S[211]), ref S[212]) + 1.6d));
_ = J.Set(J.Get(box_58, N.rotation, ref S[216]), N.y, ref S[217], Lib.Atan2(J.Xn(u2_29, ref S[214]), J.Zn(u2_29, ref S[215])));
}
_ = J.Set(self, N.stream, ref S[218], J.A());
{ double k_59 = 0d;
for (; (k_59 < STREAM_12); k_59++) { { Val b_60 = J.M(R_15, N.addBoulder, ref S[219], J.M(hp_30, N.clone, ref S[220]));
_ = J.Set(b_60, N.mill, ref S[221], 2d);
_ = J.M(J.Get(self, N.stream, ref S[222]), N.push, ref S[223], b_60);
if (J.T(k_59)) { _ = J.M(self, N.vanish, ref S[224], b_60, (1.6d * k_59));
}
} } }
_ = J.Set(self, N.dirT, ref S[230], J.M(J.M(J.M(J.M(Tc_24, N.clone, ref S[225]), N.sub, ref S[226], J.Get(self, N.f2, ref S[227])), N.setY, ref S[228], 0d), N.normalize, ref S[229]));
_ = J.Set(self, N.lens, ref S[235], J.M(J.M(J.Get(self, N.f2, ref S[231]), N.clone, ref S[232]), N.addScaledVector, ref S[233], J.Get(self, N.dirT, ref S[234]), 3.6d));
Val c3_31 = J.M(J.M(J.Get(self, N.f2, ref S[236]), N.clone, ref S[237]), N.addScaledVector, ref S[238], J.Get(self, N.dirT, ref S[239]), (-1d));
_ = J.Set(self, N.last, ref S[241], J.M(R_15, N.addBoulder, ref S[240], c3_31));
_ = J.Set(J.Get(self, N.last, ref S[243]), N.mill, ref S[244], 3d);
_ = J.Set(self, N.restT, ref S[245], 0d);
return default(Val);
}
public static Val Mill_13_vanish(Val self, Val b_61, Val t_62) { _ = J.Set(b_61, N.state, ref S[246], "gone");
_ = J.Set(b_61, N.gone, ref S[247], t_62);
_ = J.Set(J.Get(b_61, N.m, ref S[249]), N.visible, ref S[250], false);
_ = J.Set(J.Get(b_61, N.plat, ref S[252]), N.solid, ref S[253], false);
_ = J.M(J.Get(b_61, N.vel, ref S[254]), N.set, ref S[255], 0d, 0d, 0d);
return default(Val);
}
public static Val Mill_13_openGate(Val self, Val quiet_63) { Val G_64 = J.Get(self, N.G, ref S[256]);
_ = J.Set(J.Get(self, N.S, ref S[258]), N.gate, ref S[259], 1d);
{ Arr t12 = J.It(J.Get(self, N.barCols, ref S[260])); for (int it12 = 0; it12 < t12.n; it12++) { Val c_65 = t12.a[it12];
{ double i_66 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[261], c_65));
if ((i_66 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[262], i_66, 1d);
}
} } }
_ = J.Set(self, N.barCols, ref S[263], J.A());
_ = J.Set(self, N.lift, ref S[264], (J.T(quiet_63) ? 3.6d : 0d));
if (J.T(quiet_63)) { _ = J.Set(J.Get(J.Get(self, N.bars, ref S[269]), N.position, ref S[270]), N.y, ref S[271], (J.Yn(J.Get(self, N.A1, ref S[267]), ref S[268]) + 3.6d));
_ = J.Set(J.Get(self, N.bars, ref S[273]), N.visible, ref S[274], false);
_ = J.Set(J.Get(self, N.gong, ref S[276]), N.rung, ref S[277], true);
_ = J.M(J.Get(J.Get(self, N.gong, ref S[278]), N.lamp, ref S[279]), N.light, ref S[280], G_64, true);
return default(Val);
}
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_input.rumble_8(0.6d, 0.5d, 400d);
_ = J.M(J.Get(G_64, N.ui, ref S[281]), N.banner, ref S[282], "the gong rings", "The portcullis rises", "Up the chute");
_ = J.M(G_64, N.save, ref S[283]);
return default(Val);
}
public static Val Mill_13_restoreMore(Val self) { if (J.T(J.Get(J.Get(self, N.S, ref S[284]), N.gate, ref S[285]))) { _ = J.M(self, N.openGate, ref S[286], true);
}
return default(Val);
}
public static Val Mill_13_tick(Val self, Val dt_67) { Val G_68 = J.Get(self, N.G, ref S[287]);
Val R_69 = J.Get(self, N.R, ref S[288]);
Val p_70 = J.Get(J.Get(G_68, N.player, ref S[289]), N.pos, ref S[290]);
Val S_71 = J.Get(self, N.S, ref S[291]);
if ((!J.Eq(J.Get(self, N.lift, ref S[292]), default(Val)) && (J.N(J.Get(self, N.lift, ref S[294])) < 3.6d))) { _ = J.Set(self, N.lift, ref S[296], Lib.Min(3.6d, J.N(J.Add(J.Get(self, N.lift, ref S[295]), (Val)((J.N(dt_67) * 2.4d))))));
_ = J.Set(J.Get(J.Get(self, N.bars, ref S[302]), N.position, ref S[303]), N.y, ref S[304], J.Add(J.Y(J.Get(self, N.A1, ref S[299]), ref S[300]), J.Get(self, N.lift, ref S[301])));
if ((J.N(J.Get(self, N.lift, ref S[306])) >= 3.6d)) { _ = J.Set(J.Get(self, N.bars, ref S[308]), N.visible, ref S[309], false);
}
}
Val b1_72 = J.Get(self, N.first, ref S[310]);
if (((((!J.T(J.Get(S_71, N.gate, ref S[311])) && J.Eq(J.Get(b1_72, N.state, ref S[312]), (Val)("rest"))) && (J.Yn(J.Get(b1_72, N.pos, ref S[316]), ref S[317]) < (J.Gn(self, N.y0, ref S[318]) + 2d))) && (Lib.Hypot(J.Xn(J.Get(b1_72, N.vel, ref S[323]), ref S[324]), J.Zn(J.Get(b1_72, N.vel, ref S[325]), ref S[326])) < 0.05d)) && !J.T(J.M(R_69, N.inMud, ref S[327], J.Get(b1_72, N.pos, ref S[328]))))) { if ((J.N(J.Set(self, N.restT, ref S[332], J.Add(J.Get(self, N.restT, ref S[331]), dt_67))) > 6d)) { _ = J.Set(self, N.restT, ref S[333], 0d);
_ = J.M(self, N.crumble, ref S[334], b1_72, 1d);
}
} else { _ = J.Set(self, N.restT, ref S[335], 0d);
}
bool far_73 = (Lib.Hypot((J.Xn(p_70, ref S[342]) - J.Xn(J.Get(self, N.C, ref S[343]), ref S[344])), (J.Zn(p_70, ref S[345]) - J.Zn(J.Get(self, N.C, ref S[346]), ref S[347]))) > 50d);
bool up_74 = ((far_73 || ((J.Yn(p_70, ref S[351]) > (J.Yn(J.Get(self, N.f2, ref S[352]), ref S[353]) - 1.2d)) && (Lib.Hypot((J.Xn(p_70, ref S[360]) - J.Xn(J.Get(self, N.f2, ref S[361]), ref S[362])), (J.Zn(p_70, ref S[363]) - J.Zn(J.Get(self, N.f2, ref S[364]), ref S[365]))) < 7d))) || (J.Yn(p_70, ref S[369]) > (J.Yn(J.Get(self, N.T, ref S[370]), ref S[371]) - 1d)));
{ Arr t18 = J.It(J.Get(self, N.stream, ref S[372])); for (int it18 = 0; it18 < t18.n; it18++) { Val b_76 = t18.a[it18];
{ if ((J.Eq(J.Get(b_76, N.state, ref S[373]), (Val)("rest")) && (J.Yn(J.Get(b_76, N.pos, ref S[378]), ref S[379]) < (J.Yn(J.Get(self, N.f1, ref S[380]), ref S[381]) - 2.5d)))) { _ = J.M(self, N.crumble, ref S[382], b_76, 2.2d);
}
if (((J.Eq(J.Get(b_76, N.state, ref S[383]), (Val)("gone")) && (J.N(J.Get(b_76, N.gone, ref S[385])) < 0.3d)) && ((up_74 || (Lib.Hypot((J.Xn(p_70, ref S[392]) - J.Xn(J.Get(self, N.hopper, ref S[393]), ref S[394])), (J.Zn(p_70, ref S[395]) - J.Zn(J.Get(self, N.hopper, ref S[396]), ref S[397]))) < 3d)) || J.T(J.M(J.Get(self, N.stream, ref S[398]), N.some, ref S[399], J.F1((_10, o_77) => (Val)(((!J.Eq(o_77, b_76) && !J.Eq(J.Get(o_77, N.state, ref S[400]), (Val)("gone"))) && (J.N(J.M(J.Get(o_77, N.pos, ref S[404]), N.distanceTo, ref S[405], J.Get(self, N.hopper, ref S[406]))) < 3.4d))))))))) { _ = J.Set(b_76, N.gone, ref S[407], 0.3d);
}
} } }
if ((up_74 && !J.T(J.Get(self, N.hinted, ref S[408])))) { _ = J.Set(self, N.hinted, ref S[409], true);
_ = J.M(G_68, N.hintOnce, ref S[410], "mill-top", "The top hangs over this floor. A boulder makes a good step, if something stops it in the right place.", 9d);
}
Val b3_75 = J.Get(self, N.last, ref S[411]);
if ((J.Eq(J.Get(b3_75, N.state, ref S[412]), (Val)("rest")) && (J.Yn(J.Get(b3_75, N.pos, ref S[417]), ref S[418]) < (J.Yn(J.Get(self, N.f2, ref S[419]), ref S[420]) - 3d)))) { _ = J.M(self, N.crumble, ref S[421], b3_75, 1.5d);
}
return default(Val);
}
public static Val Mill_13_crumble(Val self, Val b_78, Val t_79) { _ = M_fx.burst_22(J.M(J.Get(b_78, N.pos, ref S[422]), N.clone, ref S[423]), J.O(L7, 30d, 11049080d, 6d, 0.7d, 0.5d, 2d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(self, N.vanish, ref S[424], b_78, t_79);
return default(Val);
}
public static Val Mill_13_prize(Val self) { return default(Val);
}
}
}
