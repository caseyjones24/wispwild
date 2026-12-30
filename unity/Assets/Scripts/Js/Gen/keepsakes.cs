// Written by unity/tools/translate from src/keepsakes.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_keepsakes {
static readonly Site[] S = new Site[391];
static readonly Lit L0 = new Lit(N.id, N.name, N.col, N.awake, N.guard, N.gname, N.deg);
static readonly Lit L1 = new Lit(N.id, N.name, N.col, N.awake, N.guard, N.gname, N.deg, N.r);
static readonly Lit L2 = new Lit(N.wisp, N.cinder, N.rime, N.clock, N.tide, N.bloom, N.moon, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.sway, N.span, N.mum, N.gliss, N.dune, N.storm);
static readonly Lit L3 = new Lit(N.color, N.flatShading);
static readonly Lit L4 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L5 = new Lit(N.color);
static readonly Lit L6 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L7 = new Lit(N.arm, N.ball, N.mat, N.halo, N.sp);
static readonly Lit L8 = new Lit(N.w, N.g, N.k, N.crown, N.pos, N.shown, N.crowned);
static readonly Lit L9 = new Lit(N.color, N.emissive, N.transparent, N.opacity);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L11 = new Lit(N.x, N.y, N.z);
static readonly Lit L12 = new Lit(N.color, N.life, N.size, N.gravity);
static readonly Lit L13 = new Lit(N.color, N.life, N.size);
static readonly Lit L14 = new Lit(N.html, N.act);
public static Val v3_8;
public static Val CINDER_HEARTS_10;
public static Val WORLDS_11;
public static Val KNOWN_12;
public static readonly Cls Keepsakes_13 = new Cls("Keepsakes");
static Arr kept166;
static Arr kept167;
static Arr kept168;
static Arr kept169;
static Arr kept170;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_8 = default(Val); CINDER_HEARTS_10 = default(Val); WORLDS_11 = default(Val); KNOWN_12 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_8 = (Val)new Three.Vector3();
CINDER_HEARTS_10 = J.A("heart6", "heart7", "heart8", "heart9");
WORLDS_11 = J.A(J.O(L0, "wisp", "Wispwild", 7320831d, J.F1((_1, s_15) => (Val)(!!J.T(J.Get(s_15, N.heart3, ref S[0])))), J.F1((_2, s_16) => (Val)(!!J.T(J.Get(s_16, N.heart3, ref S[1])))), "the Hush", (-22.5d)), J.O(L0, "cinder", "Cinderglass", 16742960d, J.F1((_3, s_17) => J.M(CINDER_HEARTS_10, N.every, ref S[2], J.F1((_4, k_18) => J.GetK(s_17, k_18)))), J.F1((_5, s_19) => (Val)(!!J.T((J.NN(out Val t1, J.Get(s_19, N.guard, ref S[3])) ? J.Get(t1, N.cinder, ref S[4]) : default(Val))))), "the Slag Titan", 0d), J.O(L0, "rime", "Rimehollow", 13166847d, J.F1((_6, s_20) => (Val)(!!J.T(J.Get(s_20, N.heart10, ref S[5])))), J.F1((_7, s_21) => (Val)(!!J.T((J.NN(out Val t2, J.Get(s_21, N.guard, ref S[6])) ? J.Get(t2, N.rime, ref S[7]) : default(Val))))), "the Rimewarden", 22.5d), J.O(L0, "clock", "Clockroot", 14200928d, J.F1((_8, s_22) => (Val)(!!J.T(J.Get(s_22, N.heart11, ref S[8])))), J.F1((_9, s_23) => (Val)(!!J.T((J.NN(out Val t3, J.Get(s_23, N.guard, ref S[9])) ? J.Get(t3, N.clock, ref S[10]) : default(Val))))), "the Brass Sentinel", 45d), J.O(L0, "tide", "Tidewell", 3840728d, J.F1((_10, s_24) => (Val)(!!J.T(J.Get(s_24, N.heart12, ref S[11])))), J.F1((_11, s_25) => (Val)(!!J.T((J.NN(out Val t4, J.Get(s_25, N.guard, ref S[12])) ? J.Get(t4, N.tide, ref S[13]) : default(Val))))), "the Leviathan", 67.5d), J.O(L0, "bloom", "Bloomreach", 7000144d, J.F1((_12, s_26) => (Val)(!!J.T(J.Get(s_26, N.heart13, ref S[14])))), J.F1((_13, s_27) => (Val)(!!J.T((J.NN(out Val t5, J.Get(s_27, N.guard, ref S[15])) ? J.Get(t5, N.bloom, ref S[16]) : default(Val))))), "the Thornmother", 90d), J.O(L0, "moon", "Hollowmoon", 13160703d, J.F1((_14, s_28) => (Val)(!!J.T(J.Get(s_28, N.heart14, ref S[17])))), J.F1((_15, s_29) => (Val)(!!J.T((J.NN(out Val t6, J.Get(s_29, N.guard, ref S[18])) ? J.Get(t6, N.moon, ref S[19]) : default(Val))))), "the Pale Shade", 112.5d), J.O(L0, "dune", "Dunereach", 14725232d, J.F1((_16, s_30) => (Val)(!!J.T(J.Get(s_30, N.heart15, ref S[20])))), J.F1((_17, s_31) => (Val)(!!J.T((J.NN(out Val t7, J.Get(s_31, N.guard, ref S[21])) ? J.Get(t7, N.dune, ref S[22]) : default(Val))))), "the Sandwyrm", 135d), J.O(L0, "storm", "Stormcrest", 9083592d, J.F1((_18, s_32) => (Val)(!!J.T(J.Get(s_32, N.heart16, ref S[23])))), J.F1((_19, s_33) => (Val)(!!J.T((J.NN(out Val t8, J.Get(s_33, N.guard, ref S[24])) ? J.Get(t8, N.storm, ref S[25]) : default(Val))))), "the Thunderhawk", 157.5d), J.O(L0, "prism", "Prismhold", 12098280d, J.F1((_20, s_34) => (Val)(!!J.T(J.Get(s_34, N.heart17, ref S[26])))), J.F1((_21, s_35) => (Val)(!!J.T((J.NN(out Val t9, J.Get(s_35, N.guard, ref S[27])) ? J.Get(t9, N.prism, ref S[28]) : default(Val))))), "the Prism Golem", 180d), J.O(L0, "echo", "Echovale", 10154200d, J.F1((_22, s_36) => (Val)(!!J.T(J.Get(s_36, N.heart18, ref S[29])))), J.F1((_23, s_37) => (Val)(!!J.T((J.NN(out Val t10, J.Get(s_37, N.guard, ref S[30])) ? J.Get(t10, N.echo, ref S[31]) : default(Val))))), "the Hollow Choir", 202.5d), J.O(L0, "cap", "Capwood", 12614360d, J.F1((_24, s_38) => (Val)(!!J.T(J.Get(s_38, N.heart19, ref S[32])))), J.F1((_25, s_39) => (Val)(!!J.T((J.NN(out Val t11, J.Get(s_39, N.guard, ref S[33])) ? J.Get(t11, N.cap, ref S[34]) : default(Val))))), "the Sporeking", 225d), J.O(L0, "bub", "Bubblemere", 10152191d, J.F1((_26, s_40) => (Val)(!!J.T(J.Get(s_40, N.heart20, ref S[35])))), J.F1((_27, s_41) => (Val)(!!J.T((J.NN(out Val t12, J.Get(s_41, N.guard, ref S[36])) ? J.Get(t12, N.bub, ref S[37]) : default(Val))))), "the Brine Maw", 247.5d), J.O(L0, "tee", "Teeterfall", 15253600d, J.F1((_28, s_42) => (Val)(!!J.T(J.Get(s_42, N.heart21, ref S[38])))), J.F1((_29, s_43) => (Val)(!!J.T((J.NN(out Val t13, J.Get(s_43, N.guard, ref S[39])) ? J.Get(t13, N.tee, ref S[40]) : default(Val))))), "the Anvil Toad", 292.5d), J.O(L0, "roll", "Tumbledown", 14196848d, J.F1((_30, s_44) => (Val)(!!J.T(J.Get(s_44, N.heart22, ref S[41])))), J.F1((_31, s_45) => (Val)(!!J.T((J.NN(out Val t14, J.Get(s_45, N.guard, ref S[42])) ? J.Get(t14, N.roll, ref S[43]) : default(Val))))), "the Rumbleback", 315d), J.O(L1, "ring", "Ringwold", 12101887d, J.F1((_32, s_46) => (Val)(!!J.T(J.Get(s_46, N.heart23, ref S[44])))), J.F1((_33, s_47) => (Val)(!!J.T((J.NN(out Val t15, J.Get(s_47, N.guard, ref S[45])) ? J.Get(t15, N.ring, ref S[46]) : default(Val))))), "the Ringhorn", 78.75d, 6.4d), J.O(L0, "year", "Yearwood", 14721088d, J.F1((_34, s_48) => (Val)(!!J.T(J.Get(s_48, N.heart24, ref S[47])))), J.F1((_35, s_49) => (Val)(!!J.T((J.NN(out Val t16, J.Get(s_49, N.guard, ref S[48])) ? J.Get(t16, N.year, ref S[49]) : default(Val))))), "the Frostbark", 337.5d), J.O(L0, "tind", "Tinderfell", 16742960d, J.F1((_36, s_50) => (Val)(!!J.T(J.Get(s_50, N.heart25, ref S[50])))), J.F1((_37, s_51) => (Val)(!!J.T((J.NN(out Val t17, J.Get(s_51, N.guard, ref S[51])) ? J.Get(t17, N.tind, ref S[52]) : default(Val))))), "the Haywarden", 270d), J.O(L0, "weir", "Weirholm", 5943528d, J.F1((_38, s_52) => (Val)(!!J.T(J.Get(s_52, N.heart26, ref S[53])))), J.F1((_39, s_53) => (Val)(!!J.T((J.NN(out Val t18, J.Get(s_53, N.guard, ref S[54])) ? J.Get(t18, N.weir, ref S[55]) : default(Val))))), "the Millwheel", 258.75d), J.O(L0, "wool", "Woolbright", 15785120d, J.F1((_40, s_54) => (Val)(!!J.T(J.Get(s_54, N.heart27, ref S[56])))), J.F1((_41, s_55) => (Val)(!!J.T((J.NN(out Val t19, J.Get(s_55, N.guard, ref S[57])) ? J.Get(t19, N.wool, ref S[58]) : default(Val))))), "the Gloamhound", 281.25d), J.O(L0, "trun", "Trundlewick", 13666896d, J.F1((_42, s_56) => (Val)(!!J.T(J.Get(s_56, N.heart28, ref S[59])))), J.F1((_43, s_57) => (Val)(!!J.T((J.NN(out Val t20, J.Get(s_57, N.guard, ref S[60])) ? J.Get(t20, N.trun, ref S[61]) : default(Val))))), "the Old Hauler", 101.25d), J.O(L0, "lode", "Lodemoor", 8035032d, J.F1((_44, s_58) => (Val)(!!J.T(J.Get(s_58, N.heart29, ref S[62])))), J.F1((_45, s_59) => (Val)(!!J.T((J.NN(out Val t21, J.Get(s_59, N.guard, ref S[63])) ? J.Get(t21, N.lode, ref S[64]) : default(Val))))), "the Iron Ram", 123.75d), J.O(L0, "slip", "Slipdale", 13662282d, J.F1((_46, s_60) => (Val)(!!J.T(J.Get(s_60, N.heart30, ref S[65])))), J.F1((_47, s_61) => (Val)(!!J.T((J.NN(out Val t22, J.Get(s_61, N.guard, ref S[66])) ? J.Get(t22, N.slip, ref S[67]) : default(Val))))), "the Daubgiant", 146.25d), J.O(L0, "sway", "Swaybough", 8046698d, J.F1((_48, s_62) => (Val)(!!J.T(J.Get(s_62, N.heart31, ref S[68])))), J.F1((_49, s_63) => (Val)(!!J.T((J.NN(out Val t23, J.Get(s_63, N.guard, ref S[69])) ? J.Get(t23, N.sway, ref S[70]) : default(Val))))), "the Canopy King", 168.75d), J.O(L0, "mum", "Mummerfold", 15253600d, J.F1((_50, s_64) => (Val)(!!J.T(J.Get(s_64, N.heart33, ref S[71])))), J.F1((_51, s_65) => (Val)(!!J.T((J.NN(out Val t24, J.Get(s_65, N.guard, ref S[72])) ? J.Get(t24, N.mum, ref S[73]) : default(Val))))), "the Masquer", 213.75d), J.O(L0, "gliss", "Glissmere", 12575990d, J.F1((_52, s_66) => (Val)(!!J.T(J.Get(s_66, N.heart34, ref S[74])))), J.F1((_53, s_67) => (Val)(!!J.T((J.NN(out Val t25, J.Get(s_67, N.guard, ref S[75])) ? J.Get(t25, N.gliss, ref S[76]) : default(Val))))), "the Floe Tusker", 236.25d), J.O(L0, "span", "Spanfell", 14205066d, J.F1((_54, s_68) => (Val)(!!J.T(J.Get(s_68, N.heart32, ref S[77])))), J.F1((_55, s_69) => (Val)(!!J.T((J.NN(out Val t26, J.Get(s_69, N.guard, ref S[78])) ? J.Get(t26, N.span, ref S[79]) : default(Val))))), "the Hornback", 191.25d));
KNOWN_12 = J.O(L2, J.F0((_56) => (Val)(true)), J.F1((_57, s_70) => (Val)(!!J.T((J.NN(out Val t27, J.Get(s_70, N.wonders, ref S[80])) ? J.Get(t27, N.cinder, ref S[81]) : default(Val))))), J.F1((_58, s_71) => (Val)(!!J.T((J.NN(out Val t28, J.Get(s_71, N.wonders, ref S[82])) ? J.Get(t28, N.rime, ref S[83]) : default(Val))))), J.F1((_59, s_72) => (Val)(!!J.T((J.NN(out Val t29, J.Get(s_72, N.wonders, ref S[84])) ? J.Get(t29, N.clock, ref S[85]) : default(Val))))), J.F1((_60, s_73) => (Val)(!!J.T((J.NN(out Val t30, J.Get(s_73, N.wonders, ref S[86])) ? J.Get(t30, N.tide, ref S[87]) : default(Val))))), J.F1((_61, s_74) => (Val)(!!J.T((J.NN(out Val t31, J.Get(s_74, N.wonders, ref S[88])) ? J.Get(t31, N.bloom, ref S[89]) : default(Val))))), J.F1((_62, s_75) => (Val)(!!J.T((J.NN(out Val t32, J.Get(s_75, N.wonders, ref S[90])) ? J.Get(t32, N.moon, ref S[91]) : default(Val))))), J.F1((_63, s_76) => (Val)(!!J.T((J.NN(out Val t33, J.Get(s_76, N.wonders, ref S[92])) ? J.Get(t33, N.prism, ref S[93]) : default(Val))))), J.F1((_64, s_77) => (Val)(!!J.T((J.NN(out Val t34, J.Get(s_77, N.wonders, ref S[94])) ? J.Get(t34, N.echo, ref S[95]) : default(Val))))), J.F1((_65, s_78) => (Val)(!!J.T((J.NN(out Val t35, J.Get(s_78, N.wonders, ref S[96])) ? J.Get(t35, N.cap, ref S[97]) : default(Val))))), J.F1((_66, s_79) => (Val)(!!J.T((J.NN(out Val t36, J.Get(s_79, N.wonders, ref S[98])) ? J.Get(t36, N.bub, ref S[99]) : default(Val))))), J.F1((_67, s_80) => (Val)(!!J.T((J.NN(out Val t37, J.Get(s_80, N.wonders, ref S[100])) ? J.Get(t37, N.tee, ref S[101]) : default(Val))))), J.F1((_68, s_81) => (Val)(!!J.T((J.NN(out Val t38, J.Get(s_81, N.wonders, ref S[102])) ? J.Get(t38, N.roll, ref S[103]) : default(Val))))), J.F1((_69, s_82) => (Val)(!!J.T((J.NN(out Val t39, J.Get(s_82, N.wonders, ref S[104])) ? J.Get(t39, N.ring, ref S[105]) : default(Val))))), J.F1((_70, s_83) => (Val)(!!J.T((J.NN(out Val t40, J.Get(s_83, N.wonders, ref S[106])) ? J.Get(t40, N.year, ref S[107]) : default(Val))))), J.F1((_71, s_84) => (Val)(!!J.T((J.NN(out Val t41, J.Get(s_84, N.wonders, ref S[108])) ? J.Get(t41, N.tind, ref S[109]) : default(Val))))), J.F1((_72, s_85) => (Val)(!!J.T((J.NN(out Val t42, J.Get(s_85, N.wonders, ref S[110])) ? J.Get(t42, N.weir, ref S[111]) : default(Val))))), J.F1((_73, s_86) => (Val)(!!J.T((J.NN(out Val t43, J.Get(s_86, N.wonders, ref S[112])) ? J.Get(t43, N.wool, ref S[113]) : default(Val))))), J.F1((_74, s_87) => (Val)(!!J.T((J.NN(out Val t44, J.Get(s_87, N.wonders, ref S[114])) ? J.Get(t44, N.trun, ref S[115]) : default(Val))))), J.F1((_75, s_88) => (Val)(!!J.T((J.NN(out Val t45, J.Get(s_88, N.wonders, ref S[116])) ? J.Get(t45, N.lode, ref S[117]) : default(Val))))), J.F1((_76, s_89) => (Val)(!!J.T((J.NN(out Val t46, J.Get(s_89, N.wonders, ref S[118])) ? J.Get(t46, N.slip, ref S[119]) : default(Val))))), J.F1((_77, s_90) => (Val)(!!J.T((J.NN(out Val t47, J.Get(s_90, N.wonders, ref S[120])) ? J.Get(t47, N.sway, ref S[121]) : default(Val))))), J.F1((_78, s_91) => (Val)(!!J.T((J.NN(out Val t48, J.Get(s_91, N.wonders, ref S[122])) ? J.Get(t48, N.span, ref S[123]) : default(Val))))), J.F1((_79, s_92) => (Val)(!!J.T((J.NN(out Val t49, J.Get(s_92, N.wonders, ref S[124])) ? J.Get(t49, N.mum, ref S[125]) : default(Val))))), J.F1((_80, s_93) => (Val)(!!J.T((J.NN(out Val t50, J.Get(s_93, N.wonders, ref S[126])) ? J.Get(t50, N.gliss, ref S[127]) : default(Val))))), J.F1((_81, s_94) => (Val)(!!J.T((J.NN(out Val t51, J.Get(s_94, N.wonders, ref S[128])) ? J.Get(t51, N.dune, ref S[129]) : default(Val))))), J.F1((_82, s_95) => (Val)(!!J.T((J.NN(out Val t52, J.Get(s_95, N.wonders, ref S[130])) ? J.Get(t52, N.storm, ref S[131]) : default(Val))))));
Keepsakes_13.Setup(default(Val));
Keepsakes_13.ctor = (Fn)J.F1(Keepsakes_13_ctor).o;
Keepsakes_13.Method(N.keepsake, J.F4(Keepsakes_13_keepsake));
Keepsakes_13.Method(N.restore, J.F0(Keepsakes_13_restore));
Keepsakes_13.Method(N.update, J.F2(Keepsakes_13_update));
Keepsakes_13.Method(N.interact, J.F1(Keepsakes_13_interact));
Keepsakes_13.Method(N.targets, J.F0(Keepsakes_13_targets));
Keepsakes_13.Method(N.gust, J.F0(Keepsakes_13_gust));
Keepsakes_13.Method(N.waterAt, J.F0(Keepsakes_13_waterAt));
Keepsakes_13.Method(N.fireAt, J.F0(Keepsakes_13_fireAt));
Keepsakes_13.Method(N.solidHit, J.F0(Keepsakes_13_solidHit));
return default(Val);
}
public static Val Keepsakes_13_ctor(Val self, Val G_96) { Val sc_97 = default(Val);
Val stone_98 = default(Val);
Val dark_99 = default(Val);
Val brass_100 = default(Val);
Val add_101 = default(Val);
Val root_103 = default(Val);
_ = J.Set(self, N.G, ref S[132], G_96);
sc_97 = J.Get(G_96, N.scene, ref S[133]);
stone_98 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 12103840d, true)));
dark_99 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 6972536d, true)));
brass_100 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L4, 13146696d, 2759174d, true)));
add_101 = J.F6((_84, par_104, geo_105, mat_106, x_107, y_108, z_109) => { Val m_110 = (Val)new Three.Mesh(geo_105, mat_106);
_ = J.M(J.Get(m_110, N.position, ref S[134]), N.set, ref S[135], x_107, y_108, z_109);
_ = J.Set(m_110, N.castShadow, ref S[136], true);
_ = J.Set(m_110, N.receiveShadow, ref S[137], true);
_ = J.M(par_104, N.add, ref S[138], m_110);
return m_110;
});
Val c_102 = J.Set(self, N.centre, ref S[139], M_world.P_147((Val)("keep"), 0d, 1d, 0d));
root_103 = J.Set(self, N.root, ref S[140], lv_9((Val)new Three.Group()));
_ = J.M(J.Get(root_103, N.position, ref S[141]), N.copy, ref S[142], c_102);
_ = J.M(sc_97, N.add, ref S[143], root_103);
_ = J.C(add_101, root_103, (Val)new Three.CylinderGeometry(6.6d, 6.9d, 0.3d, 28d), stone_98, 0d, 0.05d, 0d);
_ = J.C(add_101, root_103, (Val)new Three.CylinderGeometry(0.5d, 0.8d, 1.8d, 8d), dark_99, 0d, 1d, 0d);
_ = J.C(add_101, root_103, (Val)new Three.CylinderGeometry(0.06d, 0.06d, 1.4d, 6d), brass_100, 0d, 2.5d, 0d);
_ = J.Set(self, N.sun, ref S[144], J.C(add_101, root_103, (Val)new Three.SphereGeometry(0.45d, 16d, 12d), (Val)new Three.MeshBasicMaterial(J.O(L5, 16765562d)), 0d, 3.2d, 0d));
_ = J.Set(self, N.sunGlow, ref S[145], M_fx.glowSprite_24((Val)(16765562d), 3d, 0.45d));
_ = J.Set(J.Get(J.Get(self, N.sunGlow, ref S[148]), N.position, ref S[149]), N.y, ref S[150], 3.2d);
_ = J.M(root_103, N.add, ref S[151], J.Get(self, N.sunGlow, ref S[152]));
_ = J.Set(self, N.orbits, ref S[177], J.M(WORLDS_11, N.map, ref S[153], J.F2((_85, w_111, i_112) => { double r_113 = (0.9d + (J.N(i_112) * 0.42d));
Val arm_114 = (Val)new Three.Group();
_ = J.Set(J.Get(arm_114, N.position, ref S[155]), N.y, ref S[156], 3.2d);
_ = J.M(root_103, N.add, ref S[157], arm_114);
Val ring_115 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(r_113, 0.012d, 4d, 48d), (Val)new Three.MeshBasicMaterial(J.O(L6, 14205072d, true, 0.3d)));
_ = J.Set(J.Get(ring_115, N.rotation, ref S[159]), N.x, ref S[160], (Math.PI / 2d));
_ = J.M(arm_114, N.add, ref S[161], ring_115);
_ = J.M((J.T(out Val t57, J.Get(J.Tmp(out Val t56, J.Get(self, N.G, ref S[162])), N.orbits, ref S[163])) ? t57 : (Val)J.Set(t56, N.orbits, ref S[164], J.A())), N.push, ref S[165], ring_115);
Val mat_116 = (Val)new Three.MeshBasicMaterial(J.O(L5, 6974064d));
Val ball_117 = (Val)new Three.Mesh((Val)new Three.SphereGeometry((0.12d + (J.Eq(i_112, (Val)(0d)) ? 0.04d : 0d)), 12d, 8d), mat_116);
_ = J.Set(J.Get(ball_117, N.position, ref S[167]), N.x, ref S[168], r_113);
_ = J.M(arm_114, N.add, ref S[169], ball_117);
Val halo_118 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.24d, 0.025d, 4d, 20d), (Val)new Three.MeshBasicMaterial(J.O(L5, 16765562d)));
_ = J.Set(J.Get(halo_118, N.rotation, ref S[171]), N.x, ref S[172], 1.2d);
_ = J.M(ball_117, N.add, ref S[173], halo_118);
_ = J.Set(J.Get(arm_114, N.rotation, ref S[175]), N.y, ref S[176], (J.N(i_112) * 1.3d));
return J.O(L7, arm_114, ball_117, mat_116, halo_118, (0.5d / (1d + (J.N(i_112) * 0.5d))));
})));
_ = J.Set(self, N.plinths, ref S[205], J.M(WORLDS_11, N.map, ref S[178], J.F1((_86, w_119) => { double a_120 = ((J.Gn(w_119, N.deg, ref S[179]) * Math.PI) / 180d);
double lx_121 = (Lib.Cos(a_120) * (J.T(out double t61, J.Gn(w_119, N.r, ref S[180])) ? t61 : 4.8d));
double lz_122 = (1d + (Lib.Sin(a_120) * (J.T(out double t62, J.Gn(w_119, N.r, ref S[181])) ? t62 : 4.8d)));
Val p_123 = M_world.P_147((Val)("keep"), lx_121, lz_122, 0d);
Val g_124 = lv_9((Val)new Three.Group());
_ = J.M(J.Get(g_124, N.position, ref S[182]), N.copy, ref S[183], p_123);
_ = J.M(sc_97, N.add, ref S[184], g_124);
_ = J.C(add_101, g_124, (Val)new Three.CylinderGeometry(0.6d, 0.75d, 1.3d, 8d), stone_98, 0d, 0.65d, 0d);
_ = J.C(add_101, g_124, (Val)new Three.CylinderGeometry(0.75d, 0.75d, 0.15d, 8d), dark_99, 0d, 1.35d, 0d);
Val k_125 = (Val)new Three.Group();
_ = J.Set(J.Get(k_125, N.position, ref S[186]), N.y, ref S[187], 1.45d);
_ = J.M(g_124, N.add, ref S[188], k_125);
_ = J.M(self, N.keepsake, ref S[189], J.Get(w_119, N.id, ref S[190]), k_125, add_101, brass_100);
Val glow_126 = M_fx.glowSprite_24(J.Get(w_119, N.col, ref S[191]), 2.6d, 0.5d);
_ = J.Set(J.Get(glow_126, N.position, ref S[193]), N.y, ref S[194], 2.1d);
_ = J.M(k_125, N.add, ref S[195], glow_126);
_ = J.Set(k_125, N.visible, ref S[196], false);
Val crown_127 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.45d, 0.06d, 6d, 24d), (Val)new Three.MeshBasicMaterial(J.O(L5, 16765562d)));
_ = J.Set(J.Get(crown_127, N.position, ref S[198]), N.y, ref S[199], 3.3d);
_ = J.Set(J.Get(crown_127, N.rotation, ref S[201]), N.x, ref S[202], (Math.PI / 2d));
_ = J.M(g_124, N.add, ref S[203], crown_127);
_ = J.Set(crown_127, N.visible, ref S[204], false);
return J.O(L8, w_119, g_124, k_125, crown_127, p_123, Val.Null, Val.Null);
})));
_ = J.Set(self, N.solarShown, ref S[206], Val.Null);
return default(Val);
}
public static Val Keepsakes_13_keepsake(Val self, Val id_128, Val k_129, Val add_130, Val brass_131) { Val glow_132(Val col_133) => (Val)new Three.MeshBasicMaterial(J.O(L5, col_133));
if (J.Eq(id_128, (Val)("wisp"))) { _ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.22d, 0.3d, 0.6d, 8d), brass_131, 0d, 0.3d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.26d, 10d, 8d), glow_132((Val)(16769162d)), 0d, 0.8d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.ConeGeometry(0.32d, 0.35d, 8d), brass_131, 0d, 1.15d, 0d);
}
if (J.Eq(id_128, (Val)("cinder"))) { { double j_134 = 0d;
for (; (j_134 < 4d); j_134++) { { Val m_135 = J.C(add_130, k_129, (Val)new Three.OctahedronGeometry((0.22d + (j_134 * 0.05d)), 0d), glow_132((Val)((J.T((j_134 % 2d)) ? 10518783d : 16747066d))), ((j_134 - 1.5d) * 0.18d), (0.35d + (j_134 * 0.1d)), ((j_134 % 2d) * 0.12d));
_ = J.Set(J.Get(m_135, N.scale, ref S[208]), N.y, ref S[209], 2.2d);
_ = J.Set(J.Get(m_135, N.rotation, ref S[211]), N.z, ref S[212], ((j_134 - 1.5d) * 0.3d));
} } }
}
if (J.Eq(id_128, (Val)("rime"))) { _ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.28d, 0.32d, 0.8d, 6d), (Val)new Three.MeshLambertMaterial(J.O(L6, 13627135d, true, 0.6d)), 0d, 0.45d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.14d, 8d, 6d), glow_132((Val)(10158056d)), 0d, 0.45d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.ConeGeometry(0.36d, 0.3d, 6d), glow_132((Val)(16055039d)), 0d, 0.98d, 0d);
}
if (J.Eq(id_128, (Val)("clock"))) { Val face_136 = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.42d, 0.42d, 0.1d, 20d), glow_132((Val)(15260864d)), 0d, 0.6d, 0d);
_ = J.Set(J.Get(face_136, N.rotation, ref S[214]), N.x, ref S[215], (Math.PI / 2d));
_ = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.44d, 0.05d, 6d, 24d), brass_131, 0d, 0.6d, 0d);
_ = J.Set(self, N.hand, ref S[216], J.C(add_130, k_129, (Val)new Three.BoxGeometry(0.04d, 0.34d, 0.02d), glow_132((Val)(2760728d)), 0d, 0.6d, 0.07d));
_ = J.M(J.Get(J.Get(self, N.hand, ref S[217]), N.geometry, ref S[218]), N.translate, ref S[219], 0d, 0.15d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.1d, 0.14d, 0.2d, 6d), brass_131, 0d, 0.1d, 0d);
}
if (J.Eq(id_128, (Val)("bloom"))) { _ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.04d, 0.06d, 0.8d, 5d), (Val)new Three.MeshLambertMaterial(J.O(L5, 3832362d)), 0d, 0.4d, 0d);
{ double j_137 = 0d;
for (; (j_137 < 6d); j_137++) { { double a_138 = ((j_137 / 6d) * 6.283d);
_ = J.M(J.Get(J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.16d, 6d, 4d), glow_132((Val)(16760880d)), (Lib.Cos(a_138) * 0.2d), 0.85d, (Lib.Sin(a_138) * 0.2d)), N.scale, ref S[220]), N.set, ref S[221], 1d, 0.4d, 1d);
} } }
_ = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.1d, 6d, 4d), glow_132((Val)(5913114d)), 0d, 0.88d, 0d);
}
if (J.Eq(id_128, (Val)("moon"))) { _ = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.34d, 14d, 10d), glow_132((Val)(14673652d)), 0d, 0.6d, 0d);
_ = J.Set(J.Get(J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.5d, 0.03d, 4d, 30d), glow_132((Val)(9083600d)), 0d, 0.6d, 0d), N.rotation, ref S[223]), N.x, ref S[224], 1.2d);
}
if (J.Eq(id_128, (Val)("dune"))) { Val gl_139 = (Val)new Three.MeshLambertMaterial(J.O(L6, 13627135d, true, 0.5d));
_ = J.Set(J.Get(J.C(add_130, k_129, (Val)new Three.ConeGeometry(0.3d, 0.45d, 10d), gl_139, 0d, 0.75d, 0d), N.rotation, ref S[226]), N.x, ref S[227], Math.PI);
_ = J.C(add_130, k_129, (Val)new Three.ConeGeometry(0.3d, 0.45d, 10d), gl_139, 0d, 0.3d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.ConeGeometry(0.2d, 0.25d, 10d), glow_132((Val)(14725232d)), 0d, 0.2d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.36d, 0.36d, 0.06d, 10d), brass_131, 0d, 0.04d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.36d, 0.36d, 0.06d, 10d), brass_131, 0d, 1d, 0d);
}
if (J.Eq(id_128, (Val)("roll"))) { _ = J.C(add_130, k_129, (Val)new Three.DodecahedronGeometry(0.42d, 1d), (Val)new Three.MeshLambertMaterial(J.O(L3, 9341050d, true)), 0d, 0.42d, 0d);
}
if (J.Eq(id_128, (Val)("ring"))) { { Arr t72 = (kept166 ??= J.It(J.A((-1d), 1d))); for (int it72 = 0; it72 < t72.n; it72++) { Val e_140 = t72.a[it72];
{ Val m_141 = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.3d, 0.07d, 6d, 18d), (Val)new Three.MeshLambertMaterial(J.O(L3, 10131120d, true)), (J.N(e_140) * 0.36d), 0.42d, 0d);
_ = J.Set(J.Get(m_141, N.rotation, ref S[229]), N.y, ref S[230], (J.N(e_140) * 0.5d));
_ = J.Set(J.Get(J.C(add_130, k_129, (Val)new Three.CircleGeometry(0.25d, 14d), glow_132((Val)(12101887d)), (J.N(e_140) * 0.36d), 0.42d, 0d), N.rotation, ref S[232]), N.y, ref S[233], (J.N(e_140) * 0.5d));
} } }
}
if (J.Eq(id_128, (Val)("gliss"))) { Val im_142 = (Val)new Three.MeshLambertMaterial(J.O(L4, 12575990d, 1717316d, true));
_ = J.C(add_130, k_129, (Val)new Three.BoxGeometry(0.42d, 0.36d, 0.42d), im_142, 0d, 0.18d, 0d);
_ = J.Set(J.Get(J.C(add_130, k_129, (Val)new Three.BoxGeometry(0.3d, 0.3d, 0.3d), im_142, 0.06d, 0.52d, (-0.04d)), N.rotation, ref S[235]), N.y, ref S[236], 0.5d);
_ = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.3d, 0.02d, 6d, 16d), glow_132((Val)(12577023d)), 0d, 0.5d, 0d);
}
if (J.Eq(id_128, (Val)("mum"))) { Val gm_143 = (Val)new Three.MeshLambertMaterial(J.O(L3, 15253600d, true));
Val wm_144 = (Val)new Three.MeshLambertMaterial(J.O(L3, 8018490d, true));
_ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.025d, 0.025d, 0.7d, 5d), wm_144, 0d, 0.35d, 0d);
Val mk_145 = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.2d, 10d, 8d, 0d, 6.283d, 0d, 1.6d), gm_143, 0d, 0.72d, 0.03d);
_ = J.Set(J.Get(mk_145, N.rotation, ref S[238]), N.x, ref S[239], (Math.PI / 2d));
_ = J.M(J.Get(mk_145, N.scale, ref S[240]), N.set, ref S[241], 1d, 0.5d, 1.1d);
_ = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.26d, 0.02d, 6d, 16d), glow_132((Val)(16765040d)), 0d, 0.72d, 0d);
}
if (J.Eq(id_128, (Val)("span"))) { Val wm_146 = (Val)new Three.MeshLambertMaterial(J.O(L3, 4869718d, true));
Val hm_147 = (Val)new Three.MeshLambertMaterial(J.O(L3, 11573866d, true));
_ = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.2d, 0.06d, 6d, 12d), wm_146, 0d, 0.5d, 0d);
_ = J.Set(J.Get(J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.03d, 0.03d, 0.9d, 5d), hm_147, 0d, 0.72d, 0d), N.rotation, ref S[243]), N.z, ref S[244], (Math.PI / 2d));
_ = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.27d, 0.025d, 6d, 16d), glow_132((Val)(16765066d)), 0d, 0.5d, 0d);
}
if (J.Eq(id_128, (Val)("sway"))) { Val wm_148 = (Val)new Three.MeshLambertMaterial(J.O(L3, 8018490d, true));
Val lm_149 = (Val)new Three.MeshLambertMaterial(J.O(L3, 6991962d, true));
_ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.05d, 0.05d, 0.7d, 5d), wm_148, 0d, 0.75d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.2d, 8d, 6d), lm_149, 0d, 0.3d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.13d, 8d, 6d), lm_149, 0.1d, 0.5d, 0.06d);
_ = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.27d, 0.025d, 6d, 16d), glow_132((Val)(11071626d)), 0d, 0.42d, 0d);
}
if (J.Eq(id_128, (Val)("slip"))) { Val cm_150 = (Val)new Three.MeshLambertMaterial(J.O(L3, 12608570d, true));
_ = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.26d, 10d, 8d), cm_150, 0d, 0.42d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.1d, 0.16d, 0.2d, 10d), cm_150, 0d, 0.72d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.12d, 0.03d, 6d, 12d), cm_150, 0d, 0.83d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.27d, 0.025d, 6d, 16d), glow_132((Val)(16756848d)), 0d, 0.42d, 0d);
}
if (J.Eq(id_128, (Val)("lode"))) { Val im_151 = (Val)new Three.MeshLambertMaterial(J.O(L3, 9067082d, true));
{ Arr t78 = (kept167 ??= J.It(J.A((-1d), 1d))); for (int it78 = 0; it78 < t78.n; it78++) { Val sx_152 = t78.a[it78];
{ _ = J.C(add_130, k_129, (Val)new Three.BoxGeometry(0.14d, 0.5d, 0.16d), im_151, (J.N(sx_152) * 0.2d), 0.55d, 0d);
} } }
_ = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.2d, 0.08d, 6d, 12d, Math.PI), im_151, 0d, 0.8d, 0d);
{ Arr t79 = (kept168 ??= J.It(J.A((-1d), 1d))); for (int it79 = 0; it79 < t79.n; it79++) { Val sx_153 = t79.a[it79];
{ _ = J.C(add_130, k_129, (Val)new Three.BoxGeometry(0.15d, 0.12d, 0.17d), glow_132((Val)(10143999d)), (J.N(sx_153) * 0.2d), 0.28d, 0d);
} } }
}
if (J.Eq(id_128, (Val)("trun"))) { Val rm_154 = (Val)new Three.MeshLambertMaterial(J.O(L3, 10115642d, true));
_ = J.C(add_130, k_129, (Val)new Three.BoxGeometry(0.5d, 0.26d, 0.62d), rm_154, 0d, 0.36d, 0d);
{ Arr t80 = (kept169 ??= J.It(J.A(J.A((-0.24d), (-0.2d)), J.A(0.24d, (-0.2d)), J.A((-0.24d), 0.2d), J.A(0.24d, 0.2d)))); for (int it80 = 0; it80 < t80.n; it80++) { Val x_155 = J.At(t80.a[it80], 0d);
Val z_156 = J.At(t80.a[it80], 1d);
{ _ = J.Set(J.Get(J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.09d, 0.09d, 0.06d, 10d), (Val)new Three.MeshLambertMaterial(J.O(L5, 3814448d)), x_155, 0.18d, z_156), N.rotation, ref S[246]), N.z, ref S[247], (Math.PI / 2d));
} } }
_ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.08d, 0.09d, 0.24d, 8d), glow_132((Val)(16760960d)), 0d, 0.6d, 0.18d);
}
if (J.Eq(id_128, (Val)("wool"))) { _ = J.C(add_130, k_129, (Val)new Three.IcosahedronGeometry(0.24d, 1d), glow_132((Val)(16773312d)), 0d, 0.34d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.BoxGeometry(0.14d, 0.14d, 0.16d), (Val)new Three.MeshLambertMaterial(J.O(L5, 3813944d)), 0d, 0.4d, 0.26d);
}
if (J.Eq(id_128, (Val)("weir"))) { _ = J.C(add_130, k_129, (Val)new Three.TorusGeometry(0.3d, 0.06d, 5d, 14d), (Val)new Three.MeshLambertMaterial(J.O(L3, 9071178d, true)), 0d, 0.42d, 0d);
{ double j_157 = 0d;
for (; (j_157 < 3d); j_157++) { { _ = J.C(add_130, k_129, (Val)new Three.SphereGeometry((0.08d - (j_157 * 0.015d)), 6d, 5d), glow_132((Val)(8048895d)), (0.15d * (j_157 - 1d)), (0.12d + (j_157 * 0.05d)), 0.25d);
} } }
}
if (J.Eq(id_128, (Val)("tind"))) { { double j_158 = 0d;
for (; (j_158 < 3d); j_158++) { { Val m_159 = J.C(add_130, k_129, (Val)new Three.ConeGeometry((0.12d - (j_158 * 0.03d)), (0.5d - (j_158 * 0.12d)), 6d), glow_132(J.At(J.A(16734752d, 16752704d, 16769152d), j_158)), 0d, (0.45d + (j_158 * 0.06d)), 0d);
} } }
}
if (J.Eq(id_128, (Val)("year"))) { { double j_160 = 0d;
for (; (j_160 < 4d); j_160++) { { double a_161 = (((j_160 / 4d) * 6.283d) + 0.4d);
Val m_162 = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.2d, 8d, 6d), glow_132(J.At(J.A(9101424d, 16764992d, 16747066d, 12575999d), j_160)), (Lib.Cos(a_161) * 0.24d), 0.5d, (Lib.Sin(a_161) * 0.24d));
_ = J.M(J.Get(m_162, N.scale, ref S[248]), N.set, ref S[249], 1d, 0.35d, 0.7d);
_ = J.Set(J.Get(m_162, N.rotation, ref S[251]), N.y, ref S[252], (-a_161));
} } }
}
if (J.Eq(id_128, (Val)("tee"))) { _ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.04d, 0.06d, 0.7d, 6d), brass_131, 0d, 0.35d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.BoxGeometry(0.9d, 0.05d, 0.05d), brass_131, 0d, 0.7d, 0d);
{ Arr t83 = (kept170 ??= J.It(J.A((-1d), 1d))); for (int it83 = 0; it83 < t83.n; it83++) { Val e_163 = t83.a[it83];
{ _ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.16d, 0.11d, 0.06d, 12d), glow_132((Val)(15253600d)), (J.N(e_163) * 0.42d), 0.5d, 0d);
} } }
}
if (J.Eq(id_128, (Val)("bub"))) { Val c_164 = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.4d, 16d, 12d), (Val)new Three.MeshLambertMaterial(J.O(L9, 13169919d, 2779776d, true, 0.5d)), 0d, 0.5d, 0d);
}
if (J.Eq(id_128, (Val)("cap"))) { _ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.08d, 0.12d, 0.6d, 8d), (Val)new Three.MeshLambertMaterial(J.O(L5, 15260872d)), 0d, 0.3d, 0d);
Val c_165 = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.4d, 12d, 6d, 0d, 6.283d, 0d, (Math.PI / 2d)), glow_132((Val)(12614360d)), 0d, 0.6d, 0d);
_ = J.Set(J.Get(c_165, N.scale, ref S[254]), N.y, ref S[255], 0.6d);
}
if (J.Eq(id_128, (Val)("echo"))) { { double j_166 = 0d;
for (; (j_166 < 3d); j_166++) { { Val m_167 = J.C(add_130, k_129, (Val)new Three.TorusGeometry((0.18d + (j_166 * 0.13d)), 0.03d, 6d, 24d), glow_132((Val)(10154200d)), 0d, (0.5d + (j_166 * 0.06d)), 0d);
_ = J.Set(J.Get(m_167, N.rotation, ref S[257]), N.x, ref S[258], (Math.PI / 2d));
} } }
_ = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.12d, 8d, 6d), glow_132((Val)(16777215d)), 0d, 0.75d, 0d);
}
if (J.Eq(id_128, (Val)("prism"))) { { double j_168 = 0d;
for (; (j_168 < 4d); j_168++) { { Val c_169 = J.At(J.A(16742960d, 10152191d, 3836632d, 13150328d), j_168);
_ = J.C(add_130, k_129, (Val)new Three.OctahedronGeometry(0.16d, 0d), glow_132(c_169), (Lib.Cos((j_168 * 1.57d)) * 0.28d), 0.5d, (Lib.Sin((j_168 * 1.57d)) * 0.28d));
} } }
_ = J.C(add_130, k_129, (Val)new Three.OctahedronGeometry(0.3d, 0d), glow_132((Val)(14731519d)), 0d, 0.9d, 0d);
}
if (J.Eq(id_128, (Val)("storm"))) { _ = J.C(add_130, k_129, (Val)new Three.CylinderGeometry(0.05d, 0.08d, 0.9d, 6d), (Val)new Three.MeshLambertMaterial(J.O(L5, 12614216d)), 0d, 0.45d, 0d);
_ = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.14d, 8d, 6d), glow_132((Val)(14674687d)), 0d, 0.95d, 0d);
{ double j_170 = 0d;
for (; (j_170 < 3d); j_170++) { { _ = J.C(add_130, k_129, (Val)new Three.SphereGeometry(0.22d, 8d, 6d), glow_132((Val)(11581648d)), (Lib.Cos((j_170 * 2.1d)) * 0.25d), 1.25d, (Lib.Sin((j_170 * 2.1d)) * 0.25d));
} } }
}
if (J.Eq(id_128, (Val)("tide"))) { { double j_171 = 0d;
for (; (j_171 < 4d); j_171++) { { _ = J.M(J.Get(J.C(add_130, k_129, (Val)new Three.SphereGeometry((0.3d - (j_171 * 0.06d)), 10d, 8d), glow_132((Val)(15784136d)), 0d, (0.3d + (j_171 * 0.16d)), ((-j_171) * 0.04d)), N.scale, ref S[259]), N.set, ref S[260], 1d, 0.8d, 1d);
} } }
_ = J.Set(self, N.spout, ref S[261], k_129);
}
return default(Val);
}
public static Val Keepsakes_13_restore(Val self) { _ = J.M(self, N.update, ref S[262], 0d, true);
return default(Val);
}
public static Val Keepsakes_13_update(Val self, Val dt_172, Val p90_1) { Val quiet_173 = J.Def(p90_1) ? p90_1 : (Val)(false);
Val s_175 = default(Val);
Val G_174 = J.Get(self, N.G, ref S[263]);
s_175 = J.Get(G_174, N.state, ref S[264]);
Val t_176 = J.Get(G_174, N.time, ref S[265]);
{ Arr t86 = J.It(J.Get(self, N.plinths, ref S[266])); for (int it86 = 0; it86 < t86.n; it86++) { Val p_178 = t86.a[it86];
{ Val on_179 = J.M(J.Get(p_178, N.w, ref S[267]), N.awake, ref S[268], s_175);
Val cr_180 = J.M(J.Get(p_178, N.w, ref S[269]), N.guard, ref S[270], s_175);
if (!J.Eq(on_179, J.Get(p_178, N.shown, ref S[271]))) { Val was_181 = J.Get(p_178, N.shown, ref S[272]);
_ = J.Set(p_178, N.shown, ref S[273], on_179);
_ = J.Set(J.Get(p_178, N.k, ref S[275]), N.visible, ref S[276], on_179);
if (((J.T(on_179) && J.Eq(was_181, (Val)(false))) && !J.T(quiet_173))) { _ = J.M(G_174, N.hintOnce, ref S[277], ("keep-" + J.S(J.Get(J.Get(p_178, N.w, ref S[278]), N.id, ref S[279]))), string.Concat("A keepsake from ", J.S(J.Get(J.Get(p_178, N.w, ref S[280]), N.name, ref S[281])), " now stands in the Hall of Worlds, the little isle south of Lantern Rest."), 9d);
if (J.Eq(J.Get(G_174, N.level, ref S[282]), (Val)("home"))) { _ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(p_178, N.pos, ref S[283]), N.clone, ref S[284]), N.setY, ref S[285], (J.Yn(J.Get(p_178, N.pos, ref S[286]), ref S[287]) + 2d)), J.O(L10, 40d, J.Get(J.Get(p_178, N.w, ref S[288]), N.col, ref S[289]), 5d, 1d, 0.5d));
}
}
}
if (!J.Eq(cr_180, J.Get(p_178, N.crowned, ref S[290]))) { _ = J.Set(p_178, N.crowned, ref S[291], cr_180);
_ = J.Set(J.Get(p_178, N.crown, ref S[293]), N.visible, ref S[294], cr_180);
}
} } }
_ = J.M(J.Get(self, N.orbits, ref S[295]), N.forEach, ref S[296], J.F2((_91, o_182, i_183) => { Val w_184 = J.GetK(WORLDS_11, i_183);
Val known_185 = J.CS(J.GetK(J.Tmp(out Val t89, KNOWN_12), J.Get(w_184, N.id, ref S[297])), t89, s_175);
Val on_186 = J.M(w_184, N.awake, ref S[298], s_175);
_ = J.Set(J.Get(o_182, N.ball, ref S[300]), N.visible, ref S[301], known_185);
_ = J.M(J.Get(J.Get(o_182, N.mat, ref S[302]), N.color, ref S[303]), N.setHex, ref S[304], (J.T(on_186) ? J.Get(w_184, N.col, ref S[305]) : (Val)(6974064d)));
_ = J.Set(J.Get(o_182, N.halo, ref S[309]), N.visible, ref S[310], (J.T(out Val t92, J.M(w_184, N.guard, ref S[307], s_175)) ? (Val)(!J.Eq(J.Get(w_184, N.id, ref S[308]), (Val)("wisp"))) : t92));
_ = J.Set(J.Tmp(out Val t93, J.Get(J.Get(o_182, N.arm, ref S[311]), N.rotation, ref S[312])), N.y, ref S[315], (J.Yn(t93, ref S[313]) + (J.N(dt_172) * J.N(J.Get(o_182, N.sp, ref S[314])))));
return default(Val);
}));
bool solar_177 = !!J.T(J.Get(s_175, N.solar, ref S[316]));
if (!J.Eq((Val)(solar_177), J.Get(self, N.solarShown, ref S[317]))) { _ = J.Set(self, N.solarShown, ref S[318], solar_177);
_ = J.M(J.Get(J.Get(self, N.sunGlow, ref S[319]), N.scale, ref S[320]), N.setScalar, ref S[321], (solar_177 ? 6d : 3d));
}
if (!J.Eq(J.Get(G_174, N.level, ref S[322]), (Val)("home"))) { return default(Val);
}
_ = J.M(J.Get(J.Get(self, N.sun, ref S[323]), N.scale, ref S[324]), N.setScalar, ref S[325], (1d + (Lib.Sin((J.N(t_176) * 2d)) * 0.05d)));
{ Arr t94 = J.It(J.Get(self, N.plinths, ref S[326])); for (int it94 = 0; it94 < t94.n; it94++) { Val p_187 = t94.a[it94];
{ _ = J.Set(J.Tmp(out Val t95, J.Get(J.Get(p_187, N.k, ref S[327]), N.rotation, ref S[328])), N.y, ref S[330], (J.Yn(t95, ref S[329]) + (J.N(dt_172) * 0.5d)));
_ = J.Set(J.Tmp(out Val t96, J.Get(J.Get(p_187, N.crown, ref S[331]), N.rotation, ref S[332])), N.z, ref S[334], J.Add(J.Z(t96, ref S[333]), dt_172));
_ = J.Set(J.Get(J.Get(p_187, N.crown, ref S[339]), N.position, ref S[340]), N.y, ref S[341], (3.3d + (Lib.Sin(((J.N(t_176) * 2d) + J.Gn(J.Get(p_187, N.w, ref S[337]), N.deg, ref S[338]))) * 0.1d)));
} } }
if (J.T(J.Get(self, N.hand, ref S[342]))) { _ = J.Set(J.Get(J.Get(self, N.hand, ref S[345]), N.rotation, ref S[346]), N.z, ref S[347], ((-Math.Floor(J.N(t_176))) * 0.105d));
}
if ((J.T((J.NN(out Val t99, J.Get(self, N.spout, ref S[348])) ? J.Get(t99, N.visible, ref S[349]) : default(Val))) && (Lib.Random() < (J.N(dt_172) * 14d)))) { _ = M_fx.spawn_19(J.M(J.M(J.Get(self, N.spout, ref S[350]), N.getWorldPosition, ref S[351], v3_8), N.setY, ref S[352], (J.Yn(J.M(J.Get(self, N.spout, ref S[353]), N.getWorldPosition, ref S[354], v3_8), ref S[355]) + 1d)), J.O(L11, ((Lib.Random() - 0.5d) * 0.6d), 2.4d, ((Lib.Random() - 0.5d) * 0.6d)), J.O(L12, 10148095d, 0.7d, 0.22d, 5d));
}
if ((solar_177 && (Lib.Random() < (J.N(dt_172) * 6d)))) { _ = M_fx.spawn_19(J.M(v3_8, N.set, ref S[356], (J.Xn(J.Get(self, N.centre, ref S[357]), ref S[358]) + ((Lib.Random() - 0.5d) * 2d)), (J.Yn(J.Get(self, N.centre, ref S[359]), ref S[360]) + 3.2d), (J.Zn(J.Get(self, N.centre, ref S[361]), ref S[362]) + ((Lib.Random() - 0.5d) * 2d))), J.O(L11, 0d, 0.6d, 0d), J.O(L13, 16765562d, 1.2d, 0.25d));
}
return default(Val);
}
public static Val Keepsakes_13_interact(Val self, Val pl_188) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[363]), N.level, ref S[364]), (Val)("home"))) { return Val.Null;
}
Val s_189 = J.Get(J.Get(self, N.G, ref S[365]), N.state, ref S[366]);
{ Arr t100 = J.It(J.Get(self, N.plinths, ref S[367])); for (int it100 = 0; it100 < t100.n; it100++) { Val p_190 = t100.a[it100];
{ if ((J.T(J.Get(p_190, N.shown, ref S[368])) && (J.N(J.M(J.Get(p_190, N.pos, ref S[371]), N.distanceTo, ref S[372], pl_188)) < 2.4d))) { string g_191 = default(string);
g_191 = (J.T(J.M(J.Get(p_190, N.w, ref S[373]), N.guard, ref S[374], s_189)) ? string.Concat(J.S(J.Get(J.Get(p_190, N.w, ref S[375]), N.gname, ref S[376])), " is beaten.") : string.Concat(J.S(J.Add(J.M(J.At(J.Get(J.Get(p_190, N.w, ref S[377]), N.gname, ref S[378]), 0d), N.toUpperCase, ref S[379]), J.M(J.Get(J.Get(p_190, N.w, ref S[380]), N.gname, ref S[381]), N.slice, ref S[382], 1d))), " still waits there."));
return J.O(L14, "<span class=\"btn x\">X</span> Read the plinth", J.F0((_93) => J.M(J.Get(J.Get(self, N.G, ref S[383]), N.ui, ref S[384]), N.hint, ref S[385], string.Concat(J.S(J.Get(J.Get(p_190, N.w, ref S[386]), N.name, ref S[387])), " is awake. ", g_191), 6d)));
}
} } }
return Val.Null;
}
public static Val Keepsakes_13_targets(Val self) { return default(Val);
}
public static Val Keepsakes_13_gust(Val self) { return default(Val);
}
public static Val Keepsakes_13_waterAt(Val self) { return (Val)(false);
}
public static Val Keepsakes_13_fireAt(Val self) { return (Val)(false);
}
public static Val Keepsakes_13_solidHit(Val self) { return (Val)(false);
}
public static Val lv_9(Val o_14) { _ = J.Set(J.Get(o_14, N.userData, ref S[389]), N.level, ref S[390], "home");
return o_14;
}
}
}
