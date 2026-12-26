// Written by unity/tools/translate from src/ui.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_ui {
static readonly Site[] S = new Site[256];
static readonly Lit L0 = new Lit(N.ember, N.gale, N.terra, N.tide);
static readonly Lit L1 = new Lit(N.name, N.color, N.css);
static readonly Lit L2 = new Lit(N.s2752_, N.s2753_, N.s2754_, N.s2755_, N.s2756_, N.s2757_);
static readonly Lit L3 = new Lit(N.name, N.css);
static readonly Lit L4 = new Lit(N.lines, N.i, N.shown, N.name, N.onDone, N.active, N.t);
static readonly Lit L5 = new Lit(N.dialogueActive, N.showHud, N.hearts, N.motes, N.refreshSlots, N.slots, N.sparks, N.dark, N.boss, N.objective, N.hint, N.prompt, N.banner, N.fadeTo, N.sail, N.sailProgress, N.flash, N.say, N.update, N.loadProgress, N.titleReady, N.titleMenu, N.titleControls, N.hideTitle, N.pause, N.openPause, N.closePause, N.drawPause, N.updatePause, N.error);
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
public static Val dlg_14;
public static Val ui_15;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; VIEW_BTN_4 = default(string); DPAD_UP_5 = default(string); DPAD_DOWN_6 = default(string); WISP_INFO_7 = default(Val); COMBO_INFO_8 = default(Val); lastHearts_9 = default(string); lastSlots_10 = default(Val); objTimer_11 = default(Val); hintTimer_12 = default(Val); bannerTimer_13 = default(double); dlg_14 = default(Val); ui_15 = default(Val); }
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
dlg_14 = J.O(L4, J.A(), 0d, 0d, "", Val.Null, false, 0d);
ui_15 = J.O(L5, J.F0((_1) => J.Get(dlg_14, N.active, ref S[0])), J.F1((self2, v_18) => { _ = J.M(J.Get(__2("hud"), N.classList, ref S[1]), N.toggle, ref S[2], "hidden", !J.T(v_18));
return default(Val);
}), J.F2((self3, hp_19, max_20) => { Val dropped_22 = default(Val);
string key_21 = ((J.S(hp_19) + "/") + J.S(max_20));
if ((key_21 == lastHearts_9)) { return default(Val);
}
dropped_22 = (J.T(out Val t1, (Val)(lastHearts_9)) ? (Val)((J.N(hp_19) < J.N(J.At(J.M((Val)(lastHearts_9), N.split, ref S[4], "/"), 0d)))) : t1);
_ = (lastHearts_9 = key_21);
_ = J.Set(__2("hearts"), N.innerHTML, ref S[6], J.M(Lib.Array_from(J.O(L6, max_20), J.F2((_4, __23, i_24) => (Val)(string.Concat(new string[] { "<div class=\"heart ", ((J.T(dropped_22) && J.Eq(i_24, hp_19)) ? "pop" : ""), "\">", HEART_3(J.Lt(i_24, hp_19)), "</div>" })))), N.join, ref S[5], ""));
return default(Val);
}), J.F1((self5, n_25) => { Val e_26 = __2("mote-count");
if (!J.Eq(J.Get(e_26, N.textContent, ref S[7]), (Val)(Lib.String(n_25)))) { _ = J.Set(e_26, N.textContent, ref S[8], n_25);
Val m_27 = __2("motes");
_ = J.M(J.Get(m_27, N.classList, ref S[9]), N.remove, ref S[10], "pop");
_ = J.Void(J.Get(m_27, N.offsetWidth, ref S[11]));
_ = J.M(J.Get(m_27, N.classList, ref S[12]), N.add, ref S[13], "pop");
}
return default(Val);
}), J.F0((self6) => { _ = (lastSlots_10 = (Val)(""));
return default(Val);
}), J.F6((self7, s1_28, s2_29, combo_30, cd1_31, cd2_32, cdc_33) => { Val key_34 = J.M(J.A(s1_28, s2_29, combo_30), N.join, ref S[14]);
if (!J.Eq(key_34, lastSlots_10)) { _ = (lastSlots_10 = key_34);
string mk_36(Val w_37, string btn_38, string cls_39) => (J.T(w_37) ? string.Concat(new string[] { "<div class=\"slot\" id=\"slot-", btn_38, "\"><span class=\"btn ", cls_39, "\">", btn_38, "</span><div class=\"orb\" style=\"background:", J.S(J.Get(J.GetK(WISP_INFO_7, w_37), N.css, ref S[15])), "\"></div><div class=\"cd\"></div><div class=\"nm\">", J.S(J.Get(J.GetK(WISP_INFO_7, w_37), N.name, ref S[16])), "</div></div>" }) : "");
_ = J.Set(__2("slots"), N.innerHTML, ref S[19], (((J.T(combo_30) ? string.Concat(new string[] { "<div class=\"slot combo\" id=\"slot-RT\"><span class=\"btn\">RT</span><div class=\"orb\" style=\"background:", J.S(J.Get(J.GetK(COMBO_INFO_8, combo_30), N.css, ref S[17])), "\"></div><div class=\"cd\"></div><div class=\"nm\">", J.S(J.Get(J.GetK(COMBO_INFO_8, combo_30), N.name, ref S[18])), "</div></div>" }) : "") + mk_36(s1_28, "X", "x")) + mk_36(s2_29, "Y", "y")));
}
Val set_35(string id_40, Val v_41) { Val e_42 = J.M(Lib.g_document, N.querySelector, ref S[20], string.Concat("#slot-", id_40, " .cd"));
if (J.T(e_42)) { _ = J.Set(J.Get(e_42, N.style, ref S[22]), N.transform, ref S[23], string.Concat("scaleY(", J.S(Lib.Max(0d, Lib.Min(1d, J.N(v_41)))), ")"));
}
return default(Val);
}
_ = set_35("X", cd1_31);
_ = set_35("Y", cd2_32);
_ = set_35("RT", cdc_33);
return default(Val);
}), J.F2((self10, n_43, total_44) => { Val e_45 = __2("sparks");
_ = J.M(J.Get(e_45, N.classList, ref S[24]), N.toggle, ref S[25], "hidden", J.Eq(n_43, (Val)(0d)));
_ = J.Set(__2("spark-count"), N.textContent, ref S[26], string.Concat(J.S(n_43), " / ", J.S(total_44)));
return default(Val);
}), J.F1((self11, v_46) => { _ = J.Set(J.Get(__2("dark"), N.style, ref S[28]), N.opacity, ref S[29], (Lib.Max(0d, Lib.Min(1d, J.N(v_46))) * 0.85d));
return default(Val);
}), J.F2((self12, frac_47, p12_1) => { Val name_48 = J.Def(p12_1) ? p12_1 : (Val)("The Hush");
Val e_49 = __2("boss");
_ = J.M(J.Get(e_49, N.classList, ref S[30]), N.toggle, ref S[31], "hidden", J.Eq(frac_47, Val.Null));
if (!J.Eq(frac_47, Val.Null)) { _ = J.Set(J.Get(__2("boss-fill"), N.style, ref S[33]), N.width, ref S[34], (J.S(Lib.Max(0d, (J.N(frac_47) * 100d))) + "%"));
if (!J.Eq(J.Get(self12, N.bossName, ref S[35]), name_48)) { _ = J.Set(self12, N.bossName, ref S[36], name_48);
_ = J.Set(__2("boss-name"), N.textContent, ref S[37], name_48);
}
}
return default(Val);
}), J.F2((self13, text_50, p13_1) => { Val secs_51 = J.Def(p13_1) ? p13_1 : (Val)(7d);
Val e_52 = __2("objective");
_ = J.Set(e_52, N.innerHTML, ref S[38], text_50);
_ = J.M(J.Get(e_52, N.classList, ref S[39]), N.add, ref S[40], "show");
_ = (objTimer_11 = secs_51);
return default(Val);
}), J.F2((self14, html_53, p14_1) => { Val secs_54 = J.Def(p14_1) ? p14_1 : (Val)(8d);
Val e_55 = __2("hint");
_ = J.Set(e_55, N.innerHTML, ref S[41], html_53);
_ = J.M(J.Get(e_55, N.classList, ref S[42]), N.remove, ref S[43], "hidden");
_ = (hintTimer_12 = secs_54);
return default(Val);
}), J.F1((self15, html_56) => { Val e_57 = __2("prompt");
if (!J.T(html_56)) { _ = J.M(J.Get(e_57, N.classList, ref S[44]), N.add, ref S[45], "hidden");
return default(Val);
}
if (!J.Eq(J.Get(e_57, N.innerHTML, ref S[46]), html_56)) { _ = J.Set(e_57, N.innerHTML, ref S[47], html_56);
}
_ = J.M(J.Get(e_57, N.classList, ref S[48]), N.remove, ref S[49], "hidden");
return default(Val);
}), J.F3((self16, small_58, big_59, p16_2) => { Val sub_60 = J.Def(p16_2) ? p16_2 : (Val)("");
_ = J.Set(__2("banner-small"), N.innerHTML, ref S[50], small_58);
_ = J.Set(__2("banner-big"), N.textContent, ref S[51], big_59);
_ = J.Set(__2("banner-sub"), N.innerHTML, ref S[52], sub_60);
Val b_61 = __2("banner");
_ = J.M(J.Get(b_61, N.classList, ref S[53]), N.add, ref S[54], "hidden");
_ = J.Void(J.Get(b_61, N.offsetWidth, ref S[55]));
_ = J.M(J.Get(b_61, N.classList, ref S[56]), N.remove, ref S[57], "hidden");
_ = (bannerTimer_13 = 4.6d);
return default(Val);
}), J.F3((self17, amount_62, p17_1, p17_2) => { Val secs_63 = J.Def(p17_1) ? p17_1 : (Val)(0.6d);
Val color_64 = J.Def(p17_2) ? p17_2 : (Val)("#0b0f1a");
Val f_65 = __2("fade");
_ = J.Set(J.Get(f_65, N.style, ref S[59]), N.background, ref S[60], color_64);
_ = J.Set(J.Get(f_65, N.style, ref S[62]), N.transition, ref S[63], string.Concat("opacity ", J.S(secs_63), "s"));
_ = J.Set(J.Get(f_65, N.style, ref S[65]), N.opacity, ref S[66], amount_62);
return default(Val);
}), J.F2((self18, name_66, p18_1) => { Val over_67 = J.Def(p18_1) ? p18_1 : (Val)("sailing to");
_ = J.M(J.Get(__2("sail"), N.classList, ref S[67]), N.toggle, ref S[68], "hidden", !J.T(name_66));
if (J.T(name_66)) { _ = J.Set(__2("sail-over"), N.textContent, ref S[69], over_67);
_ = J.Set(__2("sail-name"), N.textContent, ref S[70], name_66);
_ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[72]), N.width, ref S[73], "0");
}
return default(Val);
}), J.F1((self19, f_68) => { _ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[75]), N.width, ref S[76], (J.S(Lib.Round((J.N(f_68) * 100d))) + "%"));
return default(Val);
}), J.F2((self20, p20_0, p20_1) => { Val amount_69 = J.Def(p20_0) ? p20_0 : (Val)(0.8d);
Val color_70 = J.Def(p20_1) ? p20_1 : (Val)("#fff");
Val f_71 = __2("fade");
_ = J.Set(J.Get(f_71, N.style, ref S[78]), N.transition, ref S[79], "none");
_ = J.Set(J.Get(f_71, N.style, ref S[81]), N.background, ref S[82], color_70);
_ = J.Set(J.Get(f_71, N.style, ref S[84]), N.opacity, ref S[85], amount_69);
_ = J.Void(J.Get(f_71, N.offsetWidth, ref S[86]));
_ = J.Set(J.Get(f_71, N.style, ref S[88]), N.transition, ref S[89], "opacity 1.6s");
_ = J.Set(J.Get(f_71, N.style, ref S[91]), N.opacity, ref S[92], 0d);
return default(Val);
}), J.F3((self21, name_72, lines_73, onDone_74) => { _ = J.Set(dlg_14, N.name, ref S[93], name_72);
_ = J.Set(dlg_14, N.lines, ref S[94], lines_73);
_ = J.Set(dlg_14, N.i, ref S[95], 0d);
_ = J.Set(dlg_14, N.shown, ref S[96], 0d);
_ = J.Set(dlg_14, N.onDone, ref S[97], onDone_74);
_ = J.Set(dlg_14, N.active, ref S[98], true);
_ = J.Set(dlg_14, N.t, ref S[99], 0d);
_ = J.M(J.Get(__2("dialogue"), N.classList, ref S[100]), N.remove, ref S[101], "hidden");
_ = J.Set(__2("dlg-name"), N.textContent, ref S[102], name_72);
_ = J.Set(__2("dlg-text"), N.textContent, ref S[103], "");
return default(Val);
}), J.F2((self22, dt_75, input_76) => { if (((J.N(objTimer_11) > 0d) && (J.N((objTimer_11 = (J.N(objTimer_11) - J.N(dt_75)))) <= 0d))) { _ = J.M(J.Get(__2("objective"), N.classList, ref S[104]), N.remove, ref S[105], "show");
}
if (((J.N(hintTimer_12) > 0d) && (J.N((hintTimer_12 = (J.N(hintTimer_12) - J.N(dt_75)))) <= 0d))) { _ = J.M(J.Get(__2("hint"), N.classList, ref S[106]), N.add, ref S[107], "hidden");
}
if (((bannerTimer_13 > 0d) && ((bannerTimer_13 = (bannerTimer_13 - J.N(dt_75))) <= 0d))) { _ = J.M(J.Get(__2("banner"), N.classList, ref S[108]), N.add, ref S[109], "hidden");
}
if (J.T(J.Get(dlg_14, N.active, ref S[110]))) { Val line_77 = J.GetK(J.Get(dlg_14, N.lines, ref S[111]), J.Get(dlg_14, N.i, ref S[112]));
_ = J.Set(dlg_14, N.t, ref S[114], J.Add(J.Get(dlg_14, N.t, ref S[113]), dt_75));
if ((J.N(J.Get(dlg_14, N.shown, ref S[116])) < J.Len(line_77))) { double before_78 = Math.Floor(J.N(J.Get(dlg_14, N.shown, ref S[117])));
_ = J.Set(dlg_14, N.shown, ref S[119], Lib.Min(J.Len(line_77), J.N(J.Add(J.Get(dlg_14, N.shown, ref S[118]), (Val)((J.N(dt_75) * 55d))))));
if (((Math.Floor(J.N(J.Get(dlg_14, N.shown, ref S[120]))) != before_78) && ((before_78 % 3d) == 0d))) { _ = M_audio.sfx_20((Val)("talk"), 1d);
}
_ = J.Set(__2("dlg-text"), N.textContent, ref S[123], J.M(line_77, N.slice, ref S[121], 0d, Math.Floor(J.N(J.Get(dlg_14, N.shown, ref S[122])))));
}
if (((J.N(J.Get(dlg_14, N.t, ref S[125])) > 0.15d) && (J.T(J.Get(J.Get(input_76, N.pressed, ref S[126]), N.confirm, ref S[127])) || J.T(J.Get(J.Get(input_76, N.pressed, ref S[128]), N.interact, ref S[129]))))) { if ((J.N(J.Get(dlg_14, N.shown, ref S[131])) < J.Len(line_77))) { _ = J.Set(dlg_14, N.shown, ref S[132], J.Len(line_77));
_ = J.Set(__2("dlg-text"), N.textContent, ref S[133], line_77);
} else if ((J.N(J.Set(dlg_14, N.i, ref S[138], J.N(J.Get(dlg_14, N.i, ref S[137])) + 1d)) >= J.Len(J.Get(dlg_14, N.lines, ref S[139])))) { _ = J.Set(dlg_14, N.active, ref S[140], false);
_ = J.M(J.Get(__2("dialogue"), N.classList, ref S[141]), N.add, ref S[142], "hidden");
Val f_79 = J.Get(dlg_14, N.onDone, ref S[143]);
_ = J.Set(dlg_14, N.onDone, ref S[144], Val.Null);
if (J.T(f_79)) { _ = J.C(f_79);
}
} else { _ = J.Set(dlg_14, N.shown, ref S[145], 0d);
_ = J.Set(dlg_14, N.t, ref S[146], 0d);
}

}
}
return default(Val);
}), J.F2((self23, f_80, note_81) => { _ = J.Set(J.Get(__2("load-fill"), N.style, ref S[148]), N.width, ref S[149], (J.S(Lib.Round((J.N(f_80) * 100d))) + "%"));
if (J.T(note_81)) { _ = J.Set(__2("load-note"), N.textContent, ref S[150], note_81);
}
return default(Val);
}), J.F0((self24) => { _ = J.M(J.Get(__2("load-bar"), N.classList, ref S[151]), N.add, ref S[152], "hidden");
_ = J.M(J.Get(__2("load-note"), N.classList, ref S[153]), N.add, ref S[154], "hidden");
_ = J.M(J.Get(__2("title-menu"), N.classList, ref S[155]), N.remove, ref S[156], "hidden");
return default(Val);
}), J.F3((self25, items_82, sel_83, onPick_84) => { Val m_85 = __2("title-menu");
_ = J.Set(m_85, N.innerHTML, ref S[163], J.M(J.M(items_82, N.map, ref S[157], J.F2((_26, it_86, i_87) => (Val)(string.Concat(new string[] { "<div class=\"tm-item", (J.Eq(i_87, sel_83) ? " sel" : ""), (J.T(J.Get(it_86, N.dim, ref S[158])) ? " dim" : ""), "\" data-i=\"", J.S(i_87), "\">", J.S(J.Get(it_86, N.label, ref S[159])), (J.T(J.Get(it_86, N.sub, ref S[160])) ? string.Concat("<span class=\"tm-sub\">", J.S(J.Get(it_86, N.sub, ref S[161])), "</span>") : ""), "</div>" })))), N.join, ref S[162], ""));
_ = J.M(J.M(m_85, N.querySelectorAll, ref S[164], ".tm-item"), N.forEach, ref S[165], J.F1((_27, e_88) => { _ = J.Set(e_88, N.onmouseenter, ref S[168], J.F0((_28) => J.C(onPick_84, J.N(J.Get(J.Get(e_88, N.dataset, ref S[166]), N.i, ref S[167])), false)));
_ = J.Set(e_88, N.onclick, ref S[171], J.F0((_29) => J.C(onPick_84, J.N(J.Get(J.Get(e_88, N.dataset, ref S[169]), N.i, ref S[170])), true)));
return default(Val);
}));
return default(Val);
}), J.F1((self30, on_89) => { Val c_90 = __2("title-controls");
if (J.T(on_89)) { _ = J.Set(c_90, N.innerHTML, ref S[173], ("<h3>Controls</h3>" + J.S(J.Get(__2("pause-controls"), N.innerHTML, ref S[172]))));
}
_ = J.M(J.Get(c_90, N.classList, ref S[174]), N.toggle, ref S[175], "hidden", !J.T(on_89));
_ = J.M(J.Get(__2("title-menu"), N.classList, ref S[176]), N.toggle, ref S[177], "hidden", on_89);
return default(Val);
}), J.F0((self31) => { _ = J.M(J.Get(__2("title"), N.classList, ref S[178]), N.add, ref S[179], "out");
return default(Val);
}), J.O(L7, false, 0d, J.A()), J.F4((self32, items_91, p32_1, _controls_93, p32_3) => { Val title_92 = J.Def(p32_1) ? p32_1 : (Val)("Paused");
Val meta_94 = J.Def(p32_3) ? p32_3 : (Val)("");
Val p_95 = J.Get(self32, N.pause, ref S[180]);
_ = J.Set(p_95, N.open, ref S[181], true);
_ = J.Set(p_95, N.sel, ref S[182], 0d);
_ = J.Set(p_95, N.items, ref S[183], items_91);
_ = J.Set(p_95, N.onBack, ref S[184], Val.Null);
_ = J.Set(__2("pause-title"), N.textContent, ref S[185], title_92);
_ = J.Set(__2("pause-meta"), N.innerHTML, ref S[186], meta_94);
_ = J.M(J.Get(__2("pause"), N.classList, ref S[187]), N.remove, ref S[188], "hidden");
_ = J.M(self32, N.drawPause, ref S[189]);
return default(Val);
}), J.F0((self33) => { _ = J.Set(J.Get(self33, N.pause, ref S[191]), N.open, ref S[192], false);
_ = J.M(J.Get(__2("pause"), N.classList, ref S[193]), N.add, ref S[194], "hidden");
return default(Val);
}), J.F0((self34) => { Val p_96 = default(Val);
p_96 = J.Get(self34, N.pause, ref S[195]);
Val paged_97 = J.M(J.Get(p_96, N.items, ref S[196]), N.some, ref S[197], J.F1((_35, it_100) => J.Get(it_100, N.page, ref S[198])));
Val cur_98 = J.GetK(J.Get(p_96, N.items, ref S[199]), J.Get(p_96, N.sel, ref S[200]));
_ = J.Set(__2("pause-items"), N.innerHTML, ref S[206], J.M(J.M(J.Get(p_96, N.items, ref S[201]), N.map, ref S[202], J.F2((_36, it_101, i_102) => (Val)(string.Concat(new string[] { "<div class=\"pitem ", (J.Eq(i_102, J.Get(p_96, N.sel, ref S[203])) ? "sel" : ""), "\">", J.S(J.M(it_101, N.label, ref S[204])), "</div>" })))), N.join, ref S[205], ""));
Val pg_99 = __2("pause-page");
_ = J.M(J.Get(pg_99, N.classList, ref S[207]), N.toggle, ref S[208], "hidden", !J.T(paged_97));
_ = J.M(J.Get(J.Get(__2("pause-items"), N.parentElement, ref S[209]), N.classList, ref S[210]), N.toggle, ref S[211], "two", paged_97);
if (J.T(paged_97)) { Val src_103 = (J.T(J.Get(cur_98, N.page, ref S[212])) ? cur_98 : J.M(J.Get(p_96, N.items, ref S[213]), N.find, ref S[214], J.F1((_37, it_105) => J.Get(it_105, N.page, ref S[215]))));
Val key_104 = J.M(src_103, N.label, ref S[216]);
if ((!J.Eq(J.Get(J.Get(pg_99, N.dataset, ref S[217]), N.k, ref S[218]), key_104) || J.T(J.Get(cur_98, N.live, ref S[219])))) { _ = J.Set(J.Get(pg_99, N.dataset, ref S[221]), N.k, ref S[222], key_104);
_ = J.Set(pg_99, N.innerHTML, ref S[224], J.M(src_103, N.page, ref S[223]));
_ = J.Set(pg_99, N.scrollTop, ref S[225], 0d);
}
}
return default(Val);
}), J.F1((self38, input_106) => { Val p_107 = J.Get(self38, N.pause, ref S[226]);
Val pg_108 = __2("pause-page");
if ((Math.Abs((J.T(out double t36, J.Gn(input_106, N.lookY, ref S[228])) ? t36 : 0d)) > 0.05d)) { _ = J.Set(pg_108, N.scrollTop, ref S[231], (J.Gn(pg_108, N.scrollTop, ref S[229]) + (J.Gn(input_106, N.lookY, ref S[230]) * 22d)));
}
if (J.T(J.Get(J.Get(input_106, N.pressed, ref S[232]), N.down, ref S[233]))) { _ = J.Set(p_107, N.sel, ref S[236], (J.N(J.Add(J.Get(p_107, N.sel, ref S[234]), (Val)(1d))) % J.Len(J.Get(p_107, N.items, ref S[235]))));
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self38, N.drawPause, ref S[237]);
}
if (J.T(J.Get(J.Get(input_106, N.pressed, ref S[238]), N.up, ref S[239]))) { _ = J.Set(p_107, N.sel, ref S[243], ((J.N(J.Add(J.Get(p_107, N.sel, ref S[240]), (Val)(J.Len(J.Get(p_107, N.items, ref S[241]))))) - 1d) % J.Len(J.Get(p_107, N.items, ref S[242]))));
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self38, N.drawPause, ref S[244]);
}
if (J.T(J.Get(J.Get(input_106, N.pressed, ref S[245]), N.confirm, ref S[246]))) { _ = M_audio.sfx_20((Val)("ui"), 1d);
if (J.Is1(out Val t37, J.GetK(J.Get(p_107, N.items, ref S[247]), J.Get(p_107, N.sel, ref S[248]))) && J.NN(out Val t38, J.Get(t37, N.act, ref S[249]))) { _ = J.CS(t38, t37); }
if (J.T(J.Get(p_107, N.open, ref S[250]))) { _ = J.M(self38, N.drawPause, ref S[251]);
}
}
return default(Val);
}), J.F1((self39, msg_109) => { Val e_110 = __2("err");
_ = J.Set(e_110, N.textContent, ref S[252], msg_109);
_ = J.M(J.Get(e_110, N.classList, ref S[253]), N.remove, ref S[254], "hidden");
return default(Val);
}));
return default(Val);
}
public static Val __2(string id_16) => J.M(Lib.g_document, N.getElementById, ref S[255], id_16);
public static string HEART_3(bool fill_17) => string.Concat("<svg viewBox=\"0 0 24 24\"><path d=\"M12 21s-7.5-4.9-9.6-9.4C.9 8.300 2.700 4.500 6.300 4.500c2.200 0 3.900 1.200 5.700 3.300 1.800-2.100 3.500-3.300 5.700-3.300 3.600 0 5.400 3.800 3.900 7.100C19.500 16.100 12 21 12 21z\" fill=\"", (fill_17 ? "#ff5a6e" : "rgba(20,24,40,.55)"), "\" stroke=\"#fff\" stroke-width=\"1.6\"/></svg>");
}
}
