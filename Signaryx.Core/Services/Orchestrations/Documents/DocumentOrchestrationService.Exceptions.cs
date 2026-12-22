// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Files.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.Documents
{
    internal partial class DocumentOrchestrationService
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
            catch (NullDocumentOrchestrationException nullDocumentOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullDocumentOrchestrationException);
            }
            catch (NullDocumentOrchestrationContentException nullDocumentOrchestrationContentException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullDocumentOrchestrationContentException);
            }
            catch (InvalidDocumentOrchestrationException invalidDocumentOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidDocumentOrchestrationException);
            }
            catch (HashValidationException hashValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(hashValidationException);
            }
            catch (FileValidationException fileValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(fileValidationException);
            }
            catch (DocumentValidationException documentValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(documentValidationException);
            }
            catch (DocumentDependencyValidationException documentDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(documentDependencyValidationException);
            }
            catch (HashDependencyException hashDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(hashDependencyException);
            }
            catch (HashServiceException hashServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(hashServiceException);
            }
            catch (FileDependencyException fileDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(fileDependencyException);
            }
            catch (FileServiceException fileServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(fileServiceException);
            }
            catch (DocumentDependencyException documentDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(documentDependencyException);
            }
            catch (DocumentServiceException documentServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(documentServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedDocumentOrchestrationServiceException =
                    new FailedDocumentOrchestrationServiceException(
                        message: "Failed document orchestration service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(failedDocumentOrchestrationServiceException);
            }
        }

        private async ValueTask<DocumentOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var documentOrchestrationValidationException =
                new DocumentOrchestrationValidationException(
                    message: "Document orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(documentOrchestrationValidationException);

            return documentOrchestrationValidationException;
        }

        private async ValueTask<DocumentOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var documentOrchestrationDependencyValidationException =
                new DocumentOrchestrationDependencyValidationException(
                    message: "Document orchestration dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(documentOrchestrationDependencyValidationException);

            return documentOrchestrationDependencyValidationException;
        }

        private async ValueTask<DocumentOrchestrationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var documentOrchestrationDependencyException =
                new DocumentOrchestrationDependencyException(
                    message: "Document orchestration dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(documentOrchestrationDependencyException);

            return documentOrchestrationDependencyException;
        }

        private async ValueTask<DocumentOrchestrationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var documentOrchestrationServiceException =
                new DocumentOrchestrationServiceException(
                    message: "Document orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(documentOrchestrationServiceException);

            return documentOrchestrationServiceException;
        }
    }
}
