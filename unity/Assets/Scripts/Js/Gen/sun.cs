// Written by unity/tools/translate from src/sun.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_sun {
static readonly Site[] S = new Site[1214];
static readonly Lit L0 = new Lit(N.src, N.lamp, N.mirrors);
static readonly Lit L1 = new Lit(N.at, N.s);
static readonly Lit L2 = new Lit(N.color, N.transparent, N.opacity, N.blending, N.depthWrite);
static readonly Lit L3 = new Lit(N.color);
static readonly Lit L4 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite);
static readonly Lit L5 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L6 = new Lit(N.color, N.flatShading);
static readonly Lit L7 = new Lit(N.color, N.metalness, N.roughness, N.emissive);
static readonly Lit L8 = new Lit(N.k, N.u, N.v, N.W, N.def, N.beams);
static readonly Lit L9 = new Lit(N.length);
static readonly Lit L10 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L11 = new Lit(N.p, N.g, N.piv, N.i, N.ang);
static readonly Lit L12 = new Lit(N.p, N.gem, N.glow, N.top);
static readonly Lit L13 = new Lit(N.color, N.transparent, N.opacity, N.depthWrite, N.side);
static readonly Lit L14 = new Lit(N.color, N.transparent, N.opacity, N.roughness, N.emissive);
static readonly Lit L15 = new Lit(N.p, N.piv, N.top, N.aim, N.inBeam, N.outBeam);
static readonly Lit L16 = new Lit(N.color, N.emissive, N.roughness, N.transparent, N.opacity, N.flatShading);
static readonly Lit L17 = new Lit(N.pos, N.radius, N.lit);
static readonly Lit L18 = new Lit(N.at, N.kind, N.i);
static readonly Lit L19 = new Lit(N.pts, N.lit);
static readonly Lit L20 = new Lit(N.html, N.act);
static readonly Lit L21 = new Lit(N.x, N.y, N.z);
static readonly Lit L22 = new Lit(N.color, N.life, N.size);
static readonly Lit L23 = new Lit(N.pos, N.at);
static readonly Lit L24 = new Lit(N.n, N.color, N.speed, N.life, N.size, N.up);
public static Val v3_20;
public static double CELL_21;
public static double BEAM_Y_22;
public static double SCALE_W_23;
public static Val COURTS_25;
public static Val beamMat_26;
public static Val beamGeo_27;
public static readonly Cls Gloam_30 = new Cls("Gloam");
public static readonly Cls Sun_32 = new Cls("Sun");
public static Val KEEPER_AFTER_33;
static Arr kept266;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v3_20 = default(Val); CELL_21 = default(double); BEAM_Y_22 = default(double); SCALE_W_23 = default(double); COURTS_25 = default(Val); beamMat_26 = default(Val); beamGeo_27 = default(Val); KEEPER_AFTER_33 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_story.Init();
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_entities.Init();
M_guardians.Init();
Main();
}
static Val Main() { Val self = default(Val);
v3_20 = (Val)new Three.Vector3();
CELL_21 = 4.4d;
BEAM_Y_22 = 1.5d;
SCALE_W_23 = 11.5d;
COURTS_25 = J.A(J.O(L0, J.A(0d, 0d), J.A(6d, 2d), J.A(J.O(L1, J.A(3d, 0d), 0d), J.O(L1, J.A(3d, 2d), 2d))), J.O(L0, J.A(0d, 0d), J.A(8d, (-3d)), J.A(J.O(L1, J.A(2d, 0d), 1d), J.O(L1, J.A(2d, (-3d)), 0d), J.O(L1, J.A(5d, (-3d)), 1d), J.O(L1, J.A(5d, 0d), 3d))), J.O(L0, J.A(0d, 0d), J.A(4d, 5d), J.A(J.O(L1, J.A(3d, 0d), 1d), J.O(L1, J.A(3d, 3d), 1d), J.O(L1, J.A(0d, 3d), 0d), J.O(L1, J.A(0d, 5d), 2d), J.O(L1, J.A(6d, 3d), 3d))));
beamMat_26 = (Val)new Three.MeshBasicMaterial(J.O(L2, 16765024d, true, 0.85d, Three.AdditiveBlending, false));
beamGeo_27 = (Val)new Three.CylinderGeometry(0.16d, 0.16d, 1d, 6d, 1d, true);
_ = J.M(beamGeo_27, N.rotateX, ref S[0], (Math.PI / 2d));
_ = J.M(beamGeo_27, N.translate, ref S[1], 0d, 0d, 0.5d);
Gloam_30.Setup((Val)M_guardians.Guardian_35);
Gloam_30.ctor = (Fn)J.F2(Gloam_30_ctor).o;
Gloam_30.Getter(N.dead, J.F0(Gloam_30_get_dead));
Gloam_30.Method(N.shouldWake, J.F0(Gloam_30_shouldWake));
Gloam_30.Method(N.wake, J.F0(Gloam_30_wake));
Gloam_30.Method(N.sleepPose, J.F0(Gloam_30_sleepPose));
Gloam_30.Method(N.close, J.F0(Gloam_30_close));
Gloam_30.Method(N.hitSphere, J.F0(Gloam_30_hitSphere));
Gloam_30.Method(N.expose, J.F0(Gloam_30_expose));
Gloam_30.Method(N.update, J.F1(Gloam_30_update));
Gloam_30.Method(N.shut, J.F0(Gloam_30_shut));
Gloam_30.Method(N.hitBy, J.F2(Gloam_30_hitBy));
Gloam_30.Method(N.defeat, J.F0(Gloam_30_defeat));
Sun_32.Setup(default(Val));
Sun_32.ctor = (Fn)J.F1(Sun_32_ctor).o;
Sun_32.Method(N.scenery, J.F3(Sun_32_scenery));
Sun_32.Method(N.mirrorYaw, J.F2(Sun_32_mirrorYaw));
Sun_32.Method(N.lights, J.F0(Sun_32_lights));
Sun_32.Method(N.lit, J.F0(Sun_32_lit));
Sun_32.Method(N.lampLook, J.F1(Sun_32_lampLook));
Sun_32.Method(N.restore, J.F0(Sun_32_restore));
Sun_32.Method(N.trace, J.F1(Sun_32_trace));
Sun_32.Method(N.gust, J.F2(Sun_32_gust));
Sun_32.Method(N.fireAt, J.F2(Sun_32_fireAt));
Sun_32.Method(N.waterAt, J.F2(Sun_32_waterAt));
Sun_32.Method(N.solidHit, J.F1(Sun_32_solidHit));
Sun_32.Method(N.targets, J.F2(Sun_32_targets));
Sun_32.Method(N.pound, J.F2(Sun_32_pound));
Sun_32.Method(N.interact, J.F1(Sun_32_interact));
Sun_32.Getter(N.active, J.F0(Sun_32_get_active));
Sun_32.Method(N.update, J.F1(Sun_32_update));
Sun_32.Method(N.rekindle, J.F0(Sun_32_rekindle));
Sun_32.Method(N.give, J.F0(Sun_32_give));
Sun_32.Method(N.given, J.F0(Sun_32_given));
Sun_32.Method(N.freed, J.F1(Sun_32_freed));
KEEPER_AFTER_33 = J.A(J.A("I've cleaned the lamps twice today. I might do them again. I've missed this."), J.A("I sent the whole morning out today, every last bit of it. Then I sat down, and I realized I wasn't scared.", "And the light came back again the next day. It always did. I'd just forgotten."), J.A("I still can't remember my own name. Orrin's been helping me try out new ones. I quite like Ansel."));
return default(Val);
}
public static Val Gloam_30_ctor(Val self, Val G_42, Val sun_43) { _ = M_guardians.Guardian_35_ctor(self, G_42, "gloam", "the Gloam", "sun", 12d, 4d);
_ = J.Set(self, N.sun, ref S[2], sun_43);
_ = J.Set(self, N.heartKey, ref S[3], "sunGate");
_ = J.Set(self, N.home, ref S[4], M_world.P_147((Val)("sun"), 0d, 0d, 0d));
_ = J.Set(self, N.pos, ref S[7], J.M(J.Get(self, N.home, ref S[5]), N.clone, ref S[6]));
_ = J.Set(self, N.intro, ref S[8], "\"You've brought it all back to me! Quick, give it here, before it goes out!\"");
_ = J.Set(self, N.hint, ref S[9], "Nothing can get through its shroud. Try pointing the sunlight at it with the mirrors.");
Val body_44 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(2.2d, 20d, 14d), (Val)new Three.MeshBasicMaterial(J.O(L3, 1313820d)));
_ = J.M(J.Get(self, N.obj, ref S[10]), N.add, ref S[11], body_44);
Val eye_45 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.55d, 12d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L3, 16774368d)));
_ = J.Set(J.Get(eye_45, N.position, ref S[13]), N.z, ref S[14], 2d);
_ = J.M(J.Get(self, N.obj, ref S[15]), N.add, ref S[16], eye_45);
_ = J.Set(self, N.eye, ref S[17], eye_45);
Val pupil_46 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.26d, 10d, 6d), (Val)new Three.MeshBasicMaterial(J.O(L3, 2755088d)));
_ = J.Set(J.Get(pupil_46, N.position, ref S[19]), N.z, ref S[20], 2.42d);
_ = J.M(J.Get(self, N.obj, ref S[21]), N.add, ref S[22], pupil_46);
_ = J.Set(self, N.shroud, ref S[23], (Val)new Three.Mesh((Val)new Three.SphereGeometry(3.3d, 20d, 14d), (Val)new Three.MeshBasicMaterial(J.O(L4, 2364980d, true, 0.55d, false))));
_ = J.M(J.Get(self, N.obj, ref S[24]), N.add, ref S[25], J.Get(self, N.shroud, ref S[26]));
_ = J.Set(self, N.bits, ref S[27], J.A());
{ double k_47 = 0d;
for (; (k_47 < 7d); k_47++) { { Val b_48 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.5d), (Val)new Three.MeshBasicMaterial(J.O(L3, 2759226d)));
_ = J.M(J.Get(self, N.obj, ref S[28]), N.add, ref S[29], b_48);
_ = J.M(J.Get(self, N.bits, ref S[30]), N.push, ref S[31], b_48);
} } }
_ = J.Set(J.Get(self, N.obj, ref S[33]), N.visible, ref S[34], false);
_ = J.Set(self, N.open, ref S[35], 0d);
_ = J.Set(self, N.orbT, ref S[36], 3d);
_ = J.Set(self, N.ringT, ref S[37], 6d);
_ = J.Set(self, N.ang, ref S[38], 0d);
return default(Val);
}
public static Val Gloam_30_get_dead(Val self) { return (Val)(!!J.T((J.NN(out Val t4, J.Get(J.Get(J.Get(self, N.G, ref S[39]), N.state, ref S[40]), N.sun, ref S[41])) ? J.Get(t4, N.done, ref S[42]) : default(Val))));
}
public static Val Gloam_30_shouldWake(Val self) { Val G_49 = J.Get(self, N.G, ref S[43]);
Val p_50 = J.Get(J.Get(G_49, N.player, ref S[44]), N.pos, ref S[45]);
return (Val)((((((!J.T(J.Get(self, N.dead, ref S[46])) && !J.T(J.Get(G_49, N.cut, ref S[47]))) && !J.T(J.Get(G_49, N.peace, ref S[48]))) && J.Eq(J.Get(G_49, N.level, ref S[49]), (Val)("sun"))) && J.Eq(J.M(J.Get(self, N.sun, ref S[50]), N.lit, ref S[51]), (Val)(3d))) && (Lib.Hypot((J.Xn(p_50, ref S[58]) - J.Xn(J.Get(self, N.home, ref S[59]), ref S[60])), (J.Zn(p_50, ref S[61]) - J.Zn(J.Get(self, N.home, ref S[62]), ref S[63]))) < 15d)));
}
public static Val Gloam_30_wake(Val self) { _ = M_guardians.Guardian_35_wake(self);
_ = J.Set(J.Get(self, N.obj, ref S[65]), N.visible, ref S[66], true);
_ = G_music_31(J.Get(self, N.G, ref S[67]));
return default(Val);
}
public static Val Gloam_30_sleepPose(Val self) { _ = J.Set(self, N.open, ref S[68], 0d);
_ = J.Set(J.Get(self, N.obj, ref S[73]), N.visible, ref S[74], (!J.T(J.Get(self, N.dead, ref S[70])) && J.Eq((J.NN(out Val t9, J.Get(self, N.sun, ref S[71])) ? J.M(t9, N.lit, ref S[72]) : default(Val)), (Val)(3d))));
_ = J.M(J.M(J.Get(self, N.pos, ref S[75]), N.copy, ref S[76], J.Get(self, N.home, ref S[77])), N.setY, ref S[78], (J.Yn(J.Get(self, N.home, ref S[79]), ref S[80]) + 9d));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[81]), N.position, ref S[82]), N.copy, ref S[83], J.Get(self, N.pos, ref S[84]));
if (J.T(J.Get(self, N.shroud, ref S[85]))) { _ = J.Set(J.Get(self, N.shroud, ref S[87]), N.visible, ref S[88], true);
}
return default(Val);
}
public static Val Gloam_30_close(Val self) { _ = J.Set(self, N.open, ref S[90], Lib.Min(J.N(J.Get(self, N.open, ref S[89])), 0.3d));
return default(Val);
}
public static Val Gloam_30_hitSphere(Val self) { return J.Get(self, N.pos, ref S[91]);
}
public static Val Gloam_30_expose(Val self) { if (((J.N(J.Get(self, N.open, ref S[93])) > 0d) || !J.T(J.Get(self, N.awake, ref S[94])))) { return default(Val);
}
_ = J.Set(self, N.open, ref S[95], 7d);
_ = J.Set(self, N.took, ref S[96], 0d);
_ = J.Set(J.Get(self, N.shroud, ref S[98]), N.visible, ref S[99], false);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(J.Get(self, N.G, ref S[100]), N.shake, ref S[101], 0.4d);
_ = M_fx.burst_22(J.Get(self, N.pos, ref S[102]), J.O(L5, 60d, 16765024d, 9d, 0.9d, 0.6d));
_ = J.M(J.Get(self, N.G, ref S[103]), N.hintOnce, ref S[104], "gloam-open", "The shroud's gone! Hit it with anything!", 5d);
return default(Val);
}
public static Val Gloam_30_update(Val self, Val dt_51) { if (!J.T(J.M(self, N.tick, ref S[105], dt_51))) { return default(Val);
}
Val G_52 = J.Get(self, N.G, ref S[106]);
Val pl_53 = J.Get(G_52, N.player, ref S[107]);
double hpK_54 = (J.Gn(self, N.hp, ref S[108]) / J.Gn(self, N.maxHp, ref S[109]));
_ = J.Set(self, N.ang, ref S[113], (J.Gn(self, N.ang, ref S[110]) + (J.N(dt_51) * ((J.N(J.Get(self, N.open, ref S[112])) > 0d) ? 0.2d : 0.5d))));
double R_55 = 6d;
double y_56 = ((J.Yn(J.Get(self, N.home, ref S[114]), ref S[115]) + ((J.N(J.Get(self, N.open, ref S[117])) > 0d) ? 4.2d : 7.5d)) + (Lib.Sin((J.N(J.Get(self, N.t, ref S[118])) * 1.3d)) * 0.6d));
_ = J.M(v3_20, N.set, ref S[119], (J.Xn(J.Get(self, N.home, ref S[120]), ref S[121]) + (Lib.Cos(J.Gn(self, N.ang, ref S[122])) * R_55)), y_56, (J.Zn(J.Get(self, N.home, ref S[123]), ref S[124]) + (Lib.Sin(J.Gn(self, N.ang, ref S[125])) * R_55)));
_ = J.M(J.Get(self, N.pos, ref S[126]), N.lerp, ref S[127], v3_20, Lib.Min(1d, (J.N(dt_51) * 2d)));
_ = J.M(J.Get(J.Get(self, N.obj, ref S[128]), N.position, ref S[129]), N.copy, ref S[130], J.Get(self, N.pos, ref S[131]));
_ = J.M(J.Get(self, N.obj, ref S[132]), N.lookAt, ref S[133], J.X(J.Get(pl_53, N.pos, ref S[134]), ref S[135]), (J.Yn(J.Get(pl_53, N.pos, ref S[136]), ref S[137]) + 1d), J.Z(J.Get(pl_53, N.pos, ref S[138]), ref S[139]));
_ = J.M(J.Get(self, N.bits, ref S[140]), N.forEach, ref S[141], J.F2((_10, b_57, k_58) => { double a_59 = ((J.N(J.Get(self, N.t, ref S[142])) * 1.6d) + (J.N(k_58) * 0.9d));
_ = J.M(J.Get(b_57, N.position, ref S[143]), N.set, ref S[144], (Lib.Cos(a_59) * 3.6d), (Lib.Sin((a_59 * 1.3d)) * 1.2d), (Lib.Sin(a_59) * 3.6d));
_ = J.Set(J.Tmp(out Val t12, J.Get(b_57, N.rotation, ref S[145])), N.x, ref S[147], (J.Xn(t12, ref S[146]) + (J.N(dt_51) * 3d)));
return default(Val);
}));
_ = J.M(J.Get(J.Get(J.Get(self, N.eye, ref S[148]), N.material, ref S[149]), N.color, ref S[150]), N.setHex, ref S[151], ((J.Gn(self, N.hitT, ref S[153]) > 0d) ? 16736320d : ((J.N(J.Get(self, N.open, ref S[155])) > 0d) ? 16765024d : 16774368d)));
if ((J.N(J.Get(self, N.open, ref S[157])) > 0d)) { _ = J.Set(self, N.open, ref S[159], (J.N(J.Get(self, N.open, ref S[158])) - J.N(dt_51)));
if ((J.N(J.Get(self, N.open, ref S[161])) <= 0d)) { _ = J.M(self, N.shut, ref S[162]);
}
} else { if ((J.Set(self, N.orbT, ref S[166], (J.N(J.Get(self, N.orbT, ref S[165])) - J.N(dt_51))) <= 0d)) { _ = J.Set(self, N.orbT, ref S[167], (1.3d + (1.4d * hpK_54)));
_ = J.M(self, N.shoot, ref S[168], J.M(J.Get(self, N.pos, ref S[169]), N.clone, ref S[170]), J.M(v3_20, N.set, ref S[171], J.X(J.Get(pl_53, N.pos, ref S[172]), ref S[173]), (J.Yn(J.Get(pl_53, N.pos, ref S[174]), ref S[175]) + 1d), J.Z(J.Get(pl_53, N.pos, ref S[176]), ref S[177])), 12d, 9063128d);
if ((hpK_54 < 0.5d)) { _ = J.M(self, N.shoot, ref S[178], J.M(J.Get(self, N.pos, ref S[179]), N.clone, ref S[180]), J.M(v3_20, N.set, ref S[181], (J.Xn(J.Get(pl_53, N.pos, ref S[182]), ref S[183]) + 3d), (J.Yn(J.Get(pl_53, N.pos, ref S[184]), ref S[185]) + 1d), (J.Zn(J.Get(pl_53, N.pos, ref S[186]), ref S[187]) - 3d)), 10d, 9063128d);
}
}
if ((J.Set(self, N.ringT, ref S[191], (J.N(J.Get(self, N.ringT, ref S[190])) - J.N(dt_51))) <= 0d)) { _ = J.Set(self, N.ringT, ref S[192], (4d + (3d * hpK_54)));
_ = J.M(self, N.ringOut, ref S[193], J.M(v3_20, N.set, ref S[194], J.X(J.Get(self, N.home, ref S[195]), ref S[196]), M_world.groundAt_144(J.Xn(J.Get(self, N.home, ref S[197]), ref S[198]), J.Zn(J.Get(self, N.home, ref S[199]), ref S[200]), (J.Yn(J.Get(self, N.home, ref S[201]), ref S[202]) + 5d)), J.Z(J.Get(self, N.home, ref S[203]), ref S[204])), 6961832d, 7d);
}
}
_ = J.M(self, N.touch, ref S[205], 3d, 3d);
return default(Val);
}
public static Val Gloam_30_shut(Val self) { _ = J.Set(self, N.open, ref S[206], 0d);
_ = J.Set(J.Get(self, N.shroud, ref S[208]), N.visible, ref S[209], true);
_ = J.Set(self, N.took, ref S[210], 0d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
Val G_60 = J.Get(self, N.G, ref S[211]);
if ((J.Gn(self, N.hp, ref S[213]) <= 8d)) { double k_61 = J.N(J.M(J.Get(J.Get(self, N.sun, ref S[214]), N.lamps, ref S[215]), N.findIndex, ref S[216], J.F2((_12, l_62, i_63) => (Val)(!J.T(J.GetK(J.Get(J.Get(self, N.sun, ref S[217]), N.dark, ref S[218]), i_63))))));
if ((k_61 >= 0d)) { _ = J.SetK(J.Get(J.Get(self, N.sun, ref S[221]), N.dark, ref S[222]), k_61, true);
_ = J.M(J.Get(self, N.sun, ref S[223]), N.lampLook, ref S[224], k_61);
_ = J.M(J.Get(G_60, N.ui, ref S[225]), N.hint, ref S[226], "The Gloam has drained one of the lamps. Light it again with some fire.", 5d);
}
}
if ((J.Gn(self, N.hp, ref S[228]) <= 4d)) { { double k_64 = 0d;
for (; (k_64 < 2d); k_64++) { { double a_65 = (Lib.Random() * 6.28d);
Val g_66 = J.New((Val)M_entities.Gloomling_69, M_world.P_147((Val)("sun"), (Lib.Cos(a_65) * 10d), (Lib.Sin(a_65) * 10d), 0d), J.Get(G_60, N.scene, ref S[229]), "sun");
_ = J.Set(J.Get(J.Get(g_66, N.obj, ref S[232]), N.userData, ref S[233]), N.level, ref S[234], "sun");
_ = J.M(J.Get(G_60, N.gloomlings, ref S[235]), N.push, ref S[236], g_66);
} } }
}
return default(Val);
}
public static Val Gloam_30_hitBy(Val self, Val pos_67, Val p13_1) { Val r_68 = J.Def(p13_1) ? p13_1 : (Val)(0d);
if (!J.T(J.Get(self, N.awake, ref S[237]))) { return (Val)(false);
}
if ((J.N(J.M(pos_67, N.distanceTo, ref S[240], J.Get(self, N.pos, ref S[241]))) > J.N(J.Add((Val)(3.4d), r_68)))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.open, ref S[243])) > 0d)) { _ = J.M(self, N.hurt, ref S[244], 1d, pos_67);
} else { _ = J.M(self, N.clang, ref S[245], pos_67);
}
return (Val)(true);
}
public static Val Gloam_30_defeat(Val self) { Val G_69 = J.Get(self, N.G, ref S[246]);
_ = J.Set(self, N.state, ref S[247], "sleep");
_ = J.M(self, N.clear, ref S[248]);
_ = J.Set(J.Get(self, N.obj, ref S[250]), N.visible, ref S[251], false);
_ = J.Set(J.Get(J.Get(G_69, N.state, ref S[254]), N.sun, ref S[255]), N.done, ref S[256], 1d);
{ Arr t18 = J.It(J.Get(G_69, N.gloomlings, ref S[257])); for (int it18 = 0; it18 < t18.n; it18++) { Val g_70 = t18.a[it18];
{ if ((J.Eq(J.Get(g_70, N.isle, ref S[258]), (Val)("sun")) && !J.T(J.Get(g_70, N.dead, ref S[259])))) { if (J.NN(out Val t19, J.Get(g_70, N.die, ref S[260]))) { _ = J.CS(t19, g_70, G_69); }
}
} } }
_ = J.M(J.Get(self, N.sun, ref S[261]), N.rekindle, ref S[262]);
return default(Val);
}
public static Val Sun_32_ctor(Val self, Val G_72) { Val s_73 = default(Val);
Val S0_75 = default(Val);
Val lv_77 = default(Val);
Val gold_78 = default(Val);
Val stone_79 = default(Val);
Val silver_80 = default(Val);
Val back_81 = default(Val);
_ = J.Set(self, N.G, ref S[263], G_72);
s_73 = J.Get(G_72, N.scene, ref S[264]);
Val st_74 = J.Get(G_72, N.state, ref S[265]);
_ = J.Set(st_74, N.sun, ref S[267], (J.T(out Val t20, J.Get(st_74, N.sun, ref S[266])) ? t20 : (Val)J.O0()));
S0_75 = J.Get(st_74, N.sun, ref S[268]);
_ = J.Set(S0_75, N.lamps, ref S[270], (J.T(out Val t21, J.Get(S0_75, N.lamps, ref S[269])) ? t21 : J.A(0d, 0d, 0d)));
if (!J.T(J.Get(S0_75, N.mirrors, ref S[271]))) { _ = J.Set(S0_75, N.mirrors, ref S[276], J.M(COURTS_25, N.map, ref S[272], J.F1((_16, c_82) => J.M(J.Get(c_82, N.mirrors, ref S[273]), N.map, ref S[274], J.F1((_17, m_83) => J.Get(m_83, N.s, ref S[275]))))));
}
Val I_76 = J.Set(self, N.isl, ref S[279], J.M(M_world.ISLANDS_128, N.find, ref S[277], J.F1((_18, i_84) => (Val)(J.Eq(J.Get(i_84, N.id, ref S[278]), (Val)("sun"))))));
_ = J.Set(self, N.cy, ref S[281], J.Get(I_76, N.cy, ref S[280]));
lv_77 = J.F1((_19, o_85) => { _ = J.Set(J.Get(o_85, N.userData, ref S[283]), N.level, ref S[284], "sun");
_ = J.M(s_73, N.add, ref S[285], o_85);
return o_85;
});
gold_78 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L6, 14198864d, true)));
stone_79 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L6, 13481098d, true)));
silver_80 = M_shaders.shiny_9(J.O(L7, 15265524d, 0.9d, 0.12d, 3158058d));
back_81 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 6965802d)));
_ = J.Set(self, N.dark, ref S[286], J.A(false, false, false));
_ = J.Set(self, N.courts, ref S[397], J.M(COURTS_25, N.map, ref S[287], J.F2((_20, c_86, k_87) => { Val C_89 = default(Val);
Val u_91 = default(Val);
Val v_92 = default(Val);
double ci_94 = default(double);
double cj_95 = default(double);
Val W_96 = default(Val);
Val court_97 = default(Val);
Val sc_88 = J.GetK(M_world.SCOURTS_67, k_87);
C_89 = M_world.P_147((Val)("sun"), J.Xn(sc_88, ref S[288]), J.Zn(sc_88, ref S[289]), 0d);
Val a_90 = J.Get(sc_88, N.a, ref S[290]);
u_91 = (Val)new Three.Vector3(Lib.Cos(J.N(a_90)), 0d, Lib.Sin(J.N(a_90)));
v_92 = (Val)new Three.Vector3((-Lib.Sin(J.N(a_90))), 0d, Lib.Cos(J.N(a_90)));
Val pts_93 = (Val)J.A0().Add(J.Get(c_86, N.src, ref S[291])).Add(J.Get(c_86, N.lamp, ref S[292])).AddAll(J.M(J.Get(c_86, N.mirrors, ref S[293]), N.map, ref S[294], J.F1((_21, m_98) => J.Get(m_98, N.at, ref S[295]))));
ci_94 = (J.N(J.Add(Lib.Math_minN(J.A0().AddAll(J.M(pts_93, N.map, ref S[296], J.F1((_22, p_99) => J.At(p_99, 0d))))), Lib.Math_maxN(J.A0().AddAll(J.M(pts_93, N.map, ref S[297], J.F1((_23, p_100) => J.At(p_100, 0d))))))) / 2d);
cj_95 = (J.N(J.Add(Lib.Math_minN(J.A0().AddAll(J.M(pts_93, N.map, ref S[298], J.F1((_24, p_101) => J.At(p_101, 1d))))), Lib.Math_maxN(J.A0().AddAll(J.M(pts_93, N.map, ref S[299], J.F1((_25, p_102) => J.At(p_102, 1d))))))) / 2d);
W_96 = J.F2((_26, i_103, j_104) => { Val p_105 = J.M(J.M(J.M(C_89, N.clone, ref S[300]), N.addScaledVector, ref S[301], u_91, ((J.N(i_103) - ci_94) * CELL_21)), N.addScaledVector, ref S[302], v_92, ((J.N(j_104) - cj_95) * CELL_21));
_ = J.Set(p_105, N.y, ref S[306], M_world.groundAt_144(J.Xn(p_105, ref S[303]), J.Zn(p_105, ref S[304]), (J.Gn(self, N.cy, ref S[305]) + 20d)));
return p_105;
});
court_97 = J.O(L8, k_87, u_91, v_92, W_96, c_86, Lib.Array_from(J.O(L9, 8d), J.F0((_27) => beamMesh_28(s_73))));
{ Val p_106 = J.CSN(W_96, default(Val), J.A0().AddAll(J.Get(c_86, N.src, ref S[307])));
Val g_107 = J.C(lv_77, (Val)new Three.Group());
_ = J.M(J.Get(g_107, N.position, ref S[308]), N.copy, ref S[309], p_106);
Val cone_108 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.6d, 1.1d, 1.2d, 8d), gold_78);
_ = J.Set(J.Get(cone_108, N.position, ref S[311]), N.y, ref S[312], 0.6d);
_ = J.M(g_107, N.add, ref S[313], cone_108);
Val ball_109 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.45d, 12d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L3, 16773296d)));
_ = J.Set(J.Get(ball_109, N.position, ref S[315]), N.y, ref S[316], BEAM_Y_22);
_ = J.M(g_107, N.add, ref S[317], ball_109);
{ Val gs_110 = M_fx.glowSprite_24((Val)(16760896d), 3d, 0.8d);
_ = J.Set(J.Get(gs_110, N.position, ref S[319]), N.y, ref S[320], BEAM_Y_22);
_ = J.M(g_107, N.add, ref S[321], gs_110);
}
_ = J.M(M_world.colliders_154, N.push, ref S[322], J.O(L10, J.X(p_106, ref S[323]), J.Z(p_106, ref S[324]), 1d, (J.Yn(p_106, ref S[325]) + 1.2d)));
_ = J.Set(court_97, N.src, ref S[326], p_106);
}
_ = J.Set(court_97, N.mirrors, ref S[366], J.M(J.Get(c_86, N.mirrors, ref S[327]), N.map, ref S[328], J.F2((_28, m_111, i_112) => { Val p_113 = J.CSN(W_96, default(Val), J.A0().AddAll(J.Get(m_111, N.at, ref S[329])));
Val g_114 = J.C(lv_77, (Val)new Three.Group());
_ = J.M(J.Get(g_114, N.position, ref S[330]), N.copy, ref S[331], p_113);
Val post_115 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.4d, 1.4d, 7d), stone_79);
_ = J.Set(J.Get(post_115, N.position, ref S[333]), N.y, ref S[334], 0.7d);
_ = J.M(g_114, N.add, ref S[335], post_115);
Val piv_116 = (Val)new Three.Group();
_ = J.Set(J.Get(piv_116, N.position, ref S[337]), N.y, ref S[338], BEAM_Y_22);
_ = J.M(g_114, N.add, ref S[339], piv_116);
Val face_117 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.05d, 1.05d, 0.12d, 20d), silver_80);
_ = J.Set(J.Get(face_117, N.rotation, ref S[341]), N.z, ref S[342], (Math.PI / 2d));
_ = J.M(piv_116, N.add, ref S[343], face_117);
Val rim_118 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.08d, 0.1d, 5d, 20d), gold_78);
_ = J.Set(J.Get(rim_118, N.rotation, ref S[345]), N.y, ref S[346], (Math.PI / 2d));
_ = J.M(piv_116, N.add, ref S[347], rim_118);
Val bk_119 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 1d, 0.05d, 16d), back_81);
_ = J.Set(J.Get(bk_119, N.rotation, ref S[349]), N.z, ref S[350], (Math.PI / 2d));
_ = J.Set(J.Get(bk_119, N.position, ref S[352]), N.x, ref S[353], (-0.09d));
_ = J.M(piv_116, N.add, ref S[354], bk_119);
_ = J.M(M_world.colliders_154, N.push, ref S[355], J.O(L10, J.X(p_113, ref S[356]), J.Z(p_113, ref S[357]), 0.6d, (J.Yn(p_113, ref S[358]) + 1.4d)));
Val mm_120 = J.O(L11, p_113, g_114, piv_116, i_112, 0d);
_ = J.Set(mm_120, N.ang, ref S[361], J.M(self, N.mirrorYaw, ref S[359], court_97, J.GetK(J.GetK(J.Get(S0_75, N.mirrors, ref S[360]), k_87), i_112)));
_ = J.Set(J.Get(piv_116, N.rotation, ref S[364]), N.y, ref S[365], J.Get(mm_120, N.ang, ref S[363]));
return mm_120;
})));
{ Val p_121 = J.CSN(W_96, default(Val), J.A0().AddAll(J.Get(c_86, N.lamp, ref S[367])));
Val g_122 = J.C(lv_77, (Val)new Three.Group());
_ = J.M(J.Get(g_122, N.position, ref S[368]), N.copy, ref S[369], p_121);
Val col_123 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.5d, 0.7d, 2.2d, 8d), stone_79);
_ = J.Set(J.Get(col_123, N.position, ref S[371]), N.y, ref S[372], 1.1d);
_ = J.M(g_122, N.add, ref S[373], col_123);
Val bowl_124 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 0.55d, 0.6d, 10d), gold_78);
_ = J.Set(J.Get(bowl_124, N.position, ref S[375]), N.y, ref S[376], 2.4d);
_ = J.M(g_122, N.add, ref S[377], bowl_124);
Val gem_125 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.6d), (Val)new Three.MeshBasicMaterial(J.O(L3, 5917242d)));
_ = J.Set(J.Get(gem_125, N.position, ref S[379]), N.y, ref S[380], 3.3d);
_ = J.Set(J.Get(gem_125, N.scale, ref S[382]), N.y, ref S[383], 1.5d);
_ = J.M(g_122, N.add, ref S[384], gem_125);
Val glow_126 = M_fx.glowSprite_24((Val)(16760896d), 0.01d, 0.9d);
_ = J.Set(J.Get(glow_126, N.position, ref S[386]), N.y, ref S[387], 3.3d);
_ = J.M(g_122, N.add, ref S[388], glow_126);
_ = J.M(M_world.colliders_154, N.push, ref S[389], J.O(L10, J.X(p_121, ref S[390]), J.Z(p_121, ref S[391]), 0.9d, (J.Yn(p_121, ref S[392]) + 2.7d)));
_ = J.Set(court_97, N.lamp, ref S[396], J.O(L12, p_121, gem_125, glow_126, J.M(J.M(p_121, N.clone, ref S[393]), N.setY, ref S[394], (J.Yn(p_121, ref S[395]) + 3.3d))));
}
return court_97;
})));
_ = J.Set(self, N.lamps, ref S[401], J.M(J.Get(self, N.courts, ref S[398]), N.map, ref S[399], J.F1((_29, c_127) => J.Get(c_127, N.lamp, ref S[400]))));
_ = J.Set(self, N.core, ref S[402], M_world.P_147((Val)("sun"), 0d, 0d, 0d));
_ = J.Set(self, N.dome, ref S[403], J.C(lv_77, (Val)new Three.Mesh((Val)new Three.SphereGeometry(16d, 28d, 14d, 0d, 6.283d, 0d, 1.5708d), (Val)new Three.MeshBasicMaterial(J.O(L13, 3809360d, true, 0.5d, false, Three.DoubleSide)))));
_ = J.M(J.M(J.Get(J.Get(self, N.dome, ref S[404]), N.position, ref S[405]), N.copy, ref S[406], J.Get(self, N.core, ref S[407])), N.setY, ref S[408], (J.Yn(J.Get(self, N.core, ref S[409]), ref S[410]) - 0.5d));
_ = J.Set(self, N.amber, ref S[411], J.C(lv_77, (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(1.6d), M_shaders.shiny_9(J.O(L14, 16756800d, true, 0.45d, 0.1d, 6961664d)))));
_ = J.M(J.Get(J.Get(self, N.amber, ref S[412]), N.scale, ref S[413]), N.set, ref S[414], 1d, 1.7d, 1d);
_ = J.M(J.M(J.Get(J.Get(self, N.amber, ref S[415]), N.position, ref S[416]), N.copy, ref S[417], J.Get(self, N.core, ref S[418])), N.setY, ref S[419], (J.Yn(J.Get(self, N.core, ref S[420]), ref S[421]) + 1.5d));
_ = J.Set(self, N.orrin, ref S[423], J.New((Val)M_entities.Keeper_89, "orrin", J.Get(self, N.core, ref S[422]), s_73));
_ = J.Set(J.Get(J.Get(J.Get(self, N.orrin, ref S[427]), N.model, ref S[428]), N.userData, ref S[429]), N.level, ref S[430], "sun");
_ = J.Set(J.Get(J.Get(J.Get(self, N.orrin, ref S[434]), N.model, ref S[435]), N.rotation, ref S[436]), N.y, ref S[437], Math.PI);
_ = J.Set(self, N.keeper, ref S[438], J.New((Val)M_entities.Keeper_89, "keeper", M_world.P_147((Val)("sun"), (-3.6d), (-4.2d), 0d), s_73));
_ = J.Set(J.Get(J.Get(J.Get(self, N.keeper, ref S[442]), N.model, ref S[443]), N.userData, ref S[444]), N.level, ref S[445], "sun");
_ = J.Set(J.Get(J.Get(self, N.keeper, ref S[448]), N.model, ref S[449]), N.visible, ref S[450], false);
_ = J.Set(self, N.heart, ref S[451], J.New((Val)M_entities.Heart_88, M_world.P_147((Val)("sun"), 0d, (-7.5d), 0d), s_73, 0.8d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[452]), N.mat, ref S[453]), N.color, ref S[454]), N.setHex, ref S[455], 16760896d);
_ = J.Set(J.Get(J.Get(J.Get(self, N.heart, ref S[459]), N.obj, ref S[460]), N.userData, ref S[461]), N.level, ref S[462], "sun");
_ = J.Set(self, N.crown, ref S[497], J.M(J.Get(self, N.courts, ref S[463]), N.map, ref S[464], J.F2((_30, c_128, k_129) => { Val a_130 = J.GetK(M_world.SCOURTS_67, k_129);
Val d_131 = J.M((Val)new Three.Vector3(J.X(a_130, ref S[465]), 0d, J.Z(a_130, ref S[466])), N.normalize, ref S[467]);
Val p_132 = J.M(J.M(J.Get(self, N.core, ref S[468]), N.clone, ref S[469]), N.addScaledVector, ref S[470], d_131, 9.5d);
_ = J.Set(p_132, N.y, ref S[474], M_world.groundAt_144(J.Xn(p_132, ref S[471]), J.Zn(p_132, ref S[472]), (J.Gn(self, N.cy, ref S[473]) + 20d)));
Val g_133 = J.C(lv_77, (Val)new Three.Group());
_ = J.M(J.Get(g_133, N.position, ref S[475]), N.copy, ref S[476], p_132);
Val post_134 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.25d, 0.45d, 2d, 7d), stone_79);
_ = J.Set(J.Get(post_134, N.position, ref S[478]), N.y, ref S[479], 1d);
_ = J.M(g_133, N.add, ref S[480], post_134);
Val piv_135 = (Val)new Three.Group();
_ = J.Set(J.Get(piv_135, N.position, ref S[482]), N.y, ref S[483], 2.4d);
_ = J.M(g_133, N.add, ref S[484], piv_135);
Val face_136 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.2d, 1.2d, 0.14d, 20d), silver_80);
_ = J.Set(J.Get(face_136, N.rotation, ref S[486]), N.x, ref S[487], (Math.PI / 2d));
_ = J.M(piv_135, N.add, ref S[488], face_136);
Val rim_137 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.24d, 0.12d, 5d, 20d), gold_78);
_ = J.M(piv_135, N.add, ref S[489], rim_137);
_ = J.M(M_world.colliders_154, N.push, ref S[490], J.O(L10, J.X(p_132, ref S[491]), J.Z(p_132, ref S[492]), 0.6d, (J.Yn(p_132, ref S[493]) + 2d)));
return J.O(L15, p_132, piv_135, J.M(J.M(p_132, N.clone, ref S[494]), N.setY, ref S[495], (J.Yn(p_132, ref S[496]) + 2.4d)), 0d, beamMesh_28(s_73), beamMesh_28(s_73));
})));
_ = J.Set(self, N.gloam, ref S[498], J.New((Val)Gloam_30, G_72, self));
_ = J.M(self, N.scenery, ref S[499], lv_77, gold_78, stone_79);
_ = J.Set(self, N.t, ref S[500], 0d);
_ = J.Set(self, N.burnT, ref S[501], 0d);
return default(Val);
}
public static Val Sun_32_scenery(Val self, Val lv_138, Val gold_139, Val stone_140) { Val R_141 = J.Get(J.Get(self, N.isl, ref S[502]), N.R, ref S[503]);
Val rnd_142 = mulberry_24(77d);
Val amber_143 = M_shaders.shiny_9(J.O(L16, 16752688d, 8010240d, 0.2d, true, 0.85d, true));
Val ob_144 = (Val)new Three.CylinderGeometry(0.5d, 0.9d, 7d, 4d);
Val tip_145 = (Val)new Three.OctahedronGeometry(0.7d);
Val cr_146 = (Val)new Three.OctahedronGeometry(0.8d, 0d);
{ double k_147 = 0d;
for (; (k_147 < 18d); k_147++) { { double a_148 = (((k_147 / 18d) * 6.283d) + 0.17d);
if ((Math.Abs(Lib.Atan2(Lib.Sin((a_148 - 1.5708d)), Lib.Cos((a_148 - 1.5708d)))) < 0.25d)) { continue;
}
Val p_149 = M_world.P_147((Val)("sun"), (Lib.Cos(a_148) * (J.N(R_141) - 4d)), (Lib.Sin(a_148) * (J.N(R_141) - 4d)), 0d);
Val g_150 = J.C(lv_138, (Val)new Three.Group());
_ = J.M(J.Get(g_150, N.position, ref S[504]), N.copy, ref S[505], p_149);
Val m_151 = (Val)new Three.Mesh(ob_144, stone_140);
_ = J.Set(J.Get(m_151, N.position, ref S[507]), N.y, ref S[508], 3.5d);
_ = J.Set(J.Get(m_151, N.rotation, ref S[510]), N.y, ref S[511], 0.785d);
_ = J.M(g_150, N.add, ref S[512], m_151);
Val t_152 = (Val)new Three.Mesh(tip_145, (Val)new Three.MeshBasicMaterial(J.O(L3, 16769168d)));
_ = J.Set(J.Get(t_152, N.position, ref S[514]), N.y, ref S[515], 7.6d);
_ = J.M(g_150, N.add, ref S[516], t_152);
_ = J.M(M_world.colliders_154, N.push, ref S[517], J.O(L10, J.X(p_149, ref S[518]), J.Z(p_149, ref S[519]), 0.9d, (J.Yn(p_149, ref S[520]) + 7d)));
} } }
_ = J.M(M_world.SCOURTS_67, N.forEach, ref S[521], J.F1((_32, c_153) => { double d_154 = Lib.Hypot(J.Xn(c_153, ref S[522]), J.Zn(c_153, ref S[523]));
double ux_155 = (J.Xn(c_153, ref S[524]) / d_154);
double uz_156 = (J.Zn(c_153, ref S[525]) / d_154);
double ex_157 = (J.Xn(c_153, ref S[526]) - (ux_155 * 11d));
double ez_158 = (J.Zn(c_153, ref S[527]) - (uz_156 * 11d));
double sx_159 = ((-uz_156) * 3.2d);
double sz_160 = (ux_155 * 3.2d);
Val g_161 = J.C(lv_138, (Val)new Three.Group());
{ Arr t49 = (kept266 ??= J.It(J.A((-1d), 1d))); for (int it49 = 0; it49 < t49.n; it49++) { Val s_164 = t49.a[it49];
{ Val p_165 = M_world.P_147((Val)("sun"), (ex_157 + (sx_159 * J.N(s_164))), (ez_158 + (sz_160 * J.N(s_164))), 0d);
Val m_166 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.1d, 5d, 1.1d), stone_140);
_ = J.M(J.Get(m_166, N.position, ref S[528]), N.set, ref S[529], J.X(p_165, ref S[530]), (J.Yn(p_165, ref S[531]) + 2.5d), J.Z(p_165, ref S[532]));
_ = J.M(g_161, N.add, ref S[533], m_166);
_ = J.M(M_world.colliders_154, N.push, ref S[534], J.O(L10, J.X(p_165, ref S[535]), J.Z(p_165, ref S[536]), 0.8d, (J.Yn(p_165, ref S[537]) + 5d)));
} } }
Val mid_162 = M_world.P_147((Val)("sun"), ex_157, ez_158, 0d);
Val top_163 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(SCALE_W_23, 0.9d, 1.4d), gold_139);
_ = J.M(J.Get(top_163, N.position, ref S[538]), N.set, ref S[539], J.X(mid_162, ref S[540]), (J.Yn(mid_162, ref S[541]) + 5.2d), J.Z(mid_162, ref S[542]));
_ = J.Set(J.Get(top_163, N.rotation, ref S[544]), N.y, ref S[545], Lib.Atan2((-sz_160), sx_159));
_ = J.M(g_161, N.add, ref S[546], top_163);
return default(Val);
}));
{ double k_167 = 0d;
for (; (k_167 < 40d); k_167++) { { double lx_170 = default(double);
double lz_171 = default(double);
double a_168 = (J.N(J.C(rnd_142)) * 6.283d);
double r_169 = (14d + (J.N(J.C(rnd_142)) * (J.N(R_141) - 20d)));
lx_170 = (Lib.Cos(a_168) * r_169);
lz_171 = (Lib.Sin(a_168) * r_169);
if ((J.T(J.M(M_world.SCOURTS_67, N.some, ref S[547], J.F1((_33, c_175) => (Val)((Lib.Hypot((lx_170 - J.Xn(c_175, ref S[550])), (lz_171 - J.Zn(c_175, ref S[551]))) < 13d))))) || ((Math.Abs(lx_170) < 4d) && (lz_171 > 0d)))) { continue;
}
Val p_172 = M_world.P_147((Val)("sun"), lx_170, lz_171, 0d);
Val g_173 = J.C(lv_138, (Val)new Three.Group());
_ = J.M(J.Get(g_173, N.position, ref S[552]), N.copy, ref S[553], p_172);
double n_174 = (2d + Math.Floor((J.N(J.C(rnd_142)) * 3d)));
{ double j_176 = 0d;
for (; (j_176 < n_174); j_176++) { { Val m_177 = (Val)new Three.Mesh(cr_146, amber_143);
double h_178 = (0.8d + (J.N(J.C(rnd_142)) * 1.6d));
_ = J.M(J.Get(m_177, N.scale, ref S[554]), N.set, ref S[555], 0.5d, h_178, 0.5d);
_ = J.M(J.Get(m_177, N.position, ref S[556]), N.set, ref S[557], ((J.N(J.C(rnd_142)) - 0.5d) * 1.2d), (h_178 * 0.6d), ((J.N(J.C(rnd_142)) - 0.5d) * 1.2d));
_ = J.M(J.Get(m_177, N.rotation, ref S[558]), N.set, ref S[559], ((J.N(J.C(rnd_142)) - 0.5d) * 0.6d), (J.N(J.C(rnd_142)) * 3d), ((J.N(J.C(rnd_142)) - 0.5d) * 0.6d));
_ = J.M(g_173, N.add, ref S[560], m_177);
} } }
_ = J.M(M_world.colliders_154, N.push, ref S[561], J.O(L10, J.X(p_172, ref S[562]), J.Z(p_172, ref S[563]), 0.9d, (J.Yn(p_172, ref S[564]) + 1.5d)));
} } }
return default(Val);
}
public static Val Sun_32_mirrorYaw(Val self, Val court_179, Val st_180) { double th_181 = ((J.N(st_180) * Math.PI) / 4d);
double lx_182 = Lib.Cos(th_181);
double lz_183 = Lib.Sin(th_181);
double wx_184 = ((J.Xn(J.Get(court_179, N.u, ref S[565]), ref S[566]) * lx_182) + (J.Xn(J.Get(court_179, N.v, ref S[567]), ref S[568]) * lz_183));
double wz_185 = ((J.Zn(J.Get(court_179, N.u, ref S[569]), ref S[570]) * lx_182) + (J.Zn(J.Get(court_179, N.v, ref S[571]), ref S[572]) * lz_183));
return (Val)((Lib.Atan2(wx_184, wz_185) + (Math.PI / 2d)));
}
public static Val Sun_32_lights(Val self) { Val st_186() => J.Get(J.Get(J.Get(self, N.G, ref S[573]), N.state, ref S[574]), N.sun, ref S[575]);
return J.M(J.Get(self, N.courts, ref S[576]), N.flatMap, ref S[577], J.F1((_37, c_187) => J.A(J.O(L17, J.Get(c_187, N.src, ref S[578]), 8d, true), (Val)J.O0().Put(N.pos, J.Get(J.Get(c_187, N.lamp, ref S[579]), N.p, ref S[580])).Put(N.radius, 20d).Getter(N.lit, J.F0((self38) => { return (Val)(!!J.T(J.GetK(J.Get(st_186(), N.lamps, ref S[581]), J.Get(c_187, N.k, ref S[582]))));
})))));
}
public static Val Sun_32_lit(Val self) { return J.M(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[583]), N.state, ref S[584]), N.sun, ref S[585]), N.lamps, ref S[586]), N.reduce, ref S[587], J.F2((_40, a_188, c_189) => J.Add(a_188, c_189)), 0d);
}
public static Val Sun_32_lampLook(Val self, Val k_190) { Val l_191 = J.GetK(J.Get(self, N.lamps, ref S[588]), k_190);
Val on_192 = (J.T(out Val t51, J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[589]), N.state, ref S[590]), N.sun, ref S[591]), N.lamps, ref S[592]), k_190)) ? (Val)(!J.T(J.GetK(J.Get(self, N.dark, ref S[593]), k_190))) : t51);
_ = J.M(J.Get(J.Get(J.Get(l_191, N.gem, ref S[594]), N.material, ref S[595]), N.color, ref S[596]), N.setHex, ref S[597], (J.T(on_192) ? 16769136d : 5917242d));
_ = J.M(J.Get(J.Get(l_191, N.glow, ref S[598]), N.scale, ref S[599]), N.setScalar, ref S[600], (J.T(on_192) ? 5d : 0.01d));
return default(Val);
}
public static Val Sun_32_restore(Val self) { { double k_194 = 0d;
for (; (k_194 < 3d); k_194++) { { _ = J.M(self, N.lampLook, ref S[601], k_194);
} } }
Val done_193 = J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[602]), N.state, ref S[603]), N.sun, ref S[604]), N.done, ref S[605]);
_ = J.Set(J.Get(self, N.dome, ref S[609]), N.visible, ref S[610], (J.N(J.M(self, N.lit, ref S[608])) < 3d));
if (J.T(done_193)) { _ = J.M(self, N.freed, ref S[611], true);
}
_ = J.M(J.Get(self, N.gloam, ref S[612]), N.sleepPose, ref S[613]);
return default(Val);
}
public static Val Sun_32_trace(Val self, Val court_195) { Val p_198 = default(Val);
Val dir_199 = default(Val);
Val skip_200 = default(Val);
Val st_196 = J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[614]), N.state, ref S[615]), N.sun, ref S[616]), N.mirrors, ref S[617]), J.Get(court_195, N.k, ref S[618]));
Val d_197 = J.Get(court_195, N.def, ref S[619]);
p_198 = J.M(J.Get(d_197, N.src, ref S[620]), N.slice, ref S[621]);
dir_199 = J.A(1d, 0d);
skip_200 = (Val)((-1d));
Val pts_201 = J.A(J.MN(court_195, N.W, ref S[622], J.A0().AddAll(p_198)));
{ double n_202 = 0d;
for (; (n_202 < 9d); n_202++) { { Val best_203 = default(Val);
double ba_204 = default(double);
best_203 = Val.Null;
ba_204 = 1000000000d;
Val test_205(Val at_210, string kind_211, Val i_212) { Val w_213 = J.A((J.N(J.At(at_210, 0d)) - J.N(J.At(p_198, 0d))), (J.N(J.At(at_210, 1d)) - J.N(J.At(p_198, 1d))));
double along_214 = ((J.N(J.At(w_213, 0d)) * J.N(J.At(dir_199, 0d))) + (J.N(J.At(w_213, 1d)) * J.N(J.At(dir_199, 1d))));
double perp_215 = Math.Abs(((J.N(J.At(w_213, 0d)) * J.N(J.At(dir_199, 1d))) - (J.N(J.At(w_213, 1d)) * J.N(J.At(dir_199, 0d)))));
if ((((along_214 > 0.1d) && (perp_215 < 0.3d)) && (along_214 < ba_204))) { _ = (ba_204 = along_214);
_ = (best_203 = J.O(L18, at_210, kind_211, i_212));
}
return default(Val);
}
_ = J.M(J.Get(d_197, N.mirrors, ref S[623]), N.forEach, ref S[624], J.F2((_45, m_216, i_217) => { if (!J.Eq(i_217, skip_200)) { _ = test_205(J.Get(m_216, N.at, ref S[625]), "m", i_217);
}
return default(Val);
}));
_ = test_205(J.Get(d_197, N.lamp, ref S[626]), "lamp", (Val)((-1d)));
if (!J.T(best_203)) { _ = J.M(pts_201, N.push, ref S[627], J.M(court_195, N.W, ref S[628], J.Add(J.At(p_198, 0d), (Val)((J.N(J.At(dir_199, 0d)) * 7d))), J.Add(J.At(p_198, 1d), (Val)((J.N(J.At(dir_199, 1d)) * 7d)))));
return J.O(L19, pts_201, false);
}
_ = J.M(pts_201, N.push, ref S[629], J.MN(court_195, N.W, ref S[631], J.A0().AddAll(J.Get(best_203, N.at, ref S[630]))));
if (J.Eq(J.Get(best_203, N.kind, ref S[632]), (Val)("lamp"))) { return J.O(L19, pts_201, true);
}
double th_206 = ((J.N(J.GetK(st_196, J.Get(best_203, N.i, ref S[633]))) * Math.PI) / 4d);
Val l_207 = J.A(Lib.Cos(th_206), Lib.Sin(th_206));
double dl_208 = ((J.N(J.At(dir_199, 0d)) * J.N(J.At(l_207, 0d))) + (J.N(J.At(dir_199, 1d)) * J.N(J.At(l_207, 1d))));
Val r_209 = J.A(Lib.Round((((2d * dl_208) * J.N(J.At(l_207, 0d))) - J.N(J.At(dir_199, 0d)))), Lib.Round((((2d * dl_208) * J.N(J.At(l_207, 1d))) - J.N(J.At(dir_199, 1d)))));
if ((J.Eq(J.At(r_209, 0d), (Val)((-J.N(J.At(dir_199, 0d))))) && J.Eq(J.At(r_209, 1d), (Val)((-J.N(J.At(dir_199, 1d))))))) { return J.O(L19, pts_201, false);
}
_ = (dir_199 = r_209);
_ = (p_198 = J.Get(best_203, N.at, ref S[634]));
_ = (skip_200 = J.Get(best_203, N.i, ref S[635]));
} } }
return J.O(L19, pts_201, false);
}
public static Val Sun_32_gust(Val self, Val pl_218, Val f_219) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[636]), N.level, ref S[637]), (Val)("sun"))) { return default(Val);
}
Val best_220 = Val.Null;
double bd_221 = 0.45d;
{ Arr t53 = J.It(J.Get(self, N.courts, ref S[638])); for (int it53 = 0; it53 < t53.n; it53++) { Val c_222 = t53.a[it53];
{ { Arr t54 = J.It(J.Get(c_222, N.mirrors, ref S[639])); for (int it54 = 0; it54 < t54.n; it54++) { Val m_223 = t54.a[it54];
{ double dx_224 = (J.Xn(J.Get(m_223, N.p, ref S[640]), ref S[641]) - J.Xn(J.Get(pl_218, N.pos, ref S[642]), ref S[643]));
double dz_225 = (J.Zn(J.Get(m_223, N.p, ref S[644]), ref S[645]) - J.Zn(J.Get(pl_218, N.pos, ref S[646]), ref S[647]));
double d_226 = Lib.Hypot(dx_224, dz_225);
if (((d_226 > 8d) || (d_226 < 0.3d))) { continue;
}
double dot_227 = ((((dx_224 * J.Xn(f_219, ref S[648])) + (dz_225 * J.Zn(f_219, ref S[649]))) / d_226) - (d_226 * 0.01d));
if ((dot_227 > bd_221)) { _ = (bd_221 = dot_227);
_ = (best_220 = J.A(c_222, m_223));
}
} } }
} } }
if (J.T(best_220)) { Val t55 = best_220;
Val c_228 = J.At(t55, 0d);
Val m_229 = J.At(t55, 1d);
Val st_230 = J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[650]), N.state, ref S[651]), N.sun, ref S[652]), N.mirrors, ref S[653]), J.Get(c_228, N.k, ref S[654]));
_ = J.SetK(st_230, J.Get(m_229, N.i, ref S[655]), (J.N(J.Add(J.GetK(st_230, J.Get(m_229, N.i, ref S[656])), (Val)(1d))) % 4d));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(m_229, N.p, ref S[657]), N.clone, ref S[658]), N.setY, ref S[659], (J.Yn(J.Get(m_229, N.p, ref S[660]), ref S[661]) + BEAM_Y_22)), J.O(L5, 10d, 16773312d, 4d, 0.4d, 0.3d));
_ = J.M(J.Get(self, N.G, ref S[662]), N.save, ref S[663]);
}
{ Arr t56 = J.It(J.Get(self, N.crown, ref S[664])); for (int it56 = 0; it56 < t56.n; it56++) { Val c_231 = t56.a[it56];
{ double dx_232 = (J.Xn(J.Get(c_231, N.p, ref S[665]), ref S[666]) - J.Xn(J.Get(pl_218, N.pos, ref S[667]), ref S[668]));
double dz_233 = (J.Zn(J.Get(c_231, N.p, ref S[669]), ref S[670]) - J.Zn(J.Get(pl_218, N.pos, ref S[671]), ref S[672]));
double d_234 = Lib.Hypot(dx_232, dz_233);
if ((((d_234 < 10d) && (d_234 > 0.3d)) && ((((dx_232 * J.Xn(f_219, ref S[675])) + (dz_233 * J.Zn(f_219, ref S[676]))) / d_234) > 0.4d))) { _ = J.Set(c_231, N.aim, ref S[677], 4d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
}
} } }
return default(Val);
}
public static Val Sun_32_fireAt(Val self, Val pos_235, Val r_236) { bool hit_237 = default(bool);
hit_237 = false;
_ = J.M(J.Get(self, N.lamps, ref S[678]), N.forEach, ref S[679], J.F2((_48, l_238, k_239) => { if ((J.T(J.GetK(J.Get(self, N.dark, ref S[680]), k_239)) && (J.N(J.M(J.Get(l_238, N.top, ref S[683]), N.distanceTo, ref S[684], pos_235)) < J.N(J.Add(r_236, (Val)(1.6d)))))) { _ = J.SetK(J.Get(self, N.dark, ref S[686]), k_239, false);
_ = J.M(self, N.lampLook, ref S[687], k_239);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = (hit_237 = true);
}
return default(Val);
}));
if (J.T(J.M(J.Get(self, N.gloam, ref S[688]), N.hitBy, ref S[689], pos_235, (J.N(r_236) * 0.3d)))) { _ = (hit_237 = true);
}
return (Val)(hit_237);
}
public static Val Sun_32_waterAt(Val self, Val pos_240, Val r_241) { return J.M(J.Get(self, N.gloam, ref S[690]), N.hitBy, ref S[691], pos_240, (J.N(r_241) * 0.3d));
}
public static Val Sun_32_solidHit(Val self, Val pos_242) { return (J.T(out Val t58, J.Get(J.Get(self, N.gloam, ref S[692]), N.awake, ref S[693])) ? (Val)((J.N(J.M(pos_242, N.distanceTo, ref S[697], J.Get(J.Get(self, N.gloam, ref S[698]), N.pos, ref S[699]))) < 3.4d)) : t58);
}
public static Val Sun_32_targets(Val self, Val consider_243, Val wantFire_244) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[700]), N.level, ref S[701]), (Val)("sun"))) { return default(Val);
}
if ((J.T(J.Get(J.Get(self, N.gloam, ref S[702]), N.awake, ref S[703])) && (J.N(J.Get(J.Get(self, N.gloam, ref S[706]), N.open, ref S[707])) > 0d))) { _ = J.C(consider_243, J.M(J.Get(J.Get(self, N.gloam, ref S[708]), N.pos, ref S[709]), N.clone, ref S[710]), 0.6d);
}
if (J.T(wantFire_244)) { _ = J.M(J.Get(self, N.lamps, ref S[711]), N.forEach, ref S[712], J.F2((_52, l_245, k_246) => { if (J.T(J.GetK(J.Get(self, N.dark, ref S[713]), k_246))) { _ = J.C(consider_243, J.Get(l_245, N.top, ref S[714]), 0.2d);
}
return default(Val);
}));
}
return default(Val);
}
public static Val Sun_32_pound(Val self, Val p_247, Val r_248) { if ((((J.T(J.Get(J.Get(self, N.gloam, ref S[715]), N.awake, ref S[716])) && (J.N(J.Get(J.Get(self, N.gloam, ref S[719]), N.open, ref S[720])) > 0d)) && (J.N(J.M(p_247, N.distanceTo, ref S[730], J.M(v3_20, N.set, ref S[731], J.X(J.Get(J.Get(self, N.gloam, ref S[732]), N.pos, ref S[733]), ref S[734]), J.Y(p_247, ref S[735]), J.Z(J.Get(J.Get(self, N.gloam, ref S[736]), N.pos, ref S[737]), ref S[738])))) < J.N(J.Add(r_248, (Val)(2d))))) && ((J.Yn(J.Get(J.Get(self, N.gloam, ref S[743]), N.pos, ref S[744]), ref S[745]) - J.Yn(p_247, ref S[746])) < 6d))) { _ = J.M(J.Get(self, N.gloam, ref S[747]), N.hurt, ref S[748], 2d, J.Get(J.Get(self, N.gloam, ref S[749]), N.pos, ref S[750]));
}
return default(Val);
}
public static Val Sun_32_interact(Val self, Val pl_249) { Val G_250 = default(Val);
Val st_251 = default(Val);
string X_252 = default(string);
G_250 = J.Get(self, N.G, ref S[751]);
if (!J.Eq(J.Get(G_250, N.level, ref S[752]), (Val)("sun"))) { return Val.Null;
}
st_251 = J.Get(J.Get(G_250, N.state, ref S[753]), N.sun, ref S[754]);
X_252 = "<span class=\"btn x\">X</span> ";
Val say_253(string t_254, Val act_255) => J.O(L20, (X_252 + t_254), act_255);
if ((J.Gn(self, N.giveT, ref S[756]) > 0d)) { return Val.Null;
}
if (((J.T(J.Get(st_251, N.done, ref S[757])) && !J.T(J.Get(st_251, N.given, ref S[758]))) && (J.N(J.M(J.Get(J.Get(self, N.heart, ref S[762]), N.pos, ref S[763]), N.distanceTo, ref S[764], pl_249)) < 5d))) { return say_253("Give the sun its light", J.F0((_56) => J.M(self, N.give, ref S[765])));
}
if (((J.T(J.Get(st_251, N.done, ref S[766])) && !J.T(J.Get(J.Get(G_250, N.state, ref S[767]), N.sunEnd, ref S[768]))) && (J.N(J.M(J.Get(J.Get(self, N.orrin, ref S[772]), N.pos, ref S[773]), N.distanceTo, ref S[774], pl_249)) < 3d))) { return say_253("Talk to Orrin", J.F0((_57) => J.M(J.Get(G_250, N.ui, ref S[775]), N.say, ref S[776], "Orrin, the wayfarer", (J.T(J.Get(st_251, N.given, ref S[777])) ? J.A("Whenever you're ready.") : J.A("The sun can't light itself. It's been held too tightly for too long, so it needs somebody to start it off.", "The heart's just over there. Take as long as you need. I would.")))));
}
if ((J.T(J.Get(st_251, N.done, ref S[778])) && (J.N(J.M(J.Get(J.Get(self, N.keeper, ref S[782]), N.pos, ref S[783]), N.distanceTo, ref S[784], pl_249)) < 3d))) { return say_253((J.T(J.Get(st_251, N.given, ref S[785])) ? "Talk to the lamp-trimmer" : "Talk to the keeper"), J.F0((_58) => J.M(J.Get(G_250, N.ui, ref S[786]), N.say, ref S[787], "The keeper of the sun", (J.T(J.Get(st_251, N.given, ref S[788])) ? J.At(KEEPER_AFTER_33, J.Set(self, N.kSaid, ref S[790], (((J.NN(out Val t59, J.Get(self, N.kSaid, ref S[789])) ? J.N(t59) : (-1d)) + 1d) % J.Len(KEEPER_AFTER_33)))) : J.A("You've got so much light in you. You could keep it safe. You could be really careful with it.", "I was so careful, and look what I did.")))));
}
if ((((!J.T(J.Get(st_251, N.done, ref S[791])) && J.Eq(J.M(self, N.lit, ref S[792]), (Val)(3d))) && !J.T(J.Get(J.Get(self, N.gloam, ref S[793]), N.awake, ref S[794]))) && (J.N(J.M(J.Get(J.Get(self, N.amber, ref S[798]), N.position, ref S[799]), N.distanceTo, ref S[800], pl_249)) < 4d))) { return say_253("Touch the amber", J.F0((_59) => J.M(J.Get(G_250, N.ui, ref S[801]), N.hint, ref S[802], "Orrin is asleep inside. Something above the core is watching you.", 5d)));
}
return Val.Null;
}
public static Val Sun_32_get_active(Val self) { return (J.T(J.Get(J.Get(self, N.gloam, ref S[803]), N.awake, ref S[804])) ? J.Get(self, N.gloam, ref S[805]) : Val.Null);
}
public static Val Sun_32_update(Val self, Val dt_256) { Val G_257 = default(Val);
Val st_258 = default(Val);
G_257 = J.Get(self, N.G, ref S[806]);
_ = J.Set(self, N.t, ref S[808], J.Add(J.Get(self, N.t, ref S[807]), dt_256));
if (!J.Eq(J.Get(G_257, N.level, ref S[809]), (Val)("sun"))) { { Arr t60 = J.It(J.Get(self, N.courts, ref S[810])); for (int it60 = 0; it60 < t60.n; it60++) { Val c_260 = t60.a[it60];
{ _ = J.M(J.Get(c_260, N.beams, ref S[811]), N.forEach, ref S[812], J.F1((_62, b_261) => J.Set(b_261, N.visible, ref S[813], false)));
} } }
return default(Val);
}
st_258 = J.Get(J.Get(G_257, N.state, ref S[814]), N.sun, ref S[815]);
if (J.Is1(out Val t61, J.Get(self, N.orrin, ref S[816])) && J.NN(out Val t62, J.Get(t61, N.update, ref S[817]))) { _ = J.CS(t62, t61, dt_256, G_257); }
{ Arr t63 = J.It(J.Get(self, N.courts, ref S[818])); for (int it63 = 0; it63 < t63.n; it63++) { Val c_262 = t63.a[it63];
{ Val tr_263 = default(Val);
_ = J.M(J.Get(c_262, N.mirrors, ref S[819]), N.forEach, ref S[820], J.F1((_63, m_264) => { double want_265 = J.N(J.M(self, N.mirrorYaw, ref S[821], c_262, J.GetK(J.GetK(J.Get(st_258, N.mirrors, ref S[822]), J.Get(c_262, N.k, ref S[823])), J.Get(m_264, N.i, ref S[824]))));
double d_266 = (want_265 - J.Gn(m_264, N.ang, ref S[825]));
_ = (d_266 = Lib.Atan2(Lib.Sin(d_266), Lib.Cos(d_266)));
_ = J.Set(m_264, N.ang, ref S[827], (J.Gn(m_264, N.ang, ref S[826]) + (d_266 * Lib.Min(1d, (J.N(dt_256) * 8d)))));
_ = J.Set(J.Get(J.Get(m_264, N.piv, ref S[831]), N.rotation, ref S[832]), N.y, ref S[833], J.Get(m_264, N.ang, ref S[830]));
return default(Val);
}));
tr_263 = J.M(self, N.trace, ref S[834], c_262);
_ = J.M(J.Get(c_262, N.beams, ref S[835]), N.forEach, ref S[836], J.F2((_64, b_267, i_268) => { if ((J.N(i_268) < (J.Len(J.Get(tr_263, N.pts, ref S[838])) - 1d))) { _ = setBeam_29(b_267, J.M(J.M(v3_20, N.copy, ref S[839], J.GetK(J.Get(tr_263, N.pts, ref S[840]), i_268)), N.setY, ref S[841], (J.Yn(J.GetK(J.Get(tr_263, N.pts, ref S[842]), i_268), ref S[843]) + BEAM_Y_22)), J.M(J.M(J.GetK(J.Get(tr_263, N.pts, ref S[844]), J.Add(i_268, (Val)(1d))), N.clone, ref S[845]), N.setY, ref S[846], (J.Yn(J.GetK(J.Get(tr_263, N.pts, ref S[847]), J.Add(i_268, (Val)(1d))), ref S[848]) + BEAM_Y_22)));
} else { _ = J.Set(b_267, N.visible, ref S[849], false);
}
return default(Val);
}));
if ((J.T(J.Get(tr_263, N.lit, ref S[850])) && !J.T(J.GetK(J.Get(st_258, N.lamps, ref S[851]), J.Get(c_262, N.k, ref S[852]))))) { _ = J.SetK(J.Get(st_258, N.lamps, ref S[855]), J.Get(c_262, N.k, ref S[854]), 1d);
_ = J.M(self, N.lampLook, ref S[856], J.Get(c_262, N.k, ref S[857]));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(0.7d, 0.6d, 400d);
_ = M_fx.burst_22(J.Get(J.Get(c_262, N.lamp, ref S[858]), N.top, ref S[859]), J.O(L5, 80d, 16765024d, 8d, 1.2d, 0.6d));
Val n_269 = J.M(self, N.lit, ref S[860]);
_ = J.M(J.Get(G_257, N.ui, ref S[861]), N.banner, ref S[862], "a sun lamp burns", string.Concat(J.S(n_269), " of 3"), (J.Eq(n_269, (Val)(3d)) ? "The shroud over the core is falling" : "The core is still dark"));
_ = J.M(J.Get(G_257, N.ui, ref S[863]), N.objective, ref S[864], (J.Eq(n_269, (Val)(3d)) ? "Climb to the core and free Orrin" : string.Concat("Light the three sun lamps &nbsp; ", J.S(n_269), " / 3")), 12d);
if (J.Eq(n_269, (Val)(3d))) { _ = J.Set(J.Get(self, N.dome, ref S[866]), N.visible, ref S[867], false);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_257, N.shake, ref S[868], 0.5d);
}
_ = J.M(G_257, N.save, ref S[869]);
}
if ((Lib.Random() < (J.N(dt_256) * 4d))) { { Arr t67 = J.It(J.Get(G_257, N.gloomlings, ref S[870])); for (int it67 = 0; it67 < t67.n; it67++) { Val g_270 = t67.a[it67];
{ if ((J.T(J.Get(g_270, N.dead, ref S[871])) || !J.Eq(J.Get(g_270, N.isle, ref S[872]), (Val)("sun")))) { continue;
}
{ double i_271 = 0d;
for (; (i_271 < (J.Len(J.Get(tr_263, N.pts, ref S[874])) - 1d)); i_271++) { { Val a_272 = J.At(J.Get(tr_263, N.pts, ref S[875]), i_271);
Val b_273 = J.At(J.Get(tr_263, N.pts, ref S[876]), (i_271 + 1d));
double dx_274 = (J.Xn(b_273, ref S[877]) - J.Xn(a_272, ref S[878]));
double dz_275 = (J.Zn(b_273, ref S[879]) - J.Zn(a_272, ref S[880]));
double L_276 = (J.T(out double t68, ((dx_274 * dx_274) + (dz_275 * dz_275))) ? t68 : 1d);
double t_277 = Lib.Max(0d, Lib.Min(1d, ((((J.Xn(J.Get(g_270, N.pos, ref S[881]), ref S[882]) - J.Xn(a_272, ref S[883])) * dx_274) + ((J.Zn(J.Get(g_270, N.pos, ref S[884]), ref S[885]) - J.Zn(a_272, ref S[886])) * dz_275)) / L_276)));
if ((Lib.Hypot(((J.Xn(J.Get(g_270, N.pos, ref S[893]), ref S[894]) - J.Xn(a_272, ref S[895])) - (dx_274 * t_277)), ((J.Zn(J.Get(g_270, N.pos, ref S[896]), ref S[897]) - J.Zn(a_272, ref S[898])) - (dz_275 * t_277))) < 1.1d)) { _ = J.M(g_270, N.damage, ref S[899], 1d, J.M(J.M(J.Get(g_270, N.pos, ref S[900]), N.clone, ref S[901]), N.sub, ref S[902], J.M(v3_20, N.set, ref S[903], dx_274, 0d, dz_275)), G_257, 4d, true);
break;
}
} } }
} } }
}
} } }
_ = J.M(J.Get(self, N.crown, ref S[904]), N.forEach, ref S[905], J.F2((_65, c_278, k_279) => { Val on_280 = (J.T(out Val t69, (J.T(out Val t70, J.GetK(J.Get(st_258, N.lamps, ref S[906]), k_279)) ? (Val)(!J.T(J.GetK(J.Get(self, N.dark, ref S[907]), k_279))) : t70)) ? (Val)(!J.T(J.Get(st_258, N.done, ref S[908]))) : t69);
_ = J.Set(c_278, N.aim, ref S[910], Lib.Max(0d, (J.N(J.Get(c_278, N.aim, ref S[909])) - J.N(dt_256))));
if (J.T(on_280)) { _ = setBeam_29(J.Get(c_278, N.inBeam, ref S[911]), J.Get(J.GetK(J.Get(self, N.lamps, ref S[912]), k_279), N.top, ref S[913]), J.Get(c_278, N.top, ref S[914]));
} else { _ = J.Set(J.Get(c_278, N.inBeam, ref S[916]), N.visible, ref S[917], false);
}
Val gl_281 = J.Get(self, N.gloam, ref S[918]);
Val tgt_282 = ((J.T(J.Get(gl_281, N.awake, ref S[919])) && (J.N(J.Get(c_278, N.aim, ref S[921])) > 0d)) ? J.Get(gl_281, N.pos, ref S[922]) : J.M(v3_20, N.set, ref S[923], ((J.Xn(J.Get(self, N.core, ref S[924]), ref S[925]) * 2d) - J.Xn(J.Get(J.GetK(J.Get(self, N.lamps, ref S[926]), k_279), N.top, ref S[927]), ref S[928])), (J.Yn(J.Get(c_278, N.top, ref S[929]), ref S[930]) + 1d), ((J.Zn(J.Get(self, N.core, ref S[931]), ref S[932]) * 2d) - J.Zn(J.Get(J.GetK(J.Get(self, N.lamps, ref S[933]), k_279), N.top, ref S[934]), ref S[935]))));
_ = J.M(J.Get(c_278, N.piv, ref S[936]), N.lookAt, ref S[937], tgt_282);
if (((J.T(on_280) && (J.N(J.Get(c_278, N.aim, ref S[939])) > 0d)) && J.T(J.Get(gl_281, N.awake, ref S[940])))) { _ = setBeam_29(J.Get(c_278, N.outBeam, ref S[941]), J.Get(c_278, N.top, ref S[942]), J.Get(gl_281, N.pos, ref S[943]));
if (((J.N(J.Get(gl_281, N.open, ref S[945])) <= 0d) && J.T(J.Get(J.Get(gl_281, N.shroud, ref S[946]), N.visible, ref S[947])))) { _ = J.M(gl_281, N.expose, ref S[948]);
}
} else { _ = J.Set(J.Get(c_278, N.outBeam, ref S[950]), N.visible, ref S[951], false);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.gloam, ref S[952]), N.update, ref S[953], dt_256);
_ = J.Set(J.Tmp(out Val t73, J.Get(J.Get(self, N.amber, ref S[954]), N.rotation, ref S[955])), N.y, ref S[957], (J.Yn(t73, ref S[956]) + (J.N(dt_256) * 0.3d)));
if (!J.T(J.Get(st_258, N.done, ref S[958]))) { _ = J.Set(J.Get(J.Get(self, N.amber, ref S[962]), N.material, ref S[963]), N.opacity, ref S[964], (0.45d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[961])) * 2d)) * 0.05d)));
}
Val ks_259 = J.Get(J.Get(self, N.keeper, ref S[965]), N.model, ref S[966]);
_ = J.M(J.Get(self, N.keeper, ref S[967]), N.update, ref S[968], dt_256, G_257);
_ = J.Set(ks_259, N.visible, ref S[970], !!J.T(J.Get(st_258, N.done, ref S[969])));
_ = J.Set(J.Get(J.Get(self, N.orrin, ref S[975]), N.model, ref S[976]), N.visible, ref S[977], !J.T(J.Get(J.Get(G_257, N.state, ref S[973]), N.sunEnd, ref S[974])));
if ((((((((J.T(J.Get(st_258, N.done, ref S[978])) && !J.T(J.Get(st_258, N.given, ref S[979]))) && !(J.Gn(self, N.sayT, ref S[981]) > 0d)) && !J.T(J.Get(self, N.said, ref S[982]))) && !(J.Gn(self, N.giveT, ref S[984]) > 0d)) && !J.T(J.Get(G_257, N.camView, ref S[985]))) && !J.T(J.M(J.Get(G_257, N.ui, ref S[986]), N.dialogueActive, ref S[987]))) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_257, N.player, ref S[998]), N.pos, ref S[999]), ref S[1000]) - J.Xn(J.Get(self, N.core, ref S[1001]), ref S[1002])), (J.Zn(J.Get(J.Get(G_257, N.player, ref S[1003]), N.pos, ref S[1004]), ref S[1005]) - J.Zn(J.Get(self, N.core, ref S[1006]), ref S[1007]))) < 14d))) { _ = J.Set(self, N.sayT, ref S[1008], 0.5d);
}
if ((((J.Gn(self, N.sayT, ref S[1010]) > 0d) && !J.T(J.M(J.Get(G_257, N.ui, ref S[1011]), N.dialogueActive, ref S[1012]))) && (J.Set(self, N.sayT, ref S[1016], (J.Gn(self, N.sayT, ref S[1015]) - J.N(dt_256))) <= 0d))) { if (J.T(J.Get(st_258, N.given, ref S[1017]))) { _ = J.M(J.Get(G_257, N.story, ref S[1018]), N.scene, ref S[1019], M_story.GIVEN_20, J.F0((_66) => (J.NN(out Val t76, J.Get(G_257, N.onSunRekindled, ref S[1020])) ? J.CS(t76, G_257) : default(Val))));
} else { _ = J.Set(self, N.said, ref S[1021], true);
_ = J.M(J.Get(G_257, N.story, ref S[1022]), N.scene, ref S[1023], M_story.FREED_19, J.F0((_67) => { _ = J.M(J.Get(G_257, N.ui, ref S[1024]), N.objective, ref S[1025], "Give the sun its light", 16d);
return default(Val);
}));
}
}
if ((J.Gn(self, N.giveT, ref S[1027]) > 0d)) { _ = J.Set(self, N.giveT, ref S[1029], (J.Gn(self, N.giveT, ref S[1028]) - J.N(dt_256)));
_ = J.Set(J.Get(G_257, N.player, ref S[1031]), N.frozen, ref S[1032], true);
Val a_283 = J.Get(J.Get(G_257, N.player, ref S[1033]), N.pos, ref S[1034]);
Val h_284 = J.Get(J.Get(self, N.heart, ref S[1035]), N.pos, ref S[1036]);
_ = J.Set(J.Get(G_257, N.player, ref S[1042]), N.yaw, ref S[1043], Lib.Atan2((J.Xn(h_284, ref S[1038]) - J.Xn(a_283, ref S[1039])), (J.Zn(h_284, ref S[1040]) - J.Zn(a_283, ref S[1041]))));
{ double i_285 = 0d;
for (; (i_285 < 3d); i_285++) { { double d_286 = (1.1d + (Lib.Random() * 0.5d));
double q_287 = (Lib.Random() * 6.283d);
Val p_288 = J.M(v3_20, N.set, ref S[1044], (J.Xn(a_283, ref S[1045]) + (Lib.Cos(q_287) * 0.7d)), ((J.Yn(a_283, ref S[1046]) + 0.6d) + (Lib.Random() * 1.4d)), (J.Zn(a_283, ref S[1047]) + (Lib.Sin(q_287) * 0.7d)));
_ = M_fx.spawn_19(p_288, J.O(L21, ((J.Xn(h_284, ref S[1048]) - J.Xn(p_288, ref S[1049])) / d_286), (((J.Yn(h_284, ref S[1050]) + 5d) - J.Yn(p_288, ref S[1051])) / d_286), ((J.Zn(h_284, ref S[1052]) - J.Zn(p_288, ref S[1053])) / d_286)), J.O(L22, ((Lib.Random() < 0.5d) ? 16769162d : 16756800d), d_286, 0.5d));
} } }
if ((Math.Floor((J.Gn(self, N.giveT, ref S[1054]) * 4d)) != Math.Floor((J.N(J.Add(J.Get(self, N.giveT, ref S[1055]), dt_256)) * 4d)))) { _ = M_audio.sfx_20((Val)("spark"), default(Val));
}
if ((J.Gn(self, N.giveT, ref S[1057]) <= 0d)) { _ = J.Set(J.Get(G_257, N.player, ref S[1059]), N.frozen, ref S[1060], false);
_ = J.M(self, N.given, ref S[1061]);
}
}
if (((J.T(J.Get(st_258, N.given, ref S[1062])) && (J.Gn(self, N.sayT, ref S[1064]) > 0d)) && !J.T(J.Get(J.Get(G_257, N.story, ref S[1065]), N.playing, ref S[1066])))) { Val a_289 = J.Get(J.Get(G_257, N.player, ref S[1067]), N.pos, ref S[1068]);
Val h_290 = J.Get(J.Get(self, N.heart, ref S[1069]), N.pos, ref S[1070]);
double k_291 = (5.5d - J.Gn(self, N.sayT, ref S[1071]));
double dx_292 = (J.Xn(a_289, ref S[1072]) - J.Xn(h_290, ref S[1073]));
double dz_293 = (J.Zn(a_289, ref S[1074]) - J.Zn(h_290, ref S[1075]));
double l_294 = (J.T(out double t80, Lib.Hypot(dx_292, dz_293)) ? t80 : 1d);
_ = J.Set(self, N.view, ref S[1076], true);
_ = J.Set(G_257, N.camView, ref S[1083], J.O(L23, (Val)new Three.Vector3(((J.Xn(a_289, ref S[1077]) + ((dx_292 / l_294) * (5d + k_291))) + ((dz_293 / l_294) * 3d)), ((J.Yn(a_289, ref S[1078]) + 2d) + (k_291 * 0.7d)), ((J.Zn(a_289, ref S[1079]) + ((dz_293 / l_294) * (5d + k_291))) - ((dx_292 / l_294) * 3d))), (Val)new Three.Vector3(J.X(h_290, ref S[1080]), (J.Yn(h_290, ref S[1081]) + 4d), J.Z(h_290, ref S[1082]))));
} else if (J.T(J.Get(self, N.view, ref S[1084]))) { _ = J.Set(self, N.view, ref S[1085], false);
if (!J.T(J.Get(J.Get(G_257, N.story, ref S[1086]), N.playing, ref S[1087]))) { _ = J.Set(G_257, N.camView, ref S[1088], Val.Null);
}
}

if ((J.Gn(self, N.burnT, ref S[1090]) > 0d)) { _ = J.Set(self, N.burnT, ref S[1092], (J.Gn(self, N.burnT, ref S[1091]) - J.N(dt_256)));
if ((Lib.Random() < (J.N(dt_256) * 30d))) { _ = M_fx.spawn_19(J.M(v3_20, N.set, ref S[1093], (J.Xn(J.Get(self, N.core, ref S[1094]), ref S[1095]) + ((Lib.Random() - 0.5d) * 30d)), (J.Yn(J.Get(self, N.core, ref S[1096]), ref S[1097]) + (Lib.Random() * 3d)), (J.Zn(J.Get(self, N.core, ref S[1098]), ref S[1099]) + ((Lib.Random() - 0.5d) * 30d))), J.O(L21, 0d, 4d, 0d), J.O(L22, 16765024d, 1.4d, 0.6d));
}
}
return default(Val);
}
public static Val Sun_32_rekindle(Val self) { Val G_295 = J.Get(self, N.G, ref S[1100]);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(G_295, N.shake, ref S[1101], 0.6d);
_ = M_input.rumble_8(0.8d, 0.8d, 700d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.core, ref S[1102]), N.clone, ref S[1103]), N.setY, ref S[1104], (J.Yn(J.Get(self, N.core, ref S[1105]), ref S[1106]) + 4d)), J.O(L24, 120d, 9071312d, 9d, 1.6d, 0.7d, 3d));
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.core, ref S[1107]), N.clone, ref S[1108]), N.setY, ref S[1109], (J.Yn(J.Get(self, N.core, ref S[1110]), ref S[1111]) + 2d)), J.O(L5, 90d, 16756800d, 7d, 1.4d, 0.6d));
_ = J.M(self, N.freed, ref S[1112], true);
_ = J.M(G_295, N.save, ref S[1113]);
_ = J.M(J.Get(G_295, N.ui, ref S[1114]), N.banner, ref S[1115], "the shroud is gone", "There was a person inside all along", "");
_ = J.M(J.Get(G_295, N.ui, ref S[1116]), N.objective, ref S[1117], "Go and see who it is", 6d);
_ = J.Set(self, N.sayT, ref S[1118], 3d);
return default(Val);
}
public static Val Sun_32_give(Val self) { Val G_296 = J.Get(self, N.G, ref S[1119]);
if (((J.Gn(self, N.giveT, ref S[1121]) > 0d) || J.T(J.Get(J.Get(J.Get(G_296, N.state, ref S[1122]), N.sun, ref S[1123]), N.given, ref S[1124])))) { return default(Val);
}
_ = J.Set(self, N.giveT, ref S[1125], 5d);
_ = J.Set(J.Get(G_296, N.player, ref S[1127]), N.frozen, ref S[1128], true);
_ = M_audio.sfx_20((Val)("combo"), default(Val));
_ = M_input.rumble_8(0.4d, 0.8d, 900d);
_ = J.M(J.Get(G_296, N.player, ref S[1129]), N.oneShot, ref S[1130], "Cheer", 3d);
return default(Val);
}
public static Val Sun_32_given(Val self) { Val G_297 = J.Get(self, N.G, ref S[1131]);
Val s_298 = J.Get(G_297, N.state, ref S[1132]);
if (J.T(J.Get(J.Get(s_298, N.sun, ref S[1133]), N.given, ref S[1134]))) { return default(Val);
}
_ = J.Set(J.Get(s_298, N.sun, ref S[1136]), N.given, ref S[1137], 1d);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_297, N.shake, ref S[1138], 0.9d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(J.Get(G_297, N.ui, ref S[1139]), N.flash, ref S[1140], 1d, "#fff3d0");
_ = J.Set(self, N.burnT, ref S[1141], 12d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.heart, ref S[1142]), N.pos, ref S[1143]), N.clone, ref S[1144]), N.setY, ref S[1145], (J.Yn(J.Get(self, N.core, ref S[1146]), ref S[1147]) + 4d)), J.O(L24, 220d, 16769184d, 14d, 2d, 0.8d, 6d));
_ = J.M(self, N.freed, ref S[1148], false);
_ = J.Set(s_298, N.maxHp, ref S[1150], (J.Gn(s_298, N.maxHp, ref S[1149]) + 1d));
_ = J.Set(J.Get(G_297, N.player, ref S[1153]), N.maxHp, ref S[1154], J.Get(s_298, N.maxHp, ref S[1152]));
_ = J.Set(J.Get(G_297, N.player, ref S[1157]), N.hp, ref S[1158], J.Get(s_298, N.maxHp, ref S[1156]));
_ = J.M(G_297, N.addMotes, ref S[1159], 100d);
_ = J.M(G_297, N.save, ref S[1160]);
_ = J.M(J.Get(G_297, N.ui, ref S[1161]), N.banner, ref S[1162], "morning", "The sun burns again", "You gave it all back");
_ = J.M(J.Get(G_297, N.ui, ref S[1163]), N.objective, ref S[1164], "Morning", 5d);
_ = J.Set(self, N.sayT, ref S[1165], 5.5d);
return default(Val);
}
public static Val Sun_32_freed(Val self, Val quiet_299) { _ = J.Set(J.Get(self, N.amber, ref S[1167]), N.visible, ref S[1168], false);
_ = J.Set(J.Get(self, N.dome, ref S[1170]), N.visible, ref S[1171], false);
if ((J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1172]), N.state, ref S[1173]), N.sun, ref S[1174]), N.given, ref S[1175])) || J.T(J.Get(J.Get(J.Get(self, N.G, ref S[1176]), N.state, ref S[1177]), N.sunEnd, ref S[1178])))) { _ = J.Set(J.Get(self, N.heart, ref S[1180]), N.awake, ref S[1181], true);
_ = J.Set(J.Get(self, N.heart, ref S[1183]), N.wave, ref S[1184], 90d);
}
if (J.Is1(out Val t89, J.Get(self, N.heart, ref S[1185])) && J.NN(out Val t90, J.Get(t89, N.setProgress, ref S[1186]))) { _ = J.CS(t90, t89, 3d); }
_ = J.M(J.Get(self, N.crown, ref S[1187]), N.forEach, ref S[1188], J.F1((_72, c_300) => { _ = J.Set(J.Get(c_300, N.inBeam, ref S[1190]), N.visible, ref S[1191], false);
_ = J.Set(J.Get(c_300, N.outBeam, ref S[1193]), N.visible, ref S[1194], false);
return default(Val);
}));
if (!J.T(quiet_299)) { if (J.Is1(out Val t93, J.Get(J.Get(self, N.G, ref S[1195]), N.player, ref S[1196])) && J.NN(out Val t94, J.Get(t93, N.play, ref S[1197]))) { _ = J.CS(t94, t93, "Cheer", 0.2d, true, 1d); }
}
return default(Val);
}
public static Val mulberry_24(double seed_34) { return Lib.Quick_dice(seed_34);
}
public static Val beamMesh_28(Val scene_35) { Val m_36 = (Val)new Three.Mesh(beamGeo_27, beamMat_26);
Val halo_37 = (Val)new Three.Mesh(beamGeo_27, (Val)new Three.MeshBasicMaterial(J.O(L2, 16751152d, true, 0.25d, Three.AdditiveBlending, false)));
_ = J.M(J.Get(halo_37, N.scale, ref S[1198]), N.set, ref S[1199], 3d, 3d, 1d);
_ = J.M(m_36, N.add, ref S[1200], halo_37);
_ = J.Set(J.Get(m_36, N.userData, ref S[1202]), N.level, ref S[1203], "sun");
_ = J.Set(m_36, N.visible, ref S[1204], false);
_ = J.M(scene_35, N.add, ref S[1205], m_36);
return m_36;
}
public static Val setBeam_29(Val m_38, Val a_39, Val b_40) { _ = J.Set(m_38, N.visible, ref S[1206], true);
_ = J.M(J.Get(m_38, N.position, ref S[1207]), N.copy, ref S[1208], a_39);
double d_41 = J.N(J.M(a_39, N.distanceTo, ref S[1209], b_40));
_ = J.M(J.Get(m_38, N.scale, ref S[1210]), N.set, ref S[1211], 1d, 1d, Lib.Max(0.01d, d_41));
_ = J.M(m_38, N.lookAt, ref S[1212], b_40);
return default(Val);
}
public static Val G_music_31(Val G_71) { _ = J.M(G_71, N.shake, ref S[1213], 0.5d);
_ = M_input.rumble_8(1d, 0.8d, 600d);
return default(Val);
}
}
}
