using JRay_2021;
using JRay_2021.materials;
using JRay_2021.primitives;
using JRay_2021.renderObjects;
using System.Collections.Generic;
using System.Numerics;
using Xunit;
using Plane = JRay_2021.renderObjects.Plane;

namespace Raytracer_Tests
{
    public class BrdfMaterialTests
    {
        private static Intersection CreateIntersection(Vector3 normal, Vector3 direction)
        {
            var plane = new Plane
            {
                Position = Vector3.Zero,
                Normal = normal,
                Material = new BrdfMaterial { Scene = new Scene { Camera = new Camera(0, 0, 0) } }
            };

            return new Intersection
            {
                RenderObject = plane,
                Ray = new Ray { Origin = Vector3.Zero, Direction = direction },
                Distance = 5
            };
        }

        [Fact]
        public void BrdfPushesOneSamplePerSampleCountAndReturnsBlack()
        {
            var intersection = CreateIntersection(Vector3.UnitZ, new Vector3(0, 0, -1));
            var sample = new Sample { Effect = 1, Depth = 0 };
            var stack = new Stack<Sample>();

            var color = new BrdfMaterial { Scene = new Scene { Camera = new Camera(0, 0, 0) } }
                .Render(intersection, stack, sample);

            Assert.Equal(0f, color.R);
            Assert.Equal(0f, color.G);
            Assert.Equal(0f, color.B);

            Assert.Equal(16, stack.Count);
            while (stack.Count > 0)
            {
                var child = stack.Pop();
                Assert.Equal(1f / 16f, child.Effect, 4);
                Assert.Equal(1, child.Depth);
                Assert.Equal(new Vector3(0, 0, -5), child.Origin);
            }
        }

        [Fact]
        public void BrdfWithTinyEffectPushesNothing()
        {
            var intersection = CreateIntersection(Vector3.UnitZ, new Vector3(0, 0, -1));
            var sample = new Sample { Effect = 0.0005f, Depth = 0 };
            var stack = new Stack<Sample>();

            var color = new BrdfMaterial { Scene = new Scene { Camera = new Camera(0, 0, 0) } }
                .Render(intersection, stack, sample);

            Assert.Equal(0f, color.R);
            Assert.Empty(stack);
        }

        [Fact]
        public void DiffuseReflectionDirectionIsNormalized()
        {
            var direction = BrdfMaterial.CalculateDiffuseReflectionDirection(
                new Vector3(0, 0, 1),
                new Vector3(0, 0, -1));

            Assert.Equal(1f, direction.Length(), 3);
        }
    }
}