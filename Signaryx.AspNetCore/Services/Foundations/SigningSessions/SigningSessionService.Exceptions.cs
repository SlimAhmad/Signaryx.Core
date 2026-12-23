// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Services.Foundations.SigningSessions
{
    internal partial class SigningSessionService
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
            catch (NullSigningSessionException nullSigningSessionException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    nullSigningSessionException);
            }
            catch (InvalidSigningSessionException invalidSigningSessionException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    invalidSigningSessionException);
            }
            catch (SigningSessionClientValidationException signingSessionClientValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingSessionClientValidationException);
            }
            catch (ProviderSigningClientValidationException providerSigningClientValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    providerSigningClientValidationException);
            }
            catch (SigningSessionClientDependencyException signingSessionClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingSessionClientDependencyException);
            }
            catch (SigningSessionClientServiceException signingSessionClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingSessionClientServiceException);
            }
            catch (ProviderSigningClientDependencyException providerSigningClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    providerSigningClientDependencyException);
            }
            catch (ProviderSigningClientServiceException providerSigningClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    providerSigningClientServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSigningSessionServiceException =
                    new FailedSigningSessionServiceException(
                        message: "Failed signing session service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedSigningSessionServiceException);
            }
        }

        private async ValueTask<SigningSessionValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionValidationException);

            return signingSessionValidationException;
        }

        private async ValueTask<SigningSessionDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingSessionDependencyValidationException =
                new SigningSessionDependencyValidationException(
                    message: "Signing session dependency validation error occurred, fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingSessionDependencyValidationException);

            return signingSessionDependencyValidationException;
        }

        private async ValueTask<SigningSessionDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingSessionDependencyException =
                new SigningSessionDependencyException(
                    message: "Signing session dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingSessionDependencyException);

            return signingSessionDependencyException;
        }

        private async ValueTask<SigningSessionServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingSessionServiceException =
                new SigningSessionServiceException(
                    message: "Signing session service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionServiceException);

            return signingSessionServiceException;
        }
    }
}
