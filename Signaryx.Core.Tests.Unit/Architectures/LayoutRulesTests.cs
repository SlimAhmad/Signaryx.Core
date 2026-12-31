// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FluentAssertions;

namespace Signaryx.Core.Tests.Unit.Architectures
{
    /// <summary>
    /// The parts of the Signaryx package share one project, so the compiler no longer keeps them apart. These tests do.
    /// </summary>
    public class LayoutRulesTests
    {
        [Theory]
        [InlineData("Abstractions", "Signaryx.Core", "Signaryx.Pdf", "Signaryx.FileSystem", "Signaryx.DocuSeal")]
        [InlineData("Core", "Signaryx.Pdf", "Signaryx.FileSystem", "Signaryx.DocuSeal", "PdfSharp", "SimpleSign")]
        [InlineData("Pdf", "Signaryx.Core", "Signaryx.FileSystem", "Signaryx.DocuSeal")]
        [InlineData("FileSystem", "Signaryx.Core", "Signaryx.Pdf", "Signaryx.DocuSeal")]
        [InlineData("DocuSeal", "Signaryx.Core", "Signaryx.Pdf", "Signaryx.FileSystem")]
        public void ShouldNotUseOtherParts(string part, params string[] forbiddenNamespaces)
        {
            // given
            string[] files = Directory.GetFiles(
                Path.Combine(FindRepositoryPath(), "Signaryx", part),
                searchPattern: "*.cs",
                SearchOption.AllDirectories);

            // when
            IEnumerable<string> actualViolations = files.SelectMany(file =>
                File.ReadLines(file)
                    .Where(line => forbiddenNamespaces.Any(forbiddenNamespace => Uses(line, forbiddenNamespace)))
                        .Select(line => $"{Path.GetFileName(file)}: {line.Trim()}"));

            // then
            files.Should().NotBeEmpty();
            actualViolations.Should().BeEmpty();
        }

        private static bool Uses(string line, string forbiddenNamespace) =>
            line.TrimStart().StartsWith("//") is false
                && (line.Contains($"{forbiddenNamespace}.") || line.Contains($"using {forbiddenNamespace};"));

        private static string FindRepositoryPath()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);

            while (File.Exists(Path.Combine(directory.FullName, "Signaryx.slnx")) is false)
            {
                directory = directory.Parent;
            }

            return directory.FullName;
        }
    }
}
