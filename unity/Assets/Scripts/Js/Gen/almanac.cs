// Written by unity/tools/translate from src/almanac.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_almanac {
static readonly Site[] S = new Site[487];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L3 = new Lit(N.color, N.flatShading);
static readonly Lit L4 = new Lit(N.color);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L7 = new Lit(N.m, N.pf, N.p);
static readonly Lit L8 = new Lit(N.wind);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L11 = new Lit(N.x, N.y, N.z);
static readonly Lit L12 = new Lit(N.color, N.life, N.size);
public static double F1_10;
public static double F2_11;
public static double TOP_12;
public static double FILL_V_13;
public static Val v3_14;
public static readonly Cls Almanac_16 = new Cls("Almanac");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_10 = default(double); F2_11 = default(double); TOP_12 = default(double); FILL_V_13 = default(double); v3_14 = default(Val); }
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
F1_10 = 8d;
F2_11 = 17d;
TOP_12 = 22d;
FILL_V_13 = 0.6d;
v3_14 = (Val)new Three.Vector3();
Almanac_16.Setup((Val)M_dungeon.Dungeon_16);
Almanac_16.ctor = (Fn)J.F1(Almanac_16_ctor).o;
Almanac_16.Method(N.near, J.F1(Almanac_16_near));
Almanac_16.Method(N.prize, J.F0(Almanac_16_prize));
Almanac_16.Method(N.restoreMore, J.F0(Almanac_16_restoreMore));
Almanac_16.Method(N.clearThorns, J.F1(Almanac_16_clearThorns));
Almanac_16.Method(N.frozenNow, J.F0(Almanac_16_frozenNow));
Almanac_16.Method(N.fireAt, J.F2(Almanac_16_fireAt));
Almanac_16.Method(N.targets, J.F2(Almanac_16_targets));
Almanac_16.Method(N.tick, J.F1(Almanac_16_tick));
return default(Val);
}
public static Val Almanac_16_ctor(Val self, Val G_18) { Val Y_19 = default(Val);
Val C_20 = default(Val);
double y0_21 = default(double);
Val dir_22 = default(Val);
Val side_23 = default(Val);
Val back_27 = default(Val);
Val u_28 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_18, J.O(L0, "alm", "yalm", "year", "year", "year", "Almanac", "The Almanac", "east of Yearwood", "Every floor its season", "Reach the top of the Almanac", "Each floor of the Almanac wants its seasons in order. Its stones turn the year like any other.", 10129536d, J.O(L1, "The Hare's Anklet", "Sprint a fifth faster, everywhere", 14721088d)));
Y_19 = J.Set(self, N.Y, ref S[1], J.Get(G_18, N.year, ref S[0]));
C_20 = J.Get(self, N.C, ref S[2]);
y0_21 = J.Gn(self, N.y0, ref S[3]);
dir_22 = J.Get(self, N.dir, ref S[4]);
side_23 = J.Get(self, N.side, ref S[5]);
Val at_24(double a_37, double b_38, double y_39) => J.M(J.M(J.M(J.M(C_20, N.clone, ref S[6]), N.addScaledVector, ref S[7], dir_22, a_37), N.addScaledVector, ref S[8], side_23, b_38), N.setY, ref S[9], (y0_21 + y_39));
Val ground_25(Val p_40) { _ = J.Set(p_40, N.y, ref S[12], M_world.groundAt_144(J.Xn(p_40, ref S[10]), J.Zn(p_40, ref S[11]), (y0_21 + 3d)));
return p_40;
}
Val deck_26(Val p_41, double r_42, double below_43) { _ = J.M(self, N.floor, ref S[13], p_41, J.Y(p_41, ref S[14]), r_42, 14729328d);
double h_44 = ((J.Yn(p_41, ref S[15]) - y0_21) + below_43);
Val col_45 = J.M(self, N.lv, ref S[16], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, (J.T(below_43) ? 0.6d : 1.8d), h_44, 10d), J.Get(self, N.stoneM, ref S[17])));
_ = J.M(J.M(J.Get(col_45, N.position, ref S[18]), N.copy, ref S[19], p_41), N.setY, ref S[20], ((J.Yn(p_41, ref S[21]) - (h_44 / 2d)) - 0.6d));
_ = J.Set(col_45, N.castShadow, ref S[22], true);
_ = J.M(M_world.colliders_154, N.push, ref S[23], J.O(L2, J.X(p_41, ref S[24]), J.Z(p_41, ref S[25]), 1.6d, (J.Yn(p_41, ref S[26]) - 0.8d), (J.Yn(p_41, ref S[27]) - h_44)));
return default(Val);
}
_ = J.Set(self, N.f1, ref S[28], at_24((-8d), 6d, F1_10));
_ = deck_26(J.Get(self, N.f1, ref S[29]), 5d, 0d);
_ = J.Set(self, N.f2, ref S[30], at_24(8d, 12d, F2_11));
_ = deck_26(J.Get(self, N.f2, ref S[31]), 5.5d, 0d);
_ = J.Set(self, N.T, ref S[32], at_24(8d, (-31d), TOP_12));
_ = deck_26(J.Get(self, N.T, ref S[33]), 6d, 20d);
_ = J.M(self, N.beam, ref S[34], J.Get(self, N.T, ref S[35]), 14729328d);
back_27 = J.M(J.M(dir_22, N.clone, ref S[36]), N.negate, ref S[37]);
_ = J.Set(self, N.st0, ref S[39], J.Len(J.Get(Y_19, N.stones, ref S[38])));
_ = J.M(Y_19, N.stone, ref S[40], ground_25(at_24((-18d), (-4d), 0d)), yawOf_15(back_27));
_ = J.Set(self, N.flowers, ref S[47], J.M(J.A(2.6d, 5.2d, 7.6d), N.map, ref S[41], J.F2((_5, h_46, k_47) => { double th_48 = ((-0.5d) + (J.N(k_47) * 0.38d));
Val p_49 = J.M(J.M(J.M(J.Get(self, N.f1, ref S[42]), N.clone, ref S[43]), N.addScaledVector, ref S[44], back_27, (Lib.Cos(th_48) * 7d)), N.addScaledVector, ref S[45], side_23, (Lib.Sin(th_48) * 7d));
return J.M(Y_19, N.flower, ref S[46], ground_25(p_49), h_46, false);
})));
{ Val f_50 = J.At(J.Get(self, N.flowers, ref S[48]), 0d);
Val g_51 = J.M(self, N.lv, ref S[49], (Val)new Three.Group());
_ = J.M(J.Get(g_51, N.position, ref S[50]), N.copy, ref S[51], J.Get(f_50, N.pos, ref S[52]));
_ = J.Set(self, N.thicket, ref S[53], g_51);
_ = J.Set(f_50, N.choked, ref S[56], !J.T(J.Get(J.Get(self, N.S, ref S[54]), N.thorns, ref S[55])));
Val tm_52 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 4860474d, true)));
Val sm_53 = (Val)new Three.MeshLambertMaterial(J.O(L4, 2759204d));
{ double k_55 = 0d;
for (; (k_55 < 9d); k_55++) { { double a_56 = ((k_55 / 9d) * 6.283d);
Val m_57 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((1d + ((k_55 % 3d) * 0.2d)), 0d), tm_52);
_ = J.M(J.Get(m_57, N.position, ref S[57]), N.set, ref S[58], (Lib.Cos(a_56) * 1.4d), (0.8d + ((k_55 % 2d) * 0.7d)), (Lib.Sin(a_56) * 1.4d));
_ = J.M(g_51, N.add, ref S[59], m_57);
} } }
Val cap_54 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.4d, 0d), tm_52);
_ = J.Set(J.Get(cap_54, N.position, ref S[61]), N.y, ref S[62], 2.3d);
_ = J.M(g_51, N.add, ref S[63], cap_54);
{ double k_58 = 0d;
for (; (k_58 < 22d); k_58++) { { double a_59 = (k_58 * 2.4d);
double y_60 = (0.4d + ((k_58 % 5d) * 0.55d));
Val sp_61 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.09d, 0.6d, 4d), sm_53);
_ = J.M(J.Get(sp_61, N.position, ref S[64]), N.set, ref S[65], (Lib.Cos(a_59) * 2d), y_60, (Lib.Sin(a_59) * 2d));
_ = J.M(J.Get(sp_61, N.rotation, ref S[66]), N.set, ref S[67], (Lib.Sin(a_59) * 1.5d), 0d, ((-Lib.Cos(a_59)) * 1.5d));
_ = J.M(g_51, N.add, ref S[68], sp_61);
} } }
_ = J.Set(self, N.thornCol, ref S[75], J.O(L5, J.X(J.Get(f_50, N.pos, ref S[69]), ref S[70]), J.Z(J.Get(f_50, N.pos, ref S[71]), ref S[72]), 2.2d, (J.Yn(J.Get(f_50, N.pos, ref S[73]), ref S[74]) + 3.2d)));
_ = J.M(M_world.colliders_154, N.push, ref S[76], J.Get(self, N.thornCol, ref S[77]));
}
u_28 = J.M(J.M(J.M(J.Get(self, N.f2, ref S[78]), N.clone, ref S[79]), N.sub, ref S[80], J.Get(self, N.f1, ref S[81])), N.setY, ref S[82], 0d);
double D_29 = J.N(J.M(u_28, N.length, ref S[83]));
_ = J.M(u_28, N.normalize, ref S[84]);
Val up_30 = (Val)new Three.Vector3((-J.Zn(u_28, ref S[85])), 0d, J.X(u_28, ref S[86]));
_ = J.Set(self, N.u, ref S[87], u_28);
_ = J.Set(self, N.st1, ref S[89], J.Len(J.Get(Y_19, N.stones, ref S[88])));
_ = J.M(Y_19, N.stone, ref S[90], J.M(J.M(J.M(J.Get(self, N.f1, ref S[91]), N.clone, ref S[92]), N.addScaledVector, ref S[93], u_28, (-2.2d)), N.addScaledVector, ref S[94], up_30, (-2.2d)), yawOf_15(u_28));
Val fx_31 = J.M(J.M(J.Get(self, N.f1, ref S[95]), N.clone, ref S[96]), N.addScaledVector, ref S[97], u_28, (D_29 - 6.6d));
_ = J.Set(self, N.fallAt, ref S[98], fx_31);
{ double h_62 = (F2_11 + 0.6d);
Val sheet_63 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(2.6d, h_62), J.Get(J.Get(J.Get(Y_19, N.falls, ref S[99]), N.sheet, ref S[100]), N.material, ref S[101]));
_ = J.M(J.M(J.Get(sheet_63, N.position, ref S[102]), N.copy, ref S[103], fx_31), N.setY, ref S[104], ((y0_21 + (h_62 / 2d)) - 0.3d));
_ = J.Set(J.Get(sheet_63, N.rotation, ref S[106]), N.y, ref S[107], yawOf_15(up_30));
_ = J.M(self, N.lv, ref S[108], sheet_63);
_ = J.Set(self, N.sheet, ref S[109], sheet_63);
Val frozen_64 = J.M(self, N.lv, ref S[110], (Val)new Three.Group());
_ = J.M(J.M(J.Get(frozen_64, N.position, ref S[111]), N.copy, ref S[112], fx_31), N.setY, ref S[113], (y0_21 + F2_11));
{ double k_66 = 0d;
for (; (k_66 < 5d); k_66++) { { double ch_67 = ((F2_11 - 1d) * (0.55d + ((k_66 % 3d) * 0.2d)));
Val m_68 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.6d, 0.25d, ch_67, 5d), J.Get(Y_19, N.iceM, ref S[114]));
_ = J.M(J.Get(m_68, N.position, ref S[115]), N.set, ref S[116], 0d, ((-ch_67) / 2d), 0d);
_ = J.M(J.Get(m_68, N.position, ref S[117]), N.addScaledVector, ref S[118], up_30, ((-1d) + (k_66 * 0.5d)));
_ = J.M(frozen_64, N.add, ref S[119], m_68);
} } }
_ = J.Set(self, N.frozen, ref S[120], frozen_64);
Val lip_65 = J.M(self, N.lv, ref S[121], (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.8d, 0.5d, 2.2d), J.Get(self, N.stoneM, ref S[122])));
_ = J.M(J.M(J.M(J.Get(lip_65, N.position, ref S[123]), N.copy, ref S[124], fx_31), N.addScaledVector, ref S[125], u_28, 1d), N.setY, ref S[126], ((y0_21 + F2_11) - 0.25d));
_ = J.Set(J.Get(lip_65, N.rotation, ref S[128]), N.y, ref S[129], yawOf_15(u_28));
}
_ = J.Set(self, N.ledges, ref S[147], J.M(J.A(J.A(1.6d, 2.4d), J.A(3.2d, 4.8d), J.A(4.8d, 7.2d)), N.map, ref S[130], J.F1((_6, p6_0) => { Val d_69 = J.At(p6_0, 0d);
Val h_70 = J.At(p6_0, 1d);
Val p_71 = J.M(J.M(J.M(J.Get(self, N.f1, ref S[131]), N.clone, ref S[132]), N.addScaledVector, ref S[133], u_28, J.Add((Val)(5d), d_69)), N.setY, ref S[134], J.Add((Val)((y0_21 + F1_10)), h_70));
Val m_72 = J.M(self, N.lv, ref S[135], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1d, 0.45d, 7d), J.Get(Y_19, N.iceM, ref S[136])));
_ = J.M(J.M(J.Get(m_72, N.position, ref S[137]), N.copy, ref S[138], p_71), N.setY, ref S[139], (J.Yn(p_71, ref S[140]) - 0.22d));
Val pf_73 = J.O(L6, J.X(p_71, ref S[141]), J.Z(p_71, ref S[142]), 1.4d, J.Y(p_71, ref S[143]), (J.Yn(p_71, ref S[144]) - 0.4d), false);
_ = J.M(J.Get(G_18, N.platforms, ref S[145]), N.push, ref S[146], pf_73);
return J.O(L7, m_72, pf_73, p_71);
})));
Val cis_32 = J.Set(self, N.cisAt, ref S[151], J.M(J.M(J.Get(self, N.f2, ref S[148]), N.clone, ref S[149]), N.addScaledVector, ref S[150], u_28, (-2.6d)));
_ = J.Set(cis_32, N.y, ref S[152], (y0_21 + F2_11));
{ Val rim_74 = J.M(self, N.lv, ref S[153], (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.5d, 0.3d, 6d, 18d), J.Get(self, N.stoneM, ref S[154])));
_ = J.Set(J.Get(rim_74, N.rotation, ref S[156]), N.x, ref S[157], (Math.PI / 2d));
_ = J.M(J.M(J.Get(rim_74, N.position, ref S[158]), N.copy, ref S[159], cis_32), N.setY, ref S[160], (J.Yn(cis_32, ref S[161]) + 0.6d));
Val wall_75 = J.M(self, N.lv, ref S[162], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.7d, 1.8d, 0.7d, 18d, 1d, true), J.Get(self, N.stoneM, ref S[163])));
_ = J.M(J.M(J.Get(wall_75, N.position, ref S[164]), N.copy, ref S[165], cis_32), N.setY, ref S[166], (J.Yn(cis_32, ref S[167]) + 0.3d));
_ = J.Set(self, N.water, ref S[170], J.M(self, N.lv, ref S[168], (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.45d, 18d), J.Get(Y_19, N.waterM, ref S[169]))));
_ = J.Set(J.Get(J.Get(self, N.water, ref S[173]), N.rotation, ref S[174]), N.x, ref S[175], ((-Math.PI) / 2d));
_ = J.M(J.Get(J.Get(self, N.water, ref S[176]), N.position, ref S[177]), N.copy, ref S[178], cis_32);
_ = J.Set(self, N.ice, ref S[181], J.M(self, N.lv, ref S[179], (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.45d, 18d), J.Get(Y_19, N.iceM, ref S[180]))));
_ = J.Set(J.Get(J.Get(self, N.ice, ref S[184]), N.rotation, ref S[185]), N.x, ref S[186], ((-Math.PI) / 2d));
_ = J.M(J.Get(J.Get(self, N.ice, ref S[187]), N.position, ref S[188]), N.copy, ref S[189], cis_32);
_ = J.M(M_world.colliders_154, N.push, ref S[190], J.O(L5, J.X(cis_32, ref S[191]), J.Z(cis_32, ref S[192]), 1.7d, (J.Yn(cis_32, ref S[193]) + 0.7d)));
}
Val v_33 = J.M(J.M(J.M(J.M(J.Get(self, N.T, ref S[194]), N.clone, ref S[195]), N.sub, ref S[196], J.Get(self, N.f2, ref S[197])), N.setY, ref S[198], 0d), N.normalize, ref S[199]);
Val vp_34 = (Val)new Three.Vector3((-J.Zn(v_33, ref S[200])), 0d, J.X(v_33, ref S[201]));
_ = J.Set(self, N.v, ref S[202], v_33);
_ = J.Set(self, N.st2, ref S[204], J.Len(J.Get(Y_19, N.stones, ref S[203])));
_ = J.M(Y_19, N.stone, ref S[205], J.M(J.M(J.M(J.Get(self, N.f2, ref S[206]), N.clone, ref S[207]), N.addScaledVector, ref S[208], v_33, (-1.5d)), N.addScaledVector, ref S[209], vp_34, 2.6d), yawOf_15(v_33), J.O(L8, true));
_ = J.Set(self, N.pile, ref S[214], J.M(Y_19, N.pileAt, ref S[210], J.M(J.M(J.Get(self, N.f2, ref S[211]), N.clone, ref S[212]), N.addScaledVector, ref S[213], v_33, 3.2d)));
Val q_35 = J.M(J.M(J.M(J.M(J.Get(self, N.f2, ref S[215]), N.clone, ref S[216]), N.sub, ref S[217], J.Get(self, N.T, ref S[218])), N.setY, ref S[219], 0d), N.normalize, ref S[220]);
Val qp_36 = (Val)new Three.Vector3((-J.Zn(q_35, ref S[221])), 0d, J.X(q_35, ref S[222]));
_ = J.M(self, N.makeChest, ref S[223], J.M(J.M(J.M(J.Get(self, N.T, ref S[224]), N.clone, ref S[225]), N.addScaledVector, ref S[226], qp_36, 2.6d), N.addScaledVector, ref S[227], q_35, (-1.6d)), 6965808d, 14721088d);
_ = J.Set(self, N.top, ref S[230], J.M(J.Get(self, N.T, ref S[228]), N.clone, ref S[229]));
_ = J.Set(self, N.fill, ref S[233], (J.T(J.Get(J.Get(self, N.S, ref S[231]), N.full, ref S[232])) ? 1d : 0d));
_ = J.Set(self, N.burnT, ref S[234], (-1d));
_ = J.M(J.Get(Y_19, N.onSeason, ref S[235]), N.push, ref S[236], J.F1((_7, sea_76) => { if ((J.Eq(sea_76, (Val)("spring")) && !J.T(J.Get(J.Get(self, N.S, ref S[237]), N.full, ref S[238])))) { _ = J.Set(J.Get(self, N.S, ref S[240]), N.full, ref S[241], 1d);
if (J.T(J.M(self, N.near, ref S[242], 30d))) { _ = J.M(G_18, N.hintOnce, ref S[243], "alm-fill", "Spring rain fills the cistern on the second floor, and its fall runs again.", 7d);
}
} else if ((J.Eq(sea_76, (Val)("summer")) && J.T(J.Get(J.Get(self, N.S, ref S[244]), N.full, ref S[245])))) { _ = J.Set(J.Get(self, N.S, ref S[247]), N.full, ref S[248], 0d);
if (J.T(J.M(self, N.near, ref S[249], 30d))) { _ = J.M(G_18, N.hintOnce, ref S[250], "alm-dry", "Summer drains the cistern dry.", 5d);
}
} else if (((J.Eq(sea_76, (Val)("winter")) && !J.T(J.Get(J.Get(self, N.S, ref S[251]), N.full, ref S[252]))) && J.T(J.M(self, N.near, ref S[253], 30d)))) { _ = J.M(G_18, N.hintOnce, ref S[254], "alm-nothing", "Winter, but the fall is dry: there is nothing to freeze. Fill the cistern first.", 8d);
}


return default(Val);
}));
return default(Val);
}
public static Val Almanac_16_near(Val self, Val r_77) { Val p_78 = J.Get(J.Get(J.Get(self, N.G, ref S[255]), N.player, ref S[256]), N.pos, ref S[257]);
return (J.T(out Val t9, J.M(self, N.here, ref S[258])) ? (Val)((Lib.Hypot((J.Xn(p_78, ref S[265]) - J.Xn(J.Get(self, N.C, ref S[266]), ref S[267])), (J.Zn(p_78, ref S[268]) - J.Zn(J.Get(self, N.C, ref S[269]), ref S[270]))) < J.N(J.Add(r_77, (Val)(26d))))) : t9);
}
public static Val Almanac_16_prize(Val self) { _ = J.M(J.Get(self, N.G, ref S[271]), N.hintOnce, ref S[272], "alm-anklet", "The Hare's Anklet: hold the sprint and you run a fifth faster than before, everywhere.", 10d);
return default(Val);
}
public static Val Almanac_16_restoreMore(Val self) { if (J.T(J.Get(J.Get(self, N.S, ref S[273]), N.thorns, ref S[274]))) { _ = J.M(self, N.clearThorns, ref S[275], true);
}
_ = J.Set(self, N.fill, ref S[278], (J.T(J.Get(J.Get(self, N.S, ref S[276]), N.full, ref S[277])) ? 1d : 0d));
return default(Val);
}
public static Val Almanac_16_clearThorns(Val self, Val quiet_79) { Val G_80 = J.Get(self, N.G, ref S[279]);
_ = J.Set(J.Get(self, N.S, ref S[281]), N.thorns, ref S[282], 1d);
_ = J.Set(J.At(J.Get(self, N.flowers, ref S[284]), 0d), N.choked, ref S[285], false);
_ = J.Set(J.Get(self, N.thornCol, ref S[287]), N.top, ref S[288], (-1000000000d));
_ = J.Set(J.Get(self, N.thornCol, ref S[290]), N.r, ref S[291], 0d);
if (J.T(quiet_79)) { _ = J.Set(J.Get(self, N.thicket, ref S[293]), N.visible, ref S[294], false);
return default(Val);
}
_ = J.Set(self, N.burnT, ref S[295], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(J.At(J.Get(self, N.flowers, ref S[296]), 0d), N.pos, ref S[297]), N.clone, ref S[298]), N.setY, ref S[299], (J.Yn(J.Get(J.At(J.Get(self, N.flowers, ref S[300]), 0d), N.pos, ref S[301]), ref S[302]) + 1.5d)), J.O(L9, 60d, 16747066d, 6d, 0.9d, 0.5d, 3d));
_ = J.M(G_80, N.hintOnce, ref S[303], "alm-thorns", (J.Eq(J.Get(J.Get(self, N.Y, ref S[304]), N.season, ref S[305]), (Val)("summer")) ? "The thicket burns away. The sunflower under it can grow." : "The thicket burns away. In summer the sunflower under it will grow."), 7d);
_ = J.M(G_80, N.save, ref S[306]);
return default(Val);
}
public static Val Almanac_16_frozenNow(Val self) { return (Val)((J.Eq(J.Get(J.Get(self, N.Y, ref S[307]), N.season, ref S[308]), (Val)("winter")) && (J.N(J.Get(self, N.fill, ref S[310])) > 0.9d)));
}
public static Val Almanac_16_fireAt(Val self, Val pos_81, Val r_82) { Val G_83 = J.Get(self, N.G, ref S[311]);
if (!J.T(J.M(self, N.here, ref S[312]))) { return (Val)(false);
}
if ((!J.T(J.Get(J.Get(self, N.S, ref S[313]), N.thorns, ref S[314])) && (J.N(J.M(pos_81, N.distanceTo, ref S[323], J.M(J.M(v3_14, N.copy, ref S[324], J.Get(J.At(J.Get(self, N.flowers, ref S[325]), 0d), N.pos, ref S[326])), N.setY, ref S[327], (J.Yn(J.Get(J.At(J.Get(self, N.flowers, ref S[328]), 0d), N.pos, ref S[329]), ref S[330]) + 1.5d)))) < J.N(J.Add(r_82, (Val)(2.2d)))))) { Val s_84 = J.Get(J.Get(self, N.Y, ref S[331]), N.season, ref S[332]);
if ((J.Eq(s_84, (Val)("summer")) || J.Eq(s_84, (Val)("autumn")))) { _ = J.M(self, N.clearThorns, ref S[333]);
} else { _ = M_fx.burst_22(pos_81, J.O(L10, 12d, 13162728d, 3d, 0.5d, 0.35d));
_ = M_audio.sfx_20((Val)("splash"), 0.5d);
_ = J.M(G_83, N.hintOnce, ref S[334], "alm-wet", (J.Eq(s_84, (Val)("spring")) ? "Too wet: the thorns will not catch in spring rain. Fire only catches in summer or autumn." : "Too cold: the thorns will not catch under snow. Fire only catches in summer or autumn."), 7d);
}
return (Val)(true);
}
return (Val)(false);
}
public static Val Almanac_16_targets(Val self, Val consider_85, Val wantFire_86) { if (!J.T(J.M(self, N.here, ref S[335]))) { return default(Val);
}
if (((J.T(wantFire_86) || J.Eq(J.Get(J.Get(J.Get(self, N.G, ref S[336]), N.spells, ref S[337]), N.kind, ref S[338]), (Val)("ember"))) && !J.T(J.Get(J.Get(self, N.S, ref S[339]), N.thorns, ref S[340])))) { Val p_87 = J.Get(J.At(J.Get(self, N.flowers, ref S[341]), 0d), N.pos, ref S[342]);
Val pl_88 = J.Get(J.Get(J.Get(self, N.G, ref S[343]), N.player, ref S[344]), N.pos, ref S[345]);
if ((Math.Abs((J.Yn(p_87, ref S[348]) - J.Yn(pl_88, ref S[349]))) < 4d)) { _ = J.C(consider_85, J.M(J.M(p_87, N.clone, ref S[350]), N.setY, ref S[351], (J.Yn(p_87, ref S[352]) + 1.5d)), 0.2d);
}
}
return default(Val);
}
public static Val Almanac_16_tick(Val self, Val dt_89) { Val G_90 = J.Get(self, N.G, ref S[353]);
Val Y_91 = J.Get(self, N.Y, ref S[354]);
Val pl_92 = J.Get(G_90, N.player, ref S[355]);
Val p_93 = J.Get(pl_92, N.pos, ref S[356]);
Val sea_94 = J.Get(Y_91, N.season, ref S[357]);
if ((J.Gn(self, N.burnT, ref S[359]) >= 0d)) { _ = J.Set(self, N.burnT, ref S[361], J.Add(J.Get(self, N.burnT, ref S[360]), dt_89));
double k_99 = Lib.Min(1d, (J.Gn(self, N.burnT, ref S[362]) / 0.9d));
_ = J.M(J.Get(J.Get(self, N.thicket, ref S[363]), N.scale, ref S[364]), N.setScalar, ref S[365], (1d - k_99));
if ((Lib.Random() < (J.N(dt_89) * 40d))) { _ = M_fx.spawn_19(J.M(v3_14, N.set, ref S[366], (J.Xn(J.Get(J.Get(self, N.thicket, ref S[367]), N.position, ref S[368]), ref S[369]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(J.Get(J.Get(self, N.thicket, ref S[370]), N.position, ref S[371]), ref S[372]) + (Lib.Random() * 3d)), (J.Zn(J.Get(J.Get(self, N.thicket, ref S[373]), N.position, ref S[374]), ref S[375]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L11, 0d, 3d, 0d), J.O(L12, 16747066d, 0.6d, 0.35d));
}
if ((k_99 >= 1d)) { _ = J.Set(J.Get(self, N.thicket, ref S[377]), N.visible, ref S[378], false);
_ = J.Set(self, N.burnT, ref S[379], (-1d));
}
}
_ = J.Set(self, N.fill, ref S[384], J.Add(J.Get(self, N.fill, ref S[380]), (Val)((((J.T(J.Get(J.Get(self, N.S, ref S[381]), N.full, ref S[382])) ? 1d : 0d) - J.N(J.Get(self, N.fill, ref S[383]))) * Lib.Min(1d, ((J.N(dt_89) * FILL_V_13) * 3d))))));
bool run_95 = ((J.N(J.Get(self, N.fill, ref S[386])) > 0.5d) && (J.Eq(sea_94, (Val)("spring")) || J.Eq(sea_94, (Val)("autumn"))));
Val fr_96 = J.M(self, N.frozenNow, ref S[387]);
_ = J.Set(J.Get(self, N.water, ref S[391]), N.visible, ref S[392], ((J.N(J.Get(self, N.fill, ref S[390])) > 0.05d) && !J.Eq(sea_94, (Val)("winter"))));
_ = J.Set(J.Get(J.Get(self, N.water, ref S[398]), N.position, ref S[399]), N.y, ref S[400], ((J.Yn(J.Get(self, N.cisAt, ref S[395]), ref S[396]) + 0.05d) + (J.N(J.Get(self, N.fill, ref S[397])) * 0.5d)));
_ = J.Set(J.Get(self, N.ice, ref S[404]), N.visible, ref S[405], ((J.N(J.Get(self, N.fill, ref S[403])) > 0.5d) && J.Eq(sea_94, (Val)("winter"))));
_ = J.Set(J.Get(J.Get(self, N.ice, ref S[410]), N.position, ref S[411]), N.y, ref S[412], (J.Yn(J.Get(self, N.cisAt, ref S[408]), ref S[409]) + 0.58d));
_ = J.Set(J.Get(self, N.sheet, ref S[414]), N.visible, ref S[415], run_95);
_ = J.Set(J.Get(self, N.frozen, ref S[417]), N.visible, ref S[418], fr_96);
{ Arr t25 = J.It(J.Get(self, N.ledges, ref S[419])); for (int it25 = 0; it25 < t25.n; it25++) { Val L_100 = t25.a[it25];
{ _ = J.Set(J.Get(L_100, N.m, ref S[421]), N.visible, ref S[422], fr_96);
_ = J.Set(J.Get(L_100, N.pf, ref S[424]), N.solid, ref S[425], fr_96);
} } }
if ((run_95 && (Lib.Random() < (J.N(dt_89) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_14, N.set, ref S[426], (J.Xn(J.Get(self, N.fallAt, ref S[427]), ref S[428]) + ((Lib.Random() - 0.5d) * 2d)), (J.Gn(self, N.y0, ref S[429]) + 0.3d), (J.Zn(J.Get(self, N.fallAt, ref S[430]), ref S[431]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L11, ((Lib.Random() - 0.5d) * 2d), (2d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 2d)), J.O(L12, 14676735d, 0.6d, 0.35d));
}
double dF1_97 = Lib.Hypot((J.Xn(p_93, ref S[432]) - J.Xn(J.Get(self, N.f1, ref S[433]), ref S[434])), (J.Zn(p_93, ref S[435]) - J.Zn(J.Get(self, N.f1, ref S[436]), ref S[437])));
double dF2_98 = Lib.Hypot((J.Xn(p_93, ref S[438]) - J.Xn(J.Get(self, N.f2, ref S[439]), ref S[440])), (J.Zn(p_93, ref S[441]) - J.Zn(J.Get(self, N.f2, ref S[442]), ref S[443])));
if (((!J.T(J.Get(J.Get(self, N.S, ref S[444]), N.thorns, ref S[445])) && (Lib.Hypot((J.Xn(p_93, ref S[454]) - J.Xn(J.Get(J.At(J.Get(self, N.flowers, ref S[455]), 0d), N.pos, ref S[456]), ref S[457])), (J.Zn(p_93, ref S[458]) - J.Zn(J.Get(J.At(J.Get(self, N.flowers, ref S[459]), 0d), N.pos, ref S[460]), ref S[461]))) < 6d)) && (J.Yn(p_93, ref S[464]) < (J.Gn(self, N.y0, ref S[465]) + 2d)))) { _ = J.M(G_90, N.hintOnce, ref S[466], "alm-thicket", "A thicket chokes the first sunflower of the stair. Thorns burn, when fire can catch.", 8d);
}
if (((((dF1_97 < 5.5d) && (J.Yn(p_93, ref S[469]) > ((J.Gn(self, N.y0, ref S[470]) + F1_10) - 0.6d))) && (J.Yn(p_93, ref S[473]) < ((J.Gn(self, N.y0, ref S[474]) + F1_10) + 2d))) && !J.T(fr_96))) { _ = J.M(G_90, N.hintOnce, ref S[475], "alm-falls", "A fall from the cistern above. Frozen, it would make ledges up, if there were water in it.", 8d);
}
if ((((dF2_98 < 6d) && (J.Yn(p_93, ref S[478]) > ((J.Gn(self, N.y0, ref S[479]) + F2_11) - 0.6d))) && (J.Yn(p_93, ref S[482]) < ((J.Gn(self, N.y0, ref S[483]) + F2_11) + 2d)))) { _ = J.M(G_90, N.hintOnce, ref S[484], "alm-top", "The top is far off and higher. This stone has an arrow: its autumn wind blows that way. And leaves pile up in autumn.", 9d);
}
return default(Val);
}
public static double yawOf_15(Val n_17) => Lib.Atan2(J.Xn(n_17, ref S[485]), J.Zn(n_17, ref S[486]));
}
}
