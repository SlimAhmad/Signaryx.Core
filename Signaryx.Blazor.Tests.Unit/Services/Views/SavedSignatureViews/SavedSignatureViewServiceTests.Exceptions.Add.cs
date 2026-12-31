// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.SavedSignatureViews;
using Signaryx.Blazor.Models.Views.SavedSignatureViews.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.SavedSignatureViews
{
    public partial class SavedSignatureViewServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnAddIfClientRefusesAndLogItAsync(
            Xeption validationException)
        {
            // given
            SavedSignatureView someSavedSignatureView = CreateSavedSignatureView();

            var expectedSavedSignatureViewValidationException =
                new SavedSignatureViewValidationException(
                    message: "Saved signature view validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(DateTimeOffset.UtcNow);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<SavedSignatureView> addSavedSignatureViewTask =
                this.savedSignatureViewService.AddSavedSignatureViewAsync(
                    someSavedSignatureView, TestContext.Current.CancellationToken);

            SavedSignatureViewValidationException actualSavedSignatureViewValidationException =
                await Assert.ThrowsAsync<SavedSignatureViewValidationException>(addSavedSignatureViewTask.AsTask);

            // then
            actualSavedSignatureViewValidationException.SameExceptionAs(expectedSavedSignatureViewValidationException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.AddSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSavedSignatureViewValidationException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnAddIfClientFailsAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            SavedSignatureView someSavedSignatureView = CreateSavedSignatureView();

            var expectedSavedSignatureViewDependencyException =
                new SavedSignatureViewDependencyException(
                    message: "Saved signature view dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(DateTimeOffset.UtcNow);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SavedSignatureView> addSavedSignatureViewTask =
                this.savedSignatureViewService.AddSavedSignatureViewAsync(
                    someSavedSignatureView, TestContext.Current.CancellationToken);

            SavedSignatureViewDependencyException actualSavedSignatureViewDependencyException =
                await Assert.ThrowsAsync<SavedSignatureViewDependencyException>(addSavedSignatureViewTask.AsTask);

            // then
            actualSavedSignatureViewDependencyException.SameExceptionAs(expectedSavedSignatureViewDependencyException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.AddSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSavedSignatureViewDependencyException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddIfServiceErrorOccursAndLogItAsync()
        {
            // given
            SavedSignatureView someSavedSignatureView = CreateSavedSignatureView();
            var serviceException = new Exception(GetRandomString());

            var failedSavedSignatureViewServiceException =
                new FailedSavedSignatureViewServiceException(
                    message: "Failed saved signature view service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSavedSignatureViewServiceException =
                new SavedSignatureViewServiceException(
                    message: "Saved signature view service error occurred, contact support.",
                    innerException: failedSavedSignatureViewServiceException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(DateTimeOffset.UtcNow);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SavedSignatureView> addSavedSignatureViewTask =
                this.savedSignatureViewService.AddSavedSignatureViewAsync(
                    someSavedSignatureView, TestContext.Current.CancellationToken);

            SavedSignatureViewServiceException actualSavedSignatureViewServiceException =
                await Assert.ThrowsAsync<SavedSignatureViewServiceException>(addSavedSignatureViewTask.AsTask);

            // then
            actualSavedSignatureViewServiceException.SameExceptionAs(expectedSavedSignatureViewServiceException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.AddSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSavedSignatureViewServiceException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddIfCancellationIsRequestedAsync()
        {
            // given
            SavedSignatureView someSavedSignatureView = CreateSavedSignatureView();
            using var cancellationTokenSource = new CancellationTokenSource();
            await cancellationTokenSource.CancelAsync();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(DateTimeOffset.UtcNow);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddSignatureIdentityAsync(
                    It.IsAny<SignatureIdentity>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new OperationCanceledException());

            // when
            ValueTask<SavedSignatureView> addSavedSignatureViewTask =
                this.savedSignatureViewService.AddSavedSignatureViewAsync(someSavedSignatureView, cancellationTokenSource.Token);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(addSavedSignatureViewTask.AsTask);
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
