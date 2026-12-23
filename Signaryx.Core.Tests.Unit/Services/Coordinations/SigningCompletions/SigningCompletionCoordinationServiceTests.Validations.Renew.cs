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
using Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCompletions
{
    public partial class SigningCompletionCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRenewIfDocumentBelongsToAnotherTenantAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateCompletedSigningSession();
            Document retrievedDocument = CreateRandomDocument(someSigningSession);
            Guid inputTenantId = Guid.NewGuid();
            Guid inputDocumentId = retrievedDocument.Id;

            var invalidSigningCompletionCoordinationException =
                new InvalidSigningCompletionCoordinationException(
                    message: "Signing completion is invalid, fix the errors and try again.");

            invalidSigningCompletionCoordinationException.AddData(
                key: nameof(Document.TenantId),
                values: "Document belongs to another tenant");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCompletionCoordinationValidationException(
                    message: "Signing completion coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCompletionCoordinationException);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            // when
            ValueTask<Document> renewSignedDocumentTask =
                this.signingCompletionCoordinationService.RenewSignedDocumentAsync(
                    inputTenantId, inputDocumentId, randomCancellationToken);

            SigningCompletionCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningCompletionCoordinationValidationException>(
                    renewSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRenewIfDocumentIsNotSignedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateCompletedSigningSession();
            Document retrievedDocument = CreateRandomDocument(someSigningSession);
            retrievedDocument.SigningSessionId = null;
            Guid inputTenantId = retrievedDocument.TenantId;
            Guid inputDocumentId = retrievedDocument.Id;

            var invalidSigningCompletionCoordinationException =
                new InvalidSigningCompletionCoordinationException(
                    message: "Signing completion is invalid, fix the errors and try again.");

            invalidSigningCompletionCoordinationException.AddData(
                key: nameof(Document.SigningSessionId),
                values: "Document is not a signed document");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCompletionCoordinationValidationException(
                    message: "Signing completion coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCompletionCoordinationException);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            // when
            ValueTask<Document> renewSignedDocumentTask =
                this.signingCompletionCoordinationService.RenewSignedDocumentAsync(
                    inputTenantId, inputDocumentId, randomCancellationToken);

            SigningCompletionCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningCompletionCoordinationValidationException>(
                    renewSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(inputDocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
