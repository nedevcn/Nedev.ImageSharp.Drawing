// Copyright (c) Six Labors.
// Licensed under the Apache License, Version 2.0.

using Nedev.ImageSharp.PixelFormats;
using Nedev.ImageSharp.Processing;

using Xunit;

namespace Nedev.ImageSharp.Drawing.Tests.Drawing
{
    using Nedev.ImageSharp.Drawing.Processing;
    using Nedev.ImageSharp.Drawing.Tests.TestUtilities.ImageComparison;

    [GroupOutput("Drawing/GradientBrushes")]
    public class FillRadialGradientBrushTests
    {
        public static ImageComparer TolerantComparer = ImageComparer.TolerantPercentage(0.01f);

        [Theory]
        [WithBlankImage(200, 200, PixelTypes.Rgba32)]
        public void WithEqualColorsReturnsUnicolorImage<TPixel>(
            TestImageProvider<TPixel> provider)
            where TPixel : unmanaged, IPixel<TPixel>
        {
            using (Image<TPixel> image = provider.GetImage())
            {
                Color red = Color.Red;

                var unicolorRadialGradientBrush =
                    new RadialGradientBrush(
                        new Point(0, 0),
                        100,
                        GradientRepetitionMode.None,
                        new ColorStop(0, red),
                        new ColorStop(1, red));

                image.Mutate(x => x.Fill(unicolorRadialGradientBrush));

                image.DebugSave(provider, appendPixelTypeToFileName: false, appendSourceFileOrDescription: false);

                // no need for reference image in this test:
                image.ComparePixelBufferTo(red);
            }
        }

        [Theory]
        [WithBlankImage(200, 200, PixelTypes.Rgba32, 100, 100)]
        [WithBlankImage(200, 200, PixelTypes.Rgba32, 0, 0)]
        [WithBlankImage(200, 200, PixelTypes.Rgba32, 100, 0)]
        [WithBlankImage(200, 200, PixelTypes.Rgba32, 0, 100)]
        [WithBlankImage(200, 200, PixelTypes.Rgba32, -40, 100)]
        public void WithDifferentCentersReturnsImage<TPixel>(
            TestImageProvider<TPixel> provider,
            int centerX,
            int centerY)
            where TPixel : unmanaged, IPixel<TPixel>
        {
            provider.VerifyOperation(
                TolerantComparer,
                image =>
                    {
                        var brush = new RadialGradientBrush(
                            new Point(centerX, centerY),
                            image.Width / 2f,
                            GradientRepetitionMode.None,
                            new ColorStop(0, Color.Red),
                            new ColorStop(1, Color.Yellow));

                        image.Mutate(x => x.Fill(brush));
                    },
                $"center({centerX},{centerY})",
                false,
                false);
        }
    }
}
