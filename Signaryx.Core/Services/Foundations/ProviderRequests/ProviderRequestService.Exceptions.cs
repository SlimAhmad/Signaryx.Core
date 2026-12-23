// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.ProviderRequests
{
    internal partial class ProviderRequestService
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
            catch (NullProviderRequestException nullProviderRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullProviderRequestException);
            }
            catch (InvalidProviderRequestException invalidProviderRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidProviderRequestException);
            }
        }

        private async ValueTask<ProviderRequestValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var providerRequestValidationException =
                new ProviderRequestValidationException(
                    message: "Provider request validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(providerRequestValidationException);

            return providerRequestValidationException;
        }
    }
}
