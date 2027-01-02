// Written by unity/tools/translate from src/input.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_input {
static readonly Site[] S = new Site[126];
static readonly Lit L0 = new Lit(N.moveX, N.moveY, N.lookX, N.lookY, N.held, N.pressed, N._prev, N.usingPad, N.mouseDX, N.mouseDY, N.anyPressed);
static readonly Lit L1 = new Lit(N.duration, N.strongMagnitude, N.weakMagnitude);
public static Val keys_1;
public static Val state_2;
public static Val ACTIONS_3;
public static Val input_9;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; keys_1 = default(Val); state_2 = default(Val); ACTIONS_3 = default(Val); input_9 = default(Val); }
public static void Init() { if (begun) return; begun = true;
Main();
}
static Val Main() { Val self = default(Val);
keys_1 = Lib.New_Set();
state_2 = J.O(L0, 0d, 0d, 0d, 0d, (Val)J.O0(), (Val)J.O0(), (Val)J.O0(), false, 0d, 0d, false);
ACTIONS_3 = J.A("jump", "dodge", "spell1", "spell2", "combo", "swap1", "swap2", "pause", "interact", "up", "down", "confirm", "back", "map", "call", "run", "swing", "page1", "page2");
input_9 = state_2;
return default(Val);
}
public static double dz_4(Val v_10, double d_11) { double a_12 = Math.Abs(J.N(v_10));
return ((a_12 < d_11) ? 0d : ((Lib.Sign(J.N(v_10)) * (a_12 - d_11)) / (1d - d_11)));
}
public static Val initInput_5(Val canvas_13, Val onFirstGesture_14) { _ = Lib.addEventListener("keydown", J.F1((_3, e_15) => { _ = J.M(keys_1, N.add, ref S[0], J.Get(e_15, N.code, ref S[1]));
_ = J.C(onFirstGesture_14);
if (J.T(J.M(J.A("Space", "ArrowUp", "ArrowDown", "Tab"), N.includes, ref S[2], J.Get(e_15, N.code, ref S[3])))) { _ = J.M(e_15, N.preventDefault, ref S[4]);
}
return default(Val);
}));
_ = Lib.addEventListener("keyup", J.F1((_4, e_16) => J.M(keys_1, N.delete, ref S[5], J.Get(e_16, N.code, ref S[6]))));
_ = Lib.addEventListener("blur", J.F0((_5) => J.M(keys_1, N.clear, ref S[7])));
_ = J.M(canvas_13, N.addEventListener, ref S[8], "click", J.F0((_6) => { _ = J.C(onFirstGesture_14);
if ((!J.T(J.Get(Lib.g_document, N.pointerLockElement, ref S[9])) && !J.T(J.Get(state_2, N.usingPad, ref S[10])))) { if (J.NN(out Val t1, J.Get(canvas_13, N.requestPointerLock, ref S[11]))) { _ = J.CS(t1, canvas_13); }
}
return default(Val);
}));
_ = Lib.addEventListener("pointerdown", onFirstGesture_14);
_ = Lib.addEventListener("mousemove", J.F1((_7, e_17) => { if (J.T(J.Get(Lib.g_document, N.pointerLockElement, ref S[12]))) { _ = J.Set(state_2, N.mouseDX, ref S[15], J.Add(J.Get(state_2, N.mouseDX, ref S[13]), J.Get(e_17, N.movementX, ref S[14])));
_ = J.Set(state_2, N.mouseDY, ref S[18], J.Add(J.Get(state_2, N.mouseDY, ref S[16]), J.Get(e_17, N.movementY, ref S[17])));
}
return default(Val);
}));
_ = Lib.addEventListener("mousedown", J.F1((_8, e_18) => { if (J.T(J.Get(Lib.g_document, N.pointerLockElement, ref S[19]))) { _ = J.M(keys_1, N.add, ref S[20], ("Mouse" + J.S(J.Get(e_18, N.button, ref S[21]))));
}
return default(Val);
}));
_ = Lib.addEventListener("mouseup", J.F1((_9, e_19) => J.M(keys_1, N.delete, ref S[22], ("Mouse" + J.S(J.Get(e_19, N.button, ref S[23]))))));
_ = Lib.addEventListener("gamepadconnected", onFirstGesture_14);
return default(Val);
}
public static Val pollInput_6() { Val pad_26 = default(Val);
Val held_20 = (Val)J.O0();
double mx_21 = 0d;
double my_22 = 0d;
double lx_23 = 0d;
double ly_24 = 0d;
Val pads_25 = (J.T(J.Get(Lib.g_navigator, N.getGamepads, ref S[24])) ? J.M(Lib.g_navigator, N.getGamepads, ref S[25]) : J.A());
pad_26 = Val.Null;
{ Arr t2 = J.It(pads_25); for (int it2 = 0; it2 < t2.n; it2++) { Val p_31 = t2.a[it2];
{ if (((J.T(p_31) && J.T(J.Get(p_31, N.connected, ref S[26]))) && (J.Len(J.Get(p_31, N.buttons, ref S[28])) >= 10d))) { _ = (pad_26 = p_31);
break;
}
} } }
if (J.T(pad_26)) { Val b_32(double i_33) => (J.T(out Val t3, (Val)(!!J.T(J.At(J.Get(pad_26, N.buttons, ref S[29]), i_33)))) ? (J.T(out Val t4, J.Get(J.At(J.Get(pad_26, N.buttons, ref S[30]), i_33), N.pressed, ref S[31])) ? t4 : (Val)((J.N(J.Get(J.At(J.Get(pad_26, N.buttons, ref S[34]), i_33), N.value, ref S[35])) > 0.45d))) : t3);
_ = (mx_21 = dz_4((J.T(out Val t5, J.At(J.Get(pad_26, N.axes, ref S[36]), 0d)) ? t5 : (Val)(0d)), 0.18d));
_ = (my_22 = dz_4((J.T(out Val t6, J.At(J.Get(pad_26, N.axes, ref S[37]), 1d)) ? t6 : (Val)(0d)), 0.18d));
_ = (lx_23 = dz_4((J.T(out Val t7, J.At(J.Get(pad_26, N.axes, ref S[38]), 2d)) ? t7 : (Val)(0d)), 0.14d));
_ = (ly_24 = dz_4((J.T(out Val t8, J.At(J.Get(pad_26, N.axes, ref S[39]), 3d)) ? t8 : (Val)(0d)), 0.14d));
_ = J.Set(held_20, N.jump, ref S[40], b_32(0d));
_ = J.Set(held_20, N.dodge, ref S[41], (J.T(out Val t9, b_32(1d)) ? t9 : b_32(6d)));
_ = J.Set(held_20, N.spell1, ref S[42], b_32(2d));
_ = J.Set(held_20, N.spell2, ref S[43], b_32(3d));
_ = J.Set(held_20, N.combo, ref S[44], b_32(7d));
_ = J.Set(held_20, N.swap1, ref S[45], (J.T(out Val t10, b_32(14d)) ? t10 : b_32(4d)));
_ = J.Set(held_20, N.swap2, ref S[46], b_32(15d));
_ = J.Set(held_20, N.swing, ref S[47], b_32(5d));
_ = J.Set(held_20, N.page1, ref S[48], (J.T(out Val t11, b_32(4d)) ? t11 : b_32(14d)));
_ = J.Set(held_20, N.page2, ref S[49], (J.T(out Val t12, b_32(5d)) ? t12 : b_32(15d)));
_ = J.Set(held_20, N.pause, ref S[50], b_32(9d));
_ = J.Set(held_20, N.interact, ref S[51], b_32(2d));
_ = J.Set(held_20, N.confirm, ref S[52], b_32(0d));
_ = J.Set(held_20, N.back, ref S[53], b_32(1d));
_ = J.Set(held_20, N.call, ref S[54], b_32(13d));
_ = J.Set(held_20, N.run, ref S[55], b_32(10d));
_ = J.Set(held_20, N.map, ref S[56], (J.T(out Val t13, b_32(8d)) ? t13 : b_32(12d)));
_ = J.Set(held_20, N.up, ref S[57], (J.T(out Val t14, b_32(12d)) ? t14 : (Val)((my_22 < (-0.6d)))));
_ = J.Set(held_20, N.down, ref S[58], (J.T(out Val t15, b_32(13d)) ? t15 : (Val)((my_22 > 0.6d))));
if (((((J.T(mx_21) || J.T(my_22)) || J.T(lx_23)) || J.T(ly_24)) || J.T(J.M(J.Get(pad_26, N.buttons, ref S[59]), N.some, ref S[60], J.F1((_12, x_34) => J.Get(x_34, N.pressed, ref S[61])))))) { _ = J.Set(state_2, N.usingPad, ref S[62], true);
}
}
Val k_27(string c_35) => J.M(keys_1, N.has, ref S[63], c_35);
double kx_28 = (((J.T(k_27("KeyD")) || J.T(k_27("ArrowRight"))) ? 1d : 0d) - ((J.T(k_27("KeyA")) || J.T(k_27("ArrowLeft"))) ? 1d : 0d));
double ky_29 = (((J.T(k_27("KeyS")) || J.T(k_27("ArrowDown"))) ? 1d : 0d) - ((J.T(k_27("KeyW")) || J.T(k_27("ArrowUp"))) ? 1d : 0d));
if ((J.T(kx_28) || J.T(ky_29))) { double l_36 = Lib.Hypot(kx_28, ky_29);
_ = (mx_21 = (kx_28 / l_36));
_ = (my_22 = (ky_29 / l_36));
_ = J.Set(state_2, N.usingPad, ref S[64], false);
}
_ = (J.T(out Val t16, J.Get(held_20, N.jump, ref S[65])) ? t16 : (Val)J.Set(held_20, N.jump, ref S[66], k_27("Space")));
_ = (J.T(out Val t17, J.Get(held_20, N.dodge, ref S[67])) ? t17 : (Val)J.Set(held_20, N.dodge, ref S[68], (J.T(out Val t18, k_27("ShiftLeft")) ? t18 : k_27("ShiftRight"))));
_ = (J.T(out Val t19, J.Get(held_20, N.spell1, ref S[69])) ? t19 : (Val)J.Set(held_20, N.spell1, ref S[70], (J.T(out Val t20, k_27("KeyJ")) ? t20 : k_27("Mouse0"))));
_ = (J.T(out Val t21, J.Get(held_20, N.spell2, ref S[71])) ? t21 : (Val)J.Set(held_20, N.spell2, ref S[72], (J.T(out Val t22, k_27("KeyK")) ? t22 : k_27("Mouse2"))));
_ = (J.T(out Val t23, J.Get(held_20, N.combo, ref S[73])) ? t23 : (Val)J.Set(held_20, N.combo, ref S[74], (J.T(out Val t24, k_27("KeyL")) ? t24 : k_27("Mouse1"))));
_ = (J.T(out Val t25, J.Get(held_20, N.swap1, ref S[75])) ? t25 : (Val)J.Set(held_20, N.swap1, ref S[76], k_27("KeyQ")));
_ = (J.T(out Val t26, J.Get(held_20, N.swap2, ref S[77])) ? t26 : (Val)J.Set(held_20, N.swap2, ref S[78], k_27("KeyE")));
_ = (J.T(out Val t27, J.Get(held_20, N.swing, ref S[79])) ? t27 : (Val)J.Set(held_20, N.swing, ref S[80], (J.T(out Val t28, k_27("KeyH")) ? t28 : k_27("KeyV"))));
_ = (J.T(out Val t29, J.Get(held_20, N.page1, ref S[81])) ? t29 : (Val)J.Set(held_20, N.page1, ref S[82], k_27("KeyQ")));
_ = (J.T(out Val t30, J.Get(held_20, N.page2, ref S[83])) ? t30 : (Val)J.Set(held_20, N.page2, ref S[84], k_27("KeyE")));
_ = (J.T(out Val t31, J.Get(held_20, N.pause, ref S[85])) ? t31 : (Val)J.Set(held_20, N.pause, ref S[86], (J.T(out Val t32, k_27("Escape")) ? t32 : k_27("KeyP"))));
_ = (J.T(out Val t33, J.Get(held_20, N.interact, ref S[87])) ? t33 : (Val)J.Set(held_20, N.interact, ref S[88], k_27("KeyF")));
_ = (J.T(out Val t34, J.Get(held_20, N.confirm, ref S[89])) ? t34 : (Val)J.Set(held_20, N.confirm, ref S[90], (J.T(out Val t35, k_27("Enter")) ? t35 : k_27("Space"))));
_ = (J.T(out Val t36, J.Get(held_20, N.back, ref S[91])) ? t36 : (Val)J.Set(held_20, N.back, ref S[92], k_27("Backspace")));
_ = (J.T(out Val t37, J.Get(held_20, N.map, ref S[93])) ? t37 : (Val)J.Set(held_20, N.map, ref S[94], (J.T(out Val t38, k_27("KeyM")) ? t38 : k_27("Tab"))));
_ = (J.T(out Val t39, J.Get(held_20, N.call, ref S[95])) ? t39 : (Val)J.Set(held_20, N.call, ref S[96], k_27("KeyR")));
_ = (J.T(out Val t40, J.Get(held_20, N.run, ref S[97])) ? t40 : (Val)J.Set(held_20, N.run, ref S[98], (J.T(out Val t41, k_27("ControlLeft")) ? t41 : k_27("KeyC"))));
_ = (J.T(out Val t42, J.Get(held_20, N.up, ref S[99])) ? t42 : (Val)J.Set(held_20, N.up, ref S[100], (J.T(out Val t43, k_27("ArrowUp")) ? t43 : k_27("KeyW"))));
_ = (J.T(out Val t44, J.Get(held_20, N.down, ref S[101])) ? t44 : (Val)J.Set(held_20, N.down, ref S[102], (J.T(out Val t45, k_27("ArrowDown")) ? t45 : k_27("KeyS"))));
double m_30 = Lib.Hypot(mx_21, my_22);
if ((m_30 > 1d)) { _ = (mx_21 = (mx_21 / m_30));
_ = (my_22 = (my_22 / m_30));
}
_ = J.Set(state_2, N.moveX, ref S[103], mx_21);
_ = J.Set(state_2, N.moveY, ref S[104], my_22);
_ = J.Set(state_2, N.lookX, ref S[105], (lx_23 * Math.Abs(lx_23)));
_ = J.Set(state_2, N.lookY, ref S[106], (ly_24 * Math.Abs(ly_24)));
_ = J.Set(state_2, N.anyPressed, ref S[107], false);
{ Arr t46 = J.It(ACTIONS_3); for (int it46 = 0; it46 < t46.n; it46++) { Val a_37 = t46.a[it46];
{ _ = J.SetK(J.Get(state_2, N.pressed, ref S[110]), a_37, (!!J.T(J.GetK(held_20, a_37)) && !J.T(J.GetK(J.Get(state_2, N._prev, ref S[109]), a_37))));
_ = J.SetK(J.Get(state_2, N.held, ref S[112]), a_37, !!J.T(J.GetK(held_20, a_37)));
_ = J.SetK(J.Get(state_2, N._prev, ref S[114]), a_37, !!J.T(J.GetK(held_20, a_37)));
if (J.T(J.GetK(J.Get(state_2, N.pressed, ref S[115]), a_37))) { _ = J.Set(state_2, N.anyPressed, ref S[116], true);
}
} } }
return state_2;
}
public static Val consumeMouse_7() { Val d_38 = J.A(J.Get(state_2, N.mouseDX, ref S[117]), J.Get(state_2, N.mouseDY, ref S[118]));
_ = J.Set(state_2, N.mouseDX, ref S[120], J.Set(state_2, N.mouseDY, ref S[119], 0d));
return d_38;
}
public static Val rumble_8(double strong_39, double weak_40, double ms_41) { Val pads_42 = (J.T(J.Get(Lib.g_navigator, N.getGamepads, ref S[121])) ? J.M(Lib.g_navigator, N.getGamepads, ref S[122]) : J.A());
{ Arr t51 = J.It(pads_42); for (int it51 = 0; it51 < t51.n; it51++) { Val p_43 = t51.a[it51];
{ if ((J.T(p_43) && J.T(J.Get(p_43, N.vibrationActuator, ref S[123])))) { try { _ = J.M(J.Get(p_43, N.vibrationActuator, ref S[124]), N.playEffect, ref S[125], "dual-rumble", J.O(L1, ms_41, strong_39, weak_40));
} catch (System.Exception e52) { Val e_44 = J.Caught(e52);
}
break;
}
} } }
return default(Val);
}
}
}
