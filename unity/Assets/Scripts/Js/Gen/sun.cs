// Written by unity/tools/translate from src/sun.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_sun {
static readonly Site[] S = new Site[1219];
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
static Arr kept275;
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
Gloam_30.Setup((Val)M_guardians.Guardian_36);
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
Gloam_30.Method(N.struck, J.F2(Gloam_30_struck));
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
public static Val Gloam_30_ctor(Val self, Val G_42, Val sun_43) { _ = M_guardians.Guardian_36_ctor(self, G_42, "gloam", "the Gloam", "sun", 12d, 4d);
_ = J.Set(self, N.sun, ref S[2], sun_43);
_ = J.Set(self, N.heartKey, ref S[3], "sunGate");
_ = J.Set(self, N.home, ref S[4], M_world.P_148((Val)("sun"), 0d, 0d, 0d));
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
public static Val Gloam_30_wake(Val self) { _ = M_guardians.Guardian_36_wake(self);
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
_ = J.M(self, N.ringOut, ref S[193], J.M(v3_20, N.set, ref S[194], J.X(J.Get(self, N.home, ref S[195]), ref S[196]), M_world.groundAt_145(J.Xn(J.Get(self, N.home, ref S[197]), ref S[198]), J.Zn(J.Get(self, N.home, ref S[199]), ref S[200]), (J.Yn(J.Get(self, N.home, ref S[201]), ref S[202]) + 5d)), J.Z(J.Get(self, N.home, ref S[203]), ref S[204])), 6961832d, 7d);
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
Val g_66 = J.New((Val)M_entities.Gloomling_79, M_world.P_148((Val)("sun"), (Lib.Cos(a_65) * 10d), (Lib.Sin(a_65) * 10d), 0d), J.Get(G_60, N.scene, ref S[229]), "sun");
_ = J.Set(J.Get(J.Get(g_66, N.obj, ref S[232]), N.userData, ref S[233]), N.level, ref S[234], "sun");
_ = J.M(J.Get(G_60, N.gloomlings, ref S[235]), N.push, ref S[236], g_66);
} } }
}
return default(Val);
}
public static Val Gloam_30_struck(Val self, Val n_67, Val at_68) { if (J.T(J.Get(self, N.awake, ref S[237]))) { if ((J.N(J.Get(self, N.open, ref S[239])) > 0d)) { _ = J.M(self, N.hurt, ref S[240], n_67, at_68);
} else { _ = J.M(self, N.clang, ref S[241], at_68, n_67);
}
}
return default(Val);
}
public static Val Gloam_30_hitBy(Val self, Val pos_69, Val p14_1) { Val r_70 = J.Def(p14_1) ? p14_1 : (Val)(0d);
if (!J.T(J.Get(self, N.awake, ref S[242]))) { return (Val)(false);
}
if ((J.N(J.M(pos_69, N.distanceTo, ref S[245], J.Get(self, N.pos, ref S[246]))) > J.N(J.Add((Val)(3.4d), r_70)))) { return (Val)(false);
}
if ((J.N(J.Get(self, N.open, ref S[248])) > 0d)) { _ = J.M(self, N.hurt, ref S[249], 1d, pos_69);
} else { _ = J.M(self, N.clang, ref S[250], pos_69);
}
return (Val)(true);
}
public static Val Gloam_30_defeat(Val self) { Val G_71 = J.Get(self, N.G, ref S[251]);
_ = J.Set(self, N.state, ref S[252], "sleep");
_ = J.M(self, N.clear, ref S[253]);
_ = J.Set(J.Get(self, N.obj, ref S[255]), N.visible, ref S[256], false);
_ = J.Set(J.Get(J.Get(G_71, N.state, ref S[259]), N.sun, ref S[260]), N.done, ref S[261], 1d);
{ Arr t18 = J.It(J.Get(G_71, N.gloomlings, ref S[262])); for (int it18 = 0; it18 < t18.n; it18++) { Val g_72 = t18.a[it18];
{ if ((J.Eq(J.Get(g_72, N.isle, ref S[263]), (Val)("sun")) && !J.T(J.Get(g_72, N.dead, ref S[264])))) { if (J.NN(out Val t19, J.Get(g_72, N.die, ref S[265]))) { _ = J.CS(t19, g_72, G_71); }
}
} } }
_ = J.M(J.Get(self, N.sun, ref S[266]), N.rekindle, ref S[267]);
return default(Val);
}
public static Val Sun_32_ctor(Val self, Val G_74) { Val s_75 = default(Val);
Val S0_77 = default(Val);
Val lv_79 = default(Val);
Val gold_80 = default(Val);
Val stone_81 = default(Val);
Val silver_82 = default(Val);
Val back_83 = default(Val);
_ = J.Set(self, N.G, ref S[268], G_74);
s_75 = J.Get(G_74, N.scene, ref S[269]);
Val st_76 = J.Get(G_74, N.state, ref S[270]);
_ = J.Set(st_76, N.sun, ref S[272], (J.T(out Val t20, J.Get(st_76, N.sun, ref S[271])) ? t20 : (Val)J.O0()));
S0_77 = J.Get(st_76, N.sun, ref S[273]);
_ = J.Set(S0_77, N.lamps, ref S[275], (J.T(out Val t21, J.Get(S0_77, N.lamps, ref S[274])) ? t21 : J.A(0d, 0d, 0d)));
if (!J.T(J.Get(S0_77, N.mirrors, ref S[276]))) { _ = J.Set(S0_77, N.mirrors, ref S[281], J.M(COURTS_25, N.map, ref S[277], J.F1((_17, c_84) => J.M(J.Get(c_84, N.mirrors, ref S[278]), N.map, ref S[279], J.F1((_18, m_85) => J.Get(m_85, N.s, ref S[280]))))));
}
Val I_78 = J.Set(self, N.isl, ref S[284], J.M(M_world.ISLANDS_128, N.find, ref S[282], J.F1((_19, i_86) => (Val)(J.Eq(J.Get(i_86, N.id, ref S[283]), (Val)("sun"))))));
_ = J.Set(self, N.cy, ref S[286], J.Get(I_78, N.cy, ref S[285]));
lv_79 = J.F1((_20, o_87) => { _ = J.Set(J.Get(o_87, N.userData, ref S[288]), N.level, ref S[289], "sun");
_ = J.M(s_75, N.add, ref S[290], o_87);
return o_87;
});
gold_80 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L6, 14198864d, true)));
stone_81 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L6, 13481098d, true)));
silver_82 = M_shaders.shiny_9(J.O(L7, 15265524d, 0.9d, 0.12d, 3158058d));
back_83 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L3, 6965802d)));
_ = J.Set(self, N.dark, ref S[291], J.A(false, false, false));
_ = J.Set(self, N.courts, ref S[402], J.M(COURTS_25, N.map, ref S[292], J.F2((_21, c_88, k_89) => { Val C_91 = default(Val);
Val u_93 = default(Val);
Val v_94 = default(Val);
double ci_96 = default(double);
double cj_97 = default(double);
Val W_98 = default(Val);
Val court_99 = default(Val);
Val sc_90 = J.GetK(M_world.SCOURTS_67, k_89);
C_91 = M_world.P_148((Val)("sun"), J.Xn(sc_90, ref S[293]), J.Zn(sc_90, ref S[294]), 0d);
Val a_92 = J.Get(sc_90, N.a, ref S[295]);
u_93 = (Val)new Three.Vector3(Lib.Cos(J.N(a_92)), 0d, Lib.Sin(J.N(a_92)));
v_94 = (Val)new Three.Vector3((-Lib.Sin(J.N(a_92))), 0d, Lib.Cos(J.N(a_92)));
Val pts_95 = (Val)J.A0().Add(J.Get(c_88, N.src, ref S[296])).Add(J.Get(c_88, N.lamp, ref S[297])).AddAll(J.M(J.Get(c_88, N.mirrors, ref S[298]), N.map, ref S[299], J.F1((_22, m_100) => J.Get(m_100, N.at, ref S[300]))));
ci_96 = (J.N(J.Add(Lib.Math_minN(J.A0().AddAll(J.M(pts_95, N.map, ref S[301], J.F1((_23, p_101) => J.At(p_101, 0d))))), Lib.Math_maxN(J.A0().AddAll(J.M(pts_95, N.map, ref S[302], J.F1((_24, p_102) => J.At(p_102, 0d))))))) / 2d);
cj_97 = (J.N(J.Add(Lib.Math_minN(J.A0().AddAll(J.M(pts_95, N.map, ref S[303], J.F1((_25, p_103) => J.At(p_103, 1d))))), Lib.Math_maxN(J.A0().AddAll(J.M(pts_95, N.map, ref S[304], J.F1((_26, p_104) => J.At(p_104, 1d))))))) / 2d);
W_98 = J.F2((_27, i_105, j_106) => { Val p_107 = J.M(J.M(J.M(C_91, N.clone, ref S[305]), N.addScaledVector, ref S[306], u_93, ((J.N(i_105) - ci_96) * CELL_21)), N.addScaledVector, ref S[307], v_94, ((J.N(j_106) - cj_97) * CELL_21));
_ = J.Set(p_107, N.y, ref S[311], M_world.groundAt_145(J.Xn(p_107, ref S[308]), J.Zn(p_107, ref S[309]), (J.Gn(self, N.cy, ref S[310]) + 20d)));
return p_107;
});
court_99 = J.O(L8, k_89, u_93, v_94, W_98, c_88, Lib.Array_from(J.O(L9, 8d), J.F0((_28) => beamMesh_28(s_75))));
{ Val p_108 = J.CSN(W_98, default(Val), J.A0().AddAll(J.Get(c_88, N.src, ref S[312])));
Val g_109 = J.C(lv_79, (Val)new Three.Group());
_ = J.M(J.Get(g_109, N.position, ref S[313]), N.copy, ref S[314], p_108);
Val cone_110 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.6d, 1.1d, 1.2d, 8d), gold_80);
_ = J.Set(J.Get(cone_110, N.position, ref S[316]), N.y, ref S[317], 0.6d);
_ = J.M(g_109, N.add, ref S[318], cone_110);
Val ball_111 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(0.45d, 12d, 8d), (Val)new Three.MeshBasicMaterial(J.O(L3, 16773296d)));
_ = J.Set(J.Get(ball_111, N.position, ref S[320]), N.y, ref S[321], BEAM_Y_22);
_ = J.M(g_109, N.add, ref S[322], ball_111);
{ Val gs_112 = M_fx.glowSprite_24((Val)(16760896d), 3d, 0.8d);
_ = J.Set(J.Get(gs_112, N.position, ref S[324]), N.y, ref S[325], BEAM_Y_22);
_ = J.M(g_109, N.add, ref S[326], gs_112);
}
_ = J.M(M_world.colliders_155, N.push, ref S[327], J.O(L10, J.X(p_108, ref S[328]), J.Z(p_108, ref S[329]), 1d, (J.Yn(p_108, ref S[330]) + 1.2d)));
_ = J.Set(court_99, N.src, ref S[331], p_108);
}
_ = J.Set(court_99, N.mirrors, ref S[371], J.M(J.Get(c_88, N.mirrors, ref S[332]), N.map, ref S[333], J.F2((_29, m_113, i_114) => { Val p_115 = J.CSN(W_98, default(Val), J.A0().AddAll(J.Get(m_113, N.at, ref S[334])));
Val g_116 = J.C(lv_79, (Val)new Three.Group());
_ = J.M(J.Get(g_116, N.position, ref S[335]), N.copy, ref S[336], p_115);
Val post_117 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.22d, 0.4d, 1.4d, 7d), stone_81);
_ = J.Set(J.Get(post_117, N.position, ref S[338]), N.y, ref S[339], 0.7d);
_ = J.M(g_116, N.add, ref S[340], post_117);
Val piv_118 = (Val)new Three.Group();
_ = J.Set(J.Get(piv_118, N.position, ref S[342]), N.y, ref S[343], BEAM_Y_22);
_ = J.M(g_116, N.add, ref S[344], piv_118);
Val face_119 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.05d, 1.05d, 0.12d, 20d), silver_82);
_ = J.Set(J.Get(face_119, N.rotation, ref S[346]), N.z, ref S[347], (Math.PI / 2d));
_ = J.M(piv_118, N.add, ref S[348], face_119);
Val rim_120 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.08d, 0.1d, 5d, 20d), gold_80);
_ = J.Set(J.Get(rim_120, N.rotation, ref S[350]), N.y, ref S[351], (Math.PI / 2d));
_ = J.M(piv_118, N.add, ref S[352], rim_120);
Val bk_121 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 1d, 0.05d, 16d), back_83);
_ = J.Set(J.Get(bk_121, N.rotation, ref S[354]), N.z, ref S[355], (Math.PI / 2d));
_ = J.Set(J.Get(bk_121, N.position, ref S[357]), N.x, ref S[358], (-0.09d));
_ = J.M(piv_118, N.add, ref S[359], bk_121);
_ = J.M(M_world.colliders_155, N.push, ref S[360], J.O(L10, J.X(p_115, ref S[361]), J.Z(p_115, ref S[362]), 0.6d, (J.Yn(p_115, ref S[363]) + 1.4d)));
Val mm_122 = J.O(L11, p_115, g_116, piv_118, i_114, 0d);
_ = J.Set(mm_122, N.ang, ref S[366], J.M(self, N.mirrorYaw, ref S[364], court_99, J.GetK(J.GetK(J.Get(S0_77, N.mirrors, ref S[365]), k_89), i_114)));
_ = J.Set(J.Get(piv_118, N.rotation, ref S[369]), N.y, ref S[370], J.Get(mm_122, N.ang, ref S[368]));
return mm_122;
})));
{ Val p_123 = J.CSN(W_98, default(Val), J.A0().AddAll(J.Get(c_88, N.lamp, ref S[372])));
Val g_124 = J.C(lv_79, (Val)new Three.Group());
_ = J.M(J.Get(g_124, N.position, ref S[373]), N.copy, ref S[374], p_123);
Val col_125 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.5d, 0.7d, 2.2d, 8d), stone_81);
_ = J.Set(J.Get(col_125, N.position, ref S[376]), N.y, ref S[377], 1.1d);
_ = J.M(g_124, N.add, ref S[378], col_125);
Val bowl_126 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1d, 0.55d, 0.6d, 10d), gold_80);
_ = J.Set(J.Get(bowl_126, N.position, ref S[380]), N.y, ref S[381], 2.4d);
_ = J.M(g_124, N.add, ref S[382], bowl_126);
Val gem_127 = (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(0.6d), (Val)new Three.MeshBasicMaterial(J.O(L3, 5917242d)));
_ = J.Set(J.Get(gem_127, N.position, ref S[384]), N.y, ref S[385], 3.3d);
_ = J.Set(J.Get(gem_127, N.scale, ref S[387]), N.y, ref S[388], 1.5d);
_ = J.M(g_124, N.add, ref S[389], gem_127);
Val glow_128 = M_fx.glowSprite_24((Val)(16760896d), 0.01d, 0.9d);
_ = J.Set(J.Get(glow_128, N.position, ref S[391]), N.y, ref S[392], 3.3d);
_ = J.M(g_124, N.add, ref S[393], glow_128);
_ = J.M(M_world.colliders_155, N.push, ref S[394], J.O(L10, J.X(p_123, ref S[395]), J.Z(p_123, ref S[396]), 0.9d, (J.Yn(p_123, ref S[397]) + 2.7d)));
_ = J.Set(court_99, N.lamp, ref S[401], J.O(L12, p_123, gem_127, glow_128, J.M(J.M(p_123, N.clone, ref S[398]), N.setY, ref S[399], (J.Yn(p_123, ref S[400]) + 3.3d))));
}
return court_99;
})));
_ = J.Set(self, N.lamps, ref S[406], J.M(J.Get(self, N.courts, ref S[403]), N.map, ref S[404], J.F1((_30, c_129) => J.Get(c_129, N.lamp, ref S[405]))));
_ = J.Set(self, N.core, ref S[407], M_world.P_148((Val)("sun"), 0d, 0d, 0d));
_ = J.Set(self, N.dome, ref S[408], J.C(lv_79, (Val)new Three.Mesh((Val)new Three.SphereGeometry(16d, 28d, 14d, 0d, 6.283d, 0d, 1.5708d), (Val)new Three.MeshBasicMaterial(J.O(L13, 3809360d, true, 0.5d, false, Three.DoubleSide)))));
_ = J.M(J.M(J.Get(J.Get(self, N.dome, ref S[409]), N.position, ref S[410]), N.copy, ref S[411], J.Get(self, N.core, ref S[412])), N.setY, ref S[413], (J.Yn(J.Get(self, N.core, ref S[414]), ref S[415]) - 0.5d));
_ = J.Set(self, N.amber, ref S[416], J.C(lv_79, (Val)new Three.Mesh((Val)new Three.OctahedronGeometry(1.6d), M_shaders.shiny_9(J.O(L14, 16756800d, true, 0.45d, 0.1d, 6961664d)))));
_ = J.M(J.Get(J.Get(self, N.amber, ref S[417]), N.scale, ref S[418]), N.set, ref S[419], 1d, 1.7d, 1d);
_ = J.M(J.M(J.Get(J.Get(self, N.amber, ref S[420]), N.position, ref S[421]), N.copy, ref S[422], J.Get(self, N.core, ref S[423])), N.setY, ref S[424], (J.Yn(J.Get(self, N.core, ref S[425]), ref S[426]) + 1.5d));
_ = J.Set(self, N.orrin, ref S[428], J.New((Val)M_entities.Keeper_93, "orrin", J.Get(self, N.core, ref S[427]), s_75));
_ = J.Set(J.Get(J.Get(J.Get(self, N.orrin, ref S[432]), N.model, ref S[433]), N.userData, ref S[434]), N.level, ref S[435], "sun");
_ = J.Set(J.Get(J.Get(J.Get(self, N.orrin, ref S[439]), N.model, ref S[440]), N.rotation, ref S[441]), N.y, ref S[442], Math.PI);
_ = J.Set(self, N.keeper, ref S[443], J.New((Val)M_entities.Keeper_93, "keeper", M_world.P_148((Val)("sun"), (-3.6d), (-4.2d), 0d), s_75));
_ = J.Set(J.Get(J.Get(J.Get(self, N.keeper, ref S[447]), N.model, ref S[448]), N.userData, ref S[449]), N.level, ref S[450], "sun");
_ = J.Set(J.Get(J.Get(self, N.keeper, ref S[453]), N.model, ref S[454]), N.visible, ref S[455], false);
_ = J.Set(self, N.heart, ref S[456], J.New((Val)M_entities.Heart_92, M_world.P_148((Val)("sun"), 0d, (-7.5d), 0d), s_75, 0.8d));
_ = J.M(J.Get(J.Get(J.Get(self, N.heart, ref S[457]), N.mat, ref S[458]), N.color, ref S[459]), N.setHex, ref S[460], 16760896d);
_ = J.Set(J.Get(J.Get(J.Get(self, N.heart, ref S[464]), N.obj, ref S[465]), N.userData, ref S[466]), N.level, ref S[467], "sun");
_ = J.Set(self, N.crown, ref S[502], J.M(J.Get(self, N.courts, ref S[468]), N.map, ref S[469], J.F2((_31, c_130, k_131) => { Val a_132 = J.GetK(M_world.SCOURTS_67, k_131);
Val d_133 = J.M((Val)new Three.Vector3(J.X(a_132, ref S[470]), 0d, J.Z(a_132, ref S[471])), N.normalize, ref S[472]);
Val p_134 = J.M(J.M(J.Get(self, N.core, ref S[473]), N.clone, ref S[474]), N.addScaledVector, ref S[475], d_133, 9.5d);
_ = J.Set(p_134, N.y, ref S[479], M_world.groundAt_145(J.Xn(p_134, ref S[476]), J.Zn(p_134, ref S[477]), (J.Gn(self, N.cy, ref S[478]) + 20d)));
Val g_135 = J.C(lv_79, (Val)new Three.Group());
_ = J.M(J.Get(g_135, N.position, ref S[480]), N.copy, ref S[481], p_134);
Val post_136 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(0.25d, 0.45d, 2d, 7d), stone_81);
_ = J.Set(J.Get(post_136, N.position, ref S[483]), N.y, ref S[484], 1d);
_ = J.M(g_135, N.add, ref S[485], post_136);
Val piv_137 = (Val)new Three.Group();
_ = J.Set(J.Get(piv_137, N.position, ref S[487]), N.y, ref S[488], 2.4d);
_ = J.M(g_135, N.add, ref S[489], piv_137);
Val face_138 = (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.2d, 1.2d, 0.14d, 20d), silver_82);
_ = J.Set(J.Get(face_138, N.rotation, ref S[491]), N.x, ref S[492], (Math.PI / 2d));
_ = J.M(piv_137, N.add, ref S[493], face_138);
Val rim_139 = (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.24d, 0.12d, 5d, 20d), gold_80);
_ = J.M(piv_137, N.add, ref S[494], rim_139);
_ = J.M(M_world.colliders_155, N.push, ref S[495], J.O(L10, J.X(p_134, ref S[496]), J.Z(p_134, ref S[497]), 0.6d, (J.Yn(p_134, ref S[498]) + 2d)));
return J.O(L15, p_134, piv_137, J.M(J.M(p_134, N.clone, ref S[499]), N.setY, ref S[500], (J.Yn(p_134, ref S[501]) + 2.4d)), 0d, beamMesh_28(s_75), beamMesh_28(s_75));
})));
_ = J.Set(self, N.gloam, ref S[503], J.New((Val)Gloam_30, G_74, self));
_ = J.M(self, N.scenery, ref S[504], lv_79, gold_80, stone_81);
_ = J.Set(self, N.t, ref S[505], 0d);
_ = J.Set(self, N.burnT, ref S[506], 0d);
return default(Val);
}
public static Val Sun_32_scenery(Val self, Val lv_140, Val gold_141, Val stone_142) { Val R_143 = J.Get(J.Get(self, N.isl, ref S[507]), N.R, ref S[508]);
Val rnd_144 = mulberry_24(77d);
Val amber_145 = M_shaders.shiny_9(J.O(L16, 16752688d, 8010240d, 0.2d, true, 0.85d, true));
Val ob_146 = (Val)new Three.CylinderGeometry(0.5d, 0.9d, 7d, 4d);
Val tip_147 = (Val)new Three.OctahedronGeometry(0.7d);
Val cr_148 = (Val)new Three.OctahedronGeometry(0.8d, 0d);
{ double k_149 = 0d;
for (; (k_149 < 18d); k_149++) { { double a_150 = (((k_149 / 18d) * 6.283d) + 0.17d);
if ((Math.Abs(Lib.Atan2(Lib.Sin((a_150 - 1.5708d)), Lib.Cos((a_150 - 1.5708d)))) < 0.25d)) { continue;
}
Val p_151 = M_world.P_148((Val)("sun"), (Lib.Cos(a_150) * (J.N(R_143) - 4d)), (Lib.Sin(a_150) * (J.N(R_143) - 4d)), 0d);
Val g_152 = J.C(lv_140, (Val)new Three.Group());
_ = J.M(J.Get(g_152, N.position, ref S[509]), N.copy, ref S[510], p_151);
Val m_153 = (Val)new Three.Mesh(ob_146, stone_142);
_ = J.Set(J.Get(m_153, N.position, ref S[512]), N.y, ref S[513], 3.5d);
_ = J.Set(J.Get(m_153, N.rotation, ref S[515]), N.y, ref S[516], 0.785d);
_ = J.M(g_152, N.add, ref S[517], m_153);
Val t_154 = (Val)new Three.Mesh(tip_147, (Val)new Three.MeshBasicMaterial(J.O(L3, 16769168d)));
_ = J.Set(J.Get(t_154, N.position, ref S[519]), N.y, ref S[520], 7.6d);
_ = J.M(g_152, N.add, ref S[521], t_154);
_ = J.M(M_world.colliders_155, N.push, ref S[522], J.O(L10, J.X(p_151, ref S[523]), J.Z(p_151, ref S[524]), 0.9d, (J.Yn(p_151, ref S[525]) + 7d)));
} } }
_ = J.M(M_world.SCOURTS_67, N.forEach, ref S[526], J.F1((_33, c_155) => { double d_156 = Lib.Hypot(J.Xn(c_155, ref S[527]), J.Zn(c_155, ref S[528]));
double ux_157 = (J.Xn(c_155, ref S[529]) / d_156);
double uz_158 = (J.Zn(c_155, ref S[530]) / d_156);
double ex_159 = (J.Xn(c_155, ref S[531]) - (ux_157 * 11d));
double ez_160 = (J.Zn(c_155, ref S[532]) - (uz_158 * 11d));
double sx_161 = ((-uz_158) * 3.2d);
double sz_162 = (ux_157 * 3.2d);
Val g_163 = J.C(lv_140, (Val)new Three.Group());
{ Arr t49 = (kept275 ??= J.It(J.A((-1d), 1d))); for (int it49 = 0; it49 < t49.n; it49++) { Val s_166 = t49.a[it49];
{ Val p_167 = M_world.P_148((Val)("sun"), (ex_159 + (sx_161 * J.N(s_166))), (ez_160 + (sz_162 * J.N(s_166))), 0d);
Val m_168 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(1.1d, 5d, 1.1d), stone_142);
_ = J.M(J.Get(m_168, N.position, ref S[533]), N.set, ref S[534], J.X(p_167, ref S[535]), (J.Yn(p_167, ref S[536]) + 2.5d), J.Z(p_167, ref S[537]));
_ = J.M(g_163, N.add, ref S[538], m_168);
_ = J.M(M_world.colliders_155, N.push, ref S[539], J.O(L10, J.X(p_167, ref S[540]), J.Z(p_167, ref S[541]), 0.8d, (J.Yn(p_167, ref S[542]) + 5d)));
} } }
Val mid_164 = M_world.P_148((Val)("sun"), ex_159, ez_160, 0d);
Val top_165 = (Val)new Three.Mesh((Val)new Three.BoxGeometry(SCALE_W_23, 0.9d, 1.4d), gold_141);
_ = J.M(J.Get(top_165, N.position, ref S[543]), N.set, ref S[544], J.X(mid_164, ref S[545]), (J.Yn(mid_164, ref S[546]) + 5.2d), J.Z(mid_164, ref S[547]));
_ = J.Set(J.Get(top_165, N.rotation, ref S[549]), N.y, ref S[550], Lib.Atan2((-sz_162), sx_161));
_ = J.M(g_163, N.add, ref S[551], top_165);
return default(Val);
}));
{ double k_169 = 0d;
for (; (k_169 < 40d); k_169++) { { double lx_172 = default(double);
double lz_173 = default(double);
double a_170 = (J.N(J.C(rnd_144)) * 6.283d);
double r_171 = (14d + (J.N(J.C(rnd_144)) * (J.N(R_143) - 20d)));
lx_172 = (Lib.Cos(a_170) * r_171);
lz_173 = (Lib.Sin(a_170) * r_171);
if ((J.T(J.M(M_world.SCOURTS_67, N.some, ref S[552], J.F1((_34, c_177) => (Val)((Lib.Hypot((lx_172 - J.Xn(c_177, ref S[555])), (lz_173 - J.Zn(c_177, ref S[556]))) < 13d))))) || ((Math.Abs(lx_172) < 4d) && (lz_173 > 0d)))) { continue;
}
Val p_174 = M_world.P_148((Val)("sun"), lx_172, lz_173, 0d);
Val g_175 = J.C(lv_140, (Val)new Three.Group());
_ = J.M(J.Get(g_175, N.position, ref S[557]), N.copy, ref S[558], p_174);
double n_176 = (2d + Math.Floor((J.N(J.C(rnd_144)) * 3d)));
{ double j_178 = 0d;
for (; (j_178 < n_176); j_178++) { { Val m_179 = (Val)new Three.Mesh(cr_148, amber_145);
double h_180 = (0.8d + (J.N(J.C(rnd_144)) * 1.6d));
_ = J.M(J.Get(m_179, N.scale, ref S[559]), N.set, ref S[560], 0.5d, h_180, 0.5d);
_ = J.M(J.Get(m_179, N.position, ref S[561]), N.set, ref S[562], ((J.N(J.C(rnd_144)) - 0.5d) * 1.2d), (h_180 * 0.6d), ((J.N(J.C(rnd_144)) - 0.5d) * 1.2d));
_ = J.M(J.Get(m_179, N.rotation, ref S[563]), N.set, ref S[564], ((J.N(J.C(rnd_144)) - 0.5d) * 0.6d), (J.N(J.C(rnd_144)) * 3d), ((J.N(J.C(rnd_144)) - 0.5d) * 0.6d));
_ = J.M(g_175, N.add, ref S[565], m_179);
} } }
_ = J.M(M_world.colliders_155, N.push, ref S[566], J.O(L10, J.X(p_174, ref S[567]), J.Z(p_174, ref S[568]), 0.9d, (J.Yn(p_174, ref S[569]) + 1.5d)));
} } }
return default(Val);
}
public static Val Sun_32_mirrorYaw(Val self, Val court_181, Val st_182) { double th_183 = ((J.N(st_182) * Math.PI) / 4d);
double lx_184 = Lib.Cos(th_183);
double lz_185 = Lib.Sin(th_183);
double wx_186 = ((J.Xn(J.Get(court_181, N.u, ref S[570]), ref S[571]) * lx_184) + (J.Xn(J.Get(court_181, N.v, ref S[572]), ref S[573]) * lz_185));
double wz_187 = ((J.Zn(J.Get(court_181, N.u, ref S[574]), ref S[575]) * lx_184) + (J.Zn(J.Get(court_181, N.v, ref S[576]), ref S[577]) * lz_185));
return (Val)((Lib.Atan2(wx_186, wz_187) + (Math.PI / 2d)));
}
public static Val Sun_32_lights(Val self) { Val st_188() => J.Get(J.Get(J.Get(self, N.G, ref S[578]), N.state, ref S[579]), N.sun, ref S[580]);
return J.M(J.Get(self, N.courts, ref S[581]), N.flatMap, ref S[582], J.F1((_38, c_189) => J.A(J.O(L17, J.Get(c_189, N.src, ref S[583]), 8d, true), (Val)J.O0().Put(N.pos, J.Get(J.Get(c_189, N.lamp, ref S[584]), N.p, ref S[585])).Put(N.radius, 20d).Getter(N.lit, J.F0((self39) => { return (Val)(!!J.T(J.GetK(J.Get(st_188(), N.lamps, ref S[586]), J.Get(c_189, N.k, ref S[587]))));
})))));
}
public static Val Sun_32_lit(Val self) { return J.M(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[588]), N.state, ref S[589]), N.sun, ref S[590]), N.lamps, ref S[591]), N.reduce, ref S[592], J.F2((_41, a_190, c_191) => J.Add(a_190, c_191)), 0d);
}
public static Val Sun_32_lampLook(Val self, Val k_192) { Val l_193 = J.GetK(J.Get(self, N.lamps, ref S[593]), k_192);
Val on_194 = (J.T(out Val t51, J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[594]), N.state, ref S[595]), N.sun, ref S[596]), N.lamps, ref S[597]), k_192)) ? (Val)(!J.T(J.GetK(J.Get(self, N.dark, ref S[598]), k_192))) : t51);
_ = J.M(J.Get(J.Get(J.Get(l_193, N.gem, ref S[599]), N.material, ref S[600]), N.color, ref S[601]), N.setHex, ref S[602], (J.T(on_194) ? 16769136d : 5917242d));
_ = J.M(J.Get(J.Get(l_193, N.glow, ref S[603]), N.scale, ref S[604]), N.setScalar, ref S[605], (J.T(on_194) ? 5d : 0.01d));
return default(Val);
}
public static Val Sun_32_restore(Val self) { { double k_196 = 0d;
for (; (k_196 < 3d); k_196++) { { _ = J.M(self, N.lampLook, ref S[606], k_196);
} } }
Val done_195 = J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[607]), N.state, ref S[608]), N.sun, ref S[609]), N.done, ref S[610]);
_ = J.Set(J.Get(self, N.dome, ref S[614]), N.visible, ref S[615], (J.N(J.M(self, N.lit, ref S[613])) < 3d));
if (J.T(done_195)) { _ = J.M(self, N.freed, ref S[616], true);
}
_ = J.M(J.Get(self, N.gloam, ref S[617]), N.sleepPose, ref S[618]);
return default(Val);
}
public static Val Sun_32_trace(Val self, Val court_197) { Val p_200 = default(Val);
Val dir_201 = default(Val);
Val skip_202 = default(Val);
Val st_198 = J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[619]), N.state, ref S[620]), N.sun, ref S[621]), N.mirrors, ref S[622]), J.Get(court_197, N.k, ref S[623]));
Val d_199 = J.Get(court_197, N.def, ref S[624]);
p_200 = J.M(J.Get(d_199, N.src, ref S[625]), N.slice, ref S[626]);
dir_201 = J.A(1d, 0d);
skip_202 = (Val)((-1d));
Val pts_203 = J.A(J.MN(court_197, N.W, ref S[627], J.A0().AddAll(p_200)));
{ double n_204 = 0d;
for (; (n_204 < 9d); n_204++) { { Val best_205 = default(Val);
double ba_206 = default(double);
best_205 = Val.Null;
ba_206 = 1000000000d;
Val test_207(Val at_212, string kind_213, Val i_214) { Val w_215 = J.A((J.N(J.At(at_212, 0d)) - J.N(J.At(p_200, 0d))), (J.N(J.At(at_212, 1d)) - J.N(J.At(p_200, 1d))));
double along_216 = ((J.N(J.At(w_215, 0d)) * J.N(J.At(dir_201, 0d))) + (J.N(J.At(w_215, 1d)) * J.N(J.At(dir_201, 1d))));
double perp_217 = Math.Abs(((J.N(J.At(w_215, 0d)) * J.N(J.At(dir_201, 1d))) - (J.N(J.At(w_215, 1d)) * J.N(J.At(dir_201, 0d)))));
if ((((along_216 > 0.1d) && (perp_217 < 0.3d)) && (along_216 < ba_206))) { _ = (ba_206 = along_216);
_ = (best_205 = J.O(L18, at_212, kind_213, i_214));
}
return default(Val);
}
_ = J.M(J.Get(d_199, N.mirrors, ref S[628]), N.forEach, ref S[629], J.F2((_46, m_218, i_219) => { if (!J.Eq(i_219, skip_202)) { _ = test_207(J.Get(m_218, N.at, ref S[630]), "m", i_219);
}
return default(Val);
}));
_ = test_207(J.Get(d_199, N.lamp, ref S[631]), "lamp", (Val)((-1d)));
if (!J.T(best_205)) { _ = J.M(pts_203, N.push, ref S[632], J.M(court_197, N.W, ref S[633], J.Add(J.At(p_200, 0d), (Val)((J.N(J.At(dir_201, 0d)) * 7d))), J.Add(J.At(p_200, 1d), (Val)((J.N(J.At(dir_201, 1d)) * 7d)))));
return J.O(L19, pts_203, false);
}
_ = J.M(pts_203, N.push, ref S[634], J.MN(court_197, N.W, ref S[636], J.A0().AddAll(J.Get(best_205, N.at, ref S[635]))));
if (J.Eq(J.Get(best_205, N.kind, ref S[637]), (Val)("lamp"))) { return J.O(L19, pts_203, true);
}
double th_208 = ((J.N(J.GetK(st_198, J.Get(best_205, N.i, ref S[638]))) * Math.PI) / 4d);
Val l_209 = J.A(Lib.Cos(th_208), Lib.Sin(th_208));
double dl_210 = ((J.N(J.At(dir_201, 0d)) * J.N(J.At(l_209, 0d))) + (J.N(J.At(dir_201, 1d)) * J.N(J.At(l_209, 1d))));
Val r_211 = J.A(Lib.Round((((2d * dl_210) * J.N(J.At(l_209, 0d))) - J.N(J.At(dir_201, 0d)))), Lib.Round((((2d * dl_210) * J.N(J.At(l_209, 1d))) - J.N(J.At(dir_201, 1d)))));
if ((J.Eq(J.At(r_211, 0d), (Val)((-J.N(J.At(dir_201, 0d))))) && J.Eq(J.At(r_211, 1d), (Val)((-J.N(J.At(dir_201, 1d))))))) { return J.O(L19, pts_203, false);
}
_ = (dir_201 = r_211);
_ = (p_200 = J.Get(best_205, N.at, ref S[639]));
_ = (skip_202 = J.Get(best_205, N.i, ref S[640]));
} } }
return J.O(L19, pts_203, false);
}
public static Val Sun_32_gust(Val self, Val pl_220, Val f_221) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[641]), N.level, ref S[642]), (Val)("sun"))) { return default(Val);
}
Val best_222 = Val.Null;
double bd_223 = 0.45d;
{ Arr t53 = J.It(J.Get(self, N.courts, ref S[643])); for (int it53 = 0; it53 < t53.n; it53++) { Val c_224 = t53.a[it53];
{ { Arr t54 = J.It(J.Get(c_224, N.mirrors, ref S[644])); for (int it54 = 0; it54 < t54.n; it54++) { Val m_225 = t54.a[it54];
{ double dx_226 = (J.Xn(J.Get(m_225, N.p, ref S[645]), ref S[646]) - J.Xn(J.Get(pl_220, N.pos, ref S[647]), ref S[648]));
double dz_227 = (J.Zn(J.Get(m_225, N.p, ref S[649]), ref S[650]) - J.Zn(J.Get(pl_220, N.pos, ref S[651]), ref S[652]));
double d_228 = Lib.Hypot(dx_226, dz_227);
if (((d_228 > 8d) || (d_228 < 0.3d))) { continue;
}
double dot_229 = ((((dx_226 * J.Xn(f_221, ref S[653])) + (dz_227 * J.Zn(f_221, ref S[654]))) / d_228) - (d_228 * 0.01d));
if ((dot_229 > bd_223)) { _ = (bd_223 = dot_229);
_ = (best_222 = J.A(c_224, m_225));
}
} } }
} } }
if (J.T(best_222)) { Val t55 = best_222;
Val c_230 = J.At(t55, 0d);
Val m_231 = J.At(t55, 1d);
Val st_232 = J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[655]), N.state, ref S[656]), N.sun, ref S[657]), N.mirrors, ref S[658]), J.Get(c_230, N.k, ref S[659]));
_ = J.SetK(st_232, J.Get(m_231, N.i, ref S[660]), (J.N(J.Add(J.GetK(st_232, J.Get(m_231, N.i, ref S[661])), (Val)(1d))) % 4d));
_ = M_audio.sfx_20((Val)("clang"), default(Val));
_ = M_fx.burst_22(J.M(J.M(J.Get(m_231, N.p, ref S[662]), N.clone, ref S[663]), N.setY, ref S[664], (J.Yn(J.Get(m_231, N.p, ref S[665]), ref S[666]) + BEAM_Y_22)), J.O(L5, 10d, 16773312d, 4d, 0.4d, 0.3d));
_ = J.M(J.Get(self, N.G, ref S[667]), N.save, ref S[668]);
}
{ Arr t56 = J.It(J.Get(self, N.crown, ref S[669])); for (int it56 = 0; it56 < t56.n; it56++) { Val c_233 = t56.a[it56];
{ double dx_234 = (J.Xn(J.Get(c_233, N.p, ref S[670]), ref S[671]) - J.Xn(J.Get(pl_220, N.pos, ref S[672]), ref S[673]));
double dz_235 = (J.Zn(J.Get(c_233, N.p, ref S[674]), ref S[675]) - J.Zn(J.Get(pl_220, N.pos, ref S[676]), ref S[677]));
double d_236 = Lib.Hypot(dx_234, dz_235);
if ((((d_236 < 10d) && (d_236 > 0.3d)) && ((((dx_234 * J.Xn(f_221, ref S[680])) + (dz_235 * J.Zn(f_221, ref S[681]))) / d_236) > 0.4d))) { _ = J.Set(c_233, N.aim, ref S[682], 4d);
_ = M_audio.sfx_20((Val)("clang"), default(Val));
}
} } }
return default(Val);
}
public static Val Sun_32_fireAt(Val self, Val pos_237, Val r_238) { bool hit_239 = default(bool);
hit_239 = false;
_ = J.M(J.Get(self, N.lamps, ref S[683]), N.forEach, ref S[684], J.F2((_49, l_240, k_241) => { if ((J.T(J.GetK(J.Get(self, N.dark, ref S[685]), k_241)) && (J.N(J.M(J.Get(l_240, N.top, ref S[688]), N.distanceTo, ref S[689], pos_237)) < J.N(J.Add(r_238, (Val)(1.6d)))))) { _ = J.SetK(J.Get(self, N.dark, ref S[691]), k_241, false);
_ = J.M(self, N.lampLook, ref S[692], k_241);
_ = M_audio.sfx_20((Val)("brazier"), default(Val));
_ = (hit_239 = true);
}
return default(Val);
}));
if (J.T(J.M(J.Get(self, N.gloam, ref S[693]), N.hitBy, ref S[694], pos_237, (J.N(r_238) * 0.3d)))) { _ = (hit_239 = true);
}
return (Val)(hit_239);
}
public static Val Sun_32_waterAt(Val self, Val pos_242, Val r_243) { return J.M(J.Get(self, N.gloam, ref S[695]), N.hitBy, ref S[696], pos_242, (J.N(r_243) * 0.3d));
}
public static Val Sun_32_solidHit(Val self, Val pos_244) { return (J.T(out Val t58, J.Get(J.Get(self, N.gloam, ref S[697]), N.awake, ref S[698])) ? (Val)((J.N(J.M(pos_244, N.distanceTo, ref S[702], J.Get(J.Get(self, N.gloam, ref S[703]), N.pos, ref S[704]))) < 3.4d)) : t58);
}
public static Val Sun_32_targets(Val self, Val consider_245, Val wantFire_246) { if (!J.Eq(J.Get(J.Get(self, N.G, ref S[705]), N.level, ref S[706]), (Val)("sun"))) { return default(Val);
}
if ((J.T(J.Get(J.Get(self, N.gloam, ref S[707]), N.awake, ref S[708])) && (J.N(J.Get(J.Get(self, N.gloam, ref S[711]), N.open, ref S[712])) > 0d))) { _ = J.C(consider_245, J.M(J.Get(J.Get(self, N.gloam, ref S[713]), N.pos, ref S[714]), N.clone, ref S[715]), 0.6d);
}
if (J.T(wantFire_246)) { _ = J.M(J.Get(self, N.lamps, ref S[716]), N.forEach, ref S[717], J.F2((_53, l_247, k_248) => { if (J.T(J.GetK(J.Get(self, N.dark, ref S[718]), k_248))) { _ = J.C(consider_245, J.Get(l_247, N.top, ref S[719]), 0.2d);
}
return default(Val);
}));
}
return default(Val);
}
public static Val Sun_32_pound(Val self, Val p_249, Val r_250) { if ((((J.T(J.Get(J.Get(self, N.gloam, ref S[720]), N.awake, ref S[721])) && (J.N(J.Get(J.Get(self, N.gloam, ref S[724]), N.open, ref S[725])) > 0d)) && (J.N(J.M(p_249, N.distanceTo, ref S[735], J.M(v3_20, N.set, ref S[736], J.X(J.Get(J.Get(self, N.gloam, ref S[737]), N.pos, ref S[738]), ref S[739]), J.Y(p_249, ref S[740]), J.Z(J.Get(J.Get(self, N.gloam, ref S[741]), N.pos, ref S[742]), ref S[743])))) < J.N(J.Add(r_250, (Val)(2d))))) && ((J.Yn(J.Get(J.Get(self, N.gloam, ref S[748]), N.pos, ref S[749]), ref S[750]) - J.Yn(p_249, ref S[751])) < 6d))) { _ = J.M(J.Get(self, N.gloam, ref S[752]), N.hurt, ref S[753], 2d, J.Get(J.Get(self, N.gloam, ref S[754]), N.pos, ref S[755]));
}
return default(Val);
}
public static Val Sun_32_interact(Val self, Val pl_251) { Val G_252 = default(Val);
Val st_253 = default(Val);
string X_254 = default(string);
G_252 = J.Get(self, N.G, ref S[756]);
if (!J.Eq(J.Get(G_252, N.level, ref S[757]), (Val)("sun"))) { return Val.Null;
}
st_253 = J.Get(J.Get(G_252, N.state, ref S[758]), N.sun, ref S[759]);
X_254 = "<span class=\"btn x\">X</span> ";
Val say_255(string t_256, Val act_257) => J.O(L20, (X_254 + t_256), act_257);
if ((J.Gn(self, N.giveT, ref S[761]) > 0d)) { return Val.Null;
}
if (((J.T(J.Get(st_253, N.done, ref S[762])) && !J.T(J.Get(st_253, N.given, ref S[763]))) && (J.N(J.M(J.Get(J.Get(self, N.heart, ref S[767]), N.pos, ref S[768]), N.distanceTo, ref S[769], pl_251)) < 5d))) { return say_255("Give the sun its light", J.F0((_57) => J.M(self, N.give, ref S[770])));
}
if (((J.T(J.Get(st_253, N.done, ref S[771])) && !J.T(J.Get(J.Get(G_252, N.state, ref S[772]), N.sunEnd, ref S[773]))) && (J.N(J.M(J.Get(J.Get(self, N.orrin, ref S[777]), N.pos, ref S[778]), N.distanceTo, ref S[779], pl_251)) < 3d))) { return say_255("Talk to Orrin", J.F0((_58) => J.M(J.Get(G_252, N.ui, ref S[780]), N.say, ref S[781], "Orrin, the wayfarer", (J.T(J.Get(st_253, N.given, ref S[782])) ? J.A("Whenever you're ready.") : J.A("The sun can't light itself. It's been held too tightly for too long, so it needs somebody to start it off.", "The heart's just over there. Take as long as you need. I would.")))));
}
if ((J.T(J.Get(st_253, N.done, ref S[783])) && (J.N(J.M(J.Get(J.Get(self, N.keeper, ref S[787]), N.pos, ref S[788]), N.distanceTo, ref S[789], pl_251)) < 3d))) { return say_255((J.T(J.Get(st_253, N.given, ref S[790])) ? "Talk to the lamp-trimmer" : "Talk to the keeper"), J.F0((_59) => J.M(J.Get(G_252, N.ui, ref S[791]), N.say, ref S[792], "The keeper of the sun", (J.T(J.Get(st_253, N.given, ref S[793])) ? J.At(KEEPER_AFTER_33, J.Set(self, N.kSaid, ref S[795], (((J.NN(out Val t59, J.Get(self, N.kSaid, ref S[794])) ? J.N(t59) : (-1d)) + 1d) % J.Len(KEEPER_AFTER_33)))) : J.A("You've got so much light in you. You could keep it safe. You could be really careful with it.", "I was so careful, and look what I did.")))));
}
if ((((!J.T(J.Get(st_253, N.done, ref S[796])) && J.Eq(J.M(self, N.lit, ref S[797]), (Val)(3d))) && !J.T(J.Get(J.Get(self, N.gloam, ref S[798]), N.awake, ref S[799]))) && (J.N(J.M(J.Get(J.Get(self, N.amber, ref S[803]), N.position, ref S[804]), N.distanceTo, ref S[805], pl_251)) < 4d))) { return say_255("Touch the amber", J.F0((_60) => J.M(J.Get(G_252, N.ui, ref S[806]), N.hint, ref S[807], "Orrin is asleep inside. Something above the core is watching you.", 5d)));
}
return Val.Null;
}
public static Val Sun_32_get_active(Val self) { return (J.T(J.Get(J.Get(self, N.gloam, ref S[808]), N.awake, ref S[809])) ? J.Get(self, N.gloam, ref S[810]) : Val.Null);
}
public static Val Sun_32_update(Val self, Val dt_258) { Val G_259 = default(Val);
Val st_260 = default(Val);
G_259 = J.Get(self, N.G, ref S[811]);
_ = J.Set(self, N.t, ref S[813], J.Add(J.Get(self, N.t, ref S[812]), dt_258));
if (!J.Eq(J.Get(G_259, N.level, ref S[814]), (Val)("sun"))) { { Arr t60 = J.It(J.Get(self, N.courts, ref S[815])); for (int it60 = 0; it60 < t60.n; it60++) { Val c_262 = t60.a[it60];
{ _ = J.M(J.Get(c_262, N.beams, ref S[816]), N.forEach, ref S[817], J.F1((_63, b_263) => J.Set(b_263, N.visible, ref S[818], false)));
} } }
return default(Val);
}
st_260 = J.Get(J.Get(G_259, N.state, ref S[819]), N.sun, ref S[820]);
if (J.Is1(out Val t61, J.Get(self, N.orrin, ref S[821])) && J.NN(out Val t62, J.Get(t61, N.update, ref S[822]))) { _ = J.CS(t62, t61, dt_258, G_259); }
{ Arr t63 = J.It(J.Get(self, N.courts, ref S[823])); for (int it63 = 0; it63 < t63.n; it63++) { Val c_264 = t63.a[it63];
{ Val tr_265 = default(Val);
_ = J.M(J.Get(c_264, N.mirrors, ref S[824]), N.forEach, ref S[825], J.F1((_64, m_266) => { double want_267 = J.N(J.M(self, N.mirrorYaw, ref S[826], c_264, J.GetK(J.GetK(J.Get(st_260, N.mirrors, ref S[827]), J.Get(c_264, N.k, ref S[828])), J.Get(m_266, N.i, ref S[829]))));
double d_268 = (want_267 - J.Gn(m_266, N.ang, ref S[830]));
_ = (d_268 = Lib.Atan2(Lib.Sin(d_268), Lib.Cos(d_268)));
_ = J.Set(m_266, N.ang, ref S[832], (J.Gn(m_266, N.ang, ref S[831]) + (d_268 * Lib.Min(1d, (J.N(dt_258) * 8d)))));
_ = J.Set(J.Get(J.Get(m_266, N.piv, ref S[836]), N.rotation, ref S[837]), N.y, ref S[838], J.Get(m_266, N.ang, ref S[835]));
return default(Val);
}));
tr_265 = J.M(self, N.trace, ref S[839], c_264);
_ = J.M(J.Get(c_264, N.beams, ref S[840]), N.forEach, ref S[841], J.F2((_65, b_269, i_270) => { if ((J.N(i_270) < (J.Len(J.Get(tr_265, N.pts, ref S[843])) - 1d))) { _ = setBeam_29(b_269, J.M(J.M(v3_20, N.copy, ref S[844], J.GetK(J.Get(tr_265, N.pts, ref S[845]), i_270)), N.setY, ref S[846], (J.Yn(J.GetK(J.Get(tr_265, N.pts, ref S[847]), i_270), ref S[848]) + BEAM_Y_22)), J.M(J.M(J.GetK(J.Get(tr_265, N.pts, ref S[849]), J.Add(i_270, (Val)(1d))), N.clone, ref S[850]), N.setY, ref S[851], (J.Yn(J.GetK(J.Get(tr_265, N.pts, ref S[852]), J.Add(i_270, (Val)(1d))), ref S[853]) + BEAM_Y_22)));
} else { _ = J.Set(b_269, N.visible, ref S[854], false);
}
return default(Val);
}));
if ((J.T(J.Get(tr_265, N.lit, ref S[855])) && !J.T(J.GetK(J.Get(st_260, N.lamps, ref S[856]), J.Get(c_264, N.k, ref S[857]))))) { _ = J.SetK(J.Get(st_260, N.lamps, ref S[860]), J.Get(c_264, N.k, ref S[859]), 1d);
_ = J.M(self, N.lampLook, ref S[861], J.Get(c_264, N.k, ref S[862]));
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_input.rumble_8(0.7d, 0.6d, 400d);
_ = M_fx.burst_22(J.Get(J.Get(c_264, N.lamp, ref S[863]), N.top, ref S[864]), J.O(L5, 80d, 16765024d, 8d, 1.2d, 0.6d));
Val n_271 = J.M(self, N.lit, ref S[865]);
_ = J.M(J.Get(G_259, N.ui, ref S[866]), N.banner, ref S[867], "a sun lamp burns", string.Concat(J.S(n_271), " of 3"), (J.Eq(n_271, (Val)(3d)) ? "The shroud over the core is falling" : "The core is still dark"));
_ = J.M(J.Get(G_259, N.ui, ref S[868]), N.objective, ref S[869], (J.Eq(n_271, (Val)(3d)) ? "Climb to the core and free Orrin" : string.Concat("Light the three sun lamps &nbsp; ", J.S(n_271), " / 3")), 12d);
if (J.Eq(n_271, (Val)(3d))) { _ = J.Set(J.Get(self, N.dome, ref S[871]), N.visible, ref S[872], false);
_ = M_audio.sfx_20((Val)("thunder"), default(Val));
_ = J.M(G_259, N.shake, ref S[873], 0.5d);
}
_ = J.M(G_259, N.save, ref S[874]);
}
if ((Lib.Random() < (J.N(dt_258) * 4d))) { { Arr t67 = J.It(J.Get(G_259, N.gloomlings, ref S[875])); for (int it67 = 0; it67 < t67.n; it67++) { Val g_272 = t67.a[it67];
{ if ((J.T(J.Get(g_272, N.dead, ref S[876])) || !J.Eq(J.Get(g_272, N.isle, ref S[877]), (Val)("sun")))) { continue;
}
{ double i_273 = 0d;
for (; (i_273 < (J.Len(J.Get(tr_265, N.pts, ref S[879])) - 1d)); i_273++) { { Val a_274 = J.At(J.Get(tr_265, N.pts, ref S[880]), i_273);
Val b_275 = J.At(J.Get(tr_265, N.pts, ref S[881]), (i_273 + 1d));
double dx_276 = (J.Xn(b_275, ref S[882]) - J.Xn(a_274, ref S[883]));
double dz_277 = (J.Zn(b_275, ref S[884]) - J.Zn(a_274, ref S[885]));
double L_278 = (J.T(out double t68, ((dx_276 * dx_276) + (dz_277 * dz_277))) ? t68 : 1d);
double t_279 = Lib.Max(0d, Lib.Min(1d, ((((J.Xn(J.Get(g_272, N.pos, ref S[886]), ref S[887]) - J.Xn(a_274, ref S[888])) * dx_276) + ((J.Zn(J.Get(g_272, N.pos, ref S[889]), ref S[890]) - J.Zn(a_274, ref S[891])) * dz_277)) / L_278)));
if ((Lib.Hypot(((J.Xn(J.Get(g_272, N.pos, ref S[898]), ref S[899]) - J.Xn(a_274, ref S[900])) - (dx_276 * t_279)), ((J.Zn(J.Get(g_272, N.pos, ref S[901]), ref S[902]) - J.Zn(a_274, ref S[903])) - (dz_277 * t_279))) < 1.1d)) { _ = J.M(g_272, N.damage, ref S[904], 1d, J.M(J.M(J.Get(g_272, N.pos, ref S[905]), N.clone, ref S[906]), N.sub, ref S[907], J.M(v3_20, N.set, ref S[908], dx_276, 0d, dz_277)), G_259, 4d, true);
break;
}
} } }
} } }
}
} } }
_ = J.M(J.Get(self, N.crown, ref S[909]), N.forEach, ref S[910], J.F2((_66, c_280, k_281) => { Val on_282 = (J.T(out Val t69, (J.T(out Val t70, J.GetK(J.Get(st_260, N.lamps, ref S[911]), k_281)) ? (Val)(!J.T(J.GetK(J.Get(self, N.dark, ref S[912]), k_281))) : t70)) ? (Val)(!J.T(J.Get(st_260, N.done, ref S[913]))) : t69);
_ = J.Set(c_280, N.aim, ref S[915], Lib.Max(0d, (J.N(J.Get(c_280, N.aim, ref S[914])) - J.N(dt_258))));
if (J.T(on_282)) { _ = setBeam_29(J.Get(c_280, N.inBeam, ref S[916]), J.Get(J.GetK(J.Get(self, N.lamps, ref S[917]), k_281), N.top, ref S[918]), J.Get(c_280, N.top, ref S[919]));
} else { _ = J.Set(J.Get(c_280, N.inBeam, ref S[921]), N.visible, ref S[922], false);
}
Val gl_283 = J.Get(self, N.gloam, ref S[923]);
Val tgt_284 = ((J.T(J.Get(gl_283, N.awake, ref S[924])) && (J.N(J.Get(c_280, N.aim, ref S[926])) > 0d)) ? J.Get(gl_283, N.pos, ref S[927]) : J.M(v3_20, N.set, ref S[928], ((J.Xn(J.Get(self, N.core, ref S[929]), ref S[930]) * 2d) - J.Xn(J.Get(J.GetK(J.Get(self, N.lamps, ref S[931]), k_281), N.top, ref S[932]), ref S[933])), (J.Yn(J.Get(c_280, N.top, ref S[934]), ref S[935]) + 1d), ((J.Zn(J.Get(self, N.core, ref S[936]), ref S[937]) * 2d) - J.Zn(J.Get(J.GetK(J.Get(self, N.lamps, ref S[938]), k_281), N.top, ref S[939]), ref S[940]))));
_ = J.M(J.Get(c_280, N.piv, ref S[941]), N.lookAt, ref S[942], tgt_284);
if (((J.T(on_282) && (J.N(J.Get(c_280, N.aim, ref S[944])) > 0d)) && J.T(J.Get(gl_283, N.awake, ref S[945])))) { _ = setBeam_29(J.Get(c_280, N.outBeam, ref S[946]), J.Get(c_280, N.top, ref S[947]), J.Get(gl_283, N.pos, ref S[948]));
if (((J.N(J.Get(gl_283, N.open, ref S[950])) <= 0d) && J.T(J.Get(J.Get(gl_283, N.shroud, ref S[951]), N.visible, ref S[952])))) { _ = J.M(gl_283, N.expose, ref S[953]);
}
} else { _ = J.Set(J.Get(c_280, N.outBeam, ref S[955]), N.visible, ref S[956], false);
}
return default(Val);
}));
_ = J.M(J.Get(self, N.gloam, ref S[957]), N.update, ref S[958], dt_258);
_ = J.Set(J.Tmp(out Val t73, J.Get(J.Get(self, N.amber, ref S[959]), N.rotation, ref S[960])), N.y, ref S[962], (J.Yn(t73, ref S[961]) + (J.N(dt_258) * 0.3d)));
if (!J.T(J.Get(st_260, N.done, ref S[963]))) { _ = J.Set(J.Get(J.Get(self, N.amber, ref S[967]), N.material, ref S[968]), N.opacity, ref S[969], (0.45d + (Lib.Sin((J.N(J.Get(self, N.t, ref S[966])) * 2d)) * 0.05d)));
}
Val ks_261 = J.Get(J.Get(self, N.keeper, ref S[970]), N.model, ref S[971]);
_ = J.M(J.Get(self, N.keeper, ref S[972]), N.update, ref S[973], dt_258, G_259);
_ = J.Set(ks_261, N.visible, ref S[975], !!J.T(J.Get(st_260, N.done, ref S[974])));
_ = J.Set(J.Get(J.Get(self, N.orrin, ref S[980]), N.model, ref S[981]), N.visible, ref S[982], !J.T(J.Get(J.Get(G_259, N.state, ref S[978]), N.sunEnd, ref S[979])));
if ((((((((J.T(J.Get(st_260, N.done, ref S[983])) && !J.T(J.Get(st_260, N.given, ref S[984]))) && !(J.Gn(self, N.sayT, ref S[986]) > 0d)) && !J.T(J.Get(self, N.said, ref S[987]))) && !(J.Gn(self, N.giveT, ref S[989]) > 0d)) && !J.T(J.Get(G_259, N.camView, ref S[990]))) && !J.T(J.M(J.Get(G_259, N.ui, ref S[991]), N.dialogueActive, ref S[992]))) && (Lib.Hypot((J.Xn(J.Get(J.Get(G_259, N.player, ref S[1003]), N.pos, ref S[1004]), ref S[1005]) - J.Xn(J.Get(self, N.core, ref S[1006]), ref S[1007])), (J.Zn(J.Get(J.Get(G_259, N.player, ref S[1008]), N.pos, ref S[1009]), ref S[1010]) - J.Zn(J.Get(self, N.core, ref S[1011]), ref S[1012]))) < 14d))) { _ = J.Set(self, N.sayT, ref S[1013], 0.5d);
}
if ((((J.Gn(self, N.sayT, ref S[1015]) > 0d) && !J.T(J.M(J.Get(G_259, N.ui, ref S[1016]), N.dialogueActive, ref S[1017]))) && (J.Set(self, N.sayT, ref S[1021], (J.Gn(self, N.sayT, ref S[1020]) - J.N(dt_258))) <= 0d))) { if (J.T(J.Get(st_260, N.given, ref S[1022]))) { _ = J.M(J.Get(G_259, N.story, ref S[1023]), N.scene, ref S[1024], M_story.GIVEN_20, J.F0((_67) => (J.NN(out Val t76, J.Get(G_259, N.onSunRekindled, ref S[1025])) ? J.CS(t76, G_259) : default(Val))));
} else { _ = J.Set(self, N.said, ref S[1026], true);
_ = J.M(J.Get(G_259, N.story, ref S[1027]), N.scene, ref S[1028], M_story.FREED_19, J.F0((_68) => { _ = J.M(J.Get(G_259, N.ui, ref S[1029]), N.objective, ref S[1030], "Give the sun its light", 16d);
return default(Val);
}));
}
}
if ((J.Gn(self, N.giveT, ref S[1032]) > 0d)) { _ = J.Set(self, N.giveT, ref S[1034], (J.Gn(self, N.giveT, ref S[1033]) - J.N(dt_258)));
_ = J.Set(J.Get(G_259, N.player, ref S[1036]), N.frozen, ref S[1037], true);
Val a_285 = J.Get(J.Get(G_259, N.player, ref S[1038]), N.pos, ref S[1039]);
Val h_286 = J.Get(J.Get(self, N.heart, ref S[1040]), N.pos, ref S[1041]);
_ = J.Set(J.Get(G_259, N.player, ref S[1047]), N.yaw, ref S[1048], Lib.Atan2((J.Xn(h_286, ref S[1043]) - J.Xn(a_285, ref S[1044])), (J.Zn(h_286, ref S[1045]) - J.Zn(a_285, ref S[1046]))));
{ double i_287 = 0d;
for (; (i_287 < 3d); i_287++) { { double d_288 = (1.1d + (Lib.Random() * 0.5d));
double q_289 = (Lib.Random() * 6.283d);
Val p_290 = J.M(v3_20, N.set, ref S[1049], (J.Xn(a_285, ref S[1050]) + (Lib.Cos(q_289) * 0.7d)), ((J.Yn(a_285, ref S[1051]) + 0.6d) + (Lib.Random() * 1.4d)), (J.Zn(a_285, ref S[1052]) + (Lib.Sin(q_289) * 0.7d)));
_ = M_fx.spawn_19(p_290, J.O(L21, ((J.Xn(h_286, ref S[1053]) - J.Xn(p_290, ref S[1054])) / d_288), (((J.Yn(h_286, ref S[1055]) + 5d) - J.Yn(p_290, ref S[1056])) / d_288), ((J.Zn(h_286, ref S[1057]) - J.Zn(p_290, ref S[1058])) / d_288)), J.O(L22, ((Lib.Random() < 0.5d) ? 16769162d : 16756800d), d_288, 0.5d));
} } }
if ((Math.Floor((J.Gn(self, N.giveT, ref S[1059]) * 4d)) != Math.Floor((J.N(J.Add(J.Get(self, N.giveT, ref S[1060]), dt_258)) * 4d)))) { _ = M_audio.sfx_20((Val)("spark"), default(Val));
}
if ((J.Gn(self, N.giveT, ref S[1062]) <= 0d)) { _ = J.Set(J.Get(G_259, N.player, ref S[1064]), N.frozen, ref S[1065], false);
_ = J.M(self, N.given, ref S[1066]);
}
}
if (((J.T(J.Get(st_260, N.given, ref S[1067])) && (J.Gn(self, N.sayT, ref S[1069]) > 0d)) && !J.T(J.Get(J.Get(G_259, N.story, ref S[1070]), N.playing, ref S[1071])))) { Val a_291 = J.Get(J.Get(G_259, N.player, ref S[1072]), N.pos, ref S[1073]);
Val h_292 = J.Get(J.Get(self, N.heart, ref S[1074]), N.pos, ref S[1075]);
double k_293 = (5.5d - J.Gn(self, N.sayT, ref S[1076]));
double dx_294 = (J.Xn(a_291, ref S[1077]) - J.Xn(h_292, ref S[1078]));
double dz_295 = (J.Zn(a_291, ref S[1079]) - J.Zn(h_292, ref S[1080]));
double l_296 = (J.T(out double t80, Lib.Hypot(dx_294, dz_295)) ? t80 : 1d);
_ = J.Set(self, N.view, ref S[1081], true);
_ = J.Set(G_259, N.camView, ref S[1088], J.O(L23, (Val)new Three.Vector3(((J.Xn(a_291, ref S[1082]) + ((dx_294 / l_296) * (5d + k_293))) + ((dz_295 / l_296) * 3d)), ((J.Yn(a_291, ref S[1083]) + 2d) + (k_293 * 0.7d)), ((J.Zn(a_291, ref S[1084]) + ((dz_295 / l_296) * (5d + k_293))) - ((dx_294 / l_296) * 3d))), (Val)new Three.Vector3(J.X(h_292, ref S[1085]), (J.Yn(h_292, ref S[1086]) + 4d), J.Z(h_292, ref S[1087]))));
} else if (J.T(J.Get(self, N.view, ref S[1089]))) { _ = J.Set(self, N.view, ref S[1090], false);
if (!J.T(J.Get(J.Get(G_259, N.story, ref S[1091]), N.playing, ref S[1092]))) { _ = J.Set(G_259, N.camView, ref S[1093], Val.Null);
}
}

if ((J.Gn(self, N.burnT, ref S[1095]) > 0d)) { _ = J.Set(self, N.burnT, ref S[1097], (J.Gn(self, N.burnT, ref S[1096]) - J.N(dt_258)));
if ((Lib.Random() < (J.N(dt_258) * 30d))) { _ = M_fx.spawn_19(J.M(v3_20, N.set, ref S[1098], (J.Xn(J.Get(self, N.core, ref S[1099]), ref S[1100]) + ((Lib.Random() - 0.5d) * 30d)), (J.Yn(J.Get(self, N.core, ref S[1101]), ref S[1102]) + (Lib.Random() * 3d)), (J.Zn(J.Get(self, N.core, ref S[1103]), ref S[1104]) + ((Lib.Random() - 0.5d) * 30d))), J.O(L21, 0d, 4d, 0d), J.O(L22, 16765024d, 1.4d, 0.6d));
}
}
return default(Val);
}
public static Val Sun_32_rekindle(Val self) { Val G_297 = J.Get(self, N.G, ref S[1105]);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(G_297, N.shake, ref S[1106], 0.6d);
_ = M_input.rumble_8(0.8d, 0.8d, 700d);
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.core, ref S[1107]), N.clone, ref S[1108]), N.setY, ref S[1109], (J.Yn(J.Get(self, N.core, ref S[1110]), ref S[1111]) + 4d)), J.O(L24, 120d, 9071312d, 9d, 1.6d, 0.7d, 3d));
_ = M_fx.burst_22(J.M(J.M(J.Get(self, N.core, ref S[1112]), N.clone, ref S[1113]), N.setY, ref S[1114], (J.Yn(J.Get(self, N.core, ref S[1115]), ref S[1116]) + 2d)), J.O(L5, 90d, 16756800d, 7d, 1.4d, 0.6d));
_ = J.M(self, N.freed, ref S[1117], true);
_ = J.M(G_297, N.save, ref S[1118]);
_ = J.M(J.Get(G_297, N.ui, ref S[1119]), N.banner, ref S[1120], "the shroud is gone", "There was a person inside all along", "");
_ = J.M(J.Get(G_297, N.ui, ref S[1121]), N.objective, ref S[1122], "Go and see who it is", 6d);
_ = J.Set(self, N.sayT, ref S[1123], 3d);
return default(Val);
}
public static Val Sun_32_give(Val self) { Val G_298 = J.Get(self, N.G, ref S[1124]);
if (((J.Gn(self, N.giveT, ref S[1126]) > 0d) || J.T(J.Get(J.Get(J.Get(G_298, N.state, ref S[1127]), N.sun, ref S[1128]), N.given, ref S[1129])))) { return default(Val);
}
_ = J.Set(self, N.giveT, ref S[1130], 5d);
_ = J.Set(J.Get(G_298, N.player, ref S[1132]), N.frozen, ref S[1133], true);
_ = M_audio.sfx_20((Val)("combo"), default(Val));
_ = M_input.rumble_8(0.4d, 0.8d, 900d);
_ = J.M(J.Get(G_298, N.player, ref S[1134]), N.oneShot, ref S[1135], "Cheer", 3d);
return default(Val);
}
public static Val Sun_32_given(Val self) { Val G_299 = J.Get(self, N.G, ref S[1136]);
Val s_300 = J.Get(G_299, N.state, ref S[1137]);
if (J.T(J.Get(J.Get(s_300, N.sun, ref S[1138]), N.given, ref S[1139]))) { return default(Val);
}
_ = J.Set(J.Get(s_300, N.sun, ref S[1141]), N.given, ref S[1142], 1d);
_ = M_audio.sfx_20((Val)("heart"), default(Val));
_ = M_audio.sfx_20((Val)("fanfare"), default(Val));
_ = J.M(G_299, N.shake, ref S[1143], 0.9d);
_ = M_input.rumble_8(1d, 1d, 900d);
_ = J.M(J.Get(G_299, N.ui, ref S[1144]), N.flash, ref S[1145], 1d, "#fff3d0");
_ = J.Set(self, N.burnT, ref S[1146], 12d);
_ = M_fx.burst_22(J.M(J.M(J.Get(J.Get(self, N.heart, ref S[1147]), N.pos, ref S[1148]), N.clone, ref S[1149]), N.setY, ref S[1150], (J.Yn(J.Get(self, N.core, ref S[1151]), ref S[1152]) + 4d)), J.O(L24, 220d, 16769184d, 14d, 2d, 0.8d, 6d));
_ = J.M(self, N.freed, ref S[1153], false);
_ = J.Set(s_300, N.maxHp, ref S[1155], (J.Gn(s_300, N.maxHp, ref S[1154]) + 1d));
_ = J.Set(J.Get(G_299, N.player, ref S[1158]), N.maxHp, ref S[1159], J.Get(s_300, N.maxHp, ref S[1157]));
_ = J.Set(J.Get(G_299, N.player, ref S[1162]), N.hp, ref S[1163], J.Get(s_300, N.maxHp, ref S[1161]));
_ = J.M(G_299, N.addMotes, ref S[1164], 100d);
_ = J.M(G_299, N.save, ref S[1165]);
_ = J.M(J.Get(G_299, N.ui, ref S[1166]), N.banner, ref S[1167], "morning", "The sun burns again", "You gave it all back");
_ = J.M(J.Get(G_299, N.ui, ref S[1168]), N.objective, ref S[1169], "Morning", 5d);
_ = J.Set(self, N.sayT, ref S[1170], 5.5d);
return default(Val);
}
public static Val Sun_32_freed(Val self, Val quiet_301) { _ = J.Set(J.Get(self, N.amber, ref S[1172]), N.visible, ref S[1173], false);
_ = J.Set(J.Get(self, N.dome, ref S[1175]), N.visible, ref S[1176], false);
if ((J.T(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1177]), N.state, ref S[1178]), N.sun, ref S[1179]), N.given, ref S[1180])) || J.T(J.Get(J.Get(J.Get(self, N.G, ref S[1181]), N.state, ref S[1182]), N.sunEnd, ref S[1183])))) { _ = J.Set(J.Get(self, N.heart, ref S[1185]), N.awake, ref S[1186], true);
_ = J.Set(J.Get(self, N.heart, ref S[1188]), N.wave, ref S[1189], 90d);
}
if (J.Is1(out Val t89, J.Get(self, N.heart, ref S[1190])) && J.NN(out Val t90, J.Get(t89, N.setProgress, ref S[1191]))) { _ = J.CS(t90, t89, 3d); }
_ = J.M(J.Get(self, N.crown, ref S[1192]), N.forEach, ref S[1193], J.F1((_73, c_302) => { _ = J.Set(J.Get(c_302, N.inBeam, ref S[1195]), N.visible, ref S[1196], false);
_ = J.Set(J.Get(c_302, N.outBeam, ref S[1198]), N.visible, ref S[1199], false);
return default(Val);
}));
if (!J.T(quiet_301)) { if (J.Is1(out Val t93, J.Get(J.Get(self, N.G, ref S[1200]), N.player, ref S[1201])) && J.NN(out Val t94, J.Get(t93, N.play, ref S[1202]))) { _ = J.CS(t94, t93, "Cheer", 0.2d, true, 1d); }
}
return default(Val);
}
public static Val mulberry_24(double seed_34) { return Lib.Quick_dice(seed_34);
}
public static Val beamMesh_28(Val scene_35) { Val m_36 = (Val)new Three.Mesh(beamGeo_27, beamMat_26);
Val halo_37 = (Val)new Three.Mesh(beamGeo_27, (Val)new Three.MeshBasicMaterial(J.O(L2, 16751152d, true, 0.25d, Three.AdditiveBlending, false)));
_ = J.M(J.Get(halo_37, N.scale, ref S[1203]), N.set, ref S[1204], 3d, 3d, 1d);
_ = J.M(m_36, N.add, ref S[1205], halo_37);
_ = J.Set(J.Get(m_36, N.userData, ref S[1207]), N.level, ref S[1208], "sun");
_ = J.Set(m_36, N.visible, ref S[1209], false);
_ = J.M(scene_35, N.add, ref S[1210], m_36);
return m_36;
}
public static Val setBeam_29(Val m_38, Val a_39, Val b_40) { _ = J.Set(m_38, N.visible, ref S[1211], true);
_ = J.M(J.Get(m_38, N.position, ref S[1212]), N.copy, ref S[1213], a_39);
double d_41 = J.N(J.M(a_39, N.distanceTo, ref S[1214], b_40));
_ = J.M(J.Get(m_38, N.scale, ref S[1215]), N.set, ref S[1216], 1d, 1d, Lib.Max(0.01d, d_41));
_ = J.M(m_38, N.lookAt, ref S[1217], b_40);
return default(Val);
}
public static Val G_music_31(Val G_73) { _ = J.M(G_73, N.shake, ref S[1218], 0.5d);
_ = M_input.rumble_8(1d, 0.8d, 600d);
return default(Val);
}
}
}
