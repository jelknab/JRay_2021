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
    public class MaterialTests
    {
        private static Plane CreatePlane(Vector3 normal) => new()
        {
            Position = Vector3.Zero,
            Normal = normal,
            Material = new HitNormalMaterial()
        };

        [Fact]
        public void HitNormalMaterialMapsNormalToColor()
        {
            var plane = CreatePlane(Vector3.UnitX);
            var intersection = new Intersection
            {
                RenderObject = plane,
                Ray = new Ray { Origin = Vector3.Zero, Direction = Vector3.UnitX },
                Distance = 5
            };
            var sample = new Sample { Effect = 1, Depth = 0 };
            var stack = new Stack<Sample>();

            var color = new HitNormalMaterial().Render(intersection, stack, sample);

            Assert.Equal(1f, color.R, 4);
            Assert.Equal(0.5f, color.G, 4);
            Assert.Equal(0.5f, color.B, 4);
        }

        [Fact]
        public void FullBrightReturnsItsColor()
        {
            var plane = CreatePlane(Vector3.UnitZ);
            var intersection = new Intersection
            {
                RenderObject = plane,
                Ray = new Ray { Origin = Vector3.Zero, Direction = Vector3.UnitZ },
                Distance = 5
            };
            var sample = new Sample { Effect = 1, Depth = 0 };
            var stack = new Stack<Sample>();
            var material = new FullBright { Color = System.Drawing.Color.FromArgb(255, 10, 20, 30) };

            var color = material.Render(intersection, stack, sample);

            Assert.Equal(10 / 255.0f, color.R, 4);
            Assert.Equal(20 / 255.0f, color.G, 4);
            Assert.Equal(30 / 255.0f, color.B, 4);
        }

        [Fact]
        public void FullSpecularPushesReflectedSampleAndReturnsBlack()
        {
            var plane = CreatePlane(Vector3.UnitZ);
            var direction = new Vector3(0, 0, -1);
            var intersection = new Intersection
            {
                RenderObject = plane,
                Ray = new Ray { Origin = Vector3.Zero, Direction = direction },
                Distance = 5
            };
            var sample = new Sample { Effect = 0.5f, Depth = 2, Origin = Vector3.Zero, Direction = direction };
            var stack = new Stack<Sample>();

            var color = new FullSpecular { Scene = new Scene { Camera = new Camera(0, 0, 0) } }
                .Render(intersection, stack, sample);

            Assert.Equal(0f, color.R);
            Assert.Equal(0f, color.G);
            Assert.Equal(0f, color.B);

            Assert.Single(stack);
            var reflected = stack.Pop();
            Assert.Equal(new Vector3(0, 0, 1), reflected.Direction);
            Assert.Equal(0.5f, reflected.Effect);
            Assert.Equal(3, reflected.Depth);
            Assert.Equal(new Vector3(0, 0, -5), reflected.Origin);
        }

        [Fact]
        public void MixedMaterialCombinesChildColorsByEffect()
        {
            var plane = CreatePlane(Vector3.UnitZ);
            var intersection = new Intersection
            {
                RenderObject = plane,
                Ray = new Ray { Origin = Vector3.Zero, Direction = Vector3.UnitZ },
                Distance = 5
            };
            var sample = new Sample { Effect = 1, Depth = 0 };
            var stack = new Stack<Sample>();
            var material = new MixedMaterial
            {
                Materials = new List<MixedMaterialMaterial>
                {
                    new() { Material = new FullBright { Color = System.Drawing.Color.FromArgb(255, 255, 0, 255) }, Effect = 0.5f },
                    new() { Material = new FullBright { Color = System.Drawing.Color.FromArgb(255, 0, 255, 0) }, Effect = 0.25f }
                }
            };

            var color = material.Render(intersection, stack, sample);

            Assert.Equal(0.5f, color.R, 4);
            Assert.Equal(0.25f, color.G, 4);
            Assert.Equal(0.5f, color.B, 4);
        }
    }
}