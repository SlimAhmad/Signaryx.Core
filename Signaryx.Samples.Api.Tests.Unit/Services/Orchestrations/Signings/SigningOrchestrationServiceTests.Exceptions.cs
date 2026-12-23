// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Samples.Api.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.Samples.Api.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Api.Tests.Unit.Services.Orchestrations.Signings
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
                    innerException: innerException)
            };
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionIfDependencyValidationErrorOccursAndLogItAsync(
            Xeption thrownException)
        {
            // given
            var expectedException =
                new SigningOrchestrationDependencyValidationException(
                    message:
                        "Signing orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: thrownException.InnerException as Xeption);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), TestToken))
                .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningOrchestrationDependencyValidationException>(
                () => this.signingOrchestrationService.RetrieveSigningByIdAsync(
                    tenantId: Guid.NewGuid(), signingId: Guid.NewGuid(), TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionIfDependencyErrorOccursAndLogItAsync(
            Xeption thrownException)
        {
            // given
            var expectedException =
                new SigningOrchestrationDependencyException(
                    message: "Signing orchestration dependency error occurred, contact support.",
                    innerException: thrownException.InnerException as Xeption);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), TestToken))
                .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningOrchestrationDependencyException>(
                () => this.signingOrchestrationService.RetrieveSigningByIdAsync(
                    tenantId: Guid.NewGuid(), signingId: Guid.NewGuid(), TestToken).AsTask());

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

            var failedSigningOrchestrationServiceException =
                new FailedSigningOrchestrationServiceException(
                    message: "Failed signing orchestration service error occurred, contact support.",
                    innerException: thrownException,
                    data: thrownException.Data);

            var expectedException =
                new SigningOrchestrationServiceException(
                    message: "Signing orchestration service error occurred, contact support.",
                    innerException: failedSigningOrchestrationServiceException);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), TestToken))
                .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningOrchestrationServiceException>(
                () => this.signingOrchestrationService.RetrieveSigningByIdAsync(
                    tenantId: Guid.NewGuid(), signingId: Guid.NewGuid(), TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
