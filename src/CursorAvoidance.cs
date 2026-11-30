// Screen-bounded destinations shared by the overlay and its checks.
using System;
using System.Drawing;
namespace stemCAT
{
    public static class CursorAvoidance
    {
        public static bool ReturnPathClear(Rectangle bounds, Point home, Rectangle work, Point cursor)
        {
            Rectangle destination = new Rectangle(home, bounds.Size);
            // Match restored/manual positions: a small overhang must not strand the companion.
            Rectangle visible = Rectangle.Intersect(work, destination);
            if (visible.Width < Math.Min(60, bounds.Width) || visible.Height < Math.Min(60, bounds.Height)) return false;
            Rectangle corridor = Rectangle.Union(bounds, destination);
            corridor.Inflate(48, 48);
            return !corridor.Contains(cursor);
        }
        public static bool TryTarget(Rectangle bounds, Rectangle work, Point cursor, int gap, out Point target)
        {
            target = bounds.Location;
            if (bounds.Width > work.Width || bounds.Height > work.Height) return false;
            Point[] candidates = {
                new Point(cursor.X - bounds.Width - gap, bounds.Y),
                new Point(cursor.X + gap, bounds.Y),
                new Point(bounds.X, cursor.Y - bounds.Height - gap),
                new Point(bounds.X, cursor.Y + gap)
            };
            double best = double.MaxValue;
            foreach (Point candidate in candidates)
            {
                Point p = new Point(Math.Max(work.Left, Math.Min(work.Right - bounds.Width, candidate.X)),
                    Math.Max(work.Top, Math.Min(work.Bottom - bounds.Height, candidate.Y)));
                Rectangle safe = new Rectangle(p, bounds.Size); safe.Inflate(gap / 2, gap / 2);
                if (safe.Contains(cursor)) continue;
                double dx = p.X - bounds.X, dy = p.Y - bounds.Y, distance = dx * dx + dy * dy;
                if (distance < best) { best = distance; target = p; }
            }
            return best != double.MaxValue && target != bounds.Location;
        }
    }
}
