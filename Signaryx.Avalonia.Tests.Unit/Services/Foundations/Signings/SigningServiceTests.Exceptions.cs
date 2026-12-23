// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Avalonia.Models.Services.Foundations.Signings;
using Signaryx.Avalonia.Models.Services.Foundations.Signings.Exceptions;
using Xeptions;

namespace Signaryx.Avalonia.Tests.Unit.Services.Foundations.Signings
{
    public partial class SigningServiceTests
    {
        [Theory]
        [InlineData(HttpStatusCode.BadRequest, typeof(RefusedSigningException), "Signing was refused.")]
        [InlineData(HttpStatusCode.Unauthorized, typeof(UnauthorizedSigningException), "Signer token is not accepted.")]
        [InlineData(HttpStatusCode.Forbidden, typeof(UnauthorizedSigningException), "Signer token is not accepted.")]
        [InlineData(HttpStatusCode.NotFound, typeof(NotFoundSigningException), "Couldn't find the signing.")]
        [InlineData(HttpStatusCode.Conflict, typeof(LockedSigningException), "Signing was changed by another request.")]
        [InlineData(HttpStatusCode.Locked, typeof(LockedSigningException), "Signing was changed by another request.")]
        public async Task ShouldThrowDependencyValidationExceptionIfApiRefusesAndLogItAsync(
            HttpStatusCode statusCode, Type innerExceptionType, string innerMessage)
        {
            // given
            var httpRequestException = new HttpRequestException(CreateRandomString(), inner: null, statusCode);

            var innerException = (Xeption)Activator.CreateInstance(
                innerExceptionType, innerMessage, httpRequestException, httpRequestException.Data);

            var expectedException =
                new SigningDependencyValidationException(
                    message: "Signing dependency validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            this.signingApiBrokerMock.Setup(broker =>
                broker.GetSigningAsync(TestToken))
                    .ThrowsAsync(httpRequestException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningDependencyValidationException>(
                () => this.signingService.RetrieveSigningAsync(TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
            VerifyLoggedOnce(actualException);
        }

        public static TheoryData<Exception> DependencyExceptions() =>
            new TheoryData<Exception>
            {
                new HttpRequestException("The network is unreachable."),
                new HttpRequestException("Failed.", inner: null, HttpStatusCode.InternalServerError),
                new HttpRequestException("Failed.", inner: null, HttpStatusCode.Redirect),
                new TaskCanceledException("The request timed out.")
            };

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionIfApiFailsAndLogItAsync(Exception dependencyException)
        {
            // given
            var expectedException =
                new SigningDependencyException(
                    message: "Signing dependency error occurred, contact support.",
                    innerException: new FailedSigningDependencyException(
                        message: "Failed signing dependency error occurred, contact support.",
                        innerException: dependencyException,
                        data: dependencyException.Data));

            this.signingApiBrokerMock.Setup(broker =>
                broker.GetSigningAsync(TestToken))
                    .ThrowsAsync(dependencyException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningDependencyException>(
                () => this.signingService.RetrieveSigningAsync(TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
            VerifyLoggedOnce(actualException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var serviceException = new Exception(CreateRandomString());

            var expectedException =
                new SigningServiceException(
                    message: "Signing service error occurred, contact support.",
                    innerException: new FailedSigningServiceException(
                        message: "Failed signing service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data));

            this.signingApiBrokerMock.Setup(broker =>
                broker.GetSigningAsync(TestToken))
                    .ThrowsAsync(serviceException);

            // when
            var actualException = await Assert.ThrowsAsync<SigningServiceException>(
                () => this.signingService.RetrieveSigningAsync(TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
            VerifyLoggedOnce(actualException);
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<Signing> canceledTask = this.signingService.RetrieveSigningAsync(canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(canceledTask.AsTask);
            VerifyNoOtherCalls();
        }

        private void VerifyLoggedOnce(Exception actualException)
        {
            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
