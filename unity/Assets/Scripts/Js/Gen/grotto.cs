// Written by unity/tools/translate from src/grotto.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_grotto {
static readonly Site[] S = new Site[542];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.vy);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L5 = new Lit(N.p, N.g, N.gl, N.t);
static readonly Lit L6 = new Lit(N.color, N.emissive);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L8 = new Lit(N.html, N.act);
static readonly Lit L9 = new Lit(N.from, N.dir);
public static Val FLOOR_16;
public static double CALL_SECS_17;
public static double SURGE_SECS_18;
public static double HORN_WINDOW_19;
public static double RAFT_R_20;
public static double RING_R_21;
public static readonly Cls Grotto_23 = new Cls("Grotto");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; FLOOR_16 = default(Val); CALL_SECS_17 = default(double); SURGE_SECS_18 = default(double); HORN_WINDOW_19 = default(double); RAFT_R_20 = default(double); RING_R_21 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_levels.Init();
Main();
}
static Val Main() { Val self = default(Val);
FLOOR_16 = J.A(0d, 12d, 24d);
CALL_SECS_17 = 20d;
SURGE_SECS_18 = 24d;
HORN_WINDOW_19 = 7d;
RAFT_R_20 = 2.4d;
RING_R_21 = 7.4d;
Grotto_23.Setup(default(Val));
Grotto_23.ctor = (Fn)J.F1(Grotto_23_ctor).o;
Grotto_23.Method(N.restore, J.F0(Grotto_23_restore));
Grotto_23.Method(N.openChest, J.F1(Grotto_23_openChest));
Grotto_23.Method(N.spawnGuards, J.F0(Grotto_23_spawnGuards));
Grotto_23.Method(N.blow, J.F1(Grotto_23_blow));
Grotto_23.Method(N.gust, J.F2(Grotto_23_gust));
Grotto_23.Method(N.fireAt, J.F0(Grotto_23_fireAt));
Grotto_23.Method(N.waterAt, J.F0(Grotto_23_waterAt));
Grotto_23.Method(N.solidHit, J.F0(Grotto_23_solidHit));
Grotto_23.Method(N.targets, J.F3(Grotto_23_targets));
Grotto_23.Method(N.interact, J.F1(Grotto_23_interact));
Grotto_23.Method(N.update, J.F1(Grotto_23_update));
return default(Val);
}
public static Val Grotto_23_ctor(Val self, Val G_41) { Val s_42 = default(Val);
Val C_44 = default(Val);
double y0_45 = default(double);
Val lv_46 = default(Val);
Val rock_47 = default(Val);
Val shell_48 = default(Val);
double N_54 = default(double);
_ = J.Set(self, N.G, ref S[0], G_41);
s_42 = J.Get(G_41, N.scene, ref S[1]);
_ = J.Set(J.Get(G_41, N.state, ref S[5]), N.grotto, ref S[6], (J.T(out Val t2, J.Get(J.Get(G_41, N.state, ref S[3]), N.grotto, ref S[4])) ? t2 : (Val)J.O0()));
Val I_43 = J.M(M_world.ISLANDS_128, N.find, ref S[7], J.F1((_2, i_59) => (Val)(J.Eq(J.Get(i_59, N.id, ref S[8]), (Val)("tgrotto")))));
C_44 = J.Set(self, N.C, ref S[11], (Val)new Three.Vector3(J.Get(I_43, N.cx, ref S[9]), 0d, J.Get(I_43, N.cz, ref S[10])));
_ = J.Set(C_44, N.y, ref S[15], M_world.groundAt_145(J.Xn(C_44, ref S[12]), J.Zn(C_44, ref S[13]), (J.Gn(I_43, N.cy, ref S[14]) + 10d)));
y0_45 = J.N(J.Set(self, N.y0, ref S[17], J.Y(C_44, ref S[16])));
lv_46 = J.F1((_3, o_60) => { _ = J.Set(J.Get(o_60, N.userData, ref S[19]), N.level, ref S[20], "tide");
_ = J.M(s_42, N.add, ref S[21], o_60);
return o_60;
});
rock_47 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 6982282d, true)));
shell_48 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 15784136d, true)));
Val wood_49 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 9071178d, true)));
Val t4 = steppingStones_22(G_41, J.M(M_world.ISLANDS_128, N.find, ref S[22], J.F1((_4, i_61) => (Val)(J.Eq(J.Get(i_61, N.id, ref S[23]), (Val)("tide"))))), C_44, J.Get(I_43, N.R, ref S[24]), y0_45, lv_46, rock_47);
Val from_50 = J.Get(t4, N.from, ref S[25]);
Val dir_51 = J.Get(t4, N.dir, ref S[26]);
_ = J.Set(self, N.from, ref S[27], from_50);
_ = J.Set(self, N.dir, ref S[28], dir_51);
Val side_52 = (Val)new Three.Vector3((-J.Zn(dir_51, ref S[29])), 0d, J.X(dir_51, ref S[30]));
_ = J.Set(self, N.water, ref S[31], J.C(lv_46, M_shaders.makeWater_36((RAFT_R_20 + 0.6d))));
_ = J.M(J.Get(J.Get(self, N.water, ref S[32]), N.position, ref S[33]), N.set, ref S[34], J.X(C_44, ref S[35]), (y0_45 - 0.6d), J.Z(C_44, ref S[36]));
_ = J.Set(self, N.wy, ref S[37], (y0_45 - 0.6d));
Val lip_53 = J.C(lv_46, (Val)new Three.Mesh(J.M((Val)new Three.TorusGeometry((RAFT_R_20 + 0.7d), 0.35d, 6d, 20d), N.rotateX, ref S[38], (Math.PI / 2d)), rock_47));
_ = J.M(J.Get(lip_53, N.position, ref S[39]), N.set, ref S[40], J.X(C_44, ref S[41]), (y0_45 + 0.1d), J.Z(C_44, ref S[42]));
_ = J.Set(self, N.raft, ref S[43], J.C(lv_46, (Val)new Three.Group()));
{ double i_62 = (-2d);
for (; (i_62 <= 2d); i_62++) { { Val log_63 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.42d, 0.42d, ((RAFT_R_20 * 2d) * Math.Sqrt((1d - Math.Pow((i_62 / 2.6d), 2d)))), 7d), wood_49);
_ = J.Set(J.Get(log_63, N.rotation, ref S[45]), N.z, ref S[46], (Math.PI / 2d));
_ = J.Set(J.Get(log_63, N.position, ref S[48]), N.z, ref S[49], (i_62 * 0.86d));
_ = J.M(J.Get(self, N.raft, ref S[50]), N.add, ref S[51], log_63);
} } }
_ = J.M(J.Get(J.Get(self, N.raft, ref S[52]), N.position, ref S[53]), N.set, ref S[54], J.X(C_44, ref S[55]), (J.Gn(self, N.wy, ref S[56]) + 0.1d), J.Z(C_44, ref S[57]));
_ = J.Set(self, N.raftP, ref S[62], J.O(L1, J.X(C_44, ref S[58]), J.Z(C_44, ref S[59]), RAFT_R_20, (J.Gn(self, N.wy, ref S[60]) + 0.5d), (J.Gn(self, N.wy, ref S[61]) + 0.1d), true, 0d));
_ = J.M(J.Get(G_41, N.platforms, ref S[63]), N.push, ref S[64], J.Get(self, N.raftP, ref S[65]));
_ = J.Set(self, N.ledges, ref S[66], J.A());
N_54 = 14d;
{ double k_64 = 0d;
for (; (k_64 < N_54); k_64++) { { if (((k_64 == 4d) || (k_64 == 10d))) { continue;
}
double an_65 = ((k_64 / N_54) * 6.283d);
double x_66 = (J.Xn(C_44, ref S[67]) + (Lib.Cos(an_65) * RING_R_21));
double z_67 = (J.Zn(C_44, ref S[68]) + (Lib.Sin(an_65) * RING_R_21));
Val y_68 = J.Add((Val)(y0_45), J.At(FLOOR_16, 1d));
Val m_69 = J.C(lv_46, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(2.1d, 1.7d, 1d, 8d), rock_47));
_ = J.M(J.Get(m_69, N.position, ref S[69]), N.set, ref S[70], x_66, (J.N(y_68) - 0.5d), z_67);
_ = J.Set(m_69, N.receiveShadow, ref S[71], true);
Val pl_70 = J.O(L2, x_66, z_67, 2.1d, y_68, (J.N(y_68) - 0.4d), true);
_ = J.M(J.Get(G_41, N.platforms, ref S[72]), N.push, ref S[73], pl_70);
_ = J.M(J.Get(self, N.ledges, ref S[74]), N.push, ref S[75], pl_70);
} } }
{ double k_71 = 0d;
for (; (k_71 < 6d); k_71++) { { double an_72 = (((k_71 + 0.5d) / 6d) * 6.283d);
double x_73 = (J.Xn(C_44, ref S[76]) + (Lib.Cos(an_72) * (RING_R_21 + 2.6d)));
double z_74 = (J.Zn(C_44, ref S[77]) + (Lib.Sin(an_72) * (RING_R_21 + 2.6d)));
Val col_75 = J.C(lv_46, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.7d, 1d, J.Add(J.At(FLOOR_16, 2d), (Val)(2d)), 6d), rock_47));
_ = J.M(J.Get(col_75, N.position, ref S[78]), N.set, ref S[79], x_73, (y0_45 + (J.N(J.At(FLOOR_16, 2d)) / 2d)), z_74);
_ = J.M(M_world.colliders_155, N.push, ref S[80], J.O(L3, x_73, z_74, 0.9d, J.Add(J.Add((Val)(y0_45), J.At(FLOOR_16, 2d)), (Val)(1d))));
} } }
Val T_55 = J.Set(self, N.topAt, ref S[83], J.M(J.M(C_44, N.clone, ref S[81]), N.addScaledVector, ref S[82], dir_51, 7.6d));
_ = J.Set(T_55, N.y, ref S[84], J.Add((Val)(y0_45), J.At(FLOOR_16, 2d)));
{ Val g_76 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(g_76, N.position, ref S[85]), N.copy, ref S[86], T_55);
Val disc_77 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(6d, 5.2d, 1.2d, 20d), rock_47);
_ = J.Set(J.Get(disc_77, N.position, ref S[88]), N.y, ref S[89], (-0.6d));
_ = J.Set(disc_77, N.castShadow, ref S[91], J.Set(disc_77, N.receiveShadow, ref S[90], true));
_ = J.M(g_76, N.add, ref S[92], disc_77);
Val rim_78 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(6d, 0.22d, 5d, 28d), shell_48);
_ = J.Set(J.Get(rim_78, N.rotation, ref S[94]), N.x, ref S[95], (Math.PI / 2d));
_ = J.M(g_76, N.add, ref S[96], rim_78);
_ = J.M(J.Get(G_41, N.platforms, ref S[97]), N.push, ref S[98], J.O(L2, J.X(T_55, ref S[99]), J.Z(T_55, ref S[100]), 6d, J.Y(T_55, ref S[101]), (J.Yn(T_55, ref S[102]) - 0.4d), true));
}
Val beam_56 = M_fx.lightBeam_29((Val)(9105663d), 30d, 1.2d);
_ = J.M(J.Get(beam_56, N.position, ref S[103]), N.copy, ref S[104], T_55);
_ = J.Set(J.Get(beam_56, N.userData, ref S[106]), N.level, ref S[107], "tide");
_ = J.M(s_42, N.add, ref S[108], beam_56);
Val horn_57(Val p_79, bool big_80) { Val g_81 = J.C(lv_46, (Val)new Three.Group());
_ = J.M(J.Get(g_81, N.position, ref S[109]), N.copy, ref S[110], p_79);
Val c_82 = (Val)new Three.Mesh((Val)new Three.ConeGeometry((big_80 ? 0.9d : 0.6d), (big_80 ? 2.4d : 1.8d), 9d, 1d, true), shell_48);
_ = J.Set(c_82, N.material, ref S[111], shell_48);
_ = J.Set(J.Get(c_82, N.rotation, ref S[113]), N.x, ref S[114], (Math.PI / 2d));
_ = J.Set(J.Get(c_82, N.position, ref S[116]), N.y, ref S[117], 1.2d);
_ = J.M(g_81, N.add, ref S[118], c_82);
Val st_83 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.2d, 0.3d, 1.2d, 6d), rock_47);
_ = J.Set(J.Get(st_83, N.position, ref S[120]), N.y, ref S[121], 0.4d);
_ = J.M(g_81, N.add, ref S[122], st_83);
Val gl_84 = M_fx.glowSprite_24((Val)(9105663d), 0.01d, 0.8d);
_ = J.Set(J.Get(gl_84, N.position, ref S[124]), N.y, ref S[125], 1.4d);
_ = J.M(g_81, N.add, ref S[126], gl_84);
_ = J.Set(J.Get(g_81, N.rotation, ref S[132]), N.y, ref S[133], Lib.Atan2((J.Xn(C_44, ref S[128]) - J.Xn(p_79, ref S[129])), (J.Zn(C_44, ref S[130]) - J.Zn(p_79, ref S[131]))));
_ = J.M(M_world.colliders_155, N.push, ref S[134], J.O(L4, J.X(p_79, ref S[135]), J.Z(p_79, ref S[136]), 0.6d, (J.Yn(p_79, ref S[137]) + 2d), (J.Yn(p_79, ref S[138]) - 1d)));
return J.O(L5, p_79, g_81, gl_84, (-99d));
}
_ = J.Set(self, N.conch, ref S[143], horn_57(J.M(J.M(J.M(J.M(C_44, N.clone, ref S[139]), N.addScaledVector, ref S[140], dir_51, (-4.6d)), N.addScaledVector, ref S[141], side_52, 2.6d), N.setY, ref S[142], y0_45), true));
_ = J.Set(self, N.horns, ref S[147], J.M(J.A(1d, 6d, 12d), N.map, ref S[144], J.F1((_6, k_85) => { double an_86 = ((J.N(k_85) / N_54) * 6.283d);
return horn_57((Val)new Three.Vector3((J.Xn(C_44, ref S[145]) + (Lib.Cos(an_86) * (RING_R_21 + 0.9d))), J.Add((Val)(y0_45), J.At(FLOOR_16, 1d)), (J.Zn(C_44, ref S[146]) + (Lib.Sin(an_86) * (RING_R_21 + 0.9d)))), false);
})));
double yc_58 = J.Yn(T_55, ref S[148]);
_ = J.Set(self, N.chest, ref S[149], J.C(lv_46, (Val)new Three.Group()));
_ = J.M(J.M(J.Get(J.Get(self, N.chest, ref S[150]), N.position, ref S[151]), N.copy, ref S[152], T_55), N.addScaledVector, ref S[153], dir_51, 1.5d);
{ Val cw_87 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 3824218d, true)));
Val pearl_88 = (Val)new Three.MeshLambertMaterial(J.O(L6, 16049407d, 2759226d));
Val box_89 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 1d, 1.2d), cw_87);
_ = J.Set(J.Get(box_89, N.position, ref S[155]), N.y, ref S[156], 0.5d);
_ = J.M(J.Get(self, N.chest, ref S[157]), N.add, ref S[158], box_89);
_ = J.Set(self, N.lid, ref S[159], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.lid, ref S[160]), N.position, ref S[161]), N.set, ref S[162], 0d, 1d, (-0.6d));
_ = J.M(J.Get(self, N.chest, ref S[163]), N.add, ref S[164], J.Get(self, N.lid, ref S[165]));
Val lid_90 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 0.4d, 1.2d), cw_87);
_ = J.M(J.Get(lid_90, N.position, ref S[166]), N.set, ref S[167], 0d, 0.2d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[168]), N.add, ref S[169], lid_90);
Val band_91 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.86d, 0.12d, 1.26d), pearl_88);
_ = J.M(J.Get(band_91, N.position, ref S[170]), N.set, ref S[171], 0d, 0.42d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[172]), N.add, ref S[173], band_91);
_ = J.Set(self, N.glow, ref S[174], M_fx.glowSprite_24((Val)(16049407d), 0.01d, 0.8d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[177]), N.position, ref S[178]), N.y, ref S[179], 1.4d);
_ = J.M(J.Get(self, N.chest, ref S[180]), N.add, ref S[181], J.Get(self, N.glow, ref S[182]));
Val cp_92 = J.Get(J.Get(self, N.chest, ref S[183]), N.position, ref S[184]);
_ = J.M(M_world.colliders_155, N.push, ref S[185], J.O(L4, J.X(cp_92, ref S[186]), J.Z(cp_92, ref S[187]), 1.1d, (yc_58 + 1.2d), (yc_58 - 1d)));
}
_ = J.Set(self, N.call, ref S[188], 0d);
_ = J.Set(self, N.surge, ref S[189], 0d);
_ = J.Set(self, N.guards, ref S[190], J.A());
_ = J.Set(self, N.t, ref S[191], 0d);
_ = J.M(J.Get(G_41, N.missions, ref S[192]), N.extra, ref S[193], "tide", "grotto", "Raise the Sunken Grotto", J.F0((_7) => (Val)(!!J.T(J.Get(J.Get(J.Get(G_41, N.state, ref S[194]), N.grotto, ref S[195]), N.seen, ref S[196])))));
return default(Val);
}
public static Val Grotto_23_restore(Val self) { if (J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[197]), N.state, ref S[198]), N.grotto, ref S[199]), N.done, ref S[200]))) { _ = J.M(self, N.openChest, ref S[201], true);
}
return default(Val);
}
public static Val Grotto_23_openChest(Val self, Val quiet_93) { Val G_94 = default(Val);
G_94 = J.Get(self, N.G, ref S[202]);
_ = J.Set(J.Get(J.Get(G_94, N.state, ref S[205]), N.grotto, ref S[206]), N.done, ref S[207], 1d);
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[210]), N.rotation, ref S[211]), N.x, ref S[212], (-1.8d));
if (J.NN(out Val t19, J.Get(G_94, N.applyUpgrades, ref S[213]))) { _ = J.CS(t19, G_94); }
if (J.T(quiet_93)) { return default(Val);
}
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(1d, 1d, 600d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.chest, ref S[214]), N.position, ref S[215]), N.clone, ref S[216]), N.setY, ref S[217], (J.Yn(J.Get(J.Get(self, N.chest, ref S[218]), N.position, ref S[219]), ref S[220]) + 1.5d)), J.O(L7, 120d, 16049407d, 9d, 1.4d, 0.6d, 4d));
if (J.NN(out Val t20, J.Get(G_94, N.celebrate, ref S[221]))) { _ = J.CS(t20, G_94, "from the grotto chest", "The Lodestone Pearl", "Motes come to you from much farther away"); }
_ = Lib.setTimeout(J.F0((_10) => J.M(J.Get(G_94, N.missions, ref S[222]), N.win, ref S[223], "tide", "grotto", J.M(J.M(J.Get(J.Get(self, N.chest, ref S[224]), N.position, ref S[225]), N.clone, ref S[226]), N.add, ref S[227], (Val)new Three.Vector3(0d, 0d, 2.5d)))), 10d);
_ = J.M(G_94, N.save, ref S[228]);
return default(Val);
}
public static Val Grotto_23_spawnGuards(Val self) { Val G_95 = default(Val);
Val T_96 = default(Val);
Val s_97 = default(Val);
G_95 = J.Get(self, N.G, ref S[229]);
T_96 = J.Get(self, N.topAt, ref S[230]);
s_97 = J.Get(G_95, N.scene, ref S[231]);
if (J.T(J.Len(J.Get(self, N.guards, ref S[232])))) { return default(Val);
}
Val mk_98(Val Cls_99, double an_100, double r_101, double up_102) { Val p_103 = (Val)new Three.Vector3((J.Xn(T_96, ref S[233]) + (Lib.Cos(an_100) * r_101)), (J.Yn(T_96, ref S[234]) + up_102), (J.Zn(T_96, ref S[235]) + (Lib.Sin(an_100) * r_101)));
Val g_104 = J.New(Cls_99, p_103, s_97, "tide");
_ = J.Set(J.Get(J.Get(g_104, N.obj, ref S[238]), N.userData, ref S[239]), N.level, ref S[240], "tide");
_ = M_levels.placeNew_13(J.Get(g_104, N.obj, ref S[241]));
_ = J.Set(g_104, N.fearless, ref S[242], true);
_ = J.M(J.Get(G_95, N.gloomlings, ref S[243]), N.push, ref S[244], g_104);
return g_104;
}
_ = J.Set(self, N.guards, ref S[245], J.A(mk_98((Val)M_entities.Gloomshell_78, 0.4d, 3.5d, 0d), mk_98((Val)M_entities.Gloomshell_78, 3.3d, 3.5d, 0d), mk_98((Val)M_entities.Gloomling_69, 1.8d, 4d, 0d), mk_98((Val)M_entities.Gloomling_69, 4.9d, 4d, 0d), mk_98((Val)M_entities.Gloomwing_81, 1d, 5d, 3d), mk_98((Val)M_entities.Gloomwing_81, 4.2d, 5d, 3d)));
_ = J.M(J.Get(G_95, N.ui, ref S[246]), N.banner, ref S[247], "the top of the grotto", "The drowned garrison", "Clear them all");
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Grotto_23_blow(Val self, Val h_105) { Val G_106 = J.Get(self, N.G, ref S[248]);
_ = J.Set(h_105, N.t, ref S[250], J.Get(self, N.t, ref S[249]));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(h_105, N.p, ref S[251]), N.clone, ref S[252]), N.setY, ref S[253], (J.Yn(J.Get(h_105, N.p, ref S[254]), ref S[255]) + 1.5d)), J.O(L7, 30d, 9105663d, 4d, 0.8d, 0.5d, 2d));
_ = M_input.rumble_8(0.4d, 0.3d, 200d);
if (J.Eq(h_105, J.Get(self, N.conch, ref S[256]))) { _ = J.Set(self, N.call, ref S[264], (CALL_SECS_17 + ((J.T(J.Get(G_106, N.tide, ref S[257])) && (J.N(J.M(J.Get(G_106, N.tide, ref S[261]), N.tideK, ref S[262], J.Get(G_106, N.time, ref S[263]))) > 0.5d)) ? 10d : 0d)));
_ = J.Set(self, N.callT, ref S[265], 0d);
_ = J.M(G_106, N.hintOnce, ref S[266], "grotto-call", "The conch calls the tide. Get on the raft before the water comes up the shaft!", 7d);
return default(Val);
}
double n_107 = J.Len(J.M(J.Get(self, N.horns, ref S[267]), N.filter, ref S[268], J.F1((_14, q_108) => (Val)(((J.N(J.Get(self, N.t, ref S[271])) - J.N(J.Get(q_108, N.t, ref S[272]))) < HORN_WINDOW_19)))));
if ((n_107 < 3d)) { _ = J.M(J.Get(G_106, N.ui, ref S[273]), N.hint, ref S[274], string.Concat("Horn ", J.S(n_107), " of 3. Sound them all quickly."), 3d);
return default(Val);
}
_ = J.Set(self, N.surge, ref S[275], SURGE_SECS_18);
{ Arr t22 = J.It(J.Get(self, N.horns, ref S[276])); for (int it22 = 0; it22 < t22.n; it22++) { Val q_109 = t22.a[it22];
{ _ = J.Set(q_109, N.t, ref S[277], (-99d));
} } }
_ = M_audio.sfx_20((Val)("splash"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(J.Get(G_106, N.ui, ref S[278]), N.banner, ref S[279], "the horns answer", "The great tide", "The shaft floods to the top");
return default(Val);
}
public static Val Grotto_23_gust(Val self, Val pl_110, Val f_111) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[280]), N.level, ref S[281]), (Val)("tide"))) { return default(Val);
}
{ Arr t23 = J.It((Val)J.A0().Add(J.Get(self, N.conch, ref S[282])).AddAll(J.Get(self, N.horns, ref S[283]))); for (int it23 = 0; it23 < t23.n; it23++) { Val h_112 = t23.a[it23];
{ double dx_113 = (J.Xn(J.Get(h_112, N.p, ref S[284]), ref S[285]) - J.Xn(J.Get(pl_110, N.pos, ref S[286]), ref S[287]));
double dz_114 = (J.Zn(J.Get(h_112, N.p, ref S[288]), ref S[289]) - J.Zn(J.Get(pl_110, N.pos, ref S[290]), ref S[291]));
double d_115 = Lib.Hypot(dx_113, dz_114);
if ((((d_115 < 10d) && (Math.Abs((J.Yn(J.Get(h_112, N.p, ref S[296]), ref S[297]) - J.Yn(J.Get(pl_110, N.pos, ref S[298]), ref S[299]))) < 3.5d)) && ((d_115 < 2.5d) || ((((dx_113 * J.Xn(f_111, ref S[302])) + (dz_114 * J.Zn(f_111, ref S[303]))) / d_115) > 0.6d)))) { _ = J.M(self, N.blow, ref S[304], h_112);
}
} } }
return default(Val);
}
public static Val Grotto_23_fireAt(Val self) { return (Val)(false);
}
public static Val Grotto_23_waterAt(Val self) { return (Val)(false);
}
public static Val Grotto_23_solidHit(Val self) { return (Val)(false);
}
public static Val Grotto_23_targets(Val self, Val consider_116, Val wantFire_117, Val wantWater_118) { Val G_119 = J.Get(self, N.G, ref S[305]);
if (((!J.Eq(J.Get(G_119, N.level, ref S[306]), (Val)("tide")) || J.T(wantFire_117)) || J.T(wantWater_118))) { return default(Val);
}
Val p_120 = J.Get(J.Get(G_119, N.player, ref S[307]), N.pos, ref S[308]);
{ Arr t24 = J.It((Val)J.A0().Add(J.Get(self, N.conch, ref S[309])).AddAll(J.Get(self, N.horns, ref S[310]))); for (int it24 = 0; it24 < t24.n; it24++) { Val h_121 = t24.a[it24];
{ if (((Math.Abs((J.Yn(J.Get(h_121, N.p, ref S[314]), ref S[315]) - J.Yn(p_120, ref S[316]))) < 3.5d) && (J.N(J.M(J.Get(h_121, N.p, ref S[319]), N.distanceTo, ref S[320], p_120)) < 10d))) { _ = J.C(consider_116, J.M(J.M(J.Get(h_121, N.p, ref S[321]), N.clone, ref S[322]), N.setY, ref S[323], (J.Yn(J.Get(h_121, N.p, ref S[324]), ref S[325]) + 1.2d)), 0.3d);
}
} } }
return default(Val);
}
public static Val Grotto_23_interact(Val self, Val pl_122) { Val G_123 = J.Get(self, N.G, ref S[326]);
if ((!J.Eq(J.Get(G_123, N.level, ref S[327]), (Val)("tide")) || J.T(J.Get(J.Get(J.Get(G_123, N.state, ref S[328]), N.grotto, ref S[329]), N.done, ref S[330])))) { return Val.Null;
}
Val c_124 = J.Get(J.Get(self, N.chest, ref S[331]), N.position, ref S[332]);
if (((Lib.Hypot((J.Xn(pl_122, ref S[337]) - J.Xn(c_124, ref S[338])), (J.Zn(pl_122, ref S[339]) - J.Zn(c_124, ref S[340]))) > 2.6d) || (Math.Abs((J.Yn(pl_122, ref S[343]) - J.Yn(c_124, ref S[344]))) > 2d))) { return Val.Null;
}
if (J.T(J.M(J.Get(self, N.guards, ref S[345]), N.some, ref S[346], J.F1((_21, g_125) => (Val)(!J.T(J.Get(g_125, N.dead, ref S[347]))))))) { return J.O(L8, "The chest is sealed while the garrison stands", J.F0((_22) => { return default(Val);
}));
}
return J.O(L8, "<span class=\"btn x\">X</span> Open the chest", J.F0((_23) => J.M(self, N.openChest, ref S[348])));
}
public static Val Grotto_23_update(Val self, Val dt_126) { Val G_127 = J.Get(self, N.G, ref S[349]);
if (!J.Eq(J.Get(G_127, N.level, ref S[350]), (Val)("tide"))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[352], J.Add(J.Get(self, N.t, ref S[351]), dt_126));
Val p_128 = J.Get(J.Get(G_127, N.player, ref S[353]), N.pos, ref S[354]);
Val S_129 = J.Get(J.Get(G_127, N.state, ref S[355]), N.grotto, ref S[356]);
double y0_130 = J.Gn(self, N.y0, ref S[357]);
bool near_131 = (Lib.Hypot((J.Xn(p_128, ref S[364]) - J.Xn(J.Get(self, N.C, ref S[365]), ref S[366])), (J.Zn(p_128, ref S[367]) - J.Zn(J.Get(self, N.C, ref S[368]), ref S[369]))) < 13d);
if (((!J.T(J.Get(S_129, N.seen, ref S[370])) && near_131) && (J.Yn(p_128, ref S[372]) > (y0_130 - 1d)))) { _ = J.Set(S_129, N.seen, ref S[373], 1d);
_ = J.M(J.Get(G_127, N.ui, ref S[374]), N.banner, ref S[375], "east of Tidewell", "The Sunken Grotto", "Call the tide up the shaft");
_ = J.M(G_127, N.hintOnce, ref S[376], "grotto-in", "The shaft rises with the tide. Gust the conch to call it now.", 9d);
_ = J.M(G_127, N.save, ref S[377]);
}
if ((J.N(J.Get(self, N.call, ref S[379])) > 0d)) { _ = J.Set(self, N.call, ref S[381], (J.N(J.Get(self, N.call, ref S[380])) - J.N(dt_126)));
_ = J.Set(self, N.callT, ref S[383], J.Add(J.Get(self, N.callT, ref S[382]), dt_126));
}
if ((J.Gn(self, N.surge, ref S[385]) > 0d)) { _ = J.Set(self, N.surge, ref S[387], (J.Gn(self, N.surge, ref S[386]) - J.N(dt_126)));
if ((J.Gn(self, N.surge, ref S[389]) <= 0d)) { _ = M_audio.sfx_20((Val)("splash"), default(Val));
}
}
Val want_132 = ((J.Gn(self, N.surge, ref S[391]) > 0d) ? (Val)((J.N(J.Add((Val)(y0_130), J.At(FLOOR_16, 2d))) - 0.1d)) : (((J.N(J.Get(self, N.call, ref S[393])) > 0d) && (J.N(J.Get(self, N.callT, ref S[395])) > 3d)) ? J.Add(J.Add((Val)(y0_130), J.At(FLOOR_16, 1d)), (Val)(0.4d)) : (Val)((y0_130 - 0.6d))));
double step_133 = (Lib.Sign((J.N(want_132) - J.Gn(self, N.wy, ref S[396]))) * Lib.Min(Math.Abs((J.N(want_132) - J.Gn(self, N.wy, ref S[397]))), (J.N(dt_126) * ((J.N(want_132) > J.Gn(self, N.wy, ref S[399])) ? 2.6d : 2.2d))));
_ = J.Set(self, N.wy, ref S[401], (J.Gn(self, N.wy, ref S[400]) + step_133));
_ = J.Set(J.Get(J.Get(self, N.water, ref S[405]), N.position, ref S[406]), N.y, ref S[407], J.Get(self, N.wy, ref S[404]));
_ = J.Set(J.Get(J.Get(self, N.raft, ref S[412]), N.position, ref S[413]), N.y, ref S[414], ((J.Gn(self, N.wy, ref S[410]) + 0.1d) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[411])) * 1.7d)) * 0.05d)));
_ = J.Set(J.Get(self, N.raftP, ref S[417]), N.top, ref S[418], (J.Gn(self, N.wy, ref S[416]) + 0.5d));
_ = J.Set(J.Get(self, N.raftP, ref S[421]), N.bottom, ref S[422], (J.Gn(self, N.wy, ref S[420]) + 0.1d));
_ = J.Set(J.Get(self, N.raftP, ref S[424]), N.vy, ref S[425], (step_133 / Lib.Max(J.N(dt_126), 0.0001d)));
{ Arr t30 = J.It((Val)J.A0().Add(J.Get(self, N.conch, ref S[426])).AddAll(J.Get(self, N.horns, ref S[427]))); for (int it30 = 0; it30 < t30.n; it30++) { Val h_134 = t30.a[it30];
{ _ = J.M(J.Get(J.Get(h_134, N.gl, ref S[428]), N.scale, ref S[429]), N.setScalar, ref S[430], (J.Eq(h_134, J.Get(self, N.conch, ref S[431])) ? ((J.N(J.Get(self, N.call, ref S[433])) > 0d) ? 3d : 0.01d) : ((((J.N(J.Get(self, N.t, ref S[436])) - J.N(J.Get(h_134, N.t, ref S[437]))) < HORN_WINDOW_19) || (J.Gn(self, N.surge, ref S[439]) > 0d)) ? 3d : 0.01d)));
} } }
if (((!J.T(J.Get(S_129, N.done, ref S[440])) && (Lib.Hypot((J.Xn(p_128, ref S[447]) - J.Xn(J.Get(self, N.topAt, ref S[448]), ref S[449])), (J.Zn(p_128, ref S[450]) - J.Zn(J.Get(self, N.topAt, ref S[451]), ref S[452]))) < 6.5d)) && (J.Yn(p_128, ref S[456]) > (J.Yn(J.Get(self, N.topAt, ref S[457]), ref S[458]) - 1d)))) { _ = J.M(self, N.spawnGuards, ref S[459]);
if (((J.T(J.Len(J.Get(self, N.guards, ref S[460]))) && J.T(J.M(J.Get(self, N.guards, ref S[461]), N.every, ref S[462], J.F1((_25, g_135) => J.Get(g_135, N.dead, ref S[463]))))) && !J.T(J.Get(self, N.cleared, ref S[464])))) { _ = J.Set(self, N.cleared, ref S[465], true);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_127, N.ui, ref S[466]), N.banner, ref S[467], "the garrison falls", "The chest opens to you", "");
}
}
if (((((J.Yn(p_128, ref S[471]) < (J.Yn(J.Get(self, N.topAt, ref S[472]), ref S[473]) - 6d)) && J.T(J.Len(J.Get(self, N.guards, ref S[474])))) && !J.T(J.Get(S_129, N.done, ref S[475]))) && J.T(J.M(J.Get(self, N.guards, ref S[476]), N.some, ref S[477], J.F1((_26, g_136) => (Val)(!J.T(J.Get(g_136, N.dead, ref S[478])))))))) { { Arr t31 = J.It(J.Get(self, N.guards, ref S[479])); for (int it31 = 0; it31 < t31.n; it31++) { Val g_137 = t31.a[it31];
{ _ = J.Set(g_137, N.dead, ref S[480], true);
_ = J.Set(J.Get(g_137, N.obj, ref S[482]), N.visible, ref S[483], false);
} } }
_ = J.Set(self, N.guards, ref S[484], J.A());
}
_ = J.M(J.Get(J.Get(self, N.glow, ref S[485]), N.scale, ref S[486]), N.setScalar, ref S[487], ((!J.T(J.Get(S_129, N.done, ref S[488])) && J.T(J.Get(self, N.cleared, ref S[489]))) ? (4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[490])) * 3d)) * 0.5d)) : 0.01d));
return default(Val);
}
public static Val steppingStones_22(Val G_24, Val home_25, Val C_26, Val R_27, double y0_28, Val lv_29, Val mat_30) { Val dir_31 = J.M((Val)new Three.Vector3((J.Xn(C_26, ref S[491]) - J.Gn(home_25, N.cx, ref S[492])), 0d, (J.Zn(C_26, ref S[493]) - J.N(J.Get(home_25, N.cz, ref S[494])))), N.normalize, ref S[495]);
double reach_32 = 0d;
{ double d_36 = 20d;
for (; (d_36 < ((J.N(J.Get(home_25, N.R, ref S[498])) * J.N((J.T(out Val t34, J.Get(home_25, N.S, ref S[499])) ? t34 : (Val)(1d)))) + 4d)); _ = (d_36 += 0.5d)) { { Val q_37 = J.M((Val)new Three.Vector3(J.Get(home_25, N.cx, ref S[500]), 0d, J.Get(home_25, N.cz, ref S[501])), N.addScaledVector, ref S[502], dir_31, d_36);
if ((M_world.groundAt_145(J.Xn(q_37, ref S[507]), J.Zn(q_37, ref S[508]), (J.Gn(home_25, N.cy, ref S[509]) + 14d)) > (J.Gn(home_25, N.cy, ref S[510]) - 2.5d))) { _ = (reach_32 = d_36);
}
} } }
Val a_33 = J.M((Val)new Three.Vector3(J.Get(home_25, N.cx, ref S[511]), 0d, J.Get(home_25, N.cz, ref S[512])), N.addScaledVector, ref S[513], dir_31, (reach_32 - 1.5d));
Val b_34 = J.M(J.M(C_26, N.clone, ref S[514]), N.addScaledVector, ref S[515], dir_31, ((-J.N(R_27)) + 1.5d));
_ = J.Set(a_33, N.y, ref S[519], M_world.groundAt_145(J.Xn(a_33, ref S[516]), J.Zn(a_33, ref S[517]), (J.Gn(home_25, N.cy, ref S[518]) + 14d)));
if (!Lib.isFinite(J.Y(a_33, ref S[520]))) { _ = J.Set(a_33, N.y, ref S[522], J.Get(home_25, N.cy, ref S[521]));
}
double ns_35 = Math.Ceiling((Lib.Hypot((J.Xn(b_34, ref S[523]) - J.Xn(a_33, ref S[524])), (J.Zn(b_34, ref S[525]) - J.Zn(a_33, ref S[526]))) / 2.9d));
{ double k_38 = 1d;
for (; (k_38 < ns_35); k_38++) { { Val p_39 = J.M(J.M(a_33, N.clone, ref S[527]), N.lerp, ref S[528], b_34, (k_38 / ns_35));
_ = J.Set(p_39, N.y, ref S[531], ((J.Yn(a_33, ref S[529]) + (((y0_28 - J.Yn(a_33, ref S[530])) * k_38) / ns_35)) + 0.2d));
Val m_40 = J.C(lv_29, (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.6d, 1.2d, 1.4d, 7d), mat_30));
_ = J.M(J.M(J.Get(m_40, N.position, ref S[532]), N.copy, ref S[533], p_39), N.setY, ref S[534], (J.Yn(p_39, ref S[535]) - 0.7d));
_ = J.M(J.Get(G_24, N.platforms, ref S[536]), N.push, ref S[537], J.O(L2, J.X(p_39, ref S[538]), J.Z(p_39, ref S[539]), 1.6d, J.Y(p_39, ref S[540]), (J.Yn(p_39, ref S[541]) - 0.4d), true));
} } }
return J.O(L9, a_33, dir_31);
}
}
}
