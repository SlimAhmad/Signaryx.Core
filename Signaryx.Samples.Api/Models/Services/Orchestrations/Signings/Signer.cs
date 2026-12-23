// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Samples.Api.Models.Services.Orchestrations.Signings
{
    public class Signer
    {
        public string Name { get; set; }
        public string Email { get; set; }

        /// <summary>
        /// The place to sign. Positions and sizes are fractions of the page, from its top left corner.
        /// </summary>
        public int PageNumber { get; set; } = 1;

        public double Left { get; set; } = 0.1;
        public double Top { get; set; } = 0.8;
        public double Width { get; set; } = 0.3;
        public double Height { get; set; } = 0.08;
    }
}
