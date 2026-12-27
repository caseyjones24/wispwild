// Written by unity/tools/translate from src/hotair.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_hotair {
static readonly Site[] S = new Site[818];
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
public static Val v_14;
public static Val SIZE_15;
public static Val STACKS_16;
public static Val BASKETS_17;
public static Val FOES_18;
public static double WAVE_19;
public static Val TOWER_20;
public static Val LEDGES_21;
public static readonly Cls HotAir_22 = new Cls("HotAir");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_14 = default(Val); SIZE_15 = default(Val); STACKS_16 = default(Val); BASKETS_17 = default(Val); FOES_18 = default(Val); WAVE_19 = default(double); TOWER_20 = default(Val); LEDGES_21 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_levels.Init();
M_entities.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_14 = (Val)new Three.Vector3();
SIZE_15 = J.O(L0, J.O(L1, 1.4d, 1.7d, 3d, 13d, 14d), J.O(L1, 2d, 2.6d, 3.7d, 15d, 18d), J.O(L1, 2.7d, 3.8d, 4.6d, 18d, 24d));
STACKS_16 = J.A(J.O(L2, 0d, 58d, "s", 11d), J.O(L2, 0d, 24d, "m", 18d), J.O(L2, 30d, (-8d), "l", 28d), J.O(L2, (-38d), (-8d), "m", 18d), J.O(L2, 0d, (-32d), "s", 15d), J.O(L3, 35.2d, (-48d), "m", 27d, true));
BASKETS_17 = J.A(J.O(L4, (-8d), (-16d), 9d, 22d), J.O(L4, 19d, (-25d), 19d, 30d));
FOES_18 = J.A(J.A((-7d), 40d), J.A(9d, 28d), J.A((-8d), 17d), J.A(22d, 2d), J.A(36d, (-2d)), J.A(38d, (-14d)), J.A((-9d), (-36d)), J.A(6d, (-28d)));
WAVE_19 = 96d;
TOWER_20 = J.O(L5, 8d, (-44d), 5d, 45d);
LEDGES_21 = J.A(J.O(L6, 2.2d, 12d), J.O(L6, 4d, 23d), J.O(L6, 5.8d, 34d));
HotAir_22.Setup(default(Val));
HotAir_22.ctor = (Fn)J.F1(HotAir_22_ctor).o;
HotAir_22.Method(N.settle, J.F0(HotAir_22_settle));
HotAir_22.Getter(N.busy, J.F0(HotAir_22_get_busy));
HotAir_22.Getter(N.taken, J.F0(HotAir_22_get_taken));
HotAir_22.Method(N.add, J.F1(HotAir_22_add));
HotAir_22.Method(N.stack, J.F5(HotAir_22_stack));
HotAir_22.Method(N.ignite, J.F2(HotAir_22_ignite));
HotAir_22.Method(N.@out, J.F2(HotAir_22_out));
HotAir_22.Method(N.fireAt, J.F2(HotAir_22_fireAt));
HotAir_22.Method(N.waterAt, J.F0(HotAir_22_waterAt));
HotAir_22.Method(N.solidHit, J.F0(HotAir_22_solidHit));
HotAir_22.Method(N.interact, J.F0(HotAir_22_interact));
HotAir_22.Method(N.gust, J.F0(HotAir_22_gust));
HotAir_22.Method(N.targets, J.F2(HotAir_22_targets));
HotAir_22.Method(N.update, J.F1(HotAir_22_update));
HotAir_22.Method(N.foesUpdate, J.F1(HotAir_22_foesUpdate));
HotAir_22.Method(N.finish, J.F1(HotAir_22_finish));
return default(Val);
}
public static Val HotAir_22_ctor(Val self, Val G_23) { Val c_25 = default(Val);
Val at_26 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_23);
_ = J.Set(self, N.t, ref S[1], 0d);
_ = J.Set(self, N.stage, ref S[2], 0d);
_ = J.Set(self, N.stacks, ref S[3], J.A());
_ = J.Set(self, N.lit, ref S[4], 0d);
Val s_24 = J.Get(G_23, N.scene, ref S[5]);
c_25 = M_world.P_145((Val)("main"), 0d, 0d, 0d);
at_26 = J.F3((_2, x_29, z_30, p2_2) => { Val up_31 = J.Def(p2_2) ? p2_2 : (Val)(0d);
double y_32 = M_world.groundAt_143(J.N(J.Add(J.X(c_25, ref S[6]), x_29)), J.N(J.Add(J.Z(c_25, ref S[7]), z_30)), 60d);
return (Val)new Three.Vector3(J.Add(J.X(c_25, ref S[8]), x_29), J.Add((Val)(y_32), up_31), J.Add(J.Z(c_25, ref S[9]), z_30));
});
_ = J.Set(self, N.straw, ref S[10], (Val)new Three.MeshLambertMaterial(J.O(L7, 14726216d, 4862472d)));
_ = J.Set(self, N.stone, ref S[11], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 10129560d))));
_ = J.Set(self, N.wood, ref S[12], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 7228466d))));
_ = J.Set(self, N.foes, ref S[17], J.M(J.Get(G_23, N.gloomlings, ref S[13]), N.filter, ref S[14], J.F1((_3, g_33) => (Val)((J.Eq(J.Get(g_33, N.isle, ref S[15]), (Val)("main")) && !J.T(J.Get(g_33, N.chief, ref S[16])))))));
_ = J.M(J.Get(self, N.foes, ref S[18]), N.forEach, ref S[19], J.F2((_4, g_34, i_35) => { if (J.T(J.GetK(FOES_18, i_35))) { _ = J.M(J.Get(g_34, N.pos, ref S[20]), N.copy, ref S[21], J.CSN(at_26, default(Val), J.A0().AddAll(J.GetK(FOES_18, i_35))));
_ = J.M(J.Get(g_34, N.home, ref S[22]), N.copy, ref S[23], J.Get(g_34, N.pos, ref S[24]));
}
return default(Val);
}));
{ Arr t2 = J.It(STACKS_16); for (int it2 = 0; it2 < t2.n; it2++) { Val o_36 = t2.a[it2];
{ _ = J.Set(J.M(self, N.stack, ref S[31], J.C(at_26, J.X(o_36, ref S[32]), J.Z(o_36, ref S[33])), J.Get(o_36, N.size, ref S[34]), J.Get(o_36, N.rise, ref S[35]), true), N.thorns, ref S[36], !!J.T(J.Get(o_36, N.thorns, ref S[30])));
} } }
_ = J.M(self, N.stack, ref S[37], M_world.P_145((Val)("perch"), 0d, 0d, 0d), "m", 28d, true);
{ Val q_37 = J.C(at_26, 13d, 47d);
double h_38 = 7.5d;
Val m_39 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(4d, 4.6d, (h_38 + 2d), 12d), J.Get(self, N.stone, ref S[38]));
_ = J.M(J.Get(m_39, N.position, ref S[39]), N.set, ref S[40], J.X(q_37, ref S[41]), ((J.Yn(q_37, ref S[42]) + (h_38 / 2d)) - 1d), J.Z(q_37, ref S[43]));
_ = J.Set(J.Get(m_39, N.userData, ref S[45]), N.look, ref S[46], "crag");
_ = J.M(self, N.add, ref S[47], m_39);
_ = J.M(J.Get(G_23, N.platforms, ref S[48]), N.push, ref S[49], J.O(L9, J.X(q_37, ref S[50]), J.Z(q_37, ref S[51]), 4d, (J.Yn(q_37, ref S[52]) + h_38), (J.Yn(q_37, ref S[53]) - 2d), true));
{ double i_40 = 0d;
for (; (i_40 < 6d); i_40++) { { Val k_41 = J.M(J.Get(G_23, N.motes, ref S[54]), N.add, ref S[55], J.M(v_14, N.set, ref S[56], (J.Xn(q_37, ref S[57]) + (Lib.Cos(i_40) * 2.2d)), ((J.Yn(q_37, ref S[58]) + h_38) + 1.1d), (J.Zn(q_37, ref S[59]) + (Lib.Sin(i_40) * 2.2d))));
if (J.T(J.GetK(J.Get(J.Get(G_23, N.state, ref S[60]), N.motesTaken, ref S[61]), k_41))) { _ = J.M(J.Get(G_23, N.motes, ref S[62]), N.kill, ref S[63], k_41);
}
} } }
}
{ Arr t5 = J.It(BASKETS_17); for (int it5 = 0; it5 < t5.n; it5++) { Val o_42 = t5.a[it5];
{ Val q_43 = J.C(at_26, J.X(o_42, ref S[64]), J.Z(o_42, ref S[65]));
double h_44 = J.Yn(o_42, ref S[66]);
Val pole_45 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.38d, h_44, 7d), J.Get(self, N.wood, ref S[67]));
_ = J.M(J.Get(pole_45, N.position, ref S[68]), N.set, ref S[69], J.X(q_43, ref S[70]), (J.Yn(q_43, ref S[71]) + (h_44 / 2d)), J.Z(q_43, ref S[72]));
_ = J.M(self, N.add, ref S[73], pole_45);
Val pan_46 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.7d, 1.1d, 0.8d, 12d), J.Get(self, N.wood, ref S[74]));
_ = J.M(J.Get(pan_46, N.position, ref S[75]), N.set, ref S[76], J.X(q_43, ref S[77]), ((J.Yn(q_43, ref S[78]) + h_44) - 0.3d), J.Z(q_43, ref S[79]));
_ = J.M(self, N.add, ref S[80], pan_46);
_ = J.M(self, N.stack, ref S[81], (Val)new Three.Vector3(J.X(q_43, ref S[82]), (J.Yn(q_43, ref S[83]) + h_44), J.Z(q_43, ref S[84])), "s", J.Get(o_42, N.rise, ref S[85]), false);
} } }
Val T_27 = J.Set(self, N.T, ref S[88], J.C(at_26, J.X(TOWER_20, ref S[86]), J.Z(TOWER_20, ref S[87])));
Val top_28 = J.Set(self, N.top, ref S[91], J.Add(J.Y(T_27, ref S[89]), J.Get(TOWER_20, N.h, ref S[90])));
{ Val m_47 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(J.Get(TOWER_20, N.r, ref S[92]), (J.Gn(TOWER_20, N.r, ref S[93]) + 0.8d), J.Add(J.Get(TOWER_20, N.h, ref S[94]), (Val)(3d)), 20d), J.Get(self, N.stone, ref S[95]));
_ = J.M(J.Get(m_47, N.position, ref S[96]), N.set, ref S[97], J.X(T_27, ref S[98]), ((J.Yn(T_27, ref S[99]) + (J.N(J.Get(TOWER_20, N.h, ref S[100])) / 2d)) - 1.5d), J.Z(T_27, ref S[101]));
_ = J.Set(J.Get(m_47, N.userData, ref S[103]), N.look, ref S[104], "brick");
_ = J.M(self, N.add, ref S[105], m_47);
_ = J.M(J.Get(G_23, N.platforms, ref S[106]), N.push, ref S[107], J.O(L9, J.X(T_27, ref S[108]), J.Z(T_27, ref S[109]), (J.Gn(TOWER_20, N.r, ref S[110]) + 0.2d), top_28, (J.Yn(T_27, ref S[111]) - 3d), true));
}
{ Arr t7 = J.It(LEDGES_21); for (int it7 = 0; it7 < t7.n; it7++) { Val l_48 = t7.a[it7];
{ double x_49 = (J.Xn(T_27, ref S[112]) + (Lib.Cos(J.N(J.Get(l_48, N.a, ref S[113]))) * 7.8d));
double z_50 = (J.Zn(T_27, ref S[114]) + (Lib.Sin(J.N(J.Get(l_48, N.a, ref S[115]))) * 7.8d));
double y_51 = (J.Yn(T_27, ref S[116]) + J.Yn(l_48, ref S[117]));
Val m_52 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(3.6d, 2.6d, 1.1d, 14d), J.Get(self, N.stone, ref S[118]));
_ = J.M(J.Get(m_52, N.position, ref S[119]), N.set, ref S[120], x_49, (y_51 - 0.55d), z_50);
_ = J.M(self, N.add, ref S[121], m_52);
_ = J.M(J.Get(G_23, N.platforms, ref S[122]), N.push, ref S[123], J.O(L9, x_49, z_50, 3.6d, y_51, (y_51 - 0.4d), true));
_ = J.M(self, N.stack, ref S[124], (Val)new Three.Vector3((x_49 + (Lib.Cos(J.N(J.Get(l_48, N.a, ref S[125]))) * 1.4d)), y_51, (z_50 + (Lib.Sin(J.N(J.Get(l_48, N.a, ref S[126]))) * 1.4d))), "s", 15d, false, 0.75d);
} } }
_ = J.Set(self, N.flame, ref S[129], J.New((Val)M_entities.Brazier_49, 90d, (Val)new Three.Vector3(J.X(T_27, ref S[127]), top_28, J.Z(T_27, ref S[128])), s_24));
_ = J.M(J.Get(self, N.flame, ref S[130]), N.light, ref S[131], G_23, true);
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[134]), N.beacon, ref S[135]), N.visible, ref S[136], false);
_ = J.M(J.Get(G_23, N.allLamps, ref S[137]), N.push, ref S[138], J.Get(self, N.flame, ref S[139]));
_ = J.Set(self, N.beam, ref S[140], M_fx.lightBeam_29((Val)(16756816d), 60d, 2.2d));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[141]), N.position, ref S[142]), N.set, ref S[143], J.X(T_27, ref S[144]), top_28, J.Z(T_27, ref S[145]));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.beam, ref S[150]), N.material, ref S[151]), N.uniforms, ref S[152]), N.uA, ref S[153]), N.value, ref S[154], 2d);
_ = J.M(s_24, N.add, ref S[155], J.Get(self, N.beam, ref S[156]));
_ = J.Set(self, N.carry, ref S[157], M_fx.glowSprite_24((Val)(16760928d), 0.01d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.carry, ref S[160]), N.userData, ref S[161]), N.global, ref S[162], true);
_ = J.Set(J.Get(self, N.carry, ref S[164]), N.visible, ref S[165], false);
_ = J.M(s_24, N.add, ref S[166], J.Get(self, N.carry, ref S[167]));
{ Val r_53 = (J.NN(out Val t13, J.Get(G_23, N.missions, ref S[168])) && J.NN(out Val t12, J.Get(J.Get(t13, N.sky, ref S[169]), N.main, ref S[170])) ? J.At(J.Get(t12, N.rings, ref S[171]), 7d) : default(Val));
if (J.T(r_53)) { _ = J.M(J.Get(r_53, N.p, ref S[172]), N.set, ref S[173], (J.Xn(c_25, ref S[174]) - 4d), (J.Yn(J.Get(r_53, N.p, ref S[175]), ref S[176]) + 3d), (J.Zn(c_25, ref S[177]) - 62d));
_ = J.M(J.Get(J.Get(r_53, N.o, ref S[178]), N.position, ref S[179]), N.copy, ref S[180], J.Get(r_53, N.p, ref S[181]));
_ = J.M(J.Get(r_53, N.o, ref S[182]), N.lookAt, ref S[183], (J.Xn(c_25, ref S[184]) + 19d), J.Y(J.Get(r_53, N.p, ref S[185]), ref S[186]), (J.Zn(c_25, ref S[187]) - 48d));
}
}
if (J.T(J.Get(J.Get(G_23, N.state, ref S[188]), N.heart, ref S[189]))) { _ = J.M(self, N.settle, ref S[190]);
}
return default(Val);
}
public static Val HotAir_22_settle(Val self) { _ = J.Set(self, N.stage, ref S[191], 3d);
_ = J.Set(self, N.w, ref S[192], 1d);
_ = J.Set(J.Get(self, N.beam, ref S[194]), N.visible, ref S[195], false);
{ Arr t15 = J.It(J.Get(self, N.stacks, ref S[196])); for (int it15 = 0; it15 < t15.n; it15++) { Val q_54 = t15.a[it15];
{ if (J.Eq(J.Get(q_54, N.lv, ref S[197]), (Val)("main"))) { _ = J.Set(q_54, N.ever, ref S[198], true);
_ = J.Set(q_54, N.on, ref S[199], true);
_ = J.Set(q_54, N.t, ref S[201], J.Get(q_54, N.burn, ref S[200]));
}
} } }
return default(Val);
}
public static Val HotAir_22_get_busy(Val self) { return (Val)((J.Eq(J.Get(self, N.stage, ref S[202]), (Val)(2d)) || ((J.N(J.Get(self, N.t, ref S[205])) - J.N((J.NN(out Val t18, J.Get(self, N.landT, ref S[206])) ? t18 : (Val)((-99d))))) < 6d)));
}
public static Val HotAir_22_get_taken(Val self) { return (Val)(((J.N(J.Get(self, N.stage, ref S[208])) > 0d) || !!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[209]), N.state, ref S[210]), N.heart, ref S[211]))));
}
public static Val HotAir_22_add(Val self, Val m_55) { _ = J.Set(m_55, N.castShadow, ref S[213], J.Set(m_55, N.receiveShadow, ref S[212], true));
_ = J.M(J.Get(J.Get(self, N.G, ref S[214]), N.scene, ref S[215]), N.add, ref S[216], m_55);
return m_55;
}
public static Val HotAir_22_stack(Val self, Val pos_56, Val size_57, Val rise_58, Val ground_59, Val p9_4) { Val k_60 = J.Def(p9_4) ? p9_4 : (Val)(1d);
Val S_61 = J.GetK(SIZE_15, size_57);
double r_62 = (J.Gn(S_61, N.r, ref S[217]) * J.N(k_60));
double h_63 = (J.N(J.Get(S_61, N.h, ref S[218])) * J.N(k_60));
Val g_64 = (Val)new Three.Group();
_ = J.M(J.Get(g_64, N.position, ref S[219]), N.copy, ref S[220], pos_56);
Val body_65 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry((r_62 * 0.86d), r_62, (h_63 * 0.62d), 14d), J.Get(self, N.straw, ref S[221]));
_ = J.Set(J.Get(body_65, N.position, ref S[223]), N.y, ref S[224], (h_63 * 0.31d));
Val cap_66 = (Val)new Three.Mesh((Val)new Three.ConeGeometry((r_62 * 0.94d), (h_63 * 0.42d), 14d), J.Get(self, N.straw, ref S[225]));
_ = J.Set(J.Get(cap_66, N.position, ref S[227]), N.y, ref S[228], (h_63 * 0.82d));
{ Arr t22 = J.It(J.A(body_65, cap_66)); for (int it22 = 0; it22 < t22.n; it22++) { Val m_73 = t22.a[it22];
{ _ = J.Set(J.Get(m_73, N.userData, ref S[230]), N.look, ref S[231], "straw");
_ = J.Set(m_73, N.castShadow, ref S[233], J.Set(m_73, N.receiveShadow, ref S[232], true));
_ = J.M(g_64, N.add, ref S[234], m_73);
} } }
Val band_67 = (Val)new Three.Mesh((Val)new Three.TorusGeometry((r_62 * 0.96d), 0.07d, 5d, 20d), J.Get(self, N.wood, ref S[235]));
_ = J.Set(J.Get(band_67, N.rotation, ref S[237]), N.x, ref S[238], (Math.PI / 2d));
_ = J.Set(J.Get(band_67, N.position, ref S[240]), N.y, ref S[241], (h_63 * 0.32d));
_ = J.M(g_64, N.add, ref S[242], band_67);
Val flame_68 = M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d);
_ = J.Set(J.Get(flame_68, N.position, ref S[244]), N.y, ref S[245], h_63);
_ = J.M(g_64, N.add, ref S[246], flame_68);
Val halo_69 = M_fx.glowSprite_24((Val)(16742944d), 0.01d, 0.6d);
_ = J.Set(J.Get(halo_69, N.position, ref S[248]), N.y, ref S[249], (h_63 * 0.8d));
_ = J.M(g_64, N.add, ref S[250], halo_69);
Val col_70 = M_fx.lightBeam_29((Val)(16751168d), rise_58, (J.N(J.Get(S_61, N.lift, ref S[251])) * 0.95d));
_ = J.Set(col_70, N.visible, ref S[252], false);
_ = J.M(g_64, N.add, ref S[253], col_70);
_ = J.M(J.Get(J.Get(self, N.G, ref S[254]), N.scene, ref S[255]), N.add, ref S[256], g_64);
Val pf_71 = J.O(L9, J.X(pos_56, ref S[257]), J.Z(pos_56, ref S[258]), (r_62 * 0.95d), (J.Yn(pos_56, ref S[259]) + (h_63 * 0.85d)), (J.Yn(pos_56, ref S[260]) - 0.5d), true);
if (J.T(ground_59)) { _ = J.Set(pf_71, N.@base, ref S[262], J.Y(pos_56, ref S[261]));
}
_ = J.M(J.Get(J.Get(self, N.G, ref S[263]), N.platforms, ref S[264]), N.push, ref S[265], pf_71);
Val q_72 = J.O(L10, J.M(pos_56, N.clone, ref S[266]), J.M(J.M(pos_56, N.clone, ref S[267]), N.setY, ref S[268], (J.Yn(pos_56, ref S[269]) + (h_63 * 0.6d))), r_62, h_63, J.Get(S_61, N.lift, ref S[270]), J.Get(S_61, N.v, ref S[271]), J.Get(S_61, N.burn, ref S[272]), rise_58, ground_59, flame_68, halo_69, col_70, 0d, false, 0d, "main");
_ = J.M(J.Get(self, N.stacks, ref S[273]), N.push, ref S[274], q_72);
return q_72;
}
public static Val HotAir_22_ignite(Val self, Val q_74, Val how_75) { Val was_76 = J.Get(q_74, N.on, ref S[275]);
_ = J.Set(q_74, N.on, ref S[276], true);
_ = J.Set(q_74, N.t, ref S[278], J.Get(q_74, N.burn, ref S[277]));
_ = J.Set(q_74, N.stamp, ref S[279], 0d);
if (J.T(was_76)) { return default(Val);
}
_ = (J.N(J.Set(self, N.lit, ref S[281], J.N(J.Get(self, N.lit, ref S[280])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_audio.sfx_20((Val)("gust"), 0.5d);
_ = M_input.rumble_8(0.4d, 0.5d, 160d);
if (J.Eq(how_75, (Val)("foe"))) { _ = J.M(J.Get(self, N.G, ref S[282]), N.shake, ref S[283], 0.3d);
}
_ = M_fx.burst_22(J.Get(q_74, N.top, ref S[284]), J.O(L11, (30d + (J.Gn(q_74, N.r, ref S[285]) * 14d)), 16752704d, (6d + (J.Gn(q_74, N.r, ref S[286]) * 2d)), 0.9d, 0.6d, 6d));
return default(Val);
}
public static Val HotAir_22_out(Val self, Val q_77, Val stamped_78) { _ = J.Set(q_77, N.on, ref S[287], false);
_ = J.Set(q_77, N.stamp, ref S[288], 0d);
if (J.T(J.Get(q_77, N.foe, ref S[289]))) { _ = J.Set(J.Get(q_77, N.foe, ref S[291]), N.errand, ref S[292], Val.Null);
_ = J.Set(q_77, N.foe, ref S[293], Val.Null);
}
_ = M_audio.sfx_20((Val)("thud"), (J.T(stamped_78) ? 1d : 0.3d));
_ = M_fx.burst_22(J.Get(q_77, N.top, ref S[294]), J.O(L11, (J.T(stamped_78) ? 30d : 12d), 9079450d, 3d, 0.9d, 0.6d, 2d));
return default(Val);
}
public static Val HotAir_22_fireAt(Val self, Val pos_79, Val r_80) { Val lv_81 = J.Get(J.Get(self, N.G, ref S[295]), N.level, ref S[296]);
bool hit_82 = false;
{ Arr t29 = J.It(J.Get(self, N.stacks, ref S[297])); for (int it29 = 0; it29 < t29.n; it29++) { Val q_83 = t29.a[it29];
{ if ((((((J.Eq(J.Get(q_83, N.lv, ref S[298]), lv_81) && !(J.Eq(lv_81, (Val)("hush")) && J.T(J.Get(J.Get(J.Get(self, N.G, ref S[299]), N.hush, ref S[300]), N.night, ref S[301])))) && !J.T(J.Get(q_83, N.on, ref S[302]))) && (Lib.Hypot((J.Xn(J.Get(q_83, N.pos, ref S[310]), ref S[311]) - J.Xn(pos_79, ref S[312])), (J.Zn(J.Get(q_83, N.pos, ref S[313]), ref S[314]) - J.Zn(pos_79, ref S[315]))) < J.N(J.Add(J.Add(J.Get(q_83, N.r, ref S[316]), r_80), (Val)(0.5d))))) && (J.Yn(pos_79, ref S[320]) > ((J.Yn(J.Get(q_83, N.pos, ref S[321]), ref S[322]) - 0.6d) - J.N(r_80)))) && (J.Yn(pos_79, ref S[327]) < J.N(J.Add(J.Add(J.Add(J.Y(J.Get(q_83, N.pos, ref S[328]), ref S[329]), J.Get(q_83, N.h, ref S[330])), r_80), (Val)(0.5d)))))) { _ = J.M(self, N.ignite, ref S[331], q_83);
_ = (hit_82 = true);
}
} } }
return (Val)(hit_82);
}
public static Val HotAir_22_waterAt(Val self) { return (Val)(false);
}
public static Val HotAir_22_solidHit(Val self) { return (Val)(false);
}
public static Val HotAir_22_interact(Val self) { return Val.Null;
}
public static Val HotAir_22_gust(Val self) { return default(Val);
}
public static Val HotAir_22_targets(Val self, Val consider_84, Val wantFire_85) { if (J.T(wantFire_85)) { { Arr t30 = J.It(J.Get(self, N.stacks, ref S[332])); for (int it30 = 0; it30 < t30.n; it30++) { Val q_86 = t30.a[it30];
{ if ((J.Eq(J.Get(q_86, N.lv, ref S[333]), J.Get(J.Get(self, N.G, ref S[334]), N.level, ref S[335])) && !J.T(J.Get(q_86, N.on, ref S[336])))) { _ = J.C(consider_84, J.Get(q_86, N.top, ref S[337]), 0.12d);
}
} } }
}
return default(Val);
}
public static Val HotAir_22_update(Val self, Val dt_87) { Val G_88 = J.Get(self, N.G, ref S[338]);
if ((!J.Eq(J.Get(G_88, N.level, ref S[339]), (Val)("main")) && !J.Eq(J.Get(G_88, N.level, ref S[340]), (Val)("hush")))) { return default(Val);
}
Val pl_89 = J.Get(G_88, N.player, ref S[341]);
Val p_90 = J.Get(pl_89, N.pos, ref S[342]);
_ = J.Set(self, N.t, ref S[344], J.Add(J.Get(self, N.t, ref S[343]), dt_87));
if (J.Eq(J.Get(G_88, N.level, ref S[345]), (Val)("main"))) { _ = J.M(J.Get(self, N.flame, ref S[346]), N.update, ref S[347], dt_87, G_88);
}
if (((J.Eq(J.Get(self, N.stage, ref S[348]), (Val)(0d)) && J.T(J.Get(J.Get(G_88, N.state, ref S[349]), N.heart, ref S[350]))) && !J.T(J.Get(G_88, N.cut, ref S[351])))) { _ = J.M(self, N.settle, ref S[352]);
}
{ Arr t31 = J.It(J.Get(self, N.stacks, ref S[353])); for (int it31 = 0; it31 < t31.n; it31++) { Val q_91 = t31.a[it31];
{ if (!J.Eq(J.Get(q_91, N.lv, ref S[354]), J.Get(G_88, N.level, ref S[355]))) { continue;
}
if (((J.T(J.Get(q_91, N.thorns, ref S[356])) && !J.T(J.Get(q_91, N.on, ref S[357]))) && J.T(J.M(J.Get(G_88, N.brambles, ref S[358]), N.some, ref S[359], J.F1((_19, b_95) => (Val)(((J.Eq(J.Get(b_95, N.state, ref S[360]), (Val)(1d)) && !J.T(J.Get(b_95, N.group, ref S[361]))) && (Lib.Hypot((J.Xn(J.Get(b_95, N.pos, ref S[370]), ref S[371]) - J.Xn(J.Get(q_91, N.pos, ref S[372]), ref S[373])), (J.Zn(J.Get(b_95, N.pos, ref S[374]), ref S[375]) - J.Zn(J.Get(q_91, N.pos, ref S[376]), ref S[377]))) < 6d)))))))) { _ = J.M(self, N.ignite, ref S[378], q_91);
}
if (!J.T(J.Get(q_91, N.on, ref S[379]))) { if (J.T(J.Get(J.Get(q_91, N.col, ref S[380]), N.visible, ref S[381]))) { _ = J.Set(J.Get(q_91, N.col, ref S[383]), N.visible, ref S[384], false);
_ = J.M(J.Get(J.Get(q_91, N.flame, ref S[385]), N.scale, ref S[386]), N.setScalar, ref S[387], 0.01d);
_ = J.M(J.Get(J.Get(q_91, N.halo, ref S[388]), N.scale, ref S[389]), N.setScalar, ref S[390], 0.01d);
}
continue;
}
if ((!J.T(J.Get(q_91, N.ever, ref S[391])) && (J.Set(q_91, N.t, ref S[395], (J.N(J.Get(q_91, N.t, ref S[394])) - J.N(dt_87))) <= 0d))) { _ = J.M(self, N.@out, ref S[396], q_91);
continue;
}
double k_92 = (J.T(J.Get(q_91, N.ever, ref S[397])) ? 1d : Lib.Min(1d, (J.N(J.Get(q_91, N.t, ref S[398])) / 3d)));
double f_93 = ((1d + (Lib.Sin(((J.N(J.Get(self, N.t, ref S[399])) * 12d) + J.Xn(J.Get(q_91, N.pos, ref S[400]), ref S[401]))) * 0.12d)) * (0.55d + (0.45d * k_92)));
_ = J.M(J.Get(J.Get(q_91, N.flame, ref S[402]), N.scale, ref S[403]), N.set, ref S[404], ((J.Gn(q_91, N.r, ref S[405]) * 3.4d) * f_93), ((J.Gn(q_91, N.r, ref S[406]) * 5.2d) * f_93), 1d);
_ = J.M(J.Get(J.Get(q_91, N.halo, ref S[407]), N.scale, ref S[408]), N.setScalar, ref S[409], ((J.Gn(q_91, N.r, ref S[410]) * 7d) * f_93));
_ = J.Set(J.Get(q_91, N.col, ref S[412]), N.visible, ref S[413], true);
_ = J.Set(J.Get(J.Get(J.Get(J.Get(q_91, N.col, ref S[418]), N.material, ref S[419]), N.uniforms, ref S[420]), N.uA, ref S[421]), N.value, ref S[422], (1.5d * k_92));
double far_94 = Lib.Hypot((J.Xn(p_90, ref S[423]) - J.Xn(J.Get(q_91, N.pos, ref S[424]), ref S[425])), (J.Zn(p_90, ref S[426]) - J.Zn(J.Get(q_91, N.pos, ref S[427]), ref S[428])));
if ((far_94 > (J.T(J.Get(q_91, N.ever, ref S[430])) ? 70d : 110d))) { continue;
}
{ double i_96 = 0d;
for (; (i_96 < 2d); i_96++) { { if ((Lib.Random() < (J.N(dt_87) * (J.T(J.Get(q_91, N.ever, ref S[432])) ? 16d : 40d)))) { _ = M_fx.spawn_19(J.M(v_14, N.set, ref S[433], (J.Xn(J.Get(q_91, N.pos, ref S[434]), ref S[435]) + (((Lib.Random() - 0.5d) * J.Gn(q_91, N.r, ref S[436])) * 1.8d)), (J.Yn(J.Get(q_91, N.pos, ref S[437]), ref S[438]) + (J.N(J.Get(q_91, N.h, ref S[439])) * (0.3d + (Lib.Random() * 0.6d)))), (J.Zn(J.Get(q_91, N.pos, ref S[440]), ref S[441]) + (((Lib.Random() - 0.5d) * J.Gn(q_91, N.r, ref S[442])) * 1.8d))), J.O(L12, 0d, (4d + (Lib.Random() * 3d)), 0d), J.O(L13, ((Lib.Random() < 0.5d) ? 16738842d : 16760912d), 0.7d, (0.7d + (J.Gn(q_91, N.r, ref S[443]) * 0.35d))));
}
} } }
{ double i_97 = ((Lib.Random() < ((J.N(dt_87) * (J.T(J.Get(q_91, N.ever, ref S[445])) ? 45d : 90d)) * (0.25d + (0.75d * k_92)))) ? 2d : 0d);
for (; (i_97 > 0d); i_97--) { { double a_98 = (Lib.Random() * 6.283d);
double r_99 = ((Lib.Random() * J.N(J.Get(q_91, N.lift, ref S[446]))) * 0.8d);
_ = M_fx.spawn_19(J.M(v_14, N.set, ref S[447], (J.Xn(J.Get(q_91, N.pos, ref S[448]), ref S[449]) + (Lib.Cos(a_98) * r_99)), ((J.Yn(J.Get(q_91, N.pos, ref S[450]), ref S[451]) + (J.N(J.Get(q_91, N.h, ref S[452])) * 0.5d)) + (Lib.Random() * (J.Gn(q_91, N.rise, ref S[453]) - 3d))), (J.Zn(J.Get(q_91, N.pos, ref S[454]), ref S[455]) + (Lib.Sin(a_98) * r_99))), J.O(L12, ((-Lib.Sin(a_98)) * 1.4d), (J.N(J.Get(q_91, N.v, ref S[456])) * 0.6d), (Lib.Cos(a_98) * 1.4d)), J.O(L14, ((Lib.Random() < 0.5d) ? 16751162d : 16767120d), 0.8d, 0.42d, 0.3d));
} } }
if ((((((far_94 < J.N(J.Get(q_91, N.lift, ref S[458]))) && (J.Yn(p_90, ref S[462]) > (J.Yn(J.Get(q_91, N.pos, ref S[463]), ref S[464]) - 0.6d))) && (J.Yn(p_90, ref S[469]) < (J.Yn(J.Get(q_91, N.pos, ref S[470]), ref S[471]) + J.Gn(q_91, N.rise, ref S[472])))) && !J.T(J.Get(pl_89, N.pound, ref S[473]))) && !(J.T(J.Get(q_91, N.ever, ref S[474])) && (J.T(J.Get(pl_89, N.grounded, ref S[475])) || !J.T(J.Get(J.Get(M_input.input_9, N.held, ref S[476]), N.jump, ref S[477])))))) { _ = J.Set(pl_89, N.lift, ref S[480], Lib.Max(J.N(J.Get(pl_89, N.lift, ref S[478])), J.N(J.Get(q_91, N.v, ref S[479]))));
_ = J.Set(pl_89, N.airDodged, ref S[481], false);
_ = J.Set(pl_89, N.airDodges, ref S[482], 0d);
_ = J.Set(pl_89, N.gustJumped, ref S[483], false);
_ = J.Set(pl_89, N.longJ, ref S[484], false);
if (J.T(J.Get(pl_89, N.grounded, ref S[485]))) { _ = J.Set(J.Get(pl_89, N.vel, ref S[487]), N.y, ref S[488], 9d);
_ = J.Set(pl_89, N.grounded, ref S[489], false);
_ = J.Set(pl_89, N.standingOn, ref S[490], Val.Null);
_ = J.Set(pl_89, N.airT, ref S[491], 0.13d);
_ = M_audio.sfx_20((Val)("glide"), 1d);
}
_ = J.Set(pl_89, N.launched, ref S[492], true);
}
} } }
if (J.Eq(J.Get(G_88, N.level, ref S[493]), (Val)("main"))) { _ = J.M(self, N.foesUpdate, ref S[494], dt_87);
_ = J.M(self, N.finish, ref S[495], dt_87);
}
return default(Val);
}
public static Val HotAir_22_foesUpdate(Val self, Val dt_100) { Val G_101 = J.Get(self, N.G, ref S[496]);
{ Arr t37 = J.It(J.Get(self, N.foes, ref S[497])); for (int it37 = 0; it37 < t37.n; it37++) { Val g_102 = t37.a[it37];
{ if (!J.Eq(J.Get(g_102, N.rocket, ref S[498]), default(Val))) { if (J.T(J.Get(g_102, N.dead, ref S[499]))) { continue;
}
_ = J.Set(g_102, N.rocket, ref S[501], (J.N(J.Get(g_102, N.rocket, ref S[500])) - J.N(dt_100)));
{ double i_103 = 0d;
for (; (i_103 < 3d); i_103++) { { _ = M_fx.spawn_19(J.Get(g_102, N.pos, ref S[502]), J.O(L12, ((Lib.Random() - 0.5d) * 3d), (-2d), ((Lib.Random() - 0.5d) * 3d)), J.O(L13, (J.T(i_103) ? 16752704d : 16769168d), 0.6d, 0.6d));
} } }
_ = J.Set(J.Tmp(out Val t38, J.Get(J.Get(g_102, N.obj, ref S[503]), N.rotation, ref S[504])), N.x, ref S[506], (J.Xn(t38, ref S[505]) + (J.N(dt_100) * 16d)));
if ((J.N(J.Get(g_102, N.rocket, ref S[508])) <= 0d)) { _ = J.Set(g_102, N.reward, ref S[509], 5d);
_ = J.M(g_102, N.die, ref S[510], G_101, false);
}
continue;
}
if ((J.T(J.Get(g_102, N.dead, ref S[511])) || (J.N(J.Get(g_102, N.frozen, ref S[513])) > 0d))) { continue;
}
if (((J.Eq(J.Get(g_102, N.mode, ref S[514]), (Val)("lunge")) || (J.Eq(J.Get(g_102, N.mode, ref S[515]), (Val)("down")) && (J.N(J.M(J.Get(g_102, N.lunge, ref S[518]), N.length, ref S[519])) > 0.6d))) || (J.T(J.Get(g_102, N.air, ref S[520])) && (J.Gn(g_102, N.stun, ref S[522]) > 0d)))) { { Arr t39 = J.It(J.Get(self, N.stacks, ref S[523])); for (int it39 = 0; it39 < t39.n; it39++) { Val q_104 = t39.a[it39];
{ if (((J.T(J.Get(q_104, N.ground, ref S[524])) && (Lib.Hypot((J.Xn(J.Get(g_102, N.pos, ref S[534]), ref S[535]) - J.Xn(J.Get(q_104, N.pos, ref S[536]), ref S[537])), (J.Zn(J.Get(g_102, N.pos, ref S[538]), ref S[539]) - J.Zn(J.Get(q_104, N.pos, ref S[540]), ref S[541]))) < (J.Gn(q_104, N.r, ref S[542]) + 1.3d))) && (J.Yn(J.Get(g_102, N.pos, ref S[548]), ref S[549]) < J.N(J.Add(J.Add(J.Y(J.Get(q_104, N.pos, ref S[550]), ref S[551]), J.Get(q_104, N.h, ref S[552])), (Val)(0.6d)))))) { _ = J.M(self, N.ignite, ref S[553], q_104, "foe");
_ = J.M(g_102, N.letGo, ref S[554], G_101);
_ = J.Set(g_102, N.mode, ref S[555], "roam");
_ = J.Set(g_102, N.errand, ref S[556], Val.Null);
_ = J.Set(g_102, N.air, ref S[557], true);
_ = J.Set(g_102, N.stun, ref S[558], 9d);
_ = J.M(J.Get(g_102, N.vel, ref S[559]), N.set, ref S[560], 0d, 24d, 0d);
_ = J.Set(J.Get(g_102, N.pos, ref S[564]), N.x, ref S[565], J.X(J.Get(q_104, N.pos, ref S[562]), ref S[563]));
_ = J.Set(J.Get(g_102, N.pos, ref S[569]), N.z, ref S[570], J.Z(J.Get(q_104, N.pos, ref S[567]), ref S[568]));
_ = J.Set(J.Get(g_102, N.pos, ref S[575]), N.y, ref S[576], J.Add(J.Y(J.Get(q_104, N.pos, ref S[572]), ref S[573]), J.Get(q_104, N.h, ref S[574])));
_ = J.Set(g_102, N.rocket, ref S[577], 0.8d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
break;
}
} } }
}
} } }
{ Arr t43 = J.It(J.Get(self, N.stacks, ref S[578])); for (int it43 = 0; it43 < t43.n; it43++) { Val q_105 = t43.a[it43];
{ if (((!J.T(J.Get(q_105, N.on, ref S[579])) || !J.T(J.Get(q_105, N.ground, ref S[580]))) || J.T(J.Get(q_105, N.ever, ref S[581])))) { continue;
}
if ((J.T(J.Get(q_105, N.foe, ref S[582])) && (((J.T(J.Get(J.Get(q_105, N.foe, ref S[583]), N.dead, ref S[584])) || (J.Gn(J.Get(q_105, N.foe, ref S[587]), N.stun, ref S[588]) > 0d)) || !J.Eq(J.Get(J.Get(q_105, N.foe, ref S[589]), N.errand, ref S[590]), q_105)) || !J.Eq(J.Get(J.Get(q_105, N.foe, ref S[591]), N.rocket, ref S[592]), default(Val))))) { _ = J.Set(J.Get(q_105, N.foe, ref S[594]), N.errand, ref S[595], Val.Null);
_ = J.Set(q_105, N.foe, ref S[596], Val.Null);
_ = J.Set(q_105, N.stamp, ref S[597], 0d);
}
if ((!J.T(J.Get(q_105, N.foe, ref S[598])) && ((J.N(J.Get(q_105, N.burn, ref S[601])) - J.N(J.Get(q_105, N.t, ref S[602]))) > 1.5d))) { Val best_107 = Val.Null;
double bd_108 = 17d;
{ Arr t45 = J.It(J.Get(self, N.foes, ref S[603])); for (int it45 = 0; it45 < t45.n; it45++) { Val g_109 = t45.a[it45];
{ if (((((((J.T(J.Get(g_109, N.dead, ref S[604])) || J.T(J.Get(g_109, N.errand, ref S[605]))) || (J.Gn(g_109, N.stun, ref S[607]) > 0d)) || J.T(J.Get(g_109, N.air, ref S[608]))) || !J.Eq(J.Get(g_109, N.rocket, ref S[609]), default(Val))) || J.Eq(J.Get(G_101, N.gloomTurn, ref S[610]), g_109)) || J.Eq(J.Get(g_109, N.mode, ref S[611]), (Val)("down")))) { continue;
}
double d_110 = Lib.Hypot((J.Xn(J.Get(g_109, N.pos, ref S[612]), ref S[613]) - J.Xn(J.Get(q_105, N.pos, ref S[614]), ref S[615])), (J.Zn(J.Get(g_109, N.pos, ref S[616]), ref S[617]) - J.Zn(J.Get(q_105, N.pos, ref S[618]), ref S[619])));
if ((d_110 < bd_108)) { _ = (bd_108 = d_110);
_ = (best_107 = g_109);
}
} } }
if (J.T(best_107)) { _ = J.Set(q_105, N.foe, ref S[620], best_107);
_ = J.Set(best_107, N.errand, ref S[621], q_105);
_ = J.Set(best_107, N.hopT, ref S[622], 0.35d);
}
}
Val g_106 = J.Get(q_105, N.foe, ref S[623]);
if ((J.T(g_106) && (Lib.Hypot((J.Xn(J.Get(g_106, N.pos, ref S[633]), ref S[634]) - J.Xn(J.Get(q_105, N.pos, ref S[635]), ref S[636])), (J.Zn(J.Get(g_106, N.pos, ref S[637]), ref S[638]) - J.Zn(J.Get(q_105, N.pos, ref S[639]), ref S[640]))) < (J.Gn(q_105, N.r, ref S[641]) + 1.5d)))) { Val was_111 = J.Get(q_105, N.stamp, ref S[642]);
_ = J.Set(q_105, N.stamp, ref S[644], J.Add(J.Get(q_105, N.stamp, ref S[643]), dt_100));
if ((Math.Floor((J.N(was_111) / 0.4d)) != Math.Floor((J.N(J.Get(q_105, N.stamp, ref S[645])) / 0.4d)))) { _ = J.Set(g_106, N.hopT, ref S[646], 0.35d);
_ = M_audio.sfx_20((Val)("thud"), 0.5d);
_ = M_fx.burst_22(J.M(v_14, N.set, ref S[647], J.X(J.Get(q_105, N.pos, ref S[648]), ref S[649]), (J.Yn(J.Get(q_105, N.pos, ref S[650]), ref S[651]) + 0.5d), J.Z(J.Get(q_105, N.pos, ref S[652]), ref S[653])), J.O(L11, 8d, 10132136d, 3d, 0.6d, 0.5d, 1d));
}
if ((J.N(J.Get(q_105, N.stamp, ref S[655])) > 2d)) { _ = J.M(self, N.@out, ref S[656], q_105, true);
}
}
} } }
return default(Val);
}
public static Val HotAir_22_finish(Val self, Val dt_112) { Val G_113 = J.Get(self, N.G, ref S[657]);
Val S_114 = J.Get(G_113, N.state, ref S[658]);
Val pl_115 = J.Get(G_113, N.player, ref S[659]);
Val p_116 = J.Get(pl_115, N.pos, ref S[660]);
Val T_117 = J.Get(self, N.T, ref S[661]);
Val h_118 = J.Get(G_113, N.heart, ref S[662]);
if (J.Eq(J.Get(self, N.stage, ref S[663]), (Val)(3d))) { return default(Val);
}
if (J.Eq(J.Get(self, N.stage, ref S[664]), (Val)(0d))) { if (((((J.T(J.Get(S_114, N.heart, ref S[665])) || (Lib.Hypot((J.Xn(p_116, ref S[670]) - J.Xn(T_117, ref S[671])), (J.Zn(p_116, ref S[672]) - J.Zn(T_117, ref S[673]))) > 3.4d)) || (J.Yn(p_116, ref S[676]) < (J.N(J.Get(self, N.top, ref S[677])) - 0.6d))) || (J.Yn(p_116, ref S[680]) > J.N(J.Add(J.Get(self, N.top, ref S[681]), (Val)(4d))))) || !J.T(J.Get(pl_115, N.grounded, ref S[682])))) { return default(Val);
}
_ = J.Set(self, N.stage, ref S[683], 1d);
_ = J.M(J.Get(self, N.flame, ref S[684]), N.snuff, ref S[685]);
_ = J.Set(J.Get(self, N.beam, ref S[687]), N.visible, ref S[688], false);
_ = J.Set(J.Get(self, N.carry, ref S[690]), N.visible, ref S[691], true);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = M_input.rumble_8(0.7d, 0.7d, 400d);
_ = M_fx.burst_22(J.M(v_14, N.set, ref S[692], J.X(T_117, ref S[693]), J.Add(J.Get(self, N.top, ref S[694]), (Val)(2d)), J.Z(T_117, ref S[695])), J.O(L11, 90d, 16760928d, 9d, 1.3d, 0.6d, 4d));
_ = J.M(pl_115, N.oneShot, ref S[696], "Cheer", 1.4d);
_ = J.M(J.Get(G_113, N.ui, ref S[697]), N.banner, ref S[698], "you hold", "The last flame", "Now jump");
_ = J.M(J.Get(G_113, N.ui, ref S[699]), N.objective, ref S[700], "Take the flame down to the isle", 14d);
return default(Val);
}
_ = J.M(J.Get(J.Get(self, N.carry, ref S[701]), N.position, ref S[702]), N.set, ref S[703], J.X(p_116, ref S[704]), (J.Yn(p_116, ref S[705]) + 2.7d), J.Z(p_116, ref S[706]));
_ = J.M(J.Get(J.Get(self, N.carry, ref S[707]), N.scale, ref S[708]), N.setScalar, ref S[709], (3.2d * (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[710])) * 9d)) * 0.1d))));
if ((Lib.Random() < (J.N(dt_112) * 30d))) { _ = M_fx.spawn_19(J.Get(J.Get(self, N.carry, ref S[711]), N.position, ref S[712]), J.O(L12, 0d, 1.5d, 0d), J.O(L13, 16756816d, 0.8d, 0.4d));
}
if (((J.Eq(J.Get(self, N.stage, ref S[713]), (Val)(1d)) && !J.T(J.Get(pl_115, N.grounded, ref S[714]))) && ((J.Yn(p_116, ref S[717]) < (J.N(J.Get(self, N.top, ref S[718])) - 1.5d)) || (Lib.Hypot((J.Xn(p_116, ref S[724]) - J.Xn(T_117, ref S[725])), (J.Zn(p_116, ref S[726]) - J.Zn(T_117, ref S[727]))) > (J.Gn(TOWER_20, N.r, ref S[728]) + 2.5d))))) { _ = J.Set(self, N.stage, ref S[729], 2d);
_ = J.Set(self, N.w, ref S[730], 0d);
_ = J.Set(h_118, N.awake, ref S[731], true);
_ = J.Set(S_114, N.braziers, ref S[732], J.A(1d, 1d, 1d));
_ = J.M(h_118, N.setProgress, ref S[733], 3d);
_ = J.Set(S_114, N.heart, ref S[734], true);
_ = J.Set(self, N.glide, ref S[737], J.A(J.Get(G_113, N.glideMul, ref S[735]), J.Get(G_113, N.glideSpeedMul, ref S[736])));
_ = J.Set(G_113, N.glideMul, ref S[739], Lib.Min(0.6d, J.N((J.T(out Val t50, J.Get(G_113, N.glideMul, ref S[738])) ? t50 : (Val)(1d)))));
_ = J.Set(G_113, N.glideSpeedMul, ref S[741], Lib.Max(1.15d, J.N((J.T(out Val t51, J.Get(G_113, N.glideSpeedMul, ref S[740])) ? t51 : (Val)(1d)))));
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(J.Get(G_113, N.ui, ref S[742]), N.flash, ref S[743], 0.7d, "#fff3d0");
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(G_113, N.shake, ref S[744], 0.5d);
_ = M_fx.burst_22(J.M(J.M(v_14, N.copy, ref S[745], J.Get(h_118, N.pos, ref S[746])), N.setY, ref S[747], (J.Yn(J.Get(h_118, N.pos, ref S[748]), ref S[749]) + 5d)), J.O(L15, 140d, 16765562d, 16d, 1.8d, 0.8d));
_ = J.M(G_113, N.save, ref S[750]);
}
if (!J.Eq(J.Get(self, N.stage, ref S[751]), (Val)(2d))) { return default(Val);
}
if ((J.N(J.Get(self, N.w, ref S[753])) < 1d)) { _ = J.Set(self, N.w, ref S[755], Lib.Min(1d, J.N(J.Add(J.Get(self, N.w, ref S[754]), (Val)((J.N(dt_112) / 10d))))));
_ = J.Set(h_118, N.wave, ref S[757], (WAVE_19 * (1d - Math.Pow((1d - J.N(J.Get(self, N.w, ref S[756]))), 2d))));
{ Arr t52 = J.It(J.Get(self, N.foes, ref S[758])); for (int it52 = 0; it52 < t52.n; it52++) { Val g_119 = t52.a[it52];
{ if (((!J.T(J.Get(g_119, N.dead, ref S[759])) && J.Eq(J.Get(g_119, N.rocket, ref S[760]), default(Val))) && (J.N(J.M(J.Get(g_119, N.pos, ref S[765]), N.distanceTo, ref S[766], J.Get(h_118, N.pos, ref S[767]))) < J.N(J.Get(h_118, N.wave, ref S[768]))))) { _ = J.M(g_119, N.die, ref S[769], G_113, true);
}
} } }
{ Arr t53 = J.It(J.Get(self, N.stacks, ref S[770])); for (int it53 = 0; it53 < t53.n; it53++) { Val q_120 = t53.a[it53];
{ if (((J.Eq(J.Get(q_120, N.lv, ref S[771]), (Val)("main")) && !J.T(J.Get(q_120, N.ever, ref S[772]))) && (J.Eq(J.Get(self, N.w, ref S[773]), (Val)(1d)) || (Lib.Hypot((J.Xn(J.Get(q_120, N.pos, ref S[783]), ref S[784]) - J.Xn(J.Get(h_118, N.pos, ref S[785]), ref S[786])), (J.Zn(J.Get(q_120, N.pos, ref S[787]), ref S[788]) - J.Zn(J.Get(h_118, N.pos, ref S[789]), ref S[790]))) < J.N(J.Get(h_118, N.wave, ref S[791])))))) { _ = J.Set(q_120, N.ever, ref S[792], true);
if (!J.T(J.Get(q_120, N.on, ref S[793]))) { _ = J.M(self, N.ignite, ref S[794], q_120);
}
}
} } }
} else if ((J.T(J.Get(pl_115, N.grounded, ref S[795])) || (J.N(J.Set(self, N.w, ref S[799], J.Add(J.Get(self, N.w, ref S[798]), dt_112))) > 7d))) { _ = J.Set(self, N.stage, ref S[800], 3d);
_ = J.Set(self, N.landT, ref S[802], J.Get(self, N.t, ref S[801]));
_ = J.Set(J.Get(self, N.carry, ref S[804]), N.visible, ref S[805], false);
{ Val t55 = J.Get(self, N.glide, ref S[806]);
J.Set(G_113, N.glideMul, ref S[807], J.At(t55, 0d));
J.Set(G_113, N.glideSpeedMul, ref S[808], J.At(t55, 1d));
}
{ Arr t56 = J.It(J.Get(self, N.foes, ref S[809])); for (int it56 = 0; it56 < t56.n; it56++) { Val g_121 = t56.a[it56];
{ if (!J.T(J.Get(g_121, N.dead, ref S[810]))) { _ = J.M(g_121, N.die, ref S[811], G_113, true);
}
} } }
_ = M_fx.burst_22(J.Get(J.Get(self, N.carry, ref S[812]), N.position, ref S[813]), J.O(L11, 60d, 16760928d, 7d, 1.2d, 0.5d, 3d));
_ = J.M(J.Get(self, N.flame, ref S[814]), N.light, ref S[815], G_113, true);
_ = J.M(pl_115, N.oneShot, ref S[816], "Cheer", 1.6d);
_ = M_audio.sfx_20((Val)("fanfare"), 1d);
_ = J.M(G_113, N.onEmberfallAwake, ref S[817]);
}

return default(Val);
}
}
}
