// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Samples.Blazor.Models.Bases
{
    public class PickedFile
    {
        public string Name { get; set; }
        public byte[] Content { get; set; }
        public bool IsTooLarge { get; set; }
    }
}
