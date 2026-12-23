// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using FluentAssertions;
using Signaryx.Avalonia.Views.Bases;
using SkiaSharp;

namespace Signaryx.Avalonia.Tests.Unit.Views.Bases
{
    public class SignaturePadTests
    {
        private readonly SignaturePad signaturePad = new() { Width = 400, Height = 150 };
        private readonly Window window;
        private int changeCount;

        public SignaturePadTests()
        {
            this.signaturePad.SignatureChanged += (_, _) => this.changeCount++;
            this.window = new Window { Width = 400, Height = 150, Content = this.signaturePad };
            this.window.Show();
        }

        [AvaloniaFact]
        public void ShouldTurnDrawingIntoPngWithoutEmptySpace()
        {
            // given
            this.signaturePad.IsEmpty.Should().BeTrue();

            // when
            Draw(new Point(100, 50), new Point(150, 90), new Point(200, 50));
            using SKBitmap image = SKBitmap.Decode(this.signaturePad.ToPng());

            // then
            this.signaturePad.IsEmpty.Should().BeFalse();
            this.changeCount.Should().BeGreaterThan(0);

            // The drawing is 100 by 40, with 5 around it, at twice the size.
            image.Width.Should().Be(220);
            image.Height.Should().Be(100);
            image.GetPixel(110, 90).Alpha.Should().Be(255);
            image.GetPixel(110, 10).Alpha.Should().Be(0);
        }

        [AvaloniaFact]
        public void ShouldKeepASingleDot()
        {
            // when
            Draw(new Point(100, 50));
            using SKBitmap image = SKBitmap.Decode(this.signaturePad.ToPng());

            // then
            image.GetPixel(image.Width / 2, image.Height / 2).Alpha.Should().Be(255);
        }

        [AvaloniaFact]
        public void ShouldKeepDrawingInsideThePad()
        {
            // when
            Draw(new Point(390, 140), new Point(900, 900));
            using SKBitmap image = SKBitmap.Decode(this.signaturePad.ToPng());

            // then
            image.Width.Should().BeLessThanOrEqualTo(40);
            image.Height.Should().BeLessThanOrEqualTo(40);
        }

        [AvaloniaFact]
        public void ShouldWriteNameInsteadOfDrawing()
        {
            // given
            Draw(new Point(10, 10), new Point(390, 140));

            // when
            this.signaturePad.WriteName(" Ada Obi ");
            using SKBitmap image = SKBitmap.Decode(this.signaturePad.ToPng());

            // then
            this.signaturePad.IsEmpty.Should().BeFalse();
            image.Height.Should().BeLessThan(200);
            image.Pixels.Should().Contain(pixel => pixel.Alpha == 255);
        }

        [AvaloniaFact]
        public void ShouldFitALongName()
        {
            // when
            this.signaturePad.WriteName(new string('W', count: 200));
            using SKBitmap image = SKBitmap.Decode(this.signaturePad.ToPng());

            // then
            image.Width.Should().BeLessThanOrEqualTo(800);
        }

        [AvaloniaTheory]
        [InlineData(null)]
        [InlineData(" ")]
        public void ShouldBeEmptyIfNameIsMissing(string missingName)
        {
            // when
            this.signaturePad.WriteName(missingName);

            // then
            this.signaturePad.IsEmpty.Should().BeTrue();
            Assert.Throws<InvalidOperationException>(() => this.signaturePad.ToPng());
        }

        [AvaloniaFact]
        public void ShouldClear()
        {
            // given
            Draw(new Point(100, 50), new Point(200, 60));

            // when
            this.signaturePad.Clear();

            // then
            this.signaturePad.IsEmpty.Should().BeTrue();
        }

        private void Draw(Point start, params Point[] points)
        {
            this.window.MouseDown(start, MouseButton.Left);

            foreach (Point point in points)
            {
                this.window.MouseMove(point);
            }

            this.window.MouseUp(points.Length is 0 ? start : points[^1], MouseButton.Left);
        }
    }
}
