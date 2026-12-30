// Written by unity/tools/translate from src/voyage.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_voyage {
static readonly Site[] S = new Site[1136];
static readonly Lit L0 = new Lit(N.id, N.name, N.sub, N.r, N.a, N.size, N.col, N.home);
static readonly Lit L1 = new Lit(N.id, N.name, N.sub, N.r, N.a, N.size, N.col, N.home, N.ring);
static readonly Lit L2 = new Lit(N.id, N.name, N.home);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.mesh);
static readonly Lit L4 = new Lit(N.home, N.cinder, N.rime, N.clock, N.tide, N.sun, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.sway, N.span, N.mum, N.gliss);
static readonly Lit L5 = new Lit(N.color);
static readonly Lit L6 = new Lit(N.id, N.shore, N.c, N.yaw, N.dir);
static readonly Lit L7 = new Lit(N.x, N.z, N.top, N.bottom);
static readonly Lit L8 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L9 = new Lit(N.html, N.act);
static readonly Lit L10 = new Lit(N.size, N.sizeAttenuation, N.vertexColors);
static readonly Lit L11 = new Lit(N.length);
static readonly Lit L12 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L13 = new Lit(N.map);
static readonly Lit L14 = new Lit(N.transparent, N.depthWrite, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L15 = new Lit(N.color, N.transparent, N.opacity, N.side, N.depthWrite);
static readonly Lit L16 = new Lit(N.w, N.g, N.ball, N.halo, N.ring);
static readonly Lit L17 = new Lit(N.sc, N.cam, N.planets, N.sel, N.shipMark, N.panel, N.top, N.look, N.camPos);
static readonly Lit L18 = new Lit(N.sel, N.lastX, N.t);
static readonly Lit L19 = new Lit(N.scene, N.camera);
static readonly Lit L20 = new Lit(N.g, N.w);
static readonly Lit L21 = new Lit(N.position);
static readonly Lit L22 = new Lit(N.size, N.id);
static readonly Lit L23 = new Lit(N.size);
static readonly Lit L24 = new Lit(N.t, N.w, N.moved);
static readonly Lit L25 = new Lit(N.color, N.flatShading);
static readonly Lit L26 = new Lit(N.color, N.side);
static readonly Lit L27 = new Lit(N.helm, N.prop, N.beacon);
public static Val v3_14;
public static double SUN_GATE_15;
public static Val WORLDS_16;
public static Val SUN_W_17;
public static readonly Cls Voyage_21 = new Cls("Voyage");
static Arr kept277;
static Arr kept278;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_14 = default(Val); SUN_GATE_15 = default(double); WORLDS_16 = default(Val); SUN_W_17 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_14 = (Val)new Three.Vector3();
SUN_GATE_15 = 14d;
WORLDS_16 = J.A(J.O(L0, "clock", "Clockroot", "Where the old machines still turn", 20d, 4.6d, 2.1d, 10133594d, "clock"), J.O(L0, "wisp", "Wispwild", "Floating isles of grass and light. Home.", 34d, 0.9d, 3.2d, 7320831d, "home"), J.O(L1, "cinder", "Cinderglass", "Black glass over a sea of fire", 50d, 3.4d, 3.6d, 16742960d, "cinder", true), J.O(L0, "tide", "Tidewell", "The sea that breathes", 66d, 5.6d, 3d, 3836632d, "tide"), J.O(L0, "rime", "Rimehollow", "Snow and silence under the aurora", 82d, 2d, 2.6d, 13166847d, "rime"), J.O(L0, "bloom", "Bloomreach", "The world that grows", 96d, 1.1d, 2.8d, 5951584d, "bloom"), J.O(L0, "moon", "Hollowmoon", "Where light holds you up", 108d, 3.9d, 1.8d, 13160680d, "moon"), J.O(L0, "dune", "Dunereach", "Where the sand moves", 120d, 0.2d, 3d, 14725232d, "dune"), J.O(L1, "storm", "Stormcrest", "Where the clouds carry you", 132d, 2.7d, 2.9d, 9083592d, "storm", true), J.O(L0, "prism", "Prismhold", "Where the crystals remember", 144d, 5d, 2.5d, 12098280d, "prism"), J.O(L0, "echo", "Echovale", "Where every spell is cast twice", 156d, 0.9d, 2.6d, 10154200d, "echo"), J.O(L0, "cap", "Capwood", "Where the mushrooms throw you", 168d, 3.6d, 2.7d, 12614360d, "cap"), J.O(L0, "bub", "Bubblemere", "Where bubbles carry you", 180d, 5.6d, 2.6d, 10152191d, "bub"), J.O(L0, "tee", "Teeterfall", "Where the heavier pan sinks", 192d, 2.2d, 2.8d, 15253600d, "tee"), J.O(L0, "roll", "Tumbledown", "Where the boulders roll", 204d, 4.4d, 2.9d, 14196848d, "roll"), J.O(L0, "ring", "Ringwold", "Where every ring has a twin", 216d, 0.5d, 2.6d, 12101887d, "ring"), J.O(L0, "year", "Yearwood", "Where every spell is a season", 228d, 2.9d, 2.8d, 14721088d, "year"), J.O(L0, "tind", "Tinderfell", "Where fire runs through the grass", 240d, 1.6d, 2.7d, 16742960d, "tind"), J.O(L0, "weir", "Weirholm", "Where the water finds its way down", 252d, 4.1d, 2.6d, 5943528d, "weir"), J.O(L0, "wool", "Woolbright", "Where the flock follows the light", 264d, 5.9d, 2.5d, 15785120d, "wool"), J.O(L0, "trun", "Trundlewick", "Where the old lines still run", 276d, 2.6d, 2.4d, 13666896d, "trun"), J.O(L0, "lode", "Lodemoor", "Where the stones pull iron", 288d, 0.9d, 2.5d, 8035032d, "lode"), J.O(L0, "slip", "Slipdale", "Where the wind bends the clay", 300d, 3.8d, 2.5d, 13662282d, "slip"), J.O(L0, "sway", "Swaybough", "Where the great trees let down their vines", 312d, 5.3d, 2.6d, 8046698d, "sway"), J.O(L0, "span", "Spanfell", "Where the old ropeways still run between the crags", 324d, 1.4d, 2.5d, 14205066d, "span"), J.O(L0, "mum", "Mummerfold", "Where the bronze players copy your every step", 336d, 3.3d, 2.5d, 15253600d, "mum"), J.O(L0, "gliss", "Glissmere", "Where ice blocks slide until something stops them", 348d, 5d, 2.5d, 12575990d, "gliss"));
SUN_W_17 = J.O(L2, "sun", "The Sun", "sun");
Voyage_21.Setup(default(Val));
Voyage_21.ctor = (Fn)J.F1(Voyage_21_ctor).o;
Voyage_21.Method(N.mooring, J.F3(Voyage_21_mooring));
Voyage_21.Method(N.moorAt, J.F1(Voyage_21_moorAt));
Voyage_21.Method(N.reveal, J.F1(Voyage_21_reveal));
Voyage_21.Method(N.restore, J.F0(Voyage_21_restore));
Voyage_21.Method(N.helmPos, J.F0(Voyage_21_helmPos));
Voyage_21.Method(N.interact, J.F1(Voyage_21_interact));
Voyage_21.Method(N.buildMap, J.F0(Voyage_21_buildMap));
Voyage_21.Method(N.known, J.F1(Voyage_21_known));
Voyage_21.Method(N.openMap, J.F0(Voyage_21_openMap));
Voyage_21.Method(N.closeMap, J.F0(Voyage_21_closeMap));
Voyage_21.Method(N.drawPanel, J.F0(Voyage_21_drawPanel));
Voyage_21.Method(N.updateMap, J.F1(Voyage_21_updateMap));
Voyage_21.Method(N.sail, J.F1(Voyage_21_sail));
Voyage_21.Method(N.update, J.F1(Voyage_21_update));
return default(Val);
}
public static Val Voyage_21_ctor(Val self, Val G_84) { _ = J.Set(self, N.G, ref S[0], G_84);
_ = J.Set(self, N.ship, ref S[1], buildShip_20());
_ = J.Set(J.Get(self, N.ship, ref S[3]), N.visible, ref S[4], false);
_ = J.M(J.Get(G_84, N.scene, ref S[5]), N.add, ref S[6], J.Get(self, N.ship, ref S[7]));
_ = J.Set(self, N.deck, ref S[10], J.M(J.A((-4.5d), (-1.5d), 1.5d, 4.5d), N.map, ref S[8], J.F0((_2) => J.O(L3, 0d, 0d, 2.9d, 0d, (-1d), true, J.Get(self, N.ship, ref S[9])))));
_ = J.MN(J.Get(G_84, N.platforms, ref S[12]), N.push, ref S[13], J.A0().AddAll(J.Get(self, N.deck, ref S[11])));
_ = J.Set(self, N.plank, ref S[14], J.A());
_ = J.Set(self, N.moors, ref S[43], J.O(L4, J.M(self, N.mooring, ref S[15], "home", (-0.954d), (-0.3d)), J.M(self, N.mooring, ref S[16], "cinder", 0d, 1d), J.M(self, N.mooring, ref S[17], "rime", (-0.5d), 0.866d), J.M(self, N.mooring, ref S[18], "clock", 0.5d, 0.866d), J.M(self, N.mooring, ref S[19], "tide", 0d, 1d), J.M(self, N.mooring, ref S[20], "sun", 0d, 1d), J.M(self, N.mooring, ref S[21], "bloom", 0d, 1d), J.M(self, N.mooring, ref S[22], "moon", 0d, 1d), J.M(self, N.mooring, ref S[23], "dune", 0d, 1d), J.M(self, N.mooring, ref S[24], "storm", 0d, 1d), J.M(self, N.mooring, ref S[25], "prism", 0d, 1d), J.M(self, N.mooring, ref S[26], "echo", 0d, 1d), J.M(self, N.mooring, ref S[27], "cap", 0d, 1d), J.M(self, N.mooring, ref S[28], "bub", 0d, 1d), J.M(self, N.mooring, ref S[29], "tee", 0d, 1d), J.M(self, N.mooring, ref S[30], "roll", 0d, 1d), J.M(self, N.mooring, ref S[31], "ring", 0d, 1d), J.M(self, N.mooring, ref S[32], "year", 0d, 1d), J.M(self, N.mooring, ref S[33], "tind", 0d, 1d), J.M(self, N.mooring, ref S[34], "weir", 0d, 1d), J.M(self, N.mooring, ref S[35], "wool", 0d, 1d), J.M(self, N.mooring, ref S[36], "trun", 0d, 1d), J.M(self, N.mooring, ref S[37], "lode", 0d, 1d), J.M(self, N.mooring, ref S[38], "slip", 0d, 1d), J.M(self, N.mooring, ref S[39], "sway", 0d, 1d), J.M(self, N.mooring, ref S[40], "span", 0d, 1d), J.M(self, N.mooring, ref S[41], "mum", 0d, 1d), J.M(self, N.mooring, ref S[42], "gliss", 0d, 1d)));
Val pm_85 = (Val)new Three.MeshLambertMaterial(J.O(L5, 9069636d));
_ = J.Set(self, N.planks, ref S[44], (Val)new Three.Group());
_ = J.M(J.Get(G_84, N.scene, ref S[45]), N.add, ref S[46], J.Get(self, N.planks, ref S[47]));
_ = J.Set(self, N.plankMat, ref S[48], M_shaders.patchLit_16(pm_85));
_ = J.Set(self, N.map, ref S[49], Val.Null);
_ = J.Set(self, N.t, ref S[50], 0d);
_ = J.Set(self, N.travel, ref S[51], Val.Null);
return default(Val);
}
public static Val Voyage_21_mooring(Val self, Val id_86, Val dx_87, Val dz_88) { Val isl_89 = J.M(M_world.ISLANDS_128, N.find, ref S[52], J.F1((_4, i_95) => (Val)(J.Eq(J.Get(i_95, N.id, ref S[53]), id_86))));
Val S_90 = (J.T(out Val t2, J.Get(isl_89, N.S, ref S[54])) ? t2 : (Val)(1d));
double r_91 = 0d;
Val last_92 = Val.Null;
{ for (; (r_91 < ((J.N(J.Get(isl_89, N.R, ref S[56])) * J.N(S_90)) * 1.3d)); _ = (r_91 += 0.5d)) { { double x_96 = (J.Gn(isl_89, N.cx, ref S[57]) + (J.N(dx_87) * r_91));
double z_97 = (J.Gn(isl_89, N.cz, ref S[58]) + (J.N(dz_88) * r_91));
double y_98 = M_world.groundAt_144(x_96, z_97, (J.Gn(isl_89, N.cy, ref S[59]) + 30d));
if ((y_98 == (-double.PositiveInfinity))) { break;
}
_ = (last_92 = (Val)new Three.Vector3(x_96, y_98, z_97));
} } }
Val shore_93 = J.M(J.M(last_92, N.clone, ref S[60]), N.addScaledVector, ref S[61], (Val)new Three.Vector3(dx_87, 0d, dz_88), (-1.5d));
_ = J.Set(shore_93, N.y, ref S[65], M_world.groundAt_144(J.Xn(shore_93, ref S[62]), J.Zn(shore_93, ref S[63]), (J.Yn(shore_93, ref S[64]) + 3d)));
Val c_94 = J.M(J.M(last_92, N.clone, ref S[66]), N.addScaledVector, ref S[67], (Val)new Three.Vector3(dx_87, 0d, dz_88), 4.6d);
_ = J.Set(c_94, N.y, ref S[69], (J.Yn(shore_93, ref S[68]) + 0.35d));
return J.O(L6, id_86, shore_93, c_94, (Lib.Atan2(J.N(dx_87), J.N(dz_88)) + (Math.PI / 2d)), (Val)new Three.Vector3(dx_87, 0d, dz_88));
}
public static Val Voyage_21_moorAt(Val self, Val id_99) { Val m_100 = default(Val);
Val s_101 = default(Val);
m_100 = J.GetK(J.Get(self, N.moors, ref S[70]), id_99);
s_101 = J.Get(self, N.ship, ref S[71]);
_ = J.M(J.Get(s_101, N.position, ref S[72]), N.copy, ref S[73], J.Get(m_100, N.c, ref S[74]));
_ = J.Set(J.Get(s_101, N.rotation, ref S[77]), N.y, ref S[78], J.Get(m_100, N.yaw, ref S[76]));
_ = J.Set(J.Get(s_101, N.userData, ref S[80]), N.level, ref S[81], M_levels.levelFor_14(id_99));
_ = J.M(s_101, N.updateMatrixWorld, ref S[82], true);
_ = J.M(J.Get(self, N.deck, ref S[83]), N.forEach, ref S[84], J.F2((_6, d_106, k_107) => { _ = J.M(J.M(J.M(v3_14, N.set, ref S[85], 0d, 0d, J.GetK(J.A((-4.5d), (-1.5d), 1.5d, 4.5d), k_107)), N.applyQuaternion, ref S[86], J.Get(s_101, N.quaternion, ref S[87])), N.add, ref S[88], J.Get(s_101, N.position, ref S[89]));
_ = Lib.Object_assign(d_106, J.O(L7, J.X(v3_14, ref S[90]), J.Z(v3_14, ref S[91]), J.Y(J.Get(m_100, N.c, ref S[92]), ref S[93]), (J.Yn(J.Get(m_100, N.c, ref S[94]), ref S[95]) - 1d)));
return default(Val);
}));
{ Arr t5 = J.It(J.Get(self, N.plank, ref S[96])); for (int it5 = 0; it5 < t5.n; it5++) { Val p_108 = t5.a[it5];
{ double i_109 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[97]), N.platforms, ref S[98]), N.indexOf, ref S[99], p_108));
if ((i_109 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[100]), N.platforms, ref S[101]), N.splice, ref S[102], i_109, 1d);
}
} } }
_ = J.Set(self, N.plank, ref S[103], J.A());
_ = J.M(J.Get(self, N.planks, ref S[104]), N.clear, ref S[105]);
Val a_102 = J.Get(m_100, N.shore, ref S[106]);
Val b_103 = J.M(J.M(J.Get(m_100, N.c, ref S[107]), N.clone, ref S[108]), N.addScaledVector, ref S[109], J.Get(m_100, N.dir, ref S[110]), (-2.2d));
double len_104 = Lib.Hypot((J.Xn(b_103, ref S[111]) - J.Xn(a_102, ref S[112])), (J.Zn(b_103, ref S[113]) - J.Zn(a_102, ref S[114])));
double n_105 = Math.Ceiling((len_104 / 0.9d));
{ double k_110 = 0d;
for (; (k_110 <= n_105); k_110++) { { double t_111 = (k_110 / n_105);
Val p_112 = J.O(L8, (J.Xn(a_102, ref S[115]) + ((J.Xn(b_103, ref S[116]) - J.Xn(a_102, ref S[117])) * t_111)), (J.Zn(a_102, ref S[118]) + ((J.Zn(b_103, ref S[119]) - J.Zn(a_102, ref S[120])) * t_111)), 1d, ((J.Yn(a_102, ref S[121]) + ((J.Yn(J.Get(m_100, N.c, ref S[122]), ref S[123]) - J.Yn(a_102, ref S[124])) * t_111)) + 0.05d), 0d, true);
_ = J.Set(p_112, N.bottom, ref S[126], (J.N(J.Get(p_112, N.top, ref S[125])) - 0.6d));
_ = J.M(J.Get(self, N.plank, ref S[127]), N.push, ref S[128], p_112);
_ = J.M(J.Get(J.Get(self, N.G, ref S[129]), N.platforms, ref S[130]), N.push, ref S[131], p_112);
Val box_113 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.5d, 0.12d, 0.8d), J.Get(self, N.plankMat, ref S[132]));
_ = J.M(J.Get(box_113, N.position, ref S[133]), N.set, ref S[134], J.X(p_112, ref S[135]), (J.N(J.Get(p_112, N.top, ref S[136])) - 0.06d), J.Z(p_112, ref S[137]));
_ = J.Set(J.Get(box_113, N.rotation, ref S[143]), N.y, ref S[144], Lib.Atan2(J.Xn(J.Get(m_100, N.dir, ref S[139]), ref S[140]), J.Zn(J.Get(m_100, N.dir, ref S[141]), ref S[142])));
_ = J.Set(box_113, N.receiveShadow, ref S[145], true);
_ = J.M(J.Get(self, N.planks, ref S[146]), N.add, ref S[147], box_113);
} } }
_ = J.Set(J.Get(J.Get(self, N.planks, ref S[153]), N.userData, ref S[154]), N.level, ref S[155], J.Get(J.Get(J.Get(self, N.ship, ref S[150]), N.userData, ref S[151]), N.level, ref S[152]));
_ = J.Set(self, N.at, ref S[156], id_99);
_ = J.Set(J.Get(J.Get(self, N.G, ref S[159]), N.state, ref S[160]), N.shipAt, ref S[161], id_99);
return default(Val);
}
public static Val Voyage_21_reveal(Val self, Val quiet_114) { _ = J.Set(J.Get(self, N.ship, ref S[163]), N.visible, ref S[164], true);
_ = J.Set(J.Get(self, N.planks, ref S[166]), N.visible, ref S[167], true);
_ = J.M(self, N.moorAt, ref S[168], (J.T(out Val t11, J.Get(J.Get(J.Get(self, N.G, ref S[169]), N.state, ref S[170]), N.shipAt, ref S[171])) ? t11 : (Val)("home")));
_ = M_levels.showLevel_12(J.Get(self, N.G, ref S[172]), J.Get(J.Get(self, N.G, ref S[173]), N.level, ref S[174]));
if (!J.T(quiet_114)) { _ = M_audio.sfx_20((Val)("heart"), 1d);
_ = J.M(J.Get(J.Get(self, N.G, ref S[175]), N.ui, ref S[176]), N.objective, ref S[177], "Orrin's ship is waiting for you, off the west cliff of Lantern Rest", 14d);
}
return default(Val);
}
public static Val Voyage_21_restore(Val self) { Val s_115 = J.Get(J.Get(self, N.G, ref S[178]), N.state, ref S[179]);
if (J.T(J.Get(s_115, N.ship, ref S[180]))) { _ = J.M(self, N.reveal, ref S[181], true);
} else { _ = J.Set(J.Get(self, N.planks, ref S[183]), N.visible, ref S[184], false);
_ = J.M(J.Get(self, N.deck, ref S[185]), N.forEach, ref S[186], J.F1((_9, d_116) => { _ = J.Set(d_116, N.top, ref S[187], (-10000d));
_ = J.Set(d_116, N.bottom, ref S[188], ((-10000d) - 1d));
return default(Val);
}));
}
return default(Val);
}
public static Val Voyage_21_helmPos(Val self) { return J.M(J.M(J.Get(J.Get(J.Get(self, N.ship, ref S[189]), N.userData, ref S[190]), N.helm, ref S[191]), N.getWorldPosition, ref S[192], v3_14), N.clone, ref S[193]);
}
public static Val Voyage_21_interact(Val self, Val pl_117) { if (((!J.T(J.Get(J.Get(self, N.ship, ref S[194]), N.visible, ref S[195])) || J.T(J.Get(self, N.travel, ref S[196]))) || J.T(J.Get(self, N.map, ref S[197])))) { return Val.Null;
}
if ((J.N(J.M(J.M(self, N.helmPos, ref S[200]), N.distanceTo, ref S[201], pl_117)) < 2.6d)) { return J.O(L9, "<span class=\"btn x\">X</span> Take the helm", J.F0((_12) => J.M(self, N.openMap, ref S[202])));
}
return Val.Null;
}
public static Val Voyage_21_buildMap(Val self) { Val sc_118 = default(Val);
sc_118 = (Val)new Three.Scene();
Val cam_119 = (Val)new Three.PerspectiveCamera(50d, (J.N(Lib.g_innerWidth) / J.N(Lib.g_innerHeight)), 0.5d, 3000d);
_ = J.Set(sc_118, N.background, ref S[203], (Val)new Three.Color(329230d));
{ double n_126 = 1800d;
Val pos_127 = Lib.New_Float32Array((n_126 * 3d));
Val col_128 = Lib.New_Float32Array((n_126 * 3d));
{ double i_130 = 0d;
for (; (i_130 < n_126); i_130++) { { double u_131 = ((Lib.Random() * 2d) - 1d);
double a_132 = (Lib.Random() * 6.283d);
double r_133 = (600d + (Lib.Random() * 300d));
double s_134 = Math.Sqrt((1d - (u_131 * u_131)));
_ = J.M(pos_127, N.set, ref S[204], J.A(((Lib.Cos(a_132) * s_134) * r_133), (u_131 * r_133), ((Lib.Sin(a_132) * s_134) * r_133)), (i_130 * 3d));
Val c_135 = J.M((Val)new Three.Color(), N.setHSL, ref S[205], (0.55d + (Lib.Random() * 0.15d)), 0.5d, (0.6d + (Lib.Random() * 0.4d)));
_ = J.M(col_128, N.set, ref S[206], J.A(J.Get(c_135, N.r, ref S[207]), J.Get(c_135, N.g, ref S[208]), J.Get(c_135, N.b, ref S[209])), (i_130 * 3d));
} } }
Val geo_129 = (Val)new Three.BufferGeometry();
_ = J.M(geo_129, N.setAttribute, ref S[210], "position", (Val)new Three.BufferAttribute(pos_127, 3d));
_ = J.M(geo_129, N.setAttribute, ref S[211], "color", (Val)new Three.BufferAttribute(col_128, 3d));
_ = J.M(sc_118, N.add, ref S[212], (Val)new Three.Points(geo_129, (Val)new Three.PointsMaterial(J.O(L10, 2d, false, true))));
}
{ Arr t13 = (kept277 ??= J.It(J.A(J.A((-300d), 80d, (-400d), 6961880d, 500d), J.A(350d, (-60d), (-300d), 2779864d, 420d), J.A(0d, 200d, 300d, 14174858d, 380d)))); for (int it13 = 0; it13 < t13.n; it13++) { Val x_136 = J.At(t13.a[it13], 0d);
Val y_137 = J.At(t13.a[it13], 1d);
Val z_138 = J.At(t13.a[it13], 2d);
Val c_139 = J.At(t13.a[it13], 3d);
Val s_140 = J.At(t13.a[it13], 4d);
{ Val n_141 = M_fx.glowSprite_24(c_139, J.N(s_140), 0.16d);
_ = J.M(J.Get(n_141, N.position, ref S[213]), N.set, ref S[214], x_136, y_137, z_138);
_ = J.M(sc_118, N.add, ref S[215], n_141);
} } }
Val sun_120 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(5d, 24d, 16d), (Val)new Three.MeshBasicMaterial(J.O(L5, (Val)new Three.Color(1.6d, 1.4d, 1d))));
_ = J.M(sc_118, N.add, ref S[216], sun_120);
_ = J.M(sc_118, N.add, ref S[217], M_fx.glowSprite_24((Val)(16756816d), 46d, 0.9d));
_ = J.M(sc_118, N.add, ref S[218], M_fx.glowSprite_24((Val)(16773328d), 16d, 1d));
Val planets_121 = J.M(WORLDS_16, N.map, ref S[219], J.F2((_14, w_142, i_143) => { Val ring_144 = (Val)new Three.LineLoop(J.M((Val)new Three.BufferGeometry(), N.setFromPoints, ref S[220], Lib.Array_from(J.O(L11, 128d), J.F2((_15, __149, k_150) => (Val)new Three.Vector3((Lib.Cos(((J.N(k_150) / 128d) * 6.283d)) * J.Gn(w_142, N.r, ref S[221])), 0d, (Lib.Sin(((J.N(k_150) / 128d) * 6.283d)) * J.Gn(w_142, N.r, ref S[222])))))), (Val)new Three.LineBasicMaterial(J.O(L12, 9412816d, true, 0.22d)));
_ = J.M(sc_118, N.add, ref S[223], ring_144);
Val g_145 = (Val)new Three.Group();
_ = J.M(sc_118, N.add, ref S[224], g_145);
Val ball_146 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(J.Get(w_142, N.size, ref S[225]), 32d, 20d), (Val)new Three.MeshBasicMaterial(J.O(L13, planetTexture_19(J.Get(w_142, N.col, ref S[226]), (7d + (J.N(i_143) * 13d)), J.Get(w_142, N.id, ref S[227])))));
_ = J.M(g_145, N.add, ref S[228], ball_146);
Val shade_147 = (Val)new Three.Mesh((Val)new Three.SphereGeometry((J.N(J.Get(w_142, N.size, ref S[229])) * 1.01d), 32d, 20d), (Val)new Three.ShaderMaterial(J.O(L14, true, false, (Val)J.O0(), "varying vec3 vN; varying vec3 vW; void main(){ vN = normalize(mat3(modelMatrix) * normal); vec4 w = modelMatrix * vec4(position,1.0); vW = w.xyz; gl_Position = projectionMatrix * viewMatrix * w; }", "varying vec3 vN; varying vec3 vW; void main(){ float l = dot(vN, normalize(-vW)); gl_FragColor = vec4(0.0, 0.0, 0.02, 0.85 * smoothstep(0.25, -0.35, l)); }")));
_ = J.M(g_145, N.add, ref S[230], shade_147);
Val halo_148 = M_fx.glowSprite_24(J.Get(w_142, N.col, ref S[231]), (J.N(J.Get(w_142, N.size, ref S[232])) * 5d), 0.35d);
_ = J.M(g_145, N.add, ref S[233], halo_148);
if (J.T(J.Get(w_142, N.ring, ref S[234]))) { Val rg_151 = (Val)new Three.Mesh((Val)new Three.RingGeometry((J.N(J.Get(w_142, N.size, ref S[235])) * 1.4d), (J.N(J.Get(w_142, N.size, ref S[236])) * 2.1d), 48d), (Val)new Three.MeshBasicMaterial(J.O(L15, 16754784d, true, 0.4d, Three.DoubleSide, false)));
_ = J.Set(J.Get(rg_151, N.rotation, ref S[238]), N.x, ref S[239], 1.2d);
_ = J.M(g_145, N.add, ref S[240], rg_151);
}
return J.O(L16, w_142, g_145, ball_146, halo_148, ring_144);
}));
Val sel_122 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1d, 0.09d, 6d, 48d), (Val)new Three.MeshBasicMaterial(J.O(L5, (Val)new Three.Color(1.4d, 2d, 2.2d))));
_ = J.Set(J.Get(sel_122, N.rotation, ref S[242]), N.x, ref S[243], (Math.PI / 2d));
_ = J.M(sc_118, N.add, ref S[244], sel_122);
Val shipMark_123 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.5d, 1.4d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L5, (Val)new Three.Color(1.4d, 1.2d, 0.8d))));
_ = J.Set(J.Get(shipMark_123, N.rotation, ref S[246]), N.x, ref S[247], (Math.PI / 2d));
_ = J.M(sc_118, N.add, ref S[248], shipMark_123);
_ = J.M(shipMark_123, N.add, ref S[249], M_fx.glowSprite_24((Val)(16767120d), 3d, 0.8d));
Val panel_124 = J.M(Lib.g_document, N.createElement, ref S[250], "div");
_ = J.Set(J.Get(panel_124, N.style, ref S[252]), N.cssText, ref S[253], "position:fixed;left:50%;bottom:7vh;transform:translateX(-50%);text-align:center;color:#eef2ff;text-shadow:0 .2vh .8vh #000;pointer-events:none;font-family:Marcellus,Georgia,serif;display:none;z-index:30;min-width:60vw");
_ = J.M(J.Get(Lib.g_document, N.body, ref S[254]), N.appendChild, ref S[255], panel_124);
Val top_125 = J.M(Lib.g_document, N.createElement, ref S[256], "div");
_ = J.Set(J.Get(top_125, N.style, ref S[258]), N.cssText, ref S[259], "position:fixed;left:50%;top:6vh;transform:translateX(-50%);color:#f1e4c2;font:700 3vh \"Marcellus SC\",Georgia,serif;display:none;z-index:30;pointer-events:none");
_ = J.Set(top_125, N.textContent, ref S[260], "The star map");
_ = J.M(J.Get(Lib.g_document, N.body, ref S[261]), N.appendChild, ref S[262], top_125);
return J.O(L17, sc_118, cam_119, planets_121, sel_122, shipMark_123, panel_124, top_125, (Val)new Three.Vector3(), (Val)new Three.Vector3(0d, 80d, 110d));
}
public static Val Voyage_21_known(Val self, Val w_152) { return (Val)((!J.T(J.Get(w_152, N.locked, ref S[263])) && (J.Eq(J.Get(w_152, N.id, ref S[264]), (Val)("wisp")) || !!J.T((J.NN(out Val t20, J.Get(J.Get(J.Get(self, N.G, ref S[265]), N.state, ref S[266]), N.wonders, ref S[267])) ? J.GetK(t20, J.Get(w_152, N.id, ref S[268])) : default(Val))))));
}
public static Val Voyage_21_openMap(Val self) { Val G_153 = default(Val);
G_153 = J.Get(self, N.G, ref S[269]);
if (!J.T(J.Get(self, N.mapData, ref S[270]))) { _ = J.Set(self, N.mapData, ref S[272], J.M(self, N.buildMap, ref S[271]));
}
Val M_154 = J.Get(self, N.mapData, ref S[273]);
_ = J.Set(self, N.map, ref S[277], J.O(L18, J.M(WORLDS_16, N.findIndex, ref S[274], J.F1((_18, w_155) => (Val)(J.Eq(J.Get(w_155, N.id, ref S[275]), worldOf_18(J.Get(G_153, N.region, ref S[276])))))), 0d, 0d));
_ = J.Set(J.Get(J.Get(M_154, N.panel, ref S[280]), N.style, ref S[281]), N.display, ref S[282], "block");
_ = J.Set(J.Get(J.Get(M_154, N.top, ref S[285]), N.style, ref S[286]), N.display, ref S[287], "block");
_ = J.Set(G_153, N.mapView, ref S[290], J.O(L19, J.Get(M_154, N.sc, ref S[288]), J.Get(M_154, N.cam, ref S[289])));
_ = J.M(J.Get(G_153, N.ui, ref S[291]), N.showHud, ref S[292], false);
_ = J.Set(J.Get(M_154, N.cam, ref S[294]), N.aspect, ref S[295], (J.N(Lib.g_innerWidth) / J.N(Lib.g_innerHeight)));
_ = J.M(J.Get(M_154, N.cam, ref S[296]), N.updateProjectionMatrix, ref S[297]);
_ = J.M(J.Get(G_153, N.ui, ref S[298]), N.prompt, ref S[299], Val.Null);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = J.M(self, N.drawPanel, ref S[300]);
_ = J.M(J.Get(G_153, N.ui, ref S[301]), N.flash, ref S[302], 0.6d, "#0b0f1a");
return default(Val);
}
public static Val Voyage_21_closeMap(Val self) { Val M_156 = J.Get(self, N.mapData, ref S[303]);
_ = J.Set(J.Get(J.Get(M_156, N.panel, ref S[306]), N.style, ref S[307]), N.display, ref S[308], "none");
_ = J.Set(J.Get(J.Get(M_156, N.top, ref S[311]), N.style, ref S[312]), N.display, ref S[313], "none");
_ = J.Set(J.Get(self, N.G, ref S[315]), N.mapView, ref S[316], Val.Null);
_ = J.M(J.Get(J.Get(self, N.G, ref S[317]), N.ui, ref S[318]), N.showHud, ref S[319], true);
_ = J.Set(self, N.map, ref S[320], Val.Null);
return default(Val);
}
public static Val Voyage_21_drawPanel(Val self) { if ((J.N(J.Get(J.Get(self, N.map, ref S[323]), N.sel, ref S[324])) < 0d)) { Val n_163 = (J.T(out Val t27, (J.NN(out Val t28, J.Get(J.Get(self, N.G, ref S[325]), N.missions, ref S[326])) ? J.M(t28, N.found, ref S[327]) : default(Val))) ? t27 : (Val)(0d));
bool here_164 = J.Eq(worldOf_18(J.Get(J.Get(self, N.G, ref S[328]), N.region, ref S[329])), (Val)("sun"));
Val sent_165 = J.M(J.Get(J.Get(self, N.G, ref S[330]), N.story, ref S[331]), N.gateOpen, ref S[332]);
Val open_166 = (J.T(out Val t29, (Val)((J.N(n_163) >= SUN_GATE_15))) ? sent_165 : t29);
double done_167 = J.Gn(J.Get(J.Get(self, N.G, ref S[333]), N.state, ref S[334]), N.sunEnd, ref S[335]);
string act_168 = (here_164 ? "You are here &nbsp;&nbsp; " : (J.T(open_166) ? "<span class=\"btn a\">A</span> Sail into the sun &nbsp;&nbsp; " : ""));
_ = J.Set(J.Get(J.Get(self, N.mapData, ref S[346]), N.panel, ref S[347]), N.innerHTML, ref S[348], string.Concat(new string[] { "<div style=\"font-size:6vh;font-weight:700\">The Sun</div><div style=\"font-size:2.6vh;opacity:.85;margin:1vh 0 1vh\">", (J.T(done_167) ? "Burning brightly. Somebody's up there looking after the lamps." : ((J.N(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[342]), N.story, ref S[343]), N.S, ref S[344]), N.told, ref S[345])) >= 2d) ? "What's left of it. Something is still up there, holding on." : "It broke three years ago. Orrin sailed there just before, and the ship came home empty.")), "</div><div style=\"font-size:2.8vh;color:#ffd25a;margin-bottom:2.2vh\">", (J.T(open_166) ? "The gate is open" : ((J.N(n_163) >= SUN_GATE_15) ? "That's all fourteen pieces. Talk to Sable before you go" : string.Concat("Its gate opens when you have all ", J.S(SUN_GATE_15), " pieces &nbsp;&middot;&nbsp; you have ", J.S(n_163)))), "</div><div style=\"font:2.4vh sans-serif\">", act_168, "<span class=\"btn b\">B</span> Leave the helm &nbsp;&nbsp; &#9664; &#9654; choose</div>" }));
return default(Val);
}
Val w_157 = J.GetK(WORLDS_16, J.Get(J.Get(self, N.map, ref S[349]), N.sel, ref S[350]));
bool here_158 = J.Eq(J.Get(w_157, N.id, ref S[351]), worldOf_18(J.Get(J.Get(self, N.G, ref S[352]), N.region, ref S[353])));
Val k_159 = J.M(self, N.known, ref S[354], w_157);
Val name_160 = (J.T(k_159) ? J.Get(w_157, N.name, ref S[355]) : (Val)("? ? ?"));
string sub_161 = (J.T(k_159) ? (J.S(J.Get(w_157, N.sub, ref S[356])) + (J.Eq(J.Get(w_157, N.id, ref S[357]), (Val)("wisp")) ? "" : (J.T(J.M(J.Get(J.Get(self, N.G, ref S[358]), N.story, ref S[359]), N.awake, ref S[360], J.Get(w_157, N.id, ref S[361]))) ? " &nbsp;&middot;&nbsp; <span style=\"color:#ffd25a\">awake</span>" : " &nbsp;&middot;&nbsp; still asleep"))) : "It's out here somewhere, but nobody's found it yet.");
string act_162 = (!J.T(k_159) ? "" : (here_158 ? "You are here" : string.Concat("<span class=\"btn a\">A</span> Sail to ", J.S(J.Get(w_157, N.name, ref S[362])))));
_ = J.Set(J.Get(J.Get(self, N.mapData, ref S[365]), N.panel, ref S[366]), N.innerHTML, ref S[367], string.Concat(new string[] { "<div style=\"font-size:6vh;font-weight:700\">", J.S(name_160), "</div><div style=\"font-size:2.6vh;opacity:.85;margin:1vh 0 2.4vh\">", sub_161, "</div><div style=\"font:2.4vh sans-serif\">", act_162, " &nbsp;&nbsp; <span class=\"btn b\">B</span> Leave the helm &nbsp;&nbsp; &#9664; &#9654; choose</div>" }));
return default(Val);
}
public static Val Voyage_21_updateMap(Val self, Val dt_169) { Val M_170 = J.Get(self, N.mapData, ref S[368]);
Val m_171 = J.Get(self, N.map, ref S[369]);
_ = J.Set(m_171, N.t, ref S[371], J.Add(J.Get(m_171, N.t, ref S[370]), dt_169));
_ = J.Set(self, N.t, ref S[373], J.Add(J.Get(self, N.t, ref S[372]), dt_169));
double x_172 = (J.T(out double t32, J.Gn(M_input.input_9, N.moveX, ref S[374])) ? t32 : 0d);
double dir_173 = (((x_172 > 0.5d) && (J.Gn(m_171, N.lastX, ref S[376]) <= 0.5d)) ? 1d : (((x_172 < (-0.5d)) && (J.Gn(m_171, N.lastX, ref S[378]) >= (-0.5d))) ? (-1d) : 0d));
_ = J.Set(m_171, N.lastX, ref S[379], x_172);
if (J.T(dir_173)) { _ = J.Set(m_171, N.sel, ref S[381], ((J.N(J.Add(J.Add(J.Add(J.Add(J.Get(m_171, N.sel, ref S[380]), (Val)(1d)), (Val)(dir_173)), (Val)(J.Len(WORLDS_16))), (Val)(1d))) % (J.Len(WORLDS_16) + 1d)) - 1d));
_ = M_audio.sfx_20((Val)("ui"), 1d);
_ = J.M(self, N.drawPanel, ref S[382]);
}
{ Arr t33 = J.It(J.Get(M_170, N.planets, ref S[383])); for (int it33 = 0; it33 < t33.n; it33++) { Val p_181 = t33.a[it33];
{ Val a_182 = J.Add(J.Get(J.Get(p_181, N.w, ref S[384]), N.a, ref S[385]), (Val)(((J.N(J.Get(self, N.t, ref S[386])) * (6d / J.Gn(J.Get(p_181, N.w, ref S[387]), N.r, ref S[388]))) * 0.02d)));
_ = J.M(J.Get(J.Get(p_181, N.g, ref S[389]), N.position, ref S[390]), N.set, ref S[391], (Lib.Cos(J.N(a_182)) * J.Gn(J.Get(p_181, N.w, ref S[392]), N.r, ref S[393])), 0d, (Lib.Sin(J.N(a_182)) * J.Gn(J.Get(p_181, N.w, ref S[394]), N.r, ref S[395])));
_ = J.Set(J.Tmp(out Val t34, J.Get(J.Get(p_181, N.ball, ref S[396]), N.rotation, ref S[397])), N.y, ref S[399], (J.Yn(t34, ref S[398]) + (J.N(dt_169) * 0.2d)));
Val k_183 = J.M(self, N.known, ref S[400], J.Get(p_181, N.w, ref S[401]));
_ = J.M(J.Get(J.Get(J.Get(p_181, N.ball, ref S[402]), N.material, ref S[403]), N.color, ref S[404]), N.setHex, ref S[405], (J.T(k_183) ? 16777215d : 3420746d));
_ = J.Set(J.Get(J.Get(p_181, N.halo, ref S[408]), N.material, ref S[409]), N.opacity, ref S[410], (J.T(k_183) ? 0.35d : 0.12d));
} } }
Val cur_174 = ((J.N(J.Get(m_171, N.sel, ref S[412])) < 0d) ? J.O(L20, J.O(L21, (Val)new Three.Vector3()), J.O(L22, 5.6d, "sun")) : J.GetK(J.Get(M_170, N.planets, ref S[413]), J.Get(m_171, N.sel, ref S[414])));
double hi_175 = J.N(J.M(WORLDS_16, N.findIndex, ref S[415], J.F1((_22, w_184) => (Val)(J.Eq(J.Get(w_184, N.id, ref S[416]), worldOf_18(J.Get(J.Get(self, N.G, ref S[417]), N.region, ref S[418])))))));
Val here_176 = ((hi_175 < 0d) ? J.O(L20, J.O(L21, (Val)new Three.Vector3()), J.O(L23, 5.6d)) : J.At(J.Get(M_170, N.planets, ref S[419]), hi_175));
_ = J.M(J.Get(J.Get(M_170, N.sel, ref S[420]), N.position, ref S[421]), N.copy, ref S[422], J.Get(J.Get(cur_174, N.g, ref S[423]), N.position, ref S[424]));
_ = J.M(J.Get(J.Get(M_170, N.sel, ref S[425]), N.scale, ref S[426]), N.setScalar, ref S[427], ((J.N(J.Get(J.Get(cur_174, N.w, ref S[428]), N.size, ref S[429])) * 1.7d) + (Lib.Sin((J.N(J.Get(m_171, N.t, ref S[430])) * 4d)) * 0.15d)));
double sa_177 = (J.N(J.Get(self, N.t, ref S[431])) * 1.5d);
_ = J.M(J.M(J.Get(J.Get(M_170, N.shipMark, ref S[432]), N.position, ref S[433]), N.copy, ref S[434], J.Get(J.Get(here_176, N.g, ref S[435]), N.position, ref S[436])), N.add, ref S[437], J.M(v3_14, N.set, ref S[438], ((Lib.Cos(sa_177) * J.N(J.Get(J.Get(here_176, N.w, ref S[439]), N.size, ref S[440]))) * 2.4d), 1d, ((Lib.Sin(sa_177) * J.N(J.Get(J.Get(here_176, N.w, ref S[441]), N.size, ref S[442]))) * 2.4d)));
_ = J.Set(J.Get(J.Get(M_170, N.shipMark, ref S[445]), N.rotation, ref S[446]), N.z, ref S[447], (-sa_177));
Val want_178 = J.M(J.M(J.Get(J.Get(cur_174, N.g, ref S[448]), N.position, ref S[449]), N.clone, ref S[450]), N.multiplyScalar, ref S[451], 0.85d);
Val wantCam_179 = J.M(J.M(J.M(want_178, N.clone, ref S[452]), N.add, ref S[453], J.M(v3_14, N.set, ref S[454], 0d, 26d, 44d)), N.lerp, ref S[455], (Val)new Three.Vector3(0d, 90d, 120d), 0.35d);
double k_180 = Lib.Min(1d, (J.N(dt_169) * 3d));
_ = J.M(J.Get(M_170, N.look, ref S[456]), N.lerp, ref S[457], want_178, k_180);
_ = J.M(J.Get(M_170, N.camPos, ref S[458]), N.lerp, ref S[459], wantCam_179, k_180);
_ = J.M(J.Get(J.Get(M_170, N.cam, ref S[460]), N.position, ref S[461]), N.copy, ref S[462], J.Get(M_170, N.camPos, ref S[463]));
_ = J.M(J.Get(M_170, N.cam, ref S[464]), N.lookAt, ref S[465], J.Get(M_170, N.look, ref S[466]));
if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[467]), N.back, ref S[468])) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[469]), N.pause, ref S[470])))) { _ = J.M(self, N.closeMap, ref S[471]);
_ = M_audio.sfx_20((Val)("ui"), 1d);
return default(Val);
}
if (((((((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[472]), N.jump, ref S[473])) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[474]), N.confirm, ref S[475]))) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[476]), N.interact, ref S[477]))) && (J.N(J.Get(m_171, N.sel, ref S[479])) < 0d)) && (J.N((J.T(out Val t39, (J.NN(out Val t40, J.Get(J.Get(self, N.G, ref S[483]), N.missions, ref S[484])) ? J.M(t40, N.found, ref S[485]) : default(Val))) ? t39 : (Val)(0d))) >= SUN_GATE_15)) && J.T(J.M(J.Get(J.Get(self, N.G, ref S[486]), N.story, ref S[487]), N.gateOpen, ref S[488]))) && !J.Eq(worldOf_18(J.Get(J.Get(self, N.G, ref S[489]), N.region, ref S[490])), (Val)("sun")))) { _ = J.M(self, N.closeMap, ref S[491]);
_ = J.M(self, N.sail, ref S[492], SUN_W_17);
return default(Val);
}
if ((((((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[493]), N.jump, ref S[494])) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[495]), N.confirm, ref S[496]))) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[497]), N.interact, ref S[498]))) && (J.N(J.Get(m_171, N.sel, ref S[500])) >= 0d)) && J.T(J.M(self, N.known, ref S[501], J.Get(cur_174, N.w, ref S[502])))) && !J.Eq(J.Get(J.Get(cur_174, N.w, ref S[503]), N.id, ref S[504]), worldOf_18(J.Get(J.Get(self, N.G, ref S[505]), N.region, ref S[506]))))) { _ = J.M(self, N.closeMap, ref S[507]);
_ = J.M(self, N.sail, ref S[508], J.Get(cur_174, N.w, ref S[509]));
}
return default(Val);
}
public static Val Voyage_21_sail(Val self, Val w_185) { Val G_186 = J.Get(self, N.G, ref S[510]);
_ = J.Set(self, N.travel, ref S[511], J.O(L24, 0d, w_185, false));
_ = J.Set(J.Get(G_186, N.player, ref S[513]), N.frozen, ref S[514], true);
_ = J.M(J.Get(G_186, N.ui, ref S[515]), N.fadeTo, ref S[516], 1d, 1.2d);
_ = M_audio.sfx_20((Val)("combo"), 1d);
_ = M_input.rumble_8(0.6d, 0.6d, 500d);
return default(Val);
}
public static Val Voyage_21_update(Val self, Val dt_187) { Val G_188 = J.Get(self, N.G, ref S[517]);
Val s_189 = J.Get(self, N.ship, ref S[518]);
if (J.T(J.Get(s_189, N.visible, ref S[519]))) { Val u_192 = J.Get(s_189, N.userData, ref S[520]);
_ = J.Set(J.Tmp(out Val t42, J.Get(J.Get(u_192, N.prop, ref S[521]), N.rotation, ref S[522])), N.z, ref S[525], (J.Zn(t42, ref S[523]) + (J.N(dt_187) * (J.T(J.Get(self, N.travel, ref S[524])) ? 14d : 2d))));
_ = J.Set(J.Get(s_189, N.position, ref S[532]), N.y, ref S[533], (J.Yn(J.Get(J.GetK(J.Get(self, N.moors, ref S[527]), J.Get(self, N.at, ref S[528])), N.c, ref S[529]), ref S[530]) + (Lib.Sin((J.N(J.Get(G_188, N.time, ref S[531])) * 1.1d)) * 0.06d)));
_ = J.M(J.Get(J.Get(u_192, N.beacon, ref S[534]), N.scale, ref S[535]), N.setScalar, ref S[536], (2d + (Lib.Sin((J.N(J.Get(G_188, N.time, ref S[537])) * 3d)) * 0.3d)));
}
Val tr_190 = J.Get(self, N.travel, ref S[538]);
if (!J.T(tr_190)) { return default(Val);
}
Val pl_191 = J.Get(G_188, N.player, ref S[539]);
if (J.T(J.Get(tr_190, N.wait, ref S[540]))) { if (!J.T(J.Get(J.Get(tr_190, N.wait, ref S[541]), N.done, ref S[542]))) { return default(Val);
}
_ = J.Set(tr_190, N.wait, ref S[543], Val.Null);
}
_ = J.Set(tr_190, N.t, ref S[545], J.Add(J.Get(tr_190, N.t, ref S[544]), dt_187));
if (((J.N(J.Get(tr_190, N.t, ref S[547])) > 1.4d) && !J.T(J.Get(tr_190, N.built, ref S[548])))) { _ = J.Set(tr_190, N.built, ref S[549], true);
_ = J.Set(tr_190, N.wait, ref S[557], J.M(G_188, N.loadWorld, ref S[550], J.Get(J.Get(tr_190, N.w, ref S[551]), N.home, ref S[552]), (J.Eq(J.Get(J.Get(tr_190, N.w, ref S[553]), N.id, ref S[554]), (Val)("wisp")) ? (Val)("Wispwild") : J.Get(J.Get(tr_190, N.w, ref S[555]), N.name, ref S[556]))));
if (J.T(J.Get(tr_190, N.wait, ref S[558]))) { return default(Val);
}
}
if ((J.T(J.Get(tr_190, N.moved, ref S[559])) && !J.T(J.Get(tr_190, N.shown, ref S[560])))) { _ = J.Set(tr_190, N.shown, ref S[561], true);
_ = J.M(J.Get(G_188, N.ui, ref S[562]), N.sail, ref S[563], Val.Null);
_ = J.M(J.Get(G_188, N.ui, ref S[564]), N.fadeTo, ref S[565], 0d, 1.6d);
}
if ((J.T(J.Get(tr_190, N.built, ref S[566])) && !J.T(J.Get(tr_190, N.moved, ref S[567])))) { _ = J.Set(tr_190, N.moved, ref S[568], true);
Val dest_193 = J.Get(J.Get(tr_190, N.w, ref S[569]), N.home, ref S[570]);
_ = J.M(self, N.moorAt, ref S[571], dest_193);
Val h_194 = J.M(self, N.helmPos, ref S[572]);
_ = J.M(pl_191, N.teleport, ref S[573], J.M(J.M(J.M(h_194, N.clone, ref S[574]), N.add, ref S[575], J.M(v3_14, N.set, ref S[576], 0d, 0.2d, 0d)), N.addScaledVector, ref S[577], J.Get(J.GetK(J.Get(self, N.moors, ref S[578]), dest_193), N.dir, ref S[579]), (-0.01d)), J.Y(J.Get(J.Get(self, N.ship, ref S[580]), N.rotation, ref S[581]), ref S[582]));
_ = J.M(J.Get(pl_191, N.lastSafe, ref S[583]), N.copy, ref S[584], J.Get(J.GetK(J.Get(self, N.moors, ref S[585]), dest_193), N.shore, ref S[586]));
_ = J.Set(G_188, N.region, ref S[587], dest_193);
_ = M_levels.showLevel_12(G_188, M_levels.levelFor_14(dest_193));
_ = J.M(G_188, N.snapCamera, ref S[588]);
_ = J.Set(tr_190, N.wait, ref S[590], J.M(G_188, N.paintWorld, ref S[589]));
}
if ((J.N(J.Get(tr_190, N.t, ref S[592])) > 2.4d)) { _ = J.Set(self, N.travel, ref S[593], Val.Null);
_ = J.Set(pl_191, N.frozen, ref S[594], false);
_ = J.Set(J.Get(G_188, N.state, ref S[598]), N.checkpoint, ref S[599], J.Get(J.Get(tr_190, N.w, ref S[596]), N.home, ref S[597]));
Val L_195 = M_levels.lookOf_16(M_levels.levelFor_14(J.Get(J.Get(tr_190, N.w, ref S[600]), N.home, ref S[601])));
_ = J.M(J.Get(G_188, N.ui, ref S[602]), N.banner, ref S[603], (J.Eq(J.Get(J.Get(tr_190, N.w, ref S[604]), N.id, ref S[605]), (Val)("wisp")) ? "home again" : "a new world"), (J.Eq(J.Get(J.Get(tr_190, N.w, ref S[606]), N.id, ref S[607]), (Val)("wisp")) ? (Val)("Wispwild") : J.Get(J.Get(tr_190, N.w, ref S[608]), N.name, ref S[609])), (J.Eq(J.Get(J.Get(tr_190, N.w, ref S[610]), N.id, ref S[611]), (Val)("wisp")) ? (Val)("Lantern Rest") : J.Get(L_195, N.sub, ref S[612])));
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[613]), N.id, ref S[614]), (Val)("cinder")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[615]), N.seen, ref S[616]), N.cinder, ref S[617])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[620]), N.seen, ref S[621]), N.cinder, ref S[622], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[623]), N.objective, ref S[624], "Seal the three ash vents of Cinderglass &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[625]), N.hint, ref S[626], "Lava burns, even a little above it. Water cools it into stone for a while.", 12d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[627]), N.id, ref S[628]), (Val)("clock")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[629]), N.seen, ref S[630]), N.clock, ref S[631])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[634]), N.seen, ref S[635]), N.clock, ref S[636], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[637]), N.objective, ref S[638], "Wind the three clocks of Clockroot &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[639]), N.hint, ref S[640], "Wind turns the old gears here, and the gears drive the machines. They only run while the gear spins.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[641]), N.id, ref S[642]), (Val)("gliss")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[643]), N.seen, ref S[644]), N.gliss, ref S[645])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[648]), N.seen, ref S[649]), N.gliss, ref S[650], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[651]), N.objective, ref S[652], "Light the three frost lanterns of Glissmere &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[653]), N.hint, ref S[654], "A frozen mere, and blocks of ice that slide until something stops them. A gust shoves one; Tide freezes open water for a while; Ember melts snow and cracked ice; Terra raises a stud from the lake bed.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[655]), N.id, ref S[656]), (Val)("mum")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[657]), N.seen, ref S[658]), N.mum, ref S[659])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[662]), N.seen, ref S[663]), N.mum, ref S[664], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[665]), N.objective, ref S[666], "Light the three stage lanterns of Mummerfold &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[667]), N.hint, ref S[668], "A green hill of players' yards, where bronze mummers stand asleep. Ember wakes one and it copies your every step; Tide puts it back to sleep. Only a mummer is heavy enough to press a plate.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[669]), N.id, ref S[670]), (Val)("span")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[671]), N.seen, ref S[672]), N.span, ref S[673])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[676]), N.seen, ref S[677]), N.span, ref S[678], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[679]), N.objective, ref S[680], "Light the three beacons of Spanfell &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[681]), N.hint, ref S[682], "A high moor strung with old ropeways. Jump into a line to catch a pulley; it runs downhill and you come to rest in its dip. Terra raises a tower a step, fire tightens a hemp line and water lets it sag.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[683]), N.id, ref S[684]), (Val)("sway")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[685]), N.seen, ref S[686]), N.sway, ref S[687])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[690]), N.seen, ref S[691]), N.sway, ref S[692], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[693]), N.objective, ref S[694], "Light the three canopy lanterns of Swaybough &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[695]), N.hint, ref S[696], "A forest of great trees hung with lianas. Jump into a liana to catch hold and swing; push the stick the way you want to go and let go with A. A gust swings a liana, water grows it longer and fire burns it shorter.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[697]), N.id, ref S[698]), (Val)("slip")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[699]), N.seen, ref S[700]), N.slip, ref S[701])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[704]), N.seen, ref S[705]), N.slip, ref S[706], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[707]), N.objective, ref S[708], "Light the three kilns of Slipdale &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[709]), N.hint, ref S[710], "A dale of clay. A gust bends a soft clay column away from you, a little at a time, until it rests on something. Soft clay gives under your weight; Ember bakes it hard, and then it holds you. Tide softens baked clay, and Terra on a clay bed raises a new column.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[711]), N.id, ref S[712]), (Val)("lode")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[713]), N.seen, ref S[714]), N.lode, ref S[715])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[718]), N.seen, ref S[719]), N.lode, ref S[720], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[721]), N.objective, ref S[722], "Light the three beacons of Lodemoor &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[723]), N.hint, ref S[724], "A moor of standing lodestones. A stone pulls iron within its ring: crates slide to it, slabs and skiffs float to it. Ember heats a stone so it lets its iron go; Tide cools it so it pulls again. A gust pushes iron, and a Terra pillar here is a lodestone too.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[725]), N.id, ref S[726]), (Val)("trun")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[727]), N.seen, ref S[728]), N.trun, ref S[729])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[732]), N.seen, ref S[733]), N.trun, ref S[734], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[735]), N.objective, ref S[736], "Light the three beacons of Trundlewick &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[737]), N.hint, ref S[738], "An old quarry, and its carts still run. A cart rolls downhill on its own; a gust shoves it, or throws the points. Fill a cart's kettle with Tide and light it with Ember, and it runs under steam, up any grade.", 15d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[739]), N.id, ref S[740]), (Val)("wool")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[741]), N.seen, ref S[742]), N.wool, ref S[743])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[746]), N.seen, ref S[747]), N.wool, ref S[748], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[749]), N.objective, ref S[750], "Light the three beacons of Woolbright &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[751]), N.hint, ref S[752], "Rolling downs and a glowing flock. Lumbs keep a step away from you, so walking behind them drives them. Fire scares them, water draws them to drink, a gust pushes them. Pen enough in a fold and its beacon lights.", 15d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[753]), N.id, ref S[754]), (Val)("weir")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[755]), N.seen, ref S[756]), N.weir, ref S[757])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[760]), N.seen, ref S[761]), N.weir, ref S[762], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[763]), N.objective, ref S[764], "Light the three beacons of Weirholm &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[765]), N.hint, ref S[766], "A terraced hill. The spring on the summit splits its water evenly among the channels that are open. A Terra stone in a channel's mouth dams it and sends the water the other ways; a gust swings a sluice gate; fire on a full pool makes steam.", 15d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[767]), N.id, ref S[768]), (Val)("tind")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[769]), N.seen, ref S[770]), N.tind, ref S[771])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[774]), N.seen, ref S[775]), N.tind, ref S[776], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[777]), N.objective, ref S[778], "Light the three beacons of Tinderfell &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[779]), N.hint, ref S[780], "A dry heath. Ember sets the grass alight and the fire runs on by itself, the way the wind blows. A gust turns the wind; water stops the fire; a Terra pillar breaks its path. Over a burning field, the hot air carries you up.", 15d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[781]), N.id, ref S[782]), (Val)("year")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[783]), N.seen, ref S[784]), N.year, ref S[785])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[788]), N.seen, ref S[789]), N.year, ref S[790], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[791]), N.objective, ref S[792], "Light the three beacons of Yearwood &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[793]), N.hint, ref S[794], "The year is stuck in winter here. Cast at a season stone to turn it: Tide for spring, Ember for summer, Gale for autumn, Terra for winter. The whole wood changes.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[795]), N.id, ref S[796]), (Val)("ring")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[797]), N.seen, ref S[798]), N.ring, ref S[799])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[802]), N.seen, ref S[803]), N.ring, ref S[804], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[805]), N.objective, ref S[806], "Light the three beacons of Ringwold &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[807]), N.hint, ref S[808], "Every stone ring here has a twin. Go in at a glowing face and you come out of its twin, and so do your spells. A gust turns a ring on a turntable; Terra raises a sunken one.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[809]), N.id, ref S[810]), (Val)("roll")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[811]), N.seen, ref S[812]), N.roll, ref S[813])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[816]), N.seen, ref S[817]), N.roll, ref S[818], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[819]), N.objective, ref S[820], "Ring the three gongs of Tumbledown &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[821]), N.hint, ref S[822], "Boulders roll downhill and a long way on. A gust shoves one, a Terra pillar stops it, water makes mud that holds it, and fire burns the chocks and gates.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[823]), N.id, ref S[824]), (Val)("tee")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[825]), N.seen, ref S[826]), N.tee, ref S[827])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[830]), N.seen, ref S[831]), N.tee, ref S[832], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[833]), N.objective, ref S[834], "Light the three brass lamps of Teeterfall &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[835]), N.hint, ref S[836], "The heavier pan sinks. You weigh one and a half, a splash of water one, a Terra stone two. Fire boils water away; a gust knocks a stone out.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[837]), N.id, ref S[838]), (Val)("bub")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[839]), N.seen, ref S[840]), N.bub, ref S[841])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[844]), N.seen, ref S[845]), N.bub, ref S[846], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[847]), N.objective, ref S[848], "Light the three pearl lamps of Bubblemere &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[849]), N.hint, ref S[850], "Tide on an anemone blows a bubble you can stand on. It rises, hovers and pops. A gust pushes it; fire pops it.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[851]), N.id, ref S[852]), (Val)("cap")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[853]), N.seen, ref S[854]), N.cap, ref S[855])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[858]), N.seen, ref S[859]), N.cap, ref S[860], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[861]), N.objective, ref S[862], "Light the three glowcaps of Capwood &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[863]), N.hint, ref S[864], "Mushroom caps throw you. Tide grows a cap (a higher bounce), ember shrinks it, a gust tilts it so it throws you that way.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[865]), N.id, ref S[866]), (Val)("echo")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[867]), N.seen, ref S[868]), N.echo, ref S[869])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[872]), N.seen, ref S[873]), N.echo, ref S[874], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[875]), N.objective, ref S[876], "Light the three echo lamps of Echovale &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[877]), N.hint, ref S[878], "Stand on an echo stone and cast: a few seconds later the stone casts the same spell again, from there. Be in two places at once.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[879]), N.id, ref S[880]), (Val)("prism")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[881]), N.seen, ref S[882]), N.prism, ref S[883])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[886]), N.seen, ref S[887]), N.prism, ref S[888], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[889]), N.objective, ref S[890], "Light the three prism lamps of Prismhold &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[891]), N.hint, ref S[892], "Every crystal here keeps the last spell that touched it: ember lifts, gale blows, tide spouts, and a Terra pillar beside one grows it a column.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[893]), N.id, ref S[894]), (Val)("storm")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[895]), N.seen, ref S[896]), N.storm, ref S[897])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[900]), N.seen, ref S[901]), N.storm, ref S[902], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[903]), N.objective, ref S[904], "Strike the three lightning rods of Stormcrest &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[905]), N.hint, ref S[906], "Clouds hold you up here. Wind pushes them, hot air lifts them, and three soakings make a thundercloud.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[907]), N.id, ref S[908]), (Val)("dune")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[909]), N.seen, ref S[910]), N.dune, ref S[911])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[914]), N.seen, ref S[915]), N.dune, ref S[916], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[917]), N.objective, ref S[918], "Wake the three sundials of Dunereach &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[919]), N.hint, ref S[920], "Mind the quicksand. Water firms it for a while; fire bakes wet sand into glass. Wind moves dunes.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[921]), N.id, ref S[922]), (Val)("moon")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[923]), N.seen, ref S[924]), N.moon, ref S[925])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[928]), N.seen, ref S[929]), N.moon, ref S[930], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[931]), N.objective, ref S[932], "Light the three moon beacons &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[933]), N.hint, ref S[934], "You weigh half as much here. The pale bridges are only solid where light falls on them.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[935]), N.id, ref S[936]), (Val)("bloom")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[937]), N.seen, ref S[938]), N.bloom, ref S[939])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[942]), N.seen, ref S[943]), N.bloom, ref S[944], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[945]), N.objective, ref S[946], "Open the three sunflowers of Bloomreach &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[947]), N.hint, ref S[948], "Things grow fast here. Water wakes a vine bud; fire burns vines and thorns; wind carries seeds.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[949]), N.id, ref S[950]), (Val)("sun")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[951]), N.seen, ref S[952]), N.sun, ref S[953])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[956]), N.seen, ref S[957]), N.sun, ref S[958], 1d);
_ = J.Set(J.Get(G_188, N.state, ref S[960]), N.sunOpen, ref S[961], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[962]), N.objective, ref S[963], "Light the three sun lamps &nbsp; 0 / 3", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[964]), N.id, ref S[965]), (Val)("tide")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[966]), N.seen, ref S[967]), N.tide, ref S[968])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[971]), N.seen, ref S[972]), N.tide, ref S[973], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[974]), N.objective, ref S[975], "Sound the three conch shrines of Tidewell &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[976]), N.hint, ref S[977], "The sea here rises and falls. Low tide uncovers the sandbars; deep water sweeps you back to shore. Watch the gauge.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_190, N.w, ref S[978]), N.id, ref S[979]), (Val)("rime")) && !J.T(J.Get(J.Get(J.Get(G_188, N.state, ref S[980]), N.seen, ref S[981]), N.rime, ref S[982])))) { _ = J.Set(J.Get(J.Get(G_188, N.state, ref S[985]), N.seen, ref S[986]), N.rime, ref S[987], 1d);
_ = J.M(J.Get(G_188, N.ui, ref S[988]), N.objective, ref S[989], "Light the three watchfires of Rimehollow &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_188, N.ui, ref S[990]), N.hint, ref S[991], "It is bitterly cold here. Away from fire your warmth drains, faster in the blizzard. Water freezes where it lands.", 13d);
}
_ = J.M(G_188, N.save, ref S[992]);
}
return default(Val);
}
public static Val worldOf_18(Val region_22) => (J.Eq(region_22, (Val)("sun")) ? (Val)("sun") : (J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[993], region_22)) ? (Val)("cinder") : (J.T(J.M(M_world.SOLO_64, N.includes, ref S[994], region_22)) ? region_22 : (Val)("wisp"))));
public static Val planetTexture_19(Val col_23, double seed_24, Val kind_25) { double a_28 = default(double);
Val c_26 = J.M(Lib.g_document, N.createElement, ref S[995], "canvas");
_ = J.Set(c_26, N.width, ref S[996], 256d);
_ = J.Set(c_26, N.height, ref S[997], 128d);
Val x_27 = J.M(c_26, N.getContext, ref S[998], "2d");
a_28 = seed_24;
double R_29() { _ = (a_28 = ((a_28 * 16807d) % 2147483647d));
return (a_28 / 2147483647d);
}
Val base_30 = (Val)new Three.Color(col_23);
_ = J.Set(x_27, N.fillStyle, ref S[1002], ("#" + J.S(J.M(J.M(J.M(base_30, N.clone, ref S[999]), N.multiplyScalar, ref S[1000], 0.55d), N.getHexString, ref S[1001]))));
_ = J.M(x_27, N.fillRect, ref S[1003], 0d, 0d, 256d, 128d);
{ double i_32 = 0d;
for (; (i_32 < 70d); i_32++) { { _ = J.Set(x_27, N.fillStyle, ref S[1007], ("#" + J.S(J.M(J.M(J.M(base_30, N.clone, ref S[1004]), N.lerp, ref S[1005], (Val)new Three.Color(((R_29() < 0.5d) ? 16777215d : 0d)), (R_29() * 0.4d)), N.getHexString, ref S[1006]))));
_ = J.Set(x_27, N.globalAlpha, ref S[1008], 0.5d);
_ = J.M(x_27, N.beginPath, ref S[1009]);
_ = J.MN(x_27, N.ellipse, ref S[1010], J.L((R_29() * 256d), (R_29() * 128d), (8d + (R_29() * 30d)), (3d + (R_29() * 9d)), 0d, 0d, 6.3d));
_ = J.M(x_27, N.fill, ref S[1011]);
} } }
if (J.Eq(kind_25, (Val)("wisp"))) { _ = J.Set(x_27, N.globalAlpha, ref S[1012], 1d);
{ double i_33 = 0d;
for (; (i_33 < 9d); i_33++) { { _ = J.Set(x_27, N.fillStyle, ref S[1013], ((R_29() < 0.5d) ? "#5fae3c" : "#8fce4a"));
_ = J.M(x_27, N.beginPath, ref S[1014]);
_ = J.MN(x_27, N.ellipse, ref S[1015], J.L((R_29() * 256d), (20d + (R_29() * 88d)), (5d + (R_29() * 10d)), (3d + (R_29() * 6d)), 0d, 0d, 6.3d));
_ = J.M(x_27, N.fill, ref S[1016]);
} } }
}
if (J.Eq(kind_25, (Val)("cinder"))) { _ = J.Set(x_27, N.globalAlpha, ref S[1017], 1d);
_ = J.Set(x_27, N.strokeStyle, ref S[1018], "#ff8a30");
_ = J.Set(x_27, N.shadowColor, ref S[1019], "#ffb040");
_ = J.Set(x_27, N.shadowBlur, ref S[1020], 6d);
_ = J.Set(x_27, N.lineWidth, ref S[1021], 2d);
{ double i_34 = 0d;
for (; (i_34 < 24d); i_34++) { { _ = J.M(x_27, N.beginPath, ref S[1022]);
double px_35 = (R_29() * 256d);
double py_36 = (R_29() * 128d);
_ = J.M(x_27, N.moveTo, ref S[1023], px_35, py_36);
{ double j_37 = 0d;
for (; (j_37 < 5d); j_37++) { { _ = (px_35 += ((R_29() - 0.3d) * 30d));
_ = (py_36 += ((R_29() - 0.5d) * 16d));
_ = J.M(x_27, N.lineTo, ref S[1024], px_35, py_36);
} } }
_ = J.M(x_27, N.stroke, ref S[1025]);
} } }
}
if (J.Eq(kind_25, (Val)("clock"))) { _ = J.Set(x_27, N.globalAlpha, ref S[1026], 0.7d);
_ = J.Set(x_27, N.strokeStyle, ref S[1027], "#e8c070");
_ = J.Set(x_27, N.lineWidth, ref S[1028], 2d);
{ double i_38 = 0d;
for (; (i_38 < 7d); i_38++) { { _ = J.M(x_27, N.beginPath, ref S[1029]);
_ = J.M(x_27, N.arc, ref S[1030], (R_29() * 256d), (R_29() * 128d), (6d + (R_29() * 18d)), 0d, 6.3d);
_ = J.M(x_27, N.stroke, ref S[1031]);
} } }
}
if (J.Eq(kind_25, (Val)("rime"))) { _ = J.Set(x_27, N.globalAlpha, ref S[1032], 0.8d);
_ = J.Set(x_27, N.fillStyle, ref S[1033], "#f4faff");
_ = J.M(x_27, N.fillRect, ref S[1034], 0d, 0d, 256d, 22d);
_ = J.M(x_27, N.fillRect, ref S[1035], 0d, 106d, 256d, 22d);
_ = J.Set(x_27, N.strokeStyle, ref S[1036], "#8fe8c8");
_ = J.Set(x_27, N.globalAlpha, ref S[1037], 0.5d);
_ = J.Set(x_27, N.lineWidth, ref S[1038], 3d);
{ double i_39 = 0d;
for (; (i_39 < 6d); i_39++) { { _ = J.M(x_27, N.beginPath, ref S[1039]);
_ = J.M(x_27, N.moveTo, ref S[1040], 0d, (30d + (i_39 * 12d)));
{ double k_40 = 0d;
for (; (k_40 <= 16d); k_40++) { { _ = J.M(x_27, N.lineTo, ref S[1041], (k_40 * 16d), ((30d + (i_39 * 12d)) + (Lib.Sin((k_40 + i_39)) * 5d)));
} } }
_ = J.M(x_27, N.stroke, ref S[1042]);
} } }
}
if (J.Eq(kind_25, (Val)("dune"))) { _ = J.Set(x_27, N.globalAlpha, ref S[1043], 0.5d);
_ = J.Set(x_27, N.strokeStyle, ref S[1044], "#fff0c8");
_ = J.Set(x_27, N.lineWidth, ref S[1045], 3d);
{ double i_41 = 0d;
for (; (i_41 < 10d); i_41++) { { _ = J.M(x_27, N.beginPath, ref S[1046]);
{ double k_42 = 0d;
for (; (k_42 <= 256d); _ = (k_42 += 8d)) { { _ = J.M(x_27, N.lineTo, ref S[1047], k_42, ((12d + (i_41 * 11d)) + (Lib.Sin(((k_42 * 0.05d) + i_41)) * 4d)));
} } }
_ = J.M(x_27, N.stroke, ref S[1048]);
} } }
}
if (J.Eq(kind_25, (Val)("bloom"))) { _ = J.Set(x_27, N.globalAlpha, ref S[1049], 0.85d);
{ double i_43 = 0d;
for (; (i_43 < 40d); i_43++) { { _ = J.Set(x_27, N.fillStyle, ref S[1050], J.At(J.A("#ff6a9a", "#ffc040", "#2c7a40", "#8ae060"), (i_43 % 4d)));
_ = J.M(x_27, N.beginPath, ref S[1051]);
_ = J.M(x_27, N.arc, ref S[1052], (R_29() * 256d), (R_29() * 128d), (3d + (R_29() * 9d)), 0d, 6.283d);
_ = J.M(x_27, N.fill, ref S[1053]);
} } }
}
if (J.Eq(kind_25, (Val)("tide"))) { _ = J.Set(x_27, N.globalAlpha, ref S[1054], 0.6d);
_ = J.Set(x_27, N.strokeStyle, ref S[1055], "#bfeaff");
_ = J.Set(x_27, N.lineWidth, ref S[1056], 2d);
{ double i_44 = 0d;
for (; (i_44 < 9d); i_44++) { { _ = J.M(x_27, N.beginPath, ref S[1057]);
double y_45 = (10d + (i_44 * 13d));
_ = J.M(x_27, N.moveTo, ref S[1058], 0d, y_45);
{ double k_46 = 0d;
for (; (k_46 <= 32d); k_46++) { { _ = J.M(x_27, N.lineTo, ref S[1059], (k_46 * 8d), (y_45 + (Lib.Sin(((k_46 * 0.9d) + i_44)) * 3d)));
} } }
_ = J.M(x_27, N.stroke, ref S[1060]);
} } }
_ = J.Set(x_27, N.fillStyle, ref S[1061], "#e8d8a8");
_ = J.Set(x_27, N.globalAlpha, ref S[1062], 0.9d);
{ double i_47 = 0d;
for (; (i_47 < 5d); i_47++) { { _ = J.M(x_27, N.beginPath, ref S[1063]);
_ = J.MN(x_27, N.ellipse, ref S[1064], J.L((R_29() * 256d), (20d + (R_29() * 88d)), (3d + (R_29() * 5d)), (2d + (R_29() * 3d)), 0d, 0d, 6.3d));
_ = J.M(x_27, N.fill, ref S[1065]);
} } }
}
Val t_31 = (Val)new Three.CanvasTexture(c_26);
_ = J.Set(t_31, N.colorSpace, ref S[1066], Three.SRGBColorSpace);
return t_31;
}
public static Val buildShip_20() { Val g_48 = default(Val);
g_48 = (Val)new Three.Group();
Val wood_49 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L25, 8016438d, true)));
Val dark_50 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L25, 4862498d, true)));
Val add_51(Val geo_58, Val mat_59, double x_60, double y_61, double z_62) { Val m_63 = (Val)new Three.Mesh(geo_58, mat_59);
_ = J.M(J.Get(m_63, N.position, ref S[1067]), N.set, ref S[1068], x_60, y_61, z_62);
_ = J.Set(m_63, N.castShadow, ref S[1069], true);
_ = J.Set(m_63, N.receiveShadow, ref S[1070], true);
_ = J.M(g_48, N.add, ref S[1071], m_63);
return m_63;
}
Val hull_52 = add_51((Val)new Three.SphereGeometry(1d, 18d, 10d, 0d, (Math.PI * 2d), (Math.PI / 2d), (Math.PI / 2d)), wood_49, 0d, 0d, 0d);
_ = J.M(J.Get(hull_52, N.scale, ref S[1072]), N.set, ref S[1073], 3.2d, 2.2d, 7.4d);
_ = J.M(J.Get(add_51((Val)new Three.CylinderGeometry(1d, 1d, 0.25d, 24d), dark_50, 0d, (-0.05d), 0d), N.scale, ref S[1074]), N.set, ref S[1075], 3.1d, 1d, 7.2d);
Val rim_53 = add_51((Val)new Three.TorusGeometry(1d, 0.06d, 6d, 32d), dark_50, 0d, 0.55d, 0d);
_ = J.Set(J.Get(rim_53, N.rotation, ref S[1077]), N.x, ref S[1078], (Math.PI / 2d));
_ = J.M(J.Get(rim_53, N.scale, ref S[1079]), N.set, ref S[1080], 3.15d, 7.25d, 1d);
{ double k_64 = 0d;
for (; (k_64 < 10d); k_64++) { { double a_65 = (((k_64 / 10d) * Math.PI) * 2d);
_ = add_51((Val)new Three.CylinderGeometry(0.06d, 0.06d, 0.6d, 5d), dark_50, (Lib.Cos(a_65) * 3.05d), 0.28d, (Lib.Sin(a_65) * 7.1d));
} } }
_ = add_51((Val)new Three.CylinderGeometry(0.16d, 0.2d, 7.5d, 7d), dark_50, 0d, 3.7d, 1.5d);
{ Val sg_66 = (Val)new Three.PlaneGeometry(4.4d, 4d, 8d, 6d);
Val pa_67 = J.Get(J.Get(sg_66, N.attributes, ref S[1081]), N.position, ref S[1082]);
{ double i_69 = 0d;
for (; (i_69 < J.N(J.Get(pa_67, N.count, ref S[1084]))); i_69++) { { _ = J.M(pa_67, N.setZ, ref S[1085], i_69, (Lib.Cos(((J.N(J.M(pa_67, N.getX, ref S[1086], i_69)) / 2.2d) * 1.4d)) * 0.7d));
} } }
_ = J.M(sg_66, N.computeVertexNormals, ref S[1087]);
Val sail_68 = add_51(sg_66, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L26, 15786692d, Three.DoubleSide))), 0d, 4.4d, 1.9d);
_ = J.Set(J.Get(sail_68, N.rotation, ref S[1089]), N.y, ref S[1090], (Math.PI / 2d));
_ = J.Set(sail_68, N.castShadow, ref S[1091], false);
}
{ Val c_70 = J.M(Lib.g_document, N.createElement, ref S[1092], "canvas");
_ = J.Set(c_70, N.width, ref S[1093], 256d);
_ = J.Set(c_70, N.height, ref S[1094], 64d);
Val x_71 = J.M(c_70, N.getContext, ref S[1095], "2d");
{ double i_74 = 0d;
for (; (i_74 < 8d); i_74++) { { _ = J.Set(x_71, N.fillStyle, ref S[1096], (J.T((i_74 % 2d)) ? "#f2e0b8" : "#d8643a"));
_ = J.M(x_71, N.fillRect, ref S[1097], (i_74 * 32d), 0d, 32d, 64d);
} } }
Val t_72 = (Val)new Three.CanvasTexture(c_70);
_ = J.Set(t_72, N.colorSpace, ref S[1098], Three.SRGBColorSpace);
Val bal_73 = add_51((Val)new Three.SphereGeometry(1d, 24d, 14d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L13, t_72))), 0d, 10.6d, 0d);
_ = J.M(J.Get(bal_73, N.scale, ref S[1099]), N.set, ref S[1100], 3.8d, 3d, 7.6d);
}
{ Arr t75 = (kept278 ??= J.It(J.A(J.A(2.2d, 4.5d), J.A((-2.2d), 4.5d), J.A(2.2d, (-4.5d)), J.A((-2.2d), (-4.5d))))); for (int it75 = 0; it75 < t75.n; it75++) { Val x_75 = J.At(t75.a[it75], 0d);
Val z_76 = J.At(t75.a[it75], 1d);
{ Val r_77 = add_51((Val)new Three.CylinderGeometry(0.035d, 0.035d, 8.4d, 4d), dark_50, (J.N(x_75) * 0.75d), 4.6d, (J.N(z_76) * 0.8d));
_ = J.M(J.Get(r_77, N.rotation, ref S[1101]), N.set, ref S[1102], ((-J.N(z_76)) * 0.03d), 0d, (J.N(x_75) * 0.05d));
} } }
Val helm_54 = (Val)new Three.Group();
_ = J.M(J.Get(helm_54, N.position, ref S[1103]), N.set, ref S[1104], 0d, 0.2d, (-5d));
_ = J.M(g_48, N.add, ref S[1105], helm_54);
{ Val post_78 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.12d, 0.15d, 1.3d, 6d), dark_50);
_ = J.Set(J.Get(post_78, N.position, ref S[1107]), N.y, ref S[1108], 0.65d);
_ = J.M(helm_54, N.add, ref S[1109], post_78);
Val wheel_79 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.55d, 0.06d, 6d, 14d), wood_49);
_ = J.M(J.Get(wheel_79, N.position, ref S[1110]), N.set, ref S[1111], 0d, 1.35d, 0.1d);
_ = J.M(helm_54, N.add, ref S[1112], wheel_79);
{ double k_80 = 0d;
for (; (k_80 < 4d); k_80++) { { Val s_81 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.03d, 0.03d, 1.3d, 4d), dark_50);
_ = J.M(J.Get(s_81, N.position, ref S[1113]), N.copy, ref S[1114], J.Get(wheel_79, N.position, ref S[1115]));
_ = J.M(J.Get(s_81, N.rotation, ref S[1116]), N.set, ref S[1117], 0d, 0d, ((k_80 * Math.PI) / 4d));
_ = J.M(helm_54, N.add, ref S[1118], s_81);
} } }
_ = J.Set(J.Get(helm_54, N.userData, ref S[1120]), N.wheel, ref S[1121], wheel_79);
}
Val lamp_55 = M_fx.glowSprite_24((Val)(16763008d), 3d, 0.9d);
_ = J.M(J.Get(lamp_55, N.position, ref S[1122]), N.set, ref S[1123], 0d, 1.2d, 6.6d);
_ = J.M(g_48, N.add, ref S[1124], lamp_55);
Val beacon_56 = M_fx.glowSprite_24((Val)(10481663d), 2.2d, 0.8d);
_ = J.M(J.Get(beacon_56, N.position, ref S[1125]), N.set, ref S[1126], 0d, 2.2d, (-5d));
_ = J.M(g_48, N.add, ref S[1127], beacon_56);
Val prop_57 = (Val)new Three.Group();
_ = J.M(J.Get(prop_57, N.position, ref S[1128]), N.set, ref S[1129], 0d, 0.6d, (-7.6d));
_ = J.M(g_48, N.add, ref S[1130], prop_57);
{ double k_82 = 0d;
for (; (k_82 < 3d); k_82++) { { Val b_83 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.2d, 1.8d, 0.08d), wood_49);
_ = J.Set(J.Get(b_83, N.rotation, ref S[1132]), N.z, ref S[1133], (k_82 * 2.09d));
_ = J.M(prop_57, N.add, ref S[1134], b_83);
} } }
_ = J.Set(g_48, N.userData, ref S[1135], J.O(L27, helm_54, prop_57, beacon_56));
return g_48;
}
}
}
