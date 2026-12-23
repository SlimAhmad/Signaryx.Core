// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Brokers.DateTimes;
using Signaryx.Samples.Blazor.Brokers.Identifiers;
using Signaryx.Samples.Blazor.Brokers.Loggings;
using Signaryx.Samples.Blazor.Brokers.Signaryxs;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Services.Views.AgreementViews;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.AgreementViews
{
    public partial class AgreementViewServiceTests
    {
        private readonly Mock<ISignaryxBroker> signaryxBrokerMock;
        private readonly Mock<IIdentifierBroker> identifierBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IAgreementViewService agreementViewService;

        public AgreementViewServiceTests()
        {
            this.signaryxBrokerMock = new Mock<ISignaryxBroker>();
            this.identifierBrokerMock = new Mock<IIdentifierBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.agreementViewService = new AgreementViewService(
                signaryxBroker: this.signaryxBrokerMock.Object,
                identifierBroker: this.identifierBrokerMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new DocumentClientValidationException(GetRandomString(), innerException),
                new SigningSessionClientValidationException(GetRandomString(), innerException),
                new ProviderSigningClientValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new DocumentClientDependencyException(GetRandomString(), innerException),
                new DocumentClientServiceException(GetRandomString(), innerException),
                new SigningSessionClientDependencyException(GetRandomString(), innerException),
                new SigningSessionClientServiceException(GetRandomString(), innerException),
                new ProviderSigningClientDependencyException(GetRandomString(), innerException),
                new ProviderSigningClientServiceException(GetRandomString(), innerException)
            };
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static AgreementView CreateAgreementView(
            string providerName = null,
            SigningSessionStatus status = SigningSessionStatus.Created)
        {
            return new AgreementView
            {
                Id = Guid.NewGuid(),
                DocumentName = GetRandomString(),
                Content = Guid.NewGuid().ToByteArray(),
                ProviderName = providerName,
                Status = status,

                Signers = Enumerable.Range(start: 1, count: 2).Select(order =>
                    new SignerView
                    {
                        Id = Guid.NewGuid(),
                        Name = GetRandomString(),
                        Email = GetRandomString(),
                        Role = GetRandomString(),
                        SigningOrder = order,
                        RequiresCode = order == 2,
                        PageNumber = order,
                        Left = 0.1,
                        Top = 0.2,
                        Width = 0.3,
                        Height = 0.06
                    }).ToList()
            };
        }
    }
}
