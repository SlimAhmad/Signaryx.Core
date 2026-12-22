// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Coordinations.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Orchestrations.Samples;

namespace Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Managements.Samples
{
    internal interface IFirstManagementService { }

    internal interface ISecondManagementService { }

    internal class ValidManagementService
    {
        public ValidManagementService(IFirstCoordinationService firstCoordinationService, ISecondCoordinationService secondCoordinationService) { }
    }

    internal class SkippingManagementService
    {
        public SkippingManagementService(IFirstOrchestrationService firstOrchestrationService, ISecondOrchestrationService secondOrchestrationService) { }
    }
}
