// Written by unity/tools/translate from src/foes.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_foes {
static readonly Site[] S = new Site[959];
static readonly Lit L0 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L1 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L2 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L3 = new Lit(N.color, N.emissive, N.vertexColors, N.rim);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up, N.gravity);
static readonly Lit L5 = new Lit(N.x, N.y, N.z);
static readonly Lit L6 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.gravity);
static readonly Lit L8 = new Lit(N.color, N.life, N.size);
static readonly Lit L9 = new Lit(N.color, N.transparent, N.opacity, N.side, N.depthWrite);
static readonly Lit L10 = new Lit(N.main);
static readonly Lit L11 = new Lit(N.color);
public static Val v_19;
public static Val v2_20;
public static Val once_21;
public static readonly Cls Lamplighter_27 = new Cls("Lamplighter");
public static readonly Cls Gulper_28 = new Cls("Gulper");
public static readonly Cls Buffet_29 = new Cls("Buffet");
public static Val DOORS_30;
public static readonly Cls Doorling_31 = new Cls("Doorling");
public static readonly Cls Hushling_32 = new Cls("Hushling");
public static Val WHERE_34;
static Arr kept118;
static Arr kept119;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_19 = default(Val); v2_20 = default(Val); once_21 = default(Val); DOORS_30 = default(Val); WHERE_34 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_entities.Init();
M_shapes.Init();
M_beasts.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_19 = (Val)new Three.Vector3();
v2_20 = (Val)new Three.Vector3();
once_21 = (Val)J.O0();
Lamplighter_27.Setup((Val)M_entities.Gloomling_79);
Lamplighter_27.ctor = (Fn)J.F3(Lamplighter_27_ctor).o;
Lamplighter_27.Method(N.build, J.F1(Lamplighter_27_build));
Lamplighter_27.Method(N.notice, J.F1(Lamplighter_27_notice));
Lamplighter_27.Method(N.damage, J.F5(Lamplighter_27_damage));
Lamplighter_27.Method(N.drink, J.F0(Lamplighter_27_drink));
Lamplighter_27.Method(N.die, J.F2(Lamplighter_27_die));
Lamplighter_27.Method(N.hits, J.F5(Lamplighter_27_hits));
Lamplighter_27.Method(N.fight, J.F2(Lamplighter_27_fight));
Lamplighter_27.Method(N.pose, J.F1(Lamplighter_27_pose));
Gulper_28.Setup((Val)M_entities.Gloomling_79);
Gulper_28.ctor = (Fn)J.F3(Gulper_28_ctor).o;
Gulper_28.Method(N.build, J.F1(Gulper_28_build));
Gulper_28.Method(N.blown, J.F3(Gulper_28_blown));
Gulper_28.Method(N.damage, J.F5(Gulper_28_damage));
Gulper_28.Method(N.drink, J.F1(Gulper_28_drink));
Gulper_28.Method(N.hop, J.F0(Gulper_28_hop));
Gulper_28.Method(N.update, J.F2(Gulper_28_update));
Gulper_28.Method(N.pose, J.F1(Gulper_28_pose));
Buffet_29.Setup((Val)M_entities.Gloomling_79);
Buffet_29.ctor = (Fn)J.F3(Buffet_29_ctor).o;
Buffet_29.Method(N.build, J.F1(Buffet_29_build));
Buffet_29.Method(N.notice, J.F1(Buffet_29_notice));
Buffet_29.Method(N.blown, J.F5(Buffet_29_blown));
Buffet_29.Method(N.update, J.F2(Buffet_29_update));
Buffet_29.Method(N.pose, J.F1(Buffet_29_pose));
DOORS_30 = J.A(12077114d, 3828362d, 4880970d, 13672512d, 6965882d);
Doorling_31.Setup((Val)M_entities.Gloomling_79);
Doorling_31.ctor = (Fn)J.F4(Doorling_31_ctor).o;
Doorling_31.Method(N.build, J.F1(Doorling_31_build));
Doorling_31.Method(N.tint, J.F1(Doorling_31_tint));
Doorling_31.Method(N.front, J.F1(Doorling_31_front));
Doorling_31.Method(N.lose, J.F2(Doorling_31_lose));
Doorling_31.Method(N.ignite, J.F1(Doorling_31_ignite));
Doorling_31.Method(N.blown, J.F5(Doorling_31_blown));
Doorling_31.Method(N.damage, J.F5(Doorling_31_damage));
Doorling_31.Method(N.notice, J.F1(Doorling_31_notice));
Doorling_31.Method(N.update, J.F2(Doorling_31_update));
Doorling_31.Method(N.pose, J.F1(Doorling_31_pose));
Hushling_32.Setup((Val)M_entities.Gloomling_79);
Hushling_32.ctor = (Fn)J.F3(Hushling_32_ctor).o;
Hushling_32.Method(N.build, J.F1(Hushling_32_build));
Hushling_32.Method(N.die, J.F2(Hushling_32_die));
Hushling_32.Method(N.update, J.F2(Hushling_32_update));
Hushling_32.Method(N.pose, J.F0(Hushling_32_pose));
WHERE_34 = J.O(L10, J.A((Val)Lamplighter_27, J.A(J.A(18d, 17d), J.A(33d, (-6d)), J.A((-20d), (-18d)))));
return default(Val);
}
public static Val Lamplighter_27_ctor(Val self, Val pos_58, Val scene_59, Val isle_60) { _ = M_entities.Gloomling_79_ctor(self, pos_58, scene_59, isle_60);
_ = J.Set(self, N.hp, ref S[0], 9d);
_ = J.Set(self, N.reward, ref S[1], 8d);
_ = J.Set(self, N.fighter, ref S[4], J.Set(self, N.poise, ref S[3], J.Set(self, N.fearless, ref S[2], true)));
_ = J.Set(self, N.girth, ref S[5], 0.75d);
_ = J.Set(self, N.tall, ref S[6], 3d);
_ = J.Set(self, N.mid, ref S[7], 1.5d);
_ = J.Set(self, N.want, ref S[8], 3.3d);
_ = J.Set(self, N.n, ref S[9], Math.Floor((Lib.Random() * 2d)));
return default(Val);
}
public static Val Lamplighter_27_build(Val self, Val g_61) { _ = J.Set(self, N.rig, ref S[10], M_shapes.lamplighter_41());
_ = J.M(g_61, N.add, ref S[11], J.Get(J.Get(self, N.rig, ref S[12]), N.g, ref S[13]));
_ = J.M(J.Get(g_61, N.scale, ref S[14]), N.setScalar, ref S[15], 0.88d);
_ = J.Set(self, N.lit0, ref S[16], 0d);
return default(Val);
}
public static Val Lamplighter_27_notice(Val self, Val G_62) { _ = M_entities.Gloomling_79_notice(self, G_62);
_ = say_25(G_62, "snuff", "Hey, that's a lamplighter! They're supposed to light the lamps, not put them out!");
return default(Val);
}
public static Val Lamplighter_27_damage(Val self, Val n_63, Val from_64, Val G_65, Val knock_66, Val heavy_67) { bool fire_68 = (J.Eq(J.Get(J.Get(G_65, N.spells, ref S[17]), N.hitKind, ref S[18]), (Val)("fire")) && !J.T(heavy_67));
if (J.T(J.Get(self, N.dead, ref S[19]))) { return (Val)(false);
}
if ((((fire_68 && !J.Eq(J.Get(self, N.mode, ref S[20]), (Val)("glare"))) && (J.Gn(self, N.soak, ref S[22]) <= 0d)) && (J.Gn(self, N.lit0, ref S[24]) < 3d))) { _ = (J.N(J.Set(self, N.lit0, ref S[26], J.Gn(self, N.lit0, ref S[25]) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("chime"), 0.7d);
_ = M_fx.burst_22(J.M(v_19, N.set, ref S[27], J.X(J.Get(self, N.pos, ref S[28]), ref S[29]), (J.Yn(J.Get(self, N.pos, ref S[30]), ref S[31]) + 1.2d), J.Z(J.Get(self, N.pos, ref S[32]), ref S[33])), J.O(L0, 14d, 16765040d, 4d, 0.6d, 0.4d));
_ = J.M(G_65, N.hintOnce, ref S[34], "lamps3", "Ember lights the lamps on its belt. Light all three and it won't be able to see a thing.", 8d);
}
Val r_69 = M_entities.Gloomling_79_damage(self, n_63, from_64, G_65, knock_66, heavy_67);
if (J.T(J.Get(self, N.dead, ref S[35]))) { return r_69;
}
if (J.T(heavy_67)) { _ = J.Set(self, N.mode, ref S[36], "rest");
_ = J.Set(self, N.mt, ref S[37], 1d);
}
if (((J.Gn(self, N.lit0, ref S[38]) == 3d) && !J.Eq(J.Get(self, N.mode, ref S[39]), (Val)("glare")))) { _ = J.M(self, N.letGo, ref S[40], G_65);
_ = J.Set(self, N.mode, ref S[41], "glare");
_ = J.Set(self, N.mt, ref S[42], 4d);
_ = J.Set(self, N.open, ref S[43], 4d);
_ = M_audio.sfx_20((Val)("gong"), 0.5d);
_ = say_25(G_65, "glare", "It can't see! Its own lamps are blinding it!");
}
return r_69;
}
public static Val Lamplighter_27_drink(Val self) { if ((!J.Eq(J.Get(self, N.mode, ref S[44]), (Val)("glare")) && (J.Gn(self, N.lit0, ref S[46]) > 0d))) { _ = J.Set(self, N.lit0, ref S[47], 0d);
_ = M_audio.sfx_20((Val)("burn"), 0.4d);
}
return default(Val);
}
public static Val Lamplighter_27_die(Val self, Val G_70, Val drop_71) { Val was_72 = J.Get(self, N.dead, ref S[48]);
_ = M_entities.Gloomling_79_die(self, G_70, drop_71);
if (J.T(was_72)) { return default(Val);
}
{ double i_73 = 0d;
for (; (i_73 < 3d); i_73++) { { _ = M_fx.burst_22(J.M(v_19, N.set, ref S[49], (J.Xn(J.Get(self, N.pos, ref S[50]), ref S[51]) + ((i_73 - 1d) * 0.5d)), (J.Yn(J.Get(self, N.pos, ref S[52]), ref S[53]) + 1.4d), J.Z(J.Get(self, N.pos, ref S[54]), ref S[55])), J.O(L1, 12d, 16765040d, 2d, 1.6d, 0.5d, 5d));
} } }
_ = say_25(G_70, "lampsout", "Did you see that? Its lamps all came on, right at the end.");
return default(Val);
}
public static Val Lamplighter_27_hits(Val self, Val G_74, Val x_75, Val z_76, Val r_77, Val high_78) { Val pl_79 = J.Get(G_74, N.player, ref S[56]);
if ((((!J.T(J.Get(G_74, N.peace, ref S[57])) && (J.Gn(pl_79, N.iframes, ref S[59]) <= 0d)) && (Lib.Hypot((J.Xn(J.Get(pl_79, N.pos, ref S[64]), ref S[65]) - J.N(x_75)), (J.Zn(J.Get(pl_79, N.pos, ref S[66]), ref S[67]) - J.N(z_76))) < J.N(r_77))) && (Math.Abs((J.Yn(J.Get(pl_79, N.pos, ref S[72]), ref S[73]) - J.Yn(J.Get(self, N.pos, ref S[74]), ref S[75]))) < J.N(high_78)))) { _ = J.M(pl_79, N.hurt, ref S[76], J.Get(self, N.pos, ref S[77]), G_74);
}
return default(Val);
}
public static Val Lamplighter_27_fight(Val self, Val dt_80, Val G_81) { Val p_82 = J.Get(self, N.pos, ref S[78]);
Val pl_83 = J.Get(G_81, N.player, ref S[79]);
double slow_84 = ((J.Gn(self, N.soak, ref S[81]) > 0d) ? 0.5d : 1d);
_ = J.Set(self, N.mt, ref S[83], (J.N(J.Get(self, N.mt, ref S[82])) - J.N(dt_80)));
_ = J.Set(self, N.atkCd, ref S[85], (J.Gn(self, N.atkCd, ref S[84]) - J.N(dt_80)));
Val m_85 = J.Get(self, N.mode, ref S[86]);
Val dk_86 = (((J.T(J.Get(G_81, N.decoy, ref S[87])) && (J.N(J.Get(J.Get(G_81, N.decoy, ref S[90]), N.t, ref S[91])) > 0d)) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_81, N.decoy, ref S[100]), N.pos, ref S[101]), ref S[102]) - J.Xn(p_82, ref S[103])), (J.Zn(J.Get(J.Get(G_81, N.decoy, ref S[104]), N.pos, ref S[105]), ref S[106]) - J.Zn(p_82, ref S[107]))) < 16d)) ? J.Get(J.Get(G_81, N.decoy, ref S[108]), N.pos, ref S[109]) : Val.Null);
Val tq_87 = (J.T(out Val t1, dk_86) ? t1 : J.Get(pl_83, N.pos, ref S[110]));
double dx_88 = (J.Xn(tq_87, ref S[111]) - J.Xn(p_82, ref S[112]));
double dz_89 = (J.Zn(tq_87, ref S[113]) - J.Zn(p_82, ref S[114]));
double d_90 = (J.T(out double t2, Lib.Hypot(dx_88, dz_89)) ? t2 : 0.01d);
double ux_91 = (dx_88 / d_90);
double uz_92 = (dz_89 / d_90);
double face_93 = Lib.Atan2(ux_91, uz_92);
_ = J.Set(self, N.open, ref S[116], ((J.Eq(m_85, (Val)("stuck")) || J.Eq(m_85, (Val)("glare"))) ? Lib.Max(0.01d, J.N(J.Get(self, N.mt, ref S[115]))) : 0d));
if (J.Eq(m_85, (Val)("glare"))) { if ((J.N(J.Get(self, N.mt, ref S[118])) <= 0d)) { _ = J.Set(self, N.lit0, ref S[119], 0d);
_ = J.Set(self, N.open, ref S[120], 0d);
_ = J.Set(self, N.mode, ref S[121], "stalk");
_ = J.Set(self, N.atkCd, ref S[122], 0.6d);
}
return (Val)(true);
}
if (J.Eq(m_85, (Val)("swing"))) { double fx_99 = J.Xn(J.Get(self, N.lunge, ref S[123]), ref S[124]);
double fz_100 = J.Zn(J.Get(self, N.lunge, ref S[125]), ref S[126]);
if (J.Eq(J.Get(self, N.att, ref S[127]), (Val)("sweep"))) { _ = J.M(self, N.step, ref S[128], fx_99, fz_100, dt_80, G_81, 4d);
if (((J.N(J.Get(self, N.mt, ref S[130])) > 0.08d) && (J.N(J.Get(self, N.mt, ref S[132])) < 0.36d))) { double e_101 = Lib.Hypot((J.Xn(J.Get(pl_83, N.pos, ref S[133]), ref S[134]) - J.Xn(p_82, ref S[135])), (J.Zn(J.Get(pl_83, N.pos, ref S[136]), ref S[137]) - J.Zn(p_82, ref S[138])));
if (((e_101 < 1d) || (((((J.Xn(J.Get(pl_83, N.pos, ref S[145]), ref S[146]) - J.Xn(p_82, ref S[147])) * fx_99) + ((J.Zn(J.Get(pl_83, N.pos, ref S[148]), ref S[149]) - J.Zn(p_82, ref S[150])) * fz_100)) / e_101) > (-0.25d)))) { _ = J.M(self, N.hits, ref S[151], G_81, J.X(p_82, ref S[152]), J.Z(p_82, ref S[153]), 4d, 1.2d);
}
}
}
if ((J.N(J.Get(self, N.mt, ref S[155])) <= 0d)) { _ = J.M(self, N.letGo, ref S[156], G_81);
if (J.Eq(J.Get(self, N.att, ref S[157]), (Val)("slam"))) { double x_102 = (J.Xn(p_82, ref S[158]) + (fx_99 * 3d));
double z_103 = (J.Zn(p_82, ref S[159]) + (fz_100 * 3d));
_ = M_audio.sfx_20((Val)("gong"), 0.6d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_81, N.shake, ref S[160], 0.3d);
_ = M_fx.burst_22(J.M(v_19, N.set, ref S[161], x_102, (J.Yn(p_82, ref S[162]) + 0.3d), z_103), J.O(L2, 26d, 14205088d, 7d, 0.5d, 0.5d, true));
_ = J.M(self, N.hits, ref S[163], G_81, x_102, z_103, 2d, 1.8d);
_ = J.Set(self, N.mode, ref S[164], "stuck");
_ = J.Set(self, N.mt, ref S[165], 1.5d);
} else { _ = J.Set(self, N.mode, ref S[166], "rest");
_ = J.Set(self, N.mt, ref S[167], 0.9d);
}
}
return (Val)(true);
}
if ((J.Eq(m_85, (Val)("stuck")) || J.Eq(m_85, (Val)("rest")))) { if ((J.N(J.Get(self, N.mt, ref S[169])) <= 0d)) { _ = J.Set(self, N.open, ref S[170], 0d);
_ = J.Set(self, N.mode, ref S[171], "stalk");
_ = J.Set(self, N.atkCd, ref S[172], (0.8d + (Lib.Random() * 0.6d)));
}
return (Val)(true);
}
if ((J.Gn(self, N.stun, ref S[174]) > 0d)) { _ = J.M(self, N.letGo, ref S[175], G_81);
if (!J.Eq(J.Get(self, N.mode, ref S[176]), (Val)("roam"))) { _ = J.Set(self, N.mode, ref S[177], "stalk");
}
return (Val)(true);
}
if (J.Eq(m_85, (Val)("tell"))) { if ((J.N(J.Get(self, N.mt, ref S[179])) > 0.2d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[182]), N.rotation, ref S[183]), N.y, ref S[184], face_93);
_ = J.M(J.Get(self, N.lunge, ref S[185]), N.set, ref S[186], ux_91, 0d, uz_92);
if ((d_90 > 3d)) { _ = J.M(self, N.step, ref S[187], ux_91, uz_92, dt_80, G_81, (2.4d * slow_84));
}
}
if ((J.N(J.Get(self, N.mt, ref S[189])) <= 0d)) { _ = J.Set(self, N.mode, ref S[190], "swing");
_ = J.Set(self, N.mt, ref S[192], (J.Eq(J.Get(self, N.att, ref S[191]), (Val)("slam")) ? 0.16d : 0.44d));
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
return (Val)(true);
}
if (J.T(J.Get(self, N.errand, ref S[193]))) { Val q_104 = J.Get(self, N.errand, ref S[194]);
double ex_105 = (J.Xn(J.Get(q_104, N.pos, ref S[195]), ref S[196]) - J.Xn(p_82, ref S[197]));
double ez_106 = (J.Zn(J.Get(q_104, N.pos, ref S[198]), ref S[199]) - J.Zn(p_82, ref S[200]));
double e_107 = (J.T(out double t4, Lib.Hypot(ex_105, ez_106)) ? t4 : 1d);
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[203]), N.rotation, ref S[204]), N.y, ref S[205], Lib.Atan2(ex_105, ez_106));
if ((e_107 > (J.Gn(q_104, N.r, ref S[207]) + 1.1d))) { _ = J.M(self, N.step, ref S[208], (ex_105 / e_107), (ez_106 / e_107), dt_80, G_81, 5d);
}
return (Val)(true);
}
bool sees_94 = (((!J.T(J.Get(G_81, N.peace, ref S[209])) && !J.T(J.Get(pl_83, N.frozen, ref S[210]))) && (Math.Abs((J.Yn(tq_87, ref S[213]) - J.Yn(p_82, ref S[214]))) < 6d)) && !(J.T(J.Get(G_81, N.masked, ref S[215])) && !J.T(dk_86)));
if ((!sees_94 || (d_90 > 20d))) { _ = J.M(self, N.letGo, ref S[216], G_81);
_ = J.Set(self, N.mode, ref S[217], "roam");
return (Val)(false);
}
if (J.Eq(m_85, (Val)("roam"))) { if ((d_90 > 15d)) { return (Val)(false);
}
_ = J.M(self, N.notice, ref S[218], G_81);
}
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[221]), N.rotation, ref S[222]), N.y, ref S[223], face_93);
double near_95 = ((d_90 < (J.N(J.Get(self, N.want, ref S[225])) - 0.7d)) ? (-1d) : ((d_90 > J.N(J.Add(J.Get(self, N.want, ref S[227]), (Val)(0.9d)))) ? 1d : 0d));
double mx_96 = ((ux_91 * near_95) - ((uz_92 * J.N(J.Get(self, N.side, ref S[228]))) * 0.45d));
double mz_97 = ((uz_92 * near_95) + ((ux_91 * J.N(J.Get(self, N.side, ref S[229]))) * 0.45d));
double l_98 = (J.T(out double t7, Lib.Hypot(mx_96, mz_97)) ? t7 : 1d);
if (!J.T(J.M(self, N.step, ref S[230], (mx_96 / l_98), (mz_97 / l_98), dt_80, G_81, (((d_90 > 7d) ? 4.6d : 2.8d) * slow_84)))) { _ = J.Set(self, N.side, ref S[232], (J.N(J.Get(self, N.side, ref S[231])) * (-1d)));
}
if ((((((J.Gn(self, N.atkCd, ref S[234]) <= 0d) && (d_90 < 4.8d)) && !J.T(J.Get(G_81, N.gloomTurn, ref S[235]))) && !(J.Gn(G_81, N.gloomRest, ref S[237]) > 0d)) && (Math.Abs((J.Yn(tq_87, ref S[240]) - J.Yn(p_82, ref S[241]))) < 1.8d))) { _ = J.Set(G_81, N.gloomTurn, ref S[242], self);
_ = J.Set(self, N.att, ref S[245], (J.T(((J.N(J.Set(self, N.n, ref S[244], J.N(J.Get(self, N.n, ref S[243])) + 1d)) - 1d) % 2d)) ? "sweep" : "slam"));
_ = J.Set(self, N.mode, ref S[246], "tell");
_ = J.Set(self, N.tellT, ref S[248], (J.Eq(J.Get(self, N.att, ref S[247]), (Val)("slam")) ? 0.85d : 0.7d));
_ = J.Set(self, N.mt, ref S[250], J.Get(self, N.tellT, ref S[249]));
_ = J.M(J.Get(self, N.lunge, ref S[251]), N.set, ref S[252], ux_91, 0d, uz_92);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
if (J.Eq(J.Get(self, N.att, ref S[253]), (Val)("sweep"))) { _ = J.M(G_81, N.hintOnce, ref S[254], "sweep", "It's swinging low! Jump over it, or roll through.", 5d);
}
}
return (Val)(true);
}
public static Val Lamplighter_27_pose(Val self, Val dt_108) { _ = M_shapes.poseLamplighter_43(self, dt_108);
return default(Val);
}
public static Val Gulper_28_ctor(Val self, Val pos_109, Val scene_110, Val isle_111) { _ = M_entities.Gloomling_79_ctor(self, pos_109, scene_110, isle_111);
_ = J.Set(self, N.hp, ref S[255], 4d);
_ = J.Set(self, N.reward, ref S[256], 6d);
_ = J.Set(self, N.mode, ref S[257], "sit");
_ = J.Set(self, N.mt, ref S[258], (1.5d + (Lib.Random() * 2d)));
_ = J.Set(self, N.full, ref S[259], 0d);
_ = J.Set(self, N.swell, ref S[260], 0d);
_ = J.Set(self, N.girth, ref S[261], 1.1d);
_ = J.Set(self, N.tall, ref S[262], 1.9d);
_ = J.Set(self, N.sink, ref S[263], 0d);
_ = J.Set(self, N.wetHurts, ref S[265], J.Set(self, N.poise, ref S[264], true));
return default(Val);
}
public static Val Gulper_28_build(Val self, Val g_112) { _ = J.Set(self, N.body, ref S[284], part_24("gulper", J.F1((_12, s_113) => { double back_114 = default(double);
Val belly_115 = default(Val);
Val b_116 = default(Val);
back_114 = 2899782d;
belly_115 = (Val)new Three.Color(9412746d);
b_116 = (Val)new Three.Color(back_114);
_ = J.M(s_113, N.add, ref S[266], M_beasts.egg_8(1.15d, 0.82d, 1.05d, J.F2((_13, q_117, u_118) => { if ((J.Yn(u_118, ref S[268]) < 0d)) { _ = J.Set(q_117, N.y, ref S[270], (J.Yn(q_117, ref S[269]) * 0.8d));
}
_ = J.Set(q_117, N.x, ref S[273], (J.Xn(q_117, ref S[271]) * (1d + (0.16d * Lib.Max(0d, (-J.Yn(u_118, ref S[272])))))));
return default(Val);
}), 34d, default(Val)), J.F1((_14, q_119) => (((J.Yn(q_119, ref S[275]) < 0.1d) && (J.Zn(q_119, ref S[277]) > 0.1d)) ? belly_115 : b_116)), J.A(0d, 0.72d, 0d));
_ = J.M(s_113, N.add, ref S[278], M_beasts.tube_10(J.A(J.A((-0.92d), 0.9d, 0.5d), J.A((-0.5d), 0.78d, 0.98d), J.A(0d, 0.74d, 1.12d), J.A(0.5d, 0.78d, 0.98d), J.A(0.92d, 0.9d, 0.5d)), J.A(0.05d, 0.1d, 0.11d, 0.1d, 0.05d), 10d, 30d, default(Val)), 1713708d);
_ = J.M(s_113, N.pair, ref S[279], J.F1((_15, e_120) => { _ = J.M(s_113, N.add, ref S[280], M_beasts.egg_8(0.32d, 0.34d, 0.32d, Val.Null, 18d, default(Val)), back_114, J.A((J.N(e_120) * 0.52d), 1.42d, 0.35d));
_ = J.M(s_113, N.add, ref S[281], M_beasts.egg_8(0.42d, 0.3d, 0.62d, Val.Null, 18d, default(Val)), back_114, J.A((J.N(e_120) * 0.98d), 0.3d, (-0.1d)), J.A(0d, (J.N(e_120) * 0.5d), 0d));
_ = J.M(s_113, N.add, ref S[282], M_beasts.egg_8(0.3d, 0.12d, 0.42d, Val.Null, 14d, default(Val)), 3953240d, J.A((J.N(e_120) * 0.85d), 0.1d, 0.72d), J.A(0d, (J.N(e_120) * 0.4d), 0d));
return default(Val);
}));
{ double i_121 = 0d;
for (; (i_121 < 9d); i_121++) { { double a_122 = (i_121 * 2.4d);
double r_123 = (0.25d + (0.07d * i_121));
_ = J.M(s_113, N.add, ref S[283], M_beasts.egg_8(0.11d, 0.07d, 0.11d, Val.Null, 10d, default(Val)), 4677738d, J.A((Lib.Cos(a_122) * r_123), (1.44d - (r_123 * 0.35d)), ((Lib.Sin(a_122) * r_123) - 0.25d)));
} } }
return default(Val);
}), M_entities.gloomMat_68(J.O(L3, 16777215d, 660504d, true, 6992056d)), g_112));
_ = eyes_26(self, 0.22d, 0.52d, 1.46d, 0.58d, 16770202d, 0.1d);
return default(Val);
}
public static Val Gulper_28_blown(Val self, Val G_124, Val fx_125, Val fz_126) { if ((J.N(J.Get(self, N.sink, ref S[286])) > 0.5d)) { return default(Val);
}
_ = J.M(self, N.damage, ref S[287], 1d, J.M(J.M(v2_20, N.set, ref S[288], (J.Xn(J.Get(self, N.pos, ref S[289]), ref S[290]) - J.N(fx_125)), J.Y(J.Get(self, N.pos, ref S[291]), ref S[292]), (J.Zn(J.Get(self, N.pos, ref S[293]), ref S[294]) - J.N(fz_126))), N.clone, ref S[295]), G_124, 1d);
if (((J.Gn(self, N.soak, ref S[297]) > 0d) && !J.T(J.Get(self, N.dead, ref S[298])))) { _ = J.M(self, N.freeze, ref S[299], G_124);
}
return default(Val);
}
public static Val Gulper_28_damage(Val self, Val n_127, Val from_128, Val G_129, Val knock_130, Val heavy_131) { if ((J.N(J.Get(self, N.sink, ref S[301])) > 0.6d)) { return (Val)(false);
}
if (J.T(J.Get(self, N.returned, ref S[302]))) { _ = (n_127 = (Val)(9d));
_ = say_25(G_129, "gulp2", "Ha! Right back where it came from!");
}
Val r_132 = M_entities.Gloomling_79_damage(self, n_127, from_128, G_129, knock_130, heavy_131);
if ((((J.T(r_132) && !J.T(J.Get(self, N.dead, ref S[303]))) && !(J.N(J.Get(self, N.frozen, ref S[305])) > 0d)) && !J.Eq(J.Get(self, N.mode, ref S[306]), (Val)("duck")))) { _ = J.Set(self, N.mode, ref S[307], "duck");
_ = J.Set(self, N.mt, ref S[308], 0.9d);
}
return r_132;
}
public static Val Gulper_28_drink(Val self, Val G_133) { if ((J.N(J.Get(self, N.sink, ref S[310])) > 0.6d)) { return default(Val);
}
_ = (J.N(J.Set(self, N.full, ref S[312], J.N(J.Get(self, N.full, ref S[311])) + 1d)) - 1d);
_ = J.Set(self, N.soak, ref S[315], ((J.N(J.Get(self, N.full, ref S[314])) > 1d) ? 0d : 3d));
_ = M_audio.sfx_20((Val)("tide"), 0.7d);
if ((J.N(J.Get(self, N.full, ref S[317])) < 2d)) { _ = J.M(G_133, N.hintOnce, ref S[318], "gulper", "It drank that! It's looking very full. One more splash ought to do it.", 7d);
return default(Val);
}
Val p_134 = J.M(J.Get(self, N.pos, ref S[319]), N.clone, ref S[320]);
_ = J.M(self, N.die, ref S[321], G_133, true);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = J.M(G_133, N.shake, ref S[322], 0.4d);
_ = M_fx.burst_22(J.M(J.M(p_134, N.clone, ref S[323]), N.setY, ref S[324], (J.Yn(p_134, ref S[325]) + 1d)), J.O(L4, 80d, 11068671d, 11d, 1d, 0.6d, 6d, 10d));
{ Arr t8 = J.It(J.Get(G_133, N.gloomlings, ref S[326])); for (int it8 = 0; it8 < t8.n; it8++) { Val g_135 = t8.a[it8];
{ if ((((!J.T(J.Get(g_135, N.dead, ref S[327])) && !J.T(J.Get(g_135, N.boss, ref S[328]))) && (Lib.Hypot((J.Xn(J.Get(g_135, N.pos, ref S[335]), ref S[336]) - J.Xn(p_134, ref S[337])), (J.Zn(J.Get(g_135, N.pos, ref S[338]), ref S[339]) - J.Zn(p_134, ref S[340]))) < 5d)) && (Math.Abs((J.Yn(J.Get(g_135, N.pos, ref S[344]), ref S[345]) - J.Yn(p_134, ref S[346]))) < 3d))) { if (J.T(J.Get(g_135, N.drink, ref S[347]))) { _ = J.M(g_135, N.drink, ref S[348], G_133);
} else { _ = J.M(g_135, N.damage, ref S[349], 2d, p_134, G_133, 9d);
_ = J.Set(g_135, N.soak, ref S[350], 5d);
}
}
} } }
return default(Val);
}
public static Val Gulper_28_hop(Val self) { { double i_136 = 0d;
for (; (i_136 < 12d); i_136++) { { double a_137 = (Lib.Random() * 6.283d);
double r_138 = (4d + (Lib.Random() * 6d));
double x_139 = (J.Xn(J.Get(self, N.home, ref S[351]), ref S[352]) + (Lib.Cos(a_137) * r_138));
double z_140 = (J.Zn(J.Get(self, N.home, ref S[353]), ref S[354]) + (Lib.Sin(a_137) * r_138));
double y_141 = M_world.groundAt_145(x_139, z_140, (J.Yn(J.Get(self, N.home, ref S[355]), ref S[356]) + 2d));
if ((((y_141 > (-100000000d)) && (Math.Abs((y_141 - J.Yn(J.Get(self, N.home, ref S[359]), ref S[360]))) < 2.5d)) && clear_33(x_139, z_140, y_141, 1.4d))) { _ = J.M(J.Get(self, N.pos, ref S[361]), N.set, ref S[362], x_139, y_141, z_140);
return default(Val);
}
} } }
return default(Val);
}
public static Val Gulper_28_update(Val self, Val dt_142, Val G_143) { if (J.T(J.Get(self, N.dead, ref S[363]))) { return default(Val);
}
_ = J.M(self, N.timers, ref S[364], dt_142);
if (J.T(J.Get(self, N.dead, ref S[365]))) { return default(Val);
}
Val p_144 = J.Get(self, N.pos, ref S[366]);
Val pl_145 = J.Get(G_143, N.player, ref S[367]);
if ((J.T(J.M(self, N.fall, ref S[368], dt_142, G_143)) || (J.Gn(self, N.stun, ref S[370]) > 0d))) { if (!J.T(J.Get(self, N.dead, ref S[371]))) { _ = J.M(self, N.pose, ref S[372], dt_142);
}
return default(Val);
}
double dx_146 = (J.Xn(J.Get(pl_145, N.pos, ref S[373]), ref S[374]) - J.Xn(p_144, ref S[375]));
double dz_147 = (J.Zn(J.Get(pl_145, N.pos, ref S[376]), ref S[377]) - J.Zn(p_144, ref S[378]));
double d_148 = Lib.Hypot(dx_146, dz_147);
bool sees_149 = (((!J.T(J.Get(G_143, N.peace, ref S[379])) && (d_148 < 24d)) && (Math.Abs((J.Yn(J.Get(pl_145, N.pos, ref S[383]), ref S[384]) - J.Yn(p_144, ref S[385]))) < 7d)) && !J.T(J.Get(G_143, N.masked, ref S[386])));
_ = J.Set(self, N.mt, ref S[388], (J.N(J.Get(self, N.mt, ref S[387])) - J.N(dt_142)));
if (J.Eq(J.Get(self, N.mode, ref S[389]), (Val)("duck"))) { _ = J.Set(self, N.sink, ref S[391], Lib.Min(1d, J.N(J.Add(J.Get(self, N.sink, ref S[390]), (Val)((J.N(dt_142) * 5d))))));
if ((Lib.Random() < (J.N(dt_142) * 20d))) { _ = M_fx.spawn_19(J.M(v_19, N.set, ref S[392], ((J.Xn(p_144, ref S[393]) + Lib.Random()) - 0.5d), (J.Yn(p_144, ref S[394]) + 0.1d), ((J.Zn(p_144, ref S[395]) + Lib.Random()) - 0.5d)), J.O(L5, 0d, 2.5d, 0d), J.O(L6, 9083528d, 0.5d, 0.4d, 8d));
}
if ((J.N(J.Get(self, N.mt, ref S[397])) <= 0d)) { _ = J.M(self, N.hop, ref S[398]);
_ = J.Set(self, N.mode, ref S[399], "sit");
_ = J.Set(self, N.mt, ref S[400], 1d);
_ = M_audio.sfx_20((Val)("splash"), 0.5d);
_ = M_fx.burst_22(p_144, J.O(L1, 18d, 9083528d, 5d, 0.5d, 0.45d, 3d));
}
} else { _ = J.Set(self, N.sink, ref S[402], Lib.Max(0d, (J.N(J.Get(self, N.sink, ref S[401])) - (J.N(dt_142) * 6d))));
if ((d_148 < 26d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[405]), N.rotation, ref S[406]), N.y, ref S[407], Lib.Atan2(dx_146, dz_147));
}
if (sees_149) { _ = say_25(G_143, "gulp", "So that's where the lake went. They drank it!");
}
if (J.Eq(J.Get(self, N.mode, ref S[408]), (Val)("sit"))) { if ((sees_149 && (d_148 < 2.6d))) { _ = J.Set(self, N.near, ref S[410], J.Add((J.T(out Val t10, J.Get(self, N.near, ref S[409])) ? t10 : (Val)(0d)), dt_142));
} else { _ = J.Set(self, N.near, ref S[411], 0d);
}
if ((J.N(J.Get(self, N.near, ref S[413])) > 1.1d)) { _ = J.Set(self, N.near, ref S[414], 0d);
_ = J.Set(self, N.mode, ref S[415], "duck");
_ = J.Set(self, N.mt, ref S[416], 0.9d);
} else if ((sees_149 && (J.N(J.Get(self, N.mt, ref S[418])) <= 0d))) { _ = J.Set(self, N.mode, ref S[419], "tell");
_ = J.Set(self, N.mt, ref S[420], 0.75d);
_ = M_audio.sfx_20((Val)("growl"), 0.6d);
}

} else if ((J.Eq(J.Get(self, N.mode, ref S[421]), (Val)("tell")) && (J.N(J.Get(self, N.mt, ref S[423])) <= 0d))) { _ = J.Set(self, N.mode, ref S[424], "sit");
_ = J.Set(self, N.mt, ref S[425], (2.4d + Lib.Random()));
Val from_150 = (Val)new Three.Vector3((J.Xn(p_144, ref S[426]) + ((dx_146 / d_148) * 1.3d)), (J.Yn(p_144, ref S[427]) + 1.1d), (J.Zn(p_144, ref S[428]) + ((dz_147 / d_148) * 1.3d)));
_ = J.M(J.Get(G_143, N.fight, ref S[429]), N.shoot, ref S[430], self, from_150, J.M(v2_20, N.set, ref S[431], (J.Xn(J.Get(pl_145, N.pos, ref S[432]), ref S[433]) + (J.Xn(J.Get(pl_145, N.vel, ref S[434]), ref S[435]) * 0.25d)), (J.Yn(J.Get(pl_145, N.pos, ref S[436]), ref S[437]) + 0.9d), (J.Zn(J.Get(pl_145, N.pos, ref S[438]), ref S[439]) + (J.Zn(J.Get(pl_145, N.vel, ref S[440]), ref S[441]) * 0.25d))), 15d, 10139808d, 0.12d);
_ = J.M(G_143, N.hintOnce, ref S[442], "bat", "Swing your staff as the shot gets to you, and you'll knock it right back.", 9d);
}

}
_ = J.M(self, N.pose, ref S[443], dt_142);
return default(Val);
}
public static Val Gulper_28_pose(Val self, Val dt_151) { Val p_152 = J.Get(self, N.pos, ref S[444]);
double t_153 = (J.Eq(J.Get(self, N.mode, ref S[445]), (Val)("tell")) ? (1d - (Lib.Max(0d, J.N(J.Get(self, N.mt, ref S[446]))) / 0.75d)) : 0d);
_ = J.Set(self, N.swell, ref S[450], J.Add(J.Get(self, N.swell, ref S[447]), (Val)(((((J.T(J.Get(self, N.full, ref S[448])) ? 0.28d : 0d) + (t_153 * 0.22d)) - J.N(J.Get(self, N.swell, ref S[449]))) * Lib.Min(1d, (J.N(dt_151) * 9d))))));
double b_154 = (Lib.Sin((J.N(J.Get(self, N.t, ref S[451])) * 2.4d)) * 0.025d);
Val s_155 = J.Add((Val)(1d), J.Get(self, N.swell, ref S[452]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[453]), N.position, ref S[454]), N.set, ref S[455], J.X(p_152, ref S[456]), (J.Yn(p_152, ref S[457]) - (J.N(J.Get(self, N.sink, ref S[458])) * 2.1d)), J.Z(p_152, ref S[459]));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[460]), N.scale, ref S[461]), N.set, ref S[462], J.Add(s_155, (Val)(b_154)), (((J.N(s_155) - b_154) * ((J.Gn(self, N.hitT, ref S[464]) > 0d) ? 0.82d : 1d)) * (1d - (t_153 * 0.12d))), J.Add(s_155, (Val)(b_154)));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[467]), N.rotation, ref S[468]), N.x, ref S[469], ((-0.28d) * t_153));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[470]), N.material, ref S[471]), N.emissive, ref S[472]), N.setHex, ref S[473], ((J.Gn(self, N.hitT, ref S[475]) > 0d) ? 16777215d : ((t_153 > 0d) ? 2771514d : 660504d)));
return default(Val);
}
public static Val Buffet_29_ctor(Val self, Val pos_156, Val scene_157, Val isle_158) { _ = M_entities.Gloomling_79_ctor(self, pos_156, scene_157, isle_158);
_ = J.Set(self, N.fighter, ref S[477], J.Set(self, N.poise, ref S[476], true));
_ = J.Set(self, N.hp, ref S[478], 7d);
_ = J.Set(self, N.reward, ref S[479], 7d);
_ = J.Set(self, N.girth, ref S[480], 1d);
_ = J.Set(self, N.tall, ref S[481], 2.1d);
_ = J.Set(self, N.reach, ref S[482], 1.9d);
_ = J.Set(self, N.rush, ref S[483], 23d);
_ = J.Set(self, N.lungeT, ref S[484], 0.85d);
_ = J.Set(self, N.tellT, ref S[485], 0.85d);
_ = J.Set(self, N.far, ref S[486], 13d);
_ = J.Set(self, N.want, ref S[487], 9d);
_ = J.Set(self, N.side, ref S[488], ((Lib.Random() < 0.5d) ? (-1d) : 1d));
return default(Val);
}
public static Val Buffet_29_build(Val self, Val g_159) { _ = J.Set(self, N.body, ref S[501], part_24("buffet", J.F1((_24, s_160) => { double dark_161 = 2894404d;
double wool_162 = 6975122d;
_ = J.M(s_160, N.add, ref S[489], M_beasts.egg_8(0.8d, 0.72d, 1.05d, Val.Null, 30d, default(Val)), dark_161, J.A(0d, 0.95d, (-0.15d)));
_ = J.MN(s_160, N.shag, ref S[490], J.L(J.A(0d, 1d, (-0.2d)), J.A(0.84d, 0.76d, 1.05d), 260d, 0.36d, 0.17d, wool_162, 0.55d, J.F1((_25, u_163) => (Val)(((J.Yn(u_163, ref S[492]) > (-0.5d)) && (J.Zn(u_163, ref S[494]) < 0.75d)))), 5d));
_ = J.M(s_160, N.add, ref S[495], M_beasts.egg_8(0.46d, 0.5d, 0.58d, J.F2((_26, q_164, u_165) => { if ((J.Zn(u_165, ref S[497]) > 0d)) { _ = J.Set(q_164, N.x, ref S[500], (J.Xn(q_164, ref S[498]) * (1d - (0.25d * J.Zn(u_165, ref S[499])))));
}
return default(Val);
}), 24d, default(Val)), dark_161, J.A(0d, 1.15d, 0.95d));
return default(Val);
}), M_entities.gloomMat_68(J.O(L3, 16777215d, 1052702d, true, 9423103d)), g_159));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[504]), N.position, ref S[505]), N.y, ref S[506], 0d);
_ = J.Set(self, N.horns, ref S[509], part_24("buffetH", J.F1((_27, s_166) => J.M(s_166, N.pair, ref S[507], J.F1((_28, e_167) => J.M(s_166, N.add, ref S[508], M_beasts.tube_10(J.A(J.A((J.N(e_167) * 0.2d), 1.5d, 0.95d), J.A((J.N(e_167) * 0.62d), 1.75d, 0.7d), J.A((J.N(e_167) * 0.95d), 1.45d, 0.45d), J.A((J.N(e_167) * 0.9d), 1d, 0.65d), J.A((J.N(e_167) * 0.66d), 0.95d, 1.05d), J.A((J.N(e_167) * 0.72d), 1.15d, 1.3d)), J.A(0.2d, 0.2d, 0.17d, 0.14d, 0.1d, 0.03d), 14d, 44d, J.F1((_29, t_168) => (Val)((1d + (0.09d * Lib.Sin((J.N(t_168) * 90d))))))), 14208432d)))), cloth_23(), g_159));
_ = J.Set(self, N.legs, ref S[515], J.M(J.A(J.A((-0.4d), 0.45d), J.A(0.4d, 0.45d), J.A((-0.4d), (-0.7d)), J.A(0.4d, (-0.7d))), N.map, ref S[510], J.F1((_30, p30_0) => { Val x_169 = J.At(p30_0, 0d);
Val z_170 = J.At(p30_0, 1d);
Val l_171 = part_24("buffetL", J.F1((_31, s_172) => { _ = J.M(s_172, N.add, ref S[511], M_beasts.tube_10(J.A(J.A(0d, 0.1d, 0d), J.A(0d, (-0.3d), 0.03d), J.A(0d, (-0.58d), 0d)), J.A(0.15d, 0.1d, 0.1d), 10d, 12d, default(Val)), 2368058d);
_ = J.M(s_172, N.add, ref S[512], M_beasts.egg_8(0.13d, 0.09d, 0.16d, Val.Null, 12d, default(Val)), 11050112d, J.A(0d, (-0.6d), 0.03d));
return default(Val);
}), cloth_23(), g_159);
_ = J.M(J.Get(l_171, N.position, ref S[513]), N.set, ref S[514], x_169, 0.66d, z_170);
return l_171;
})));
_ = eyes_26(self, 0.13d, 0.27d, 1.28d, 1.4d, 15788287d, 0.25d);
return default(Val);
}
public static Val Buffet_29_notice(Val self, Val G_173) { _ = M_entities.Gloomling_79_notice(self, G_173);
_ = say_25(G_173, "buffet", "They used to race the wind up here. There isn't any now, so they just charge at nothing. Watch out!");
return default(Val);
}
public static Val Buffet_29_blown(Val self, Val G_174, Val fx_175, Val fz_176, Val sp_177, Val up_178) { if (!J.Eq(J.Get(self, N.mode, ref S[516]), (Val)("lunge"))) { _ = M_entities.Gloomling_79_blown(self, G_174, fx_175, fz_176, sp_177, up_178);
return default(Val);
}
double s_179 = Lib.Max(20d, J.N(J.M(J.Get(self, N.lunge, ref S[517]), N.length, ref S[518])));
_ = J.M(J.Get(self, N.lunge, ref S[519]), N.set, ref S[520], (J.N(fx_175) * s_179), 0d, (J.N(fz_176) * s_179));
_ = J.Set(self, N.mt, ref S[521], 0.9d);
_ = J.Set(self, N.turned, ref S[522], true);
_ = J.Set(self, N.beaten, ref S[523], false);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(G_174, N.slowMo, ref S[524], 0.2d);
_ = M_fx.burst_22(J.M(v_19, N.set, ref S[525], J.X(J.Get(self, N.pos, ref S[526]), ref S[527]), (J.Yn(J.Get(self, N.pos, ref S[528]), ref S[529]) + 1d), J.Z(J.Get(self, N.pos, ref S[530]), ref S[531])), J.O(L0, 30d, 13627647d, 8d, 0.5d, 0.5d));
_ = J.M(G_174, N.hintOnce, ref S[532], "buffet-turn", "The wind turned it right around!", 4d);
return default(Val);
}
public static Val Buffet_29_update(Val self, Val dt_180, Val G_181) { _ = M_entities.Gloomling_79_update(self, dt_180, G_181);
if ((J.T(J.Get(self, N.dead, ref S[533])) || !J.Eq(J.Get(self, N.mode, ref S[534]), (Val)("lunge")))) { if ((J.T(J.Get(self, N.turned, ref S[535])) && !J.T(J.Get(self, N.dead, ref S[536])))) { _ = J.Set(self, N.turned, ref S[537], false);
_ = J.M(self, N.tumble, ref S[538], G_181, false);
}
return default(Val);
}
if (J.T(J.Get(self, N.turned, ref S[539]))) { { Arr t14 = J.It(J.Get(G_181, N.gloomlings, ref S[540])); for (int it14 = 0; it14 < t14.n; it14++) { Val g_182 = t14.a[it14];
{ if (((((!J.Eq(g_182, self) && !J.T(J.Get(g_182, N.dead, ref S[541]))) && !J.T(J.Get(g_182, N.boss, ref S[542]))) && (Lib.Hypot((J.Xn(J.Get(g_182, N.pos, ref S[551]), ref S[552]) - J.Xn(J.Get(self, N.pos, ref S[553]), ref S[554])), (J.Zn(J.Get(g_182, N.pos, ref S[555]), ref S[556]) - J.Zn(J.Get(self, N.pos, ref S[557]), ref S[558]))) < 2d)) && (Math.Abs((J.Yn(J.Get(g_182, N.pos, ref S[563]), ref S[564]) - J.Yn(J.Get(self, N.pos, ref S[565]), ref S[566]))) < 2d))) { _ = J.M(g_182, N.damage, ref S[567], 3d, J.M(J.Get(self, N.pos, ref S[568]), N.clone, ref S[569]), G_181, 14d);
}
} } }
}
return default(Val);
}
public static Val Buffet_29_pose(Val self, Val dt_183) { Val m_184 = default(Val);
double run_185 = default(double);
_ = M_entities.Gloomling_79_pose(self, dt_183);
_ = J.Set(J.Get(J.Get(self, N.body, ref S[572]), N.position, ref S[573]), N.y, ref S[574], 0d);
m_184 = J.Get(self, N.mode, ref S[575]);
run_185 = (J.Eq(m_184, (Val)("lunge")) ? 26d : (J.Eq(m_184, (Val)("tell")) ? 0d : (J.Eq(m_184, (Val)("down")) ? 0d : 9d)));
_ = J.M(J.Get(self, N.legs, ref S[576]), N.forEach, ref S[577], J.F2((_36, l_186, i_187) => { _ = J.Set(J.Get(l_186, N.rotation, ref S[581]), N.x, ref S[582], ((J.Eq(m_184, (Val)("tell")) && J.Eq(i_187, (Val)(1d))) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[579])) * 16d)) * 0.8d) : (Lib.Sin(((J.N(J.Get(self, N.t, ref S[580])) * run_185) + (J.T((J.N(i_187) % 3d)) ? Math.PI : 0d))) * (J.T(run_185) ? 0.6d : 0d))));
return default(Val);
}));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[585]), N.rotation, ref S[586]), N.x, ref S[587], (J.Eq(m_184, (Val)("lunge")) ? 0.18d : (J.Eq(m_184, (Val)("tell")) ? 0.12d : 0d)));
return default(Val);
}
public static Val Doorling_31_ctor(Val self, Val pos_188, Val scene_189, Val isle_190, Val p37_3) { Val n_191 = J.Def(p37_3) ? p37_3 : (Val)(0d);
_ = M_entities.Gloomling_79_ctor(self, pos_188, scene_189, isle_190);
_ = J.Set(self, N.fighter, ref S[588], true);
_ = J.Set(self, N.door, ref S[589], 5d);
_ = J.Set(self, N.reward, ref S[590], 6d);
_ = J.Set(self, N.reach, ref S[591], 1.9d);
_ = J.Set(self, N.rush, ref S[592], 13d);
_ = J.Set(self, N.yaw, ref S[593], (Lib.Random() * 6d));
_ = J.M(self, N.tint, ref S[594], n_191);
_ = J.Set(self, N.want, ref S[595], 4d);
return default(Val);
}
public static Val Doorling_31_build(Val self, Val g_192) { _ = M_entities.Gloomling_79_build(self, g_192);
_ = J.Set(self, N.slab, ref S[596], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.slab, ref S[597]), N.position, ref S[598]), N.set, ref S[599], 0d, 1.15d, 0.98d);
_ = J.M(g_192, N.add, ref S[600], J.Get(self, N.slab, ref S[601]));
return default(Val);
}
public static Val Doorling_31_tint(Val self, Val n_193) { Val col_194 = default(Val);
Val dk_195 = default(Val);
col_194 = J.At(DOORS_30, (J.N(n_193) % J.Len(DOORS_30)));
dk_195 = J.M((Val)new Three.Color(col_194), N.multiplyScalar, ref S[602], 0.62d);
_ = part_24(("door" + J.S((J.N(n_193) % 5d))), J.F1((_40, s_196) => { _ = J.M(s_196, N.add, ref S[603], M_beasts.egg_8(0.92d, 1.32d, 0.08d, Val.Null, 30d, 9d), col_194);
{ Arr t18 = (kept118 ??= J.It(J.A(J.A((-0.4d), 0.62d, 0.3d, 0.42d), J.A(0.4d, 0.62d, 0.3d, 0.42d), J.A((-0.4d), (-0.52d), 0.3d, 0.55d), J.A(0.4d, (-0.52d), 0.3d, 0.55d)))); for (int it18 = 0; it18 < t18.n; it18++) { Val x_197 = J.At(t18.a[it18], 0d);
Val y_198 = J.At(t18.a[it18], 1d);
Val w_199 = J.At(t18.a[it18], 2d);
Val h_200 = J.At(t18.a[it18], 3d);
{ _ = J.M(s_196, N.add, ref S[604], M_beasts.egg_8(J.N(w_199), J.N(h_200), 0.1d, Val.Null, 20d, 9d), dk_195, J.A(x_197, y_198, 0.01d));
} } }
_ = J.M(s_196, N.add, ref S[605], M_beasts.egg_8(0.1d, 0.1d, 0.1d, Val.Null, 16d, default(Val)), 15253584d, J.A(0.72d, 0.03d, 0.16d));
_ = J.M(s_196, N.add, ref S[606], M_beasts.egg_8(0.26d, 0.05d, 0.05d, Val.Null, 14d, 6d), 15253584d, J.A(0d, 0.14d, 0.1d));
_ = J.M(s_196, N.pair, ref S[607], J.F1((_41, e_201) => J.M(s_196, N.add, ref S[608], M_beasts.egg_8(0.07d, 0.16d, 0.05d, Val.Null, 12d, 6d), 5918792d, J.A((-0.9d), (J.N(e_201) * 0.8d), 0.06d))));
return default(Val);
}), cloth_23(), J.Get(self, N.slab, ref S[609]));
return default(Val);
}
public static Val Doorling_31_front(Val self, Val from_202) { double dx_203 = (J.Xn(from_202, ref S[610]) - J.Xn(J.Get(self, N.pos, ref S[611]), ref S[612]));
double dz_204 = (J.Zn(from_202, ref S[613]) - J.Zn(J.Get(self, N.pos, ref S[614]), ref S[615]));
double d_205 = (J.T(out double t19, Lib.Hypot(dx_203, dz_204)) ? t19 : 1d);
return (Val)(((J.N(J.Get(self, N.door, ref S[617])) > 0d) && ((((dx_203 * Lib.Sin(J.Gn(self, N.yaw, ref S[620]))) + (dz_204 * Lib.Cos(J.Gn(self, N.yaw, ref S[621])))) / d_205) > 0.1d)));
}
public static Val Doorling_31_lose(Val self, Val G_206, Val p43_1) { Val up_207 = J.Def(p43_1) ? p43_1 : (Val)(5d);
if ((J.N(J.Get(self, N.door, ref S[623])) <= 0d)) { return default(Val);
}
_ = J.Set(self, N.door, ref S[624], 0d);
_ = J.Set(self, N.reach, ref S[625], 1.45d);
_ = J.Set(self, N.rush, ref S[626], 16.5d);
_ = J.Set(self, N.want, ref S[627], 4.8d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(J.Get(G_206, N.fight, ref S[628]), N.toss, ref S[629], J.Get(self, N.slab, ref S[630]), up_207);
_ = J.Set(self, N.hopT, ref S[631], 0.35d);
return default(Val);
}
public static Val Doorling_31_ignite(Val self, Val G_208) { if ((J.N(J.Get(self, N.door, ref S[633])) <= 0d)) { _ = M_entities.Gloomling_79_ignite(self, G_208);
} else if (!J.T(J.Get(self, N.@char, ref S[634]))) { _ = J.Set(self, N.@char, ref S[635], 1.5d);
}

return default(Val);
}
public static Val Doorling_31_blown(Val self, Val G_209, Val fx_210, Val fz_211, Val sp_212, Val up_213) { if ((J.N(J.Get(self, N.door, ref S[637])) > 0d)) { _ = J.M(self, N.lose, ref S[638], G_209, 7d);
_ = J.Set(self, N.stun, ref S[640], Lib.Max(J.Gn(self, N.stun, ref S[639]), 1d));
_ = J.M(G_209, N.hintOnce, ref S[641], "doorling", "Off its hinges!", 3d);
return default(Val);
}
_ = M_entities.Gloomling_79_blown(self, G_209, fx_210, fz_211, sp_212, up_213);
return default(Val);
}
public static Val Doorling_31_damage(Val self, Val n_214, Val from_215, Val G_216, Val knock_217, Val heavy_218) { if ((((((J.T(J.Get(self, N.dead, ref S[642])) || (J.N(J.Get(self, N.frozen, ref S[644])) > 0d)) || (J.N(J.Get(self, N.door, ref S[646])) <= 0d)) || J.T(heavy_218)) || J.Eq(J.Get(J.Get(G_216, N.spells, ref S[647]), N.hitKind, ref S[648]), (Val)("stomp"))) || !J.T(J.M(self, N.front, ref S[649], from_215)))) { if (J.T(heavy_218)) { _ = J.M(self, N.lose, ref S[650], G_216);
}
return M_entities.Gloomling_79_damage(self, n_214, from_215, G_216, knock_217, heavy_218);
}
_ = J.Set(self, N.door, ref S[652], (J.N(J.Get(self, N.door, ref S[651])) - J.N(n_214)));
_ = J.Set(self, N.jolt, ref S[653], 0.22d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_216, N.hitStop, ref S[654], 0.04d);
_ = J.M(G_216, N.shake, ref S[655], 0.12d);
_ = M_fx.burst_22(J.M(v_19, N.set, ref S[656], (J.Xn(J.Get(self, N.pos, ref S[657]), ref S[658]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[659])) * 1.1d)), (J.Yn(J.Get(self, N.pos, ref S[660]), ref S[661]) + 1.2d), (J.Zn(J.Get(self, N.pos, ref S[662]), ref S[663]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[664])) * 1.1d))), J.O(L7, 12d, 14200960d, 5d, 0.5d, 0.3d, 10d));
if ((J.N(J.Get(self, N.door, ref S[666])) <= 0d)) { _ = J.Set(self, N.door, ref S[667], 1d);
_ = J.M(self, N.lose, ref S[668], G_216);
_ = J.Set(self, N.stun, ref S[669], 0.5d);
} else { _ = J.M(G_216, N.hintOnce, ref S[670], "door", "The door's in the way. Get around behind it, jump on top, or just keep hitting it. It's only a door.", 8d);
}
return (Val)(true);
}
public static Val Doorling_31_notice(Val self, Val G_219) { _ = M_entities.Gloomling_79_notice(self, G_219);
_ = say_25(G_219, "door", "Is that somebody's front door? It's hiding behind it!");
return default(Val);
}
public static Val Doorling_31_update(Val self, Val dt_220, Val G_221) { if (((J.Gn(self, N.@char, ref S[672]) > 0d) && !J.T(J.Get(self, N.dead, ref S[673])))) { _ = J.Set(self, N.@char, ref S[675], (J.Gn(self, N.@char, ref S[674]) - J.N(dt_220)));
{ double i_223 = 0d;
for (; (i_223 < 2d); i_223++) { { if ((Lib.Random() < (J.N(dt_220) * 30d))) { _ = M_fx.spawn_19(J.M(v_19, N.set, ref S[676], (((J.Xn(J.Get(self, N.pos, ref S[677]), ref S[678]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[679])) * 1.1d)) + Lib.Random()) - 0.5d), (J.Yn(J.Get(self, N.pos, ref S[680]), ref S[681]) + (Lib.Random() * 2.2d)), (((J.Zn(J.Get(self, N.pos, ref S[682]), ref S[683]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[684])) * 1.1d)) + Lib.Random()) - 0.5d)), J.O(L5, 0d, 3d, 0d), J.O(L8, 16747066d, 0.5d, 0.55d));
}
} } }
if ((J.Gn(self, N.@char, ref S[686]) <= 0d)) { _ = J.Set(self, N.@char, ref S[687], 0d);
Val s_224 = J.Get(self, N.slab, ref S[688]);
_ = M_fx.burst_22(J.M(J.M(s_224, N.getWorldPosition, ref S[689], v_19), N.clone, ref S[690]), J.O(L0, 30d, 5917252d, 4d, 0.9d, 0.5d));
_ = J.Set(self, N.door, ref S[691], 1d);
_ = J.M(self, N.lose, ref S[692], G_221, 2d);
_ = M_entities.Gloomling_79_ignite(self, G_221);
}
}
_ = M_entities.Gloomling_79_update(self, dt_220, G_221);
if (J.T(J.Get(self, N.dead, ref S[693]))) { return default(Val);
}
double a_222 = (J.Yn(J.Get(J.Get(self, N.obj, ref S[694]), N.rotation, ref S[695]), ref S[696]) - J.Gn(self, N.yaw, ref S[697]));
_ = (a_222 = Lib.Atan2(Lib.Sin(a_222), Lib.Cos(a_222)));
_ = J.Set(self, N.yaw, ref S[699], (J.Gn(self, N.yaw, ref S[698]) + Lib.Max(((-2.1d) * J.N(dt_220)), Lib.Min((2.1d * J.N(dt_220)), a_222))));
if ((J.N(J.Get(self, N.door, ref S[701])) > 0d)) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[705]), N.rotation, ref S[706]), N.y, ref S[707], J.Get(self, N.yaw, ref S[704]));
}
return default(Val);
}
public static Val Doorling_31_pose(Val self, Val dt_225) { _ = M_entities.Gloomling_79_pose(self, dt_225);
_ = J.Set(self, N.jolt, ref S[709], Lib.Max(0d, ((J.T(out double t22, J.Gn(self, N.jolt, ref S[708])) ? t22 : 0d) - J.N(dt_225))));
if ((J.N(J.Get(self, N.door, ref S[711])) > 0d)) { Val m_226 = J.Get(self, N.mode, ref S[712]);
_ = J.M(J.Get(J.Get(self, N.slab, ref S[713]), N.position, ref S[714]), N.set, ref S[715], 0d, 1.15d, (0.98d - (J.Gn(self, N.jolt, ref S[716]) * 1.5d)));
_ = J.Set(J.Get(J.Get(self, N.slab, ref S[720]), N.rotation, ref S[721]), N.x, ref S[722], (J.Eq(m_226, (Val)("lunge")) ? 0.7d : (J.Eq(m_226, (Val)("tell")) ? (-0.35d) : (Lib.Sin((J.N(J.Get(self, N.t, ref S[719])) * 6d)) * 0.03d))));
_ = J.Set(J.Get(J.Get(self, N.slab, ref S[726]), N.rotation, ref S[727]), N.z, ref S[728], (J.Gn(self, N.jolt, ref S[725]) * 0.5d));
}
return default(Val);
}
public static Val Hushling_32_ctor(Val self, Val pos_227, Val scene_228, Val isle_229) { _ = M_entities.Gloomling_79_ctor(self, pos_227, scene_228, isle_229);
_ = J.Set(self, N.hush, ref S[729], 7.5d);
_ = J.Set(self, N.heard, ref S[730], 0d);
_ = J.Set(self, N.reward, ref S[731], 6d);
_ = J.Set(self, N.mode, ref S[732], "hum");
_ = J.Set(self, N.mt, ref S[733], 0d);
_ = J.Set(self, N.fearless, ref S[734], true);
_ = J.Set(self, N.vx, ref S[735], (Val)new Three.Vector3());
_ = J.Set(self, N.ring, ref S[737], (Val)new Three.Mesh(shape_22("hushR", J.F0((_51) => J.M((Val)new Three.RingGeometry(0.975d, 1d, 72d), N.rotateX, ref S[736], ((-Math.PI) / 2d)))), (Val)new Three.MeshBasicMaterial(J.O(L9, 13156584d, true, 0.35d, Three.DoubleSide, false))));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[743]), N.userData, ref S[744]), N.level, ref S[745], J.Get(J.Get(J.Get(self, N.obj, ref S[740]), N.userData, ref S[741]), N.level, ref S[742]));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[748]), N.userData, ref S[749]), N.crisp, ref S[750], true);
_ = J.M(scene_228, N.add, ref S[751], J.Get(self, N.ring, ref S[752]));
return default(Val);
}
public static Val Hushling_32_build(Val self, Val g_230) { _ = J.Set(self, N.body, ref S[762], part_24("hushling", J.F1((_53, s_231) => { Val c_232 = default(Val);
Val d_233 = default(Val);
c_232 = (Val)new Three.Color(13947112d);
d_233 = (Val)new Three.Color(2893380d);
_ = J.M(s_231, N.add, ref S[753], M_beasts.lathe_11(J.A(J.A(0.05d, 0.1d), J.A(0.34d, 0.25d), J.A(0.5d, 0.7d), J.A(0.46d, 1.2d), J.A(0.5d, 1.6d), J.A(0.52d, 1.95d), J.A(0.36d, 2.3d), J.A(0.04d, 2.48d)), J.F3((_54, q_234, a_235, k_236) => { if ((J.N(k_236) < 0.3d)) { _ = J.Set(q_234, N.x, ref S[755], (J.Xn(q_234, ref S[754]) * (1d + (0.16d * Lib.Sin((J.N(a_235) * 5d))))));
_ = J.Set(q_234, N.z, ref S[757], (J.Zn(q_234, ref S[756]) * (1d + (0.16d * Lib.Sin((J.N(a_235) * 5d))))));
}
return default(Val);
}), 34d), J.F1((_55, q_237) => J.M(J.M(d_233, N.clone, ref S[758]), N.lerp, ref S[759], c_232, Lib.Min(1d, Lib.Max(0d, ((J.Yn(q_237, ref S[760]) - 0.3d) / 1.4d))))));
_ = J.M(s_231, N.add, ref S[761], M_beasts.tube_10(J.A(J.A(0.42d, 1.25d, 0.1d), J.A(0.5d, 1.2d, 0.5d), J.A(0.2d, 1.45d, 0.68d), J.A(0.03d, 1.82d, 0.66d)), J.A(0.11d, 0.09d, 0.07d, 0.045d), 10d, 22d, default(Val)), 10525882d);
return default(Val);
}), M_entities.gloomMat_68(J.O(L3, 16777215d, 1446442d, true, 14209279d)), g_230));
_ = eyes_26(self, 0.13d, 0.2d, 2.02d, 0.5d, 16774352d, 0d);
return default(Val);
}
public static Val Hushling_32_die(Val self, Val G_238, Val drop_239) { if (!J.T(J.Get(self, N.dead, ref S[763]))) { _ = J.Set(J.Get(self, N.ring, ref S[765]), N.visible, ref S[766], false);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[767]), J.O(L2, 40d, 14735615d, 10d, 0.7d, 0.4d, true));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
}
_ = M_entities.Gloomling_79_die(self, G_238, drop_239);
return default(Val);
}
public static Val Hushling_32_update(Val self, Val dt_240, Val G_241) { if (J.T(J.Get(self, N.dead, ref S[768]))) { _ = J.Set(J.Get(self, N.ring, ref S[770]), N.visible, ref S[771], false);
return default(Val);
}
_ = J.M(self, N.timers, ref S[772], dt_240);
if (J.T(J.Get(self, N.dead, ref S[773]))) { return default(Val);
}
Val p_242 = J.Get(self, N.pos, ref S[774]);
Val pl_243 = J.Get(G_241, N.player, ref S[775]);
_ = J.Set(self, N.heard, ref S[777], Lib.Max(0d, (J.N(J.Get(self, N.heard, ref S[776])) - J.N(dt_240))));
if ((J.T(J.M(self, N.fall, ref S[778], dt_240, G_241)) || (J.Gn(self, N.stun, ref S[780]) > 0d))) { _ = J.Set(J.Get(self, N.ring, ref S[782]), N.visible, ref S[783], false);
if (!J.T(J.Get(self, N.dead, ref S[784]))) { _ = J.M(self, N.pose, ref S[785], dt_240);
}
return default(Val);
}
double dx_244 = (J.Xn(J.Get(pl_243, N.pos, ref S[786]), ref S[787]) - J.Xn(p_242, ref S[788]));
double dz_245 = (J.Zn(J.Get(pl_243, N.pos, ref S[789]), ref S[790]) - J.Zn(p_242, ref S[791]));
double d_246 = (J.T(out double t30, Lib.Hypot(dx_244, dz_245)) ? t30 : 1d);
bool on_247 = ((!J.T(J.Get(G_241, N.peace, ref S[792])) && (d_246 < 20d)) && (Math.Abs((J.Yn(J.Get(pl_243, N.pos, ref S[796]), ref S[797]) - J.Yn(p_242, ref S[798]))) < 6d));
_ = J.Set(self, N.mt, ref S[800], (J.N(J.Get(self, N.mt, ref S[799])) - J.N(dt_240)));
if (J.Eq(J.Get(self, N.mode, ref S[801]), (Val)("rush"))) { double nx_249 = (J.Xn(p_242, ref S[802]) + (J.Xn(J.Get(self, N.vx, ref S[803]), ref S[804]) * J.N(dt_240)));
double nz_250 = (J.Zn(p_242, ref S[805]) + (J.Zn(J.Get(self, N.vx, ref S[806]), ref S[807]) * J.N(dt_240)));
if ((M_world.groundAt_145(nx_249, nz_250, (J.Yn(p_242, ref S[809]) + 1.5d)) > (-100000000d))) { _ = J.Set(p_242, N.x, ref S[810], nx_249);
_ = J.Set(p_242, N.z, ref S[811], nz_250);
}
if ((((d_246 < 1.5d) && (Math.Abs((J.Yn(J.Get(pl_243, N.pos, ref S[815]), ref S[816]) - J.Yn(p_242, ref S[817]))) < 2d)) && !J.T(J.Get(G_241, N.peace, ref S[818])))) { _ = J.M(pl_243, N.hurt, ref S[819], p_242, G_241);
}
if ((J.N(J.Get(self, N.mt, ref S[821])) <= 0d)) { _ = J.Set(self, N.mode, ref S[822], "hum");
_ = J.Set(self, N.mt, ref S[823], 1d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[824]), (Val)("turn"))) { _ = J.Set(J.Get(J.Get(self, N.obj, ref S[827]), N.rotation, ref S[828]), N.y, ref S[829], Lib.Atan2(dx_244, dz_245));
if ((J.N(J.Get(self, N.mt, ref S[831])) <= 0d)) { _ = J.Set(self, N.mode, ref S[832], "rush");
_ = J.Set(self, N.mt, ref S[833], 0.6d);
_ = J.M(J.Get(self, N.vx, ref S[834]), N.set, ref S[835], ((dx_244 / d_246) * 17d), 0d, ((dz_245 / d_246) * 17d));
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
}
} else { if ((((J.N(J.Get(self, N.heard, ref S[837])) > 0d) && on_247) && (J.N(J.Get(self, N.mt, ref S[839])) <= 0d))) { _ = J.Set(self, N.heard, ref S[840], 0d);
_ = J.Set(self, N.mode, ref S[841], "turn");
_ = J.Set(self, N.mt, ref S[842], 0.55d);
_ = M_audio.sfx_20((Val)("growl"), 0.8d);
}
double mx_251 = 0d;
double mz_252 = 0d;
double sp_253 = 0d;
if (on_247) { double k_255 = ((d_246 > 7d) ? 1d : ((d_246 < 4.5d) ? (-1d) : 0d));
_ = (mx_251 = (((dx_244 / d_246) * k_255) - ((dz_245 / d_246) * 0.5d)));
_ = (mz_252 = (((dz_245 / d_246) * k_255) + ((dx_244 / d_246) * 0.5d)));
_ = (sp_253 = ((k_255 < 0d) ? 4.6d : 2.6d));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[845]), N.rotation, ref S[846]), N.y, ref S[847], Lib.Atan2(dx_244, dz_245));
} else { double a_256 = (J.N(J.Get(self, N.t, ref S[848])) * 0.4d);
_ = (mx_251 = ((J.Xn(J.Get(self, N.home, ref S[849]), ref S[850]) + (Lib.Cos(a_256) * 3d)) - J.Xn(p_242, ref S[851])));
_ = (mz_252 = ((J.Zn(J.Get(self, N.home, ref S[852]), ref S[853]) + (Lib.Sin(a_256) * 3d)) - J.Zn(p_242, ref S[854])));
_ = (sp_253 = Lib.Min(2d, Lib.Hypot(mx_251, mz_252)));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[857]), N.rotation, ref S[858]), N.y, ref S[859], Lib.Atan2(mx_251, mz_252));
}
double l_254 = (J.T(out double t34, Lib.Hypot(mx_251, mz_252)) ? t34 : 1d);
_ = J.M(self, N.step, ref S[860], (mx_251 / l_254), (mz_252 / l_254), dt_240, G_241, (sp_253 * ((J.Gn(self, N.soak, ref S[862]) > 0d) ? 0.4d : 1d)));
}

_ = J.Set(p_242, N.y, ref S[866], M_world.groundAt_145(J.Xn(p_242, ref S[863]), J.Zn(p_242, ref S[864]), (J.Yn(p_242, ref S[865]) + 1.5d)));
_ = J.Set(J.Get(self, N.ring, ref S[868]), N.visible, ref S[869], (d_246 < 30d));
_ = J.M(J.Get(J.Get(self, N.ring, ref S[870]), N.position, ref S[871]), N.set, ref S[872], J.X(p_242, ref S[873]), (J.Yn(p_242, ref S[874]) + 0.16d), J.Z(p_242, ref S[875]));
double k_248 = ((J.N(J.Get(self, N.t, ref S[876])) * 0.5d) % 1d);
_ = J.M(J.Get(J.Get(self, N.ring, ref S[877]), N.scale, ref S[878]), N.setScalar, ref S[879], (J.N(J.Get(self, N.hush, ref S[880])) * (0.25d + (0.75d * k_248))));
_ = J.Set(J.Get(J.Get(self, N.ring, ref S[883]), N.material, ref S[884]), N.opacity, ref S[885], (0.5d * Lib.Sin((k_248 * Math.PI))));
_ = J.M(self, N.pose, ref S[886], dt_240);
return default(Val);
}
public static Val Hushling_32_pose(Val self) { Val p_257 = J.Get(self, N.pos, ref S[887]);
bool t_258 = J.Eq(J.Get(self, N.mode, ref S[888]), (Val)("turn"));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[889]), N.position, ref S[890]), N.set, ref S[891], (J.Xn(p_257, ref S[892]) + (t_258 ? ((Lib.Random() - 0.5d) * 0.12d) : 0d)), (J.Yn(p_257, ref S[893]) + (J.T(J.Get(self, N.air, ref S[894])) ? 0d : (0.25d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[895])) * 1.9d)) * 0.14d)))), J.Z(p_257, ref S[896]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[900]), N.rotation, ref S[901]), N.x, ref S[902], (J.Eq(J.Get(self, N.mode, ref S[899]), (Val)("rush")) ? 0.7d : 0d));
_ = J.Set(J.Get(J.Get(self, N.body, ref S[907]), N.scale, ref S[908]), N.y, ref S[909], ((J.Gn(self, N.hitT, ref S[906]) > 0d) ? 0.8d : 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.body, ref S[910]), N.material, ref S[911]), N.emissive, ref S[912]), N.setHex, ref S[913], ((J.Gn(self, N.hitT, ref S[915]) > 0d) ? 16777215d : (t_258 ? 6959184d : 1446442d)));
return default(Val);
}
public static Val shape_22(string k_36, Val f_37) => (J.NN(out Val t39, J.GetK(once_21, k_36)) ? t39 : (Val)J.SetK(once_21, k_36, J.C(f_37)));
public static Val cloth_23() => (J.NN(out Val t40, J.Get(once_21, N.cloth, ref S[916])) ? t40 : (Val)J.Set(once_21, N.cloth, ref S[917], M_beasts.skin_7(default(Val))));
public static Val part_24(string k_38, Val f_39, Val mat_40, Val parent_41) { Val m_42 = (Val)new Three.Mesh(shape_22(k_38, J.F0((_62) => { Val s_43 = J.New((Val)M_beasts.Sculpt_13);
_ = J.C(f_39, s_43);
return J.M(s_43, N.geo, ref S[918]);
})), mat_40);
_ = J.Set(m_42, N.castShadow, ref S[919], true);
_ = J.Set(J.Get(m_42, N.userData, ref S[921]), N.crisp, ref S[922], true);
_ = J.M(parent_41, N.add, ref S[923], m_42);
return m_42;
}
public static Val say_25(Val G_44, string k_45, string text_46) { Val s_47 = J.Get(J.Get(G_44, N.state, ref S[924]), N.seen, ref S[925]);
if ((J.T(J.GetK(s_47, ("foe-" + k_45))) || !J.T(J.Len(J.Get(J.Get(G_44, N.state, ref S[926]), N.wisps, ref S[927]))))) { return default(Val);
}
_ = J.SetK(s_47, ("foe-" + k_45), 1d);
_ = J.M(J.Get(G_44, N.ui, ref S[928]), N.call, ref S[929], "Ember", text_46, 5d);
return default(Val);
}
public static Val eyes_26(Val o_48, double r_49, double x_50, double y_51, double z_52, double color_53, double lid_54) { Val em_55 = J.Set(o_48, N.eyeM, ref S[930], (Val)new Three.MeshBasicMaterial(J.O(L11, color_53)));
{ Arr t42 = (kept119 ??= J.It(J.A((-1d), 1d))); for (int it42 = 0; it42 < t42.n; it42++) { Val s_56 = t42.a[it42];
{ Val e_57 = (Val)new Three.Mesh(shape_22(string.Concat("eye", J.S(r_49), J.S(s_56), J.S(lid_54)), J.F0((_65) => M_entities.sulkEye_70(r_49, s_56, lid_54, 0.45d))), em_55);
_ = J.M(J.Get(e_57, N.position, ref S[931]), N.set, ref S[932], (J.N(s_56) * x_50), y_51, z_52);
_ = J.Set(J.Get(e_57, N.rotation, ref S[934]), N.y, ref S[935], (J.N(s_56) * 0.38d));
_ = J.M(J.Get(o_48, N.obj, ref S[936]), N.add, ref S[937], e_57);
} } }
return default(Val);
}
public static bool clear_33(double x_259, double z_260, double y_261, double r_262) { { Arr t44 = J.It(M_world.colliders_155); for (int it44 = 0; it44 < t44.n; it44++) { Val c_263 = t44.a[it44];
{ if ((((!J.T(J.Get(c_263, N.camOnly, ref S[938])) && (y_261 < J.N(J.Get(c_263, N.top, ref S[940])))) && ((y_261 + 1.5d) > J.N((J.NN(out Val t46, J.Get(c_263, N.bottom, ref S[942])) ? t46 : (Val)((-1000000000d)))))) && ((Math.Pow((J.Xn(c_263, ref S[946]) - x_259), 2d) + Math.Pow((J.Zn(c_263, ref S[947]) - z_260), 2d)) < Math.Pow((J.Gn(c_263, N.r, ref S[948]) + r_262), 2d)))) { return false;
}
} } }
return true;
}
public static Val placeFoes_35(Val G_264) { { Arr t47 = J.Walk(WHERE_34); for (int it47 = 0; it47 < t47.n; it47++) { string id_265 = J.S(t47.a[it47]);
{ Val Foe_266 = default(Val);
Val t48 = J.GetK(WHERE_34, id_265);
Foe_266 = J.At(t48, 0d);
Val at_267 = J.At(t48, 1d);
_ = J.M(at_267, N.forEach, ref S[949], J.F2((_68, p68_0, n_270) => { Val x_268 = J.At(p68_0, 0d);
Val z_269 = J.At(p68_0, 1d);
{ double i_271 = 0d;
for (; (i_271 < 40d); i_271++) { { double a_272 = (i_271 * 2.4d);
double r_273 = (i_271 * 0.25d);
Val q_274 = M_world.P_148((Val)(id_265), J.N(J.Add(x_268, (Val)((Lib.Cos(a_272) * r_273)))), J.N(J.Add(z_269, (Val)((Lib.Sin(a_272) * r_273)))), 0d);
double y_275 = M_world.groundAt_145(J.Xn(q_274, ref S[950]), J.Zn(q_274, ref S[951]), (J.Yn(q_274, ref S[952]) + 2d));
if (((y_275 < (-100000000d)) || !clear_33(J.Xn(q_274, ref S[953]), J.Zn(q_274, ref S[954]), y_275, 1.6d))) { continue;
}
_ = J.Set(q_274, N.y, ref S[955], y_275);
_ = J.M(J.Get(G_264, N.gloomlings, ref S[956]), N.push, ref S[957], J.New(Foe_266, q_274, J.Get(G_264, N.scene, ref S[958]), id_265, n_270));
return default(Val);
} } }
return default(Val);
}));
} } }
return default(Val);
}
}
}
