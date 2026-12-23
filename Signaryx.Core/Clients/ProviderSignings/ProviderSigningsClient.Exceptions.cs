// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.ProviderSignings
{
    internal partial class ProviderSigningsClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (ProviderSigningCoordinationValidationException providerSigningCoordinationValidationException)
            {
                throw CreateValidationException(providerSigningCoordinationValidationException);
            }
            catch (ProviderSigningCoordinationDependencyValidationException providerSigningCoordinationDependencyValidationException)
            {
                throw CreateValidationException(providerSigningCoordinationDependencyValidationException);
            }
        }

        private static ProviderSigningClientValidationException CreateValidationException(Xeption exception)
        {
            return new ProviderSigningClientValidationException(
                message: "Provider signing client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
