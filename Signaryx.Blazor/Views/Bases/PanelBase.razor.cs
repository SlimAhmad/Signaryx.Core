// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Components;

namespace Signaryx.Blazor.Views.Bases
{
    /// <summary>A white card with a title.</summary>
    public partial class PanelBase : ComponentBase
    {
        [Parameter]
        public string Title { get; set; }

        [Parameter]
        public RenderFragment ChildContent { get; set; }
    }
}
