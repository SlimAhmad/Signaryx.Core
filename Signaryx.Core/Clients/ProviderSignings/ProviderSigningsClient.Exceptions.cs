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
            catch (
                ProviderSigningCoordinationDependencyValidationException
                    providerSigningCoordinationDependencyValidationException)
            {
                throw CreateValidationException(providerSigningCoordinationDependencyValidationException);
            }
            catch (ProviderSigningCoordinationDependencyException providerSigningCoordinationDependencyException)
            {
                throw CreateDependencyException(providerSigningCoordinationDependencyException);
            }
            catch (ProviderSigningCoordinationServiceException providerSigningCoordinationServiceException)
            {
                throw CreateDependencyException(providerSigningCoordinationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedProviderSigningClientServiceException =
                    new FailedProviderSigningClientServiceException(
                        message: "Failed provider signing client service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw new ProviderSigningClientServiceException(
                    message: "Provider signing client service error occurred, contact support.",
                    innerException: failedProviderSigningClientServiceException);
            }
        }

        private static ProviderSigningClientValidationException CreateValidationException(Xeption exception)
        {
            return new ProviderSigningClientValidationException(
                message: "Provider signing client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }

        private static ProviderSigningClientDependencyException CreateDependencyException(Xeption exception)
        {
            return new ProviderSigningClientDependencyException(
                message: "Provider signing client dependency error occurred, contact support.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
