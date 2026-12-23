// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.SigningProviders;
using Signaryx.Core.Services.Foundations.SigningRequests;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        private readonly Mock<ISigningProviderBroker> signingProviderBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningRequestService signingRequestService;

        public SigningRequestServiceTests()
        {
            this.signingProviderBrokerMock = new Mock<ISigningProviderBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingRequestService = new SigningRequestService(
                signingProviderBroker: this.signingProviderBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signingProviderBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SigningRequest CreateRandomSigningRequest()
        {
            return new SigningRequest
            {
                TenantId = Guid.NewGuid(),
                SigningSessionId = Guid.NewGuid(),
                DocumentName = GetRandomString(),
                Signers = [CreateRandomSigner()]
            };
        }

        private static SigningRequestSigner CreateRandomSigner()
        {
            return new SigningRequestSigner
            {
                ParticipantId = Guid.NewGuid(),
                Name = GetRandomString(),
                Email = GetRandomString(),
                SigningOrder = 1,
                Fields = [new SigningRequestField { PageNumber = 1, Width = 0.3, Height = 0.1 }]
            };
        }
    }
}
