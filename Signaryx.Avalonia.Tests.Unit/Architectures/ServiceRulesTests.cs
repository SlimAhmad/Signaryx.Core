// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FluentAssertions;
using Signaryx.Core.Tests.Unit.Architectures;

namespace Signaryx.Avalonia.Tests.Unit.Architectures
{
    public class ServiceRulesTests
    {
        private static readonly Assembly avaloniaAssembly = Assembly.Load("Signaryx.Avalonia");

        [Fact]
        public void ShouldFollowDependencyRulesInAvaloniaServices()
        {
            // given
            IEnumerable<Type> avaloniaServices = ServiceRules.FindServices(avaloniaAssembly);

            // when
            IEnumerable<string> actualViolations =
                avaloniaServices.SelectMany(ServiceRules.FindDependencyViolations);

            // then
            actualViolations.Should().BeEmpty();
        }

        [Fact]
        public void ShouldAcceptCancellationTokensInAvaloniaContracts()
        {
            // given
            IEnumerable<Type> avaloniaContracts = ServiceRules.FindContracts(avaloniaAssembly);

            // when
            IEnumerable<string> actualViolations =
                avaloniaContracts.SelectMany(ServiceRules.FindCancellationViolations);

            // then
            actualViolations.Should().BeEmpty();
        }
    }
}
