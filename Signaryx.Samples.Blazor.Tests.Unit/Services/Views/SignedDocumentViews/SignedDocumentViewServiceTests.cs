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
using Signaryx.Core.Models.Clients.SignedDocuments.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Brokers.Loggings;
using Signaryx.Samples.Blazor.Brokers.Signaryxs;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Services.Views.SignedDocumentViews;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.SignedDocumentViews
{
    public partial class SignedDocumentViewServiceTests
    {
        private readonly Mock<ISignaryxBroker> signaryxBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISignedDocumentViewService signedDocumentViewService;

        public SignedDocumentViewServiceTests()
        {
            this.signaryxBrokerMock = new Mock<ISignaryxBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signedDocumentViewService = new SignedDocumentViewService(
                signaryxBroker: this.signaryxBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignedDocumentClientValidationException(GetRandomString(), innerException),
                new ProviderSigningClientValidationException(GetRandomString(), innerException),
                new DocumentClientValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignedDocumentClientDependencyException(GetRandomString(), innerException),
                new SignedDocumentClientServiceException(GetRandomString(), innerException),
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

        private static AgreementView CreateAgreementView(
            string providerName = null,
            SigningSessionStatus status = SigningSessionStatus.Completed)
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
