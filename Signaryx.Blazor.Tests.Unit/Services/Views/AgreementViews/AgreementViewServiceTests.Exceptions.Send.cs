// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.AgreementViews;
using Signaryx.Blazor.Models.Views.AgreementViews.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.AgreementViews
{
    public partial class AgreementViewServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnSendIfClientRefusesAndLogItAsync(
            Xeption validationException)
        {
            // given
            AgreementView someAgreementView = CreateAgreementView();

            var expectedAgreementViewValidationException =
                new AgreementViewValidationException(
                    message: "Agreement view validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(DateTimeOffset.UtcNow);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<AgreementView> sendAgreementViewTask =
                this.agreementViewService.SendAgreementViewAsync(
                    someAgreementView, TestContext.Current.CancellationToken);

            AgreementViewValidationException actualAgreementViewValidationException =
                await Assert.ThrowsAsync<AgreementViewValidationException>(
                    sendAgreementViewTask.AsTask);

            // then
            actualAgreementViewValidationException.SameExceptionAs(
                expectedAgreementViewValidationException)
                    .Should().BeTrue();

            this.identifierBrokerMock.Verify(broker =>
                broker.GetIdentifierAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.AddDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedAgreementViewValidationException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.identifierBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnSendIfClientFailsAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            AgreementView someAgreementView = CreateAgreementView();

            var expectedAgreementViewDependencyException =
                new AgreementViewDependencyException(
                    message: "Agreement view dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(DateTimeOffset.UtcNow);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<AgreementView> sendAgreementViewTask =
                this.agreementViewService.SendAgreementViewAsync(
                    someAgreementView, TestContext.Current.CancellationToken);

            AgreementViewDependencyException actualAgreementViewDependencyException =
                await Assert.ThrowsAsync<AgreementViewDependencyException>(
                    sendAgreementViewTask.AsTask);

            // then
            actualAgreementViewDependencyException.SameExceptionAs(
                expectedAgreementViewDependencyException)
                    .Should().BeTrue();

            this.identifierBrokerMock.Verify(broker =>
                broker.GetIdentifierAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.AddDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedAgreementViewDependencyException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.identifierBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnSendIfServiceErrorOccursAndLogItAsync()
        {
            // given
            AgreementView someAgreementView = CreateAgreementView();
            var serviceException = new Exception(GetRandomString());

            var failedAgreementViewServiceException =
                new FailedAgreementViewServiceException(
                    message: "Failed agreement view service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedAgreementViewServiceException =
                new AgreementViewServiceException(
                    message: "Agreement view service error occurred, contact support.",
                    innerException: failedAgreementViewServiceException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(DateTimeOffset.UtcNow);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<AgreementView> sendAgreementViewTask =
                this.agreementViewService.SendAgreementViewAsync(
                    someAgreementView, TestContext.Current.CancellationToken);

            AgreementViewServiceException actualAgreementViewServiceException =
                await Assert.ThrowsAsync<AgreementViewServiceException>(
                    sendAgreementViewTask.AsTask);

            // then
            actualAgreementViewServiceException.SameExceptionAs(
                expectedAgreementViewServiceException)
                    .Should().BeTrue();

            this.identifierBrokerMock.Verify(broker =>
                broker.GetIdentifierAsync(It.IsAny<CancellationToken>()),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signaryxBrokerMock.Verify(broker =>
                broker.AddDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<Stream>(), It.IsAny<CancellationToken>()),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedAgreementViewServiceException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.identifierBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
