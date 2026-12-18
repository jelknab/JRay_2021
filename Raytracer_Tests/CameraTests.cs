using JRay_2021;
using System.Numerics;
using Xunit;

namespace Raytracer_Tests
{
    public class CameraTests
    {
        [Theory]
        [InlineData(90f, 1f)]
        [InlineData(60f, 0.57735f)]
        [InlineData(45f, 0.414214f)]
        public void FieldOfViewSetsScale(float fieldOfView, float expectedScale)
        {
            var camera = new Camera(0, 0, 0) { FieldOfView = fieldOfView };

            Assert.Equal(expectedScale, camera.Scale, 4);
        }

        [Fact]
        public void PrimaryRayFromCenterPixelPointsAlongCameraAxis()
        {
            var camera = new Camera(0, 0, 0)
            {
                Position = Vector3.Zero,
                FieldOfView = 90f
            };
            var image = new Image(100, 100, 1);

            var ray = camera.RasterToPrimaryRay(image, 50, 50, 0, 1);

            Assert.Equal(camera.Position, ray.Origin);
            // The camera looks down its local -Z axis.
            Assert.InRange(ray.Direction.Z, -1f, -0.99f);
            Assert.InRange(ray.Direction.X, -0.05f, 0.05f);
            Assert.InRange(ray.Direction.Y, -0.05f, 0.05f);
        }

        [Fact]
        public void PrimaryRayOriginIsCameraPosition()
        {
            var position = new Vector3(1, 2, 3);
            var camera = new Camera(0, 0, 0)
            {
                Position = position,
                FieldOfView = 90f
            };
            var image = new Image(10, 10, 1);

            var ray = camera.RasterToPrimaryRay(image, 5, 5, 0, 1);

            Assert.Equal(position, ray.Origin);
        }

        [Fact]
        public void YawOf180DegreesFlipsTheViewDirection()
        {
            var camera = new Camera(0, 180, 0)
            {
                Position = Vector3.Zero,
                FieldOfView = 90f
            };
            var image = new Image(100, 100, 1);

            var ray = camera.RasterToPrimaryRay(image, 50, 50, 0, 1);

            // Looking the other way means looking down local +Z in world space.
            Assert.InRange(ray.Direction.Z, 0.99f, 1f);
            Assert.InRange(ray.Direction.X, -0.05f, 0.05f);
        }

        [Fact]
        public void YawOf90DegreesTurnsTheViewSideways()
        {
            var camera = new Camera(0, 90, 0)
            {
                Position = Vector3.Zero,
                FieldOfView = 90f
            };
            var image = new Image(100, 100, 1);

            var ray = camera.RasterToPrimaryRay(image, 50, 50, 0, 1);

            Assert.InRange(ray.Direction.Z, -0.05f, 0.05f);
            Assert.InRange(System.MathF.Abs(ray.Direction.X), 0.99f, 1f);
        }
    }
}