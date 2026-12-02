using GeospatialArea;

namespace GeospatialArea.Tests;

public class GeometryTests
{
    private static readonly Point[] Square = [new(0, 0), new(5, 0), new(5, 5), new(0, 5)];

    [Theory]
    [InlineData(2, 2, true)]
    [InlineData(5, 2, true)]
    [InlineData(5, 5, true)]
    [InlineData(7, 2, false)]
    [InlineData(-1, 2, false)]
    public void Classifies_interior_boundary_and_exterior(double x, double y, bool expected)
    {
        Assert.Equal(expected, Geometry.Contains(Square, new Point(x, y)));
    }

    [Fact]
    public void Rejects_invalid_point_and_degenerate_ring()
    {
        Assert.False(Geometry.Contains(Square, new Point(double.NaN, 0)));
        Assert.False(Geometry.Contains([new(0, 0), new(1, 1)], new Point(0.5, 0.5)));
    }
}
