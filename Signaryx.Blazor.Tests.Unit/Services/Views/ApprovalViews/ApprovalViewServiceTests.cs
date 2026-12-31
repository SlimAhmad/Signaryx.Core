// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using Signaryx.Blazor.Brokers.DateTimes;
using Signaryx.Blazor.Brokers.Identifiers;
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Models.Views.ApprovalViews;
using Signaryx.Blazor.Services.Views.ApprovalViews;
using Signaryx.Core.Models.Clients.Approvals.Exceptions;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.ApprovalViews
{
    public partial class ApprovalViewServiceTests
    {
        private readonly Mock<ISignaryxBroker> signaryxBrokerMock;
        private readonly Mock<IIdentifierBroker> identifierBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IApprovalViewService approvalViewService;

        public ApprovalViewServiceTests()
        {
            this.signaryxBrokerMock = new Mock<ISignaryxBroker>();
            this.identifierBrokerMock = new Mock<IIdentifierBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.approvalViewService = new ApprovalViewService(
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
                new ApprovalClientValidationException(GetRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(GetRandomString());

            return new TheoryData<Xeption>
            {
                new DocumentClientDependencyException(GetRandomString(), innerException),
                new DocumentClientServiceException(GetRandomString(), innerException),
                new ApprovalClientDependencyException(GetRandomString(), innerException),
                new ApprovalClientServiceException(GetRandomString(), innerException)
            };
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static ApprovalView CreateApprovalView()
        {
            return new ApprovalView
            {
                TenantId = Guid.NewGuid(),
                DocumentId = Guid.NewGuid(),
                SignatureIdentityId = Guid.NewGuid(),
                ApproverId = GetRandomString(),
                PageNumber = 1,
                Left = 0.1,
                Top = 0.2,
                Width = 0.3,
                Height = 0.06
            };
        }

        private static Document CreateDocument(Guid documentId, Guid tenantId, int version)
        {
            return new Document
            {
                Id = documentId,
                TenantId = tenantId,
                Version = version,
                Name = GetRandomString(),
                Hash = GetRandomString()
            };
        }
    }
}
