// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using EFxceptions.Models.Exceptions;
using Microsoft.EntityFrameworkCore;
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
            catch (NotFoundProviderRequestException notFoundProviderRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundProviderRequestException);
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
            catch (DuplicateKeyException duplicateKeyException)
            {
                var alreadyExistsProviderRequestException =
                    new AlreadyExistsProviderRequestException(
                        message: "Provider request with the same id already exists.",
                        innerException: duplicateKeyException,
                        data: duplicateKeyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsProviderRequestException);
            }
            catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
            {
                var lockedProviderRequestException =
                    new LockedProviderRequestException(
                        message: "Provider request was changed by another request, try again.",
                        innerException: dbUpdateConcurrencyException,
                        data: dbUpdateConcurrencyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    lockedProviderRequestException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedStorageProviderRequestException =
                    new FailedStorageProviderRequestException(
                        message: "Failed provider request storage error occurred, contact support.",
                        innerException: dbUpdateException,
                        data: dbUpdateException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedStorageProviderRequestException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutProviderRequestException =
                    new TimeoutProviderRequestException(
                        message: "Failed provider request timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutProviderRequestException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedProviderRequestServiceException =
                    new FailedProviderRequestServiceException(
                        message: "Failed provider request service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedProviderRequestServiceException);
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

        private async ValueTask<ProviderRequestDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var providerRequestDependencyValidationException =
                new ProviderRequestDependencyValidationException(
                    message: "Provider request dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(providerRequestDependencyValidationException);

            return providerRequestDependencyValidationException;
        }

        private async ValueTask<ProviderRequestDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var providerRequestDependencyException =
                new ProviderRequestDependencyException(
                    message: "Provider request dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(providerRequestDependencyException);

            return providerRequestDependencyException;
        }

        private async ValueTask<ProviderRequestServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var providerRequestServiceException =
                new ProviderRequestServiceException(
                    message: "Provider request service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(providerRequestServiceException);

            return providerRequestServiceException;
        }
    }
}
