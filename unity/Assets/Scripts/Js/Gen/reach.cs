// Written by unity/tools/translate from src/reach.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_reach {
static readonly Site[] S = new Site[632];
static readonly Lit L0 = new Lit(N.color, N.emissive);
static readonly Lit L1 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.roughness);
static readonly Lit L2 = new Lit(N.s, N.x, N.r, N.low, N.m);
static readonly Lit L3 = new Lit(N.color, N.emissive, N.rim);
static readonly Lit L4 = new Lit(N.o, N.H, N.k, N.curl);
static readonly Lit L5 = new Lit(N.t, N.at);
static readonly Lit L6 = new Lit(N.x, N.s, N.t);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L8 = new Lit(N.x, N.y, N.z);
static readonly Lit L9 = new Lit(N.color, N.life, N.size);
static readonly Lit L10 = new Lit(N.s, N.side, N.t, N.tx, N.did);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L12 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L13 = new Lit(N.color, N.life, N.size, N.drag);
public static Val v_13;
public static double W_14;
public static double SPEED_15;
public static double FROM_16;
public static double END_17;
public static Val AGAIN_19;
public static Val HANDS_20;
public static readonly Cls Reach_21 = new Cls("Reach");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_13 = default(Val); W_14 = default(double); SPEED_15 = default(double); FROM_16 = default(double); END_17 = default(double); AGAIN_19 = default(Val); HANDS_20 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_beasts.Init();
M_giant.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_13 = (Val)new Three.Vector3();
W_14 = 17d;
SPEED_15 = 25d;
FROM_16 = 1500d;
END_17 = 1395d;
AGAIN_19 = J.A(0d, 470d, 900d);
HANDS_20 = J.A(J.A(230d, 1d), J.A(400d, (-1d)), J.A(560d, 1d), J.A(690d, (-1d)), J.A(820d, 1d), J.A(835d, (-1d)), J.A(980d, (-1d)), J.A(1090d, 1d), J.A(1105d, (-1d)), J.A(1230d, 1d));
Reach_21.Setup(default(Val));
Reach_21.ctor = (Fn)J.F2(Reach_21_ctor).o;
Reach_21.Method(N.build, J.F0(Reach_21_build));
Reach_21.Method(N.start, J.F0(Reach_21_start));
Reach_21.Method(N.reset, J.F1(Reach_21_reset));
Reach_21.Method(N.again, J.F0(Reach_21_again));
Reach_21.Method(N.stop, J.F0(Reach_21_stop));
Reach_21.Method(N.next, J.F0(Reach_21_next));
Reach_21.Method(N.say, J.F4(Reach_21_say));
Reach_21.Method(N.cast, J.F1(Reach_21_cast));
Reach_21.Method(N.hit, J.F1(Reach_21_hit));
Reach_21.Method(N.swing, J.F2(Reach_21_swing));
Reach_21.Method(N.last, J.F0(Reach_21_last));
Reach_21.Method(N.lastStep, J.F1(Reach_21_lastStep));
Reach_21.Method(N.view, J.F1(Reach_21_view));
Reach_21.Method(N.pose, J.F2(Reach_21_pose));
Reach_21.Method(N.update, J.F0(Reach_21_update));
return default(Val);
}
public static Val Reach_21_ctor(Val self, Val G_25, Val D_26) { _ = J.Set(self, N.G, ref S[0], G_25);
_ = J.Set(self, N.D, ref S[1], D_26);
_ = J.Set(self, N.gloom, ref S[2], 0d);
_ = J.Set(self, N.built, ref S[3], false);
return default(Val);
}
public static Val Reach_21_build(Val self) { Val g_28 = default(Val);
double seed_29 = default(double);
Val G_27 = J.Get(self, N.G, ref S[4]);
g_28 = J.Set(self, N.g, ref S[5], (Val)new Three.Group());
_ = J.Set(self, N.built, ref S[6], true);
_ = J.Set(J.Get(g_28, N.userData, ref S[8]), N.level, ref S[9], "shell");
_ = J.M(J.Get(G_27, N.scene, ref S[10]), N.add, ref S[11], g_28);
seed_29 = 11d;
double R_30() => ((seed_29 = ((seed_29 * 16807d) % 2147483647d)) / 2147483647d);
Val rock_31 = (Val)new Three.MeshLambertMaterial(J.O(L0, 5718076d, 1837576d));
Val hot_32 = M_shaders.shiny_9(J.O(L1, 10115632d, 12603408d, 0.5d, 0.8d));
Val geo_33 = J.M(J.A(0d, 1d, 2d), N.map, ref S[12], J.F1((_4, k_39) => M_beasts.egg_8(1d, 1d, 1d, J.F1((_5, q_40) => { double n_41 = (((1d + (Lib.Sin(((J.Xn(q_40, ref S[13]) * 4d) + (J.N(k_39) * 2d))) * 0.16d)) + (Lib.Sin(J.N(J.Add((Val)(((J.Yn(q_40, ref S[14]) * 5d) + (J.Zn(q_40, ref S[15]) * 3d))), k_39))) * 0.14d)) + (Lib.Sin(((J.Zn(q_40, ref S[16]) * 7d) - (J.Xn(q_40, ref S[17]) * 2d))) * 0.09d));
_ = J.M(q_40, N.multiplyScalar, ref S[18], n_41);
return default(Val);
}), 22d, default(Val))));
_ = J.Set(self, N.rocks, ref S[19], J.A());
{ double s_42_o = 90d;
for (; (s_42_o < (END_17 - 60d)); _ = (s_42_o += (26d + (R_30() * 14d)))) { double s_42 = s_42_o;
{ if (J.T(J.M(HANDS_20, N.some, ref S[20], J.F1((_6, h_47) => (Val)((Math.Abs((J.N(J.At(h_47, 0d)) - s_42)) < 34d)))))) { continue;
}
bool low_43 = (R_30() < 0.3d);
double x_44 = (low_43 ? 0d : ((R_30() - 0.5d) * 26d));
double r_45 = (low_43 ? 1d : (3.2d + (R_30() * 2.6d)));
Val m_46 = (Val)new Three.Mesh(J.At(geo_33, Math.Floor((R_30() * 3d))), (low_43 ? hot_32 : rock_31));
_ = J.M(J.Get(m_46, N.position, ref S[21]), N.set, ref S[22], x_44, (low_43 ? (-2.2d) : ((-1d) + (R_30() * 2d))), (-s_42));
if (low_43) { _ = J.M(J.Get(m_46, N.scale, ref S[23]), N.set, ref S[24], 26d, 1.5d, 2d);
} else { _ = J.M(J.Get(m_46, N.scale, ref S[25]), N.set, ref S[26], r_45, (r_45 * (1d + R_30())), r_45);
}
_ = J.M(J.Get(m_46, N.rotation, ref S[27]), N.set, ref S[28], (low_43 ? 0d : (R_30() * 6d)), (low_43 ? 0d : (R_30() * 6d)), 0d);
_ = J.M(g_28, N.add, ref S[29], m_46);
_ = J.M(J.Get(self, N.rocks, ref S[30]), N.push, ref S[31], J.O(L2, s_42, x_44, r_45, low_43, m_46));
} } }
Val far_34 = (Val)new Three.InstancedMesh(J.At(geo_33, 0d), rock_31, 150d);
Val M_35 = (Val)new Three.Matrix4();
Val q_36 = (Val)new Three.Quaternion();
Val e_37 = (Val)new Three.Euler();
Val sc_38 = (Val)new Three.Vector3();
{ double i_48 = 0d;
for (; (i_48 < 150d); i_48++) { { double sd_49 = (J.T((i_48 % 2d)) ? 1d : (-1d));
double k_50 = (4d + (R_30() * 16d));
double x_51 = (sd_49 * ((34d + (k_50 * 1.3d)) + (R_30() * 70d)));
_ = J.M(q_36, N.setFromEuler, ref S[32], J.M(e_37, N.set, ref S[33], (R_30() * 6d), (R_30() * 6d), (R_30() * 6d)));
_ = J.M(far_34, N.setMatrixAt, ref S[34], i_48, J.M(M_35, N.compose, ref S[35], J.M(v_13, N.set, ref S[36], x_51, ((-30d) + (R_30() * 60d)), ((-R_30()) * 1450d)), q_36, J.M(sc_38, N.set, ref S[37], k_50, (k_50 * (0.4d + (R_30() * 0.6d))), k_50)));
} } }
_ = J.Set(far_34, N.frustumCulled, ref S[38], false);
_ = J.M(g_28, N.add, ref S[39], far_34);
_ = J.M(g_28, N.traverse, ref S[40], J.F1((_7, o_52) => { _ = J.Set(J.Get(o_52, N.userData, ref S[42]), N.crisp, ref S[43], true);
return default(Val);
}));
_ = J.Set(self, N.skin, ref S[44], M_entities.gloomMat_68(J.O(L3, 6051442d, 1314847d, 7169192d)));
_ = J.Set(self, N.hands, ref S[63], J.M(J.A(0d, 1d, 2d), N.map, ref S[45], J.F1((_8, i_53) => { Val o_54 = (Val)new Three.Group();
Val H_55 = M_giant.handShape_37(J.F3((_9, geo2_57, par_58, mat_59) => { Val m_60 = (Val)new Three.Mesh(geo2_57, mat_59);
_ = J.Set(J.Get(m_60, N.userData, ref S[47]), N.crisp, ref S[48], true);
_ = J.Set(m_60, N.frustumCulled, ref S[49], false);
_ = J.M(par_58, N.add, ref S[50], m_60);
return m_60;
}), o_54, J.Get(self, N.skin, ref S[51]), (Val)((J.T((J.N(i_53) % 2d)) ? 1d : (-1d))));
Val arm_56 = (Val)new Three.Mesh(J.M(J.M((Val)new Three.CylinderGeometry(3.1d, 5.5d, 60d, 20d, 6d), N.rotateX, ref S[52], (Math.PI / 2d)), N.translate, ref S[53], 0d, 0d, (-36d)), J.Get(self, N.skin, ref S[54]));
_ = J.Set(J.Get(arm_56, N.userData, ref S[56]), N.crisp, ref S[57], true);
_ = J.Set(arm_56, N.frustumCulled, ref S[58], false);
_ = J.M(J.Get(H_55, N.h, ref S[59]), N.add, ref S[60], arm_56);
_ = J.Set(o_54, N.visible, ref S[61], false);
_ = J.M(g_28, N.add, ref S[62], o_54);
return J.O(L4, o_54, H_55, Val.Null, 0d);
})));
_ = J.Set(self, N.bait, ref S[64], M_fx.glowSprite_24((Val)(16751162d), 5d, 1d));
_ = J.Set(J.Get(self, N.bait, ref S[66]), N.visible, ref S[67], false);
_ = J.M(g_28, N.add, ref S[68], J.Get(self, N.bait, ref S[69]));
_ = J.Set(self, N.burn, ref S[70], M_fx.glowSprite_24((Val)(16747056d), 0.01d, 0.9d));
_ = J.M(g_28, N.add, ref S[71], J.Get(self, N.burn, ref S[72]));
return default(Val);
}
public static Val Reach_21_start(Val self) { Val G_61 = J.Get(self, N.G, ref S[73]);
Val V_62 = J.Get(G_61, N.voyage, ref S[74]);
if (!J.T(J.Get(self, N.built, ref S[75]))) { _ = J.M(self, N.build, ref S[76]);
}
_ = J.Set(self, N.at, ref S[80], (Val)new Three.Vector3(J.X(M_world.SHELL_65, ref S[77]), (J.Yn(M_world.SHELL_65, ref S[78]) + 3d), (J.Zn(M_world.SHELL_65, ref S[79]) + FROM_16)));
_ = J.M(J.Get(J.Get(self, N.g, ref S[81]), N.position, ref S[82]), N.copy, ref S[83], J.Get(self, N.at, ref S[84]));
_ = J.Set(J.Get(self, N.g, ref S[86]), N.visible, ref S[87], true);
if (!J.Eq(J.Get(V_62, N.at, ref S[88]), (Val)("cgulf"))) { _ = J.M(V_62, N.moorAt, ref S[89], "cgulf");
}
_ = J.Set(J.Get(V_62, N.planks, ref S[91]), N.visible, ref S[92], false);
_ = J.Set(self, N.on, ref S[93], true);
_ = J.Set(G_61, N.hang, ref S[94], self);
_ = J.Set(self, N.cp, ref S[96], (J.T(out Val t8, J.Get(self, N.cp, ref S[95])) ? t8 : (Val)(0d)));
_ = J.Set(J.Get(self, N.D, ref S[98]), N.orrin, ref S[99], true);
_ = J.M(J.Get(self, N.D, ref S[100]), N.away, ref S[101], J.Get(J.Get(G_61, N.deep, ref S[102]), N.orrin, ref S[103]));
_ = J.M(self, N.reset, ref S[104], J.GetK(AGAIN_19, J.Get(self, N.cp, ref S[105])));
if (!J.T(J.Get(self, N.cp, ref S[106]))) { _ = J.M(J.Get(G_61, N.ui, ref S[107]), N.banner, ref S[108], "the battle for the sun", "The crossing", "She knows you're coming");
_ = J.M(J.Get(G_61, N.ui, ref S[109]), N.hint, ref S[110], "<span class=\"btn\">LS</span> steer &nbsp; <span class=\"btn a\">A</span> hop. Your spells work, too: see what each one does to a ship.", 9d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
}
_ = J.M(J.Get(G_61, N.ui, ref S[111]), N.showHud, ref S[112], true);
_ = J.M(J.Get(G_61, N.ui, ref S[113]), N.objective, ref S[114], "Sail into the sun", 10d);
return default(Val);
}
public static Val Reach_21_reset(Val self, Val s_63) { _ = J.Set(self, N.s, ref S[115], s_63);
_ = J.Set(self, N.x, ref S[116], 0d);
_ = J.Set(self, N.vx, ref S[117], 0d);
_ = J.Set(self, N.y, ref S[118], 0d);
_ = J.Set(self, N.vy, ref S[119], 0d);
_ = J.Set(self, N.t, ref S[120], 0d);
_ = J.Set(self, N.boost, ref S[121], 0d);
_ = J.Set(self, N.dash, ref S[122], 0d);
_ = J.Set(self, N.lure, ref S[123], Val.Null);
_ = J.Set(J.Get(self, N.bait, ref S[125]), N.visible, ref S[126], false);
_ = J.Set(self, N.done, ref S[127], 0d);
_ = J.Set(J.Get(J.Get(self, N.G, ref S[130]), N.player, ref S[131]), N.frozen, ref S[132], false);
{ Arr t12 = J.It(J.Get(self, N.hands, ref S[133])); for (int it12 = 0; it12 < t12.n; it12++) { Val h_64 = t12.a[it12];
{ _ = J.Set(h_64, N.k, ref S[134], Val.Null);
_ = J.Set(J.Get(h_64, N.o, ref S[136]), N.visible, ref S[137], false);
} } }
_ = J.Set(self, N.used, ref S[139], J.Len(J.M(HANDS_20, N.filter, ref S[138], J.F1((_12, h_65) => (Val)(J.Lt(J.At(h_65, 0d), J.Add(s_63, (Val)(60d))))))));
_ = J.Set(self, N.talk, ref S[140], (Val)J.O0());
_ = J.M(J.Get(J.Get(self, N.burn, ref S[141]), N.scale, ref S[142]), N.setScalar, ref S[143], 0.01d);
_ = J.M(self, N.view, ref S[144], 1d);
return default(Val);
}
public static Val Reach_21_again(Val self) { Val G_66 = J.Get(self, N.G, ref S[145]);
_ = J.Set(self, N.cp, ref S[149], (J.Len(J.M(AGAIN_19, N.filter, ref S[146], J.F1((_14, q_67) => (Val)(J.Le(q_67, J.Get(self, N.s, ref S[148])))))) - 1d));
_ = J.M(self, N.reset, ref S[150], J.GetK(AGAIN_19, J.Get(self, N.cp, ref S[151])));
_ = J.M(J.Get(G_66, N.ui, ref S[152]), N.call, ref S[153], "Orrin", J.At(J.A("Again! We nearly had it! I say \"we.\"", "She doesn't like fire. No, she LOVES fire. That's it! Throw it somewhere else!", "Same again, but without that last part!"), ((J.T(out double t14, J.Gn(J.Get(self, N.D, ref S[154]), N.faints, ref S[155])) ? t14 : 0d) % 3d)), 4d);
return (Val)(true);
}
public static Val Reach_21_stop(Val self) { Val G_68 = J.Get(self, N.G, ref S[156]);
_ = J.Set(self, N.on, ref S[157], false);
if (J.Eq(J.Get(G_68, N.hang, ref S[158]), self)) { _ = J.Set(G_68, N.hang, ref S[159], Val.Null);
}
_ = J.Set(G_68, N.camView, ref S[160], Val.Null);
if (J.T(J.Get(self, N.g, ref S[161]))) { _ = J.Set(J.Get(self, N.g, ref S[163]), N.visible, ref S[164], false);
}
return default(Val);
}
public static Val Reach_21_next(Val self) { return J.O(L5, "Sail into the sun", Val.Null);
}
public static Val Reach_21_say(Val self, Val k_69, Val who_70, Val l_71, Val p17_3) { Val s_72 = J.Def(p17_3) ? p17_3 : (Val)(3.5d);
if (J.T(J.GetK(J.Get(self, N.talk, ref S[165]), k_69))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.talk, ref S[167]), k_69, 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[168]), N.ui, ref S[169]), N.call, ref S[170], who_70, l_71, s_72);
return default(Val);
}
public static Val Reach_21_cast(Val self, Val kind_73) { Val G_74 = J.Get(self, N.G, ref S[171]);
if ((!J.T(J.Get(self, N.on, ref S[172])) || J.T(J.Get(self, N.done, ref S[173])))) { return (Val)(true);
}
double dir_75 = ((J.N((J.T(out Val t19, (J.NN(out Val t20, J.Get(G_74, N.input, ref S[176])) ? J.Get(t20, N.moveX, ref S[177]) : default(Val))) ? t19 : (Val)(0d))) > 0.2d) ? (-1d) : ((J.N((J.T(out Val t23, (J.NN(out Val t24, J.Get(G_74, N.input, ref S[180])) ? J.Get(t24, N.moveX, ref S[181]) : default(Val))) ? t23 : (Val)(0d))) < (-0.2d)) ? 1d : ((J.Xn(self, ref S[183]) > 0d) ? (-1d) : 1d)));
if (J.Eq(kind_73, (Val)("ember"))) { _ = J.Set(self, N.lure, ref S[186], J.O(L6, clamp_18((J.Xn(self, ref S[184]) + (dir_75 * 15d)), (-21d), 21d), J.Add(J.Get(self, N.s, ref S[185]), (Val)(46d)), 0d));
_ = M_audio.sfx_20((Val)("ember"), default(Val));
_ = M_input.rumble_8(0.3d, 0.2d, 120d);
} else if (J.Eq(kind_73, (Val)("gale"))) { _ = J.Set(self, N.boost, ref S[187], 1.5d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = M_input.rumble_8(0.4d, 0.4d, 200d);
} else if (J.Eq(kind_73, (Val)("terra"))) { _ = J.Set(self, N.dash, ref S[188], 0.4d);
_ = J.Set(self, N.dashD, ref S[189], (-dir_75));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_74, N.shake, ref S[190], 0.3d);
_ = M_input.rumble_8(0.8d, 0.4d, 200d);
_ = J.Set(J.Get(G_74, N.player, ref S[194]), N.iframes, ref S[195], Lib.Max(J.Gn(J.Get(G_74, N.player, ref S[192]), N.iframes, ref S[193]), 0.5d));
} else { if ((J.Yn(self, ref S[197]) < 0.4d)) { _ = J.Set(self, N.vy, ref S[198], 21d);
_ = M_audio.sfx_20((Val)("tide"), default(Val));
_ = M_fx.burst_22(J.M(v_13, N.set, ref S[199], (J.Xn(J.Get(self, N.at, ref S[200]), ref S[201]) + J.Xn(self, ref S[202])), (J.Yn(J.Get(self, N.at, ref S[203]), ref S[204]) - 1d), (J.Zn(J.Get(self, N.at, ref S[205]), ref S[206]) - J.N(J.Get(self, N.s, ref S[207])))), J.O(L7, 40d, 10476799d, 9d, 0.7d, 0.7d, true));
}
}


return (Val)(true);
}
public static Val Reach_21_hit(Val self, Val from_76) { Val G_77 = J.Get(self, N.G, ref S[208]);
Val pl_78 = J.Get(G_77, N.player, ref S[209]);
if ((J.T(J.Get(G_77, N.peace, ref S[210])) || (J.Gn(pl_78, N.iframes, ref S[212]) > 0d))) { return default(Val);
}
_ = J.M(v_13, N.set, ref S[213], from_76, J.Y(J.Get(pl_78, N.pos, ref S[214]), ref S[215]), J.Z(J.Get(pl_78, N.pos, ref S[216]), ref S[217]));
if (J.T(J.M(pl_78, N.hurt, ref S[218], v_13, G_77))) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_77, N.shake, ref S[219], 0.8d);
_ = J.Set(self, N.vx, ref S[223], J.Add(J.Get(self, N.vx, ref S[220]), (Val)((((J.Xn(self, ref S[222]) > J.N(from_76)) ? 1d : (-1d)) * 12d))));
}
return default(Val);
}
public static Val Reach_21_swing(Val self, Val dt_79, Val input_80) { Val G_81 = J.Get(self, N.G, ref S[224]);
Val pl_82 = J.Get(G_81, N.player, ref S[225]);
if (!J.T(J.Get(self, N.on, ref S[226]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[228], J.Add(J.Get(self, N.t, ref S[227]), dt_79));
double k_83 = Lib.Min(1d, (J.N(dt_79) * 3.2d));
_ = J.Set(self, N.boost, ref S[230], Lib.Max(0d, (J.N(J.Get(self, N.boost, ref S[229])) - J.N(dt_79))));
_ = J.Set(self, N.dash, ref S[232], (J.Gn(self, N.dash, ref S[231]) - J.N(dt_79)));
double sp_84 = (SPEED_15 + ((J.N(J.Get(self, N.boost, ref S[234])) > 0d) ? 17d : 0d));
if (J.T(J.Get(self, N.done, ref S[235]))) { _ = (sp_84 = 34d);
_ = J.Set(self, N.x, ref S[238], (J.Xn(self, ref S[236]) + ((0d - J.Xn(self, ref S[237])) * Lib.Min(1d, (J.N(dt_79) * 2d)))));
_ = J.Set(self, N.vx, ref S[239], 0d);
} else { _ = J.Set(self, N.vx, ref S[243], J.Add(J.Get(self, N.vx, ref S[240]), (Val)(((((J.T(out double t26, J.Gn(input_80, N.moveX, ref S[241])) ? t26 : 0d) * 17d) - J.N(J.Get(self, N.vx, ref S[242]))) * k_83))));
if ((J.Gn(self, N.dash, ref S[245]) > 0d)) { _ = J.Set(self, N.vx, ref S[247], (J.Gn(self, N.dashD, ref S[246]) * 34d));
}
_ = J.Set(self, N.x, ref S[250], clamp_18((J.Xn(self, ref S[248]) + (J.N(J.Get(self, N.vx, ref S[249])) * J.N(dt_79))), (-W_14), W_14));
if ((Math.Abs(J.Xn(self, ref S[251])) == W_14)) { _ = J.Set(self, N.vx, ref S[252], 0d);
}
if ((J.T(J.Get(J.Get(input_80, N.pressed, ref S[253]), N.jump, ref S[254])) && (J.Yn(self, ref S[256]) < 0.3d))) { _ = J.Set(self, N.vy, ref S[257], 14d);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
}
}
_ = J.Set(self, N.vy, ref S[259], (J.N(J.Get(self, N.vy, ref S[258])) - (30d * J.N(dt_79))));
_ = J.Set(self, N.y, ref S[262], Lib.Max(0d, (J.Yn(self, ref S[260]) + (J.N(J.Get(self, N.vy, ref S[261])) * J.N(dt_79)))));
if ((J.Yn(self, ref S[263]) == 0d)) { if ((J.N(J.Get(self, N.vy, ref S[265])) < (-9d))) { _ = M_audio.sfx_20((Val)("land"), default(Val));
_ = J.M(G_81, N.shake, ref S[266], 0.2d);
_ = M_input.rumble_8(0.4d, 0.2d, 90d);
}
_ = J.Set(self, N.vy, ref S[267], 0d);
}
_ = J.Set(self, N.s, ref S[269], J.Add(J.Get(self, N.s, ref S[268]), (Val)((sp_84 * J.N(dt_79)))));
{ Arr t27 = J.It(J.Get(self, N.rocks, ref S[270])); for (int it27 = 0; it27 < t27.n; it27++) { Val r_85 = t27.a[it27];
{ double d_86 = (J.N(J.Get(r_85, N.s, ref S[271])) - J.N(J.Get(self, N.s, ref S[272])));
if (((Math.Abs(d_86) < 4d) && (J.T(J.Get(r_85, N.low, ref S[273])) ? (J.Yn(self, ref S[275]) < 1.5d) : ((Math.Abs((J.Xn(r_85, ref S[279]) - J.Xn(self, ref S[280]))) < (J.Gn(r_85, N.r, ref S[281]) + 1.9d)) && (J.Yn(self, ref S[283]) < 5d))))) { _ = J.M(self, N.hit, ref S[284], (J.Xn(J.Get(self, N.at, ref S[285]), ref S[286]) + J.Xn(r_85, ref S[287])));
if ((J.T(J.Get(r_85, N.low, ref S[288])) && (J.Gn(pl_82, N.hurtT, ref S[290]) > 0.9d))) { _ = J.Set(self, N.vy, ref S[292], Lib.Max(J.N(J.Get(self, N.vy, ref S[291])), 9d));
}
}
if (((J.T(J.Get(r_85, N.low, ref S[293])) && (d_86 > 0d)) && (d_86 < 60d))) { _ = J.M(self, N.say, ref S[294], "jump", "Orrin", "Up! Up! Over it! Ships go up, I've seen it!");
}
} } }
if (J.T(J.Get(self, N.lure, ref S[295]))) { _ = J.Set(J.Tmp(out Val t28, J.Get(self, N.lure, ref S[296])), N.t, ref S[298], J.Add(J.Get(t28, N.t, ref S[297]), dt_79));
_ = J.Set(J.Get(self, N.bait, ref S[300]), N.visible, ref S[301], true);
_ = J.M(J.Get(J.Get(self, N.bait, ref S[302]), N.position, ref S[303]), N.set, ref S[304], J.X(J.Get(self, N.lure, ref S[305]), ref S[306]), (3d + (Lib.Sin((J.N(J.Get(J.Get(self, N.lure, ref S[307]), N.t, ref S[308])) * 9d)) * 0.4d)), (-J.N(J.Get(J.Get(self, N.lure, ref S[309]), N.s, ref S[310]))));
_ = J.M(J.Get(J.Get(self, N.bait, ref S[311]), N.scale, ref S[312]), N.setScalar, ref S[313], (6d + Lib.Sin((J.N(J.Get(J.Get(self, N.lure, ref S[314]), N.t, ref S[315])) * 23d))));
_ = M_fx.spawn_19(J.M(J.M(v_13, N.copy, ref S[316], J.Get(J.Get(self, N.bait, ref S[317]), N.position, ref S[318])), N.add, ref S[319], J.Get(self, N.at, ref S[320])), J.O(L8, 0d, 3d, 0d), J.O(L9, 16752704d, 0.7d, 0.7d));
if (((J.N(J.Get(J.Get(self, N.lure, ref S[323]), N.t, ref S[324])) > 3d) || (J.N(J.Get(J.Get(self, N.lure, ref S[328]), N.s, ref S[329])) < (J.N(J.Get(self, N.s, ref S[330])) - 6d)))) { _ = J.Set(self, N.lure, ref S[331], Val.Null);
_ = J.Set(J.Get(self, N.bait, ref S[333]), N.visible, ref S[334], false);
}
}
if (((J.Gn(self, N.used, ref S[336]) < J.Len(HANDS_20)) && ((J.N(J.At(J.GetK(HANDS_20, J.Get(self, N.used, ref S[339])), 0d)) - J.N(J.Get(self, N.s, ref S[340]))) < 105d))) { Val h_87 = J.M(J.Get(self, N.hands, ref S[341]), N.find, ref S[342], J.F1((_21, q_88) => (Val)(!J.T(J.Get(q_88, N.k, ref S[343])))));
if (J.T(h_87)) { Val t31 = J.At(HANDS_20, (J.N(J.Set(self, N.used, ref S[345], J.Gn(self, N.used, ref S[344]) + 1d)) - 1d));
Val s_89 = J.At(t31, 0d);
Val side_90 = J.At(t31, 1d);
_ = J.Set(h_87, N.k, ref S[346], J.O(L10, s_89, side_90, 0d, (J.N(side_90) * 15d), 0d));
_ = J.Set(h_87, N.x, ref S[347], (J.N(side_90) * 24d));
_ = J.Set(h_87, N.y, ref S[348], (-26d));
_ = J.Set(J.Get(h_87, N.o, ref S[350]), N.visible, ref S[351], true);
_ = J.Set(h_87, N.curl, ref S[352], 0d);
_ = J.M(self, N.say, ref S[353], "hand", "Ember", "That mountain's got FINGERS!");
if ((J.Gn(self, N.used, ref S[354]) == 2d)) { _ = J.M(self, N.say, ref S[355], "fire", "Orrin", "She grabs whatever's brightest! Throw some fire! Not at us!", 4.5d);
}
if ((J.Gn(self, N.used, ref S[356]) == 5d)) { _ = J.M(self, N.say, ref S[357], "two", "Orrin", "Two of them! Left! No, my left!");
}
if ((J.Gn(self, N.used, ref S[358]) == 8d)) { _ = J.M(self, N.say, ref S[359], "luck", "Ember", "She keeps falling for it!");
}
_ = M_audio.sfx_20((Val)("growl"), 0.7d);
}
}
{ Arr t33 = J.It(J.Get(self, N.hands, ref S[360])); for (int it33 = 0; it33 < t33.n; it33++) { Val h_91 = t33.a[it33];
{ if (J.T(J.Get(h_91, N.k, ref S[361]))) { Val q_92 = J.Get(h_91, N.k, ref S[362]);
double d_93 = (J.N(J.Get(q_92, N.s, ref S[363])) - J.N(J.Get(self, N.s, ref S[364])));
_ = J.Set(q_92, N.t, ref S[366], J.Add(J.Get(q_92, N.t, ref S[365]), dt_79));
double e_94 = Lib.Min(1d, (J.N(dt_79) * ((d_93 < 60d) ? 3.4d : 1.8d)));
Val l_95 = J.Get(self, N.lure, ref S[367]);
if (!J.T(J.Get(q_92, N.did, ref S[368]))) { if (((J.T(l_95) && !J.T(J.Get(q_92, N.l, ref S[369]))) && (d_93 > 8d))) { _ = J.Set(q_92, N.l, ref S[370], l_95);
}
double to_96 = (J.T(J.Get(q_92, N.l, ref S[371])) ? J.Xn(J.Get(q_92, N.l, ref S[372]), ref S[373]) : ((d_93 < 66d) ? J.Xn(self, ref S[374]) : (J.N(J.Get(q_92, N.side, ref S[375])) * 13d)));
if (((d_93 > 17d) || J.T(J.Get(q_92, N.l, ref S[376])))) { _ = J.Set(q_92, N.tx, ref S[377], to_96);
}
_ = J.Set(h_91, N.x, ref S[382], (J.Xn(h_91, ref S[378]) + (((J.Gn(q_92, N.tx, ref S[379]) + (J.N(J.Get(q_92, N.side, ref S[380])) * 1d)) - J.Xn(h_91, ref S[381])) * e_94)));
_ = J.Set(h_91, N.y, ref S[385], (J.Yn(h_91, ref S[383]) + ((3.4d - J.Yn(h_91, ref S[384])) * Lib.Min(1d, (J.N(dt_79) * 2.4d)))));
if ((d_93 < (J.T(J.Get(q_92, N.l, ref S[387])) ? 26d : 5d))) { _ = J.Set(q_92, N.did, ref S[388], 1d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_81, N.shake, ref S[389], (J.T(J.Get(q_92, N.l, ref S[390])) ? 0.3d : 0.6d));
if (J.T(J.Get(q_92, N.l, ref S[391]))) { _ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_fx.burst_22(J.M(v_13, N.set, ref S[392], (J.Xn(J.Get(self, N.at, ref S[393]), ref S[394]) + J.Xn(h_91, ref S[395])), (J.Yn(J.Get(self, N.at, ref S[396]), ref S[397]) + 3d), (J.Zn(J.Get(self, N.at, ref S[398]), ref S[399]) - J.N(J.Get(q_92, N.s, ref S[400])))), J.O(L11, 60d, 16752704d, 10d, 0.8d, 0.8d));
if (J.Eq(J.Get(self, N.lure, ref S[401]), J.Get(q_92, N.l, ref S[402]))) { _ = J.Set(self, N.lure, ref S[403], Val.Null);
_ = J.Set(J.Get(self, N.bait, ref S[405]), N.visible, ref S[406], false);
}
} else if (((Math.Abs((J.Xn(h_91, ref S[409]) - J.Xn(self, ref S[410]))) < 6d) && (J.Yn(self, ref S[412]) < 5d))) { _ = J.M(self, N.hit, ref S[413], J.Add((Val)((J.Xn(J.Get(self, N.at, ref S[414]), ref S[415]) + J.Xn(h_91, ref S[416]))), J.Get(q_92, N.side, ref S[417])));
}

}
} else { _ = J.Set(h_91, N.y, ref S[419], (J.Yn(h_91, ref S[418]) - (J.N(dt_79) * 7d)));
}
_ = J.Set(h_91, N.curl, ref S[424], (J.Gn(h_91, N.curl, ref S[420]) + (((J.T(J.Get(q_92, N.did, ref S[421])) ? 1d : ((d_93 < 40d) ? 0.12d : (-0.05d))) - J.Gn(h_91, N.curl, ref S[422])) * Lib.Min(1d, (J.N(dt_79) * (J.T(J.Get(q_92, N.did, ref S[423])) ? 11d : 4d))))));
_ = J.M(J.Get(J.Get(h_91, N.o, ref S[425]), N.position, ref S[426]), N.set, ref S[427], J.X(h_91, ref S[428]), J.Y(h_91, ref S[429]), ((-J.N(J.Get(q_92, N.s, ref S[430]))) - 2d));
_ = J.M(J.Get(J.Get(h_91, N.o, ref S[431]), N.rotation, ref S[432]), N.set, ref S[433], (-0.95d), (J.N(J.Get(q_92, N.side, ref S[434])) * (-0.25d)), (J.N(J.Get(q_92, N.side, ref S[435])) * 0.35d), "YXZ");
_ = M_giant.curlHand_38(J.Get(h_91, N.H, ref S[436]), J.Gn(h_91, N.curl, ref S[437]), J.Get(self, N.t, ref S[438]), default(Val));
if ((d_93 < (-16d))) { _ = J.Set(h_91, N.k, ref S[439], Val.Null);
_ = J.Set(J.Get(h_91, N.o, ref S[441]), N.visible, ref S[442], false);
}
}
} } }
if ((J.N(J.Get(self, N.s, ref S[444])) > 470d)) { _ = J.M(self, N.say, ref S[445], "see", "Ember", "I can see her. I can see her whole face.", 4d);
}
if ((J.N(J.Get(self, N.s, ref S[447])) > 900d)) { _ = J.M(self, N.say, ref S[448], "drum", "Orrin", "Hold it steady! Steady! I once knew a goat who... never mind!", 4d);
}
if ((!J.T(J.Get(self, N.done, ref S[449])) && (J.N(J.Get(self, N.s, ref S[451])) > (END_17 - 130d)))) { _ = J.M(self, N.last, ref S[452]);
}
if (J.T(J.Get(self, N.done, ref S[453]))) { _ = J.M(self, N.lastStep, ref S[454], dt_79);
if (!J.T(J.Get(self, N.on, ref S[455]))) { return default(Val);
}
}
_ = J.M(self, N.view, ref S[456], Lib.Min(1d, (J.N(dt_79) * 7d)));
_ = J.M(self, N.pose, ref S[457], dt_79, sp_84);
return default(Val);
}
public static Val Reach_21_last(Val self) { Val G_97 = J.Get(self, N.G, ref S[458]);
_ = J.Set(self, N.done, ref S[459], 1d);
_ = J.Set(self, N.lt, ref S[460], 0d);
{ Arr t36 = J.It(J.Get(self, N.hands, ref S[461])); for (int it36 = 0; it36 < t36.n; it36++) { Val h_98 = t36.a[it36];
{ _ = J.Set(h_98, N.k, ref S[462], Val.Null);
_ = J.Set(J.Get(h_98, N.o, ref S[464]), N.visible, ref S[465], false);
} } }
_ = J.M(J.Get(G_97, N.ui, ref S[466]), N.call, ref S[467], "Orrin", "She's closing on us! There! Between those two! GO!", 3.5d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_input.rumble_8(1d, 0.6d, 1200d);
{ Arr t38 = J.It(J.M(J.Get(self, N.hands, ref S[468]), N.slice, ref S[469], 0d, 2d)); for (int it38 = 0; it38 < t38.n; it38++) { Val h_99 = t38.a[it38];
{ _ = J.Set(J.Get(h_99, N.o, ref S[471]), N.visible, ref S[472], true);
_ = J.Set(h_99, N.curl, ref S[473], 0d);
} } }
return default(Val);
}
public static Val Reach_21_lastStep(Val self, Val dt_100) { double c_102 = default(double);
Val G_101 = J.Get(self, N.G, ref S[474]);
_ = J.Set(self, N.lt, ref S[476], J.Add(J.Get(self, N.lt, ref S[475]), dt_100));
c_102 = clamp_18((J.N(J.Get(self, N.lt, ref S[477])) / 3d), 0d, 1d);
_ = J.M(J.A(0d, 1d), N.forEach, ref S[478], J.F1((_24, i_103) => { Val h_104 = J.GetK(J.Get(self, N.hands, ref S[479]), i_103);
double sd_105 = (J.T(i_103) ? 1d : (-1d));
_ = J.Set(h_104, N.curl, ref S[480], (c_102 * 0.3d));
_ = J.M(J.Get(J.Get(h_104, N.o, ref S[481]), N.scale, ref S[482]), N.setScalar, ref S[483], 2.4d);
_ = J.M(J.Get(J.Get(h_104, N.o, ref S[484]), N.position, ref S[485]), N.set, ref S[486], (sd_105 * (32d - (c_102 * 11d))), (-4d), ((-END_17) - 4d));
_ = J.M(J.Get(J.Get(h_104, N.o, ref S[487]), N.rotation, ref S[488]), N.set, ref S[489], (-1.45d), 0d, 0d, "YXZ");
_ = M_giant.curlHand_38(J.Get(h_104, N.H, ref S[490]), J.Gn(h_104, N.curl, ref S[491]), J.Get(self, N.t, ref S[492]), default(Val));
return default(Val);
}));
if (((J.N(J.Get(self, N.s, ref S[494])) > (END_17 - 14d)) && !J.T(J.Get(self, N.fire, ref S[495])))) { _ = J.Set(self, N.fire, ref S[496], 1d);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(J.Get(G_101, N.ui, ref S[497]), N.call, ref S[498], "Ember", "We're on fire! WE'RE ON FIRE! THIS IS GREAT!", 2.5d);
}
_ = J.M(J.Get(J.Get(self, N.burn, ref S[499]), N.scale, ref S[500]), N.setScalar, ref S[501], (J.T(J.Get(self, N.fire, ref S[502])) ? (16d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[503])) * 21d)) * 2d)) : 0.01d));
_ = J.M(J.Get(J.Get(self, N.burn, ref S[504]), N.position, ref S[505]), N.set, ref S[506], J.X(self, ref S[507]), 7d, (-J.N(J.Get(self, N.s, ref S[508]))));
if (J.T(J.Get(self, N.fire, ref S[509]))) { { double i_106 = 0d;
for (; (i_106 < 3d); i_106++) { { _ = M_fx.spawn_19(J.M(v_13, N.set, ref S[510], ((J.Xn(J.Get(self, N.at, ref S[511]), ref S[512]) + J.Xn(self, ref S[513])) + ((Lib.Random() - 0.5d) * 3d)), ((J.Yn(J.Get(self, N.at, ref S[514]), ref S[515]) + 5d) + (Lib.Random() * 4d)), (J.Zn(J.Get(self, N.at, ref S[516]), ref S[517]) - J.N(J.Get(self, N.s, ref S[518])))), J.O(L8, 0d, 4d, 16d), J.O(L9, 16747056d, 0.8d, 1d));
} } }
}
if (((J.N(J.Get(self, N.s, ref S[520])) > (FROM_16 - 52d)) && J.Eq(J.Get(self, N.done, ref S[521]), (Val)(1d)))) { _ = J.Set(self, N.done, ref S[522], 2d);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(G_101, N.shake, ref S[523], 1d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(J.Get(G_101, N.ui, ref S[524]), N.flash, ref S[525], 1d, "#ffe0b0");
_ = J.M(J.Get(G_101, N.ui, ref S[526]), N.fadeTo, ref S[527], 1d, 0.15d);
_ = J.Set(self, N.ht, ref S[528], 0d);
}
if (J.Eq(J.Get(self, N.done, ref S[529]), (Val)(2d))) { _ = J.Set(self, N.ht, ref S[531], J.Add(J.Get(self, N.ht, ref S[530]), dt_100));
if ((J.N(J.Get(self, N.ht, ref S[533])) > 1.3d)) { { Arr t40 = J.It(J.Get(self, N.hands, ref S[534])); for (int it40 = 0; it40 < t40.n; it40++) { Val h_107 = t40.a[it40];
{ _ = J.M(J.Get(J.Get(h_107, N.o, ref S[535]), N.scale, ref S[536]), N.setScalar, ref S[537], 1d);
} } }
_ = J.Set(self, N.fire, ref S[538], 0d);
_ = J.M(self, N.stop, ref S[539]);
_ = J.M(J.Get(G_101, N.ui, ref S[540]), N.fadeTo, ref S[541], 0d, 1d);
_ = J.Set(J.Get(J.Get(G_101, N.giant, ref S[544]), N.S, ref S[545]), N.n, ref S[546], 0d);
_ = J.Set(J.Get(J.Get(G_101, N.giant, ref S[549]), N.S, ref S[550]), N.gone, ref S[551], J.A());
_ = J.M(J.Get(self, N.D, ref S[552]), N.begin, ref S[553], 3d);
}
}
return default(Val);
}
public static Val Reach_21_view(Val self, Val k_108) { Val G_109 = J.Get(self, N.G, ref S[554]);
Val c_110 = (J.T(out Val t43, J.Get(self, N.cv, ref S[555])) ? t43 : (Val)J.Set(self, N.cv, ref S[556], (Val)new Three.Vector3()));
Val a_111 = (J.T(out Val t44, J.Get(self, N.av, ref S[557])) ? t44 : (Val)J.Set(self, N.av, ref S[558], (Val)new Three.Vector3()));
double x_112 = (J.Xn(J.Get(self, N.at, ref S[559]), ref S[560]) + (J.Xn(self, ref S[561]) * 0.8d));
double z_113 = (J.Zn(J.Get(self, N.at, ref S[562]), ref S[563]) - J.N(J.Get(self, N.s, ref S[564])));
double j_114 = ((J.Gn(J.Get(G_109, N.player, ref S[567]), N.hurtT, ref S[568]) > 0.7d) ? (Lib.Sin((J.N(J.Get(self, N.t, ref S[569])) * 55d)) * 0.3d) : 0d);
_ = J.M(v_13, N.set, ref S[570], (x_112 + j_114), ((J.Yn(J.Get(self, N.at, ref S[571]), ref S[572]) + 20d) + (J.Yn(self, ref S[573]) * 0.4d)), 0d);
_ = J.M(c_110, N.lerp, ref S[574], v_13, k_108);
_ = J.Set(c_110, N.z, ref S[576], ((z_113 + 16d) + (J.N(J.Get(self, N.boost, ref S[575])) * 2d)));
_ = J.M(v_13, N.set, ref S[577], (x_112 + (J.N(J.Get(self, N.vx, ref S[578])) * 0.12d)), ((J.Yn(J.Get(self, N.at, ref S[579]), ref S[580]) - 1d) + (J.Yn(self, ref S[581]) * 0.3d)), 0d);
_ = J.M(a_111, N.lerp, ref S[582], v_13, k_108);
_ = J.Set(a_111, N.z, ref S[583], (z_113 - 28d));
_ = J.Set(G_109, N.camView, ref S[585], J.O(L12, c_110, a_111, (60d + (J.N(J.Get(self, N.boost, ref S[584])) * 7d))));
return default(Val);
}
public static Val Reach_21_pose(Val self, Val dt_115, Val sp_116) { Val G_117 = J.Get(self, N.G, ref S[586]);
Val V_118 = J.Get(G_117, N.voyage, ref S[587]);
Val s_119 = J.Get(V_118, N.ship, ref S[588]);
Val pl_120 = J.Get(G_117, N.player, ref S[589]);
double y_121 = ((J.Yn(J.Get(self, N.at, ref S[590]), ref S[591]) + J.Yn(self, ref S[592])) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[593])) * 1.7d)) * 0.15d));
_ = J.Set(J.Get(J.Get(J.Get(V_118, N.moors, ref S[597]), N.cgulf, ref S[598]), N.c, ref S[599]), N.y, ref S[600], y_121);
_ = J.M(J.Get(s_119, N.position, ref S[601]), N.set, ref S[602], (J.Xn(J.Get(self, N.at, ref S[603]), ref S[604]) + J.Xn(self, ref S[605])), y_121, (J.Zn(J.Get(self, N.at, ref S[606]), ref S[607]) - J.N(J.Get(self, N.s, ref S[608]))));
_ = J.M(J.Get(s_119, N.rotation, ref S[609]), N.set, ref S[610], clamp_18((J.N(J.Get(self, N.vy, ref S[611])) * 0.018d), (-0.3d), 0.3d), Math.PI, clamp_18((J.N(J.Get(self, N.vx, ref S[612])) * 0.022d), (-0.45d), 0.45d));
_ = J.M(s_119, N.updateMatrixWorld, ref S[613], true);
Val h_122 = J.M(V_118, N.helmPos, ref S[614]);
_ = J.M(J.Get(pl_120, N.pos, ref S[615]), N.set, ref S[616], J.X(h_122, ref S[617]), (J.Yn(h_122, ref S[618]) - 0.55d), (J.Zn(h_122, ref S[619]) + 1d));
_ = J.M(J.Get(pl_120, N.vel, ref S[620]), N.set, ref S[621], 0d, 0d, 0d);
_ = J.Set(pl_120, N.yaw, ref S[622], Math.PI);
_ = J.M(J.Get(pl_120, N.lastSafe, ref S[623]), N.copy, ref S[624], J.Get(pl_120, N.pos, ref S[625]));
_ = J.M(pl_120, N.hangPose, ref S[626], dt_115, G_117, 0d, 0d, "Idle");
if ((Lib.Random() < ((J.N(dt_115) * J.N(sp_116)) * 1.4d))) { _ = M_fx.spawn_19(J.M(v_13, N.set, ref S[627], (J.Xn(J.Get(s_119, N.position, ref S[628]), ref S[629]) + ((Lib.Random() - 0.5d) * 60d)), (y_121 + ((Lib.Random() - 0.3d) * 24d)), (J.Zn(J.Get(s_119, N.position, ref S[630]), ref S[631]) - 60d)), J.O(L8, 0d, 0d, 20d), J.O(L13, ((Lib.Random() < 0.5d) ? 16751184d : 9076928d), 2d, 0.5d, 0d));
}
return default(Val);
}
public static Val Reach_21_update(Val self) { return default(Val);
}
public static double clamp_18(double x_22, double a_23, double b_24) => Lib.Max(a_23, Lib.Min(b_24, x_22));
}
}
