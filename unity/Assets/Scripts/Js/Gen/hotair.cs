// Written by unity/tools/translate from src/hotair.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_hotair {
static readonly Site[] S = new Site[855];
static readonly Lit L0 = new Lit(N.s, N.m, N.l);
static readonly Lit L1 = new Lit(N.r, N.h, N.lift, N.v, N.burn);
static readonly Lit L2 = new Lit(N.x, N.z, N.size, N.rise);
static readonly Lit L3 = new Lit(N.x, N.z, N.size, N.rise, N.thorns);
static readonly Lit L4 = new Lit(N.x, N.z, N.y, N.rise);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.h);
static readonly Lit L6 = new Lit(N.a, N.y);
static readonly Lit L7 = new Lit(N.color, N.emissive);
static readonly Lit L8 = new Lit(N.color);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L10 = new Lit(N.pos, N.top, N.r, N.h, N.lift, N.v, N.burn, N.rise, N.ground, N.flame, N.halo, N.col, N.t, N.on, N.stamp, N.lv);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L12 = new Lit(N.x, N.y, N.z);
static readonly Lit L13 = new Lit(N.color, N.life, N.size);
static readonly Lit L14 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L15 = new Lit(N.n, N.color, N.speed, N.life, N.size);
public static Val v_15;
public static Val SIZE_16;
public static Val STACKS_17;
public static Val BASKETS_18;
public static Val FOES_19;
public static double WAVE_20;
public static Val TOWER_21;
public static Val LEDGES_22;
public static readonly Cls HotAir_23 = new Cls("HotAir");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_15 = default(Val); SIZE_16 = default(Val); STACKS_17 = default(Val); BASKETS_18 = default(Val); FOES_19 = default(Val); WAVE_20 = default(double); TOWER_21 = default(Val); LEDGES_22 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_levels.Init();
M_entities.Init();
M_road.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_15 = (Val)new Three.Vector3();
SIZE_16 = J.O(L0, J.O(L1, 1.4d, 1.7d, 3d, 13d, 14d), J.O(L1, 2d, 2.6d, 3.7d, 15d, 18d), J.O(L1, 2.7d, 3.8d, 4.6d, 18d, 24d));
STACKS_17 = J.A(J.O(L2, 0d, 58d, "s", 11d), J.O(L2, 0d, 24d, "m", 18d), J.O(L2, 30d, (-8d), "l", 28d), J.O(L2, (-38d), (-8d), "m", 18d), J.O(L2, 0d, (-32d), "s", 15d), J.O(L3, 35.2d, (-48d), "m", 27d, true));
BASKETS_18 = J.A(J.O(L4, (-8d), (-16d), 9d, 22d), J.O(L4, 19d, (-25d), 19d, 30d));
FOES_19 = J.A(J.A((-7d), 40d), J.A((-4d), 37d), J.A((-8d), 17d), J.A(22d, 2d), J.A(25d, 4d), J.A(23d, (-2d)), J.A((-9d), (-34d)), J.A((-5d), (-32d)));
WAVE_20 = 96d;
TOWER_21 = J.O(L5, 8d, (-44d), 5d, 45d);
LEDGES_22 = J.A(J.O(L6, 2.2d, 12d), J.O(L6, 4d, 23d), J.O(L6, 5.8d, 34d));
HotAir_23.Setup(default(Val));
HotAir_23.ctor = (Fn)J.F1(HotAir_23_ctor).o;
HotAir_23.Method(N.settle, J.F0(HotAir_23_settle));
HotAir_23.Getter(N.busy, J.F0(HotAir_23_get_busy));
HotAir_23.Getter(N.taken, J.F0(HotAir_23_get_taken));
HotAir_23.Method(N.add, J.F1(HotAir_23_add));
HotAir_23.Method(N.stack, J.F5(HotAir_23_stack));
HotAir_23.Method(N.ignite, J.F2(HotAir_23_ignite));
HotAir_23.Method(N.@out, J.F2(HotAir_23_out));
HotAir_23.Method(N.fireAt, J.F2(HotAir_23_fireAt));
HotAir_23.Method(N.waterAt, J.F0(HotAir_23_waterAt));
HotAir_23.Method(N.solidHit, J.F0(HotAir_23_solidHit));
HotAir_23.Method(N.interact, J.F0(HotAir_23_interact));
HotAir_23.Method(N.gust, J.F0(HotAir_23_gust));
HotAir_23.Method(N.targets, J.F2(HotAir_23_targets));
HotAir_23.Method(N.update, J.F1(HotAir_23_update));
HotAir_23.Method(N.foesUpdate, J.F1(HotAir_23_foesUpdate));
HotAir_23.Method(N.finish, J.F1(HotAir_23_finish));
return default(Val);
}
public static Val HotAir_23_ctor(Val self, Val G_24) { Val c_26 = default(Val);
Val at_27 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_24);
_ = J.Set(self, N.t, ref S[1], 0d);
_ = J.Set(self, N.stage, ref S[2], 0d);
_ = J.Set(self, N.stacks, ref S[3], J.A());
_ = J.Set(self, N.lit, ref S[4], 0d);
Val s_25 = J.Get(G_24, N.scene, ref S[5]);
c_26 = M_world.P_148((Val)("main"), 0d, 0d, 0d);
at_27 = J.F3((_2, x_30, z_31, p2_2) => { Val up_32 = J.Def(p2_2) ? p2_2 : (Val)(0d);
double y_33 = M_world.groundAt_145(J.N(J.Add(J.X(c_26, ref S[6]), x_30)), J.N(J.Add(J.Z(c_26, ref S[7]), z_31)), 60d);
return (Val)new Three.Vector3(J.Add(J.X(c_26, ref S[8]), x_30), J.Add((Val)(y_33), up_32), J.Add(J.Z(c_26, ref S[9]), z_31));
});
_ = J.Set(self, N.straw, ref S[10], (Val)new Three.MeshLambertMaterial(J.O(L7, 14726216d, 4862472d)));
_ = J.Set(self, N.stone, ref S[11], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 10129560d))));
_ = J.Set(self, N.wood, ref S[12], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 7228466d))));
_ = J.Set(self, N.foes, ref S[17], J.M(J.Get(G_24, N.gloomlings, ref S[13]), N.filter, ref S[14], J.F1((_3, g_34) => (Val)((J.Eq(J.Get(g_34, N.isle, ref S[15]), (Val)("main")) && !J.T(J.Get(g_34, N.chief, ref S[16])))))));
_ = J.M(J.Get(self, N.foes, ref S[18]), N.forEach, ref S[19], J.F2((_4, g_35, i_36) => { if (J.T(J.GetK(FOES_19, i_36))) { _ = J.M(J.Get(g_35, N.pos, ref S[20]), N.copy, ref S[21], J.CSN(at_27, default(Val), J.A0().AddAll(J.GetK(FOES_19, i_36))));
_ = J.M(J.Get(g_35, N.home, ref S[22]), N.copy, ref S[23], J.Get(g_35, N.pos, ref S[24]));
}
return default(Val);
}));
{ Arr t2 = J.It(STACKS_17); for (int it2 = 0; it2 < t2.n; it2++) { Val o_37 = t2.a[it2];
{ _ = J.Set(J.M(self, N.stack, ref S[31], J.C(at_27, J.X(o_37, ref S[32]), J.Z(o_37, ref S[33])), J.Get(o_37, N.size, ref S[34]), J.Get(o_37, N.rise, ref S[35]), true), N.thorns, ref S[36], !!J.T(J.Get(o_37, N.thorns, ref S[30])));
} } }
_ = J.M(self, N.stack, ref S[37], M_world.P_148((Val)("perch"), 0d, 0d, 0d), "m", 28d, true);
{ Val q_38 = J.C(at_27, 13d, 47d);
double h_39 = 7.5d;
Val m_40 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(4d, 4.6d, (h_39 + 2d), 12d), J.Get(self, N.stone, ref S[38]));
_ = J.M(J.Get(m_40, N.position, ref S[39]), N.set, ref S[40], J.X(q_38, ref S[41]), ((J.Yn(q_38, ref S[42]) + (h_39 / 2d)) - 1d), J.Z(q_38, ref S[43]));
_ = J.Set(J.Get(m_40, N.userData, ref S[45]), N.look, ref S[46], "crag");
_ = J.M(self, N.add, ref S[47], m_40);
_ = J.M(J.Get(G_24, N.platforms, ref S[48]), N.push, ref S[49], J.O(L9, J.X(q_38, ref S[50]), J.Z(q_38, ref S[51]), 4d, (J.Yn(q_38, ref S[52]) + h_39), (J.Yn(q_38, ref S[53]) - 2d), true));
{ double i_41 = 0d;
for (; (i_41 < 6d); i_41++) { { Val k_42 = J.M(J.Get(G_24, N.motes, ref S[54]), N.add, ref S[55], J.M(v_15, N.set, ref S[56], (J.Xn(q_38, ref S[57]) + (Lib.Cos(i_41) * 2.2d)), ((J.Yn(q_38, ref S[58]) + h_39) + 1.1d), (J.Zn(q_38, ref S[59]) + (Lib.Sin(i_41) * 2.2d))));
if (J.T(J.GetK(J.Get(J.Get(G_24, N.state, ref S[60]), N.motesTaken, ref S[61]), k_42))) { _ = J.M(J.Get(G_24, N.motes, ref S[62]), N.kill, ref S[63], k_42);
}
} } }
}
{ Arr t5 = J.It(BASKETS_18); for (int it5 = 0; it5 < t5.n; it5++) { Val o_43 = t5.a[it5];
{ Val q_44 = J.C(at_27, J.X(o_43, ref S[64]), J.Z(o_43, ref S[65]));
double h_45 = J.Yn(o_43, ref S[66]);
Val pole_46 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.38d, h_45, 7d), J.Get(self, N.wood, ref S[67]));
_ = J.M(J.Get(pole_46, N.position, ref S[68]), N.set, ref S[69], J.X(q_44, ref S[70]), (J.Yn(q_44, ref S[71]) + (h_45 / 2d)), J.Z(q_44, ref S[72]));
_ = J.M(self, N.add, ref S[73], pole_46);
Val pan_47 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.7d, 1.1d, 0.8d, 12d), J.Get(self, N.wood, ref S[74]));
_ = J.M(J.Get(pan_47, N.position, ref S[75]), N.set, ref S[76], J.X(q_44, ref S[77]), ((J.Yn(q_44, ref S[78]) + h_45) - 0.3d), J.Z(q_44, ref S[79]));
_ = J.M(self, N.add, ref S[80], pan_47);
_ = J.M(self, N.stack, ref S[81], (Val)new Three.Vector3(J.X(q_44, ref S[82]), (J.Yn(q_44, ref S[83]) + h_45), J.Z(q_44, ref S[84])), "s", J.Get(o_43, N.rise, ref S[85]), false);
} } }
Val T_28 = J.Set(self, N.T, ref S[88], J.C(at_27, J.X(TOWER_21, ref S[86]), J.Z(TOWER_21, ref S[87])));
Val top_29 = J.Set(self, N.top, ref S[91], J.Add(J.Y(T_28, ref S[89]), J.Get(TOWER_21, N.h, ref S[90])));
{ Val m_48 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(J.Get(TOWER_21, N.r, ref S[92]), (J.Gn(TOWER_21, N.r, ref S[93]) + 0.8d), J.Add(J.Get(TOWER_21, N.h, ref S[94]), (Val)(3d)), 20d), J.Get(self, N.stone, ref S[95]));
_ = J.M(J.Get(m_48, N.position, ref S[96]), N.set, ref S[97], J.X(T_28, ref S[98]), ((J.Yn(T_28, ref S[99]) + (J.N(J.Get(TOWER_21, N.h, ref S[100])) / 2d)) - 1.5d), J.Z(T_28, ref S[101]));
_ = J.Set(J.Get(m_48, N.userData, ref S[103]), N.look, ref S[104], "brick");
_ = J.M(self, N.add, ref S[105], m_48);
_ = J.M(J.Get(G_24, N.platforms, ref S[106]), N.push, ref S[107], J.O(L9, J.X(T_28, ref S[108]), J.Z(T_28, ref S[109]), (J.Gn(TOWER_21, N.r, ref S[110]) + 0.2d), top_29, (J.Yn(T_28, ref S[111]) - 3d), true));
}
{ Arr t7 = J.It(LEDGES_22); for (int it7 = 0; it7 < t7.n; it7++) { Val l_49 = t7.a[it7];
{ double x_50 = (J.Xn(T_28, ref S[112]) + (Lib.Cos(J.N(J.Get(l_49, N.a, ref S[113]))) * 7.8d));
double z_51 = (J.Zn(T_28, ref S[114]) + (Lib.Sin(J.N(J.Get(l_49, N.a, ref S[115]))) * 7.8d));
double y_52 = (J.Yn(T_28, ref S[116]) + J.Yn(l_49, ref S[117]));
Val m_53 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3.6d, 2.6d, 1.1d, 14d), J.Get(self, N.stone, ref S[118]));
_ = J.M(J.Get(m_53, N.position, ref S[119]), N.set, ref S[120], x_50, (y_52 - 0.55d), z_51);
_ = J.M(self, N.add, ref S[121], m_53);
_ = J.M(J.Get(G_24, N.platforms, ref S[122]), N.push, ref S[123], J.O(L9, x_50, z_51, 3.6d, y_52, (y_52 - 0.4d), true));
_ = J.M(self, N.stack, ref S[124], (Val)new Three.Vector3((x_50 + (Lib.Cos(J.N(J.Get(l_49, N.a, ref S[125]))) * 1.4d)), y_52, (z_51 + (Lib.Sin(J.N(J.Get(l_49, N.a, ref S[126]))) * 1.4d))), "s", 15d, false, 0.75d);
} } }
_ = J.Set(self, N.flame, ref S[129], J.New((Val)M_entities.Brazier_59, 90d, (Val)new Three.Vector3(J.X(T_28, ref S[127]), top_29, J.Z(T_28, ref S[128])), s_25));
_ = J.M(J.Get(self, N.flame, ref S[130]), N.light, ref S[131], G_24, true);
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[134]), N.beacon, ref S[135]), N.visible, ref S[136], false);
_ = J.M(J.Get(G_24, N.allLamps, ref S[137]), N.push, ref S[138], J.Get(self, N.flame, ref S[139]));
_ = J.Set(self, N.beam, ref S[140], M_fx.lightBeam_29((Val)(16756816d), 60d, 2.2d));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[141]), N.position, ref S[142]), N.set, ref S[143], J.X(T_28, ref S[144]), top_29, J.Z(T_28, ref S[145]));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.beam, ref S[150]), N.material, ref S[151]), N.uniforms, ref S[152]), N.uA, ref S[153]), N.value, ref S[154], 2d);
_ = J.M(s_25, N.add, ref S[155], J.Get(self, N.beam, ref S[156]));
_ = J.Set(self, N.carry, ref S[157], M_fx.glowSprite_24((Val)(16760928d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.carry, ref S[160]), N.userData, ref S[161]), N.global, ref S[162], true);
_ = J.Set(J.Get(self, N.carry, ref S[164]), N.visible, ref S[165], false);
_ = J.M(s_25, N.add, ref S[166], J.Get(self, N.carry, ref S[167]));
_ = J.Set(self, N.rock, ref S[168], M_road.chunk_26(0.42d, 5d));
_ = J.M(J.Get(J.Get(self, N.rock, ref S[169]), N.position, ref S[170]), N.set, ref S[171], J.X(T_28, ref S[172]), J.Add(top_29, (Val)(1.75d)), J.Z(T_28, ref S[173]));
_ = J.Set(J.Get(self, N.rock, ref S[177]), N.visible, ref S[178], !J.T(J.Get(J.Get(G_24, N.state, ref S[175]), N.heart, ref S[176])));
_ = J.M(s_25, N.add, ref S[179], J.Get(self, N.rock, ref S[180]));
if (J.T(J.Get(J.Get(G_24, N.state, ref S[181]), N.heart, ref S[182]))) { _ = J.M(self, N.settle, ref S[183]);
}
return default(Val);
}
public static Val HotAir_23_settle(Val self) { _ = J.Set(self, N.stage, ref S[184], 3d);
_ = J.Set(self, N.w, ref S[185], 1d);
_ = J.Set(J.Get(self, N.beam, ref S[187]), N.visible, ref S[188], false);
{ Arr t14 = J.It(J.Get(self, N.stacks, ref S[189])); for (int it14 = 0; it14 < t14.n; it14++) { Val q_54 = t14.a[it14];
{ if (J.Eq(J.Get(q_54, N.lv, ref S[190]), (Val)("main"))) { _ = J.Set(q_54, N.ever, ref S[191], true);
_ = J.Set(q_54, N.on, ref S[192], true);
_ = J.Set(q_54, N.t, ref S[194], J.Get(q_54, N.burn, ref S[193]));
}
} } }
return default(Val);
}
public static Val HotAir_23_get_busy(Val self) { return (Val)((J.Eq(J.Get(self, N.stage, ref S[195]), (Val)(2d)) || ((J.N(J.Get(self, N.t, ref S[198])) - J.N((J.NN(out Val t17, J.Get(self, N.landT, ref S[199])) ? t17 : (Val)((-99d))))) < 6d)));
}
public static Val HotAir_23_get_taken(Val self) { return (Val)(((J.N(J.Get(self, N.stage, ref S[201])) > 0d) || !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[202]), N.state, ref S[203]), N.heart, ref S[204]))));
}
public static Val HotAir_23_add(Val self, Val m_55) { _ = J.Set(m_55, N.castShadow, ref S[206], J.Set(m_55, N.receiveShadow, ref S[205], true));
_ = J.M(J.Get(J.Get(self, N.G, ref S[207]), N.scene, ref S[208]), N.add, ref S[209], m_55);
return m_55;
}
public static Val HotAir_23_stack(Val self, Val pos_56, Val size_57, Val rise_58, Val ground_59, Val p9_4) { Val k_60 = J.Def(p9_4) ? p9_4 : (Val)(1d);
Val S_61 = J.GetK(SIZE_16, size_57);
double r_62 = (J.Gn(S_61, N.r, ref S[210]) * J.N(k_60));
double h_63 = (J.N(J.Get(S_61, N.h, ref S[211])) * J.N(k_60));
Val g_64 = (Val)new Three.Group();
_ = J.M(J.Get(g_64, N.position, ref S[212]), N.copy, ref S[213], pos_56);
Val body_65 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_62 * 0.86d), r_62, (h_63 * 0.62d), 14d), J.Get(self, N.straw, ref S[214]));
_ = J.Set(J.Get(body_65, N.position, ref S[216]), N.y, ref S[217], (h_63 * 0.31d));
Val cap_66 = (Val)new Three.Mesh((Val)new Three.ConeGeometry((r_62 * 0.94d), (h_63 * 0.42d), 14d), J.Get(self, N.straw, ref S[218]));
_ = J.Set(J.Get(cap_66, N.position, ref S[220]), N.y, ref S[221], (h_63 * 0.82d));
{ Arr t21 = J.It(J.A(body_65, cap_66)); for (int it21 = 0; it21 < t21.n; it21++) { Val m_73 = t21.a[it21];
{ _ = J.Set(J.Get(m_73, N.userData, ref S[223]), N.look, ref S[224], "straw");
_ = J.Set(m_73, N.castShadow, ref S[226], J.Set(m_73, N.receiveShadow, ref S[225], true));
_ = J.M(g_64, N.add, ref S[227], m_73);
} } }
Val band_67 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((r_62 * 0.96d), 0.07d, 5d, 20d), J.Get(self, N.wood, ref S[228]));
_ = J.Set(J.Get(band_67, N.rotation, ref S[230]), N.x, ref S[231], (Math.PI / 2d));
_ = J.Set(J.Get(band_67, N.position, ref S[233]), N.y, ref S[234], (h_63 * 0.32d));
_ = J.M(g_64, N.add, ref S[235], band_67);
Val flame_68 = M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d);
_ = J.Set(J.Get(flame_68, N.position, ref S[237]), N.y, ref S[238], h_63);
_ = J.M(g_64, N.add, ref S[239], flame_68);
Val halo_69 = M_fx.glowSprite_24((Val)(16742944d), 0.01d, 0.6d);
_ = J.Set(J.Get(halo_69, N.position, ref S[241]), N.y, ref S[242], (h_63 * 0.8d));
_ = J.M(g_64, N.add, ref S[243], halo_69);
Val col_70 = M_fx.lightBeam_29((Val)(16751168d), rise_58, (J.N(J.Get(S_61, N.lift, ref S[244])) * 0.95d));
_ = J.Set(col_70, N.visible, ref S[245], false);
_ = J.M(g_64, N.add, ref S[246], col_70);
_ = J.M(J.Get(J.Get(self, N.G, ref S[247]), N.scene, ref S[248]), N.add, ref S[249], g_64);
Val pf_71 = J.O(L9, J.X(pos_56, ref S[250]), J.Z(pos_56, ref S[251]), (r_62 * 0.95d), (J.Yn(pos_56, ref S[252]) + (h_63 * 0.85d)), (J.Yn(pos_56, ref S[253]) - 0.5d), true);
if (J.T(ground_59)) { _ = J.Set(pf_71, N.@base, ref S[255], J.Y(pos_56, ref S[254]));
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[256]), N.platforms, ref S[257]), N.push, ref S[258], pf_71);
Val q_72 = J.O(L10, J.M(pos_56, N.clone, ref S[259]), J.M(J.M(pos_56, N.clone, ref S[260]), N.setY, ref S[261], (J.Yn(pos_56, ref S[262]) + (h_63 * 0.6d))), r_62, h_63, J.Get(S_61, N.lift, ref S[263]), J.Get(S_61, N.v, ref S[264]), J.Get(S_61, N.burn, ref S[265]), rise_58, ground_59, flame_68, halo_69, col_70, 0d, false, 0d, "main");
_ = J.M(J.Get(self, N.stacks, ref S[266]), N.push, ref S[267], q_72);
return q_72;
}
public static Val HotAir_23_ignite(Val self, Val q_74, Val how_75) { Val was_76 = J.Get(q_74, N.on, ref S[268]);
_ = J.Set(q_74, N.on, ref S[269], true);
_ = J.Set(q_74, N.t, ref S[271], J.Get(q_74, N.burn, ref S[270]));
_ = J.Set(q_74, N.stamp, ref S[272], 0d);
if (J.T(was_76)) { return default(Val);
}
_ = (J.N(J.Set(self, N.lit, ref S[274], J.N(J.Get(self, N.lit, ref S[273])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), 0.5d);
_ = M_input.rumble_8(0.4d, 0.5d, 160d);
if (J.Eq(how_75, (Val)("foe"))) { _ = J.M(J.Get(self, N.G, ref S[275]), N.shake, ref S[276], 0.3d);
}
_ = M_fx.burst_22(J.Get(q_74, N.top, ref S[277]), J.O(L11, (30d + (J.Gn(q_74, N.r, ref S[278]) * 14d)), 16752704d, (6d + (J.Gn(q_74, N.r, ref S[279]) * 2d)), 0.9d, 0.6d, 6d));
return default(Val);
}
public static Val HotAir_23_out(Val self, Val q_77, Val stamped_78) { _ = J.Set(q_77, N.on, ref S[280], false);
_ = J.Set(q_77, N.stamp, ref S[281], 0d);
if (J.T(J.Get(q_77, N.foe, ref S[282]))) { _ = J.Set(J.Get(q_77, N.foe, ref S[284]), N.errand, ref S[285], Val.Null);
_ = J.Set(q_77, N.foe, ref S[286], Val.Null);
}
_ = M_audio.sfx_20((Val)("thud"), (J.T(stamped_78) ? 1d : 0.3d));
_ = M_fx.burst_22(J.Get(q_77, N.top, ref S[287]), J.O(L11, (J.T(stamped_78) ? 30d : 12d), 9079450d, 3d, 0.9d, 0.6d, 2d));
return default(Val);
}
public static Val HotAir_23_fireAt(Val self, Val pos_79, Val r_80) { Val lv_81 = J.Get(J.Get(self, N.G, ref S[288]), N.level, ref S[289]);
bool hit_82 = false;
{ Arr t28 = J.It(J.Get(self, N.stacks, ref S[290])); for (int it28 = 0; it28 < t28.n; it28++) { Val q_83 = t28.a[it28];
{ if ((((((J.Eq(J.Get(q_83, N.lv, ref S[291]), lv_81) && !(J.Eq(lv_81, (Val)("hush")) && J.T(J.Get(J.Get(J.Get(self, N.G, ref S[292]), N.hush, ref S[293]), N.night, ref S[294])))) && !J.T(J.Get(q_83, N.on, ref S[295]))) && (Lib.Hypot((J.Xn(J.Get(q_83, N.pos, ref S[303]), ref S[304]) - J.Xn(pos_79, ref S[305])), (J.Zn(J.Get(q_83, N.pos, ref S[306]), ref S[307]) - J.Zn(pos_79, ref S[308]))) < J.N(J.Add(J.Add(J.Get(q_83, N.r, ref S[309]), r_80), (Val)(0.5d))))) && (J.Yn(pos_79, ref S[313]) > ((J.Yn(J.Get(q_83, N.pos, ref S[314]), ref S[315]) - 0.6d) - J.N(r_80)))) && (J.Yn(pos_79, ref S[320]) < J.N(J.Add(J.Add(J.Add(J.Y(J.Get(q_83, N.pos, ref S[321]), ref S[322]), J.Get(q_83, N.h, ref S[323])), r_80), (Val)(0.5d)))))) { _ = J.M(self, N.ignite, ref S[324], q_83);
_ = (hit_82 = true);
}
} } }
return (Val)(hit_82);
}
public static Val HotAir_23_waterAt(Val self) { return (Val)(false);
}
public static Val HotAir_23_solidHit(Val self) { return (Val)(false);
}
public static Val HotAir_23_interact(Val self) { return Val.Null;
}
public static Val HotAir_23_gust(Val self) { return default(Val);
}
public static Val HotAir_23_targets(Val self, Val consider_84, Val wantFire_85) { if (J.T(wantFire_85)) { { Arr t29 = J.It(J.Get(self, N.stacks, ref S[325])); for (int it29 = 0; it29 < t29.n; it29++) { Val q_86 = t29.a[it29];
{ if ((J.Eq(J.Get(q_86, N.lv, ref S[326]), J.Get(J.Get(self, N.G, ref S[327]), N.level, ref S[328])) && !J.T(J.Get(q_86, N.on, ref S[329])))) { _ = J.C(consider_84, J.Get(q_86, N.top, ref S[330]), 0.12d);
}
} } }
}
return default(Val);
}
public static Val HotAir_23_update(Val self, Val dt_87) { Val G_88 = J.Get(self, N.G, ref S[331]);
if ((!J.Eq(J.Get(G_88, N.level, ref S[332]), (Val)("main")) && !J.Eq(J.Get(G_88, N.level, ref S[333]), (Val)("hush")))) { return default(Val);
}
Val pl_89 = J.Get(G_88, N.player, ref S[334]);
Val p_90 = J.Get(pl_89, N.pos, ref S[335]);
_ = J.Set(self, N.t, ref S[337], J.Add(J.Get(self, N.t, ref S[336]), dt_87));
if (J.Eq(J.Get(G_88, N.level, ref S[338]), (Val)("main"))) { _ = J.M(J.Get(self, N.flame, ref S[339]), N.update, ref S[340], dt_87, G_88);
}
if ((J.T(J.Get(J.Get(G_88, N.state, ref S[341]), N.heart, ref S[342])) && !J.Eq(J.Get(self, N.stage, ref S[343]), (Val)(2d)))) { _ = J.Set(J.Get(self, N.rock, ref S[345]), N.visible, ref S[346], false);
}
_ = J.Set(J.Tmp(out Val t31, J.Get(J.Get(J.Get(J.Get(self, N.rock, ref S[347]), N.userData, ref S[348]), N.rock, ref S[349]), N.rotation, ref S[350])), N.y, ref S[352], (J.Yn(t31, ref S[351]) + (J.N(dt_87) * 0.8d)));
if (((J.Eq(J.Get(self, N.stage, ref S[353]), (Val)(0d)) && J.T(J.Get(J.Get(G_88, N.state, ref S[354]), N.heart, ref S[355]))) && !J.T(J.Get(G_88, N.cut, ref S[356])))) { _ = J.M(self, N.settle, ref S[357]);
}
{ Arr t32 = J.It(J.Get(self, N.stacks, ref S[358])); for (int it32 = 0; it32 < t32.n; it32++) { Val q_91 = t32.a[it32];
{ if (!J.Eq(J.Get(q_91, N.lv, ref S[359]), J.Get(G_88, N.level, ref S[360]))) { continue;
}
if (((J.T(J.Get(q_91, N.thorns, ref S[361])) && !J.T(J.Get(q_91, N.on, ref S[362]))) && J.T(J.M(J.Get(G_88, N.brambles, ref S[363]), N.some, ref S[364], J.F1((_19, b_95) => (Val)(((J.Eq(J.Get(b_95, N.state, ref S[365]), (Val)(1d)) && !J.T(J.Get(b_95, N.group, ref S[366]))) && (Lib.Hypot((J.Xn(J.Get(b_95, N.pos, ref S[375]), ref S[376]) - J.Xn(J.Get(q_91, N.pos, ref S[377]), ref S[378])), (J.Zn(J.Get(b_95, N.pos, ref S[379]), ref S[380]) - J.Zn(J.Get(q_91, N.pos, ref S[381]), ref S[382]))) < 6d)))))))) { _ = J.M(self, N.ignite, ref S[383], q_91);
}
if (!J.T(J.Get(q_91, N.on, ref S[384]))) { if (J.T(J.Get(J.Get(q_91, N.col, ref S[385]), N.visible, ref S[386]))) { _ = J.Set(J.Get(q_91, N.col, ref S[388]), N.visible, ref S[389], false);
_ = J.M(J.Get(J.Get(q_91, N.flame, ref S[390]), N.scale, ref S[391]), N.setScalar, ref S[392], 0.01d);
_ = J.M(J.Get(J.Get(q_91, N.halo, ref S[393]), N.scale, ref S[394]), N.setScalar, ref S[395], 0.01d);
}
continue;
}
if ((!J.T(J.Get(q_91, N.ever, ref S[396])) && (J.Set(q_91, N.t, ref S[400], (J.N(J.Get(q_91, N.t, ref S[399])) - J.N(dt_87))) <= 0d))) { _ = J.M(self, N.@out, ref S[401], q_91);
continue;
}
double k_92 = (J.T(J.Get(q_91, N.ever, ref S[402])) ? 1d : Lib.Min(1d, (J.N(J.Get(q_91, N.t, ref S[403])) / 3d)));
double f_93 = ((1d + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[404])) * 12d) + J.Xn(J.Get(q_91, N.pos, ref S[405]), ref S[406]))) * 0.12d)) * (0.55d + (0.45d * k_92)));
_ = J.M(J.Get(J.Get(q_91, N.flame, ref S[407]), N.scale, ref S[408]), N.set, ref S[409], ((J.Gn(q_91, N.r, ref S[410]) * 3.4d) * f_93), ((J.Gn(q_91, N.r, ref S[411]) * 5.2d) * f_93), 1d);
_ = J.M(J.Get(J.Get(q_91, N.halo, ref S[412]), N.scale, ref S[413]), N.setScalar, ref S[414], ((J.Gn(q_91, N.r, ref S[415]) * 7d) * f_93));
_ = J.Set(J.Get(q_91, N.col, ref S[417]), N.visible, ref S[418], true);
_ = J.Set(J.Get(J.Get(J.Get(J.Get(q_91, N.col, ref S[423]), N.material, ref S[424]), N.uniforms, ref S[425]), N.uA, ref S[426]), N.value, ref S[427], (1.5d * k_92));
double far_94 = Lib.Hypot((J.Xn(p_90, ref S[428]) - J.Xn(J.Get(q_91, N.pos, ref S[429]), ref S[430])), (J.Zn(p_90, ref S[431]) - J.Zn(J.Get(q_91, N.pos, ref S[432]), ref S[433])));
if ((far_94 > (J.T(J.Get(q_91, N.ever, ref S[435])) ? 70d : 110d))) { continue;
}
{ double i_96 = 0d;
for (; (i_96 < 2d); i_96++) { { if ((Lib.Random() < (J.N(dt_87) * (J.T(J.Get(q_91, N.ever, ref S[437])) ? 16d : 40d)))) { _ = M_fx.spawn_19(J.M(v_15, N.set, ref S[438], (J.Xn(J.Get(q_91, N.pos, ref S[439]), ref S[440]) + (((Lib.Random() - 0.5d) * J.Gn(q_91, N.r, ref S[441])) * 1.8d)), (J.Yn(J.Get(q_91, N.pos, ref S[442]), ref S[443]) + (J.N(J.Get(q_91, N.h, ref S[444])) * (0.3d + (Lib.Random() * 0.6d)))), (J.Zn(J.Get(q_91, N.pos, ref S[445]), ref S[446]) + (((Lib.Random() - 0.5d) * J.Gn(q_91, N.r, ref S[447])) * 1.8d))), J.O(L12, 0d, (4d + (Lib.Random() * 3d)), 0d), J.O(L13, ((Lib.Random() < 0.5d) ? 16738842d : 16760912d), 0.7d, (0.7d + (J.Gn(q_91, N.r, ref S[448]) * 0.35d))));
}
} } }
{ double i_97 = ((Lib.Random() < ((J.N(dt_87) * (J.T(J.Get(q_91, N.ever, ref S[450])) ? 45d : 90d)) * (0.25d + (0.75d * k_92)))) ? 2d : 0d);
for (; (i_97 > 0d); i_97--) { { double a_98 = (Lib.Random() * 6.283d);
double r_99 = ((Lib.Random() * J.N(J.Get(q_91, N.lift, ref S[451]))) * 0.8d);
_ = M_fx.spawn_19(J.M(v_15, N.set, ref S[452], (J.Xn(J.Get(q_91, N.pos, ref S[453]), ref S[454]) + (Lib.Cos(a_98) * r_99)), ((J.Yn(J.Get(q_91, N.pos, ref S[455]), ref S[456]) + (J.N(J.Get(q_91, N.h, ref S[457])) * 0.5d)) + (Lib.Random() * (J.Gn(q_91, N.rise, ref S[458]) - 3d))), (J.Zn(J.Get(q_91, N.pos, ref S[459]), ref S[460]) + (Lib.Sin(a_98) * r_99))), J.O(L12, ((-Lib.Sin(a_98)) * 1.4d), (J.N(J.Get(q_91, N.v, ref S[461])) * 0.6d), (Lib.Cos(a_98) * 1.4d)), J.O(L14, ((Lib.Random() < 0.5d) ? 16751162d : 16767120d), 0.8d, 0.42d, 0.3d));
} } }
if ((((((far_94 < J.N(J.Get(q_91, N.lift, ref S[463]))) && (J.Yn(p_90, ref S[467]) > (J.Yn(J.Get(q_91, N.pos, ref S[468]), ref S[469]) - 0.6d))) && (J.Yn(p_90, ref S[474]) < (J.Yn(J.Get(q_91, N.pos, ref S[475]), ref S[476]) + J.Gn(q_91, N.rise, ref S[477])))) && !J.T(J.Get(pl_89, N.pound, ref S[478]))) && !(J.T(J.Get(q_91, N.ever, ref S[479])) && (J.T(J.Get(pl_89, N.grounded, ref S[480])) || !J.T(J.Get(J.Get(M_input.input_9, N.held, ref S[481]), N.jump, ref S[482])))))) { _ = J.Set(pl_89, N.lift, ref S[485], Lib.Max(J.N(J.Get(pl_89, N.lift, ref S[483])), J.N(J.Get(q_91, N.v, ref S[484]))));
_ = J.Set(pl_89, N.airDodged, ref S[486], false);
_ = J.Set(pl_89, N.airDodges, ref S[487], 0d);
_ = J.Set(pl_89, N.gustJumped, ref S[488], false);
_ = J.Set(pl_89, N.longJ, ref S[489], false);
if (J.T(J.Get(pl_89, N.grounded, ref S[490]))) { _ = J.Set(J.Get(pl_89, N.vel, ref S[492]), N.y, ref S[493], 9d);
_ = J.Set(pl_89, N.grounded, ref S[494], false);
_ = J.Set(pl_89, N.standingOn, ref S[495], Val.Null);
_ = J.Set(pl_89, N.airT, ref S[496], 0.13d);
_ = M_audio.sfx_20((Val)("glide"), default(Val));
}
_ = J.Set(pl_89, N.launched, ref S[497], true);
}
} } }
if (J.Eq(J.Get(G_88, N.level, ref S[498]), (Val)("main"))) { _ = J.M(self, N.foesUpdate, ref S[499], dt_87);
_ = J.M(self, N.finish, ref S[500], dt_87);
}
return default(Val);
}
public static Val HotAir_23_foesUpdate(Val self, Val dt_100) { Val G_101 = J.Get(self, N.G, ref S[501]);
{ Arr t38 = J.It(J.Get(self, N.foes, ref S[502])); for (int it38 = 0; it38 < t38.n; it38++) { Val g_102 = t38.a[it38];
{ if (!J.Eq(J.Get(g_102, N.rocket, ref S[503]), default(Val))) { if (J.T(J.Get(g_102, N.dead, ref S[504]))) { continue;
}
_ = J.Set(g_102, N.rocket, ref S[506], (J.N(J.Get(g_102, N.rocket, ref S[505])) - J.N(dt_100)));
{ double i_103 = 0d;
for (; (i_103 < 3d); i_103++) { { _ = M_fx.spawn_19(J.Get(g_102, N.pos, ref S[507]), J.O(L12, ((Lib.Random() - 0.5d) * 3d), (-2d), ((Lib.Random() - 0.5d) * 3d)), J.O(L13, (J.T(i_103) ? 16752704d : 16769168d), 0.6d, 0.6d));
} } }
_ = J.Set(J.Tmp(out Val t39, J.Get(J.Get(g_102, N.obj, ref S[508]), N.rotation, ref S[509])), N.x, ref S[511], (J.Xn(t39, ref S[510]) + (J.N(dt_100) * 16d)));
if ((J.N(J.Get(g_102, N.rocket, ref S[513])) <= 0d)) { _ = J.Set(g_102, N.reward, ref S[514], 5d);
_ = J.M(g_102, N.die, ref S[515], G_101, false);
}
continue;
}
if ((J.T(J.Get(g_102, N.dead, ref S[516])) || (J.N(J.Get(g_102, N.frozen, ref S[518])) > 0d))) { continue;
}
if (((J.Eq(J.Get(g_102, N.mode, ref S[519]), (Val)("lunge")) || (J.Eq(J.Get(g_102, N.mode, ref S[520]), (Val)("down")) && (J.N(J.M(J.Get(g_102, N.lunge, ref S[523]), N.length, ref S[524])) > 0.6d))) || (J.T(J.Get(g_102, N.air, ref S[525])) && (J.Gn(g_102, N.stun, ref S[527]) > 0d)))) { { Arr t40 = J.It(J.Get(self, N.stacks, ref S[528])); for (int it40 = 0; it40 < t40.n; it40++) { Val q_104 = t40.a[it40];
{ if (((J.T(J.Get(q_104, N.ground, ref S[529])) && (Lib.Hypot((J.Xn(J.Get(g_102, N.pos, ref S[539]), ref S[540]) - J.Xn(J.Get(q_104, N.pos, ref S[541]), ref S[542])), (J.Zn(J.Get(g_102, N.pos, ref S[543]), ref S[544]) - J.Zn(J.Get(q_104, N.pos, ref S[545]), ref S[546]))) < (J.Gn(q_104, N.r, ref S[547]) + 1.3d))) && (J.Yn(J.Get(g_102, N.pos, ref S[553]), ref S[554]) < J.N(J.Add(J.Add(J.Y(J.Get(q_104, N.pos, ref S[555]), ref S[556]), J.Get(q_104, N.h, ref S[557])), (Val)(0.6d)))))) { _ = J.M(self, N.ignite, ref S[558], q_104, "foe");
_ = J.M(g_102, N.letGo, ref S[559], G_101);
_ = J.Set(g_102, N.mode, ref S[560], "roam");
_ = J.Set(g_102, N.errand, ref S[561], Val.Null);
_ = J.Set(g_102, N.air, ref S[562], true);
_ = J.Set(g_102, N.stun, ref S[563], 9d);
_ = J.M(J.Get(g_102, N.vel, ref S[564]), N.set, ref S[565], 0d, 24d, 0d);
_ = J.Set(J.Get(g_102, N.pos, ref S[569]), N.x, ref S[570], J.X(J.Get(q_104, N.pos, ref S[567]), ref S[568]));
_ = J.Set(J.Get(g_102, N.pos, ref S[574]), N.z, ref S[575], J.Z(J.Get(q_104, N.pos, ref S[572]), ref S[573]));
_ = J.Set(J.Get(g_102, N.pos, ref S[580]), N.y, ref S[581], J.Add(J.Y(J.Get(q_104, N.pos, ref S[577]), ref S[578]), J.Get(q_104, N.h, ref S[579])));
_ = J.Set(g_102, N.rocket, ref S[582], 0.8d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
break;
}
} } }
}
} } }
{ Arr t44 = J.It(J.Get(self, N.stacks, ref S[583])); for (int it44 = 0; it44 < t44.n; it44++) { Val q_105 = t44.a[it44];
{ if (((!J.T(J.Get(q_105, N.on, ref S[584])) || !J.T(J.Get(q_105, N.ground, ref S[585]))) || J.T(J.Get(q_105, N.ever, ref S[586])))) { continue;
}
if ((J.T(J.Get(q_105, N.foe, ref S[587])) && (((J.T(J.Get(J.Get(q_105, N.foe, ref S[588]), N.dead, ref S[589])) || (J.Gn(J.Get(q_105, N.foe, ref S[592]), N.stun, ref S[593]) > 0d)) || !J.Eq(J.Get(J.Get(q_105, N.foe, ref S[594]), N.errand, ref S[595]), q_105)) || !J.Eq(J.Get(J.Get(q_105, N.foe, ref S[596]), N.rocket, ref S[597]), default(Val))))) { _ = J.Set(J.Get(q_105, N.foe, ref S[599]), N.errand, ref S[600], Val.Null);
_ = J.Set(q_105, N.foe, ref S[601], Val.Null);
_ = J.Set(q_105, N.stamp, ref S[602], 0d);
}
if ((!J.T(J.Get(q_105, N.foe, ref S[603])) && ((J.N(J.Get(q_105, N.burn, ref S[606])) - J.N(J.Get(q_105, N.t, ref S[607]))) > 1.5d))) { Val best_107 = Val.Null;
double bd_108 = 17d;
{ Arr t46 = J.It(J.Get(self, N.foes, ref S[608])); for (int it46 = 0; it46 < t46.n; it46++) { Val g_109 = t46.a[it46];
{ if (((((((J.T(J.Get(g_109, N.dead, ref S[609])) || J.T(J.Get(g_109, N.errand, ref S[610]))) || (J.Gn(g_109, N.stun, ref S[612]) > 0d)) || J.T(J.Get(g_109, N.air, ref S[613]))) || !J.Eq(J.Get(g_109, N.rocket, ref S[614]), default(Val))) || J.Eq(J.Get(G_101, N.gloomTurn, ref S[615]), g_109)) || J.Eq(J.Get(g_109, N.mode, ref S[616]), (Val)("down")))) { continue;
}
double d_110 = Lib.Hypot((J.Xn(J.Get(g_109, N.pos, ref S[617]), ref S[618]) - J.Xn(J.Get(q_105, N.pos, ref S[619]), ref S[620])), (J.Zn(J.Get(g_109, N.pos, ref S[621]), ref S[622]) - J.Zn(J.Get(q_105, N.pos, ref S[623]), ref S[624])));
if ((d_110 < bd_108)) { _ = (bd_108 = d_110);
_ = (best_107 = g_109);
}
} } }
if (J.T(best_107)) { _ = J.Set(q_105, N.foe, ref S[625], best_107);
_ = J.Set(best_107, N.errand, ref S[626], q_105);
_ = J.Set(best_107, N.hopT, ref S[627], 0.35d);
}
}
Val g_106 = J.Get(q_105, N.foe, ref S[628]);
if ((J.T(g_106) && (Lib.Hypot((J.Xn(J.Get(g_106, N.pos, ref S[638]), ref S[639]) - J.Xn(J.Get(q_105, N.pos, ref S[640]), ref S[641])), (J.Zn(J.Get(g_106, N.pos, ref S[642]), ref S[643]) - J.Zn(J.Get(q_105, N.pos, ref S[644]), ref S[645]))) < (J.Gn(q_105, N.r, ref S[646]) + 1.5d)))) { Val was_111 = J.Get(q_105, N.stamp, ref S[647]);
_ = J.Set(q_105, N.stamp, ref S[649], J.Add(J.Get(q_105, N.stamp, ref S[648]), dt_100));
if ((Math.Floor((J.N(was_111) / 0.4d)) != Math.Floor((J.N(J.Get(q_105, N.stamp, ref S[650])) / 0.4d)))) { _ = J.Set(g_106, N.hopT, ref S[651], 0.35d);
_ = M_audio.sfx_20((Val)("thud"), 0.5d);
_ = M_fx.burst_22(J.M(v_15, N.set, ref S[652], J.X(J.Get(q_105, N.pos, ref S[653]), ref S[654]), (J.Yn(J.Get(q_105, N.pos, ref S[655]), ref S[656]) + 0.5d), J.Z(J.Get(q_105, N.pos, ref S[657]), ref S[658])), J.O(L11, 8d, 10132136d, 3d, 0.6d, 0.5d, 1d));
}
if ((J.N(J.Get(q_105, N.stamp, ref S[660])) > 2d)) { _ = J.M(self, N.@out, ref S[661], q_105, true);
}
}
} } }
return default(Val);
}
public static Val HotAir_23_finish(Val self, Val dt_112) { Val G_113 = default(Val);
G_113 = J.Get(self, N.G, ref S[662]);
Val S_114 = J.Get(G_113, N.state, ref S[663]);
Val pl_115 = J.Get(G_113, N.player, ref S[664]);
Val p_116 = J.Get(pl_115, N.pos, ref S[665]);
Val T_117 = J.Get(self, N.T, ref S[666]);
Val h_118 = J.Get(G_113, N.heart, ref S[667]);
if (J.Eq(J.Get(self, N.stage, ref S[668]), (Val)(3d))) { return default(Val);
}
if (J.Eq(J.Get(self, N.stage, ref S[669]), (Val)(0d))) { if (((((J.T(J.Get(S_114, N.heart, ref S[670])) || (Lib.Hypot((J.Xn(p_116, ref S[675]) - J.Xn(T_117, ref S[676])), (J.Zn(p_116, ref S[677]) - J.Zn(T_117, ref S[678]))) > 3.4d)) || (J.Yn(p_116, ref S[681]) < (J.N(J.Get(self, N.top, ref S[682])) - 0.6d))) || (J.Yn(p_116, ref S[685]) > J.N(J.Add(J.Get(self, N.top, ref S[686]), (Val)(4d))))) || !J.T(J.Get(pl_115, N.grounded, ref S[687])))) { return default(Val);
}
Val b_119 = (J.NN(out Val t49, J.Get(G_113, N.kin, ref S[688])) ? J.Get(J.Get(t49, N.a, ref S[689]), N.main, ref S[690]) : default(Val));
if (((J.T(b_119) && !J.T(J.Get(b_119, N.free, ref S[691]))) && !J.Eq(J.Get(self, N.told, ref S[692]), (Val)(2d)))) { if ((J.Eq(J.Get(self, N.told, ref S[693]), (Val)(1d)) || J.T(J.M(J.Get(G_113, N.ui, ref S[694]), N.dialogueActive, ref S[695])))) { return default(Val);
}
_ = J.Set(self, N.told, ref S[696], 1d);
_ = J.M(J.Get(G_113, N.ui, ref S[697]), N.endCall, ref S[698]);
Val blaze_120 = J.F0((_22) => { _ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_input.rumble_8(0.5d, 0.4d, 300d);
_ = M_fx.burst_22(J.Get(J.Get(self, N.rock, ref S[699]), N.position, ref S[700]), J.O(L11, 70d, 16756800d, 8d, 1d, 0.6d, 4d));
_ = J.M(G_113, N.shake, ref S[701], 0.2d);
return default(Val);
});
_ = J.M(b_119, N.play, ref S[702], "Sit_Floor_Idle");
_ = J.M(J.Get(G_113, N.story, ref S[703]), N.scene, ref S[704], J.A(J.A("bram", "Is somebody there? Sorry, I can't turn around. I'm watching it."), J.A("ember", "All the time?"), J.A("bram", "I blink one eye at a time. You get used to it."), J.A("do", blaze_120), J.A("bram", "What did you do to it?"), J.A("ember", "I only said hello!"), J.A("bram", "It hasn't been like that since Juniper came and lit it again. She talked to me all night, and I never turned around. I don't even know what she looks like."), J.A("ember", "Bram, we need to take it. It's part of the sun."), J.A("bram", "Yes. Of course."), J.A("ember", "You're still holding it."), J.A("bram", "I know. Give me a minute.", "There. Is it still lit?"), J.A("ember", "Yes.")), J.F0((_23) => { _ = J.Set(self, N.told, ref S[705], 2d);
return default(Val);
}));
return default(Val);
}
_ = J.Set(self, N.stage, ref S[706], 1d);
_ = J.M(J.Get(J.Get(self, N.rock, ref S[707]), N.scale, ref S[708]), N.setScalar, ref S[709], 1.1d);
_ = J.M(J.Get(self, N.flame, ref S[710]), N.snuff, ref S[711]);
_ = J.Set(J.Get(self, N.beam, ref S[713]), N.visible, ref S[714], false);
_ = J.Set(J.Get(self, N.carry, ref S[716]), N.visible, ref S[717], true);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(0.7d, 0.7d, 400d);
_ = M_fx.burst_22(J.M(v_15, N.set, ref S[718], J.X(T_117, ref S[719]), J.Add(J.Get(self, N.top, ref S[720]), (Val)(2d)), J.Z(T_117, ref S[721])), J.O(L11, 90d, 16760928d, 9d, 1.3d, 0.6d, 4d));
_ = J.M(pl_115, N.oneShot, ref S[722], "Cheer", 1.4d);
_ = J.M(J.Get(G_113, N.ui, ref S[723]), N.banner, ref S[724], "you have", "A piece of the sun", "Now jump");
_ = J.M(J.Get(G_113, N.ui, ref S[725]), N.objective, ref S[726], "Jump off the tower", 14d);
return default(Val);
}
_ = J.M(J.Get(J.Get(self, N.carry, ref S[727]), N.position, ref S[728]), N.set, ref S[729], J.X(p_116, ref S[730]), (J.Yn(p_116, ref S[731]) + 2.7d), J.Z(p_116, ref S[732]));
_ = J.Set(J.Get(self, N.rock, ref S[734]), N.visible, ref S[735], true);
_ = J.M(J.Get(J.Get(self, N.rock, ref S[736]), N.position, ref S[737]), N.copy, ref S[738], J.Get(J.Get(self, N.carry, ref S[739]), N.position, ref S[740]));
_ = J.M(J.Get(J.Get(self, N.carry, ref S[741]), N.scale, ref S[742]), N.setScalar, ref S[743], (3.2d * (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[744])) * 9d)) * 0.1d))));
if ((Lib.Random() < (J.N(dt_112) * 30d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.carry, ref S[745]), N.position, ref S[746]), J.O(L12, 0d, 1.5d, 0d), J.O(L13, 16756816d, 0.8d, 0.4d));
}
if (((J.Eq(J.Get(self, N.stage, ref S[747]), (Val)(1d)) && !J.T(J.Get(pl_115, N.grounded, ref S[748]))) && ((J.Yn(p_116, ref S[751]) < (J.N(J.Get(self, N.top, ref S[752])) - 1.5d)) || (Lib.Hypot((J.Xn(p_116, ref S[758]) - J.Xn(T_117, ref S[759])), (J.Zn(p_116, ref S[760]) - J.Zn(T_117, ref S[761]))) > (J.Gn(TOWER_21, N.r, ref S[762]) + 2.5d))))) { _ = J.Set(self, N.stage, ref S[763], 2d);
_ = J.Set(self, N.w, ref S[764], 0d);
_ = J.Set(h_118, N.awake, ref S[765], true);
_ = J.Set(S_114, N.braziers, ref S[766], J.A(1d, 1d, 1d));
_ = J.M(h_118, N.setProgress, ref S[767], 3d);
_ = J.Set(S_114, N.heart, ref S[768], true);
_ = J.Set(self, N.glide, ref S[771], J.A(J.Get(G_113, N.glideMul, ref S[769]), J.Get(G_113, N.glideSpeedMul, ref S[770])));
_ = J.Set(G_113, N.glideMul, ref S[773], Lib.Min(0.6d, J.N((J.T(out Val t53, J.Get(G_113, N.glideMul, ref S[772])) ? t53 : (Val)(1d)))));
_ = J.Set(G_113, N.glideSpeedMul, ref S[775], Lib.Max(1.15d, J.N((J.T(out Val t54, J.Get(G_113, N.glideSpeedMul, ref S[774])) ? t54 : (Val)(1d)))));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(J.Get(G_113, N.ui, ref S[776]), N.flash, ref S[777], 0.7d, "#fff3d0");
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(G_113, N.shake, ref S[778], 0.5d);
_ = M_fx.burst_22(J.M(J.M(v_15, N.copy, ref S[779], J.Get(h_118, N.pos, ref S[780])), N.setY, ref S[781], (J.Yn(J.Get(h_118, N.pos, ref S[782]), ref S[783]) + 5d)), J.O(L15, 140d, 16765562d, 16d, 1.8d, 0.8d));
_ = J.M(G_113, N.save, ref S[784]);
}
if (!J.Eq(J.Get(self, N.stage, ref S[785]), (Val)(2d))) { return default(Val);
}
if ((J.N(J.Get(self, N.w, ref S[787])) < 1d)) { _ = J.Set(self, N.w, ref S[789], Lib.Min(1d, J.N(J.Add(J.Get(self, N.w, ref S[788]), (Val)((J.N(dt_112) / 10d))))));
_ = J.Set(h_118, N.wave, ref S[791], (WAVE_20 * (1d - Math.Pow((1d - J.N(J.Get(self, N.w, ref S[790]))), 2d))));
{ Arr t55 = J.It(J.Get(self, N.foes, ref S[792])); for (int it55 = 0; it55 < t55.n; it55++) { Val g_121 = t55.a[it55];
{ if (((!J.T(J.Get(g_121, N.dead, ref S[793])) && J.Eq(J.Get(g_121, N.rocket, ref S[794]), default(Val))) && (J.N(J.M(J.Get(g_121, N.pos, ref S[799]), N.distanceTo, ref S[800], J.Get(h_118, N.pos, ref S[801]))) < J.N(J.Get(h_118, N.wave, ref S[802]))))) { _ = J.M(g_121, N.die, ref S[803], G_113, true);
}
} } }
{ Arr t56 = J.It(J.Get(self, N.stacks, ref S[804])); for (int it56 = 0; it56 < t56.n; it56++) { Val q_122 = t56.a[it56];
{ if (((J.Eq(J.Get(q_122, N.lv, ref S[805]), (Val)("main")) && !J.T(J.Get(q_122, N.ever, ref S[806]))) && (J.Eq(J.Get(self, N.w, ref S[807]), (Val)(1d)) || (Lib.Hypot((J.Xn(J.Get(q_122, N.pos, ref S[817]), ref S[818]) - J.Xn(J.Get(h_118, N.pos, ref S[819]), ref S[820])), (J.Zn(J.Get(q_122, N.pos, ref S[821]), ref S[822]) - J.Zn(J.Get(h_118, N.pos, ref S[823]), ref S[824]))) < J.N(J.Get(h_118, N.wave, ref S[825])))))) { _ = J.Set(q_122, N.ever, ref S[826], true);
if (!J.T(J.Get(q_122, N.on, ref S[827]))) { _ = J.M(self, N.ignite, ref S[828], q_122);
}
}
} } }
} else if ((J.T(J.Get(pl_115, N.grounded, ref S[829])) || (J.N(J.Set(self, N.w, ref S[833], J.Add(J.Get(self, N.w, ref S[832]), dt_112))) > 7d))) { _ = J.Set(self, N.stage, ref S[834], 3d);
_ = J.Set(self, N.landT, ref S[836], J.Get(self, N.t, ref S[835]));
_ = J.Set(J.Get(self, N.carry, ref S[838]), N.visible, ref S[839], false);
_ = J.Set(J.Get(self, N.rock, ref S[841]), N.visible, ref S[842], false);
{ Val t59 = J.Get(self, N.glide, ref S[843]);
J.Set(G_113, N.glideMul, ref S[844], J.At(t59, 0d));
J.Set(G_113, N.glideSpeedMul, ref S[845], J.At(t59, 1d));
}
{ Arr t60 = J.It(J.Get(self, N.foes, ref S[846])); for (int it60 = 0; it60 < t60.n; it60++) { Val g_123 = t60.a[it60];
{ if (!J.T(J.Get(g_123, N.dead, ref S[847]))) { _ = J.M(g_123, N.die, ref S[848], G_113, true);
}
} } }
_ = M_fx.burst_22(J.Get(J.Get(self, N.carry, ref S[849]), N.position, ref S[850]), J.O(L11, 60d, 16760928d, 7d, 1.2d, 0.5d, 3d));
_ = J.M(J.Get(self, N.flame, ref S[851]), N.light, ref S[852], G_113, true);
_ = J.M(pl_115, N.oneShot, ref S[853], "Cheer", 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_113, N.onEmberfallAwake, ref S[854]);
}

return default(Val);
}
}
}
