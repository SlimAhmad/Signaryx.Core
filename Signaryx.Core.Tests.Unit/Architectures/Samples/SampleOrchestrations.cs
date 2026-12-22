// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Tests.Unit.Architectures.Samples.Brokers.Loggings;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Foundations.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Processings.Samples;

namespace Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Orchestrations.Samples
{
    internal interface IFirstOrchestrationService { }

    internal interface ISecondOrchestrationService { }

    internal interface IThirdOrchestrationService { }

    internal class ValidFoundationOrchestrationService
    {
        public ValidFoundationOrchestrationService(IFirstService firstService, ISecondService secondService, IThirdService thirdService, ILoggingBroker loggingBroker) { }
    }

    internal class ValidProcessingOrchestrationService
    {
        public ValidProcessingOrchestrationService(IFirstProcessingService firstProcessingService, ISecondProcessingService secondProcessingService) { }
    }

    internal class SingleOrchestrationService
    {
        public SingleOrchestrationService(IFirstService firstService) { }
    }

    internal class FourOrchestrationService
    {
        public FourOrchestrationService(IFirstService firstService, ISecondService secondService, IThirdService thirdService, IFourthService fourthService) { }
    }

    internal class MixedOrchestrationService
    {
        public MixedOrchestrationService(IFirstService firstService, ISecondProcessingService secondProcessingService) { }
    }
}
