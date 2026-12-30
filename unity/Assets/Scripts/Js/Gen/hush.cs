// Written by unity/tools/translate from src/hush.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_hush {
static readonly Site[] S = new Site[859];
static readonly Lit L0 = new Lit(N.vertexColors, N.side);
static readonly Lit L1 = new Lit(N.length);
static readonly Lit L2 = new Lit(N.bells, N.great);
static readonly Lit L3 = new Lit(N.bells, N.great, N.hit);
static readonly Lit L4 = new Lit(N.great, N.pos, N.ring);
static readonly Lit L5 = new Lit(N.home, N.col);
static readonly Lit L6 = new Lit(N.lv, N.c, N.need, N.lights);
static readonly Lit L7 = new Lit(N.color, N.emissive);
static readonly Lit L8 = new Lit(N.color);
static readonly Lit L9 = new Lit(N.map, N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L11 = new Lit(N.grounded, N.standingOn, N.launched, N.airT, N.coyote);
static readonly Lit L12 = new Lit(N.mesh, N.x, N.z, N.r, N.hit);
static readonly Lit L13 = new Lit(N.mesh, N.pos, N.vel, N.life);
static readonly Lit L14 = new Lit(N.x, N.z);
static readonly Lit L15 = new Lit(N.x, N.y, N.z);
static readonly Lit L16 = new Lit(N.color, N.life, N.size);
static readonly Lit L17 = new Lit(N.color, N.life, N.size, N.gravity);
public static Val v_19;
public static Val orbGeo_20;
public static Val ringGeo_21;
public static Val NEEDS_22;
public static Val TUNES_23;
public static double LIGHTS_24;
public static Val SENT_25;
public static readonly Cls Hush_26 = new Cls("Hush");
static Arr kept151;
static Arr kept152;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_19 = default(Val); orbGeo_20 = default(Val); ringGeo_21 = default(Val); NEEDS_22 = default(Val); TUNES_23 = default(Val); LIGHTS_24 = default(double); SENT_25 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_peal.Init();
M_glim.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_19 = (Val)new Three.Vector3();
orbGeo_20 = (Val)new Three.SphereGeometry(0.5d, 12d, 9d);
ringGeo_21 = (Val)new Three.TorusGeometry(1d, 0.035d, 5d, 48d);
NEEDS_22 = J.A(2d, 3d, 2d, 1d);
TUNES_23 = J.A(5d, 7d);
LIGHTS_24 = 70d;
SENT_25 = J.A(16751168d, 6996223d, 14678271d, 13146879d, 16767370d);
Hush_26.Setup((Val)M_entities.Gloomling_69);
Hush_26.ctor = (Fn)J.F1(Hush_26_ctor).o;
Hush_26.Getter(N.belfry, J.F0(Hush_26_get_belfry));
Hush_26.Method(N.build, J.F1(Hush_26_build));
Hush_26.Method(N.die, J.F0(Hush_26_die));
Hush_26.Method(N.pose, J.F0(Hush_26_pose));
Hush_26.Method(N.landed, J.F0(Hush_26_landed));
Hush_26.Method(N.freeze, J.F1(Hush_26_freeze));
Hush_26.Method(N.damage, J.F3(Hush_26_damage));
Hush_26.Method(N.hurtIt, J.F0(Hush_26_hurtIt));
Hush_26.Method(N.enter, J.F0(Hush_26_enter));
Hush_26.Method(N.nightfall, J.F0(Hush_26_nightfall));
Hush_26.Method(N.daybreak, J.F0(Hush_26_daybreak));
Hush_26.Method(N.end, J.F0(Hush_26_end));
Hush_26.Method(N.rung, J.F1(Hush_26_rung));
Hush_26.Method(N.reset, J.F1(Hush_26_reset));
Hush_26.Method(N.clear, J.F0(Hush_26_clear));
Hush_26.Method(N.ringOut, J.F0(Hush_26_ringOut));
Hush_26.Method(N.orb, J.F1(Hush_26_orb));
Hush_26.Method(N.update, J.F2(Hush_26_update));
Hush_26.Method(N.adds, J.F0(Hush_26_adds));
Hush_26.Method(N.shoot, J.F4(Hush_26_shoot));
Hush_26.Method(N.shots, J.F1(Hush_26_shots));
return default(Val);
}
public static Val Hush_26_ctor(Val self, Val G_27) { Val mat_29 = default(Val);
Val pos_28 = M_world.P_147((Val)("arena"), 0d, 0d, 0d);
_ = M_entities.Gloomling_69_ctor(self, pos_28, J.Get(G_27, N.scene, ref S[0]), "hush");
_ = J.Set(self, N.G, ref S[1], G_27);
_ = J.Set(self, N.scene, ref S[3], J.Get(G_27, N.scene, ref S[2]));
_ = J.Set(self, N.@base, ref S[5], J.M(pos_28, N.clone, ref S[4]));
_ = J.Set(self, N.boss, ref S[6], true);
_ = J.Set(self, N.fearless, ref S[7], true);
_ = J.Set(self, N.maxHp, ref S[9], J.Set(self, N.hp, ref S[8], 8d));
_ = J.Set(self, N.state, ref S[10], "sleep");
_ = J.Set(self, N.phase, ref S[11], 0d);
_ = J.Set(self, N.hits, ref S[12], 0d);
_ = J.Set(self, N.mode, ref S[13], "stalk");
_ = J.Set(self, N.mt, ref S[14], 2d);
_ = J.Set(self, N.orbT, ref S[15], 2d);
_ = J.Set(self, N.ringT, ref S[16], 5d);
_ = J.Set(self, N.addT, ref S[17], 6d);
_ = J.Set(self, N.orbs, ref S[18], J.A());
_ = J.Set(self, N.rings, ref S[19], J.A());
_ = J.Set(self, N.size, ref S[20], 1d);
_ = J.Set(self, N.sq, ref S[21], 1d);
_ = J.Set(self, N.safeT, ref S[22], 0d);
_ = J.Set(J.Tmp(out Val t1, J.Get(self, N.pos, ref S[23])), N.y, ref S[25], (J.Yn(t1, ref S[24]) + 7d));
_ = J.M(J.Get(J.Get(self, N.ice, ref S[26]), N.scale, ref S[27]), N.setScalar, ref S[28], 3.6d);
_ = J.Set(J.Get(J.Get(self, N.ice, ref S[31]), N.position, ref S[32]), N.y, ref S[33], 0d);
_ = J.Set(self, N.stacks, ref S[41], J.M(J.A(0.5d, 2.6d, 4.7d), N.map, ref S[34], J.F1((_2, a_33) => { Val q_34 = J.M(J.Get(G_27, N.hot, ref S[35]), N.stack, ref S[36], M_world.P_147((Val)("arena"), (Lib.Cos(J.N(a_33)) * 9.5d), (Lib.Sin(J.N(a_33)) * 9.5d), 0d), "l", 27d, true);
_ = J.Set(q_34, N.lv, ref S[37], "hush");
_ = J.Set(q_34, N.pf, ref S[40], J.At(J.Get(G_27, N.platforms, ref S[38]), (J.Len(J.Get(G_27, N.platforms, ref S[39])) - 1d)));
return q_34;
})));
mat_29 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, true, Three.DoubleSide)));
Val h_30 = M_world.P_147((Val)("hush"), 0d, 0d, 0d);
Val ring_31(double n_35, double r_36, double a0_37, double a1_38, double y0_39, double y1_40, Val c_41) => Lib.Array_from(J.O(L1, n_35), J.F2((_4, __42, i_43) => { double a_44 = (((a0_37 + (((a1_38 - a0_37) * J.N(i_43)) / (n_35 - 1d))) * Math.PI) / 180d);
return M_peal.makeBell_24(J.Get(G_27, N.scene, ref S[42]), mat_29, (Val)new Three.Vector3((J.Xn(c_41, ref S[43]) + (Lib.Cos(a_44) * r_36)), (y0_39 + (((y1_40 - y0_39) * J.N(i_43)) / (n_35 - 1d))), (J.Zn(c_41, ref S[44]) + (Lib.Sin(a_44) * r_36))), i_43, (Val)(""), (Val)(0d));
}));
_ = J.Set(self, N.climb, ref S[48], J.O(L2, ring_31(7d, 35d, 196d, 330d, (J.Yn(h_30, ref S[45]) + 9d), (J.Yn(J.Get(self, N.@base, ref S[46]), ref S[47]) + 7d), h_30), Val.Null));
_ = J.Set(self, N.sky, ref S[56], J.O(L3, ring_31(10d, 19d, 0d, (360d * 0.9d), (J.Yn(J.Get(self, N.@base, ref S[49]), ref S[50]) + 8d), (J.Yn(J.Get(self, N.@base, ref S[51]), ref S[52]) + 17d), J.Get(self, N.@base, ref S[53])), J.O(L4, true, J.Get(self, N.pos, ref S[54]), 0d), J.F1((_5, n_45) => J.M(self, N.rung, ref S[55], n_45))));
{ Arr t3 = J.It(J.Get(J.Get(self, N.sky, ref S[57]), N.bells, ref S[58])); for (int it3 = 0; it3 < t3.n; it3++) { Val b_46 = t3.a[it3];
{ _ = J.Set(J.Get(b_46, N.obj, ref S[60]), N.visible, ref S[61], false);
} } }
Val lights_32 = J.A();
{ double i_47 = 0d;
for (; (i_47 < 100d); i_47++) { { double a_48 = (i_47 * 2.39996d);
double r_49 = (5d + (Math.Sqrt((i_47 / 100d)) * (M_world.ARENA_R_83 - 7d)));
double x_50 = (J.Xn(J.Get(self, N.@base, ref S[62]), ref S[63]) + (Lib.Cos(a_48) * r_49));
double z_51 = (J.Zn(J.Get(self, N.@base, ref S[64]), ref S[65]) + (Lib.Sin(a_48) * r_49));
_ = J.M(lights_32, N.push, ref S[66], J.O(L5, (Val)new Three.Vector3(x_50, (M_world.groundAt_144(x_50, z_51, (J.Yn(J.Get(self, N.@base, ref S[67]), ref S[68]) + 3d)) + 1.1d), z_51), J.At(SENT_25, (i_47 % 5d))));
} } }
_ = J.Set(self, N.last, ref S[71], J.New((Val)M_glim.Glim_20, G_27, J.O(L6, "hush", J.M(J.Get(self, N.@base, ref S[69]), N.clone, ref S[70]), LIGHTS_24, lights_32)));
return default(Val);
}
public static Val Hush_26_get_belfry(Val self) { return ((J.T(J.Get(self, N.dead, ref S[72])) || J.Eq(J.Get(self, N.state, ref S[73]), (Val)("sleep"))) ? J.Get(self, N.climb, ref S[74]) : (J.Eq(J.Get(self, N.phase, ref S[75]), (Val)(2d)) ? J.Get(self, N.sky, ref S[76]) : Val.Null));
}
public static Val Hush_26_build(Val self, Val g_52) { _ = J.Set(self, N.body, ref S[77], (Val)new Three.Mesh(M_entities.sootGeo_59(2.6d, J.A(J.A(1.4d, 0.1d, 2.3d, 0.5d), J.A(3.5d, 0.55d, 1.7d, 0.45d), J.A(5.8d, 0.55d, 1.7d, 0.45d), J.A(2.6d, 0.95d, 1.2d, 0.4d), J.A(0.5d, 0.95d, 1.2d, 0.4d), J.A(4.7d, 0.9d, 1.4d, 0.4d)), 0.9d), M_entities.gloomMat_58(J.O(L7, 1840172d, 1379368d))));
_ = J.Set(J.Get(self, N.body, ref S[79]), N.castShadow, ref S[80], true);
_ = J.M(g_52, N.add, ref S[81], J.Get(self, N.body, ref S[82]));
_ = J.Set(self, N.core, ref S[83], (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.1d, 2d), (Val)new Three.MeshBasicMaterial(J.O(L8, 16765562d))));
_ = J.M(g_52, N.add, ref S[84], J.Get(self, N.core, ref S[85]));
_ = J.Set(self, N.coreGlow, ref S[86], M_fx.glowSprite_24((Val)(16760928d), 6d, 0.8d));
_ = J.M(J.Get(self, N.core, ref S[87]), N.add, ref S[88], J.Get(self, N.coreGlow, ref S[89]));
Val em_53 = (Val)new Three.MeshBasicMaterial(J.O(L8, 15920383d));
_ = J.Set(self, N.eyes, ref S[90], J.A());
{ Arr t6 = (kept151 ??= J.It(J.A((-1d), 1d))); for (int it6 = 0; it6 < t6.n; it6++) { Val s_54 = t6.a[it6];
{ Val e_55 = (Val)new Three.Mesh(M_entities.sulkEye_60(0.44d, s_54, 0.2d, 0.5d), em_53);
_ = J.M(J.Get(e_55, N.position, ref S[91]), N.set, ref S[92], (J.N(s_54) * 0.95d), 0.55d, 2.3d);
_ = J.M(g_52, N.add, ref S[93], e_55);
_ = J.M(J.Get(self, N.eyes, ref S[94]), N.push, ref S[95], e_55);
} } }
_ = J.Set(self, N.shroud, ref S[97], (Val)new Three.Sprite((Val)new Three.SpriteMaterial(J.O(L9, J.Get(M_fx.GLOW_15, N.tex, ref S[96]), 0d, true, 0.6d, false))));
_ = J.M(J.Get(J.Get(self, N.shroud, ref S[98]), N.scale, ref S[99]), N.setScalar, ref S[100], 13d);
_ = J.M(g_52, N.add, ref S[101], J.Get(self, N.shroud, ref S[102]));
return default(Val);
}
public static Val Hush_26_die(Val self) { return default(Val);
}
public static Val Hush_26_pose(Val self) { return default(Val);
}
public static Val Hush_26_landed(Val self) { return default(Val);
}
public static Val Hush_26_freeze(Val self, Val G_56) { if (((((J.Gn(self, N.wary, ref S[104]) > 0d) || !J.Eq(J.Get(self, N.phase, ref S[105]), (Val)(1d))) || !J.Eq(J.Get(self, N.state, ref S[106]), (Val)("fight"))) || (J.N(J.Get(self, N.frozen, ref S[108])) > 0d))) { return default(Val);
}
_ = J.Set(self, N.frozen, ref S[109], 5d);
_ = J.Set(self, N.soak, ref S[110], 0d);
_ = J.Set(J.Get(self, N.ice, ref S[112]), N.visible, ref S[113], true);
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = J.M(G_56, N.shake, ref S[114], 0.3d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[115]), J.O(L10, 60d, 14677759d, 9d, 0.8d, 0.6d));
return default(Val);
}
public static Val Hush_26_damage(Val self, Val n_57, Val from_58, Val G_59) { if ((J.T(J.Get(self, N.dead, ref S[116])) || !J.Eq(J.Get(self, N.state, ref S[117]), (Val)("fight")))) { return (Val)(false);
}
if ((J.Eq(J.Get(self, N.phase, ref S[118]), (Val)(1d)) && (J.N(J.Get(self, N.frozen, ref S[120])) > 0d))) { _ = J.Set(self, N.frozen, ref S[121], 0d);
_ = J.Set(J.Get(self, N.ice, ref S[123]), N.visible, ref S[124], false);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[125]), J.O(L10, 90d, 14677759d, 14d, 1d, 0.7d));
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = J.M(self, N.hurtIt, ref S[126]);
return (Val)(true);
}
if ((J.Gn(self, N.hitT, ref S[128]) <= 0d)) { _ = J.Set(self, N.hitT, ref S[129], 0.12d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = M_fx.burst_22(J.M(v_19, N.copy, ref S[130], J.Get(self, N.pos, ref S[131])), J.O(L10, 8d, 10127056d, 5d, 0.3d, 0.35d));
if (J.Eq(J.Get(self, N.phase, ref S[132]), (Val)(0d))) { _ = J.M(G_59, N.hintOnce, ref S[133], "hush-up", "It isn't paying you any attention. You'll need to get above it.", 5d);
}
}
return (Val)(false);
}
public static Val Hush_26_hurtIt(Val self) { Val G_60 = J.Get(self, N.G, ref S[134]);
_ = (J.N(J.Set(self, N.hits, ref S[136], J.Gn(self, N.hits, ref S[135]) + 1d)) - 1d);
_ = (J.N(J.Set(self, N.hp, ref S[138], J.Gn(self, N.hp, ref S[137]) - 1d)) + 1d);
_ = J.Set(self, N.hitT, ref S[139], 0.5d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(G_60, N.hitStop, ref S[140], 0.12d);
_ = J.M(G_60, N.slowMo, ref S[141], 0.25d);
_ = J.M(G_60, N.shake, ref S[142], 0.6d);
_ = M_input.rumble_8(1d, 0.8d, 350d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[143]), J.O(L10, 70d, 16765562d, 13d, 1d, 0.7d));
if (J.Eq(J.Get(self, N.phase, ref S[144]), (Val)(3d))) { _ = J.M(self, N.end, ref S[145]);
return default(Val);
}
if ((J.Gn(self, N.hits, ref S[148]) < J.N(J.GetK(NEEDS_22, J.Get(self, N.phase, ref S[149]))))) { _ = J.Set(self, N.mode, ref S[150], "stalk");
_ = J.Set(self, N.mt, ref S[152], (J.Eq(J.Get(self, N.phase, ref S[151]), (Val)(1d)) ? 0.5d : 2.4d));
_ = J.Set(self, N.wary, ref S[154], (1d + J.Gn(self, N.hits, ref S[153])));
_ = J.Set(self, N.ringT, ref S[155], 1.2d);
return default(Val);
}
_ = J.Set(self, N.hits, ref S[156], 0d);
_ = (J.N(J.Set(self, N.phase, ref S[158], J.N(J.Get(self, N.phase, ref S[157])) + 1d)) - 1d);
_ = J.M(self, N.enter, ref S[159]);
return default(Val);
}
public static Val Hush_26_enter(Val self) { Val G_61 = J.Get(self, N.G, ref S[160]);
_ = J.Set(self, N.mode, ref S[161], "stalk");
_ = J.Set(self, N.mt, ref S[162], 2.5d);
_ = J.Set(self, N.orbT, ref S[163], 3d);
_ = J.Set(self, N.ringT, ref S[164], 4d);
_ = J.Set(self, N.soak, ref S[167], J.Set(self, N.frozen, ref S[166], J.Set(self, N.wary, ref S[165], 0d)));
_ = J.Set(J.Get(self, N.ice, ref S[169]), N.visible, ref S[170], false);
_ = J.M(self, N.clear, ref S[171]);
{ Arr t10 = J.It(J.Get(J.Get(self, N.sky, ref S[172]), N.bells, ref S[173])); for (int it10 = 0; it10 < t10.n; it10++) { Val b_62 = t10.a[it10];
{ _ = J.Set(J.Get(b_62, N.obj, ref S[176]), N.visible, ref S[177], J.Eq(J.Get(self, N.phase, ref S[175]), (Val)(2d)));
} } }
_ = J.Set(J.Get(J.Get(self, N.sky, ref S[180]), N.great, ref S[181]), N.ring, ref S[182], 0d);
if (J.Eq(J.Get(self, N.phase, ref S[183]), (Val)(1d))) { _ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_61, N.shake, ref S[184], 0.7d);
}
if (J.Eq(J.Get(self, N.phase, ref S[185]), (Val)(2d))) { _ = M_audio.sfx_20((Val)("gust"), 1d);
{ Arr t13 = J.It(J.Get(J.Get(self, N.sky, ref S[186]), N.bells, ref S[187])); for (int it13 = 0; it13 < t13.n; it13++) { Val b_63 = t13.a[it13];
{ _ = M_fx.burst_22(J.Get(b_63, N.pos, ref S[188]), J.O(L10, 14d, 16769696d, 5d, 0.7d, 0.4d));
} } }
}
if (J.Eq(J.Get(self, N.phase, ref S[189]), (Val)(3d))) { _ = J.M(self, N.nightfall, ref S[190]);
}
return default(Val);
}
public static Val Hush_26_nightfall(Val self) { Val G_64 = J.Get(self, N.G, ref S[191]);
_ = J.Set(self, N.night, ref S[192], true);
_ = J.Set(self, N.nightT, ref S[193], 0d);
_ = J.Set(self, N.addT, ref S[194], 9d);
_ = J.Set(self, N.moor, ref S[197], (J.T(out Val t14, J.Get(self, N.moor, ref S[195])) ? t14 : J.Get(G_64, N.glim, ref S[196])));
_ = J.Set(G_64, N.glim, ref S[199], J.Get(self, N.last, ref S[198]));
_ = J.M(J.Get(self, N.last, ref S[200]), N.start, ref S[201], 3.2d);
{ Arr t15 = J.It(J.Get(self, N.stacks, ref S[202])); for (int it15 = 0; it15 < t15.n; it15++) { Val q_65 = t15.a[it15];
{ if (J.T(J.Get(q_65, N.on, ref S[203]))) { _ = J.M(J.Get(G_64, N.hot, ref S[204]), N.@out, ref S[205], q_65);
}
} } }
_ = M_audio.sfx_20((Val)("thunder"), 1d);
_ = J.M(J.Get(G_64, N.ui, ref S[206]), N.flash, ref S[207], 1.2d, "#05030c");
_ = J.M(G_64, N.shake, ref S[208], 0.8d);
_ = J.M(J.Get(G_64, N.ui, ref S[209]), N.banner, ref S[210], "", "It puts out every light", "");
return default(Val);
}
public static Val Hush_26_daybreak(Val self) { Val G_66 = J.Get(self, N.G, ref S[211]);
_ = J.Set(self, N.night, ref S[212], false);
if (J.T(J.Get(self, N.moor, ref S[213]))) { _ = J.M(J.Get(self, N.last, ref S[214]), N.boost, ref S[215], 0d, true);
_ = J.Set(G_66, N.glim, ref S[217], J.Get(self, N.moor, ref S[216]));
}
return default(Val);
}
public static Val Hush_26_end(Val self) { Val G_67 = J.Get(self, N.G, ref S[218]);
Val pl_68 = J.Get(G_67, N.player, ref S[219]);
_ = J.Set(self, N.dead, ref S[220], true);
_ = J.M(J.Get(self, N.last, ref S[221]), N.giveAll, ref S[222]);
_ = J.M(self, N.daybreak, ref S[223]);
_ = Lib.Object_assign(pl_68, J.O(L11, false, Val.Null, true, 0.1d, 0d));
_ = J.M(J.Get(pl_68, N.vel, ref S[224]), N.set, ref S[225], 0d, 20d, 0d);
_ = J.M(G_67, N.onHushDefeated, ref S[226], self);
return default(Val);
}
public static Val Hush_26_rung(Val self, Val n_69) { Val G_70 = J.Get(self, N.G, ref S[227]);
Val pl_71 = J.Get(G_70, N.player, ref S[228]);
_ = J.M(J.M(v_19, N.set, ref S[229], (J.Xn(J.Get(pl_71, N.pos, ref S[230]), ref S[231]) - J.Xn(J.Get(self, N.pos, ref S[232]), ref S[233])), 0d, (J.Zn(J.Get(pl_71, N.pos, ref S[234]), ref S[235]) - J.Zn(J.Get(self, N.pos, ref S[236]), ref S[237]))), N.normalize, ref S[238]);
_ = J.M(J.M(J.Get(pl_71, N.vel, ref S[239]), N.copy, ref S[240], v_19), N.multiplyScalar, ref S[241], 9d);
_ = J.M(J.Get(G_70, N.peal, ref S[242]), N.drop, ref S[243], 12d, 1d);
_ = J.Set(J.Get(J.Get(G_70, N.peal, ref S[246]), N.chain, ref S[247]), N.length, ref S[248], 0d);
if (J.Ge(n_69, J.At(TUNES_23, Lib.Min(1d, J.Gn(self, N.hits, ref S[250]))))) { _ = J.M(self, N.hurtIt, ref S[251]);
} else { _ = J.Set(self, N.hitT, ref S[252], 0.2d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(J.Get(G_70, N.ui, ref S[253]), N.hint, ref S[254], "It barely felt that. A longer tune would hit it harder.", 4d);
}
return default(Val);
}
public static Val Hush_26_reset(Val self, Val G_72) { if ((J.T(J.Get(self, N.dead, ref S[255])) || J.Eq(J.Get(self, N.state, ref S[256]), (Val)("sleep")))) { return default(Val);
}
_ = J.Set(self, N.state, ref S[257], "sleep");
_ = J.Set(self, N.hits, ref S[258], 0d);
_ = J.Set(self, N.hp, ref S[263], (J.Gn(self, N.maxHp, ref S[259]) - J.N(J.M(J.M(NEEDS_22, N.slice, ref S[260], 0d, J.Get(self, N.phase, ref S[261])), N.reduce, ref S[262], J.F2((_20, a_73, c_74) => J.Add(a_73, c_74)), 0d))));
_ = J.M(self, N.clear, ref S[264]);
_ = J.Set(self, N.frozen, ref S[266], J.Set(self, N.soak, ref S[265], 0d));
_ = J.Set(J.Get(self, N.ice, ref S[268]), N.visible, ref S[269], false);
{ Arr t18 = J.It(J.Get(J.Get(self, N.sky, ref S[270]), N.bells, ref S[271])); for (int it18 = 0; it18 < t18.n; it18++) { Val b_75 = t18.a[it18];
{ _ = J.Set(J.Get(b_75, N.obj, ref S[273]), N.visible, ref S[274], false);
} } }
if (J.T(J.Get(self, N.night, ref S[275]))) { _ = J.M(J.Get(self, N.last, ref S[276]), N.stop, ref S[277]);
_ = J.M(self, N.daybreak, ref S[278]);
}
return default(Val);
}
public static Val Hush_26_clear(Val self) { { Arr t20 = J.It(J.Get(self, N.orbs, ref S[279])); for (int it20 = 0; it20 < t20.n; it20++) { Val o_76 = t20.a[it20];
{ _ = J.M(J.Get(self, N.scene, ref S[280]), N.remove, ref S[281], J.Get(o_76, N.mesh, ref S[282]));
} } }
{ Arr t21 = J.It(J.Get(self, N.rings, ref S[283])); for (int it21 = 0; it21 < t21.n; it21++) { Val r_77 = t21.a[it21];
{ _ = J.M(J.Get(self, N.scene, ref S[284]), N.remove, ref S[285], J.Get(r_77, N.mesh, ref S[286]));
} } }
_ = J.Set(self, N.orbs, ref S[287], J.A());
_ = J.Set(self, N.rings, ref S[288], J.A());
return default(Val);
}
public static Val Hush_26_ringOut(Val self) { Val m_78 = (Val)new Three.Mesh(ringGeo_21, (Val)new Three.MeshBasicMaterial(J.O(L8, 9067760d)));
_ = J.Set(J.Get(m_78, N.rotation, ref S[290]), N.x, ref S[291], (Math.PI / 2d));
_ = J.M(J.Get(m_78, N.position, ref S[292]), N.set, ref S[293], J.X(J.Get(self, N.pos, ref S[294]), ref S[295]), (J.Yn(J.Get(self, N.@base, ref S[296]), ref S[297]) + 0.35d), J.Z(J.Get(self, N.pos, ref S[298]), ref S[299]));
_ = J.M(J.Get(self, N.scene, ref S[300]), N.add, ref S[301], m_78);
_ = J.M(J.Get(self, N.rings, ref S[302]), N.push, ref S[303], J.O(L12, m_78, J.X(J.Get(self, N.pos, ref S[304]), ref S[305]), J.Z(J.Get(self, N.pos, ref S[306]), ref S[307]), 1.5d, false));
_ = M_audio.sfx_20((Val)("terra"), 1d);
return default(Val);
}
public static Val Hush_26_orb(Val self, Val sp_79) { Val pl_80 = J.Get(J.Get(self, N.G, ref S[308]), N.player, ref S[309]);
Val m_81 = (Val)new Three.Mesh(orbGeo_20, (Val)new Three.MeshBasicMaterial(J.O(L8, 2758224d)));
_ = J.M(m_81, N.add, ref S[310], M_fx.glowSprite_24((Val)(9067760d), 3d, 0.7d));
_ = J.M(J.Get(self, N.scene, ref S[311]), N.add, ref S[312], m_81);
Val from_82 = J.M(J.Get(self, N.pos, ref S[313]), N.clone, ref S[314]);
Val to_83 = (Val)new Three.Vector3((J.Xn(J.Get(pl_80, N.pos, ref S[315]), ref S[316]) + (J.Xn(J.Get(pl_80, N.vel, ref S[317]), ref S[318]) * 0.4d)), (J.Yn(J.Get(pl_80, N.pos, ref S[319]), ref S[320]) + 1d), (J.Zn(J.Get(pl_80, N.pos, ref S[321]), ref S[322]) + (J.Zn(J.Get(pl_80, N.vel, ref S[323]), ref S[324]) * 0.4d)));
_ = J.M(J.Get(self, N.orbs, ref S[325]), N.push, ref S[326], J.O(L13, m_81, from_82, J.M(J.M(J.M(to_83, N.sub, ref S[327], from_82), N.normalize, ref S[328]), N.multiplyScalar, ref S[329], sp_79), 4d));
_ = M_audio.sfx_20((Val)("tide"), 0.6d);
return default(Val);
}
public static Val Hush_26_update(Val self, Val dt_84, Val G_85) { Val p_87 = default(Val);
if (J.T(J.Get(self, N.dead, ref S[330]))) { _ = J.M(J.Get(self, N.last, ref S[331]), N.update, ref S[332], dt_84);
return default(Val);
}
if (!J.Eq(J.Get(G_85, N.level, ref S[333]), (Val)("hush"))) { _ = J.M(self, N.reset, ref S[334], G_85);
return default(Val);
}
_ = J.Set(self, N.t, ref S[336], J.Add(J.Get(self, N.t, ref S[335]), dt_84));
_ = J.Set(self, N.hitT, ref S[338], (J.Gn(self, N.hitT, ref S[337]) - J.N(dt_84)));
Val pl_86 = J.Get(G_85, N.player, ref S[339]);
p_87 = J.Get(self, N.pos, ref S[340]);
Val b_88 = J.Get(self, N.@base, ref S[341]);
double dx_89 = (J.Xn(J.Get(pl_86, N.pos, ref S[342]), ref S[343]) - J.Xn(p_87, ref S[344]));
double dz_90 = (J.Zn(J.Get(pl_86, N.pos, ref S[345]), ref S[346]) - J.Zn(p_87, ref S[347]));
double d_91 = (J.T(out double t23, Lib.Hypot(dx_89, dz_90)) ? t23 : 1d);
double out_92 = Lib.Hypot((J.Xn(J.Get(pl_86, N.pos, ref S[348]), ref S[349]) - J.Xn(b_88, ref S[350])), (J.Zn(J.Get(pl_86, N.pos, ref S[351]), ref S[352]) - J.Zn(b_88, ref S[353])));
bool on_93 = ((out_92 < (M_world.ARENA_R_83 + 3d)) && (J.Yn(J.Get(pl_86, N.pos, ref S[357]), ref S[358]) > (J.Yn(b_88, ref S[359]) - 4d)));
bool awake_94 = (on_93 && !J.T(J.Get(G_85, N.peace, ref S[360])));
double soak_95 = J.Gn(self, N.soak, ref S[361]);
_ = J.M(J.Get(self, N.vel, ref S[362]), N.set, ref S[363], 0d, 0d, 0d);
_ = J.Set(self, N.air, ref S[364], false);
_ = J.Set(self, N.stun, ref S[365], 0d);
Val to_96(double x_100, double y_101, double z_102, double k_103) { _ = J.Set(p_87, N.x, ref S[368], (J.Xn(p_87, ref S[366]) + ((x_100 - J.Xn(p_87, ref S[367])) * Lib.Min(1d, (J.N(dt_84) * k_103)))));
_ = J.Set(p_87, N.y, ref S[371], (J.Yn(p_87, ref S[369]) + ((y_101 - J.Yn(p_87, ref S[370])) * Lib.Min(1d, (J.N(dt_84) * k_103)))));
_ = J.Set(p_87, N.z, ref S[374], (J.Zn(p_87, ref S[372]) + ((z_102 - J.Zn(p_87, ref S[373])) * Lib.Min(1d, (J.N(dt_84) * k_103)))));
return default(Val);
}
double spin_97 = Lib.Atan2(dx_89, dz_90);
double size_98 = 1d;
if (J.Eq(J.Get(self, N.state, ref S[375]), (Val)("sleep"))) { _ = to_96(J.Xn(b_88, ref S[376]), (J.Yn(b_88, ref S[377]) + 7d), J.Zn(b_88, ref S[378]), 2d);
if (((awake_94 && J.T(J.Get(pl_86, N.grounded, ref S[379]))) && !J.Eq(J.Get(G_85, N.mode, ref S[380]), (Val)("title")))) { _ = J.Set(self, N.state, ref S[381], "fight");
_ = J.M(G_85, N.onHushWakes, ref S[382], J.Get(self, N.phase, ref S[383]));
_ = J.M(self, N.enter, ref S[384]);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[385]), (Val)(0d))) { _ = to_96((J.Xn(b_88, ref S[386]) + (Lib.Cos((J.N(J.Get(self, N.t, ref S[387])) * 0.4d)) * 4d)), ((J.Yn(b_88, ref S[388]) + 9.5d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[389])) * 1.3d)) * 0.5d)), (J.Zn(b_88, ref S[390]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[391])) * 0.4d)) * 4d)), 2d);
_ = J.M(self, N.shoot, ref S[392], dt_84, awake_94, (2.4d - (J.Gn(self, N.hits, ref S[393]) * 0.6d)), 12d);
if ((J.Set(self, N.ringT, ref S[397], (J.N(J.Get(self, N.ringT, ref S[396])) - J.N(dt_84))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[399], (6d - J.Gn(self, N.hits, ref S[398])));
_ = J.M(self, N.ringOut, ref S[400]);
}
if ((((((J.Yn(J.Get(pl_86, N.vel, ref S[403]), ref S[404]) < 1d) && (d_91 < 3.7d)) && (J.Yn(J.Get(pl_86, N.pos, ref S[408]), ref S[409]) > (J.Yn(p_87, ref S[410]) + 0.4d))) && (J.Yn(J.Get(pl_86, N.pos, ref S[414]), ref S[415]) < (J.Yn(p_87, ref S[416]) + 4d))) && (J.Gn(self, N.hitT, ref S[418]) < 0.1d))) { _ = J.Set(pl_86, N.pound, ref S[419], 0d);
_ = J.M(J.Get(pl_86, N.vel, ref S[420]), N.set, ref S[421], ((dx_89 / d_91) * 7d), 17d, ((dz_90 / d_91) * 7d));
_ = J.Set(pl_86, N.launched, ref S[422], true);
_ = J.Set(pl_86, N.gliding, ref S[423], false);
_ = J.M(self, N.hurtIt, ref S[424]);
}
} else if (J.Eq(J.Get(self, N.phase, ref S[425]), (Val)(1d))) { double fl_104 = M_world.groundAt_144(J.Xn(p_87, ref S[426]), J.Zn(p_87, ref S[427]), (J.Yn(b_88, ref S[428]) + 4d));
double y_105 = (((fl_104 > (-100000000d)) ? fl_104 : J.Yn(b_88, ref S[429])) + 2.2d);
_ = J.Set(self, N.mt, ref S[431], (J.Gn(self, N.mt, ref S[430]) - J.N(dt_84)));
if ((J.N(J.Get(self, N.frozen, ref S[433])) > 0d)) { _ = J.Set(p_87, N.y, ref S[436], (J.Yn(p_87, ref S[434]) + ((y_105 - J.Yn(p_87, ref S[435])) * Lib.Min(1d, (J.N(dt_84) * 9d)))));
if ((J.Set(self, N.frozen, ref S[440], (J.N(J.Get(self, N.frozen, ref S[439])) - J.N(dt_84))) <= 0d)) { _ = J.Set(J.Get(self, N.ice, ref S[442]), N.visible, ref S[443], false);
_ = J.Set(self, N.mode, ref S[444], "stalk");
_ = J.Set(self, N.mt, ref S[445], 1.2d);
_ = M_audio.sfx_20((Val)("ice"), 1d);
}
_ = (spin_97 = J.Yn(J.Get(J.Get(self, N.obj, ref S[446]), N.rotation, ref S[447]), ref S[448]));
} else { if ((J.Gn(self, N.wary, ref S[450]) > 0d)) { _ = J.Set(self, N.soak, ref S[451], 0d);
}
double slow_106 = ((J.Gn(self, N.soak, ref S[453]) > 0d) ? 0.5d : 1d);
_ = J.Set(self, N.soak, ref S[455], Lib.Max(0d, (J.Gn(self, N.soak, ref S[454]) - J.N(dt_84))));
double sp_107 = 0d;
if (J.Eq(J.Get(self, N.mode, ref S[456]), (Val)("stalk"))) { _ = (sp_107 = 5.5d);
_ = J.Set(self, N.dir, ref S[457], J.O(L14, (dx_89 / d_91), (dz_90 / d_91)));
if ((J.Gn(self, N.mt, ref S[459]) <= 0d)) { _ = J.Set(self, N.mode, ref S[460], "tell");
_ = J.Set(self, N.mt, ref S[461], 0.85d);
_ = M_audio.sfx_20((Val)("growl"), 0.8d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[462]), (Val)("tell"))) { _ = (size_98 = (1.12d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[463])) * 40d)) * 0.05d)));
if ((J.Gn(self, N.mt, ref S[465]) > 0.18d)) { _ = J.Set(self, N.dir, ref S[466], J.O(L14, (dx_89 / d_91), (dz_90 / d_91)));
}
if ((J.Gn(self, N.mt, ref S[468]) <= 0d)) { _ = J.Set(self, N.mode, ref S[469], "charge");
_ = J.Set(self, N.mt, ref S[470], 1.5d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = J.M(G_85, N.shake, ref S[471], 0.2d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[472]), (Val)("charge"))) { _ = (sp_107 = 25d);
if ((Lib.Random() < (J.N(dt_84) * 50d))) { _ = M_fx.spawn_19(J.M(v_19, N.set, ref S[473], J.X(p_87, ref S[474]), (J.Yn(p_87, ref S[475]) - 1.6d), J.Z(p_87, ref S[476])), J.O(L15, 0d, 2d, 0d), J.O(L16, 9067760d, 0.5d, 0.8d));
}
Val c_110 = J.M(J.Get(G_85, N.arenaCover, ref S[477]), N.find, ref S[478], J.F1((_26, q_111) => (Val)((Lib.Hypot(((J.Xn(p_87, ref S[488]) + J.Xn(J.Get(self, N.dir, ref S[489]), ref S[490])) - J.Xn(q_111, ref S[491])), ((J.Zn(p_87, ref S[492]) + J.Zn(J.Get(self, N.dir, ref S[493]), ref S[494])) - J.Zn(q_111, ref S[495]))) < (J.Gn(q_111, N.r, ref S[496]) + 2d)))));
if ((J.T(c_110) || (J.Gn(self, N.mt, ref S[498]) <= 0d))) { _ = J.Set(self, N.wary, ref S[500], Lib.Max(0d, ((J.T(out double t25, J.Gn(self, N.wary, ref S[499])) ? t25 : 0d) - 1d)));
_ = J.Set(self, N.mode, ref S[501], "rest");
_ = J.Set(self, N.mt, ref S[503], (J.T(J.Get(self, N.wary, ref S[502])) ? 0.25d : (J.T(c_110) ? 2.6d : 1d)));
if (J.T(c_110)) { _ = M_audio.sfx_20((Val)("thud"), 1d);
_ = J.M(G_85, N.shake, ref S[504], 0.5d);
_ = J.Set(self, N.hitT, ref S[505], 0.2d);
}
}
} else if ((J.Gn(self, N.mt, ref S[507]) <= 0d)) { _ = J.Set(self, N.mode, ref S[508], "stalk");
_ = J.Set(self, N.mt, ref S[511], (J.T(J.Get(self, N.wary, ref S[509])) ? 0.2d : (1.8d - (J.Gn(self, N.hits, ref S[510]) * 0.4d))));
}



double nx_108 = (J.Xn(p_87, ref S[512]) + (((J.N((J.T(out Val t26, (J.NN(out Val t27, J.Get(self, N.dir, ref S[513])) ? J.X(t27, ref S[514]) : default(Val))) ? t26 : (Val)(0d))) * sp_107) * slow_106) * J.N(dt_84)));
double nz_109 = (J.Zn(p_87, ref S[515]) + (((J.N((J.T(out Val t28, (J.NN(out Val t29, J.Get(self, N.dir, ref S[516])) ? J.Z(t29, ref S[517]) : default(Val))) ? t28 : (Val)(0d))) * sp_107) * slow_106) * J.N(dt_84)));
if ((Lib.Hypot((nx_108 - J.Xn(b_88, ref S[520])), (nz_109 - J.Zn(b_88, ref S[521]))) < (M_world.ARENA_R_83 - 3d))) { _ = J.Set(p_87, N.x, ref S[522], nx_108);
_ = J.Set(p_87, N.z, ref S[523], nz_109);
} else if (J.Eq(J.Get(self, N.mode, ref S[524]), (Val)("charge"))) { _ = J.Set(self, N.wary, ref S[526], Lib.Max(0d, ((J.T(out double t30, J.Gn(self, N.wary, ref S[525])) ? t30 : 0d) - 1d)));
_ = J.Set(self, N.mode, ref S[527], "rest");
_ = J.Set(self, N.mt, ref S[529], (J.T(J.Get(self, N.wary, ref S[528])) ? 0.25d : 1d));
}

_ = J.Set(p_87, N.y, ref S[534], (J.Yn(p_87, ref S[530]) + (((y_105 + (J.Eq(J.Get(self, N.mode, ref S[531]), (Val)("stalk")) ? (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[532])) * 7d))) * 0.4d) : 0d)) - J.Yn(p_87, ref S[533])) * Lib.Min(1d, (J.N(dt_84) * 9d)))));
if ((((awake_94 && !J.Eq(J.Get(self, N.mode, ref S[535]), (Val)("rest"))) && (d_91 < 3d)) && (Math.Abs(((J.Yn(J.Get(pl_86, N.pos, ref S[539]), ref S[540]) - J.Yn(p_87, ref S[541])) + 1d)) < 2.8d))) { _ = J.M(pl_86, N.hurt, ref S[542], p_87, G_85);
}
if (((soak_95 > 0d) && (Lib.Random() < (J.N(dt_84) * 20d)))) { _ = M_fx.spawn_19(J.M(v_19, N.set, ref S[543], (J.Xn(p_87, ref S[544]) + ((Lib.Random() - 0.5d) * 4d)), (J.Yn(p_87, ref S[545]) + 1d), (J.Zn(p_87, ref S[546]) + ((Lib.Random() - 0.5d) * 4d))), J.O(L15, 0d, (-1d), 0d), J.O(L17, 9425151d, 0.5d, 0.4d, 9d));
}
}
} else if (J.Eq(J.Get(self, N.phase, ref S[547]), (Val)(2d))) { _ = to_96(J.Xn(b_88, ref S[548]), ((J.Yn(b_88, ref S[549]) + 21d) + (Lib.Sin(J.N(J.Get(self, N.t, ref S[550]))) * 0.7d)), J.Zn(b_88, ref S[551]), 2d);
_ = J.M(self, N.shoot, ref S[552], dt_84, (awake_94 && !J.T(J.Get(J.Get(G_85, N.peal, ref S[553]), N.zip, ref S[554]))), 3.2d, 14d);
if (((J.Set(self, N.ringT, ref S[558], (J.N(J.Get(self, N.ringT, ref S[557])) - J.N(dt_84))) <= 0d) && J.T(J.Get(pl_86, N.grounded, ref S[559])))) { _ = J.Set(self, N.ringT, ref S[560], 6d);
_ = J.M(self, N.ringOut, ref S[561]);
}
} else { _ = J.Set(self, N.nightT, ref S[563], J.Add(J.Get(self, N.nightT, ref S[562]), dt_84));
_ = (size_98 = 1.75d);
double y_112 = (J.Yn(b_88, ref S[564]) + 3.6d);
double sp_113 = Lib.Min(5.6d, (1d + (J.N(J.Get(self, N.nightT, ref S[565])) * 0.2d)));
Val g_114 = J.Get(self, N.last, ref S[566]);
Val big_115 = J.Get(g_114, N.comet, ref S[567]);
if ((J.N(J.Get(self, N.nightT, ref S[569])) > 3d)) { double s_116 = (J.T(big_115) ? (-3d) : sp_113);
double nx_117 = (J.Xn(p_87, ref S[570]) + (((dx_89 / d_91) * s_116) * J.N(dt_84)));
double nz_118 = (J.Zn(p_87, ref S[571]) + (((dz_90 / d_91) * s_116) * J.N(dt_84)));
if ((Lib.Hypot((nx_117 - J.Xn(b_88, ref S[574])), (nz_118 - J.Zn(b_88, ref S[575]))) < (M_world.ARENA_R_83 - 4d))) { _ = J.Set(p_87, N.x, ref S[576], nx_117);
_ = J.Set(p_87, N.z, ref S[577], nz_118);
}
}
_ = J.Set(p_87, N.y, ref S[580], (J.Yn(p_87, ref S[578]) + ((y_112 - J.Yn(p_87, ref S[579])) * Lib.Min(1d, (J.N(dt_84) * 3d)))));
if (J.T(big_115)) { _ = (size_98 = (1.45d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[581])) * 34d)) * 0.04d)));
}
if ((J.N(J.Get(self, N.nightT, ref S[583])) > 6d)) { _ = J.M(self, N.shoot, ref S[584], dt_84, (awake_94 && !J.T(big_115)), 4.2d, 11d);
}
if ((((J.N(J.Get(self, N.nightT, ref S[586])) > 4d) && (J.Set(self, N.addT, ref S[590], (J.Gn(self, N.addT, ref S[589]) - J.N(dt_84))) <= 0d)) && awake_94)) { _ = J.Set(self, N.addT, ref S[591], 14d);
_ = J.M(self, N.adds, ref S[592]);
}
if (((d_91 < 4.6d) && (Math.Abs(((J.Yn(J.Get(pl_86, N.pos, ref S[596]), ref S[597]) - J.Yn(p_87, ref S[598])) + 2.5d)) < 5.5d))) { if (J.T(big_115)) { _ = J.M(self, N.hurtIt, ref S[599]);
return default(Val);
}
if ((awake_94 && (J.N(J.Get(self, N.nightT, ref S[601])) > 3d))) { _ = J.M(pl_86, N.hurt, ref S[602], p_87, G_85);
}
}
}



if (!J.Eq(J.Get(self, N.phase, ref S[603]), (Val)(1d))) { _ = J.Set(self, N.soak, ref S[604], 0d);
}
if (((J.Eq(J.Get(self, N.state, ref S[605]), (Val)("fight")) && (J.Yn(J.Get(pl_86, N.pos, ref S[609]), ref S[610]) < (J.Yn(b_88, ref S[611]) - 7d))) && !J.T(J.Get(G_85, N.peace, ref S[612])))) { double k_119 = ((M_world.ARENA_R_83 - 6d) / (J.T(out double t33, out_92) ? t33 : 1d));
_ = J.M(pl_86, N.teleport, ref S[613], J.M(J.M(v_19, N.set, ref S[614], (J.Xn(b_88, ref S[615]) + ((J.Xn(J.Get(pl_86, N.pos, ref S[616]), ref S[617]) - J.Xn(b_88, ref S[618])) * k_119)), (J.Yn(b_88, ref S[619]) + 2d), (J.Zn(b_88, ref S[620]) + ((J.Zn(J.Get(pl_86, N.pos, ref S[621]), ref S[622]) - J.Zn(b_88, ref S[623])) * k_119))), N.clone, ref S[624]), J.Get(pl_86, N.yaw, ref S[625]));
_ = J.Set(pl_86, N.iframes, ref S[626], 0d);
_ = J.M(pl_86, N.hurt, ref S[627], p_87, G_85);
_ = J.M(J.Get(pl_86, N.vel, ref S[628]), N.set, ref S[629], 0d, 6d, 0d);
_ = J.M(J.Get(G_85, N.ui, ref S[630]), N.hint, ref S[631], "The wisps catch you.", 3d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
}
_ = J.Set(self, N.size, ref S[634], J.Add(J.Get(self, N.size, ref S[632]), (Val)(((size_98 - J.N(J.Get(self, N.size, ref S[633]))) * Lib.Min(1d, (J.N(dt_84) * 6d))))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[635]), N.scale, ref S[636]), N.setScalar, ref S[637], J.Get(self, N.size, ref S[638]));
_ = J.Set(J.Get(J.Get(self, N.core, ref S[643]), N.position, ref S[644]), N.y, ref S[645], (J.Eq(J.Get(self, N.phase, ref S[641]), (Val)(0d)) ? 2.25d : (J.Eq(J.Get(self, N.phase, ref S[642]), (Val)(2d)) ? (-2.2d) : 0d)));
_ = J.Set(J.Get(self, N.core, ref S[651]), N.visible, ref S[652], ((J.Eq(J.Get(self, N.phase, ref S[647]), (Val)(0d)) || J.Eq(J.Get(self, N.phase, ref S[648]), (Val)(2d))) || (J.Gn(self, N.hitT, ref S[650]) > 0d)));
_ = J.M(J.Get(J.Get(self, N.core, ref S[653]), N.scale, ref S[654]), N.setScalar, ref S[655], (0.75d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[656])) * 6d)) * 0.08d)));
_ = J.Set(J.Get(self, N.body, ref S[661]), N.visible, ref S[662], !((J.Gn(self, N.hitT, ref S[659]) > 0.1d) && J.T((Math.Floor((J.N(J.Get(self, N.t, ref S[660])) * 24d)) % 2d))));
Val L_99 = J.Get(J.Get(self, N.sky, ref S[663]), N.great, ref S[664]);
_ = J.Set(L_99, N.ring, ref S[666], Lib.Max(0d, (J.N(J.Get(L_99, N.ring, ref S[665])) - J.N(dt_84))));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[667]), N.position, ref S[668]), N.copy, ref S[669], p_87);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[672]), N.rotation, ref S[673]), N.y, ref S[674], spin_97);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[682]), N.rotation, ref S[683]), N.x, ref S[684], ((J.Eq(J.Get(self, N.mode, ref S[677]), (Val)("charge")) && J.Eq(J.Get(self, N.phase, ref S[678]), (Val)(1d))) ? (J.Xn(J.Get(J.Get(self, N.body, ref S[679]), N.rotation, ref S[680]), ref S[681]) + (J.N(dt_84) * 14d)) : 0d));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[685]), N.material, ref S[686]), N.emissive, ref S[687]), N.setHex, ref S[688], ((J.Gn(self, N.hitT, ref S[690]) > 0d) ? 9071312d : ((soak_95 > 0d) ? 1854080d : ((J.Eq(J.Get(self, N.mode, ref S[691]), (Val)("tell")) && J.Eq(J.Get(self, N.phase, ref S[692]), (Val)(1d))) ? 6957664d : 1379368d))));
_ = J.M(J.Get(self, N.last, ref S[693]), N.update, ref S[694], dt_84);
_ = J.M(self, N.shots, ref S[695], dt_84);
return default(Val);
}
public static Val Hush_26_adds(Val self) { Val G_120 = J.Get(self, N.G, ref S[696]);
double n_121 = J.Len(J.M(J.Get(G_120, N.gloomlings, ref S[697]), N.filter, ref S[698], J.F1((_28, g_122) => (J.T(out Val t40, J.Get(g_122, N.add, ref S[699])) ? (Val)(!J.T(J.Get(g_122, N.dead, ref S[700]))) : t40))));
if ((n_121 > 3d)) { return default(Val);
}
{ Arr t41 = (kept152 ??= J.It(J.A((-1d), 1d))); for (int it41 = 0; it41 < t41.n; it41++) { Val s_123 = t41.a[it41];
{ Val q_124 = M_world.P_147((Val)("arena"), (J.N(s_123) * 9d), (7d * J.N(s_123)), 0d);
Val a_125 = ((Lib.Random() < 0.25d) ? J.New((Val)M_entities.Gloomwing_81, q_124, J.Get(self, N.scene, ref S[701]), "hush") : J.New((Val)M_entities.Gloomling_69, q_124, J.Get(self, N.scene, ref S[702]), "hush"));
_ = J.Set(a_125, N.add, ref S[703], true);
_ = J.Set(a_125, N.reward, ref S[704], 2d);
_ = J.Set(a_125, N.need, ref S[705], 12d);
_ = J.Set(a_125, N.lights, ref S[706], J.A());
_ = J.M(J.Get(J.Get(self, N.last, ref S[707]), N.foes, ref S[708]), N.push, ref S[709], a_125);
_ = J.M(J.Get(G_120, N.gloomlings, ref S[710]), N.push, ref S[711], a_125);
_ = M_fx.burst_22(J.M(J.M(J.Get(a_125, N.pos, ref S[712]), N.clone, ref S[713]), N.setY, ref S[714], (J.Yn(J.Get(a_125, N.pos, ref S[715]), ref S[716]) + 1d)), J.O(L10, 16d, 6967216d, 4d, 0.6d, 0.5d));
} } }
return default(Val);
}
public static Val Hush_26_shoot(Val self, Val dt_126, Val ok_127, Val every_128, Val sp_129) { if (((J.Set(self, N.orbT, ref S[720], (J.N(J.Get(self, N.orbT, ref S[719])) - J.N(dt_126))) <= 0d) && J.T(ok_127))) { _ = J.Set(self, N.orbT, ref S[721], every_128);
_ = J.M(self, N.orb, ref S[722], sp_129);
}
return default(Val);
}
public static Val Hush_26_shots(Val self, Val dt_130) { Val G_131 = J.Get(self, N.G, ref S[723]);
Val pl_132 = J.Get(G_131, N.player, ref S[724]);
Val b_133 = J.Get(self, N.@base, ref S[725]);
{ double i_134 = (J.Len(J.Get(self, N.orbs, ref S[726])) - 1d);
for (; (i_134 >= 0d); i_134--) { { Val o_135 = default(Val);
o_135 = J.At(J.Get(self, N.orbs, ref S[727]), i_134);
_ = J.Set(o_135, N.life, ref S[729], (J.Gn(o_135, N.life, ref S[728]) - J.N(dt_130)));
_ = J.M(J.Get(o_135, N.pos, ref S[730]), N.addScaledVector, ref S[731], J.Get(o_135, N.vel, ref S[732]), dt_130);
_ = J.M(J.Get(J.Get(o_135, N.mesh, ref S[733]), N.position, ref S[734]), N.copy, ref S[735], J.Get(o_135, N.pos, ref S[736]));
if ((Lib.Random() < (J.N(dt_130) * 30d))) { _ = M_fx.spawn_19(J.Get(o_135, N.pos, ref S[737]), J.O(L15, 0d, 0.5d, 0d), J.O(L16, 9067760d, 0.4d, 0.4d));
}
bool hitP_136 = (!J.T(J.Get(G_131, N.peace, ref S[738])) && (J.N(J.M(J.Get(o_135, N.pos, ref S[748]), N.distanceTo, ref S[749], J.M(v_19, N.set, ref S[750], J.X(J.Get(pl_132, N.pos, ref S[751]), ref S[752]), (J.Yn(J.Get(pl_132, N.pos, ref S[753]), ref S[754]) + 1d), J.Z(J.Get(pl_132, N.pos, ref S[755]), ref S[756])))) < 1.35d));
if (hitP_136) { _ = J.M(pl_132, N.hurt, ref S[757], J.Get(o_135, N.pos, ref S[758]), G_131);
}
Val blocked_137 = J.M(J.Get(G_131, N.platforms, ref S[759]), N.some, ref S[760], J.F1((_31, c_138) => (J.T(out Val t42, (J.T(out Val t43, (J.T(out Val t44, (J.T(out Val t45, J.Get(c_138, N.solid, ref S[761])) ? (Val)(!J.Eq(J.Get(c_138, N.@base, ref S[762]), default(Val))) : t45)) ? (Val)((J.Yn(J.Get(o_135, N.pos, ref S[766]), ref S[767]) < J.N(J.Add(J.Get(c_138, N.top, ref S[768]), (Val)(0.3d))))) : t44)) ? (Val)((J.Yn(J.Get(o_135, N.pos, ref S[772]), ref S[773]) > (J.N(J.Get(c_138, N.@base, ref S[774])) - 0.5d))) : t43)) ? (Val)(((Math.Pow((J.Xn(J.Get(o_135, N.pos, ref S[782]), ref S[783]) - J.Xn(c_138, ref S[784])), 2d) + Math.Pow((J.Zn(J.Get(o_135, N.pos, ref S[785]), ref S[786]) - J.Zn(c_138, ref S[787])), 2d)) < Math.Pow((J.Gn(c_138, N.r, ref S[788]) + 0.3d), 2d))) : t42)));
if ((((hitP_136 || J.T(blocked_137)) || (J.Gn(o_135, N.life, ref S[790]) <= 0d)) || (J.Yn(J.Get(o_135, N.pos, ref S[799]), ref S[800]) < (M_world.groundAt_144(J.Xn(J.Get(o_135, N.pos, ref S[801]), ref S[802]), J.Zn(J.Get(o_135, N.pos, ref S[803]), ref S[804]), (J.Yn(J.Get(o_135, N.pos, ref S[805]), ref S[806]) + 2d)) + 0.2d)))) { _ = M_fx.burst_22(J.Get(o_135, N.pos, ref S[807]), J.O(L10, 14d, 9067760d, 5d, 0.5d, 0.45d));
_ = J.M(J.Get(self, N.scene, ref S[808]), N.remove, ref S[809], J.Get(o_135, N.mesh, ref S[810]));
_ = J.M(J.Get(self, N.orbs, ref S[811]), N.splice, ref S[812], i_134, 1d);
}
} } }
{ double i_139 = (J.Len(J.Get(self, N.rings, ref S[813])) - 1d);
for (; (i_139 >= 0d); i_139--) { { Val r_140 = J.At(J.Get(self, N.rings, ref S[814]), i_139);
_ = J.Set(r_140, N.r, ref S[816], (J.Gn(r_140, N.r, ref S[815]) + (9d * J.N(dt_130))));
_ = J.M(J.Get(J.Get(r_140, N.mesh, ref S[817]), N.scale, ref S[818]), N.set, ref S[819], J.Get(r_140, N.r, ref S[820]), J.Get(r_140, N.r, ref S[821]), 6d);
if (((((!J.T(J.Get(G_131, N.peace, ref S[822])) && !J.T(J.Get(r_140, N.hit, ref S[823]))) && (Math.Abs((Lib.Hypot((J.Xn(J.Get(pl_132, N.pos, ref S[831]), ref S[832]) - J.Xn(r_140, ref S[833])), (J.Zn(J.Get(pl_132, N.pos, ref S[834]), ref S[835]) - J.Zn(r_140, ref S[836]))) - J.Gn(r_140, N.r, ref S[837]))) < 0.8d)) && (J.Yn(J.Get(pl_132, N.pos, ref S[841]), ref S[842]) < (J.Yn(b_133, ref S[843]) + 1.1d))) && (Math.Abs((J.Yn(J.Get(pl_132, N.pos, ref S[847]), ref S[848]) - J.Yn(b_133, ref S[849]))) < 3d))) { _ = J.Set(r_140, N.hit, ref S[850], true);
_ = J.M(pl_132, N.hurt, ref S[851], b_133, G_131);
}
if ((J.Gn(r_140, N.r, ref S[853]) > (M_world.ARENA_R_83 + 4d))) { _ = J.M(J.Get(self, N.scene, ref S[854]), N.remove, ref S[855], J.Get(r_140, N.mesh, ref S[856]));
_ = J.M(J.Get(self, N.rings, ref S[857]), N.splice, ref S[858], i_139, 1d);
}
} } }
return default(Val);
}
}
}
