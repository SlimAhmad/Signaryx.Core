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
            catch (DocumentOrchestrationDependencyValidationException documentOrchestrationDependencyValidationException)
            {
                throw CreateValidationException(documentOrchestrationDependencyValidationException);
            }
        }

        private static DocumentClientValidationException CreateValidationException(Xeption exception)
        {
            return new DocumentClientValidationException(
                message: "Document client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
