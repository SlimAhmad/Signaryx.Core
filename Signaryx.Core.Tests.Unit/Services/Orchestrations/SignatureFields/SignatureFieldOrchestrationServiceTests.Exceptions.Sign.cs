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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnSignIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            var sequence = new MockSequence();

            var expectedException =
                new SignatureFieldOrchestrationDependencyValidationException(
                    message: "Signature field orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(GetRandomDateTimeOffset());

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.ModifySignatureFieldAsync(someSignatureFields[0], randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<SignatureField>> signSignatureFieldsTask =
                this.signatureFieldOrchestrationService.SignSignatureFieldsAsync(
                    someSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationDependencyValidationException>(
                    signSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.ModifySignatureFieldAsync(someSignatureFields[0], randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnSignIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            var sequence = new MockSequence();

            var expectedException =
                new SignatureFieldOrchestrationDependencyException(
                    message: "Signature field orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(GetRandomDateTimeOffset());

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.ModifySignatureFieldAsync(someSignatureFields[0], randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<SignatureField>> signSignatureFieldsTask =
                this.signatureFieldOrchestrationService.SignSignatureFieldsAsync(
                    someSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationDependencyException>(
                    signSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.ModifySignatureFieldAsync(someSignatureFields[0], randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnSignIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            var sequence = new MockSequence();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSignatureFieldOrchestrationServiceException =
                new FailedSignatureFieldOrchestrationServiceException(
                    message: "Failed signature field orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SignatureFieldOrchestrationServiceException(
                    message: "Signature field orchestration service error occurred, contact support.",
                    innerException: failedSignatureFieldOrchestrationServiceException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(GetRandomDateTimeOffset());

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.ModifySignatureFieldAsync(someSignatureFields[0], randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<SignatureField>> signSignatureFieldsTask =
                this.signatureFieldOrchestrationService.SignSignatureFieldsAsync(
                    someSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationServiceException>(
                    signSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.ModifySignatureFieldAsync(someSignatureFields[0], randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnSignIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            var sequence = new MockSequence();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(GetRandomDateTimeOffset());

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.ModifySignatureFieldAsync(someSignatureFields[0], inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<SignatureField>> signSignatureFieldsTask =
                this.signatureFieldOrchestrationService.SignSignatureFieldsAsync(
                    someSignatureFields, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    signSignatureFieldsTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.ModifySignatureFieldAsync(someSignatureFields[0], inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSignIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            var sequence = new MockSequence();

            // when
            ValueTask<List<SignatureField>> signSignatureFieldsTask =
                this.signatureFieldOrchestrationService.SignSignatureFieldsAsync(
                    someSignatureFields, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                signSignatureFieldsTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
