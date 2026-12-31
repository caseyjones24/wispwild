// Written by unity/tools/translate from src/cast.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_cast {
static readonly Site[] S = new Site[346];
static readonly Lit L0 = new Lit(N.cloth, N.skin, N.hair, N.leather, N.metal, N.glow);
static readonly Lit L1 = new Lit(N.t, N.l, N.l2, N.l3, N.b, N.b2, N.sole, N.p, N.s, N.g, N.book, N.pages, N.skin, N.hair, N.lip, N.mouth, N.d, N.d2, N.h, N.h2, N.t2, N.lens, N.glow, N.a, N.c);
static readonly Lit L2 = new Lit(N.a, N.v, N.s, N.sv);
static readonly Lit L3 = new Lit(N.sable, N.keeper, N.orrin, N.pip, N.s1026_, N.s1027_, N.s1028_, N.s1029_, N.s1030_, N.s1031_, N.s1032_, N.s1033_, N.s1034_, N.s1035_, N.s1036_, N.s1037_, N.s1038_, N.s1039_, N.s1040_, N.s1041_, N.s1042_, N.s1043_, N.s1044_, N.s1045_, N.s1046_, N.s1047_, N.ferro, N.brannoch, N.pell, N.marrow, N.tamsin, N.luma, N.sef, N.corra, N.quill, N.wenna, N.wendel, N.ivo, N.marlo, N.posy, N.pim, N.ottilie, N.hobb, N.bram, N.brook, N.hollis, N.aldo, N.tobin, N.coral, N.fennel, N.wynn, N.iris);
static readonly Lit L4 = new Lit(N.parts, N.pal, N.iris, N.lid, N.scale, N.staff);
static readonly Lit L5 = new Lit(N.a, N.c, N.g, N.skin, N.hair);
static readonly Lit L6 = new Lit(N.a, N.c, N.t, N.d, N.skin, N.hair);
static readonly Lit L7 = new Lit(N.iris, N.lid, N.scale, N.body);
static readonly Lit L8 = new Lit(N.a, N.c, N.t, N.d, N.skin, N.hair, N.g);
static readonly Lit L9 = new Lit(N.gold, N.iris, N.lid, N.scale);
static readonly Lit L10 = new Lit(N.a, N.d, N.d2, N.skin, N.hair, N.g, N.p);
static readonly Lit L11 = new Lit(N.gold, N.iris, N.scale, N.body);
static readonly Lit L12 = new Lit(N.a, N.d, N.d2, N.h, N.h2, N.skin, N.hair, N.p);
static readonly Lit L13 = new Lit(N.a, N.d, N.c, N.t, N.l2, N.skin, N.hair, N.p);
static readonly Lit L14 = new Lit(N.iris, N.lash, N.scale, N.body);
static readonly Lit L15 = new Lit(N.a, N.c, N.d, N.d2, N.h, N.t, N.skin, N.hair);
static readonly Lit L16 = new Lit(N.iris, N.lash, N.lid, N.scale, N.body);
static readonly Lit L17 = new Lit(N.a, N.c, N.t, N.skin, N.hair);
static readonly Lit L18 = new Lit(N.gold, N.iris, N.lid, N.scale, N.body);
static readonly Lit L19 = new Lit(N.a, N.c, N.t, N.d, N.d2, N.skin, N.hair);
static readonly Lit L20 = new Lit(N.iris, N.lash, N.lid, N.scale, N.body, N.staff);
static readonly Lit L21 = new Lit(N.a, N.c, N.d, N.t, N.d2, N.skin, N.hair);
static readonly Lit L22 = new Lit(N.a, N.h, N.d, N.d2, N.skin, N.hair, N.p);
static readonly Lit L23 = new Lit(N.a, N.d, N.c, N.skin, N.hair, N.p);
static readonly Lit L24 = new Lit(N.iris, N.scale, N.body);
static readonly Lit L25 = new Lit(N.a, N.c, N.d, N.d2, N.skin, N.hair);
static readonly Lit L26 = new Lit(N.a, N.h, N.d, N.c, N.skin, N.hair, N.p);
static readonly Lit L27 = new Lit(N.a, N.c, N.d, N.t, N.skin, N.hair);
static readonly Lit L28 = new Lit(N.a, N.c, N.d, N.h, N.h2, N.skin, N.hair);
static readonly Lit L29 = new Lit(N.a, N.d, N.d2, N.c, N.skin, N.hair, N.p);
static readonly Lit L30 = new Lit(N.a, N.c, N.h, N.d, N.t, N.skin, N.hair);
static readonly Lit L31 = new Lit(N.a, N.c, N.d, N.d2, N.skin, N.hair, N.p);
static readonly Lit L32 = new Lit(N.a, N.d, N.d2, N.lens, N.skin, N.hair, N.g);
static readonly Lit L33 = new Lit(N.gold, N.iris, N.lash, N.scale, N.body);
static readonly Lit L34 = new Lit(N.a, N.c, N.d, N.h, N.h2, N.skin, N.hair, N.g);
static readonly Lit L35 = new Lit(N.iris, N.lid, N.scale);
static readonly Lit L36 = new Lit(N.a, N.c, N.d, N.skin, N.hair, N.p);
static readonly Lit L37 = new Lit(N.a, N.h, N.d, N.skin, N.hair, N.l2);
static readonly Lit L38 = new Lit(N.a, N.d, N.d2, N.h, N.h2, N.t2, N.skin, N.hair, N.g);
static readonly Lit L39 = new Lit(N.a, N.c, N.h, N.t, N.skin, N.hair, N.g);
static readonly Lit L40 = new Lit(N.a, N.c, N.t, N.skin, N.hair, N.g);
static readonly Lit L41 = new Lit(N.iris, N.lash, N.scale);
static readonly Lit L42 = new Lit(N.a, N.c, N.d, N.skin, N.hair, N.t);
static readonly Lit L43 = new Lit(N.a, N.c, N.d, N.d2, N.t, N.skin, N.hair);
static readonly Lit L44 = new Lit(N.a, N.c, N.h, N.h2, N.skin, N.hair);
static readonly Lit L45 = new Lit(N.a, N.d, N.h, N.h2, N.skin, N.hair, N.g);
static readonly Lit L46 = new Lit(N.a, N.c, N.d, N.h, N.h2, N.t2, N.skin, N.hair);
static readonly Lit L47 = new Lit(N.a, N.h, N.h2, N.t2, N.l2, N.skin, N.hair, N.p);
static readonly Lit L48 = new Lit(N.a, N.d, N.d2, N.skin, N.hair, N.p, N.c);
static readonly Lit L49 = new Lit(N.a, N.h, N.d, N.d2, N.skin, N.hair);
static readonly Lit L50 = new Lit(N.a, N.c, N.h, N.h2, N.skin, N.hair, N.t);
static readonly Lit L51 = new Lit(N.a, N.c, N.skin, N.hair, N.p, N.l2);
static readonly Lit L52 = new Lit(N.a, N.c, N.d, N.h, N.skin, N.hair);
static readonly Lit L53 = new Lit(N.a, N.c, N.skin, N.hair, N.p);
static readonly Lit L54 = new Lit(N.a, N.h, N.d, N.skin, N.hair, N.t);
static readonly Lit L55 = new Lit(N.a, N.c, N.h, N.h2, N.d, N.skin, N.hair);
static readonly Lit L56 = new Lit(N.a, N.d, N.d2, N.lens, N.skin, N.hair);
static readonly Lit L57 = new Lit(N.skin, N.hair);
static readonly Lit L58 = new Lit(N.iris, N.lid, N.staff);
static readonly Lit L59 = new Lit(N.vertexColors, N.side);
static readonly Lit L60 = new Lit(N.color);
static readonly Lit L61 = new Lit(N.scene, N.animations);
static readonly Lit L62 = new Lit(N.vertexColors, N.roughness, N.metalness, N.envMap, N.envMapIntensity);
static readonly Lit L63 = new Lit(N.vertexColors);
static readonly Lit L64 = new Lit(N.value);
static readonly Lit L65 = new Lit(N.vertexColors, N.transparent, N.depthWrite, N.polygonOffset, N.polygonOffsetFactor);
static readonly Lit L66 = new Lit(N.uOpen, N.uGaze, N.uIris, N.uSkin, N.uLash, N.uLid);
public static Val BOOK_4;
public static Val FULL_5;
public static Val LITE_6;
public static Val RIG_7;
public static Val ENV_8;
public static Val BIND_9;
public static Val tmp_10;
public static Val q1_11;
public static Val e1_12;
public static Val book_14;
public static Val bodyMats_16;
public static string EYE_18;
public static Val MATK_20;
public static Val BASE_21;
public static readonly Cls Person_23 = new Cls("Person");
public static Val BOOK_K_29;
public static Val SK_30;
public static double NAVY_32;
public static Val LOOKS_34;
public static Val EVERYONE_35;
public static Val HEAD_37;
public static Val DRESS_38;
public static Val GOLD_39;
public static Val KIT_40;
public static Val man_41;
public static Val eye_42;
public static Val HERO_STAGES_43;
static Val bodyOf_28_c; public static Val bodyOf_28_v { get { if (!J.NN(bodyOf_28_c)) bodyOf_28_c = J.FN((_, v_) => bodyOf_28(v_)); return bodyOf_28_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; BOOK_4 = default(Val); FULL_5 = default(Val); LITE_6 = default(Val); RIG_7 = default(Val); ENV_8 = default(Val); BIND_9 = default(Val); tmp_10 = default(Val); q1_11 = default(Val); e1_12 = default(Val); book_14 = default(Val); bodyMats_16 = default(Val); EYE_18 = default(string); MATK_20 = default(Val); BASE_21 = default(Val); BOOK_K_29 = default(Val); SK_30 = default(Val); NAVY_32 = default(double); LOOKS_34 = default(Val); EVERYONE_35 = default(Val); HEAD_37 = default(Val); DRESS_38 = default(Val); GOLD_39 = default(Val); KIT_40 = default(Val); man_41 = default(Val); eye_42 = default(Val); HERO_STAGES_43 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_shaders.Init();
Main();
}
static Val Main() { Val self = default(Val);
BOOK_4 = Val.Null;
FULL_5 = Val.Null;
LITE_6 = Val.Null;
RIG_7 = Val.Null;
ENV_8 = Val.Null;
BIND_9 = Val.Null;
tmp_10 = (Val)new Three.Vector3();
q1_11 = (Val)new Three.Quaternion();
e1_12 = (Val)new Three.Euler();
book_14 = J.F1((_1, name_55) => Lib.Async(() => { Val buf_56 = Lib.Await(J.M(Lib.Await(Lib.fetch(Lib.New_URL(("../assets/cast/" + J.S(name_55)), J.Get(Lib.Meta, N.url, ref S[0])))), N.arrayBuffer, ref S[1]));
Val n_57 = J.M(Lib.New_DataView(buf_56), N.getUint32, ref S[2], 0d, true);
return (Val)J.O0().Spread(Lib.JSON_parse(J.M(Lib.New_TextDecoder(), N.decode, ref S[3], Lib.New_Uint8Array(buf_56, 4d, n_57)))).Put(N.buf, buf_56).Put(N.at, J.Add((Val)(4d), n_57));
}));
bodyMats_16 = Lib.New_Map();
EYE_18 = "{\n  vec2 uv = (vColor.rg - 0.5) * 2.0; float sd = vColor.b * 2.0 - 1.0; // sd: 1 his left eye, -1 his right\n  float px = max(fwidth(uv.x), fwidth(uv.y)) * 1.2 + 0.006; vec2 p = uv - vec2(0.0, -0.03);\n  float ball = length(p / vec2(0.66, 0.74)), top = 0.74 * sqrt(max(0.0, 1.0 - p.x * p.x / 0.4356));\n  float lidY = mix(-0.30 - 0.18 * (1.0 - p.x * p.x), min(top, uLid.x + 0.10 * (1.0 - 2.2 * p.x * p.x) + uLid.z * p.x * sd), uOpen), lowY = max(-top, -uLid.y - 0.14 * (1.0 - 2.4 * p.x * p.x)  * -1.0 - 0.14);\n  lowY = min(lowY, lidY); float inB = 1.0 - smoothstep(1.0 - px, 1.0 + px, ball);\n  vec2 q = p - vec2(0.02, 0.05) - uGaze; float ir = length(q / vec2(0.46, 0.57));\n  vec3 c = vec3(1.0, 0.975, 0.94) * mix(1.0, 0.70, smoothstep(lidY - 0.42, lidY + 0.02, p.y)); vec3 iris = mix(uIris * 0.72, uIris * 1.9 + 0.06, smoothstep(0.25, -0.5, q.y) * (1.0 - ir * 0.5));\n  c = mix(c, uIris * 0.22, 1.0 - smoothstep(1.0 - px * 2.0, 1.0 + px * 2.0, ir)); c = mix(c, iris, 1.0 - smoothstep(0.86 - px * 2.0, 0.86 + px * 2.0, ir));\n  c = mix(c, vec3(0.012, 0.006, 0.005), 1.0 - smoothstep(0.50 - px * 2.0, 0.50 + px * 2.0, ir));\n  c = mix(c, vec3(1.0), 1.0 - smoothstep(1.0 - px * 6.0, 1.0 + px * 6.0, length((q - vec2(0.15, 0.25)) / vec2(0.155, 0.185)))); c = mix(c, vec3(1.0, 0.95, 0.85), 0.85 * (1.0 - smoothstep(1.0 - px * 9.0, 1.0 + px * 9.0, length((q - vec2(-0.13, -0.25)) / vec2(0.075, 0.09)))));\n  float lid = smoothstep(lidY - px, lidY + px, p.y), low = 1.0 - smoothstep(lowY - px, lowY + px, p.y); c = mix(c, uSkin * 0.86, max(lid, low));\n  float wd = (0.030 + 0.050 * pow(max(0.0001, 1.0 - p.x * p.x / 0.49), 0.7)), line = (1.0 - smoothstep(wd - px, wd + px, abs(p.y - lidY - 0.02))) * (1.0 - smoothstep(0.66, 0.70, abs(p.x)));\n  float under = (1.0 - smoothstep(0.012, 0.012 + px * 1.5, abs(p.y - lowY))) * inB * 0.55; float a = inB; c = mix(c, uSkin * vec3(0.52, 0.32, 0.30), under);\n  if (uLash > 0.5) { vec2 o = vec2(p.x * sd, p.y - lidY); for (int i = 0; i < 2; i++) { float k = float(i); vec2 a0 = vec2(0.50 + 0.10 * k, -0.02 - 0.10 * k), b0 = a0 + vec2(0.20, 0.17 - 0.07 * k); vec2 pa = o - a0, ba = b0 - a0; float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0); line = max(line, 1.0 - smoothstep(0.034 * (1.0 - h) - px * 0.5, 0.034 * (1.0 - h) + px, length(pa - ba * h))); } }\n  c = mix(c, vec3(0.034, 0.012, 0.007), line); a = max(a, line); if (a < 0.02) discard; diffuseColor = vec4(c, a); }";
MATK_20 = J.O(L0, 0d, 0d, 0d, 0.06d, 0.5d, 1d);
BASE_21 = J.O(L1, 14263361d, 7028514d, 10248755d, 12623984d, 9065776d, 11565638d, 4138518d, 6965811d, 15523000d, 9394736d, 9187114d, 15786687d, 15908244d, 7618589d, 12083278d, 4856344d, 9073232d, 8018504d, 14203000d, 9062970d, 15260864d, 10148072d, 16777215d, 2908838d, 1325162d);
Person_23.Setup(default(Val));
Person_23.ctor = (Fn)J.F2(Person_23_ctor).o;
Person_23.Method(N.wear, J.F1(Person_23_wear));
Person_23.Method(N.update, J.F3(Person_23_update));
Person_23.Method(N.setGlow, J.F1(Person_23_setGlow));
BOOK_K_29 = Lib.New_Set(J.A("hem", "placket", "apron", "pocket", "vest", "strap"));
SK_30 = J.A(16173218d, 15908244d, 14260586d, 12088390d, 9065008d, 6962212d);
NAVY_32 = 1325162d;
LOOKS_34 = J.O(L3, J.F0((_17) => J.O(L4, J.M(J.A("robe", "hem", "placket", "belt", "buckle", "pouch", "flap", "stud", "boot", "sole", "sleeve", "sleeveband", "shirt", "glove", "glovecuff", "mantle", "mantleband", "cloak", "cloakband", "face", "brow", "moustache", "beard", "lip", "mouth", "hood", "hoodrim", "eyes"), N.map, ref S[218], J.F1((_18, n_184) => (Val)(("s." + J.S(n_184))))), J.O(L5, 11831884d, 3107654d, 7293488d, 15380874d, 15130834d), 8018474d, J.A(0.4d, 0.3d, (-0.1d)), 0.93d, 7162416d)), J.F0((_19) => P_31("gown", "o", J.A("beard", "moustache", "hair_ring", "mantle", "mantleband", "cloak", "cloakband"), J.O(L6, 14208960d, 15525076d, 13153418d, 12102808d, J.At(SK_30, 1d), 16052458d), J.O(L7, 9075376d, J.A(0.4d, 0.34d, (-0.14d)), 0.86d, J.A("hem")))), J.F0((_20) => P_31("mid", "l", J.A("moustache", "beard", "fringe", "hood", "hoodrim", "mantle", "mantleband", "cloak", "cloakband", "pack", "packflap", "roll"), J.O(L8, 9067066d, 11031850d, 14725200d, 5929610d, J.At(SK_30, 2d), 5918792d, 5913124d), J.O(L9, true, 3828314d, J.A(0.46d, 0.44d, (-0.06d)), 0.9d))), J.F0((_21) => P_31("slim", "m", J.A("hair_short", "goggles", "lens", "strapg", "pouch", "flap"), J.O(L10, 14721088d, 8014378d, 10117688d, J.At(SK_30, 1d), 13138484d, 8014378d, 4872826d), J.O(L11, true, 3832394d, 0.76d, J.A("apron", "pocket")))), J.F0((_22) => P_31("big", "m", J.A("walrus", "hair_short_u", "hat_straw", "hatband"), J.O(L12, 8036426d, 9071170d, 6966832d, 14860408d, 4880954d, J.At(SK_30, 2d), 10115626d, 5917236d), J.O(L7, 4876842d, J.A(0.46d, 0.42d, 0d), 0.86d, J.A("apron", "pocket")))), J.F0((_23) => P_31("slim", "f", J.A("hair_pony", "bag", "bagflap", "scarf", "scarftail"), J.O(L13, 4163272d, 15245370d, 2380938d, 15784096d, 11037240d, J.At(SK_30, 3d), 3809304d, 3820138d), J.O(L14, 5913112d, 1d, 0.8d, J.A("vest", "strap")))), J.F0((_24) => P_31("gown", "f", J.A("hair_bun", "kerchief", "mantle", "mantleband", "scarf"), J.O(L15, 12077114d, 15787208d, 15251530d, 15787208d, 4156042d, 4156042d, J.At(SK_30, 3d), 14999770d), J.O(L16, 4863008d, 1d, J.A(0.42d, 0.4d, (-0.1d)), 0.74d, J.A("apron", "pocket")))), J.F0((_25) => P_31("gown", "o", J.M(J.A("hair_ring", "beard", "moustache", "specs", "mantle", "mantleband", "book"), N.filter, ref S[219], J.F1((_26, n_185) => (Val)(!J.Eq(n_185, (Val)("book"))))), J.O(L17, 8020656d, 5521546d, 13154536d, J.At(SK_30, 0d), 13683912d), J.O(L18, true, 4872826d, J.A(0.44d, 0.4d, (-0.08d)), 0.84d, J.A("hem", "placket")))), J.F0((_27) => P_31("gown", "f", J.A("hair_bob", "cloak", "cloakband", "mantle", "mantleband", "scarf"), J.O(L19, 7238784d, 5659754d, 9080732d, 12106952d, 10133680d, J.At(SK_30, 1d), 4864564d), J.O(L20, 5929610d, 1d, J.A(0.46d, 0.42d, 0.02d), 0.92d, J.A("hem"), 4867664d))), J.F0((_28) => J.M(LOOKS_34, N.ferro, ref S[220])), J.F0((_29) => J.M(LOOKS_34, N.orrin, ref S[221])), J.F0((_30) => P_31("gown", "f", J.A("hair_bun", "mantle", "mantleband", "scarf"), J.O(L21, 8018538d, 4876922d, 15261904d, 13150328d, 12100746d, J.At(SK_30, 3d), 15263978d), J.O(L16, 5917242d, 1d, J.A(0.5d, 0.46d, 0.04d), 0.8d, J.A("apron", "pocket")))), J.F0((_31) => P_31("gown", "f", J.A("hair_bun", "mantle", "mantleband", "scarf"), J.O(L21, 5925450d, 13129274d, 15259832d, 14725200d, 13153418d, J.At(SK_30, 1d), 13159632d), J.O(L16, 4876922d, 1d, J.A(0.48d, 0.42d, 0.06d), 0.86d, J.A("apron", "pocket")))), J.F0((_32) => P_31("big", "m", J.A("moustache", "hair_short_u", "kerchief"), J.O(L22, 15788248d, 14178362d, 14178362d, 12077098d, J.At(SK_30, 4d), 2891290d, 6969930d), J.O(L7, 4861976d, J.A(0.42d, 0.4d, (-0.04d)), 0.9d, J.A("apron", "pocket")))), J.F0((_33) => P_31("slim", "m", J.A("hair_curly", "scarf", "scarftail"), J.O(L23, 14190122d, 4158120d, 8016948d, J.At(SK_30, 2d), 12083242d, 5925450d), J.O(L24, 4880954d, 0.58d, J.A("strap")))), J.F0((_34) => P_31("big", "l", J.A("hat_straw", "hatband", "goatee", "hair_short_u"), J.O(L12, 9083568d, 8018490d, 5915696d, 14729328d, 13129274d, J.At(SK_30, 3d), 5917242d, 4872810d), J.O(L7, 5917226d, J.A(0.4d, 0.36d, (-0.12d)), 0.88d, J.A("strap")))), J.F0((_35) => P_31("gown", "f", J.A("hair_ring", "specs", "mantle", "scarf"), J.O(L25, 10115706d, 15255728d, 6982282d, 15786184d, J.At(SK_30, 0d), 15789288d), J.O(L16, 5929578d, 1d, J.A(0.42d, 0.38d, (-0.12d)), 0.74d, J.A("apron")))), J.F0((_36) => P_31("mid", "f", J.A("hair_bun", "scarf", "cloak"), J.O(L25, 4151930d, 3097696d, 15777872d, 13148224d, J.At(SK_30, 4d), 10130072d), J.O(L16, 4876906d, 1d, J.A(0.46d, 0.42d, 0.04d), 0.9d, J.A("pocket")))), J.F0((_37) => P_31("big", "l", J.A("beard", "moustache", "kerchief", "hair_short_u"), J.O(L22, 14207136d, 3111552d, 8016948d, 5914672d, J.At(SK_30, 2d), 13132842d, 4868698d), J.O(L7, 4880986d, J.A(0.42d, 0.38d, (-0.08d)), 0.92d, J.A("apron", "pocket")))), J.F0((_38) => P_31("slim", "f", J.A("hair_curly", "kerchief", "scarf"), J.O(L26, 14725178d, 13130298d, 5933736d, 15788248d, J.At(SK_30, 4d), 2759704d, 4876922d), J.O(L14, 5913120d, 1d, 0.6d, J.A("strap")))), J.F0((_39) => P_31("gown", "o", J.A("hair_ring", "beard", "moustache", "mantle", "mantleband", "scarf"), J.O(L27, 9075274d, 5925434d, 14207120d, 15259808d, J.At(SK_30, 2d), 15262940d), J.O(L7, 6978122d, J.A(0.5d, 0.46d, 0.02d), 0.84d, J.A("hem")))), J.F0((_40) => P_31("slim", "m", J.A("hair_short_u", "scarf", "scarftail"), J.O(L23, 5937872d, 15226938d, 8016948d, J.At(SK_30, 3d), 3810332d, 9071178d), J.O(L24, 5913120d, 0.6d, J.A("strap")))), J.F0((_41) => P_31("mid", "f", J.A("hat_straw", "hatband", "hair_bun", "scarf"), J.O(L28, 5929546d, 13150296d, 12081786d, 14205048d, 5929546d, J.At(SK_30, 4d), 5913130d), J.O(L16, 4880970d, 1d, J.A(0.42d, 0.38d, (-0.08d)), 0.88d, J.A("apron", "pocket")))), J.F0((_42) => P_31("mid", "m", J.A("moustache", "specs", "hair_short_u", "scarf"), J.O(L29, 3820170d, 13148224d, 9071146d, 2765920d, J.At(SK_30, 1d), 9076872d, 3816010d), J.O(L18, true, 4872810d, J.A(0.42d, 0.38d, (-0.1d)), 0.86d, J.A("strap", "pocket")))), J.F0((_43) => P_31("gown", "f", J.A("hair_ring", "kerchief", "mantle", "mantleband"), J.O(L30, 6965882d, 14203080d, 15255648d, 9067162d, 15255648d, J.At(SK_30, 4d), 14210264d), J.O(L16, 4864554d, 1d, J.A(0.46d, 0.4d, (-0.04d)), 0.76d, J.A("apron")))), J.F0((_44) => P_31("slim", "f", J.A("hair_curly", "scarf", "scarftail", "cloak"), J.O(L31, 5929562d, 13129274d, 14725200d, 12094010d, J.At(SK_30, 1d), 11028522d, 6969930d), J.O(L16, 4876922d, 1d, J.A(0.44d, 0.4d, 0.02d), 0.8d, J.A("strap")))), J.F0((_45) => P_31("mid", "f", J.A("hair_bun", "goggles", "lens", "strapg"), J.O(L32, 13130292d, 6963248d, 5517343d, 15773792d, J.At(SK_30, 3d), 2759708d, 5913128d), J.O(L33, true, 8013848d, 1d, 0.84d, J.A("apron", "pocket")))), J.F0((_46) => P_31("big", "o", J.A("beard", "moustache", "hat_fur", "furband", "scarf", "cloak"), J.O(L34, 5929624d, 6967872d, 11029050d, 8018500d, 14207152d, J.At(SK_30, 0d), 9062952d, 8018496d), J.O(L35, 3828362d, J.A(0.46d, 0.44d, 0.04d), 0.92d))), J.F0((_47) => P_31("slim", "l", J.A("hair_ring", "moustache", "specs", "pouch", "flap"), J.O(L36, 11569722d, 5925450d, 8010292d, J.At(SK_30, 1d), 13155502d, 5917242d), J.O(L18, true, 5925434d, J.A(0.5d, 0.44d, (-0.06d)), 0.8d, J.A("vest")))), J.F0((_48) => P_31("mid", "o", J.A("hair_short_u", "goatee", "kerchief", "scarf", "bag", "bagflap"), J.O(L37, 4165776d, 14182986d, 15786176d, J.At(SK_30, 3d), 13156532d, 9071176d), J.O(L7, 4881018d, J.A(0.44d, 0.4d, (-0.04d)), 0.86d, J.A("strap")))), J.F0((_49) => P_31("gown", "f", J.A("hair_braids_u", "braidties", "hat_straw", "hatband"), J.O(L38, 5939274d, 15787204d, 14715552d, 15255680d, 14715552d, 14715552d, J.At(SK_30, 0d), 13131818d, 15787204d), J.O(L14, 3832378d, 1d, 0.8d, J.A("apron", "pocket")))), J.F0((_50) => P_31("gown", "f", J.M(J.A("hair_bob", "mantle", "mantleband", "cloak", "cloakband", "collar_"), N.filter, ref S[222], J.F1((_51, n_186) => (Val)(!J.Eq(n_186, (Val)("collar_"))))), J.O(L17, 8029388d, 3818632d, 15788224d, J.At(SK_30, 0d), 13685994d), J.O(L33, true, 5925568d, 1d, 0.82d, J.A("hem")))), J.F0((_52) => P_31("gown", "l", J.A("moustache", "goatee", "turban", "mantle", "mantleband"), J.O(L39, 15127204d, 12084538d, 15786688d, 3836554d, J.At(SK_30, 4d), 2759702d, J.At(SK_30, 4d)), J.O(L7, 4860946d, J.A(0.48d, 0.46d, 0.02d), 0.88d, J.A("hem")))), J.F0((_53) => P_31("gown", "f", J.A("hair_bob", "hood", "hoodrim", "mantle", "cloak"), J.O(L40, 9086140d, 15251514d, 13144618d, J.At(SK_30, 2d), 4863024d, 15251514d), J.O(L41, 4876938d, 1d, 0.82d))), J.F0((_54) => P_31("mid", "o", J.A("hair_ring", "specs", "walrus", "ruff"), J.O(L42, 9071162d, 4864602d, 16051416d, J.At(SK_30, 1d), 11049612d, 14263361d), J.O(L18, true, 5917226d, J.A(0.42d, 0.42d, 0d), 0.82d, J.A("vest", "placket")))), J.F0((_55) => P_31("gown", "f", J.A("hair_bun", "mantle", "mantleband"), J.O(L43, 9073848d, 15260908d, 15788272d, 12100816d, 10143904d, J.At(SK_30, 4d), 5917252d), J.O(L14, 4863008d, 1d, 0.82d, J.A("apron")))), J.F0((_56) => P_31("gown", "o", J.A("hair_ring", "beard", "moustache", "hat_straw", "hatband", "mantle"), J.O(L44, 10127460d, 15788248d, 13150312d, 6965812d, J.At(SK_30, 1d), 15789284d), J.O(L35, 5929610d, J.A(0.4d, 0.36d, (-0.1d)), 0.86d))), J.F0((_57) => P_31("big", "m", J.A("hat_fur", "furband", "moustache", "scarf", "scarftail"), J.O(L45, 4158152d, 15265012d, 3820154d, 15789284d, J.At(SK_30, 0d), 14198872d, 6965812d), J.O(L7, 3832496d, J.A(0.54d, 0.46d, 0d), 0.9d, J.A("vest")))), J.F0((_58) => P_31("mid", "l", J.A("hair_short_u", "moustache", "goatee", "hat_top", "topband", "feather", "ruff", "cloak", "cloakband"), J.O(L46, 13122116d, 4857936d, 16182488d, 3808320d, 13122116d, 15777856d, J.At(SK_30, 2d), 2364952d), J.O(L18, true, 6961690d, J.A(0.5d, 0.5d, 0.1d), 0.88d, J.A("vest", "hem")))), J.F0((_59) => P_31("slim", "f", J.A("hair_braids_u", "braidties", "hat_cap", "capband", "badge", "bag", "bagflap"), J.O(L47, 14180426d, 3824266d, 2374752d, 15781984d, 12089920d, J.At(SK_30, 1d), 14723144d, 3824266d), J.O(L33, true, 3832496d, 1d, 0.74d, J.A("strap")))), J.F0((_60) => P_31("slim", "m", J.A("hair_curly", "pouch", "flap"), J.O(L48, 5937748d, 9067060d, 6964264d, J.At(SK_30, 4d), 2890776d, 6969924d, 12089914d), J.O(L24, 5911572d, 0.78d, J.A("vest", "strap")))), J.F0((_61) => P_31("gown", "f", J.A("hair_up_u", "kerchief", "scarf"), J.O(L49, 12085844d, 15785152d, 15259840d, 13146744d, J.At(SK_30, 1d), 11051164d), J.O(L16, 5917242d, 1d, J.A(0.46d, 0.38d, (-0.08d)), 0.84d, J.A("apron", "pocket")))), J.F0((_62) => P_31("big", "m", J.A("beard", "moustache", "hair_short", "strapg", "goggles", "lens"), J.O(L32, 5925514d, 5913126d, 4466714d, 4872810d, J.At(SK_30, 3d), 2892834d, 4861984d), J.O(L18, true, 4861976d, J.A(0.48d, 0.46d, 0.06d), 0.94d, J.A("apron", "pocket")))), J.F0((_63) => P_31("mid", "m", J.A("hat_cap", "capband", "badge", "moustache", "hair_short_u"), J.O(L50, 4872810d, 8007476d, 8007476d, 2892848d, J.At(SK_30, 4d), 3811876d, 14725200d), J.O(L11, true, 4860948d, 0.84d, J.A("vest", "placket")))), J.F0((_64) => P_31("slim", "f", J.A("hair_curly", "mantle", "bag", "bagflap"), J.O(L51, 6984804d, 14207140d, J.At(SK_30, 5d), 2759706d, 8020552d, 10119744d), J.O(L14, 4860948d, 1d, 0.8d, J.A("strap")))), J.F0((_65) => P_31("mid", "m", J.A("hat_straw", "hatband", "veil", "goatee", "hair_short_u"), J.O(L45, 15785120d, 16183000d, 14727258d, 3812388d, J.At(SK_30, 1d), 9067056d, 15787204d), J.O(L35, 8018458d, J.A(0.44d, 0.44d, 0d), 0.84d))), J.F0((_66) => P_31("mid", "o", J.A("hair_ring", "walrus", "scarf", "scarftail", "hat_cap"), J.O(L52, 9067064d, 5929540d, 13124666d, 6978122d, J.At(SK_30, 1d), 15789282d), J.O(L7, 5925434d, J.A(0.38d, 0.36d, (-0.12d)), 0.8d, J.A("vest")))), J.F0((_67) => P_31("big", "l", J.A("hair_ring", "walrus"), J.O(L53, 14205072d, 8018490d, J.At(SK_30, 2d), 12089916d, 5925450d), J.O(L7, 4872746d, J.A(0.48d, 0.4d, (-0.04d)), 0.86d, J.A("vest", "strap")))), J.F0((_68) => P_31("gown", "f", J.A("hair_pony_u", "kerchief", "scarf"), J.O(L54, 3119784d, 15764074d, 16177344d, J.At(SK_30, 3d), 5909540d, 16177344d), J.O(L14, 2783866d, 1d, 0.8d, J.A("hem", "placket")))), J.F0((_69) => P_31("gown", "f", J.A("hair_bob", "hat_cap2", "spots", "mantle"), J.O(L55, 9067168d, 15259840d, 14174788d, 16445664d, 15259840d, J.At(SK_30, 1d), 8014384d), J.O(L14, 6965898d, 1d, 0.76d, J.A("apron", "pocket")))), J.F0((_70) => P_31("mid", "l", J.A("hood", "hoodrim", "fringe", "mantle", "mantleband", "goatee"), J.O(L17, 9089184d, 4160104d, 14729328d, J.At(SK_30, 4d), 3811878d), J.O(L11, true, 4861976d, 0.84d, J.A("hem")))), J.F0((_71) => P_31("gown", "f", J.A("hair_up", "goggles", "lens", "strapg", "scarf"), J.O(L56, 10123472d, 15778008d, 13168872d, 15245536d, J.At(SK_30, 2d), 4861008d), J.O(L33, true, 8014512d, 1d, 0.8d, J.A("apron", "pocket")))));
EVERYONE_35 = Lib.Object_keys(LOOKS_34);
HEAD_37 = H_36(new Val[] { "face", "brow", "moustache", "beard", "lip", "mouth", "eyes" });
DRESS_38 = H_36(new Val[] { "robe", "legs", "boot", "sole", "cuff", "sleeve", "shirt", "glove", "mantle" });
GOLD_39 = H_36(new Val[] { "hem", "sleeveband", "mantleband", "placket" });
KIT_40 = H_36(new Val[] { "belt", "buckle", "pouch", "flap", "stud", "book", "pages", "bookg" });
man_41 = J.O(L57, 15908244d, 7618589d);
eye_42 = J.O(L58, 7753758d, J.A(0.6d, 0.56d, 0d), 9067060d);
HERO_STAGES_43 = J.A((Val)J.O0().Put(N.name, "Hedge Mage").Put(N.text, "").Put(N.parts, (Val)J.A0().AddAll(HEAD_37).Add("hair_short").Add("ears").AddAll(DRESS_38).AddAll(H_36(new Val[] { "rope", "patch1", "patch2", "pouch", "flap" }))).Put(N.pal, (Val)J.O0().Spread(man_41).Put(N.a, 6255750d).Put(N.c, 4610156d).Put(N.d, 10123856d).Put(N.d2, 8018504d).Put(N.g, 9069632d)).Put(N.gold, false).Put(N.flame, 0.75d).Spread(eye_42), (Val)J.O0().Put(N.name, "Road Mage").Put(N.text, "A robe with no patches, a spell book, and a pack for the road").Put(N.parts, (Val)J.A0().AddAll(HEAD_37).Add("hair_short").Add("ears").AddAll(DRESS_38).AddAll(H_36(new Val[] { "hem", "sleeveband", "mantleband", "belt", "buckle", "pouch", "flap", "book", "pages" })).Add("pack").Add("packflap").Add("roll")).Put(N.pal, (Val)J.O0().Spread(man_41).Put(N.a, 3832496d).Put(N.c, 2382470d).Put(N.t, 15127204d).Put(N.d, 13132858d).Put(N.l2, 11038780d).Put(N.l, 8014376d)).Put(N.gold, false).Put(N.flame, 0.95d).Put(N.tier, 1d).Spread(eye_42), (Val)J.O0().Put(N.name, "Wisp Mage").Put(N.text, "Midnight blue, gold trim, and a flame on your cloak").Put(N.parts, (Val)J.A0().AddAll(HEAD_37).Add("hair_short").Add("ears").AddAll(DRESS_38).AddAll(GOLD_39).AddAll(KIT_40).AddAll(H_36(new Val[] { "cloak", "cloakband", "signF", "glovecuff" }))).Put(N.pal, (Val)J.O0().Spread(man_41).Put(N.a, 2908838d).Put(N.c, NAVY_32)).Put(N.flame, 1.15d).Put(N.tier, 2d).Spread(eye_42), (Val)J.O0().Put(N.name, "Isle Mage").Put(N.text, "A cloak cut like the sea, golden bracers, and a gem that burns with your wisp").Put(N.parts, (Val)J.A0().AddAll(HEAD_37).Add("hair_short").Add("ears").AddAll(DRESS_38).AddAll(GOLD_39).AddAll(KIT_40).AddAll(H_36(new Val[] { "cloakW", "bandW", "signW", "gemset", "gem", "bracer" }))).Put(N.pal, (Val)J.O0().Spread(man_41).Put(N.a, 2775728d).Put(N.c, 1006194d).Put(N.c2, 1006194d)).Put(N.flame, 1.35d).Put(N.tier, 3d).Spread(eye_42), (Val)J.O0().Put(N.name, "Star Mage").Put(N.text, "The night sky on your back, and gold on your shoulders").Put(N.parts, (Val)J.A0().AddAll(HEAD_37).Add("hair_short").Add("ears").AddAll(DRESS_38).AddAll(GOLD_39).AddAll(KIT_40).AddAll(H_36(new Val[] { "cloakT", "bandT", "signM", "stars", "gemset", "gem", "bracer", "pauldron", "pauldrim" }))).Put(N.pal, (Val)J.O0().Spread(man_41).Put(N.a, 4868792d).Put(N.c, 2760554d).Put(N.c2, 2760554d).Put(N.t, 15250760d)).Put(N.flame, 1.6d).Put(N.tier, 4d).Spread(eye_42), (Val)J.O0().Put(N.name, "Sun Mage").Put(N.text, "You lit it again").Put(N.parts, (Val)J.A0().AddAll(HEAD_37).Add("hair_short").Add("ears").AddAll(DRESS_38).AddAll(GOLD_39).AddAll(KIT_40).AddAll(H_36(new Val[] { "cloakU", "bandU", "signS", "collar", "collarband", "gemset", "gem", "bracer", "pauldron", "pauldrim" }))).Put(N.pal, (Val)J.O0().Spread(man_41).Put(N.a, 2379932d).Put(N.c, 16181968d).Put(N.c2, 16181968d).Put(N.t, 16039754d).Put(N.g, 15786172d).Put(N.b, 11565638d)).Put(N.flame, 1.9d).Put(N.tier, 5d).Spread(eye_42));
return default(Val);
}
public static Val Person_23_ctor(Val self, Val look_118, Val p2_1) { Val t1 = J.Def(p2_1) ? p2_1 : (Val)J.O0();
Val t2 = J.Get(t1, N.lit, ref S[4]);
if (!J.Def(t2)) t2 = (Val)(true);
Val lit_119 = t2;
Val t3 = J.Get(t1, N.rig, ref S[5]);
if (!J.Def(t3)) t3 = Val.Null;
Val rig_120 = t3;
Val kill_121 = default(Val);
Val src_122 = default(Val);
Val bones_123 = default(Val);
Val inv_124 = default(Val);
_ = J.Set(self, N.lit, ref S[6], lit_119);
_ = J.Set(self, N.scene, ref S[8], (J.T(out Val t4, rig_120) ? t4 : Three.clone(J.Get(RIG_7, N.scene, ref S[7]))));
_ = J.Set(self, N.b, ref S[9], (Val)J.O0());
kill_121 = J.A();
src_122 = Val.Null;
_ = J.M(J.Get(self, N.scene, ref S[10]), N.traverse, ref S[11], J.F1((_3, o_127) => { if (J.T(J.Get(o_127, N.isBone, ref S[12]))) { _ = J.SetK(J.Get(self, N.b, ref S[15]), J.Get(o_127, N.name, ref S[14]), o_127);
}
if ((J.T(J.Get(o_127, N.isSkinnedMesh, ref S[16])) && !J.T(src_122))) { _ = (src_122 = o_127);
}
if (J.T(J.Get(o_127, N.isMesh, ref S[17]))) { _ = J.M(kill_121, N.push, ref S[18], o_127);
}
return default(Val);
}));
if (!J.T(BIND_9)) { _ = (BIND_9 = J.M(J.Get(J.Get(src_122, N.skeleton, ref S[19]), N.boneInverses, ref S[20]), N.map, ref S[21], J.F1((_4, m_128) => J.M(m_128, N.clone, ref S[22]))));
}
bones_123 = J.M(J.Get(J.Get(src_122, N.skeleton, ref S[23]), N.bones, ref S[24]), N.slice, ref S[25]);
inv_124 = J.M(BIND_9, N.map, ref S[26], J.F1((_5, m_129) => J.M(m_129, N.clone, ref S[27])));
Val par_125 = J.Get(src_122, N.parent, ref S[28]);
Val add_126(string name_130, Val p_131, double x_132, double y_133, double z_134) { Val b_135 = (Val)new Three.Bone();
_ = J.Set(b_135, N.name, ref S[29], name_130);
Val w_136 = (Val)new Three.Vector3(x_132, y_133, z_134);
Val pi_137 = J.Get(J.Get(p_131, N.userData, ref S[30]), N.inv, ref S[31]);
_ = J.M(J.M(J.Get(b_135, N.position, ref S[32]), N.copy, ref S[33], w_136), N.applyMatrix4, ref S[34], pi_137);
Val pq_138 = J.M((Val)new Three.Quaternion(), N.setFromRotationMatrix, ref S[35], pi_137);
_ = J.M(J.Get(b_135, N.quaternion, ref S[36]), N.copy, ref S[37], pq_138);
_ = J.Set(J.Get(b_135, N.userData, ref S[40]), N.rest, ref S[41], J.M(pq_138, N.clone, ref S[39]));
_ = J.Set(J.Get(b_135, N.userData, ref S[44]), N.inv, ref S[45], J.M((Val)new Three.Matrix4(), N.makeTranslation, ref S[43], (-x_132), (-y_133), (-z_134)));
_ = J.M(p_131, N.add, ref S[46], b_135);
_ = J.M(bones_123, N.push, ref S[47], b_135);
_ = J.M(inv_124, N.push, ref S[48], J.Get(J.Get(b_135, N.userData, ref S[49]), N.inv, ref S[50]));
_ = J.SetK(J.Get(self, N.b, ref S[52]), name_130, b_135);
return b_135;
}
_ = J.M(bones_123, N.forEach, ref S[53], J.F2((_7, b_139, i_140) => { _ = J.Set(J.Get(b_139, N.userData, ref S[55]), N.inv, ref S[56], J.GetK(inv_124, i_140));
return default(Val);
}));
_ = add_126("cape", J.Get(J.Get(self, N.b, ref S[57]), N.chest, ref S[58]), 0d, 1.06d, (-0.24d));
_ = add_126("cape2", J.Get(J.Get(self, N.b, ref S[59]), N.cape, ref S[60]), 0d, 0.62d, (-0.42d));
_ = add_126("tip", J.Get(J.Get(self, N.b, ref S[61]), N.head, ref S[62]), 0.02d, 2.02d, (-0.34d));
{ Arr t10 = J.It(kill_121); for (int it10 = 0; it10 < t10.n; it10++) { Val o_141 = t10.a[it10];
{ _ = J.M(J.Get(o_141, N.parent, ref S[63]), N.remove, ref S[64], o_141);
} } }
_ = J.Set(self, N.skel, ref S[65], (Val)new Three.Skeleton(bones_123, inv_124));
_ = J.Set(self, N.par, ref S[66], par_125);
_ = J.Set(self, N.t, ref S[67], (Lib.Random() * 9d));
_ = J.Set(self, N.blinkT, ref S[68], (1d + (Lib.Random() * 3d)));
_ = J.Set(self, N.gz, ref S[69], (Val)new Three.Vector2());
_ = J.Set(self, N.gzT, ref S[70], 0d);
_ = J.Set(self, N.sw, ref S[71], J.O(L2, 0d, 0d, 0d, 0d));
_ = J.Set(self, N.joy, ref S[72], 0d);
_ = J.M(self, N.wear, ref S[73], look_118);
return default(Val);
}
public static Val Person_23_wear(Val self, Val look_142) { Val eye_144 = default(Val);
Val g_147 = default(Val);
if (J.Eq(J.Get(self, N.look, ref S[74]), look_142)) { return default(Val);
}
_ = J.Set(self, N.look, ref S[75], look_142);
{ Arr t11 = J.It(J.A(J.Get(self, N.body, ref S[76]), J.Get(self, N.eyes, ref S[77]), J.Get(self, N.shade, ref S[78]))); for (int it11 = 0; it11 < t11.n; it11++) { Val m_149 = t11.a[it11];
{ if (J.T(m_149)) { _ = J.M(J.Get(self, N.par, ref S[79]), N.remove, ref S[80], m_149);
_ = J.M(J.Get(m_149, N.geometry, ref S[81]), N.dispose, ref S[82]);
}
} } }
if (J.NN(out Val t12, J.Get(self, N.eyes, ref S[83]))) { _ = J.M(J.Get(t12, N.material, ref S[84]), N.dispose, ref S[85]); }
Val own_143 = (J.T(J.Get(self, N.lit, ref S[86])) ? BOOK_4 : FULL_5);
eye_144 = J.M(J.Get(look_142, N.parts, ref S[87]), N.filter, ref S[88], J.F1((_9, n_150) => (Val)(J.Eq((J.NN(out Val t13, J.GetK(J.Get(BOOK_4, N.parts, ref S[89]), n_150)) ? J.At(t13, 9d) : default(Val)), (Val)("eye")))));
Val rest_145 = J.M(J.Get(look_142, N.parts, ref S[90]), N.filter, ref S[91], J.F1((_10, n_151) => (Val)(!J.T(J.M(eye_144, N.includes, ref S[92], n_151)))));
Val mk_146(Val g_152, Val m_153) { Val o_154 = (Val)new Three.SkinnedMesh(g_152, m_153);
_ = J.M(o_154, N.bind, ref S[93], J.Get(self, N.skel, ref S[94]), (Val)new Three.Matrix4());
_ = J.Set(o_154, N.boundingSphere, ref S[96], J.Get(g_152, N.boundingSphere, ref S[95]));
_ = J.Set(o_154, N.boundingBox, ref S[98], J.Get(g_152, N.boundingBox, ref S[97]));
_ = J.Set(o_154, N.frustumCulled, ref S[99], false);
_ = J.Set(o_154, N.receiveShadow, ref S[100], true);
_ = J.M(J.Get(self, N.par, ref S[101]), N.add, ref S[102], o_154);
if (J.T(J.Get(self, N.layer, ref S[103]))) { _ = J.M(J.Get(o_154, N.layers, ref S[104]), N.set, ref S[105], J.Get(self, N.layer, ref S[106]));
}
return o_154;
}
_ = J.Set(self, N.body, ref S[110], mk_146(merge_22(rest_145, J.Get(look_142, N.pal, ref S[107]), !J.Eq(J.Get(look_142, N.gold, ref S[108]), (Val)(false)), own_143), bodyMaterial_17(J.Get(self, N.lit, ref S[109]))));
_ = J.Set(self, N.eyes, ref S[113], mk_146(merge_22(eye_144, J.Get(look_142, N.pal, ref S[111]), true, own_143), eyeMaterial_19(look_142, J.Get(self, N.lit, ref S[112]))));
_ = J.Set(J.Get(self, N.eyes, ref S[115]), N.renderOrder, ref S[116], 1d);
_ = J.Set(J.Get(self, N.body, ref S[118]), N.name, ref S[119], "cast_body");
_ = J.Set(J.Get(self, N.eyes, ref S[121]), N.name, ref S[122], "cast_eyes");
if (J.Eq(own_143, LITE_6)) { _ = J.Set(self, N.shade, ref S[123], Val.Null);
_ = J.Set(J.Get(self, N.body, ref S[125]), N.castShadow, ref S[126], true);
return default(Val);
}
g_147 = merge_22(rest_145, J.Get(look_142, N.pal, ref S[127]), false, LITE_6);
Val sh_148 = J.Set(self, N.shade, ref S[129], mk_146(g_147, bodyMaterial_17(J.Get(self, N.lit, ref S[128]))));
_ = J.Set(sh_148, N.name, ref S[130], "cast_shade");
_ = J.Set(sh_148, N.castShadow, ref S[131], true);
_ = J.Set(sh_148, N.receiveShadow, ref S[132], false);
_ = J.M(g_147, N.setDrawRange, ref S[133], 0d, 0d);
_ = J.Set(sh_148, N.onBeforeShadow, ref S[137], J.F0((_12) => { _ = J.Set(J.Get(g_147, N.drawRange, ref S[135]), N.count, ref S[136], double.PositiveInfinity);
return default(Val);
}));
_ = J.Set(sh_148, N.onAfterShadow, ref S[141], J.F0((_13) => { _ = J.Set(J.Get(g_147, N.drawRange, ref S[139]), N.count, ref S[140], 0d);
return default(Val);
}));
return default(Val);
}
public static Val Person_23_update(Val self, Val dt_155, Val p14_1, Val p14_2) { Val fwd_156 = J.Def(p14_1) ? p14_1 : (Val)(0d);
Val up_157 = J.Def(p14_2) ? p14_2 : (Val)(0d);
_ = J.Set(self, N.t, ref S[143], J.Add(J.Get(self, N.t, ref S[142]), dt_155));
Val U_158 = J.Get(J.Get(J.Get(J.Get(self, N.eyes, ref S[144]), N.material, ref S[145]), N.userData, ref S[146]), N.u, ref S[147]);
Val t_159 = J.Get(self, N.t, ref S[148]);
_ = J.Set(self, N.blinkT, ref S[150], (J.Gn(self, N.blinkT, ref S[149]) - J.N(dt_155)));
if ((J.Gn(self, N.blinkT, ref S[152]) < (-0.15d))) { _ = J.Set(self, N.blinkT, ref S[153], ((Lib.Random() < 0.15d) ? 0.12d : (2d + (Lib.Random() * 3.5d))));
}
double b_160 = ((J.Gn(self, N.blinkT, ref S[155]) < 0d) ? (Math.Abs((J.Gn(self, N.blinkT, ref S[156]) + 0.075d)) / 0.075d) : 1d);
_ = J.Set(J.Get(U_158, N.uOpen, ref S[158]), N.value, ref S[159], b_160);
_ = J.Set(J.Get(J.Get(U_158, N.uLid, ref S[165]), N.value, ref S[166]), N.y, ref S[167], (J.N(J.At((J.T(out Val t22, J.Get(J.Get(self, N.look, ref S[162]), N.lid, ref S[163])) ? t22 : J.A(0.56d, 0.52d, 0d)), 1d)) - (J.Gn(self, N.joy, ref S[164]) * 0.2d)));
if ((J.Set(self, N.gzT, ref S[171], (J.Gn(self, N.gzT, ref S[170]) - J.N(dt_155))) < 0d)) { _ = J.Set(self, N.gzT, ref S[172], (0.8d + (Lib.Random() * 2.6d)));
if ((Lib.Random() < 0.55d)) { _ = J.M(J.Get(self, N.gz, ref S[173]), N.set, ref S[174], 0d, 0d);
} else { _ = J.M(J.Get(self, N.gz, ref S[175]), N.set, ref S[176], ((Lib.Random() - 0.5d) * 0.24d), ((Lib.Random() - 0.5d) * 0.1d));
}
}
_ = J.M(J.Get(J.Get(U_158, N.uGaze, ref S[177]), N.value, ref S[178]), N.lerp, ref S[179], J.Get(self, N.gz, ref S[180]), Lib.Min(1d, (J.N(dt_155) * 16d)));
Val S_161 = J.Get(self, N.sw, ref S[181]);
double h_162 = Lib.Min(J.N(dt_155), (1d / 30d));
double want_163 = (Lib.Min(1.05d, ((Lib.Max(0d, J.N(fwd_156)) * 0.062d) + (Lib.Max(0d, (-J.N(up_157))) * 0.05d))) - Lib.Min(0.12d, (Lib.Max(0d, J.N(up_157)) * 0.012d)));
_ = J.Set(S_161, N.v, ref S[185], J.Add(J.Get(S_161, N.v, ref S[182]), (Val)(((((want_163 - J.N(J.Get(S_161, N.a, ref S[183]))) * 60d) - (J.N(J.Get(S_161, N.v, ref S[184])) * 9d)) * h_162))));
_ = J.Set(S_161, N.a, ref S[188], J.Add(J.Get(S_161, N.a, ref S[186]), (Val)((J.N(J.Get(S_161, N.v, ref S[187])) * h_162))));
_ = J.Set(S_161, N.sv, ref S[192], J.Add(J.Get(S_161, N.sv, ref S[189]), (Val)(((((((-Lib.Min(0.5d, (J.N(fwd_156) * 0.03d))) - (J.N(up_157) * 0.018d)) - J.N(J.Get(S_161, N.s, ref S[190]))) * 130d) - (J.N(J.Get(S_161, N.sv, ref S[191])) * 8d)) * h_162))));
_ = J.Set(S_161, N.s, ref S[195], Lib.Max((-0.8d), Lib.Min(0.6d, J.N(J.Add(J.Get(S_161, N.s, ref S[193]), (Val)((J.N(J.Get(S_161, N.sv, ref S[194])) * h_162)))))));
double fl_164 = Lib.Min(1d, (J.N(fwd_156) / 8d));
Val set_165(Val o_166, Val x_167, double y_168, double z_169) => (J.T(out Val t23, o_166) ? J.M(J.M(J.Get(o_166, N.quaternion, ref S[196]), N.copy, ref S[197], J.Get(J.Get(o_166, N.userData, ref S[198]), N.rest, ref S[199])), N.multiply, ref S[200], J.M(q1_11, N.setFromEuler, ref S[201], J.M(e1_12, N.set, ref S[202], x_167, y_168, z_169))) : t23);
_ = set_165(J.Get(J.Get(self, N.b, ref S[203]), N.cape, ref S[204]), (Val)(((J.N(J.Get(S_161, N.a, ref S[205])) * 0.72d) + (Lib.Sin((J.N(t_159) * 1.3d)) * 0.018d))), 0d, ((Lib.Sin((J.N(t_159) * 7d)) * 0.035d) * fl_164));
_ = set_165(J.Get(J.Get(self, N.b, ref S[206]), N.cape2, ref S[207]), (Val)((((J.N(J.Get(S_161, N.a, ref S[208])) * 0.45d) + (Lib.Sin(((J.N(t_159) * 1.3d) - 0.8d)) * 0.03d)) + ((Lib.Sin((J.N(t_159) * 9d)) * 0.07d) * fl_164))), 0d, ((Lib.Sin(((J.N(t_159) * 7d) - 1d)) * 0.05d) * fl_164));
_ = set_165(J.Get(J.Get(self, N.b, ref S[209]), N.tip, ref S[210]), J.Add(J.Get(S_161, N.s, ref S[211]), (Val)((Lib.Sin((J.N(t_159) * 1.7d)) * 0.02d))), 0d, (Lib.Sin((J.N(t_159) * 1.1d)) * 0.03d));
return default(Val);
}
public static Val Person_23_setGlow(Val self, Val c_170) { if (J.NN(out Val t24, J.Get(J.Get(J.Get(J.Get(self, N.body, ref S[212]), N.material, ref S[213]), N.userData, ref S[214]), N.glow, ref S[215]))) { _ = J.M(J.Get(t24, N.value, ref S[216]), N.copy, ref S[217], c_170); }
return default(Val);
}
public static Val skyEnv_13(Val renderer_44) { Val s_45 = (Val)new Three.Scene();
Val g_46 = (Val)new Three.SphereGeometry(10d, 32d, 24d);
Val p_47 = J.Get(J.Get(g_46, N.attributes, ref S[223]), N.position, ref S[224]);
Val c_48 = J.A();
Val a_49 = (Val)new Three.Color();
{ double i_53 = 0d;
for (; (i_53 < J.N(J.Get(p_47, N.count, ref S[226]))); i_53++) { { double y_54 = (J.N(J.M(p_47, N.getY, ref S[227], i_53)) / 10d);
if ((y_54 > 0d)) { _ = J.M(J.M(a_49, N.setRGB, ref S[228], 0.95d, 0.88d, 0.8d), N.lerp, ref S[229], (Val)new Three.Color(0.3d, 0.5d, 0.92d), Lib.Pow(y_54, 0.55d));
} else { _ = J.M(J.M(a_49, N.setRGB, ref S[230], 0.46d, 0.42d, 0.33d), N.lerp, ref S[231], (Val)new Three.Color(0.1d, 0.11d, 0.06d), Lib.Pow((-y_54), 0.5d));
}
_ = J.M(c_48, N.push, ref S[232], J.Get(a_49, N.r, ref S[233]), J.Get(a_49, N.g, ref S[234]), J.Get(a_49, N.b, ref S[235]));
} } }
_ = J.M(g_46, N.setAttribute, ref S[236], "color", (Val)new Three.Float32BufferAttribute(c_48, 3d));
_ = J.M(s_45, N.add, ref S[237], (Val)new Three.Mesh(g_46, (Val)new Three.MeshBasicMaterial(J.O(L59, true, Three.BackSide))));
Val m_50 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1.1d, 16d, 12d), (Val)new Three.MeshBasicMaterial(J.O(L60, J.M((Val)new Three.Color(16769720d), N.multiplyScalar, ref S[238], 26d))));
_ = J.M(J.Get(m_50, N.position, ref S[239]), N.set, ref S[240], 5d, 6d, 4d);
_ = J.M(s_45, N.add, ref S[241], m_50);
Val pm_51 = (Val)new Three.PMREMGenerator(renderer_44);
Val t_52 = J.Get(J.M(pm_51, N.fromScene, ref S[242], s_45, 0.02d, 0.1d, 50d), N.texture, ref S[243]);
_ = J.M(pm_51, N.dispose, ref S[244]);
return t_52;
}
public static Val loadCast_15(Val rigGltf_58, Val renderer_59, Val p73_2) => Lib.Async(() => { Val quality_60 = J.Def(p73_2) ? p73_2 : (Val)(2d);
Val t25 = Lib.Await(Lib.Promise_all(J.A(J.C(book_14, "cast-lite.bin"), ((J.N(quality_60) > 0d) ? J.C(book_14, "cast.bin") : Val.Null))));
Val lite_61 = J.At(t25, 0d);
Val full_62 = J.At(t25, 1d);
_ = (LITE_6 = lite_61);
_ = (FULL_5 = (J.T(out Val t26, full_62) ? t26 : lite_61));
_ = (BOOK_4 = ((J.N(quality_60) > 1d) ? FULL_5 : LITE_6));
_ = (RIG_7 = J.O(L61, Three.clone(J.Get(rigGltf_58, N.scene, ref S[245])), J.Get(rigGltf_58, N.animations, ref S[246])));
_ = (ENV_8 = ((J.N(quality_60) > 0d) ? skyEnv_13(renderer_59) : Val.Null));
return default(Val);
});
public static Val bodyMaterial_17(Val lit_63) { Val m_64 = default(Val);
Val prev_65 = default(Val);
if (J.T(J.M(bodyMats_16, N.has, ref S[247], lit_63))) { return J.M(bodyMats_16, N.get, ref S[248], lit_63);
}
m_64 = (J.T(ENV_8) ? (Val)new Three.MeshStandardMaterial(J.O(L62, true, 0.92d, 1d, ENV_8, 0.9d)) : (Val)new Three.MeshLambertMaterial(J.O(L63, true)));
_ = M_shaders.patchLit_16(m_64);
prev_65 = J.Get(m_64, N.onBeforeCompile, ref S[249]);
_ = J.Set(m_64, N.onBeforeCompile, ref S[272], J.F2((_75, s_66, r_67) => { _ = J.M(prev_65, N.call, ref S[250], m_64, s_66, r_67);
if (!J.T(lit_63)) { _ = J.Set(J.Get(s_66, N.uniforms, ref S[252]), N.uGlobal, ref S[253], J.O(L64, 1d));
}
_ = J.Set(J.Get(s_66, N.uniforms, ref S[260]), N.uGlow, ref S[261], J.Set(J.Get(m_64, N.userData, ref S[258]), N.glow, ref S[259], (J.T(out Val t30, J.Get(J.Get(m_64, N.userData, ref S[256]), N.glow, ref S[257])) ? t30 : J.O(L64, (Val)new Three.Color(9429247d)))));
_ = J.Set(s_66, N.vertexShader, ref S[264], J.M(J.Get(s_66, N.vertexShader, ref S[262]), N.replace, ref S[263], "#include <color_vertex>", "#include <color_vertex>\nvColor.rgb *= vColor.rgb;"));
_ = J.Set(s_66, N.fragmentShader, ref S[271], J.M(J.M(J.M(J.M(J.M(J.Get(s_66, N.fragmentShader, ref S[265]), N.replace, ref S[266], "#include <common>", "#include <common>\nuniform vec3 uGlow;\nfloat cGold, cGlow;"), N.replace, ref S[267], "#include <color_fragment>", "cGlow = step(0.9, vColor.a); cGold = cGlow > 0.5 ? 0.0 : min(1.0, vColor.a * 2.0); diffuseColor.rgb *= vColor.rgb;"), N.replace, ref S[268], "#include <roughnessmap_fragment>", "float roughnessFactor = mix(roughness, 0.40, cGold);"), N.replace, ref S[269], "#include <metalnessmap_fragment>", "float metalnessFactor = cGold * 0.55;"), N.replace, ref S[270], "#include <opaque_fragment>", string.Concat("{\n        float nv = saturate(dot(normal, normalize(vViewPosition))), up = 0.5 + 0.5 * inverseTransformDirection(normal, viewMatrix).y; vec3 alb = diffuseColor.rgb;\n        float day = saturate(dot(reflectedLight.indirectDiffuse, vec3(0.8)) / max(0.04, dot(alb, vec3(0.8)))); // follows the sky's light, so nobody shines at night\n        outgoingLight += alb * vec3(0.90, 0.84, 0.92) * 0.34 * (0.45 + 0.55 * up) * day; outgoingLight += (alb * 0.8 + 0.04) * vec3(0.8, 0.9, 1.1) * pow(max(0.0001, 1.0 - nv), 2.6) * up * 0.5 * day;\n        ", (J.T(ENV_8) ? "" : "outgoingLight += alb * cGold * (0.25 + 1.1 * pow(nv, 6.0)) * day;"), "\n        outgoingLight = mix(outgoingLight, uGlow * (0.75 + 0.9 * nv), cGlow); }\n      #include <opaque_fragment>")));
return default(Val);
}));
_ = J.Set(m_64, N.customProgramCacheKey, ref S[273], J.F0((_76) => (Val)("cast")));
_ = J.M(bodyMats_16, N.set, ref S[274], lit_63, m_64);
return m_64;
}
public static Val eyeMaterial_19(Val look_68, Val lit_69) { Val m_70 = default(Val);
Val prev_71 = default(Val);
Val U_72 = default(Val);
m_70 = (Val)new Three.MeshLambertMaterial(J.O(L65, true, true, false, true, (-2d)));
_ = M_shaders.patchLit_16(m_70);
prev_71 = J.Get(m_70, N.onBeforeCompile, ref S[275]);
U_72 = J.Set(J.Get(m_70, N.userData, ref S[282]), N.u, ref S[283], J.O(L66, J.O(L64, 1d), J.O(L64, (Val)new Three.Vector2()), J.O(L64, (Val)new Three.Color((J.T(out Val t32, J.Get(look_68, N.iris, ref S[277])) ? t32 : (Val)(8015390d)))), J.O(L64, (Val)new Three.Color(J.Get(J.Get(look_68, N.pal, ref S[278]), N.skin, ref S[279]))), J.O(L64, (J.T(J.Get(look_68, N.lash, ref S[280])) ? 1d : 0d)), J.O(L64, (Val)new Three.Vector3(J.A0().AddAll((J.T(out Val t33, J.Get(look_68, N.lid, ref S[281])) ? t33 : J.A(0.56d, 0.52d, 0d)))))));
_ = J.Set(m_70, N.onBeforeCompile, ref S[294], J.F2((_78, s_73, r_74) => { _ = J.M(prev_71, N.call, ref S[284], m_70, s_73, r_74);
if (!J.T(lit_69)) { _ = J.Set(J.Get(s_73, N.uniforms, ref S[286]), N.uGlobal, ref S[287], J.O(L64, 1d));
}
_ = Lib.Object_assign(J.Get(s_73, N.uniforms, ref S[288]), U_72);
_ = J.Set(s_73, N.fragmentShader, ref S[293], J.M(J.M(J.M(J.Get(s_73, N.fragmentShader, ref S[289]), N.replace, ref S[290], "#include <common>", "#include <common>\nuniform float uOpen, uLash; uniform vec2 uGaze; uniform vec3 uIris, uSkin, uLid;"), N.replace, ref S[291], "#include <color_fragment>", EYE_18), N.replace, ref S[292], "#include <opaque_fragment>", "outgoingLight = outgoingLight * 1.05 + diffuseColor.rgb * 0.10;\n#include <opaque_fragment>"));
return default(Val);
}));
_ = J.Set(m_70, N.customProgramCacheKey, ref S[295], J.F0((_79) => (Val)("casteye")));
return m_70;
}
public static Val merge_22(Val names_75, Val pal_76, bool gold_77, Val BOOK_78) { Val P_79 = J.M(names_75, N.map, ref S[296], J.F1((_81, n_93) => { Val p_94 = J.GetK(J.Get(BOOK_78, N.parts, ref S[297]), n_93);
if (!J.T(p_94)) { throw J.Throw(Lib.New_Error(("no cast part " + J.S(n_93))));
}
return p_94;
}));
Val nv_80 = (Val)(0d);
Val nt_81 = (Val)(0d);
{ Arr t35 = J.It(P_79); for (int it35 = 0; it35 < t35.n; it35++) { Val p_95 = t35.a[it35];
{ _ = (nv_80 = J.Add(nv_80, J.At(p_95, 0d)));
_ = (nt_81 = J.Add(nt_81, J.At(p_95, 1d)));
} } }
Val pos_82 = Lib.New_Float32Array((J.N(nv_80) * 3d));
Val nor_83 = Lib.New_Int8Array((J.N(nv_80) * 4d));
Val col_84 = Lib.New_Uint8Array((J.N(nv_80) * 4d));
Val jo_85 = Lib.New_Uint8Array((J.N(nv_80) * 4d));
Val we_86 = Lib.New_Uint8Array((J.N(nv_80) * 4d));
Val idx_87 = J.New(((J.N(nv_80) > 65535d) ? Lib.g_Uint32Array : Lib.g_Uint16Array), (J.N(nt_81) * 3d));
Val c_88 = (Val)new Three.Color();
Val v_89 = (Val)(0d);
double t_90 = 0d;
{ Arr t36 = J.It(P_79); for (int it36 = 0; it36 < t36.n; it36++) { Val n_96 = J.At(t36.a[it36], 0d);
Val k_97 = J.At(t36.a[it36], 1d);
Val oP_98 = J.At(t36.a[it36], 2d);
Val oN_99 = J.At(t36.a[it36], 3d);
Val oC_100 = J.At(t36.a[it36], 4d);
Val oJ_101 = J.At(t36.a[it36], 5d);
Val oW_102 = J.At(t36.a[it36], 6d);
Val oT_103 = J.At(t36.a[it36], 7d);
Val slot_104 = J.At(t36.a[it36], 8d);
Val mat_105 = J.At(t36.a[it36], 9d);
{ Val at_106 = J.Get(BOOK_78, N.at, ref S[298]);
Val ps_107 = Lib.New_Int16Array(J.M(J.Get(BOOK_78, N.buf, ref S[299]), N.slice, ref S[300], J.Add(at_106, oP_98), J.Add(J.Add(at_106, oP_98), (Val)((J.N(n_96) * 6d)))));
Val ns_108 = Lib.New_Int8Array(J.Get(BOOK_78, N.buf, ref S[301]), J.Add(at_106, oN_99), (J.N(n_96) * 3d));
Val cs_109 = Lib.New_Uint8Array(J.Get(BOOK_78, N.buf, ref S[302]), J.Add(at_106, oC_100), (J.N(n_96) * 3d));
Val ts_110 = Lib.New_Uint16Array(J.M(J.Get(BOOK_78, N.buf, ref S[303]), N.slice, ref S[304], J.Add(at_106, oT_103), J.Add(J.Add(at_106, oT_103), (Val)((J.N(k_97) * 6d)))));
bool eye_111 = J.Eq(mat_105, (Val)("eye"));
bool plain_112 = (J.Eq(slot_104, (Val)("t")) && !gold_77);
_ = J.M(c_88, N.set, ref S[305], (J.NN(out Val t37, J.GetK(pal_76, slot_104)) ? t37 : J.GetK(BASE_21, slot_104)));
Val f_113 = J.M(J.A(J.Get(c_88, N.r, ref S[306]), J.Get(c_88, N.g, ref S[307]), J.Get(c_88, N.b, ref S[308])), N.map, ref S[309], J.F1((_82, x_115) => (Val)(Math.Sqrt((J.N(x_115) * 2d)))));
double mk_114 = Lib.Round((J.N((plain_112 ? (Val)(0d) : (J.T(out Val t38, J.GetK(MATK_20, mat_105)) ? t38 : (Val)(0d)))) * 255d));
_ = Lib.Quick_wear(pos_82, nor_83, col_84, ps_107, ns_108, cs_109, f_113, v_89, n_96, eye_111, mk_114);
_ = J.M(jo_85, N.set, ref S[310], Lib.New_Uint8Array(J.Get(BOOK_78, N.buf, ref S[311]), J.Add(at_106, oJ_101), (J.N(n_96) * 4d)), (J.N(v_89) * 4d));
_ = J.M(we_86, N.set, ref S[312], Lib.New_Uint8Array(J.Get(BOOK_78, N.buf, ref S[313]), J.Add(at_106, oW_102), (J.N(n_96) * 4d)), (J.N(v_89) * 4d));
{ double i_116 = 0d;
for (; (i_116 < (J.N(k_97) * 3d)); i_116++) { { _ = J.SetK(idx_87, (t_90 + i_116), J.Add(J.At(ts_110, i_116), v_89));
} } }
_ = (v_89 = J.Add(v_89, n_96));
_ = (t_90 += (J.N(k_97) * 3d));
} } }
Val g_91 = (Val)new Three.BufferGeometry();
Val A_92 = Lib.Kind("BufferAttribute");
_ = J.M(g_91, N.setAttribute, ref S[314], "position", J.New(A_92, pos_82, 3d));
_ = J.M(g_91, N.setAttribute, ref S[315], "normal", J.New(A_92, nor_83, 4d, true));
_ = J.M(g_91, N.setAttribute, ref S[316], "color", J.New(A_92, col_84, 4d, true));
_ = J.M(g_91, N.setAttribute, ref S[317], "skinIndex", J.New(A_92, jo_85, 4d));
_ = J.M(g_91, N.setAttribute, ref S[318], "skinWeight", J.New(A_92, we_86, 4d, true));
_ = J.M(g_91, N.setIndex, ref S[319], J.New(A_92, idx_87, 1d));
{ Arr t39 = J.Walk(J.Get(g_91, N.attributes, ref S[320])); for (int it39 = 0; it39 < t39.n; it39++) { string k_117 = J.S(t39.a[it39]);
{ _ = J.M(J.GetK(J.Get(g_91, N.attributes, ref S[321]), k_117), N.onUpload, ref S[322], J.F0((self83) => { _ = J.Set(self83, N.array, ref S[323], Val.Null);
return default(Val);
}));
} } }
_ = J.M(J.Get(g_91, N.index, ref S[324]), N.onUpload, ref S[325], J.F0((self84) => { _ = J.Set(self84, N.array, ref S[326], Val.Null);
return default(Val);
}));
_ = J.Set(g_91, N.boundingSphere, ref S[327], (Val)new Three.Sphere((Val)new Three.Vector3(0d, 1.1d, 0d), 1.9d));
_ = J.Set(g_91, N.boundingBox, ref S[328], (Val)new Three.Box3((Val)new Three.Vector3((-1.1d), 0d, (-1d)), (Val)new Three.Vector3(1.1d, 2.6d, 1d)));
_ = J.Set(J.Get(g_91, N.userData, ref S[330]), N.tris, ref S[331], nt_81);
return g_91;
}
public static Val animations_24() => J.Get(RIG_7, N.animations, ref S[332]);
public static Val goldEnv_25() => ENV_8;
public static bool hasPart_26(Val n_171) => !!J.T(J.GetK(J.Get(BOOK_4, N.parts, ref S[333]), n_171));
public static Val face_27(Val[] v88) { Val k_172 = J.Arg(v88, 0);
Val o_173 = J.Rest(v88, 1);
return (Val)J.A0().Add(string.Concat("face_", J.S(k_172))).Add(string.Concat("eyes_", J.S(k_172))).AddAll(o_173); }
public static Val bodyOf_28(Val[] v89) { Val k_174 = J.Arg(v89, 0);
Val o_175 = J.Rest(v89, 1);
return (Val)J.A0().Add(string.Concat("robe_", J.S(k_174))).Add(string.Concat("belt_", J.S(k_174))).Add(string.Concat("buckle_", J.S(k_174))).Add("sleeve").Add("shirt").Add("glove").Add("boot").Add("sole").Add("cuff").AddAll((J.Eq(k_174, (Val)("gown")) ? J.A() : J.A("legs"))).AddAll(J.M(o_175, N.map, ref S[334], J.F1((_90, n_176) => (J.T(J.M(BOOK_K_29, N.has, ref S[335], n_176)) ? (Val)(string.Concat(J.S(n_176), "_", J.S(k_174))) : n_176)))); }
public static Val P_31(string k_177, string f_178, Val parts_179, Val pal_180, Val p91_4) { Val o_181 = J.Def(p91_4) ? p91_4 : (Val)J.O0();
return (Val)J.O0().Put(N.parts, (Val)J.A0().AddAll(J.CSN(bodyOf_28_v, default(Val), J.A0().Add(k_177).AddAll((J.T(out Val t41, J.Get(o_181, N.body, ref S[336])) ? t41 : J.A())))).AddAll(face_27(new Val[] { f_178 })).AddAll((J.T(J.M(parts_179, N.includes, ref S[337], "hood")) ? J.A() : J.A("ears"))).AddAll((J.T(J.M(parts_179, N.some, ref S[338], J.F1((_92, n_182) => J.M(Lib.Regex("beard|walrus|moustache", ""), N.test, ref S[339], n_182)))) ? (J.T(J.M(parts_179, N.includes, ref S[340], "beard")) ? J.A("lip", "mouth") : J.A(string.Concat("smile_", f_178))) : J.A(string.Concat("smile_", f_178)))).AddAll((J.T(J.M(parts_179, N.includes, ref S[341], "brow")) ? J.A() : ((f_178 == "f") ? J.A("browthin") : J.A("brow")))).AddAll(parts_179)).Put(N.pal, (Val)J.O0().Put(N.g, J.Get(pal_180, N.skin, ref S[342])).Spread(pal_180)).Put(N.gold, false).Spread(o_181); }
public static Val looks_33(Val id_183) { return J.C((J.T(out Val t42, (J.T(out Val t43, J.GetK(LOOKS_34, id_183)) ? t43 : J.GetK(LOOKS_34, J.M(id_183, N.replace, ref S[343], "v-", "")))) ? t42 : J.Get(LOOKS_34, N.pip, ref S[344])));
}
public static Val H_36(Val[] v94) { Val n_187 = J.Rest(v94, 0);
return J.M(n_187, N.map, ref S[345], J.F1((_95, x_188) => (Val)(("h." + J.S(x_188))))); }
}
}
