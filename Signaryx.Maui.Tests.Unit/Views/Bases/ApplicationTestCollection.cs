// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Maui.Tests.Unit.Views.Bases
{
    /// <summary>
    /// For tests that create an application. MAUI keeps one for the whole process, and every signing screen uses it, so
    /// these tests run alone, after all others.
    /// </summary>
    [CollectionDefinition(nameof(ApplicationTestCollection), DisableParallelization = true)]
    public class ApplicationTestCollection
    {
    }
}
