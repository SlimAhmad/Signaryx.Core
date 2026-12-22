// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SignatureIdentities
{
    public partial class SignatureIdentityProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(revokedDate: null);

            var expectedException =
                new SignatureIdentityProcessingDependencyValidationException(
                    message: "Signature identity processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signatureIdentityServiceMock.Setup(service =>
                service.AddSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityProcessingService.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<SignatureIdentityProcessingDependencyValidationException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.AddSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnAddIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(revokedDate: null);

            var expectedException =
                new SignatureIdentityProcessingDependencyException(
                    message: "Signature identity processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signatureIdentityServiceMock.Setup(service =>
                service.AddSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityProcessingService.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityProcessingDependencyException actualException =
                await Assert.ThrowsAsync<SignatureIdentityProcessingDependencyException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.AddSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(revokedDate: null);
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSignatureIdentityProcessingServiceException =
                new FailedSignatureIdentityProcessingServiceException(
                    message: "Failed signature identity processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SignatureIdentityProcessingServiceException(
                    message: "Signature identity processing service error occurred, contact support.",
                    innerException: failedSignatureIdentityProcessingServiceException);

            this.signatureIdentityServiceMock.Setup(service =>
                service.AddSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityProcessingService.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityProcessingServiceException actualException =
                await Assert.ThrowsAsync<SignatureIdentityProcessingServiceException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.AddSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnAddIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(revokedDate: null);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signatureIdentityServiceMock.Setup(service =>
                service.AddSignatureIdentityAsync(someSignatureIdentity, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityProcessingService.AddSignatureIdentityAsync(
                    someSignatureIdentity, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.AddSignatureIdentityAsync(someSignatureIdentity, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(revokedDate: null);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityProcessingService.AddSignatureIdentityAsync(
                    someSignatureIdentity, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addSignatureIdentityTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
