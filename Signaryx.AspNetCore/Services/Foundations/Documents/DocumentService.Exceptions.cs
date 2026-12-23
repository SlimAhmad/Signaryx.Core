// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SignedDocuments.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Services.Foundations.Documents
{
    internal partial class DocumentService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(
            ReturningFunction<T> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (NullDocumentException nullDocumentException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    nullDocumentException);
            }
            catch (InvalidDocumentException invalidDocumentException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    invalidDocumentException);
            }
            catch (DocumentClientValidationException documentClientValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    documentClientValidationException);
            }
            catch (SignedDocumentClientValidationException signedDocumentClientValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signedDocumentClientValidationException);
            }
            catch (ProviderSigningClientValidationException providerSigningClientValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    providerSigningClientValidationException);
            }
            catch (DocumentClientDependencyException documentClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    documentClientDependencyException);
            }
            catch (DocumentClientServiceException documentClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    documentClientServiceException);
            }
            catch (SignedDocumentClientDependencyException signedDocumentClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signedDocumentClientDependencyException);
            }
            catch (SignedDocumentClientServiceException signedDocumentClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signedDocumentClientServiceException);
            }
            catch (ProviderSigningClientDependencyException providerSigningClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    providerSigningClientDependencyException);
            }
            catch (ProviderSigningClientServiceException providerSigningClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    providerSigningClientServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedDocumentServiceException =
                    new FailedDocumentServiceException(
                        message: "Failed document service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedDocumentServiceException);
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

        private async ValueTask<DocumentDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var documentDependencyValidationException =
                new DocumentDependencyValidationException(
                    message: "Document dependency validation error occurred, fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(documentDependencyValidationException);

            return documentDependencyValidationException;
        }

        private async ValueTask<DocumentDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var documentDependencyException =
                new DocumentDependencyException(
                    message: "Document dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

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
