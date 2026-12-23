// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Api.Brokers.DateTimes;
using Signaryx.Samples.Api.Brokers.Identifiers;
using Signaryx.Samples.Api.Brokers.Loggings;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;
using Signaryx.Samples.Api.Services.Foundations.Documents;
using Signaryx.Samples.Api.Services.Foundations.SigningSessions;
using Signaryx.Samples.Api.Services.Orchestrations.Signings;

namespace Signaryx.Samples.Api.Tests.Unit.Services.Orchestrations.Signings
{
    public partial class SigningOrchestrationServiceTests
    {
        private readonly Mock<IDocumentService> documentServiceMock = new();
        private readonly Mock<ISigningSessionService> signingSessionServiceMock = new();
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock = new();
        private readonly Mock<IIdentifierBroker> identifierBrokerMock = new();
        private readonly Mock<ILoggingBroker> loggingBrokerMock = new();
        private readonly ISigningOrchestrationService signingOrchestrationService;

        public SigningOrchestrationServiceTests()
        {
            this.signingOrchestrationService = new SigningOrchestrationService(
                this.documentServiceMock.Object,
                this.signingSessionServiceMock.Object,
                this.dateTimeBrokerMock.Object,
                this.identifierBrokerMock.Object,
                this.loggingBrokerMock.Object);
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        private void VerifyNoOtherCalls()
        {
            this.documentServiceMock.VerifyNoOtherCalls();
            this.signingSessionServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.identifierBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static SigningSubmission CreateSigningSubmission()
        {
            return new SigningSubmission
            {
                TenantId = Guid.NewGuid(),
                ActorId = Guid.NewGuid().ToString(),
                DocumentName = $"{Guid.NewGuid()}.pdf",
                Content = new MemoryStream(),
                Signers =
                [
                    new Signer { Name = "First", Email = "first@example.com", PageNumber = 1, Left = 0.1 },
                    new Signer { Name = "Second", Email = "second@example.com", PageNumber = 2, Left = 0.5 }
                ]
            };
        }

        private static SigningSession CreateSigningSession(SigningSessionStatus status)
        {
            return new SigningSession
            {
                Id = Guid.NewGuid(),
                Status = status,
                ExpirationDate = DateTimeOffset.UtcNow.AddDays(1),
                UpdatedDate = DateTimeOffset.UtcNow
            };
        }

        private static Signing CreateSigning(SigningSession signingSession)
        {
            return new Signing
            {
                Id = signingSession.Id,
                Status = signingSession.Status,
                ExpirationDate = signingSession.ExpirationDate,
                UpdatedDate = signingSession.UpdatedDate
            };
        }
    }
}
