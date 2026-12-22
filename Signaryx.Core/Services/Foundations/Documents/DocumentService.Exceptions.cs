// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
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
    }
}
