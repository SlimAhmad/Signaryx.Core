// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using PDFtoImage;
using Signaryx.Samples.Blazor.Models.Bases;
using SkiaSharp;

namespace Signaryx.Samples.Blazor.Views.Bases
{
    /// <summary>Wraps PDFtoImage: shows the pages of a PDF as pictures, with boxes drawn over them.</summary>
    public partial class PdfPagesBase : ComponentBase
    {
        // A fixed width on screen turns the place of a click into a fraction of the page without JavaScript.
        private const int PageWidth = 616;
        private const int ImageWidth = PageWidth * 2;
        private byte[] shownContent;
        private List<PdfPageImage> pages = [];

        [Parameter, EditorRequired]
        public byte[] Content { get; set; }

        [Parameter]
        public List<PageMark> Marks { get; set; } = [];

        [Parameter]
        public EventCallback<PagePoint> OnPagePicked { get; set; }

        protected override void OnParametersSet()
        {
            if (ReferenceEquals(this.shownContent, Content) is false)
            {
                this.shownContent = Content;
                this.pages = Content is null ? [] : RenderPages(Content);
            }
        }

        private static List<PdfPageImage> RenderPages(byte[] content)
        {
            var renderOptions = new RenderOptions(Width: ImageWidth, WithAspectRatio: true, WithAnnotations: true);

            return Conversion.ToImages(content, options: renderOptions)
                .Select(MapToPdfPageImage)
                    .ToList();
        }

        private static PdfPageImage MapToPdfPageImage(SKBitmap bitmap, int index)
        {
            using SKBitmap pageBitmap = bitmap;
            using SKData image = pageBitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return new PdfPageImage
            {
                Number = index + 1,
                Source = $"data:image/png;base64,{Convert.ToBase64String(image.ToArray())}",
                Height = (double)PageWidth * pageBitmap.Height / pageBitmap.Width
            };
        }

        private async Task PickPointAsync(PdfPageImage page, MouseEventArgs mouseEventArgs)
        {
            await OnPagePicked.InvokeAsync(
                new PagePoint
                {
                    PageNumber = page.Number,
                    Left = mouseEventArgs.OffsetX / PageWidth,
                    Top = mouseEventArgs.OffsetY / page.Height
                });
        }

        private static string FormatPageStyle(PdfPageImage page) =>
            string.Create(CultureInfo.InvariantCulture, $"width:{PageWidth}px;height:{page.Height:0.##}px");

        private static string FormatMarkStyle(PageMark mark)
        {
            FormattableString position =
                $"left:{100 * mark.Left:0.##}%;top:{100 * mark.Top:0.##}%;";

            FormattableString size =
                $"width:{100 * mark.Width:0.##}%;height:{100 * mark.Height:0.##}%;";

            return FormattableString.Invariant(position)
                + FormattableString.Invariant(size)
                + $"--mark:var(--signer-{mark.ColorIndex % 3})";
        }
    }
}
