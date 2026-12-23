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
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            string exceptionMessage = Guid.NewGuid().ToString();
            var innerException = new Xeption(exceptionMessage);

            return new TheoryData<Xeption>
            {
                new SigningSessionClientValidationException(
                    message: exceptionMessage,
                    innerException: innerException),
                new ProviderSigningClientValidationException(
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
                new SigningSessionClientDependencyException(
                    message: exceptionMessage,
                    innerException: innerException),
                new SigningSessionClientServiceException(
                    message: exceptionMessage,
                    innerException: innerException),
                new ProviderSigningClientDependencyException(
                    message: exceptionMessage,
                    innerException: innerException),
                new ProviderSigningClientServiceException(
                    message: exceptionMessage,
                    innerException: innerException)
            };
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionIfDependencyValidationErrorOccursAndLogItAsync(
            Xeption thrownException)
        {
            // given
            var expectedException =
                new SigningSessionDependencyValidationException(
                    message: "Signing session dependency validation error occurred, fix the errors and try again.",
                    innerException: thrownException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningSessionDependencyValidationException>(
                () => this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    Guid.NewGuid(), Guid.NewGuid(), TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionIfDependencyErrorOccursAndLogItAsync(
            Xeption thrownException)
        {
            // given
            var expectedException =
                new SigningSessionDependencyException(
                    message: "Signing session dependency error occurred, contact support.",
                    innerException: thrownException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningSessionDependencyException>(
                () => this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    Guid.NewGuid(), Guid.NewGuid(), TestToken).AsTask());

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

            var failedSigningSessionServiceException =
                new FailedSigningSessionServiceException(
                    message: "Failed signing session service error occurred, contact support.",
                    innerException: thrownException,
                    data: thrownException.Data);

            var expectedException =
                new SigningSessionServiceException(
                    message: "Signing session service error occurred, contact support.",
                    innerException: failedSigningSessionServiceException);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningSessionServiceException>(
                () => this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    Guid.NewGuid(), Guid.NewGuid(), TestToken).AsTask());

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
            ValueTask<SigningSession> canceledTask =
                this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    Guid.NewGuid(), Guid.NewGuid(), canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                canceledTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
