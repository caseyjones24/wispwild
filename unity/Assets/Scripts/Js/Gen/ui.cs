// Written by unity/tools/translate from src/ui.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_ui {
static readonly Site[] S = new Site[323];
static readonly Lit L0 = new Lit(N.ember, N.gale, N.terra, N.tide);
static readonly Lit L1 = new Lit(N.name, N.color, N.css);
static readonly Lit L2 = new Lit(N.s3622_, N.s3623_, N.s3624_, N.s3625_, N.s3626_, N.s3627_);
static readonly Lit L3 = new Lit(N.name, N.css);
static readonly Lit L4 = new Lit(N.lines, N.i, N.shown, N.name, N.onDone, N.active, N.t, N.hold);
static readonly Lit L5 = new Lit(N.dialogueActive, N.skipping, N.calling, N.skipHint, N.endHint, N.endCall, N.skip, N.showHud, N.hearts, N.motes, N.refreshSlots, N.slots, N.sparks, N.dark, N.boss, N.objective, N.call, N.hint, N.prompt, N.banner, N.fadeTo, N.sail, N.letter, N.letterDone, N.sailProgress, N.flash, N.say, N.update, N.loadProgress, N.titleReady, N.titleMenu, N.titleControls, N.hideTitle, N.pause, N.openPause, N.closePause, N.drawPause, N.updatePause, N.error);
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
if ((!J.Eq(frac_52, Val.Null) && (J.N(objTimer_11) > 0d))) { _ = (objTimer_11 = (Val)(0d));
_ = J.M(J.Get(__2("objective"), N.classList, ref S[44]), N.remove, ref S[45], "show");
}
if (!J.Eq(frac_52, Val.Null)) { _ = J.Set(J.Get(__2("boss-fill"), N.style, ref S[47]), N.width, ref S[48], (J.S(Lib.Max(0d, (J.N(frac_52) * 100d))) + "%"));
if (!J.Eq(J.Get(self17, N.bossName, ref S[49]), name_53)) { _ = J.Set(self17, N.bossName, ref S[50], name_53);
_ = J.Set(__2("boss-name"), N.textContent, ref S[51], name_53);
}
}
return default(Val);
}), J.F2((self18, text_55, p18_1) => { Val secs_56 = J.Def(p18_1) ? p18_1 : (Val)(7d);
Val e_57 = __2("objective");
_ = J.Set(e_57, N.innerHTML, ref S[52], text_55);
_ = J.M(J.Get(e_57, N.classList, ref S[53]), N.add, ref S[54], "show");
_ = (objTimer_11 = secs_56);
return default(Val);
}), J.F3((self19, name_58, text_59, p19_2) => { Val secs_60 = J.Def(p19_2) ? p19_2 : (Val)(4d);
Val e_61 = __2("call");
Val b_62 = J.M(Lib.g_document, N.createElement, ref S[55], "b");
_ = J.Set(b_62, N.textContent, ref S[56], name_58);
_ = J.M(e_61, N.replaceChildren, ref S[57], b_62, text_59);
_ = J.M(J.Get(e_61, N.classList, ref S[58]), N.add, ref S[59], "show");
_ = (callTimer_14 = Lib.Max(J.N(secs_60), (1.6d + (J.Len(text_59) * 0.055d))));
return default(Val);
}), J.F2((self20, html_63, p20_1) => { Val secs_64 = J.Def(p20_1) ? p20_1 : (Val)(8d);
Val e_65 = __2("hint");
_ = J.Set(e_65, N.innerHTML, ref S[60], html_63);
_ = J.M(J.Get(e_65, N.classList, ref S[61]), N.remove, ref S[62], "hidden");
_ = (hintTimer_12 = secs_64);
return default(Val);
}), J.F1((self21, html_66) => { Val e_67 = __2("prompt");
if (!J.T(html_66)) { _ = J.M(J.Get(e_67, N.classList, ref S[63]), N.add, ref S[64], "hidden");
return default(Val);
}
if (!J.Eq(J.Get(e_67, N.innerHTML, ref S[65]), html_66)) { _ = J.Set(e_67, N.innerHTML, ref S[66], html_66);
}
_ = J.M(J.Get(e_67, N.classList, ref S[67]), N.remove, ref S[68], "hidden");
return default(Val);
}), J.F4((self22, small_68, big_69, p22_2, p22_3) => { Val sub_70 = J.Def(p22_2) ? p22_2 : (Val)("");
Val low_71 = J.Def(p22_3) ? p22_3 : (Val)(false);
_ = J.Set(__2("banner-small"), N.innerHTML, ref S[69], small_68);
_ = J.Set(__2("banner-big"), N.textContent, ref S[70], big_69);
_ = J.Set(__2("banner-sub"), N.innerHTML, ref S[71], sub_70);
Val b_72 = __2("banner");
_ = J.M(J.Get(b_72, N.classList, ref S[72]), N.add, ref S[73], "hidden");
_ = J.M(J.Get(b_72, N.classList, ref S[74]), N.toggle, ref S[75], "low", low_71);
_ = J.Void(J.Get(b_72, N.offsetWidth, ref S[76]));
_ = J.M(J.Get(b_72, N.classList, ref S[77]), N.remove, ref S[78], "hidden");
_ = (bannerTimer_13 = 4.6d);
return default(Val);
}), J.F3((self23, amount_73, p23_1, p23_2) => { Val secs_74 = J.Def(p23_1) ? p23_1 : (Val)(0.6d);
Val color_75 = J.Def(p23_2) ? p23_2 : (Val)("#0b0f1a");
Val f_76 = __2("fade");
_ = J.Set(J.Get(f_76, N.style, ref S[80]), N.background, ref S[81], color_75);
_ = J.Set(J.Get(f_76, N.style, ref S[83]), N.transition, ref S[84], string.Concat("opacity ", J.S(secs_74), "s"));
_ = J.Set(J.Get(f_76, N.style, ref S[86]), N.opacity, ref S[87], amount_73);
return default(Val);
}), J.F2((self24, name_77, p24_1) => { Val over_78 = J.Def(p24_1) ? p24_1 : (Val)("sailing to");
_ = J.M(J.Get(__2("sail"), N.classList, ref S[88]), N.toggle, ref S[89], "hidden", !J.T(name_77));
if (J.T(name_77)) { _ = J.Set(__2("sail-over"), N.textContent, ref S[90], over_78);
_ = J.Set(__2("sail-name"), N.textContent, ref S[91], name_77);
_ = J.Set(__2("sail-letter"), N.textContent, ref S[92], "");
_ = J.Set(__2("sail-go"), N.innerHTML, ref S[93], "");
_ = J.M(J.Get(__2("sail"), N.classList, ref S[94]), N.toggle, ref S[95], "has-letter", false);
_ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[97]), N.width, ref S[98], "0");
}
return default(Val);
}), J.F3((self25, name_79, over_80, text_81) => { _ = J.M(self25, N.sail, ref S[99], name_79, over_80);
_ = J.Set(__2("sail-letter"), N.textContent, ref S[100], text_81);
_ = J.M(J.Get(__2("sail"), N.classList, ref S[101]), N.toggle, ref S[102], "has-letter", true);
return default(Val);
}), J.F0((self26) => { _ = J.Set(__2("sail-go"), N.innerHTML, ref S[103], "<span class=\"btn a\">A</span> Go ashore");
_ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[105]), N.width, ref S[106], "0");
return default(Val);
}), J.F1((self27, f_82) => { _ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[108]), N.width, ref S[109], (J.S(Lib.Round((J.N(f_82) * 100d))) + "%"));
return default(Val);
}), J.F2((self28, p28_0, p28_1) => { Val amount_83 = J.Def(p28_0) ? p28_0 : (Val)(0.8d);
Val color_84 = J.Def(p28_1) ? p28_1 : (Val)("#fff");
Val f_85 = __2("fade");
_ = J.Set(J.Get(f_85, N.style, ref S[111]), N.transition, ref S[112], "none");
_ = J.Set(J.Get(f_85, N.style, ref S[114]), N.background, ref S[115], color_84);
_ = J.Set(J.Get(f_85, N.style, ref S[117]), N.opacity, ref S[118], amount_83);
_ = J.Void(J.Get(f_85, N.offsetWidth, ref S[119]));
_ = J.Set(J.Get(f_85, N.style, ref S[121]), N.transition, ref S[122], "opacity 1.6s");
_ = J.Set(J.Get(f_85, N.style, ref S[124]), N.opacity, ref S[125], 0d);
return default(Val);
}), J.F3((self29, name_86, lines_87, onDone_88) => { _ = J.Set(dlg_16, N.name, ref S[126], name_86);
_ = J.Set(dlg_16, N.lines, ref S[127], lines_87);
_ = J.Set(dlg_16, N.i, ref S[128], 0d);
_ = J.Set(dlg_16, N.shown, ref S[129], 0d);
_ = J.Set(dlg_16, N.onDone, ref S[130], onDone_88);
_ = J.Set(dlg_16, N.active, ref S[131], true);
_ = J.Set(dlg_16, N.t, ref S[132], 0d);
_ = J.M(J.Get(__2("dialogue"), N.classList, ref S[133]), N.remove, ref S[134], "hidden");
_ = J.Set(__2("dlg-name"), N.textContent, ref S[135], name_86);
_ = J.Set(__2("dlg-text"), N.textContent, ref S[136], "");
return default(Val);
}), J.F2((self30, dt_89, input_90) => { if (((J.N(objTimer_11) > 0d) && (J.N((objTimer_11 = (J.N(objTimer_11) - J.N(dt_89)))) <= 0d))) { _ = J.M(J.Get(__2("objective"), N.classList, ref S[137]), N.remove, ref S[138], "show");
}
if (((callTimer_14 > 0d) && ((callTimer_14 = (callTimer_14 - J.N(dt_89))) <= 0d))) { _ = J.M(J.Get(__2("call"), N.classList, ref S[139]), N.remove, ref S[140], "show");
}
if (((J.N(hintTimer_12) > 0d) && (J.N((hintTimer_12 = (J.N(hintTimer_12) - J.N(dt_89)))) <= 0d))) { _ = J.M(J.Get(__2("hint"), N.classList, ref S[141]), N.add, ref S[142], "hidden");
}
if (((bannerTimer_13 > 0d) && ((bannerTimer_13 = (bannerTimer_13 - J.N(dt_89))) <= 0d))) { _ = J.M(J.Get(__2("banner"), N.classList, ref S[143]), N.add, ref S[144], "hidden");
}
if (J.T(J.Get(dlg_16, N.active, ref S[145]))) { Val line_91 = J.GetK(J.Get(dlg_16, N.lines, ref S[146]), J.Get(dlg_16, N.i, ref S[147]));
_ = J.Set(dlg_16, N.t, ref S[149], J.Add(J.Get(dlg_16, N.t, ref S[148]), dt_89));
if (!J.T(J.Get(J.Get(input_90, N.held, ref S[150]), N.back, ref S[151]))) { _ = J.Set(dlg_16, N.hold, ref S[152], 0d);
} else if (((J.N(J.Get(dlg_16, N.hold, ref S[154])) >= 0d) && (J.N(J.Set(dlg_16, N.hold, ref S[158], J.Add(J.Get(dlg_16, N.hold, ref S[157]), dt_89))) > 0.45d))) { _ = J.M(ui_17, N.skip, ref S[159]);
return default(Val);
}

if ((J.N(J.Get(dlg_16, N.shown, ref S[161])) < J.Len(line_91))) { double before_92 = Math.Floor(J.N(J.Get(dlg_16, N.shown, ref S[162])));
_ = J.Set(dlg_16, N.shown, ref S[164], Lib.Min(J.Len(line_91), J.N(J.Add(J.Get(dlg_16, N.shown, ref S[163]), (Val)((J.N(dt_89) * 55d))))));
if (((Math.Floor(J.N(J.Get(dlg_16, N.shown, ref S[165]))) != before_92) && ((before_92 % 3d) == 0d))) { _ = M_audio.sfx_20((Val)("talk"), default(Val));
}
_ = J.Set(__2("dlg-text"), N.textContent, ref S[168], J.M(line_91, N.slice, ref S[166], 0d, Math.Floor(J.N(J.Get(dlg_16, N.shown, ref S[167])))));
}
if (((J.N(J.Get(dlg_16, N.t, ref S[170])) > 0.15d) && (J.T(J.Get(J.Get(input_90, N.pressed, ref S[171]), N.confirm, ref S[172])) || J.T(J.Get(J.Get(input_90, N.pressed, ref S[173]), N.interact, ref S[174]))))) { if ((J.N(J.Get(dlg_16, N.shown, ref S[176])) < J.Len(line_91))) { _ = J.Set(dlg_16, N.shown, ref S[177], J.Len(line_91));
_ = J.Set(__2("dlg-text"), N.textContent, ref S[178], line_91);
} else if ((J.N(J.Set(dlg_16, N.i, ref S[183], J.N(J.Get(dlg_16, N.i, ref S[182])) + 1d)) >= J.Len(J.Get(dlg_16, N.lines, ref S[184])))) { _ = shut_15();
} else { _ = J.Set(dlg_16, N.shown, ref S[185], 0d);
_ = J.Set(dlg_16, N.t, ref S[186], 0d);
}

}
}
return default(Val);
}), J.F2((self31, f_93, note_94) => { _ = J.Set(J.Get(__2("load-fill"), N.style, ref S[188]), N.width, ref S[189], (J.S(Lib.Round((J.N(f_93) * 100d))) + "%"));
if (J.T(note_94)) { _ = J.Set(__2("load-note"), N.textContent, ref S[190], note_94);
}
return default(Val);
}), J.F0((self32) => { _ = J.M(J.Get(__2("load-bar"), N.classList, ref S[191]), N.add, ref S[192], "hidden");
_ = J.M(J.Get(__2("load-note"), N.classList, ref S[193]), N.add, ref S[194], "hidden");
_ = J.M(J.Get(__2("title-menu"), N.classList, ref S[195]), N.remove, ref S[196], "hidden");
return default(Val);
}), J.F3((self33, items_95, sel_96, onPick_97) => { Val m_98 = __2("title-menu");
_ = J.Set(m_98, N.innerHTML, ref S[203], J.M(J.M(items_95, N.map, ref S[197], J.F2((_34, it_99, i_100) => (Val)(string.Concat(new string[] { "<div class=\"tm-item", (J.Eq(i_100, sel_96) ? " sel" : ""), (J.T(J.Get(it_99, N.dim, ref S[198])) ? " dim" : ""), "\" data-i=\"", J.S(i_100), "\">", J.S(J.Get(it_99, N.label, ref S[199])), (J.T(J.Get(it_99, N.sub, ref S[200])) ? string.Concat("<span class=\"tm-sub\">", J.S(J.Get(it_99, N.sub, ref S[201])), "</span>") : ""), "</div>" })))), N.join, ref S[202], ""));
_ = J.M(J.M(m_98, N.querySelectorAll, ref S[204], ".tm-item"), N.forEach, ref S[205], J.F1((_35, e_101) => { _ = J.Set(e_101, N.onmouseenter, ref S[208], J.F0((_36) => J.C(onPick_97, J.N(J.Get(J.Get(e_101, N.dataset, ref S[206]), N.i, ref S[207])), false)));
_ = J.Set(e_101, N.onclick, ref S[211], J.F0((_37) => J.C(onPick_97, J.N(J.Get(J.Get(e_101, N.dataset, ref S[209]), N.i, ref S[210])), true)));
return default(Val);
}));
return default(Val);
}), J.F1((self38, on_102) => { Val c_103 = __2("title-controls");
if (J.T(on_102)) { _ = J.Set(c_103, N.innerHTML, ref S[213], ("<h3>Controls</h3>" + J.S(J.Get(__2("pause-controls"), N.innerHTML, ref S[212]))));
}
_ = J.M(J.Get(c_103, N.classList, ref S[214]), N.toggle, ref S[215], "hidden", !J.T(on_102));
_ = J.M(J.Get(__2("title-menu"), N.classList, ref S[216]), N.toggle, ref S[217], "hidden", on_102);
_ = J.M(J.Get(__2("title"), N.classList, ref S[218]), N.toggle, ref S[219], "quiet", on_102);
return default(Val);
}), J.F0((self39) => { _ = J.M(J.Get(__2("title"), N.classList, ref S[220]), N.add, ref S[221], "out");
return default(Val);
}), J.O(L7, false, 0d, J.A()), J.F4((self40, items_104, p40_1, _controls_106, p40_3) => { Val title_105 = J.Def(p40_1) ? p40_1 : (Val)("Paused");
Val meta_107 = J.Def(p40_3) ? p40_3 : (Val)("");
Val p_108 = J.Get(self40, N.pause, ref S[222]);
_ = J.Set(p_108, N.open, ref S[223], true);
_ = J.Set(p_108, N.sel, ref S[224], 0d);
_ = J.Set(p_108, N.items, ref S[225], items_104);
_ = J.Set(p_108, N.onBack, ref S[226], Val.Null);
_ = J.Set(__2("pause-title"), N.textContent, ref S[227], title_105);
_ = J.Set(__2("pause-meta"), N.innerHTML, ref S[228], meta_107);
_ = J.M(J.Get(__2("pause"), N.classList, ref S[229]), N.remove, ref S[230], "hidden");
_ = J.M(self40, N.drawPause, ref S[231]);
return default(Val);
}), J.F0((self41) => { _ = J.Set(J.Get(self41, N.pause, ref S[233]), N.open, ref S[234], false);
_ = J.M(J.Get(__2("pause"), N.classList, ref S[235]), N.add, ref S[236], "hidden");
return default(Val);
}), J.F0((self42) => { Val p_109 = default(Val);
Val a_113 = default(Val);
p_109 = J.Get(self42, N.pause, ref S[237]);
Val paged_110 = J.M(J.Get(p_109, N.items, ref S[238]), N.some, ref S[239], J.F1((_43, it_116) => J.Get(it_116, N.page, ref S[240])));
Val cur_111 = J.GetK(J.Get(p_109, N.items, ref S[241]), J.Get(p_109, N.sel, ref S[242]));
Val tall_112 = J.M(J.Get(p_109, N.items, ref S[243]), N.map, ref S[244], J.F1((_44, it_117) => (Val)(((J.Len(J.M(J.M(it_117, N.label, ref S[247]), N.replace, ref S[248], Lib.Regex("<[^>]*>|&nbsp;", "g"), "")) > 23d) ? 1.67d : 1d))));
a_113 = (Val)(0d);
double N_114 = J.Len(J.Get(p_109, N.items, ref S[249]));
if ((J.N(J.M(tall_112, N.reduce, ref S[251], J.F2((_46, x_118, y_119) => J.Add(x_118, y_119)), 0d)) > 10.1d)) { Val sum_120 = J.GetK(tall_112, J.Get(p_109, N.sel, ref S[252]));
Val e_121 = J.Get(p_109, N.sel, ref S[253]);
_ = (a_113 = J.Get(p_109, N.sel, ref S[254]));
{ for (; true; ) { { bool up_122 = ((J.N(a_113) > 0d) && (J.N(J.Add(sum_120, J.At(tall_112, (J.N(a_113) - 1d)))) <= 9.2d));
bool dn_123 = ((J.N(e_121) < (N_114 - 1d)) && (J.N(J.Add(sum_120, J.GetK(tall_112, J.Add(e_121, (Val)(1d))))) <= 9.2d));
if ((!up_122 && !dn_123)) { break;
}
if ((up_122 && (!dn_123 || ((J.N(J.Get(p_109, N.sel, ref S[257])) - J.N(a_113)) <= (J.N(e_121) - J.N(J.Get(p_109, N.sel, ref S[258]))))))) { _ = (sum_120 = J.Add(sum_120, J.At(tall_112, J.N(a_113 = J.N(a_113) - 1d))));
} else { _ = (sum_120 = J.Add(sum_120, J.At(tall_112, J.N(e_121 = J.N(e_121) + 1d))));
}
} } }
_ = (N_114 = ((J.N(e_121) - J.N(a_113)) + 1d));
}
_ = J.Set(__2("pause-items"), N.innerHTML, ref S[268], ((((J.N(a_113) > 0d) ? "<div class=\"pmore\">&hellip;</div>" : "") + J.S(J.M(J.M(J.M(J.M(J.Get(p_109, N.items, ref S[259]), N.slice, ref S[260], a_113, J.Add(a_113, (Val)(N_114))), N.map, ref S[261], J.F2((_47, it_124, j_125) => J.A(it_124, J.Add(a_113, j_125)))), N.map, ref S[262], J.F1((_48, p48_0) => { Val it_126 = J.At(p48_0, 0d);
Val i_127 = J.At(p48_0, 1d);
return (Val)(string.Concat(new string[] { "<div class=\"pitem ", (J.Eq(i_127, J.Get(p_109, N.sel, ref S[263])) ? "sel" : ""), "\">", J.S(J.M(it_126, N.label, ref S[264])), "</div>" })); })), N.join, ref S[265], ""))) + ((J.N(J.Add(a_113, (Val)(N_114))) < J.Len(J.Get(p_109, N.items, ref S[267]))) ? "<div class=\"pmore\">&hellip;</div>" : "")));
Val pg_115 = __2("pause-page");
_ = J.M(J.Get(pg_115, N.classList, ref S[269]), N.toggle, ref S[270], "hidden", !J.T(paged_110));
_ = J.M(J.Get(J.Get(__2("pause-items"), N.parentElement, ref S[271]), N.classList, ref S[272]), N.toggle, ref S[273], "two", paged_110);
if (J.T(paged_110)) { Val src_128 = (J.T(J.Get(cur_111, N.page, ref S[274])) ? cur_111 : J.M(J.Get(p_109, N.items, ref S[275]), N.find, ref S[276], J.F1((_49, it_130) => J.Get(it_130, N.page, ref S[277]))));
Val key_129 = J.M(src_128, N.label, ref S[278]);
if ((!J.Eq(J.Get(J.Get(pg_115, N.dataset, ref S[279]), N.k, ref S[280]), key_129) || J.T(J.Get(cur_111, N.live, ref S[281])))) { _ = J.Set(J.Get(pg_115, N.dataset, ref S[283]), N.k, ref S[284], key_129);
_ = J.Set(pg_115, N.innerHTML, ref S[286], J.M(src_128, N.page, ref S[285]));
_ = J.Set(pg_115, N.scrollTop, ref S[287], 0d);
}
}
return default(Val);
}), J.F1((self50, input_131) => { Val p_132 = J.Get(self50, N.pause, ref S[288]);
Val pg_133 = __2("pause-page");
if ((Math.Abs((J.T(out double t41, J.Gn(input_131, N.lookY, ref S[290])) ? t41 : 0d)) > 0.05d)) { _ = J.Set(pg_133, N.scrollTop, ref S[293], (J.Gn(pg_133, N.scrollTop, ref S[291]) + (J.Gn(input_131, N.lookY, ref S[292]) * 22d)));
}
if (J.T(J.Get(J.Get(input_131, N.pressed, ref S[294]), N.down, ref S[295]))) { _ = J.Set(p_132, N.sel, ref S[298], (J.N(J.Add(J.Get(p_132, N.sel, ref S[296]), (Val)(1d))) % J.Len(J.Get(p_132, N.items, ref S[297]))));
_ = M_audio.sfx_20((Val)("ui"), default(Val));
_ = J.M(self50, N.drawPause, ref S[299]);
}
if (J.T(J.Get(J.Get(input_131, N.pressed, ref S[300]), N.up, ref S[301]))) { _ = J.Set(p_132, N.sel, ref S[305], ((J.N(J.Add(J.Get(p_132, N.sel, ref S[302]), (Val)(J.Len(J.Get(p_132, N.items, ref S[303]))))) - 1d) % J.Len(J.Get(p_132, N.items, ref S[304]))));
_ = M_audio.sfx_20((Val)("ui"), default(Val));
_ = J.M(self50, N.drawPause, ref S[306]);
}
if (J.T(J.Get(J.Get(input_131, N.pressed, ref S[307]), N.confirm, ref S[308]))) { _ = M_audio.sfx_20((Val)("ui"), default(Val));
if (J.Is1(out Val t42, J.GetK(J.Get(p_132, N.items, ref S[309]), J.Get(p_132, N.sel, ref S[310]))) && J.NN(out Val t43, J.Get(t42, N.act, ref S[311]))) { _ = J.CS(t43, t42); }
if (J.T(J.Get(p_132, N.open, ref S[312]))) { _ = J.M(self50, N.drawPause, ref S[313]);
}
}
return default(Val);
}), J.F1((self51, msg_134) => { Val e_135 = __2("err");
_ = J.Set(e_135, N.textContent, ref S[314], msg_134);
_ = J.M(J.Get(e_135, N.classList, ref S[315]), N.remove, ref S[316], "hidden");
return default(Val);
}));
return default(Val);
}
public static Val __2(string id_18) => J.M(Lib.g_document, N.getElementById, ref S[317], id_18);
public static string HEART_3(bool fill_19) => string.Concat("<svg viewBox=\"0 0 24 24\"><path d=\"M12 21s-7.5-4.9-9.6-9.4C.9 8.300 2.700 4.500 6.300 4.500c2.200 0 3.900 1.200 5.700 3.300 1.800-2.100 3.500-3.300 5.700-3.300 3.600 0 5.400 3.800 3.900 7.100C19.500 16.100 12 21 12 21z\" fill=\"", (fill_19 ? "#ff5a6e" : "rgba(20,24,40,.55)"), "\" stroke=\"#fff\" stroke-width=\"1.6\"/></svg>");
public static Val shut_15() { _ = J.Set(dlg_16, N.active, ref S[318], false);
_ = J.M(J.Get(__2("dialogue"), N.classList, ref S[319]), N.add, ref S[320], "hidden");
Val f_20 = J.Get(dlg_16, N.onDone, ref S[321]);
_ = J.Set(dlg_16, N.onDone, ref S[322], Val.Null);
if (J.T(f_20)) { _ = J.C(f_20);
}
return default(Val);
}
}
}
