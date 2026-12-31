// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Signaryx.Blazor.Views.Bases
{
    /// <summary>Wraps the browser's canvas: a place to draw or write a signature.</summary>
    public partial class SignaturePad : ComponentBase, IAsyncDisposable
    {
        private const long MaximumImageSize = 1024 * 1024;
        private ElementReference canvas;
        private Task<IJSObjectReference> moduleTask;

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        public async ValueTask WriteTextAsync(string text) =>
            await (await LoadModuleAsync()).InvokeVoidAsync("write", this.canvas, text);

        public async ValueTask ClearAsync() =>
            await (await LoadModuleAsync()).InvokeVoidAsync("clear", this.canvas);

        /// <summary>Returns a PNG, or an empty array when nothing is drawn.</summary>
        public async ValueTask<byte[]> ReadImageAsync()
        {
            IJSObjectReference module = await LoadModuleAsync();

            // .NET can't open an empty stream from the browser.
            if (await module.InvokeAsync<bool>("hasInk", this.canvas) is false)
            {
                return [];
            }

            await using IJSStreamReference streamReference =
                await module.InvokeAsync<IJSStreamReference>("read", this.canvas);

            await using Stream stream = await streamReference.OpenReadStreamAsync(MaximumImageSize);
            using var image = new MemoryStream();
            await stream.CopyToAsync(image);

            return image.ToArray();
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                if (this.moduleTask is not null)
                {
                    await (await this.moduleTask).DisposeAsync();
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
                await LoadModuleAsync();
            }
        }

        // A person can press a button before the script has arrived, so everyone waits for the same one.
        private Task<IJSObjectReference> LoadModuleAsync() =>
            this.moduleTask ??= StartModuleAsync();

        private async Task<IJSObjectReference> StartModuleAsync()
        {
            IJSObjectReference module = await JSRuntime.InvokeAsync<IJSObjectReference>(
                "import", "./_content/Signaryx.Blazor/Views/Bases/SignaturePad.razor.js");

            await module.InvokeVoidAsync("start", this.canvas);

            return module;
        }
    }
}
