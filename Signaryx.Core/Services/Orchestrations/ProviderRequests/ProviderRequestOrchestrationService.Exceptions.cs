// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.ProviderRequests
{
    internal partial class ProviderRequestOrchestrationService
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
            catch (NullProviderRequestOrchestrationException nullProviderRequestOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullProviderRequestOrchestrationException);
            }
            catch (InvalidProviderRequestOrchestrationException invalidProviderRequestOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidProviderRequestOrchestrationException);
            }
        }

        private async ValueTask<ProviderRequestOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var providerRequestOrchestrationValidationException =
                new ProviderRequestOrchestrationValidationException(
                    message: "Provider request orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(providerRequestOrchestrationValidationException);

            return providerRequestOrchestrationValidationException;
        }
    }
}
