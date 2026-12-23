// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Samples.Blazor.Models.Messages;

namespace Signaryx.Samples.Blazor.Services.Views.MessageViews
{
    public interface IMessageViewService
    {
        /// <summary>Newest first. Without an email address, everyone's messages.</summary>
        ValueTask<List<Message>> RetrieveMessagesAsync(
            string email,
            CancellationToken cancellationToken = default);
    }
}
