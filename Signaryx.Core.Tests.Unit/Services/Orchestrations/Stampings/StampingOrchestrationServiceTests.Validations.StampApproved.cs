// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Stampings
{
    public partial class StampingOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampApprovedIfApprovalIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval nullApproval = null;
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            var nullStampingOrchestrationException =
                new NullStampingOrchestrationException(
                    message: "Approval is null.");

            var expectedStampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullStampingOrchestrationException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    nullApproval, someContent, someStamp, randomCancellationToken);

            StampingOrchestrationValidationException actualStampingOrchestrationValidationException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampApprovedIfContentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();
            Stream nullContent = null;
            PdfStamp someStamp = CreateRandomStamp();

            var nullStampingOrchestrationException =
                new NullStampingOrchestrationException(
                    message: "PDF content is null.");

            var expectedStampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullStampingOrchestrationException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    someApproval, nullContent, someStamp, randomCancellationToken);

            StampingOrchestrationValidationException actualStampingOrchestrationValidationException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampApprovedIfStampIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp nullStamp = null;

            var nullStampingOrchestrationException =
                new NullStampingOrchestrationException(
                    message: "PDF stamp is null.");

            var expectedStampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullStampingOrchestrationException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    someApproval, someContent, nullStamp, randomCancellationToken);

            StampingOrchestrationValidationException actualStampingOrchestrationValidationException =
                await Assert.ThrowsAsync<StampingOrchestrationValidationException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
