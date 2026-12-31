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
using Microsoft.JSInterop;
using PDFtoImage;
using PDFtoImage.Exceptions;
using Signaryx.Blazor.Models.Bases;
using SkiaSharp;

namespace Signaryx.Blazor.Views.Bases
{
    /// <summary>Wraps PDFtoImage: shows the pages of a PDF as pictures, with boxes drawn over them.</summary>
    public partial class PdfPagesBase : ComponentBase, IAsyncDisposable
    {
        private const int PageWidth = 616;
        private const int ImageWidth = PageWidth * 2;
        private byte[] shownContent;
        private List<PdfPageImage> pages = [];
        private bool isLoading;
        private bool isUnreadable;
        private ElementReference container;
        private IJSObjectReference module;
        private DotNetObjectReference<PdfPagesBase> reference;

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        [Parameter, EditorRequired]
        public byte[] Content { get; set; }

        [Parameter]
        public List<PageMark> Marks { get; set; } = [];

        [Parameter]
        public EventCallback<PagePoint> OnPagePicked { get; set; }

        /// <summary>Raised once the pages are on the screen, or with false when the PDF can't be shown.</summary>
        [Parameter]
        public EventCallback<bool> OnShown { get; set; }

        /// <summary>Raised when a mark was dragged, resized or only clicked. Without it, marks stay in place.</summary>
        [Parameter]
        public EventCallback<PageMark> OnMarkChanged { get; set; }

        [JSInvokable]
        public async Task PickPointAsync(int pageNumber, double left, double top)
        {
            await OnPagePicked.InvokeAsync(
                new PagePoint
                {
                    PageNumber = pageNumber,
                    Left = left,
                    Top = top
                });
        }

        [JSInvokable]
        public async Task ChangeMarkAsync(int index, double left, double top, double width, double height)
        {
            PageMark mark = Marks.Single(mark => mark.Index == index);

            await OnMarkChanged.InvokeAsync(
                new PageMark
                {
                    Index = index,
                    PageNumber = mark.PageNumber,
                    Left = left,
                    Top = top,
                    Width = width,
                    Height = height,
                    Label = mark.Label
                });
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                if (this.module is not null)
                {
                    await this.module.DisposeAsync();
                }
            }
            catch (JSDisconnectedException)
            {
                // The browser is gone, and the module with it.
            }

            this.reference?.Dispose();
            GC.SuppressFinalize(this);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender && (OnMarkChanged.HasDelegate || OnPagePicked.HasDelegate))
            {
                this.reference = DotNetObjectReference.Create(this);

                this.module = await JSRuntime.InvokeAsync<IJSObjectReference>(
                    "import", "./_content/Signaryx.Blazor/Views/Bases/PdfPagesBase.razor.js");

                await this.module.InvokeVoidAsync("start", this.container, this.reference);
            }
        }

        protected override async Task OnParametersSetAsync()
        {
            if (ReferenceEquals(this.shownContent, Content) is false)
            {
                byte[] content = Content;
                this.shownContent = content;
                this.pages = [];
                this.isUnreadable = false;
                this.isLoading = content is not null;

                if (content is not null)
                {
                    await ShowPagesAsync(content);
                }
            }
        }

        // Drawing takes a while, so it never holds up the rest of the screen.
        private async Task ShowPagesAsync(byte[] content)
        {
            List<PdfPageImage> renderedPages = await Task.Run(() => RenderPages(content));

            // Another document may have been chosen in the meantime.
            if (ReferenceEquals(this.shownContent, content))
            {
                this.pages = renderedPages;
                this.isUnreadable = renderedPages.Count == 0;
                this.isLoading = false;
                await OnShown.InvokeAsync(this.isUnreadable is false);
            }
        }

        private static List<PdfPageImage> RenderPages(byte[] content)
        {
            var renderOptions = new RenderOptions(Width: ImageWidth, WithAspectRatio: true, WithAnnotations: true);

            try
            {
                return Conversion.ToImages(content, options: renderOptions)
                    .Select(MapToPdfPageImage)
                        .ToList();
            }
            catch (PdfException)
            {
                return [];
            }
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

        private static string FormatPageStyle(PdfPageImage page) =>
            string.Create(CultureInfo.InvariantCulture, $"max-width:{PageWidth}px;aspect-ratio:{PageWidth}/{page.Height:0.##}");

        private static string FormatMarkStyle(PageMark mark)
        {
            FormattableString position =
                $"left:{100 * mark.Left:0.####}%;top:{100 * mark.Top:0.####}%;";

            FormattableString size =
                $"width:{100 * mark.Width:0.####}%;height:{100 * mark.Height:0.####}%;";

            return FormattableString.Invariant(position)
                + FormattableString.Invariant(size)
                + $"--mark:{SignerColors.Find(mark.Index)}";
        }
    }
}
