using System; using System.IO; using System.Diagnostics; using System.Threading; using System.Collections.Generic; using Wisp.Js;
// Does the start screen come up on the Xbox? Starts the game without Unity but with the real page, a version number and the console's settings, and counts the pictures it asks for.
// From the repository's root: dotnet run -c Release --project unity/tools/start -- <saves.json or -> <slot or -> <quality 0-2>   (PAGE=pc for a computer). PASS or FAIL.
static class T {
  static int Main(string[] a) { int r = 1; var t = new Thread(() => r = Run(a), 64 << 20); t.Start(); t.Join(); return r; }
  static int Run(string[] a) {
    string root = (Environment.GetEnvironmentVariable("WISP") ?? Directory.GetCurrentDirectory()); Lib.ReadFile = Three.ReadFile = p => File.ReadAllBytes(Path.Combine(root, p.TrimStart('.', '/'))); J.Say = s => { if (!s.StartsWith("Material")) Console.WriteLine("game: " + s); }; Lib.Broke = e => Console.WriteLine("BROKE " + e); Ctx2D.FontFile = n => File.ReadAllBytes(root + "/unity/Assets/Resources/Fonts/" + n + ".ttf");
    if (a[0] != "-") { var o = (Obj)Lib.JSON_parse(File.ReadAllText(a[0])).o; foreach (var k in o.Keys()) Lib.Saves.kept[k] = J.S(o.Get(Names.Id(k))); } if (a[1] != "-") Lib.Saves.kept["wispwild-slot"] = a[1]; Lib.Saves.kept["wispwild-quality"] = a[2];
    var seen = new HashSet<string>(); AppDomain.CurrentDomain.FirstChanceException += (_, e) => { var s = e.Exception.GetType().Name + ": " + e.Exception.Message + "\n" + new StackTrace(1, false).ToString().Split("\n   at System.Threading")[0]; lock (seen) if (seen.Add(e.Exception.Message) && seen.Count < 12) Console.WriteLine("THROWN " + s.Substring(0, Math.Min(1500, s.Length))); };
    { Web.Clock = () => Lib.Now() / 1000; Page.NoKeys = Environment.GetEnvironmentVariable("PAGE") != "pc"; Page.Load(File.ReadAllBytes(root + "/unity/Assets/Resources/page.bytes")); Web.Screen(1920, 1080); Page.Ratio = 1.5f; var tick = Stopwatch.StartNew(); Lib.Breathe = () => { if (tick.ElapsedMilliseconds > 100) { tick.Restart(); Web.Show(); } }; }
    Lib.Version = "1.2.3"; Lib.Search = ""; int pics = 0; Three.OnRender = (s, c) => pics++; Lib.Grounds = File.ReadAllBytes(root + "/unity/Assets/Resources/ground.bytes"); All.Init(); Val G() => Page.It.Get(N.__G);
    for (int i = 0; i < 3000 && !J.T(J.GetK(G(), "ready")); i++) { Lib.Pass(16.7, true); if (Page.Loaded) Web.Show(); } pics = 0; for (int i = 0; i < 120; i++) { Lib.Pass(16.7, true); if (Page.Loaded) Web.Show(); }
    Console.WriteLine($"slot {a[1]} quality {a[2]}: ready {J.T(J.GetK(G(), "ready"))}, mode {J.S(J.GetK(G(), "mode"))}, pictures in 120 turns: {pics}"); Console.WriteLine(pics > 100 ? "PASS" : "FAIL"); return pics > 100 ? 0 : 1; }
}
