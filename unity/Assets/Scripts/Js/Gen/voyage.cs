// Written by unity/tools/translate from src/voyage.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_voyage {
static readonly Site[] S = new Site[1195];
static readonly Lit L0 = new Lit(N.id, N.name, N.sub, N.r, N.a, N.size, N.col, N.home);
static readonly Lit L1 = new Lit(N.id, N.name, N.sub, N.r, N.a, N.size, N.col, N.home, N.ring);
static readonly Lit L2 = new Lit(N.id, N.name, N.home);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.mesh);
static readonly Lit L4 = new Lit(N.home, N.cinder, N.cstreet, N.rime, N.clock, N.tide, N.sun, N.bloom, N.moon, N.dune, N.storm, N.prism, N.echo, N.cap, N.bub, N.tee, N.roll, N.ring, N.year, N.tind, N.weir, N.wool, N.trun, N.lode, N.slip, N.sway, N.span, N.mum, N.gliss);
static readonly Lit L5 = new Lit(N.id, N.shore, N.c, N.yaw, N.dir);
static readonly Lit L6 = new Lit(N.color);
static readonly Lit L7 = new Lit(N.cstreet, N.cbow, N.cnight, N.cgulf, N.cwreck);
static readonly Lit L8 = new Lit(N.x, N.z, N.top, N.bottom);
static readonly Lit L9 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L10 = new Lit(N.html, N.act);
static readonly Lit L11 = new Lit(N.size, N.sizeAttenuation, N.vertexColors);
static readonly Lit L12 = new Lit(N.length);
static readonly Lit L13 = new Lit(N.color, N.transparent, N.opacity);
static readonly Lit L14 = new Lit(N.map);
static readonly Lit L15 = new Lit(N.transparent, N.depthWrite, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L16 = new Lit(N.color, N.transparent, N.opacity, N.side, N.depthWrite);
static readonly Lit L17 = new Lit(N.w, N.g, N.ball, N.halo, N.ring);
static readonly Lit L18 = new Lit(N.sc, N.cam, N.planets, N.sel, N.shipMark, N.panel, N.top, N.look, N.camPos);
static readonly Lit L19 = new Lit(N.sel, N.lastX, N.t);
static readonly Lit L20 = new Lit(N.scene, N.camera);
static readonly Lit L21 = new Lit(N.g, N.w);
static readonly Lit L22 = new Lit(N.position);
static readonly Lit L23 = new Lit(N.size, N.id);
static readonly Lit L24 = new Lit(N.size);
static readonly Lit L25 = new Lit(N.t, N.w, N.moved);
static readonly Lit L26 = new Lit(N.color, N.flatShading);
static readonly Lit L27 = new Lit(N.color, N.side);
static readonly Lit L28 = new Lit(N.helm, N.prop, N.beacon);
public static Val v3_15;
public static double SUN_GATE_16;
public static Val WORLDS_17;
public static Val SUN_W_18;
public static readonly Cls Voyage_22 = new Cls("Voyage");
static Arr kept294;
static Arr kept295;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_15 = default(Val); SUN_GATE_16 = default(double); WORLDS_17 = default(Val); SUN_W_18 = default(Val); }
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
v3_15 = (Val)new Three.Vector3();
SUN_GATE_16 = 14d;
WORLDS_17 = J.A(J.O(L0, "clock", "Clockroot", "Where the old machines still turn", 20d, 4.6d, 2.1d, 10133594d, "clock"), J.O(L0, "wisp", "Wispwild", "Floating isles of grass and light. Home.", 34d, 0.9d, 3.2d, 7320831d, "home"), J.O(L1, "cinder", "Cinderglass", "Black glass over a sea of fire", 50d, 3.4d, 3.6d, 16742960d, "cinder", true), J.O(L0, "tide", "Tidewell", "The sea that breathes", 66d, 5.6d, 3d, 3836632d, "tide"), J.O(L0, "rime", "Rimehollow", "Snow and silence under the aurora", 82d, 2d, 2.6d, 13166847d, "rime"), J.O(L0, "bloom", "Bloomreach", "The world that grows", 96d, 1.1d, 2.8d, 5951584d, "bloom"), J.O(L0, "moon", "Hollowmoon", "Where light holds you up", 108d, 3.9d, 1.8d, 13160680d, "moon"), J.O(L0, "dune", "Dunereach", "Where the sand moves", 120d, 0.2d, 3d, 14725232d, "dune"), J.O(L1, "storm", "Stormcrest", "Where the clouds carry you", 132d, 2.7d, 2.9d, 9083592d, "storm", true), J.O(L0, "prism", "Prismhold", "Where the crystals remember", 144d, 5d, 2.5d, 12098280d, "prism"), J.O(L0, "echo", "Echovale", "Where every spell is cast twice", 156d, 0.9d, 2.6d, 10154200d, "echo"), J.O(L0, "cap", "Capwood", "Where the mushrooms throw you", 168d, 3.6d, 2.7d, 12614360d, "cap"), J.O(L0, "bub", "Bubblemere", "Where bubbles carry you", 180d, 5.6d, 2.6d, 10152191d, "bub"), J.O(L0, "tee", "Teeterfall", "Where the heavier pan sinks", 192d, 2.2d, 2.8d, 15253600d, "tee"), J.O(L0, "roll", "Tumbledown", "Where the boulders roll", 204d, 4.4d, 2.9d, 14196848d, "roll"), J.O(L0, "ring", "Ringwold", "Where every ring has a twin", 216d, 0.5d, 2.6d, 12101887d, "ring"), J.O(L0, "year", "Yearwood", "Where every spell is a season", 228d, 2.9d, 2.8d, 14721088d, "year"), J.O(L0, "tind", "Tinderfell", "Where fire runs through the grass", 240d, 1.6d, 2.7d, 16742960d, "tind"), J.O(L0, "weir", "Weirholm", "Where the water finds its way down", 252d, 4.1d, 2.6d, 5943528d, "weir"), J.O(L0, "wool", "Woolbright", "Where the flock follows the light", 264d, 5.9d, 2.5d, 15785120d, "wool"), J.O(L0, "trun", "Trundlewick", "Where the old lines still run", 276d, 2.6d, 2.4d, 13666896d, "trun"), J.O(L0, "lode", "Lodemoor", "Where the stones pull iron", 288d, 0.9d, 2.5d, 8035032d, "lode"), J.O(L0, "slip", "Slipdale", "Where the wind bends the clay", 300d, 3.8d, 2.5d, 13662282d, "slip"), J.O(L0, "sway", "Swaybough", "Where the great trees let down their vines", 312d, 5.3d, 2.6d, 8046698d, "sway"), J.O(L0, "span", "Spanfell", "Where the old ropeways still run between the crags", 324d, 1.4d, 2.5d, 14205066d, "span"), J.O(L0, "mum", "Mummerfold", "Where the bronze players copy your every step", 336d, 3.3d, 2.5d, 15253600d, "mum"), J.O(L0, "gliss", "Glissmere", "Where ice blocks slide until something stops them", 348d, 5d, 2.5d, 12575990d, "gliss"));
SUN_W_18 = J.O(L2, "sun", "The Sun", "sun");
Voyage_22.Setup(default(Val));
Voyage_22.ctor = (Fn)J.F1(Voyage_22_ctor).o;
Voyage_22.Method(N.mooring, J.F3(Voyage_22_mooring));
Voyage_22.Method(N.moorAt, J.F1(Voyage_22_moorAt));
Voyage_22.Method(N.reveal, J.F1(Voyage_22_reveal));
Voyage_22.Method(N.restore, J.F0(Voyage_22_restore));
Voyage_22.Method(N.deckAt, J.F2(Voyage_22_deckAt));
Voyage_22.Method(N.helmPos, J.F0(Voyage_22_helmPos));
Voyage_22.Method(N.interact, J.F1(Voyage_22_interact));
Voyage_22.Method(N.buildMap, J.F0(Voyage_22_buildMap));
Voyage_22.Method(N.known, J.F1(Voyage_22_known));
Voyage_22.Method(N.openMap, J.F0(Voyage_22_openMap));
Voyage_22.Method(N.closeMap, J.F0(Voyage_22_closeMap));
Voyage_22.Method(N.drawPanel, J.F0(Voyage_22_drawPanel));
Voyage_22.Method(N.updateMap, J.F1(Voyage_22_updateMap));
Voyage_22.Method(N.sail, J.F1(Voyage_22_sail));
Voyage_22.Method(N.update, J.F1(Voyage_22_update));
return default(Val);
}
public static Val Voyage_22_ctor(Val self, Val G_85) { _ = J.Set(self, N.G, ref S[0], G_85);
_ = J.Set(self, N.ship, ref S[1], buildShip_21());
_ = J.Set(J.Get(self, N.ship, ref S[3]), N.visible, ref S[4], false);
_ = J.M(J.Get(G_85, N.scene, ref S[5]), N.add, ref S[6], J.Get(self, N.ship, ref S[7]));
_ = J.Set(self, N.deck, ref S[10], J.M(J.A((-4.5d), (-1.5d), 1.5d, 4.5d), N.map, ref S[8], J.F0((_2) => J.O(L3, 0d, 0d, 2.9d, 0d, (-1d), true, J.Get(self, N.ship, ref S[9])))));
_ = J.MN(J.Get(G_85, N.platforms, ref S[12]), N.push, ref S[13], J.A0().AddAll(J.Get(self, N.deck, ref S[11])));
_ = J.Set(self, N.plank, ref S[14], J.A());
_ = J.Set(self, N.moors, ref S[47], J.O(L4, J.M(self, N.mooring, ref S[15], "home", (-0.954d), (-0.3d)), J.M(self, N.mooring, ref S[16], "cinder", 0d, 1d), J.O(L5, "cstreet", (Val)new Three.Vector3(J.X(M_world.CINDER_30, ref S[17]), 3.02d, (J.Zn(M_world.CINDER_30, ref S[18]) + 323.6d)), (Val)new Three.Vector3(J.X(M_world.CINDER_30, ref S[19]), 3.35d, (J.Zn(M_world.CINDER_30, ref S[20]) + 329.4d)), (Math.PI / 2d), (Val)new Three.Vector3(0d, 0d, 1d)), J.M(self, N.mooring, ref S[21], "rime", (-0.5d), 0.866d), J.M(self, N.mooring, ref S[22], "clock", 0.5d, 0.866d), J.M(self, N.mooring, ref S[23], "tide", 0d, 1d), J.M(self, N.mooring, ref S[24], "sun", 0d, 1d), J.M(self, N.mooring, ref S[25], "bloom", 0d, 1d), J.M(self, N.mooring, ref S[26], "moon", 0d, 1d), J.M(self, N.mooring, ref S[27], "dune", 0d, 1d), J.M(self, N.mooring, ref S[28], "storm", 0d, 1d), J.M(self, N.mooring, ref S[29], "prism", 0d, 1d), J.M(self, N.mooring, ref S[30], "echo", 0d, 1d), J.M(self, N.mooring, ref S[31], "cap", 0d, 1d), J.M(self, N.mooring, ref S[32], "bub", 0d, 1d), J.M(self, N.mooring, ref S[33], "tee", 0d, 1d), J.M(self, N.mooring, ref S[34], "roll", 0d, 1d), J.M(self, N.mooring, ref S[35], "ring", 0d, 1d), J.M(self, N.mooring, ref S[36], "year", 0d, 1d), J.M(self, N.mooring, ref S[37], "tind", 0d, 1d), J.M(self, N.mooring, ref S[38], "weir", 0d, 1d), J.M(self, N.mooring, ref S[39], "wool", 0d, 1d), J.M(self, N.mooring, ref S[40], "trun", 0d, 1d), J.M(self, N.mooring, ref S[41], "lode", 0d, 1d), J.M(self, N.mooring, ref S[42], "slip", 0d, 1d), J.M(self, N.mooring, ref S[43], "sway", 0d, 1d), J.M(self, N.mooring, ref S[44], "span", 0d, 1d), J.M(self, N.mooring, ref S[45], "mum", 0d, 1d), J.M(self, N.mooring, ref S[46], "gliss", 0d, 1d)));
Val pm_86 = (Val)new Three.MeshLambertMaterial(J.O(L6, 9069636d));
_ = J.Set(self, N.planks, ref S[48], (Val)new Three.Group());
_ = J.M(J.Get(G_85, N.scene, ref S[49]), N.add, ref S[50], J.Get(self, N.planks, ref S[51]));
_ = J.Set(self, N.plankMat, ref S[52], M_shaders.patchLit_16(pm_86));
_ = J.Set(self, N.map, ref S[53], Val.Null);
_ = J.Set(self, N.t, ref S[54], 0d);
_ = J.Set(self, N.travel, ref S[55], Val.Null);
return default(Val);
}
public static Val Voyage_22_mooring(Val self, Val id_87, Val dx_88, Val dz_89) { Val isl_90 = J.M(M_world.ISLANDS_128, N.find, ref S[56], J.F1((_4, i_96) => (Val)(J.Eq(J.Get(i_96, N.id, ref S[57]), id_87))));
Val S_91 = (J.T(out Val t2, J.Get(isl_90, N.S, ref S[58])) ? t2 : (Val)(1d));
double r_92 = 0d;
Val last_93 = Val.Null;
{ for (; (r_92 < ((J.N(J.Get(isl_90, N.R, ref S[60])) * J.N(S_91)) * 1.3d)); _ = (r_92 += 0.5d)) { { double x_97 = (J.Gn(isl_90, N.cx, ref S[61]) + (J.N(dx_88) * r_92));
Val z_98 = J.Add(J.Get(isl_90, N.cz, ref S[62]), (Val)((J.N(dz_89) * r_92)));
double y_99 = M_world.groundAt_144(x_97, J.N(z_98), (J.Gn(isl_90, N.cy, ref S[63]) + 30d));
if ((y_99 == (-double.PositiveInfinity))) { break;
}
_ = (last_93 = (Val)new Three.Vector3(x_97, y_99, z_98));
} } }
Val shore_94 = J.M(J.M(last_93, N.clone, ref S[64]), N.addScaledVector, ref S[65], (Val)new Three.Vector3(dx_88, 0d, dz_89), (-1.5d));
_ = J.Set(shore_94, N.y, ref S[69], M_world.groundAt_144(J.Xn(shore_94, ref S[66]), J.Zn(shore_94, ref S[67]), (J.Yn(shore_94, ref S[68]) + 3d)));
Val c_95 = J.M(J.M(last_93, N.clone, ref S[70]), N.addScaledVector, ref S[71], (Val)new Three.Vector3(dx_88, 0d, dz_89), 4.6d);
_ = J.Set(c_95, N.y, ref S[73], (J.Yn(shore_94, ref S[72]) + 0.35d));
return J.O(L5, id_87, shore_94, c_95, (Lib.Atan2(J.N(dx_88), J.N(dz_89)) + (Math.PI / 2d)), (Val)new Three.Vector3(dx_88, 0d, dz_89));
}
public static Val Voyage_22_moorAt(Val self, Val id_100) { Val m_101 = default(Val);
Val s_102 = default(Val);
m_101 = J.GetK(J.Get(self, N.moors, ref S[74]), id_100);
s_102 = J.Get(self, N.ship, ref S[75]);
_ = J.M(J.Get(s_102, N.position, ref S[76]), N.copy, ref S[77], J.Get(m_101, N.c, ref S[78]));
_ = J.Set(J.Get(s_102, N.rotation, ref S[81]), N.y, ref S[82], J.Get(m_101, N.yaw, ref S[80]));
_ = J.Set(J.Get(s_102, N.userData, ref S[84]), N.level, ref S[85], M_levels.levelFor_14((J.T(out Val t5, J.GetK(J.O(L7, "cinder", "tide", "home", "shell", "shell"), id_100)) ? t5 : id_100)));
_ = J.M(s_102, N.updateMatrixWorld, ref S[86], true);
_ = J.M(J.Get(self, N.deck, ref S[87]), N.forEach, ref S[88], J.F2((_6, d_107, k_108) => { _ = J.M(J.M(J.M(v3_15, N.set, ref S[89], 0d, 0d, J.GetK(J.A((-4.5d), (-1.5d), 1.5d, 4.5d), k_108)), N.applyQuaternion, ref S[90], J.Get(s_102, N.quaternion, ref S[91])), N.add, ref S[92], J.Get(s_102, N.position, ref S[93]));
_ = Lib.Object_assign(d_107, J.O(L8, J.X(v3_15, ref S[94]), J.Z(v3_15, ref S[95]), J.Y(J.Get(m_101, N.c, ref S[96]), ref S[97]), (J.Yn(J.Get(m_101, N.c, ref S[98]), ref S[99]) - 1d)));
return default(Val);
}));
{ Arr t6 = J.It(J.Get(self, N.plank, ref S[100])); for (int it6 = 0; it6 < t6.n; it6++) { Val p_109 = t6.a[it6];
{ double i_110 = J.N(J.M(J.Get(J.Get(self, N.G, ref S[101]), N.platforms, ref S[102]), N.indexOf, ref S[103], p_109));
if ((i_110 >= 0d)) { _ = J.M(J.Get(J.Get(self, N.G, ref S[104]), N.platforms, ref S[105]), N.splice, ref S[106], i_110, 1d);
}
} } }
_ = J.Set(self, N.plank, ref S[107], J.A());
_ = J.M(J.Get(self, N.planks, ref S[108]), N.clear, ref S[109]);
Val a_103 = J.Get(m_101, N.shore, ref S[110]);
Val b_104 = J.M(J.M(J.Get(m_101, N.c, ref S[111]), N.clone, ref S[112]), N.addScaledVector, ref S[113], J.Get(m_101, N.dir, ref S[114]), (-2.2d));
double len_105 = Lib.Hypot((J.Xn(b_104, ref S[115]) - J.Xn(a_103, ref S[116])), (J.Zn(b_104, ref S[117]) - J.Zn(a_103, ref S[118])));
double n_106 = Math.Ceiling((len_105 / 0.9d));
{ double k_111 = 0d;
for (; (k_111 <= n_106); k_111++) { { double t_112 = (k_111 / n_106);
Val p_113 = J.O(L9, (J.Xn(a_103, ref S[119]) + ((J.Xn(b_104, ref S[120]) - J.Xn(a_103, ref S[121])) * t_112)), (J.Zn(a_103, ref S[122]) + ((J.Zn(b_104, ref S[123]) - J.Zn(a_103, ref S[124])) * t_112)), 1d, ((J.Yn(a_103, ref S[125]) + ((J.Yn(J.Get(m_101, N.c, ref S[126]), ref S[127]) - J.Yn(a_103, ref S[128])) * t_112)) + 0.05d), 0d, true);
_ = J.Set(p_113, N.bottom, ref S[130], (J.N(J.Get(p_113, N.top, ref S[129])) - 0.6d));
_ = J.M(J.Get(self, N.plank, ref S[131]), N.push, ref S[132], p_113);
_ = J.M(J.Get(J.Get(self, N.G, ref S[133]), N.platforms, ref S[134]), N.push, ref S[135], p_113);
Val box_114 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.5d, 0.12d, 0.8d), J.Get(self, N.plankMat, ref S[136]));
_ = J.M(J.Get(box_114, N.position, ref S[137]), N.set, ref S[138], J.X(p_113, ref S[139]), (J.N(J.Get(p_113, N.top, ref S[140])) - 0.06d), J.Z(p_113, ref S[141]));
_ = J.Set(J.Get(box_114, N.rotation, ref S[147]), N.y, ref S[148], Lib.Atan2(J.Xn(J.Get(m_101, N.dir, ref S[143]), ref S[144]), J.Zn(J.Get(m_101, N.dir, ref S[145]), ref S[146])));
_ = J.Set(box_114, N.receiveShadow, ref S[149], true);
_ = J.M(J.Get(self, N.planks, ref S[150]), N.add, ref S[151], box_114);
} } }
_ = J.Set(J.Get(J.Get(self, N.planks, ref S[157]), N.userData, ref S[158]), N.level, ref S[159], J.Get(J.Get(J.Get(self, N.ship, ref S[154]), N.userData, ref S[155]), N.level, ref S[156]));
_ = J.Set(self, N.at, ref S[160], id_100);
_ = J.Set(J.Get(J.Get(self, N.G, ref S[163]), N.state, ref S[164]), N.shipAt, ref S[165], id_100);
return default(Val);
}
public static Val Voyage_22_reveal(Val self, Val quiet_115) { _ = J.Set(J.Get(self, N.ship, ref S[167]), N.visible, ref S[168], true);
_ = J.Set(J.Get(self, N.planks, ref S[170]), N.visible, ref S[171], true);
_ = J.M(self, N.moorAt, ref S[172], (J.T(out Val t12, J.Get(J.Get(J.Get(self, N.G, ref S[173]), N.state, ref S[174]), N.shipAt, ref S[175])) ? t12 : (Val)("home")));
_ = M_levels.showLevel_12(J.Get(self, N.G, ref S[176]), J.Get(J.Get(self, N.G, ref S[177]), N.level, ref S[178]));
if (!J.T(quiet_115)) { _ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = J.M(J.Get(J.Get(self, N.G, ref S[179]), N.ui, ref S[180]), N.objective, ref S[181], "Orrin's ship is waiting for you, off the west cliff of Lantern Rest", 14d);
}
return default(Val);
}
public static Val Voyage_22_restore(Val self) { Val s_116 = J.Get(J.Get(self, N.G, ref S[182]), N.state, ref S[183]);
if (J.T(J.Get(s_116, N.ship, ref S[184]))) { _ = J.M(self, N.reveal, ref S[185], true);
} else { _ = J.Set(J.Get(self, N.planks, ref S[187]), N.visible, ref S[188], false);
_ = J.M(J.Get(self, N.deck, ref S[189]), N.forEach, ref S[190], J.F1((_9, d_117) => { _ = J.Set(d_117, N.top, ref S[191], (-10000d));
_ = J.Set(d_117, N.bottom, ref S[192], ((-10000d) - 1d));
return default(Val);
}));
}
return default(Val);
}
public static Val Voyage_22_deckAt(Val self, Val x_118, Val z_119) { return J.M(J.M((Val)new Three.Vector3(x_118, 0.02d, z_119), N.applyQuaternion, ref S[193], J.Get(J.Get(self, N.ship, ref S[194]), N.quaternion, ref S[195])), N.add, ref S[196], J.Get(J.Get(self, N.ship, ref S[197]), N.position, ref S[198]));
}
public static Val Voyage_22_helmPos(Val self) { return J.M(J.M(J.Get(J.Get(J.Get(self, N.ship, ref S[199]), N.userData, ref S[200]), N.helm, ref S[201]), N.getWorldPosition, ref S[202], v3_15), N.clone, ref S[203]);
}
public static Val Voyage_22_interact(Val self, Val pl_120) { if (((!J.T(J.Get(J.Get(self, N.ship, ref S[204]), N.visible, ref S[205])) || J.T(J.Get(self, N.travel, ref S[206]))) || J.T(J.Get(self, N.map, ref S[207])))) { return Val.Null;
}
if ((J.N(J.M(J.M(self, N.helmPos, ref S[210]), N.distanceTo, ref S[211], pl_120)) < 2.6d)) { return J.O(L10, "<span class=\"btn x\">X</span> Take the helm", J.F0((_13) => { if (!J.T((J.NN(out Val t14, Lib.G_deep_v) ? J.M(t14, N.wheel, ref S[212]) : default(Val)))) { _ = J.M(self, N.openMap, ref S[213]);
}
return default(Val);
}));
}
return Val.Null;
}
public static Val Voyage_22_buildMap(Val self) { Val sc_121 = default(Val);
sc_121 = (Val)new Three.Scene();
Val cam_122 = (Val)new Three.PerspectiveCamera(50d, (J.N(Lib.g_innerWidth) / J.N(Lib.g_innerHeight)), 0.5d, 3000d);
_ = J.Set(sc_121, N.background, ref S[214], (Val)new Three.Color(329230d));
{ double n_129 = 1800d;
Val pos_130 = Lib.New_Float32Array((n_129 * 3d));
Val col_131 = Lib.New_Float32Array((n_129 * 3d));
{ double i_133 = 0d;
for (; (i_133 < n_129); i_133++) { { double u_134 = ((Lib.Random() * 2d) - 1d);
double a_135 = (Lib.Random() * 6.283d);
double r_136 = (600d + (Lib.Random() * 300d));
double s_137 = Math.Sqrt((1d - (u_134 * u_134)));
_ = J.M(pos_130, N.set, ref S[215], J.A(((Lib.Cos(a_135) * s_137) * r_136), (u_134 * r_136), ((Lib.Sin(a_135) * s_137) * r_136)), (i_133 * 3d));
Val c_138 = J.M((Val)new Three.Color(), N.setHSL, ref S[216], (0.55d + (Lib.Random() * 0.15d)), 0.5d, (0.6d + (Lib.Random() * 0.4d)));
_ = J.M(col_131, N.set, ref S[217], J.A(J.Get(c_138, N.r, ref S[218]), J.Get(c_138, N.g, ref S[219]), J.Get(c_138, N.b, ref S[220])), (i_133 * 3d));
} } }
Val geo_132 = (Val)new Three.BufferGeometry();
_ = J.M(geo_132, N.setAttribute, ref S[221], "position", (Val)new Three.BufferAttribute(pos_130, 3d));
_ = J.M(geo_132, N.setAttribute, ref S[222], "color", (Val)new Three.BufferAttribute(col_131, 3d));
_ = J.M(sc_121, N.add, ref S[223], (Val)new Three.Points(geo_132, (Val)new Three.PointsMaterial(J.O(L11, 2d, false, true))));
}
{ Arr t15 = (kept294 ??= J.It(J.A(J.A((-300d), 80d, (-400d), 6961880d, 500d), J.A(350d, (-60d), (-300d), 2779864d, 420d), J.A(0d, 200d, 300d, 14174858d, 380d)))); for (int it15 = 0; it15 < t15.n; it15++) { Val x_139 = J.At(t15.a[it15], 0d);
Val y_140 = J.At(t15.a[it15], 1d);
Val z_141 = J.At(t15.a[it15], 2d);
Val c_142 = J.At(t15.a[it15], 3d);
Val s_143 = J.At(t15.a[it15], 4d);
{ Val n_144 = M_fx.glowSprite_24(c_142, J.N(s_143), 0.16d);
_ = J.M(J.Get(n_144, N.position, ref S[224]), N.set, ref S[225], x_139, y_140, z_141);
_ = J.M(sc_121, N.add, ref S[226], n_144);
} } }
Val sun_123 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(5d, 24d, 16d), (Val)new Three.MeshBasicMaterial(J.O(L6, (Val)new Three.Color(1.6d, 1.4d, 1d))));
_ = J.M(sc_121, N.add, ref S[227], sun_123);
_ = J.M(sc_121, N.add, ref S[228], M_fx.glowSprite_24((Val)(16756816d), 46d, 0.9d));
_ = J.M(sc_121, N.add, ref S[229], M_fx.glowSprite_24((Val)(16773328d), 16d, 1d));
Val planets_124 = J.M(WORLDS_17, N.map, ref S[230], J.F2((_15, w_145, i_146) => { Val ring_147 = (Val)new Three.LineLoop(J.M((Val)new Three.BufferGeometry(), N.setFromPoints, ref S[231], Lib.Array_from(J.O(L12, 128d), J.F2((_16, __152, k_153) => (Val)new Three.Vector3((Lib.Cos(((J.N(k_153) / 128d) * 6.283d)) * J.Gn(w_145, N.r, ref S[232])), 0d, (Lib.Sin(((J.N(k_153) / 128d) * 6.283d)) * J.Gn(w_145, N.r, ref S[233])))))), (Val)new Three.LineBasicMaterial(J.O(L13, 9412816d, true, 0.22d)));
_ = J.M(sc_121, N.add, ref S[234], ring_147);
Val g_148 = (Val)new Three.Group();
_ = J.M(sc_121, N.add, ref S[235], g_148);
Val ball_149 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(J.Get(w_145, N.size, ref S[236]), 32d, 20d), (Val)new Three.MeshBasicMaterial(J.O(L14, planetTexture_20(J.Get(w_145, N.col, ref S[237]), (7d + (J.N(i_146) * 13d)), J.Get(w_145, N.id, ref S[238])))));
_ = J.M(g_148, N.add, ref S[239], ball_149);
Val shade_150 = (Val)new Three.Mesh((Val)new Three.SphereGeometry((J.N(J.Get(w_145, N.size, ref S[240])) * 1.01d), 32d, 20d), (Val)new Three.ShaderMaterial(J.O(L15, true, false, (Val)J.O0(), "varying vec3 vN; varying vec3 vW; void main(){ vN = normalize(mat3(modelMatrix) * normal); vec4 w = modelMatrix * vec4(position,1.0); vW = w.xyz; gl_Position = projectionMatrix * viewMatrix * w; }", "varying vec3 vN; varying vec3 vW; void main(){ float l = dot(vN, normalize(-vW)); gl_FragColor = vec4(0.0, 0.0, 0.02, 0.85 * smoothstep(0.25, -0.35, l)); }")));
_ = J.M(g_148, N.add, ref S[241], shade_150);
Val halo_151 = M_fx.glowSprite_24(J.Get(w_145, N.col, ref S[242]), (J.N(J.Get(w_145, N.size, ref S[243])) * 5d), 0.35d);
_ = J.M(g_148, N.add, ref S[244], halo_151);
if (J.T(J.Get(w_145, N.ring, ref S[245]))) { Val rg_154 = (Val)new Three.Mesh((Val)new Three.RingGeometry((J.N(J.Get(w_145, N.size, ref S[246])) * 1.4d), (J.N(J.Get(w_145, N.size, ref S[247])) * 2.1d), 48d), (Val)new Three.MeshBasicMaterial(J.O(L16, 16754784d, true, 0.4d, Three.DoubleSide, false)));
_ = J.Set(J.Get(rg_154, N.rotation, ref S[249]), N.x, ref S[250], 1.2d);
_ = J.M(g_148, N.add, ref S[251], rg_154);
}
return J.O(L17, w_145, g_148, ball_149, halo_151, ring_147);
}));
Val sel_125 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1d, 0.09d, 6d, 48d), (Val)new Three.MeshBasicMaterial(J.O(L6, (Val)new Three.Color(1.4d, 2d, 2.2d))));
_ = J.Set(J.Get(sel_125, N.rotation, ref S[253]), N.x, ref S[254], (Math.PI / 2d));
_ = J.M(sc_121, N.add, ref S[255], sel_125);
Val shipMark_126 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.5d, 1.4d, 4d), (Val)new Three.MeshBasicMaterial(J.O(L6, (Val)new Three.Color(1.4d, 1.2d, 0.8d))));
_ = J.Set(J.Get(shipMark_126, N.rotation, ref S[257]), N.x, ref S[258], (Math.PI / 2d));
_ = J.M(sc_121, N.add, ref S[259], shipMark_126);
_ = J.M(shipMark_126, N.add, ref S[260], M_fx.glowSprite_24((Val)(16767120d), 3d, 0.8d));
Val panel_127 = J.M(Lib.g_document, N.createElement, ref S[261], "div");
_ = J.Set(J.Get(panel_127, N.style, ref S[263]), N.cssText, ref S[264], "position:fixed;left:50%;bottom:7vh;transform:translateX(-50%);text-align:center;color:#eef2ff;text-shadow:0 .2vh .8vh #000;pointer-events:none;font-family:Marcellus,Georgia,serif;display:none;z-index:30;min-width:60vw");
_ = J.M(J.Get(Lib.g_document, N.body, ref S[265]), N.appendChild, ref S[266], panel_127);
Val top_128 = J.M(Lib.g_document, N.createElement, ref S[267], "div");
_ = J.Set(J.Get(top_128, N.style, ref S[269]), N.cssText, ref S[270], "position:fixed;left:50%;top:6vh;transform:translateX(-50%);color:#f1e4c2;font:700 3vh \"Marcellus SC\",Georgia,serif;display:none;z-index:30;pointer-events:none");
_ = J.Set(top_128, N.textContent, ref S[271], "The star map");
_ = J.M(J.Get(Lib.g_document, N.body, ref S[272]), N.appendChild, ref S[273], top_128);
return J.O(L18, sc_121, cam_122, planets_124, sel_125, shipMark_126, panel_127, top_128, (Val)new Three.Vector3(), (Val)new Three.Vector3(0d, 80d, 110d));
}
public static Val Voyage_22_known(Val self, Val w_155) { return (Val)((!J.T(J.Get(w_155, N.locked, ref S[274])) && (J.Eq(J.Get(w_155, N.id, ref S[275]), (Val)("wisp")) || !!J.T((J.NN(out Val t22, J.Get(J.Get(J.Get(self, N.G, ref S[276]), N.state, ref S[277]), N.wonders, ref S[278])) ? J.GetK(t22, J.Get(w_155, N.id, ref S[279])) : default(Val))))));
}
public static Val Voyage_22_openMap(Val self) { Val G_156 = default(Val);
G_156 = J.Get(self, N.G, ref S[280]);
if (!J.T(J.Get(self, N.mapData, ref S[281]))) { _ = J.Set(self, N.mapData, ref S[283], J.M(self, N.buildMap, ref S[282]));
}
Val M_157 = J.Get(self, N.mapData, ref S[284]);
_ = J.Set(self, N.map, ref S[288], J.O(L19, J.M(WORLDS_17, N.findIndex, ref S[285], J.F1((_19, w_158) => (Val)(J.Eq(J.Get(w_158, N.id, ref S[286]), worldOf_19(J.Get(G_156, N.region, ref S[287])))))), 0d, 0d));
_ = J.Set(J.Get(J.Get(M_157, N.panel, ref S[291]), N.style, ref S[292]), N.display, ref S[293], "block");
_ = J.Set(J.Get(J.Get(M_157, N.top, ref S[296]), N.style, ref S[297]), N.display, ref S[298], "block");
_ = J.Set(G_156, N.mapView, ref S[301], J.O(L20, J.Get(M_157, N.sc, ref S[299]), J.Get(M_157, N.cam, ref S[300])));
_ = J.M(J.Get(G_156, N.ui, ref S[302]), N.showHud, ref S[303], false);
_ = J.Set(J.Get(M_157, N.cam, ref S[305]), N.aspect, ref S[306], (J.N(Lib.g_innerWidth) / J.N(Lib.g_innerHeight)));
_ = J.M(J.Get(M_157, N.cam, ref S[307]), N.updateProjectionMatrix, ref S[308]);
_ = J.M(J.Get(G_156, N.ui, ref S[309]), N.prompt, ref S[310], Val.Null);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(self, N.drawPanel, ref S[311]);
_ = J.M(J.Get(G_156, N.ui, ref S[312]), N.flash, ref S[313], 0.6d, "#0b0f1a");
return default(Val);
}
public static Val Voyage_22_closeMap(Val self) { Val M_159 = J.Get(self, N.mapData, ref S[314]);
_ = J.Set(J.Get(J.Get(M_159, N.panel, ref S[317]), N.style, ref S[318]), N.display, ref S[319], "none");
_ = J.Set(J.Get(J.Get(M_159, N.top, ref S[322]), N.style, ref S[323]), N.display, ref S[324], "none");
_ = J.Set(J.Get(self, N.G, ref S[326]), N.mapView, ref S[327], Val.Null);
_ = J.M(J.Get(J.Get(self, N.G, ref S[328]), N.ui, ref S[329]), N.showHud, ref S[330], true);
_ = J.Set(self, N.map, ref S[331], Val.Null);
return default(Val);
}
public static Val Voyage_22_drawPanel(Val self) { if ((J.N(J.Get(J.Get(self, N.map, ref S[334]), N.sel, ref S[335])) < 0d)) { Val n_166 = (J.T(out Val t29, (J.NN(out Val t30, J.Get(J.Get(self, N.G, ref S[336]), N.missions, ref S[337])) ? J.M(t30, N.found, ref S[338]) : default(Val))) ? t29 : (Val)(0d));
bool here_167 = J.Eq(worldOf_19(J.Get(J.Get(self, N.G, ref S[339]), N.region, ref S[340])), (Val)("sun"));
Val sent_168 = J.M(J.Get(J.Get(self, N.G, ref S[341]), N.story, ref S[342]), N.gateOpen, ref S[343]);
Val open_169 = (J.T(out Val t31, (Val)((J.N(n_166) >= SUN_GATE_16))) ? sent_168 : t31);
double done_170 = J.Gn(J.Get(J.Get(self, N.G, ref S[344]), N.state, ref S[345]), N.sunEnd, ref S[346]);
string act_171 = (here_167 ? "You are here &nbsp;&nbsp; " : (J.T(open_169) ? "<span class=\"btn a\">A</span> Sail into the sun &nbsp;&nbsp; " : ""));
_ = J.Set(J.Get(J.Get(self, N.mapData, ref S[357]), N.panel, ref S[358]), N.innerHTML, ref S[359], string.Concat(new string[] { "<div style=\"font-size:6vh;font-weight:700\">The Sun</div><div style=\"font-size:2.6vh;opacity:.85;margin:1vh 0 1vh\">", (J.T(done_170) ? "Burning brightly. Somebody's up there looking after the lamps." : ((J.N(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[353]), N.story, ref S[354]), N.S, ref S[355]), N.told, ref S[356])) >= 2d) ? "What's left of it. Something is still up there, holding on." : "It broke three years ago. Orrin sailed there just before, and the ship came home empty.")), "</div><div style=\"font-size:2.8vh;color:#ffd25a;margin-bottom:2.2vh\">", (J.T(open_169) ? "The gate is open" : ((J.N(n_166) >= SUN_GATE_16) ? "That's all fourteen pieces. Talk to Sable before you go" : string.Concat("Its gate opens when you have all ", J.S(SUN_GATE_16), " pieces &nbsp;&middot;&nbsp; you have ", J.S(n_166)))), "</div><div style=\"font:2.4vh sans-serif\">", act_171, "<span class=\"btn b\">B</span> Leave the helm &nbsp;&nbsp; &#9664; &#9654; choose</div>" }));
return default(Val);
}
Val w_160 = J.GetK(WORLDS_17, J.Get(J.Get(self, N.map, ref S[360]), N.sel, ref S[361]));
bool here_161 = J.Eq(J.Get(w_160, N.id, ref S[362]), worldOf_19(J.Get(J.Get(self, N.G, ref S[363]), N.region, ref S[364])));
Val k_162 = J.M(self, N.known, ref S[365], w_160);
Val name_163 = (J.T(k_162) ? J.Get(w_160, N.name, ref S[366]) : (Val)("? ? ?"));
string sub_164 = (J.T(k_162) ? (J.S(J.Get(w_160, N.sub, ref S[367])) + (J.Eq(J.Get(w_160, N.id, ref S[368]), (Val)("wisp")) ? "" : (J.T(J.M(J.Get(J.Get(self, N.G, ref S[369]), N.story, ref S[370]), N.awake, ref S[371], J.Get(w_160, N.id, ref S[372]))) ? " &nbsp;&middot;&nbsp; <span style=\"color:#ffd25a\">awake</span>" : " &nbsp;&middot;&nbsp; still asleep"))) : "It's out here somewhere, but nobody's found it yet.");
string act_165 = (!J.T(k_162) ? "" : (here_161 ? "You are here" : string.Concat("<span class=\"btn a\">A</span> Sail to ", J.S(J.Get(w_160, N.name, ref S[373])))));
_ = J.Set(J.Get(J.Get(self, N.mapData, ref S[376]), N.panel, ref S[377]), N.innerHTML, ref S[378], string.Concat(new string[] { "<div style=\"font-size:6vh;font-weight:700\">", J.S(name_163), "</div><div style=\"font-size:2.6vh;opacity:.85;margin:1vh 0 2.4vh\">", sub_164, "</div><div style=\"font:2.4vh sans-serif\">", act_165, " &nbsp;&nbsp; <span class=\"btn b\">B</span> Leave the helm &nbsp;&nbsp; &#9664; &#9654; choose</div>" }));
return default(Val);
}
public static Val Voyage_22_updateMap(Val self, Val dt_172) { Val M_173 = J.Get(self, N.mapData, ref S[379]);
Val m_174 = J.Get(self, N.map, ref S[380]);
_ = J.Set(m_174, N.t, ref S[382], J.Add(J.Get(m_174, N.t, ref S[381]), dt_172));
_ = J.Set(self, N.t, ref S[384], J.Add(J.Get(self, N.t, ref S[383]), dt_172));
double x_175 = (J.T(out double t34, J.Gn(M_input.input_9, N.moveX, ref S[385])) ? t34 : 0d);
double dir_176 = (((x_175 > 0.5d) && (J.Gn(m_174, N.lastX, ref S[387]) <= 0.5d)) ? 1d : (((x_175 < (-0.5d)) && (J.Gn(m_174, N.lastX, ref S[389]) >= (-0.5d))) ? (-1d) : 0d));
_ = J.Set(m_174, N.lastX, ref S[390], x_175);
if (J.T(dir_176)) { _ = J.Set(m_174, N.sel, ref S[392], ((J.N(J.Add(J.Add(J.Add(J.Add(J.Get(m_174, N.sel, ref S[391]), (Val)(1d)), (Val)(dir_176)), (Val)(J.Len(WORLDS_17))), (Val)(1d))) % (J.Len(WORLDS_17) + 1d)) - 1d));
_ = M_audio.sfx_20((Val)("ui"), default(Val));
_ = J.M(self, N.drawPanel, ref S[393]);
}
{ Arr t35 = J.It(J.Get(M_173, N.planets, ref S[394])); for (int it35 = 0; it35 < t35.n; it35++) { Val p_184 = t35.a[it35];
{ Val a_185 = J.Add(J.Get(J.Get(p_184, N.w, ref S[395]), N.a, ref S[396]), (Val)(((J.N(J.Get(self, N.t, ref S[397])) * (6d / J.Gn(J.Get(p_184, N.w, ref S[398]), N.r, ref S[399]))) * 0.02d)));
_ = J.M(J.Get(J.Get(p_184, N.g, ref S[400]), N.position, ref S[401]), N.set, ref S[402], (Lib.Cos(J.N(a_185)) * J.Gn(J.Get(p_184, N.w, ref S[403]), N.r, ref S[404])), 0d, (Lib.Sin(J.N(a_185)) * J.Gn(J.Get(p_184, N.w, ref S[405]), N.r, ref S[406])));
_ = J.Set(J.Tmp(out Val t36, J.Get(J.Get(p_184, N.ball, ref S[407]), N.rotation, ref S[408])), N.y, ref S[410], (J.Yn(t36, ref S[409]) + (J.N(dt_172) * 0.2d)));
Val k_186 = J.M(self, N.known, ref S[411], J.Get(p_184, N.w, ref S[412]));
_ = J.M(J.Get(J.Get(J.Get(p_184, N.ball, ref S[413]), N.material, ref S[414]), N.color, ref S[415]), N.setHex, ref S[416], (J.T(k_186) ? 16777215d : 3420746d));
_ = J.Set(J.Get(J.Get(p_184, N.halo, ref S[419]), N.material, ref S[420]), N.opacity, ref S[421], (J.T(k_186) ? 0.35d : 0.12d));
} } }
Val cur_177 = ((J.N(J.Get(m_174, N.sel, ref S[423])) < 0d) ? J.O(L21, J.O(L22, (Val)new Three.Vector3()), J.O(L23, 5.6d, "sun")) : J.GetK(J.Get(M_173, N.planets, ref S[424]), J.Get(m_174, N.sel, ref S[425])));
double hi_178 = J.N(J.M(WORLDS_17, N.findIndex, ref S[426], J.F1((_23, w_187) => (Val)(J.Eq(J.Get(w_187, N.id, ref S[427]), worldOf_19(J.Get(J.Get(self, N.G, ref S[428]), N.region, ref S[429])))))));
Val here_179 = ((hi_178 < 0d) ? J.O(L21, J.O(L22, (Val)new Three.Vector3()), J.O(L24, 5.6d)) : J.At(J.Get(M_173, N.planets, ref S[430]), hi_178));
_ = J.M(J.Get(J.Get(M_173, N.sel, ref S[431]), N.position, ref S[432]), N.copy, ref S[433], J.Get(J.Get(cur_177, N.g, ref S[434]), N.position, ref S[435]));
_ = J.M(J.Get(J.Get(M_173, N.sel, ref S[436]), N.scale, ref S[437]), N.setScalar, ref S[438], ((J.N(J.Get(J.Get(cur_177, N.w, ref S[439]), N.size, ref S[440])) * 1.7d) + (Lib.Sin((J.N(J.Get(m_174, N.t, ref S[441])) * 4d)) * 0.15d)));
double sa_180 = (J.N(J.Get(self, N.t, ref S[442])) * 1.5d);
_ = J.M(J.M(J.Get(J.Get(M_173, N.shipMark, ref S[443]), N.position, ref S[444]), N.copy, ref S[445], J.Get(J.Get(here_179, N.g, ref S[446]), N.position, ref S[447])), N.add, ref S[448], J.M(v3_15, N.set, ref S[449], ((Lib.Cos(sa_180) * J.N(J.Get(J.Get(here_179, N.w, ref S[450]), N.size, ref S[451]))) * 2.4d), 1d, ((Lib.Sin(sa_180) * J.N(J.Get(J.Get(here_179, N.w, ref S[452]), N.size, ref S[453]))) * 2.4d)));
_ = J.Set(J.Get(J.Get(M_173, N.shipMark, ref S[456]), N.rotation, ref S[457]), N.z, ref S[458], (-sa_180));
Val want_181 = J.M(J.M(J.Get(J.Get(cur_177, N.g, ref S[459]), N.position, ref S[460]), N.clone, ref S[461]), N.multiplyScalar, ref S[462], 0.85d);
Val wantCam_182 = J.M(J.M(J.M(want_181, N.clone, ref S[463]), N.add, ref S[464], J.M(v3_15, N.set, ref S[465], 0d, 26d, 44d)), N.lerp, ref S[466], (Val)new Three.Vector3(0d, 90d, 120d), 0.35d);
double k_183 = Lib.Min(1d, (J.N(dt_172) * 3d));
_ = J.M(J.Get(M_173, N.look, ref S[467]), N.lerp, ref S[468], want_181, k_183);
_ = J.M(J.Get(M_173, N.camPos, ref S[469]), N.lerp, ref S[470], wantCam_182, k_183);
_ = J.M(J.Get(J.Get(M_173, N.cam, ref S[471]), N.position, ref S[472]), N.copy, ref S[473], J.Get(M_173, N.camPos, ref S[474]));
_ = J.M(J.Get(M_173, N.cam, ref S[475]), N.lookAt, ref S[476], J.Get(M_173, N.look, ref S[477]));
if ((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[478]), N.back, ref S[479])) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[480]), N.pause, ref S[481])))) { _ = J.M(self, N.closeMap, ref S[482]);
_ = M_audio.sfx_20((Val)("ui"), default(Val));
return default(Val);
}
if (((((((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[483]), N.jump, ref S[484])) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[485]), N.confirm, ref S[486]))) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[487]), N.interact, ref S[488]))) && (J.N(J.Get(m_174, N.sel, ref S[490])) < 0d)) && (J.N((J.T(out Val t41, (J.NN(out Val t42, J.Get(J.Get(self, N.G, ref S[494]), N.missions, ref S[495])) ? J.M(t42, N.found, ref S[496]) : default(Val))) ? t41 : (Val)(0d))) >= SUN_GATE_16)) && J.T(J.M(J.Get(J.Get(self, N.G, ref S[497]), N.story, ref S[498]), N.gateOpen, ref S[499]))) && !J.Eq(worldOf_19(J.Get(J.Get(self, N.G, ref S[500]), N.region, ref S[501])), (Val)("sun")))) { _ = J.M(self, N.closeMap, ref S[502]);
_ = J.M(self, N.sail, ref S[503], SUN_W_18);
return default(Val);
}
if ((((((J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[504]), N.jump, ref S[505])) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[506]), N.confirm, ref S[507]))) || J.T(J.Get(J.Get(M_input.input_9, N.pressed, ref S[508]), N.interact, ref S[509]))) && (J.N(J.Get(m_174, N.sel, ref S[511])) >= 0d)) && J.T(J.M(self, N.known, ref S[512], J.Get(cur_177, N.w, ref S[513])))) && !J.Eq(J.Get(J.Get(cur_177, N.w, ref S[514]), N.id, ref S[515]), worldOf_19(J.Get(J.Get(self, N.G, ref S[516]), N.region, ref S[517]))))) { _ = J.M(self, N.closeMap, ref S[518]);
_ = J.M(self, N.sail, ref S[519], J.Get(cur_177, N.w, ref S[520]));
}
return default(Val);
}
public static Val Voyage_22_sail(Val self, Val w_188) { Val G_189 = J.Get(self, N.G, ref S[521]);
_ = (w_188 = J.M(J.Get(G_189, N.dawn, ref S[522]), N.via, ref S[523], w_188));
if (!J.T(w_188)) { return default(Val);
}
_ = J.Set(self, N.travel, ref S[524], J.O(L25, 0d, w_188, false));
_ = J.Set(J.Get(G_189, N.player, ref S[526]), N.frozen, ref S[527], true);
_ = J.M(J.Get(G_189, N.ui, ref S[528]), N.fadeTo, ref S[529], 1d, 1.2d);
_ = M_audio.sfx_20((Val)("combo"), default(Val));
_ = M_input.rumble_8(0.6d, 0.6d, 500d);
return default(Val);
}
public static Val Voyage_22_update(Val self, Val dt_190) { Val G_191 = J.Get(self, N.G, ref S[530]);
Val s_192 = J.Get(self, N.ship, ref S[531]);
if (J.T(J.Get(s_192, N.visible, ref S[532]))) { Val u_195 = J.Get(s_192, N.userData, ref S[533]);
_ = J.Set(J.Tmp(out Val t44, J.Get(J.Get(u_195, N.prop, ref S[534]), N.rotation, ref S[535])), N.z, ref S[538], (J.Zn(t44, ref S[536]) + (J.N(dt_190) * (J.T(J.Get(self, N.travel, ref S[537])) ? 14d : 2d))));
_ = J.Set(J.Get(s_192, N.position, ref S[545]), N.y, ref S[546], (J.Yn(J.Get(J.GetK(J.Get(self, N.moors, ref S[540]), J.Get(self, N.at, ref S[541])), N.c, ref S[542]), ref S[543]) + (Lib.Sin((J.N(J.Get(G_191, N.time, ref S[544])) * 1.1d)) * 0.06d)));
_ = J.M(J.Get(J.Get(u_195, N.beacon, ref S[547]), N.scale, ref S[548]), N.setScalar, ref S[549], (2d + (Lib.Sin((J.N(J.Get(G_191, N.time, ref S[550])) * 3d)) * 0.3d)));
}
Val tr_193 = J.Get(self, N.travel, ref S[551]);
if (!J.T(tr_193)) { return default(Val);
}
Val pl_194 = J.Get(G_191, N.player, ref S[552]);
if (J.T(J.Get(tr_193, N.wait, ref S[553]))) { if (!J.T(J.Get(J.Get(tr_193, N.wait, ref S[554]), N.done, ref S[555]))) { return default(Val);
}
_ = J.Set(tr_193, N.wait, ref S[556], Val.Null);
}
_ = J.Set(tr_193, N.t, ref S[558], J.Add(J.Get(tr_193, N.t, ref S[557]), dt_190));
if (((J.N(J.Get(tr_193, N.t, ref S[560])) > 1.4d) && !J.T(J.Get(tr_193, N.built, ref S[561])))) { _ = J.Set(tr_193, N.built, ref S[562], true);
_ = J.Set(tr_193, N.wait, ref S[570], J.M(G_191, N.loadWorld, ref S[563], J.Get(J.Get(tr_193, N.w, ref S[564]), N.home, ref S[565]), (J.Eq(J.Get(J.Get(tr_193, N.w, ref S[566]), N.id, ref S[567]), (Val)("wisp")) ? (Val)("Wispwild") : J.Get(J.Get(tr_193, N.w, ref S[568]), N.name, ref S[569]))));
Val l_196 = J.M(J.Get(G_191, N.cold, ref S[571]), N.letter, ref S[572], J.Get(tr_193, N.w, ref S[573]));
if ((J.T(l_196) && (!J.T(J.Get(G_191, N.simmed, ref S[574])) || J.T(J.Get(G_191, N.readLetters, ref S[575]))))) { _ = J.Set(tr_193, N.letter, ref S[576], 0.8d);
_ = J.M(J.Get(G_191, N.ui, ref S[577]), N.letter, ref S[578], J.Get(J.Get(tr_193, N.w, ref S[579]), N.name, ref S[580]), J.Get(l_196, N.over, ref S[581]), J.Get(l_196, N.text, ref S[582]));
}
if (J.T(J.Get(tr_193, N.wait, ref S[583]))) { return default(Val);
}
}
if ((J.T(J.Get(tr_193, N.moved, ref S[584])) && J.T(J.Get(tr_193, N.letter, ref S[585])))) { if ((J.N(J.Get(tr_193, N.letter, ref S[587])) > 0d)) { _ = J.Set(tr_193, N.letter, ref S[589], (J.N(J.Get(tr_193, N.letter, ref S[588])) - J.N(dt_190)));
if ((J.N(J.Get(tr_193, N.letter, ref S[591])) <= 0d)) { _ = J.Set(tr_193, N.letter, ref S[592], (-1d));
_ = J.M(J.Get(G_191, N.ui, ref S[593]), N.letterDone, ref S[594]);
}
return default(Val);
}
Val i_197 = J.Get(G_191, N.input, ref S[595]);
if (!((J.T(J.Get(J.Get(i_197, N.pressed, ref S[596]), N.jump, ref S[597])) || J.T(J.Get(J.Get(i_197, N.pressed, ref S[598]), N.confirm, ref S[599]))) || J.T(J.Get(J.Get(i_197, N.pressed, ref S[600]), N.interact, ref S[601])))) { return default(Val);
}
_ = J.Set(tr_193, N.letter, ref S[602], 0d);
_ = J.Set(J.Get(i_197, N.pressed, ref S[604]), N.jump, ref S[605], false);
_ = M_audio.sfx_20((Val)("talk"), default(Val));
}
if ((J.T(J.Get(tr_193, N.moved, ref S[606])) && !J.T(J.Get(tr_193, N.shown, ref S[607])))) { _ = J.Set(tr_193, N.shown, ref S[608], true);
_ = J.M(J.Get(G_191, N.ui, ref S[609]), N.sail, ref S[610], Val.Null);
_ = J.M(J.Get(G_191, N.ui, ref S[611]), N.fadeTo, ref S[612], 0d, 1.6d);
}
if ((J.T(J.Get(tr_193, N.built, ref S[613])) && !J.T(J.Get(tr_193, N.moved, ref S[614])))) { _ = J.Set(tr_193, N.moved, ref S[615], true);
Val dest_198 = J.M(J.Get(G_191, N.cold, ref S[616]), N.berth, ref S[617], J.Get(tr_193, N.w, ref S[618]));
_ = J.M(self, N.moorAt, ref S[619], dest_198);
Val h_199 = J.M(self, N.helmPos, ref S[620]);
_ = J.M(pl_194, N.teleport, ref S[621], J.M(J.M(J.M(h_199, N.clone, ref S[622]), N.add, ref S[623], J.M(v3_15, N.set, ref S[624], 0d, 0.2d, 0d)), N.addScaledVector, ref S[625], J.Get(J.GetK(J.Get(self, N.moors, ref S[626]), dest_198), N.dir, ref S[627]), (-0.01d)), J.Y(J.Get(J.Get(self, N.ship, ref S[628]), N.rotation, ref S[629]), ref S[630]));
_ = J.M(J.Get(pl_194, N.lastSafe, ref S[631]), N.copy, ref S[632], J.Get(J.GetK(J.Get(self, N.moors, ref S[633]), dest_198), N.shore, ref S[634]));
_ = J.Set(G_191, N.region, ref S[637], J.Get(J.Get(tr_193, N.w, ref S[635]), N.home, ref S[636]));
_ = M_levels.showLevel_12(G_191, M_levels.levelFor_14(J.Get(J.Get(tr_193, N.w, ref S[638]), N.home, ref S[639])));
_ = J.M(G_191, N.snapCamera, ref S[640]);
_ = J.Set(tr_193, N.wait, ref S[642], J.M(G_191, N.paintWorld, ref S[641]));
}
if ((J.N(J.Get(tr_193, N.t, ref S[644])) > 2.4d)) { _ = J.Set(self, N.travel, ref S[645], Val.Null);
_ = J.Set(pl_194, N.frozen, ref S[646], false);
_ = J.Set(J.Get(G_191, N.state, ref S[650]), N.checkpoint, ref S[651], J.Get(J.Get(tr_193, N.w, ref S[648]), N.home, ref S[649]));
Val L_200 = M_levels.lookOf_16(M_levels.levelFor_14(J.Get(J.Get(tr_193, N.w, ref S[652]), N.home, ref S[653])));
if (!J.T(J.Get(J.Get(tr_193, N.w, ref S[654]), N.own, ref S[655]))) { _ = J.M(J.Get(G_191, N.ui, ref S[656]), N.banner, ref S[657], (J.Eq(J.Get(J.Get(tr_193, N.w, ref S[658]), N.id, ref S[659]), (Val)("wisp")) ? "home again" : "a new world"), (J.Eq(J.Get(J.Get(tr_193, N.w, ref S[660]), N.id, ref S[661]), (Val)("wisp")) ? (Val)("Wispwild") : J.Get(J.Get(tr_193, N.w, ref S[662]), N.name, ref S[663])), (J.Eq(J.Get(J.Get(tr_193, N.w, ref S[664]), N.id, ref S[665]), (Val)("wisp")) ? (Val)("Lantern Rest") : J.Get(L_200, N.sub, ref S[666])));
}
if (J.T(J.M(J.Get(G_191, N.cold, ref S[667]), N.arrive, ref S[668], J.Get(tr_193, N.w, ref S[669])))) { return default(Val);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[670]), N.id, ref S[671]), (Val)("cinder")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[672]), N.seen, ref S[673]), N.cinder, ref S[674])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[677]), N.seen, ref S[678]), N.cinder, ref S[679], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[680]), N.objective, ref S[681], J.M(J.Get(G_191, N.cinder, ref S[682]), N.goal, ref S[683]), 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[684]), N.hint, ref S[685], "Lava burns, even a little above it. Water cools it into stone for a while.", 12d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[686]), N.id, ref S[687]), (Val)("clock")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[688]), N.seen, ref S[689]), N.clock, ref S[690])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[693]), N.seen, ref S[694]), N.clock, ref S[695], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[696]), N.objective, ref S[697], "Wind the three clocks of Clockroot &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[698]), N.hint, ref S[699], "Wind turns the old gears here, and the gears drive the machines. They only run while the gear spins.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[700]), N.id, ref S[701]), (Val)("gliss")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[702]), N.seen, ref S[703]), N.gliss, ref S[704])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[707]), N.seen, ref S[708]), N.gliss, ref S[709], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[710]), N.objective, ref S[711], "Light the three frost lanterns of Glissmere &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[712]), N.hint, ref S[713], "A frozen mere, and blocks of ice that slide until something stops them. A gust shoves one; Tide freezes open water for a while; Ember melts snow and cracked ice; Terra raises a stud from the lake bed.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[714]), N.id, ref S[715]), (Val)("mum")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[716]), N.seen, ref S[717]), N.mum, ref S[718])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[721]), N.seen, ref S[722]), N.mum, ref S[723], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[724]), N.objective, ref S[725], "Light the three stage lanterns of Mummerfold &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[726]), N.hint, ref S[727], "A green hill of players' yards, where bronze mummers stand asleep. Ember wakes one and it copies your every step; Tide puts it back to sleep. Only a mummer is heavy enough to press a plate.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[728]), N.id, ref S[729]), (Val)("span")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[730]), N.seen, ref S[731]), N.span, ref S[732])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[735]), N.seen, ref S[736]), N.span, ref S[737], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[738]), N.objective, ref S[739], "Light the three beacons of Spanfell &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[740]), N.hint, ref S[741], "A high moor strung with old ropeways. Jump into a line to catch a pulley; it runs downhill and you come to rest in its dip. Terra raises a tower a step, fire tightens a hemp line and water lets it sag.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[742]), N.id, ref S[743]), (Val)("sway")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[744]), N.seen, ref S[745]), N.sway, ref S[746])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[749]), N.seen, ref S[750]), N.sway, ref S[751], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[752]), N.objective, ref S[753], "Light the three canopy lanterns of Swaybough &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[754]), N.hint, ref S[755], "A forest of great trees hung with lianas. Jump into a liana to catch hold and swing; push the stick the way you want to go and let go with A. A gust swings a liana, water grows it longer and fire burns it shorter.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[756]), N.id, ref S[757]), (Val)("slip")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[758]), N.seen, ref S[759]), N.slip, ref S[760])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[763]), N.seen, ref S[764]), N.slip, ref S[765], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[766]), N.objective, ref S[767], "Light the three kilns of Slipdale &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[768]), N.hint, ref S[769], "A dale of clay. A gust bends a soft clay column away from you, a little at a time, until it rests on something. Soft clay gives under your weight; Ember bakes it hard, and then it holds you. Tide softens baked clay, and Terra on a clay bed raises a new column.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[770]), N.id, ref S[771]), (Val)("lode")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[772]), N.seen, ref S[773]), N.lode, ref S[774])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[777]), N.seen, ref S[778]), N.lode, ref S[779], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[780]), N.objective, ref S[781], "Light the three beacons of Lodemoor &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[782]), N.hint, ref S[783], "A moor of standing lodestones. A stone pulls iron within its ring: crates slide to it, slabs and skiffs float to it. Ember heats a stone so it lets its iron go; Tide cools it so it pulls again. A gust pushes iron, and a Terra pillar here is a lodestone too.", 16d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[784]), N.id, ref S[785]), (Val)("trun")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[786]), N.seen, ref S[787]), N.trun, ref S[788])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[791]), N.seen, ref S[792]), N.trun, ref S[793], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[794]), N.objective, ref S[795], "Light the three beacons of Trundlewick &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[796]), N.hint, ref S[797], "An old quarry, and its carts still run. A cart rolls downhill on its own; a gust shoves it, or throws the points. Fill a cart's kettle with Tide and light it with Ember, and it runs under steam, up any grade.", 15d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[798]), N.id, ref S[799]), (Val)("wool")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[800]), N.seen, ref S[801]), N.wool, ref S[802])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[805]), N.seen, ref S[806]), N.wool, ref S[807], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[808]), N.objective, ref S[809], "Light the three beacons of Woolbright &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[810]), N.hint, ref S[811], "Rolling downs and a glowing flock. Lumbs keep a step away from you, so walking behind them drives them. Fire scares them, water draws them to drink, a gust pushes them. Pen enough in a fold and its beacon lights.", 15d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[812]), N.id, ref S[813]), (Val)("weir")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[814]), N.seen, ref S[815]), N.weir, ref S[816])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[819]), N.seen, ref S[820]), N.weir, ref S[821], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[822]), N.objective, ref S[823], "Light the three beacons of Weirholm &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[824]), N.hint, ref S[825], "A terraced hill. The spring on the summit splits its water evenly among the channels that are open. A Terra stone in a channel's mouth dams it and sends the water the other ways; a gust swings a sluice gate; fire on a full pool makes steam.", 15d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[826]), N.id, ref S[827]), (Val)("tind")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[828]), N.seen, ref S[829]), N.tind, ref S[830])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[833]), N.seen, ref S[834]), N.tind, ref S[835], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[836]), N.objective, ref S[837], "Light the three beacons of Tinderfell &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[838]), N.hint, ref S[839], "A dry heath. Ember sets the grass alight and the fire runs on by itself, the way the wind blows. A gust turns the wind; water stops the fire; a Terra pillar breaks its path. Over a burning field, the hot air carries you up.", 15d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[840]), N.id, ref S[841]), (Val)("year")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[842]), N.seen, ref S[843]), N.year, ref S[844])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[847]), N.seen, ref S[848]), N.year, ref S[849], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[850]), N.objective, ref S[851], "Light the three beacons of Yearwood &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[852]), N.hint, ref S[853], "The year is stuck in winter here. Cast at a season stone to turn it: Tide for spring, Ember for summer, Gale for autumn, Terra for winter. The whole wood changes.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[854]), N.id, ref S[855]), (Val)("ring")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[856]), N.seen, ref S[857]), N.ring, ref S[858])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[861]), N.seen, ref S[862]), N.ring, ref S[863], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[864]), N.objective, ref S[865], "Light the three beacons of Ringwold &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[866]), N.hint, ref S[867], "Every stone ring here has a twin. Go in at a glowing face and you come out of its twin, and so do your spells. A gust turns a ring on a turntable; Terra raises a sunken one.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[868]), N.id, ref S[869]), (Val)("roll")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[870]), N.seen, ref S[871]), N.roll, ref S[872])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[875]), N.seen, ref S[876]), N.roll, ref S[877], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[878]), N.objective, ref S[879], "Ring the three gongs of Tumbledown &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[880]), N.hint, ref S[881], "Boulders roll downhill and a long way on. A gust shoves one, a Terra pillar stops it, water makes mud that holds it, and fire burns the chocks and gates.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[882]), N.id, ref S[883]), (Val)("tee")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[884]), N.seen, ref S[885]), N.tee, ref S[886])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[889]), N.seen, ref S[890]), N.tee, ref S[891], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[892]), N.objective, ref S[893], "Light the three brass lamps of Teeterfall &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[894]), N.hint, ref S[895], "The heavier pan sinks. You weigh one and a half, a splash of water one, a Terra stone two. Fire boils water away; a gust knocks a stone out.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[896]), N.id, ref S[897]), (Val)("bub")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[898]), N.seen, ref S[899]), N.bub, ref S[900])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[903]), N.seen, ref S[904]), N.bub, ref S[905], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[906]), N.objective, ref S[907], "Light the three pearl lamps of Bubblemere &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[908]), N.hint, ref S[909], "Tide on an anemone blows a bubble you can stand on. It rises, hovers and pops. A gust pushes it; fire pops it.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[910]), N.id, ref S[911]), (Val)("cap")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[912]), N.seen, ref S[913]), N.cap, ref S[914])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[917]), N.seen, ref S[918]), N.cap, ref S[919], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[920]), N.objective, ref S[921], "Light the three glowcaps of Capwood &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[922]), N.hint, ref S[923], "Mushroom caps throw you. Tide grows a cap (a higher bounce), ember shrinks it, a gust tilts it so it throws you that way.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[924]), N.id, ref S[925]), (Val)("echo")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[926]), N.seen, ref S[927]), N.echo, ref S[928])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[931]), N.seen, ref S[932]), N.echo, ref S[933], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[934]), N.objective, ref S[935], "Light the three echo lamps of Echovale &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[936]), N.hint, ref S[937], "Stand on an echo stone and cast: a few seconds later the stone casts the same spell again, from there. Be in two places at once.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[938]), N.id, ref S[939]), (Val)("prism")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[940]), N.seen, ref S[941]), N.prism, ref S[942])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[945]), N.seen, ref S[946]), N.prism, ref S[947], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[948]), N.objective, ref S[949], "Light the three prism lamps of Prismhold &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[950]), N.hint, ref S[951], "Every crystal here keeps the last spell that touched it: ember lifts, gale blows, tide spouts, and a Terra pillar beside one grows it a column.", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[952]), N.id, ref S[953]), (Val)("storm")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[954]), N.seen, ref S[955]), N.storm, ref S[956])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[959]), N.seen, ref S[960]), N.storm, ref S[961], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[962]), N.objective, ref S[963], "Strike the three lightning rods of Stormcrest &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[964]), N.hint, ref S[965], "Clouds hold you up here. Wind pushes them, hot air lifts them, and three soakings make a thundercloud.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[966]), N.id, ref S[967]), (Val)("dune")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[968]), N.seen, ref S[969]), N.dune, ref S[970])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[973]), N.seen, ref S[974]), N.dune, ref S[975], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[976]), N.objective, ref S[977], "Wake the three sundials of Dunereach &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[978]), N.hint, ref S[979], "Mind the quicksand. Water firms it for a while; fire bakes wet sand into glass. Wind moves dunes.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[980]), N.id, ref S[981]), (Val)("moon")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[982]), N.seen, ref S[983]), N.moon, ref S[984])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[987]), N.seen, ref S[988]), N.moon, ref S[989], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[990]), N.objective, ref S[991], "Light the three moon beacons &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[992]), N.hint, ref S[993], "You weigh half as much here. The pale bridges are only solid where light falls on them.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[994]), N.id, ref S[995]), (Val)("bloom")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[996]), N.seen, ref S[997]), N.bloom, ref S[998])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[1001]), N.seen, ref S[1002]), N.bloom, ref S[1003], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[1004]), N.objective, ref S[1005], "Open the three sunflowers of Bloomreach &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[1006]), N.hint, ref S[1007], "Things grow fast here. Water wakes a vine bud; fire burns vines and thorns; wind carries seeds.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[1008]), N.id, ref S[1009]), (Val)("sun")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[1010]), N.seen, ref S[1011]), N.sun, ref S[1012])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[1015]), N.seen, ref S[1016]), N.sun, ref S[1017], 1d);
_ = J.Set(J.Get(G_191, N.state, ref S[1019]), N.sunOpen, ref S[1020], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[1021]), N.objective, ref S[1022], "Light the three sun lamps &nbsp; 0 / 3", 14d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[1023]), N.id, ref S[1024]), (Val)("tide")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[1025]), N.seen, ref S[1026]), N.tide, ref S[1027])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[1030]), N.seen, ref S[1031]), N.tide, ref S[1032], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[1033]), N.objective, ref S[1034], "Sound the three conch shrines of Tidewell &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[1035]), N.hint, ref S[1036], "The sea here rises and falls. Low tide uncovers the sandbars; deep water sweeps you back to shore. Watch the gauge.", 13d);
}
if ((J.Eq(J.Get(J.Get(tr_193, N.w, ref S[1037]), N.id, ref S[1038]), (Val)("rime")) && !J.T(J.Get(J.Get(J.Get(G_191, N.state, ref S[1039]), N.seen, ref S[1040]), N.rime, ref S[1041])))) { _ = J.Set(J.Get(J.Get(G_191, N.state, ref S[1044]), N.seen, ref S[1045]), N.rime, ref S[1046], 1d);
_ = J.M(J.Get(G_191, N.ui, ref S[1047]), N.objective, ref S[1048], "Light the three watchfires of Rimehollow &nbsp; 0 / 3", 14d);
_ = J.M(J.Get(G_191, N.ui, ref S[1049]), N.hint, ref S[1050], "It is bitterly cold here. Away from fire your warmth drains, faster in the blizzard. Water freezes where it lands.", 13d);
}
_ = J.M(G_191, N.save, ref S[1051]);
}
return default(Val);
}
public static Val worldOf_19(Val region_23) => (J.Eq(region_23, (Val)("sun")) ? (Val)("sun") : (J.T(J.M(M_world.CINDER_ISLES_34, N.includes, ref S[1052], region_23)) ? (Val)("cinder") : (J.T(J.M(M_world.SOLO_64, N.includes, ref S[1053], region_23)) ? region_23 : (Val)("wisp"))));
public static Val planetTexture_20(Val col_24, double seed_25, Val kind_26) { double a_29 = default(double);
Val c_27 = J.M(Lib.g_document, N.createElement, ref S[1054], "canvas");
_ = J.Set(c_27, N.width, ref S[1055], 256d);
_ = J.Set(c_27, N.height, ref S[1056], 128d);
Val x_28 = J.M(c_27, N.getContext, ref S[1057], "2d");
a_29 = seed_25;
double R_30() { _ = (a_29 = ((a_29 * 16807d) % 2147483647d));
return (a_29 / 2147483647d);
}
Val base_31 = (Val)new Three.Color(col_24);
_ = J.Set(x_28, N.fillStyle, ref S[1061], ("#" + J.S(J.M(J.M(J.M(base_31, N.clone, ref S[1058]), N.multiplyScalar, ref S[1059], 0.55d), N.getHexString, ref S[1060]))));
_ = J.M(x_28, N.fillRect, ref S[1062], 0d, 0d, 256d, 128d);
{ double i_33 = 0d;
for (; (i_33 < 70d); i_33++) { { _ = J.Set(x_28, N.fillStyle, ref S[1066], ("#" + J.S(J.M(J.M(J.M(base_31, N.clone, ref S[1063]), N.lerp, ref S[1064], (Val)new Three.Color(((R_30() < 0.5d) ? 16777215d : 0d)), (R_30() * 0.4d)), N.getHexString, ref S[1065]))));
_ = J.Set(x_28, N.globalAlpha, ref S[1067], 0.5d);
_ = J.M(x_28, N.beginPath, ref S[1068]);
_ = J.MN(x_28, N.ellipse, ref S[1069], J.L((R_30() * 256d), (R_30() * 128d), (8d + (R_30() * 30d)), (3d + (R_30() * 9d)), 0d, 0d, 6.3d));
_ = J.M(x_28, N.fill, ref S[1070]);
} } }
if (J.Eq(kind_26, (Val)("wisp"))) { _ = J.Set(x_28, N.globalAlpha, ref S[1071], 1d);
{ double i_34 = 0d;
for (; (i_34 < 9d); i_34++) { { _ = J.Set(x_28, N.fillStyle, ref S[1072], ((R_30() < 0.5d) ? "#5fae3c" : "#8fce4a"));
_ = J.M(x_28, N.beginPath, ref S[1073]);
_ = J.MN(x_28, N.ellipse, ref S[1074], J.L((R_30() * 256d), (20d + (R_30() * 88d)), (5d + (R_30() * 10d)), (3d + (R_30() * 6d)), 0d, 0d, 6.3d));
_ = J.M(x_28, N.fill, ref S[1075]);
} } }
}
if (J.Eq(kind_26, (Val)("cinder"))) { _ = J.Set(x_28, N.globalAlpha, ref S[1076], 1d);
_ = J.Set(x_28, N.strokeStyle, ref S[1077], "#ff8a30");
_ = J.Set(x_28, N.shadowColor, ref S[1078], "#ffb040");
_ = J.Set(x_28, N.shadowBlur, ref S[1079], 6d);
_ = J.Set(x_28, N.lineWidth, ref S[1080], 2d);
{ double i_35 = 0d;
for (; (i_35 < 24d); i_35++) { { _ = J.M(x_28, N.beginPath, ref S[1081]);
double px_36 = (R_30() * 256d);
double py_37 = (R_30() * 128d);
_ = J.M(x_28, N.moveTo, ref S[1082], px_36, py_37);
{ double j_38 = 0d;
for (; (j_38 < 5d); j_38++) { { _ = (px_36 += ((R_30() - 0.3d) * 30d));
_ = (py_37 += ((R_30() - 0.5d) * 16d));
_ = J.M(x_28, N.lineTo, ref S[1083], px_36, py_37);
} } }
_ = J.M(x_28, N.stroke, ref S[1084]);
} } }
}
if (J.Eq(kind_26, (Val)("clock"))) { _ = J.Set(x_28, N.globalAlpha, ref S[1085], 0.7d);
_ = J.Set(x_28, N.strokeStyle, ref S[1086], "#e8c070");
_ = J.Set(x_28, N.lineWidth, ref S[1087], 2d);
{ double i_39 = 0d;
for (; (i_39 < 7d); i_39++) { { _ = J.M(x_28, N.beginPath, ref S[1088]);
_ = J.M(x_28, N.arc, ref S[1089], (R_30() * 256d), (R_30() * 128d), (6d + (R_30() * 18d)), 0d, 6.3d);
_ = J.M(x_28, N.stroke, ref S[1090]);
} } }
}
if (J.Eq(kind_26, (Val)("rime"))) { _ = J.Set(x_28, N.globalAlpha, ref S[1091], 0.8d);
_ = J.Set(x_28, N.fillStyle, ref S[1092], "#f4faff");
_ = J.M(x_28, N.fillRect, ref S[1093], 0d, 0d, 256d, 22d);
_ = J.M(x_28, N.fillRect, ref S[1094], 0d, 106d, 256d, 22d);
_ = J.Set(x_28, N.strokeStyle, ref S[1095], "#8fe8c8");
_ = J.Set(x_28, N.globalAlpha, ref S[1096], 0.5d);
_ = J.Set(x_28, N.lineWidth, ref S[1097], 3d);
{ double i_40 = 0d;
for (; (i_40 < 6d); i_40++) { { _ = J.M(x_28, N.beginPath, ref S[1098]);
_ = J.M(x_28, N.moveTo, ref S[1099], 0d, (30d + (i_40 * 12d)));
{ double k_41 = 0d;
for (; (k_41 <= 16d); k_41++) { { _ = J.M(x_28, N.lineTo, ref S[1100], (k_41 * 16d), ((30d + (i_40 * 12d)) + (Lib.Sin((k_41 + i_40)) * 5d)));
} } }
_ = J.M(x_28, N.stroke, ref S[1101]);
} } }
}
if (J.Eq(kind_26, (Val)("dune"))) { _ = J.Set(x_28, N.globalAlpha, ref S[1102], 0.5d);
_ = J.Set(x_28, N.strokeStyle, ref S[1103], "#fff0c8");
_ = J.Set(x_28, N.lineWidth, ref S[1104], 3d);
{ double i_42 = 0d;
for (; (i_42 < 10d); i_42++) { { _ = J.M(x_28, N.beginPath, ref S[1105]);
{ double k_43 = 0d;
for (; (k_43 <= 256d); _ = (k_43 += 8d)) { { _ = J.M(x_28, N.lineTo, ref S[1106], k_43, ((12d + (i_42 * 11d)) + (Lib.Sin(((k_43 * 0.05d) + i_42)) * 4d)));
} } }
_ = J.M(x_28, N.stroke, ref S[1107]);
} } }
}
if (J.Eq(kind_26, (Val)("bloom"))) { _ = J.Set(x_28, N.globalAlpha, ref S[1108], 0.85d);
{ double i_44 = 0d;
for (; (i_44 < 40d); i_44++) { { _ = J.Set(x_28, N.fillStyle, ref S[1109], J.At(J.A("#ff6a9a", "#ffc040", "#2c7a40", "#8ae060"), (i_44 % 4d)));
_ = J.M(x_28, N.beginPath, ref S[1110]);
_ = J.M(x_28, N.arc, ref S[1111], (R_30() * 256d), (R_30() * 128d), (3d + (R_30() * 9d)), 0d, 6.283d);
_ = J.M(x_28, N.fill, ref S[1112]);
} } }
}
if (J.Eq(kind_26, (Val)("tide"))) { _ = J.Set(x_28, N.globalAlpha, ref S[1113], 0.6d);
_ = J.Set(x_28, N.strokeStyle, ref S[1114], "#bfeaff");
_ = J.Set(x_28, N.lineWidth, ref S[1115], 2d);
{ double i_45 = 0d;
for (; (i_45 < 9d); i_45++) { { _ = J.M(x_28, N.beginPath, ref S[1116]);
double y_46 = (10d + (i_45 * 13d));
_ = J.M(x_28, N.moveTo, ref S[1117], 0d, y_46);
{ double k_47 = 0d;
for (; (k_47 <= 32d); k_47++) { { _ = J.M(x_28, N.lineTo, ref S[1118], (k_47 * 8d), (y_46 + (Lib.Sin(((k_47 * 0.9d) + i_45)) * 3d)));
} } }
_ = J.M(x_28, N.stroke, ref S[1119]);
} } }
_ = J.Set(x_28, N.fillStyle, ref S[1120], "#e8d8a8");
_ = J.Set(x_28, N.globalAlpha, ref S[1121], 0.9d);
{ double i_48 = 0d;
for (; (i_48 < 5d); i_48++) { { _ = J.M(x_28, N.beginPath, ref S[1122]);
_ = J.MN(x_28, N.ellipse, ref S[1123], J.L((R_30() * 256d), (20d + (R_30() * 88d)), (3d + (R_30() * 5d)), (2d + (R_30() * 3d)), 0d, 0d, 6.3d));
_ = J.M(x_28, N.fill, ref S[1124]);
} } }
}
Val t_32 = (Val)new Three.CanvasTexture(c_27);
_ = J.Set(t_32, N.colorSpace, ref S[1125], Three.SRGBColorSpace);
return t_32;
}
public static Val buildShip_21() { Val g_49 = default(Val);
g_49 = (Val)new Three.Group();
Val wood_50 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L26, 8016438d, true)));
Val dark_51 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L26, 4862498d, true)));
Val add_52(Val geo_59, Val mat_60, double x_61, double y_62, double z_63) { Val m_64 = (Val)new Three.Mesh(geo_59, mat_60);
_ = J.M(J.Get(m_64, N.position, ref S[1126]), N.set, ref S[1127], x_61, y_62, z_63);
_ = J.Set(m_64, N.castShadow, ref S[1128], true);
_ = J.Set(m_64, N.receiveShadow, ref S[1129], true);
_ = J.M(g_49, N.add, ref S[1130], m_64);
return m_64;
}
Val hull_53 = add_52((Val)new Three.SphereGeometry(1d, 18d, 10d, 0d, (Math.PI * 2d), (Math.PI / 2d), (Math.PI / 2d)), wood_50, 0d, 0d, 0d);
_ = J.M(J.Get(hull_53, N.scale, ref S[1131]), N.set, ref S[1132], 3.2d, 2.2d, 7.4d);
_ = J.M(J.Get(add_52((Val)new Three.CylinderGeometry(1d, 1d, 0.25d, 24d), dark_51, 0d, (-0.05d), 0d), N.scale, ref S[1133]), N.set, ref S[1134], 3.1d, 1d, 7.2d);
Val rim_54 = add_52((Val)new Three.TorusGeometry(1d, 0.06d, 6d, 32d), dark_51, 0d, 0.55d, 0d);
_ = J.Set(J.Get(rim_54, N.rotation, ref S[1136]), N.x, ref S[1137], (Math.PI / 2d));
_ = J.M(J.Get(rim_54, N.scale, ref S[1138]), N.set, ref S[1139], 3.15d, 7.25d, 1d);
{ double k_65 = 0d;
for (; (k_65 < 10d); k_65++) { { double a_66 = (((k_65 / 10d) * Math.PI) * 2d);
_ = add_52((Val)new Three.CylinderGeometry(0.06d, 0.06d, 0.6d, 5d), dark_51, (Lib.Cos(a_66) * 3.05d), 0.28d, (Lib.Sin(a_66) * 7.1d));
} } }
_ = add_52((Val)new Three.CylinderGeometry(0.16d, 0.2d, 7.5d, 7d), dark_51, 0d, 3.7d, 1.5d);
{ Val sg_67 = (Val)new Three.PlaneGeometry(4.4d, 4d, 8d, 6d);
Val pa_68 = J.Get(J.Get(sg_67, N.attributes, ref S[1140]), N.position, ref S[1141]);
{ double i_70 = 0d;
for (; (i_70 < J.N(J.Get(pa_68, N.count, ref S[1143]))); i_70++) { { _ = J.M(pa_68, N.setZ, ref S[1144], i_70, (Lib.Cos(((J.N(J.M(pa_68, N.getX, ref S[1145], i_70)) / 2.2d) * 1.4d)) * 0.7d));
} } }
_ = J.M(sg_67, N.computeVertexNormals, ref S[1146]);
Val sail_69 = add_52(sg_67, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L27, 15786692d, Three.DoubleSide))), 0d, 4.4d, 1.9d);
_ = J.Set(J.Get(sail_69, N.rotation, ref S[1148]), N.y, ref S[1149], (Math.PI / 2d));
_ = J.Set(sail_69, N.castShadow, ref S[1150], false);
}
{ Val c_71 = J.M(Lib.g_document, N.createElement, ref S[1151], "canvas");
_ = J.Set(c_71, N.width, ref S[1152], 256d);
_ = J.Set(c_71, N.height, ref S[1153], 64d);
Val x_72 = J.M(c_71, N.getContext, ref S[1154], "2d");
{ double i_75 = 0d;
for (; (i_75 < 8d); i_75++) { { _ = J.Set(x_72, N.fillStyle, ref S[1155], (J.T((i_75 % 2d)) ? "#f2e0b8" : "#d8643a"));
_ = J.M(x_72, N.fillRect, ref S[1156], (i_75 * 32d), 0d, 32d, 64d);
} } }
Val t_73 = (Val)new Three.CanvasTexture(c_71);
_ = J.Set(t_73, N.colorSpace, ref S[1157], Three.SRGBColorSpace);
Val bal_74 = add_52((Val)new Three.SphereGeometry(1d, 24d, 14d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L14, t_73))), 0d, 10.6d, 0d);
_ = J.M(J.Get(bal_74, N.scale, ref S[1158]), N.set, ref S[1159], 3.8d, 3d, 7.6d);
}
{ Arr t78 = (kept295 ??= J.It(J.A(J.A(2.2d, 4.5d), J.A((-2.2d), 4.5d), J.A(2.2d, (-4.5d)), J.A((-2.2d), (-4.5d))))); for (int it78 = 0; it78 < t78.n; it78++) { Val x_76 = J.At(t78.a[it78], 0d);
Val z_77 = J.At(t78.a[it78], 1d);
{ Val r_78 = add_52((Val)new Three.CylinderGeometry(0.035d, 0.035d, 8.4d, 4d), dark_51, (J.N(x_76) * 0.75d), 4.6d, (J.N(z_77) * 0.8d));
_ = J.M(J.Get(r_78, N.rotation, ref S[1160]), N.set, ref S[1161], ((-J.N(z_77)) * 0.03d), 0d, (J.N(x_76) * 0.05d));
} } }
Val helm_55 = (Val)new Three.Group();
_ = J.M(J.Get(helm_55, N.position, ref S[1162]), N.set, ref S[1163], 0d, 0.2d, (-5d));
_ = J.M(g_49, N.add, ref S[1164], helm_55);
{ Val post_79 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.12d, 0.15d, 1.3d, 6d), dark_51);
_ = J.Set(J.Get(post_79, N.position, ref S[1166]), N.y, ref S[1167], 0.65d);
_ = J.M(helm_55, N.add, ref S[1168], post_79);
Val wheel_80 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(0.55d, 0.06d, 6d, 14d), wood_50);
_ = J.M(J.Get(wheel_80, N.position, ref S[1169]), N.set, ref S[1170], 0d, 1.35d, 0.1d);
_ = J.M(helm_55, N.add, ref S[1171], wheel_80);
{ double k_81 = 0d;
for (; (k_81 < 4d); k_81++) { { Val s_82 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.03d, 0.03d, 1.3d, 4d), dark_51);
_ = J.M(J.Get(s_82, N.position, ref S[1172]), N.copy, ref S[1173], J.Get(wheel_80, N.position, ref S[1174]));
_ = J.M(J.Get(s_82, N.rotation, ref S[1175]), N.set, ref S[1176], 0d, 0d, ((k_81 * Math.PI) / 4d));
_ = J.M(helm_55, N.add, ref S[1177], s_82);
} } }
_ = J.Set(J.Get(helm_55, N.userData, ref S[1179]), N.wheel, ref S[1180], wheel_80);
}
Val lamp_56 = M_fx.glowSprite_24((Val)(16763008d), 3d, 0.9d);
_ = J.M(J.Get(lamp_56, N.position, ref S[1181]), N.set, ref S[1182], 0d, 1.2d, 6.6d);
_ = J.M(g_49, N.add, ref S[1183], lamp_56);
Val beacon_57 = M_fx.glowSprite_24((Val)(10481663d), 2.2d, 0.8d);
_ = J.M(J.Get(beacon_57, N.position, ref S[1184]), N.set, ref S[1185], 0d, 2.2d, (-5d));
_ = J.M(g_49, N.add, ref S[1186], beacon_57);
Val prop_58 = (Val)new Three.Group();
_ = J.M(J.Get(prop_58, N.position, ref S[1187]), N.set, ref S[1188], 0d, 0.6d, (-7.6d));
_ = J.M(g_49, N.add, ref S[1189], prop_58);
{ double k_83 = 0d;
for (; (k_83 < 3d); k_83++) { { Val b_84 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.2d, 1.8d, 0.08d), wood_50);
_ = J.Set(J.Get(b_84, N.rotation, ref S[1191]), N.z, ref S[1192], (k_83 * 2.09d));
_ = J.M(prop_58, N.add, ref S[1193], b_84);
} } }
_ = J.Set(g_49, N.userData, ref S[1194], J.O(L28, helm_55, prop_58, beacon_57));
return g_49;
}
}
}
