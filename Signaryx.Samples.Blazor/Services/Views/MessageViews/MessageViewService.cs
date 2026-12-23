// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Samples.Blazor.Brokers.Messages;
using Signaryx.Samples.Blazor.Models.Messages;

namespace Signaryx.Samples.Blazor.Services.Views.MessageViews
{
    public class MessageViewService : IMessageViewService
    {
        private readonly IMessageBroker messageBroker;

        public MessageViewService(IMessageBroker messageBroker) =>
            this.messageBroker = messageBroker;

        public async ValueTask<List<Message>> RetrieveMessagesAsync(
            string email,
            CancellationToken cancellationToken = default)
        {
            List<Message> messages = await this.messageBroker.SelectAllMessagesAsync(cancellationToken);

            return messages.Where(message => email is null || message.Email == email)
                .OrderByDescending(message => message.SentDate)
                    .ToList();
        }
    }
}
