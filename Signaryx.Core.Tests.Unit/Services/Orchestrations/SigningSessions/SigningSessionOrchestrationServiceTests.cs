// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions;
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;
using Signaryx.Core.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Processings.AuditEvents;
using Signaryx.Core.Services.Processings.Participants;
using Signaryx.Core.Services.Processings.SigningSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        private readonly Mock<ISigningSessionProcessingService> signingSessionProcessingServiceMock;
        private readonly Mock<IParticipantProcessingService> participantProcessingServiceMock;
        private readonly Mock<IAuditEventProcessingService> auditEventProcessingServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningSessionOrchestrationService signingSessionOrchestrationService;

        public SigningSessionOrchestrationServiceTests()
        {
            this.signingSessionProcessingServiceMock = new Mock<ISigningSessionProcessingService>(MockBehavior.Strict);
            this.participantProcessingServiceMock = new Mock<IParticipantProcessingService>(MockBehavior.Strict);
            this.auditEventProcessingServiceMock = new Mock<IAuditEventProcessingService>(MockBehavior.Strict);
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingSessionOrchestrationService = new SigningSessionOrchestrationService(
                signingSessionProcessingService: this.signingSessionProcessingServiceMock.Object,
                participantProcessingService: this.participantProcessingServiceMock.Object,
                auditEventProcessingService: this.auditEventProcessingServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signingSessionProcessingServiceMock.VerifyNoOtherCalls();
            this.participantProcessingServiceMock.VerifyNoOtherCalls();
            this.auditEventProcessingServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Expression<Func<AuditEvent, bool>> SameAuditEventAs(AuditEvent expectedAuditEvent) =>
            actualAuditEvent => new CompareLogic().Compare(expectedAuditEvent, actualAuditEvent).AreEqual;

        private static SigningSession CreateRandomSigningSession(
            SigningSessionStatus status = SigningSessionStatus.Created)
        {
            var filler = new Filler<SigningSession>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().IgnoreIt()
                .OnType<SigningSessionStatus>().Use(status)
                .OnProperty(signingSession => signingSession.ProviderName).IgnoreIt();

            return filler.Create();
        }

        private static List<Participant> CreateRandomParticipants(SigningSession signingSession)
        {
            var filler = new Filler<Participant>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().IgnoreIt()
                .OnProperty(participant => participant.TenantId).Use(signingSession.TenantId)
                .OnProperty(participant => participant.SigningSessionId).Use(signingSession.Id);

            return filler.Create(count: 2).ToList();
        }

        public static TheoryData<List<Participant>, string> InvalidParticipants()
        {
            return new TheoryData<List<Participant>, string>
            {
                { [], "At least one is required" },
                { [new Participant { TenantId = Guid.NewGuid() }], "Must belong to the same tenant" }
            };
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionProcessingValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionProcessingDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new ParticipantProcessingValidationException(
                    message: GetRandomString(),
                    innerException),

                new ParticipantProcessingDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new AuditEventProcessingValidationException(
                    message: GetRandomString(),
                    innerException),

                new AuditEventProcessingDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionProcessingDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionProcessingServiceException(
                    message: GetRandomString(),
                    innerException),

                new ParticipantProcessingDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ParticipantProcessingServiceException(
                    message: GetRandomString(),
                    innerException),

                new AuditEventProcessingDependencyException(
                    message: GetRandomString(),
                    innerException),

                new AuditEventProcessingServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        private static SigningAction CreateRandomSigningAction(SigningSession signingSession)
        {
            return new SigningAction
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = Guid.NewGuid(),
                ActorId = GetRandomString(),
                Detail = GetRandomString(),
                IpAddress = GetRandomString(),
                UserAgent = GetRandomString()
            };
        }

        private static AuditEvent CreateAuditEvent(
            SigningSession signingSession,
            SigningAction signingAction,
            AuditEventType type,
            Guid? participantId = null)
        {
            return new AuditEvent
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = participantId,
                Type = type,
                ActorId = signingAction.ActorId,
                Detail = signingAction.Detail,
                IpAddress = signingAction.IpAddress,
                UserAgent = signingAction.UserAgent,
                DocumentHash = signingSession.DocumentHash
            };
        }
    }
}
