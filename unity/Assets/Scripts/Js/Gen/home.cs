// Written by unity/tools/translate from src/home.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_home {
static readonly Site[] S = new Site[885];
static readonly Lit L0 = new Lit(N.bram, N.wren, N.nell, N.moss);
static readonly Lit L1 = new Lit(N.name, N.home, N.found);
static readonly Lit L2 = new Lit(N.pup, N.puff, N.hop, N.moth, N.skit);
static readonly Lit L3 = new Lit(N.name, N.isle, N.at, N.col, N.ear, N.need, N.perk, N.wild, N.tip);
static readonly Lit L4 = new Lit(N.id, N.name, N.desc, N.cost);
static readonly Lit L5 = new Lit(N.s2296_, N.s2297_, N.s2298_, N.s2299_, N.s2300_, N.s2301_, N.s2302_, N.s2303_, N.s2304_, N.s2305_, N.s2306_, N.s2307_, N.s2308_, N.s2309_, N.s2310_, N.s2311_, N.s2312_, N.s2313_, N.s2314_, N.s2315_, N.s2316_, N.s2317_, N.s2318_, N.s2319_, N.s2320_, N.s2321_, N.s2322_);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L7 = new Lit(N.x, N.y, N.z);
static readonly Lit L8 = new Lit(N.color, N.life, N.size);
static readonly Lit L9 = new Lit(N.color);
static readonly Lit L10 = new Lit(N.id, N.d, N.atHome);
static readonly Lit L11 = new Lit(N.pos, N.dead, N.n);
static readonly Lit L12 = new Lit(N.color, N.side);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L14 = new Lit(N.o, N.i, N.k, N.wait);
static readonly Lit L15 = new Lit(N.html, N.act);
static readonly Lit L16 = new Lit(N.g, N.wet);
static readonly Lit L17 = new Lit(N.label, N.act);
public static Val v3_16;
public static Val VILLAGERS_17;
public static Val CRITTERS_18;
public static Val SHOP_19;
public static Val TRIAL_NAMES_20;
public static readonly Cls Critter_21 = new Cls("Critter");
public static readonly Cls Plot_22 = new Cls("Plot");
public static readonly Cls Home_23 = new Cls("Home");
static Arr kept157;
static Arr kept158;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_16 = default(Val); VILLAGERS_17 = default(Val); CRITTERS_18 = default(Val); SHOP_19 = default(Val); TRIAL_NAMES_20 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_beasts.Init();
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_levels.Init();
M_entities.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_16 = (Val)new Three.Vector3();
VILLAGERS_17 = J.O(L0, J.O(L1, "Bram, the gardener", J.A("home", (-11d), 1.5d), J.A("I haven't turned around in three years. It's a nice island, isn't it? Somebody could've told me.", "It was Juniper who got that light going again, when it was nearly out. She had a burning coal in a lantern, and she was going from island to island with it. She came from Highwick, up north.", "If you find her, would you tell her I'm sorry I didn't look?", "I used to have a garden. Do you think Sable would let me plant one at Lantern Rest?")), J.O(L1, "Wren, the trader", J.A("home", 12.5d, (-1.5d)), J.A("Did you see that? Three years I've been pulling on that thing! I definitely loosened it.", "I ran the ferry here. When the water stopped, I put wheels on it. It doesn't work, but I've still got the tickets.", "A girl named Juniper asked me for a ride across. I told her to come back when there was a lake. So she walked. It's a long way around, and I sat there and watched her go.", "Is there room at Lantern Rest for a stall? I've got a lot of spoons.")), J.O(L1, "Nell, the bell-ringer", J.A("home", 4d, (-12.5d)), J.A("Did you hear that? Of course you did. They heard that on Mistmere! I bet it broke a window!", "Forty years I've rung the bells here. Weddings, mostly. I didn't know how much I missed it.", "And somebody answered. Did you catch that? From the hills, out west. You never get an answer if you don't make a noise.", "Is there any room at Lantern Rest? I'll bring some bells with me. Small ones.")), J.O(L1, "Moss, the record keeper", J.A("home", (-4.5d), 7.5d), J.A("Eighty-nine and eleven is a hundred. I've written it down, and I've signed it.", "Not that page. That page is crossed out.", "A girl came past my camp one night with an empty lantern. She asked if I had a light to spare. I said I had eleven, and I couldn't break up the set.", "She said that was all right. She even counted them for me. Then she went off down the south road, in the dark.", "I'm going to put up a board at Lantern Rest and keep score of things. I'd like to be useful. And I think I'll hang on to the jar.")));
CRITTERS_18 = J.O(L2, J.O(L3, "Emberpup", "main", J.A("main", 14d, (-40d)), 16751194d, 16765066d, "fire", "digs up a few motes for you whenever you come home", "A tiny puppy, shivering with cold.", "It's freezing. Try warming it up with some fire."), J.O(L3, "Mudpuff", "mist", J.A("mist", (-30d), (-4d)), 9071178d, 6990079d, "water", "keeps the garden wet twice as long", "A dried-out little puff of mud, too stiff to move.", "It's dried out completely. It needs some water."), J.O(L3, "Thistlehop", "gale", J.A("gale", 24d, (-20d)), 12577023d, 16777215d, "wind", "your gust-hop throws you higher", "A fluffy seed with feet. It looks like it wants to fly.", "It's waiting for a breeze. Try giving it one."), J.O(L3, "Glowmoth", "dusk", J.A("dusk", (-33d), 10d), 16773288d, 16763110d, "light", "the dark of Duskmoor wears you down more slowly", "A moth that glows faintly. It only settles near a lit lantern.", "It'll only come to you when you're standing in lantern light."), J.O(L3, "Skitter", "hush", J.A("hush", 16d, (-12d)), 10128127d, 16765562d, "catch", "motes fly to you from further away", "A quick little thing. It runs if you walk up to it.", "It's too quick to walk up to. Try dodging into it."));
SHOP_19 = J.A(J.O(L4, "compass", "Trial lanterns", "a beam of light over every trial you have not solved", 35d), J.O(L4, "bell", "Sparkling bell", "lost sparklings show a faint pink beam", 45d), J.O(L4, "boots", "Wind-sole boots", "run a little faster", 60d));
TRIAL_NAMES_20 = J.O(L5, "Emberfall torches", "Emberfall plates", "Emberfall hill run", "Mistmere pinwheels", "Mistmere gloom nest", "Mistmere basins", "Galecrest sky run", "Galecrest plates", "Duskmoor torches", "Duskmoor gloom nest", "Hushpeak fire, water and wind", "Hushpeak ring run", "Emberfall watchtower", "Mistmere thirsty grove", "Galecrest boulders", "Duskmoor fire bowls", "Emberfall Great Ember Tree", "Mistmere fishing", "Galecrest wind harp", "Duskmoor star stones", "Cinderglass ridge", "Rimehollow ice spire", "Clockroot tower bell", "Tidewell sea stack", "Spoutfield chimney", "Pumice Drift islet", "Cinder Hollow spire");
Critter_21.Setup(default(Val));
Critter_21.ctor = (Fn)J.F3(Critter_21_ctor).o;
Critter_21.Method(N.touch, J.F2(Critter_21_touch));
Critter_21.Method(N.update, J.F2(Critter_21_update));
Plot_22.Setup(default(Val));
Plot_22.ctor = (Fn)J.F3(Plot_22_ctor).o;
Plot_22.Method(N.update, J.F2(Plot_22_update));
Home_23.Setup(default(Val));
Home_23.ctor = (Fn)J.F1(Home_23_ctor).o;
Home_23.Method(N.restore, J.F0(Home_23_restore));
Home_23.Method(N.apply, J.F0(Home_23_apply));
Home_23.Method(N.moveHome, J.F3(Home_23_moveHome));
Home_23.Method(N.hangChimes, J.F0(Home_23_hangChimes));
Home_23.Method(N.ring, J.F1(Home_23_ring));
Home_23.Method(N.befriend, J.F1(Home_23_befriend));
Home_23.Method(N.critterHome, J.F1(Home_23_critterHome));
Home_23.Method(N.fireAt, J.F2(Home_23_fireAt));
Home_23.Method(N.waterAt, J.F2(Home_23_waterAt));
Home_23.Method(N.targets, J.F3(Home_23_targets));
Home_23.Method(N.gust, J.F2(Home_23_gust));
Home_23.Method(N.interact, J.F1(Home_23_interact));
Home_23.Method(N.saveGarden, J.F0(Home_23_saveGarden));
Home_23.Method(N.openShop, J.F0(Home_23_openShop));
Home_23.Method(N.openBoard, J.F0(Home_23_openBoard));
Home_23.Method(N.beams, J.F0(Home_23_beams));
Home_23.Method(N.update, J.F1(Home_23_update));
Home_23.Method(N.journal, J.F0(Home_23_journal));
return default(Val);
}
public static Val Critter_21_ctor(Val self, Val id_24, Val def_25, Val scene_26) { _ = J.Set(self, N.id, ref S[0], id_24);
_ = J.Set(self, N.def, ref S[1], def_25);
_ = J.Set(self, N.state, ref S[2], "wild");
_ = J.Set(self, N.ready, ref S[5], (J.Eq(J.Get(def_25, N.need, ref S[3]), (Val)("light")) || J.Eq(J.Get(def_25, N.need, ref S[4]), (Val)("catch"))));
_ = J.Set(self, N.t, ref S[6], (Lib.Random() * 9d));
_ = J.Set(self, N.pos, ref S[8], J.CSN(M_world.P_147_v, default(Val), J.A0().AddAll(J.Get(def_25, N.at, ref S[7]))));
_ = J.Set(self, N.spot, ref S[11], J.M(J.Get(self, N.pos, ref S[9]), N.clone, ref S[10]));
_ = J.Set(self, N.dir, ref S[12], (Lib.Random() * 6d));
Val g_27 = (Val)new Three.Group();
_ = J.Set(self, N.look, ref S[13], J.CS(J.GetK(J.Tmp(out Val t2, M_beasts.FRIENDS_18), id_24), t2));
_ = J.M(J.Get(J.Get(J.Get(self, N.look, ref S[14]), N.obj, ref S[15]), N.scale, ref S[16]), N.setScalar, ref S[17], 1.55d);
_ = J.M(g_27, N.add, ref S[18], J.Get(J.Get(self, N.look, ref S[19]), N.obj, ref S[20]));
_ = J.Set(self, N.glow, ref S[22], M_fx.glowSprite_24(J.Get(def_25, N.col, ref S[21]), 1.8d, (J.Eq(id_24, (Val)("moth")) ? 0.4d : 0.16d)));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[25]), N.position, ref S[26]), N.y, ref S[27], 0.5d);
_ = J.M(g_27, N.add, ref S[28], J.Get(self, N.glow, ref S[29]));
_ = J.M(J.Get(g_27, N.position, ref S[30]), N.copy, ref S[31], J.Get(self, N.pos, ref S[32]));
_ = J.M(scene_26, N.add, ref S[33], g_27);
_ = J.Set(self, N.obj, ref S[34], g_27);
return default(Val);
}
public static Val Critter_21_touch(Val self, Val kind_28, Val G_29) { if (((J.Eq(J.Get(self, N.state, ref S[35]), (Val)("wild")) && !J.T(J.Get(self, N.ready, ref S[36]))) && J.Eq(kind_28, J.Get(J.Get(self, N.def, ref S[37]), N.need, ref S[38])))) { _ = J.Set(self, N.ready, ref S[39], true);
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[40]), N.clone, ref S[41]), N.setY, ref S[42], (J.Yn(J.Get(self, N.pos, ref S[43]), ref S[44]) + 0.6d)), J.O(L6, 30d, J.Get(J.Get(self, N.def, ref S[45]), N.col, ref S[46]), 4d, 0.8d, 0.4d));
_ = J.M(G_29, N.hintOnce, ref S[47], ("critter-" + J.S(J.Get(self, N.id, ref S[48]))), string.Concat("The ", J.S(J.Get(J.Get(self, N.def, ref S[49]), N.name, ref S[50])), " perks up. Go and say hello."), 6d);
}
return default(Val);
}
public static Val Critter_21_update(Val self, Val dt_30, Val G_31) { _ = J.Set(self, N.t, ref S[52], J.Add(J.Get(self, N.t, ref S[51]), dt_30));
Val pl_32 = J.Get(G_31, N.player, ref S[53]);
Val p_33 = J.Get(self, N.pos, ref S[54]);
double d_34 = Lib.Hypot((J.Xn(J.Get(pl_32, N.pos, ref S[55]), ref S[56]) - J.Xn(p_33, ref S[57])), (J.Zn(J.Get(pl_32, N.pos, ref S[58]), ref S[59]) - J.Zn(p_33, ref S[60])));
double hop_35 = 0d;
if (J.Eq(J.Get(self, N.state, ref S[61]), (Val)("wild"))) { if (J.Eq(J.Get(J.Get(self, N.def, ref S[62]), N.need, ref S[63]), (Val)("light"))) { Val lit_36 = (J.T(out Val t4, J.M(G_31, N.inLight, ref S[64], J.X(p_33, ref S[65]), J.Z(p_33, ref S[66]))) ? t4 : J.M(G_31, N.inLight, ref S[67], J.X(J.Get(pl_32, N.pos, ref S[68]), ref S[69]), J.Z(J.Get(pl_32, N.pos, ref S[70]), ref S[71])));
_ = J.Set(self, N.ready, ref S[72], lit_36);
_ = J.Set(J.Get(self, N.obj, ref S[76]), N.visible, ref S[77], (J.T(out Val t6, (J.T(out Val t7, lit_36) ? t7 : (Val)((d_34 > 12d)))) ? t6 : (Val)((Lib.Sin((J.N(J.Get(self, N.t, ref S[75])) * 3d)) > 0d))));
_ = J.Set(p_33, N.y, ref S[81], ((J.Yn(J.Get(self, N.spot, ref S[78]), ref S[79]) + 1d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[80])) * 4d)) * 0.3d)));
} else if (J.Eq(J.Get(J.Get(self, N.def, ref S[82]), N.need, ref S[83]), (Val)("catch"))) { if (((d_34 < 6d) && (J.Gn(pl_32, N.dodgeT, ref S[85]) <= 0d))) { double a_40 = Lib.Atan2((J.Xn(p_33, ref S[86]) - J.Xn(J.Get(pl_32, N.pos, ref S[87]), ref S[88])), (J.Zn(p_33, ref S[89]) - J.Zn(J.Get(pl_32, N.pos, ref S[90]), ref S[91])));
_ = J.Set(self, N.dir, ref S[92], a_40);
} else { _ = J.Set(self, N.dir, ref S[94], J.Add(J.Get(self, N.dir, ref S[93]), (Val)((((Lib.Random() - 0.5d) * J.N(dt_30)) * 2d))));
}
double sp_37 = ((d_34 < 6d) ? 7.5d : 1.2d);
double nx_38 = (J.Xn(p_33, ref S[95]) + ((Lib.Sin(J.N(J.Get(self, N.dir, ref S[96]))) * sp_37) * J.N(dt_30)));
double nz_39 = (J.Zn(p_33, ref S[97]) + ((Lib.Cos(J.N(J.Get(self, N.dir, ref S[98]))) * sp_37) * J.N(dt_30)));
if ((Lib.Hypot((nx_38 - J.Xn(J.Get(self, N.spot, ref S[103]), ref S[104])), (nz_39 - J.Zn(J.Get(self, N.spot, ref S[105]), ref S[106]))) < 11d)) { _ = J.Set(p_33, N.x, ref S[107], nx_38);
_ = J.Set(p_33, N.z, ref S[108], nz_39);
} else { _ = J.Set(self, N.dir, ref S[110], J.Add(J.Get(self, N.dir, ref S[109]), (Val)(2d)));
}
_ = J.Set(p_33, N.y, ref S[122], J.Y(M_world.P_147(J.At(J.Get(J.Get(self, N.def, ref S[111]), N.at, ref S[112]), 0d), (J.Xn(p_33, ref S[113]) - J.Xn(M_world.P_147(J.At(J.Get(J.Get(self, N.def, ref S[114]), N.at, ref S[115]), 0d), 0d, 0d, 0d), ref S[116])), (J.Zn(p_33, ref S[117]) - J.Zn(M_world.P_147(J.At(J.Get(J.Get(self, N.def, ref S[118]), N.at, ref S[119]), 0d), 0d, 0d, 0d), ref S[120])), 0d), ref S[121]));
_ = (hop_35 = (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[123])) * 14d))) * 0.3d));
if (((J.Gn(pl_32, N.dodgeT, ref S[125]) > 0d) && (d_34 < 1.8d))) { _ = J.Set(self, N.state, ref S[126], "caught");
_ = J.Set(self, N.ready, ref S[127], true);
_ = J.M(J.Get(G_31, N.home, ref S[128]), N.befriend, ref S[129], self);
return default(Val);
}
} else { double shiver_41 = (J.T(J.Get(self, N.ready, ref S[130])) ? 0d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[131])) * 40d)) * 0.04d));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[134]), N.rotation, ref S[135]), N.z, ref S[136], shiver_41);
}

} else { _ = J.Set(self, N.dir, ref S[138], J.Add(J.Get(self, N.dir, ref S[137]), (Val)((((Lib.Random() - 0.5d) * J.N(dt_30)) * 2d))));
double nx_42 = (J.Xn(p_33, ref S[139]) + ((Lib.Sin(J.N(J.Get(self, N.dir, ref S[140]))) * J.N(dt_30)) * 1.4d));
double nz_43 = (J.Zn(p_33, ref S[141]) + ((Lib.Cos(J.N(J.Get(self, N.dir, ref S[142]))) * J.N(dt_30)) * 1.4d));
if ((Lib.Hypot((nx_42 - J.Xn(J.Get(self, N.spot, ref S[147]), ref S[148])), (nz_43 - J.Zn(J.Get(self, N.spot, ref S[149]), ref S[150]))) < 3d)) { _ = J.Set(p_33, N.x, ref S[151], nx_42);
_ = J.Set(p_33, N.z, ref S[152], nz_43);
_ = (hop_35 = (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[153])) * 8d))) * 0.2d));
} else { _ = J.Set(self, N.dir, ref S[155], J.Add(J.Get(self, N.dir, ref S[154]), (Val)(2d)));
}
if (J.Eq(J.Get(self, N.id, ref S[156]), (Val)("moth"))) { _ = J.Set(p_33, N.y, ref S[160], ((J.Yn(J.Get(self, N.spot, ref S[157]), ref S[158]) + 1.2d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[159])) * 3d)) * 0.3d)));
}
}
_ = J.M(J.Get(self, N.look, ref S[161]), N.tick, ref S[162], J.Get(self, N.t, ref S[163]), (hop_35 > 0d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[164]), N.position, ref S[165]), N.set, ref S[166], J.X(p_33, ref S[167]), (J.Yn(p_33, ref S[168]) + hop_35), J.Z(p_33, ref S[169]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[182]), N.rotation, ref S[183]), N.y, ref S[184], ((((d_34 < 6d) && !J.Eq(J.Get(self, N.state, ref S[172]), (Val)("caught"))) && !J.Eq(J.Get(J.Get(self, N.def, ref S[173]), N.need, ref S[174]), (Val)("catch"))) ? (Val)(Lib.Atan2((J.Xn(J.Get(pl_32, N.pos, ref S[175]), ref S[176]) - J.Xn(p_33, ref S[177])), (J.Zn(J.Get(pl_32, N.pos, ref S[178]), ref S[179]) - J.Zn(p_33, ref S[180])))) : J.Get(self, N.dir, ref S[181])));
if (((J.T(J.Get(self, N.ready, ref S[185])) && J.Eq(J.Get(self, N.state, ref S[186]), (Val)("wild"))) && (Lib.Random() < (J.N(dt_30) * 3d)))) { _ = M_fx.spawn_19(J.M(v3_16, N.set, ref S[187], J.X(p_33, ref S[188]), (J.Yn(p_33, ref S[189]) + 1.1d), J.Z(p_33, ref S[190])), J.O(L7, 0d, 1d, 0d), J.O(L8, 16769162d, 0.6d, 0.2d));
}
return default(Val);
}
public static Val Plot_22_ctor(Val self, Val i_44, Val pos_45, Val scene_46) { _ = J.Set(self, N.i, ref S[191], i_44);
_ = J.Set(self, N.pos, ref S[193], J.M(pos_45, N.clone, ref S[192]));
_ = J.Set(self, N.g, ref S[194], (-1d));
_ = J.Set(self, N.wet, ref S[195], 0d);
Val soil_47 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.2d, 0.3d, 2.2d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L9, 5914154d))));
_ = J.Set(J.Tmp(out Val t10, J.M(J.Get(soil_47, N.position, ref S[196]), N.copy, ref S[197], pos_45)), N.y, ref S[199], (J.Yn(t10, ref S[198]) + 0.1d));
_ = J.Set(soil_47, N.receiveShadow, ref S[200], true);
_ = J.M(scene_46, N.add, ref S[201], soil_47);
_ = J.Set(self, N.soil, ref S[202], soil_47);
_ = J.Set(self, N.plant, ref S[203], (Val)new Three.Group());
_ = J.Set(J.Tmp(out Val t11, J.M(J.Get(J.Get(self, N.plant, ref S[204]), N.position, ref S[205]), N.copy, ref S[206], pos_45)), N.y, ref S[208], (J.Yn(t11, ref S[207]) + 0.25d));
_ = J.M(scene_46, N.add, ref S[209], J.Get(self, N.plant, ref S[210]));
Val stem_48 = (Val)new Three.MeshLambertMaterial(J.O(L9, 6996554d));
{ double k_49 = 0d;
for (; (k_49 < 3d); k_49++) { { Val m_50 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.18d, 1d, 5d), stem_48);
_ = J.M(J.Get(m_50, N.position, ref S[211]), N.set, ref S[212], ((k_49 - 1d) * 0.6d), 0.5d, (((k_49 % 2d) * 0.4d) - 0.2d));
_ = J.M(J.Get(self, N.plant, ref S[213]), N.add, ref S[214], m_50);
} } }
_ = J.Set(self, N.fruit, ref S[215], J.A());
{ double k_51 = 0d;
for (; (k_51 < 3d); k_51++) { { Val f_52 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.2d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L9, 16765562d)));
_ = J.M(J.Get(f_52, N.position, ref S[216]), N.set, ref S[217], ((k_51 - 1d) * 0.6d), 1.05d, (((k_51 % 2d) * 0.4d) - 0.2d));
_ = J.M(f_52, N.add, ref S[218], M_fx.glowSprite_24((Val)(16765562d), 1.2d, 0.5d));
_ = J.M(J.Get(self, N.plant, ref S[219]), N.add, ref S[220], f_52);
_ = J.M(J.Get(self, N.fruit, ref S[221]), N.push, ref S[222], f_52);
} } }
return default(Val);
}
public static Val Plot_22_update(Val self, Val dt_53, Val G_54) { if ((((J.N(J.Get(self, N.g, ref S[224])) >= 0d) && (J.N(J.Get(self, N.g, ref S[226])) < 1d)) && (J.N(J.Get(self, N.wet, ref S[228])) > 0d))) { _ = J.Set(self, N.g, ref S[230], Lib.Min(1d, J.N(J.Add(J.Get(self, N.g, ref S[229]), (Val)((J.N(dt_53) / 45d))))));
if ((J.N(J.Get(self, N.g, ref S[232])) >= 1d)) { _ = M_audio.sfx_20((Val)("twinkle"), 0.8d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[233]), N.clone, ref S[234]), N.setY, ref S[235], (J.Yn(J.Get(self, N.pos, ref S[236]), ref S[237]) + 1d)), J.O(L6, 20d, 16765562d, 3d, 0.8d, 0.35d));
}
}
_ = J.Set(self, N.wet, ref S[239], Lib.Max(0d, (J.N(J.Get(self, N.wet, ref S[238])) - J.N(dt_53))));
_ = J.M(J.Get(J.Get(J.Get(self, N.soil, ref S[240]), N.material, ref S[241]), N.color, ref S[242]), N.setHex, ref S[243], ((J.N(J.Get(self, N.wet, ref S[245])) > 0d) ? 3810840d : 5914154d));
_ = J.Set(J.Get(self, N.plant, ref S[249]), N.visible, ref S[250], (J.N(J.Get(self, N.g, ref S[248])) >= 0d));
double s_55 = (0.25d + (0.75d * Lib.Max(0d, J.N(J.Get(self, N.g, ref S[251])))));
_ = J.M(J.Get(J.Get(self, N.plant, ref S[252]), N.scale, ref S[253]), N.set, ref S[254], s_55, s_55, s_55);
{ Arr t13 = J.It(J.Get(self, N.fruit, ref S[255])); for (int it13 = 0; it13 < t13.n; it13++) { Val f_56 = t13.a[it13];
{ _ = J.Set(f_56, N.visible, ref S[258], (J.N(J.Get(self, N.g, ref S[257])) >= 1d));
} } }
if (((((J.N(J.Get(self, N.wet, ref S[260])) > 0d) && (J.N(J.Get(self, N.g, ref S[262])) >= 0d)) && (J.N(J.Get(self, N.g, ref S[264])) < 1d)) && (Lib.Random() < (J.N(dt_53) * 2d)))) { _ = M_fx.spawn_19(J.M(v3_16, N.set, ref S[265], (J.Xn(J.Get(self, N.pos, ref S[266]), ref S[267]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(self, N.pos, ref S[268]), ref S[269]) + 0.4d), (J.Zn(J.Get(self, N.pos, ref S[270]), ref S[271]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L7, 0d, 0.6d, 0d), J.O(L8, 10217594d, 0.8d, 0.2d));
}
return default(Val);
}
public static Val Home_23_ctor(Val self, Val G_57) { _ = J.Set(self, N.G, ref S[272], G_57);
Val s_58 = J.Get(G_57, N.scene, ref S[273]);
Val st_59 = J.Get(G_57, N.state, ref S[274]);
_ = J.Set(self, N.v, ref S[275], (Val)J.O0());
_ = J.Set(self, N.critters, ref S[276], (Val)J.O0());
_ = J.Set(self, N.plots, ref S[277], J.A());
_ = J.Set(self, N.giftT, ref S[278], 0d);
{ Arr t14 = J.Walk(VILLAGERS_17); for (int it14 = 0; it14 < t14.n; it14++) { string id_60 = J.S(t14.a[it14]);
{ _ = J.SetK(J.Get(self, N.v, ref S[280]), id_60, J.O(L10, id_60, J.GetK(VILLAGERS_17, id_60), false));
} } }
{ Val pos_61 = M_world.P_147((Val)("dusk"), (-20d), (-30d), 0d);
Val l_62 = J.New((Val)M_entities.Lantern_51, 90d, J.M(M_world.P_147((Val)("dusk"), (-20d), (-30d), 0d), N.add, ref S[281], (Val)new Three.Vector3(2.2d, 0d, 1.4d)), s_58);
_ = J.Set(l_62, N.isle, ref S[282], "dusk");
_ = J.Set(l_62, N.eternal, ref S[283], true);
_ = J.M(J.Get(G_57, N.fires, ref S[284]), N.push, ref S[285], l_62);
_ = J.M(J.Get(G_57, N.allLamps, ref S[286]), N.push, ref S[287], l_62);
_ = J.M(J.Get(G_57, N.lanterns, ref S[288]), N.push, ref S[289], l_62);
_ = J.Set(self, N.jar, ref S[290], J.O(L11, pos_61, false, 11d));
_ = J.Set(self, N.camp, ref S[291], l_62);
}
{ Arr t16 = J.Walk(CRITTERS_18); for (int it16 = 0; it16 < t16.n; it16++) { string id_63 = J.S(t16.a[it16]);
{ _ = J.SetK(J.Get(self, N.critters, ref S[293]), id_63, J.New((Val)Critter_21, id_63, J.GetK(CRITTERS_18, id_63), s_58));
} } }
_ = J.Set(self, N.board, ref S[294], Val.Null);
_ = J.Set(self, N.stall, ref S[295], Val.Null);
return default(Val);
}
public static Val Home_23_restore(Val self) { Val st_64 = J.Get(J.Get(self, N.G, ref S[296]), N.state, ref S[297]);
_ = J.Set(st_64, N.villagers, ref S[299], (J.T(out Val t18, J.Get(st_64, N.villagers, ref S[298])) ? t18 : (Val)J.O0()));
_ = J.Set(st_64, N.critters, ref S[301], (J.T(out Val t19, J.Get(st_64, N.critters, ref S[300])) ? t19 : (Val)J.O0()));
_ = J.Set(st_64, N.garden, ref S[303], (J.T(out Val t20, J.Get(st_64, N.garden, ref S[302])) ? t20 : J.A()));
{ Arr t21 = J.Walk(J.Get(self, N.v, ref S[304])); for (int it21 = 0; it21 < t21.n; it21++) { string id_65 = J.S(t21.a[it21]);
{ if (J.T(J.GetK(J.Get(st_64, N.villagers, ref S[305]), id_65))) { _ = J.M(self, N.moveHome, ref S[306], id_65, true);
}
} } }
{ Arr t22 = J.Walk(J.Get(self, N.critters, ref S[307])); for (int it22 = 0; it22 < t22.n; it22++) { string id_66 = J.S(t22.a[it22]);
{ if (J.T(J.GetK(J.Get(st_64, N.critters, ref S[308]), id_66))) { _ = J.M(self, N.critterHome, ref S[309], J.GetK(J.Get(self, N.critters, ref S[310]), id_66));
}
} } }
_ = J.M(self, N.apply, ref S[311]);
return default(Val);
}
public static Val Home_23_apply(Val self) { Val G_67 = J.Get(self, N.G, ref S[312]);
Val st_68 = J.Get(G_67, N.state, ref S[313]);
Val c_69 = (J.T(out Val t23, J.Get(st_68, N.critters, ref S[314])) ? t23 : (Val)J.O0());
_ = J.Set(G_67, N.runMul, ref S[317], (J.T(J.Get(J.Get(st_68, N.up, ref S[315]), N.boots, ref S[316])) ? 1.12d : 1d));
_ = J.Set(G_67, N.hopV, ref S[319], (J.T(J.Get(c_69, N.hop, ref S[318])) ? 13.5d : 10.5d));
_ = J.Set(G_67, N.darkRate, ref S[321], (J.T(J.Get(c_69, N.moth, ref S[320])) ? 0.55d : 1d));
_ = J.Set(G_67, N.magnet, ref S[324], ((J.NN(out Val t24, J.Get(G_67, N.magnet, ref S[322])) ? J.N(t24) : 4.6d) + (J.T(J.Get(c_69, N.skit, ref S[323])) ? 3d : 0d)));
_ = J.M(self, N.beams, ref S[325]);
return default(Val);
}
public static Val Home_23_moveHome(Val self, Val id_70, Val quiet_71, Val from_72) { Val G_74 = default(Val);
Val v_73 = J.GetK(J.Get(self, N.v, ref S[326]), id_70);
G_74 = J.Get(self, N.G, ref S[327]);
if (J.T(J.Get(v_73, N.atHome, ref S[328]))) { return default(Val);
}
_ = J.Set(v_73, N.home, ref S[332], J.New((Val)M_entities.Keeper_89, ("v-" + J.S(id_70)), J.CSN(M_world.P_147_v, default(Val), J.A0().AddAll(J.Get(J.Get(v_73, N.d, ref S[329]), N.home, ref S[330])).Add(0d)), J.Get(G_74, N.scene, ref S[331])));
_ = J.Set(v_73, N.atHome, ref S[333], true);
if (J.Eq(id_70, (Val)("bram"))) { Val base_75 = J.A(J.A((-15.5d), 0.5d), J.A((-15d), 3.8d), J.A((-12.6d), (-2.8d)));
_ = J.M(base_75, N.forEach, ref S[334], J.F2((_10, p10_0, i_78) => { Val x_76 = J.At(p10_0, 0d);
Val z_77 = J.At(p10_0, 1d);
Val p_79 = J.New((Val)Plot_22, i_78, M_world.P_147((Val)("home"), J.N(x_76), J.N(z_77), 0d), J.Get(G_74, N.scene, ref S[335]));
Val sv_80 = J.GetK(J.Get(J.Get(G_74, N.state, ref S[336]), N.garden, ref S[337]), i_78);
if (J.T(sv_80)) { _ = J.Set(p_79, N.g, ref S[339], J.Get(sv_80, N.g, ref S[338]));
_ = J.Set(p_79, N.wet, ref S[341], (J.T(out Val t25, J.Get(sv_80, N.wet, ref S[340])) ? t25 : (Val)(0d)));
}
_ = J.M(J.Get(self, N.plots, ref S[342]), N.push, ref S[343], p_79);
return default(Val);
}));
}
if (J.Eq(id_70, (Val)("wren"))) { _ = M_world.placeProp_168(J.Get(G_74, N.scene, ref S[344]), J.Get(J.Get(G_74, N.assets, ref S[345]), N.crate_A_big, ref S[346]), "home", 13.8d, (-3.6d), 4.6d, 0.3d, 0.9d);
_ = M_world.placeProp_168(J.Get(G_74, N.scene, ref S[347]), J.Get(J.Get(G_74, N.assets, ref S[348]), N.barrel, ref S[349]), "home", 11d, (-4d), 4.6d, 0d, 0.7d);
_ = M_world.placeProp_168(J.Get(G_74, N.scene, ref S[350]), J.Get(J.Get(G_74, N.assets, ref S[351]), N.sack, ref S[352]), "home", 14.2d, (-0.5d), 4.6d, 1d, 0d);
}
if (J.Eq(id_70, (Val)("moss"))) { Val post_81 = (Val)new Three.Group();
Val wood_82 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L9, 9068348d)));
{ Arr t26 = (kept157 ??= J.It(J.A((-0.9d), 0.9d))); for (int it26 = 0; it26 < t26.n; it26++) { Val sx_84 = t26.a[it26];
{ Val m_85 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.1d, 0.12d, 2.4d, 6d), wood_82);
_ = J.M(J.Get(m_85, N.position, ref S[353]), N.set, ref S[354], sx_84, 1.2d, 0d);
_ = J.M(post_81, N.add, ref S[355], m_85);
} } }
Val bd_83 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.2d, 1.3d, 0.12d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L9, 13215610d))));
_ = J.Set(J.Get(bd_83, N.position, ref S[357]), N.y, ref S[358], 1.8d);
_ = J.Set(bd_83, N.castShadow, ref S[359], true);
_ = J.M(post_81, N.add, ref S[360], bd_83);
_ = J.M(J.Get(post_81, N.position, ref S[361]), N.copy, ref S[362], M_world.P_147((Val)("home"), (-6.5d), 9d, 0d));
_ = J.Set(J.Get(post_81, N.rotation, ref S[364]), N.y, ref S[365], 0.5d);
_ = J.M(J.Get(G_74, N.scene, ref S[366]), N.add, ref S[367], post_81);
}
if (J.Eq(id_70, (Val)("nell"))) { _ = J.M(self, N.hangChimes, ref S[368]);
}
if (!J.T(quiet_71)) { _ = J.SetK(J.Get(J.Get(G_74, N.state, ref S[371]), N.villagers, ref S[372]), id_70, 1d);
_ = J.M(J.Get(G_74, N.ui, ref S[373]), N.banner, ref S[374], "moving to Lantern Rest", J.At(J.M(J.Get(J.Get(v_73, N.d, ref S[375]), N.name, ref S[376]), N.split, ref S[377], ","), 0d), J.At(J.M(J.Get(J.Get(v_73, N.d, ref S[378]), N.name, ref S[379]), N.split, ref S[380], ", "), 1d));
_ = M_fx.burst_22(J.M(J.M(from_72, N.clone, ref S[381]), N.setY, ref S[382], (J.Yn(from_72, ref S[383]) + 1d)), J.O(L6, 50d, 16767370d, 6d, 1d, 0.5d));
_ = J.M(G_74, N.save, ref S[384]);
}
return default(Val);
}
public static Val Home_23_hangChimes(Val self) { Val g_87 = default(Val);
Val wood_88 = default(Val);
Val brass_89 = default(Val);
Val G_86 = J.Get(self, N.G, ref S[385]);
g_87 = (Val)new Three.Group();
wood_88 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L9, 8017462d)));
brass_89 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L12, 13672512d, Three.DoubleSide)));
_ = J.M(J.Get(g_87, N.position, ref S[386]), N.copy, ref S[387], M_world.P_147((Val)("home"), 7.6d, (-12.4d), 0d));
_ = J.Set(J.Get(g_87, N.rotation, ref S[389]), N.y, ref S[390], (-0.5d));
{ Arr t31 = (kept158 ??= J.It(J.A((-2.1d), 2.1d))); for (int it31 = 0; it31 < t31.n; it31++) { Val x_91 = t31.a[it31];
{ Val m_92 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.11d, 0.15d, 3.2d, 8d), wood_88);
_ = J.M(J.Get(m_92, N.position, ref S[391]), N.set, ref S[392], x_91, 1.6d, 0d);
_ = J.Set(m_92, N.castShadow, ref S[393], true);
_ = J.M(g_87, N.add, ref S[394], m_92);
_ = J.M(M_world.colliders_154, N.push, ref S[395], J.O(L13, (J.Xn(J.Get(g_87, N.position, ref S[396]), ref S[397]) + (Lib.Cos((-0.5d)) * J.N(x_91))), (J.Zn(J.Get(g_87, N.position, ref S[398]), ref S[399]) + (Lib.Sin(0.5d) * J.N(x_91))), 0.3d, (J.Yn(J.Get(g_87, N.position, ref S[400]), ref S[401]) + 3d)));
} } }
Val bar_90 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(4.9d, 0.2d, 0.24d), wood_88);
_ = J.Set(J.Get(bar_90, N.position, ref S[403]), N.y, ref S[404], 3.1d);
_ = J.Set(bar_90, N.castShadow, ref S[405], true);
_ = J.M(g_87, N.add, ref S[406], bar_90);
_ = J.Set(self, N.chimes, ref S[421], J.M(J.A(0d, 1d, 2d, 3d, 4d), N.map, ref S[407], J.F1((_12, i_93) => { double k_95 = default(double);
Val o_94 = (Val)new Three.Group();
k_95 = (0.62d - (J.N(i_93) * 0.075d));
Val m_96 = (Val)new Three.Mesh((Val)new Three.LatheGeometry(J.M(J.A(J.A(0.05d, 0.62d), J.A(0.24d, 0.6d), J.A(0.34d, 0.45d), J.A(0.4d, 0.1d), J.A(0.5d, (-0.25d)), J.A(0.72d, (-0.55d)), J.A(0.76d, (-0.68d)), J.A(0.66d, (-0.66d)), J.A(0.5d, (-0.35d))), N.map, ref S[408], J.F1((_13, p13_0) => { Val x_98 = J.At(p13_0, 0d);
Val y_99 = J.At(p13_0, 1d);
return (Val)new Three.Vector2((J.N(x_98) * k_95), (J.N(y_99) * k_95)); })), 18d), brass_89);
_ = J.M(J.Get(o_94, N.position, ref S[409]), N.set, ref S[410], ((-1.5d) + (J.N(i_93) * 0.75d)), 3d, 0d);
_ = J.Set(J.Get(m_96, N.position, ref S[412]), N.y, ref S[413], (-0.95d));
_ = J.Set(m_96, N.castShadow, ref S[414], true);
_ = J.M(o_94, N.add, ref S[415], m_96);
Val r_97 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.025d, 0.025d, 0.7d, 5d), wood_88);
_ = J.Set(J.Get(r_97, N.position, ref S[417]), N.y, ref S[418], (-0.35d));
_ = J.M(o_94, N.add, ref S[419], r_97);
_ = J.M(g_87, N.add, ref S[420], o_94);
return J.O(L14, o_94, i_93, 0d, 0d);
})));
_ = J.Set(self, N.rack, ref S[422], g_87);
_ = J.M(J.Get(G_86, N.scene, ref S[423]), N.add, ref S[424], g_87);
_ = M_levels.placeNew_13(g_87);
return default(Val);
}
public static Val Home_23_ring(Val self, Val pl_100) { Val g_101 = J.Get(self, N.rack, ref S[425]);
if ((!J.T(g_101) || (Lib.Hypot((J.Xn(J.Get(g_101, N.position, ref S[434]), ref S[435]) - J.Xn(J.Get(pl_100, N.pos, ref S[436]), ref S[437])), (J.Zn(J.Get(g_101, N.position, ref S[438]), ref S[439]) - J.Zn(J.Get(pl_100, N.pos, ref S[440]), ref S[441]))) > 9d))) { return default(Val);
}
_ = J.Set(self, N.up, ref S[443], !J.T(J.Get(self, N.up, ref S[442])));
{ Arr t35 = J.It(J.Get(self, N.chimes, ref S[444])); for (int it35 = 0; it35 < t35.n; it35++) { Val c_102 = t35.a[it35];
{ _ = J.Set(c_102, N.wait, ref S[448], (0.05d + (J.N((J.T(J.Get(self, N.up, ref S[445])) ? J.Get(c_102, N.i, ref S[446]) : (Val)((4d - J.N(J.Get(c_102, N.i, ref S[447])))))) * 0.13d)));
} } }
return default(Val);
}
public static Val Home_23_befriend(Val self, Val c_103) { Val G_104 = J.Get(self, N.G, ref S[449]);
_ = J.SetK(J.Get(J.Get(G_104, N.state, ref S[453]), N.critters, ref S[454]), J.Get(c_103, N.id, ref S[452]), 1d);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(c_103, N.pos, ref S[455]), N.clone, ref S[456]), N.setY, ref S[457], (J.Yn(J.Get(c_103, N.pos, ref S[458]), ref S[459]) + 0.6d)), J.O(L6, 50d, J.Get(J.Get(c_103, N.def, ref S[460]), N.col, ref S[461]), 6d, 1d, 0.45d));
_ = J.M(J.Get(G_104, N.ui, ref S[462]), N.banner, ref S[463], "a new friend", J.Get(J.Get(c_103, N.def, ref S[464]), N.name, ref S[465]), string.Concat("It ", J.S(J.Get(J.Get(c_103, N.def, ref S[466]), N.perk, ref S[467]))));
_ = J.M(J.Get(G_104, N.ui, ref S[468]), N.hint, ref S[469], string.Concat("The ", J.S(J.Get(J.Get(c_103, N.def, ref S[470]), N.name, ref S[471])), " heads off to Lantern Rest."), 5d);
_ = J.M(self, N.critterHome, ref S[472], c_103);
_ = J.M(G_104, N.applyUpgrades, ref S[473]);
_ = J.M(G_104, N.save, ref S[474]);
return default(Val);
}
public static Val Home_23_critterHome(Val self, Val c_105) { double k_106 = J.N(J.M(Lib.Object_keys(CRITTERS_18), N.indexOf, ref S[475], J.Get(c_105, N.id, ref S[476])));
double a_107 = (((k_106 / 5d) * 6.283d) + 0.4d);
_ = J.Set(c_105, N.state, ref S[477], "home");
_ = J.Set(c_105, N.spot, ref S[478], M_world.P_147((Val)("home"), (Lib.Cos(a_107) * 8d), (3d + (Lib.Sin(a_107) * 6d)), 0d));
_ = J.M(J.Get(c_105, N.pos, ref S[479]), N.copy, ref S[480], J.Get(c_105, N.spot, ref S[481]));
_ = J.Set(J.Get(c_105, N.obj, ref S[483]), N.visible, ref S[484], true);
return default(Val);
}
public static Val Home_23_fireAt(Val self, Val pos_108, Val r_109) { bool hit_110 = false;
{ Arr t38 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[485]))); for (int it38 = 0; it38 < t38.n; it38++) { Val c_111 = t38.a[it38];
{ if (((J.Eq(J.Get(c_111, N.state, ref S[486]), (Val)("wild")) && (Lib.Hypot((J.Xn(J.Get(c_111, N.pos, ref S[493]), ref S[494]) - J.Xn(pos_108, ref S[495])), (J.Zn(J.Get(c_111, N.pos, ref S[496]), ref S[497]) - J.Zn(pos_108, ref S[498]))) < J.N(J.Add(r_109, (Val)(1.6d))))) && (Math.Abs((J.Yn(J.Get(c_111, N.pos, ref S[502]), ref S[503]) - J.Yn(pos_108, ref S[504]))) < 3d))) { _ = J.M(c_111, N.touch, ref S[505], "fire", J.Get(self, N.G, ref S[506]));
_ = (hit_110 = true);
}
} } }
{ Arr t39 = J.It(J.Get(self, N.plots, ref S[507])); for (int it39 = 0; it39 < t39.n; it39++) { Val p_112 = t39.a[it39];
{ if (((((J.N(J.Get(p_112, N.g, ref S[509])) >= 0d) && (J.N(J.Get(p_112, N.g, ref S[511])) < 1d)) && (Lib.Hypot((J.Xn(J.Get(p_112, N.pos, ref S[518]), ref S[519]) - J.Xn(pos_108, ref S[520])), (J.Zn(J.Get(p_112, N.pos, ref S[521]), ref S[522]) - J.Zn(pos_108, ref S[523]))) < J.N(J.Add(r_109, (Val)(1.4d))))) && (Math.Abs((J.Yn(J.Get(p_112, N.pos, ref S[527]), ref S[528]) - J.Yn(pos_108, ref S[529]))) < 3d))) { _ = J.Set(p_112, N.g, ref S[530], (-1d));
_ = (hit_110 = true);
_ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(p_112, N.pos, ref S[531]), N.clone, ref S[532]), N.setY, ref S[533], (J.Yn(J.Get(p_112, N.pos, ref S[534]), ref S[535]) + 0.5d)), J.O(L6, 20d, 16742954d, 3d, 0.6d, 0.4d));
_ = J.M(J.Get(self, N.G, ref S[536]), N.hintOnce, ref S[537], "plot-burn", "Oops! Fire and seedlings don't mix.", 5d);
}
} } }
return (Val)(hit_110);
}
public static Val Home_23_waterAt(Val self, Val pos_113, Val r_114) { bool hit_115 = false;
bool near_116(Val q_117, Val rr_118) => ((Lib.Hypot((J.Xn(q_117, ref S[542]) - J.Xn(pos_113, ref S[543])), (J.Zn(q_117, ref S[544]) - J.Zn(pos_113, ref S[545]))) < J.N(rr_118)) && (Math.Abs((J.Yn(q_117, ref S[548]) - J.Yn(pos_113, ref S[549]))) < 4d));
{ Arr t40 = J.It(J.Get(self, N.plots, ref S[550])); for (int it40 = 0; it40 < t40.n; it40++) { Val p_119 = t40.a[it40];
{ if (near_116(J.Get(p_119, N.pos, ref S[551]), J.Add(r_114, (Val)(1.4d)))) { _ = J.Set(p_119, N.wet, ref S[556], (J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[552]), N.state, ref S[553]), N.critters, ref S[554]), N.puff, ref S[555])) ? 90d : 45d));
_ = (hit_115 = true);
}
} } }
{ Arr t41 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[557]))); for (int it41 = 0; it41 < t41.n; it41++) { Val c_120 = t41.a[it41];
{ if ((J.Eq(J.Get(c_120, N.state, ref S[558]), (Val)("wild")) && near_116(J.Get(c_120, N.pos, ref S[559]), J.Add(r_114, (Val)(1d))))) { _ = J.M(c_120, N.touch, ref S[560], "water", J.Get(self, N.G, ref S[561]));
_ = (hit_115 = true);
}
} } }
return (Val)(hit_115);
}
public static Val Home_23_targets(Val self, Val consider_121, Val wantFire_122, Val wantWater_123) { { Arr t42 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[562]))); for (int it42 = 0; it42 < t42.n; it42++) { Val c_124 = t42.a[it42];
{ if (((J.Eq(J.Get(c_124, N.state, ref S[563]), (Val)("wild")) && !J.T(J.Get(c_124, N.ready, ref S[564]))) && ((J.T(wantFire_122) && J.Eq(J.Get(J.Get(c_124, N.def, ref S[565]), N.need, ref S[566]), (Val)("fire"))) || (J.T(wantWater_123) && J.Eq(J.Get(J.Get(c_124, N.def, ref S[567]), N.need, ref S[568]), (Val)("water")))))) { _ = J.C(consider_121, J.M(J.M(J.Get(c_124, N.pos, ref S[569]), N.clone, ref S[570]), N.setY, ref S[571], (J.Yn(J.Get(c_124, N.pos, ref S[572]), ref S[573]) + 0.5d)), 0d);
}
} } }
if (J.T(wantWater_123)) { { Arr t43 = J.It(J.Get(self, N.plots, ref S[574])); for (int it43 = 0; it43 < t43.n; it43++) { Val p_125 = t43.a[it43];
{ if ((((J.N(J.Get(p_125, N.g, ref S[576])) >= 0d) && (J.N(J.Get(p_125, N.g, ref S[578])) < 1d)) && (J.N(J.Get(p_125, N.wet, ref S[580])) < 5d))) { _ = J.C(consider_121, J.M(J.M(J.Get(p_125, N.pos, ref S[581]), N.clone, ref S[582]), N.setY, ref S[583], (J.Yn(J.Get(p_125, N.pos, ref S[584]), ref S[585]) + 0.3d)), 0.3d);
}
} } }
}
return default(Val);
}
public static Val Home_23_gust(Val self, Val pl_126, Val f_127) { _ = J.M(self, N.ring, ref S[586], pl_126);
{ Arr t44 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[587]))); for (int it44 = 0; it44 < t44.n; it44++) { Val c_128 = t44.a[it44];
{ if (!J.Eq(J.Get(c_128, N.state, ref S[588]), (Val)("wild"))) { continue;
}
double dx_129 = (J.Xn(J.Get(c_128, N.pos, ref S[589]), ref S[590]) - J.Xn(J.Get(pl_126, N.pos, ref S[591]), ref S[592]));
double dz_130 = (J.Zn(J.Get(c_128, N.pos, ref S[593]), ref S[594]) - J.Zn(J.Get(pl_126, N.pos, ref S[595]), ref S[596]));
double d_131 = Lib.Hypot(dx_129, dz_130);
if ((((d_131 < 11d) && (Math.Abs((J.Yn(J.Get(c_128, N.pos, ref S[601]), ref S[602]) - J.Yn(J.Get(pl_126, N.pos, ref S[603]), ref S[604]))) < 5d)) && ((d_131 < 2.5d) || ((((dx_129 * J.Xn(f_127, ref S[607])) + (dz_130 * J.Zn(f_127, ref S[608]))) / d_131) > 0.35d)))) { _ = J.M(c_128, N.touch, ref S[609], "wind", J.Get(self, N.G, ref S[610]));
}
} } }
return default(Val);
}
public static Val Home_23_interact(Val self, Val pl_132) { Val G_133 = default(Val);
G_133 = J.Get(self, N.G, ref S[611]);
Val st_134 = J.Get(G_133, N.state, ref S[612]);
bool near_135(Val q_136, double r_137) => ((Lib.Hypot((J.Xn(q_136, ref S[617]) - J.Xn(pl_132, ref S[618])), (J.Zn(q_136, ref S[619]) - J.Zn(pl_132, ref S[620]))) < r_137) && (Math.Abs((J.Yn(q_136, ref S[623]) - J.Yn(pl_132, ref S[624]))) < 3d));
{ Arr t45 = J.It(J.Get(self, N.plots, ref S[625])); for (int it45 = 0; it45 < t45.n; it45++) { Val p_138 = t45.a[it45];
{ if (near_135(J.Get(p_138, N.pos, ref S[626]), 2.2d)) { if ((J.N(J.Get(p_138, N.g, ref S[628])) < 0d)) { return J.O(L15, "<span class=\"btn x\">X</span> Plant a glowseed", J.F0((_24) => { _ = J.Set(p_138, N.g, ref S[629], 0d);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = J.M(G_133, N.hintOnce, ref S[630], "plant", "Planted. It grows only while the soil is wet: water it with Tide.", 6d);
_ = J.M(self, N.saveGarden, ref S[631]);
return default(Val);
}));
}
if ((J.N(J.Get(p_138, N.g, ref S[633])) >= 1d)) { return J.O(L15, "<span class=\"btn x\">X</span> Harvest", J.F0((_25) => { _ = J.Set(p_138, N.g, ref S[634], (-1d));
_ = J.M(G_133, N.addMotes, ref S[635], 8d);
_ = M_fx.burst_22(J.M(J.M(J.Get(p_138, N.pos, ref S[636]), N.clone, ref S[637]), N.setY, ref S[638], (J.Yn(J.Get(p_138, N.pos, ref S[639]), ref S[640]) + 1d)), J.O(L6, 30d, 16765562d, 5d, 0.8d, 0.4d));
_ = J.M(self, N.saveGarden, ref S[641]);
return default(Val);
}));
}
}
} } }
{ Arr t46 = J.Walk(J.Get(self, N.v, ref S[642])); for (int it46 = 0; it46 < t46.n; it46++) { string id_139 = J.S(t46.a[it46]);
{ Val v_140 = default(Val);
v_140 = J.GetK(J.Get(self, N.v, ref S[643]), id_139);
if ((J.T(J.Get(v_140, N.atHome, ref S[644])) && near_135(J.Get(J.Get(v_140, N.home, ref S[645]), N.pos, ref S[646]), 2.8d))) { if ((id_139 == "wren")) { return J.O(L15, "<span class=\"btn x\">X</span> Trade with Wren", J.F0((_26) => J.M(self, N.openShop, ref S[647])));
}
if ((id_139 == "moss")) { return J.O(L15, "<span class=\"btn x\">X</span> Read Moss's trial board", J.F0((_27) => J.M(self, N.openBoard, ref S[648])));
}
if ((id_139 == "nell")) { return J.O(L15, "<span class=\"btn x\">X</span> Talk to Nell", J.F0((_28) => J.M(J.Get(G_133, N.ui, ref S[649]), N.say, ref S[650], J.Get(J.Get(v_140, N.d, ref S[651]), N.name, ref S[652]), J.A("Try using a gust of wind on my bells. Go on, make as much noise as you like!", "Sable says it's a bit much before breakfast. I think before breakfast is the best time."))));
}
if ((id_139 == "bram")) { return J.O(L15, "<span class=\"btn x\">X</span> Talk to Bram", J.F0((_29) => J.M(J.Get(G_133, N.ui, ref S[653]), N.say, ref S[654], J.Get(J.Get(v_140, N.d, ref S[655]), N.name, ref S[656]), J.A("Plant a seed in the soil, then water it with your Tide wisp. It'll only grow while the soil's wet, so keep an eye on it.", "When the fruit starts to glow, it's ready to pick, and you'll get a handful of motes for it. Just please keep your fire away from my seedlings!"))));
}
}
} } }
{ Arr t47 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[657]))); for (int it47 = 0; it47 < t47.n; it47++) { Val c_141 = t47.a[it47];
{ if ((J.Eq(J.Get(c_141, N.state, ref S[658]), (Val)("wild")) && near_135(J.Get(c_141, N.pos, ref S[659]), 3d))) { return (J.T(J.Get(c_141, N.ready, ref S[660])) ? J.O(L15, string.Concat("<span class=\"btn x\">X</span> Make friends with the ", J.S(J.Get(J.Get(c_141, N.def, ref S[661]), N.name, ref S[662]))), J.F0((_30) => J.M(self, N.befriend, ref S[663], c_141))) : J.Last(J.M(J.Get(G_133, N.ui, ref S[664]), N.prompt, ref S[665], Val.Null), J.M(G_133, N.hintOnce, ref S[666], ("cwild-" + J.S(J.Get(c_141, N.id, ref S[667]))), string.Concat(J.S(J.Get(J.Get(c_141, N.def, ref S[668]), N.wild, ref S[669])), " ", J.S(J.Get(J.Get(c_141, N.def, ref S[670]), N.tip, ref S[671]))), 7d), Val.Null));
}
} } }
return Val.Null;
}
public static Val Home_23_saveGarden(Val self) { _ = J.Set(J.Get(J.Get(self, N.G, ref S[679]), N.state, ref S[680]), N.garden, ref S[681], J.M(J.Get(self, N.plots, ref S[674]), N.map, ref S[675], J.F1((_32, p_142) => J.O(L16, J.N(J.M(J.Get(p_142, N.g, ref S[676]), N.toFixed, ref S[677], 3d)), Lib.Round(J.N(J.Get(p_142, N.wet, ref S[678])))))));
_ = J.M(J.Get(self, N.G, ref S[682]), N.save, ref S[683]);
return default(Val);
}
public static Val Home_23_openShop(Val self) { Val G_143 = default(Val);
Val s_144 = default(Val);
G_143 = J.Get(self, N.G, ref S[684]);
s_144 = J.Get(G_143, N.state, ref S[685]);
_ = J.M(J.Get(G_143, N.ui, ref S[686]), N.openPause, ref S[687], J.M(J.M(SHOP_19, N.map, ref S[688], J.F1((_34, u_145) => J.O(L17, J.F0((_35) => (Val)((J.T(J.GetK(J.Get(s_144, N.up, ref S[689]), J.Get(u_145, N.id, ref S[690]))) ? string.Concat(J.S(J.Get(u_145, N.name, ref S[691])), " &nbsp;&middot;&nbsp; yours") : string.Concat(new string[] { J.S(J.Get(u_145, N.name, ref S[692])), ": ", J.S(J.Get(u_145, N.desc, ref S[693])), " &nbsp;&middot;&nbsp; ", J.S(J.Get(u_145, N.cost, ref S[694])), " motes" })))), J.F0((_36) => { if (J.T(J.GetK(J.Get(s_144, N.up, ref S[695]), J.Get(u_145, N.id, ref S[696])))) { return default(Val);
}
if ((J.N(J.Get(s_144, N.motes, ref S[699])) < J.Gn(u_145, N.cost, ref S[700]))) { _ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = J.M(J.Get(G_143, N.ui, ref S[701]), N.hint, ref S[702], string.Concat("You need ", J.S((J.Gn(u_145, N.cost, ref S[703]) - J.N(J.Get(s_144, N.motes, ref S[704])))), " more motes for that."), 4d);
return default(Val);
}
_ = J.Set(s_144, N.motes, ref S[707], (J.N(J.Get(s_144, N.motes, ref S[705])) - J.Gn(u_145, N.cost, ref S[706])));
_ = J.SetK(J.Get(s_144, N.up, ref S[710]), J.Get(u_145, N.id, ref S[709]), 1d);
_ = J.M(J.Get(G_143, N.ui, ref S[711]), N.motes, ref S[712], J.Get(s_144, N.motes, ref S[713]));
_ = M_audio.sfx_20((Val)("buy"), default(Val));
_ = J.M(G_143, N.applyUpgrades, ref S[714]);
_ = J.M(G_143, N.save, ref S[715]);
return default(Val);
})))), N.concat, ref S[716], J.A(J.O(L17, J.F0((_37) => (Val)(string.Concat("Leave &nbsp;&middot;&nbsp; you have ", J.S(J.Get(s_144, N.motes, ref S[717])), " motes"))), J.F0((_38) => J.M(J.Get(G_143, N.ui, ref S[718]), N.closePause, ref S[719]))))), "Wren's stall", false);
return default(Val);
}
public static Val Home_23_openBoard(Val self) { Val G_146 = default(Val);
Val s_147 = default(Val);
G_146 = J.Get(self, N.G, ref S[720]);
s_147 = J.Get(G_146, N.state, ref S[721]);
Val Q_148 = J.Get(G_146, N.quests, ref S[722]);
Val rows_149 = J.M(J.M(Lib.Object_keys(TRIAL_NAMES_20), N.filter, ref S[723], J.F1((_40, id_150) => (J.T(J.M(Lib.Regex("^(rime|clock|tide)-", ""), N.test, ref S[724], id_150)) ? (J.NN(out Val t50, J.Get(s_147, N.wonders, ref S[725])) ? J.GetK(t50, J.At(J.M(id_150, N.split, ref S[726], "-"), 0d)) : default(Val)) : (J.T(out Val t51, (Val)(!J.T(J.M(Lib.Regex("^c(inder|spout|raft|hollow)-", ""), N.test, ref S[727], id_150)))) ? t51 : (J.NN(out Val t52, J.Get(s_147, N.wonders, ref S[728])) ? J.Get(t52, N.cinder, ref S[729]) : default(Val)))))), N.map, ref S[730], J.F1((_41, id_151) => J.O(L17, J.F0((_42) => (Val)(string.Concat(J.S(J.GetK(TRIAL_NAMES_20, id_151)), " &nbsp;&middot;&nbsp; ", (J.T(J.GetK(J.Get(s_147, N.solved, ref S[731]), id_151)) ? (J.T(J.GetK(J.Get(s_147, N.blossoms, ref S[732]), id_151)) ? "done" : "solved, blossom waiting") : "not yet"), (J.T(J.GetK(J.Get(s_147, N.runBest, ref S[733]), id_151)) ? string.Concat(" &nbsp;&middot;&nbsp; best ", J.S(J.GetK(J.Get(s_147, N.runBest, ref S[734]), id_151)), " s") : "")))), J.F0((_43) => { return default(Val);
}))));
_ = J.M(rows_149, N.push, ref S[735], J.O(L17, J.F0((_44) => (Val)(string.Concat("Friends: ", J.S(J.M(J.M(Lib.Object_values(CRITTERS_18), N.map, ref S[736], J.F1((_45, c_152) => (J.T(J.GetK(J.Get(s_147, N.critters, ref S[737]), J.M(Lib.Object_keys(CRITTERS_18), N.find, ref S[738], J.F1((_46, k_153) => (Val)(J.Eq(J.GetK(CRITTERS_18, k_153), c_152)))))) ? J.Get(c_152, N.name, ref S[739]) : (Val)("?")))), N.join, ref S[740], " &nbsp;&middot;&nbsp; "))))), J.F0((_47) => { return default(Val);
})));
_ = J.M(rows_149, N.push, ref S[741], J.O(L17, J.F0((_48) => (Val)("Leave")), J.F0((_49) => J.M(J.Get(G_146, N.ui, ref S[742]), N.closePause, ref S[743]))));
_ = J.M(J.Get(G_146, N.ui, ref S[744]), N.openPause, ref S[745], rows_149, string.Concat(new string[] { "Moss's board · ", J.S(J.M(Q_148, N.count, ref S[746])), " of ", J.S(J.Len(J.Get(Q_148, N.all, ref S[747]))), " blossoms" }), false);
_ = J.Set(J.Get(J.Get(G_146, N.ui, ref S[750]), N.pause, ref S[751]), N.sel, ref S[752], (J.Len(rows_149) - 1d));
_ = J.M(J.Get(G_146, N.ui, ref S[753]), N.drawPause, ref S[754]);
return default(Val);
}
public static Val Home_23_beams(Val self) { Val G_154 = default(Val);
G_154 = J.Get(self, N.G, ref S[755]);
Val st_155 = J.Get(G_154, N.state, ref S[756]);
if ((J.T(J.Get(J.Get(st_155, N.up, ref S[757]), N.compass, ref S[758])) && !J.T(J.Get(self, N.trialBeams, ref S[759])))) { _ = J.Set(self, N.trialBeams, ref S[760], J.A());
{ Arr t54 = J.Walk(J.Get(J.Get(G_154, N.quests, ref S[761]), N.blossoms, ref S[762])); for (int it54 = 0; it54 < t54.n; it54++) { string id_156 = J.S(t54.a[it54]);
{ Val b_157 = M_entities.beacon_35(16765562d);
_ = J.Set(J.Get(b_157, N.material, ref S[764]), N.opacity, ref S[765], 0.14d);
_ = J.M(J.Get(b_157, N.position, ref S[766]), N.copy, ref S[767], J.Get(J.GetK(J.Get(J.Get(G_154, N.quests, ref S[768]), N.blossoms, ref S[769]), id_156), N.pos, ref S[770]));
_ = J.Set(J.Get(b_157, N.userData, ref S[772]), N.id, ref S[773], id_156);
_ = J.M(J.Get(G_154, N.scene, ref S[774]), N.add, ref S[775], b_157);
_ = J.M(J.Get(self, N.trialBeams, ref S[776]), N.push, ref S[777], b_157);
} } }
}
if ((J.T(J.Get(J.Get(st_155, N.up, ref S[778]), N.bell, ref S[779])) && !J.T(J.Get(self, N.sparkBeams, ref S[780])))) { _ = J.Set(self, N.sparkBeams, ref S[791], J.M(J.Get(G_154, N.sparks, ref S[781]), N.map, ref S[782], J.F1((_51, sp_158) => { Val b_159 = M_entities.beacon_35(16752324d);
_ = J.Set(J.Get(b_159, N.material, ref S[784]), N.opacity, ref S[785], 0.1d);
_ = J.M(J.Get(b_159, N.position, ref S[786]), N.copy, ref S[787], J.Get(sp_158, N.pos, ref S[788]));
_ = J.M(J.Get(G_154, N.scene, ref S[789]), N.add, ref S[790], b_159);
return b_159;
})));
}
return default(Val);
}
public static Val Home_23_update(Val self, Val dt_160) { Val G_161 = default(Val);
G_161 = J.Get(self, N.G, ref S[792]);
Val st_162 = J.Get(G_161, N.state, ref S[793]);
Val pl_163 = J.Get(J.Get(G_161, N.player, ref S[794]), N.pos, ref S[795]);
if (!J.T(J.Get(J.Get(self, N.camp, ref S[796]), N.lit, ref S[797]))) { _ = J.M(J.Get(self, N.camp, ref S[798]), N.light, ref S[799], G_161, true);
}
{ Arr t58 = J.It(Lib.Object_values(J.Get(self, N.v, ref S[800]))); for (int it58 = 0; it58 < t58.n; it58++) { Val v_164 = t58.a[it58];
{ if (J.T(J.Get(v_164, N.home, ref S[801]))) { _ = J.M(J.Get(v_164, N.home, ref S[802]), N.update, ref S[803], dt_160, G_161);
}
} } }
if (J.T(J.Get(self, N.chimes, ref S[804]))) { { Arr t59 = J.It(J.Get(self, N.chimes, ref S[805])); for (int it59 = 0; it59 < t59.n; it59++) { Val c_165 = t59.a[it59];
{ _ = J.Set(c_165, N.k, ref S[807], Lib.Max(0d, (J.N(J.Get(c_165, N.k, ref S[806])) - (J.N(dt_160) * 0.6d))));
_ = J.Set(J.Get(J.Get(c_165, N.o, ref S[815]), N.rotation, ref S[816]), N.x, ref S[817], (((Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_161, N.time, ref S[810])) * 9d)), J.Get(c_165, N.i, ref S[811])))) * 0.55d) * J.N(J.Get(c_165, N.k, ref S[812]))) + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(G_161, N.time, ref S[813])) * 1.1d)), J.Get(c_165, N.i, ref S[814])))) * 0.03d)));
if (((J.N(J.Get(c_165, N.wait, ref S[819])) > 0d) && (J.Set(c_165, N.wait, ref S[823], (J.N(J.Get(c_165, N.wait, ref S[822])) - J.N(dt_160))) <= 0d))) { _ = J.Set(c_165, N.k, ref S[824], 1d);
_ = M_audio.bell_26(J.Add(J.GetK(J.A(0d, 4d, 7d, 12d, 16d), J.Get(c_165, N.i, ref S[825])), (Val)((J.T(J.Get(self, N.up, ref S[826])) ? 0d : (-5d)))), 0.8d);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_165, N.o, ref S[827]), N.getWorldPosition, ref S[828], (Val)new Three.Vector3()), N.setY, ref S[829], (J.Yn(J.Get(J.Get(J.Get(c_165, N.o, ref S[830]), N.parent, ref S[831]), N.position, ref S[832]), ref S[833]) + 1.9d)), J.O(L6, 8d, 16770728d, 2.5d, 0.6d, 0.3d));
}
} } }
}
{ Arr t61 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[834]))); for (int it61 = 0; it61 < t61.n; it61++) { Val c_166 = t61.a[it61];
{ _ = J.M(c_166, N.update, ref S[835], dt_160, G_161);
} } }
{ Arr t62 = J.It(J.Get(self, N.plots, ref S[836])); for (int it62 = 0; it62 < t62.n; it62++) { Val p_167 = t62.a[it62];
{ _ = J.M(p_167, N.update, ref S[837], dt_160, G_161);
} } }
if ((J.T(J.Len(J.Get(self, N.plots, ref S[838]))) && (J.N(J.Set(self, N.saveT, ref S[842], J.Add((J.T(out Val t64, J.Get(self, N.saveT, ref S[841])) ? t64 : (Val)(0d)), dt_160))) > 10d))) { _ = J.Set(self, N.saveT, ref S[843], 0d);
_ = J.M(self, N.saveGarden, ref S[844]);
}
if (J.T(J.Get(self, N.trialBeams, ref S[845]))) { { Arr t65 = J.It(J.Get(self, N.trialBeams, ref S[846])); for (int it65 = 0; it65 < t65.n; it65++) { Val b_168 = t65.a[it65];
{ _ = J.Set(b_168, N.visible, ref S[850], !J.T(J.GetK(J.Get(st_162, N.solved, ref S[847]), J.Get(J.Get(b_168, N.userData, ref S[848]), N.id, ref S[849]))));
} } }
}
if (J.T(J.Get(self, N.sparkBeams, ref S[851]))) { _ = J.M(J.Get(self, N.sparkBeams, ref S[852]), N.forEach, ref S[853], J.F2((_53, b_169, i_170) => { _ = J.Set(b_169, N.visible, ref S[856], !J.T(J.Get(J.GetK(J.Get(G_161, N.sparks, ref S[854]), i_170), N.taken, ref S[855])));
return default(Val);
}));
}
_ = J.Set(self, N.giftT, ref S[858], (J.Gn(self, N.giftT, ref S[857]) - J.N(dt_160)));
if ((((J.T(J.Get(J.Get(st_162, N.critters, ref S[859]), N.pup, ref S[860])) && J.Eq(J.Get(G_161, N.region, ref S[861]), (Val)("home"))) && J.T(J.Get(self, N.wasAway, ref S[862]))) && (J.Gn(self, N.giftT, ref S[864]) <= 0d))) { _ = J.Set(self, N.giftT, ref S[865], 90d);
Val c_171 = J.Get(J.Get(self, N.critters, ref S[866]), N.pup, ref S[867]);
{ double i_172 = 0d;
for (; (i_172 < 4d); i_172++) { { _ = J.M(J.Get(G_161, N.motes, ref S[868]), N.add, ref S[869], J.M(v3_16, N.set, ref S[870], (J.Xn(J.Get(c_171, N.pos, ref S[871]), ref S[872]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(c_171, N.pos, ref S[873]), ref S[874]) + 1d), (J.Zn(J.Get(c_171, N.pos, ref S[875]), ref S[876]) + ((Lib.Random() - 0.5d) * 2d))), false);
} } }
_ = J.M(J.Get(G_161, N.ui, ref S[877]), N.hint, ref S[878], "Emberpup dug something up for you.", 4d);
}
_ = J.Set(self, N.wasAway, ref S[880], !J.Eq(J.Get(G_161, N.region, ref S[879]), (Val)("home")));
return default(Val);
}
public static Val Home_23_journal(Val self) { Val st_173 = J.Get(J.Get(self, N.G, ref S[881]), N.state, ref S[882]);
return (Val)(string.Concat(new string[] { "Villagers ", J.S(J.KeyN((J.T(out Val t66, J.Get(st_173, N.villagers, ref S[883])) ? t66 : (Val)J.O0()))), "/4 &nbsp;&middot;&nbsp; Friends ", J.S(J.KeyN((J.T(out Val t67, J.Get(st_173, N.critters, ref S[884])) ? t67 : (Val)J.O0()))), "/5" }));
}
}
}
