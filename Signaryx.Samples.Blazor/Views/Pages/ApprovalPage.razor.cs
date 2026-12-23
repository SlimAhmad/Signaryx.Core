// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Components;
using Signaryx.Samples.Blazor.Models.Documents;

namespace Signaryx.Samples.Blazor.Views.Pages
{
    public partial class ApprovalPage : ComponentBase
    {
        [Inject]
        public SampleDocument SampleDocument { get; set; }
    }
}
