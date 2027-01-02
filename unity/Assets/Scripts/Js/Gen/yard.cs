// Written by unity/tools/translate from src/yard.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_yard {
static readonly Site[] S = new Site[1657];
static readonly Lit L0 = new Lit(N.ember, N.ice, N.gale);
static readonly Lit L1 = new Lit(N.by, N.c, N.say);
static readonly Lit L2 = new Lit(N.vertexColors, N.side);
static readonly Lit L3 = new Lit(N.color, N.fog);
static readonly Lit L4 = new Lit(N.color, N.fog, N.transparent, N.opacity);
static readonly Lit L5 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor, N.polygonOffsetUnits);
static readonly Lit L6 = new Lit(N.vertexColors);
static readonly Lit L7 = new Lit(N.t, N.at, N.lv);
static readonly Lit L8 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L10 = new Lit(N.kind, N.t);
static readonly Lit L11 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L12 = new Lit(N.k, N.m, N.t, N.dx, N.dz);
static readonly Lit L13 = new Lit(N.k, N.m, N.t, N.i);
static readonly Lit L14 = new Lit(N.x, N.y, N.z);
static readonly Lit L15 = new Lit(N.color, N.life, N.size);
static readonly Lit L16 = new Lit(N.m, N.t, N.i);
public static Val v_17;
public static Val w_18;
public static Val WARD_21;
public static Val ORDER_22;
public static Val JUNE_23;
public static Val LETTER_24;
public static Val FIFTEEN_25;
public static readonly Cls Yard_26 = new Cls("Yard");
static Arr kept360;
static Arr kept361;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_17 = default(Val); w_18 = default(Val); WARD_21 = default(Val); ORDER_22 = default(Val); JUNE_23 = default(Val); LETTER_24 = default(Val); FIFTEEN_25 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_road.Init();
M_beasts.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_17 = (Val)new Three.Vector3();
w_18 = (Val)new Three.Vector3();
WARD_21 = J.O(L0, J.O(L1, "tide", 16742954d, "That's fire! Water! Get it wet!"), J.O(L1, "ember", 12577023d, "Ice! Ooh, that one's mine! Let me do it!"), J.O(L1, "terra", 10485712d, "Wind! Put a big rock in it!"));
ORDER_22 = J.A("ember", "ice", "gale");
JUNE_23 = J.A(J.A("juniper", "You sat next to me at that well. You asked me my name. You were going to leave me there."), J.A("lark", "You'd have been warm."), J.A("juniper", "I'd have been dead."));
LETTER_24 = J.A(J.A("sable", "\"Dear Sable. I've burned the oatmeal. I'm at the actual sun, and I've burned the oatmeal.\""), J.A("lark", "Don't."), J.A("sable", "\"I waved at your house this morning. I don't suppose you saw.\""), J.A("lark", "You didn't open them."), J.A("sable", "No."), J.A("lark", "Not one?"), J.A("sable", "I knew what they'd say. I knew it was my turn. I kept thinking, I'll go next month.", "I'm so sorry, Lark. I should have come."));
FIFTEEN_25 = J.A(J.A("orrin", "There were fifteen. I threw one home to Sable. It was just a tiny one."), J.A("ember", "How tiny?"), J.A("orrin", "I don't know. Like an egg?"), J.A("ember", "An egg isn't tiny. An egg is medium."), J.A("orrin", "I should have said. I've been trying to say it since Tidewell."), J.A("juniper", "It only lights for whoever's been keeping it. It has to be Lark.", "Don't just give it to her. Please. I did that."));
Yard_26.Setup(default(Val));
Yard_26.ctor = (Fn)J.F2(Yard_26_ctor).o;
Yard_26.Method(N.spot, J.F0(Yard_26_spot));
Yard_26.Method(N.ok, J.F2(Yard_26_ok));
Yard_26.Method(N.on, J.F2(Yard_26_on));
Yard_26.Method(N.build, J.F0(Yard_26_build));
Yard_26.Method(N.show, J.F1(Yard_26_show));
Yard_26.Method(N.start, J.F1(Yard_26_start));
Yard_26.Method(N.place, J.F0(Yard_26_place));
Yard_26.Method(N.stop, J.F0(Yard_26_stop));
Yard_26.Method(N.again, J.F0(Yard_26_again));
Yard_26.Method(N.once, J.F2(Yard_26_once));
Yard_26.Getter(N.still, J.F0(Yard_26_get_still));
Yard_26.Method(N.next, J.F0(Yard_26_next));
Yard_26.Method(N.land, J.F0(Yard_26_land));
Yard_26.Method(N.swing, J.F1(Yard_26_swing));
Yard_26.Method(N.duel, J.F0(Yard_26_duel));
Yard_26.Method(N.next1, J.F1(Yard_26_next1));
Yard_26.Getter(N.final, J.F0(Yard_26_get_final));
Yard_26.Method(N.hop, J.F0(Yard_26_hop));
Yard_26.Method(N.targets, J.F1(Yard_26_targets));
Yard_26.Method(N.cast, J.F1(Yard_26_cast));
Yard_26.Method(N.pound, J.F1(Yard_26_pound));
Yard_26.Method(N.hit, J.F1(Yard_26_hit));
Yard_26.Method(N.clear1, J.F0(Yard_26_clear1));
Yard_26.Method(N.land1, J.F0(Yard_26_land1));
Yard_26.Method(N.snap, J.F0(Yard_26_snap));
Yard_26.Method(N.attack, J.F0(Yard_26_attack));
Yard_26.Method(N.fight, J.F1(Yard_26_fight));
Yard_26.Method(N.carry, J.F0(Yard_26_carry));
Yard_26.Method(N.talk, J.F0(Yard_26_talk));
Yard_26.Method(N.walkStep, J.F0(Yard_26_walkStep));
Yard_26.Method(N.last, J.F0(Yard_26_last));
Yard_26.Method(N.dress, J.F0(Yard_26_dress));
Yard_26.Method(N.houses, J.F0(Yard_26_houses));
Yard_26.Method(N.ember, J.F2(Yard_26_ember));
Yard_26.Method(N.hand, J.F0(Yard_26_hand));
Yard_26.Method(N.lap, J.F0(Yard_26_lap));
Yard_26.Method(N.close, J.F0(Yard_26_close));
Yard_26.Method(N.tell1, J.F2(Yard_26_tell1));
Yard_26.Method(N.lastStep, J.F1(Yard_26_lastStep));
Yard_26.Method(N.clearView, J.F0(Yard_26_clearView));
Yard_26.Method(N.goodbye, J.F0(Yard_26_goodbye));
Yard_26.Method(N.update, J.F1(Yard_26_update));
return default(Val);
}
public static Val Yard_26_ctor(Val self, Val G_32, Val D_33) { _ = J.Set(self, N.G, ref S[0], G_32);
_ = J.Set(self, N.D, ref S[1], D_33);
_ = J.Set(self, N.gloom, ref S[2], 0d);
_ = J.Set(self, N.mode, ref S[3], Val.Null);
_ = J.Set(self, N.t, ref S[4], 0d);
_ = J.Set(self, N.hits, ref S[5], 0d);
_ = J.Set(self, N.shots, ref S[6], J.A());
_ = J.Set(self, N.lamps, ref S[7], J.A());
return default(Val);
}
public static Val Yard_26_spot(Val self) { if (J.T(J.Get(self, N.C, ref S[8]))) { return J.Get(self, N.C, ref S[9]);
}
Val b_34 = J.Get(J.Get(J.Get(self, N.G, ref S[10]), N.loss, ref S[11]), N.bed, ref S[12]);
double best_35 = (-1d);
{ double x_36 = (-9d);
for (; (x_36 <= 9d); _ = (x_36 += 1.5d)) { { { double z_37 = (-6d);
for (; (z_37 <= 12d); _ = (z_37 += 1.5d)) { { Val q_38 = (Val)new Three.Vector3((J.Xn(b_34, ref S[13]) + x_36), 0d, (J.Zn(b_34, ref S[14]) + z_37));
_ = J.Set(q_38, N.y, ref S[18], M_world.groundAt_145(J.Xn(q_38, ref S[15]), J.Zn(q_38, ref S[16]), (J.Yn(b_34, ref S[17]) + 3d)));
if ((Math.Abs((J.Yn(q_38, ref S[21]) - J.Yn(b_34, ref S[22]))) > 1.6d)) { continue;
}
double r_39 = 9d;
{ Arr t1 = J.It(M_world.colliders_155); for (int it1 = 0; it1 < t1.n; it1++) { Val o_40 = t1.a[it1];
{ if (((!J.T(J.Get(o_40, N.camOnly, ref S[23])) && (J.Eq(J.Get(o_40, N.top, ref S[24]), default(Val)) || (J.N(J.Get(o_40, N.top, ref S[27])) > (J.Yn(q_38, ref S[28]) + 0.5d)))) && (J.N((J.NN(out Val t3, J.Get(o_40, N.bottom, ref S[31])) ? t3 : (Val)((-1000000000d)))) < (J.Yn(q_38, ref S[32]) + 2d)))) { _ = (r_39 = Lib.Min(r_39, (Lib.Hypot((J.Xn(o_40, ref S[33]) - J.Xn(q_38, ref S[34])), (J.Zn(o_40, ref S[35]) - J.Zn(q_38, ref S[36]))) - J.Gn(o_40, N.r, ref S[37]))));
}
} } }
{ double a_41 = 0d;
for (; (a_41 < 8d); a_41++) { { if ((Math.Abs((M_world.groundAt_145((J.Xn(q_38, ref S[42]) + (Lib.Sin((a_41 * 0.785d)) * 7d)), (J.Zn(q_38, ref S[43]) + (Lib.Cos((a_41 * 0.785d)) * 7d)), (J.Yn(q_38, ref S[44]) + 3d)) - J.Yn(q_38, ref S[45]))) > 2.5d)) { _ = (r_39 = (r_39 - 1.2d));
}
} } }
_ = (r_39 = (r_39 - (Lib.Hypot(x_36, z_37) * 0.12d)));
if ((r_39 > best_35)) { _ = (best_35 = r_39);
_ = J.Set(self, N.C, ref S[46], q_38);
}
} } }
} } }
return J.Get(self, N.C, ref S[47]);
}
public static Val Yard_26_ok(Val self, Val x_42, Val z_43) { double y_45 = default(double);
Val C_44 = J.Get(self, N.C, ref S[48]);
y_45 = M_world.groundAt_145(J.N(x_42), J.N(z_43), (J.Yn(C_44, ref S[49]) + 3d));
return (Val)(((Math.Abs((y_45 - J.Yn(C_44, ref S[51]))) < 2d) && !J.T(J.M(M_world.colliders_155, N.some, ref S[52], J.F1((_4, o_46) => (Val)((((!J.T(J.Get(o_46, N.camOnly, ref S[53])) && (J.Eq(J.Get(o_46, N.top, ref S[54]), default(Val)) || (J.N(J.Get(o_46, N.top, ref S[56])) > (y_45 + 0.5d)))) && (J.N((J.NN(out Val t7, J.Get(o_46, N.bottom, ref S[58])) ? t7 : (Val)((-1000000000d)))) < (y_45 + 2d))) && (Lib.Hypot((J.Xn(o_46, ref S[62]) - J.N(x_42)), (J.Zn(o_46, ref S[63]) - J.N(z_43))) < (J.Gn(o_46, N.r, ref S[64]) + 0.9d)))))))));
}
public static Val Yard_26_on(Val self, Val x_47, Val z_48) { Val q_49 = (Val)new Three.Vector3(x_47, 0d, z_48);
_ = J.Set(q_49, N.y, ref S[67], M_world.groundAt_145(J.N(x_47), J.N(z_48), (J.Yn(J.Get(self, N.C, ref S[65]), ref S[66]) + 3d)));
return q_49;
}
public static Val Yard_26_build(Val self) { Val G_50 = default(Val);
G_50 = J.Get(self, N.G, ref S[68]);
Val lv_51(Val o_56) { _ = J.Set(J.Get(o_56, N.userData, ref S[70]), N.level, ref S[71], "home");
_ = J.Set(J.Get(o_56, N.userData, ref S[73]), N.crisp, ref S[74], true);
_ = J.Set(o_56, N.visible, ref S[75], false);
_ = J.M(J.Get(G_50, N.scene, ref S[76]), N.add, ref S[77], o_56);
_ = M_levels.placeNew_13(o_56);
return o_56;
}
_ = J.Set(self, N.built, ref S[78], true);
_ = J.Set(self, N.clay, ref S[79], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, true, Three.DoubleSide))));
_ = J.M(self, N.spot, ref S[80]);
Val C_52 = J.Get(self, N.C, ref S[81]);
{ Val s_57 = default(Val);
double y_59 = default(double);
s_57 = J.New((Val)M_beasts.Sculpt_13);
Val g_58 = (Val)new Three.Group();
y_59 = 2.5d;
{ Arr t10 = (kept360 ??= J.It(J.A((-1d), 1d))); for (int it10 = 0; it10 < t10.n; it10++) { Val e_61 = t10.a[it10];
{ _ = J.M(s_57, N.add, ref S[82], M_beasts.tube_10(J.A(J.A((J.N(e_61) * 3.6d), (-0.5d), 0d), J.A((J.N(e_61) * 3.62d), 1.3d, 0d), J.A((J.N(e_61) * 3.6d), 2.7d, 0d)), J.A(0.1d, 0.09d, 0.07d), 8d, 4d, default(Val)), 8018490d);
} } }
_ = J.M(s_57, N.add, ref S[83], M_beasts.tube_10(J.A(J.A((-3.6d), y_59, 0d), J.A(0d, (y_59 - 0.3d), 0d), J.A(3.6d, y_59, 0d)), J.A(0.025d, 0.025d, 0.025d), 5d, 14d, default(Val)), 14208176d);
_ = J.M(J.A(J.A((-2.4d), 1.1d, 1.3d, 14207152d), J.A((-0.9d), 1.3d, 1.1d, 8033456d), J.A(0.75d, 0.9d, 1.4d, 13138008d), J.A(2.2d, 1.2d, 1.2d, 15260872d)), N.forEach, ref S[84], J.F2((_8, p8_0, i_66) => { Val x_62 = J.At(p8_0, 0d);
Val wd_63 = J.At(p8_0, 1d);
Val h_64 = J.At(p8_0, 2d);
Val c_65 = J.At(p8_0, 3d);
Val q_67 = (Val)new Three.PlaneGeometry(wd_63, h_64, 10d, 8d);
Val A_68 = J.Get(J.Get(q_67, N.attributes, ref S[85]), N.position, ref S[86]);
{ double k_69 = 0d;
for (; (k_69 < J.N(J.Get(A_68, N.count, ref S[88]))); k_69++) { { _ = J.M(A_68, N.setZ, ref S[89], k_69, ((Lib.Sin(J.N(J.Add((Val)((J.N(J.M(A_68, N.getX, ref S[90], k_69)) * 6d)), i_66))) * 0.07d) * (0.6d - (J.N(J.M(A_68, N.getY, ref S[91], k_69)) / J.N(h_64)))));
} } }
_ = J.M(q_67, N.computeVertexNormals, ref S[92]);
_ = J.M(s_57, N.add, ref S[93], q_67, c_65, J.A(x_62, ((y_59 - 0.2d) - (J.N(h_64) / 2d)), 0.02d));
return default(Val);
}));
_ = J.M(s_57, N.mesh, ref S[94], J.Get(self, N.clay, ref S[95]), g_58);
Val q_60 = J.M(self, N.on, ref S[96], (J.Xn(C_52, ref S[97]) - 5.5d), (J.Zn(C_52, ref S[98]) - 4.5d));
_ = J.M(J.Get(g_58, N.position, ref S[99]), N.copy, ref S[100], q_60);
_ = J.Set(J.Get(g_58, N.rotation, ref S[102]), N.y, ref S[103], 0.7d);
_ = J.Set(self, N.line, ref S[104], lv_51(g_58));
}
{ Val s_70 = J.New((Val)M_beasts.Sculpt_13);
Val g_71 = (Val)new Three.Group();
_ = J.M(s_70, N.add, ref S[105], M_beasts.tube_10(J.A(J.A(0d, 0d, 0d), J.A(0.02d, 1.2d, 0d), J.A(0d, 2.35d, 0d)), J.A(0.055d, 0.05d, 0.045d), 8d, 5d, default(Val)), 4864040d);
_ = J.M(s_70, N.add, ref S[106], M_beasts.tube_10(J.A(J.A(0d, 2.35d, 0d), J.A(0.18d, 2.55d, 0d), J.A(0.42d, 2.42d, 0d)), J.A(0.035d, 0.03d, 0.03d), 6d, 6d, default(Val)), 3816004d);
_ = J.M(s_70, N.add, ref S[107], M_beasts.egg_8(0.17d, 0.22d, 0.17d, Val.Null, 12d, default(Val)), 3816004d, J.A(0.44d, 2.12d, 0d));
_ = J.M(s_70, N.mesh, ref S[108], J.Get(self, N.clay, ref S[109]), g_71);
_ = J.Set(self, N.wl, ref S[110], M_fx.glowSprite_24((Val)(16760928d), 1.7d, 0.95d));
_ = J.M(J.Get(J.Get(self, N.wl, ref S[111]), N.position, ref S[112]), N.set, ref S[113], 0.44d, 2.12d, 0d);
_ = J.M(g_71, N.add, ref S[114], J.Get(self, N.wl, ref S[115]));
_ = J.Set(self, N.pole, ref S[116], lv_51(g_71));
}
_ = J.Set(self, N.halo, ref S[118], lv_51((Val)new Three.Mesh(J.M((Val)new Three.TorusGeometry(1.25d, 0.055d, 8d, 44d), N.rotateX, ref S[117], (Math.PI / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L3, 16777215d, false)))));
_ = J.Set(self, N.wave, ref S[120], lv_51((Val)new Three.Mesh(J.M((Val)new Three.TorusGeometry(1d, 0.03d, 6d, 60d), N.rotateX, ref S[119], (Math.PI / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L4, 10485712d, false, true, 0.8d)))));
_ = J.Set(self, N.iceG, ref S[122], J.M((Val)new Three.ConeGeometry(0.34d, 2d, 6d), N.rotateX, ref S[121], Math.PI));
_ = J.Set(self, N.iceM, ref S[123], (Val)new Three.MeshBasicMaterial(J.O(L3, 13167871d, false)));
_ = J.Set(self, N.sh, ref S[126], J.M(J.A(0d, 1d, 2d), N.map, ref S[124], J.F0((_9) => lv_51((Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(1.1d, 24d), N.rotateX, ref S[125], ((-Math.PI) / 2d)), (Val)new Three.MeshBasicMaterial(J.O(L5, 0d, true, 0.45d, false, true, (-3d), (-3d))))))));
_ = J.Set(self, N.ballM, ref S[127], (Val)new Three.MeshBasicMaterial(J.O(L3, 1707536d, false)));
Val bg_53 = (Val)new Three.Group();
Val core_54 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(3.7d, 2d), J.Get(self, N.ballM, ref S[128]));
_ = J.M(bg_53, N.add, ref S[129], core_54);
Val crust_55 = J.New((Val)M_beasts.Sculpt_13);
{ double i_72_o = 0d;
for (; (i_72_o < 46d); i_72_o++) { double i_72 = i_72_o;
{ double y_73 = (1d - (((i_72 + 0.5d) / 46d) * 2d));
double r_74 = Math.Sqrt((1d - (y_73 * y_73)));
double a_75 = (i_72 * 2.39996d);
_ = J.M(crust_55, N.add, ref S[130], M_beasts.egg_8((1.28d + ((i_72 % 3d) * 0.12d)), 0.42d, 1.16d, J.F1((_10, q_76) => { _ = J.M(q_76, N.multiplyScalar, ref S[131], (1d + (Lib.Sin(((J.Xn(q_76, ref S[132]) * 6d) + i_72)) * 0.08d)));
return default(Val);
}), 10d, default(Val)), (J.T((i_72 % 2d)) ? 2760742d : 1840153d), J.A(((Lib.Cos(a_75) * r_74) * 3.75d), (y_73 * 3.75d), ((Lib.Sin(a_75) * r_74) * 3.75d)), J.M(J.A(Math.Acos(y_73), 0d, 0d), N.map, ref S[133], J.F2((_11, x_77, k_78) => (J.Eq(k_78, (Val)(0d)) ? (Val)(0d) : x_77))));
} } }
_ = J.Set(self, N.crust, ref S[135], J.M(crust_55, N.mesh, ref S[134], (Val)new Three.MeshLambertMaterial(J.O(L6, true)), bg_53));
_ = J.Set(self, N.halo2, ref S[136], M_fx.glowSprite_24((Val)(16760928d), 0.01d, 0.9d));
_ = J.M(bg_53, N.add, ref S[137], J.Get(self, N.halo2, ref S[138]));
_ = J.M(J.Get(bg_53, N.position, ref S[139]), N.set, ref S[140], J.X(C_52, ref S[141]), (J.Yn(C_52, ref S[142]) + 10.5d), (J.Zn(C_52, ref S[143]) - 9d));
_ = J.Set(self, N.ball, ref S[144], lv_51(bg_53));
return default(Val);
}
public static Val Yard_26_show(Val self, Val on_79) { { Arr t12 = J.It((J.T(out Val t13, J.Get(J.Get(self, N.G, ref S[145]), N.orbits, ref S[146])) ? t13 : J.A())); for (int it12 = 0; it12 < t12.n; it12++) { Val r_80 = t12.a[it12];
{ _ = J.Set(r_80, N.visible, ref S[147], !J.T(on_79));
} } }
{ Arr t14 = J.It(J.A(J.Get(self, N.line, ref S[148]), J.Get(self, N.pole, ref S[149]), J.Get(self, N.halo, ref S[150]))); for (int it14 = 0; it14 < t14.n; it14++) { Val o_81 = t14.a[it14];
{ _ = J.Set(o_81, N.visible, ref S[151], on_79);
} } }
return default(Val);
}
public static Val Yard_26_start(Val self, Val k_82) { Val G_83 = default(Val);
G_83 = J.Get(self, N.G, ref S[152]);
Val D_84 = J.Get(self, N.D, ref S[153]);
if (!J.T(J.Get(self, N.built, ref S[154]))) { _ = J.M(self, N.build, ref S[155]);
}
_ = J.Set(self, N.said, ref S[156], (Val)J.O0());
_ = J.Set(self, N.k, ref S[157], k_82);
_ = J.Set(self, N.gloom, ref S[158], 0.8d);
_ = J.Set(self, N.mode, ref S[159], "wait");
_ = J.Set(self, N.t, ref S[160], 0d);
_ = M_audio.setQuiet_28(false);
_ = J.Set(D_84, N.sable, ref S[161], true);
_ = J.Set(D_84, N.dressed, ref S[162], false);
Val go_85 = J.F0((_14) => { _ = J.Set(J.Get(G_83, N.opening, ref S[164]), N.day, ref S[165], 0.22d);
if (J.Eq(k_82, (Val)(9d))) { _ = J.M(self, N.last, ref S[166]);
} else { _ = J.M(self, N.land, ref S[167]);
}
return default(Val);
});
if ((J.Eq(J.Get(G_83, N.level, ref S[168]), (Val)("home")) && !J.Eq(J.Get(J.Get(G_83, N.voyage, ref S[169]), N.at, ref S[170]), (Val)("cwreck")))) { _ = J.M(self, N.place, ref S[171]);
_ = J.C(go_85);
} else { _ = J.M(J.Get(G_83, N.ui, ref S[172]), N.fadeTo, ref S[173], 1d, 0d, (J.Eq(k_82, (Val)(8d)) ? "#fffaf0" : "#0b0f1a"));
_ = J.M(D_84, N.move, ref S[174], "home", "The yard", J.F0((_15) => J.M(self, N.place, ref S[175])), go_85);
}
return default(Val);
}
public static Val Yard_26_place(Val self) { Val G_86 = J.Get(self, N.G, ref S[176]);
Val D_87 = J.Get(self, N.D, ref S[177]);
Val C_88 = J.M(self, N.spot, ref S[178]);
Val V_89 = J.Get(G_86, N.voyage, ref S[179]);
_ = J.M(D_87, N.unwreck, ref S[180]);
_ = J.M(V_89, N.moorAt, ref S[181], "home");
_ = J.Set(J.Get(V_89, N.planks, ref S[183]), N.visible, ref S[184], true);
_ = J.Set(J.Get(G_86, N.opening, ref S[186]), N.day, ref S[187], 0.22d);
_ = J.M(self, N.show, ref S[188], true);
_ = J.M(J.Get(G_86, N.player, ref S[189]), N.teleport, ref S[190], J.M(J.M(self, N.on, ref S[191], J.X(C_88, ref S[192]), (J.Zn(C_88, ref S[193]) + 4d)), N.clone, ref S[194]), Math.PI);
_ = J.Set(J.Get(G_86, N.player, ref S[198]), N.hp, ref S[199], J.Get(J.Get(G_86, N.player, ref S[196]), N.maxHp, ref S[197]));
Val T_90 = J.Get(J.Get(G_86, N.house, ref S[200]), N.table, ref S[201]);
Val k_91 = J.Get(G_86, N.keeper, ref S[202]);
Val s_92 = J.M(self, N.on, ref S[203], (J.Xn(T_90, ref S[204]) - 0.7d), (J.Zn(T_90, ref S[205]) + 1.05d));
_ = J.M(J.Get(k_91, N.pos, ref S[206]), N.copy, ref S[207], s_92);
_ = J.M(J.Get(J.Get(k_91, N.model, ref S[208]), N.position, ref S[209]), N.copy, ref S[210], s_92);
_ = J.M(J.Get(J.Get(k_91, N.model, ref S[211]), N.rotation, ref S[212]), N.set, ref S[213], 0d, J.M(D_87, N.face, ref S[214], s_92, T_90), 0d);
_ = J.Set(J.Get(k_91, N.model, ref S[216]), N.visible, ref S[217], true);
if (J.T(J.Get(k_91, N.flame, ref S[218]))) { _ = J.Set(J.Get(J.Get(k_91, N.flame, ref S[221]), N.g, ref S[222]), N.visible, ref S[223], false);
}
_ = J.M(J.Get(G_86, N.loss, ref S[224]), N.seat, ref S[225], k_91, true);
_ = J.M(D_87, N.person, ref S[226], J.Get(D_87, N.lark, ref S[227]), J.M(self, N.on, ref S[228], J.X(C_88, ref S[229]), (J.Zn(C_88, ref S[230]) - 4d)), J.Get(J.Get(G_86, N.player, ref S[231]), N.pos, ref S[232]), "home");
_ = J.Set(J.Get(D_87, N.lark, ref S[234]), N.watch, ref S[235], true);
_ = J.M(D_87, N.away, ref S[236], J.Get(D_87, N.june, ref S[237]));
_ = J.M(D_87, N.away, ref S[238], J.Get(D_87, N.orr, ref S[239]));
return default(Val);
}
public static Val Yard_26_stop(Val self) { Val G_93 = default(Val);
G_93 = J.Get(self, N.G, ref S[240]);
_ = J.M(J.Get(J.Get(J.Get(G_93, N.house, ref S[241]), N.wm, ref S[242]), N.color, ref S[243]), N.set, ref S[244], 9071156d);
_ = J.Set(J.Get(J.Get(G_93, N.house, ref S[247]), N.win, ref S[248]), N.visible, ref S[249], true);
{ Arr t23 = J.It(J.Get(self, N.shots, ref S[250])); for (int it23 = 0; it23 < t23.n; it23++) { Val s_94 = t23.a[it23];
{ _ = J.M(J.Get(G_93, N.scene, ref S[251]), N.remove, ref S[252], J.Get(s_94, N.m, ref S[253]));
} } }
_ = J.Set(self, N.shots, ref S[254], J.A());
{ Arr t24 = J.It((J.T(out Val t25, J.Get(self, N.sh, ref S[255])) ? t25 : J.A())); for (int it24 = 0; it24 < t24.n; it24++) { Val q_95 = t24.a[it24];
{ _ = J.Set(q_95, N.visible, ref S[256], false);
} } }
if (J.T(J.Get(self, N.built, ref S[257]))) { _ = J.Set(J.Get(self, N.wave, ref S[259]), N.visible, ref S[260], false);
_ = J.M(self, N.show, ref S[261], false);
_ = J.Set(J.Get(self, N.ball, ref S[263]), N.visible, ref S[264], false);
}
_ = J.Set(G_93, N.camView, ref S[265], Val.Null);
if (J.Eq(J.Get(G_93, N.hang, ref S[266]), self)) { _ = J.Set(G_93, N.hang, ref S[267], Val.Null);
}
_ = J.Set(J.Get(G_93, N.player, ref S[269]), N.frozen, ref S[270], false);
_ = M_audio.setQuiet_28(false);
if (J.T(J.Get(self, N.isl, ref S[271]))) { _ = J.M(J.Get(self, N.isl, ref S[272]), N.forEach, ref S[273], J.F1((_18, q_96) => { _ = J.M(J.Get(G_93, N.scene, ref S[274]), N.remove, ref S[275], q_96);
return default(Val);
}));
_ = J.Set(self, N.isl, ref S[276], Val.Null);
}
_ = J.Set(J.Get(self, N.D, ref S[278]), N.sable, ref S[279], false);
return default(Val);
}
public static Val Yard_26_again(Val self) { Val G_97 = J.Get(self, N.G, ref S[280]);
{ Arr t30 = J.It(J.Get(self, N.shots, ref S[281])); for (int it30 = 0; it30 < t30.n; it30++) { Val s_99 = t30.a[it30];
{ _ = J.M(J.Get(G_97, N.scene, ref S[282]), N.remove, ref S[283], J.Get(s_99, N.m, ref S[284]));
} } }
_ = J.Set(self, N.shots, ref S[285], J.A());
_ = J.Set(J.Get(self, N.wave, ref S[287]), N.visible, ref S[288], false);
Val C_98 = J.Get(self, N.C, ref S[289]);
_ = J.M(J.Get(G_97, N.player, ref S[290]), N.teleport, ref S[291], J.M(self, N.on, ref S[292], J.X(C_98, ref S[293]), (J.Zn(C_98, ref S[294]) + 5d)), Math.PI);
_ = J.M(self, N.next1, ref S[295], true);
return (Val)(true);
}
public static Val Yard_26_once(Val self, Val k_100, Val f_101) { if (J.T(J.GetK(J.Get(self, N.said, ref S[296]), k_100))) { return default(Val);
}
_ = J.SetK(J.Get(self, N.said, ref S[298]), k_100, 1d);
_ = J.C(f_101);
return default(Val);
}
public static Val Yard_26_get_still(Val self) { return (Val)(!J.Eq(J.Get(self, N.mode, ref S[299]), (Val)("duel")));
}
public static Val Yard_26_next(Val self) { return J.O(L7, (J.Eq(J.Get(self, N.mode, ref S[300]), (Val)("duel")) ? "Stop Lark" : "Put the pieces back"), J.Get(self, N.C, ref S[301]), "home");
}
public static Val Yard_26_land(Val self) { Val G_102 = J.Get(self, N.G, ref S[302]);
Val H_103 = J.Get(G_102, N.house, ref S[303]);
Val r_104 = J.Get(H_103, N.roof, ref S[304]);
_ = J.Set(self, N.mode, ref S[305], "land");
_ = J.Set(self, N.t, ref S[306], 0d);
_ = J.Set(J.Get(G_102, N.player, ref S[308]), N.frozen, ref S[309], true);
_ = J.M(J.Get(G_102, N.ui, ref S[310]), N.showHud, ref S[311], false);
_ = J.Set(G_102, N.hang, ref S[312], self);
_ = J.Set(self, N.r, ref S[314], J.M(r_104, N.clone, ref S[313]));
_ = J.Set(G_102, N.camView, ref S[318], J.O(L8, J.M(J.M(r_104, N.clone, ref S[315]), N.add, ref S[316], (Val)new Three.Vector3((-6d), 4.5d, 9d)), J.M(r_104, N.clone, ref S[317]), 50d));
return default(Val);
}
public static Val Yard_26_swing(Val self, Val dt_105) { Val G_106 = default(Val);
G_106 = J.Get(self, N.G, ref S[319]);
Val pl_107 = J.Get(G_106, N.player, ref S[320]);
Val t_108 = J.Get(self, N.t, ref S[321]);
if (J.Eq(J.Get(self, N.mode, ref S[322]), (Val)("land"))) { double y_109 = Lib.Max(0d, (26d - (J.N(t_108) * 24d)));
_ = J.M(J.Get(pl_107, N.pos, ref S[323]), N.set, ref S[324], J.X(J.Get(self, N.r, ref S[325]), ref S[326]), ((J.Yn(J.Get(self, N.r, ref S[327]), ref S[328]) + y_109) - ((J.N(t_108) > 1.08d) ? ((J.N(t_108) - 1.08d) * 18d) : 0d)), J.Z(J.Get(self, N.r, ref S[329]), ref S[330]));
_ = J.M(J.Get(pl_107, N.vel, ref S[331]), N.set, ref S[332], 0d, 0d, 0d);
_ = J.M(pl_107, N.hangPose, ref S[333], dt_105, G_106, 2.2d, 0.4d);
if ((y_109 == 0d)) { _ = J.M(self, N.once, ref S[334], "hit", J.F0((_25) => { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_106, N.shake, ref S[335], 0.9d);
_ = M_input.rumble_8(1d, 0.7d, 500d);
{ double i_110 = 0d;
for (; (i_110 < 4d); i_110++) { { _ = M_fx.burst_22(J.Get(self, N.r, ref S[336]), J.O(L9, 40d, J.At(J.A(14727256d, 11042880d, 14209216d, 13146716d), i_110), 9d, 1.4d, 0.5d, 5d));
} } }
_ = J.M(J.Get(G_106, N.ui, ref S[337]), N.fadeTo, ref S[338], 1d, 0.35d);
return default(Val);
}));
}
if ((J.N(t_108) > 2.2d)) { _ = J.Set(G_106, N.hang, ref S[339], Val.Null);
_ = J.M(pl_107, N.teleport, ref S[340], J.M(self, N.on, ref S[341], J.X(J.Get(self, N.C, ref S[342]), ref S[343]), (J.Zn(J.Get(self, N.C, ref S[344]), ref S[345]) + 4d)), Math.PI);
_ = J.Set(G_106, N.camView, ref S[346], Val.Null);
_ = J.M(G_106, N.turnCamera, ref S[347], 0d, 0.15d);
_ = J.M(G_106, N.snapCamera, ref S[348]);
_ = J.Set(pl_107, N.frozen, ref S[349], false);
_ = J.M(J.Get(G_106, N.ui, ref S[350]), N.fadeTo, ref S[351], 0d, 0.7d);
_ = J.M(J.Get(G_106, N.ui, ref S[352]), N.showHud, ref S[353], true);
_ = J.M(self, N.duel, ref S[354]);
}
return default(Val);
}
if (J.Eq(J.Get(G_106, N.hang, ref S[355]), self)) { _ = J.Set(G_106, N.hang, ref S[356], Val.Null);
}
return default(Val);
}
public static Val Yard_26_duel(Val self) { Val G_111 = J.Get(self, N.G, ref S[357]);
_ = J.Set(self, N.mode, ref S[358], "duel");
_ = J.Set(self, N.t, ref S[359], 0d);
_ = J.M(J.Get(G_111, N.ui, ref S[360]), N.call, ref S[361], "Ember", "That's our roof! We never finished it! Is this HOME?", 4d);
_ = J.M(J.Get(G_111, N.ui, ref S[362]), N.banner, ref S[363], "inside the sun", "Lark", "It's just the two of you");
_ = J.Set(self, N.atk, ref S[364], 3.2d);
_ = J.Set(self, N.down, ref S[365], 0d);
_ = J.Set(self, N.chain, ref S[366], 0d);
_ = J.M(self, N.next1, ref S[367], true);
_ = J.M(J.Get(G_111, N.ui, ref S[368]), N.objective, ref S[369], "Watch her lamp, and use the wisp that beats it", 9d);
return default(Val);
}
public static Val Yard_26_next1(Val self, Val calm_112) { _ = J.Set(self, N.ward, ref S[371], J.At(ORDER_22, (J.N(J.Get(self, N.hits, ref S[370])) % 3d)));
_ = J.Set(self, N.chain, ref S[372], 0d);
_ = J.Set(self, N.down, ref S[373], 0d);
if (J.T(calm_112)) { _ = J.Set(self, N.atk, ref S[374], 2.6d);
}
Val W_113 = J.GetK(WARD_21, J.Get(self, N.ward, ref S[375]));
if ((J.N(J.Get(self, N.hits, ref S[377])) < 3d)) { _ = J.M(self, N.once, ref S[378], ("w" + J.S(J.Get(self, N.ward, ref S[379]))), J.F0((_28) => { _ = J.Set(self, N.tip, ref S[380], 1.6d);
return default(Val);
}));
}
return default(Val);
}
public static Val Yard_26_get_final(Val self) { return (Val)((J.N(J.Get(self, N.hits, ref S[382])) >= 3d));
}
public static Val Yard_26_hop(Val self) { Val L_115 = default(Val);
Val G_114 = J.Get(self, N.G, ref S[383]);
L_115 = J.Get(J.Get(self, N.D, ref S[384]), N.lark, ref S[385]);
Val C_116 = J.Get(self, N.C, ref S[386]);
Val p_117 = J.Get(J.Get(G_114, N.player, ref S[387]), N.pos, ref S[388]);
{ double i_118 = 0d;
for (; (i_118 < 24d); i_118++) { { double a_119 = (Lib.Random() * 6.283d);
double r_120 = (2.5d + (Lib.Random() * 4.5d));
double x_121 = (J.Xn(C_116, ref S[389]) + (Lib.Sin(a_119) * r_120));
double z_122 = (J.Zn(C_116, ref S[390]) + (Lib.Cos(a_119) * r_120));
double d_123 = Lib.Hypot((x_121 - J.Xn(p_117, ref S[391])), (z_122 - J.Zn(p_117, ref S[392])));
if ((((d_123 < 4.5d) || (d_123 > 11d)) || !J.T(J.M(self, N.ok, ref S[393], x_121, z_122)))) { continue;
}
if (J.T(J.Get(L_115, N.col, ref S[394]))) { _ = J.M(M_world.colliders_155, N.splice, ref S[395], J.M(M_world.colliders_155, N.indexOf, ref S[396], J.Get(L_115, N.col, ref S[397])), 1d);
_ = J.Set(L_115, N.col, ref S[398], Val.Null);
}
_ = M_audio.sfx_20((Val)("gust"), 0.6d);
_ = J.M(L_115, N.fly, ref S[399], J.M(self, N.on, ref S[400], x_121, z_122), (J.T(J.Get(self, N.final, ref S[401])) ? 0.45d : 0.65d), 2d, J.F0((_31) => { _ = J.Set(L_115, N.watch, ref S[402], true);
_ = J.M(L_115, N.play, ref S[403], "Idle");
return default(Val);
}));
return default(Val);
} } }
return default(Val);
}
public static Val Yard_26_targets(Val self, Val consider_124) { if (J.Eq(J.Get(self, N.mode, ref S[404]), (Val)("duel"))) { _ = J.C(consider_124, J.M(J.M(J.M(v_17, N.copy, ref S[405], J.Get(J.Get(J.Get(self, N.D, ref S[406]), N.lark, ref S[407]), N.pos, ref S[408])), N.setY, ref S[409], (J.Yn(J.Get(J.Get(J.Get(self, N.D, ref S[410]), N.lark, ref S[411]), N.pos, ref S[412]), ref S[413]) + 1.1d)), N.clone, ref S[414]), 1.2d);
}
return default(Val);
}
public static Val Yard_26_cast(Val self, Val kind_125) { if (!J.Eq(J.Get(self, N.mode, ref S[415]), (Val)("duel"))) { return (Val)((!J.Eq(J.Get(self, N.mode, ref S[416]), Val.Null) && !J.Eq(J.Get(self, N.mode, ref S[417]), (Val)("wait"))));
}
Val p_126 = J.Get(J.Get(J.Get(self, N.G, ref S[418]), N.player, ref S[419]), N.pos, ref S[420]);
Val L_127 = J.Get(J.Get(J.Get(self, N.D, ref S[421]), N.lark, ref S[422]), N.pos, ref S[423]);
if ((J.N(J.M(p_126, N.distanceTo, ref S[425], L_127)) < 20d)) { _ = J.Set(self, N.shot, ref S[427], J.O(L10, kind_125, (0.12d + (J.N(J.M(p_126, N.distanceTo, ref S[426], L_127)) * 0.018d))));
}
return (Val)(false);
}
public static Val Yard_26_pound(Val self, Val p_128) { if (((J.Eq(J.Get(self, N.mode, ref S[428]), (Val)("duel")) && (J.N(J.Get(self, N.down, ref S[430])) > 0d)) && (J.N(J.M(p_128, N.distanceTo, ref S[435], J.Get(J.Get(J.Get(self, N.D, ref S[436]), N.lark, ref S[437]), N.pos, ref S[438]))) < 4.5d))) { _ = J.M(self, N.land1, ref S[439]);
}
return default(Val);
}
public static Val Yard_26_hit(Val self, Val kind_129) { Val G_130 = J.Get(self, N.G, ref S[440]);
Val L_131 = J.Get(J.Get(self, N.D, ref S[441]), N.lark, ref S[442]);
if ((J.N(J.Get(self, N.down, ref S[444])) > 0d)) { _ = J.M(self, N.land1, ref S[445]);
return default(Val);
}
Val W_132 = J.GetK(WARD_21, J.Get(self, N.ward, ref S[446]));
if (!J.Eq(J.Get(W_132, N.by, ref S[447]), kind_129)) { _ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.M(J.M(v_17, N.copy, ref S[448], J.Get(L_131, N.pos, ref S[449])), N.setY, ref S[450], (J.Yn(J.Get(L_131, N.pos, ref S[451]), ref S[452]) + 1.2d)), J.O(L11, 20d, J.Get(W_132, N.c, ref S[453]), 6d, 0.4d, 0.4d));
if (((J.Set(self, N.wrong, ref S[455], ((J.T(out double t35, J.Gn(self, N.wrong, ref S[454])) ? t35 : 0d) + 1d)) % 2d) == 0d)) { _ = J.M(J.Get(G_130, N.ui, ref S[456]), N.call, ref S[457], "Ember", J.Get(W_132, N.say, ref S[458]), 3d);
}
return default(Val);
}
_ = M_audio.sfx_20((Val)("ice"), default(Val));
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = J.M(G_130, N.hitStop, ref S[459], 0.1d);
_ = J.M(G_130, N.shake, ref S[460], 0.4d);
_ = M_input.rumble_8(0.8d, 0.5d, 220d);
_ = M_fx.burst_22(J.M(J.M(v_17, N.copy, ref S[461], J.Get(L_131, N.pos, ref S[462])), N.setY, ref S[463], (J.Yn(J.Get(L_131, N.pos, ref S[464]), ref S[465]) + 1.2d)), J.O(L11, 80d, J.Get(W_132, N.c, ref S[466]), 12d, 0.8d, 0.6d));
_ = J.Set(self, N.wrong, ref S[467], 0d);
_ = M_audio.bell_26((Val)((2d + (J.N(J.Get(self, N.chain, ref S[468])) * 3d))), 0.6d);
if (J.T(J.Get(self, N.final, ref S[469]))) { _ = (J.N(J.Set(self, N.chain, ref S[471], J.N(J.Get(self, N.chain, ref S[470])) + 1d)) - 1d);
if ((J.N(J.Get(self, N.chain, ref S[473])) >= 3d)) { _ = J.M(self, N.snap, ref S[474]);
return default(Val);
}
_ = J.Set(self, N.ward, ref S[478], J.At(ORDER_22, (((J.N(J.M(ORDER_22, N.indexOf, ref S[475], J.Get(self, N.ward, ref S[476]))) + 1d) + (double)(J.I(J.N(J.Get(self, N.chain, ref S[477]))) & J.I(1d))) % 3d)));
_ = J.Set(self, N.chainT, ref S[479], 8d);
_ = J.Set(self, N.atk, ref S[481], Lib.Max(J.Gn(self, N.atk, ref S[480]), 1.1d));
_ = J.M(L_131, N.play, ref S[482], "Hit_A", true, 1.6d);
return default(Val);
}
_ = J.Set(self, N.down, ref S[483], 3.4d);
_ = J.M(self, N.clear1, ref S[484]);
_ = J.Set(L_131, N.rest, ref S[485], "Sit_Floor_Idle");
_ = J.M(L_131, N.play, ref S[486], "Hit_A", true);
_ = J.M(J.Get(G_130, N.ui, ref S[487]), N.objective, ref S[488], "Now! Hit her with anything!", 3d);
return default(Val);
}
public static Val Yard_26_clear1(Val self) { _ = J.Set(self, N.tell, ref S[489], 0d);
{ Arr t36 = J.It(J.Get(self, N.shots, ref S[490])); for (int it36 = 0; it36 < t36.n; it36++) { Val s_133 = t36.a[it36];
{ _ = J.M(J.Get(J.Get(self, N.G, ref S[491]), N.scene, ref S[492]), N.remove, ref S[493], J.Get(s_133, N.m, ref S[494]));
} } }
_ = J.Set(self, N.shots, ref S[495], J.A());
_ = J.Set(J.Get(self, N.wave, ref S[497]), N.visible, ref S[498], false);
{ Arr t38 = J.It(J.Get(self, N.sh, ref S[499])); for (int it38 = 0; it38 < t38.n; it38++) { Val q_134 = t38.a[it38];
{ _ = J.Set(q_134, N.visible, ref S[500], false);
} } }
return default(Val);
}
public static Val Yard_26_land1(Val self) { Val G_135 = J.Get(self, N.G, ref S[501]);
Val L_136 = J.Get(J.Get(self, N.D, ref S[502]), N.lark, ref S[503]);
_ = (J.N(J.Set(self, N.hits, ref S[505], J.N(J.Get(self, N.hits, ref S[504])) + 1d)) - 1d);
_ = J.Set(self, N.down, ref S[506], 0d);
_ = J.Set(L_136, N.rest, ref S[507], "Idle");
_ = J.M(L_136, N.play, ref S[508], "Hit_A", true, 1.3d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(G_135, N.hitStop, ref S[509], 0.14d);
_ = J.M(G_135, N.shake, ref S[510], 0.5d);
_ = M_input.rumble_8(1d, 0.7d, 300d);
_ = M_fx.burst_22(J.M(J.M(v_17, N.copy, ref S[511], J.Get(L_136, N.pos, ref S[512])), N.setY, ref S[513], (J.Yn(J.Get(L_136, N.pos, ref S[514]), ref S[515]) + 1d)), J.O(L11, 90d, 16769696d, 14d, 0.9d, 0.7d));
_ = J.M(self, N.next1, ref S[516], true);
_ = J.Set(self, N.atk, ref S[517], 2d);
if (J.T(J.Get(self, N.final, ref S[518]))) { _ = J.M(J.Get(G_135, N.ui, ref S[519]), N.call, ref S[520], "Ember", "She's changing! Three in a row! Keep up with her!", 3.6d);
_ = J.M(J.Get(G_135, N.ui, ref S[521]), N.objective, ref S[522], "Three in a row: watch the lamp", 8d);
}
_ = J.Set(self, N.later, ref S[524], J.F0((_38) => J.M(self, N.hop, ref S[523])));
return default(Val);
}
public static Val Yard_26_snap(Val self) { Val G_137 = J.Get(self, N.G, ref S[525]);
Val L_138 = J.Get(J.Get(self, N.D, ref S[526]), N.lark, ref S[527]);
_ = J.M(self, N.clear1, ref S[528]);
_ = J.Set(self, N.mode, ref S[529], "snap");
_ = J.Set(self, N.t, ref S[530], 0d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = M_audio.sfx_20((Val)("fall"), default(Val));
_ = J.M(G_137, N.hitStop, ref S[531], 0.3d);
_ = J.M(G_137, N.slowMo, ref S[532], 1d);
_ = J.M(G_137, N.shake, ref S[533], 0.9d);
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(J.Get(G_137, N.ui, ref S[534]), N.flash, ref S[535], 0.6d, "#ffe6b0");
_ = M_fx.burst_22(J.M(J.M(v_17, N.copy, ref S[536], J.Get(L_138, N.pos, ref S[537])), N.setY, ref S[538], (J.Yn(J.Get(L_138, N.pos, ref S[539]), ref S[540]) + 1.4d)), J.O(L11, 160d, 16767370d, 17d, 1.3d, 0.8d));
_ = J.M(L_138, N.play, ref S[541], "Hit_A", true, 0.8d);
_ = J.Set(J.Get(self, N.halo, ref S[543]), N.visible, ref S[544], false);
_ = J.Set(J.Get(self, N.wl, ref S[546]), N.visible, ref S[547], false);
_ = J.Set(J.Get(G_137, N.player, ref S[549]), N.frozen, ref S[550], true);
_ = J.M(J.Get(G_137, N.ui, ref S[551]), N.objective, ref S[552], "");
return default(Val);
}
public static Val Yard_26_attack(Val self) { Val G_139 = J.Get(self, N.G, ref S[553]);
Val L_140 = J.Get(J.Get(self, N.D, ref S[554]), N.lark, ref S[555]);
Val p_141 = J.Get(J.Get(G_139, N.player, ref S[556]), N.pos, ref S[557]);
if (J.Eq(J.Get(self, N.ward, ref S[558]), (Val)("ember"))) { double a_142 = Lib.Atan2((J.Xn(p_141, ref S[559]) - J.Xn(J.Get(L_140, N.pos, ref S[560]), ref S[561])), (J.Zn(p_141, ref S[562]) - J.Zn(J.Get(L_140, N.pos, ref S[563]), ref S[564])));
{ Arr t42 = J.It((J.T(J.Get(self, N.final, ref S[565])) ? J.A((-0.5d), (-0.25d), 0d, 0.25d, 0.5d) : J.A((-0.3d), 0d, 0.3d))); for (int it42 = 0; it42 < t42.n; it42++) { Val o_143 = t42.a[it42];
{ Val m_144 = M_fx.glowSprite_24((Val)(16742954d), 2.6d, 1d);
_ = J.Set(J.Tmp(out Val t43, J.M(J.Get(m_144, N.position, ref S[566]), N.copy, ref S[567], J.Get(L_140, N.pos, ref S[568]))), N.y, ref S[570], (J.Yn(t43, ref S[569]) + 1.1d));
_ = J.Set(J.Get(m_144, N.userData, ref S[572]), N.level, ref S[573], "home");
_ = J.M(J.Get(G_139, N.scene, ref S[574]), N.add, ref S[575], m_144);
_ = M_levels.placeNew_13(m_144);
_ = J.M(J.Get(self, N.shots, ref S[576]), N.push, ref S[577], J.O(L12, "fire", m_144, 0d, (Lib.Sin(J.N(J.Add((Val)(a_142), o_143))) * 12d), (Lib.Cos(J.N(J.Add((Val)(a_142), o_143))) * 12d)));
} } }
_ = M_audio.sfx_20((Val)("ember"), default(Val));
} else if (J.Eq(J.Get(self, N.ward, ref S[578]), (Val)("ice"))) { { double i_145 = 0d;
for (; (i_145 < 3d); i_145++) { { Val m_146 = (Val)new Three.Mesh(J.Get(self, N.iceG, ref S[579]), J.Get(self, N.iceM, ref S[580]));
_ = J.Set(J.Get(m_146, N.userData, ref S[582]), N.level, ref S[583], "home");
_ = J.Set(J.Get(m_146, N.userData, ref S[585]), N.crisp, ref S[586], true);
_ = J.Set(m_146, N.visible, ref S[587], false);
_ = J.M(J.Get(G_139, N.scene, ref S[588]), N.add, ref S[589], m_146);
_ = M_levels.placeNew_13(m_146);
_ = J.M(J.Get(self, N.shots, ref S[590]), N.push, ref S[591], J.O(L13, "ice", m_146, ((-i_145) * 0.55d), i_145));
} } }
_ = M_audio.sfx_20((Val)("ice"), default(Val));
} else { _ = J.Set(J.Get(self, N.wave, ref S[593]), N.visible, ref S[594], true);
_ = J.Set(J.Tmp(out Val t48, J.M(J.Get(J.Get(self, N.wave, ref S[595]), N.position, ref S[596]), N.copy, ref S[597], J.Get(L_140, N.pos, ref S[598]))), N.y, ref S[600], (J.Yn(t48, ref S[599]) + 0.45d));
_ = J.Set(self, N.wr, ref S[601], 0.6d);
_ = J.Set(self, N.whit, ref S[602], false);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}

return default(Val);
}
public static Val Yard_26_fight(Val self, Val dt_147) { Val G_148 = J.Get(self, N.G, ref S[603]);
Val D_149 = J.Get(self, N.D, ref S[604]);
Val L_150 = J.Get(D_149, N.lark, ref S[605]);
Val p_151 = J.Get(J.Get(G_148, N.player, ref S[606]), N.pos, ref S[607]);
Val pl_152 = J.Get(G_148, N.player, ref S[608]);
if ((J.T(J.Get(self, N.shot, ref S[609])) && (J.Set(J.Tmp(out Val t50, J.Get(self, N.shot, ref S[613])), N.t, ref S[615], (J.N(J.Get(t50, N.t, ref S[614])) - J.N(dt_147))) <= 0d))) { Val k_154 = J.Get(J.Get(self, N.shot, ref S[616]), N.kind, ref S[617]);
_ = J.Set(self, N.shot, ref S[618], Val.Null);
_ = J.M(self, N.hit, ref S[619], k_154);
if (!J.Eq(J.Get(self, N.mode, ref S[620]), (Val)("duel"))) { return default(Val);
}
}
if (J.T(J.Get(self, N.later, ref S[621]))) { Val f_155 = J.Get(self, N.later, ref S[622]);
_ = J.Set(self, N.later, ref S[623], Val.Null);
_ = J.C(f_155);
}
if (((J.N(J.Get(self, N.tip, ref S[625])) > 0d) && (J.Set(self, N.tip, ref S[629], (J.N(J.Get(self, N.tip, ref S[628])) - J.N(dt_147))) <= 0d))) { _ = J.M(J.Get(G_148, N.ui, ref S[630]), N.call, ref S[631], "Ember", J.Get(J.GetK(WARD_21, J.Get(self, N.ward, ref S[632])), N.say, ref S[633]), 3.4d);
}
if ((J.N(J.Get(self, N.down, ref S[635])) > 0d)) { _ = J.Set(self, N.down, ref S[637], (J.N(J.Get(self, N.down, ref S[636])) - J.N(dt_147)));
if ((J.N(J.Get(self, N.down, ref S[639])) <= 0d)) { _ = J.Set(L_150, N.rest, ref S[640], "Idle");
_ = J.M(L_150, N.play, ref S[641], "Idle");
_ = J.M(self, N.hop, ref S[642]);
_ = J.Set(self, N.atk, ref S[643], 1.8d);
}
} else if ((J.N(J.Get(self, N.tell, ref S[645])) > 0d)) { _ = J.Set(self, N.tell, ref S[647], (J.N(J.Get(self, N.tell, ref S[646])) - J.N(dt_147)));
if ((J.N(J.Get(self, N.tell, ref S[649])) <= 0d)) { _ = J.M(self, N.attack, ref S[650]);
_ = J.Set(self, N.atk, ref S[653], (J.T(J.Get(self, N.final, ref S[651])) ? 2.3d : (2.9d - (J.N(J.Get(self, N.hits, ref S[652])) * 0.3d))));
_ = J.Set(self, N.go, ref S[654], 0.9d);
}
} else if ((J.Set(self, N.atk, ref S[660], (J.Gn(self, N.atk, ref S[658]) - (J.N(dt_147) * (J.T(J.Get(G_148, N.peace, ref S[659])) ? 0d : 1d)))) <= 0d)) { _ = J.Set(self, N.tell, ref S[662], (J.T(J.Get(self, N.final, ref S[661])) ? 0.55d : 0.8d));
_ = J.M(L_150, N.play, ref S[663], "Cheer", true, 1.6d);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
}


if ((((J.N(J.Get(self, N.go, ref S[665])) > 0d) && (J.Set(self, N.go, ref S[669], (J.N(J.Get(self, N.go, ref S[668])) - J.N(dt_147))) <= 0d)) && (J.N(J.Get(self, N.down, ref S[671])) <= 0d))) { _ = J.M(self, N.hop, ref S[672]);
}
if (((J.T(J.Get(self, N.final, ref S[673])) && J.T(J.Get(self, N.chain, ref S[674]))) && (J.Set(self, N.chainT, ref S[678], (J.Gn(self, N.chainT, ref S[677]) - J.N(dt_147))) <= 0d))) { _ = J.Set(self, N.chain, ref S[679], 0d);
_ = J.M(J.Get(G_148, N.ui, ref S[680]), N.hint, ref S[681], "Too slow. Three in a row!", 3d);
}
if ((!J.T(J.Get(L_150, N.move, ref S[682])) && !J.T(J.Get(self, N.down, ref S[683])))) { double d_156 = Lib.Hypot((J.Xn(p_151, ref S[684]) - J.Xn(J.Get(L_150, N.pos, ref S[685]), ref S[686])), (J.Zn(p_151, ref S[687]) - J.Zn(J.Get(L_150, N.pos, ref S[688]), ref S[689])));
if (((d_156 < 2.6d) && !(J.N(J.Get(self, N.tell, ref S[691])) > 0d))) { _ = J.M(self, N.hop, ref S[692]);
}
}
{ double i_157 = (J.Len(J.Get(self, N.shots, ref S[693])) - 1d);
for (; (i_157 >= 0d); i_157--) { { Val s_158 = J.At(J.Get(self, N.shots, ref S[694]), i_157);
_ = J.Set(s_158, N.t, ref S[696], J.Add(J.Get(s_158, N.t, ref S[695]), dt_147));
bool off_159 = false;
if (J.Eq(J.Get(s_158, N.k, ref S[697]), (Val)("fire"))) { _ = J.Set(J.Tmp(out Val t51, J.Get(J.Get(s_158, N.m, ref S[698]), N.position, ref S[699])), N.x, ref S[702], (J.Xn(t51, ref S[700]) + (J.N(J.Get(s_158, N.dx, ref S[701])) * J.N(dt_147))));
_ = J.Set(J.Tmp(out Val t52, J.Get(J.Get(s_158, N.m, ref S[703]), N.position, ref S[704])), N.z, ref S[707], (J.Zn(t52, ref S[705]) + (J.N(J.Get(s_158, N.dz, ref S[706])) * J.N(dt_147))));
_ = J.Set(J.Get(J.Get(s_158, N.m, ref S[718]), N.position, ref S[719]), N.y, ref S[720], (M_world.groundAt_145(J.Xn(J.Get(J.Get(s_158, N.m, ref S[710]), N.position, ref S[711]), ref S[712]), J.Zn(J.Get(J.Get(s_158, N.m, ref S[713]), N.position, ref S[714]), ref S[715]), (J.Yn(J.Get(self, N.C, ref S[716]), ref S[717]) + 3d)) + 1d));
if ((Lib.Random() < (J.N(dt_147) * 40d))) { _ = M_fx.spawn_19(J.Get(J.Get(s_158, N.m, ref S[721]), N.position, ref S[722]), J.O(L14, 0d, 1d, 0d), J.O(L15, 16742954d, 0.4d, 0.5d));
}
if (((Lib.Hypot((J.Xn(p_151, ref S[731]) - J.Xn(J.Get(J.Get(s_158, N.m, ref S[732]), N.position, ref S[733]), ref S[734])), (J.Zn(p_151, ref S[735]) - J.Zn(J.Get(J.Get(s_158, N.m, ref S[736]), N.position, ref S[737]), ref S[738]))) < 1d) && (Math.Abs(((J.Yn(p_151, ref S[743]) + 0.9d) - J.Yn(J.Get(J.Get(s_158, N.m, ref S[744]), N.position, ref S[745]), ref S[746]))) < 1.2d))) { _ = J.M(pl_152, N.hurt, ref S[747], J.Get(J.Get(s_158, N.m, ref S[748]), N.position, ref S[749]), G_148);
_ = (off_159 = true);
}
if ((J.N(J.Get(s_158, N.t, ref S[751])) > 1.8d)) { _ = (off_159 = true);
}
} else { if ((J.N(J.Get(s_158, N.t, ref S[753])) < 0d)) { continue;
}
if (!J.T(J.Get(s_158, N.at, ref S[754]))) { _ = J.Set(s_158, N.at, ref S[762], J.M(self, N.on, ref S[755], (J.Xn(p_151, ref S[756]) + (J.Xn(J.Get(pl_152, N.vel, ref S[757]), ref S[758]) * 0.3d)), (J.Zn(p_151, ref S[759]) + (J.Zn(J.Get(pl_152, N.vel, ref S[760]), ref S[761]) * 0.3d))));
_ = J.Set(J.Get(s_158, N.m, ref S[764]), N.visible, ref S[765], true);
}
Val q_160 = J.GetK(J.Get(self, N.sh, ref S[766]), J.Get(s_158, N.i, ref S[767]));
_ = J.Set(q_160, N.visible, ref S[768], true);
_ = J.Set(J.Tmp(out Val t55, J.M(J.Get(q_160, N.position, ref S[769]), N.copy, ref S[770], J.Get(s_158, N.at, ref S[771]))), N.y, ref S[773], (J.Yn(t55, ref S[772]) + 0.06d));
double k_161 = clamp_19((Val)((J.N(J.Get(s_158, N.t, ref S[774])) / 0.85d)), 0d, 1d);
_ = J.M(J.Get(q_160, N.scale, ref S[775]), N.setScalar, ref S[776], (0.4d + (k_161 * 0.7d)));
_ = J.Set(J.Tmp(out Val t56, J.M(J.Get(J.Get(s_158, N.m, ref S[777]), N.position, ref S[778]), N.copy, ref S[779], J.Get(s_158, N.at, ref S[780]))), N.y, ref S[782], (J.Yn(t56, ref S[781]) + (1d + ((1d - (k_161 * k_161)) * 9d))));
if ((k_161 == 1d)) { _ = (off_159 = true);
_ = J.Set(q_160, N.visible, ref S[783], false);
_ = M_audio.sfx_20((Val)("ice"), 0.7d);
_ = M_fx.burst_22(J.Get(s_158, N.at, ref S[784]), J.O(L11, 24d, 13167871d, 7d, 0.5d, 0.5d));
if (((Lib.Hypot((J.Xn(p_151, ref S[791]) - J.Xn(J.Get(s_158, N.at, ref S[792]), ref S[793])), (J.Zn(p_151, ref S[794]) - J.Zn(J.Get(s_158, N.at, ref S[795]), ref S[796]))) < 1.35d) && (J.Yn(p_151, ref S[800]) < (J.Yn(J.Get(s_158, N.at, ref S[801]), ref S[802]) + 1.6d)))) { _ = J.M(pl_152, N.hurt, ref S[803], J.Get(s_158, N.at, ref S[804]), G_148);
}
}
}
if (off_159) { _ = J.M(J.Get(G_148, N.scene, ref S[805]), N.remove, ref S[806], J.Get(s_158, N.m, ref S[807]));
_ = J.M(J.Get(self, N.shots, ref S[808]), N.splice, ref S[809], i_157, 1d);
}
} } }
if (J.T(J.Get(J.Get(self, N.wave, ref S[810]), N.visible, ref S[811]))) { _ = J.Set(self, N.wr, ref S[813], (J.Gn(self, N.wr, ref S[812]) + (J.N(dt_147) * 8.5d)));
_ = J.M(J.Get(J.Get(self, N.wave, ref S[814]), N.scale, ref S[815]), N.set, ref S[816], J.Get(self, N.wr, ref S[817]), 2.4d, J.Get(self, N.wr, ref S[818]));
_ = J.Set(J.Get(J.Get(self, N.wave, ref S[822]), N.material, ref S[823]), N.opacity, ref S[824], (0.85d * (1d - (J.Gn(self, N.wr, ref S[821]) / 15d))));
double d_162 = Lib.Hypot((J.Xn(p_151, ref S[825]) - J.Xn(J.Get(J.Get(self, N.wave, ref S[826]), N.position, ref S[827]), ref S[828])), (J.Zn(p_151, ref S[829]) - J.Zn(J.Get(J.Get(self, N.wave, ref S[830]), N.position, ref S[831]), ref S[832])));
if (((!J.T(J.Get(self, N.whit, ref S[833])) && (Math.Abs((d_162 - J.Gn(self, N.wr, ref S[835]))) < 0.55d)) && (J.Yn(p_151, ref S[840]) < (J.Yn(J.Get(J.Get(self, N.wave, ref S[841]), N.position, ref S[842]), ref S[843]) + 0.55d)))) { _ = J.Set(self, N.whit, ref S[844], true);
_ = J.M(pl_152, N.hurt, ref S[845], J.Get(J.Get(self, N.wave, ref S[846]), N.position, ref S[847]), G_148);
}
if ((J.Gn(self, N.wr, ref S[849]) > 14d)) { _ = J.Set(J.Get(self, N.wave, ref S[851]), N.visible, ref S[852], false);
}
}
Val c_153 = J.Get(J.GetK(WARD_21, J.Get(self, N.ward, ref S[853])), N.c, ref S[854]);
_ = J.Set(J.Get(self, N.halo, ref S[858]), N.visible, ref S[859], (J.N(J.Get(self, N.down, ref S[857])) <= 0d));
_ = J.M(J.Get(J.Get(J.Get(self, N.halo, ref S[860]), N.material, ref S[861]), N.color, ref S[862]), N.setHex, ref S[863], c_153);
_ = J.Set(J.Tmp(out Val t60, J.M(J.Get(J.Get(self, N.halo, ref S[864]), N.position, ref S[865]), N.copy, ref S[866], J.Get(J.Get(L_150, N.model, ref S[867]), N.position, ref S[868]))), N.y, ref S[871], (J.Yn(t60, ref S[869]) + (1.1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[870])) * 3d)) * 0.12d))));
_ = J.M(J.Get(J.Get(self, N.halo, ref S[872]), N.rotation, ref S[873]), N.set, ref S[874], (Lib.Sin((J.N(J.Get(self, N.t, ref S[875])) * 1.7d)) * 0.25d), (J.N(J.Get(self, N.t, ref S[876])) * 2d), (Lib.Cos((J.N(J.Get(self, N.t, ref S[877])) * 1.3d)) * 0.25d));
_ = J.Set(J.Get(self, N.wl, ref S[879]), N.visible, ref S[880], true);
_ = J.M(J.Get(J.Get(J.Get(self, N.wl, ref S[881]), N.material, ref S[882]), N.color, ref S[883]), N.setHex, ref S[884], c_153);
_ = J.M(J.Get(J.Get(self, N.wl, ref S[885]), N.scale, ref S[886]), N.setScalar, ref S[887], (((J.N(J.Get(self, N.tell, ref S[889])) > 0d) ? (4d + Lib.Sin((J.N(J.Get(self, N.t, ref S[890])) * 40d))) : 1.9d) + ((J.N(J.Get(self, N.down, ref S[892])) > 0d) ? (-1.2d) : 0d)));
return default(Val);
}
public static Val Yard_26_carry(Val self) { Val L_163 = J.Get(J.Get(self, N.D, ref S[893]), N.lark, ref S[894]);
Val m_164 = J.Get(J.Get(L_163, N.model, ref S[895]), N.position, ref S[896]);
double y_165 = J.Gn(L_163, N.yaw, ref S[897]);
_ = J.M(J.Get(J.Get(self, N.pole, ref S[898]), N.position, ref S[899]), N.set, ref S[900], (J.Xn(m_164, ref S[901]) + (Lib.Cos(y_165) * 0.5d)), (J.Yn(m_164, ref S[902]) + ((J.N(J.Get(self, N.down, ref S[904])) > 0d) ? 0.1d : 0.05d)), (J.Zn(m_164, ref S[905]) - (Lib.Sin(y_165) * 0.5d)));
_ = J.M(J.Get(J.Get(self, N.pole, ref S[906]), N.rotation, ref S[907]), N.set, ref S[908], (((J.N(J.Get(self, N.down, ref S[910])) > 0d) || J.T(J.Get(self, N.broken, ref S[911]))) ? 1.35d : ((J.N(J.Get(self, N.tell, ref S[913])) > 0d) ? (-0.4d) : 0.12d)), y_165, 0d, "YXZ");
if (J.T(J.Get(self, N.broken, ref S[914]))) { _ = J.M(J.Get(J.Get(self, N.pole, ref S[915]), N.scale, ref S[916]), N.setScalar, ref S[917], 0.55d);
} else { _ = J.M(J.Get(J.Get(self, N.pole, ref S[918]), N.scale, ref S[919]), N.setScalar, ref S[920], 1d);
}
return default(Val);
}
public static Val Yard_26_talk(Val self) { Val G_166 = default(Val);
Val C_169 = default(Val);
G_166 = J.Get(self, N.G, ref S[921]);
Val D_167 = J.Get(self, N.D, ref S[922]);
Val L_168 = J.Get(D_167, N.lark, ref S[923]);
C_169 = J.Get(self, N.C, ref S[924]);
_ = J.Set(self, N.mode, ref S[925], "talk");
_ = J.Set(self, N.t, ref S[926], 0d);
_ = J.Set(self, N.broken, ref S[927], true);
_ = J.Set(L_168, N.move, ref S[928], Val.Null);
_ = J.M(J.Get(L_168, N.pos, ref S[929]), N.copy, ref S[930], J.M(self, N.on, ref S[931], J.X(C_169, ref S[932]), (J.Zn(C_169, ref S[933]) - 1.6d)));
_ = J.Set(L_168, N.watch, ref S[934], false);
_ = J.Set(L_168, N.rest, ref S[935], "Idle");
_ = J.M(L_168, N.play, ref S[936], "Idle");
_ = J.Set(L_168, N.yaw, ref S[937], 0d);
Val pl_170 = J.Get(G_166, N.player, ref S[938]);
_ = J.M(pl_170, N.teleport, ref S[939], J.M(self, N.on, ref S[940], (J.Xn(C_169, ref S[941]) + 0.4d), (J.Zn(C_169, ref S[942]) + 2.4d)), Math.PI);
_ = J.M(D_167, N.person, ref S[943], J.Get(D_167, N.june, ref S[944]), J.M(self, N.on, ref S[945], (J.Xn(C_169, ref S[946]) - 0.9d), (J.Zn(C_169, ref S[947]) + 0.6d)), J.Get(L_168, N.pos, ref S[948]), "home");
_ = J.Set(G_166, N.camView, ref S[949], Val.Null);
_ = J.M(J.Get(G_166, N.story, ref S[950]), N.scene, ref S[951], JUNE_23, J.F0((_44) => { _ = J.Set(self, N.mode, ref S[952], "walk");
_ = J.Set(self, N.t, ref S[953], 0d);
_ = J.M(J.Get(G_166, N.ui, ref S[954]), N.showHud, ref S[955], false);
_ = M_audio.sfx_20((Val)("land"), default(Val));
Val k_171 = J.Get(G_166, N.keeper, ref S[956]);
_ = J.M(J.Get(G_166, N.loss, ref S[957]), N.seat, ref S[958], k_171, false);
_ = J.Set(self, N.from, ref S[961], J.M(J.Get(k_171, N.pos, ref S[959]), N.clone, ref S[960]));
_ = J.Set(self, N.to, ref S[965], J.M(self, N.on, ref S[962], (J.Xn(C_169, ref S[963]) + 0.9d), (J.Zn(C_169, ref S[964]) + 0.5d)));
Val m_172 = J.M(J.M(J.Get(self, N.from, ref S[966]), N.clone, ref S[967]), N.lerp, ref S[968], J.Get(self, N.to, ref S[969]), 0.7d);
_ = J.Set(G_166, N.camView, ref S[975], J.O(L8, (Val)new Three.Vector3((J.Xn(C_169, ref S[970]) + 5.4d), (J.Yn(C_169, ref S[971]) + 2.6d), (J.Zn(C_169, ref S[972]) + 4.2d)), J.M(m_172, N.setY, ref S[973], (J.Yn(C_169, ref S[974]) + 1d)), 46d));
return default(Val);
}));
return default(Val);
}
public static Val Yard_26_walkStep(Val self) { Val G_173 = default(Val);
Val L_175 = default(Val);
G_173 = J.Get(self, N.G, ref S[976]);
Val k_174 = J.Get(G_173, N.keeper, ref S[977]);
L_175 = J.Get(J.Get(self, N.D, ref S[978]), N.lark, ref S[979]);
double e_176 = sm_20((Val)(((J.N(J.Get(self, N.t, ref S[980])) - 0.5d) / 3.2d)));
_ = J.M(J.Get(k_174, N.pos, ref S[981]), N.lerpVectors, ref S[982], J.Get(self, N.from, ref S[983]), J.Get(self, N.to, ref S[984]), e_176);
_ = J.Set(J.Get(k_174, N.pos, ref S[992]), N.y, ref S[993], M_world.groundAt_145(J.Xn(J.Get(k_174, N.pos, ref S[986]), ref S[987]), J.Zn(J.Get(k_174, N.pos, ref S[988]), ref S[989]), (J.Yn(J.Get(self, N.C, ref S[990]), ref S[991]) + 3d)));
_ = J.M(J.Get(J.Get(k_174, N.model, ref S[994]), N.position, ref S[995]), N.copy, ref S[996], J.Get(k_174, N.pos, ref S[997]));
_ = J.Set(J.Tmp(out Val t63, J.Get(J.Get(k_174, N.model, ref S[998]), N.position, ref S[999])), N.y, ref S[1002], (J.Yn(t63, ref S[1000]) + ((Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[1001])) * 6d))) * 0.05d) * ((e_176 < 1d) ? 1d : 0d))));
_ = J.Set(J.Get(J.Get(k_174, N.model, ref S[1010]), N.rotation, ref S[1011]), N.y, ref S[1012], J.M(J.Get(self, N.D, ref S[1005]), N.face, ref S[1006], J.Get(k_174, N.pos, ref S[1007]), ((e_176 < 0.98d) ? J.Get(self, N.to, ref S[1008]) : J.Get(L_175, N.pos, ref S[1009]))));
_ = J.M(J.Get(J.Get(G_173, N.camView, ref S[1013]), N.at, ref S[1014]), N.lerp, ref S[1015], J.M(J.M(v_17, N.copy, ref S[1016], J.Get(k_174, N.pos, ref S[1017])), N.setY, ref S[1018], (J.Yn(J.Get(self, N.C, ref S[1019]), ref S[1020]) + 1.1d)), 0.03d);
if ((J.N(J.Get(self, N.t, ref S[1022])) > 4.3d)) { _ = J.Set(self, N.mode, ref S[1023], "letter");
_ = J.Set(G_173, N.camView, ref S[1024], Val.Null);
_ = J.Set(J.Get(J.Get(k_174, N.model, ref S[1031]), N.rotation, ref S[1032]), N.y, ref S[1033], J.M(J.Get(self, N.D, ref S[1027]), N.face, ref S[1028], J.Get(k_174, N.pos, ref S[1029]), J.Get(L_175, N.pos, ref S[1030])));
_ = J.M(J.Get(G_173, N.story, ref S[1034]), N.scene, ref S[1035], LETTER_24, J.F0((_46) => { _ = J.Set(L_175, N.rest, ref S[1036], "Sit_Floor_Idle");
_ = J.M(L_175, N.play, ref S[1037], "Sit_Floor_Idle");
_ = J.Set(self, N.mode, ref S[1038], "sat");
_ = J.Set(self, N.t, ref S[1039], 0d);
_ = J.M(J.Get(G_173, N.ui, ref S[1040]), N.showHud, ref S[1041], false);
_ = J.Set(J.Get(G_173, N.player, ref S[1043]), N.frozen, ref S[1044], true);
_ = J.Set(G_173, N.camView, ref S[1057], J.O(L8, (Val)new Three.Vector3((J.Xn(J.Get(L_175, N.pos, ref S[1045]), ref S[1046]) + 2.2d), (J.Yn(J.Get(L_175, N.pos, ref S[1047]), ref S[1048]) + 1.3d), (J.Zn(J.Get(L_175, N.pos, ref S[1049]), ref S[1050]) + 3.4d)), (Val)new Three.Vector3(J.X(J.Get(L_175, N.pos, ref S[1051]), ref S[1052]), (J.Yn(J.Get(L_175, N.pos, ref S[1053]), ref S[1054]) + 0.6d), J.Z(J.Get(L_175, N.pos, ref S[1055]), ref S[1056])), 42d));
_ = M_audio.sfx_20((Val)("land"), default(Val));
return default(Val);
}));
}
return default(Val);
}
public static Val Yard_26_last(Val self) { Val G_177 = J.Get(self, N.G, ref S[1058]);
Val D_178 = J.Get(self, N.D, ref S[1059]);
Val C_179 = J.Get(self, N.C, ref S[1060]);
Val pl_180 = J.Get(G_177, N.player, ref S[1061]);
Val L_181 = J.Get(D_178, N.lark, ref S[1062]);
_ = J.Set(self, N.k, ref S[1063], 9d);
_ = J.Set(self, N.mode, ref S[1064], "count");
_ = J.Set(self, N.t, ref S[1065], 0d);
_ = J.Set(self, N.n, ref S[1066], 0d);
_ = J.Set(self, N.broken, ref S[1067], true);
_ = J.Set(J.Get(self, N.pole, ref S[1069]), N.visible, ref S[1070], false);
_ = J.Set(J.Get(self, N.wl, ref S[1072]), N.visible, ref S[1073], false);
_ = J.Set(J.Get(self, N.halo, ref S[1075]), N.visible, ref S[1076], false);
_ = J.Set(self, N.hits, ref S[1077], 0d);
_ = J.Set(pl_180, N.frozen, ref S[1078], true);
_ = J.M(J.Get(G_177, N.ui, ref S[1079]), N.showHud, ref S[1080], false);
_ = J.Set(J.Get(G_177, N.opening, ref S[1082]), N.day, ref S[1083], 0.2d);
_ = J.Set(self, N.gloom, ref S[1084], 0.8d);
_ = J.Set(J.Get(self, N.ball, ref S[1086]), N.visible, ref S[1087], true);
_ = J.M(J.Get(J.Get(self, N.ballM, ref S[1088]), N.color, ref S[1089]), N.setHex, ref S[1090], 1707536d);
_ = J.M(J.Get(J.Get(self, N.halo2, ref S[1091]), N.scale, ref S[1092]), N.setScalar, ref S[1093], 0.01d);
_ = J.Set(J.Get(self, N.crust, ref S[1095]), N.visible, ref S[1096], true);
_ = J.Set(L_181, N.move, ref S[1097], Val.Null);
_ = J.M(J.Get(L_181, N.pos, ref S[1098]), N.copy, ref S[1099], J.M(self, N.on, ref S[1100], J.X(C_179, ref S[1101]), (J.Zn(C_179, ref S[1102]) - 1.6d)));
_ = J.Set(L_181, N.watch, ref S[1103], false);
_ = J.Set(L_181, N.yaw, ref S[1104], 0d);
_ = J.Set(L_181, N.rest, ref S[1105], "Sit_Floor_Idle");
_ = J.M(L_181, N.play, ref S[1106], "Sit_Floor_Idle");
_ = J.M(pl_180, N.teleport, ref S[1107], J.M(self, N.on, ref S[1108], (J.Xn(C_179, ref S[1109]) + 0.2d), (J.Zn(C_179, ref S[1110]) + 1.5d)), Math.PI);
Val k_182 = J.Get(G_177, N.keeper, ref S[1111]);
Val s_183 = J.M(self, N.on, ref S[1112], (J.Xn(C_179, ref S[1113]) + 1.9d), (J.Zn(C_179, ref S[1114]) - 2.5d));
_ = J.M(J.Get(G_177, N.loss, ref S[1115]), N.seat, ref S[1116], k_182, false);
_ = J.M(J.Get(k_182, N.pos, ref S[1117]), N.copy, ref S[1118], s_183);
_ = J.M(J.Get(J.Get(k_182, N.model, ref S[1119]), N.position, ref S[1120]), N.copy, ref S[1121], s_183);
_ = J.M(J.Get(J.Get(k_182, N.model, ref S[1122]), N.rotation, ref S[1123]), N.set, ref S[1124], 0d, J.M(D_178, N.face, ref S[1125], s_183, J.Get(L_181, N.pos, ref S[1126])), 0d);
_ = J.M(D_178, N.person, ref S[1127], J.Get(D_178, N.june, ref S[1128]), J.M(self, N.on, ref S[1129], (J.Xn(C_179, ref S[1130]) - 1.8d), (J.Zn(C_179, ref S[1131]) + 0.4d)), J.Get(L_181, N.pos, ref S[1132]), "home");
_ = J.Set(D_178, N.orrin, ref S[1133], true);
_ = J.M(D_178, N.person, ref S[1134], J.Get(D_178, N.orr, ref S[1135]), J.M(self, N.on, ref S[1136], (J.Xn(C_179, ref S[1137]) - 0.7d), (J.Zn(C_179, ref S[1138]) + 3.5d)), J.Get(L_181, N.pos, ref S[1139]), "home");
_ = J.M(self, N.dress, ref S[1140]);
_ = J.Set(self, N.fly, ref S[1141], J.A());
_ = (J.T(out Val t73, J.Get(self, N.isl, ref S[1142])) ? t73 : (Val)J.Set(self, N.isl, ref S[1144], J.M(self, N.houses, ref S[1143])));
_ = J.Set(G_177, N.camView, ref S[1151], J.O(L8, (Val)new Three.Vector3((J.Xn(C_179, ref S[1145]) + 4.6d), (J.Yn(C_179, ref S[1146]) + 2d), (J.Zn(C_179, ref S[1147]) + 9.5d)), (Val)new Three.Vector3(J.X(C_179, ref S[1148]), (J.Yn(C_179, ref S[1149]) + 5d), (J.Zn(C_179, ref S[1150]) - 5d)), 56d));
return default(Val);
}
public static Val Yard_26_dress(Val self) { Val D_184 = J.Get(self, N.D, ref S[1152]);
Val C_185 = J.Get(self, N.C, ref S[1153]);
Val L_186 = J.Get(D_184, N.lark, ref S[1154]);
if (J.T(J.Get(D_184, N.dressed, ref S[1155]))) { return default(Val);
}
_ = J.Set(D_184, N.dressed, ref S[1156], true);
_ = J.Set(self, N.crowd, ref S[1157], (Val)J.O0());
Val all_187 = J.M(D_184, N.borrow, ref S[1158]);
double i_188 = 0d;
{ Arr t74 = (kept361 ??= J.It(J.A("agnes", "bram", "moss", "nell", "wren", "hesper", "tully", "dot", "marl", "cobb"))); for (int it74 = 0; it74 < t74.n; it74++) { Val id_189 = t74.a[it74];
{ Val a_190 = J.GetK(all_187, id_189);
if (!J.T(a_190)) { continue;
}
Val q_191 = Val.Null;
{ double j_192 = 0d;
for (; ((j_192 < 30d) && !J.T(q_191)); j_192++) { { double an_193 = (2.1d + (((i_188 * 0.44d) + (j_192 * 0.13d)) % 4.4d));
double r_194 = (5d + ((i_188 % 3d) * 1.1d));
double x_195 = (J.Xn(C_185, ref S[1159]) + (Lib.Sin(an_193) * r_194));
double z_196 = ((J.Zn(C_185, ref S[1160]) - 1d) + (Lib.Cos(an_193) * r_194));
if (J.T(J.M(self, N.ok, ref S[1161], x_195, z_196))) { _ = (q_191 = J.M(self, N.on, ref S[1162], x_195, z_196));
}
} } }
i_188++;
if (!J.T(q_191)) { continue;
}
_ = J.M(D_184, N.person, ref S[1163], a_190, q_191, J.Get(L_186, N.pos, ref S[1164]), "home");
_ = J.SetK(J.Get(self, N.crowd, ref S[1166]), id_189, a_190);
} } }
_ = (J.T(out Val t76, J.Get(D_184, N.spots, ref S[1167])) ? t76 : (Val)J.Set(D_184, N.spots, ref S[1169], J.M(D_184, N.spots0, ref S[1168])));
_ = (J.T(out Val t77, J.Get(D_184, N.people, ref S[1170])) ? t77 : (Val)J.Set(D_184, N.people, ref S[1172], J.M(D_184, N.many, ref S[1171])));
_ = J.Set(J.Get(D_184, N.people, ref S[1174]), N.visible, ref S[1175], true);
return default(Val);
}
public static Val Yard_26_houses(Val self) { Val l_197 = J.A();
Val C_198 = J.Get(self, N.C, ref S[1176]);
{ double i_199 = 0d;
for (; (i_199 < 34d); i_199++) { { double a_200 = ((((-Math.PI) / 2d) - 1.5d) + (((i_199 * 0.61803d) % 1d) * 3d));
double r_201 = (70d + (((i_199 * 0.377d) % 1d) * 70d));
Val m_202 = M_fx.glowSprite_24((Val)((J.T((i_199 % 4d)) ? 16760928d : 16769184d)), 0.01d, 1d);
_ = J.M(J.Get(m_202, N.position, ref S[1177]), N.set, ref S[1178], (J.Xn(C_198, ref S[1179]) + (Lib.Cos(a_200) * r_201)), ((J.Yn(C_198, ref S[1180]) - 6d) + (((i_199 * 0.7549d) % 1d) * 24d)), (J.Zn(C_198, ref S[1181]) + (Lib.Sin(a_200) * r_201)));
_ = J.Set(J.Get(m_202, N.userData, ref S[1183]), N.global, ref S[1184], true);
_ = J.Set(J.Get(m_202, N.userData, ref S[1188]), N.a, ref S[1189], J.M(J.Get(m_202, N.position, ref S[1186]), N.clone, ref S[1187]));
_ = J.M(J.Get(J.Get(self, N.G, ref S[1190]), N.scene, ref S[1191]), N.add, ref S[1192], m_202);
_ = J.M(l_197, N.push, ref S[1193], m_202);
} } }
return l_197;
}
public static Val Yard_26_ember(Val self, Val pos_203, Val p50_1) { Val s_204 = J.Def(p50_1) ? p50_1 : (Val)(1d);
Val w1_205 = J.Get(J.Get(J.Get(self, N.G, ref S[1194]), N.wisps, ref S[1195]), N.ember, ref S[1196]);
_ = J.Set(J.Get(w1_205, N.obj, ref S[1198]), N.visible, ref S[1199], true);
_ = J.M(J.Get(J.Get(w1_205, N.obj, ref S[1200]), N.position, ref S[1201]), N.copy, ref S[1202], pos_203);
_ = J.M(J.Get(J.Get(w1_205, N.obj, ref S[1203]), N.scale, ref S[1204]), N.setScalar, ref S[1205], s_204);
return default(Val);
}
public static Val Yard_26_hand(Val self) { Val p_206 = J.Get(J.Get(J.Get(self, N.G, ref S[1206]), N.player, ref S[1207]), N.pos, ref S[1208]);
return (Val)new Three.Vector3((J.Xn(p_206, ref S[1209]) - 0.25d), ((J.Yn(p_206, ref S[1210]) + 1.05d) + (Lib.Sin((J.N(J.Get(J.Get(self, N.G, ref S[1211]), N.time, ref S[1212])) * 1.5d)) * 0.03d)), (J.Zn(p_206, ref S[1213]) - 0.62d));
}
public static Val Yard_26_lap(Val self) { Val p_207 = J.Get(J.Get(J.Get(self, N.D, ref S[1214]), N.lark, ref S[1215]), N.pos, ref S[1216]);
return (Val)new Three.Vector3(J.X(p_207, ref S[1217]), ((J.Yn(p_207, ref S[1218]) + 0.78d) + (Lib.Sin((J.N(J.Get(J.Get(self, N.G, ref S[1219]), N.time, ref S[1220])) * 1.5d)) * 0.02d)), (J.Zn(p_207, ref S[1221]) + 0.5d));
}
public static Val Yard_26_close(Val self) { Val a_208 = J.M(self, N.hand, ref S[1222]);
Val b_209 = J.M(self, N.lap, ref S[1223]);
Val m_210 = J.M(a_208, N.lerp, ref S[1224], b_209, 0.5d);
return J.O(L8, (Val)new Three.Vector3((J.Xn(m_210, ref S[1225]) + 3.3d), (J.Yn(m_210, ref S[1226]) + 0.75d), (J.Zn(m_210, ref S[1227]) + 0.9d)), J.M(J.M(m_210, N.clone, ref S[1228]), N.setY, ref S[1229], (J.Yn(m_210, ref S[1230]) - 0.02d)), 38d);
}
public static Val Yard_26_tell1(Val self, Val list_211, Val then_212) { Val G_213 = default(Val);
G_213 = J.Get(self, N.G, ref S[1231]);
Val step_214(double i_215) { if ((i_215 >= J.Len(list_211))) { _ = J.C(then_212);
return default(Val);
}
_ = J.M(J.Get(G_213, N.ui, ref S[1232]), N.say, ref S[1233], J.At(J.At(list_211, i_215), 0d), J.At(J.At(list_211, i_215), 1d), J.F0((_56) => step_214((i_215 + 1d))));
return default(Val);
}
_ = step_214(0d);
return default(Val);
}
public static Val Yard_26_lastStep(Val self, Val dt_216) { Val G_217 = default(Val);
Val t_221 = default(Val);
G_217 = J.Get(self, N.G, ref S[1234]);
Val D_218 = J.Get(self, N.D, ref S[1235]);
Val C_219 = J.Get(self, N.C, ref S[1236]);
Val L_220 = J.Get(D_218, N.lark, ref S[1237]);
t_221 = J.Get(self, N.t, ref S[1238]);
Val pl_222 = J.Get(G_217, N.player, ref S[1239]);
Val B_223 = J.Get(J.Get(self, N.ball, ref S[1240]), N.position, ref S[1241]);
if ((!J.Eq(J.Get(self, N.mode, ref S[1242]), (Val)("count")) && !J.Eq(J.Get(self, N.mode, ref S[1243]), (Val)("talk9")))) { _ = J.M(J.Get(G_217, N.story, ref S[1244]), N.wisps, ref S[1245], false);
}
if (J.Eq(J.Get(self, N.mode, ref S[1246]), (Val)("count"))) { _ = J.M(J.Get(G_217, N.story, ref S[1247]), N.wisps, ref S[1248], false);
if (((J.N(J.Get(self, N.n, ref S[1250])) < 14d) && (J.N(t_221) > (1d + (J.N(J.Get(self, N.n, ref S[1252])) * 0.42d))))) { Val m_224 = M_road.chunk_26(0.5d, J.Add(J.Get(self, N.n, ref S[1253]), (Val)(2d)));
_ = J.Set(J.Get(m_224, N.userData, ref S[1255]), N.level, ref S[1256], "home");
_ = J.Set(J.Get(m_224, N.userData, ref S[1258]), N.crisp, ref S[1259], true);
_ = J.M(J.Get(G_217, N.scene, ref S[1260]), N.add, ref S[1261], m_224);
_ = M_levels.placeNew_13(m_224);
_ = J.M(J.Get(self, N.fly, ref S[1262]), N.push, ref S[1263], J.O(L16, m_224, 0d, J.Get(self, N.n, ref S[1264])));
_ = (J.N(J.Set(self, N.n, ref S[1266], J.N(J.Get(self, N.n, ref S[1265])) + 1d)) - 1d);
}
{ double i_225 = (J.Len(J.Get(self, N.fly, ref S[1267])) - 1d);
for (; (i_225 >= 0d); i_225--) { { Val f_226 = J.At(J.Get(self, N.fly, ref S[1268]), i_225);
_ = J.Set(f_226, N.t, ref S[1270], J.Add(J.Get(f_226, N.t, ref S[1269]), (Val)((J.N(dt_216) * 0.75d))));
double k_227 = sm_20(J.Get(f_226, N.t, ref S[1271]));
_ = J.M(J.M(J.Get(J.Get(f_226, N.m, ref S[1272]), N.position, ref S[1273]), N.set, ref S[1274], J.X(J.Get(pl_222, N.pos, ref S[1275]), ref S[1276]), (J.Yn(J.Get(pl_222, N.pos, ref S[1277]), ref S[1278]) + 1.4d), J.Z(J.Get(pl_222, N.pos, ref S[1279]), ref S[1280])), N.lerp, ref S[1281], J.M(v_17, N.set, ref S[1282], (J.Xn(B_223, ref S[1283]) + (Lib.Sin((J.N(J.Get(f_226, N.i, ref S[1284])) * 2.4d)) * 2.4d)), (J.Yn(B_223, ref S[1285]) + (Lib.Cos((J.N(J.Get(f_226, N.i, ref S[1286])) * 1.7d)) * 2d)), (J.Zn(B_223, ref S[1287]) + 2.6d)), k_227);
_ = J.Set(J.Tmp(out Val t84, J.Get(J.Get(f_226, N.m, ref S[1288]), N.position, ref S[1289])), N.y, ref S[1291], (J.Yn(t84, ref S[1290]) + (Lib.Sin((k_227 * 3.14d)) * 2d)));
_ = J.Set(J.Tmp(out Val t85, J.Get(J.Get(f_226, N.m, ref S[1292]), N.rotation, ref S[1293])), N.y, ref S[1295], (J.Yn(t85, ref S[1294]) + (J.N(dt_216) * 3d)));
if ((J.N(J.Get(f_226, N.t, ref S[1297])) >= 1d)) { _ = J.M(J.Get(G_217, N.scene, ref S[1298]), N.remove, ref S[1299], J.Get(f_226, N.m, ref S[1300]));
_ = J.M(J.Get(self, N.fly, ref S[1301]), N.splice, ref S[1302], i_225, 1d);
_ = M_audio.bell_26(J.Add((Val)((-3d)), J.Get(f_226, N.i, ref S[1303])), 0.5d);
_ = J.M(J.Get(J.Get(self, N.ballM, ref S[1304]), N.color, ref S[1305]), N.lerp, ref S[1306], (Val)new Three.Color(9062936d), 0.12d);
_ = M_fx.burst_22(J.Get(J.Get(f_226, N.m, ref S[1307]), N.position, ref S[1308]), J.O(L11, 16d, 16767370d, 4d, 0.7d, 0.5d));
}
} } }
if ((J.Eq(J.Get(self, N.n, ref S[1309]), (Val)(14d)) && (J.N(t_221) > 5.6d))) { _ = J.M(self, N.once, ref S[1310], "c", J.F0((_58) => J.M(J.Get(G_217, N.ui, ref S[1311]), N.call, ref S[1312], "Orrin", "Twelve, thirteen, fourteen.", 3d)));
}
if (((J.Eq(J.Get(self, N.n, ref S[1313]), (Val)(14d)) && !J.T(J.Len(J.Get(self, N.fly, ref S[1314])))) && (J.N(t_221) > 9d))) { _ = J.M(self, N.once, ref S[1315], "d", J.F0((_59) => { _ = M_audio.sfx_20((Val)("slip"), default(Val));
return default(Val);
}));
}
if ((J.N(t_221) > 9d)) { _ = J.M(J.Get(J.Get(self, N.ballM, ref S[1316]), N.color, ref S[1317]), N.lerp, ref S[1318], (Val)new Three.Color(1707536d), (J.N(dt_216) * 1.5d));
}
if ((J.N(t_221) > 12d)) { _ = J.Set(self, N.mode, ref S[1319], "talk9");
_ = J.Set(G_217, N.camView, ref S[1320], Val.Null);
_ = J.M(J.Get(G_217, N.story, ref S[1321]), N.scene, ref S[1322], FIFTEEN_25, J.F0((_60) => J.M(self, N.goodbye, ref S[1323])));
}
} else if ((((J.Eq(J.Get(self, N.mode, ref S[1324]), (Val)("bye")) || J.Eq(J.Get(self, N.mode, ref S[1325]), (Val)("minute"))) || J.Eq(J.Get(self, N.mode, ref S[1326]), (Val)("ask"))) || J.Eq(J.Get(self, N.mode, ref S[1327]), (Val)("wait9")))) { _ = J.M(self, N.ember, ref S[1328], J.M(self, N.hand, ref S[1329]), 0.62d);
_ = J.Set(G_217, N.camView, ref S[1331], J.Get(self, N.cv, ref S[1330]));
if ((J.Eq(J.Get(self, N.mode, ref S[1332]), (Val)("minute")) && (J.N(t_221) > 5d))) { _ = J.Set(self, N.mode, ref S[1333], "ask");
_ = J.M(J.Get(G_217, N.ui, ref S[1334]), N.say, ref S[1335], "Ember", J.A("You go and sit where we said. I'll come up the other side."), J.F0((_61) => { _ = J.Set(self, N.mode, ref S[1336], "wait9");
_ = J.Set(self, N.t, ref S[1337], 0d);
return default(Val);
}));
}
if (J.Eq(J.Get(self, N.mode, ref S[1338]), (Val)("wait9"))) { _ = J.M(J.Get(G_217, N.ui, ref S[1339]), N.prompt, ref S[1340], ((J.N(t_221) > 1.2d) ? (Val)("<span class=\"btn a\">A</span> Open your hand") : Val.Null));
if (((J.N(t_221) > 1.2d) && J.T(J.Get(self, N.press, ref S[1341])))) { _ = J.M(J.Get(G_217, N.ui, ref S[1342]), N.prompt, ref S[1343], Val.Null);
_ = J.Set(self, N.mode, ref S[1344], "hop");
_ = J.Set(self, N.t, ref S[1345], 0d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(0.2d, 0.4d, 200d);
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1346]), (Val)("hop"))) { double k_228 = clamp_19((Val)((J.N(t_221) / 0.95d)), 0d, 1d);
_ = J.Set(J.Tmp(out Val t86, J.M(J.M(v_17, N.copy, ref S[1347], J.M(self, N.hand, ref S[1348])), N.lerp, ref S[1349], J.M(self, N.lap, ref S[1350]), k_228)), N.y, ref S[1352], (J.Yn(t86, ref S[1351]) + (Lib.Sin((k_228 * 3.14d)) * 0.55d)));
_ = J.M(self, N.ember, ref S[1353], v_17, 0.62d);
if ((k_228 == 1d)) { _ = J.Set(self, N.mode, ref S[1354], "hers");
_ = M_audio.bell_26((Val)(9d), 0.5d);
_ = J.M(self, N.tell1, ref S[1355], J.A(J.A("Ember", J.A("Hello. Your hands are cold.")), J.A("Lark", J.A("You're letting me?")), J.A("Ember", J.A("You asked."))), J.F0((_62) => { _ = J.Set(self, N.mode, ref S[1356], "hold");
_ = J.Set(self, N.t, ref S[1357], 0d);
return default(Val);
}));
}
} else if (((J.Eq(J.Get(self, N.mode, ref S[1358]), (Val)("hers")) || J.Eq(J.Get(self, N.mode, ref S[1359]), (Val)("hold"))) || J.Eq(J.Get(self, N.mode, ref S[1360]), (Val)("won")))) { Val q_229 = J.M(self, N.lap, ref S[1361]);
if (!J.Eq(J.Get(self, N.mode, ref S[1362]), (Val)("hers"))) { _ = J.Set(q_229, N.z, ref S[1364], (J.Zn(q_229, ref S[1363]) - 0.16d));
_ = J.Set(q_229, N.y, ref S[1366], (J.Yn(q_229, ref S[1365]) + 0.1d));
}
_ = J.M(self, N.ember, ref S[1367], q_229, 0.62d);
if (J.Eq(J.Get(self, N.mode, ref S[1368]), (Val)("hold"))) { _ = J.M(J.Get(J.Get(self, N.cv, ref S[1369]), N.at, ref S[1370]), N.lerp, ref S[1371], J.M(J.M(v_17, N.copy, ref S[1372], J.Get(L_220, N.pos, ref S[1373])), N.setY, ref S[1374], (J.Yn(J.Get(L_220, N.pos, ref S[1375]), ref S[1376]) + 0.95d)), (J.N(dt_216) * 0.6d));
_ = J.M(J.Get(J.Get(self, N.cv, ref S[1377]), N.pos, ref S[1378]), N.lerp, ref S[1379], J.M(v_17, N.set, ref S[1380], (J.Xn(J.Get(L_220, N.pos, ref S[1381]), ref S[1382]) + 1.5d), (J.Yn(J.Get(L_220, N.pos, ref S[1383]), ref S[1384]) + 1.25d), (J.Zn(J.Get(L_220, N.pos, ref S[1385]), ref S[1386]) + 2.6d)), (J.N(dt_216) * 0.5d));
if ((J.N(t_221) > 6d)) { _ = J.Set(self, N.mode, ref S[1387], "won");
_ = J.M(self, N.tell1, ref S[1388], J.A(J.A("Lark", J.A("It won't come back, you know. They don't.")), J.A("Ember", J.A("I've had such a good time."))), J.F0((_63) => { _ = J.Set(self, N.mode, ref S[1389], "open");
_ = J.Set(self, N.t, ref S[1390], 0d);
return default(Val);
}));
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1391]), (Val)("open"))) { _ = J.M(self, N.ember, ref S[1392], J.M(J.M(v_17, N.copy, ref S[1393], J.M(self, N.lap, ref S[1394])), N.setY, ref S[1395], (J.Yn(J.M(self, N.lap, ref S[1396]), ref S[1397]) + (sm_20((Val)((J.N(t_221) / 1.4d))) * 0.5d))), 0.62d);
if ((J.N(t_221) > 1.5d)) { _ = J.Set(J.Get(J.Get(J.Get(G_217, N.wisps, ref S[1401]), N.ember, ref S[1402]), N.obj, ref S[1403]), N.visible, ref S[1404], false);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(J.Get(G_217, N.ui, ref S[1405]), N.flash, ref S[1406], 1d, "#ffe8b0");
_ = J.M(G_217, N.shake, ref S[1407], 0.7d);
_ = M_input.rumble_8(1d, 1d, 700d);
Val q_230 = J.M(self, N.lap, ref S[1408]);
{ double i_231 = 0d;
for (; (i_231 < 4d); i_231++) { { _ = M_fx.burst_22(q_230, J.O(L9, 90d, J.At(J.A(16752704d, 16769184d, 16742954d, 16762976d), i_231), (16d + (i_231 * 6d)), 1.4d, 0.9d, 5d));
} } }
_ = J.Set(self, N.mode, ref S[1409], "dark");
_ = J.Set(self, N.t, ref S[1410], 0d);
_ = J.Set(J.Get(self, N.crust, ref S[1412]), N.visible, ref S[1413], false);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1414]), (Val)("dark"))) { if ((J.N(t_221) > 0.35d)) { _ = J.Set(self, N.gloom, ref S[1415], 1d);
_ = J.Set(J.Get(G_217, N.opening, ref S[1417]), N.day, ref S[1418], 0d);
_ = M_audio.setQuiet_28(true);
_ = J.M(J.Get(J.Get(J.Get(G_217, N.house, ref S[1419]), N.wm, ref S[1420]), N.color, ref S[1421]), N.set, ref S[1422], 1183768d);
_ = J.Set(J.Get(J.Get(G_217, N.house, ref S[1425]), N.win, ref S[1426]), N.visible, ref S[1427], false);
_ = J.Set(J.Get(self, N.ball, ref S[1429]), N.visible, ref S[1430], false);
_ = J.Set(J.Get(D_218, N.people, ref S[1432]), N.visible, ref S[1433], (J.N(t_221) < 0.5d));
}
_ = J.Set(G_217, N.camView, ref S[1435], J.Get(self, N.cv, ref S[1434]));
if ((J.N(t_221) > 4.6d)) { _ = J.Set(self, N.mode, ref S[1436], "lights");
_ = J.Set(self, N.t, ref S[1437], 0d);
_ = J.Set(self, N.eye, ref S[1441], (Val)new Three.Vector3((J.Xn(C_219, ref S[1438]) + 1.2d), (J.Yn(C_219, ref S[1439]) + 3.1d), (J.Zn(C_219, ref S[1440]) + 7.6d)));
_ = J.Set(G_217, N.camView, ref S[1447], J.Set(self, N.cv, ref S[1446], J.O(L8, J.Get(self, N.eye, ref S[1442]), (Val)new Three.Vector3(J.X(C_219, ref S[1443]), (J.Yn(C_219, ref S[1444]) + 3.2d), (J.Zn(C_219, ref S[1445]) - 12d)), 58d)));
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1448]), (Val)("lights"))) { double home_232 = default(double);
Val q_233 = default(Val);
home_232 = 0d;
q_233 = J.M(self, N.lap, ref S[1449]);
_ = J.M(J.Get(self, N.isl, ref S[1450]), N.forEach, ref S[1451], J.F2((_64, m_234, i_235) => { double at_236 = ((J.N(i_235) < 4d) ? (0.5d + (J.N(i_235) * 1.15d)) : (5d + ((J.N(i_235) - 4d) * 0.12d)));
double k_237 = (J.N(t_221) - at_236);
if ((k_237 < 0d)) { return default(Val);
}
if (!J.T(J.Get(J.Get(m_234, N.userData, ref S[1452]), N.lit, ref S[1453]))) { _ = J.Set(J.Get(m_234, N.userData, ref S[1455]), N.lit, ref S[1456], 1d);
_ = M_audio.bell_26(((J.N(i_235) < 4d) ? J.GetK(J.A(0d, 4d, 7d, 12d), i_235) : (Val)(((J.N(i_235) * 3d) % 15d))), ((J.N(i_235) < 4d) ? 0.6d : 0.3d));
}
if (J.Eq(i_235, (Val)(0d))) { _ = J.M(J.Get(J.Get(J.Get(G_217, N.house, ref S[1457]), N.wm, ref S[1458]), N.color, ref S[1459]), N.set, ref S[1460], 9071156d);
_ = J.Set(J.Get(J.Get(G_217, N.house, ref S[1463]), N.win, ref S[1464]), N.visible, ref S[1465], true);
}
double go_238 = clamp_19((Val)((((J.N(t_221) - 9.4d) - (J.N(i_235) * 0.09d)) / 2.6d)), 0d, 1d);
double e_239 = (go_238 * go_238);
_ = J.Set(J.Tmp(out Val t95, J.M(J.Get(m_234, N.position, ref S[1466]), N.lerpVectors, ref S[1467], J.Get(J.Get(m_234, N.userData, ref S[1468]), N.a, ref S[1469]), q_233, e_239)), N.y, ref S[1471], (J.Yn(t95, ref S[1470]) + (Lib.Sin((e_239 * 3.14d)) * 9d)));
_ = J.M(J.Get(m_234, N.scale, ref S[1472]), N.setScalar, ref S[1473], ((Lib.Min(1d, (k_237 * 3d)) * (7d - (e_239 * 5.8d))) * (0.9d + (0.1d * Lib.Sin(J.N(J.Add((Val)((J.N(t_221) * 7d)), i_235)))))));
if ((((go_238 > 0d) && (go_238 < 1d)) && (Lib.Random() < (J.N(dt_216) * 30d)))) { _ = M_fx.spawn_19(J.Get(m_234, N.position, ref S[1474]), J.O(L14, 0d, 0d, 0d), J.O(L15, 16765056d, 0.8d, 0.7d));
}
if ((go_238 == 1d)) { home_232++;
if ((J.N(i_235) > 7d)) { _ = J.Set(m_234, N.visible, ref S[1475], false);
}
}
return default(Val);
}));
if ((J.N(t_221) > 9.2d)) { _ = J.M(J.Get(J.Get(self, N.cv, ref S[1476]), N.pos, ref S[1477]), N.lerp, ref S[1478], J.M(v_17, N.set, ref S[1479], (J.Xn(C_219, ref S[1480]) + 1.5d), (J.Yn(C_219, ref S[1481]) + 1.5d), (J.Zn(C_219, ref S[1482]) + 2.2d)), (J.N(dt_216) * 0.5d));
_ = J.M(J.Get(J.Get(self, N.cv, ref S[1483]), N.at, ref S[1484]), N.lerp, ref S[1485], J.M(J.M(v_17, N.copy, ref S[1486], J.Get(L_220, N.pos, ref S[1487])), N.setY, ref S[1488], (J.Yn(J.Get(L_220, N.pos, ref S[1489]), ref S[1490]) + 1d)), (J.N(dt_216) * 0.7d));
}
_ = J.Set(self, N.gloom, ref S[1491], (1d - ((home_232 / 34d) * 0.35d)));
if ((home_232 > 4d)) { _ = J.M(self, N.once, ref S[1492], "oh", J.F0((_65) => { _ = M_audio.setQuiet_28(false);
_ = J.M(J.Get(G_217, N.ui, ref S[1493]), N.call, ref S[1494], "Lark", "Oh.", 2d);
return default(Val);
}));
}
if ((home_232 > 24d)) { _ = J.M(self, N.once, ref S[1495], "oh2", J.F0((_66) => J.M(J.Get(G_217, N.ui, ref S[1496]), N.call, ref S[1497], "Lark", "Oh, it DOES.", 2.4d)));
}
if ((J.N(t_221) > 17.6d)) { _ = J.M(self, N.once, ref S[1498], "oh3", J.F0((_67) => J.M(J.Get(G_217, N.ui, ref S[1499]), N.call, ref S[1500], "Lark", "That's why they stayed lit.", 3.4d)));
}
if ((J.N(t_221) > 21d)) { _ = J.Set(self, N.mode, ref S[1501], "sun");
_ = J.Set(self, N.t, ref S[1502], 0d);
_ = J.Set(J.Get(self, N.ball, ref S[1504]), N.visible, ref S[1505], true);
_ = J.Set(J.Get(self, N.crust, ref S[1507]), N.visible, ref S[1508], false);
_ = J.M(J.Get(self, N.isl, ref S[1509]), N.forEach, ref S[1510], J.F1((_68, m_240) => { _ = J.Set(m_240, N.visible, ref S[1511], false);
return default(Val);
}));
_ = M_audio.sfx_20((Val)("morning"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.Set(G_217, N.camView, ref S[1519], J.Set(self, N.cv, ref S[1518], J.O(L8, (Val)new Three.Vector3((J.Xn(C_219, ref S[1512]) + 3.6d), (J.Yn(C_219, ref S[1513]) + 1.5d), (J.Zn(C_219, ref S[1514]) + 8d)), (Val)new Three.Vector3(J.X(C_219, ref S[1515]), (J.Yn(C_219, ref S[1516]) + 4d), (J.Zn(C_219, ref S[1517]) - 7d)), 58d)));
{ Arr t98 = J.Walk(J.Get(self, N.crowd, ref S[1520])); for (int it98 = 0; it98 < t98.n; it98++) { string id_241 = J.S(t98.a[it98]);
{ _ = J.M(J.GetK(J.Get(self, N.crowd, ref S[1521]), id_241), N.play, ref S[1522], "Cheer", true);
} } }
_ = J.M(J.Get(D_218, N.june, ref S[1523]), N.play, ref S[1524], "Cheer", true);
_ = J.M(J.Get(D_218, N.orr, ref S[1525]), N.play, ref S[1526], "Cheer", true);
_ = J.Set(J.Get(D_218, N.people, ref S[1528]), N.visible, ref S[1529], true);
_ = M_input.rumble_8(0.4d, 0.8d, 2500d);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1530]), (Val)("sun"))) { double k_242 = sm_20((Val)((J.N(t_221) / 5d)));
_ = J.Set(J.Get(G_217, N.opening, ref S[1532]), N.day, ref S[1533], k_242);
_ = J.Set(self, N.gloom, ref S[1534], (0.65d * (1d - k_242)));
_ = J.Set(B_223, N.y, ref S[1536], ((J.Yn(C_219, ref S[1535]) - 3d) + (k_242 * 15d)));
_ = J.Set(B_223, N.z, ref S[1538], ((J.Zn(C_219, ref S[1537]) - 9d) - (k_242 * 26d)));
_ = J.M(J.Get(J.Get(self, N.ballM, ref S[1539]), N.color, ref S[1540]), N.setRGB, ref S[1541], 1d, (0.5d + (k_242 * 0.16d)), (0.14d + (k_242 * 0.1d)));
_ = J.M(J.Get(J.Get(self, N.halo2, ref S[1542]), N.scale, ref S[1543]), N.setScalar, ref S[1544], (12d + (k_242 * 34d)));
if ((Lib.Random() < (J.N(dt_216) * 40d))) { _ = M_fx.spawn_19(J.M(v_17, N.set, ref S[1545], (J.Xn(C_219, ref S[1546]) + ((Lib.Random() - 0.5d) * 16d)), (J.Yn(C_219, ref S[1547]) + (Lib.Random() * 6d)), ((J.Zn(C_219, ref S[1548]) - 4d) + ((Lib.Random() - 0.5d) * 10d))), J.O(L14, 0d, 1d, 1d), J.O(L15, 16769184d, 1.6d, 0.4d));
}
if ((J.N(t_221) > 8.5d)) { _ = J.Set(self, N.B0, ref S[1550], J.M(B_223, N.clone, ref S[1549]));
_ = J.M(D_218, N.begin, ref S[1551], 10d);
}
}







return default(Val);
}
public static Val Yard_26_clearView(Val self) { Val q_243 = (J.NN(out Val t101, J.Get(J.Get(self, N.G, ref S[1552]), N.camView, ref S[1553])) ? J.Get(t101, N.pos, ref S[1554]) : default(Val));
Val D_244 = J.Get(self, N.D, ref S[1555]);
if ((J.T(J.Get(self, N.crowd, ref S[1556])) && J.T(J.Get(D_244, N.dressed, ref S[1557])))) { { Arr t102 = J.Walk(J.Get(self, N.crowd, ref S[1558])); for (int it102 = 0; it102 < t102.n; it102++) { string id_245 = J.S(t102.a[it102]);
{ Val a_246 = J.GetK(J.Get(self, N.crowd, ref S[1559]), id_245);
_ = J.Set(J.Get(a_246, N.model, ref S[1573]), N.visible, ref S[1574], (!J.T(q_243) || (Lib.Hypot((J.Xn(J.Get(a_246, N.pos, ref S[1567]), ref S[1568]) - J.Xn(q_243, ref S[1569])), (J.Zn(J.Get(a_246, N.pos, ref S[1570]), ref S[1571]) - J.Zn(q_243, ref S[1572]))) > 2.1d)));
if (J.T(J.Get(a_246, N.flame, ref S[1575]))) { _ = J.Set(J.Get(J.Get(a_246, N.flame, ref S[1580]), N.g, ref S[1581]), N.visible, ref S[1582], J.Get(J.Get(a_246, N.model, ref S[1578]), N.visible, ref S[1579]));
}
} } }
}
return default(Val);
}
public static Val Yard_26_goodbye(Val self) { Val G_247 = J.Get(self, N.G, ref S[1583]);
_ = J.Set(self, N.mode, ref S[1584], "bye");
_ = J.Set(self, N.t, ref S[1585], 0d);
_ = J.M(J.Get(G_247, N.ui, ref S[1586]), N.showHud, ref S[1587], false);
_ = M_audio.setQuiet_28(true);
_ = J.Set(self, N.cv, ref S[1589], J.M(self, N.close, ref S[1588]));
_ = J.Set(J.Get(G_247, N.player, ref S[1591]), N.yaw, ref S[1592], Math.PI);
_ = J.M(self, N.tell1, ref S[1593], J.A(J.A("Ember", J.A("I thought it might be me. I didn't say anything. We were having such a good time.", "Can I stay here for a minute?"))), J.F0((_71) => { _ = J.Set(self, N.mode, ref S[1594], "minute");
_ = J.Set(self, N.t, ref S[1595], 0d);
return default(Val);
}));
return default(Val);
}
public static Val Yard_26_update(Val self, Val dt_248) { Val G_249 = default(Val);
_ = J.Set(self, N.t, ref S[1597], J.Add(J.Get(self, N.t, ref S[1596]), dt_248));
G_249 = J.Get(self, N.G, ref S[1598]);
Val D_250 = J.Get(self, N.D, ref S[1599]);
Val L_251 = J.Get(D_250, N.lark, ref S[1600]);
if (J.Eq(J.Get(self, N.mode, ref S[1601]), (Val)("wait"))) { return default(Val);
}
if (J.T(J.Get(J.Get(L_251, N.model, ref S[1602]), N.visible, ref S[1603]))) { _ = J.M(L_251, N.update, ref S[1604], dt_248, G_249);
}
if (J.T(J.Get(J.Get(J.Get(D_250, N.june, ref S[1605]), N.model, ref S[1606]), N.visible, ref S[1607]))) { _ = J.M(J.Get(D_250, N.june, ref S[1608]), N.update, ref S[1609], dt_248, G_249);
}
_ = J.M(self, N.carry, ref S[1610]);
_ = J.M(self, N.clearView, ref S[1611]);
if (J.T(J.Get(L_251, N.staff, ref S[1612]))) { _ = J.Set(J.Get(L_251, N.staff, ref S[1614]), N.visible, ref S[1615], false);
}
_ = J.Set(self, N.press, ref S[1625], (J.T(out Val t108, (J.T(out Val t109, (J.NN(out Val t110, J.Get(G_249, N.input, ref S[1616])) ? J.Get(J.Get(t110, N.pressed, ref S[1617]), N.jump, ref S[1618]) : default(Val))) ? t109 : (J.NN(out Val t111, J.Get(G_249, N.input, ref S[1619])) ? J.Get(J.Get(t111, N.pressed, ref S[1620]), N.confirm, ref S[1621]) : default(Val)))) ? t108 : (J.NN(out Val t112, J.Get(G_249, N.input, ref S[1622])) ? J.Get(J.Get(t112, N.pressed, ref S[1623]), N.interact, ref S[1624]) : default(Val))));
if (J.Eq(J.Get(self, N.k, ref S[1626]), (Val)(9d))) { { Arr t113 = J.Walk((J.T(out Val t114, J.Get(self, N.crowd, ref S[1627])) ? t114 : (Val)J.O0())); for (int it113 = 0; it113 < t113.n; it113++) { string id_252 = J.S(t113.a[it113]);
{ _ = J.M(J.GetK(J.Get(self, N.crowd, ref S[1628]), id_252), N.update, ref S[1629], dt_248, G_249);
} } }
_ = J.M(self, N.lastStep, ref S[1630], dt_248);
return default(Val);
}
_ = J.Set(J.Get(G_249, N.opening, ref S[1632]), N.day, ref S[1633], 0.22d);
if (J.Eq(J.Get(self, N.mode, ref S[1634]), (Val)("duel"))) { _ = J.M(J.Get(G_249, N.story, ref S[1635]), N.wisps, ref S[1636], false);
_ = J.M(self, N.fight, ref S[1637], dt_248);
} else if (J.Eq(J.Get(self, N.mode, ref S[1638]), (Val)("snap"))) { if ((J.N(J.Get(self, N.t, ref S[1640])) > 2.2d)) { _ = J.M(self, N.talk, ref S[1641]);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1642]), (Val)("walk"))) { _ = J.M(self, N.walkStep, ref S[1643]);
} else if (J.Eq(J.Get(self, N.mode, ref S[1644]), (Val)("sat"))) { if ((J.N(J.Get(self, N.t, ref S[1646])) > 3d)) { _ = J.M(self, N.once, ref S[1647], "f", J.F0((_73) => J.M(J.Get(G_249, N.ui, ref S[1648]), N.fadeTo, ref S[1649], 1d, 1d)));
}
if ((J.N(J.Get(self, N.t, ref S[1651])) > 4.3d)) { _ = J.M(J.Get(G_249, N.ui, ref S[1652]), N.fadeTo, ref S[1653], 0d, 1.2d);
_ = J.M(D_250, N.to, ref S[1654], 9d);
_ = J.Set(self, N.said, ref S[1655], (Val)J.O0());
_ = J.M(self, N.last, ref S[1656]);
}
}



return default(Val);
}
public static double clamp_19(Val x_27, double a_28, double b_29) => Lib.Max(a_28, Lib.Min(b_29, J.N(x_27)));
public static double sm_20(Val k_30) { double x_31 = clamp_19(k_30, 0d, 1d);
return ((x_31 * x_31) * (3d - (2d * x_31)));
}
}
}
