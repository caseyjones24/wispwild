#if WISP_GAME
// Plays what the game's own audio.js builds (Js/Synth.cs). Put it on any object before the game starts: from then on the game finds an AudioContext, and its
// state is "running" while the game is in front. When the player leaves, the sound fades within a hundredth of a second and its clock stands still, so the music goes on where it was.
using System;
using UnityEngine;

namespace Wisp {
  public sealed class Speaker : MonoBehaviour {
    public static bool Hush, EvenAway; // Hush: silence until it is false again. EvenAway: keep playing behind other windows, for a test
    AudioSource source; volatile bool on, broken; bool away, asleep; volatile string fault; volatile int rate = 48000; float level; readonly float[] some = new float[128]; int used = 128; float from, to; double part = 1; Js.AudioContext playing;
    void Awake() {
      rate = AudioSettings.outputSampleRate; Js.AudioContext.Rate = rate; Js.AudioContext.Install(); AudioSettings.OnAudioConfigurationChanged += Changed;
      source = gameObject.AddComponent<AudioSource>(); source.clip = AudioClip.Create("quiet", rate, 1, rate, false); source.loop = true; source.spatialBlend = 0; source.priority = 0; Set(); source.Play(); }
    void OnDestroy() { AudioSettings.OnAudioConfigurationChanged -= Changed; on = Js.AudioContext.Heard = false; }
    // Headphones put in, another television: Unity stops everything that was playing, and the new device may want another number of samples a second.
    void Changed(bool device) { rate = AudioSettings.outputSampleRate; source.Play(); }
    void Set() => on = Js.AudioContext.Heard = !broken && !Hush && !asleep && (!away || EvenAway);
    void OnApplicationFocus(bool here) { away = !here; Set(); } void OnApplicationPause(bool still) { asleep = still; Set(); }
    void Update() { Set(); if (on && !source.isPlaying) source.Play(); if (fault != null) { Debug.LogError("sound stopped: " + fault); fault = null; } }

    // On the sound thread. The limiter that keeps the loudest moments whole sits in the AudioContext.
    void OnAudioFilterRead(float[] data, int channels) {
      Array.Clear(data, 0, data.Length); var next = Js.AudioContext.Now; if (level <= 0 && !ReferenceEquals(playing, next)) { playing = next; used = some.Length; part = 1; } var c = playing; bool go = on && ReferenceEquals(c, next); // another game began: the last one fades out first
      if (c == null || broken || !go && level <= 0) return;
      try { double step = c.rate / rate; for (int i = 0; i + channels <= data.Length; i += channels) { level = go ? Math.Min(1, level + 1 / 480f) : Math.Max(0, level - 1 / 480f); if (level <= 0) return; float y; if (step == 1) y = Next(c); else { while (part >= 1) { from = to; to = Next(c); part--; } y = from + (to - from) * (float)part; part += step; }
          data[i] = y *= level; if (channels > 1) data[i + 1] = y; } } // left and right only: with more loudspeakers a browser leaves the others silent too
      catch (Exception e) { broken = true; fault = e.ToString(); } }
    float Next(Js.AudioContext c) { if (used == some.Length) { c.Play(some, 0, used); used = 0; } return some[used++]; }
  }
}
#endif
