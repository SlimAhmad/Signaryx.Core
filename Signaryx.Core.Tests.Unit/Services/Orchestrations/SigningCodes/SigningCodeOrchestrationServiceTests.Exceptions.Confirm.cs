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
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningCodes
{
    public partial class SigningCodeOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnConfirmIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someParticipantId = Guid.NewGuid();
            string someCode = GetRandomString();

            var expectedException =
                new SigningCodeOrchestrationDependencyValidationException(
                    message: "Signing code orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingCodeServiceMock.Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    someParticipantId, someCode, randomCancellationToken);

            SigningCodeOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationDependencyValidationException>(
                    confirmSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnConfirmIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someParticipantId = Guid.NewGuid();
            string someCode = GetRandomString();

            var expectedException =
                new SigningCodeOrchestrationDependencyException(
                    message: "Signing code orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingCodeServiceMock.Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    someParticipantId, someCode, randomCancellationToken);

            SigningCodeOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationDependencyException>(
                    confirmSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnConfirmIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someParticipantId = Guid.NewGuid();
            string someCode = GetRandomString();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningCodeOrchestrationServiceException =
                new FailedSigningCodeOrchestrationServiceException(
                    message: "Failed signing code orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningCodeOrchestrationServiceException(
                    message: "Signing code orchestration service error occurred, contact support.",
                    innerException: failedSigningCodeOrchestrationServiceException);

            this.signingCodeServiceMock.Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    someParticipantId, someCode, randomCancellationToken);

            SigningCodeOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationServiceException>(
                    confirmSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnConfirmIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someParticipantId = Guid.NewGuid();
            string someCode = GetRandomString();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingCodeServiceMock.Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    someParticipantId, someCode, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    confirmSigningCodeTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnConfirmIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someParticipantId = Guid.NewGuid();
            string someCode = GetRandomString();

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    someParticipantId, someCode, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                confirmSigningCodeTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
