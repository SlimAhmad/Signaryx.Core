// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Data.Common;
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
            catch (DbException dbException)
            {
                var failedStorageProviderRequestException =
                    new FailedStorageProviderRequestException(
                        message: "Failed provider request storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageProviderRequestException);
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

        private async ValueTask<ProviderRequestDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var providerRequestDependencyException =
                new ProviderRequestDependencyException(
                    message: "Provider request dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(providerRequestDependencyException);

            return providerRequestDependencyException;
        }
    }
}
