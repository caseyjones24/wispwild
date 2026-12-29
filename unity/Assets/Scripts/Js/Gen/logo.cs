// Written by unity/tools/translate from src/logo.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_logo {
static readonly Site[] S = new Site[39];
public static string stem_1;
public static string I_2;
public static string L_3;
public static string D_4;
public static string P_5;
public static string S_6;
public static string CURL_7;
public static Val W_8;
public static Val WORD_9;
public static Val SPECKS_10;
public static double WIDE_11;
public static string IVORY_12;
static Arr kept162;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; stem_1 = default(string); I_2 = default(string); L_3 = default(string); D_4 = default(string); P_5 = default(string); S_6 = default(string); CURL_7 = default(string); W_8 = default(Val); WORD_9 = default(Val); SPECKS_10 = default(Val); WIDE_11 = default(double); IVORY_12 = default(string); }
public static void Init() { if (begun) return; begun = true;
Main();
}
static Val Main() { Val self = default(Val);
stem_1 = "V244C66,266 74,276 88,279V284H0V279C14,276 22,266 22,244V40C22,18 14,8 0,5Z";
I_2 = ("M0,0H88V5C74,8 66,18 66,40" + stem_1);
L_3 = "M0,0H88V5C74,8 66,18 66,40V252C66,267 71,272 86,272H112C150,272 170,254 183,214H188L180,284H0V279C14,276 22,266 22,244V40C22,18 14,8 0,5Z";
D_4 = "M0,0H108C204,0 256,56 256,140C256,228 200,284 104,284H0V279C14,276 22,266 22,244V40C22,18 14,8 0,5ZM66,32V252C66,267 71,272 86,272H104C170,272 208,226 208,142C208,62 172,12 104,12H88C72,12 66,17 66,32Z";
P_5 = ("M0,0H112C170,0 204,34 204,82C204,134 166,170 116,170C101,170 88,166 77,157C87,160 97,161 106,160C141,157 158,126 158,83C158,38 138,12 102,12H88C72,12 66,17 66,32" + stem_1);
S_6 = "M161,4L157,74H151C144,32 122,6 88,6C58,6 41,25 41,51C41,82 66,97 106,117C154,141 180,164 180,206C180,257 139,290 82,290C52,290 27,283 3,270L0,202H6C14,250 41,278 84,278C116,278 137,260 137,232C137,202 113,187 72,167C27,145 3,119 3,76C3,27 40,-6 91,-6C115,-6 131,-1 142,4C150,8 156,8 161,4Z";
CURL_7 = "M255,290L338,68C362,4 394,-72 452,-72C474,-72 490,-62 500,-46C484,-55 470,-58 456,-56C414,-50 389,4 364,70L281,268L272,290Z";
W_8 = J.A("M0,0H84V5C72,8 65,12 69.5,24L153,238L148,290H134L29,34C21,14 14,8 0,5Z", "M133,290L232,31C237,16 233,8 222,5V0H282V5C268,8 259,16 251,36L150,290Z", "M122,0H207V5C195,8 189,12 193.5,24L275.7,234.8L270,290H256L151,34C143,14 136,8 122,5Z", CURL_7);
WORD_9 = (Val)J.A0().AddAll(J.M(W_8, N.map, ref S[0], J.F1((_1, d_15) => J.A(d_15, 0d, 1.1d)))).Add(J.A(I_2, 434d, 1d)).Add(J.A(S_6, 556d, 1d)).Add(J.A(P_5, 768d, 1d)).AddAll(J.M(W_8, N.map, ref S[1], J.F1((_2, d_16) => J.A(d_16, 975d, 1d)))).Add(J.A(I_2, 1388d, 1d)).Add(J.A(L_3, 1514d, 1d)).Add(J.A(D_4, 1722d, 1d));
SPECKS_10 = J.A(J.A(516d, (-40d), 3.4d), J.A(532d, (-30d), 2d), J.A(540d, (-50d), 2.6d), J.A(560d, (-36d), 1.8d), J.A(577d, (-52d), 2.4d), J.A(600d, (-42d), 1.4d), J.A(622d, (-58d), 1.8d));
WIDE_11 = 1978d;
IVORY_12 = "#f1e8d6";
return default(Val);
}
public static Val trace_13(Val x_17, Val d_18) { Val px_19 = (Val)(0d);
Val py_20 = (Val)(0d);
_ = J.M(x_17, N.beginPath, ref S[2]);
{ Arr t1 = J.It(J.M(d_18, N.match, ref S[3], Lib.Regex("[MLHVCZ][^MLHVCZ]*", "g"))); for (int it1 = 0; it1 < t1.n; it1++) { Val m_21 = t1.a[it1];
{ Val c_22 = J.At(m_21, 0d);
Val n_23 = J.M(J.M(J.M(J.M(m_21, N.slice, ref S[4], 1d), N.split, ref S[5], Lib.Regex("[ ,]+", "")), N.filter, ref S[6], J.F1((_4, s_24) => (Val)(!J.Eq(s_24, (Val)(""))))), N.map, ref S[7], Lib.g_Number);
if (J.Eq(c_22, (Val)("Z"))) { _ = J.M(x_17, N.closePath, ref S[8]);
continue;
}
if (J.Eq(c_22, (Val)("H"))) { _ = (px_19 = J.At(n_23, 0d));
_ = J.M(x_17, N.lineTo, ref S[9], px_19, py_20);
} else if (J.Eq(c_22, (Val)("V"))) { _ = (py_20 = J.At(n_23, 0d));
_ = J.M(x_17, N.lineTo, ref S[10], px_19, py_20);
} else if (J.Eq(c_22, (Val)("C"))) { _ = J.M(x_17, N.bezierCurveTo, ref S[11], J.At(n_23, 0d), J.At(n_23, 1d), J.At(n_23, 2d), J.At(n_23, 3d), J.At(n_23, 4d), J.At(n_23, 5d));
_ = (px_19 = J.At(n_23, 4d));
_ = (py_20 = J.At(n_23, 5d));
} else { _ = (px_19 = J.At(n_23, 0d));
_ = (py_20 = J.At(n_23, 1d));
if (J.Eq(c_22, (Val)("M"))) { _ = J.M(x_17, N.moveTo, ref S[12], px_19, py_20);
} else { _ = J.M(x_17, N.lineTo, ref S[13], px_19, py_20);
}
}


} } }
return default(Val);
}
public static Val drawLogo_14(Val canvas_25) { Val x_26 = default(Val);
double k_28 = default(double);
double x0_29 = default(double);
double y0_30 = default(double);
x_26 = J.M(canvas_25, N.getContext, ref S[14], "2d");
Val w_27 = J.Get(canvas_25, N.width, ref S[15]);
k_28 = ((J.N(w_27) * 0.965d) / WIDE_11);
x0_29 = ((J.N(w_27) - (WIDE_11 * k_28)) / 2d);
y0_30 = (J.N(J.Get(canvas_25, N.height, ref S[16])) - (300d * k_28));
Val put_31(Val along_33, Val size_34) => J.M(x_26, N.setTransform, ref S[17], (k_28 * J.N(size_34)), 0d, 0d, (k_28 * J.N(size_34)), (x0_29 + (J.N(along_33) * k_28)), (y0_30 + ((284d * (1d - J.N(size_34))) * k_28)));
_ = J.Set(x_26, N.fillStyle, ref S[18], IVORY_12);
{ Arr t2 = J.It(WORD_9); for (int it2 = 0; it2 < t2.n; it2++) { Val d_35 = J.At(t2.a[it2], 0d);
Val along_36 = J.At(t2.a[it2], 1d);
Val size_37 = J.At(t2.a[it2], 2d);
{ _ = put_31(along_36, size_37);
_ = trace_13(x_26, d_35);
_ = J.M(x_26, N.fill, ref S[19]);
} } }
_ = put_31((Val)(0d), (Val)(1.1d));
Val lit_32(Val a_38) { Val g_39 = J.M(x_26, N.createLinearGradient, ref S[20], 300d, 190d, 500d, (-60d));
_ = J.M(g_39, N.addColorStop, ref S[21], 0d, "rgba(92,200,255,0)");
_ = J.M(g_39, N.addColorStop, ref S[22], 0.6d, string.Concat("rgba(111,208,255,", J.S((J.N(a_38) * 0.9d)), ")"));
_ = J.M(g_39, N.addColorStop, ref S[23], 1d, string.Concat("rgba(155,226,255,", J.S(a_38), ")"));
return g_39;
}
_ = J.Set(x_26, N.lineJoin, ref S[24], "round");
_ = trace_13(x_26, (Val)(CURL_7));
{ Arr t3 = (kept162 ??= J.It(J.A(J.A(44d, 0.05d), J.A(30d, 0.07d), J.A(18d, 0.09d), J.A(9d, 0.12d)))); for (int it3 = 0; it3 < t3.n; it3++) { Val wide_40 = J.At(t3.a[it3], 0d);
Val a_41 = J.At(t3.a[it3], 1d);
{ _ = J.Set(x_26, N.strokeStyle, ref S[25], lit_32(a_41));
_ = J.Set(x_26, N.lineWidth, ref S[26], wide_40);
_ = J.M(x_26, N.stroke, ref S[27]);
} } }
_ = J.Set(x_26, N.fillStyle, ref S[28], lit_32((Val)(1d)));
_ = J.M(x_26, N.fill, ref S[29]);
{ Arr t4 = J.It(SPECKS_10); for (int it4 = 0; it4 < t4.n; it4++) { Val sx_42 = J.At(t4.a[it4], 0d);
Val sy_43 = J.At(t4.a[it4], 1d);
Val r_44 = J.At(t4.a[it4], 2d);
{ _ = J.Set(x_26, N.fillStyle, ref S[30], "rgba(111,208,255,0.25)");
_ = J.M(x_26, N.beginPath, ref S[31]);
_ = J.M(x_26, N.arc, ref S[32], sx_42, sy_43, (J.N(r_44) * 2.6d), 0d, 6.2832d);
_ = J.M(x_26, N.fill, ref S[33]);
_ = J.Set(x_26, N.fillStyle, ref S[34], "#c4ecff");
_ = J.M(x_26, N.beginPath, ref S[35]);
_ = J.M(x_26, N.arc, ref S[36], sx_42, sy_43, r_44, 0d, 6.2832d);
_ = J.M(x_26, N.fill, ref S[37]);
} } }
_ = J.M(x_26, N.setTransform, ref S[38], 1d, 0d, 0d, 1d, 0d, 0d);
return default(Val);
}
}
}
