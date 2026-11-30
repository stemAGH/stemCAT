using System;
using System.Drawing;
using System.Diagnostics;
using System.Runtime.InteropServices;
using stemCAT;
class InteractionChecks {
 [DllImport("user32.dll")] static extern int GetGuiResources(IntPtr process, int flag);
 static void Require(bool ok, string message) { if (!ok) throw new Exception(message); }
 static void Main() {
  int count = 0;
  foreach (Rectangle work in new [] { new Rectangle(0,0,1920,1040), new Rectangle(-1920,-200,1920,1080) })
   foreach (int x in new [] {work.Left, work.Left+700, work.Right-320})
    foreach (int y in new [] {work.Top, work.Top+300, work.Bottom-240}) {
     Rectangle bounds = new Rectangle(x,y,320,240);
     foreach (Point cursor in new [] {new Point(x,y), new Point(x+160,y+120), new Point(x+319,y+239)}) {
      Point target;
      Require(CursorAvoidance.TryTarget(bounds,work,cursor,60,out target), "No destination");
      Rectangle moved = new Rectangle(target,bounds.Size);
      Require(work.Contains(moved), "Destination left working area");
      moved.Inflate(30,30); Require(!moved.Contains(cursor), "Destination blocks cursor"); count++;
     }
    }
  Rectangle away = new Rectangle(600,200,320,240), screen = new Rectangle(0,0,1920,1080);
  Point home = new Point(100,200);
  Require(!CursorAvoidance.ReturnPathClear(away,home,screen,new Point(200,300)), "Returning over home cursor");
  Require(!CursorAvoidance.ReturnPathClear(away,home,screen,new Point(500,300)), "Returning through cursor");
  Require(CursorAvoidance.ReturnPathClear(away,home,screen,new Point(1200,700)), "Clear return blocked");
  Require(!CursorAvoidance.ReturnPathClear(away,new Point(-400,0),screen,new Point(1200,700)), "Offscreen home");
  Require(CursorAvoidance.ReturnPathClear(new Rectangle(1250,785,320,240),new Point(1603,785),new Rectangle(0,0,1920,1032),new Point(900,300)), "Three-pixel home overhang prevents return");
  Require(CursorAvoidance.ReturnPathClear(new Rectangle(-1500,200,320,240),new Point(-1930,200),new Rectangle(-1920,0,1536,912),new Point(-800,700)), "Negative-monitor home overhang prevents return");
  Point unused;
  Require(!CursorAvoidance.TryTarget(new Rectangle(0,0,500,500),new Rectangle(0,0,200,200),Point.Empty,60,out unused), "Oversized window");
  Require(!CursorAvoidance.TryTarget(new Rectangle(0,0,320,240),new Rectangle(0,0,320,240),new Point(160,120),60,out unused), "No space fallback");
  CatScene scene = new CatScene(Character.Get("cat").Palettes[0]);
  scene.Update(50); scene.Update(51);
  Require(scene.Mode == CatMode.Sleep && scene.FrameInterval == 125, "Sleep cadence");
  scene.KeyDown(65); scene.Update(51.01);
  Require(scene.Mode == CatMode.Awake && scene.FrameInterval == 16, "Input did not wake scene");
  scene.KeyUp(65); scene.ScootProgress = 0.4f;
  Require(scene.FrameInterval == 16, "Scoot cadence");
  // Exercise native buffer lifetime and premultiplied transparency, including drawing after clear.
  using (LayeredSurface warm = new LayeredSurface(320,240)) {}
  int before = GetGuiResources(Process.GetCurrentProcess().Handle,0);
  for (int i=0;i<100;i++) using (LayeredSurface surface = new LayeredSurface(320,240)) {
   using (Graphics g = Graphics.FromImage(surface.Bitmap)) { g.Clear(Color.Transparent); scene.Draw(g); }
   Require(surface.Bitmap.GetPixel(0,239).A == 0, "DIB lost transparency");
  }
  Require(GetGuiResources(Process.GetCurrentProcess().Handle,0) <= before+2, "Native drawing handles leaked");
  Console.WriteLine(count+" cursor edge cases, fallback, wake/cadence and 100 buffer lifetimes passed.");
 }
}
