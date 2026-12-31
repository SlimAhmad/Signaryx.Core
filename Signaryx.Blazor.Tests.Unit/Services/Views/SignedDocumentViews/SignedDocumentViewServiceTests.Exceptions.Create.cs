// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.SignedDocumentViews;
using Signaryx.Blazor.Models.Views.SignedDocumentViews.Exceptions;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.SignedDocumentViews
{
    public partial class SignedDocumentViewServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnCreateIfClientRefusesAndLogItAsync(
            Xeption validationException)
        {
            // given
            var someTenantId = Guid.NewGuid();
            var someSigningSessionId = Guid.NewGuid();

            var expectedSignedDocumentViewValidationException =
                new SignedDocumentViewValidationException(
                    message: "Signed document view validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<SignedDocumentView> createSignedDocumentViewTask =
                this.signedDocumentViewService.CreateSignedDocumentViewAsync(
                    someTenantId, someSigningSessionId, TestContext.Current.CancellationToken);

            SignedDocumentViewValidationException actualSignedDocumentViewValidationException =
                await Assert.ThrowsAsync<SignedDocumentViewValidationException>(createSignedDocumentViewTask.AsTask);

            // then
            actualSignedDocumentViewValidationException.SameExceptionAs(expectedSignedDocumentViewValidationException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSignedDocumentViewValidationException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnCreateIfClientFailsAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            var someTenantId = Guid.NewGuid();
            var someSigningSessionId = Guid.NewGuid();

            var expectedSignedDocumentViewDependencyException =
                new SignedDocumentViewDependencyException(
                    message: "Signed document view dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SignedDocumentView> createSignedDocumentViewTask =
                this.signedDocumentViewService.CreateSignedDocumentViewAsync(
                    someTenantId, someSigningSessionId, TestContext.Current.CancellationToken);

            SignedDocumentViewDependencyException actualSignedDocumentViewDependencyException =
                await Assert.ThrowsAsync<SignedDocumentViewDependencyException>(createSignedDocumentViewTask.AsTask);

            // then
            actualSignedDocumentViewDependencyException.SameExceptionAs(expectedSignedDocumentViewDependencyException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSignedDocumentViewDependencyException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnCreateIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var someTenantId = Guid.NewGuid();
            var someSigningSessionId = Guid.NewGuid();
            var serviceException = new Exception(GetRandomString());

            var failedSignedDocumentViewServiceException =
                new FailedSignedDocumentViewServiceException(
                    message: "Failed signed document view service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSignedDocumentViewServiceException =
                new SignedDocumentViewServiceException(
                    message: "Signed document view service error occurred, contact support.",
                    innerException: failedSignedDocumentViewServiceException);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SignedDocumentView> createSignedDocumentViewTask =
                this.signedDocumentViewService.CreateSignedDocumentViewAsync(
                    someTenantId, someSigningSessionId, TestContext.Current.CancellationToken);

            SignedDocumentViewServiceException actualSignedDocumentViewServiceException =
                await Assert.ThrowsAsync<SignedDocumentViewServiceException>(createSignedDocumentViewTask.AsTask);

            // then
            actualSignedDocumentViewServiceException.SameExceptionAs(expectedSignedDocumentViewServiceException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSignedDocumentViewServiceException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnCreateIfCancellationIsRequestedAsync()
        {
            // given
            var someTenantId = Guid.NewGuid();
            var someSigningSessionId = Guid.NewGuid();
            using var cancellationTokenSource = new CancellationTokenSource();
            await cancellationTokenSource.CancelAsync();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new OperationCanceledException());

            // when
            ValueTask<SignedDocumentView> createSignedDocumentViewTask =
                this.signedDocumentViewService.CreateSignedDocumentViewAsync(someTenantId, someSigningSessionId, cancellationTokenSource.Token);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(createSignedDocumentViewTask.AsTask);
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
