// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Clients.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            string exceptionMessage = Guid.NewGuid().ToString();
            var innerException = new Xeption(exceptionMessage);

            return new TheoryData<Xeption>
            {
                new SigningCodeClientValidationException(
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
                new SigningCodeClientDependencyException(
                    message: exceptionMessage,
                    innerException: innerException),
                new SigningCodeClientServiceException(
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
                new SigningCodeDependencyValidationException(
                    message: "Signing code dependency validation error occurred, fix the errors and try again.",
                    innerException: thrownException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(It.IsAny<SigningAction>(), TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningCodeDependencyValidationException>(
                () => this.signingCodeService.AddSigningCodeAsync(new SigningAction(), TestToken).AsTask());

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
                new SigningCodeDependencyException(
                    message: "Signing code dependency error occurred, contact support.",
                    innerException: thrownException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(It.IsAny<SigningAction>(), TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningCodeDependencyException>(
                () => this.signingCodeService.AddSigningCodeAsync(new SigningAction(), TestToken).AsTask());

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

            var failedSigningCodeServiceException =
                new FailedSigningCodeServiceException(
                    message: "Failed signing code service error occurred, contact support.",
                    innerException: thrownException,
                    data: thrownException.Data);

            var expectedException =
                new SigningCodeServiceException(
                    message: "Signing code service error occurred, contact support.",
                    innerException: failedSigningCodeServiceException);

            this.signaryxBrokerMock.Setup(broker =>
                broker.SendSigningCodeAsync(It.IsAny<SigningAction>(), TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningCodeServiceException>(
                () => this.signingCodeService.AddSigningCodeAsync(new SigningAction(), TestToken).AsTask());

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
            ValueTask<DateTimeOffset> canceledTask =
                this.signingCodeService.AddSigningCodeAsync(new SigningAction(), canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                canceledTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
