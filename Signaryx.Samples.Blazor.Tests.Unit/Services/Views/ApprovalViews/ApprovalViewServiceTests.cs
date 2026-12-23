// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Moq;
using Signaryx.Core.Models.Clients.Approvals.Exceptions;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.SignatureIdentities.Exceptions;
using Signaryx.Samples.Blazor.Brokers.DateTimes;
using Signaryx.Samples.Blazor.Brokers.Identifiers;
using Signaryx.Samples.Blazor.Brokers.Loggings;
using Signaryx.Samples.Blazor.Brokers.Signaryxs;
using Signaryx.Samples.Blazor.Models.Views.ApprovalViews;
using Signaryx.Samples.Blazor.Services.Views.ApprovalViews;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.ApprovalViews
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
                new SignatureIdentityClientValidationException(GetRandomString(), innerException),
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
                new SignatureIdentityClientDependencyException(GetRandomString(), innerException),
                new SignatureIdentityClientServiceException(GetRandomString(), innerException),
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
                DocumentName = GetRandomString(),
                Content = Guid.NewGuid().ToByteArray(),
                ApproverId = GetRandomString(),
                ApproverName = GetRandomString(),
                ApproverTitle = GetRandomString(),
                SignatureImage = Guid.NewGuid().ToByteArray(),
                PageNumber = 1,
                Left = 0.1,
                Top = 0.2,
                Width = 0.3,
                Height = 0.06
            };
        }
    }
}
