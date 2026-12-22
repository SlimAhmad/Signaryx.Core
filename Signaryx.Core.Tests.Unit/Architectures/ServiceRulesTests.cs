// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FluentAssertions;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Brokers.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Coordinations.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Foundations.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Managements.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Orchestrations.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Processings.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.UberManagements.Samples;

namespace Signaryx.Core.Tests.Unit.Architectures
{
    public class ServiceRulesTests
    {
        private static readonly Assembly coreAssembly = Assembly.Load("Signaryx.Core");

        [Fact]
        public void ShouldFollowDependencyRulesInCoreServices()
        {
            // given
            IEnumerable<Type> coreServices = ServiceRules.FindServices(coreAssembly);

            // when
            IEnumerable<string> actualViolations =
                coreServices.SelectMany(ServiceRules.FindDependencyViolations);

            // then
            actualViolations.Should().BeEmpty();
        }

        [Fact]
        public void ShouldAcceptCancellationTokensInCoreContracts()
        {
            // given
            IEnumerable<Type> coreContracts = ServiceRules.FindContracts(coreAssembly);

            // when
            IEnumerable<string> actualViolations =
                coreContracts.SelectMany(ServiceRules.FindCancellationViolations);

            // then
            actualViolations.Should().BeEmpty();
        }

        [Theory]
        [InlineData(typeof(ValidService))]
        [InlineData(typeof(ValidProcessingService))]
        [InlineData(typeof(ValidFoundationOrchestrationService))]
        [InlineData(typeof(ValidProcessingOrchestrationService))]
        [InlineData(typeof(ValidCoordinationService))]
        [InlineData(typeof(ValidManagementService))]
        [InlineData(typeof(ValidUberManagementService))]
        public void ShouldFindNoViolationsIfServiceFollowsTheHierarchy(Type validService)
        {
            // given . when
            IReadOnlyList<string> actualViolations =
                ServiceRules.FindDependencyViolations(validService);

            // then
            actualViolations.Should().BeEmpty();
        }

        [Theory]
        [InlineData(typeof(TwoBrokerService))]
        [InlineData(typeof(NoBrokerService))]
        [InlineData(typeof(SameLevelService))]
        [InlineData(typeof(TwoFoundationProcessingService))]
        [InlineData(typeof(BrokerProcessingService))]
        [InlineData(typeof(SingleOrchestrationService))]
        [InlineData(typeof(FourOrchestrationService))]
        [InlineData(typeof(MixedOrchestrationService))]
        [InlineData(typeof(SkippingCoordinationService))]
        [InlineData(typeof(SkippingManagementService))]
        [InlineData(typeof(SkippingUberManagementService))]
        public void ShouldFindViolationsIfServiceBreaksTheHierarchy(Type invalidService)
        {
            // given . when
            IReadOnlyList<string> actualViolations =
                ServiceRules.FindDependencyViolations(invalidService);

            // then
            actualViolations.Should().NotBeEmpty();
        }

        [Fact]
        public void ShouldFindEverySampleServiceAndContract()
        {
            // given
            Assembly testAssembly = typeof(ServiceRulesTests).Assembly;

            // when
            IEnumerable<Type> actualServices = ServiceRules.FindServices(testAssembly)
                .Where(service => service.Namespace.Contains(".Architectures.Samples."));

            IEnumerable<Type> actualContracts = ServiceRules.FindContracts(testAssembly);

            // then
            actualServices.Should().HaveCount(18);
            actualContracts.Should().Contain(typeof(ISampleBroker));
        }

        [Fact]
        public void ShouldFindViolationIfAsynchronousMethodHasNoCancellationToken()
        {
            // given . when
            IReadOnlyList<string> validContractViolations =
                ServiceRules.FindCancellationViolations(typeof(ISampleBroker));

            IReadOnlyList<string> invalidContractViolations =
                ServiceRules.FindCancellationViolations(typeof(IOtherBroker));

            // then
            validContractViolations.Should().BeEmpty();
            invalidContractViolations.Should().ContainSingle();
        }
    }
}
