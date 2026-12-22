// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;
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
    }
}
