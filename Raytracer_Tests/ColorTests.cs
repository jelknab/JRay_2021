using Xunit;
using JRayColor = JRay_2021.primitives.Color;

namespace Raytracer_Tests
{
    public class ColorTests
    {
        [Fact]
        public void DefaultColorIsBlack()
        {
            var color = new JRayColor();

            Assert.Equal(0f, color.R);
            Assert.Equal(0f, color.G);
            Assert.Equal(0f, color.B);
        }

        [Fact]
        public void StaticBlackIsBlack()
        {
            Assert.Equal(0f, JRayColor.Black.R);
            Assert.Equal(0f, JRayColor.Black.G);
            Assert.Equal(0f, JRayColor.Black.B);
        }

        [Fact]
        public void ConvertsFromSystemDrawingColor()
        {
            var color = new JRayColor(System.Drawing.Color.FromArgb(255, 255, 128, 0));

            Assert.Equal(1f, color.R, 4);
            Assert.Equal(128 / 255.0f, color.G, 4);
            Assert.Equal(0f, color.B, 4);
        }

        [Fact]
        public void WhiteConvertsToOne()
        {
            var color = new JRayColor(System.Drawing.Color.White);

            Assert.Equal(1f, color.R, 4);
            Assert.Equal(1f, color.G, 4);
            Assert.Equal(1f, color.B, 4);
        }
    }
}