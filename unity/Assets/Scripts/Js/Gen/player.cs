// Written by unity/tools/translate from src/player.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_player {
static readonly Site[] S = new Site[1092];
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
public static Val Player_30_floorAt(Val self, Val x_45, Val z_46, Val y_47, Val G_48) { Val gy_49 = (Val)(Lib.Max(M_world.groundAt_144(J.N(x_45), J.N(z_46), J.N(y_47)), M_world.rampAt_156(J.N(x_45), J.N(z_46), J.N(y_47))));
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
_ = M_audio.sfx_20((Val)("land"), 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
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
{ if (((!J.T(J.Get(g_75, N.dead, ref S[255])) && (Lib.Hypot((J.Xn(J.Get(g_75, N.pos, ref S[262]), ref S[263]) - J.Xn(p_68, ref S[264])), (J.Zn(J.Get(g_75, N.pos, ref S[265]), ref S[266]) - J.Zn(p_68, ref S[267]))) < R_69)) && (Math.Abs((J.Yn(J.Get(g_75, N.pos, ref S[270]), ref S[271]) - J.N(gy_67))) < 2.5d))) { if (J.In((Val)("flipped"), g_75)) { _ = J.Set(g_75, N.thrown, ref S[272], true);
}
_ = J.M(g_75, N.damage, ref S[273], 1d, p_68, G_66, 10d, true);
}
} } }
if (J.T((J.NN(out Val t23, J.Get(G_66, N.charms, ref S[274])) ? J.M(t23, N.on, ref S[275], "floe") : default(Val)))) { { Arr t24 = J.It(J.Get(G_66, N.gloomlings, ref S[276])); for (int it24 = 0; it24 < t24.n; it24++) { Val g_76 = t24.a[it24];
{ if ((J.T(J.Get(g_76, N.dead, ref S[277])) || J.T(J.Get(g_76, N.boss, ref S[278])))) { continue;
}
if (((Lib.Hypot((J.Xn(p_68, ref S[285]) - J.Xn(J.Get(g_76, N.pos, ref S[286]), ref S[287])), (J.Zn(p_68, ref S[288]) - J.Zn(J.Get(g_76, N.pos, ref S[289]), ref S[290]))) < (R_69 * 1.8d)) && (Math.Abs((J.Yn(J.Get(g_76, N.pos, ref S[293]), ref S[294]) - J.N(gy_67))) < 3d))) { _ = J.M(g_76, N.freeze, ref S[295], G_66);
}
} } }
}
{ Arr t25 = J.It((Val)J.A0().Add(J.Get(G_66, N.quests, ref S[296])).Add(J.Get(G_66, N.home, ref S[297])).Add(J.Get(G_66, N.missions, ref S[298])).AddAll((J.T(out Val t26, J.Get(G_66, N.extras, ref S[299])) ? t26 : J.A()))); for (int it25 = 0; it25 < t25.n; it25++) { Val m_77 = t25.a[it25];
{ if (J.NN(out Val t27, m_77) && J.NN(out Val t28, J.Get(t27, N.pound, ref S[300]))) { _ = J.CS(t28, t27, p_68, R_69); }
} } }
return default(Val);
}
public static Val Player_30_update(Val self, Val dt_78, Val input_79, Val camYaw_80, Val G_81) { Val p_82 = J.Get(self, N.pos, ref S[301]);
Val v_83 = J.Get(self, N.vel, ref S[302]);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[305]), N.position, ref S[306]), N.y, ref S[307], 0d);
_ = J.Set(J.Get(J.Get(self, N.model, ref S[310]), N.rotation, ref S[311]), N.z, ref S[312], 0d);
_ = J.Set(self, N.iframes, ref S[314], (J.Gn(self, N.iframes, ref S[313]) - J.N(dt_78)));
_ = J.Set(self, N.dodgeCd, ref S[316], (J.Gn(self, N.dodgeCd, ref S[315]) - J.N(dt_78)));
_ = J.Set(self, N.lockT, ref S[318], (J.Gn(self, N.lockT, ref S[317]) - J.N(dt_78)));
_ = J.Set(self, N.hurtT, ref S[320], (J.Gn(self, N.hurtT, ref S[319]) - J.N(dt_78)));
_ = J.Set(self, N.landT, ref S[322], (J.N(J.Get(self, N.landT, ref S[321])) - J.N(dt_78)));
_ = J.Set(self, N.hopWin, ref S[324], ((J.T(out double t31, J.Gn(self, N.hopWin, ref S[323])) ? t31 : 0d) - J.N(dt_78)));
double mx_84 = J.Gn(input_79, N.moveX, ref S[325]);
double my_85 = J.Gn(input_79, N.moveY, ref S[326]);
if (J.T(J.Get(self, N.frozen, ref S[327]))) { _ = (mx_84 = (my_85 = 0d));
}
double mag_86 = Lib.Min(1d, Lib.Hypot(mx_84, my_85));
double fx_87 = (-Lib.Sin(J.N(camYaw_80)));
double fz_88 = (-Lib.Cos(J.N(camYaw_80)));
double rx_89 = Lib.Cos(J.N(camYaw_80));
double rz_90 = (-Lib.Sin(J.N(camYaw_80)));
double wx_91 = ((fx_87 * (-my_85)) + (rx_89 * mx_84));
double wz_92 = ((fz_88 * (-my_85)) + (rz_90 * mx_84));
double wl_93 = Lib.Hypot(wx_91, wz_92);
if ((wl_93 > 0.001d)) { _ = (wx_91 = (wx_91 / wl_93));
_ = (wz_92 = (wz_92 / wl_93));
}
if ((J.T(J.Get(self, N.standingOn, ref S[328])) && J.T(J.Get(J.Get(self, N.standingOn, ref S[329]), N.solid, ref S[330])))) { _ = J.Set(p_82, N.x, ref S[334], (J.Xn(p_82, ref S[331]) + ((J.T(out double t32, J.Gn(J.Get(self, N.standingOn, ref S[332]), N.vx, ref S[333])) ? t32 : 0d) * J.N(dt_78))));
_ = J.Set(p_82, N.z, ref S[338], (J.Zn(p_82, ref S[335]) + ((J.T(out double t33, J.Gn(J.Get(self, N.standingOn, ref S[336]), N.vz, ref S[337])) ? t33 : 0d) * J.N(dt_78))));
}
if ((((((!J.T(J.Get(self, N.frozen, ref S[339])) && J.T(J.Get(J.Get(input_79, N.pressed, ref S[340]), N.dodge, ref S[341]))) && !J.T(J.Get(self, N.grounded, ref S[342]))) && (wl_93 < 0.001d)) && !J.T(J.Get(self, N.pound, ref S[343]))) && (J.N(J.Get(self, N.airT, ref S[345])) > 0.1d))) { _ = J.Set(self, N.pound, ref S[346], 1d);
_ = J.Set(self, N.poundT, ref S[347], 0.16d);
_ = J.Set(self, N.longJ, ref S[348], false);
_ = J.M(v_83, N.set, ref S[349], 0d, 0d, 0d);
_ = J.M(self, N.oneShot, ref S[350], "Jump_Idle", 0.2d, 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = J.Set(J.Get(input_79, N.pressed, ref S[352]), N.dodge, ref S[353], false);
}
if (J.T(J.Get(self, N.pound, ref S[354]))) { _ = J.Set(self, N.poundT, ref S[356], (J.Gn(self, N.poundT, ref S[355]) - J.N(dt_78)));
_ = J.Set(v_83, N.x, ref S[358], J.Set(v_83, N.z, ref S[357], 0d));
_ = J.Set(v_83, N.y, ref S[361], ((J.Gn(self, N.poundT, ref S[360]) > 0d) ? 0d : (-POUND_V_19)));
}
if ((((!J.T(J.Get(self, N.frozen, ref S[362])) && J.T(J.Get(J.Get(input_79, N.pressed, ref S[363]), N.dodge, ref S[364]))) && (J.Gn(self, N.dodgeCd, ref S[366]) <= 0d)) && (J.T(J.Get(self, N.grounded, ref S[367])) || ((J.T(out double t36, J.Gn(self, N.airDodges, ref S[370])) ? t36 : 0d) < (J.T(J.Get(G_81, N.sash, ref S[371])) ? 2d : 1d))))) { double dx_103 = ((wl_93 > 0.001d) ? wx_91 : Lib.Sin(J.Gn(self, N.yaw, ref S[372])));
double dzz_104 = ((wl_93 > 0.001d) ? wz_92 : Lib.Cos(J.Gn(self, N.yaw, ref S[373])));
_ = J.Set(v_83, N.x, ref S[375], ((dx_103 * DODGE_V_27) * (J.T(out double t37, J.Gn(G_81, N.dodgeMul, ref S[374])) ? t37 : 1d)));
_ = J.Set(v_83, N.z, ref S[377], ((dzz_104 * DODGE_V_27) * (J.T(out double t38, J.Gn(G_81, N.dodgeMul, ref S[376])) ? t38 : 1d)));
if (!J.T(J.Get(self, N.grounded, ref S[378]))) { _ = J.Set(v_83, N.y, ref S[380], Lib.Max(J.Yn(v_83, ref S[379]), 3.5d));
_ = J.Set(self, N.airDodged, ref S[381], true);
_ = J.Set(self, N.airDodges, ref S[383], ((J.T(out double t39, J.Gn(self, N.airDodges, ref S[382])) ? t39 : 0d) + 1d));
}
if (J.T((J.NN(out Val t40, J.Get(G_81, N.charms, ref S[384])) ? J.M(t40, N.on, ref S[385], "daub") : default(Val)))) { _ = J.M(J.Get(G_81, N.charms, ref S[386]), N.decoy, ref S[387], p_82);
}
_ = J.Set(self, N.yaw, ref S[388], Lib.Atan2(dx_103, dzz_104));
_ = J.Set(self, N.dodgeT, ref S[389], 0.3d);
_ = J.Set(self, N.dodgeCd, ref S[392], ((!J.T(J.Get(self, N.grounded, ref S[390])) && J.T(J.Get(G_81, N.sash, ref S[391]))) ? 0.32d : 0.65d));
_ = J.Set(self, N.iframes, ref S[394], Lib.Max(J.Gn(self, N.iframes, ref S[393]), 0.38d));
_ = J.M(self, N.oneShot, ref S[395], "Dodge_Forward", 0.34d, 1.5d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(J.M(J.M(p_82, N.clone, ref S[396]), N.setY, ref S[397], (J.Yn(p_82, ref S[398]) + 0.6d)), J.O(L5, 10d, 13625599d, 3d, 0.4d, 0.35d));
_ = J.Set(self, N.bowled, ref S[399], Lib.New_Set());
}
if ((((J.Gn(self, N.dodgeT, ref S[401]) > 0d) && J.T((J.NN(out Val t41, J.Get(G_81, N.charms, ref S[402])) ? J.M(t41, N.on, ref S[403], "wild") : default(Val)))) && (J.Set(self, N.trailT, ref S[407], ((J.T(out double t43, J.Gn(self, N.trailT, ref S[406])) ? t43 : 0d) - J.N(dt_78))) <= 0d))) { _ = J.Set(self, N.trailT, ref S[408], 0.07d);
_ = J.M(v3t_29, N.set, ref S[409], J.X(p_82, ref S[410]), (J.Yn(p_82, ref S[411]) + 0.5d), J.Z(p_82, ref S[412]));
_ = J.M(J.Get(G_81, N.spells, ref S[413]), N.fireAt, ref S[414], v3t_29, 0.9d, 1d);
_ = M_fx.spawn_19(v3t_29, J.O(L6, 0d, 3d, 0d), J.O(L7, 16742954d, 0.6d, 0.6d));
}
if (((J.Gn(self, N.dodgeT, ref S[416]) > 0d) && J.T((J.NN(out Val t44, J.Get(G_81, N.charms, ref S[417])) ? J.M(t44, N.on, ref S[418], "tumble") : default(Val))))) { { Arr t45 = J.It(J.Get(G_81, N.gloomlings, ref S[419])); for (int it45 = 0; it45 < t45.n; it45++) { Val g_105 = t45.a[it45];
{ if ((((!J.T(J.Get(g_105, N.dead, ref S[420])) && !J.T((J.NN(out Val t46, J.Get(self, N.bowled, ref S[421])) ? J.M(t46, N.has, ref S[422], g_105) : default(Val)))) && (Lib.Hypot((J.Xn(J.Get(g_105, N.pos, ref S[429]), ref S[430]) - J.Xn(p_82, ref S[431])), (J.Zn(J.Get(g_105, N.pos, ref S[432]), ref S[433]) - J.Zn(p_82, ref S[434]))) < 1.9d)) && (Math.Abs((J.Yn(J.Get(g_105, N.pos, ref S[438]), ref S[439]) - J.Yn(p_82, ref S[440]))) < 1.8d))) { if (J.NN(out Val t47, J.Get(self, N.bowled, ref S[441]))) { _ = J.M(t47, N.add, ref S[442], g_105); }
_ = J.M(g_105, N.damage, ref S[443], 1d, p_82, G_81, 9d, true);
}
} } }
}
_ = J.Set(self, N.dodgeT, ref S[445], (J.Gn(self, N.dodgeT, ref S[444]) - J.N(dt_78)));
if (((!J.T(J.Get(self, N.frozen, ref S[446])) && J.T((J.NN(out Val t48, J.Get(input_79, N.pressed, ref S[447])) ? J.Get(t48, N.run, ref S[448]) : default(Val)))) && (mag_86 > 0.2d))) { _ = J.Set(self, N.sprint, ref S[450], !J.T(J.Get(self, N.sprint, ref S[449])));
if (J.T(J.Get(self, N.sprint, ref S[451]))) { _ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[452], J.X(p_82, ref S[453]), (J.Yn(p_82, ref S[454]) + 0.2d), J.Z(p_82, ref S[455])), J.O(L4, 10d, 15985360d, 3d, 0.35d, 0.35d, true));
}
}
if ((mag_86 < 0.2d)) { _ = J.Set(self, N.stillT, ref S[457], J.Add((J.T(out Val t49, J.Get(self, N.stillT, ref S[456])) ? t49 : (Val)(0d)), dt_78));
} else { _ = J.Set(self, N.stillT, ref S[458], 0d);
}
if (((J.N(J.Get(self, N.stillT, ref S[460])) > 0.25d) || J.T(J.Get(self, N.frozen, ref S[461])))) { _ = J.Set(self, N.sprint, ref S[462], false);
}
_ = J.Set(self, N.sprintT, ref S[465], (J.T(J.Get(self, N.sprint, ref S[463])) ? J.Add((J.T(out Val t50, J.Get(self, N.sprintT, ref S[464])) ? t50 : (Val)(0d)), dt_78) : (Val)(0d)));
if ((J.Gn(self, N.flingV, ref S[467]) > 0d)) { _ = J.Set(self, N.flingV, ref S[470], (J.T(J.Get(self, N.grounded, ref S[468])) ? 0d : Lib.Max(0d, (J.Gn(self, N.flingV, ref S[469]) - (J.N(dt_78) * 0.6d)))));
}
double maxSp0_94 = (J.T(J.Get(self, N.longJ, ref S[471])) ? (LONG_V_15 * (J.T(out double t51, J.Gn(G_81, N.longMul, ref S[472])) ? t51 : 1d)) : (((J.T(J.Get(self, N.gliding, ref S[473])) ? (GLIDE_SPEED_22 * J.N((J.T(out Val t52, J.Get(G_81, N.glideSpeedMul, ref S[474])) ? t52 : (Val)(1d)))) : (((RUN_21 * (J.T(out double t53, J.Gn(G_81, N.runMul, ref S[475])) ? t53 : 1d)) * (J.T(out double t54, J.Gn(G_81, N.glimRun, ref S[476])) ? t54 : 1d)) * ((J.T(J.Get(self, N.sprint, ref S[477])) && J.T(J.Get(self, N.grounded, ref S[478]))) ? ((SPRINT_14 * (J.T(out double t55, J.Gn(G_81, N.sprintMul, ref S[479])) ? t55 : 1d)) * (1d + (J.T(J.Get(G_81, N.blades, ref S[480])) ? (Lib.Min(1d, (Lib.Max(0d, (J.N((J.T(out Val t56, J.Get(self, N.sprintT, ref S[481])) ? t56 : (Val)(0d))) - 1d)) / 1.5d)) * 0.25d) : 0d))) : (J.T(J.Get(self, N.sprint, ref S[482])) ? 1.2d : 1d)))) * (J.T(J.Get(self, N.swimming, ref S[483])) ? 0.8d : (J.T(J.Get(self, N.wading, ref S[484])) ? 0.6d : 1d))) * (J.T(out double t57, J.Gn(G_81, N.sandMul, ref S[485])) ? t57 : 1d)));
double maxSp_95 = (((J.Gn(self, N.flingV, ref S[487]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[488]))) ? Lib.Max(maxSp0_94, J.Gn(self, N.flingV, ref S[489])) : maxSp0_94);
if (((J.Gn(self, N.cannonT, ref S[491]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[492])))) { _ = J.Set(self, N.cannonT, ref S[494], (J.Gn(self, N.cannonT, ref S[493]) - J.N(dt_78)));
}
if ((((J.Gn(self, N.dodgeT, ref S[496]) <= 0d) && !J.T(J.Get(self, N.pound, ref S[497]))) && !((J.Gn(self, N.cannonT, ref S[499]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[500]))))) { double acc_106 = (J.T(J.Get(self, N.grounded, ref S[501])) ? (70d * (J.NN(out Val t58, J.Get(G_81, N.slipK, ref S[502])) ? J.N(t58) : 1d)) : (J.T(J.Get(self, N.longJ, ref S[503])) ? 7d : ((J.Gn(self, N.flingV, ref S[505]) > 0d) ? 10d : (J.T(J.Get(self, N.gliding, ref S[506])) ? 30d : 26d))));
double tx_107 = ((wx_91 * mag_86) * maxSp_95);
double tz_108 = ((wz_92 * mag_86) * maxSp_95);
double ddx_109 = (tx_107 - J.Xn(v_83, ref S[507]));
double ddz_110 = (tz_108 - J.Zn(v_83, ref S[508]));
double dl_111 = Lib.Hypot(ddx_109, ddz_110);
double stepA_112 = ((((mag_86 > 0.01d) || J.T(J.Get(self, N.grounded, ref S[509]))) ? acc_106 : ((J.Gn(self, N.flingV, ref S[511]) > 0d) ? 1.5d : 6d)) * J.N(dt_78));
if ((dl_111 <= stepA_112)) { _ = J.Set(v_83, N.x, ref S[512], tx_107);
_ = J.Set(v_83, N.z, ref S[513], tz_108);
} else { _ = J.Set(v_83, N.x, ref S[515], (J.Xn(v_83, ref S[514]) + ((ddx_109 / dl_111) * stepA_112)));
_ = J.Set(v_83, N.z, ref S[517], (J.Zn(v_83, ref S[516]) + ((ddz_110 / dl_111) * stepA_112)));
}
if ((mag_86 > 0.05d)) { double d_113 = (Lib.Atan2(wx_91, wz_92) - J.Gn(self, N.yaw, ref S[518]));
_ = (d_113 = Lib.Atan2(Lib.Sin(d_113), Lib.Cos(d_113)));
_ = J.Set(self, N.yaw, ref S[521], (J.Gn(self, N.yaw, ref S[519]) + (d_113 * Lib.Min(1d, (J.N(dt_78) * (J.T(J.Get(self, N.grounded, ref S[520])) ? 16d : 9d))))));
}
}
if ((!J.T(J.Get(self, N.frozen, ref S[522])) && J.T(J.Get(J.Get(input_79, N.pressed, ref S[523]), N.jump, ref S[524])))) { _ = J.Set(self, N.jumpBuf, ref S[525], 0.13d);
}
_ = J.Set(self, N.jumpBuf, ref S[527], (J.Gn(self, N.jumpBuf, ref S[526]) - J.N(dt_78)));
_ = J.Set(self, N.coyote, ref S[529], (J.Gn(self, N.coyote, ref S[528]) - J.N(dt_78)));
_ = J.Set(self, N.wallT, ref S[531], (J.Gn(self, N.wallT, ref S[530]) - J.N(dt_78)));
if (((((J.Gn(self, N.jumpBuf, ref S[533]) > 0d) && (J.Gn(self, N.coyote, ref S[535]) > 0d)) && (J.Gn(self, N.dodgeT, ref S[537]) > 0d)) && J.T(J.Get(self, N.grounded, ref S[538])))) { double dx_114 = Lib.Sin(J.Gn(self, N.yaw, ref S[539]));
double dz_115 = Lib.Cos(J.Gn(self, N.yaw, ref S[540]));
_ = J.Set(v_83, N.x, ref S[542], ((dx_114 * LONG_V_15) * (J.T(out double t59, J.Gn(G_81, N.longMul, ref S[541])) ? t59 : 1d)));
_ = J.Set(v_83, N.z, ref S[544], ((dz_115 * LONG_V_15) * (J.T(out double t60, J.Gn(G_81, N.longMul, ref S[543])) ? t60 : 1d)));
_ = J.Set(v_83, N.y, ref S[545], LONG_UP_16);
_ = J.Set(self, N.dodgeT, ref S[546], 0d);
_ = J.Set(self, N.longJ, ref S[547], true);
_ = J.Set(self, N.launched, ref S[548], true);
_ = J.Set(self, N.jumpBuf, ref S[549], 0d);
_ = J.Set(self, N.coyote, ref S[550], 0d);
_ = J.Set(self, N.grounded, ref S[551], false);
_ = J.Set(self, N.standingOn, ref S[552], Val.Null);
_ = J.M(self, N.play, ref S[553], "Jump_Idle", 0.05d, true, 1d);
_ = J.Set(self, N.lockT, ref S[554], 0.3d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_audio.sfx_20((Val)("dodge"), 1d);
_ = M_fx.burst_22(p_82, J.O(L4, 14d, 16774096d, 3.5d, 0.4d, 0.34d, true));
} else if (((((((J.Gn(self, N.jumpBuf, ref S[556]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[557]))) && (J.Gn(self, N.wallT, ref S[559]) > 0d)) && (J.Gn(self, N.coyote, ref S[561]) <= 0d)) && !J.T(J.Get(self, N.frozen, ref S[562]))) && !J.T(J.Get(self, N.pound, ref S[563])))) { Val n_116 = J.Get(self, N.wallN, ref S[564]);
_ = J.Set(v_83, N.x, ref S[566], (J.Xn(n_116, ref S[565]) * KICK_OUT_18));
_ = J.Set(v_83, N.z, ref S[568], (J.Zn(n_116, ref S[567]) * KICK_OUT_18));
_ = J.Set(v_83, N.y, ref S[570], (KICK_UP_17 * (J.T(out double t61, J.Gn(G_81, N.kickMul, ref S[569])) ? t61 : 1d)));
_ = J.Set(self, N.yaw, ref S[573], Lib.Atan2(J.Xn(n_116, ref S[571]), J.Zn(n_116, ref S[572])));
_ = J.Set(self, N.wallT, ref S[574], 0d);
_ = J.Set(self, N.jumpBuf, ref S[575], 0d);
_ = J.Set(self, N.longJ, ref S[576], false);
_ = J.Set(self, N.airDodged, ref S[577], false);
_ = J.Set(self, N.airDodges, ref S[578], 0d);
_ = J.Set(self, N.launched, ref S[579], true);
_ = J.Set(self, N.kickT, ref S[580], 0.28d);
_ = J.Set(self, N.clingT, ref S[581], 0d);
_ = J.M(self, N.play, ref S[582], "Jump_Start", 0.05d, true, 1.8d);
_ = J.Set(self, N.lockT, ref S[583], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_input.rumble_8(0.2d, 0.2d, 60d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[584], (J.Xn(p_82, ref S[585]) - (J.Xn(n_116, ref S[586]) * 0.4d)), (J.Yn(p_82, ref S[587]) + 1d), (J.Zn(p_82, ref S[588]) - (J.Zn(n_116, ref S[589]) * 0.4d))), J.O(L5, 10d, 15985360d, 3d, 0.35d, 0.3d));
} else if (((J.Gn(self, N.jumpBuf, ref S[591]) > 0d) && (J.Gn(self, N.coyote, ref S[593]) > 0d))) { double ch_117 = J.Set(self, N.chainN, ref S[598], ((J.T(J.Get(G_81, N.slippers, ref S[594])) && (J.Gn(self, N.hopWin, ref S[596]) > 0d)) ? Lib.Min(2d, ((J.T(out double t62, J.Gn(self, N.chainN, ref S[597])) ? t62 : 0d) + 1d)) : 0d));
_ = J.Set(self, N.jumped, ref S[599], true);
_ = J.Set(v_83, N.y, ref S[603], (((JUMP_V_23 * (J.T(out double t63, J.Gn(G_81, N.glimJump, ref S[600])) ? t63 : 1d)) * (J.T((J.NN(out Val t64, J.Get(G_81, N.charms, ref S[601])) ? J.M(t64, N.on, ref S[602], "crown") : default(Val))) ? 1.12d : 1d)) * (1d + (ch_117 * 0.18d))));
_ = J.Set(self, N.jumpBuf, ref S[604], 0d);
_ = J.Set(self, N.coyote, ref S[605], 0d);
_ = J.Set(self, N.grounded, ref S[606], false);
_ = J.Set(self, N.standingOn, ref S[607], Val.Null);
if (J.T(ch_117)) { _ = M_fx.burst_22(J.M(v3_28, N.set, ref S[608], J.X(p_82, ref S[609]), (J.Yn(p_82, ref S[610]) + 0.2d), J.Z(p_82, ref S[611])), J.O(L4, (10d + (ch_117 * 8d)), 16765040d, (3d + ch_117), 0.45d, 0.34d, true));
_ = M_audio.sfx_20((Val)("chime"), 1d);
}
_ = J.M(self, N.play, ref S[612], "Jump_Start", 0.05d, true, 1.6d);
_ = J.Set(self, N.lockT, ref S[613], 0.16d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_fx.burst_22(p_82, J.O(L4, 8d, 16774096d, 2.5d, 0.35d, 0.3d, true));
} else if ((((((((J.Gn(self, N.jumpBuf, ref S[615]) > 0d) && !J.T(J.Get(self, N.grounded, ref S[616]))) && !J.T(J.Get(self, N.pound, ref S[617]))) && ((J.NN(out Val t67, J.Get(self, N.airJumps, ref S[621])) ? J.N(t67) : (J.T(J.Get(self, N.canDouble, ref S[622])) ? 1d : 0d)) > (J.T(out double t68, J.Gn(self, N.jumpsUsed, ref S[623])) ? t68 : 0d))) && (J.Gn(self, N.coyote, ref S[625]) <= 0d)) && (J.N(J.Get(self, N.airT, ref S[627])) > 0.08d)) && !J.T(J.Get(self, N.frozen, ref S[628])))) { _ = J.Set(v_83, N.y, ref S[629], 11.8d);
_ = J.Set(self, N.jumpBuf, ref S[630], 0d);
_ = J.Set(self, N.doubled, ref S[631], true);
_ = J.Set(self, N.jumpsUsed, ref S[633], ((J.T(out double t69, J.Gn(self, N.jumpsUsed, ref S[632])) ? t69 : 0d) + 1d));
_ = J.Set(self, N.launched, ref S[634], false);
_ = J.Set(self, N.gliding, ref S[635], false);
_ = J.M(self, N.play, ref S[636], "Jump_Start", 0.05d, true, 1.8d);
_ = J.Set(self, N.lockT, ref S[637], 0.14d);
_ = M_audio.sfx_20((Val)("jump"), 1d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(p_82, J.O(L4, 16d, 16773320d, 4d, 0.45d, 0.35d, true));
}



if (((((!J.T(J.Get(J.Get(input_79, N.held, ref S[638]), N.jump, ref S[639])) && (J.Yn(v_83, ref S[641]) > 0d)) && !J.T(J.Get(self, N.grounded, ref S[642]))) && (J.N(J.Get(self, N.lift, ref S[644])) <= 0d)) && !J.T(J.Get(self, N.launched, ref S[645])))) { _ = J.Set(v_83, N.y, ref S[648], (J.Yn(v_83, ref S[646]) - (J.Yn(v_83, ref S[647]) * Lib.Min(1d, (J.N(dt_78) * 9d)))));
}
Val wasGliding_96 = J.Get(self, N.gliding, ref S[649]);
_ = J.Set(self, N.gliding, ref S[665], (J.T(out Val t70, (J.T(out Val t71, (J.T(out Val t72, (J.T(out Val t73, (J.T(out Val t74, (J.T(out Val t75, (J.T(out Val t76, (J.T(out Val t77, (J.T(out Val t78, (Val)(!J.T(J.Get(self, N.grounded, ref S[650])))) ? J.Get(self, N.canGlide, ref S[651]) : t78)) ? J.Get(J.Get(input_79, N.held, ref S[652]), N.jump, ref S[653]) : t77)) ? (Val)((J.Yn(v_83, ref S[655]) < 1d)) : t76)) ? (Val)((J.Gn(self, N.dodgeT, ref S[657]) <= 0d)) : t75)) ? (Val)(!J.T(J.Get(self, N.frozen, ref S[658]))) : t74)) ? (Val)((J.N(J.Get(self, N.airT, ref S[660])) > 0.12d)) : t73)) ? (Val)(!J.T(J.Get(self, N.pound, ref S[661]))) : t72)) ? (Val)(!J.T(J.Get(self, N.longJ, ref S[662]))) : t71)) ? (Val)(!(J.Gn(self, N.cannonT, ref S[664]) > 0d)) : t70));
if ((J.T(J.Get(self, N.gliding, ref S[666])) && !J.T(wasGliding_96))) { _ = M_audio.sfx_20((Val)("glide"), 1d);
}
if (!J.T(J.Get(self, N.grounded, ref S[667]))) { _ = J.Set(self, N.airT, ref S[669], J.Add(J.Get(self, N.airT, ref S[668]), dt_78));
if ((J.T(J.Get(self, N.gliding, ref S[670])) && (J.Yn(v_83, ref S[673]) <= ((-GLIDE_SINK_26) * J.N((J.T(out Val t80, J.Get(G_81, N.glideMul, ref S[674])) ? t80 : (Val)(1d))))))) { _ = J.Set(v_83, N.y, ref S[678], (J.Yn(v_83, ref S[675]) + ((((-GLIDE_SINK_26) * J.N((J.T(out Val t81, J.Get(G_81, N.glideMul, ref S[676])) ? t81 : (Val)(1d)))) - J.Yn(v_83, ref S[677])) * Lib.Min(1d, (J.N(dt_78) * 12d)))));
} else if (!J.T(J.Get(self, N.pound, ref S[679]))) { _ = J.Set(v_83, N.y, ref S[684], (J.Yn(v_83, ref S[680]) - ((((J.Yn(v_83, ref S[682]) > 0d) ? G_UP_24 : G_DOWN_25) * (J.T(out double t82, J.Gn(G_81, N.gravK, ref S[683])) ? t82 : 1d)) * J.N(dt_78))));
}

if ((J.N(J.Get(self, N.lift, ref S[686])) > 0d)) { _ = J.Set(v_83, N.y, ref S[690], (J.Yn(v_83, ref S[687]) + ((J.N(J.Get(self, N.lift, ref S[688])) - J.Yn(v_83, ref S[689])) * Lib.Min(1d, (J.N(dt_78) * 6d)))));
}
if ((J.Yn(v_83, ref S[692]) < (-45d))) { _ = J.Set(v_83, N.y, ref S[693], (-45d));
}
if ((J.Yn(v_83, ref S[695]) < 0d)) { _ = J.Set(self, N.launched, ref S[696], false);
}
}
_ = J.Set(self, N.lift, ref S[697], 0d);
_ = J.Set(p_82, N.x, ref S[700], (J.Xn(p_82, ref S[698]) + (J.Xn(v_83, ref S[699]) * J.N(dt_78))));
_ = J.Set(p_82, N.z, ref S[703], (J.Zn(p_82, ref S[701]) + (J.Zn(v_83, ref S[702]) * J.N(dt_78))));
_ = J.Set(p_82, N.y, ref S[706], (J.Yn(p_82, ref S[704]) + (J.Yn(v_83, ref S[705]) * J.N(dt_78))));
{ Arr t83 = J.It(Lib.Quick_near(M_world.colliders_154, p_82, J.Get(G_81, N.time, ref S[707]))); for (int it83 = 0; it83 < t83.n; it83++) { Val c_118 = t83.a[it83];
{ if ((((J.Yn(p_82, ref S[710]) > J.N(J.Get(c_118, N.top, ref S[711]))) || J.T(J.Get(c_118, N.camOnly, ref S[712]))) || (J.Yn(p_82, ref S[715]) < J.N((J.NN(out Val t85, J.Get(c_118, N.bottom, ref S[716])) ? t85 : (Val)((-1000000000d))))))) { continue;
}
double dx_119 = (J.Xn(p_82, ref S[717]) - J.Xn(c_118, ref S[718]));
double dz_120 = (J.Zn(p_82, ref S[719]) - J.Zn(c_118, ref S[720]));
double rr_121 = (J.Gn(c_118, N.r, ref S[721]) + 0.45d);
double d2_122 = ((dx_119 * dx_119) + (dz_120 * dz_120));
if (((d2_122 < (rr_121 * rr_121)) && (d2_122 > 0.000001d))) { double d_123 = Math.Sqrt(d2_122);
_ = J.Set(p_82, N.x, ref S[723], (J.Xn(c_118, ref S[722]) + ((dx_119 / d_123) * rr_121)));
_ = J.Set(p_82, N.z, ref S[725], (J.Zn(c_118, ref S[724]) + ((dz_120 / d_123) * rr_121)));
_ = J.M(self, N.touchWall, ref S[726], (dx_119 / d_123), (dz_120 / d_123), J.Get(c_118, N.r, ref S[727]));
}
} } }
{ Arr t86 = J.It(Lib.Quick_near(J.Get(G_81, N.platforms, ref S[728]), p_82, J.Get(G_81, N.time, ref S[729]))); for (int it86 = 0; it86 < t86.n; it86++) { Val c_124 = t86.a[it86];
{ if (((!J.T(J.Get(c_124, N.solid, ref S[730])) || (J.Yn(p_82, ref S[733]) > (J.N(J.Get(c_124, N.top, ref S[734])) - 0.45d))) || (J.Yn(p_82, ref S[737]) < J.N((J.NN(out Val t88, J.Get(c_124, N.bottom, ref S[738])) ? t88 : (Val)((-1000000000d))))))) { continue;
}
double dx_125 = (J.Xn(p_82, ref S[739]) - J.Xn(c_124, ref S[740]));
double dz_126 = (J.Zn(p_82, ref S[741]) - J.Zn(c_124, ref S[742]));
double rr_127 = (J.Gn(c_124, N.r, ref S[743]) + 0.4d);
double d2_128 = ((dx_125 * dx_125) + (dz_126 * dz_126));
if (((d2_128 < (rr_127 * rr_127)) && (d2_128 > 0.000001d))) { double d_129 = Math.Sqrt(d2_128);
_ = J.Set(p_82, N.x, ref S[745], (J.Xn(c_124, ref S[744]) + ((dx_125 / d_129) * rr_127)));
_ = J.Set(p_82, N.z, ref S[747], (J.Zn(c_124, ref S[746]) + ((dz_126 / d_129) * rr_127)));
_ = J.M(self, N.touchWall, ref S[748], (dx_125 / d_129), (dz_126 / d_129), J.Get(c_124, N.r, ref S[749]));
}
} } }
if (J.T(J.Get(self, N.grounded, ref S[750]))) { _ = J.Set(self, N.clingT, ref S[751], 0d);
} else if ((((((J.T(J.Get(G_81, N.bracers, ref S[752])) && (J.Gn(self, N.wallT, ref S[754]) > 0.15d)) && (J.Yn(v_83, ref S[756]) < (-1.5d))) && (J.N((J.T(out Val t90, J.Get(self, N.clingT, ref S[758])) ? t90 : (Val)(0d))) < 1.4d)) && !J.T(J.Get(self, N.pound, ref S[759]))) && !J.T(J.Get(self, N.gliding, ref S[760])))) { _ = J.Set(v_83, N.y, ref S[761], (-1.5d));
_ = J.Set(self, N.clingT, ref S[763], J.Add((J.T(out Val t91, J.Get(self, N.clingT, ref S[762])) ? t91 : (Val)(0d)), dt_78));
_ = J.Set(self, N.wallT, ref S[764], 0.2d);
if ((Lib.Random() < (J.N(dt_78) * 12d))) { _ = M_fx.spawn_19(p_82, J.O(L6, 0d, 1d, 0d), J.O(L7, 13152400d, 0.4d, 0.25d));
}
}

Val t92 = J.M(self, N.floorAt, ref S[765], J.X(p_82, ref S[766]), J.Z(p_82, ref S[767]), J.Y(p_82, ref S[768]), G_81);
Val gy_97 = J.Get(t92, N.gy, ref S[769]);
Val on_98 = J.Get(t92, N.on, ref S[770]);
Val wasGrounded_99 = J.Get(self, N.grounded, ref S[771]);
if (((((J.Yn(v_83, ref S[773]) <= 0d) && J.T(on_98)) && J.T(J.Get(on_98, N.bounce, ref S[774]))) && (J.Yn(p_82, ref S[776]) <= J.N(J.Add(gy_97, (Val)(0.001d)))))) { _ = J.Set(p_82, N.y, ref S[777], gy_97);
_ = J.Set(v_83, N.y, ref S[779], J.Get(on_98, N.bounce, ref S[778]));
if (J.T(J.Get(on_98, N.fling, ref S[780]))) { _ = J.Set(v_83, N.y, ref S[784], (J.Yn(v_83, ref S[781]) * J.N((J.T(out Val t93, J.Get(J.Get(on_98, N.fling, ref S[782]), N.up, ref S[783])) ? t93 : (Val)(1d)))));
_ = J.Set(v_83, N.x, ref S[787], J.X(J.Get(on_98, N.fling, ref S[785]), ref S[786]));
_ = J.Set(v_83, N.z, ref S[790], J.Z(J.Get(on_98, N.fling, ref S[788]), ref S[789]));
_ = J.Set(self, N.longJ, ref S[791], true);
_ = J.Set(self, N.yaw, ref S[796], Lib.Atan2(J.Xn(J.Get(on_98, N.fling, ref S[792]), ref S[793]), J.Zn(J.Get(on_98, N.fling, ref S[794]), ref S[795])));
}
_ = J.Set(self, N.doubled, ref S[797], false);
_ = J.Set(self, N.jumpsUsed, ref S[798], 0d);
_ = J.Set(self, N.grounded, ref S[799], false);
_ = J.Set(self, N.standingOn, ref S[800], Val.Null);
_ = J.Set(self, N.launched, ref S[801], true);
_ = J.Set(self, N.airDodged, ref S[802], false);
_ = J.Set(self, N.airDodges, ref S[803], 0d);
_ = J.Set(self, N.gustJumped, ref S[804], false);
_ = J.Set(self, N.airT, ref S[805], 0.2d);
_ = J.Set(self, N.coyote, ref S[806], 0d);
_ = J.Set(on_98, N.bounceT, ref S[807], 0.35d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[808], J.X(p_82, ref S[809]), J.Add(gy_97, (Val)(0.1d)), J.Z(p_82, ref S[810])), J.O(L4, 10d, 10217594d, 3d, 0.4d, 0.3d, true));
} else if (((J.Yn(v_83, ref S[812]) <= 0d) && ((J.Yn(p_82, ref S[814]) <= J.N(J.Add(gy_97, (Val)(0.001d)))) || (J.T(wasGrounded_99) && ((J.Yn(p_82, ref S[816]) - J.N(gy_97)) < 0.55d))))) { if (!J.T(wasGrounded_99)) { _ = J.Set(self, N.hopWin, ref S[818], (J.T(J.Get(self, N.jumped, ref S[817])) ? 0.22d : 0d));
_ = J.Set(self, N.jumped, ref S[819], false);
bool hard_130 = (J.Yn(v_83, ref S[821]) < (-16d));
if ((J.N(J.Get(self, N.airT, ref S[823])) > 0.25d)) { _ = M_audio.sfx_20((Val)("land"), 1d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[824], J.X(p_82, ref S[825]), J.Add(gy_97, (Val)(0.1d)), J.Z(p_82, ref S[826])), J.O(L4, (hard_130 ? 16d : 8d), 15985360d, (hard_130 ? 4d : 2.4d), 0.4d, 0.34d, true));
if (hard_130) { _ = M_input.rumble_8(0.5d, 0.3d, 90d);
_ = J.M(G_81, N.shake, ref S[827], 0.25d);
}
_ = J.Set(self, N.landT, ref S[828], 0.12d);
}
}
if (J.T(J.Get(self, N.pound, ref S[829]))) { _ = J.M(self, N.poundLand, ref S[830], G_81, gy_97);
_ = J.Set(self, N.spring, ref S[832], !!J.T(J.Get(G_81, N.springcap, ref S[831])));
}
_ = J.Set(self, N.longJ, ref S[833], false);
_ = J.Set(p_82, N.y, ref S[834], gy_97);
_ = J.Set(v_83, N.y, ref S[835], 0d);
_ = J.Set(self, N.grounded, ref S[836], true);
_ = J.Set(self, N.coyote, ref S[837], 0.12d);
_ = J.Set(self, N.steamHop, ref S[838], false);
_ = J.Set(self, N.airDodged, ref S[839], false);
_ = J.Set(self, N.airDodges, ref S[840], 0d);
_ = J.Set(self, N.doubled, ref S[841], false);
_ = J.Set(self, N.jumpsUsed, ref S[842], 0d);
_ = J.Set(self, N.gustJumped, ref S[843], false);
_ = J.Set(self, N.standingOn, ref S[844], on_98);
_ = J.Set(self, N.airT, ref S[845], 0d);
_ = J.Set(self, N.launched, ref S[846], false);
_ = J.Set(self, N.cannonT, ref S[847], 0d);
if ((J.T(on_98) && J.T(J.Get(on_98, N.vy, ref S[848])))) { _ = J.Set(p_82, N.y, ref S[850], J.Get(on_98, N.top, ref S[849]));
}
if (J.T(J.Get(self, N.spring, ref S[851]))) { _ = J.Set(self, N.spring, ref S[852], false);
_ = J.Set(v_83, N.y, ref S[853], 15d);
_ = J.Set(self, N.grounded, ref S[854], false);
_ = J.Set(self, N.standingOn, ref S[855], Val.Null);
_ = J.Set(self, N.launched, ref S[856], true);
_ = M_audio.sfx_20((Val)("pop"), 1d);
}
} else { if (J.T(wasGrounded_99)) { _ = J.Set(self, N.airT, ref S[857], 0d);
}
_ = J.Set(self, N.grounded, ref S[858], false);
_ = J.Set(self, N.standingOn, ref S[859], Val.Null);
}

_ = J.Set(self, N.wading, ref S[864], (J.T(out Val t94, J.Get(self, N.grounded, ref S[860])) ? (Val)(M_world.inWater_146(J.Xn(p_82, ref S[861]), J.Zn(p_82, ref S[862]), J.Yn(p_82, ref S[863]))) : t94));
{ Val was_131 = J.Get(self, N.swimming, ref S[865]);
Val w_132 = ((J.T(J.Get(self, N.wading, ref S[866])) && !J.T(J.Get(self, N.standingOn, ref S[867]))) ? M_world.lakeAt_145(J.Xn(p_82, ref S[868]), J.Zn(p_82, ref S[869]), false) : Val.Null);
_ = J.Set(self, N.swimming, ref S[875], (J.T(out Val t95, J.Get(self, N.grounded, ref S[870])) ? (Val)((!!J.T((J.NN(out Val t97, J.Get(self, N.standingOn, ref S[871])) ? J.Get(t97, N.swim, ref S[872]) : default(Val))) || (!!J.T(w_132) && (J.N(J.Get(w_132, N.depth, ref S[874])) > 1.1d)))) : t95));
if ((((J.T(J.Get(self, N.swimming, ref S[876])) && !J.T(was_131)) && !J.T(wasGrounded_99)) && J.T(w_132))) { _ = M_audio.sfx_20((Val)("splash"), 1d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[877], J.X(p_82, ref S[878]), J.Y(w_132, ref S[879]), J.Z(p_82, ref S[880])), J.O(L8, 30d, 15006463d, 6d, 0.7d, 0.5d, 4d));
}
}
if ((((J.T(J.Get(self, N.grounded, ref S[881])) && !J.T(J.Get(self, N.standingOn, ref S[882]))) && (J.Set(self, N.safeT, ref S[886], (J.Gn(self, N.safeT, ref S[885]) - J.N(dt_78))) <= 0d)) && (M_world.distToEdge_151(J.Xn(p_82, ref S[889]), J.Zn(p_82, ref S[890])) > 2.2d))) { _ = J.Set(self, N.safeT, ref S[891], 0.4d);
_ = J.M(J.Get(self, N.lastSafe, ref S[892]), N.copy, ref S[893], p_82);
}
_ = J.Set(J.Get(J.Get(self, N.root, ref S[897]), N.rotation, ref S[898]), N.y, ref S[899], J.Get(self, N.yaw, ref S[896]));
double sp_100 = Lib.Hypot(J.Xn(v_83, ref S[900]), J.Zn(v_83, ref S[901]));
double tilt_101 = (J.T(J.Get(self, N.gliding, ref S[902])) ? 0.5d : 0d);
_ = J.Set(J.Tmp(out Val t99, J.Get(J.Get(self, N.model, ref S[903]), N.rotation, ref S[904])), N.x, ref S[909], (J.Xn(t99, ref S[905]) + ((tilt_101 - J.Xn(J.Get(J.Get(self, N.model, ref S[906]), N.rotation, ref S[907]), ref S[908])) * Lib.Min(1d, (J.N(dt_78) * 8d)))));
_ = J.Set(J.Get(self, N.sail, ref S[912]), N.visible, ref S[913], J.Get(self, N.gliding, ref S[911]));
if (J.T(J.Get(self, N.gliding, ref S[914]))) { _ = J.Set(J.Get(J.Get(self, N.sail, ref S[917]), N.rotation, ref S[918]), N.x, ref S[919], (-1.1d));
_ = J.Set(J.Get(J.Get(self, N.sail, ref S[923]), N.scale, ref S[924]), N.x, ref S[925], (1d + (Lib.Sin((J.N(J.Get(G_81, N.time, ref S[922])) * 9d)) * 0.04d)));
if ((Lib.Random() < 0.5d)) { _ = M_fx.spawn_19(J.M(v3_28, N.set, ref S[926], (J.Xn(p_82, ref S[927]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(p_82, ref S[928]) + 1.6d), (J.Zn(p_82, ref S[929]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L6, 0d, 0.5d, 0d), J.O(L7, 10481663d, 0.5d, 0.22d));
}
}
double sq_102 = ((J.N(J.Get(self, N.landT, ref S[931])) > 0d) ? (1d - (J.N(J.Get(self, N.landT, ref S[932])) * 1.6d)) : 1d);
_ = J.M(J.Get(J.Get(self, N.model, ref S[933]), N.scale, ref S[934]), N.set, ref S[935], (M_hero.HERO_SCALE_9 / Math.Sqrt(sq_102)), (M_hero.HERO_SCALE_9 * sq_102), (M_hero.HERO_SCALE_9 / Math.Sqrt(sq_102)));
if ((J.Gn(self, N.lockT, ref S[937]) <= 0d)) { if (J.T(J.Get(self, N.grounded, ref S[938]))) { if ((sp_100 > 0.6d)) { if (((J.T(J.Get(self, N.sprint, ref S[939])) && (sp_100 > RUN_21)) && (Lib.Random() < (J.N(dt_78) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_28, N.set, ref S[940], (J.Xn(p_82, ref S[941]) - (Lib.Sin(J.Gn(self, N.yaw, ref S[942])) * 0.5d)), (J.Yn(p_82, ref S[943]) + 0.1d), (J.Zn(p_82, ref S[944]) - (Lib.Cos(J.Gn(self, N.yaw, ref S[945])) * 0.5d))), J.O(L6, 0d, 0.6d, 0d), J.O(L7, ((J.T(J.Get(G_81, N.blades, ref S[946])) && (J.N(J.Get(self, N.sprintT, ref S[948])) > 2.5d)) ? 12575990d : 15260864d), 0.45d, 0.35d));
}
_ = J.M(self, N.play, ref S[949], (J.T(J.Get(self, N.sprint, ref S[950])) ? "Running_B" : "Running_A"), 0.12d, false, (0.75d + ((Lib.Min(sp_100, (RUN_21 * 1.1d)) / RUN_21) * 0.55d)));
if ((J.Set(self, N.stepT, ref S[954], (J.Gn(self, N.stepT, ref S[953]) - (J.N(dt_78) * sp_100))) <= 0d)) { _ = J.Set(self, N.stepT, ref S[955], 2.6d);
_ = M_audio.sfx_20((Val)("step"), 1d);
if (J.T(J.Get(self, N.wading, ref S[956]))) { _ = M_fx.burst_22(p_82, J.O(L9, 5d, 12580095d, 2d, 0.4d, 0.3d, true, 1d));
} else { _ = M_fx.spawn_19(J.M(v3_28, N.set, ref S[957], J.X(p_82, ref S[958]), (J.Yn(p_82, ref S[959]) + 0.1d), J.Z(p_82, ref S[960])), J.O(L6, 0d, 0.6d, 0d), J.O(L7, 14208952d, 0.35d, 0.3d));
}
}
} else { _ = J.M(self, N.play, ref S[961], "Idle", 0.2d);
}
} else { _ = J.M(self, N.play, ref S[962], "Jump_Idle", 0.15d, false, (J.T(J.Get(self, N.gliding, ref S[963])) ? 0.5d : 1d));
}
}
if ((J.T(J.Get(self, N.swimming, ref S[964])) && (J.Gn(self, N.lockT, ref S[966]) <= 0d))) { _ = J.M(self, N.play, ref S[967], "Jump_Idle", 0.2d, false, 0.6d);
}
{ double go_133 = (((J.T(J.Get(self, N.swimming, ref S[968])) && (sp_100 > 1d)) && (J.Gn(self, N.lockT, ref S[970]) <= 0d)) ? 1d : 0d);
_ = J.Set(self, N.swimK, ref S[973], ((J.T(out double t103, J.Gn(self, N.swimK, ref S[971])) ? t103 : 0d) + ((go_133 - (J.T(out double t104, J.Gn(self, N.swimK, ref S[972])) ? t104 : 0d)) * Lib.Min(1d, (J.N(dt_78) * 7d)))));
_ = J.Set(self, N.treadK, ref S[979], ((J.T(out double t105, J.Gn(self, N.treadK, ref S[974])) ? t105 : 0d) + ((((J.T(J.Get(self, N.swimming, ref S[975])) && (J.Gn(self, N.lockT, ref S[977]) <= 0d)) ? 1d : 0d) - (J.T(out double t106, J.Gn(self, N.treadK, ref S[978])) ? t106 : 0d)) * Lib.Min(1d, (J.N(dt_78) * 9d)))));
if (!J.T(J.Get(self, N.grounded, ref S[980]))) { _ = J.Set(self, N.swimK, ref S[982], J.Set(self, N.treadK, ref S[981], 0d));
}
double k_134 = J.Gn(self, N.swimK, ref S[983]);
double lie_135 = (1.1d * k_134);
if ((k_134 > 0.01d)) { _ = J.Set(J.Get(J.Get(self, N.model, ref S[986]), N.rotation, ref S[987]), N.x, ref S[988], lie_135);
}
_ = J.Set(J.Get(J.Get(self, N.model, ref S[991]), N.position, ref S[992]), N.z, ref S[993], ((-1d) * Lib.Sin(lie_135)));
if ((J.Gn(self, N.treadK, ref S[995]) > 0.01d)) { _ = J.Set(J.Get(J.Get(self, N.model, ref S[1000]), N.position, ref S[1001]), N.y, ref S[1002], (((J.Gn(self, N.treadK, ref S[998]) * Lib.Sin((J.N(J.Get(G_81, N.time, ref S[999])) * 2.6d))) * 0.06d) + (0.66d * k_134)));
}
if (((k_134 > 0.5d) && (J.Set(self, N.wakeT, ref S[1006], ((J.T(out double t111, J.Gn(self, N.wakeT, ref S[1005])) ? t111 : 0d) - (J.N(dt_78) * sp_100))) <= 0d))) { _ = J.Set(self, N.wakeT, ref S[1007], 3.4d);
_ = M_audio.sfx_20((Val)("splash"), 0.35d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[1008], (J.Xn(p_82, ref S[1009]) + (Lib.Sin(J.Gn(self, N.yaw, ref S[1010])) * 0.9d)), (J.Yn(p_82, ref S[1011]) + 0.8d), (J.Zn(p_82, ref S[1012]) + (Lib.Cos(J.Gn(self, N.yaw, ref S[1013])) * 0.9d))), J.O(L8, 7d, 15006463d, 2.2d, 0.45d, 0.32d, 1.5d));
}
}
_ = J.Set(J.Get(self, N.model, ref S[1020]), N.visible, ref S[1021], !(((J.Gn(self, N.iframes, ref S[1016]) > 0d) && (J.Gn(self, N.hurtT, ref S[1018]) > 0d)) && ((Math.Floor((J.N(J.Get(G_81, N.time, ref S[1019])) * 20d)) % 2d) == 0d)));
_ = J.M(J.Get(self, N.mixer, ref S[1022]), N.update, ref S[1023], dt_78);
if (J.NN(out Val t113, J.Get(self, N.look, ref S[1024]))) { _ = J.M(t113, N.update, ref S[1025], dt_78, G_81); }
return default(Val);
}
public static Val Player_30_hurt(Val self, Val from_136, Val G_137) { if (((J.Gn(self, N.iframes, ref S[1027]) > 0d) || J.T(J.Get(self, N.frozen, ref S[1028])))) { return (Val)(false);
}
if ((J.T((J.NN(out Val t114, J.Get(G_137, N.charms, ref S[1029])) ? J.M(t114, N.on, ref S[1030], "halo") : default(Val))) && ((J.N(J.Get(G_137, N.time, ref S[1033])) - J.N((J.NN(out Val t116, J.Get(G_137, N.haloT, ref S[1034])) ? t116 : (Val)((-99d))))) > 30d))) { _ = J.Set(G_137, N.haloT, ref S[1036], J.Get(G_137, N.time, ref S[1035]));
_ = J.Set(self, N.iframes, ref S[1037], 1.1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[1038], J.X(J.Get(self, N.pos, ref S[1039]), ref S[1040]), (J.Yn(J.Get(self, N.pos, ref S[1041]), ref S[1042]) + 1d), J.Z(J.Get(self, N.pos, ref S[1043]), ref S[1044])), J.O(L4, 30d, 12101887d, 6d, 0.5d, 0.4d, true));
_ = J.M(J.Get(G_137, N.ui, ref S[1045]), N.hint, ref S[1046], "The Halo Charm turned the blow aside.", 2.5d);
return (Val)(false);
}
if (J.T((J.NN(out Val t117, J.Get(G_137, N.glim, ref S[1047])) ? J.M(t117, N.shield, ref S[1048]) : default(Val)))) { _ = J.Set(self, N.iframes, ref S[1049], 1.4d);
double dx_141 = (J.Xn(J.Get(self, N.pos, ref S[1050]), ref S[1051]) - J.Xn(from_136, ref S[1052]));
double dz_142 = (J.Zn(J.Get(self, N.pos, ref S[1053]), ref S[1054]) - J.Zn(from_136, ref S[1055]));
double d_143 = (J.T(out double t118, Lib.Hypot(dx_141, dz_142)) ? t118 : 1d);
_ = J.M(J.Get(self, N.vel, ref S[1056]), N.set, ref S[1057], ((dx_141 / d_143) * 9d), 6d, ((dz_142 / d_143) * 9d));
_ = J.Set(self, N.grounded, ref S[1058], false);
_ = J.Set(self, N.dodgeT, ref S[1059], 0.14d);
return (Val)(false);
}
_ = J.Set(self, N.hp, ref S[1061], (J.Gn(self, N.hp, ref S[1060]) - 1d));
_ = J.Set(self, N.iframes, ref S[1062], 1.1d);
_ = J.Set(self, N.hurtT, ref S[1063], 1.1d);
_ = M_audio.sfx_20((Val)("hurt"), 1d);
_ = M_input.rumble_8(0.9d, 0.6d, 200d);
_ = J.M(G_137, N.shake, ref S[1064], 0.5d);
double dx_138 = (J.Xn(J.Get(self, N.pos, ref S[1065]), ref S[1066]) - J.Xn(from_136, ref S[1067]));
double dz_139 = (J.Zn(J.Get(self, N.pos, ref S[1068]), ref S[1069]) - J.Zn(from_136, ref S[1070]));
double d_140 = (J.T(out double t119, Lib.Hypot(dx_138, dz_139)) ? t119 : 1d);
if (!J.T((J.NN(out Val t120, J.Get(G_137, N.charms, ref S[1071])) ? J.M(t120, N.on, ref S[1072], "horn") : default(Val)))) { _ = J.Set(J.Get(self, N.vel, ref S[1074]), N.x, ref S[1075], ((dx_138 / d_140) * 11d));
_ = J.Set(J.Get(self, N.vel, ref S[1077]), N.z, ref S[1078], ((dz_139 / d_140) * 11d));
_ = J.Set(J.Get(self, N.vel, ref S[1080]), N.y, ref S[1081], 7d);
_ = J.Set(self, N.grounded, ref S[1082], false);
_ = J.Set(self, N.dodgeT, ref S[1083], 0.18d);
}
_ = J.M(self, N.oneShot, ref S[1084], "Hit_A", 0.3d);
_ = M_fx.burst_22(J.M(v3_28, N.set, ref S[1085], J.X(J.Get(self, N.pos, ref S[1086]), ref S[1087]), (J.Yn(J.Get(self, N.pos, ref S[1088]), ref S[1089]) + 1d), J.Z(J.Get(self, N.pos, ref S[1090]), ref S[1091])), J.O(L5, 14d, 16738938d, 5d, 0.5d, 0.4d));
return (Val)(true);
}
}
}
