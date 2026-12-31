// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using ADotNet.Clients;
using ADotNet.Clients.Builders;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks.SetupDotNetTaskV5s;

namespace Signaryx.Infrastructure.Services
{
    internal class ScriptGenerationService
    {
        private const string WorkflowsPath = "../../../../.github/workflows";
        private readonly ADotNetClient adotNetClient;

        public ScriptGenerationService()
        {
            this.adotNetClient = new ADotNetClient();
            Directory.CreateDirectory(WorkflowsPath);
        }

        public void GenerateBuildScript(
            string branchName,
            string projectName,
            string dotNetVersion)
        {
            GitHubPipelineBuilder.CreateNewPipeline()
                .SetName(projectName)
                .OnPush(branchName)
                .OnPullRequest(branchName)

                .AddJob("build", job => job
                    .WithName("Build & Unit Tests")
                    .RunsOn(BuildMachines.UbuntuLatest)
                    .AddCheckoutStep("Check out")
                    .AddSetupDotNetStep(dotNetVersion)
                    .AddRestoreStep()
                    .AddBuildStep()
                    .AddTestStep(
                        name: "Test - Core Unit",
                        command:
                            "dotnet test Signaryx.Core.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - AspNetCore Unit",
                        command:
                            "dotnet test Signaryx.AspNetCore.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Avalonia Unit",
                        command:
                            "dotnet test Signaryx.Avalonia.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - MAUI Unit",
                        command:
                            "dotnet test Signaryx.Maui.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Blazor Unit",
                        command:
                            "dotnet test Signaryx.Blazor.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - Blazor Sample Unit",
                        command:
                            "dotnet test Signaryx.Samples.Blazor.Tests.Unit " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - API Sample Unit",
                        command:
                            "dotnet test Signaryx.Samples.Api.Tests.Unit " +
                            "--no-build --verbosity normal"))

                .AddJob("build-acceptance", job => job
                    .WithName("Build & Acceptance Tests")
                    .RunsOn(BuildMachines.UbuntuLatest)
                    .AddCheckoutStep("Check out")
                    .AddSetupDotNetStep(dotNetVersion)
                    .AddRestoreStep()
                    .AddBuildStep()
                    .AddTestStep(
                        name: "Test - Core Acceptance",
                        command:
                            "dotnet test Signaryx.Core.Tests.Acceptance " +
                            "--no-build --verbosity normal")
                    .AddTestStep(
                        name: "Test - API Sample Acceptance",
                        command:
                            "dotnet test Signaryx.Samples.Api.Tests.Acceptance " +
                            "--no-build --verbosity normal"))

                .SaveToFile($"{WorkflowsPath}/build.yml");
        }

        public void GenerateReleaseScript(
            string branchName,
            string dotNetVersion)
        {
            var githubPipeline = new GithubPipeline
            {
                Name = "Release",

                OnEvents = new Events
                {
                    Push = new PushEvent
                    {
                        Tags = ["v*"]
                    }
                },

                Jobs = new Dictionary<string, Job>
                {
                    {
                        "build",
                        CreateReleaseBuildJob(branchName, dotNetVersion)
                    },
                    {
                        "publish",
                        CreatePublishJob(dotNetVersion)
                    }
                }
            };

            this.adotNetClient.SerializeAndWriteToFile(
                adoPipeline: githubPipeline,
                path: $"{WorkflowsPath}/release.yml");
        }

        private static Job CreateReleaseBuildJob(string branchName, string dotNetVersion)
        {
            return new Job
            {
                Name = "Build, Test & Pack",
                RunsOn = BuildMachines.UbuntuLatest,

                Steps = new List<GithubTask>
                {
                    new CheckoutTaskV5
                    {
                        Name = "Check out",

                        With = new Dictionary<string, string>
                        {
                            ["fetch-depth"] = "0"
                        }
                    },

                    new GithubTask
                    {
                        Name = "Check the tag is on the main branch",
                        Shell = "bash",

                        Run =
                            $"git merge-base --is-ancestor \"$GITHUB_SHA\" origin/{branchName} || " +
                            $"{{ echo \"::error::$GITHUB_REF_NAME is not on {branchName}\"; exit 1; }}"
                    },

                    CreateSetupDotNetTask(dotNetVersion),

                    new GithubTask
                    {
                        Name = "Restore",
                        Run = "dotnet restore"
                    },

                    new GithubTask
                    {
                        Name = "Build",

                        Run =
                            "dotnet build --no-restore --configuration Release " +
                            "-p:ContinuousIntegrationBuild=true"
                    },

                    new GithubTask
                    {
                        Name = "Pack",

                        Run =
                            "dotnet pack Signaryx.slnx --no-build --configuration Release " +
                            "--output packages"
                    },

                    new GithubTask
                    {
                        Name = "Check every package has the version in the tag",
                        Shell = "bash",

                        Run =
                            "for project in $(ls packages/*.nupkg | grep -oE 'Signaryx(\\.[A-Za-z]+)*'); do\n" +
                            "[ -f \"packages/$project.${GITHUB_REF_NAME#v}.nupkg\" ] || " +
                            "{ echo \"::error::$project does not match $GITHUB_REF_NAME\"; exit 1; }\n" +
                            "done"
                    },

                    new GithubTask
                    {
                        Name = "Test - Core Unit",

                        Run =
                            "dotnet test Signaryx.Core.Tests.Unit " +
                            "--no-build --configuration Release --verbosity normal"
                    },

                    new GithubTask
                    {
                        Name = "Test - AspNetCore Unit",

                        Run =
                            "dotnet test Signaryx.AspNetCore.Tests.Unit " +
                            "--no-build --configuration Release --verbosity normal"
                    },

                    new GithubTask
                    {
                        Name = "Test - Avalonia Unit",

                        Run =
                            "dotnet test Signaryx.Avalonia.Tests.Unit " +
                            "--no-build --configuration Release --verbosity normal"
                    },

                    new GithubTask
                    {
                        Name = "Test - MAUI Unit",

                        Run =
                            "dotnet test Signaryx.Maui.Tests.Unit " +
                            "--no-build --configuration Release --verbosity normal"
                    },

                    new GithubTask
                    {
                        Name = "Test - Blazor Unit",

                        Run =
                            "dotnet test Signaryx.Blazor.Tests.Unit " +
                            "--no-build --configuration Release --verbosity normal"
                    },

                    new GithubTask
                    {
                        Name = "Test - Core Acceptance",

                        Run =
                            "dotnet test Signaryx.Core.Tests.Acceptance " +
                            "--no-build --configuration Release --verbosity normal"
                    },

                    new GithubTask
                    {
                        Name = "Keep the packages",
                        Uses = "actions/upload-artifact@v7",

                        With = new Dictionary<string, string>
                        {
                            ["name"] = "packages",
                            ["path"] = "packages",
                            ["if-no-files-found"] = "error"
                        }
                    }
                },

                Permissions = new Dictionary<string, string>
                {
                    ["contents"] = "read"
                }
            };
        }

        private static Job CreatePublishJob(string dotNetVersion)
        {
            return new Job
            {
                Name = "Publish to NuGet",
                RunsOn = BuildMachines.UbuntuLatest,
                Needs = ["build"],
                Environment = "nuget",

                Steps = new List<GithubTask>
                {
                    new GithubTask
                    {
                        Name = "Get the tested packages",
                        Uses = "actions/download-artifact@v8",

                        With = new Dictionary<string, string>
                        {
                            ["name"] = "packages",
                            ["path"] = "packages"
                        }
                    },

                    CreateSetupDotNetTask(dotNetVersion),

                    new GithubTask
                    {
                        Name = "Sign in to NuGet",
                        Id = "login",
                        Uses = "NuGet/login@v1",

                        With = new Dictionary<string, string>
                        {
                            ["user"] = "${{ secrets.NUGET_USER }}"
                        }
                    },

                    new GithubTask
                    {
                        Name = "Push",

                        Run =
                            "dotnet nuget push \"packages/*.nupkg\" " +
                            "--source https://api.nuget.org/v3/index.json " +
                            "--api-key ${{ steps.login.outputs.NUGET_API_KEY }} --skip-duplicate"
                    }
                },

                Permissions = new Dictionary<string, string>
                {
                    ["id-token"] = "write"
                }
            };
        }

        private static SetupDotNetTaskV5 CreateSetupDotNetTask(string dotNetVersion)
        {
            return new SetupDotNetTaskV5
            {
                Name = "Setup Dot Net Version",

                With = new TargetDotNetVersionV5
                {
                    DotNetVersion = dotNetVersion
                }
            };
        }

        public void GeneratePrLintScript()
        {
            var githubPipeline = new GithubPipeline
            {
                Name = "PR Linter",

                OnEvents = new Events
                {
                    PullRequest = new PullRequestEvent
                    {
                        Types = ["opened", "edited", "synchronize", "reopened"]
                    }
                },

                Jobs = new Dictionary<string, Job>
                {
                    {
                        "label",
                        new LabelJobV3(runsOn: BuildMachines.UbuntuLatest)
                        {
                            Name = "Label"
                        }
                    }
                }
            };

            this.adotNetClient.SerializeAndWriteToFile(
                adoPipeline: githubPipeline,
                path: $"{WorkflowsPath}/prLinter.yml");
        }
    }
}
