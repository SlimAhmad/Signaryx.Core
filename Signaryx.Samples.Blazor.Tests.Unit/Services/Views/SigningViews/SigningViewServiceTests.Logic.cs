// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Tenants;
using Signaryx.Samples.Blazor.Models.Views.SigningViews;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.SigningViews
{
    public partial class SigningViewServiceTests
    {
        [Theory]
        [InlineData(ParticipantStatus.Signed, true)]
        [InlineData(ParticipantStatus.Pending, false)]
        public async Task ShouldSayWhetherItIsTheTurnOfTheSignerAsync(
            ParticipantStatus earlierStatus,
            bool expectedIsTurn)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningView inputSigningView = CreateSigningView();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveParticipantsAsync(
                    SampleTenant.Id, inputSigningView.AgreementId, cancellationToken))
                        .ReturnsAsync(
                        [
                            new Participant { Id = Guid.NewGuid(), SigningOrder = 1, Status = earlierStatus },
                            new Participant { Id = inputSigningView.SignerId, SigningOrder = 2 },
                            new Participant { Id = Guid.NewGuid(), SigningOrder = 3 }
                        ]);

            // when
            bool actualIsTurn =
                await this.signingViewService.IsTurnAsync(inputSigningView, cancellationToken);

            // then
            actualIsTurn.Should().Be(expectedIsTurn);
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSendCodeAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningView inputSigningView = CreateSigningView();
            DateTimeOffset expectedExpirationDate = DateTimeOffset.UtcNow;

            this.signaryxBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(It.Is(IsActionOf(inputSigningView)), cancellationToken))
                    .ReturnsAsync(expectedExpirationDate);

            // when
            DateTimeOffset actualExpirationDate =
                await this.signingViewService.SendCodeAsync(inputSigningView, cancellationToken);

            // then
            actualExpirationDate.Should().Be(expectedExpirationDate);

            this.signaryxBrokerMock.Verify(broker =>
                broker.SendSigningCodeAsync(It.Is(IsActionOf(inputSigningView)), cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldConfirmCodeAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningView inputSigningView = CreateSigningView();
            string expectedCode = inputSigningView.Code;
            inputSigningView.Code = $" {expectedCode} ";

            this.signaryxBrokerMock.Setup(broker =>
                broker.ConfirmSigningCodeAsync(
                    It.Is(IsActionOf(inputSigningView)), expectedCode, cancellationToken))
                        .ReturnsAsync(new Participant());

            // when
            bool isConfirmed =
                await this.signingViewService.ConfirmCodeAsync(inputSigningView, cancellationToken);

            // then
            isConfirmed.Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.ConfirmSigningCodeAsync(
                    It.Is(IsActionOf(inputSigningView)), expectedCode, cancellationToken),
                        Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSignAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningView inputSigningView = CreateSigningView();

            this.signaryxBrokerMock.Setup(broker =>
                broker.SignDocumentAsync(
                    It.Is(IsActionOf(inputSigningView)), inputSigningView.SignatureImage, cancellationToken))
                        .ReturnsAsync(new SigningSession { Status = SigningSessionStatus.Completed });

            // when
            SigningSessionStatus actualStatus =
                await this.signingViewService.SignAsync(inputSigningView, cancellationToken);

            // then
            actualStatus.Should().Be(SigningSessionStatus.Completed);

            this.signaryxBrokerMock.Verify(broker =>
                broker.SignDocumentAsync(
                    It.Is(IsActionOf(inputSigningView)), inputSigningView.SignatureImage, cancellationToken),
                        Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldDeclineAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            SigningView inputSigningView = CreateSigningView();

            this.signaryxBrokerMock.Setup(broker =>
                broker.DeclineDocumentAsync(It.Is(IsActionOf(inputSigningView)), cancellationToken))
                    .ReturnsAsync(new SigningSession { Status = SigningSessionStatus.Declined });

            // when
            SigningSessionStatus actualStatus =
                await this.signingViewService.DeclineAsync(inputSigningView, cancellationToken);

            // then
            actualStatus.Should().Be(SigningSessionStatus.Declined);

            this.signaryxBrokerMock.Verify(broker =>
                broker.DeclineDocumentAsync(It.Is(IsActionOf(inputSigningView)), cancellationToken),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<SigningAction, bool>> IsActionOf(SigningView signingView)
        {
            return signingAction =>
                signingAction.SigningSessionId == signingView.AgreementId
                    && signingAction.ParticipantId == signingView.SignerId
                    && signingAction.ActorId == signingView.SignerEmail
                    && signingAction.Detail == signingView.DeclineReason;
        }
    }
}
