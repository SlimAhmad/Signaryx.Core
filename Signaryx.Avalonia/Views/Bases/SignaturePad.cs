// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace Signaryx.Avalonia.Views.Bases
{
    /// <summary>
    /// A place to draw a signature with a finger, a pen or a mouse. It looks the same in light and dark themes, because
    /// the signature goes on a white page.
    /// </summary>
    public class SignaturePad : Control
    {
        private const double InkWidth = 2.5;
        private const double ImageScale = 2;
        private static readonly IBrush paperBrush = Brushes.White;
        private static readonly IBrush inkBrush = new SolidColorBrush(Color.Parse("#17233C"));

        private static readonly IPen inkPen =
            new Pen(inkBrush, InkWidth, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);

        private readonly List<List<Point>> strokes = [];
        private List<Point> currentStroke;
        private string writtenName;

        public SignaturePad()
        {
            Cursor = new Cursor(StandardCursorType.Cross);
            ClipToBounds = true;
            MinHeight = 120;
        }

        /// <summary>Raised when the signature changes.</summary>
        public event EventHandler SignatureChanged;

        /// <summary>Whether nothing was drawn or written.</summary>
        public bool IsEmpty => this.strokes.Count is 0 && string.IsNullOrWhiteSpace(this.writtenName);

        /// <summary>Removes the signature.</summary>
        public void Clear()
        {
            this.strokes.Clear();
            this.currentStroke = null;
            this.writtenName = null;
            RaiseSignatureChanged();
        }

        /// <summary>Writes a name as the signature, for people who can't draw. It replaces a drawn signature.</summary>
        public void WriteName(string name)
        {
            this.strokes.Clear();
            this.currentStroke = null;
            this.writtenName = name?.Trim();
            RaiseSignatureChanged();
        }

        /// <summary>Returns the signature as a PNG image, without the empty space around it.</summary>
        public byte[] ToPng()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("There is no signature yet.");
            }

            Rect area = FindSignatureArea();

            var imageSize = new PixelSize(
                (int)Math.Ceiling(area.Width * ImageScale),
                (int)Math.Ceiling(area.Height * ImageScale));

            using var image = new RenderTargetBitmap(imageSize, new Vector(96 * ImageScale, 96 * ImageScale));

            using (DrawingContext drawingContext = image.CreateDrawingContext())
            using (drawingContext.PushTransform(Matrix.CreateTranslation(-area.X, -area.Y)))
            {
                DrawSignature(drawingContext);
            }

            using var stream = new MemoryStream();
            image.Save(stream, new PngBitmapEncoderOptions());

            return stream.ToArray();
        }

        public override void Render(DrawingContext context)
        {
            context.FillRectangle(paperBrush, new Rect(Bounds.Size));
            DrawSignature(context);
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);

            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed is false)
            {
                return;
            }

            this.writtenName = null;
            this.currentStroke = [e.GetPosition(this)];
            this.strokes.Add(this.currentStroke);
            e.Pointer.Capture(this);

            // Otherwise a list around the pad would scroll while a finger draws.
            e.PreventGestureRecognition();
            e.Handled = true;
            RaiseSignatureChanged();
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);

            if (this.currentStroke is null)
            {
                return;
            }

            this.currentStroke.AddRange(e.GetIntermediatePoints(this).Select(point => KeepInside(point.Position)));
            e.Handled = true;
            InvalidateVisual();
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            this.currentStroke = null;
        }

        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
        {
            base.OnPointerCaptureLost(e);
            this.currentStroke = null;
        }

        private Point KeepInside(Point point) =>
            new Point(Math.Clamp(point.X, 0, Bounds.Width), Math.Clamp(point.Y, 0, Bounds.Height));

        private void DrawSignature(DrawingContext drawingContext)
        {
            foreach (List<Point> stroke in this.strokes)
            {
                if (stroke.Count is 1)
                {
                    drawingContext.DrawEllipse(inkBrush, pen: null, stroke[0], InkWidth, InkWidth);
                }

                for (int index = 1; index < stroke.Count; index++)
                {
                    drawingContext.DrawLine(inkPen, stroke[index - 1], stroke[index]);
                }
            }

            if (string.IsNullOrWhiteSpace(this.writtenName) is false)
            {
                FormattedText text = CreateNameText();
                drawingContext.DrawText(text, FindNamePosition(text));
            }
        }

        private Rect FindSignatureArea()
        {
            if (this.strokes.Count is 0)
            {
                FormattedText text = CreateNameText();

                return new Rect(FindNamePosition(text), new Size(text.Width, text.Height)).Inflate(InkWidth);
            }

            List<Point> points = this.strokes.SelectMany(stroke => stroke).ToList();
            var topLeft = new Point(points.Min(point => point.X), points.Min(point => point.Y));
            var bottomRight = new Point(points.Max(point => point.X), points.Max(point => point.Y));

            return new Rect(topLeft, bottomRight).Inflate(InkWidth * 2);
        }

        private Point FindNamePosition(FormattedText text) =>
            new Point((Bounds.Width - text.Width) / 2, (Bounds.Height - text.Height) / 2);

        private FormattedText CreateNameText()
        {
            FormattedText text = CreateNameText(fontSize: 40);
            double availableWidth = Math.Max(1, Bounds.Width - 24);

            return text.Width <= availableWidth
                ? text
                : CreateNameText(fontSize: Math.Max(1, 40 * availableWidth / text.Width));
        }

        private FormattedText CreateNameText(double fontSize)
        {
            return new FormattedText(
                this.writtenName,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(FontFamily.Default, FontStyle.Italic),
                fontSize,
                inkBrush);
        }

        private void RaiseSignatureChanged()
        {
            InvalidateVisual();
            SignatureChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
