// Written by unity/tools/translate from src/levels.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_levels {
static readonly Site[] S = new Site[62];
static readonly Lit L0 = new Lit(N.home, N.main, N.wick, N.down, N.holl, N.fair, N.reed, N.mist, N.gale, N.dusk, N.cinder, N.cspout, N.craft, N.chollow, N.clock, N.bloom, N.moon, N.spire, N.dune, N.storm, N.gliss, N.mum, N.span, N.sway, N.slip, N.lode, N.trun, N.wool, N.weir, N.tind, N.year, N.ring, N.roll, N.tee, N.bub, N.cap, N.echo, N.prism, N.sun, N.shell, N.tide, N.rime, N.hush);
static readonly Lit L1 = new Lit(N.name, N.sub, N.top, N.hor, N.fog, N.sun, N.hemi, N.sea, N.fogK, N.weather, N.music);
public static Val box_5;
public static Val c_6;
public static Val sz_7;
public static double HIDDEN_8;
public static Val current_11;
public static Val LOOK_15;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; box_5 = default(Val); c_6 = default(Val); sz_7 = default(Val); HIDDEN_8 = default(double); current_11 = default(Val); LOOK_15 = default(Val); }
public static void Init() { if (begun) return; begun = true;
M_world.Init();
Main();
}
static Val Main() { Val self = default(Val);
box_5 = (Val)new Three.Box3();
c_6 = (Val)new Three.Vector3();
sz_7 = (Val)new Three.Vector3();
HIDDEN_8 = 1d;
current_11 = Val.Null;
LOOK_15 = J.O(L0, J.O(L1, "Lantern Rest", "Home", J.A(2765648d, 3108822d), J.A(8227494d, 16767400d), J.A(8227494d, 15322548d), J.A(13095920d, 16768166d), J.A(9413576d, 10336746d), J.A(8884909d, 16773340d), 1d, "none", "home"), J.O(L1, "Emberfall", "The autumn isle", J.A(3551048d, 3826880d), J.A(9864342d, 16762250d), J.A(9207438d, 15251600d), J.A(14207192d, 16764820d), J.A(10130096d, 11055324d), J.A(9340568d, 16769224d), 1d, "embers", "main"), J.O(L1, "Highwick", "Where nobody answers the door", J.A(3025992d, 4158664d), J.A(9340054d, 16766612d), J.A(8814734d, 15781788d), J.A(13945048d, 16767126d), J.A(9867952d, 11844832d), J.A(9078424d, 16771276d), 1.15d, "pollen", "wick"), J.O(L1, "The Long Downs", "Not a sound for miles", J.A(3817560d, 4163288d), J.A(10132648d, 16771256d), J.A(9212060d, 15001804d), J.A(13683936d, 16773312d), J.A(10002616d, 13164784d), J.A(9343648d, 16774368d), 1.6d, "none", "down"), J.O(L1, "Hollin End", "Population: unsure", J.A(790048d, 4868744d), J.A(2895952d, 15775904d), J.A(2501704d, 13150384d), J.A(9214160d, 16767152d), J.A(4871304d, 12630240d), J.A(2106428d, 14731472d), 0.95d, "none", "holl"), J.O(L1, "Morrow Fair", "Everybody came", J.A(922168d, 922168d), J.A(11034746d, 11034746d), J.A(5128296d, 5128296d), J.A(14723216d, 14723216d), J.A(7370936d, 7370936d), J.A(5917304d, 5917304d), 1.5d, "none", "fair"), J.O(L1, "The Lantern Sea", "Every boat tied up", J.A(2502730d, 3111624d), J.A(8359586d, 16769712d), J.A(7767706d, 14214364d), J.A(12635360d, 16770744d), J.A(9084088d, 12639472d), J.A(8030880d, 15789280d), 1.5d, "none", "reed"), J.O(L1, "Mistmere", "The isle of the still lake", J.A(2766404d, 5211832d), J.A(8623774d, 14216428d), J.A(8294552d, 13624034d), J.A(12110032d, 16052448d), J.A(9085104d, 14217460d), J.A(8294040d, 15267060d), 0.55d, "rain", "mist"), J.O(L1, "Galecrest", "The isle of high winds", J.A(2242650d, 1467096d), J.A(9348804d, 13494527d), J.A(9348804d, 14085375d), J.A(13688052d, 16777215d), J.A(9874640d, 14741759d), J.A(9479360d, 16055039d), 1.4d, "wind", "gale"), J.O(L1, "Duskmoor", "The isle without a dawn", J.A(790048d, 2761832d), J.A(2894922d, 16752568d), J.A(2236986d, 12094120d), J.A(8949952d, 16758944d), J.A(5265530d, 13152480d), J.A(3816536d, 14201032d), 0.8d, "fireflies", "dusk"), J.O(L1, "Cinderglass", "Black glass over a sea of fire", J.A(1708068d, 3811962d), J.A(5913146d, 16756848d), J.A(4863028d, 14192752d), J.A(16756864d, 16765088d), J.A(6967392d, 11569296d), J.A(9058842d, 16742960d), 0.9d, "ash", "cinder"), J.O(L1, "Spoutfield", "Where the fire leaps", J.A(1838616d, 4860522d), J.A(6961706d, 16752736d), J.A(5911588d, 14715482d), J.A(16752752d, 16763024d), J.A(6965840d, 11569280d), J.A(10502170d, 16747066d), 0.9d, "embers", "cspout"), J.O(L1, "Pumice Drift", "A lake of fire, and stones that float", J.A(1576998d, 2767482d), J.A(4864582d, 16760992d), J.A(4207680d, 14196880d), J.A(16758936d, 16769216d), J.A(6314088d, 12099752d), J.A(8010282d, 16751200d), 1d, "ash", "craft"), J.O(L1, "Cinder Hollow", "Something lives in the embers", J.A(1313296d, 4857936d), J.A(4858912d, 16747104d), J.A(3808794d, 13135968d), J.A(16748656d, 16758928d), J.A(5913152d, 10516608d), J.A(9054736d, 16738864d), 0.8d, "ash", "chollow"), J.O(L1, "Clockroot", "Where the old machines still turn", J.A(1972778d, 2771594d), J.A(8022618d, 16767120d), J.A(6971472d, 15257760d), J.A(13154456d, 16769184d), J.A(9079408d, 14215344d), J.A(8024160d, 15785136d), 1d, "pollen", "clock"), J.O(L1, "Bloomreach", "The world that grows", J.A(1714722d, 3838120d), J.A(6979696d, 14217376d), J.A(5270104d, 11065488d), J.A(11583656d, 16773312d), J.A(6982256d, 12644512d), J.A(5927008d, 10543280d), 1d, "fireflies", "bloom"), J.O(L1, "Hollowmoon", "Where light holds you up", J.A(329230d, 660016d), J.A(2764356d, 4872842d), J.A(1711146d, 3818600d), J.A(9081008d, 13161727d), J.A(4870256d, 9083600d), J.A(1316394d, 2765920d), 1.5d, "none", "moon"), J.O(L1, "The Windward Spire", "Light, water, wind, and then the crown", J.A(1714760d, 2779832d), J.A(6978200d, 13164799d), J.A(5925512d, 11585768d), J.A(10531016d, 16774368d), J.A(6978200d, 12638448d), J.A(5925512d, 12112112d), 1.3d, "none", "gale"), J.O(L1, "Dunereach", "Where the sand moves", J.A(3813440d, 3832520d), J.A(9072736d, 15784104d), J.A(9075304d, 15257760d), J.A(12626064d, 16773328d), J.A(9075306d, 15786168d), J.A(8022616d, 14731416d), 1.2d, "pollen", "dune"), J.O(L1, "Stormcrest", "Where the clouds carry you", J.A(1316902d, 2771578d), J.A(4870248d, 10137808d), J.A(3817560d, 9085120d), J.A(9081000d, 15266047d), J.A(4870248d, 11059424d), J.A(2764872d, 8032440d), 1.3d, "storm", "storm"), J.O(L1, "Glissmere", "Where ice blocks slide until something stops them", J.A(1186348d, 4885192d), J.A(8030884d, 14478580d), J.A(8030366d, 12900582d), J.A(12635356d, 16774890d), J.A(8951988d, 14215412d), J.A(9083566d, 13690096d), 1.25d, "snow", "gliss"), J.O(L1, "Mummerfold", "Where the bronze players copy your every step", J.A(1976868d, 6465236d), J.A(3422768d, 15525572d), J.A(3159598d, 13030572d), J.A(10132100d, 16773836d), J.A(3817526d, 15133900d), J.A(2502186d, 6986420d), 1.1d, "pollen", "mum"), J.O(L1, "Spanfell", "Where the old ropeways still run between the crags", J.A(1974824d, 5933752d), J.A(3816512d, 14211272d), J.A(3421754d, 12106928d), J.A(10131082d, 16773840d), J.A(3948096d, 14737620d), J.A(2501168d, 6982312d), 1.1d, "wind", "span"), J.O(L1, "Swaybough", "Where the great trees let down their vines", J.A(1844768d, 5151354d), J.A(3292726d, 11854012d), J.A(2766384d, 9749666d), J.A(9083528d, 16773320d), J.A(3687484d, 13955280d), J.A(2240554d, 6464650d), 0.9d, "fireflies", "sway"), J.O(L1, "Slipdale", "Where the wind bends the clay", J.A(2760740d, 12089418d), J.A(4864566d, 15778970d), J.A(4076080d, 14464148d), J.A(10125424d, 16769208d), J.A(4602422d, 16048328d), J.A(3418154d, 13147264d), 1d, "pollen", "slip"), J.O(L1, "Lodemoor", "Where the stones pull iron", J.A(1842732d, 4876984d), J.A(3422280d, 12109032d), J.A(3027520d, 11056336d), J.A(8423584d, 14739711d), J.A(3553864d, 14476532d), J.A(2501174d, 8951992d), 1d, "wind", "lode"), J.O(L1, "Trundlewick", "Where the old lines still run", J.A(1973286d, 5933776d), J.A(3813942d, 15779984d), J.A(3419696d, 14468260d), J.A(9076856d, 16769200d), J.A(3946036d, 15655116d), J.A(2762280d, 12626576d), 1d, "none", "trun"), J.O(L1, "Woolbright", "Where the flock follows the light", J.A(1843766d, 6986472d), J.A(3422796d, 16050904d), J.A(3159626d, 14999246d), J.A(9079448d, 16773844d), J.A(3817552d, 15920866d), J.A(2501690d, 11847384d), 1.05d, "pollen", "wool"), J.O(L1, "Weirholm", "Where the water finds its way down", J.A(1581096d, 5933784d), J.A(3029568d, 13165808d), J.A(2766396d, 12376292d), J.A(9083552d, 16773336d), J.A(3820112d, 14741748d), J.A(2371642d, 9089224d), 1d, "mist", "weir"), J.O(L1, "Tinderfell", "Where fire runs through the grass", J.A(2234902d, 6982352d), J.A(4207658d, 16309416d), J.A(3813416d, 15257768d), J.A(10127480d, 16769192d), J.A(4865586d, 16311488d), J.A(3024932d, 12099712d), 1d, "embers", "tind"), J.O(L1, "Yearwood", "Where every spell is a season", J.A(1581080d, 5937888d), J.A(3424314d, 15266008d), J.A(3160628d, 14215376d), J.A(9080968d, 16775392d), J.A(4213312d, 14741720d), J.A(2371624d, 8435872d), 1d, "rain", "year"), J.O(L1, "Ringwold", "Where every ring has a twin", J.A(1446942d, 5921464d), J.A(3420734d, 14735600d), J.A(3157562d, 13682916d), J.A(9077908d, 16773352d), J.A(4210250d, 14736624d), J.A(2368046d, 9078984d), 1.1d, "fireflies", "ring"), J.O(L1, "Tumbledown", "Where the boulders roll", J.A(1316376d, 3832008d), J.A(3421746d, 14214380d), J.A(3158574d, 13161688d), J.A(9079428d, 16774368d), J.A(4211260d, 14476512d), J.A(2500644d, 8036544d), 1.1d, "wind", "roll"), J.O(L1, "Teeterfall", "Where the heavier pan sinks", J.A(1577998d, 4881080d), J.A(4077614d, 15784104d), J.A(3683370d, 14207136d), J.A(10129536d, 16773328d), J.A(4867642d, 15261888d), J.A(2762784d, 9089224d), 1d, "pollen", "tee"), J.O(L1, "Bubblemere", "Where bubbles carry you", J.A(924196d, 3832474d), J.A(3033688d, 12118256d), J.A(2768456d, 9095384d), J.A(9083040d, 16775400d), J.A(3821144d, 13166832d), J.A(1979456d, 5943496d), 1d, "fireflies", "bub"), J.O(L1, "Capwood", "Where the mushrooms throw you", J.A(1314330d, 3811930d), J.A(3814472d, 13152472d), J.A(3025466d, 10127536d), J.A(9076888d, 16773344d), J.A(4866648d, 13680864d), J.A(2761784d, 8022176d), 1d, "fireflies", "cap"), J.O(L1, "Echovale", "Where every spell is cast twice", J.A(1318434d, 3828346d), J.A(4873826d, 13165788d), J.A(4083794d, 11586756d), J.A(9083544d, 16775400d), J.A(5136992d, 13691104d), J.A(3031624d, 8958128d), 1.1d, "fireflies", "echo"), J.O(L1, "Prismhold", "Where the crystals remember", J.A(1709096d, 4864666d), J.A(5917304d, 14205183d), J.A(4865638d, 12626152d), J.A(10129592d, 16773375d), J.A(5918328d, 14207231d), J.A(3812952d, 11047128d), 1.2d, "fireflies", "prism"), J.O(L1, "The Sun", "Where the light comes from", J.A(3811866d, 12607514d), J.A(10121296d, 15769680d), J.A(9071184d, 13140048d), J.A(13676688d, 16767136d), J.A(11047024d, 12095600d), J.A(5913120d, 14715456d), 1.6d, "pollen", "sun"), J.O(L1, "The Sun", "What's left of it", J.A(262922d, 262922d), J.A(5909542d, 5909542d), J.A(2758176d, 2758176d), J.A(16762000d, 16762000d), J.A(8021128d, 8021128d), J.A(1707540d, 1707540d), 1.6d, "embers", "hush"), J.O(L1, "Tidewell", "The sea that breathes", J.A(2241610d, 3111632d), J.A(7901344d, 12577535d), J.A(6979720d, 12117232d), J.A(12635344d, 16773848d), J.A(8032408d, 13168895d), J.A(6981776d, 14218495d), 1.1d, "spray", "tide"), J.O(L1, "Rimehollow", "Snow and silence under the aurora", J.A(923184d, 1718906d), J.A(9083572d, 13168872d), J.A(10135742d, 14215408d), J.A(13161708d, 16773344d), J.A(10531024d, 14216447d), J.A(11056328d, 15267071d), 0.85d, "snow", "rime"), J.O(L1, "Hushpeak", "The last isle", J.A(1446687d, 3162266d), J.A(4866648d, 16764390d), J.A(4209230d, 15255776d), J.A(9998512d, 16769264d), J.A(6972544d, 14733567d), J.A(4867160d, 15784172d), 0.9d, "storm", "hush"));
return default(Val);
}
public static Val levelsOf_9(Val o_17) { if (J.T(J.Get(J.Get(o_17, N.userData, ref S[0]), N.global, ref S[1]))) { return J.A();
}
if (J.T(J.Get(J.Get(o_17, N.userData, ref S[2]), N.level, ref S[3]))) { return J.A(J.Get(J.Get(o_17, N.userData, ref S[4]), N.level, ref S[5]));
}
_ = J.M(box_5, N.setFromObject, ref S[6], o_17);
if (J.T(J.M(box_5, N.isEmpty, ref S[7]))) { return J.A();
}
_ = J.M(box_5, N.getCenter, ref S[8], c_6);
_ = J.M(box_5, N.getSize, ref S[9], sz_7);
double r_18 = (Lib.Hypot(J.Xn(sz_7, ref S[10]), J.Zn(sz_7, ref S[11])) / 2d);
if ((r_18 > 400d)) { return J.A();
}
Val out_19 = Lib.New_Set();
Val touch_20 = Lib.New_Set();
Val near_21 = Val.Null;
double nd_22 = 1000000000d;
{ Arr t1 = J.It(M_world.ISLANDS_128); for (int it1 = 0; it1 < t1.n; it1++) { Val isl_23 = t1.a[it1];
{ if (J.T(J.Get(isl_23, N.road, ref S[12]))) { continue;
}
double d_24 = (Lib.Hypot((J.Xn(c_6, ref S[13]) - J.Gn(isl_23, N.cx, ref S[14])), (J.Zn(c_6, ref S[15]) - J.N(J.Get(isl_23, N.cz, ref S[16])))) - (J.N(J.Get(isl_23, N.R, ref S[17])) * J.N((J.T(out Val t2, J.Get(isl_23, N.S, ref S[18])) ? t2 : (Val)(1d)))));
if ((d_24 < 4d)) { _ = J.M(out_19, N.add, ref S[19], M_world.LEVEL_OF_133(J.Get(isl_23, N.id, ref S[20])));
} else if ((d_24 < (r_18 + 8d))) { _ = J.M(touch_20, N.add, ref S[21], M_world.LEVEL_OF_133(J.Get(isl_23, N.id, ref S[22])));
}

if ((d_24 < nd_22)) { _ = (nd_22 = d_24);
_ = (near_21 = M_world.LEVEL_OF_133(J.Get(isl_23, N.id, ref S[23])));
}
} } }
{ Arr t3 = J.It(M_world.ISLANDS_128); for (int it3 = 0; it3 < t3.n; it3++) { Val isl_25 = t3.a[it3];
{ if ((J.T(J.Get(isl_25, N.road, ref S[24])) && (Lib.Hypot((J.Xn(c_6, ref S[30]) - J.Gn(isl_25, N.cx, ref S[31])), (J.Zn(c_6, ref S[32]) - J.N(J.Get(isl_25, N.cz, ref S[33])))) < J.N(J.Add(J.Get(isl_25, N.R, ref S[34]), (Val)(3d)))))) { _ = J.M(out_19, N.add, ref S[35], M_world.LEVEL_OF_133(J.Get(isl_25, N.id, ref S[36])));
}
} } }
if (J.T(J.Get(out_19, N.size, ref S[37]))) { return (Val)J.A0().AddAll(out_19);
}
if (J.T(J.Get(touch_20, N.size, ref S[38]))) { return (Val)J.A0().AddAll(touch_20);
}
return J.A(near_21);
}
public static Val setLayer_10(Val o_26, bool hide_27) => J.M(o_26, N.traverse, ref S[39], J.F1((_3, x_28) => { if (hide_27) { _ = J.M(J.Get(x_28, N.layers, ref S[40]), N.set, ref S[41], HIDDEN_8);
} else { _ = J.M(J.Get(x_28, N.layers, ref S[42]), N.set, ref S[43], 0d);
}
return default(Val);
}));
public static Val showLevel_12(Val G_29, Val level_30) { Val seen_31 = default(Val);
if (J.NN(out Val t4, J.Get(G_29, N.needWorld, ref S[44]))) { _ = J.CS(t4, G_29, level_30); }
seen_31 = M_world.levelSees_135(level_30);
_ = J.Set(G_29, N.level, ref S[45], level_30);
_ = J.Set(G_29, N.seen, ref S[46], seen_31);
_ = (current_11 = seen_31);
{ Arr t5 = J.It(J.Get(J.Get(G_29, N.scene, ref S[47]), N.children, ref S[48])); for (int it5 = 0; it5 < t5.n; it5++) { Val o_32 = t5.a[it5];
{ Val lv_33 = levelsOf_9(o_32);
_ = J.Set(J.Get(o_32, N.userData, ref S[50]), N.levels, ref S[51], lv_33);
_ = setLayer_10(o_32, ((J.Len(lv_33) > 0d) && !J.T(J.M(lv_33, N.some, ref S[52], J.F1((_5, l_34) => J.M(seen_31, N.has, ref S[53], l_34))))));
} } }
return default(Val);
}
public static Val placeNew_13(Val o_35) { if (!J.T(current_11)) { return default(Val);
}
Val lv_36 = levelsOf_9(o_35);
_ = J.Set(J.Get(o_35, N.userData, ref S[55]), N.levels, ref S[56], lv_36);
_ = setLayer_10(o_35, ((J.Len(lv_36) > 0d) && !J.T(J.M(lv_36, N.some, ref S[57], J.F1((_7, l_37) => J.M(current_11, N.has, ref S[58], l_37))))));
return default(Val);
}
public static Val levelFor_14(Val region_38) { return (J.Eq(region_38, (Val)("arena")) ? (Val)("hush") : region_38);
}
public static Val lookOf_16(Val level_39) { return (J.T(out Val t8, (J.T(out Val t9, J.GetK(LOOK_15, level_39)) ? t9 : J.GetK(LOOK_15, (J.T((J.NN(out Val t10, level_39) ? J.M(t10, N.startsWith, ref S[59], "road-") : default(Val))) ? J.M(level_39, N.slice, ref S[60], 5d) : (Val)("home"))))) ? t8 : J.Get(LOOK_15, N.home, ref S[61]));
}
}
}
