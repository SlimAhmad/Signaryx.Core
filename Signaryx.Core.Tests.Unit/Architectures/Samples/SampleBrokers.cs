// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Core.Tests.Unit.Architectures.Samples.Brokers.Samples
{
    internal interface ISampleBroker
    {
        ValueTask InsertAsync(CancellationToken cancellationToken = default);
    }

    internal interface IOtherBroker
    {
        ValueTask InsertAsync();
    }
}

namespace Signaryx.Core.Tests.Unit.Architectures.Samples.Brokers.Loggings
{
    internal interface ILoggingBroker { }
}
