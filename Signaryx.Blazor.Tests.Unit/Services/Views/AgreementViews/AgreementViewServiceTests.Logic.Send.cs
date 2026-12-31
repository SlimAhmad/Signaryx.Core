// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.AgreementViews;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.AgreementViews
{
    public partial class AgreementViewServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("DocuSeal")]
        public async Task ShouldSendAgreementViewAsync(string providerName)
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            AgreementView inputAgreementView = CreateAgreementView(providerName);
            DateTimeOffset now = DateTimeOffset.UtcNow;
            string documentHash = GetRandomString();
            SigningSession createdSession = null;
            List<Participant> createdParticipants = null;
            List<SignatureField> createdFields = null;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(now);

            this.identifierBrokerMock.Setup(broker =>
                broker.GetIdentifierAsync(It.IsAny<CancellationToken>()))
                    .Returns(() => ValueTask.FromResult(Guid.NewGuid()));

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddDocumentAsync(It.IsAny<Document>(), It.IsAny<Stream>(), cancellationToken))
                    .Returns((Document document, Stream _, CancellationToken _) =>
                    {
                        document.Hash = documentHash;

                        return ValueTask.FromResult(document);
                    });

            this.signaryxBrokerMock.Setup(broker =>
                broker.CreateSigningSessionAsync(
                    It.IsAny<SigningSession>(),
                    It.IsAny<List<Participant>>(),
                    It.IsAny<List<SignatureField>>(),
                    cancellationToken))
                        .Returns((
                            SigningSession signingSession,
                            List<Participant> participants,
                            List<SignatureField> signatureFields,
                            CancellationToken _) =>
                        {
                            createdSession = signingSession;
                            createdParticipants = participants;
                            createdFields = signatureFields;

                            return ValueTask.FromResult(signingSession);
                        });

            this.signaryxBrokerMock.Setup(broker =>
                broker.StartSigningSessionAsync(It.IsAny<SigningAction>(), cancellationToken))
                    .Returns(() => ValueTask.FromResult(OpenSession(createdSession)));

            this.signaryxBrokerMock.Setup(broker =>
                broker.SendProviderSigningSessionAsync(It.IsAny<SigningAction>(), cancellationToken))
                    .Returns(() => ValueTask.FromResult(OpenSession(createdSession)));

            // when
            AgreementView actualAgreementView =
                await this.agreementViewService.SendAgreementViewAsync(inputAgreementView, cancellationToken);

            // then
            actualAgreementView.Id.Should().Be(createdSession.Id);
            actualAgreementView.Status.Should().Be(SigningSessionStatus.InProgress);
            actualAgreementView.ExpirationDate.Should().Be(now.AddDays(inputAgreementView.DaysToSign));
            createdSession.TenantId.Should().Be(inputAgreementView.TenantId);
            createdSession.CreatedBy.Should().Be(inputAgreementView.SenderId);
            createdSession.DocumentHash.Should().Be(documentHash);
            createdSession.ProviderName.Should().Be(providerName);

            createdParticipants.Should().BeEquivalentTo(
                inputAgreementView.Signers,
                options => options.ExcludingMissingMembers());

            createdFields.Should().BeEquivalentTo(
                inputAgreementView.Signers.Select(signer => new
                {
                    ParticipantId = signer.Id,
                    signer.PageNumber,
                    signer.Left,
                    signer.Top,
                    signer.Width,
                    signer.Height
                }));

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.StartSigningSessionAsync(It.IsAny<SigningAction>(), cancellationToken),
                    providerName is null ? Times.Once : Times.Never);

            this.signaryxBrokerMock.Verify(broker =>
                broker.SendProviderSigningSessionAsync(It.IsAny<SigningAction>(), cancellationToken),
                    providerName is null ? Times.Never : Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static SigningSession OpenSession(SigningSession signingSession)
        {
            return new SigningSession
            {
                Id = signingSession.Id,
                Status = SigningSessionStatus.InProgress
            };
        }
    }
}
