// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;

namespace Signaryx.Core.Tests.Unit.Clients.ApprovedSignings
{
    public partial class ApprovedSigningsClientTests
    {
        [Fact]
        public async Task ShouldApproveAndSendDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputApprovedSigning = new ApprovedSigning();
            var expectedSigningSession = new SigningSession();

            this.approvedSigningManagementServiceMock.Setup(service =>
                service.ApproveAndSendDocumentAsync(
                    inputApprovedSigning, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.approvedSigningsClient.ApproveAndSendDocumentAsync(
                    inputApprovedSigning, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.approvedSigningManagementServiceMock.Verify(service =>
                service.ApproveAndSendDocumentAsync(
                    inputApprovedSigning, randomCancellationToken),
                        Times.Once);

            this.approvedSigningManagementServiceMock.VerifyNoOtherCalls();
        }
    }
}
