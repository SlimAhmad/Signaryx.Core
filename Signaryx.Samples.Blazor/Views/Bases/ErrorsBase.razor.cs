// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using Microsoft.AspNetCore.Components;

namespace Signaryx.Samples.Blazor.Views.Bases
{
    public partial class ErrorsBase : ComponentBase
    {
        [Parameter, EditorRequired]
        public List<string> Errors { get; set; }
    }
}
