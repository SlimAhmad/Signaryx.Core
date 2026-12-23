// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningCodes.Exceptions;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Services.Orchestrations.Signings
{
    internal partial class SigningOrchestrationService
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
            catch (NullSigningOrchestrationException nullSigningOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    nullSigningOrchestrationException);
            }
            catch (NotFoundSigningOrchestrationException notFoundSigningOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    notFoundSigningOrchestrationException);
            }
            catch (InvalidSigningOrchestrationException invalidSigningOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    invalidSigningOrchestrationException);
            }
            catch (DocumentValidationException documentValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    documentValidationException);
            }
            catch (DocumentDependencyValidationException documentDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    documentDependencyValidationException);
            }
            catch (SigningSessionValidationException signingSessionValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingSessionValidationException);
            }
            catch (SigningSessionDependencyValidationException signingSessionDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingSessionDependencyValidationException);
            }
            catch (SigningCodeValidationException signingCodeValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingCodeValidationException);
            }
            catch (SigningCodeDependencyValidationException signingCodeDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingCodeDependencyValidationException);
            }
            catch (DocumentDependencyException documentDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    documentDependencyException);
            }
            catch (DocumentServiceException documentServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    documentServiceException);
            }
            catch (SigningSessionDependencyException signingSessionDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingSessionDependencyException);
            }
            catch (SigningSessionServiceException signingSessionServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingSessionServiceException);
            }
            catch (SigningCodeDependencyException signingCodeDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingCodeDependencyException);
            }
            catch (SigningCodeServiceException signingCodeServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingCodeServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSigningOrchestrationServiceException =
                    new FailedSigningOrchestrationServiceException(
                        message: "Failed signing orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedSigningOrchestrationServiceException);
            }
        }

        private async ValueTask<SigningOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingOrchestrationValidationException =
                new SigningOrchestrationValidationException(
                    message: "Signing orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingOrchestrationValidationException);

            return signingOrchestrationValidationException;
        }

        private async ValueTask<SigningOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingOrchestrationDependencyValidationException =
                new SigningOrchestrationDependencyValidationException(
                    message:
                        "Signing orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingOrchestrationDependencyValidationException);

            return signingOrchestrationDependencyValidationException;
        }

        private async ValueTask<SigningOrchestrationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingOrchestrationDependencyException =
                new SigningOrchestrationDependencyException(
                    message: "Signing orchestration dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingOrchestrationDependencyException);

            return signingOrchestrationDependencyException;
        }

        private async ValueTask<SigningOrchestrationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingOrchestrationServiceException =
                new SigningOrchestrationServiceException(
                    message: "Signing orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingOrchestrationServiceException);

            return signingOrchestrationServiceException;
        }
    }
}
