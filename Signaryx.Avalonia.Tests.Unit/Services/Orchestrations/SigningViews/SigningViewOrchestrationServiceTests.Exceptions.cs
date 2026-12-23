// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages.Exceptions;
using Signaryx.Avalonia.Models.Services.Foundations.Signings.Exceptions;
using Signaryx.Avalonia.Models.Services.Orchestrations.SigningViews.Exceptions;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Xeptions;

namespace Signaryx.Avalonia.Tests.Unit.Services.Orchestrations.SigningViews
{
    public partial class SigningViewOrchestrationServiceTests
    {
        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(CreateRandomString());

            return new TheoryData<Xeption>
            {
                new SigningValidationException(CreateRandomString(), innerException),
                new SigningDependencyValidationException(CreateRandomString(), innerException),
                new DocumentPageValidationException(CreateRandomString(), innerException),
                new DocumentPageDependencyValidationException(CreateRandomString(), innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(CreateRandomString());

            return new TheoryData<Xeption>
            {
                new SigningDependencyException(CreateRandomString(), innerException),
                new SigningServiceException(CreateRandomString(), innerException),
                new DocumentPageServiceException(CreateRandomString(), innerException)
            };
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionIfItOccursAndLogItAsync(Xeption thrownException)
        {
            await AssertExceptionAsync(
                thrownException,
                new SigningViewOrchestrationDependencyValidationException(
                    message: "Signing view orchestration dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: thrownException.InnerException as Xeption));
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionIfItOccursAndLogItAsync(Xeption thrownException)
        {
            await AssertExceptionAsync(
                thrownException,
                new SigningViewOrchestrationDependencyException(
                    message: "Signing view orchestration dependency error occurred, contact support.",
                    innerException: thrownException.InnerException as Xeption));
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionIfServiceErrorOccursAndLogItAsync()
        {
            var serviceException = new Exception(CreateRandomString());

            await AssertExceptionAsync(
                serviceException,
                new SigningViewOrchestrationServiceException(
                    message: "Signing view orchestration service error occurred, contact support.",
                    innerException: new FailedSigningViewOrchestrationServiceException(
                        message: "Failed signing view orchestration service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data)));
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<SigningView> canceledTask =
                this.signingViewOrchestrationService.RetrieveSigningViewAsync(canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(canceledTask.AsTask);
            VerifyNoOtherCalls();
        }

        private async Task AssertExceptionAsync<T>(Exception thrownException, T expectedException)
            where T : Xeption
        {
            // given
            this.signingServiceMock.Setup(service =>
                service.RetrieveSigningAsync(TestToken))
                    .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<T>(
                () => this.signingViewOrchestrationService.RetrieveSigningViewAsync(TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
