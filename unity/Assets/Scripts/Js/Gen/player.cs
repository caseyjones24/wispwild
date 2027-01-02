// Written by unity/tools/translate from src/player.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_player {
static readonly Site[] S = new Site[1121];
static readonly Lit L0 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite);
static readonly Lit L1 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite, N.side);
static readonly Lit L2 = new Lit(N.gy, N.on);
static readonly Lit L3 = new Lit(N.x, N.z);
static readonly Lit L4 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L6 = new Lit(N.x, N.y, N.z);
static readonly Lit L7 = new Lit(N.color, N.life, N.size);
static readonly Lit L8 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat, N.up);
public static double SPRINT_14;
public static double LONG_V_15;
public static double LONG_UP_16;
public static double KICK_UP_17;
public static double KICK_OUT_18;
public static double POUND_V_19;
public static double POUND_R_20;
public static double RUN_21;
public static double GLIDE_SPEED_22;
public static double JUMP_V_23;
public static double G_UP_24;
public static double G_DOWN_25;
public static double GLIDE_SINK_26;
public static double DODGE_V_27;
public static Val v3_28;
public static Val v3t_29;
public static readonly Cls Player_30 = new Cls("Player");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; SPRINT_14 = default(double); LONG_V_15 = default(double); LONG_UP_16 = default(double); KICK_UP_17 = default(double); KICK_OUT_18 = default(double); POUND_V_19 = default(double); POUND_R_20 = default(double); RUN_21 = default(double); GLIDE_SPEED_22 = default(double); JUMP_V_23 = default(double); G_UP_24 = default(double); G_DOWN_25 = default(double); GLIDE_SINK_26 = default(double); DODGE_V_27 = default(double); v3_28 = default(Val); v3t_29 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_hero.Init();
Main();
}
static Val Main() { Val self = default(Val);
SPRINT_14 = 1.5d;
LONG_V_15 = 15.5d;
LONG_UP_16 = 9.5d;
KICK_UP_17 = 12.6d;
KICK_OUT_18 = 8.5d;
POUND_V_19 = 40d;
POUND_R_20 = 3.4d;
RUN_21 = 8.4d;
GLIDE_SPEED_22 = 11d;
JUMP_V_23 = 13.4d;
G_UP_24 = 31d;
G_DOWN_25 = 44d;
GLIDE_SINK_26 = 2.3d;
DODGE_V_27 = 18d;
v3_28 = (Val)new Three.Vector3();
v3t_29 = (Val)new Three.Vector3();
Player_30.Setup(default(Val));
Player_30.ctor = (Fn)J.F1(Player_30_ctor).o;
Player_30.Method(N.play, J.F4(Player_30_play));
Player_30.Method(N.oneShot, J.F3(Player_30_oneShot));
Player_30.Method(N.facing, J.F0(Player_30_facing));
Player_30.Method(N.teleport, J.F2(Player_30_teleport));
Player_30.Method(N.floorAt, J.F4(Player_30_floorAt));
Player_30.Method(N.ridePose, J.F4(Player_30_ridePose));
Player_30.Method(N.hangPose, J.F5(Player_30_hangPose));
Player_30.Method(N.touchWall, J.F3(Player_30_touchWall));
Player_30.Method(N.poundLand, J.F2(Player_30_poundLand));
Player_30.Method(N.update, J.F4(Player_30_update));
Player_30.Method(N.hurt, J.F2(Player_30_hurt));
return default(Val);
}
public static Val Player_30_ctor(Val self, Val gltf_31) { _ = J.Set(self, N.root, ref S[0], (Val)new Three.Group());
_ = J.Set(self, N.model, ref S[2], J.Get(gltf_31, N.scene, ref S[1]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[3]), N.scale, ref S[4]), N.setScalar, ref S[5], M_hero.HERO_SCALE_9);
_ = J.M(J.Get(self, N.root, ref S[6]), N.add, ref S[7], J.Get(self, N.model, ref S[8]));
_ = J.Set(self, N.mixer, ref S[10], (Val)new Three.AnimationMixer(J.Get(self, N.model, ref S[9])));
_ = J.Set(self, N.actions, ref S[11], (Val)J.O0());
{ Arr t1 = J.It(J.Get(gltf_31, N.animations, ref S[12])); for (int it1 = 0; it1 < t1.n; it1++) { Val c_34 = t1.a[it1];
{ _ = J.SetK(J.Get(self, N.actions, ref S[17]), J.Get(c_34, N.name, ref S[14]), J.M(J.Get(self, N.mixer, ref S[15]), N.clipAction, ref S[16], c_34));
} } }
_ = J.Set(self, N.cur, ref S[18], Val.Null);
_ = J.M(self, N.play, ref S[19], "Idle", 0d);
Val sail_32 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.25d, 0.09d, 6d, 20d, Math.PI), (Val)new Three.MeshBasicMaterial(J.O(L0, 11203327d, true, 0.85d, Three.AdditiveBlending, false)));
_ = J.Set(J.Get(sail_32, N.position, ref S[21]), N.y, ref S[22], 1.75d);
_ = J.M(J.Get(sail_32, N.scale, ref S[23]), N.set, ref S[24], 1d, 0.55d, 1d);
_ = J.Set(sail_32, N.visible, ref S[25], false);
_ = J.M(J.Get(self, N.root, ref S[26]), N.add, ref S[27], sail_32);
_ = J.Set(self, N.sail, ref S[28], sail_32);
Val membrane_33 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(1.22d, 20d, 0d, Math.PI), (Val)new Three.MeshBasicMaterial(J.O(L1, 8382207d, true, 0.22d, Three.AdditiveBlending, false, Three.DoubleSide)));
_ = J.M(sail_32, N.add, ref S[29], membrane_33);
_ = J.Set(self, N.look, ref S[30], J.New((Val)M_hero.HeroLook_21, self));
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
public static Val Player_30_play(Val self, Val name_35, Val p2_1, Val p2_2, Val p2_3) { Val fade_36 = J.Def(p2_1) ? p2_1 : (Val)(0.15d);
Val once_37 = J.Def(p2_2) ? p2_2 : (Val)(false);
Val speed_38 = J.Def(p2_3) ? p2_3 : (Val)(1d);
Val a_39 = J.GetK(J.Get(self, N.actions, ref S[60]), name_35);
if ((!J.T(a_39) || J.Eq(J.Get(self, N.cur, ref S[61]), a_39))) { if (J.T(a_39)) { _ = J.Set(a_39, N.timeScale, ref S[62], speed_38);
}
return default(Val);
}
_ = J.M(a_39, N.reset, ref S[63]);
_ = J.Set(a_39, N.timeScale, ref S[64], speed_38);
_ = J.M(a_39, N.setLoop, ref S[65], (J.T(once_37) ? Three.LoopOnce : Three.LoopRepeat), double.PositiveInfinity);
_ = J.Set(a_39, N.clampWhenFinished, ref S[66], once_37);
if (J.T(J.Get(self, N.cur, ref S[67]))) { _ = J.M(a_39, N.crossFadeFrom, ref S[68], J.Get(self, N.cur, ref S[69]), fade_36, false);
}
_ = J.M(a_39, N.play, ref S[70]);
_ = J.Set(self, N.cur, ref S[71], a_39);
_ = J.Set(self, N.curName, ref S[72], name_35);
return default(Val);
}
public static Val Player_30_oneShot(Val self, Val name_40, Val time_41, Val p3_2) { Val speed_42 = J.Def(p3_2) ? p3_2 : (Val)(1d);
_ = J.M(self, N.play, ref S[73], name_40, 0.08d, true, speed_42);
_ = J.Set(self, N.lockT, ref S[74], time_41);
return default(Val);
}
public static Val Player_30_facing(Val self) { return J.M(v3_28, N.set, ref S[75], Lib.Sin(J.Gn(self, N.yaw, ref S[76])), 0d, Lib.Cos(J.Gn(self, N.yaw, ref S[77])));
}
public static Val Player_30_teleport(Val self, Val p_43, Val yaw_44) { _ = J.M(J.Get(self, N.pos, ref S[78]), N.copy, ref S[79], p_43);
_ = J.M(J.Get(self, N.vel, ref S[80]), N.set, ref S[81], 0d, 0d, 0d);
if (!J.Eq(yaw_44, default(Val))) { _ = J.Set(self, N.yaw, ref S[82], yaw_44);
}
_ = J.Set(self, N.grounded, ref S[83], false);
_ = J.M(J.Get(self, N.lastSafe, ref S[84]), N.copy, ref S[85], p_43);
return default(Val);
}
public static Val Player_30_floorAt(Val self, Val x_45, Val z_46, Val y_47, Val G_48) { Val gy_49 = (Val)(Lib.Max(M_world.groundAt_145(J.N(x_45), J.N(z_46), J.N(y_47)), M_world.rampAt_157(J.N(x_45), J.N(z_46), J.N(y_47))));
Val on_50 = Val.Null;
{ Arr t4 = J.It(Lib.Quick_near(J.Get(G_48, N.platforms, ref S[86]), J.Get(self, N.pos, ref S[87]), J.Get(G_48, N.time, ref S[88]))); for (int it4 = 0; it4 < t4.n; it4++) { Val p_51 = t4.a[it4];
{ if (!J.T(J.Get(p_51, N.solid, ref S[89]))) { continue;
}
double dx_52 = (J.N(x_45) - J.Xn(p_51, ref S[90]));
double dz_53 = (J.N(z_46) - J.Zn(p_51, ref S[91]));
if ((((((dx_52 * dx_52) + (dz_53 * dz_53)) < (J.Gn(p_51, N.r, ref S[94]) * J.Gn(p_51, N.r, ref S[95]))) && J.Le(J.Get(p_51, N.top, ref S[98]), J.Add(J.Add(y_47, (Val)(0.7d)), (Val)((Lib.Max(0d, J.N((J.T(out Val t6, J.Get(p_51, N.vy, ref S[99])) ? t6 : (Val)(0d)))) * 0.05d))))) && J.Gt(J.Get(p_51, N.top, ref S[101]), gy_49))) { _ = (gy_49 = J.Get(p_51, N.top, ref S[102]));
_ = (on_50 = p_51);
}
} } }
return J.O(L2, gy_49, on_50);
}
public static Val Player_30_ridePose(Val self, Val dt_54, Val G_55, Val p7_2, Val p7_3) { Val roll_56 = J.Def(p7_2) ? p7_2 : (Val)(0d);
Val pitch_57 = J.Def(p7_3) ? p7_3 : (Val)(0d);
_ = J.Set(self, N.iframes, ref S[104], (J.Gn(self, N.iframes, ref S[103]) - J.N(dt_54)));
_ = J.Set(self, N.lockT, ref S[106], (J.Gn(self, N.lockT, ref S[105]) - J.N(dt_54)));
_ = J.Set(self, N.hurtT, ref S[108], (J.Gn(self, N.hurtT, ref S[107]) - J.N(dt_54)));
_ = J.Set(self, N.gliding, ref S[109], false);
_ = J.Set(J.Get(self, N.sail, ref S[111]), N.visible, ref S[112], false);
_ = J.Set(J.Get(J.Get(self, N.root, ref S[116]), N.rotation, ref S[117]), N.y, ref S[118], J.Get(self, N.yaw, ref S[115]));
_ = J.Set(J.Get(J.Get(self, N.model, ref S[121]), N.rotation, ref S[122]), N.x, ref S[123], ((-J.N(pitch_57)) * 0.8d));
_ = J.Set(J.Get(J.Get(self, N.model, ref S[126]), N.rotation, ref S[127]), N.z, ref S[128], (-J.N(roll_56)));
_ = J.M(J.Get(J.Get(self, N.model, ref S[129]), N.position, ref S[130]), N.set, ref S[131], 0d, (-0.5d), 0d);
_ = J.Set(self, N.swimming, ref S[132], false);
_ = J.Set(self, N.swimK, ref S[134], J.Set(self, N.treadK, ref S[133], 0d));
_ = J.M(J.Get(J.Get(self, N.model, ref S[135]), N.scale, ref S[136]), N.setScalar, ref S[137], M_hero.HERO_SCALE_9);
if ((J.Gn(self, N.lockT, ref S[139]) <= 0d)) { _ = J.M(self, N.play, ref S[140], "Sit_Chair_Idle", 0.2d);
}
_ = J.Set(J.Get(self, N.model, ref S[147]), N.visible, ref S[148], !(((J.Gn(self, N.iframes, ref S[143]) > 0d) && (J.Gn(self, N.hurtT, ref S[145]) > 0d)) && ((Math.Floor((J.N(J.Get(G_55, N.time, ref S[146])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[149]), N.update, ref S[150], dt_54);
if (J.NN(out Val t12, J.Get(self, N.look, ref S[151]))) { _ = J.M(t12, N.update, ref S[152], dt_54, G_55); }
return default(Val);
}
public static Val Player_30_hangPose(Val self, Val dt_58, Val G_59, Val p8_2, Val p8_3, Val p8_4) { Val pitch_60 = J.Def(p8_2) ? p8_2 : (Val)(0d);
Val roll_61 = J.Def(p8_3) ? p8_3 : (Val)(0d);
Val anim_62 = J.Def(p8_4) ? p8_4 : (Val)("Jump_Idle");
_ = J.Set(self, N.iframes, ref S[154], (J.Gn(self, N.iframes, ref S[153]) - J.N(dt_58)));
_ = J.Set(self, N.lockT, ref S[156], (J.Gn(self, N.lockT, ref S[155]) - J.N(dt_58)));
_ = J.Set(self, N.hurtT, ref S[158], (J.Gn(self, N.hurtT, ref S[157]) - J.N(dt_58)));
_ = J.Set(self, N.dodgeCd, ref S[160], (J.Gn(self, N.dodgeCd, ref S[159]) - J.N(dt_58)));
_ = J.Set(self, N.gliding, ref S[161], false);
_ = J.Set(J.Get(self, N.sail, ref S[163]), N.visible, ref S[164], false);
_ = J.Set(self, N.grounded, ref S[165], false);
_ = J.Set(self, N.standingOn, ref S[166], Val.Null);
_ = J.Set(J.Get(J.Get(self, N.root, ref S[170]), N.rotation, ref S[171]), N.y, ref S[172], J.Get(self, N.yaw, ref S[169]));
_ = J.M(J.Get(J.Get(self, N.model, ref S[173]), N.rotation, ref S[174]), N.set, ref S[175], pitch_60, 0d, roll_61);
_ = J.M(J.Get(J.Get(self, N.model, ref S[176]), N.position, ref S[177]), N.set, ref S[178], 0d, 0d, 0d);
_ = J.Set(self, N.swimming, ref S[179], false);
_ = J.Set(self, N.swimK, ref S[181], J.Set(self, N.treadK, ref S[180], 0d));
_ = J.M(J.Get(J.Get(self, N.model, ref S[182]), N.scale, ref S[183]), N.setScalar, ref S[184], M_hero.HERO_SCALE_9);
if ((J.Gn(self, N.lockT, ref S[186]) <= 0d)) { _ = J.M(self, N.play, ref S[187], anim_62, 0.15d);
}
_ = J.Set(J.Get(self, N.model, ref S[194]), N.visible, ref S[195], !(((J.Gn(self, N.iframes, ref S[190]) > 0d) && (J.Gn(self, N.hurtT, ref S[192]) > 0d)) && ((Math.Floor((J.N(J.Get(G_59, N.time, ref S[193])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[196]), N.update, ref S[197], dt_58);
if (J.NN(out Val t16, J.Get(self, N.look, ref S[198]))) { _ = J.M(t16, N.update, ref S[199], dt_58, G_59); }
return default(Val);
}
public static Val Player_30_touchWall(Val self, Val nx_63, Val nz_64, Val r_65) { if (((!J.T(J.Get(self, N.grounded, ref S[200])) && (J.N(r_65) > 0.35d)) && (J.Yn(J.Get(self, N.vel, ref S[203]), ref S[204]) < 6d))) { _ = J.Set(self, N.wallN, ref S[205], J.O(L3, nx_63, nz_64));
_ = J.Set(self, N.wallT, ref S[206], 0.2d);
_ = J.Set(self, N.longJ, ref S[207], false);
}
return default(Val);
}
public static Val Player_30_poundLand(Val self, Val G_66, Val gy_67) { Val p_68 = J.Get(self, N.pos, ref S[208]);
double R_69 = (POUND_R_20 * (J.T((J.NN(out Val t17, J.Get(G_66, N.charms, ref S[209])) ? J.M(t17, N.on, ref S[210], "anvil") : default(Val))) ? 2d : 1d));
_ = J.Set(self, N.pound, ref S[211], 0d);
_ = J.Set(self, N.landT, ref S[212], 0.25d);
_ = J.Set(self, N.dodgeCd, ref S[213], 0.3d);
_ = M_audio.sfx_20((Val)("land"), default(Val));
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = M_input.rumble_8(0.8d, 0.5d, 140d);
_ = J.M(G_66, N.shake, ref S[214], 0.4d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[215], J.X(p_68, ref S[216]), J.Add(gy_67, (Val)(0.1d)), J.Z(p_68, ref S[217])), J.O(L4, 26d, 15985360d, 7d, 0.5d, 0.45d, true));
if (J.T(J.Get(G_66, N.kilnMitts, ref S[218]))) { _ = J.M(J.Get(G_66, N.spells, ref S[219]), N.fireAt, ref S[220], J.M(v3_28, N.set, ref S[221], J.X(p_68, ref S[222]), J.Add(gy_67, (Val)(0.6d)), J.Z(p_68, ref S[223])), 2.6d, 1d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[224], J.X(p_68, ref S[225]), J.Add(gy_67, (Val)(0.2d)), J.Z(p_68, ref S[226])), J.O(L4, 30d, 16742954d, 6d, 0.6d, 0.6d, true));
}
if (J.T((J.NN(out Val t18, J.Get(G_66, N.charms, ref S[227])) ? J.M(t18, N.on, ref S[228], "lodec") : default(Val)))) { { Arr t19 = J.It(J.Get(G_66, N.gloomlings, ref S[229])); for (int it19 = 0; it19 < t19.n; it19++) { Val g_70 = t19.a[it19];
{ if (J.T(J.Get(g_70, N.dead, ref S[230]))) { continue;
}
double dx_71 = (J.Xn(p_68, ref S[231]) - J.Xn(J.Get(g_70, N.pos, ref S[232]), ref S[233]));
double dz_72 = (J.Zn(p_68, ref S[234]) - J.Zn(J.Get(g_70, N.pos, ref S[235]), ref S[236]));
double d_73 = Lib.Hypot(dx_71, dz_72);
if ((((d_73 < 10d) && (d_73 > (R_69 * 0.6d))) && (Math.Abs((J.Yn(J.Get(g_70, N.pos, ref S[239]), ref S[240]) - J.N(gy_67))) < 3d))) { double k_74 = ((d_73 - (R_69 * 0.5d)) / d_73);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[241], J.X(J.Get(g_70, N.pos, ref S[242]), ref S[243]), (J.Yn(J.Get(g_70, N.pos, ref S[244]), ref S[245]) + 0.8d), J.Z(J.Get(g_70, N.pos, ref S[246]), ref S[247])), J.O(L5, 8d, 10143999d, 3d, 0.4d, 0.35d));
_ = J.Set(J.Tmp(out Val t20, J.Get(g_70, N.pos, ref S[248])), N.x, ref S[250], (J.Xn(t20, ref S[249]) + (dx_71 * k_74)));
_ = J.Set(J.Tmp(out Val t21, J.Get(g_70, N.pos, ref S[251])), N.z, ref S[253], (J.Zn(t21, ref S[252]) + (dz_72 * k_74)));
}
} } }
}
{ Arr t22 = J.It(J.Get(G_66, N.gloomlings, ref S[254])); for (int it22 = 0; it22 < t22.n; it22++) { Val g_75 = t22.a[it22];
{ if (((!J.T(J.Get(g_75, N.dead, ref S[255])) && (Lib.Hypot((J.Xn(J.Get(g_75, N.pos, ref S[262]), ref S[263]) - J.Xn(p_68, ref S[264])), (J.Zn(J.Get(g_75, N.pos, ref S[265]), ref S[266]) - J.Zn(p_68, ref S[267]))) < R_69)) && (Math.Abs((J.Yn(J.Get(g_75, N.pos, ref S[270]), ref S[271]) - J.N(gy_67))) < 2.5d))) { _ = J.M(g_75, N.damage, ref S[272], 2d, p_68, G_66, 10d, true);
}
} } }
{ Val b_76 = (J.NN(out Val t23, J.Get(G_66, N.fight, ref S[273])) ? J.Get(t23, N.boss, ref S[274]) : default(Val));
if (((J.T(b_76) && (Lib.Hypot((J.Xn(J.M(b_76, N.centre, ref S[282]), ref S[283]) - J.Xn(p_68, ref S[284])), (J.Zn(J.M(b_76, N.centre, ref S[285]), ref S[286]) - J.Zn(p_68, ref S[287]))) < (R_69 + (J.N(J.Get(b_76, N.wide, ref S[288])) * 0.6d)))) && !J.T(J.Get(b_76, N.open, ref S[289])))) { _ = J.M(b_76, N.struck, ref S[290], 2d, J.M(v3t_29, N.copy, ref S[291], J.M(b_76, N.centre, ref S[292])));
}
}
if (J.T((J.NN(out Val t24, J.Get(G_66, N.charms, ref S[293])) ? J.M(t24, N.on, ref S[294], "floe") : default(Val)))) { { Arr t25 = J.It(J.Get(G_66, N.gloomlings, ref S[295])); for (int it25 = 0; it25 < t25.n; it25++) { Val g_77 = t25.a[it25];
{ if ((J.T(J.Get(g_77, N.dead, ref S[296])) || J.T(J.Get(g_77, N.boss, ref S[297])))) { continue;
}
if (((Lib.Hypot((J.Xn(p_68, ref S[304]) - J.Xn(J.Get(g_77, N.pos, ref S[305]), ref S[306])), (J.Zn(p_68, ref S[307]) - J.Zn(J.Get(g_77, N.pos, ref S[308]), ref S[309]))) < (R_69 * 1.8d)) && (Math.Abs((J.Yn(J.Get(g_77, N.pos, ref S[312]), ref S[313]) - J.N(gy_67))) < 3d))) { _ = J.M(g_77, N.freeze, ref S[314], G_66);
}
} } }
}
{ Arr t26 = J.It((Val)J.A0().Add(J.Get(G_66, N.quests, ref S[315])).Add(J.Get(G_66, N.home, ref S[316])).Add(J.Get(G_66, N.missions, ref S[317])).AddAll((J.T(out Val t27, J.Get(G_66, N.extras, ref S[318])) ? t27 : J.A()))); for (int it26 = 0; it26 < t26.n; it26++) { Val m_78 = t26.a[it26];
{ if (J.NN(out Val t28, m_78) && J.NN(out Val t29, J.Get(t28, N.pound, ref S[319]))) { _ = J.CS(t29, t28, p_68, R_69); }
} } }
return default(Val);
}
public static Val Player_30_update(Val self, Val dt_79, Val input_80, Val camYaw_81, Val G_82) { Val p_83 = J.Get(self, N.pos, ref S[320]);
Val v_84 = J.Get(self, N.vel, ref S[321]);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[324]), N.position, ref S[325]), N.y, ref S[326], 0d);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[329]), N.rotation, ref S[330]), N.z, ref S[331], 0d);
_ = J.Set(self, N.iframes, ref S[333], (J.Gn(self, N.iframes, ref S[332]) - J.N(dt_79)));
_ = J.Set(self, N.dodgeCd, ref S[335], (J.Gn(self, N.dodgeCd, ref S[334]) - J.N(dt_79)));
_ = J.Set(self, N.lockT, ref S[337], (J.Gn(self, N.lockT, ref S[336]) - J.N(dt_79)));
_ = J.Set(self, N.hurtT, ref S[339], (J.Gn(self, N.hurtT, ref S[338]) - J.N(dt_79)));
_ = J.Set(self, N.landT, ref S[341], (J.N(J.Get(self, N.landT, ref S[340])) - J.N(dt_79)));
_ = J.Set(self, N.hopWin, ref S[343], ((J.T(out double t32, J.Gn(self, N.hopWin, ref S[342])) ? t32 : 0d) - J.N(dt_79)));
double mx_85 = J.Gn(input_80, N.moveX, ref S[344]);
double my_86 = J.Gn(input_80, N.moveY, ref S[345]);
if (J.T(J.Get(self, N.frozen, ref S[346]))) { _ = (mx_85 = (my_86 = 0d));
}
double mag_87 = Lib.Min(1d, Lib.Hypot(mx_85, my_86));
double fx_88 = (-Lib.Sin(J.N(camYaw_81)));
double fz_89 = (-Lib.Cos(J.N(camYaw_81)));
double rx_90 = Lib.Cos(J.N(camYaw_81));
double rz_91 = (-Lib.Sin(J.N(camYaw_81)));
double wx_92 = ((fx_88 * (-my_86)) + (rx_90 * mx_85));
double wz_93 = ((fz_89 * (-my_86)) + (rz_91 * mx_85));
double wl_94 = Lib.Hypot(wx_92, wz_93);
if ((wl_94 > 0.001d)) { _ = (wx_92 = (wx_92 / wl_94));
_ = (wz_93 = (wz_93 / wl_94));
}
if ((J.T(J.Get(self, N.standingOn, ref S[347])) && J.T(J.Get(J.Get(self, N.standingOn, ref S[348]), N.solid, ref S[349])))) { _ = J.Set(p_83, N.x, ref S[353], (J.Xn(p_83, ref S[350]) + (J.N((J.T(out Val t33, J.Get(J.Get(self, N.standingOn, ref S[351]), N.vx, ref S[352])) ? t33 : (Val)(0d))) * J.N(dt_79))));
_ = J.Set(p_83, N.z, ref S[357], (J.Zn(p_83, ref S[354]) + ((J.T(out double t34, J.Gn(J.Get(self, N.standingOn, ref S[355]), N.vz, ref S[356])) ? t34 : 0d) * J.N(dt_79))));
}
if ((((((!J.T(J.Get(self, N.frozen, ref S[358])) && J.T(J.Get(J.Get(input_80, N.pressed, ref S[359]), N.dodge, ref S[360]))) && !J.T(J.Get(self, N.grounded, ref S[361]))) && (wl_94 < 0.001d)) && !J.T(J.Get(self, N.pound, ref S[362]))) && (J.N(J.Get(self, N.airT, ref S[364])) > 0.1d))) { _ = J.Set(self, N.pound, ref S[365], 1d);
_ = J.Set(self, N.poundT, ref S[366], 0.16d);
_ = J.Set(self, N.longJ, ref S[367], false);
_ = J.M(v_84, N.set, ref S[368], 0d, 0d, 0d);
_ = J.M(self, N.oneShot, ref S[369], "Jump_Idle", 0.2d, 1d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = J.Set(J.Get(input_80, N.pressed, ref S[371]), N.dodge, ref S[372], false);
}
if (J.T(J.Get(self, N.pound, ref S[373]))) { _ = J.Set(self, N.poundT, ref S[375], (J.Gn(self, N.poundT, ref S[374]) - J.N(dt_79)));
_ = J.Set(v_84, N.x, ref S[377], J.Set(v_84, N.z, ref S[376], 0d));
_ = J.Set(v_84, N.y, ref S[380], ((J.Gn(self, N.poundT, ref S[379]) > 0d) ? 0d : (-POUND_V_19)));
}
if ((((!J.T(J.Get(self, N.frozen, ref S[381])) && J.T(J.Get(J.Get(input_80, N.pressed, ref S[382]), N.dodge, ref S[383]))) && (J.Gn(self, N.dodgeCd, ref S[385]) <= 0d)) && (J.T(J.Get(self, N.grounded, ref S[386])) || ((J.T(out double t37, J.Gn(self, N.airDodges, ref S[389])) ? t37 : 0d) < (J.T(J.Get(G_82, N.sash, ref S[390])) ? 2d : 1d))))) { double dx_104 = ((wl_94 > 0.001d) ? wx_92 : Lib.Sin(J.Gn(self, N.yaw, ref S[391])));
double dzz_105 = ((wl_94 > 0.001d) ? wz_93 : Lib.Cos(J.Gn(self, N.yaw, ref S[392])));
_ = J.Set(v_84, N.x, ref S[394], ((dx_104 * DODGE_V_27) * (J.T(out double t38, J.Gn(G_82, N.dodgeMul, ref S[393])) ? t38 : 1d)));
_ = J.Set(v_84, N.z, ref S[396], ((dzz_105 * DODGE_V_27) * (J.T(out double t39, J.Gn(G_82, N.dodgeMul, ref S[395])) ? t39 : 1d)));
if (!J.T(J.Get(self, N.grounded, ref S[397]))) { _ = J.Set(v_84, N.y, ref S[399], Lib.Max(J.Yn(v_84, ref S[398]), 3.5d));
_ = J.Set(self, N.airDodged, ref S[400], true);
_ = J.Set(self, N.airDodges, ref S[402], ((J.T(out double t40, J.Gn(self, N.airDodges, ref S[401])) ? t40 : 0d) + 1d));
}
if (J.T((J.NN(out Val t41, J.Get(G_82, N.charms, ref S[403])) ? J.M(t41, N.on, ref S[404], "daub") : default(Val)))) { _ = J.M(J.Get(G_82, N.charms, ref S[405]), N.decoy, ref S[406], p_83);
}
_ = J.Set(self, N.yaw, ref S[407], Lib.Atan2(dx_104, dzz_105));
_ = J.Set(self, N.dodgeT, ref S[408], 0.3d);
_ = J.Set(self, N.dodgeCd, ref S[411], ((!J.T(J.Get(self, N.grounded, ref S[409])) && J.T(J.Get(G_82, N.sash, ref S[410]))) ? 0.32d : 0.65d));
_ = J.Set(self, N.iframes, ref S[413], Lib.Max(J.Gn(self, N.iframes, ref S[412]), 0.38d));
_ = J.M(self, N.oneShot, ref S[414], "Dodge_Forward", 0.34d, 1.5d);
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = M_fx.burst_22(J.M(J.M(p_83, N.clone, ref S[415]), N.setY, ref S[416], (J.Yn(p_83, ref S[417]) + 0.6d)), J.O(L5, 10d, 13625599d, 3d, 0.4d, 0.35d));
_ = J.Set(self, N.bowled, ref S[418], Lib.New_Set());
}
if ((((J.Gn(self, N.dodgeT, ref S[420]) > 0d) && J.T((J.NN(out Val t42, J.Get(G_82, N.charms, ref S[421])) ? J.M(t42, N.on, ref S[422], "wild") : default(Val)))) && (J.Set(self, N.trailT, ref S[426], ((J.T(out double t44, J.Gn(self, N.trailT, ref S[425])) ? t44 : 0d) - J.N(dt_79))) <= 0d))) { _ = J.Set(self, N.trailT, ref S[427], 0.07d);
_ = J.M(v3t_29, N.set, ref S[428], J.X(p_83, ref S[429]), (J.Yn(p_83, ref S[430]) + 0.5d), J.Z(p_83, ref S[431]));
_ = J.M(J.Get(G_82, N.spells, ref S[432]), N.fireAt, ref S[433], v3t_29, 0.9d, 1d);
_ = M_fx.spawn_19(v3t_29, J.O(L6, 0d, 3d, 0d), J.O(L7, 16742954d, 0.6d, 0.6d));
}
if (((J.Gn(self, N.dodgeT, ref S[435]) > 0d) && J.T((J.NN(out Val t45, J.Get(G_82, N.charms, ref S[436])) ? J.M(t45, N.on, ref S[437], "tumble") : default(Val))))) { { Arr t46 = J.It(J.Get(G_82, N.gloomlings, ref S[438])); for (int it46 = 0; it46 < t46.n; it46++) { Val g_106 = t46.a[it46];
{ if ((((!J.T(J.Get(g_106, N.dead, ref S[439])) && !J.T((J.NN(out Val t47, J.Get(self, N.bowled, ref S[440])) ? J.M(t47, N.has, ref S[441], g_106) : default(Val)))) && (Lib.Hypot((J.Xn(J.Get(g_106, N.pos, ref S[448]), ref S[449]) - J.Xn(p_83, ref S[450])), (J.Zn(J.Get(g_106, N.pos, ref S[451]), ref S[452]) - J.Zn(p_83, ref S[453]))) < 1.9d)) && (Math.Abs((J.Yn(J.Get(g_106, N.pos, ref S[457]), ref S[458]) - J.Yn(p_83, ref S[459]))) < 1.8d))) { if (J.NN(out Val t48, J.Get(self, N.bowled, ref S[460]))) { _ = J.M(t48, N.add, ref S[461], g_106); }
_ = J.M(g_106, N.damage, ref S[462], 1d, p_83, G_82, 9d, true);
}
} } }
}
_ = J.Set(self, N.dodgeT, ref S[464], (J.Gn(self, N.dodgeT, ref S[463]) - J.N(dt_79)));
if (((!J.T(J.Get(self, N.frozen, ref S[465])) && J.T((J.NN(out Val t49, J.Get(input_80, N.pressed, ref S[466])) ? J.Get(t49, N.run, ref S[467]) : default(Val)))) && (mag_87 > 0.2d))) { _ = J.Set(self, N.sprint, ref S[469], !J.T(J.Get(self, N.sprint, ref S[468])));
if (J.T(J.Get(self, N.sprint, ref S[470]))) { _ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[471], J.X(p_83, ref S[472]), (J.Yn(p_83, ref S[473]) + 0.2d), J.Z(p_83, ref S[474])), J.O(L4, 10d, 15985360d, 3d, 0.35d, 0.35d, true));
}
}
if ((mag_87 < 0.2d)) { _ = J.Set(self, N.stillT, ref S[476], J.Add((J.T(out Val t50, J.Get(self, N.stillT, ref S[475])) ? t50 : (Val)(0d)), dt_79));
} else { _ = J.Set(self, N.stillT, ref S[477], 0d);
}
if (((J.N(J.Get(self, N.stillT, ref S[479])) > 0.25d) || J.T(J.Get(self, N.frozen, ref S[480])))) { _ = J.Set(self, N.sprint, ref S[481], false);
}
_ = J.Set(self, N.sprintT, ref S[484], (J.T(J.Get(self, N.sprint, ref S[482])) ? J.Add((J.T(out Val t51, J.Get(self, N.sprintT, ref S[483])) ? t51 : (Val)(0d)), dt_79) : (Val)(0d)));
if ((J.Gn(self, N.flingV, ref S[486]) > 0d)) { _ = J.Set(self, N.flingV, ref S[489], (J.T(J.Get(self, N.grounded, ref S[487])) ? 0d : Lib.Max(0d, (J.Gn(self, N.flingV, ref S[488]) - (J.N(dt_79) * 0.6d)))));
}
double maxSp0_95 = (J.T(J.Get(self, N.longJ, ref S[490])) ? (LONG_V_15 * (J.T(out double t52, J.Gn(G_82, N.longMul, ref S[491])) ? t52 : 1d)) : (((((J.T(J.Get(self, N.gliding, ref S[492])) ? (GLIDE_SPEED_22 * J.N((J.T(out Val t53, J.Get(G_82, N.glideSpeedMul, ref S[493])) ? t53 : (Val)(1d)))) : (((RUN_21 * (J.T(out double t54, J.Gn(G_82, N.runMul, ref S[494])) ? t54 : 1d)) * (J.T(out double t55, J.Gn(G_82, N.glimRun, ref S[495])) ? t55 : 1d)) * ((J.T(J.Get(self, N.sprint, ref S[496])) && J.T(J.Get(self, N.grounded, ref S[497]))) ? ((SPRINT_14 * (J.T(out double t56, J.Gn(G_82, N.sprintMul, ref S[498])) ? t56 : 1d)) * (1d + (J.T(J.Get(G_82, N.blades, ref S[499])) ? (Lib.Min(1d, (Lib.Max(0d, (J.N((J.T(out Val t57, J.Get(self, N.sprintT, ref S[500])) ? t57 : (Val)(0d))) - 1d)) / 1.5d)) * 0.25d) : 0d))) : (J.T(J.Get(self, N.sprint, ref S[501])) ? 1.2d : 1d)))) * (J.T(J.Get(self, N.swimming, ref S[502])) ? 0.8d : (J.T(J.Get(self, N.wading, ref S[503])) ? 0.6d : 1d))) * (J.T(out double t58, J.Gn(G_82, N.sandMul, ref S[504])) ? t58 : 1d)) * (J.T(out double t59, J.Gn(G_82, N.slowMul, ref S[505])) ? t59 : 1d)) * ((J.T((J.NN(out Val t60, J.Get(G_82, N.fight, ref S[506])) ? J.Get(t60, N.busy, ref S[507]) : default(Val))) && J.T(J.Get(self, N.grounded, ref S[508]))) ? 0.28d : 1d)));
double maxSp_96 = (((J.Gn(self, N.flingV, ref S[510]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[511]))) ? Lib.Max(maxSp0_95, J.Gn(self, N.flingV, ref S[512])) : maxSp0_95);
if (((J.Gn(self, N.cannonT, ref S[514]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[515])))) { _ = J.Set(self, N.cannonT, ref S[517], (J.Gn(self, N.cannonT, ref S[516]) - J.N(dt_79)));
}
if ((((J.Gn(self, N.dodgeT, ref S[519]) <= 0d) && !J.T(J.Get(self, N.pound, ref S[520]))) && !((J.Gn(self, N.cannonT, ref S[522]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[523]))))) { double acc_107 = (J.T(J.Get(self, N.grounded, ref S[524])) ? (70d * (J.NN(out Val t61, J.Get(G_82, N.slipK, ref S[525])) ? J.N(t61) : 1d)) : (J.T(J.Get(self, N.longJ, ref S[526])) ? 7d : ((J.Gn(self, N.flingV, ref S[528]) > 0d) ? 10d : (J.T(J.Get(self, N.gliding, ref S[529])) ? 30d : 26d))));
double tx_108 = ((wx_92 * mag_87) * maxSp_96);
double tz_109 = ((wz_93 * mag_87) * maxSp_96);
double ddx_110 = (tx_108 - J.Xn(v_84, ref S[530]));
double ddz_111 = (tz_109 - J.Zn(v_84, ref S[531]));
double dl_112 = Lib.Hypot(ddx_110, ddz_111);
double stepA_113 = ((((mag_87 > 0.01d) || J.T(J.Get(self, N.grounded, ref S[532]))) ? acc_107 : ((J.Gn(self, N.flingV, ref S[534]) > 0d) ? 1.5d : 6d)) * J.N(dt_79));
if ((dl_112 <= stepA_113)) { _ = J.Set(v_84, N.x, ref S[535], tx_108);
_ = J.Set(v_84, N.z, ref S[536], tz_109);
} else { _ = J.Set(v_84, N.x, ref S[538], (J.Xn(v_84, ref S[537]) + ((ddx_110 / dl_112) * stepA_113)));
_ = J.Set(v_84, N.z, ref S[540], (J.Zn(v_84, ref S[539]) + ((ddz_111 / dl_112) * stepA_113)));
}
if (((mag_87 > 0.05d) && !J.T((J.NN(out Val t62, J.Get(G_82, N.fight, ref S[541])) ? J.Get(t62, N.busy, ref S[542]) : default(Val))))) { double d_114 = (Lib.Atan2(wx_92, wz_93) - J.Gn(self, N.yaw, ref S[543]));
_ = (d_114 = Lib.Atan2(Lib.Sin(d_114), Lib.Cos(d_114)));
_ = J.Set(self, N.yaw, ref S[546], (J.Gn(self, N.yaw, ref S[544]) + (d_114 * Lib.Min(1d, (J.N(dt_79) * (J.T(J.Get(self, N.grounded, ref S[545])) ? 16d : 9d))))));
}
}
if (J.NN(out Val t63, J.Get(G_82, N.fight, ref S[547]))) { _ = J.M(t63, N.step, ref S[548], dt_79, self, input_80); }
if ((!J.T(J.Get(self, N.frozen, ref S[549])) && J.T(J.Get(J.Get(input_80, N.pressed, ref S[550]), N.jump, ref S[551])))) { _ = J.Set(self, N.jumpBuf, ref S[552], 0.13d);
}
_ = J.Set(self, N.jumpBuf, ref S[554], (J.Gn(self, N.jumpBuf, ref S[553]) - J.N(dt_79)));
_ = J.Set(self, N.coyote, ref S[556], (J.Gn(self, N.coyote, ref S[555]) - J.N(dt_79)));
_ = J.Set(self, N.wallT, ref S[558], (J.Gn(self, N.wallT, ref S[557]) - J.N(dt_79)));
if (((((J.Gn(self, N.jumpBuf, ref S[560]) > 0d) && (J.Gn(self, N.coyote, ref S[562]) > 0d)) && (J.Gn(self, N.dodgeT, ref S[564]) > 0d)) && J.T(J.Get(self, N.grounded, ref S[565])))) { double dx_115 = Lib.Sin(J.Gn(self, N.yaw, ref S[566]));
double dz_116 = Lib.Cos(J.Gn(self, N.yaw, ref S[567]));
_ = J.Set(v_84, N.x, ref S[569], ((dx_115 * LONG_V_15) * (J.T(out double t64, J.Gn(G_82, N.longMul, ref S[568])) ? t64 : 1d)));
_ = J.Set(v_84, N.z, ref S[571], ((dz_116 * LONG_V_15) * (J.T(out double t65, J.Gn(G_82, N.longMul, ref S[570])) ? t65 : 1d)));
_ = J.Set(v_84, N.y, ref S[572], LONG_UP_16);
_ = J.Set(self, N.dodgeT, ref S[573], 0d);
_ = J.Set(self, N.longJ, ref S[574], true);
_ = J.Set(self, N.launched, ref S[575], true);
_ = J.Set(self, N.jumpBuf, ref S[576], 0d);
_ = J.Set(self, N.coyote, ref S[577], 0d);
_ = J.Set(self, N.grounded, ref S[578], false);
_ = J.Set(self, N.standingOn, ref S[579], Val.Null);
_ = J.M(self, N.play, ref S[580], "Jump_Idle", 0.05d, true, 1d);
_ = J.Set(self, N.lockT, ref S[581], 0.3d);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
_ = M_audio.sfx_20((Val)("dodge"), default(Val));
_ = M_fx.burst_22(p_83, J.O(L4, 14d, 16774096d, 3.5d, 0.4d, 0.34d, true));
} else if (((((((J.Gn(self, N.jumpBuf, ref S[583]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[584]))) && (J.Gn(self, N.wallT, ref S[586]) > 0d)) && (J.Gn(self, N.coyote, ref S[588]) <= 0d)) && !J.T(J.Get(self, N.frozen, ref S[589]))) && !J.T(J.Get(self, N.pound, ref S[590])))) { Val n_117 = J.Get(self, N.wallN, ref S[591]);
_ = J.Set(v_84, N.x, ref S[593], (J.Xn(n_117, ref S[592]) * KICK_OUT_18));
_ = J.Set(v_84, N.z, ref S[595], (J.Zn(n_117, ref S[594]) * KICK_OUT_18));
_ = J.Set(v_84, N.y, ref S[597], (KICK_UP_17 * (J.T(out double t66, J.Gn(G_82, N.kickMul, ref S[596])) ? t66 : 1d)));
_ = J.Set(self, N.yaw, ref S[600], Lib.Atan2(J.Xn(n_117, ref S[598]), J.Zn(n_117, ref S[599])));
_ = J.Set(self, N.wallT, ref S[601], 0d);
_ = J.Set(self, N.jumpBuf, ref S[602], 0d);
_ = J.Set(self, N.longJ, ref S[603], false);
_ = J.Set(self, N.airDodged, ref S[604], false);
_ = J.Set(self, N.airDodges, ref S[605], 0d);
_ = J.Set(self, N.launched, ref S[606], true);
_ = J.Set(self, N.kickT, ref S[607], 0.28d);
_ = J.Set(self, N.clingT, ref S[608], 0d);
_ = J.M(self, N.play, ref S[609], "Jump_Start", 0.05d, true, 1.8d);
_ = J.Set(self, N.lockT, ref S[610], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
_ = M_input.rumble_8(0.2d, 0.2d, 60d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[611], (J.Xn(p_83, ref S[612]) - (J.Xn(n_117, ref S[613]) * 0.4d)), (J.Yn(p_83, ref S[614]) + 1d), (J.Zn(p_83, ref S[615]) - (J.Zn(n_117, ref S[616]) * 0.4d))), J.O(L5, 10d, 15985360d, 3d, 0.35d, 0.3d));
} else if (((J.Gn(self, N.jumpBuf, ref S[618]) > 0d) && (J.Gn(self, N.coyote, ref S[620]) > 0d))) { double ch_118 = J.Set(self, N.chainN, ref S[625], ((J.T(J.Get(G_82, N.slippers, ref S[621])) && (J.Gn(self, N.hopWin, ref S[623]) > 0d)) ? Lib.Min(2d, ((J.T(out double t67, J.Gn(self, N.chainN, ref S[624])) ? t67 : 0d) + 1d)) : 0d));
_ = J.Set(self, N.jumped, ref S[626], true);
_ = J.Set(v_84, N.y, ref S[630], (((JUMP_V_23 * (J.T(out double t68, J.Gn(G_82, N.glimJump, ref S[627])) ? t68 : 1d)) * (J.T((J.NN(out Val t69, J.Get(G_82, N.charms, ref S[628])) ? J.M(t69, N.on, ref S[629], "crown") : default(Val))) ? 1.12d : 1d)) * (1d + (ch_118 * 0.18d))));
_ = J.Set(self, N.jumpBuf, ref S[631], 0d);
_ = J.Set(self, N.coyote, ref S[632], 0d);
_ = J.Set(self, N.grounded, ref S[633], false);
_ = J.Set(self, N.standingOn, ref S[634], Val.Null);
if (J.T(ch_118)) { _ = M_fx.burst_22(J.M(v3_28, N.set, ref S[635], J.X(p_83, ref S[636]), (J.Yn(p_83, ref S[637]) + 0.2d), J.Z(p_83, ref S[638])), J.O(L4, (10d + (ch_118 * 8d)), 16765040d, (3d + ch_118), 0.45d, 0.34d, true));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
}
_ = J.M(self, N.play, ref S[639], "Jump_Start", 0.05d, true, 1.6d);
_ = J.Set(self, N.lockT, ref S[640], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
_ = M_fx.burst_22(p_83, J.O(L4, 8d, 16774096d, 2.5d, 0.35d, 0.3d, true));
} else if ((((((((J.Gn(self, N.jumpBuf, ref S[642]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[643]))) && !J.T(J.Get(self, N.pound, ref S[644]))) && ((J.NN(out Val t72, J.Get(self, N.airJumps, ref S[648])) ? J.N(t72) : (J.T(J.Get(self, N.canDouble, ref S[649])) ? 1d : 0d)) > (J.T(out double t73, J.Gn(self, N.jumpsUsed, ref S[650])) ? t73 : 0d))) && (J.Gn(self, N.coyote, ref S[652]) <= 0d)) && (J.N(J.Get(self, N.airT, ref S[654])) > 0.08d)) && !J.T(J.Get(self, N.frozen, ref S[655])))) { _ = J.Set(v_84, N.y, ref S[656], 11.8d);
_ = J.Set(self, N.jumpBuf, ref S[657], 0d);
_ = J.Set(self, N.doubled, ref S[658], true);
_ = J.Set(self, N.jumpsUsed, ref S[660], ((J.T(out double t74, J.Gn(self, N.jumpsUsed, ref S[659])) ? t74 : 0d) + 1d));
_ = J.Set(self, N.launched, ref S[661], false);
_ = J.Set(self, N.gliding, ref S[662], false);
_ = J.M(self, N.play, ref S[663], "Jump_Start", 0.05d, true, 1.8d);
_ = J.Set(self, N.lockT, ref S[664], 0.14d);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(p_83, J.O(L4, 16d, 16773320d, 4d, 0.45d, 0.35d, true));
}



if (((((!J.T(J.Get(J.Get(input_80, N.held, ref S[665]), N.jump, ref S[666])) && (J.Yn(v_84, ref S[668]) > 0d)) && !J.T(J.Get(self, N.grounded, ref S[669]))) && (J.N(J.Get(self, N.lift, ref S[671])) <= 0d)) && !J.T(J.Get(self, N.launched, ref S[672])))) { _ = J.Set(v_84, N.y, ref S[675], (J.Yn(v_84, ref S[673]) - (J.Yn(v_84, ref S[674]) * Lib.Min(1d, (J.N(dt_79) * 9d)))));
}
Val wasGliding_97 = J.Get(self, N.gliding, ref S[676]);
_ = J.Set(self, N.gliding, ref S[692], (J.T(out Val t75, (J.T(out Val t76, (J.T(out Val t77, (J.T(out Val t78, (J.T(out Val t79, (J.T(out Val t80, (J.T(out Val t81, (J.T(out Val t82, (J.T(out Val t83, (Val)(!J.T(J.Get(self, N.grounded, ref S[677])))) ? J.Get(self, N.canGlide, ref S[678]) : t83)) ? J.Get(J.Get(input_80, N.held, ref S[679]), N.jump, ref S[680]) : t82)) ? (Val)((J.Yn(v_84, ref S[682]) < 1d)) : t81)) ? (Val)((J.Gn(self, N.dodgeT, ref S[684]) <= 0d)) : t80)) ? (Val)(!J.T(J.Get(self, N.frozen, ref S[685]))) : t79)) ? (Val)((J.N(J.Get(self, N.airT, ref S[687])) > 0.12d)) : t78)) ? (Val)(!J.T(J.Get(self, N.pound, ref S[688]))) : t77)) ? (Val)(!J.T(J.Get(self, N.longJ, ref S[689]))) : t76)) ? (Val)(!(J.Gn(self, N.cannonT, ref S[691]) > 0d)) : t75));
if ((J.T(J.Get(self, N.gliding, ref S[693])) && !J.T(wasGliding_97))) { _ = M_audio.sfx_20((Val)("glide"), default(Val));
}
if (!J.T(J.Get(self, N.grounded, ref S[694]))) { _ = J.Set(self, N.airT, ref S[696], J.Add(J.Get(self, N.airT, ref S[695]), dt_79));
if ((J.T(J.Get(self, N.gliding, ref S[697])) && (J.Yn(v_84, ref S[700]) <= ((-GLIDE_SINK_26) * J.N((J.T(out Val t85, J.Get(G_82, N.glideMul, ref S[701])) ? t85 : (Val)(1d))))))) { _ = J.Set(v_84, N.y, ref S[705], (J.Yn(v_84, ref S[702]) + ((((-GLIDE_SINK_26) * J.N((J.T(out Val t86, J.Get(G_82, N.glideMul, ref S[703])) ? t86 : (Val)(1d)))) - J.Yn(v_84, ref S[704])) * Lib.Min(1d, (J.N(dt_79) * 12d)))));
} else if (!J.T(J.Get(self, N.pound, ref S[706]))) { _ = J.Set(v_84, N.y, ref S[711], (J.Yn(v_84, ref S[707]) - ((((J.Yn(v_84, ref S[709]) > 0d) ? G_UP_24 : G_DOWN_25) * (J.T(out double t87, J.Gn(G_82, N.gravK, ref S[710])) ? t87 : 1d)) * J.N(dt_79))));
}

if ((J.N(J.Get(self, N.lift, ref S[713])) > 0d)) { _ = J.Set(v_84, N.y, ref S[717], (J.Yn(v_84, ref S[714]) + ((J.N(J.Get(self, N.lift, ref S[715])) - J.Yn(v_84, ref S[716])) * Lib.Min(1d, (J.N(dt_79) * 6d)))));
}
if ((J.Yn(v_84, ref S[719]) < (-45d))) { _ = J.Set(v_84, N.y, ref S[720], (-45d));
}
if ((J.Yn(v_84, ref S[722]) < 0d)) { _ = J.Set(self, N.launched, ref S[723], false);
}
}
_ = J.Set(self, N.lift, ref S[724], 0d);
_ = J.Set(p_83, N.x, ref S[727], (J.Xn(p_83, ref S[725]) + (J.Xn(v_84, ref S[726]) * J.N(dt_79))));
_ = J.Set(p_83, N.z, ref S[730], (J.Zn(p_83, ref S[728]) + (J.Zn(v_84, ref S[729]) * J.N(dt_79))));
_ = J.Set(p_83, N.y, ref S[733], (J.Yn(p_83, ref S[731]) + (J.Yn(v_84, ref S[732]) * J.N(dt_79))));
if (J.NN(out Val t88, J.Get(G_82, N.fight, ref S[734]))) { _ = J.M(t88, N.stomp, ref S[735], self); }
{ Arr t89 = J.It(Lib.Quick_near(M_world.colliders_155, p_83, J.Get(G_82, N.time, ref S[736]))); for (int it89 = 0; it89 < t89.n; it89++) { Val c_119 = t89.a[it89];
{ if ((((J.Yn(p_83, ref S[739]) > J.N(J.Get(c_119, N.top, ref S[740]))) || J.T(J.Get(c_119, N.camOnly, ref S[741]))) || (J.Yn(p_83, ref S[744]) < J.N((J.NN(out Val t91, J.Get(c_119, N.bottom, ref S[745])) ? t91 : (Val)((-1000000000d))))))) { continue;
}
double dx_120 = (J.Xn(p_83, ref S[746]) - J.Xn(c_119, ref S[747]));
double dz_121 = (J.Zn(p_83, ref S[748]) - J.Zn(c_119, ref S[749]));
double rr_122 = (J.Gn(c_119, N.r, ref S[750]) + 0.45d);
double d2_123 = ((dx_120 * dx_120) + (dz_121 * dz_121));
if (((d2_123 < (rr_122 * rr_122)) && (d2_123 > 0.000001d))) { double d_124 = Math.Sqrt(d2_123);
_ = J.Set(p_83, N.x, ref S[752], (J.Xn(c_119, ref S[751]) + ((dx_120 / d_124) * rr_122)));
_ = J.Set(p_83, N.z, ref S[754], (J.Zn(c_119, ref S[753]) + ((dz_121 / d_124) * rr_122)));
_ = J.M(self, N.touchWall, ref S[755], (dx_120 / d_124), (dz_121 / d_124), J.Get(c_119, N.r, ref S[756]));
}
} } }
{ Arr t92 = J.It(Lib.Quick_near(J.Get(G_82, N.platforms, ref S[757]), p_83, J.Get(G_82, N.time, ref S[758]))); for (int it92 = 0; it92 < t92.n; it92++) { Val c_125 = t92.a[it92];
{ if (((!J.T(J.Get(c_125, N.solid, ref S[759])) || (J.Yn(p_83, ref S[762]) > (J.N(J.Get(c_125, N.top, ref S[763])) - 0.45d))) || (J.Yn(p_83, ref S[766]) < J.N((J.NN(out Val t94, J.Get(c_125, N.bottom, ref S[767])) ? t94 : (Val)((-1000000000d))))))) { continue;
}
double dx_126 = (J.Xn(p_83, ref S[768]) - J.Xn(c_125, ref S[769]));
double dz_127 = (J.Zn(p_83, ref S[770]) - J.Zn(c_125, ref S[771]));
double rr_128 = (J.Gn(c_125, N.r, ref S[772]) + 0.4d);
double d2_129 = ((dx_126 * dx_126) + (dz_127 * dz_127));
if (((d2_129 < (rr_128 * rr_128)) && (d2_129 > 0.000001d))) { double d_130 = Math.Sqrt(d2_129);
_ = J.Set(p_83, N.x, ref S[774], (J.Xn(c_125, ref S[773]) + ((dx_126 / d_130) * rr_128)));
_ = J.Set(p_83, N.z, ref S[776], (J.Zn(c_125, ref S[775]) + ((dz_127 / d_130) * rr_128)));
_ = J.M(self, N.touchWall, ref S[777], (dx_126 / d_130), (dz_127 / d_130), J.Get(c_125, N.r, ref S[778]));
}
} } }
if (J.T(J.Get(self, N.grounded, ref S[779]))) { _ = J.Set(self, N.clingT, ref S[780], 0d);
} else if ((((((J.T(J.Get(G_82, N.bracers, ref S[781])) && (J.Gn(self, N.wallT, ref S[783]) > 0.15d)) && (J.Yn(v_84, ref S[785]) < (-1.5d))) && (J.N((J.T(out Val t96, J.Get(self, N.clingT, ref S[787])) ? t96 : (Val)(0d))) < 1.4d)) && !J.T(J.Get(self, N.pound, ref S[788]))) && !J.T(J.Get(self, N.gliding, ref S[789])))) { _ = J.Set(v_84, N.y, ref S[790], (-1.5d));
_ = J.Set(self, N.clingT, ref S[792], J.Add((J.T(out Val t97, J.Get(self, N.clingT, ref S[791])) ? t97 : (Val)(0d)), dt_79));
_ = J.Set(self, N.wallT, ref S[793], 0.2d);
if ((Lib.Random() < (J.N(dt_79) * 12d))) { _ = M_fx.spawn_19(p_83, J.O(L6, 0d, 1d, 0d), J.O(L7, 13152400d, 0.4d, 0.25d));
}
}

Val t98 = J.M(self, N.floorAt, ref S[794], J.X(p_83, ref S[795]), J.Z(p_83, ref S[796]), J.Y(p_83, ref S[797]), G_82);
Val gy_98 = J.Get(t98, N.gy, ref S[798]);
Val on_99 = J.Get(t98, N.on, ref S[799]);
Val wasGrounded_100 = J.Get(self, N.grounded, ref S[800]);
if (((((J.Yn(v_84, ref S[802]) <= 0d) && J.T(on_99)) && J.T(J.Get(on_99, N.bounce, ref S[803]))) && (J.Yn(p_83, ref S[805]) <= J.N(J.Add(gy_98, (Val)(0.001d)))))) { _ = J.Set(p_83, N.y, ref S[806], gy_98);
_ = J.Set(v_84, N.y, ref S[808], J.Get(on_99, N.bounce, ref S[807]));
if (J.T(J.Get(on_99, N.fling, ref S[809]))) { _ = J.Set(v_84, N.y, ref S[813], (J.Yn(v_84, ref S[810]) * J.N((J.T(out Val t99, J.Get(J.Get(on_99, N.fling, ref S[811]), N.up, ref S[812])) ? t99 : (Val)(1d)))));
_ = J.Set(v_84, N.x, ref S[816], J.X(J.Get(on_99, N.fling, ref S[814]), ref S[815]));
_ = J.Set(v_84, N.z, ref S[819], J.Z(J.Get(on_99, N.fling, ref S[817]), ref S[818]));
_ = J.Set(self, N.longJ, ref S[820], true);
_ = J.Set(self, N.yaw, ref S[825], Lib.Atan2(J.Xn(J.Get(on_99, N.fling, ref S[821]), ref S[822]), J.Zn(J.Get(on_99, N.fling, ref S[823]), ref S[824])));
}
_ = J.Set(self, N.doubled, ref S[826], false);
_ = J.Set(self, N.jumpsUsed, ref S[827], 0d);
_ = J.Set(self, N.grounded, ref S[828], false);
_ = J.Set(self, N.standingOn, ref S[829], Val.Null);
_ = J.Set(self, N.launched, ref S[830], true);
_ = J.Set(self, N.airDodged, ref S[831], false);
_ = J.Set(self, N.airDodges, ref S[832], 0d);
_ = J.Set(self, N.gustJumped, ref S[833], false);
_ = J.Set(self, N.airT, ref S[834], 0.2d);
_ = J.Set(self, N.coyote, ref S[835], 0d);
_ = J.Set(on_99, N.bounceT, ref S[836], 0.35d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[837], J.X(p_83, ref S[838]), J.Add(gy_98, (Val)(0.1d)), J.Z(p_83, ref S[839])), J.O(L4, 10d, 10217594d, 3d, 0.4d, 0.3d, true));
} else if (((J.Yn(v_84, ref S[841]) <= 0d) && ((J.Yn(p_83, ref S[843]) <= J.N(J.Add(gy_98, (Val)(0.001d)))) || (J.T(wasGrounded_100) && ((J.Yn(p_83, ref S[845]) - J.N(gy_98)) < 0.55d))))) { if (!J.T(wasGrounded_100)) { _ = J.Set(self, N.hopWin, ref S[847], (J.T(J.Get(self, N.jumped, ref S[846])) ? 0.22d : 0d));
_ = J.Set(self, N.jumped, ref S[848], false);
bool hard_131 = (J.Yn(v_84, ref S[850]) < (-16d));
if ((J.N(J.Get(self, N.airT, ref S[852])) > 0.25d)) { _ = M_audio.sfx_20((Val)("land"), default(Val));
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[853], J.X(p_83, ref S[854]), J.Add(gy_98, (Val)(0.1d)), J.Z(p_83, ref S[855])), J.O(L4, (hard_131 ? 16d : 8d), 15985360d, (hard_131 ? 4d : 2.4d), 0.4d, 0.34d, true));
if (hard_131) { _ = M_input.rumble_8(0.5d, 0.3d, 90d);
_ = J.M(G_82, N.shake, ref S[856], 0.25d);
}
_ = J.Set(self, N.landT, ref S[857], 0.12d);
}
}
if (J.T(J.Get(self, N.pound, ref S[858]))) { _ = J.M(self, N.poundLand, ref S[859], G_82, gy_98);
_ = J.Set(self, N.spring, ref S[861], !!J.T(J.Get(G_82, N.springcap, ref S[860])));
}
_ = J.Set(self, N.longJ, ref S[862], false);
_ = J.Set(p_83, N.y, ref S[863], gy_98);
_ = J.Set(v_84, N.y, ref S[864], 0d);
_ = J.Set(self, N.grounded, ref S[865], true);
_ = J.Set(self, N.coyote, ref S[866], 0.12d);
_ = J.Set(self, N.steamHop, ref S[867], false);
_ = J.Set(self, N.airDodged, ref S[868], false);
_ = J.Set(self, N.airDodges, ref S[869], 0d);
_ = J.Set(self, N.doubled, ref S[870], false);
_ = J.Set(self, N.jumpsUsed, ref S[871], 0d);
_ = J.Set(self, N.gustJumped, ref S[872], false);
_ = J.Set(self, N.standingOn, ref S[873], on_99);
_ = J.Set(self, N.airT, ref S[874], 0d);
_ = J.Set(self, N.launched, ref S[875], false);
_ = J.Set(self, N.cannonT, ref S[876], 0d);
if ((J.T(on_99) && J.T(J.Get(on_99, N.vy, ref S[877])))) { _ = J.Set(p_83, N.y, ref S[879], J.Get(on_99, N.top, ref S[878]));
}
if (J.T(J.Get(self, N.spring, ref S[880]))) { _ = J.Set(self, N.spring, ref S[881], false);
_ = J.Set(v_84, N.y, ref S[882], 15d);
_ = J.Set(self, N.grounded, ref S[883], false);
_ = J.Set(self, N.standingOn, ref S[884], Val.Null);
_ = J.Set(self, N.launched, ref S[885], true);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
}
} else { if (J.T(wasGrounded_100)) { _ = J.Set(self, N.airT, ref S[886], 0d);
}
_ = J.Set(self, N.grounded, ref S[887], false);
_ = J.Set(self, N.standingOn, ref S[888], Val.Null);
}

_ = J.Set(self, N.wading, ref S[893], (J.T(out Val t100, J.Get(self, N.grounded, ref S[889])) ? (Val)(M_world.inWater_147(J.Xn(p_83, ref S[890]), J.Zn(p_83, ref S[891]), J.Yn(p_83, ref S[892]))) : t100));
{ Val was_132 = J.Get(self, N.swimming, ref S[894]);
Val w_133 = ((J.T(J.Get(self, N.wading, ref S[895])) && !J.T(J.Get(self, N.standingOn, ref S[896]))) ? M_world.lakeAt_146(J.Xn(p_83, ref S[897]), J.Zn(p_83, ref S[898]), false) : Val.Null);
_ = J.Set(self, N.swimming, ref S[904], (J.T(out Val t101, J.Get(self, N.grounded, ref S[899])) ? (Val)((!!J.T((J.NN(out Val t103, J.Get(self, N.standingOn, ref S[900])) ? J.Get(t103, N.swim, ref S[901]) : default(Val))) || (!!J.T(w_133) && (J.N(J.Get(w_133, N.depth, ref S[903])) > 1.1d)))) : t101));
if ((((J.T(J.Get(self, N.swimming, ref S[905])) && !J.T(was_132)) && !J.T(wasGrounded_100)) && J.T(w_133))) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[906], J.X(p_83, ref S[907]), J.Y(w_133, ref S[908]), J.Z(p_83, ref S[909])), J.O(L8, 30d, 15006463d, 6d, 0.7d, 0.5d, 4d));
}
}
if ((((J.T(J.Get(self, N.grounded, ref S[910])) && !J.T(J.Get(self, N.standingOn, ref S[911]))) && (J.Set(self, N.safeT, ref S[915], (J.Gn(self, N.safeT, ref S[914]) - J.N(dt_79))) <= 0d)) && (M_world.distToEdge_152(J.Xn(p_83, ref S[918]), J.Zn(p_83, ref S[919])) > 2.2d))) { _ = J.Set(self, N.safeT, ref S[920], 0.4d);
_ = J.M(J.Get(self, N.lastSafe, ref S[921]), N.copy, ref S[922], p_83);
}
_ = J.Set(J.Get(J.Get(self, N.root, ref S[926]), N.rotation, ref S[927]), N.y, ref S[928], J.Get(self, N.yaw, ref S[925]));
double sp_101 = Lib.Hypot(J.Xn(v_84, ref S[929]), J.Zn(v_84, ref S[930]));
double tilt_102 = (J.T(J.Get(self, N.gliding, ref S[931])) ? 0.5d : 0d);
_ = J.Set(J.Tmp(out Val t105, J.Get(J.Get(self, N.model, ref S[932]), N.rotation, ref S[933])), N.x, ref S[938], (J.Xn(t105, ref S[934]) + ((tilt_102 - J.Xn(J.Get(J.Get(self, N.model, ref S[935]), N.rotation, ref S[936]), ref S[937])) * Lib.Min(1d, (J.N(dt_79) * 8d)))));
_ = J.Set(J.Get(self, N.sail, ref S[941]), N.visible, ref S[942], J.Get(self, N.gliding, ref S[940]));
if (J.T(J.Get(self, N.gliding, ref S[943]))) { _ = J.Set(J.Get(J.Get(self, N.sail, ref S[946]), N.rotation, ref S[947]), N.x, ref S[948], (-1.1d));
_ = J.Set(J.Get(J.Get(self, N.sail, ref S[952]), N.scale, ref S[953]), N.x, ref S[954], (1d + (Lib.Sin((J.N(J.Get(G_82, N.time, ref S[951])) * 9d)) * 0.04d)));
if ((Lib.Random() < 0.5d)) { _ = M_fx.spawn_19(J.M(v3_28, N.set, ref S[955], (J.Xn(p_83, ref S[956]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(p_83, ref S[957]) + 1.6d), (J.Zn(p_83, ref S[958]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L6, 0d, 0.5d, 0d), J.O(L7, 10481663d, 0.5d, 0.22d));
}
}
double sq_103 = ((J.N(J.Get(self, N.landT, ref S[960])) > 0d) ? (1d - (J.N(J.Get(self, N.landT, ref S[961])) * 1.6d)) : 1d);
_ = J.M(J.Get(J.Get(self, N.model, ref S[962]), N.scale, ref S[963]), N.set, ref S[964], (M_hero.HERO_SCALE_9 / Math.Sqrt(sq_103)), (M_hero.HERO_SCALE_9 * sq_103), (M_hero.HERO_SCALE_9 / Math.Sqrt(sq_103)));
if ((J.Gn(self, N.lockT, ref S[966]) <= 0d)) { if (J.T(J.Get(self, N.grounded, ref S[967]))) { if ((sp_101 > 0.6d)) { if (((J.T(J.Get(self, N.sprint, ref S[968])) && (sp_101 > RUN_21)) && (Lib.Random() < (J.N(dt_79) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_28, N.set, ref S[969], (J.Xn(p_83, ref S[970]) - (Lib.Sin(J.Gn(self, N.yaw, ref S[971])) * 0.5d)), (J.Yn(p_83, ref S[972]) + 0.1d), (J.Zn(p_83, ref S[973]) - (Lib.Cos(J.Gn(self, N.yaw, ref S[974])) * 0.5d))), J.O(L6, 0d, 0.6d, 0d), J.O(L7, ((J.T(J.Get(G_82, N.blades, ref S[975])) && (J.N(J.Get(self, N.sprintT, ref S[977])) > 2.5d)) ? 12575990d : 15260864d), 0.45d, 0.35d));
}
_ = J.M(self, N.play, ref S[978], (J.T(J.Get(self, N.sprint, ref S[979])) ? "Running_B" : "Running_A"), 0.12d, false, (0.75d + ((Lib.Min(sp_101, (RUN_21 * 1.1d)) / RUN_21) * 0.55d)));
if ((J.Set(self, N.stepT, ref S[983], (J.Gn(self, N.stepT, ref S[982]) - (J.N(dt_79) * sp_101))) <= 0d)) { _ = J.Set(self, N.stepT, ref S[984], 2.6d);
_ = M_audio.sfx_20((Val)("step"), default(Val));
if (J.T(J.Get(self, N.wading, ref S[985]))) { _ = M_fx.burst_22(p_83, J.O(L9, 5d, 12580095d, 2d, 0.4d, 0.3d, true, 1d));
} else { _ = M_fx.spawn_19(J.M(v3_28, N.set, ref S[986], J.X(p_83, ref S[987]), (J.Yn(p_83, ref S[988]) + 0.1d), J.Z(p_83, ref S[989])), J.O(L6, 0d, 0.6d, 0d), J.O(L7, 14208952d, 0.35d, 0.3d));
}
}
} else { _ = J.M(self, N.play, ref S[990], "Idle", 0.2d);
}
} else { _ = J.M(self, N.play, ref S[991], "Jump_Idle", 0.15d, false, (J.T(J.Get(self, N.gliding, ref S[992])) ? 0.5d : 1d));
}
}
if ((J.T(J.Get(self, N.swimming, ref S[993])) && (J.Gn(self, N.lockT, ref S[995]) <= 0d))) { _ = J.M(self, N.play, ref S[996], "Jump_Idle", 0.2d, false, 0.6d);
}
{ double go_134 = (((J.T(J.Get(self, N.swimming, ref S[997])) && (sp_101 > 1d)) && (J.Gn(self, N.lockT, ref S[999]) <= 0d)) ? 1d : 0d);
_ = J.Set(self, N.swimK, ref S[1002], ((J.T(out double t109, J.Gn(self, N.swimK, ref S[1000])) ? t109 : 0d) + ((go_134 - (J.T(out double t110, J.Gn(self, N.swimK, ref S[1001])) ? t110 : 0d)) * Lib.Min(1d, (J.N(dt_79) * 7d)))));
_ = J.Set(self, N.treadK, ref S[1008], ((J.T(out double t111, J.Gn(self, N.treadK, ref S[1003])) ? t111 : 0d) + ((((J.T(J.Get(self, N.swimming, ref S[1004])) && (J.Gn(self, N.lockT, ref S[1006]) <= 0d)) ? 1d : 0d) - (J.T(out double t112, J.Gn(self, N.treadK, ref S[1007])) ? t112 : 0d)) * Lib.Min(1d, (J.N(dt_79) * 9d)))));
if (!J.T(J.Get(self, N.grounded, ref S[1009]))) { _ = J.Set(self, N.swimK, ref S[1011], J.Set(self, N.treadK, ref S[1010], 0d));
}
double k_135 = J.Gn(self, N.swimK, ref S[1012]);
double lie_136 = (1.1d * k_135);
if ((k_135 > 0.01d)) { _ = J.Set(J.Get(J.Get(self, N.model, ref S[1015]), N.rotation, ref S[1016]), N.x, ref S[1017], lie_136);
}
_ = J.Set(J.Get(J.Get(self, N.model, ref S[1020]), N.position, ref S[1021]), N.z, ref S[1022], ((-1d) * Lib.Sin(lie_136)));
if ((J.Gn(self, N.treadK, ref S[1024]) > 0.01d)) { _ = J.Set(J.Get(J.Get(self, N.model, ref S[1029]), N.position, ref S[1030]), N.y, ref S[1031], (((J.Gn(self, N.treadK, ref S[1027]) * Lib.Sin((J.N(J.Get(G_82, N.time, ref S[1028])) * 2.6d))) * 0.06d) + (0.66d * k_135)));
}
if (((k_135 > 0.5d) && (J.Set(self, N.wakeT, ref S[1035], ((J.T(out double t117, J.Gn(self, N.wakeT, ref S[1034])) ? t117 : 0d) - (J.N(dt_79) * sp_101))) <= 0d))) { _ = J.Set(self, N.wakeT, ref S[1036], 3.4d);
_ = M_audio.sfx_20((Val)("splash"), 0.35d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[1037], (J.Xn(p_83, ref S[1038]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[1039])) * 0.9d)), (J.Yn(p_83, ref S[1040]) + 0.8d), (J.Zn(p_83, ref S[1041]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[1042])) * 0.9d))), J.O(L8, 7d, 15006463d, 2.2d, 0.45d, 0.32d, 1.5d));
}
}
_ = J.Set(J.Get(self, N.model, ref S[1049]), N.visible, ref S[1050], !(((J.Gn(self, N.iframes, ref S[1045]) > 0d) && (J.Gn(self, N.hurtT, ref S[1047]) > 0d)) && ((Math.Floor((J.N(J.Get(G_82, N.time, ref S[1048])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[1051]), N.update, ref S[1052], dt_79);
if (J.NN(out Val t119, J.Get(self, N.look, ref S[1053]))) { _ = J.M(t119, N.update, ref S[1054], dt_79, G_82); }
return default(Val);
}
public static Val Player_30_hurt(Val self, Val from_137, Val G_138) { if (((J.Gn(self, N.iframes, ref S[1056]) > 0d) || J.T(J.Get(self, N.frozen, ref S[1057])))) { return (Val)(false);
}
if ((J.T((J.NN(out Val t120, J.Get(G_138, N.charms, ref S[1058])) ? J.M(t120, N.on, ref S[1059], "halo") : default(Val))) && ((J.N(J.Get(G_138, N.time, ref S[1062])) - J.N((J.NN(out Val t122, J.Get(G_138, N.haloT, ref S[1063])) ? t122 : (Val)((-99d))))) > 30d))) { _ = J.Set(G_138, N.haloT, ref S[1065], J.Get(G_138, N.time, ref S[1064]));
_ = J.Set(self, N.iframes, ref S[1066], 1.1d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[1067], J.X(J.Get(self, N.pos, ref S[1068]), ref S[1069]), (J.Yn(J.Get(self, N.pos, ref S[1070]), ref S[1071]) + 1d), J.Z(J.Get(self, N.pos, ref S[1072]), ref S[1073])), J.O(L4, 30d, 12101887d, 6d, 0.5d, 0.4d, true));
_ = J.M(J.Get(G_138, N.ui, ref S[1074]), N.hint, ref S[1075], "The Halo Charm turned the blow aside.", 2.5d);
return (Val)(false);
}
if (J.T((J.NN(out Val t123, J.Get(G_138, N.glim, ref S[1076])) ? J.M(t123, N.shield, ref S[1077]) : default(Val)))) { _ = J.Set(self, N.iframes, ref S[1078], 1.4d);
double dx_142 = (J.Xn(J.Get(self, N.pos, ref S[1079]), ref S[1080]) - J.Xn(from_137, ref S[1081]));
double dz_143 = (J.Zn(J.Get(self, N.pos, ref S[1082]), ref S[1083]) - J.Zn(from_137, ref S[1084]));
double d_144 = (J.T(out double t124, Lib.Hypot(dx_142, dz_143)) ? t124 : 1d);
_ = J.M(J.Get(self, N.vel, ref S[1085]), N.set, ref S[1086], ((dx_142 / d_144) * 9d), 6d, ((dz_143 / d_144) * 9d));
_ = J.Set(self, N.grounded, ref S[1087], false);
_ = J.Set(self, N.dodgeT, ref S[1088], 0.14d);
return (Val)(false);
}
_ = J.Set(self, N.hp, ref S[1090], (J.Gn(self, N.hp, ref S[1089]) - 1d));
_ = J.Set(self, N.iframes, ref S[1091], 1.1d);
_ = J.Set(self, N.hurtT, ref S[1092], 1.1d);
_ = M_audio.sfx_20((Val)("hurt"), default(Val));
_ = M_input.rumble_8(0.9d, 0.6d, 200d);
_ = J.M(G_138, N.shake, ref S[1093], 0.5d);
double dx_139 = (J.Xn(J.Get(self, N.pos, ref S[1094]), ref S[1095]) - J.Xn(from_137, ref S[1096]));
double dz_140 = (J.Zn(J.Get(self, N.pos, ref S[1097]), ref S[1098]) - J.Zn(from_137, ref S[1099]));
double d_141 = (J.T(out double t125, Lib.Hypot(dx_139, dz_140)) ? t125 : 1d);
if (!J.T((J.NN(out Val t126, J.Get(G_138, N.charms, ref S[1100])) ? J.M(t126, N.on, ref S[1101], "horn") : default(Val)))) { _ = J.Set(J.Get(self, N.vel, ref S[1103]), N.x, ref S[1104], ((dx_139 / d_141) * 11d));
_ = J.Set(J.Get(self, N.vel, ref S[1106]), N.z, ref S[1107], ((dz_140 / d_141) * 11d));
_ = J.Set(J.Get(self, N.vel, ref S[1109]), N.y, ref S[1110], 7d);
_ = J.Set(self, N.grounded, ref S[1111], false);
_ = J.Set(self, N.dodgeT, ref S[1112], 0.18d);
}
_ = J.M(self, N.oneShot, ref S[1113], "Hit_A", 0.3d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[1114], J.X(J.Get(self, N.pos, ref S[1115]), ref S[1116]), (J.Yn(J.Get(self, N.pos, ref S[1117]), ref S[1118]) + 1d), J.Z(J.Get(self, N.pos, ref S[1119]), ref S[1120])), J.O(L5, 14d, 16738938d, 5d, 0.5d, 0.4d));
return (Val)(true);
}
}
}
