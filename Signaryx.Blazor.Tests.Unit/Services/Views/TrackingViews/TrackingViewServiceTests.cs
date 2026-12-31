// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Services.Views.TrackingViews;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SigningReminders.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.TrackingViews
{
    public partial class TrackingViewServiceTests
    {
        private readonly Mock<ISignaryxBroker> signaryxBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ITrackingViewService trackingViewService;

        public TrackingViewServiceTests()
        {
            this.signaryxBrokerMock = new Mock<ISignaryxBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.trackingViewService = new TrackingViewService(
                signaryxBroker: this.signaryxBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionClientValidationException(GetRandomString(), innerException),
                new SigningReminderClientValidationException(GetRandomString(), innerException),
                new ProviderSigningClientValidationException(GetRandomString(), innerException),
                new DocumentClientValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionClientDependencyException(GetRandomString(), innerException),
                new SigningSessionClientServiceException(GetRandomString(), innerException),
                new SigningReminderClientDependencyException(GetRandomString(), innerException),
                new SigningReminderClientServiceException(GetRandomString(), innerException),
                new ProviderSigningClientDependencyException(GetRandomString(), innerException),
                new ProviderSigningClientServiceException(GetRandomString(), innerException),
                new DocumentClientDependencyException(GetRandomString(), innerException),
                new DocumentClientServiceException(GetRandomString(), innerException)
            };
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static SigningAction CreateSigningAction()
        {
            return new SigningAction
            {
                TenantId = Guid.NewGuid(),
                SigningSessionId = Guid.NewGuid(),
                ParticipantId = Guid.NewGuid(),
                ActorId = GetRandomString(),
                Detail = GetRandomString()
            };
        }

        private static SigningSession CreateSigningSession(
            SigningAction signingAction,
            string providerName = null,
            SigningSessionStatus status = SigningSessionStatus.InProgress)
        {
            return new SigningSession
            {
                Id = signingAction.SigningSessionId,
                TenantId = signingAction.TenantId,
                DocumentId = Guid.NewGuid(),
                Status = status,
                ExpirationDate = DateTimeOffset.UtcNow,
                ProviderName = providerName
            };
        }

        private static Document CreateDocument(SigningSession signingSession)
        {
            return new Document
            {
                Id = signingSession.DocumentId,
                TenantId = signingSession.TenantId,
                Name = GetRandomString()
            };
        }
    }
}
