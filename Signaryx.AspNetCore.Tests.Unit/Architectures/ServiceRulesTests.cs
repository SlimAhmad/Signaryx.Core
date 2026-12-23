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

namespace Signaryx.AspNetCore.Tests.Unit.Architectures
{
    public class ServiceRulesTests
    {
        private static readonly Assembly webAssembly = Assembly.Load("Signaryx.AspNetCore");

        [Fact]
        public void ShouldFollowDependencyRulesInWebServices()
        {
            // given
            IEnumerable<Type> webServices = ServiceRules.FindServices(webAssembly);

            // when
            IEnumerable<string> actualViolations =
                webServices.SelectMany(ServiceRules.FindDependencyViolations);

            // then
            actualViolations.Should().BeEmpty();
        }

        [Fact]
        public void ShouldAcceptCancellationTokensInWebContracts()
        {
            // given
            IEnumerable<Type> webContracts = ServiceRules.FindContracts(webAssembly);

            // when
            IEnumerable<string> actualViolations =
                webContracts.SelectMany(ServiceRules.FindCancellationViolations);

            // then
            actualViolations.Should().BeEmpty();
        }
    }
}
