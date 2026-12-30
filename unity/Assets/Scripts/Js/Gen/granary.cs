// Written by unity/tools/translate from src/granary.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_granary {
static readonly Site[] S = new Site[670];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L3 = new Lit(N.rnd);
static readonly Lit L4 = new Lit(N.mesh, N.noLight);
static readonly Lit L5 = new Lit(N.color);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L7 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.y0, N.top, N.on);
static readonly Lit L9 = new Lit(N.mesh);
static readonly Lit L10 = new Lit(N.length);
static readonly Lit L11 = new Lit(N.a, N.r, N.h, N.sp, N.p);
static readonly Lit L12 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L13 = new Lit(N.x, N.y, N.z);
static readonly Lit L14 = new Lit(N.color, N.life, N.size);
public static double F1_11;
public static double F2_12;
public static double TOP_13;
public static double CALM_T_14;
public static double STING_R_15;
public static double HORNETS_16;
public static Val v3_17;
public static Val m4_18;
public static Val q4_19;
public static Val s3_20;
public static readonly Cls Granary_21 = new Cls("Granary");
static Arr kept115;
static Arr kept116;
static Arr kept117;
static Arr kept118;
static Arr kept119;
static Arr kept120;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_11 = default(double); F2_12 = default(double); TOP_13 = default(double); CALM_T_14 = default(double); STING_R_15 = default(double); HORNETS_16 = default(double); v3_17 = default(Val); m4_18 = default(Val); q4_19 = default(Val); s3_20 = default(Val); }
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
F1_11 = 16d;
F2_12 = 31d;
TOP_13 = 41d;
CALM_T_14 = 22d;
STING_R_15 = 4.6d;
HORNETS_16 = 26d;
v3_17 = (Val)new Three.Vector3();
m4_18 = (Val)new Three.Matrix4();
q4_19 = (Val)new Three.Quaternion();
s3_20 = (Val)new Three.Vector3();
Granary_21.Setup((Val)M_dungeon.Dungeon_16);
Granary_21.ctor = (Fn)J.F1(Granary_21_ctor).o;
Granary_21.Getter(N.S, J.F0(Granary_21_get_S));
Granary_21.Method(N.lightKiln, J.F1(Granary_21_lightKiln));
Granary_21.Method(N.restoreMore, J.F0(Granary_21_restoreMore));
Granary_21.Method(N.stung, J.F0(Granary_21_stung));
Granary_21.Method(N.targets, J.F2(Granary_21_targets));
Granary_21.Method(N.fireAt, J.F2(Granary_21_fireAt));
Granary_21.Method(N.update, J.F1(Granary_21_update));
Granary_21.Method(N.tick, J.F1(Granary_21_tick));
return default(Val);
}
public static Val Granary_21_ctor(Val self, Val G_22) { Val T_23 = default(Val);
Val C_24 = default(Val);
double y0_25 = default(double);
Val woodM_29 = default(Val);
Val strawM_31 = default(Val);
Val fuseM_32 = default(Val);
Val trough_36 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_22, J.O(L0, "gran", "tgran", "tind", "tind", "tind", "Granary", "The Granary", "east of Tinderfell", "Every floor its fire", "Reach the top of the Granary", "The Granary's straw burns like the heath, and the same wind drives it. A gust anywhere turns it.", 9075304d, J.O(L1, "The Kiln Kite", "Glide over any lit lamp and its hot air lifts you", 16747056d)));
T_23 = J.Set(self, N.T, ref S[1], J.Get(G_22, N.tind, ref S[0]));
C_24 = J.Get(self, N.C, ref S[2]);
y0_25 = J.Gn(self, N.y0, ref S[3]);
Val at_26(Val x_37, Val z_38, double y_39) => (Val)new Three.Vector3(J.Add(J.X(C_24, ref S[4]), x_37), (y0_25 + y_39), J.Add(J.Z(C_24, ref S[5]), z_38));
Val s_27 = J.Get(G_22, N.scene, ref S[6]);
Val L_28(double c_40, Val p3_1) { Val o_41 = J.Def(p3_1) ? p3_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_40).Put(N.flatShading, true).Spread(o_41))); }
woodM_29 = J.Set(self, N.woodM, ref S[7], L_28(6965806d, default(Val)));
Val darkM_30 = L_28(3812386d, default(Val));
strawM_31 = L_28(14202976d, default(Val));
fuseM_32 = L_28(10123840d, default(Val));
Val hiveM_33 = L_28(10127984d, default(Val));
Val deck_34(Val p_42, double r_43, bool post_44) { _ = J.M(self, N.floor, ref S[8], p_42, J.Y(p_42, ref S[9]), r_43, 16751168d);
if (!post_44) { return default(Val);
}
double h_45 = (J.Yn(p_42, ref S[10]) - y0_25);
Val col_46 = J.M(self, N.lv, ref S[11], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 1.4d, h_45, 8d), woodM_29));
_ = J.M(J.M(J.Get(col_46, N.position, ref S[12]), N.copy, ref S[13], p_42), N.setY, ref S[14], ((J.Yn(p_42, ref S[15]) - (h_45 / 2d)) - 0.6d));
_ = J.Set(col_46, N.castShadow, ref S[16], true);
_ = J.M(M_world.colliders_154, N.push, ref S[17], J.O(L2, J.X(p_42, ref S[18]), J.Z(p_42, ref S[19]), 1.3d, (J.Yn(p_42, ref S[20]) - 0.8d), (y0_25 - 1d)));
{ double k_47 = 0d;
for (; (k_47 < 4d); k_47++) { { double a_48 = (((k_47 * Math.PI) / 2d) + 0.4d);
Val b_49 = J.M(self, N.lv, ref S[21], (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 0.3d, (r_43 * 0.9d)), woodM_29));
_ = J.M(J.M(J.Get(b_49, N.position, ref S[22]), N.copy, ref S[23], p_42), N.setY, ref S[24], (J.Yn(p_42, ref S[25]) - 1.6d));
_ = J.Set(J.Tmp(out Val t1, J.Get(b_49, N.position, ref S[26])), N.x, ref S[28], (J.Xn(t1, ref S[27]) + ((Lib.Sin(a_48) * r_43) * 0.45d)));
_ = J.Set(J.Tmp(out Val t2, J.Get(b_49, N.position, ref S[29])), N.z, ref S[31], (J.Zn(t2, ref S[30]) + ((Lib.Cos(a_48) * r_43) * 0.45d)));
_ = J.Set(J.Get(b_49, N.rotation, ref S[33]), N.y, ref S[34], a_48);
_ = J.Set(J.Get(b_49, N.rotation, ref S[36]), N.x, ref S[37], 0.5d);
} } }
return default(Val);
}
_ = J.Set(self, N.f1, ref S[38], at_26((Val)((-2d)), (Val)(0d), F1_11));
_ = deck_34(J.Get(self, N.f1, ref S[39]), 8.5d, true);
_ = J.Set(self, N.f2, ref S[40], at_26((Val)(12d), (Val)((-3d)), F2_12));
_ = deck_34(J.Get(self, N.f2, ref S[41]), 6.5d, true);
_ = J.Set(self, N.topC, ref S[42], at_26((Val)(9.5d), (Val)((-14d)), TOP_13));
_ = deck_34(J.Get(self, N.topC, ref S[43]), 5d, true);
_ = J.M(self, N.beam, ref S[44], J.Get(self, N.topC, ref S[45]), 16747056d);
{ Val land_50 = J.M(J.M(C_24, N.clone, ref S[46]), N.addScaledVector, ref S[47], J.Get(self, N.dir, ref S[48]), (-24d));
double R_51 = 22d;
double k_52 = 0d;
{ double ix_53 = (-8d);
for (; (ix_53 <= 8d); ix_53++) { { { double iz_54 = (-8d);
for (; (iz_54 <= 8d); iz_54++) { { double x_55 = ((J.Xn(C_24, ref S[49]) + (ix_53 * 3d)) + (Lib.Sin(((ix_53 * 7.1d) + (iz_54 * 3.3d))) * 0.7d));
double z_56 = ((J.Zn(C_24, ref S[50]) + (iz_54 * 3d)) + (Lib.Cos(((ix_53 * 2.3d) - (iz_54 * 5.9d))) * 0.7d));
if (((((Lib.Hypot((x_55 - J.Xn(C_24, ref S[53])), (z_56 - J.Zn(C_24, ref S[54]))) > R_51) || (x_55 > (J.Xn(C_24, ref S[56]) + 1d))) || (Lib.Hypot((x_55 - J.Xn(J.Get(self, N.f1, ref S[61]), ref S[62])), (z_56 - J.Zn(J.Get(self, N.f1, ref S[63]), ref S[64]))) < 9d)) || (Lib.Hypot((x_55 - J.Xn(land_50, ref S[67])), (z_56 - J.Zn(land_50, ref S[68]))) < 6d))) { continue;
}
double y_57 = M_world.groundAt_144(x_55, z_56, (y0_25 + 4d));
if (((y_57 == (-double.PositiveInfinity)) || (Math.Abs((y_57 - y0_25)) > 2d))) { continue;
}
if (J.T(J.M(T_23, N.addCell, ref S[69], "grass", x_55, y_57, z_56, J.O(L3, ((k_52++ * 0.618d) % 1d))))) { _ = J.Set(self, N.nField, ref S[71], ((J.T(out double t5, J.Gn(self, N.nField, ref S[70])) ? t5 : 0d) + 1d));
}
} } }
} } }
}
_ = J.Set(self, N.fuse, ref S[72], J.A());
Val fp_35 = J.A();
{ double i_58 = 0d;
for (; (i_58 <= 6d); i_58++) { { _ = J.M(fp_35, N.push, ref S[73], J.A((4.5d - (i_58 * 1.5d)), 3d));
} } }
{ double i_59 = 1d;
for (; (i_59 <= 4d); i_59++) { { _ = J.M(fp_35, N.push, ref S[74], J.A((-4.5d), (3d - (i_59 * 1.5d))));
} } }
{ double i_60 = 1d;
for (; (i_60 <= 6d); i_60++) { { _ = J.M(fp_35, N.push, ref S[75], J.A(((-4.5d) + (i_60 * 1.5d)), (-3d)));
} } }
trough_36 = L_28(4864558d, default(Val));
_ = J.M(fp_35, N.forEach, ref S[76], J.F2((_5, p5_0, i_63) => { Val x_61 = J.At(p5_0, 0d);
Val z_62 = J.At(p5_0, 1d);
Val p_64 = J.M(J.M(J.Get(self, N.f1, ref S[77]), N.clone, ref S[78]), N.add, ref S[79], J.M(v3_17, N.set, ref S[80], x_61, 0d, z_62));
Val g_65 = J.M(self, N.lv, ref S[81], (Val)new Three.Group());
_ = J.M(J.Get(g_65, N.position, ref S[82]), N.copy, ref S[83], p_64);
Val cord_66 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.22d, 1.6d, 6d), fuseM_32);
_ = J.Set(J.Get(cord_66, N.rotation, ref S[85]), N.z, ref S[86], (Math.PI / 2d));
if (((J.N(i_63) >= 7d) && (J.N(i_63) <= 10d))) { _ = J.M(J.Get(cord_66, N.rotation, ref S[87]), N.set, ref S[88], (Math.PI / 2d), 0d, 0d);
}
_ = J.Set(J.Get(cord_66, N.position, ref S[90]), N.y, ref S[91], 0.22d);
_ = J.M(g_65, N.add, ref S[92], cord_66);
Val bed_67 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((((J.N(i_63) >= 7d) && (J.N(i_63) <= 10d)) ? 0.7d : 1.7d), 0.1d, (((J.N(i_63) >= 7d) && (J.N(i_63) <= 10d)) ? 1.7d : 0.7d)), trough_36);
_ = J.Set(J.Get(bed_67, N.position, ref S[94]), N.y, ref S[95], 0.04d);
_ = J.M(self, N.lv, ref S[96], bed_67);
_ = J.M(J.M(J.Get(bed_67, N.position, ref S[97]), N.copy, ref S[98], p_64), N.setY, ref S[99], (J.Yn(p_64, ref S[100]) + 0.04d));
if (J.Eq(i_63, (Val)(0d))) { Val tuft_69 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.4d, 0.9d, 5d), strawM_31);
_ = J.M(J.Get(tuft_69, N.position, ref S[101]), N.set, ref S[102], 0.5d, 0.45d, 0d);
_ = J.M(g_65, N.add, ref S[103], tuft_69);
_ = J.Set(self, N.headGlow, ref S[104], M_fx.glowSprite_24((Val)(16756800d), 0.5d, 1.2d));
_ = J.M(J.Get(J.Get(self, N.headGlow, ref S[105]), N.position, ref S[106]), N.set, ref S[107], 0.5d, 1.2d, 0d);
_ = J.M(g_65, N.add, ref S[108], J.Get(self, N.headGlow, ref S[109]));
}
Val c_68 = J.M(T_23, N.addCell, ref S[110], "fuse", J.X(p_64, ref S[111]), J.Y(p_64, ref S[112]), J.Z(p_64, ref S[113]), J.O(L4, g_65, (J.N(i_63) > 0d)));
if (J.T(c_68)) { _ = J.Set(J.Get(g_65, N.userData, ref S[115]), N.m0, ref S[116], fuseM_32);
_ = J.M(J.Get(self, N.fuse, ref S[117]), N.push, ref S[118], c_68);
}
return default(Val);
}));
_ = J.Set(self, N.fuseHead, ref S[120], J.At(J.Get(self, N.fuse, ref S[119]), 0d));
{ Val k_70 = J.Set(self, N.kilnAt, ref S[125], J.M(J.M(J.Get(self, N.f1, ref S[121]), N.clone, ref S[122]), N.add, ref S[123], J.M(v3_17, N.set, ref S[124], 6.7d, 0d, (-3d))));
Val g_71 = J.M(self, N.lv, ref S[126], (Val)new Three.Group());
_ = J.M(J.Get(g_71, N.position, ref S[127]), N.copy, ref S[128], k_70);
Val brick_72 = L_28(9062962d, default(Val));
Val body_73 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.8d, 2.2d, 2.8d), brick_72);
_ = J.Set(J.Get(body_73, N.position, ref S[130]), N.y, ref S[131], 1.1d);
_ = J.M(g_71, N.add, ref S[132], body_73);
Val mouth_74 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.2d, 1d, 1.3d), (Val)new Three.MeshBasicMaterial(J.O(L5, 1707528d)));
_ = J.M(J.Get(mouth_74, N.position, ref S[133]), N.set, ref S[134], (-1.41d), 0.7d, 0d);
_ = J.M(g_71, N.add, ref S[135], mouth_74);
_ = J.Set(self, N.mouth, ref S[136], mouth_74);
Val grate_75 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.1d, 1.1d, 0.12d, 10d), darkM_30);
_ = J.Set(J.Get(grate_75, N.position, ref S[138]), N.y, ref S[139], 2.26d);
_ = J.M(g_71, N.add, ref S[140], grate_75);
{ Arr t12 = (kept115 ??= J.It(J.A((-1d), 1d))); for (int it12 = 0; it12 < t12.n; it12++) { Val sx_76 = t12.a[it12];
{ { Arr t13 = (kept116 ??= J.It(J.A((-1d), 1d))); for (int it13 = 0; it13 < t13.n; it13++) { Val sz_77 = t13.a[it13];
{ Val bar_78 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.3d, 0.6d, 0.3d), brick_72);
_ = J.M(J.Get(bar_78, N.position, ref S[141]), N.set, ref S[142], (J.N(sx_76) * 1.2d), 2.5d, (J.N(sz_77) * 1.2d));
_ = J.M(g_71, N.add, ref S[143], bar_78);
} } }
} } }
_ = J.Set(self, N.kilnGlow, ref S[144], M_fx.glowSprite_24((Val)(16738848d), 0.01d, 2.6d));
_ = J.Set(J.Get(J.Get(self, N.kilnGlow, ref S[147]), N.position, ref S[148]), N.y, ref S[149], 2.6d);
_ = J.M(g_71, N.add, ref S[150], J.Get(self, N.kilnGlow, ref S[151]));
_ = J.M(M_world.colliders_154, N.push, ref S[152], J.O(L6, J.X(k_70, ref S[153]), J.Z(k_70, ref S[154]), 1.6d, (J.Yn(k_70, ref S[155]) + 2.3d)));
_ = J.M(J.Get(G_22, N.platforms, ref S[156]), N.push, ref S[157], J.O(L7, J.X(k_70, ref S[158]), J.Z(k_70, ref S[159]), 1.5d, (J.Yn(k_70, ref S[160]) + 2.32d), (J.Yn(k_70, ref S[161]) + 1.9d), true));
_ = J.M(J.Get(T_23, N.lifts, ref S[162]), N.push, ref S[163], J.O(L8, J.X(k_70, ref S[164]), J.Z(k_70, ref S[165]), 2.4d, (J.Yn(k_70, ref S[166]) + 1.5d), ((y0_25 + F2_12) + 4d), J.F0((_6) => (Val)(!!J.T(J.Get(J.Get(self, N.S, ref S[167]), N.kiln, ref S[168]))))));
_ = J.M(J.Get(T_23, N.onBurn, ref S[169]), N.push, ref S[170], J.F1((_7, c_79) => { if ((J.Eq(c_79, J.At(J.Get(self, N.fuse, ref S[171]), (J.Len(J.Get(self, N.fuse, ref S[172])) - 1d))) && !J.T(J.Get(J.Get(self, N.S, ref S[173]), N.kiln, ref S[174])))) { _ = J.Set(self, N.kilnT, ref S[175], 0.6d);
}
return default(Val);
}));
}
{ Val pc_80 = default(Val);
Val h_82 = default(Val);
pc_80 = J.Set(self, N.patchAt, ref S[176], at_26((Val)(9.5d), (Val)((-2d)), F2_12));
_ = J.Set(self, N.patch, ref S[177], J.A());
Val spots_81 = J.A(J.A(0d, 0d));
{ double k_88 = 0d;
for (; (k_88 < 6d); k_88++) { { _ = J.M(spots_81, N.push, ref S[178], J.A((Lib.Cos((((k_88 * Math.PI) / 3d) + 0.3d)) * 2d), (Lib.Sin((((k_88 * Math.PI) / 3d) + 0.3d)) * 2d)));
} } }
_ = J.M(spots_81, N.forEach, ref S[179], J.F2((_8, p8_0, i_91) => { Val x_89 = J.At(p8_0, 0d);
Val z_90 = J.At(p8_0, 1d);
Val p_92 = J.M(J.M(pc_80, N.clone, ref S[180]), N.add, ref S[181], J.M(v3_17, N.set, ref S[182], x_89, 0d, z_90));
Val g_93 = J.M(self, N.lv, ref S[183], (Val)new Three.Group());
_ = J.M(J.Get(g_93, N.position, ref S[184]), N.copy, ref S[185], p_92);
{ double j_95 = 0d;
for (; (j_95 < 3d); j_95++) { { Val pile_96 = (Val)new Three.Mesh((Val)new Three.ConeGeometry((0.7d - (j_95 * 0.12d)), 0.8d, 6d), strawM_31);
_ = J.M(J.Get(pile_96, N.position, ref S[186]), N.set, ref S[187], (Lib.Cos(J.N(J.Add((Val)((j_95 * 2.1d)), i_91))) * 0.35d), (0.3d + (j_95 * 0.18d)), (Lib.Sin(J.N(J.Add((Val)((j_95 * 2.1d)), i_91))) * 0.35d));
_ = J.M(g_93, N.add, ref S[188], pile_96);
} } }
_ = J.Set(J.Get(g_93, N.userData, ref S[190]), N.m0, ref S[191], strawM_31);
Val c_94 = J.M(T_23, N.addCell, ref S[192], "straw", J.X(p_92, ref S[193]), J.Y(p_92, ref S[194]), J.Z(p_92, ref S[195]), J.O(L9, g_93));
if (J.T(c_94)) { _ = J.M(J.Get(self, N.patch, ref S[196]), N.push, ref S[197], c_94);
}
return default(Val);
}));
h_82 = J.Set(self, N.hiveAt, ref S[198], at_26((Val)(9.5d), (Val)((-9.5d)), (F2_12 + 4.2d)));
Val g_83 = J.M(self, N.lv, ref S[199], (Val)new Three.Group());
_ = J.M(J.Get(g_83, N.position, ref S[200]), N.copy, ref S[201], h_82);
_ = J.Set(self, N.hive, ref S[202], g_83);
Val body_84 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1.1d, 9d, 7d), hiveM_33);
_ = J.M(J.Get(body_84, N.scale, ref S[203]), N.set, ref S[204], 1d, 1.35d, 1d);
_ = J.M(g_83, N.add, ref S[205], body_84);
{ double k_97 = 0d;
for (; (k_97 < 4d); k_97++) { { Val ring_98 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((1.08d - (Math.Abs((k_97 - 1.5d)) * 0.12d)), 0.09d, 4d, 14d), darkM_30);
_ = J.Set(J.Get(ring_98, N.rotation, ref S[207]), N.x, ref S[208], (Math.PI / 2d));
_ = J.Set(J.Get(ring_98, N.position, ref S[210]), N.y, ref S[211], ((-0.9d) + (k_97 * 0.6d)));
_ = J.M(g_83, N.add, ref S[212], ring_98);
} } }
Val hole_85 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.28d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L5, 1182214d)));
_ = J.M(J.Get(hole_85, N.position, ref S[213]), N.set, ref S[214], 0d, (-0.5d), 1.05d);
_ = J.M(g_83, N.add, ref S[215], hole_85);
Val stem_86 = J.M(self, N.lv, ref S[216], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.08d, 0.08d, ((TOP_13 - F2_12) - 5.3d), 4d), darkM_30));
_ = J.M(J.M(J.Get(stem_86, N.position, ref S[217]), N.copy, ref S[218], h_82), N.setY, ref S[219], (((J.Yn(h_82, ref S[220]) + y0_25) + TOP_13) / 2d));
Val bg_87 = (Val)new Three.BoxGeometry(0.16d, 0.12d, 0.26d);
_ = J.Set(self, N.swarm, ref S[221], (Val)new Three.InstancedMesh(bg_87, (Val)new Three.MeshBasicMaterial(J.O(L5, 2760720d)), HORNETS_16));
_ = J.Set(J.Get(J.Get(self, N.swarm, ref S[224]), N.userData, ref S[225]), N.level, ref S[226], "tind");
_ = J.Set(J.Get(self, N.swarm, ref S[228]), N.frustumCulled, ref S[229], false);
_ = J.M(s_27, N.add, ref S[230], J.Get(self, N.swarm, ref S[231]));
_ = J.Set(self, N.bees, ref S[233], Lib.Array_from(J.O(L10, HORNETS_16), J.F2((_9, __99, i_100) => J.O(L11, (J.N(i_100) * 2.4d), (1.6d + ((J.N(i_100) % 5d) * 0.5d)), (((J.N(i_100) % 7d) * 0.5d) - 1.5d), (1.4d + ((J.N(i_100) % 4d) * 0.4d)), J.M(h_82, N.clone, ref S[232])))));
_ = J.Set(self, N.calmT, ref S[234], 0d);
_ = J.Set(self, N.stingT, ref S[235], 0d);
_ = J.Set(self, N.buzzT, ref S[236], 0d);
}
{ Val b_101 = at_26((Val)(12d), (Val)((-3d)), 0d);
Val g_102 = J.M(self, N.lv, ref S[237], (Val)new Three.Group());
_ = J.M(J.Get(g_102, N.position, ref S[238]), N.copy, ref S[239], b_101);
_ = J.Set(J.Get(g_102, N.rotation, ref S[241]), N.y, ref S[242], 0.12d);
Val plank_103 = L_28(9067062d, default(Val));
Val thatch_104 = L_28(13148240d, default(Val));
Val trim_105 = L_28(4863012d, default(Val));
Val body_106 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(11d, 6d, 8d), plank_103);
_ = J.Set(J.Get(body_106, N.position, ref S[244]), N.y, ref S[245], 3d);
_ = J.Set(body_106, N.castShadow, ref S[247], J.Set(body_106, N.receiveShadow, ref S[246], true));
_ = J.M(g_102, N.add, ref S[248], body_106);
Val roof_107 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.01d, 6.6d, 12.6d, 4d, 1d), thatch_104);
_ = J.M(J.Get(roof_107, N.scale, ref S[249]), N.set, ref S[250], 1d, 0.36d, 0.9d);
_ = J.M(J.Get(roof_107, N.rotation, ref S[251]), N.set, ref S[252], 0d, (Math.PI / 4d), (Math.PI / 2d));
_ = J.Set(J.Get(roof_107, N.position, ref S[254]), N.y, ref S[255], 6d);
_ = J.M(g_102, N.add, ref S[256], roof_107);
Val ridge_108 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(12.6d, 0.4d, 0.5d), trim_105);
_ = J.Set(J.Get(ridge_108, N.position, ref S[258]), N.y, ref S[259], 8.35d);
_ = J.M(g_102, N.add, ref S[260], ridge_108);
Val door_109 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.2d, 4d, 3.4d), trim_105);
_ = J.M(J.Get(door_109, N.position, ref S[261]), N.set, ref S[262], (-5.55d), 2d, 0d);
_ = J.M(g_102, N.add, ref S[263], door_109);
{ Arr t24 = (kept117 ??= J.It(J.A((-1d), 1d))); for (int it24 = 0; it24 < t24.n; it24++) { Val e_110 = t24.a[it24];
{ Val x_111 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.22d, 0.25d, 4.6d), plank_103);
_ = J.M(J.Get(x_111, N.position, ref S[264]), N.set, ref S[265], (-5.6d), 2d, 0d);
_ = J.Set(J.Get(x_111, N.rotation, ref S[267]), N.x, ref S[268], (J.N(e_110) * 0.86d));
_ = J.M(g_102, N.add, ref S[269], x_111);
} } }
{ double k_112 = 0d;
for (; (k_112 < 3d); k_112++) { { Val w_113 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.2d, 1.1d, 1.1d), (Val)new Three.MeshBasicMaterial(J.O(L5, 1708040d)));
_ = J.M(J.Get(w_113, N.position, ref S[270]), N.set, ref S[271], (-5.55d), 4.6d, ((-2.6d) + (k_112 * 2.6d)));
if ((k_112 != 1d)) { _ = J.M(g_102, N.add, ref S[272], w_113);
}
} } }
{ Arr t26 = (kept118 ??= J.It(J.A(J.A((-4.6d), (-3.1d)), J.A((-4.6d), 3.1d), J.A(4.6d, (-3.1d)), J.A(4.6d, 3.1d)))); for (int it26 = 0; it26 < t26.n; it26++) { Val dx_114 = J.At(t26.a[it26], 0d);
Val dz_115 = J.At(t26.a[it26], 1d);
{ _ = J.M(M_world.colliders_154, N.push, ref S[273], J.O(L6, ((J.Xn(b_101, ref S[274]) + (J.N(dx_114) * 0.99d)) - (J.N(dz_115) * 0.12d)), ((J.Zn(b_101, ref S[275]) + (J.N(dz_115) * 0.99d)) + (J.N(dx_114) * 0.12d)), 2d, (J.Yn(b_101, ref S[276]) + 6d)));
} } }
{ Arr t27 = (kept119 ??= J.It(J.A(J.A((-2d), 0d), J.A(2d, 0d)))); for (int it27 = 0; it27 < t27.n; it27++) { Val dx_116 = J.At(t27.a[it27], 0d);
Val dz_117 = J.At(t27.a[it27], 1d);
{ _ = J.M(M_world.colliders_154, N.push, ref S[277], J.O(L6, J.Add(J.X(b_101, ref S[278]), dx_116), J.Add(J.Z(b_101, ref S[279]), dz_117), 3.6d, (J.Yn(b_101, ref S[280]) + 6.5d)));
} } }
}
{ Val bale_118 = (Val)new Three.BoxGeometry(1.6d, 1.1d, 1.1d);
Val bm_119 = strawM_31;
Val bands_120 = L_28(9071162d, default(Val));
Val R_121 = J.A(J.A((-6d), 10d, 0.3d), J.A((-4.6d), 11.2d, 1.1d), J.A((-12d), (-9d), 0.9d), J.A((-13d), (-10.4d), 0.2d), J.A(3d, 13d, 1.4d), J.A(16d, 9d, 0.5d), J.A(18d, (-12d), 1.2d));
{ Arr t28 = J.It(R_121); for (int it28 = 0; it28 < t28.n; it28++) { Val x_124 = J.At(t28.a[it28], 0d);
Val z_125 = J.At(t28.a[it28], 1d);
Val a_126 = J.At(t28.a[it28], 2d);
{ Val p_127 = at_26(x_124, z_125, 0d);
_ = J.Set(p_127, N.y, ref S[284], M_world.groundAt_144(J.Xn(p_127, ref S[281]), J.Zn(p_127, ref S[282]), (J.Gn(self, N.y0, ref S[283]) + 3d)));
Val m_128 = J.M(self, N.lv, ref S[285], (Val)new Three.Mesh(bale_118, bm_119));
_ = J.M(J.M(J.Get(m_128, N.position, ref S[286]), N.copy, ref S[287], p_127), N.setY, ref S[288], (J.Yn(p_127, ref S[289]) + 0.55d));
_ = J.Set(J.Get(m_128, N.rotation, ref S[291]), N.y, ref S[292], a_126);
_ = J.Set(m_128, N.castShadow, ref S[293], true);
{ Arr t30 = (kept120 ??= J.It(J.A((-0.45d), 0.45d))); for (int it30 = 0; it30 < t30.n; it30++) { Val e_129 = t30.a[it30];
{ Val bd_130 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.08d, 1.14d, 1.14d), bands_120);
_ = J.Set(J.Get(bd_130, N.position, ref S[295]), N.x, ref S[296], e_129);
_ = J.M(m_128, N.add, ref S[297], bd_130);
} } }
_ = J.M(M_world.colliders_154, N.push, ref S[298], J.O(L6, J.X(p_127, ref S[299]), J.Z(p_127, ref S[300]), 0.9d, (J.Yn(p_127, ref S[301]) + 1.1d)));
} } }
Val sack_122 = (Val)new Three.SphereGeometry(0.55d, 7d, 5d);
Val sm_123 = L_28(13154456d, default(Val));
{ Arr t32 = J.It(J.A(J.A(J.Get(self, N.f1, ref S[302]), (-6.5d), 5.2d), J.A(J.Get(self, N.f1, ref S[303]), (-7.3d), 4.2d), J.A(J.Get(self, N.f2, ref S[304]), 4.6d, 3.2d), J.A(J.Get(self, N.f2, ref S[305]), 5.2d, 2.1d))); for (int it32 = 0; it32 < t32.n; it32++) { Val q_131 = J.At(t32.a[it32], 0d);
Val dx_132 = J.At(t32.a[it32], 1d);
Val dz_133 = J.At(t32.a[it32], 2d);
{ Val m_134 = J.M(self, N.lv, ref S[306], (Val)new Three.Mesh(sack_122, sm_123));
_ = J.M(J.Get(m_134, N.scale, ref S[307]), N.set, ref S[308], 1d, 1.3d, 0.9d);
_ = J.M(J.M(J.Get(m_134, N.position, ref S[309]), N.copy, ref S[310], q_131), N.add, ref S[311], J.M(v3_17, N.set, ref S[312], dx_132, 0.6d, dz_133));
} } }
}
_ = J.M(self, N.makeChest, ref S[313], J.M(J.M(J.Get(self, N.topC, ref S[314]), N.clone, ref S[315]), N.add, ref S[316], J.M(v3_17, N.set, ref S[317], 0d, 0d, (-1.5d))), 6965806d, 16751168d);
_ = J.M(T_23, N.relink, ref S[318]);
return default(Val);
}
public static Val Granary_21_get_S(Val self) { return J.Get(J.Get(J.Get(self, N.G, ref S[319]), N.state, ref S[320]), N.gran, ref S[321]);
}
public static Val Granary_21_lightKiln(Val self, Val quiet_135) { Val G_136 = J.Get(self, N.G, ref S[322]);
if ((J.T(J.Get(J.Get(self, N.S, ref S[323]), N.kiln, ref S[324])) && !J.T(quiet_135))) { return default(Val);
}
_ = J.Set(J.Get(self, N.S, ref S[326]), N.kiln, ref S[327], 1d);
_ = J.M(J.Get(J.Get(self, N.kilnGlow, ref S[328]), N.scale, ref S[329]), N.setScalar, ref S[330], 5d);
_ = J.Set(J.Get(self, N.mouth, ref S[332]), N.material, ref S[333], (Val)new Three.MeshBasicMaterial(J.O(L5, 16742944d)));
if (J.T(quiet_135)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(0.6d, 0.6d, 300d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.kilnAt, ref S[334]), N.clone, ref S[335]), N.setY, ref S[336], (J.Yn(J.Get(self, N.kilnAt, ref S[337]), ref S[338]) + 2.6d)), J.O(L12, 60d, 16747056d, 6d, 1.2d, 0.6d, 6d));
_ = J.M(J.Get(G_136, N.ui, ref S[339]), N.banner, ref S[340], "the Granary", "The kiln roars", "Its hot air rises to the second floor");
_ = J.M(G_136, N.save, ref S[341]);
return default(Val);
}
public static Val Granary_21_restoreMore(Val self) { if (J.T(J.Get(J.Get(self, N.S, ref S[342]), N.kiln, ref S[343]))) { _ = J.M(self, N.lightKiln, ref S[344], true);
}
return default(Val);
}
public static Val Granary_21_stung(Val self) { return (Val)(((J.Gn(self, N.calmT, ref S[346]) <= 0d) && !J.T(J.Get(J.Get(self, N.S, ref S[347]), N.done, ref S[348]))));
}
public static Val Granary_21_targets(Val self, Val consider_137, Val wantFire_138) { if (!J.T(J.M(self, N.here, ref S[349]))) { return default(Val);
}
Val G_139 = J.Get(self, N.G, ref S[350]);
Val pl_140 = J.Get(G_139, N.player, ref S[351]);
Val kind_141 = (J.T(wantFire_138) ? (Val)("fire") : J.Get(J.Get(G_139, N.spells, ref S[352]), N.kind, ref S[353]));
if ((!J.Eq(kind_141, (Val)("fire")) && !J.Eq(kind_141, (Val)("ember")))) { return default(Val);
}
Val h_142 = J.Get(self, N.fuseHead, ref S[354]);
if ((((J.T(h_142) && J.Eq(J.Get(h_142, N.st, ref S[355]), (Val)(0d))) && (Lib.Hypot((J.Xn(h_142, ref S[362]) - J.Xn(J.Get(pl_140, N.pos, ref S[363]), ref S[364])), (J.Zn(h_142, ref S[365]) - J.Zn(J.Get(pl_140, N.pos, ref S[366]), ref S[367]))) < 10d)) && (Math.Abs((J.Yn(h_142, ref S[371]) - J.Yn(J.Get(pl_140, N.pos, ref S[372]), ref S[373]))) < 2.5d))) { _ = J.C(consider_137, J.M(J.M(v3_17, N.set, ref S[374], J.X(h_142, ref S[375]), (J.Yn(h_142, ref S[376]) + 0.2d), J.Z(h_142, ref S[377])), N.clone, ref S[378]), 0.25d);
}
Val f_143 = J.M(pl_140, N.facing, ref S[379]);
Val best_144 = Val.Null;
double bd_145 = 9d;
{ Arr t36 = J.It(J.Get(self, N.patch, ref S[380])); for (int it36 = 0; it36 < t36.n; it36++) { Val c_146 = t36.a[it36];
{ if ((!J.Eq(J.Get(c_146, N.st, ref S[381]), (Val)(0d)) || (Math.Abs((J.Yn(c_146, ref S[385]) - J.Yn(J.Get(pl_140, N.pos, ref S[386]), ref S[387]))) > 2.5d))) { continue;
}
double dx_147 = (J.Xn(c_146, ref S[388]) - J.Xn(J.Get(pl_140, N.pos, ref S[389]), ref S[390]));
double dz_148 = (J.Zn(c_146, ref S[391]) - J.Zn(J.Get(pl_140, N.pos, ref S[392]), ref S[393]));
double d_149 = Lib.Hypot(dx_147, dz_148);
if ((((d_149 < bd_145) && (d_149 > 0.8d)) && ((((dx_147 * J.Xn(f_143, ref S[396])) + (dz_148 * J.Zn(f_143, ref S[397]))) / d_149) > 0.3d))) { _ = (bd_145 = d_149);
_ = (best_144 = c_146);
}
} } }
if (J.T(best_144)) { _ = J.C(consider_137, J.M(J.M(v3_17, N.set, ref S[398], J.X(best_144, ref S[399]), (J.Yn(best_144, ref S[400]) + 0.2d), J.Z(best_144, ref S[401])), N.clone, ref S[402]), 0.1d);
}
return default(Val);
}
public static Val Granary_21_fireAt(Val self, Val pos_150, Val r_151) { if (!J.T(J.M(self, N.here, ref S[403]))) { return (Val)(false);
}
if (((!J.T(J.Get(J.Get(self, N.S, ref S[404]), N.kiln, ref S[405])) && (Lib.Hypot((J.Xn(pos_150, ref S[412]) - J.Xn(J.Get(self, N.kilnAt, ref S[413]), ref S[414])), (J.Zn(pos_150, ref S[415]) - J.Zn(J.Get(self, N.kilnAt, ref S[416]), ref S[417]))) < 2.2d)) && (Math.Abs(((J.Yn(pos_150, ref S[421]) - J.Yn(J.Get(self, N.kilnAt, ref S[422]), ref S[423])) - 1d)) < 2d))) { _ = J.M(J.Get(self, N.G, ref S[424]), N.hintOnce, ref S[425], "gran-shut", "The kiln's door is shut fast. Only the fuse reaches its fire.", 6d);
return (Val)(true);
}
if ((J.N(J.M(J.Get(self, N.hiveAt, ref S[428]), N.distanceTo, ref S[429], pos_150)) < J.N(J.Add((Val)(1.6d), r_151)))) { _ = J.Set(self, N.calmT, ref S[430], 0d);
_ = J.Set(self, N.stingT, ref S[431], 0d);
_ = J.M(J.Get(self, N.G, ref S[432]), N.hintOnce, ref S[433], "gran-hive", "Fire only angers the hornets. Smoke drowses them: a fire upwind of the nest.", 7d);
return (Val)(true);
}
return (Val)(false);
}
public static Val Granary_21_update(Val self, Val dt_152) { Val G_153 = J.Get(self, N.G, ref S[434]);
Val pl_154 = J.Get(G_153, N.player, ref S[435]);
if ((((J.T(J.Get(G_153, N.kite, ref S[436])) && J.T(J.Get(pl_154, N.gliding, ref S[437]))) && !J.T(J.Get(pl_154, N.grounded, ref S[438]))) && !J.T((J.NN(out Val t37, J.Get(G_153, N.ray, ref S[439])) ? J.Get(t37, N.riding, ref S[440]) : default(Val))))) { { Arr t38 = J.It(J.Get(G_153, N.allLamps, ref S[441])); for (int it38 = 0; it38 < t38.n; it38++) { Val b_155 = t38.a[it38];
{ if ((((!J.T(J.Get(b_155, N.lit, ref S[442])) || !J.T(J.Get(b_155, N.pos, ref S[443]))) || (Math.Abs((J.Xn(J.Get(b_155, N.pos, ref S[448]), ref S[449]) - J.Xn(J.Get(pl_154, N.pos, ref S[450]), ref S[451]))) > 2.8d)) || (Math.Abs((J.Zn(J.Get(b_155, N.pos, ref S[456]), ref S[457]) - J.Zn(J.Get(pl_154, N.pos, ref S[458]), ref S[459]))) > 2.8d))) { continue;
}
if ((((Lib.Hypot((J.Xn(J.Get(b_155, N.pos, ref S[468]), ref S[469]) - J.Xn(J.Get(pl_154, N.pos, ref S[470]), ref S[471])), (J.Zn(J.Get(b_155, N.pos, ref S[472]), ref S[473]) - J.Zn(J.Get(pl_154, N.pos, ref S[474]), ref S[475]))) < 2.8d) && (J.Yn(J.Get(pl_154, N.pos, ref S[480]), ref S[481]) > (J.Yn(J.Get(b_155, N.pos, ref S[482]), ref S[483]) + 0.5d))) && (J.Yn(J.Get(pl_154, N.pos, ref S[488]), ref S[489]) < (J.Yn(J.Get(b_155, N.pos, ref S[490]), ref S[491]) + 14d)))) { _ = J.Set(pl_154, N.lift, ref S[493], Lib.Max(J.N(J.Get(pl_154, N.lift, ref S[492])), 11d));
_ = J.M(G_153, N.hintOnce, ref S[494], "kite", "The Kiln Kite catches the lamp's hot air.", 5d);
break;
}
} } }
}
_ = M_dungeon.Dungeon_16_update(self, dt_152);
return default(Val);
}
public static Val Granary_21_tick(Val self, Val dt_156) { Val p_159 = default(Val);
Val G_157 = J.Get(self, N.G, ref S[495]);
Val pl_158 = J.Get(G_157, N.player, ref S[496]);
p_159 = J.Get(pl_158, N.pos, ref S[497]);
Val S_160 = J.Get(self, N.S, ref S[498]);
Val T_161 = J.Get(self, N.T, ref S[499]);
bool near_162(Val q_168, double r_169, double dy_170) => ((Lib.Hypot((J.Xn(p_159, ref S[504]) - J.Xn(q_168, ref S[505])), (J.Zn(p_159, ref S[506]) - J.Zn(q_168, ref S[507]))) < r_169) && (Math.Abs((J.Yn(p_159, ref S[510]) - J.Yn(q_168, ref S[511]))) < dy_170));
if ((near_162(J.Get(self, N.f1, ref S[512]), 13d, 20d) && (J.Yn(p_159, ref S[516]) < (J.Yn(J.Get(self, N.f1, ref S[517]), ref S[518]) - 3d)))) { _ = J.M(G_157, N.hintOnce, ref S[519], "gran-field", "The first floor is high: a little fire will not lift you there. Turn the wind toward the Granary and light the field far upwind, then wait at the floor's edge for the blaze.", 10d);
}
if (near_162(J.Get(self, N.f1, ref S[520]), 9d, 3d)) { _ = J.M(G_157, N.hintOnce, ref S[521], "gran-fuse", "A fuse runs round this floor to the kiln. It burns slowly, and only with the wind. Light its end by the bundle, then turn the wind at each bend as the fire comes to it.", 11d);
}
if (near_162(J.Get(self, N.f2, ref S[522]), 8d, 3d)) { _ = J.M(G_157, N.hintOnce, ref S[523], "gran-nest", "Hornets guard the way to the top, and fire only angers them. Smoke drowses them: turn the wind toward the nest, then burn the straw.", 10d);
}
if (((J.Gn(self, N.kilnT, ref S[525]) > 0d) && (J.Set(self, N.kilnT, ref S[529], (J.Gn(self, N.kilnT, ref S[528]) - J.N(dt_156))) <= 0d))) { _ = J.M(self, N.lightKiln, ref S[530]);
}
if (J.T(J.Get(self, N.headGlow, ref S[531]))) { _ = J.M(J.Get(J.Get(self, N.headGlow, ref S[532]), N.scale, ref S[533]), N.setScalar, ref S[534], ((J.Eq(J.Get(J.Get(self, N.fuseHead, ref S[535]), N.st, ref S[536]), (Val)(0d)) && !J.T(J.Get(S_160, N.kiln, ref S[537]))) ? (1.2d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[538])) * 4d)) * 0.3d)) : 0.01d));
}
if (J.T(J.Get(S_160, N.kiln, ref S[539]))) { _ = J.M(J.Get(J.Get(self, N.kilnGlow, ref S[540]), N.scale, ref S[541]), N.setScalar, ref S[542], (4.5d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[543])) * 9d)) * 0.6d)));
if ((Lib.Random() < (J.N(dt_156) * 20d))) { _ = M_fx.spawn_19(J.M(v3_17, N.set, ref S[544], (J.Xn(J.Get(self, N.kilnAt, ref S[545]), ref S[546]) + ((Lib.Random() - 0.5d) * 1.6d)), (J.Yn(J.Get(self, N.kilnAt, ref S[547]), ref S[548]) + 2.6d), (J.Zn(J.Get(self, N.kilnAt, ref S[549]), ref S[550]) + ((Lib.Random() - 0.5d) * 1.6d))), J.O(L13, 0d, (7d + (Lib.Random() * 4d)), 0d), J.O(L14, ((Lib.Random() < 0.5d) ? 16752704d : 16738848d), 1.6d, 0.45d));
}
}
if (J.T(J.M(T_161, N.smokes, ref S[551], J.Get(self, N.hiveAt, ref S[552]), 9.5d))) { if ((J.Gn(self, N.calmT, ref S[554]) <= 0d)) { _ = M_audio.sfx_20((Val)("chime"), 0.5d);
_ = J.M(J.Get(G_157, N.ui, ref S[555]), N.hint, ref S[556], "The smoke drifts over the nest. The hornets drowse.", 3d);
}
_ = J.Set(self, N.calmT, ref S[557], CALM_T_14);
} else { _ = J.Set(self, N.calmT, ref S[559], (J.Gn(self, N.calmT, ref S[558]) - J.N(dt_156)));
}
Val onTop_163 = (J.T(out Val t39, (J.T(out Val t40, J.Get(pl_158, N.grounded, ref S[560])) ? (Val)((Lib.Hypot((J.Xn(p_159, ref S[567]) - J.Xn(J.Get(self, N.topC, ref S[568]), ref S[569])), (J.Zn(p_159, ref S[570]) - J.Zn(J.Get(self, N.topC, ref S[571]), ref S[572]))) < 5.2d)) : t40)) ? (Val)((Math.Abs((J.Yn(p_159, ref S[576]) - J.Yn(J.Get(self, N.topC, ref S[577]), ref S[578]))) < 0.8d)) : t39);
_ = J.Set(self, N.stingT, ref S[580], (J.Gn(self, N.stingT, ref S[579]) - J.N(dt_156)));
bool zone_164 = (((Lib.Hypot((J.Xn(p_159, ref S[587]) - J.Xn(J.Get(self, N.hiveAt, ref S[588]), ref S[589])), (J.Zn(p_159, ref S[590]) - J.Zn(J.Get(self, N.hiveAt, ref S[591]), ref S[592]))) < STING_R_15) && (J.Yn(p_159, ref S[595]) > ((J.Gn(self, N.y0, ref S[596]) + F2_12) + 0.5d))) && (J.Yn(p_159, ref S[599]) < ((J.Gn(self, N.y0, ref S[600]) + TOP_13) + 10d)));
if (((((J.T(J.M(self, N.stung, ref S[601])) && zone_164) && !J.T(onTop_163)) && (J.Gn(self, N.stingT, ref S[603]) <= 0d)) && !J.T(J.Get(G_157, N.cut, ref S[604])))) { _ = J.Set(self, N.stingT, ref S[605], 1d);
_ = J.Set(self, N.stings, ref S[607], ((J.T(out double t41, J.Gn(self, N.stings, ref S[606])) ? t41 : 0d) + 1d));
if (J.NN(out Val t42, J.Get(pl_158, N.hurt, ref S[608]))) { _ = J.CS(t42, pl_158, J.M(J.Get(self, N.hiveAt, ref S[609]), N.clone, ref S[610]), G_157); }
_ = J.M(J.M(v3_17, N.set, ref S[611], (J.Xn(p_159, ref S[612]) - J.Xn(J.Get(self, N.hiveAt, ref S[613]), ref S[614])), 0d, (J.Zn(p_159, ref S[615]) - J.Zn(J.Get(self, N.hiveAt, ref S[616]), ref S[617]))), N.normalize, ref S[618]);
_ = J.Set(J.Get(pl_158, N.vel, ref S[621]), N.x, ref S[622], (J.Xn(v3_17, ref S[620]) * 10d));
_ = J.Set(J.Get(pl_158, N.vel, ref S[625]), N.z, ref S[626], (J.Zn(v3_17, ref S[624]) * 10d));
_ = J.Set(J.Get(pl_158, N.vel, ref S[630]), N.y, ref S[631], Lib.Min(J.Yn(J.Get(pl_158, N.vel, ref S[628]), ref S[629]), (-4d)));
_ = J.Set(pl_158, N.gliding, ref S[632], false);
_ = J.M(G_157, N.hintOnce, ref S[633], "gran-sting", "The hornets drive you off. Drowse them with smoke first: a fire upwind of the nest.", 8d);
}
Val awake_165 = J.M(self, N.stung, ref S[634]);
Val h_166 = J.Get(self, N.hiveAt, ref S[635]);
Val tgt_167 = ((J.T(awake_165) && zone_164) ? p_159 : Val.Null);
{ double i_171 = 0d;
for (; (i_171 < HORNETS_16); i_171++) { { Val b_172 = J.At(J.Get(self, N.bees, ref S[636]), i_171);
_ = J.Set(b_172, N.a, ref S[639], J.Add(J.Get(b_172, N.a, ref S[637]), (Val)(((J.N(dt_156) * J.N(J.Get(b_172, N.sp, ref S[638]))) * (J.T(awake_165) ? 2.2d : 0.5d)))));
double r_173 = (J.T(awake_165) ? J.Gn(b_172, N.r, ref S[640]) : 1.25d);
Val want_174 = J.M(v3_17, N.set, ref S[641], (J.Xn(h_166, ref S[642]) + (Lib.Cos(J.N(J.Get(b_172, N.a, ref S[643]))) * r_173)), J.Add(J.Y(h_166, ref S[644]), (J.T(awake_165) ? J.Add(J.Get(b_172, N.h, ref S[645]), (Val)((Lib.Sin((J.N(J.Get(b_172, N.a, ref S[646])) * 1.7d)) * 0.6d))) : (Val)(((-0.6d) + ((i_171 % 5d) * 0.35d))))), (J.Zn(h_166, ref S[647]) + (Lib.Sin(J.N(J.Get(b_172, N.a, ref S[648]))) * r_173)));
if ((J.T(tgt_167) && ((i_171 % 3d) == 0d))) { _ = J.M(want_174, N.lerp, ref S[649], tgt_167, 0.6d);
}
_ = J.M(J.Get(b_172, N.p, ref S[650]), N.lerp, ref S[651], want_174, Lib.Min(1d, (J.N(dt_156) * (J.T(awake_165) ? 6d : 2d))));
_ = J.M(q4_19, N.setFromAxisAngle, ref S[652], J.M(s3_20, N.set, ref S[653], 0d, 1d, 0d), (-J.N(J.Get(b_172, N.a, ref S[654]))));
_ = J.M(s3_20, N.set, ref S[655], 1d, 1d, 1d);
_ = J.M(m4_18, N.compose, ref S[656], J.Get(b_172, N.p, ref S[657]), q4_19, s3_20);
_ = J.M(J.Get(self, N.swarm, ref S[658]), N.setMatrixAt, ref S[659], i_171, m4_18);
} } }
_ = J.Set(J.Get(J.Get(self, N.swarm, ref S[662]), N.instanceMatrix, ref S[663]), N.needsUpdate, ref S[664], true);
if (((J.T(awake_165) && near_162(h_166, 9d, 8d)) && (J.Set(self, N.buzzT, ref S[668], (J.Gn(self, N.buzzT, ref S[667]) - J.N(dt_156))) <= 0d))) { _ = J.Set(self, N.buzzT, ref S[669], 1.4d);
_ = M_audio.sfx_20((Val)("pop"), 0.2d);
}
return default(Val);
}
}
}
