// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.AspNetCore.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningCodes.Exceptions;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Orchestrations.Signings
{
    public partial class SigningOrchestrationServiceTests
    {
        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            string exceptionMessage = Guid.NewGuid().ToString();
            var innerException = new Xeption(exceptionMessage);

            return new TheoryData<Xeption>
            {
                new DocumentValidationException(
                    message: exceptionMessage,
                    innerException: innerException),
                new DocumentDependencyValidationException(
                    message: exceptionMessage,
                    innerException: innerException),
                new SigningSessionValidationException(
                    message: exceptionMessage,
                    innerException: innerException),
                new SigningSessionDependencyValidationException(
                    message: exceptionMessage,
                    innerException: innerException),
                new SigningCodeValidationException(
                    message: exceptionMessage,
                    innerException: innerException),
                new SigningCodeDependencyValidationException(
                    message: exceptionMessage,
                    innerException: innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            string exceptionMessage = Guid.NewGuid().ToString();
            var innerException = new Xeption(exceptionMessage);

            return new TheoryData<Xeption>
            {
                new DocumentDependencyException(
                    message: exceptionMessage,
                    innerException: innerException),
                new DocumentServiceException(
                    message: exceptionMessage,
                    innerException: innerException),
                new SigningSessionDependencyException(
                    message: exceptionMessage,
                    innerException: innerException),
                new SigningSessionServiceException(
                    message: exceptionMessage,
                    innerException: innerException),
                new SigningCodeDependencyException(
                    message: exceptionMessage,
                    innerException: innerException),
                new SigningCodeServiceException(
                    message: exceptionMessage,
                    innerException: innerException)
            };
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionIfItOccursAndLogItAsync(
            Xeption thrownException)
        {
            // given
            var expectedException =
                new SigningOrchestrationDependencyValidationException(
                    message:
                        "Signing orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: thrownException.InnerException as Xeption);

            this.signingCodeServiceMock.Setup(service =>
                service.AddSigningCodeAsync(It.IsAny<SigningAction>(), TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningOrchestrationDependencyValidationException>(
                () => this.signingOrchestrationService.AddSigningCodeAsync(new SigningAction(), TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionIfItOccursAndLogItAsync(
            Xeption thrownException)
        {
            // given
            var expectedException =
                new SigningOrchestrationDependencyException(
                    message: "Signing orchestration dependency error occurred, contact support.",
                    innerException: thrownException.InnerException as Xeption);

            this.signingCodeServiceMock.Setup(service =>
                service.AddSigningCodeAsync(It.IsAny<SigningAction>(), TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningOrchestrationDependencyException>(
                () => this.signingOrchestrationService.AddSigningCodeAsync(new SigningAction(), TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var thrownException = new Exception(Guid.NewGuid().ToString());

            var expectedException =
                new SigningOrchestrationServiceException(
                    message: "Signing orchestration service error occurred, contact support.",
                    innerException: new FailedSigningOrchestrationServiceException(
                        message: "Failed signing orchestration service error occurred, contact support.",
                        innerException: thrownException,
                        data: thrownException.Data));

            this.signingCodeServiceMock.Setup(service =>
                service.AddSigningCodeAsync(It.IsAny<SigningAction>(), TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningOrchestrationServiceException>(
                () => this.signingOrchestrationService.AddSigningCodeAsync(new SigningAction(), TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Signing> canceledTask =
                this.signingOrchestrationService.RetrieveSigningAsync(new SigningAction(), canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                canceledTask.AsTask);

            this.signingSessionServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
