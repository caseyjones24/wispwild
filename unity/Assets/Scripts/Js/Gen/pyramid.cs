// Written by unity/tools/translate from src/pyramid.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_pyramid {
static readonly Site[] S = new Site[335];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.color, N.emissive, N.roughness, N.metalness, N.transparent, N.opacity);
static readonly Lit L4 = new Lit(N.color);
static readonly Lit L5 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L6 = new Lit(N.c, N.R, N.g, N.sw);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L9 = new Lit(N.m, N.p);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L11 = new Lit(N.i, N.m, N.col, N.at);
static readonly Lit L12 = new Lit(N.k, N.m, N.at, N.t, N.glass, N.p);
static readonly Lit L13 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
public static double F1_9;
public static double F2_10;
public static double WET_SECS_11;
public static double NSTEP_12;
public static double NSHELF_13;
public static readonly Cls Pyramid_14 = new Cls("Pyramid");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_9 = default(double); F2_10 = default(double); WET_SECS_11 = default(double); NSTEP_12 = default(double); NSHELF_13 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_dungeon.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_9 = 12d;
F2_10 = 24d;
WET_SECS_11 = 12d;
NSTEP_12 = 9d;
NSHELF_13 = 6d;
Pyramid_14.Setup((Val)M_dungeon.Dungeon_16);
Pyramid_14.ctor = (Fn)J.F1(Pyramid_14_ctor).o;
Pyramid_14.Method(N.prize, J.F0(Pyramid_14_prize));
Pyramid_14.Method(N.restoreMore, J.F0(Pyramid_14_restoreMore));
Pyramid_14.Method(N.blow, J.F2(Pyramid_14_blow));
Pyramid_14.Method(N.setShelf, J.F2(Pyramid_14_setShelf));
Pyramid_14.Method(N.bake, J.F2(Pyramid_14_bake));
Pyramid_14.Method(N.waterAt, J.F2(Pyramid_14_waterAt));
Pyramid_14.Method(N.fireAt, J.F2(Pyramid_14_fireAt));
Pyramid_14.Method(N.gust, J.F2(Pyramid_14_gust));
Pyramid_14.Method(N.targets, J.F3(Pyramid_14_targets));
Pyramid_14.Method(N.tick, J.F1(Pyramid_14_tick));
return default(Val);
}
public static Val Pyramid_14_ctor(Val self, Val G_15) { Val C_16 = default(Val);
double y0_17 = default(double);
Val dir_18 = default(Val);
Val side_19 = default(Val);
Val lv_20 = default(Val);
Val sandM_22 = default(Val);
Val D_23 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_15, J.O(L0, "pyramid", "dpyr", "dune", "dune", "dune", "pyramid", "The Glass Pyramid", "west of Dunereach", "Firm, blow, bake, climb", "Climb the Glass Pyramid", "Quicksand bars the way. Firm it with water; fire bakes wet sand into glass.", 13150328d, J.O(L1, "The Sandstrider Sandals", "Long jumps carry a quarter farther", 16760944d)));
C_16 = J.Get(self, N.C, ref S[0]);
y0_17 = J.Gn(self, N.y0, ref S[1]);
dir_18 = J.Get(self, N.dir, ref S[2]);
side_19 = J.Get(self, N.side, ref S[3]);
lv_20 = J.Get(self, N.lv, ref S[4]);
Val S_21 = J.Get(self, N.S, ref S[5]);
_ = J.Set(S_21, N.drifts, ref S[7], (J.T(out Val t1, J.Get(S_21, N.drifts, ref S[6])) ? t1 : J.A(0d, 0d, 0d)));
_ = J.Set(S_21, N.glass, ref S[9], (J.T(out Val t2, J.Get(S_21, N.glass, ref S[8])) ? t2 : J.A()));
sandM_22 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 14203008d, true)));
_ = J.Set(self, N.wetM, ref S[10], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 8018490d, true))));
_ = J.Set(self, N.softM, ref S[11], sandM_22);
_ = J.Set(self, N.glassM, ref S[12], M_shaders.shiny_9(J.O(L3, 16760944d, 6961680d, 0.1d, 0.2d, true, 0.85d)));
D_23 = J.Get(G_15, N.dune, ref S[13]);
_ = J.Set(self, N.myPits, ref S[41], J.M(J.A((-7.5d), 0d, 7.5d), N.map, ref S[14], J.F1((_2, o_27) => { Val c_28 = J.M(J.M(J.M(C_16, N.clone, ref S[15]), N.addScaledVector, ref S[16], dir_18, (-6.5d)), N.addScaledVector, ref S[17], side_19, o_27);
_ = J.Set(c_28, N.y, ref S[18], y0_17);
double R_29 = 4.6d;
Val g_30 = J.C(lv_20, (Val)new Three.Group());
_ = J.M(J.Get(g_30, N.position, ref S[19]), N.set, ref S[20], J.X(c_28, ref S[21]), (J.Yn(c_28, ref S[22]) + 0.06d), J.Z(c_28, ref S[23]));
Val disc_31 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(R_29, 32d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 10122312d))));
_ = J.Set(J.Get(disc_31, N.rotation, ref S[25]), N.x, ref S[26], ((-Math.PI) / 2d));
_ = J.M(g_30, N.add, ref S[27], disc_31);
Val sw_32 = (Val)new Three.Group();
_ = J.M(g_30, N.add, ref S[28], sw_32);
{ double k_34 = 1d;
for (; (k_34 <= 3d); k_34++) { { Val ring_35 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(((R_29 * k_34) / 3.6d), 0.08d, 4d, 32d, 4.6d), (Val)new Three.MeshBasicMaterial(J.O(L5, 6965800d, true, 0.6d)));
_ = J.Set(J.Get(ring_35, N.rotation, ref S[30]), N.x, ref S[31], (Math.PI / 2d));
_ = J.Set(J.Get(ring_35, N.position, ref S[33]), N.y, ref S[34], (0.02d * k_34));
_ = J.Set(J.Get(ring_35, N.rotation, ref S[36]), N.z, ref S[37], k_34);
_ = J.M(sw_32, N.add, ref S[38], ring_35);
} } }
Val pit_33 = J.O(L6, c_28, R_29, g_30, sw_32);
_ = J.M(J.Get(D_23, N.pits, ref S[39]), N.push, ref S[40], pit_33);
return pit_33;
})));
Val F_24 = J.Set(self, N.F, ref S[44], J.M(J.M(C_16, N.clone, ref S[42]), N.addScaledVector, ref S[43], dir_18, 2.5d));
_ = J.Set(F_24, N.y, ref S[45], y0_17);
_ = J.M(self, N.floor, ref S[46], F_24, (y0_17 + F1_9), 7d, 16760944d);
{ Val col_36 = J.C(lv_20, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3d, 3.2d, (F2_10 - F1_9), 10d), sandM_22));
_ = J.M(J.Get(col_36, N.position, ref S[47]), N.set, ref S[48], J.X(F_24, ref S[49]), (y0_17 + ((F1_9 + F2_10) / 2d)), J.Z(F_24, ref S[50]));
_ = J.Set(col_36, N.castShadow, ref S[51], true);
_ = J.Set(J.Get(col_36, N.userData, ref S[53]), N.look, ref S[54], "brick");
_ = J.M(J.Get(G_15, N.platforms, ref S[55]), N.push, ref S[56], J.O(L7, J.X(F_24, ref S[57]), J.Z(F_24, ref S[58]), 3d, (y0_17 + F2_10), (y0_17 + F1_9), true));
}
_ = J.M(self, N.floor, ref S[59], F_24, (y0_17 + F2_10), 5.6d, 16760944d);
_ = J.M(self, N.beam, ref S[60], J.M(J.M(F_24, N.clone, ref S[61]), N.setY, ref S[62], (y0_17 + F2_10)), 16760944d);
_ = J.M(self, N.makeChest, ref S[63], J.M(J.M(J.M(F_24, N.clone, ref S[64]), N.setY, ref S[65], (y0_17 + F2_10)), N.addScaledVector, ref S[66], dir_18, 1.6d), 8018490d, 16760944d);
{ double k_37 = 0d;
for (; (k_37 < 4d); k_37++) { { double an_38 = (((k_37 / 4d) * 6.283d) + 0.785d);
double x_39 = (J.Xn(F_24, ref S[67]) + (Lib.Cos(an_38) * 12.6d));
double z_40 = (J.Zn(F_24, ref S[68]) + (Lib.Sin(an_38) * 12.6d));
Val c_41 = J.C(lv_20, (Val)new Three.Mesh((Val)new Three.ConeGeometry(1.1d, (F1_9 + 3d), 4d), sandM_22));
_ = J.M(J.Get(c_41, N.position, ref S[69]), N.set, ref S[70], x_39, (y0_17 + ((F1_9 + 3d) / 2d)), z_40);
_ = J.M(M_world.colliders_154, N.push, ref S[71], J.O(L8, x_39, z_40, 1.1d, ((y0_17 + F1_9) + 2d)));
} } }
double a0_25 = (Lib.Atan2((-J.Zn(dir_18, ref S[72])), (-J.Xn(dir_18, ref S[73]))) + 0.5d);
_ = J.Set(self, N.steps, ref S[74], J.A());
Val stepM_26 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 12097640d, true)));
{ double k_42 = 0d;
for (; (k_42 < NSTEP_12); k_42++) { { double an_43 = (a0_25 + (k_42 * 0.36d));
double x_44 = (J.Xn(F_24, ref S[75]) + (Lib.Cos(an_43) * 8.7d));
double z_45 = (J.Zn(F_24, ref S[76]) + (Lib.Sin(an_43) * 8.7d));
double y_46 = (y0_17 + (1.3d * (k_42 + 1d)));
Val m_47 = J.C(lv_20, (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.4d, 0.5d, 2.4d), stepM_26));
_ = J.M(J.Get(m_47, N.position, ref S[77]), N.set, ref S[78], x_44, (y_46 - 0.25d), z_45);
_ = J.Set(J.Get(m_47, N.rotation, ref S[80]), N.y, ref S[81], (-an_43));
_ = J.Set(m_47, N.visible, ref S[82], false);
_ = J.M(J.Get(self, N.steps, ref S[83]), N.push, ref S[84], J.O(L9, m_47, J.O(L7, x_44, z_45, 1.4d, y_46, (y_46 - 0.4d), true)));
} } }
_ = J.Set(self, N.drifts, ref S[100], J.M(J.A(0d, 1d, 2d), N.map, ref S[85], J.F1((_3, i_48) => { Val mid_49 = J.Get(J.At(J.Get(self, N.steps, ref S[86]), ((J.N(i_48) * 3d) + 1d)), N.p, ref S[87]);
Val m_50 = J.C(lv_20, (Val)new Three.Mesh((Val)new Three.DodecahedronGeometry(1d, 0d), sandM_22));
_ = J.M(J.Get(m_50, N.scale, ref S[88]), N.set, ref S[89], 3.4d, (2.4d + (J.N(i_48) * 1.6d)), 3.4d);
_ = J.M(J.Get(m_50, N.position, ref S[90]), N.set, ref S[91], J.X(mid_49, ref S[92]), (y0_17 + ((2.4d + (J.N(i_48) * 1.6d)) * 0.5d)), J.Z(mid_49, ref S[93]));
_ = J.Set(m_50, N.castShadow, ref S[94], true);
Val col_51 = J.O(L10, J.X(mid_49, ref S[95]), J.Z(mid_49, ref S[96]), 2.6d, ((y0_17 + 2.4d) + (J.N(i_48) * 3.2d)), (y0_17 - 1d));
_ = J.M(M_world.colliders_154, N.push, ref S[97], col_51);
return J.O(L11, i_48, m_50, col_51, (Val)new Three.Vector3(J.X(mid_49, ref S[98]), (y0_17 + 1d), J.Z(mid_49, ref S[99])));
})));
_ = J.Set(self, N.shelves, ref S[101], J.A());
{ double k_52 = 0d;
for (; (k_52 < NSHELF_13); k_52++) { { double an_53 = ((a0_25 + Math.PI) + (k_52 * 0.62d));
double x_54 = (J.Xn(F_24, ref S[102]) + (Lib.Cos(an_53) * 4.5d));
double z_55 = (J.Zn(F_24, ref S[103]) + (Lib.Sin(an_53) * 4.5d));
double y_56 = ((y0_17 + F1_9) + (1.75d * (k_52 + 1d)));
Val m_57 = J.C(lv_20, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 1.2d, 0.5d, 8d), sandM_22));
_ = J.M(J.Get(m_57, N.position, ref S[104]), N.set, ref S[105], x_54, (y_56 - 0.25d), z_55);
_ = J.M(J.Get(self, N.shelves, ref S[106]), N.push, ref S[107], J.O(L12, k_52, m_57, (Val)new Three.Vector3(x_54, y_56, z_55), 0d, false, J.O(L7, x_54, z_55, 1.4d, y_56, (y_56 - 0.4d), true)));
} } }
return default(Val);
}
public static Val Pyramid_14_prize(Val self) { return default(Val);
}
public static Val Pyramid_14_restoreMore(Val self) { Val S_58 = J.Get(self, N.S, ref S[108]);
_ = J.M(J.Get(S_58, N.drifts, ref S[109]), N.forEach, ref S[110], J.F2((_6, v_60, i_61) => { if (J.T(v_60)) { _ = J.M(self, N.blow, ref S[111], J.GetK(J.Get(self, N.drifts, ref S[112]), i_61), true);
}
return default(Val);
}));
{ Arr t9 = J.It(J.Get(S_58, N.glass, ref S[113])); for (int it9 = 0; it9 < t9.n; it9++) { Val k_62 = t9.a[it9];
{ _ = J.M(self, N.bake, ref S[114], J.GetK(J.Get(self, N.shelves, ref S[115]), k_62), true);
} } }
Val D_59 = J.Get(J.Get(self, N.G, ref S[116]), N.dune, ref S[117]);
{ Arr t10 = J.It((J.T(out Val t11, J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[118]), N.state, ref S[119]), N.dune, ref S[120]), N.glass, ref S[121])) ? t11 : J.A())); for (int it10 = 0; it10 < t10.n; it10++) { Val x_63 = J.At(t10.a[it10], 0d);
Val z_64 = J.At(t10.a[it10], 1d);
{ if ((J.T(J.M(J.Get(self, N.myPits, ref S[122]), N.some, ref S[123], J.F1((_7, pt_65) => (Val)((Lib.Hypot((J.N(x_63) - J.Xn(J.Get(pt_65, N.c, ref S[129]), ref S[130])), (J.N(z_64) - J.Zn(J.Get(pt_65, N.c, ref S[131]), ref S[132]))) < J.N(J.Get(pt_65, N.R, ref S[133]))))))) && !J.T(J.M(J.Get(D_59, N.patches, ref S[134]), N.some, ref S[135], J.F1((_8, q_66) => (Val)((Lib.Hypot((J.N(x_63) - J.Xn(q_66, ref S[138])), (J.N(z_64) - J.Zn(q_66, ref S[139]))) < 0.5d))))))) { _ = J.M(D_59, N.addPatch, ref S[140], x_63, z_64, true, true);
}
} } }
return default(Val);
}
public static Val Pyramid_14_blow(Val self, Val d_67, Val quiet_68) { _ = J.SetK(J.Get(J.Get(self, N.S, ref S[144]), N.drifts, ref S[145]), J.Get(d_67, N.i, ref S[143]), 1d);
_ = J.Set(J.Get(d_67, N.m, ref S[147]), N.visible, ref S[148], false);
double i_69 = J.N(J.M(M_world.colliders_154, N.indexOf, ref S[149], J.Get(d_67, N.col, ref S[150])));
if ((i_69 >= 0d)) { _ = J.M(M_world.colliders_154, N.splice, ref S[151], i_69, 1d);
}
{ Arr t14 = J.It(J.M(J.Get(self, N.steps, ref S[152]), N.slice, ref S[153], (J.N(J.Get(d_67, N.i, ref S[154])) * 3d), ((J.N(J.Get(d_67, N.i, ref S[155])) * 3d) + 3d))); for (int it14 = 0; it14 < t14.n; it14++) { Val s_71 = t14.a[it14];
{ _ = J.Set(J.Get(s_71, N.m, ref S[157]), N.visible, ref S[158], true);
if (!J.T(J.M(J.Get(J.Get(self, N.G, ref S[159]), N.platforms, ref S[160]), N.includes, ref S[161], J.Get(s_71, N.p, ref S[162])))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[163]), N.platforms, ref S[164]), N.push, ref S[165], J.Get(s_71, N.p, ref S[166]));
}
} } }
if (J.T(quiet_68)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(d_67, N.at, ref S[167]), N.clone, ref S[168]), N.setY, ref S[169], (J.Yn(J.Get(d_67, N.at, ref S[170]), ref S[171]) + 1.5d)), J.O(L13, 60d, 14729344d, 8d, 1.2d, 0.6d, 2d));
double n_70 = J.Len(J.M(J.Get(J.Get(self, N.S, ref S[172]), N.drifts, ref S[173]), N.filter, ref S[174], Lib.g_Boolean));
_ = J.M(J.Get(J.Get(self, N.G, ref S[175]), N.ui, ref S[176]), N.hint, ref S[177], ((n_70 < 3d) ? string.Concat("The drift blows away. ", J.S(n_70), " of 3.") : "The stair is clear."), 3d);
_ = J.M(J.Get(self, N.G, ref S[178]), N.save, ref S[179]);
return default(Val);
}
public static Val Pyramid_14_setShelf(Val self, Val s_72, Val on_73) { double i_74 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[180]), N.platforms, ref S[181]), N.indexOf, ref S[182], J.Get(s_72, N.p, ref S[183])));
if ((J.T(on_73) && (i_74 < 0d))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[184]), N.platforms, ref S[185]), N.push, ref S[186], J.Get(s_72, N.p, ref S[187]));
}
if ((!J.T(on_73) && (i_74 >= 0d))) { _ = J.M(J.Get(J.Get(self, N.G, ref S[188]), N.platforms, ref S[189]), N.splice, ref S[190], i_74, 1d);
}
return default(Val);
}
public static Val Pyramid_14_bake(Val self, Val s_75, Val quiet_76) { _ = J.Set(s_75, N.glass, ref S[191], true);
_ = J.Set(J.Get(s_75, N.m, ref S[194]), N.material, ref S[195], J.Get(self, N.glassM, ref S[193]));
_ = J.M(self, N.setShelf, ref S[196], s_75, true);
if (!J.T(J.M(J.Get(J.Get(self, N.S, ref S[197]), N.glass, ref S[198]), N.includes, ref S[199], J.Get(s_75, N.k, ref S[200])))) { _ = J.M(J.Get(J.Get(self, N.S, ref S[201]), N.glass, ref S[202]), N.push, ref S[203], J.Get(s_75, N.k, ref S[204]));
}
if (J.T(quiet_76)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_fx.burst_22(J.Get(s_75, N.at, ref S[205]), J.O(L13, 30d, 16760944d, 4d, 0.7d, 0.45d, 2d));
_ = J.M(J.Get(self, N.G, ref S[206]), N.hintOnce, ref S[207], "pyr-glass", "Glass! This shelf will hold for good.", 5d);
_ = J.M(J.Get(self, N.G, ref S[208]), N.save, ref S[209]);
return default(Val);
}
public static Val Pyramid_14_waterAt(Val self, Val pos_77, Val r_78) { if (!J.T(J.M(self, N.here, ref S[210]))) { return (Val)(false);
}
bool hit_79 = false;
{ Arr t17 = J.It(J.Get(self, N.shelves, ref S[211])); for (int it17 = 0; it17 < t17.n; it17++) { Val s_80 = t17.a[it17];
{ if ((!J.T(J.Get(s_80, N.glass, ref S[212])) && (J.N(J.M(pos_77, N.distanceTo, ref S[215], J.Get(s_80, N.at, ref S[216]))) < J.N(J.Add(r_78, (Val)(1.8d)))))) { if ((J.N(J.Get(s_80, N.t, ref S[218])) <= 0d)) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
}
_ = J.Set(s_80, N.t, ref S[219], WET_SECS_11);
_ = J.Set(J.Get(s_80, N.m, ref S[222]), N.material, ref S[223], J.Get(self, N.wetM, ref S[221]));
_ = J.M(self, N.setShelf, ref S[224], s_80, true);
_ = (hit_79 = true);
}
} } }
if (hit_79) { _ = J.M(J.Get(self, N.G, ref S[225]), N.hintOnce, ref S[226], "pyr-wet", "Wet sand holds, for a while. Fire bakes it into glass.", 6d);
}
return (Val)(hit_79);
}
public static Val Pyramid_14_fireAt(Val self, Val pos_81, Val r_82) { if (!J.T(J.M(self, N.here, ref S[227]))) { return (Val)(false);
}
bool hit_83 = false;
{ Arr t19 = J.It(J.Get(self, N.shelves, ref S[228])); for (int it19 = 0; it19 < t19.n; it19++) { Val s_84 = t19.a[it19];
{ if (((!J.T(J.Get(s_84, N.glass, ref S[229])) && (J.N(J.Get(s_84, N.t, ref S[231])) > 0d)) && (J.N(J.M(pos_81, N.distanceTo, ref S[234], J.Get(s_84, N.at, ref S[235]))) < J.N(J.Add(r_82, (Val)(1.8d)))))) { _ = J.M(self, N.bake, ref S[236], s_84);
_ = (hit_83 = true);
}
} } }
return (Val)(hit_83);
}
public static Val Pyramid_14_gust(Val self, Val pl_85, Val f_86) { if (!J.T(J.M(self, N.here, ref S[237]))) { return default(Val);
}
{ Arr t20 = J.It(J.Get(self, N.drifts, ref S[238])); for (int it20 = 0; it20 < t20.n; it20++) { Val d_87 = t20.a[it20];
{ if (J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[239]), N.drifts, ref S[240]), J.Get(d_87, N.i, ref S[241])))) { continue;
}
double dx_88 = (J.Xn(J.Get(d_87, N.at, ref S[242]), ref S[243]) - J.Xn(J.Get(pl_85, N.pos, ref S[244]), ref S[245]));
double dz_89 = (J.Zn(J.Get(d_87, N.at, ref S[246]), ref S[247]) - J.Zn(J.Get(pl_85, N.pos, ref S[248]), ref S[249]));
double dd_90 = Lib.Hypot(dx_88, dz_89);
if ((((dd_90 < 11d) && (Math.Abs((J.Yn(J.Get(d_87, N.at, ref S[254]), ref S[255]) - J.Yn(J.Get(pl_85, N.pos, ref S[256]), ref S[257]))) < 8d)) && ((dd_90 < 3.5d) || ((((dx_88 * J.Xn(f_86, ref S[260])) + (dz_89 * J.Zn(f_86, ref S[261]))) / dd_90) > 0.6d)))) { _ = J.M(self, N.blow, ref S[262], d_87);
return default(Val);
}
} } }
return default(Val);
}
public static Val Pyramid_14_targets(Val self, Val consider_91, Val wantFire_92, Val wantWater_93) { if (!J.T(J.M(self, N.here, ref S[263]))) { return default(Val);
}
Val p_94 = J.Get(J.Get(J.Get(self, N.G, ref S[264]), N.player, ref S[265]), N.pos, ref S[266]);
if ((Lib.Hypot((J.Xn(p_94, ref S[273]) - J.Xn(J.Get(self, N.C, ref S[274]), ref S[275])), (J.Zn(p_94, ref S[276]) - J.Zn(J.Get(self, N.C, ref S[277]), ref S[278]))) > 30d)) { return default(Val);
}
if (J.T(wantWater_93)) { { Arr t21 = J.It(J.Get(self, N.shelves, ref S[279])); for (int it21 = 0; it21 < t21.n; it21++) { Val s_95 = t21.a[it21];
{ if ((((!J.T(J.Get(s_95, N.glass, ref S[280])) && (J.N(J.Get(s_95, N.t, ref S[282])) <= 0d)) && (J.Yn(J.Get(s_95, N.at, ref S[286]), ref S[287]) > (J.Yn(p_94, ref S[288]) - 1d))) && (J.Yn(J.Get(s_95, N.at, ref S[292]), ref S[293]) < (J.Yn(p_94, ref S[294]) + 4d)))) { _ = J.C(consider_91, J.Get(s_95, N.at, ref S[295]), 0.2d);
}
} } }
}
if (J.T(wantFire_92)) { { Arr t22 = J.It(J.Get(self, N.shelves, ref S[296])); for (int it22 = 0; it22 < t22.n; it22++) { Val s_96 = t22.a[it22];
{ if (((!J.T(J.Get(s_96, N.glass, ref S[297])) && (J.N(J.Get(s_96, N.t, ref S[299])) > 0d)) && (Math.Abs((J.Yn(J.Get(s_96, N.at, ref S[303]), ref S[304]) - J.Yn(p_94, ref S[305]))) < 4d))) { _ = J.C(consider_91, J.Get(s_96, N.at, ref S[306]), 0.25d);
}
} } }
}
if ((!J.T(wantFire_92) && !J.T(wantWater_93))) { { Arr t23 = J.It(J.Get(self, N.drifts, ref S[307])); for (int it23 = 0; it23 < t23.n; it23++) { Val d_97 = t23.a[it23];
{ if (!J.T(J.GetK(J.Get(J.Get(self, N.S, ref S[308]), N.drifts, ref S[309]), J.Get(d_97, N.i, ref S[310])))) { _ = J.C(consider_91, J.Get(d_97, N.at, ref S[311]), 0.15d);
}
} } }
}
return default(Val);
}
public static Val Pyramid_14_tick(Val self, Val dt_98) { { Arr t24 = J.It(J.Get(self, N.shelves, ref S[312])); for (int it24 = 0; it24 < t24.n; it24++) { Val s_99 = t24.a[it24];
{ if ((!J.T(J.Get(s_99, N.glass, ref S[313])) && (J.N(J.Get(s_99, N.t, ref S[315])) > 0d))) { _ = J.Set(s_99, N.t, ref S[317], (J.N(J.Get(s_99, N.t, ref S[316])) - J.N(dt_98)));
if ((J.N(J.Get(s_99, N.t, ref S[319])) <= 0d)) { _ = J.Set(J.Get(s_99, N.m, ref S[322]), N.material, ref S[323], J.Get(self, N.softM, ref S[321]));
_ = J.M(self, N.setShelf, ref S[324], s_99, false);
_ = M_audio.sfx_20((Val)("pop"), 0.4d);
} else { _ = J.Set(J.Get(J.Get(s_99, N.m, ref S[332]), N.position, ref S[333]), N.y, ref S[334], ((J.Yn(J.Get(s_99, N.at, ref S[327]), ref S[328]) - 0.25d) - ((J.N(J.Get(s_99, N.t, ref S[330])) < 2d) ? ((2d - J.N(J.Get(s_99, N.t, ref S[331]))) * 0.05d) : 0d)));
}
}
} } }
return default(Val);
}
}
}
