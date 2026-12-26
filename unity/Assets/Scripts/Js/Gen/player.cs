// Written by unity/tools/translate from src/player.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_player {
static readonly Site[] S = new Site[1004];
static readonly Lit L0 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite);
static readonly Lit L1 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side);
static readonly Lit L2 = new Lit(N.gy, N.on);
static readonly Lit L3 = new Lit(N.x, N.z);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L6 = new Lit(N.x, N.y, N.z);
static readonly Lit L7 = new Lit(N.color, N.life, N.size);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat, N.up);
public static double SPRINT_13;
public static double LONG_V_14;
public static double LONG_UP_15;
public static double KICK_UP_16;
public static double KICK_OUT_17;
public static double POUND_V_18;
public static double POUND_R_19;
public static double RUN_20;
public static double GLIDE_SPEED_21;
public static double JUMP_V_22;
public static double G_UP_23;
public static double G_DOWN_24;
public static double GLIDE_SINK_25;
public static double DODGE_V_26;
public static Val v3_27;
public static Val v3t_28;
public static readonly Cls Player_29 = new Cls("Player");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; SPRINT_13 = default(double); LONG_V_14 = default(double); LONG_UP_15 = default(double); KICK_UP_16 = default(double); KICK_OUT_17 = default(double); POUND_V_18 = default(double); POUND_R_19 = default(double); RUN_20 = default(double); GLIDE_SPEED_21 = default(double); JUMP_V_22 = default(double); G_UP_23 = default(double); G_DOWN_24 = default(double); GLIDE_SINK_25 = default(double); DODGE_V_26 = default(double); v3_27 = default(Val); v3t_28 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_hero.Init();
Main();
}
static Val Main() { Val self = default(Val);
SPRINT_13 = 1.5d;
LONG_V_14 = 15.5d;
LONG_UP_15 = 9.5d;
KICK_UP_16 = 12.6d;
KICK_OUT_17 = 8.5d;
POUND_V_18 = 40d;
POUND_R_19 = 3.4d;
RUN_20 = 8.4d;
GLIDE_SPEED_21 = 11d;
JUMP_V_22 = 13.4d;
G_UP_23 = 31d;
G_DOWN_24 = 44d;
GLIDE_SINK_25 = 2.3d;
DODGE_V_26 = 18d;
v3_27 = (Val)new Three.Vector3();
v3t_28 = (Val)new Three.Vector3();
Player_29.Setup(default(Val));
Player_29.ctor = (Fn)J.F1(Player_29_ctor).o;
Player_29.Method(N.play, J.F4(Player_29_play));
Player_29.Method(N.oneShot, J.F3(Player_29_oneShot));
Player_29.Method(N.facing, J.F0(Player_29_facing));
Player_29.Method(N.teleport, J.F2(Player_29_teleport));
Player_29.Method(N.floorAt, J.F4(Player_29_floorAt));
Player_29.Method(N.ridePose, J.F4(Player_29_ridePose));
Player_29.Method(N.hangPose, J.F4(Player_29_hangPose));
Player_29.Method(N.touchWall, J.F3(Player_29_touchWall));
Player_29.Method(N.poundLand, J.F2(Player_29_poundLand));
Player_29.Method(N.update, J.F4(Player_29_update));
Player_29.Method(N.hurt, J.F2(Player_29_hurt));
return default(Val);
}
public static Val Player_29_ctor(Val self, Val gltf_30) { _ = J.Set(self, N.root, ref S[0], (Val)new Three.Group());
_ = J.Set(self, N.model, ref S[2], J.Get(gltf_30, N.scene, ref S[1]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[3]), N.scale, ref S[4]), N.setScalar, ref S[5], M_hero.HERO_SCALE_9);
_ = J.M(J.Get(self, N.root, ref S[6]), N.add, ref S[7], J.Get(self, N.model, ref S[8]));
_ = J.Set(self, N.mixer, ref S[10], (Val)new Three.AnimationMixer(J.Get(self, N.model, ref S[9])));
_ = J.Set(self, N.actions, ref S[11], (Val)J.O0());
{ Arr t1 = J.It(J.Get(gltf_30, N.animations, ref S[12])); for (int it1 = 0; it1 < t1.n; it1++) { Val c_33 = t1.a[it1];
{ _ = J.SetK(J.Get(self, N.actions, ref S[17]), J.Get(c_33, N.name, ref S[14]), J.M(J.Get(self, N.mixer, ref S[15]), N.clipAction, ref S[16], c_33));
} } }
_ = J.Set(self, N.cur, ref S[18], Val.Null);
_ = J.M(self, N.play, ref S[19], "Idle", 0d);
Val sail_31 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.25d, 0.09d, 6d, 20d, Math.PI), (Val)new Three.MeshBasicMaterial(J.O(L0, 11203327d, true, 0.85d, Three.AdditiveBlending, false)));
_ = J.Set(J.Get(sail_31, N.position, ref S[21]), N.y, ref S[22], 1.75d);
_ = J.M(J.Get(sail_31, N.scale, ref S[23]), N.set, ref S[24], 1d, 0.55d, 1d);
_ = J.Set(sail_31, N.visible, ref S[25], false);
_ = J.M(J.Get(self, N.root, ref S[26]), N.add, ref S[27], sail_31);
_ = J.Set(self, N.sail, ref S[28], sail_31);
Val membrane_32 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.22d, 20d, 0d, Math.PI), (Val)new Three.MeshBasicMaterial(J.O(L1, 8382207d, true, 0.22d, Three.AdditiveBlending, false, Three.DoubleSide)));
_ = J.M(sail_31, N.add, ref S[29], membrane_32);
_ = J.Set(self, N.look, ref S[30], J.New((Val)M_hero.HeroLook_20, self));
_ = J.Set(self, N.pos, ref S[33], J.Get(J.Get(self, N.root, ref S[31]), N.position, ref S[32]));
_ = J.Set(self, N.vel, ref S[34], (Val)new Three.Vector3());
_ = J.Set(self, N.yaw, ref S[35], Math.PI);
_ = J.Set(self, N.grounded, ref S[36], false);
_ = J.Set(self, N.coyote, ref S[37], 0d);
_ = J.Set(self, N.jumpBuf, ref S[38], 0d);
_ = J.Set(self, N.gliding, ref S[39], false);
_ = J.Set(self, N.dodgeT, ref S[40], 0d);
_ = J.Set(self, N.dodgeCd, ref S[41], 0d);
_ = J.Set(self, N.airDodged, ref S[42], false);
_ = J.Set(self, N.airDodges, ref S[43], 0d);
_ = J.Set(self, N.iframes, ref S[44], 0d);
_ = J.Set(self, N.hp, ref S[45], 3d);
_ = J.Set(self, N.maxHp, ref S[46], 3d);
_ = J.Set(self, N.canGlide, ref S[47], false);
_ = J.Set(self, N.lastSafe, ref S[48], (Val)new Three.Vector3());
_ = J.Set(self, N.safeT, ref S[49], 0d);
_ = J.Set(self, N.lockT, ref S[50], 0d);
_ = J.Set(self, N.stepT, ref S[51], 0d);
_ = J.Set(self, N.standingOn, ref S[52], Val.Null);
_ = J.Set(self, N.frozen, ref S[53], false);
_ = J.Set(self, N.gustJumped, ref S[54], false);
_ = J.Set(self, N.lift, ref S[55], 0d);
_ = J.Set(self, N.wading, ref S[56], false);
_ = J.Set(self, N.hurtT, ref S[57], 0d);
_ = J.Set(self, N.landT, ref S[58], 0d);
_ = J.Set(self, N.airT, ref S[59], 0d);
return default(Val);
}
public static Val Player_29_play(Val self, Val name_34, Val p2_1, Val p2_2, Val p2_3) { Val fade_35 = J.Def(p2_1) ? p2_1 : (Val)(0.15d);
Val once_36 = J.Def(p2_2) ? p2_2 : (Val)(false);
Val speed_37 = J.Def(p2_3) ? p2_3 : (Val)(1d);
Val a_38 = J.GetK(J.Get(self, N.actions, ref S[60]), name_34);
if ((!J.T(a_38) || J.Eq(J.Get(self, N.cur, ref S[61]), a_38))) { if (J.T(a_38)) { _ = J.Set(a_38, N.timeScale, ref S[62], speed_37);
}
return default(Val);
}
_ = J.M(a_38, N.reset, ref S[63]);
_ = J.Set(a_38, N.timeScale, ref S[64], speed_37);
_ = J.M(a_38, N.setLoop, ref S[65], (J.T(once_36) ? Three.LoopOnce : Three.LoopRepeat), double.PositiveInfinity);
_ = J.Set(a_38, N.clampWhenFinished, ref S[66], once_36);
if (J.T(J.Get(self, N.cur, ref S[67]))) { _ = J.M(a_38, N.crossFadeFrom, ref S[68], J.Get(self, N.cur, ref S[69]), fade_35, false);
}
_ = J.M(a_38, N.play, ref S[70]);
_ = J.Set(self, N.cur, ref S[71], a_38);
_ = J.Set(self, N.curName, ref S[72], name_34);
return default(Val);
}
public static Val Player_29_oneShot(Val self, Val name_39, Val time_40, Val p3_2) { Val speed_41 = J.Def(p3_2) ? p3_2 : (Val)(1d);
_ = J.M(self, N.play, ref S[73], name_39, 0.08d, true, speed_41);
_ = J.Set(self, N.lockT, ref S[74], time_40);
return default(Val);
}
public static Val Player_29_facing(Val self) { return J.M(v3_27, N.set, ref S[75], Lib.Sin(J.Gn(self, N.yaw, ref S[76])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[77])));
}
public static Val Player_29_teleport(Val self, Val p_42, Val yaw_43) { _ = J.M(J.Get(self, N.pos, ref S[78]), N.copy, ref S[79], p_42);
_ = J.M(J.Get(self, N.vel, ref S[80]), N.set, ref S[81], 0d, 0d, 0d);
if (!J.Eq(yaw_43, default(Val))) { _ = J.Set(self, N.yaw, ref S[82], yaw_43);
}
_ = J.Set(self, N.grounded, ref S[83], false);
_ = J.M(J.Get(self, N.lastSafe, ref S[84]), N.copy, ref S[85], p_42);
return default(Val);
}
public static Val Player_29_floorAt(Val self, Val x_44, Val z_45, Val y_46, Val G_47) { Val gy_48 = (Val)(Lib.Max(M_world.groundAt_132(J.N(x_44), J.N(z_45), J.N(y_46)), M_world.rampAt_143(J.N(x_44), J.N(z_45), J.N(y_46))));
Val on_49 = Val.Null;
{ Arr t4 = J.It(J.Get(G_47, N.platforms, ref S[86])); for (int it4 = 0; it4 < t4.n; it4++) { Val p_50 = t4.a[it4];
{ if (!J.T(J.Get(p_50, N.solid, ref S[87]))) { continue;
}
double dx_51 = (J.N(x_44) - J.Xn(p_50, ref S[88]));
double dz_52 = (J.N(z_45) - J.Zn(p_50, ref S[89]));
if ((((((dx_51 * dx_51) + (dz_52 * dz_52)) < (J.Gn(p_50, N.r, ref S[92]) * J.Gn(p_50, N.r, ref S[93]))) && J.Le(J.Get(p_50, N.top, ref S[96]), J.Add(J.Add(y_46, (Val)(0.7d)), (Val)((Lib.Max(0d, J.N((J.T(out Val t6, J.Get(p_50, N.vy, ref S[97])) ? t6 : (Val)(0d)))) * 0.05d))))) && J.Gt(J.Get(p_50, N.top, ref S[99]), gy_48))) { _ = (gy_48 = J.Get(p_50, N.top, ref S[100]));
_ = (on_49 = p_50);
}
} } }
return J.O(L2, gy_48, on_49);
}
public static Val Player_29_ridePose(Val self, Val dt_53, Val G_54, Val p7_2, Val p7_3) { Val roll_55 = J.Def(p7_2) ? p7_2 : (Val)(0d);
Val pitch_56 = J.Def(p7_3) ? p7_3 : (Val)(0d);
_ = J.Set(self, N.iframes, ref S[102], (J.Gn(self, N.iframes, ref S[101]) - J.N(dt_53)));
_ = J.Set(self, N.lockT, ref S[104], (J.Gn(self, N.lockT, ref S[103]) - J.N(dt_53)));
_ = J.Set(self, N.hurtT, ref S[106], (J.Gn(self, N.hurtT, ref S[105]) - J.N(dt_53)));
_ = J.Set(self, N.gliding, ref S[107], false);
_ = J.Set(J.Get(self, N.sail, ref S[109]), N.visible, ref S[110], false);
_ = J.Set(J.Get(J.Get(self, N.root, ref S[114]), N.rotation, ref S[115]), N.y, ref S[116], J.Get(self, N.yaw, ref S[113]));
_ = J.Set(J.Get(J.Get(self, N.model, ref S[119]), N.rotation, ref S[120]), N.x, ref S[121], ((-J.N(pitch_56)) * 0.8d));
_ = J.Set(J.Get(J.Get(self, N.model, ref S[124]), N.rotation, ref S[125]), N.z, ref S[126], (-J.N(roll_55)));
_ = J.Set(J.Get(J.Get(self, N.model, ref S[129]), N.position, ref S[130]), N.y, ref S[131], (-0.5d));
_ = J.M(J.Get(J.Get(self, N.model, ref S[132]), N.scale, ref S[133]), N.setScalar, ref S[134], M_hero.HERO_SCALE_9);
if ((J.Gn(self, N.lockT, ref S[136]) <= 0d)) { _ = J.M(self, N.play, ref S[137], "Sit_Chair_Idle", 0.2d);
}
_ = J.Set(J.Get(self, N.model, ref S[144]), N.visible, ref S[145], !(((J.Gn(self, N.iframes, ref S[140]) > 0d) && (J.Gn(self, N.hurtT, ref S[142]) > 0d)) && ((Math.Floor((J.N(J.Get(G_54, N.time, ref S[143])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[146]), N.update, ref S[147], dt_53);
if (J.NN(out Val t13, J.Get(self, N.look, ref S[148]))) { _ = J.M(t13, N.update, ref S[149], dt_53, G_54); }
return default(Val);
}
public static Val Player_29_hangPose(Val self, Val dt_57, Val G_58, Val p8_2, Val p8_3) { Val pitch_59 = J.Def(p8_2) ? p8_2 : (Val)(0d);
Val roll_60 = J.Def(p8_3) ? p8_3 : (Val)(0d);
_ = J.Set(self, N.iframes, ref S[151], (J.Gn(self, N.iframes, ref S[150]) - J.N(dt_57)));
_ = J.Set(self, N.lockT, ref S[153], (J.Gn(self, N.lockT, ref S[152]) - J.N(dt_57)));
_ = J.Set(self, N.hurtT, ref S[155], (J.Gn(self, N.hurtT, ref S[154]) - J.N(dt_57)));
_ = J.Set(self, N.dodgeCd, ref S[157], (J.Gn(self, N.dodgeCd, ref S[156]) - J.N(dt_57)));
_ = J.Set(self, N.gliding, ref S[158], false);
_ = J.Set(J.Get(self, N.sail, ref S[160]), N.visible, ref S[161], false);
_ = J.Set(self, N.grounded, ref S[162], false);
_ = J.Set(self, N.standingOn, ref S[163], Val.Null);
_ = J.Set(J.Get(J.Get(self, N.root, ref S[167]), N.rotation, ref S[168]), N.y, ref S[169], J.Get(self, N.yaw, ref S[166]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[170]), N.rotation, ref S[171]), N.set, ref S[172], pitch_59, 0d, roll_60);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[175]), N.position, ref S[176]), N.y, ref S[177], 0d);
_ = J.M(J.Get(J.Get(self, N.model, ref S[178]), N.scale, ref S[179]), N.setScalar, ref S[180], M_hero.HERO_SCALE_9);
if ((J.Gn(self, N.lockT, ref S[182]) <= 0d)) { _ = J.M(self, N.play, ref S[183], "Jump_Idle", 0.15d);
}
_ = J.Set(J.Get(self, N.model, ref S[190]), N.visible, ref S[191], !(((J.Gn(self, N.iframes, ref S[186]) > 0d) && (J.Gn(self, N.hurtT, ref S[188]) > 0d)) && ((Math.Floor((J.N(J.Get(G_58, N.time, ref S[189])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[192]), N.update, ref S[193], dt_57);
if (J.NN(out Val t18, J.Get(self, N.look, ref S[194]))) { _ = J.M(t18, N.update, ref S[195], dt_57, G_58); }
return default(Val);
}
public static Val Player_29_touchWall(Val self, Val nx_61, Val nz_62, Val r_63) { if (((!J.T(J.Get(self, N.grounded, ref S[196])) && (J.N(r_63) > 0.35d)) && (J.Yn(J.Get(self, N.vel, ref S[199]), ref S[200]) < 6d))) { _ = J.Set(self, N.wallN, ref S[201], J.O(L3, nx_61, nz_62));
_ = J.Set(self, N.wallT, ref S[202], 0.2d);
_ = J.Set(self, N.longJ, ref S[203], false);
}
return default(Val);
}
public static Val Player_29_poundLand(Val self, Val G_64, Val gy_65) { Val p_66 = J.Get(self, N.pos, ref S[204]);
double R_67 = (POUND_R_19 * (J.T((J.NN(out Val t19, J.Get(G_64, N.charms, ref S[205])) ? J.M(t19, N.on, ref S[206], "anvil") : default(Val))) ? 2d : 1d));
_ = J.Set(self, N.pound, ref S[207], 0d);
_ = J.Set(self, N.landT, ref S[208], 0.25d);
_ = J.Set(self, N.dodgeCd, ref S[209], 0.3d);
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_input.rumble_8(0.8d, 0.5d, 140d);
_ = J.M(G_64, N.shake, ref S[210], 0.4d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[211], J.X(p_66, ref S[212]), J.Add(gy_65, (Val)(0.1d)), J.Z(p_66, ref S[213])), J.O(L4, 26d, 15985360d, 7d, 0.5d, 0.45d, true));
if (J.T(J.Get(G_64, N.kilnMitts, ref S[214]))) { _ = J.M(J.Get(G_64, N.spells, ref S[215]), N.fireAt, ref S[216], J.M(v3_27, N.set, ref S[217], J.X(p_66, ref S[218]), J.Add(gy_65, (Val)(0.6d)), J.Z(p_66, ref S[219])), 2.6d, 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[220], J.X(p_66, ref S[221]), J.Add(gy_65, (Val)(0.2d)), J.Z(p_66, ref S[222])), J.O(L4, 30d, 16742954d, 6d, 0.6d, 0.6d, true));
}
if (J.T((J.NN(out Val t20, J.Get(G_64, N.charms, ref S[223])) ? J.M(t20, N.on, ref S[224], "lodec") : default(Val)))) { { Arr t21 = J.It(J.Get(G_64, N.gloomlings, ref S[225])); for (int it21 = 0; it21 < t21.n; it21++) { Val g_68 = t21.a[it21];
{ if (J.T(J.Get(g_68, N.dead, ref S[226]))) { continue;
}
double dx_69 = (J.Xn(p_66, ref S[227]) - J.Xn(J.Get(g_68, N.pos, ref S[228]), ref S[229]));
double dz_70 = (J.Zn(p_66, ref S[230]) - J.Zn(J.Get(g_68, N.pos, ref S[231]), ref S[232]));
double d_71 = Lib.Hypot(dx_69, dz_70);
if ((((d_71 < 10d) && (d_71 > (R_67 * 0.6d))) && (Math.Abs((J.Yn(J.Get(g_68, N.pos, ref S[235]), ref S[236]) - J.N(gy_65))) < 3d))) { double k_72 = ((d_71 - (R_67 * 0.5d)) / d_71);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[237], J.X(J.Get(g_68, N.pos, ref S[238]), ref S[239]), (J.Yn(J.Get(g_68, N.pos, ref S[240]), ref S[241]) + 0.8d), J.Z(J.Get(g_68, N.pos, ref S[242]), ref S[243])), J.O(L5, 8d, 10143999d, 3d, 0.4d, 0.35d));
_ = J.Set(J.Tmp(out Val t22, J.Get(g_68, N.pos, ref S[244])), N.x, ref S[246], (J.Xn(t22, ref S[245]) + (dx_69 * k_72)));
_ = J.Set(J.Tmp(out Val t23, J.Get(g_68, N.pos, ref S[247])), N.z, ref S[249], (J.Zn(t23, ref S[248]) + (dz_70 * k_72)));
}
} } }
}
{ Arr t24 = J.It(J.Get(G_64, N.gloomlings, ref S[250])); for (int it24 = 0; it24 < t24.n; it24++) { Val g_73 = t24.a[it24];
{ if (((!J.T(J.Get(g_73, N.dead, ref S[251])) && (Lib.Hypot((J.Xn(J.Get(g_73, N.pos, ref S[258]), ref S[259]) - J.Xn(p_66, ref S[260])), (J.Zn(J.Get(g_73, N.pos, ref S[261]), ref S[262]) - J.Zn(p_66, ref S[263]))) < R_67)) && (Math.Abs((J.Yn(J.Get(g_73, N.pos, ref S[266]), ref S[267]) - J.N(gy_65))) < 2.5d))) { if (J.In((Val)("flipped"), g_73)) { _ = J.Set(g_73, N.thrown, ref S[268], true);
}
_ = J.M(g_73, N.damage, ref S[269], 1d, p_66, G_64, 10d, true);
}
} } }
if (J.T((J.NN(out Val t25, J.Get(G_64, N.charms, ref S[270])) ? J.M(t25, N.on, ref S[271], "floe") : default(Val)))) { { Arr t26 = J.It(J.Get(G_64, N.gloomlings, ref S[272])); for (int it26 = 0; it26 < t26.n; it26++) { Val g_74 = t26.a[it26];
{ if ((J.T(J.Get(g_74, N.dead, ref S[273])) || J.T(J.Get(g_74, N.boss, ref S[274])))) { continue;
}
if (((Lib.Hypot((J.Xn(p_66, ref S[281]) - J.Xn(J.Get(g_74, N.pos, ref S[282]), ref S[283])), (J.Zn(p_66, ref S[284]) - J.Zn(J.Get(g_74, N.pos, ref S[285]), ref S[286]))) < (R_67 * 1.8d)) && (Math.Abs((J.Yn(J.Get(g_74, N.pos, ref S[289]), ref S[290]) - J.N(gy_65))) < 3d))) { _ = J.M(g_74, N.freeze, ref S[291], G_64);
}
} } }
}
{ Arr t27 = J.It((Val)J.A0().Add(J.Get(G_64, N.quests, ref S[292])).Add(J.Get(G_64, N.home, ref S[293])).Add(J.Get(G_64, N.missions, ref S[294])).AddAll((J.T(out Val t28, J.Get(G_64, N.extras, ref S[295])) ? t28 : J.A()))); for (int it27 = 0; it27 < t27.n; it27++) { Val m_75 = t27.a[it27];
{ if (J.NN(out Val t29, m_75) && J.NN(out Val t30, J.Get(t29, N.pound, ref S[296]))) { _ = J.CS(t30, t29, p_66, R_67); }
} } }
return default(Val);
}
public static Val Player_29_update(Val self, Val dt_76, Val input_77, Val camYaw_78, Val G_79) { Val p_80 = J.Get(self, N.pos, ref S[297]);
Val v_81 = J.Get(self, N.vel, ref S[298]);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[301]), N.position, ref S[302]), N.y, ref S[303], 0d);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[306]), N.rotation, ref S[307]), N.z, ref S[308], 0d);
_ = J.Set(self, N.iframes, ref S[310], (J.Gn(self, N.iframes, ref S[309]) - J.N(dt_76)));
_ = J.Set(self, N.dodgeCd, ref S[312], (J.Gn(self, N.dodgeCd, ref S[311]) - J.N(dt_76)));
_ = J.Set(self, N.lockT, ref S[314], (J.Gn(self, N.lockT, ref S[313]) - J.N(dt_76)));
_ = J.Set(self, N.hurtT, ref S[316], (J.Gn(self, N.hurtT, ref S[315]) - J.N(dt_76)));
_ = J.Set(self, N.landT, ref S[318], (J.Gn(self, N.landT, ref S[317]) - J.N(dt_76)));
_ = J.Set(self, N.hopWin, ref S[320], ((J.T(out double t33, J.Gn(self, N.hopWin, ref S[319])) ? t33 : 0d) - J.N(dt_76)));
double mx_82 = J.Gn(input_77, N.moveX, ref S[321]);
double my_83 = J.Gn(input_77, N.moveY, ref S[322]);
if (J.T(J.Get(self, N.frozen, ref S[323]))) { _ = (mx_82 = (my_83 = 0d));
}
double mag_84 = Lib.Min(1d, Lib.Hypot(mx_82, my_83));
double fx_85 = (-Lib.Sin(J.N(camYaw_78)));
double fz_86 = (-Lib.Cos(J.N(camYaw_78)));
double rx_87 = Lib.Cos(J.N(camYaw_78));
double rz_88 = (-Lib.Sin(J.N(camYaw_78)));
double wx_89 = ((fx_85 * (-my_83)) + (rx_87 * mx_82));
double wz_90 = ((fz_86 * (-my_83)) + (rz_88 * mx_82));
double wl_91 = Lib.Hypot(wx_89, wz_90);
if ((wl_91 > 0.001d)) { _ = (wx_89 = (wx_89 / wl_91));
_ = (wz_90 = (wz_90 / wl_91));
}
if ((J.T(J.Get(self, N.standingOn, ref S[324])) && J.T(J.Get(J.Get(self, N.standingOn, ref S[325]), N.solid, ref S[326])))) { _ = J.Set(p_80, N.x, ref S[330], (J.Xn(p_80, ref S[327]) + ((J.T(out double t34, J.Gn(J.Get(self, N.standingOn, ref S[328]), N.vx, ref S[329])) ? t34 : 0d) * J.N(dt_76))));
_ = J.Set(p_80, N.z, ref S[334], (J.Zn(p_80, ref S[331]) + ((J.T(out double t35, J.Gn(J.Get(self, N.standingOn, ref S[332]), N.vz, ref S[333])) ? t35 : 0d) * J.N(dt_76))));
}
if ((((((!J.T(J.Get(self, N.frozen, ref S[335])) && J.T(J.Get(J.Get(input_77, N.pressed, ref S[336]), N.dodge, ref S[337]))) && !J.T(J.Get(self, N.grounded, ref S[338]))) && (wl_91 < 0.001d)) && !J.T(J.Get(self, N.pound, ref S[339]))) && (J.N(J.Get(self, N.airT, ref S[341])) > 0.1d))) { _ = J.Set(self, N.pound, ref S[342], 1d);
_ = J.Set(self, N.poundT, ref S[343], 0.16d);
_ = J.Set(self, N.longJ, ref S[344], false);
_ = J.M(v_81, N.set, ref S[345], 0d, 0d, 0d);
_ = J.M(self, N.oneShot, ref S[346], "Jump_Idle", 0.2d, 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = J.Set(J.Get(input_77, N.pressed, ref S[348]), N.dodge, ref S[349], false);
}
if (J.T(J.Get(self, N.pound, ref S[350]))) { _ = J.Set(self, N.poundT, ref S[352], (J.Gn(self, N.poundT, ref S[351]) - J.N(dt_76)));
_ = J.Set(v_81, N.x, ref S[354], J.Set(v_81, N.z, ref S[353], 0d));
_ = J.Set(v_81, N.y, ref S[357], ((J.Gn(self, N.poundT, ref S[356]) > 0d) ? 0d : (-POUND_V_18)));
}
if ((((!J.T(J.Get(self, N.frozen, ref S[358])) && J.T(J.Get(J.Get(input_77, N.pressed, ref S[359]), N.dodge, ref S[360]))) && (J.Gn(self, N.dodgeCd, ref S[362]) <= 0d)) && (J.T(J.Get(self, N.grounded, ref S[363])) || ((J.T(out double t38, J.Gn(self, N.airDodges, ref S[366])) ? t38 : 0d) < (J.T(J.Get(G_79, N.sash, ref S[367])) ? 2d : 1d))))) { double dx_101 = ((wl_91 > 0.001d) ? wx_89 : Lib.Sin(J.Gn(self, N.yaw, ref S[368])));
double dzz_102 = ((wl_91 > 0.001d) ? wz_90 : Lib.Cos(J.Gn(self, N.yaw, ref S[369])));
_ = J.Set(v_81, N.x, ref S[371], ((dx_101 * DODGE_V_26) * (J.T(out double t39, J.Gn(G_79, N.dodgeMul, ref S[370])) ? t39 : 1d)));
_ = J.Set(v_81, N.z, ref S[373], ((dzz_102 * DODGE_V_26) * (J.T(out double t40, J.Gn(G_79, N.dodgeMul, ref S[372])) ? t40 : 1d)));
if (!J.T(J.Get(self, N.grounded, ref S[374]))) { _ = J.Set(v_81, N.y, ref S[376], Lib.Max(J.Yn(v_81, ref S[375]), 3.5d));
_ = J.Set(self, N.airDodged, ref S[377], true);
_ = J.Set(self, N.airDodges, ref S[379], ((J.T(out double t41, J.Gn(self, N.airDodges, ref S[378])) ? t41 : 0d) + 1d));
}
if (J.T((J.NN(out Val t42, J.Get(G_79, N.charms, ref S[380])) ? J.M(t42, N.on, ref S[381], "daub") : default(Val)))) { _ = J.M(J.Get(G_79, N.charms, ref S[382]), N.decoy, ref S[383], p_80);
}
_ = J.Set(self, N.yaw, ref S[384], Lib.Atan2(dx_101, dzz_102));
_ = J.Set(self, N.dodgeT, ref S[385], 0.3d);
_ = J.Set(self, N.dodgeCd, ref S[388], ((!J.T(J.Get(self, N.grounded, ref S[386])) && J.T(J.Get(G_79, N.sash, ref S[387]))) ? 0.32d : 0.65d));
_ = J.Set(self, N.iframes, ref S[390], Lib.Max(J.Gn(self, N.iframes, ref S[389]), 0.38d));
_ = J.M(self, N.oneShot, ref S[391], "Dodge_Forward", 0.34d, 1.5d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(J.M(J.M(p_80, N.clone, ref S[392]), N.setY, ref S[393], (J.Yn(p_80, ref S[394]) + 0.6d)), J.O(L5, 10d, 13625599d, 3d, 0.4d, 0.35d));
_ = J.Set(self, N.bowled, ref S[395], Lib.New_Set());
}
if ((((J.Gn(self, N.dodgeT, ref S[397]) > 0d) && J.T((J.NN(out Val t43, J.Get(G_79, N.charms, ref S[398])) ? J.M(t43, N.on, ref S[399], "wild") : default(Val)))) && (J.Set(self, N.trailT, ref S[403], ((J.T(out double t45, J.Gn(self, N.trailT, ref S[402])) ? t45 : 0d) - J.N(dt_76))) <= 0d))) { _ = J.Set(self, N.trailT, ref S[404], 0.07d);
_ = J.M(v3t_28, N.set, ref S[405], J.X(p_80, ref S[406]), (J.Yn(p_80, ref S[407]) + 0.5d), J.Z(p_80, ref S[408]));
_ = J.M(J.Get(G_79, N.spells, ref S[409]), N.fireAt, ref S[410], v3t_28, 0.9d, 1d);
_ = M_fx.spawn_19(v3t_28, J.O(L6, 0d, 3d, 0d), J.O(L7, 16742954d, 0.6d, 0.6d));
}
if (((J.Gn(self, N.dodgeT, ref S[412]) > 0d) && J.T((J.NN(out Val t46, J.Get(G_79, N.charms, ref S[413])) ? J.M(t46, N.on, ref S[414], "tumble") : default(Val))))) { { Arr t47 = J.It(J.Get(G_79, N.gloomlings, ref S[415])); for (int it47 = 0; it47 < t47.n; it47++) { Val g_103 = t47.a[it47];
{ if ((((!J.T(J.Get(g_103, N.dead, ref S[416])) && !J.T((J.NN(out Val t48, J.Get(self, N.bowled, ref S[417])) ? J.M(t48, N.has, ref S[418], g_103) : default(Val)))) && (Lib.Hypot((J.Xn(J.Get(g_103, N.pos, ref S[425]), ref S[426]) - J.Xn(p_80, ref S[427])), (J.Zn(J.Get(g_103, N.pos, ref S[428]), ref S[429]) - J.Zn(p_80, ref S[430]))) < 1.9d)) && (Math.Abs((J.Yn(J.Get(g_103, N.pos, ref S[434]), ref S[435]) - J.Yn(p_80, ref S[436]))) < 1.8d))) { if (J.NN(out Val t49, J.Get(self, N.bowled, ref S[437]))) { _ = J.M(t49, N.add, ref S[438], g_103); }
_ = J.M(g_103, N.damage, ref S[439], 1d, p_80, G_79, 9d, true);
}
} } }
}
_ = J.Set(self, N.dodgeT, ref S[441], (J.Gn(self, N.dodgeT, ref S[440]) - J.N(dt_76)));
if (((!J.T(J.Get(self, N.frozen, ref S[442])) && J.T((J.NN(out Val t50, J.Get(input_77, N.pressed, ref S[443])) ? J.Get(t50, N.run, ref S[444]) : default(Val)))) && (mag_84 > 0.2d))) { _ = J.Set(self, N.sprint, ref S[446], !J.T(J.Get(self, N.sprint, ref S[445])));
if (J.T(J.Get(self, N.sprint, ref S[447]))) { _ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[448], J.X(p_80, ref S[449]), (J.Yn(p_80, ref S[450]) + 0.2d), J.Z(p_80, ref S[451])), J.O(L4, 10d, 15985360d, 3d, 0.35d, 0.35d, true));
}
}
if ((mag_84 < 0.2d)) { _ = J.Set(self, N.stillT, ref S[453], J.Add((J.T(out Val t51, J.Get(self, N.stillT, ref S[452])) ? t51 : (Val)(0d)), dt_76));
} else { _ = J.Set(self, N.stillT, ref S[454], 0d);
}
if (((J.N(J.Get(self, N.stillT, ref S[456])) > 0.25d) || J.T(J.Get(self, N.frozen, ref S[457])))) { _ = J.Set(self, N.sprint, ref S[458], false);
}
_ = J.Set(self, N.sprintT, ref S[461], (J.T(J.Get(self, N.sprint, ref S[459])) ? J.Add((J.T(out Val t52, J.Get(self, N.sprintT, ref S[460])) ? t52 : (Val)(0d)), dt_76) : (Val)(0d)));
if ((J.Gn(self, N.flingV, ref S[463]) > 0d)) { _ = J.Set(self, N.flingV, ref S[466], (J.T(J.Get(self, N.grounded, ref S[464])) ? 0d : Lib.Max(0d, (J.Gn(self, N.flingV, ref S[465]) - (J.N(dt_76) * 0.6d)))));
}
double maxSp0_92 = (J.T(J.Get(self, N.longJ, ref S[467])) ? (LONG_V_14 * (J.T(out double t53, J.Gn(G_79, N.longMul, ref S[468])) ? t53 : 1d)) : (((J.T(J.Get(self, N.gliding, ref S[469])) ? (GLIDE_SPEED_21 * (J.T(out double t54, J.Gn(G_79, N.glideSpeedMul, ref S[470])) ? t54 : 1d)) : ((RUN_20 * (J.T(out double t55, J.Gn(G_79, N.runMul, ref S[471])) ? t55 : 1d)) * ((J.T(J.Get(self, N.sprint, ref S[472])) && J.T(J.Get(self, N.grounded, ref S[473]))) ? ((SPRINT_13 * (J.T(out double t56, J.Gn(G_79, N.sprintMul, ref S[474])) ? t56 : 1d)) * (1d + (J.T(J.Get(G_79, N.blades, ref S[475])) ? (Lib.Min(1d, (Lib.Max(0d, (J.N((J.T(out Val t57, J.Get(self, N.sprintT, ref S[476])) ? t57 : (Val)(0d))) - 1d)) / 1.5d)) * 0.25d) : 0d))) : (J.T(J.Get(self, N.sprint, ref S[477])) ? 1.2d : 1d)))) * (J.T(J.Get(self, N.wading, ref S[478])) ? 0.6d : 1d)) * (J.T(out double t58, J.Gn(G_79, N.sandMul, ref S[479])) ? t58 : 1d)));
double maxSp_93 = (((J.Gn(self, N.flingV, ref S[481]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[482]))) ? Lib.Max(maxSp0_92, J.Gn(self, N.flingV, ref S[483])) : maxSp0_92);
if (((J.Gn(self, N.cannonT, ref S[485]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[486])))) { _ = J.Set(self, N.cannonT, ref S[488], (J.Gn(self, N.cannonT, ref S[487]) - J.N(dt_76)));
}
if ((((J.Gn(self, N.dodgeT, ref S[490]) <= 0d) && !J.T(J.Get(self, N.pound, ref S[491]))) && !((J.Gn(self, N.cannonT, ref S[493]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[494]))))) { double acc_104 = (J.T(J.Get(self, N.grounded, ref S[495])) ? (70d * (J.NN(out Val t59, J.Get(G_79, N.slipK, ref S[496])) ? J.N(t59) : 1d)) : (J.T(J.Get(self, N.longJ, ref S[497])) ? 7d : ((J.Gn(self, N.flingV, ref S[499]) > 0d) ? 10d : (J.T(J.Get(self, N.gliding, ref S[500])) ? 30d : 26d))));
double tx_105 = ((wx_89 * mag_84) * maxSp_93);
double tz_106 = ((wz_90 * mag_84) * maxSp_93);
double ddx_107 = (tx_105 - J.Xn(v_81, ref S[501]));
double ddz_108 = (tz_106 - J.Zn(v_81, ref S[502]));
double dl_109 = Lib.Hypot(ddx_107, ddz_108);
double stepA_110 = ((((mag_84 > 0.01d) || J.T(J.Get(self, N.grounded, ref S[503]))) ? acc_104 : ((J.Gn(self, N.flingV, ref S[505]) > 0d) ? 1.5d : 6d)) * J.N(dt_76));
if ((dl_109 <= stepA_110)) { _ = J.Set(v_81, N.x, ref S[506], tx_105);
_ = J.Set(v_81, N.z, ref S[507], tz_106);
} else { _ = J.Set(v_81, N.x, ref S[509], (J.Xn(v_81, ref S[508]) + ((ddx_107 / dl_109) * stepA_110)));
_ = J.Set(v_81, N.z, ref S[511], (J.Zn(v_81, ref S[510]) + ((ddz_108 / dl_109) * stepA_110)));
}
if ((mag_84 > 0.05d)) { double d_111 = (Lib.Atan2(wx_89, wz_90) - J.Gn(self, N.yaw, ref S[512]));
_ = (d_111 = Lib.Atan2(Lib.Sin(d_111), Lib.Cos(d_111)));
_ = J.Set(self, N.yaw, ref S[515], (J.Gn(self, N.yaw, ref S[513]) + (d_111 * Lib.Min(1d, (J.N(dt_76) * (J.T(J.Get(self, N.grounded, ref S[514])) ? 16d : 9d))))));
}
}
if ((!J.T(J.Get(self, N.frozen, ref S[516])) && J.T(J.Get(J.Get(input_77, N.pressed, ref S[517]), N.jump, ref S[518])))) { _ = J.Set(self, N.jumpBuf, ref S[519], 0.13d);
}
_ = J.Set(self, N.jumpBuf, ref S[521], (J.Gn(self, N.jumpBuf, ref S[520]) - J.N(dt_76)));
_ = J.Set(self, N.coyote, ref S[523], (J.Gn(self, N.coyote, ref S[522]) - J.N(dt_76)));
_ = J.Set(self, N.wallT, ref S[525], (J.Gn(self, N.wallT, ref S[524]) - J.N(dt_76)));
if (((((J.Gn(self, N.jumpBuf, ref S[527]) > 0d) && (J.Gn(self, N.coyote, ref S[529]) > 0d)) && (J.Gn(self, N.dodgeT, ref S[531]) > 0d)) && J.T(J.Get(self, N.grounded, ref S[532])))) { double dx_112 = Lib.Sin(J.Gn(self, N.yaw, ref S[533]));
double dz_113 = Lib.Cos(J.Gn(self, N.yaw, ref S[534]));
_ = J.Set(v_81, N.x, ref S[536], ((dx_112 * LONG_V_14) * (J.T(out double t60, J.Gn(G_79, N.longMul, ref S[535])) ? t60 : 1d)));
_ = J.Set(v_81, N.z, ref S[538], ((dz_113 * LONG_V_14) * (J.T(out double t61, J.Gn(G_79, N.longMul, ref S[537])) ? t61 : 1d)));
_ = J.Set(v_81, N.y, ref S[539], LONG_UP_15);
_ = J.Set(self, N.dodgeT, ref S[540], 0d);
_ = J.Set(self, N.longJ, ref S[541], true);
_ = J.Set(self, N.launched, ref S[542], true);
_ = J.Set(self, N.jumpBuf, ref S[543], 0d);
_ = J.Set(self, N.coyote, ref S[544], 0d);
_ = J.Set(self, N.grounded, ref S[545], false);
_ = J.Set(self, N.standingOn, ref S[546], Val.Null);
_ = J.M(self, N.play, ref S[547], "Jump_Idle", 0.05d, true, 1d);
_ = J.Set(self, N.lockT, ref S[548], 0.3d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(p_80, J.O(L4, 14d, 16774096d, 3.5d, 0.4d, 0.34d, true));
} else if (((((((J.Gn(self, N.jumpBuf, ref S[550]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[551]))) && (J.Gn(self, N.wallT, ref S[553]) > 0d)) && (J.Gn(self, N.coyote, ref S[555]) <= 0d)) && !J.T(J.Get(self, N.frozen, ref S[556]))) && !J.T(J.Get(self, N.pound, ref S[557])))) { Val n_114 = J.Get(self, N.wallN, ref S[558]);
_ = J.Set(v_81, N.x, ref S[560], (J.Xn(n_114, ref S[559]) * KICK_OUT_17));
_ = J.Set(v_81, N.z, ref S[562], (J.Zn(n_114, ref S[561]) * KICK_OUT_17));
_ = J.Set(v_81, N.y, ref S[564], (KICK_UP_16 * (J.T(out double t62, J.Gn(G_79, N.kickMul, ref S[563])) ? t62 : 1d)));
_ = J.Set(self, N.yaw, ref S[567], Lib.Atan2(J.Xn(n_114, ref S[565]), J.Zn(n_114, ref S[566])));
_ = J.Set(self, N.wallT, ref S[568], 0d);
_ = J.Set(self, N.jumpBuf, ref S[569], 0d);
_ = J.Set(self, N.longJ, ref S[570], false);
_ = J.Set(self, N.airDodged, ref S[571], false);
_ = J.Set(self, N.airDodges, ref S[572], 0d);
_ = J.Set(self, N.launched, ref S[573], true);
_ = J.Set(self, N.kickT, ref S[574], 0.28d);
_ = J.Set(self, N.clingT, ref S[575], 0d);
_ = J.M(self, N.play, ref S[576], "Jump_Start", 0.05d, true, 1.8d);
_ = J.Set(self, N.lockT, ref S[577], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_input.rumble_8(0.2d, 0.2d, 60d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[578], (J.Xn(p_80, ref S[579]) - (J.Xn(n_114, ref S[580]) * 0.4d)), (J.Yn(p_80, ref S[581]) + 1d), (J.Zn(p_80, ref S[582]) - (J.Zn(n_114, ref S[583]) * 0.4d))), J.O(L5, 10d, 15985360d, 3d, 0.35d, 0.3d));
} else if (((J.Gn(self, N.jumpBuf, ref S[585]) > 0d) && (J.Gn(self, N.coyote, ref S[587]) > 0d))) { double ch_115 = J.Set(self, N.chainN, ref S[592], ((J.T(J.Get(G_79, N.slippers, ref S[588])) && (J.Gn(self, N.hopWin, ref S[590]) > 0d)) ? Lib.Min(2d, ((J.T(out double t63, J.Gn(self, N.chainN, ref S[591])) ? t63 : 0d) + 1d)) : 0d));
_ = J.Set(self, N.jumped, ref S[593], true);
_ = J.Set(v_81, N.y, ref S[596], ((JUMP_V_22 * (J.T((J.NN(out Val t64, J.Get(G_79, N.charms, ref S[594])) ? J.M(t64, N.on, ref S[595], "crown") : default(Val))) ? 1.12d : 1d)) * (1d + (ch_115 * 0.18d))));
_ = J.Set(self, N.jumpBuf, ref S[597], 0d);
_ = J.Set(self, N.coyote, ref S[598], 0d);
_ = J.Set(self, N.grounded, ref S[599], false);
_ = J.Set(self, N.standingOn, ref S[600], Val.Null);
if (J.T(ch_115)) { _ = M_fx.burst_22(J.M(v3_27, N.set, ref S[601], J.X(p_80, ref S[602]), (J.Yn(p_80, ref S[603]) + 0.2d), J.Z(p_80, ref S[604])), J.O(L4, (10d + (ch_115 * 8d)), 16765040d, (3d + ch_115), 0.45d, 0.34d, true));
_ = M_audio.sfx_20((Val)("chime"), 1d);
}
_ = J.M(self, N.play, ref S[605], "Jump_Start", 0.05d, true, 1.6d);
_ = J.Set(self, N.lockT, ref S[606], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_fx.burst_22(p_80, J.O(L4, 8d, 16774096d, 2.5d, 0.35d, 0.3d, true));
} else if ((((((((J.Gn(self, N.jumpBuf, ref S[608]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[609]))) && !J.T(J.Get(self, N.pound, ref S[610]))) && ((J.NN(out Val t67, J.Get(self, N.airJumps, ref S[614])) ? J.N(t67) : (J.T(J.Get(self, N.canDouble, ref S[615])) ? 1d : 0d)) > (J.T(out double t68, J.Gn(self, N.jumpsUsed, ref S[616])) ? t68 : 0d))) && (J.Gn(self, N.coyote, ref S[618]) <= 0d)) && (J.N(J.Get(self, N.airT, ref S[620])) > 0.08d)) && !J.T(J.Get(self, N.frozen, ref S[621])))) { _ = J.Set(v_81, N.y, ref S[622], 11.8d);
_ = J.Set(self, N.jumpBuf, ref S[623], 0d);
_ = J.Set(self, N.doubled, ref S[624], true);
_ = J.Set(self, N.jumpsUsed, ref S[626], ((J.T(out double t69, J.Gn(self, N.jumpsUsed, ref S[625])) ? t69 : 0d) + 1d));
_ = J.Set(self, N.launched, ref S[627], false);
_ = J.Set(self, N.gliding, ref S[628], false);
_ = J.M(self, N.play, ref S[629], "Jump_Start", 0.05d, true, 1.8d);
_ = J.Set(self, N.lockT, ref S[630], 0.14d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(p_80, J.O(L4, 16d, 16773320d, 4d, 0.45d, 0.35d, true));
}



if (((((!J.T(J.Get(J.Get(input_77, N.held, ref S[631]), N.jump, ref S[632])) && (J.Yn(v_81, ref S[634]) > 0d)) && !J.T(J.Get(self, N.grounded, ref S[635]))) && (J.N(J.Get(self, N.lift, ref S[637])) <= 0d)) && !J.T(J.Get(self, N.launched, ref S[638])))) { _ = J.Set(v_81, N.y, ref S[641], (J.Yn(v_81, ref S[639]) - (J.Yn(v_81, ref S[640]) * Lib.Min(1d, (J.N(dt_76) * 9d)))));
}
Val wasGliding_94 = J.Get(self, N.gliding, ref S[642]);
_ = J.Set(self, N.gliding, ref S[658], (J.T(out Val t70, (J.T(out Val t71, (J.T(out Val t72, (J.T(out Val t73, (J.T(out Val t74, (J.T(out Val t75, (J.T(out Val t76, (J.T(out Val t77, (J.T(out Val t78, (Val)(!J.T(J.Get(self, N.grounded, ref S[643])))) ? J.Get(self, N.canGlide, ref S[644]) : t78)) ? J.Get(J.Get(input_77, N.held, ref S[645]), N.jump, ref S[646]) : t77)) ? (Val)((J.Yn(v_81, ref S[648]) < 1d)) : t76)) ? (Val)((J.Gn(self, N.dodgeT, ref S[650]) <= 0d)) : t75)) ? (Val)(!J.T(J.Get(self, N.frozen, ref S[651]))) : t74)) ? (Val)((J.N(J.Get(self, N.airT, ref S[653])) > 0.12d)) : t73)) ? (Val)(!J.T(J.Get(self, N.pound, ref S[654]))) : t72)) ? (Val)(!J.T(J.Get(self, N.longJ, ref S[655]))) : t71)) ? (Val)(!(J.Gn(self, N.cannonT, ref S[657]) > 0d)) : t70));
if ((J.T(J.Get(self, N.gliding, ref S[659])) && !J.T(wasGliding_94))) { _ = M_audio.sfx_20((Val)("glide"), 1d);
}
if (!J.T(J.Get(self, N.grounded, ref S[660]))) { _ = J.Set(self, N.airT, ref S[662], J.Add(J.Get(self, N.airT, ref S[661]), dt_76));
if ((J.T(J.Get(self, N.gliding, ref S[663])) && (J.Yn(v_81, ref S[666]) <= ((-GLIDE_SINK_25) * (J.T(out double t80, J.Gn(G_79, N.glideMul, ref S[667])) ? t80 : 1d))))) { _ = J.Set(v_81, N.y, ref S[671], (J.Yn(v_81, ref S[668]) + ((((-GLIDE_SINK_25) * (J.T(out double t81, J.Gn(G_79, N.glideMul, ref S[669])) ? t81 : 1d)) - J.Yn(v_81, ref S[670])) * Lib.Min(1d, (J.N(dt_76) * 12d)))));
} else if (!J.T(J.Get(self, N.pound, ref S[672]))) { _ = J.Set(v_81, N.y, ref S[677], (J.Yn(v_81, ref S[673]) - ((((J.Yn(v_81, ref S[675]) > 0d) ? G_UP_23 : G_DOWN_24) * (J.T(out double t82, J.Gn(G_79, N.gravK, ref S[676])) ? t82 : 1d)) * J.N(dt_76))));
}

if ((J.N(J.Get(self, N.lift, ref S[679])) > 0d)) { _ = J.Set(v_81, N.y, ref S[683], (J.Yn(v_81, ref S[680]) + ((J.N(J.Get(self, N.lift, ref S[681])) - J.Yn(v_81, ref S[682])) * Lib.Min(1d, (J.N(dt_76) * 6d)))));
}
if ((J.Yn(v_81, ref S[685]) < (-45d))) { _ = J.Set(v_81, N.y, ref S[686], (-45d));
}
if ((J.Yn(v_81, ref S[688]) < 0d)) { _ = J.Set(self, N.launched, ref S[689], false);
}
}
_ = J.Set(self, N.lift, ref S[690], 0d);
_ = J.Set(p_80, N.x, ref S[693], (J.Xn(p_80, ref S[691]) + (J.Xn(v_81, ref S[692]) * J.N(dt_76))));
_ = J.Set(p_80, N.z, ref S[696], (J.Zn(p_80, ref S[694]) + (J.Zn(v_81, ref S[695]) * J.N(dt_76))));
_ = J.Set(p_80, N.y, ref S[699], (J.Yn(p_80, ref S[697]) + (J.Yn(v_81, ref S[698]) * J.N(dt_76))));
{ Arr t83 = J.It(M_world.colliders_141); for (int it83 = 0; it83 < t83.n; it83++) { Val c_116 = t83.a[it83];
{ if ((((J.Yn(p_80, ref S[702]) > J.N(J.Get(c_116, N.top, ref S[703]))) || J.T(J.Get(c_116, N.camOnly, ref S[704]))) || (J.Yn(p_80, ref S[707]) < J.N((J.NN(out Val t85, J.Get(c_116, N.bottom, ref S[708])) ? t85 : (Val)((-1000000000d))))))) { continue;
}
double dx_117 = (J.Xn(p_80, ref S[709]) - J.Xn(c_116, ref S[710]));
double dz_118 = (J.Zn(p_80, ref S[711]) - J.Zn(c_116, ref S[712]));
double rr_119 = (J.Gn(c_116, N.r, ref S[713]) + 0.45d);
double d2_120 = ((dx_117 * dx_117) + (dz_118 * dz_118));
if (((d2_120 < (rr_119 * rr_119)) && (d2_120 > 0.000001d))) { double d_121 = Math.Sqrt(d2_120);
_ = J.Set(p_80, N.x, ref S[715], (J.Xn(c_116, ref S[714]) + ((dx_117 / d_121) * rr_119)));
_ = J.Set(p_80, N.z, ref S[717], (J.Zn(c_116, ref S[716]) + ((dz_118 / d_121) * rr_119)));
_ = J.M(self, N.touchWall, ref S[718], (dx_117 / d_121), (dz_118 / d_121), J.Get(c_116, N.r, ref S[719]));
}
} } }
{ Arr t86 = J.It(J.Get(G_79, N.platforms, ref S[720])); for (int it86 = 0; it86 < t86.n; it86++) { Val c_122 = t86.a[it86];
{ if (((!J.T(J.Get(c_122, N.solid, ref S[721])) || (J.Yn(p_80, ref S[724]) > (J.N(J.Get(c_122, N.top, ref S[725])) - 0.45d))) || (J.Yn(p_80, ref S[728]) < J.N((J.NN(out Val t88, J.Get(c_122, N.bottom, ref S[729])) ? t88 : (Val)((-1000000000d))))))) { continue;
}
double dx_123 = (J.Xn(p_80, ref S[730]) - J.Xn(c_122, ref S[731]));
double dz_124 = (J.Zn(p_80, ref S[732]) - J.Zn(c_122, ref S[733]));
double rr_125 = (J.Gn(c_122, N.r, ref S[734]) + 0.4d);
double d2_126 = ((dx_123 * dx_123) + (dz_124 * dz_124));
if (((d2_126 < (rr_125 * rr_125)) && (d2_126 > 0.000001d))) { double d_127 = Math.Sqrt(d2_126);
_ = J.Set(p_80, N.x, ref S[736], (J.Xn(c_122, ref S[735]) + ((dx_123 / d_127) * rr_125)));
_ = J.Set(p_80, N.z, ref S[738], (J.Zn(c_122, ref S[737]) + ((dz_124 / d_127) * rr_125)));
_ = J.M(self, N.touchWall, ref S[739], (dx_123 / d_127), (dz_124 / d_127), J.Get(c_122, N.r, ref S[740]));
}
} } }
if (J.T(J.Get(self, N.grounded, ref S[741]))) { _ = J.Set(self, N.clingT, ref S[742], 0d);
} else if ((((((J.T(J.Get(G_79, N.bracers, ref S[743])) && (J.Gn(self, N.wallT, ref S[745]) > 0.15d)) && (J.Yn(v_81, ref S[747]) < (-1.5d))) && (J.N((J.T(out Val t90, J.Get(self, N.clingT, ref S[749])) ? t90 : (Val)(0d))) < 1.4d)) && !J.T(J.Get(self, N.pound, ref S[750]))) && !J.T(J.Get(self, N.gliding, ref S[751])))) { _ = J.Set(v_81, N.y, ref S[752], (-1.5d));
_ = J.Set(self, N.clingT, ref S[754], J.Add((J.T(out Val t91, J.Get(self, N.clingT, ref S[753])) ? t91 : (Val)(0d)), dt_76));
_ = J.Set(self, N.wallT, ref S[755], 0.2d);
if ((Lib.Random() < (J.N(dt_76) * 12d))) { _ = M_fx.spawn_19(p_80, J.O(L6, 0d, 1d, 0d), J.O(L7, 13152400d, 0.4d, 0.25d));
}
}

Val t92 = J.M(self, N.floorAt, ref S[756], J.X(p_80, ref S[757]), J.Z(p_80, ref S[758]), J.Y(p_80, ref S[759]), G_79);
Val gy_95 = J.Get(t92, N.gy, ref S[760]);
Val on_96 = J.Get(t92, N.on, ref S[761]);
Val wasGrounded_97 = J.Get(self, N.grounded, ref S[762]);
if (((((J.Yn(v_81, ref S[764]) <= 0d) && J.T(on_96)) && J.T(J.Get(on_96, N.bounce, ref S[765]))) && (J.Yn(p_80, ref S[767]) <= J.N(J.Add(gy_95, (Val)(0.001d)))))) { _ = J.Set(p_80, N.y, ref S[768], gy_95);
_ = J.Set(v_81, N.y, ref S[770], J.Get(on_96, N.bounce, ref S[769]));
if (J.T(J.Get(on_96, N.fling, ref S[771]))) { _ = J.Set(v_81, N.y, ref S[775], (J.Yn(v_81, ref S[772]) * J.N((J.T(out Val t93, J.Get(J.Get(on_96, N.fling, ref S[773]), N.up, ref S[774])) ? t93 : (Val)(1d)))));
_ = J.Set(v_81, N.x, ref S[778], J.X(J.Get(on_96, N.fling, ref S[776]), ref S[777]));
_ = J.Set(v_81, N.z, ref S[781], J.Z(J.Get(on_96, N.fling, ref S[779]), ref S[780]));
_ = J.Set(self, N.longJ, ref S[782], true);
_ = J.Set(self, N.yaw, ref S[787], Lib.Atan2(J.Xn(J.Get(on_96, N.fling, ref S[783]), ref S[784]), J.Zn(J.Get(on_96, N.fling, ref S[785]), ref S[786])));
}
_ = J.Set(self, N.doubled, ref S[788], false);
_ = J.Set(self, N.jumpsUsed, ref S[789], 0d);
_ = J.Set(self, N.grounded, ref S[790], false);
_ = J.Set(self, N.standingOn, ref S[791], Val.Null);
_ = J.Set(self, N.launched, ref S[792], true);
_ = J.Set(self, N.airDodged, ref S[793], false);
_ = J.Set(self, N.airDodges, ref S[794], 0d);
_ = J.Set(self, N.gustJumped, ref S[795], false);
_ = J.Set(self, N.airT, ref S[796], 0.2d);
_ = J.Set(self, N.coyote, ref S[797], 0d);
_ = J.Set(on_96, N.bounceT, ref S[798], 0.35d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[799], J.X(p_80, ref S[800]), J.Add(gy_95, (Val)(0.1d)), J.Z(p_80, ref S[801])), J.O(L4, 10d, 10217594d, 3d, 0.4d, 0.3d, true));
} else if (((J.Yn(v_81, ref S[803]) <= 0d) && ((J.Yn(p_80, ref S[805]) <= J.N(J.Add(gy_95, (Val)(0.001d)))) || (J.T(wasGrounded_97) && ((J.Yn(p_80, ref S[807]) - J.N(gy_95)) < 0.55d))))) { if (!J.T(wasGrounded_97)) { _ = J.Set(self, N.hopWin, ref S[809], (J.T(J.Get(self, N.jumped, ref S[808])) ? 0.22d : 0d));
_ = J.Set(self, N.jumped, ref S[810], false);
bool hard_128 = (J.Yn(v_81, ref S[812]) < (-16d));
if ((J.N(J.Get(self, N.airT, ref S[814])) > 0.25d)) { _ = M_audio.sfx_20((Val)("land"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[815], J.X(p_80, ref S[816]), J.Add(gy_95, (Val)(0.1d)), J.Z(p_80, ref S[817])), J.O(L4, (hard_128 ? 16d : 8d), 15985360d, (hard_128 ? 4d : 2.4d), 0.4d, 0.34d, true));
if (hard_128) { _ = M_input.rumble_8(0.5d, 0.3d, 90d);
_ = J.M(G_79, N.shake, ref S[818], 0.25d);
}
_ = J.Set(self, N.landT, ref S[819], 0.12d);
}
}
if (J.T(J.Get(self, N.pound, ref S[820]))) { _ = J.M(self, N.poundLand, ref S[821], G_79, gy_95);
_ = J.Set(self, N.spring, ref S[823], !!J.T(J.Get(G_79, N.springcap, ref S[822])));
}
_ = J.Set(self, N.longJ, ref S[824], false);
_ = J.Set(p_80, N.y, ref S[825], gy_95);
_ = J.Set(v_81, N.y, ref S[826], 0d);
_ = J.Set(self, N.grounded, ref S[827], true);
_ = J.Set(self, N.coyote, ref S[828], 0.12d);
_ = J.Set(self, N.steamHop, ref S[829], false);
_ = J.Set(self, N.airDodged, ref S[830], false);
_ = J.Set(self, N.airDodges, ref S[831], 0d);
_ = J.Set(self, N.doubled, ref S[832], false);
_ = J.Set(self, N.jumpsUsed, ref S[833], 0d);
_ = J.Set(self, N.gustJumped, ref S[834], false);
_ = J.Set(self, N.standingOn, ref S[835], on_96);
_ = J.Set(self, N.airT, ref S[836], 0d);
_ = J.Set(self, N.launched, ref S[837], false);
_ = J.Set(self, N.cannonT, ref S[838], 0d);
if ((J.T(on_96) && J.T(J.Get(on_96, N.vy, ref S[839])))) { _ = J.Set(p_80, N.y, ref S[841], J.Get(on_96, N.top, ref S[840]));
}
if (J.T(J.Get(self, N.spring, ref S[842]))) { _ = J.Set(self, N.spring, ref S[843], false);
_ = J.Set(v_81, N.y, ref S[844], 15d);
_ = J.Set(self, N.grounded, ref S[845], false);
_ = J.Set(self, N.standingOn, ref S[846], Val.Null);
_ = J.Set(self, N.launched, ref S[847], true);
_ = M_audio.sfx_20((Val)("pop"), 1d);
}
} else { if (J.T(wasGrounded_97)) { _ = J.Set(self, N.airT, ref S[848], 0d);
}
_ = J.Set(self, N.grounded, ref S[849], false);
_ = J.Set(self, N.standingOn, ref S[850], Val.Null);
}

_ = J.Set(self, N.wading, ref S[855], (J.T(out Val t94, J.Get(self, N.grounded, ref S[851])) ? (Val)(M_world.inWater_133(J.Xn(p_80, ref S[852]), J.Zn(p_80, ref S[853]), J.Yn(p_80, ref S[854]))) : t94));
if ((((J.T(J.Get(self, N.grounded, ref S[856])) && !J.T(J.Get(self, N.standingOn, ref S[857]))) && (J.Set(self, N.safeT, ref S[861], (J.Gn(self, N.safeT, ref S[860]) - J.N(dt_76))) <= 0d)) && (M_world.distToEdge_138(J.Xn(p_80, ref S[864]), J.Zn(p_80, ref S[865])) > 2.2d))) { _ = J.Set(self, N.safeT, ref S[866], 0.4d);
_ = J.M(J.Get(self, N.lastSafe, ref S[867]), N.copy, ref S[868], p_80);
}
_ = J.Set(J.Get(J.Get(self, N.root, ref S[872]), N.rotation, ref S[873]), N.y, ref S[874], J.Get(self, N.yaw, ref S[871]));
double sp_98 = Lib.Hypot(J.Xn(v_81, ref S[875]), J.Zn(v_81, ref S[876]));
double tilt_99 = (J.T(J.Get(self, N.gliding, ref S[877])) ? 0.5d : 0d);
_ = J.Set(J.Tmp(out Val t96, J.Get(J.Get(self, N.model, ref S[878]), N.rotation, ref S[879])), N.x, ref S[884], (J.Xn(t96, ref S[880]) + ((tilt_99 - J.Xn(J.Get(J.Get(self, N.model, ref S[881]), N.rotation, ref S[882]), ref S[883])) * Lib.Min(1d, (J.N(dt_76) * 8d)))));
_ = J.Set(J.Get(self, N.sail, ref S[887]), N.visible, ref S[888], J.Get(self, N.gliding, ref S[886]));
if (J.T(J.Get(self, N.gliding, ref S[889]))) { _ = J.Set(J.Get(J.Get(self, N.sail, ref S[892]), N.rotation, ref S[893]), N.x, ref S[894], (-1.1d));
_ = J.Set(J.Get(J.Get(self, N.sail, ref S[898]), N.scale, ref S[899]), N.x, ref S[900], (1d + (Lib.Sin((J.N(J.Get(G_79, N.time, ref S[897])) * 9d)) * 0.04d)));
if ((Lib.Random() < 0.5d)) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[901], (J.Xn(p_80, ref S[902]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(p_80, ref S[903]) + 1.6d), (J.Zn(p_80, ref S[904]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L6, 0d, 0.5d, 0d), J.O(L7, 10481663d, 0.5d, 0.22d));
}
}
double sq_100 = ((J.Gn(self, N.landT, ref S[906]) > 0d) ? (1d - (J.Gn(self, N.landT, ref S[907]) * 1.6d)) : 1d);
_ = J.M(J.Get(J.Get(self, N.model, ref S[908]), N.scale, ref S[909]), N.set, ref S[910], (M_hero.HERO_SCALE_9 / Math.Sqrt(sq_100)), (M_hero.HERO_SCALE_9 * sq_100), (M_hero.HERO_SCALE_9 / Math.Sqrt(sq_100)));
if ((J.Gn(self, N.lockT, ref S[912]) <= 0d)) { if (J.T(J.Get(self, N.grounded, ref S[913]))) { if ((sp_98 > 0.6d)) { if (((J.T(J.Get(self, N.sprint, ref S[914])) && (sp_98 > RUN_20)) && (Lib.Random() < (J.N(dt_76) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[915], (J.Xn(p_80, ref S[916]) - (Lib.Sin(J.Gn(self, N.yaw, ref S[917])) * 0.5d)), (J.Yn(p_80, ref S[918]) + 0.1d), (J.Zn(p_80, ref S[919]) - (Lib.Cos(J.Gn(self, N.yaw, ref S[920])) * 0.5d))), J.O(L6, 0d, 0.6d, 0d), J.O(L7, ((J.T(J.Get(G_79, N.blades, ref S[921])) && (J.N(J.Get(self, N.sprintT, ref S[923])) > 2.5d)) ? 12575990d : 15260864d), 0.45d, 0.35d));
}
_ = J.M(self, N.play, ref S[924], (J.T(J.Get(self, N.sprint, ref S[925])) ? "Running_B" : "Running_A"), 0.12d, false, (0.75d + ((Lib.Min(sp_98, (RUN_20 * 1.1d)) / RUN_20) * 0.55d)));
if ((J.Set(self, N.stepT, ref S[929], (J.Gn(self, N.stepT, ref S[928]) - (J.N(dt_76) * sp_98))) <= 0d)) { _ = J.Set(self, N.stepT, ref S[930], 2.6d);
_ = M_audio.sfx_20((Val)("step"), 1d);
if (J.T(J.Get(self, N.wading, ref S[931]))) { _ = M_fx.burst_22(p_80, J.O(L8, 5d, 12580095d, 2d, 0.4d, 0.3d, true, 1d));
} else { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[932], J.X(p_80, ref S[933]), (J.Yn(p_80, ref S[934]) + 0.1d), J.Z(p_80, ref S[935])), J.O(L6, 0d, 0.6d, 0d), J.O(L7, 14208952d, 0.35d, 0.3d));
}
}
} else { _ = J.M(self, N.play, ref S[936], "Idle", 0.2d);
}
} else { _ = J.M(self, N.play, ref S[937], "Jump_Idle", 0.15d, false, (J.T(J.Get(self, N.gliding, ref S[938])) ? 0.5d : 1d));
}
}
_ = J.Set(J.Get(self, N.model, ref S[945]), N.visible, ref S[946], !(((J.Gn(self, N.iframes, ref S[941]) > 0d) && (J.Gn(self, N.hurtT, ref S[943]) > 0d)) && ((Math.Floor((J.N(J.Get(G_79, N.time, ref S[944])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[947]), N.update, ref S[948], dt_76);
if (J.NN(out Val t101, J.Get(self, N.look, ref S[949]))) { _ = J.M(t101, N.update, ref S[950], dt_76, G_79); }
return default(Val);
}
public static Val Player_29_hurt(Val self, Val from_129, Val G_130) { if (((J.Gn(self, N.iframes, ref S[952]) > 0d) || J.T(J.Get(self, N.frozen, ref S[953])))) { return (Val)(false);
}
if ((J.T((J.NN(out Val t102, J.Get(G_130, N.charms, ref S[954])) ? J.M(t102, N.on, ref S[955], "halo") : default(Val))) && ((J.N(J.Get(G_130, N.time, ref S[958])) - J.N((J.NN(out Val t104, J.Get(G_130, N.haloT, ref S[959])) ? t104 : (Val)((-99d))))) > 30d))) { _ = J.Set(G_130, N.haloT, ref S[961], J.Get(G_130, N.time, ref S[960]));
_ = J.Set(self, N.iframes, ref S[962], 1.1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[963], J.X(J.Get(self, N.pos, ref S[964]), ref S[965]), (J.Yn(J.Get(self, N.pos, ref S[966]), ref S[967]) + 1d), J.Z(J.Get(self, N.pos, ref S[968]), ref S[969])), J.O(L4, 30d, 12101887d, 6d, 0.5d, 0.4d, true));
_ = J.M(J.Get(G_130, N.ui, ref S[970]), N.hint, ref S[971], "The Halo Charm turned the blow aside.", 2.5d);
return (Val)(false);
}
_ = J.Set(self, N.hp, ref S[973], (J.Gn(self, N.hp, ref S[972]) - 1d));
_ = J.Set(self, N.iframes, ref S[974], 1.1d);
_ = J.Set(self, N.hurtT, ref S[975], 1.1d);
_ = M_audio.sfx_20((Val)("hurt"), 1d);
_ = M_input.rumble_8(0.9d, 0.6d, 200d);
_ = J.M(G_130, N.shake, ref S[976], 0.5d);
double dx_131 = (J.Xn(J.Get(self, N.pos, ref S[977]), ref S[978]) - J.Xn(from_129, ref S[979]));
double dz_132 = (J.Zn(J.Get(self, N.pos, ref S[980]), ref S[981]) - J.Zn(from_129, ref S[982]));
double d_133 = (J.T(out double t105, Lib.Hypot(dx_131, dz_132)) ? t105 : 1d);
if (!J.T((J.NN(out Val t106, J.Get(G_130, N.charms, ref S[983])) ? J.M(t106, N.on, ref S[984], "horn") : default(Val)))) { _ = J.Set(J.Get(self, N.vel, ref S[986]), N.x, ref S[987], ((dx_131 / d_133) * 11d));
_ = J.Set(J.Get(self, N.vel, ref S[989]), N.z, ref S[990], ((dz_132 / d_133) * 11d));
_ = J.Set(J.Get(self, N.vel, ref S[992]), N.y, ref S[993], 7d);
_ = J.Set(self, N.grounded, ref S[994], false);
_ = J.Set(self, N.dodgeT, ref S[995], 0.18d);
}
_ = J.M(self, N.oneShot, ref S[996], "Hit_A", 0.3d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[997], J.X(J.Get(self, N.pos, ref S[998]), ref S[999]), (J.Yn(J.Get(self, N.pos, ref S[1000]), ref S[1001]) + 1d), J.Z(J.Get(self, N.pos, ref S[1002]), ref S[1003])), J.O(L5, 14d, 16738938d, 5d, 0.5d, 0.4d));
return (Val)(true);
}
}
}
