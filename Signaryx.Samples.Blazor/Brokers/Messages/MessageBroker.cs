// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Samples.Blazor.Models.Messages;

namespace Signaryx.Samples.Blazor.Brokers.Messages
{
    /// <summary>
    /// Keeps messages in memory so that the sample can show them. A real application emails or texts them to the
    /// signer, and never stores or shows a one-time code.
    /// </summary>
    public class MessageBroker : IMessageBroker, ISigningCodeSender, ISigningReminderSender
    {
        private readonly ConcurrentQueue<Message> messages = new();

        public async ValueTask<List<Message>> SelectAllMessagesAsync(
            CancellationToken cancellationToken = default) =>
            this.messages.ToList();

        public async ValueTask SendSigningCodeAsync(
            SigningCodeMessage signingCodeMessage,
            CancellationToken cancellationToken = default)
        {
            this.messages.Enqueue(new Message
            {
                Email = signingCodeMessage.Email,
                Subject = "Your signing code",
                Body = $"{signingCodeMessage.Name}, your code is {signingCodeMessage.Code}. It works for 10 minutes.",
                SentDate = DateTimeOffset.UtcNow
            });
        }

        public async ValueTask SendSigningReminderAsync(
            SigningReminder signingReminder,
            CancellationToken cancellationToken = default)
        {
            this.messages.Enqueue(new Message
            {
                Email = signingReminder.Email,
                Subject = "A document is waiting for you",
                Body = $"{signingReminder.Name}, please sign before {signingReminder.ExpirationDate:d MMMM yyyy}.",
                SentDate = DateTimeOffset.UtcNow
            });
        }
    }
}
