// Written by unity/tools/translate from src/bell.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_bell {
static readonly Site[] S = new Site[111];
static readonly Lit L0 = new Lit(N.key, N.isle, N.home, N.level, N.world, N.@short, N.title, N.where, N.tagline, N.mission, N.hint, N.stone, N.prize);
static readonly Lit L1 = new Lit(N.name, N.desc, N.color);
static readonly Lit L2 = new Lit(N.color, N.flatShading);
static readonly Lit L3 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L4 = new Lit(N.color, N.emissive, N.transparent, N.opacity);
static readonly Lit L5 = new Lit(N.x, N.z, N.r, N.top, N.bottom, N.solid);
static readonly Lit L6 = new Lit(N.p, N.m, N.plat);
static readonly Lit L7 = new Lit(N.n, N.color, N.speed, N.life, N.size);
public static double F1_7;
public static double F2_8;
public static double TOP_9;
public static double STEPS_10;
public static readonly Cls Bell_11 = new Cls("Bell");
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; F1_7 = default(double); F2_8 = default(double); TOP_9 = default(double); STEPS_10 = default(double); }
public static void Init() { if (begun) return; begun = true;
M_dungeon.Init();
M_world.Init();
M_shaders.Init();
M_audio.Init();
M_fx.Init();
Main();
}
static Val Main() { Val self = default(Val);
F1_7 = 8d;
F2_8 = 12d;
TOP_9 = 23d;
STEPS_10 = 7d;
Bell_11.Setup((Val)M_dungeon.Dungeon_16);
Bell_11.ctor = (Fn)J.F1(Bell_11_ctor).o;
Bell_11.Method(N.tick, J.F1(Bell_11_tick));
Bell_11.Method(N.prize, J.F0(Bell_11_prize));
return default(Val);
}
public static Val Bell_11_ctor(Val self, Val G_12) { Val C_13 = default(Val);
double y0_14 = default(double);
Val dir_15 = default(Val);
Val side_16 = default(Val);
_ = M_dungeon.Dungeon_16_ctor(self, G_12, J.O(L0, "bell", "bbell", "bub", "bub", "bub", "Diving Bell", "The Diving Bell", "east of Bubblemere", "Ride, sail, hold", "Reach the top of the Diving Bell", "The coral stair stands only while a bubble rests in its cradle.", 4881024d, J.O(L1, "The Bubble Ward", "A fall costs no heart, once every 20 seconds", 10152191d)));
C_13 = J.Get(self, N.C, ref S[0]);
y0_14 = J.Gn(self, N.y0, ref S[1]);
dir_15 = J.Get(self, N.dir, ref S[2]);
side_16 = J.Get(self, N.side, ref S[3]);
Val B_17 = J.Get(G_12, N.bub, ref S[4]);
Val at_18(double a_28, double b_29, double y_30) => J.M(J.M(J.M(J.M(C_13, N.clone, ref S[5]), N.addScaledVector, ref S[6], dir_15, a_28), N.addScaledVector, ref S[7], side_16, b_29), N.setY, ref S[8], (y0_14 + y_30));
_ = J.Set(self, N.f1, ref S[9], at_18(0d, (-5d), F1_7));
_ = J.M(self, N.floor, ref S[10], J.Get(self, N.f1, ref S[11]), J.Y(J.Get(self, N.f1, ref S[12]), ref S[13]), 3.2d, 10152191d);
_ = J.Set(self, N.f2, ref S[14], at_18(0d, 9.5d, F2_8));
_ = J.M(self, N.floor, ref S[15], J.Get(self, N.f2, ref S[16]), J.Y(J.Get(self, N.f2, ref S[17]), ref S[18]), 3.4d, 10152191d);
Val K_19 = J.Set(self, N.K, ref S[19], at_18((-7d), 4d, 0d));
Val T_20 = J.Set(self, N.T, ref S[20], at_18((-7d), 4d, TOP_9));
_ = J.M(self, N.floor, ref S[21], T_20, J.Y(T_20, ref S[22]), 2.8d, 10152191d);
_ = J.M(self, N.beam, ref S[23], T_20, 10152191d);
_ = J.M(self, N.makeChest, ref S[24], J.M(J.M(T_20, N.clone, ref S[25]), N.addScaledVector, ref S[26], side_16, (-1d)), 2771536d, 10152191d);
Val colM_21 = M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, 13662858d, true)));
Val col_22 = J.M(self, N.lv, ref S[27], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.1d, 1.4d, TOP_9, 8d), colM_21));
_ = J.M(J.M(J.Get(col_22, N.position, ref S[28]), N.copy, ref S[29], K_19), N.setY, ref S[30], ((y0_14 + (TOP_9 / 2d)) - 0.6d));
_ = J.M(M_world.colliders_155, N.push, ref S[31], J.O(L3, J.X(K_19, ref S[32]), J.Z(K_19, ref S[33]), 1.25d, ((y0_14 + TOP_9) - 0.6d)));
double toF2_23 = Lib.Atan2((J.Zn(J.Get(self, N.f2, ref S[34]), ref S[35]) - J.Zn(K_19, ref S[36])), (J.Xn(J.Get(self, N.f2, ref S[37]), ref S[38]) - J.Xn(K_19, ref S[39])));
_ = J.Set(self, N.stepM, ref S[40], (Val)new Three.MeshLambertMaterial(J.O(L4, 16754880d, 3805216d, true, 0.25d)));
_ = J.Set(self, N.steps, ref S[41], J.A());
{ double k_31 = 0d;
for (; (k_31 < STEPS_10); k_31++) { { double a_32 = (toF2_23 - (k_31 * 0.7d));
Val p_33 = J.M(J.M(K_19, N.clone, ref S[42]), N.add, ref S[43], (Val)new Three.Vector3((Lib.Cos(a_32) * 4.2d), 0d, (Lib.Sin(a_32) * 4.2d)));
_ = J.Set(p_33, N.y, ref S[44], ((y0_14 + F2_8) + (1.4d * (k_31 + 1d))));
Val m_34 = J.M(self, N.lv, ref S[45], (Val)new Three.Mesh((Val)new Three.CylinderGeometry(1.45d, 1.05d, 0.4d, 12d), J.Get(self, N.stepM, ref S[46])));
_ = J.M(J.M(J.Get(m_34, N.position, ref S[47]), N.copy, ref S[48], p_33), N.setY, ref S[49], (J.Yn(p_33, ref S[50]) - 0.2d));
Val plat_35 = J.O(L5, J.X(p_33, ref S[51]), J.Z(p_33, ref S[52]), 1.4d, J.Y(p_33, ref S[53]), (J.Yn(p_33, ref S[54]) - 0.4d), false);
_ = J.M(J.Get(G_12, N.platforms, ref S[55]), N.push, ref S[56], plat_35);
_ = J.M(J.Get(self, N.steps, ref S[57]), N.push, ref S[58], J.O(L6, p_33, m_34, plat_35));
} } }
_ = J.Set(self, N.cradle, ref S[59], at_18(3.4d, 11.5d, (F2_8 + 2.5d)));
Val ring_24 = J.M(self, N.lv, ref S[60], (Val)new Three.Mesh((Val)new Three.TorusGeometry(1.3d, 0.18d, 6d, 16d), colM_21));
_ = J.M(J.Get(ring_24, N.position, ref S[61]), N.copy, ref S[62], J.Get(self, N.cradle, ref S[63]));
_ = J.Set(J.Get(ring_24, N.rotation, ref S[65]), N.x, ref S[66], (Math.PI / 2d));
_ = J.Set(self, N.cradleGlow, ref S[67], ring_24);
Val w0_25 = J.M(B_17, N.addWell, ref S[68], at_18((-4.4d), (-5d), 0d), (F1_7 + 1.2d));
Val w1_26 = J.M(B_17, N.addWell, ref S[69], at_18(0d, (-3.2d), F1_7), ((F2_8 - F1_7) + 1.4d));
Val w2_27 = J.M(B_17, N.addWell, ref S[70], at_18(0.4d, 9.5d, F2_8), 2.5d);
_ = J.Set(self, N.w, ref S[71], J.A(w0_25, w1_26, w2_27));
_ = J.Set(self, N.held, ref S[72], Val.Null);
return default(Val);
}
public static Val Bell_11_tick(Val self, Val dt_36) { Val G_37 = J.Get(self, N.G, ref S[73]);
Val B_38 = J.Get(G_37, N.bub, ref S[74]);
if (!J.T(B_38)) { return default(Val);
}
if ((J.T(J.Get(self, N.held, ref S[75])) && !J.T(J.M(J.Get(B_38, N.bubbles, ref S[76]), N.includes, ref S[77], J.Get(self, N.held, ref S[78]))))) { _ = J.Set(self, N.held, ref S[79], Val.Null);
_ = M_audio.sfx_20((Val)("pop"), default(Val));
}
if (!J.T(J.Get(self, N.held, ref S[80]))) { { Arr t2 = J.It(J.Get(B_38, N.bubbles, ref S[81])); for (int it2 = 0; it2 < t2.n; it2++) { Val b_40 = t2.a[it2];
{ if ((J.N(J.M(J.Get(b_40, N.pos, ref S[85]), N.distanceTo, ref S[86], J.Get(self, N.cradle, ref S[87]))) < 1.6d)) { _ = J.Set(self, N.held, ref S[88], b_40);
_ = J.Set(b_40, N.held, ref S[91], J.M(J.Get(self, N.cradle, ref S[89]), N.clone, ref S[90]));
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = M_fx.burst_22(J.Get(self, N.cradle, ref S[92]), J.O(L7, 30d, 16754880d, 4d, 0.6d, 0.4d));
_ = J.M(G_37, N.hintOnce, ref S[93], "bell-cradle", "The cradle holds the bubble: the coral stair stands.", 6d);
break;
}
} } }
}
bool on_39 = !!J.T(J.Get(self, N.held, ref S[94]));
{ Arr t3 = J.It(J.Get(self, N.steps, ref S[95])); for (int it3 = 0; it3 < t3.n; it3++) { Val s_41 = t3.a[it3];
{ _ = J.Set(J.Get(s_41, N.plat, ref S[97]), N.solid, ref S[98], on_39);
} } }
_ = J.Set(J.Tmp(out Val t5, J.Get(self, N.stepM, ref S[99])), N.opacity, ref S[103], J.Add(J.Get(t5, N.opacity, ref S[100]), (Val)((((on_39 ? 1d : 0.25d) - J.N(J.Get(J.Get(self, N.stepM, ref S[101]), N.opacity, ref S[102]))) * Lib.Min(1d, (J.N(dt_36) * 6d))))));
_ = J.Set(J.Get(self, N.stepM, ref S[109]), N.transparent, ref S[110], (J.N(J.Get(J.Get(self, N.stepM, ref S[107]), N.opacity, ref S[108])) < 0.99d));
return default(Val);
}
public static Val Bell_11_prize(Val self) { return default(Val);
}
}
}
