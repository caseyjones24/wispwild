// Written by unity/tools/translate from src/quests.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_quests {
static readonly Site[] S = new Site[1633];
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
_ = J.Set(self, N.beam, ref S[23], M_entities.beacon_35(16752324d));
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
if (!J.T(quiet_42)) { _ = M_audio.sfx_20((Val)("wisp"), 1d);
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
_ = J.M(M_world.colliders_152, N.push, ref S[111], J.O(L6, J.X(pos_48, ref S[112]), J.Z(pos_48, ref S[113]), 0.35d, (J.Yn(pos_48, ref S[114]) + 2.4d)));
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
_ = J.M(M_world.colliders_152, N.push, ref S[130], J.O(L6, J.X(pos_48, ref S[131]), J.Z(pos_48, ref S[132]), 0.25d, (J.Yn(pos_48, ref S[133]) + 2.6d)));
}
if (J.Eq(kind_47, (Val)("water"))) { _ = add_53((Val)new Three.CylinderGeometry(1.25d, 1.05d, 0.9d, 10d), mat_52, 0.45d);
_ = J.Set(self, N.water, ref S[134], add_53((Val)new Three.CylinderGeometry(1.02d, 1.02d, 0.1d, 12d), (Val)new Three.MeshBasicMaterial(J.O(L0, 1911360d)), 0.85d));
_ = J.Set(J.Get(self, N.water, ref S[136]), N.castShadow, ref S[137], false);
_ = J.M(M_world.colliders_152, N.push, ref S[138], J.O(L6, J.X(pos_48, ref S[139]), J.Z(pos_48, ref S[140]), 1.1d, (J.Yn(pos_48, ref S[141]) + 0.9d)));
}
if (J.Eq(kind_47, (Val)("bowl"))) { _ = add_53((Val)new Three.CylinderGeometry(0.45d, 0.7d, 1.1d, 7d), mat_52, 0.55d);
_ = J.Set(self, N.cup, ref S[142], add_53((Val)new Three.CylinderGeometry(0.95d, 0.45d, 0.45d, 9d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 4867672d, true))), 1.3d));
_ = J.Set(self, N.flame, ref S[143], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[146]), N.position, ref S[147]), N.y, ref S[148], 1.8d);
_ = J.M(g_51, N.add, ref S[149], J.Get(self, N.flame, ref S[150]));
_ = J.M(M_world.colliders_152, N.push, ref S[151], J.O(L6, J.X(pos_48, ref S[152]), J.Z(pos_48, ref S[153]), 0.8d, (J.Yn(pos_48, ref S[154]) + 1.5d)));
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
if (!J.T(was_61)) { _ = M_audio.sfx_20((Val)(((J.Eq(J.Get(self, N.kind, ref S[175]), (Val)("fire")) || J.Eq(J.Get(self, N.kind, ref S[176]), (Val)("bowl"))) ? "ember" : (J.Eq(J.Get(self, N.kind, ref S[177]), (Val)("wind")) ? "windmill" : "splash"))), 1d);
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
if ((!J.Eq(J.Get(self, N.down, ref S[351]), was_93) && !J.T(solved_92))) { _ = M_audio.sfx_20((Val)((J.T(J.Get(self, N.down, ref S[352])) ? "clang" : "ui")), 1d);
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
_ = J.M(M_world.colliders_152, N.push, ref S[395], J.Get(self, N.col, ref S[396]));
_ = J.Set(self, N.lift, ref S[397], 0d);
return default(Val);
}
public static Val PlateSet_22_solve(Val self, Val G_106, Val quiet_107) { _ = J.Set(self, N.done, ref S[398], true);
double i_108 = J.N(J.M(M_world.colliders_152, N.indexOf, ref S[399], J.Get(self, N.col, ref S[400])));
if ((i_108 >= 0d)) { _ = J.M(M_world.colliders_152, N.splice, ref S[401], i_108, 1d);
}
if (J.T(quiet_107)) { _ = J.Set(J.Get(self, N.cage, ref S[403]), N.visible, ref S[404], false);
} else { _ = M_audio.sfx_20((Val)("terra"), 1d);
_ = J.M(G_106, N.shake, ref S[405], 0.3d);
}
_ = J.M(self, N.onSolve, ref S[406], G_106, quiet_107);
return default(Val);
}
public static Val PlateSet_22_update(Val self, Val dt_109, Val G_110) { { Arr t31 = J.It(J.Get(self, N.plates, ref S[407])); for (int it31 = 0; it31 < t31.n; it31++) { Val p_112 = t31.a[it31];
{ _ = J.M(p_112, N.update, ref S[408], dt_109, G_110, J.Get(self, N.done, ref S[409]));
} } }
if (J.T(J.Get(self, N.done, ref S[410]))) { if (J.T(J.Get(J.Get(self, N.cage, ref S[411]), N.visible, ref S[412]))) { _ = J.Set(self, N.lift, ref S[414], J.Add(J.Get(self, N.lift, ref S[413]), dt_109));
_ = J.Set(J.Tmp(out Val t32, J.Get(J.Get(self, N.cage, ref S[415]), N.position, ref S[416])), N.y, ref S[418], (J.Yn(t32, ref S[417]) + (J.N(dt_109) * 4d)));
if ((J.N(J.Get(self, N.lift, ref S[420])) > 1.6d)) { _ = J.Set(J.Get(self, N.cage, ref S[422]), N.visible, ref S[423], false);
}
}
return default(Val);
}
double n_111 = J.Len(J.M(J.Get(self, N.plates, ref S[424]), N.filter, ref S[425], J.F1((_23, p_113) => J.Get(p_113, N.down, ref S[426]))));
if (((J.T(n_111) && !J.T(J.Get(self, N.hinted, ref S[427]))) && (J.N(J.M(J.Get(J.Get(self, N.cage, ref S[433]), N.position, ref S[434]), N.distanceTo, ref S[435], J.Get(J.Get(G_110, N.player, ref S[436]), N.pos, ref S[437]))) < 40d))) { _ = J.Set(self, N.hinted, ref S[438], true);
_ = J.M(G_110, N.hintOnce, ref S[439], "plates", "The cage opens only while every plate is held down. You can only stand on one. What else is heavy?", 9d);
}
if ((n_111 == J.Len(J.Get(self, N.plates, ref S[440])))) { _ = J.M(self, N.solve, ref S[441], G_110, false);
}
return default(Val);
}
public static Val GloomNest_23_ctor(Val self, Val id_114, Val isle_115, Val pos_116, Val scene_117) { _ = J.Set(self, N.id, ref S[442], id_114);
_ = J.Set(self, N.isle, ref S[443], isle_115);
_ = J.Set(self, N.pos, ref S[445], J.M(pos_116, N.clone, ref S[444]));
_ = J.Set(self, N.hp, ref S[446], 8d);
_ = J.Set(self, N.dead, ref S[447], false);
_ = J.Set(self, N.t, ref S[448], 0d);
_ = J.Set(self, N.spawnT, ref S[449], 3d);
_ = J.Set(self, N.kids, ref S[450], J.A());
_ = J.Set(self, N.hitT, ref S[451], 0d);
_ = J.Set(self, N.soak, ref S[452], 0d);
Val g_118 = (Val)new Three.Group();
_ = J.M(J.Get(g_118, N.position, ref S[453]), N.copy, ref S[454], pos_116);
_ = J.Set(self, N.mat, ref S[455], (Val)new Three.MeshLambertMaterial(J.O(L12, 1709094d, 2757712d, true)));
{ double i_120 = 0d;
for (; (i_120 < 7d); i_120++) { { Val m_121 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry((0.9d + ((i_120 % 3d) * 0.3d)), 0d), J.Get(self, N.mat, ref S[456]));
double a_122 = (i_120 * 2.4d);
_ = J.M(J.Get(m_121, N.position, ref S[457]), N.set, ref S[458], (Lib.Cos(a_122) * 1.1d), (0.6d + ((i_120 % 4d) * 0.5d)), (Lib.Sin(a_122) * 1.1d));
_ = J.Set(m_121, N.castShadow, ref S[459], true);
_ = J.M(g_118, N.add, ref S[460], m_121);
} } }
_ = J.Set(self, N.core, ref S[461], M_fx.glowSprite_24((Val)(9067760d), 3d, 0.7d));
_ = J.Set(J.Get(J.Get(self, N.core, ref S[464]), N.position, ref S[465]), N.y, ref S[466], 1.6d);
_ = J.M(g_118, N.add, ref S[467], J.Get(self, N.core, ref S[468]));
Val aura_119 = M_fx.glowSprite_24((Val)(0d), 9d, 0.5d);
_ = J.Set(J.Get(aura_119, N.material, ref S[470]), N.blending, ref S[471], Three.NormalBlending);
_ = J.Set(J.Get(aura_119, N.position, ref S[473]), N.y, ref S[474], 1.4d);
_ = J.M(g_118, N.add, ref S[475], aura_119);
_ = J.M(scene_117, N.add, ref S[476], g_118);
_ = J.Set(self, N.obj, ref S[477], g_118);
_ = J.Set(self, N.col, ref S[481], J.O(L6, J.X(pos_116, ref S[478]), J.Z(pos_116, ref S[479]), 1.8d, (J.Yn(pos_116, ref S[480]) + 2.6d)));
_ = J.M(M_world.colliders_152, N.push, ref S[482], J.Get(self, N.col, ref S[483]));
_ = J.Set(self, N.top, ref S[487], J.M(J.M(pos_116, N.clone, ref S[484]), N.setY, ref S[485], (J.Yn(pos_116, ref S[486]) + 1.6d)));
return default(Val);
}
public static Val GloomNest_23_damage(Val self, Val n_123, Val G_124) { if (J.T(J.Get(self, N.dead, ref S[488]))) { return default(Val);
}
if ((J.Gn(self, N.soak, ref S[490]) > 0d)) { _ = (n_123 = J.Add(n_123, (Val)(1d)));
}
_ = J.Set(self, N.hp, ref S[492], (J.Gn(self, N.hp, ref S[491]) - J.N(n_123)));
_ = J.Set(self, N.hitT, ref S[493], 0.25d);
_ = M_audio.sfx_20((Val)("hit"), 1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[494]), J.O(L1, 16d, 12165887d, 5d, 0.5d, 0.5d));
_ = J.M(G_124, N.hintOnce, ref S[495], "nest", "A gloom nest. Burn it away before it fills the isle with gloomlings. Soaking it first makes fire bite deeper.", 9d);
if ((J.Gn(self, N.hp, ref S[497]) <= 0d)) { _ = J.M(self, N.kill, ref S[498], G_124, false);
}
return default(Val);
}
public static Val GloomNest_23_kill(Val self, Val G_125, Val quiet_126) { _ = J.Set(self, N.dead, ref S[499], true);
_ = J.Set(J.Get(self, N.obj, ref S[501]), N.visible, ref S[502], false);
double i_127 = J.N(J.M(M_world.colliders_152, N.indexOf, ref S[503], J.Get(self, N.col, ref S[504])));
if ((i_127 >= 0d)) { _ = J.M(M_world.colliders_152, N.splice, ref S[505], i_127, 1d);
}
{ Arr t38 = J.It(J.Get(self, N.kids, ref S[506])); for (int it38 = 0; it38 < t38.n; it38++) { Val k_128 = t38.a[it38];
{ if (!J.T(J.Get(k_128, N.dead, ref S[507]))) { _ = J.M(k_128, N.die, ref S[508], G_125, !J.T(quiet_126));
}
} } }
if (!J.T(quiet_126)) { _ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_audio.sfx_20((Val)("brazier"), 1d);
_ = J.M(G_125, N.shake, ref S[509], 0.4d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[510]), J.O(L1, 80d, 6967216d, 9d, 1d, 0.7d));
_ = M_fx.burst_22(J.Get(self, N.top, ref S[511]), J.O(L9, 40d, 16773288d, 5d, 1.2d, 0.5d, 3d));
}
_ = J.M(J.Get(G_125, N.quests, ref S[512]), N.solve, ref S[513], J.Get(self, N.id, ref S[514]), quiet_126);
return default(Val);
}
public static Val GloomNest_23_update(Val self, Val dt_129, Val G_130) { if (J.T(J.Get(self, N.dead, ref S[515]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[517], J.Add(J.Get(self, N.t, ref S[516]), dt_129));
_ = J.Set(self, N.hitT, ref S[519], (J.Gn(self, N.hitT, ref S[518]) - J.N(dt_129)));
_ = J.Set(self, N.soak, ref S[521], Lib.Max(0d, (J.Gn(self, N.soak, ref S[520]) - J.N(dt_129))));
double s_131 = (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[522])) * 3d)) * 0.06d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[523]), N.scale, ref S[524]), N.set, ref S[525], s_131, (1d / s_131), s_131);
_ = J.M(J.Get(J.Get(self, N.mat, ref S[526]), N.emissive, ref S[527]), N.setHex, ref S[528], ((J.Gn(self, N.hitT, ref S[530]) > 0d) ? 16777215d : ((J.Gn(self, N.soak, ref S[532]) > 0d) ? 2375802d : 2757712d)));
_ = J.M(J.Get(J.Get(self, N.core, ref S[533]), N.scale, ref S[534]), N.setScalar, ref S[535], (2.6d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[536])) * 5d)) * 0.4d)));
Val pl_132 = J.Get(J.Get(G_130, N.player, ref S[537]), N.pos, ref S[538]);
double d_133 = Lib.Hypot((J.Xn(pl_132, ref S[539]) - J.Xn(J.Get(self, N.pos, ref S[540]), ref S[541])), (J.Zn(pl_132, ref S[542]) - J.Zn(J.Get(self, N.pos, ref S[543]), ref S[544])));
_ = J.Set(self, N.kids, ref S[548], J.M(J.Get(self, N.kids, ref S[545]), N.filter, ref S[546], J.F1((_28, k_134) => (Val)(!J.T(J.Get(k_134, N.dead, ref S[547]))))));
if (((((((d_133 < 18d) && (Math.Abs((J.Yn(pl_132, ref S[552]) - J.Yn(J.Get(self, N.pos, ref S[553]), ref S[554]))) < 12d)) && (J.Len(J.Get(self, N.kids, ref S[556])) < 3d)) && !J.T(J.M(G_130, N.awakeAt, ref S[557], J.X(J.Get(self, N.pos, ref S[558]), ref S[559]), J.Z(J.Get(self, N.pos, ref S[560]), ref S[561])))) && !J.T(J.M(G_130, N.inLight, ref S[562], J.X(pl_132, ref S[563]), J.Z(pl_132, ref S[564])))) && (J.Set(self, N.spawnT, ref S[568], (J.Gn(self, N.spawnT, ref S[567]) - J.N(dt_129))) <= 0d))) { _ = J.Set(self, N.spawnT, ref S[569], 6.5d);
double a_135 = (Lib.Random() * 6.283d);
Val g_136 = J.New((Val)M_entities.Gloomling_69, (Val)new Three.Vector3((J.Xn(J.Get(self, N.pos, ref S[570]), ref S[571]) + (Lib.Cos(a_135) * 2.6d)), J.Y(J.Get(self, N.pos, ref S[572]), ref S[573]), (J.Zn(J.Get(self, N.pos, ref S[574]), ref S[575]) + (Lib.Sin(a_135) * 2.6d))), J.Get(G_130, N.scene, ref S[576]), J.Get(self, N.isle, ref S[577]));
_ = J.Set(g_136, N.reward, ref S[578], 1d);
_ = J.Set(g_136, N.add, ref S[579], true);
_ = J.M(J.Get(g_136, N.vel, ref S[580]), N.set, ref S[581], (Lib.Cos(a_135) * 3d), 7d, (Lib.Sin(a_135) * 3d));
_ = J.Set(g_136, N.air, ref S[582], true);
_ = J.M(J.Get(G_130, N.gloomlings, ref S[583]), N.push, ref S[584], g_136);
_ = J.M(J.Get(self, N.kids, ref S[585]), N.push, ref S[586], g_136);
_ = M_fx.burst_22(J.M(J.M(J.Get(g_136, N.pos, ref S[587]), N.clone, ref S[588]), N.setY, ref S[589], (J.Yn(J.Get(g_136, N.pos, ref S[590]), ref S[591]) + 1d)), J.O(L1, 16d, 6967216d, 4d, 0.6d, 0.5d));
}
if (((d_133 < 40d) && (Lib.Random() < (J.N(dt_129) * 4d)))) { _ = M_fx.spawn_19(J.M(v3_14, N.set, ref S[592], (J.Xn(J.Get(self, N.pos, ref S[593]), ref S[594]) + ((Lib.Random() - 0.5d) * 3d)), (J.Yn(J.Get(self, N.pos, ref S[595]), ref S[596]) + 2.5d), (J.Zn(J.Get(self, N.pos, ref S[597]), ref S[598]) + ((Lib.Random() - 0.5d) * 3d))), J.O(L2, 0d, 1.2d, 0d), J.O(L3, 5914528d, 1.2d, 0.5d));
}
return default(Val);
}
public static Val RingRun_25_ctor(Val self, Val id_137, Val start_138, Val rings_139, Val limit_140, Val scene_141) { _ = J.Set(self, N.id, ref S[599], id_137);
_ = J.Set(self, N.start, ref S[601], J.M(start_138, N.clone, ref S[600]));
_ = J.Set(self, N.limit, ref S[602], limit_140);
_ = J.Set(self, N.on, ref S[603], false);
_ = J.Set(self, N.i, ref S[604], 0d);
_ = J.Set(self, N.t, ref S[605], 0d);
Val st_142 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.9d, 1.1d, 1.1d, 6d), stoneMat_15());
_ = J.Set(J.Tmp(out Val t39, J.M(J.Get(st_142, N.position, ref S[606]), N.copy, ref S[607], start_138)), N.y, ref S[609], (J.Yn(t39, ref S[608]) + 0.55d));
_ = J.Set(st_142, N.castShadow, ref S[610], true);
_ = J.M(scene_141, N.add, ref S[611], st_142);
_ = J.M(M_world.colliders_152, N.push, ref S[612], J.O(L6, J.X(start_138, ref S[613]), J.Z(start_138, ref S[614]), 0.9d, (J.Yn(start_138, ref S[615]) + 1.1d)));
_ = J.Set(self, N.gem, ref S[616], (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.4d, 0d), (Val)new Three.MeshBasicMaterial(J.O(L0, 16765562d))));
_ = J.Set(J.Tmp(out Val t40, J.M(J.Get(J.Get(self, N.gem, ref S[617]), N.position, ref S[618]), N.copy, ref S[619], start_138)), N.y, ref S[621], (J.Yn(t40, ref S[620]) + 1.7d));
_ = J.M(scene_141, N.add, ref S[622], J.Get(self, N.gem, ref S[623]));
_ = J.M(J.Get(self, N.gem, ref S[624]), N.add, ref S[625], M_fx.glowSprite_24((Val)(16765562d), 2.6d, 0.6d));
_ = J.Set(self, N.rings, ref S[640], J.M(rings_139, N.map, ref S[626], J.F2((_30, r_143, k_144) => { Val m_145 = (Val)new Three.Mesh(ringGeo_24, (Val)new Three.MeshBasicMaterial(J.O(L13, 16765562d, true, 0.25d, Three.AdditiveBlending, false)));
_ = J.M(J.Get(m_145, N.position, ref S[627]), N.copy, ref S[628], r_143);
Val nx_146 = (J.T(out Val t41, J.GetK(rings_139, J.Add(k_144, (Val)(1d)))) ? t41 : r_143);
Val pv_147 = (J.T(out Val t42, J.At(rings_139, (J.N(k_144) - 1d))) ? t42 : start_138);
_ = J.M(m_145, N.lookAt, ref S[629], J.M(v3_14, N.set, ref S[630], ((J.Xn(nx_146, ref S[631]) - J.Xn(pv_147, ref S[632])) + J.Xn(r_143, ref S[633])), J.Y(r_143, ref S[634]), ((J.Zn(nx_146, ref S[635]) - J.Zn(pv_147, ref S[636])) + J.Zn(r_143, ref S[637]))));
_ = J.Set(m_145, N.visible, ref S[638], false);
_ = J.M(scene_141, N.add, ref S[639], m_145);
return m_145;
})));
return default(Val);
}
public static Val RingRun_25_begin(Val self, Val G_148) { _ = J.Set(self, N.on, ref S[641], true);
_ = J.Set(self, N.i, ref S[642], 0d);
_ = J.Set(self, N.t, ref S[643], 0d);
_ = M_audio.sfx_20((Val)("combo"), 1d);
_ = J.M(self, N.show, ref S[644]);
_ = J.M(J.Get(G_148, N.ui, ref S[645]), N.objective, ref S[646], string.Concat(new string[] { "Ring run &nbsp; 0 / ", J.S(J.Len(J.Get(self, N.rings, ref S[647]))), " &nbsp; ", J.S(J.M(J.Get(self, N.limit, ref S[648]), N.toFixed, ref S[649], 0d)), " s" }), 3d);
return default(Val);
}
public static Val RingRun_25_show(Val self) { _ = J.M(J.Get(self, N.rings, ref S[650]), N.forEach, ref S[651], J.F2((_33, m_149, k_150) => { _ = J.Set(m_149, N.visible, ref S[655], (J.T(out Val t43, J.Get(self, N.on, ref S[652])) ? (Val)(J.Ge(k_150, J.Get(self, N.i, ref S[654]))) : t43));
_ = J.Set(J.Get(m_149, N.material, ref S[658]), N.opacity, ref S[659], (J.Eq(k_150, J.Get(self, N.i, ref S[657])) ? 0.95d : 0.22d));
_ = J.M(J.Get(m_149, N.scale, ref S[660]), N.setScalar, ref S[661], (J.Eq(k_150, J.Get(self, N.i, ref S[662])) ? 1d : 0.7d));
return default(Val);
}));
return default(Val);
}
public static Val RingRun_25_stop(Val self, Val G_151, Val won_152) { _ = J.Set(self, N.on, ref S[663], false);
_ = J.M(self, N.show, ref S[664]);
if (J.T(won_152)) { Val best_153 = J.GetK(J.Get(J.Get(G_151, N.state, ref S[665]), N.runBest, ref S[666]), J.Get(self, N.id, ref S[667]));
if ((!J.T(best_153) || J.Lt(J.Get(self, N.t, ref S[669]), best_153))) { _ = J.SetK(J.Get(J.Get(G_151, N.state, ref S[675]), N.runBest, ref S[676]), J.Get(self, N.id, ref S[672]), J.N(J.M(J.Get(self, N.t, ref S[673]), N.toFixed, ref S[674], 1d)));
}
_ = J.M(J.Get(G_151, N.ui, ref S[677]), N.objective, ref S[678], (string.Concat("Ring run done in ", J.S(J.M(J.Get(self, N.t, ref S[679]), N.toFixed, ref S[680], 1d)), " s") + (J.T(best_153) ? string.Concat(" &nbsp; best ", J.S(J.M((Val)(Lib.Min(J.N(best_153), J.N(J.Get(self, N.t, ref S[681])))), N.toFixed, ref S[682], 1d)), " s") : "")), 6d);
_ = J.M(J.Get(G_151, N.quests, ref S[683]), N.solve, ref S[684], J.Get(self, N.id, ref S[685]), false);
} else { _ = M_audio.sfx_20((Val)("fall"), 1d);
_ = J.M(J.Get(G_151, N.ui, ref S[686]), N.objective, ref S[687], "Out of time. Touch the start stone to try again.", 5d);
}
return default(Val);
}
public static Val RingRun_25_update(Val self, Val dt_154, Val G_155) { _ = J.Set(J.Tmp(out Val t46, J.Get(J.Get(self, N.gem, ref S[688]), N.rotation, ref S[689])), N.y, ref S[691], (J.Yn(t46, ref S[690]) + (J.N(dt_154) * 2d)));
_ = J.Set(J.Get(J.Get(self, N.gem, ref S[697]), N.position, ref S[698]), N.y, ref S[699], ((J.Yn(J.Get(self, N.start, ref S[694]), ref S[695]) + 1.7d) + (Lib.Sin((J.N(J.Get(G_155, N.time, ref S[696])) * 2d)) * 0.15d)));
if (!J.T(J.Get(self, N.on, ref S[700]))) { return default(Val);
}
_ = J.Set(self, N.t, ref S[702], J.Add(J.Get(self, N.t, ref S[701]), dt_154));
Val r_156 = J.GetK(J.Get(self, N.rings, ref S[703]), J.Get(self, N.i, ref S[704]));
Val pl_157 = J.Get(J.Get(G_155, N.player, ref S[705]), N.pos, ref S[706]);
_ = J.Set(J.Tmp(out Val t48, J.Get(r_156, N.rotation, ref S[707])), N.z, ref S[709], J.Add(J.Z(t48, ref S[708]), dt_154));
if ((Lib.Hypot((J.Xn(pl_157, ref S[719]) - J.Xn(J.Get(r_156, N.position, ref S[720]), ref S[721])), ((J.Yn(pl_157, ref S[722]) + 0.9d) - J.Yn(J.Get(r_156, N.position, ref S[723]), ref S[724])), (J.Zn(pl_157, ref S[725]) - J.Zn(J.Get(r_156, N.position, ref S[726]), ref S[727]))) < 2.6d)) { _ = M_audio.sfx_20((Val)("mote"), 1d);
_ = M_audio.sfx_20((Val)("chime"), 1d);
_ = M_fx.burst_22(J.Get(r_156, N.position, ref S[728]), J.O(L1, 30d, 16765562d, 6d, 0.7d, 0.4d));
_ = (J.N(J.Set(self, N.i, ref S[730], J.N(J.Get(self, N.i, ref S[729])) + 1d)) - 1d);
_ = J.M(self, N.show, ref S[731]);
if ((J.N(J.Get(self, N.i, ref S[734])) >= J.Len(J.Get(self, N.rings, ref S[735])))) { return J.M(self, N.stop, ref S[736], G_155, true);
}
}
double left_158 = (J.N(J.Get(self, N.limit, ref S[737])) - J.N(J.Get(self, N.t, ref S[738])));
if (((double)(J.I((J.N(J.Get(G_155, N.time, ref S[739])) * 10d)) | J.I(0d)) != (double)(J.I(J.Gn(self, N.lastShown, ref S[740])) | J.I(0d)))) { _ = J.Set(self, N.lastShown, ref S[742], (J.N(J.Get(G_155, N.time, ref S[741])) * 10d));
_ = J.M(J.Get(G_155, N.ui, ref S[743]), N.objective, ref S[744], string.Concat(new string[] { "Ring ", J.S(J.Get(self, N.i, ref S[745])), " / ", J.S(J.Len(J.Get(self, N.rings, ref S[746]))), " &nbsp; ", J.S(J.M((Val)(Lib.Max(0d, left_158)), N.toFixed, ref S[747], 1d)), " s" }), 1d);
}
if ((left_158 <= 0d)) { _ = J.M(self, N.stop, ref S[748], G_155, false);
}
return default(Val);
}
public static Val Summit_26_ctor(Val self, Val id_159, Val pos_160, Val r_161) { _ = J.Set(self, N.id, ref S[749], id_159);
_ = J.Set(self, N.pos, ref S[751], J.M(pos_160, N.clone, ref S[750]));
_ = J.Set(self, N.r, ref S[752], r_161);
_ = J.Set(self, N.done, ref S[753], false);
return default(Val);
}
public static Val Summit_26_update(Val self, Val dt_162, Val G_163) { if (J.T(J.Get(self, N.done, ref S[754]))) { return default(Val);
}
Val pl_164 = J.Get(G_163, N.player, ref S[755]);
if ((((J.T(J.Get(pl_164, N.grounded, ref S[756])) || J.T(J.Get(pl_164, N.standingOn, ref S[757]))) && (Lib.Hypot((J.Xn(J.Get(pl_164, N.pos, ref S[767]), ref S[768]) - J.Xn(J.Get(self, N.pos, ref S[769]), ref S[770])), (J.Zn(J.Get(pl_164, N.pos, ref S[771]), ref S[772]) - J.Zn(J.Get(self, N.pos, ref S[773]), ref S[774]))) < J.Gn(self, N.r, ref S[775]))) && (Math.Abs((J.Yn(J.Get(pl_164, N.pos, ref S[780]), ref S[781]) - J.Yn(J.Get(self, N.pos, ref S[782]), ref S[783]))) < 1d))) { _ = J.Set(self, N.done, ref S[784], true);
_ = J.M(J.Get(G_163, N.quests, ref S[785]), N.solve, ref S[786], J.Get(self, N.id, ref S[787]), false);
}
return default(Val);
}
public static Val Kindling_27_ctor(Val self, Val pos_165, Val rise_166, Val scene_167) { _ = J.Set(self, N.pos, ref S[789], J.M(pos_165, N.clone, ref S[788]));
_ = J.Set(self, N.rise, ref S[790], rise_166);
_ = J.Set(self, N.t, ref S[791], 0d);
_ = J.Set(self, N.burn, ref S[792], 0d);
Val g_168 = (Val)new Three.Group();
_ = J.M(J.Get(g_168, N.position, ref S[793]), N.copy, ref S[794], pos_165);
Val wood_169 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 7031346d, true)));
{ double i_171 = 0d;
for (; (i_171 < 9d); i_171++) { { double a_172 = (i_171 * 0.7d);
Val m_173 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.11d, 0.14d, 1.9d, 5d), wood_169);
_ = J.M(J.Get(m_173, N.position, ref S[795]), N.set, ref S[796], (Lib.Cos(a_172) * 0.5d), (0.45d + ((i_171 % 3d) * 0.12d)), (Lib.Sin(a_172) * 0.5d));
_ = J.M(J.Get(m_173, N.rotation, ref S[797]), N.set, ref S[798], (Lib.Sin(a_172) * 1.2d), a_172, (Lib.Cos(a_172) * 1.2d));
_ = J.Set(m_173, N.castShadow, ref S[799], true);
_ = J.M(g_168, N.add, ref S[800], m_173);
} } }
Val ring_170 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.3d, 0.28d, 5d, 10d), stoneMat_15());
_ = J.Set(J.Get(ring_170, N.rotation, ref S[802]), N.x, ref S[803], (Math.PI / 2d));
_ = J.Set(J.Get(ring_170, N.position, ref S[805]), N.y, ref S[806], 0.12d);
_ = J.M(g_168, N.add, ref S[807], ring_170);
_ = J.Set(self, N.flame, ref S[808], M_fx.glowSprite_24((Val)(16752704d), 0.01d, 1d));
_ = J.Set(J.Get(J.Get(self, N.flame, ref S[811]), N.position, ref S[812]), N.y, ref S[813], 1.4d);
_ = J.M(g_168, N.add, ref S[814], J.Get(self, N.flame, ref S[815]));
_ = J.M(scene_167, N.add, ref S[816], g_168);
_ = J.Set(self, N.obj, ref S[817], g_168);
_ = J.Set(self, N.top, ref S[821], J.M(J.M(pos_165, N.clone, ref S[818]), N.setY, ref S[819], (J.Yn(pos_165, ref S[820]) + 1d)));
return default(Val);
}
public static Val Kindling_27_get_lit(Val self) { return (Val)((J.N(J.Get(self, N.burn, ref S[823])) > 0d));
}
public static Val Kindling_27_get_radius(Val self) { return (Val)(((J.N(J.Get(self, N.burn, ref S[825])) > 0d) ? 8d : 0d));
}
public static Val Kindling_27_ignite(Val self, Val G_174) { bool was_175 = (J.N(J.Get(self, N.burn, ref S[827])) > 0d);
_ = J.Set(self, N.burn, ref S[828], 9d);
if (!was_175) { _ = M_audio.sfx_20((Val)("burn"), 1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[829]), J.O(L9, 26d, 16752704d, 5d, 0.7d, 0.5d, 3d));
_ = J.M(G_174, N.hintOnce, ref S[830], "kindling", "Hot air rises. Jump into the column above the fire and ride it up.", 8d);
}
return (Val)(!was_175);
}
public static Val Kindling_27_douse(Val self) { if ((J.N(J.Get(self, N.burn, ref S[832])) <= 0d)) { return (Val)(false);
}
_ = J.Set(self, N.burn, ref S[833], 0d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[834]), J.O(L9, 14d, 9079450d, 3d, 0.7d, 0.45d, 2d));
return (Val)(true);
}
public static Val Kindling_27_update(Val self, Val dt_176, Val G_177) { _ = J.Set(self, N.t, ref S[836], J.Add(J.Get(self, N.t, ref S[835]), dt_176));
_ = J.Set(self, N.burn, ref S[838], Lib.Max(0d, (J.N(J.Get(self, N.burn, ref S[837])) - J.N(dt_176))));
double k_178 = Lib.Min(1d, (J.N(J.Get(self, N.burn, ref S[839])) / 1.5d));
double f_179 = (1d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[840])) * 11d)) * 0.12d));
_ = J.M(J.Get(J.Get(self, N.flame, ref S[841]), N.scale, ref S[842]), N.set, ref S[843], (((3d * k_178) * f_179) + 0.01d), (((4.2d * k_178) * f_179) + 0.01d), 1d);
if (!J.T(J.Get(self, N.burn, ref S[844]))) { return default(Val);
}
if ((Lib.Random() < (J.N(dt_176) * 30d))) { _ = M_fx.spawn_19(J.M(v3_14, N.set, ref S[845], (J.Xn(J.Get(self, N.pos, ref S[846]), ref S[847]) + ((Lib.Random() - 0.5d) * 1.4d)), (J.Yn(J.Get(self, N.pos, ref S[848]), ref S[849]) + 1d), (J.Zn(J.Get(self, N.pos, ref S[850]), ref S[851]) + ((Lib.Random() - 0.5d) * 1.4d))), J.O(L2, ((Lib.Random() - 0.5d) * 0.6d), (5d + (Lib.Random() * 4d)), ((Lib.Random() - 0.5d) * 0.6d)), J.O(L10, ((Lib.Random() < 0.5d) ? 16756816d : 16769184d), 0.9d, 0.35d, 0.4d));
}
Val pl_180 = J.Get(G_177, N.player, ref S[852]);
if ((((Lib.Hypot((J.Xn(J.Get(pl_180, N.pos, ref S[861]), ref S[862]) - J.Xn(J.Get(self, N.pos, ref S[863]), ref S[864])), (J.Zn(J.Get(pl_180, N.pos, ref S[865]), ref S[866]) - J.Zn(J.Get(self, N.pos, ref S[867]), ref S[868]))) < 2.3d) && (J.Yn(J.Get(pl_180, N.pos, ref S[873]), ref S[874]) > (J.Yn(J.Get(self, N.pos, ref S[875]), ref S[876]) + 0.8d))) && (J.Yn(J.Get(pl_180, N.pos, ref S[882]), ref S[883]) < (J.Yn(J.Get(self, N.pos, ref S[884]), ref S[885]) + J.Gn(self, N.rise, ref S[886]))))) { _ = J.Set(pl_180, N.lift, ref S[888], Lib.Max(J.N(J.Get(pl_180, N.lift, ref S[887])), 10d));
}
return default(Val);
}
public static Val Sapling_28_ctor(Val self, Val pos_181, Val h_182, Val scene_183, Val G_184) { _ = J.Set(self, N.pos, ref S[890], J.M(pos_181, N.clone, ref S[889]));
_ = J.Set(self, N.h, ref S[891], h_182);
_ = J.Set(self, N.k, ref S[892], 0d);
_ = J.Set(self, N.life, ref S[893], 0d);
_ = J.Set(self, N.top, ref S[897], J.M(J.M(pos_181, N.clone, ref S[894]), N.setY, ref S[895], (J.Yn(pos_181, ref S[896]) + 0.8d)));
Val g_185 = (Val)new Three.Group();
_ = J.M(J.Get(g_185, N.position, ref S[898]), N.copy, ref S[899], pos_181);
_ = J.Set(self, N.stem, ref S[900], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.14d, 0.22d, 1d, 6d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L0, 8018490d)))));
_ = J.M(J.Get(J.Get(self, N.stem, ref S[901]), N.geometry, ref S[902]), N.translate, ref S[903], 0d, 0.5d, 0d);
_ = J.Set(J.Get(self, N.stem, ref S[905]), N.castShadow, ref S[906], true);
_ = J.M(g_185, N.add, ref S[907], J.Get(self, N.stem, ref S[908]));
_ = J.Set(self, N.leafMat, ref S[909], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 9079402d, true))));
_ = J.Set(self, N.pad, ref S[910], (Val)new Three.Group());
_ = J.M(g_185, N.add, ref S[911], J.Get(self, N.pad, ref S[912]));
{ double i_186 = 0d;
for (; (i_186 < 5d); i_186++) { { double a_187 = ((i_186 / 5d) * 6.283d);
Val m_188 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.75d, 7d, 4d), J.Get(self, N.leafMat, ref S[913]));
_ = J.M(J.Get(m_188, N.scale, ref S[914]), N.set, ref S[915], 1d, 0.28d, 0.6d);
_ = J.M(J.Get(m_188, N.position, ref S[916]), N.set, ref S[917], (Lib.Cos(a_187) * 0.75d), 0d, (Lib.Sin(a_187) * 0.75d));
_ = J.Set(J.Get(m_188, N.rotation, ref S[919]), N.y, ref S[920], (-a_187));
_ = J.Set(m_188, N.castShadow, ref S[921], true);
_ = J.M(J.Get(self, N.pad, ref S[922]), N.add, ref S[923], m_188);
} } }
_ = J.M(scene_183, N.add, ref S[924], g_185);
_ = J.Set(self, N.obj, ref S[925], g_185);
_ = J.Set(self, N.plat, ref S[930], J.O(L14, J.X(pos_181, ref S[926]), J.Z(pos_181, ref S[927]), 1.45d, (J.Yn(pos_181, ref S[928]) + 0.6d), (J.Yn(pos_181, ref S[929]) + 0.1d), false, g_185));
_ = J.M(J.Get(G_184, N.platforms, ref S[931]), N.push, ref S[932], J.Get(self, N.plat, ref S[933]));
_ = J.M(self, N.set, ref S[934], 0d);
return default(Val);
}
public static Val Sapling_28_get_grown(Val self) { return (Val)((J.Gn(self, N.life, ref S[936]) > 0d));
}
public static Val Sapling_28_set(Val self, Val k_189) { double y_190 = (0.6d + ((J.N(J.Get(self, N.h, ref S[937])) - 0.6d) * J.N(k_189)));
_ = J.M(J.Get(J.Get(self, N.stem, ref S[938]), N.scale, ref S[939]), N.set, ref S[940], 1d, y_190, 1d);
_ = J.Set(J.Get(J.Get(self, N.pad, ref S[943]), N.position, ref S[944]), N.y, ref S[945], y_190);
_ = J.M(J.Get(J.Get(self, N.pad, ref S[946]), N.scale, ref S[947]), N.setScalar, ref S[948], (0.45d + (0.55d * J.N(k_189))));
_ = J.Set(J.Get(self, N.plat, ref S[952]), N.top, ref S[953], ((J.Yn(J.Get(self, N.pos, ref S[950]), ref S[951]) + y_190) + 0.12d));
_ = J.Set(J.Get(self, N.plat, ref S[957]), N.bottom, ref S[958], (J.N(J.Get(J.Get(self, N.plat, ref S[955]), N.top, ref S[956])) - 0.6d));
_ = J.Set(J.Get(self, N.plat, ref S[960]), N.solid, ref S[961], (J.N(k_189) > 0.15d));
_ = J.Set(J.Get(self, N.top, ref S[965]), N.y, ref S[966], (J.Yn(J.Get(self, N.pos, ref S[963]), ref S[964]) + y_190));
return default(Val);
}
public static Val Sapling_28_water(Val self, Val G_191) { bool was_192 = (J.Gn(self, N.life, ref S[968]) > 0d);
_ = J.Set(self, N.life, ref S[969], 30d);
if (!was_192) { _ = M_audio.sfx_20((Val)("pop"), 1d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[970]), J.O(L9, 22d, 10217594d, 4d, 0.6d, 0.4d, 2d));
_ = J.M(G_191, N.hintOnce, ref S[971], "sapling", "Thirsty saplings shoot up when watered, but only for a while. Fire withers them.", 8d);
}
return (Val)(true);
}
public static Val Sapling_28_wither(Val self) { if ((J.Gn(self, N.life, ref S[973]) <= 0d)) { return (Val)(false);
}
_ = J.Set(self, N.life, ref S[974], 0d);
_ = M_fx.burst_22(J.Get(self, N.top, ref S[975]), J.O(L1, 16d, 10518608d, 3d, 0.7d, 0.4d));
return (Val)(true);
}
public static Val Sapling_28_update(Val self, Val dt_193) { if ((J.Gn(self, N.life, ref S[977]) > 0d)) { _ = J.Set(self, N.life, ref S[979], (J.Gn(self, N.life, ref S[978]) - J.N(dt_193)));
}
double want_194 = ((J.Gn(self, N.life, ref S[981]) > 0d) ? 1d : 0d);
_ = J.Set(self, N.k, ref S[984], J.Add(J.Get(self, N.k, ref S[982]), (Val)(((want_194 - J.N(J.Get(self, N.k, ref S[983]))) * Lib.Min(1d, (J.N(dt_193) * (J.T(want_194) ? 3d : 1.2d)))))));
_ = J.M(self, N.set, ref S[985], J.Get(self, N.k, ref S[986]));
_ = J.M(J.Get(J.Get(self, N.leafMat, ref S[987]), N.color, ref S[988]), N.setHex, ref S[989], ((J.Gn(self, N.life, ref S[991]) > 0d) ? ((J.Gn(self, N.life, ref S[993]) < 5d) ? 12103776d : 7323466d) : 9079402d));
return default(Val);
}
public static Val Boulder_29_ctor(Val self, Val pos_195, Val home_196, Val scene_197, Val G_198) { _ = J.Set(self, N.pos, ref S[995], J.M(pos_195, N.clone, ref S[994]));
_ = J.Set(self, N.start, ref S[997], J.M(pos_195, N.clone, ref S[996]));
_ = J.Set(self, N.home, ref S[999], J.M(home_196, N.clone, ref S[998]));
_ = J.Set(self, N.vel, ref S[1000], (Val)new Three.Vector3());
_ = J.Set(self, N.r, ref S[1001], 1.05d);
Val geo_199 = (Val)new Three.DodecahedronGeometry(1.15d, 0d);
{ Val pa_200 = J.Get(J.Get(geo_199, N.attributes, ref S[1002]), N.position, ref S[1003]);
{ double i_201 = 0d;
for (; (i_201 < J.N(J.Get(pa_200, N.count, ref S[1005]))); i_201++) { { _ = J.M(pa_200, N.setY, ref S[1006], i_201, (J.N(J.M(pa_200, N.getY, ref S[1007], i_201)) * 0.82d));
} } }
_ = J.M(geo_199, N.computeVertexNormals, ref S[1008]);
}
_ = J.Set(self, N.mesh, ref S[1009], (Val)new Three.Mesh(geo_199, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 10130086d, true)))));
_ = J.Set(J.Get(self, N.mesh, ref S[1011]), N.castShadow, ref S[1012], true);
_ = J.Set(J.Get(self, N.mesh, ref S[1014]), N.receiveShadow, ref S[1015], true);
_ = J.M(scene_197, N.add, ref S[1016], J.Get(self, N.mesh, ref S[1017]));
_ = J.Set(self, N.plat, ref S[1025], J.O(L15, J.X(pos_195, ref S[1018]), J.Z(pos_195, ref S[1019]), J.Get(self, N.r, ref S[1020]), (J.Yn(pos_195, ref S[1021]) + 1.8d), J.Y(pos_195, ref S[1022]), J.Y(pos_195, ref S[1023]), true, J.Get(self, N.mesh, ref S[1024])));
_ = J.M(J.Get(G_198, N.platforms, ref S[1026]), N.push, ref S[1027], J.Get(self, N.plat, ref S[1028]));
_ = J.M(self, N.place, ref S[1029]);
return default(Val);
}
public static Val Boulder_29_push(Val self, Val fx_202, Val fz_203) { _ = J.M(J.Get(self, N.vel, ref S[1030]), N.set, ref S[1031], (J.N(fx_202) * 9d), 0d, (J.N(fz_203) * 9d));
_ = M_audio.sfx_20((Val)("terra"), 1d);
return default(Val);
}
public static Val Boulder_29_place(Val self) { double gy_204 = M_world.groundAt_143(J.Xn(J.Get(self, N.pos, ref S[1032]), ref S[1033]), J.Zn(J.Get(self, N.pos, ref S[1034]), ref S[1035]), (J.Yn(J.Get(self, N.pos, ref S[1036]), ref S[1037]) + 2d));
if ((gy_204 > (-100000000d))) { _ = J.Set(J.Get(self, N.pos, ref S[1039]), N.y, ref S[1040], gy_204);
}
_ = J.M(J.Get(J.Get(self, N.mesh, ref S[1041]), N.position, ref S[1042]), N.set, ref S[1043], J.X(J.Get(self, N.pos, ref S[1044]), ref S[1045]), (J.Yn(J.Get(self, N.pos, ref S[1046]), ref S[1047]) + 0.9d), J.Z(J.Get(self, N.pos, ref S[1048]), ref S[1049]));
_ = Lib.Object_assign(J.Get(self, N.plat, ref S[1050]), J.O(L16, J.X(J.Get(self, N.pos, ref S[1051]), ref S[1052]), J.Z(J.Get(self, N.pos, ref S[1053]), ref S[1054]), (J.Yn(J.Get(self, N.pos, ref S[1055]), ref S[1056]) + 1.8d), J.Y(J.Get(self, N.pos, ref S[1057]), ref S[1058]), J.Y(J.Get(self, N.pos, ref S[1059]), ref S[1060])));
return default(Val);
}
public static Val Boulder_29_update(Val self, Val dt_205, Val G_206) { double nx_208 = default(double);
double nz_209 = default(double);
double sp_207 = Lib.Hypot(J.Xn(J.Get(self, N.vel, ref S[1061]), ref S[1062]), J.Zn(J.Get(self, N.vel, ref S[1063]), ref S[1064]));
if ((sp_207 < 0.05d)) { return default(Val);
}
nx_208 = (J.Xn(J.Get(self, N.pos, ref S[1065]), ref S[1066]) + (J.Xn(J.Get(self, N.vel, ref S[1067]), ref S[1068]) * J.N(dt_205)));
nz_209 = (J.Zn(J.Get(self, N.pos, ref S[1069]), ref S[1070]) + (J.Zn(J.Get(self, N.vel, ref S[1071]), ref S[1072]) * J.N(dt_205)));
double ny_210 = M_world.groundAt_143(nx_208, nz_209, (J.Yn(J.Get(self, N.pos, ref S[1073]), ref S[1074]) + 2d));
Val blocked_211 = (J.T(out Val t62, (Val)(((((ny_210 < (-100000000d)) || (ny_210 > (J.Yn(J.Get(self, N.pos, ref S[1077]), ref S[1078]) + 1d))) || (M_world.distToEdge_149(nx_208, nz_209) < 3d)) || (Lib.Hypot((nx_208 - J.Xn(J.Get(self, N.home, ref S[1083]), ref S[1084])), (nz_209 - J.Zn(J.Get(self, N.home, ref S[1085]), ref S[1086]))) > 15d)))) ? t62 : J.M(M_world.colliders_152, N.some, ref S[1087], J.F1((_54, c_212) => (Val)(((!J.T(J.Get(c_212, N.camOnly, ref S[1088])) && (J.N(J.Get(c_212, N.top, ref S[1092])) > (J.Yn(J.Get(self, N.pos, ref S[1093]), ref S[1094]) + 0.5d))) && ((Math.Pow((nx_208 - J.Xn(c_212, ref S[1099])), 2d) + Math.Pow((nz_209 - J.Zn(c_212, ref S[1100])), 2d)) < Math.Pow((J.Gn(c_212, N.r, ref S[1101]) + J.Gn(self, N.r, ref S[1102])), 2d)))))));
if (J.T(blocked_211)) { _ = J.M(J.Get(self, N.vel, ref S[1103]), N.multiplyScalar, ref S[1104], (-0.2d));
if ((Lib.Hypot(J.Xn(J.Get(self, N.vel, ref S[1109]), ref S[1110]), J.Zn(J.Get(self, N.vel, ref S[1111]), ref S[1112])) < 0.6d)) { _ = J.M(J.Get(self, N.vel, ref S[1113]), N.set, ref S[1114], 0d, 0d, 0d);
}
return default(Val);
}
_ = J.Set(J.Get(self, N.pos, ref S[1116]), N.x, ref S[1117], nx_208);
_ = J.Set(J.Get(self, N.pos, ref S[1119]), N.z, ref S[1120], nz_209);
_ = J.Set(J.Tmp(out Val t67, J.Get(J.Get(self, N.mesh, ref S[1121]), N.rotation, ref S[1122])), N.x, ref S[1127], (J.Xn(t67, ref S[1123]) + ((J.Zn(J.Get(self, N.vel, ref S[1124]), ref S[1125]) * J.N(dt_205)) / J.Gn(self, N.r, ref S[1126]))));
_ = J.Set(J.Tmp(out Val t68, J.Get(J.Get(self, N.mesh, ref S[1128]), N.rotation, ref S[1129])), N.z, ref S[1134], (J.Zn(t68, ref S[1130]) - ((J.Xn(J.Get(self, N.vel, ref S[1131]), ref S[1132]) * J.N(dt_205)) / J.Gn(self, N.r, ref S[1133]))));
{ Arr t69 = J.It(J.Get(J.Get(G_206, N.quests, ref S[1135]), N.plates, ref S[1136])); for (int it69 = 0; it69 < t69.n; it69++) { Val ps_213 = t69.a[it69];
{ { Arr t70 = J.It(J.Get(ps_213, N.plates, ref S[1137])); for (int it70 = 0; it70 < t70.n; it70++) { Val pl_214 = t70.a[it70];
{ if (((Lib.Hypot((J.Xn(J.Get(pl_214, N.pos, ref S[1146]), ref S[1147]) - J.Xn(J.Get(self, N.pos, ref S[1148]), ref S[1149])), (J.Zn(J.Get(pl_214, N.pos, ref S[1150]), ref S[1151]) - J.Zn(J.Get(self, N.pos, ref S[1152]), ref S[1153]))) < 1.2d) && (sp_207 < 8d))) { _ = J.M(J.Get(self, N.vel, ref S[1154]), N.multiplyScalar, ref S[1155], 0.2d);
_ = M_audio.sfx_20((Val)("clang"), 1d);
}
} } }
} } }
_ = J.M(J.Get(self, N.vel, ref S[1156]), N.multiplyScalar, ref S[1157], Lib.Max(0d, (1d - (J.N(dt_205) * 2.2d))));
if ((sp_207 < 0.4d)) { _ = J.M(J.Get(self, N.vel, ref S[1158]), N.set, ref S[1159], 0d, 0d, 0d);
}
_ = J.M(self, N.place, ref S[1160]);
if ((Lib.Random() < (J.N(dt_205) * 20d))) { _ = M_fx.spawn_19(J.M(v3_14, N.set, ref S[1161], J.X(J.Get(self, N.pos, ref S[1162]), ref S[1163]), (J.Yn(J.Get(self, N.pos, ref S[1164]), ref S[1165]) + 0.1d), J.Z(J.Get(self, N.pos, ref S[1166]), ref S[1167])), J.O(L2, ((Lib.Random() - 0.5d) * 2d), 1d, ((Lib.Random() - 0.5d) * 2d)), J.O(L3, 14272936d, 0.5d, 0.35d));
}
return default(Val);
}
public static Val Quests_30_ctor(Val self, Val G_215) { Val s_216 = default(Val);
Val stone_224 = default(Val);
_ = J.Set(self, N.G, ref S[1168], G_215);
s_216 = J.Get(G_215, N.scene, ref S[1169]);
_ = J.Set(self, N.blossoms, ref S[1170], (Val)J.O0());
_ = J.Set(self, N.groups, ref S[1171], J.A());
_ = J.Set(self, N.plates, ref S[1172], J.A());
_ = J.Set(self, N.nests, ref S[1173], J.A());
_ = J.Set(self, N.runs, ref S[1174], J.A());
_ = J.Set(self, N.charges, ref S[1175], J.A());
_ = J.Set(self, N.summits, ref S[1176], J.A());
_ = J.Set(self, N.kindling, ref S[1177], J.A());
_ = J.Set(self, N.saplings, ref S[1178], J.A());
_ = J.Set(self, N.boulders, ref S[1179], J.A());
Val B_217(string id_227, string isle_228, Val pos_229) { _ = J.SetK(J.Get(self, N.blossoms, ref S[1181]), id_227, J.New((Val)Blossom_17, id_227, isle_228, pos_229, s_216));
return default(Val);
}
Val C_218(string kind_230, string id_231, double lx_232, double lz_233, double hold_234) { Val c_235 = J.New((Val)Charge_19, kind_230, M_world.P_145((Val)(id_231), lx_232, lz_233, 0d), hold_234, s_216);
_ = J.M(J.Get(self, N.charges, ref S[1182]), N.push, ref S[1183], c_235);
return c_235;
}
Val group_219(string id_236, string isle_237, Val list_238, Val bpos_239) { _ = B_217(id_236, isle_237, bpos_239);
_ = J.M(J.Get(self, N.groups, ref S[1184]), N.push, ref S[1185], J.New((Val)ChargeGroup_20, id_236, list_238, J.F2((_59, g_240, q_241) => J.M(self, N.solve, ref S[1186], id_236, q_241))));
return default(Val);
}
Val plates_220(string id_242, string isle_243, Val spots_244, Val cage_245) { _ = B_217(id_242, isle_243, J.M(J.M(cage_245, N.clone, ref S[1187]), N.setY, ref S[1188], (J.Yn(cage_245, ref S[1189]) + 1.3d)));
_ = J.M(J.Get(self, N.plates, ref S[1190]), N.push, ref S[1191], J.New((Val)PlateSet_22, id_242, J.M(spots_244, N.map, ref S[1192], J.F1((_61, p61_0) => { Val i_246 = J.At(p61_0, 0d);
Val x_247 = J.At(p61_0, 1d);
Val z_248 = J.At(p61_0, 2d);
return J.New((Val)Plate_21, M_world.P_145(i_246, J.N(x_247), J.N(z_248), 0d), s_216); })), cage_245, s_216, J.F2((_62, g_249, q_250) => J.M(self, N.solve, ref S[1193], id_242, q_250))));
return default(Val);
}
Val nest_221(string id_251, string isle_252, Val pos_253) { _ = B_217(id_251, isle_252, J.M(J.M(pos_253, N.clone, ref S[1194]), N.setY, ref S[1195], (J.Yn(pos_253, ref S[1196]) + 1.4d)));
_ = J.M(J.Get(self, N.nests, ref S[1197]), N.push, ref S[1198], J.New((Val)GloomNest_23, id_251, isle_252, pos_253, s_216));
return default(Val);
}
Val run_222(string id_254, string isle_255, Val start_256, Val rings_257, double limit_258) { _ = B_217(id_254, isle_255, J.M(J.M(start_256, N.clone, ref S[1199]), N.setY, ref S[1200], (J.Yn(start_256, ref S[1201]) + 3.2d)));
_ = J.M(J.Get(self, N.runs, ref S[1202]), N.push, ref S[1203], J.New((Val)RingRun_25, id_254, start_256, rings_257, limit_258, s_216));
return default(Val);
}
Val R_223(string id_259, double lx_260, double lz_261, double up_262) => M_world.P_145((Val)(id_259), lx_260, lz_261, up_262);
_ = group_219("main-torch", "main", J.A(C_218("fire", "main", 34d, (-2d), 9d), C_218("fire", "main", 42d, (-14d), 9d), C_218("fire", "main", 28d, (-18d), 9d)), M_world.P_145((Val)("main"), 35d, (-11d), 1.4d));
_ = plates_220("main-plates", "main", J.A(J.A("main", (-30d), 20d), J.A("main", (-38d), 10d)), M_world.P_145((Val)("main"), (-42d), 22d, 0d));
_ = run_222("main-run", "main", M_world.P_145((Val)("main"), (-10d), 8d, 0d), J.A(R_223("main", (-16d), 2d, 1.6d), R_223("main", (-20d), (-4d), 2.2d), R_223("main", (-26d), (-8d), 3d), R_223("main", (-34d), (-12d), 1.5d), R_223("main", (-40d), (-4d), 2d), R_223("main", (-34d), 6d, 2d), R_223("main", (-22d), 10d, 2d)), 18d);
_ = group_219("mist-wheel", "mist", J.A(C_218("wind", "mist", 30d, 4d, 7d), C_218("wind", "mist", 37d, 14d, 7d), C_218("wind", "mist", 26d, 18d, 7d)), M_world.P_145((Val)("mist"), 31d, 12d, 1.4d));
_ = nest_221("mist-nest", "mist", M_world.P_145((Val)("mist"), 4d, (-36d), 0d));
_ = group_219("mist-basin", "mist", J.A(C_218("water", "mist", (-32d), (-12d), 9d), C_218("water", "mist", (-28d), (-24d), 9d), C_218("water", "mist", (-38d), (-22d), 9d)), M_world.P_145((Val)("mist"), (-33d), (-19d), 1.4d));
_ = run_222("gale-run", "gale", M_world.P_145((Val)("gale"), 26d, (-12d), 0d), J.A(R_223("gale", 16d, (-14d), 1.6d), R_223("gale", 4d, (-14d), 2d), R_223("gale", (-7d), (-9d), 6d), R_223("gale", (-7d), (-9d), 13d), R_223("gc1", 0d, 0d, 5d), R_223("gale", (-24d), (-4d), 6d), R_223("gale", (-16d), 6d, 2d)), 26d);
_ = plates_220("gale-plates", "gale", J.A(J.A("gale", (-18d), 24d), J.A("gale", (-30d), 6d)), M_world.P_145((Val)("gale"), (-32d), 20d, 0d));
_ = group_219("dusk-torch", "dusk", J.A(C_218("fire", "dusk", (-30d), 24d, 12d), C_218("fire", "dusk", (-20d), 20d, 12d), C_218("fire", "dusk", (-26d), 33d, 12d)), M_world.P_145((Val)("dusk"), (-25d), 26d, 1.4d));
_ = nest_221("dusk-nest", "dusk", M_world.P_145((Val)("dusk"), 22d, (-28d), 0d));
_ = group_219("hush-mix", "hush", J.A(C_218("fire", "hush", 22d, 4d, 10d), C_218("water", "hush", 27d, 13d, 10d), C_218("fire", "hush", 17d, 17d, 10d), C_218("wind", "hush", 12d, 8d, 10d)), M_world.P_145((Val)("hush"), 20d, 11d, 1.4d));
_ = run_222("hush-run", "hush", M_world.P_145((Val)("hush"), (-24d), 8d, 0d), J.A(R_223("hush", (-18d), 18d, 1.6d), R_223("hush", (-4d), 26d, 1.8d), R_223("hush", 12d, 24d, 2d), R_223("hush", 24d, 12d, 2.4d), R_223("hush", 26d, (-6d), 2d), R_223("hush", 14d, (-22d), 2d), R_223("hush", (-6d), (-26d), 2d), R_223("hush", (-22d), (-14d), 2d)), 34d);
stone_224 = stoneMat_15();
Val slab_225(double x_263, double y_264, double z_265, double r_266, double h_267, double rot_268) { Val m_269 = (Val)new Three.Mesh((Val)new Three.BoxGeometry((r_266 * 1.9d), h_267, (r_266 * 1.9d)), stone_224);
_ = J.M(J.Get(m_269, N.position, ref S[1204]), N.set, ref S[1205], x_263, (y_264 - (h_267 / 2d)), z_265);
_ = J.Set(J.Get(m_269, N.rotation, ref S[1207]), N.y, ref S[1208], rot_268);
_ = J.Set(m_269, N.castShadow, ref S[1209], true);
_ = J.Set(m_269, N.receiveShadow, ref S[1210], true);
_ = J.M(s_216, N.add, ref S[1211], m_269);
Val pf_270 = J.O(L14, x_263, z_265, r_266, y_264, (y_264 - h_267), true, m_269);
_ = J.M(J.Get(G_215, N.platforms, ref S[1212]), N.push, ref S[1213], pf_270);
return pf_270;
}
Val summit_226(string id_271, string isle_272, Val pos_273, double r_274) { _ = B_217(id_271, isle_272, J.M(J.M(pos_273, N.clone, ref S[1214]), N.setY, ref S[1215], (J.Yn(pos_273, ref S[1216]) + 1.3d)));
_ = J.M(J.Get(self, N.summits, ref S[1217]), N.push, ref S[1218], J.New((Val)Summit_26, id_271, pos_273, r_274));
return default(Val);
}
{ Val T_275 = M_world.P_145((Val)("main"), (-14d), (-28d), 0d);
double a0_276 = Lib.Atan2(28d, 14d);
double H_277 = 13d;
double by_278 = J.Yn(T_275, ref S[1219]);
Val geo_279 = (Val)new Three.CylinderGeometry(2.5d, 2.9d, (H_277 + 2d), 10d, 6d);
_ = J.M(geo_279, N.translate, ref S[1220], 0d, (((H_277 + 2d) / 2d) - 2d), 0d);
{ Val pa_282 = J.Get(J.Get(geo_279, N.attributes, ref S[1221]), N.position, ref S[1222]);
{ double i_283 = 0d;
for (; (i_283 < J.N(J.Get(pa_282, N.count, ref S[1224]))); i_283++) { { double x_284 = J.N(J.M(pa_282, N.getX, ref S[1225], i_283));
double y_285 = J.N(J.M(pa_282, N.getY, ref S[1226], i_283));
double z_286 = J.N(J.M(pa_282, N.getZ, ref S[1227], i_283));
double k_287 = ((1d + (Lib.Sin(((x_284 * 4.1d) + (y_285 * 1.7d))) * 0.04d)) + (Lib.Sin(((z_286 * 3.3d) - (y_285 * 2.2d))) * 0.04d));
_ = J.M(pa_282, N.setX, ref S[1228], i_283, (x_284 * k_287));
_ = J.M(pa_282, N.setZ, ref S[1229], i_283, (z_286 * k_287));
} } }
_ = J.M(geo_279, N.computeVertexNormals, ref S[1230]);
}
Val tw_280 = (Val)new Three.Mesh(geo_279, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 9077394d, true))));
_ = J.M(J.Get(tw_280, N.position, ref S[1231]), N.set, ref S[1232], J.X(T_275, ref S[1233]), by_278, J.Z(T_275, ref S[1234]));
_ = J.Set(J.Get(tw_280, N.userData, ref S[1236]), N.look, ref S[1237], "brick");
_ = J.Set(tw_280, N.castShadow, ref S[1238], true);
_ = J.Set(tw_280, N.receiveShadow, ref S[1239], true);
_ = J.M(s_216, N.add, ref S[1240], tw_280);
{ double i_288 = 0d;
for (; (i_288 < 10d); i_288++) { { if (((i_288 == 3d) || (i_288 == 7d))) { continue;
}
double a_289 = ((i_288 / 10d) * 6.283d);
Val m_290 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(0.9d, 0.8d, 0.6d), stone_224);
_ = J.M(J.Get(m_290, N.position, ref S[1241]), N.set, ref S[1242], (Lib.Cos(a_289) * 2.25d), (H_277 + 0.4d), (Lib.Sin(a_289) * 2.25d));
_ = J.Set(J.Get(m_290, N.rotation, ref S[1244]), N.y, ref S[1245], (-a_289));
_ = J.Set(m_290, N.castShadow, ref S[1246], true);
_ = J.M(tw_280, N.add, ref S[1247], m_290);
} } }
_ = J.M(J.Get(G_215, N.platforms, ref S[1248]), N.push, ref S[1249], J.O(L14, J.X(T_275, ref S[1250]), J.Z(T_275, ref S[1251]), 2.7d, (by_278 + H_277), (by_278 - 2d), true, tw_280));
_ = J.M(M_world.colliders_152, N.push, ref S[1252], J.O(L17, J.X(T_275, ref S[1253]), J.Z(T_275, ref S[1254]), 2.6d, (by_278 + H_277), true));
{ double k_291 = 0d;
for (; (k_291 < 6d); k_291++) { { double a_292 = ((a0_276 + 0.55d) + (k_291 * 0.87d));
_ = slab_225((J.Xn(T_275, ref S[1255]) + (Lib.Cos(a_292) * 4.1d)), ((by_278 + 6d) + (k_291 * 1.2d)), (J.Zn(T_275, ref S[1256]) + (Lib.Sin(a_292) * 4.1d)), 1.4d, 0.55d, (-a_292));
} } }
{ double k_293 = 0d;
for (; (k_293 < 3d); k_293++) { { double a_294 = ((a0_276 + 0.4d) - (k_293 * 0.6d));
double r_295 = (4.6d + (k_293 * 0.7d));
Val m_296 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.6d, 0.5d, 1.4d), stone_224);
double gx_297 = (J.Xn(T_275, ref S[1257]) + (Lib.Cos(a_294) * r_295));
double gz_298 = (J.Zn(T_275, ref S[1258]) + (Lib.Sin(a_294) * r_295));
_ = J.M(J.Get(m_296, N.position, ref S[1259]), N.set, ref S[1260], gx_297, (M_world.groundAt_143(gx_297, gz_298, (by_278 + 4d)) + 0.2d), gz_298);
_ = J.M(J.Get(m_296, N.rotation, ref S[1261]), N.set, ref S[1262], (0.2d * k_293), a_294, 0.3d);
_ = J.Set(m_296, N.castShadow, ref S[1263], true);
_ = J.M(s_216, N.add, ref S[1264], m_296);
} } }
Val kp_281 = (Val)new Three.Vector3((J.Xn(T_275, ref S[1265]) + (Lib.Cos((a0_276 + 0.35d)) * 6.4d)), 0d, (J.Zn(T_275, ref S[1266]) + (Lib.Sin((a0_276 + 0.35d)) * 6.4d)));
_ = J.Set(kp_281, N.y, ref S[1269], M_world.groundAt_143(J.Xn(kp_281, ref S[1267]), J.Zn(kp_281, ref S[1268]), (by_278 + 4d)));
_ = J.M(J.Get(self, N.kindling, ref S[1270]), N.push, ref S[1271], J.New((Val)Kindling_27, kp_281, ((by_278 + 7.8d) - J.Yn(kp_281, ref S[1272])), s_216));
_ = summit_226("main-tower", "main", (Val)new Three.Vector3(J.X(T_275, ref S[1273]), (by_278 + H_277), J.Z(T_275, ref S[1274])), 2.6d);
}
{ Val TR_299 = default(Val);
Val u_301 = default(Val);
Val side_302 = default(Val);
TR_299 = M_world.P_145((Val)("mist"), (-14d), (-27d), 0d);
Val C0_300 = M_world.P_145((Val)("mist"), 0d, 0d, 0d);
u_301 = J.M((Val)new Three.Vector3((J.Xn(C0_300, ref S[1275]) - J.Xn(TR_299, ref S[1276])), 0d, (J.Zn(C0_300, ref S[1277]) - J.Zn(TR_299, ref S[1278]))), N.normalize, ref S[1279]);
side_302 = (Val)new Three.Vector3((-J.Zn(u_301, ref S[1280])), 0d, J.X(u_301, ref S[1281]));
double H_303 = 9d;
Val trunk_304 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.95d, 1.5d, (H_303 + 1d), 8d), M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 6965808d, true))));
_ = J.M(J.Get(trunk_304, N.position, ref S[1282]), N.set, ref S[1283], J.X(TR_299, ref S[1284]), ((J.Yn(TR_299, ref S[1285]) + ((H_303 + 1d) / 2d)) - 1d), J.Z(TR_299, ref S[1286]));
_ = J.Set(trunk_304, N.castShadow, ref S[1287], true);
_ = J.M(s_216, N.add, ref S[1288], trunk_304);
Val leaf_305 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 5214014d, true)));
{ double i_306 = 0d;
for (; (i_306 < 11d); i_306++) { { double a_307 = (((i_306 / 8d) * 6.283d) + ((i_306 > 7d) ? 0.4d : 0d));
double r_308 = ((i_306 == 0d) ? 0d : ((i_306 > 7d) ? 1.4d : 2.5d));
double up_309 = ((i_306 > 7d) ? 1.1d : 0d);
Val m_310 = (Val)new Three.Mesh((Val)new Three.IcosahedronGeometry(((i_306 == 0d) ? 2.4d : ((i_306 > 7d) ? 1.5d : 1.8d)), 1d), leaf_305);
_ = J.Set(J.Get(m_310, N.scale, ref S[1290]), N.y, ref S[1291], 0.5d);
_ = J.M(J.Get(m_310, N.position, ref S[1292]), N.set, ref S[1293], (J.Xn(TR_299, ref S[1294]) + (Lib.Cos(a_307) * r_308)), ((((J.Yn(TR_299, ref S[1295]) + H_303) - 0.75d) - ((i_306 % 2d) * 0.35d)) + up_309), (J.Zn(TR_299, ref S[1296]) + (Lib.Sin(a_307) * r_308)));
_ = J.Set(m_310, N.castShadow, ref S[1297], true);
_ = J.Set(m_310, N.receiveShadow, ref S[1298], true);
_ = J.M(s_216, N.add, ref S[1299], m_310);
} } }
{ double i_311 = 0d;
for (; (i_311 < 4d); i_311++) { { double a_312 = ((i_311 * 1.57d) + 0.5d);
Val br_313 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.18d, 0.32d, 3.2d, 5d), J.Get(trunk_304, N.material, ref S[1300]));
_ = J.M(J.Get(br_313, N.position, ref S[1301]), N.set, ref S[1302], (J.Xn(TR_299, ref S[1303]) + (Lib.Cos(a_312) * 1.1d)), ((J.Yn(TR_299, ref S[1304]) + H_303) - 2.4d), (J.Zn(TR_299, ref S[1305]) + (Lib.Sin(a_312) * 1.1d)));
_ = J.M(J.Get(br_313, N.rotation, ref S[1306]), N.set, ref S[1307], (Lib.Sin(a_312) * 0.7d), 0d, ((-Lib.Cos(a_312)) * 0.7d));
_ = J.M(s_216, N.add, ref S[1308], br_313);
} } }
_ = J.M(J.Get(G_215, N.platforms, ref S[1309]), N.push, ref S[1310], J.O(L18, J.X(TR_299, ref S[1311]), J.Z(TR_299, ref S[1312]), 3d, (J.Yn(TR_299, ref S[1313]) + H_303), ((J.Yn(TR_299, ref S[1314]) + H_303) - 1.2d), true));
_ = J.M(M_world.colliders_152, N.push, ref S[1315], J.O(L6, J.X(TR_299, ref S[1316]), J.Z(TR_299, ref S[1317]), 1.2d, ((J.Yn(TR_299, ref S[1318]) + H_303) - 1.3d)));
_ = J.M(J.A(6.9d, 4.6d, 2.3d), N.forEach, ref S[1319], J.F2((_68, h_314, k_315) => { double d_316 = (4.4d + (J.N(k_315) * 3d));
Val q_317 = J.M(J.M(J.M(TR_299, N.clone, ref S[1320]), N.addScaledVector, ref S[1321], u_301, d_316), N.addScaledVector, ref S[1322], side_302, (J.Eq(k_315, (Val)(1d)) ? 0.9d : 0d));
_ = J.Set(q_317, N.y, ref S[1326], M_world.groundAt_143(J.Xn(q_317, ref S[1323]), J.Zn(q_317, ref S[1324]), (J.Yn(TR_299, ref S[1325]) + 4d)));
_ = J.M(J.Get(self, N.saplings, ref S[1327]), N.push, ref S[1328], J.New((Val)Sapling_28, q_317, J.Add(h_314, (Val)((J.Yn(TR_299, ref S[1329]) - J.Yn(q_317, ref S[1330])))), s_216, G_215));
return default(Val);
}));
_ = summit_226("mist-grove", "mist", (Val)new Three.Vector3(J.X(TR_299, ref S[1331]), (J.Yn(TR_299, ref S[1332]) + H_303), J.Z(TR_299, ref S[1333])), 2.8d);
}
{ Val home_318 = M_world.P_145((Val)("gale"), (-18d), (-21d), 0d);
_ = plates_220("gale-boulders", "gale", J.A(J.A("gale", (-23d), (-26d)), J.A("gale", (-12d), (-27d))), M_world.P_145((Val)("gale"), (-17.5d), (-22d), 0d));
_ = J.M(J.Get(self, N.boulders, ref S[1334]), N.push, ref S[1335], J.New((Val)Boulder_29, M_world.P_145((Val)("gale"), (-23d), (-19d), 0d), home_318, s_216, G_215), J.New((Val)Boulder_29, M_world.P_145((Val)("gale"), (-12d), (-20d), 0d), home_318, s_216, G_215));
}
_ = group_219("dusk-bowls", "dusk", J.A(C_218("bowl", "dusk", 10d, 8d, 5d), C_218("bowl", "dusk", 14d, 8d, 5d), C_218("bowl", "dusk", 18d, 8d, 5d), C_218("bowl", "dusk", 18d, 12d, 5d), C_218("bowl", "dusk", 18d, 16d, 5d)), M_world.P_145((Val)("dusk"), 13d, 13d, 1.4d));
_ = J.Set(self, N.all, ref S[1337], Lib.Object_values(J.Get(self, N.blossoms, ref S[1336])));
return default(Val);
}
public static Val Quests_30_restore(Val self) { Val st_319 = J.Get(J.Get(self, N.G, ref S[1338]), N.state, ref S[1339]);
{ Arr t76 = J.Walk(J.Get(self, N.blossoms, ref S[1340])); for (int it76 = 0; it76 < t76.n; it76++) { string id_320 = J.S(t76.a[it76]);
{ if (J.T(J.GetK(J.Get(st_319, N.blossoms, ref S[1341]), id_320))) { _ = J.M(J.GetK(J.Get(self, N.blossoms, ref S[1342]), id_320), N.take, ref S[1343]);
}
} } }
{ Arr t77 = J.It(J.Get(self, N.groups, ref S[1344])); for (int it77 = 0; it77 < t77.n; it77++) { Val g_321 = t77.a[it77];
{ if (J.T(J.GetK(J.Get(st_319, N.solved, ref S[1345]), J.Get(g_321, N.id, ref S[1346])))) { _ = J.M(g_321, N.solve, ref S[1347], J.Get(self, N.G, ref S[1348]), true);
}
} } }
{ Arr t78 = J.It(J.Get(self, N.plates, ref S[1349])); for (int it78 = 0; it78 < t78.n; it78++) { Val p_322 = t78.a[it78];
{ if (J.T(J.GetK(J.Get(st_319, N.solved, ref S[1350]), J.Get(p_322, N.id, ref S[1351])))) { _ = J.M(p_322, N.solve, ref S[1352], J.Get(self, N.G, ref S[1353]), true);
}
} } }
{ Arr t79 = J.It(J.Get(self, N.nests, ref S[1354])); for (int it79 = 0; it79 < t79.n; it79++) { Val n_323 = t79.a[it79];
{ if (J.T(J.GetK(J.Get(st_319, N.solved, ref S[1355]), J.Get(n_323, N.id, ref S[1356])))) { _ = J.M(n_323, N.kill, ref S[1357], J.Get(self, N.G, ref S[1358]), true);
}
} } }
{ Arr t80 = J.It(J.Get(self, N.summits, ref S[1359])); for (int it80 = 0; it80 < t80.n; it80++) { Val m_324 = t80.a[it80];
{ if (J.T(J.GetK(J.Get(st_319, N.solved, ref S[1360]), J.Get(m_324, N.id, ref S[1361])))) { _ = J.Set(m_324, N.done, ref S[1362], true);
}
} } }
return default(Val);
}
public static Val Quests_30_solve(Val self, Val id_325, Val quiet_326) { Val G_327 = J.Get(self, N.G, ref S[1363]);
Val st_328 = J.Get(G_327, N.state, ref S[1364]);
Val b_329 = J.GetK(J.Get(self, N.blossoms, ref S[1365]), id_325);
if ((!J.T(quiet_326) && !J.T(J.GetK(J.Get(st_328, N.solved, ref S[1366]), id_325)))) { _ = J.SetK(J.Get(st_328, N.solved, ref S[1368]), id_325, 1d);
_ = J.M(J.Get(G_327, N.ui, ref S[1369]), N.banner, ref S[1370], "a trial is solved", "Heart Blossom", "Something pink has opened nearby");
_ = J.M(G_327, N.save, ref S[1371]);
}
_ = J.SetK(J.Get(st_328, N.solved, ref S[1373]), id_325, 1d);
if ((J.T(b_329) && !J.T(J.GetK(J.Get(st_328, N.blossoms, ref S[1374]), id_325)))) { _ = J.M(b_329, N.show, ref S[1375], quiet_326);
}
return default(Val);
}
public static Val Quests_30_onBlossom(Val self, Val b_330) { Val G_331 = J.Get(self, N.G, ref S[1376]);
Val st_332 = J.Get(G_331, N.state, ref S[1377]);
if (J.T(J.Get(b_330, N.taken, ref S[1378]))) { return default(Val);
}
_ = J.M(b_330, N.take, ref S[1379]);
_ = J.SetK(J.Get(st_332, N.blossoms, ref S[1382]), J.Get(b_330, N.id, ref S[1381]), 1d);
Val n_333 = J.M(self, N.count, ref S[1383]);
_ = M_audio.sfx_20((Val)("spark"), 1d);
_ = M_audio.sfx_20((Val)("wisp"), 1d);
_ = M_fx.burst_22(J.Get(b_330, N.pos, ref S[1384]), J.O(L1, 70d, 16752324d, 8d, 1.2d, 0.6d));
_ = J.M(G_331, N.addMotes, ref S[1385], 10d);
if (((J.N(n_333) % BLOSSOMS_PER_HEART_16) == 0d)) { _ = J.Set(st_332, N.maxHp, ref S[1387], (J.Gn(st_332, N.maxHp, ref S[1386]) + 1d));
_ = J.Set(J.Get(G_331, N.player, ref S[1390]), N.maxHp, ref S[1391], J.Get(st_332, N.maxHp, ref S[1389]));
_ = J.Set(J.Get(G_331, N.player, ref S[1394]), N.hp, ref S[1395], J.Get(st_332, N.maxHp, ref S[1393]));
_ = J.M(J.Get(G_331, N.ui, ref S[1396]), N.banner, ref S[1397], "heart blossoms", string.Concat(J.S(n_333), " of ", J.S(J.Len(J.Get(self, N.all, ref S[1398])))), "One more heart");
} else { _ = J.M(J.Get(G_331, N.ui, ref S[1399]), N.hint, ref S[1400], string.Concat(new string[] { "Heart blossom &nbsp; ", J.S(n_333), " / ", J.S(J.Len(J.Get(self, N.all, ref S[1401]))), " &nbsp;&middot;&nbsp; ", J.S((BLOSSOMS_PER_HEART_16 - (J.N(n_333) % BLOSSOMS_PER_HEART_16))), " more for a new heart" }), 6d);
}
_ = J.M(G_331, N.save, ref S[1402]);
return default(Val);
}
public static Val Quests_30_count(Val self) { return (Val)(J.KeyN(J.Get(J.Get(J.Get(self, N.G, ref S[1403]), N.state, ref S[1404]), N.blossoms, ref S[1405])));
}
public static Val Quests_30_countOn(Val self, Val isle_334) { return J.A(J.Len(J.M(J.Get(self, N.all, ref S[1406]), N.filter, ref S[1407], J.F1((_74, b_335) => (J.T(out Val t86, (Val)(J.Eq(J.Get(b_335, N.isle, ref S[1408]), isle_334))) ? J.Get(b_335, N.taken, ref S[1409]) : t86)))), J.Len(J.M(J.Get(self, N.all, ref S[1410]), N.filter, ref S[1411], J.F1((_75, b_336) => (Val)(J.Eq(J.Get(b_336, N.isle, ref S[1412]), isle_334))))));
}
public static Val Quests_30_fireAt(Val self, Val pos_337, Val r_338, Val dmg_339) { bool hit_340 = false;
{ Arr t87 = J.It(J.Get(self, N.charges, ref S[1413])); for (int it87 = 0; it87 < t87.n; it87++) { Val c_341 = t87.a[it87];
{ if ((!J.T(J.Get(J.Get(c_341, N.group, ref S[1414]), N.done, ref S[1415])) && (J.N(J.M(J.Get(c_341, N.top, ref S[1418]), N.distanceTo, ref S[1419], pos_337)) < J.N(J.Add(r_338, (Val)(1.3d)))))) { if ((J.Eq(J.Get(c_341, N.kind, ref S[1420]), (Val)("fire")) || J.Eq(J.Get(c_341, N.kind, ref S[1421]), (Val)("bowl")))) { if (J.T(J.M(c_341, N.fill, ref S[1422], J.Get(self, N.G, ref S[1423])))) { _ = (hit_340 = true);
}
} else if ((J.Eq(J.Get(c_341, N.kind, ref S[1424]), (Val)("water")) && J.T(J.Get(c_341, N.lit, ref S[1425])))) { _ = J.M(c_341, N.@out, ref S[1426], J.Get(self, N.G, ref S[1427]));
_ = (hit_340 = true);
}

}
} } }
{ Arr t88 = J.It(J.Get(self, N.kindling, ref S[1428])); for (int it88 = 0; it88 < t88.n; it88++) { Val k_342 = t88.a[it88];
{ if (((J.N(J.M(J.Get(k_342, N.top, ref S[1431]), N.distanceTo, ref S[1432], pos_337)) < J.N(J.Add(r_338, (Val)(1.6d)))) && J.T(J.M(k_342, N.ignite, ref S[1433], J.Get(self, N.G, ref S[1434]))))) { _ = (hit_340 = true);
}
} } }
{ Arr t89 = J.It(J.Get(self, N.saplings, ref S[1435])); for (int it89 = 0; it89 < t89.n; it89++) { Val p_343 = t89.a[it89];
{ if (((J.N(J.M(J.Get(p_343, N.top, ref S[1438]), N.distanceTo, ref S[1439], pos_337)) < J.N(J.Add(r_338, (Val)(1.4d)))) && J.T(J.M(p_343, N.wither, ref S[1440])))) { _ = (hit_340 = true);
}
} } }
if (J.T(dmg_339)) { { Arr t90 = J.It(J.Get(self, N.nests, ref S[1441])); for (int it90 = 0; it90 < t90.n; it90++) { Val n_344 = t90.a[it90];
{ if ((!J.T(J.Get(n_344, N.dead, ref S[1442])) && (J.N(J.M(J.Get(n_344, N.top, ref S[1445]), N.distanceTo, ref S[1446], pos_337)) < J.N(J.Add(r_338, (Val)(2d)))))) { _ = J.M(n_344, N.damage, ref S[1447], dmg_339, J.Get(self, N.G, ref S[1448]));
_ = (hit_340 = true);
}
} } }
}
return (Val)(hit_340);
}
public static Val Quests_30_waterAt(Val self, Val pos_345, Val r_346) { bool hit_347 = false;
bool near_348(Val q_349, Val rr_350) => ((Lib.Hypot((J.Xn(q_349, ref S[1453]) - J.Xn(pos_345, ref S[1454])), (J.Zn(q_349, ref S[1455]) - J.Zn(pos_345, ref S[1456]))) < J.N(rr_350)) && (Math.Abs((J.Yn(q_349, ref S[1459]) - J.Yn(pos_345, ref S[1460]))) < 5d));
{ Arr t91 = J.It(J.Get(self, N.charges, ref S[1461])); for (int it91 = 0; it91 < t91.n; it91++) { Val c_351 = t91.a[it91];
{ if ((!J.T(J.Get(J.Get(c_351, N.group, ref S[1462]), N.done, ref S[1463])) && near_348(J.Get(c_351, N.pos, ref S[1464]), J.Add(r_346, (Val)(1.2d))))) { if (J.Eq(J.Get(c_351, N.kind, ref S[1465]), (Val)("water"))) { if (J.T(J.M(c_351, N.fill, ref S[1466], J.Get(self, N.G, ref S[1467])))) { _ = (hit_347 = true);
}
} else if (((J.Eq(J.Get(c_351, N.kind, ref S[1468]), (Val)("fire")) || J.Eq(J.Get(c_351, N.kind, ref S[1469]), (Val)("bowl"))) && J.T(J.Get(c_351, N.lit, ref S[1470])))) { _ = J.M(c_351, N.@out, ref S[1471], J.Get(self, N.G, ref S[1472]));
_ = (hit_347 = true);
}

}
} } }
{ Arr t92 = J.It(J.Get(self, N.nests, ref S[1473])); for (int it92 = 0; it92 < t92.n; it92++) { Val n_352 = t92.a[it92];
{ if ((!J.T(J.Get(n_352, N.dead, ref S[1474])) && near_348(J.Get(n_352, N.pos, ref S[1475]), J.Add(r_346, (Val)(2d))))) { _ = J.Set(n_352, N.soak, ref S[1476], 6d);
_ = (hit_347 = true);
}
} } }
{ Arr t93 = J.It(J.Get(self, N.kindling, ref S[1477])); for (int it93 = 0; it93 < t93.n; it93++) { Val k_353 = t93.a[it93];
{ if ((near_348(J.Get(k_353, N.pos, ref S[1478]), J.Add(r_346, (Val)(1.5d))) && J.T(J.M(k_353, N.douse, ref S[1479])))) { _ = (hit_347 = true);
}
} } }
{ Arr t94 = J.It(J.Get(self, N.saplings, ref S[1480])); for (int it94 = 0; it94 < t94.n; it94++) { Val p_354 = t94.a[it94];
{ if ((near_348(J.Get(p_354, N.pos, ref S[1481]), J.Add(r_346, (Val)(1.5d))) && J.T(J.M(p_354, N.water, ref S[1482], J.Get(self, N.G, ref S[1483]))))) { _ = (hit_347 = true);
}
} } }
return (Val)(hit_347);
}
public static Val Quests_30_gust(Val self, Val pl_355, Val f_356) { { Arr t95 = J.It(J.Get(self, N.charges, ref S[1484])); for (int it95 = 0; it95 < t95.n; it95++) { Val c_357 = t95.a[it95];
{ if (J.T(J.Get(J.Get(c_357, N.group, ref S[1485]), N.done, ref S[1486]))) { continue;
}
double dx_358 = (J.Xn(J.Get(c_357, N.pos, ref S[1487]), ref S[1488]) - J.Xn(J.Get(pl_355, N.pos, ref S[1489]), ref S[1490]));
double dz_359 = (J.Zn(J.Get(c_357, N.pos, ref S[1491]), ref S[1492]) - J.Zn(J.Get(pl_355, N.pos, ref S[1493]), ref S[1494]));
double d_360 = Lib.Hypot(dx_358, dz_359);
if ((((d_360 > 12d) || (Math.Abs((J.Yn(J.Get(c_357, N.pos, ref S[1499]), ref S[1500]) - J.Yn(J.Get(pl_355, N.pos, ref S[1501]), ref S[1502]))) > 6d)) || ((d_360 > 2.5d) && ((((dx_358 * J.Xn(f_356, ref S[1505])) + (dz_359 * J.Zn(f_356, ref S[1506]))) / d_360) < 0.35d)))) { continue;
}
if (J.Eq(J.Get(c_357, N.kind, ref S[1507]), (Val)("wind"))) { _ = J.M(c_357, N.fill, ref S[1508], J.Get(self, N.G, ref S[1509]));
} else if (J.Eq(J.Get(c_357, N.kind, ref S[1510]), (Val)("fire"))) { _ = J.M(c_357, N.@out, ref S[1511], J.Get(self, N.G, ref S[1512]));
} else if ((J.Eq(J.Get(c_357, N.kind, ref S[1513]), (Val)("bowl")) && J.T(J.Get(c_357, N.lit, ref S[1514])))) { _ = J.M(self, N.fan, ref S[1515], c_357, f_356);
}


} } }
{ Arr t96 = J.It(J.Get(self, N.boulders, ref S[1516])); for (int it96 = 0; it96 < t96.n; it96++) { Val b_361 = t96.a[it96];
{ double dx_362 = (J.Xn(J.Get(b_361, N.pos, ref S[1517]), ref S[1518]) - J.Xn(J.Get(pl_355, N.pos, ref S[1519]), ref S[1520]));
double dz_363 = (J.Zn(J.Get(b_361, N.pos, ref S[1521]), ref S[1522]) - J.Zn(J.Get(pl_355, N.pos, ref S[1523]), ref S[1524]));
double d_364 = Lib.Hypot(dx_362, dz_363);
if ((((d_364 < 10d) && (Math.Abs((J.Yn(J.Get(b_361, N.pos, ref S[1529]), ref S[1530]) - J.Yn(J.Get(pl_355, N.pos, ref S[1531]), ref S[1532]))) < 4d)) && ((d_364 < 2.5d) || ((((dx_362 * J.Xn(f_356, ref S[1535])) + (dz_363 * J.Zn(f_356, ref S[1536]))) / d_364) > 0.5d)))) { _ = J.M(b_361, N.push, ref S[1537], (dx_362 / d_364), (dz_363 / d_364));
}
} } }
return default(Val);
}
public static Val Quests_30_fan(Val self, Val from_365, Val f_366) { Val q_367 = J.A(from_365);
while (J.T(J.Len(q_367))) { Val c_368 = J.M(q_367, N.shift, ref S[1538]);
{ Arr t97 = J.It(J.Get(J.Get(c_368, N.group, ref S[1539]), N.charges, ref S[1540])); for (int it97 = 0; it97 < t97.n; it97++) { Val o_369 = t97.a[it97];
{ if ((J.T(J.Get(o_369, N.lit, ref S[1541])) || !J.Eq(J.Get(o_369, N.kind, ref S[1542]), (Val)("bowl")))) { continue;
}
double dx_370 = (J.Xn(J.Get(o_369, N.pos, ref S[1543]), ref S[1544]) - J.Xn(J.Get(c_368, N.pos, ref S[1545]), ref S[1546]));
double dz_371 = (J.Zn(J.Get(o_369, N.pos, ref S[1547]), ref S[1548]) - J.Zn(J.Get(c_368, N.pos, ref S[1549]), ref S[1550]));
double d_372 = Lib.Hypot(dx_370, dz_371);
if (((d_372 < 9.5d) && ((((dx_370 * J.Xn(f_366, ref S[1553])) + (dz_371 * J.Zn(f_366, ref S[1554]))) / d_372) > 0.8d))) { _ = M_fx.burst_22(J.Get(o_369, N.top, ref S[1555]), J.O(L1, 20d, 16756816d, 5d, 0.5d, 0.4d));
_ = J.M(o_369, N.fill, ref S[1556], J.Get(self, N.G, ref S[1557]));
_ = J.M(q_367, N.push, ref S[1558], o_369);
}
} } }
}
return default(Val);
}
public static Val Quests_30_targets(Val self, Val consider_373, Val wantFire_374, Val wantWater_375) { { Arr t98 = J.It(J.Get(self, N.charges, ref S[1559])); for (int it98 = 0; it98 < t98.n; it98++) { Val c_376 = t98.a[it98];
{ if (((!J.T(J.Get(J.Get(c_376, N.group, ref S[1560]), N.done, ref S[1561])) && !J.T(J.Get(c_376, N.lit, ref S[1562]))) && ((J.T(wantFire_374) && (J.Eq(J.Get(c_376, N.kind, ref S[1563]), (Val)("fire")) || J.Eq(J.Get(c_376, N.kind, ref S[1564]), (Val)("bowl")))) || (J.T(wantWater_375) && J.Eq(J.Get(c_376, N.kind, ref S[1565]), (Val)("water")))))) { _ = J.C(consider_373, J.Get(c_376, N.top, ref S[1566]), (J.Eq(J.Get(c_376, N.kind, ref S[1567]), (Val)("water")) ? 0.35d : 0.05d));
}
} } }
if (J.T(wantFire_374)) { { Arr t99 = J.It(J.Get(self, N.kindling, ref S[1568])); for (int it99 = 0; it99 < t99.n; it99++) { Val k_377 = t99.a[it99];
{ if (!J.T(J.Get(k_377, N.lit, ref S[1569]))) { _ = J.C(consider_373, J.Get(k_377, N.top, ref S[1570]), 0.05d);
}
} } }
}
if (J.T(wantWater_375)) { { Arr t100 = J.It(J.Get(self, N.saplings, ref S[1571])); for (int it100 = 0; it100 < t100.n; it100++) { Val p_378 = t100.a[it100];
{ if (!J.T(J.Get(p_378, N.grown, ref S[1572]))) { _ = J.C(consider_373, J.Get(p_378, N.top, ref S[1573]), 0.3d);
}
} } }
}
if (J.T(wantFire_374)) { { Arr t101 = J.It(J.Get(self, N.nests, ref S[1574])); for (int it101 = 0; it101 < t101.n; it101++) { Val n_379 = t101.a[it101];
{ if (!J.T(J.Get(n_379, N.dead, ref S[1575]))) { _ = J.C(consider_373, J.Get(n_379, N.top, ref S[1576]), 0.1d);
}
} } }
}
return default(Val);
}
public static Val Quests_30_lights(Val self) { return J.M(J.M(J.Get(self, N.charges, ref S[1577]), N.filter, ref S[1578], J.F1((_83, c_380) => J.Get(c_380, N.light, ref S[1579]))), N.concat, ref S[1580], J.Get(self, N.kindling, ref S[1581]));
}
public static Val Quests_30_solidHit(Val self, Val p_381) { return (J.T(out Val t102, J.M(J.Get(self, N.kindling, ref S[1582]), N.some, ref S[1583], J.F1((_85, k_382) => (Val)((J.N(J.M(J.Get(k_382, N.top, ref S[1586]), N.distanceTo, ref S[1587], p_381)) < 1.6d))))) ? t102 : J.M(J.Get(self, N.saplings, ref S[1588]), N.some, ref S[1589], J.F1((_86, s_383) => (Val)((J.N(J.M(J.Get(s_383, N.top, ref S[1592]), N.distanceTo, ref S[1593], p_381)) < 1.5d)))));
}
public static Val Quests_30_interact(Val self, Val pl_384) { { Arr t103 = J.It(J.Get(self, N.runs, ref S[1594])); for (int it103 = 0; it103 < t103.n; it103++) { Val r_385 = t103.a[it103];
{ if ((!J.T(J.Get(r_385, N.on, ref S[1595])) && (Lib.Hypot((J.Xn(pl_384, ref S[1602]) - J.Xn(J.Get(r_385, N.start, ref S[1603]), ref S[1604])), (J.Zn(pl_384, ref S[1605]) - J.Zn(J.Get(r_385, N.start, ref S[1606]), ref S[1607]))) < 2.6d))) { Val best_386 = J.GetK(J.Get(J.Get(J.Get(self, N.G, ref S[1608]), N.state, ref S[1609]), N.runBest, ref S[1610]), J.Get(r_385, N.id, ref S[1611]));
return J.O(L19, ("<span class=\"btn x\">X</span> Start the ring run" + (J.T(best_386) ? string.Concat(" &nbsp;(best ", J.S(best_386), " s)") : "")), J.F0((_88) => J.M(r_385, N.begin, ref S[1612], J.Get(self, N.G, ref S[1613]))));
}
} } }
return Val.Null;
}
public static Val Quests_30_update(Val self, Val dt_387) { Val G_388 = J.Get(self, N.G, ref S[1614]);
{ Arr t104 = J.It(J.Get(self, N.charges, ref S[1615])); for (int it104 = 0; it104 < t104.n; it104++) { Val c_389 = t104.a[it104];
{ _ = J.M(c_389, N.update, ref S[1616], dt_387, G_388);
} } }
{ Arr t105 = J.It(J.Get(self, N.plates, ref S[1617])); for (int it105 = 0; it105 < t105.n; it105++) { Val p_390 = t105.a[it105];
{ _ = J.M(p_390, N.update, ref S[1618], dt_387, G_388);
} } }
{ Arr t106 = J.It(J.Get(self, N.nests, ref S[1619])); for (int it106 = 0; it106 < t106.n; it106++) { Val n_391 = t106.a[it106];
{ _ = J.M(n_391, N.update, ref S[1620], dt_387, G_388);
} } }
{ Arr t107 = J.It(J.Get(self, N.runs, ref S[1621])); for (int it107 = 0; it107 < t107.n; it107++) { Val r_392 = t107.a[it107];
{ _ = J.M(r_392, N.update, ref S[1622], dt_387, G_388);
} } }
{ Arr t108 = J.It(J.Get(self, N.all, ref S[1623])); for (int it108 = 0; it108 < t108.n; it108++) { Val b_393 = t108.a[it108];
{ _ = J.M(b_393, N.update, ref S[1624], dt_387, G_388);
} } }
{ Arr t109 = J.It(J.Get(self, N.summits, ref S[1625])); for (int it109 = 0; it109 < t109.n; it109++) { Val m_394 = t109.a[it109];
{ _ = J.M(m_394, N.update, ref S[1626], dt_387, G_388);
} } }
{ Arr t110 = J.It(J.Get(self, N.kindling, ref S[1627])); for (int it110 = 0; it110 < t110.n; it110++) { Val k_395 = t110.a[it110];
{ _ = J.M(k_395, N.update, ref S[1628], dt_387, G_388);
} } }
{ Arr t111 = J.It(J.Get(self, N.saplings, ref S[1629])); for (int it111 = 0; it111 < t111.n; it111++) { Val p_396 = t111.a[it111];
{ _ = J.M(p_396, N.update, ref S[1630], dt_387);
} } }
{ Arr t112 = J.It(J.Get(self, N.boulders, ref S[1631])); for (int it112 = 0; it112 < t112.n; it112++) { Val b_397 = t112.a[it112];
{ _ = J.M(b_397, N.update, ref S[1632], dt_387, G_388);
} } }
return default(Val);
}
public static Val stoneMat_15() => M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L8, 9209748d, true)));
}
}
