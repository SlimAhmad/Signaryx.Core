// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Maui.Graphics;
using SkiaSharp;

namespace Signaryx.Maui.Views.Bases
{
    public partial class SignaturePad
    {
        private const float ImageScale = 2;
        private const float NameSize = 40;
        private const float DefaultWidth = 300;
        private static readonly Color inkColor = Color.FromArgb("#17233C");
        private static readonly SKColor inkImageColor = SKColor.Parse("#17233C");

        private byte[] DrawStrokes()
        {
            List<PointF> points = this.strokes.SelectMany(stroke => stroke).ToList();

            var area = new SKRect(
                points.Min(point => point.X),
                points.Min(point => point.Y),
                points.Max(point => point.X),
                points.Max(point => point.Y));

            area.Inflate(InkWidth * 2, InkWidth * 2);

            return DrawImage(area, canvas =>
            {
                foreach (List<PointF> stroke in this.strokes)
                {
                    DrawStroke(canvas, stroke);
                }
            });
        }

        private static void DrawStroke(SKCanvas canvas, List<PointF> stroke)
        {
            using SKPaint ink = CreateInk();

            if (stroke.Count is 1)
            {
                canvas.DrawCircle(stroke[0].X, stroke[0].Y, DotRadius, ink);

                return;
            }

            ink.Style = SKPaintStyle.Stroke;
            ink.StrokeWidth = InkWidth;
            ink.StrokeCap = SKStrokeCap.Round;

            for (int index = 1; index < stroke.Count; index++)
            {
                PointF start = stroke[index - 1];
                PointF end = stroke[index];
                canvas.DrawLine(start.X, start.Y, end.X, end.Y, ink);
            }
        }

        private byte[] DrawName()
        {
            using SKTypeface typeface = FindTypeface(this.writtenName);
            using var font = new SKFont(typeface, NameSize) { LinearMetrics = true, Subpixel = true };
            float availableWidth = Math.Max(1, (Width > 0 ? (float)Width : DefaultWidth) - 24);
            float width = font.MeasureText(this.writtenName);

            if (width > availableWidth)
            {
                font.Size = Math.Max(1, NameSize * availableWidth / width);
            }

            font.MeasureText(this.writtenName, out SKRect area);
            area.Inflate(InkWidth, InkWidth);
            using SKPaint ink = CreateInk();

            return DrawImage(area, canvas => canvas.DrawText(this.writtenName, x: 0, y: 0, font, ink));
        }

        // The default font of a device doesn't have the letters of every language.
        private static SKTypeface FindTypeface(string name)
        {
            SKTypeface typeface = SKTypeface.FromFamilyName(familyName: null, SKFontStyle.Italic);

            Rune missingLetter = name.EnumerateRunes().FirstOrDefault(letter =>
                typeface.ContainsGlyph(letter.Value) is false);

            return missingLetter == default
                ? typeface
                : SKFontManager.Default.MatchCharacter(missingLetter.Value) ?? typeface;
        }

        private static SKPaint CreateInk() =>
            new SKPaint { Color = inkImageColor, IsAntialias = true };

        private static byte[] DrawImage(SKRect area, Action<SKCanvas> draw)
        {
            using var bitmap = new SKBitmap(
                (int)Math.Ceiling(Math.Max(1, area.Width) * ImageScale),
                (int)Math.Ceiling(Math.Max(1, area.Height) * ImageScale));

            using (var canvas = new SKCanvas(bitmap))
            {
                canvas.Clear(SKColors.Transparent);
                canvas.Scale(ImageScale);
                canvas.Translate(-area.Left, -area.Top);
                draw(canvas);
            }

            using SKData image = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return image.ToArray();
        }
    }
}
