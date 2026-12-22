// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.SignedDocuments.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.SignedDocuments
{
    internal partial class SignedDocumentsClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (SigningCompletionCoordinationValidationException signingCompletionCoordinationValidationException)
            {
                throw CreateValidationException(signingCompletionCoordinationValidationException);
            }
            catch (SigningCompletionCoordinationDependencyValidationException signingCompletionCoordinationDependencyValidationException)
            {
                throw CreateValidationException(signingCompletionCoordinationDependencyValidationException);
            }
            catch (SigningCompletionCoordinationDependencyException signingCompletionCoordinationDependencyException)
            {
                throw CreateDependencyException(signingCompletionCoordinationDependencyException);
            }
            catch (SigningCompletionCoordinationServiceException signingCompletionCoordinationServiceException)
            {
                throw CreateDependencyException(signingCompletionCoordinationServiceException);
            }
        }

        private static SignedDocumentClientValidationException CreateValidationException(Xeption exception)
        {
            return new SignedDocumentClientValidationException(
                message: "Signed document client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }

        private static SignedDocumentClientDependencyException CreateDependencyException(Xeption exception)
        {
            return new SignedDocumentClientDependencyException(
                message: "Signed document client dependency error occurred, contact support.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
