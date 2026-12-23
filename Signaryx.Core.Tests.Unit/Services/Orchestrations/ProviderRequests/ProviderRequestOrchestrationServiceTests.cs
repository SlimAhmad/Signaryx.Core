// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Force.DeepCloner;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions;
using Signaryx.Core.Services.Foundations.ProviderRequests;
using Signaryx.Core.Services.Foundations.SignatureFields;
using Signaryx.Core.Services.Foundations.SigningRequests;
using Signaryx.Core.Services.Orchestrations.ProviderRequests;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        private readonly Mock<IProviderRequestService> providerRequestServiceMock;
        private readonly Mock<ISignatureFieldService> signatureFieldServiceMock;
        private readonly Mock<ISigningRequestService> signingRequestServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IProviderRequestOrchestrationService providerRequestOrchestrationService;

        public ProviderRequestOrchestrationServiceTests()
        {
            this.providerRequestServiceMock = new Mock<IProviderRequestService>();
            this.signatureFieldServiceMock = new Mock<ISignatureFieldService>();
            this.signingRequestServiceMock = new Mock<ISigningRequestService>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.providerRequestOrchestrationService = new ProviderRequestOrchestrationService(
                providerRequestService: this.providerRequestServiceMock.Object,
                signatureFieldService: this.signatureFieldServiceMock.Object,
                signingRequestService: this.signingRequestServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.providerRequestServiceMock.VerifyNoOtherCalls();
            this.signatureFieldServiceMock.VerifyNoOtherCalls();
            this.signingRequestServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Expression<Func<ProviderRequest, bool>> SameProviderRequestAs(
            ProviderRequest expectedProviderRequest)
        {
            return actualProviderRequest =>
                new CompareLogic().Compare(expectedProviderRequest, actualProviderRequest).AreEqual;
        }

        private static Expression<Func<SigningRequest, bool>> SameSigningRequestAs(
            SigningRequest expectedSigningRequest)
        {
            return actualSigningRequest =>
                new CompareLogic().Compare(expectedSigningRequest, actualSigningRequest).AreEqual;
        }

        private static ProviderRequest CreateProviderRequest(
            DateTimeOffset updatedDate,
            string reference = null)
        {
            return new ProviderRequest
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                ProviderName = GetRandomString(),
                Reference = reference,
                CreatedDate = updatedDate,
                UpdatedDate = updatedDate
            };
        }

        private static SigningRequest CreateSigningRequest(ProviderRequest providerRequest)
        {
            return new SigningRequest
            {
                TenantId = providerRequest.TenantId,
                SigningSessionId = providerRequest.Id,
                DocumentName = GetRandomString(),
                Signers =
                [
                    new SigningRequestSigner { ParticipantId = Guid.NewGuid(), Name = GetRandomString() },
                    new SigningRequestSigner { ParticipantId = Guid.NewGuid(), Name = GetRandomString() }
                ]
            };
        }

        private static List<SignatureField> CreateSignatureFields(SigningRequest signingRequest)
        {
            return signingRequest.Signers.Select((signer, index) =>
                new SignatureField
                {
                    ParticipantId = signer.ParticipantId,
                    PageNumber = index + 1,
                    Left = 0.1,
                    Top = 0.2,
                    Width = 0.3,
                    Height = 0.4
                })
                    .ToList();
        }

        private static SigningRequest AddFields(SigningRequest signingRequest)
        {
            SigningRequest filledSigningRequest = signingRequest.DeepClone();

            for (int index = 0; index < filledSigningRequest.Signers.Count; index++)
            {
                filledSigningRequest.Signers[index].Fields =
                [
                    new SigningRequestField
                    {
                        PageNumber = index + 1,
                        Left = 0.1,
                        Top = 0.2,
                        Width = 0.3,
                        Height = 0.4
                    }
                ];
            }

            return filledSigningRequest;
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ProviderRequestValidationException(
                    message: GetRandomString(),
                    innerException),

                new ProviderRequestDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new SignatureFieldValidationException(
                    message: GetRandomString(),
                    innerException),

                new SignatureFieldDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ProviderRequestDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ProviderRequestServiceException(
                    message: GetRandomString(),
                    innerException),

                new SignatureFieldDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SignatureFieldServiceException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
