// Written by unity/tools/translate from src/dungeon.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_dungeon {
static readonly Site[] S = new Site[327];
static readonly Lit L0 = new Lit(N.color, N.flatShading);
static readonly Lit L1 = new Lit(N.color);
static readonly Lit L2 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.color, N.emissive);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom);
static readonly Lit L6 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L7 = new Lit(N.html, N.act);
public static readonly Cls Dungeon_16 = new Cls("Dungeon");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_levels.Init();
M_grotto.Init();
Main();
}
static Val Main() { Val self = default(Val);
Dungeon_16.Setup(default(Val));
Dungeon_16.ctor = (Fn)J.F2(Dungeon_16_ctor).o;
Dungeon_16.Getter(N.S, J.F0(Dungeon_16_get_S));
Dungeon_16.Method(N.here, J.F0(Dungeon_16_here));
Dungeon_16.Method(N.floor, J.F4(Dungeon_16_floor));
Dungeon_16.Method(N.columns, J.F5(Dungeon_16_columns));
Dungeon_16.Method(N.beam, J.F2(Dungeon_16_beam));
Dungeon_16.Method(N.makeChest, J.F3(Dungeon_16_makeChest));
Dungeon_16.Method(N.restore, J.F0(Dungeon_16_restore));
Dungeon_16.Method(N.prize, J.F0(Dungeon_16_prize));
Dungeon_16.Method(N.openChest, J.F1(Dungeon_16_openChest));
Dungeon_16.Method(N.spawnGuards, J.F0(Dungeon_16_spawnGuards));
Dungeon_16.Method(N.interact, J.F1(Dungeon_16_interact));
Dungeon_16.Method(N.fireAt, J.F0(Dungeon_16_fireAt));
Dungeon_16.Method(N.waterAt, J.F0(Dungeon_16_waterAt));
Dungeon_16.Method(N.gust, J.F0(Dungeon_16_gust));
Dungeon_16.Method(N.solidHit, J.F0(Dungeon_16_solidHit));
Dungeon_16.Method(N.targets, J.F0(Dungeon_16_targets));
Dungeon_16.Method(N.update, J.F1(Dungeon_16_update));
return default(Val);
}
public static Val Dungeon_16_ctor(Val self, Val G_17, Val o_18) { Val s_19 = default(Val);
_ = J.Set(self, N.G, ref S[0], G_17);
_ = J.Set(self, N.o, ref S[1], o_18);
_ = J.Set(self, N.key, ref S[3], J.Get(o_18, N.key, ref S[2]));
_ = J.SetK(J.Get(G_17, N.state, ref S[8]), J.Get(o_18, N.key, ref S[5]), (J.T(out Val t2, J.GetK(J.Get(G_17, N.state, ref S[6]), J.Get(o_18, N.key, ref S[7]))) ? t2 : (Val)J.O0()));
s_19 = J.Get(G_17, N.scene, ref S[9]);
Val I_20 = J.M(M_world.ISLANDS_128, N.find, ref S[10], J.F1((_2, i_23) => (Val)(J.Eq(J.Get(i_23, N.id, ref S[11]), J.Get(o_18, N.isle, ref S[12])))));
Val C_21 = J.Set(self, N.C, ref S[15], (Val)new Three.Vector3(J.Get(I_20, N.cx, ref S[13]), 0d, J.Get(I_20, N.cz, ref S[14])));
_ = J.Set(C_21, N.y, ref S[19], M_world.groundAt_145(J.Xn(C_21, ref S[16]), J.Zn(C_21, ref S[17]), (J.Gn(I_20, N.cy, ref S[18]) + 10d)));
_ = J.Set(self, N.y0, ref S[21], J.Y(C_21, ref S[20]));
_ = J.Set(self, N.lv, ref S[27], J.F1((_3, x_24) => { _ = J.Set(J.Get(x_24, N.userData, ref S[24]), N.level, ref S[25], J.Get(o_18, N.level, ref S[23]));
_ = J.M(s_19, N.add, ref S[26], x_24);
return x_24;
}));
_ = J.Set(self, N.stoneM, ref S[29], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, (J.NN(out Val t4, J.Get(o_18, N.stone, ref S[28])) ? t4 : (Val)(8026762d)), true))));
Val r_22 = M_grotto.steppingStones_22(G_17, J.M(M_world.ISLANDS_128, N.find, ref S[30], J.F1((_4, i_25) => (Val)(J.Eq(J.Get(i_25, N.id, ref S[31]), J.Get(o_18, N.home, ref S[32]))))), C_21, J.Get(I_20, N.R, ref S[33]), J.Gn(self, N.y0, ref S[34]), J.Get(self, N.lv, ref S[35]), J.Get(self, N.stoneM, ref S[36]));
_ = J.Set(self, N.from, ref S[38], J.Get(r_22, N.from, ref S[37]));
_ = J.Set(self, N.dir, ref S[40], J.Get(r_22, N.dir, ref S[39]));
_ = J.Set(self, N.side, ref S[45], (Val)new Three.Vector3((-J.Zn(J.Get(r_22, N.dir, ref S[41]), ref S[42])), 0d, J.X(J.Get(r_22, N.dir, ref S[43]), ref S[44])));
_ = J.Set(self, N.guards, ref S[46], J.A());
_ = J.Set(self, N.t, ref S[47], 0d);
_ = J.Set(self, N.cleared, ref S[48], false);
_ = J.M(J.Get(G_17, N.missions, ref S[49]), N.extra, ref S[50], J.Get(o_18, N.world, ref S[51]), J.Get(o_18, N.key, ref S[52]), J.Get(o_18, N.mission, ref S[53]), J.F0((_5) => (Val)(!!J.T(J.Get(J.GetK(J.Get(G_17, N.state, ref S[54]), J.Get(o_18, N.key, ref S[55])), N.seen, ref S[56])))));
return default(Val);
}
public static Val Dungeon_16_get_S(Val self) { return J.GetK(J.Get(J.Get(self, N.G, ref S[57]), N.state, ref S[58]), J.Get(self, N.key, ref S[59]));
}
public static Val Dungeon_16_here(Val self) { return (Val)(J.Eq(J.Get(J.Get(self, N.G, ref S[60]), N.level, ref S[61]), J.Get(J.Get(self, N.o, ref S[62]), N.level, ref S[63])));
}
public static Val Dungeon_16_floor(Val self, Val at_26, Val y_27, Val r_28, Val p8_3) { Val rim_29 = J.Def(p8_3) ? p8_3 : (Val)(16777215d);
Val g_30 = J.M(self, N.lv, ref S[64], (Val)new Three.Group());
_ = J.M(J.Get(g_30, N.position, ref S[65]), N.set, ref S[66], J.X(at_26, ref S[67]), y_27, J.Z(at_26, ref S[68]));
Val d_31 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(r_28, (J.N(r_28) * 0.88d), 1.2d, 24d), J.Get(self, N.stoneM, ref S[69]));
_ = J.Set(J.Get(d_31, N.position, ref S[71]), N.y, ref S[72], (-0.6d));
_ = J.Set(d_31, N.castShadow, ref S[74], J.Set(d_31, N.receiveShadow, ref S[73], true));
_ = J.M(g_30, N.add, ref S[75], d_31);
Val t_32 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(r_28, 0.22d, 5d, 32d), (Val)new Three.MeshBasicMaterial(J.O(L1, rim_29)));
_ = J.Set(J.Get(t_32, N.rotation, ref S[77]), N.x, ref S[78], (Math.PI / 2d));
_ = J.M(g_30, N.add, ref S[79], t_32);
Val p_33 = J.O(L2, J.X(at_26, ref S[80]), J.Z(at_26, ref S[81]), r_28, y_27, (J.N(y_27) - 0.4d), true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[82]), N.platforms, ref S[83]), N.push, ref S[84], p_33);
return p_33;
}
public static Val Dungeon_16_columns(Val self, Val at_34, Val n_35, Val r_36, Val h_37, Val p9_4) { Val phase_38 = J.Def(p9_4) ? p9_4 : (Val)(0.4d);
{ double k_39 = 0d;
for (; (k_39 < J.N(n_35)); k_39++) { { Val an_40 = J.Add((Val)(((k_39 / J.N(n_35)) * 6.283d)), phase_38);
double x_41 = (J.Xn(at_34, ref S[85]) + (Lib.Cos(J.N(an_40)) * J.N(r_36)));
double z_42 = (J.Zn(at_34, ref S[86]) + (Lib.Sin(J.N(an_40)) * J.N(r_36)));
Val c_43 = J.M(self, N.lv, ref S[87], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.8d, 1d, J.Add(h_37, (Val)(2d)), 6d), J.Get(self, N.stoneM, ref S[88])));
_ = J.M(J.Get(c_43, N.position, ref S[89]), N.set, ref S[90], x_41, (J.Gn(self, N.y0, ref S[91]) + (J.N(h_37) / 2d)), z_42);
_ = J.M(M_world.colliders_155, N.push, ref S[92], J.O(L3, x_41, z_42, 1d, J.Add(J.Add(J.Get(self, N.y0, ref S[93]), h_37), (Val)(1d))));
} } }
return default(Val);
}
public static Val Dungeon_16_beam(Val self, Val at_44, Val color_45) { Val b_46 = M_fx.lightBeam_29(color_45, 30d, 1.2d);
_ = J.M(J.Get(b_46, N.position, ref S[94]), N.copy, ref S[95], at_44);
_ = J.Set(J.Get(b_46, N.userData, ref S[99]), N.level, ref S[100], J.Get(J.Get(self, N.o, ref S[97]), N.level, ref S[98]));
_ = J.M(J.Get(J.Get(self, N.G, ref S[101]), N.scene, ref S[102]), N.add, ref S[103], b_46);
return default(Val);
}
public static Val Dungeon_16_makeChest(Val self, Val at_47, Val wood_48, Val band_49) { _ = J.Set(self, N.top, ref S[105], J.M(at_47, N.clone, ref S[104]));
Val c_50 = J.Set(self, N.chest, ref S[107], J.M(self, N.lv, ref S[106], (Val)new Three.Group()));
_ = J.M(J.Get(c_50, N.position, ref S[108]), N.copy, ref S[109], at_47);
Val wm_51 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, wood_48, true)));
Val bm_52 = (Val)new Three.MeshLambertMaterial(J.O(L4, band_49, J.M((Val)new Three.Color(band_49), N.multiplyScalar, ref S[110], 0.2d)));
Val box_53 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 1d, 1.2d), wm_51);
_ = J.Set(J.Get(box_53, N.position, ref S[112]), N.y, ref S[113], 0.5d);
_ = J.M(c_50, N.add, ref S[114], box_53);
_ = J.Set(self, N.lid, ref S[115], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.lid, ref S[116]), N.position, ref S[117]), N.set, ref S[118], 0d, 1d, (-0.6d));
_ = J.M(c_50, N.add, ref S[119], J.Get(self, N.lid, ref S[120]));
Val lid_54 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.8d, 0.4d, 1.2d), wm_51);
_ = J.M(J.Get(lid_54, N.position, ref S[121]), N.set, ref S[122], 0d, 0.2d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[123]), N.add, ref S[124], lid_54);
Val bd_55 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.86d, 0.12d, 1.26d), bm_52);
_ = J.M(J.Get(bd_55, N.position, ref S[125]), N.set, ref S[126], 0d, 0.42d, 0.6d);
_ = J.M(J.Get(self, N.lid, ref S[127]), N.add, ref S[128], bd_55);
_ = J.Set(self, N.glow, ref S[129], M_fx.glowSprite_24(band_49, 0.01d, 0.8d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[132]), N.position, ref S[133]), N.y, ref S[134], 1.4d);
_ = J.M(c_50, N.add, ref S[135], J.Get(self, N.glow, ref S[136]));
_ = J.M(M_world.colliders_155, N.push, ref S[137], J.O(L5, J.X(at_47, ref S[138]), J.Z(at_47, ref S[139]), 1.1d, (J.Yn(at_47, ref S[140]) + 1.2d), (J.Yn(at_47, ref S[141]) - 1d)));
return default(Val);
}
public static Val Dungeon_16_restore(Val self) { if (J.T(J.Get(J.Get(self, N.S, ref S[142]), N.done, ref S[143]))) { _ = J.M(self, N.openChest, ref S[144], true);
}
if (J.NN(out Val t10, J.Get(self, N.restoreMore, ref S[145]))) { _ = J.CS(t10, self); }
return default(Val);
}
public static Val Dungeon_16_prize(Val self) { return default(Val);
}
public static Val Dungeon_16_openChest(Val self, Val quiet_56) { Val G_57 = default(Val);
G_57 = J.Get(self, N.G, ref S[146]);
bool first_58 = !J.T(J.Get(J.Get(self, N.S, ref S[147]), N.done, ref S[148]));
_ = J.Set(J.Get(self, N.S, ref S[150]), N.done, ref S[151], 1d);
_ = J.Set(J.Get(J.Get(self, N.lid, ref S[154]), N.rotation, ref S[155]), N.x, ref S[156], (-1.8d));
if (J.T(quiet_56)) { if (J.NN(out Val t13, J.Get(G_57, N.applyUpgrades, ref S[157]))) { _ = J.CS(t13, G_57); }
return default(Val);
}
if (first_58) { _ = J.M(self, N.prize, ref S[158]);
}
if (J.NN(out Val t14, J.Get(G_57, N.applyUpgrades, ref S[159]))) { _ = J.CS(t14, G_57); }
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = M_input.rumble_8(1d, 1d, 600d);
Val P_59 = J.Get(J.Get(self, N.o, ref S[160]), N.prize, ref S[161]);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.chest, ref S[162]), N.position, ref S[163]), N.clone, ref S[164]), N.setY, ref S[165], (J.Yn(J.Get(J.Get(self, N.chest, ref S[166]), N.position, ref S[167]), ref S[168]) + 1.5d)), J.O(L6, 120d, J.Get(P_59, N.color, ref S[169]), 9d, 1.4d, 0.6d, 4d));
if (J.NN(out Val t15, J.Get(G_57, N.celebrate, ref S[170]))) { _ = J.CS(t15, G_57, string.Concat("from the ", J.S(J.Get(J.Get(self, N.o, ref S[171]), N.@short, ref S[172])), " chest"), J.Get(P_59, N.name, ref S[173]), J.Get(P_59, N.desc, ref S[174])); }
_ = Lib.setTimeout(J.F0((_15) => J.M(J.Get(G_57, N.missions, ref S[175]), N.win, ref S[176], J.Get(J.Get(self, N.o, ref S[177]), N.world, ref S[178]), J.Get(self, N.key, ref S[179]), J.M(J.M(J.Get(J.Get(self, N.chest, ref S[180]), N.position, ref S[181]), N.clone, ref S[182]), N.add, ref S[183], (Val)new Three.Vector3(0d, 0d, 2.5d)))), 10d);
_ = J.M(G_57, N.save, ref S[184]);
return default(Val);
}
public static Val Dungeon_16_spawnGuards(Val self) { Val G_60 = default(Val);
Val T_61 = default(Val);
Val s_62 = default(Val);
G_60 = J.Get(self, N.G, ref S[185]);
T_61 = J.Get(self, N.top, ref S[186]);
s_62 = J.Get(G_60, N.scene, ref S[187]);
if (J.T(J.Len(J.Get(self, N.guards, ref S[188])))) { return default(Val);
}
Val mk_63(Val Cls_64, double an_65, double r_66, double up_67) { Val p_68 = (Val)new Three.Vector3((J.Xn(T_61, ref S[189]) + (Lib.Cos(an_65) * r_66)), (J.Yn(T_61, ref S[190]) + up_67), (J.Zn(T_61, ref S[191]) + (Lib.Sin(an_65) * r_66)));
Val g_69 = J.New(Cls_64, p_68, s_62, J.Get(J.Get(self, N.o, ref S[192]), N.level, ref S[193]));
_ = J.Set(J.Get(J.Get(g_69, N.obj, ref S[198]), N.userData, ref S[199]), N.level, ref S[200], J.Get(J.Get(self, N.o, ref S[196]), N.level, ref S[197]));
_ = M_levels.placeNew_13(J.Get(g_69, N.obj, ref S[201]));
_ = J.Set(g_69, N.fearless, ref S[202], true);
_ = J.M(J.Get(G_60, N.gloomlings, ref S[203]), N.push, ref S[204], g_69);
return g_69;
}
_ = J.Set(self, N.guards, ref S[205], J.A(mk_63((Val)M_entities.Gloomshell_78, 0.4d, 3.8d, 0d), mk_63((Val)M_entities.Gloomshell_78, 3.3d, 3.8d, 0d), mk_63((Val)M_entities.Gloomling_69, 1.8d, 4.5d, 0d), mk_63((Val)M_entities.Gloomling_69, 4.9d, 4.5d, 0d), mk_63((Val)M_entities.Gloomwing_81, 1d, 5d, 3d), mk_63((Val)M_entities.Gloomwing_81, 4.2d, 5d, 3d)));
_ = J.M(J.Get(G_60, N.ui, ref S[206]), N.banner, ref S[207], string.Concat("the top of the ", J.S(J.Get(J.Get(self, N.o, ref S[208]), N.@short, ref S[209]))), "The garrison", "Clear them all");
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
return default(Val);
}
public static Val Dungeon_16_interact(Val self, Val pl_70) { if (((!J.T(J.M(self, N.here, ref S[210])) || J.T(J.Get(J.Get(self, N.S, ref S[211]), N.done, ref S[212]))) || !J.T(J.Get(self, N.chest, ref S[213])))) { return Val.Null;
}
Val c_71 = J.Get(J.Get(self, N.chest, ref S[214]), N.position, ref S[215]);
if (((Lib.Hypot((J.Xn(pl_70, ref S[220]) - J.Xn(c_71, ref S[221])), (J.Zn(pl_70, ref S[222]) - J.Zn(c_71, ref S[223]))) > 2.6d) || (Math.Abs((J.Yn(pl_70, ref S[226]) - J.Yn(c_71, ref S[227]))) > 2d))) { return Val.Null;
}
if (J.T(J.M(J.Get(self, N.guards, ref S[228]), N.some, ref S[229], J.F1((_19, g_72) => (Val)(!J.T(J.Get(g_72, N.dead, ref S[230]))))))) { return J.O(L7, "The chest is sealed while the garrison stands", J.F0((_20) => { return default(Val);
}));
}
return J.O(L7, "<span class=\"btn x\">X</span> Open the chest", J.F0((_21) => J.M(self, N.openChest, ref S[231])));
}
public static Val Dungeon_16_fireAt(Val self) { return (Val)(false);
}
public static Val Dungeon_16_waterAt(Val self) { return (Val)(false);
}
public static Val Dungeon_16_gust(Val self) { return default(Val);
}
public static Val Dungeon_16_solidHit(Val self) { return (Val)(false);
}
public static Val Dungeon_16_targets(Val self) { return default(Val);
}
public static Val Dungeon_16_update(Val self, Val dt_73) { Val G_74 = J.Get(self, N.G, ref S[232]);
if (!J.T(J.M(self, N.here, ref S[233]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[235], J.Add(J.Get(self, N.t, ref S[234]), dt_73));
Val p_75 = J.Get(J.Get(G_74, N.player, ref S[236]), N.pos, ref S[237]);
Val S_76 = J.Get(self, N.S, ref S[238]);
bool near_77 = (Lib.Hypot((J.Xn(p_75, ref S[245]) - J.Xn(J.Get(self, N.C, ref S[246]), ref S[247])), (J.Zn(p_75, ref S[248]) - J.Zn(J.Get(self, N.C, ref S[249]), ref S[250]))) < 14d);
if (((!J.T(J.Get(S_76, N.seen, ref S[251])) && near_77) && (J.Yn(p_75, ref S[254]) > (J.Gn(self, N.y0, ref S[255]) - 1d)))) { _ = J.Set(S_76, N.seen, ref S[256], 1d);
_ = J.M(J.Get(G_74, N.ui, ref S[257]), N.banner, ref S[258], J.Get(J.Get(self, N.o, ref S[259]), N.where, ref S[260]), J.Get(J.Get(self, N.o, ref S[261]), N.title, ref S[262]), J.Get(J.Get(self, N.o, ref S[263]), N.tagline, ref S[264]));
if (J.T(J.Get(J.Get(self, N.o, ref S[265]), N.hint, ref S[266]))) { _ = J.M(G_74, N.hintOnce, ref S[267], (J.S(J.Get(self, N.key, ref S[268])) + "-in"), J.Get(J.Get(self, N.o, ref S[269]), N.hint, ref S[270]), 9d);
}
_ = J.M(G_74, N.save, ref S[271]);
}
if ((((J.T(J.Get(self, N.top, ref S[272])) && !J.T(J.Get(S_76, N.done, ref S[273]))) && (Lib.Hypot((J.Xn(p_75, ref S[280]) - J.Xn(J.Get(self, N.top, ref S[281]), ref S[282])), (J.Zn(p_75, ref S[283]) - J.Zn(J.Get(self, N.top, ref S[284]), ref S[285]))) < 9d)) && (J.Yn(p_75, ref S[289]) > (J.Yn(J.Get(self, N.top, ref S[290]), ref S[291]) - 1d)))) { _ = J.M(self, N.spawnGuards, ref S[292]);
if (((J.T(J.Len(J.Get(self, N.guards, ref S[293]))) && J.T(J.M(J.Get(self, N.guards, ref S[294]), N.every, ref S[295], J.F1((_28, g_78) => J.Get(g_78, N.dead, ref S[296]))))) && !J.T(J.Get(self, N.cleared, ref S[297])))) { _ = J.Set(self, N.cleared, ref S[298], true);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_74, N.ui, ref S[299]), N.banner, ref S[300], "the garrison falls", "The chest opens to you", "");
}
}
if (((((J.T(J.Get(self, N.top, ref S[301])) && (J.Yn(p_75, ref S[305]) < (J.Yn(J.Get(self, N.top, ref S[306]), ref S[307]) - 6d))) && J.T(J.Len(J.Get(self, N.guards, ref S[308])))) && !J.T(J.Get(S_76, N.done, ref S[309]))) && J.T(J.M(J.Get(self, N.guards, ref S[310]), N.some, ref S[311], J.F1((_29, g_79) => (Val)(!J.T(J.Get(g_79, N.dead, ref S[312])))))))) { { Arr t17 = J.It(J.Get(self, N.guards, ref S[313])); for (int it17 = 0; it17 < t17.n; it17++) { Val g_80 = t17.a[it17];
{ _ = J.Set(g_80, N.dead, ref S[314], true);
_ = J.Set(J.Get(g_80, N.obj, ref S[316]), N.visible, ref S[317], false);
} } }
_ = J.Set(self, N.guards, ref S[318], J.A());
}
if (J.T(J.Get(self, N.glow, ref S[319]))) { _ = J.M(J.Get(J.Get(self, N.glow, ref S[320]), N.scale, ref S[321]), N.setScalar, ref S[322], ((!J.T(J.Get(S_76, N.done, ref S[323])) && J.T(J.Get(self, N.cleared, ref S[324]))) ? (4d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[325])) * 3d)) * 0.5d)) : 0.01d));
}
if (J.NN(out Val t19, J.Get(self, N.tick, ref S[326]))) { _ = J.CS(t19, self, dt_73); }
return default(Val);
}
}
}
