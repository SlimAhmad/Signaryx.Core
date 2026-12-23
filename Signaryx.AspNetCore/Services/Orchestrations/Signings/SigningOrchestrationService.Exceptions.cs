// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Services.Orchestrations.Signings
{
    internal partial class SigningOrchestrationService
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
            catch (NullSigningOrchestrationException nullSigningOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    nullSigningOrchestrationException);
            }
            catch (NotFoundSigningOrchestrationException notFoundSigningOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    notFoundSigningOrchestrationException);
            }
            catch (InvalidSigningOrchestrationException invalidSigningOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    invalidSigningOrchestrationException);
            }
        }

        private async ValueTask<SigningOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingOrchestrationValidationException =
                new SigningOrchestrationValidationException(
                    message: "Signing orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingOrchestrationValidationException);

            return signingOrchestrationValidationException;
        }
    }
}
