// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using Signaryx.Blazor.Brokers.DateTimes;
using Signaryx.Blazor.Brokers.Identifiers;
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Models.Views.AgreementViews;
using Signaryx.Blazor.Services.Views.AgreementViews;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.AgreementViews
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

        private static AgreementView CreateAgreementView(string providerName = null)
        {
            return new AgreementView
            {
                TenantId = Guid.NewGuid(),
                SenderId = GetRandomString(),
                DocumentName = GetRandomString(),
                Content = Guid.NewGuid().ToByteArray(),
                ProviderName = providerName,
                DaysToSign = 5,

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
