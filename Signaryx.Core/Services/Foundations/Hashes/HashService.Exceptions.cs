// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.Hashes
{
    internal partial class HashService
    {
        private delegate ValueTask<string> ReturningHashFunction();

        private async ValueTask<string> TryCatch(
            ReturningHashFunction returningHashFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningHashFunction();
            }
            catch (NullHashContentException nullHashContentException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullHashContentException);
            }
            catch (InvalidHashContentException invalidHashContentException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidHashContentException);
            }
            catch (IOException ioException)
            {
                var failedHashContentException =
                    new FailedHashContentException(
                        message: "Failed hash content error occurred, contact support.",
                        innerException: ioException,
                        data: ioException.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedHashContentException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutHashException =
                    new TimeoutHashException(
                        message: "Failed hash timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutHashException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedHashServiceException =
                    new FailedHashServiceException(
                        message: "Failed hash service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(failedHashServiceException);
            }
        }

        private async ValueTask<HashValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var hashValidationException =
                new HashValidationException(
                    message: "Hash validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(hashValidationException);

            return hashValidationException;
        }

        private async ValueTask<HashDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var hashDependencyException =
                new HashDependencyException(
                    message: "Hash dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(hashDependencyException);

            return hashDependencyException;
        }

        private async ValueTask<HashServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var hashServiceException =
                new HashServiceException(
                    message: "Hash service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(hashServiceException);

            return hashServiceException;
        }
    }
}
