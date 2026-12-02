using GeospatialArea;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Coordinates describe an imaginary map, not a real city or service area.
var areas = new[]
{
    new Area("north", "Northfield", [new(0, 5), new(5, 5), new(5, 10), new(0, 10)]),
    new Area("south", "Southfield", [new(0, 0), new(5, 0), new(5, 5), new(0, 5)]),
    new Area("east", "Eastfield", [new(5, 0), new(10, 0), new(10, 10), new(5, 10)])
};

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/areas", () => Results.Ok(areas));
app.MapGet("/api/areas/lookup", (double x, double y) =>
{
    if (!double.IsFinite(x) || !double.IsFinite(y))
        return Results.BadRequest(new { error = "Coordinates must be finite numbers." });
    var matches = areas.Where(area => Geometry.Contains(area.Boundary, new Point(x, y))).ToArray();
    return matches.Length == 0 ? Results.NotFound() : Results.Ok(new { matches });
});
app.MapGet("/api/areas/geojson", () => Results.Ok(new
{
    type = "FeatureCollection",
    features = areas.Select(area => new
    {
        type = "Feature",
        properties = new { area.Id, area.Name },
        geometry = new
        {
            type = "Polygon",
            coordinates = new[] { area.Boundary.Append(area.Boundary[0])
                .Select(point => new[] { point.X, point.Y }).ToArray() }
        }
    })
}));

app.Run();
