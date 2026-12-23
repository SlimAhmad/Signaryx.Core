// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Signaryx.Samples.Blazor.Models.Bases;

namespace Signaryx.Samples.Blazor.Views.Bases
{
    public partial class FilePickerBase : ComponentBase
    {
        [Parameter, EditorRequired]
        public string Label { get; set; }

        [Parameter]
        public string Accept { get; set; }

        [Parameter]
        public long MaximumSize { get; set; } = 10 * 1024 * 1024;

        [Parameter]
        public EventCallback<PickedFile> OnPicked { get; set; }

        private async Task ReadFileAsync(InputFileChangeEventArgs inputFileChangeEventArgs)
        {
            IBrowserFile browserFile = inputFileChangeEventArgs.File;

            if (browserFile.Size > MaximumSize)
            {
                await OnPicked.InvokeAsync(new PickedFile { Name = browserFile.Name, IsTooLarge = true });

                return;
            }

            await using Stream stream = browserFile.OpenReadStream(MaximumSize);
            using var content = new MemoryStream();
            await stream.CopyToAsync(content);

            await OnPicked.InvokeAsync(
                new PickedFile
                {
                    Name = browserFile.Name,
                    Content = content.ToArray()
                });
        }
    }
}
