// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Tests.Unit.Architectures.Samples.Brokers.Loggings;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Brokers.Samples;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Foundations.Samples;

namespace Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Processings.Samples
{
    internal interface IFirstProcessingService { }

    internal interface ISecondProcessingService { }

    internal class ValidProcessingService
    {
        public ValidProcessingService(IFirstService firstService, ILoggingBroker loggingBroker) { }
    }

    internal class TwoFoundationProcessingService
    {
        public TwoFoundationProcessingService(IFirstService firstService, ISecondService secondService) { }
    }

    internal class BrokerProcessingService
    {
        public BrokerProcessingService(ISampleBroker sampleBroker) { }
    }
}
