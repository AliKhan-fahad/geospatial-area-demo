# Geospatial Area Lookup Demo

An original ASP.NET Core API for point-in-polygon lookup and GeoJSON output. Three adjoining polygons occupy an **imaginary 0-10 coordinate plane**. No real map, boundary, facility, or service location is included.

> **Independent portfolio work.** My SIEHS GIS work includes dashboard layers and boundary improvements. This small geometry service is written from scratch to demonstrate a spatial rule, not to reproduce an organizational map.

**Professional context:** In .NET 8/ASP.NET Core and SQL Server GIS dashboards, I contributed geographic boundary improvements, map interface changes, configurable layers, and reference-data administration. The demo below isolates just point-in-polygon behavior using a synthetic map.

## Architecture and algorithm

```mermaid
flowchart LR
  Client[Map client] --> API[ASP.NET Core API]
  API --> Geometry[Geometry.Contains]
  Geometry --> Bounds[Bounding box rejection]
  Geometry --> Edge[Boundary segment check]
  Geometry --> Ray[Ray casting]
  API --> GeoJSON[GeoJSON projection]
```

The lookup first rejects points outside a polygon's bounding box, treats boundary points as inside within a small numeric tolerance, then uses ray casting for interior points. A point on a shared edge can match **more than one area**, so the response returns a `matches` array. A lookup costs O(total polygon vertices) in this small sample. A production dataset would use a spatial index, validated polygon geometry, a geographic projection, and database-backed reference data.

## Run

Requires .NET 9 SDK. Run dotnet run from this folder.

Run `dotnet test tests/GeospatialArea.Tests/GeospatialArea.Tests.csproj` to check boundary behavior.

## API

| Method | Route | Purpose |
| --- | --- | --- |
| GET | /health | Health check |
| GET | /api/areas | List polygons |
| GET | /api/areas/lookup?x=2&y=7 | Return all matching areas |
| GET | /api/areas/geojson | Return a GeoJSON FeatureCollection |

Examples: `(2,7)` returns Northfield; `(5,7)` lies on a shared boundary and returns Northfield and Eastfield. An unmatched point returns HTTP 404.

## Scope

The API is stateless and stores no operational data. It uses .NET 9, one API project, and a separately testable geometry function in `Geometry.cs`.
