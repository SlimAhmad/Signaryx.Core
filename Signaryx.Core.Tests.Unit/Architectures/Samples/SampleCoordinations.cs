// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Foundations.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Orchestrations.Samples;

namespace Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Coordinations.Samples
{
    internal interface IFirstCoordinationService { }

    internal interface ISecondCoordinationService { }

    internal class ValidCoordinationService
    {
        public ValidCoordinationService(IFirstOrchestrationService firstOrchestrationService, ISecondOrchestrationService secondOrchestrationService, IThirdOrchestrationService thirdOrchestrationService) { }
    }

    internal class SkippingCoordinationService
    {
        public SkippingCoordinationService(IFirstService firstService, ISecondService secondService) { }
    }
}
