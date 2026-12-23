// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using Signaryx.Core.Models.Clients.SigningCodes.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Samples.Blazor.Brokers.Loggings;
using Signaryx.Samples.Blazor.Brokers.Signaryxs;
using Signaryx.Samples.Blazor.Models.Views.SigningViews;
using Signaryx.Samples.Blazor.Services.Views.SigningViews;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.SigningViews
{
    public partial class SigningViewServiceTests
    {
        private readonly Mock<ISignaryxBroker> signaryxBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningViewService signingViewService;

        public SigningViewServiceTests()
        {
            this.signaryxBrokerMock = new Mock<ISignaryxBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingViewService = new SigningViewService(
                signaryxBroker: this.signaryxBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionClientValidationException(GetRandomString(), innerException),
                new SigningCodeClientValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionClientDependencyException(GetRandomString(), innerException),
                new SigningSessionClientServiceException(GetRandomString(), innerException),
                new SigningCodeClientDependencyException(GetRandomString(), innerException),
                new SigningCodeClientServiceException(GetRandomString(), innerException)
            };
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static SigningView CreateSigningView()
        {
            return new SigningView
            {
                AgreementId = Guid.NewGuid(),
                SignerId = Guid.NewGuid(),
                SignerEmail = GetRandomString(),
                SignatureImage = Guid.NewGuid().ToByteArray(),
                Code = GetRandomString(),
                DeclineReason = GetRandomString()
            };
        }
    }
}
