// Written by unity/tools/translate from src/ui.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_ui {
static readonly Site[] S = new Site[285];
static readonly Lit L0 = new Lit(N.ember, N.gale, N.terra, N.tide);
static readonly Lit L1 = new Lit(N.name, N.color, N.css);
static readonly Lit L2 = new Lit(N.s3271_, N.s3272_, N.s3273_, N.s3274_, N.s3275_, N.s3276_);
static readonly Lit L3 = new Lit(N.name, N.css);
static readonly Lit L4 = new Lit(N.lines, N.i, N.shown, N.name, N.onDone, N.active, N.t);
static readonly Lit L5 = new Lit(N.dialogueActive, N.showHud, N.hearts, N.motes, N.refreshSlots, N.slots, N.sparks, N.dark, N.boss, N.objective, N.call, N.hint, N.prompt, N.banner, N.fadeTo, N.sail, N.sailProgress, N.flash, N.say, N.update, N.loadProgress, N.titleReady, N.titleMenu, N.titleControls, N.hideTitle, N.pause, N.openPause, N.closePause, N.drawPause, N.updatePause, N.error);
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
public static Val dlg_15;
public static Val ui_16;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; VIEW_BTN_4 = default(string); DPAD_UP_5 = default(string); DPAD_DOWN_6 = default(string); WISP_INFO_7 = default(Val); COMBO_INFO_8 = default(Val); lastHearts_9 = default(string); lastSlots_10 = default(Val); objTimer_11 = default(Val); hintTimer_12 = default(Val); bannerTimer_13 = default(double); callTimer_14 = default(double); dlg_15 = default(Val); ui_16 = default(Val); }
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
dlg_15 = J.O(L4, J.A(), 0d, 0d, "", Val.Null, false, 0d);
ui_16 = J.O(L5, J.F0((_1) => J.Get(dlg_15, N.active, ref S[0])), J.F1((self2, v_19) => { _ = J.M(J.Get(__2("hud"), N.classList, ref S[1]), N.toggle, ref S[2], "hidden", !J.T(v_19));
return default(Val);
}), J.F2((self3, hp_20, max_21) => { Val dropped_23 = default(Val);
string key_22 = ((J.S(hp_20) + "/") + J.S(max_21));
if ((key_22 == lastHearts_9)) { return default(Val);
}
dropped_23 = (J.T(out Val t1, (Val)(lastHearts_9)) ? (Val)((J.N(hp_20) < J.N(J.At(J.M((Val)(lastHearts_9), N.split, ref S[4], "/"), 0d)))) : t1);
_ = (lastHearts_9 = key_22);
_ = J.Set(__2("hearts"), N.innerHTML, ref S[6], J.M(Lib.Array_from(J.O(L6, max_21), J.F2((_4, __24, i_25) => (Val)(string.Concat(new string[] { "<div class=\"heart ", ((J.T(dropped_23) && J.Eq(i_25, hp_20)) ? "pop" : ""), "\">", HEART_3(J.Lt(i_25, hp_20)), "</div>" })))), N.join, ref S[5], ""));
return default(Val);
}), J.F1((self5, n_26) => { Val e_27 = __2("mote-count");
if (!J.Eq(J.Get(e_27, N.textContent, ref S[7]), (Val)(Lib.String(n_26)))) { _ = J.Set(e_27, N.textContent, ref S[8], n_26);
Val m_28 = __2("motes");
_ = J.M(J.Get(m_28, N.classList, ref S[9]), N.remove, ref S[10], "pop");
_ = J.Void(J.Get(m_28, N.offsetWidth, ref S[11]));
_ = J.M(J.Get(m_28, N.classList, ref S[12]), N.add, ref S[13], "pop");
}
return default(Val);
}), J.F0((self6) => { _ = (lastSlots_10 = (Val)(""));
return default(Val);
}), J.F6((self7, s1_29, s2_30, combo_31, cd1_32, cd2_33, cdc_34) => { Val key_35 = J.M(J.A(s1_29, s2_30, combo_31), N.join, ref S[14]);
if (!J.Eq(key_35, lastSlots_10)) { _ = (lastSlots_10 = key_35);
string mk_37(Val w_38, string btn_39, string cls_40) => (J.T(w_38) ? string.Concat(new string[] { "<div class=\"slot\" id=\"slot-", btn_39, "\"><span class=\"btn ", cls_40, "\">", btn_39, "</span><div class=\"orb\" style=\"background:", J.S(J.Get(J.GetK(WISP_INFO_7, w_38), N.css, ref S[15])), "\"></div><div class=\"cd\"></div><div class=\"nm\">", J.S(J.Get(J.GetK(WISP_INFO_7, w_38), N.name, ref S[16])), "</div></div>" }) : "");
_ = J.Set(__2("slots"), N.innerHTML, ref S[19], (((J.T(combo_31) ? string.Concat(new string[] { "<div class=\"slot combo\" id=\"slot-RT\"><span class=\"btn\">RT</span><div class=\"orb\" style=\"background:", J.S(J.Get(J.GetK(COMBO_INFO_8, combo_31), N.css, ref S[17])), "\"></div><div class=\"cd\"></div><div class=\"nm\">", J.S(J.Get(J.GetK(COMBO_INFO_8, combo_31), N.name, ref S[18])), "</div></div>" }) : "") + mk_37(s1_29, "X", "x")) + mk_37(s2_30, "Y", "y")));
}
Val set_36(string id_41, Val v_42) { Val e_43 = J.M(Lib.g_document, N.querySelector, ref S[20], string.Concat("#slot-", id_41, " .cd"));
if (J.T(e_43)) { _ = J.Set(J.Get(e_43, N.style, ref S[22]), N.transform, ref S[23], string.Concat("scaleY(", J.S(Lib.Max(0d, Lib.Min(1d, J.N(v_42)))), ")"));
}
return default(Val);
}
_ = set_36("X", cd1_32);
_ = set_36("Y", cd2_33);
_ = set_36("RT", cdc_34);
return default(Val);
}), J.F2((self10, n_44, total_45) => { Val e_46 = __2("sparks");
_ = J.M(J.Get(e_46, N.classList, ref S[24]), N.toggle, ref S[25], "hidden", J.Eq(n_44, (Val)(0d)));
_ = J.Set(__2("spark-count"), N.textContent, ref S[26], string.Concat(J.S(n_44), " / ", J.S(total_45)));
return default(Val);
}), J.F1((self11, v_47) => { _ = J.Set(J.Get(__2("dark"), N.style, ref S[28]), N.opacity, ref S[29], (Lib.Max(0d, Lib.Min(1d, J.N(v_47))) * 0.85d));
return default(Val);
}), J.F2((self12, frac_48, p12_1) => { Val name_49 = J.Def(p12_1) ? p12_1 : (Val)("The Hush");
Val e_50 = __2("boss");
_ = J.M(J.Get(e_50, N.classList, ref S[30]), N.toggle, ref S[31], "hidden", J.Eq(frac_48, Val.Null));
if (!J.Eq(frac_48, Val.Null)) { _ = J.Set(J.Get(__2("boss-fill"), N.style, ref S[33]), N.width, ref S[34], (J.S(Lib.Max(0d, (J.N(frac_48) * 100d))) + "%"));
if (!J.Eq(J.Get(self12, N.bossName, ref S[35]), name_49)) { _ = J.Set(self12, N.bossName, ref S[36], name_49);
_ = J.Set(__2("boss-name"), N.textContent, ref S[37], name_49);
}
}
return default(Val);
}), J.F2((self13, text_51, p13_1) => { Val secs_52 = J.Def(p13_1) ? p13_1 : (Val)(7d);
Val e_53 = __2("objective");
_ = J.Set(e_53, N.innerHTML, ref S[38], text_51);
_ = J.M(J.Get(e_53, N.classList, ref S[39]), N.add, ref S[40], "show");
_ = (objTimer_11 = secs_52);
return default(Val);
}), J.F3((self14, name_54, text_55, p14_2) => { Val secs_56 = J.Def(p14_2) ? p14_2 : (Val)(4d);
Val e_57 = __2("call");
Val b_58 = J.M(Lib.g_document, N.createElement, ref S[41], "b");
_ = J.Set(b_58, N.textContent, ref S[42], name_54);
_ = J.M(e_57, N.replaceChildren, ref S[43], b_58, text_55);
_ = J.M(J.Get(e_57, N.classList, ref S[44]), N.add, ref S[45], "show");
_ = (callTimer_14 = Lib.Max(J.N(secs_56), (1.6d + (J.Len(text_55) * 0.055d))));
return default(Val);
}), J.F2((self15, html_59, p15_1) => { Val secs_60 = J.Def(p15_1) ? p15_1 : (Val)(8d);
Val e_61 = __2("hint");
_ = J.Set(e_61, N.innerHTML, ref S[46], html_59);
_ = J.M(J.Get(e_61, N.classList, ref S[47]), N.remove, ref S[48], "hidden");
_ = (hintTimer_12 = secs_60);
return default(Val);
}), J.F1((self16, html_62) => { Val e_63 = __2("prompt");
if (!J.T(html_62)) { _ = J.M(J.Get(e_63, N.classList, ref S[49]), N.add, ref S[50], "hidden");
return default(Val);
}
if (!J.Eq(J.Get(e_63, N.innerHTML, ref S[51]), html_62)) { _ = J.Set(e_63, N.innerHTML, ref S[52], html_62);
}
_ = J.M(J.Get(e_63, N.classList, ref S[53]), N.remove, ref S[54], "hidden");
return default(Val);
}), J.F3((self17, small_64, big_65, p17_2) => { Val sub_66 = J.Def(p17_2) ? p17_2 : (Val)("");
_ = J.Set(__2("banner-small"), N.innerHTML, ref S[55], small_64);
_ = J.Set(__2("banner-big"), N.textContent, ref S[56], big_65);
_ = J.Set(__2("banner-sub"), N.innerHTML, ref S[57], sub_66);
Val b_67 = __2("banner");
_ = J.M(J.Get(b_67, N.classList, ref S[58]), N.add, ref S[59], "hidden");
_ = J.Void(J.Get(b_67, N.offsetWidth, ref S[60]));
_ = J.M(J.Get(b_67, N.classList, ref S[61]), N.remove, ref S[62], "hidden");
_ = (bannerTimer_13 = 4.6d);
return default(Val);
}), J.F3((self18, amount_68, p18_1, p18_2) => { Val secs_69 = J.Def(p18_1) ? p18_1 : (Val)(0.6d);
Val color_70 = J.Def(p18_2) ? p18_2 : (Val)("#0b0f1a");
Val f_71 = __2("fade");
_ = J.Set(J.Get(f_71, N.style, ref S[64]), N.background, ref S[65], color_70);
_ = J.Set(J.Get(f_71, N.style, ref S[67]), N.transition, ref S[68], string.Concat("opacity ", J.S(secs_69), "s"));
_ = J.Set(J.Get(f_71, N.style, ref S[70]), N.opacity, ref S[71], amount_68);
return default(Val);
}), J.F2((self19, name_72, p19_1) => { Val over_73 = J.Def(p19_1) ? p19_1 : (Val)("sailing to");
_ = J.M(J.Get(__2("sail"), N.classList, ref S[72]), N.toggle, ref S[73], "hidden", !J.T(name_72));
if (J.T(name_72)) { _ = J.Set(__2("sail-over"), N.textContent, ref S[74], over_73);
_ = J.Set(__2("sail-name"), N.textContent, ref S[75], name_72);
_ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[77]), N.width, ref S[78], "0");
}
return default(Val);
}), J.F1((self20, f_74) => { _ = J.Set(J.Get(__2("sail-fill"), N.style, ref S[80]), N.width, ref S[81], (J.S(Lib.Round((J.N(f_74) * 100d))) + "%"));
return default(Val);
}), J.F2((self21, p21_0, p21_1) => { Val amount_75 = J.Def(p21_0) ? p21_0 : (Val)(0.8d);
Val color_76 = J.Def(p21_1) ? p21_1 : (Val)("#fff");
Val f_77 = __2("fade");
_ = J.Set(J.Get(f_77, N.style, ref S[83]), N.transition, ref S[84], "none");
_ = J.Set(J.Get(f_77, N.style, ref S[86]), N.background, ref S[87], color_76);
_ = J.Set(J.Get(f_77, N.style, ref S[89]), N.opacity, ref S[90], amount_75);
_ = J.Void(J.Get(f_77, N.offsetWidth, ref S[91]));
_ = J.Set(J.Get(f_77, N.style, ref S[93]), N.transition, ref S[94], "opacity 1.6s");
_ = J.Set(J.Get(f_77, N.style, ref S[96]), N.opacity, ref S[97], 0d);
return default(Val);
}), J.F3((self22, name_78, lines_79, onDone_80) => { _ = J.Set(dlg_15, N.name, ref S[98], name_78);
_ = J.Set(dlg_15, N.lines, ref S[99], lines_79);
_ = J.Set(dlg_15, N.i, ref S[100], 0d);
_ = J.Set(dlg_15, N.shown, ref S[101], 0d);
_ = J.Set(dlg_15, N.onDone, ref S[102], onDone_80);
_ = J.Set(dlg_15, N.active, ref S[103], true);
_ = J.Set(dlg_15, N.t, ref S[104], 0d);
_ = J.M(J.Get(__2("dialogue"), N.classList, ref S[105]), N.remove, ref S[106], "hidden");
_ = J.Set(__2("dlg-name"), N.textContent, ref S[107], name_78);
_ = J.Set(__2("dlg-text"), N.textContent, ref S[108], "");
return default(Val);
}), J.F2((self23, dt_81, input_82) => { if (((J.N(objTimer_11) > 0d) && (J.N((objTimer_11 = (J.N(objTimer_11) - J.N(dt_81)))) <= 0d))) { _ = J.M(J.Get(__2("objective"), N.classList, ref S[109]), N.remove, ref S[110], "show");
}
if (((callTimer_14 > 0d) && ((callTimer_14 = (callTimer_14 - J.N(dt_81))) <= 0d))) { _ = J.M(J.Get(__2("call"), N.classList, ref S[111]), N.remove, ref S[112], "show");
}
if (((J.N(hintTimer_12) > 0d) && (J.N((hintTimer_12 = (J.N(hintTimer_12) - J.N(dt_81)))) <= 0d))) { _ = J.M(J.Get(__2("hint"), N.classList, ref S[113]), N.add, ref S[114], "hidden");
}
if (((bannerTimer_13 > 0d) && ((bannerTimer_13 = (bannerTimer_13 - J.N(dt_81))) <= 0d))) { _ = J.M(J.Get(__2("banner"), N.classList, ref S[115]), N.add, ref S[116], "hidden");
}
if (J.T(J.Get(dlg_15, N.active, ref S[117]))) { Val line_83 = J.GetK(J.Get(dlg_15, N.lines, ref S[118]), J.Get(dlg_15, N.i, ref S[119]));
_ = J.Set(dlg_15, N.t, ref S[121], J.Add(J.Get(dlg_15, N.t, ref S[120]), dt_81));
if ((J.N(J.Get(dlg_15, N.shown, ref S[123])) < J.Len(line_83))) { double before_84 = Math.Floor(J.N(J.Get(dlg_15, N.shown, ref S[124])));
_ = J.Set(dlg_15, N.shown, ref S[126], Lib.Min(J.Len(line_83), J.N(J.Add(J.Get(dlg_15, N.shown, ref S[125]), (Val)((J.N(dt_81) * 55d))))));
if (((Math.Floor(J.N(J.Get(dlg_15, N.shown, ref S[127]))) != before_84) && ((before_84 % 3d) == 0d))) { _ = M_audio.sfx_20((Val)("talk"), 1d);
}
_ = J.Set(__2("dlg-text"), N.textContent, ref S[130], J.M(line_83, N.slice, ref S[128], 0d, Math.Floor(J.N(J.Get(dlg_15, N.shown, ref S[129])))));
}
if (((J.N(J.Get(dlg_15, N.t, ref S[132])) > 0.15d) && (J.T(J.Get(J.Get(input_82, N.pressed, ref S[133]), N.confirm, ref S[134])) || J.T(J.Get(J.Get(input_82, N.pressed, ref S[135]), N.interact, ref S[136]))))) { if ((J.N(J.Get(dlg_15, N.shown, ref S[138])) < J.Len(line_83))) { _ = J.Set(dlg_15, N.shown, ref S[139], J.Len(line_83));
_ = J.Set(__2("dlg-text"), N.textContent, ref S[140], line_83);
} else if ((J.N(J.Set(dlg_15, N.i, ref S[145], J.N(J.Get(dlg_15, N.i, ref S[144])) + 1d)) >= J.Len(J.Get(dlg_15, N.lines, ref S[146])))) { _ = J.Set(dlg_15, N.active, ref S[147], false);
_ = J.M(J.Get(__2("dialogue"), N.classList, ref S[148]), N.add, ref S[149], "hidden");
Val f_85 = J.Get(dlg_15, N.onDone, ref S[150]);
_ = J.Set(dlg_15, N.onDone, ref S[151], Val.Null);
if (J.T(f_85)) { _ = J.C(f_85);
}
} else { _ = J.Set(dlg_15, N.shown, ref S[152], 0d);
_ = J.Set(dlg_15, N.t, ref S[153], 0d);
}

}
}
return default(Val);
}), J.F2((self24, f_86, note_87) => { _ = J.Set(J.Get(__2("load-fill"), N.style, ref S[155]), N.width, ref S[156], (J.S(Lib.Round((J.N(f_86) * 100d))) + "%"));
if (J.T(note_87)) { _ = J.Set(__2("load-note"), N.textContent, ref S[157], note_87);
}
return default(Val);
}), J.F0((self25) => { _ = J.M(J.Get(__2("load-bar"), N.classList, ref S[158]), N.add, ref S[159], "hidden");
_ = J.M(J.Get(__2("load-note"), N.classList, ref S[160]), N.add, ref S[161], "hidden");
_ = J.M(J.Get(__2("title-menu"), N.classList, ref S[162]), N.remove, ref S[163], "hidden");
return default(Val);
}), J.F3((self26, items_88, sel_89, onPick_90) => { Val m_91 = __2("title-menu");
_ = J.Set(m_91, N.innerHTML, ref S[170], J.M(J.M(items_88, N.map, ref S[164], J.F2((_27, it_92, i_93) => (Val)(string.Concat(new string[] { "<div class=\"tm-item", (J.Eq(i_93, sel_89) ? " sel" : ""), (J.T(J.Get(it_92, N.dim, ref S[165])) ? " dim" : ""), "\" data-i=\"", J.S(i_93), "\">", J.S(J.Get(it_92, N.label, ref S[166])), (J.T(J.Get(it_92, N.sub, ref S[167])) ? string.Concat("<span class=\"tm-sub\">", J.S(J.Get(it_92, N.sub, ref S[168])), "</span>") : ""), "</div>" })))), N.join, ref S[169], ""));
_ = J.M(J.M(m_91, N.querySelectorAll, ref S[171], ".tm-item"), N.forEach, ref S[172], J.F1((_28, e_94) => { _ = J.Set(e_94, N.onmouseenter, ref S[175], J.F0((_29) => J.C(onPick_90, J.N(J.Get(J.Get(e_94, N.dataset, ref S[173]), N.i, ref S[174])), false)));
_ = J.Set(e_94, N.onclick, ref S[178], J.F0((_30) => J.C(onPick_90, J.N(J.Get(J.Get(e_94, N.dataset, ref S[176]), N.i, ref S[177])), true)));
return default(Val);
}));
return default(Val);
}), J.F1((self31, on_95) => { Val c_96 = __2("title-controls");
if (J.T(on_95)) { _ = J.Set(c_96, N.innerHTML, ref S[180], ("<h3>Controls</h3>" + J.S(J.Get(__2("pause-controls"), N.innerHTML, ref S[179]))));
}
_ = J.M(J.Get(c_96, N.classList, ref S[181]), N.toggle, ref S[182], "hidden", !J.T(on_95));
_ = J.M(J.Get(__2("title-menu"), N.classList, ref S[183]), N.toggle, ref S[184], "hidden", on_95);
_ = J.M(J.Get(__2("title"), N.classList, ref S[185]), N.toggle, ref S[186], "quiet", on_95);
return default(Val);
}), J.F0((self32) => { _ = J.M(J.Get(__2("title"), N.classList, ref S[187]), N.add, ref S[188], "out");
return default(Val);
}), J.O(L7, false, 0d, J.A()), J.F4((self33, items_97, p33_1, _controls_99, p33_3) => { Val title_98 = J.Def(p33_1) ? p33_1 : (Val)("Paused");
Val meta_100 = J.Def(p33_3) ? p33_3 : (Val)("");
Val p_101 = J.Get(self33, N.pause, ref S[189]);
_ = J.Set(p_101, N.open, ref S[190], true);
_ = J.Set(p_101, N.sel, ref S[191], 0d);
_ = J.Set(p_101, N.items, ref S[192], items_97);
_ = J.Set(p_101, N.onBack, ref S[193], Val.Null);
_ = J.Set(__2("pause-title"), N.textContent, ref S[194], title_98);
_ = J.Set(__2("pause-meta"), N.innerHTML, ref S[195], meta_100);
_ = J.M(J.Get(__2("pause"), N.classList, ref S[196]), N.remove, ref S[197], "hidden");
_ = J.M(self33, N.drawPause, ref S[198]);
return default(Val);
}), J.F0((self34) => { _ = J.Set(J.Get(self34, N.pause, ref S[200]), N.open, ref S[201], false);
_ = J.M(J.Get(__2("pause"), N.classList, ref S[202]), N.add, ref S[203], "hidden");
return default(Val);
}), J.F0((self35) => { Val p_102 = default(Val);
Val a_106 = default(Val);
p_102 = J.Get(self35, N.pause, ref S[204]);
Val paged_103 = J.M(J.Get(p_102, N.items, ref S[205]), N.some, ref S[206], J.F1((_36, it_109) => J.Get(it_109, N.page, ref S[207])));
Val cur_104 = J.GetK(J.Get(p_102, N.items, ref S[208]), J.Get(p_102, N.sel, ref S[209]));
Val tall_105 = J.M(J.Get(p_102, N.items, ref S[210]), N.map, ref S[211], J.F1((_37, it_110) => (Val)(((J.Len(J.M(J.M(it_110, N.label, ref S[214]), N.replace, ref S[215], Lib.Regex("<[^>]*>|&nbsp;", "g"), "")) > 23d) ? 1.67d : 1d))));
a_106 = (Val)(0d);
double N_107 = J.Len(J.Get(p_102, N.items, ref S[216]));
if ((J.N(J.M(tall_105, N.reduce, ref S[218], J.F2((_39, x_111, y_112) => J.Add(x_111, y_112)), 0d)) > 10.1d)) { Val sum_113 = J.GetK(tall_105, J.Get(p_102, N.sel, ref S[219]));
Val e_114 = J.Get(p_102, N.sel, ref S[220]);
_ = (a_106 = J.Get(p_102, N.sel, ref S[221]));
{ for (; true; ) { { bool up_115 = ((J.N(a_106) > 0d) && (J.N(J.Add(sum_113, J.At(tall_105, (J.N(a_106) - 1d)))) <= 9.2d));
bool dn_116 = ((J.N(e_114) < (N_107 - 1d)) && (J.N(J.Add(sum_113, J.GetK(tall_105, J.Add(e_114, (Val)(1d))))) <= 9.2d));
if ((!up_115 && !dn_116)) { break;
}
if ((up_115 && (!dn_116 || ((J.N(J.Get(p_102, N.sel, ref S[224])) - J.N(a_106)) <= (J.N(e_114) - J.N(J.Get(p_102, N.sel, ref S[225]))))))) { _ = (sum_113 = J.Add(sum_113, J.At(tall_105, J.N(a_106 = J.N(a_106) - 1d))));
} else { _ = (sum_113 = J.Add(sum_113, J.At(tall_105, J.N(e_114 = J.N(e_114) + 1d))));
}
} } }
_ = (N_107 = ((J.N(e_114) - J.N(a_106)) + 1d));
}
_ = J.Set(__2("pause-items"), N.innerHTML, ref S[235], ((((J.N(a_106) > 0d) ? "<div class=\"pmore\">&hellip;</div>" : "") + J.S(J.M(J.M(J.M(J.M(J.Get(p_102, N.items, ref S[226]), N.slice, ref S[227], a_106, J.Add(a_106, (Val)(N_107))), N.map, ref S[228], J.F2((_40, it_117, j_118) => J.A(it_117, J.Add(a_106, j_118)))), N.map, ref S[229], J.F1((_41, p41_0) => { Val it_119 = J.At(p41_0, 0d);
Val i_120 = J.At(p41_0, 1d);
return (Val)(string.Concat(new string[] { "<div class=\"pitem ", (J.Eq(i_120, J.Get(p_102, N.sel, ref S[230])) ? "sel" : ""), "\">", J.S(J.M(it_119, N.label, ref S[231])), "</div>" })); })), N.join, ref S[232], ""))) + ((J.N(J.Add(a_106, (Val)(N_107))) < J.Len(J.Get(p_102, N.items, ref S[234]))) ? "<div class=\"pmore\">&hellip;</div>" : "")));
Val pg_108 = __2("pause-page");
_ = J.M(J.Get(pg_108, N.classList, ref S[236]), N.toggle, ref S[237], "hidden", !J.T(paged_103));
_ = J.M(J.Get(J.Get(__2("pause-items"), N.parentElement, ref S[238]), N.classList, ref S[239]), N.toggle, ref S[240], "two", paged_103);
if (J.T(paged_103)) { Val src_121 = (J.T(J.Get(cur_104, N.page, ref S[241])) ? cur_104 : J.M(J.Get(p_102, N.items, ref S[242]), N.find, ref S[243], J.F1((_42, it_123) => J.Get(it_123, N.page, ref S[244]))));
Val key_122 = J.M(src_121, N.label, ref S[245]);
if ((!J.Eq(J.Get(J.Get(pg_108, N.dataset, ref S[246]), N.k, ref S[247]), key_122) || J.T(J.Get(cur_104, N.live, ref S[248])))) { _ = J.Set(J.Get(pg_108, N.dataset, ref S[250]), N.k, ref S[251], key_122);
_ = J.Set(pg_108, N.innerHTML, ref S[253], J.M(src_121, N.page, ref S[252]));
_ = J.Set(pg_108, N.scrollTop, ref S[254], 0d);
}
}
return default(Val);
}), J.F1((self43, input_124) => { Val p_125 = J.Get(self43, N.pause, ref S[255]);
Val pg_126 = __2("pause-page");
if ((Math.Abs((J.T(out double t36, J.Gn(input_124, N.lookY, ref S[257])) ? t36 : 0d)) > 0.05d)) { _ = J.Set(pg_126, N.scrollTop, ref S[260], (J.Gn(pg_126, N.scrollTop, ref S[258]) + (J.Gn(input_124, N.lookY, ref S[259]) * 22d)));
}
if (J.T(J.Get(J.Get(input_124, N.pressed, ref S[261]), N.down, ref S[262]))) { _ = J.Set(p_125, N.sel, ref S[265], (J.N(J.Add(J.Get(p_125, N.sel, ref S[263]), (Val)(1d))) % J.Len(J.Get(p_125, N.items, ref S[264]))));
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self43, N.drawPause, ref S[266]);
}
if (J.T(J.Get(J.Get(input_124, N.pressed, ref S[267]), N.up, ref S[268]))) { _ = J.Set(p_125, N.sel, ref S[272], ((J.N(J.Add(J.Get(p_125, N.sel, ref S[269]), (Val)(J.Len(J.Get(p_125, N.items, ref S[270]))))) - 1d) % J.Len(J.Get(p_125, N.items, ref S[271]))));
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self43, N.drawPause, ref S[273]);
}
if (J.T(J.Get(J.Get(input_124, N.pressed, ref S[274]), N.confirm, ref S[275]))) { _ = M_audio.sfx_20((Val)("ui"), 1d);
if (J.Is1(out Val t37, J.GetK(J.Get(p_125, N.items, ref S[276]), J.Get(p_125, N.sel, ref S[277]))) && J.NN(out Val t38, J.Get(t37, N.act, ref S[278]))) { _ = J.CS(t38, t37); }
if (J.T(J.Get(p_125, N.open, ref S[279]))) { _ = J.M(self43, N.drawPause, ref S[280]);
}
}
return default(Val);
}), J.F1((self44, msg_127) => { Val e_128 = __2("err");
_ = J.Set(e_128, N.textContent, ref S[281], msg_127);
_ = J.M(J.Get(e_128, N.classList, ref S[282]), N.remove, ref S[283], "hidden");
return default(Val);
}));
return default(Val);
}
public static Val __2(string id_17) => J.M(Lib.g_document, N.getElementById, ref S[284], id_17);
public static string HEART_3(bool fill_18) => string.Concat("<svg viewBox=\"0 0 24 24\"><path d=\"M12 21s-7.5-4.9-9.6-9.4C.9 8.300 2.700 4.500 6.300 4.500c2.200 0 3.900 1.200 5.700 3.300 1.800-2.100 3.500-3.300 5.700-3.300 3.600 0 5.400 3.800 3.900 7.100C19.500 16.100 12 21 12 21z\" fill=\"", (fill_18 ? "#ff5a6e" : "rgba(20,24,40,.55)"), "\" stroke=\"#fff\" stroke-width=\"1.6\"/></svg>");
}
}
