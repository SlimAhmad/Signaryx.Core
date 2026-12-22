// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Tests.Unit.Architectures.Samples.Brokers.Loggings;
using Signaryx.Core.Tests.Unit.Architectures.Samples.Brokers.Samples;

namespace Signaryx.Core.Tests.Unit.Architectures.Samples.Services.Foundations.Samples
{
    internal interface IFirstService { }

    internal interface ISecondService { }

    internal interface IThirdService { }

    internal interface IFourthService { }

    internal class ValidService
    {
        public ValidService(ISampleBroker sampleBroker, ILoggingBroker loggingBroker) { }
    }

    internal class TwoBrokerService
    {
        public TwoBrokerService(ISampleBroker sampleBroker, IOtherBroker otherBroker) { }
    }

    internal class NoBrokerService
    {
        public NoBrokerService(ILoggingBroker loggingBroker) { }
    }

    internal class SameLevelService
    {
        public SameLevelService(IFirstService firstService) { }
    }
}
