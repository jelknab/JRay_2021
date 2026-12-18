using JRay_2021.materials;
using JRay_2021.primitives;
using JRay_2021.renderObjects;
using System.Numerics;
using Xunit;

namespace Raytracer_Tests
{
    public class SphereHollowTests
    {
        private static SphereHollow CreateSphere(Vector3 center, float radius) => new()
        {
            Center = center,
            Radius = radius,
            Material = new HitNormalMaterial()
        };

        [Fact]
        public void RayFromOutsideReturnsNearestIntersection()
        {
            var sphere = CreateSphere(new Vector3(0, 0, 10), 1);
            var ray = new Ray
            {
                Origin = Vector3.Zero,
                Direction = Vector3.UnitZ
            };

            // Enters the hollow sphere at z = 9.
            Assert.Equal(9, sphere.Intersect(ray));
        }

        [Fact]
        public void RayFromOutsideLookingBackwardsHitsFarSide()
        {
            var sphere = CreateSphere(new Vector3(0, 0, 10), 1);
            var ray = new Ray
            {
                Origin = new Vector3(0, 0, 20),
                Direction = -Vector3.UnitZ
            };

            // Enters the hollow sphere at z = 11.
            Assert.Equal(9, sphere.Intersect(ray));
        }

        [Fact]
        public void RayFromCenterReturnsExitDistance()
        {
            var sphere = CreateSphere(new Vector3(0, 0, 10), 1);
            var ray = new Ray
            {
                Origin = new Vector3(0, 0, 10),
                Direction = Vector3.UnitZ
            };

            Assert.Equal(1, sphere.Intersect(ray));
        }

        [Fact]
        public void RayFromInsideReturnsExitDistance()
        {
            var sphere = CreateSphere(new Vector3(0, 0, 10), 1);
            var ray = new Ray
            {
                Origin = new Vector3(0, 0, 10.5f),
                Direction = Vector3.UnitZ
            };

            // Exits the hollow sphere at z = 11.
            Assert.Equal(0.5f, sphere.Intersect(ray));
        }

        [Fact]
        public void RayMissingSphereDoesNotIntersect()
        {
            var sphere = CreateSphere(new Vector3(0, 0, 10), 1);
            var ray = new Ray
            {
                Origin = new Vector3(0, 2, 0),
                Direction = Vector3.UnitX
            };

            Assert.Equal(0, sphere.Intersect(ray));
        }

        [Fact]
        public void HitNormalPointsOutward()
        {
            var sphere = CreateSphere(new Vector3(0, 0, 10), 1);
            var ray = new Ray
            {
                Origin = Vector3.Zero,
                Direction = Vector3.UnitZ
            };
            var intersection = new Intersection
            {
                RenderObject = sphere,
                Ray = ray,
                Distance = 1
            };

            // Position is (0, 0, 1); the outward normal points back towards the camera.
            Assert.Equal(new Vector3(0, 0, -1), sphere.HitNormal(intersection));
        }
    }
}