// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Coordinations.Approvals;
using Signaryx.Core.Services.Coordinations.ProviderSignings;
using Signaryx.Core.Services.Coordinations.SigningRequests;
using Signaryx.Core.Services.Managements.ApprovedSignings;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Managements.ApprovedSignings
{
    public partial class ApprovedSigningManagementServiceTests
    {
        private readonly Mock<IApprovalCoordinationService> approvalCoordinationServiceMock;
        private readonly Mock<ISigningRequestCoordinationService> signingRequestCoordinationServiceMock;
        private readonly Mock<IProviderSigningCoordinationService> providerSigningCoordinationServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IApprovedSigningManagementService approvedSigningManagementService;

        public ApprovedSigningManagementServiceTests()
        {
            this.approvalCoordinationServiceMock =
                new Mock<IApprovalCoordinationService>(MockBehavior.Strict);

            this.signingRequestCoordinationServiceMock =
                new Mock<ISigningRequestCoordinationService>(MockBehavior.Strict);

            this.providerSigningCoordinationServiceMock =
                new Mock<IProviderSigningCoordinationService>(MockBehavior.Strict);

            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.approvedSigningManagementService = new ApprovedSigningManagementService(
                approvalCoordinationService: this.approvalCoordinationServiceMock.Object,
                signingRequestCoordinationService: this.signingRequestCoordinationServiceMock.Object,
                providerSigningCoordinationService: this.providerSigningCoordinationServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.approvalCoordinationServiceMock.VerifyNoOtherCalls();
            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
            this.providerSigningCoordinationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<SigningAction, bool>> SameSigningActionAs(SigningAction expectedAction) =>
            actualAction => new CompareLogic().Compare(expectedAction, actualAction).AreEqual;

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static T CreateRandom<T>() where T : class
        {
            var filler = new Filler<T>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().Use(GetRandomDateTimeOffset());

            return filler.Create();
        }

        private static ApprovedSigning CreateRandomApprovedSigning(string providerName = null)
        {
            Approval approval = CreateRandom<Approval>();
            SigningSession signingSession = CreateRandom<SigningSession>();
            signingSession.TenantId = approval.TenantId;
            signingSession.ProviderName = providerName;

            return new ApprovedSigning
            {
                Approval = approval,
                Stamp = CreateRandom<PdfStamp>(),
                SigningSession = signingSession,
                Participants = [CreateRandom<Participant>()],
                SignatureFields = [CreateRandom<SignatureField>()]
            };
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ApprovalCoordinationValidationException(
                    message: GetRandomString(),
                    innerException),

                new ApprovalCoordinationDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestCoordinationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestCoordinationDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new ProviderSigningCoordinationValidationException(
                    message: GetRandomString(),
                    innerException),

                new ProviderSigningCoordinationDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ApprovalCoordinationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ApprovalCoordinationServiceException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestCoordinationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestCoordinationServiceException(
                    message: GetRandomString(),
                    innerException),

                new ProviderSigningCoordinationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ProviderSigningCoordinationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
