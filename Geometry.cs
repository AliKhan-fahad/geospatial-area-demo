namespace GeospatialArea;

public sealed record Point(double X, double Y);
public sealed record Area(string Id, string Name, Point[] Boundary);

public static class Geometry
{
    // The demo uses a planar coordinate system; real geographic distance needs a projection.
    public static bool Contains(IReadOnlyList<Point> ring, Point point)
    {
        if (ring.Count < 3 || !double.IsFinite(point.X) || !double.IsFinite(point.Y))
            return false;

        var minX = ring.Min(p => p.X);
        var maxX = ring.Max(p => p.X);
        var minY = ring.Min(p => p.Y);
        var maxY = ring.Max(p => p.Y);
        if (point.X < minX || point.X > maxX || point.Y < minY || point.Y > maxY)
            return false;

        var inside = false;
        for (var index = 0; index < ring.Count; index++)
        {
            var a = ring[index];
            var b = ring[(index + 1) % ring.Count];
            var cross = (point.X - a.X) * (b.Y - a.Y) - (point.Y - a.Y) * (b.X - a.X);
            if (Math.Abs(cross) <= 1e-10 &&
                point.X >= Math.Min(a.X, b.X) && point.X <= Math.Max(a.X, b.X) &&
                point.Y >= Math.Min(a.Y, b.Y) && point.Y <= Math.Max(a.Y, b.Y))
                return true;

            if ((a.Y > point.Y) != (b.Y > point.Y) &&
                point.X < a.X + (b.X - a.X) * (point.Y - a.Y) / (b.Y - a.Y))
                inside = !inside;
        }
        return inside;
    }
}
