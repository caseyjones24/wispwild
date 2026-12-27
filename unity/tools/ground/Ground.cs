// Works out the ground of every island ahead of time (Assets/Resources/ground.bytes), so that the game need not do it while it loads.
// Run it again whenever src/world.js or unity/tools/translate/faster.json changes the ground; translate.cjs says when it is out of date.
//   dotnet run -c Release --project unity/tools/ground      (from the top folder of the repository, after translate.cjs)
using System; using System.IO; using System.Security.Cryptography; using System.Threading; using Wisp.Js;
static class Ground {
  static void Main() { var t = new Thread(Run, 64 << 20); t.Start(); t.Join(); }
  static void Run() {
    Lib.ReadFile = Three.ReadFile = p => File.ReadAllBytes(p.TrimStart('.', '/')); J.Say = s => { }; Lib.Broke = e => Console.WriteLine(e); Lib.Search = "?fresh=1"; Ctx2D.FontFile = n => File.ReadAllBytes("unity/Assets/Resources/Fonts/" + n + ".ttf");
    var body = new MemoryStream(); Lib.Keep = new BinaryWriter(body); All.Init(); Lib.AllGrounds.Call(default); Lib.Keep.Flush();
    var all = new MemoryStream(); var w = new BinaryWriter(all); w.Write(Convert.ToHexString(SHA1.Create().ComputeHash(File.ReadAllBytes("src/world.js")))); w.Write(Lib.Kept); w.Write(body.ToArray()); w.Flush();
    File.WriteAllBytes("unity/Assets/Resources/ground.bytes", all.ToArray()); Console.WriteLine(Lib.Kept + " islands, " + (all.Length >> 10) + " KB"); Environment.Exit(0);
  }
}
