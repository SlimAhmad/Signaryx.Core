// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Signaryx.Samples.Blazor.Views.Bases
{
    /// <summary>Wraps the browser's canvas: a place to draw or write a signature.</summary>
    public partial class SignatureCanvasBase : ComponentBase, IAsyncDisposable
    {
        private const long MaximumImageSize = 1024 * 1024;
        private ElementReference canvas;
        private IJSObjectReference module;

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public async ValueTask WriteTextAsync(string text) =>
            await this.module.InvokeVoidAsync("write", this.canvas, text);

        public async ValueTask ClearAsync() =>
            await this.module.InvokeVoidAsync("clear", this.canvas);

        /// <summary>Returns a PNG, or an empty array when nothing is drawn.</summary>
        public async ValueTask<byte[]> ReadImageAsync()
        {
            // .NET can't open an empty stream from the browser.
            if (await this.module.InvokeAsync<bool>("hasInk", this.canvas) is false)
            {
                return [];
            }

            await using IJSStreamReference streamReference =
                await this.module.InvokeAsync<IJSStreamReference>("read", this.canvas);

            await using Stream stream = await streamReference.OpenReadStreamAsync(MaximumImageSize);
            using var image = new MemoryStream();
            await stream.CopyToAsync(image);

            return image.ToArray();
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

            GC.SuppressFinalize(this);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                this.module = await JSRuntime.InvokeAsync<IJSObjectReference>(
                    "import", "./Views/Bases/SignatureCanvasBase.razor.js");

                await this.module.InvokeVoidAsync("start", this.canvas);
            }
        }
    }
}
