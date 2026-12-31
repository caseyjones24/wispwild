// Written by unity/tools/translate from src/balloon.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_balloon {
static readonly Site[] S = new Site[605];
static readonly Lit L0 = new Lit(N.y0, N.y1, N.z);
static readonly Lit L1 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vx, N.vz, N.vy);
static readonly Lit L2 = new Lit(N.vertexColors);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L5 = new Lit(N.x, N.y, N.z);
static readonly Lit L6 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L7 = new Lit(N.html, N.act);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L9 = new Lit(N.color, N.life, N.size);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.vx, N.vy, N.vz);
static readonly Lit L11 = new Lit(N.vertexColors, N.side);
static readonly Lit L12 = new Lit(N.g, N.em);
public static Val v_18;
public static double TOP_19;
public static double LOW_20;
public static double STICK_21;
public static Val AIR_23;
public static readonly Cls Balloon_25 = new Cls("Balloon");
static Arr kept4;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_18 = default(Val); TOP_19 = default(double); LOW_20 = default(double); STICK_21 = default(double); AIR_23 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_beasts.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_18 = (Val)new Three.Vector3();
TOP_19 = 64d;
LOW_20 = (-10d);
STICK_21 = 7d;
AIR_23 = J.A(J.O(L0, 26d, 42d, (-6.5d)), J.O(L0, 48d, 66d, 6.5d));
Balloon_25.Setup(default(Val));
Balloon_25.ctor = (Fn)J.F2(Balloon_25_ctor).o;
Balloon_25.Getter(N.ready, J.F0(Balloon_25_get_ready));
Balloon_25.Method(N.floor, J.F3(Balloon_25_floor));
Balloon_25.Method(N.board, J.F0(Balloon_25_board));
Balloon_25.Method(N.leave, J.F1(Balloon_25_leave));
Balloon_25.Method(N.cast, J.F1(Balloon_25_cast));
Balloon_25.Method(N.call, J.F1(Balloon_25_call));
Balloon_25.Method(N.interact, J.F1(Balloon_25_interact));
Balloon_25.Method(N.move, J.F3(Balloon_25_move));
Balloon_25.Method(N.swing, J.F3(Balloon_25_swing));
Balloon_25.Method(N.update, J.F1(Balloon_25_update));
return default(Val);
}
public static Val Balloon_25_ctor(Val self, Val G_55, Val moorings_56) { _ = J.Set(self, N.G, ref S[0], G_55);
_ = J.Set(self, N.t, ref S[1], 0d);
_ = J.Set(self, N.pos, ref S[4], J.M(J.Get(J.At(moorings_56, 0d), N.pos, ref S[2]), N.clone, ref S[3]));
_ = J.Set(self, N.vel, ref S[5], (Val)new Three.Vector3());
_ = J.Set(self, N.push, ref S[6], (Val)new Three.Vector3());
_ = J.Set(self, N.heat, ref S[7], 0d);
_ = J.Set(self, N.on, ref S[8], false);
_ = J.Set(self, N.weight, ref S[9], 0d);
_ = J.Set(self, N.moor, ref S[10], moorings_56);
_ = J.Set(self, N.last, ref S[11], J.At(moorings_56, 0d));
_ = J.Set(self, N.off, ref S[12], 0d);
Val t1 = balloonShape_24(default(Val));
Val g_57 = J.Get(t1, N.g, ref S[13]);
Val em_58 = J.Get(t1, N.em, ref S[14]);
_ = J.Set(self, N.o, ref S[15], g_57);
_ = J.Set(self, N.env, ref S[16], em_58);
_ = J.Set(J.Get(g_57, N.userData, ref S[18]), N.global, ref S[19], true);
_ = J.M(J.Get(G_55, N.scene, ref S[20]), N.add, ref S[21], g_57);
_ = J.Set(self, N.flame, ref S[22], M_fx.glowSprite_24((Val)(16752704d), 2d, 0.95d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[25]), N.position, ref S[26]), N.y, ref S[27], 3.7d);
_ = J.M(g_57, N.add, ref S[28], J.Get(self, N.flame, ref S[29]));
_ = J.Set(self, N.glow, ref S[30], M_fx.glowSprite_24((Val)(16758880d), 12d, 0.35d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[33]), N.position, ref S[34]), N.y, ref S[35], 7d);
_ = J.M(g_57, N.add, ref S[36], J.Get(self, N.glow, ref S[37]));
_ = J.Set(self, N.pf, ref S[46], J.O(L1, J.X(J.Get(self, N.pos, ref S[38]), ref S[39]), J.Z(J.Get(self, N.pos, ref S[40]), ref S[41]), 1.15d, (J.Yn(J.Get(self, N.pos, ref S[42]), ref S[43]) + 0.14d), (J.Yn(J.Get(self, N.pos, ref S[44]), ref S[45]) - 0.3d), true, 0d, 0d, 0d));
_ = J.M(J.Get(G_55, N.platforms, ref S[47]), N.push, ref S[48], J.Get(self, N.pf, ref S[49]));
Val wood_59 = (Val)new Three.Color(8016948d);
{ Arr t5 = J.It(moorings_56); for (int it5 = 0; it5 < t5.n; it5++) { Val m_60 = t5.a[it5];
{ Val s_61 = J.New((Val)M_beasts.Sculpt_13);
Val at_62 = J.Set(m_60, N.bell, ref S[55], J.M(J.M(J.Get(m_60, N.pos, ref S[50]), N.clone, ref S[51]), N.add, ref S[52], J.MN(v_18, N.set, ref S[54], J.A0().AddAll((J.T(out Val t6, J.Get(m_60, N.off, ref S[53])) ? t6 : J.A(4d, 0d, 2.5d))))));
_ = J.Set(at_62, N.y, ref S[60], M_world.groundAt_145(J.Xn(at_62, ref S[56]), J.Zn(at_62, ref S[57]), (J.Yn(J.Get(m_60, N.pos, ref S[58]), ref S[59]) + 8d)));
_ = J.M(s_61, N.add, ref S[61], M_beasts.tube_10(J.A(J.A(0d, (-0.4d), 0d), J.A(0.04d, 1.6d, 0d), J.A(0d, 2.9d, 0d)), J.A(0.17d, 0.14d, 0.13d), 8d, 0d, default(Val)), wood_59);
_ = J.M(s_61, N.add, ref S[62], M_beasts.tube_10(J.A(J.A(0d, 2.75d, 0d), J.A(0.5d, 2.8d, 0d), J.A(0.95d, 2.7d, 0d)), J.A(0.1d, 0.09d, 0.07d), 8d, 0d, default(Val)), wood_59);
_ = J.M(s_61, N.add, ref S[63], M_beasts.tube_10(J.A(J.A(0.05d, 2d, 0d), J.A(0.32d, 2.35d, 0d), J.A(0.6d, 2.72d, 0d)), J.A(0.05d, 0.05d, 0.05d), 6d, 0d, default(Val)), wood_59);
Val post_63 = J.M(s_61, N.mesh, ref S[64], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, true))));
_ = J.M(J.Get(post_63, N.position, ref S[65]), N.copy, ref S[66], at_62);
_ = J.Set(J.Get(post_63, N.userData, ref S[69]), N.level, ref S[70], J.Get(m_60, N.lv, ref S[68]));
_ = J.M(J.Get(G_55, N.scene, ref S[71]), N.add, ref S[72], post_63);
Val b_64 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(b_64, N.add, ref S[73], M_beasts.lathe_11(J.A(J.A(0.3d, (-0.5d)), J.A(0.25d, (-0.38d)), J.A(0.2d, (-0.12d)), J.A(0.1d, 0d), J.A(0.01d, 0.02d)), Val.Null, 20d), 14198848d);
_ = J.M(b_64, N.add, ref S[74], M_beasts.tube_10(J.A(J.A(0d, (-0.4d), 0d), J.A(0d, (-0.9d), 0d), J.A(0.03d, (-1.3d), 0d)), J.A(0.02d, 0.02d, 0.05d), 6d, 0d, default(Val)), 14205072d);
_ = J.Set(m_60, N.swing, ref S[76], J.M(b_64, N.mesh, ref S[75], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, true))), post_63, J.A(0.82d, 2.66d, 0d)));
_ = J.Set(m_60, N.ring, ref S[77], 0d);
_ = J.M(M_world.colliders_155, N.push, ref S[78], J.O(L3, J.X(at_62, ref S[79]), J.Z(at_62, ref S[80]), 0.25d, (J.Yn(at_62, ref S[81]) + 3d)));
} } }
return default(Val);
}
public static Val Balloon_25_get_ready(Val self) { return (Val)(!!J.T(J.Get(J.Get(J.Get(self, N.G, ref S[82]), N.state, ref S[83]), N.heart, ref S[84])));
}
public static Val Balloon_25_floor(Val self, Val x_65, Val z_66, Val y_67) { return (Val)(Lib.Max(M_world.groundAt_145(J.N(x_65), J.N(z_66), J.N(J.Add(y_67, (Val)(6d)))), M_world.rampAt_157(J.N(x_65), J.N(z_66), J.N(J.Add(y_67, (Val)(1.5d))))));
}
public static Val Balloon_25_board(Val self) { Val G_68 = J.Get(self, N.G, ref S[85]);
Val pl_69 = J.Get(G_68, N.player, ref S[86]);
_ = J.Set(self, N.on, ref S[87], true);
_ = J.Set(self, N.going, ref S[88], Val.Null);
_ = J.Set(G_68, N.hang, ref S[89], self);
_ = J.M(J.Get(pl_69, N.vel, ref S[90]), N.set, ref S[91], 0d, 0d, 0d);
_ = J.Set(J.Tmp(out Val t8, J.M(J.Get(pl_69, N.pos, ref S[92]), N.copy, ref S[93], J.Get(self, N.pos, ref S[94]))), N.y, ref S[96], (J.Yn(t8, ref S[95]) + 0.16d));
_ = J.Set(self, N.seat, ref S[99], J.M(J.Get(pl_69, N.pos, ref S[97]), N.clone, ref S[98]));
_ = J.Set(G_68, N.camOut, ref S[100], 8d);
_ = M_audio.sfx_20((Val)("land"), default(Val));
if (!J.T(J.Get(J.Get(J.Get(G_68, N.state, ref S[101]), N.seen, ref S[102]), N.balloon, ref S[103]))) { _ = J.Set(J.Get(J.Get(G_68, N.state, ref S[106]), N.seen, ref S[107]), N.balloon, ref S[108], 1d);
_ = J.M(J.Get(G_68, N.ui, ref S[109]), N.hint, ref S[110], "Ember <b>burns</b>: up. A gust <b>shoves</b>. Tide <b>cools</b>: down. <span class=\"btn a\">A</span> jumps out. The air blows north low down, and south higher up.", 14d);
}
return default(Val);
}
public static Val Balloon_25_leave(Val self, Val p5_0) { Val hop_70 = J.Def(p5_0) ? p5_0 : (Val)(true);
Val G_71 = J.Get(self, N.G, ref S[111]);
Val pl_72 = J.Get(G_71, N.player, ref S[112]);
_ = J.Set(self, N.on, ref S[113], false);
_ = J.Set(self, N.off, ref S[114], 0.7d);
if (J.Eq(J.Get(G_71, N.hang, ref S[115]), self)) { _ = J.Set(G_71, N.hang, ref S[116], Val.Null);
}
_ = J.Set(G_71, N.camOut, ref S[117], 0d);
if (J.T(hop_70)) { _ = J.M(J.Get(pl_72, N.vel, ref S[118]), N.set, ref S[119], J.X(J.Get(self, N.vel, ref S[120]), ref S[121]), 12.5d, J.Z(J.Get(self, N.vel, ref S[122]), ref S[123]));
_ = J.Set(pl_72, N.grounded, ref S[124], false);
_ = J.Set(pl_72, N.standingOn, ref S[125], Val.Null);
_ = J.Set(pl_72, N.launched, ref S[126], true);
_ = J.Set(pl_72, N.jumpsUsed, ref S[127], 0d);
_ = J.Set(pl_72, N.airDodged, ref S[128], false);
_ = J.Set(pl_72, N.airDodges, ref S[129], 0d);
_ = J.Set(pl_72, N.gustJumped, ref S[130], false);
_ = J.M(pl_72, N.play, ref S[131], "Jump_Start", 0.05d, true, 1.6d);
_ = J.Set(pl_72, N.lockT, ref S[132], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
return default(Val);
}
public static Val Balloon_25_cast(Val self, Val kind_73) { if (!J.T(J.Get(self, N.on, ref S[133]))) { return (Val)(false);
}
Val G_74 = J.Get(self, N.G, ref S[134]);
Val f_75 = J.M(J.Get(G_74, N.player, ref S[135]), N.facing, ref S[136]);
if (J.Eq(kind_73, (Val)("ember"))) { _ = J.Set(self, N.heat, ref S[138], Lib.Min(1.25d, J.N(J.Add(J.Get(self, N.heat, ref S[137]), (Val)(0.24d)))));
_ = J.Set(self, N.kick, ref S[139], 1d);
_ = J.Set(J.Tmp(out Val t10, J.Get(self, N.vel, ref S[140])), N.y, ref S[142], (J.Yn(t10, ref S[141]) + 2.2d));
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_input.rumble_8(0.3d, 0.5d, 120d);
_ = M_fx.burst_22(J.M(J.M(v_18, N.copy, ref S[143], J.Get(self, N.pos, ref S[144])), N.setY, ref S[145], (J.Yn(J.Get(self, N.pos, ref S[146]), ref S[147]) + 3.6d)), J.O(L4, 22d, 16752704d, 3d, 0.6d, 0.6d, 6d));
return (Val)(true);
}
if (J.Eq(kind_73, (Val)("tide"))) { _ = J.Set(self, N.heat, ref S[149], Lib.Max(0d, (J.N(J.Get(self, N.heat, ref S[148])) - 0.3d)));
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_18, N.copy, ref S[150], J.Get(self, N.pos, ref S[151])), N.setY, ref S[152], (J.Yn(J.Get(self, N.pos, ref S[153]), ref S[154]) + 3.6d)), J.O(L4, 26d, 15266040d, 3d, 0.9d, 0.7d, 3d));
return (Val)(true);
}
if (J.Eq(kind_73, (Val)("gale"))) { _ = J.Set(J.Tmp(out Val t11, J.Get(self, N.push, ref S[155])), N.x, ref S[158], (J.Xn(t11, ref S[156]) + (J.Xn(f_75, ref S[157]) * 15d)));
_ = J.Set(J.Tmp(out Val t12, J.Get(self, N.push, ref S[159])), N.z, ref S[162], (J.Zn(t12, ref S[160]) + (J.Zn(f_75, ref S[161]) * 15d)));
if ((J.N(J.M(J.Get(self, N.push, ref S[165]), N.length, ref S[166])) > 26d)) { _ = J.M(J.Get(self, N.push, ref S[167]), N.setLength, ref S[168], 26d);
}
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.4d, 0.2d, 120d);
{ double i_76 = 0d;
for (; (i_76 < 30d); i_76++) { { _ = M_fx.spawn_19(J.M(v_18, N.set, ref S[169], ((J.Xn(J.Get(self, N.pos, ref S[170]), ref S[171]) - (J.Xn(f_75, ref S[172]) * 4d)) + ((Lib.Random() - 0.5d) * 6d)), (J.Yn(J.Get(self, N.pos, ref S[173]), ref S[174]) + (Lib.Random() * 10d)), ((J.Zn(J.Get(self, N.pos, ref S[175]), ref S[176]) - (J.Zn(f_75, ref S[177]) * 4d)) + ((Lib.Random() - 0.5d) * 6d))), J.O(L5, (J.Xn(f_75, ref S[178]) * 24d), 0d, (J.Zn(f_75, ref S[179]) * 24d)), J.O(L6, 13168895d, 0.6d, 0.5d, 1.5d));
} } }
return (Val)(true);
}
return (Val)(false);
}
public static Val Balloon_25_call(Val self, Val m_77) { _ = J.Set(m_77, N.ring, ref S[180], 1d);
_ = M_audio.bell_26((Val)(4d), 0.6d);
_ = M_audio.bell_26((Val)(11d), 0.3d);
if (J.T(J.Get(self, N.on, ref S[181]))) { return default(Val);
}
double d_78 = J.N(J.M(J.Get(m_77, N.pos, ref S[182]), N.distanceTo, ref S[183], J.Get(self, N.pos, ref S[184])));
if ((d_78 > 90d)) { _ = J.M(J.M(J.Get(self, N.pos, ref S[185]), N.copy, ref S[186], J.Get(m_77, N.pos, ref S[187])), N.add, ref S[188], J.M(v_18, N.set, ref S[189], 50d, 30d, 40d));
}
_ = J.Set(self, N.going, ref S[190], m_77);
return default(Val);
}
public static Val Balloon_25_interact(Val self, Val p_79) { Val G_80 = J.Get(self, N.G, ref S[191]);
if ((!J.T(J.Get(self, N.ready, ref S[192])) || J.T(J.Get(self, N.on, ref S[193])))) { return Val.Null;
}
if (((!J.T(J.Get(self, N.going, ref S[194])) && (Lib.Hypot((J.Xn(p_79, ref S[201]) - J.Xn(J.Get(self, N.pos, ref S[202]), ref S[203])), (J.Zn(p_79, ref S[204]) - J.Zn(J.Get(self, N.pos, ref S[205]), ref S[206]))) < 3.2d)) && (Math.Abs((J.Yn(p_79, ref S[210]) - J.Yn(J.Get(self, N.pos, ref S[211]), ref S[212]))) < 2.4d))) { return J.O(L7, "<span class=\"btn x\">X</span> Climb in", J.F0((_9) => J.M(self, N.board, ref S[213])));
}
{ Arr t13 = J.It(J.Get(self, N.moor, ref S[214])); for (int it13 = 0; it13 < t13.n; it13++) { Val m_81 = t13.a[it13];
{ if (((((J.N(J.M(p_79, N.distanceTo, ref S[217], J.Get(m_81, N.bell, ref S[218]))) < 2.8d) && J.Eq(J.Get(m_81, N.lv, ref S[219]), J.Get(G_80, N.level, ref S[220]))) && !J.T(J.Get(self, N.going, ref S[221]))) && (J.N(J.M(J.Get(m_81, N.pos, ref S[225]), N.distanceTo, ref S[226], J.Get(self, N.pos, ref S[227]))) > 9d))) { return J.O(L7, "<span class=\"btn x\">X</span> Ring for the balloon", J.F0((_10) => J.M(self, N.call, ref S[228], m_81)));
}
} } }
return Val.Null;
}
public static Val Balloon_25_move(Val self, Val dt_82, Val ax_83, Val az_84) { Val p_85 = J.Get(self, N.pos, ref S[229]);
Val u_86 = J.Get(self, N.vel, ref S[230]);
_ = J.Set(self, N.heat, ref S[233], Lib.Max(0d, (J.N(J.Get(self, N.heat, ref S[231])) - (J.N(dt_82) * (J.T(J.Get(self, N.on, ref S[232])) ? 0.042d : 0.09d)))));
_ = J.M(J.Get(self, N.push, ref S[234]), N.multiplyScalar, ref S[235], Lib.Max(0d, (1d - (J.N(dt_82) * 0.55d))));
{ Arr t14 = J.It((J.T(out Val t15, (J.NN(out Val t16, J.Get(J.Get(self, N.G, ref S[236]), N.lands, ref S[237])) && J.NN(out Val t17, J.Get(t16, N.fires, ref S[238])) ? J.CS(t17, t16) : default(Val))) ? t15 : J.A())); for (int it14 = 0; it14 < t14.n; it14++) { Val f_94 = t14.a[it14];
{ if ((((Lib.Hypot((J.Xn(f_94, ref S[243]) - J.Xn(p_85, ref S[244])), (J.Zn(f_94, ref S[245]) - J.Zn(p_85, ref S[246]))) < 5d) && (J.Yn(p_85, ref S[249]) > (J.Yn(f_94, ref S[250]) - 1d))) && (J.Yn(p_85, ref S[253]) < (J.Yn(f_94, ref S[254]) + 24d)))) { _ = J.Set(self, N.heat, ref S[256], Lib.Min(1.1d, J.N(J.Add(J.Get(self, N.heat, ref S[255]), (Val)((J.N(dt_82) * 0.4d))))));
_ = J.Set(u_86, N.y, ref S[258], (J.Yn(u_86, ref S[257]) + (J.N(dt_82) * 6d)));
}
} } }
double wz_87 = 0d;
if (J.T(J.Get(self, N.on, ref S[259]))) { { Arr t18 = J.It(AIR_23); for (int it18 = 0; it18 < t18.n; it18++) { Val a_95 = t18.a[it18];
{ if (((J.Yn(p_85, ref S[262]) > J.Gn(a_95, N.y0, ref S[263])) && (J.Yn(p_85, ref S[266]) < J.N(J.Get(a_95, N.y1, ref S[267]))))) { _ = (wz_87 = J.Zn(a_95, ref S[268]));
}
} } }
}
Val fl_88 = J.M(self, N.floor, ref S[269], J.X(p_85, ref S[270]), J.Z(p_85, ref S[271]), J.Y(p_85, ref S[272]));
bool down_89 = (J.Yn(p_85, ref S[274]) <= J.N(J.Add(fl_88, (Val)(0.02d))));
double want_90 = Lib.Max(J.N(((J.N(fl_88) > (-100000000d)) ? fl_88 : (Val)(LOW_20))), (LOW_20 + ((J.N(J.Get(self, N.heat, ref S[275])) * (TOP_19 - LOW_20)) * (1d - (J.N(J.Get(self, N.weight, ref S[276])) * 0.16d)))));
double k_91 = (down_89 ? 4d : 0.75d);
_ = J.Set(u_86, N.x, ref S[281], (J.Xn(u_86, ref S[277]) + (((((J.N(ax_83) * STICK_21) * (down_89 ? 0d : 1d)) + (down_89 ? 0d : J.Xn(J.Get(self, N.push, ref S[278]), ref S[279]))) - J.Xn(u_86, ref S[280])) * Lib.Min(1d, (J.N(dt_82) * k_91)))));
_ = J.Set(u_86, N.z, ref S[286], (J.Zn(u_86, ref S[282]) + (((((J.N(az_84) * STICK_21) * (down_89 ? 0d : 1d)) + (down_89 ? 0d : (J.Zn(J.Get(self, N.push, ref S[283]), ref S[284]) + wz_87))) - J.Zn(u_86, ref S[285])) * Lib.Min(1d, (J.N(dt_82) * k_91)))));
double vy_92 = clamp_22((J.T(J.Get(self, N.on, ref S[287])) ? (-5d) : (-7d)), 7.5d, ((want_90 - J.Yn(p_85, ref S[288])) * 0.5d));
_ = J.Set(u_86, N.y, ref S[291], (J.Yn(u_86, ref S[289]) + ((vy_92 - J.Yn(u_86, ref S[290])) * Lib.Min(1d, (J.N(dt_82) * 1.6d)))));
if ((J.Xn(p_85, ref S[293]) > 135d)) { _ = J.Set(u_86, N.x, ref S[295], (J.Xn(u_86, ref S[294]) - (J.N(dt_82) * 16d)));
}
if ((J.Xn(p_85, ref S[297]) < (-135d))) { _ = J.Set(u_86, N.x, ref S[299], (J.Xn(u_86, ref S[298]) + (J.N(dt_82) * 16d)));
}
if ((J.Zn(p_85, ref S[301]) < (-505d))) { _ = J.Set(u_86, N.z, ref S[303], (J.Zn(u_86, ref S[302]) + (J.N(dt_82) * 16d)));
}
if ((J.Zn(p_85, ref S[305]) > (-120d))) { _ = J.Set(u_86, N.z, ref S[307], (J.Zn(u_86, ref S[306]) - (J.N(dt_82) * 16d)));
}
_ = J.M(p_85, N.addScaledVector, ref S[308], u_86, dt_82);
Val f2_93 = J.M(self, N.floor, ref S[309], J.X(p_85, ref S[310]), J.Z(p_85, ref S[311]), J.Y(p_85, ref S[312]));
if ((J.Yn(p_85, ref S[314]) < J.N(f2_93))) { if (((J.Yn(u_86, ref S[316]) < (-3.5d)) && J.T(J.Get(self, N.on, ref S[317])))) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_input.rumble_8(0.4d, 0.2d, 90d);
_ = M_fx.burst_22(p_85, J.O(L8, 14d, 14207136d, 4d, 0.5d, 0.4d, true));
}
_ = J.Set(p_85, N.y, ref S[318], f2_93);
_ = J.Set(u_86, N.y, ref S[320], Lib.Max(0d, J.Yn(u_86, ref S[319])));
}
if ((J.Yn(p_85, ref S[322]) < LOW_20)) { _ = J.Set(p_85, N.y, ref S[323], LOW_20);
_ = J.Set(u_86, N.y, ref S[325], Lib.Max(0d, J.Yn(u_86, ref S[324])));
}
_ = J.Set(self, N.down, ref S[328], (J.Yn(p_85, ref S[327]) <= J.N(J.Add(f2_93, (Val)(0.05d)))));
return default(Val);
}
public static Val Balloon_25_swing(Val self, Val dt_96, Val input_97, Val cam_98) { Val G_99 = J.Get(self, N.G, ref S[329]);
Val pl_100 = J.Get(G_99, N.player, ref S[330]);
if ((!J.T(J.Get(self, N.on, ref S[331])) || (J.T(J.Get(self, N.seat, ref S[332])) && (J.N(J.M(J.Get(pl_100, N.pos, ref S[336]), N.distanceTo, ref S[337], J.Get(self, N.seat, ref S[338]))) > 5d)))) { _ = J.M(self, N.leave, ref S[339], false);
_ = J.M(pl_100, N.update, ref S[340], dt_96, input_97, J.Get(cam_98, N.yaw, ref S[341]), G_99);
return default(Val);
}
if ((J.T(J.Get(J.Get(input_97, N.pressed, ref S[342]), N.jump, ref S[343])) || J.T(J.Get(J.Get(input_97, N.pressed, ref S[344]), N.dodge, ref S[345])))) { _ = J.M(self, N.leave, ref S[346]);
_ = J.M(pl_100, N.update, ref S[347], dt_96, (Val)J.O0().Spread(input_97).Put(N.pressed, (Val)J.O0()), J.Get(cam_98, N.yaw, ref S[348]), G_99);
return default(Val);
}
double mx_101 = J.Gn(input_97, N.moveX, ref S[349]);
double my_102 = J.Gn(input_97, N.moveY, ref S[350]);
double c_103 = Lib.Cos(J.Gn(cam_98, N.yaw, ref S[351]));
double s_104 = Lib.Sin(J.Gn(cam_98, N.yaw, ref S[352]));
double ax_105 = ((c_103 * mx_101) + (s_104 * my_102));
double az_106 = (((-s_104) * mx_101) + (c_103 * my_102));
_ = J.M(self, N.move, ref S[353], dt_96, ax_105, az_106);
if ((Lib.Hypot(mx_101, my_102) > 0.2d)) { double d_107 = (Lib.Atan2(ax_105, az_106) - J.Gn(pl_100, N.yaw, ref S[354]));
_ = (d_107 = Lib.Atan2(Lib.Sin(d_107), Lib.Cos(d_107)));
_ = J.Set(pl_100, N.yaw, ref S[356], (J.Gn(pl_100, N.yaw, ref S[355]) + (d_107 * Lib.Min(1d, (J.N(dt_96) * 7d)))));
}
_ = J.M(J.Get(pl_100, N.pos, ref S[357]), N.set, ref S[358], J.X(J.Get(self, N.pos, ref S[359]), ref S[360]), (J.Yn(J.Get(self, N.pos, ref S[361]), ref S[362]) + 0.16d), J.Z(J.Get(self, N.pos, ref S[363]), ref S[364]));
_ = J.M(J.Get(pl_100, N.vel, ref S[365]), N.copy, ref S[366], J.Get(self, N.vel, ref S[367]));
_ = J.Set(pl_100, N.lift, ref S[368], 0d);
_ = J.Set(self, N.seat, ref S[371], J.M(J.Get(pl_100, N.pos, ref S[369]), N.clone, ref S[370]));
_ = J.M(pl_100, N.hangPose, ref S[372], dt_96, G_99, 0d, 0d, "Idle");
if (J.T(J.Get(self, N.down, ref S[373]))) { _ = J.M(J.Get(pl_100, N.lastSafe, ref S[374]), N.copy, ref S[375], J.Get(pl_100, N.pos, ref S[376]));
}
_ = J.Set(pl_100, N.grounded, ref S[377], false);
_ = J.Set(pl_100, N.airT, ref S[378], 0d);
if (((!J.T(M_world.regionAt_137(J.Xn(J.Get(self, N.pos, ref S[379]), ref S[380]), J.Zn(J.Get(self, N.pos, ref S[381]), ref S[382]), default(Val))) && (J.Zn(J.Get(self, N.pos, ref S[385]), ref S[386]) < (-205d))) && (J.Zn(J.Get(self, N.pos, ref S[389]), ref S[390]) > (-300d)))) { _ = J.Set(G_99, N.region, ref S[391], "road-wick");
}
if (!J.T(J.Get(self, N.down, ref S[392]))) { { Arr t19 = J.It(AIR_23); for (int it19 = 0; it19 < t19.n; it19++) { Val a_108 = t19.a[it19];
{ if (((J.Yn(J.Get(self, N.pos, ref S[396]), ref S[397]) > (J.Gn(a_108, N.y0, ref S[398]) - 8d)) && (J.Yn(J.Get(self, N.pos, ref S[402]), ref S[403]) < J.N(J.Add(J.Get(a_108, N.y1, ref S[404]), (Val)(8d)))))) { { double i_109 = 0d;
for (; (i_109 < 2d); i_109++) { { if ((Lib.Random() < (J.N(dt_96) * 26d))) { _ = M_fx.spawn_19(J.M(v_18, N.set, ref S[405], (J.Xn(J.Get(self, N.pos, ref S[406]), ref S[407]) + ((Lib.Random() - 0.5d) * 46d)), (J.Gn(a_108, N.y0, ref S[408]) + (Lib.Random() * (J.N(J.Get(a_108, N.y1, ref S[409])) - J.Gn(a_108, N.y0, ref S[410])))), ((J.Zn(J.Get(self, N.pos, ref S[411]), ref S[412]) - (Lib.Sign(J.Zn(a_108, ref S[413])) * 14d)) + ((Lib.Random() - 0.5d) * 30d))), J.O(L5, 0d, 0d, (J.Zn(a_108, ref S[414]) * 2.6d)), J.O(L9, 15398655d, 1.1d, 0.4d));
}
} } }
}
} } }
}
return default(Val);
}
public static Val Balloon_25_update(Val self, Val dt_110) { Val G_111 = J.Get(self, N.G, ref S[415]);
Val pl_112 = J.Get(G_111, N.player, ref S[416]);
Val p_113 = J.Get(self, N.pos, ref S[417]);
_ = J.Set(self, N.t, ref S[419], J.Add(J.Get(self, N.t, ref S[418]), dt_110));
_ = J.Set(self, N.off, ref S[421], Lib.Max(0d, (J.N(J.Get(self, N.off, ref S[420])) - J.N(dt_110))));
_ = J.Set(self, N.kick, ref S[423], Lib.Max(0d, (J.N((J.T(out Val t20, J.Get(self, N.kick, ref S[422])) ? t20 : (Val)(0d))) - (J.N(dt_110) * 1.6d))));
double ox_114 = J.Xn(p_113, ref S[424]);
double oy_115 = J.Yn(p_113, ref S[425]);
double oz_116 = J.Zn(p_113, ref S[426]);
{ Arr t21 = J.It(J.Get(self, N.moor, ref S[427])); for (int it21 = 0; it21 < t21.n; it21++) { Val m_122 = t21.a[it21];
{ _ = J.Set(m_122, N.ring, ref S[429], Lib.Max(0d, (J.N(J.Get(m_122, N.ring, ref S[428])) - (J.N(dt_110) * 0.5d))));
_ = J.Set(J.Get(J.Get(m_122, N.swing, ref S[434]), N.rotation, ref S[435]), N.z, ref S[436], ((Lib.Sin((J.N(J.Get(self, N.t, ref S[432])) * 9d)) * J.N(J.Get(m_122, N.ring, ref S[433]))) * 0.7d));
} } }
Val near_117 = (J.T(out Val t23, (Val)((Lib.Hypot((J.Xn(p_113, ref S[443]) - J.Xn(J.Get(pl_112, N.pos, ref S[444]), ref S[445])), (J.Zn(p_113, ref S[446]) - J.Zn(J.Get(pl_112, N.pos, ref S[447]), ref S[448]))) < 330d))) ? J.M(J.A("main", "wick", "road-wick"), N.includes, ref S[449], J.Get(G_111, N.level, ref S[450])) : t23);
_ = J.Set(J.Get(self, N.o, ref S[452]), N.visible, ref S[453], near_117);
if (!J.T(near_117)) { if (J.T(J.Get(self, N.on, ref S[454]))) { _ = J.M(self, N.leave, ref S[455], false);
}
_ = J.Set(J.Get(self, N.pf, ref S[457]), N.top, ref S[458], (-999d));
_ = J.Set(J.Get(self, N.pf, ref S[460]), N.bottom, ref S[461], (-1000d));
return default(Val);
}
if ((J.T(J.Get(self, N.on, ref S[462])) && !J.Eq(J.Get(G_111, N.hang, ref S[463]), self))) { _ = J.M(self, N.leave, ref S[464], false);
}
if (J.T(J.Get(self, N.going, ref S[465]))) { Val m_123 = J.Get(J.Get(self, N.going, ref S[466]), N.pos, ref S[467]);
Val d_124 = J.M(J.M(v_18, N.copy, ref S[468], m_123), N.sub, ref S[469], p_113);
double h_125 = Lib.Hypot(J.Xn(d_124, ref S[470]), J.Zn(d_124, ref S[471]));
double sp_126 = Lib.Min(24d, (3d + (h_125 * 0.8d)));
if ((h_125 > 0.4d)) { _ = J.Set(p_113, N.x, ref S[474], (J.Xn(p_113, ref S[472]) + ((J.Xn(d_124, ref S[473]) / h_125) * Lib.Min(h_125, (sp_126 * J.N(dt_110))))));
_ = J.Set(p_113, N.z, ref S[477], (J.Zn(p_113, ref S[475]) + ((J.Zn(d_124, ref S[476]) / h_125) * Lib.Min(h_125, (sp_126 * J.N(dt_110))))));
}
double y_127 = Lib.Max((J.Yn(m_123, ref S[478]) + Lib.Min(16d, (h_125 * 0.7d))), J.N(J.Add(J.M(self, N.floor, ref S[479], J.X(p_113, ref S[480]), J.Z(p_113, ref S[481]), (J.Yn(p_113, ref S[482]) + 20d)), (Val)(((h_125 > 6d) ? 5d : 0d)))));
_ = J.Set(p_113, N.y, ref S[485], (J.Yn(p_113, ref S[483]) + ((y_127 - J.Yn(p_113, ref S[484])) * Lib.Min(1d, (J.N(dt_110) * 1.6d)))));
if (((h_125 < 0.5d) && ((J.Yn(p_113, ref S[488]) - J.Yn(m_123, ref S[489])) < 0.3d))) { _ = J.M(p_113, N.copy, ref S[490], m_123);
_ = J.Set(self, N.last, ref S[492], J.Get(self, N.going, ref S[491]));
_ = J.Set(self, N.going, ref S[493], Val.Null);
_ = J.Set(self, N.heat, ref S[494], 0d);
_ = J.M(J.Get(self, N.vel, ref S[495]), N.set, ref S[496], 0d, 0d, 0d);
_ = M_audio.sfx_20((Val)("land"), default(Val));
}
} else if ((!J.T(J.Get(self, N.on, ref S[497])) && J.T(J.Get(self, N.ready, ref S[498])))) { _ = J.M(self, N.move, ref S[499], dt_110, 0d, 0d);
if (((J.Yn(p_113, ref S[501]) <= (LOW_20 + 0.5d)) && (J.N(J.M(self, N.floor, ref S[506], J.X(p_113, ref S[507]), J.Z(p_113, ref S[508]), J.Y(p_113, ref S[509]))) < (-100000000d)))) { Val best_128 = J.At(J.Get(self, N.moor, ref S[510]), 0d);
{ Arr t27 = J.It(J.Get(self, N.moor, ref S[511])); for (int it27 = 0; it27 < t27.n; it27++) { Val m_129 = t27.a[it27];
{ if ((J.N(J.M(J.Get(m_129, N.pos, ref S[518]), N.distanceTo, ref S[519], J.Get(pl_112, N.pos, ref S[520]))) < J.N(J.M(J.Get(best_128, N.pos, ref S[521]), N.distanceTo, ref S[522], J.Get(pl_112, N.pos, ref S[523]))))) { _ = (best_128 = m_129);
}
} } }
_ = J.Set(self, N.going, ref S[524], best_128);
}
}

double up_118 = (J.T(J.Get(self, N.ready, ref S[525])) ? 1d : 0.16d);
Val o_119 = J.Get(self, N.o, ref S[526]);
_ = J.M(J.Get(o_119, N.position, ref S[527]), N.copy, ref S[528], p_113);
_ = J.M(J.Get(o_119, N.rotation, ref S[529]), N.set, ref S[530], (clamp_22((-0.12d), 0.12d, (J.Zn(J.Get(self, N.vel, ref S[531]), ref S[532]) * 0.012d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[533])) * 0.9d)) * 0.012d)), 0d, (clamp_22((-0.12d), 0.12d, ((-J.Xn(J.Get(self, N.vel, ref S[534]), ref S[535])) * 0.012d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[536])) * 0.7d)) * 0.012d)));
double br_120 = (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[537])) * 1.3d)) * 0.008d));
_ = J.M(J.Get(J.Get(self, N.env, ref S[538]), N.scale, ref S[539]), N.set, ref S[540], (br_120 * (J.T(J.Get(self, N.ready, ref S[541])) ? 1d : 1.1d)), up_118, (br_120 * (J.T(J.Get(self, N.ready, ref S[542])) ? 1d : 1.1d)));
_ = J.Set(J.Get(J.Get(self, N.env, ref S[546]), N.position, ref S[547]), N.y, ref S[548], (J.T(J.Get(self, N.ready, ref S[545])) ? 4.1d : 1.2d));
double fk_121 = (J.T(J.Get(self, N.ready, ref S[549])) ? (((0.5d + (J.N(J.Get(self, N.heat, ref S[550])) * 1.4d)) + (J.N(J.Get(self, N.kick, ref S[551])) * 2.4d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[552])) * 17d)) * 0.15d)) : 0.01d);
_ = J.M(J.Get(J.Get(self, N.flame, ref S[553]), N.scale, ref S[554]), N.set, ref S[555], (fk_121 * 1.1d), (fk_121 * 1.9d), 1d);
_ = J.M(J.Get(J.Get(self, N.glow, ref S[556]), N.scale, ref S[557]), N.setScalar, ref S[558], (J.T(J.Get(self, N.ready, ref S[559])) ? ((8d + (J.N(J.Get(self, N.kick, ref S[560])) * 7d)) + (J.N(J.Get(self, N.heat, ref S[561])) * 4d)) : 0.01d));
_ = Lib.Object_assign(J.Get(self, N.pf, ref S[562]), J.O(L10, J.X(p_113, ref S[563]), J.Z(p_113, ref S[564]), (J.T(J.Get(self, N.on, ref S[565])) ? 0.01d : 1.15d), (J.Yn(p_113, ref S[566]) + 0.14d), (J.Yn(p_113, ref S[567]) - 0.3d), ((J.Xn(p_113, ref S[568]) - ox_114) / Lib.Max(J.N(dt_110), 0.001d)), ((J.Yn(p_113, ref S[569]) - oy_115) / Lib.Max(J.N(dt_110), 0.001d)), ((J.Zn(p_113, ref S[570]) - oz_116) / Lib.Max(J.N(dt_110), 0.001d))));
return default(Val);
}
public static double clamp_22(double a_26, double b_27, double x_28) => Lib.Max(a_26, Lib.Min(b_27, x_28));
public static Val balloonShape_24(Val p15_0) { Val cols_29 = J.Def(p15_0) ? p15_0 : J.A(14178362d, 15917756d, 15247418d);
double N_32 = default(double);
Val C_33 = default(Val);
Val o_34 = default(Val);
double W_37 = default(double);
Val g_30 = (Val)new Three.Group();
Val env_31 = J.New((Val)M_beasts.Sculpt_13);
N_32 = 16d;
C_33 = J.M(cols_29, N.map, ref S[571], J.F1((_16, c_39) => (Val)new Three.Color(c_39)));
o_34 = (Val)new Three.Color();
_ = J.M(env_31, N.add, ref S[572], M_beasts.lathe_11(J.A(J.A(0.9d, 0d), J.A(1.15d, 0.5d), J.A(2.3d, 2d), J.A(3.7d, 4d), J.A(4.45d, 6.2d), J.A(4.4d, 8d), J.A(3.7d, 9.7d), J.A(2.3d, 11d), J.A(0.9d, 11.6d), J.A(0.05d, 11.75d)), J.F2((_17, q_40, a_41) => { double k_42 = (1d + (0.045d * Math.Abs(Lib.Sin(((J.N(a_41) * N_32) / 2d)))));
_ = J.Set(q_40, N.x, ref S[574], (J.Xn(q_40, ref S[573]) * k_42));
_ = J.Set(q_40, N.z, ref S[576], (J.Zn(q_40, ref S[575]) * k_42));
return default(Val);
}), 96d), J.F1((_18, q_43) => { double a_44 = Lib.Atan2(J.Xn(q_43, ref S[577]), J.Zn(q_43, ref S[578]));
double i_45 = (Math.Floor(((((a_44 / Math.PI) / 2d) + 1d) * N_32)) % N_32);
bool band_46 = (((J.Yn(q_43, ref S[580]) > 7d) && (J.Yn(q_43, ref S[582]) < 8.2d)) || (J.Yn(q_43, ref S[584]) < 0.7d));
return J.M(J.M(o_34, N.copy, ref S[585], (band_46 ? J.At(C_33, 2d) : (J.T((i_45 % 2d)) ? J.At(C_33, 1d) : J.At(C_33, 0d)))), N.multiplyScalar, ref S[586], (0.94d + (0.06d * Lib.Sin(((J.Yn(q_43, ref S[587]) * 5d) + (a_44 * 9d))))));
}));
Val em_35 = J.M(env_31, N.mesh, ref S[588], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L11, true, Three.DoubleSide))), g_30, J.A(0d, 4.1d, 0d));
Val b_36 = J.New((Val)M_beasts.Sculpt_13);
W_37 = 10119738d;
double D_38 = 6964260d;
_ = J.M(b_36, N.add, ref S[589], M_beasts.lathe_11(J.A(J.A(1.05d, 0d), J.A(1.2d, 0.12d), J.A(1.38d, 0.95d)), J.F3((_19, q_47, a_48, k_49) => { double r_50 = (1d + ((0.03d * Lib.Sin((J.N(a_48) * 24d))) * Lib.Sin((J.N(k_49) * 40d))));
_ = J.Set(q_47, N.x, ref S[591], (J.Xn(q_47, ref S[590]) * r_50));
_ = J.Set(q_47, N.z, ref S[593], (J.Zn(q_47, ref S[592]) * r_50));
return default(Val);
}), 72d), J.F1((_20, q_51) => J.M((Val)new Three.Color(W_37), N.multiplyScalar, ref S[594], (0.8d + (0.25d * Math.Abs(Lib.Sin(((J.Yn(q_51, ref S[595]) * 18d) + (Lib.Atan2(J.Xn(q_51, ref S[596]), J.Zn(q_51, ref S[597])) * 12d)))))))));
_ = J.M(b_36, N.add, ref S[598], M_beasts.lathe_11(J.A(J.A(1.33d, 0.95d), J.A(1.24d, 0.9d), J.A(1.08d, 0.14d), J.A(0.01d, 0.12d)), Val.Null, 36d), D_38);
_ = J.M(b_36, N.add, ref S[599], (Val)new Three.TorusGeometry(1.38d, 0.1d, 8d, 40d), 13146200d, J.A(0d, 0.98d, 0d), J.A((Math.PI / 2d), 0d, 0d));
{ double i_52 = 0d;
for (; (i_52 < 8d); i_52++) { { double a_53 = ((((i_52 / 8d) * Math.PI) * 2d) + 0.2d);
_ = J.M(b_36, N.add, ref S[600], M_beasts.tube_10(J.A(J.A((Lib.Cos(a_53) * 1.36d), 0.95d, (Lib.Sin(a_53) * 1.36d)), J.A((Lib.Cos(a_53) * 1.18d), 2.6d, (Lib.Sin(a_53) * 1.18d)), J.A((Lib.Cos(a_53) * 1d), 4.25d, (Lib.Sin(a_53) * 1d))), J.A(0.035d, 0.03d, 0.03d), 6d, 0d, default(Val)), 14205072d);
} } }
{ Arr t29 = (kept4 ??= J.It(J.A(0.7d, 2.5d, 4.4d))); for (int it29 = 0; it29 < t29.n; it29++) { Val a_54 = t29.a[it29];
{ _ = J.M(b_36, N.add, ref S[601], M_beasts.egg_8(0.24d, 0.3d, 0.22d, Val.Null, 14d, default(Val)), 13350280d, J.A((Lib.Cos(J.N(a_54)) * 1.52d), 0.5d, (Lib.Sin(J.N(a_54)) * 1.52d)));
} } }
_ = J.M(b_36, N.add, ref S[602], (Val)new Three.TorusGeometry(0.42d, 0.06d, 8d, 24d), 9067050d, J.A(0d, 3.2d, 0d), J.A((Math.PI / 2d), 0d, 0d));
_ = J.M(b_36, N.add, ref S[603], M_beasts.lathe_11(J.A(J.A(0.1d, 0d), J.A(0.34d, 0.1d), J.A(0.4d, 0.34d), J.A(0.34d, 0.36d)), Val.Null, 24d), 12092474d, J.A(0d, 2.95d, 0d));
_ = J.M(b_36, N.mesh, ref S[604], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, true))), g_30);
return J.O(L12, g_30, em_35);
}
}
}
