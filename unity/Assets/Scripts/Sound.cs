// All sound is worked out as it plays: no recordings. The same voices, notes and slow music as the browser version.
#if !WISP_GAME // the small first version; the full game does this another way
using System.Collections.Generic;
using UnityEngine;

namespace Wisp {
  public class Sound : MonoBehaviour {
    struct Voice { public int kind; public bool music; public double t0, ph; public float dur, f0, f1, vol, wet, q, z1, z2, b0, b1, b2, a1, a2; public int n; }
    static readonly List<Voice> wait = new List<Voice>(); readonly List<Voice> live = new List<Voice>(); static int rate = 48000; static double clock; static double now; static float awake, master = 0.8f; uint seed = 12345; float[] d1, d2, d3; int i1, i2, i3; float l1, l2, l3;
    public static float MusicVol = 0.34f, SfxVol = 0.55f;
    void Awake() { rate = AudioSettings.outputSampleRate; d1 = new float[(int)(rate * 0.23f)]; d2 = new float[(int)(rate * 0.37f)]; d3 = new float[(int)(rate * 0.53f)]; var s = gameObject.AddComponent<AudioSource>(); s.clip = AudioClip.Create("quiet", rate, 1, rate, false); s.loop = true; s.Play(); next = 0.4; ready = true; }
    bool ready;
    // kind: 0 sine, 1 triangle, 2 saw, 3 square, 4 band of noise, 5 low noise
    static void Put(Voice v) { lock (wait) if (wait.Count < 96) wait.Add(v); }
    static void Tone(float f, double t, float dur, int kind, float vol, float slide = 0, float wet = 0.3f, bool music = false) => Put(new Voice { kind = kind, music = music, t0 = now + t, dur = dur, f0 = f, f1 = slide > 0 ? slide : f, vol = vol, wet = wet });
    static void Noise(double t, float dur, float f0, float f1, float vol, float q = 1, bool low = false) => Put(new Voice { kind = low ? 5 : 4, t0 = now + t, dur = dur, f0 = f0, f1 = Mathf.Max(30, f1), vol = vol, q = q });
    static readonly int[] Pent = { 0, 2, 4, 7, 9, 12, 14, 16, 19, 21, 24 }; static float Hz(float s) => 261.63f * Mathf.Pow(2, s / 12); static int chain; static double moteT = -9;
    static void Run(int kind, float len, float vol, float gap, float wet, params int[] n) { for (int i = 0; i < n.Length; i++) Tone(Hz(n[i]), i * gap, len, kind, vol, 0, wet); }
    public static void Play(string s, float a = 1) { switch (s) {
        case "jump": Tone(300, 0, 0.16f, 1, 0.18f, 560, 0.1f); break; case "land": Noise(0, 0.12f, 300, 90, 0.25f, 0.7f, true); break; case "step": Noise(0, 0.05f, 900 + Random.value * 500, 300, 0.05f, 1.2f); break; case "dodge": Noise(0, 0.22f, 500, 2200, 0.16f, 1.5f); break; case "glide": Noise(0, 0.35f, 700, 1300, 0.08f, 2); break;
        case "mote": if (now - moteT > 1.2) chain = 0; moteT = now; int m = Pent[Mathf.Min(chain++, Pent.Length - 1)]; Tone(Hz(m + 12), 0, 0.3f, 0, 0.2f, 0, 0.5f); Tone(Hz(m + 24), 0.03, 0.2f, 0, 0.07f); break;
        case "ember": Noise(0, 0.3f, 2200, 400, 0.22f, 1.2f); Tone(520, 0, 0.18f, 2, 0.07f, 180); break; case "gust": Noise(0, 0.55f, 400, 2600, 0.3f, 0.8f); break; case "terra": Noise(0, 0.6f, 160, 50, 0.5f, 0.6f, true); Tone(70, 0, 0.5f, 0, 0.4f, 40, 0); break;
        case "combo": Noise(0, 0.9f, 300, 3000, 0.3f, 0.9f); Run(1, 0.7f, 0.14f, 0.05f, 0.6f, 0, 4, 7, 12); break; case "hit": Noise(0, 0.12f, 1200, 300, 0.3f); Tone(220, 0, 0.1f, 3, 0.08f, 110); break; case "pop": Tone(500, 0, 0.18f, 0, 0.22f, 1100); Noise(0, 0.15f, 1500, 4000, 0.12f); break;
        case "hurt": Tone(240, 0, 0.3f, 2, 0.18f, 90, 0.1f); Noise(0, 0.2f, 700, 200, 0.2f); break; case "talk": Tone(420 + Random.value * 160, 0, 0.06f, 1, 0.06f, 0, 0); break; case "ui": Tone(700, 0, 0.07f, 0, 0.12f, 900, 0); break; case "burn": Noise(0, 1.4f, 1800, 500, 0.2f, 0.7f); break;
        case "brazier": Run(0, 1.4f, 0.2f, 0.09f, 0.8f, 0, 7, 12, 16); Noise(0, 0.5f, 600, 2400, 0.2f); break; case "wisp": Run(0, 1.2f, 0.18f, 0.11f, 0.9f, 12, 16, 19, 24, 28); break; case "windmill": Run(1, 0.6f, 0.15f, 0.08f, 0.5f, 7, 9, 12); break;
        case "heart": Run(0, 5, 0.16f, 0.16f, 1, -12, -8, -5, 0, 4, 7, 12); Run(1, 4, 0.09f, 0.16f, 1, 0, 4, 7, 12, 16, 19, 24); Noise(0, 3.5f, 200, 5000, 0.2f, 0.5f); break; case "tide": Tone(280, 0, 0.2f, 0, 0.2f, 720, 0.2f); Noise(0, 0.18f, 500, 1400, 0.1f, 2); break; case "splash": Noise(0, 0.35f, 1600, 300, 0.28f, 0.8f); Tone(420, 0, 0.15f, 0, 0.1f, 180, 0.2f); break;
        case "ice": Run(0, 0.5f, 0.09f, 0.04f, 0.8f, 24, 31, 36, 43); Noise(0, 0.4f, 5000, 2500, 0.08f, 3); break; case "chime": Run(0, 2.2f, 0.16f, 0.13f, 1, 24, 31, 28, 36); break; case "twinkle": float v = Mathf.Clamp(a, 0.01f, 1) * 0.09f; Tone(Hz(36 + Random.Range(0, 5) * 2), 0, 0.35f, 0, v, 0, 0.8f); Tone(Hz(43), 0.09, 0.3f, 0, v * 0.7f, 0, 0.8f); break;
        case "spark": Run(1, 0.9f, 0.13f, 0.07f, 0.9f, 24, 28, 31, 36, 40); break; case "fall": Tone(500, 0, 0.7f, 0, 0.14f, 110, 0.4f); break; } }
    // slow chords and stray plucked notes, a little ahead of time
    static readonly int[][] Asleep = { new[] { -3, 0, 4, 7 }, new[] { -5, -1, 2, 7 }, new[] { -7, -3, 0, 5 }, new[] { -5, -1, 2, 5 } }, Woken = { new[] { 0, 4, 7, 12 }, new[] { -3, 0, 4, 9 }, new[] { -7, -3, 0, 5 }, new[] { -5, -1, 2, 7 } }; double next; int step; float beat = 0.48f, dens = 1; int tr, voice; public static bool OnMain; public static float Awake01 { set => awake = value; }
    void Update() { if (!ready) return; now = System.Threading.Volatile.Read(ref clock); master = Mathf.MoveTowards(master, 0.8f, Time.deltaTime); if (next < now) next = now + 0.1; while (next < now + 0.4) { if (step % 8 == 0) { beat = OnMain ? 0.42f : 0.48f; dens = OnMain ? 1.15f : 1; tr = OnMain ? 2 : 0; voice = OnMain ? 1 : 0; }
        bool w = awake > 0.5f; var ch = (w ? Woken : Asleep)[step / 8 % 4]; double t = next - now; if (step % 8 == 0) foreach (int n in ch) { Tone(Hz(n + tr - 12), t, beat * 8.4f, 0, 0.085f, 0, 0.6f, true); Tone(Hz(n + tr), t, beat * 8.2f, 1, 0.02f, 0, 0.6f, true); }
        if (Random.value < (w ? 0.62f : 0.3f) * dens) Tone(Hz(ch[Random.Range(0, 4)] + tr + (Random.value < 0.5f ? 12 : 24) + (Random.value < 0.25f ? 2 : 0)), t, 1.6f, voice, w ? 0.075f : 0.05f, 0, 1, true); if (w && step % 4 == 0) Tone(Hz(ch[0] + tr - 24), t, beat * 3.6f, 1, 0.07f, 0, 0.2f, true); next += beat; step++; } }
    void OnAudioFilterRead(float[] data, int ch) { if (d3 == null) return; lock (wait) { live.AddRange(wait); wait.Clear(); } int n = data.Length / ch; double c0 = clock, dt = 1.0 / rate; for (int i = live.Count - 1; i >= 0; i--) if (live[i].t0 + live[i].dur < c0) { live[i] = live[live.Count - 1]; live.RemoveAt(live.Count - 1); }
      if (dry == null || dry.Length < n) { dry = new float[n]; wetB = new float[n]; } System.Array.Clear(dry, 0, n); System.Array.Clear(wetB, 0, n);
      for (int k = 0; k < live.Count; k++) { var v = live[k]; float bus = v.music ? MusicVol : SfxVol, att = Mathf.Min(0.02f, v.dur * 0.2f); if (v.kind > 3) att = v.dur * 0.15f; float up = Mathf.Log(v.vol / 0.0001f), ratio = Mathf.Log(v.f1 / v.f0);
        float f = v.f0, env = 0, envTo = 0; for (int s = 0; s < n; s++) { float t = (float)(c0 + s * dt - v.t0); if (t < 0) continue; if (t >= v.dur) break;
          if ((v.n++ & 31) == 0 || s == 0) { f = v.f0 * Mathf.Exp(ratio * t / v.dur); env = t < att ? 0.0001f * Mathf.Exp(up * t / att) : v.vol * Mathf.Exp(-up * (t - att) / (v.dur - att)); if (v.kind > 3) { float w = 2 * Mathf.PI * Mathf.Min(f, rate * 0.45f) / rate, sn = Mathf.Sin(w), cs = Mathf.Cos(w), q = v.kind == 5 ? Mathf.Pow(10, v.q / 20) : v.q, al = sn / (2 * q), a0 = 1 + al; if (v.kind == 5) { v.b0 = v.b2 = (1 - cs) / 2 / a0; v.b1 = (1 - cs) / a0; } else { v.b0 = al / a0; v.b1 = 0; v.b2 = -al / a0; } v.a1 = -2 * cs / a0; v.a2 = (1 - al) / a0; } } envTo += (env - envTo) * (envTo == 0 ? 1 : 0.06f);
          float x; if (v.kind > 3) { seed = seed * 1664525 + 1013904223; float r = (seed >> 8) / 8388608f - 1; x = v.b0 * r + v.z1; v.z1 = v.b1 * r - v.a1 * x + v.z2; v.z2 = v.b2 * r - v.a2 * x; }
          else { v.ph += f * dt; v.ph -= System.Math.Floor(v.ph); float p = (float)v.ph; x = v.kind == 0 ? Mathf.Sin(p * 6.2831853f) : v.kind == 1 ? 1 - 4 * Mathf.Abs(p - 0.5f) : v.kind == 2 ? 2 * p - 1 : p < 0.5f ? 1 : -1; }
          x *= envTo; dry[s] += x * bus; wetB[s] += x * v.wet; } live[k] = v; }
      for (int s = 0; s < n; s++) { float w = wetB[s] * 0.5f, a = d1[i1], b = d2[i2], c = d3[i3]; l1 += (a - l1) * 0.27f; l2 += (b - l2) * 0.27f; l3 += (c - l3) * 0.27f; d1[i1] = w + l1 * 0.42f; d2[i2] = w + l2 * 0.36f; d3[i3] = w + l3 * 0.3f; if (++i1 == d1.Length) i1 = 0; if (++i2 == d2.Length) i2 = 0; if (++i3 == d3.Length) i3 = 0;
        float o = (dry[s] + (l1 + l2 + l3) * 0.5f) * master; o = o / (1 + Mathf.Abs(o) * 0.25f); for (int k = 0; k < ch; k++) data[s * ch + k] = o; }
      System.Threading.Volatile.Write(ref clock, c0 + n * dt); }
    float[] dry, wetB;
  }
}
#endif
