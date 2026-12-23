// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Samples.Blazor.Models.Messages;

namespace Signaryx.Samples.Blazor.Brokers.Messages
{
    public interface IMessageBroker
    {
        ValueTask<List<Message>> SelectAllMessagesAsync(CancellationToken cancellationToken = default);
    }
}
