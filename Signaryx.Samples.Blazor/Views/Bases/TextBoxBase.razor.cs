// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace Signaryx.Samples.Blazor.Views.Bases
{
    public partial class TextBoxBase : ComponentBase
    {
        [Parameter, EditorRequired]
        public string Label { get; set; }

        [Parameter]
        public string Placeholder { get; set; }

        [Parameter]
        public string Value { get; set; }

        [Parameter]
        public EventCallback<string> ValueChanged { get; set; }

        private async Task ChangeValueAsync(ChangeEventArgs changeEventArgs) =>
            await ValueChanged.InvokeAsync(changeEventArgs.Value?.ToString());
    }
}
