// Written by unity/tools/translate from src/audio.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_audio {
static readonly Site[] S = new Site[123];
static readonly Lit L0 = new Lit(N.home, N.main, N.down, N.holl, N.fair, N.reed, N.wick, N.mist, N.gale, N.dusk, N.hush, N.cinder, N.cspout, N.craft, N.clock, N.tide, N.bloom, N.storm, N.prism, N.echo, N.bub, N.tee, N.year, N.wool, N.sway, N.gliss, N.mum, N.span, N.slip, N.lode, N.trun, N.weir, N.tind, N.ring, N.roll, N.cap, N.moon, N.dune, N.sun, N.rime, N.chollow);
static readonly Lit L1 = new Lit(N.tr, N.beat, N.dens, N.voice);
public static Val ctx_1;
public static Val master_2;
public static Val musicGain_3;
public static Val sfxGain_4;
public static Val reverb_5;
public static bool started_6;
public static double awake_7;
public static Val nextNote_8;
public static double step_9;
public static Val noiseBuf_10;
public static Val PENT_16;
public static double moteChain_18;
public static Val moteT_19;
public static Val CHORDS_ASLEEP_21;
public static Val CHORDS_AWAKE_22;
public static Val STYLES_23;
public static Val style_24;
public static Val wantStyle_25;
static Arr kept3;
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; ctx_1 = default(Val); master_2 = default(Val); musicGain_3 = default(Val); sfxGain_4 = default(Val); reverb_5 = default(Val); started_6 = default(bool); awake_7 = default(double); nextNote_8 = default(Val); step_9 = default(double); noiseBuf_10 = default(Val); PENT_16 = default(Val); moteChain_18 = default(double); moteT_19 = default(Val); CHORDS_ASLEEP_21 = default(Val); CHORDS_AWAKE_22 = default(Val); STYLES_23 = default(Val); style_24 = default(Val); wantStyle_25 = default(Val); }
public static void Init() { if (begun) return; begun = true;
Main();
}
static Val Main() { Val self = default(Val);
ctx_1 = Val.Null;
master_2 = default(Val);
musicGain_3 = default(Val);
sfxGain_4 = default(Val);
reverb_5 = default(Val);
started_6 = false;
awake_7 = 0d;
nextNote_8 = (Val)(0d);
step_9 = 0d;
noiseBuf_10 = default(Val);
PENT_16 = J.A(0d, 2d, 4d, 7d, 9d, 12d, 14d, 16d, 19d, 21d, 24d);
moteChain_18 = 0d;
moteT_19 = (Val)(0d);
CHORDS_ASLEEP_21 = J.A(J.A((-3d), 0d, 4d, 7d), J.A((-5d), (-1d), 2d, 7d), J.A((-7d), (-3d), 0d, 5d), J.A((-5d), (-1d), 2d, 5d));
CHORDS_AWAKE_22 = J.A(J.A(0d, 4d, 7d, 12d), J.A((-3d), 0d, 4d, 9d), J.A((-7d), (-3d), 0d, 5d), J.A((-5d), (-1d), 2d, 7d));
STYLES_23 = J.O(L0, J.O(L1, 0d, 0.48d, 1d, "sine"), J.O(L1, 2d, 0.42d, 1.15d, "triangle"), J.O(L1, 5d, 0.33d, 1.15d, "triangle"), J.O(L1, (-3d), 0.52d, 0.7d, "sine"), J.O(L1, 4d, 0.27d, 1.35d, "square"), J.O(L1, 2d, 0.44d, 0.95d, "triangle"), J.O(L1, 7d, 0.37d, 1.1d, "triangle"), J.O(L1, (-2d), 0.56d, 0.7d, "sine"), J.O(L1, 5d, 0.36d, 1.25d, "triangle"), J.O(L1, (-4d), 0.62d, 0.55d, "sine"), J.O(L1, (-5d), 0.52d, 0.8d, "triangle"), J.O(L1, (-3d), 0.5d, 0.9d, "triangle"), J.O(L1, (-1d), 0.44d, 1.1d, "triangle"), J.O(L1, (-6d), 0.58d, 0.75d, "sine"), J.O(L1, 0d, 0.4d, 1.2d, "triangle"), J.O(L1, 2d, 0.6d, 0.8d, "sine"), J.O(L1, 5d, 0.46d, 1.1d, "sine"), J.O(L1, (-5d), 0.42d, 1.1d, "sawtooth"), J.O(L1, 7d, 0.5d, 0.8d, "triangle"), J.O(L1, 2d, 0.6d, 0.6d, "sine"), J.O(L1, 7d, 0.5d, 0.7d, "sine"), J.O(L1, 4d, 0.38d, 1d, "triangle"), J.O(L1, 5d, 0.48d, 0.85d, "triangle"), J.O(L1, 5d, 0.55d, 0.55d, "sine"), J.O(L1, 2d, 0.5d, 0.75d, "triangle"), J.O(L1, 9d, 0.5d, 0.55d, "sine"), J.O(L1, 2d, 0.34d, 0.75d, "triangle"), J.O(L1, (-3d), 0.42d, 0.6d, "square"), J.O(L1, 3d, 0.46d, 0.8d, "triangle"), J.O(L1, (-2d), 0.52d, 0.7d, "sine"), J.O(L1, (-3d), 0.36d, 1.1d, "triangle"), J.O(L1, (-3d), 0.5d, 0.75d, "triangle"), J.O(L1, 2d, 0.4d, 1d, "sawtooth"), J.O(L1, 2d, 0.52d, 0.7d, "triangle"), J.O(L1, (-3d), 0.46d, 0.8d, "sine"), J.O(L1, 5d, 0.42d, 0.9d, "triangle"), J.O(L1, (-2d), 0.7d, 0.5d, "sine"), J.O(L1, 2d, 0.52d, 0.8d, "triangle"), J.O(L1, 4d, 0.5d, 0.9d, "triangle"), J.O(L1, 7d, 0.66d, 0.6d, "sine"), J.O(L1, (-8d), 0.46d, 0.95d, "triangle"));
style_24 = J.Get(STYLES_23, N.home, ref S[0]);
wantStyle_25 = style_24;
return default(Val);
}
public static Val initAudio_11() { if (J.T(ctx_1)) { if (J.Eq(J.Get(ctx_1, N.state, ref S[1]), (Val)("suspended"))) { _ = J.M(ctx_1, N.resume, ref S[2]);
}
return default(Val);
}
try { _ = (ctx_1 = J.New((J.T(out Val t1, J.Get(Lib.g_window, N.AudioContext, ref S[3])) ? t1 : J.Get(Lib.g_window, N.webkitAudioContext, ref S[4]))));
} catch (System.Exception e2) { Val e_30 = J.Caught(e2);
return default(Val);
}
_ = (master_2 = J.M(ctx_1, N.createGain, ref S[5]));
_ = J.Set(J.Get(master_2, N.gain, ref S[7]), N.value, ref S[8], 0.8d);
_ = J.M(master_2, N.connect, ref S[9], J.Get(ctx_1, N.destination, ref S[10]));
_ = (sfxGain_4 = J.M(ctx_1, N.createGain, ref S[11]));
_ = J.Set(J.Get(sfxGain_4, N.gain, ref S[13]), N.value, ref S[14], 0.55d);
_ = J.M(sfxGain_4, N.connect, ref S[15], master_2);
_ = (musicGain_3 = J.M(ctx_1, N.createGain, ref S[16]));
_ = J.Set(J.Get(musicGain_3, N.gain, ref S[18]), N.value, ref S[19], 0.34d);
_ = J.M(musicGain_3, N.connect, ref S[20], master_2);
_ = (reverb_5 = J.M(ctx_1, N.createGain, ref S[21]));
_ = J.Set(J.Get(reverb_5, N.gain, ref S[23]), N.value, ref S[24], 0.5d);
{ Arr t7 = (kept3 ??= J.It(J.A(J.A(0.23d, 0.42d), J.A(0.37d, 0.36d), J.A(0.53d, 0.3d)))); for (int it7 = 0; it7 < t7.n; it7++) { Val t_31 = J.At(t7.a[it7], 0d);
Val fb_32 = J.At(t7.a[it7], 1d);
{ Val d_33 = J.M(ctx_1, N.createDelay, ref S[25], 1d);
_ = J.Set(J.Get(d_33, N.delayTime, ref S[27]), N.value, ref S[28], t_31);
Val f_34 = J.M(ctx_1, N.createGain, ref S[29]);
_ = J.Set(J.Get(f_34, N.gain, ref S[31]), N.value, ref S[32], fb_32);
Val lp_35 = J.M(ctx_1, N.createBiquadFilter, ref S[33]);
_ = J.Set(J.Get(lp_35, N.frequency, ref S[35]), N.value, ref S[36], 2400d);
_ = J.M(reverb_5, N.connect, ref S[37], d_33);
_ = J.M(d_33, N.connect, ref S[38], lp_35);
_ = J.M(lp_35, N.connect, ref S[39], f_34);
_ = J.M(f_34, N.connect, ref S[40], d_33);
_ = J.M(lp_35, N.connect, ref S[41], master_2);
} } }
_ = (noiseBuf_10 = J.M(ctx_1, N.createBuffer, ref S[42], 1d, J.Get(ctx_1, N.sampleRate, ref S[43]), J.Get(ctx_1, N.sampleRate, ref S[44])));
Val ch_29 = J.M(noiseBuf_10, N.getChannelData, ref S[45], 0d);
{ double i_36 = 0d;
for (; (i_36 < J.Len(ch_29)); i_36++) { { _ = J.SetK(ch_29, i_36, ((Lib.Random() * 2d) - 1d));
} } }
if (J.Eq(J.Get(ctx_1, N.state, ref S[46]), (Val)("suspended"))) { _ = J.M(ctx_1, N.resume, ref S[47]);
}
_ = (started_6 = true);
_ = (nextNote_8 = J.Add(J.Get(ctx_1, N.currentTime, ref S[48]), (Val)(0.3d)));
return default(Val);
}
public static Val setAwake_12(double v_37) { _ = (awake_7 = v_37);
return default(Val);
}
public static bool audioReady_13() { return (!!J.T(ctx_1) && J.Eq(J.Get(ctx_1, N.state, ref S[49]), (Val)("running")));
}
public static Val tone_14(double freq_38, Val t0_39, Val dur_40, Val p4_3, Val p4_4, Val p4_5, Val p4_6, double wet_45) { Val type_41 = J.Def(p4_3) ? p4_3 : (Val)("sine");
Val vol_42 = J.Def(p4_4) ? p4_4 : (Val)(0.3d);
Val dest_43 = J.Def(p4_5) ? p4_5 : sfxGain_4;
Val slideTo_44 = J.Def(p4_6) ? p4_6 : Val.Null;
Val o_46 = J.M(ctx_1, N.createOscillator, ref S[50]);
Val g_47 = J.M(ctx_1, N.createGain, ref S[51]);
_ = J.Set(o_46, N.type, ref S[52], type_41);
_ = J.M(J.Get(o_46, N.frequency, ref S[53]), N.setValueAtTime, ref S[54], freq_38, t0_39);
if (J.T(slideTo_44)) { _ = J.M(J.Get(o_46, N.frequency, ref S[55]), N.exponentialRampToValueAtTime, ref S[56], slideTo_44, J.Add(t0_39, dur_40));
}
_ = J.M(J.Get(g_47, N.gain, ref S[57]), N.setValueAtTime, ref S[58], 0.0001d, t0_39);
_ = J.M(J.Get(g_47, N.gain, ref S[59]), N.exponentialRampToValueAtTime, ref S[60], vol_42, J.Add(t0_39, (Val)(Lib.Min(0.02d, (J.N(dur_40) * 0.2d)))));
_ = J.M(J.Get(g_47, N.gain, ref S[61]), N.exponentialRampToValueAtTime, ref S[62], 0.0001d, J.Add(t0_39, dur_40));
_ = J.M(o_46, N.connect, ref S[63], g_47);
_ = J.M(g_47, N.connect, ref S[64], dest_43);
if (J.T(wet_45)) { Val w_48 = J.M(ctx_1, N.createGain, ref S[65]);
_ = J.Set(J.Get(w_48, N.gain, ref S[67]), N.value, ref S[68], wet_45);
_ = J.M(g_47, N.connect, ref S[69], w_48);
_ = J.M(w_48, N.connect, ref S[70], reverb_5);
}
_ = J.M(o_46, N.start, ref S[71], t0_39);
_ = J.M(o_46, N.stop, ref S[72], J.Add(J.Add(t0_39, dur_40), (Val)(0.05d)));
return default(Val);
}
public static Val noise_15(Val t0_49, double dur_50, double f0_51, double f1_52, double vol_53, double q_54, string type_55) { Val s_56 = J.M(ctx_1, N.createBufferSource, ref S[73]);
_ = J.Set(s_56, N.buffer, ref S[74], noiseBuf_10);
_ = J.Set(s_56, N.loop, ref S[75], true);
Val f_57 = J.M(ctx_1, N.createBiquadFilter, ref S[76]);
_ = J.Set(f_57, N.type, ref S[77], type_55);
_ = J.Set(J.Get(f_57, N.Q, ref S[79]), N.value, ref S[80], q_54);
_ = J.M(J.Get(f_57, N.frequency, ref S[81]), N.setValueAtTime, ref S[82], f0_51, t0_49);
_ = J.M(J.Get(f_57, N.frequency, ref S[83]), N.exponentialRampToValueAtTime, ref S[84], Lib.Max(30d, f1_52), J.Add(t0_49, (Val)(dur_50)));
Val g_58 = J.M(ctx_1, N.createGain, ref S[85]);
_ = J.M(J.Get(g_58, N.gain, ref S[86]), N.setValueAtTime, ref S[87], 0.0001d, t0_49);
_ = J.M(J.Get(g_58, N.gain, ref S[88]), N.exponentialRampToValueAtTime, ref S[89], vol_53, J.Add(t0_49, (Val)((dur_50 * 0.15d))));
_ = J.M(J.Get(g_58, N.gain, ref S[90]), N.exponentialRampToValueAtTime, ref S[91], 0.0001d, J.Add(t0_49, (Val)(dur_50)));
_ = J.M(s_56, N.connect, ref S[92], f_57);
_ = J.M(f_57, N.connect, ref S[93], g_58);
_ = J.M(g_58, N.connect, ref S[94], sfxGain_4);
_ = J.M(s_56, N.start, ref S[95], t0_49);
_ = J.M(s_56, N.stop, ref S[96], J.Add(J.Add(t0_49, (Val)(dur_50)), (Val)(0.05d)));
return default(Val);
}
public static double hz_17(double semi_59) => (261.63d * Lib.Pow(2d, (semi_59 / 12d)));
public static Val sfx_20(Val name_60, Val p7_1) { Val a_61 = J.Def(p7_1) ? p7_1 : (Val)(1d);
Val t_62 = default(Val);
if ((!J.T(ctx_1) || !J.Eq(J.Get(ctx_1, N.state, ref S[97]), (Val)("running")))) { return default(Val);
}
t_62 = J.Get(ctx_1, N.currentTime, ref S[98]);
{ Val t13 = name_60;
if (J.Eq(t13, (Val)("jump"))) goto Lt13_0;
if (J.Eq(t13, (Val)("land"))) goto Lt13_1;
if (J.Eq(t13, (Val)("step"))) goto Lt13_2;
if (J.Eq(t13, (Val)("dodge"))) goto Lt13_3;
if (J.Eq(t13, (Val)("glide"))) goto Lt13_4;
if (J.Eq(t13, (Val)("mote"))) goto Lt13_5;
if (J.Eq(t13, (Val)("ember"))) goto Lt13_6;
if (J.Eq(t13, (Val)("gust"))) goto Lt13_7;
if (J.Eq(t13, (Val)("terra"))) goto Lt13_8;
if (J.Eq(t13, (Val)("combo"))) goto Lt13_9;
if (J.Eq(t13, (Val)("hit"))) goto Lt13_10;
if (J.Eq(t13, (Val)("growl"))) goto Lt13_11;
if (J.Eq(t13, (Val)("slip"))) goto Lt13_12;
if (J.Eq(t13, (Val)("pop"))) goto Lt13_13;
if (J.Eq(t13, (Val)("hurt"))) goto Lt13_14;
if (J.Eq(t13, (Val)("talk"))) goto Lt13_15;
if (J.Eq(t13, (Val)("ui"))) goto Lt13_16;
if (J.Eq(t13, (Val)("burn"))) goto Lt13_17;
if (J.Eq(t13, (Val)("brazier"))) goto Lt13_18;
if (J.Eq(t13, (Val)("wisp"))) goto Lt13_19;
if (J.Eq(t13, (Val)("windmill"))) goto Lt13_20;
if (J.Eq(t13, (Val)("morning"))) goto Lt13_21;
if (J.Eq(t13, (Val)("heart"))) goto Lt13_22;
if (J.Eq(t13, (Val)("tide"))) goto Lt13_23;
if (J.Eq(t13, (Val)("splash"))) goto Lt13_24;
if (J.Eq(t13, (Val)("ice"))) goto Lt13_25;
if (J.Eq(t13, (Val)("clang"))) goto Lt13_26;
if (J.Eq(t13, (Val)("buy"))) goto Lt13_27;
if (J.Eq(t13, (Val)("fanfare"))) goto Lt13_28;
if (J.Eq(t13, (Val)("chime"))) goto Lt13_29;
if (J.Eq(t13, (Val)("twinkle"))) goto Lt13_30;
if (J.Eq(t13, (Val)("spark"))) goto Lt13_31;
if (J.Eq(t13, (Val)("thunder"))) goto Lt13_32;
if (J.Eq(t13, (Val)("fall"))) goto Lt13_33;
if (J.Eq(t13, (Val)("thud"))) goto Lt13_34;
if (J.Eq(t13, (Val)("gong"))) goto Lt13_35;
if (J.Eq(t13, (Val)("horn"))) goto Lt13_36;
goto Lt13;
Lt13_0: ;
_ = tone_14(300d, t_62, (Val)(0.16d), "triangle", 0.18d, sfxGain_4, 560d, 0.1d);
goto Lt13;
Lt13_1: ;
_ = noise_15(t_62, 0.12d, 300d, 90d, 0.25d, 0.7d, "lowpass");
goto Lt13;
Lt13_2: ;
_ = noise_15(t_62, 0.05d, (900d + (Lib.Random() * 500d)), 300d, 0.05d, 1.2d, "bandpass");
goto Lt13;
Lt13_3: ;
_ = noise_15(t_62, 0.22d, 500d, 2200d, 0.16d, 1.5d, "bandpass");
goto Lt13;
Lt13_4: ;
_ = noise_15(t_62, 0.35d, 700d, 1300d, 0.08d, 2d, "bandpass");
goto Lt13;
Lt13_5: ;
{ if (((J.N(t_62) - J.N(moteT_19)) > 1.2d)) { _ = (moteChain_18 = 0d);
}
_ = (moteT_19 = t_62);
Val n_63 = J.At(PENT_16, Lib.Min(moteChain_18++, (J.Len(PENT_16) - 1d)));
_ = tone_14(hz_17(J.N(J.Add(n_63, (Val)(12d)))), t_62, (Val)(0.3d), "sine", 0.2d, sfxGain_4, Val.Null, 0.5d);
_ = tone_14(hz_17(J.N(J.Add(n_63, (Val)(24d)))), J.Add(t_62, (Val)(0.03d)), (Val)(0.2d), "sine", 0.07d, default(Val), default(Val), 0.3d);
goto Lt13;
}
Lt13_6: ;
_ = noise_15(t_62, 0.3d, 2200d, 400d, 0.22d, 1.2d, "bandpass");
_ = tone_14(520d, t_62, (Val)(0.18d), "sawtooth", 0.07d, sfxGain_4, 180d, 0.3d);
goto Lt13;
Lt13_7: ;
_ = noise_15(t_62, 0.55d, 400d, 2600d, 0.3d, 0.8d, "bandpass");
goto Lt13;
Lt13_8: ;
_ = noise_15(t_62, 0.6d, 160d, 50d, 0.5d, 0.6d, "lowpass");
_ = tone_14(70d, t_62, (Val)(0.5d), "sine", 0.4d, sfxGain_4, 40d, 0d);
goto Lt13;
Lt13_9: ;
_ = noise_15(t_62, 0.9d, 300d, 3000d, 0.3d, 0.9d, "bandpass");
_ = J.M(J.A(0d, 4d, 7d, 12d), N.forEach, ref S[99], J.F2((_8, n_64, i_65) => tone_14(hz_17(J.N(n_64)), J.Add(t_62, (Val)((J.N(i_65) * 0.05d))), (Val)(0.7d), "triangle", 0.14d, sfxGain_4, Val.Null, 0.6d)));
goto Lt13;
Lt13_10: ;
_ = noise_15(t_62, 0.12d, 1200d, 300d, 0.3d, 1d, "bandpass");
_ = tone_14(220d, t_62, (Val)(0.1d), "square", 0.08d, sfxGain_4, 110d, 0.3d);
goto Lt13;
Lt13_11: ;
_ = tone_14(95d, t_62, (Val)(0.5d), "sawtooth", (0.13d * J.N(a_61)), sfxGain_4, 210d, 0.15d);
_ = noise_15(t_62, 0.45d, 220d, 700d, (0.12d * J.N(a_61)), 1.6d, "bandpass");
goto Lt13;
Lt13_12: ;
_ = tone_14(700d, t_62, (Val)(0.3d), "sine", 0.16d, sfxGain_4, 240d, 0.4d);
_ = J.M(J.A(19d, 24d, 31d), N.forEach, ref S[100], J.F2((_9, n_66, i_67) => tone_14(hz_17(J.N(n_66)), J.Add(J.Add(t_62, (Val)(0.05d)), (Val)((J.N(i_67) * 0.05d))), (Val)(0.5d), "triangle", 0.13d, sfxGain_4, Val.Null, 0.7d)));
goto Lt13;
Lt13_13: ;
_ = tone_14(500d, t_62, (Val)(0.18d), "sine", 0.22d, sfxGain_4, 1100d, 0.3d);
_ = noise_15(t_62, 0.15d, 1500d, 4000d, 0.12d, 1d, "bandpass");
goto Lt13;
Lt13_14: ;
_ = tone_14(240d, t_62, (Val)(0.3d), "sawtooth", 0.18d, sfxGain_4, 90d, 0.1d);
_ = noise_15(t_62, 0.2d, 700d, 200d, 0.2d, 1d, "bandpass");
goto Lt13;
Lt13_15: ;
_ = tone_14((420d + (Lib.Random() * 160d)), t_62, (Val)(0.06d), "triangle", 0.06d, sfxGain_4, Val.Null, 0d);
goto Lt13;
Lt13_16: ;
_ = tone_14(700d, t_62, (Val)(0.07d), "sine", 0.12d, sfxGain_4, 900d, 0d);
goto Lt13;
Lt13_17: ;
_ = noise_15(t_62, 1.4d, 1800d, 500d, 0.2d, 0.7d, "bandpass");
goto Lt13;
Lt13_18: ;
_ = J.M(J.A(0d, 7d, 12d, 16d), N.forEach, ref S[101], J.F2((_10, n_68, i_69) => tone_14(hz_17(J.N(n_68)), J.Add(t_62, (Val)((J.N(i_69) * 0.09d))), (Val)(1.4d), "sine", 0.2d, sfxGain_4, Val.Null, 0.8d)));
_ = noise_15(t_62, 0.5d, 600d, 2400d, 0.2d, 1d, "bandpass");
goto Lt13;
Lt13_19: ;
_ = J.M(J.A(12d, 16d, 19d, 24d, 28d), N.forEach, ref S[102], J.F2((_11, n_70, i_71) => tone_14(hz_17(J.N(n_70)), J.Add(t_62, (Val)((J.N(i_71) * 0.11d))), (Val)(1.2d), "sine", 0.18d, sfxGain_4, Val.Null, 0.9d)));
goto Lt13;
Lt13_20: ;
_ = J.M(J.A(7d, 9d, 12d), N.forEach, ref S[103], J.F2((_12, n_72, i_73) => tone_14(hz_17(J.N(n_72)), J.Add(t_62, (Val)((J.N(i_73) * 0.08d))), (Val)(0.6d), "triangle", 0.15d, sfxGain_4, Val.Null, 0.5d)));
goto Lt13;
Lt13_21: ;
_ = J.M(J.M(J.A(0d, 4d, 7d, 12d, 16d, 19d, 24d), N.slice, ref S[104], 0d, Lib.Max(1d, Lib.Round((7d * J.N(a_61))))), N.forEach, ref S[105], J.F2((_13, n_74, i_75) => { _ = tone_14(hz_17(J.N(n_74)), J.Add(t_62, (Val)((J.N(i_75) * 0.09d))), (Val)((0.8d + (1.8d * J.N(a_61)))), "sine", (0.05d + (0.12d * J.N(a_61))), sfxGain_4, Val.Null, 1d);
if ((J.N(a_61) > 0.5d)) { _ = tone_14(hz_17((J.N(n_74) - 12d)), J.Add(t_62, (Val)((J.N(i_75) * 0.09d))), (Val)((2.4d * J.N(a_61))), "triangle", (0.08d * J.N(a_61)), sfxGain_4, Val.Null, 1d);
}
return default(Val);
}));
goto Lt13;
Lt13_22: ;
_ = J.M(J.A(0d, 4d, 7d, 12d, 16d, 19d, 24d), N.forEach, ref S[106], J.F2((_14, n_76, i_77) => { _ = tone_14(hz_17((J.N(n_76) - 12d)), J.Add(t_62, (Val)((J.N(i_77) * 0.16d))), (Val)(5d), "sine", 0.16d, sfxGain_4, Val.Null, 1d);
_ = tone_14(hz_17(J.N(n_76)), J.Add(J.Add(t_62, (Val)((J.N(i_77) * 0.16d))), (Val)(0.02d)), (Val)(4d), "triangle", 0.09d, sfxGain_4, Val.Null, 1d);
return default(Val);
}));
_ = noise_15(t_62, 3.5d, 200d, 5000d, 0.2d, 0.5d, "bandpass");
goto Lt13;
Lt13_23: ;
_ = tone_14(280d, t_62, (Val)(0.2d), "sine", 0.2d, sfxGain_4, 720d, 0.2d);
_ = noise_15(t_62, 0.18d, 500d, 1400d, 0.1d, 2d, "bandpass");
goto Lt13;
Lt13_24: ;
_ = noise_15(t_62, 0.35d, 1600d, 300d, 0.28d, 0.8d, "bandpass");
_ = tone_14(420d, t_62, (Val)(0.15d), "sine", 0.1d, sfxGain_4, 180d, 0.2d);
goto Lt13;
Lt13_25: ;
_ = J.M(J.A(24d, 31d, 36d, 43d), N.forEach, ref S[107], J.F2((_15, n_78, i_79) => tone_14(hz_17(J.N(n_78)), J.Add(t_62, (Val)((J.N(i_79) * 0.04d))), (Val)(0.5d), "sine", 0.09d, sfxGain_4, Val.Null, 0.8d)));
_ = noise_15(t_62, 0.4d, 5000d, 2500d, 0.08d, 3d, "bandpass");
goto Lt13;
Lt13_26: ;
_ = tone_14(900d, t_62, (Val)(0.18d), "square", 0.07d, sfxGain_4, 600d, 0.4d);
_ = tone_14(1350d, t_62, (Val)(0.12d), "triangle", 0.08d, sfxGain_4, Val.Null, 0.4d);
goto Lt13;
Lt13_27: ;
_ = J.M(J.A(12d, 19d, 24d), N.forEach, ref S[108], J.F2((_16, n_80, i_81) => tone_14(hz_17(J.N(n_80)), J.Add(t_62, (Val)((J.N(i_81) * 0.07d))), (Val)(0.5d), "triangle", 0.14d, sfxGain_4, Val.Null, 0.5d)));
goto Lt13;
Lt13_28: ;
_ = J.M(J.A(J.A(0d, 0d, 0.18d), J.A(4d, 0.16d, 0.18d), J.A(7d, 0.32d, 0.18d), J.A(12d, 0.48d, 0.5d), J.A(7d, 0.98d, 0.16d), J.A(12d, 1.14d, 0.16d), J.A(16d, 1.3d, 0.16d), J.A(19d, 1.46d, 1.4d), J.A(24d, 1.46d, 1.4d)), N.forEach, ref S[109], J.F1((_17, p17_0) => { Val n_82 = J.At(p17_0, 0d);
Val d_83 = J.At(p17_0, 1d);
Val l_84 = J.At(p17_0, 2d);
_ = tone_14(hz_17(J.N(n_82)), J.Add(t_62, d_83), J.Add(l_84, (Val)(0.3d)), "triangle", 0.17d, sfxGain_4, Val.Null, 1d);
_ = tone_14(hz_17((J.N(n_82) - 12d)), J.Add(t_62, d_83), J.Add(l_84, (Val)(0.2d)), "sine", 0.12d, sfxGain_4, Val.Null, 1d);
return default(Val);
}));
_ = noise_15(J.Add(t_62, (Val)(1.46d)), 1.2d, 4000d, 1500d, 0.05d, 1d, "bandpass");
goto Lt13;
Lt13_29: ;
_ = J.M(J.A(24d, 31d, 28d, 36d), N.forEach, ref S[110], J.F2((_18, n_85, i_86) => tone_14(hz_17(J.N(n_85)), J.Add(t_62, (Val)((J.N(i_86) * 0.13d))), (Val)(2.2d), "sine", 0.16d, sfxGain_4, Val.Null, 1d)));
goto Lt13;
Lt13_30: ;
{ double v_87 = (Lib.Max(0.01d, Lib.Min(1d, J.N(a_61))) * 0.09d);
_ = tone_14(hz_17((36d + (Math.Floor((Lib.Random() * 5d)) * 2d))), t_62, (Val)(0.35d), "sine", v_87, sfxGain_4, Val.Null, 0.8d);
_ = tone_14(hz_17(43d), J.Add(t_62, (Val)(0.09d)), (Val)(0.3d), "sine", (v_87 * 0.7d), sfxGain_4, Val.Null, 0.8d);
goto Lt13;
}
Lt13_31: ;
_ = J.M(J.A(24d, 28d, 31d, 36d, 40d), N.forEach, ref S[111], J.F2((_19, n_88, i_89) => tone_14(hz_17(J.N(n_88)), J.Add(t_62, (Val)((J.N(i_89) * 0.07d))), (Val)(0.9d), "triangle", 0.13d, sfxGain_4, Val.Null, 0.9d)));
goto Lt13;
Lt13_32: ;
_ = noise_15(J.Add(t_62, (Val)(0.25d)), 2.4d, 260d, 50d, (0.32d * J.N(a_61)), 0.5d, "lowpass");
_ = noise_15(J.Add(t_62, (Val)(0.2d)), 0.3d, 900d, 200d, (0.12d * J.N(a_61)), 0.8d, "bandpass");
goto Lt13;
Lt13_33: ;
_ = tone_14(500d, t_62, (Val)(0.7d), "sine", 0.14d, sfxGain_4, 110d, 0.4d);
goto Lt13;
Lt13_34: ;
_ = tone_14(70d, t_62, (Val)(0.35d), "sine", 0.3d, sfxGain_4, 40d, 0.2d);
_ = noise_15(t_62, 0.25d, 300d, 120d, 0.12d, 1d, "bandpass");
goto Lt13;
Lt13_35: ;
_ = J.M(J.A(J.A((-24d), 0.32d), J.A((-12d), 0.16d), J.A((-5d), 0.09d), J.A(2d, 0.05d)), N.forEach, ref S[112], J.F1((_20, p20_0) => { Val n_90 = J.At(p20_0, 0d);
Val v_91 = J.At(p20_0, 1d);
return tone_14(hz_17(J.N(n_90)), t_62, (Val)(3.2d), "sine", v_91, sfxGain_4, (hz_17(J.N(n_90)) * 0.985d), 0.9d); }));
_ = noise_15(t_62, 0.3d, 1800d, 600d, 0.06d, 2d, "bandpass");
goto Lt13;
Lt13_36: ;
_ = tone_14(hz_17((-12d)), t_62, (Val)(1.6d), "triangle", 0.2d, sfxGain_4, hz_17((-5d)), 0.7d);
_ = tone_14(hz_17((-5d)), J.Add(t_62, (Val)(0.05d)), (Val)(1.5d), "sine", 0.12d, sfxGain_4, hz_17(0d), 0.7d);
_ = noise_15(t_62, 1.2d, 600d, 300d, 0.05d, 2d, "bandpass");
goto Lt13;
Lt13: ; }
return default(Val);
}
public static Val bell_26(Val n_92, double a_93) { if ((!J.T(ctx_1) || !J.Eq(J.Get(ctx_1, N.state, ref S[113]), (Val)("running")))) { return default(Val);
}
Val t_94 = J.Get(ctx_1, N.currentTime, ref S[114]);
_ = tone_14(hz_17(J.N(n_92)), t_94, (Val)(2.6d), "sine", (0.16d * a_93), sfxGain_4, Val.Null, 0.6d);
_ = tone_14(hz_17(J.N(J.Add(n_92, (Val)(12d)))), t_94, (Val)(1.2d), "sine", (0.05d * a_93), sfxGain_4, Val.Null, 0.6d);
_ = tone_14(hz_17(J.N(J.Add(n_92, (Val)(19d)))), t_94, (Val)(0.5d), "triangle", (0.02d * a_93), sfxGain_4, Val.Null, 0.6d);
return default(Val);
}
public static Val setMusic_27(Val name_95) { _ = (wantStyle_25 = (J.T(out Val t14, J.GetK(STYLES_23, name_95)) ? t14 : J.Get(STYLES_23, N.home, ref S[115])));
return default(Val);
}
public static Val updateAudio_28() { if ((!J.T(ctx_1) || !J.Eq(J.Get(ctx_1, N.state, ref S[116]), (Val)("running")))) { return default(Val);
}
Val t_96 = J.Get(ctx_1, N.currentTime, ref S[117]);
while (J.Lt(nextNote_8, J.Add(t_96, (Val)(0.4d)))) { if (((step_9 % 8d) == 0d)) { _ = (style_24 = wantStyle_25);
}
double beat_97 = J.Gn(style_24, N.beat, ref S[118]);
double bar_98 = Math.Floor((step_9 / 8d));
Val chords_99 = ((awake_7 > 0.5d) ? CHORDS_AWAKE_22 : CHORDS_ASLEEP_21);
Val ch_100 = J.M(J.At(chords_99, (bar_98 % 4d)), N.map, ref S[119], J.F1((_24, n_102) => J.Add(n_102, J.Get(style_24, N.tr, ref S[120]))));
if (((step_9 % 8d) == 0d)) { { Arr t15 = J.It(ch_100); for (int it15 = 0; it15 < t15.n; it15++) { Val n_103 = t15.a[it15];
{ _ = tone_14(hz_17((J.N(n_103) - 12d)), nextNote_8, (Val)((beat_97 * 8.4d)), "sine", 0.085d, musicGain_3, Val.Null, 0.6d);
_ = tone_14(hz_17(J.N(n_103)), nextNote_8, (Val)((beat_97 * 8.2d)), "triangle", 0.02d, musicGain_3, Val.Null, 0.6d);
} } }
}
double dens_101 = (((awake_7 > 0.5d) ? 0.62d : 0.3d) * J.Gn(style_24, N.dens, ref S[121]));
if ((Lib.Random() < dens_101)) { Val n_104 = J.Add(J.Add(J.At(ch_100, Math.Floor((Lib.Random() * J.Len(ch_100)))), (Val)(((Lib.Random() < 0.5d) ? 12d : 24d))), (Val)(((Lib.Random() < 0.25d) ? 2d : 0d)));
_ = tone_14(hz_17(J.N(n_104)), nextNote_8, (Val)(1.6d), J.Get(style_24, N.voice, ref S[122]), ((awake_7 > 0.5d) ? 0.075d : 0.05d), musicGain_3, Val.Null, 1d);
}
if (((awake_7 > 0.5d) && ((step_9 % 4d) == 0d))) { _ = tone_14(hz_17((J.N(J.At(ch_100, 0d)) - 24d)), nextNote_8, (Val)((beat_97 * 3.6d)), "triangle", 0.07d, musicGain_3, Val.Null, 0.2d);
}
_ = (nextNote_8 = J.Add(nextNote_8, (Val)(beat_97)));
step_9++;
}
return default(Val);
}
}
}
