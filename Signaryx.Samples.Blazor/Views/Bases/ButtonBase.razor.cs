// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Components;

namespace Signaryx.Samples.Blazor.Views.Bases
{
    public partial class ButtonBase : ComponentBase
    {
        [Parameter, EditorRequired]
        public string Label { get; set; }

        [Parameter]
        public bool IsPrimary { get; set; }

        [Parameter]
        public bool IsDisabled { get; set; }

        [Parameter]
        public EventCallback OnClick { get; set; }
    }
}
