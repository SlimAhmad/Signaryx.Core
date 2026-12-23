// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Infrastructure.Services;

namespace Signaryx.Infrastructure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var scriptGenerationService = new ScriptGenerationService();

            scriptGenerationService.GenerateBuildScript(
                branchName: "main",
                projectName: "Signaryx.Core",
                dotNetVersion: "11.0.100");

            scriptGenerationService.GenerateReleaseScript(
                branchName: "main",
                dotNetVersion: "11.0.100");

            scriptGenerationService.GeneratePrLintScript();
        }
    }
}
