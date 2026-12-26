// Written by unity/tools/translate from src/home.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_home {
static readonly Site[] S = new Site[937];
static readonly Lit L0 = new Lit(N.bram, N.wren, N.moss);
static readonly Lit L1 = new Lit(N.name, N.isle, N.at, N.home, N.trap, N.found, N.hint);
static readonly Lit L2 = new Lit(N.pup, N.puff, N.hop, N.moth, N.skit);
static readonly Lit L3 = new Lit(N.name, N.isle, N.at, N.col, N.ear, N.need, N.perk, N.wild, N.tip);
static readonly Lit L4 = new Lit(N.id, N.name, N.desc, N.cost);
static readonly Lit L5 = new Lit(N.s1628_, N.s1629_, N.s1630_, N.s1631_, N.s1632_, N.s1633_, N.s1634_, N.s1635_, N.s1636_, N.s1637_, N.s1638_, N.s1639_, N.s1640_, N.s1641_, N.s1642_, N.s1643_, N.s1644_, N.s1645_, N.s1646_, N.s1647_, N.s1648_, N.s1649_, N.s1650_, N.s1651_, N.s1652_, N.s1653_, N.s1654_);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L7 = new Lit(N.x, N.y, N.z);
static readonly Lit L8 = new Lit(N.color, N.life, N.size);
static readonly Lit L9 = new Lit(N.color);
static readonly Lit L10 = new Lit(N.id, N.d, N.k, N.col, N.freed, N.trap);
static readonly Lit L11 = new Lit(N.color, N.emissive, N.emissiveIntensity, N.roughness, N.transparent, N.opacity, N.flatShading);
static readonly Lit L12 = new Lit(N.ice, N.col, N.melt);
static readonly Lit L13 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L14 = new Lit(N.html, N.act);
static readonly Lit L15 = new Lit(N.g, N.wet);
static readonly Lit L16 = new Lit(N.label, N.act);
public static Val v3_17;
public static Val VILLAGERS_19;
public static Val CRITTERS_20;
public static Val SHOP_21;
public static Val TRIAL_NAMES_22;
public static readonly Cls Critter_23 = new Cls("Critter");
public static readonly Cls Plot_24 = new Cls("Plot");
public static readonly Cls Home_25 = new Cls("Home");
static Arr kept97;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_17 = default(Val); VILLAGERS_19 = default(Val); CRITTERS_20 = default(Val); SHOP_21 = default(Val); TRIAL_NAMES_22 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_beasts.Init();
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_entities.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_17 = (Val)new Three.Vector3();
VILLAGERS_19 = J.O(L0, J.O(L1, "Bram, the gardener", "main", J.A("main", (-24d), 36d), J.A("home", (-11d), 1.5d), "thorns", J.A("Is someone there? The thorns grew up around me while I slept. I could not find a way out.", "Fire! Of course. Thank you, thank you.", "I am going to Lantern Rest. Come and see me there: I will dig a garden, and you can help it grow."), "Someone is shut inside a ring of thorns."), J.O(L1, "Wren, the trader", "mist", J.A("mist", 22d, (-8d)), J.A("home", 12.5d, (-1.5d)), "ice", J.A("Brr. Brrrr. How long was I in there? The whole shore froze over in one night.", "I trade things. Useful things. Shiny things. Meet me at Lantern Rest and bring motes."), "Someone is frozen inside that block of ice."), J.O(L1, "Moss, the record keeper", "dusk", J.A("dusk", (-20d), (-30d)), J.A("home", (-4.5d), 7.5d), "cold", J.A("Light! Real light. I lost my lantern on the moor and could not find my way back in the dark.", "I keep records. Of everything. I will put up a board at Lantern Rest for every trial on the isles, and your best times."), "Someone is huddled by a cold campfire. It needs fire."));
CRITTERS_20 = J.O(L2, J.O(L3, "Emberpup", "main", J.A("main", 14d, (-40d)), 16751194d, 16765066d, "fire", "digs up a few motes for you whenever you come home", "A tiny pup, shivering with cold.", "It is shivering. Something warm would help."), J.O(L3, "Mudpuff", "mist", J.A("mist", (-30d), (-4d)), 9071178d, 6990079d, "water", "keeps the garden wet twice as long", "A dried-out little puff of mud, too stiff to move.", "It has dried out completely. It needs water."), J.O(L3, "Thistlehop", "gale", J.A("gale", 24d, (-20d)), 12577023d, 16777215d, "wind", "your gust-hop throws you higher", "A fluffy seed with feet. It looks like it wants to fly.", "It is waiting for a breeze. Give it one."), J.O(L3, "Glowmoth", "dusk", J.A("dusk", (-33d), 10d), 16773288d, 16763110d, "light", "the dark of Duskmoor wears you down more slowly", "A moth that glows faintly. It only settles near a lit lantern.", "It will only come to you inside lamp light."), J.O(L3, "Skitter", "hush", J.A("hush", 16d, (-12d)), 10128127d, 16765562d, "catch", "motes fly to you from further away", "A quick little thing. It runs if you walk up to it.", "Too quick to walk up to. Dodge into it."));
SHOP_21 = J.A(J.O(L4, "compass", "Trial lanterns", "a beam of light over every trial you have not solved", 35d), J.O(L4, "bell", "Sparkling bell", "lost sparklings show a faint pink beam", 45d), J.O(L4, "boots", "Wind-sole boots", "run a little faster", 60d));
TRIAL_NAMES_22 = J.O(L5, "Emberfall torches", "Emberfall plates", "Emberfall hill run", "Mistmere pinwheels", "Mistmere gloom nest", "Mistmere basins", "Galecrest sky run", "Galecrest plates", "Duskmoor torches", "Duskmoor gloom nest", "Hushpeak fire, water and wind", "Hushpeak ring run", "Emberfall watchtower", "Mistmere thirsty grove", "Galecrest boulders", "Duskmoor fire bowls", "Emberfall Great Ember Tree", "Mistmere fishing", "Galecrest wind harp", "Duskmoor star stones", "Cinderglass ridge", "Rimehollow ice spire", "Clockroot tower bell", "Tidewell sea stack", "Spoutfield chimney", "Pumice Drift islet", "Cinder Hollow spire");
Critter_23.Setup(default(Val));
Critter_23.ctor = (Fn)J.F3(Critter_23_ctor).o;
Critter_23.Method(N.touch, J.F2(Critter_23_touch));
Critter_23.Method(N.update, J.F2(Critter_23_update));
Plot_24.Setup(default(Val));
Plot_24.ctor = (Fn)J.F3(Plot_24_ctor).o;
Plot_24.Method(N.update, J.F2(Plot_24_update));
Home_25.Setup(default(Val));
Home_25.ctor = (Fn)J.F1(Home_25_ctor).o;
Home_25.Method(N.restore, J.F0(Home_25_restore));
Home_25.Method(N.apply, J.F0(Home_25_apply));
Home_25.Method(N.freeTrap, J.F2(Home_25_freeTrap));
Home_25.Method(N.moveHome, J.F2(Home_25_moveHome));
Home_25.Method(N.befriend, J.F1(Home_25_befriend));
Home_25.Method(N.critterHome, J.F1(Home_25_critterHome));
Home_25.Method(N.fireAt, J.F2(Home_25_fireAt));
Home_25.Method(N.waterAt, J.F2(Home_25_waterAt));
Home_25.Method(N.targets, J.F3(Home_25_targets));
Home_25.Method(N.gust, J.F2(Home_25_gust));
Home_25.Method(N.interact, J.F1(Home_25_interact));
Home_25.Method(N.saveGarden, J.F0(Home_25_saveGarden));
Home_25.Method(N.openShop, J.F0(Home_25_openShop));
Home_25.Method(N.openBoard, J.F0(Home_25_openBoard));
Home_25.Method(N.beams, J.F0(Home_25_beams));
Home_25.Method(N.update, J.F1(Home_25_update));
Home_25.Method(N.journal, J.F0(Home_25_journal));
return default(Val);
}
public static Val Critter_23_ctor(Val self, Val id_28, Val def_29, Val scene_30) { _ = J.Set(self, N.id, ref S[0], id_28);
_ = J.Set(self, N.def, ref S[1], def_29);
_ = J.Set(self, N.state, ref S[2], "wild");
_ = J.Set(self, N.ready, ref S[5], (J.Eq(J.Get(def_29, N.need, ref S[3]), (Val)("light")) || J.Eq(J.Get(def_29, N.need, ref S[4]), (Val)("catch"))));
_ = J.Set(self, N.t, ref S[6], (Lib.Random() * 9d));
_ = J.Set(self, N.pos, ref S[8], J.CSN(M_world.P_134_v, default(Val), J.A0().AddAll(J.Get(def_29, N.at, ref S[7]))));
_ = J.Set(self, N.spot, ref S[11], J.M(J.Get(self, N.pos, ref S[9]), N.clone, ref S[10]));
_ = J.Set(self, N.dir, ref S[12], (Lib.Random() * 6d));
Val g_31 = (Val)new Three.Group();
_ = J.Set(self, N.look, ref S[13], J.CS(J.GetK(J.Tmp(out Val t2, M_beasts.FRIENDS_18), id_28), t2));
_ = J.M(J.Get(J.Get(J.Get(self, N.look, ref S[14]), N.obj, ref S[15]), N.scale, ref S[16]), N.setScalar, ref S[17], 1.55d);
_ = J.M(g_31, N.add, ref S[18], J.Get(J.Get(self, N.look, ref S[19]), N.obj, ref S[20]));
_ = J.Set(self, N.glow, ref S[22], M_fx.glowSprite_24(J.Get(def_29, N.col, ref S[21]), 1.8d, (J.Eq(id_28, (Val)("moth")) ? 0.4d : 0.16d)));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[25]), N.position, ref S[26]), N.y, ref S[27], 0.5d);
_ = J.M(g_31, N.add, ref S[28], J.Get(self, N.glow, ref S[29]));
_ = J.M(J.Get(g_31, N.position, ref S[30]), N.copy, ref S[31], J.Get(self, N.pos, ref S[32]));
_ = J.M(scene_30, N.add, ref S[33], g_31);
_ = J.Set(self, N.obj, ref S[34], g_31);
return default(Val);
}
public static Val Critter_23_touch(Val self, Val kind_32, Val G_33) { if (((J.Eq(J.Get(self, N.state, ref S[35]), (Val)("wild")) && !J.T(J.Get(self, N.ready, ref S[36]))) && J.Eq(kind_32, J.Get(J.Get(self, N.def, ref S[37]), N.need, ref S[38])))) { _ = J.Set(self, N.ready, ref S[39], true);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[40]), N.clone, ref S[41]), N.setY, ref S[42], (J.Yn(J.Get(self, N.pos, ref S[43]), ref S[44]) + 0.6d)), J.O(L6, 30d, J.Get(J.Get(self, N.def, ref S[45]), N.col, ref S[46]), 4d, 0.8d, 0.4d));
_ = J.M(G_33, N.hintOnce, ref S[47], ("critter-" + J.S(J.Get(self, N.id, ref S[48]))), string.Concat("The ", J.S(J.Get(J.Get(self, N.def, ref S[49]), N.name, ref S[50])), " perks up. Go and say hello."), 6d);
}
return default(Val);
}
public static Val Critter_23_update(Val self, Val dt_34, Val G_35) { _ = J.Set(self, N.t, ref S[52], J.Add(J.Get(self, N.t, ref S[51]), dt_34));
Val pl_36 = J.Get(G_35, N.player, ref S[53]);
Val p_37 = J.Get(self, N.pos, ref S[54]);
double d_38 = Lib.Hypot((J.Xn(J.Get(pl_36, N.pos, ref S[55]), ref S[56]) - J.Xn(p_37, ref S[57])), (J.Zn(J.Get(pl_36, N.pos, ref S[58]), ref S[59]) - J.Zn(p_37, ref S[60])));
double hop_39 = 0d;
if (J.Eq(J.Get(self, N.state, ref S[61]), (Val)("wild"))) { if (J.Eq(J.Get(J.Get(self, N.def, ref S[62]), N.need, ref S[63]), (Val)("light"))) { Val lit_40 = (J.T(out Val t4, J.M(G_35, N.inLight, ref S[64], J.X(p_37, ref S[65]), J.Z(p_37, ref S[66]))) ? t4 : J.M(G_35, N.inLight, ref S[67], J.X(J.Get(pl_36, N.pos, ref S[68]), ref S[69]), J.Z(J.Get(pl_36, N.pos, ref S[70]), ref S[71])));
_ = J.Set(self, N.ready, ref S[72], lit_40);
_ = J.Set(J.Get(self, N.obj, ref S[76]), N.visible, ref S[77], (J.T(out Val t6, (J.T(out Val t7, lit_40) ? t7 : (Val)((d_38 > 12d)))) ? t6 : (Val)((Lib.Sin((J.N(J.Get(self, N.t, ref S[75])) * 3d)) > 0d))));
_ = J.Set(p_37, N.y, ref S[81], ((J.Yn(J.Get(self, N.spot, ref S[78]), ref S[79]) + 1d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[80])) * 4d)) * 0.3d)));
} else if (J.Eq(J.Get(J.Get(self, N.def, ref S[82]), N.need, ref S[83]), (Val)("catch"))) { if (((d_38 < 6d) && (J.Gn(pl_36, N.dodgeT, ref S[85]) <= 0d))) { double a_44 = Lib.Atan2((J.Xn(p_37, ref S[86]) - J.Xn(J.Get(pl_36, N.pos, ref S[87]), ref S[88])), (J.Zn(p_37, ref S[89]) - J.Zn(J.Get(pl_36, N.pos, ref S[90]), ref S[91])));
_ = J.Set(self, N.dir, ref S[92], a_44);
} else { _ = J.Set(self, N.dir, ref S[94], J.Add(J.Get(self, N.dir, ref S[93]), (Val)((((Lib.Random() - 0.5d) * J.N(dt_34)) * 2d))));
}
double sp_41 = ((d_38 < 6d) ? 7.5d : 1.2d);
double nx_42 = (J.Xn(p_37, ref S[95]) + ((Lib.Sin(J.N(J.Get(self, N.dir, ref S[96]))) * sp_41) * J.N(dt_34)));
double nz_43 = (J.Zn(p_37, ref S[97]) + ((Lib.Cos(J.N(J.Get(self, N.dir, ref S[98]))) * sp_41) * J.N(dt_34)));
if ((Lib.Hypot((nx_42 - J.Xn(J.Get(self, N.spot, ref S[103]), ref S[104])), (nz_43 - J.Zn(J.Get(self, N.spot, ref S[105]), ref S[106]))) < 11d)) { _ = J.Set(p_37, N.x, ref S[107], nx_42);
_ = J.Set(p_37, N.z, ref S[108], nz_43);
} else { _ = J.Set(self, N.dir, ref S[110], J.Add(J.Get(self, N.dir, ref S[109]), (Val)(2d)));
}
_ = J.Set(p_37, N.y, ref S[122], J.Y(M_world.P_134(J.At(J.Get(J.Get(self, N.def, ref S[111]), N.at, ref S[112]), 0d), (J.Xn(p_37, ref S[113]) - J.Xn(M_world.P_134(J.At(J.Get(J.Get(self, N.def, ref S[114]), N.at, ref S[115]), 0d), 0d, 0d, 0d), ref S[116])), (J.Zn(p_37, ref S[117]) - J.Zn(M_world.P_134(J.At(J.Get(J.Get(self, N.def, ref S[118]), N.at, ref S[119]), 0d), 0d, 0d, 0d), ref S[120])), 0d), ref S[121]));
_ = (hop_39 = (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[123])) * 14d))) * 0.3d));
if (((J.Gn(pl_36, N.dodgeT, ref S[125]) > 0d) && (d_38 < 1.8d))) { _ = J.Set(self, N.state, ref S[126], "caught");
_ = J.Set(self, N.ready, ref S[127], true);
_ = J.M(J.Get(G_35, N.home, ref S[128]), N.befriend, ref S[129], self);
return default(Val);
}
} else { double shiver_45 = (J.T(J.Get(self, N.ready, ref S[130])) ? 0d : (Lib.Sin((J.N(J.Get(self, N.t, ref S[131])) * 40d)) * 0.04d));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[134]), N.rotation, ref S[135]), N.z, ref S[136], shiver_45);
}

} else { _ = J.Set(self, N.dir, ref S[138], J.Add(J.Get(self, N.dir, ref S[137]), (Val)((((Lib.Random() - 0.5d) * J.N(dt_34)) * 2d))));
double nx_46 = (J.Xn(p_37, ref S[139]) + ((Lib.Sin(J.N(J.Get(self, N.dir, ref S[140]))) * J.N(dt_34)) * 1.4d));
double nz_47 = (J.Zn(p_37, ref S[141]) + ((Lib.Cos(J.N(J.Get(self, N.dir, ref S[142]))) * J.N(dt_34)) * 1.4d));
if ((Lib.Hypot((nx_46 - J.Xn(J.Get(self, N.spot, ref S[147]), ref S[148])), (nz_47 - J.Zn(J.Get(self, N.spot, ref S[149]), ref S[150]))) < 3d)) { _ = J.Set(p_37, N.x, ref S[151], nx_46);
_ = J.Set(p_37, N.z, ref S[152], nz_47);
_ = (hop_39 = (Math.Abs(Lib.Sin((J.N(J.Get(self, N.t, ref S[153])) * 8d))) * 0.2d));
} else { _ = J.Set(self, N.dir, ref S[155], J.Add(J.Get(self, N.dir, ref S[154]), (Val)(2d)));
}
if (J.Eq(J.Get(self, N.id, ref S[156]), (Val)("moth"))) { _ = J.Set(p_37, N.y, ref S[160], ((J.Yn(J.Get(self, N.spot, ref S[157]), ref S[158]) + 1.2d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[159])) * 3d)) * 0.3d)));
}
}
_ = J.M(J.Get(self, N.look, ref S[161]), N.tick, ref S[162], J.Get(self, N.t, ref S[163]), (hop_39 > 0d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[164]), N.position, ref S[165]), N.set, ref S[166], J.X(p_37, ref S[167]), (J.Yn(p_37, ref S[168]) + hop_39), J.Z(p_37, ref S[169]));
_ = J.Set(J.Get(J.Get(self, N.obj, ref S[182]), N.rotation, ref S[183]), N.y, ref S[184], ((((d_38 < 6d) && !J.Eq(J.Get(self, N.state, ref S[172]), (Val)("caught"))) && !J.Eq(J.Get(J.Get(self, N.def, ref S[173]), N.need, ref S[174]), (Val)("catch"))) ? (Val)(Lib.Atan2((J.Xn(J.Get(pl_36, N.pos, ref S[175]), ref S[176]) - J.Xn(p_37, ref S[177])), (J.Zn(J.Get(pl_36, N.pos, ref S[178]), ref S[179]) - J.Zn(p_37, ref S[180])))) : J.Get(self, N.dir, ref S[181])));
if (((J.T(J.Get(self, N.ready, ref S[185])) && J.Eq(J.Get(self, N.state, ref S[186]), (Val)("wild"))) && (Lib.Random() < (J.N(dt_34) * 3d)))) { _ = M_fx.spawn_19(J.M(v3_17, N.set, ref S[187], J.X(p_37, ref S[188]), (J.Yn(p_37, ref S[189]) + 1.1d), J.Z(p_37, ref S[190])), J.O(L7, 0d, 1d, 0d), J.O(L8, 16769162d, 0.6d, 0.2d));
}
return default(Val);
}
public static Val Plot_24_ctor(Val self, Val i_48, Val pos_49, Val scene_50) { _ = J.Set(self, N.i, ref S[191], i_48);
_ = J.Set(self, N.pos, ref S[193], J.M(pos_49, N.clone, ref S[192]));
_ = J.Set(self, N.g, ref S[194], (-1d));
_ = J.Set(self, N.wet, ref S[195], 0d);
Val soil_51 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.2d, 0.3d, 2.2d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L9, 5914154d))));
_ = J.Set(J.Tmp(out Val t10, J.M(J.Get(soil_51, N.position, ref S[196]), N.copy, ref S[197], pos_49)), N.y, ref S[199], (J.Yn(t10, ref S[198]) + 0.1d));
_ = J.Set(soil_51, N.receiveShadow, ref S[200], true);
_ = J.M(scene_50, N.add, ref S[201], soil_51);
_ = J.Set(self, N.soil, ref S[202], soil_51);
_ = J.Set(self, N.plant, ref S[203], (Val)new Three.Group());
_ = J.Set(J.Tmp(out Val t11, J.M(J.Get(J.Get(self, N.plant, ref S[204]), N.position, ref S[205]), N.copy, ref S[206], pos_49)), N.y, ref S[208], (J.Yn(t11, ref S[207]) + 0.25d));
_ = J.M(scene_50, N.add, ref S[209], J.Get(self, N.plant, ref S[210]));
Val stem_52 = (Val)new Three.MeshLambertMaterial(J.O(L9, 6996554d));
{ double k_53 = 0d;
for (; (k_53 < 3d); k_53++) { { Val m_54 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.18d, 1d, 5d), stem_52);
_ = J.M(J.Get(m_54, N.position, ref S[211]), N.set, ref S[212], ((k_53 - 1d) * 0.6d), 0.5d, (((k_53 % 2d) * 0.4d) - 0.2d));
_ = J.M(J.Get(self, N.plant, ref S[213]), N.add, ref S[214], m_54);
} } }
_ = J.Set(self, N.fruit, ref S[215], J.A());
{ double k_55 = 0d;
for (; (k_55 < 3d); k_55++) { { Val f_56 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.2d, 8d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L9, 16765562d)));
_ = J.M(J.Get(f_56, N.position, ref S[216]), N.set, ref S[217], ((k_55 - 1d) * 0.6d), 1.05d, (((k_55 % 2d) * 0.4d) - 0.2d));
_ = J.M(f_56, N.add, ref S[218], M_fx.glowSprite_24((Val)(16765562d), 1.2d, 0.5d));
_ = J.M(J.Get(self, N.plant, ref S[219]), N.add, ref S[220], f_56);
_ = J.M(J.Get(self, N.fruit, ref S[221]), N.push, ref S[222], f_56);
} } }
return default(Val);
}
public static Val Plot_24_update(Val self, Val dt_57, Val G_58) { if ((((J.N(J.Get(self, N.g, ref S[224])) >= 0d) && (J.N(J.Get(self, N.g, ref S[226])) < 1d)) && (J.N(J.Get(self, N.wet, ref S[228])) > 0d))) { _ = J.Set(self, N.g, ref S[230], Lib.Min(1d, J.N(J.Add(J.Get(self, N.g, ref S[229]), (Val)((J.N(dt_57) / 45d))))));
if ((J.N(J.Get(self, N.g, ref S[232])) >= 1d)) { _ = M_audio.sfx_20((Val)("twinkle"), 0.8d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.pos, ref S[233]), N.clone, ref S[234]), N.setY, ref S[235], (J.Yn(J.Get(self, N.pos, ref S[236]), ref S[237]) + 1d)), J.O(L6, 20d, 16765562d, 3d, 0.8d, 0.35d));
}
}
_ = J.Set(self, N.wet, ref S[239], Lib.Max(0d, (J.N(J.Get(self, N.wet, ref S[238])) - J.N(dt_57))));
_ = J.M(J.Get(J.Get(J.Get(self, N.soil, ref S[240]), N.material, ref S[241]), N.color, ref S[242]), N.setHex, ref S[243], ((J.N(J.Get(self, N.wet, ref S[245])) > 0d) ? 3810840d : 5914154d));
_ = J.Set(J.Get(self, N.plant, ref S[249]), N.visible, ref S[250], (J.N(J.Get(self, N.g, ref S[248])) >= 0d));
double s_59 = (0.25d + (0.75d * Lib.Max(0d, J.N(J.Get(self, N.g, ref S[251])))));
_ = J.M(J.Get(J.Get(self, N.plant, ref S[252]), N.scale, ref S[253]), N.set, ref S[254], s_59, s_59, s_59);
{ Arr t13 = J.It(J.Get(self, N.fruit, ref S[255])); for (int it13 = 0; it13 < t13.n; it13++) { Val f_60 = t13.a[it13];
{ _ = J.Set(f_60, N.visible, ref S[258], (J.N(J.Get(self, N.g, ref S[257])) >= 1d));
} } }
if (((((J.N(J.Get(self, N.wet, ref S[260])) > 0d) && (J.N(J.Get(self, N.g, ref S[262])) >= 0d)) && (J.N(J.Get(self, N.g, ref S[264])) < 1d)) && (Lib.Random() < (J.N(dt_57) * 2d)))) { _ = M_fx.spawn_19(J.M(v3_17, N.set, ref S[265], (J.Xn(J.Get(self, N.pos, ref S[266]), ref S[267]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(self, N.pos, ref S[268]), ref S[269]) + 0.4d), (J.Zn(J.Get(self, N.pos, ref S[270]), ref S[271]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L7, 0d, 0.6d, 0d), J.O(L8, 10217594d, 0.8d, 0.2d));
}
return default(Val);
}
public static Val Home_25_ctor(Val self, Val G_61) { _ = J.Set(self, N.G, ref S[272], G_61);
Val s_62 = J.Get(G_61, N.scene, ref S[273]);
Val st_63 = J.Get(G_61, N.state, ref S[274]);
_ = J.Set(self, N.v, ref S[275], (Val)J.O0());
_ = J.Set(self, N.critters, ref S[276], (Val)J.O0());
_ = J.Set(self, N.plots, ref S[277], J.A());
_ = J.Set(self, N.giftT, ref S[278], 0d);
{ Arr t14 = J.Walk(VILLAGERS_19); for (int it14 = 0; it14 < t14.n; it14++) { string id_64 = J.S(t14.a[it14]);
{ Val d_65 = J.GetK(VILLAGERS_19, id_64);
Val pos_66 = J.CSN(M_world.P_134_v, default(Val), J.A0().AddAll(J.Get(d_65, N.at, ref S[279])));
Val k_67 = J.New((Val)M_entities.Keeper_89, ("v-" + id_64), pos_66, s_62);
Val col_68 = J.At(M_world.colliders_141, (J.Len(M_world.colliders_141) - 1d));
Val v_69 = J.O(L10, id_64, d_65, k_67, col_68, false, Val.Null);
if (J.Eq(J.Get(d_65, N.trap, ref S[280]), (Val)("thorns"))) { _ = J.Set(v_69, N.trap, ref S[281], J.A());
{ double i_70 = 0d;
for (; (i_70 < 8d); i_70++) { { double a_71 = ((i_70 / 8d) * 6.283d);
Val b_72 = J.New((Val)M_entities.Bramble_58, M_world.PA_136(J.At(J.Get(d_65, N.at, ref S[282]), 0d), J.N(J.At(J.Get(d_65, N.at, ref S[283]), 1d)), J.N(J.At(J.Get(d_65, N.at, ref S[284]), 2d)), (Lib.Cos(a_71) * 3.2d), (Lib.Sin(a_71) * 3.2d), 0d), s_62, Lib.Math_random_v, 3d);
_ = J.M(J.Get(G_61, N.brambles, ref S[285]), N.push, ref S[286], b_72);
_ = J.M(J.Get(v_69, N.trap, ref S[287]), N.push, ref S[288], b_72);
} } }
}
if (J.Eq(J.Get(d_65, N.trap, ref S[289]), (Val)("ice"))) { Val ice_73 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(1.6d, 0d), M_shaders.shiny_9(J.O(L11, 13955583d, 4159664d, 0.5d, 0.1d, true, 0.6d, true)));
_ = J.Set(J.Tmp(out Val t15, J.M(J.Get(ice_73, N.position, ref S[290]), N.copy, ref S[291], pos_66)), N.y, ref S[293], (J.Yn(t15, ref S[292]) + 1.1d));
_ = J.Set(J.Get(ice_73, N.scale, ref S[295]), N.y, ref S[296], 1.4d);
_ = J.M(s_62, N.add, ref S[297], ice_73);
_ = J.Set(v_69, N.trap, ref S[301], J.O(L12, ice_73, J.O(L13, J.X(pos_66, ref S[298]), J.Z(pos_66, ref S[299]), 1.6d, (J.Yn(pos_66, ref S[300]) + 3d)), 0d));
_ = J.M(M_world.colliders_141, N.push, ref S[302], J.Get(J.Get(v_69, N.trap, ref S[303]), N.col, ref S[304]));
}
if (J.Eq(J.Get(d_65, N.trap, ref S[305]), (Val)("cold"))) { Val l_74 = J.New((Val)M_entities.Lantern_52, 90d, M_world.PA_136(J.At(J.Get(d_65, N.at, ref S[306]), 0d), J.N(J.At(J.Get(d_65, N.at, ref S[307]), 1d)), J.N(J.At(J.Get(d_65, N.at, ref S[308]), 2d)), 2.5d, 1.5d, 0d), s_62);
_ = J.Set(l_74, N.isle, ref S[309], "dusk");
_ = J.M(J.Get(G_61, N.fires, ref S[310]), N.push, ref S[311], l_74);
_ = J.M(J.Get(G_61, N.allLamps, ref S[312]), N.push, ref S[313], l_74);
_ = J.M(J.Get(G_61, N.lanterns, ref S[314]), N.push, ref S[315], l_74);
_ = J.Set(v_69, N.trap, ref S[316], l_74);
}
_ = J.SetK(J.Get(self, N.v, ref S[318]), id_64, v_69);
} } }
{ Arr t18 = J.Walk(CRITTERS_20); for (int it18 = 0; it18 < t18.n; it18++) { string id_75 = J.S(t18.a[it18]);
{ _ = J.SetK(J.Get(self, N.critters, ref S[320]), id_75, J.New((Val)Critter_23, id_75, J.GetK(CRITTERS_20, id_75), s_62));
} } }
_ = J.Set(self, N.board, ref S[321], Val.Null);
_ = J.Set(self, N.stall, ref S[322], Val.Null);
return default(Val);
}
public static Val Home_25_restore(Val self) { Val st_76 = J.Get(J.Get(self, N.G, ref S[323]), N.state, ref S[324]);
_ = J.Set(st_76, N.villagers, ref S[326], (J.T(out Val t20, J.Get(st_76, N.villagers, ref S[325])) ? t20 : (Val)J.O0()));
_ = J.Set(st_76, N.critters, ref S[328], (J.T(out Val t21, J.Get(st_76, N.critters, ref S[327])) ? t21 : (Val)J.O0()));
_ = J.Set(st_76, N.garden, ref S[330], (J.T(out Val t22, J.Get(st_76, N.garden, ref S[329])) ? t22 : J.A()));
{ Arr t23 = J.Walk(J.Get(self, N.v, ref S[331])); for (int it23 = 0; it23 < t23.n; it23++) { string id_77 = J.S(t23.a[it23]);
{ if (J.T(J.GetK(J.Get(st_76, N.villagers, ref S[332]), id_77))) { _ = J.M(self, N.moveHome, ref S[333], id_77, true);
}
} } }
{ Arr t24 = J.Walk(J.Get(self, N.critters, ref S[334])); for (int it24 = 0; it24 < t24.n; it24++) { string id_78 = J.S(t24.a[it24]);
{ if (J.T(J.GetK(J.Get(st_76, N.critters, ref S[335]), id_78))) { _ = J.M(self, N.critterHome, ref S[336], J.GetK(J.Get(self, N.critters, ref S[337]), id_78));
}
} } }
_ = J.M(self, N.apply, ref S[338]);
return default(Val);
}
public static Val Home_25_apply(Val self) { Val G_79 = J.Get(self, N.G, ref S[339]);
Val st_80 = J.Get(G_79, N.state, ref S[340]);
Val c_81 = (J.T(out Val t25, J.Get(st_80, N.critters, ref S[341])) ? t25 : (Val)J.O0());
_ = J.Set(G_79, N.runMul, ref S[344], (J.T(J.Get(J.Get(st_80, N.up, ref S[342]), N.boots, ref S[343])) ? 1.12d : 1d));
_ = J.Set(G_79, N.hopV, ref S[346], (J.T(J.Get(c_81, N.hop, ref S[345])) ? 13.5d : 10.5d));
_ = J.Set(G_79, N.darkRate, ref S[348], (J.T(J.Get(c_81, N.moth, ref S[347])) ? 0.55d : 1d));
_ = J.Set(G_79, N.magnet, ref S[351], ((J.NN(out Val t26, J.Get(G_79, N.magnet, ref S[349])) ? J.N(t26) : 4.6d) + (J.T(J.Get(c_81, N.skit, ref S[350])) ? 3d : 0d)));
_ = J.M(self, N.beams, ref S[352]);
return default(Val);
}
public static Val Home_25_freeTrap(Val self, Val v_82, Val quiet_83) { if (J.T(J.Get(v_82, N.freed, ref S[353]))) { return default(Val);
}
_ = J.Set(v_82, N.freed, ref S[354], true);
if (J.Eq(J.Get(J.Get(v_82, N.d, ref S[355]), N.trap, ref S[356]), (Val)("thorns"))) { { Arr t27 = J.It(J.Get(v_82, N.trap, ref S[357])); for (int it27 = 0; it27 < t27.n; it27++) { Val b_84 = t27.a[it27];
{ if (!J.Eq(J.Get(b_84, N.state, ref S[358]), (Val)(2d))) { _ = J.Set(b_84, N.state, ref S[359], 2d);
_ = J.Set(J.Get(b_84, N.obj, ref S[361]), N.visible, ref S[362], false);
_ = dropCollider_18(J.Get(b_84, N.col, ref S[363]));
}
} } }
}
if (J.Eq(J.Get(J.Get(v_82, N.d, ref S[364]), N.trap, ref S[365]), (Val)("ice"))) { _ = J.Set(J.Get(J.Get(v_82, N.trap, ref S[368]), N.ice, ref S[369]), N.visible, ref S[370], false);
_ = dropCollider_18(J.Get(J.Get(v_82, N.trap, ref S[371]), N.col, ref S[372]));
}
if (J.Eq(J.Get(J.Get(v_82, N.d, ref S[373]), N.trap, ref S[374]), (Val)("cold"))) { _ = J.Set(J.Get(v_82, N.trap, ref S[376]), N.eternal, ref S[377], true);
if (!J.T(J.Get(J.Get(v_82, N.trap, ref S[378]), N.lit, ref S[379]))) { _ = J.M(J.Get(v_82, N.trap, ref S[380]), N.light, ref S[381], J.Get(self, N.G, ref S[382]), true);
}
}
if (!J.T(quiet_83)) { _ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = J.Set(J.Tmp(out Val t31, J.Get(J.Get(J.Get(v_82, N.k, ref S[383]), N.model, ref S[384]), N.rotation, ref S[385])), N.y, ref S[387], (J.Yn(t31, ref S[386]) + 0.01d));
_ = J.M(J.Get(self, N.G, ref S[388]), N.hintOnce, ref S[389], ("freed-" + J.S(J.Get(v_82, N.id, ref S[390]))), "They look like they want to talk.", 5d);
}
return default(Val);
}
public static Val Home_25_moveHome(Val self, Val id_85, Val quiet_86) { Val G_88 = default(Val);
Val v_87 = J.GetK(J.Get(self, N.v, ref S[391]), id_85);
G_88 = J.Get(self, N.G, ref S[392]);
_ = J.M(self, N.freeTrap, ref S[393], v_87, true);
_ = J.Set(J.Get(J.Get(v_87, N.k, ref S[396]), N.model, ref S[397]), N.visible, ref S[398], false);
_ = dropCollider_18(J.Get(v_87, N.col, ref S[399]));
_ = J.Set(v_87, N.home, ref S[403], J.New((Val)M_entities.Keeper_89, ("v-" + J.S(id_85)), J.CSN(M_world.P_134_v, default(Val), J.A0().AddAll(J.Get(J.Get(v_87, N.d, ref S[400]), N.home, ref S[401])).Add(0d)), J.Get(G_88, N.scene, ref S[402])));
_ = J.Set(v_87, N.atHome, ref S[404], true);
if (J.Eq(id_85, (Val)("bram"))) { Val base_89 = J.A(J.A((-15.5d), 0.5d), J.A((-15d), 3.8d), J.A((-12.6d), (-2.8d)));
_ = J.M(base_89, N.forEach, ref S[405], J.F2((_11, p11_0, i_92) => { Val x_90 = J.At(p11_0, 0d);
Val z_91 = J.At(p11_0, 1d);
Val p_93 = J.New((Val)Plot_24, i_92, M_world.P_134((Val)("home"), J.N(x_90), J.N(z_91), 0d), J.Get(G_88, N.scene, ref S[406]));
Val sv_94 = J.GetK(J.Get(J.Get(G_88, N.state, ref S[407]), N.garden, ref S[408]), i_92);
if (J.T(sv_94)) { _ = J.Set(p_93, N.g, ref S[410], J.Get(sv_94, N.g, ref S[409]));
_ = J.Set(p_93, N.wet, ref S[412], (J.T(out Val t33, J.Get(sv_94, N.wet, ref S[411])) ? t33 : (Val)(0d)));
}
_ = J.M(J.Get(self, N.plots, ref S[413]), N.push, ref S[414], p_93);
return default(Val);
}));
}
if (J.Eq(id_85, (Val)("wren"))) { _ = M_world.placeProp_155(J.Get(G_88, N.scene, ref S[415]), J.Get(J.Get(G_88, N.assets, ref S[416]), N.crate_A_big, ref S[417]), "home", 13.8d, (-3.6d), 4.6d, 0.3d, 0.9d);
_ = M_world.placeProp_155(J.Get(G_88, N.scene, ref S[418]), J.Get(J.Get(G_88, N.assets, ref S[419]), N.barrel, ref S[420]), "home", 11d, (-4d), 4.6d, 0d, 0.7d);
_ = M_world.placeProp_155(J.Get(G_88, N.scene, ref S[421]), J.Get(J.Get(G_88, N.assets, ref S[422]), N.sack, ref S[423]), "home", 14.2d, (-0.5d), 4.6d, 1d, 0d);
}
if (J.Eq(id_85, (Val)("moss"))) { Val post_95 = (Val)new Three.Group();
Val wood_96 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L9, 9068348d)));
{ Arr t34 = (kept97 ??= J.It(J.A((-0.9d), 0.9d))); for (int it34 = 0; it34 < t34.n; it34++) { Val sx_98 = t34.a[it34];
{ Val m_99 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.1d, 0.12d, 2.4d, 6d), wood_96);
_ = J.M(J.Get(m_99, N.position, ref S[424]), N.set, ref S[425], sx_98, 1.2d, 0d);
_ = J.M(post_95, N.add, ref S[426], m_99);
} } }
Val bd_97 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(2.2d, 1.3d, 0.12d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L9, 13215610d))));
_ = J.Set(J.Get(bd_97, N.position, ref S[428]), N.y, ref S[429], 1.8d);
_ = J.Set(bd_97, N.castShadow, ref S[430], true);
_ = J.M(post_95, N.add, ref S[431], bd_97);
_ = J.M(J.Get(post_95, N.position, ref S[432]), N.copy, ref S[433], M_world.P_134((Val)("home"), (-6.5d), 9d, 0d));
_ = J.Set(J.Get(post_95, N.rotation, ref S[435]), N.y, ref S[436], 0.5d);
_ = J.M(J.Get(G_88, N.scene, ref S[437]), N.add, ref S[438], post_95);
}
if (!J.T(quiet_86)) { _ = J.SetK(J.Get(J.Get(G_88, N.state, ref S[441]), N.villagers, ref S[442]), id_85, 1d);
_ = J.M(J.Get(G_88, N.ui, ref S[443]), N.banner, ref S[444], "moving to Lantern Rest", J.At(J.M(J.Get(J.Get(v_87, N.d, ref S[445]), N.name, ref S[446]), N.split, ref S[447], ","), 0d), J.At(J.M(J.Get(J.Get(v_87, N.d, ref S[448]), N.name, ref S[449]), N.split, ref S[450], ", "), 1d));
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(v_87, N.k, ref S[451]), N.pos, ref S[452]), N.clone, ref S[453]), N.setY, ref S[454], (J.Yn(J.Get(J.Get(v_87, N.k, ref S[455]), N.pos, ref S[456]), ref S[457]) + 1d)), J.O(L6, 50d, 16767370d, 6d, 1d, 0.5d));
_ = J.M(G_88, N.save, ref S[458]);
}
return default(Val);
}
public static Val Home_25_befriend(Val self, Val c_100) { Val G_101 = J.Get(self, N.G, ref S[459]);
_ = J.SetK(J.Get(J.Get(G_101, N.state, ref S[463]), N.critters, ref S[464]), J.Get(c_100, N.id, ref S[462]), 1d);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(c_100, N.pos, ref S[465]), N.clone, ref S[466]), N.setY, ref S[467], (J.Yn(J.Get(c_100, N.pos, ref S[468]), ref S[469]) + 0.6d)), J.O(L6, 50d, J.Get(J.Get(c_100, N.def, ref S[470]), N.col, ref S[471]), 6d, 1d, 0.45d));
_ = J.M(J.Get(G_101, N.ui, ref S[472]), N.banner, ref S[473], "a new friend", J.Get(J.Get(c_100, N.def, ref S[474]), N.name, ref S[475]), string.Concat("It ", J.S(J.Get(J.Get(c_100, N.def, ref S[476]), N.perk, ref S[477]))));
_ = J.M(J.Get(G_101, N.ui, ref S[478]), N.hint, ref S[479], string.Concat("The ", J.S(J.Get(J.Get(c_100, N.def, ref S[480]), N.name, ref S[481])), " heads off to Lantern Rest."), 5d);
_ = J.M(self, N.critterHome, ref S[482], c_100);
_ = J.M(G_101, N.applyUpgrades, ref S[483]);
_ = J.M(G_101, N.save, ref S[484]);
return default(Val);
}
public static Val Home_25_critterHome(Val self, Val c_102) { double k_103 = J.N(J.M(Lib.Object_keys(CRITTERS_20), N.indexOf, ref S[485], J.Get(c_102, N.id, ref S[486])));
double a_104 = (((k_103 / 5d) * 6.283d) + 0.4d);
_ = J.Set(c_102, N.state, ref S[487], "home");
_ = J.Set(c_102, N.spot, ref S[488], M_world.P_134((Val)("home"), (Lib.Cos(a_104) * 8d), (3d + (Lib.Sin(a_104) * 6d)), 0d));
_ = J.M(J.Get(c_102, N.pos, ref S[489]), N.copy, ref S[490], J.Get(c_102, N.spot, ref S[491]));
_ = J.Set(J.Get(c_102, N.obj, ref S[493]), N.visible, ref S[494], true);
return default(Val);
}
public static Val Home_25_fireAt(Val self, Val pos_105, Val r_106) { bool hit_107 = false;
Val w_108 = J.Get(J.Get(self, N.v, ref S[495]), N.wren, ref S[496]);
if ((!J.T(J.Get(w_108, N.freed, ref S[497])) && (J.N(J.M(J.Get(J.Get(J.Get(w_108, N.trap, ref S[502]), N.ice, ref S[503]), N.position, ref S[504]), N.distanceTo, ref S[505], pos_105)) < J.N(J.Add(r_106, (Val)(2.2d)))))) { _ = J.Set(J.Tmp(out Val t40, J.Get(w_108, N.trap, ref S[506])), N.melt, ref S[508], J.Add(J.Get(t40, N.melt, ref S[507]), (Val)(1d)));
_ = (hit_107 = true);
_ = M_audio.sfx_20((Val)("ice"), 1d);
_ = M_fx.burst_22(pos_105, J.O(L6, 20d, 14677759d, 4d, 0.6d, 0.4d));
_ = J.M(J.Get(J.Get(J.Get(w_108, N.trap, ref S[509]), N.ice, ref S[510]), N.scale, ref S[511]), N.setScalar, ref S[512], Lib.Max(0.3d, (1d - (J.N(J.Get(J.Get(w_108, N.trap, ref S[513]), N.melt, ref S[514])) * 0.22d))));
_ = J.Set(J.Tmp(out Val t41, J.Get(J.Get(J.Get(w_108, N.trap, ref S[515]), N.ice, ref S[516]), N.scale, ref S[517])), N.y, ref S[519], (J.Yn(t41, ref S[518]) * 1.4d));
_ = J.M(J.Get(self, N.G, ref S[520]), N.hintOnce, ref S[521], "ice-melt", "The ice is melting. Keep at it.", 5d);
if ((J.N(J.Get(J.Get(w_108, N.trap, ref S[524]), N.melt, ref S[525])) >= 3d)) { _ = J.M(self, N.freeTrap, ref S[526], w_108, false);
}
}
{ Arr t42 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[527]))); for (int it42 = 0; it42 < t42.n; it42++) { Val c_109 = t42.a[it42];
{ if (((J.Eq(J.Get(c_109, N.state, ref S[528]), (Val)("wild")) && (Lib.Hypot((J.Xn(J.Get(c_109, N.pos, ref S[535]), ref S[536]) - J.Xn(pos_105, ref S[537])), (J.Zn(J.Get(c_109, N.pos, ref S[538]), ref S[539]) - J.Zn(pos_105, ref S[540]))) < J.N(J.Add(r_106, (Val)(1.6d))))) && (Math.Abs((J.Yn(J.Get(c_109, N.pos, ref S[544]), ref S[545]) - J.Yn(pos_105, ref S[546]))) < 3d))) { _ = J.M(c_109, N.touch, ref S[547], "fire", J.Get(self, N.G, ref S[548]));
_ = (hit_107 = true);
}
} } }
{ Arr t43 = J.It(J.Get(self, N.plots, ref S[549])); for (int it43 = 0; it43 < t43.n; it43++) { Val p_110 = t43.a[it43];
{ if (((((J.N(J.Get(p_110, N.g, ref S[551])) >= 0d) && (J.N(J.Get(p_110, N.g, ref S[553])) < 1d)) && (Lib.Hypot((J.Xn(J.Get(p_110, N.pos, ref S[560]), ref S[561]) - J.Xn(pos_105, ref S[562])), (J.Zn(J.Get(p_110, N.pos, ref S[563]), ref S[564]) - J.Zn(pos_105, ref S[565]))) < J.N(J.Add(r_106, (Val)(1.4d))))) && (Math.Abs((J.Yn(J.Get(p_110, N.pos, ref S[569]), ref S[570]) - J.Yn(pos_105, ref S[571]))) < 3d))) { _ = J.Set(p_110, N.g, ref S[572], (-1d));
_ = (hit_107 = true);
_ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_fx.burst_22(J.M(J.M(J.Get(p_110, N.pos, ref S[573]), N.clone, ref S[574]), N.setY, ref S[575], (J.Yn(J.Get(p_110, N.pos, ref S[576]), ref S[577]) + 0.5d)), J.O(L6, 20d, 16742954d, 3d, 0.6d, 0.4d));
_ = J.M(J.Get(self, N.G, ref S[578]), N.hintOnce, ref S[579], "plot-burn", "Oops. Fire and seedlings do not mix.", 5d);
}
} } }
return (Val)(hit_107);
}
public static Val Home_25_waterAt(Val self, Val pos_111, Val r_112) { bool hit_113 = false;
bool near_114(Val q_115, Val rr_116) => ((Lib.Hypot((J.Xn(q_115, ref S[584]) - J.Xn(pos_111, ref S[585])), (J.Zn(q_115, ref S[586]) - J.Zn(pos_111, ref S[587]))) < J.N(rr_116)) && (Math.Abs((J.Yn(q_115, ref S[590]) - J.Yn(pos_111, ref S[591]))) < 4d));
{ Arr t44 = J.It(J.Get(self, N.plots, ref S[592])); for (int it44 = 0; it44 < t44.n; it44++) { Val p_117 = t44.a[it44];
{ if (near_114(J.Get(p_117, N.pos, ref S[593]), J.Add(r_112, (Val)(1.4d)))) { _ = J.Set(p_117, N.wet, ref S[598], (J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[594]), N.state, ref S[595]), N.critters, ref S[596]), N.puff, ref S[597])) ? 90d : 45d));
_ = (hit_113 = true);
}
} } }
{ Arr t45 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[599]))); for (int it45 = 0; it45 < t45.n; it45++) { Val c_118 = t45.a[it45];
{ if ((J.Eq(J.Get(c_118, N.state, ref S[600]), (Val)("wild")) && near_114(J.Get(c_118, N.pos, ref S[601]), J.Add(r_112, (Val)(1d))))) { _ = J.M(c_118, N.touch, ref S[602], "water", J.Get(self, N.G, ref S[603]));
_ = (hit_113 = true);
}
} } }
return (Val)(hit_113);
}
public static Val Home_25_targets(Val self, Val consider_119, Val wantFire_120, Val wantWater_121) { { Arr t46 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[604]))); for (int it46 = 0; it46 < t46.n; it46++) { Val c_122 = t46.a[it46];
{ if (((J.Eq(J.Get(c_122, N.state, ref S[605]), (Val)("wild")) && !J.T(J.Get(c_122, N.ready, ref S[606]))) && ((J.T(wantFire_120) && J.Eq(J.Get(J.Get(c_122, N.def, ref S[607]), N.need, ref S[608]), (Val)("fire"))) || (J.T(wantWater_121) && J.Eq(J.Get(J.Get(c_122, N.def, ref S[609]), N.need, ref S[610]), (Val)("water")))))) { _ = J.C(consider_119, J.M(J.M(J.Get(c_122, N.pos, ref S[611]), N.clone, ref S[612]), N.setY, ref S[613], (J.Yn(J.Get(c_122, N.pos, ref S[614]), ref S[615]) + 0.5d)), 0d);
}
} } }
if (J.T(wantWater_121)) { { Arr t47 = J.It(J.Get(self, N.plots, ref S[616])); for (int it47 = 0; it47 < t47.n; it47++) { Val p_123 = t47.a[it47];
{ if ((((J.N(J.Get(p_123, N.g, ref S[618])) >= 0d) && (J.N(J.Get(p_123, N.g, ref S[620])) < 1d)) && (J.N(J.Get(p_123, N.wet, ref S[622])) < 5d))) { _ = J.C(consider_119, J.M(J.M(J.Get(p_123, N.pos, ref S[623]), N.clone, ref S[624]), N.setY, ref S[625], (J.Yn(J.Get(p_123, N.pos, ref S[626]), ref S[627]) + 0.3d)), 0.3d);
}
} } }
}
return default(Val);
}
public static Val Home_25_gust(Val self, Val pl_124, Val f_125) { { Arr t48 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[628]))); for (int it48 = 0; it48 < t48.n; it48++) { Val c_126 = t48.a[it48];
{ if (!J.Eq(J.Get(c_126, N.state, ref S[629]), (Val)("wild"))) { continue;
}
double dx_127 = (J.Xn(J.Get(c_126, N.pos, ref S[630]), ref S[631]) - J.Xn(J.Get(pl_124, N.pos, ref S[632]), ref S[633]));
double dz_128 = (J.Zn(J.Get(c_126, N.pos, ref S[634]), ref S[635]) - J.Zn(J.Get(pl_124, N.pos, ref S[636]), ref S[637]));
double d_129 = Lib.Hypot(dx_127, dz_128);
if ((((d_129 < 11d) && (Math.Abs((J.Yn(J.Get(c_126, N.pos, ref S[642]), ref S[643]) - J.Yn(J.Get(pl_124, N.pos, ref S[644]), ref S[645]))) < 5d)) && ((d_129 < 2.5d) || ((((dx_127 * J.Xn(f_125, ref S[648])) + (dz_128 * J.Zn(f_125, ref S[649]))) / d_129) > 0.35d)))) { _ = J.M(c_126, N.touch, ref S[650], "wind", J.Get(self, N.G, ref S[651]));
}
} } }
return default(Val);
}
public static Val Home_25_interact(Val self, Val pl_130) { Val G_131 = default(Val);
G_131 = J.Get(self, N.G, ref S[652]);
Val st_132 = J.Get(G_131, N.state, ref S[653]);
bool near_133(Val q_134, double r_135) => ((Lib.Hypot((J.Xn(q_134, ref S[658]) - J.Xn(pl_130, ref S[659])), (J.Zn(q_134, ref S[660]) - J.Zn(pl_130, ref S[661]))) < r_135) && (Math.Abs((J.Yn(q_134, ref S[664]) - J.Yn(pl_130, ref S[665]))) < 3d));
{ Arr t49 = J.It(J.Get(self, N.plots, ref S[666])); for (int it49 = 0; it49 < t49.n; it49++) { Val p_136 = t49.a[it49];
{ if (near_133(J.Get(p_136, N.pos, ref S[667]), 2.2d)) { if ((J.N(J.Get(p_136, N.g, ref S[669])) < 0d)) { return J.O(L14, "<span class=\"btn x\">X</span> Plant a glowseed", J.F0((_21) => { _ = J.Set(p_136, N.g, ref S[670], 0d);
_ = M_audio.sfx_20((Val)("pop"), 1d);
_ = J.M(G_131, N.hintOnce, ref S[671], "plant", "Planted. It grows only while the soil is wet: water it with Tide.", 6d);
_ = J.M(self, N.saveGarden, ref S[672]);
return default(Val);
}));
}
if ((J.N(J.Get(p_136, N.g, ref S[674])) >= 1d)) { return J.O(L14, "<span class=\"btn x\">X</span> Harvest", J.F0((_22) => { _ = J.Set(p_136, N.g, ref S[675], (-1d));
_ = J.M(G_131, N.addMotes, ref S[676], 8d);
_ = M_fx.burst_22(J.M(J.M(J.Get(p_136, N.pos, ref S[677]), N.clone, ref S[678]), N.setY, ref S[679], (J.Yn(J.Get(p_136, N.pos, ref S[680]), ref S[681]) + 1d)), J.O(L6, 30d, 16765562d, 5d, 0.8d, 0.4d));
_ = J.M(self, N.saveGarden, ref S[682]);
return default(Val);
}));
}
}
} } }
{ Arr t50 = J.Walk(J.Get(self, N.v, ref S[683])); for (int it50 = 0; it50 < t50.n; it50++) { string id_137 = J.S(t50.a[it50]);
{ Val v_138 = default(Val);
v_138 = J.GetK(J.Get(self, N.v, ref S[684]), id_137);
if (((!J.T(J.Get(v_138, N.atHome, ref S[685])) && J.T(J.Get(J.Get(J.Get(v_138, N.k, ref S[686]), N.model, ref S[687]), N.visible, ref S[688]))) && near_133(J.Get(J.Get(v_138, N.k, ref S[689]), N.pos, ref S[690]), (J.T(J.Get(v_138, N.freed, ref S[691])) ? 3.6d : 5d)))) { return (J.T(J.Get(v_138, N.freed, ref S[692])) ? J.O(L14, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.Get(J.Get(v_138, N.d, ref S[693]), N.name, ref S[694]), N.split, ref S[695], ","), 0d))), J.F0((_23) => J.M(J.Get(G_131, N.ui, ref S[696]), N.say, ref S[697], J.Get(J.Get(v_138, N.d, ref S[698]), N.name, ref S[699]), J.Get(J.Get(v_138, N.d, ref S[700]), N.found, ref S[701]), J.F0((_24) => J.M(self, N.moveHome, ref S[702], id_137, false))))) : J.Last(J.M(G_131, N.hintOnce, ref S[703], ("trap-" + id_137), J.Get(J.Get(v_138, N.d, ref S[704]), N.hint, ref S[705]), 6d), Val.Null));
}
if ((J.T(J.Get(v_138, N.atHome, ref S[706])) && near_133(J.Get(J.Get(v_138, N.home, ref S[707]), N.pos, ref S[708]), 2.8d))) { if ((id_137 == "wren")) { return J.O(L14, "<span class=\"btn x\">X</span> Trade with Wren", J.F0((_25) => J.M(self, N.openShop, ref S[709])));
}
if ((id_137 == "moss")) { return J.O(L14, "<span class=\"btn x\">X</span> Read Moss's trial board", J.F0((_26) => J.M(self, N.openBoard, ref S[710])));
}
if ((id_137 == "bram")) { return J.O(L14, "<span class=\"btn x\">X</span> Talk to Bram", J.F0((_27) => J.M(J.Get(G_131, N.ui, ref S[711]), N.say, ref S[712], J.Get(J.Get(v_138, N.d, ref S[713]), N.name, ref S[714]), J.A("Plant a seed, then water it with your Tide wisp. Plants only grow while the soil is wet.", "When the fruit glows, it is ripe. Each harvest is worth a handful of motes. And keep fire away from my seedlings!"))));
}
}
} } }
{ Arr t51 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[715]))); for (int it51 = 0; it51 < t51.n; it51++) { Val c_139 = t51.a[it51];
{ if ((J.Eq(J.Get(c_139, N.state, ref S[716]), (Val)("wild")) && near_133(J.Get(c_139, N.pos, ref S[717]), 3d))) { return (J.T(J.Get(c_139, N.ready, ref S[718])) ? J.O(L14, string.Concat("<span class=\"btn x\">X</span> Make friends with the ", J.S(J.Get(J.Get(c_139, N.def, ref S[719]), N.name, ref S[720]))), J.F0((_28) => J.M(self, N.befriend, ref S[721], c_139))) : J.Last(J.M(J.Get(G_131, N.ui, ref S[722]), N.prompt, ref S[723], Val.Null), J.M(G_131, N.hintOnce, ref S[724], ("cwild-" + J.S(J.Get(c_139, N.id, ref S[725]))), string.Concat(J.S(J.Get(J.Get(c_139, N.def, ref S[726]), N.wild, ref S[727])), " ", J.S(J.Get(J.Get(c_139, N.def, ref S[728]), N.tip, ref S[729]))), 7d), Val.Null));
}
} } }
return Val.Null;
}
public static Val Home_25_saveGarden(Val self) { _ = J.Set(J.Get(J.Get(self, N.G, ref S[737]), N.state, ref S[738]), N.garden, ref S[739], J.M(J.Get(self, N.plots, ref S[732]), N.map, ref S[733], J.F1((_30, p_140) => J.O(L15, J.N(J.M(J.Get(p_140, N.g, ref S[734]), N.toFixed, ref S[735], 3d)), Lib.Round(J.N(J.Get(p_140, N.wet, ref S[736])))))));
_ = J.M(J.Get(self, N.G, ref S[740]), N.save, ref S[741]);
return default(Val);
}
public static Val Home_25_openShop(Val self) { Val G_141 = default(Val);
Val s_142 = default(Val);
G_141 = J.Get(self, N.G, ref S[742]);
s_142 = J.Get(G_141, N.state, ref S[743]);
_ = J.M(J.Get(G_141, N.ui, ref S[744]), N.openPause, ref S[745], J.M(J.M(SHOP_21, N.map, ref S[746], J.F1((_32, u_143) => J.O(L16, J.F0((_33) => (Val)((J.T(J.GetK(J.Get(s_142, N.up, ref S[747]), J.Get(u_143, N.id, ref S[748]))) ? string.Concat(J.S(J.Get(u_143, N.name, ref S[749])), " &nbsp;&middot;&nbsp; yours") : string.Concat(new string[] { J.S(J.Get(u_143, N.name, ref S[750])), ": ", J.S(J.Get(u_143, N.desc, ref S[751])), " &nbsp;&middot;&nbsp; ", J.S(J.Get(u_143, N.cost, ref S[752])), " motes" })))), J.F0((_34) => { if (J.T(J.GetK(J.Get(s_142, N.up, ref S[753]), J.Get(u_143, N.id, ref S[754])))) { return default(Val);
}
if ((J.N(J.Get(s_142, N.motes, ref S[757])) < J.Gn(u_143, N.cost, ref S[758]))) { _ = M_audio.sfx_20((Val)("clang"), 1d);
_ = J.M(J.Get(G_141, N.ui, ref S[759]), N.hint, ref S[760], string.Concat("You need ", J.S((J.Gn(u_143, N.cost, ref S[761]) - J.N(J.Get(s_142, N.motes, ref S[762])))), " more motes for that."), 4d);
return default(Val);
}
_ = J.Set(s_142, N.motes, ref S[765], (J.N(J.Get(s_142, N.motes, ref S[763])) - J.Gn(u_143, N.cost, ref S[764])));
_ = J.SetK(J.Get(s_142, N.up, ref S[768]), J.Get(u_143, N.id, ref S[767]), 1d);
_ = J.M(J.Get(G_141, N.ui, ref S[769]), N.motes, ref S[770], J.Get(s_142, N.motes, ref S[771]));
_ = M_audio.sfx_20((Val)("buy"), 1d);
_ = J.M(G_141, N.applyUpgrades, ref S[772]);
_ = J.M(G_141, N.save, ref S[773]);
return default(Val);
})))), N.concat, ref S[774], J.A(J.O(L16, J.F0((_35) => (Val)(string.Concat("Leave &nbsp;&middot;&nbsp; you have ", J.S(J.Get(s_142, N.motes, ref S[775])), " motes"))), J.F0((_36) => J.M(J.Get(G_141, N.ui, ref S[776]), N.closePause, ref S[777]))))), "Wren's stall", false);
return default(Val);
}
public static Val Home_25_openBoard(Val self) { Val G_144 = default(Val);
Val s_145 = default(Val);
G_144 = J.Get(self, N.G, ref S[778]);
s_145 = J.Get(G_144, N.state, ref S[779]);
Val Q_146 = J.Get(G_144, N.quests, ref S[780]);
Val rows_147 = J.M(J.M(Lib.Object_keys(TRIAL_NAMES_22), N.filter, ref S[781], J.F1((_38, id_148) => (J.T(J.M(Lib.Regex("^(rime|clock|tide)-", ""), N.test, ref S[782], id_148)) ? (J.NN(out Val t54, J.Get(s_145, N.wonders, ref S[783])) ? J.GetK(t54, J.At(J.M(id_148, N.split, ref S[784], "-"), 0d)) : default(Val)) : (J.T(out Val t55, (Val)(!J.T(J.M(Lib.Regex("^c(inder|spout|raft|hollow)-", ""), N.test, ref S[785], id_148)))) ? t55 : (J.NN(out Val t56, J.Get(s_145, N.wonders, ref S[786])) ? J.Get(t56, N.cinder, ref S[787]) : default(Val)))))), N.map, ref S[788], J.F1((_39, id_149) => J.O(L16, J.F0((_40) => (Val)(string.Concat(J.S(J.GetK(TRIAL_NAMES_22, id_149)), " &nbsp;&middot;&nbsp; ", (J.T(J.GetK(J.Get(s_145, N.solved, ref S[789]), id_149)) ? (J.T(J.GetK(J.Get(s_145, N.blossoms, ref S[790]), id_149)) ? "done" : "solved, blossom waiting") : "not yet"), (J.T(J.GetK(J.Get(s_145, N.runBest, ref S[791]), id_149)) ? string.Concat(" &nbsp;&middot;&nbsp; best ", J.S(J.GetK(J.Get(s_145, N.runBest, ref S[792]), id_149)), " s") : "")))), J.F0((_41) => { return default(Val);
}))));
_ = J.M(rows_147, N.push, ref S[793], J.O(L16, J.F0((_42) => (Val)(string.Concat("Friends: ", J.S(J.M(J.M(Lib.Object_values(CRITTERS_20), N.map, ref S[794], J.F1((_43, c_150) => (J.T(J.GetK(J.Get(s_145, N.critters, ref S[795]), J.M(Lib.Object_keys(CRITTERS_20), N.find, ref S[796], J.F1((_44, k_151) => (Val)(J.Eq(J.GetK(CRITTERS_20, k_151), c_150)))))) ? J.Get(c_150, N.name, ref S[797]) : (Val)("?")))), N.join, ref S[798], " &nbsp;&middot;&nbsp; "))))), J.F0((_45) => { return default(Val);
})));
_ = J.M(rows_147, N.push, ref S[799], J.O(L16, J.F0((_46) => (Val)("Leave")), J.F0((_47) => J.M(J.Get(G_144, N.ui, ref S[800]), N.closePause, ref S[801]))));
_ = J.M(J.Get(G_144, N.ui, ref S[802]), N.openPause, ref S[803], rows_147, string.Concat(new string[] { "Moss's board · ", J.S(J.M(Q_146, N.count, ref S[804])), " of ", J.S(J.Len(J.Get(Q_146, N.all, ref S[805]))), " blossoms" }), false);
_ = J.Set(J.Get(J.Get(G_144, N.ui, ref S[808]), N.pause, ref S[809]), N.sel, ref S[810], (J.Len(rows_147) - 1d));
_ = J.M(J.Get(G_144, N.ui, ref S[811]), N.drawPause, ref S[812]);
return default(Val);
}
public static Val Home_25_beams(Val self) { Val G_152 = default(Val);
G_152 = J.Get(self, N.G, ref S[813]);
Val st_153 = J.Get(G_152, N.state, ref S[814]);
if ((J.T(J.Get(J.Get(st_153, N.up, ref S[815]), N.compass, ref S[816])) && !J.T(J.Get(self, N.trialBeams, ref S[817])))) { _ = J.Set(self, N.trialBeams, ref S[818], J.A());
{ Arr t58 = J.Walk(J.Get(J.Get(G_152, N.quests, ref S[819]), N.blossoms, ref S[820])); for (int it58 = 0; it58 < t58.n; it58++) { string id_154 = J.S(t58.a[it58]);
{ Val b_155 = M_entities.beacon_35(16765562d);
_ = J.Set(J.Get(b_155, N.material, ref S[822]), N.opacity, ref S[823], 0.14d);
_ = J.M(J.Get(b_155, N.position, ref S[824]), N.copy, ref S[825], J.Get(J.GetK(J.Get(J.Get(G_152, N.quests, ref S[826]), N.blossoms, ref S[827]), id_154), N.pos, ref S[828]));
_ = J.Set(J.Get(b_155, N.userData, ref S[830]), N.id, ref S[831], id_154);
_ = J.M(J.Get(G_152, N.scene, ref S[832]), N.add, ref S[833], b_155);
_ = J.M(J.Get(self, N.trialBeams, ref S[834]), N.push, ref S[835], b_155);
} } }
}
if ((J.T(J.Get(J.Get(st_153, N.up, ref S[836]), N.bell, ref S[837])) && !J.T(J.Get(self, N.sparkBeams, ref S[838])))) { _ = J.Set(self, N.sparkBeams, ref S[849], J.M(J.Get(G_152, N.sparks, ref S[839]), N.map, ref S[840], J.F1((_49, sp_156) => { Val b_157 = M_entities.beacon_35(16752324d);
_ = J.Set(J.Get(b_157, N.material, ref S[842]), N.opacity, ref S[843], 0.1d);
_ = J.M(J.Get(b_157, N.position, ref S[844]), N.copy, ref S[845], J.Get(sp_156, N.pos, ref S[846]));
_ = J.M(J.Get(G_152, N.scene, ref S[847]), N.add, ref S[848], b_157);
return b_157;
})));
}
return default(Val);
}
public static Val Home_25_update(Val self, Val dt_158) { Val G_159 = default(Val);
G_159 = J.Get(self, N.G, ref S[850]);
Val st_160 = J.Get(G_159, N.state, ref S[851]);
Val pl_161 = J.Get(J.Get(G_159, N.player, ref S[852]), N.pos, ref S[853]);
{ Arr t62 = J.It(Lib.Object_values(J.Get(self, N.v, ref S[854]))); for (int it62 = 0; it62 < t62.n; it62++) { Val v_162 = t62.a[it62];
{ if (J.T(J.Get(J.Get(J.Get(v_162, N.k, ref S[855]), N.model, ref S[856]), N.visible, ref S[857]))) { _ = J.M(J.Get(v_162, N.k, ref S[858]), N.update, ref S[859], dt_158, G_159);
}
if (J.T(J.Get(v_162, N.home, ref S[860]))) { _ = J.M(J.Get(v_162, N.home, ref S[861]), N.update, ref S[862], dt_158, G_159);
}
if (((!J.T(J.Get(v_162, N.freed, ref S[863])) && J.Eq(J.Get(J.Get(v_162, N.d, ref S[864]), N.trap, ref S[865]), (Val)("thorns"))) && J.T(J.M(J.Get(v_162, N.trap, ref S[866]), N.every, ref S[867], J.F1((_51, b_163) => (Val)(J.Eq(J.Get(b_163, N.state, ref S[868]), (Val)(2d)))))))) { _ = J.M(self, N.freeTrap, ref S[869], v_162, false);
}
if (((!J.T(J.Get(v_162, N.freed, ref S[870])) && J.Eq(J.Get(J.Get(v_162, N.d, ref S[871]), N.trap, ref S[872]), (Val)("cold"))) && J.T(J.Get(J.Get(v_162, N.trap, ref S[873]), N.lit, ref S[874])))) { _ = J.M(self, N.freeTrap, ref S[875], v_162, false);
}
if ((J.Eq(J.Get(J.Get(v_162, N.d, ref S[876]), N.trap, ref S[877]), (Val)("ice")) && !J.T(J.Get(v_162, N.freed, ref S[878])))) { _ = J.Set(J.Tmp(out Val t63, J.Get(J.Get(J.Get(v_162, N.trap, ref S[879]), N.ice, ref S[880]), N.rotation, ref S[881])), N.y, ref S[883], (J.Yn(t63, ref S[882]) + (J.N(dt_158) * 0.1d)));
}
} } }
{ Arr t64 = J.It(Lib.Object_values(J.Get(self, N.critters, ref S[884]))); for (int it64 = 0; it64 < t64.n; it64++) { Val c_164 = t64.a[it64];
{ _ = J.M(c_164, N.update, ref S[885], dt_158, G_159);
} } }
{ Arr t65 = J.It(J.Get(self, N.plots, ref S[886])); for (int it65 = 0; it65 < t65.n; it65++) { Val p_165 = t65.a[it65];
{ _ = J.M(p_165, N.update, ref S[887], dt_158, G_159);
} } }
if ((J.T(J.Len(J.Get(self, N.plots, ref S[888]))) && (J.N(J.Set(self, N.saveT, ref S[892], J.Add((J.T(out Val t67, J.Get(self, N.saveT, ref S[891])) ? t67 : (Val)(0d)), dt_158))) > 10d))) { _ = J.Set(self, N.saveT, ref S[893], 0d);
_ = J.M(self, N.saveGarden, ref S[894]);
}
if (J.T(J.Get(self, N.trialBeams, ref S[895]))) { { Arr t68 = J.It(J.Get(self, N.trialBeams, ref S[896])); for (int it68 = 0; it68 < t68.n; it68++) { Val b_166 = t68.a[it68];
{ _ = J.Set(b_166, N.visible, ref S[900], !J.T(J.GetK(J.Get(st_160, N.solved, ref S[897]), J.Get(J.Get(b_166, N.userData, ref S[898]), N.id, ref S[899]))));
} } }
}
if (J.T(J.Get(self, N.sparkBeams, ref S[901]))) { _ = J.M(J.Get(self, N.sparkBeams, ref S[902]), N.forEach, ref S[903], J.F2((_52, b_167, i_168) => { _ = J.Set(b_167, N.visible, ref S[906], !J.T(J.Get(J.GetK(J.Get(G_159, N.sparks, ref S[904]), i_168), N.taken, ref S[905])));
return default(Val);
}));
}
_ = J.Set(self, N.giftT, ref S[908], (J.Gn(self, N.giftT, ref S[907]) - J.N(dt_158)));
if ((((J.T(J.Get(J.Get(st_160, N.critters, ref S[909]), N.pup, ref S[910])) && J.Eq(J.Get(G_159, N.region, ref S[911]), (Val)("home"))) && J.T(J.Get(self, N.wasAway, ref S[912]))) && (J.Gn(self, N.giftT, ref S[914]) <= 0d))) { _ = J.Set(self, N.giftT, ref S[915], 90d);
Val c_169 = J.Get(J.Get(self, N.critters, ref S[916]), N.pup, ref S[917]);
{ double i_170 = 0d;
for (; (i_170 < 4d); i_170++) { { _ = J.M(J.Get(G_159, N.motes, ref S[918]), N.add, ref S[919], J.M(v3_17, N.set, ref S[920], (J.Xn(J.Get(c_169, N.pos, ref S[921]), ref S[922]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(c_169, N.pos, ref S[923]), ref S[924]) + 1d), (J.Zn(J.Get(c_169, N.pos, ref S[925]), ref S[926]) + ((Lib.Random() - 0.5d) * 2d))), false);
} } }
_ = J.M(J.Get(G_159, N.ui, ref S[927]), N.hint, ref S[928], "Emberpup dug something up for you.", 4d);
}
_ = J.Set(self, N.wasAway, ref S[930], !J.Eq(J.Get(G_159, N.region, ref S[929]), (Val)("home")));
return default(Val);
}
public static Val Home_25_journal(Val self) { Val st_171 = J.Get(J.Get(self, N.G, ref S[931]), N.state, ref S[932]);
return (Val)(string.Concat(new string[] { "Villagers ", J.S(J.KeyN((J.T(out Val t69, J.Get(st_171, N.villagers, ref S[933])) ? t69 : (Val)J.O0()))), "/3 &nbsp;&middot;&nbsp; Friends ", J.S(J.KeyN((J.T(out Val t70, J.Get(st_171, N.critters, ref S[934])) ? t70 : (Val)J.O0()))), "/5" }));
}
public static Val dropCollider_18(Val c_26) { double i_27 = J.N(J.M(M_world.colliders_141, N.indexOf, ref S[935], c_26));
if ((i_27 >= 0d)) { _ = J.M(M_world.colliders_141, N.splice, ref S[936], i_27, 1d);
}
return default(Val);
}
}
}
