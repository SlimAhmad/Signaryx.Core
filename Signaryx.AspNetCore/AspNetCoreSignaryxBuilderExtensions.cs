// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.AspNetCore;

namespace Signaryx
{
    public static class AspNetCoreSignaryxBuilderExtensions
    {
        /// <summary>
        /// Adds the HTTP endpoints for signers and signing vendors. Call MapControllers on the application too.
        /// </summary>
        public static SignaryxBuilder AddEndpoints(this SignaryxBuilder builder)
        {
            builder.Services.AddSignaryxEndpoints();

            return builder;
        }
    }
}
