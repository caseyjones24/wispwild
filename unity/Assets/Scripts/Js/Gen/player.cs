// Written by unity/tools/translate from src/player.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_player {
static readonly Site[] S = new Site[1019];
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
public static Val Player_29_floorAt(Val self, Val x_44, Val z_45, Val y_46, Val G_47) { Val gy_48 = (Val)(Lib.Max(M_world.groundAt_137(J.N(x_44), J.N(z_45), J.N(y_46)), M_world.rampAt_148(J.N(x_44), J.N(z_45), J.N(y_46))));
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
public static Val Player_29_hangPose(Val self, Val dt_57, Val G_58, Val p8_2, Val p8_3, Val p8_4) { Val pitch_59 = J.Def(p8_2) ? p8_2 : (Val)(0d);
Val roll_60 = J.Def(p8_3) ? p8_3 : (Val)(0d);
Val anim_61 = J.Def(p8_4) ? p8_4 : (Val)("Jump_Idle");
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
if ((J.Gn(self, N.lockT, ref S[182]) <= 0d)) { _ = J.M(self, N.play, ref S[183], anim_61, 0.15d);
}
_ = J.Set(J.Get(self, N.model, ref S[190]), N.visible, ref S[191], !(((J.Gn(self, N.iframes, ref S[186]) > 0d) && (J.Gn(self, N.hurtT, ref S[188]) > 0d)) && ((Math.Floor((J.N(J.Get(G_58, N.time, ref S[189])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[192]), N.update, ref S[193], dt_57);
if (J.NN(out Val t18, J.Get(self, N.look, ref S[194]))) { _ = J.M(t18, N.update, ref S[195], dt_57, G_58); }
return default(Val);
}
public static Val Player_29_touchWall(Val self, Val nx_62, Val nz_63, Val r_64) { if (((!J.T(J.Get(self, N.grounded, ref S[196])) && (J.N(r_64) > 0.35d)) && (J.Yn(J.Get(self, N.vel, ref S[199]), ref S[200]) < 6d))) { _ = J.Set(self, N.wallN, ref S[201], J.O(L3, nx_62, nz_63));
_ = J.Set(self, N.wallT, ref S[202], 0.2d);
_ = J.Set(self, N.longJ, ref S[203], false);
}
return default(Val);
}
public static Val Player_29_poundLand(Val self, Val G_65, Val gy_66) { Val p_67 = J.Get(self, N.pos, ref S[204]);
double R_68 = (POUND_R_19 * (J.T((J.NN(out Val t19, J.Get(G_65, N.charms, ref S[205])) ? J.M(t19, N.on, ref S[206], "anvil") : default(Val))) ? 2d : 1d));
_ = J.Set(self, N.pound, ref S[207], 0d);
_ = J.Set(self, N.landT, ref S[208], 0.25d);
_ = J.Set(self, N.dodgeCd, ref S[209], 0.3d);
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_input.rumble_8(0.8d, 0.5d, 140d);
_ = J.M(G_65, N.shake, ref S[210], 0.4d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[211], J.X(p_67, ref S[212]), J.Add(gy_66, (Val)(0.1d)), J.Z(p_67, ref S[213])), J.O(L4, 26d, 15985360d, 7d, 0.5d, 0.45d, true));
if (J.T(J.Get(G_65, N.kilnMitts, ref S[214]))) { _ = J.M(J.Get(G_65, N.spells, ref S[215]), N.fireAt, ref S[216], J.M(v3_27, N.set, ref S[217], J.X(p_67, ref S[218]), J.Add(gy_66, (Val)(0.6d)), J.Z(p_67, ref S[219])), 2.6d, 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[220], J.X(p_67, ref S[221]), J.Add(gy_66, (Val)(0.2d)), J.Z(p_67, ref S[222])), J.O(L4, 30d, 16742954d, 6d, 0.6d, 0.6d, true));
}
if (J.T((J.NN(out Val t20, J.Get(G_65, N.charms, ref S[223])) ? J.M(t20, N.on, ref S[224], "lodec") : default(Val)))) { { Arr t21 = J.It(J.Get(G_65, N.gloomlings, ref S[225])); for (int it21 = 0; it21 < t21.n; it21++) { Val g_69 = t21.a[it21];
{ if (J.T(J.Get(g_69, N.dead, ref S[226]))) { continue;
}
double dx_70 = (J.Xn(p_67, ref S[227]) - J.Xn(J.Get(g_69, N.pos, ref S[228]), ref S[229]));
double dz_71 = (J.Zn(p_67, ref S[230]) - J.Zn(J.Get(g_69, N.pos, ref S[231]), ref S[232]));
double d_72 = Lib.Hypot(dx_70, dz_71);
if ((((d_72 < 10d) && (d_72 > (R_68 * 0.6d))) && (Math.Abs((J.Yn(J.Get(g_69, N.pos, ref S[235]), ref S[236]) - J.N(gy_66))) < 3d))) { double k_73 = ((d_72 - (R_68 * 0.5d)) / d_72);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[237], J.X(J.Get(g_69, N.pos, ref S[238]), ref S[239]), (J.Yn(J.Get(g_69, N.pos, ref S[240]), ref S[241]) + 0.8d), J.Z(J.Get(g_69, N.pos, ref S[242]), ref S[243])), J.O(L5, 8d, 10143999d, 3d, 0.4d, 0.35d));
_ = J.Set(J.Tmp(out Val t22, J.Get(g_69, N.pos, ref S[244])), N.x, ref S[246], (J.Xn(t22, ref S[245]) + (dx_70 * k_73)));
_ = J.Set(J.Tmp(out Val t23, J.Get(g_69, N.pos, ref S[247])), N.z, ref S[249], (J.Zn(t23, ref S[248]) + (dz_71 * k_73)));
}
} } }
}
{ Arr t24 = J.It(J.Get(G_65, N.gloomlings, ref S[250])); for (int it24 = 0; it24 < t24.n; it24++) { Val g_74 = t24.a[it24];
{ if (((!J.T(J.Get(g_74, N.dead, ref S[251])) && (Lib.Hypot((J.Xn(J.Get(g_74, N.pos, ref S[258]), ref S[259]) - J.Xn(p_67, ref S[260])), (J.Zn(J.Get(g_74, N.pos, ref S[261]), ref S[262]) - J.Zn(p_67, ref S[263]))) < R_68)) && (Math.Abs((J.Yn(J.Get(g_74, N.pos, ref S[266]), ref S[267]) - J.N(gy_66))) < 2.5d))) { if (J.In((Val)("flipped"), g_74)) { _ = J.Set(g_74, N.thrown, ref S[268], true);
}
_ = J.M(g_74, N.damage, ref S[269], 1d, p_67, G_65, 10d, true);
}
} } }
if (J.T((J.NN(out Val t25, J.Get(G_65, N.charms, ref S[270])) ? J.M(t25, N.on, ref S[271], "floe") : default(Val)))) { { Arr t26 = J.It(J.Get(G_65, N.gloomlings, ref S[272])); for (int it26 = 0; it26 < t26.n; it26++) { Val g_75 = t26.a[it26];
{ if ((J.T(J.Get(g_75, N.dead, ref S[273])) || J.T(J.Get(g_75, N.boss, ref S[274])))) { continue;
}
if (((Lib.Hypot((J.Xn(p_67, ref S[281]) - J.Xn(J.Get(g_75, N.pos, ref S[282]), ref S[283])), (J.Zn(p_67, ref S[284]) - J.Zn(J.Get(g_75, N.pos, ref S[285]), ref S[286]))) < (R_68 * 1.8d)) && (Math.Abs((J.Yn(J.Get(g_75, N.pos, ref S[289]), ref S[290]) - J.N(gy_66))) < 3d))) { _ = J.M(g_75, N.freeze, ref S[291], G_65);
}
} } }
}
{ Arr t27 = J.It((Val)J.A0().Add(J.Get(G_65, N.quests, ref S[292])).Add(J.Get(G_65, N.home, ref S[293])).Add(J.Get(G_65, N.missions, ref S[294])).AddAll((J.T(out Val t28, J.Get(G_65, N.extras, ref S[295])) ? t28 : J.A()))); for (int it27 = 0; it27 < t27.n; it27++) { Val m_76 = t27.a[it27];
{ if (J.NN(out Val t29, m_76) && J.NN(out Val t30, J.Get(t29, N.pound, ref S[296]))) { _ = J.CS(t30, t29, p_67, R_68); }
} } }
return default(Val);
}
public static Val Player_29_update(Val self, Val dt_77, Val input_78, Val camYaw_79, Val G_80) { Val p_81 = J.Get(self, N.pos, ref S[297]);
Val v_82 = J.Get(self, N.vel, ref S[298]);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[301]), N.position, ref S[302]), N.y, ref S[303], 0d);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[306]), N.rotation, ref S[307]), N.z, ref S[308], 0d);
_ = J.Set(self, N.iframes, ref S[310], (J.Gn(self, N.iframes, ref S[309]) - J.N(dt_77)));
_ = J.Set(self, N.dodgeCd, ref S[312], (J.Gn(self, N.dodgeCd, ref S[311]) - J.N(dt_77)));
_ = J.Set(self, N.lockT, ref S[314], (J.Gn(self, N.lockT, ref S[313]) - J.N(dt_77)));
_ = J.Set(self, N.hurtT, ref S[316], (J.Gn(self, N.hurtT, ref S[315]) - J.N(dt_77)));
_ = J.Set(self, N.landT, ref S[318], (J.N(J.Get(self, N.landT, ref S[317])) - J.N(dt_77)));
_ = J.Set(self, N.hopWin, ref S[320], ((J.T(out double t33, J.Gn(self, N.hopWin, ref S[319])) ? t33 : 0d) - J.N(dt_77)));
double mx_83 = J.Gn(input_78, N.moveX, ref S[321]);
double my_84 = J.Gn(input_78, N.moveY, ref S[322]);
if (J.T(J.Get(self, N.frozen, ref S[323]))) { _ = (mx_83 = (my_84 = 0d));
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
if ((J.T(J.Get(self, N.standingOn, ref S[324])) && J.T(J.Get(J.Get(self, N.standingOn, ref S[325]), N.solid, ref S[326])))) { _ = J.Set(p_81, N.x, ref S[330], (J.Xn(p_81, ref S[327]) + ((J.T(out double t34, J.Gn(J.Get(self, N.standingOn, ref S[328]), N.vx, ref S[329])) ? t34 : 0d) * J.N(dt_77))));
_ = J.Set(p_81, N.z, ref S[334], (J.Zn(p_81, ref S[331]) + ((J.T(out double t35, J.Gn(J.Get(self, N.standingOn, ref S[332]), N.vz, ref S[333])) ? t35 : 0d) * J.N(dt_77))));
}
if ((((((!J.T(J.Get(self, N.frozen, ref S[335])) && J.T(J.Get(J.Get(input_78, N.pressed, ref S[336]), N.dodge, ref S[337]))) && !J.T(J.Get(self, N.grounded, ref S[338]))) && (wl_92 < 0.001d)) && !J.T(J.Get(self, N.pound, ref S[339]))) && (J.N(J.Get(self, N.airT, ref S[341])) > 0.1d))) { _ = J.Set(self, N.pound, ref S[342], 1d);
_ = J.Set(self, N.poundT, ref S[343], 0.16d);
_ = J.Set(self, N.longJ, ref S[344], false);
_ = J.M(v_82, N.set, ref S[345], 0d, 0d, 0d);
_ = J.M(self, N.oneShot, ref S[346], "Jump_Idle", 0.2d, 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = J.Set(J.Get(input_78, N.pressed, ref S[348]), N.dodge, ref S[349], false);
}
if (J.T(J.Get(self, N.pound, ref S[350]))) { _ = J.Set(self, N.poundT, ref S[352], (J.Gn(self, N.poundT, ref S[351]) - J.N(dt_77)));
_ = J.Set(v_82, N.x, ref S[354], J.Set(v_82, N.z, ref S[353], 0d));
_ = J.Set(v_82, N.y, ref S[357], ((J.Gn(self, N.poundT, ref S[356]) > 0d) ? 0d : (-POUND_V_18)));
}
if ((((!J.T(J.Get(self, N.frozen, ref S[358])) && J.T(J.Get(J.Get(input_78, N.pressed, ref S[359]), N.dodge, ref S[360]))) && (J.Gn(self, N.dodgeCd, ref S[362]) <= 0d)) && (J.T(J.Get(self, N.grounded, ref S[363])) || ((J.T(out double t38, J.Gn(self, N.airDodges, ref S[366])) ? t38 : 0d) < (J.T(J.Get(G_80, N.sash, ref S[367])) ? 2d : 1d))))) { double dx_102 = ((wl_92 > 0.001d) ? wx_90 : Lib.Sin(J.Gn(self, N.yaw, ref S[368])));
double dzz_103 = ((wl_92 > 0.001d) ? wz_91 : Lib.Cos(J.Gn(self, N.yaw, ref S[369])));
_ = J.Set(v_82, N.x, ref S[371], ((dx_102 * DODGE_V_26) * (J.T(out double t39, J.Gn(G_80, N.dodgeMul, ref S[370])) ? t39 : 1d)));
_ = J.Set(v_82, N.z, ref S[373], ((dzz_103 * DODGE_V_26) * (J.T(out double t40, J.Gn(G_80, N.dodgeMul, ref S[372])) ? t40 : 1d)));
if (!J.T(J.Get(self, N.grounded, ref S[374]))) { _ = J.Set(v_82, N.y, ref S[376], Lib.Max(J.Yn(v_82, ref S[375]), 3.5d));
_ = J.Set(self, N.airDodged, ref S[377], true);
_ = J.Set(self, N.airDodges, ref S[379], ((J.T(out double t41, J.Gn(self, N.airDodges, ref S[378])) ? t41 : 0d) + 1d));
}
if (J.T((J.NN(out Val t42, J.Get(G_80, N.charms, ref S[380])) ? J.M(t42, N.on, ref S[381], "daub") : default(Val)))) { _ = J.M(J.Get(G_80, N.charms, ref S[382]), N.decoy, ref S[383], p_81);
}
_ = J.Set(self, N.yaw, ref S[384], Lib.Atan2(dx_102, dzz_103));
_ = J.Set(self, N.dodgeT, ref S[385], 0.3d);
_ = J.Set(self, N.dodgeCd, ref S[388], ((!J.T(J.Get(self, N.grounded, ref S[386])) && J.T(J.Get(G_80, N.sash, ref S[387]))) ? 0.32d : 0.65d));
_ = J.Set(self, N.iframes, ref S[390], Lib.Max(J.Gn(self, N.iframes, ref S[389]), 0.38d));
_ = J.M(self, N.oneShot, ref S[391], "Dodge_Forward", 0.34d, 1.5d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(J.M(J.M(p_81, N.clone, ref S[392]), N.setY, ref S[393], (J.Yn(p_81, ref S[394]) + 0.6d)), J.O(L5, 10d, 13625599d, 3d, 0.4d, 0.35d));
_ = J.Set(self, N.bowled, ref S[395], Lib.New_Set());
}
if ((((J.Gn(self, N.dodgeT, ref S[397]) > 0d) && J.T((J.NN(out Val t43, J.Get(G_80, N.charms, ref S[398])) ? J.M(t43, N.on, ref S[399], "wild") : default(Val)))) && (J.Set(self, N.trailT, ref S[403], ((J.T(out double t45, J.Gn(self, N.trailT, ref S[402])) ? t45 : 0d) - J.N(dt_77))) <= 0d))) { _ = J.Set(self, N.trailT, ref S[404], 0.07d);
_ = J.M(v3t_28, N.set, ref S[405], J.X(p_81, ref S[406]), (J.Yn(p_81, ref S[407]) + 0.5d), J.Z(p_81, ref S[408]));
_ = J.M(J.Get(G_80, N.spells, ref S[409]), N.fireAt, ref S[410], v3t_28, 0.9d, 1d);
_ = M_fx.spawn_19(v3t_28, J.O(L6, 0d, 3d, 0d), J.O(L7, 16742954d, 0.6d, 0.6d));
}
if (((J.Gn(self, N.dodgeT, ref S[412]) > 0d) && J.T((J.NN(out Val t46, J.Get(G_80, N.charms, ref S[413])) ? J.M(t46, N.on, ref S[414], "tumble") : default(Val))))) { { Arr t47 = J.It(J.Get(G_80, N.gloomlings, ref S[415])); for (int it47 = 0; it47 < t47.n; it47++) { Val g_104 = t47.a[it47];
{ if ((((!J.T(J.Get(g_104, N.dead, ref S[416])) && !J.T((J.NN(out Val t48, J.Get(self, N.bowled, ref S[417])) ? J.M(t48, N.has, ref S[418], g_104) : default(Val)))) && (Lib.Hypot((J.Xn(J.Get(g_104, N.pos, ref S[425]), ref S[426]) - J.Xn(p_81, ref S[427])), (J.Zn(J.Get(g_104, N.pos, ref S[428]), ref S[429]) - J.Zn(p_81, ref S[430]))) < 1.9d)) && (Math.Abs((J.Yn(J.Get(g_104, N.pos, ref S[434]), ref S[435]) - J.Yn(p_81, ref S[436]))) < 1.8d))) { if (J.NN(out Val t49, J.Get(self, N.bowled, ref S[437]))) { _ = J.M(t49, N.add, ref S[438], g_104); }
_ = J.M(g_104, N.damage, ref S[439], 1d, p_81, G_80, 9d, true);
}
} } }
}
_ = J.Set(self, N.dodgeT, ref S[441], (J.Gn(self, N.dodgeT, ref S[440]) - J.N(dt_77)));
if (((!J.T(J.Get(self, N.frozen, ref S[442])) && J.T((J.NN(out Val t50, J.Get(input_78, N.pressed, ref S[443])) ? J.Get(t50, N.run, ref S[444]) : default(Val)))) && (mag_85 > 0.2d))) { _ = J.Set(self, N.sprint, ref S[446], !J.T(J.Get(self, N.sprint, ref S[445])));
if (J.T(J.Get(self, N.sprint, ref S[447]))) { _ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[448], J.X(p_81, ref S[449]), (J.Yn(p_81, ref S[450]) + 0.2d), J.Z(p_81, ref S[451])), J.O(L4, 10d, 15985360d, 3d, 0.35d, 0.35d, true));
}
}
if ((mag_85 < 0.2d)) { _ = J.Set(self, N.stillT, ref S[453], J.Add((J.T(out Val t51, J.Get(self, N.stillT, ref S[452])) ? t51 : (Val)(0d)), dt_77));
} else { _ = J.Set(self, N.stillT, ref S[454], 0d);
}
if (((J.N(J.Get(self, N.stillT, ref S[456])) > 0.25d) || J.T(J.Get(self, N.frozen, ref S[457])))) { _ = J.Set(self, N.sprint, ref S[458], false);
}
_ = J.Set(self, N.sprintT, ref S[461], (J.T(J.Get(self, N.sprint, ref S[459])) ? J.Add((J.T(out Val t52, J.Get(self, N.sprintT, ref S[460])) ? t52 : (Val)(0d)), dt_77) : (Val)(0d)));
if ((J.Gn(self, N.flingV, ref S[463]) > 0d)) { _ = J.Set(self, N.flingV, ref S[466], (J.T(J.Get(self, N.grounded, ref S[464])) ? 0d : Lib.Max(0d, (J.Gn(self, N.flingV, ref S[465]) - (J.N(dt_77) * 0.6d)))));
}
double maxSp0_93 = (J.T(J.Get(self, N.longJ, ref S[467])) ? (LONG_V_14 * (J.T(out double t53, J.Gn(G_80, N.longMul, ref S[468])) ? t53 : 1d)) : (((J.T(J.Get(self, N.gliding, ref S[469])) ? (GLIDE_SPEED_21 * J.N((J.T(out Val t54, J.Get(G_80, N.glideSpeedMul, ref S[470])) ? t54 : (Val)(1d)))) : (((RUN_20 * (J.T(out double t55, J.Gn(G_80, N.runMul, ref S[471])) ? t55 : 1d)) * (J.T(out double t56, J.Gn(G_80, N.glimRun, ref S[472])) ? t56 : 1d)) * ((J.T(J.Get(self, N.sprint, ref S[473])) && J.T(J.Get(self, N.grounded, ref S[474]))) ? ((SPRINT_13 * (J.T(out double t57, J.Gn(G_80, N.sprintMul, ref S[475])) ? t57 : 1d)) * (1d + (J.T(J.Get(G_80, N.blades, ref S[476])) ? (Lib.Min(1d, (Lib.Max(0d, (J.N((J.T(out Val t58, J.Get(self, N.sprintT, ref S[477])) ? t58 : (Val)(0d))) - 1d)) / 1.5d)) * 0.25d) : 0d))) : (J.T(J.Get(self, N.sprint, ref S[478])) ? 1.2d : 1d)))) * (J.T(J.Get(self, N.wading, ref S[479])) ? 0.6d : 1d)) * (J.T(out double t59, J.Gn(G_80, N.sandMul, ref S[480])) ? t59 : 1d)));
double maxSp_94 = (((J.Gn(self, N.flingV, ref S[482]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[483]))) ? Lib.Max(maxSp0_93, J.Gn(self, N.flingV, ref S[484])) : maxSp0_93);
if (((J.Gn(self, N.cannonT, ref S[486]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[487])))) { _ = J.Set(self, N.cannonT, ref S[489], (J.Gn(self, N.cannonT, ref S[488]) - J.N(dt_77)));
}
if ((((J.Gn(self, N.dodgeT, ref S[491]) <= 0d) && !J.T(J.Get(self, N.pound, ref S[492]))) && !((J.Gn(self, N.cannonT, ref S[494]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[495]))))) { double acc_105 = (J.T(J.Get(self, N.grounded, ref S[496])) ? (70d * (J.NN(out Val t60, J.Get(G_80, N.slipK, ref S[497])) ? J.N(t60) : 1d)) : (J.T(J.Get(self, N.longJ, ref S[498])) ? 7d : ((J.Gn(self, N.flingV, ref S[500]) > 0d) ? 10d : (J.T(J.Get(self, N.gliding, ref S[501])) ? 30d : 26d))));
double tx_106 = ((wx_90 * mag_85) * maxSp_94);
double tz_107 = ((wz_91 * mag_85) * maxSp_94);
double ddx_108 = (tx_106 - J.Xn(v_82, ref S[502]));
double ddz_109 = (tz_107 - J.Zn(v_82, ref S[503]));
double dl_110 = Lib.Hypot(ddx_108, ddz_109);
double stepA_111 = ((((mag_85 > 0.01d) || J.T(J.Get(self, N.grounded, ref S[504]))) ? acc_105 : ((J.Gn(self, N.flingV, ref S[506]) > 0d) ? 1.5d : 6d)) * J.N(dt_77));
if ((dl_110 <= stepA_111)) { _ = J.Set(v_82, N.x, ref S[507], tx_106);
_ = J.Set(v_82, N.z, ref S[508], tz_107);
} else { _ = J.Set(v_82, N.x, ref S[510], (J.Xn(v_82, ref S[509]) + ((ddx_108 / dl_110) * stepA_111)));
_ = J.Set(v_82, N.z, ref S[512], (J.Zn(v_82, ref S[511]) + ((ddz_109 / dl_110) * stepA_111)));
}
if ((mag_85 > 0.05d)) { double d_112 = (Lib.Atan2(wx_90, wz_91) - J.Gn(self, N.yaw, ref S[513]));
_ = (d_112 = Lib.Atan2(Lib.Sin(d_112), Lib.Cos(d_112)));
_ = J.Set(self, N.yaw, ref S[516], (J.Gn(self, N.yaw, ref S[514]) + (d_112 * Lib.Min(1d, (J.N(dt_77) * (J.T(J.Get(self, N.grounded, ref S[515])) ? 16d : 9d))))));
}
}
if ((!J.T(J.Get(self, N.frozen, ref S[517])) && J.T(J.Get(J.Get(input_78, N.pressed, ref S[518]), N.jump, ref S[519])))) { _ = J.Set(self, N.jumpBuf, ref S[520], 0.13d);
}
_ = J.Set(self, N.jumpBuf, ref S[522], (J.Gn(self, N.jumpBuf, ref S[521]) - J.N(dt_77)));
_ = J.Set(self, N.coyote, ref S[524], (J.Gn(self, N.coyote, ref S[523]) - J.N(dt_77)));
_ = J.Set(self, N.wallT, ref S[526], (J.Gn(self, N.wallT, ref S[525]) - J.N(dt_77)));
if (((((J.Gn(self, N.jumpBuf, ref S[528]) > 0d) && (J.Gn(self, N.coyote, ref S[530]) > 0d)) && (J.Gn(self, N.dodgeT, ref S[532]) > 0d)) && J.T(J.Get(self, N.grounded, ref S[533])))) { double dx_113 = Lib.Sin(J.Gn(self, N.yaw, ref S[534]));
double dz_114 = Lib.Cos(J.Gn(self, N.yaw, ref S[535]));
_ = J.Set(v_82, N.x, ref S[537], ((dx_113 * LONG_V_14) * (J.T(out double t61, J.Gn(G_80, N.longMul, ref S[536])) ? t61 : 1d)));
_ = J.Set(v_82, N.z, ref S[539], ((dz_114 * LONG_V_14) * (J.T(out double t62, J.Gn(G_80, N.longMul, ref S[538])) ? t62 : 1d)));
_ = J.Set(v_82, N.y, ref S[540], LONG_UP_15);
_ = J.Set(self, N.dodgeT, ref S[541], 0d);
_ = J.Set(self, N.longJ, ref S[542], true);
_ = J.Set(self, N.launched, ref S[543], true);
_ = J.Set(self, N.jumpBuf, ref S[544], 0d);
_ = J.Set(self, N.coyote, ref S[545], 0d);
_ = J.Set(self, N.grounded, ref S[546], false);
_ = J.Set(self, N.standingOn, ref S[547], Val.Null);
_ = J.M(self, N.play, ref S[548], "Jump_Idle", 0.05d, true, 1d);
_ = J.Set(self, N.lockT, ref S[549], 0.3d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(p_81, J.O(L4, 14d, 16774096d, 3.5d, 0.4d, 0.34d, true));
} else if (((((((J.Gn(self, N.jumpBuf, ref S[551]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[552]))) && (J.Gn(self, N.wallT, ref S[554]) > 0d)) && (J.Gn(self, N.coyote, ref S[556]) <= 0d)) && !J.T(J.Get(self, N.frozen, ref S[557]))) && !J.T(J.Get(self, N.pound, ref S[558])))) { Val n_115 = J.Get(self, N.wallN, ref S[559]);
_ = J.Set(v_82, N.x, ref S[561], (J.Xn(n_115, ref S[560]) * KICK_OUT_17));
_ = J.Set(v_82, N.z, ref S[563], (J.Zn(n_115, ref S[562]) * KICK_OUT_17));
_ = J.Set(v_82, N.y, ref S[565], (KICK_UP_16 * (J.T(out double t63, J.Gn(G_80, N.kickMul, ref S[564])) ? t63 : 1d)));
_ = J.Set(self, N.yaw, ref S[568], Lib.Atan2(J.Xn(n_115, ref S[566]), J.Zn(n_115, ref S[567])));
_ = J.Set(self, N.wallT, ref S[569], 0d);
_ = J.Set(self, N.jumpBuf, ref S[570], 0d);
_ = J.Set(self, N.longJ, ref S[571], false);
_ = J.Set(self, N.airDodged, ref S[572], false);
_ = J.Set(self, N.airDodges, ref S[573], 0d);
_ = J.Set(self, N.launched, ref S[574], true);
_ = J.Set(self, N.kickT, ref S[575], 0.28d);
_ = J.Set(self, N.clingT, ref S[576], 0d);
_ = J.M(self, N.play, ref S[577], "Jump_Start", 0.05d, true, 1.8d);
_ = J.Set(self, N.lockT, ref S[578], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_input.rumble_8(0.2d, 0.2d, 60d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[579], (J.Xn(p_81, ref S[580]) - (J.Xn(n_115, ref S[581]) * 0.4d)), (J.Yn(p_81, ref S[582]) + 1d), (J.Zn(p_81, ref S[583]) - (J.Zn(n_115, ref S[584]) * 0.4d))), J.O(L5, 10d, 15985360d, 3d, 0.35d, 0.3d));
} else if (((J.Gn(self, N.jumpBuf, ref S[586]) > 0d) && (J.Gn(self, N.coyote, ref S[588]) > 0d))) { double ch_116 = J.Set(self, N.chainN, ref S[593], ((J.T(J.Get(G_80, N.slippers, ref S[589])) && (J.Gn(self, N.hopWin, ref S[591]) > 0d)) ? Lib.Min(2d, ((J.T(out double t64, J.Gn(self, N.chainN, ref S[592])) ? t64 : 0d) + 1d)) : 0d));
_ = J.Set(self, N.jumped, ref S[594], true);
_ = J.Set(v_82, N.y, ref S[598], (((JUMP_V_22 * (J.T(out double t65, J.Gn(G_80, N.glimJump, ref S[595])) ? t65 : 1d)) * (J.T((J.NN(out Val t66, J.Get(G_80, N.charms, ref S[596])) ? J.M(t66, N.on, ref S[597], "crown") : default(Val))) ? 1.12d : 1d)) * (1d + (ch_116 * 0.18d))));
_ = J.Set(self, N.jumpBuf, ref S[599], 0d);
_ = J.Set(self, N.coyote, ref S[600], 0d);
_ = J.Set(self, N.grounded, ref S[601], false);
_ = J.Set(self, N.standingOn, ref S[602], Val.Null);
if (J.T(ch_116)) { _ = M_fx.burst_22(J.M(v3_27, N.set, ref S[603], J.X(p_81, ref S[604]), (J.Yn(p_81, ref S[605]) + 0.2d), J.Z(p_81, ref S[606])), J.O(L4, (10d + (ch_116 * 8d)), 16765040d, (3d + ch_116), 0.45d, 0.34d, true));
_ = M_audio.sfx_20((Val)("chime"), 1d);
}
_ = J.M(self, N.play, ref S[607], "Jump_Start", 0.05d, true, 1.6d);
_ = J.Set(self, N.lockT, ref S[608], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_fx.burst_22(p_81, J.O(L4, 8d, 16774096d, 2.5d, 0.35d, 0.3d, true));
} else if ((((((((J.Gn(self, N.jumpBuf, ref S[610]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[611]))) && !J.T(J.Get(self, N.pound, ref S[612]))) && ((J.NN(out Val t69, J.Get(self, N.airJumps, ref S[616])) ? J.N(t69) : (J.T(J.Get(self, N.canDouble, ref S[617])) ? 1d : 0d)) > (J.T(out double t70, J.Gn(self, N.jumpsUsed, ref S[618])) ? t70 : 0d))) && (J.Gn(self, N.coyote, ref S[620]) <= 0d)) && (J.N(J.Get(self, N.airT, ref S[622])) > 0.08d)) && !J.T(J.Get(self, N.frozen, ref S[623])))) { _ = J.Set(v_82, N.y, ref S[624], 11.8d);
_ = J.Set(self, N.jumpBuf, ref S[625], 0d);
_ = J.Set(self, N.doubled, ref S[626], true);
_ = J.Set(self, N.jumpsUsed, ref S[628], ((J.T(out double t71, J.Gn(self, N.jumpsUsed, ref S[627])) ? t71 : 0d) + 1d));
_ = J.Set(self, N.launched, ref S[629], false);
_ = J.Set(self, N.gliding, ref S[630], false);
_ = J.M(self, N.play, ref S[631], "Jump_Start", 0.05d, true, 1.8d);
_ = J.Set(self, N.lockT, ref S[632], 0.14d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(p_81, J.O(L4, 16d, 16773320d, 4d, 0.45d, 0.35d, true));
}



if (((((!J.T(J.Get(J.Get(input_78, N.held, ref S[633]), N.jump, ref S[634])) && (J.Yn(v_82, ref S[636]) > 0d)) && !J.T(J.Get(self, N.grounded, ref S[637]))) && (J.N(J.Get(self, N.lift, ref S[639])) <= 0d)) && !J.T(J.Get(self, N.launched, ref S[640])))) { _ = J.Set(v_82, N.y, ref S[643], (J.Yn(v_82, ref S[641]) - (J.Yn(v_82, ref S[642]) * Lib.Min(1d, (J.N(dt_77) * 9d)))));
}
Val wasGliding_95 = J.Get(self, N.gliding, ref S[644]);
_ = J.Set(self, N.gliding, ref S[660], (J.T(out Val t72, (J.T(out Val t73, (J.T(out Val t74, (J.T(out Val t75, (J.T(out Val t76, (J.T(out Val t77, (J.T(out Val t78, (J.T(out Val t79, (J.T(out Val t80, (Val)(!J.T(J.Get(self, N.grounded, ref S[645])))) ? J.Get(self, N.canGlide, ref S[646]) : t80)) ? J.Get(J.Get(input_78, N.held, ref S[647]), N.jump, ref S[648]) : t79)) ? (Val)((J.Yn(v_82, ref S[650]) < 1d)) : t78)) ? (Val)((J.Gn(self, N.dodgeT, ref S[652]) <= 0d)) : t77)) ? (Val)(!J.T(J.Get(self, N.frozen, ref S[653]))) : t76)) ? (Val)((J.N(J.Get(self, N.airT, ref S[655])) > 0.12d)) : t75)) ? (Val)(!J.T(J.Get(self, N.pound, ref S[656]))) : t74)) ? (Val)(!J.T(J.Get(self, N.longJ, ref S[657]))) : t73)) ? (Val)(!(J.Gn(self, N.cannonT, ref S[659]) > 0d)) : t72));
if ((J.T(J.Get(self, N.gliding, ref S[661])) && !J.T(wasGliding_95))) { _ = M_audio.sfx_20((Val)("glide"), 1d);
}
if (!J.T(J.Get(self, N.grounded, ref S[662]))) { _ = J.Set(self, N.airT, ref S[664], J.Add(J.Get(self, N.airT, ref S[663]), dt_77));
if ((J.T(J.Get(self, N.gliding, ref S[665])) && (J.Yn(v_82, ref S[668]) <= ((-GLIDE_SINK_25) * J.N((J.T(out Val t82, J.Get(G_80, N.glideMul, ref S[669])) ? t82 : (Val)(1d))))))) { _ = J.Set(v_82, N.y, ref S[673], (J.Yn(v_82, ref S[670]) + ((((-GLIDE_SINK_25) * J.N((J.T(out Val t83, J.Get(G_80, N.glideMul, ref S[671])) ? t83 : (Val)(1d)))) - J.Yn(v_82, ref S[672])) * Lib.Min(1d, (J.N(dt_77) * 12d)))));
} else if (!J.T(J.Get(self, N.pound, ref S[674]))) { _ = J.Set(v_82, N.y, ref S[679], (J.Yn(v_82, ref S[675]) - ((((J.Yn(v_82, ref S[677]) > 0d) ? G_UP_23 : G_DOWN_24) * (J.T(out double t84, J.Gn(G_80, N.gravK, ref S[678])) ? t84 : 1d)) * J.N(dt_77))));
}

if ((J.N(J.Get(self, N.lift, ref S[681])) > 0d)) { _ = J.Set(v_82, N.y, ref S[685], (J.Yn(v_82, ref S[682]) + ((J.N(J.Get(self, N.lift, ref S[683])) - J.Yn(v_82, ref S[684])) * Lib.Min(1d, (J.N(dt_77) * 6d)))));
}
if ((J.Yn(v_82, ref S[687]) < (-45d))) { _ = J.Set(v_82, N.y, ref S[688], (-45d));
}
if ((J.Yn(v_82, ref S[690]) < 0d)) { _ = J.Set(self, N.launched, ref S[691], false);
}
}
_ = J.Set(self, N.lift, ref S[692], 0d);
_ = J.Set(p_81, N.x, ref S[695], (J.Xn(p_81, ref S[693]) + (J.Xn(v_82, ref S[694]) * J.N(dt_77))));
_ = J.Set(p_81, N.z, ref S[698], (J.Zn(p_81, ref S[696]) + (J.Zn(v_82, ref S[697]) * J.N(dt_77))));
_ = J.Set(p_81, N.y, ref S[701], (J.Yn(p_81, ref S[699]) + (J.Yn(v_82, ref S[700]) * J.N(dt_77))));
{ Arr t85 = J.It(M_world.colliders_146); for (int it85 = 0; it85 < t85.n; it85++) { Val c_117 = t85.a[it85];
{ if ((((J.Yn(p_81, ref S[704]) > J.N(J.Get(c_117, N.top, ref S[705]))) || J.T(J.Get(c_117, N.camOnly, ref S[706]))) || (J.Yn(p_81, ref S[709]) < J.N((J.NN(out Val t87, J.Get(c_117, N.bottom, ref S[710])) ? t87 : (Val)((-1000000000d))))))) { continue;
}
double dx_118 = (J.Xn(p_81, ref S[711]) - J.Xn(c_117, ref S[712]));
double dz_119 = (J.Zn(p_81, ref S[713]) - J.Zn(c_117, ref S[714]));
double rr_120 = (J.Gn(c_117, N.r, ref S[715]) + 0.45d);
double d2_121 = ((dx_118 * dx_118) + (dz_119 * dz_119));
if (((d2_121 < (rr_120 * rr_120)) && (d2_121 > 0.000001d))) { double d_122 = Math.Sqrt(d2_121);
_ = J.Set(p_81, N.x, ref S[717], (J.Xn(c_117, ref S[716]) + ((dx_118 / d_122) * rr_120)));
_ = J.Set(p_81, N.z, ref S[719], (J.Zn(c_117, ref S[718]) + ((dz_119 / d_122) * rr_120)));
_ = J.M(self, N.touchWall, ref S[720], (dx_118 / d_122), (dz_119 / d_122), J.Get(c_117, N.r, ref S[721]));
}
} } }
{ Arr t88 = J.It(J.Get(G_80, N.platforms, ref S[722])); for (int it88 = 0; it88 < t88.n; it88++) { Val c_123 = t88.a[it88];
{ if (((!J.T(J.Get(c_123, N.solid, ref S[723])) || (J.Yn(p_81, ref S[726]) > (J.N(J.Get(c_123, N.top, ref S[727])) - 0.45d))) || (J.Yn(p_81, ref S[730]) < J.N((J.NN(out Val t90, J.Get(c_123, N.bottom, ref S[731])) ? t90 : (Val)((-1000000000d))))))) { continue;
}
double dx_124 = (J.Xn(p_81, ref S[732]) - J.Xn(c_123, ref S[733]));
double dz_125 = (J.Zn(p_81, ref S[734]) - J.Zn(c_123, ref S[735]));
double rr_126 = (J.Gn(c_123, N.r, ref S[736]) + 0.4d);
double d2_127 = ((dx_124 * dx_124) + (dz_125 * dz_125));
if (((d2_127 < (rr_126 * rr_126)) && (d2_127 > 0.000001d))) { double d_128 = Math.Sqrt(d2_127);
_ = J.Set(p_81, N.x, ref S[738], (J.Xn(c_123, ref S[737]) + ((dx_124 / d_128) * rr_126)));
_ = J.Set(p_81, N.z, ref S[740], (J.Zn(c_123, ref S[739]) + ((dz_125 / d_128) * rr_126)));
_ = J.M(self, N.touchWall, ref S[741], (dx_124 / d_128), (dz_125 / d_128), J.Get(c_123, N.r, ref S[742]));
}
} } }
if (J.T(J.Get(self, N.grounded, ref S[743]))) { _ = J.Set(self, N.clingT, ref S[744], 0d);
} else if ((((((J.T(J.Get(G_80, N.bracers, ref S[745])) && (J.Gn(self, N.wallT, ref S[747]) > 0.15d)) && (J.Yn(v_82, ref S[749]) < (-1.5d))) && (J.N((J.T(out Val t92, J.Get(self, N.clingT, ref S[751])) ? t92 : (Val)(0d))) < 1.4d)) && !J.T(J.Get(self, N.pound, ref S[752]))) && !J.T(J.Get(self, N.gliding, ref S[753])))) { _ = J.Set(v_82, N.y, ref S[754], (-1.5d));
_ = J.Set(self, N.clingT, ref S[756], J.Add((J.T(out Val t93, J.Get(self, N.clingT, ref S[755])) ? t93 : (Val)(0d)), dt_77));
_ = J.Set(self, N.wallT, ref S[757], 0.2d);
if ((Lib.Random() < (J.N(dt_77) * 12d))) { _ = M_fx.spawn_19(p_81, J.O(L6, 0d, 1d, 0d), J.O(L7, 13152400d, 0.4d, 0.25d));
}
}

Val t94 = J.M(self, N.floorAt, ref S[758], J.X(p_81, ref S[759]), J.Z(p_81, ref S[760]), J.Y(p_81, ref S[761]), G_80);
Val gy_96 = J.Get(t94, N.gy, ref S[762]);
Val on_97 = J.Get(t94, N.on, ref S[763]);
Val wasGrounded_98 = J.Get(self, N.grounded, ref S[764]);
if (((((J.Yn(v_82, ref S[766]) <= 0d) && J.T(on_97)) && J.T(J.Get(on_97, N.bounce, ref S[767]))) && (J.Yn(p_81, ref S[769]) <= J.N(J.Add(gy_96, (Val)(0.001d)))))) { _ = J.Set(p_81, N.y, ref S[770], gy_96);
_ = J.Set(v_82, N.y, ref S[772], J.Get(on_97, N.bounce, ref S[771]));
if (J.T(J.Get(on_97, N.fling, ref S[773]))) { _ = J.Set(v_82, N.y, ref S[777], (J.Yn(v_82, ref S[774]) * J.N((J.T(out Val t95, J.Get(J.Get(on_97, N.fling, ref S[775]), N.up, ref S[776])) ? t95 : (Val)(1d)))));
_ = J.Set(v_82, N.x, ref S[780], J.X(J.Get(on_97, N.fling, ref S[778]), ref S[779]));
_ = J.Set(v_82, N.z, ref S[783], J.Z(J.Get(on_97, N.fling, ref S[781]), ref S[782]));
_ = J.Set(self, N.longJ, ref S[784], true);
_ = J.Set(self, N.yaw, ref S[789], Lib.Atan2(J.Xn(J.Get(on_97, N.fling, ref S[785]), ref S[786]), J.Zn(J.Get(on_97, N.fling, ref S[787]), ref S[788])));
}
_ = J.Set(self, N.doubled, ref S[790], false);
_ = J.Set(self, N.jumpsUsed, ref S[791], 0d);
_ = J.Set(self, N.grounded, ref S[792], false);
_ = J.Set(self, N.standingOn, ref S[793], Val.Null);
_ = J.Set(self, N.launched, ref S[794], true);
_ = J.Set(self, N.airDodged, ref S[795], false);
_ = J.Set(self, N.airDodges, ref S[796], 0d);
_ = J.Set(self, N.gustJumped, ref S[797], false);
_ = J.Set(self, N.airT, ref S[798], 0.2d);
_ = J.Set(self, N.coyote, ref S[799], 0d);
_ = J.Set(on_97, N.bounceT, ref S[800], 0.35d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[801], J.X(p_81, ref S[802]), J.Add(gy_96, (Val)(0.1d)), J.Z(p_81, ref S[803])), J.O(L4, 10d, 10217594d, 3d, 0.4d, 0.3d, true));
} else if (((J.Yn(v_82, ref S[805]) <= 0d) && ((J.Yn(p_81, ref S[807]) <= J.N(J.Add(gy_96, (Val)(0.001d)))) || (J.T(wasGrounded_98) && ((J.Yn(p_81, ref S[809]) - J.N(gy_96)) < 0.55d))))) { if (!J.T(wasGrounded_98)) { _ = J.Set(self, N.hopWin, ref S[811], (J.T(J.Get(self, N.jumped, ref S[810])) ? 0.22d : 0d));
_ = J.Set(self, N.jumped, ref S[812], false);
bool hard_129 = (J.Yn(v_82, ref S[814]) < (-16d));
if ((J.N(J.Get(self, N.airT, ref S[816])) > 0.25d)) { _ = M_audio.sfx_20((Val)("land"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[817], J.X(p_81, ref S[818]), J.Add(gy_96, (Val)(0.1d)), J.Z(p_81, ref S[819])), J.O(L4, (hard_129 ? 16d : 8d), 15985360d, (hard_129 ? 4d : 2.4d), 0.4d, 0.34d, true));
if (hard_129) { _ = M_input.rumble_8(0.5d, 0.3d, 90d);
_ = J.M(G_80, N.shake, ref S[820], 0.25d);
}
_ = J.Set(self, N.landT, ref S[821], 0.12d);
}
}
if (J.T(J.Get(self, N.pound, ref S[822]))) { _ = J.M(self, N.poundLand, ref S[823], G_80, gy_96);
_ = J.Set(self, N.spring, ref S[825], !!J.T(J.Get(G_80, N.springcap, ref S[824])));
}
_ = J.Set(self, N.longJ, ref S[826], false);
_ = J.Set(p_81, N.y, ref S[827], gy_96);
_ = J.Set(v_82, N.y, ref S[828], 0d);
_ = J.Set(self, N.grounded, ref S[829], true);
_ = J.Set(self, N.coyote, ref S[830], 0.12d);
_ = J.Set(self, N.steamHop, ref S[831], false);
_ = J.Set(self, N.airDodged, ref S[832], false);
_ = J.Set(self, N.airDodges, ref S[833], 0d);
_ = J.Set(self, N.doubled, ref S[834], false);
_ = J.Set(self, N.jumpsUsed, ref S[835], 0d);
_ = J.Set(self, N.gustJumped, ref S[836], false);
_ = J.Set(self, N.standingOn, ref S[837], on_97);
_ = J.Set(self, N.airT, ref S[838], 0d);
_ = J.Set(self, N.launched, ref S[839], false);
_ = J.Set(self, N.cannonT, ref S[840], 0d);
if ((J.T(on_97) && J.T(J.Get(on_97, N.vy, ref S[841])))) { _ = J.Set(p_81, N.y, ref S[843], J.Get(on_97, N.top, ref S[842]));
}
if (J.T(J.Get(self, N.spring, ref S[844]))) { _ = J.Set(self, N.spring, ref S[845], false);
_ = J.Set(v_82, N.y, ref S[846], 15d);
_ = J.Set(self, N.grounded, ref S[847], false);
_ = J.Set(self, N.standingOn, ref S[848], Val.Null);
_ = J.Set(self, N.launched, ref S[849], true);
_ = M_audio.sfx_20((Val)("pop"), 1d);
}
} else { if (J.T(wasGrounded_98)) { _ = J.Set(self, N.airT, ref S[850], 0d);
}
_ = J.Set(self, N.grounded, ref S[851], false);
_ = J.Set(self, N.standingOn, ref S[852], Val.Null);
}

_ = J.Set(self, N.wading, ref S[857], (J.T(out Val t96, J.Get(self, N.grounded, ref S[853])) ? (Val)(M_world.inWater_138(J.Xn(p_81, ref S[854]), J.Zn(p_81, ref S[855]), J.Yn(p_81, ref S[856]))) : t96));
if ((((J.T(J.Get(self, N.grounded, ref S[858])) && !J.T(J.Get(self, N.standingOn, ref S[859]))) && (J.Set(self, N.safeT, ref S[863], (J.Gn(self, N.safeT, ref S[862]) - J.N(dt_77))) <= 0d)) && (M_world.distToEdge_143(J.Xn(p_81, ref S[866]), J.Zn(p_81, ref S[867])) > 2.2d))) { _ = J.Set(self, N.safeT, ref S[868], 0.4d);
_ = J.M(J.Get(self, N.lastSafe, ref S[869]), N.copy, ref S[870], p_81);
}
_ = J.Set(J.Get(J.Get(self, N.root, ref S[874]), N.rotation, ref S[875]), N.y, ref S[876], J.Get(self, N.yaw, ref S[873]));
double sp_99 = Lib.Hypot(J.Xn(v_82, ref S[877]), J.Zn(v_82, ref S[878]));
double tilt_100 = (J.T(J.Get(self, N.gliding, ref S[879])) ? 0.5d : 0d);
_ = J.Set(J.Tmp(out Val t98, J.Get(J.Get(self, N.model, ref S[880]), N.rotation, ref S[881])), N.x, ref S[886], (J.Xn(t98, ref S[882]) + ((tilt_100 - J.Xn(J.Get(J.Get(self, N.model, ref S[883]), N.rotation, ref S[884]), ref S[885])) * Lib.Min(1d, (J.N(dt_77) * 8d)))));
_ = J.Set(J.Get(self, N.sail, ref S[889]), N.visible, ref S[890], J.Get(self, N.gliding, ref S[888]));
if (J.T(J.Get(self, N.gliding, ref S[891]))) { _ = J.Set(J.Get(J.Get(self, N.sail, ref S[894]), N.rotation, ref S[895]), N.x, ref S[896], (-1.1d));
_ = J.Set(J.Get(J.Get(self, N.sail, ref S[900]), N.scale, ref S[901]), N.x, ref S[902], (1d + (Lib.Sin((J.N(J.Get(G_80, N.time, ref S[899])) * 9d)) * 0.04d)));
if ((Lib.Random() < 0.5d)) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[903], (J.Xn(p_81, ref S[904]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(p_81, ref S[905]) + 1.6d), (J.Zn(p_81, ref S[906]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L6, 0d, 0.5d, 0d), J.O(L7, 10481663d, 0.5d, 0.22d));
}
}
double sq_101 = ((J.N(J.Get(self, N.landT, ref S[908])) > 0d) ? (1d - (J.N(J.Get(self, N.landT, ref S[909])) * 1.6d)) : 1d);
_ = J.M(J.Get(J.Get(self, N.model, ref S[910]), N.scale, ref S[911]), N.set, ref S[912], (M_hero.HERO_SCALE_9 / Math.Sqrt(sq_101)), (M_hero.HERO_SCALE_9 * sq_101), (M_hero.HERO_SCALE_9 / Math.Sqrt(sq_101)));
if ((J.Gn(self, N.lockT, ref S[914]) <= 0d)) { if (J.T(J.Get(self, N.grounded, ref S[915]))) { if ((sp_99 > 0.6d)) { if (((J.T(J.Get(self, N.sprint, ref S[916])) && (sp_99 > RUN_20)) && (Lib.Random() < (J.N(dt_77) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[917], (J.Xn(p_81, ref S[918]) - (Lib.Sin(J.Gn(self, N.yaw, ref S[919])) * 0.5d)), (J.Yn(p_81, ref S[920]) + 0.1d), (J.Zn(p_81, ref S[921]) - (Lib.Cos(J.Gn(self, N.yaw, ref S[922])) * 0.5d))), J.O(L6, 0d, 0.6d, 0d), J.O(L7, ((J.T(J.Get(G_80, N.blades, ref S[923])) && (J.N(J.Get(self, N.sprintT, ref S[925])) > 2.5d)) ? 12575990d : 15260864d), 0.45d, 0.35d));
}
_ = J.M(self, N.play, ref S[926], (J.T(J.Get(self, N.sprint, ref S[927])) ? "Running_B" : "Running_A"), 0.12d, false, (0.75d + ((Lib.Min(sp_99, (RUN_20 * 1.1d)) / RUN_20) * 0.55d)));
if ((J.Set(self, N.stepT, ref S[931], (J.Gn(self, N.stepT, ref S[930]) - (J.N(dt_77) * sp_99))) <= 0d)) { _ = J.Set(self, N.stepT, ref S[932], 2.6d);
_ = M_audio.sfx_20((Val)("step"), 1d);
if (J.T(J.Get(self, N.wading, ref S[933]))) { _ = M_fx.burst_22(p_81, J.O(L8, 5d, 12580095d, 2d, 0.4d, 0.3d, true, 1d));
} else { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[934], J.X(p_81, ref S[935]), (J.Yn(p_81, ref S[936]) + 0.1d), J.Z(p_81, ref S[937])), J.O(L6, 0d, 0.6d, 0d), J.O(L7, 14208952d, 0.35d, 0.3d));
}
}
} else { _ = J.M(self, N.play, ref S[938], "Idle", 0.2d);
}
} else { _ = J.M(self, N.play, ref S[939], "Jump_Idle", 0.15d, false, (J.T(J.Get(self, N.gliding, ref S[940])) ? 0.5d : 1d));
}
}
_ = J.Set(J.Get(self, N.model, ref S[947]), N.visible, ref S[948], !(((J.Gn(self, N.iframes, ref S[943]) > 0d) && (J.Gn(self, N.hurtT, ref S[945]) > 0d)) && ((Math.Floor((J.N(J.Get(G_80, N.time, ref S[946])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[949]), N.update, ref S[950], dt_77);
if (J.NN(out Val t103, J.Get(self, N.look, ref S[951]))) { _ = J.M(t103, N.update, ref S[952], dt_77, G_80); }
return default(Val);
}
public static Val Player_29_hurt(Val self, Val from_130, Val G_131) { if (((J.Gn(self, N.iframes, ref S[954]) > 0d) || J.T(J.Get(self, N.frozen, ref S[955])))) { return (Val)(false);
}
if ((J.T((J.NN(out Val t104, J.Get(G_131, N.charms, ref S[956])) ? J.M(t104, N.on, ref S[957], "halo") : default(Val))) && ((J.N(J.Get(G_131, N.time, ref S[960])) - J.N((J.NN(out Val t106, J.Get(G_131, N.haloT, ref S[961])) ? t106 : (Val)((-99d))))) > 30d))) { _ = J.Set(G_131, N.haloT, ref S[963], J.Get(G_131, N.time, ref S[962]));
_ = J.Set(self, N.iframes, ref S[964], 1.1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[965], J.X(J.Get(self, N.pos, ref S[966]), ref S[967]), (J.Yn(J.Get(self, N.pos, ref S[968]), ref S[969]) + 1d), J.Z(J.Get(self, N.pos, ref S[970]), ref S[971])), J.O(L4, 30d, 12101887d, 6d, 0.5d, 0.4d, true));
_ = J.M(J.Get(G_131, N.ui, ref S[972]), N.hint, ref S[973], "The Halo Charm turned the blow aside.", 2.5d);
return (Val)(false);
}
if (J.T((J.NN(out Val t107, J.Get(G_131, N.glim, ref S[974])) ? J.M(t107, N.shield, ref S[975]) : default(Val)))) { _ = J.Set(self, N.iframes, ref S[976], 1.4d);
double dx_135 = (J.Xn(J.Get(self, N.pos, ref S[977]), ref S[978]) - J.Xn(from_130, ref S[979]));
double dz_136 = (J.Zn(J.Get(self, N.pos, ref S[980]), ref S[981]) - J.Zn(from_130, ref S[982]));
double d_137 = (J.T(out double t108, Lib.Hypot(dx_135, dz_136)) ? t108 : 1d);
_ = J.M(J.Get(self, N.vel, ref S[983]), N.set, ref S[984], ((dx_135 / d_137) * 9d), 6d, ((dz_136 / d_137) * 9d));
_ = J.Set(self, N.grounded, ref S[985], false);
_ = J.Set(self, N.dodgeT, ref S[986], 0.14d);
return (Val)(false);
}
_ = J.Set(self, N.hp, ref S[988], (J.Gn(self, N.hp, ref S[987]) - 1d));
_ = J.Set(self, N.iframes, ref S[989], 1.1d);
_ = J.Set(self, N.hurtT, ref S[990], 1.1d);
_ = M_audio.sfx_20((Val)("hurt"), 1d);
_ = M_input.rumble_8(0.9d, 0.6d, 200d);
_ = J.M(G_131, N.shake, ref S[991], 0.5d);
double dx_132 = (J.Xn(J.Get(self, N.pos, ref S[992]), ref S[993]) - J.Xn(from_130, ref S[994]));
double dz_133 = (J.Zn(J.Get(self, N.pos, ref S[995]), ref S[996]) - J.Zn(from_130, ref S[997]));
double d_134 = (J.T(out double t109, Lib.Hypot(dx_132, dz_133)) ? t109 : 1d);
if (!J.T((J.NN(out Val t110, J.Get(G_131, N.charms, ref S[998])) ? J.M(t110, N.on, ref S[999], "horn") : default(Val)))) { _ = J.Set(J.Get(self, N.vel, ref S[1001]), N.x, ref S[1002], ((dx_132 / d_134) * 11d));
_ = J.Set(J.Get(self, N.vel, ref S[1004]), N.z, ref S[1005], ((dz_133 / d_134) * 11d));
_ = J.Set(J.Get(self, N.vel, ref S[1007]), N.y, ref S[1008], 7d);
_ = J.Set(self, N.grounded, ref S[1009], false);
_ = J.Set(self, N.dodgeT, ref S[1010], 0.18d);
}
_ = J.M(self, N.oneShot, ref S[1011], "Hit_A", 0.3d);
_ = M_fx.burst_22(J.M(v3_27, N.set, ref S[1012], J.X(J.Get(self, N.pos, ref S[1013]), ref S[1014]), (J.Yn(J.Get(self, N.pos, ref S[1015]), ref S[1016]) + 1d), J.Z(J.Get(self, N.pos, ref S[1017]), ref S[1018])), J.O(L5, 14d, 16738938d, 5d, 0.5d, 0.4d));
return (Val)(true);
}
}
}
