// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Core.Tests.Unit.Architectures
{
    /// <summary>
    /// Checks a service against the dependency hierarchy of The Standard:
    /// Foundations, Processings, Orchestrations, Coordinations, Managements, UberManagements.
    /// Support brokers (logging and date time) are allowed at every layer and are not counted.
    /// </summary>
    internal static class ServiceRules
    {
        private const string Broker = "Brokers";
        private const string Foundation = "Services.Foundations";
        private const string Processing = "Services.Processings";
        private const string Orchestration = "Services.Orchestrations";
        private const string Coordination = "Services.Coordinations";
        private const string Management = "Services.Managements";
        private const string UberManagement = "Services.UberManagements";
        private const string Unknown = "Unknown";

        private static readonly string[] supportBrokers = ["Brokers.Loggings", "Brokers.DateTimes"];

        private static readonly string[] layers =
        [
            Foundation,
            Processing,
            Orchestration,
            Coordination,
            Management,
            UberManagement,
            Broker
        ];

        public static IEnumerable<Type> FindServices(Assembly assembly)
        {
            return assembly.GetTypes().Where(type =>
                type.IsClass
                && type.IsNested is false
                && type.IsAbstract is false
                && IsWithin(type, "Services"));
        }

        public static IEnumerable<Type> FindContracts(Assembly assembly)
        {
            return assembly.GetTypes().Where(type =>
                type.IsInterface
                && (IsWithin(type, "Services") || IsWithin(type, Broker) || IsWithin(type, "Clients"))
                && IsSupportBroker(type) is false);
        }

        public static IReadOnlyList<string> FindDependencyViolations(Type service)
        {
            string layer = GetLayer(service);

            Type[] dependencies = service.GetConstructors()
                .SelectMany(constructor => constructor.GetParameters())
                    .Select(parameter => parameter.ParameterType)
                        .Where(type => IsSupportBroker(type) is false)
                            .ToArray();

            string[] dependencyLayers = dependencies.Select(GetLayer).Distinct().ToArray();

            return layer switch
            {
                Foundation => Check(service, dependencies, dependencyLayers, 1, 1, Broker),
                Processing => Check(service, dependencies, dependencyLayers, 1, 1, Foundation),
                Orchestration => Check(service, dependencies, dependencyLayers, 2, 3, Foundation, Processing),
                Coordination => Check(service, dependencies, dependencyLayers, 2, 3, Orchestration),
                Management => Check(service, dependencies, dependencyLayers, 2, 3, Coordination),
                UberManagement => Check(service, dependencies, dependencyLayers, 2, 3, Management),
                _ => [$"{service.Name} is not in a known service layer."]
            };
        }

        public static IReadOnlyList<string> FindCancellationViolations(Type contract)
        {
            return contract.GetMethods()
                .Where(IsAsynchronous)
                    .Where(method =>
                        method.GetParameters().LastOrDefault()?.ParameterType != typeof(CancellationToken))
                            .Select(method =>
                                $"{contract.Name}.{method.Name} must end with a CancellationToken.")
                                    .ToArray();
        }

        private static string[] Check(
            Type service,
            Type[] dependencies,
            string[] dependencyLayers,
            int minimumCount,
            int maximumCount,
            params string[] allowedLayers)
        {
            var violations = new List<string>();

            if (dependencies.Length < minimumCount || dependencies.Length > maximumCount)
            {
                violations.Add(
                    $"{service.Name} has {dependencies.Length} dependencies, " +
                    $"expected {minimumCount} to {maximumCount}.");
            }

            if (dependencyLayers.Any(dependencyLayer => allowedLayers.Contains(dependencyLayer) is false))
            {
                violations.Add(
                    $"{service.Name} may only depend on {string.Join(" or ", allowedLayers)}, " +
                    $"found {string.Join(", ", dependencyLayers)}.");
            }

            if (dependencyLayers.Length > 1)
            {
                violations.Add($"{service.Name} mixes dependency layers.");
            }

            return violations.ToArray();
        }

        private static bool IsAsynchronous(MethodInfo method)
        {
            Type returnType = method.ReturnType.IsGenericType
                ? method.ReturnType.GetGenericTypeDefinition()
                : method.ReturnType;

            return returnType == typeof(ValueTask)
                || returnType == typeof(ValueTask<>)
                || returnType == typeof(Task)
                || returnType == typeof(Task<>)
                || returnType == typeof(IAsyncEnumerable<>);
        }

        private static string GetLayer(Type type) =>
            layers.FirstOrDefault(layer => IsWithin(type, layer)) ?? Unknown;

        private static bool IsSupportBroker(Type type) =>
            supportBrokers.Any(supportBroker => IsWithin(type, supportBroker));

        private static bool IsWithin(Type type, string segment)
        {
            string typeNamespace = $".{type.Namespace}.";

            return typeNamespace.Contains($".{segment}.")
                && typeNamespace.Contains(".Models.") is false;
        }
    }
}
