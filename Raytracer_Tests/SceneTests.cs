using JRay_2021;
using JRay_2021.materials;
using JRay_2021.primitives;
using JRay_2021.renderObjects;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using Xunit;
using Image = JRay_2021.Image;

namespace Raytracer_Tests
{
    public class SceneTests
    {
        private static Scene CreateScene(params IRenderObject[] renderObjects) => new()
        {
            Camera = new Camera(0, 0, 0)
            {
                Direction = Vector3.UnitZ,
                FieldOfView = 90f,
                Position = Vector3.Zero
            },
            RenderObjects = new List<IRenderObject>(renderObjects)
        };

        [Fact]
        public void FindClosestIntersectionReturnsNullWhenNothingIsHit()
        {
            var scene = CreateScene();
            var ray = new Ray
            {
                Origin = Vector3.Zero,
                Direction = Vector3.UnitZ
            };

            Assert.Null(scene.FindClosestIntersection(ray));
        }

        [Fact]
        public void FindClosestIntersectionReturnsNearestObject()
        {
            var near = new Sphere
            {
                Center = new Vector3(0, 0, 5),
                Radius = 1,
                Material = new HitNormalMaterial()
            };
            var far = new Sphere
            {
                Center = new Vector3(0, 0, 10),
                Radius = 1,
                Material = new HitNormalMaterial()
            };
            var scene = CreateScene(far, near);
            var ray = new Ray
            {
                Origin = Vector3.Zero,
                Direction = Vector3.UnitZ
            };

            var intersection = scene.FindClosestIntersection(ray);

            Assert.NotNull(intersection);
            Assert.Same(near, intersection.RenderObject);
            // Distance is pulled slightly off the surface to avoid self-intersection.
            Assert.Equal(4f - 0.00001f, intersection.Distance);
            Assert.InRange(intersection.Position.Z, 3.99f, 4f);
        }

        [Fact]
        public void FindClosestIntersectionIgnoresObjectsBehindTheRay()
        {
            var behind = new Sphere
            {
                Center = new Vector3(0, 0, -5),
                Radius = 1,
                Material = new HitNormalMaterial()
            };
            var scene = CreateScene(behind);
            var ray = new Ray
            {
                Origin = Vector3.Zero,
                Direction = Vector3.UnitZ
            };

            Assert.Null(scene.FindClosestIntersection(ray));
        }

        [Fact]
        public async Task FullBrightSphereFillsTheImage()
        {
            var image = new Image(32, 32, 1);
            var scene = CreateScene(
                new SphereHollow
                {
                    Center = new Vector3(0, 0, -10),
                    Radius = 50,
                    Material = new FullBright { Color = System.Drawing.Color.FromArgb(255, 0, 255) }
                });

            await scene.Render(image);

            foreach (var pixel in image.PixelEnumerator())
            {
                Assert.Equal(1f, pixel.Color.R, 3);
                Assert.Equal(0f, pixel.Color.G, 3);
                Assert.Equal(1f, pixel.Color.B, 3);
            }
        }
    }
}