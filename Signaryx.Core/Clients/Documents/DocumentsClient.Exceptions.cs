// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.Documents
{
    internal partial class DocumentsClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (DocumentOrchestrationValidationException documentOrchestrationValidationException)
            {
                throw CreateValidationException(documentOrchestrationValidationException);
            }
            catch (
                DocumentOrchestrationDependencyValidationException documentOrchestrationDependencyValidationException)
            {
                throw CreateValidationException(documentOrchestrationDependencyValidationException);
            }
            catch (DocumentOrchestrationDependencyException documentOrchestrationDependencyException)
            {
                throw CreateDependencyException(documentOrchestrationDependencyException);
            }
            catch (DocumentOrchestrationServiceException documentOrchestrationServiceException)
            {
                throw CreateDependencyException(documentOrchestrationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedDocumentClientServiceException =
                    new FailedDocumentClientServiceException(
                        message: "Failed document client service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw new DocumentClientServiceException(
                    message: "Document client service error occurred, contact support.",
                    innerException: failedDocumentClientServiceException);
            }
        }

        private static DocumentClientValidationException CreateValidationException(Xeption exception)
        {
            return new DocumentClientValidationException(
                message: "Document client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }

        private static DocumentClientDependencyException CreateDependencyException(Xeption exception)
        {
            return new DocumentClientDependencyException(
                message: "Document client dependency error occurred, contact support.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
