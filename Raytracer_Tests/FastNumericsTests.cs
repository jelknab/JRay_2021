using JRay_2021;
using System;
using System.Numerics;
using Xunit;

namespace Raytracer_Tests
{
    public class FastNumericsTests
    {
        [Fact]
        public void FastSqrtOfZeroIsZero()
        {
            Assert.Equal(0f, FastNumerics.Sqrt(0));
        }

        [Fact]
        public void FastSqrtIsExactForPowersOfTwo()
        {
            // The bit hack halves the exponent, which is exact for powers of two.
            Assert.Equal(1f, FastNumerics.Sqrt(1));
            Assert.Equal(2f, FastNumerics.Sqrt(4));
            Assert.Equal(0.5f, FastNumerics.Sqrt(0.25f));
            Assert.Equal(32f, FastNumerics.Sqrt(1024));
        }

        [Theory]
        [InlineData(2f)]
        [InlineData(3f)]
        [InlineData(10f)]
        [InlineData(0.1f)]
        [InlineData(123.456f)]
        public void FastSqrtIsApproximatelyCorrect(float z)
        {
            var exact = MathF.Sqrt(z);
            var fast = FastNumerics.Sqrt(z);

            Assert.InRange(fast, exact * 0.9f, exact * 1.1f);
        }

        [Fact]
        public void FastInvSqrtOfZeroIsZero()
        {
            Assert.Equal(0f, FastNumerics.InvSqrt(0));
        }

        [Theory]
        [InlineData(4f)]
        [InlineData(25f)]
        public void FastInvSqrtActuallyApproximatesSqrt(float z)
        {
            // Despite its name, InvSqrt multiplies the Newton iteration result by z,
            // so it returns an approximation of sqrt(z), not 1/sqrt(z).
            var exact = MathF.Sqrt(z);
            var fast = FastNumerics.InvSqrt(z);

            Assert.InRange(fast, exact * 0.99f, exact * 1.01f);
        }

        [Fact]
        public void NormalizeProducesNearUnitVector()
        {
            var normalized = FastNumerics.Normalize(new Vector3(3, 4, 0));

            // The InvSqrt approximation leaves a small length error (~0.2%).
            Assert.InRange(normalized.Length(), 0.99f, 1.01f);
        }

        [Fact]
        public void NormalizePreservesDirection()
        {
            var normalized = FastNumerics.Normalize(new Vector3(0, 0, 5));

            Assert.Equal(0f, normalized.X);
            Assert.Equal(0f, normalized.Y);
            Assert.InRange(normalized.Z, 0.99f, 1.01f);
        }
    }
}