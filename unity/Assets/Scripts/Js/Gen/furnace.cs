// Written by unity/tools/translate from src/furnace.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_furnace {
static readonly Site[] S = new Site[912];
static readonly Lit L0 = new Lit(N.fist, N.both);
static readonly Lit L1 = new Lit(N.color, N.transparent, N.opacity, N.side, N.depthWrite);
static readonly Lit L2 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L3 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L7 = new Lit(N.m, N.t);
static readonly Lit L8 = new Lit(N.o, N.t);
static readonly Lit L9 = new Lit(N.x, N.y, N.z);
static readonly Lit L10 = new Lit(N.color, N.life, N.size);
public static Val v_12;
public static Val v2_13;
public static double HP_14;
public static double SZ_15;
public static double RING_V_16;
public static double RING_R_17;
public static Val discGeo_18;
public static Val rimGeo_19;
public static Val waveGeo_20;
public static Val REACH_21;
public static readonly Cls Furnace_22 = new Cls("Furnace");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_12 = default(Val); v2_13 = default(Val); HP_14 = default(double); SZ_15 = default(double); RING_V_16 = default(double); RING_R_17 = default(double); discGeo_18 = default(Val); rimGeo_19 = default(Val); waveGeo_20 = default(Val); REACH_21 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_levels.Init();
M_entities.Init();
M_shapes.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_12 = (Val)new Three.Vector3();
v2_13 = (Val)new Three.Vector3();
HP_14 = 100d;
SZ_15 = 0.9d;
RING_V_16 = 10d;
RING_R_17 = 13d;
discGeo_18 = J.M((Val)new Three.CircleGeometry(1d, 28d), N.rotateX, ref S[0], ((-Math.PI) / 2d));
rimGeo_19 = J.M((Val)new Three.RingGeometry(0.9d, 1d, 40d), N.rotateX, ref S[1], ((-Math.PI) / 2d));
waveGeo_20 = J.M((Val)new Three.RingGeometry(0.86d, 1d, 56d), N.rotateX, ref S[2], ((-Math.PI) / 2d));
REACH_21 = J.O(L0, 5.4d, 4.2d);
Furnace_22.Setup((Val)M_entities.Gloomling_79);
Furnace_22.ctor = (Fn)J.F4(Furnace_22_ctor).o;
Furnace_22.Method(N.keep, J.F1(Furnace_22_keep));
Furnace_22.Method(N.disc, J.F3(Furnace_22_disc));
Furnace_22.Method(N.build, J.F1(Furnace_22_build));
Furnace_22.Getter(N.openNow, J.F0(Furnace_22_get_openNow));
Furnace_22.Method(N.damage, J.F5(Furnace_22_damage));
Furnace_22.Method(N.ignite, J.F0(Furnace_22_ignite));
Furnace_22.Method(N.freeze, J.F1(Furnace_22_freeze));
Furnace_22.Method(N.blown, J.F1(Furnace_22_blown));
Furnace_22.Method(N.pound, J.F0(Furnace_22_pound));
Furnace_22.Method(N.drink, J.F1(Furnace_22_drink));
Furnace_22.Method(N.stagger, J.F3(Furnace_22_stagger));
Furnace_22.Method(N.clear, J.F0(Furnace_22_clear));
Furnace_22.Method(N.roar, J.F1(Furnace_22_roar));
Furnace_22.Method(N.beat, J.F1(Furnace_22_beat));
Furnace_22.Method(N.relight, J.F1(Furnace_22_relight));
Furnace_22.Method(N.stand, J.F0(Furnace_22_stand));
Furnace_22.Method(N.settle, J.F0(Furnace_22_settle));
Furnace_22.Method(N.tidy, J.F0(Furnace_22_tidy));
Furnace_22.Method(N.hurtAt, J.F5(Furnace_22_hurtAt));
Furnace_22.Method(N.point, J.F3(Furnace_22_point));
Furnace_22.Method(N.pick, J.F2(Furnace_22_pick));
Furnace_22.Method(N.begin, J.F2(Furnace_22_begin));
Furnace_22.Method(N.slam, J.F4(Furnace_22_slam));
Furnace_22.Method(N.wave, J.F3(Furnace_22_wave));
Furnace_22.Method(N.spit, J.F1(Furnace_22_spit));
Furnace_22.Method(N.scorch, J.F2(Furnace_22_scorch));
Furnace_22.Method(N.drop, J.F1(Furnace_22_drop));
Furnace_22.Method(N.think, J.F2(Furnace_22_think));
Furnace_22.Method(N.apart, J.F0(Furnace_22_apart));
Furnace_22.Method(N.update, J.F2(Furnace_22_update));
Furnace_22.Method(N.pose, J.F1(Furnace_22_pose));
return default(Val);
}
public static Val Furnace_22_ctor(Val self, Val pos_23, Val scene_24, Val isle_25, Val name_26) { _ = M_entities.Gloomling_79_ctor(self, pos_23, scene_24, isle_25);
_ = J.Set(self, N.scene, ref S[3], scene_24);
_ = J.Set(self, N.name, ref S[4], name_26);
_ = J.Set(self, N.sub, ref S[5], "Nobody's fed it in a very long time");
_ = J.Set(self, N.hp, ref S[7], J.Set(self, N.maxHp, ref S[6], HP_14));
_ = J.Set(self, N.girth, ref S[8], 1.9d);
_ = J.Set(self, N.tall, ref S[9], 5d);
_ = J.Set(self, N.mid, ref S[10], 2.6d);
_ = J.Set(self, N.reward, ref S[11], 20d);
_ = J.Set(self, N.fearless, ref S[16], J.Set(self, N.chief, ref S[15], J.Set(self, N.poise, ref S[14], J.Set(self, N.fireproof, ref S[13], J.Set(self, N.wetHurts, ref S[12], true)))));
_ = J.Set(self, N.camOut, ref S[17], 5d);
_ = J.Set(self, N.mode, ref S[18], "sit");
_ = J.Set(self, N.round, ref S[19], 0d);
_ = J.Set(self, N.atkCd, ref S[20], 1d);
_ = J.Set(self, N.att, ref S[21], "");
_ = J.Set(self, N.n, ref S[22], 0d);
_ = J.Set(self, N.left, ref S[23], 0d);
_ = J.Set(self, N.helpers, ref S[24], J.A());
_ = J.Set(self, N.pools, ref S[25], J.A());
_ = J.Set(self, N.marks, ref S[26], J.A());
_ = J.Set(self, N.aimAt, ref S[28], J.M(pos_23, N.clone, ref S[27]));
_ = J.Set(self, N.ringR, ref S[29], 99d);
_ = J.Set(self, N.awake, ref S[30], false);
_ = J.Set(self, N.calm, ref S[31], false);
_ = J.Set(self, N.ring, ref S[32], (Val)new Three.Mesh(waveGeo_20, (Val)new Three.MeshBasicMaterial(J.O(L1, 16756832d, true, 0.8d, Three.DoubleSide, false))));
_ = J.Set(J.Get(self, N.ring, ref S[34]), N.visible, ref S[35], false);
_ = J.M(self, N.keep, ref S[36], J.Get(self, N.ring, ref S[37]));
_ = J.Set(self, N.mark, ref S[39], J.M(self, N.disc, ref S[38], 16734752d, 0.3d));
_ = J.Set(self, N.rim, ref S[41], J.M(self, N.disc, ref S[40], 16760944d, 0.8d, rimGeo_19));
_ = J.Set(J.Get(self, N.mark, ref S[46]), N.visible, ref S[47], J.Set(J.Get(self, N.rim, ref S[44]), N.visible, ref S[45], false));
return default(Val);
}
public static Val Furnace_22_keep(Val self, Val m_27) { _ = J.Set(J.Get(m_27, N.userData, ref S[52]), N.level, ref S[53], J.Get(J.Get(J.Get(self, N.obj, ref S[49]), N.userData, ref S[50]), N.level, ref S[51]));
_ = J.Set(J.Get(m_27, N.userData, ref S[55]), N.crisp, ref S[56], true);
_ = J.M(J.Get(self, N.scene, ref S[57]), N.add, ref S[58], m_27);
_ = M_levels.placeNew_13(m_27);
return default(Val);
}
public static Val Furnace_22_disc(Val self, Val color_28, Val opacity_29, Val p3_2) { Val geo_30 = J.Def(p3_2) ? p3_2 : discGeo_18;
Val m_31 = (Val)new Three.Mesh(geo_30, (Val)new Three.MeshBasicMaterial(J.O(L2, color_28, true, opacity_29, false, true, (-4d), (-4d))));
_ = J.M(self, N.keep, ref S[59], m_31);
return m_31;
}
public static Val Furnace_22_build(Val self, Val g_32) { _ = J.Set(self, N.rig, ref S[60], M_shapes.furnace_49());
_ = J.M(g_32, N.add, ref S[61], J.Get(J.Get(self, N.rig, ref S[62]), N.g, ref S[63]));
_ = J.M(J.Get(g_32, N.scale, ref S[64]), N.setScalar, ref S[65], SZ_15);
_ = J.Set(self, N.doorK, ref S[66], 0d);
_ = J.Set(self, N.doorWant, ref S[67], 0d);
_ = J.Set(self, N.glow, ref S[68], 0.45d);
_ = J.Set(self, N.armK, ref S[69], 1d);
return default(Val);
}
public static Val Furnace_22_get_openNow(Val self) { return (Val)((J.Gn(self, N.doorK, ref S[71]) > 0.45d));
}
public static Val Furnace_22_damage(Val self, Val n_33, Val from_34, Val G_35, Val knock_36, Val heavy_37) { if (((((J.Eq(J.Get(J.Get(G_35, N.spells, ref S[72]), N.hitKind, ref S[73]), (Val)("fire")) && (J.Gn(self, N.doorK, ref S[75]) < 0.5d)) && J.T(J.Get(self, N.awake, ref S[76]))) && !J.T(J.Get(self, N.calm, ref S[77]))) && !J.Eq(J.Get(self, N.mode, ref S[78]), (Val)("kneel")))) { _ = (n_33 = (J.N(n_33) * 0.35d));
_ = J.M(G_35, N.hintOnce, ref S[79], "furnace-fire", "It's a furnace. Fire barely bothers it while its door is shut.", 5d);
}
if ((J.T(J.Get(self, N.dead, ref S[80])) || !J.T(J.Get(self, N.awake, ref S[81])))) { return (Val)(false);
}
bool fire_38 = J.Eq(J.Get(J.Get(G_35, N.spells, ref S[82]), N.hitKind, ref S[83]), (Val)("fire"));
if (J.Eq(J.Get(self, N.mode, ref S[84]), (Val)("kneel"))) { if (fire_38) { _ = J.M(self, N.relight, ref S[85], G_35);
} else { _ = J.Set(self, N.hitT, ref S[86], 0.1d);
_ = J.M(G_35, N.hintOnce, ref S[87], "feed", "It's beaten. It just needs a light. Give it some Ember.", 6d);
}
return (Val)(true);
}
Val wide_39 = J.Get(self, N.openNow, ref S[88]);
if (J.T(J.Get(self, N.returned, ref S[89]))) { _ = (n_33 = (Val)(4d));
}
if (J.T(wide_39)) { _ = (n_33 = (J.N(n_33) * 2d));
}
_ = J.Set(self, N.hp, ref S[91], Lib.Max(0d, (J.Gn(self, N.hp, ref S[90]) - J.N(n_33))));
_ = J.Set(self, N.hitT, ref S[92], 0.18d);
_ = M_audio.sfx_20((Val)((J.T(wide_39) ? "hit" : "thud")), (J.T(wide_39) ? 1d : 0.6d));
_ = J.M(G_35, N.hitStop, ref S[93], (J.T(wide_39) ? 0.05d : 0.025d));
_ = J.M(G_35, N.shake, ref S[94], (J.T(wide_39) ? 0.25d : 0.1d));
_ = J.M(J.M(v_12, N.set, ref S[95], (J.Xn(from_34, ref S[96]) - J.Xn(J.Get(self, N.pos, ref S[97]), ref S[98])), 0d, (J.Zn(from_34, ref S[99]) - J.Zn(J.Get(self, N.pos, ref S[100]), ref S[101]))), N.setLength, ref S[102], 1.5d);
_ = M_fx.burst_22(J.M(v_12, N.set, ref S[103], (J.Xn(J.Get(self, N.pos, ref S[104]), ref S[105]) + J.Xn(v_12, ref S[106])), (J.Yn(J.Get(self, N.pos, ref S[107]), ref S[108]) + 2.2d), (J.Zn(J.Get(self, N.pos, ref S[109]), ref S[110]) + J.Zn(v_12, ref S[111]))), J.O(L3, (J.T(wide_39) ? 20d : 8d), (J.T(wide_39) ? 16756800d : 13154472d), 6d, 0.45d, 0.45d));
if ((J.Gn(self, N.hp, ref S[113]) <= 0d)) { _ = J.M(self, N.beat, ref S[114], G_35);
return (Val)(true);
}
if ((J.T(J.Get(self, N.returned, ref S[115])) && J.T(wide_39))) { _ = J.M(self, N.stagger, ref S[116], G_35, 3.4d, "Straight back where it came from! It's seeing stars. Hit it with everything!");
return (Val)(true);
}
double r_40 = Lib.Min(2d, Math.Floor(((1d - (J.Gn(self, N.hp, ref S[117]) / J.Gn(self, N.maxHp, ref S[118]))) * 3d)));
if ((r_40 > J.N(J.Get(self, N.round, ref S[120])))) { _ = J.Set(self, N.round, ref S[121], r_40);
_ = J.M(self, N.roar, ref S[122], G_35);
}
return (Val)(true);
}
public static Val Furnace_22_ignite(Val self) { return default(Val);
}
public static Val Furnace_22_freeze(Val self, Val G_41) { _ = J.M(self, N.drink, ref S[123], G_41);
return default(Val);
}
public static Val Furnace_22_blown(Val self, Val G_42) { if (!J.T(J.Get(self, N.dead, ref S[124]))) { _ = J.M(self, N.damage, ref S[125], 1d, J.Get(J.Get(G_42, N.player, ref S[126]), N.pos, ref S[127]), G_42, 1d);
}
return default(Val);
}
public static Val Furnace_22_pound(Val self) { return default(Val);
}
public static Val Furnace_22_drink(Val self, Val G_43) { _ = J.Set(self, N.soak, ref S[128], 0d);
if (((J.T(J.Get(self, N.dead, ref S[129])) || !J.T(J.Get(self, N.awake, ref S[130]))) || J.Eq(J.Get(self, N.mode, ref S[131]), (Val)("kneel")))) { return default(Val);
}
if ((!J.T(J.Get(self, N.openNow, ref S[132])) || J.Eq(J.Get(self, N.mode, ref S[133]), (Val)("down")))) { _ = J.M(self, N.damage, ref S[134], 1d, J.Get(J.Get(G_43, N.player, ref S[135]), N.pos, ref S[136]), G_43, 1d);
return default(Val);
}
_ = M_fx.burst_22(J.M(v_12, N.set, ref S[137], J.X(J.Get(self, N.pos, ref S[138]), ref S[139]), (J.Yn(J.Get(self, N.pos, ref S[140]), ref S[141]) + 2.8d), J.Z(J.Get(self, N.pos, ref S[142]), ref S[143])), J.O(L4, 60d, 15263984d, 6d, 1.3d, 0.9d, 5d));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.Set(self, N.glow, ref S[144], 0.12d);
_ = J.M(self, N.damage, ref S[145], 2d, J.Get(J.Get(G_43, N.player, ref S[146]), N.pos, ref S[147]), G_43, 1d);
if ((J.Gn(self, N.hp, ref S[149]) > 0d)) { _ = J.M(self, N.stagger, ref S[150], G_43, 4d, "You put its fire out! While its door's hanging open, everything hurts it twice as much.");
}
return default(Val);
}
public static Val Furnace_22_stagger(Val self, Val G_44, Val t_45, Val text_46) { _ = J.M(self, N.clear, ref S[151]);
_ = J.Set(self, N.mode, ref S[152], "down");
_ = J.Set(self, N.mt, ref S[153], t_45);
_ = J.Set(self, N.doorWant, ref S[154], 1d);
_ = J.Set(self, N.left, ref S[155], 0d);
_ = J.M(G_44, N.slowMo, ref S[156], 0.25d);
_ = J.M(G_44, N.shake, ref S[157], 0.5d);
_ = M_audio.sfx_20((Val)("gong"), 0.6d);
if (J.T(text_46)) { _ = J.M(G_44, N.hintOnce, ref S[158], ("furnace-" + J.S(J.Len(text_46))), text_46, 6d);
}
return default(Val);
}
public static Val Furnace_22_clear(Val self) { _ = J.Set(J.Get(self, N.mark, ref S[163]), N.visible, ref S[164], J.Set(J.Get(self, N.rim, ref S[161]), N.visible, ref S[162], false));
{ Arr t8 = J.It(J.Get(self, N.marks, ref S[165])); for (int it8 = 0; it8 < t8.n; it8++) { Val m_47 = t8.a[it8];
{ _ = J.M(J.Get(self, N.scene, ref S[166]), N.remove, ref S[167], J.Get(m_47, N.o, ref S[168]));
} } }
_ = J.Set(J.Get(self, N.marks, ref S[170]), N.length, ref S[171], 0d);
return default(Val);
}
public static Val Furnace_22_roar(Val self, Val G_48) { _ = J.M(self, N.clear, ref S[172]);
_ = J.Set(self, N.mode, ref S[173], "wake");
_ = J.Set(self, N.mt, ref S[174], 1.5d);
_ = J.Set(self, N.did, ref S[175], false);
_ = J.Set(self, N.doorWant, ref S[176], 0d);
_ = J.Set(self, N.left, ref S[177], 0d);
_ = J.Set(self, N.atkCd, ref S[178], 0.6d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_audio.sfx_20((Val)("horn"), 0.6d);
Val pl_49 = J.Get(J.Get(G_48, N.player, ref S[179]), N.pos, ref S[180]);
{ Arr t10 = J.It((J.Eq(J.Get(self, N.round, ref S[181]), (Val)(1d)) ? J.A((-1d), 1d) : J.A((-1d), 0d, 1d))); for (int it10 = 0; it10 < t10.n; it10++) { Val s_50 = t10.a[it10];
{ double a_51 = (Lib.Atan2((J.Xn(J.Get(self, N.pos, ref S[182]), ref S[183]) - J.Xn(pl_49, ref S[184])), (J.Zn(J.Get(self, N.pos, ref S[185]), ref S[186]) - J.Zn(pl_49, ref S[187]))) + (J.N(s_50) * 1.1d));
Val at_52 = J.M(J.Get(self, N.pos, ref S[188]), N.clone, ref S[189]);
_ = J.Set(at_52, N.x, ref S[191], (J.Xn(at_52, ref S[190]) + (Lib.Sin(a_51) * 4d)));
_ = J.Set(at_52, N.z, ref S[193], (J.Zn(at_52, ref S[192]) + (Lib.Cos(a_51) * 4d)));
_ = J.Set(at_52, N.y, ref S[197], M_world.groundAt_145(J.Xn(at_52, ref S[194]), J.Zn(at_52, ref S[195]), (J.Yn(at_52, ref S[196]) + 6d)));
if ((J.Yn(at_52, ref S[199]) < (-100000000d))) { continue;
}
Val g_53 = J.New((Val)M_entities.Gloomling_79, at_52, J.Get(self, N.scene, ref S[200]), J.Get(self, N.isle, ref S[201]));
_ = J.Set(g_53, N.fearless, ref S[202], true);
_ = J.Set(g_53, N.reward, ref S[203], 1d);
_ = J.M(J.Get(self, N.helpers, ref S[204]), N.push, ref S[205], g_53);
_ = J.M(J.Get(G_48, N.gloomlings, ref S[206]), N.push, ref S[207], g_53);
_ = M_fx.burst_22(at_52, J.O(L4, 24d, 5918808d, 5d, 0.7d, 0.7d, 3d));
} } }
return default(Val);
}
public static Val Furnace_22_beat(Val self, Val G_54) { _ = J.M(self, N.clear, ref S[208]);
_ = J.M(self, N.tidy, ref S[209]);
_ = J.Set(self, N.mode, ref S[210], "kneel");
_ = J.Set(self, N.kt, ref S[211], 0d);
_ = J.Set(self, N.doorWant, ref S[212], 1d);
_ = J.Set(self, N.glow, ref S[213], 0.07d);
_ = J.M(G_54, N.slowMo, ref S[214], 0.9d);
_ = J.M(G_54, N.shake, ref S[215], 0.7d);
_ = M_audio.sfx_20((Val)("fall"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
return default(Val);
}
public static Val Furnace_22_relight(Val self, Val G_55) { _ = J.Set(self, N.dead, ref S[216], true);
_ = J.Set(self, N.calm, ref S[217], true);
_ = J.Set(self, N.mode, ref S[218], "calm");
_ = J.Set(self, N.doorWant, ref S[219], 1d);
_ = J.Set(self, N.ct, ref S[220], 0d);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_55, N.shake, ref S[221], 0.3d);
Val p_56 = J.Get(self, N.pos, ref S[222]);
_ = M_fx.burst_22(J.M(v_12, N.set, ref S[223], J.X(p_56, ref S[224]), (J.Yn(p_56, ref S[225]) + 2.6d), J.Z(p_56, ref S[226])), J.O(L4, 90d, 16756800d, 9d, 1.3d, 0.6d, 4d));
_ = J.M(self, N.stand, ref S[227]);
{ double i_57 = 0d;
for (; (i_57 < J.N(J.Get(self, N.reward, ref S[229]))); i_57++) { { _ = J.M(J.Get(G_55, N.motes, ref S[230]), N.add, ref S[231], J.M(v2_13, N.set, ref S[232], (J.Xn(p_56, ref S[233]) + ((Lib.Random() - 0.5d) * 5d)), (J.Yn(p_56, ref S[234]) + 2.4d), (J.Zn(p_56, ref S[235]) + ((Lib.Random() - 0.5d) * 5d))), false);
} } }
_ = J.M(J.Get(G_55, N.ui, ref S[236]), N.call, ref S[237], "Ember", "There you go, big guy. It was never mad at us. It was just cold.", 6d);
return default(Val);
}
public static Val Furnace_22_stand(Val self) { _ = J.M(M_world.colliders_155, N.push, ref S[238], J.O(L5, J.X(J.Get(self, N.pos, ref S[239]), ref S[240]), J.Z(J.Get(self, N.pos, ref S[241]), ref S[242]), 1.9d, (J.Yn(J.Get(self, N.pos, ref S[243]), ref S[244]) + 3.4d)));
return default(Val);
}
public static Val Furnace_22_settle(Val self) { _ = J.Set(self, N.dead, ref S[247], J.Set(self, N.awake, ref S[246], J.Set(self, N.calm, ref S[245], true)));
_ = J.Set(self, N.mode, ref S[248], "calm");
_ = J.Set(self, N.doorWant, ref S[249], 1d);
_ = J.Set(self, N.doorK, ref S[250], 1d);
_ = J.Set(self, N.glow, ref S[251], 1.1d);
_ = J.Set(self, N.yOff, ref S[252], (-0.95d));
_ = J.M(self, N.stand, ref S[253]);
return default(Val);
}
public static Val Furnace_22_tidy(Val self) { { Arr t11 = J.It(J.Get(self, N.pools, ref S[254])); for (int it11 = 0; it11 < t11.n; it11++) { Val q_58 = t11.a[it11];
{ _ = J.M(J.Get(self, N.scene, ref S[255]), N.remove, ref S[256], J.Get(q_58, N.m, ref S[257]));
} } }
_ = J.Set(J.Get(self, N.pools, ref S[259]), N.length, ref S[260], 0d);
{ Arr t13 = J.It(J.Get(self, N.helpers, ref S[261])); for (int it13 = 0; it13 < t13.n; it13++) { Val g_59 = t13.a[it13];
{ if (!J.T(J.Get(g_59, N.dead, ref S[262]))) { _ = J.Set(g_59, N.dead, ref S[263], true);
_ = J.Set(J.Get(g_59, N.obj, ref S[265]), N.visible, ref S[266], false);
_ = M_fx.burst_22(J.Get(g_59, N.pos, ref S[267]), J.O(L3, 20d, 5918808d, 5d, 0.6d, 0.5d));
}
} } }
_ = J.Set(J.Get(self, N.helpers, ref S[269]), N.length, ref S[270], 0d);
return default(Val);
}
public static Val Furnace_22_hurtAt(Val self, Val G_60, Val x_61, Val z_62, Val r_63, Val high_64) { Val pl_65 = J.Get(G_60, N.player, ref S[271]);
Val p_66 = J.Get(pl_65, N.pos, ref S[272]);
if (((((J.T(J.Get(G_60, N.peace, ref S[273])) || (J.Gn(pl_65, N.iframes, ref S[275]) > 0d)) || (Lib.Hypot((J.Xn(p_66, ref S[278]) - J.N(x_61)), (J.Zn(p_66, ref S[279]) - J.N(z_62))) > J.N(r_63))) || (J.Yn(p_66, ref S[283]) > J.N(J.Add(J.Y(J.Get(self, N.pos, ref S[284]), ref S[285]), high_64)))) || (J.Yn(p_66, ref S[289]) < (J.Yn(J.Get(self, N.pos, ref S[290]), ref S[291]) - 3d)))) { return default(Val);
}
_ = J.M(pl_65, N.hurt, ref S[292], J.M(v2_13, N.set, ref S[293], x_61, J.Y(J.Get(self, N.pos, ref S[294]), ref S[295]), z_62), G_60);
return default(Val);
}
public static Val Furnace_22_point(Val self, Val x_67, Val z_68, Val r_69) { double y_70 = M_world.groundAt_145(J.N(x_67), J.N(z_68), (J.Yn(J.Get(self, N.pos, ref S[296]), ref S[297]) + 3d));
bool on_71 = (y_70 > (-100000000d));
_ = J.Set(J.Get(self, N.mark, ref S[302]), N.visible, ref S[303], J.Set(J.Get(self, N.rim, ref S[300]), N.visible, ref S[301], on_71));
if (!on_71) { return default(Val);
}
_ = J.M(J.Get(J.Get(self, N.mark, ref S[304]), N.position, ref S[305]), N.set, ref S[306], x_67, (y_70 + 0.12d), z_68);
_ = J.M(J.Get(J.Get(self, N.rim, ref S[307]), N.position, ref S[308]), N.set, ref S[309], x_67, (y_70 + 0.14d), z_68);
_ = J.M(J.Get(J.Get(self, N.rim, ref S[310]), N.scale, ref S[311]), N.setScalar, ref S[312], r_69);
_ = J.M(J.Get(J.Get(self, N.mark, ref S[313]), N.scale, ref S[314]), N.setScalar, ref S[315], (J.N(r_69) * (1d - (Lib.Max(0d, J.N(J.Get(self, N.mt, ref S[316]))) / J.Gn(self, N.tellT, ref S[317])))));
return default(Val);
}
public static Val Furnace_22_pick(Val self, Val G_72, Val d_73) { _ = (J.N(J.Set(self, N.n, ref S[319], J.N(J.Get(self, N.n, ref S[318])) + 1d)) - 1d);
Val r_74 = J.Get(self, N.round, ref S[320]);
Val can_75 = ((J.N(d_73) < 7d) ? J.A("fist", "both") : J.A("coals"));
if (((J.N(J.Get(self, N.n, ref S[321])) % 3d) == 0d)) { _ = J.M(self, N.begin, ref S[322], G_72, "coals");
return default(Val);
}
if (((J.N(r_74) > 0d) && (J.N(d_73) > 5d))) { _ = J.M(can_75, N.push, ref S[323], "rush");
}
if ((J.N(r_74) > 1d)) { _ = J.M(can_75, N.push, ref S[324], "rain");
}
Val o_76 = J.M(can_75, N.filter, ref S[325], J.F1((_23, k_78) => (Val)(!J.Eq(k_78, J.Get(self, N.att, ref S[326])))));
Val k_77 = (J.T(J.Len(o_76)) ? J.At(o_76, Math.Floor((Lib.Random() * J.Len(o_76)))) : J.At(can_75, 0d));
_ = J.M(self, N.begin, ref S[327], G_72, k_77);
return default(Val);
}
public static Val Furnace_22_begin(Val self, Val G_79, Val k_80) { _ = J.Set(self, N.att, ref S[328], k_80);
_ = J.Set(self, N.mode, ref S[329], "tell");
double q_81 = (1d - (J.N(J.Get(self, N.round, ref S[330])) * 0.1d));
_ = J.Set(self, N.tellT, ref S[331], ((J.Eq(k_80, (Val)("fist")) ? 0.85d : (J.Eq(k_80, (Val)("both")) ? 1.05d : (J.Eq(k_80, (Val)("coals")) ? 1.1d : 0.95d))) * q_81));
_ = J.Set(self, N.mt, ref S[333], J.Get(self, N.tellT, ref S[332]));
_ = J.Set(self, N.left, ref S[335], (J.Eq(k_80, (Val)("fist")) ? J.Get(self, N.round, ref S[334]) : (Val)(0d)));
_ = J.Set(self, N.doorWant, ref S[336], (J.Eq(k_80, (Val)("coals")) ? 1d : 0d));
_ = J.Set(self, N.did, ref S[337], false);
_ = J.Set(self, N.vol, ref S[338], 0d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
if (J.Eq(k_80, (Val)("fist"))) { _ = J.Set(self, N.armK, ref S[340], (-J.Gn(self, N.armK, ref S[339])));
}
return default(Val);
}
public static Val Furnace_22_slam(Val self, Val G_82, Val x_83, Val z_84, Val r_85) { double y_86 = M_world.groundAt_145(J.N(x_83), J.N(z_84), (J.Yn(J.Get(self, N.pos, ref S[341]), ref S[342]) + 3d));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = J.M(G_82, N.shake, ref S[343], 0.45d);
if ((y_86 > (-100000000d))) { _ = M_fx.burst_22(J.M(v_12, N.set, ref S[344], x_83, (y_86 + 0.3d), z_84), J.O(L6, 34d, 13150344d, 8d, 0.6d, 0.6d, true));
}
_ = J.M(self, N.hurtAt, ref S[345], G_82, x_83, z_84, r_85, 1.9d);
_ = J.Set(J.Get(self, N.mark, ref S[350]), N.visible, ref S[351], J.Set(J.Get(self, N.rim, ref S[348]), N.visible, ref S[349], false));
return default(Val);
}
public static Val Furnace_22_wave(Val self, Val G_87, Val x_88, Val z_89) { _ = J.Set(J.Get(self, N.ring, ref S[353]), N.visible, ref S[354], true);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[355]), N.position, ref S[356]), N.set, ref S[357], x_88, (J.Yn(J.Get(self, N.pos, ref S[358]), ref S[359]) + 0.25d), z_89);
_ = J.Set(self, N.ringR, ref S[360], 1.5d);
_ = J.Set(self, N.struck, ref S[361], false);
_ = J.M(G_87, N.hintOnce, ref S[362], "chief-ring", "Jump over the ring!", 4d);
return default(Val);
}
public static Val Furnace_22_spit(Val self, Val G_90) { Val p_91 = J.Get(self, N.pos, ref S[363]);
Val pl_92 = J.Get(G_90, N.player, ref S[364]);
double dx_93 = (J.Xn(J.Get(pl_92, N.pos, ref S[365]), ref S[366]) - J.Xn(p_91, ref S[367]));
double dz_94 = (J.Zn(J.Get(pl_92, N.pos, ref S[368]), ref S[369]) - J.Zn(p_91, ref S[370]));
double d_95 = (J.T(out double t21, Lib.Hypot(dx_93, dz_94)) ? t21 : 1d);
double ux_96 = (dx_93 / d_95);
double uz_97 = (dz_94 / d_95);
Val n_98 = J.Add((Val)(3d), J.Get(self, N.round, ref S[371]));
double off_99 = ((J.Gn(self, N.vol, ref S[372]) % 2d) * 0.13d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = J.M(G_90, N.shake, ref S[373], 0.25d);
Val from_100 = (Val)new Three.Vector3((J.Xn(p_91, ref S[374]) + (ux_96 * 1.7d)), (J.Yn(p_91, ref S[375]) + 2.5d), (J.Zn(p_91, ref S[376]) + (uz_97 * 1.7d)));
{ double i_101 = 0d;
for (; (i_101 < J.N(n_98)); i_101++) { { double a_102 = (((i_101 - ((J.N(n_98) - 1d) / 2d)) * 0.26d) + off_99);
double c_103 = Lib.Cos(a_102);
double s_104 = Lib.Sin(a_102);
double r_105 = Lib.Max(6d, d_95);
_ = J.M(J.Get(G_90, N.fight, ref S[377]), N.shoot, ref S[378], self, from_100, J.M(v_12, N.set, ref S[379], (J.Xn(p_91, ref S[380]) + (((ux_96 * c_103) - (uz_97 * s_104)) * r_105)), (J.Yn(J.Get(pl_92, N.pos, ref S[381]), ref S[382]) + 0.7d), (J.Zn(p_91, ref S[383]) + (((ux_96 * s_104) + (uz_97 * c_103)) * r_105))), J.Add((Val)(13d), J.Get(self, N.round, ref S[384])), 16747066d, 0.22d);
_ = J.Set(J.At(J.Get(J.Get(G_90, N.fight, ref S[390]), N.shots, ref S[391]), (J.Len(J.Get(J.Get(G_90, N.fight, ref S[392]), N.shots, ref S[393])) - 1d)), N.end, ref S[394], J.F1((_28, q_106) => J.M(self, N.scorch, ref S[389], q_106, 1.5d)));
} } }
return default(Val);
}
public static Val Furnace_22_scorch(Val self, Val q_107, Val r_108) { double y_109 = M_world.groundAt_145(J.Xn(q_107, ref S[395]), J.Zn(q_107, ref S[396]), (J.Yn(q_107, ref S[397]) + 2d));
if (((((y_109 < (-100000000d)) || J.T(J.Get(self, N.dead, ref S[398]))) || J.Eq(J.Get(self, N.mode, ref S[399]), (Val)("kneel"))) || (J.Len(J.Get(self, N.pools, ref S[401])) > 13d))) { return default(Val);
}
Val m_110 = J.M(self, N.disc, ref S[402], 16742954d, 0.5d);
_ = J.M(J.Get(m_110, N.position, ref S[403]), N.set, ref S[404], J.X(q_107, ref S[405]), (y_109 + 0.1d), J.Z(q_107, ref S[406]));
_ = J.M(J.Get(m_110, N.scale, ref S[407]), N.setScalar, ref S[408], r_108);
_ = J.M(J.Get(self, N.pools, ref S[409]), N.push, ref S[410], J.O(L7, m_110, 3.4d));
return default(Val);
}
public static Val Furnace_22_drop(Val self, Val G_111) { Val pl_112 = J.Get(G_111, N.player, ref S[411]);
double k_113 = (0.5d + (Lib.Random() * 0.4d));
double a_114 = (Lib.Random() * 6.283d);
double r_115 = (J.T((J.Gn(self, N.vol, ref S[412]) % 2d)) ? 0d : (2d + (Lib.Random() * 3.5d)));
double x_116 = ((J.Xn(J.Get(pl_112, N.pos, ref S[413]), ref S[414]) + (J.Xn(J.Get(pl_112, N.vel, ref S[415]), ref S[416]) * k_113)) + (Lib.Cos(a_114) * r_115));
double z_117 = ((J.Zn(J.Get(pl_112, N.pos, ref S[417]), ref S[418]) + (J.Zn(J.Get(pl_112, N.vel, ref S[419]), ref S[420]) * k_113)) + (Lib.Sin(a_114) * r_115));
double y_118 = M_world.groundAt_145(x_116, z_117, (J.Yn(J.Get(pl_112, N.pos, ref S[421]), ref S[422]) + 3d));
Val S_119 = J.At(M_shapes.STACKS_50, (J.Gn(self, N.vol, ref S[423]) % 3d));
_ = M_fx.burst_22(J.M(J.Get(self, N.obj, ref S[424]), N.localToWorld, ref S[425], J.M(v_12, N.set, ref S[426], J.At(S_119, 0d), J.Add((Val)(4.3d), J.At(S_119, 2d)), J.At(S_119, 1d))), J.O(L4, 12d, 16747066d, 5d, 0.5d, 0.6d, 9d));
if ((y_118 < (-100000000d))) { return default(Val);
}
Val o_120 = J.M(self, N.disc, ref S[427], 16734752d, 0.34d);
_ = J.M(J.Get(o_120, N.position, ref S[428]), N.set, ref S[429], x_116, (y_118 + 0.12d), z_117);
_ = J.M(J.Get(self, N.marks, ref S[430]), N.push, ref S[431], J.O(L8, o_120, 1.15d));
_ = J.M(J.Get(G_111, N.fight, ref S[432]), N.shoot, ref S[433], self, (Val)new Three.Vector3((x_116 + 2d), (y_118 + 17d), (z_117 + 2d)), J.M(v_12, N.set, ref S[434], x_116, y_118, z_117), 15d, 16747066d);
_ = J.Set(J.At(J.Get(J.Get(G_111, N.fight, ref S[440]), N.shots, ref S[441]), (J.Len(J.Get(J.Get(G_111, N.fight, ref S[442]), N.shots, ref S[443])) - 1d)), N.end, ref S[444], J.F1((_31, q_121) => J.M(self, N.scorch, ref S[439], q_121, 1.3d)));
return default(Val);
}
public static Val Furnace_22_think(Val self, Val dt_122, Val G_123) { double face_131 = default(double);
double yaw_132 = default(double);
Val p_124 = J.Get(self, N.pos, ref S[445]);
Val pl_125 = J.Get(G_123, N.player, ref S[446]);
double dx_126 = (J.Xn(J.Get(pl_125, N.pos, ref S[447]), ref S[448]) - J.Xn(p_124, ref S[449]));
double dz_127 = (J.Zn(J.Get(pl_125, N.pos, ref S[450]), ref S[451]) - J.Zn(p_124, ref S[452]));
double d_128 = (J.T(out double t24, Lib.Hypot(dx_126, dz_127)) ? t24 : 0.01d);
double ux_129 = (dx_126 / d_128);
double uz_130 = (dz_127 / d_128);
face_131 = Lib.Atan2(ux_129, uz_130);
yaw_132 = J.Yn(J.Get(J.Get(self, N.obj, ref S[453]), N.rotation, ref S[454]), ref S[455]);
_ = J.Set(self, N.mt, ref S[457], (J.N(J.Get(self, N.mt, ref S[456])) - J.N(dt_122)));
_ = J.Set(self, N.atkCd, ref S[459], (J.Gn(self, N.atkCd, ref S[458]) - J.N(dt_122)));
Val turn_133(double sp_138) { double e_139 = Lib.Atan2(Lib.Sin((face_131 - yaw_132)), Lib.Cos((face_131 - yaw_132)));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[462]), N.rotation, ref S[463]), N.y, ref S[464], (yaw_132 + Lib.Max(((-sp_138) * J.N(dt_122)), Lib.Min((sp_138 * J.N(dt_122)), e_139))));
return default(Val);
}
double fx_134 = Lib.Sin(J.Yn(J.Get(J.Get(self, N.obj, ref S[465]), N.rotation, ref S[466]), ref S[467]));
double fz_135 = Lib.Cos(J.Yn(J.Get(J.Get(self, N.obj, ref S[468]), N.rotation, ref S[469]), ref S[470]));
Val m_136 = J.Get(self, N.mode, ref S[471]);
Val a_137 = J.Get(self, N.att, ref S[472]);
if ((J.N(J.Get(self, N.glow, ref S[475])) < (0.45d + (J.N(J.Get(self, N.round, ref S[476])) * 0.25d)))) { _ = J.Set(self, N.glow, ref S[478], J.Add(J.Get(self, N.glow, ref S[477]), (Val)((J.N(dt_122) * 0.25d))));
}
if (J.Eq(m_136, (Val)("wake"))) { _ = turn_133(4d);
if (((J.N(J.Get(self, N.mt, ref S[480])) < 0.75d) && !J.T(J.Get(self, N.did, ref S[481])))) { _ = J.Set(self, N.did, ref S[482], true);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
_ = J.M(self, N.slam, ref S[483], G_123, J.X(p_124, ref S[484]), J.Z(p_124, ref S[485]), 0d);
_ = J.M(self, N.wave, ref S[486], G_123, J.X(p_124, ref S[487]), J.Z(p_124, ref S[488]));
}
if ((J.N(J.Get(self, N.mt, ref S[490])) <= 0d)) { _ = J.Set(self, N.mode, ref S[491], "stalk");
_ = J.Set(self, N.atkCd, ref S[492], 0.5d);
}
return default(Val);
}
if (J.Eq(m_136, (Val)("down"))) { if ((J.N(J.Get(self, N.mt, ref S[494])) <= 0d)) { _ = J.Set(self, N.mode, ref S[495], "stalk");
_ = J.Set(self, N.doorWant, ref S[496], 0d);
_ = J.Set(self, N.atkCd, ref S[497], 0.5d);
}
return default(Val);
}
if (J.Eq(m_136, (Val)("rest"))) { if ((J.N(J.Get(self, N.mt, ref S[499])) <= 0d)) { _ = J.Set(self, N.mode, ref S[500], "stalk");
_ = J.Set(self, N.doorWant, ref S[501], 0d);
_ = J.Set(self, N.atkCd, ref S[503], (0.9d - (J.N(J.Get(self, N.round, ref S[502])) * 0.25d)));
}
return default(Val);
}
if (J.Eq(m_136, (Val)("tell"))) { if (J.Eq(a_137, (Val)("fist"))) { if ((J.N(J.Get(self, N.mt, ref S[505])) > 0.26d)) { _ = turn_133(5d);
double r_140 = Lib.Min(d_128, J.N(J.Get(REACH_21, N.fist, ref S[506])));
_ = J.M(J.Get(self, N.aimAt, ref S[507]), N.set, ref S[508], (J.Xn(p_124, ref S[509]) + (ux_129 * r_140)), J.Y(p_124, ref S[510]), (J.Zn(p_124, ref S[511]) + (uz_130 * r_140)));
}
_ = J.M(self, N.point, ref S[512], J.X(J.Get(self, N.aimAt, ref S[513]), ref S[514]), J.Z(J.Get(self, N.aimAt, ref S[515]), ref S[516]), 2.4d);
} else if (J.Eq(a_137, (Val)("both"))) { if ((J.N(J.Get(self, N.mt, ref S[518])) > 0.3d)) { _ = turn_133(3d);
_ = J.M(J.Get(self, N.aimAt, ref S[519]), N.set, ref S[520], (J.Xn(p_124, ref S[521]) + (fx_134 * J.Gn(REACH_21, N.both, ref S[522]))), J.Y(p_124, ref S[523]), (J.Zn(p_124, ref S[524]) + (fz_135 * J.Gn(REACH_21, N.both, ref S[525]))));
}
_ = J.M(self, N.point, ref S[526], J.X(J.Get(self, N.aimAt, ref S[527]), ref S[528]), J.Z(J.Get(self, N.aimAt, ref S[529]), ref S[530]), 3.1d);
} else { _ = turn_133((J.Eq(a_137, (Val)("rush")) ? ((J.N(J.Get(self, N.mt, ref S[532])) > 0.25d) ? 6d : 0d) : 4d));
}

if (J.Eq(a_137, (Val)("coals"))) { _ = J.M(G_123, N.hintOnce, ref S[533], "sp-ash", "Its door's open! Hit it now, or throw water on those coals.", 7d);
if ((Lib.Random() < (J.N(dt_122) * 40d))) { _ = M_fx.spawn_19(J.M(v_12, N.set, ref S[534], ((J.Xn(p_124, ref S[535]) + (fx_134 * 2.6d)) + ((Lib.Random() - 0.5d) * 2d)), ((J.Yn(p_124, ref S[536]) + 2d) + (Lib.Random() * 2d)), ((J.Zn(p_124, ref S[537]) + (fz_135 * 2.6d)) + ((Lib.Random() - 0.5d) * 2d))), J.O(L9, ((-fx_134) * 5d), 0.5d, ((-fz_135) * 5d)), J.O(L10, 16752704d, 0.4d, 0.45d));
}
}
if ((J.N(J.Get(self, N.mt, ref S[539])) > 0d)) { return default(Val);
}
if (J.Eq(a_137, (Val)("fist"))) { _ = J.Set(self, N.mode, ref S[540], "hit");
_ = J.Set(self, N.mt, ref S[543], ((J.N(J.Get(self, N.left, ref S[542])) > 0d) ? 0.42d : 0.95d));
_ = J.M(self, N.slam, ref S[544], G_123, J.X(J.Get(self, N.aimAt, ref S[545]), ref S[546]), J.Z(J.Get(self, N.aimAt, ref S[547]), ref S[548]), 2.5d);
} else if (J.Eq(a_137, (Val)("both"))) { _ = J.Set(self, N.mode, ref S[549], "hit");
_ = J.Set(self, N.mt, ref S[550], 1.15d);
_ = J.M(self, N.slam, ref S[551], G_123, J.X(J.Get(self, N.aimAt, ref S[552]), ref S[553]), J.Z(J.Get(self, N.aimAt, ref S[554]), ref S[555]), 3.2d);
_ = J.M(self, N.wave, ref S[556], G_123, J.X(J.Get(self, N.aimAt, ref S[557]), ref S[558]), J.Z(J.Get(self, N.aimAt, ref S[559]), ref S[560]));
} else if (J.Eq(a_137, (Val)("coals"))) { _ = J.Set(self, N.mode, ref S[561], "spit");
_ = J.Set(self, N.mt, ref S[562], 0d);
} else if (J.Eq(a_137, (Val)("rain"))) { _ = J.Set(self, N.mode, ref S[563], "rain");
_ = J.Set(self, N.mt, ref S[564], 0d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
} else { _ = J.Set(self, N.mode, ref S[565], "rush");
_ = J.Set(self, N.mt, ref S[566], 1.9d);
_ = J.M(J.Get(self, N.lunge, ref S[567]), N.set, ref S[568], fx_134, 0d, fz_135);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = J.M(G_123, N.hintOnce, ref S[569], "rush", "Get something solid between you and it. A tree or a Terra pillar will do.", 7d);
}



return default(Val);
}
if (J.Eq(m_136, (Val)("hit"))) { if ((J.N(J.Get(self, N.mt, ref S[571])) > 0d)) { return default(Val);
}
if ((J.N(J.Get(self, N.left, ref S[573])) > 0d)) { _ = (J.N(J.Set(self, N.left, ref S[575], J.N(J.Get(self, N.left, ref S[574])) - 1d)) + 1d);
_ = J.Set(self, N.armK, ref S[577], (-J.Gn(self, N.armK, ref S[576])));
_ = J.Set(self, N.mode, ref S[578], "tell");
_ = J.Set(self, N.tellT, ref S[580], J.Set(self, N.mt, ref S[579], 0.5d));
return default(Val);
}
_ = J.Set(self, N.mode, ref S[581], "rest");
_ = J.Set(self, N.mt, ref S[582], 0.35d);
return default(Val);
}
if (J.Eq(m_136, (Val)("spit"))) { _ = turn_133(2.5d);
if ((J.N(J.Get(self, N.mt, ref S[584])) <= 0d)) { if ((J.Gn(self, N.vol, ref S[587]) > J.N(J.Get(self, N.round, ref S[588])))) { _ = J.Set(self, N.mode, ref S[589], "rest");
_ = J.Set(self, N.mt, ref S[590], 1.5d);
return default(Val);
}
_ = J.M(self, N.spit, ref S[591], G_123);
_ = (J.N(J.Set(self, N.vol, ref S[593], J.Gn(self, N.vol, ref S[592]) + 1d)) - 1d);
_ = J.Set(self, N.mt, ref S[594], 0.62d);
}
return default(Val);
}
if (J.Eq(m_136, (Val)("rain"))) { _ = turn_133(2d);
if ((J.N(J.Get(self, N.mt, ref S[596])) <= 0d)) { if ((J.Gn(self, N.vol, ref S[598]) >= 9d)) { _ = J.Set(self, N.mode, ref S[599], "rest");
_ = J.Set(self, N.mt, ref S[600], 1d);
_ = J.Set(self, N.doorWant, ref S[601], 1d);
return default(Val);
}
_ = J.M(self, N.drop, ref S[602], G_123);
_ = (J.N(J.Set(self, N.vol, ref S[604], J.Gn(self, N.vol, ref S[603]) + 1d)) - 1d);
_ = J.Set(self, N.mt, ref S[605], 0.3d);
}
return default(Val);
}
if (J.Eq(m_136, (Val)("rush"))) { double e_141 = Lib.Max(((-0.7d) * J.N(dt_122)), Lib.Min((0.7d * J.N(dt_122)), Lib.Atan2(Lib.Sin((face_131 - yaw_132)), Lib.Cos((face_131 - yaw_132)))));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[608]), N.rotation, ref S[609]), N.y, ref S[610], (yaw_132 + e_141));
double sp_142 = ((12d + (J.N(J.Get(self, N.round, ref S[611])) * 1.5d)) * J.N(dt_122));
double nx_143 = (J.Xn(p_124, ref S[612]) + (fx_134 * sp_142));
double nz_144 = (J.Zn(p_124, ref S[613]) + (fz_135 * sp_142));
double y_145 = M_world.groundAt_145(nx_143, nz_144, (J.Yn(p_124, ref S[614]) + 1.5d));
if ((Lib.Random() < (J.N(dt_122) * 40d))) { _ = M_fx.burst_22(J.M(v_12, N.set, ref S[615], (J.Xn(p_124, ref S[616]) - fx_134), (J.Yn(p_124, ref S[617]) + 0.3d), (J.Zn(p_124, ref S[618]) - fz_135)), J.O(L3, 3d, 12101784d, 3d, 0.6d, 0.6d));
}
if ((Math.Floor((J.N(J.Get(self, N.mt, ref S[619])) * 5d)) != Math.Floor((J.N(J.Add(J.Get(self, N.mt, ref S[620]), dt_122)) * 5d)))) { _ = J.M(G_123, N.shake, ref S[621], 0.18d);
_ = M_audio.sfx_20((Val)("thud"), 0.5d);
}
_ = J.M(self, N.hurtAt, ref S[622], G_123, (J.Xn(p_124, ref S[623]) + fx_134), (J.Zn(p_124, ref S[624]) + fz_135), (J.Gn(self, N.girth, ref S[625]) + 0.7d), 3.6d);
if ((((y_145 < (-100000000d)) || (y_145 < (J.Yn(p_124, ref S[627]) - 2.5d))) || (J.N(J.Get(self, N.mt, ref S[629])) <= 0d))) { _ = J.Set(self, N.mode, ref S[630], "rest");
_ = J.Set(self, N.mt, ref S[631], 0.9d);
return default(Val);
}
_ = J.M(p_124, N.set, ref S[632], nx_143, y_145, nz_144);
if (J.T(J.M(self, N.bonk, ref S[633], G_123))) { _ = J.Set(p_124, N.x, ref S[635], (J.Xn(p_124, ref S[634]) - (fx_134 * 0.6d)));
_ = J.Set(p_124, N.z, ref S[637], (J.Zn(p_124, ref S[636]) - (fz_135 * 0.6d)));
_ = J.M(G_123, N.shake, ref S[638], 0.7d);
_ = M_audio.sfx_20((Val)("fall"), default(Val));
_ = J.M(self, N.stagger, ref S[639], G_123, 4d, "It ran right into that! Hit it while it's seeing stars!");
}
return default(Val);
}
_ = turn_133(2.6d);
if ((d_128 > 4.6d)) { _ = J.M(self, N.step, ref S[640], ux_129, uz_130, dt_122, G_123, (2.6d + (J.N(J.Get(self, N.round, ref S[641])) * 0.5d)));
}
if ((((J.Gn(self, N.atkCd, ref S[643]) <= 0d) && (d_128 < 20d)) && !J.T(J.Get(G_123, N.peace, ref S[644])))) { _ = J.M(self, N.pick, ref S[645], G_123, d_128);
}
return default(Val);
}
public static Val Furnace_22_apart(Val self) { if (J.Eq(J.Get(self, N.mode, ref S[646]), (Val)("rush"))) { return default(Val);
}
Val p_146 = J.Get(self, N.pos, ref S[647]);
{ Arr t27 = J.It(M_world.colliders_155); for (int it27 = 0; it27 < t27.n; it27++) { Val c_147 = t27.a[it27];
{ if (((!J.T(J.Get(c_147, N.camOnly, ref S[648])) && ((J.Yn(p_146, ref S[651]) + 0.5d) < J.N(J.Get(c_147, N.top, ref S[652])))) && ((J.Yn(p_146, ref S[655]) + 2d) > J.N((J.NN(out Val t29, J.Get(c_147, N.bottom, ref S[656])) ? t29 : (Val)((-1000000000d))))))) { double dx_148 = (J.Xn(p_146, ref S[657]) - J.Xn(c_147, ref S[658]));
double dz_149 = (J.Zn(p_146, ref S[659]) - J.Zn(c_147, ref S[660]));
double r_150 = (J.Gn(c_147, N.r, ref S[661]) + J.Gn(self, N.girth, ref S[662]));
double d_151 = Lib.Hypot(dx_148, dz_149);
if (((d_151 < r_150) && (d_151 > 0.01d))) { double x_152 = (J.Xn(c_147, ref S[663]) + ((dx_148 / d_151) * r_150));
double z_153 = (J.Zn(c_147, ref S[664]) + ((dz_149 / d_151) * r_150));
double y_154 = M_world.groundAt_145(x_152, z_153, (J.Yn(p_146, ref S[665]) + 1.5d));
if ((y_154 > (-100000000d))) { _ = J.M(p_146, N.set, ref S[666], x_152, y_154, z_153);
}
}
}
} } }
return default(Val);
}
public static Val Furnace_22_update(Val self, Val dt_155, Val G_156) { if ((J.T(J.Get(self, N.dead, ref S[667])) && !J.T(J.Get(self, N.calm, ref S[668])))) { return default(Val);
}
Val p_157 = J.Get(self, N.pos, ref S[669]);
Val pl_158 = J.Get(G_156, N.player, ref S[670]);
_ = J.Set(self, N.t, ref S[672], J.Add(J.Get(self, N.t, ref S[671]), dt_155));
_ = J.Set(self, N.hitT, ref S[674], (J.Gn(self, N.hitT, ref S[673]) - J.N(dt_155)));
_ = J.Set(self, N.soak, ref S[675], 0d);
{ double i_160 = (J.Len(J.Get(self, N.pools, ref S[676])) - 1d);
for (; (i_160 >= 0d); i_160--) { { Val q_161 = J.At(J.Get(self, N.pools, ref S[677]), i_160);
Val m_162 = J.Get(q_161, N.m, ref S[678]);
_ = J.Set(q_161, N.t, ref S[680], (J.N(J.Get(q_161, N.t, ref S[679])) - J.N(dt_155)));
_ = J.Set(J.Get(m_162, N.material, ref S[683]), N.opacity, ref S[684], (0.5d * Lib.Min(1d, J.N(J.Get(q_161, N.t, ref S[682])))));
if ((Lib.Random() < (J.N(dt_155) * 14d))) { _ = M_fx.spawn_19(J.M(v_12, N.set, ref S[685], (J.Xn(J.Get(m_162, N.position, ref S[686]), ref S[687]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(m_162, N.position, ref S[688]), ref S[689]) + 0.1d), (J.Zn(J.Get(m_162, N.position, ref S[690]), ref S[691]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L9, 0d, 2.6d, 0d), J.O(L10, 16747066d, 0.5d, 0.5d));
}
if (((((J.T(J.Get(pl_158, N.grounded, ref S[692])) && !J.T(J.Get(G_156, N.peace, ref S[693]))) && (J.Gn(pl_158, N.iframes, ref S[695]) <= 0d)) && (Lib.Hypot((J.Xn(J.Get(pl_158, N.pos, ref S[706]), ref S[707]) - J.Xn(J.Get(m_162, N.position, ref S[708]), ref S[709])), (J.Zn(J.Get(pl_158, N.pos, ref S[710]), ref S[711]) - J.Zn(J.Get(m_162, N.position, ref S[712]), ref S[713]))) < (J.Xn(J.Get(m_162, N.scale, ref S[714]), ref S[715]) * 0.85d))) && (Math.Abs((J.Yn(J.Get(pl_158, N.pos, ref S[720]), ref S[721]) - J.Yn(J.Get(m_162, N.position, ref S[722]), ref S[723]))) < 1d))) { _ = J.M(pl_158, N.hurt, ref S[724], J.Get(m_162, N.position, ref S[725]), G_156);
}
if ((J.N(J.Get(q_161, N.t, ref S[727])) <= 0d)) { _ = J.M(J.Get(self, N.scene, ref S[728]), N.remove, ref S[729], m_162);
_ = J.M(J.Get(self, N.pools, ref S[730]), N.splice, ref S[731], i_160, 1d);
}
} } }
{ double i_163 = (J.Len(J.Get(self, N.marks, ref S[732])) - 1d);
for (; (i_163 >= 0d); i_163--) { { Val q_164 = J.At(J.Get(self, N.marks, ref S[733]), i_163);
_ = J.Set(q_164, N.t, ref S[735], (J.N(J.Get(q_164, N.t, ref S[734])) - J.N(dt_155)));
_ = J.M(J.Get(J.Get(q_164, N.o, ref S[736]), N.scale, ref S[737]), N.setScalar, ref S[738], ((1.7d * (1d - (Lib.Max(0d, J.N(J.Get(q_164, N.t, ref S[739]))) / 1.15d))) + 0.2d));
if ((J.N(J.Get(q_164, N.t, ref S[741])) <= 0d)) { _ = J.M(J.Get(self, N.scene, ref S[742]), N.remove, ref S[743], J.Get(q_164, N.o, ref S[744]));
_ = J.M(J.Get(self, N.marks, ref S[745]), N.splice, ref S[746], i_163, 1d);
}
} } }
if (J.T(J.Get(J.Get(self, N.ring, ref S[747]), N.visible, ref S[748]))) { _ = J.Set(self, N.ringR, ref S[750], (J.Gn(self, N.ringR, ref S[749]) + (RING_V_16 * J.N(dt_155))));
double R_165 = J.Gn(self, N.ringR, ref S[751]);
Val q_166 = J.Get(J.Get(self, N.ring, ref S[752]), N.position, ref S[753]);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[754]), N.scale, ref S[755]), N.setScalar, ref S[756], R_165);
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[759]), N.material, ref S[760]), N.opacity, ref S[761], (0.85d * (1d - (R_165 / RING_R_17))));
double e_167 = Lib.Hypot((J.Xn(J.Get(pl_158, N.pos, ref S[762]), ref S[763]) - J.Xn(q_166, ref S[764])), (J.Zn(J.Get(pl_158, N.pos, ref S[765]), ref S[766]) - J.Zn(q_166, ref S[767])));
if ((((((!J.T(J.Get(self, N.struck, ref S[768])) && !J.T(J.Get(G_156, N.peace, ref S[769]))) && (Math.Abs((e_167 - R_165)) < 0.7d)) && ((J.Yn(J.Get(pl_158, N.pos, ref S[778]), ref S[779]) - M_world.groundAt_145(J.Xn(J.Get(pl_158, N.pos, ref S[780]), ref S[781]), J.Zn(J.Get(pl_158, N.pos, ref S[782]), ref S[783]), (J.Yn(J.Get(pl_158, N.pos, ref S[784]), ref S[785]) + 1d))) < 0.7d)) && (Math.Abs((J.Yn(J.Get(pl_158, N.pos, ref S[789]), ref S[790]) - J.Yn(q_166, ref S[791]))) < 3d)) && (J.Gn(pl_158, N.iframes, ref S[793]) <= 0d))) { _ = J.Set(self, N.struck, ref S[794], true);
_ = J.M(pl_158, N.hurt, ref S[795], q_166, G_156);
}
if ((R_165 > RING_R_17)) { _ = J.Set(J.Get(self, N.ring, ref S[797]), N.visible, ref S[798], false);
}
}
double gy_159 = M_world.groundAt_145(J.Xn(p_157, ref S[799]), J.Zn(p_157, ref S[800]), (J.Yn(p_157, ref S[801]) + 1.5d));
if ((gy_159 > (-100000000d))) { _ = J.Set(p_157, N.y, ref S[802], gy_159);
}
if (J.T(J.Get(self, N.calm, ref S[803]))) { _ = J.Set(self, N.ct, ref S[805], J.Add((J.T(out Val t33, J.Get(self, N.ct, ref S[804])) ? t33 : (Val)(0d)), dt_155));
_ = J.Set(self, N.glow, ref S[808], J.Add(J.Get(self, N.glow, ref S[806]), (Val)(((1.1d - J.N(J.Get(self, N.glow, ref S[807]))) * Lib.Min(1d, (J.N(dt_155) * 1.5d))))));
} else if (!J.T(J.Get(self, N.awake, ref S[809]))) { _ = J.Set(self, N.mode, ref S[810], "sit");
_ = J.Set(self, N.glow, ref S[811], 0.2d);
} else if (J.Eq(J.Get(self, N.mode, ref S[812]), (Val)("kneel"))) { _ = J.Set(self, N.kt, ref S[814], J.Add(J.Get(self, N.kt, ref S[813]), dt_155));
_ = J.Set(self, N.glow, ref S[816], (0.05d + (0.03d * Lib.Sin((J.N(J.Get(self, N.t, ref S[815])) * 3d)))));
if (((J.N(J.Get(self, N.kt, ref S[818])) > 1.6d) && !J.T(J.Get(self, N.asked, ref S[819])))) { _ = J.Set(self, N.asked, ref S[820], true);
_ = J.M(J.Get(G_156, N.ui, ref S[821]), N.call, ref S[822], "Ember", "Wait, look at its coals. It's almost out. I think it's freezing. Let me at it!", 6d);
}
if ((J.N(J.Get(self, N.kt, ref S[824])) > 9d)) { _ = J.Set(self, N.kt, ref S[825], 2d);
_ = J.M(J.Get(G_156, N.ui, ref S[826]), N.hint, ref S[827], "Give it some Ember", 5d);
}
} else { if (J.Eq(J.Get(self, N.mode, ref S[828]), (Val)("sit"))) { _ = J.Set(self, N.mode, ref S[829], "wake");
_ = J.Set(self, N.mt, ref S[830], 1.7d);
_ = J.Set(self, N.did, ref S[831], false);
}
_ = J.M(self, N.think, ref S[832], dt_155, G_156);
_ = J.M(self, N.apart, ref S[833]);
double dx_168 = (J.Xn(J.Get(pl_158, N.pos, ref S[834]), ref S[835]) - J.Xn(p_157, ref S[836]));
double dz_169 = (J.Zn(J.Get(pl_158, N.pos, ref S[837]), ref S[838]) - J.Zn(p_157, ref S[839]));
double d_170 = Lib.Hypot(dx_168, dz_169);
if (((((d_170 < (J.Gn(self, N.girth, ref S[841]) + 0.35d)) && (d_170 > 0.01d)) && (J.Yn(J.Get(pl_158, N.pos, ref S[845]), ref S[846]) < (J.Yn(p_157, ref S[847]) + 4d))) && (J.Yn(J.Get(pl_158, N.pos, ref S[851]), ref S[852]) > (J.Yn(p_157, ref S[853]) - 1.5d)))) { _ = J.Set(J.Get(pl_158, N.pos, ref S[857]), N.x, ref S[858], (J.Xn(p_157, ref S[855]) + ((dx_168 / d_170) * (J.Gn(self, N.girth, ref S[856]) + 0.35d))));
_ = J.Set(J.Get(pl_158, N.pos, ref S[862]), N.z, ref S[863], (J.Zn(p_157, ref S[860]) + ((dz_169 / d_170) * (J.Gn(self, N.girth, ref S[861]) + 0.35d))));
}
if ((Lib.Hypot((J.Xn(J.Get(pl_158, N.pos, ref S[872]), ref S[873]) - J.Xn(J.Get(self, N.home, ref S[874]), ref S[875])), (J.Zn(J.Get(pl_158, N.pos, ref S[876]), ref S[877]) - J.Zn(J.Get(self, N.home, ref S[878]), ref S[879]))) > 46d)) { _ = J.Set(self, N.hp, ref S[881], J.Get(self, N.maxHp, ref S[880]));
_ = J.Set(self, N.round, ref S[882], 0d);
_ = J.Set(self, N.awake, ref S[883], false);
_ = J.Set(self, N.doorWant, ref S[884], 0d);
_ = J.M(self, N.clear, ref S[885]);
_ = J.M(self, N.tidy, ref S[886]);
_ = J.Set(J.Get(self, N.ring, ref S[888]), N.visible, ref S[889], false);
_ = J.M(p_157, N.copy, ref S[890], J.Get(self, N.home, ref S[891]));
}
}


if ((Lib.Hypot((J.Xn(J.Get(pl_158, N.pos, ref S[898]), ref S[899]) - J.Xn(p_157, ref S[900])), (J.Zn(J.Get(pl_158, N.pos, ref S[901]), ref S[902]) - J.Zn(p_157, ref S[903]))) < 70d)) { double q_171 = (J.T(J.Get(self, N.calm, ref S[904])) ? 0.5d : ((J.Eq(J.Get(self, N.mode, ref S[905]), (Val)("kneel")) || !J.T(J.Get(self, N.awake, ref S[906]))) ? 0.12d : 1d));
if ((Lib.Random() < ((J.N(dt_155) * 9d) * q_171))) { Val S_172 = J.At(M_shapes.STACKS_50, Math.Floor((Lib.Random() * 3d)));
_ = M_fx.spawn_19(J.M(J.Get(self, N.obj, ref S[907]), N.localToWorld, ref S[908], J.M(v_12, N.set, ref S[909], J.At(S_172, 0d), J.Add((Val)(4.4d), J.At(S_172, 2d)), J.At(S_172, 1d))), J.O(L9, 0.5d, 2.2d, 0d), J.O(L10, (J.T(J.Get(self, N.calm, ref S[910])) ? 13617352d : 6972008d), 2.2d, 1.1d));
}
}
_ = J.M(self, N.pose, ref S[911], dt_155);
return default(Val);
}
public static Val Furnace_22_pose(Val self, Val dt_173) { _ = M_shapes.poseFurnace_51(self, dt_173);
return default(Val);
}
}
}
