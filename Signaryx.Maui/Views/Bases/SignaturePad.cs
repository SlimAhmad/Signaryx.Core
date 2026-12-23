// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using SkiaSharp;

namespace Signaryx.Maui.Views.Bases
{
    /// <summary>
    /// A place to draw a signature with a finger, a pen or a mouse. It looks the same in light and dark themes, because
    /// the signature goes on a white page.
    /// </summary>
    public partial class SignaturePad : ContentView
    {
        private const float InkWidth = 2.5f;
        private const float DotRadius = 2.5f;
        private readonly List<List<PointF>> strokes = [];
        private readonly GraphicsView drawingView;
        private readonly Image nameImage;
        private List<PointF> currentStroke;
        private string writtenName;

        public SignaturePad()
        {
            this.drawingView = new GraphicsView { Drawable = new SignatureDrawable(this.strokes) };
            this.nameImage = CreateNameImage();
            this.drawingView.StartInteraction += (_, e) => StartStroke(e.Touches[0]);
            this.drawingView.DragInteraction += (_, e) => ContinueStroke(e.Touches[0]);
            this.drawingView.EndInteraction += (_, _) => this.currentStroke = null;
            this.drawingView.CancelInteraction += (_, _) => this.currentStroke = null;
            MinimumHeightRequest = 120;
            Content = new Grid { this.drawingView, this.nameImage };
        }

        /// <summary>Raised when the signature changes.</summary>
        public event EventHandler SignatureChanged;

        /// <summary>Whether nothing was drawn or written.</summary>
        public bool IsEmpty => this.strokes.Count is 0 && string.IsNullOrWhiteSpace(this.writtenName);

        /// <summary>Removes the signature.</summary>
        public void Clear() =>
            WriteName(name: null);

        /// <summary>Writes a name as the signature, for people who can't draw. It replaces a drawn signature.</summary>
        public void WriteName(string name)
        {
            this.strokes.Clear();
            this.currentStroke = null;
            this.writtenName = name?.Trim();
            ShowSignature();
        }

        /// <summary>Returns the signature as a PNG image, without the empty space around it.</summary>
        public byte[] ToPng()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("There is no signature yet.");
            }

            return this.strokes.Count is 0 ? DrawName() : DrawStrokes();
        }

        private void StartStroke(PointF point)
        {
            this.writtenName = null;
            this.currentStroke = [KeepInside(point)];
            this.strokes.Add(this.currentStroke);
            ShowSignature();
        }

        private void ContinueStroke(PointF point)
        {
            if (this.currentStroke is not null)
            {
                this.currentStroke.Add(KeepInside(point));
                this.drawingView.Invalidate();
            }
        }

        private PointF KeepInside(PointF point)
        {
            return new PointF(
                Math.Clamp(point.X, 0, (float)Math.Max(0, this.drawingView.Width)),
                Math.Clamp(point.Y, 0, (float)Math.Max(0, this.drawingView.Height)));
        }

        // People see the same image of their name that goes on the document.
        private void ShowSignature()
        {
            bool isNameWritten = string.IsNullOrWhiteSpace(this.writtenName) is false;
            this.nameImage.IsVisible = isNameWritten;

            if (isNameWritten)
            {
                ShowNameImage(DrawName());
            }

            this.drawingView.Invalidate();
            SignatureChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ShowNameImage(byte[] image)
        {
            SKImageInfo imageSize = SKBitmap.DecodeBounds(image);
            this.nameImage.WidthRequest = imageSize.Width / ImageScale;
            this.nameImage.HeightRequest = imageSize.Height / ImageScale;
            this.nameImage.Source = ImageSource.FromStream(() => new MemoryStream(image));
        }

        private static Image CreateNameImage()
        {
            return new Image
            {
                Aspect = Aspect.AspectFit,
                HorizontalOptions = LayoutOptions.Center,
                InputTransparent = true,
                IsVisible = false,
                VerticalOptions = LayoutOptions.Center
            };
        }

        private class SignatureDrawable(List<List<PointF>> strokes) : IDrawable
        {
            public void Draw(ICanvas canvas, RectF dirtyRect)
            {
                canvas.FillColor = Colors.White;
                canvas.FillRectangle(dirtyRect);
                canvas.FillColor = inkColor;
                canvas.StrokeColor = inkColor;
                canvas.StrokeSize = InkWidth;
                canvas.StrokeLineCap = LineCap.Round;
                canvas.StrokeLineJoin = LineJoin.Round;

                foreach (List<PointF> stroke in strokes)
                {
                    if (stroke.Count is 1)
                    {
                        canvas.FillCircle(stroke[0], DotRadius);
                    }

                    for (int index = 1; index < stroke.Count; index++)
                    {
                        canvas.DrawLine(stroke[index - 1], stroke[index]);
                    }
                }
            }
        }
    }
}
