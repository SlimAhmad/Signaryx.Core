// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Codes.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;
using Signaryx.Core.Services.Foundations.Codes;
using Signaryx.Core.Services.Foundations.SigningCodeMessages;
using Signaryx.Core.Services.Foundations.SigningCodes;
using Signaryx.Core.Services.Orchestrations.SigningCodes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningCodes
{
    public partial class SigningCodeOrchestrationServiceTests
    {
        private readonly Mock<ISigningCodeService> signingCodeServiceMock;
        private readonly Mock<ICodeService> codeServiceMock;
        private readonly Mock<ISigningCodeMessageService> signingCodeMessageServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningCodeOrchestrationService signingCodeOrchestrationService;

        public SigningCodeOrchestrationServiceTests()
        {
            this.signingCodeServiceMock = new Mock<ISigningCodeService>();
            this.codeServiceMock = new Mock<ICodeService>();
            this.signingCodeMessageServiceMock = new Mock<ISigningCodeMessageService>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingCodeOrchestrationService = new SigningCodeOrchestrationService(
                signingCodeService: this.signingCodeServiceMock.Object,
                codeService: this.codeServiceMock.Object,
                signingCodeMessageService: this.signingCodeMessageServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signingCodeServiceMock.VerifyNoOtherCalls();
            this.codeServiceMock.VerifyNoOtherCalls();
            this.signingCodeMessageServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Expression<Func<SigningCode, bool>> SameSigningCodeAs(SigningCode expectedSigningCode)
        {
            return actualSigningCode =>
                actualSigningCode.Id != Guid.Empty
                    && CreateCompareLogic().Compare(expectedSigningCode, actualSigningCode).AreEqual;
        }

        // The service makes a new id for every code.
        private static CompareLogic CreateCompareLogic() =>
            new CompareLogic(new ComparisonConfig { MembersToIgnore = [nameof(SigningCode.Id)] });

        private static Expression<Func<SigningCodeMessage, bool>> SameMessageAs(SigningCodeMessage expectedMessage) =>
            actualMessage => new CompareLogic().Compare(expectedMessage, actualMessage).AreEqual;

        private static Participant CreateRandomParticipant() =>
            CreateParticipantFiller().Create();

        private static Filler<Participant> CreateParticipantFiller()
        {
            var filler = new Filler<Participant>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().IgnoreIt();

            return filler;
        }

        private static SigningCode CreateSigningCode(DateTimeOffset createdDate)
        {
            return new SigningCode
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                SigningSessionId = Guid.NewGuid(),
                ParticipantId = Guid.NewGuid(),
                Hash = GetRandomString(),
                FailedAttempts = 0,
                Status = SigningCodeStatus.Pending,
                AttemptedDate = null,
                ExpirationDate = createdDate.AddMinutes(10),
                CreatedDate = createdDate
            };
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningCodeValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new CodeValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeMessageValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeMessageDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningCodeDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeServiceException(
                    message: GetRandomString(),
                    innerException),

                new CodeServiceException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeMessageDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeMessageServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
