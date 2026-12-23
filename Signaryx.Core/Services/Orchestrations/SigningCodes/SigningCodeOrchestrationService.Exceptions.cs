// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.SigningCodes
{
    internal partial class SigningCodeOrchestrationService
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
            catch (NullSigningCodeOrchestrationException nullSigningCodeOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningCodeOrchestrationException);
            }
            catch (InvalidSigningCodeOrchestrationException invalidSigningCodeOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningCodeOrchestrationException);
            }
        }

        private async ValueTask<SigningCodeOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingCodeOrchestrationValidationException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeOrchestrationValidationException);

            return signingCodeOrchestrationValidationException;
        }
    }
}
