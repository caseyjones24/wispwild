// Written by unity/tools/translate from src/morning.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_morning {
static readonly Site[] S = new Site[877];
static readonly Lit L0 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L1 = new Lit(N.vertexColors, N.side);
static readonly Lit L2 = new Lit(N.color, N.fog);
static readonly Lit L3 = new Lit(N.x, N.y, N.z);
static readonly Lit L4 = new Lit(N.color, N.life, N.size);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L6 = new Lit(N.html, N.act);
public static Val v_18;
public static Val APRON_21;
public static Val BACK_22;
public static Val LARK_23;
public static Val SABLE_24;
public static readonly Cls Morning_25 = new Cls("Morning");
static Arr kept216;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_18 = default(Val); APRON_21 = default(Val); BACK_22 = default(Val); LARK_23 = default(Val); SABLE_24 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_beasts.Init();
M_balloon.Init();
M_kin.Init();
M_cottage.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_18 = (Val)new Three.Vector3();
APRON_21 = J.A(J.A("sable", "It's my turn.", "It's been my turn for eighteen years."), J.A("lark", "You hate getting up."), J.A("sable", "I know. It's going to be awful."), J.A("orrin", "I told you Sable was coming, and I knew it wasn't true.", "And I could have stayed. It was my turn too."), J.A("lark", "...", "Hold my hat."));
BACK_22 = J.A(J.A("Lark", J.A("Don't move.")), J.A("Ember", J.A("Why's everyone so quiet?")), J.A("Lark", J.A("Oh, look at you. You're tiny.")), J.A("Ember", J.A("I'm medium.", "Did I miss it?")), J.A("Lark", J.A("No. No, it's still going. And there's another one tomorrow.")), J.A("Ember", J.A("There's ANOTHER one?")));
LARK_23 = J.A(J.A("I slept in. Until nine! Nobody came to get me. I lay there waiting to be in trouble."), J.A("Brannoch asked me to supper. I don't think either of us will say very much."), J.A("I look up every morning. It was a bit late today. I could hear Sable swearing from here."), J.A("It lands in the lake first, from here. I never knew that. I only ever saw it going."), J.A("I had two bowls of soup. I'd forgotten that you get hungry again. It's wonderful."));
SABLE_24 = J.A(J.A("Sit down, it's nearly ready. Don't look at the pan."), J.A("Up at four. Every day! Eighteen years she did this, and I complained about a roof."), J.A("I burned the oatmeal. I'm at the actual sun, and I've burned the oatmeal."), J.A("I wave at the house, when it goes past. Tell her I wave. She'll know."), J.A("On a clear night, look the wrong way, out past the last island. There's a light out there. It showed up the night of the rocket. It isn't one of ours."));
Morning_25.Setup(default(Val));
Morning_25.ctor = (Fn)J.F2(Morning_25_ctor).o;
Morning_25.Method(N.start, J.F0(Morning_25_start));
Morning_25.Method(N.yard, J.F0(Morning_25_yard));
Morning_25.Method(N.stop, J.F0(Morning_25_stop));
Morning_25.Method(N.again, J.F0(Morning_25_again));
Morning_25.Getter(N.still, J.F0(Morning_25_get_still));
Morning_25.Method(N.next, J.F0(Morning_25_next));
Morning_25.Method(N.build, J.F0(Morning_25_build));
Morning_25.Method(N.ship, J.F0(Morning_25_ship));
Morning_25.Method(N.shipStep, J.F0(Morning_25_shipStep));
Morning_25.Method(N.dent, J.F0(Morning_25_dent));
Morning_25.Method(N.swing, J.F1(Morning_25_swing));
Morning_25.Method(N.dentStep, J.F1(Morning_25_dentStep));
Morning_25.Method(N.roof, J.F0(Morning_25_roof));
Morning_25.Method(N.finish, J.F0(Morning_25_finish));
Morning_25.Method(N.settle, J.F0(Morning_25_settle));
Morning_25.Method(N.after, J.F1(Morning_25_after));
Morning_25.Method(N.talkTo, J.F1(Morning_25_talkTo));
Morning_25.Method(N.once, J.F2(Morning_25_once));
Morning_25.Method(N.update, J.F1(Morning_25_update));
return default(Val);
}
public static Val Morning_25_ctor(Val self, Val G_31, Val D_32) { _ = J.Set(self, N.G, ref S[0], G_31);
_ = J.Set(self, N.D, ref S[1], D_32);
_ = J.Set(self, N.gloom, ref S[2], 0d);
_ = J.Set(self, N.mode, ref S[3], Val.Null);
_ = J.Set(self, N.t, ref S[4], 0d);
_ = J.Set(self, N.n, ref S[5], 0d);
return default(Val);
}
public static Val Morning_25_start(Val self) { Val G_33 = J.Get(self, N.G, ref S[6]);
Val D_34 = J.Get(self, N.D, ref S[7]);
Val C_35 = J.Set(self, N.C, ref S[10], J.M(J.Get(D_34, N.yard, ref S[8]), N.spot, ref S[9]));
_ = J.Set(self, N.gloom, ref S[11], 0d);
_ = J.Set(self, N.said, ref S[12], (Val)J.O0());
_ = J.Set(self, N.C, ref S[13], C_35);
if (J.Eq(J.Get(G_33, N.level, ref S[14]), (Val)("home"))) { _ = J.M(self, N.yard, ref S[15]);
} else { _ = J.M(D_34, N.move, ref S[16], "home", "Morning", J.F0((_3) => { return default(Val);
}), J.F0((_4) => J.M(self, N.yard, ref S[17])));
}
return default(Val);
}
public static Val Morning_25_yard(Val self) { Val G_36 = default(Val);
Val D_37 = default(Val);
Val C_39 = default(Val);
G_36 = J.Get(self, N.G, ref S[18]);
D_37 = J.Get(self, N.D, ref S[19]);
Val Y_38 = J.Get(D_37, N.yard, ref S[20]);
C_39 = J.Get(self, N.C, ref S[21]);
Val L_40 = J.Get(D_37, N.lark, ref S[22]);
Val pl_41 = J.Get(G_36, N.player, ref S[23]);
Val k_42 = J.Get(G_36, N.keeper, ref S[24]);
if (!J.T(J.Get(Y_38, N.built, ref S[25]))) { _ = J.M(Y_38, N.build, ref S[26]);
}
_ = J.M(D_37, N.person, ref S[27], L_40, J.M(Y_38, N.on, ref S[28], J.X(C_39, ref S[29]), (J.Zn(C_39, ref S[30]) - 1.6d)), J.Get(pl_41, N.pos, ref S[31]), "home");
_ = J.M(Y_38, N.dress, ref S[32]);
_ = J.Set(D_37, N.sable, ref S[33], true);
_ = J.Set(J.Get(G_36, N.opening, ref S[35]), N.day, ref S[36], 1d);
_ = J.Set(self, N.mode, ref S[37], "talk");
_ = J.Set(self, N.t, ref S[38], 0d);
_ = J.Set(L_40, N.rest, ref S[39], "Idle");
_ = J.M(D_37, N.person, ref S[40], L_40, J.M(Y_38, N.on, ref S[41], J.X(C_39, ref S[42]), (J.Zn(C_39, ref S[43]) - 1.6d)), J.Get(pl_41, N.pos, ref S[44]), "home");
Val s_43 = J.M(Y_38, N.on, ref S[45], (J.Xn(C_39, ref S[46]) + 1.7d), (J.Zn(C_39, ref S[47]) - 1.2d));
_ = J.M(J.Get(k_42, N.pos, ref S[48]), N.copy, ref S[49], s_43);
_ = J.M(J.Get(J.Get(k_42, N.model, ref S[50]), N.position, ref S[51]), N.copy, ref S[52], s_43);
_ = J.M(J.Get(J.Get(k_42, N.model, ref S[53]), N.rotation, ref S[54]), N.set, ref S[55], 0d, J.M(D_37, N.face, ref S[56], s_43, J.Get(L_40, N.pos, ref S[57])), 0d);
_ = J.Set(J.Get(k_42, N.model, ref S[59]), N.visible, ref S[60], true);
_ = J.M(J.Get(G_36, N.loss, ref S[61]), N.seat, ref S[62], k_42, false);
_ = J.Set(D_37, N.orrin, ref S[63], true);
_ = J.M(D_37, N.person, ref S[64], J.Get(D_37, N.orr, ref S[65]), J.M(Y_38, N.on, ref S[66], (J.Xn(C_39, ref S[67]) + 2.6d), (J.Zn(C_39, ref S[68]) + 1d)), J.Get(L_40, N.pos, ref S[69]), "home");
_ = J.M(D_37, N.person, ref S[70], J.Get(D_37, N.june, ref S[71]), J.M(Y_38, N.on, ref S[72], (J.Xn(C_39, ref S[73]) - 2.4d), (J.Zn(C_39, ref S[74]) - 2.2d)), J.Get(L_40, N.pos, ref S[75]), "home");
_ = J.M(pl_41, N.teleport, ref S[76], J.M(Y_38, N.on, ref S[77], (J.Xn(C_39, ref S[78]) + 0.2d), (J.Zn(C_39, ref S[79]) + 1.7d)), Math.PI);
_ = J.Set(pl_41, N.frozen, ref S[80], true);
_ = M_audio.setMusic_29((Val)("home"));
_ = J.M(J.Get(G_36, N.story, ref S[81]), N.scene, ref S[82], APRON_21, J.F0((_6) => { _ = J.M(J.Get(G_36, N.ui, ref S[83]), N.showHud, ref S[84], false);
_ = J.Set(self, N.mode, ref S[85], "hat");
_ = J.Set(self, N.t, ref S[86], 0d);
_ = J.M(J.Get(D_37, N.orr, ref S[87]), N.play, ref S[88], "Cheer", true, 0.7d);
_ = J.Set(G_36, N.camView, ref S[95], J.O(L0, (Val)new Three.Vector3((J.Xn(C_39, ref S[89]) + 5d), (J.Yn(C_39, ref S[90]) + 2d), (J.Zn(C_39, ref S[91]) + 3.4d)), (Val)new Three.Vector3((J.Xn(C_39, ref S[92]) + 1.4d), (J.Yn(C_39, ref S[93]) + 1d), (J.Zn(C_39, ref S[94]) - 0.2d)), 42d));
return default(Val);
}));
return default(Val);
}
public static Val Morning_25_stop(Val self) { Val G_44 = J.Get(self, N.G, ref S[96]);
_ = J.Set(G_44, N.camView, ref S[97], Val.Null);
_ = J.Set(J.Get(G_44, N.player, ref S[99]), N.frozen, ref S[100], false);
if (J.Eq(J.Get(G_44, N.hang, ref S[101]), self)) { _ = J.Set(G_44, N.hang, ref S[102], Val.Null);
}
_ = J.Set(J.Get(G_44, N.opening, ref S[104]), N.day, ref S[105], Val.Null);
if (J.T(J.Get(self, N.tow, ref S[106]))) { _ = J.Set(J.Get(self, N.tow, ref S[108]), N.visible, ref S[109], false);
}
if (J.T(J.Get(self, N.little, ref S[110]))) { _ = J.Set(J.Get(self, N.little, ref S[112]), N.visible, ref S[113], false);
}
if (J.T(J.Get(self, N.bed, ref S[114]))) { _ = J.Set(J.Get(self, N.bed, ref S[116]), N.visible, ref S[117], false);
}
if (J.T(J.Get(self, N.sun, ref S[118]))) { _ = J.Set(J.Get(self, N.sun, ref S[120]), N.visible, ref S[121], false);
}
if (J.T(J.Get(self, N.bran, ref S[122]))) { _ = J.M(J.Get(self, N.D, ref S[123]), N.away, ref S[124], J.Get(self, N.bran, ref S[125]));
}
if (J.T(J.Get(self, N.bag, ref S[126]))) { _ = J.Set(J.Get(self, N.bag, ref S[128]), N.visible, ref S[129], false);
}
if (J.T(J.Get(self, N.mug, ref S[130]))) { _ = J.Set(J.Get(self, N.mug, ref S[132]), N.visible, ref S[133], false);
}
_ = J.Set(J.Get(self, N.D, ref S[135]), N.sable, ref S[136], false);
if (J.NN(out Val t12, J.Get(J.Get(J.Get(self, N.D, ref S[137]), N.yard, ref S[138]), N.isl, ref S[139]))) { _ = J.M(t12, N.forEach, ref S[140], J.F1((_8, m_45) => { _ = J.Set(m_45, N.visible, ref S[141], false);
return default(Val);
})); }
return default(Val);
}
public static Val Morning_25_again(Val self) { return (Val)(false);
}
public static Val Morning_25_get_still(Val self) { return (Val)(!!J.T(J.Get(self, N.mode, ref S[142])));
}
public static Val Morning_25_next(Val self) { return Val.Null;
}
public static Val Morning_25_build(Val self) { Val G_46 = default(Val);
G_46 = J.Get(self, N.G, ref S[143]);
Val lv_47(Val o_52) { _ = J.Set(J.Get(o_52, N.userData, ref S[145]), N.level, ref S[146], "home");
_ = J.M(J.Get(G_46, N.scene, ref S[147]), N.add, ref S[148], o_52);
_ = M_levels.placeNew_13(o_52);
return o_52;
}
Val clay_48 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, true, Three.DoubleSide)));
Val T_49 = J.Set(self, N.tow, ref S[149], (Val)new Three.Group());
Val e_50 = M_balloon.balloonShape_24(J.A(15769648d, 16773328d, 14178362d));
_ = J.M(J.Get(J.Get(e_50, N.g, ref S[150]), N.scale, ref S[151]), N.setScalar, ref S[152], 1.15d);
_ = J.M(T_49, N.add, ref S[153], J.Get(e_50, N.g, ref S[154]));
Val r_51 = J.New((Val)M_beasts.Sculpt_13);
_ = J.M(r_51, N.add, ref S[155], M_beasts.tube_10(J.A(J.A(0d, 1.2d, (-1d)), J.A(0d, (-0.6d), (-6d)), J.A(0d, (-2.2d), (-12d))), J.A(0.06d, 0.06d, 0.06d), 6d, 14d, default(Val)), 14205072d);
_ = J.M(r_51, N.mesh, ref S[156], clay_48, T_49);
_ = lv_47(T_49);
_ = J.Set(self, N.bran, ref S[161], J.New((Val)M_kin.Actor_24, "brannoch", J.M(J.Get(J.Get(G_46, N.loss, ref S[157]), N.bed, ref S[158]), N.clone, ref S[159]), J.Get(G_46, N.scene, ref S[160]), "home"));
{ Val s_53 = J.New((Val)M_beasts.Sculpt_13);
Val g_54 = (Val)new Three.Group();
_ = J.M(s_53, N.add, ref S[162], M_cottage.box_17(0.75d, 0.5d, 0.32d), 8014388d, J.A(0d, 0.25d, 0d));
_ = J.M(s_53, N.add, ref S[163], M_beasts.tube_10(J.A(J.A((-0.18d), 0.5d, 0d), J.A(0d, 0.66d, 0d), J.A(0.18d, 0.5d, 0d)), J.A(0.03d, 0.03d, 0.03d), 6d, 8d, default(Val)), 3811876d);
{ Arr t14 = (kept216 ??= J.It(J.A((-0.22d), 0.22d))); for (int it14 = 0; it14 < t14.n; it14++) { Val x_55 = t14.a[it14];
{ _ = J.M(s_53, N.add, ref S[164], M_cottage.box_17(0.07d, 0.53d, 0.35d), 13674592d, J.A(x_55, 0.25d, 0d));
} } }
_ = J.M(s_53, N.mesh, ref S[165], clay_48, g_54);
_ = J.Set(self, N.bag, ref S[166], lv_47(g_54));
}
{ Val c_60 = default(Val);
Val s_56 = J.New((Val)M_beasts.Sculpt_13);
Val g_57 = (Val)new Three.Group();
Val cloth_58 = J.M((Val)new Three.PlaneGeometry(2.7d, 1.9d, 18d, 12d), N.rotateX, ref S[167], ((-Math.PI) / 2d));
Val A_59 = J.Get(J.Get(cloth_58, N.attributes, ref S[168]), N.position, ref S[169]);
c_60 = (Val)new Three.Color();
{ double i_61 = 0d;
for (; (i_61 < J.N(J.Get(A_59, N.count, ref S[171]))); i_61++) { { double x_62 = J.N(J.M(A_59, N.getX, ref S[172], i_61));
double z_63 = J.N(J.M(A_59, N.getZ, ref S[173], i_61));
_ = J.M(A_59, N.setY, ref S[174], i_61, (((0.09d + (Lib.Sin(((x_62 * 3d) + (z_63 * 2d))) * 0.03d)) + (Lib.Sin((z_63 * 7d)) * 0.012d)) - (0.05d * Math.Exp(((-((x_62 * x_62) + (z_63 * z_63))) * 3d)))));
} } }
_ = J.M(cloth_58, N.computeVertexNormals, ref S[175]);
_ = J.M(s_56, N.add, ref S[176], cloth_58, J.F1((_14, q_64) => J.M(c_60, N.setHex, ref S[177], (J.T(((Math.Floor(((J.Xn(q_64, ref S[178]) * 2.2d) + 9d)) + Math.Floor(((J.Zn(q_64, ref S[179]) * 2.2d) + 9d))) % 2d)) ? 12081736d : 15259832d))));
_ = J.M(s_56, N.mesh, ref S[180], clay_48, g_57);
_ = J.Set(self, N.bed, ref S[181], lv_47(g_57));
}
{ Val g_65 = (Val)new Three.Group();
Val d_66 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.17d, 40d), (Val)new Three.MeshBasicMaterial(J.O(L2, 16756782d, false)));
_ = J.Set(J.Get(d_66, N.userData, ref S[183]), N.crisp, ref S[184], true);
_ = J.M(g_65, N.add, ref S[185], M_fx.glowSprite_24((Val)(16760928d), 1d, 0.8d), d_66);
_ = J.Set(self, N.disc, ref S[186], d_66);
_ = J.Set(self, N.sun, ref S[187], lv_47(g_65));
}
_ = J.Set(J.Get(J.Get(self, N.sun, ref S[190]), N.userData, ref S[191]), N.global, ref S[192], true);
_ = J.Set(self, N.little, ref S[193], lv_47(M_fx.glowSprite_24((Val)(16754752d), 0.9d, 1d)));
return default(Val);
}
public static Val Morning_25_ship(Val self) { Val s_71 = default(Val);
Val G_67 = J.Get(self, N.G, ref S[194]);
Val D_68 = J.Get(self, N.D, ref S[195]);
Val V_69 = J.Get(G_67, N.voyage, ref S[196]);
Val m_70 = J.Get(J.Get(V_69, N.moors, ref S[197]), N.home, ref S[198]);
if (!J.T(J.Get(self, N.tow, ref S[199]))) { _ = J.M(self, N.build, ref S[200]);
}
_ = J.Set(self, N.mode, ref S[201], "ship");
_ = J.Set(self, N.t, ref S[202], 0d);
_ = J.Set(self, N.a, ref S[208], J.M(J.M(J.M(J.Get(m_70, N.c, ref S[203]), N.clone, ref S[204]), N.addScaledVector, ref S[205], J.Get(m_70, N.dir, ref S[206]), (-46d)), N.add, ref S[207], (Val)new Three.Vector3(0d, 7d, 0d)));
{ Val s_75 = J.Get(m_70, N.shore, ref S[209]);
Val far_76 = J.M(J.M(J.M(J.M(J.Get(m_70, N.c, ref S[210]), N.clone, ref S[211]), N.sub, ref S[212], s_75), N.setY, ref S[213], 0d), N.normalize, ref S[214]);
_ = J.Set(self, N.a, ref S[221], J.M(J.M(J.M(J.Get(m_70, N.c, ref S[215]), N.clone, ref S[216]), N.addScaledVector, ref S[217], far_76, 46d), N.setY, ref S[218], (J.Yn(J.Get(m_70, N.c, ref S[219]), ref S[220]) + 7d)));
_ = J.Set(self, N.@in, ref S[222], far_76);
}
_ = J.Set(J.Get(self, N.tow, ref S[224]), N.visible, ref S[225], true);
_ = J.M(D_68, N.away, ref S[226], J.Get(D_68, N.june, ref S[227]));
_ = J.M(D_68, N.away, ref S[228], J.Get(D_68, N.orr, ref S[229]));
_ = J.Set(J.Get(G_67, N.loss, ref S[231]), N.gloom, ref S[232], 0d);
s_71 = J.Get(m_70, N.shore, ref S[233]);
Val d_72 = J.Get(self, N.@in, ref S[234]);
Val side_73 = (Val)new Three.Vector3((-J.Zn(d_72, ref S[235])), 0d, J.X(d_72, ref S[236]));
Val at_74(Val q_77) { _ = J.Set(q_77, N.y, ref S[240], M_world.groundAt_144(J.Xn(q_77, ref S[237]), J.Zn(q_77, ref S[238]), (J.Yn(s_71, ref S[239]) + 3d)));
return q_77;
}
_ = J.Set(self, N.b0, ref S[243], at_74(J.M(J.M(s_71, N.clone, ref S[241]), N.addScaledVector, ref S[242], d_72, (-3d))));
_ = J.Set(self, N.sd, ref S[244], side_73);
_ = J.M(D_68, N.person, ref S[245], J.Get(self, N.bran, ref S[246]), J.Get(self, N.b0, ref S[247]), J.Get(m_70, N.c, ref S[248]), "home");
_ = J.Set(J.Get(self, N.bran, ref S[250]), N.watch, ref S[251], false);
_ = J.Set(J.Get(self, N.bran, ref S[255]), N.yaw, ref S[256], Lib.Atan2(J.Xn(d_72, ref S[253]), J.Zn(d_72, ref S[254])));
_ = J.Set(J.Get(self, N.bag, ref S[258]), N.visible, ref S[259], false);
_ = J.M(D_68, N.away, ref S[260], J.Get(D_68, N.lark, ref S[261]));
_ = J.M(J.Get(G_67, N.player, ref S[262]), N.teleport, ref S[263], at_74(J.M(J.M(J.M(s_71, N.clone, ref S[264]), N.addScaledVector, ref S[265], d_72, (-7d)), N.addScaledVector, ref S[266], side_73, 5d)), Lib.Atan2(J.Xn(d_72, ref S[267]), J.Zn(d_72, ref S[268])));
_ = J.Set(G_67, N.camView, ref S[279], J.O(L0, J.M(J.M(J.M(J.M(s_71, N.clone, ref S[269]), N.addScaledVector, ref S[270], d_72, (-7.5d)), N.addScaledVector, ref S[271], side_73, (-3.4d)), N.setY, ref S[272], (J.Yn(s_71, ref S[273]) + 3.3d)), J.M(J.M(J.M(J.Get(m_70, N.c, ref S[274]), N.clone, ref S[275]), N.addScaledVector, ref S[276], d_72, 9d), N.setY, ref S[277], (J.Yn(s_71, ref S[278]) + 3.6d)), 50d));
return default(Val);
}
public static Val Morning_25_shipStep(Val self) { Val G_78 = default(Val);
Val D_79 = default(Val);
Val m_81 = default(Val);
Val L_85 = default(Val);
Val d_86 = default(Val);
double w_87 = default(double);
Val up_88 = default(Val);
G_78 = J.Get(self, N.G, ref S[280]);
D_79 = J.Get(self, N.D, ref S[281]);
Val V_80 = J.Get(G_78, N.voyage, ref S[282]);
m_81 = J.Get(J.Get(V_80, N.moors, ref S[283]), N.home, ref S[284]);
Val t_82 = J.Get(self, N.t, ref S[285]);
double k_83 = sm_20((J.N(t_82) / 6.5d));
Val S_84 = J.Get(V_80, N.ship, ref S[286]);
L_85 = J.Get(D_79, N.lark, ref S[287]);
d_86 = J.Get(self, N.@in, ref S[288]);
_ = J.M(J.Get(S_84, N.position, ref S[289]), N.lerpVectors, ref S[290], J.Get(self, N.a, ref S[291]), J.Get(m_81, N.c, ref S[292]), k_83);
_ = J.Set(J.Tmp(out Val t22, J.Get(S_84, N.position, ref S[293])), N.y, ref S[295], (J.Yn(t22, ref S[294]) + ((Lib.Sin((J.N(t_82) * 1.1d)) * 0.12d) * (1d - k_83))));
_ = J.M(J.Get(S_84, N.rotation, ref S[296]), N.set, ref S[297], 0d, J.Get(m_81, N.yaw, ref S[298]), ((0.1d * (1d - k_83)) + 0.04d));
_ = J.Set(J.Get(V_80, N.planks, ref S[300]), N.visible, ref S[301], (k_83 > 0.98d));
_ = J.M(J.M(J.Get(J.Get(self, N.tow, ref S[302]), N.position, ref S[303]), N.copy, ref S[304], J.Get(S_84, N.position, ref S[305])), N.add, ref S[306], J.M(v_18, N.set, ref S[307], ((-J.Xn(d_86, ref S[308])) * 3d), (6d + (sm_20(((J.N(t_82) - 6.8d) / 3d)) * 26d)), ((-J.Zn(d_86, ref S[309])) * 3d)));
if ((J.N(t_82) < 6.5d)) { if ((J.N(t_82) > 2d)) { _ = J.M(self, N.once, ref S[310], "horn", J.F0((_18) => M_audio.sfx_20((Val)("horn"), default(Val))));
}
return default(Val);
}
_ = J.M(self, N.once, ref S[311], "off", J.F0((_19) => { _ = M_audio.sfx_20((Val)("land"), default(Val));
Val q_90 = J.M(J.M(J.Get(m_81, N.shore, ref S[312]), N.clone, ref S[313]), N.addScaledVector, ref S[314], d_86, (-0.6d));
_ = J.Set(q_90, N.y, ref S[319], M_world.groundAt_144(J.Xn(q_90, ref S[315]), J.Zn(q_90, ref S[316]), (J.Yn(J.Get(m_81, N.shore, ref S[317]), ref S[318]) + 3d)));
_ = J.M(D_79, N.person, ref S[320], L_85, q_90, J.Get(self, N.b0, ref S[321]), "home");
_ = J.Set(J.Get(self, N.bag, ref S[323]), N.visible, ref S[324], true);
_ = J.M(J.M(J.Get(J.Get(self, N.bag, ref S[325]), N.position, ref S[326]), N.copy, ref S[327], q_90), N.add, ref S[328], (Val)new Three.Vector3((J.Xn(J.Get(self, N.sd, ref S[329]), ref S[330]) * 0.7d), 0d, (J.Zn(J.Get(self, N.sd, ref S[331]), ref S[332]) * 0.7d)));
_ = J.Set(G_78, N.camView, ref S[345], J.O(L0, J.M(J.M(J.M(J.M(J.Get(m_81, N.shore, ref S[333]), N.clone, ref S[334]), N.addScaledVector, ref S[335], d_86, (-2d)), N.addScaledVector, ref S[336], J.Get(self, N.sd, ref S[337]), 5.4d), N.setY, ref S[338], (J.Yn(q_90, ref S[339]) + 1.7d)), J.M(J.M(J.M(J.Get(m_81, N.shore, ref S[340]), N.clone, ref S[341]), N.addScaledVector, ref S[342], d_86, (-1.8d)), N.setY, ref S[343], (J.Yn(q_90, ref S[344]) + 1d)), 40d));
return default(Val);
}));
if ((J.N(t_82) < 11.5d)) { return default(Val);
}
_ = J.M(self, N.once, ref S[346], "bag", J.F0((_20) => { _ = J.M(J.Get(self, N.bran, ref S[347]), N.play, ref S[348], "Cheer", true, 0.5d);
_ = M_audio.sfx_20((Val)("land"), 0.5d);
_ = J.Set(self, N.la, ref S[351], J.M(J.Get(L_85, N.pos, ref S[349]), N.clone, ref S[350]));
_ = J.Set(self, N.ba, ref S[355], J.M(J.Get(J.Get(self, N.bran, ref S[352]), N.pos, ref S[353]), N.clone, ref S[354]));
return default(Val);
}));
w_87 = ((J.N(t_82) - 12.6d) * 0.85d);
up_88 = J.M(J.M(d_86, N.clone, ref S[356]), N.negate, ref S[357]);
if ((w_87 < 0d)) { _ = J.M(J.Get(J.Get(self, N.bag, ref S[358]), N.position, ref S[359]), N.lerp, ref S[360], J.M(J.M(J.M(v_18, N.copy, ref S[361], J.Get(J.Get(self, N.bran, ref S[362]), N.pos, ref S[363])), N.setY, ref S[364], (J.Yn(J.Get(J.Get(self, N.bran, ref S[365]), N.pos, ref S[366]), ref S[367]) + 0.35d)), N.addScaledVector, ref S[368], J.Get(self, N.sd, ref S[369]), 0.55d), 0.1d);
return default(Val);
}
Val step_89(Val a_91, Val from_92, double o_93) { _ = J.M(J.M(J.M(J.Get(a_91, N.pos, ref S[370]), N.copy, ref S[371], from_92), N.addScaledVector, ref S[372], up_88, w_87), N.addScaledVector, ref S[373], J.Get(self, N.sd, ref S[374]), o_93);
_ = J.Set(J.Get(a_91, N.pos, ref S[381]), N.y, ref S[382], M_world.groundAt_144(J.Xn(J.Get(a_91, N.pos, ref S[376]), ref S[377]), J.Zn(J.Get(a_91, N.pos, ref S[378]), ref S[379]), (J.Yn(from_92, ref S[380]) + 3d)));
_ = J.Set(a_91, N.yaw, ref S[385], Lib.Atan2(J.Xn(up_88, ref S[383]), J.Zn(up_88, ref S[384])));
_ = J.M(a_91, N.play, ref S[386], "Walking_A", false, 0.75d);
return default(Val);
}
_ = step_89(J.Get(self, N.bran, ref S[387]), J.Get(self, N.ba, ref S[388]), 0d);
_ = step_89(L_85, J.M(J.M(J.Get(self, N.la, ref S[389]), N.clone, ref S[390]), N.lerp, ref S[391], J.Get(self, N.ba, ref S[392]), sm_20((w_87 / 2d))), (sm_20((w_87 / 2d)) * (-1.1d)));
_ = J.Set(J.Tmp(out Val t26, J.M(J.M(J.Get(J.Get(self, N.bag, ref S[393]), N.position, ref S[394]), N.copy, ref S[395], J.Get(J.Get(self, N.bran, ref S[396]), N.pos, ref S[397])), N.addScaledVector, ref S[398], J.Get(self, N.sd, ref S[399]), 0.55d)), N.y, ref S[401], (J.Yn(t26, ref S[400]) + (0.35d + (Math.Abs(Lib.Sin((J.N(t_82) * 5d))) * 0.04d))));
_ = J.M(J.Get(J.Get(G_78, N.camView, ref S[402]), N.at, ref S[403]), N.lerp, ref S[404], J.M(J.M(v_18, N.copy, ref S[405], J.Get(J.Get(self, N.bran, ref S[406]), N.pos, ref S[407])), N.setY, ref S[408], (J.Yn(J.Get(J.Get(self, N.bran, ref S[409]), N.pos, ref S[410]), ref S[411]) + 1d)), 0.03d);
if ((J.N(t_82) > 18d)) { _ = J.M(self, N.once, ref S[412], "f", J.F0((_22) => J.M(J.Get(G_78, N.ui, ref S[413]), N.fadeTo, ref S[414], 1d, 1.2d)));
}
if ((J.N(t_82) > 19.6d)) { _ = J.M(self, N.dent, ref S[415]);
}
return default(Val);
}
public static Val Morning_25_dent(Val self) { Val G_94 = J.Get(self, N.G, ref S[416]);
Val D_95 = J.Get(self, N.D, ref S[417]);
Val b_96 = J.Get(J.Get(G_94, N.loss, ref S[418]), N.bed, ref S[419]);
Val pl_97 = J.Get(G_94, N.player, ref S[420]);
Val L_98 = J.Get(D_95, N.lark, ref S[421]);
Val x_99 = (Val)new Three.Vector3(0.87d, 0d, (-0.5d));
Val f_100 = J.Set(self, N.f, ref S[423], J.M((Val)new Three.Vector3(0.5d, 0d, 0.87d), N.normalize, ref S[422]));
_ = J.Set(self, N.mode, ref S[424], "dent");
_ = J.Set(self, N.t, ref S[425], 0d);
_ = J.Set(G_94, N.hang, ref S[426], self);
_ = J.Set(J.Get(self, N.tow, ref S[428]), N.visible, ref S[429], false);
_ = J.Set(J.Get(self, N.bag, ref S[431]), N.visible, ref S[432], false);
_ = J.M(D_95, N.away, ref S[433], J.Get(self, N.bran, ref S[434]));
_ = J.M(J.Get(G_94, N.voyage, ref S[435]), N.moorAt, ref S[436], "home");
_ = J.Set(J.Get(J.Get(J.Get(G_94, N.voyage, ref S[440]), N.ship, ref S[441]), N.rotation, ref S[442]), N.z, ref S[443], 0d);
_ = J.Set(J.Get(self, N.bed, ref S[445]), N.visible, ref S[446], true);
_ = J.M(J.Get(J.Get(self, N.bed, ref S[447]), N.position, ref S[448]), N.copy, ref S[449], b_96);
_ = J.Set(J.Get(J.Get(self, N.bed, ref S[454]), N.rotation, ref S[455]), N.y, ref S[456], Lib.Atan2((-J.Zn(x_99, ref S[452])), J.Xn(x_99, ref S[453])));
_ = J.Set(self, N.seat1, ref S[459], J.M(J.M(b_96, N.clone, ref S[457]), N.addScaledVector, ref S[458], x_99, 0.85d));
Val s_101 = J.M(J.M(b_96, N.clone, ref S[460]), N.addScaledVector, ref S[461], x_99, (-0.85d));
{ Arr t32 = J.It(J.A(J.Get(self, N.seat1, ref S[462]), s_101)); for (int it32 = 0; it32 < t32.n; it32++) { Val q_102 = t32.a[it32];
{ _ = J.Set(q_102, N.y, ref S[466], (M_world.groundAt_144(J.Xn(q_102, ref S[463]), J.Zn(q_102, ref S[464]), (J.Yn(b_96, ref S[465]) + 2d)) + 0.06d));
} } }
_ = J.M(D_95, N.person, ref S[467], L_98, s_101, J.M(J.M(s_101, N.clone, ref S[468]), N.add, ref S[469], f_100), "home");
_ = J.Set(L_98, N.rest, ref S[470], "Sit_Floor_Idle");
_ = J.M(L_98, N.play, ref S[471], "Sit_Floor_Idle");
_ = J.Set(J.Get(self, N.sun, ref S[473]), N.visible, ref S[474], true);
_ = J.Set(self, N.mid, ref S[479], J.M(J.M(J.M(b_96, N.clone, ref S[475]), N.addScaledVector, ref S[476], f_100, 0.5d), N.setY, ref S[477], (J.Yn(b_96, ref S[478]) + 0.22d)));
_ = J.Set(J.Get(J.Get(G_94, N.keeper, ref S[482]), N.model, ref S[483]), N.visible, ref S[484], false);
_ = J.Set(J.Get(G_94, N.opening, ref S[486]), N.day, ref S[487], 0.35d);
_ = J.M(J.Get(G_94, N.ui, ref S[488]), N.fadeTo, ref S[489], 0d, 1.6d);
_ = J.Set(G_94, N.camView, ref S[499], J.Set(self, N.cv, ref S[498], J.O(L0, J.M(J.M(J.M(b_96, N.clone, ref S[490]), N.addScaledVector, ref S[491], f_100, (-4.6d)), N.setY, ref S[492], (J.Yn(b_96, ref S[493]) + 1.75d)), J.M(J.M(J.M(b_96, N.clone, ref S[494]), N.addScaledVector, ref S[495], f_100, 9d), N.setY, ref S[496], (J.Yn(b_96, ref S[497]) + 2d)), 52d)));
_ = M_audio.sfx_20((Val)("morning"), default(Val));
return default(Val);
}
public static Val Morning_25_swing(Val self, Val dt_103) { Val G_104 = J.Get(self, N.G, ref S[500]);
Val pl_105 = J.Get(G_104, N.player, ref S[501]);
if (((!J.Eq(J.Get(self, N.mode, ref S[502]), (Val)("dent")) && !J.Eq(J.Get(self, N.mode, ref S[503]), (Val)("grass"))) && !J.Eq(J.Get(self, N.mode, ref S[504]), (Val)("chat")))) { if (J.Eq(J.Get(G_104, N.hang, ref S[505]), self)) { _ = J.Set(G_104, N.hang, ref S[506], Val.Null);
}
return default(Val);
}
_ = J.M(J.Get(pl_105, N.pos, ref S[507]), N.copy, ref S[508], J.Get(self, N.seat1, ref S[509]));
_ = J.M(J.Get(pl_105, N.vel, ref S[510]), N.set, ref S[511], 0d, 0d, 0d);
_ = J.M(J.Get(pl_105, N.lastSafe, ref S[512]), N.copy, ref S[513], J.Get(self, N.seat1, ref S[514]));
_ = J.Set(pl_105, N.yaw, ref S[519], Lib.Atan2(J.Xn(J.Get(self, N.f, ref S[515]), ref S[516]), J.Zn(J.Get(self, N.f, ref S[517]), ref S[518])));
_ = J.Set(pl_105, N.grounded, ref S[520], true);
_ = J.Set(pl_105, N.gliding, ref S[521], false);
_ = J.Set(J.Get(pl_105, N.sail, ref S[523]), N.visible, ref S[524], false);
_ = J.M(pl_105, N.hangPose, ref S[525], dt_103, G_104, 0d, 0d, "Sit_Floor_Idle");
return default(Val);
}
public static Val Morning_25_dentStep(Val self, Val dt_106) { Val G_107 = default(Val);
G_107 = J.Get(self, N.G, ref S[526]);
Val D_108 = J.Get(self, N.D, ref S[527]);
Val b_109 = J.Get(J.Get(G_107, N.loss, ref S[528]), N.bed, ref S[529]);
Val f_110 = J.Get(self, N.f, ref S[530]);
Val t_111 = J.Get(self, N.t, ref S[531]);
Val q_112 = J.Get(self, N.little, ref S[532]);
Val w1_113 = J.Get(J.Get(G_107, N.wisps, ref S[533]), N.ember, ref S[534]);
double k_114 = sm_20((J.N(t_111) / 9d));
bool late_115 = !J.Eq(J.Get(self, N.mode, ref S[535]), (Val)("dent"));
if (!late_115) { _ = J.Set(J.Get(G_107, N.opening, ref S[537]), N.day, ref S[538], (0.35d + (k_114 * 0.65d)));
_ = J.M(J.M(J.M(J.Get(J.Get(self, N.sun, ref S[539]), N.position, ref S[540]), N.copy, ref S[541], b_109), N.addScaledVector, ref S[542], f_110, 150d), N.add, ref S[543], J.M(v_18, N.set, ref S[544], ((-6d) + (k_114 * 4d)), ((-16d) + (k_114 * 30d)), 0d));
_ = J.M(J.Get(J.Get(self, N.sun, ref S[545]), N.scale, ref S[546]), N.setScalar, ref S[547], (46d + (k_114 * 10d)));
_ = J.M(J.Get(self, N.disc, ref S[548]), N.lookAt, ref S[549], J.Get(J.Get(self, N.cv, ref S[550]), N.pos, ref S[551]));
_ = J.M(J.M(J.M(J.M(J.Get(J.Get(self, N.disc, ref S[552]), N.position, ref S[553]), N.copy, ref S[554], J.Get(J.Get(self, N.cv, ref S[555]), N.pos, ref S[556])), N.sub, ref S[557], J.Get(J.Get(self, N.sun, ref S[558]), N.position, ref S[559])), N.normalize, ref S[560]), N.multiplyScalar, ref S[561], 0.05d);
if ((J.N(t_111) > 7d)) { _ = J.Set(q_112, N.visible, ref S[562], true);
double e_116 = clamp_19(((J.N(t_111) - 7d) / 3.4d), 0d, 1d);
_ = J.M(J.M(J.M(J.M(J.Get(q_112, N.position, ref S[563]), N.copy, ref S[564], b_109), N.addScaledVector, ref S[565], f_110, (26d * (1d - e_116))), N.setY, ref S[566], ((J.Yn(b_109, ref S[567]) + 0.3d) + ((1d - (e_116 * e_116)) * 15d))), N.lerp, ref S[568], J.Get(self, N.mid, ref S[569]), ((e_116 * e_116) * e_116));
_ = J.M(J.Get(q_112, N.scale, ref S[570]), N.setScalar, ref S[571], (0.9d + (0.1d * Lib.Sin((J.N(t_111) * 9d)))));
if ((Lib.Random() < (J.N(dt_106) * 30d))) { _ = M_fx.spawn_19(J.Get(q_112, N.position, ref S[572]), J.O(L3, 0d, 0.3d, 0d), J.O(L4, 16760928d, 0.8d, 0.25d));
}
if ((e_116 == 1d)) { _ = J.Set(self, N.mode, ref S[573], "grass");
_ = J.Set(self, N.t, ref S[574], 0d);
_ = M_audio.bell_26((Val)(12d), 0.5d);
_ = M_fx.burst_22(J.Get(self, N.mid, ref S[575]), J.O(L5, 30d, 16760928d, 3d, 0.8d, 0.3d));
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[576]), (Val)("grass"))) { _ = J.M(J.Get(J.Get(self, N.cv, ref S[577]), N.pos, ref S[578]), N.lerp, ref S[579], J.M(J.M(J.M(v_18, N.copy, ref S[580], b_109), N.addScaledVector, ref S[581], f_110, 4d), N.setY, ref S[582], (J.Yn(b_109, ref S[583]) + 1.15d)), (J.N(dt_106) * 1.1d));
_ = J.M(J.Get(J.Get(self, N.cv, ref S[584]), N.at, ref S[585]), N.lerp, ref S[586], J.M(J.M(v_18, N.copy, ref S[587], b_109), N.setY, ref S[588], (J.Yn(b_109, ref S[589]) + 0.62d)), (J.N(dt_106) * 1.4d));
if ((J.N(t_111) > 3d)) { _ = J.Set(self, N.mode, ref S[590], "chat");
_ = J.M(J.Get(D_108, N.yard, ref S[591]), N.tell1, ref S[592], BACK_22, J.F0((_26) => { _ = J.M(J.Get(G_107, N.ui, ref S[593]), N.fadeTo, ref S[594], 1d, 1d);
_ = J.Set(self, N.mode, ref S[595], "end");
_ = J.Set(self, N.t, ref S[596], 0d);
return default(Val);
}));
}
}

if (late_115) { _ = J.Set(q_112, N.visible, ref S[597], false);
_ = J.Set(J.Get(w1_113, N.obj, ref S[599]), N.visible, ref S[600], true);
_ = J.Set(J.Tmp(out Val t39, J.M(J.Get(J.Get(w1_113, N.obj, ref S[601]), N.position, ref S[602]), N.copy, ref S[603], J.Get(self, N.mid, ref S[604]))), N.y, ref S[607], (J.Yn(t39, ref S[605]) + (0.1d + (Math.Abs(Lib.Sin((J.N(J.Get(G_107, N.time, ref S[606])) * 3d))) * 0.06d))));
_ = J.M(J.Get(J.Get(w1_113, N.obj, ref S[608]), N.scale, ref S[609]), N.setScalar, ref S[610], 0.42d);
}
return default(Val);
}
public static Val Morning_25_roof(Val self) { Val G_117 = J.Get(self, N.G, ref S[611]);
Val D_118 = J.Get(self, N.D, ref S[612]);
Val H_119 = J.Get(G_117, N.house, ref S[613]);
Val pl_120 = J.Get(G_117, N.player, ref S[614]);
Val L_121 = J.Get(D_118, N.lark, ref S[615]);
_ = J.Set(self, N.mode, ref S[616], "roof");
_ = J.Set(self, N.t, ref S[617], 0d);
_ = J.Set(G_117, N.hang, ref S[618], Val.Null);
_ = J.Set(J.Get(self, N.bed, ref S[620]), N.visible, ref S[621], false);
Val a_122 = J.M(H_119, N.w, ref S[622], (-2.6d), 0d, 7.1d);
_ = J.Set(a_122, N.y, ref S[627], M_world.groundAt_144(J.Xn(a_122, ref S[623]), J.Zn(a_122, ref S[624]), (J.Yn(J.Get(H_119, N.p, ref S[625]), ref S[626]) + 3d)));
_ = J.M(D_118, N.person, ref S[628], L_121, a_122, J.Get(H_119, N.roof, ref S[629]), "home");
_ = J.Set(L_121, N.rest, ref S[630], "Idle");
_ = J.M(pl_120, N.teleport, ref S[631], J.M(J.Get(H_119, N.roof, ref S[632]), N.clone, ref S[633]), J.Add(J.M(D_118, N.face, ref S[634], J.Get(H_119, N.roof, ref S[635]), a_122), (Val)(Math.PI)));
_ = J.Set(pl_120, N.frozen, ref S[636], true);
Val c_123 = J.M(H_119, N.w, ref S[637], 4.5d, 0d, 14d);
_ = J.Set(G_117, N.camView, ref S[643], J.O(L0, (Val)new Three.Vector3(J.X(c_123, ref S[638]), (J.Yn(J.Get(H_119, N.p, ref S[639]), ref S[640]) + 5.2d), J.Z(c_123, ref S[641])), J.M(H_119, N.w, ref S[642], (-1.6d), 2.9d, 3d), 44d));
_ = J.Set(J.Get(G_117, N.opening, ref S[645]), N.day, ref S[646], 1d);
_ = J.M(J.Get(G_117, N.ui, ref S[647]), N.fadeTo, ref S[648], 0d, 1.2d);
return default(Val);
}
public static Val Morning_25_finish(Val self) { Val G_124 = J.Get(self, N.G, ref S[649]);
Val D_125 = J.Get(self, N.D, ref S[650]);
Val s_126 = J.Get(G_124, N.state, ref S[651]);
_ = J.M(self, N.stop, ref S[652]);
_ = J.Set(self, N.mode, ref S[653], Val.Null);
_ = J.Set(D_125, N.phase, ref S[654], Val.Null);
_ = J.Set(D_125, N.orrin, ref S[655], false);
_ = J.M(D_125, N.away, ref S[656], J.Get(D_125, N.orr, ref S[657]));
_ = J.M(D_125, N.away, ref S[658], J.Get(D_125, N.june, ref S[659]));
_ = J.M(D_125, N.unset2, ref S[660]);
_ = J.M(J.Get(D_125, N.yard, ref S[661]), N.stop, ref S[662]);
_ = J.Set(J.Get(D_125, N.S, ref S[664]), N.at, ref S[665], 11d);
_ = J.Set(J.Get(D_125, N.S, ref S[667]), N.done, ref S[668], 1d);
_ = J.Set(s_126, N.sun, ref S[670], (Val)J.O0().Spread((J.T(out Val t44, J.Get(s_126, N.sun, ref S[669])) ? t44 : (Val)J.O0())).Put(N.done, 1d).Put(N.given, 1d));
_ = J.Set(s_126, N.sunEnd, ref S[671], 1d);
_ = J.Set(s_126, N.sunOpen, ref S[672], 1d);
_ = J.Set(s_126, N.checkpoint, ref S[673], "home");
_ = J.Set(J.Get(G_124, N.loss, ref S[675]), N.gloom, ref S[676], 0d);
_ = J.M(G_124, N.slotWisps, ref S[677]);
{ Arr t46 = J.Walk(J.Get(G_124, N.wisps, ref S[678])); for (int it46 = 0; it46 < t46.n; it46++) { string k_128 = J.S(t46.a[it46]);
{ if (J.T(J.Get(J.GetK(J.Get(G_124, N.wisps, ref S[679]), k_128), N.friend, ref S[680]))) { _ = J.Set(J.Get(J.GetK(J.Get(G_124, N.wisps, ref S[683]), k_128), N.obj, ref S[684]), N.visible, ref S[685], true);
_ = J.M(J.Get(J.Get(J.GetK(J.Get(G_124, N.wisps, ref S[686]), k_128), N.obj, ref S[687]), N.scale, ref S[688]), N.setScalar, ref S[689], 1d);
}
} } }
Val pl_127 = J.Get(G_124, N.player, ref S[690]);
_ = J.M(pl_127, N.teleport, ref S[691], J.M(J.Get(J.Get(G_124, N.house, ref S[692]), N.yard, ref S[693]), N.clone, ref S[694]), 0.4d);
_ = J.M(G_124, N.turnCamera, ref S[695], 0.4d, 0.2d);
_ = J.M(G_124, N.snapCamera, ref S[696]);
_ = J.M(J.Get(G_124, N.ui, ref S[697]), N.fadeTo, ref S[698], 0d, 1.4d);
_ = J.M(J.Get(G_124, N.ui, ref S[699]), N.showHud, ref S[700], true);
_ = J.M(self, N.settle, ref S[701]);
_ = J.M(G_124, N.morningPage, ref S[702]);
_ = J.M(G_124, N.save, ref S[703]);
return default(Val);
}
public static Val Morning_25_settle(Val self) { Val G_129 = J.Get(self, N.G, ref S[704]);
Val D_130 = J.Get(self, N.D, ref S[705]);
Val k_131 = J.Get(G_129, N.keeper, ref S[706]);
if (J.T(J.Get(self, N.set, ref S[707]))) { return default(Val);
}
_ = J.Set(self, N.set, ref S[708], true);
Val L_132 = J.Get(D_130, N.lark, ref S[709]);
_ = J.Set(self, N.home, ref S[712], J.M(J.Get(k_131, N.pos, ref S[710]), N.clone, ref S[711]));
Val b_133 = J.Get(J.Get(G_129, N.loss, ref S[713]), N.bed, ref S[714]);
Val y_134 = J.M(J.Get(J.Get(G_129, N.house, ref S[715]), N.step, ref S[716]), N.clone, ref S[717]);
_ = J.Set(y_134, N.y, ref S[721], M_world.groundAt_144(J.Xn(y_134, ref S[718]), J.Zn(y_134, ref S[719]), (J.Yn(y_134, ref S[720]) + 2d)));
_ = J.Set(L_132, N.rest, ref S[722], "Idle");
_ = J.M(D_130, N.person, ref S[723], L_132, y_134, b_133, "home");
_ = J.Set(L_132, N.watch, ref S[724], true);
_ = J.Set(self, N.sun0, ref S[725], M_world.P_147((Val)("sun"), 3.2d, 3.4d, 0d));
_ = J.M(J.Get(k_131, N.pos, ref S[726]), N.copy, ref S[727], J.Get(self, N.sun0, ref S[728]));
_ = J.M(J.Get(J.Get(k_131, N.model, ref S[729]), N.position, ref S[730]), N.copy, ref S[731], J.Get(self, N.sun0, ref S[732]));
_ = J.Set(J.Get(J.Get(k_131, N.model, ref S[735]), N.userData, ref S[736]), N.level, ref S[737], "sun");
_ = J.Set(J.Get(k_131, N.model, ref S[739]), N.visible, ref S[740], true);
_ = M_levels.placeNew_13(J.Get(k_131, N.model, ref S[741]));
if (J.T(J.Get(k_131, N.flame, ref S[742]))) { _ = J.Set(J.Get(J.Get(J.Get(k_131, N.flame, ref S[746]), N.g, ref S[747]), N.userData, ref S[748]), N.level, ref S[749], "sun");
_ = J.Set(J.Get(J.Get(k_131, N.flame, ref S[752]), N.g, ref S[753]), N.visible, ref S[754], true);
_ = M_levels.placeNew_13(J.Get(J.Get(k_131, N.flame, ref S[755]), N.g, ref S[756]));
}
return default(Val);
}
public static Val Morning_25_after(Val self, Val dt_135) { if ((!J.T(J.Get(J.Get(J.Get(self, N.D, ref S[757]), N.S, ref S[758]), N.done, ref S[759])) || (J.Gn(J.Get(J.Get(self, N.G, ref S[760]), N.state, ref S[761]), N.sunEnd, ref S[762]) != 1d))) { return default(Val);
}
_ = J.M(self, N.settle, ref S[763]);
if (J.Eq(J.Get(J.Get(self, N.G, ref S[764]), N.level, ref S[765]), (Val)("home"))) { _ = J.Set(J.Get(J.Get(J.Get(self, N.D, ref S[769]), N.lark, ref S[770]), N.model, ref S[771]), N.visible, ref S[772], true);
}
if (J.T(J.Get(J.Get(J.Get(self, N.D, ref S[773]), N.lark, ref S[774]), N.staff, ref S[775]))) { _ = J.Set(J.Get(J.Get(J.Get(self, N.D, ref S[779]), N.lark, ref S[780]), N.staff, ref S[781]), N.visible, ref S[782], false);
}
return dt_135;
}
public static Val Morning_25_talkTo(Val self, Val p_136) { Val G_137 = default(Val);
G_137 = J.Get(self, N.G, ref S[783]);
if ((!J.T(J.Get(J.Get(J.Get(self, N.D, ref S[784]), N.S, ref S[785]), N.done, ref S[786])) || !J.T(J.Get(self, N.set, ref S[787])))) { return Val.Null;
}
Val L_138 = J.Get(J.Get(self, N.D, ref S[788]), N.lark, ref S[789]);
if ((J.Eq(J.Get(G_137, N.level, ref S[790]), (Val)("home")) && (J.N(J.M(p_136, N.distanceTo, ref S[793], J.Get(L_138, N.pos, ref S[794]))) < 2.8d))) { return J.O(L6, "<span class=\"btn x\">X</span> Talk to Lark", J.F0((_32) => J.M(J.Get(G_137, N.ui, ref S[795]), N.say, ref S[796], "Lark", J.At(LARK_23, ((J.N(J.Set(self, N.n, ref S[798], J.N(J.Get(self, N.n, ref S[797])) + 1d)) - 1d) % J.Len(LARK_23))))));
}
if ((J.Eq(J.Get(G_137, N.level, ref S[799]), (Val)("sun")) && (J.N(J.M(p_136, N.distanceTo, ref S[802], J.Get(self, N.sun0, ref S[803]))) < 3.4d))) { return J.O(L6, "<span class=\"btn x\">X</span> Have breakfast with Sable", J.F0((_33) => { _ = J.Set(J.Get(G_137, N.player, ref S[807]), N.hp, ref S[808], J.Get(J.Get(G_137, N.player, ref S[805]), N.maxHp, ref S[806]));
_ = J.M(J.Get(G_137, N.ui, ref S[809]), N.say, ref S[810], "Sable", J.At(SABLE_24, ((J.N(J.Set(self, N.n, ref S[812], J.N(J.Get(self, N.n, ref S[811])) + 1d)) - 1d) % J.Len(SABLE_24))));
return default(Val);
}));
}
return Val.Null;
}
public static Val Morning_25_once(Val self, Val k_139, Val f_140) { if (J.T(J.GetK(J.Get(self, N.said, ref S[813]), k_139))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[815]), k_139, 1d);
_ = J.C(f_140);
return default(Val);
}
public static Val Morning_25_update(Val self, Val dt_141) { Val G_142 = default(Val);
_ = J.Set(self, N.t, ref S[817], J.Add(J.Get(self, N.t, ref S[816]), dt_141));
G_142 = J.Get(self, N.G, ref S[818]);
Val D_143 = J.Get(self, N.D, ref S[819]);
Val t_144 = J.Get(self, N.t, ref S[820]);
{ Arr t56 = J.It(J.A(J.Get(D_143, N.lark, ref S[821]), J.Get(D_143, N.june, ref S[822]), J.Get(D_143, N.orr, ref S[823]), J.Get(self, N.bran, ref S[824]))); for (int it56 = 0; it56 < t56.n; it56++) { Val a_145 = t56.a[it56];
{ if ((J.T(a_145) && J.T(J.Get(J.Get(a_145, N.model, ref S[825]), N.visible, ref S[826])))) { _ = J.M(a_145, N.update, ref S[827], dt_141, G_142);
}
} } }
if (J.T(J.Get(J.Get(D_143, N.lark, ref S[828]), N.staff, ref S[829]))) { _ = J.Set(J.Get(J.Get(D_143, N.lark, ref S[832]), N.staff, ref S[833]), N.visible, ref S[834], false);
}
_ = J.M(J.Get(D_143, N.yard, ref S[835]), N.clearView, ref S[836]);
{ Arr t58 = J.Walk((J.T(out Val t59, J.Get(J.Get(D_143, N.yard, ref S[837]), N.crowd, ref S[838])) ? t59 : (Val)J.O0())); for (int it58 = 0; it58 < t58.n; it58++) { string id_146 = J.S(t58.a[it58]);
{ if ((J.Eq(J.Get(self, N.mode, ref S[839]), (Val)("talk")) || J.Eq(J.Get(self, N.mode, ref S[840]), (Val)("hat")))) { _ = J.M(J.GetK(J.Get(J.Get(D_143, N.yard, ref S[841]), N.crowd, ref S[842]), id_146), N.update, ref S[843], dt_141, G_142);
}
} } }
if ((!J.Eq(J.Get(self, N.mode, ref S[844]), (Val)("talk")) && J.T(J.Get(self, N.mode, ref S[845])))) { _ = J.M(J.Get(G_142, N.story, ref S[846]), N.wisps, ref S[847], false);
}
if (J.Eq(J.Get(self, N.mode, ref S[848]), (Val)("hat"))) { if ((J.N(t_144) > 2.6d)) { _ = J.M(self, N.once, ref S[849], "f", J.F0((_36) => J.M(J.Get(G_142, N.ui, ref S[850]), N.fadeTo, ref S[851], 1d, 1d)));
}
if ((J.N(t_144) > 3.8d)) { _ = J.M(D_143, N.unset2, ref S[852]);
_ = J.M(J.Get(D_143, N.yard, ref S[853]), N.show, ref S[854], false);
_ = J.Set(J.Get(J.Get(D_143, N.yard, ref S[857]), N.ball, ref S[858]), N.visible, ref S[859], false);
_ = J.M(self, N.ship, ref S[860]);
_ = J.M(J.Get(G_142, N.ui, ref S[861]), N.fadeTo, ref S[862], 0d, 1.2d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[863]), (Val)("ship"))) { _ = J.M(self, N.shipStep, ref S[864]);
} else if (((J.Eq(J.Get(self, N.mode, ref S[865]), (Val)("dent")) || J.Eq(J.Get(self, N.mode, ref S[866]), (Val)("grass"))) || J.Eq(J.Get(self, N.mode, ref S[867]), (Val)("chat")))) { _ = J.M(self, N.dentStep, ref S[868], dt_141);
} else if (J.Eq(J.Get(self, N.mode, ref S[869]), (Val)("end"))) { if ((J.N(t_144) > 1.4d)) { _ = J.M(self, N.roof, ref S[870]);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[871]), (Val)("roof"))) { if ((J.N(t_144) > 1.5d)) { _ = J.M(self, N.once, ref S[872], "tap", J.F0((_37) => M_audio.sfx_20((Val)("land"), 0.4d)));
}
if ((J.N(t_144) > 5d)) { _ = J.M(self, N.once, ref S[873], "e", J.F0((_38) => J.M(J.Get(G_142, N.ui, ref S[874]), N.fadeTo, ref S[875], 1d, 1.2d)));
}
if ((J.N(t_144) > 6.4d)) { _ = J.M(self, N.finish, ref S[876]);
}
}




return default(Val);
}
public static double clamp_19(double x_26, double a_27, double b_28) => Lib.Max(a_27, Lib.Min(b_28, x_26));
public static double sm_20(double k_29) { double x_30 = clamp_19(k_29, 0d, 1d);
return ((x_30 * x_30) * (3d - (2d * x_30)));
}
}
}
