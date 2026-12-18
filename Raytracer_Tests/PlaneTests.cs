using JRay_2021.materials;
using JRay_2021.primitives;
using JRay_2021.renderObjects;
using System.Numerics;
using Xunit;
using Plane = JRay_2021.renderObjects.Plane;

namespace Raytracer_Tests
{
    public class PlaneTests
    {
        private static Plane CreatePlane(Vector3 position, Vector3 normal) => new()
        {
            Position = position,
            Normal = normal,
            Material = new HitNormalMaterial()
        };

        [Fact]
        public void RayHittingPlaneFrontReturnsDistance()
        {
            var plane = CreatePlane(new Vector3(0, 0, 5), Vector3.UnitZ);
            var ray = new Ray
            {
                Origin = Vector3.Zero,
                Direction = Vector3.UnitZ
            };

            Assert.Equal(5, plane.Intersect(ray));
        }

        [Fact]
        public void RayHittingPlaneFromOffsetOriginReturnsDistance()
        {
            var plane = CreatePlane(Vector3.Zero, Vector3.UnitZ);
            var ray = new Ray
            {
                Origin = new Vector3(1, 2, -1),
                Direction = Vector3.UnitZ
            };

            Assert.Equal(1, plane.Intersect(ray));
        }

        [Fact]
        public void RayParallelToPlaneDoesNotIntersect()
        {
            var plane = CreatePlane(new Vector3(0, 0, 5), Vector3.UnitZ);
            var ray = new Ray
            {
                Origin = Vector3.Zero,
                Direction = Vector3.UnitX
            };

            Assert.Equal(0, plane.Intersect(ray));
        }

        [Fact]
        public void RayLookingAwayFromPlaneDoesNotIntersect()
        {
            var plane = CreatePlane(new Vector3(0, 0, 5), Vector3.UnitZ);
            var ray = new Ray
            {
                Origin = Vector3.Zero,
                Direction = -Vector3.UnitZ
            };

            Assert.Equal(0, plane.Intersect(ray));
        }

        [Fact]
        public void NormalIsNormalizedOnSet()
        {
            var plane = CreatePlane(Vector3.Zero, new Vector3(0, 0, 10));

            Assert.Equal(Vector3.UnitZ, plane.Normal);
        }

        [Fact]
        public void HitNormalReturnsPlaneNormal()
        {
            var plane = CreatePlane(Vector3.Zero, Vector3.UnitZ);
            var intersection = new Intersection
            {
                RenderObject = plane,
                Ray = new Ray { Origin = Vector3.Zero, Direction = Vector3.UnitZ },
                Distance = 5
            };

            Assert.Equal(Vector3.UnitZ, plane.HitNormal(intersection));
        }
    }
}