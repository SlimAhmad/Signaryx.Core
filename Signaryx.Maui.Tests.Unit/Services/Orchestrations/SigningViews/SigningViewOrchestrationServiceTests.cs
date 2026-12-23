// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using Moq;
using Signaryx.Maui.Brokers.Loggings;
using Signaryx.Maui.Models.Services.Foundations.Signings;
using Signaryx.Maui.Services.Foundations.DocumentPages;
using Signaryx.Maui.Services.Foundations.Signings;
using Signaryx.Maui.Services.Orchestrations.SigningViews;

namespace Signaryx.Maui.Tests.Unit.Services.Orchestrations.SigningViews
{
    public partial class SigningViewOrchestrationServiceTests
    {
        private readonly Mock<ISigningService> signingServiceMock = new();
        private readonly Mock<IDocumentPageService> documentPageServiceMock = new();
        private readonly Mock<ILoggingBroker> loggingBrokerMock = new();
        private readonly ISigningViewOrchestrationService signingViewOrchestrationService;

        public SigningViewOrchestrationServiceTests()
        {
            this.signingViewOrchestrationService = new SigningViewOrchestrationService(
                signingService: this.signingServiceMock.Object,
                documentPageService: this.documentPageServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        private static string CreateRandomString() =>
            Guid.NewGuid().ToString();

        private static Signing CreateRandomSigning()
        {
            return new Signing
            {
                DocumentName = CreateRandomString(),
                Status = SigningStatus.InProgress,
                ExpirationDate = DateTimeOffset.UtcNow,
                SignerName = CreateRandomString(),
                IsTurn = true,

                Fields =
                [
                    new SigningField { PageNumber = 2, Left = 0.1, Top = 0.2, Width = 0.3, Height = 0.4 }
                ]
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.signingServiceMock.VerifyNoOtherCalls();
            this.documentPageServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
