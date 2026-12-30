// Written by unity/tools/translate from src/dawn.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_dawn {
static readonly Site[] S = new Site[1420];
static readonly Lit L0 = new Lit(N.sable, N.moss, N.nell, N.wren, N.bram, N.agnes);
static readonly Lit L1 = new Lit(N.moss, N.nell, N.wren, N.bram, N.agnes, N.tully, N.hesper, N.dot, N.marl, N.cobb, N.hob);
static readonly Lit L2 = new Lit(N.vertexColors);
static readonly Lit L3 = new Lit(N.reach, N.drop, N.all, N.dive, N.yard, N.morn);
static readonly Lit L4 = new Lit(N.id, N.shore, N.c, N.yaw, N.dir);
static readonly Lit L5 = new Lit(N.t, N.at);
static readonly Lit L6 = new Lit(N.t, N.at, N.lv);
static readonly Lit L7 = new Lit(N.pos, N.at, N.fov);
static readonly Lit L8 = new Lit(N.t, N.level, N.name, N.place, N.then);
static readonly Lit L9 = new Lit(N.label, N.act);
static readonly Lit L10 = new Lit(N.n, N.color, N.speed, N.life, N.size);
static readonly Lit L11 = new Lit(N.x, N.y, N.z);
static readonly Lit L12 = new Lit(N.color, N.life, N.size);
static readonly Lit L13 = new Lit(N.gate, N.fire);
static readonly Lit L14 = new Lit(N.p, N.k);
static readonly Lit L15 = new Lit(N.color);
static readonly Lit L16 = new Lit(N.x, N.z, N.r, N.top);
static readonly Lit L17 = new Lit(N.html, N.act);
public static Val v_27;
public static Val ASK_28;
public static Val AGAIN_29;
public static Val NO_30;
public static Val DOCK_31;
public static Val DREAM_32;
public static Val NIGHT_33;
public static readonly Cls Dawn_34 = new Cls("Dawn");
static Arr kept60;
static Arr kept61;
static Arr kept62;
static Arr kept63;
static Arr kept64;
static Arr kept65;
static Arr kept66;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; v_27 = default(Val); ASK_28 = default(Val); AGAIN_29 = default(Val); NO_30 = default(Val); DOCK_31 = default(Val); DREAM_32 = default(Val); NIGHT_33 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
M_shaders.Init();
M_fx.Init();
M_audio.Init();
M_input.Init();
M_beasts.Init();
M_levels.Init();
M_kin.Init();
M_reach.Init();
M_fleet.Init();
M_drop.Init();
M_allhands.Init();
M_dive.Init();
M_yard.Init();
M_morning.Init();
Main();
}
static Val Main() { Val self = default(Val);
v_27 = (Val)new Three.Vector3();
ASK_28 = J.A(J.A("lark", "Don't get up. I've only come to talk. I made tea."), J.A("lark", "I could take that last piece off you. I can't take Ember. I tried, and it hurt.", "So I'm asking. Isn't that what you wanted, little one?", "I can do one island. I've worked it all out. Warm, forever, and everybody you like can come. Sable's there already.", "I can't do all of them. I tried. A little girl died.", "Just say yes. You must be so tired."));
AGAIN_29 = J.A(J.A("lark", "It isn't real yet. It could be.", "Your tea's going cold."));
NO_30 = J.A(J.A("ember", "No!"), J.A("lark", "No. I didn't think so."), J.A("ember", "And I'm not little. I'm medium."), J.A("lark", "Then I'll have to come and get you. I'm sorry. I really am.", "Drink the tea, at least. It's cold out there."));
DOCK_31 = J.A(J.A("juniper", "I'm not coming with you.", "I gave it to her. I gave it all to her, and I thought I was being kind.", "I've never asked anybody for anything. I just show up and hand things over.", "So I'm going to stay here and ask. It's going to be horrible."), J.A("juniper", "Here. Put this inside your coat. It's the first one she ever wrote.", "Somebody should read it to her. The right somebody."), J.A("orrin", "So. We get her pieces and put them back in the shell. That's the whole plan.", "I had a longer one, but it was mostly screaming."));
DREAM_32 = J.O(L0, J.A("Sit down, sit down. I've made", "Isn't it lovely? I was just saying", "You don't have to go anywhere. You can just"), J.A("What an evening. I haven't seen a gloomling since", "I was going to go home, but then I"), J.A("Listen to that. You can hear the", "I had a tune in my head, and now it's"), J.A("The lake's full. I think. I haven't been to", "Have some soup. It's still"), J.A("I'm not even scared. I can't remember what I was"), J.A("We should have a dance. We should always have a", "Fitch was here a minute ago. He was"));
NIGHT_33 = J.O(L1, J.A("Eleven lights in a jar. It isn't much, but I've always thought eleven was a good number."), J.A("I brought the small bells. I couldn't carry the big one. I did try."), J.A("That's my good barrel. I've got nineteen more like it. You never know."), J.A("I don't care for boats. Or bridges. I walked here with my eyes shut.", "I'm not staying long. I'm staying till it's done."), J.A("We left every fire in Highwick burning. Every single one. Fitch is sitting up with them."), J.A("There are forty boats tied up under your island. We ran out of things to tie them to."), J.A("I left the Far Lamp lit. I turned it round to face up."), J.A("I'm supposed to be in bed."), J.A("The hares came as well. Nobody asked them. They just came."), J.A("Nice stove, isn't it? It came all the way across the bridge on that cart. So did I, mostly."), J.A("Go on. We'll keep it warm."));
Dawn_34.Setup(default(Val));
Dawn_34.ctor = (Fn)J.F1(Dawn_34_ctor).o;
Dawn_34.Method(N.mooring, J.F2(Dawn_34_mooring));
Dawn_34.Getter(N.on, J.F0(Dawn_34_get_on));
Dawn_34.Getter(N.night, J.F0(Dawn_34_get_night));
Dawn_34.Getter(N.hush, J.F0(Dawn_34_get_hush));
Dawn_34.Method(N.set, J.F0(Dawn_34_set));
Dawn_34.Method(N.to, J.F1(Dawn_34_to));
Dawn_34.Getter(N.belfry, J.F0(Dawn_34_get_belfry));
Dawn_34.Getter(N.still, J.F0(Dawn_34_get_still));
Dawn_34.Method(N.part, J.F0(Dawn_34_part));
Dawn_34.Method(N.spawnAt, J.F0(Dawn_34_spawnAt));
Dawn_34.Method(N.fainted, J.F0(Dawn_34_fainted));
Dawn_34.Method(N.cast, J.F1(Dawn_34_cast));
Dawn_34.Method(N.next, J.F0(Dawn_34_next));
Dawn_34.Method(N.via, J.F1(Dawn_34_via));
Dawn_34.Method(N.um, J.F1(Dawn_34_um));
Dawn_34.Method(N.arrive, J.F1(Dawn_34_arrive));
Dawn_34.Method(N.begin, J.F1(Dawn_34_begin));
Dawn_34.Method(N.ashore, J.F0(Dawn_34_ashore));
Dawn_34.Method(N.wreck, J.F0(Dawn_34_wreck));
Dawn_34.Method(N.unwreck, J.F0(Dawn_34_unwreck));
Dawn_34.Method(N.move, J.F4(Dawn_34_move));
Dawn_34.Method(N.tripStep, J.F1(Dawn_34_tripStep));
Dawn_34.Method(N.face, J.F2(Dawn_34_face));
Dawn_34.Method(N.person, J.F4(Dawn_34_person));
Dawn_34.Method(N.away, J.F1(Dawn_34_away));
Dawn_34.Getter(N.orr, J.F0(Dawn_34_get_orr));
Dawn_34.Getter(N.lark, J.F0(Dawn_34_get_lark));
Dawn_34.Getter(N.june, J.F0(Dawn_34_get_june));
Dawn_34.Method(N.borrow, J.F0(Dawn_34_borrow));
Dawn_34.Method(N.lend, J.F0(Dawn_34_lend));
Dawn_34.Method(N.who, J.F1(Dawn_34_who));
Dawn_34.Method(N.table, J.F0(Dawn_34_table));
Dawn_34.Method(N.offer, J.F0(Dawn_34_offer));
Dawn_34.Method(N.back, J.F0(Dawn_34_back));
Dawn_34.Method(N.ask, J.F0(Dawn_34_ask));
Dawn_34.Method(N.offerStep, J.F1(Dawn_34_offerStep));
Dawn_34.Method(N.hold, J.F0(Dawn_34_hold));
Dawn_34.Method(N.dream, J.F0(Dawn_34_dream));
Dawn_34.Method(N.gate, J.F0(Dawn_34_gate));
Dawn_34.Method(N.isles, J.F0(Dawn_34_isles));
Dawn_34.Method(N.dreamStep, J.F1(Dawn_34_dreamStep));
Dawn_34.Method(N.wakeUp, J.F0(Dawn_34_wakeUp));
Dawn_34.Method(N.home, J.F0(Dawn_34_home));
Dawn_34.Method(N.spots0, J.F0(Dawn_34_spots0));
Dawn_34.Method(N.stage, J.F1(Dawn_34_stage));
Dawn_34.Method(N.box, J.F0(Dawn_34_box));
Dawn_34.Method(N.stove, J.F1(Dawn_34_stove));
Dawn_34.Method(N.setNight, J.F0(Dawn_34_setNight));
Dawn_34.Method(N.many, J.F0(Dawn_34_many));
Dawn_34.Method(N.unset, J.F0(Dawn_34_unset));
Dawn_34.Method(N.unset2, J.F0(Dawn_34_unset2));
Dawn_34.Method(N.each, J.F1(Dawn_34_each));
Dawn_34.Method(N.fireAt, J.F2(Dawn_34_fireAt));
Dawn_34.Method(N.waterAt, J.F2(Dawn_34_waterAt));
Dawn_34.Method(N.gust, J.F2(Dawn_34_gust));
Dawn_34.Method(N.pound, J.F2(Dawn_34_pound));
Dawn_34.Method(N.solidHit, J.F1(Dawn_34_solidHit));
Dawn_34.Method(N.targets, J.F3(Dawn_34_targets));
Dawn_34.Method(N.terraHere, J.F1(Dawn_34_terraHere));
Dawn_34.Method(N.interact, J.F1(Dawn_34_interact));
Dawn_34.Method(N.dock, J.F0(Dawn_34_dock));
Dawn_34.Method(N.update, J.F1(Dawn_34_update));
Dawn_34.Method(N.restore, J.F0(Dawn_34_restore));
return default(Val);
}
public static Val Dawn_34_ctor(Val self, Val G_35) { _ = J.Set(self, N.G, ref S[0], G_35);
Val s_36 = J.Get(G_35, N.state, ref S[1]);
_ = J.Set(self, N.S, ref S[4], J.Set(s_36, N.dawn, ref S[3], (Val)J.O0().Put(N.at, 0d).Spread((J.T(out Val t1, J.Get(s_36, N.dawn, ref S[2])) ? t1 : (Val)J.O0()))));
if (J.T(J.Get(s_36, N.sunEnd, ref S[5]))) { _ = J.Set(J.Get(self, N.S, ref S[7]), N.at, ref S[8], 11d);
}
_ = J.Set(self, N.mode, ref S[9], Val.Null);
_ = J.Set(self, N.t, ref S[10], 0d);
_ = J.Set(self, N.phase, ref S[11], Val.Null);
_ = J.Set(self, N.said, ref S[12], (Val)J.O0());
_ = J.Set(self, N.sable, ref S[13], false);
_ = J.Set(self, N.orrin, ref S[14], false);
Val V_37 = J.Get(G_35, N.voyage, ref S[15]);
_ = J.Set(J.Get(V_37, N.moors, ref S[19]), N.cnight, ref S[20], J.M(self, N.mooring, ref S[17], J.M(M_world.P_147((Val)("home"), (-96d), 40d, 0d), N.setY, ref S[18], 15d)));
_ = J.Set(J.Get(V_37, N.moors, ref S[26]), N.cgulf, ref S[27], J.M(self, N.mooring, ref S[22], (Val)new Three.Vector3(J.X(M_world.SHELL_65, ref S[23]), (J.Yn(M_world.SHELL_65, ref S[24]) + 3d), (J.Zn(M_world.SHELL_65, ref S[25]) + 1500d)), 0d));
_ = J.Set(J.Get(V_37, N.moors, ref S[33]), N.cwreck, ref S[34], J.M(self, N.mooring, ref S[29], (Val)new Three.Vector3((J.Xn(M_world.SHELL_65, ref S[30]) + 33d), (J.Yn(M_world.SHELL_65, ref S[31]) + 3d), (J.Zn(M_world.SHELL_65, ref S[32]) + 37d)), 2.4d));
_ = J.Set(self, N.lit, ref S[35], (Val)new Three.MeshLambertMaterial(J.O(L2, true)));
_ = J.Set(self, N.clay, ref S[36], M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L2, true))));
_ = J.Set(self, N.fleet, ref S[37], J.New((Val)M_fleet.Fleet_19, G_35));
_ = J.Set(self, N.reach, ref S[38], J.New((Val)M_reach.Reach_21, G_35, self));
_ = J.Set(self, N.drop, ref S[39], J.New((Val)M_drop.Drop_13, G_35, self));
_ = J.Set(self, N.all, ref S[40], J.New((Val)M_allhands.AllHands_31, G_35, self));
_ = J.Set(self, N.dive, ref S[41], J.New((Val)M_dive.Dive_26, G_35, self));
_ = J.Set(self, N.yard, ref S[42], J.New((Val)M_yard.Yard_26, G_35, self));
_ = J.Set(self, N.morn, ref S[43], J.New((Val)M_morning.Morning_25, G_35, self));
_ = J.Set(self, N.parts, ref S[50], J.O(L3, J.Get(self, N.reach, ref S[44]), J.Get(self, N.drop, ref S[45]), J.Get(self, N.all, ref S[46]), J.Get(self, N.dive, ref S[47]), J.Get(self, N.yard, ref S[48]), J.Get(self, N.morn, ref S[49])));
_ = J.M(self, N.table, ref S[51]);
if (J.T(J.Get(self, N.on, ref S[52]))) { _ = J.M(self, N.set, ref S[53]);
}
return default(Val);
}
public static Val Dawn_34_mooring(Val self, Val c_38, Val p2_1) { Val yaw_39 = J.Def(p2_1) ? p2_1 : (Val)(0d);
Val d_40 = (Val)new Three.Vector3(Lib.Cos(J.N(yaw_39)), 0d, (-Lib.Sin(J.N(yaw_39))));
return J.O(L4, "dawn", J.M(J.M(c_38, N.clone, ref S[54]), N.addScaledVector, ref S[55], d_40, 3.2d), J.M(c_38, N.clone, ref S[56]), yaw_39, J.M(d_40, N.negate, ref S[57]));
}
public static Val Dawn_34_get_on(Val self) { Val G_41 = J.Get(self, N.G, ref S[58]);
return (Val)(((!!J.T((J.NN(out Val t7, J.Get(G_41, N.loss, ref S[59])) ? J.M(t7, N.gone, ref S[60]) : default(Val))) && !!J.T(J.Get(J.Get(G_41, N.state, ref S[61]), N.heart12, ref S[62]))) && (J.N(J.Get(J.Get(self, N.S, ref S[65]), N.at, ref S[66])) < 11d)));
}
public static Val Dawn_34_get_night(Val self) { return (J.T(out Val t8, J.Get(self, N.on, ref S[67])) ? (Val)((J.N(J.Get(J.Get(self, N.S, ref S[70]), N.at, ref S[71])) >= 1d)) : t8);
}
public static Val Dawn_34_get_hush(Val self) { return (J.T(out Val t9, (J.T(out Val t10, J.Get(self, N.on, ref S[72])) ? (Val)(!J.Eq(J.Get(self, N.phase, ref S[73]), (Val)("giant"))) : t10)) ? (Val)(!J.Eq(J.Get(self, N.phase, ref S[74]), (Val)("all"))) : t9);
}
public static Val Dawn_34_set(Val self) { Val s_42 = J.Get(J.Get(J.Get(self, N.G, ref S[75]), N.state, ref S[76]), N.story, ref S[77]);
if ((J.N(J.Get(s_42, N.told, ref S[79])) < 3d)) { _ = J.Set(s_42, N.told, ref S[80], 3d);
}
return default(Val);
}
public static Val Dawn_34_to(Val self, Val k_43) { if (J.Lt(J.Get(J.Get(self, N.S, ref S[83]), N.at, ref S[84]), k_43)) { _ = J.Set(J.Get(self, N.S, ref S[86]), N.at, ref S[87], k_43);
_ = J.M(J.Get(self, N.G, ref S[88]), N.save, ref S[89]);
}
return default(Val);
}
public static Val Dawn_34_get_belfry(Val self) { return (((J.Eq(J.Get(self, N.phase, ref S[90]), (Val)("all")) && J.Eq(J.Get(J.Get(self, N.all, ref S[91]), N.mode, ref S[92]), (Val)("play"))) && (J.Gn(J.Get(self, N.all, ref S[93]), N.r, ref S[94]) == 3d)) ? J.Get(J.Get(self, N.all, ref S[95]), N.belfry, ref S[96]) : (J.Eq(J.Get(self, N.phase, ref S[97]), (Val)("dive")) ? J.Get(J.Get(self, N.dive, ref S[98]), N.belfry, ref S[99]) : Val.Null));
}
public static Val Dawn_34_get_still(Val self) { return (Val)((!!J.T(J.Get(self, N.trip, ref S[100])) || (!!J.T(J.Get(self, N.phase, ref S[101])) && !!J.T((J.NN(out Val t13, J.M(self, N.part, ref S[102])) ? J.Get(t13, N.still, ref S[103]) : default(Val))))));
}
public static Val Dawn_34_part(Val self) { return J.GetK(J.Get(self, N.parts, ref S[104]), J.Get(self, N.phase, ref S[105]));
}
public static Val Dawn_34_spawnAt(Val self) { return Val.Null;
}
public static Val Dawn_34_fainted(Val self) { Val G_44 = J.Get(self, N.G, ref S[106]);
if ((!J.T(J.Get(self, N.on, ref S[107])) || !J.T(J.Get(self, N.phase, ref S[108])))) { return (Val)(false);
}
_ = J.Set(self, N.faints, ref S[110], ((J.T(out double t14, J.Gn(self, N.faints, ref S[109])) ? t14 : 0d) + 1d));
if (J.Eq(J.Get(self, N.phase, ref S[111]), (Val)("giant"))) { Val c_45 = J.Get(J.Get(G_44, N.giant, ref S[112]), N.c, ref S[113]);
_ = J.M(J.Get(G_44, N.player, ref S[114]), N.teleport, ref S[115], (Val)new Three.Vector3(J.X(c_45, ref S[116]), J.Add(J.M(J.Get(G_44, N.giant, ref S[117]), N.floor, ref S[118], J.X(c_45, ref S[119]), (J.Zn(c_45, ref S[120]) + 20d)), (Val)(0.2d)), (J.Zn(c_45, ref S[121]) + 20d)), Math.PI);
_ = J.M(J.Get(G_44, N.giant, ref S[122]), N.start, ref S[123]);
_ = J.M(G_44, N.snapCamera, ref S[124]);
if (((J.Gn(self, N.faints, ref S[125]) % 3d) == 0d)) { _ = J.Set(J.Get(G_44, N.player, ref S[131]), N.maxHp, ref S[132], Lib.Max(J.Gn(J.Get(G_44, N.player, ref S[127]), N.maxHp, ref S[128]), J.Gn(J.Get(G_44, N.state, ref S[129]), N.maxHp, ref S[130])));
_ = J.M(J.Get(G_44, N.ui, ref S[133]), N.call, ref S[134], "Orrin", "Have an apple. I keep one in my boot.", 3d);
}
return (Val)(true);
}
return (Val)(!!J.T((J.NN(out Val t16, J.M(self, N.part, ref S[135])) ? J.M(t16, N.again, ref S[136]) : default(Val))));
}
public static Val Dawn_34_cast(Val self, Val kind_46) { return (Val)((!!J.T(J.Get(self, N.phase, ref S[137])) && !!J.T((J.NN(out Val t18, J.M(self, N.part, ref S[138])) && J.NN(out Val t19, J.Get(t18, N.cast, ref S[139])) ? J.CS(t19, t18, kind_46) : default(Val)))));
}
public static Val Dawn_34_next(Val self) { Val G_47 = J.Get(self, N.G, ref S[140]);
Val S_48 = J.Get(self, N.S, ref S[141]);
if (!J.T(J.Get(self, N.on, ref S[142]))) { return Val.Null;
}
Val ship_49 = J.O(L5, "Sail home to Lantern Rest", J.Get(J.Get(J.Get(G_47, N.voyage, ref S[143]), N.ship, ref S[144]), N.position, ref S[145]));
if (J.Eq(J.Get(self, N.phase, ref S[146]), (Val)("giant"))) { return J.M(J.Get(G_47, N.giant, ref S[147]), N.next, ref S[148]);
}
if (J.T(J.Get(self, N.phase, ref S[149]))) { return (J.T(out Val t20, (J.Is1(out Val t21, J.M(self, N.part, ref S[150])) && J.NN(out Val t22, J.Get(t21, N.next, ref S[151])) ? J.CS(t22, t21) : default(Val))) ? t20 : J.O(L5, "Get the sun back", Val.Null));
}
if (J.Eq(J.Get(S_48, N.at, ref S[152]), (Val)(0d))) { return ship_49;
}
if (!J.Eq(J.Get(G_47, N.level, ref S[153]), (Val)("home"))) { return ship_49;
}
if (J.Eq(J.Get(S_48, N.at, ref S[154]), (Val)(1d))) { return J.O(L6, "Find Juniper on the dock", J.Get(J.Get(J.Get(G_47, N.loss, ref S[155]), N.june, ref S[156]), N.pos, ref S[157]), "home");
}
return J.O(L6, "Take the helm, and sail into the sun", J.M(J.Get(G_47, N.voyage, ref S[158]), N.helmPos, ref S[159]), "home");
}
public static Val Dawn_34_via(Val self, Val w_50) { Val G_51 = default(Val);
Val go_53 = default(Val);
G_51 = J.Get(self, N.G, ref S[160]);
Val S_52 = J.Get(self, N.S, ref S[161]);
if ((!J.T(J.Get(self, N.on, ref S[162])) || J.T(J.Get(w_50, N.own, ref S[163])))) { return w_50;
}
if ((J.Eq(J.Get(w_50, N.id, ref S[164]), (Val)("wisp")) && J.Eq(J.Get(S_52, N.at, ref S[165]), (Val)(0d)))) { return (Val)J.O0().Spread(w_50).Put(N.own, 1d).Put(N.berth, "cnight");
}
if ((!J.Eq(J.Get(w_50, N.id, ref S[166]), (Val)("sun")) || (J.N(J.Get(S_52, N.at, ref S[168])) < 2d))) { return w_50;
}
go_53 = (Val)J.O0().Spread(w_50).Put(N.own, 1d).Put(N.home, "shell").Put(N.name, "The Sun").Put(N.berth, "cgulf");
if (((J.Eq(J.Get(S_52, N.at, ref S[169]), (Val)(2d)) && !J.T(J.Get(J.Get(self, N.said, ref S[170]), N.um, ref S[171]))) && !J.T(J.Get(G_51, N.simmed, ref S[172])))) { _ = J.Set(J.Get(self, N.said, ref S[174]), N.um, ref S[175], 1d);
_ = J.M(self, N.um, ref S[176], J.F0((_16) => J.M(J.Get(G_51, N.voyage, ref S[177]), N.sail, ref S[178], go_53)));
return Val.Null;
}
return go_53;
}
public static Val Dawn_34_um(Val self, Val done_54) { Val G_55 = default(Val);
G_55 = J.Get(self, N.G, ref S[179]);
Val J_56 = J.Get(J.Get(J.Get(G_55, N.loss, ref S[180]), N.june, ref S[181]), N.pos, ref S[182]);
Val c_57 = (J.T(out Val t24, J.Get(self, N.crate, ref S[183])) ? t24 : (Val)J.Set(self, N.crate, ref S[185], J.M(self, N.box, ref S[184])));
Val p_58 = J.Get(J.Get(self, N.spots, ref S[186]), N.crate, ref S[187]);
_ = J.M(J.Get(c_57, N.position, ref S[188]), N.copy, ref S[189], p_58);
_ = J.Set(c_57, N.visible, ref S[190], true);
_ = J.Set(J.Tmp(out Val t25, J.M(J_56, N.copy, ref S[191], p_58)), N.y, ref S[193], (J.Yn(t25, ref S[192]) + 0.62d));
_ = J.Set(J.Get(J.Get(G_55, N.loss, ref S[196]), N.june, ref S[197]), N.watch, ref S[198], false);
_ = J.Set(J.Get(J.Get(G_55, N.loss, ref S[204]), N.june, ref S[205]), N.yaw, ref S[206], J.M(self, N.face, ref S[201], p_58, J.Get(J.Get(self, N.spots, ref S[202]), N.fire, ref S[203])));
Val f_59 = J.M(J.M(J.M(J.M(J.M(v_27, N.copy, ref S[207], J.Get(J.Get(self, N.spots, ref S[208]), N.fire, ref S[209])), N.sub, ref S[210], p_58), N.setY, ref S[211], 0d), N.normalize, ref S[212]), N.clone, ref S[213]);
Val e_60 = J.M(J.M(J.M(p_58, N.clone, ref S[214]), N.addScaledVector, ref S[215], f_59, 4.9d), N.add, ref S[216], (Val)new Three.Vector3((J.Zn(f_59, ref S[217]) * 1.8d), 1.7d, ((-J.Xn(f_59, ref S[218])) * 1.8d)));
_ = J.M(J.Get(G_55, N.ui, ref S[219]), N.showHud, ref S[220], false);
_ = J.Set(J.Get(G_55, N.player, ref S[222]), N.frozen, ref S[223], true);
_ = J.Set(self, N.mode, ref S[224], "um");
_ = J.Set(G_55, N.camView, ref S[228], J.O(L7, e_60, J.M(J.M(p_58, N.clone, ref S[225]), N.setY, ref S[226], (J.Yn(p_58, ref S[227]) + 1.7d)), 42d));
{ Arr t29 = J.Walk(J.Get(self, N.crowd, ref S[229])); for (int it29 = 0; it29 < t29.n; it29++) { string id_61 = J.S(t29.a[it29]);
{ Val a_62 = J.GetK(J.Get(self, N.crowd, ref S[230]), id_61);
_ = J.Set(a_62, N.watch, ref S[231], false);
_ = J.Set(a_62, N.yaw, ref S[234], J.M(self, N.face, ref S[232], J.Get(a_62, N.pos, ref S[233]), p_58));
} } }
_ = J.M(J.Get(G_55, N.ui, ref S[235]), N.say, ref S[236], "Juniper", J.A("Um."), J.F0((_18) => { _ = J.Set(self, N.mode, ref S[237], Val.Null);
_ = J.Set(G_55, N.camView, ref S[238], Val.Null);
_ = J.Set(J.Get(G_55, N.player, ref S[240]), N.frozen, ref S[241], false);
_ = J.M(J.Get(G_55, N.ui, ref S[242]), N.showHud, ref S[243], true);
_ = J.C(done_54);
return default(Val);
}));
return default(Val);
}
public static Val Dawn_34_arrive(Val self, Val w_63) { Val G_64 = J.Get(self, N.G, ref S[244]);
if (J.Eq(J.Get(w_63, N.berth, ref S[245]), (Val)("cnight"))) { _ = J.Set(J.Get(G_64, N.state, ref S[247]), N.checkpoint, ref S[248], "home");
_ = J.M(self, N.offer, ref S[249]);
return default(Val);
}
_ = J.Set(J.Get(G_64, N.state, ref S[251]), N.checkpoint, ref S[252], "home");
_ = J.M(self, N.begin, ref S[253], Lib.Min(7d, Lib.Max(2d, J.N(J.Get(J.Get(self, N.S, ref S[254]), N.at, ref S[255])))));
return default(Val);
}
public static Val Dawn_34_begin(Val self, Val k_65) { Val G_66 = J.Get(self, N.G, ref S[256]);
_ = J.M(self, N.to, ref S[257], k_65);
if (J.T(J.Get(self, N.phase, ref S[258]))) { if (J.NN(out Val t33, J.M(self, N.part, ref S[259])) && J.NN(out Val t34, J.Get(t33, N.stop, ref S[260]))) { _ = J.CS(t34, t33); }
}
_ = J.Set(self, N.mode, ref S[261], Val.Null);
_ = J.Set(self, N.said, ref S[262], (Val)J.O0());
Val pl_67 = J.Get(G_66, N.player, ref S[263]);
_ = J.Set(pl_67, N.frozen, ref S[264], false);
_ = J.Set(G_66, N.camView, ref S[265], Val.Null);
if (((J.N(k_65) >= 3d) && (J.N(k_65) <= 7d))) { _ = J.M(self, N.wreck, ref S[266]);
}
_ = J.Set(self, N.orrin, ref S[267], ((J.N(k_65) >= 2d) && (J.N(k_65) < 11d)));
_ = J.M(self, N.unset, ref S[268]);
if (J.Eq(k_65, (Val)(2d))) { _ = J.Set(self, N.phase, ref S[269], "reach");
_ = J.M(J.Get(self, N.reach, ref S[270]), N.start, ref S[271]);
} else if (J.Eq(k_65, (Val)(3d))) { _ = J.Set(self, N.phase, ref S[272], "giant");
_ = J.M(self, N.ashore, ref S[273]);
} else if (J.Eq(k_65, (Val)(4d))) { _ = J.Set(self, N.phase, ref S[274], "drop");
_ = J.M(J.Get(self, N.drop, ref S[275]), N.start, ref S[276]);
} else if ((J.Eq(k_65, (Val)(5d)) || J.Eq(k_65, (Val)(6d)))) { _ = J.Set(self, N.phase, ref S[277], "all");
_ = J.M(J.Get(self, N.all, ref S[278]), N.start, ref S[279], k_65);
} else if (J.Eq(k_65, (Val)(7d))) { _ = J.Set(self, N.phase, ref S[280], "dive");
_ = J.M(J.Get(self, N.dive, ref S[281]), N.start, ref S[282]);
} else if ((J.Eq(k_65, (Val)(8d)) || J.Eq(k_65, (Val)(9d)))) { _ = J.Set(self, N.phase, ref S[283], "yard");
_ = J.M(J.Get(self, N.yard, ref S[284]), N.start, ref S[285], k_65);
} else if (J.Eq(k_65, (Val)(10d))) { _ = J.Set(self, N.phase, ref S[286], "morn");
_ = J.M(J.Get(self, N.morn, ref S[287]), N.start, ref S[288]);
}






return default(Val);
}
public static Val Dawn_34_ashore(Val self) { Val G_68 = J.Get(self, N.G, ref S[289]);
Val c_69 = J.Get(J.Get(G_68, N.giant, ref S[290]), N.c, ref S[291]);
Val y_70 = J.M(J.Get(G_68, N.giant, ref S[292]), N.floor, ref S[293], J.X(c_69, ref S[294]), (J.Zn(c_69, ref S[295]) + 26d));
_ = J.M(J.Get(G_68, N.player, ref S[296]), N.teleport, ref S[297], (Val)new Three.Vector3(J.X(c_69, ref S[298]), J.Add(y_70, (Val)(0.1d)), (J.Zn(c_69, ref S[299]) + 26d)), Math.PI);
_ = J.M(G_68, N.turnCamera, ref S[300], 0d, 0.1d);
_ = J.M(G_68, N.snapCamera, ref S[301]);
_ = J.M(self, N.person, ref S[302], J.Get(self, N.orr, ref S[303]), (Val)new Three.Vector3((J.Xn(c_69, ref S[304]) + 24d), J.M(J.Get(G_68, N.giant, ref S[305]), N.floor, ref S[306], (J.Xn(c_69, ref S[307]) + 24d), (J.Zn(c_69, ref S[308]) + 29d)), (J.Zn(c_69, ref S[309]) + 29d)), c_69, "shell");
_ = J.Set(J.Get(G_68, N.giant, ref S[311]), N.live, ref S[312], false);
_ = J.M(J.Get(G_68, N.ui, ref S[313]), N.showHud, ref S[314], true);
if (!J.T(J.Get(J.Get(self, N.said, ref S[315]), N.up, ref S[316]))) { _ = J.Set(J.Get(self, N.said, ref S[318]), N.up, ref S[319], 1d);
_ = J.M(J.Get(G_68, N.ui, ref S[320]), N.call, ref S[321], "Orrin", "I'll stay with the ship! What's left of it! You go and annoy her!", 4.5d);
}
return default(Val);
}
public static Val Dawn_34_wreck(Val self) { Val G_71 = J.Get(self, N.G, ref S[322]);
Val V_72 = J.Get(G_71, N.voyage, ref S[323]);
if (!J.Eq(J.Get(V_72, N.at, ref S[324]), (Val)("cwreck"))) { _ = J.M(V_72, N.moorAt, ref S[325], "cwreck");
}
_ = J.Set(J.Get(V_72, N.planks, ref S[327]), N.visible, ref S[328], false);
_ = J.M(J.Get(J.Get(V_72, N.ship, ref S[329]), N.rotation, ref S[330]), N.set, ref S[331], 0.12d, J.Get(J.Get(J.Get(V_72, N.moors, ref S[332]), N.cwreck, ref S[333]), N.yaw, ref S[334]), 0.26d);
_ = J.Set(J.Get(G_71, N.state, ref S[336]), N.shipAt, ref S[337], "home");
return default(Val);
}
public static Val Dawn_34_unwreck(Val self) { Val V_73 = J.Get(J.Get(self, N.G, ref S[338]), N.voyage, ref S[339]);
_ = J.M(J.Get(J.Get(V_73, N.ship, ref S[340]), N.rotation, ref S[341]), N.set, ref S[342], 0d, J.Y(J.Get(J.Get(V_73, N.ship, ref S[343]), N.rotation, ref S[344]), ref S[345]), 0d);
_ = J.Set(J.Get(V_73, N.planks, ref S[347]), N.visible, ref S[348], true);
return default(Val);
}
public static Val Dawn_34_move(Val self, Val level_74, Val name_75, Val place_76, Val then_77) { Val G_78 = J.Get(self, N.G, ref S[349]);
_ = J.Set(self, N.trip, ref S[350], J.O(L8, 0d, level_74, name_75, place_76, then_77));
_ = J.Set(J.Get(G_78, N.player, ref S[352]), N.frozen, ref S[353], true);
_ = J.M(J.Get(G_78, N.ui, ref S[354]), N.showHud, ref S[355], false);
_ = J.M(J.Get(G_78, N.ui, ref S[356]), N.fadeTo, ref S[357], 1d, 0.6d);
return default(Val);
}
public static Val Dawn_34_tripStep(Val self, Val dt_79) { Val G_80 = J.Get(self, N.G, ref S[358]);
Val T_81 = J.Get(self, N.trip, ref S[359]);
if (J.T(J.Get(T_81, N.wait, ref S[360]))) { if (!J.T(J.Get(J.Get(T_81, N.wait, ref S[361]), N.done, ref S[362]))) { return default(Val);
}
_ = J.Set(T_81, N.wait, ref S[363], Val.Null);
}
_ = J.Set(T_81, N.t, ref S[365], J.Add(J.Get(T_81, N.t, ref S[364]), dt_79));
if (((J.N(J.Get(T_81, N.t, ref S[367])) > 0.8d) && !J.T(J.Get(T_81, N.built, ref S[368])))) { _ = J.Set(T_81, N.built, ref S[369], 1d);
_ = J.Set(T_81, N.wait, ref S[373], J.M(G_80, N.loadWorld, ref S[370], J.Get(T_81, N.level, ref S[371]), J.Get(T_81, N.name, ref S[372])));
return default(Val);
}
if ((J.T(J.Get(T_81, N.built, ref S[374])) && !J.T(J.Get(T_81, N.moved, ref S[375])))) { _ = J.Set(T_81, N.moved, ref S[376], 1d);
_ = J.Set(G_80, N.region, ref S[378], J.Get(T_81, N.level, ref S[377]));
_ = M_levels.showLevel_12(G_80, J.M(G_80, N.levelOf, ref S[379], J.Get(T_81, N.level, ref S[380])));
if (J.NN(out Val t42, J.Get(G_80, N.needWorld, ref S[381]))) { _ = J.CS(t42, G_80, J.Get(T_81, N.level, ref S[382])); }
_ = J.M(T_81, N.place, ref S[383]);
_ = J.M(G_80, N.snapCamera, ref S[384]);
_ = J.Set(T_81, N.wait, ref S[386], J.M(G_80, N.paintWorld, ref S[385]));
return default(Val);
}
if (J.T(J.Get(T_81, N.moved, ref S[387]))) { _ = J.Set(self, N.trip, ref S[388], Val.Null);
_ = J.M(J.Get(G_80, N.ui, ref S[389]), N.sail, ref S[390], Val.Null);
_ = J.M(J.Get(G_80, N.ui, ref S[391]), N.fadeTo, ref S[392], 0d, 1d);
_ = J.Set(J.Get(G_80, N.player, ref S[394]), N.frozen, ref S[395], false);
if (J.NN(out Val t44, J.Get(T_81, N.then, ref S[396]))) { _ = J.CS(t44, T_81); }
}
return default(Val);
}
public static Val Dawn_34_face(Val self, Val a_82, Val b_83) { return (Val)(Lib.Atan2((J.Xn(b_83, ref S[397]) - J.Xn(a_82, ref S[398])), (J.Zn(b_83, ref S[399]) - J.Zn(a_82, ref S[400]))));
}
public static Val Dawn_34_person(Val self, Val a_84, Val p_85, Val look_86, Val lv_87) { _ = J.M(J.Get(a_84, N.pos, ref S[401]), N.copy, ref S[402], p_85);
_ = J.Set(a_84, N.yaw, ref S[404], J.M(self, N.face, ref S[403], p_85, look_86));
_ = J.Set(a_84, N.lv, ref S[405], lv_87);
_ = J.Set(a_84, N.watch, ref S[406], false);
_ = J.Set(a_84, N.move, ref S[407], Val.Null);
_ = J.Set(a_84, N.ran, ref S[408], false);
_ = J.Set(J.Get(J.Get(a_84, N.model, ref S[411]), N.userData, ref S[412]), N.level, ref S[413], lv_87);
_ = J.Set(J.Get(a_84, N.model, ref S[415]), N.visible, ref S[416], true);
_ = J.M(J.Get(J.Get(a_84, N.model, ref S[417]), N.position, ref S[418]), N.copy, ref S[419], p_85);
_ = J.M(J.Get(J.Get(a_84, N.model, ref S[420]), N.rotation, ref S[421]), N.set, ref S[422], 0d, J.Get(a_84, N.yaw, ref S[423]), 0d);
_ = J.M(a_84, N.play, ref S[424], "Idle");
if (J.T(J.Get(a_84, N.flame, ref S[425]))) { _ = J.Set(J.Get(J.Get(J.Get(a_84, N.flame, ref S[429]), N.g, ref S[430]), N.userData, ref S[431]), N.level, ref S[432], lv_87);
_ = J.Set(J.Get(J.Get(a_84, N.flame, ref S[435]), N.g, ref S[436]), N.visible, ref S[437], true);
_ = M_levels.placeNew_13(J.Get(J.Get(a_84, N.flame, ref S[438]), N.g, ref S[439]));
}
_ = M_levels.placeNew_13(J.Get(a_84, N.model, ref S[440]));
return a_84;
}
public static Val Dawn_34_away(Val self, Val a_88) { _ = J.Set(J.Get(a_88, N.model, ref S[442]), N.visible, ref S[443], false);
if (J.T(J.Get(a_88, N.flame, ref S[444]))) { _ = J.Set(J.Get(J.Get(a_88, N.flame, ref S[447]), N.g, ref S[448]), N.visible, ref S[449], false);
}
return default(Val);
}
public static Val Dawn_34_get_orr(Val self) { return J.Get(J.Get(J.Get(self, N.G, ref S[450]), N.deep, ref S[451]), N.orrin, ref S[452]);
}
public static Val Dawn_34_get_lark(Val self) { return J.Get(J.Get(J.Get(self, N.G, ref S[453]), N.loss, ref S[454]), N.lark, ref S[455]);
}
public static Val Dawn_34_get_june(Val self) { return J.Get(J.Get(J.Get(self, N.G, ref S[456]), N.loss, ref S[457]), N.june, ref S[458]);
}
public static Val Dawn_34_borrow(Val self) { Val F_89 = J.Get(J.Get(J.Get(self, N.G, ref S[459]), N.lands, ref S[460]), N.fair, ref S[461]);
{ double i_91 = 0d;
for (; ((i_91 < 20d) && J.T(J.M(F_89, N.come, ref S[462]))); i_91++) { { } } }
Val o_90 = (Val)J.O0();
{ Arr t51 = J.Walk(J.Get(F_89, N.a, ref S[463])); for (int it51 = 0; it51 < t51.n; it51++) { string id_92 = J.S(t51.a[it51]);
{ if ((id_92 != "juniper")) { _ = J.SetK(o_90, id_92, J.GetK(J.Get(F_89, N.a, ref S[464]), id_92));
}
} } }
return o_90;
}
public static Val Dawn_34_lend(Val self) { Val F_93 = J.Get(J.Get(J.Get(self, N.G, ref S[465]), N.lands, ref S[466]), N.fair, ref S[467]);
{ Arr t52 = J.Walk(J.Get(F_93, N.a, ref S[468])); for (int it52 = 0; it52 < t52.n; it52++) { string id_94 = J.S(t52.a[it52]);
{ if ((!J.Eq(J.Get(J.GetK(J.Get(F_93, N.a, ref S[469]), id_94), N.lv, ref S[470]), (Val)("fair")) && J.T(J.GetK(J.Get(F_93, N.spot, ref S[471]), id_94)))) { Val a_95 = J.GetK(J.Get(F_93, N.a, ref S[472]), id_94);
_ = J.M(self, N.person, ref S[473], a_95, J.GetK(J.Get(F_93, N.spot, ref S[474]), id_94), J.GetK(J.Get(F_93, N.spot, ref S[475]), id_94), "fair");
_ = J.Set(a_95, N.watch, ref S[476], true);
}
} } }
return default(Val);
}
public static Val Dawn_34_who(Val self, Val id_96) { Val F_97 = J.Get(J.Get(J.Get(self, N.G, ref S[477]), N.lands, ref S[478]), N.fair, ref S[479]);
return (J.T(out Val t53, J.GetK(J.Get(F_97, N.names, ref S[480]), id_96)) ? t53 : id_96);
}
public static Val Dawn_34_table(Val self) { Val s_98 = J.New((Val)M_beasts.Sculpt_13);
Val g_99 = J.Set(self, N.tea, ref S[481], (Val)new Three.Group());
_ = J.M(s_98, N.add, ref S[482], (Val)new Three.CylinderGeometry(0.62d, 0.62d, 0.07d, 26d), 9068608d, J.A(0d, 0.72d, 0d));
_ = J.M(s_98, N.add, ref S[483], M_beasts.tube_10(J.A(J.A(0d, 0d, 0d), J.A(0d, 0.35d, 0d), J.A(0d, 0.72d, 0d)), J.A(0.16d, 0.06d, 0.12d), 9d, 6d, default(Val)), 5913640d);
_ = J.M(s_98, N.add, ref S[484], M_beasts.egg_8(0.2d, 0.17d, 0.2d, Val.Null, 18d, default(Val)), 4876938d, J.A(0.05d, 0.92d, 0d));
_ = J.M(s_98, N.add, ref S[485], M_beasts.tube_10(J.A(J.A(0.2d, 0.9d, 0d), J.A(0.33d, 0.96d, 0d), J.A(0.38d, 1.05d, 0d)), J.A(0.045d, 0.035d, 0.025d), 7d, 5d, default(Val)), 4876938d);
_ = J.M(s_98, N.add, ref S[486], M_beasts.egg_8(0.05d, 0.04d, 0.05d, Val.Null, 8d, default(Val)), 14200928d, J.A(0.05d, 1.1d, 0d));
{ Arr t54 = (kept60 ??= J.It(J.A((-0.36d), 0.36d))); for (int it54 = 0; it54 < t54.n; it54++) { Val z_100 = t54.a[it54];
{ _ = J.M(s_98, N.add, ref S[487], M_beasts.lathe_11(J.A(J.A(0.05d, 0d), J.A(0.1d, 0.03d), J.A(0.12d, 0.13d), J.A(0.105d, 0.12d), J.A(0.02d, 0.09d)), Val.Null, 14d), 15260872d, J.A((-0.12d), 0.76d, z_100));
} } }
_ = J.M(s_98, N.mesh, ref S[488], J.Get(self, N.clay, ref S[489]), g_99);
_ = J.Set(g_99, N.visible, ref S[490], false);
_ = J.Set(J.Get(g_99, N.userData, ref S[492]), N.level, ref S[493], "home");
_ = J.M(J.Get(J.Get(self, N.G, ref S[494]), N.scene, ref S[495]), N.add, ref S[496], g_99);
return default(Val);
}
public static Val Dawn_34_offer(Val self) { Val V_102 = default(Val);
Val G_101 = J.Get(self, N.G, ref S[497]);
V_102 = J.Get(G_101, N.voyage, ref S[498]);
Val pl_103 = J.Get(G_101, N.player, ref S[499]);
Val d_104(double x_105, double z_106) => J.M(V_102, N.deckAt, ref S[500], x_105, z_106);
_ = J.Set(self, N.mode, ref S[501], "offer");
_ = J.Set(self, N.t, ref S[502], 0d);
_ = J.Set(self, N.dreams, ref S[503], 0d);
_ = J.Set(pl_103, N.frozen, ref S[504], true);
_ = J.M(J.Get(G_101, N.ui, ref S[505]), N.showHud, ref S[506], false);
_ = J.Set(self, N.orrin, ref S[507], false);
_ = J.M(self, N.away, ref S[508], J.Get(self, N.orr, ref S[509]));
_ = J.M(J.Get(J.Get(self, N.tea, ref S[510]), N.position, ref S[511]), N.copy, ref S[512], d_104(0d, 0.9d));
_ = J.Set(J.Get(J.Get(self, N.tea, ref S[518]), N.rotation, ref S[519]), N.y, ref S[520], J.Y(J.Get(J.Get(V_102, N.ship, ref S[515]), N.rotation, ref S[516]), ref S[517]));
_ = J.Set(J.Get(self, N.tea, ref S[522]), N.visible, ref S[523], true);
_ = J.M(self, N.back, ref S[524]);
_ = J.M(J.Get(G_101, N.ui, ref S[525]), N.call, ref S[526], "Ember", "Everybody's asleep. Except us. And... her.", 3.5d);
return default(Val);
}
public static Val Dawn_34_back(Val self) { Val G_107 = J.Get(self, N.G, ref S[527]);
Val V_108 = J.Get(G_107, N.voyage, ref S[528]);
Val me_109 = J.M(V_108, N.deckAt, ref S[529], 0d, (-0.7d));
Val her_110 = J.M(V_108, N.deckAt, ref S[530], 0d, 2.3d);
_ = J.M(J.Get(G_107, N.player, ref S[531]), N.teleport, ref S[532], J.M(me_109, N.setY, ref S[533], (J.Yn(me_109, ref S[534]) + 0.02d)), J.M(self, N.face, ref S[535], me_109, her_110));
_ = J.M(self, N.person, ref S[536], J.Get(self, N.lark, ref S[537]), her_110, me_109, "home");
_ = J.M(G_107, N.turnCamera, ref S[538], (J.N(J.M(self, N.face, ref S[539], her_110, me_109)) - 0.6d), 0.15d);
_ = J.M(G_107, N.snapCamera, ref S[540]);
return default(Val);
}
public static Val Dawn_34_ask(Val self) { Val G_111 = default(Val);
G_111 = J.Get(self, N.G, ref S[541]);
_ = J.Set(self, N.mode, ref S[542], "choose");
_ = J.M(J.Get(G_111, N.ui, ref S[543]), N.openPause, ref S[544], J.A(J.O(L9, J.F0((_40) => (Val)("Yes")), J.F0((_41) => { _ = J.M(J.Get(G_111, N.ui, ref S[545]), N.closePause, ref S[546]);
_ = J.Set(self, N.mode, ref S[547], "yes");
return default(Val);
})), J.O(L9, J.F0((_42) => (Val)("No")), J.F0((_43) => { _ = J.M(J.Get(G_111, N.ui, ref S[548]), N.closePause, ref S[549]);
_ = J.Set(self, N.mode, ref S[550], "no");
return default(Val);
}))), "Just say yes", false);
return default(Val);
}
public static Val Dawn_34_offerStep(Val self, Val dt_112) { Val G_113 = default(Val);
G_113 = J.Get(self, N.G, ref S[551]);
_ = J.Set(J.Get(G_113, N.loss, ref S[554]), N.gloom, ref S[555], (J.Eq(J.Get(self, N.mode, ref S[553]), (Val)("dream")) ? 0d : 0.86d));
if (!J.Eq(J.Get(self, N.mode, ref S[556]), (Val)("dream"))) { _ = J.Set(J.Get(G_113, N.opening, ref S[558]), N.day, ref S[559], 0.15d);
}
if ((J.Eq(J.Get(self, N.mode, ref S[560]), (Val)("offer")) && (J.N(J.Get(self, N.t, ref S[562])) > 3.4d))) { _ = J.Set(self, N.mode, ref S[563], "talk");
_ = J.M(J.Get(G_113, N.story, ref S[564]), N.scene, ref S[565], ASK_28, J.F0((_45) => { _ = J.M(J.Get(G_113, N.ui, ref S[566]), N.showHud, ref S[567], false);
_ = J.M(self, N.hold, ref S[568]);
_ = J.M(self, N.ask, ref S[569]);
return default(Val);
}));
} else if ((J.Eq(J.Get(self, N.mode, ref S[570]), (Val)("choose")) && !J.T(J.Get(J.Get(J.Get(G_113, N.ui, ref S[571]), N.pause, ref S[572]), N.open, ref S[573])))) { _ = J.M(self, N.ask, ref S[574]);
} else if (J.Eq(J.Get(self, N.mode, ref S[575]), (Val)("yes"))) { _ = J.Set(self, N.mode, ref S[576], "going");
_ = J.Set(self, N.t, ref S[577], 0d);
_ = M_audio.sfx_20((Val)("chime"), default(Val));
_ = J.M(J.Get(G_113, N.ui, ref S[578]), N.fadeTo, ref S[579], 1d, 1.4d);
} else if ((J.Eq(J.Get(self, N.mode, ref S[580]), (Val)("going")) && (J.N(J.Get(self, N.t, ref S[582])) > 1.6d))) { _ = J.M(self, N.dream, ref S[583]);
} else if (J.Eq(J.Get(self, N.mode, ref S[584]), (Val)("no"))) { _ = J.Set(self, N.mode, ref S[585], "talk");
_ = J.M(J.Get(G_113, N.story, ref S[586]), N.scene, ref S[587], NO_30, J.F0((_46) => { _ = J.M(J.Get(G_113, N.ui, ref S[588]), N.showHud, ref S[589], false);
_ = M_fx.burst_22(J.M(J.M(v_27, N.copy, ref S[590], J.Get(J.Get(self, N.lark, ref S[591]), N.pos, ref S[592])), N.setY, ref S[593], (J.Yn(J.Get(J.Get(self, N.lark, ref S[594]), N.pos, ref S[595]), ref S[596]) + 1d)), J.O(L10, 60d, 2760252d, 5d, 1.3d, 1.1d));
_ = M_audio.sfx_20((Val)("gust"), default(Val));
_ = J.M(self, N.away, ref S[597], J.Get(self, N.lark, ref S[598]));
_ = J.Set(J.Get(self, N.S, ref S[600]), N.no, ref S[601], 1d);
_ = J.Set(self, N.mode, ref S[602], "leave");
_ = J.Set(self, N.t, ref S[603], 0d);
return default(Val);
}));
} else if ((J.Eq(J.Get(self, N.mode, ref S[604]), (Val)("leave")) && (J.N(J.Get(self, N.t, ref S[606])) > 1.6d))) { _ = J.Set(self, N.mode, ref S[607], "fade");
_ = J.Set(self, N.t, ref S[608], 0d);
_ = J.M(J.Get(G_113, N.ui, ref S[609]), N.fadeTo, ref S[610], 1d, 0.9d);
} else if ((J.Eq(J.Get(self, N.mode, ref S[611]), (Val)("fade")) && (J.N(J.Get(self, N.t, ref S[613])) > 1.1d))) { _ = J.M(self, N.home, ref S[614]);
} else if (J.Eq(J.Get(self, N.mode, ref S[615]), (Val)("dream"))) { _ = J.M(self, N.dreamStep, ref S[616], dt_112);
} else if ((J.Eq(J.Get(self, N.mode, ref S[617]), (Val)("waking")) && (J.N(J.Get(self, N.t, ref S[619])) > 1.2d))) { _ = J.M(self, N.wakeUp, ref S[620]);
}








if ((J.T(J.Get(J.Get(self, N.tea, ref S[621]), N.visible, ref S[622])) && (Lib.Random() < (J.N(dt_112) * 5d)))) { _ = J.Set(J.Tmp(out Val t61, J.M(v_27, N.copy, ref S[623], J.Get(J.Get(self, N.tea, ref S[624]), N.position, ref S[625]))), N.y, ref S[627], (J.Yn(t61, ref S[626]) + 1.15d));
_ = M_fx.spawn_19(v_27, J.O(L11, 0d, 0.5d, 0d), J.O(L12, 14213360d, 1.2d, 0.18d));
}
return default(Val);
}
public static Val Dawn_34_hold(Val self) { Val G_114 = J.Get(self, N.G, ref S[628]);
Val a_115 = J.Get(J.Get(G_114, N.player, ref S[629]), N.pos, ref S[630]);
Val b_116 = J.Get(J.Get(self, N.lark, ref S[631]), N.pos, ref S[632]);
Val m_117 = J.M(J.M(a_115, N.clone, ref S[633]), N.lerp, ref S[634], b_116, 0.5d);
Val d_118 = J.M(J.M(v_27, N.set, ref S[635], (J.Xn(b_116, ref S[636]) - J.Xn(a_115, ref S[637])), 0d, (J.Zn(b_116, ref S[638]) - J.Zn(a_115, ref S[639]))), N.normalize, ref S[640]);
_ = J.Set(G_114, N.camView, ref S[648], J.O(L7, J.M(J.M(m_117, N.clone, ref S[641]), N.add, ref S[642], (Val)new Three.Vector3(((-J.Zn(d_118, ref S[643])) * 4.6d), 2.2d, (J.Xn(d_118, ref S[644]) * 4.6d))), J.M(J.M(m_117, N.clone, ref S[645]), N.setY, ref S[646], (J.Yn(m_117, ref S[647]) + 1d)), 40d));
return default(Val);
}
public static Val Dawn_34_dream(Val self) { Val b_122 = default(Val);
Val G_119 = J.Get(self, N.G, ref S[649]);
Val pl_120 = J.Get(G_119, N.player, ref S[650]);
Val H_121 = J.Get(G_119, N.house, ref S[651]);
b_122 = J.Get(J.Get(G_119, N.loss, ref S[652]), N.bed, ref S[653]);
_ = J.Set(self, N.mode, ref S[654], "dream");
_ = J.Set(self, N.t, ref S[655], 0d);
_ = (J.N(J.Set(self, N.dreams, ref S[657], J.Gn(self, N.dreams, ref S[656]) + 1d)) - 1d);
_ = J.Set(self, N.dark, ref S[658], 0d);
_ = J.Set(self, N.said, ref S[659], (Val)J.O0());
_ = J.Set(G_119, N.camView, ref S[660], Val.Null);
_ = J.Set(J.Get(G_119, N.opening, ref S[662]), N.day, ref S[663], 0.9d);
_ = J.Set(self, N.sable, ref S[664], true);
_ = J.M(self, N.away, ref S[665], J.Get(self, N.lark, ref S[666]));
Val k_123 = J.Get(G_119, N.keeper, ref S[667]);
Val at_124(double x_127, double z_128) { Val q_129 = J.M(J.M(b_122, N.clone, ref S[668]), N.add, ref S[669], (Val)new Three.Vector3(x_127, 0d, z_128));
_ = J.Set(q_129, N.y, ref S[673], M_world.groundAt_144(J.Xn(q_129, ref S[670]), J.Zn(q_129, ref S[671]), (J.Yn(b_122, ref S[672]) + 3d)));
return q_129;
}
Val s_125 = at_124(1.9d, (-2.9d));
_ = J.Set(self, N.was, ref S[676], J.M(J.Get(k_123, N.pos, ref S[674]), N.clone, ref S[675]));
_ = J.M(J.Get(k_123, N.pos, ref S[677]), N.copy, ref S[678], s_125);
_ = J.M(J.Get(J.Get(k_123, N.model, ref S[679]), N.position, ref S[680]), N.copy, ref S[681], s_125);
_ = J.Set(J.Get(k_123, N.model, ref S[683]), N.visible, ref S[684], true);
if (J.T(J.Get(k_123, N.flame, ref S[685]))) { _ = J.Set(J.Get(J.Get(k_123, N.flame, ref S[688]), N.g, ref S[689]), N.visible, ref S[690], true);
}
_ = J.Set(self, N.dreamers, ref S[692], J.M(self, N.borrow, ref S[691]));
double i_126 = 0d;
{ Arr t65 = (kept61 ??= J.It(J.A("moss", "nell", "wren", "bram", "agnes"))); for (int it65 = 0; it65 < t65.n; it65++) { Val id_130 = t65.a[it65];
{ Val a_131 = J.GetK(J.Get(self, N.dreamers, ref S[693]), id_130);
if (!J.T(a_131)) { continue;
}
double an_132 = (2.2d + (i_126++ * 0.85d));
Val q_133 = at_124((1.2d + (Lib.Cos(an_132) * 4.6d)), ((-2.6d) + (Lib.Sin(an_132) * 4.6d)));
_ = J.M(self, N.person, ref S[694], a_131, q_133, s_125, "home");
} } }
_ = J.M(pl_120, N.teleport, ref S[695], at_124(1.2d, 1.2d), J.M(self, N.face, ref S[696], at_124(1.2d, 1.2d), s_125));
_ = J.Set(pl_120, N.frozen, ref S[697], false);
_ = J.M(G_119, N.turnCamera, ref S[698], J.M(self, N.face, ref S[699], s_125, J.Get(pl_120, N.pos, ref S[700])), 0.2d);
_ = J.M(G_119, N.snapCamera, ref S[701]);
_ = J.M(J.Get(G_119, N.ui, ref S[702]), N.fadeTo, ref S[703], 0d, 1.6d);
_ = J.M(J.Get(G_119, N.ui, ref S[704]), N.showHud, ref S[705], false);
_ = (J.T(out Val t66, J.Get(self, N.arch, ref S[706])) ? t66 : (Val)J.Set(self, N.arch, ref S[708], J.M(self, N.gate, ref S[707])));
_ = J.Set(J.Get(self, N.arch, ref S[710]), N.visible, ref S[711], true);
_ = (J.T(out Val t68, J.Get(self, N.far, ref S[712])) ? t68 : (Val)J.Set(self, N.far, ref S[714], J.M(self, N.isles, ref S[713])));
_ = J.M(J.Get(self, N.far, ref S[715]), N.forEach, ref S[716], J.F1((_50, q_134) => { _ = J.Set(q_134, N.visible, ref S[717], true);
_ = J.Set(J.Get(q_134, N.userData, ref S[719]), N.k, ref S[720], 1d);
return default(Val);
}));
return default(Val);
}
public static Val Dawn_34_gate(Val self) { Val s_135 = J.New((Val)M_beasts.Sculpt_13);
Val g_136 = (Val)new Three.Group();
Val p_137 = J.M(self, N.spots0, ref S[721]);
{ Arr t70 = (kept62 ??= J.It(J.A((-1d), 1d))); for (int it70 = 0; it70 < t70.n; it70++) { Val e_138 = t70.a[it70];
{ _ = J.M(s_135, N.add, ref S[722], M_beasts.tube_10(J.A(J.A((J.N(e_138) * 1.1d), (-0.3d), 0d), J.A((J.N(e_138) * 1.1d), 1.2d, 0d), J.A((J.N(e_138) * 1.1d), 2.3d, 0d)), J.A(0.12d, 0.1d, 0.1d), 8d, 5d, default(Val)), 9071176d);
} } }
_ = J.M(s_135, N.add, ref S[723], M_beasts.tube_10(J.A(J.A((-1.15d), 2.25d, 0d), J.A(0d, 2.7d, 0d), J.A(1.15d, 2.25d, 0d)), J.A(0.09d, 0.08d, 0.09d), 8d, 12d, default(Val)), 9071176d);
{ double i_139 = 0d;
for (; (i_139 < 12d); i_139++) { { _ = J.M(s_135, N.add, ref S[724], M_beasts.egg_8(0.16d, 0.14d, 0.16d, Val.Null, 9d, default(Val)), J.At(J.A(15907016d, 7315546d, 16179872d), (i_139 % 3d)), J.A(((-1.1d) + (i_139 * 0.2d)), (2.3d + (Lib.Sin(((i_139 / 11d) * Math.PI)) * 0.42d)), (0.08d * (J.T((i_139 % 2d)) ? 1d : (-1d)))));
} } }
_ = J.M(s_135, N.mesh, ref S[725], J.Get(self, N.clay, ref S[726]), g_136);
_ = J.M(J.Get(g_136, N.position, ref S[727]), N.copy, ref S[728], J.Get(p_137, N.gate, ref S[729]));
_ = J.Set(J.Get(g_136, N.rotation, ref S[736]), N.y, ref S[737], J.M(self, N.face, ref S[731], J.Get(p_137, N.gate, ref S[732]), J.Get(J.Get(J.Get(self, N.G, ref S[733]), N.loss, ref S[734]), N.bed, ref S[735])));
_ = J.Set(J.Get(g_136, N.userData, ref S[739]), N.level, ref S[740], "home");
_ = J.M(J.Get(J.Get(self, N.G, ref S[741]), N.scene, ref S[742]), N.add, ref S[743], g_136);
_ = M_levels.placeNew_13(g_136);
return g_136;
}
public static Val Dawn_34_isles(Val self) { Val l_140 = J.A();
Val b_141 = J.Get(J.Get(J.Get(self, N.G, ref S[744]), N.loss, ref S[745]), N.bed, ref S[746]);
{ double i_142 = 0d;
for (; (i_142 < 9d); i_142++) { { double a_143 = ((i_142 * 0.7d) + 0.3d);
Val m_144 = M_fx.glowSprite_24(J.At(J.A(16760928d, 16767120d, 16754768d), (i_142 % 3d)), 9d, 0.95d);
_ = J.M(J.Get(m_144, N.position, ref S[747]), N.set, ref S[748], (J.Xn(b_141, ref S[749]) + (Lib.Cos(a_143) * 130d)), ((J.Yn(b_141, ref S[750]) - 4d) + ((i_142 % 3d) * 5d)), (J.Zn(b_141, ref S[751]) + (Lib.Sin(a_143) * 130d)));
_ = J.Set(J.Get(m_144, N.userData, ref S[753]), N.global, ref S[754], true);
_ = J.M(J.Get(J.Get(self, N.G, ref S[755]), N.scene, ref S[756]), N.add, ref S[757], m_144);
_ = J.M(l_140, N.push, ref S[758], m_144);
} } }
return l_140;
}
public static Val Dawn_34_dreamStep(Val self, Val dt_145) { Val G_146 = default(Val);
Val t_148 = default(Val);
G_146 = J.Get(self, N.G, ref S[759]);
Val p_147 = J.Get(J.Get(G_146, N.player, ref S[760]), N.pos, ref S[761]);
t_148 = J.Get(self, N.t, ref S[762]);
Val say_149(string k_153, double at_154, string l_155, double s_156) { if (((J.N(t_148) > at_154) && !J.T(J.GetK(J.Get(self, N.said, ref S[763]), k_153)))) { _ = J.SetK(J.Get(self, N.said, ref S[765]), k_153, 1d);
_ = J.M(J.Get(G_146, N.ui, ref S[766]), N.call, ref S[767], "Ember", l_155, s_156);
}
return default(Val);
}
{ Arr t75 = J.Walk(J.Get(self, N.dreamers, ref S[768])); for (int it75 = 0; it75 < t75.n; it75++) { string id_157 = J.S(t75.a[it75]);
{ Val a_158 = J.GetK(J.Get(self, N.dreamers, ref S[769]), id_157);
if (J.Eq(J.Get(a_158, N.lv, ref S[770]), (Val)("home"))) { _ = J.M(a_158, N.update, ref S[771], dt_145, G_146);
_ = J.Set(J.Get(a_158, N.person, ref S[773]), N.joy, ref S[774], 1d);
}
} } }
if ((J.Gn(self, N.dreams, ref S[775]) == 1d)) { _ = say_149("a", 3d, "It's warm! Is it finished? Did we do it?", 4d);
_ = say_149("b", 14d, "Nobody's eating the soup.", 4d);
_ = say_149("c", 27d, "A light just went out, over the sea. Nobody looked.", 4d);
_ = say_149("d", 44d, "Why doesn't anybody finish what they're saying?", 4d);
_ = say_149("e", 62d, "I want to go. Can we go? The gate's open.", 4d);
} else { _ = say_149("e", 5d, "Not again. The gate's over there.", 4d);
}
double n_150 = Lib.Min(9d, Math.Floor((Lib.Max(0d, (J.N(t_148) - 9d)) / 7d)));
if ((n_150 > J.N(J.Get(self, N.dark, ref S[777])))) { _ = J.Set(self, N.dark, ref S[778], n_150);
_ = M_audio.sfx_20((Val)("pop"), 0.5d);
_ = M_input.rumble_8(0.15d, 0d, 120d);
}
_ = J.M(J.Get(self, N.far, ref S[779]), N.forEach, ref S[780], J.F2((_55, q_159, i_160) => { _ = J.Set(J.Tmp(out Val t77, J.Get(q_159, N.userData, ref S[781])), N.k, ref S[787], J.Add(J.Get(t77, N.k, ref S[782]), (Val)((((J.Lt(i_160, J.Get(self, N.dark, ref S[784])) ? 0d : 1d) - J.N(J.Get(J.Get(q_159, N.userData, ref S[785]), N.k, ref S[786]))) * Lib.Min(1d, (J.N(dt_145) * 1.5d))))));
_ = J.Set(J.Get(q_159, N.material, ref S[791]), N.opacity, ref S[792], (0.95d * J.N(J.Get(J.Get(q_159, N.userData, ref S[789]), N.k, ref S[790]))));
return default(Val);
}));
Val g_151 = J.Get(J.Get(self, N.arch, ref S[793]), N.position, ref S[794]);
Val b_152 = J.Get(J.Get(G_146, N.loss, ref S[795]), N.bed, ref S[796]);
if (((J.N(t_148) > 1d) && (((Lib.Hypot((J.Xn(p_147, ref S[801]) - J.Xn(g_151, ref S[802])), (J.Zn(p_147, ref S[803]) - J.Zn(g_151, ref S[804]))) < 1.7d) || (Lib.Hypot((J.Xn(p_147, ref S[809]) - J.Xn(b_152, ref S[810])), (J.Zn(p_147, ref S[811]) - J.Zn(b_152, ref S[812]))) > 30d)) || (J.Yn(p_147, ref S[815]) < (J.Yn(b_152, ref S[816]) - 6d))))) { _ = J.Set(self, N.mode, ref S[817], "waking");
_ = J.Set(self, N.t, ref S[818], 0d);
_ = J.Set(J.Get(G_146, N.player, ref S[820]), N.frozen, ref S[821], true);
_ = J.M(J.Get(G_146, N.ui, ref S[822]), N.fadeTo, ref S[823], 1d, 0.8d);
_ = M_audio.sfx_20((Val)("gust"), default(Val));
}
return default(Val);
}
public static Val Dawn_34_wakeUp(Val self) { Val G_161 = default(Val);
G_161 = J.Get(self, N.G, ref S[824]);
Val k_162 = J.Get(G_161, N.keeper, ref S[825]);
_ = J.Set(self, N.sable, ref S[826], false);
_ = J.Set(J.Get(k_162, N.model, ref S[828]), N.visible, ref S[829], false);
if (J.T(J.Get(k_162, N.flame, ref S[830]))) { _ = J.Set(J.Get(J.Get(k_162, N.flame, ref S[833]), N.g, ref S[834]), N.visible, ref S[835], false);
}
if (J.T(J.Get(self, N.was, ref S[836]))) { _ = J.M(J.Get(k_162, N.pos, ref S[837]), N.copy, ref S[838], J.Get(self, N.was, ref S[839]));
}
{ Arr t82 = J.Walk(J.Get(self, N.dreamers, ref S[840])); for (int it82 = 0; it82 < t82.n; it82++) { string id_163 = J.S(t82.a[it82]);
{ if (J.Eq(J.Get(J.GetK(J.Get(self, N.dreamers, ref S[841]), id_163), N.lv, ref S[842]), (Val)("home"))) { _ = J.M(self, N.away, ref S[843], J.GetK(J.Get(self, N.dreamers, ref S[844]), id_163));
}
} } }
_ = J.M(self, N.lend, ref S[845]);
_ = J.Set(J.Get(self, N.arch, ref S[847]), N.visible, ref S[848], false);
_ = J.M(J.Get(self, N.far, ref S[849]), N.forEach, ref S[850], J.F1((_57, q_164) => J.Set(q_164, N.visible, ref S[851], false)));
_ = J.M(self, N.back, ref S[852]);
_ = J.M(J.Get(G_161, N.ui, ref S[853]), N.fadeTo, ref S[854], 0d, 0.8d);
_ = J.Set(self, N.mode, ref S[855], "talk");
_ = J.M(J.Get(G_161, N.story, ref S[856]), N.scene, ref S[857], AGAIN_29, J.F0((_58) => { _ = J.M(J.Get(G_161, N.ui, ref S[858]), N.showHud, ref S[859], false);
_ = J.M(self, N.hold, ref S[860]);
_ = J.M(self, N.ask, ref S[861]);
return default(Val);
}));
return default(Val);
}
public static Val Dawn_34_home(Val self) { Val G_165 = J.Get(self, N.G, ref S[862]);
Val V_166 = J.Get(G_165, N.voyage, ref S[863]);
Val pl_167 = J.Get(G_165, N.player, ref S[864]);
_ = J.Set(J.Get(self, N.tea, ref S[866]), N.visible, ref S[867], false);
_ = J.M(self, N.lend, ref S[868]);
_ = J.Set(G_165, N.camView, ref S[869], Val.Null);
_ = J.M(V_166, N.moorAt, ref S[870], "home");
Val h_168 = J.M(V_166, N.helmPos, ref S[871]);
_ = J.M(pl_167, N.teleport, ref S[872], J.M(J.M(h_168, N.addScaledVector, ref S[873], J.Get(J.Get(J.Get(V_166, N.moors, ref S[874]), N.home, ref S[875]), N.dir, ref S[876]), (-0.01d)), N.clone, ref S[877]), J.Y(J.Get(J.Get(V_166, N.ship, ref S[878]), N.rotation, ref S[879]), ref S[880]));
_ = J.Set(pl_167, N.frozen, ref S[881], false);
_ = J.Set(self, N.mode, ref S[882], Val.Null);
_ = J.Set(J.Get(G_165, N.loss, ref S[884]), N.gloom, ref S[885], 0d);
_ = J.M(self, N.to, ref S[886], 1d);
_ = J.M(self, N.setNight, ref S[887]);
_ = J.M(G_165, N.snapCamera, ref S[888]);
_ = J.M(J.Get(G_165, N.ui, ref S[889]), N.fadeTo, ref S[890], 0d, 1.4d);
_ = J.M(J.Get(G_165, N.ui, ref S[891]), N.showHud, ref S[892], true);
_ = J.M(J.Get(G_165, N.ui, ref S[893]), N.banner, ref S[894], "the night before", "Lantern Rest", "Nobody told them to come");
_ = J.M(J.Get(G_165, N.ui, ref S[895]), N.objective, ref S[896], "Find Juniper on the dock", 12d);
return default(Val);
}
public static Val Dawn_34_spots0(Val self) { Val b_169 = default(Val);
b_169 = J.Get(J.Get(J.Get(self, N.G, ref S[897]), N.loss, ref S[898]), N.bed, ref S[899]);
Val q_170(double x_171, double z_172) { Val p_173 = J.M(J.M(b_169, N.clone, ref S[900]), N.add, ref S[901], (Val)new Three.Vector3(x_171, 0d, z_172));
_ = J.Set(p_173, N.y, ref S[905], M_world.groundAt_144(J.Xn(p_173, ref S[902]), J.Zn(p_173, ref S[903]), (J.Yn(b_169, ref S[904]) + 3d)));
return p_173;
}
return J.O(L13, q_170(3d, 11d), q_170((-4.5d), (-1.5d)));
}
public static Val Dawn_34_stage(Val self, Val f_174) { double best_175 = (-9d);
double k_176 = 0d;
Val free_177(double x_179, double z_180) => Lib.Math_minN(J.A0().Add(4d).AddAll(J.M(J.M(M_world.colliders_154, N.filter, ref S[906], J.F1((_64, o_181) => (Val)((J.Eq(J.Get(o_181, N.top, ref S[907]), default(Val)) || (J.N(J.Get(o_181, N.top, ref S[910])) > (J.Yn(f_174, ref S[911]) + 0.6d)))))), N.map, ref S[912], J.F1((_65, o_182) => (Val)((Lib.Hypot((J.Xn(o_182, ref S[913]) - x_179), (J.Zn(o_182, ref S[914]) - z_180)) - J.Gn(o_182, N.r, ref S[915])))))));
{ double a_183 = 0d;
for (; (a_183 < 6.28d); _ = (a_183 += 0.2d)) { { double c_184 = Lib.Cos(a_183);
double s_185 = Lib.Sin(a_183);
double y_186 = M_world.groundAt_144((J.Xn(f_174, ref S[916]) + (c_184 * 6.5d)), (J.Zn(f_174, ref S[917]) + (s_185 * 6.5d)), (J.Yn(f_174, ref S[918]) + 3d));
double n_187 = (Lib.Min(Lib.Min(J.N(free_177((J.Xn(f_174, ref S[919]) + (c_184 * 6.5d)), (J.Zn(f_174, ref S[920]) + (s_185 * 6.5d)))), J.N(free_177(((J.Xn(f_174, ref S[921]) + (c_184 * 1.6d)) - (s_185 * 1.8d)), ((J.Zn(f_174, ref S[922]) + (s_185 * 1.6d)) + (c_184 * 1.8d))))), J.N(free_177((J.Xn(f_174, ref S[923]) + (c_184 * 9d)), (J.Zn(f_174, ref S[924]) + (s_185 * 9d))))) - Math.Abs((y_186 - J.Yn(f_174, ref S[925]))));
if ((n_187 > best_175)) { _ = (best_175 = n_187);
_ = (k_176 = a_183);
}
} } }
Val p_178 = (Val)new Three.Vector3((J.Xn(f_174, ref S[926]) + (Lib.Cos(k_176) * 6.5d)), 0d, (J.Zn(f_174, ref S[927]) + (Lib.Sin(k_176) * 6.5d)));
_ = J.Set(p_178, N.y, ref S[931], M_world.groundAt_144(J.Xn(p_178, ref S[928]), J.Zn(p_178, ref S[929]), (J.Yn(f_174, ref S[930]) + 3d)));
return J.O(L14, p_178, k_176);
}
public static Val Dawn_34_box(Val self) { Val s_188 = J.New((Val)M_beasts.Sculpt_13);
Val g_189 = (Val)new Three.Group();
_ = J.M(s_188, N.add, ref S[932], (Val)new Three.BoxGeometry(0.95d, 0.6d, 0.95d), 10122312d, J.A(0d, 0.31d, 0d));
{ Arr t87 = (kept63 ??= J.It(J.A((-1d), 1d))); for (int it87 = 0; it87 < t87.n; it87++) { Val e_190 = t87.a[it87];
{ _ = J.M(s_188, N.add, ref S[933], (Val)new Three.BoxGeometry(1.02d, 0.09d, 0.09d), 6965804d, J.A(0d, 0.55d, (J.N(e_190) * 0.47d)));
_ = J.M(s_188, N.add, ref S[934], (Val)new Three.BoxGeometry(1.02d, 0.09d, 0.09d), 6965804d, J.A(0d, 0.08d, (J.N(e_190) * 0.47d)));
} } }
_ = J.M(s_188, N.mesh, ref S[935], J.Get(self, N.clay, ref S[936]), g_189);
_ = J.Set(J.Get(g_189, N.userData, ref S[938]), N.level, ref S[939], "home");
_ = J.M(J.Get(J.Get(self, N.G, ref S[940]), N.scene, ref S[941]), N.add, ref S[942], g_189);
_ = M_levels.placeNew_13(g_189);
return g_189;
}
public static Val Dawn_34_stove(Val self, Val p_191) { Val s_192 = J.New((Val)M_beasts.Sculpt_13);
Val g_193 = (Val)new Three.Group();
_ = J.M(s_192, N.add, ref S[943], (Val)new Three.BoxGeometry(1.5d, 0.14d, 2.3d), 9069632d, J.A(0d, 0.55d, 0d));
{ Arr t89 = (kept64 ??= J.It(J.A((-0.85d), 0.85d))); for (int it89 = 0; it89 < t89.n; it89++) { Val x_196 = t89.a[it89];
{ { Arr t90 = (kept65 ??= J.It(J.A((-0.7d), 0.7d))); for (int it90 = 0; it90 < t90.n; it90++) { Val z_197 = t90.a[it90];
{ _ = J.M(s_192, N.add, ref S[944], (Val)new Three.TorusGeometry(0.42d, 0.07d, 8d, 22d), 5913638d, J.A(x_196, 0.44d, z_197), J.A(0d, (Math.PI / 2d), 0d));
} } }
} } }
_ = J.M(s_192, N.add, ref S[945], M_beasts.lathe_11(J.A(J.A(0.02d, 0d), J.A(0.55d, 0d), J.A(0.62d, 0.12d), J.A(0.62d, 1.05d), J.A(0.5d, 1.2d), J.A(0.02d, 1.24d)), Val.Null, 26d), 3816004d, J.A(0d, 0.62d, 0d));
_ = J.M(s_192, N.add, ref S[946], M_beasts.tube_10(J.A(J.A(0d, 1.8d, 0d), J.A(0d, 2.7d, 0d), J.A(0.12d, 3.2d, 0d)), J.A(0.12d, 0.12d, 0.13d), 10d, 8d, default(Val)), 2894900d);
_ = J.M(s_192, N.add, ref S[947], M_beasts.egg_8(0.2d, 0.16d, 0.2d, Val.Null, 14d, default(Val)), 10115642d, J.A(0.18d, 1.98d, 0.22d));
_ = J.M(s_192, N.mesh, ref S[948], J.Get(self, N.clay, ref S[949]), g_193);
Val d_194 = (Val)new Three.Mesh((Val)new Three.CircleGeometry(0.27d, 18d), (Val)new Three.MeshBasicMaterial(J.O(L15, 16752704d)));
_ = J.M(J.Get(d_194, N.position, ref S[950]), N.set, ref S[951], 0d, 1.18d, 0.63d);
_ = J.M(g_193, N.add, ref S[952], d_194);
Val h_195 = M_fx.glowSprite_24((Val)(16752704d), 7d, 0.6d);
_ = J.M(J.Get(h_195, N.position, ref S[953]), N.set, ref S[954], 0d, 1.3d, 0.8d);
_ = J.M(g_193, N.add, ref S[955], h_195);
_ = J.M(J.Get(g_193, N.position, ref S[956]), N.copy, ref S[957], p_191);
_ = J.Set(J.Get(g_193, N.userData, ref S[959]), N.level, ref S[960], "home");
_ = J.M(J.Get(J.Get(self, N.G, ref S[961]), N.scene, ref S[962]), N.add, ref S[963], g_193);
_ = M_levels.placeNew_13(g_193);
_ = J.M(M_world.colliders_154, N.push, ref S[964], J.O(L16, J.X(p_191, ref S[965]), J.Z(p_191, ref S[966]), 1.1d, (J.Yn(p_191, ref S[967]) + 2d)));
return g_193;
}
public static Val Dawn_34_setNight(Val self) { Val G_198 = J.Get(self, N.G, ref S[968]);
if (J.T(J.Get(self, N.crowd, ref S[969]))) { return default(Val);
}
Val sp_199 = J.Set(self, N.spots, ref S[971], J.M(self, N.spots0, ref S[970]));
Val f_200 = J.Get(sp_199, N.fire, ref S[972]);
_ = J.Set(self, N.crowd, ref S[973], (Val)J.O0());
Val all_201 = J.M(self, N.borrow, ref S[974]);
Val st_202 = J.M(self, N.stage, ref S[975], f_200);
_ = J.Set(sp_199, N.crate, ref S[977], J.Get(st_202, N.p, ref S[976]));
_ = J.Set(self, N.fire, ref S[979], J.M(self, N.stove, ref S[978], f_200));
double i_203 = 0d;
{ Arr t92 = (kept66 ??= J.It(J.A("agnes", "bram", "moss", "nell", "wren", "hesper", "tully", "dot", "marl", "cobb", "hob"))); for (int it92 = 0; it92 < t92.n; it92++) { Val id_207 = t92.a[it92];
{ Val a_208 = J.GetK(all_201, id_207);
if (!J.T(a_208)) { continue;
}
Val an_209 = J.Add(J.Add(J.Get(st_202, N.k, ref S[980]), (Val)(0.75d)), (Val)((i_203 * 0.48d)));
double r_210 = (3.4d + ((i_203 % 3d) * 0.9d));
Val q_211 = (Val)new Three.Vector3((J.Xn(f_200, ref S[981]) + (Lib.Cos(J.N(an_209)) * r_210)), 0d, (J.Zn(f_200, ref S[982]) + (Lib.Sin(J.N(an_209)) * r_210)));
i_203++;
_ = J.Set(q_211, N.y, ref S[986], M_world.groundAt_144(J.Xn(q_211, ref S[983]), J.Zn(q_211, ref S[984]), (J.Yn(f_200, ref S[985]) + 3d)));
_ = J.M(self, N.person, ref S[987], a_208, q_211, f_200, "home");
_ = J.Set(a_208, N.watch, ref S[988], true);
_ = J.SetK(J.Get(self, N.crowd, ref S[990]), id_207, a_208);
} } }
_ = (J.T(out Val t94, J.Get(self, N.people, ref S[991])) ? t94 : (Val)J.Set(self, N.people, ref S[993], J.M(self, N.many, ref S[992])));
_ = J.Set(J.Get(self, N.people, ref S[995]), N.visible, ref S[996], true);
Val m_204 = J.Get(J.Get(J.Get(G_198, N.voyage, ref S[997]), N.moors, ref S[998]), N.home, ref S[999]);
Val j_205 = J.M(J.M(J.Get(m_204, N.shore, ref S[1000]), N.clone, ref S[1001]), N.addScaledVector, ref S[1002], J.Get(m_204, N.dir, ref S[1003]), (-4d));
_ = J.Set(j_205, N.y, ref S[1008], M_world.groundAt_144(J.Xn(j_205, ref S[1004]), J.Zn(j_205, ref S[1005]), (J.Yn(J.Get(m_204, N.shore, ref S[1006]), ref S[1007]) + 3d)));
_ = J.M(self, N.person, ref S[1009], J.Get(self, N.june, ref S[1010]), j_205, J.Get(m_204, N.c, ref S[1011]), "home");
Val o_206 = J.M(J.M(j_205, N.clone, ref S[1012]), N.add, ref S[1013], (Val)new Three.Vector3((J.Zn(J.Get(m_204, N.dir, ref S[1014]), ref S[1015]) * 2d), 0d, ((-J.Xn(J.Get(m_204, N.dir, ref S[1016]), ref S[1017])) * 2d)));
_ = J.Set(o_206, N.y, ref S[1021], M_world.groundAt_144(J.Xn(o_206, ref S[1018]), J.Zn(o_206, ref S[1019]), (J.Yn(j_205, ref S[1020]) + 3d)));
_ = J.Set(self, N.orrin, ref S[1022], true);
_ = J.M(self, N.person, ref S[1023], J.Get(self, N.orr, ref S[1024]), o_206, J.Get(m_204, N.c, ref S[1025]), "home");
_ = J.Set(J.Get(self, N.june, ref S[1030]), N.watch, ref S[1031], J.Set(J.Get(self, N.orr, ref S[1028]), N.watch, ref S[1029], true));
return default(Val);
}
public static Val Dawn_34_many(Val self) { Val G_212 = J.Get(self, N.G, ref S[1032]);
double n_213 = 46d;
Val b_214 = J.Get(J.Get(J.Get(self, N.G, ref S[1033]), N.loss, ref S[1034]), N.bed, ref S[1035]);
Val g_215 = (Val)new Three.Group();
Val body_216 = M_beasts.lathe_11(J.A(J.A(0.02d, 1.62d), J.A(0.2d, 1.56d), J.A(0.25d, 1.38d), J.A(0.17d, 1.2d), J.A(0.34d, 1.05d), J.A(0.4d, 0.6d), J.A(0.5d, 0d)), Val.Null, 12d);
Val im_217 = (Val)new Three.InstancedMesh(body_216, M_shaders.patchLit_16((Val)new Three.MeshLambertMaterial(J.O(L15, 16777215d))), n_213);
Val fl_218 = (Val)new Three.InstancedMesh(J.M((Val)new Three.SphereGeometry(0.075d, 8d, 6d), N.scale, ref S[1036], 1d, 1.7d, 1d), (Val)new Three.MeshBasicMaterial(J.O(L15, 16762976d)), n_213);
Val m_219 = (Val)new Three.Matrix4();
Val q_220 = (Val)new Three.Quaternion();
Val e_221 = (Val)new Three.Euler();
Val s_222 = (Val)new Three.Vector3();
Val c_223 = (Val)new Three.Color();
Val C_224 = J.A(5917290d, 6967360d, 4151906d, 7364682d, 4872776d, 8014404d);
double k_225 = 0d;
{ double i_226 = 0d;
for (; ((i_226 < 400d) && (k_225 < n_213)); i_226++) { { double x_229 = default(double);
double z_230 = default(double);
double a_227 = (i_226 * 2.39996d);
double r_228 = (9d + (((i_226 * 0.618d) % 1d) * 9d));
x_229 = ((J.Xn(b_214, ref S[1037]) - 3d) + (Lib.Cos(a_227) * r_228));
z_230 = (J.Zn(b_214, ref S[1038]) + (Lib.Sin(a_227) * r_228));
double y_231 = M_world.groundAt_144(x_229, z_230, (J.Yn(b_214, ref S[1039]) + 3d));
if (((((Lib.Hypot((x_229 - J.Xn(J.Get(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1052]), N.voyage, ref S[1053]), N.moors, ref S[1054]), N.home, ref S[1055]), N.shore, ref S[1056]), ref S[1057])), (z_230 - J.Zn(J.Get(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1058]), N.voyage, ref S[1059]), N.moors, ref S[1060]), N.home, ref S[1061]), N.shore, ref S[1062]), ref S[1063]))) < 9d) || (y_231 < (J.Yn(b_214, ref S[1065]) - 2.5d))) || (y_231 > (J.Yn(b_214, ref S[1067]) + 3d))) || J.T(J.M(M_world.colliders_154, N.some, ref S[1068], J.F1((_70, o_234) => (Val)((Lib.Hypot((J.Xn(o_234, ref S[1072]) - x_229), (J.Zn(o_234, ref S[1073]) - z_230)) < (J.Gn(o_234, N.r, ref S[1074]) + 0.7d)))))))) { continue;
}
double yaw_232 = Lib.Atan2((J.Xn(J.Get(J.Get(self, N.spots, ref S[1075]), N.fire, ref S[1076]), ref S[1077]) - x_229), (J.Zn(J.Get(J.Get(self, N.spots, ref S[1078]), N.fire, ref S[1079]), ref S[1080]) - z_230));
double h_233 = (0.82d + (((i_226 * 0.37d) % 1d) * 0.3d));
_ = J.M(q_220, N.setFromEuler, ref S[1081], J.M(e_221, N.set, ref S[1082], 0d, yaw_232, 0d));
_ = J.M(im_217, N.setMatrixAt, ref S[1083], k_225, J.M(m_219, N.compose, ref S[1084], J.M(v_27, N.set, ref S[1085], x_229, y_231, z_230), q_220, J.M(s_222, N.set, ref S[1086], h_233, h_233, h_233)));
_ = J.M(im_217, N.setColorAt, ref S[1087], k_225, J.M(c_223, N.setHex, ref S[1088], J.At(C_224, (i_226 % 6d))));
_ = J.M(fl_218, N.setMatrixAt, ref S[1089], k_225, J.M(m_219, N.compose, ref S[1090], J.M(v_27, N.set, ref S[1091], (x_229 + (Lib.Sin(yaw_232) * 0.45d)), (y_231 + (1.02d * h_233)), (z_230 + (Lib.Cos(yaw_232) * 0.45d))), q_220, J.M(s_222, N.set, ref S[1092], 1d, 1d, 1d)));
if (((k_225 % 5d) == 0d)) { Val l_235 = M_fx.glowSprite_24((Val)(16758864d), 3.4d, 0.5d);
_ = J.M(J.Get(l_235, N.position, ref S[1093]), N.copy, ref S[1094], v_27);
_ = J.M(g_215, N.add, ref S[1095], l_235);
}
k_225++;
} } }
_ = J.Set(im_217, N.count, ref S[1097], J.Set(fl_218, N.count, ref S[1096], k_225));
_ = J.Set(im_217, N.castShadow, ref S[1098], true);
_ = J.M(g_215, N.add, ref S[1099], im_217, fl_218);
_ = J.Set(J.Get(g_215, N.userData, ref S[1101]), N.level, ref S[1102], "home");
_ = J.M(g_215, N.traverse, ref S[1103], J.F1((_71, o_236) => { _ = J.Set(J.Get(o_236, N.userData, ref S[1105]), N.crisp, ref S[1106], true);
return default(Val);
}));
_ = J.M(J.Get(G_212, N.scene, ref S[1107]), N.add, ref S[1108], g_215);
_ = M_levels.placeNew_13(g_215);
return g_215;
}
public static Val Dawn_34_unset(Val self) { _ = J.Set(J.Get(J.Get(self, N.G, ref S[1111]), N.opening, ref S[1112]), N.day, ref S[1113], Val.Null);
if (!J.T(J.Get(self, N.crowd, ref S[1114]))) { return default(Val);
}
_ = J.M(self, N.lend, ref S[1115]);
_ = J.Set(self, N.crowd, ref S[1116], Val.Null);
_ = J.Set(J.Get(self, N.people, ref S[1118]), N.visible, ref S[1119], false);
_ = J.Set(J.Get(self, N.fire, ref S[1121]), N.visible, ref S[1122], false);
if (J.T(J.Get(self, N.crate, ref S[1123]))) { _ = J.Set(J.Get(self, N.crate, ref S[1125]), N.visible, ref S[1126], false);
}
{ Arr t104 = J.Walk(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1127]), N.lands, ref S[1128]), N.fair, ref S[1129]), N.a, ref S[1130])); for (int it104 = 0; it104 < t104.n; it104++) { string k_237 = J.S(t104.a[it104]);
{ if (J.Eq(J.Get(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1131]), N.lands, ref S[1132]), N.fair, ref S[1133]), N.a, ref S[1134]), k_237), N.lv, ref S[1135]), (Val)("fair"))) { _ = J.Set(J.Get(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1141]), N.lands, ref S[1142]), N.fair, ref S[1143]), N.a, ref S[1144]), k_237), N.model, ref S[1145]), N.visible, ref S[1146], true);
}
} } }
return default(Val);
}
public static Val Dawn_34_unset2(Val self) { if (J.T(J.Get(self, N.dressed, ref S[1147]))) { _ = J.M(self, N.lend, ref S[1148]);
_ = J.Set(self, N.dressed, ref S[1149], false);
}
if (J.T(J.Get(self, N.people, ref S[1150]))) { _ = J.Set(J.Get(self, N.people, ref S[1152]), N.visible, ref S[1153], false);
}
{ Arr t107 = J.Walk(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1154]), N.lands, ref S[1155]), N.fair, ref S[1156]), N.a, ref S[1157])); for (int it107 = 0; it107 < t107.n; it107++) { string k_238 = J.S(t107.a[it107]);
{ if (J.Eq(J.Get(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1158]), N.lands, ref S[1159]), N.fair, ref S[1160]), N.a, ref S[1161]), k_238), N.lv, ref S[1162]), (Val)("fair"))) { _ = J.Set(J.Get(J.GetK(J.Get(J.Get(J.Get(J.Get(self, N.G, ref S[1168]), N.lands, ref S[1169]), N.fair, ref S[1170]), N.a, ref S[1171]), k_238), N.model, ref S[1172]), N.visible, ref S[1173], true);
}
} } }
return default(Val);
}
public static Val Dawn_34_each(Val self, Val f_239) { if ((J.T(J.Get(self, N.phase, ref S[1174])) && !J.Eq(J.Get(self, N.phase, ref S[1175]), (Val)("giant")))) { Val p_240 = J.M(self, N.part, ref S[1176]);
return (J.T(p_240) ? J.C(f_239, p_240) : default(Val));
}
return default(Val);
}
public static Val Dawn_34_fireAt(Val self, Val p_241, Val r_242) { return (Val)(!!J.T(J.M(self, N.each, ref S[1177], J.F1((_76, q_243) => (J.NN(out Val t109, J.Get(q_243, N.fireAt, ref S[1178])) ? J.CS(t109, q_243, p_241, r_242) : default(Val))))));
}
public static Val Dawn_34_waterAt(Val self, Val p_244, Val r_245) { return (Val)(!!J.T(J.M(self, N.each, ref S[1179], J.F1((_78, q_246) => (J.NN(out Val t110, J.Get(q_246, N.waterAt, ref S[1180])) ? J.CS(t110, q_246, p_244, r_245) : default(Val))))));
}
public static Val Dawn_34_gust(Val self, Val pl_247, Val f_248) { _ = J.M(self, N.each, ref S[1181], J.F1((_80, q_249) => (J.NN(out Val t111, J.Get(q_249, N.gust, ref S[1182])) ? J.CS(t111, q_249, pl_247, f_248) : default(Val))));
return default(Val);
}
public static Val Dawn_34_pound(Val self, Val p_250, Val r_251) { _ = J.M(self, N.each, ref S[1183], J.F1((_82, q_252) => (J.NN(out Val t112, J.Get(q_252, N.pound, ref S[1184])) ? J.CS(t112, q_252, p_250, r_251) : default(Val))));
return default(Val);
}
public static Val Dawn_34_solidHit(Val self, Val p_253) { return (Val)(!!J.T(J.M(self, N.each, ref S[1185], J.F1((_84, q_254) => (J.NN(out Val t113, J.Get(q_254, N.solidHit, ref S[1186])) ? J.CS(t113, q_254, p_253) : default(Val))))));
}
public static Val Dawn_34_targets(Val self, Val c_255, Val fire_256, Val water_257) { _ = J.M(self, N.each, ref S[1187], J.F1((_86, q_258) => (J.NN(out Val t114, J.Get(q_258, N.targets, ref S[1188])) ? J.CS(t114, q_258, c_255, fire_256, water_257) : default(Val))));
return default(Val);
}
public static Val Dawn_34_terraHere(Val self, Val p_259) { return (Val)(!!J.T(J.M(self, N.each, ref S[1189], J.F1((_88, q_260) => (J.NN(out Val t115, J.Get(q_260, N.terraHere, ref S[1190])) ? J.CS(t115, q_260, p_259) : default(Val))))));
}
public static Val Dawn_34_interact(Val self, Val p_261) { Val G_262 = default(Val);
{ Val q_263 = J.M(J.Get(self, N.morn, ref S[1191]), N.talkTo, ref S[1192], p_261);
if (J.T(q_263)) { return q_263;
}
}
G_262 = J.Get(self, N.G, ref S[1193]);
if ((!J.T(J.Get(self, N.on, ref S[1194])) || J.T(J.Get(self, N.trip, ref S[1195])))) { return Val.Null;
}
if (J.Eq(J.Get(self, N.mode, ref S[1196]), (Val)("dream"))) { Val who_264 = default(Val);
Val l_265 = default(Val);
string k_266 = default(string);
who_264 = J.M(J.M(J.A(J.A("sable", J.Get(J.Get(G_262, N.keeper, ref S[1197]), N.pos, ref S[1198]))), N.concat, ref S[1199], J.M(J.M(Lib.Object_keys(J.Get(self, N.dreamers, ref S[1200])), N.filter, ref S[1201], J.F1((_90, id_267) => (Val)(J.Eq(J.Get(J.GetK(J.Get(self, N.dreamers, ref S[1202]), id_267), N.lv, ref S[1203]), (Val)("home"))))), N.map, ref S[1204], J.F1((_91, id_268) => J.A(id_268, J.Get(J.GetK(J.Get(self, N.dreamers, ref S[1205]), id_268), N.pos, ref S[1206]))))), N.find, ref S[1207], J.F1((_92, p92_0) => { Val q_269 = J.At(p92_0, 1d);
return (Val)((J.N(J.M(q_269, N.distanceTo, ref S[1209], p_261)) < 2.6d)); }));
if ((!J.T(who_264) || !J.T(J.GetK(DREAM_32, J.At(who_264, 0d))))) { return Val.Null;
}
l_265 = J.GetK(DREAM_32, J.At(who_264, 0d));
k_266 = ("d" + J.S(J.At(who_264, 0d)));
return J.O(L17, "<span class=\"btn x\">X</span> Talk", J.F0((_93) => { _ = J.SetK(J.Get(self, N.said, ref S[1212]), k_266, J.Add((J.NN(out Val t117, J.GetK(J.Get(self, N.said, ref S[1211]), k_266)) ? t117 : (Val)((-1d))), (Val)(1d)));
_ = J.M(J.Get(G_262, N.ui, ref S[1213]), N.say, ref S[1214], (J.Eq(J.At(who_264, 0d), (Val)("sable")) ? (Val)("Sable") : J.At(J.M(J.M(self, N.who, ref S[1215], J.At(who_264, 0d)), N.split, ref S[1216], ","), 0d)), J.A(J.At(l_265, (J.N(J.GetK(J.Get(self, N.said, ref S[1217]), k_266)) % J.Len(l_265)))));
return default(Val);
}));
}
if (J.T(J.Get(self, N.phase, ref S[1218]))) { return (J.Eq(J.Get(self, N.phase, ref S[1219]), (Val)("giant")) ? Val.Null : (J.T(out Val t118, (J.NN(out Val t119, J.M(self, N.part, ref S[1220])) && J.NN(out Val t120, J.Get(t119, N.interact, ref S[1221])) ? J.CS(t120, t119, p_261) : default(Val))) ? t118 : Val.Null));
}
if ((!J.T(J.Get(self, N.crowd, ref S[1222])) || !J.Eq(J.Get(G_262, N.level, ref S[1223]), (Val)("home")))) { return Val.Null;
}
if ((J.Eq(J.Get(J.Get(self, N.S, ref S[1224]), N.at, ref S[1225]), (Val)(1d)) && (J.N(J.M(p_261, N.distanceTo, ref S[1229], J.Get(J.Get(self, N.june, ref S[1230]), N.pos, ref S[1231]))) < 3.4d))) { return J.O(L17, "<span class=\"btn x\">X</span> Talk to Juniper", J.F0((_94) => J.M(self, N.dock, ref S[1232])));
}
if ((J.N(J.M(p_261, N.distanceTo, ref S[1236], J.Get(J.Get(self, N.june, ref S[1237]), N.pos, ref S[1238]))) < 2.8d)) { return J.O(L17, "<span class=\"btn x\">X</span> Talk to Juniper", J.F0((_95) => J.M(J.Get(G_262, N.cold, ref S[1239]), N.chat, ref S[1240], "I've got it all worked out. I'm going to stand on something, and then I'm going to say it.")));
}
{ Arr t121 = J.Walk(J.Get(self, N.crowd, ref S[1241])); for (int it121 = 0; it121 < t121.n; it121++) { string id_270 = J.S(t121.a[it121]);
{ if ((J.N(J.M(p_261, N.distanceTo, ref S[1245], J.Get(J.GetK(J.Get(self, N.crowd, ref S[1246]), id_270), N.pos, ref S[1247]))) < 2.5d)) { return J.O(L17, string.Concat("<span class=\"btn x\">X</span> Talk to ", J.S(J.At(J.M(J.M(self, N.who, ref S[1248], id_270), N.split, ref S[1249], ","), 0d))), J.F0((_96) => J.M(J.Get(G_262, N.ui, ref S[1250]), N.say, ref S[1251], J.M(self, N.who, ref S[1252], id_270), (J.T(out Val t122, J.GetK(NIGHT_33, id_270)) ? t122 : J.A("We came as soon as we heard.")))));
}
} } }
return Val.Null;
}
public static Val Dawn_34_dock(Val self) { Val G_271 = default(Val);
Val j_272 = default(Val);
Val m_273 = default(Val);
G_271 = J.Get(self, N.G, ref S[1253]);
j_272 = J.Get(J.Get(self, N.june, ref S[1254]), N.pos, ref S[1255]);
m_273 = J.Get(J.Get(J.Get(J.Get(G_271, N.voyage, ref S[1256]), N.moors, ref S[1257]), N.home, ref S[1258]), N.dir, ref S[1259]);
Val free_274(Val p_278) => Lib.Math_minN(J.A0().Add(5d).AddAll(J.M(J.M(M_world.colliders_154, N.filter, ref S[1260], J.F1((_99, o_279) => (Val)((J.Eq(J.Get(o_279, N.top, ref S[1261]), default(Val)) || (J.N(J.Get(o_279, N.top, ref S[1264])) > (J.Yn(p_278, ref S[1265]) + 0.6d)))))), N.map, ref S[1266], J.F1((_100, o_280) => (Val)((Lib.Hypot((J.Xn(o_280, ref S[1267]) - J.Xn(p_278, ref S[1268])), (J.Zn(o_280, ref S[1269]) - J.Zn(p_278, ref S[1270]))) - J.Gn(o_280, N.r, ref S[1271])))))));
Val at_275(double s_281, double k_282) { Val p_283 = J.M(J.M(j_272, N.clone, ref S[1272]), N.add, ref S[1273], (Val)new Three.Vector3(((J.Zn(m_273, ref S[1274]) * s_281) * k_282), 0d, (((-J.Xn(m_273, ref S[1275])) * s_281) * k_282)));
_ = J.Set(p_283, N.y, ref S[1279], M_world.groundAt_144(J.Xn(p_283, ref S[1276]), J.Zn(p_283, ref S[1277]), (J.Yn(j_272, ref S[1278]) + 2d)));
return p_283;
}
double s_276 = (((J.N(free_274(at_275(1d, 3.6d))) - Math.Abs((J.Yn(at_275(1d, 3.6d), ref S[1284]) - J.Yn(j_272, ref S[1285])))) > (J.N(free_274(at_275((-1d), 3.6d))) - Math.Abs((J.Yn(at_275((-1d), 3.6d), ref S[1286]) - J.Yn(j_272, ref S[1287]))))) ? 1d : (-1d));
Val me_277 = at_275(s_276, 2d);
_ = J.M(J.M(J.Get(J.Get(self, N.orr, ref S[1288]), N.pos, ref S[1289]), N.copy, ref S[1290], at_275((-s_276), 1.6d)), N.addScaledVector, ref S[1291], m_273, (-0.8d));
_ = J.M(J.Get(G_271, N.player, ref S[1292]), N.teleport, ref S[1293], me_277, J.M(self, N.face, ref S[1294], me_277, j_272));
_ = J.Set(J.Get(self, N.june, ref S[1297]), N.yaw, ref S[1298], J.M(self, N.face, ref S[1296], j_272, me_277));
_ = J.Set(self, N.mode, ref S[1299], "dock");
_ = J.M(J.Get(G_271, N.story, ref S[1300]), N.scene, ref S[1301], DOCK_31, J.F0((_102) => { _ = J.Set(self, N.mode, ref S[1302], Val.Null);
_ = J.M(self, N.to, ref S[1303], 2d);
_ = J.M(J.Get(G_271, N.ui, ref S[1304]), N.objective, ref S[1305], "Take the helm, and sail into the sun", 14d);
_ = J.M(J.Get(G_271, N.ui, ref S[1306]), N.hint, ref S[1307], "Rest first, if you want to. Talk to people. Nobody's going anywhere.", 9d);
_ = J.M(G_271, N.save, ref S[1308]);
return default(Val);
}));
return default(Val);
}
public static Val Dawn_34_update(Val self, Val dt_284) { _ = J.Set(self, N.t, ref S[1310], J.Add(J.Get(self, N.t, ref S[1309]), dt_284));
Val G_285 = J.Get(self, N.G, ref S[1311]);
if ((J.Eq(J.Get(G_285, N.mode, ref S[1312]), (Val)("title")) || ((J.N(J.Get(J.Get(self, N.S, ref S[1315]), N.at, ref S[1316])) >= 11d) && !J.Eq(J.Get(self, N.phase, ref S[1317]), (Val)("morn"))))) { if ((J.N(J.Get(J.Get(self, N.S, ref S[1320]), N.at, ref S[1321])) >= 11d)) { _ = J.M(J.Get(self, N.morn, ref S[1322]), N.after, ref S[1323], dt_284);
}
return default(Val);
}
if ((!J.T(J.Get(self, N.on, ref S[1324])) && !J.Eq(J.Get(self, N.phase, ref S[1325]), (Val)("morn")))) { return default(Val);
}
if (J.T(J.Get(self, N.trip, ref S[1326]))) { _ = J.M(self, N.tripStep, ref S[1327], dt_284);
if (J.T(J.Get(self, N.phase, ref S[1328]))) { if (J.NN(out Val t125, J.M(self, N.part, ref S[1329])) && J.NN(out Val t126, J.Get(t125, N.wait, ref S[1330]))) { _ = J.CS(t126, t125, dt_284); }
}
return default(Val);
}
if (((J.T(J.Get(self, N.mode, ref S[1331])) && !J.Eq(J.Get(self, N.mode, ref S[1332]), (Val)("dock"))) && !J.Eq(J.Get(self, N.mode, ref S[1333]), (Val)("um")))) { _ = J.M(self, N.offerStep, ref S[1334], dt_284);
if (J.T(J.Get(J.Get(J.Get(self, N.lark, ref S[1335]), N.model, ref S[1336]), N.visible, ref S[1337]))) { _ = J.M(J.Get(self, N.lark, ref S[1338]), N.update, ref S[1339], dt_284, G_285);
}
return default(Val);
}
if (J.T(J.Get(self, N.phase, ref S[1340]))) { _ = J.Set(J.Get(G_285, N.loss, ref S[1345]), N.gloom, ref S[1346], (J.Eq(J.Get(self, N.phase, ref S[1342]), (Val)("giant")) ? 0d : (J.NN(out Val t128, J.Get(J.M(self, N.part, ref S[1343]), N.gloom, ref S[1344])) ? J.N(t128) : 0d)));
if (!J.Eq(J.Get(self, N.phase, ref S[1347]), (Val)("giant"))) { _ = J.M(J.M(self, N.part, ref S[1348]), N.update, ref S[1349], dt_284);
}
if (J.T(J.Get(J.Get(J.Get(self, N.orr, ref S[1350]), N.model, ref S[1351]), N.visible, ref S[1352]))) { _ = J.M(J.Get(self, N.orr, ref S[1353]), N.update, ref S[1354], dt_284, G_285);
}
return default(Val);
}
if ((((J.N(J.Get(J.Get(self, N.S, ref S[1357]), N.at, ref S[1358])) >= 8d) && J.Eq(J.Get(G_285, N.level, ref S[1359]), (Val)("home"))) && !J.T(J.Get(G_285, N.cut, ref S[1360])))) { _ = J.M(self, N.begin, ref S[1361], J.Get(J.Get(self, N.S, ref S[1362]), N.at, ref S[1363]));
return default(Val);
}
if (((J.N(J.Get(J.Get(self, N.S, ref S[1366]), N.at, ref S[1367])) >= 1d) && J.Eq(J.Get(G_285, N.level, ref S[1368]), (Val)("home")))) { _ = J.M(self, N.setNight, ref S[1369]);
_ = J.M(self, N.set, ref S[1370]);
_ = J.Set(J.Get(G_285, N.loss, ref S[1372]), N.gloom, ref S[1373], 0.74d);
_ = J.Set(J.Get(G_285, N.opening, ref S[1375]), N.day, ref S[1376], 0.4d);
Val p_286 = J.Get(J.Get(G_285, N.player, ref S[1377]), N.pos, ref S[1378]);
{ Arr t131 = J.Walk(J.Get(self, N.crowd, ref S[1379])); for (int it131 = 0; it131 < t131.n; it131++) { string id_287 = J.S(t131.a[it131]);
{ _ = J.M(J.GetK(J.Get(self, N.crowd, ref S[1380]), id_287), N.update, ref S[1381], dt_284, G_285);
} } }
if (!J.T(J.Get(J.Get(J.Get(self, N.june, ref S[1382]), N.model, ref S[1383]), N.visible, ref S[1384]))) { _ = J.Set(J.Get(J.Get(self, N.june, ref S[1387]), N.model, ref S[1388]), N.visible, ref S[1389], true);
}
_ = J.M(J.Get(self, N.june, ref S[1390]), N.update, ref S[1391], dt_284, G_285);
_ = J.M(J.Get(self, N.orr, ref S[1392]), N.update, ref S[1393], dt_284, G_285);
if (((J.N(J.M(p_286, N.distanceTo, ref S[1397], J.Get(J.Get(self, N.spots, ref S[1398]), N.fire, ref S[1399]))) < 9d) && !J.T(J.Get(J.Get(self, N.said, ref S[1400]), N.n, ref S[1401])))) { _ = J.Set(J.Get(self, N.said, ref S[1403]), N.n, ref S[1404], 1d);
_ = J.M(J.Get(G_285, N.ui, ref S[1405]), N.call, ref S[1406], "Ember", "Look at all of them! It isn't very bright. It's really, really nice.", 5d);
}
if ((Lib.Random() < (J.N(dt_284) * 6d))) { _ = J.Set(J.Tmp(out Val t134, J.M(v_27, N.copy, ref S[1407], J.Get(J.Get(self, N.spots, ref S[1408]), N.fire, ref S[1409]))), N.y, ref S[1411], (J.Yn(t134, ref S[1410]) + 3.3d));
_ = M_fx.spawn_19(v_27, J.O(L11, 0.2d, 1.4d, 0d), J.O(L12, 9078936d, 1.6d, 0.5d));
}
} else if ((J.T(J.Get(self, N.crowd, ref S[1412])) && !J.Eq(J.Get(G_285, N.level, ref S[1413]), (Val)("home")))) { _ = J.Set(J.Get(G_285, N.loss, ref S[1415]), N.gloom, ref S[1416], 0d);
_ = J.Set(J.Get(G_285, N.opening, ref S[1418]), N.day, ref S[1419], Val.Null);
}

return default(Val);
}
public static Val Dawn_34_restore(Val self) { return default(Val);
}
}
}
