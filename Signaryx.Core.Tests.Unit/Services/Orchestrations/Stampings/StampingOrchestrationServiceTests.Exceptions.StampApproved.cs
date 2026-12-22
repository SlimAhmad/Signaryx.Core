// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Stampings
{
    public partial class StampingOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnStampApprovedIfDependencyValidationErrorOccursAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            var expectedStampingOrchestrationDependencyValidationException =
                new StampingOrchestrationDependencyValidationException(
                    message: "Stamping orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someApproval.SignatureIdentityId, randomCancellationToken))
                        .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    someApproval, someContent, someStamp, randomCancellationToken);

            StampingOrchestrationDependencyValidationException actualStampingOrchestrationDependencyValidationException =
                await Assert.ThrowsAsync<StampingOrchestrationDependencyValidationException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationDependencyValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationDependencyValidationException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someApproval.SignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
