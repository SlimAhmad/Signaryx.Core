// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Processings.SigningSessions
{
    internal partial class SigningSessionProcessingService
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
            catch (NullSigningSessionProcessingException nullSigningSessionProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningSessionProcessingException);
            }
            catch (InvalidSigningSessionProcessingException invalidSigningSessionProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningSessionProcessingException);
            }
        }

        private async ValueTask<SigningSessionProcessingValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingSessionProcessingValidationException =
                new SigningSessionProcessingValidationException(
                    message: "Signing session processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionProcessingValidationException);

            return signingSessionProcessingValidationException;
        }
    }
}
