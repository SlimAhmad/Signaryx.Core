// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;
using Signaryx.Core.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Processings.SignatureIdentities;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SignatureIdentities
{
    public partial class SignatureIdentityProcessingServiceTests
    {
        private readonly Mock<ISignatureIdentityService> signatureIdentityServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISignatureIdentityProcessingService signatureIdentityProcessingService;

        public SignatureIdentityProcessingServiceTests()
        {
            this.signatureIdentityServiceMock = new Mock<ISignatureIdentityService>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signatureIdentityProcessingService = new SignatureIdentityProcessingService(
                signatureIdentityService: this.signatureIdentityServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signatureIdentityServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<SignatureIdentity, bool>> SameSignatureIdentityAs(
            SignatureIdentity expectedSignatureIdentity)
        {
            return actualSignatureIdentity =>
                new CompareLogic().Compare(expectedSignatureIdentity, actualSignatureIdentity).AreEqual;
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SignatureIdentity CreateRandomSignatureIdentity(DateTimeOffset? revokedDate)
        {
            var filler = new Filler<SignatureIdentity>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().Use(revokedDate);

            return filler.Create();
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignatureIdentityValidationException(
                    message: GetRandomString(),
                    innerException),

                new SignatureIdentityDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignatureIdentityDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SignatureIdentityServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
