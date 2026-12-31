// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.SignedDocumentViews.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.SignedDocumentViews
{
    public partial class SignedDocumentViewServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfIdsAreInvalidAndLogItAsync()
        {
            // given
            Guid invalidTenantId = Guid.Empty;
            Guid invalidSigningSessionId = Guid.Empty;

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signedDocumentViewService.CreateSignedDocumentViewAsync(
                        invalidTenantId, invalidSigningSessionId, cancellationToken),
                CreateInvalidException(("TenantId", "Required"), ("SigningSessionId", "Required")));

            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfNotEveryoneSignedAndLogItAsync()
        {
            // given
            SigningSession openSigningSession = CreateSigningSession(SigningSessionStatus.InProgress);
            SetupSigningSession(openSigningSession);

            // when, then
            await VerifyIsRefusedAsync(
                async cancellationToken =>
                    await this.signedDocumentViewService.CreateSignedDocumentViewAsync(
                        openSigningSession.TenantId, openSigningSession.Id, cancellationToken),
                new InvalidSignedDocumentViewException(message: "Not everyone signed yet."));

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateSignedDocumentAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Never);
        }

        private static InvalidSignedDocumentViewException CreateInvalidException(params (string Key, string Reason)[] errors)
        {
            var invalidSignedDocumentViewException =
                new InvalidSignedDocumentViewException(message: "Signed document is invalid, fix the errors and try again.");

            foreach ((string key, string reason) in errors)
            {
                invalidSignedDocumentViewException.UpsertDataList(key, reason);
            }

            return invalidSignedDocumentViewException;
        }

        private async Task VerifyIsRefusedAsync(
            Func<CancellationToken, Task> action,
            InvalidSignedDocumentViewException innerException)
        {
            var expectedSignedDocumentViewValidationException =
                new SignedDocumentViewValidationException(
                    message: "Signed document view validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            SignedDocumentViewValidationException actualSignedDocumentViewValidationException =
                await Assert.ThrowsAsync<SignedDocumentViewValidationException>(
                    () => action(TestContext.Current.CancellationToken));

            actualSignedDocumentViewValidationException.SameExceptionAs(expectedSignedDocumentViewValidationException)
                .Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSignedDocumentViewValidationException))),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
