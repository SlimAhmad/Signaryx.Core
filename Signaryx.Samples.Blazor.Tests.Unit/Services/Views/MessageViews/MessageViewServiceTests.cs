// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Samples.Blazor.Brokers.Messages;
using Signaryx.Samples.Blazor.Models.Messages;
using Signaryx.Samples.Blazor.Services.Views.MessageViews;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.MessageViews
{
    public class MessageViewServiceTests
    {
        private readonly Mock<IMessageBroker> messageBrokerMock = new Mock<IMessageBroker>();

        [Fact]
        public async Task ShouldRetrieveNewestMessagesOfOnePersonFirstAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var messageViewService = new MessageViewService(this.messageBrokerMock.Object);
            var oldMessage = new Message { Email = "ada@acme.example", SentDate = DateTimeOffset.UnixEpoch };
            var newMessage = new Message { Email = "ada@acme.example", SentDate = DateTimeOffset.UtcNow };
            var otherMessage = new Message { Email = "tunde@mail.example", SentDate = DateTimeOffset.MaxValue };

            this.messageBrokerMock.Setup(broker =>
                broker.SelectAllMessagesAsync(cancellationToken))
                    .ReturnsAsync([oldMessage, newMessage, otherMessage]);

            // when
            List<Message> actualMessages =
                await messageViewService.RetrieveMessagesAsync(oldMessage.Email, cancellationToken);

            List<Message> allMessages =
                await messageViewService.RetrieveMessagesAsync(email: null, cancellationToken);

            // then
            actualMessages.Should().Equal(newMessage, oldMessage);
            allMessages.Should().Equal(otherMessage, newMessage, oldMessage);
        }
    }
}
