// Written by unity/tools/translate from src/charms.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_charms {
static readonly Site[] S = new Site[336];
static readonly Lit L0 = new Lit(N.slag, N.brass, N.rime, N.seed, N.moon, N.feather, N.floe, N.mask, N.horn, N.crown, N.daub, N.lodec, N.kettle, N.fleece, N.mill, N.wild, N.acorn, N.halo, N.tumble, N.anvil, N.maw, N.spore, N.choir, N.prismc, N.scarab, N.pearl);
static readonly Lit L1 = new Lit(N.guard, N.name, N.from, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.pos, N.t);
static readonly Lit L4 = new Lit(N.label, N.act, N.live, N.page);
static readonly Lit L5 = new Lit(N.label, N.act);
public static Val CHARMS_3;
public static double MAX_WORN_4;
public static Val BY_GUARD_5;
public static readonly Cls Charms_6 = new Cls("Charms");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; CHARMS_3 = default(Val); MAX_WORN_4 = default(double); BY_GUARD_5 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_audio.Init();
Main();
}
static Val Main() { Val self = default(Val);
CHARMS_3 = J.O(L0, J.O(L1, "cinder", "Slag Charm", "the Slag Titan", "Ember bolts burst into fire where they land", "#ff8a4a"), J.O(L1, "clock", "Brass Charm", "the Brass Sentinel", "Gale is ready again twice as fast", "#e8c070"), J.O(L1, "rime", "Rime Charm", "the Rimewarden", "Tide freezes foes at once, and the cold bites half as hard", "#c8ecff"), J.O(L1, "bloom", "Seed Charm", "the Thornmother", "A lost heart grows back every 40 seconds", "#9ad04a"), J.O(L1, "moon", "Moon Charm", "the Pale Shade", "You weigh a little less everywhere: higher jumps, longer glides", "#c8d0ff"), J.O(L1, "storm", "Storm Feather", "the Thunderhawk", "Your gust-hop throws you much higher", "#bfd8ff"), J.O(L1, "gliss", "Floe Charm", "the Floe Tusker", "A ground pound freezes the gloomlings round you", "#bfe4f6"), J.O(L1, "mum", "Mask Charm", "the Masquer", "Stand still and gloomlings lose sight of you", "#e8c060"), J.O(L1, "span", "Horn Charm", "the Hornback", "Blows never knock you back", "#d8c8a0"), J.O(L1, "sway", "Crown Charm", "the Canopy King", "You jump higher, and swing harder on a liana", "#7ac86a"), J.O(L1, "slip", "Daub Charm", "the Daubgiant", "A dodge leaves a clay double behind you, and gloomlings go for it", "#d0784a"), J.O(L1, "lode", "Lode Charm", "the Iron Ram", "A ground pound draws nearby gloomlings in before it throws them", "#7a9ad8"), J.O(L1, "trun", "Kettle Charm", "the Old Hauler", "Tide then Ember within a breath: a puff of steam lifts you, once a jump", "#d08a50"), J.O(L1, "wool", "Fleece Charm", "the Gloamhound", "The color around you reaches 60% further", "#f0dca0"), J.O(L1, "weir", "Weir Charm", "the Millwheel", "You can raise one more Terra pillar at a time", "#5ab0e8"), J.O(L1, "tind", "Wildfire Charm", "the Haywarden", "Your dodge leaves a trail of fire", "#ff7a30"), J.O(L1, "year", "Acorn Charm", "the Frostbark", "Terra pillars stand twice as long", "#e0a040"), J.O(L1, "ring", "Halo Charm", "the Ringhorn", "Once every 30 seconds, a blow that would cost a heart is turned aside", "#b8a8ff"), J.O(L1, "roll", "Tumble Charm", "the Rumbleback", "Your dodge bowls gloomlings over", "#d8a070"), J.O(L1, "tee", "Anvil Charm", "the Anvil Toad", "Your ground pound shakes the ground twice as wide", "#e8c060"), J.O(L1, "bub", "Maw Charm", "the Brine Maw", "Cast Tide in the air for a bubble hop, once a jump", "#9ae8ff"), J.O(L1, "cap", "Spore Charm", "the Sporeking", "Jumping on heads hits twice as hard and bounces you higher", "#d8a0ff"), J.O(L1, "echo", "Choir Charm", "the Hollow Choir", "Every fourth spell you cast echoes a moment later", "#9af0d8"), J.O(L1, "prism", "Prism Charm", "the Prism Golem", "A spell cast right after a different one is ready again sooner", "#e0c8ff"), J.O(L1, "dune", "Scarab Charm", "the Sandwyrm", "You run faster, and quicksand barely slows you", "#ffc060"), J.O(L1, "tide", "Pearl Charm", "the Leviathan", "Loft flies twice as long, and motes drift to you from farther away", "#f4e4ff"));
MAX_WORN_4 = 2d;
BY_GUARD_5 = Lib.Object_fromEntries(J.M(Lib.Object_entries(CHARMS_3), N.map, ref S[0], J.F1((_1, p1_0) => { Val k_7 = J.At(p1_0, 0d);
Val c_8 = J.At(p1_0, 1d);
return J.A(J.Get(c_8, N.guard, ref S[1]), k_7); })));
Charms_6.Setup(default(Val));
Charms_6.ctor = (Fn)J.F1(Charms_6_ctor).o;
Charms_6.Method(N.owned, J.F0(Charms_6_owned));
Charms_6.Method(N.on, J.F1(Charms_6_on));
Charms_6.Method(N.toggle, J.F1(Charms_6_toggle));
Charms_6.Method(N.decoy, J.F1(Charms_6_decoy));
Charms_6.Method(N.update, J.F1(Charms_6_update));
Charms_6.Method(N.apply, J.F0(Charms_6_apply));
Charms_6.Method(N.found, J.F1(Charms_6_found));
Charms_6.Method(N.hud, J.F0(Charms_6_hud));
Charms_6.Method(N.line, J.F0(Charms_6_line));
Charms_6.Method(N.card, J.F1(Charms_6_card));
Charms_6.Method(N.page, J.F0(Charms_6_page));
Charms_6.Method(N.menu, J.F1(Charms_6_menu));
return default(Val);
}
public static Val Charms_6_ctor(Val self, Val G_9) { _ = J.Set(self, N.G, ref S[2], G_9);
_ = J.Set(J.Get(G_9, N.state, ref S[7]), N.charms, ref S[8], J.M((J.T(out Val t2, J.Get(J.Get(G_9, N.state, ref S[4]), N.charms, ref S[5])) ? t2 : J.A()), N.filter, ref S[6], J.F1((_3, k_11) => J.GetK(CHARMS_3, k_11))));
Val e_10 = J.M(Lib.g_document, N.createElement, ref S[9], "div");
_ = J.Set(e_10, N.id, ref S[10], "charms");
_ = J.M(J.M(Lib.g_document, N.getElementById, ref S[11], "topleft"), N.appendChild, ref S[12], e_10);
_ = J.Set(self, N.el, ref S[13], e_10);
_ = J.M(self, N.hud, ref S[14]);
return default(Val);
}
public static Val Charms_6_owned(Val self) { Val g_12 = default(Val);
g_12 = (J.T(out Val t3, J.Get(J.Get(J.Get(self, N.G, ref S[15]), N.state, ref S[16]), N.guard, ref S[17])) ? t3 : (Val)J.O0());
return J.M(Lib.Object_keys(CHARMS_3), N.filter, ref S[18], J.F1((_5, k_13) => J.GetK(g_12, J.Get(J.GetK(CHARMS_3, k_13), N.guard, ref S[19]))));
}
public static Val Charms_6_on(Val self, Val k_14) { return (J.T(out Val t4, J.M(J.Get(J.Get(J.Get(self, N.G, ref S[20]), N.state, ref S[21]), N.charms, ref S[22]), N.includes, ref S[23], k_14)) ? (Val)(!!J.T((J.NN(out Val t5, J.Get(J.Get(J.Get(self, N.G, ref S[24]), N.state, ref S[25]), N.guard, ref S[26])) ? J.GetK(t5, J.Get(J.GetK(CHARMS_3, k_14), N.guard, ref S[27])) : default(Val)))) : t4);
}
public static Val Charms_6_toggle(Val self, Val k_15) { Val w_16 = J.Get(J.Get(J.Get(self, N.G, ref S[28]), N.state, ref S[29]), N.charms, ref S[30]);
if (J.T(J.M(w_16, N.includes, ref S[31], k_15))) { _ = J.M(w_16, N.splice, ref S[32], J.M(w_16, N.indexOf, ref S[33], k_15), 1d);
} else { if ((J.Len(w_16) >= MAX_WORN_4)) { _ = J.M(w_16, N.shift, ref S[34]);
}
_ = J.M(w_16, N.push, ref S[35], k_15);
}
_ = M_audio.sfx_20((Val)("ui"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[36]), N.applyUpgrades, ref S[37]);
_ = J.M(self, N.hud, ref S[38]);
_ = J.M(J.Get(self, N.G, ref S[39]), N.save, ref S[40]);
return default(Val);
}
public static Val Charms_6_decoy(Val self, Val p_17) { Val G_18 = J.Get(self, N.G, ref S[41]);
if (!J.T(J.Get(self, N.dec, ref S[42]))) { Val m_19 = (Val)new Three.MeshLambertMaterial(J.O(L2, 12608570d, true));
Val g_20 = J.Set(self, N.dec, ref S[43], (Val)new Three.Group());
Val b_21 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.32d, 0.5d, 1.3d, 8d), m_19);
_ = J.Set(J.Get(b_21, N.position, ref S[45]), N.y, ref S[46], 0.65d);
_ = J.M(g_20, N.add, ref S[47], b_21);
Val h_22 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.32d, 8d, 6d), m_19);
_ = J.Set(J.Get(h_22, N.position, ref S[49]), N.y, ref S[50], 1.55d);
_ = J.M(g_20, N.add, ref S[51], h_22);
Val hood_23 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.4d, 0.6d, 8d), m_19);
_ = J.Set(J.Get(hood_23, N.position, ref S[53]), N.y, ref S[54], 1.85d);
_ = J.M(g_20, N.add, ref S[55], hood_23);
_ = J.Set(J.Get(g_20, N.userData, ref S[57]), N.global, ref S[58], true);
_ = J.M(J.Get(G_18, N.scene, ref S[59]), N.add, ref S[60], g_20);
}
_ = J.M(J.Get(J.Get(self, N.dec, ref S[61]), N.position, ref S[62]), N.copy, ref S[63], p_17);
_ = J.Set(J.Get(self, N.dec, ref S[65]), N.visible, ref S[66], true);
_ = J.M(J.Get(J.Get(self, N.dec, ref S[67]), N.scale, ref S[68]), N.setScalar, ref S[69], 1d);
_ = J.Set(G_18, N.decoy, ref S[71], J.O(L3, J.M(p_17, N.clone, ref S[70]), 4d));
return default(Val);
}
public static Val Charms_6_update(Val self, Val dt_24) { Val G0_25 = J.Get(self, N.G, ref S[72]);
{ Val pl_27 = J.Get(G0_25, N.player, ref S[73]);
if (J.T(pl_27)) { _ = J.Set(G0_25, N.stillT, ref S[84], (((Lib.Hypot(J.Xn(J.Get(pl_27, N.vel, ref S[78]), ref S[79]), J.Zn(J.Get(pl_27, N.vel, ref S[80]), ref S[81])) < 0.4d) && J.T(J.Get(pl_27, N.grounded, ref S[82]))) ? J.Add((J.T(out Val t11, J.Get(G0_25, N.stillT, ref S[83])) ? t11 : (Val)(0d)), dt_24) : (Val)(0d)));
_ = J.Set(G0_25, N.masked, ref S[88], (J.T(out Val t12, J.M(self, N.on, ref S[85], "mask")) ? (Val)((J.N(J.Get(G0_25, N.stillT, ref S[87])) > 0.6d)) : t12));
}
}
if (J.T(J.Get(G0_25, N.decoy, ref S[89]))) { _ = J.Set(J.Tmp(out Val t13, J.Get(G0_25, N.decoy, ref S[90])), N.t, ref S[92], (J.N(J.Get(t13, N.t, ref S[91])) - J.N(dt_24)));
if (J.T(J.Get(self, N.dec, ref S[93]))) { _ = J.Set(J.Tmp(out Val t14, J.Get(J.Get(self, N.dec, ref S[94]), N.rotation, ref S[95])), N.y, ref S[97], (J.Yn(t14, ref S[96]) + (J.N(dt_24) * 0.5d)));
}
if ((J.N(J.Get(J.Get(G0_25, N.decoy, ref S[100]), N.t, ref S[101])) <= 0d)) { if (J.T(J.Get(self, N.dec, ref S[102]))) { _ = J.Set(J.Get(self, N.dec, ref S[104]), N.visible, ref S[105], false);
}
_ = J.Set(G0_25, N.decoy, ref S[106], Val.Null);
}
}
Val pl_26 = J.Get(J.Get(self, N.G, ref S[107]), N.player, ref S[108]);
if (((!J.T(J.M(self, N.on, ref S[109], "seed")) || (J.Gn(pl_26, N.hp, ref S[112]) >= J.Gn(pl_26, N.maxHp, ref S[113]))) || (J.Gn(pl_26, N.hp, ref S[115]) <= 0d))) { _ = J.Set(self, N.grow, ref S[116], 0d);
return default(Val);
}
if ((J.N(J.Set(self, N.grow, ref S[120], J.Add((J.T(out Val t17, J.Get(self, N.grow, ref S[119])) ? t17 : (Val)(0d)), dt_24))) > 40d)) { _ = J.Set(self, N.grow, ref S[121], 0d);
_ = J.Set(pl_26, N.hp, ref S[123], (J.Gn(pl_26, N.hp, ref S[122]) + 1d));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[124]), N.ui, ref S[125]), N.hint, ref S[126], "The Seed Charm grows a heart back.", 3d);
}
return default(Val);
}
public static Val Charms_6_apply(Val self) { if (J.T(J.M(self, N.on, ref S[127], "pearl"))) { _ = J.Set(J.Tmp(out Val t18, J.Get(self, N.G, ref S[128])), N.magnet, ref S[130], (J.Gn(t18, N.magnet, ref S[129]) + 5d));
}
if (J.T(J.M(self, N.on, ref S[131], "scarab"))) { _ = J.Set(J.Get(self, N.G, ref S[135]), N.runMul, ref S[136], ((J.T(out double t20, J.Gn(J.Get(self, N.G, ref S[133]), N.runMul, ref S[134])) ? t20 : 1d) * 1.15d));
}
if (J.T(J.M(self, N.on, ref S[137], "feather"))) { _ = J.Set(J.Get(self, N.G, ref S[141]), N.hopV, ref S[142], ((J.T(out double t22, J.Gn(J.Get(self, N.G, ref S[139]), N.hopV, ref S[140])) ? t22 : 10.5d) * 1.35d));
}
if (J.T((J.NN(out Val t23, J.Get(J.Get(J.Get(self, N.G, ref S[143]), N.state, ref S[144]), N.grotto, ref S[145])) ? J.Get(t23, N.done, ref S[146]) : default(Val)))) { _ = J.Set(J.Tmp(out Val t24, J.Get(self, N.G, ref S[147])), N.magnet, ref S[149], (J.Gn(t24, N.magnet, ref S[148]) + 6d));
}
if (J.T((J.NN(out Val t25, J.Get(J.Get(J.Get(self, N.G, ref S[150]), N.state, ref S[151]), N.gyre, ref S[152])) ? J.Get(t25, N.done, ref S[153]) : default(Val)))) { _ = J.Set(J.Get(J.Get(self, N.G, ref S[159]), N.player, ref S[160]), N.airJumps, ref S[161], ((J.T(out double t27, J.Gn(J.Get(J.Get(self, N.G, ref S[156]), N.player, ref S[157]), N.airJumps, ref S[158])) ? t27 : 0d) + 1d));
}
_ = J.Set(J.Get(self, N.G, ref S[167]), N.longMul, ref S[168], (J.T((J.NN(out Val t29, J.Get(J.Get(J.Get(self, N.G, ref S[163]), N.state, ref S[164]), N.pyramid, ref S[165])) ? J.Get(t29, N.done, ref S[166]) : default(Val))) ? 1.25d : 1d));
_ = J.Set(J.Get(self, N.G, ref S[174]), N.springcap, ref S[175], !!J.T((J.NN(out Val t31, J.Get(J.Get(J.Get(self, N.G, ref S[170]), N.state, ref S[171]), N.sporeway, ref S[172])) ? J.Get(t31, N.done, ref S[173]) : default(Val))));
_ = J.Set(J.Get(self, N.G, ref S[181]), N.sash, ref S[182], !!J.T((J.NN(out Val t33, J.Get(J.Get(J.Get(self, N.G, ref S[177]), N.state, ref S[178]), N.scalehouse, ref S[179])) ? J.Get(t33, N.done, ref S[180]) : default(Val))));
_ = J.Set(J.Get(self, N.G, ref S[188]), N.dodgeMul, ref S[189], (J.T((J.NN(out Val t35, J.Get(J.Get(J.Get(self, N.G, ref S[184]), N.state, ref S[185]), N.mill, ref S[186])) ? J.Get(t35, N.done, ref S[187]) : default(Val))) ? 1.33d : 1d));
_ = J.Set(J.Get(self, N.G, ref S[195]), N.moteMul, ref S[196], (J.T((J.NN(out Val t37, J.Get(J.Get(J.Get(self, N.G, ref S[191]), N.state, ref S[192]), N.kaleido, ref S[193])) ? J.Get(t37, N.done, ref S[194]) : default(Val))) ? 2d : 1d));
_ = J.Set(J.Get(self, N.G, ref S[202]), N.sprintMul, ref S[203], (J.T((J.NN(out Val t39, J.Get(J.Get(J.Get(self, N.G, ref S[198]), N.state, ref S[199]), N.alm, ref S[200])) ? J.Get(t39, N.done, ref S[201]) : default(Val))) ? 1.2d : 1d));
_ = J.Set(J.Get(self, N.G, ref S[209]), N.kite, ref S[210], !!J.T((J.NN(out Val t41, J.Get(J.Get(J.Get(self, N.G, ref S[205]), N.state, ref S[206]), N.gran, ref S[207])) ? J.Get(t41, N.done, ref S[208]) : default(Val))));
_ = J.Set(J.Get(self, N.G, ref S[216]), N.gourd, ref S[217], !!J.T((J.NN(out Val t43, J.Get(J.Get(J.Get(self, N.G, ref S[212]), N.state, ref S[213]), N.wstair, ref S[214])) ? J.Get(t43, N.done, ref S[215]) : default(Val))));
_ = J.Set(J.Get(self, N.G, ref S[223]), N.kickMul, ref S[224], (J.T((J.NN(out Val t45, J.Get(J.Get(J.Get(self, N.G, ref S[219]), N.state, ref S[220]), N.barn, ref S[221])) ? J.Get(t45, N.done, ref S[222]) : default(Val))) ? 1.3d : 1d));
_ = J.Set(J.Get(self, N.G, ref S[230]), N.reachMul, ref S[231], (J.T((J.NN(out Val t47, J.Get(J.Get(J.Get(self, N.G, ref S[226]), N.state, ref S[227]), N.round, ref S[228])) ? J.Get(t47, N.done, ref S[229]) : default(Val))) ? 1.25d : 1d));
_ = J.Set(J.Get(self, N.G, ref S[237]), N.lodestar, ref S[238], !!J.T((J.NN(out Val t49, J.Get(J.Get(J.Get(self, N.G, ref S[233]), N.state, ref S[234]), N.lstar, ref S[235])) ? J.Get(t49, N.done, ref S[236]) : default(Val))));
_ = J.Set(J.Get(self, N.G, ref S[244]), N.kilnMitts, ref S[245], !!J.T((J.NN(out Val t51, J.Get(J.Get(J.Get(self, N.G, ref S[240]), N.state, ref S[241]), N.skiln, ref S[242])) ? J.Get(t51, N.done, ref S[243]) : default(Val))));
_ = J.Set(J.Get(self, N.G, ref S[251]), N.bracers, ref S[252], !!J.T((J.NN(out Val t53, J.Get(J.Get(J.Get(self, N.G, ref S[247]), N.state, ref S[248]), N.oak, ref S[249])) ? J.Get(t53, N.done, ref S[250]) : default(Val))));
_ = J.Set(J.Get(self, N.G, ref S[258]), N.slippers, ref S[259], !!J.T((J.NN(out Val t55, J.Get(J.Get(J.Get(self, N.G, ref S[254]), N.state, ref S[255]), N.play, ref S[256])) ? J.Get(t55, N.done, ref S[257]) : default(Val))));
_ = J.Set(J.Get(self, N.G, ref S[265]), N.blades, ref S[266], !!J.T((J.NN(out Val t57, J.Get(J.Get(J.Get(self, N.G, ref S[261]), N.state, ref S[262]), N.rlight, ref S[263])) ? J.Get(t57, N.done, ref S[264]) : default(Val))));
if (J.T((J.NN(out Val t58, J.Get(J.Get(J.Get(self, N.G, ref S[267]), N.state, ref S[268]), N.forge, ref S[269])) ? J.Get(t58, N.done, ref S[270]) : default(Val)))) { _ = J.Set(J.Get(self, N.G, ref S[274]), N.cdRate, ref S[275], ((J.T(out double t60, J.Gn(J.Get(self, N.G, ref S[272]), N.cdRate, ref S[273])) ? t60 : 1d) * 1.25d));
}
return default(Val);
}
public static Val Charms_6_found(Val self, Val guardId_28) { Val k_29 = J.GetK(BY_GUARD_5, guardId_28);
if (!J.T(k_29)) { return default(Val);
}
Val c_30 = J.GetK(CHARMS_3, k_29);
Val w_31 = J.Get(J.Get(J.Get(self, N.G, ref S[276]), N.state, ref S[277]), N.charms, ref S[278]);
if (((J.Len(w_31) < MAX_WORN_4) && !J.T(J.M(w_31, N.includes, ref S[279], k_29)))) { _ = J.M(w_31, N.push, ref S[280], k_29);
}
_ = J.M(J.Get(self, N.G, ref S[281]), N.applyUpgrades, ref S[282]);
_ = J.M(self, N.hud, ref S[283]);
_ = J.M(J.Get(J.Get(self, N.G, ref S[284]), N.ui, ref S[285]), N.hint, ref S[286], string.Concat(new string[] { J.S(J.Add(J.M(J.At(J.Get(c_30, N.from, ref S[287]), 0d), N.toUpperCase, ref S[288]), J.M(J.Get(c_30, N.from, ref S[289]), N.slice, ref S[290], 1d))), " left something behind: the <b style=\"color:", J.S(J.Get(c_30, N.color, ref S[291])), "\">", J.S(J.Get(c_30, N.name, ref S[292])), "</b>. ", J.S(J.Get(c_30, N.desc, ref S[293])), ". ", (J.T(J.M(w_31, N.includes, ref S[294], k_29)) ? "You are wearing it." : "Wear it from the pause menu.") }), 14d);
return default(Val);
}
public static Val Charms_6_hud(Val self) { _ = J.Set(J.Get(self, N.el, ref S[306]), N.innerHTML, ref S[307], J.M(J.M(J.M(J.Get(J.Get(J.Get(self, N.G, ref S[296]), N.state, ref S[297]), N.charms, ref S[298]), N.filter, ref S[299], J.F1((_13, k_32) => J.M(self, N.on, ref S[300], k_32))), N.map, ref S[301], J.F1((_14, k_33) => (Val)(string.Concat(new string[] { "<span class=\"charm\" style=\"--c:", J.S(J.Get(J.GetK(CHARMS_3, k_33), N.color, ref S[302])), "\">", J.S(J.M(J.Get(J.GetK(CHARMS_3, k_33), N.name, ref S[303]), N.replace, ref S[304], " Charm", "")), "</span>" })))), N.join, ref S[305], ""));
return default(Val);
}
public static Val Charms_6_line(Val self) { Val o_34 = J.M(self, N.owned, ref S[308]);
return (Val)((J.T(J.Len(o_34)) ? (string.Concat("Charms (wear ", J.S(MAX_WORN_4), "): ") + J.S(J.M(J.M(o_34, N.map, ref S[309], J.F1((_16, k_35) => (Val)(string.Concat((J.T(J.M(self, N.on, ref S[310], k_35)) ? "&#9670;" : "&#9671;"), " ", J.S(J.M(J.Get(J.GetK(CHARMS_3, k_35), N.name, ref S[311]), N.replace, ref S[312], " Charm", "")))))), N.join, ref S[313], " &nbsp; "))) : "Charms: beat a world guardian to find one"));
}
public static Val Charms_6_card(Val self, Val k_36) { Val c_37 = J.GetK(CHARMS_3, k_36);
return (Val)(string.Concat(new string[] { "<div class=\"pg-charm\" style=\"border-color:", J.S(J.Get(c_37, N.color, ref S[314])), "\"><b>", J.S(J.Get(c_37, N.name, ref S[315])), "</b>", (J.T(J.M(self, N.on, ref S[316], k_36)) ? " &nbsp;<i style=\"color:#e8b86a\">worn</i>" : ""), "<span>", J.S(J.Get(c_37, N.desc, ref S[317])), ". Left behind by ", J.S(J.Get(c_37, N.from, ref S[318])), ".</span></div>" }));
}
public static Val Charms_6_page(Val self) { Val o_38 = default(Val);
o_38 = J.M(self, N.owned, ref S[319]);
Val left_39 = J.M(Lib.Object_keys(CHARMS_3), N.filter, ref S[320], J.F1((_19, k_40) => (Val)(!J.T(J.M(o_38, N.includes, ref S[321], k_40)))));
return (Val)((("<div class=\"pg-h\">Charms</div>" + (J.T(J.Len(o_38)) ? (J.S(J.M(J.M(o_38, N.map, ref S[322], J.F1((_20, k_41) => J.M(self, N.card, ref S[323], k_41))), N.join, ref S[324], "")) + string.Concat("<p class=\"pg-foot\">Press <span class=\"btn a\">A</span> to choose which to wear (", J.S(MAX_WORN_4), " at once).</p>")) : "<p>Every world has a guardian. Beat it and you'll get a charm that gives you a new power.</p>")) + (J.T(J.Len(left_39)) ? string.Concat("<p class=\"pg-foot\">Still out there: ", J.S(J.Len(left_39)), " more, held by the guardians of other worlds.</p>") : "")));
}
public static Val Charms_6_menu(Val self, Val back_42) { Val G_43 = J.Get(self, N.G, ref S[325]);
Val o_44 = J.M(self, N.owned, ref S[326]);
if (!J.T(J.Len(o_44))) { return default(Val);
}
Val items_45 = J.M(o_44, N.map, ref S[327], J.F1((_22, k_46) => J.O(L4, J.F0((_23) => (Val)(string.Concat(J.S(J.Get(J.GetK(CHARMS_3, k_46), N.name, ref S[328])), (J.T(J.M(self, N.on, ref S[329], k_46)) ? " &nbsp;<small style=\"color:#e8b86a\">worn</small>" : "")))), J.F0((_24) => J.M(self, N.toggle, ref S[330], k_46)), true, J.F0((_25) => (Val)((J.S(J.M(self, N.card, ref S[331], k_46)) + string.Concat(new string[] { "<p class=\"pg-foot\">Press <span class=\"btn a\">A</span> to ", (J.T(J.M(self, N.on, ref S[332], k_46)) ? "take it off" : "wear it"), ". You can wear ", J.S(MAX_WORN_4), " at once; a third takes the place of the oldest.</p>" })))))));
_ = J.M(items_45, N.push, ref S[333], J.O(L5, J.F0((_26) => (Val)("Back")), J.F0((_27) => J.C(back_42))));
_ = J.M(J.Get(G_43, N.ui, ref S[334]), N.openPause, ref S[335], items_45, "Charms", false);
return default(Val);
}
}
}
