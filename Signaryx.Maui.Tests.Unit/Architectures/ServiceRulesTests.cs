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

namespace Signaryx.Maui.Tests.Unit.Architectures
{
    public class ServiceRulesTests
    {
        private static readonly Assembly mauiAssembly = Assembly.Load("Signaryx.Maui");

        [Fact]
        public void ShouldFollowDependencyRulesInMauiServices()
        {
            // given
            IEnumerable<Type> mauiServices = ServiceRules.FindServices(mauiAssembly);

            // when
            IEnumerable<string> actualViolations =
                mauiServices.SelectMany(ServiceRules.FindDependencyViolations);

            // then
            actualViolations.Should().BeEmpty();
        }

        [Fact]
        public void ShouldAcceptCancellationTokensInMauiContracts()
        {
            // given
            IEnumerable<Type> mauiContracts = ServiceRules.FindContracts(mauiAssembly);

            // when
            IEnumerable<string> actualViolations =
                mauiContracts.SelectMany(ServiceRules.FindCancellationViolations);

            // then
            actualViolations.Should().BeEmpty();
        }
    }
}
