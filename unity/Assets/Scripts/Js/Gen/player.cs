// Written by unity/tools/translate from src/player.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_player {
static readonly Site[] S = new Site[1023];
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
Player_29.Method(N.hangPose, J.F5(Player_29_hangPose));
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
public static Val Player_29_floorAt(Val self, Val x_44, Val z_45, Val y_46, Val G_47) { Val gy_48 = (Val)(Lib.Max(M_world.groundAt_143(J.N(x_44), J.N(z_45), J.N(y_46)), M_world.rampAt_154(J.N(x_44), J.N(z_45), J.N(y_46))));
Val on_49 = Val.Null;
{ Arr t4 = J.It(Lib.Quick_near(J.Get(G_47, N.platforms, ref S[86]), J.Get(self, N.pos, ref S[87]), J.Get(G_47, N.time, ref S[88]))); for (int it4 = 0; it4 < t4.n; it4++) { Val p_50 = t4.a[it4];
{ if (!J.T(J.Get(p_50, N.solid, ref S[89]))) { continue;
}
double dx_51 = (J.N(x_44) - J.Xn(p_50, ref S[90]));
double dz_52 = (J.N(z_45) - J.Zn(p_50, ref S[91]));
if ((((((dx_51 * dx_51) + (dz_52 * dz_52)) < (J.Gn(p_50, N.r, ref S[94]) * J.Gn(p_50, N.r, ref S[95]))) && J.Le(J.Get(p_50, N.top, ref S[98]), J.Add(J.Add(y_46, (Val)(0.7d)), (Val)((Lib.Max(0d, J.N((J.T(out Val t6, J.Get(p_50, N.vy, ref S[99])) ? t6 : (Val)(0d)))) * 0.05d))))) && J.Gt(J.Get(p_50, N.top, ref S[101]), gy_48))) { _ = (gy_48 = J.Get(p_50, N.top, ref S[102]));
_ = (on_49 = p_50);
}
} } }
return J.O(L2, gy_48, on_49);
}
public static Val Player_29_ridePose(Val self, Val dt_53, Val G_54, Val p7_2, Val p7_3) { Val roll_55 = J.Def(p7_2) ? p7_2 : (Val)(0d);
Val pitch_56 = J.Def(p7_3) ? p7_3 : (Val)(0d);
_ = J.Set(self, N.iframes, ref S[104], (J.Gn(self, N.iframes, ref S[103]) - J.N(dt_53)));
_ = J.Set(self, N.lockT, ref S[106], (J.Gn(self, N.lockT, ref S[105]) - J.N(dt_53)));
_ = J.Set(self, N.hurtT, ref S[108], (J.Gn(self, N.hurtT, ref S[107]) - J.N(dt_53)));
_ = J.Set(self, N.gliding, ref S[109], false);
_ = J.Set(J.Get(self, N.sail, ref S[111]), N.visible, ref S[112], false);
_ = J.Set(J.Get(J.Get(self, N.root, ref S[116]), N.rotation, ref S[117]), N.y, ref S[118], J.Get(self, N.yaw, ref S[115]));
_ = J.Set(J.Get(J.Get(self, N.model, ref S[121]), N.rotation, ref S[122]), N.x, ref S[123], ((-J.N(pitch_56)) * 0.8d));
_ = J.Set(J.Get(J.Get(self, N.model, ref S[126]), N.rotation, ref S[127]), N.z, ref S[128], (-J.N(roll_55)));
_ = J.Set(J.Get(J.Get(self, N.model, ref S[131]), N.position, ref S[132]), N.y, ref S[133], (-0.5d));
_ = J.M(J.Get(J.Get(self, N.model, ref S[134]), N.scale, ref S[135]), N.setScalar, ref S[136], M_hero.HERO_SCALE_9);
if ((J.Gn(self, N.lockT, ref S[138]) <= 0d)) { _ = J.M(self, N.play, ref S[139], "Sit_Chair_Idle", 0.2d);
}
_ = J.Set(J.Get(self, N.model, ref S[146]), N.visible, ref S[147], !(((J.Gn(self, N.iframes, ref S[142]) > 0d) && (J.Gn(self, N.hurtT, ref S[144]) > 0d)) && ((Math.Floor((J.N(J.Get(G_54, N.time, ref S[145])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[148]), N.update, ref S[149], dt_53);
if (J.NN(out Val t13, J.Get(self, N.look, ref S[150]))) { _ = J.M(t13, N.update, ref S[151], dt_53, G_54); }
return default(Val);
}
public static Val Player_29_hangPose(Val self, Val dt_57, Val G_58, Val p8_2, Val p8_3, Val p8_4) { Val pitch_59 = J.Def(p8_2) ? p8_2 : (Val)(0d);
Val roll_60 = J.Def(p8_3) ? p8_3 : (Val)(0d);
Val anim_61 = J.Def(p8_4) ? p8_4 : (Val)("Jump_Idle");
_ = J.Set(self, N.iframes, ref S[153], (J.Gn(self, N.iframes, ref S[152]) - J.N(dt_57)));
_ = J.Set(self, N.lockT, ref S[155], (J.Gn(self, N.lockT, ref S[154]) - J.N(dt_57)));
_ = J.Set(self, N.hurtT, ref S[157], (J.Gn(self, N.hurtT, ref S[156]) - J.N(dt_57)));
_ = J.Set(self, N.dodgeCd, ref S[159], (J.Gn(self, N.dodgeCd, ref S[158]) - J.N(dt_57)));
_ = J.Set(self, N.gliding, ref S[160], false);
_ = J.Set(J.Get(self, N.sail, ref S[162]), N.visible, ref S[163], false);
_ = J.Set(self, N.grounded, ref S[164], false);
_ = J.Set(self, N.standingOn, ref S[165], Val.Null);
_ = J.Set(J.Get(J.Get(self, N.root, ref S[169]), N.rotation, ref S[170]), N.y, ref S[171], J.Get(self, N.yaw, ref S[168]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[172]), N.rotation, ref S[173]), N.set, ref S[174], pitch_59, 0d, roll_60);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[177]), N.position, ref S[178]), N.y, ref S[179], 0d);
_ = J.M(J.Get(J.Get(self, N.model, ref S[180]), N.scale, ref S[181]), N.setScalar, ref S[182], M_hero.HERO_SCALE_9);
if ((J.Gn(self, N.lockT, ref S[184]) <= 0d)) { _ = J.M(self, N.play, ref S[185], anim_61, 0.15d);
}
_ = J.Set(J.Get(self, N.model, ref S[192]), N.visible, ref S[193], !(((J.Gn(self, N.iframes, ref S[188]) > 0d) && (J.Gn(self, N.hurtT, ref S[190]) > 0d)) && ((Math.Floor((J.N(J.Get(G_58, N.time, ref S[191])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[194]), N.update, ref S[195], dt_57);
if (J.NN(out Val t18, J.Get(self, N.look, ref S[196]))) { _ = J.M(t18, N.update, ref S[197], dt_57, G_58); }
return default(Val);
}
public static Val Player_29_touchWall(Val self, Val nx_62, Val nz_63, Val r_64) { if (((!J.T(J.Get(self, N.grounded, ref S[198])) && (J.N(r_64) > 0.35d)) && (J.Yn(J.Get(self, N.vel, ref S[201]), ref S[202]) < 6d))) { _ = J.Set(self, N.wallN, ref S[203], J.O(L3, nx_62, nz_63));
_ = J.Set(self, N.wallT, ref S[204], 0.2d);
_ = J.Set(self, N.longJ, ref S[205], false);
}
return default(Val);
}
public static Val Player_29_poundLand(Val self, Val G_65, Val gy_66) { Val p_67 = J.Get(self, N.pos, ref S[206]);
double R_68 = (POUND_R_19 * (J.T((J.NN(out Val t19, J.Get(G_65, N.charms, ref S[207])) ? J.M(t19, N.on, ref S[208], "anvil") : default(Val))) ? 2d : 1d));
_ = J.Set(self, N.pound, ref S[209], 0d);
_ = J.Set(self, N.landT, ref S[210], 0.25d);
_ = J.Set(self, N.dodgeCd, ref S[211], 0.3d);
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_input.rumble_8(0.8d, 0.5d, 140d);
_ = J.M(G_65, N.shake, ref S[212], 0.4d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[213], J.X(p_67, ref S[214]), J.Add(gy_66, (Val)(0.1d)), J.Z(p_67, ref S[215])), J.O(L4, 26d, 15985360d, 7d, 0.5d, 0.45d, true));
if (J.T(J.Get(G_65, N.kilnMitts, ref S[216]))) { _ = J.M(J.Get(G_65, N.spells, ref S[217]), N.fireAt, ref S[218], J.M(v3_27, N.set, ref S[219], J.X(p_67, ref S[220]), J.Add(gy_66, (Val)(0.6d)), J.Z(p_67, ref S[221])), 2.6d, 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[222], J.X(p_67, ref S[223]), J.Add(gy_66, (Val)(0.2d)), J.Z(p_67, ref S[224])), J.O(L4, 30d, 16742954d, 6d, 0.6d, 0.6d, true));
}
if (J.T((J.NN(out Val t20, J.Get(G_65, N.charms, ref S[225])) ? J.M(t20, N.on, ref S[226], "lodec") : default(Val)))) { { Arr t21 = J.It(J.Get(G_65, N.gloomlings, ref S[227])); for (int it21 = 0; it21 < t21.n; it21++) { Val g_69 = t21.a[it21];
{ if (J.T(J.Get(g_69, N.dead, ref S[228]))) { continue;
}
double dx_70 = (J.Xn(p_67, ref S[229]) - J.Xn(J.Get(g_69, N.pos, ref S[230]), ref S[231]));
double dz_71 = (J.Zn(p_67, ref S[232]) - J.Zn(J.Get(g_69, N.pos, ref S[233]), ref S[234]));
double d_72 = Lib.Hypot(dx_70, dz_71);
if ((((d_72 < 10d) && (d_72 > (R_68 * 0.6d))) && (Math.Abs((J.Yn(J.Get(g_69, N.pos, ref S[237]), ref S[238]) - J.N(gy_66))) < 3d))) { double k_73 = ((d_72 - (R_68 * 0.5d)) / d_72);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[239], J.X(J.Get(g_69, N.pos, ref S[240]), ref S[241]), (J.Yn(J.Get(g_69, N.pos, ref S[242]), ref S[243]) + 0.8d), J.Z(J.Get(g_69, N.pos, ref S[244]), ref S[245])), J.O(L5, 8d, 10143999d, 3d, 0.4d, 0.35d));
_ = J.Set(J.Tmp(out Val t22, J.Get(g_69, N.pos, ref S[246])), N.x, ref S[248], (J.Xn(t22, ref S[247]) + (dx_70 * k_73)));
_ = J.Set(J.Tmp(out Val t23, J.Get(g_69, N.pos, ref S[249])), N.z, ref S[251], (J.Zn(t23, ref S[250]) + (dz_71 * k_73)));
}
} } }
}
{ Arr t24 = J.It(J.Get(G_65, N.gloomlings, ref S[252])); for (int it24 = 0; it24 < t24.n; it24++) { Val g_74 = t24.a[it24];
{ if (((!J.T(J.Get(g_74, N.dead, ref S[253])) && (Lib.Hypot((J.Xn(J.Get(g_74, N.pos, ref S[260]), ref S[261]) - J.Xn(p_67, ref S[262])), (J.Zn(J.Get(g_74, N.pos, ref S[263]), ref S[264]) - J.Zn(p_67, ref S[265]))) < R_68)) && (Math.Abs((J.Yn(J.Get(g_74, N.pos, ref S[268]), ref S[269]) - J.N(gy_66))) < 2.5d))) { if (J.In((Val)("flipped"), g_74)) { _ = J.Set(g_74, N.thrown, ref S[270], true);
}
_ = J.M(g_74, N.damage, ref S[271], 1d, p_67, G_65, 10d, true);
}
} } }
if (J.T((J.NN(out Val t25, J.Get(G_65, N.charms, ref S[272])) ? J.M(t25, N.on, ref S[273], "floe") : default(Val)))) { { Arr t26 = J.It(J.Get(G_65, N.gloomlings, ref S[274])); for (int it26 = 0; it26 < t26.n; it26++) { Val g_75 = t26.a[it26];
{ if ((J.T(J.Get(g_75, N.dead, ref S[275])) || J.T(J.Get(g_75, N.boss, ref S[276])))) { continue;
}
if (((Lib.Hypot((J.Xn(p_67, ref S[283]) - J.Xn(J.Get(g_75, N.pos, ref S[284]), ref S[285])), (J.Zn(p_67, ref S[286]) - J.Zn(J.Get(g_75, N.pos, ref S[287]), ref S[288]))) < (R_68 * 1.8d)) && (Math.Abs((J.Yn(J.Get(g_75, N.pos, ref S[291]), ref S[292]) - J.N(gy_66))) < 3d))) { _ = J.M(g_75, N.freeze, ref S[293], G_65);
}
} } }
}
{ Arr t27 = J.It((Val)J.A0().Add(J.Get(G_65, N.quests, ref S[294])).Add(J.Get(G_65, N.home, ref S[295])).Add(J.Get(G_65, N.missions, ref S[296])).AddAll((J.T(out Val t28, J.Get(G_65, N.extras, ref S[297])) ? t28 : J.A()))); for (int it27 = 0; it27 < t27.n; it27++) { Val m_76 = t27.a[it27];
{ if (J.NN(out Val t29, m_76) && J.NN(out Val t30, J.Get(t29, N.pound, ref S[298]))) { _ = J.CS(t30, t29, p_67, R_68); }
} } }
return default(Val);
}
public static Val Player_29_update(Val self, Val dt_77, Val input_78, Val camYaw_79, Val G_80) { Val p_81 = J.Get(self, N.pos, ref S[299]);
Val v_82 = J.Get(self, N.vel, ref S[300]);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[303]), N.position, ref S[304]), N.y, ref S[305], 0d);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[308]), N.rotation, ref S[309]), N.z, ref S[310], 0d);
_ = J.Set(self, N.iframes, ref S[312], (J.Gn(self, N.iframes, ref S[311]) - J.N(dt_77)));
_ = J.Set(self, N.dodgeCd, ref S[314], (J.Gn(self, N.dodgeCd, ref S[313]) - J.N(dt_77)));
_ = J.Set(self, N.lockT, ref S[316], (J.Gn(self, N.lockT, ref S[315]) - J.N(dt_77)));
_ = J.Set(self, N.hurtT, ref S[318], (J.Gn(self, N.hurtT, ref S[317]) - J.N(dt_77)));
_ = J.Set(self, N.landT, ref S[320], (J.N(J.Get(self, N.landT, ref S[319])) - J.N(dt_77)));
_ = J.Set(self, N.hopWin, ref S[322], ((J.T(out double t33, J.Gn(self, N.hopWin, ref S[321])) ? t33 : 0d) - J.N(dt_77)));
double mx_83 = J.Gn(input_78, N.moveX, ref S[323]);
double my_84 = J.Gn(input_78, N.moveY, ref S[324]);
if (J.T(J.Get(self, N.frozen, ref S[325]))) { _ = (mx_83 = (my_84 = 0d));
}
double mag_85 = Lib.Min(1d, Lib.Hypot(mx_83, my_84));
double fx_86 = (-Lib.Sin(J.N(camYaw_79)));
double fz_87 = (-Lib.Cos(J.N(camYaw_79)));
double rx_88 = Lib.Cos(J.N(camYaw_79));
double rz_89 = (-Lib.Sin(J.N(camYaw_79)));
double wx_90 = ((fx_86 * (-my_84)) + (rx_88 * mx_83));
double wz_91 = ((fz_87 * (-my_84)) + (rz_89 * mx_83));
double wl_92 = Lib.Hypot(wx_90, wz_91);
if ((wl_92 > 0.001d)) { _ = (wx_90 = (wx_90 / wl_92));
_ = (wz_91 = (wz_91 / wl_92));
}
if ((J.T(J.Get(self, N.standingOn, ref S[326])) && J.T(J.Get(J.Get(self, N.standingOn, ref S[327]), N.solid, ref S[328])))) { _ = J.Set(p_81, N.x, ref S[332], (J.Xn(p_81, ref S[329]) + ((J.T(out double t34, J.Gn(J.Get(self, N.standingOn, ref S[330]), N.vx, ref S[331])) ? t34 : 0d) * J.N(dt_77))));
_ = J.Set(p_81, N.z, ref S[336], (J.Zn(p_81, ref S[333]) + ((J.T(out double t35, J.Gn(J.Get(self, N.standingOn, ref S[334]), N.vz, ref S[335])) ? t35 : 0d) * J.N(dt_77))));
}
if ((((((!J.T(J.Get(self, N.frozen, ref S[337])) && J.T(J.Get(J.Get(input_78, N.pressed, ref S[338]), N.dodge, ref S[339]))) && !J.T(J.Get(self, N.grounded, ref S[340]))) && (wl_92 < 0.001d)) && !J.T(J.Get(self, N.pound, ref S[341]))) && (J.N(J.Get(self, N.airT, ref S[343])) > 0.1d))) { _ = J.Set(self, N.pound, ref S[344], 1d);
_ = J.Set(self, N.poundT, ref S[345], 0.16d);
_ = J.Set(self, N.longJ, ref S[346], false);
_ = J.M(v_82, N.set, ref S[347], 0d, 0d, 0d);
_ = J.M(self, N.oneShot, ref S[348], "Jump_Idle", 0.2d, 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = J.Set(J.Get(input_78, N.pressed, ref S[350]), N.dodge, ref S[351], false);
}
if (J.T(J.Get(self, N.pound, ref S[352]))) { _ = J.Set(self, N.poundT, ref S[354], (J.Gn(self, N.poundT, ref S[353]) - J.N(dt_77)));
_ = J.Set(v_82, N.x, ref S[356], J.Set(v_82, N.z, ref S[355], 0d));
_ = J.Set(v_82, N.y, ref S[359], ((J.Gn(self, N.poundT, ref S[358]) > 0d) ? 0d : (-POUND_V_18)));
}
if ((((!J.T(J.Get(self, N.frozen, ref S[360])) && J.T(J.Get(J.Get(input_78, N.pressed, ref S[361]), N.dodge, ref S[362]))) && (J.Gn(self, N.dodgeCd, ref S[364]) <= 0d)) && (J.T(J.Get(self, N.grounded, ref S[365])) || ((J.T(out double t38, J.Gn(self, N.airDodges, ref S[368])) ? t38 : 0d) < (J.T(J.Get(G_80, N.sash, ref S[369])) ? 2d : 1d))))) { double dx_102 = ((wl_92 > 0.001d) ? wx_90 : Lib.Sin(J.Gn(self, N.yaw, ref S[370])));
double dzz_103 = ((wl_92 > 0.001d) ? wz_91 : Lib.Cos(J.Gn(self, N.yaw, ref S[371])));
_ = J.Set(v_82, N.x, ref S[373], ((dx_102 * DODGE_V_26) * (J.T(out double t39, J.Gn(G_80, N.dodgeMul, ref S[372])) ? t39 : 1d)));
_ = J.Set(v_82, N.z, ref S[375], ((dzz_103 * DODGE_V_26) * (J.T(out double t40, J.Gn(G_80, N.dodgeMul, ref S[374])) ? t40 : 1d)));
if (!J.T(J.Get(self, N.grounded, ref S[376]))) { _ = J.Set(v_82, N.y, ref S[378], Lib.Max(J.Yn(v_82, ref S[377]), 3.5d));
_ = J.Set(self, N.airDodged, ref S[379], true);
_ = J.Set(self, N.airDodges, ref S[381], ((J.T(out double t41, J.Gn(self, N.airDodges, ref S[380])) ? t41 : 0d) + 1d));
}
if (J.T((J.NN(out Val t42, J.Get(G_80, N.charms, ref S[382])) ? J.M(t42, N.on, ref S[383], "daub") : default(Val)))) { _ = J.M(J.Get(G_80, N.charms, ref S[384]), N.decoy, ref S[385], p_81);
}
_ = J.Set(self, N.yaw, ref S[386], Lib.Atan2(dx_102, dzz_103));
_ = J.Set(self, N.dodgeT, ref S[387], 0.3d);
_ = J.Set(self, N.dodgeCd, ref S[390], ((!J.T(J.Get(self, N.grounded, ref S[388])) && J.T(J.Get(G_80, N.sash, ref S[389]))) ? 0.32d : 0.65d));
_ = J.Set(self, N.iframes, ref S[392], Lib.Max(J.Gn(self, N.iframes, ref S[391]), 0.38d));
_ = J.M(self, N.oneShot, ref S[393], "Dodge_Forward", 0.34d, 1.5d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(J.M(J.M(p_81, N.clone, ref S[394]), N.setY, ref S[395], (J.Yn(p_81, ref S[396]) + 0.6d)), J.O(L5, 10d, 13625599d, 3d, 0.4d, 0.35d));
_ = J.Set(self, N.bowled, ref S[397], Lib.New_Set());
}
if ((((J.Gn(self, N.dodgeT, ref S[399]) > 0d) && J.T((J.NN(out Val t43, J.Get(G_80, N.charms, ref S[400])) ? J.M(t43, N.on, ref S[401], "wild") : default(Val)))) && (J.Set(self, N.trailT, ref S[405], ((J.T(out double t45, J.Gn(self, N.trailT, ref S[404])) ? t45 : 0d) - J.N(dt_77))) <= 0d))) { _ = J.Set(self, N.trailT, ref S[406], 0.07d);
_ = J.M(v3t_28, N.set, ref S[407], J.X(p_81, ref S[408]), (J.Yn(p_81, ref S[409]) + 0.5d), J.Z(p_81, ref S[410]));
_ = J.M(J.Get(G_80, N.spells, ref S[411]), N.fireAt, ref S[412], v3t_28, 0.9d, 1d);
_ = M_fx.spawn_19(v3t_28, J.O(L6, 0d, 3d, 0d), J.O(L7, 16742954d, 0.6d, 0.6d));
}
if (((J.Gn(self, N.dodgeT, ref S[414]) > 0d) && J.T((J.NN(out Val t46, J.Get(G_80, N.charms, ref S[415])) ? J.M(t46, N.on, ref S[416], "tumble") : default(Val))))) { { Arr t47 = J.It(J.Get(G_80, N.gloomlings, ref S[417])); for (int it47 = 0; it47 < t47.n; it47++) { Val g_104 = t47.a[it47];
{ if ((((!J.T(J.Get(g_104, N.dead, ref S[418])) && !J.T((J.NN(out Val t48, J.Get(self, N.bowled, ref S[419])) ? J.M(t48, N.has, ref S[420], g_104) : default(Val)))) && (Lib.Hypot((J.Xn(J.Get(g_104, N.pos, ref S[427]), ref S[428]) - J.Xn(p_81, ref S[429])), (J.Zn(J.Get(g_104, N.pos, ref S[430]), ref S[431]) - J.Zn(p_81, ref S[432]))) < 1.9d)) && (Math.Abs((J.Yn(J.Get(g_104, N.pos, ref S[436]), ref S[437]) - J.Yn(p_81, ref S[438]))) < 1.8d))) { if (J.NN(out Val t49, J.Get(self, N.bowled, ref S[439]))) { _ = J.M(t49, N.add, ref S[440], g_104); }
_ = J.M(g_104, N.damage, ref S[441], 1d, p_81, G_80, 9d, true);
}
} } }
}
_ = J.Set(self, N.dodgeT, ref S[443], (J.Gn(self, N.dodgeT, ref S[442]) - J.N(dt_77)));
if (((!J.T(J.Get(self, N.frozen, ref S[444])) && J.T((J.NN(out Val t50, J.Get(input_78, N.pressed, ref S[445])) ? J.Get(t50, N.run, ref S[446]) : default(Val)))) && (mag_85 > 0.2d))) { _ = J.Set(self, N.sprint, ref S[448], !J.T(J.Get(self, N.sprint, ref S[447])));
if (J.T(J.Get(self, N.sprint, ref S[449]))) { _ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[450], J.X(p_81, ref S[451]), (J.Yn(p_81, ref S[452]) + 0.2d), J.Z(p_81, ref S[453])), J.O(L4, 10d, 15985360d, 3d, 0.35d, 0.35d, true));
}
}
if ((mag_85 < 0.2d)) { _ = J.Set(self, N.stillT, ref S[455], J.Add((J.T(out Val t51, J.Get(self, N.stillT, ref S[454])) ? t51 : (Val)(0d)), dt_77));
} else { _ = J.Set(self, N.stillT, ref S[456], 0d);
}
if (((J.N(J.Get(self, N.stillT, ref S[458])) > 0.25d) || J.T(J.Get(self, N.frozen, ref S[459])))) { _ = J.Set(self, N.sprint, ref S[460], false);
}
_ = J.Set(self, N.sprintT, ref S[463], (J.T(J.Get(self, N.sprint, ref S[461])) ? J.Add((J.T(out Val t52, J.Get(self, N.sprintT, ref S[462])) ? t52 : (Val)(0d)), dt_77) : (Val)(0d)));
if ((J.Gn(self, N.flingV, ref S[465]) > 0d)) { _ = J.Set(self, N.flingV, ref S[468], (J.T(J.Get(self, N.grounded, ref S[466])) ? 0d : Lib.Max(0d, (J.Gn(self, N.flingV, ref S[467]) - (J.N(dt_77) * 0.6d)))));
}
double maxSp0_93 = (J.T(J.Get(self, N.longJ, ref S[469])) ? (LONG_V_14 * (J.T(out double t53, J.Gn(G_80, N.longMul, ref S[470])) ? t53 : 1d)) : (((J.T(J.Get(self, N.gliding, ref S[471])) ? (GLIDE_SPEED_21 * J.N((J.T(out Val t54, J.Get(G_80, N.glideSpeedMul, ref S[472])) ? t54 : (Val)(1d)))) : (((RUN_20 * (J.T(out double t55, J.Gn(G_80, N.runMul, ref S[473])) ? t55 : 1d)) * (J.T(out double t56, J.Gn(G_80, N.glimRun, ref S[474])) ? t56 : 1d)) * ((J.T(J.Get(self, N.sprint, ref S[475])) && J.T(J.Get(self, N.grounded, ref S[476]))) ? ((SPRINT_13 * (J.T(out double t57, J.Gn(G_80, N.sprintMul, ref S[477])) ? t57 : 1d)) * (1d + (J.T(J.Get(G_80, N.blades, ref S[478])) ? (Lib.Min(1d, (Lib.Max(0d, (J.N((J.T(out Val t58, J.Get(self, N.sprintT, ref S[479])) ? t58 : (Val)(0d))) - 1d)) / 1.5d)) * 0.25d) : 0d))) : (J.T(J.Get(self, N.sprint, ref S[480])) ? 1.2d : 1d)))) * (J.T(J.Get(self, N.wading, ref S[481])) ? 0.6d : 1d)) * (J.T(out double t59, J.Gn(G_80, N.sandMul, ref S[482])) ? t59 : 1d)));
double maxSp_94 = (((J.Gn(self, N.flingV, ref S[484]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[485]))) ? Lib.Max(maxSp0_93, J.Gn(self, N.flingV, ref S[486])) : maxSp0_93);
if (((J.Gn(self, N.cannonT, ref S[488]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[489])))) { _ = J.Set(self, N.cannonT, ref S[491], (J.Gn(self, N.cannonT, ref S[490]) - J.N(dt_77)));
}
if ((((J.Gn(self, N.dodgeT, ref S[493]) <= 0d) && !J.T(J.Get(self, N.pound, ref S[494]))) && !((J.Gn(self, N.cannonT, ref S[496]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[497]))))) { double acc_105 = (J.T(J.Get(self, N.grounded, ref S[498])) ? (70d * (J.NN(out Val t60, J.Get(G_80, N.slipK, ref S[499])) ? J.N(t60) : 1d)) : (J.T(J.Get(self, N.longJ, ref S[500])) ? 7d : ((J.Gn(self, N.flingV, ref S[502]) > 0d) ? 10d : (J.T(J.Get(self, N.gliding, ref S[503])) ? 30d : 26d))));
double tx_106 = ((wx_90 * mag_85) * maxSp_94);
double tz_107 = ((wz_91 * mag_85) * maxSp_94);
double ddx_108 = (tx_106 - J.Xn(v_82, ref S[504]));
double ddz_109 = (tz_107 - J.Zn(v_82, ref S[505]));
double dl_110 = Lib.Hypot(ddx_108, ddz_109);
double stepA_111 = ((((mag_85 > 0.01d) || J.T(J.Get(self, N.grounded, ref S[506]))) ? acc_105 : ((J.Gn(self, N.flingV, ref S[508]) > 0d) ? 1.5d : 6d)) * J.N(dt_77));
if ((dl_110 <= stepA_111)) { _ = J.Set(v_82, N.x, ref S[509], tx_106);
_ = J.Set(v_82, N.z, ref S[510], tz_107);
} else { _ = J.Set(v_82, N.x, ref S[512], (J.Xn(v_82, ref S[511]) + ((ddx_108 / dl_110) * stepA_111)));
_ = J.Set(v_82, N.z, ref S[514], (J.Zn(v_82, ref S[513]) + ((ddz_109 / dl_110) * stepA_111)));
}
if ((mag_85 > 0.05d)) { double d_112 = (Lib.Atan2(wx_90, wz_91) - J.Gn(self, N.yaw, ref S[515]));
_ = (d_112 = Lib.Atan2(Lib.Sin(d_112), Lib.Cos(d_112)));
_ = J.Set(self, N.yaw, ref S[518], (J.Gn(self, N.yaw, ref S[516]) + (d_112 * Lib.Min(1d, (J.N(dt_77) * (J.T(J.Get(self, N.grounded, ref S[517])) ? 16d : 9d))))));
}
}
if ((!J.T(J.Get(self, N.frozen, ref S[519])) && J.T(J.Get(J.Get(input_78, N.pressed, ref S[520]), N.jump, ref S[521])))) { _ = J.Set(self, N.jumpBuf, ref S[522], 0.13d);
}
_ = J.Set(self, N.jumpBuf, ref S[524], (J.Gn(self, N.jumpBuf, ref S[523]) - J.N(dt_77)));
_ = J.Set(self, N.coyote, ref S[526], (J.Gn(self, N.coyote, ref S[525]) - J.N(dt_77)));
_ = J.Set(self, N.wallT, ref S[528], (J.Gn(self, N.wallT, ref S[527]) - J.N(dt_77)));
if (((((J.Gn(self, N.jumpBuf, ref S[530]) > 0d) && (J.Gn(self, N.coyote, ref S[532]) > 0d)) && (J.Gn(self, N.dodgeT, ref S[534]) > 0d)) && J.T(J.Get(self, N.grounded, ref S[535])))) { double dx_113 = Lib.Sin(J.Gn(self, N.yaw, ref S[536]));
double dz_114 = Lib.Cos(J.Gn(self, N.yaw, ref S[537]));
_ = J.Set(v_82, N.x, ref S[539], ((dx_113 * LONG_V_14) * (J.T(out double t61, J.Gn(G_80, N.longMul, ref S[538])) ? t61 : 1d)));
_ = J.Set(v_82, N.z, ref S[541], ((dz_114 * LONG_V_14) * (J.T(out double t62, J.Gn(G_80, N.longMul, ref S[540])) ? t62 : 1d)));
_ = J.Set(v_82, N.y, ref S[542], LONG_UP_15);
_ = J.Set(self, N.dodgeT, ref S[543], 0d);
_ = J.Set(self, N.longJ, ref S[544], true);
_ = J.Set(self, N.launched, ref S[545], true);
_ = J.Set(self, N.jumpBuf, ref S[546], 0d);
_ = J.Set(self, N.coyote, ref S[547], 0d);
_ = J.Set(self, N.grounded, ref S[548], false);
_ = J.Set(self, N.standingOn, ref S[549], Val.Null);
_ = J.M(self, N.play, ref S[550], "Jump_Idle", 0.05d, true, 1d);
_ = J.Set(self, N.lockT, ref S[551], 0.3d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(p_81, J.O(L4, 14d, 16774096d, 3.5d, 0.4d, 0.34d, true));
} else if (((((((J.Gn(self, N.jumpBuf, ref S[553]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[554]))) && (J.Gn(self, N.wallT, ref S[556]) > 0d)) && (J.Gn(self, N.coyote, ref S[558]) <= 0d)) && !J.T(J.Get(self, N.frozen, ref S[559]))) && !J.T(J.Get(self, N.pound, ref S[560])))) { Val n_115 = J.Get(self, N.wallN, ref S[561]);
_ = J.Set(v_82, N.x, ref S[563], (J.Xn(n_115, ref S[562]) * KICK_OUT_17));
_ = J.Set(v_82, N.z, ref S[565], (J.Zn(n_115, ref S[564]) * KICK_OUT_17));
_ = J.Set(v_82, N.y, ref S[567], (KICK_UP_16 * (J.T(out double t63, J.Gn(G_80, N.kickMul, ref S[566])) ? t63 : 1d)));
_ = J.Set(self, N.yaw, ref S[570], Lib.Atan2(J.Xn(n_115, ref S[568]), J.Zn(n_115, ref S[569])));
_ = J.Set(self, N.wallT, ref S[571], 0d);
_ = J.Set(self, N.jumpBuf, ref S[572], 0d);
_ = J.Set(self, N.longJ, ref S[573], false);
_ = J.Set(self, N.airDodged, ref S[574], false);
_ = J.Set(self, N.airDodges, ref S[575], 0d);
_ = J.Set(self, N.launched, ref S[576], true);
_ = J.Set(self, N.kickT, ref S[577], 0.28d);
_ = J.Set(self, N.clingT, ref S[578], 0d);
_ = J.M(self, N.play, ref S[579], "Jump_Start", 0.05d, true, 1.8d);
_ = J.Set(self, N.lockT, ref S[580], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_input.rumble_8(0.2d, 0.2d, 60d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[581], (J.Xn(p_81, ref S[582]) - (J.Xn(n_115, ref S[583]) * 0.4d)), (J.Yn(p_81, ref S[584]) + 1d), (J.Zn(p_81, ref S[585]) - (J.Zn(n_115, ref S[586]) * 0.4d))), J.O(L5, 10d, 15985360d, 3d, 0.35d, 0.3d));
} else if (((J.Gn(self, N.jumpBuf, ref S[588]) > 0d) && (J.Gn(self, N.coyote, ref S[590]) > 0d))) { double ch_116 = J.Set(self, N.chainN, ref S[595], ((J.T(J.Get(G_80, N.slippers, ref S[591])) && (J.Gn(self, N.hopWin, ref S[593]) > 0d)) ? Lib.Min(2d, ((J.T(out double t64, J.Gn(self, N.chainN, ref S[594])) ? t64 : 0d) + 1d)) : 0d));
_ = J.Set(self, N.jumped, ref S[596], true);
_ = J.Set(v_82, N.y, ref S[600], (((JUMP_V_22 * (J.T(out double t65, J.Gn(G_80, N.glimJump, ref S[597])) ? t65 : 1d)) * (J.T((J.NN(out Val t66, J.Get(G_80, N.charms, ref S[598])) ? J.M(t66, N.on, ref S[599], "crown") : default(Val))) ? 1.12d : 1d)) * (1d + (ch_116 * 0.18d))));
_ = J.Set(self, N.jumpBuf, ref S[601], 0d);
_ = J.Set(self, N.coyote, ref S[602], 0d);
_ = J.Set(self, N.grounded, ref S[603], false);
_ = J.Set(self, N.standingOn, ref S[604], Val.Null);
if (J.T(ch_116)) { _ = M_fx.burst_22(J.M(v3_27, N.set, ref S[605], J.X(p_81, ref S[606]), (J.Yn(p_81, ref S[607]) + 0.2d), J.Z(p_81, ref S[608])), J.O(L4, (10d + (ch_116 * 8d)), 16765040d, (3d + ch_116), 0.45d, 0.34d, true));
_ = M_audio.sfx_20((Val)("chime"), 1d);
}
_ = J.M(self, N.play, ref S[609], "Jump_Start", 0.05d, true, 1.6d);
_ = J.Set(self, N.lockT, ref S[610], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_fx.burst_22(p_81, J.O(L4, 8d, 16774096d, 2.5d, 0.35d, 0.3d, true));
} else if ((((((((J.Gn(self, N.jumpBuf, ref S[612]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[613]))) && !J.T(J.Get(self, N.pound, ref S[614]))) && ((J.NN(out Val t69, J.Get(self, N.airJumps, ref S[618])) ? J.N(t69) : (J.T(J.Get(self, N.canDouble, ref S[619])) ? 1d : 0d)) > (J.T(out double t70, J.Gn(self, N.jumpsUsed, ref S[620])) ? t70 : 0d))) && (J.Gn(self, N.coyote, ref S[622]) <= 0d)) && (J.N(J.Get(self, N.airT, ref S[624])) > 0.08d)) && !J.T(J.Get(self, N.frozen, ref S[625])))) { _ = J.Set(v_82, N.y, ref S[626], 11.8d);
_ = J.Set(self, N.jumpBuf, ref S[627], 0d);
_ = J.Set(self, N.doubled, ref S[628], true);
_ = J.Set(self, N.jumpsUsed, ref S[630], ((J.T(out double t71, J.Gn(self, N.jumpsUsed, ref S[629])) ? t71 : 0d) + 1d));
_ = J.Set(self, N.launched, ref S[631], false);
_ = J.Set(self, N.gliding, ref S[632], false);
_ = J.M(self, N.play, ref S[633], "Jump_Start", 0.05d, true, 1.8d);
_ = J.Set(self, N.lockT, ref S[634], 0.14d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(p_81, J.O(L4, 16d, 16773320d, 4d, 0.45d, 0.35d, true));
}



if (((((!J.T(J.Get(J.Get(input_78, N.held, ref S[635]), N.jump, ref S[636])) && (J.Yn(v_82, ref S[638]) > 0d)) && !J.T(J.Get(self, N.grounded, ref S[639]))) && (J.N(J.Get(self, N.lift, ref S[641])) <= 0d)) && !J.T(J.Get(self, N.launched, ref S[642])))) { _ = J.Set(v_82, N.y, ref S[645], (J.Yn(v_82, ref S[643]) - (J.Yn(v_82, ref S[644]) * Lib.Min(1d, (J.N(dt_77) * 9d)))));
}
Val wasGliding_95 = J.Get(self, N.gliding, ref S[646]);
_ = J.Set(self, N.gliding, ref S[662], (J.T(out Val t72, (J.T(out Val t73, (J.T(out Val t74, (J.T(out Val t75, (J.T(out Val t76, (J.T(out Val t77, (J.T(out Val t78, (J.T(out Val t79, (J.T(out Val t80, (Val)(!J.T(J.Get(self, N.grounded, ref S[647])))) ? J.Get(self, N.canGlide, ref S[648]) : t80)) ? J.Get(J.Get(input_78, N.held, ref S[649]), N.jump, ref S[650]) : t79)) ? (Val)((J.Yn(v_82, ref S[652]) < 1d)) : t78)) ? (Val)((J.Gn(self, N.dodgeT, ref S[654]) <= 0d)) : t77)) ? (Val)(!J.T(J.Get(self, N.frozen, ref S[655]))) : t76)) ? (Val)((J.N(J.Get(self, N.airT, ref S[657])) > 0.12d)) : t75)) ? (Val)(!J.T(J.Get(self, N.pound, ref S[658]))) : t74)) ? (Val)(!J.T(J.Get(self, N.longJ, ref S[659]))) : t73)) ? (Val)(!(J.Gn(self, N.cannonT, ref S[661]) > 0d)) : t72));
if ((J.T(J.Get(self, N.gliding, ref S[663])) && !J.T(wasGliding_95))) { _ = M_audio.sfx_20((Val)("glide"), 1d);
}
if (!J.T(J.Get(self, N.grounded, ref S[664]))) { _ = J.Set(self, N.airT, ref S[666], J.Add(J.Get(self, N.airT, ref S[665]), dt_77));
if ((J.T(J.Get(self, N.gliding, ref S[667])) && (J.Yn(v_82, ref S[670]) <= ((-GLIDE_SINK_25) * J.N((J.T(out Val t82, J.Get(G_80, N.glideMul, ref S[671])) ? t82 : (Val)(1d))))))) { _ = J.Set(v_82, N.y, ref S[675], (J.Yn(v_82, ref S[672]) + ((((-GLIDE_SINK_25) * J.N((J.T(out Val t83, J.Get(G_80, N.glideMul, ref S[673])) ? t83 : (Val)(1d)))) - J.Yn(v_82, ref S[674])) * Lib.Min(1d, (J.N(dt_77) * 12d)))));
} else if (!J.T(J.Get(self, N.pound, ref S[676]))) { _ = J.Set(v_82, N.y, ref S[681], (J.Yn(v_82, ref S[677]) - ((((J.Yn(v_82, ref S[679]) > 0d) ? G_UP_23 : G_DOWN_24) * (J.T(out double t84, J.Gn(G_80, N.gravK, ref S[680])) ? t84 : 1d)) * J.N(dt_77))));
}

if ((J.N(J.Get(self, N.lift, ref S[683])) > 0d)) { _ = J.Set(v_82, N.y, ref S[687], (J.Yn(v_82, ref S[684]) + ((J.N(J.Get(self, N.lift, ref S[685])) - J.Yn(v_82, ref S[686])) * Lib.Min(1d, (J.N(dt_77) * 6d)))));
}
if ((J.Yn(v_82, ref S[689]) < (-45d))) { _ = J.Set(v_82, N.y, ref S[690], (-45d));
}
if ((J.Yn(v_82, ref S[692]) < 0d)) { _ = J.Set(self, N.launched, ref S[693], false);
}
}
_ = J.Set(self, N.lift, ref S[694], 0d);
_ = J.Set(p_81, N.x, ref S[697], (J.Xn(p_81, ref S[695]) + (J.Xn(v_82, ref S[696]) * J.N(dt_77))));
_ = J.Set(p_81, N.z, ref S[700], (J.Zn(p_81, ref S[698]) + (J.Zn(v_82, ref S[699]) * J.N(dt_77))));
_ = J.Set(p_81, N.y, ref S[703], (J.Yn(p_81, ref S[701]) + (J.Yn(v_82, ref S[702]) * J.N(dt_77))));
{ Arr t85 = J.It(Lib.Quick_near(M_world.colliders_152, p_81, J.Get(G_80, N.time, ref S[704]))); for (int it85 = 0; it85 < t85.n; it85++) { Val c_117 = t85.a[it85];
{ if ((((J.Yn(p_81, ref S[707]) > J.N(J.Get(c_117, N.top, ref S[708]))) || J.T(J.Get(c_117, N.camOnly, ref S[709]))) || (J.Yn(p_81, ref S[712]) < J.N((J.NN(out Val t87, J.Get(c_117, N.bottom, ref S[713])) ? t87 : (Val)((-1000000000d))))))) { continue;
}
double dx_118 = (J.Xn(p_81, ref S[714]) - J.Xn(c_117, ref S[715]));
double dz_119 = (J.Zn(p_81, ref S[716]) - J.Zn(c_117, ref S[717]));
double rr_120 = (J.Gn(c_117, N.r, ref S[718]) + 0.45d);
double d2_121 = ((dx_118 * dx_118) + (dz_119 * dz_119));
if (((d2_121 < (rr_120 * rr_120)) && (d2_121 > 0.000001d))) { double d_122 = Math.Sqrt(d2_121);
_ = J.Set(p_81, N.x, ref S[720], (J.Xn(c_117, ref S[719]) + ((dx_118 / d_122) * rr_120)));
_ = J.Set(p_81, N.z, ref S[722], (J.Zn(c_117, ref S[721]) + ((dz_119 / d_122) * rr_120)));
_ = J.M(self, N.touchWall, ref S[723], (dx_118 / d_122), (dz_119 / d_122), J.Get(c_117, N.r, ref S[724]));
}
} } }
{ Arr t88 = J.It(Lib.Quick_near(J.Get(G_80, N.platforms, ref S[725]), p_81, J.Get(G_80, N.time, ref S[726]))); for (int it88 = 0; it88 < t88.n; it88++) { Val c_123 = t88.a[it88];
{ if (((!J.T(J.Get(c_123, N.solid, ref S[727])) || (J.Yn(p_81, ref S[730]) > (J.N(J.Get(c_123, N.top, ref S[731])) - 0.45d))) || (J.Yn(p_81, ref S[734]) < J.N((J.NN(out Val t90, J.Get(c_123, N.bottom, ref S[735])) ? t90 : (Val)((-1000000000d))))))) { continue;
}
double dx_124 = (J.Xn(p_81, ref S[736]) - J.Xn(c_123, ref S[737]));
double dz_125 = (J.Zn(p_81, ref S[738]) - J.Zn(c_123, ref S[739]));
double rr_126 = (J.Gn(c_123, N.r, ref S[740]) + 0.4d);
double d2_127 = ((dx_124 * dx_124) + (dz_125 * dz_125));
if (((d2_127 < (rr_126 * rr_126)) && (d2_127 > 0.000001d))) { double d_128 = Math.Sqrt(d2_127);
_ = J.Set(p_81, N.x, ref S[742], (J.Xn(c_123, ref S[741]) + ((dx_124 / d_128) * rr_126)));
_ = J.Set(p_81, N.z, ref S[744], (J.Zn(c_123, ref S[743]) + ((dz_125 / d_128) * rr_126)));
_ = J.M(self, N.touchWall, ref S[745], (dx_124 / d_128), (dz_125 / d_128), J.Get(c_123, N.r, ref S[746]));
}
} } }
if (J.T(J.Get(self, N.grounded, ref S[747]))) { _ = J.Set(self, N.clingT, ref S[748], 0d);
} else if ((((((J.T(J.Get(G_80, N.bracers, ref S[749])) && (J.Gn(self, N.wallT, ref S[751]) > 0.15d)) && (J.Yn(v_82, ref S[753]) < (-1.5d))) && (J.N((J.T(out Val t92, J.Get(self, N.clingT, ref S[755])) ? t92 : (Val)(0d))) < 1.4d)) && !J.T(J.Get(self, N.pound, ref S[756]))) && !J.T(J.Get(self, N.gliding, ref S[757])))) { _ = J.Set(v_82, N.y, ref S[758], (-1.5d));
_ = J.Set(self, N.clingT, ref S[760], J.Add((J.T(out Val t93, J.Get(self, N.clingT, ref S[759])) ? t93 : (Val)(0d)), dt_77));
_ = J.Set(self, N.wallT, ref S[761], 0.2d);
if ((Lib.Random() < (J.N(dt_77) * 12d))) { _ = M_fx.spawn_19(p_81, J.O(L6, 0d, 1d, 0d), J.O(L7, 13152400d, 0.4d, 0.25d));
}
}

Val t94 = J.M(self, N.floorAt, ref S[762], J.X(p_81, ref S[763]), J.Z(p_81, ref S[764]), J.Y(p_81, ref S[765]), G_80);
Val gy_96 = J.Get(t94, N.gy, ref S[766]);
Val on_97 = J.Get(t94, N.on, ref S[767]);
Val wasGrounded_98 = J.Get(self, N.grounded, ref S[768]);
if (((((J.Yn(v_82, ref S[770]) <= 0d) && J.T(on_97)) && J.T(J.Get(on_97, N.bounce, ref S[771]))) && (J.Yn(p_81, ref S[773]) <= J.N(J.Add(gy_96, (Val)(0.001d)))))) { _ = J.Set(p_81, N.y, ref S[774], gy_96);
_ = J.Set(v_82, N.y, ref S[776], J.Get(on_97, N.bounce, ref S[775]));
if (J.T(J.Get(on_97, N.fling, ref S[777]))) { _ = J.Set(v_82, N.y, ref S[781], (J.Yn(v_82, ref S[778]) * J.N((J.T(out Val t95, J.Get(J.Get(on_97, N.fling, ref S[779]), N.up, ref S[780])) ? t95 : (Val)(1d)))));
_ = J.Set(v_82, N.x, ref S[784], J.X(J.Get(on_97, N.fling, ref S[782]), ref S[783]));
_ = J.Set(v_82, N.z, ref S[787], J.Z(J.Get(on_97, N.fling, ref S[785]), ref S[786]));
_ = J.Set(self, N.longJ, ref S[788], true);
_ = J.Set(self, N.yaw, ref S[793], Lib.Atan2(J.Xn(J.Get(on_97, N.fling, ref S[789]), ref S[790]), J.Zn(J.Get(on_97, N.fling, ref S[791]), ref S[792])));
}
_ = J.Set(self, N.doubled, ref S[794], false);
_ = J.Set(self, N.jumpsUsed, ref S[795], 0d);
_ = J.Set(self, N.grounded, ref S[796], false);
_ = J.Set(self, N.standingOn, ref S[797], Val.Null);
_ = J.Set(self, N.launched, ref S[798], true);
_ = J.Set(self, N.airDodged, ref S[799], false);
_ = J.Set(self, N.airDodges, ref S[800], 0d);
_ = J.Set(self, N.gustJumped, ref S[801], false);
_ = J.Set(self, N.airT, ref S[802], 0.2d);
_ = J.Set(self, N.coyote, ref S[803], 0d);
_ = J.Set(on_97, N.bounceT, ref S[804], 0.35d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[805], J.X(p_81, ref S[806]), J.Add(gy_96, (Val)(0.1d)), J.Z(p_81, ref S[807])), J.O(L4, 10d, 10217594d, 3d, 0.4d, 0.3d, true));
} else if (((J.Yn(v_82, ref S[809]) <= 0d) && ((J.Yn(p_81, ref S[811]) <= J.N(J.Add(gy_96, (Val)(0.001d)))) || (J.T(wasGrounded_98) && ((J.Yn(p_81, ref S[813]) - J.N(gy_96)) < 0.55d))))) { if (!J.T(wasGrounded_98)) { _ = J.Set(self, N.hopWin, ref S[815], (J.T(J.Get(self, N.jumped, ref S[814])) ? 0.22d : 0d));
_ = J.Set(self, N.jumped, ref S[816], false);
bool hard_129 = (J.Yn(v_82, ref S[818]) < (-16d));
if ((J.N(J.Get(self, N.airT, ref S[820])) > 0.25d)) { _ = M_audio.sfx_20((Val)("land"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[821], J.X(p_81, ref S[822]), J.Add(gy_96, (Val)(0.1d)), J.Z(p_81, ref S[823])), J.O(L4, (hard_129 ? 16d : 8d), 15985360d, (hard_129 ? 4d : 2.4d), 0.4d, 0.34d, true));
if (hard_129) { _ = M_input.rumble_8(0.5d, 0.3d, 90d);
_ = J.M(G_80, N.shake, ref S[824], 0.25d);
}
_ = J.Set(self, N.landT, ref S[825], 0.12d);
}
}
if (J.T(J.Get(self, N.pound, ref S[826]))) { _ = J.M(self, N.poundLand, ref S[827], G_80, gy_96);
_ = J.Set(self, N.spring, ref S[829], !!J.T(J.Get(G_80, N.springcap, ref S[828])));
}
_ = J.Set(self, N.longJ, ref S[830], false);
_ = J.Set(p_81, N.y, ref S[831], gy_96);
_ = J.Set(v_82, N.y, ref S[832], 0d);
_ = J.Set(self, N.grounded, ref S[833], true);
_ = J.Set(self, N.coyote, ref S[834], 0.12d);
_ = J.Set(self, N.steamHop, ref S[835], false);
_ = J.Set(self, N.airDodged, ref S[836], false);
_ = J.Set(self, N.airDodges, ref S[837], 0d);
_ = J.Set(self, N.doubled, ref S[838], false);
_ = J.Set(self, N.jumpsUsed, ref S[839], 0d);
_ = J.Set(self, N.gustJumped, ref S[840], false);
_ = J.Set(self, N.standingOn, ref S[841], on_97);
_ = J.Set(self, N.airT, ref S[842], 0d);
_ = J.Set(self, N.launched, ref S[843], false);
_ = J.Set(self, N.cannonT, ref S[844], 0d);
if ((J.T(on_97) && J.T(J.Get(on_97, N.vy, ref S[845])))) { _ = J.Set(p_81, N.y, ref S[847], J.Get(on_97, N.top, ref S[846]));
}
if (J.T(J.Get(self, N.spring, ref S[848]))) { _ = J.Set(self, N.spring, ref S[849], false);
_ = J.Set(v_82, N.y, ref S[850], 15d);
_ = J.Set(self, N.grounded, ref S[851], false);
_ = J.Set(self, N.standingOn, ref S[852], Val.Null);
_ = J.Set(self, N.launched, ref S[853], true);
_ = M_audio.sfx_20((Val)("pop"), 1d);
}
} else { if (J.T(wasGrounded_98)) { _ = J.Set(self, N.airT, ref S[854], 0d);
}
_ = J.Set(self, N.grounded, ref S[855], false);
_ = J.Set(self, N.standingOn, ref S[856], Val.Null);
}

_ = J.Set(self, N.wading, ref S[861], (J.T(out Val t96, J.Get(self, N.grounded, ref S[857])) ? (Val)(M_world.inWater_144(J.Xn(p_81, ref S[858]), J.Zn(p_81, ref S[859]), J.Yn(p_81, ref S[860]))) : t96));
if ((((J.T(J.Get(self, N.grounded, ref S[862])) && !J.T(J.Get(self, N.standingOn, ref S[863]))) && (J.Set(self, N.safeT, ref S[867], (J.Gn(self, N.safeT, ref S[866]) - J.N(dt_77))) <= 0d)) && (M_world.distToEdge_149(J.Xn(p_81, ref S[870]), J.Zn(p_81, ref S[871])) > 2.2d))) { _ = J.Set(self, N.safeT, ref S[872], 0.4d);
_ = J.M(J.Get(self, N.lastSafe, ref S[873]), N.copy, ref S[874], p_81);
}
_ = J.Set(J.Get(J.Get(self, N.root, ref S[878]), N.rotation, ref S[879]), N.y, ref S[880], J.Get(self, N.yaw, ref S[877]));
double sp_99 = Lib.Hypot(J.Xn(v_82, ref S[881]), J.Zn(v_82, ref S[882]));
double tilt_100 = (J.T(J.Get(self, N.gliding, ref S[883])) ? 0.5d : 0d);
_ = J.Set(J.Tmp(out Val t98, J.Get(J.Get(self, N.model, ref S[884]), N.rotation, ref S[885])), N.x, ref S[890], (J.Xn(t98, ref S[886]) + ((tilt_100 - J.Xn(J.Get(J.Get(self, N.model, ref S[887]), N.rotation, ref S[888]), ref S[889])) * Lib.Min(1d, (J.N(dt_77) * 8d)))));
_ = J.Set(J.Get(self, N.sail, ref S[893]), N.visible, ref S[894], J.Get(self, N.gliding, ref S[892]));
if (J.T(J.Get(self, N.gliding, ref S[895]))) { _ = J.Set(J.Get(J.Get(self, N.sail, ref S[898]), N.rotation, ref S[899]), N.x, ref S[900], (-1.1d));
_ = J.Set(J.Get(J.Get(self, N.sail, ref S[904]), N.scale, ref S[905]), N.x, ref S[906], (1d + (Lib.Sin((J.N(J.Get(G_80, N.time, ref S[903])) * 9d)) * 0.04d)));
if ((Lib.Random() < 0.5d)) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[907], (J.Xn(p_81, ref S[908]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(p_81, ref S[909]) + 1.6d), (J.Zn(p_81, ref S[910]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L6, 0d, 0.5d, 0d), J.O(L7, 10481663d, 0.5d, 0.22d));
}
}
double sq_101 = ((J.N(J.Get(self, N.landT, ref S[912])) > 0d) ? (1d - (J.N(J.Get(self, N.landT, ref S[913])) * 1.6d)) : 1d);
_ = J.M(J.Get(J.Get(self, N.model, ref S[914]), N.scale, ref S[915]), N.set, ref S[916], (M_hero.HERO_SCALE_9 / Math.Sqrt(sq_101)), (M_hero.HERO_SCALE_9 * sq_101), (M_hero.HERO_SCALE_9 / Math.Sqrt(sq_101)));
if ((J.Gn(self, N.lockT, ref S[918]) <= 0d)) { if (J.T(J.Get(self, N.grounded, ref S[919]))) { if ((sp_99 > 0.6d)) { if (((J.T(J.Get(self, N.sprint, ref S[920])) && (sp_99 > RUN_20)) && (Lib.Random() < (J.N(dt_77) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[921], (J.Xn(p_81, ref S[922]) - (Lib.Sin(J.Gn(self, N.yaw, ref S[923])) * 0.5d)), (J.Yn(p_81, ref S[924]) + 0.1d), (J.Zn(p_81, ref S[925]) - (Lib.Cos(J.Gn(self, N.yaw, ref S[926])) * 0.5d))), J.O(L6, 0d, 0.6d, 0d), J.O(L7, ((J.T(J.Get(G_80, N.blades, ref S[927])) && (J.N(J.Get(self, N.sprintT, ref S[929])) > 2.5d)) ? 12575990d : 15260864d), 0.45d, 0.35d));
}
_ = J.M(self, N.play, ref S[930], (J.T(J.Get(self, N.sprint, ref S[931])) ? "Running_B" : "Running_A"), 0.12d, false, (0.75d + ((Lib.Min(sp_99, (RUN_20 * 1.1d)) / RUN_20) * 0.55d)));
if ((J.Set(self, N.stepT, ref S[935], (J.Gn(self, N.stepT, ref S[934]) - (J.N(dt_77) * sp_99))) <= 0d)) { _ = J.Set(self, N.stepT, ref S[936], 2.6d);
_ = M_audio.sfx_20((Val)("step"), 1d);
if (J.T(J.Get(self, N.wading, ref S[937]))) { _ = M_fx.burst_22(p_81, J.O(L8, 5d, 12580095d, 2d, 0.4d, 0.3d, true, 1d));
} else { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[938], J.X(p_81, ref S[939]), (J.Yn(p_81, ref S[940]) + 0.1d), J.Z(p_81, ref S[941])), J.O(L6, 0d, 0.6d, 0d), J.O(L7, 14208952d, 0.35d, 0.3d));
}
}
} else { _ = J.M(self, N.play, ref S[942], "Idle", 0.2d);
}
} else { _ = J.M(self, N.play, ref S[943], "Jump_Idle", 0.15d, false, (J.T(J.Get(self, N.gliding, ref S[944])) ? 0.5d : 1d));
}
}
_ = J.Set(J.Get(self, N.model, ref S[951]), N.visible, ref S[952], !(((J.Gn(self, N.iframes, ref S[947]) > 0d) && (J.Gn(self, N.hurtT, ref S[949]) > 0d)) && ((Math.Floor((J.N(J.Get(G_80, N.time, ref S[950])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[953]), N.update, ref S[954], dt_77);
if (J.NN(out Val t103, J.Get(self, N.look, ref S[955]))) { _ = J.M(t103, N.update, ref S[956], dt_77, G_80); }
return default(Val);
}
public static Val Player_29_hurt(Val self, Val from_130, Val G_131) { if (((J.Gn(self, N.iframes, ref S[958]) > 0d) || J.T(J.Get(self, N.frozen, ref S[959])))) { return (Val)(false);
}
if ((J.T((J.NN(out Val t104, J.Get(G_131, N.charms, ref S[960])) ? J.M(t104, N.on, ref S[961], "halo") : default(Val))) && ((J.N(J.Get(G_131, N.time, ref S[964])) - J.N((J.NN(out Val t106, J.Get(G_131, N.haloT, ref S[965])) ? t106 : (Val)((-99d))))) > 30d))) { _ = J.Set(G_131, N.haloT, ref S[967], J.Get(G_131, N.time, ref S[966]));
_ = J.Set(self, N.iframes, ref S[968], 1.1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[969], J.X(J.Get(self, N.pos, ref S[970]), ref S[971]), (J.Yn(J.Get(self, N.pos, ref S[972]), ref S[973]) + 1d), J.Z(J.Get(self, N.pos, ref S[974]), ref S[975])), J.O(L4, 30d, 12101887d, 6d, 0.5d, 0.4d, true));
_ = J.M(J.Get(G_131, N.ui, ref S[976]), N.hint, ref S[977], "The Halo Charm turned the blow aside.", 2.5d);
return (Val)(false);
}
if (J.T((J.NN(out Val t107, J.Get(G_131, N.glim, ref S[978])) ? J.M(t107, N.shield, ref S[979]) : default(Val)))) { _ = J.Set(self, N.iframes, ref S[980], 1.4d);
double dx_135 = (J.Xn(J.Get(self, N.pos, ref S[981]), ref S[982]) - J.Xn(from_130, ref S[983]));
double dz_136 = (J.Zn(J.Get(self, N.pos, ref S[984]), ref S[985]) - J.Zn(from_130, ref S[986]));
double d_137 = (J.T(out double t108, Lib.Hypot(dx_135, dz_136)) ? t108 : 1d);
_ = J.M(J.Get(self, N.vel, ref S[987]), N.set, ref S[988], ((dx_135 / d_137) * 9d), 6d, ((dz_136 / d_137) * 9d));
_ = J.Set(self, N.grounded, ref S[989], false);
_ = J.Set(self, N.dodgeT, ref S[990], 0.14d);
return (Val)(false);
}
_ = J.Set(self, N.hp, ref S[992], (J.Gn(self, N.hp, ref S[991]) - 1d));
_ = J.Set(self, N.iframes, ref S[993], 1.1d);
_ = J.Set(self, N.hurtT, ref S[994], 1.1d);
_ = M_audio.sfx_20((Val)("hurt"), 1d);
_ = M_input.rumble_8(0.9d, 0.6d, 200d);
_ = J.M(G_131, N.shake, ref S[995], 0.5d);
double dx_132 = (J.Xn(J.Get(self, N.pos, ref S[996]), ref S[997]) - J.Xn(from_130, ref S[998]));
double dz_133 = (J.Zn(J.Get(self, N.pos, ref S[999]), ref S[1000]) - J.Zn(from_130, ref S[1001]));
double d_134 = (J.T(out double t109, Lib.Hypot(dx_132, dz_133)) ? t109 : 1d);
if (!J.T((J.NN(out Val t110, J.Get(G_131, N.charms, ref S[1002])) ? J.M(t110, N.on, ref S[1003], "horn") : default(Val)))) { _ = J.Set(J.Get(self, N.vel, ref S[1005]), N.x, ref S[1006], ((dx_132 / d_134) * 11d));
_ = J.Set(J.Get(self, N.vel, ref S[1008]), N.z, ref S[1009], ((dz_133 / d_134) * 11d));
_ = J.Set(J.Get(self, N.vel, ref S[1011]), N.y, ref S[1012], 7d);
_ = J.Set(self, N.grounded, ref S[1013], false);
_ = J.Set(self, N.dodgeT, ref S[1014], 0.18d);
}
_ = J.M(self, N.oneShot, ref S[1015], "Hit_A", 0.3d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[1016], J.X(J.Get(self, N.pos, ref S[1017]), ref S[1018]), (J.Yn(J.Get(self, N.pos, ref S[1019]), ref S[1020]) + 1d), J.Z(J.Get(self, N.pos, ref S[1021]), ref S[1022])), J.O(L5, 14d, 16738938d, 5d, 0.5d, 0.4d));
return (Val)(true);
}
}
}
