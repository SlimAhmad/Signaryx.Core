// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Clients.SignatureIdentities.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SignatureIdentities
{
    public partial class SignatureIdentitiesClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnAddIfRequestIsInvalidAsync(
            Xeption validationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSignatureIdentity = new SignatureIdentity();

            var expectedException =
                new SignatureIdentityClientValidationException(
                    message: "Signature identity client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signatureIdentityProcessingServiceMock.Setup(service =>
                service.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentitiesClient.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityClientValidationException actualException =
                await Assert.ThrowsAsync<SignatureIdentityClientValidationException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnAddIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSignatureIdentity = new SignatureIdentity();

            var expectedException =
                new SignatureIdentityClientDependencyException(
                    message: "Signature identity client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signatureIdentityProcessingServiceMock.Setup(service =>
                service.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentitiesClient.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityClientDependencyException actualException =
                await Assert.ThrowsAsync<SignatureIdentityClientDependencyException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfExceptionOccursAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSignatureIdentity = new SignatureIdentity();
            var serviceException = new Exception(message: GetRandomString());

            var failedSignatureIdentityClientServiceException =
                new FailedSignatureIdentityClientServiceException(
                    message: "Failed signature identity client service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SignatureIdentityClientServiceException(
                    message: "Signature identity client service error occurred, contact support.",
                    innerException: failedSignatureIdentityClientServiceException);

            this.signatureIdentityProcessingServiceMock.Setup(service =>
                service.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentitiesClient.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityClientServiceException actualException =
                await Assert.ThrowsAsync<SignatureIdentityClientServiceException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnAddIfCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            var someSignatureIdentity = new SignatureIdentity();
            var expectedException = new OperationCanceledException();

            this.signatureIdentityProcessingServiceMock.Setup(service =>
                service.AddSignatureIdentityAsync(
                    someSignatureIdentity, canceledToken))
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentitiesClient.AddSignatureIdentityAsync(
                    someSignatureIdentity, canceledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);
        }
    }
}
