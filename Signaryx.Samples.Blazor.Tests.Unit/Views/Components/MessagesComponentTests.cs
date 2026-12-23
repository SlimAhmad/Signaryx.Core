// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Samples.Blazor.Models.Messages;
using Signaryx.Samples.Blazor.Services.Views.MessageViews;
using Signaryx.Samples.Blazor.Views.Components;

namespace Signaryx.Samples.Blazor.Tests.Unit.Views.Components
{
    public class MessagesComponentTests : ComponentTests
    {
        private readonly Mock<IMessageViewService> messageViewServiceMock = new Mock<IMessageViewService>();

        public MessagesComponentTests() =>
            Services.AddSingleton(this.messageViewServiceMock.Object);

        [Fact]
        public void ShouldRenderMessagesOfOnePerson()
        {
            // given
            var message = new Message
            {
                Email = "ada@acme.example",
                Subject = "Your signing code"
            };

            this.messageViewServiceMock.Setup(service =>
                service.RetrieveMessagesAsync(message.Email, It.IsAny<CancellationToken>()))
                    .ReturnsAsync([message]);

            // when
            IRenderedComponent<MessagesComponent> component = Render<MessagesComponent>(parameters => parameters
                .Add(messages => messages.Email, message.Email));

            // then
            component.FindAll("article").Should().ContainSingle()
                .Which.TextContent.Should().Contain(message.Subject).And.Contain(message.Email);
        }
    }
}
