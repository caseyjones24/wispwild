// Written by unity/tools/translate from src/ui.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_ui {
static readonly Site[] S = new Site[309];
static readonly Lit L0 = new Lit(N.ember, N.gale, N.terra, N.tide);
static readonly Lit L1 = new Lit(N.name, N.color, N.css);
static readonly Lit L2 = new Lit(N.s3335_, N.s3336_, N.s3337_, N.s3338_, N.s3339_, N.s3340_);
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
}), J.F4((self22, small_68, big_69, p22_2, p22_3) => { Val sub_70 = J.Def(p22_2) ? p22_2 : (Val)("");
Val low_71 = J.Def(p22_3) ? p22_3 : (Val)(false);
_ = J.Set(__2("banner-small"), N.innerHTML, ref S[67], small_68);
_ = J.Set(__2("banner-big"), N.textContent, ref S[68], big_69);
_ = J.Set(__2("banner-sub"), N.innerHTML, ref S[69], sub_70);
Val b_72 = __2("banner");
_ = J.M(J.Get(b_72, N.classList, ref S[70]), N.add, ref S[71], "hidden");
_ = J.M(J.Get(b_72, N.classList, ref S[72]), N.toggle, ref S[73], "low", low_71);
_ = J.Void(J.Get(b_72, N.offsetWidth, ref S[74]));
_ = J.M(J.Get(b_72, N.classList, ref S[75]), N.remove, ref S[76], "hidden");
_ = (bannerTimer_13 = 4.6d);
return default(Val);
}), J.F3((self23, amount_73, p23_1, p23_2) => { Val secs_74 = J.Def(p23_1) ? p23_1 : (Val)(0.6d);
Val color_75 = J.Def(p23_2) ? p23_2 : (Val)("#0b0f1a");
Val f_76 = __2("fade");
_ = J.Set(J.Get(f_76, N.style, ref S[78]), N.background, ref S[79], color_75);
_ = J.Set(J.Get(f_76, N.style, ref S[81]), N.transition, ref S[82], string.Concat("opacity ", J.S(secs_74), "s"));
_ = J.Set(J.Get(f_76, N.style, ref S[84]), N.opacity, ref S[85], amount_73);
return default(Val);
}), J.F2((self24, name_77, p24_1) => { Val over_78 = J.Def(p24_1) ? p24_1 : (Val)("sailing to");
_ = J.M(J.Get(__2("sail"), N.classList, ref S[86]), N.toggle, ref S[87], "hidden", !J.T(name_77));
if (J.T(name_77)) { _ = J.Set(__2("sail-over"), N.textContent, ref S[88], over_78);
_ = J.Set(__2("sail-name"), N.textContent, ref S[89], name_77);
_ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[91]), N.width, ref S[92], "0");
}
return default(Val);
}), J.F1((self25, f_79) => { _ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[94]), N.width, ref S[95], (J.S(Lib.Round((J.N(f_79) * 100d))) + "%"));
return default(Val);
}), J.F2((self26, p26_0, p26_1) => { Val amount_80 = J.Def(p26_0) ? p26_0 : (Val)(0.8d);
Val color_81 = J.Def(p26_1) ? p26_1 : (Val)("#fff");
Val f_82 = __2("fade");
_ = J.Set(J.Get(f_82, N.style, ref S[97]), N.transition, ref S[98], "none");
_ = J.Set(J.Get(f_82, N.style, ref S[100]), N.background, ref S[101], color_81);
_ = J.Set(J.Get(f_82, N.style, ref S[103]), N.opacity, ref S[104], amount_80);
_ = J.Void(J.Get(f_82, N.offsetWidth, ref S[105]));
_ = J.Set(J.Get(f_82, N.style, ref S[107]), N.transition, ref S[108], "opacity 1.6s");
_ = J.Set(J.Get(f_82, N.style, ref S[110]), N.opacity, ref S[111], 0d);
return default(Val);
}), J.F3((self27, name_83, lines_84, onDone_85) => { _ = J.Set(dlg_16, N.name, ref S[112], name_83);
_ = J.Set(dlg_16, N.lines, ref S[113], lines_84);
_ = J.Set(dlg_16, N.i, ref S[114], 0d);
_ = J.Set(dlg_16, N.shown, ref S[115], 0d);
_ = J.Set(dlg_16, N.onDone, ref S[116], onDone_85);
_ = J.Set(dlg_16, N.active, ref S[117], true);
_ = J.Set(dlg_16, N.t, ref S[118], 0d);
_ = J.M(J.Get(__2("dialogue"), N.classList, ref S[119]), N.remove, ref S[120], "hidden");
_ = J.Set(__2("dlg-name"), N.textContent, ref S[121], name_83);
_ = J.Set(__2("dlg-text"), N.textContent, ref S[122], "");
return default(Val);
}), J.F2((self28, dt_86, input_87) => { if (((J.N(objTimer_11) > 0d) && (J.N((objTimer_11 = (J.N(objTimer_11) - J.N(dt_86)))) <= 0d))) { _ = J.M(J.Get(__2("objective"), N.classList, ref S[123]), N.remove, ref S[124], "show");
}
if (((callTimer_14 > 0d) && ((callTimer_14 = (callTimer_14 - J.N(dt_86))) <= 0d))) { _ = J.M(J.Get(__2("call"), N.classList, ref S[125]), N.remove, ref S[126], "show");
}
if (((J.N(hintTimer_12) > 0d) && (J.N((hintTimer_12 = (J.N(hintTimer_12) - J.N(dt_86)))) <= 0d))) { _ = J.M(J.Get(__2("hint"), N.classList, ref S[127]), N.add, ref S[128], "hidden");
}
if (((bannerTimer_13 > 0d) && ((bannerTimer_13 = (bannerTimer_13 - J.N(dt_86))) <= 0d))) { _ = J.M(J.Get(__2("banner"), N.classList, ref S[129]), N.add, ref S[130], "hidden");
}
if (J.T(J.Get(dlg_16, N.active, ref S[131]))) { Val line_88 = J.GetK(J.Get(dlg_16, N.lines, ref S[132]), J.Get(dlg_16, N.i, ref S[133]));
_ = J.Set(dlg_16, N.t, ref S[135], J.Add(J.Get(dlg_16, N.t, ref S[134]), dt_86));
if (!J.T(J.Get(J.Get(input_87, N.held, ref S[136]), N.back, ref S[137]))) { _ = J.Set(dlg_16, N.hold, ref S[138], 0d);
} else if (((J.N(J.Get(dlg_16, N.hold, ref S[140])) >= 0d) && (J.N(J.Set(dlg_16, N.hold, ref S[144], J.Add(J.Get(dlg_16, N.hold, ref S[143]), dt_86))) > 0.45d))) { _ = J.M(ui_17, N.skip, ref S[145]);
return default(Val);
}

if ((J.N(J.Get(dlg_16, N.shown, ref S[147])) < J.Len(line_88))) { double before_89 = Math.Floor(J.N(J.Get(dlg_16, N.shown, ref S[148])));
_ = J.Set(dlg_16, N.shown, ref S[150], Lib.Min(J.Len(line_88), J.N(J.Add(J.Get(dlg_16, N.shown, ref S[149]), (Val)((J.N(dt_86) * 55d))))));
if (((Math.Floor(J.N(J.Get(dlg_16, N.shown, ref S[151]))) != before_89) && ((before_89 % 3d) == 0d))) { _ = M_audio.sfx_20((Val)("talk"), 1d);
}
_ = J.Set(__2("dlg-text"), N.textContent, ref S[154], J.M(line_88, N.slice, ref S[152], 0d, Math.Floor(J.N(J.Get(dlg_16, N.shown, ref S[153])))));
}
if (((J.N(J.Get(dlg_16, N.t, ref S[156])) > 0.15d) && (J.T(J.Get(J.Get(input_87, N.pressed, ref S[157]), N.confirm, ref S[158])) || J.T(J.Get(J.Get(input_87, N.pressed, ref S[159]), N.interact, ref S[160]))))) { if ((J.N(J.Get(dlg_16, N.shown, ref S[162])) < J.Len(line_88))) { _ = J.Set(dlg_16, N.shown, ref S[163], J.Len(line_88));
_ = J.Set(__2("dlg-text"), N.textContent, ref S[164], line_88);
} else if ((J.N(J.Set(dlg_16, N.i, ref S[169], J.N(J.Get(dlg_16, N.i, ref S[168])) + 1d)) >= J.Len(J.Get(dlg_16, N.lines, ref S[170])))) { _ = shut_15();
} else { _ = J.Set(dlg_16, N.shown, ref S[171], 0d);
_ = J.Set(dlg_16, N.t, ref S[172], 0d);
}

}
}
return default(Val);
}), J.F2((self29, f_90, note_91) => { _ = J.Set(J.Get(__2("load-fill"), N.style, ref S[174]), N.width, ref S[175], (J.S(Lib.Round((J.N(f_90) * 100d))) + "%"));
if (J.T(note_91)) { _ = J.Set(__2("load-note"), N.textContent, ref S[176], note_91);
}
return default(Val);
}), J.F0((self30) => { _ = J.M(J.Get(__2("load-bar"), N.classList, ref S[177]), N.add, ref S[178], "hidden");
_ = J.M(J.Get(__2("load-note"), N.classList, ref S[179]), N.add, ref S[180], "hidden");
_ = J.M(J.Get(__2("title-menu"), N.classList, ref S[181]), N.remove, ref S[182], "hidden");
return default(Val);
}), J.F3((self31, items_92, sel_93, onPick_94) => { Val m_95 = __2("title-menu");
_ = J.Set(m_95, N.innerHTML, ref S[189], J.M(J.M(items_92, N.map, ref S[183], J.F2((_32, it_96, i_97) => (Val)(string.Concat(new string[] { "<div class=\"tm-item", (J.Eq(i_97, sel_93) ? " sel" : ""), (J.T(J.Get(it_96, N.dim, ref S[184])) ? " dim" : ""), "\" data-i=\"", J.S(i_97), "\">", J.S(J.Get(it_96, N.label, ref S[185])), (J.T(J.Get(it_96, N.sub, ref S[186])) ? string.Concat("<span class=\"tm-sub\">", J.S(J.Get(it_96, N.sub, ref S[187])), "</span>") : ""), "</div>" })))), N.join, ref S[188], ""));
_ = J.M(J.M(m_95, N.querySelectorAll, ref S[190], ".tm-item"), N.forEach, ref S[191], J.F1((_33, e_98) => { _ = J.Set(e_98, N.onmouseenter, ref S[194], J.F0((_34) => J.C(onPick_94, J.N(J.Get(J.Get(e_98, N.dataset, ref S[192]), N.i, ref S[193])), false)));
_ = J.Set(e_98, N.onclick, ref S[197], J.F0((_35) => J.C(onPick_94, J.N(J.Get(J.Get(e_98, N.dataset, ref S[195]), N.i, ref S[196])), true)));
return default(Val);
}));
return default(Val);
}), J.F1((self36, on_99) => { Val c_100 = __2("title-controls");
if (J.T(on_99)) { _ = J.Set(c_100, N.innerHTML, ref S[199], ("<h3>Controls</h3>" + J.S(J.Get(__2("pause-controls"), N.innerHTML, ref S[198]))));
}
_ = J.M(J.Get(c_100, N.classList, ref S[200]), N.toggle, ref S[201], "hidden", !J.T(on_99));
_ = J.M(J.Get(__2("title-menu"), N.classList, ref S[202]), N.toggle, ref S[203], "hidden", on_99);
_ = J.M(J.Get(__2("title"), N.classList, ref S[204]), N.toggle, ref S[205], "quiet", on_99);
return default(Val);
}), J.F0((self37) => { _ = J.M(J.Get(__2("title"), N.classList, ref S[206]), N.add, ref S[207], "out");
return default(Val);
}), J.O(L7, false, 0d, J.A()), J.F4((self38, items_101, p38_1, _controls_103, p38_3) => { Val title_102 = J.Def(p38_1) ? p38_1 : (Val)("Paused");
Val meta_104 = J.Def(p38_3) ? p38_3 : (Val)("");
Val p_105 = J.Get(self38, N.pause, ref S[208]);
_ = J.Set(p_105, N.open, ref S[209], true);
_ = J.Set(p_105, N.sel, ref S[210], 0d);
_ = J.Set(p_105, N.items, ref S[211], items_101);
_ = J.Set(p_105, N.onBack, ref S[212], Val.Null);
_ = J.Set(__2("pause-title"), N.textContent, ref S[213], title_102);
_ = J.Set(__2("pause-meta"), N.innerHTML, ref S[214], meta_104);
_ = J.M(J.Get(__2("pause"), N.classList, ref S[215]), N.remove, ref S[216], "hidden");
_ = J.M(self38, N.drawPause, ref S[217]);
return default(Val);
}), J.F0((self39) => { _ = J.Set(J.Get(self39, N.pause, ref S[219]), N.open, ref S[220], false);
_ = J.M(J.Get(__2("pause"), N.classList, ref S[221]), N.add, ref S[222], "hidden");
return default(Val);
}), J.F0((self40) => { Val p_106 = default(Val);
Val a_110 = default(Val);
p_106 = J.Get(self40, N.pause, ref S[223]);
Val paged_107 = J.M(J.Get(p_106, N.items, ref S[224]), N.some, ref S[225], J.F1((_41, it_113) => J.Get(it_113, N.page, ref S[226])));
Val cur_108 = J.GetK(J.Get(p_106, N.items, ref S[227]), J.Get(p_106, N.sel, ref S[228]));
Val tall_109 = J.M(J.Get(p_106, N.items, ref S[229]), N.map, ref S[230], J.F1((_42, it_114) => (Val)(((J.Len(J.M(J.M(it_114, N.label, ref S[233]), N.replace, ref S[234], Lib.Regex("<[^>]*>|&nbsp;", "g"), "")) > 23d) ? 1.67d : 1d))));
a_110 = (Val)(0d);
double N_111 = J.Len(J.Get(p_106, N.items, ref S[235]));
if ((J.N(J.M(tall_109, N.reduce, ref S[237], J.F2((_44, x_115, y_116) => J.Add(x_115, y_116)), 0d)) > 10.1d)) { Val sum_117 = J.GetK(tall_109, J.Get(p_106, N.sel, ref S[238]));
Val e_118 = J.Get(p_106, N.sel, ref S[239]);
_ = (a_110 = J.Get(p_106, N.sel, ref S[240]));
{ for (; true; ) { { bool up_119 = ((J.N(a_110) > 0d) && (J.N(J.Add(sum_117, J.At(tall_109, (J.N(a_110) - 1d)))) <= 9.2d));
bool dn_120 = ((J.N(e_118) < (N_111 - 1d)) && (J.N(J.Add(sum_117, J.GetK(tall_109, J.Add(e_118, (Val)(1d))))) <= 9.2d));
if ((!up_119 && !dn_120)) { break;
}
if ((up_119 && (!dn_120 || ((J.N(J.Get(p_106, N.sel, ref S[243])) - J.N(a_110)) <= (J.N(e_118) - J.N(J.Get(p_106, N.sel, ref S[244]))))))) { _ = (sum_117 = J.Add(sum_117, J.At(tall_109, J.N(a_110 = J.N(a_110) - 1d))));
} else { _ = (sum_117 = J.Add(sum_117, J.At(tall_109, J.N(e_118 = J.N(e_118) + 1d))));
}
} } }
_ = (N_111 = ((J.N(e_118) - J.N(a_110)) + 1d));
}
_ = J.Set(__2("pause-items"), N.innerHTML, ref S[254], ((((J.N(a_110) > 0d) ? "<div class=\"pmore\">&hellip;</div>" : "") + J.S(J.M(J.M(J.M(J.M(J.Get(p_106, N.items, ref S[245]), N.slice, ref S[246], a_110, J.Add(a_110, (Val)(N_111))), N.map, ref S[247], J.F2((_45, it_121, j_122) => J.A(it_121, J.Add(a_110, j_122)))), N.map, ref S[248], J.F1((_46, p46_0) => { Val it_123 = J.At(p46_0, 0d);
Val i_124 = J.At(p46_0, 1d);
return (Val)(string.Concat(new string[] { "<div class=\"pitem ", (J.Eq(i_124, J.Get(p_106, N.sel, ref S[249])) ? "sel" : ""), "\">", J.S(J.M(it_123, N.label, ref S[250])), "</div>" })); })), N.join, ref S[251], ""))) + ((J.N(J.Add(a_110, (Val)(N_111))) < J.Len(J.Get(p_106, N.items, ref S[253]))) ? "<div class=\"pmore\">&hellip;</div>" : "")));
Val pg_112 = __2("pause-page");
_ = J.M(J.Get(pg_112, N.classList, ref S[255]), N.toggle, ref S[256], "hidden", !J.T(paged_107));
_ = J.M(J.Get(J.Get(__2("pause-items"), N.parentElement, ref S[257]), N.classList, ref S[258]), N.toggle, ref S[259], "two", paged_107);
if (J.T(paged_107)) { Val src_125 = (J.T(J.Get(cur_108, N.page, ref S[260])) ? cur_108 : J.M(J.Get(p_106, N.items, ref S[261]), N.find, ref S[262], J.F1((_47, it_127) => J.Get(it_127, N.page, ref S[263]))));
Val key_126 = J.M(src_125, N.label, ref S[264]);
if ((!J.Eq(J.Get(J.Get(pg_112, N.dataset, ref S[265]), N.k, ref S[266]), key_126) || J.T(J.Get(cur_108, N.live, ref S[267])))) { _ = J.Set(J.Get(pg_112, N.dataset, ref S[269]), N.k, ref S[270], key_126);
_ = J.Set(pg_112, N.innerHTML, ref S[272], J.M(src_125, N.page, ref S[271]));
_ = J.Set(pg_112, N.scrollTop, ref S[273], 0d);
}
}
return default(Val);
}), J.F1((self48, input_128) => { Val p_129 = J.Get(self48, N.pause, ref S[274]);
Val pg_130 = __2("pause-page");
if ((Math.Abs((J.T(out double t36, J.Gn(input_128, N.lookY, ref S[276])) ? t36 : 0d)) > 0.05d)) { _ = J.Set(pg_130, N.scrollTop, ref S[279], (J.Gn(pg_130, N.scrollTop, ref S[277]) + (J.Gn(input_128, N.lookY, ref S[278]) * 22d)));
}
if (J.T(J.Get(J.Get(input_128, N.pressed, ref S[280]), N.down, ref S[281]))) { _ = J.Set(p_129, N.sel, ref S[284], (J.N(J.Add(J.Get(p_129, N.sel, ref S[282]), (Val)(1d))) % J.Len(J.Get(p_129, N.items, ref S[283]))));
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self48, N.drawPause, ref S[285]);
}
if (J.T(J.Get(J.Get(input_128, N.pressed, ref S[286]), N.up, ref S[287]))) { _ = J.Set(p_129, N.sel, ref S[291], ((J.N(J.Add(J.Get(p_129, N.sel, ref S[288]), (Val)(J.Len(J.Get(p_129, N.items, ref S[289]))))) - 1d) % J.Len(J.Get(p_129, N.items, ref S[290]))));
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self48, N.drawPause, ref S[292]);
}
if (J.T(J.Get(J.Get(input_128, N.pressed, ref S[293]), N.confirm, ref S[294]))) { _ = M_audio.sfx_20((Val)("ui"), 1d);
if (J.Is1(out Val t37, J.GetK(J.Get(p_129, N.items, ref S[295]), J.Get(p_129, N.sel, ref S[296]))) && J.NN(out Val t38, J.Get(t37, N.act, ref S[297]))) { _ = J.CS(t38, t37); }
if (J.T(J.Get(p_129, N.open, ref S[298]))) { _ = J.M(self48, N.drawPause, ref S[299]);
}
}
return default(Val);
}), J.F1((self49, msg_131) => { Val e_132 = __2("err");
_ = J.Set(e_132, N.textContent, ref S[300], msg_131);
_ = J.M(J.Get(e_132, N.classList, ref S[301]), N.remove, ref S[302], "hidden");
return default(Val);
}));
return default(Val);
}
public static Val __2(string id_18) => J.M(Lib.g_document, N.getElementById, ref S[303], id_18);
public static string HEART_3(bool fill_19) => string.Concat("<svg viewBox=\"0 0 24 24\"><path d=\"M12 21s-7.5-4.9-9.6-9.4C.9 8.300 2.700 4.500 6.300 4.500c2.200 0 3.900 1.200 5.700 3.300 1.800-2.100 3.500-3.300 5.700-3.300 3.600 0 5.400 3.800 3.900 7.100C19.500 16.100 12 21 12 21z\" fill=\"", (fill_19 ? "#ff5a6e" : "rgba(20,24,40,.55)"), "\" stroke=\"#fff\" stroke-width=\"1.6\"/></svg>");
public static Val shut_15() { _ = J.Set(dlg_16, N.active, ref S[304], false);
_ = J.M(J.Get(__2("dialogue"), N.classList, ref S[305]), N.add, ref S[306], "hidden");
Val f_20 = J.Get(dlg_16, N.onDone, ref S[307]);
_ = J.Set(dlg_16, N.onDone, ref S[308], Val.Null);
if (J.T(f_20)) { _ = J.C(f_20);
}
return default(Val);
}
}
}
