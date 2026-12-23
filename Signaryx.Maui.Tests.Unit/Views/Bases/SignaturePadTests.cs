// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using FluentAssertions;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Signaryx.Maui.Views.Bases;
using SkiaSharp;

namespace Signaryx.Maui.Tests.Unit.Views.Bases
{
    public class SignaturePadTests
    {
        private readonly SignaturePad signaturePad = new();
        private int changeCount;

        public SignaturePadTests()
        {
            this.signaturePad.SignatureChanged += (_, _) => this.changeCount++;

            // No device lays the pad out here.
            this.signaturePad.Frame = new Rect(x: 0, y: 0, width: 400, height: 150);

            if (this.signaturePad.Content is Grid grid)
            {
                grid.OfType<GraphicsView>().Single().Frame = this.signaturePad.Frame;
            }
        }

        [Fact]
        public void ShouldTurnDrawingIntoPngWithoutEmptySpace()
        {
            // given
            this.signaturePad.IsEmpty.Should().BeTrue();

            // when
            Draw(new PointF(100, 50), new PointF(150, 90), new PointF(200, 50));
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

        [Fact]
        public void ShouldKeepASingleDot()
        {
            // when
            Draw(new PointF(100, 50));
            using SKBitmap image = SKBitmap.Decode(this.signaturePad.ToPng());

            // then
            image.GetPixel(image.Width / 2, image.Height / 2).Alpha.Should().Be(255);
        }

        [Fact]
        public void ShouldKeepDrawingInsideThePad()
        {
            // when
            Draw(new PointF(390, 140), new PointF(900, 900));
            using SKBitmap image = SKBitmap.Decode(this.signaturePad.ToPng());

            // then
            image.Width.Should().BeLessThanOrEqualTo(40);
            image.Height.Should().BeLessThanOrEqualTo(40);
        }

        [Fact]
        public void ShouldWriteNameInsteadOfDrawing()
        {
            // given
            Draw(new PointF(10, 10), new PointF(390, 140));

            // when
            this.signaturePad.WriteName(" Ada Obi ");
            using SKBitmap image = SKBitmap.Decode(this.signaturePad.ToPng());

            // then
            this.signaturePad.IsEmpty.Should().BeFalse();
            image.Height.Should().BeLessThan(200);
            image.Pixels.Should().Contain(pixel => pixel.Alpha == 255);
        }

        [Fact]
        public void ShouldFitALongName()
        {
            // when
            this.signaturePad.WriteName(new string('W', count: 200));
            using SKBitmap image = SKBitmap.Decode(this.signaturePad.ToPng());

            // then
            image.Width.Should().BeLessThanOrEqualTo(800);
        }

        [Theory]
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

        [Fact]
        public void ShouldShowTheNameThatGoesOnTheDocument()
        {
            // given
            Image nameImage = ((Grid)this.signaturePad.Content).OfType<Image>().Single();

            // when
            this.signaturePad.WriteName("Ada Obi");
            bool isShownAfterWriting = nameImage.IsVisible;
            Draw(new PointF(100, 50), new PointF(200, 60));

            // then
            isShownAfterWriting.Should().BeTrue();
            nameImage.IsVisible.Should().BeFalse();
        }

        [Theory]
        [InlineData("Ọlábísí")]
        [InlineData("李小龍")]
        public void ShouldWriteNamesOfOtherLanguages(string name)
        {
            // when
            this.signaturePad.WriteName(name);
            using SKBitmap image = SKBitmap.Decode(this.signaturePad.ToPng());

            // then
            image.Pixels.Should().Contain(pixel => pixel.Alpha == 255);
        }

        [Fact]
        public void ShouldClear()
        {
            // given
            Draw(new PointF(100, 50), new PointF(200, 60));

            // when
            this.signaturePad.Clear();

            // then
            this.signaturePad.IsEmpty.Should().BeTrue();
        }

        // Touches the pad as MAUI does on a device.
        private void Draw(PointF start, params PointF[] points)
        {
            var graphicsView = (IGraphicsView)((Grid)this.signaturePad.Content).OfType<GraphicsView>().Single();
            graphicsView.StartInteraction([start]);

            foreach (PointF point in points)
            {
                graphicsView.DragInteraction([point]);
            }

            graphicsView.EndInteraction([points.LastOrDefault(start)], isInsideBounds: true);
        }
    }
}
