// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Signaryx.Core.Tests.Unit.Architectures;

namespace Signaryx.Blazor.Tests.Unit.Architectures
{
    public class ServiceRulesTests
    {
        private static readonly Assembly blazorAssembly = Assembly.Load("Signaryx.Blazor");

        [Fact]
        public void ShouldUseOnlyBrokersInViewServices()
        {
            // given
            IEnumerable<Type> viewServices = ServiceRules.FindServices(blazorAssembly);

            // when
            Type[] dependencies = viewServices.SelectMany(service => service.GetConstructors())
                .SelectMany(constructor => constructor.GetParameters())
                    .Select(parameter => parameter.ParameterType)
                        .ToArray();

            // then
            dependencies.Should().NotBeEmpty();
            dependencies.Should().OnlyContain(dependency => dependency.Namespace.Contains(".Brokers."));
        }

        [Fact]
        public void ShouldAcceptCancellationTokensInBlazorContracts()
        {
            // given
            IEnumerable<Type> blazorContracts = ServiceRules.FindContracts(blazorAssembly);

            // when
            IEnumerable<string> actualViolations =
                blazorContracts.SelectMany(ServiceRules.FindCancellationViolations);

            // then
            blazorContracts.Should().NotBeEmpty();
            actualViolations.Should().BeEmpty();
        }

        [Fact]
        public void ShouldInjectOneViewServiceIntoEachComponent()
        {
            // given
            IEnumerable<Type> components = blazorAssembly.GetTypes().Where(type =>
                type.Namespace == "Signaryx.Blazor.Views.Components"
                    && type.Name.EndsWith("Component")
                    && type.IsAbstract is false);

            // when
            IEnumerable<int> injectionCounts = components.Select(CountInjections);

            // then
            components.Should().HaveCount(6);
            injectionCounts.Should().OnlyContain(count => count == 1);
        }

        private static int CountInjections(Type component)
        {
            return component.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Count(property => property.IsDefined(typeof(InjectAttribute)));
        }
    }
}
