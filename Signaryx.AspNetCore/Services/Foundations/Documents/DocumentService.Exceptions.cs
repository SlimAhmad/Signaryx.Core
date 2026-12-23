// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Models.Services.Foundations.Documents.Exceptions;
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
