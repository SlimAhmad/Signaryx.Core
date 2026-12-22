// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.SigningSessions
{
    internal partial class SigningSessionOrchestrationService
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
            catch (NullSigningSessionOrchestrationException nullSigningSessionOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningSessionOrchestrationException);
            }
            catch (InvalidSigningSessionOrchestrationException invalidSigningSessionOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningSessionOrchestrationException);
            }
        }

        private async ValueTask<SigningSessionOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingSessionOrchestrationValidationException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionOrchestrationValidationException);

            return signingSessionOrchestrationValidationException;
        }
    }
}
