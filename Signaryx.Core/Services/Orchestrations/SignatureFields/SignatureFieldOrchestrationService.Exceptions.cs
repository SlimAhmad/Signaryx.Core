// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.SignatureFields
{
    internal partial class SignatureFieldOrchestrationService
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
            catch (NullSignatureFieldOrchestrationException nullSignatureFieldOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSignatureFieldOrchestrationException);
            }
            catch (InvalidSignatureFieldOrchestrationException invalidSignatureFieldOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSignatureFieldOrchestrationException);
            }
        }

        private async ValueTask<SignatureFieldOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signatureFieldOrchestrationValidationException =
                new SignatureFieldOrchestrationValidationException(
                    message: "Signature field orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureFieldOrchestrationValidationException);

            return signatureFieldOrchestrationValidationException;
        }
    }
}
