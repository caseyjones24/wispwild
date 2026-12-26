// Written by unity/tools/translate from src/year.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_year {
static readonly Site[] S = new Site[1322];
static readonly Lit L0 = new Lit(N.spring, N.summer, N.autumn, N.winter);
static readonly Lit L1 = new Lit(N.name, N.spell, N.col, N.tint, N.weather, N.canopy, N.scale, N.line, N.top, N.hor, N.fog, N.sun, N.hemi, N.sea);
static readonly Lit L2 = new Lit(N.fire, N.ember, N.water, N.tide, N.gale, N.wind, N.terra);
static readonly Lit L3 = new Lit(N.transparent, N.opacity, N.flatShading);
static readonly Lit L4 = new Lit(N.transparent, N.opacity);
static readonly Lit L5 = new Lit(N.kind, N.i, N.pos, N.water, N.ice, N.wk, N.ik, N.bed);
static readonly Lit L6 = new Lit(N.kind, N.pos, N.water, N.ice, N.wk, N.ik, N.bed);
static readonly Lit L7 = new Lit(N.map, N.transparent, N.opacity, N.side, N.emissive);
static readonly Lit L8 = new Lit(N.kind, N.pos, N.sheet, N.frozen, N.spring, N.k, N.fk, N.top, N.foot);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L10 = new Lit(N.m, N.pf, N.i);
static readonly Lit L11 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L12 = new Lit(N.wind);
static readonly Lit L13 = new Lit(N.color);
static readonly Lit L14 = new Lit(N.kind, N.pos, N.crown, N.mat, N.bloom, N.k, N.pick, N.col);
static readonly Lit L15 = new Lit(N.x, N.z, N.r, N.bottom, N.top);
static readonly Lit L16 = new Lit(N.i, N.pos, N.c, N.dir, N.wind, N.g, N.glyphs, N.gem);
static readonly Lit L17 = new Lit(N.i, N.pos, N.how, N.lamp);
static readonly Lit L18 = new Lit(N.color, N.flatShading);
static readonly Lit L19 = new Lit(N.color, N.flatShading, N.side);
static readonly Lit L20 = new Lit(N.kind, N.pos, N.g, N.stem, N.head, N.petals, N.leaf, N.h, N.k, N.pf);
static readonly Lit L21 = new Lit(N.kind, N.pos, N.m, N.k, N.pf);
static readonly Lit L22 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.bounce);
static readonly Lit L23 = new Lit(N.x, N.z, N.r);
static readonly Lit L24 = new Lit(N.top, N.hor, N.fog, N.sun, N.hemi, N.sea, N.weather);
static readonly Lit L25 = new Lit(N.c, N.r);
static readonly Lit L26 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L27 = new Lit(N.color, N.transparent, N.opacity, N.side, N.depthWrite);
static readonly Lit L28 = new Lit(N.wk, N.ik);
static readonly Lit L29 = new Lit(N.k, N.fk);
static readonly Lit L30 = new Lit(N.k);
static readonly Lit L31 = new Lit(N.x, N.y, N.z);
static readonly Lit L32 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L33 = new Lit(N.color, N.life, N.size);
public static double WAVE_V_23;
public static double WIND_24;
public static double FEAT_T_25;
public static double BOUNCE_26;
public static Val v3_27;
public static Val v4_28;
public static Val SEA_29;
public static Val SPELL_SEA_30;
public static Val ORDER_31;
public static readonly Cls Year_33 = new Cls("Year");
public static Val v3c_34;
static Arr kept236;
static Arr kept237;
internal static bool begun;
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_flora.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_quests.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
WAVE_V_23 = 70d;
WIND_24 = 11d;
FEAT_T_25 = 15d;
BOUNCE_26 = 23d;
v3_27 = (Val)new Three.Vector3();
v4_28 = (Val)new Three.Vector3();
SEA_29 = J.O(L0, J.O(L1, "Spring", "Tide", 9101424d, J.A(8835176d, 0.25d), "rain", J.A(10150000d), 0.8d, "Spring. Rain, and the river runs high. Lily pads float on it.", J.A(1713184d, 5939424d), J.A(3818560d, 14741728d), J.A(3423288d, 13163728d), J.A(9080968d, 16774368d), J.A(4213316d, 14217436d), J.A(2502700d, 7911592d)), J.O(L1, "Summer", "Ember", 16764992d, J.A(14205024d, 0.4d), "pollen", J.A(4889146d), 1d, "Summer. The river and the pond run dry, and the sunflowers stand tall.", J.A(1843240d, 3836648d), J.A(4210746d, 16773320d), J.A(3815988d, 15788232d), J.A(10130568d, 16773312d), J.A(4737086d, 16774360d), J.A(2764332d, 8964312d)), J.O(L1, "Autumn", "Gale", 16747066d, J.A(13662776d, 0.55d), "leaves", J.A(14711338d, 14196784d, 13126186d), 0.95d, "Autumn. The leaves fall, and a stone with an arrow sends its wind the way it faces.", J.A(2104352d, 6977728d), J.A(4209204d, 16306336d), J.A(3814448d, 15255720d), J.A(10128000d, 16767136d), J.A(4866104d, 15785152d), J.A(2894376d, 11049080d)), J.O(L1, "Winter", "Terra", 12575999d, J.A(15791354d, 0.78d), "snow", J.A(15266040d), 0.01d, "Winter. River, pond and falls freeze hard enough to walk on.", J.A(1711656d, 6982344d), J.A(3817032d, 15265528d), J.A(3685446d, 14476528d), J.A(9080472d, 15791359d), J.A(4211790d, 15266047d), J.A(2632756d, 10531016d)));
SPELL_SEA_30 = J.O(L2, "summer", "summer", "spring", "spring", "autumn", "autumn", "winter");
ORDER_31 = J.A("spring", "summer", "autumn", "winter");
Year_33.Setup(default(Val));
Year_33.ctor = (Fn)J.F1(Year_33_ctor).o;
Year_33.Method(N.stone, J.F3(Year_33_stone));
Year_33.Method(N.lamp, J.F3(Year_33_lamp));
Year_33.Method(N.flower, J.F3(Year_33_flower));
Year_33.Method(N.pileAt, J.F1(Year_33_pileAt));
Year_33.Method(N.lily, J.F1(Year_33_lily));
Year_33.Method(N.tree, J.F2(Year_33_tree));
Year_33.Getter(N.season, J.F0(Year_33_get_season));
Year_33.Method(N.stoneOf, J.F1(Year_33_stoneOf));
Year_33.Method(N.windStone, J.F0(Year_33_windStone));
Year_33.Method(N.canBurn, J.F1(Year_33_canBurn));
Year_33.Method(N.tintOf, J.F1(Year_33_tintOf));
Year_33.Method(N.look, J.F1(Year_33_look));
Year_33.Method(N.setSeason, J.F3(Year_33_setSeason));
Year_33.Method(N.reached, J.F1(Year_33_reached));
Year_33.Method(N.flags, J.F0(Year_33_flags));
Year_33.Method(N.goal, J.F1(Year_33_goal));
Year_33.Method(N.snapObj, J.F1(Year_33_snapObj));
Year_33.Method(N.pose, J.F2(Year_33_pose));
Year_33.Method(N.lightLamp, J.F1(Year_33_lightLamp));
Year_33.Method(N.fizzle, J.F1(Year_33_fizzle));
Year_33.Method(N.fireAt, J.F2(Year_33_fireAt));
Year_33.Method(N.waterAt, J.F2(Year_33_waterAt));
Year_33.Method(N.gust, J.F2(Year_33_gust));
Year_33.Method(N.terraAt, J.F1(Year_33_terraAt));
Year_33.Method(N.targets, J.F3(Year_33_targets));
Year_33.Method(N.solidHit, J.F1(Year_33_solidHit));
Year_33.Method(N.pound, J.F0(Year_33_pound));
Year_33.Method(N.interact, J.F0(Year_33_interact));
Year_33.Method(N.lights, J.F0(Year_33_lights));
Year_33.Method(N.restore, J.F0(Year_33_restore));
Year_33.Method(N.update, J.F1(Year_33_update));
v3c_34 = (Val)new Three.Color();
return default(Val);
}
public static Val Year_33_ctor(Val self, Val G_37) { Val s_38 = default(Val);
Val lv_41 = default(Val);
Val snap_43 = default(Val);
double cy_44 = default(double);
_ = J.Set(self, N.G, ref S[0], G_37);
s_38 = J.Get(G_37, N.scene, ref S[1]);
Val st_39 = J.Get(G_37, N.state, ref S[2]);
_ = J.Set(st_39, N.year, ref S[4], (J.T(out Val t1, J.Get(st_39, N.year, ref S[3])) ? t1 : (Val)J.O0()));
Val S_40 = J.Get(st_39, N.year, ref S[5]);
_ = J.Set(S_40, N.lamps, ref S[7], (J.T(out Val t2, J.Get(S_40, N.lamps, ref S[6])) ? t2 : J.A(0d, 0d, 0d)));
if (!J.T(J.GetK(SEA_29, J.Get(S_40, N.season, ref S[8])))) { _ = J.Set(S_40, N.season, ref S[9], "winter");
_ = J.Set(S_40, N.from, ref S[10], (-1d));
}
_ = J.Set(self, N.t, ref S[11], 0d);
_ = J.Set(self, N.stones, ref S[12], J.A());
_ = J.Set(self, N.lamps, ref S[13], J.A());
_ = J.Set(self, N.flowers, ref S[14], J.A());
_ = J.Set(self, N.lilies, ref S[15], J.A());
_ = J.Set(self, N.trees, ref S[16], J.A());
_ = J.Set(self, N.segs, ref S[17], J.A());
_ = J.Set(self, N.ledges, ref S[18], J.A());
_ = J.Set(self, N.objs, ref S[19], J.A());
_ = J.Set(self, N.onSeason, ref S[20], J.A());
_ = J.Set(self, N.seenAt, ref S[21], (Val)J.O0());
_ = J.Set(self, N.wave, ref S[22], Val.Null);
_ = J.Set(self, N.rings, ref S[23], J.A());
_ = J.Set(self, N.isl, ref S[26], J.M(M_world.ISLANDS_116, N.find, ref S[24], J.F1((_2, i_49) => (Val)(J.Eq(J.Get(i_49, N.id, ref S[25]), (Val)("year"))))));
_ = J.Set(self, N.safe, ref S[27], M_world.P_134((Val)("year"), 0d, 30d, 0d));
lv_41 = J.Set(self, N.lv, ref S[32], J.F1((_3, o_50) => { _ = J.Set(J.Get(o_50, N.userData, ref S[29]), N.level, ref S[30], "year");
_ = J.M(s_38, N.add, ref S[31], o_50);
return o_50;
}));
Val L_42(double c_51, Val p4_1) { Val o_52 = J.Def(p4_1) ? p4_1 : (Val)J.O0();
return M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial((Val)J.O0().Put(N.color, c_51).Put(N.flatShading, true).Spread(o_52))); }
_ = J.Set(self, N.stoneM, ref S[33], L_42(10130568d, default(Val)));
_ = J.Set(self, N.darkM, ref S[34], L_42(5918792d, default(Val)));
_ = J.Set(self, N.barkM, ref S[35], L_42(6965808d, default(Val)));
_ = J.Set(self, N.woodM, ref S[36], L_42(8018490d, default(Val)));
_ = J.Set(self, N.mossM, ref S[37], L_42(6982218d, default(Val)));
_ = J.Set(self, N.waterM, ref S[38], L_42(4885176d, J.O(L3, true, 0.78d, false)));
_ = J.Set(self, N.iceM, ref S[39], L_42(14216447d, J.O(L4, true, 0.86d)));
_ = J.Set(self, N.lilyM, ref S[40], L_42(5939264d, default(Val)));
snap_43 = J.Set(self, N.snap, ref S[45], J.F1((_5, p_53) => { _ = J.Set(p_53, N.y, ref S[44], M_world.groundAt_132(J.Xn(p_53, ref S[41]), J.Zn(p_53, ref S[42]), (J.Yn(p_53, ref S[43]) + 8d)));
return p_53;
}));
cy_44 = J.Gn(J.Get(self, N.isl, ref S[46]), N.cy, ref S[47]);
Val W_45(Val lx_54, Val lz_55, Val y_56) { Val p_57 = M_world.P_134((Val)("year"), J.N(lx_54), J.N(lz_55), 0d);
_ = J.Set(p_57, N.y, ref S[48], J.Add((Val)(cy_44), y_56));
return p_57;
}
{ double i_58 = 0d;
for (; (i_58 < 8d); i_58++) { { double xa_59 = Lib.Max((-40d), (J.Gn(M_world.YR_87, N.x0, ref S[49]) + (i_58 * 10d)));
double xb_60 = Lib.Min((J.Gn(M_world.YR_87, N.x1, ref S[50]) + 0.6d), ((J.Gn(M_world.YR_87, N.x0, ref S[51]) + (i_58 * 10d)) + 10d));
if ((xb_60 <= xa_59)) { continue;
}
Val a_61 = W_45((Val)(xa_59), (Val)((J.Zn(M_world.YR_87, ref S[52]) - 3.95d)), J.Get(M_world.YR_87, N.water, ref S[53]));
Val b_62 = W_45((Val)(xb_60), (Val)((J.Zn(M_world.YR_87, ref S[54]) + 3.95d)), J.Get(M_world.YR_87, N.water, ref S[55]));
Val w_63 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry(((J.Xn(b_62, ref S[56]) - J.Xn(a_61, ref S[57])) + 0.2d), (J.Zn(b_62, ref S[58]) - J.Zn(a_61, ref S[59]))), J.Get(self, N.waterM, ref S[60]));
_ = J.Set(J.Get(w_63, N.rotation, ref S[62]), N.x, ref S[63], ((-Math.PI) / 2d));
_ = J.M(J.Get(w_63, N.position, ref S[64]), N.set, ref S[65], ((J.Xn(a_61, ref S[66]) + J.Xn(b_62, ref S[67])) / 2d), J.Y(a_61, ref S[68]), ((J.Zn(a_61, ref S[69]) + J.Zn(b_62, ref S[70])) / 2d));
_ = J.C(lv_41, w_63);
Val ia_64 = W_45((Val)(xa_59), (Val)((J.Zn(M_world.YR_87, ref S[71]) - 4.05d)), J.Get(M_world.YR_87, N.iceY, ref S[72]));
Val ib_65 = W_45((Val)(xb_60), (Val)((J.Zn(M_world.YR_87, ref S[73]) + 4.05d)), J.Get(M_world.YR_87, N.iceY, ref S[74]));
Val ice_66 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(((J.Xn(ib_65, ref S[75]) - J.Xn(ia_64, ref S[76])) + 0.2d), 0.3d, (J.Zn(ib_65, ref S[77]) - J.Zn(ia_64, ref S[78]))), J.Get(self, N.iceM, ref S[79]));
_ = J.M(J.Get(ice_66, N.position, ref S[80]), N.set, ref S[81], ((J.Xn(ia_64, ref S[82]) + J.Xn(ib_65, ref S[83])) / 2d), (J.Yn(ia_64, ref S[84]) - 0.15d), ((J.Zn(ia_64, ref S[85]) + J.Zn(ib_65, ref S[86])) / 2d));
_ = J.C(lv_41, ice_66);
Val g_67 = J.O(L5, "seg", i_58, J.M(J.Get(w_63, N.position, ref S[87]), N.clone, ref S[88]), w_63, ice_66, 1d, 0d, ((J.N(J.Add((Val)(cy_44), J.Get(M_world.YR_87, N.@base, ref S[89]))) - J.Gn(M_world.YR_87, N.deep, ref S[90])) + 0.15d));
_ = J.M(J.Get(self, N.segs, ref S[91]), N.push, ref S[92], g_67);
_ = J.M(J.Get(self, N.objs, ref S[93]), N.push, ref S[94], g_67);
} } }
_ = J.Set(self, N.mouth, ref S[97], W_45((Val)((-41.5d)), J.Z(M_world.YR_87, ref S[95]), J.Get(M_world.YR_87, N.water, ref S[96])));
{ Val c_68 = W_45(J.X(J.Get(M_world.YR_87, N.pond, ref S[98]), ref S[99]), J.Z(J.Get(M_world.YR_87, N.pond, ref S[100]), ref S[101]), J.Get(M_world.YR_87, N.water, ref S[102]));
double rw_69 = ((J.Gn(J.Get(M_world.YR_87, N.pond, ref S[103]), N.r, ref S[104]) + 1.66d) * J.N(J.Get(J.Get(self, N.isl, ref S[105]), N.S, ref S[106])));
double ri_70 = ((J.Gn(J.Get(M_world.YR_87, N.pond, ref S[107]), N.r, ref S[108]) + 1.76d) * J.N(J.Get(J.Get(self, N.isl, ref S[109]), N.S, ref S[110])));
Val w_71 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(rw_69, 32d), J.Get(self, N.waterM, ref S[111]));
_ = J.Set(J.Get(w_71, N.rotation, ref S[113]), N.x, ref S[114], ((-Math.PI) / 2d));
_ = J.M(J.Get(w_71, N.position, ref S[115]), N.copy, ref S[116], c_68);
_ = J.C(lv_41, w_71);
Val ice_72 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(ri_70, ri_70, 0.3d, 32d), J.Get(self, N.iceM, ref S[117]));
_ = J.M(J.M(J.Get(ice_72, N.position, ref S[118]), N.copy, ref S[119], c_68), N.setY, ref S[120], ((cy_44 + J.Gn(M_world.YR_87, N.iceY, ref S[121])) - 0.15d));
_ = J.C(lv_41, ice_72);
_ = J.Set(self, N.pond, ref S[126], J.O(L6, "pond", J.M(c_68, N.clone, ref S[122]), w_71, ice_72, 1d, 0d, ((J.N(J.Add((Val)(cy_44), J.Get(M_world.YR_87, N.@base, ref S[123]))) - J.Gn(J.Get(M_world.YR_87, N.pond, ref S[124]), N.deep, ref S[125])) + 0.15d)));
_ = J.M(J.Get(self, N.objs, ref S[127]), N.push, ref S[128], J.Get(self, N.pond, ref S[129]));
_ = J.M(self, N.lamp, ref S[130], 0d, W_45(J.X(J.Get(M_world.YR_87, N.pond, ref S[131]), ref S[132]), J.Z(J.Get(M_world.YR_87, N.pond, ref S[133]), ref S[134]), (Val)((J.N(J.Get(M_world.YR_87, N.@base, ref S[135])) - J.Gn(J.Get(M_world.YR_87, N.pond, ref S[136]), N.deep, ref S[137])))), "pond");
}
{ Val top_73 = J.Add(J.Get(M_world.YR_87, N.@base, ref S[138]), J.Get(J.Get(M_world.YR_87, N.mesa, ref S[139]), N.h, ref S[140]));
Val foot_74 = J.Get(M_world.YR_87, N.water, ref S[141]);
double h_75 = (J.N(top_73) - J.N(foot_74));
double x_76 = ((J.Xn(J.Get(M_world.YR_87, N.mesa, ref S[142]), ref S[143]) - J.Gn(J.Get(M_world.YR_87, N.mesa, ref S[144]), N.r, ref S[145])) - 0.6d);
Val c_77 = W_45((Val)(x_76), J.Z(M_world.YR_87, ref S[146]), J.Add(foot_74, (Val)((h_75 / 2d))));
Val cv_78 = J.M(Lib.g_document, N.createElement, ref S[147], "canvas");
_ = J.Set(cv_78, N.width, ref S[148], 32d);
_ = J.Set(cv_78, N.height, ref S[149], 128d);
Val cx_79 = J.M(cv_78, N.getContext, ref S[150], "2d");
_ = J.Set(cx_79, N.fillStyle, ref S[151], "#5a9ad0");
_ = J.M(cx_79, N.fillRect, ref S[152], 0d, 0d, 32d, 128d);
{ double k_88 = 0d;
for (; (k_88 < 40d); k_88++) { { _ = J.Set(cx_79, N.fillStyle, ref S[153], string.Concat("rgba(230,245,255,", J.S((0.25d + (Lib.Random() * 0.4d))), ")"));
_ = J.M(cx_79, N.fillRect, ref S[154], (Lib.Random() * 32d), (Lib.Random() * 128d), (1d + (Lib.Random() * 2d)), (8d + (Lib.Random() * 24d)));
} } }
Val tex_80 = (Val)new Three.CanvasTexture(cv_78);
_ = J.Set(tex_80, N.wrapS, ref S[156], J.Set(tex_80, N.wrapT, ref S[155], Three.RepeatWrapping));
_ = J.M(J.Get(tex_80, N.repeat, ref S[157]), N.set, ref S[158], 1d, 2d);
_ = J.Set(tex_80, N.colorSpace, ref S[159], Three.SRGBColorSpace);
Val fm_81 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, tex_80, true, 0.85d, Three.DoubleSide, 1454666d)));
_ = J.Set(self, N.fallTex, ref S[160], tex_80);
Val sheet_82 = (Val)new Three.Mesh((Val)new Three.PlaneGeometry((3.2d * J.N(J.Get(J.Get(self, N.isl, ref S[161]), N.S, ref S[162]))), h_75), fm_81);
_ = J.M(J.Get(sheet_82, N.position, ref S[163]), N.copy, ref S[164], c_77);
_ = J.Set(J.Get(sheet_82, N.rotation, ref S[166]), N.y, ref S[167], (Math.PI / 2d));
_ = J.C(lv_41, sheet_82);
Val frozen_83 = J.C(lv_41, (Val)new Three.Group());
_ = J.M(J.Get(frozen_83, N.position, ref S[168]), N.set, ref S[169], (J.Xn(c_77, ref S[170]) - 0.3d), J.Add((Val)(cy_44), top_73), J.Z(c_77, ref S[171]));
{ double k_89 = 0d;
for (; (k_89 < 6d); k_89++) { { double ch_90 = (h_75 * (0.6d + (Lib.Random() * 0.4d)));
Val m_91 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 0.3d, ch_90, 5d), J.Get(self, N.iceM, ref S[172]));
_ = J.M(J.Get(m_91, N.position, ref S[173]), N.set, ref S[174], 0d, ((-ch_90) / 2d), ((-2d) + (k_89 * 0.8d)));
_ = J.M(frozen_83, N.add, ref S[175], m_91);
} } }
Val pool_84 = W_45(J.X(J.Get(M_world.YR_87, N.mesa, ref S[176]), ref S[177]), J.Z(J.Get(M_world.YR_87, N.mesa, ref S[178]), ref S[179]), J.Add(top_73, (Val)(0.05d)));
Val spring_85 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(2.6d, 18d), J.Get(self, N.waterM, ref S[180]));
_ = J.Set(J.Get(spring_85, N.rotation, ref S[182]), N.x, ref S[183], ((-Math.PI) / 2d));
_ = J.M(J.Get(spring_85, N.position, ref S[184]), N.copy, ref S[185], pool_84);
_ = J.C(lv_41, spring_85);
_ = J.Set(self, N.falls, ref S[187], J.O(L8, "falls", J.M(c_77, N.clone, ref S[186]), sheet_82, frozen_83, spring_85, 1d, 0d, J.Add((Val)(cy_44), top_73), J.Add((Val)(cy_44), foot_74)));
_ = J.M(J.Get(self, N.objs, ref S[188]), N.push, ref S[189], J.Get(self, N.falls, ref S[190]));
_ = J.M(J.A(J.A((-0.9d), 4.15d), J.A(0.9d, 6.55d), J.A((-0.9d), 8.95d), J.A(0.9d, 11.35d), J.A((-0.9d), 13.75d)), N.forEach, ref S[191], J.F2((_7, p7_0, i_94) => { Val z_92 = J.At(p7_0, 0d);
Val y_93 = J.At(p7_0, 1d);
Val p_95 = W_45((Val)(((J.Xn(J.Get(M_world.YR_87, N.mesa, ref S[192]), ref S[193]) - J.Gn(J.Get(M_world.YR_87, N.mesa, ref S[194]), N.r, ref S[195])) - 2.3d)), J.Add(J.Z(M_world.YR_87, ref S[196]), z_92), y_93);
Val m_96 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1d, 0.45d, 7d), J.Get(self, N.iceM, ref S[197]));
_ = J.M(J.M(J.Get(m_96, N.position, ref S[198]), N.copy, ref S[199], p_95), N.setY, ref S[200], (J.Yn(p_95, ref S[201]) - 0.22d));
_ = J.C(lv_41, m_96);
Val pf_97 = J.O(L9, J.X(p_95, ref S[202]), J.Z(p_95, ref S[203]), 1.4d, J.Y(p_95, ref S[204]), (J.Yn(p_95, ref S[205]) - 0.4d), false);
_ = J.M(J.Get(G_37, N.platforms, ref S[206]), N.push, ref S[207], pf_97);
_ = J.M(J.Get(self, N.ledges, ref S[208]), N.push, ref S[209], J.O(L10, m_96, pf_97, i_94));
return default(Val);
}));
_ = J.M(self, N.lamp, ref S[210], 1d, J.C(snap_43, M_world.P_134((Val)("year"), (J.Xn(J.Get(M_world.YR_87, N.mesa, ref S[211]), ref S[212]) + 2d), (J.Zn(J.Get(M_world.YR_87, N.mesa, ref S[213]), ref S[214]) + 4d), 0d)), "fire");
Val mc_86 = M_world.P_134((Val)("year"), J.Xn(J.Get(M_world.YR_87, N.mesa, ref S[215]), ref S[216]), J.Zn(J.Get(M_world.YR_87, N.mesa, ref S[217]), ref S[218]), 0d);
Val wc_87 = M_world.P_134((Val)("year"), J.Xn(J.Get(M_world.YR_87, N.wall, ref S[219]), ref S[220]), J.Zn(J.Get(M_world.YR_87, N.wall, ref S[221]), ref S[222]), 0d);
_ = J.M(M_world.colliders_141, N.push, ref S[223], J.O(L11, J.X(mc_86, ref S[224]), J.Z(mc_86, ref S[225]), (((J.Gn(J.Get(M_world.YR_87, N.mesa, ref S[226]), N.r, ref S[227]) + 1.2d) * J.N(J.Get(J.Get(self, N.isl, ref S[228]), N.S, ref S[229]))) - 0.45d), (J.N(J.Add((Val)(cy_44), top_73)) - 0.3d)), J.O(L11, J.X(wc_87, ref S[230]), J.Z(wc_87, ref S[231]), (((J.Gn(J.Get(M_world.YR_87, N.wall, ref S[232]), N.r, ref S[233]) + 1.2d) * J.N(J.Get(J.Get(self, N.isl, ref S[234]), N.S, ref S[235]))) - 0.45d), (J.N(J.Add(J.Add((Val)(cy_44), J.Get(M_world.YR_87, N.@base, ref S[236])), J.Get(J.Get(M_world.YR_87, N.wall, ref S[237]), N.h, ref S[238]))) - 0.3d)));
}
_ = J.M(self, N.stone, ref S[239], J.C(snap_43, M_world.P_134((Val)("year"), 6d, 26d, 0d)), 0d);
_ = J.M(self, N.stone, ref S[240], J.C(snap_43, M_world.P_134((Val)("year"), 10d, (-22d), 0d)), 0d);
_ = J.M(self, N.stone, ref S[241], J.C(snap_43, M_world.P_134((Val)("year"), J.Xn(J.Get(M_world.YR_87, N.mesa, ref S[242]), ref S[243]), (J.Zn(J.Get(M_world.YR_87, N.mesa, ref S[244]), ref S[245]) - 4d), 0d)), ((-Math.PI) / 2d));
_ = J.M(self, N.stone, ref S[246], J.C(snap_43, M_world.P_134((Val)("year"), J.Xn(J.Get(M_world.YR_87, N.wall, ref S[247]), ref S[248]), J.Zn(J.Get(M_world.YR_87, N.wall, ref S[249]), ref S[250]), 0d)), ((-Math.PI) / 2d), J.O(L12, true));
{ Val isl_98 = J.M(M_world.ISLANDS_116, N.find, ref S[251], J.F1((_8, i_100) => (Val)(J.Eq(J.Get(i_100, N.id, ref S[252]), (Val)("yearW")))));
Val Wc_99 = J.Set(self, N.wIslet, ref S[256], J.C(snap_43, (Val)new Three.Vector3(J.Get(isl_98, N.cx, ref S[253]), (J.Gn(isl_98, N.cy, ref S[254]) + 4d), J.Get(isl_98, N.cz, ref S[255]))));
_ = J.M(self, N.stone, ref S[257], J.C(snap_43, J.M(J.M(Wc_99, N.clone, ref S[258]), N.add, ref S[259], J.M(v3_27, N.set, ref S[260], (-1d), 0d, (-3.5d)))), (Math.PI / 2d), J.O(L12, true));
_ = J.M(self, N.lamp, ref S[261], 2d, J.C(snap_43, J.M(J.M(Wc_99, N.clone, ref S[262]), N.add, ref S[263], J.M(v3_27, N.set, ref S[264], (-3d), 0d, 3d))), "fire");
}
_ = J.M(self, N.stone, ref S[265], J.C(snap_43, M_world.P_134((Val)("year"), 22d, 24d, 0d)), 0d);
{ double wx_101 = default(double);
double wz_102 = default(double);
wx_101 = J.Xn(J.Get(M_world.YR_87, N.wall, ref S[266]), ref S[267]);
wz_102 = J.Zn(J.Get(M_world.YR_87, N.wall, ref S[268]), ref S[269]);
_ = J.M(J.A(J.A((-0.45d), 9.2d, 2.4d), J.A((-0.15d), 8.8d, 4.8d), J.A(0.15d, 8.4d, 7.2d), J.A(0.45d, 7.9d, 9.6d)), N.forEach, ref S[270], J.F1((_9, p9_0) => { Val a_103 = J.At(p9_0, 0d);
Val r_104 = J.At(p9_0, 1d);
Val h_105 = J.At(p9_0, 2d);
return J.M(self, N.flower, ref S[271], J.C(snap_43, M_world.P_134((Val)("year"), (wx_101 + (Lib.Cos(J.N(a_103)) * J.N(r_104))), (wz_102 + (Lib.Sin(J.N(a_103)) * J.N(r_104))), 0d)), h_105); }));
}
{ Arr t8 = (kept236 ??= J.It(J.A((-14d), 8d))); for (int it8 = 0; it8 < t8.n; it8++) { Val x_106 = t8.a[it8];
{ { Arr t9 = (kept237 ??= J.It(J.A((-2.4d), 0d, 2.4d))); for (int it9 = 0; it9 < t9.n; it9++) { Val dz_107 = t9.a[it9];
{ _ = J.M(self, N.lily, ref S[272], W_45(J.Add(x_106, (Val)((J.N(dz_107) * 0.3d))), J.Add(J.Z(M_world.YR_87, ref S[273]), dz_107), J.Add(J.Get(M_world.YR_87, N.water, ref S[274]), (Val)(0.12d))));
} } }
} } }
{ Val O_108 = J.C(snap_43, M_world.P_134((Val)("year"), (-16d), 26d, 0d));
double H_109 = 7.5d;
_ = J.Set(self, N.oakC, ref S[276], J.M(O_108, N.clone, ref S[275]));
Val g_110 = J.C(lv_41, (Val)new Three.Group());
_ = J.M(J.Get(g_110, N.position, ref S[277]), N.copy, ref S[278], O_108);
Val low_111 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 2.1d, (H_109 - 0.2d), 9d), J.Get(self, N.barkM, ref S[279]));
_ = J.Set(J.Get(low_111, N.position, ref S[281]), N.y, ref S[282], ((H_109 - 0.2d) / 2d));
_ = J.M(g_110, N.add, ref S[283], low_111);
{ double k_119 = 0d;
for (; (k_119 < 3d); k_119++) { { double a_120 = (((k_119 / 3d) * 6.283d) + 0.5d);
Val p_121 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.3d, 2.6d, 5d), J.Get(self, N.barkM, ref S[284]));
_ = J.M(J.Get(p_121, N.position, ref S[285]), N.set, ref S[286], (Lib.Cos(a_120) * 1.25d), (H_109 + 1.1d), (Lib.Sin(a_120) * 1.25d));
_ = J.M(g_110, N.add, ref S[287], p_121);
} } }
Val up_112 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.1d, 1.45d, 4d, 9d), J.Get(self, N.barkM, ref S[288]));
_ = J.Set(J.Get(up_112, N.position, ref S[290]), N.y, ref S[291], (H_109 + 4.3d));
_ = J.M(g_110, N.add, ref S[292], up_112);
Val floor_113 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.4d, 1.4d, 0.25d, 9d), J.Get(self, N.darkM, ref S[293]));
_ = J.Set(J.Get(floor_113, N.position, ref S[295]), N.y, ref S[296], (H_109 - 0.1d));
_ = J.M(g_110, N.add, ref S[297], floor_113);
Val om_114 = M_flora.leafMat_17(J.O(L13, 4889146d));
Val crown_115 = (Val)new Three.Group();
_ = J.Set(J.Get(crown_115, N.position, ref S[299]), N.y, ref S[300], (H_109 + 6.5d));
_ = J.M(g_110, N.add, ref S[301], crown_115);
{ double k_122 = 0d;
for (; (k_122 < 5d); k_122++) { { Val m_123 = (Val)new Three.Mesh(M_flora.clump_31(420d, 0.13d), om_114);
_ = J.M(J.Get(m_123, N.scale, ref S[302]), N.setScalar, ref S[303], (3d + ((k_122 % 3d) * 0.4d)));
_ = J.Set(m_123, N.castShadow, ref S[304], true);
double a_124 = ((k_122 / 5d) * 6.283d);
_ = J.M(J.Get(m_123, N.position, ref S[305]), N.set, ref S[306], (Lib.Cos(a_124) * 2.4d), (k_122 % 2d), (Lib.Sin(a_124) * 2.4d));
_ = J.M(crown_115, N.add, ref S[307], m_123);
} } }
Val ob_116 = (Val)new Three.Group();
_ = J.M(crown_115, N.add, ref S[308], ob_116);
_ = J.M(J.Get(self, N.objs, ref S[309]), N.push, ref S[310], J.O(L14, "tree", J.M(O_108, N.clone, ref S[311]), crown_115, om_114, ob_116, 1d, 0.4d, (Val)new Three.Color(4889146d)));
_ = J.M(M_world.colliders_141, N.push, ref S[312], J.O(L11, J.X(O_108, ref S[313]), J.Z(O_108, ref S[314]), 1.7d, ((J.Yn(O_108, ref S[315]) + H_109) - 0.4d)), J.O(L15, J.X(O_108, ref S[316]), J.Z(O_108, ref S[317]), 1.5d, ((J.Yn(O_108, ref S[318]) + H_109) + 2.4d), ((J.Yn(O_108, ref S[319]) + H_109) + 6.4d)));
_ = J.M(J.Get(G_37, N.platforms, ref S[320]), N.push, ref S[321], J.O(L9, J.X(O_108, ref S[322]), J.Z(O_108, ref S[323]), 1.6d, (J.Yn(O_108, ref S[324]) + H_109), ((J.Yn(O_108, ref S[325]) + H_109) - 0.4d), true));
_ = J.Set(self, N.pile, ref S[327], J.M(self, N.pileAt, ref S[326], J.C(snap_43, M_world.P_134((Val)("year"), (-16d), (26d + 2.4d), 0d))));
Val Q_117 = J.Get(G_37, N.quests, ref S[328]);
Val bp_118 = J.M(J.M(O_108, N.clone, ref S[329]), N.setY, ref S[330], (J.Yn(O_108, ref S[331]) + H_109));
_ = J.SetK(J.Get(Q_117, N.blossoms, ref S[336]), "year-oak", J.New((Val)M_quests.Blossom_17, "year-oak", "year", J.M(J.M(bp_118, N.clone, ref S[333]), N.setY, ref S[334], (J.Yn(bp_118, ref S[335]) + 1.3d)), s_38));
_ = J.M(J.Get(Q_117, N.summits, ref S[337]), N.push, ref S[338], J.New((Val)M_quests.Summit_26, "year-oak", bp_118, 1.6d));
_ = J.Set(Q_117, N.all, ref S[340], Lib.Object_values(J.Get(Q_117, N.blossoms, ref S[339])));
}
_ = J.Set(self, N.heart, ref S[341], J.New((Val)M_entities.Heart_88, M_world.P_134((Val)("year"), 0d, 4d, 0d), s_38, 1d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[342]), N.mat, ref S[343]), N.color, ref S[344]), N.setHex, ref S[345], 14729328d);
Val R_46 = mulberry_35(3079d);
Val keep_47 = J.A(J.A(0d, 40d), J.A(0d, 4d), J.A(6d, 26d), J.A(10d, (-22d)), J.A((-16d), 26d), J.A(22d, 24d), J.A(18d, 16d), J.A((-4d), 38d), J.A(4d, 38d), J.A((-8d), 36d), J.A(8d, 36d));
{ double i_125 = 0d;
for (; ((i_125 < 160d) && (J.Len(J.Get(self, N.trees, ref S[347])) < 42d)); i_125++) { { double lx_128 = default(double);
double lz_129 = default(double);
double a_126 = (J.N(J.C(R_46)) * 6.283d);
double dd_127 = (8d + (J.N(J.C(R_46)) * 28d));
lx_128 = (Lib.Cos(a_126) * dd_127);
lz_129 = (Lib.Sin(a_126) * dd_127);
if ((((((J.T(J.M(keep_47, N.some, ref S[348], J.F1((_10, p10_0) => { Val x_130 = J.At(p10_0, 0d);
Val z_131 = J.At(p10_0, 1d);
return (Val)((Lib.Hypot((lx_128 - J.N(x_130)), (lz_129 - J.N(z_131))) < 7d)); }))) || (Math.Abs((lz_129 - J.Zn(M_world.YR_87, ref S[350]))) < 7d)) || (Lib.Hypot((lx_128 - J.Xn(J.Get(M_world.YR_87, N.pond, ref S[355]), ref S[356])), (lz_129 - J.Zn(J.Get(M_world.YR_87, N.pond, ref S[357]), ref S[358]))) < 13d)) || (Lib.Hypot((lx_128 - J.Xn(J.Get(M_world.YR_87, N.mesa, ref S[363]), ref S[364])), (lz_129 - J.Zn(J.Get(M_world.YR_87, N.mesa, ref S[365]), ref S[366]))) < 11d)) || (Lib.Hypot((lx_128 - J.Xn(J.Get(M_world.YR_87, N.wall, ref S[371]), ref S[372])), (lz_129 - J.Zn(J.Get(M_world.YR_87, N.wall, ref S[373]), ref S[374]))) < 12d)) || (Lib.Hypot((lx_128 - 18d), (lz_129 - 16d)) < 10d))) { continue;
}
_ = J.M(self, N.tree, ref S[375], J.C(snap_43, M_world.P_134((Val)("year"), lx_128, lz_129, 0d)), R_46);
} } }
Val foes_48 = J.M(J.A(J.A(14d, 30d, 0d), J.A((-10d), 12d, 0d), J.A((-20d), (-22d), 1d), J.A(16d, (-22d), 0d), J.A((-26d), 26d, 0d), J.A(20d, 2d, 1d)), N.map, ref S[376], J.F1((_11, p11_0) => { Val x_132 = J.At(p11_0, 0d);
Val z_133 = J.At(p11_0, 1d);
Val k_134 = J.At(p11_0, 2d);
Val g_135 = (J.T(k_134) ? J.New((Val)M_entities.Gloomwing_78, M_world.P_134((Val)("year"), J.N(x_132), J.N(z_133), 3d), s_38, "year") : J.New((Val)M_entities.Gloomling_70, M_world.P_134((Val)("year"), J.N(x_132), J.N(z_133), 0d), s_38, "year"));
_ = J.Set(J.Get(J.Get(g_135, N.obj, ref S[379]), N.userData, ref S[380]), N.level, ref S[381], "year");
return g_135;
}));
_ = J.MN(J.Get(G_37, N.gloomlings, ref S[382]), N.push, ref S[383], J.A0().AddAll(foes_48));
return default(Val);
}
public static Val Year_33_stone(Val self, Val base_136, Val yaw_137, Val p12_2) { Val o_138 = J.Def(p12_2) ? p12_2 : (Val)J.O0();
Val g_139 = default(Val);
g_139 = J.M(self, N.lv, ref S[384], (Val)new Three.Group());
_ = J.M(J.Get(g_139, N.position, ref S[385]), N.copy, ref S[386], base_136);
_ = J.Set(J.Get(g_139, N.rotation, ref S[388]), N.y, ref S[389], yaw_137);
double i_140 = J.Len(J.Get(self, N.stones, ref S[390]));
Val body_141 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.5d, 3d, 0.9d), J.Get(self, N.stoneM, ref S[391]));
_ = J.Set(J.Get(body_141, N.position, ref S[393]), N.y, ref S[394], 1.4d);
_ = J.M(g_139, N.add, ref S[395], body_141);
Val cap_142 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.2d, 0.95d, 0.7d, 4d), J.Get(self, N.darkM, ref S[396]));
_ = J.Set(J.Get(cap_142, N.position, ref S[398]), N.y, ref S[399], 3.2d);
_ = J.Set(J.Get(cap_142, N.rotation, ref S[401]), N.y, ref S[402], (Math.PI / 4d));
_ = J.M(g_139, N.add, ref S[403], cap_142);
Val glyphs_143 = J.M(ORDER_31, N.map, ref S[404], J.F2((_13, k_145, j_146) => { Val m_147 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.2d, 10d), (Val)new Three.MeshBasicMaterial(J.O(L13, J.Get(J.GetK(SEA_29, k_145), N.col, ref S[405]))));
double a_148 = (((J.N(j_146) * Math.PI) / 2d) + (Math.PI / 2d));
_ = J.M(J.Get(m_147, N.position, ref S[406]), N.set, ref S[407], (Lib.Cos(a_148) * 0.38d), (2.1d + (Lib.Sin(a_148) * 0.38d)), 0.46d);
_ = J.M(g_139, N.add, ref S[408], m_147);
return m_147;
}));
if (J.T(J.Get(o_138, N.wind, ref S[409]))) { Val ar_149 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.28d, 0.8d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L13, J.Get(J.Get(SEA_29, N.autumn, ref S[410]), N.col, ref S[411]))));
_ = J.Set(J.Get(ar_149, N.rotation, ref S[413]), N.x, ref S[414], (Math.PI / 2d));
_ = J.M(J.Get(ar_149, N.position, ref S[415]), N.set, ref S[416], 0d, 0.9d, 0.5d);
_ = J.M(g_139, N.add, ref S[417], ar_149);
}
Val gem_144 = M_fx.glowSprite_24((Val)(16777215d), 1.6d, 0.7d);
_ = J.Set(J.Get(gem_144, N.position, ref S[419]), N.y, ref S[420], 3.8d);
_ = J.M(g_139, N.add, ref S[421], gem_144);
_ = J.M(M_world.colliders_141, N.push, ref S[422], J.O(L11, J.X(base_136, ref S[423]), J.Z(base_136, ref S[424]), 0.95d, (J.Yn(base_136, ref S[425]) + 3.4d)));
_ = J.M(J.Get(self, N.stones, ref S[426]), N.push, ref S[427], J.O(L16, i_140, J.M(base_136, N.clone, ref S[428]), J.M(J.M(base_136, N.clone, ref S[429]), N.setY, ref S[430], (J.Yn(base_136, ref S[431]) + 1.8d)), (Val)new Three.Vector3(Lib.Sin(J.N(yaw_137)), 0d, Lib.Cos(J.N(yaw_137))), !!J.T(J.Get(o_138, N.wind, ref S[432])), g_139, glyphs_143, gem_144));
return default(Val);
}
public static Val Year_33_lamp(Val self, Val i_150, Val pos_151, Val how_152) { Val b_153 = J.New((Val)M_entities.Brazier_49, ("year" + J.S(i_150)), pos_151, J.Get(J.Get(self, N.G, ref S[433]), N.scene, ref S[434]));
_ = J.Set(J.Get(J.Get(b_153, N.obj, ref S[437]), N.userData, ref S[438]), N.level, ref S[439], "year");
_ = J.SetK(J.Get(self, N.lamps, ref S[442]), i_150, J.O(L17, i_150, J.M(pos_151, N.clone, ref S[441]), how_152, b_153));
return default(Val);
}
public static Val Year_33_flower(Val self, Val base_154, Val h_155, Val p15_2) { Val keep_156 = J.Def(p15_2) ? p15_2 : (Val)(true);
Val g_157 = J.M(self, N.lv, ref S[443], (Val)new Three.Group());
_ = J.M(J.Get(g_157, N.position, ref S[444]), N.copy, ref S[445], base_154);
Val stem_158 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.14d, 0.22d, 1d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 5933626d, true))));
_ = J.Set(J.Get(stem_158, N.position, ref S[447]), N.y, ref S[448], 0.5d);
_ = J.M(g_157, N.add, ref S[449], stem_158);
Val head_159 = (Val)new Three.Group();
_ = J.M(g_157, N.add, ref S[450], head_159);
Val petals_160 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L19, 16762928d, true, Three.DoubleSide)));
Val disc_161 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.75d, 0.6d, 0.3d, 12d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, 6963232d, true))));
_ = J.M(head_159, N.add, ref S[451], disc_161);
{ double k_165 = 0d;
for (; (k_165 < 12d); k_165++) { { double a_166 = ((k_165 / 12d) * 6.283d);
Val p_167 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.55d, 0.06d, 0.3d), petals_160);
_ = J.M(J.Get(p_167, N.position, ref S[452]), N.set, ref S[453], (Lib.Cos(a_166) * 1d), 0.05d, (Lib.Sin(a_166) * 1d));
_ = J.Set(J.Get(p_167, N.rotation, ref S[455]), N.y, ref S[456], (-a_166));
_ = J.M(head_159, N.add, ref S[457], p_167);
} } }
Val leaf_162 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.5d, 6d, 4d), J.Get(stem_158, N.material, ref S[458]));
_ = J.M(J.Get(leaf_162, N.scale, ref S[459]), N.set, ref S[460], 1.4d, 0.15d, 0.6d);
_ = J.M(J.Get(leaf_162, N.position, ref S[461]), N.set, ref S[462], 0.5d, 0.4d, 0d);
_ = J.M(g_157, N.add, ref S[463], leaf_162);
Val pf_163 = J.O(L9, J.X(base_154, ref S[464]), J.Z(base_154, ref S[465]), 1.5d, J.Add(J.Y(base_154, ref S[466]), h_155), (J.N(J.Add(J.Y(base_154, ref S[467]), h_155)) - 0.4d), false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[468]), N.platforms, ref S[469]), N.push, ref S[470], pf_163);
Val f_164 = J.O(L20, "flower", J.M(base_154, N.clone, ref S[471]), g_157, stem_158, head_159, petals_160, leaf_162, h_155, 0.4d, pf_163);
if (J.T(keep_156)) { _ = J.M(J.Get(self, N.flowers, ref S[472]), N.push, ref S[473], f_164);
}
_ = J.M(J.Get(self, N.objs, ref S[474]), N.push, ref S[475], f_164);
return f_164;
}
public static Val Year_33_pileAt(Val self, Val pos_168) { Val pm_169 = J.M(self, N.lv, ref S[476], (Val)new Three.Group());
_ = J.M(J.Get(pm_169, N.position, ref S[477]), N.copy, ref S[478], pos_168);
Val L_170(Val c_172) => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L18, c_172, true)));
{ double k_173 = 0d;
for (; (k_173 < 14d); k_173++) { { Val m_174 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((0.5d + (Lib.Random() * 0.3d)), 0d), L_170(J.At(J.A(14711338d, 14196784d, 13126186d), (k_173 % 3d))));
_ = J.M(J.Get(m_174, N.position, ref S[479]), N.set, ref S[480], ((Lib.Random() - 0.5d) * 2.4d), (0.25d + (Lib.Random() * 0.3d)), ((Lib.Random() - 0.5d) * 2.4d));
_ = J.Set(J.Get(m_174, N.scale, ref S[482]), N.y, ref S[483], 0.55d);
_ = J.M(pm_169, N.add, ref S[484], m_174);
} } }
Val o_171 = J.O(L21, "pile", J.M(pos_168, N.clone, ref S[485]), pm_169, 0d, J.O(L22, J.X(pos_168, ref S[486]), J.Z(pos_168, ref S[487]), 1.7d, (J.Yn(pos_168, ref S[488]) + 0.35d), (J.Yn(pos_168, ref S[489]) - 0.05d), false, BOUNCE_26));
_ = J.M(J.Get(J.Get(self, N.G, ref S[490]), N.platforms, ref S[491]), N.push, ref S[492], J.Get(o_171, N.pf, ref S[493]));
_ = J.M(J.Get(self, N.objs, ref S[494]), N.push, ref S[495], o_171);
return o_171;
}
public static Val Year_33_lily(Val self, Val at_175) { Val m_176 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.5d, 1.5d, 0.12d, 12d, 1d, false, 0.3d, 5.8d), J.Get(self, N.lilyM, ref S[496]));
_ = J.M(J.Get(m_176, N.position, ref S[497]), N.copy, ref S[498], at_175);
_ = J.M(self, N.lv, ref S[499], m_176);
Val fl_177 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.28d, 0d), (Val)new Three.MeshBasicMaterial(J.O(L13, 16756944d)));
_ = J.M(J.Get(fl_177, N.position, ref S[500]), N.set, ref S[501], 0.5d, 0.2d, 0.3d);
_ = J.M(m_176, N.add, ref S[502], fl_177);
Val pf_178 = J.O(L9, J.X(at_175, ref S[503]), J.Z(at_175, ref S[504]), 1.5d, (J.Yn(at_175, ref S[505]) + 0.06d), (J.Yn(at_175, ref S[506]) - 0.34d), false);
_ = J.M(J.Get(J.Get(self, N.G, ref S[507]), N.platforms, ref S[508]), N.push, ref S[509], pf_178);
Val l_179 = J.O(L21, "lily", J.M(at_175, N.clone, ref S[510]), m_176, 0d, pf_178);
_ = J.M(J.Get(self, N.lilies, ref S[511]), N.push, ref S[512], l_179);
_ = J.M(J.Get(self, N.objs, ref S[513]), N.push, ref S[514], l_179);
return default(Val);
}
public static Val Year_33_tree(Val self, Val base_180, Val R_181) { Val g_182 = J.M(self, N.lv, ref S[515], (Val)new Three.Group());
_ = J.M(J.Get(g_182, N.position, ref S[516]), N.copy, ref S[517], base_180);
_ = J.Set(J.Get(g_182, N.rotation, ref S[519]), N.y, ref S[520], (J.N(J.C(R_181)) * 6.283d));
double h_183 = (3.4d + (J.N(J.C(R_181)) * 2d));
Val tr_184 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.28d, 0.45d, h_183, 6d), J.Get(self, N.barkM, ref S[521]));
_ = J.Set(J.Get(tr_184, N.position, ref S[523]), N.y, ref S[524], (h_183 / 2d));
_ = J.M(g_182, N.add, ref S[525], tr_184);
{ double k_190 = 0d;
for (; (k_190 < 3d); k_190++) { { Val b_191 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.06d, 0.12d, 1.8d, 4d), J.Get(self, N.barkM, ref S[526]));
double a_192 = ((k_190 / 3d) * 6.283d);
_ = J.M(J.Get(b_191, N.position, ref S[527]), N.set, ref S[528], (Lib.Cos(a_192) * 0.5d), (h_183 - 0.2d), (Lib.Sin(a_192) * 0.5d));
_ = J.M(J.Get(b_191, N.rotation, ref S[529]), N.set, ref S[530], (Lib.Sin(a_192) * 0.7d), 0d, ((-Lib.Cos(a_192)) * 0.7d));
_ = J.M(g_182, N.add, ref S[531], b_191);
} } }
Val mat_185 = M_flora.leafMat_17(J.O(L13, 4889146d));
Val crown_186 = (Val)new Three.Group();
_ = J.Set(J.Get(crown_186, N.position, ref S[533]), N.y, ref S[534], (h_183 + 0.6d));
_ = J.M(g_182, N.add, ref S[535], crown_186);
{ double k_193 = 0d;
for (; (k_193 < 3d); k_193++) { { Val m_194 = (Val)new Three.Mesh(M_flora.clump_31(170d, 0.21d), mat_185);
_ = J.M(J.Get(m_194, N.scale, ref S[536]), N.setScalar, ref S[537], (1.45d + (J.N(J.C(R_181)) * 0.6d)));
_ = J.Set(m_194, N.castShadow, ref S[538], true);
_ = J.M(J.Get(m_194, N.position, ref S[539]), N.set, ref S[540], ((J.N(J.C(R_181)) - 0.5d) * 1.6d), (J.N(J.C(R_181)) * 0.8d), ((J.N(J.C(R_181)) - 0.5d) * 1.6d));
_ = J.M(crown_186, N.add, ref S[541], m_194);
} } }
Val bloom_187 = (Val)new Three.Group();
_ = J.M(crown_186, N.add, ref S[542], bloom_187);
Val pink_188 = (Val)new Three.MeshBasicMaterial(J.O(L13, 16761048d));
{ double k_195 = 0d;
for (; (k_195 < 7d); k_195++) { { Val m_196 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(0.16d, 0d), pink_188);
_ = J.M(J.Get(m_196, N.position, ref S[543]), N.set, ref S[544], ((J.N(J.C(R_181)) - 0.5d) * 2.6d), ((J.N(J.C(R_181)) - 0.2d) * 1.4d), ((J.N(J.C(R_181)) - 0.5d) * 2.6d));
_ = J.M(bloom_187, N.add, ref S[545], m_196);
} } }
_ = J.M(M_world.colliders_141, N.push, ref S[546], J.O(L23, J.X(base_180, ref S[547]), J.Z(base_180, ref S[548]), 0.55d));
Val t_189 = J.O(L14, "tree", J.M(base_180, N.clone, ref S[549]), crown_186, mat_185, bloom_187, 1d, J.C(R_181), (Val)new Three.Color(4889146d));
_ = J.M(J.Get(self, N.trees, ref S[550]), N.push, ref S[551], t_189);
_ = J.M(J.Get(self, N.objs, ref S[552]), N.push, ref S[553], t_189);
return default(Val);
}
public static Val Year_33_get_season(Val self) { return J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[554]), N.state, ref S[555]), N.year, ref S[556]), N.season, ref S[557]);
}
public static Val Year_33_stoneOf(Val self, Val i_197) { return (J.T(out Val t30, J.GetK(J.Get(self, N.stones, ref S[558]), i_197)) ? t30 : Val.Null);
}
public static Val Year_33_windStone(Val self) { Val S_198 = J.Get(J.Get(J.Get(self, N.G, ref S[559]), N.state, ref S[560]), N.year, ref S[561]);
Val st_199 = J.GetK(J.Get(self, N.stones, ref S[562]), J.Get(S_198, N.from, ref S[563]));
return ((J.Eq(J.Get(S_198, N.season, ref S[564]), (Val)("autumn")) && J.T((J.NN(out Val t31, st_199) ? J.Get(t31, N.wind, ref S[565]) : default(Val)))) ? st_199 : Val.Null);
}
public static Val Year_33_canBurn(Val self, Val l_200) { Val s_201 = J.Get(self, N.season, ref S[566]);
if ((J.Eq(s_201, (Val)("spring")) || J.Eq(s_201, (Val)("winter")))) { return (Val)(false);
}
if ((J.Eq(J.Get(l_200, N.how, ref S[567]), (Val)("pond")) && wet_32(J.Get(J.Get(self, N.pond, ref S[568]), N.sea, ref S[569])))) { return (Val)(false);
}
return (Val)(true);
}
public static Val Year_33_tintOf(Val self, Val sea_202) { Val d_203 = J.GetK(SEA_29, sea_202);
Val c_204 = (Val)new Three.Color(J.At(J.Get(d_203, N.tint, ref S[570]), 0d));
return (Val)new Three.Vector4(J.Get(c_204, N.r, ref S[571]), J.Get(c_204, N.g, ref S[572]), J.Get(c_204, N.b, ref S[573]), J.At(J.Get(d_203, N.tint, ref S[574]), 1d));
}
public static Val Year_33_look(Val self, Val sea_205) { Val d_206 = J.GetK(SEA_29, sea_205);
_ = Lib.Object_assign(J.Get(M_levels.LOOK_15, N.year, ref S[575]), J.O(L24, J.Get(d_206, N.top, ref S[576]), J.Get(d_206, N.hor, ref S[577]), J.Get(d_206, N.fog, ref S[578]), J.Get(d_206, N.sun, ref S[579]), J.Get(d_206, N.hemi, ref S[580]), J.Get(d_206, N.sea, ref S[581]), J.Get(d_206, N.weather, ref S[582])));
return default(Val);
}
public static Val Year_33_setSeason(Val self, Val sea_207, Val from_208, Val quiet_209) { Val G_210 = J.Get(self, N.G, ref S[583]);
Val S_211 = J.Get(J.Get(G_210, N.state, ref S[584]), N.year, ref S[585]);
Val prev_212 = J.Get(S_211, N.season, ref S[586]);
_ = J.Set(S_211, N.season, ref S[587], sea_207);
_ = J.Set(S_211, N.from, ref S[589], (J.NN(out Val t32, (J.NN(out Val t33, from_208) ? J.Get(t33, N.i, ref S[588]) : default(Val))) ? t32 : (Val)((-1d))));
_ = J.M(self, N.look, ref S[590], sea_207);
Val c_213 = (J.T(from_208) ? J.M((J.T(out Val t34, J.Get(from_208, N.pos, ref S[591])) ? t34 : from_208), N.clone, ref S[592]) : M_world.P_134((Val)("year"), 0d, 0d, 0d));
_ = J.M(J.Get(J.Get(M_shaders.SEASON_5, N.from, ref S[593]), N.value, ref S[594]), N.copy, ref S[595], (J.T(quiet_209) ? J.M(self, N.tintOf, ref S[596], sea_207) : J.Get(J.Get(M_shaders.SEASON_5, N.to, ref S[597]), N.value, ref S[598])));
_ = J.M(J.Get(J.Get(M_shaders.SEASON_5, N.to, ref S[599]), N.value, ref S[600]), N.copy, ref S[601], J.M(self, N.tintOf, ref S[602], sea_207));
if (J.T(quiet_209)) { _ = J.Set(self, N.wave, ref S[603], Val.Null);
_ = J.M(J.Get(J.Get(M_shaders.SEASON_5, N.wave, ref S[604]), N.value, ref S[605]), N.set, ref S[606], J.X(c_213, ref S[607]), J.Z(c_213, ref S[608]), 1000000000d);
{ Arr t35 = J.It(J.Get(self, N.objs, ref S[609])); for (int it35 = 0; it35 < t35.n; it35++) { Val o_217 = t35.a[it35];
{ _ = J.Set(o_217, N.sea, ref S[610], sea_207);
_ = J.M(self, N.snapObj, ref S[611], o_217);
} } }
_ = J.M(self, N.flags, ref S[612]);
return default(Val);
}
_ = J.Set(self, N.wave, ref S[613], J.O(L25, c_213, 0d));
_ = J.M(J.Get(J.Get(M_shaders.SEASON_5, N.wave, ref S[614]), N.value, ref S[615]), N.set, ref S[616], J.X(c_213, ref S[617]), J.Z(c_213, ref S[618]), 0d);
Val d_214 = J.GetK(SEA_29, sea_207);
_ = M_audio.sfx_20(J.GetK(J.O(L0, "splash", "brazier", "windmill", "ice"), sea_207), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_input.rumble_8(0.4d, 0.4d, 200d);
if (J.NN(out Val t36, J.Get(G_210, N.shake, ref S[619]))) { _ = J.CS(t36, G_210, 0.15d); }
_ = M_fx.burst_22(J.M(J.M(c_213, N.clone, ref S[620]), N.setY, ref S[621], (J.Yn(c_213, ref S[622]) + 2d)), J.O(L26, 50d, J.Get(d_214, N.col, ref S[623]), 9d, 1d, 0.5d, 2d));
Val ring_215 = (Val)new Three.Mesh((Val)new Three.RingGeometry(0.85d, 1d, 48d), (Val)new Three.MeshBasicMaterial(J.O(L27, J.Get(d_214, N.col, ref S[624]), true, 0.8d, Three.DoubleSide, false)));
_ = J.Set(J.Get(ring_215, N.rotation, ref S[626]), N.x, ref S[627], ((-Math.PI) / 2d));
_ = J.M(J.M(J.Get(ring_215, N.position, ref S[628]), N.copy, ref S[629], c_213), N.setY, ref S[630], (J.Yn(c_213, ref S[631]) + 0.3d));
_ = J.Set(J.Get(ring_215, N.userData, ref S[633]), N.level, ref S[634], "year");
_ = J.M(J.Get(G_210, N.scene, ref S[635]), N.add, ref S[636], ring_215);
_ = J.M(J.Get(self, N.rings, ref S[637]), N.push, ref S[638], ring_215);
if (J.Eq(J.Get(G_210, N.level, ref S[639]), (Val)("year"))) { if (!J.T(J.GetK(J.Get(J.Get(G_210, N.state, ref S[640]), N.seen, ref S[641]), ("year-" + J.S(sea_207))))) { _ = J.M(G_210, N.hintOnce, ref S[642], ("year-" + J.S(sea_207)), J.Get(d_214, N.line, ref S[643]), 7d);
} else { _ = J.M(J.Get(G_210, N.ui, ref S[644]), N.hint, ref S[645], J.Get(d_214, N.name, ref S[646]), 1.5d);
}
}
_ = J.SetK(J.Get(self, N.seenAt, ref S[649]), sea_207, J.Get(G_210, N.time, ref S[648]));
Val ts_216 = J.M(ORDER_31, N.map, ref S[650], J.F1((_27, k_218) => J.GetK(J.Get(self, N.seenAt, ref S[651]), k_218)));
if ((J.T(J.M(ts_216, N.every, ref S[652], J.F1((_28, x_219) => (Val)(!J.Eq(x_219, default(Val)))))) && ((J.N(Lib.Math_maxN(J.A0().AddAll(ts_216))) - J.N(Lib.Math_minN(J.A0().AddAll(ts_216)))) <= FEAT_T_25))) { _ = J.Set(self, N.fourAt, ref S[654], J.Get(G_210, N.time, ref S[653]));
}
{ Arr t40 = J.It(J.Get(self, N.onSeason, ref S[655])); for (int it40 = 0; it40 < t40.n; it40++) { Val f_220 = t40.a[it40];
{ _ = J.C(f_220, sea_207, prev_212, c_213);
} } }
_ = J.M(G_210, N.save, ref S[656]);
return default(Val);
}
public static Val Year_33_reached(Val self, Val p_221) { Val w_222 = J.Get(self, N.wave, ref S[657]);
return (Val)((!J.T(w_222) || (Lib.Hypot((J.Xn(p_221, ref S[665]) - J.Xn(J.Get(w_222, N.c, ref S[666]), ref S[667])), (J.Zn(p_221, ref S[668]) - J.Zn(J.Get(w_222, N.c, ref S[669]), ref S[670]))) <= J.Gn(w_222, N.r, ref S[671]))));
}
public static Val Year_33_flags(Val self) { { Arr t42 = J.It(J.Get(self, N.segs, ref S[672])); for (int it42 = 0; it42 < t42.n; it42++) { Val g_223 = t42.a[it42];
{ _ = J.SetK(J.Get(M_world.YR_87, N.ice, ref S[676]), J.Get(g_223, N.i, ref S[674]), J.Eq(J.Get(g_223, N.sea, ref S[675]), (Val)("winter")));
} } }
_ = J.Set(M_world.YR_87, N.pondIce, ref S[679], J.Eq(J.Get(J.Get(self, N.pond, ref S[677]), N.sea, ref S[678]), (Val)("winter")));
return default(Val);
}
public static Val Year_33_goal(Val self, Val o_224) { Val s_225 = J.Get(o_224, N.sea, ref S[680]);
{ Val t44 = J.Get(o_224, N.kind, ref S[681]);
if (J.Eq(t44, (Val)("seg"))) goto Lt44_0;
if (J.Eq(t44, (Val)("pond"))) goto Lt44_1;
if (J.Eq(t44, (Val)("falls"))) goto Lt44_2;
if (J.Eq(t44, (Val)("flower"))) goto Lt44_3;
if (J.Eq(t44, (Val)("lily"))) goto Lt44_4;
if (J.Eq(t44, (Val)("pile"))) goto Lt44_5;
if (J.Eq(t44, (Val)("tree"))) goto Lt44_6;
goto Lt44;
Lt44_0: ;
Lt44_1: ;
return J.O(L28, (wet_32(s_225) ? 1d : 0d), (J.Eq(s_225, (Val)("winter")) ? 1d : 0d));
Lt44_2: ;
return J.O(L29, (wet_32(s_225) ? 1d : (J.Eq(s_225, (Val)("summer")) ? 0.15d : 0d)), (J.Eq(s_225, (Val)("winter")) ? 1d : 0d));
Lt44_3: ;
return J.O(L30, (J.T(J.Get(o_224, N.choked, ref S[682])) ? (Val)(0.12d) : J.GetK(J.O(L0, 0.25d, 1d, 0.7d, 0.3d), s_225)));
Lt44_4: ;
Lt44_5: ;
return J.O(L30, ((J.Eq(J.Get(o_224, N.kind, ref S[683]), (Val)("lily")) ? J.Eq(s_225, (Val)("spring")) : J.Eq(s_225, (Val)("autumn"))) ? 1d : 0d));
Lt44_6: ;
return J.O(L30, J.Get(J.GetK(SEA_29, s_225), N.scale, ref S[684]));
Lt44: ; }
return default(Val);
}
public static Val Year_33_snapObj(Val self, Val o_226) { _ = Lib.Object_assign(o_226, J.M(self, N.goal, ref S[685], o_226));
if (J.Eq(J.Get(o_226, N.kind, ref S[686]), (Val)("tree"))) { Val d_227 = J.GetK(SEA_29, J.Get(o_226, N.sea, ref S[687]));
_ = J.M(J.Get(o_226, N.col, ref S[688]), N.setHex, ref S[689], J.At(J.Get(d_227, N.canopy, ref S[690]), Math.Floor((J.N(J.Get(o_226, N.pick, ref S[691])) * J.Len(J.Get(d_227, N.canopy, ref S[692]))))));
_ = J.M(J.Get(J.Get(o_226, N.mat, ref S[693]), N.color, ref S[694]), N.copy, ref S[695], J.Get(o_226, N.col, ref S[696]));
}
_ = J.M(self, N.pose, ref S[697], o_226, 0d);
return default(Val);
}
public static Val Year_33_pose(Val self, Val o_228, Val dt_229) { double r_231 = default(double);
Val g_230 = J.M(self, N.goal, ref S[698], o_228);
r_231 = (J.T(dt_229) ? Lib.Min(1d, (J.N(dt_229) * 1.6d)) : 1d);
Val ease_232(Val a_234, Val b_235) => J.Add(a_234, (Val)(((J.N(b_235) - J.N(a_234)) * r_231)));
Val G_233 = J.Get(self, N.G, ref S[699]);
if ((J.Eq(J.Get(o_228, N.kind, ref S[700]), (Val)("seg")) || J.Eq(J.Get(o_228, N.kind, ref S[701]), (Val)("pond")))) { _ = J.Set(o_228, N.wk, ref S[704], ease_232(J.Get(o_228, N.wk, ref S[702]), J.Get(g_230, N.wk, ref S[703])));
_ = J.Set(o_228, N.ik, ref S[707], ease_232(J.Get(o_228, N.ik, ref S[705]), J.Get(g_230, N.ik, ref S[706])));
Val wy_236 = J.Add(J.Get(o_228, N.bed, ref S[708]), (Val)(((J.Yn(J.Get(o_228, N.pos, ref S[709]), ref S[710]) - J.N(J.Get(o_228, N.bed, ref S[711]))) * J.N(J.Get(o_228, N.wk, ref S[712])))));
_ = J.Set(J.Get(J.Get(o_228, N.water, ref S[715]), N.position, ref S[716]), N.y, ref S[717], wy_236);
_ = J.Set(J.Get(o_228, N.water, ref S[721]), N.visible, ref S[722], (J.N(J.Get(o_228, N.wk, ref S[720])) > 0.03d));
_ = J.Set(J.Get(o_228, N.ice, ref S[726]), N.visible, ref S[727], (J.N(J.Get(o_228, N.ik, ref S[725])) > 0.03d));
_ = J.M(J.Get(J.Get(o_228, N.ice, ref S[728]), N.scale, ref S[729]), N.set, ref S[730], 1d, Lib.Max(0.05d, J.N(J.Get(o_228, N.ik, ref S[731]))), 1d);
} else if (J.Eq(J.Get(o_228, N.kind, ref S[732]), (Val)("falls"))) { _ = J.Set(o_228, N.k, ref S[735], ease_232(J.Get(o_228, N.k, ref S[733]), J.Get(g_230, N.k, ref S[734])));
_ = J.Set(o_228, N.fk, ref S[738], ease_232(J.Get(o_228, N.fk, ref S[736]), J.Get(g_230, N.fk, ref S[737])));
_ = J.Set(J.Get(o_228, N.sheet, ref S[742]), N.visible, ref S[743], (J.N(J.Get(o_228, N.k, ref S[741])) > 0.03d));
_ = J.M(J.Get(J.Get(o_228, N.sheet, ref S[744]), N.scale, ref S[745]), N.set, ref S[746], Lib.Max(0.05d, J.N(J.Get(o_228, N.k, ref S[747]))), 1d, 1d);
_ = J.Set(J.Get(o_228, N.spring, ref S[750]), N.visible, ref S[751], !J.Eq(J.Get(o_228, N.sea, ref S[749]), (Val)("summer")));
_ = J.Set(J.Get(o_228, N.frozen, ref S[755]), N.visible, ref S[756], (J.N(J.Get(o_228, N.fk, ref S[754])) > 0.03d));
_ = J.M(J.Get(J.Get(o_228, N.frozen, ref S[757]), N.scale, ref S[758]), N.set, ref S[759], 1d, Lib.Max(0.02d, J.N(J.Get(o_228, N.fk, ref S[760]))), 1d);
{ Arr t51 = J.It(J.Get(self, N.ledges, ref S[761])); for (int it51 = 0; it51 < t51.n; it51++) { Val L_237 = t51.a[it51];
{ _ = J.Set(J.Get(L_237, N.m, ref S[765]), N.visible, ref S[766], (J.N(J.Get(o_228, N.fk, ref S[764])) > 0.03d));
_ = J.M(J.Get(J.Get(L_237, N.m, ref S[767]), N.scale, ref S[768]), N.setScalar, ref S[769], Lib.Max(0.02d, J.N(J.Get(o_228, N.fk, ref S[770]))));
_ = J.Set(J.Get(L_237, N.pf, ref S[774]), N.solid, ref S[775], (J.N(J.Get(o_228, N.fk, ref S[773])) > 0.9d));
} } }
} else if (J.Eq(J.Get(o_228, N.kind, ref S[776]), (Val)("flower"))) { _ = J.Set(o_228, N.k, ref S[779], ease_232(J.Get(o_228, N.k, ref S[777]), J.Get(g_230, N.k, ref S[778])));
double hh_238 = (J.N(J.Get(o_228, N.h, ref S[780])) * J.N(J.Get(o_228, N.k, ref S[781])));
_ = J.Set(J.Get(J.Get(o_228, N.stem, ref S[784]), N.scale, ref S[785]), N.y, ref S[786], hh_238);
_ = J.Set(J.Get(J.Get(o_228, N.stem, ref S[789]), N.position, ref S[790]), N.y, ref S[791], (hh_238 / 2d));
_ = J.Set(J.Get(J.Get(o_228, N.head, ref S[794]), N.position, ref S[795]), N.y, ref S[796], (hh_238 + 0.1d));
_ = J.Set(J.Get(J.Get(o_228, N.leaf, ref S[799]), N.position, ref S[800]), N.y, ref S[801], (hh_238 * 0.35d));
double droop_239 = (J.Eq(J.Get(o_228, N.sea, ref S[802]), (Val)("autumn")) ? 1.1d : (J.Eq(J.Get(o_228, N.sea, ref S[803]), (Val)("winter")) ? 1.5d : 0d));
_ = J.Set(J.Tmp(out Val t58, J.Get(J.Get(o_228, N.head, ref S[804]), N.rotation, ref S[805])), N.z, ref S[810], (J.Zn(t58, ref S[806]) + ((droop_239 - J.Zn(J.Get(J.Get(o_228, N.head, ref S[807]), N.rotation, ref S[808]), ref S[809])) * r_231)));
_ = J.M(J.Get(J.Get(o_228, N.head, ref S[811]), N.scale, ref S[812]), N.setScalar, ref S[813], (J.Eq(J.Get(o_228, N.sea, ref S[814]), (Val)("spring")) ? 0.35d : (J.Eq(J.Get(o_228, N.sea, ref S[815]), (Val)("winter")) ? 0.5d : 1d)));
_ = J.M(J.Get(J.Get(o_228, N.petals, ref S[816]), N.color, ref S[817]), N.setHex, ref S[818], J.GetK(J.O(L0, 9097312d, 16762928d, 11565616d, 9075296d), J.Get(o_228, N.sea, ref S[819])));
_ = J.Set(J.Get(o_228, N.pf, ref S[823]), N.top, ref S[824], (J.Yn(J.Get(o_228, N.pos, ref S[821]), ref S[822]) + hh_238));
_ = J.Set(J.Get(o_228, N.pf, ref S[828]), N.bottom, ref S[829], (J.N(J.Get(J.Get(o_228, N.pf, ref S[826]), N.top, ref S[827])) - 0.4d));
_ = J.Set(J.Get(o_228, N.pf, ref S[835]), N.solid, ref S[836], ((J.Eq(J.Get(o_228, N.sea, ref S[831]), (Val)("summer")) && (J.N(J.Get(o_228, N.k, ref S[833])) > 0.95d)) && !J.T(J.Get(o_228, N.choked, ref S[834]))));
} else if ((J.Eq(J.Get(o_228, N.kind, ref S[837]), (Val)("lily")) || J.Eq(J.Get(o_228, N.kind, ref S[838]), (Val)("pile")))) { _ = J.Set(o_228, N.k, ref S[841], ease_232(J.Get(o_228, N.k, ref S[839]), J.Get(g_230, N.k, ref S[840])));
_ = J.Set(J.Get(o_228, N.m, ref S[845]), N.visible, ref S[846], (J.N(J.Get(o_228, N.k, ref S[844])) > 0.03d));
_ = J.M(J.Get(J.Get(o_228, N.m, ref S[847]), N.scale, ref S[848]), N.setScalar, ref S[849], Lib.Max(0.03d, J.N(J.Get(o_228, N.k, ref S[850]))));
_ = J.Set(J.Get(o_228, N.pf, ref S[854]), N.solid, ref S[855], (J.N(J.Get(o_228, N.k, ref S[853])) > 0.9d));
} else if (J.Eq(J.Get(o_228, N.kind, ref S[856]), (Val)("tree"))) { _ = J.Set(o_228, N.k, ref S[859], ease_232(J.Get(o_228, N.k, ref S[857]), J.Get(g_230, N.k, ref S[858])));
_ = J.M(J.Get(J.Get(o_228, N.crown, ref S[860]), N.scale, ref S[861]), N.setScalar, ref S[862], Lib.Max(0.01d, J.N(J.Get(o_228, N.k, ref S[863]))));
_ = J.Set(J.Get(o_228, N.crown, ref S[867]), N.visible, ref S[868], (J.N(J.Get(o_228, N.k, ref S[866])) > 0.03d));
_ = J.Set(J.Get(o_228, N.bloom, ref S[871]), N.visible, ref S[872], J.Eq(J.Get(o_228, N.sea, ref S[870]), (Val)("spring")));
Val d_240 = J.GetK(SEA_29, J.Get(o_228, N.sea, ref S[873]));
_ = J.M(J.Get(J.Get(o_228, N.mat, ref S[874]), N.color, ref S[875]), N.lerp, ref S[876], J.M(v3c_34, N.setHex, ref S[877], J.At(J.Get(d_240, N.canopy, ref S[878]), Math.Floor((J.N(J.Get(o_228, N.pick, ref S[879])) * J.Len(J.Get(d_240, N.canopy, ref S[880])))))), r_231);
}




return default(Val);
}
public static Val Year_33_lightLamp(Val self, Val i_241) { Val G_242 = J.Get(self, N.G, ref S[881]);
Val S_243 = J.Get(J.Get(G_242, N.state, ref S[882]), N.year, ref S[883]);
Val l_244 = J.GetK(J.Get(self, N.lamps, ref S[884]), i_241);
if ((!J.T(l_244) || J.T(J.GetK(J.Get(S_243, N.lamps, ref S[885]), i_241)))) { return default(Val);
}
_ = J.SetK(J.Get(S_243, N.lamps, ref S[887]), i_241, 1d);
_ = J.M(J.Get(l_244, N.lamp, ref S[888]), N.light, ref S[889], G_242, true);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = M_fx.burst_22(J.Get(J.Get(l_244, N.lamp, ref S[890]), N.top, ref S[891]), J.O(L26, 60d, 16765056d, 8d, 1.1d, 0.5d, 3d));
double n_245 = J.Len(J.M(J.Get(S_243, N.lamps, ref S[892]), N.filter, ref S[893], Lib.g_Boolean));
_ = J.M(J.Get(self, N.heart, ref S[894]), N.setProgress, ref S[895], n_245);
_ = M_audio.sfx_20((Val)("heart"), 1d);
_ = M_input.rumble_8(0.8d, 0.6d, 300d);
if ((n_245 < 3d)) { _ = J.M(J.Get(G_242, N.ui, ref S[896]), N.banner, ref S[897], "a beacon burns", string.Concat(J.S(n_245), " of 3"), "Its light finds the heart");
_ = J.M(J.Get(G_242, N.ui, ref S[898]), N.objective, ref S[899], string.Concat("Light the three beacons of Yearwood &nbsp; ", J.S(n_245), " / 3"), 9d);
} else { _ = J.M(J.Get(G_242, N.ui, ref S[900]), N.banner, ref S[901], "all three burn", "The Year Heart stirs", "Go to the heart");
_ = J.M(J.Get(G_242, N.ui, ref S[902]), N.objective, ref S[903], "Wake the Year Heart", 14d);
}
_ = J.M(G_242, N.save, ref S[904]);
return default(Val);
}
public static Val Year_33_fizzle(Val self, Val l_246) { Val G_247 = J.Get(self, N.G, ref S[905]);
_ = M_fx.burst_22(J.Get(J.Get(l_246, N.lamp, ref S[906]), N.top, ref S[907]), J.O(L26, 14d, 13162728d, 3d, 0.6d, 0.4d, 1d));
_ = M_audio.sfx_20((Val)("splash"), 0.5d);
_ = J.M(G_247, N.hintOnce, ref S[908], ("year-fizzle-" + J.S((((J.Eq(J.Get(l_246, N.how, ref S[909]), (Val)("pond")) && !J.Eq(J.Get(self, N.season, ref S[910]), (Val)("spring"))) && !J.Eq(J.Get(self, N.season, ref S[911]), (Val)("winter"))) ? (Val)("pond") : J.Get(self, N.season, ref S[912])))), (((J.Eq(J.Get(l_246, N.how, ref S[913]), (Val)("pond")) && wet_32(J.Get(J.Get(self, N.pond, ref S[914]), N.sea, ref S[915]))) && J.Eq(J.Get(self, N.season, ref S[916]), (Val)("autumn"))) ? "The beacon is at the bottom of the pond, under the water. Dry the pond first." : (J.Eq(J.Get(self, N.season, ref S[917]), (Val)("spring")) ? "The rain puts out every spark. Fire only catches in summer or autumn." : "It is too cold for anything to catch. Fire only catches in summer or autumn.")), 7d);
return default(Val);
}
public static Val Year_33_fireAt(Val self, Val pos_248, Val r_249) { Val G_250 = J.Get(self, N.G, ref S[918]);
if (!J.Eq(J.Get(G_250, N.level, ref S[919]), (Val)("year"))) { return (Val)(false);
}
{ Arr t68 = J.It(J.Get(self, N.lamps, ref S[920])); for (int it68 = 0; it68 < t68.n; it68++) { Val l_251 = t68.a[it68];
{ if ((!J.T(J.Get(J.Get(l_251, N.lamp, ref S[921]), N.lit, ref S[922])) && (J.N(J.M(J.Get(J.Get(l_251, N.lamp, ref S[926]), N.top, ref S[927]), N.distanceTo, ref S[928], pos_248)) < J.N(J.Add(r_249, (Val)(1.2d)))))) { if (J.T(J.M(self, N.canBurn, ref S[929], l_251))) { _ = J.M(self, N.lightLamp, ref S[930], J.Get(l_251, N.i, ref S[931]));
} else { _ = J.M(self, N.fizzle, ref S[932], l_251);
}
return (Val)(true);
}
} } }
{ Arr t69 = J.It(J.Get(self, N.stones, ref S[933])); for (int it69 = 0; it69 < t69.n; it69++) { Val st_252 = t69.a[it69];
{ if ((J.N(J.M(J.Get(st_252, N.c, ref S[936]), N.distanceTo, ref S[937], pos_248)) < J.N(J.Add(r_249, (Val)(1.4d))))) { _ = J.M(self, N.setSeason, ref S[938], "summer", st_252);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Year_33_waterAt(Val self, Val pos_253, Val r_254) { Val G_255 = J.Get(self, N.G, ref S[939]);
if (!J.Eq(J.Get(G_255, N.level, ref S[940]), (Val)("year"))) { return (Val)(false);
}
{ Arr t70 = J.It(J.Get(self, N.stones, ref S[941])); for (int it70 = 0; it70 < t70.n; it70++) { Val st_256 = t70.a[it70];
{ if ((J.N(J.M(J.Get(st_256, N.c, ref S[944]), N.distanceTo, ref S[945], pos_253)) < J.N(J.Add(r_254, (Val)(1.4d))))) { _ = J.M(self, N.setSeason, ref S[946], "spring", st_256);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Year_33_gust(Val self, Val pl_257, Val f_258) { Val G_259 = J.Get(self, N.G, ref S[947]);
if (!J.Eq(J.Get(G_259, N.level, ref S[948]), (Val)("year"))) { return default(Val);
}
double reach_260 = (J.T((J.NN(out Val t71, J.Get(J.Get(G_259, N.state, ref S[949]), N.evo, ref S[950])) ? J.Get(t71, N.gale, ref S[951]) : default(Val))) ? 15d : 11d);
Val best_261 = Val.Null;
double bd_262 = reach_260;
{ Arr t72 = J.It(J.Get(self, N.stones, ref S[952])); for (int it72 = 0; it72 < t72.n; it72++) { Val st_263 = t72.a[it72];
{ double dx_264 = (J.Xn(J.Get(st_263, N.c, ref S[953]), ref S[954]) - J.Xn(J.Get(pl_257, N.pos, ref S[955]), ref S[956]));
double dz_265 = (J.Zn(J.Get(st_263, N.c, ref S[957]), ref S[958]) - J.Zn(J.Get(pl_257, N.pos, ref S[959]), ref S[960]));
double d_266 = Lib.Hypot(dx_264, dz_265);
if ((((d_266 < bd_262) && (Math.Abs(((J.Yn(J.Get(st_263, N.c, ref S[965]), ref S[966]) - J.Yn(J.Get(pl_257, N.pos, ref S[967]), ref S[968])) - 1d)) < 5d)) && ((d_266 < 2.5d) || ((((dx_264 * J.Xn(f_258, ref S[971])) + (dz_265 * J.Zn(f_258, ref S[972]))) / d_266) > 0.55d)))) { _ = (bd_262 = d_266);
_ = (best_261 = st_263);
}
} } }
if (J.T(best_261)) { _ = J.M(self, N.setSeason, ref S[973], "autumn", best_261);
}
return default(Val);
}
public static Val Year_33_terraAt(Val self, Val t_267) { Val G_268 = J.Get(self, N.G, ref S[974]);
if (!J.Eq(J.Get(G_268, N.level, ref S[975]), (Val)("year"))) { return (Val)(false);
}
{ Arr t73 = J.It(J.Get(self, N.stones, ref S[976])); for (int it73 = 0; it73 < t73.n; it73++) { Val st_269 = t73.a[it73];
{ if (((Lib.Hypot((J.Xn(t_267, ref S[983]) - J.Xn(J.Get(st_269, N.c, ref S[984]), ref S[985])), (J.Zn(t_267, ref S[986]) - J.Zn(J.Get(st_269, N.c, ref S[987]), ref S[988]))) < 2.6d) && (Math.Abs((J.Yn(t_267, ref S[992]) - J.Yn(J.Get(st_269, N.c, ref S[993]), ref S[994]))) < 4d))) { _ = J.M(self, N.setSeason, ref S[995], "winter", st_269);
return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Year_33_targets(Val self, Val consider_270, Val wantFire_271, Val wantWater_272) { Val G_273 = J.Get(self, N.G, ref S[996]);
if (!J.Eq(J.Get(G_273, N.level, ref S[997]), (Val)("year"))) { return default(Val);
}
Val pl_274 = J.Get(G_273, N.player, ref S[998]);
Val S_275 = J.Get(J.Get(G_273, N.state, ref S[999]), N.year, ref S[1000]);
Val kind_276 = (J.T(wantFire_271) ? (Val)("fire") : (J.T(wantWater_272) ? (Val)("water") : J.Get(J.Get(G_273, N.spells, ref S[1001]), N.kind, ref S[1002])));
Val want_277 = J.GetK(SPELL_SEA_30, kind_276);
if ((J.Eq(kind_276, (Val)("fire")) || J.Eq(kind_276, (Val)("ember")))) { { Arr t74 = J.It(J.Get(self, N.lamps, ref S[1003])); for (int it74 = 0; it74 < t74.n; it74++) { Val l_278 = t74.a[it74];
{ if (((!J.T(J.Get(J.Get(l_278, N.lamp, ref S[1004]), N.lit, ref S[1005])) && J.T(J.M(self, N.canBurn, ref S[1006], l_278))) && (Math.Abs((J.Yn(J.Get(J.Get(l_278, N.lamp, ref S[1012]), N.top, ref S[1013]), ref S[1014]) - J.Yn(J.Get(pl_274, N.pos, ref S[1015]), ref S[1016]))) < 6d))) { _ = J.C(consider_270, J.M(J.Get(J.Get(l_278, N.lamp, ref S[1017]), N.top, ref S[1018]), N.clone, ref S[1019]), 0.3d);
}
} } }
}
if (J.T(want_277)) { { Arr t75 = J.It(J.Get(self, N.stones, ref S[1020])); for (int it75 = 0; it75 < t75.n; it75++) { Val st_279 = t75.a[it75];
{ if ((J.Eq(want_277, J.Get(S_275, N.season, ref S[1021])) && !((J.Eq(want_277, (Val)("autumn")) && J.T(J.Get(st_279, N.wind, ref S[1022]))) && !J.Eq(J.Get(S_275, N.from, ref S[1023]), J.Get(st_279, N.i, ref S[1024]))))) { continue;
}
if ((Math.Abs(((J.Yn(J.Get(st_279, N.c, ref S[1029]), ref S[1030]) - J.Yn(J.Get(pl_274, N.pos, ref S[1031]), ref S[1032])) - 1d)) < 6d)) { _ = J.C(consider_270, J.M(J.Get(st_279, N.c, ref S[1033]), N.clone, ref S[1034]), 0d);
}
} } }
}
return default(Val);
}
public static Val Year_33_solidHit(Val self, Val pos_280) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[1035]), N.level, ref S[1036]), (Val)("year"))) { return (Val)(false);
}
{ Arr t76 = J.It(J.Get(self, N.stones, ref S[1037])); for (int it76 = 0; it76 < t76.n; it76++) { Val st_281 = t76.a[it76];
{ if ((((Lib.Hypot((J.Xn(pos_280, ref S[1044]) - J.Xn(J.Get(st_281, N.pos, ref S[1045]), ref S[1046])), (J.Zn(pos_280, ref S[1047]) - J.Zn(J.Get(st_281, N.pos, ref S[1048]), ref S[1049]))) < 1.2d) && (J.Yn(pos_280, ref S[1053]) > (J.Yn(J.Get(st_281, N.pos, ref S[1054]), ref S[1055]) - 0.2d))) && (J.Yn(pos_280, ref S[1059]) < (J.Yn(J.Get(st_281, N.pos, ref S[1060]), ref S[1061]) + 3.6d)))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Year_33_pound(Val self) { return default(Val);
}
public static Val Year_33_interact(Val self) { return Val.Null;
}
public static Val Year_33_lights(Val self) { return J.M(J.Get(self, N.lamps, ref S[1062]), N.map, ref S[1063], J.F1((_46, l_282) => J.Get(l_282, N.lamp, ref S[1064])));
}
public static Val Year_33_restore(Val self) { Val G_283 = default(Val);
Val S_284 = default(Val);
G_283 = J.Get(self, N.G, ref S[1065]);
S_284 = J.Get(J.Get(G_283, N.state, ref S[1066]), N.year, ref S[1067]);
_ = J.M(J.Get(self, N.lamps, ref S[1068]), N.forEach, ref S[1069], J.F2((_48, l_285, i_286) => { if (J.T(J.GetK(J.Get(S_284, N.lamps, ref S[1070]), i_286))) { _ = J.M(J.Get(l_285, N.lamp, ref S[1071]), N.light, ref S[1072], G_283, true);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.heart, ref S[1073]), N.setProgress, ref S[1074], J.Len(J.M(J.Get(S_284, N.lamps, ref S[1075]), N.filter, ref S[1076], Lib.g_Boolean)));
_ = J.M(self, N.setSeason, ref S[1077], J.Get(S_284, N.season, ref S[1078]), J.GetK(J.Get(self, N.stones, ref S[1079]), J.Get(S_284, N.from, ref S[1080])), true);
return default(Val);
}
public static Val Year_33_update(Val self, Val dt_287) { Val S_289 = default(Val);
double lx_295 = default(double);
Val G_288 = J.Get(self, N.G, ref S[1081]);
_ = J.Set(self, N.t, ref S[1083], J.Add(J.Get(self, N.t, ref S[1082]), dt_287));
_ = J.M(J.Get(self, N.heart, ref S[1084]), N.update, ref S[1085], dt_287, G_288);
{ Arr t77 = J.It(J.Get(self, N.lamps, ref S[1086])); for (int it77 = 0; it77 < t77.n; it77++) { Val l_303 = t77.a[it77];
{ if (J.Is1(out Val t78, J.Get(l_303, N.lamp, ref S[1087])) && J.NN(out Val t79, J.Get(t78, N.update, ref S[1088]))) { _ = J.CS(t79, t78, dt_287, G_288); }
} } }
if (J.T(J.Get(self, N.wave, ref S[1089]))) { _ = J.Set(J.Tmp(out Val t80, J.Get(self, N.wave, ref S[1090])), N.r, ref S[1092], (J.Gn(t80, N.r, ref S[1091]) + (WAVE_V_23 * J.N(dt_287))));
_ = J.Set(J.Get(J.Get(M_shaders.SEASON_5, N.wave, ref S[1097]), N.value, ref S[1098]), N.z, ref S[1099], J.Get(J.Get(self, N.wave, ref S[1095]), N.r, ref S[1096]));
if ((J.Gn(J.Get(self, N.wave, ref S[1102]), N.r, ref S[1103]) > 420d)) { _ = J.Set(self, N.wave, ref S[1104], Val.Null);
_ = J.M(J.Get(J.Get(M_shaders.SEASON_5, N.from, ref S[1105]), N.value, ref S[1106]), N.copy, ref S[1107], J.Get(J.Get(M_shaders.SEASON_5, N.to, ref S[1108]), N.value, ref S[1109]));
_ = J.Set(J.Get(J.Get(M_shaders.SEASON_5, N.wave, ref S[1112]), N.value, ref S[1113]), N.z, ref S[1114], 1000000000d);
}
}
{ double i_304 = (J.Len(J.Get(self, N.rings, ref S[1115])) - 1d);
for (; (i_304 >= 0d); i_304--) { { Val m_305 = J.At(J.Get(self, N.rings, ref S[1116]), i_304);
double r_306 = (J.T(J.Get(self, N.wave, ref S[1117])) ? J.Gn(J.Get(self, N.wave, ref S[1118]), N.r, ref S[1119]) : 999d);
_ = J.M(J.Get(m_305, N.scale, ref S[1120]), N.setScalar, ref S[1121], Lib.Max(1d, r_306));
_ = J.Set(J.Get(m_305, N.material, ref S[1123]), N.opacity, ref S[1124], Lib.Max(0d, (0.8d * (1d - (r_306 / 90d)))));
if ((r_306 > 90d)) { _ = J.M(J.Get(G_288, N.scene, ref S[1125]), N.remove, ref S[1126], m_305);
_ = J.M(J.Get(self, N.rings, ref S[1127]), N.splice, ref S[1128], i_304, 1d);
}
} } }
if (!J.Eq(J.Get(G_288, N.level, ref S[1129]), (Val)("year"))) { return default(Val);
}
S_289 = J.Get(J.Get(G_288, N.state, ref S[1130]), N.year, ref S[1131]);
bool changed_290 = false;
{ Arr t84 = J.It(J.Get(self, N.objs, ref S[1132])); for (int it84 = 0; it84 < t84.n; it84++) { Val o_307 = t84.a[it84];
{ if ((!J.Eq(J.Get(o_307, N.sea, ref S[1133]), J.Get(S_289, N.season, ref S[1134])) && J.T(J.M(self, N.reached, ref S[1135], J.Get(o_307, N.pos, ref S[1136]))))) { _ = J.Set(o_307, N.sea, ref S[1138], J.Get(S_289, N.season, ref S[1137]));
_ = (changed_290 = true);
}
_ = J.M(self, N.pose, ref S[1139], o_307, dt_287);
} } }
if (changed_290) { _ = J.M(self, N.flags, ref S[1140]);
}
_ = J.Set(J.Tmp(out Val t85, J.Get(J.Get(self, N.fallTex, ref S[1141]), N.offset, ref S[1142])), N.y, ref S[1144], (J.Yn(t85, ref S[1143]) - (J.N(dt_287) * 1.6d)));
Val sea_291 = J.GetK(SEA_29, J.Get(S_289, N.season, ref S[1145]));
{ Arr t86 = J.It(J.Get(self, N.stones, ref S[1146])); for (int it86 = 0; it86 < t86.n; it86++) { Val st_308 = t86.a[it86];
{ _ = J.M(J.Get(J.Get(J.Get(st_308, N.gem, ref S[1147]), N.material, ref S[1148]), N.color, ref S[1149]), N.setHex, ref S[1150], J.Get(sea_291, N.col, ref S[1151]));
_ = J.M(J.Get(J.Get(st_308, N.gem, ref S[1152]), N.scale, ref S[1153]), N.setScalar, ref S[1154], (1.4d + (Lib.Sin(J.N(J.Add((Val)((J.N(J.Get(self, N.t, ref S[1155])) * 2d)), J.Get(st_308, N.i, ref S[1156])))) * 0.2d)));
_ = J.M(J.Get(st_308, N.glyphs, ref S[1157]), N.forEach, ref S[1158], J.F2((_50, m_309, j_310) => J.M(J.Get(m_309, N.scale, ref S[1159]), N.setScalar, ref S[1160], (J.Eq(J.GetK(ORDER_31, j_310), J.Get(S_289, N.season, ref S[1161])) ? 1.5d : 0.8d))));
} } }
Val pl_292 = J.Get(G_288, N.player, ref S[1162]);
Val p_293 = J.Get(pl_292, N.pos, ref S[1163]);
Val isl_294 = J.Get(self, N.isl, ref S[1164]);
lx_295 = ((J.Xn(p_293, ref S[1165]) - J.Gn(isl_294, N.cx, ref S[1166])) / J.N(J.Get(isl_294, N.S, ref S[1167])));
double lz_296 = ((J.Zn(p_293, ref S[1168]) - J.Gn(isl_294, N.cz, ref S[1169])) / J.N(J.Get(isl_294, N.S, ref S[1170])));
bool inRiver_297 = (((lx_295 > J.Gn(M_world.YR_87, N.x0, ref S[1172])) && (lx_295 < (J.Gn(M_world.YR_87, N.x1, ref S[1174]) + 0.6d))) && (Math.Abs((lz_296 - J.Zn(M_world.YR_87, ref S[1177]))) < (J.N(J.Get(M_world.YR_87, N.edge, ref S[1178])) - 0.1d)));
bool inPond_298 = (Lib.Hypot((lx_295 - J.Xn(J.Get(M_world.YR_87, N.pond, ref S[1185]), ref S[1186])), (lz_296 - J.Zn(J.Get(M_world.YR_87, N.pond, ref S[1187]), ref S[1188]))) < (J.Gn(J.Get(M_world.YR_87, N.pond, ref S[1189]), N.r, ref S[1190]) + 1.5d));
if (((((J.T(J.Get(pl_292, N.grounded, ref S[1191])) && !inRiver_297) && !inPond_298) && !J.T((J.NN(out Val t87, J.Get(G_288, N.ray, ref S[1192])) ? J.Get(t87, N.riding, ref S[1193]) : default(Val)))) && (Math.Abs(lx_295) < 60d))) { _ = J.M(J.Get(self, N.safe, ref S[1194]), N.copy, ref S[1195], p_293);
}
Val seg_299 = (inRiver_297 ? J.M(J.Get(self, N.segs, ref S[1196]), N.find, ref S[1197], J.F1((_51, g_311) => (Val)(J.Eq(J.Get(g_311, N.i, ref S[1198]), (Val)(Math.Floor(((lx_295 - J.Gn(M_world.YR_87, N.x0, ref S[1199])) / 10d))))))) : Val.Null);
Val body_300 = (J.T(out Val t88, seg_299) ? t88 : (inPond_298 ? J.Get(self, N.pond, ref S[1200]) : Val.Null));
if ((((J.T(body_300) && (J.N(J.Get(body_300, N.wk, ref S[1202])) > 0.6d)) && (J.Yn(p_293, ref S[1206]) < (J.N(J.Add(J.Get(isl_294, N.cy, ref S[1207]), J.Get(M_world.YR_87, N.water, ref S[1208]))) - 0.9d))) && !J.T(J.Get(G_288, N.cut, ref S[1209])))) { _ = M_fx.burst_22(J.M(v3_27, N.set, ref S[1210], J.X(p_293, ref S[1211]), J.Add(J.Get(isl_294, N.cy, ref S[1212]), J.Get(M_world.YR_87, N.water, ref S[1213])), J.Z(p_293, ref S[1214])), J.O(L26, 24d, 12574975d, 6d, 0.6d, 0.45d, 2d));
_ = M_audio.sfx_20((Val)("splash"), 1d);
_ = J.M(p_293, N.copy, ref S[1215], J.Get(self, N.safe, ref S[1216]));
_ = J.M(J.Get(pl_292, N.vel, ref S[1217]), N.set, ref S[1218], 0d, 0d, 0d);
_ = J.M(G_288, N.hintOnce, ref S[1219], "year-swept", (inPond_298 ? "The pond is far too deep. Dry it, or freeze it." : "The river runs too high and too fast to swim. Freeze it, dry it, or cross on the lily pads in spring."), 8d);
}
Val ws_301 = J.M(self, N.windStone, ref S[1220]);
if (J.T(ws_301)) { double rx_312 = (J.Xn(p_293, ref S[1221]) - J.Xn(J.Get(ws_301, N.pos, ref S[1222]), ref S[1223]));
double rz_313 = (J.Zn(p_293, ref S[1224]) - J.Zn(J.Get(ws_301, N.pos, ref S[1225]), ref S[1226]));
double along_314 = ((rx_312 * J.Xn(J.Get(ws_301, N.dir, ref S[1227]), ref S[1228])) + (rz_313 * J.Zn(J.Get(ws_301, N.dir, ref S[1229]), ref S[1230])));
double side_315 = Math.Abs(((rx_312 * J.Zn(J.Get(ws_301, N.dir, ref S[1231]), ref S[1232])) - (rz_313 * J.Xn(J.Get(ws_301, N.dir, ref S[1233]), ref S[1234]))));
if ((((((along_314 > (-3d)) && (along_314 < 140d)) && (side_315 < 8d)) && (J.Yn(p_293, ref S[1238]) > (J.Yn(J.Get(ws_301, N.pos, ref S[1239]), ref S[1240]) - 16d))) && (J.Yn(p_293, ref S[1244]) < (J.Yn(J.Get(ws_301, N.pos, ref S[1245]), ref S[1246]) + 8d)))) { if (!J.T(J.Get(pl_292, N.grounded, ref S[1247]))) { double k_316 = (J.T(J.Get(pl_292, N.gliding, ref S[1248])) ? 1d : 0.4d);
_ = J.Set(p_293, N.x, ref S[1252], (J.Xn(p_293, ref S[1249]) + (((J.Xn(J.Get(ws_301, N.dir, ref S[1250]), ref S[1251]) * WIND_24) * k_316) * J.N(dt_287))));
_ = J.Set(p_293, N.z, ref S[1256], (J.Zn(p_293, ref S[1253]) + (((J.Zn(J.Get(ws_301, N.dir, ref S[1254]), ref S[1255]) * WIND_24) * k_316) * J.N(dt_287))));
if ((J.T(J.Get(pl_292, N.gliding, ref S[1257])) && (J.Yn(J.Get(pl_292, N.vel, ref S[1260]), ref S[1261]) < (-1d)))) { _ = J.Set(J.Get(pl_292, N.vel, ref S[1263]), N.y, ref S[1264], (-1d));
}
if (J.T(J.Get(pl_292, N.gliding, ref S[1265]))) { _ = J.M(G_288, N.hintOnce, ref S[1266], "year-wind", "The autumn wind has you. Hold the glide.", 5d);
}
} else { _ = J.M(G_288, N.hintOnce, ref S[1267], "year-wind-g", "This stone's wind blows the way its arrow points. Jump into it and glide.", 7d);
}
}
if ((Lib.Random() < (J.N(dt_287) * 22d))) { double a_317 = (2d + (Lib.Random() * 70d));
double sd_318 = ((Lib.Random() - 0.5d) * 12d);
_ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[1268], ((J.Xn(J.Get(ws_301, N.pos, ref S[1269]), ref S[1270]) + (J.Xn(J.Get(ws_301, N.dir, ref S[1271]), ref S[1272]) * a_317)) - (J.Zn(J.Get(ws_301, N.dir, ref S[1273]), ref S[1274]) * sd_318)), ((J.Yn(J.Get(ws_301, N.pos, ref S[1275]), ref S[1276]) - 4d) + (Lib.Random() * 10d)), ((J.Zn(J.Get(ws_301, N.pos, ref S[1277]), ref S[1278]) + (J.Zn(J.Get(ws_301, N.dir, ref S[1279]), ref S[1280]) * a_317)) + (J.Xn(J.Get(ws_301, N.dir, ref S[1281]), ref S[1282]) * sd_318))), J.O(L31, (J.Xn(J.Get(ws_301, N.dir, ref S[1283]), ref S[1284]) * 14d), (Lib.Random() - 0.5d), (J.Zn(J.Get(ws_301, N.dir, ref S[1285]), ref S[1286]) * 14d)), J.O(L32, J.At(J.A(14711338d, 14196784d, 13126186d), Math.Floor((Lib.Random() * 3d))), 1.6d, 0.26d, 0d));
}
}
Val fl_302 = J.Get(self, N.falls, ref S[1287]);
if (((J.N(J.Get(fl_302, N.k, ref S[1289])) > 0.1d) && (Lib.Random() < ((J.N(dt_287) * 20d) * J.N(J.Get(fl_302, N.k, ref S[1291])))))) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[1292], (J.Xn(J.Get(fl_302, N.pos, ref S[1293]), ref S[1294]) - 0.6d), J.Add(J.Get(fl_302, N.foot, ref S[1295]), (Val)(0.3d)), (J.Zn(J.Get(fl_302, N.pos, ref S[1296]), ref S[1297]) + ((Lib.Random() - 0.5d) * 4d))), J.O(L31, ((-1.5d) - (Lib.Random() * 2d)), (2d + (Lib.Random() * 3d)), ((Lib.Random() - 0.5d) * 2d)), J.O(L33, 14676735d, 0.7d, 0.35d));
}
if (((J.N((J.NN(out Val t91, J.At(J.Get(self, N.segs, ref S[1300]), 1d)) ? J.Get(t91, N.wk, ref S[1301]) : default(Val))) > 0.5d) && (Lib.Random() < (J.N(dt_287) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[1302], J.X(J.Get(self, N.mouth, ref S[1303]), ref S[1304]), J.Y(J.Get(self, N.mouth, ref S[1305]), ref S[1306]), (J.Zn(J.Get(self, N.mouth, ref S[1307]), ref S[1308]) + ((Lib.Random() - 0.5d) * 9d))), J.O(L31, (-2d), ((-6d) - (Lib.Random() * 4d)), 0d), J.O(L33, 14676735d, 1.2d, 0.35d));
}
if ((J.Eq(J.Get(S_289, N.season, ref S[1309]), (Val)("autumn")) && (Lib.Random() < (J.N(dt_287) * 6d)))) { { Arr t92 = J.It(J.Get(self, N.trees, ref S[1310])); for (int it92 = 0; it92 < t92.n; it92++) { Val t_319 = t92.a[it92];
{ if (((Lib.Random() < 0.08d) && (J.N(J.M(J.Get(t_319, N.pos, ref S[1313]), N.distanceToSquared, ref S[1314], p_293)) < 900d))) { _ = M_fx.spawn_19(J.M(v3_27, N.set, ref S[1315], (J.Xn(J.Get(t_319, N.pos, ref S[1316]), ref S[1317]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(J.Get(t_319, N.pos, ref S[1318]), ref S[1319]) + 4.5d), (J.Zn(J.Get(t_319, N.pos, ref S[1320]), ref S[1321]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L31, 0.6d, (-1.2d), 0.3d), J.O(L32, J.At(J.A(14711338d, 14196784d, 13126186d), Math.Floor((Lib.Random() * 3d))), 3d, 0.24d, 0.05d));
}
} } }
}
return default(Val);
}
public static bool wet_32(Val s_36) => (J.Eq(s_36, (Val)("spring")) || J.Eq(s_36, (Val)("autumn")));
public static Val mulberry_35(double seed_320) { double a_321 = default(double);
a_321 = (double)((uint)J.I(seed_320) >> (J.I(0d) & 31));
return J.F0((_54) => { _ = (a_321 = (double)(J.I((a_321 + 1831565813d)) | J.I(0d)));
double t_322 = Lib.Imul((double)(J.I(a_321) ^ J.I((double)((uint)J.I(a_321) >> (J.I(15d) & 31)))), (double)(J.I(1d) | J.I(a_321)));
_ = (t_322 = (double)(J.I((t_322 + Lib.Imul((double)(J.I(t_322) ^ J.I((double)((uint)J.I(t_322) >> (J.I(7d) & 31)))), (double)(J.I(61d) | J.I(t_322))))) ^ J.I(t_322)));
return (Val)(((double)((uint)J.I((double)(J.I(t_322) ^ J.I((double)((uint)J.I(t_322) >> (J.I(14d) & 31))))) >> (J.I(0d) & 31)) / 4294967296d));
});
}
}
}
