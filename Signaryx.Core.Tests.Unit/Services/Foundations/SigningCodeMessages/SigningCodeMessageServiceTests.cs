// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.SigningCodeSenders;
using Signaryx.Core.Services.Foundations.SigningCodeMessages;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodeMessages
{
    public partial class SigningCodeMessageServiceTests
    {
        private readonly Mock<ISigningCodeSenderBroker> signingCodeSenderBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningCodeMessageService signingCodeMessageService;

        public SigningCodeMessageServiceTests()
        {
            this.signingCodeSenderBrokerMock = new Mock<ISigningCodeSenderBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingCodeMessageService = new SigningCodeMessageService(
                signingCodeSenderBroker: this.signingCodeSenderBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signingCodeSenderBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SigningCodeMessage CreateRandomSigningCodeMessage() =>
            CreateSigningCodeMessageFiller().Create();

        private static Filler<SigningCodeMessage> CreateSigningCodeMessageFiller()
        {
            var filler = new Filler<SigningCodeMessage>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<Guid>().Use(Guid.NewGuid);

            return filler;
        }
    }
}
