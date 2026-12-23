// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Coordinations.ProviderSignings
{
    internal partial class ProviderSigningCoordinationService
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
            catch (NullProviderSigningCoordinationException nullProviderSigningCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullProviderSigningCoordinationException);
            }
            catch (InvalidProviderSigningCoordinationException invalidProviderSigningCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidProviderSigningCoordinationException);
            }
        }

        private async ValueTask<ProviderSigningCoordinationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var providerSigningCoordinationValidationException =
                new ProviderSigningCoordinationValidationException(
                    message: "Provider signing coordination validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(providerSigningCoordinationValidationException);

            return providerSigningCoordinationValidationException;
        }
    }
}
