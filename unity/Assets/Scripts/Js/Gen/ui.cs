// Written by unity/tools/translate from src/ui.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_ui {
static readonly Site[] S = new Site[307];
static readonly Lit L0 = new Lit(N.ember, N.gale, N.terra, N.tide);
static readonly Lit L1 = new Lit(N.name, N.color, N.css);
static readonly Lit L2 = new Lit(N.s3304_, N.s3305_, N.s3306_, N.s3307_, N.s3308_, N.s3309_);
static readonly Lit L3 = new Lit(N.name, N.css);
static readonly Lit L4 = new Lit(N.lines, N.i, N.shown, N.name, N.onDone, N.active, N.t, N.hold);
static readonly Lit L5 = new Lit(N.dialogueActive, N.skipping, N.calling, N.skipHint, N.endHint, N.endCall, N.skip, N.showHud, N.hearts, N.motes, N.refreshSlots, N.slots, N.sparks, N.dark, N.boss, N.objective, N.call, N.hint, N.prompt, N.banner, N.fadeTo, N.sail, N.sailProgress, N.flash, N.say, N.update, N.loadProgress, N.titleReady, N.titleMenu, N.titleControls, N.hideTitle, N.pause, N.openPause, N.closePause, N.drawPause, N.updatePause, N.error);
static readonly Lit L6 = new Lit(N.length);
static readonly Lit L7 = new Lit(N.open, N.sel, N.items);
public static string VIEW_BTN_4;
public static string DPAD_UP_5;
public static string DPAD_DOWN_6;
public static Val WISP_INFO_7;
public static Val COMBO_INFO_8;
public static string lastHearts_9;
public static Val lastSlots_10;
public static Val objTimer_11;
public static Val hintTimer_12;
public static double bannerTimer_13;
public static double callTimer_14;
public static Val dlg_16;
public static Val ui_17;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; VIEW_BTN_4 = default(string); DPAD_UP_5 = default(string); DPAD_DOWN_6 = default(string); WISP_INFO_7 = default(Val); COMBO_INFO_8 = default(Val); lastHearts_9 = default(string); lastSlots_10 = default(Val); objTimer_11 = default(Val); hintTimer_12 = default(Val); bannerTimer_13 = default(double); callTimer_14 = default(double); dlg_16 = default(Val); ui_17 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_audio.Init();
Main();
}
static Val Main() { Val self = default(Val);
VIEW_BTN_4 = "<span class=\"btn ico\"><svg viewBox=\"0 0 24 24\"><rect x=\"3\" y=\"8\" width=\"12\" height=\"10\" rx=\"1.5\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2\"/><rect x=\"9\" y=\"4\" width=\"12\" height=\"10\" rx=\"1.5\" fill=\"#2a3145\" stroke=\"#fff\" stroke-width=\"2\"/></svg></span>";
DPAD_UP_5 = "<span class=\"btn ico\"><svg viewBox=\"0 0 24 24\"><path d=\"M9 2h6v7h7v6h-7v7H9v-7H2V9h7z\" fill=\"rgba(255,255,255,.3)\"/><path d=\"M9 2h6v7H9z\" fill=\"#fff\"/></svg></span>";
DPAD_DOWN_6 = "<span class=\"btn ico\"><svg viewBox=\"0 0 24 24\"><path d=\"M9 2h6v7h7v6h-7v7H9v-7H2V9h7z\" fill=\"rgba(255,255,255,.3)\"/><path d=\"M9 15h6v7H9z\" fill=\"#fff\"/></svg></span>";
WISP_INFO_7 = J.O(L0, J.O(L1, "Ember", "#ff8a3c", "radial-gradient(#fff6c8, #ffa23c 50%, #e2541c)"), J.O(L1, "Gale", "#7fe6ff", "radial-gradient(#ffffff, #8fe9ff 50%, #3aa6d8)"), J.O(L1, "Terra", "#b6e36a", "radial-gradient(#f4ffd0, #b6e36a 50%, #6c9a3a)"), J.O(L1, "Tide", "#5a9cff", "radial-gradient(#eaf4ff, #6aa8ff 50%, #2f5fd0)"));
COMBO_INFO_8 = J.O(L2, J.O(L3, "Firewhirl", "conic-gradient(#ffa23c, #8fe9ff, #ffa23c)"), J.O(L3, "Skystone", "conic-gradient(#8fe9ff, #b6e36a, #8fe9ff)"), J.O(L3, "Meteor", "conic-gradient(#ffa23c, #b6e36a, #ffa23c)"), J.O(L3, "Geyser", "conic-gradient(#ffa23c, #6aa8ff, #ffa23c)"), J.O(L3, "Frostpath", "conic-gradient(#8fe9ff, #6aa8ff, #ffffff, #8fe9ff)"), J.O(L3, "Bloom", "conic-gradient(#b6e36a, #6aa8ff, #b6e36a)"));
lastHearts_9 = "";
lastSlots_10 = (Val)("");
objTimer_11 = (Val)(0d);
hintTimer_12 = (Val)(0d);
bannerTimer_13 = 0d;
callTimer_14 = 0d;
dlg_16 = J.O(L4, J.A(), 0d, 0d, "", Val.Null, false, 0d, 0d);
ui_17 = J.O(L5, J.F0((_1) => J.Get(dlg_16, N.active, ref S[0])), false, J.F0((_2) => (Val)((callTimer_14 > 0d))), J.F1((self3, v_21) => { _ = J.M(J.Get(__2("skip"), N.classList, ref S[1]), N.toggle, ref S[2], "hidden", !J.T(v_21));
return default(Val);
}), J.F0((self4) => { _ = (hintTimer_12 = (Val)(0d));
_ = J.M(J.Get(__2("hint"), N.classList, ref S[3]), N.add, ref S[4], "hidden");
_ = (objTimer_11 = (Val)(0d));
_ = J.M(J.Get(__2("objective"), N.classList, ref S[5]), N.remove, ref S[6], "show");
return default(Val);
}), J.F0((self5) => { _ = (callTimer_14 = 0d);
_ = J.M(J.Get(__2("call"), N.classList, ref S[7]), N.remove, ref S[8], "show");
return default(Val);
}), J.F0((self6) => { _ = J.Set(ui_17, N.skipping, ref S[9], true);
{ double i_22 = 0d;
for (; ((i_22 < 60d) && J.T(J.Get(dlg_16, N.active, ref S[10]))); i_22++) { { _ = shut_15();
} } }
_ = J.Set(ui_17, N.skipping, ref S[11], false);
_ = J.Set(dlg_16, N.hold, ref S[12], (-1d));
return default(Val);
}), J.F1((self7, v_23) => { _ = J.M(J.Get(__2("hud"), N.classList, ref S[13]), N.toggle, ref S[14], "hidden", !J.T(v_23));
return default(Val);
}), J.F2((self8, hp_24, max_25) => { Val dropped_27 = default(Val);
string key_26 = ((J.S(hp_24) + "/") + J.S(max_25));
if ((key_26 == lastHearts_9)) { return default(Val);
}
dropped_27 = (J.T(out Val t1, (Val)(lastHearts_9)) ? (Val)((J.N(hp_24) < J.N(J.At(J.M((Val)(lastHearts_9), N.split, ref S[16], "/"), 0d)))) : t1);
_ = (lastHearts_9 = key_26);
_ = J.Set(__2("hearts"), N.innerHTML, ref S[18], J.M(Lib.Array_from(J.O(L6, max_25), J.F2((_9, __28, i_29) => (Val)(string.Concat(new string[] { "<div class=\"heart ", ((J.T(dropped_27) && J.Eq(i_29, hp_24)) ? "pop" : ""), "\">", HEART_3(J.Lt(i_29, hp_24)), "</div>" })))), N.join, ref S[17], ""));
return default(Val);
}), J.F1((self10, n_30) => { Val e_31 = __2("mote-count");
if (!J.Eq(J.Get(e_31, N.textContent, ref S[19]), (Val)(Lib.String(n_30)))) { _ = J.Set(e_31, N.textContent, ref S[20], n_30);
Val m_32 = __2("motes");
_ = J.M(J.Get(m_32, N.classList, ref S[21]), N.remove, ref S[22], "pop");
_ = J.Void(J.Get(m_32, N.offsetWidth, ref S[23]));
_ = J.M(J.Get(m_32, N.classList, ref S[24]), N.add, ref S[25], "pop");
}
return default(Val);
}), J.F0((self11) => { _ = (lastSlots_10 = (Val)(""));
return default(Val);
}), J.F6((self12, s1_33, s2_34, combo_35, cd1_36, cd2_37, cdc_38) => { Val key_39 = J.M(J.A(s1_33, s2_34, combo_35), N.join, ref S[26]);
if (!J.Eq(key_39, lastSlots_10)) { _ = (lastSlots_10 = key_39);
string mk_41(Val w_42, string btn_43, string cls_44) => (J.T(w_42) ? string.Concat(new string[] { "<div class=\"slot\" id=\"slot-", btn_43, "\"><span class=\"btn ", cls_44, "\">", btn_43, "</span><div class=\"orb\" style=\"background:", J.S(J.Get(J.GetK(WISP_INFO_7, w_42), N.css, ref S[27])), "\"></div><div class=\"cd\"></div><div class=\"nm\">", J.S(J.Get(J.GetK(WISP_INFO_7, w_42), N.name, ref S[28])), "</div></div>" }) : "");
_ = J.Set(__2("slots"), N.innerHTML, ref S[31], (((J.T(combo_35) ? string.Concat(new string[] { "<div class=\"slot combo\" id=\"slot-RT\"><span class=\"btn\">RT</span><div class=\"orb\" style=\"background:", J.S(J.Get(J.GetK(COMBO_INFO_8, combo_35), N.css, ref S[29])), "\"></div><div class=\"cd\"></div><div class=\"nm\">", J.S(J.Get(J.GetK(COMBO_INFO_8, combo_35), N.name, ref S[30])), "</div></div>" }) : "") + mk_41(s1_33, "X", "x")) + mk_41(s2_34, "Y", "y")));
}
Val set_40(string id_45, Val v_46) { Val e_47 = J.M(Lib.g_document, N.querySelector, ref S[32], string.Concat("#slot-", id_45, " .cd"));
if (J.T(e_47)) { _ = J.Set(J.Get(e_47, N.style, ref S[34]), N.transform, ref S[35], string.Concat("scaleY(", J.S(Lib.Max(0d, Lib.Min(1d, J.N(v_46)))), ")"));
}
return default(Val);
}
_ = set_40("X", cd1_36);
_ = set_40("Y", cd2_37);
_ = set_40("RT", cdc_38);
return default(Val);
}), J.F2((self15, n_48, total_49) => { Val e_50 = __2("sparks");
_ = J.M(J.Get(e_50, N.classList, ref S[36]), N.toggle, ref S[37], "hidden", J.Eq(n_48, (Val)(0d)));
_ = J.Set(__2("spark-count"), N.textContent, ref S[38], string.Concat(J.S(n_48), " / ", J.S(total_49)));
return default(Val);
}), J.F1((self16, v_51) => { _ = J.Set(J.Get(__2("dark"), N.style, ref S[40]), N.opacity, ref S[41], (Lib.Max(0d, Lib.Min(1d, J.N(v_51))) * 0.85d));
return default(Val);
}), J.F2((self17, frac_52, p17_1) => { Val name_53 = J.Def(p17_1) ? p17_1 : (Val)("The Hush");
Val e_54 = __2("boss");
_ = J.M(J.Get(e_54, N.classList, ref S[42]), N.toggle, ref S[43], "hidden", J.Eq(frac_52, Val.Null));
if (!J.Eq(frac_52, Val.Null)) { _ = J.Set(J.Get(__2("boss-fill"), N.style, ref S[45]), N.width, ref S[46], (J.S(Lib.Max(0d, (J.N(frac_52) * 100d))) + "%"));
if (!J.Eq(J.Get(self17, N.bossName, ref S[47]), name_53)) { _ = J.Set(self17, N.bossName, ref S[48], name_53);
_ = J.Set(__2("boss-name"), N.textContent, ref S[49], name_53);
}
}
return default(Val);
}), J.F2((self18, text_55, p18_1) => { Val secs_56 = J.Def(p18_1) ? p18_1 : (Val)(7d);
Val e_57 = __2("objective");
_ = J.Set(e_57, N.innerHTML, ref S[50], text_55);
_ = J.M(J.Get(e_57, N.classList, ref S[51]), N.add, ref S[52], "show");
_ = (objTimer_11 = secs_56);
return default(Val);
}), J.F3((self19, name_58, text_59, p19_2) => { Val secs_60 = J.Def(p19_2) ? p19_2 : (Val)(4d);
Val e_61 = __2("call");
Val b_62 = J.M(Lib.g_document, N.createElement, ref S[53], "b");
_ = J.Set(b_62, N.textContent, ref S[54], name_58);
_ = J.M(e_61, N.replaceChildren, ref S[55], b_62, text_59);
_ = J.M(J.Get(e_61, N.classList, ref S[56]), N.add, ref S[57], "show");
_ = (callTimer_14 = Lib.Max(J.N(secs_60), (1.6d + (J.Len(text_59) * 0.055d))));
return default(Val);
}), J.F2((self20, html_63, p20_1) => { Val secs_64 = J.Def(p20_1) ? p20_1 : (Val)(8d);
Val e_65 = __2("hint");
_ = J.Set(e_65, N.innerHTML, ref S[58], html_63);
_ = J.M(J.Get(e_65, N.classList, ref S[59]), N.remove, ref S[60], "hidden");
_ = (hintTimer_12 = secs_64);
return default(Val);
}), J.F1((self21, html_66) => { Val e_67 = __2("prompt");
if (!J.T(html_66)) { _ = J.M(J.Get(e_67, N.classList, ref S[61]), N.add, ref S[62], "hidden");
return default(Val);
}
if (!J.Eq(J.Get(e_67, N.innerHTML, ref S[63]), html_66)) { _ = J.Set(e_67, N.innerHTML, ref S[64], html_66);
}
_ = J.M(J.Get(e_67, N.classList, ref S[65]), N.remove, ref S[66], "hidden");
return default(Val);
}), J.F3((self22, small_68, big_69, p22_2) => { Val sub_70 = J.Def(p22_2) ? p22_2 : (Val)("");
_ = J.Set(__2("banner-small"), N.innerHTML, ref S[67], small_68);
_ = J.Set(__2("banner-big"), N.textContent, ref S[68], big_69);
_ = J.Set(__2("banner-sub"), N.innerHTML, ref S[69], sub_70);
Val b_71 = __2("banner");
_ = J.M(J.Get(b_71, N.classList, ref S[70]), N.add, ref S[71], "hidden");
_ = J.Void(J.Get(b_71, N.offsetWidth, ref S[72]));
_ = J.M(J.Get(b_71, N.classList, ref S[73]), N.remove, ref S[74], "hidden");
_ = (bannerTimer_13 = 4.6d);
return default(Val);
}), J.F3((self23, amount_72, p23_1, p23_2) => { Val secs_73 = J.Def(p23_1) ? p23_1 : (Val)(0.6d);
Val color_74 = J.Def(p23_2) ? p23_2 : (Val)("#0b0f1a");
Val f_75 = __2("fade");
_ = J.Set(J.Get(f_75, N.style, ref S[76]), N.background, ref S[77], color_74);
_ = J.Set(J.Get(f_75, N.style, ref S[79]), N.transition, ref S[80], string.Concat("opacity ", J.S(secs_73), "s"));
_ = J.Set(J.Get(f_75, N.style, ref S[82]), N.opacity, ref S[83], amount_72);
return default(Val);
}), J.F2((self24, name_76, p24_1) => { Val over_77 = J.Def(p24_1) ? p24_1 : (Val)("sailing to");
_ = J.M(J.Get(__2("sail"), N.classList, ref S[84]), N.toggle, ref S[85], "hidden", !J.T(name_76));
if (J.T(name_76)) { _ = J.Set(__2("sail-over"), N.textContent, ref S[86], over_77);
_ = J.Set(__2("sail-name"), N.textContent, ref S[87], name_76);
_ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[89]), N.width, ref S[90], "0");
}
return default(Val);
}), J.F1((self25, f_78) => { _ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[92]), N.width, ref S[93], (J.S(Lib.Round((J.N(f_78) * 100d))) + "%"));
return default(Val);
}), J.F2((self26, p26_0, p26_1) => { Val amount_79 = J.Def(p26_0) ? p26_0 : (Val)(0.8d);
Val color_80 = J.Def(p26_1) ? p26_1 : (Val)("#fff");
Val f_81 = __2("fade");
_ = J.Set(J.Get(f_81, N.style, ref S[95]), N.transition, ref S[96], "none");
_ = J.Set(J.Get(f_81, N.style, ref S[98]), N.background, ref S[99], color_80);
_ = J.Set(J.Get(f_81, N.style, ref S[101]), N.opacity, ref S[102], amount_79);
_ = J.Void(J.Get(f_81, N.offsetWidth, ref S[103]));
_ = J.Set(J.Get(f_81, N.style, ref S[105]), N.transition, ref S[106], "opacity 1.6s");
_ = J.Set(J.Get(f_81, N.style, ref S[108]), N.opacity, ref S[109], 0d);
return default(Val);
}), J.F3((self27, name_82, lines_83, onDone_84) => { _ = J.Set(dlg_16, N.name, ref S[110], name_82);
_ = J.Set(dlg_16, N.lines, ref S[111], lines_83);
_ = J.Set(dlg_16, N.i, ref S[112], 0d);
_ = J.Set(dlg_16, N.shown, ref S[113], 0d);
_ = J.Set(dlg_16, N.onDone, ref S[114], onDone_84);
_ = J.Set(dlg_16, N.active, ref S[115], true);
_ = J.Set(dlg_16, N.t, ref S[116], 0d);
_ = J.M(J.Get(__2("dialogue"), N.classList, ref S[117]), N.remove, ref S[118], "hidden");
_ = J.Set(__2("dlg-name"), N.textContent, ref S[119], name_82);
_ = J.Set(__2("dlg-text"), N.textContent, ref S[120], "");
return default(Val);
}), J.F2((self28, dt_85, input_86) => { if (((J.N(objTimer_11) > 0d) && (J.N((objTimer_11 = (J.N(objTimer_11) - J.N(dt_85)))) <= 0d))) { _ = J.M(J.Get(__2("objective"), N.classList, ref S[121]), N.remove, ref S[122], "show");
}
if (((callTimer_14 > 0d) && ((callTimer_14 = (callTimer_14 - J.N(dt_85))) <= 0d))) { _ = J.M(J.Get(__2("call"), N.classList, ref S[123]), N.remove, ref S[124], "show");
}
if (((J.N(hintTimer_12) > 0d) && (J.N((hintTimer_12 = (J.N(hintTimer_12) - J.N(dt_85)))) <= 0d))) { _ = J.M(J.Get(__2("hint"), N.classList, ref S[125]), N.add, ref S[126], "hidden");
}
if (((bannerTimer_13 > 0d) && ((bannerTimer_13 = (bannerTimer_13 - J.N(dt_85))) <= 0d))) { _ = J.M(J.Get(__2("banner"), N.classList, ref S[127]), N.add, ref S[128], "hidden");
}
if (J.T(J.Get(dlg_16, N.active, ref S[129]))) { Val line_87 = J.GetK(J.Get(dlg_16, N.lines, ref S[130]), J.Get(dlg_16, N.i, ref S[131]));
_ = J.Set(dlg_16, N.t, ref S[133], J.Add(J.Get(dlg_16, N.t, ref S[132]), dt_85));
if (!J.T(J.Get(J.Get(input_86, N.held, ref S[134]), N.back, ref S[135]))) { _ = J.Set(dlg_16, N.hold, ref S[136], 0d);
} else if (((J.N(J.Get(dlg_16, N.hold, ref S[138])) >= 0d) && (J.N(J.Set(dlg_16, N.hold, ref S[142], J.Add(J.Get(dlg_16, N.hold, ref S[141]), dt_85))) > 0.45d))) { _ = J.M(ui_17, N.skip, ref S[143]);
return default(Val);
}

if ((J.N(J.Get(dlg_16, N.shown, ref S[145])) < J.Len(line_87))) { double before_88 = Math.Floor(J.N(J.Get(dlg_16, N.shown, ref S[146])));
_ = J.Set(dlg_16, N.shown, ref S[148], Lib.Min(J.Len(line_87), J.N(J.Add(J.Get(dlg_16, N.shown, ref S[147]), (Val)((J.N(dt_85) * 55d))))));
if (((Math.Floor(J.N(J.Get(dlg_16, N.shown, ref S[149]))) != before_88) && ((before_88 % 3d) == 0d))) { _ = M_audio.sfx_20((Val)("talk"), 1d);
}
_ = J.Set(__2("dlg-text"), N.textContent, ref S[152], J.M(line_87, N.slice, ref S[150], 0d, Math.Floor(J.N(J.Get(dlg_16, N.shown, ref S[151])))));
}
if (((J.N(J.Get(dlg_16, N.t, ref S[154])) > 0.15d) && (J.T(J.Get(J.Get(input_86, N.pressed, ref S[155]), N.confirm, ref S[156])) || J.T(J.Get(J.Get(input_86, N.pressed, ref S[157]), N.interact, ref S[158]))))) { if ((J.N(J.Get(dlg_16, N.shown, ref S[160])) < J.Len(line_87))) { _ = J.Set(dlg_16, N.shown, ref S[161], J.Len(line_87));
_ = J.Set(__2("dlg-text"), N.textContent, ref S[162], line_87);
} else if ((J.N(J.Set(dlg_16, N.i, ref S[167], J.N(J.Get(dlg_16, N.i, ref S[166])) + 1d)) >= J.Len(J.Get(dlg_16, N.lines, ref S[168])))) { _ = shut_15();
} else { _ = J.Set(dlg_16, N.shown, ref S[169], 0d);
_ = J.Set(dlg_16, N.t, ref S[170], 0d);
}

}
}
return default(Val);
}), J.F2((self29, f_89, note_90) => { _ = J.Set(J.Get(__2("load-fill"), N.style, ref S[172]), N.width, ref S[173], (J.S(Lib.Round((J.N(f_89) * 100d))) + "%"));
if (J.T(note_90)) { _ = J.Set(__2("load-note"), N.textContent, ref S[174], note_90);
}
return default(Val);
}), J.F0((self30) => { _ = J.M(J.Get(__2("load-bar"), N.classList, ref S[175]), N.add, ref S[176], "hidden");
_ = J.M(J.Get(__2("load-note"), N.classList, ref S[177]), N.add, ref S[178], "hidden");
_ = J.M(J.Get(__2("title-menu"), N.classList, ref S[179]), N.remove, ref S[180], "hidden");
return default(Val);
}), J.F3((self31, items_91, sel_92, onPick_93) => { Val m_94 = __2("title-menu");
_ = J.Set(m_94, N.innerHTML, ref S[187], J.M(J.M(items_91, N.map, ref S[181], J.F2((_32, it_95, i_96) => (Val)(string.Concat(new string[] { "<div class=\"tm-item", (J.Eq(i_96, sel_92) ? " sel" : ""), (J.T(J.Get(it_95, N.dim, ref S[182])) ? " dim" : ""), "\" data-i=\"", J.S(i_96), "\">", J.S(J.Get(it_95, N.label, ref S[183])), (J.T(J.Get(it_95, N.sub, ref S[184])) ? string.Concat("<span class=\"tm-sub\">", J.S(J.Get(it_95, N.sub, ref S[185])), "</span>") : ""), "</div>" })))), N.join, ref S[186], ""));
_ = J.M(J.M(m_94, N.querySelectorAll, ref S[188], ".tm-item"), N.forEach, ref S[189], J.F1((_33, e_97) => { _ = J.Set(e_97, N.onmouseenter, ref S[192], J.F0((_34) => J.C(onPick_93, J.N(J.Get(J.Get(e_97, N.dataset, ref S[190]), N.i, ref S[191])), false)));
_ = J.Set(e_97, N.onclick, ref S[195], J.F0((_35) => J.C(onPick_93, J.N(J.Get(J.Get(e_97, N.dataset, ref S[193]), N.i, ref S[194])), true)));
return default(Val);
}));
return default(Val);
}), J.F1((self36, on_98) => { Val c_99 = __2("title-controls");
if (J.T(on_98)) { _ = J.Set(c_99, N.innerHTML, ref S[197], ("<h3>Controls</h3>" + J.S(J.Get(__2("pause-controls"), N.innerHTML, ref S[196]))));
}
_ = J.M(J.Get(c_99, N.classList, ref S[198]), N.toggle, ref S[199], "hidden", !J.T(on_98));
_ = J.M(J.Get(__2("title-menu"), N.classList, ref S[200]), N.toggle, ref S[201], "hidden", on_98);
_ = J.M(J.Get(__2("title"), N.classList, ref S[202]), N.toggle, ref S[203], "quiet", on_98);
return default(Val);
}), J.F0((self37) => { _ = J.M(J.Get(__2("title"), N.classList, ref S[204]), N.add, ref S[205], "out");
return default(Val);
}), J.O(L7, false, 0d, J.A()), J.F4((self38, items_100, p38_1, _controls_102, p38_3) => { Val title_101 = J.Def(p38_1) ? p38_1 : (Val)("Paused");
Val meta_103 = J.Def(p38_3) ? p38_3 : (Val)("");
Val p_104 = J.Get(self38, N.pause, ref S[206]);
_ = J.Set(p_104, N.open, ref S[207], true);
_ = J.Set(p_104, N.sel, ref S[208], 0d);
_ = J.Set(p_104, N.items, ref S[209], items_100);
_ = J.Set(p_104, N.onBack, ref S[210], Val.Null);
_ = J.Set(__2("pause-title"), N.textContent, ref S[211], title_101);
_ = J.Set(__2("pause-meta"), N.innerHTML, ref S[212], meta_103);
_ = J.M(J.Get(__2("pause"), N.classList, ref S[213]), N.remove, ref S[214], "hidden");
_ = J.M(self38, N.drawPause, ref S[215]);
return default(Val);
}), J.F0((self39) => { _ = J.Set(J.Get(self39, N.pause, ref S[217]), N.open, ref S[218], false);
_ = J.M(J.Get(__2("pause"), N.classList, ref S[219]), N.add, ref S[220], "hidden");
return default(Val);
}), J.F0((self40) => { Val p_105 = default(Val);
Val a_109 = default(Val);
p_105 = J.Get(self40, N.pause, ref S[221]);
Val paged_106 = J.M(J.Get(p_105, N.items, ref S[222]), N.some, ref S[223], J.F1((_41, it_112) => J.Get(it_112, N.page, ref S[224])));
Val cur_107 = J.GetK(J.Get(p_105, N.items, ref S[225]), J.Get(p_105, N.sel, ref S[226]));
Val tall_108 = J.M(J.Get(p_105, N.items, ref S[227]), N.map, ref S[228], J.F1((_42, it_113) => (Val)(((J.Len(J.M(J.M(it_113, N.label, ref S[231]), N.replace, ref S[232], Lib.Regex("<[^>]*>|&nbsp;", "g"), "")) > 23d) ? 1.67d : 1d))));
a_109 = (Val)(0d);
double N_110 = J.Len(J.Get(p_105, N.items, ref S[233]));
if ((J.N(J.M(tall_108, N.reduce, ref S[235], J.F2((_44, x_114, y_115) => J.Add(x_114, y_115)), 0d)) > 10.1d)) { Val sum_116 = J.GetK(tall_108, J.Get(p_105, N.sel, ref S[236]));
Val e_117 = J.Get(p_105, N.sel, ref S[237]);
_ = (a_109 = J.Get(p_105, N.sel, ref S[238]));
{ for (; true; ) { { bool up_118 = ((J.N(a_109) > 0d) && (J.N(J.Add(sum_116, J.At(tall_108, (J.N(a_109) - 1d)))) <= 9.2d));
bool dn_119 = ((J.N(e_117) < (N_110 - 1d)) && (J.N(J.Add(sum_116, J.GetK(tall_108, J.Add(e_117, (Val)(1d))))) <= 9.2d));
if ((!up_118 && !dn_119)) { break;
}
if ((up_118 && (!dn_119 || ((J.N(J.Get(p_105, N.sel, ref S[241])) - J.N(a_109)) <= (J.N(e_117) - J.N(J.Get(p_105, N.sel, ref S[242]))))))) { _ = (sum_116 = J.Add(sum_116, J.At(tall_108, J.N(a_109 = J.N(a_109) - 1d))));
} else { _ = (sum_116 = J.Add(sum_116, J.At(tall_108, J.N(e_117 = J.N(e_117) + 1d))));
}
} } }
_ = (N_110 = ((J.N(e_117) - J.N(a_109)) + 1d));
}
_ = J.Set(__2("pause-items"), N.innerHTML, ref S[252], ((((J.N(a_109) > 0d) ? "<div class=\"pmore\">&hellip;</div>" : "") + J.S(J.M(J.M(J.M(J.M(J.Get(p_105, N.items, ref S[243]), N.slice, ref S[244], a_109, J.Add(a_109, (Val)(N_110))), N.map, ref S[245], J.F2((_45, it_120, j_121) => J.A(it_120, J.Add(a_109, j_121)))), N.map, ref S[246], J.F1((_46, p46_0) => { Val it_122 = J.At(p46_0, 0d);
Val i_123 = J.At(p46_0, 1d);
return (Val)(string.Concat(new string[] { "<div class=\"pitem ", (J.Eq(i_123, J.Get(p_105, N.sel, ref S[247])) ? "sel" : ""), "\">", J.S(J.M(it_122, N.label, ref S[248])), "</div>" })); })), N.join, ref S[249], ""))) + ((J.N(J.Add(a_109, (Val)(N_110))) < J.Len(J.Get(p_105, N.items, ref S[251]))) ? "<div class=\"pmore\">&hellip;</div>" : "")));
Val pg_111 = __2("pause-page");
_ = J.M(J.Get(pg_111, N.classList, ref S[253]), N.toggle, ref S[254], "hidden", !J.T(paged_106));
_ = J.M(J.Get(J.Get(__2("pause-items"), N.parentElement, ref S[255]), N.classList, ref S[256]), N.toggle, ref S[257], "two", paged_106);
if (J.T(paged_106)) { Val src_124 = (J.T(J.Get(cur_107, N.page, ref S[258])) ? cur_107 : J.M(J.Get(p_105, N.items, ref S[259]), N.find, ref S[260], J.F1((_47, it_126) => J.Get(it_126, N.page, ref S[261]))));
Val key_125 = J.M(src_124, N.label, ref S[262]);
if ((!J.Eq(J.Get(J.Get(pg_111, N.dataset, ref S[263]), N.k, ref S[264]), key_125) || J.T(J.Get(cur_107, N.live, ref S[265])))) { _ = J.Set(J.Get(pg_111, N.dataset, ref S[267]), N.k, ref S[268], key_125);
_ = J.Set(pg_111, N.innerHTML, ref S[270], J.M(src_124, N.page, ref S[269]));
_ = J.Set(pg_111, N.scrollTop, ref S[271], 0d);
}
}
return default(Val);
}), J.F1((self48, input_127) => { Val p_128 = J.Get(self48, N.pause, ref S[272]);
Val pg_129 = __2("pause-page");
if ((Math.Abs((J.T(out double t36, J.Gn(input_127, N.lookY, ref S[274])) ? t36 : 0d)) > 0.05d)) { _ = J.Set(pg_129, N.scrollTop, ref S[277], (J.Gn(pg_129, N.scrollTop, ref S[275]) + (J.Gn(input_127, N.lookY, ref S[276]) * 22d)));
}
if (J.T(J.Get(J.Get(input_127, N.pressed, ref S[278]), N.down, ref S[279]))) { _ = J.Set(p_128, N.sel, ref S[282], (J.N(J.Add(J.Get(p_128, N.sel, ref S[280]), (Val)(1d))) % J.Len(J.Get(p_128, N.items, ref S[281]))));
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self48, N.drawPause, ref S[283]);
}
if (J.T(J.Get(J.Get(input_127, N.pressed, ref S[284]), N.up, ref S[285]))) { _ = J.Set(p_128, N.sel, ref S[289], ((J.N(J.Add(J.Get(p_128, N.sel, ref S[286]), (Val)(J.Len(J.Get(p_128, N.items, ref S[287]))))) - 1d) % J.Len(J.Get(p_128, N.items, ref S[288]))));
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self48, N.drawPause, ref S[290]);
}
if (J.T(J.Get(J.Get(input_127, N.pressed, ref S[291]), N.confirm, ref S[292]))) { _ = M_audio.sfx_20((Val)("ui"), 1d);
if (J.Is1(out Val t37, J.GetK(J.Get(p_128, N.items, ref S[293]), J.Get(p_128, N.sel, ref S[294]))) && J.NN(out Val t38, J.Get(t37, N.act, ref S[295]))) { _ = J.CS(t38, t37); }
if (J.T(J.Get(p_128, N.open, ref S[296]))) { _ = J.M(self48, N.drawPause, ref S[297]);
}
}
return default(Val);
}), J.F1((self49, msg_130) => { Val e_131 = __2("err");
_ = J.Set(e_131, N.textContent, ref S[298], msg_130);
_ = J.M(J.Get(e_131, N.classList, ref S[299]), N.remove, ref S[300], "hidden");
return default(Val);
}));
return default(Val);
}
public static Val __2(string id_18) => J.M(Lib.g_document, N.getElementById, ref S[301], id_18);
public static string HEART_3(bool fill_19) => string.Concat("<svg viewBox=\"0 0 24 24\"><path d=\"M12 21s-7.5-4.9-9.6-9.4C.9 8.300 2.700 4.500 6.300 4.500c2.200 0 3.900 1.200 5.700 3.300 1.800-2.100 3.500-3.300 5.700-3.300 3.600 0 5.400 3.800 3.900 7.100C19.500 16.100 12 21 12 21z\" fill=\"", (fill_19 ? "#ff5a6e" : "rgba(20,24,40,.55)"), "\" stroke=\"#fff\" stroke-width=\"1.6\"/></svg>");
public static Val shut_15() { _ = J.Set(dlg_16, N.active, ref S[302], false);
_ = J.M(J.Get(__2("dialogue"), N.classList, ref S[303]), N.add, ref S[304], "hidden");
Val f_20 = J.Get(dlg_16, N.onDone, ref S[305]);
_ = J.Set(dlg_16, N.onDone, ref S[306], Val.Null);
if (J.T(f_20)) { _ = J.C(f_20);
}
return default(Val);
}
}
}
