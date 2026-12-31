// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Processings.SigningSessions
{
    internal partial class SigningSessionProcessingService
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
            catch (NullSigningSessionProcessingException nullSigningSessionProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningSessionProcessingException);
            }
            catch (InvalidSigningSessionProcessingException invalidSigningSessionProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningSessionProcessingException);
            }
            catch (SigningSessionValidationException signingSessionValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingSessionValidationException);
            }
            catch (SigningSessionDependencyValidationException signingSessionDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingSessionDependencyValidationException);
            }
            catch (SigningSessionDependencyException signingSessionDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingSessionDependencyException);
            }
            catch (SigningSessionServiceException signingSessionServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingSessionServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningSessionProcessingServiceException =
                    new FailedSigningSessionProcessingServiceException(
                        message: "Failed signing session processing service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningSessionProcessingServiceException);
            }
        }

        private async ValueTask<SigningSessionProcessingValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingSessionProcessingValidationException =
                new SigningSessionProcessingValidationException(
                    message: "Signing session processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionProcessingValidationException);

            return signingSessionProcessingValidationException;
        }

        private async ValueTask<SigningSessionProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingSessionProcessingDependencyValidationException =
                new SigningSessionProcessingDependencyValidationException(
                    message: "Signing session processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingSessionProcessingDependencyValidationException);

            return signingSessionProcessingDependencyValidationException;
        }

        private async ValueTask<SigningSessionProcessingDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingSessionProcessingDependencyException =
                new SigningSessionProcessingDependencyException(
                    message: "Signing session processing dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingSessionProcessingDependencyException);

            return signingSessionProcessingDependencyException;
        }

        private async ValueTask<SigningSessionProcessingServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingSessionProcessingServiceException =
                new SigningSessionProcessingServiceException(
                    message: "Signing session processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionProcessingServiceException);

            return signingSessionProcessingServiceException;
        }
    }
}
