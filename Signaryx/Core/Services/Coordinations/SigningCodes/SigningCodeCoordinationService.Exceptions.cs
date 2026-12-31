// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Coordinations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Coordinations.SigningCodes
{
    internal partial class SigningCodeCoordinationService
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
            catch (NullSigningCodeCoordinationException nullSigningCodeCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningCodeCoordinationException);
            }
            catch (SigningSessionOrchestrationValidationException signingSessionOrchestrationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingSessionOrchestrationValidationException);
            }
            catch (
                SigningSessionOrchestrationDependencyValidationException
                    signingSessionOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingSessionOrchestrationDependencyValidationException);
            }
            catch (SigningCodeOrchestrationValidationException signingCodeOrchestrationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingCodeOrchestrationValidationException);
            }
            catch (
                SigningCodeOrchestrationDependencyValidationException
                    signingCodeOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingCodeOrchestrationDependencyValidationException);
            }
            catch (SigningSessionOrchestrationDependencyException signingSessionOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingSessionOrchestrationDependencyException);
            }
            catch (SigningSessionOrchestrationServiceException signingSessionOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingSessionOrchestrationServiceException);
            }
            catch (SigningCodeOrchestrationDependencyException signingCodeOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingCodeOrchestrationDependencyException);
            }
            catch (SigningCodeOrchestrationServiceException signingCodeOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingCodeOrchestrationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningCodeCoordinationServiceException =
                    new FailedSigningCodeCoordinationServiceException(
                        message: "Failed signing code coordination service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningCodeCoordinationServiceException);
            }
        }

        private async ValueTask<SigningCodeCoordinationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingCodeCoordinationValidationException =
                new SigningCodeCoordinationValidationException(
                    message: "Signing code coordination validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeCoordinationValidationException);

            return signingCodeCoordinationValidationException;
        }

        private async ValueTask<SigningCodeCoordinationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingCodeCoordinationDependencyValidationException =
                new SigningCodeCoordinationDependencyValidationException(
                    message: "Signing code coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingCodeCoordinationDependencyValidationException);

            return signingCodeCoordinationDependencyValidationException;
        }

        private async ValueTask<SigningCodeCoordinationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingCodeCoordinationDependencyException =
                new SigningCodeCoordinationDependencyException(
                    message: "Signing code coordination dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingCodeCoordinationDependencyException);

            return signingCodeCoordinationDependencyException;
        }

        private async ValueTask<SigningCodeCoordinationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingCodeCoordinationServiceException =
                new SigningCodeCoordinationServiceException(
                    message: "Signing code coordination service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeCoordinationServiceException);

            return signingCodeCoordinationServiceException;
        }
    }
}
