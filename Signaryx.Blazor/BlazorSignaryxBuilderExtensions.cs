// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Blazor;

namespace Signaryx
{
    public static class BlazorSignaryxBuilderExtensions
    {
        /// <summary>
        /// Adds what the Blazor components of Signaryx need. They run on the server, in interactive render mode.
        /// </summary>
        public static SignaryxBuilder AddComponents(this SignaryxBuilder builder)
        {
            builder.Services.AddSignaryxComponents();

            return builder;
        }
    }
}
