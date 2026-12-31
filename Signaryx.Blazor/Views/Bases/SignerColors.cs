// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Blazor.Views.Bases
{
    /// <summary>Gives each signer the same color in the list and on the page.</summary>
    internal static class SignerColors
    {
        private static readonly string[] colors =
        [
            "var(--signaryx-signer-1, #1f4fd8)",
            "var(--signaryx-signer-2, #b0418f)",
            "var(--signaryx-signer-3, #0b7a75)"
        ];

        public static string Find(int index) => colors[index % colors.Length];
    }
}
