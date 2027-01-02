// Written by unity/tools/translate from src/quests.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_quests {
static readonly Site[] S = new Site[1647];
static readonly Lit L0 = new Lit(N.color);
static readonly Lit L1 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L2 = new Lit(N.x, N.y, N.z);
static readonly Lit L3 = new Lit(N.color, N.life, N.size);
static readonly Lit L4 = new Lit(N.fire, N.wind, N.water, N.bowl);
static readonly Lit L5 = new Lit(N.col, N.hint);
static readonly Lit L6 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L7 = new Lit(N.color, N.side, N.flatShading);
static readonly Lit L8 = new Lit(N.color, N.flatShading);
static readonly Lit L9 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
static readonly Lit L10 = new Lit(N.color, N.life, N.size, N.drag);
static readonly Lit L11 = new Lit(N.color, N.emissive, N.roughness, N.flatShading);
static readonly Lit L12 = new Lit(N.color, N.emissive, N.flatShading);
static readonly Lit L13 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite);
static readonly Lit L14 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid, N.mesh);
static readonly Lit L15 = new Lit(N.x, N.z, N.r, N.top, N.@base, N.bottom, N.solid, N.mesh);
static readonly Lit L16 = new Lit(N.x, N.z, N.top, N.@base, N.bottom);
static readonly Lit L17 = new Lit(N.x, N.z, N.r, N.top, N.camOnly);
static readonly Lit L18 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L19 = new Lit(N.html, N.act);
public static Val v3_14;
public static double BLOSSOMS_PER_HEART_16;
public static readonly Cls Blossom_17 = new Cls("Blossom");
public static Val KIND_18;
public static readonly Cls Charge_19 = new Cls("Charge");
public static readonly Cls ChargeGroup_20 = new Cls("ChargeGroup");
public static readonly Cls Plate_21 = new Cls("Plate");
public static readonly Cls PlateSet_22 = new Cls("PlateSet");
public static readonly Cls GloomNest_23 = new Cls("GloomNest");
public static Val ringGeo_24;
public static readonly Cls RingRun_25 = new Cls("RingRun");
public static readonly Cls Summit_26 = new Cls("Summit");
public static readonly Cls Kindling_27 = new Cls("Kindling");
public static readonly Cls Sapling_28 = new Cls("Sapling");
public static readonly Cls Boulder_29 = new Cls("Boulder");
public static readonly Cls Quests_30 = new Cls("Quests");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_14 = default(Val); BLOSSOMS_PER_HEART_16 = default(double); KIND_18 = default(Val); ringGeo_24 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_entities.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_14 = (Val)new Three.Vector3();
BLOSSOMS_PER_HEART_16 = 4d;
Blossom_17.Setup(default(Val));
Blossom_17.ctor = (Fn)J.F4(Blossom_17_ctor).o;
Blossom_17.Method(N.show, J.F1(Blossom_17_show));
Blossom_17.Method(N.take, J.F0(Blossom_17_take));
Blossom_17.Method(N.update, J.F2(Blossom_17_update));
KIND_18 = J.O(L4, J.O(L5, 16752704d, "Light every torch before the first goes out. Wind blows them out, and so does water."), J.O(L5, 12580095d, "Pinwheels spin when the wind hits them, but not for long. Get them all turning together."), J.O(L5, 6990079d, "The basins drain slowly. Fill them all before the first runs dry."), J.O(L5, 16752704d, "Fire bowls burn out fast. Wind fans a lit bowl and carries its flame to the bowls downwind."));
Charge_19.Setup(default(Val));
Charge_19.ctor = (Fn)J.F4(Charge_19_ctor).o;
Charge_19.Method(N.fill, J.F1(Charge_19_fill));
Charge_19.Method(N.@out, J.F1(Charge_19_out));
Charge_19.Method(N.update, J.F2(Charge_19_update));
Charge_19.Getter(N.radius, J.F0(Charge_19_get_radius));
ChargeGroup_20.Setup(default(Val));
ChargeGroup_20.ctor = (Fn)J.F3(ChargeGroup_20_ctor).o;
ChargeGroup_20.Method(N.check, J.F1(ChargeGroup_20_check));
ChargeGroup_20.Method(N.solve, J.F2(ChargeGroup_20_solve));
Plate_21.Setup(default(Val));
Plate_21.ctor = (Fn)J.F2(Plate_21_ctor).o;
Plate_21.Method(N.pressed, J.F1(Plate_21_pressed));
Plate_21.Method(N.update, J.F3(Plate_21_update));
PlateSet_22.Setup(default(Val));
PlateSet_22.ctor = (Fn)J.F5(PlateSet_22_ctor).o;
PlateSet_22.Method(N.solve, J.F2(PlateSet_22_solve));
PlateSet_22.Method(N.update, J.F2(PlateSet_22_update));
GloomNest_23.Setup(default(Val));
GloomNest_23.ctor = (Fn)J.F4(GloomNest_23_ctor).o;
GloomNest_23.Method(N.damage, J.F2(GloomNest_23_damage));
GloomNest_23.Method(N.kill, J.F2(GloomNest_23_kill));
GloomNest_23.Method(N.update, J.F2(GloomNest_23_update));
ringGeo_24 = (Val)new Three.TorusGeometry(2.2d, 0.16d, 6d, 24d);
RingRun_25.Setup(default(Val));
RingRun_25.ctor = (Fn)J.F5(RingRun_25_ctor).o;
RingRun_25.Method(N.begin, J.F1(RingRun_25_begin));
RingRun_25.Method(N.show, J.F0(RingRun_25_show));
RingRun_25.Method(N.stop, J.F2(RingRun_25_stop));
RingRun_25.Method(N.update, J.F2(RingRun_25_update));
Summit_26.Setup(default(Val));
Summit_26.ctor = (Fn)J.F3(Summit_26_ctor).o;
Summit_26.Method(N.update, J.F2(Summit_26_update));
Kindling_27.Setup(default(Val));
Kindling_27.ctor = (Fn)J.F3(Kindling_27_ctor).o;
Kindling_27.Getter(N.lit, J.F0(Kindling_27_get_lit));
Kindling_27.Getter(N.radius, J.F0(Kindling_27_get_radius));
Kindling_27.Method(N.ignite, J.F1(Kindling_27_ignite));
Kindling_27.Method(N.douse, J.F0(Kindling_27_douse));
Kindling_27.Method(N.update, J.F2(Kindling_27_update));
Sapling_28.Setup(default(Val));
Sapling_28.ctor = (Fn)J.F4(Sapling_28_ctor).o;
Sapling_28.Getter(N.grown, J.F0(Sapling_28_get_grown));
Sapling_28.Method(N.set, J.F1(Sapling_28_set));
Sapling_28.Method(N.water, J.F1(Sapling_28_water));
Sapling_28.Method(N.wither, J.F0(Sapling_28_wither));
Sapling_28.Method(N.update, J.F1(Sapling_28_update));
Boulder_29.Setup(default(Val));
Boulder_29.ctor = (Fn)J.F4(Boulder_29_ctor).o;
Boulder_29.Method(N.push, J.F2(Boulder_29_push));
Boulder_29.Method(N.place, J.F0(Boulder_29_place));
Boulder_29.Method(N.update, J.F2(Boulder_29_update));
Quests_30.Setup(default(Val));
Quests_30.ctor = (Fn)J.F1(Quests_30_ctor).o;
Quests_30.Method(N.restore, J.F0(Quests_30_restore));
Quests_30.Method(N.solve, J.F2(Quests_30_solve));
Quests_30.Method(N.onBlossom, J.F1(Quests_30_onBlossom));
Quests_30.Method(N.count, J.F0(Quests_30_count));
Quests_30.Method(N.countOn, J.F1(Quests_30_countOn));
Quests_30.Method(N.fireAt, J.F3(Quests_30_fireAt));
Quests_30.Method(N.waterAt, J.F2(Quests_30_waterAt));
Quests_30.Method(N.gust, J.F2(Quests_30_gust));
Quests_30.Method(N.fan, J.F2(Quests_30_fan));
Quests_30.Method(N.targets, J.F3(Quests_30_targets));
Quests_30.Method(N.lights, J.F0(Quests_30_lights));
Quests_30.Method(N.solidHit, J.F1(Quests_30_solidHit));
Quests_30.Method(N.interact, J.F1(Quests_30_interact));
Quests_30.Method(N.update, J.F1(Quests_30_update));
return default(Val);
}
public static Val Blossom_17_ctor(Val self, Val id_31, Val isle_32, Val pos_33, Val scene_34) { _ = J.Set(self, N.id, ref S[0], id_31);
_ = J.Set(self, N.isle, ref S[1], isle_32);
_ = J.Set(self, N.pos, ref S[3], J.M(pos_33, N.clone, ref S[2]));
_ = J.Set(self, N.taken, ref S[4], false);
_ = J.Set(self, N.shown, ref S[5], false);
_ = J.Set(self, N.t, ref S[6], (Lib.Random() * 6d));
Val g_35 = (Val)new Three.Group();
_ = J.M(J.Get(g_35, N.position, ref S[7]), N.copy, ref S[8], pos_33);
_ = J.Set(g_35, N.visible, ref S[9], false);
Val petal_36 = (Val)new Three.MeshBasicMaterial(J.O(L0, 16752324d));
Val core_37 = (Val)new Three.MeshBasicMaterial(J.O(L0, 16773288d));
{ double i_39 = 0d;
for (; (i_39 < 5d); i_39++) { { Val m_40 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.34d, 8d, 6d), petal_36);
double a_41 = ((i_39 / 5d) * 6.283d);
_ = J.M(J.Get(m_40, N.scale, ref S[10]), N.set, ref S[11], 1d, 0.45d, 0.62d);
_ = J.M(J.Get(m_40, N.position, ref S[12]), N.set, ref S[13], (Lib.Cos(a_41) * 0.36d), 0d, (Lib.Sin(a_41) * 0.36d));
_ = J.Set(J.Get(m_40, N.rotation, ref S[15]), N.y, ref S[16], (-a_41));
_ = J.M(g_35, N.add, ref S[17], m_40);
} } }
Val c_38 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.2d, 8d, 6d), core_37);
_ = J.Set(J.Get(c_38, N.position, ref S[19]), N.y, ref S[20], 0.08d);
_ = J.M(g_35, N.add, ref S[21], c_38);
_ = J.M(g_35, N.add, ref S[22], M_fx.glowSprite_24((Val)(16743088d), 4.5d, 0.75d));
_ = J.Set(self, N.beam, ref S[23], M_entities.beacon_41(16752324d));
_ = J.Set(J.Get(J.Get(self, N.beam, ref S[26]), N.material, ref S[27]), N.opacity, ref S[28], 0.16d);
_ = J.M(g_35, N.add, ref S[29], J.Get(self, N.beam, ref S[30]));
_ = J.M(scene_34, N.add, ref S[31], g_35);
_ = J.Set(self, N.obj, ref S[32], g_35);
return default(Val);
}
public static Val Blossom_17_show(Val self, Val quiet_42) { if ((J.T(J.Get(self, N.taken, ref S[33])) || J.T(J.Get(self, N.shown, ref S[34])))) { return default(Val);
}
_ = J.Set(self, N.shown, ref S[35], true);
_ = J.Set(J.Get(self, N.obj, ref S[37]), N.visible, ref S[38], true);
if (!J.T(quiet_42)) { _ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[39]), J.O(L1, 60d, 16752324d, 7d, 1.2d, 0.55d));
}
return default(Val);
}
public static Val Blossom_17_take(Val self) { _ = J.Set(self, N.taken, ref S[40], true);
_ = J.Set(J.Get(self, N.obj, ref S[42]), N.visible, ref S[43], false);
return default(Val);
}
public static Val Blossom_17_update(Val self, Val dt_43, Val G_44) { if ((!J.T(J.Get(self, N.shown, ref S[44])) || J.T(J.Get(self, N.taken, ref S[45])))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[47], J.Add(J.Get(self, N.t, ref S[46]), dt_43));
Val o_45 = J.Get(self, N.obj, ref S[48]);
_ = J.Set(J.Tmp(out Val t6, J.Get(o_45, N.rotation, ref S[49])), N.y, ref S[51], (J.Yn(t6, ref S[50]) + (J.N(dt_43) * 1.2d)));
_ = J.Set(J.Get(o_45, N.position, ref S[56]), N.y, ref S[57], (J.Yn(J.Get(self, N.pos, ref S[53]), ref S[54]) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[55])) * 2d)) * 0.2d)));
if ((Lib.Random() < (J.N(dt_43) * 5d))) { _ = M_fx.spawn_19(J.M(v3_14, N.copy, ref S[58], J.Get(o_45, N.position, ref S[59])), J.O(L2, (Lib.Random() - 0.5d), 1d, (Lib.Random() - 0.5d)), J.O(L3, 16759000d, 0.9d, 0.25d));
}
Val pl_46 = J.Get(J.Get(G_44, N.player, ref S[60]), N.pos, ref S[61]);
if ((Lib.Hypot((J.Xn(pl_46, ref S[71]) - J.Xn(J.Get(o_45, N.position, ref S[72]), ref S[73])), ((J.Yn(pl_46, ref S[74]) + 1d) - J.Yn(J.Get(o_45, N.position, ref S[75]), ref S[76])), (J.Zn(pl_46, ref S[77]) - J.Zn(J.Get(o_45, N.position, ref S[78]), ref S[79]))) < 2.2d)) { _ = J.M(J.Get(G_44, N.quests, ref S[80]), N.onBlossom, ref S[81], self);
}
return default(Val);
}
public static Val Charge_19_ctor(Val self, Val kind_47, Val pos_48, Val hold_49, Val scene_50) { Val g_51 = default(Val);
_ = J.Set(self, N.kind, ref S[82], kind_47);
_ = J.Set(self, N.pos, ref S[84], J.M(pos_48, N.clone, ref S[83]));
_ = J.Set(self, N.hold, ref S[85], hold_49);
_ = J.Set(self, N.lit, ref S[86], false);
_ = J.Set(self, N.t, ref S[87], 0d);
_ = J.Set(self, N.life, ref S[88], 0d);
_ = J.Set(self, N.top, ref S[92], J.M(J.M(pos_48, N.clone, ref S[89]), N.setY, ref S[90], (J.Yn(pos_48, ref S[91]) + (J.Eq(kind_47, (Val)("water")) ? 1d : (J.Eq(kind_47, (Val)("bowl")) ? 1.5d : 2.3d)))));
_ = J.Set(self, N.light, ref S[93], ((J.Eq(kind_47, (Val)("fire")) || J.Eq(kind_47, (Val)("bowl"))) ? 7.5d : 0d));
g_51 = (Val)new Three.Group();
_ = J.M(J.Get(g_51, N.position, ref S[94]), N.copy, ref S[95], pos_48);
Val mat_52 = stoneMat_15();
Val add_53(Val geo_54, Val m_55, double y_56) { Val o_57 = (Val)new Three.Mesh(geo_54, m_55);
_ = J.Set(J.Get(o_57, N.position, ref S[97]), N.y, ref S[98], y_56);
_ = J.Set(o_57, N.castShadow, ref S[99], true);
_ = J.Set(o_57, N.receiveShadow, ref S[100], true);
_ = J.M(g_51, N.add, ref S[101], o_57);
return o_57;
}
if (J.Eq(kind_47, (Val)("fire"))) { _ = add_53((Val)new Three.CylinderGeometry(0.22d, 0.3d, 2.1d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 7031346d))), 1.05d);
_ = J.Set(self, N.cup, ref S[102], add_53((Val)new Three.CylinderGeometry(0.42d, 0.22d, 0.35d, 8d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 4867672d))), 2.2d));
_ = J.Set(self, N.flame, ref S[103], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[106]), N.position, ref S[107]), N.y, ref S[108], 2.6d);
_ = J.M(g_51, N.add, ref S[109], J.Get(self, N.flame, ref S[110]));
_ = J.M(M_world.colliders_155, N.push, ref S[111], J.O(L6, J.X(pos_48, ref S[112]), J.Z(pos_48, ref S[113]), 0.35d, (J.Yn(pos_48, ref S[114]) + 2.4d)));
}
if (J.Eq(kind_47, (Val)("wind"))) { _ = add_53((Val)new Three.CylinderGeometry(0.12d, 0.16d, 2.6d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 9068348d))), 1.3d);
_ = J.Set(self, N.wheel, ref S[115], (Val)new Three.Group());
_ = J.M(J.Get(J.Get(self, N.wheel, ref S[116]), N.position, ref S[117]), N.set, ref S[118], 0d, 2.6d, 0.2d);
_ = J.M(g_51, N.add, ref S[119], J.Get(self, N.wheel, ref S[120]));
_ = J.Set(self, N.bladeMat, ref S[121], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L7, 10134712d, Three.DoubleSide, true))));
{ double i_58 = 0d;
for (; (i_58 < 4d); i_58++) { { Val b_59 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(0.5d, 1.3d, 3d), J.Get(self, N.bladeMat, ref S[122]));
_ = J.M(J.Get(b_59, N.position, ref S[123]), N.set, ref S[124], (Lib.Cos((i_58 * 1.571d)) * 0.6d), (Lib.Sin((i_58 * 1.571d)) * 0.6d), 0d);
_ = J.Set(J.Get(b_59, N.rotation, ref S[126]), N.z, ref S[127], ((i_58 * 1.571d) - 1.571d));
_ = J.M(J.Get(self, N.wheel, ref S[128]), N.add, ref S[129], b_59);
} } }
_ = J.M(M_world.colliders_155, N.push, ref S[130], J.O(L6, J.X(pos_48, ref S[131]), J.Z(pos_48, ref S[132]), 0.25d, (J.Yn(pos_48, ref S[133]) + 2.6d)));
}
if (J.Eq(kind_47, (Val)("water"))) { _ = add_53((Val)new Three.CylinderGeometry(1.25d, 1.05d, 0.9d, 10d), mat_52, 0.45d);
_ = J.Set(self, N.water, ref S[134], add_53((Val)new Three.CylinderGeometry(1.02d, 1.02d, 0.1d, 12d), (Val)new Three.MeshBasicMaterial(J.O(L0, 1911360d)), 0.85d));
_ = J.Set(J.Get(self, N.water, ref S[136]), N.castShadow, ref S[137], false);
_ = J.M(M_world.colliders_155, N.push, ref S[138], J.O(L6, J.X(pos_48, ref S[139]), J.Z(pos_48, ref S[140]), 1.1d, (J.Yn(pos_48, ref S[141]) + 0.9d)));
}
if (J.Eq(kind_47, (Val)("bowl"))) { _ = add_53((Val)new Three.CylinderGeometry(0.45d, 0.7d, 1.1d, 7d), mat_52, 0.55d);
_ = J.Set(self, N.cup, ref S[142], add_53((Val)new Three.CylinderGeometry(0.95d, 0.45d, 0.45d, 9d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 4867672d, true))), 1.3d));
_ = J.Set(self, N.flame, ref S[143], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[146]), N.position, ref S[147]), N.y, ref S[148], 1.8d);
_ = J.M(g_51, N.add, ref S[149], J.Get(self, N.flame, ref S[150]));
_ = J.M(M_world.colliders_155, N.push, ref S[151], J.O(L6, J.X(pos_48, ref S[152]), J.Z(pos_48, ref S[153]), 0.8d, (J.Yn(pos_48, ref S[154]) + 1.5d)));
}
_ = J.Set(self, N.glow, ref S[156], M_fx.glowSprite_24(J.Get(J.GetK(KIND_18, kind_47), N.col, ref S[155]), 0.01d, 0.5d));
_ = J.Set(J.Get(J.Get(self, N.glow, ref S[162]), N.position, ref S[163]), N.y, ref S[164], (J.Yn(J.Get(self, N.top, ref S[159]), ref S[160]) - J.Yn(pos_48, ref S[161])));
_ = J.M(g_51, N.add, ref S[165], J.Get(self, N.glow, ref S[166]));
_ = J.M(scene_50, N.add, ref S[167], g_51);
_ = J.Set(self, N.obj, ref S[168], g_51);
return default(Val);
}
public static Val Charge_19_fill(Val self, Val G_60) { if (J.T(J.Get(J.Get(self, N.group, ref S[169]), N.done, ref S[170]))) { return (Val)(false);
}
Val was_61 = J.Get(self, N.lit, ref S[171]);
_ = J.Set(self, N.lit, ref S[172], true);
_ = J.Set(self, N.life, ref S[174], J.Get(self, N.hold, ref S[173]));
if (!J.T(was_61)) { _ = M_audio.sfx_20((Val)(((J.Eq(J.Get(self, N.kind, ref S[175]), (Val)("fire")) || J.Eq(J.Get(self, N.kind, ref S[176]), (Val)("bowl"))) ? "ember" : (J.Eq(J.Get(self, N.kind, ref S[177]), (Val)("wind")) ? "windmill" : "splash"))), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[178]), J.O(L1, 18d, J.Get(J.GetK(KIND_18, J.Get(self, N.kind, ref S[179])), N.col, ref S[180]), 4d, 0.6d, 0.4d));
}
_ = J.M(J.Get(self, N.group, ref S[181]), N.check, ref S[182], G_60);
return (Val)(true);
}
public static Val Charge_19_out(Val self, Val G_62) { if ((!J.T(J.Get(self, N.lit, ref S[183])) || J.T(J.Get(J.Get(self, N.group, ref S[184]), N.done, ref S[185])))) { return default(Val);
}
_ = J.Set(self, N.lit, ref S[186], false);
_ = J.Set(self, N.life, ref S[187], 0d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[188]), J.O(L9, 14d, 9079450d, 3d, 0.7d, 0.45d, 2d));
return default(Val);
}
public static Val Charge_19_update(Val self, Val dt_63, Val G_64) { _ = J.Set(self, N.t, ref S[190], J.Add(J.Get(self, N.t, ref S[189]), dt_63));
if (((J.T(J.Get(self, N.lit, ref S[191])) && !J.T(J.Get(J.Get(self, N.group, ref S[192]), N.done, ref S[193]))) && (J.Set(self, N.life, ref S[197], (J.Gn(self, N.life, ref S[196]) - J.N(dt_63))) <= 0d))) { _ = J.M(self, N.@out, ref S[198], G_64);
}
double k_65 = (J.T(J.Get(self, N.lit, ref S[199])) ? (J.T(J.Get(J.Get(self, N.group, ref S[200]), N.done, ref S[201])) ? 1d : Lib.Min(1d, (0.35d + (J.Gn(self, N.life, ref S[202]) / J.N(J.Get(self, N.hold, ref S[203])))))) : 0d);
double f_66 = (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[204])) * 13d)) * 0.1d));
if (J.T(J.Get(self, N.flame, ref S[205]))) { _ = J.M(J.Get(J.Get(self, N.flame, ref S[206]), N.scale, ref S[207]), N.set, ref S[208], (((1.6d * k_65) * f_66) + 0.01d), (((2.3d * k_65) * f_66) + 0.01d), 1d);
}
if (J.T(J.Get(self, N.wheel, ref S[209]))) { _ = J.Set(J.Tmp(out Val t14, J.Get(J.Get(self, N.wheel, ref S[210]), N.rotation, ref S[211])), N.z, ref S[214], (J.Zn(t14, ref S[212]) - (J.N(dt_63) * (J.T(J.Get(self, N.lit, ref S[213])) ? (6d + (10d * k_65)) : 0.2d))));
_ = J.M(J.Get(J.Get(self, N.bladeMat, ref S[215]), N.color, ref S[216]), N.setHex, ref S[217], (J.T(J.Get(self, N.lit, ref S[218])) ? 14677759d : 10134712d));
}
if (J.T(J.Get(self, N.water, ref S[219]))) { _ = J.M(J.Get(J.Get(J.Get(self, N.water, ref S[220]), N.material, ref S[221]), N.color, ref S[222]), N.setHex, ref S[223], (J.T(J.Get(self, N.lit, ref S[224])) ? 4885759d : 1911360d));
_ = J.Set(J.Get(J.Get(self, N.water, ref S[227]), N.position, ref S[228]), N.y, ref S[229], (0.55d + (0.3d * k_65)));
}
_ = J.M(J.Get(J.Get(self, N.glow, ref S[230]), N.scale, ref S[231]), N.setScalar, ref S[232], (J.T(J.Get(self, N.lit, ref S[233])) ? (3.5d + (k_65 * 2d)) : 0.01d));
if (((J.T(J.Get(self, N.lit, ref S[234])) && (J.Eq(J.Get(self, N.kind, ref S[235]), (Val)("fire")) || J.Eq(J.Get(self, N.kind, ref S[236]), (Val)("bowl")))) && (Lib.Random() < (J.N(dt_63) * 14d)))) { _ = M_fx.spawn_19(J.M(v3_14, N.set, ref S[237], J.X(J.Get(self, N.top, ref S[238]), ref S[239]), (J.Yn(J.Get(self, N.top, ref S[240]), ref S[241]) + 0.2d), J.Z(J.Get(self, N.top, ref S[242]), ref S[243])), J.O(L2, ((Lib.Random() - 0.5d) * 0.4d), (2d + (Lib.Random() * 1.5d)), ((Lib.Random() - 0.5d) * 0.4d)), J.O(L10, 16756816d, 0.6d, 0.35d, 0.6d));
}
return default(Val);
}
public static Val Charge_19_get_radius(Val self) { return ((J.T(J.Get(self, N.lit, ref S[244])) && J.T(J.Get(self, N.light, ref S[245]))) ? J.Get(self, N.light, ref S[246]) : (Val)(0d));
}
public static Val ChargeGroup_20_ctor(Val self, Val id_67, Val charges_68, Val onSolve_69) { _ = J.Set(self, N.id, ref S[247], id_67);
_ = J.Set(self, N.charges, ref S[248], charges_68);
_ = J.Set(self, N.done, ref S[249], false);
_ = J.Set(self, N.onSolve, ref S[250], onSolve_69);
_ = J.M(charges_68, N.forEach, ref S[251], J.F1((_12, c_70) => { _ = J.Set(c_70, N.group, ref S[252], self);
return default(Val);
}));
return default(Val);
}
public static Val ChargeGroup_20_check(Val self, Val G_71) { if (J.T(J.Get(self, N.done, ref S[253]))) { return default(Val);
}
double n_72 = J.Len(J.M(J.Get(self, N.charges, ref S[254]), N.filter, ref S[255], J.F1((_14, c_73) => J.Get(c_73, N.lit, ref S[256]))));
if ((n_72 == J.Len(J.Get(self, N.charges, ref S[257])))) { _ = J.M(self, N.solve, ref S[258], G_71, false);
return default(Val);
}
_ = J.M(G_71, N.hintOnce, ref S[259], ("charge-" + J.S(J.Get(J.At(J.Get(self, N.charges, ref S[260]), 0d), N.kind, ref S[261]))), J.Get(J.GetK(KIND_18, J.Get(J.At(J.Get(self, N.charges, ref S[262]), 0d), N.kind, ref S[263])), N.hint, ref S[264]), 8d);
if ((n_72 > 1d)) { _ = J.M(J.Get(G_71, N.ui, ref S[265]), N.objective, ref S[266], string.Concat(J.S(n_72), " / ", J.S(J.Len(J.Get(self, N.charges, ref S[267])))), 2.5d);
}
return default(Val);
}
public static Val ChargeGroup_20_solve(Val self, Val G_74, Val quiet_75) { _ = J.Set(self, N.done, ref S[268], true);
{ Arr t16 = J.It(J.Get(self, N.charges, ref S[269])); for (int it16 = 0; it16 < t16.n; it16++) { Val c_76 = t16.a[it16];
{ _ = J.Set(c_76, N.lit, ref S[270], true);
_ = J.Set(c_76, N.life, ref S[272], J.Get(c_76, N.hold, ref S[271]));
} } }
_ = J.M(self, N.onSolve, ref S[273], G_74, quiet_75);
return default(Val);
}
public static Val Plate_21_ctor(Val self, Val pos_77, Val scene_78) { _ = J.Set(self, N.pos, ref S[275], J.M(pos_77, N.clone, ref S[274]));
_ = J.Set(self, N.down, ref S[276], false);
_ = J.Set(self, N.k, ref S[277], 0d);
Val base_79 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.7d, 1.9d, 0.3d, 10d), stoneMat_15());
_ = J.Set(J.Tmp(out Val t17, J.M(J.Get(base_79, N.position, ref S[278]), N.copy, ref S[279], pos_77)), N.y, ref S[281], (J.Yn(t17, ref S[280]) + 0.1d));
_ = J.Set(base_79, N.receiveShadow, ref S[282], true);
_ = J.M(scene_78, N.add, ref S[283], base_79);
_ = J.Set(self, N.mat, ref S[284], M_shaders.shiny_9(J.O(L11, 10133688d, 0d, 0.6d, true)));
_ = M_shaders.patchLit_16(J.Get(self, N.mat, ref S[285]));
_ = J.Set(self, N.top, ref S[287], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.35d, 1.4d, 0.3d, 10d), J.Get(self, N.mat, ref S[286])));
_ = J.Set(J.Tmp(out Val t18, J.M(J.Get(J.Get(self, N.top, ref S[288]), N.position, ref S[289]), N.copy, ref S[290], pos_77)), N.y, ref S[292], (J.Yn(t18, ref S[291]) + 0.35d));
_ = J.Set(J.Get(self, N.top, ref S[294]), N.castShadow, ref S[295], true);
_ = J.M(scene_78, N.add, ref S[296], J.Get(self, N.top, ref S[297]));
return default(Val);
}
public static Val Plate_21_pressed(Val self, Val G_80) { Val p_81 = default(Val);
p_81 = J.Get(self, N.pos, ref S[298]);
bool near_82(Val q_84, double r_85, double dy_86) => (((Lib.Hypot((J.Xn(q_84, ref S[303]) - J.Xn(p_81, ref S[304])), (J.Zn(q_84, ref S[305]) - J.Zn(p_81, ref S[306]))) < r_85) && (J.Yn(q_84, ref S[309]) > (J.Yn(p_81, ref S[310]) - 0.6d))) && (J.Yn(q_84, ref S[313]) < (J.Yn(p_81, ref S[314]) + dy_86)));
Val pl_83 = J.Get(G_80, N.player, ref S[315]);
if ((near_82(J.Get(pl_83, N.pos, ref S[316]), 1.6d, 1.5d) && (J.T(J.Get(pl_83, N.grounded, ref S[317])) || J.T(J.Get(pl_83, N.standingOn, ref S[318]))))) { return (Val)(true);
}
{ Arr t20 = J.It(J.Get(G_80, N.platforms, ref S[319])); for (int it20 = 0; it20 < t20.n; it20++) { Val f_87 = t20.a[it20];
{ if (((((J.T(J.Get(f_87, N.solid, ref S[320])) && J.T(J.Get(f_87, N.mesh, ref S[321]))) && (Lib.Hypot((J.Xn(f_87, ref S[327]) - J.Xn(p_81, ref S[328])), (J.Zn(f_87, ref S[329]) - J.Zn(p_81, ref S[330]))) < (J.Gn(f_87, N.r, ref S[331]) + 1d))) && (J.N(J.Get(f_87, N.top, ref S[334])) > (J.Yn(p_81, ref S[335]) - 0.5d))) && (J.N((J.NN(out Val t22, J.Get(f_87, N.@base, ref S[339])) ? t22 : J.Get(f_87, N.bottom, ref S[340]))) < (J.Yn(p_81, ref S[341]) + 1d)))) { return (Val)(true);
}
} } }
{ Arr t23 = J.It(J.Get(G_80, N.gloomlings, ref S[342])); for (int it23 = 0; it23 < t23.n; it23++) { Val g_88 = t23.a[it23];
{ if ((!J.T(J.Get(g_88, N.dead, ref S[343])) && near_82(J.Get(g_88, N.pos, ref S[344]), 1.8d, 1.5d))) { return (Val)(true);
}
} } }
{ Arr t24 = J.It((J.T(out Val t25, J.Get(G_80, N.critters, ref S[345])) ? t25 : J.A())); for (int it24 = 0; it24 < t24.n; it24++) { Val c_89 = t24.a[it24];
{ if ((J.T(J.Get(c_89, N.heavy, ref S[346])) && near_82(J.Get(c_89, N.pos, ref S[347]), 1.8d, 1.5d))) { return (Val)(true);
}
} } }
return (Val)(false);
}
public static Val Plate_21_update(Val self, Val dt_90, Val G_91, Val solved_92) { Val was_93 = J.Get(self, N.down, ref S[348]);
_ = J.Set(self, N.down, ref S[350], (J.T(out Val t26, solved_92) ? t26 : J.M(self, N.pressed, ref S[349], G_91)));
if ((!J.Eq(J.Get(self, N.down, ref S[351]), was_93) && !J.T(solved_92))) { _ = M_audio.sfx_20((Val)((J.T(J.Get(self, N.down, ref S[352])) ? "clang" : "ui")), default(Val));
}
_ = J.Set(self, N.k, ref S[356], J.Add(J.Get(self, N.k, ref S[353]), (Val)((((J.T(J.Get(self, N.down, ref S[354])) ? 1d : 0d) - J.N(J.Get(self, N.k, ref S[355]))) * Lib.Min(1d, (J.N(dt_90) * 10d))))));
_ = J.Set(J.Get(J.Get(self, N.top, ref S[362]), N.position, ref S[363]), N.y, ref S[364], ((J.Yn(J.Get(self, N.pos, ref S[359]), ref S[360]) + 0.35d) - (J.N(J.Get(self, N.k, ref S[361])) * 0.22d)));
_ = J.M(J.Get(J.Get(self, N.mat, ref S[365]), N.emissive, ref S[366]), N.setHex, ref S[367], (J.T(J.Get(self, N.down, ref S[368])) ? 5913104d : 0d));
return default(Val);
}
public static Val PlateSet_22_ctor(Val self, Val id_94, Val plates_95, Val cagePos_96, Val scene_97, Val onSolve_98) { _ = J.Set(self, N.id, ref S[369], id_94);
_ = J.Set(self, N.plates, ref S[370], plates_95);
_ = J.Set(self, N.done, ref S[371], false);
_ = J.Set(self, N.onSolve, ref S[372], onSolve_98);
_ = J.Set(self, N.hinted, ref S[373], false);
Val g_99 = (Val)new Three.Group();
_ = J.M(J.Get(g_99, N.position, ref S[374]), N.copy, ref S[375], cagePos_96);
Val bar_100 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 4867672d)));
{ double i_103 = 0d;
for (; (i_103 < 8d); i_103++) { { double a_104 = ((i_103 / 8d) * 6.283d);
Val m_105 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.09d, 0.09d, 2.6d, 5d), bar_100);
_ = J.M(J.Get(m_105, N.position, ref S[376]), N.set, ref S[377], (Lib.Cos(a_104) * 1.05d), 1.3d, (Lib.Sin(a_104) * 1.05d));
_ = J.Set(m_105, N.castShadow, ref S[378], true);
_ = J.M(g_99, N.add, ref S[379], m_105);
} } }
Val lid_101 = (Val)new Three.Mesh((Val)new Three.ConeGeometry(1.35d, 0.8d, 8d), bar_100);
_ = J.Set(J.Get(lid_101, N.position, ref S[381]), N.y, ref S[382], 2.9d);
_ = J.Set(lid_101, N.castShadow, ref S[383], true);
_ = J.M(g_99, N.add, ref S[384], lid_101);
Val ring_102 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.3d, 1.4d, 0.25d, 10d), stoneMat_15());
_ = J.Set(J.Get(ring_102, N.position, ref S[386]), N.y, ref S[387], 0.12d);
_ = J.M(g_99, N.add, ref S[388], ring_102);
_ = J.M(scene_97, N.add, ref S[389], g_99);
_ = J.Set(self, N.cage, ref S[390], g_99);
_ = J.Set(self, N.col, ref S[394], J.O(L6, J.X(cagePos_96, ref S[391]), J.Z(cagePos_96, ref S[392]), 1.2d, (J.Yn(cagePos_96, ref S[393]) + 3.2d)));
_ = J.M(M_world.colliders_155, N.push, ref S[395], J.Get(self, N.col, ref S[396]));
_ = J.Set(self, N.lift, ref S[397], 0d);
return default(Val);
}
public static Val PlateSet_22_solve(Val self, Val G_106, Val quiet_107) { _ = J.Set(self, N.done, ref S[398], true);
double i_108 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[399], J.Get(self, N.col, ref S[400])));
if ((i_108 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[401], i_108, 1d);
}
if (J.T(quiet_107)) { _ = J.Set(J.Get(self, N.cage, ref S[403]), N.visible, ref S[404], false);
} else { _ = M_audio.sfx_20((Val)("terra"), default(Val));
_ = J.M(G_106, N.shake, ref S[405], 0.3d);
}
_ = J.M(self, N.onSolve, ref S[406], G_106, quiet_107);
return default(Val);
}
public static Val PlateSet_22_update(Val self, Val dt_109, Val G_110) { bool far_111 = (J.N(J.M(J.Get(J.Get(self, N.cage, ref S[412]), N.position, ref S[413]), N.distanceTo, ref S[414], J.Get(J.Get(G_110, N.player, ref S[415]), N.pos, ref S[416]))) > 90d);
if ((far_111 && J.T((J.Set(self, N.farT, ref S[418], ((J.T(out double t31, J.Gn(self, N.farT, ref S[417])) ? t31 : 0d) + 1d)) % 12d)))) { return default(Val);
}
{ Arr t32 = J.It(J.Get(self, N.plates, ref S[419])); for (int it32 = 0; it32 < t32.n; it32++) { Val p_113 = t32.a[it32];
{ _ = J.M(p_113, N.update, ref S[420], (far_111 ? (Val)((J.N(dt_109) * 12d)) : dt_109), G_110, J.Get(self, N.done, ref S[421]));
} } }
if (J.T(J.Get(self, N.done, ref S[422]))) { if (J.T(J.Get(J.Get(self, N.cage, ref S[423]), N.visible, ref S[424]))) { _ = J.Set(self, N.lift, ref S[426], J.Add(J.Get(self, N.lift, ref S[425]), dt_109));
_ = J.Set(J.Tmp(out Val t33, J.Get(J.Get(self, N.cage, ref S[427]), N.position, ref S[428])), N.y, ref S[430], (J.Yn(t33, ref S[429]) + (J.N(dt_109) * 4d)));
if ((J.N(J.Get(self, N.lift, ref S[432])) > 1.6d)) { _ = J.Set(J.Get(self, N.cage, ref S[434]), N.visible, ref S[435], false);
}
}
return default(Val);
}
double n_112 = J.Len(J.M(J.Get(self, N.plates, ref S[436]), N.filter, ref S[437], J.F1((_23, p_114) => J.Get(p_114, N.down, ref S[438]))));
if (((J.T(n_112) && !J.T(J.Get(self, N.hinted, ref S[439]))) && (J.N(J.M(J.Get(J.Get(self, N.cage, ref S[445]), N.position, ref S[446]), N.distanceTo, ref S[447], J.Get(J.Get(G_110, N.player, ref S[448]), N.pos, ref S[449]))) < 40d))) { _ = J.Set(self, N.hinted, ref S[450], true);
_ = J.M(G_110, N.hintOnce, ref S[451], "plates", "The cage only opens while every plate is held down, and you can only stand on one. Is there something heavy nearby that you could push?", 9d);
}
if ((n_112 == J.Len(J.Get(self, N.plates, ref S[452])))) { _ = J.M(self, N.solve, ref S[453], G_110, false);
}
return default(Val);
}
public static Val GloomNest_23_ctor(Val self, Val id_115, Val isle_116, Val pos_117, Val scene_118) { _ = J.Set(self, N.id, ref S[454], id_115);
_ = J.Set(self, N.isle, ref S[455], isle_116);
_ = J.Set(self, N.pos, ref S[457], J.M(pos_117, N.clone, ref S[456]));
_ = J.Set(self, N.hp, ref S[458], 8d);
_ = J.Set(self, N.dead, ref S[459], false);
_ = J.Set(self, N.t, ref S[460], 0d);
_ = J.Set(self, N.spawnT, ref S[461], 3d);
_ = J.Set(self, N.kids, ref S[462], J.A());
_ = J.Set(self, N.hitT, ref S[463], 0d);
_ = J.Set(self, N.soak, ref S[464], 0d);
Val g_119 = (Val)new Three.Group();
_ = J.M(J.Get(g_119, N.position, ref S[465]), N.copy, ref S[466], pos_117);
_ = J.Set(self, N.mat, ref S[467], (Val)new Three.MeshLambertMaterial(J.O(L12, 1709094d, 2757712d, true)));
{ double i_121 = 0d;
for (; (i_121 < 7d); i_121++) { { Val m_122 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((0.9d + ((i_121 % 3d) * 0.3d)), 0d), J.Get(self, N.mat, ref S[468]));
double a_123 = (i_121 * 2.4d);
_ = J.M(J.Get(m_122, N.position, ref S[469]), N.set, ref S[470], (Lib.Cos(a_123) * 1.1d), (0.6d + ((i_121 % 4d) * 0.5d)), (Lib.Sin(a_123) * 1.1d));
_ = J.Set(m_122, N.castShadow, ref S[471], true);
_ = J.M(g_119, N.add, ref S[472], m_122);
} } }
_ = J.Set(self, N.core, ref S[473], M_fx.glowSprite_24((Val)(9067760d), 3d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.core, ref S[476]), N.position, ref S[477]), N.y, ref S[478], 1.6d);
_ = J.M(g_119, N.add, ref S[479], J.Get(self, N.core, ref S[480]));
Val aura_120 = M_fx.glowSprite_24((Val)(0d), 9d, 0.5d);
_ = J.Set(J.Get(aura_120, N.material, ref S[482]), N.blending, ref S[483], Three.NormalBlending);
_ = J.Set(J.Get(aura_120, N.position, ref S[485]), N.y, ref S[486], 1.4d);
_ = J.M(g_119, N.add, ref S[487], aura_120);
_ = J.M(scene_118, N.add, ref S[488], g_119);
_ = J.Set(self, N.obj, ref S[489], g_119);
_ = J.Set(self, N.col, ref S[493], J.O(L6, J.X(pos_117, ref S[490]), J.Z(pos_117, ref S[491]), 1.8d, (J.Yn(pos_117, ref S[492]) + 2.6d)));
_ = J.M(M_world.colliders_155, N.push, ref S[494], J.Get(self, N.col, ref S[495]));
_ = J.Set(self, N.top, ref S[499], J.M(J.M(pos_117, N.clone, ref S[496]), N.setY, ref S[497], (J.Yn(pos_117, ref S[498]) + 1.6d)));
return default(Val);
}
public static Val GloomNest_23_damage(Val self, Val n_124, Val G_125) { if (J.T(J.Get(self, N.dead, ref S[500]))) { return default(Val);
}
if ((J.Gn(self, N.soak, ref S[502]) > 0d)) { _ = (n_124 = J.Add(n_124, (Val)(1d)));
}
_ = J.Set(self, N.hp, ref S[504], (J.Gn(self, N.hp, ref S[503]) - J.N(n_124)));
_ = J.Set(self, N.hitT, ref S[505], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[506]), J.O(L1, 16d, 12165887d, 5d, 0.5d, 0.5d));
_ = J.M(G_125, N.hintOnce, ref S[507], "nest", "This is a gloom nest. Burn it before it fills the island with gloomlings. Soak it with water first and the fire does more damage.", 9d);
if ((J.Gn(self, N.hp, ref S[509]) <= 0d)) { _ = J.M(self, N.kill, ref S[510], G_125, false);
}
return default(Val);
}
public static Val GloomNest_23_kill(Val self, Val G_126, Val quiet_127) { _ = J.Set(self, N.dead, ref S[511], true);
_ = J.Set(J.Get(self, N.obj, ref S[513]), N.visible, ref S[514], false);
double i_128 = J.N(J.M(M_world.colliders_155, N.indexOf, ref S[515], J.Get(self, N.col, ref S[516])));
if ((i_128 >= 0d)) { _ = J.M(M_world.colliders_155, N.splice, ref S[517], i_128, 1d);
}
{ Arr t39 = J.It(J.Get(self, N.kids, ref S[518])); for (int it39 = 0; it39 < t39.n; it39++) { Val k_129 = t39.a[it39];
{ if (!J.T(J.Get(k_129, N.dead, ref S[519]))) { _ = J.M(k_129, N.die, ref S[520], G_126, !J.T(quiet_127));
}
} } }
if (!J.T(quiet_127)) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = J.M(G_126, N.shake, ref S[521], 0.4d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[522]), J.O(L1, 80d, 6967216d, 9d, 1d, 0.7d));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[523]), J.O(L9, 40d, 16773288d, 5d, 1.2d, 0.5d, 3d));
}
_ = J.M(J.Get(G_126, N.quests, ref S[524]), N.solve, ref S[525], J.Get(self, N.id, ref S[526]), quiet_127);
return default(Val);
}
public static Val GloomNest_23_update(Val self, Val dt_130, Val G_131) { if (J.T(J.Get(self, N.dead, ref S[527]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[529], J.Add(J.Get(self, N.t, ref S[528]), dt_130));
_ = J.Set(self, N.hitT, ref S[531], (J.Gn(self, N.hitT, ref S[530]) - J.N(dt_130)));
_ = J.Set(self, N.soak, ref S[533], Lib.Max(0d, (J.Gn(self, N.soak, ref S[532]) - J.N(dt_130))));
double s_132 = (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[534])) * 3d)) * 0.06d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[535]), N.scale, ref S[536]), N.set, ref S[537], s_132, (1d / s_132), s_132);
_ = J.M(J.Get(J.Get(self, N.mat, ref S[538]), N.emissive, ref S[539]), N.setHex, ref S[540], ((J.Gn(self, N.hitT, ref S[542]) > 0d) ? 16777215d : ((J.Gn(self, N.soak, ref S[544]) > 0d) ? 2375802d : 2757712d)));
_ = J.M(J.Get(J.Get(self, N.core, ref S[545]), N.scale, ref S[546]), N.setScalar, ref S[547], (2.6d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[548])) * 5d)) * 0.4d)));
Val pl_133 = J.Get(J.Get(G_131, N.player, ref S[549]), N.pos, ref S[550]);
double d_134 = Lib.Hypot((J.Xn(pl_133, ref S[551]) - J.Xn(J.Get(self, N.pos, ref S[552]), ref S[553])), (J.Zn(pl_133, ref S[554]) - J.Zn(J.Get(self, N.pos, ref S[555]), ref S[556])));
_ = J.Set(self, N.kids, ref S[560], J.M(J.Get(self, N.kids, ref S[557]), N.filter, ref S[558], J.F1((_28, k_135) => (Val)(!J.T(J.Get(k_135, N.dead, ref S[559]))))));
if (((((((d_134 < 18d) && (Math.Abs((J.Yn(pl_133, ref S[564]) - J.Yn(J.Get(self, N.pos, ref S[565]), ref S[566]))) < 12d)) && (J.Len(J.Get(self, N.kids, ref S[568])) < 3d)) && !J.T(J.M(G_131, N.awakeAt, ref S[569], J.X(J.Get(self, N.pos, ref S[570]), ref S[571]), J.Z(J.Get(self, N.pos, ref S[572]), ref S[573])))) && !J.T(J.M(G_131, N.inLight, ref S[574], J.X(pl_133, ref S[575]), J.Z(pl_133, ref S[576])))) && (J.Set(self, N.spawnT, ref S[580], (J.Gn(self, N.spawnT, ref S[579]) - J.N(dt_130))) <= 0d))) { _ = J.Set(self, N.spawnT, ref S[581], 6.5d);
double a_136 = (Lib.Random() * 6.283d);
Val g_137 = J.New((Val)M_entities.Gloomling_79, (Val)new Three.Vector3((J.Xn(J.Get(self, N.pos, ref S[582]), ref S[583]) + (Lib.Cos(a_136) * 2.6d)), J.Y(J.Get(self, N.pos, ref S[584]), ref S[585]), (J.Zn(J.Get(self, N.pos, ref S[586]), ref S[587]) + (Lib.Sin(a_136) * 2.6d))), J.Get(G_131, N.scene, ref S[588]), J.Get(self, N.isle, ref S[589]));
_ = J.Set(g_137, N.reward, ref S[590], 1d);
_ = J.Set(g_137, N.add, ref S[591], true);
_ = J.M(J.Get(g_137, N.vel, ref S[592]), N.set, ref S[593], (Lib.Cos(a_136) * 3d), 7d, (Lib.Sin(a_136) * 3d));
_ = J.Set(g_137, N.air, ref S[594], true);
_ = J.M(J.Get(G_131, N.gloomlings, ref S[595]), N.push, ref S[596], g_137);
_ = J.M(J.Get(self, N.kids, ref S[597]), N.push, ref S[598], g_137);
_ = M_fx.burst_22(J.M(J.M(J.Get(g_137, N.pos, ref S[599]), N.clone, ref S[600]), N.setY, ref S[601], (J.Yn(J.Get(g_137, N.pos, ref S[602]), ref S[603]) + 1d)), J.O(L1, 16d, 6967216d, 4d, 0.6d, 0.5d));
}
if (((d_134 < 40d) && (Lib.Random() < (J.N(dt_130) * 4d)))) { _ = M_fx.spawn_19(J.M(v3_14, N.set, ref S[604], (J.Xn(J.Get(self, N.pos, ref S[605]), ref S[606]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(J.Get(self, N.pos, ref S[607]), ref S[608]) + 2.5d), (J.Zn(J.Get(self, N.pos, ref S[609]), ref S[610]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L2, 0d, 1.2d, 0d), J.O(L3, 5914528d, 1.2d, 0.5d));
}
return default(Val);
}
public static Val RingRun_25_ctor(Val self, Val id_138, Val start_139, Val rings_140, Val limit_141, Val scene_142) { _ = J.Set(self, N.id, ref S[611], id_138);
_ = J.Set(self, N.start, ref S[613], J.M(start_139, N.clone, ref S[612]));
_ = J.Set(self, N.limit, ref S[614], limit_141);
_ = J.Set(self, N.on, ref S[615], false);
_ = J.Set(self, N.i, ref S[616], 0d);
_ = J.Set(self, N.t, ref S[617], 0d);
Val st_143 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 1.1d, 1.1d, 6d), stoneMat_15());
_ = J.Set(J.Tmp(out Val t40, J.M(J.Get(st_143, N.position, ref S[618]), N.copy, ref S[619], start_139)), N.y, ref S[621], (J.Yn(t40, ref S[620]) + 0.55d));
_ = J.Set(st_143, N.castShadow, ref S[622], true);
_ = J.M(scene_142, N.add, ref S[623], st_143);
_ = J.M(M_world.colliders_155, N.push, ref S[624], J.O(L6, J.X(start_139, ref S[625]), J.Z(start_139, ref S[626]), 0.9d, (J.Yn(start_139, ref S[627]) + 1.1d)));
_ = J.Set(self, N.gem, ref S[628], (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.4d, 0d), (Val)new Three.MeshBasicMaterial(J.O(L0, 16765562d))));
_ = J.Set(J.Tmp(out Val t41, J.M(J.Get(J.Get(self, N.gem, ref S[629]), N.position, ref S[630]), N.copy, ref S[631], start_139)), N.y, ref S[633], (J.Yn(t41, ref S[632]) + 1.7d));
_ = J.M(scene_142, N.add, ref S[634], J.Get(self, N.gem, ref S[635]));
_ = J.M(J.Get(self, N.gem, ref S[636]), N.add, ref S[637], M_fx.glowSprite_24((Val)(16765562d), 2.6d, 0.6d));
_ = J.Set(self, N.rings, ref S[652], J.M(rings_140, N.map, ref S[638], J.F2((_30, r_144, k_145) => { Val m_146 = (Val)new Three.Mesh(ringGeo_24, (Val)new Three.MeshBasicMaterial(J.O(L13, 16765562d, true, 0.25d, Three.AdditiveBlending, false)));
_ = J.M(J.Get(m_146, N.position, ref S[639]), N.copy, ref S[640], r_144);
Val nx_147 = (J.T(out Val t42, J.GetK(rings_140, J.Add(k_145, (Val)(1d)))) ? t42 : r_144);
Val pv_148 = (J.T(out Val t43, J.At(rings_140, (J.N(k_145) - 1d))) ? t43 : start_139);
_ = J.M(m_146, N.lookAt, ref S[641], J.M(v3_14, N.set, ref S[642], ((J.Xn(nx_147, ref S[643]) - J.Xn(pv_148, ref S[644])) + J.Xn(r_144, ref S[645])), J.Y(r_144, ref S[646]), ((J.Zn(nx_147, ref S[647]) - J.Zn(pv_148, ref S[648])) + J.Zn(r_144, ref S[649]))));
_ = J.Set(m_146, N.visible, ref S[650], false);
_ = J.M(scene_142, N.add, ref S[651], m_146);
return m_146;
})));
return default(Val);
}
public static Val RingRun_25_begin(Val self, Val G_149) { _ = J.Set(self, N.on, ref S[653], true);
_ = J.Set(self, N.i, ref S[654], 0d);
_ = J.Set(self, N.t, ref S[655], 0d);
_ = M_audio.sfx_20((Val)("combo"), default(Val));
_ = J.M(self, N.show, ref S[656]);
_ = J.M(J.Get(G_149, N.ui, ref S[657]), N.objective, ref S[658], string.Concat(new string[] { "Ring run &nbsp; 0 / ", J.S(J.Len(J.Get(self, N.rings, ref S[659]))), " &nbsp; ", J.S(J.M(J.Get(self, N.limit, ref S[660]), N.toFixed, ref S[661], 0d)), " s" }), 3d);
return default(Val);
}
public static Val RingRun_25_show(Val self) { _ = J.M(J.Get(self, N.rings, ref S[662]), N.forEach, ref S[663], J.F2((_33, m_150, k_151) => { _ = J.Set(m_150, N.visible, ref S[667], (J.T(out Val t44, J.Get(self, N.on, ref S[664])) ? (Val)(J.Ge(k_151, J.Get(self, N.i, ref S[666]))) : t44));
_ = J.Set(J.Get(m_150, N.material, ref S[670]), N.opacity, ref S[671], (J.Eq(k_151, J.Get(self, N.i, ref S[669])) ? 0.95d : 0.22d));
_ = J.M(J.Get(m_150, N.scale, ref S[672]), N.setScalar, ref S[673], (J.Eq(k_151, J.Get(self, N.i, ref S[674])) ? 1d : 0.7d));
return default(Val);
}));
return default(Val);
}
public static Val RingRun_25_stop(Val self, Val G_152, Val won_153) { _ = J.Set(self, N.on, ref S[675], false);
_ = J.M(self, N.show, ref S[676]);
if (J.T(won_153)) { Val best_154 = J.GetK(J.Get(J.Get(G_152, N.state, ref S[677]), N.runBest, ref S[678]), J.Get(self, N.id, ref S[679]));
if ((!J.T(best_154) || J.Lt(J.Get(self, N.t, ref S[681]), best_154))) { _ = J.SetK(J.Get(J.Get(G_152, N.state, ref S[687]), N.runBest, ref S[688]), J.Get(self, N.id, ref S[684]), J.N(J.M(J.Get(self, N.t, ref S[685]), N.toFixed, ref S[686], 1d)));
}
_ = J.M(J.Get(G_152, N.ui, ref S[689]), N.objective, ref S[690], (string.Concat("Ring run done in ", J.S(J.M(J.Get(self, N.t, ref S[691]), N.toFixed, ref S[692], 1d)), " s") + (J.T(best_154) ? string.Concat(" &nbsp; best ", J.S(J.M((Val)(Lib.Min(J.N(best_154), J.N(J.Get(self, N.t, ref S[693])))), N.toFixed, ref S[694], 1d)), " s") : "")), 6d);
_ = J.M(J.Get(G_152, N.quests, ref S[695]), N.solve, ref S[696], J.Get(self, N.id, ref S[697]), false);
} else { _ = M_audio.sfx_20((Val)("fall"), default(Val));
_ = J.M(J.Get(G_152, N.ui, ref S[698]), N.objective, ref S[699], "Out of time. Touch the start stone to try again.", 5d);
}
return default(Val);
}
public static Val RingRun_25_update(Val self, Val dt_155, Val G_156) { _ = J.Set(J.Tmp(out Val t47, J.Get(J.Get(self, N.gem, ref S[700]), N.rotation, ref S[701])), N.y, ref S[703], (J.Yn(t47, ref S[702]) + (J.N(dt_155) * 2d)));
_ = J.Set(J.Get(J.Get(self, N.gem, ref S[709]), N.position, ref S[710]), N.y, ref S[711], ((J.Yn(J.Get(self, N.start, ref S[706]), ref S[707]) + 1.7d) + (Lib.Sin((J.N(J.Get(G_156, N.time, ref S[708])) * 2d)) * 0.15d)));
if (!J.T(J.Get(self, N.on, ref S[712]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[714], J.Add(J.Get(self, N.t, ref S[713]), dt_155));
Val r_157 = J.GetK(J.Get(self, N.rings, ref S[715]), J.Get(self, N.i, ref S[716]));
Val pl_158 = J.Get(J.Get(G_156, N.player, ref S[717]), N.pos, ref S[718]);
_ = J.Set(J.Tmp(out Val t49, J.Get(r_157, N.rotation, ref S[719])), N.z, ref S[721], J.Add(J.Z(t49, ref S[720]), dt_155));
if ((Lib.Hypot((J.Xn(pl_158, ref S[731]) - J.Xn(J.Get(r_157, N.position, ref S[732]), ref S[733])), ((J.Yn(pl_158, ref S[734]) + 0.9d) - J.Yn(J.Get(r_157, N.position, ref S[735]), ref S[736])), (J.Zn(pl_158, ref S[737]) - J.Zn(J.Get(r_157, N.position, ref S[738]), ref S[739]))) < 2.6d)) { _ = M_audio.sfx_20((Val)("mote"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.Get(r_157, N.position, ref S[740]), J.O(L1, 30d, 16765562d, 6d, 0.7d, 0.4d));
_ = (J.N(J.Set(self, N.i, ref S[742], J.N(J.Get(self, N.i, ref S[741])) + 1d)) - 1d);
_ = J.M(self, N.show, ref S[743]);
if ((J.N(J.Get(self, N.i, ref S[746])) >= J.Len(J.Get(self, N.rings, ref S[747])))) { return J.M(self, N.stop, ref S[748], G_156, true);
}
}
double left_159 = (J.N(J.Get(self, N.limit, ref S[749])) - J.N(J.Get(self, N.t, ref S[750])));
if (((double)(J.I((J.N(J.Get(G_156, N.time, ref S[751])) * 10d)) | J.I(0d)) != (double)(J.I(J.Gn(self, N.lastShown, ref S[752])) | J.I(0d)))) { _ = J.Set(self, N.lastShown, ref S[754], (J.N(J.Get(G_156, N.time, ref S[753])) * 10d));
_ = J.M(J.Get(G_156, N.ui, ref S[755]), N.objective, ref S[756], string.Concat(new string[] { "Ring ", J.S(J.Get(self, N.i, ref S[757])), " / ", J.S(J.Len(J.Get(self, N.rings, ref S[758]))), " &nbsp; ", J.S(J.M((Val)(Lib.Max(0d, left_159)), N.toFixed, ref S[759], 1d)), " s" }), 1d);
}
if ((left_159 <= 0d)) { _ = J.M(self, N.stop, ref S[760], G_156, false);
}
return default(Val);
}
public static Val Summit_26_ctor(Val self, Val id_160, Val pos_161, Val r_162) { _ = J.Set(self, N.id, ref S[761], id_160);
_ = J.Set(self, N.pos, ref S[763], J.M(pos_161, N.clone, ref S[762]));
_ = J.Set(self, N.r, ref S[764], r_162);
_ = J.Set(self, N.done, ref S[765], false);
return default(Val);
}
public static Val Summit_26_update(Val self, Val dt_163, Val G_164) { if (J.T(J.Get(self, N.done, ref S[766]))) { return default(Val);
}
Val pl_165 = J.Get(G_164, N.player, ref S[767]);
if ((((J.T(J.Get(pl_165, N.grounded, ref S[768])) || J.T(J.Get(pl_165, N.standingOn, ref S[769]))) && (Lib.Hypot((J.Xn(J.Get(pl_165, N.pos, ref S[779]), ref S[780]) - J.Xn(J.Get(self, N.pos, ref S[781]), ref S[782])), (J.Zn(J.Get(pl_165, N.pos, ref S[783]), ref S[784]) - J.Zn(J.Get(self, N.pos, ref S[785]), ref S[786]))) < J.Gn(self, N.r, ref S[787]))) && (Math.Abs((J.Yn(J.Get(pl_165, N.pos, ref S[792]), ref S[793]) - J.Yn(J.Get(self, N.pos, ref S[794]), ref S[795]))) < 1d))) { _ = J.Set(self, N.done, ref S[796], true);
_ = J.M(J.Get(G_164, N.quests, ref S[797]), N.solve, ref S[798], J.Get(self, N.id, ref S[799]), false);
}
return default(Val);
}
public static Val Kindling_27_ctor(Val self, Val pos_166, Val rise_167, Val scene_168) { _ = J.Set(self, N.pos, ref S[801], J.M(pos_166, N.clone, ref S[800]));
_ = J.Set(self, N.rise, ref S[802], rise_167);
_ = J.Set(self, N.t, ref S[803], 0d);
_ = J.Set(self, N.burn, ref S[804], 0d);
Val g_169 = (Val)new Three.Group();
_ = J.M(J.Get(g_169, N.position, ref S[805]), N.copy, ref S[806], pos_166);
Val wood_170 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 7031346d, true)));
{ double i_172 = 0d;
for (; (i_172 < 9d); i_172++) { { double a_173 = (i_172 * 0.7d);
Val m_174 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.11d, 0.14d, 1.9d, 5d), wood_170);
_ = J.M(J.Get(m_174, N.position, ref S[807]), N.set, ref S[808], (Lib.Cos(a_173) * 0.5d), (0.45d + ((i_172 % 3d) * 0.12d)), (Lib.Sin(a_173) * 0.5d));
_ = J.M(J.Get(m_174, N.rotation, ref S[809]), N.set, ref S[810], (Lib.Sin(a_173) * 1.2d), a_173, (Lib.Cos(a_173) * 1.2d));
_ = J.Set(m_174, N.castShadow, ref S[811], true);
_ = J.M(g_169, N.add, ref S[812], m_174);
} } }
Val ring_171 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.3d, 0.28d, 5d, 10d), stoneMat_15());
_ = J.Set(J.Get(ring_171, N.rotation, ref S[814]), N.x, ref S[815], (Math.PI / 2d));
_ = J.Set(J.Get(ring_171, N.position, ref S[817]), N.y, ref S[818], 0.12d);
_ = J.M(g_169, N.add, ref S[819], ring_171);
_ = J.Set(self, N.flame, ref S[820], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[823]), N.position, ref S[824]), N.y, ref S[825], 1.4d);
_ = J.M(g_169, N.add, ref S[826], J.Get(self, N.flame, ref S[827]));
_ = J.M(scene_168, N.add, ref S[828], g_169);
_ = J.Set(self, N.obj, ref S[829], g_169);
_ = J.Set(self, N.top, ref S[833], J.M(J.M(pos_166, N.clone, ref S[830]), N.setY, ref S[831], (J.Yn(pos_166, ref S[832]) + 1d)));
return default(Val);
}
public static Val Kindling_27_get_lit(Val self) { return (Val)((J.N(J.Get(self, N.burn, ref S[835])) > 0d));
}
public static Val Kindling_27_get_radius(Val self) { return (Val)(((J.N(J.Get(self, N.burn, ref S[837])) > 0d) ? 8d : 0d));
}
public static Val Kindling_27_ignite(Val self, Val G_175) { bool was_176 = (J.N(J.Get(self, N.burn, ref S[839])) > 0d);
_ = J.Set(self, N.burn, ref S[840], 9d);
if (!was_176) { _ = M_audio.sfx_20((Val)("burn"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[841]), J.O(L9, 26d, 16752704d, 5d, 0.7d, 0.5d, 3d));
_ = J.M(G_175, N.hintOnce, ref S[842], "kindling", "Hot air rises. Jump into the column above the fire and ride it up.", 8d);
}
return (Val)(!was_176);
}
public static Val Kindling_27_douse(Val self) { if ((J.N(J.Get(self, N.burn, ref S[844])) <= 0d)) { return (Val)(false);
}
_ = J.Set(self, N.burn, ref S[845], 0d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[846]), J.O(L9, 14d, 9079450d, 3d, 0.7d, 0.45d, 2d));
return (Val)(true);
}
public static Val Kindling_27_update(Val self, Val dt_177, Val G_178) { _ = J.Set(self, N.t, ref S[848], J.Add(J.Get(self, N.t, ref S[847]), dt_177));
_ = J.Set(self, N.burn, ref S[850], Lib.Max(0d, (J.N(J.Get(self, N.burn, ref S[849])) - J.N(dt_177))));
double k_179 = Lib.Min(1d, (J.N(J.Get(self, N.burn, ref S[851])) / 1.5d));
double f_180 = (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[852])) * 11d)) * 0.12d));
_ = J.M(J.Get(J.Get(self, N.flame, ref S[853]), N.scale, ref S[854]), N.set, ref S[855], (((3d * k_179) * f_180) + 0.01d), (((4.2d * k_179) * f_180) + 0.01d), 1d);
if (!J.T(J.Get(self, N.burn, ref S[856]))) { return default(Val);
}
if ((Lib.Random() < (J.N(dt_177) * 30d))) { _ = M_fx.spawn_19(J.M(v3_14, N.set, ref S[857], (J.Xn(J.Get(self, N.pos, ref S[858]), ref S[859]) + ((Lib.Random() - 0.5d) * 1.4d)), (J.Yn(J.Get(self, N.pos, ref S[860]), ref S[861]) + 1d), (J.Zn(J.Get(self, N.pos, ref S[862]), ref S[863]) + ((Lib.Random() - 0.5d) * 1.4d))), J.O(L2, ((Lib.Random() - 0.5d) * 0.6d), (5d + (Lib.Random() * 4d)), ((Lib.Random() - 0.5d) * 0.6d)), J.O(L10, ((Lib.Random() < 0.5d) ? 16756816d : 16769184d), 0.9d, 0.35d, 0.4d));
}
Val pl_181 = J.Get(G_178, N.player, ref S[864]);
if ((((Lib.Hypot((J.Xn(J.Get(pl_181, N.pos, ref S[873]), ref S[874]) - J.Xn(J.Get(self, N.pos, ref S[875]), ref S[876])), (J.Zn(J.Get(pl_181, N.pos, ref S[877]), ref S[878]) - J.Zn(J.Get(self, N.pos, ref S[879]), ref S[880]))) < 2.3d) && (J.Yn(J.Get(pl_181, N.pos, ref S[885]), ref S[886]) > (J.Yn(J.Get(self, N.pos, ref S[887]), ref S[888]) + 0.8d))) && (J.Yn(J.Get(pl_181, N.pos, ref S[894]), ref S[895]) < (J.Yn(J.Get(self, N.pos, ref S[896]), ref S[897]) + J.Gn(self, N.rise, ref S[898]))))) { _ = J.Set(pl_181, N.lift, ref S[900], Lib.Max(J.N(J.Get(pl_181, N.lift, ref S[899])), 10d));
}
return default(Val);
}
public static Val Sapling_28_ctor(Val self, Val pos_182, Val h_183, Val scene_184, Val G_185) { _ = J.Set(self, N.pos, ref S[902], J.M(pos_182, N.clone, ref S[901]));
_ = J.Set(self, N.h, ref S[903], h_183);
_ = J.Set(self, N.k, ref S[904], 0d);
_ = J.Set(self, N.life, ref S[905], 0d);
_ = J.Set(self, N.top, ref S[909], J.M(J.M(pos_182, N.clone, ref S[906]), N.setY, ref S[907], (J.Yn(pos_182, ref S[908]) + 0.8d)));
Val g_186 = (Val)new Three.Group();
_ = J.M(J.Get(g_186, N.position, ref S[910]), N.copy, ref S[911], pos_182);
_ = J.Set(self, N.stem, ref S[912], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.14d, 0.22d, 1d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 8018490d)))));
_ = J.M(J.Get(J.Get(self, N.stem, ref S[913]), N.geometry, ref S[914]), N.translate, ref S[915], 0d, 0.5d, 0d);
_ = J.Set(J.Get(self, N.stem, ref S[917]), N.castShadow, ref S[918], true);
_ = J.M(g_186, N.add, ref S[919], J.Get(self, N.stem, ref S[920]));
_ = J.Set(self, N.leafMat, ref S[921], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 9079402d, true))));
_ = J.Set(self, N.pad, ref S[922], (Val)new Three.Group());
_ = J.M(g_186, N.add, ref S[923], J.Get(self, N.pad, ref S[924]));
{ double i_187 = 0d;
for (; (i_187 < 5d); i_187++) { { double a_188 = ((i_187 / 5d) * 6.283d);
Val m_189 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.75d, 7d, 4d), J.Get(self, N.leafMat, ref S[925]));
_ = J.M(J.Get(m_189, N.scale, ref S[926]), N.set, ref S[927], 1d, 0.28d, 0.6d);
_ = J.M(J.Get(m_189, N.position, ref S[928]), N.set, ref S[929], (Lib.Cos(a_188) * 0.75d), 0d, (Lib.Sin(a_188) * 0.75d));
_ = J.Set(J.Get(m_189, N.rotation, ref S[931]), N.y, ref S[932], (-a_188));
_ = J.Set(m_189, N.castShadow, ref S[933], true);
_ = J.M(J.Get(self, N.pad, ref S[934]), N.add, ref S[935], m_189);
} } }
_ = J.M(scene_184, N.add, ref S[936], g_186);
_ = J.Set(self, N.obj, ref S[937], g_186);
_ = J.Set(self, N.plat, ref S[942], J.O(L14, J.X(pos_182, ref S[938]), J.Z(pos_182, ref S[939]), 1.45d, (J.Yn(pos_182, ref S[940]) + 0.6d), (J.Yn(pos_182, ref S[941]) + 0.1d), false, g_186));
_ = J.M(J.Get(G_185, N.platforms, ref S[943]), N.push, ref S[944], J.Get(self, N.plat, ref S[945]));
_ = J.M(self, N.set, ref S[946], 0d);
return default(Val);
}
public static Val Sapling_28_get_grown(Val self) { return (Val)((J.Gn(self, N.life, ref S[948]) > 0d));
}
public static Val Sapling_28_set(Val self, Val k_190) { double y_191 = (0.6d + ((J.N(J.Get(self, N.h, ref S[949])) - 0.6d) * J.N(k_190)));
_ = J.M(J.Get(J.Get(self, N.stem, ref S[950]), N.scale, ref S[951]), N.set, ref S[952], 1d, y_191, 1d);
_ = J.Set(J.Get(J.Get(self, N.pad, ref S[955]), N.position, ref S[956]), N.y, ref S[957], y_191);
_ = J.M(J.Get(J.Get(self, N.pad, ref S[958]), N.scale, ref S[959]), N.setScalar, ref S[960], (0.45d + (0.55d * J.N(k_190))));
_ = J.Set(J.Get(self, N.plat, ref S[964]), N.top, ref S[965], ((J.Yn(J.Get(self, N.pos, ref S[962]), ref S[963]) + y_191) + 0.12d));
_ = J.Set(J.Get(self, N.plat, ref S[969]), N.bottom, ref S[970], (J.N(J.Get(J.Get(self, N.plat, ref S[967]), N.top, ref S[968])) - 0.6d));
_ = J.Set(J.Get(self, N.plat, ref S[972]), N.solid, ref S[973], (J.N(k_190) > 0.15d));
_ = J.Set(J.Get(self, N.top, ref S[977]), N.y, ref S[978], (J.Yn(J.Get(self, N.pos, ref S[975]), ref S[976]) + y_191));
return default(Val);
}
public static Val Sapling_28_water(Val self, Val G_192) { bool was_193 = (J.Gn(self, N.life, ref S[980]) > 0d);
_ = J.Set(self, N.life, ref S[981], 30d);
if (!was_193) { _ = M_audio.sfx_20((Val)("pop"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[982]), J.O(L9, 22d, 10217594d, 4d, 0.6d, 0.4d, 2d));
_ = J.M(G_192, N.hintOnce, ref S[983], "sapling", "Thirsty saplings shoot up when watered, but only for a while. Fire withers them.", 8d);
}
return (Val)(true);
}
public static Val Sapling_28_wither(Val self) { if ((J.Gn(self, N.life, ref S[985]) <= 0d)) { return (Val)(false);
}
_ = J.Set(self, N.life, ref S[986], 0d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[987]), J.O(L1, 16d, 10518608d, 3d, 0.7d, 0.4d));
return (Val)(true);
}
public static Val Sapling_28_update(Val self, Val dt_194) { if ((J.Gn(self, N.life, ref S[989]) > 0d)) { _ = J.Set(self, N.life, ref S[991], (J.Gn(self, N.life, ref S[990]) - J.N(dt_194)));
}
double want_195 = ((J.Gn(self, N.life, ref S[993]) > 0d) ? 1d : 0d);
_ = J.Set(self, N.k, ref S[996], J.Add(J.Get(self, N.k, ref S[994]), (Val)(((want_195 - J.N(J.Get(self, N.k, ref S[995]))) * Lib.Min(1d, (J.N(dt_194) * (J.T(want_195) ? 3d : 1.2d)))))));
_ = J.M(self, N.set, ref S[997], J.Get(self, N.k, ref S[998]));
_ = J.M(J.Get(J.Get(self, N.leafMat, ref S[999]), N.color, ref S[1000]), N.setHex, ref S[1001], ((J.Gn(self, N.life, ref S[1003]) > 0d) ? ((J.Gn(self, N.life, ref S[1005]) < 5d) ? 12103776d : 7323466d) : 9079402d));
return default(Val);
}
public static Val Boulder_29_ctor(Val self, Val pos_196, Val home_197, Val scene_198, Val G_199) { _ = J.Set(self, N.pos, ref S[1007], J.M(pos_196, N.clone, ref S[1006]));
_ = J.Set(self, N.start, ref S[1009], J.M(pos_196, N.clone, ref S[1008]));
_ = J.Set(self, N.home, ref S[1011], J.M(home_197, N.clone, ref S[1010]));
_ = J.Set(self, N.vel, ref S[1012], (Val)new Three.Vector3());
_ = J.Set(self, N.r, ref S[1013], 1.05d);
Val geo_200 = (Val)new Three.DodecahedronGeometry(1.15d, 0d);
{ Val pa_201 = J.Get(J.Get(geo_200, N.attributes, ref S[1014]), N.position, ref S[1015]);
{ double i_202 = 0d;
for (; (i_202 < J.N(J.Get(pa_201, N.count, ref S[1017]))); i_202++) { { _ = J.M(pa_201, N.setY, ref S[1018], i_202, (J.N(J.M(pa_201, N.getY, ref S[1019], i_202)) * 0.82d));
} } }
_ = J.M(geo_200, N.computeVertexNormals, ref S[1020]);
}
_ = J.Set(self, N.mesh, ref S[1021], (Val)new Three.Mesh(geo_200, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 10130086d, true)))));
_ = J.Set(J.Get(self, N.mesh, ref S[1023]), N.castShadow, ref S[1024], true);
_ = J.Set(J.Get(self, N.mesh, ref S[1026]), N.receiveShadow, ref S[1027], true);
_ = J.M(scene_198, N.add, ref S[1028], J.Get(self, N.mesh, ref S[1029]));
_ = J.Set(self, N.plat, ref S[1037], J.O(L15, J.X(pos_196, ref S[1030]), J.Z(pos_196, ref S[1031]), J.Get(self, N.r, ref S[1032]), (J.Yn(pos_196, ref S[1033]) + 1.8d), J.Y(pos_196, ref S[1034]), J.Y(pos_196, ref S[1035]), true, J.Get(self, N.mesh, ref S[1036])));
_ = J.M(J.Get(G_199, N.platforms, ref S[1038]), N.push, ref S[1039], J.Get(self, N.plat, ref S[1040]));
_ = J.M(self, N.place, ref S[1041]);
return default(Val);
}
public static Val Boulder_29_push(Val self, Val fx_203, Val fz_204) { _ = J.M(J.Get(self, N.vel, ref S[1042]), N.set, ref S[1043], (J.N(fx_203) * 9d), 0d, (J.N(fz_204) * 9d));
_ = M_audio.sfx_20((Val)("terra"), default(Val));
return default(Val);
}
public static Val Boulder_29_place(Val self) { double gy_205 = M_world.groundAt_145(J.Xn(J.Get(self, N.pos, ref S[1044]), ref S[1045]), J.Zn(J.Get(self, N.pos, ref S[1046]), ref S[1047]), (J.Yn(J.Get(self, N.pos, ref S[1048]), ref S[1049]) + 2d));
if ((gy_205 > (-100000000d))) { _ = J.Set(J.Get(self, N.pos, ref S[1051]), N.y, ref S[1052], gy_205);
}
_ = J.M(J.Get(J.Get(self, N.mesh, ref S[1053]), N.position, ref S[1054]), N.set, ref S[1055], J.X(J.Get(self, N.pos, ref S[1056]), ref S[1057]), (J.Yn(J.Get(self, N.pos, ref S[1058]), ref S[1059]) + 0.9d), J.Z(J.Get(self, N.pos, ref S[1060]), ref S[1061]));
_ = Lib.Object_assign(J.Get(self, N.plat, ref S[1062]), J.O(L16, J.X(J.Get(self, N.pos, ref S[1063]), ref S[1064]), J.Z(J.Get(self, N.pos, ref S[1065]), ref S[1066]), (J.Yn(J.Get(self, N.pos, ref S[1067]), ref S[1068]) + 1.8d), J.Y(J.Get(self, N.pos, ref S[1069]), ref S[1070]), J.Y(J.Get(self, N.pos, ref S[1071]), ref S[1072])));
return default(Val);
}
public static Val Boulder_29_update(Val self, Val dt_206, Val G_207) { double nx_209 = default(double);
double nz_210 = default(double);
double sp_208 = Lib.Hypot(J.Xn(J.Get(self, N.vel, ref S[1073]), ref S[1074]), J.Zn(J.Get(self, N.vel, ref S[1075]), ref S[1076]));
if ((sp_208 < 0.05d)) { return default(Val);
}
nx_209 = (J.Xn(J.Get(self, N.pos, ref S[1077]), ref S[1078]) + (J.Xn(J.Get(self, N.vel, ref S[1079]), ref S[1080]) * J.N(dt_206)));
nz_210 = (J.Zn(J.Get(self, N.pos, ref S[1081]), ref S[1082]) + (J.Zn(J.Get(self, N.vel, ref S[1083]), ref S[1084]) * J.N(dt_206)));
double ny_211 = M_world.groundAt_145(nx_209, nz_210, (J.Yn(J.Get(self, N.pos, ref S[1085]), ref S[1086]) + 2d));
Val blocked_212 = (J.T(out Val t63, (Val)(((((ny_211 < (-100000000d)) || (ny_211 > (J.Yn(J.Get(self, N.pos, ref S[1089]), ref S[1090]) + 1d))) || (M_world.distToEdge_152(nx_209, nz_210) < 3d)) || (Lib.Hypot((nx_209 - J.Xn(J.Get(self, N.home, ref S[1095]), ref S[1096])), (nz_210 - J.Zn(J.Get(self, N.home, ref S[1097]), ref S[1098]))) > 15d)))) ? t63 : J.M(M_world.colliders_155, N.some, ref S[1099], J.F1((_54, c_213) => (Val)(((!J.T(J.Get(c_213, N.camOnly, ref S[1100])) && (J.N(J.Get(c_213, N.top, ref S[1104])) > (J.Yn(J.Get(self, N.pos, ref S[1105]), ref S[1106]) + 0.5d))) && ((Math.Pow((nx_209 - J.Xn(c_213, ref S[1111])), 2d) + Math.Pow((nz_210 - J.Zn(c_213, ref S[1112])), 2d)) < Math.Pow((J.Gn(c_213, N.r, ref S[1113]) + J.Gn(self, N.r, ref S[1114])), 2d)))))));
if (J.T(blocked_212)) { _ = J.M(J.Get(self, N.vel, ref S[1115]), N.multiplyScalar, ref S[1116], (-0.2d));
if ((Lib.Hypot(J.Xn(J.Get(self, N.vel, ref S[1121]), ref S[1122]), J.Zn(J.Get(self, N.vel, ref S[1123]), ref S[1124])) < 0.6d)) { _ = J.M(J.Get(self, N.vel, ref S[1125]), N.set, ref S[1126], 0d, 0d, 0d);
}
return default(Val);
}
_ = J.Set(J.Get(self, N.pos, ref S[1128]), N.x, ref S[1129], nx_209);
_ = J.Set(J.Get(self, N.pos, ref S[1131]), N.z, ref S[1132], nz_210);
_ = J.Set(J.Tmp(out Val t68, J.Get(J.Get(self, N.mesh, ref S[1133]), N.rotation, ref S[1134])), N.x, ref S[1139], (J.Xn(t68, ref S[1135]) + ((J.Zn(J.Get(self, N.vel, ref S[1136]), ref S[1137]) * J.N(dt_206)) / J.Gn(self, N.r, ref S[1138]))));
_ = J.Set(J.Tmp(out Val t69, J.Get(J.Get(self, N.mesh, ref S[1140]), N.rotation, ref S[1141])), N.z, ref S[1146], (J.Zn(t69, ref S[1142]) - ((J.Xn(J.Get(self, N.vel, ref S[1143]), ref S[1144]) * J.N(dt_206)) / J.Gn(self, N.r, ref S[1145]))));
{ Arr t70 = J.It(J.Get(J.Get(G_207, N.quests, ref S[1147]), N.plates, ref S[1148])); for (int it70 = 0; it70 < t70.n; it70++) { Val ps_214 = t70.a[it70];
{ { Arr t71 = J.It(J.Get(ps_214, N.plates, ref S[1149])); for (int it71 = 0; it71 < t71.n; it71++) { Val pl_215 = t71.a[it71];
{ if (((Lib.Hypot((J.Xn(J.Get(pl_215, N.pos, ref S[1158]), ref S[1159]) - J.Xn(J.Get(self, N.pos, ref S[1160]), ref S[1161])), (J.Zn(J.Get(pl_215, N.pos, ref S[1162]), ref S[1163]) - J.Zn(J.Get(self, N.pos, ref S[1164]), ref S[1165]))) < 1.2d) && (sp_208 < 8d))) { _ = J.M(J.Get(self, N.vel, ref S[1166]), N.multiplyScalar, ref S[1167], 0.2d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
}
} } }
} } }
_ = J.M(J.Get(self, N.vel, ref S[1168]), N.multiplyScalar, ref S[1169], Lib.Max(0d, (1d - (J.N(dt_206) * 2.2d))));
if ((sp_208 < 0.4d)) { _ = J.M(J.Get(self, N.vel, ref S[1170]), N.set, ref S[1171], 0d, 0d, 0d);
}
_ = J.M(self, N.place, ref S[1172]);
if ((Lib.Random() < (J.N(dt_206) * 20d))) { _ = M_fx.spawn_19(J.M(v3_14, N.set, ref S[1173], J.X(J.Get(self, N.pos, ref S[1174]), ref S[1175]), (J.Yn(J.Get(self, N.pos, ref S[1176]), ref S[1177]) + 0.1d), J.Z(J.Get(self, N.pos, ref S[1178]), ref S[1179])), J.O(L2, ((Lib.Random() - 0.5d) * 2d), 1d, ((Lib.Random() - 0.5d) * 2d)), J.O(L3, 14272936d, 0.5d, 0.35d));
}
return default(Val);
}
public static Val Quests_30_ctor(Val self, Val G_216) { Val s_217 = default(Val);
Val stone_225 = default(Val);
_ = J.Set(self, N.G, ref S[1180], G_216);
s_217 = J.Get(G_216, N.scene, ref S[1181]);
_ = J.Set(self, N.blossoms, ref S[1182], (Val)J.O0());
_ = J.Set(self, N.groups, ref S[1183], J.A());
_ = J.Set(self, N.plates, ref S[1184], J.A());
_ = J.Set(self, N.nests, ref S[1185], J.A());
_ = J.Set(self, N.runs, ref S[1186], J.A());
_ = J.Set(self, N.charges, ref S[1187], J.A());
_ = J.Set(self, N.summits, ref S[1188], J.A());
_ = J.Set(self, N.kindling, ref S[1189], J.A());
_ = J.Set(self, N.saplings, ref S[1190], J.A());
_ = J.Set(self, N.boulders, ref S[1191], J.A());
Val B_218(string id_228, string isle_229, Val pos_230) { _ = J.SetK(J.Get(self, N.blossoms, ref S[1193]), id_228, J.New((Val)Blossom_17, id_228, isle_229, pos_230, s_217));
return default(Val);
}
Val C_219(string kind_231, string id_232, double lx_233, double lz_234, double hold_235) { Val c_236 = J.New((Val)Charge_19, kind_231, M_world.P_148((Val)(id_232), lx_233, lz_234, 0d), hold_235, s_217);
_ = J.M(J.Get(self, N.charges, ref S[1194]), N.push, ref S[1195], c_236);
return c_236;
}
Val group_220(string id_237, string isle_238, Val list_239, Val bpos_240) { _ = B_218(id_237, isle_238, bpos_240);
_ = J.M(J.Get(self, N.groups, ref S[1196]), N.push, ref S[1197], J.New((Val)ChargeGroup_20, id_237, list_239, J.F2((_59, g_241, q_242) => J.M(self, N.solve, ref S[1198], id_237, q_242))));
return default(Val);
}
Val plates_221(string id_243, string isle_244, Val spots_245, Val cage_246) { _ = B_218(id_243, isle_244, J.M(J.M(cage_246, N.clone, ref S[1199]), N.setY, ref S[1200], (J.Yn(cage_246, ref S[1201]) + 1.3d)));
_ = J.M(J.Get(self, N.plates, ref S[1202]), N.push, ref S[1203], J.New((Val)PlateSet_22, id_243, J.M(spots_245, N.map, ref S[1204], J.F1((_61, p61_0) => { Val i_247 = J.At(p61_0, 0d);
Val x_248 = J.At(p61_0, 1d);
Val z_249 = J.At(p61_0, 2d);
return J.New((Val)Plate_21, M_world.P_148(i_247, J.N(x_248), J.N(z_249), 0d), s_217); })), cage_246, s_217, J.F2((_62, g_250, q_251) => J.M(self, N.solve, ref S[1205], id_243, q_251))));
return default(Val);
}
Val nest_222(string id_252, string isle_253, Val pos_254) { _ = B_218(id_252, isle_253, J.M(J.M(pos_254, N.clone, ref S[1206]), N.setY, ref S[1207], (J.Yn(pos_254, ref S[1208]) + 1.4d)));
_ = J.M(J.Get(self, N.nests, ref S[1209]), N.push, ref S[1210], J.New((Val)GloomNest_23, id_252, isle_253, pos_254, s_217));
return default(Val);
}
Val run_223(string id_255, string isle_256, Val start_257, Val rings_258, double limit_259) { _ = B_218(id_255, isle_256, J.M(J.M(start_257, N.clone, ref S[1211]), N.setY, ref S[1212], (J.Yn(start_257, ref S[1213]) + 3.2d)));
_ = J.M(J.Get(self, N.runs, ref S[1214]), N.push, ref S[1215], J.New((Val)RingRun_25, id_255, start_257, rings_258, limit_259, s_217));
return default(Val);
}
Val R_224(string id_260, double lx_261, double lz_262, double up_263) => M_world.P_148((Val)(id_260), lx_261, lz_262, up_263);
_ = group_220("main-torch", "main", J.A(C_219("fire", "main", 34d, (-2d), 9d), C_219("fire", "main", 42d, (-14d), 9d), C_219("fire", "main", 28d, (-18d), 9d)), M_world.P_148((Val)("main"), 35d, (-11d), 1.4d));
_ = plates_221("main-plates", "main", J.A(J.A("main", (-30d), 20d), J.A("main", (-38d), 10d)), M_world.P_148((Val)("main"), (-42d), 22d, 0d));
_ = J.M(J.Get(self, N.boulders, ref S[1216]), N.push, ref S[1217], J.New((Val)Boulder_29, M_world.P_148((Val)("main"), (-26d), 14d, 0d), M_world.P_148((Val)("main"), (-30d), 18d, 0d), s_217, G_216));
_ = run_223("main-run", "main", M_world.P_148((Val)("main"), (-10d), 8d, 0d), J.A(R_224("main", (-16d), 2d, 1.6d), R_224("main", (-20d), (-4d), 2.2d), R_224("main", (-26d), (-8d), 3d), R_224("main", (-34d), (-12d), 1.5d), R_224("main", (-40d), (-4d), 2d), R_224("main", (-34d), 6d, 2d), R_224("main", (-22d), 10d, 2d)), 18d);
_ = group_220("mist-wheel", "mist", J.A(C_219("wind", "mist", 30d, 4d, 7d), C_219("wind", "mist", 37d, 14d, 7d), C_219("wind", "mist", 26d, 18d, 7d)), M_world.P_148((Val)("mist"), 31d, 12d, 1.4d));
_ = nest_222("mist-nest", "mist", M_world.P_148((Val)("mist"), 4d, (-36d), 0d));
_ = group_220("mist-basin", "mist", J.A(C_219("water", "mist", (-32d), (-12d), 9d), C_219("water", "mist", (-28d), (-24d), 9d), C_219("water", "mist", (-38d), (-22d), 9d)), M_world.P_148((Val)("mist"), (-33d), (-19d), 1.4d));
_ = run_223("gale-run", "gale", M_world.P_148((Val)("gale"), 26d, (-12d), 0d), J.A(R_224("gale", 16d, (-14d), 1.6d), R_224("gale", 4d, (-14d), 2d), R_224("gale", (-7d), (-9d), 6d), R_224("gale", (-7d), (-9d), 13d), R_224("gc1", 0d, 0d, 5d), R_224("gale", (-24d), (-4d), 6d), R_224("gale", (-16d), 6d, 2d)), 26d);
_ = plates_221("gale-plates", "gale", J.A(J.A("gale", (-18d), 24d), J.A("gale", (-30d), 6d)), M_world.P_148((Val)("gale"), (-32d), 20d, 0d));
_ = group_220("dusk-torch", "dusk", J.A(C_219("fire", "dusk", (-30d), 24d, 12d), C_219("fire", "dusk", (-20d), 20d, 12d), C_219("fire", "dusk", (-26d), 33d, 12d)), M_world.P_148((Val)("dusk"), (-25d), 26d, 1.4d));
_ = nest_222("dusk-nest", "dusk", M_world.P_148((Val)("dusk"), 22d, (-28d), 0d));
_ = group_220("hush-mix", "hush", J.A(C_219("fire", "hush", 22d, 4d, 10d), C_219("water", "hush", 27d, 13d, 10d), C_219("fire", "hush", 17d, 17d, 10d), C_219("wind", "hush", 12d, 8d, 10d)), M_world.P_148((Val)("hush"), 20d, 11d, 1.4d));
_ = run_223("hush-run", "hush", M_world.P_148((Val)("hush"), (-24d), 8d, 0d), J.A(R_224("hush", (-18d), 18d, 1.6d), R_224("hush", (-4d), 26d, 1.8d), R_224("hush", 12d, 24d, 2d), R_224("hush", 24d, 12d, 2.4d), R_224("hush", 26d, (-6d), 2d), R_224("hush", 14d, (-22d), 2d), R_224("hush", (-6d), (-26d), 2d), R_224("hush", (-22d), (-14d), 2d)), 34d);
stone_225 = stoneMat_15();
Val slab_226(double x_264, double y_265, double z_266, double r_267, double h_268, double rot_269) { Val m_270 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((r_267 * 1.9d), h_268, (r_267 * 1.9d)), stone_225);
_ = J.M(J.Get(m_270, N.position, ref S[1218]), N.set, ref S[1219], x_264, (y_265 - (h_268 / 2d)), z_266);
_ = J.Set(J.Get(m_270, N.rotation, ref S[1221]), N.y, ref S[1222], rot_269);
_ = J.Set(m_270, N.castShadow, ref S[1223], true);
_ = J.Set(m_270, N.receiveShadow, ref S[1224], true);
_ = J.M(s_217, N.add, ref S[1225], m_270);
Val pf_271 = J.O(L14, x_264, z_266, r_267, y_265, (y_265 - h_268), true, m_270);
_ = J.M(J.Get(G_216, N.platforms, ref S[1226]), N.push, ref S[1227], pf_271);
return pf_271;
}
Val summit_227(string id_272, string isle_273, Val pos_274, double r_275) { _ = B_218(id_272, isle_273, J.M(J.M(pos_274, N.clone, ref S[1228]), N.setY, ref S[1229], (J.Yn(pos_274, ref S[1230]) + 1.3d)));
_ = J.M(J.Get(self, N.summits, ref S[1231]), N.push, ref S[1232], J.New((Val)Summit_26, id_272, pos_274, r_275));
return default(Val);
}
{ Val T_276 = M_world.P_148((Val)("main"), (-14d), (-28d), 0d);
double a0_277 = Lib.Atan2(28d, 14d);
double H_278 = 13d;
double by_279 = J.Yn(T_276, ref S[1233]);
Val geo_280 = (Val)new Three.CylinderGeometry(2.5d, 2.9d, (H_278 + 2d), 10d, 6d);
_ = J.M(geo_280, N.translate, ref S[1234], 0d, (((H_278 + 2d) / 2d) - 2d), 0d);
{ Val pa_283 = J.Get(J.Get(geo_280, N.attributes, ref S[1235]), N.position, ref S[1236]);
{ double i_284 = 0d;
for (; (i_284 < J.N(J.Get(pa_283, N.count, ref S[1238]))); i_284++) { { double x_285 = J.N(J.M(pa_283, N.getX, ref S[1239], i_284));
double y_286 = J.N(J.M(pa_283, N.getY, ref S[1240], i_284));
double z_287 = J.N(J.M(pa_283, N.getZ, ref S[1241], i_284));
double k_288 = ((1d + (Lib.Sin(((x_285 * 4.1d) + (y_286 * 1.7d))) * 0.04d)) + (Lib.Sin(((z_287 * 3.3d) - (y_286 * 2.2d))) * 0.04d));
_ = J.M(pa_283, N.setX, ref S[1242], i_284, (x_285 * k_288));
_ = J.M(pa_283, N.setZ, ref S[1243], i_284, (z_287 * k_288));
} } }
_ = J.M(geo_280, N.computeVertexNormals, ref S[1244]);
}
Val tw_281 = (Val)new Three.Mesh(geo_280, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 9077394d, true))));
_ = J.M(J.Get(tw_281, N.position, ref S[1245]), N.set, ref S[1246], J.X(T_276, ref S[1247]), by_279, J.Z(T_276, ref S[1248]));
_ = J.Set(J.Get(tw_281, N.userData, ref S[1250]), N.look, ref S[1251], "brick");
_ = J.Set(tw_281, N.castShadow, ref S[1252], true);
_ = J.Set(tw_281, N.receiveShadow, ref S[1253], true);
_ = J.M(s_217, N.add, ref S[1254], tw_281);
{ double i_289 = 0d;
for (; (i_289 < 10d); i_289++) { { if (((i_289 == 3d) || (i_289 == 7d))) { continue;
}
double a_290 = ((i_289 / 10d) * 6.283d);
Val m_291 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.9d, 0.8d, 0.6d), stone_225);
_ = J.M(J.Get(m_291, N.position, ref S[1255]), N.set, ref S[1256], (Lib.Cos(a_290) * 2.25d), (H_278 + 0.4d), (Lib.Sin(a_290) * 2.25d));
_ = J.Set(J.Get(m_291, N.rotation, ref S[1258]), N.y, ref S[1259], (-a_290));
_ = J.Set(m_291, N.castShadow, ref S[1260], true);
_ = J.M(tw_281, N.add, ref S[1261], m_291);
} } }
_ = J.M(J.Get(G_216, N.platforms, ref S[1262]), N.push, ref S[1263], J.O(L14, J.X(T_276, ref S[1264]), J.Z(T_276, ref S[1265]), 2.7d, (by_279 + H_278), (by_279 - 2d), true, tw_281));
_ = J.M(M_world.colliders_155, N.push, ref S[1266], J.O(L17, J.X(T_276, ref S[1267]), J.Z(T_276, ref S[1268]), 2.6d, (by_279 + H_278), true));
{ double k_292 = 0d;
for (; (k_292 < 6d); k_292++) { { double a_293 = ((a0_277 + 0.55d) + (k_292 * 0.87d));
_ = slab_226((J.Xn(T_276, ref S[1269]) + (Lib.Cos(a_293) * 4.1d)), ((by_279 + 6d) + (k_292 * 1.2d)), (J.Zn(T_276, ref S[1270]) + (Lib.Sin(a_293) * 4.1d)), 1.4d, 0.55d, (-a_293));
} } }
{ double k_294 = 0d;
for (; (k_294 < 3d); k_294++) { { double a_295 = ((a0_277 + 0.4d) - (k_294 * 0.6d));
double r_296 = (4.6d + (k_294 * 0.7d));
Val m_297 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 0.5d, 1.4d), stone_225);
double gx_298 = (J.Xn(T_276, ref S[1271]) + (Lib.Cos(a_295) * r_296));
double gz_299 = (J.Zn(T_276, ref S[1272]) + (Lib.Sin(a_295) * r_296));
_ = J.M(J.Get(m_297, N.position, ref S[1273]), N.set, ref S[1274], gx_298, (M_world.groundAt_145(gx_298, gz_299, (by_279 + 4d)) + 0.2d), gz_299);
_ = J.M(J.Get(m_297, N.rotation, ref S[1275]), N.set, ref S[1276], (0.2d * k_294), a_295, 0.3d);
_ = J.Set(m_297, N.castShadow, ref S[1277], true);
_ = J.M(s_217, N.add, ref S[1278], m_297);
} } }
Val kp_282 = (Val)new Three.Vector3((J.Xn(T_276, ref S[1279]) + (Lib.Cos((a0_277 + 0.35d)) * 6.4d)), 0d, (J.Zn(T_276, ref S[1280]) + (Lib.Sin((a0_277 + 0.35d)) * 6.4d)));
_ = J.Set(kp_282, N.y, ref S[1283], M_world.groundAt_145(J.Xn(kp_282, ref S[1281]), J.Zn(kp_282, ref S[1282]), (by_279 + 4d)));
_ = J.M(J.Get(self, N.kindling, ref S[1284]), N.push, ref S[1285], J.New((Val)Kindling_27, kp_282, ((by_279 + 7.8d) - J.Yn(kp_282, ref S[1286])), s_217));
_ = summit_227("main-tower", "main", (Val)new Three.Vector3(J.X(T_276, ref S[1287]), (by_279 + H_278), J.Z(T_276, ref S[1288])), 2.6d);
}
{ Val TR_300 = default(Val);
Val u_302 = default(Val);
Val side_303 = default(Val);
TR_300 = M_world.P_148((Val)("mist"), (-14d), (-27d), 0d);
Val C0_301 = M_world.P_148((Val)("mist"), 0d, 0d, 0d);
u_302 = J.M((Val)new Three.Vector3((J.Xn(C0_301, ref S[1289]) - J.Xn(TR_300, ref S[1290])), 0d, (J.Zn(C0_301, ref S[1291]) - J.Zn(TR_300, ref S[1292]))), N.normalize, ref S[1293]);
side_303 = (Val)new Three.Vector3((-J.Zn(u_302, ref S[1294])), 0d, J.X(u_302, ref S[1295]));
double H_304 = 9d;
Val trunk_305 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.95d, 1.5d, (H_304 + 1d), 8d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 6965808d, true))));
_ = J.M(J.Get(trunk_305, N.position, ref S[1296]), N.set, ref S[1297], J.X(TR_300, ref S[1298]), ((J.Yn(TR_300, ref S[1299]) + ((H_304 + 1d) / 2d)) - 1d), J.Z(TR_300, ref S[1300]));
_ = J.Set(trunk_305, N.castShadow, ref S[1301], true);
_ = J.M(s_217, N.add, ref S[1302], trunk_305);
Val leaf_306 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 5214014d, true)));
{ double i_307 = 0d;
for (; (i_307 < 11d); i_307++) { { double a_308 = (((i_307 / 8d) * 6.283d) + ((i_307 > 7d) ? 0.4d : 0d));
double r_309 = ((i_307 == 0d) ? 0d : ((i_307 > 7d) ? 1.4d : 2.5d));
double up_310 = ((i_307 > 7d) ? 1.1d : 0d);
Val m_311 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(((i_307 == 0d) ? 2.4d : ((i_307 > 7d) ? 1.5d : 1.8d)), 1d), leaf_306);
_ = J.Set(J.Get(m_311, N.scale, ref S[1304]), N.y, ref S[1305], 0.5d);
_ = J.M(J.Get(m_311, N.position, ref S[1306]), N.set, ref S[1307], (J.Xn(TR_300, ref S[1308]) + (Lib.Cos(a_308) * r_309)), ((((J.Yn(TR_300, ref S[1309]) + H_304) - 0.75d) - ((i_307 % 2d) * 0.35d)) + up_310), (J.Zn(TR_300, ref S[1310]) + (Lib.Sin(a_308) * r_309)));
_ = J.Set(m_311, N.castShadow, ref S[1311], true);
_ = J.Set(m_311, N.receiveShadow, ref S[1312], true);
_ = J.M(s_217, N.add, ref S[1313], m_311);
} } }
{ double i_312 = 0d;
for (; (i_312 < 4d); i_312++) { { double a_313 = ((i_312 * 1.57d) + 0.5d);
Val br_314 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.18d, 0.32d, 3.2d, 5d), J.Get(trunk_305, N.material, ref S[1314]));
_ = J.M(J.Get(br_314, N.position, ref S[1315]), N.set, ref S[1316], (J.Xn(TR_300, ref S[1317]) + (Lib.Cos(a_313) * 1.1d)), ((J.Yn(TR_300, ref S[1318]) + H_304) - 2.4d), (J.Zn(TR_300, ref S[1319]) + (Lib.Sin(a_313) * 1.1d)));
_ = J.M(J.Get(br_314, N.rotation, ref S[1320]), N.set, ref S[1321], (Lib.Sin(a_313) * 0.7d), 0d, ((-Lib.Cos(a_313)) * 0.7d));
_ = J.M(s_217, N.add, ref S[1322], br_314);
} } }
_ = J.M(J.Get(G_216, N.platforms, ref S[1323]), N.push, ref S[1324], J.O(L18, J.X(TR_300, ref S[1325]), J.Z(TR_300, ref S[1326]), 3d, (J.Yn(TR_300, ref S[1327]) + H_304), ((J.Yn(TR_300, ref S[1328]) + H_304) - 1.2d), true));
_ = J.M(M_world.colliders_155, N.push, ref S[1329], J.O(L6, J.X(TR_300, ref S[1330]), J.Z(TR_300, ref S[1331]), 1.2d, ((J.Yn(TR_300, ref S[1332]) + H_304) - 1.3d)));
_ = J.M(J.A(6.9d, 4.6d, 2.3d), N.forEach, ref S[1333], J.F2((_68, h_315, k_316) => { double d_317 = (4.4d + (J.N(k_316) * 3d));
Val q_318 = J.M(J.M(J.M(TR_300, N.clone, ref S[1334]), N.addScaledVector, ref S[1335], u_302, d_317), N.addScaledVector, ref S[1336], side_303, (J.Eq(k_316, (Val)(1d)) ? 0.9d : 0d));
_ = J.Set(q_318, N.y, ref S[1340], M_world.groundAt_145(J.Xn(q_318, ref S[1337]), J.Zn(q_318, ref S[1338]), (J.Yn(TR_300, ref S[1339]) + 4d)));
_ = J.M(J.Get(self, N.saplings, ref S[1341]), N.push, ref S[1342], J.New((Val)Sapling_28, q_318, J.Add(h_315, (Val)((J.Yn(TR_300, ref S[1343]) - J.Yn(q_318, ref S[1344])))), s_217, G_216));
return default(Val);
}));
_ = summit_227("mist-grove", "mist", (Val)new Three.Vector3(J.X(TR_300, ref S[1345]), (J.Yn(TR_300, ref S[1346]) + H_304), J.Z(TR_300, ref S[1347])), 2.8d);
}
{ Val home_319 = M_world.P_148((Val)("gale"), (-18d), (-21d), 0d);
_ = plates_221("gale-boulders", "gale", J.A(J.A("gale", (-23d), (-26d)), J.A("gale", (-12d), (-27d))), M_world.P_148((Val)("gale"), (-17.5d), (-22d), 0d));
_ = J.M(J.Get(self, N.boulders, ref S[1348]), N.push, ref S[1349], J.New((Val)Boulder_29, M_world.P_148((Val)("gale"), (-23d), (-19d), 0d), home_319, s_217, G_216), J.New((Val)Boulder_29, M_world.P_148((Val)("gale"), (-12d), (-20d), 0d), home_319, s_217, G_216));
}
_ = group_220("dusk-bowls", "dusk", J.A(C_219("bowl", "dusk", 10d, 8d, 5d), C_219("bowl", "dusk", 14d, 8d, 5d), C_219("bowl", "dusk", 18d, 8d, 5d), C_219("bowl", "dusk", 18d, 12d, 5d), C_219("bowl", "dusk", 18d, 16d, 5d)), M_world.P_148((Val)("dusk"), 13d, 13d, 1.4d));
_ = J.Set(self, N.all, ref S[1351], Lib.Object_values(J.Get(self, N.blossoms, ref S[1350])));
return default(Val);
}
public static Val Quests_30_restore(Val self) { Val st_320 = J.Get(J.Get(self, N.G, ref S[1352]), N.state, ref S[1353]);
{ Arr t77 = J.Walk(J.Get(self, N.blossoms, ref S[1354])); for (int it77 = 0; it77 < t77.n; it77++) { string id_321 = J.S(t77.a[it77]);
{ if (J.T(J.GetK(J.Get(st_320, N.blossoms, ref S[1355]), id_321))) { _ = J.M(J.GetK(J.Get(self, N.blossoms, ref S[1356]), id_321), N.take, ref S[1357]);
}
} } }
{ Arr t78 = J.It(J.Get(self, N.groups, ref S[1358])); for (int it78 = 0; it78 < t78.n; it78++) { Val g_322 = t78.a[it78];
{ if (J.T(J.GetK(J.Get(st_320, N.solved, ref S[1359]), J.Get(g_322, N.id, ref S[1360])))) { _ = J.M(g_322, N.solve, ref S[1361], J.Get(self, N.G, ref S[1362]), true);
}
} } }
{ Arr t79 = J.It(J.Get(self, N.plates, ref S[1363])); for (int it79 = 0; it79 < t79.n; it79++) { Val p_323 = t79.a[it79];
{ if (J.T(J.GetK(J.Get(st_320, N.solved, ref S[1364]), J.Get(p_323, N.id, ref S[1365])))) { _ = J.M(p_323, N.solve, ref S[1366], J.Get(self, N.G, ref S[1367]), true);
}
} } }
{ Arr t80 = J.It(J.Get(self, N.nests, ref S[1368])); for (int it80 = 0; it80 < t80.n; it80++) { Val n_324 = t80.a[it80];
{ if (J.T(J.GetK(J.Get(st_320, N.solved, ref S[1369]), J.Get(n_324, N.id, ref S[1370])))) { _ = J.M(n_324, N.kill, ref S[1371], J.Get(self, N.G, ref S[1372]), true);
}
} } }
{ Arr t81 = J.It(J.Get(self, N.summits, ref S[1373])); for (int it81 = 0; it81 < t81.n; it81++) { Val m_325 = t81.a[it81];
{ if (J.T(J.GetK(J.Get(st_320, N.solved, ref S[1374]), J.Get(m_325, N.id, ref S[1375])))) { _ = J.Set(m_325, N.done, ref S[1376], true);
}
} } }
return default(Val);
}
public static Val Quests_30_solve(Val self, Val id_326, Val quiet_327) { Val G_328 = J.Get(self, N.G, ref S[1377]);
Val st_329 = J.Get(G_328, N.state, ref S[1378]);
Val b_330 = J.GetK(J.Get(self, N.blossoms, ref S[1379]), id_326);
if ((!J.T(quiet_327) && !J.T(J.GetK(J.Get(st_329, N.solved, ref S[1380]), id_326)))) { _ = J.SetK(J.Get(st_329, N.solved, ref S[1382]), id_326, 1d);
_ = J.M(J.Get(G_328, N.ui, ref S[1383]), N.banner, ref S[1384], "a trial is solved", "Heart Blossom", "Something pink has opened nearby");
_ = J.M(G_328, N.save, ref S[1385]);
}
_ = J.SetK(J.Get(st_329, N.solved, ref S[1387]), id_326, 1d);
if ((J.T(b_330) && !J.T(J.GetK(J.Get(st_329, N.blossoms, ref S[1388]), id_326)))) { _ = J.M(b_330, N.show, ref S[1389], quiet_327);
}
return default(Val);
}
public static Val Quests_30_onBlossom(Val self, Val b_331) { Val G_332 = J.Get(self, N.G, ref S[1390]);
Val st_333 = J.Get(G_332, N.state, ref S[1391]);
if (J.T(J.Get(b_331, N.taken, ref S[1392]))) { return default(Val);
}
_ = J.M(b_331, N.take, ref S[1393]);
_ = J.SetK(J.Get(st_333, N.blossoms, ref S[1396]), J.Get(b_331, N.id, ref S[1395]), 1d);
Val n_334 = J.M(self, N.count, ref S[1397]);
_ = M_audio.sfx_20((Val)("spark"), default(Val));
_ = M_audio.sfx_20((Val)("wisp"), default(Val));
_ = M_fx.burst_22(J.Get(b_331, N.pos, ref S[1398]), J.O(L1, 70d, 16752324d, 8d, 1.2d, 0.6d));
_ = J.M(G_332, N.addMotes, ref S[1399], 10d);
if (((J.N(n_334) % BLOSSOMS_PER_HEART_16) == 0d)) { _ = J.Set(st_333, N.maxHp, ref S[1401], (J.Gn(st_333, N.maxHp, ref S[1400]) + 1d));
_ = J.Set(J.Get(G_332, N.player, ref S[1404]), N.maxHp, ref S[1405], J.Get(st_333, N.maxHp, ref S[1403]));
_ = J.Set(J.Get(G_332, N.player, ref S[1408]), N.hp, ref S[1409], J.Get(st_333, N.maxHp, ref S[1407]));
_ = J.M(J.Get(G_332, N.ui, ref S[1410]), N.banner, ref S[1411], "heart blossoms", string.Concat(J.S(n_334), " of ", J.S(J.Len(J.Get(self, N.all, ref S[1412])))), "One more heart");
} else { _ = J.M(J.Get(G_332, N.ui, ref S[1413]), N.hint, ref S[1414], string.Concat(new string[] { "Heart blossom &nbsp; ", J.S(n_334), " / ", J.S(J.Len(J.Get(self, N.all, ref S[1415]))), " &nbsp;&middot;&nbsp; ", J.S((BLOSSOMS_PER_HEART_16 - (J.N(n_334) % BLOSSOMS_PER_HEART_16))), " more for a new heart" }), 6d);
}
_ = J.M(G_332, N.save, ref S[1416]);
return default(Val);
}
public static Val Quests_30_count(Val self) { return (Val)(J.KeyN(J.Get(J.Get(J.Get(self, N.G, ref S[1417]), N.state, ref S[1418]), N.blossoms, ref S[1419])));
}
public static Val Quests_30_countOn(Val self, Val isle_335) { return J.A(J.Len(J.M(J.Get(self, N.all, ref S[1420]), N.filter, ref S[1421], J.F1((_74, b_336) => (J.T(out Val t87, (Val)(J.Eq(J.Get(b_336, N.isle, ref S[1422]), isle_335))) ? J.Get(b_336, N.taken, ref S[1423]) : t87)))), J.Len(J.M(J.Get(self, N.all, ref S[1424]), N.filter, ref S[1425], J.F1((_75, b_337) => (Val)(J.Eq(J.Get(b_337, N.isle, ref S[1426]), isle_335))))));
}
public static Val Quests_30_fireAt(Val self, Val pos_338, Val r_339, Val dmg_340) { bool hit_341 = false;
{ Arr t88 = J.It(J.Get(self, N.charges, ref S[1427])); for (int it88 = 0; it88 < t88.n; it88++) { Val c_342 = t88.a[it88];
{ if ((!J.T(J.Get(J.Get(c_342, N.group, ref S[1428]), N.done, ref S[1429])) && (J.N(J.M(J.Get(c_342, N.top, ref S[1432]), N.distanceTo, ref S[1433], pos_338)) < J.N(J.Add(r_339, (Val)(1.3d)))))) { if ((J.Eq(J.Get(c_342, N.kind, ref S[1434]), (Val)("fire")) || J.Eq(J.Get(c_342, N.kind, ref S[1435]), (Val)("bowl")))) { if (J.T(J.M(c_342, N.fill, ref S[1436], J.Get(self, N.G, ref S[1437])))) { _ = (hit_341 = true);
}
} else if ((J.Eq(J.Get(c_342, N.kind, ref S[1438]), (Val)("water")) && J.T(J.Get(c_342, N.lit, ref S[1439])))) { _ = J.M(c_342, N.@out, ref S[1440], J.Get(self, N.G, ref S[1441]));
_ = (hit_341 = true);
}

}
} } }
{ Arr t89 = J.It(J.Get(self, N.kindling, ref S[1442])); for (int it89 = 0; it89 < t89.n; it89++) { Val k_343 = t89.a[it89];
{ if (((J.N(J.M(J.Get(k_343, N.top, ref S[1445]), N.distanceTo, ref S[1446], pos_338)) < J.N(J.Add(r_339, (Val)(1.6d)))) && J.T(J.M(k_343, N.ignite, ref S[1447], J.Get(self, N.G, ref S[1448]))))) { _ = (hit_341 = true);
}
} } }
{ Arr t90 = J.It(J.Get(self, N.saplings, ref S[1449])); for (int it90 = 0; it90 < t90.n; it90++) { Val p_344 = t90.a[it90];
{ if (((J.N(J.M(J.Get(p_344, N.top, ref S[1452]), N.distanceTo, ref S[1453], pos_338)) < J.N(J.Add(r_339, (Val)(1.4d)))) && J.T(J.M(p_344, N.wither, ref S[1454])))) { _ = (hit_341 = true);
}
} } }
if (J.T(dmg_340)) { { Arr t91 = J.It(J.Get(self, N.nests, ref S[1455])); for (int it91 = 0; it91 < t91.n; it91++) { Val n_345 = t91.a[it91];
{ if ((!J.T(J.Get(n_345, N.dead, ref S[1456])) && (J.N(J.M(J.Get(n_345, N.top, ref S[1459]), N.distanceTo, ref S[1460], pos_338)) < J.N(J.Add(r_339, (Val)(2d)))))) { _ = J.M(n_345, N.damage, ref S[1461], dmg_340, J.Get(self, N.G, ref S[1462]));
_ = (hit_341 = true);
}
} } }
}
return (Val)(hit_341);
}
public static Val Quests_30_waterAt(Val self, Val pos_346, Val r_347) { bool hit_348 = false;
bool near_349(Val q_350, Val rr_351) => ((Lib.Hypot((J.Xn(q_350, ref S[1467]) - J.Xn(pos_346, ref S[1468])), (J.Zn(q_350, ref S[1469]) - J.Zn(pos_346, ref S[1470]))) < J.N(rr_351)) && (Math.Abs((J.Yn(q_350, ref S[1473]) - J.Yn(pos_346, ref S[1474]))) < 5d));
{ Arr t92 = J.It(J.Get(self, N.charges, ref S[1475])); for (int it92 = 0; it92 < t92.n; it92++) { Val c_352 = t92.a[it92];
{ if ((!J.T(J.Get(J.Get(c_352, N.group, ref S[1476]), N.done, ref S[1477])) && near_349(J.Get(c_352, N.pos, ref S[1478]), J.Add(r_347, (Val)(1.2d))))) { if (J.Eq(J.Get(c_352, N.kind, ref S[1479]), (Val)("water"))) { if (J.T(J.M(c_352, N.fill, ref S[1480], J.Get(self, N.G, ref S[1481])))) { _ = (hit_348 = true);
}
} else if (((J.Eq(J.Get(c_352, N.kind, ref S[1482]), (Val)("fire")) || J.Eq(J.Get(c_352, N.kind, ref S[1483]), (Val)("bowl"))) && J.T(J.Get(c_352, N.lit, ref S[1484])))) { _ = J.M(c_352, N.@out, ref S[1485], J.Get(self, N.G, ref S[1486]));
_ = (hit_348 = true);
}

}
} } }
{ Arr t93 = J.It(J.Get(self, N.nests, ref S[1487])); for (int it93 = 0; it93 < t93.n; it93++) { Val n_353 = t93.a[it93];
{ if ((!J.T(J.Get(n_353, N.dead, ref S[1488])) && near_349(J.Get(n_353, N.pos, ref S[1489]), J.Add(r_347, (Val)(2d))))) { _ = J.Set(n_353, N.soak, ref S[1490], 6d);
_ = (hit_348 = true);
}
} } }
{ Arr t94 = J.It(J.Get(self, N.kindling, ref S[1491])); for (int it94 = 0; it94 < t94.n; it94++) { Val k_354 = t94.a[it94];
{ if ((near_349(J.Get(k_354, N.pos, ref S[1492]), J.Add(r_347, (Val)(1.5d))) && J.T(J.M(k_354, N.douse, ref S[1493])))) { _ = (hit_348 = true);
}
} } }
{ Arr t95 = J.It(J.Get(self, N.saplings, ref S[1494])); for (int it95 = 0; it95 < t95.n; it95++) { Val p_355 = t95.a[it95];
{ if ((near_349(J.Get(p_355, N.pos, ref S[1495]), J.Add(r_347, (Val)(1.5d))) && J.T(J.M(p_355, N.water, ref S[1496], J.Get(self, N.G, ref S[1497]))))) { _ = (hit_348 = true);
}
} } }
return (Val)(hit_348);
}
public static Val Quests_30_gust(Val self, Val pl_356, Val f_357) { { Arr t96 = J.It(J.Get(self, N.charges, ref S[1498])); for (int it96 = 0; it96 < t96.n; it96++) { Val c_358 = t96.a[it96];
{ if (J.T(J.Get(J.Get(c_358, N.group, ref S[1499]), N.done, ref S[1500]))) { continue;
}
double dx_359 = (J.Xn(J.Get(c_358, N.pos, ref S[1501]), ref S[1502]) - J.Xn(J.Get(pl_356, N.pos, ref S[1503]), ref S[1504]));
double dz_360 = (J.Zn(J.Get(c_358, N.pos, ref S[1505]), ref S[1506]) - J.Zn(J.Get(pl_356, N.pos, ref S[1507]), ref S[1508]));
double d_361 = Lib.Hypot(dx_359, dz_360);
if ((((d_361 > 12d) || (Math.Abs((J.Yn(J.Get(c_358, N.pos, ref S[1513]), ref S[1514]) - J.Yn(J.Get(pl_356, N.pos, ref S[1515]), ref S[1516]))) > 6d)) || ((d_361 > 2.5d) && ((((dx_359 * J.Xn(f_357, ref S[1519])) + (dz_360 * J.Zn(f_357, ref S[1520]))) / d_361) < 0.35d)))) { continue;
}
if (J.Eq(J.Get(c_358, N.kind, ref S[1521]), (Val)("wind"))) { _ = J.M(c_358, N.fill, ref S[1522], J.Get(self, N.G, ref S[1523]));
} else if (J.Eq(J.Get(c_358, N.kind, ref S[1524]), (Val)("fire"))) { _ = J.M(c_358, N.@out, ref S[1525], J.Get(self, N.G, ref S[1526]));
} else if ((J.Eq(J.Get(c_358, N.kind, ref S[1527]), (Val)("bowl")) && J.T(J.Get(c_358, N.lit, ref S[1528])))) { _ = J.M(self, N.fan, ref S[1529], c_358, f_357);
}


} } }
{ Arr t97 = J.It(J.Get(self, N.boulders, ref S[1530])); for (int it97 = 0; it97 < t97.n; it97++) { Val b_362 = t97.a[it97];
{ double dx_363 = (J.Xn(J.Get(b_362, N.pos, ref S[1531]), ref S[1532]) - J.Xn(J.Get(pl_356, N.pos, ref S[1533]), ref S[1534]));
double dz_364 = (J.Zn(J.Get(b_362, N.pos, ref S[1535]), ref S[1536]) - J.Zn(J.Get(pl_356, N.pos, ref S[1537]), ref S[1538]));
double d_365 = Lib.Hypot(dx_363, dz_364);
if ((((d_365 < 10d) && (Math.Abs((J.Yn(J.Get(b_362, N.pos, ref S[1543]), ref S[1544]) - J.Yn(J.Get(pl_356, N.pos, ref S[1545]), ref S[1546]))) < 4d)) && ((d_365 < 2.5d) || ((((dx_363 * J.Xn(f_357, ref S[1549])) + (dz_364 * J.Zn(f_357, ref S[1550]))) / d_365) > 0.5d)))) { _ = J.M(b_362, N.push, ref S[1551], (dx_363 / d_365), (dz_364 / d_365));
}
} } }
return default(Val);
}
public static Val Quests_30_fan(Val self, Val from_366, Val f_367) { Val q_368 = J.A(from_366);
while (J.T(J.Len(q_368))) { Val c_369 = J.M(q_368, N.shift, ref S[1552]);
{ Arr t98 = J.It(J.Get(J.Get(c_369, N.group, ref S[1553]), N.charges, ref S[1554])); for (int it98 = 0; it98 < t98.n; it98++) { Val o_370 = t98.a[it98];
{ if ((J.T(J.Get(o_370, N.lit, ref S[1555])) || !J.Eq(J.Get(o_370, N.kind, ref S[1556]), (Val)("bowl")))) { continue;
}
double dx_371 = (J.Xn(J.Get(o_370, N.pos, ref S[1557]), ref S[1558]) - J.Xn(J.Get(c_369, N.pos, ref S[1559]), ref S[1560]));
double dz_372 = (J.Zn(J.Get(o_370, N.pos, ref S[1561]), ref S[1562]) - J.Zn(J.Get(c_369, N.pos, ref S[1563]), ref S[1564]));
double d_373 = Lib.Hypot(dx_371, dz_372);
if (((d_373 < 9.5d) && ((((dx_371 * J.Xn(f_367, ref S[1567])) + (dz_372 * J.Zn(f_367, ref S[1568]))) / d_373) > 0.8d))) { _ = M_fx.burst_22(J.Get(o_370, N.top, ref S[1569]), J.O(L1, 20d, 16756816d, 5d, 0.5d, 0.4d));
_ = J.M(o_370, N.fill, ref S[1570], J.Get(self, N.G, ref S[1571]));
_ = J.M(q_368, N.push, ref S[1572], o_370);
}
} } }
}
return default(Val);
}
public static Val Quests_30_targets(Val self, Val consider_374, Val wantFire_375, Val wantWater_376) { { Arr t99 = J.It(J.Get(self, N.charges, ref S[1573])); for (int it99 = 0; it99 < t99.n; it99++) { Val c_377 = t99.a[it99];
{ if (((!J.T(J.Get(J.Get(c_377, N.group, ref S[1574]), N.done, ref S[1575])) && !J.T(J.Get(c_377, N.lit, ref S[1576]))) && ((J.T(wantFire_375) && (J.Eq(J.Get(c_377, N.kind, ref S[1577]), (Val)("fire")) || J.Eq(J.Get(c_377, N.kind, ref S[1578]), (Val)("bowl")))) || (J.T(wantWater_376) && J.Eq(J.Get(c_377, N.kind, ref S[1579]), (Val)("water")))))) { _ = J.C(consider_374, J.Get(c_377, N.top, ref S[1580]), (J.Eq(J.Get(c_377, N.kind, ref S[1581]), (Val)("water")) ? 0.35d : 0.05d));
}
} } }
if (J.T(wantFire_375)) { { Arr t100 = J.It(J.Get(self, N.kindling, ref S[1582])); for (int it100 = 0; it100 < t100.n; it100++) { Val k_378 = t100.a[it100];
{ if (!J.T(J.Get(k_378, N.lit, ref S[1583]))) { _ = J.C(consider_374, J.Get(k_378, N.top, ref S[1584]), 0.05d);
}
} } }
}
if (J.T(wantWater_376)) { { Arr t101 = J.It(J.Get(self, N.saplings, ref S[1585])); for (int it101 = 0; it101 < t101.n; it101++) { Val p_379 = t101.a[it101];
{ if (!J.T(J.Get(p_379, N.grown, ref S[1586]))) { _ = J.C(consider_374, J.Get(p_379, N.top, ref S[1587]), 0.3d);
}
} } }
}
if (J.T(wantFire_375)) { { Arr t102 = J.It(J.Get(self, N.nests, ref S[1588])); for (int it102 = 0; it102 < t102.n; it102++) { Val n_380 = t102.a[it102];
{ if (!J.T(J.Get(n_380, N.dead, ref S[1589]))) { _ = J.C(consider_374, J.Get(n_380, N.top, ref S[1590]), 0.1d);
}
} } }
}
return default(Val);
}
public static Val Quests_30_lights(Val self) { return J.M(J.M(J.Get(self, N.charges, ref S[1591]), N.filter, ref S[1592], J.F1((_83, c_381) => J.Get(c_381, N.light, ref S[1593]))), N.concat, ref S[1594], J.Get(self, N.kindling, ref S[1595]));
}
public static Val Quests_30_solidHit(Val self, Val p_382) { return (J.T(out Val t103, J.M(J.Get(self, N.kindling, ref S[1596]), N.some, ref S[1597], J.F1((_85, k_383) => (Val)((J.N(J.M(J.Get(k_383, N.top, ref S[1600]), N.distanceTo, ref S[1601], p_382)) < 1.6d))))) ? t103 : J.M(J.Get(self, N.saplings, ref S[1602]), N.some, ref S[1603], J.F1((_86, s_384) => (Val)((J.N(J.M(J.Get(s_384, N.top, ref S[1606]), N.distanceTo, ref S[1607], p_382)) < 1.5d)))));
}
public static Val Quests_30_interact(Val self, Val pl_385) { { Arr t104 = J.It(J.Get(self, N.runs, ref S[1608])); for (int it104 = 0; it104 < t104.n; it104++) { Val r_386 = t104.a[it104];
{ if ((!J.T(J.Get(r_386, N.on, ref S[1609])) && (Lib.Hypot((J.Xn(pl_385, ref S[1616]) - J.Xn(J.Get(r_386, N.start, ref S[1617]), ref S[1618])), (J.Zn(pl_385, ref S[1619]) - J.Zn(J.Get(r_386, N.start, ref S[1620]), ref S[1621]))) < 2.6d))) { Val best_387 = J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[1622]), N.state, ref S[1623]), N.runBest, ref S[1624]), J.Get(r_386, N.id, ref S[1625]));
return J.O(L19, ("<span class=\"btn x\">X</span> Start the ring run" + (J.T(best_387) ? string.Concat(" &nbsp;(best ", J.S(best_387), " s)") : "")), J.F0((_88) => J.M(r_386, N.begin, ref S[1626], J.Get(self, N.G, ref S[1627]))));
}
} } }
return Val.Null;
}
public static Val Quests_30_update(Val self, Val dt_388) { Val G_389 = J.Get(self, N.G, ref S[1628]);
{ Arr t105 = J.It(J.Get(self, N.charges, ref S[1629])); for (int it105 = 0; it105 < t105.n; it105++) { Val c_390 = t105.a[it105];
{ _ = J.M(c_390, N.update, ref S[1630], dt_388, G_389);
} } }
{ Arr t106 = J.It(J.Get(self, N.plates, ref S[1631])); for (int it106 = 0; it106 < t106.n; it106++) { Val p_391 = t106.a[it106];
{ _ = J.M(p_391, N.update, ref S[1632], dt_388, G_389);
} } }
{ Arr t107 = J.It(J.Get(self, N.nests, ref S[1633])); for (int it107 = 0; it107 < t107.n; it107++) { Val n_392 = t107.a[it107];
{ _ = J.M(n_392, N.update, ref S[1634], dt_388, G_389);
} } }
{ Arr t108 = J.It(J.Get(self, N.runs, ref S[1635])); for (int it108 = 0; it108 < t108.n; it108++) { Val r_393 = t108.a[it108];
{ _ = J.M(r_393, N.update, ref S[1636], dt_388, G_389);
} } }
{ Arr t109 = J.It(J.Get(self, N.all, ref S[1637])); for (int it109 = 0; it109 < t109.n; it109++) { Val b_394 = t109.a[it109];
{ _ = J.M(b_394, N.update, ref S[1638], dt_388, G_389);
} } }
{ Arr t110 = J.It(J.Get(self, N.summits, ref S[1639])); for (int it110 = 0; it110 < t110.n; it110++) { Val m_395 = t110.a[it110];
{ _ = J.M(m_395, N.update, ref S[1640], dt_388, G_389);
} } }
{ Arr t111 = J.It(J.Get(self, N.kindling, ref S[1641])); for (int it111 = 0; it111 < t111.n; it111++) { Val k_396 = t111.a[it111];
{ _ = J.M(k_396, N.update, ref S[1642], dt_388, G_389);
} } }
{ Arr t112 = J.It(J.Get(self, N.saplings, ref S[1643])); for (int it112 = 0; it112 < t112.n; it112++) { Val p_397 = t112.a[it112];
{ _ = J.M(p_397, N.update, ref S[1644], dt_388);
} } }
{ Arr t113 = J.It(J.Get(self, N.boulders, ref S[1645])); for (int it113 = 0; it113 < t113.n; it113++) { Val b_398 = t113.a[it113];
{ _ = J.M(b_398, N.update, ref S[1646], dt_388, G_389);
} } }
return default(Val);
}
public static Val stoneMat_15() => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 9209748d, true)));
}
}
