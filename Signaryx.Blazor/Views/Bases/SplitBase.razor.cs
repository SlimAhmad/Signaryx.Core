// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Components;

namespace Signaryx.Blazor.Views.Bases
{
    /// <summary>Puts the controls next to the document, or above it on a narrow screen.</summary>
    public partial class SplitBase : ComponentBase
    {
        [Parameter]
        public RenderFragment Side { get; set; }

        [Parameter]
        public RenderFragment Document { get; set; }
    }
}
