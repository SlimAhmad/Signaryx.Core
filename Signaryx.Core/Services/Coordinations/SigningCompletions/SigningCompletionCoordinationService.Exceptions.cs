// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Coordinations.SigningCompletions
{
    internal partial class SigningCompletionCoordinationService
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
            catch (InvalidSigningCompletionCoordinationException invalidSigningCompletionCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningCompletionCoordinationException);
            }
        }

        private async ValueTask<SigningCompletionCoordinationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingCompletionCoordinationValidationException =
                new SigningCompletionCoordinationValidationException(
                    message: "Signing completion coordination validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCompletionCoordinationValidationException);

            return signingCompletionCoordinationValidationException;
        }
    }
}
