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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Services.Foundations.SigningSessions;
using Signaryx.Core.Services.Processings.SigningSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SigningSessions
{
    public partial class SigningSessionProcessingServiceTests
    {
        private readonly Mock<ISigningSessionService> signingSessionServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningSessionProcessingService signingSessionProcessingService;

        public SigningSessionProcessingServiceTests()
        {
            this.signingSessionServiceMock = new Mock<ISigningSessionService>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingSessionProcessingService = new SigningSessionProcessingService(
                signingSessionService: this.signingSessionServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signingSessionServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Expression<Func<SigningSession, bool>> SameSigningSessionAs(
            SigningSession expectedSigningSession)
        {
            return actualSigningSession =>
                new CompareLogic().Compare(expectedSigningSession, actualSigningSession).AreEqual;
        }

        private static SigningSession CreateRandomSigningSession(
            SigningSessionStatus status = SigningSessionStatus.Created)
        {
            var filler = new Filler<SigningSession>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().Use(GetRandomDateTimeOffset())
                .OnType<SigningSessionStatus>().Use(status);

            return filler.Create();
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
