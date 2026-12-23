// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Signaryx.Core.Services.Coordinations.SigningCodes;
using Signaryx.Core.Services.Orchestrations.SigningCodes;
using Signaryx.Core.Services.Orchestrations.SigningSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCodes
{
    public partial class SigningCodeCoordinationServiceTests
    {
        private readonly Mock<ISigningSessionOrchestrationService> signingSessionOrchestrationServiceMock;
        private readonly Mock<ISigningCodeOrchestrationService> signingCodeOrchestrationServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningCodeCoordinationService signingCodeCoordinationService;

        public SigningCodeCoordinationServiceTests()
        {
            this.signingSessionOrchestrationServiceMock = new Mock<ISigningSessionOrchestrationService>();
            this.signingCodeOrchestrationServiceMock = new Mock<ISigningCodeOrchestrationService>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingCodeCoordinationService = new SigningCodeCoordinationService(
                signingSessionOrchestrationService: this.signingSessionOrchestrationServiceMock.Object,
                signingCodeOrchestrationService: this.signingCodeOrchestrationServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signingSessionOrchestrationServiceMock.VerifyNoOtherCalls();
            this.signingCodeOrchestrationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SigningAction CreateRandomSigningAction() =>
            new Filler<SigningAction>().Create();

        private static Participant CreateRandomParticipant()
        {
            var filler = new Filler<Participant>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().IgnoreIt();

            return filler.Create();
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionOrchestrationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionOrchestrationDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeOrchestrationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeOrchestrationDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionOrchestrationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionOrchestrationServiceException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeOrchestrationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeOrchestrationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
