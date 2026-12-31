// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;

namespace Signaryx.Core.Tests.Unit.Clients.SigningInvitations
{
    public partial class SigningInvitationsClientTests
    {
        [Fact]
        public async Task ShouldSendDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningInvitation = new SigningInvitation();
            var expectedSigningSession = new SigningSession();

            this.signingInvitationManagementServiceMock.Setup(service =>
                service.SendDocumentAsync(
                    inputSigningInvitation, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingInvitationsClient.SendDocumentAsync(
                    inputSigningInvitation, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.signingInvitationManagementServiceMock.Verify(service =>
                service.SendDocumentAsync(
                    inputSigningInvitation, randomCancellationToken),
                        Times.Once);

            this.signingInvitationManagementServiceMock.VerifyNoOtherCalls();
        }
    }
}
