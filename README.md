# Geospatial Area Demo

An original ASP.NET Core API for polygon lookup and GeoJSON output. The three areas use an imaginary coordinate plane from 0 to 10, so no real locations or boundaries appear here.

## Run

Requires .NET 9 SDK. Run dotnet run from this folder.

## API

| Method | Route | Purpose |
| --- | --- | --- |
| GET | /health | Health check |
| GET | /api/areas | List polygons |
| GET | /api/areas/lookup?x=2&y=7 | Find the containing area |
| GET | /api/areas/geojson | Return a GeoJSON FeatureCollection |

The lookup uses a ray-casting point-in-polygon algorithm. This is a small demonstration of geospatial API behavior, not a production mapping service.

## Scope

Written from scratch with entirely synthetic geometry. It contains no employer code, maps, boundaries, or location data.
