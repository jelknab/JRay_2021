# JRay_2021

A small educational ray tracer written in C# on .NET 10, with PNG output via SkiaSharp.

## Features

- **Recursive ray tracing** with up to 4 bounce depths and 4 samples per pixel for anti-aliasing, rendered in parallel blocks.
- **Primitives**: spheres, hollow spheres (quadratic solve, hits both sides) and infinite planes.
- **Materials**:
  - `FullBright` — flat emissive color.
  - `FullSpecular` — perfect mirror reflection.
  - `BrdfMaterial` — Lambertian-style diffuse reflection with cosine-weighted hemisphere sampling (16 samples per hit).
  - `MixedMaterial` — combines several materials with weighted effects (e.g. 90% diffuse + 10% emissive).
  - `HitNormalMaterial` — debug material that colors surfaces by their normal.
- **Camera** with yaw/pitch/roll orientation and a field-of-view based projection.
- **Fast approximate math** (`FastNumerics`): bit-hack square root / inverse square root used for the hot intersection paths. Note that `InvSqrt` actually returns an approximation of `sqrt(z)` (the Newton iteration result is multiplied by `z`), which is what `Normalize` relies on.

## Getting started

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

Render the bundled `Scene2` (1024x1024) to a timestamped PNG in `%USERPROFILE%\Pictures\JRay`:

```
dotnet run --project JRay_2021
```

Run the test suite (48 tests covering intersection math, camera rays, materials and the fast numerics helpers):

```
dotnet test
```

## Project layout

```
JRay_2021/                  Console renderer
  primitives/               Ray, Intersection, Color, Sample
  renderObjects/            Sphere, SphereHollow, Plane
  materials/                FullBright, FullSpecular, BrdfMaterial, MixedMaterial, HitNormalMaterial
  testScenes/               Scene1, Scene2
  Camera.cs, Scene.cs, Image.cs, FastNumerics.cs
Raytracer_Tests/            xunit test project
```

## Known issue

The build reports `NU1903`: SkiaSharp 2.88.3 has a known high severity vulnerability (GHSA-j7hp-h8jx-5ppr). Upgrading to a patched 2.88.x release is recommended.