// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Samples.Blazor.Models.Tenants
{
    // This sample has one tenant. A real application takes it from the person who signed in.
    internal static class SampleTenant
    {
        public static readonly Guid Id = new Guid("5f0f3a52-7c0e-4f0a-9d53-0f2f2c1f7a10");
        public const string SenderEmail = "hr@acme.example";
    }
}
