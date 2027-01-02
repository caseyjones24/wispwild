// Written by unity/tools/translate from src/allhands.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_allhands {
static readonly Site[] S = new Site[1759];
static readonly Lit L0 = new Lit(N.who, N.l, N.goal);
static readonly Lit L1 = new Lit(N.vertexColors);
static readonly Lit L2 = new Lit(N.clay, N.houses);
static readonly Lit L3 = new Lit(N.vertexColors, N.side);
static readonly Lit L4 = new Lit(N.bells, N.great, N.hit);
static readonly Lit L5 = new Lit(N.great, N.pos, N.ring);
static readonly Lit L6 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.blending, N.side);
static readonly Lit L7 = new Lit(N.color, N.emissive);
static readonly Lit L8 = new Lit(N.color);
static readonly Lit L9 = new Lit(N.m, N.t, N.a, N.b);
static readonly Lit L10 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L11 = new Lit(N.t, N.at, N.lv);
static readonly Lit L12 = new Lit(N.life, N.top, N.x, N.z);
static readonly Lit L13 = new Lit(N.m, N.a, N.t);
static readonly Lit L14 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L15 = new Lit(N.s0, N.s, N.x, N.ridge, N.m, N.v);
static readonly Lit L16 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L17 = new Lit(N.x, N.y, N.z);
static readonly Lit L18 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L19 = new Lit(N.gale, N.ember, N.tide, N.terra);
static readonly Lit L20 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L21 = new Lit(N.m, N.x, N.z, N.y, N.t);
static readonly Lit L22 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.flat);
static readonly Lit L23 = new Lit(N.color, N.life, N.size);
public static Val v_22;
public static Val w_23;
public static Val LOOSE_25;
public static Val TUNES_26;
public static double RUN_27;
public static Val PRY_28;
public static Val INTRO_29;
public static Val DONE_30;
public static readonly Cls AllHands_31 = new Cls("AllHands");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_22 = default(Val); w_23 = default(Val); LOOSE_25 = default(Val); TUNES_26 = default(Val); RUN_27 = default(double); PRY_28 = default(Val); INTRO_29 = default(Val); DONE_30 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_road.Init();
M_peal.Init();
M_hare.Init();
M_house.Init();
M_levels.Init();
M_beasts.Init();
M_land.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_22 = (Val)new Three.Vector3();
w_23 = (Val)new Three.Vector3();
LOOSE_25 = J.A(3d, 3d, 3d, 3d, 2d);
TUNES_26 = J.A("main", "mist", "gale", "home", "reed", "down", "fair", "wick");
RUN_27 = 760d;
PRY_28 = J.A(J.A("gale", 1d, 10479871d), J.A("ember", 0d, 16751162d), J.A("tide", 3d, 4892927d), J.A("terra", 2d, 9429104d));
INTRO_29 = J.A(J.O(L0, "Marl", J.A("Thistle! Go and get them! Hang on to her ears, she likes it!"), "Ride the hare up her arm! &nbsp; <span class=\"btn\">LS</span> steer &nbsp; <span class=\"btn a\">A</span> leap"), J.O(L0, "Moss", J.A("Morning! I mean, not yet! Stay close to the house, and let her swing at you!"), "Stand by Moss's house, and let her bring a hand down"), J.O(L0, "Wren", J.A("Every barrel I ever saved! I KNEW there'd be a day! She's soaking! Blow on her!"), "Her sleeve is wet: freeze it with a gust, then ground pound it"), J.O(L0, "Nell", J.A("I brought the small ones! They go all the way up! Do you hear it? Follow the tune!"), "Ring your way up the bells to her crown with gusts"), J.O(L0, "Hesper", J.A("Turning the lamp on her! Look at that. She can't leave a light alone."), "Throw fire into the hand that is chasing the light"));
DONE_30 = J.A(J.A("Marl", "That's my girl! Both of you!"), J.A("Moss", "Did you see that? Did you SEE that? I live in this!"), J.A("Wren", "Nineteen barrels! And people laughed!"), J.A("Nell", "That was the right note! That was exactly the right note!"), J.A("Brannoch", "That chain'll never come off."));
AllHands_31.Setup(default(Val));
AllHands_31.ctor = (Fn)J.F2(AllHands_31_ctor).o;
AllHands_31.Getter(N.r, J.F0(AllHands_31_get_r));
AllHands_31.Method(N.build, J.F0(AllHands_31_build));
AllHands_31.Method(N.tuck, J.F2(AllHands_31_tuck));
AllHands_31.Method(N.start, J.F1(AllHands_31_start));
AllHands_31.Method(N.stop, J.F0(AllHands_31_stop));
AllHands_31.Method(N.again, J.F0(AllHands_31_again));
AllHands_31.Getter(N.still, J.F0(AllHands_31_get_still));
AllHands_31.Method(N.next, J.F0(AllHands_31_next));
AllHands_31.Method(N.pick, J.F0(AllHands_31_pick));
AllHands_31.Getter(N.slow, J.F0(AllHands_31_get_slow));
AllHands_31.Method(N.wind, J.F1(AllHands_31_wind));
AllHands_31.Method(N.stomp, J.F1(AllHands_31_stomp));
AllHands_31.Method(N.won, J.F1(AllHands_31_won));
AllHands_31.Method(N.rang, J.F0(AllHands_31_rang));
AllHands_31.Method(N.begin, J.F0(AllHands_31_begin));
AllHands_31.Method(N.lane, J.F0(AllHands_31_lane));
AllHands_31.Method(N.spot, J.F4(AllHands_31_spot));
AllHands_31.Method(N.ride, J.F0(AllHands_31_ride));
AllHands_31.Method(N.cast, J.F1(AllHands_31_cast));
AllHands_31.Method(N.swing, J.F2(AllHands_31_swing));
AllHands_31.Method(N.grip, J.F0(AllHands_31_grip));
AllHands_31.Method(N.takeStep, J.F1(AllHands_31_takeStep));
AllHands_31.Method(N.knuckle, J.F1(AllHands_31_knuckle));
AllHands_31.Method(N.pryWith, J.F1(AllHands_31_pryWith));
AllHands_31.Method(N.loose, J.F1(AllHands_31_loose));
AllHands_31.Method(N.pound, J.F2(AllHands_31_pound));
AllHands_31.Method(N.outStep, J.F1(AllHands_31_outStep));
AllHands_31.Method(N.rainStep, J.F1(AllHands_31_rainStep));
AllHands_31.Method(N.targets, J.F2(AllHands_31_targets));
AllHands_31.Method(N.fireAt, J.F1(AllHands_31_fireAt));
AllHands_31.Method(N.update, J.F1(AllHands_31_update));
AllHands_31.Method(N.links, J.F1(AllHands_31_links));
return default(Val);
}
public static Val AllHands_31_ctor(Val self, Val G_36, Val D_37) { _ = J.Set(self, N.G, ref S[0], G_36);
_ = J.Set(self, N.D, ref S[1], D_37);
_ = J.Set(self, N.gloom, ref S[2], 0d);
_ = J.Set(self, N.mode, ref S[3], Val.Null);
_ = J.Set(self, N.t, ref S[4], 0d);
_ = J.Set(self, N.built, ref S[5], false);
_ = J.Set(self, N.fly, ref S[6], J.A());
return default(Val);
}
public static Val AllHands_31_get_r(Val self) { return (J.T(out Val t1, J.Get(J.Get(J.Get(self, N.D, ref S[7]), N.S, ref S[8]), N.m, ref S[9])) ? t1 : (Val)(0d));
}
public static Val AllHands_31_build(Val self) { Val G_38 = default(Val);
Val c_39 = default(Val);
Val mat_41 = default(Val);
G_38 = J.Get(self, N.G, ref S[10]);
c_39 = J.Get(J.Get(G_38, N.giant, ref S[11]), N.c, ref S[12]);
_ = J.Set(self, N.built, ref S[13], true);
Val h_40 = J.Set(self, N.hare, ref S[14], M_hare.hareShape_21());
_ = J.Set(J.Get(J.Get(h_40, N.g, ref S[17]), N.userData, ref S[18]), N.level, ref S[19], "shell");
_ = J.Set(J.Get(h_40, N.g, ref S[21]), N.visible, ref S[22], false);
_ = J.M(J.Get(G_38, N.scene, ref S[23]), N.add, ref S[24], J.Get(h_40, N.g, ref S[25]));
_ = M_levels.placeNew_13(J.Get(h_40, N.g, ref S[26]));
_ = J.M(self, N.lane, ref S[27]);
_ = J.Set(self, N.clay, ref S[28], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L1, true))));
_ = J.Set(self, N.house, ref S[36], J.New((Val)M_house.House_26, G_38, J.O(L2, J.Get(self, N.clay, ref S[29]), J.A()), "nine", (Val)new Three.Vector3((J.Xn(c_39, ref S[30]) + 26d), J.M(J.Get(G_38, N.giant, ref S[31]), N.floor, ref S[32], (J.Xn(c_39, ref S[33]) + 26d), (J.Zn(c_39, ref S[34]) + 20d)), (J.Zn(c_39, ref S[35]) + 20d)), Math.PI));
_ = J.Set(J.Get(J.Get(J.Get(J.Get(self, N.house, ref S[41]), N.shape, ref S[42]), N.g, ref S[43]), N.userData, ref S[44]), N.level, ref S[45], "shell");
_ = M_levels.placeNew_13(J.Get(J.Get(J.Get(self, N.house, ref S[46]), N.shape, ref S[47]), N.g, ref S[48]));
_ = J.Set(J.Get(self, N.house, ref S[53]), N.up, ref S[54], J.Set(J.Get(self, N.house, ref S[51]), N.want, ref S[52], 1d));
_ = J.Set(J.Get(self, N.house, ref S[56]), N.lit, ref S[57], 1d);
_ = J.M(self, N.tuck, ref S[58], J.Get(self, N.house, ref S[59]), false);
mat_41 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, true, Three.DoubleSide)));
_ = J.Set(self, N.bells, ref S[74], J.M(J.A(J.A(0d, 9d, 14d), J.A((-13d), 15d, 5d), J.A((-21d), 22d, (-8d)), J.A((-13d), 29d, (-22d)), J.A(3d, 34d, (-31d)), J.A(15d, 41d, (-40d)), J.A(6d, 49d, (-50d))), N.map, ref S[60], J.F2((_4, p4_0, i_45) => { Val x_42 = J.At(p4_0, 0d);
Val y_43 = J.At(p4_0, 1d);
Val z_44 = J.At(p4_0, 2d);
Val b_46 = M_peal.makeBell_24(J.Get(G_38, N.scene, ref S[61]), mat_41, (Val)new Three.Vector3(J.Add(J.X(c_39, ref S[62]), x_42), J.Add(J.Y(c_39, ref S[63]), y_43), J.Add(J.Z(c_39, ref S[64]), z_44)), i_45, (Val)("k"), (Val)(0d));
_ = J.Set(J.Get(J.Get(b_46, N.obj, ref S[67]), N.userData, ref S[68]), N.level, ref S[69], "shell");
_ = J.Set(J.Get(b_46, N.obj, ref S[71]), N.visible, ref S[72], false);
_ = M_levels.placeNew_13(J.Get(b_46, N.obj, ref S[73]));
return b_46;
})));
_ = J.Set(self, N.belfry, ref S[77], J.O(L4, J.Get(self, N.bells, ref S[75]), J.O(L5, true, (Val)new Three.Vector3(), 0d), J.F0((_5) => J.M(self, N.rang, ref S[76]))));
_ = J.Set(self, N.beam, ref S[79], (Val)new Three.Mesh(J.M((Val)new Three.CylinderGeometry(1.2d, 5.5d, 1d, 24d, 1d, true), N.translate, ref S[78], 0d, (-0.5d), 0d), (Val)new Three.MeshBasicMaterial(J.O(L6, 16769696d, true, 0.2d, false, Three.AdditiveBlending, Three.DoubleSide))));
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[82]), N.userData, ref S[83]), N.level, ref S[84], "shell");
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[87]), N.userData, ref S[88]), N.crisp, ref S[89], true);
_ = J.Set(J.Get(self, N.beam, ref S[91]), N.visible, ref S[92], false);
_ = J.Set(J.Get(self, N.beam, ref S[94]), N.frustumCulled, ref S[95], false);
_ = J.M(J.Get(G_38, N.scene, ref S[96]), N.add, ref S[97], J.Get(self, N.beam, ref S[98]));
_ = M_levels.placeNew_13(J.Get(self, N.beam, ref S[99]));
_ = J.Set(self, N.pool, ref S[100], M_fx.glowSprite_24((Val)(16769696d), 13d, 0.5d));
_ = J.Set(J.Get(J.Get(self, N.pool, ref S[103]), N.userData, ref S[104]), N.level, ref S[105], "shell");
_ = J.Set(J.Get(self, N.pool, ref S[107]), N.visible, ref S[108], false);
_ = J.M(J.Get(G_38, N.scene, ref S[109]), N.add, ref S[110], J.Get(self, N.pool, ref S[111]));
_ = M_levels.placeNew_13(J.Get(self, N.pool, ref S[112]));
_ = J.Set(self, N.chain, ref S[114], (Val)new Three.InstancedMesh(J.M((Val)new Three.TorusGeometry(0.75d, 0.2d, 7d, 14d), N.scale, ref S[113], 1d, 1.35d, 1d), (Val)new Three.MeshLambertMaterial(J.O(L7, 9079448d, 2759696d)), 40d));
_ = J.Set(J.Get(J.Get(self, N.chain, ref S[117]), N.userData, ref S[118]), N.level, ref S[119], "shell");
_ = J.Set(J.Get(J.Get(self, N.chain, ref S[122]), N.userData, ref S[123]), N.crisp, ref S[124], true);
_ = J.Set(J.Get(self, N.chain, ref S[126]), N.frustumCulled, ref S[127], false);
_ = J.Set(J.Get(self, N.chain, ref S[129]), N.visible, ref S[130], false);
_ = J.M(J.Get(G_38, N.scene, ref S[131]), N.add, ref S[132], J.Get(self, N.chain, ref S[133]));
_ = M_levels.placeNew_13(J.Get(self, N.chain, ref S[134]));
_ = J.Set(self, N.barrels, ref S[145], J.M(J.A(0d, 1d, 2d, 3d, 4d, 5d), N.map, ref S[135], J.F0((_6) => { Val m_47 = (Val)new Three.Mesh(M_beasts.lathe_11(J.A(J.A(0.02d, (-0.7d)), J.A(0.5d, (-0.7d)), J.A(0.66d, 0d), J.A(0.5d, 0.7d), J.A(0.02d, 0.7d)), Val.Null, 14d), (Val)new Three.MeshLambertMaterial(J.O(L8, 10119738d)));
_ = J.Set(m_47, N.visible, ref S[136], false);
_ = J.Set(J.Get(m_47, N.userData, ref S[138]), N.level, ref S[139], "shell");
_ = J.Set(J.Get(m_47, N.userData, ref S[141]), N.crisp, ref S[142], true);
_ = J.M(J.Get(G_38, N.scene, ref S[143]), N.add, ref S[144], m_47);
return J.O(L9, m_47, 9d, (Val)new Three.Vector3(), (Val)new Three.Vector3());
})));
_ = J.Set(self, N.slab, ref S[151], (Val)new Three.Mesh(M_beasts.egg_8(3.8d, 0.8d, 8.4d, J.F1((_7, q_48) => { _ = J.M(q_48, N.multiplyScalar, ref S[146], ((1d + ((Lib.Sin((J.Xn(q_48, ref S[147]) * 2.1d)) * Lib.Sin((J.Zn(q_48, ref S[148]) * 1.7d))) * 0.09d)) + (Lib.Sin(((J.Xn(q_48, ref S[149]) * 5.3d) + (J.Zn(q_48, ref S[150]) * 3.1d))) * 0.03d)));
return default(Val);
}), 26d, default(Val)), (Val)new Three.MeshLambertMaterial(J.O(L10, 2892336d, 1050640d, true))));
_ = J.Set(J.Get(J.Get(self, N.slab, ref S[154]), N.userData, ref S[155]), N.level, ref S[156], "shell");
_ = J.Set(J.Get(J.Get(self, N.slab, ref S[159]), N.userData, ref S[160]), N.crisp, ref S[161], true);
_ = J.Set(J.Get(self, N.slab, ref S[163]), N.visible, ref S[164], false);
_ = J.M(J.Get(G_38, N.scene, ref S[165]), N.add, ref S[166], J.Get(self, N.slab, ref S[167]));
_ = M_levels.placeNew_13(J.Get(self, N.slab, ref S[168]));
_ = J.Set(self, N.gl, ref S[176], J.M(J.A(0d, 1d, 2d, 3d, 4d), N.map, ref S[169], J.F0((_8) => { Val s_49 = M_fx.glowSprite_24((Val)(16777215d), 5d, 0.9d);
_ = J.Set(J.Get(s_49, N.userData, ref S[171]), N.level, ref S[172], "shell");
_ = J.Set(s_49, N.visible, ref S[173], false);
_ = J.M(J.Get(G_38, N.scene, ref S[174]), N.add, ref S[175], s_49);
return s_49;
})));
_ = J.Set(self, N.rain, ref S[177], J.A());
_ = J.Set(self, N.shade, ref S[180], J.M(J.Get(G_38, N.giant, ref S[178]), N.shadow, ref S[179]));
_ = J.Set(J.Get(J.Get(self, N.shade, ref S[183]), N.userData, ref S[184]), N.level, ref S[185], "shell");
_ = J.Set(J.Get(self, N.shade, ref S[187]), N.visible, ref S[188], false);
_ = J.M(J.Get(G_38, N.scene, ref S[189]), N.add, ref S[190], J.Get(self, N.shade, ref S[191]));
_ = M_levels.placeNew_13(J.Get(self, N.shade, ref S[192]));
return default(Val);
}
public static Val AllHands_31_tuck(Val self, Val h_50, Val on_51) { _ = J.Set(J.Get(J.Get(h_50, N.shape, ref S[195]), N.g, ref S[196]), N.visible, ref S[197], on_51);
if (!J.T(on_51)) { _ = J.Set(J.Get(h_50, N.plat, ref S[202]), N.top, ref S[203], J.Set(J.Get(h_50, N.plat, ref S[200]), N.bottom, ref S[201], (-10000d)));
if (J.T(J.Get(h_50, N.col, ref S[204]))) { _ = J.Set(J.Get(h_50, N.col, ref S[206]), N.r, ref S[207], 0.01d);
}
}
return default(Val);
}
public static Val AllHands_31_start(Val self, Val k_52) { Val G_53 = J.Get(self, N.G, ref S[208]);
Val D_54 = J.Get(self, N.D, ref S[209]);
Val B_55 = J.Get(G_53, N.giant, ref S[210]);
Val c_56 = J.Get(B_55, N.c, ref S[211]);
Val pl_57 = J.Get(G_53, N.player, ref S[212]);
if (!J.T(J.Get(self, N.built, ref S[213]))) { _ = J.M(self, N.build, ref S[214]);
}
_ = J.M(J.Get(D_54, N.fleet, ref S[215]), N.show, ref S[216], 1d, (J.N(J.Get(J.Get(D_54, N.fleet, ref S[219]), N.k, ref S[220])) < 0.5d));
_ = J.Set(J.Get(D_54, N.fleet, ref S[222]), N.perch, ref S[223], Val.Null);
_ = J.Set(J.Get(D_54, N.fleet, ref S[225]), N.took, ref S[226], 0d);
_ = J.Set(J.Get(B_55, N.S, ref S[228]), N.n, ref S[229], 0d);
_ = J.Set(J.Get(B_55, N.S, ref S[231]), N.gone, ref S[232], J.A());
double n_58 = 0d;
{ double i_59 = 0d;
for (; (i_59 < Lib.Min(5d, J.Gn(self, N.r, ref S[234]))); i_59++) { { { double j_60 = 0d;
for (; (j_60 < J.N(J.At(LOOSE_25, i_59))); j_60++) { { if ((n_58 < 13d)) { _ = J.M(J.Get(J.Get(B_55, N.S, ref S[235]), N.gone, ref S[236]), N.push, ref S[237], n_58++);
}
} } }
} } }
_ = J.Set(self, N.got, ref S[241], J.M(J.M(LOOSE_25, N.slice, ref S[238], 0d, J.Get(self, N.r, ref S[239])), N.reduce, ref S[240], J.F2((_11, a_61, x_62) => J.Add(a_61, x_62)), 0d));
_ = J.Set(self, N.on, ref S[242], true);
_ = J.Set(G_53, N.hang, ref S[243], Val.Null);
_ = J.M(pl_57, N.teleport, ref S[244], (Val)new Three.Vector3(J.X(c_56, ref S[245]), J.Add(J.M(B_55, N.floor, ref S[246], J.X(c_56, ref S[247]), (J.Zn(c_56, ref S[248]) + 24d)), (Val)(0.1d)), (J.Zn(c_56, ref S[249]) + 24d)), Math.PI);
_ = J.M(G_53, N.turnCamera, ref S[250], 0d, 0.05d);
_ = J.M(G_53, N.snapCamera, ref S[251]);
_ = J.M(J.Get(G_53, N.ui, ref S[252]), N.showHud, ref S[253], true);
_ = J.M(B_55, N.start, ref S[254]);
_ = J.M(D_54, N.person, ref S[255], J.Get(D_54, N.june, ref S[256]), J.Get(J.Get(D_54, N.fleet, ref S[257]), N.at, ref S[258]), c_56, "shell");
if ((J.Eq(k_52, (Val)(6d)) || (J.Gn(self, N.r, ref S[260]) >= 5d))) { _ = J.M(self, N.grip, ref S[261]);
return default(Val);
}
_ = J.Set(self, N.mode, ref S[262], "gap");
_ = J.Set(self, N.t, ref S[263], 0d);
_ = J.Set(self, N.wait, ref S[264], 2d);
if (!J.T(J.Get(self, N.r, ref S[265]))) { _ = J.M(J.Get(G_53, N.ui, ref S[266]), N.banner, ref S[267], "ten islands", "Everybody", "They all said yes");
_ = M_audio.sfx_20((Val)("horn"), default(Val));
}
return default(Val);
}
public static Val AllHands_31_stop(Val self) { Val G_63 = J.Get(self, N.G, ref S[268]);
Val B_64 = J.Get(G_63, N.giant, ref S[269]);
_ = J.Set(self, N.on, ref S[270], false);
if (J.Eq(J.Get(G_63, N.hang, ref S[271]), self)) { _ = J.Set(G_63, N.hang, ref S[272], Val.Null);
}
_ = J.Set(G_63, N.camView, ref S[273], Val.Null);
_ = J.Set(J.Get(J.Get(self, N.hare, ref S[276]), N.g, ref S[277]), N.visible, ref S[278], false);
_ = J.Set(J.Get(self, N.road, ref S[280]), N.visible, ref S[281], false);
_ = J.M(self, N.tuck, ref S[282], J.Get(self, N.house, ref S[283]), false);
{ Arr t38 = J.It(J.Get(self, N.bells, ref S[284])); for (int it38 = 0; it38 < t38.n; it38++) { Val b_65 = t38.a[it38];
{ _ = J.Set(J.Get(b_65, N.obj, ref S[286]), N.visible, ref S[287], false);
} } }
_ = J.Set(J.Get(self, N.beam, ref S[301]), N.visible, ref S[302], J.Set(J.Get(self, N.pool, ref S[299]), N.visible, ref S[300], J.Set(J.Get(self, N.chain, ref S[297]), N.visible, ref S[298], J.Set(J.Get(self, N.slab, ref S[295]), N.visible, ref S[296], J.Set(J.Get(self, N.shade, ref S[293]), N.visible, ref S[294], false)))));
{ Arr t45 = J.It(J.Get(self, N.gl, ref S[303])); for (int it45 = 0; it45 < t45.n; it45++) { Val s_66 = t45.a[it45];
{ _ = J.Set(s_66, N.visible, ref S[304], false);
} } }
{ Arr t46 = J.It(J.Get(self, N.fly, ref S[305])); for (int it46 = 0; it46 < t46.n; it46++) { Val f_67 = t46.a[it46];
{ _ = J.M(J.Get(G_63, N.scene, ref S[306]), N.remove, ref S[307], J.Get(f_67, N.m, ref S[308]));
} } }
_ = J.Set(self, N.fly, ref S[309], J.A());
{ Arr t47 = J.It(J.Get(self, N.rain, ref S[310])); for (int it47 = 0; it47 < t47.n; it47++) { Val l_68 = t47.a[it47];
{ _ = J.M(J.Get(G_63, N.scene, ref S[311]), N.remove, ref S[312], J.Get(l_68, N.m, ref S[313]));
} } }
_ = J.Set(self, N.rain, ref S[314], J.A());
{ Arr t48 = J.It(J.Get(B_64, N.arms, ref S[315])); for (int it48 = 0; it48 < t48.n; it48++) { Val a_69 = t48.a[it48];
{ _ = J.Set(a_69, N.open, ref S[316], Val.Null);
if (J.Eq(J.Get(a_69, N.mode, ref S[317]), (Val)("grip"))) { _ = J.M(a_69, N.release, ref S[318], true);
}
} } }
_ = J.Set(J.Get(J.At(J.Get(B_64, N.arms, ref S[321]), 1d), N.g, ref S[322]), N.visible, ref S[323], true);
return default(Val);
}
public static Val AllHands_31_again(Val self) { Val G_70 = J.Get(self, N.G, ref S[324]);
_ = J.M(self, N.stop, ref S[325]);
_ = J.M(self, N.start, ref S[326], ((J.Gn(self, N.r, ref S[328]) >= 5d) ? 6d : 5d));
_ = J.M(J.Get(G_70, N.ui, ref S[329]), N.call, ref S[330], J.At(J.A("Bram", "Nell", "Wren"), ((J.T(out double t50, J.Gn(J.Get(self, N.D, ref S[331]), N.faints, ref S[332])) ? t50 : 0d) % 3d)), J.At(J.A("Get up! Please get up! I came OUTSIDE for this!", "Again! From the top! One, two...", "Eat this. Don't ask. Eat it."), ((J.T(out double t51, J.Gn(J.Get(self, N.D, ref S[333]), N.faints, ref S[334])) ? t51 : 0d) % 3d)), 3.5d);
return (Val)(true);
}
public static Val AllHands_31_get_still(Val self) { return (Val)(J.Eq(J.Get(self, N.mode, ref S[335]), (Val)("take")));
}
public static Val AllHands_31_next(Val self) { return J.O(L11, ((J.Gn(self, N.r, ref S[337]) >= 5d) ? (Val)("Pry her hand open") : J.M(J.Get(J.GetK(INTRO_29, J.Get(self, N.r, ref S[338])), N.goal, ref S[339]), N.replace, ref S[340], Lib.Regex("&nbsp;.*$", ""), "")), J.Get(J.Get(J.Get(self, N.G, ref S[341]), N.giant, ref S[342]), N.c, ref S[343]), "shell");
}
public static Val AllHands_31_pick(Val self) { return (!J.Eq(J.Get(self, N.mode, ref S[344]), (Val)("play")) ? Val.Null : ((J.Gn(self, N.r, ref S[345]) == 1d) ? (Val)("slam") : ((J.Gn(self, N.r, ref S[346]) == 2d) ? (Val)("sweep") : ((J.Gn(self, N.r, ref S[347]) == 4d) ? (Val)("slam") : ((J.Gn(self, N.r, ref S[348]) == 3d) ? (Val)("slam") : Val.Null)))));
}
public static Val AllHands_31_get_slow(Val self) { return (Val)(((1d + Lib.Min(1.5d, ((J.T(out double t52, J.Gn(J.Get(self, N.D, ref S[349]), N.faints, ref S[350])) ? t52 : 0d) * 0.25d))) + ((J.Gn(self, N.r, ref S[352]) > 2d) ? 1.6d : 0d)));
}
public static Val AllHands_31_wind(Val self, Val a_71) { if ((J.Gn(self, N.r, ref S[353]) != 2d)) { return default(Val);
}
_ = J.M(J.Get(self, N.barrels, ref S[354]), N.forEach, ref S[355], J.F2((_19, b_72, i_73) => { _ = J.Set(b_72, N.t, ref S[356], ((-J.N(i_73)) * 0.09d));
_ = J.M(J.M(J.Get(b_72, N.a, ref S[357]), N.copy, ref S[358], J.Get(J.Get(J.Get(self, N.D, ref S[359]), N.fleet, ref S[360]), N.at, ref S[361])), N.add, ref S[362], J.M(v_22, N.set, ref S[363], ((J.N(i_73) * 2d) - 5d), 6d, 0d));
_ = J.M(J.M(J.Get(b_72, N.b, ref S[364]), N.copy, ref S[365], J.Get(a_71, N.pos, ref S[366])), N.add, ref S[367], J.M(v_22, N.set, ref S[368], (((J.N(i_73) % 3d) - 1d) * 3d), 2d, ((J.N(i_73) * 3d) - 5d)));
_ = J.Set(b_72, N.arm, ref S[369], a_71);
return default(Val);
}));
_ = M_audio.sfx_20((Val)("horn"), default(Val));
return default(Val);
}
public static Val AllHands_31_stomp(Val self, Val a_74) { Val H_75 = J.Get(self, N.house, ref S[370]);
if ((((J.Gn(self, N.r, ref S[371]) != 1d) || !J.Eq(J.Get(self, N.mode, ref S[372]), (Val)("play"))) || (Lib.Hypot((J.Xn(J.Get(H_75, N.pos, ref S[381]), ref S[382]) - J.Xn(J.Get(a_74, N.pos, ref S[383]), ref S[384])), (J.Zn(J.Get(H_75, N.pos, ref S[385]), ref S[386]) - J.Zn(J.Get(a_74, N.pos, ref S[387]), ref S[388]))) > 17d))) { return Val.Null;
}
_ = J.Set(H_75, N.sit, ref S[389], a_74);
_ = J.Set(H_75, N.vy, ref S[390], 0d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[391]), N.ui, ref S[392]), N.call, ref S[393], "Moss", "GOT YOU! Go on! Up the sleeve!", 3d);
return J.O(L12, 9d, J.Y(J.Get(a_74, N.spot, ref S[394]), ref S[395]), J.X(J.Get(a_74, N.pos, ref S[396]), ref S[397]), J.Z(J.Get(a_74, N.pos, ref S[398]), ref S[399]));
}
public static Val AllHands_31_won(Val self, Val at_76) { Val G_77 = default(Val);
Val B_80 = default(Val);
Val left_82 = default(Val);
G_77 = J.Get(self, N.G, ref S[400]);
Val D_78 = J.Get(self, N.D, ref S[401]);
double r_79 = J.Gn(self, N.r, ref S[402]);
B_80 = J.Get(G_77, N.giant, ref S[403]);
if ((!J.Eq(J.Get(self, N.mode, ref S[404]), (Val)("play")) && !J.Eq(J.Get(self, N.mode, ref S[405]), (Val)("run")))) { return default(Val);
}
Val n_81 = J.At(LOOSE_25, r_79);
_ = J.Set(self, N.got, ref S[407], J.Add(J.Get(self, N.got, ref S[406]), n_81));
left_82 = n_81;
_ = J.M(J.Get(B_80, N.gems, ref S[408]), N.forEach, ref S[409], J.F2((_22, q_83, i_84) => { if ((J.T(left_82) && !J.T(J.M(B_80, N.lost, ref S[410], i_84)))) { _ = (J.N(left_82 = J.N(left_82) - 1d) + 1d);
_ = J.M(J.Get(q_83, N.o, ref S[411]), N.getWorldPosition, ref S[412], v_22);
_ = J.Set(q_83, N.on, ref S[413], false);
_ = J.Set(J.Get(q_83, N.o, ref S[415]), N.visible, ref S[416], false);
_ = J.M(J.Get(J.Get(B_80, N.S, ref S[417]), N.gone, ref S[418]), N.push, ref S[419], i_84);
Val m_85 = M_road.chunk_26(1.1d, J.Add(i_84, (Val)(2d)));
_ = J.Set(J.Get(m_85, N.userData, ref S[421]), N.level, ref S[422], "shell");
_ = J.M(J.Get(G_77, N.scene, ref S[423]), N.add, ref S[424], m_85);
_ = M_levels.placeNew_13(m_85);
_ = J.M(J.Get(self, N.fly, ref S[425]), N.push, ref S[426], J.O(L13, m_85, J.M(v_22, N.clone, ref S[427]), ((-0.25d) * J.N(left_82))));
}
return default(Val);
}));
while (((J.N(left_82 = J.N(left_82) - 1d) + 1d) > 0d)) { Val m_86 = M_road.chunk_26(1.1d, 9d);
_ = J.Set(J.Get(m_86, N.userData, ref S[429]), N.level, ref S[430], "shell");
_ = J.M(J.Get(G_77, N.scene, ref S[431]), N.add, ref S[432], m_86);
_ = M_levels.placeNew_13(m_86);
_ = J.M(J.Get(self, N.fly, ref S[433]), N.push, ref S[434], J.O(L13, m_86, J.M((J.T(out Val t56, at_76) ? t56 : J.Get(J.Get(B_80, N.hd, ref S[435]), N.position, ref S[436])), N.clone, ref S[437]), ((-0.2d) * J.N(left_82))));
}
_ = J.Set(J.Get(D_78, N.S, ref S[439]), N.m, ref S[440], (r_79 + 1d));
_ = J.M(G_77, N.save, ref S[441]);
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(G_77, N.hitStop, ref S[442], 0.2d);
_ = J.M(G_77, N.slowMo, ref S[443], 0.7d);
_ = J.M(G_77, N.shake, ref S[444], 1d);
_ = M_input.rumble_8(1d, 1d, 800d);
_ = J.M(J.Get(G_77, N.ui, ref S[445]), N.flash, ref S[446], 0.45d, "#ffe6a8");
_ = M_fx.burst_22((J.T(out Val t58, at_76) ? t58 : J.Get(J.Get(G_77, N.player, ref S[447]), N.pos, ref S[448])), J.O(L14, 150d, 16767370d, 17d, 1.3d, 0.9d));
_ = J.Set(B_80, N.reel, ref S[449], 3d);
_ = J.Set(J.Get(G_77, N.player, ref S[455]), N.hp, ref S[456], Lib.Min(J.Gn(J.Get(G_77, N.player, ref S[451]), N.maxHp, ref S[452]), (J.Gn(J.Get(G_77, N.player, ref S[453]), N.hp, ref S[454]) + 3d)));
_ = J.M(J.Get(G_77, N.ui, ref S[457]), N.banner, ref S[458], "back from the dark", string.Concat(J.S(J.Get(self, N.got, ref S[459])), " of 14"), ((r_79 == 4d) ? "That's all of them" : "And more to come"));
_ = J.Set(self, N.mode, ref S[460], "gap");
_ = J.Set(self, N.t, ref S[461], 0d);
_ = J.Set(self, N.wait, ref S[462], ((r_79 == 4d) ? 5d : 4.5d));
_ = J.Set(self, N.last, ref S[463], r_79);
return default(Val);
}
public static Val AllHands_31_rang(Val self) { Val G_87 = J.Get(self, N.G, ref S[464]);
Val pl_88 = J.Get(G_87, N.player, ref S[465]);
_ = J.M(self, N.won, ref S[466], J.Get(J.Get(J.Get(self, N.belfry, ref S[467]), N.great, ref S[468]), N.pos, ref S[469]));
Val c_89 = J.Get(J.Get(G_87, N.giant, ref S[470]), N.c, ref S[471]);
double x_90 = (J.Xn(c_89, ref S[472]) - J.Xn(J.Get(pl_88, N.pos, ref S[473]), ref S[474]));
double z_91 = ((J.Zn(c_89, ref S[475]) + 8d) - J.Zn(J.Get(pl_88, N.pos, ref S[476]), ref S[477]));
double d_92 = (J.T(out double t60, Lib.Hypot(x_90, z_91)) ? t60 : 1d);
_ = J.M(J.Get(pl_88, N.vel, ref S[478]), N.set, ref S[479], ((x_90 / d_92) * 15d), 0d, ((z_91 / d_92) * 15d));
_ = J.M(J.Get(G_87, N.peal, ref S[480]), N.drop, ref S[481], 16d, 1d);
_ = J.Set(pl_88, N.iframes, ref S[482], 1.5d);
return default(Val);
}
public static Val AllHands_31_begin(Val self) { Val G_93 = J.Get(self, N.G, ref S[483]);
double r_94 = J.Gn(self, N.r, ref S[484]);
Val I_95 = J.At(INTRO_29, r_94);
Val B_96 = J.Get(G_93, N.giant, ref S[485]);
Val c_97 = J.Get(B_96, N.c, ref S[486]);
_ = J.Set(self, N.mode, ref S[487], "play");
_ = J.Set(self, N.t, ref S[488], 0d);
_ = J.M(self, N.tuck, ref S[489], J.Get(self, N.house, ref S[490]), false);
_ = J.Set(J.Get(self, N.house, ref S[492]), N.sit, ref S[493], Val.Null);
{ Arr t62 = J.It(J.Get(self, N.bells, ref S[494])); for (int it62 = 0; it62 < t62.n; it62++) { Val b_98 = t62.a[it62];
{ _ = J.Set(J.Get(b_98, N.obj, ref S[496]), N.visible, ref S[497], false);
} } }
_ = J.Set(J.Get(self, N.beam, ref S[505]), N.visible, ref S[506], J.Set(J.Get(self, N.pool, ref S[503]), N.visible, ref S[504], J.Set(J.Get(self, N.chain, ref S[501]), N.visible, ref S[502], false)));
_ = J.Set(self, N.held, ref S[507], Val.Null);
_ = J.M(J.Get(G_93, N.ui, ref S[508]), N.call, ref S[509], J.Get(I_95, N.who, ref S[510]), J.At(J.Get(I_95, N.l, ref S[511]), 0d), 4.5d);
_ = J.M(J.Get(G_93, N.ui, ref S[512]), N.objective, ref S[513], J.Get(I_95, N.goal, ref S[514]), 12d);
_ = J.Set(B_96, N.gap, ref S[515], 2.2d);
_ = M_audio.sfx_20((Val)("horn"), default(Val));
if ((r_94 == 0d)) { _ = J.Set(self, N.mode, ref S[516], "come");
_ = J.Set(J.Get(J.Get(self, N.hare, ref S[519]), N.g, ref S[520]), N.visible, ref S[521], true);
}
if ((r_94 == 1d)) { Val H_99 = J.Get(self, N.house, ref S[522]);
_ = J.M(J.Get(H_99, N.pos, ref S[523]), N.set, ref S[524], (J.Xn(c_97, ref S[525]) + 34d), J.M(B_96, N.floor, ref S[526], (J.Xn(c_97, ref S[527]) + 30d), (J.Zn(c_97, ref S[528]) + 24d)), (J.Zn(c_97, ref S[529]) + 24d));
_ = J.M(self, N.tuck, ref S[530], H_99, true);
}
if ((r_94 == 3d)) { { Arr t68 = J.It(J.Get(self, N.bells, ref S[531])); for (int it68 = 0; it68 < t68.n; it68++) { Val b_100 = t68.a[it68];
{ _ = J.Set(J.Get(b_100, N.obj, ref S[533]), N.visible, ref S[534], true);
_ = J.Set(b_100, N.rung, ref S[535], false);
_ = M_fx.burst_22(J.Get(b_100, N.home, ref S[536]), J.O(L14, 12d, 16769696d, 5d, 0.7d, 0.4d));
} } }
_ = J.Set(J.Get(J.Get(G_93, N.peal, ref S[539]), N.chain, ref S[540]), N.length, ref S[541], 0d);
}
if ((r_94 == 4d)) { Val a_101 = J.At(J.Get(B_96, N.arms, ref S[542]), 0d);
_ = J.M(a_101, N.release, ref S[543], true);
_ = J.M(a_101, N.set, ref S[544], "lured");
_ = J.Set(J.Get(self, N.beam, ref S[549]), N.visible, ref S[550], J.Set(J.Get(self, N.pool, ref S[547]), N.visible, ref S[548], true));
}
return default(Val);
}
public static Val AllHands_31_lane(Val self) { double k_110 = default(double);
Val G_102 = J.Get(self, N.G, ref S[551]);
Val c_103 = J.Get(J.Get(G_102, N.giant, ref S[552]), N.c, ref S[553]);
Val g_104 = J.Set(self, N.road, ref S[554], (Val)new Three.Group());
_ = J.Set(J.Get(g_104, N.userData, ref S[556]), N.level, ref S[557], "shell");
Val A_105 = J.Set(self, N.la, ref S[561], (Val)new Three.Vector3(J.X(c_103, ref S[558]), (J.Yn(c_103, ref S[559]) - 46d), (J.Zn(c_103, ref S[560]) + 700d)));
Val Z_106 = J.Set(self, N.lz, ref S[565], (Val)new Three.Vector3((J.Xn(c_103, ref S[562]) - 6d), (J.Yn(c_103, ref S[563]) + 53d), (J.Zn(c_103, ref S[564]) - 50d)));
double L_107 = J.N(J.M(A_105, N.distanceTo, ref S[566], Z_106));
Val coat_108 = (Val)new Three.Mesh(M_beasts.lathe_11(J.A(J.A(10.5d, 0d), J.A(10d, 0.1d), J.A(10.6d, 0.2d), J.A(9.8d, 0.32d), J.A(10.4d, 0.45d), J.A(9.7d, 0.58d), J.A(10.3d, 0.7d), J.A(9.6d, 0.82d), J.A(10.2d, 0.92d), J.A(9d, 1d)), J.F3((_26, q_111, a_112, k_113) => { _ = J.Set(q_111, N.x, ref S[568], (J.Xn(q_111, ref S[567]) * ((1d + (Lib.Sin(((J.N(a_112) * 7d) + (J.N(k_113) * 60d))) * 0.03d)) + (Lib.Sin(((J.N(a_112) * 13d) - (J.N(k_113) * 40d))) * 0.02d))));
return default(Val);
}), 40d), J.Get(J.Get(G_102, N.giant, ref S[569]), N.coat, ref S[570]));
_ = J.M(J.Get(coat_108, N.position, ref S[571]), N.copy, ref S[572], A_105);
_ = J.M(J.Get(coat_108, N.quaternion, ref S[573]), N.setFromUnitVectors, ref S[574], J.M(v_22, N.set, ref S[575], 0d, 1d, 0d), J.M(J.M(w_23, N.subVectors, ref S[576], Z_106, A_105), N.normalize, ref S[577]));
_ = J.M(J.Get(coat_108, N.scale, ref S[578]), N.set, ref S[579], 1d, L_107, 1d);
_ = J.Set(J.Get(coat_108, N.userData, ref S[581]), N.crisp, ref S[582], true);
_ = J.Set(coat_108, N.frustumCulled, ref S[583], false);
_ = J.M(g_104, N.add, ref S[584], coat_108);
_ = J.Set(self, N.lumps, ref S[585], J.A());
double s_109 = 90d;
k_110 = 0d;
while ((s_109 < (RUN_27 - 70d))) { bool ridge_114 = ((k_110 % 3d) == 2d);
Val x_115 = (ridge_114 ? (Val)(0d) : J.At(J.A((-4.5d), 3.8d, 0.4d, 5d, (-1.8d)), (k_110 % 5d)));
Val m_116 = (Val)new Three.Mesh((ridge_114 ? M_beasts.egg_8(9.4d, 1.7d, 1.5d, Val.Null, 16d, default(Val)) : M_beasts.egg_8(1.9d, 1.8d, 1.9d, J.F1((_27, q_117) => { _ = J.M(q_117, N.multiplyScalar, ref S[586], (1d + ((Lib.Sin((J.Xn(q_117, ref S[587]) * 3d)) * Lib.Sin(((J.Yn(q_117, ref S[588]) * 4d) + k_110))) * 0.12d)));
return default(Val);
}), 14d, default(Val))), (ridge_114 ? shinyRidge_32(G_102) : J.Get(J.Get(G_102, N.giant, ref S[589]), N.skin, ref S[590])));
_ = J.Set(J.Get(m_116, N.userData, ref S[592]), N.crisp, ref S[593], true);
_ = J.Set(m_116, N.frustumCulled, ref S[594], false);
_ = J.M(g_104, N.add, ref S[595], m_116);
_ = J.M(J.Get(self, N.lumps, ref S[596]), N.push, ref S[597], J.O(L15, s_109, s_109, x_115, ridge_114, m_116, (ridge_114 ? 0d : 9d)));
_ = (s_109 += (30d - Lib.Min(9d, (k_110 * 0.5d))));
k_110++;
}
_ = J.Set(g_104, N.visible, ref S[598], false);
_ = J.M(J.Get(G_102, N.scene, ref S[599]), N.add, ref S[600], g_104);
_ = M_levels.placeNew_13(g_104);
return default(Val);
}
public static Val AllHands_31_spot(Val self, Val q_118, Val s_119, Val x_120, Val y_121) { double k_122 = (J.N(s_119) / RUN_27);
return J.M(J.M(q_118, N.lerpVectors, ref S[601], J.Get(self, N.la, ref S[602]), J.Get(self, N.lz, ref S[603]), k_122), N.add, ref S[604], J.M(w_23, N.set, ref S[605], x_120, (J.N(J.Add((Val)(9.6d), y_121)) - ((J.N(x_120) * J.N(x_120)) * 0.045d)), 0d));
}
public static Val AllHands_31_ride(Val self) { Val G_123 = J.Get(self, N.G, ref S[606]);
_ = J.Set(self, N.mode, ref S[607], "run");
_ = J.Set(self, N.t, ref S[608], 0d);
_ = J.Set(self, N.s, ref S[609], 0d);
_ = J.Set(self, N.x, ref S[610], 0d);
_ = J.Set(self, N.vx, ref S[611], 0d);
_ = J.Set(self, N.y, ref S[612], 0d);
_ = J.Set(self, N.vy, ref S[613], 0d);
_ = J.Set(self, N.sp, ref S[614], 34d);
_ = J.Set(self, N.f, ref S[615], 0d);
_ = J.Set(J.Get(self, N.road, ref S[617]), N.visible, ref S[618], true);
_ = J.Set(J.Get(J.At(J.Get(J.Get(G_123, N.giant, ref S[622]), N.arms, ref S[623]), 1d), N.g, ref S[624]), N.visible, ref S[625], false);
_ = J.Set(G_123, N.hang, ref S[626], self);
{ Arr t78 = J.It(J.Get(self, N.lumps, ref S[627])); for (int it78 = 0; it78 < t78.n; it78++) { Val l_124 = t78.a[it78];
{ _ = J.Set(l_124, N.s, ref S[629], J.Get(l_124, N.s0, ref S[628]));
_ = J.Set(l_124, N.gone, ref S[630], false);
_ = J.Set(J.Get(l_124, N.m, ref S[632]), N.visible, ref S[633], true);
} } }
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.Set(self, N.cut, ref S[634], 1d);
return default(Val);
}
public static Val AllHands_31_cast(Val self, Val kind_125) { Val G_126 = J.Get(self, N.G, ref S[635]);
if (J.Eq(J.Get(self, N.mode, ref S[636]), (Val)("run"))) { if (J.Eq(kind_125, (Val)("gale"))) { _ = J.Set(self, N.sp, ref S[637], 52d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
} else { Val l_127 = J.M(J.Get(self, N.lumps, ref S[638]), N.find, ref S[639], J.F1((_31, q_128) => (Val)(((((!J.T(J.Get(q_128, N.gone, ref S[640])) && !J.T(J.Get(q_128, N.ridge, ref S[641]))) && J.Gt(J.Get(q_128, N.s, ref S[644]), J.Add(J.Get(self, N.s, ref S[645]), (Val)(3d)))) && J.Lt(J.Get(q_128, N.s, ref S[648]), J.Add(J.Get(self, N.s, ref S[649]), (Val)(60d)))) && (Math.Abs((J.Xn(q_128, ref S[652]) - J.Xn(self, ref S[653]))) < 6d)))));
_ = M_audio.sfx_20((Val)((J.Eq(kind_125, (Val)("ember")) ? "ember" : (J.Eq(kind_125, (Val)("tide")) ? "tide" : "terra"))), default(Val));
if (J.T(l_127)) { _ = J.Set(l_127, N.gone, ref S[654], true);
_ = J.Set(J.Get(l_127, N.m, ref S[656]), N.visible, ref S[657], false);
_ = M_fx.burst_22(J.Get(J.Get(l_127, N.m, ref S[658]), N.position, ref S[659]), J.O(L14, 50d, (J.Eq(kind_125, (Val)("ember")) ? 16752704d : 12099824d), 12d, 0.7d, 0.8d));
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(G_126, N.hitStop, ref S[660], 0.05d);
}
}
return (Val)(true);
}
if (J.Eq(J.Get(self, N.mode, ref S[661]), (Val)("pry"))) { return J.M(self, N.pryWith, ref S[662], kind_125);
}
return (Val)(false);
}
public static Val AllHands_31_swing(Val self, Val dt_129, Val input_130) { Val G_131 = J.Get(self, N.G, ref S[663]);
Val pl_132 = J.Get(G_131, N.player, ref S[664]);
if (!J.Eq(J.Get(self, N.mode, ref S[665]), (Val)("run"))) { if (J.Eq(J.Get(G_131, N.hang, ref S[666]), self)) { _ = J.Set(G_131, N.hang, ref S[667], Val.Null);
}
return default(Val);
}
_ = J.Set(self, N.t, ref S[669], J.Add(J.Get(self, N.t, ref S[668]), dt_129));
_ = J.Set(self, N.sp, ref S[672], J.Add(J.Get(self, N.sp, ref S[670]), (Val)((((38d - J.N(J.Get(self, N.sp, ref S[671]))) * J.N(dt_129)) * 0.7d))));
_ = J.Set(self, N.s, ref S[675], J.Add(J.Get(self, N.s, ref S[673]), (Val)((J.N(J.Get(self, N.sp, ref S[674])) * J.N(dt_129)))));
_ = J.Set(self, N.vx, ref S[679], J.Add(J.Get(self, N.vx, ref S[676]), (Val)(((((J.T(out double t82, J.Gn(input_130, N.moveX, ref S[677])) ? t82 : 0d) * 15d) - J.N(J.Get(self, N.vx, ref S[678]))) * Lib.Min(1d, (J.N(dt_129) * 6d))))));
_ = J.Set(self, N.x, ref S[682], clamp_24((Val)((J.Xn(self, ref S[680]) + (J.N(J.Get(self, N.vx, ref S[681])) * J.N(dt_129)))), (-7.2d), 7.2d));
if (((J.Yn(self, ref S[684]) <= 0d) && J.T(J.Get(J.Get(input_130, N.pressed, ref S[685]), N.jump, ref S[686])))) { _ = J.Set(self, N.vy, ref S[687], 17d);
_ = M_audio.sfx_20((Val)("jump"), default(Val));
_ = M_input.rumble_8(0.3d, 0.2d, 80d);
}
_ = J.Set(self, N.vy, ref S[693], (J.N(J.Get(self, N.vy, ref S[688])) - (((J.T(J.Get(J.Get(input_130, N.held, ref S[689]), N.jump, ref S[690])) && (J.N(J.Get(self, N.vy, ref S[692])) > 0d)) ? 26d : 44d) * J.N(dt_129))));
bool air_133 = (J.Yn(self, ref S[695]) > 0d);
_ = J.Set(self, N.y, ref S[698], Lib.Max(0d, (J.Yn(self, ref S[696]) + (J.N(J.Get(self, N.vy, ref S[697])) * J.N(dt_129)))));
if (!J.T(J.Y(self, ref S[699]))) { if (air_133) { _ = M_audio.sfx_20((Val)("land"), default(Val));
}
_ = J.Set(self, N.vy, ref S[700], 0d);
}
_ = J.Set(self, N.f, ref S[703], J.Add(J.Get(self, N.f, ref S[701]), (Val)(((J.N(dt_129) * J.N(J.Get(self, N.sp, ref S[702]))) * 0.34d))));
{ Arr t83 = J.It(J.Get(self, N.lumps, ref S[704])); for (int it83 = 0; it83 < t83.n; it83++) { Val l_141 = t83.a[it83];
{ if (J.T(J.Get(l_141, N.gone, ref S[705]))) { continue;
}
_ = J.Set(l_141, N.s, ref S[708], (J.N(J.Get(l_141, N.s, ref S[706])) - (J.N(J.Get(l_141, N.v, ref S[707])) * J.N(dt_129))));
double d_142 = (J.N(J.Get(l_141, N.s, ref S[709])) - J.N(J.Get(self, N.s, ref S[710])));
_ = J.M(self, N.spot, ref S[711], J.Get(J.Get(l_141, N.m, ref S[712]), N.position, ref S[713]), J.Get(l_141, N.s, ref S[714]), J.X(l_141, ref S[715]), (J.T(J.Get(l_141, N.ridge, ref S[716])) ? 0d : 1.4d));
if (!J.T(J.Get(l_141, N.ridge, ref S[717]))) { _ = J.Set(J.Tmp(out Val t84, J.Get(J.Get(l_141, N.m, ref S[718]), N.rotation, ref S[719])), N.x, ref S[721], (J.Xn(t84, ref S[720]) + (J.N(dt_129) * 6d)));
}
if (((Math.Abs(d_142) < 2d) && (J.T(J.Get(l_141, N.ridge, ref S[722])) ? (J.Yn(self, ref S[724]) < 1.5d) : ((Math.Abs((J.Xn(l_141, ref S[727]) - J.Xn(self, ref S[728]))) < 2.7d) && (J.Yn(self, ref S[730]) < 3d))))) { _ = J.Set(l_141, N.gone, ref S[731], true);
if (!J.T(J.Get(l_141, N.ridge, ref S[732]))) { _ = J.Set(J.Get(l_141, N.m, ref S[734]), N.visible, ref S[735], false);
}
if ((!J.T(J.Get(G_131, N.peace, ref S[736])) && J.T(J.M(pl_132, N.hurt, ref S[737], J.Get(J.Get(l_141, N.m, ref S[738]), N.position, ref S[739]), G_131)))) { _ = J.Set(self, N.sp, ref S[740], 16d);
_ = J.M(G_131, N.shake, ref S[741], 0.6d);
_ = M_fx.burst_22(J.Get(J.Get(l_141, N.m, ref S[742]), N.position, ref S[743]), J.O(L14, 40d, 9075384d, 9d, 0.6d, 0.7d));
}
}
} } }
Val S_134 = J.Get(self, N.hare, ref S[744]);
Val p_135 = J.M(J.M(self, N.spot, ref S[745], v_22, J.Get(self, N.s, ref S[746]), J.X(self, ref S[747]), J.Y(self, ref S[748])), N.clone, ref S[749]);
double up_136 = Lib.Atan2((J.Yn(J.Get(self, N.lz, ref S[750]), ref S[751]) - J.Yn(J.Get(self, N.la, ref S[752]), ref S[753])), 750d);
double gait_137 = Lib.Sin(J.N(J.Get(self, N.f, ref S[754])));
_ = J.M(J.Get(J.Get(S_134, N.g, ref S[755]), N.position, ref S[756]), N.copy, ref S[757], p_135);
_ = J.M(J.Get(J.Get(S_134, N.g, ref S[758]), N.rotation, ref S[759]), N.set, ref S[760], 0d, (Math.PI - (J.N(J.Get(self, N.vx, ref S[761])) * 0.012d)), 0d);
_ = J.M(J.Get(J.Get(S_134, N.g, ref S[762]), N.scale, ref S[763]), N.setScalar, ref S[764], 1.9d);
_ = J.Set(J.Get(J.Get(S_134, N.body, ref S[767]), N.position, ref S[768]), N.y, ref S[769], (1d + (Math.Abs(gait_137) * 0.5d)));
_ = J.M(J.Get(J.Get(S_134, N.body, ref S[770]), N.rotation, ref S[771]), N.set, ref S[772], ((-up_136) - ((J.Yn(self, ref S[774]) > 0d) ? clamp_24((Val)((J.N(J.Get(self, N.vy, ref S[775])) * 0.02d)), (-0.4d), 0.4d) : (gait_137 * 0.16d))), 0d, ((-J.N(J.Get(self, N.vx, ref S[776]))) * 0.018d));
_ = J.M(J.Get(S_134, N.legs, ref S[777]), N.forEach, ref S[778], J.F2((_33, l_143, i_144) => { _ = J.Set(J.Get(l_143, N.rotation, ref S[783]), N.x, ref S[784], ((J.Yn(self, ref S[781]) > 0d) ? ((J.N(i_144) < 2d) ? (-1d) : 1d) : (Lib.Sin(J.N(J.Add(J.Get(self, N.f, ref S[782]), (Val)(((J.N(i_144) < 2d) ? 0d : 2.4d))))) * 1.1d)));
return default(Val);
}));
_ = J.M(J.Get(S_134, N.ears, ref S[785]), N.forEach, ref S[786], J.F2((_34, e_145, i_146) => { _ = J.Set(J.Get(e_145, N.rotation, ref S[789]), N.x, ref S[790], ((-0.7d) - (Lib.Sin(J.N(J.Add(J.Get(self, N.f, ref S[788]), i_146))) * 0.2d)));
return default(Val);
}));
_ = J.Set(J.Tmp(out Val t89, J.M(J.Get(pl_132, N.pos, ref S[791]), N.copy, ref S[792], p_135)), N.y, ref S[794], (J.Yn(t89, ref S[793]) + (3.5d + (Math.Abs(gait_137) * 0.9d))));
_ = J.M(J.Get(pl_132, N.vel, ref S[795]), N.set, ref S[796], 0d, 0d, 0d);
_ = J.Set(pl_132, N.yaw, ref S[797], Math.PI);
_ = J.M(J.M(J.Get(pl_132, N.lastSafe, ref S[798]), N.copy, ref S[799], J.Get(J.Get(G_131, N.giant, ref S[800]), N.c, ref S[801])), N.add, ref S[802], J.M(w_23, N.set, ref S[803], 0d, 1d, 22d));
_ = J.M(pl_132, N.ridePose, ref S[804], dt_129, G_131, 0d, up_136);
_ = J.Set(pl_132, N.grounded, ref S[805], false);
_ = J.Set(pl_132, N.standingOn, ref S[806], Val.Null);
Val c_138 = (J.T(out Val t90, (J.NN(out Val t91, J.Get(G_131, N.camView, ref S[807])) ? J.Get(t91, N.pos, ref S[808]) : default(Val))) ? t90 : (Val)new Three.Vector3());
Val a_139 = (J.T(out Val t92, (J.NN(out Val t93, J.Get(G_131, N.camView, ref S[809])) ? J.Get(t93, N.at, ref S[810]) : default(Val))) ? t92 : (Val)new Three.Vector3());
double e_140 = (J.T(J.Get(self, N.cut, ref S[811])) ? 1d : Lib.Min(1d, (J.N(dt_129) * 7d)));
_ = J.Set(self, N.cut, ref S[812], 0d);
_ = J.M(J.M(w_23, N.copy, ref S[813], p_135), N.add, ref S[814], (Val)new Three.Vector3(((-J.Xn(self, ref S[815])) * 0.35d), (7.6d - (J.Yn(self, ref S[816]) * 0.4d)), 14d));
_ = J.M(c_138, N.lerp, ref S[817], w_23, e_140);
_ = J.M(J.M(w_23, N.copy, ref S[818], p_135), N.add, ref S[819], (Val)new Three.Vector3(((-J.Xn(self, ref S[820])) * 0.3d), (4d - (J.Yn(self, ref S[821]) * 0.3d)), (-20d)));
_ = J.M(a_139, N.lerp, ref S[822], w_23, e_140);
_ = J.Set(G_131, N.camView, ref S[824], J.O(L16, c_138, a_139, (58d + ((J.N(J.Get(self, N.sp, ref S[823])) - 34d) * 0.6d))));
{ double i_147 = 0d;
for (; (i_147 < 2d); i_147++) { { if ((Lib.Random() < (J.N(dt_129) * 40d))) { _ = M_fx.spawn_19(J.M(v_22, N.set, ref S[825], (J.Xn(p_135, ref S[826]) + ((Lib.Random() - 0.5d) * 30d)), (J.Yn(p_135, ref S[827]) + ((Lib.Random() - 0.3d) * 18d)), (J.Zn(p_135, ref S[828]) - 40d)), J.O(L17, 0d, 0d, 30d), J.O(L18, 16760944d, 1.6d, 0.4d, 0d));
}
} } }
if ((J.N(J.Get(self, N.s, ref S[830])) > RUN_27)) { _ = J.Set(J.Get(self, N.road, ref S[832]), N.visible, ref S[833], false);
_ = J.Set(J.Get(S_134, N.g, ref S[835]), N.visible, ref S[836], false);
_ = J.Set(J.Get(J.At(J.Get(J.Get(G_131, N.giant, ref S[840]), N.arms, ref S[841]), 1d), N.g, ref S[842]), N.visible, ref S[843], true);
_ = J.Set(G_131, N.hang, ref S[844], Val.Null);
_ = J.Set(G_131, N.camView, ref S[845], Val.Null);
_ = J.M(J.Get(G_131, N.player, ref S[846]), N.teleport, ref S[847], J.M(J.M(J.Get(J.Get(J.Get(G_131, N.giant, ref S[848]), N.hd, ref S[849]), N.position, ref S[850]), N.clone, ref S[851]), N.add, ref S[852], (Val)new Three.Vector3(0d, 13d, 14d)), 0d);
Val x_148 = J.Get(J.Get(G_131, N.giant, ref S[853]), N.c, ref S[854]);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[855], pl_132, 0d, 14d, 21d);
_ = J.Set(pl_132, N.flingV, ref S[856], 21d);
_ = J.Set(pl_132, N.yaw, ref S[857], 0d);
_ = J.Set(pl_132, N.iframes, ref S[858], 2.5d);
_ = J.M(G_131, N.turnCamera, ref S[859], 0d, 0.2d);
_ = J.M(G_131, N.snapCamera, ref S[860]);
_ = J.M(self, N.won, ref S[861], J.Get(J.Get(J.Get(G_131, N.giant, ref S[862]), N.hd, ref S[863]), N.position, ref S[864]));
}
return default(Val);
}
public static Val AllHands_31_grip(Val self) { Val G_149 = J.Get(self, N.G, ref S[865]);
Val B_150 = J.Get(G_149, N.giant, ref S[866]);
Val a_151 = J.At(J.Get(B_150, N.arms, ref S[867]), 0d);
Val c_152 = J.Get(B_150, N.c, ref S[868]);
_ = J.Set(self, N.mode, ref S[869], "take");
_ = J.Set(self, N.t, ref S[870], 0d);
_ = J.M(J.Get(self, N.D, ref S[871]), N.to, ref S[872], 6d);
_ = J.Set(self, N.said, ref S[873], (Val)J.O0());
{ Arr t97 = J.It(J.Get(B_150, N.arms, ref S[874])); for (int it97 = 0; it97 < t97.n; it97++) { Val q_153 = t97.a[it97];
{ _ = J.M(q_153, N.release, ref S[875], true);
} } }
_ = J.M(a_151, N.set, ref S[876], "grip");
_ = J.Set(a_151, N.open, ref S[877], J.A(0d, 0d, 0d, 0d, 0d));
_ = J.M(J.Get(a_151, N.pos, ref S[878]), N.set, ref S[879], (J.Xn(c_152, ref S[880]) + 34d), (J.Yn(c_152, ref S[881]) + 30d), (J.Zn(c_152, ref S[882]) + 62d));
_ = J.Set(self, N.sp0, ref S[888], (Val)new Three.Vector3((J.Xn(c_152, ref S[883]) + 9d), J.Add(J.M(B_150, N.floor, ref S[884], (J.Xn(c_152, ref S[885]) + 9d), (J.Zn(c_152, ref S[886]) - 3d)), (Val)(4.6d)), (J.Zn(c_152, ref S[887]) - 3d)));
_ = J.Set(self, N.i, ref S[889], 0d);
_ = J.Set(self, N.hits, ref S[890], 0d);
_ = J.Set(self, N.dropT, ref S[891], 3d);
_ = J.Set(J.Get(G_149, N.player, ref S[893]), N.frozen, ref S[894], true);
_ = J.M(J.Get(G_149, N.ui, ref S[895]), N.showHud, ref S[896], false);
_ = J.Set(J.Get(J.Get(self, N.D, ref S[899]), N.fleet, ref S[900]), N.took, ref S[901], 0d);
_ = J.Set(J.Get(J.Get(self, N.D, ref S[905]), N.fleet, ref S[906]), N.hand, ref S[907], J.Get(a_151, N.pos, ref S[904]));
_ = J.Set(G_149, N.camView, ref S[914], J.O(L16, (Val)new Three.Vector3((J.Xn(c_152, ref S[908]) - 22d), (J.Yn(c_152, ref S[909]) + 12d), (J.Zn(c_152, ref S[910]) + 14d)), (Val)new Three.Vector3((J.Xn(c_152, ref S[911]) + 24d), (J.Yn(c_152, ref S[912]) + 20d), (J.Zn(c_152, ref S[913]) + 50d)), 60d));
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val AllHands_31_takeStep(Val self, Val dt_154) { Val G_155 = default(Val);
G_155 = J.Get(self, N.G, ref S[915]);
Val B_156 = J.Get(G_155, N.giant, ref S[916]);
Val a_157 = J.At(J.Get(B_156, N.arms, ref S[917]), 0d);
Val t_158 = J.Get(self, N.t, ref S[918]);
Val F_159 = J.Get(J.Get(self, N.D, ref S[919]), N.fleet, ref S[920]);
if (!J.Eq(J.Get(a_157, N.mode, ref S[921]), (Val)("grip"))) { _ = J.M(a_157, N.set, ref S[922], "grip");
_ = J.Set(a_157, N.open, ref S[923], J.A(0d, 0d, 0d, 0d, 0d));
}
Val once_160(string k_161, Val f_162) { if (!J.T(J.GetK(J.Get(self, N.said, ref S[924]), k_161))) { _ = J.SetK(J.Get(self, N.said, ref S[926]), k_161, 1d);
_ = J.C(f_162);
}
return default(Val);
}
if ((J.N(t_158) > 0.5d)) { _ = once_160("a", J.F0((_38) => J.M(J.Get(G_155, N.ui, ref S[927]), N.call, ref S[928], "Orrin", "She's got them! She's got a third of the... Bram! BRAM!", 3.5d)));
}
if ((J.N(t_158) > 1d)) { _ = J.Set(F_159, N.took, ref S[930], Lib.Min(1d, (J.Gn(F_159, N.took, ref S[929]) + (J.N(dt_154) * 0.45d))));
}
_ = J.Set(a_157, N.want, ref S[931], ((J.N(t_158) < 2d) ? 0d : 1d));
if ((J.N(t_158) > 3.2d)) { _ = once_160("b", J.F0((_39) => { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_155, N.shake, ref S[932], 1d);
_ = M_input.rumble_8(1d, 1d, 700d);
_ = J.M(J.Get(G_155, N.ui, ref S[933]), N.call, ref S[934], "Bram", "It's all right! We're all right! It's only dark!", 3d);
return default(Val);
}));
}
if ((J.N(t_158) > 3.4d)) { _ = J.M(a_157, N.to, ref S[935], J.X(J.Get(self, N.sp0, ref S[936]), ref S[937]), J.Y(J.Get(self, N.sp0, ref S[938]), ref S[939]), J.Z(J.Get(self, N.sp0, ref S[940]), ref S[941]), Lib.Min(1d, (J.N(dt_154) * 1.8d)));
_ = J.M(J.Get(J.Get(G_155, N.camView, ref S[942]), N.at, ref S[943]), N.lerp, ref S[944], J.Get(a_157, N.pos, ref S[945]), (J.N(dt_154) * 2d));
}
if ((J.N(t_158) > 6.6d)) { _ = J.M(J.Get(a_157, N.pos, ref S[946]), N.copy, ref S[947], J.Get(self, N.sp0, ref S[948]));
_ = J.Set(self, N.mode, ref S[949], "pry");
_ = J.Set(self, N.t, ref S[950], 0d);
_ = J.Set(G_155, N.camView, ref S[951], Val.Null);
_ = J.Set(J.Get(G_155, N.player, ref S[953]), N.frozen, ref S[954], false);
Val p_163 = J.Get(G_155, N.player, ref S[955]);
_ = J.M(p_163, N.teleport, ref S[956], (Val)new Three.Vector3((J.Xn(J.Get(B_156, N.c, ref S[957]), ref S[958]) + 8d), J.Add(J.M(B_156, N.floor, ref S[959], (J.Xn(J.Get(B_156, N.c, ref S[960]), ref S[961]) + 8d), (J.Zn(J.Get(B_156, N.c, ref S[962]), ref S[963]) + 27d)), (Val)(0.1d)), (J.Zn(J.Get(B_156, N.c, ref S[964]), ref S[965]) + 27d)), Math.PI);
_ = J.M(G_155, N.turnCamera, ref S[966], 0d, 0.15d);
_ = J.M(G_155, N.snapCamera, ref S[967]);
_ = J.M(J.Get(G_155, N.ui, ref S[968]), N.showHud, ref S[969], true);
_ = J.M(J.Get(G_155, N.ui, ref S[970]), N.objective, ref S[971], "Climb her hand, and pry it open one finger at a time", 10d);
_ = J.M(J.Get(G_155, N.ui, ref S[972]), N.hint, ref S[973], "Each finger glows. Use the wisp of that color, standing next to it.", 8d);
_ = J.Set(J.Get(self, N.slab, ref S[975]), N.visible, ref S[976], true);
_ = J.M(J.Get(J.Get(self, N.slab, ref S[977]), N.position, ref S[978]), N.set, ref S[979], J.X(J.Get(self, N.sp0, ref S[980]), ref S[981]), (J.Yn(J.Get(self, N.sp0, ref S[982]), ref S[983]) - 1.5d), (J.Zn(J.Get(self, N.sp0, ref S[984]), ref S[985]) + 13.4d));
_ = J.Set(J.Get(J.Get(self, N.slab, ref S[988]), N.rotation, ref S[989]), N.x, ref S[990], 0.42d);
}
return default(Val);
}
public static Val AllHands_31_knuckle(Val self, Val i_164) { Val a_165 = J.At(J.Get(J.Get(J.Get(self, N.G, ref S[991]), N.giant, ref S[992]), N.arms, ref S[993]), 0d);
return ((J.N(i_164) < 4d) ? J.M(J.M(J.Get(J.GetK(J.Get(a_165, N.f, ref S[994]), i_164), N.a, ref S[995]), N.getWorldPosition, ref S[996], (Val)new Three.Vector3()), N.setY, ref S[997], (J.Yn(J.Get(a_165, N.pos, ref S[998]), ref S[999]) + 1.6d)) : J.M(J.M(J.Get(J.Get(a_165, N.th, ref S[1000]), N.a, ref S[1001]), N.getWorldPosition, ref S[1002], (Val)new Three.Vector3()), N.setY, ref S[1003], (J.Yn(J.Get(a_165, N.pos, ref S[1004]), ref S[1005]) + 1.6d)));
}
public static Val AllHands_31_pryWith(Val self, Val kind_166) { Val G_167 = J.Get(self, N.G, ref S[1006]);
Val p_168 = J.Get(J.Get(G_167, N.player, ref S[1007]), N.pos, ref S[1008]);
Val a_169 = J.At(J.Get(J.Get(G_167, N.giant, ref S[1009]), N.arms, ref S[1010]), 0d);
if ((J.N(J.Get(self, N.i, ref S[1012])) > 3d)) { return (Val)(false);
}
Val t105 = J.GetK(PRY_28, J.Get(self, N.i, ref S[1013]));
Val k_170 = J.At(t105, 0d);
Val f_171 = J.At(t105, 1d);
Val q_172 = J.M(self, N.knuckle, ref S[1014], f_171);
if (((J.N(J.M(p_168, N.distanceTo, ref S[1016], q_172)) > 5.4d) || (J.Yn(p_168, ref S[1020]) < J.Yn(J.Get(a_169, N.pos, ref S[1021]), ref S[1022])))) { return (Val)(false);
}
if (!J.Eq(k_170, kind_166)) { _ = J.M(J.Get(G_167, N.ui, ref S[1023]), N.hint, ref S[1024], string.Concat("That finger glows ", J.S(J.GetK(J.O(L19, "pale: Gale", "orange: Ember", "blue: Tide", "green: Terra"), k_170)), "'s color."), 3d);
return (Val)(false);
}
_ = (J.N(J.Set(self, N.hits, ref S[1026], J.N(J.Get(self, N.hits, ref S[1025])) + 1d)) - 1d);
_ = M_audio.sfx_20(J.GetK(J.O(L19, "gust", "burn", "splash", "terra"), k_170), default(Val));
_ = M_fx.burst_22(q_172, J.O(L14, 60d, J.At(J.GetK(PRY_28, J.Get(self, N.i, ref S[1027])), 2d), 10d, 0.7d, 0.7d));
_ = J.M(J.Get(G_167, N.player, ref S[1028]), N.oneShot, ref S[1029], "Interact", 0.5d);
_ = J.M(G_167, N.shake, ref S[1030], 0.4d);
_ = M_input.rumble_8(0.7d, 0.6d, 200d);
_ = J.Set(a_169, N.shake, ref S[1031], 1.4d);
if ((J.N(J.Get(self, N.hits, ref S[1033])) < 2d)) { return (Val)(true);
}
_ = J.Set(self, N.hits, ref S[1034], 0d);
_ = J.M(self, N.loose, ref S[1035], f_171);
return (Val)(true);
}
public static Val AllHands_31_loose(Val self, Val f_173) { Val G_174 = J.Get(self, N.G, ref S[1036]);
Val a_175 = J.At(J.Get(J.Get(G_174, N.giant, ref S[1037]), N.arms, ref S[1038]), 0d);
_ = (J.T(out Val t106, J.Get(a_175, N.openTo, ref S[1039])) ? t106 : (Val)J.Set(a_175, N.openTo, ref S[1040], J.A(0d, 0d, 0d, 0d, 0d)));
_ = J.SetK(J.Get(a_175, N.openTo, ref S[1042]), f_173, 0.62d);
_ = (J.N(J.Set(self, N.i, ref S[1044], J.N(J.Get(self, N.i, ref S[1043])) + 1d)) - 1d);
_ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_174, N.hitStop, ref S[1045], 0.12d);
_ = J.M(G_174, N.shake, ref S[1046], 0.8d);
_ = J.Set(self, N.dropT, ref S[1047], 1.2d);
Val q_176 = J.M(self, N.knuckle, ref S[1048], f_173);
{ double i_178 = 0d;
for (; (i_178 < 5d); i_178++) { { _ = M_fx.burst_22(J.M(J.M(v_22, N.copy, ref S[1049], q_176), N.add, ref S[1050], J.M(w_23, N.set, ref S[1051], 0d, (-1d), (3d + i_178))), J.O(L20, 14d, 16762976d, 9d, 1.6d, 0.8d, 6d));
} } }
Val L_177 = J.At(J.A(J.A("Bram", "I can see something! Is that you?", 3d), J.A("Agnes", "Keep going! We can hear you!", 3d), J.A("Dot", "Bram? Bram, say something.", 3.4d), J.A("Ember", "I can't hear them. I can't hear any of them. HURRY!", 3.6d)), (J.N(J.Get(self, N.i, ref S[1052])) - 1d));
if (J.T(L_177)) { _ = J.M(J.Get(G_174, N.ui, ref S[1053]), N.call, ref S[1054], J.At(L_177, 0d), J.At(L_177, 1d), J.At(L_177, 2d));
}
_ = J.M(J.Get(G_174, N.ui, ref S[1055]), N.objective, ref S[1056], ((J.N(J.Get(self, N.i, ref S[1058])) < 4d) ? string.Concat("Pry her hand open &nbsp; ", J.S(J.Get(self, N.i, ref S[1059])), " / 5") : "Now the thumb. Ground pound it!"), 9d);
return default(Val);
}
public static Val AllHands_31_pound(Val self, Val p_179, Val r_180) { Val G_181 = J.Get(self, N.G, ref S[1060]);
if ((!J.Eq(J.Get(self, N.mode, ref S[1061]), (Val)("pry")) || !J.Eq(J.Get(self, N.i, ref S[1062]), (Val)(4d)))) { return default(Val);
}
Val q_182 = J.M(self, N.knuckle, ref S[1063], 4d);
Val a_183 = J.At(J.Get(J.Get(G_181, N.giant, ref S[1064]), N.arms, ref S[1065]), 0d);
if (((Lib.Hypot((J.Xn(p_179, ref S[1070]) - J.Xn(q_182, ref S[1071])), (J.Zn(p_179, ref S[1072]) - J.Zn(q_182, ref S[1073]))) > J.N(J.Add((Val)(4.5d), r_180))) || (J.Yn(p_179, ref S[1077]) < (J.Yn(J.Get(a_183, N.pos, ref S[1078]), ref S[1079]) - 1d)))) { return default(Val);
}
_ = (J.N(J.Set(self, N.hits, ref S[1081], J.N(J.Get(self, N.hits, ref S[1080])) + 1d)) - 1d);
_ = J.Set(a_183, N.shake, ref S[1082], 1.6d);
_ = J.M(G_181, N.shake, ref S[1083], 0.8d);
if ((J.N(J.Get(self, N.hits, ref S[1085])) < 2d)) { _ = M_audio.sfx_20((Val)("growl"), default(Val));
_ = J.M(J.Get(G_181, N.ui, ref S[1086]), N.hint, ref S[1087], "Again!", 2d);
return default(Val);
}
_ = J.Set(a_183, N.openTo, ref S[1088], J.A(0.95d, 1d, 1d, 0.95d, 1d));
_ = J.Set(self, N.i, ref S[1089], 5d);
_ = J.Set(self, N.mode, ref S[1090], "out");
_ = J.Set(self, N.t, ref S[1091], 0d);
_ = J.Set(self, N.said, ref S[1092], (Val)J.O0());
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_181, N.hitStop, ref S[1093], 0.25d);
_ = J.M(G_181, N.slowMo, ref S[1094], 0.8d);
_ = J.M(G_181, N.shake, ref S[1095], 1d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(J.Get(G_181, N.ui, ref S[1096]), N.flash, ref S[1097], 0.5d, "#ffe6a8");
_ = M_fx.burst_22(J.Get(a_183, N.pos, ref S[1098]), J.O(L20, 200d, 16762976d, 18d, 1.6d, 1d, 6d));
Val pl_184 = J.Get(G_181, N.player, ref S[1099]);
_ = J.M((Val)M_land.Land_6, N.fling, ref S[1100], pl_184, (-7d), 15d, 9d);
_ = J.Set(pl_184, N.iframes, ref S[1101], 2d);
_ = J.Set(J.Get(self, N.slab, ref S[1103]), N.visible, ref S[1104], false);
return default(Val);
}
public static Val AllHands_31_outStep(Val self, Val dt_185) { Val G_186 = default(Val);
G_186 = J.Get(self, N.G, ref S[1105]);
Val a_187 = J.At(J.Get(J.Get(G_186, N.giant, ref S[1106]), N.arms, ref S[1107]), 0d);
Val t_188 = J.Get(self, N.t, ref S[1108]);
Val F_189 = J.Get(J.Get(self, N.D, ref S[1109]), N.fleet, ref S[1110]);
Val once_190(string k_191, Val f_192) { if (!J.T(J.GetK(J.Get(self, N.said, ref S[1111]), k_191))) { _ = J.SetK(J.Get(self, N.said, ref S[1113]), k_191, 1d);
_ = J.C(f_192);
}
return default(Val);
}
_ = J.Set(F_189, N.took, ref S[1115], Lib.Max(0d, (J.Gn(F_189, N.took, ref S[1114]) - (J.N(dt_185) * 0.4d))));
if ((J.N(t_188) > 0.8d)) { if (J.Eq(J.Get(a_187, N.mode, ref S[1116]), (Val)("grip"))) { _ = J.Set(a_187, N.open, ref S[1117], Val.Null);
_ = J.Set(a_187, N.openTo, ref S[1118], Val.Null);
_ = J.M(a_187, N.release, ref S[1119], true);
}
}
if ((J.N(t_188) > 1.2d)) { _ = once_190("loft", J.F0((_46) => { Val o_193 = J.Get(J.Get(G_186, N.ray, ref S[1120]), N.obj, ref S[1121]);
_ = J.Set(o_193, N.visible, ref S[1122], true);
_ = J.Set(J.Get(o_193, N.userData, ref S[1124]), N.level, ref S[1125], "shell");
_ = M_levels.placeNew_13(o_193);
return default(Val);
}));
}
if (((J.N(t_188) > 1.2d) && (J.N(t_188) < 5d))) { Val o_194 = J.Get(J.Get(G_186, N.ray, ref S[1126]), N.obj, ref S[1127]);
double k_195 = ((J.N(t_188) - 1.2d) / 3.8d);
Val c_196 = J.Get(J.Get(G_186, N.giant, ref S[1128]), N.c, ref S[1129]);
_ = J.M(J.Get(o_194, N.position, ref S[1130]), N.set, ref S[1131], ((J.Xn(c_196, ref S[1132]) - 60d) + (k_195 * 130d)), ((J.Yn(c_196, ref S[1133]) + 14d) + (Lib.Sin((k_195 * 3.14d)) * (-4d))), (J.Zn(c_196, ref S[1134]) + 34d));
_ = J.M(J.Get(o_194, N.rotation, ref S[1135]), N.set, ref S[1136], 0d, (Math.PI / 2d), 0d);
_ = J.M(J.Get(G_186, N.ray, ref S[1137]), N.flap, ref S[1138], dt_185, 1.4d);
} else if ((J.N(t_188) > 5d)) { _ = once_190("gone", J.F0((_47) => { _ = J.Set(J.Get(J.Get(G_186, N.ray, ref S[1141]), N.obj, ref S[1142]), N.visible, ref S[1143], false);
_ = J.Set(J.Get(J.Get(J.Get(G_186, N.ray, ref S[1147]), N.obj, ref S[1148]), N.userData, ref S[1149]), N.level, ref S[1150], Val.Null);
_ = J.Set(J.Get(J.Get(J.Get(G_186, N.ray, ref S[1154]), N.obj, ref S[1155]), N.userData, ref S[1156]), N.global, ref S[1157], true);
_ = M_levels.placeNew_13(J.Get(J.Get(G_186, N.ray, ref S[1158]), N.obj, ref S[1159]));
return default(Val);
}));
}

if ((J.N(t_188) > 2.6d)) { _ = once_190("hush", J.F0((_48) => J.M(J.Get(G_186, N.ui, ref S[1160]), N.call, ref S[1161], "Dot", "Bram?", 1.8d)));
}
if ((J.N(t_188) > 5d)) { _ = once_190("bram", J.F0((_49) => { _ = J.M(J.Get(G_186, N.ui, ref S[1162]), N.call, ref S[1163], "Bram", "I don't like it out here. I don't like it out here at all.", 4d);
_ = M_fx.burst_22(J.M(J.M(v_22, N.copy, ref S[1164], J.Get(self, N.sp0, ref S[1165])), N.add, ref S[1166], J.M(w_23, N.set, ref S[1167], (-6d), 3d, 9d)), J.O(L14, 20d, 16765056d, 3d, 1.6d, 0.6d));
return default(Val);
}));
}
if ((J.N(t_188) > 9.4d)) { _ = J.M(J.Get(self, N.D, ref S[1168]), N.begin, ref S[1169], 7d);
}
return default(Val);
}
public static Val AllHands_31_rainStep(Val self, Val dt_197) { Val G_198 = J.Get(self, N.G, ref S[1170]);
Val p_199 = J.Get(J.Get(G_198, N.player, ref S[1171]), N.pos, ref S[1172]);
Val a_200 = J.At(J.Get(J.Get(G_198, N.giant, ref S[1173]), N.arms, ref S[1174]), 0d);
if ((((J.Yn(p_199, ref S[1178]) > J.Yn(J.Get(a_200, N.pos, ref S[1179]), ref S[1180])) && (J.Set(self, N.dropT, ref S[1186], (J.Gn(self, N.dropT, ref S[1184]) - (J.N(dt_197) * (J.T(J.Get(G_198, N.peace, ref S[1185])) ? 0d : 1d)))) <= 0d)) && !J.T(J.Len(J.Get(self, N.rain, ref S[1187]))))) { _ = J.Set(self, N.dropT, ref S[1190], (2.6d + ((J.T(out double t114, J.Gn(J.Get(self, N.D, ref S[1188]), N.faints, ref S[1189])) ? t114 : 0d) * 0.4d)));
Val m_201 = (Val)new Three.Mesh(J.Get(J.Get(G_198, N.giant, ref S[1191]), N.lumpGeo, ref S[1192]), J.Get(J.Get(G_198, N.giant, ref S[1193]), N.skin, ref S[1194]));
_ = J.Set(J.Get(m_201, N.userData, ref S[1196]), N.level, ref S[1197], "shell");
_ = J.Set(J.Get(m_201, N.userData, ref S[1199]), N.crisp, ref S[1200], true);
_ = J.M(J.Get(m_201, N.scale, ref S[1201]), N.setScalar, ref S[1202], 1.5d);
_ = J.M(J.Get(m_201, N.position, ref S[1203]), N.set, ref S[1204], J.X(p_199, ref S[1205]), (J.Yn(p_199, ref S[1206]) + 26d), J.Z(p_199, ref S[1207]));
_ = J.M(J.Get(G_198, N.scene, ref S[1208]), N.add, ref S[1209], m_201);
_ = M_levels.placeNew_13(m_201);
_ = J.M(J.Get(self, N.rain, ref S[1210]), N.push, ref S[1211], J.O(L21, m_201, J.X(p_199, ref S[1212]), J.Z(p_199, ref S[1213]), J.Y(p_199, ref S[1214]), 0d));
}
_ = J.Set(J.Get(self, N.shade, ref S[1218]), N.visible, ref S[1219], (J.Len(J.Get(self, N.rain, ref S[1217])) > 0d));
{ double i_202 = (J.Len(J.Get(self, N.rain, ref S[1220])) - 1d);
for (; (i_202 >= 0d); i_202--) { { Val l_203 = J.At(J.Get(self, N.rain, ref S[1221]), i_202);
_ = J.Set(l_203, N.t, ref S[1223], J.Add(J.Get(l_203, N.t, ref S[1222]), dt_197));
if ((J.N(J.Get(l_203, N.t, ref S[1225])) > 0.75d)) { _ = J.Set(J.Tmp(out Val t118, J.Get(J.Get(l_203, N.m, ref S[1226]), N.position, ref S[1227])), N.y, ref S[1229], (J.Yn(t118, ref S[1228]) - (44d * J.N(dt_197))));
}
_ = J.Set(J.Tmp(out Val t119, J.Get(J.Get(l_203, N.m, ref S[1230]), N.rotation, ref S[1231])), N.x, ref S[1233], (J.Xn(t119, ref S[1232]) + (J.N(dt_197) * 5d)));
_ = J.M(J.Get(J.Get(self, N.shade, ref S[1234]), N.position, ref S[1235]), N.set, ref S[1236], J.X(l_203, ref S[1237]), (J.Yn(l_203, ref S[1238]) + 0.12d), J.Z(l_203, ref S[1239]));
_ = J.M(J.Get(J.Get(self, N.shade, ref S[1240]), N.scale, ref S[1241]), N.set, ref S[1242], 2.4d, 1d, 2.4d);
_ = J.Set(J.Get(J.Get(self, N.shade, ref S[1246]), N.material, ref S[1247]), N.opacity, ref S[1248], Lib.Min(0.7d, J.N(J.Get(l_203, N.t, ref S[1245]))));
if ((J.Yn(J.Get(J.Get(l_203, N.m, ref S[1253]), N.position, ref S[1254]), ref S[1255]) < (J.Yn(l_203, ref S[1256]) + 1d))) { _ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(l_203, N.m, ref S[1257]), N.position, ref S[1258]), J.O(L22, 40d, 9075384d, 10d, 0.6d, 0.7d, true));
if (((Lib.Hypot((J.Xn(p_199, ref S[1263]) - J.Xn(l_203, ref S[1264])), (J.Zn(p_199, ref S[1265]) - J.Zn(l_203, ref S[1266]))) < 2.5d) && (Math.Abs((J.Yn(p_199, ref S[1269]) - J.Yn(l_203, ref S[1270]))) < 2d))) { _ = J.M(J.Get(G_198, N.player, ref S[1271]), N.hurt, ref S[1272], J.Get(J.Get(l_203, N.m, ref S[1273]), N.position, ref S[1274]), G_198);
}
_ = J.M(J.Get(G_198, N.scene, ref S[1275]), N.remove, ref S[1276], J.Get(l_203, N.m, ref S[1277]));
_ = J.M(J.Get(self, N.rain, ref S[1278]), N.splice, ref S[1279], i_202, 1d);
}
} } }
return default(Val);
}
public static Val AllHands_31_targets(Val self, Val consider_204, Val fire_205) { Val B_206 = J.Get(J.Get(self, N.G, ref S[1280]), N.giant, ref S[1281]);
if ((((J.Eq(J.Get(self, N.mode, ref S[1282]), (Val)("play")) && (J.Gn(self, N.r, ref S[1283]) == 4d)) && J.T(fire_205)) && J.Eq(J.Get(J.At(J.Get(B_206, N.arms, ref S[1284]), 0d), N.mode, ref S[1285]), (Val)("lured")))) { _ = J.C(consider_204, J.M(J.Get(J.At(J.Get(B_206, N.arms, ref S[1286]), 0d), N.pos, ref S[1287]), N.clone, ref S[1288]), 0.95d);
}
return default(Val);
}
public static Val AllHands_31_fireAt(Val self, Val p_207) { Val G_208 = J.Get(self, N.G, ref S[1289]);
Val a_209 = J.At(J.Get(J.Get(G_208, N.giant, ref S[1290]), N.arms, ref S[1291]), 0d);
if ((((!J.Eq(J.Get(self, N.mode, ref S[1292]), (Val)("play")) || (J.Gn(self, N.r, ref S[1293]) != 4d)) || !J.Eq(J.Get(a_209, N.mode, ref S[1294]), (Val)("lured"))) || (J.N(J.M(p_207, N.distanceTo, ref S[1297], J.Get(a_209, N.pos, ref S[1298]))) > 8d))) { return (Val)(false);
}
_ = J.M(J.Get(G_208, N.giant, ref S[1299]), N.fill, ref S[1300], a_209);
_ = J.Set(self, N.held, ref S[1301], a_209);
_ = J.Set(J.Get(self, N.chain, ref S[1303]), N.visible, ref S[1304], true);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.Set(self, N.t, ref S[1305], 0d);
_ = J.Set(self, N.said, ref S[1306], (Val)J.O0());
_ = J.M(J.Get(G_208, N.ui, ref S[1307]), N.call, ref S[1308], "Brannoch", "Got her. Go.", 2.2d);
_ = J.M(J.Get(G_208, N.ui, ref S[1309]), N.objective, ref S[1310], "Ride the hot air up to her crown", 9d);
return (Val)(true);
}
public static Val AllHands_31_update(Val self, Val dt_210) { _ = J.Set(self, N.t, ref S[1312], J.Add(J.Get(self, N.t, ref S[1311]), dt_210));
Val G_211 = J.Get(self, N.G, ref S[1313]);
Val D_212 = J.Get(self, N.D, ref S[1314]);
Val B_213 = J.Get(G_211, N.giant, ref S[1315]);
Val F_214 = J.Get(D_212, N.fleet, ref S[1316]);
Val p_215 = J.Get(J.Get(G_211, N.player, ref S[1317]), N.pos, ref S[1318]);
Val t_216 = J.Get(self, N.t, ref S[1319]);
_ = J.M(F_214, N.update, ref S[1320], dt_210);
_ = M_audio.setAwake_12(1d);
if (!J.Eq((Val)(Math.Floor((J.N(J.Get(G_211, N.time, ref S[1321])) / 4d))), J.Get(self, N.bar, ref S[1322]))) { _ = J.Set(self, N.bar, ref S[1324], Math.Floor((J.N(J.Get(G_211, N.time, ref S[1323])) / 4d)));
_ = M_audio.setMusic_29(J.At(TUNES_26, (J.N(J.Get(self, N.bar, ref S[1325])) % J.Len(TUNES_26))));
}
_ = J.Set(self, N.gloom, ref S[1329], (J.Eq(J.Get(self, N.mode, ref S[1326]), (Val)("pry")) ? (0.12d + (J.N(J.Get(self, N.i, ref S[1327])) * 0.13d)) : (J.Eq(J.Get(self, N.mode, ref S[1328]), (Val)("take")) ? 0.15d : 0d)));
_ = J.M(J.Get(J.Get(D_212, N.june, ref S[1330]), N.pos, ref S[1331]), N.set, ref S[1332], (J.Xn(J.Get(F_214, N.at, ref S[1333]), ref S[1334]) - 0.6d), J.Get(J.Get(F_214, N.pf, ref S[1335]), N.top, ref S[1336]), (J.Zn(J.Get(F_214, N.at, ref S[1337]), ref S[1338]) - 2.2d));
_ = J.Set(J.Get(J.Get(J.Get(D_212, N.june, ref S[1342]), N.model, ref S[1343]), N.userData, ref S[1344]), N.level, ref S[1345], "shell");
_ = J.Set(J.Get(D_212, N.june, ref S[1347]), N.yaw, ref S[1348], Math.PI);
_ = J.M(J.Get(D_212, N.june, ref S[1349]), N.update, ref S[1350], dt_210, G_211);
{ double i_217 = (J.Len(J.Get(self, N.fly, ref S[1351])) - 1d);
for (; (i_217 >= 0d); i_217--) { { Val f_218 = J.At(J.Get(self, N.fly, ref S[1352]), i_217);
_ = J.Set(f_218, N.t, ref S[1354], J.Add(J.Get(f_218, N.t, ref S[1353]), (Val)((J.N(dt_210) * 0.55d))));
double k_219 = clamp_24(J.Get(f_218, N.t, ref S[1355]), 0d, 1d);
double e_220 = ((k_219 * k_219) * (3d - (2d * k_219)));
_ = J.Set(J.Tmp(out Val t124, J.M(J.Get(J.Get(f_218, N.m, ref S[1356]), N.position, ref S[1357]), N.lerpVectors, ref S[1358], J.Get(f_218, N.a, ref S[1359]), J.Get(F_214, N.at, ref S[1360]), e_220)), N.y, ref S[1362], (J.Yn(t124, ref S[1361]) + (Lib.Sin((k_219 * Math.PI)) * 14d)));
_ = J.Set(J.Tmp(out Val t125, J.Get(J.Get(f_218, N.m, ref S[1363]), N.rotation, ref S[1364])), N.y, ref S[1366], (J.Yn(t125, ref S[1365]) + (J.N(dt_210) * 4d)));
_ = J.M(J.Get(J.Get(f_218, N.m, ref S[1367]), N.scale, ref S[1368]), N.setScalar, ref S[1369], (1.6d - (e_220 * 0.8d)));
if (((k_219 > 0d) && (Lib.Random() < (J.N(dt_210) * 50d)))) { _ = M_fx.spawn_19(J.Get(J.Get(f_218, N.m, ref S[1370]), N.position, ref S[1371]), J.O(L17, 0d, 1d, 0d), J.O(L23, 16767370d, 1d, 0.8d));
}
if ((k_219 == 1d)) { _ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.Get(F_214, N.at, ref S[1372]), J.O(L14, 30d, 16767370d, 7d, 0.8d, 0.7d));
_ = J.M(J.Get(G_211, N.scene, ref S[1373]), N.remove, ref S[1374], J.Get(f_218, N.m, ref S[1375]));
_ = J.M(J.Get(self, N.fly, ref S[1376]), N.splice, ref S[1377], i_217, 1d);
}
} } }
{ Arr t126 = J.It(J.Get(self, N.barrels, ref S[1378])); for (int it126 = 0; it126 < t126.n; it126++) { Val b_221 = t126.a[it126];
{ if ((J.N(J.Get(b_221, N.t, ref S[1380])) < 1d)) { _ = J.Set(b_221, N.t, ref S[1382], J.Add(J.Get(b_221, N.t, ref S[1381]), (Val)((J.N(dt_210) * 1.1d))));
double k_222 = clamp_24(J.Get(b_221, N.t, ref S[1383]), 0d, 1d);
_ = J.Set(J.Get(b_221, N.m, ref S[1387]), N.visible, ref S[1388], (J.N(J.Get(b_221, N.t, ref S[1386])) > 0d));
_ = J.Set(J.Tmp(out Val t128, J.M(J.Get(J.Get(b_221, N.m, ref S[1389]), N.position, ref S[1390]), N.lerpVectors, ref S[1391], J.Get(b_221, N.a, ref S[1392]), (J.T(J.Get(b_221, N.arm, ref S[1393])) ? J.M(v_22, N.copy, ref S[1394], J.Get(J.Get(b_221, N.arm, ref S[1395]), N.pos, ref S[1396])) : J.Get(b_221, N.b, ref S[1397])), k_222)), N.y, ref S[1399], (J.Yn(t128, ref S[1398]) + (Lib.Sin((k_222 * Math.PI)) * 13d)));
_ = J.Set(J.Tmp(out Val t129, J.Get(J.Get(b_221, N.m, ref S[1400]), N.rotation, ref S[1401])), N.x, ref S[1403], (J.Xn(t129, ref S[1402]) + (J.N(dt_210) * 9d)));
if ((k_222 == 1d)) { _ = J.Set(J.Get(b_221, N.m, ref S[1405]), N.visible, ref S[1406], false);
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_fx.burst_22(J.Get(J.Get(b_221, N.m, ref S[1407]), N.position, ref S[1408]), J.O(L14, 40d, 9098495d, 11d, 0.8d, 0.7d));
if ((J.T(J.Get(b_221, N.arm, ref S[1409])) && (J.Eq(J.Get(J.Get(b_221, N.arm, ref S[1410]), N.mode, ref S[1411]), (Val)("wind")) || J.Eq(J.Get(J.Get(b_221, N.arm, ref S[1412]), N.mode, ref S[1413]), (Val)("sweep"))))) { _ = J.Set(J.Get(b_221, N.arm, ref S[1415]), N.wet, ref S[1416], 30d);
}
}
}
} } }
if (J.Eq(J.Get(self, N.mode, ref S[1417]), (Val)("gap"))) { if (((J.N(t_216) > 1.4d) && !J.Eq(J.Get(self, N.last, ref S[1418]), default(Val)))) { Val d_223 = J.GetK(DONE_30, J.Get(self, N.last, ref S[1419]));
_ = J.Set(self, N.last, ref S[1420], default(Val));
_ = J.M(J.Get(G_211, N.ui, ref S[1421]), N.call, ref S[1422], J.At(d_223, 0d), J.At(d_223, 1d), 3d);
}
if ((J.Gt(t_216, J.Get(self, N.wait, ref S[1424])) && J.T(J.Get(J.Get(G_211, N.player, ref S[1425]), N.grounded, ref S[1426])))) { if ((J.Gn(self, N.r, ref S[1428]) >= 5d)) { _ = J.M(self, N.grip, ref S[1429]);
} else { _ = J.M(self, N.begin, ref S[1430]);
}
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1431]), (Val)("come"))) { Val S_224 = J.Get(self, N.hare, ref S[1432]);
double k_225 = Lib.Min(1d, (J.N(t_216) / 1.9d));
Val c_226 = J.Get(B_213, N.c, ref S[1433]);
_ = J.Set(J.Tmp(out Val t132, J.M(J.M(J.Get(J.Get(S_224, N.g, ref S[1434]), N.position, ref S[1435]), N.set, ref S[1436], (J.Xn(c_226, ref S[1437]) + 46d), J.M(B_213, N.floor, ref S[1438], (J.Xn(c_226, ref S[1439]) + 30d), (J.Zn(c_226, ref S[1440]) + 20d)), (J.Zn(c_226, ref S[1441]) + 40d)), N.lerp, ref S[1442], J.M(v_22, N.copy, ref S[1443], p_215), k_225)), N.y, ref S[1445], (J.Yn(t132, ref S[1444]) + (Math.Abs(Lib.Sin((k_225 * 9.4d))) * 4d)));
_ = J.M(J.Get(J.Get(S_224, N.g, ref S[1446]), N.scale, ref S[1447]), N.setScalar, ref S[1448], 1.9d);
_ = J.Set(J.Get(J.Get(S_224, N.g, ref S[1459]), N.rotation, ref S[1460]), N.y, ref S[1461], Lib.Atan2((J.Xn(p_215, ref S[1451]) - J.Xn(J.Get(J.Get(S_224, N.g, ref S[1452]), N.position, ref S[1453]), ref S[1454])), (J.Zn(p_215, ref S[1455]) - J.Zn(J.Get(J.Get(S_224, N.g, ref S[1456]), N.position, ref S[1457]), ref S[1458]))));
_ = J.Set(J.Get(J.Get(S_224, N.body, ref S[1464]), N.position, ref S[1465]), N.y, ref S[1466], 1d);
if ((k_225 == 1d)) { _ = J.M(self, N.ride, ref S[1467]);
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1468]), (Val)("play"))) { if ((J.Gn(self, N.r, ref S[1469]) == 1d)) { Val H_227 = J.Get(self, N.house, ref S[1470]);
Val a_228 = J.Get(H_227, N.sit, ref S[1471]);
double x0_229 = J.Xn(J.Get(H_227, N.pos, ref S[1472]), ref S[1473]);
double z0_230 = J.Zn(J.Get(H_227, N.pos, ref S[1474]), ref S[1475]);
if ((J.T(a_228) && !J.Eq(J.Get(a_228, N.mode, ref S[1476]), (Val)("stuck")))) { _ = J.Set(H_227, N.sit, ref S[1477], Val.Null);
}
Val to_231 = (J.T(a_228) ? J.M(v_22, N.set, ref S[1478], (J.Xn(J.Get(a_228, N.pos, ref S[1479]), ref S[1480]) + 6.4d), 0d, (J.Zn(J.Get(a_228, N.pos, ref S[1481]), ref S[1482]) - 1d)) : J.M(v_22, N.set, ref S[1483], clamp_24((Val)((J.Xn(p_215, ref S[1484]) + 9d)), (J.Xn(J.Get(B_213, N.c, ref S[1485]), ref S[1486]) - 26d), (J.Xn(J.Get(B_213, N.c, ref S[1487]), ref S[1488]) + 26d)), 0d, clamp_24((Val)((J.Zn(p_215, ref S[1489]) + 3d)), (J.Zn(J.Get(B_213, N.c, ref S[1490]), ref S[1491]) - 20d), (J.Zn(J.Get(B_213, N.c, ref S[1492]), ref S[1493]) + 28d))));
double dx_232 = (J.Xn(to_231, ref S[1494]) - J.Xn(J.Get(H_227, N.pos, ref S[1495]), ref S[1496]));
double dz_233 = (J.Zn(to_231, ref S[1497]) - J.Zn(J.Get(H_227, N.pos, ref S[1498]), ref S[1499]));
double d_234 = Lib.Hypot(dx_232, dz_233);
if ((d_234 > (J.T(a_228) ? 0.4d : 3d))) { double s_236 = Lib.Min(d_234, ((J.T(a_228) ? 34d : 9d) * J.N(dt_210)));
_ = J.Set(J.Tmp(out Val t135, J.Get(H_227, N.pos, ref S[1500])), N.x, ref S[1502], (J.Xn(t135, ref S[1501]) + ((dx_232 / d_234) * s_236)));
_ = J.Set(J.Tmp(out Val t136, J.Get(H_227, N.pos, ref S[1503])), N.z, ref S[1505], (J.Zn(t136, ref S[1504]) + ((dz_233 / d_234) * s_236)));
_ = J.Set(H_227, N.yaw, ref S[1506], Lib.Atan2(dx_232, dz_233));
}
_ = J.Set(H_227, N.sp, ref S[1511], Lib.Min(12d, (Lib.Hypot((J.Xn(J.Get(H_227, N.pos, ref S[1507]), ref S[1508]) - x0_229), (J.Zn(J.Get(H_227, N.pos, ref S[1509]), ref S[1510]) - z0_230)) / Lib.Max(J.N(dt_210), 0.001d))));
Val g_235 = J.M(B_213, N.floor, ref S[1512], J.X(J.Get(H_227, N.pos, ref S[1513]), ref S[1514]), J.Z(J.Get(H_227, N.pos, ref S[1515]), ref S[1516]));
_ = J.Set(J.Tmp(out Val t137, J.Get(H_227, N.pos, ref S[1517])), N.y, ref S[1521], (J.Yn(t137, ref S[1518]) + ((J.N(J.Add(g_235, (Val)((J.T(a_228) ? 1.4d : 0d)))) - J.Yn(J.Get(H_227, N.pos, ref S[1519]), ref S[1520])) * Lib.Min(1d, (J.N(dt_210) * 10d)))));
_ = J.Set(H_227, N.t, ref S[1523], J.Add(J.Get(H_227, N.t, ref S[1522]), dt_210));
_ = J.Set(H_227, N.f, ref S[1526], J.Add(J.Get(H_227, N.f, ref S[1524]), (Val)(((J.N(J.Get(H_227, N.sp, ref S[1525])) * J.N(dt_210)) * 0.62d))));
if ((J.T(a_228) && !J.T(J.Get(H_227, N.did, ref S[1527])))) { _ = J.Set(H_227, N.did, ref S[1528], 1d);
_ = J.Set(H_227, N.dip, ref S[1529], 2.2d);
_ = M_audio.sfx_20((Val)("thud"), default(Val));
_ = J.M(G_211, N.shake, ref S[1530], 0.8d);
_ = M_fx.burst_22(J.Get(H_227, N.pos, ref S[1531]), J.O(L22, 60d, 12629152d, 15d, 0.6d, 0.7d, true));
}
if (!J.T(a_228)) { _ = J.Set(H_227, N.did, ref S[1532], 0d);
}
_ = J.Set(H_227, N.dip, ref S[1534], (J.N(J.Get(H_227, N.dip, ref S[1533])) * Lib.Max(0d, (1d - (J.N(dt_210) * 5d)))));
_ = J.M(H_227, N.pose, ref S[1535], dt_210);
_ = J.Set(J.Get(H_227, N.plat, ref S[1539]), N.x, ref S[1540], J.X(J.Get(H_227, N.pos, ref S[1537]), ref S[1538]));
_ = J.Set(J.Get(H_227, N.plat, ref S[1544]), N.z, ref S[1545], J.Z(J.Get(H_227, N.pos, ref S[1542]), ref S[1543]));
_ = J.Set(J.Get(H_227, N.plat, ref S[1549]), N.r, ref S[1550], (J.N(J.Get(J.Get(H_227, N.K, ref S[1547]), N.w, ref S[1548])) * 0.8d));
_ = J.Set(J.Get(H_227, N.plat, ref S[1555]), N.top, ref S[1556], (J.N(J.Get(H_227, N.roofY, ref S[1552])) - (J.N(J.Get(J.Get(H_227, N.K, ref S[1553]), N.roof, ref S[1554])) * 0.35d)));
_ = J.Set(J.Get(H_227, N.plat, ref S[1560]), N.bottom, ref S[1561], (J.N(J.Get(J.Get(H_227, N.plat, ref S[1558]), N.top, ref S[1559])) - 0.6d));
_ = J.M(J.Get(J.Get(H_227, N.glow, ref S[1562]), N.scale, ref S[1563]), N.setScalar, ref S[1564], 7d);
_ = J.M(J.Get(J.Get(J.Get(H_227, N.shape, ref S[1565]), N.wm, ref S[1566]), N.color, ref S[1567]), N.set, ref S[1568], 16765056d);
}
if ((J.Gn(self, N.r, ref S[1569]) == 3d)) { { Arr t143 = J.It(J.Get(self, N.bells, ref S[1570])); for (int it143 = 0; it143 < t143.n; it143++) { Val b_237 = t143.a[it143];
{ _ = J.Set(b_237, N.ring, ref S[1572], Lib.Max(0d, (J.N(J.Get(b_237, N.ring, ref S[1571])) - (J.N(dt_210) * 0.35d))));
_ = J.Set(b_237, N.swingT, ref S[1574], Lib.Max(0d, ((J.T(out double t144, J.Gn(b_237, N.swingT, ref S[1573])) ? t144 : 0d) - J.N(dt_210))));
_ = J.Set(J.Get(J.Get(b_237, N.obj, ref S[1579]), N.rotation, ref S[1580]), N.z, ref S[1581], (((Lib.Sin((J.N(t_216) * 13d)) * 0.35d) * J.Gn(b_237, N.swingT, ref S[1577])) + (Lib.Sin(J.N(J.Add((Val)((J.N(t_216) * 1.2d)), J.Get(b_237, N.id, ref S[1578])))) * 0.06d)));
bool on_238 = J.Eq(J.Get(J.Get(G_211, N.peal, ref S[1582]), N.aim, ref S[1583]), b_237);
_ = J.M(J.Get(J.Get(b_237, N.glow, ref S[1584]), N.scale, ref S[1585]), N.setScalar, ref S[1586], (on_238 ? (5.5d + Lib.Sin((J.N(t_216) * 9d))) : 2.6d));
_ = J.Set(J.Get(J.Get(b_237, N.glow, ref S[1589]), N.material, ref S[1590]), N.opacity, ref S[1591], (on_238 ? 0.95d : 0.5d));
} } }
_ = J.M(J.M(J.Get(J.Get(J.Get(self, N.belfry, ref S[1592]), N.great, ref S[1593]), N.pos, ref S[1594]), N.copy, ref S[1595], J.Get(J.Get(B_213, N.hd, ref S[1596]), N.position, ref S[1597])), N.add, ref S[1598], J.M(v_22, N.set, ref S[1599], 0d, 9d, 11d));
}
if ((J.Gn(self, N.r, ref S[1600]) == 4d)) { Val a_239 = J.At(J.Get(B_213, N.arms, ref S[1601]), 0d);
Val s_240 = J.Get(J.Get(self, N.pool, ref S[1602]), N.position, ref S[1603]);
if (J.Eq(J.Get(a_239, N.mode, ref S[1604]), (Val)("lured"))) { _ = J.M(s_240, N.set, ref S[1605], (J.Xn(J.Get(B_213, N.c, ref S[1606]), ref S[1607]) + (Lib.Sin((J.N(t_216) * 0.55d)) * 13d)), J.Add(J.M(B_213, N.floor, ref S[1608], J.X(J.Get(B_213, N.c, ref S[1609]), ref S[1610]), J.Z(J.Get(B_213, N.c, ref S[1611]), ref S[1612])), (Val)(0.6d)), ((J.Zn(J.Get(B_213, N.c, ref S[1613]), ref S[1614]) - 4d) + (Lib.Cos((J.N(t_216) * 0.8d)) * 7d)));
} else if (J.Eq(J.Get(a_239, N.mode, ref S[1615]), (Val)("fist"))) { _ = J.Set(a_239, N.t, ref S[1617], Lib.Min(J.N(J.Get(a_239, N.t, ref S[1616])), 4d));
_ = J.M(s_240, N.copy, ref S[1618], J.Get(a_239, N.pos, ref S[1619]));
_ = J.M(self, N.links, ref S[1620], a_239);
if (((J.N(t_216) > 2.6d) && !J.T(J.Get(J.Get(self, N.said, ref S[1621]), N.bram, ref S[1622])))) { _ = J.Set(J.Get(self, N.said, ref S[1624]), N.bram, ref S[1625], 1d);
_ = J.M(J.Get(G_211, N.ui, ref S[1626]), N.call, ref S[1627], "Bram", "I lit it! It's going up like a chimney! I'm OUTSIDE, by the way!", 4d);
}
} else if (J.T(J.Get(a_239, N.free, ref S[1628]))) { _ = J.M(a_239, N.set, ref S[1629], "lured");
}


if (((J.Eq(J.Get(a_239, N.mode, ref S[1630]), (Val)("fist")) && (J.Yn(p_215, ref S[1635]) > (J.Yn(J.Get(J.Get(B_213, N.hd, ref S[1636]), N.position, ref S[1637]), ref S[1638]) + 3d))) && (Lib.Hypot((J.Xn(p_215, ref S[1647]) - J.Xn(J.Get(J.Get(B_213, N.hd, ref S[1648]), N.position, ref S[1649]), ref S[1650])), (J.Zn(p_215, ref S[1651]) - J.Zn(J.Get(J.Get(B_213, N.hd, ref S[1652]), N.position, ref S[1653]), ref S[1654]))) < 12d))) { _ = J.M(self, N.won, ref S[1655], J.Get(J.Get(B_213, N.hd, ref S[1656]), N.position, ref S[1657]));
}
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[1661]), N.material, ref S[1662]), N.opacity, ref S[1663], (J.Eq(J.Get(a_239, N.mode, ref S[1660]), (Val)("fist")) ? 0.05d : 0.2d));
_ = J.Set(J.Tmp(out Val t149, J.M(J.Get(J.Get(self, N.beam, ref S[1664]), N.position, ref S[1665]), N.copy, ref S[1666], J.Get(F_214, N.at, ref S[1667]))), N.y, ref S[1669], (J.Yn(t149, ref S[1668]) + 13d));
_ = J.M(J.M(v_22, N.copy, ref S[1670], s_240), N.sub, ref S[1671], J.Get(J.Get(self, N.beam, ref S[1672]), N.position, ref S[1673]));
_ = J.M(J.Get(J.Get(self, N.beam, ref S[1674]), N.scale, ref S[1675]), N.set, ref S[1676], 1d, J.M(v_22, N.length, ref S[1677]), 1d);
_ = J.M(J.Get(J.Get(self, N.beam, ref S[1678]), N.quaternion, ref S[1679]), N.setFromUnitVectors, ref S[1680], J.M(w_23, N.set, ref S[1681], 0d, (-1d), 0d), J.M(v_22, N.normalize, ref S[1682]));
_ = J.M(J.Get(J.Get(self, N.pool, ref S[1683]), N.scale, ref S[1684]), N.setScalar, ref S[1685], (13d + Lib.Sin((J.N(t_216) * 5d))));
}
} else if (J.Eq(J.Get(self, N.mode, ref S[1686]), (Val)("take"))) { _ = J.M(self, N.takeStep, ref S[1687], dt_210);
} else if (J.Eq(J.Get(self, N.mode, ref S[1688]), (Val)("pry"))) { _ = J.M(self, N.rainStep, ref S[1689], dt_210);
Val a_241 = J.At(J.Get(B_213, N.arms, ref S[1690]), 0d);
Val f_242 = ((J.N(J.Get(self, N.i, ref S[1692])) < 4d) ? J.At(J.GetK(PRY_28, J.Get(self, N.i, ref S[1693])), 1d) : (Val)(4d));
Val g_243 = J.At(J.Get(self, N.gl, ref S[1694]), 0d);
_ = J.Set(g_243, N.visible, ref S[1697], (J.N(J.Get(self, N.i, ref S[1696])) < 5d));
_ = J.Set(J.Tmp(out Val t150, J.M(J.Get(g_243, N.position, ref S[1698]), N.copy, ref S[1699], J.M(self, N.knuckle, ref S[1700], f_242))), N.y, ref S[1702], (J.Yn(t150, ref S[1701]) + 1.2d));
_ = J.M(J.Get(J.Get(g_243, N.material, ref S[1703]), N.color, ref S[1704]), N.setHex, ref S[1705], ((J.N(J.Get(self, N.i, ref S[1707])) < 4d) ? J.At(J.GetK(PRY_28, J.Get(self, N.i, ref S[1708])), 2d) : (Val)(16777215d)));
_ = J.M(J.Get(g_243, N.scale, ref S[1709]), N.setScalar, ref S[1710], (6d + (Lib.Sin((J.N(t_216) * 6d)) * 1.2d)));
} else if (J.Eq(J.Get(self, N.mode, ref S[1711]), (Val)("out"))) { _ = J.Set(J.At(J.Get(self, N.gl, ref S[1713]), 0d), N.visible, ref S[1714], false);
_ = J.M(self, N.outStep, ref S[1715], dt_210);
}





{ Val a_244 = J.At(J.Get(B_213, N.arms, ref S[1716]), 0d);
if ((J.T(J.Get(a_244, N.open, ref S[1717])) && J.T(J.Get(a_244, N.openTo, ref S[1718])))) { { double i_245 = 0d;
for (; (i_245 < 5d); i_245++) { { _ = J.SetK(J.Tmp(out Val t152, J.Get(a_244, N.open, ref S[1719])), i_245, J.Add(J.GetK(t152, i_245), (Val)(((J.N(J.At(J.Get(a_244, N.openTo, ref S[1720]), i_245)) - J.N(J.At(J.Get(a_244, N.open, ref S[1721]), i_245))) * Lib.Min(1d, (J.N(dt_210) * 6d))))));
} } }
}
}
return default(Val);
}
public static Val AllHands_31_links(Val self, Val a_246) { Val m_247 = (Val)new Three.Matrix4();
Val q_248 = (Val)new Three.Quaternion();
Val e_249 = (Val)new Three.Euler();
Val s_250 = (Val)new Three.Vector3(1d, 1d, 1d);
Val F_251 = J.Get(J.Get(J.Get(self, N.D, ref S[1722]), N.fleet, ref S[1723]), N.at, ref S[1724]);
{ double i_252 = 0d;
for (; (i_252 < 40d); i_252++) { { if ((i_252 < 14d)) { double k_253 = ((i_252 / 14d) * 6.283d);
_ = J.M(v_22, N.set, ref S[1725], (J.Xn(J.Get(a_246, N.W, ref S[1726]), ref S[1727]) + (Lib.Cos(k_253) * 4.8d)), (J.Yn(J.Get(a_246, N.W, ref S[1728]), ref S[1729]) + (Lib.Sin(k_253) * 4.8d)), (J.Zn(J.Get(a_246, N.W, ref S[1730]), ref S[1731]) + 1.5d));
_ = J.M(e_249, N.set, ref S[1732], 0d, (J.T((i_252 % 2d)) ? 1.57d : 0d), k_253);
} else { double k_254 = ((i_252 - 14d) / 26d);
_ = J.Set(J.Tmp(out Val t153, J.M(J.M(v_22, N.set, ref S[1733], (J.Xn(J.Get(a_246, N.W, ref S[1734]), ref S[1735]) + 4d), J.Y(J.Get(a_246, N.W, ref S[1736]), ref S[1737]), (J.Zn(J.Get(a_246, N.W, ref S[1738]), ref S[1739]) + 1d)), N.lerp, ref S[1740], J.M(w_23, N.set, ref S[1741], (J.Xn(F_251, ref S[1742]) + 14d), (J.Yn(F_251, ref S[1743]) - 6d), J.Z(F_251, ref S[1744])), k_254)), N.y, ref S[1746], (J.Yn(t153, ref S[1745]) - (Lib.Sin((k_254 * 3.14d)) * 5d)));
_ = J.M(e_249, N.set, ref S[1747], 1.2d, (J.T((i_252 % 2d)) ? 1.57d : 0d), 0d);
}
_ = J.M(J.Get(self, N.chain, ref S[1748]), N.setMatrixAt, ref S[1749], i_252, J.M(m_247, N.compose, ref S[1750], v_22, J.M(q_248, N.setFromEuler, ref S[1751], e_249), s_250));
} } }
_ = J.Set(J.Get(J.Get(self, N.chain, ref S[1754]), N.instanceMatrix, ref S[1755]), N.needsUpdate, ref S[1756], true);
return default(Val);
}
public static double clamp_24(Val x_33, double a_34, double b_35) => Lib.Max(a_34, Lib.Min(b_35, J.N(x_33)));
public static Val shinyRidge_32(Val G_255) => J.Get(J.Get(G_255, N.giant, ref S[1757]), N.coat, ref S[1758]);
}
}
