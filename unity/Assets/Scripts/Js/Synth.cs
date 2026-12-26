// The browser's sound maker (WebAudio), as far as the game's own audio.js uses it, so that every sound and tune plays here without being rewritten.
// The game's thread only makes parts and leaves notes about them (Send). The thread that feeds the loudspeakers picks the notes up at the start of
// a block of 128 samples and then pulls the sound through the parts that are awake; it never waits and never asks for memory. A part whose sound is
// over falls asleep: nothing awake points at it any more, so it is cleared away once the game has let go of it, and its room is used again.
// Everything is one channel, because the game never places a sound left or right.
using System;
using System.Threading;

namespace Wisp.Js {
  // A line from one part to the next, or into one of its numbers (a wobble in pitch or loudness).
  sealed class SoundWire { public AudioNode from, to; public AudioParam into; public SoundWire nextOut, prevIn, nextIn; public bool on; }
  // A planned change of a number: be v at that moment, or arrive there in a straight line or a curve, or drift towards it from then on.
  sealed class SoundMark { public int kind; public double at, v, k, step; public SoundMark next; }

  public sealed class AudioParam : Native {
    internal const int Jump = 0, Line = 1, Curve = 2, Drift = 3; const int Block = AudioContext.Block;
    readonly AudioContext cx; internal double v; bool planned; internal SoundWire ins; // what follows belongs to the sound thread: v was right at sample `at`
    SoundMark next, last; double at, late, goal, drift; bool begun;
    internal AudioParam(AudioContext c, double v) { cx = c; this.v = v; }
    public override Val Get(int id) => id == N.value ? (float)v : base.Get(id);
    public override void Set(int id, Val x) { if (id != N.value) base.Set(id, x); else if (planned) Plan(Jump, x, cx.Time); else v = (float)J.N(x); }
    Val Plan(int kind, in Val x, double t, double k = 0) { double y = (float)J.N(x); if (double.IsNaN(y) || double.IsInfinity(y) || double.IsNaN(t) || double.IsInfinity(t)) throw new JsError("a sound was given a number that is none"); planned = true; cx.Send(AudioContext.Plan, this, new SoundMark { kind = kind, v = y, at = t, k = k }); return this; }
    public override Val Do(int id, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { switch (id) {
        case N.setValueAtTime: return Plan(Jump, a, J.N(b)); case N.linearRampToValueAtTime: return Plan(Line, a, J.N(b)); case N.exponentialRampToValueAtTime: return Plan(Curve, a, J.N(b));
        case N.setTargetAtTime: return Plan(Drift, a, J.N(b), 1 / Math.Max(1e-4, J.N(c) * cx.rate)); case N.cancelScheduledValues: cx.Send(AudioContext.Forget, this, null, J.N(a)); return this; } return base.Do(id, n, a, b, c, d, all); }

    // ---- on the sound thread ----
    internal void Take(SoundMark m, long now) { m.at = cx.Frame(m.at); if (next == null) late = cx.Late(m.at, now); m.at += late; if (!begun) { begun = true; at = now; }
      if (next == null) next = last = m; else if (m.at >= last.at) { last.next = m; last = m; } else if (m.at < next.at) { m.next = next; next = m; } else { var p = next; while (p.next.at <= m.at) p = p.next; m.next = p.next; p.next = m; } }
    internal void Forget(double t) { t = cx.Frame(t); if (next == null) return; if (next.at >= t) { next = last = null; return; } var p = next; while (p.next != null && p.next.at < t) p = p.next; p.next = null; last = p; }
    double Drifted(double n) => goal + (v - goal) * Math.Exp((at - n) * drift);
    void Walk(long n) { while (next != null && next.at <= n) { var m = next; next = m.next; if (next == null) last = null; if (drift > 0) v = Drifted(m.at); drift = 0; if (m.kind == Drift) { goal = m.v; drift = m.k; } else v = m.v; at = m.at; } }
    // From sample n on: for how many of the next `left` samples one rule holds, the first value, and its step. how: 0 it stays, 1 add the step, 2 times the step.
    internal int Span(long n, int left, out double a, out double step, out int how) {
      Walk(n); a = v; step = 0; how = 0; var m = next; if (m != null) { double d = Math.Ceiling(m.at) - n; if (d < left) left = (int)d;
        if (m.kind == Line) { step = (m.v - v) / (m.at - at); a = v + step * (n - at); how = 1; return left; }
        if (m.kind == Curve && v * m.v > 0) { if (m.step == 0) { m.k = Math.Log(m.v / v) / (m.at - at); m.step = Math.Exp(m.k); } a = v * Math.Exp(m.k * (n - at)); step = m.step; how = 2; return left; } }
      if (drift > 0) { a = Drifted(n); if (Math.Abs(a - goal) < 1e-7) { a = v = goal; drift = 0; return left; } if (left > 16) left = 16; step = (Drifted(n + left) - a) / left; how = 1; } return left; }
    // One value holds for the whole block.
    internal bool Still(long n) { Walk(n); return ins == null && drift == 0 && (next == null || (next.kind == Jump || next.kind == Drift) && next.at >= n + Block); }
    internal void Pull() { for (var w = ins; w != null; w = w.nextIn) w.from.Pull(); }
    internal double At(long n, int i) { Span(n + i, 1, out double a, out _, out _); for (var w = ins; w != null; w = w.nextIn) if (w.from.b != null) a += w.from.b[i] * w.from.k; return a; }
    internal void Fill(long n, float[] o) { for (int i = 0; i < Block;) { int c = i + Span(n + i, Block - i, out double a, out double s, out int how); if (how == 2) for (; i < c; i++) { o[i] = (float)a; a *= s; } else for (; i < c; i++) { o[i] = (float)a; a += s; } }
      for (var w = ins; w != null; w = w.nextIn) { var x = w.from.b; float k = w.from.k; if (x != null) for (int i = 0; i < Block; i++) o[i] += x[i] * k; } }
  }

  public abstract class AudioNode : Native {
    protected const int Block = AudioContext.Block; protected readonly AudioContext cx; internal SoundWire outs, ins; internal AudioNode prev, next; internal bool awake;
    internal float[] b; internal float k; float[] own; long done = -1; bool busy; protected bool loop; // what it gave in this block is b times k; no b is silence
    protected AudioNode(AudioContext c) { cx = c; }
    public override Val Get(int id) => id == N.context ? cx : base.Get(id);
    public override Val Do(int id, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) {
      if (id == N.connect) { var w = a.o is AudioNode q ? new SoundWire { from = this, to = q } : a.o is AudioParam p ? new SoundWire { from = this, into = p } : throw new JsError("a sound can only be connected to a sound part"); cx.Send(AudioContext.Join, this, w); return a; }
      if (id == N.disconnect) { cx.Send(AudioContext.Cut, this, a.o); return default; } return base.Do(id, n, a, b, c, d, all); }

    // ---- on the sound thread ----
    // Each part works once a block. In a loop the part that is asked again while it is still busy gives its last block, as in a browser: a loop is at least one block long.
    internal void Pull() { if (done == cx.now) return; done = cx.now; busy = true; Make(done); busy = false; }
    protected abstract void Make(long n);
    internal virtual bool Over(long now) => ins == null;
    protected float[] Own() => own ??= cx.Room();
    internal void Rest() { b = null; if (own != null) cx.Return(own); own = null; }
    // All that comes in: a single sound as it is, several added up in our own room. Null when all is quiet.
    protected float[] Sum(out float s) {
      loop = false; for (var w = ins; w != null; w = w.nextIn) { w.from.Pull(); loop |= w.from.busy; } float[] r = null; bool mixed = false; s = 1;
      for (var w = ins; w != null; w = w.nextIn) { var x = w.from.b; float g = w.from.k; if (x == null) continue; if (r == null) { r = x; s = g; continue; }
        if (mixed) { for (int i = 0; i < r.Length && i < x.Length; i++) r[i] += x[i] * g; } else { var o = Own(); for (int i = 0; i < o.Length && i < x.Length && i < r.Length; i++) o[i] = r[i] * s + x[i] * g; r = o; s = 1; mixed = true; } }
      return r; }
  }

  sealed class OutNode : AudioNode { public OutNode(AudioContext c) : base(c) { } protected override void Make(long n) { b = Sum(out k); } internal override bool Over(long now) => false; }

  sealed class GainNode : AudioNode {
    readonly AudioParam gain; public GainNode(AudioContext c) : base(c) { gain = new AudioParam(c, 1); }
    public override Val Get(int id) => id == N.gain ? gain : base.Get(id);
    protected override void Make(long n) {
      var x = Sum(out float s); gain.Pull(); if (x == null) { b = null; return; }
      if (gain.Still(n)) { k = s * (float)gain.v; b = k == 0 ? null : x; if (!loop || b == null) return; s = k; } // no work: the same samples, another loudness. In a loop they change under us, so copy them
      var o = Own(); if (loop && gain.Still(n)) for (int i = 0; i < Block; i++) o[i] = x[i] * s;
      else if (gain.ins != null) { var m = cx.sheet; gain.Fill(n, m); for (int i = 0; i < Block; i++) o[i] = x[i] * s * m[i]; }
      else for (int i = 0; i < Block;) { int c = i + gain.Span(n + i, Block - i, out double a, out double step, out int how); float g = (float)a * s, e = (float)step;
          if (how == 0) for (; i < c; i++) o[i] = x[i] * g; else if (how == 1) { e *= s; for (; i < c; i++) { o[i] = x[i] * g; g += e; } } else for (; i < c; i++) { o[i] = x[i] * g; g *= e; } }
      b = o; k = 1; }
  }

  // Something that sounds from one moment to another.
  abstract class SourceNode : AudioNode {
    protected double at = double.PositiveInfinity, end = double.PositiveInfinity, late; protected long first = long.MaxValue; protected bool soft, asked; protected SourceNode(AudioContext c) : base(c) { }
    public override Val Do(int id, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) {
      if (id == N.start) { if (asked) throw new JsError("a sound can only be started once"); asked = true; if (n > 1) From(J.N(b)); cx.Send(AudioContext.Begin, this, null, n > 0 && a.o != null ? J.N(a) : 0); cx.Flush(); return default; }
      if (id == N.stop) { cx.Send(AudioContext.End, this, null, n > 0 && a.o != null ? J.N(a) : 0); cx.Flush(); return default; } return base.Do(id, n, a, b, c, d, all); }
    protected virtual void From(double t) { }
    internal void Begin(double t, long now) { at = t <= 0 ? now : cx.Frame(t); late = cx.Late(at, now); at += late; soft = at < now; first = (long)Math.Ceiling(Math.Max(at, now)); cx.Wake(this); }
    internal void End(double t, long now) => end = Math.Ceiling(Math.Max(now, cx.Frame(t) + late));
    internal override bool Over(long now) => now >= end;
    // Which samples of this block it sounds in.
    protected bool Part(long n, out int i, out int to) { i = first <= n ? 0 : first - n >= Block ? Block : (int)(first - n); to = end - n >= Block ? Block : (int)Math.Max(0, end - n); if (i < to) return true; b = null; return false; }
    // One that comes in long after its time (the game stood still) would start in the middle of its swell with a click.
    protected void Give(float[] o, int i, int to) { if (i > 0) Array.Clear(o, 0, i); if (to < Block) Array.Clear(o, to, Block - to); if (soft) { soft = false; for (int j = 0; j < Block; j++) o[j] *= j / (float)Block; } b = o; k = 1; }
  }

  sealed class OscNode : SourceNode {
    static readonly string[] Names = { "sine", "square", "sawtooth", "triangle" };
    readonly AudioParam frequency; AudioParam detune; int type; uint ph; double picked = -1; float[] more, less; float mix;
    public OscNode(AudioContext c) : base(c) { frequency = new AudioParam(c, 440); }
    public override Val Get(int id) { switch (id) { case N.frequency: return frequency; case N.detune: return detune ??= new AudioParam(cx, 0); case N.type: return Names[type]; } return base.Get(id); }
    public override void Set(int id, Val v) { if (id == N.type) { int k = Array.IndexOf(Names, J.S(v)); if (k >= 0) type = k; } else base.Set(id, v); }
    protected override void Make(long n) {
      if (!Part(n, out int i, out int to)) return; frequency.Pull(); detune?.Pull(); var o = Own(); double per = 4294967296.0 / cx.rate, top = cx.rate / 2; if (detune != null) per *= Math.Pow(2, detune.At(n, i) / 1200); int from = i;
      if (frequency.ins != null) { var m = cx.sheet; frequency.Fill(n, m); Pick(m[i] * per); for (; i < to; i++) { int j = (int)(ph >> 20); float f = (int)(ph & 0xFFFFF) * Fine, x = more[j], y = less[j]; x += (more[j + 1] - x) * f; y += (less[j + 1] - y) * f; o[i] = x + (y - x) * mix; ph += (uint)(long)(Math.Max(-top, Math.Min(top, m[i])) * per); } }
      else while (i < to) { int c = frequency.Span(n + i, to - i, out double a, out double step, out int how); double z = how == 0 ? a : how == 1 ? a + step * c : a * Math.Pow(step, c); a = Math.Max(-top, Math.Min(top, a)); z = Math.Max(-top, Math.Min(top, z));
          // the place in the wave is a whole number that runs over by itself at the end of each wave
          long p0 = (long)(a * per), p1 = (long)(z * per); uint p = (uint)p0, add = (uint)((p1 - p0) / c), q = ph; c += i; Pick(a * per); var u = more; var v = less; float w = mix;
          if (w == 0) for (; i < c; i++) { int j = (int)(q >> 20); float x = u[j]; o[i] = x + (u[j + 1] - x) * ((int)(q & 0xFFFFF) * Fine); q += p; p += add; }
          else for (; i < c; i++) { int j = (int)(q >> 20); float f = (int)(q & 0xFFFFF) * Fine, x = u[j], y = v[j]; x += (u[j + 1] - x) * f; y += (v[j + 1] - y) * f; o[i] = x + (y - x) * w; q += p; p += add; }
          ph = q; }
      Give(o, from, to); }
    const float Fine = 1f / 1048576;
    // Sharp waves hold only the overtones that this pitch has room for, so that none folds back as a false tone: two tables, a third of an octave apart, mixed.
    void Pick(double turn) { if (turn == picked) return; picked = turn; var t = cx.waves.of[type]; if (type == 0) { more = less = t[0]; mix = 0; return; } double f = Math.Abs(turn) / 4294967296.0 * SoundWaves.Size, r = f > 0 ? Math.Max(0, Math.Min(SoundWaves.Count - 1, 1 + 3 * Math.Log(f, 2))) : 0; int k = (int)r; more = t[k]; less = t[Math.Min(k + 1, SoundWaves.Count - 1)]; mix = (float)(r - k); }
  }

  // One turn of each kind of wave, drawn from sines as Chromium does it: 36 tables, each with a fifth fewer overtones than the one before.
  sealed class SoundWaves {
    public const int Size = 4096, Count = 36; public readonly float[][][] of = { new float[1][], new float[Count][], new float[Count][], new float[Count][] };
    public SoundWaves() {
      var sin = new double[Size]; for (int i = 0; i < Size; i++) sin[i] = Math.Sin(2 * Math.PI * i / Size); var s = of[0][0] = new float[Size + 1]; for (int i = 0; i < Size; i++) s[i] = (float)sin[i];
      var re = new double[Size]; var im = new double[Size]; for (int type = 1; type < 4; type++) { double loud = 1;
        for (int t = 0; t < Count; t += 2) { Array.Clear(re, 0, Size); Array.Clear(im, 0, Size); Put(type, t, im, null); Put(type, t + 1, null, re); Turn(re, im, sin); // two tables in one go: one comes out as the real half, one as the other
          if (t == 0) { loud = 0; for (int i = 0; i < Size; i++) loud = Math.Max(loud, Math.Abs(re[i])); } var a = of[type][t] = new float[Size + 1]; var b = of[type][t + 1] = new float[Size + 1]; for (int i = 0; i <= Size; i++) { a[i] = (float)(re[i & Size - 1] / loud); b[i] = (float)(im[i & Size - 1] / loud); } } } }
    // the strength of every overtone, as a pair of turning arrows whose sum is a sine
    static void Put(int type, int t, double[] im, double[] re) { int most = Math.Min(Size / 2 - 1, (int)(Math.Pow(2, -t / 3.0) * Size / 2)); for (int h = 1; h <= most; h++) { double p = Math.PI * h, v = type == 2 ? 2 / p * (h % 2 == 1 ? 1 : -1) : h % 2 == 0 ? 0 : type == 1 ? 4 / p : 8 / (p * p) * (h % 4 == 1 ? 1 : -1); if (im != null) { im[h] -= v / 2; im[Size - h] += v / 2; } else { re[h] += v / 2; re[Size - h] -= v / 2; } } }
    // from overtones to a wave (a fast Fourier transform)
    static void Turn(double[] re, double[] im, double[] sin) {
      for (int i = 1, j = 0; i < Size; i++) { int bit = Size >> 1; for (; (j & bit) != 0; bit >>= 1) j ^= bit; j ^= bit; if (i < j) { double x = re[i]; re[i] = re[j]; re[j] = x; x = im[i]; im[i] = im[j]; im[j] = x; } }
      for (int half = 1; half < Size; half <<= 1) { int skip = Size / (2 * half); for (int k = 0; k < half; k++) { double c = sin[k * skip + Size / 4 & Size - 1], s = sin[k * skip]; for (int i = k; i < Size; i += 2 * half) { int j = i + half; double x = re[j] * c - im[j] * s, y = re[j] * s + im[j] * c; re[j] = re[i] - x; im[j] = im[i] - y; re[i] += x; im[i] += y; } } } }
  }

  public sealed class AudioBuffer : Native { internal readonly F32[] ch; internal readonly double rate; public AudioBuffer(int channels, int n, double rate) { ch = new F32[Math.Max(1, channels)]; for (int i = 0; i < ch.Length; i++) ch[i] = new F32(n); this.rate = rate; if (channels > 1) J.Missing("sound in more than one channel"); }
    public override Val Get(int id) { switch (id) { case N.length: return ch[0].n; case N.sampleRate: return rate; case N.duration: return ch[0].n / rate; case N.numberOfChannels: return ch.Length; } return base.Get(id); }
    public override Val Do(int id, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) => id == N.getChannelData ? ch[(int)J.N(a)] : base.Do(id, n, a, b, c, d, all); }

  // Plays a recording, or our noise round and round.
  sealed class PlayNode : SourceNode {
    AudioBuffer buffer; bool round; AudioParam speed; double pos; public PlayNode(AudioContext c) : base(c) { }
    public override Val Get(int id) { switch (id) { case N.buffer: return buffer != null ? buffer : Val.Null; case N.loop: return round; case N.playbackRate: return speed ??= new AudioParam(cx, 1); } return base.Get(id); }
    public override void Set(int id, Val v) { if (id == N.buffer) buffer = v.o as AudioBuffer; else if (id == N.loop) round = J.T(v); else base.Set(id, v); }
    protected override void From(double t) { if (buffer != null) pos = Math.Max(0, t * buffer.rate); }
    internal override bool Over(long now) => base.Over(now) || buffer == null || !round && pos >= buffer.ch[0].n;
    protected override void Make(long n) {
      if (buffer == null || !Part(n, out int i, out int to)) { b = null; return; } speed?.Pull(); var x = buffer.ch[0].a; int len = x.Length, from = i; if (len == 0 || !round && pos >= len) { b = null; return; } var o = Own(); double step = buffer.rate / cx.rate * (speed != null ? Math.Max(0, speed.At(n, i)) : 1);
      if (step == 1 && pos == Math.Floor(pos)) while (i < to) { int p = (int)pos; if (p >= len) { if (!round) break; pos = p = 0; } int c = Math.Min(to - i, len - p); Array.Copy(x, p, o, i, c); i += c; pos += c; }
      else for (; i < to; i++) { if (pos >= len) { if (!round) break; pos %= len; } int p = (int)pos; float y = x[p], z = p + 1 < len ? x[p + 1] : round ? x[0] : y; o[i] = y + (z - y) * (float)(pos - p); pos += step; }
      Give(o, from, i); }
  }

  sealed class DelayNode : AudioNode {
    readonly AudioParam delayTime; readonly float[] kept; int w, quiet; public DelayNode(AudioContext c, double most) : base(c) { delayTime = new AudioParam(c, 0); kept = new float[((int)Math.Ceiling(most * c.rate) / Block + 2) * Block]; quiet = kept.Length; }
    public override Val Get(int id) => id == N.delayTime ? delayTime : base.Get(id);
    internal override bool Over(long now) => ins == null && quiet >= kept.Length;
    protected override void Make(long n) {
      var x = Sum(out float s); if (x == null && quiet >= kept.Length) { b = null; return; } delayTime.Pull(); var r = kept; bool any = false; int len = r.Length;
      // an echo that has all but died is cut to nothing, or the processor would crawl through ever smaller numbers
      if (x == null) Array.Clear(r, w, Block); else for (int i = 0; i < Block; i++) { float v = x[i] * s; if (v > 1e-8f || v < -1e-8f) any = true; else v = 0; r[w + i] = v; } quiet = any ? 0 : Math.Min(len, quiet + Block);
      var o = Own(); double d = delayTime.v * cx.rate, most = len - Block - 1; d = Math.Max(0, Math.Min(most, Math.Abs(d - Math.Round(d)) < 1e-3 ? Math.Round(d) : d));
      if (delayTime.Still(n) && d == Math.Floor(d)) { int p = w - (int)d; if (p < 0) p += len; int c = Math.Min(Block, len - p); Array.Copy(r, p, o, 0, c); if (c < Block) Array.Copy(r, 0, o, c, Block - c); }
      else { var m = cx.sheet; delayTime.Fill(n, m); for (int i = 0; i < Block; i++) { double q = w + i - Math.Max(0, Math.Min(most, m[i] * cx.rate)); if (q < 0) q += len; int p = (int)q; float y = r[p], z = r[p + 1 < len ? p + 1 : 0]; o[i] = y + (z - y) * (float)(q - p); } }
      w = (w + Block) % len; b = o; k = 1; }
  }

  sealed class FilterNode : AudioNode {
    static readonly string[] Names = { "lowpass", "highpass", "bandpass", "notch", "allpass", "peaking", "lowshelf", "highshelf" };
    readonly AudioParam frequency, Q; AudioParam gain, detune; int type; double x1, x2, y1, y2, b0, b1, b2, a1, a2, wasF = -1, wasQ, wasG; int was = -1;
    public FilterNode(AudioContext c) : base(c) { frequency = new AudioParam(c, 350); Q = new AudioParam(c, 1); }
    public override Val Get(int id) { switch (id) { case N.frequency: return frequency; case N.Q: return Q; case N.gain: return gain ??= new AudioParam(cx, 0); case N.detune: return detune ??= new AudioParam(cx, 0); case N.type: return Names[type]; } return base.Get(id); }
    public override void Set(int id, Val v) { if (id == N.type) { int k = Array.IndexOf(Names, J.S(v)); if (k >= 0) type = k; } else base.Set(id, v); }
    internal override bool Over(long now) => ins == null && y1 == 0 && y2 == 0;
    // How the filter weighs the last samples, from the formulas the browsers share.
    void Shape(long n, int i) {
      double f = frequency.At(n, i), q = Q.At(n, i), g = gain != null ? gain.At(n, i) : 0; if (detune != null) f *= Math.Pow(2, detune.At(n, i) / 1200); if (f == wasF && q == wasQ && g == wasG && type == was) return; wasF = f; wasQ = q; wasG = g; was = type;
      double t = 2 * Math.PI * Math.Max(0, Math.Min(0.4999, f / cx.rate)), sn = Math.Sin(t), cs = Math.Cos(t), al = sn / 2 / (type < 2 ? Math.Pow(10, q / 20) : type < 6 ? Math.Max(1e-4, q) : Math.Sqrt(0.5)), a0 = 1 + al, A = type > 4 ? Math.Pow(10, g / 40) : 1, r = 2 * Math.Sqrt(A) * al; a1 = -2 * cs; a2 = 1 - al;
      switch (type) { case 0: b0 = b2 = (1 - cs) / 2; b1 = 1 - cs; break; case 1: b0 = b2 = (1 + cs) / 2; b1 = -1 - cs; break; case 2: b0 = al; b1 = 0; b2 = -al; break; case 3: b0 = b2 = 1; b1 = a1; break; case 4: b0 = a2; b1 = a1; b2 = a0; break;
        case 5: b0 = 1 + al * A; b1 = a1; b2 = 1 - al * A; a0 = 1 + al / A; a2 = 1 - al / A; break;
        default: { double c = type == 6 ? cs : -cs, e = type == 6 ? 1 : -1, up = A + 1, dn = A - 1; b0 = A * (up - dn * c + r); b1 = e * 2 * A * (dn - up * c); b2 = A * (up - dn * c - r); a0 = up + dn * c + r; a1 = e * -2 * (dn + up * c); a2 = up + dn * c - r; break; } }
      double m = 1 / a0; b0 *= m; b1 *= m; b2 *= m; a1 *= m; a2 *= m; }
    protected override void Make(long n) {
      var x = Sum(out float s); if (x == null) { if (y1 == 0 && y2 == 0) { x1 = x2 = 0; b = null; return; } x = cx.nothing; } frequency.Pull(); Q.Pull(); gain?.Pull(); detune?.Pull();
      bool still = frequency.Still(n) && Q.Still(n) && (gain == null || gain.Still(n)) && (detune == null || detune.Still(n)); var o = Own();
      for (int i = 0; i < Block;) { int c = still ? Block : i + 16; Shape(n, still ? 0 : i + 8); double p0 = b0 * s, p1 = b1, p2 = b2, q1 = a1, q2 = a2, u1 = x1, u2 = x2, v1 = y1, v2 = y2; for (; i < c; i++) { double u = x[i], v = p0 * u + p1 * u1 + p2 * u2 - q2 * v2 - q1 * v1; u2 = u1; u1 = u * s; v2 = v1; v1 = v; o[i] = (float)v; } x1 = u1; x2 = u2; y1 = v1; y2 = v2; }
      if (Math.Abs(y1) < 1e-9 && Math.Abs(y2) < 1e-9) y1 = y2 = 0; b = o; k = 1; }
  }

  // Keeps the loudest moments below full: it hears one block ahead, turns down in time and slowly up again. What is not too loud passes untouched.
  public sealed class Limiter { const float Top = 0.95f; readonly float[] held = new float[AudioContext.Block]; float g = 1, need = 1;
    public void Pass(float[] x) { float top = 0; for (int i = 0; i < held.Length; i++) { float v = Math.Abs(x[i]); if (v > top) top = v; } float want = top > Top ? Top / top : 1, to = Math.Min(Math.Min(want, need), 1 - (1 - g) * 0.99f), d = (to - g) / held.Length; for (int i = 0; i < held.Length; i++) { float y = held[i] * g; g += d; held[i] = x[i]; x[i] = y; } g = to; need = want; } }

  public sealed class AudioContext : Native {
    public const int Block = 128, Most = 128; // samples worked out at a time; sounds that may be on their way at once, so that a crowd cannot choke the console
    public static int Rate = 48000; public static volatile bool Heard; public static volatile AudioContext Now; // Heard: somebody is playing us
    // From here on the game finds an AudioContext on the page. Without it the game stays silent, as in a browser that has none.
    public static void Install() { Now = null; Page.It.Set(N.AudioContext, new Cls("AudioContext") { make = _ => Now = new AudioContext(Rate) }); } // the last page's sounds end with it

    public readonly double rate; readonly OutNode end; public Limiter limit = new Limiter(); internal readonly SoundWaves waves; bool off;
    public AudioContext(double rate) { this.rate = rate; end = new OutNode(this); waves = drawn ??= new SoundWaves(); for (int i = 0; i < rooms.Length; i++) rooms[i] = new float[Block]; free = rooms.Length; } static SoundWaves drawn;
    public override Val Get(int id) { switch (id) { case N.currentTime: Flush(); return Time; case N.sampleRate: return rate; case N.destination: return end; case N.state: Flush(); return Heard && !off && count < 8192 ? "running" : "suspended"; } return base.Get(id); }
    public override Val Do(int id, int n, in Val a, in Val b, in Val c, in Val d, Val[] all) { switch (id) {
        case N.createGain: return new GainNode(this); case N.createOscillator: return new OscNode(this); case N.createBiquadFilter: return new FilterNode(this); case N.createDelay: return new DelayNode(this, n > 0 && a.o != null ? J.N(a) : 1); case N.createBufferSource: return new PlayNode(this); case N.createBuffer: return new AudioBuffer((int)J.N(a), (int)J.N(b), J.N(c));
        case N.resume: off = false; Flush(); return new JPromise(default); case N.suspend: case N.close: off = true; return new JPromise(default); } return base.Do(id, n, a, b, c, d, all); }

    // ---- notes from the game to the sound thread. A whole sound is handed over at once, when it is started, never half of it. ----
    internal const int Join = 0, Cut = 1, Begin = 2, End = 3, Plan = 4, Forget = 5; struct Note { public int what; public Obj who; public object with; public double t; }
    Note[] mine = new Note[64], post = new Note[256], taken = new Note[256]; int written; volatile int count; readonly object gate = new object();
    internal void Send(int what, Obj who, object with, double t = 0) { if (written == mine.Length) Array.Resize(ref mine, written * 2); mine[written++] = new Note { what = what, who = who, with = with, t = t }; }
    internal void Flush() { if (written == 0) return; lock (gate) { if (count + written > post.Length) Array.Resize(ref post, Math.Max(count + written, post.Length * 2)); Array.Copy(mine, 0, post, count, written); count += written; } Array.Clear(mine, 0, written); written = 0; }
    void Read() { if (count == 0 || !Monitor.TryEnter(gate)) return; int n; try { var t = post; post = taken; taken = t; n = count; count = 0; } finally { Monitor.Exit(gate); } // busy: next block will do
      for (int i = 0; i < n; i++) { var p = taken[i]; switch (p.what) { case Join: Wire((SoundWire)p.with); break; case Cut: Unwire((AudioNode)p.who, p.with); break; case Begin: if (sounds < Most) { sounds++; ((SourceNode)p.who).Begin(p.t, now); } break; case End: ((SourceNode)p.who).End(p.t, now); break; case Plan: ((AudioParam)p.who).Take((SoundMark)p.with, now); break; case Forget: ((AudioParam)p.who).Forget(p.t); break; } } Array.Clear(taken, 0, n); }

    // ---- on the sound thread ----
    internal long now; long clock; internal double Time => Volatile.Read(ref clock) / rate; // the first sample not worked out yet
    internal readonly float[] sheet = new float[Block], nothing = new float[Block]; readonly float[] ready = new float[Block]; int left; readonly float[][] rooms = new float[Most * 3 + 32][]; int free, sounds; AudioNode awake;
    public int Sounds => sounds; public int Awake { get { int n = 0; for (var a = awake; a != null; a = a.next) n++; return n; } } public int Free => free;
    internal float[] Room() => free > 0 ? rooms[--free] : new float[Block]; internal void Return(float[] r) { if (free < rooms.Length) rooms[free++] = r; }
    internal double Frame(double t) { double f = t * rate, r = Math.Round(f); return Math.Abs(f - r) < 1e-4 ? r : f; }
    // The game reads the clock, and before its sound arrives here the clock has moved on. The sound then starts now, whole, rather than with its beginning cut off.
    internal double Late(double f, long now) => f < now && f > now - 0.08 * rate ? now - f : 0;

    void Wire(SoundWire w) { for (var o = w.from.outs; o != null; o = o.nextOut) if (o.to == w.to && o.into == w.into) return; w.nextOut = w.from.outs; w.from.outs = w; if (w.from.awake) Link(w); }
    void Unwire(AudioNode a, object to) { SoundWire kept = null, next; for (var w = a.outs; w != null; w = next) { next = w.nextOut; if (to == null || ReferenceEquals(w.to, to) || ReferenceEquals(w.into, to)) Unlink(w); else { w.nextOut = kept; kept = w; } } a.outs = kept; }
    void Link(SoundWire w) { if (w.on) return; w.on = true; w.prevIn = null; w.nextIn = w.into != null ? w.into.ins : w.to.ins; if (w.nextIn != null) w.nextIn.prevIn = w; if (w.into != null) w.into.ins = w; else { w.to.ins = w; Wake(w.to); } }
    void Unlink(SoundWire w) { if (!w.on) return; w.on = false; if (w.nextIn != null) w.nextIn.prevIn = w.prevIn; if (w.prevIn != null) w.prevIn.nextIn = w.nextIn; else if (w.into != null) w.into.ins = w.nextIn; else w.to.ins = w.nextIn; w.prevIn = w.nextIn = null; }
    internal void Wake(AudioNode a) { if (a.awake) return; a.awake = true; a.prev = null; a.next = awake; if (awake != null) awake.prev = a; awake = a; for (var w = a.outs; w != null; w = w.nextOut) Link(w); }
    void Sleep(AudioNode a) { a.awake = false; if (a.next != null) a.next.prev = a.prev; if (a.prev != null) a.prev.next = a.next; else awake = a.next; a.prev = a.next = null; for (var w = a.outs; w != null; w = w.nextOut) Unlink(w); a.Rest(); if (a is SourceNode) sounds--; }

    void Turn() { Read(); end.Pull(); var x = end.b; float k = end.k; if (x == null) Array.Clear(ready, 0, Block); else for (int i = 0; i < ready.Length && i < x.Length; i++) ready[i] = x[i] * k; limit?.Pass(ready);
      now += Block; if ((now / Block & 3) == 0) for (AudioNode a = awake, next; a != null; a = next) { next = a.next; if (a.Over(now)) Sleep(a); } Volatile.Write(ref clock, now); }
    // The next n samples, for the loudspeakers.
    public void Play(float[] o, int at, int n) { while (n > 0) { if (left == 0) { Turn(); left = Block; } int c = Math.Min(n, left); Array.Copy(ready, Block - left, o, at, c); at += c; n -= c; left -= c; } }
  }
}
