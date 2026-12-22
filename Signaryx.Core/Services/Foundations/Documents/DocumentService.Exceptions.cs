// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using EFxceptions.Models.Exceptions;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Documents.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.Documents
{
    internal partial class DocumentService
    {
        private delegate ValueTask<Document> ReturningDocumentFunction();

        private async ValueTask<Document> TryCatch(
            ReturningDocumentFunction returningDocumentFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningDocumentFunction();
            }
            catch (NullDocumentException nullDocumentException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullDocumentException);
            }
            catch (InvalidDocumentException invalidDocumentException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidDocumentException);
            }
            catch (NotFoundDocumentException notFoundDocumentException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundDocumentException);
            }
            catch (DbException dbException)
            {
                var failedStorageDocumentException =
                    new FailedStorageDocumentException(
                        message: "Failed document storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageDocumentException);
            }
            catch (DuplicateKeyException duplicateKeyException)
            {
                var alreadyExistsDocumentException =
                    new AlreadyExistsDocumentException(
                        message: "Document with the same id already exists.",
                        innerException: duplicateKeyException,
                        data: duplicateKeyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsDocumentException);
            }
            catch (DuplicateKeyWithUniqueIndexException duplicateKeyWithUniqueIndexException)
            {
                var alreadyExistsDocumentException =
                    new AlreadyExistsDocumentException(
                        message: "Document with the same version already exists.",
                        innerException: duplicateKeyWithUniqueIndexException,
                        data: duplicateKeyWithUniqueIndexException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsDocumentException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedStorageDocumentException =
                    new FailedStorageDocumentException(
                        message: "Failed document storage error occurred, contact support.",
                        innerException: dbUpdateException,
                        data: dbUpdateException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedStorageDocumentException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutDocumentException =
                    new TimeoutDocumentException(
                        message: "Failed document timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutDocumentException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedDocumentServiceException =
                    new FailedDocumentServiceException(
                        message: "Failed document service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedDocumentServiceException);
            }
        }

        private async ValueTask<DocumentValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var documentValidationException =
                new DocumentValidationException(
                    message: "Document validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(documentValidationException);

            return documentValidationException;
        }

        private async ValueTask<DocumentDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var documentDependencyException =
                new DocumentDependencyException(
                    message: "Document dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(documentDependencyException);

            return documentDependencyException;
        }

        private async ValueTask<DocumentDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var documentDependencyValidationException =
                new DocumentDependencyValidationException(
                    message: "Document dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(documentDependencyValidationException);

            return documentDependencyValidationException;
        }

        private async ValueTask<DocumentDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var documentDependencyException =
                new DocumentDependencyException(
                    message: "Document dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(documentDependencyException);

            return documentDependencyException;
        }

        private async ValueTask<DocumentServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var documentServiceException =
                new DocumentServiceException(
                    message: "Document service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(documentServiceException);

            return documentServiceException;
        }
    }
}
