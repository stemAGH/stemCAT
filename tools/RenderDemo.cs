// Render a scripted demo with the app's actual character renderer and avoidance geometry.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using stemCAT;
class RenderDemo {
 static void Main(string[] args) {
  string folder = args.Length > 0 ? args[0] : "preview-demo"; Directory.CreateDirectory(folder);
  CatScene cat = new CatScene(Character.Get("nightcat").Palettes[0]);
  Rectangle start = new Rectangle(320,110,320,240), work = new Rectangle(20,90,680,280);
  Point cursor = new Point(475,290), target;
  CursorAvoidance.TryTarget(start,work,cursor,60,out target);
  for (int i=0;i<100;i++) {
   double t = i/12.5;
   if (i<25) { if (i%4==0) cat.KeyDown(i%8==0?65:74); if (i%4==2) {cat.KeyUp(65);cat.KeyUp(74);} }
   if (i==85) cat.SetIdleFor(50);
   bool returning = t >= 5.2;
   double progress = returning ? (t-5.2)/0.6 : (t-2.8)/0.42;
   cat.ScootProgress = progress >= 0 && progress <= 1 ? (float)progress : -1;
   cat.ScootReturning = returning;
   cat.Update(t);
   double slide = Math.Max(0,Math.Min(1,(t-2.8)/0.42)), ease = 1-Math.Pow(1-slide,3);
   if (returning) { double r = Math.Min(1,(t-5.2)/0.6); ease = 1-r*r*(3-2*r); }
   float x = (float)(start.X+(target.X-start.X)*ease), y = (float)(start.Y+(target.Y-start.Y)*ease);
   using (Bitmap b = new Bitmap(720,420)) using (Graphics g = Graphics.FromImage(b))
   using (Font title = new Font("Segoe UI",24,FontStyle.Bold)) using (Font label = new Font("Segoe UI",12))
   using (SolidBrush ink = new SolidBrush(Color.FromArgb(225,233,245)))
   using (SolidBrush muted = new SolidBrush(Color.FromArgb(148,163,184)))
   using (SolidBrush accent = new SolidBrush(Color.FromArgb(103,232,249))) {
    g.Clear(Color.FromArgb(15,23,42)); g.DrawString("stemCAT",title,ink,24,14);
    g.DrawString(i<30?"A companion for your keyboard.":i<65?"Moves aside when you need to click.":i<85?"Then hops back home. Hehe!":"Settles down when you do.",label,muted,26,59);
    g.FillRectangle(accent,445,275,110,34); g.DrawString("Your button",label,Brushes.Black,451,280);
    var state = g.Save(); g.TranslateTransform(x,y); cat.Draw(g); g.Restore(state);
    if (i>=30 && i<65) {
     float px = i<35?650-(i-30)*35:475;
     PointF[] arrow = {new PointF(px,290),new PointF(px+2,313),new PointF(px+8,306),new PointF(px+17,305)};
     g.FillPolygon(Brushes.White,arrow); g.DrawPolygon(Pens.Black,arrow);
    }
    g.DrawString("12 characters  /  Windows + macOS beta  /  Hold Shift to interact",label,muted,26,382);
    b.Save(Path.Combine(folder,i.ToString("D3")+".png"),ImageFormat.Png);
   }
  }
 }
}
